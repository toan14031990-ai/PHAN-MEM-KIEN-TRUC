using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mốc 3 – luồng A: mái, cao độ, máng xối, ống thoát nước, khe hở cầu trục; mặt bằng mái, mặt đứng, mặt cắt.</summary>
    public class MaiTests
    {
        private static KetQuaDung Dung(CongTrinh ct) => DungMoHinh.Dung(ct);

        private static MoHinhDaDung DungMau(string tep)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        private static CongTrinh VoiMai(CongTrinh ct, MaiKhaiBaoKt mai)
        {
            ct.KienTruc ??= new KienTruc();
            ct.KienTruc.Mai = mai;
            return ct;
        }

        private static double DayMai(MoHinhMai m) => (m.KetCau.XaGoCao + m.DaySongTon) / m.CosAlpha;

        // ───────────── cao độ, độ dốc ─────────────

        [Fact]
        public void HaiMaiDoc_CaoDoTinhTuDinhCotVaDoDoc()
        {
            var kq = Dung(TroGiup.XuongThep(24000, 12, 6000)); // H = 8000, i = 10 %
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var m = kq.MoHinh!.KienTruc.Mai;
            Assert.Equal(DangMai.HaiMaiDoc, m.Dang);
            Assert.Equal(2, m.Mat.Count);
            Assert.Equal(8000, m.Zt(0), 6);          // mặt trên kèo tại trục biên = cao độ đỉnh cột
            Assert.Equal(9200, m.Zt(12000), 6);      // nóc: H + i·B/2
            Assert.Equal(8000, m.Zt(24000), 6);
            Assert.Equal(9200 + DayMai(m), m.DinhMai, 6);
            Assert.Equal(1 / Math.Sqrt(1.01), m.CosAlpha, 9);
            Assert.Equal(8000, m.Moc(TenCaoDo.DinhCot)!.CaoDo, 6);
            Assert.Equal(Math.Round(m.DinhMai), Math.Round(m.Moc(TenCaoDo.DinhMai)!.CaoDo));
            Assert.Equal(0, m.Moc(TenCaoDo.Nen)!.CaoDo);
            // Độ dốc mặt mái đúng i.
            foreach (var f in m.Mat) Assert.Equal(0.10, Math.Abs(f.Zt1 - f.Zt0) / (f.Y1 - f.Y0), 9);
        }

        [Fact]
        public void MotMaiDoc_PhiaThapDau_DinhMaiODauCao()
        {
            var ct = VoiMai(TroGiup.XuongThep(18000, 6, 6000), new MaiKhaiBaoKt { Dang = DangMai.MotMaiDoc, DoDoc = 8 });
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var m = kq.MoHinh!.KienTruc.Mai;
            Assert.Single(m.Mat);
            Assert.Empty(m.Noc);
            Assert.Equal(8000 + 0.08 * 18000, m.Zt(18000), 6);
            Assert.True(m.Zt(m.YMax) > m.Zt(m.YMin));
            Assert.NotNull(m.Moc(TenCaoDo.DinhCotCao));
            Assert.Equal(8000 + 1440, m.Moc(TenCaoDo.DinhCotCao)!.CaoDo, 0);
            // Chỉ một máng xối ở phía thấp.
            var mx = Assert.Single(m.MangXoi);
            Assert.True(mx.Y < 0);
        }

        [Fact]
        public void NhieuNhip_MangXoiGiuaTaiTrucGiua_NocMoiNhip()
        {
            var ct = TroGiup.XuongThep(30000, 10, 6000);
            ct.KhoiNha.Nhip = new List<double> { 30000, 30000 };
            VoiMai(ct, new MaiKhaiBaoKt { Dang = DangMai.NhieuNhipMangXoiGiua });
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var m = kq.MoHinh!.KienTruc.Mai;
            Assert.Equal(DangMai.NhieuNhipMangXoiGiua, m.Dang);
            Assert.Equal(new[] { 15000.0, 45000.0 }, m.Noc.OrderBy(x => x));
            Assert.Equal(8000 + 1500, m.Zt(15000), 6);
            Assert.Equal(8000, m.Zt(30000), 6);
            Assert.Equal(3, m.MangXoi.Count);
            var giua = Assert.Single(m.MangXoi, x => x.Giua);
            Assert.Equal(30000, giua.Y, 6);
            Assert.Equal(2, m.MangXoi.Count(x => !x.Giua));
        }

        [Fact]
        public void RangCua_MoiNhipMotMatDoc()
        {
            var ct = VoiMai(TroGiup.XuongThep(12000, 6, 6000), new MaiKhaiBaoKt { Dang = DangMai.RangCua, DoDoc = 20 });
            ct.KhoiNha.Nhip = new List<double> { 12000, 12000, 12000 };
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var m = kq.MoHinh!.KienTruc.Mai;
            Assert.Equal(3, m.Mat.Count);
            Assert.All(m.Mat, f => Assert.True(f.Zt1 > f.Zt0)); // cùng hướng dốc
            Assert.Equal(8000 + 0.2 * 12000, m.Zt(11999), 0);
        }

        [Theory]
        [InlineData(LoaiTonMai.SongVuong, 3, true)]   // tối thiểu 5 %
        [InlineData(LoaiTonMai.SongVuong, 5, false)]
        [InlineData(LoaiTonMai.SongTron, 8, true)]    // tối thiểu 8,7 %
        [InlineData(LoaiTonMai.KlipLok, 3, false)]    // tối thiểu 1,7 %
        [InlineData(LoaiTonMai.SeamLock, 1.5, true)]
        public void DoDocNhoHonToiThieuTheoLoaiTon_CanhBao(LoaiTonMai ton, double i, bool canhBao)
        {
            var ct = VoiMai(TroGiup.XuongThep(24000, 6, 6000), new MaiKhaiBaoKt { DoDoc = i, Ton = new TonMaiKhaiBao { Loai = ton } });
            var kq = Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            bool co = kq.ThongBao.Any(t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.mai.doDoc" && t.NoiDung.Contains("tối thiểu"));
            Assert.Equal(canhBao, co);
        }

        [Fact]
        public void DoDocKhongHopLe_BaoLoi()
        {
            var kq = Dung(VoiMai(TroGiup.XuongThep(), new MaiKhaiBaoKt { DoDoc = 0 }));
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.DuongDan == "kienTruc.mai.doDoc");
        }

        [Fact]
        public void Seno_DinhSenoCaoHonMepMai_CaoDoKhop()
        {
            var m = DungMau("mau3_btct_18x54_van_phong.json").KienTruc.Mai;
            Assert.Equal(KieuDiemMai.Seno, m.DiemMai);
            var sn = m.Moc(TenCaoDo.DinhSeno)!.CaoDo;
            Assert.True(sn > m.Zs(m.YMin), "đỉnh sênô phải che được mép mái");
            Assert.True(sn > m.CaoDoDinhCot);
            // Máng xối nằm trong tường sênô.
            Assert.All(m.MangXoi, x => Assert.InRange(x.Y, -m.KetCau.XaGoCao - 1000, 18000 + 1000));
        }

        // ───────────── máng xối, ống thoát nước ─────────────

        [Fact]
        public void OngThoatNuoc_TheoDienTichVaKhoangCach()
        {
            var m = Dung(TroGiup.XuongThep(24000, 12, 6000)).MoHinh!.KienTruc.Mai; // 24 × 72 m, mặc định ≤ 200 m²/ống, ≤ 24 m
            Assert.Equal(2, m.MangXoi.Count);
            foreach (var mx in m.MangXoi)
            {
                double dai = mx.X1 - mx.X0;
                int canTheoDienTich = (int)Math.Ceiling(mx.DienTichThu / 200 - 1e-9);
                int canTheoKhoangCach = (int)Math.Ceiling(dai / 24000 - 1e-9);
                Assert.Equal(Math.Max(canTheoDienTich, canTheoKhoangCach), mx.Ong.Count);
                Assert.True(mx.DienTichThu / mx.Ong.Count <= 200 + 1e-6);
                var xs = mx.Ong.Select(o => o.X).OrderBy(x => x).ToList();
                for (int k = 1; k < xs.Count; k++) Assert.True(xs[k] - xs[k - 1] <= 24000 + 1e-6, $"khoảng cách ống {xs[k] - xs[k - 1]}");
                Assert.Contains("200", mx.CanCu); // căn cứ ghi rõ
            }
            // Diện tích thu nước của các máng bằng diện tích mái.
            Assert.Equal(m.DienTichMai, m.MangXoi.Sum(x => x.DienTichThu), 0);
            Assert.Equal(10, m.Ong.Count);
        }

        [Fact]
        public void OngThoatNuoc_CauHinhNguoiDung_GiamSoOng()
        {
            var ct = TroGiup.XuongThep(24000, 12, 6000);
            ct.KienTruc = new KienTruc { OngThoatNuoc = new OngThoatNuocKhaiBao { DuongKinh = 140, DienTichToiDa = 400, KhoangCachToiDa = 36000 } };
            var m = Dung(ct).MoHinh!.KienTruc.Mai;
            foreach (var mx in m.MangXoi)
            {
                int can = Math.Max((int)Math.Ceiling(mx.DienTichThu / 400 - 1e-9), (int)Math.Ceiling((mx.X1 - mx.X0) / 36000 - 1e-9));
                Assert.Equal(can, mx.Ong.Count);
                Assert.All(mx.Ong, o => Assert.Equal(140, o.DuongKinh));
            }
            Assert.True(m.Ong.Count < 10);
        }

        [Fact]
        public void MangXoi_DoDocDayVaCaoDoMieng()
        {
            var m = Dung(TroGiup.XuongThep(24000, 12, 6000)).MoHinh!.KienTruc.Mai;
            foreach (var mx in m.MangXoi)
            {
                Assert.Equal(0.5, mx.DoDoc, 9);
                // Miệng máng thấp hơn mép tôn tại vị trí máng.
                Assert.True(mx.CaoDoMieng <= m.Zs(mx.Y) + 1);
            }
        }

        // ───────────── khe hở cầu trục ─────────────

        private static CongTrinh CoCauTruc(double ray, double lambda = 1000, double? hk = null)
        {
            var ct = TroGiup.XuongThep(24000, 12, 6000);
            ct.CauTruc.Add(new CauTruc { Nhip = 1, SucNang = 10, NhipCauTruc = 24000 - 2 * lambda, CaoDoDinhRay = ray, TimRayDenTruc = lambda, ChieuCaoGabarit = hk });
            return ct;
        }

        [Fact]
        public void CauTruc_KheHoDuocThongBao_CaoDoRayVaVaiCot()
        {
            var kq = Dung(CoCauTruc(5000));
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan.StartsWith("cauTruc[0]"));
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.ThongTin && t.DuongDan == "cauTruc[0]" && t.NoiDung.Contains("Khe hở cầu trục"));
            var m = kq.MoHinh!.KienTruc.Mai;
            Assert.Equal(5000, m.Moc(TenCaoDo.DinhRay)!.CaoDo);
            Assert.Equal(5000 - kq.MoHinh.QuyTacKienTruc.CauTruc.ChieuCaoRay - 500, m.Moc(TenCaoDo.VaiCot)!.CaoDo);
        }

        [Fact]
        public void CauTruc_KheHoDungKhongDu_CanhBao()
        {
            // Ray + Hk (1900 với 10 T) gần chạm đáy kèo/nách: 8000 − 900 nách − 1900 = 5200 ⇒ ray 5200 không đủ 100.
            var kq = Dung(CoCauTruc(5200));
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "cauTruc[0].caoDoDinhRay" && t.NoiDung.Contains("Khe hở"));
        }

        [Fact]
        public void CauTruc_KheHoNgangKhongDu_CanhBao()
        {
            var kq = Dung(CoCauTruc(5000, lambda: 400)); // λ 400 − B1 230 < bề rộng cột + 60
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "cauTruc[0].timRayDenTruc");
        }

        [Fact]
        public void CauTruc_HkNguoiDungNhap_DuocDung()
        {
            var a = Dung(CoCauTruc(5000, hk: 1000));
            var b = Dung(CoCauTruc(5000, hk: 2700));
            Assert.DoesNotContain(a.ThongBao, t => t.DuongDan == "cauTruc[0].caoDoDinhRay");
            Assert.Contains(b.ThongBao, t => t.DuongDan == "cauTruc[0].caoDoDinhRay");
        }

        // ───────────── cửa trời, tấm lấy sáng ─────────────

        [Fact]
        public void CuaTroi_KhopGiuaMoHinhMaiVaMatBang()
        {
            var m = DungMau("mau2_thep_2nhip_2x30x120.json");
            var mai = m.KienTruc.Mai;
            Assert.NotEmpty(mai.CuaTroi);
            Assert.Equal(80, m.KienTruc.Cua.Count(c => c.Loai == LoaiCua.CuaTroi));
            foreach (var c in mai.CuaTroi)
            {
                Assert.Contains(mai.Noc, n => Math.Abs(n - c.YTim) < 1); // chỉ trên nóc
                Assert.Equal(c.ZChan + c.Cao, c.ZDiem, 0); // lá chớp cao đúng khai báo
                Assert.True(c.ZDinh > c.ZDiem && c.ZDiem > c.ZChan);
            }
            Assert.Equal(Math.Round(mai.CuaTroi.Max(c => c.ZDinh)), mai.Moc(TenCaoDo.DinhCuaTroi)!.CaoDo, 0);
            // Cửa trời trên mặt bằng nằm đúng dải cửa trời của mái.
            foreach (var c in m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaTroi))
                Assert.Contains(mai.CuaTroi, t => Math.Abs(Math.Abs(c.Tam.Y - t.YTim) - t.Rong / 2) < 1);
        }

        [Fact]
        public void TamLaySang_TheoTyLe()
        {
            var m = DungMau("mau1_thep_1nhip_24x72.json").KienTruc.Mai;
            Assert.NotEmpty(m.TamLaySang);
            Assert.InRange(m.TyLeLaySangThucTe, 4.5, 7.5);
        }

        // ───────────── bản vẽ ─────────────

        public static IEnumerable<object[]> CacMau() => new[]
        {
            new object[] { "mau1_thep_1nhip_24x72.json" },
            new object[] { "mau2_thep_2nhip_2x30x120.json" },
            new object[] { "mau3_btct_18x54_van_phong.json" },
        };

        private static List<ToBanVe> CacToMoc3(MoHinhDaDung m, ChuanBanVe c, string kho = "A1")
        {
            var tc = new TuyChonMatBang { Ngay = "01/01/2027", KhoGiay = kho };
            var ds = new List<ToBanVe> { new MatBangMai(m, c, tc).Tao() };
            for (int i = 0; i < m.KienTruc.MatDung.Count; i++) ds.Add(new MatDung(m, c, tc, i).Tao());
            for (int i = 0; i < m.KienTruc.MatCat.Count; i++) ds.Add(new MatCat(m, c, tc, i).Tao());
            return ds;
        }

        [Theory]
        [MemberData(nameof(CacMau))]
        public void BanVeMoc3_TuKiemTraKhongLoi(string tep)
        {
            var m = DungMau(tep);
            var c = ChuanBanVe.MacDinh();
            var ds = CacToMoc3(m, c);
            Assert.Equal(1 + 4 + 2, ds.Count);
            foreach (var to in ds)
            {
                var loi = KiemTraBanVe.KiemTra(to, c);
                Assert.True(loi.Count == 0, to.Ten + ":\n" + string.Join("\n", loi));
            }
        }

        /// <summary>Mọi mốc cao độ ghi trên mặt đứng, mặt cắt đều lấy từ một mô hình: cùng tên thì cùng giá trị.</summary>
        [Theory]
        [MemberData(nameof(CacMau))]
        public void CaoDo_KhopGiuaMatDungVaMatCat(string tep)
        {
            var m = DungMau(tep);
            var c = ChuanBanVe.MacDinh();
            var moc = m.KienTruc.Mai.CaoDo.GroupBy(x => x.Ten).ToDictionary(g => g.Key, g => g.Select(x => Math.Round(x.CaoDo)).ToList());
            int dem = 0;
            double Doc(string so) => double.Parse(so.Replace("±", ""), CultureInfo.InvariantCulture) * 1000;
            var tatCa = moc.Values.SelectMany(v => v).ToHashSet();
            foreach (var to in CacToMoc3(m, c).Skip(1))
            {
                // Mốc chính bên trái chỉ ghi số như bản vẽ mẫu; mốc phụ bên phải ghi số kèm tên.
                var so = to.ThucThe.OfType<Chu>().Where(x => x.Lop == "KT-COTCAO-CHU").ToList();
                Assert.True(so.Count >= 4, to.Ten);
                foreach (var chu in so) { Assert.Contains(Math.Round(Doc(chu.NoiDung)), tatCa); dem++; }
                foreach (var ten in new[] { TenCaoDo.DinhMai, TenCaoDo.DinhCot })
                    Assert.Contains(so, x => moc[ten].Contains(Math.Round(Doc(x.NoiDung))));
                foreach (var chu in to.ThucThe.OfType<Chu>().Where(x => x.NoiDung.Length > 7 && x.NoiDung[0] is '+' or '±'))
                {
                    int sp = chu.NoiDung.IndexOf(' ');
                    if (sp < 0) continue;
                    foreach (var ten in chu.NoiDung.Substring(sp + 1).Split(", "))
                        if (moc.TryGetValue(ten, out var v)) Assert.Contains(Math.Round(Doc(chu.NoiDung.Substring(0, sp))), v);
                }
            }
            Assert.True(dem > 10);
        }

        /// <summary>Mặt cắt trình bày như bản vẽ mẫu: ký hiệu lớp M1, n1, tên xưởng, độ dốc, bảng cấu tạo; cầu trục, giằng vẫn đủ.</summary>
        [Fact]
        public void MatCat_KhopKyHieuMatBang_VaTheoMau()
        {
            var m = DungMau("mau1_thep_1nhip_24x72.json");
            var c = ChuanBanVe.MacDinh();
            Assert.Equal(new[] { "A-A", "B-B" }, m.KienTruc.MatCat.Select(x => x.Ten));
            for (int i = 0; i < 2; i++)
            {
                var to = new MatCat(m, c, new TuyChonMatBang(), i).Tao();
                Assert.Equal($"MẶT CẮT {m.KienTruc.MatCat[i].Ten}", to.Ten);
                var chu = to.ThucThe.OfType<Chu>().ToList();
                foreach (var ma in new[] { "M1", "n1" })
                {
                    Assert.Contains(chu, x => x.Lop == "KT-KYHIEU-LOP" && x.NoiDung == ma);
                    Assert.Contains(chu, x => x.Lop != "KT-KYHIEU-LOP" && x.NoiDung == ma); // dòng trong bảng cấu tạo
                }
                Assert.Contains(chu, x => x.NoiDung == "XƯỞNG SẢN XUẤT");
                Assert.Contains(chu, x => x.NoiDung == "CẤU TẠO");
                Assert.DoesNotContain(chu, x => x.Lop == "KT-CHITIET");
            }
            // Mặt cắt dọc có giằng cột.
            Assert.Contains(new MatCat(m, c, new TuyChonMatBang(), 0).Tao().ThucThe, t => t.Lop == "KT-GIANG");
            // Mặt cắt ngang có cầu trục, ray, vai cột, độ dốc mái.
            var mc = new MatCat(m, c, new TuyChonMatBang(), 1).Tao();
            Assert.Contains(mc.ThucThe, t => t.Lop == "KT-CAUTRUC-MC");
            var nd = mc.ThucThe.OfType<Chu>().Select(x => x.NoiDung).ToList();
            Assert.Contains(nd, s => s.StartsWith("+") && s.Contains(TenCaoDo.DinhRay));
            Assert.Contains(nd, s => s.StartsWith("+") && s.Contains(TenCaoDo.VaiCot));
            Assert.Equal(2, nd.Count(s => s == "SLOPE i=10%"));
        }

        /// <summary>Mặt bằng mái và mặt đứng theo bản vẽ mẫu: canopy trên mọi cửa xe, thang lên mái, ống thoát nước có đường dẫn; mặt đứng không ghi mã cửa.</summary>
        [Fact]
        public void MaiVaMatDung_TheoMau()
        {
            var m = DungMau("mau5_btct_2tang_78x33.json");
            var c = ChuanBanVe.MacDinh();
            Assert.Empty(m.KheNhiet);
            Assert.DoesNotContain(m.Cot, x => x.TaiKheNhiet);
            var ds = CacToMoc3(m, c);
            Assert.All(ds, to => Assert.Empty(KiemTraBanVe.KiemTra(to, c)));
            var mai = ds[0];
            Assert.Equal("MẶT BẰNG KIẾN TRÚC MÁI", mai.Ten);
            int cuaXe = m.KienTruc.Cua.Count(x => x.LaCuaXe && x.Tang == 1);
            Assert.Equal(cuaXe, PhuKienMau.Canopy(m, c).Count);
            Assert.Equal(cuaXe, mai.ThucThe.OfType<DaTuyen>().Count(d => d.Lop == "KT-CANOPY" && d.Kin));
            // Thang lên mái là block ở mọi tờ, không có nét rời.
            Assert.Contains(mai.ThucThe.OfType<ChenKhoi>(), k => k.TenKhoi == "NX_THANGMAI_MB");
            Assert.Contains(ds, to => to.ThucThe.OfType<ChenKhoi>().Any(k => k.TenKhoi.StartsWith("NX_THANGMAI_DUNG_")));
            Assert.Contains(ds, to => to.ThucThe.OfType<ChenKhoi>().Any(k => k.TenKhoi.StartsWith("NX_THANGMAI_BEN_")));
            Assert.All(ds, to => Assert.DoesNotContain(to.ThucThe, t => t.Lop == "KT-THANGSAT" && t is not ChenKhoi));
            Assert.Contains(mai.ThucThe.OfType<Chu>(), x => x.NoiDung.StartsWith("ỐNG THOÁT NƯỚC MÁI"));
            var maCua = m.KienTruc.Cua.Select(x => x.Ma).ToHashSet();
            var tieuDe = new[] { "TƯỜNG PANEL EPS", "TƯỜNG XÂY GẠCH, CAO 1100MM" };
            foreach (var to in ds.Skip(1).Take(4))
            {
                var chu = to.ThucThe.OfType<Chu>().Select(x => x.NoiDung).ToList();
                Assert.All(tieuDe, t => Assert.Contains(chu, x => x.StartsWith(t)));
                Assert.DoesNotContain(chu, x => maCua.Contains(x));
            }
            // Thang lên mái nhìn chính diện ở đúng một mặt dọc nhà.
            Assert.Single(ds.Skip(1).Take(4), to => to.ThucThe.OfType<Chu>().Any(x => x.NoiDung == "THANG THÉP LÊN MÁI"));
        }

        /// <summary>Gộp cả bộ vào một tệp: đủ đối tượng của từng tờ, các tờ không đè nhau, block trùng tên có cùng nội dung.</summary>
        [Theory]
        [InlineData("A1")]
        [InlineData("A3")]
        public void GhiGop_DuDoiTuong_KhongDeNhau(string kho)
        {
            var m = DungMau("mau5_btct_2tang_78x33.json");
            var c = ChuanBanVe.MacDinh();
            var tc = new TuyChonMatBang { Ngay = "01/01/2027", KhoGiay = kho };
            var mb = new List<ToBanVe> { new MatBangKienTruc(m, c, tc).Tao(), new MatBangKienTruc(m, c, tc) { TangXuong = 2 }.Tao() };
            var khac = CacToMoc3(m, c, kho);
            mb.Add(khac[0]);
            var hang = new List<IReadOnlyList<ToBanVe>> { mb, khac.Skip(1).Take(4).ToList(), khac.Skip(5).ToList() };
            var ghi = new NhaXuong.Drawing.BoGhi.BoGhiDxf();
            int Dem(netDxf.DxfDocument d) => d.Entities.All.Count();
            Assert.Equal(hang.SelectMany(h => h).Sum(t => Dem(ghi.TaoTaiLieu(t, c))), Dem(ghi.TaoTaiLieuGop(hang, c)));

            var xep = NhaXuong.Drawing.BoGhi.BoGhiDxf.XepGop(hang);
            Assert.Equal(new Diem(0, 0), xep[0].Dich);
            var hop = xep.Select(x => { double x0 = x.To.GocGiay.X + x.Dich.X, y0 = x.To.GocGiay.Y + x.Dich.Y; return new Hop(x0, y0, x0 + x.To.RongGiay * x.To.TyLe, y0 + x.To.CaoGiay * x.To.TyLe); }).ToList();
            for (int i = 0; i < hop.Count; i++)
                for (int j = i + 1; j < hop.Count; j++) Assert.False(hop[i].Cat(hop[j]), $"tờ {i} đè tờ {j}");

            string Khoi(KhoiVe k) => string.Join("|", k.ThucThe.Select(t => t.Lop + (t is ToMau h ? $"{h.Mau}{h.TyLeMau}" + string.Join(";", h.Bien) : t is DaTuyen d ? string.Join(";", d.Dinh) : t.GetType().Name)));
            foreach (var g in hang.SelectMany(h => h).SelectMany(t => t.Khoi).GroupBy(k => k.Key))
                Assert.Single(g.Select(k => Khoi(k.Value)).Distinct());
        }

        /// <summary>Mặt cắt theo mẫu xưởng: sàn có hatch bê tông, kèo thép 3 đoạn mỗi mái dốc nối bích bu lông, xà gồ Z, cửa đóng block.</summary>
        [Fact]
        public void MatCat_SanBeTong_KeoTheoMau_CuaDongKhoi()
        {
            var m = DungMau("mau5_btct_2tang_78x33.json");
            var c = ChuanBanVe.MacDinh();
            Assert.True(m.KienTruc.Mai.KetCau.KeoThep);
            int i = m.KienTruc.MatCat.FindIndex(k => k.CatNgang);
            var to = new MatCat(m, c, null, i).Tao();
            int Dem(string ten) => to.ThucThe.OfType<ChenKhoi>().Count(k => k.TenKhoi == ten);
            Assert.Equal(4, Dem("NX_KEO_NOI_TREN"));   // hai mái dốc, mỗi mái 3 đoạn
            Assert.Equal(4, Dem("NX_KEO_NOI_DUOI"));
            Assert.Equal(1, Dem("NX_KEO_DINH_TREN"));
            Assert.Equal(2, Dem("NX_XAGO_BIEN"));
            Assert.InRange(Dem("NX_XAGO_Z"), 24, 28);
            double zSan = m.KienTruc.NhieuTang!.San[0].Z;
            Assert.Contains(to.ThucThe.OfType<ToMau>(), h => h.Mau == MauToMau.BeTong && Hop.BaoQuanh(h.Bien) is var b && Math.Abs(b.YMax - zSan) < 1 && b.Rong > 25000);
            // Mặt cắt đi qua buồng thang: có vế, chiếu nghỉ tô bê tông nằm giữa các sàn, trong phạm vi buồng.
            var buong = m.KienTruc.NhieuTang.Buong.Single(b => !b.LaThangMay && m.KienTruc.MatCat[i].ToaDo > b.X0 && m.KienTruc.MatCat[i].ToaDo < b.X1);
            Assert.True(to.ThucThe.OfType<ToMau>().Count(h => h.Mau == MauToMau.BeTong && Hop.BaoQuanh(h.Bien) is var b && b.YMin > -1 && b.YMax < zSan - 1 && b.Rong < buong.Y1 - buong.Y0) >= 2);
            Assert.DoesNotContain(to.ThucThe.OfType<DaTuyen>(), d => d.Lop.StartsWith("KT-MD-CUA"));
            Assert.Contains(to.ThucThe.OfType<ChenKhoi>(), k => k.TenKhoi.StartsWith("NX_CUADUNG_"));

            // Bu lông neo: hai hàng ở mỗi đầu cột, thân nằm trọn trong bề rộng bản đế của cột.
            var neo = to.ThucThe.OfType<ChenKhoi>().Where(k => k.TenKhoi == "NX_BULONG_NEO_M24").ToList();
            Assert.Equal(2 * m.LuoiTruc.TrucDocChinh.Count(), neo.Count);
            int doc = m.KienTruc.MatCat.FindIndex(k => !k.CatNgang);
            var toDoc = new MatCat(m, c, null, doc).Tao();
            Assert.Equal(2 * m.LuoiTruc.TrucNgangChinh.Count(), toDoc.ThucThe.OfType<ChenKhoi>().Count(k => k.TenKhoi == "NX_BULONG_NEO_M24"));
        }

        /// <summary>Khung thép: chân cột có bu lông neo, đầu kèo bắt bích vào cột, máng nước không lấn vào tấm bao che.</summary>
        [Fact]
        public void MatCat_KhungThep_CoBuLong_MangNgoaiTuong()
        {
            var m = DungMau("mau2_thep_2nhip_2x30x120.json");
            var to = new MatCat(m, ChuanBanVe.MacDinh(), null, m.KienTruc.MatCat.FindIndex(k => k.CatNgang)).Tao();
            int Dem(string ten) => to.ThucThe.OfType<ChenKhoi>().Count(k => k.TenKhoi == ten);
            // Mỗi chân cột hai hàng bu lông neo, móc nằm đúng chiều sâu chôn của mô hình kết cấu
            Assert.Equal(2 * m.LuoiTruc.TrucDocChinh.Count(), to.ThucThe.OfType<DaTuyen>().Count(d => d.Lop == "KT-KETCAU" && !d.Kin
                && m.KetCau.Cot.Any(c => c.ChanCot != null && Math.Abs(d.Dinh.Min(p => p.Y) - (m.KetCau.ZMatMong - c.ChanCot.ChieuDaiNeo - c.ChanCot.DuongKinh / 2)) < 1)));
            Assert.Equal(4, Dem("NX_KEO_COT_TREN"));
            Assert.Equal(4, Dem("NX_KEO_COT_DUOI"));
            double bc = m.CongTrinh.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0;
            var bien = m.KienTruc.Mai.MangXoi.OrderBy(x => x.Y).First();
            Assert.True(bien.Y + bien.Rong / 2 <= -bc + 1);
        }

        /// <summary>Khổ A3 theo bản vẽ mẫu: chữ kỹ thuật và kích thước 1,5 mm, tên bản vẽ 3,5 mm trên giấy in; tỷ lệ tự chọn; hình trong mô hình vẫn 1:1.</summary>
        [Fact]
        public void KhoA3_CoChu15_TieuDe35()
        {
            var m = DungMau("mau5_btct_2tang_78x33.json");
            var c = ChuanBanVe.MacDinh();
            var ds = CacToMoc3(m, c, "A3");
            ds.Insert(0, new MatBangKienTruc(m, c, new TuyChonMatBang { KhoGiay = "A3" }).Tao());
            foreach (var to in ds)
            {
                Assert.Equal(420, to.RongGiay, 6); Assert.Equal(297, to.CaoGiay, 6);
                Assert.InRange(to.TyLe, 100, 270);
                Assert.Equal(1.5, to.CoChuKichThuoc!.Value, 6);
                foreach (var t in to.ThucThe.OfType<Chu>().Where(t => t.VaiTro != VaiTroChu.DauTruc))
                {
                    double h = t.ChieuCao / to.TyLe;
                    Assert.True(Math.Abs(h - 1.5) < 0.01 || to.Ten.Contains(t.NoiDung) && Math.Abs(h - 3.5) < 0.01, $"{to.Ten}: \"{t.NoiDung}\" cao {h:0.00} mm");
                }
                Assert.Contains(to.ThucThe.OfType<Chu>(), t => t.VaiTro == VaiTroChu.TieuDe && Math.Abs(t.ChieuCao / to.TyLe - 3.5) < 0.01);
                Assert.Contains(to.ThucThe.OfType<Chu>(), t => t.NoiDung == $"TỶ LỆ 1:{to.TyLe}");
                Assert.Empty(NhaXuong.Drawing.BoCuc.KiemTraBanVe.KiemTra(to, c));
            }
            Assert.Throws<ArgumentException>(() => new MatDung(m, c, new TuyChonMatBang { KhoGiay = "A3", TyLe = 123 }, 0).Tao());
        }

        [Theory]
        [InlineData(5000, 1)]
        [InlineData(10000, 2)]
        [InlineData(16500, 3)]
        [InlineData(30000, 3)]
        [InlineData(45000, 4)]
        public void Keo_ChiaDoan_KhongQua12m(double dai, int soDoan)
        {
            var moc = MatCat.ViTriNoi(dai).Prepend(0).Append(1).ToList();
            Assert.Equal(soDoan, moc.Count - 1);
            for (int i = 1; i < moc.Count; i++) Assert.True((moc[i] - moc[i - 1]) * dai <= 12000);
        }

        [Theory]
        [InlineData(1200, 1)]
        [InlineData(1500, 1)]
        [InlineData(1600, 2)]
        public void CuaDi_MotCanhDuoi1600(double rong, int soCanh)
        {
            foreach (var l in new[] { LoaiCua.CuaDi2Canh, LoaiCua.CuaThoatHiem }) Assert.Equal(soCanh == 2, CuaDinhVi.LaHaiCanh(l, rong));
            var k = ThuVienCua.MacDinh().TaoKhoi(new NhomCua { Ma = "X", Loai = LoaiCua.CuaThoatHiem, Rong = rong, Cao = 2200, Day = 220 }, 1200);
            Assert.Equal(soCanh, k.ThucThe.OfType<CungTron>().Count());
        }
    }
}
