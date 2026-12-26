using System.Collections.Generic;
using System.IO;
using System.Linq;
using System;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    public class KienTrucTests
    {
        private static KetQuaDung Dung(CongTrinh ct) => DungMoHinh.Dung(ct);

        private static MoHinhDaDung DungMau(string tep)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        private static IEnumerable<ThongBao> CanhBao(KetQuaDung kq) => kq.ThongBao.Where(t => t.MucDo != MucDo.ThongTin);

        // ───────────── Tự bố trí cửa ─────────────

        [Fact]
        public void TuDong_MotNhip_CuaCuonMoiDauHoi_ThoatHiemTheoKhoangCach()
        {
            var kq = Dung(TroGiup.XuongThep(24000, 12, 6000)); // 24 × 72 m
            Assert.True(kq.ThanhCong);
            Assert.Empty(CanhBao(kq));
            var cua = kq.MoHinh!.KienTruc.Cua;
            Assert.All(cua, c => Assert.True(c.TuDong));

            // Cửa cuốn: 1 nhịp → mỗi đầu hồi 1 cửa.
            var cc = cua.Where(c => c.Loai == LoaiCua.CuaCuon).ToList();
            Assert.Equal(2, cc.Count);
            Assert.Equal(new[] { "1", "13" }, cc.Select(c => c.Tuong.Truc).OrderBy(x => x.Length).ThenBy(x => x));

            // Thoát hiểm: mỗi mặt dọc ceil(72/30) = 3 cửa, khoảng cách giữa các cửa ≤ 30 m.
            foreach (var mat in new[] { "A", "B" })
            {
                var th = cua.Where(c => c.Loai == LoaiCua.CuaThoatHiem && c.Tuong.Truc == mat).Select(c => c.Tam.X).OrderBy(x => x).ToList();
                Assert.Equal(3, th.Count);
                for (int i = 1; i < th.Count; i++) Assert.InRange(th[i] - th[i - 1], 1, 30000);
            }

            // Mặt tiền đầu hồi có vách kính ở các ô không có cửa cuốn.
            Assert.Contains(cua, c => c.Loai == LoaiCua.CuaSo && !c.Tuong.Ngang && c.VatLieu.StartsWith("Vách kính mặt tiền"));
            // Cửa sổ ở các bước cột còn trống dọc nhà (mẫu A01: cửa dưới + cửa trên cánh lật, louver giữa); louver ở đầu hồi;
            // mỗi ô chỉ một cột cửa (các cửa trong ô cùng tim, không chồng cao độ).
            var cs = cua.Where(c => c.Loai == LoaiCua.CuaSo && c.Tuong.Ngang).ToList();
            Assert.Equal(2 * (2 * 12 - 6), cs.Count);
            Assert.Contains(cua, c => c.Loai == LoaiCua.Louver);
            foreach (var g in cua.GroupBy(c => (c.Tuong.Truc, O: (int)System.Math.Floor((c.Tuong.Ngang ? c.Tam.X : c.Tam.Y) / 6000))))
            {
                Assert.True(g.Select(c => System.Math.Round(c.Tam.X + c.Tam.Y)).Distinct().Count() == 1, $"Ô {g.Key} có cửa lệch tim");
                var z = g.OrderBy(c => c.CaoDoBau).ToList();
                for (int i = 1; i < z.Count; i++) Assert.True(z[i].CaoDoBau >= z[i - 1].CaoDoBau + z[i - 1].Cao, $"Ô {g.Key}: cửa chồng cao độ");
            }
        }

        [Fact]
        public void TuDong_HaiNhip_CuaCuonTheoTungNhip()
        {
            var ct = TroGiup.XuongThep(24000, 10, 6000);
            ct.KhoiNha.Nhip = new List<double> { 24000, 24000 };
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong);
            Assert.Equal(4, kq.MoHinh!.KienTruc.Cua.Count(c => c.Loai == LoaiCua.CuaCuon));
            Assert.Empty(CanhBao(kq));
        }

        [Fact]
        public void TuDong_TatKhiDaKhaiBaoCua()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc { Cua = { new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 4000, Cao = 4500, Truc = "A", TuTruc = "3" } } };
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong);
            var c = Assert.Single(kq.MoHinh!.KienTruc.Cua);
            Assert.Equal(15000, c.Tam.X, 3); // giữa ô 3-4 (trục 3 tại 12 m)
            Assert.False(c.TuDong);
        }

        [Fact]
        public void TuDong_BoQuaPhamViVanPhong()
        {
            var m = DungMau("mau3_btct_18x54_van_phong.json");
            var vp = m.KienTruc.VanPhong!.Value;
            var cuaXuong = m.KienTruc.Cua.Where(c => c.Nguon == "kienTruc.cua (tự bố trí)").ToList();
            Assert.NotEmpty(cuaXuong);
            Assert.DoesNotContain(cuaXuong, c => TrongVp(c, vp));
            // Văn phòng có cửa riêng: cửa chính, cửa phòng, cửa sổ.
            Assert.Contains(m.KienTruc.Cua, c => c.Nguon == "khoiVanPhong (tự bố trí)" && c.Loai == LoaiCua.CuaDi2Canh);

            static bool TrongVp(CuaDinhVi c, (double X0, double Y0, double X1, double Y1) v) =>
                c.Tam.X > v.X0 + 1 && c.Tam.X < v.X1 - 1 && c.Tam.Y > v.Y0 - 1000 && c.Tam.Y < v.Y1 + 1000;
        }

        // ───────────── Mã cửa và thống kê ─────────────

        [Fact]
        public void ThongKe_DemDuVaMaTheoTienTo()
        {
            var m = DungMau("mau1_thep_1nhip_24x72.json");
            var kt = m.KienTruc;
            Assert.Equal(kt.Cua.Count, kt.ThongKeCua.Sum(n => n.SoLuong));
            Assert.All(kt.Cua, c => Assert.False(string.IsNullOrEmpty(c.Ma)));
            Assert.Equal(kt.ThongKeCua.Count, kt.ThongKeCua.Select(n => n.Ma).Distinct().Count());
            foreach (var n in kt.ThongKeCua)
            {
                // Mọi cửa cùng mã cùng loại, cùng kích thước.
                Assert.All(n.Cua, c => { Assert.Equal(n.Loai, c.Loai); Assert.Equal(n.Rong, c.Rong); Assert.Equal(n.Cao, c.Cao); Assert.Equal(n.Ma, c.Ma); });
                var tienTo = m.QuyTacKienTruc.TienTo(n.Loai);
                Assert.Matches("^" + tienTo + "[0-9]+$", n.Ma);
            }
            // mau1: 2 cửa trượt khác kích thước → 2 mã khác nhau.
            Assert.Equal(2, kt.ThongKeCua.Count(n => n.Loai == LoaiCua.CuaTruot));
            // Bảng thống kê đọc đúng số lượng.
            Assert.Equal(kt.Cua.Count, BangThongKeCua.Dong(kt).Sum(d => int.Parse(d[4])));
        }

        [Fact]
        public void ThongKe_GiuMaNguoiDungVaGopCuaGiongNhau()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc
            {
                Cua =
                {
                    new CuaKhaiBaoKt { Ma = "CX", Loai = LoaiCua.CuaCuon, Rong = 4000, Cao = 4500, Truc = "A", TuTruc = "3" },
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 4000, Cao = 4500, Truc = "B", TuTruc = "3" },
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 4000, Cao = 4500, Truc = "B", TuTruc = "7" },
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 3000, Cao = 4000, Truc = "B", TuTruc = "9" },
                },
            };
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var tk = kq.MoHinh!.KienTruc.ThongKeCua;
            Assert.Equal(1, tk.Single(n => n.Ma == "CX").SoLuong);
            Assert.Equal(new[] { 2, 1 }, tk.Where(n => n.Ma != "CX").OrderBy(n => n.Ma).Select(n => n.SoLuong));
            Assert.Equal(new[] { "CC1", "CC2", "CX" }, tk.Select(n => n.Ma).OrderBy(x => x));
        }

        // ───────────── Kiểm tra cửa ─────────────

        [Fact]
        public void KiemTra_CuaTrungCot_VuotBuocCot_CuaCuonQuaRong()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc
            {
                Cua =
                {
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaDi1Canh, Rong = 900, Cao = 2200, Truc = "A", TuTruc = "3", KhoangCach = 0 },
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 8000, Cao = 4500, Truc = "B", TuTruc = "5" },
                },
            };
            var kq = Dung(ct);
            var cb = kq.ThongBao.Where(t => t.MucDo == MucDo.CanhBao).ToList();
            Assert.Contains(cb, t => t.DuongDan == "kienTruc.cua[0]" && t.NoiDung.Contains("trùng cột") && t.NoiDung.Contains("trục"));
            Assert.Contains(cb, t => t.DuongDan == "kienTruc.cua[1]" && t.NoiDung.Contains("vượt bước cột"));
            Assert.Contains(cb, t => t.DuongDan == "kienTruc.cua[1]" && t.NoiDung.Contains("cửa cuốn rộng 8000 mm lớn hơn"));
        }

        [Fact]
        public void KiemTra_LoiNhapCuaChiRoDuongDan()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc
            {
                Cua =
                {
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaSo, Rong = 2000, Cao = 1200, Truc = "Z", TuTruc = "3" },
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaSo, Rong = 2000, Cao = 1200, Truc = "A", TuTruc = "X9" },
                    new CuaKhaiBaoKt { Loai = LoaiCua.CuaSo, Rong = 0, Cao = 1200, Truc = "A", TuTruc = "3" },
                },
            };
            var kq = Dung(ct);
            Assert.False(kq.ThanhCong);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.cua[0].truc");
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.cua[1].tuTruc");
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.cua[2].rong");
        }

        [Fact]
        public void KhuVeSinh_BoTriThietBiTheoMauA01()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc { KhuVeSinh = { new KhuVeSinhKhaiBao { TuTrucNgang = "1", TuTrucDoc = "A", Dai = 6000, Rong = 4000 } } };
            var kt = Dung(ct).MoHinh!.KienTruc;
            var nam = kt.ThietBiVs.Where(t => t.Phong == "WC NAM").ToList();
            var nu = kt.ThietBiVs.Where(t => t.Phong == "WC NỮ").ToList();
            Assert.Contains(nam, t => t.Loai == LoaiThietBiVs.XiBet);
            Assert.Contains(nam, t => t.Loai == LoaiThietBiVs.TieuNam);
            Assert.Contains(nam, t => t.Loai == LoaiThietBiVs.Lavabo);
            Assert.DoesNotContain(nu, t => t.Loai == LoaiThietBiVs.TieuNam);
            Assert.Contains(nu, t => t.Loai == LoaiThietBiVs.ChauGiat);
            Assert.Equal(kt.ThietBiVs.Count(t => t.Loai == LoaiThietBiVs.XiBet), kt.CuaBuong.Count);
            // Thiết bị nằm trong phòng của nó.
            foreach (var t in kt.ThietBiVs)
            {
                var p = kt.Phong.Single(r => r.Ten == t.Phong);
                Assert.InRange(t.Goc.X, p.X0, p.X1);
                Assert.InRange(t.Goc.Y, p.Y0, p.Y1);
            }
        }

        [Fact]
        public void TuongBao_LoiTrucKhongPhaiBien()
        {
            var ct = TroGiup.XuongThep();
            ct.KienTruc = new KienTruc { TuongBao = { new TuongBaoKhaiBao { Truc = "5" } } };
            var kq = Dung(ct);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.tuongBao[0].truc");
        }

        [Fact]
        public void TuongBao_MacDinhBonMatCoGiang()
        {
            var m = Dung(TroGiup.XuongThep()).MoHinh!;
            var bao = m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe).ToList();
            Assert.Equal(new[] { "1", "13", "A", "B" }, bao.Select(w => w.Truc).Distinct().OrderBy(x => x));
            Assert.All(bao, w => { Assert.True(w.CaoXay > 0); Assert.NotEmpty(w.GiangTuong); Assert.All(w.GiangTuong, g => Assert.InRange(g, 1, 8000)); });
        }

        // ───────────── Diện tích phòng ─────────────

        [Fact]
        public void DienTichThongThuy_TruNuaTuongMoiCanh()
        {
            TuongDinhVi T(double x0, double y0, double x1, double y1, double day) => new() { Dau = new Diem2(x0, y0), Cuoi = new Diem2(x1, y1), Day = day };
            var tuong = new[]
            {
                T(0, 0, 6000, 0, 220), T(0, 5000, 6000, 5000, 110),
                T(0, 0, 0, 5000, 220), T(6000, 0, 6000, 5000, 110),
                T(20000, 0, 20000, 5000, 220), // tường xa, không tính
            };
            var r = new PhongDinhVi { X0 = 0, Y0 = 0, X1 = 6000, Y1 = 5000 };
            double s = BoTriKienTruc.DienTichThongThuy(r, tuong);
            Assert.Equal((6000 - 110 - 55) * (5000 - 110 - 55) / 1e6, s, 6);
            // Tường ở tầng khác không tính.
            foreach (var w in tuong) { w.TangTu = 2; w.TangDen = 2; }
            Assert.Equal(30, BoTriKienTruc.DienTichThongThuy(r, tuong), 6);
        }

        [Fact]
        public void VanPhong_PhongDatGanDienTichMongMuon()
        {
            // Kiểm tra độ khớp diện tích với bố cục một ô thang (ô thang thứ hai lấy bớt chỗ của dải phòng – xem test riêng).
            var cg = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau3_btct_18x54_van_phong.json")).CongTrinh!;
            cg.KhoiVanPhong!.SoThang = 1;
            var m = Dung(cg).MoHinh!;
            var ct = m.CongTrinh.KhoiVanPhong!;
            var phong = m.KienTruc.Phong.Where(p => p.DienTichMongMuon > 0).ToList();
            Assert.Equal(ct.Phong.Count, phong.Count);
            Assert.All(phong, p => Assert.InRange((p.DienTich - p.DienTichMongMuon) / p.DienTichMongMuon, -0.3, 0.3));
            Assert.NotNull(m.KienTruc.Thang);
            // Mỗi tầng có hành lang.
            for (int t = 1; t <= ct.SoTang; t++)
            {
                Assert.Contains(m.KienTruc.Phong, p => p.Tang == t && p.LaHanhLang);
            }
            // Phòng cùng tầng không chồng nhau.
            foreach (var g in m.KienTruc.Phong.GroupBy(p => p.Tang))
            {
                var ds = g.ToList();
                for (int i = 0; i < ds.Count; i++)
                    for (int j = i + 1; j < ds.Count; j++)
                    {
                        double ox = System.Math.Min(ds[i].X1, ds[j].X1) - System.Math.Max(ds[i].X0, ds[j].X0);
                        double oy = System.Math.Min(ds[i].Y1, ds[j].Y1) - System.Math.Max(ds[i].Y0, ds[j].Y0);
                        Assert.False(ox > 1 && oy > 1, $"{ds[i].Ten} chồng {ds[j].Ten}");
                    }
            }
        }

        // ───────────── Bản vẽ ─────────────

        public static IEnumerable<object[]> CacTo()
        {
            yield return new object[] { "mau1_thep_1nhip_24x72.json", 0 };
            yield return new object[] { "mau2_thep_2nhip_2x30x120.json", 0 };
            yield return new object[] { "mau3_btct_18x54_van_phong.json", 0 };
            yield return new object[] { "mau3_btct_18x54_van_phong.json", 1 };
            yield return new object[] { "mau3_btct_18x54_van_phong.json", 2 };
        }

        [Theory]
        [MemberData(nameof(CacTo))]
        public void MatBangKienTruc_TuKiemTra_MaCuaDocDuoc(string tep, int tangVp)
        {
            var m = DungMau(tep);
            var c = ChuanBanVe.MacDinh();
            var to = new MatBangKienTruc(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }, null, tangVp == 0 ? null : tangVp).Tao();
            var loi = KiemTraBanVe.KiemTra(to, c);
            Assert.True(loi.Count == 0, string.Join("\n", loi));

            // Mã cửa cao ≥ 2,5 mm trên giấy.
            var ma = to.ThucThe.OfType<Chu>().Where(x => x.Lop == MatBangKienTruc.LopMaCua).ToList();
            Assert.NotEmpty(ma);
            Assert.All(ma, x => Assert.True(x.ChieuCao / to.TyLe >= 2.5 - 1e-9, $"{x.NoiDung}: {x.ChieuCao / to.TyLe} mm"));

            // Mọi cửa chèn từ block theo mã; cửa cùng mã dùng cùng một block.
            var chen = to.ThucThe.OfType<ChenKhoi>().Where(k => k.TenKhoi.StartsWith("NX_CUA_")).ToList();
            Assert.NotEmpty(chen);
            Assert.All(chen, k => Assert.True(to.Khoi.ContainsKey(k.TenKhoi)));
            foreach (var g in chen.GroupBy(k => k.TenKhoi))
                Assert.Single(m.KienTruc.ThongKeCua, n => ThuVienCua.TenKhoi(n.Ma) == g.Key);
            if (tangVp == 0)
            {
                // Cửa chồng nhau theo chiều cao (louver trên cửa sổ…) chỉ chèn một block tại mỗi vị trí, mã các cửa ghi gộp.
                var viTri = m.KienTruc.CuaTang(1).Select(x => (Math.Round(x.Tam.X / 10), Math.Round(x.Tam.Y / 10))).ToHashSet();
                Assert.Equal(viTri, chen.Select(k => (Math.Round(k.ViTri.X / 10), Math.Round(k.ViTri.Y / 10))).ToHashSet());
            }
        }

        [Fact]
        public void ThongKeCua_TuKiemTra()
        {
            var m = DungMau("mau3_btct_18x54_van_phong.json");
            var c = ChuanBanVe.MacDinh();
            var to = new BangThongKeCua(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Tao();
            var loi = KiemTraBanVe.KiemTra(to, c);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
            var chu = to.ThucThe.OfType<Chu>().Select(x => x.NoiDung).ToList();
            Assert.Contains("THỐNG KÊ CỬA", chu);
            foreach (var n in m.KienTruc.ThongKeCua) Assert.Contains(n.Ma, chu);
            Assert.Contains(m.KienTruc.Cua.Count.ToString(), chu);
        }

        [Fact]
        public void ThuVienCua_BlockCongTyTuTepDxf()
        {
            var thuMuc = Path.Combine(Path.GetTempPath(), "nx_tv_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(thuMuc);
            try
            {
                // Block công ty vẽ cho cửa 1000 rộng, tường 200.
                var nguon = new netDxf.DxfDocument();
                var bk = new netDxf.Blocks.Block("CUA_CONG_TY");
                bk.Entities.Add(new netDxf.Entities.Line(new netDxf.Vector2(-500, 0), new netDxf.Vector2(500, 0)));
                bk.Entities.Add(new netDxf.Entities.Line(new netDxf.Vector2(-500, 100), new netDxf.Vector2(-500, 1100)));
                nguon.Blocks.Add(bk);
                nguon.Save(Path.Combine(thuMuc, "cua.dxf"));
                File.WriteAllText(Path.Combine(thuMuc, "thu_vien.json"),
                    "{ \"khoi\": [ { \"loai\": \"CuaThoatHiem\", \"kieu\": \"Canh2\", \"tepDxf\": \"cua.dxf\", \"tenKhoi\": \"CUA_CONG_TY\", \"rongGoc\": 1000, \"dayGoc\": 200 } ] }");
                var tv = ThuVienCua.DocTep(Path.Combine(thuMuc, "thu_vien.json"));

                var m = DungMau("mau1_thep_1nhip_24x72.json");
                var c = ChuanBanVe.MacDinh();
                var to = new MatBangKienTruc(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }, tv).Tao();
                var ma = m.KienTruc.ThongKeCua.Single(n => n.Loai == LoaiCua.CuaThoatHiem).Ma;
                var kv = to.Khoi[ThuVienCua.TenKhoi(ma)];
                Assert.NotNull(kv.NguonNgoai);

                var tep = Path.Combine(thuMuc, "ra.dxf");
                new BoGhiDxf().Ghi(to, c, tep);
                var doc = netDxf.DxfDocument.Load(tep);
                var b = doc.Blocks[ThuVienCua.TenKhoi(ma)];
                var ins = Assert.Single(b.Entities.OfType<netDxf.Entities.Insert>());
                Assert.Equal("TV_CUA_CONG_TY", ins.Block.Name);
                Assert.Equal(1200 / 1000.0, ins.Scale.X, 6); // cửa thoát hiểm 1200 rộng
                // Mọi cửa thoát hiểm trong bản vẽ chèn cùng block này.
                int so = m.KienTruc.Cua.Count(x => x.Ma == ma);
                Assert.Equal(so, doc.Entities.Inserts.Count(i => i.Block.Name == b.Name));
            }
            finally { Directory.Delete(thuMuc, true); }
        }
    }
}
