using System;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.Xuat;
using Xunit;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    /// <summary>Nút "Xuất khối lượng" (hộp thoại) và lệnh dutoan dùng chung <see cref="XuatDuToanMoHinh"/>: kiến trúc + kết cấu sơ bộ,
    /// Excel G8 có sheet diễn giải khối lượng; cầu thang, tam cấp, thiết bị vệ sinh, vách compact, cốt thép theo hàm lượng.</summary>
    public class XuatKhoiLuongTests
    {
        private const string XuongVp = "xuong_55x98_van_phong_ngoai", NhieuTang = "mau4_thep_3tang_70x180";

        private static double Kl(BangKhoiLuong b, Func<DongKhoiLuong, bool> f) => b.SapXep().Where(f).Sum(d => d.KhoiLuong);

        [Fact]
        public void XuatChuaThietKe_KhongBangGia_Du4Tep_KetCauSoBo()
        {
            var m = DuToanKienTrucTests.Dung(XuongVp);
            Assert.False(m.KetCau.TietDienDaTinh);
            var goc = Path.Combine(Path.GetTempPath(), "xkl_" + Guid.NewGuid().ToString("N"), "xuong.xlsx");
            var kq = XuatDuToanMoHinh.Xuat(m, goc);
            Assert.Equal(4, kq.Tep.Count);
            Assert.All(kq.Tep, t => Assert.True(File.Exists(t), t));
            Assert.True(kq.KetCauSoBo);
            Assert.Contains(kq.CanhBao, c => c.Contains("bảng giá"));
            Assert.True(kq.DuToan.ToanBo);
            Assert.Contains(kq.DuToan.Dong, d => d.KhoiLuong.Phan == PhanDuToan.KetCau);
            Assert.Contains(kq.DuToan.Dong, d => d.KhoiLuong.Phan == PhanDuToan.KienTruc);
            Directory.Delete(Path.GetDirectoryName(goc)!, true);
        }

        [Fact]
        public void ExcelCoSheetDienGiai_DuToanLayKhoiLuongTuDo()
        {
            var m = DuToanKienTrucTests.Dung(XuongVp);
            var goc = Path.Combine(Path.GetTempPath(), "xkl_" + Guid.NewGuid().ToString("N"), "xuong.xlsx");
            var kq = XuatDuToanMoHinh.Xuat(m, goc);
            using (var wb = new XLWorkbook(kq.Tep[0]))
            {
                var dg = wb.Worksheet(XuatExcelG8.SheetDienGiai);
                var cv = dg.RowsUsed().Where(r => r.RowNumber() > 6 && r.Cell(1).DataType == XLDataType.Number).ToList();
                Assert.Equal(kq.DuToan.Dong.Count, cv.Count);
                Assert.All(cv, r => Assert.StartsWith("ROUND(", r.Cell(7).FormulaA1));
                // Dòng diễn giải (cột A trống) mang số liệu.
                Assert.True(dg.RowsUsed().Count(r => r.RowNumber() > 6 && r.Cell(1).IsEmpty() && r.Cell(5).DataType == XLDataType.Number) >= kq.DuToan.Dong.Count);
                var ct = wb.Worksheet(XuatExcelG8.SheetChiTiet);
                var dongCt = ct.RowsUsed().Where(r => r.RowNumber() > 6 && r.Cell(1).DataType == XLDataType.Number).ToList();
                Assert.All(dongCt, r => Assert.Contains(XuatExcelG8.SheetDienGiai, r.Cell(5).FormulaA1));
            }
            Directory.Delete(Path.GetDirectoryName(goc)!, true);
        }

        [Fact]
        public void VeSinh_DemDungThietBiMoHinh_VachCompact()
        {
            var m = DuToanKienTrucTests.Dung(XuongVp);
            Assert.NotEmpty(m.KienTruc.ThietBiVs);
            var kl = BocKhoiLuongKienTruc.Boc(m);
            Assert.Equal(m.KienTruc.ThietBiVs.Count(t => t.Loai == LoaiThietBiVs.XiBet), Kl(kl, d => d.MoTa.Contains("xí bệt")));
            Assert.Equal(m.KienTruc.ThietBiVs.Count(t => t.Loai == LoaiThietBiVs.TieuNam), Kl(kl, d => d.MoTa.Contains("tiểu nam")));
            Assert.Equal(m.KienTruc.ThietBiVs.Count(t => t.Loai == LoaiThietBiVs.Lavabo), Kl(kl, d => d.MoTa.Contains("chậu rửa lavabo")));
            double cao = CauHinhDuToanKt.MacDinh().HoanThien.CaoVachVs;
            double vach = m.KienTruc.VachVs.Sum(v => (v.Cuoi - v.Dau).DoDai) * cao / 1e6 + m.KienTruc.CuaBuong.Sum(c => c.Rong) * (cao - 200) / 1e6;
            Assert.Equal(vach, Kl(kl, d => d.MoTa.Contains("compact")), 2);
        }

        [Fact]
        public void CauThang_TinhTay()
        {
            var m = DuToanKienTrucTests.Dung(XuongVp);
            var t = m.KienTruc.CauThang.First(c => c.VatLieu == VatLieuCauThang.Btct);
            var kt = BocKhoiLuongKienTruc.Boc(m);
            var kc = BocKhoiLuongKetCau.Boc(m);
            // Lát bậc vế 1: số bậc × rộng vế × (mặt bậc + cổ bậc).
            var ve = t.Ve[0];
            double lat = ve.SoBac * t.RongVe * (t.B + t.H) / 1e6;
            Assert.Contains(kt.SapXep().Single(d => d.MoTa.StartsWith("Lát đá granite")).DienGiai, x => x.NoiDung.StartsWith($"Cầu thang {t.Ma}") && Math.Abs(x.GiaTri - Math.Round(lat, 4)) < 1e-4);
            // Bê tông bản thang vế 1 theo mặt dốc.
            double k = Math.Sqrt(1 + t.H * t.H / (t.B * t.B));
            double ban = t.RongVe * ve.ChieuDaiMatBang * k * t.DayBanThang / 1e9;
            Assert.Contains(kc.SapXep().Single(d => d.MoTa.StartsWith("Bê tông bản thang")).DienGiai, x => Math.Abs(x.GiaTri - Math.Round(ban, 4)) < 1e-4);
            // Lan can có, cốt thép cầu thang theo hàm lượng.
            Assert.True(Kl(kt, d => d.MoTa.Contains("lan can")) > 0);
            Assert.True(Kl(kc, d => d.MoTa.Contains("cốt thép cầu thang")) > 0);
            // Tam cấp.
            Assert.True(Kl(kt, d => d.MoTa.StartsWith("Xây bậc tam cấp")) > 0);
        }

        [Fact]
        public void NhieuTang_CotThepSanTheoHamLuong()
        {
            var m = DuToanKienTrucTests.Dung(NhieuTang);
            var ch = CauHinhDuToanKt.MacDinh();
            var kc = BocKhoiLuongKetCau.Boc(m, ch);
            double btSan = kc.SapXep().Where(d => d.MoTa.StartsWith("Bê tông sàn mái, sàn xưởng")).SelectMany(d => d.DienGiai).Where(x => x.Nguon == "SANX").Sum(x => x.GiaTri);
            Assert.True(btSan > 0);
            double thepSan = kc.SapXep().Where(d => d.MoTa.StartsWith("Sản xuất, lắp dựng cốt thép sàn")).SelectMany(d => d.DienGiai)
                .Where(x => x.NoiDung.StartsWith("Sàn tầng")).Sum(x => x.GiaTri);
            Assert.Equal(btSan * ch.KetCau.HamLuongThepSan / 1000, thepSan, 2);
        }

        private static MoHinhDaDung B3T() =>
            DungMoHinh.Dung(NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(NhaXuong.Core.NhapNhanh.ThuVienMau.MacDinh().Tim("B3T-60x90")!.ThongSo).CongTrinh).MoHinh!;

        [Fact]
        public void KhongBangGia_VatLieuLayGiaMau_KhongConThieuGia_GhiRoNguon()
        {
            var goc = Path.Combine(Path.GetTempPath(), "xkl_" + Guid.NewGuid().ToString("N"), "b3t.xlsx");
            var kq = XuatDuToanMoHinh.Xuat(B3T(), goc);
            var dt = kq.DuToan;
            Assert.Equal(0, dt.SoThieuGia);
            Assert.StartsWith("GIÁ MẪU", dt.NguonGia);
            foreach (var ma in new[] { "BT.M250", "VAN.CONGNGHIEP", "DAYTHEP" }) Assert.Contains(ma, dt.GiaMau);
            Assert.Contains(dt.GiaMau, m => m.StartsWith("THEP.D"));
            // Chỉ liệt kê vật tư có dùng.
            Assert.DoesNotContain("LOGO.KHONGCO", dt.GiaMau);
            Assert.All(dt.GiaMau, ma => Assert.Contains(dt.Dong.SelectMany(d => d.HaoPhi), h => h.HaoPhi.Ma == ma));
            using (var wb = new XLWorkbook(kq.Tep[0]))
            {
                var vt = wb.Worksheet("Tong hop vat tu");
                var bt = vt.RowsUsed().Single(r => r.Cell(2).GetString() == "BT.M250");
                Assert.Equal(1150000, bt.Cell(5).GetDouble());
                Assert.StartsWith("GIÁ MẪU", bt.Cell(8).GetString());
                Assert.Contains("GIÁ MẪU", bt.Cell(9).GetString());
                var ts = wb.Worksheet("Thong so");
                Assert.Contains(ts.RowsUsed(), r => r.Cell(1).GetString() == "Giá mẫu" && r.Cell(2).GetString().Contains("không phải công bố giá", StringComparison.OrdinalIgnoreCase));
            }
            Directory.Delete(Path.GetDirectoryName(goc)!, true);
        }

        [Fact]
        public void TatGiaMau_VatLieuThieuGia()
        {
            var goc = Path.Combine(Path.GetTempPath(), "xkl_" + Guid.NewGuid().ToString("N"), "b3t.xlsx");
            var kq = XuatDuToanMoHinh.Xuat(B3T(), goc, new TuyChonXuatDuToan { DungGiaMau = false });
            Assert.True(kq.DuToan.SoThieuGia > 0);
            Assert.Empty(kq.DuToan.GiaMau);
            Directory.Delete(Path.GetDirectoryName(goc)!, true);
        }

        [Fact]
        public void KhungBtct3Tang_DamSanMaXaDam_VanKhuonDamMaiCaoTachRieng()
        {
            var goc = Path.Combine(Path.GetTempPath(), "xkl_" + Guid.NewGuid().ToString("N"), "b3t.xlsx");
            var dong = XuatDuToanMoHinh.Xuat(B3T(), goc).DuToan.Dong;
            var damSan = dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Bê tông xà dầm, giằng – dầm các tầng")).ToList();
            Assert.NotEmpty(damSan);
            Assert.All(damSan, d => Assert.StartsWith("AF.323", d.Ma!.MaHieu));
            // Ván khuôn dầm sàn (≤16 m) không bị dầm mái cao hơn 16 m kéo sang mã khác.
            var vkDam = dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Ván khuôn xà dầm, giằng") && d.KhoiLuong.MoTa.EndsWith("≤16m")).ToList();
            Assert.NotEmpty(vkDam);
            Assert.All(vkDam, d => Assert.Equal("AF.83311", d.Ma!.MaHieu));
            Assert.All(dong.Where(d => d.KhoiLuong.MoTa.StartsWith("Bê tông sàn")), d => Assert.StartsWith("AF.324", d.Ma!.MaHieu));
            Directory.Delete(Path.GetDirectoryName(goc)!, true);
        }
    }
}
