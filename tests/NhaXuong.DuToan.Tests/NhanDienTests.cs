using System;
using System.IO;
using System.Linq;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.Tests
{
    public class NhanDienTests
    {
        public static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "TepMau", ten);

        private static KyGia Nhap(string ten, string? ky = null) => NhapCongBoGia.Nhap(Mau(ten), "Tỉnh Thử", ky, DanhMucVatTu.MacDinh());

        [Fact]
        public void KieuA_CotGiaTheoKhuVuc()
        {
            var k = Nhap("cbg_gia_lap_kieu_a.xlsx");
            Assert.Equal("2026-10", k.Ky);
            Assert.Equal(25 * 3, k.Dong.Count);
            Assert.Equal(new[] { "TP. Bắc Ninh", "TX. Từ Sơn", "H. Yên Phong" }, k.Dong.Select(d => d.KhuVuc).Distinct().ToArray());
            Assert.All(k.Dong, d => { Assert.NotNull(d.GiaTruocThue); Assert.Null(d.GiaSauThue); });
            Assert.DoesNotContain(k.CanhBao, c => c.Contains("thuế"));

            var pcb40 = k.Dong.First(d => d.MaNoiBo == "XM.PCB40" && d.KhuVuc == "TX. Từ Sơn");
            Assert.Equal("Xi măng Bỉm Sơn – PCB40", pcb40.TenGoc);
            Assert.Equal("I. XI MĂNG › Xi măng Bỉm Sơn", pcb40.Nhom);
            Assert.Equal(1_590_000, pcb40.GiaTruocThue);
            Assert.Equal("tấn", pcb40.DonVi);
            Assert.Equal(1590, pcb40.GiaQuyDoi);
            Assert.Equal("Bao 50kg", pcb40.GhiChu);
            Assert.Contains("dòng 10", pcb40.Nguon);

            // Dòng có STT riêng kết thúc nhóm cấp 2 "Xi măng Bỉm Sơn".
            Assert.Equal("I. XI MĂNG", k.Dong.First(d => d.MaNoiBo == "XM.TRANG").Nhom);
            // "1.000 viên" → giá/viên.
            Assert.Equal(1150, k.Dong.First(d => d.MaNoiBo == "GACH.RONG" && d.KhuVuc == "TP. Bắc Ninh").GiaQuyDoi);
        }

        [Fact]
        public void KieuA_BaoCaoKhop()
        {
            var s = BaoCao.Dem(Nhap("cbg_gia_lap_kieu_a.xlsx"));
            Assert.Equal(8, s.DongNhom);
            Assert.Equal(1, s.BoQua);                // "Liên hệ"
            Assert.Equal(69, s.ChacChan);
            Assert.Equal(3, s.CanChon);              // Ø16 - Ø22 × 3 khu vực
            Assert.Equal(3, s.KhongKhop);            // bồn cầu × 3 khu vực
        }

        [Fact]
        public void KieuA_BoQuaDongLienHe()
        {
            var k = Nhap("cbg_gia_lap_kieu_a.xlsx");
            var b = Assert.Single(k.BoQua);
            Assert.Contains("Liên hệ", b.LyDo);
            Assert.Contains("dòng 40", b.Nguon);
        }

        [Fact]
        public void Xls_GiongXlsx()
        {
            var a = Nhap("cbg_gia_lap_kieu_a.xlsx");
            var b = Nhap("cbg_gia_lap_kieu_a.xls");
            Assert.Equal(a.Dong.Select(Khoa), b.Dong.Select(Khoa));
        }

        [Fact]
        public void KieuB_GiaTruocVaSauThue_SoDangChu()
        {
            var k = Nhap("cbg_gia_lap_kieu_b.xlsx");
            Assert.Equal("2026-Q3", k.Ky);
            Assert.Equal(13, k.Dong.Count);
            var thep = k.Dong.Single(d => d.MaNoiBo == "THEP.D14");
            Assert.Equal(15_150_000, thep.GiaTruocThue);
            Assert.Equal(16_665_000, thep.GiaSauThue);
            Assert.Equal(15_150, thep.GiaQuyDoi);
            Assert.Equal("Việt Ý", thep.GhiChu);
            Assert.Equal("", thep.KhuVuc);
            Assert.Equal("m3", k.Dong.Single(d => d.MaNoiBo == "DA.2X4").DonVi);
        }

        [Fact]
        public void Pdf_GiongExcel()
        {
            var x = Nhap("cbg_gia_lap_kieu_b.xlsx");
            var p = Nhap("cbg_gia_lap_kieu_b.pdf");
            Assert.Equal(x.Dong.Select(Khoa), p.Dong.Select(Khoa));
            Assert.Equal(x.Dong.Select(d => d.GiaSauThue), p.Dong.Select(d => d.GiaSauThue));
        }

        [Fact]
        public void KyNhapTay_KhacTep_CanhBao()
        {
            var k = Nhap("cbg_gia_lap_kieu_a.xlsx", "11/2026");
            Assert.Equal("2026-11", k.Ky);
            Assert.Contains(k.CanhBao, c => c.Contains("khác kỳ"));
        }

        [Fact]
        public void TepKhongCoBangGia()
        {
            var b = new BangO { Ten = "S1" };
            b.Dong.Add(new object?[] { "Không có gì", null });
            var nd = NhanDienCongBoGia.NhanDien(new[] { b }, "x.xlsx");
            Assert.Empty(nd.Dong);
            Assert.Contains(nd.CanhBao, c => c.Contains("không thấy dòng tiêu đề"));
        }

        [Fact]
        public void KhongGhiThue_CanhBaoVaCoiLaTruocThue()
        {
            var b = new BangO { Ten = "S1" };
            b.Dong.Add(new object?[] { "TT", "Tên vật liệu", "Đơn vị", "Đơn giá" });
            b.Dong.Add(new object?[] { 1.0, "Cát vàng", "m3", 400000.0 });
            var nd = NhanDienCongBoGia.NhanDien(new[] { b }, "x.xlsx");
            Assert.Equal(400000, Assert.Single(nd.Dong).GiaTruocThue);
            Assert.Contains(nd.CanhBao, c => c.Contains("thuế"));
        }

        [Fact]
        public void DonViNghinDong()
        {
            var b = new BangO { Ten = "S1" };
            b.Dong.Add(new object?[] { "STT", "Tên vật liệu", "ĐVT", "Giá chưa VAT (1.000 đ)" });
            b.Dong.Add(new object?[] { 1.0, "Cát vàng", "m3", 400.0 });
            var nd = NhanDienCongBoGia.NhanDien(new[] { b }, "x.xlsx");
            Assert.Equal(400000, Assert.Single(nd.Dong).GiaTruocThue);
        }

        [Fact]
        public void BangDonGiaPhang_CoMaHieu_CanKyNhapTay()
        {
            Assert.Throws<ArgumentException>(() => Nhap("dongia_kieu_phan_mem_cu.csv"));
            var k = Nhap("dongia_kieu_phan_mem_cu.csv", "Q4/2026");
            Assert.Equal(6, k.Dong.Count);
            var xm = k.Dong.Single(d => d.MaHieuNguon == "V00010");
            Assert.Equal("XM.PCB40", xm.MaNoiBo);
            Assert.Equal(1650, xm.GiaTruocThue);
            Assert.Equal("THEP.D12", k.Dong.Single(d => d.MaHieuNguon == "V00102").MaNoiBo);
            Assert.Equal("GACH.DAC", k.Dong.Single(d => d.MaHieuNguon == "V00150").MaNoiBo);
            Assert.Equal(TrangThaiKhop.KhongKhop, k.Dong.Single(d => d.MaHieuNguon == "V00999").TrangThai);
        }

        [Theory]
        [InlineData("Giá chưa VAT tại TP. Bắc Ninh (đồng)", "TP. Bắc Ninh")]
        [InlineData("Giá bán đến chân công trình tại TX. Từ Sơn", "TX. Từ Sơn")]
        [InlineData("Đơn giá (chưa có thuế GTGT)", "")]
        [InlineData("Giá có VAT", "")]
        [InlineData("Huyện Đồng Hỷ", "Huyện Đồng Hỷ")]
        [InlineData("Giá (đồng/m3) Khu vực 1", "Khu vực 1")]
        public void KhuVuc(string nhan, string kv) => Assert.Equal(kv, NhanDienCongBoGia.KhuVuc(nhan));

        private static string Khoa(DongGia d) => $"{d.MaNoiBo}|{d.TenGoc}|{d.QuyCach}|{d.DonVi}|{d.KhuVuc}|{d.GiaTruocThue}";
    }
}
