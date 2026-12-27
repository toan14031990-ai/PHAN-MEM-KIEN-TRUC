using System;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.LapDuToan;
using NhaXuong.DuToan.MoHinh.Xuat;
using Xunit;
using static NhaXuong.DuToan.MoHinh.Tests.DuToanKienTrucTests;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    /// <summary>Mốc 10: dự toán tổng hợp toàn bộ công trình từ mô hình đã thiết kế (bộ KC mốc 8).</summary>
    public class DuToanTongHopTests
    {
        internal static MoHinhDaDung DungDaThietKe(string ten)
        {
            var doc = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", "da_thiet_ke", ten + "_KC_A1_DA-THIET-KE.json"));
            var kq = DungMoHinh.Dung(doc.CongTrinh!);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        private static string Tep(params string[] p) => Path.Combine(new[] { AppContext.BaseDirectory, "mau" }.Concat(p).ToArray());

        internal static BangKhoiLuong BocToanBo(MoHinhDaDung m, CauHinhDuToanKt ch)
        {
            var kl = BocKhoiLuongKetCau.Boc(m, ch);
            kl.Gop(BocKhoiLuongKienTruc.Boc(m, ch));
            kl.ThuTu = PhanDuToan.ThuTuHangMuc;
            kl.GanPhan();
            return kl;
        }

        internal static KetQuaDuToan LapToanBo(string ten, bool buGia = false)
        {
            var ch = CauHinhDuToanKt.MacDinh();
            var m = DungDaThietKe(ten);
            var kl = BocToanBo(m, ch);
            var hh = BangGiaVatTu.Doc(Tep("dinh_muc", "bang_gia_chung_gia_lap.csv"));
            BaoGiaBoSung.Gop(hh, Tep("du_toan_moc10", "bao_gia_bo_sung_gia_lap.csv"));
            if (!buGia) return LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(BangTraDinhMuc.MacDinh()), hh, DonGiaNcMay.MacDinh(), ch, toanBo: true);
            var goc = BangGiaVatTu.Doc(Tep("du_toan_moc10", "bang_gia_ky_goc_2026-07_gia_lap.csv"), ky: "2026-07");
            BaoGiaBoSung.Gop(goc, Tep("du_toan_moc10", "bao_gia_bo_sung_gia_lap.csv"));
            return LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(BangTraDinhMuc.MacDinh()), goc, DonGiaNcMay.MacDinh(), ch, hh, "2026-07", true);
        }

        private static double Kl(BangKhoiLuong b, Func<DongKhoiLuong, bool> f) => b.SapXep().Where(f).Sum(d => d.KhoiLuong);

        // ───────────── khối lượng khớp bảng thống kê bản vẽ KC ─────────────

        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau2)]
        [InlineData(Mau3)]
        public void ThepHinhVaCotThep_KhopBangThongKeBanVe(string ten)
        {
            var m = DungDaThietKe(ten);
            var kl = BocKhoiLuongKetCau.Boc(m, CauHinhDuToanKt.MacDinh());
            double cotThep = kl.SapXep().Where(d => d.MoTa.Contains("cốt thép")).Sum(d => d.DienGiai.Where(x => x.Nguon != "HAMLUONG" && !x.NoiDung.Contains("lồng thép đầu cọc")).Sum(x => x.GiaTri));
            Assert.InRange(cotThep - m.KetCau.ThongKeCotThep.Sum(t => t.TongKg) / 1000, -0.002, 0.002);   // làm tròn 0,1 kg mỗi dòng diễn giải
            // Thép hình: dòng sản xuất (cột, kèo, dầm cầu trục, giằng) + lắp xà gồ + ray, không kể bản mã ước tính.
            double thep = kl.SapXep().Where(d => d.HangMuc is HangMucKc.ThepKhung or HangMucKc.ThepMai && d.DonVi == "tấn"
                                                 && (d.MoTa.StartsWith("Sản xuất") || d.MoTa.StartsWith("Lắp dựng xà gồ") || d.MoTa.StartsWith("Cung cấp, lắp đặt ray")))
                .Sum(d => d.DienGiai.Where(x => x.Nguon is not ("lien-ket" or "CAUTHANG")).Sum(x => x.GiaTri));
            Assert.InRange(thep - m.KetCau.ThongKeThepHinh.Where(d => !d.CauKien.StartsWith("Bu lông")).Sum(d => d.TongKg) / 1000, -0.002, 0.002);
            Assert.True(m.KetCau.TietDienDaTinh);
        }

        /// <summary>Lanh tô: bê tông, thép trong dự toán bằng số trên tờ chi tiết; khối xây trừ đúng phần lanh tô chiếm chỗ.</summary>
        [Theory]
        [InlineData(Mau1)]
        [InlineData(Mau3)]
        public void LanhTo_VaoDuToan_KhongTinhTrung(string ten)
        {
            var m = DungDaThietKe(ten); var ch = CauHinhDuToanKt.MacDinh(); var lt = m.KetCau.LanhTo;
            Assert.NotEmpty(lt);
            double Tong(BangKhoiLuong b, string dau, string noiDung) => b.Dong.Where(d => d.MoTa.StartsWith(dau)).Sum(d => d.DienGiai.Where(x => x.NoiDung.StartsWith(noiDung)).Sum(x => x.GiaTri));
            var kc = BocKhoiLuongKetCau.Boc(m, ch);
            Assert.Equal(lt.Sum(l => l.BeTong), Tong(kc, "Bê tông", "Lanh tô"), 3);
            Assert.Equal(lt.Sum(l => l.KgThep) / 1000, Tong(kc, "Sản xuất, lắp dựng cốt thép", "Lanh tô"), 4);
            Assert.True(Tong(kc, "Ván khuôn", "Lanh tô") > 0);
            double xay = Tong(BocKhoiLuongKienTruc.Boc(m, ch), "Xây tường", ""), vLt = lt.Sum(l => l.Cua.Sum(l.ChiemXay));
            lt.Clear();
            Assert.Equal(vLt, Tong(BocKhoiLuongKienTruc.Boc(m, ch), "Xây tường", "") - xay, 3);
        }

        [Fact]
        public void KhungBtct3Tang_BocDuDamSanVaCotTungTang()
        {
            var ct = NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(NhaXuong.Core.NhapNhanh.ThuVienMau.MacDinh().Tim("B3T-60x90")!.ThongSo).CongTrinh;
            var ten = BocKhoiLuongKetCau.Boc(NhaXuong.Core.QuyTac.DungMoHinh.Dung(ct).MoHinh!, CauHinhDuToanKt.MacDinh()).SapXep().Where(d => d.KhoiLuong > 0)
                .SelectMany(d => d.DienGiai.Select(g => g.NoiDung).Append(d.MoTa)).ToList();
            for (int tang = 2; tang <= 3; tang++)
                foreach (var dam in new[] { "dầm chính", "dầm phụ" }) Assert.Contains(ten, t => t.StartsWith($"Dầm sàn tầng {tang} – {dam}"));
            for (int tang = 1; tang <= 3; tang++) Assert.Contains(ten, t => t.Contains("Cột") && t.Contains($"tầng {tang}"));
            // Dầm sàn phải ra mã xà dầm (không phải mã sàn); ván khuôn dầm sàn không bị dầm mái cao trên 16 m kéo khỏi mã AF.83311.
            var goc = Path.Combine(Path.GetTempPath(), "b3t_" + Guid.NewGuid().ToString("N"), "b.xlsx");
            var dong = XuatDuToanMoHinh.Xuat(NhaXuong.Core.QuyTac.DungMoHinh.Dung(ct).MoHinh!, goc).DuToan.Dong;
            Directory.Delete(Path.GetDirectoryName(goc)!, true);
            string[] Ma(string dau) => dong.Where(d => d.KhoiLuong.MoTa.StartsWith(dau) && d.KhoiLuong.DienGiai.Any(g => g.NoiDung.StartsWith("Dầm sàn tầng"))).Select(d => d.Ma?.MaHieu ?? "").ToArray();
            Assert.Equal(new[] { "AF.32311", "AF.32312" }, Ma("Bê tông").OrderBy(x => x));
            Assert.Equal(new[] { "AF.83311" }, Ma("Ván khuôn"));
        }

        [Fact]
        public void Mau1_SanXuatVaLapDungCungKhoiLuong_BanMaUocTinh8PhanTram()
        {
            var m = DungDaThietKe(Mau1);
            var kl = BocKhoiLuongKetCau.Boc(m, CauHinhDuToanKt.MacDinh());
            var sx = kl.SapXep().Single(d => d.MoTa.StartsWith("Sản xuất cột thép"));
            var ld = kl.SapXep().Single(d => d.MoTa.StartsWith("Lắp dựng cột thép"));
            Assert.Equal(sx.KhoiLuong, ld.KhoiLuong, 6);
            var ds = m.KetCau.ThongKeThepHinh;
            double goc = ds.Where(d => d.Nhom == "Khung" && (d.CauKien.StartsWith("Cột") || d.CauKien.StartsWith("Vai"))).Sum(d => d.TongKg);
            Assert.Equal(goc * 0.08 / 1000, sx.DienGiai.Single(x => x.Nguon == "lien-ket").GiaTri, 4);
            // Bu lông neo = số bộ trên bảng thống kê.
            Assert.Equal(ds.Where(d => d.CauKien.StartsWith("Bu lông")).Sum(d => d.SoLuong), Kl(kl, d => d.MoTa.StartsWith("Lắp đặt bu lông neo")), 6);
        }

        [Fact]
        public void CotThepH_DungMaThepHinh_AI11211()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", "da_thiet_ke", Mau1 + "_KC_A1_DA-THIET-KE.json")).CongTrinh!;
            string Ma()
            {
                var goc = Path.Combine(Path.GetTempPath(), "coth_" + Guid.NewGuid().ToString("N"), "b.xlsx");
                var dong = XuatDuToanMoHinh.Xuat(DungMoHinh.Dung(ct).MoHinh!, goc).DuToan.Dong;
                Directory.Delete(Path.GetDirectoryName(goc)!, true);
                return dong.Single(d => d.KhoiLuong.MoTa.StartsWith("Sản xuất cột")).Ma!.MaHieu;
            }
            Assert.Equal("AI.11111", Ma());
            ct.KhoiNha.KieuCotThep = NhaXuong.Core.MoHinh.KieuCotThep.HCanNong;
            Assert.Equal("AI.11211", Ma());
        }

        [Fact]
        public void CotVat_KhoiLuongCotTheoBeRongTrungBinh_VanMaToHopHan()
        {
            (double Tan, string Ma) Cot(NhaXuong.Core.MoHinh.KieuCotThep kieu)
            {
                var ct = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", Mau1 + ".json")).CongTrinh!;
                ct.CauTruc.Clear();
                ct.KhoiNha.KieuCotThep = kieu;
                ct.KetCau!.CotBien = new NhaXuong.Core.MoHinh.TietDienIKhaiBao { H = 650, B = 300, Tw = 6, Tf = 12 };
                if (kieu == NhaXuong.Core.MoHinh.KieuCotThep.Vat) ct.KetCau.CotBienHChan = 300;
                var goc = Path.Combine(Path.GetTempPath(), "cotv_" + Guid.NewGuid().ToString("N"), "b.xlsx");
                var dong = XuatDuToanMoHinh.Xuat(DungMoHinh.Dung(ct).MoHinh!, goc).DuToan.Dong.Single(d => d.KhoiLuong.MoTa.StartsWith("Sản xuất cột"));
                Directory.Delete(Path.GetDirectoryName(goc)!, true);
                return (dong.KhoiLuong.KhoiLuong, dong.Ma!.MaHieu);
            }
            var vat = Cot(NhaXuong.Core.MoHinh.KieuCotThep.Vat); var deu = Cot(NhaXuong.Core.MoHinh.KieuCotThep.ToHop);
            Assert.Equal("AI.11111", vat.Ma);
            Assert.InRange(vat.Tan / deu.Tan, 0.85, 0.98);
        }

        // ───────────── kiểm tay vài dòng ─────────────

        [Fact]
        public void Mau1_BeTongMong_VaDaoDat_KhopTinhTay()
        {
            var m = DungDaThietKe(Mau1);
            var ch = CauHinhDuToanKt.MacDinh();
            var kl = BocKhoiLuongKetCau.Boc(m, ch);
            var lm = m.KetCau.LoaiMong;
            double lot = m.QuyTacKetCau.Mong.LopLot;
            // Bê tông móng (đế + cổ) và giằng móng, tính lại độc lập.
            double vMong = lm.Sum(t => t.SoLuong * (t.Bx * t.By * t.H + Math.Max(1, t.CotTren.Count) * t.CoBx * t.CoBy * (t.ZMat - t.ZDay - t.H)) / 1e9);
            Assert.Equal(vMong, Kl(kl, d => d.MoTa.StartsWith("Bê tông móng")), 3);
            // M1 mẫu 1 (móng cột biên đã tính 2400×3600×400, cổ 600×900): 26 móng.
            var m1 = lm.Single(t => t.Ma == "M1");
            Assert.Equal((2400.0, 3600.0, 400.0), (m1.Bx, m1.By, m1.H));
            double cot = m.KienTruc.Nen.CotNgoaiNha;
            double dao = lm.Sum(t => t.SoLuong * (t.Bx + 200 + 600) * (t.By + 200 + 600) * (cot - (t.ZDay - lot)) / 1e9);
            var gm = m.KetCau.GiangMongTd;
            double daoMay = Kl(kl, d => d.MoTa.StartsWith("Đào móng bằng máy"));
            double daoTay = Kl(kl, d => d.MoTa.StartsWith("Đào móng cột, trụ"));
            Assert.Equal(dao, daoMay + daoTay - (daoMay - 0.9 * dao), 3);   // phần hố móng
            Assert.Equal(0.1 * dao, daoTay, 3);
            Assert.True(daoMay > 0.9 * dao, "có rãnh giằng móng");
            // Ván khuôn đế M1 = 26 × 2 × (2,4 + 3,6) × 0,4.
            var vk = kl.SapXep().Single(d => d.MoTa.StartsWith("Ván khuôn móng cột")).DienGiai.First(x => x.NoiDung.StartsWith("M1 – thành đế"));
            Assert.Equal(m1.SoLuong * 2 * (2.4 + 3.6) * 0.4, vk.GiaTri, 4);
            // Đắp = đào − kết cấu chiếm chỗ, vận chuyển = phần chiếm chỗ.
            double dap = Kl(kl, d => d.MoTa.StartsWith("Đắp đất"));
            double vc = Kl(kl, d => d.MoTa.StartsWith("Vận chuyển đất"));
            Assert.Equal(daoMay + daoTay, dap + vc, 3);
        }

        [Fact]
        public void Mau3_BtctCotDamSan_KhopTinhTay()
        {
            var m = DungDaThietKe(Mau3);
            var kl = BocKhoiLuongKetCau.Boc(m, CauHinhDuToanKt.MacDinh());
            var kc = m.KetCau;
            double vCot = kc.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct).GroupBy(c => (c.Ma, c.TietDien.Ten))
                .Sum(g => g.Count() * g.First().TietDien.B * g.First().TietDien.H * g.Average(c => c.ChieuDai) / 1e9);
            Assert.Equal(vCot, Kl(kl, d => d.MoTa.StartsWith("Bê tông cột")), 3);
            // Cột biên 300×400 (đã tính) có mặt trong diễn giải.
            Assert.Contains(kl.SapXep().Where(d => d.MoTa.StartsWith("Bê tông cột")).SelectMany(d => d.DienGiai), x => x.NoiDung.Contains("300x400"));
            var (x0, y0, x1, y1) = kc.PhamViVanPhong!.Value;
            Assert.Equal(kc.SanVanPhong.Count * (x1 - x0) * (y1 - y0) * kc.SanDay / 1e9, Kl(kl, d => d.MoTa.StartsWith("Bê tông sàn")), 3);
            Assert.Equal(150, kc.SanDay);
            // Dầm mái BTCT 250×1000.
            Assert.True(Kl(kl, d => d.MoTa.Contains("dầm khung")) > 0);
            Assert.Equal("250x1000", kc.Keo.Ten);
        }

        [Fact]
        public void Mau2_Coc_TheoSoCocVaChieuDai()
        {
            var m = DungDaThietKe(Mau2);
            var kl = BocKhoiLuongKetCau.Boc(m, CauHinhDuToanKt.MacDinh());
            double mCoc = m.KetCau.LoaiMong.Where(t => t.Loai == LoaiMongDinhVi.Coc).Sum(t => t.SoLuong * t.Coc.Count * t.DaiCoc / 1000);
            Assert.True(mCoc > 0);
            Assert.Equal(mCoc, Kl(kl, d => d.MoTa.StartsWith("Ép trước cọc")), 3);
            var kq = LapToanBo(Mau2);
            var ep = kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith("Ép trước cọc"));
            Assert.Equal("AC.26321", ep.Ma!.MaHieu);
            Assert.Equal("100m", ep.DonVi);
        }

        // ───────────── gán mã, phần, chi phí ─────────────

        [Fact]
        public void Mau1_GanMaKetCau_DungMa()
        {
            var kq = LapToanBo(Mau1);
            string Ma(string bd) => kq.Dong.First(d => d.KhoiLuong.MoTa.StartsWith(bd)).Ma!.MaHieu;
            Assert.Equal("AB.25112", Ma("Đào móng bằng máy"));
            Assert.Equal("AB.65130", Ma("Đắp đất"));
            Assert.Equal("AF.31110", Ma("Bê tông móng"));
            Assert.Equal("AF.82521", Ma("Ván khuôn móng cột"));
            Assert.Equal("AF.61120", Ma("Sản xuất, lắp dựng cốt thép móng, đường kính d≤18mm"));
            Assert.Equal("AI.11111", Ma("Sản xuất cột thép"));
            Assert.Equal("AI.61111", Ma("Lắp dựng cột thép"));
            Assert.Equal("AI.12121", Ma("Sản xuất vì kèo"));       // nhịp 24 m
            Assert.Equal("AI.13211", Ma("Sản xuất dầm cầu trục"));
            Assert.Equal("AI.13111", Ma("Sản xuất xà, dầm, giằng"));
            Assert.Equal("AI.64111", Ma("Lắp dựng xà gồ"));
            Assert.Equal("AK.83411", Ma("Sơn sắt thép"));
            Assert.Equal(0, kq.SoThieuMa);
            // Ray: mã tạm tính → CẦN CHỌN; giá ray lấy từ báo giá bổ sung giả lập (có giá, không còn THIẾU GIÁ).
            var ray = kq.Dong.First(d => d.KhoiLuong.MoTa.Contains("ray cầu trục"));
            Assert.DoesNotContain("THIẾU GIÁ", ray.DanhDau);
            Assert.Contains("CẦN CHỌN", ray.DanhDau);
        }

        [Fact]
        public void Mau3_GanMaBtct_TheoTietDienVaCaoDo()
        {
            var kq = LapToanBo(Mau3);
            Assert.True(kq.SoThieuMa == 0, string.Join(" | ", kq.Dong.Where(d => d.Ma == null).Select(d => d.KhoiLuong.MoTa)));
            Assert.Equal(0, kq.SoThieuMa);
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Bê tông cột")), d => Assert.StartsWith("AF.322", d.Ma!.MaHieu));
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Bê tông xà dầm")), d => Assert.StartsWith("AF.323", d.Ma!.MaHieu));
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Bê tông sàn")), d => Assert.StartsWith("AF.324", d.Ma!.MaHieu));
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.Contains("cốt thép cột")), d => Assert.StartsWith("AF.614", d.Ma!.MaHieu));
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.Contains("cốt thép xà dầm")), d => Assert.StartsWith("AF.615", d.Ma!.MaHieu));
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.Contains("cốt thép sàn")), d => Assert.StartsWith("AF.617", d.Ma!.MaHieu));
            Assert.All(kq.Dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Ván khuôn cột")), d => Assert.Equal("AF.83411", d.Ma!.MaHieu));
        }

        [Fact]
        public void ToanBo_ChiaPhan_VaTongHopBangTongCacPhan()
        {
            var kq = LapToanBo(Mau1);
            var phan = kq.TheoPhan();
            Assert.Equal(new[] { PhanDuToan.KetCau, PhanDuToan.KienTruc, PhanDuToan.MaiBaoChe }, phan.Select(p => p.Phan).ToArray());
            Assert.Equal(kq.TongHop.VL, phan.Sum(p => p.VL));
            Assert.Equal(kq.TongHop.NC + kq.TongHop.M, phan.Sum(p => p.NC + p.M));
            Assert.Equal("TOÀN BỘ CÔNG TRÌNH", kq.TenPhan);
            // Kết cấu đứng trước, theo thứ tự hạng mục.
            Assert.Equal(HangMucKc.Dat, kq.Dong[0].KhoiLuong.HangMuc);
            Assert.Equal(PhanDuToan.MaiBaoChe, kq.Dong.Last().KhoiLuong.Phan);
        }

        [Fact]
        public void BuGia_ChenhLechHienHanhTruGoc_CongVaoChiPhiTrucTiep()
        {
            var kq = LapToanBo(Mau1, buGia: true);
            Assert.Equal("2026-07", kq.KyGoc);
            Assert.NotEmpty(kq.BuGia);
            var thep = kq.BuGia.First(b => b.Ma == "THEP.TAM");
            Assert.Equal(Math.Round(thep.GiaHienHanh!.Value * 0.95), thep.GiaGoc, 0);   // kỳ gốc giả lập = hiện hành × 0,95
            double kl = kq.Dong.SelectMany(d => d.HaoPhi.Where(h => h.HaoPhi.Ma == "THEP.TAM").Select(h => d.KhoiLuongDm * h.HaoPhi.HaoPhi)).Sum();
            Assert.Equal(kl, thep.KhoiLuong, 3);
            Assert.Equal(kq.BuGia.Sum(b => b.ThanhTien), kq.TongHop.CLVL);
            Assert.True(kq.TongHop.CLVL > 0);
            Assert.Equal(kq.TongHop.VL + kq.TongHop.CLVL + kq.TongHop.NC + kq.TongHop.M, kq.TongHop.T);
            // Vật tư chỉ có ở báo giá bổ sung: cùng giá hai kỳ, không bù.
            Assert.All(kq.BuGia.Where(b => b.Ma == "COC.BT" || b.Ma == "BULONG"), b => Assert.Equal(0, b.ChenhLech));
        }

        [Fact]
        public void BangGia_LocTheoKy()
        {
            var goc = BangGiaVatTu.Doc(Tep("du_toan_moc10", "bang_gia_ky_goc_2026-07_gia_lap.csv"), ky: "2026-07");
            var rong = BangGiaVatTu.Doc(Tep("du_toan_moc10", "bang_gia_ky_goc_2026-07_gia_lap.csv"), ky: "2026-10");
            Assert.NotEmpty(goc.Gia);
            Assert.Empty(rong.Gia);
        }

        [Fact]
        public void ChuViSon_TietDienChuI()
        {
            var t = TietDienKc.ChuI(400, 250, 6, 12);
            Assert.Equal(2 * 400 + 4 * 250 - 2 * 6, BocKhoiLuongKetCau.ChuViSon(t), 6);
            Assert.Equal(Math.PI * 28, BocKhoiLuongKetCau.ChuViSon(TietDienKc.Tron(28)), 6);
            Assert.Equal(2 * 4 * 63, BocKhoiLuongKetCau.ChuViSon(TietDienKc.ThepGoc(63, 5, 2)), 6);
        }

        // ───────────── Excel kiểu G8 ─────────────

        [Fact]
        public void XuatExcel_ToanBo_CoTongHopTheoPhanVaBuGia()
        {
            var kq = LapToanBo(Mau1, buGia: true);
            var tep = Path.Combine(Path.GetTempPath(), "mau1_toanbo_test.xlsx");
            XuatExcelG8.Xuat(kq, tep);
            using var wb = new XLWorkbook(tep);
            foreach (var s in new[] { XuatExcelG8.SheetTongHop, XuatExcelG8.SheetTheoPhan, XuatExcelG8.SheetChiTiet, XuatExcelG8.SheetDonGia, XuatExcelG8.SheetPhanTich, XuatExcelG8.SheetVatTu, XuatExcelG8.SheetBuGia, XuatExcelG8.SheetBoSung, XuatExcelG8.SheetThongSo })
                Assert.True(wb.Worksheets.Contains(s), s);
            var ct = wb.Worksheet(XuatExcelG8.SheetChiTiet);
            var phan = ct.RowsUsed().Where(r => r.Cell(1).GetString() is "I" or "II" or "III").Select(r => r.Cell(3).GetString()).ToList();
            Assert.Equal(new[] { PhanDuToan.KetCau, PhanDuToan.KienTruc, PhanDuToan.MaiBaoChe }, phan);
            Assert.Equal(kq.Dong.Count, ct.RowsUsed().Count(r => r.RowNumber() > 6 && r.Cell(1).DataType == XLDataType.Number));
            var th = wb.Worksheet(XuatExcelG8.SheetTongHop);
            var clvl = th.RowsUsed().Single(r => r.Cell(6).GetString() == "CLVL");
            Assert.Contains(XuatExcelG8.SheetBuGia, clvl.Cell(5).FormulaA1);
            var t = th.RowsUsed().Single(r => r.Cell(6).GetString() == "T");
            Assert.Contains($"E{clvl.RowNumber()}", t.Cell(5).FormulaA1);
            var tp = wb.Worksheet(XuatExcelG8.SheetTheoPhan);
            Assert.Contains(tp.RowsUsed(), r => r.Cell(2).GetString().StartsWith(PhanDuToan.CoDien));
            var bg = wb.Worksheet(XuatExcelG8.SheetBuGia);
            Assert.Equal(kq.BuGia.Count, bg.RowsUsed().Count(r => r.RowNumber() > 6 && r.Cell(1).DataType == XLDataType.Number));
        }

        [Fact]
        public void XuatNhapG8_ToanBo_CoDongPhan()
        {
            var kq = LapToanBo(Mau3);
            var tep = Path.Combine(Path.GetTempPath(), "mau3_nhap_g8_toanbo_test.xlsx");
            XuatNhapG8.Xuat(kq, tep);
            using var wb = new XLWorkbook(tep);
            var ws = wb.Worksheet(1);
            Assert.Equal(PhanDuToan.KetCau, ws.Cell(2, 3).GetString());
            Assert.Equal("I", ws.Cell(2, 1).GetString());
            Assert.Contains(ws.RowsUsed(), r => r.Cell(1).GetString() == "III" && r.Cell(3).GetString() == PhanDuToan.MaiBaoChe);
            var dong = ws.RowsUsed().Where(r => r.Cell(1).DataType == XLDataType.Number).ToList();
            Assert.Equal(kq.Dong.Count, dong.Count);
        }

        [Fact]
        public void KhongCoKetCau_BaoKhongBocDuoc()
        {
            // Mô hình chưa thiết kế vẫn bóc theo tiết diện sơ bộ, có ghi chú.
            var m = Dung(Mau1);
            var kl = BocKhoiLuongKetCau.Boc(m, CauHinhDuToanKt.MacDinh());
            Assert.Contains(kl.ThongBao, t => t.Contains("SƠ BỘ"));
            Assert.NotEmpty(kl.SapXep());
        }
    }
}
