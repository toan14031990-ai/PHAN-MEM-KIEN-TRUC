using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.Etabs.Api;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Mốc 11 – kết nối ETABS API hai chiều, kiểm thử bằng BỘ GIẢ LẬP ETABSv1.dll (cùng tên lớp, hàm, tham số như CSI OAPI; có bộ giải
    /// khung không gian riêng). Kiểm: bộ điều khiển phản chiếu (ghép tham số theo tên, enum, tên thay thế, báo lỗi), dựng mô hình qua API rồi giải
    /// trong giả lập phải trùng bộ giải phần mềm (khung phẳng) / khung điển hình (không gian), đảo chiều I–J, cân bằng, tự chọn – thiết kế – đồng bộ,
    /// cập nhật tiết diện vào JSON.</summary>
    public class EtabsApiTests
    {
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");
        private static string DllGiaLap => Path.Combine(AppContext.BaseDirectory, "ETABSv1.dll");
        private const string M1 = "mau1_thep_1nhip_24x72", M3 = "mau3_btct_18x54_van_phong";

        private sealed record Bo(MoHinhEtabs M, DungMoHinhEtabs Bd, DungSoDoTinh Dsd, NhaXuong.Core.MoHinh.CongTrinh Ct);

        private static Bo Dung(string ten, PhamViEtabs pv)
        {
            var d = DocGhiMoHinh.DocTep(Mau(ten));
            var kq = DungMoHinh.Dung(d.CongTrinh!);
            Assert.True(kq.ThanhCong);
            var l = new LapTaiTrong(kq.MoHinh!, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(Mau(ten)));
            var kqt = l.Lap();
            var dsd = new DungSoDoTinh(l, CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(Mau(ten)));
            var bd = new DungMoHinhEtabs(l, dsd, kqt);
            return new Bo(bd.Dung(pv), bd, dsd, d.CongTrinh!);
        }

        private static OApiPhanChieu KetNoi(CauHinhEtabs? ch = null) => OApiPhanChieu.KetNoi(ch ?? CauHinhEtabs.MacDinh(), DllGiaLap);

        private static KetQuaChayEtabs Chay(Bo b, bool thietKe = true, bool tuChon = true, CauHinhEtabs? ch = null)
        {
            ch ??= CauHinhEtabs.MacDinh();
            using var api = KetNoi(ch);
            var tep = Path.Combine(Path.GetTempPath(), $"nx_etabsrun_{Guid.NewGuid():N}.edb");
            try
            {
                return ChayEtabs.Chay(api, b.M, b.Bd.Khung, b.Ct.KetCau, ch, CauHinhThietKeThep.MacDinh().ThuVien.I, new Dictionary<string, KetQuaNhomPhanMem>(),
                    new TuyChonChayEtabs { ThietKe = thietKe, TuChon = tuChon, TepLuu = tep }, b.Dsd.KhungDienHinh());
            }
            finally { if (File.Exists(tep)) File.Delete(tep); }
        }

        // ───────────────────────── lớp giao tiếp ─────────────────────────

        [Fact]
        public void CanhGac_TuMo_QuaGio_DongEtabs_BaoLoiRo()
        {
            var dong = new System.Threading.ManualResetEventSlim();
            var ghi = new List<string>();
            int lanMo = 0;
            var c = new CanhGacEtabs(1234, duocDong: true, s => { lock (ghi) ghi.Add(s); })
            {
                ChuKy = TimeSpan.FromMilliseconds(20),
                MoLaiCuaSo = () => System.Threading.Interlocked.Increment(ref lanMo) == 1 ? 1 : 0,
                DongTienTrinh = () => dong.Set(),
            };
            // Giả lời gọi StartDesign treo tới khi tiến trình ETABS bị đóng (khi đó COM trả lỗi).
            var ex = Assert.Throws<EtabsException>(() => c.Chay("Thiết kế thép ETABS", 0.002, () =>
            {
                Assert.True(dong.Wait(TimeSpan.FromSeconds(10)), "không đóng ETABS khi quá giờ");
                throw new InvalidOperationException("RPC server unavailable");
            }));
            Assert.Contains("không xong sau", ex.Message);
            Assert.Contains("thu nhỏ", ex.Message);
            lock (ghi) Assert.Contains(ghi, s => s.Contains("đã mở lại"));
        }

        [Fact]
        public void CanhGac_GanPhienDangMo_QuaGio_KhongDong_ChiCanhBao()
        {
            bool daDong = false;
            var c = new CanhGacEtabs(1234, duocDong: false)
            {
                ChuKy = TimeSpan.FromMilliseconds(20),
                MoLaiCuaSo = () => 0,
                DongTienTrinh = () => daDong = true,
            };
            int kq = c.Chay("Thiết kế thép ETABS", 0.001, () => { System.Threading.Thread.Sleep(300); return 7; });
            Assert.Equal(7, kq);
            Assert.False(daDong);
            Assert.Single(c.CanhBao);
            // Không quá giờ: chạy bình thường, không cảnh báo.
            var c2 = new CanhGacEtabs(null, duocDong: true) { MoLaiCuaSo = () => 0, DongTienTrinh = () => daDong = true };
            Assert.Equal(3, c2.Chay("Phân tích ETABS", 30, () => 3));
            Assert.False(daDong);
            Assert.Empty(c2.CanhBao);
        }

        [Fact]
        public void CauHinhMacDinh_DocDuoc_CoNguong()
        {
            var ch = CauHinhEtabs.MacDinh();
            Assert.EndsWith("ETABSv1.dll", ch.DuongDanDll);
            Assert.Equal("CSI.ETABS.API.ETABSObject", ch.ProgId);
            Assert.Contains("keo", ch.TuChonTietDien.Nhom);
            Assert.True(ch.Nguong.NoiLucDat > 0 && ch.Nguong.NoiLucLechNhieu > ch.Nguong.NoiLucDat);
            Assert.NotEmpty(ch.TieuChuanThep);
        }

        [Fact]
        public void KetNoi_ThieuDll_BaoLoiCoHuongDan()
        {
            var ch = CauHinhEtabs.MacDinh();
            var ex = Assert.Throws<EtabsException>(() => OApiPhanChieu.KetNoi(ch, Path.Combine(Path.GetTempPath(), "khong_co", "ETABSv1.dll")));
            Assert.Contains("duongDanDll", ex.Message);
        }

        [Fact]
        public void KetNoi_GiaLap_DocPhienBan()
        {
            using var api = KetNoi();
            Assert.Contains("GiaLap", api.PhienBan);
        }

        [Fact]
        public void PhanChieu_GhepTheoTen_EnumTuyChon_TenThayThe_VaBaoLoi()
        {
            var asm = System.Reflection.Assembly.LoadFrom(DllGiaLap);
            var helper = new DoiTuongOApi(Activator.CreateInstance(asm.GetType("ETABSv1.Helper")!)!, asm.GetType("ETABSv1.cHelper")!);
            var oapi = new DoiTuongOApi(PhanChieu.Goi(helper, "CreateObjectProgID", ("progID", "x")).GiaTri!, asm.GetType("ETABSv1.cOAPI")!);
            var sap = PhanChieu.Con(oapi, "SapModel");
            // số nguyên → enum eUnits; không phân biệt hoa thường tên tham số
            Assert.Equal(0, PhanChieu.Goi(sap, "InitializeNewModel", ("units", 6)).Ma);
            Assert.Equal(0, PhanChieu.Goi(PhanChieu.Con(sap, "File"), "NewBlank").Ma);
            var vl = PhanChieu.Con(sap, "PropMaterial");
            Assert.Equal(0, PhanChieu.Goi(vl, "SetMaterial", ("Name", "S"), ("MatType", 1)).Ma);
            // tên thay thế: hàm đầu không có → dùng hàm sau; tham số tuỳ chọn (Temp) bỏ trống
            var r = PhanChieu.Goi(vl, "SetOSteel_9|SetOSteel_1", ("Name", "S"), ("Fy", 240000.0), ("Fu", 380000.0), ("EFy", 240000.0), ("EFu", 380000.0), ("SSType", 1), ("SSHysType", 1),
                ("StrainAtHardening", 0.02), ("StrainAtMaxStress", 0.1), ("StrainAtRupture", 0.2), ("FinalSlope", -0.1));
            Assert.Equal(0, r.Ma);
            Assert.EndsWith("SetOSteel_1", r.Ham);
            // tham số ref trả về theo tên
            var v = PhanChieu.Goi(sap, "GetVersion", ("Version", ""), ("MyVersionNumber", 0.0));
            Assert.Equal(0.11, v.Lay<double>("MyVersionNumber"), 9);
            // thiếu hàm / thiếu tham số bắt buộc → thông báo có chữ ký để sửa bảng tên
            var e1 = Assert.Throws<EtabsException>(() => PhanChieu.Goi(vl, "SetKhongCo"));
            Assert.Contains("không có hàm", e1.Message);
            var e2 = Assert.Throws<EtabsException>(() => PhanChieu.Goi(vl, "SetMPIsotropic", ("Name", "S")));
            Assert.Contains("SetMPIsotropic(Name, E, U, A, Temp?)", e2.Message);
        }

        // ───────────────────────── dựng, phân tích, so sánh ─────────────────────────

        [Theory]
        [InlineData(M1)]
        [InlineData(M3)]
        public void KhungPhang_QuaApi_TrungBoGiaiPhanMem(string ten)
        {
            var b = Dung(ten, PhamViEtabs.KhungPhang);
            var kq = Chay(b, thietKe: false);
            Assert.Equal(0, kq.SoSanh.SoThieuKetQua);
            Assert.True(kq.SoSanh.NoiLuc.Count > 1000);
            Assert.True(kq.SoSanh.SaiSoNoiLucMax < 1e-6, $"nội lực lệch {kq.SoSanh.SaiSoNoiLucMax}");
            Assert.True(kq.SoSanh.SaiSoChuyenViMax < 1e-6, $"chuyển vị lệch {kq.SoSanh.SaiSoChuyenViMax}");
            Assert.True(kq.SoSanh.SaiSoPhanLucMax < 1e-6, $"phản lực lệch {kq.SoSanh.SaiSoPhanLucMax}");
            Assert.All(kq.SoSanh.CauKien, c => Assert.Equal("TRÙNG", c.Muc));
            Assert.Empty(kq.CanhBao); // mọi lời gọi tuỳ chọn (tầng, hệ số trượt, thép, xoá pattern mặc định…) đều khớp chữ ký
            // tổng tải mô hình + tổng phản lực ETABS = 0 mọi trường hợp
            foreach (var (th, v) in kq.CanBang)
            {
                Assert.True(Math.Abs(v.FY + v.RY) < 1e-6 * Math.Max(1, Math.Abs(v.FY)), th);
                Assert.True(Math.Abs(v.FZ + v.RZ) < 1e-6 * Math.Max(1, Math.Abs(v.FZ)), th);
            }
        }

        [Fact]
        public void KhongGian_KhungDienHinhTrung_KhungDauHoiLechDoKhongGian()
        {
            var b = Dung(M1, PhamViEtabs.KhongGian);
            var kq = Chay(b, thietKe: false);
            var dh = kq.SoSanh.CauKien.Where(c => c.Khung == kq.SoSanh.KhungDienHinh).ToList();
            Assert.NotEmpty(dh);
            Assert.All(dh, c => Assert.True(c.SaiSoMax < 1e-5, $"{c.MaKc}: {c.SaiSoMax}"));
            Assert.Contains(kq.SoSanh.CauKien, c => c.Muc == "LỆCH NHIỀU"); // khung đầu hồi làm việc không gian
            Assert.All(kq.CanBang.Values, v => Assert.True(Math.Abs(v.FZ + v.RZ) < 1e-6 * Math.Max(1, Math.Abs(v.FZ))));
            Assert.Equal(b.M.Thanh.Count, kq.Ten.Thanh.Distinct().Count());
        }

        /// <summary>ETABS (và giả lập) luôn vẽ cột từ dưới lên: cột khai báo từ trên xuống bị đảo – khớp, tải hình thang và đầu thanh phải đổi theo.</summary>
        [Fact]
        public void CotKhaiBaoTuTrenXuong_EtabsDaoChieu_TaiVaKhopDoiDung()
        {
            var m = new MoHinhEtabs { Ten = "test", PhamVi = PhamViEtabs.KhongGian };
            m.VatLieu.Add(new VatLieuE { Ten = "S", Thep = true, E = 2.1e8, U = 0.3, Gamma = 78.5, HeSoNhiet = 1.2e-5, Fy = 240000, Fu = 380000 });
            m.TietDien.Add(new TietDienE { Ten = "I300", VatLieu = "S", Dang = DangTietDien.I, D = 0.3, B = 0.15, Tf = 0.01, Tw = 0.006 });
            m.Nut.Add(new NutE { Id = 0, X = 0, Y = 0, Z = 3 });
            m.Nut.Add(new NutE { Id = 1, X = 0, Y = 0, Z = 0, UX = true, UY = true, UZ = true, RX = true, RY = true, RZ = true });
            // dầm công xôn đứng, I ở đỉnh; khớp M2 tại đầu I (đỉnh) – không ảnh hưởng uốn M3
            m.Thanh.Add(new ThanhE { Id = 0, NutI = 0, NutJ = 1, TietDien = "I300", Nhom = "Cot", Goc = 90, M2I = true });
            m.TruongHop.Add(new TruongHopE { Ma = "T", Loai = "Other" });
            m.TaiThanh.Add(new TaiThanhE(0, "T", 'Y', 2, 5)); // 2 kN/m ở đỉnh (I), 5 kN/m ở chân (J)
            m.TaiNut.Add(new TaiNutE(0, "T", 0, -10, 0));
            using var api = KetNoi();
            var bt = DayMoHinhEtabs.Day(api, m, CauHinhEtabs.MacDinh());
            Assert.True(bt.Dao[0]);
            api.Luu(Path.Combine(Path.GetTempPath(), $"nx_dao_{Guid.NewGuid():N}.edb"));
            api.ChayPhanTich();
            var nl = api.LayNoiLuc(new[] { "T" });
            var chan = nl.Where(x => x.Thanh == bt.Thanh[0]).OrderBy(x => x.Tram).First(); // sau khi đảo, trạm 0 là chân
            // q(z) = 5 − z: R = 10,5 kN; M chân = ∫(5 − z)·z dz = 13,5 kNm (nếu không đổi q1/q2 sẽ ra 18)
            Assert.Equal(10.5, Math.Abs(chan.V2), 6);
            Assert.Equal(13.5, Math.Abs(chan.M3), 6);
            Assert.Equal(-10, chan.P, 6);
            var r = api.LayPhanLuc(new[] { "T" }).Single();
            Assert.Equal(-10.5, r.U2, 6);
            Assert.Equal(10, r.U3, 6);
        }

        // ───────────────────────── thiết kế, đồng bộ ─────────────────────────

        [Fact]
        public void ThietKeThep_TuChon_HoiTu_VaDongBoTheoNhom()
        {
            var b = Dung(M1, PhamViEtabs.KhongGian);
            var kq = Chay(b);
            Assert.NotNull(kq.DongBo);
            Assert.Equal(new[] { "cotBien", "keo" }.OrderBy(x => x), kq.NhomTuChon.OrderBy(x => x));
            Assert.Equal(b.M.Thanh.Count, kq.Thep.Count);
            Assert.InRange(kq.SoVongThietKe, 1, CauHinhEtabs.MacDinh().TuChonTietDien.SoVongToiDa);
            var cot = kq.DongBo!.Nhom.Single(n => n.Khoa == "cotBien");
            Assert.True(cot.TuChon);
            Assert.False(string.IsNullOrEmpty(cot.TietDienEt));
            Assert.True(kq.TietDienEtabs.ContainsKey(cot.TietDienEt));
            Assert.True(cot.TiSoEt is > 0 and <= 1.0);
            // nhóm mà mô hình không chứa đủ tải quyết định chỉ để tham khảo
            var hoi = kq.DongBo.Nhom.Single(n => n.Khoa == "cotHoi");
            Assert.False(hoi.TaiDayDu);
            Assert.False(hoi.LechNhieu);
            Assert.All(kq.DongBo.Nhom.Where(n => n.Khoa == "nach"), n => Assert.False(n.TuChon));
        }

        [Fact]
        public void ThietKeBtct_LayThepYeuCau_CotVaDam()
        {
            var b = Dung(M3, PhamViEtabs.KhungPhang);
            var kq = Chay(b);
            Assert.Contains(kq.Btct, x => x.LaCot && x.AsDoc > 0);
            Assert.Contains(kq.Btct, x => !x.LaCot && x.AsDuoi + x.AsTren > 0);
            var cot = kq.DongBo!.Nhom.Single(n => n.Khoa == "cotBien");
            Assert.True(cot.Btct);
            Assert.True(cot.AsEt > 0);
            Assert.Empty(kq.NhomTuChon);
            Assert.Empty(kq.CanhBao);
        }

        [Fact]
        public void DongBo_DanhDauLechNhieu_VaThanhKhongDat()
        {
            var b = Dung(M1, PhamViEtabs.KhungPhang);
            var ten = new BangTenEtabs { Thanh = b.M.Thanh.Select(DayMoHinhEtabs.TenThanh).ToArray(), Dao = new bool[b.M.Thanh.Count] };
            var chinh = DongBoTietDien.TietDienChinh(b.M, b.Ct.KetCau);
            var tdCot = b.M.TimTietDien(chinh["cotBien"])!;
            var to = new TietDienE { Ten = "I700x300x10x20", VatLieu = tdCot.VatLieu, Dang = DangTietDien.I, D = 0.7, B = 0.3, Tw = 0.01, Tf = 0.02, A = 2 * 0.3 * 0.02 + 0.66 * 0.01 };
            var tdE = b.M.TietDien.ToDictionary(t => t.Ten);
            tdE[to.Ten] = to;
            var thep = new List<KetQuaThepE>();
            foreach (var t in b.M.Thanh)
            {
                string k = DongBoTietDien.KhoaNhom(t, b.M.TimTietDien(t.TietDien)!, b.Ct.KetCau);
                bool cot = k == "cotBien";
                thep.Add(new KetQuaThepE(ten.Thanh[t.Id], cot && t.Id % 7 == 0 ? 1.12 : 0.6, "TH1", 0, cot ? to.Ten : t.TietDien, "", ""));
            }
            var pm = new Dictionary<string, KetQuaNhomPhanMem> { ["cotBien"] = new(0.9), ["keo"] = new(0.62) };
            var db = DongBoTietDien.So(b.M, ten, b.Ct.KetCau, thep, Array.Empty<KetQuaBtctE>(), pm, tdE, new HashSet<string> { "cotBien", "keo" }, CauHinhEtabs.MacDinh().Nguong);
            var n = db.Nhom.Single(x => x.Khoa == "cotBien");
            Assert.True(n.LechNhieu);
            Assert.Equal(to.Ten, n.TietDienEt);
            Assert.Contains(n.Co, c => c.Contains("tiết diện lệch"));
            Assert.Contains(n.Co, c => c.Contains("không đạt"));
            Assert.False(db.Nhom.Single(x => x.Khoa == "keo").LechNhieu);
            Assert.Contains(db.Thanh, t => t.LyDo.Contains("không đạt"));
            Assert.Contains(db.Thanh, t => t.LyDo.Contains("ETABS chọn"));

            // cập nhật JSON: cột biên đổi theo ETABS, mục khác giữ nguyên, daThietKe.thep đặt lại
            var node = JsonNode.Parse(File.ReadAllText(Mau(M1)))!;
            node["ketCau"]!["daThietKe"] = new JsonObject { ["thep"] = true };
            var doi = DongBoTietDien.CapNhat(node, db, b.M, tdE);
            Assert.Single(doi);
            Assert.Equal(700, node["ketCau"]!["cotBien"]!["h"]!.GetValue<double>());
            Assert.Equal(20, node["ketCau"]!["cotBien"]!["tf"]!.GetValue<double>());
            Assert.False(node["ketCau"]!["daThietKe"]!["thep"]!.GetValue<bool>());
            Assert.NotNull(node["kienTruc"]);
            // chỉ cập nhật nhóm được nêu
            var node2 = JsonNode.Parse(File.ReadAllText(Mau(M1)))!;
            Assert.Empty(DongBoTietDien.CapNhat(node2, db, b.M, tdE, new HashSet<string> { "keo" }));
        }

        [Fact]
        public void UngVienTuChon_TrongKhoang_GomTietDienHienCo()
        {
            var tc = CauHinhEtabs.MacDinh().TuChonTietDien;
            var goc = new TietDienE { Ten = "I550x150x5x8", VatLieu = "CCT38", Dang = DangTietDien.I, D = 0.55, B = 0.15, Tw = 0.005, Tf = 0.008, A = 2 * 0.15 * 0.008 + 0.534 * 0.005 };
            var uv = DongBoTietDien.UngVien(goc, CauHinhThietKeThep.MacDinh().ThuVien.I, tc);
            Assert.Contains(uv, t => t.Ten == goc.Ten);
            Assert.InRange(uv.Count, 2, tc.SoUngVienToiDa);
            Assert.All(uv, t => Assert.InRange(t.D, tc.TyLeChieuCao[0] * goc.D - 1e-9, tc.TyLeChieuCao[1] * goc.D + 1e-9));
            Assert.All(uv.Where(t => t.Ten != goc.Ten), t => Assert.InRange(t.A / goc.A, tc.TyLeKhoiLuong[0], tc.TyLeKhoiLuong[1]));
            Assert.Equal(uv.OrderBy(t => t.A).Select(t => t.Ten), uv.Select(t => t.Ten));
        }

        [Fact]
        public void BaoCao_GhiDuTep()
        {
            var b = Dung(M1, PhamViEtabs.KhungPhang);
            var kq = Chay(b);
            var goc = Path.Combine(Path.GetTempPath(), $"nx_bc_{Guid.NewGuid():N}");
            var tep = BaoCaoEtabs.Ghi(kq, goc, M1, "01/01/2027", new List<string>(), CauHinhEtabs.MacDinh());
            try
            {
                Assert.All(tep, f => Assert.True(File.Exists(f), f));
                var md = File.ReadAllText(goc + "_ETABS-BAO-CAO.md");
                Assert.Contains("Cân bằng", md);
                Assert.Contains("đồng bộ tiết diện", md);
                Assert.Contains("(điển hình)", md);
                var js = JsonNode.Parse(File.ReadAllText(goc + "_ETABS-KET-QUA.json"))!;
                Assert.True(js["soSanh"]!["noiLucSaiSoMax"]!.GetValue<double>() < 1e-6);
                Assert.Equal(b.M.Thanh.Count, js["thietKeThep"]!.AsArray().Count);
            }
            finally { foreach (var f in tep) if (File.Exists(f)) File.Delete(f); }
        }
    }
}
