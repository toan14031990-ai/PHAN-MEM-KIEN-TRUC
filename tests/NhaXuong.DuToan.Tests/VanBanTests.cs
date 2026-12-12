using System;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.Tests
{
    public class VanBanTests
    {
        [Theory]
        [InlineData("Xi măng PCB 40", "xi mang pcb40")]
        [InlineData("Đá dăm 1 x 2", "da dam 1x2")]
        [InlineData("Thép Ø10", "thep d10")]
        [InlineData("Thép phi 12", "thep d12")]
        [InlineData("Tôn dày 0,40 mm", "ton day 0.4 mm")]
        [InlineData("Tôn 0,45mm", "ton 0.45mm")]
        [InlineData("GẠCH ĐẶC (220x105x60)", "gach dac 220x105x60")]
        [InlineData("Bê tông mác 250", "be tong mac250")]
        public void ChuanHoa(string vao, string ra) => Assert.Equal(ra, VanBan.ChuanHoa(vao));

        [Theory]
        [InlineData("1.234.567", 1234567)]
        [InlineData("1,234,567", 1234567)]
        [InlineData("12.500,5", 12500.5)]
        [InlineData("12,500.5", 12500.5)]
        [InlineData("125,5", 125.5)]
        [InlineData("1.720", 1720)]
        [InlineData("0.45", 0.45)]
        [InlineData("1 450 000", 1450000)]
        [InlineData("385.000đ", 385000)]
        public void DocSo(string vao, double ra) => Assert.Equal(ra, VanBan.DocSo(vao)!.Value, 6);

        [Theory]
        [InlineData("Liên hệ")]
        [InlineData("-")]
        [InlineData("")]
        [InlineData("x")]
        public void DocSo_KhongPhaiSo(string vao) => Assert.Null(VanBan.DocSo(vao));

        [Fact]
        public void DocSo_GiaTriExcel() => Assert.Equal(1580000, VanBan.DocSo(1580000.0));

        [Theory]
        [InlineData("M3", "m3")]
        [InlineData("m³", "m3")]
        [InlineData("Khối", "m3")]
        [InlineData("Tấn", "tấn")]
        [InlineData("1.000 viên", "1000 viên")]
        [InlineData("Viên", "viên")]
        [InlineData("đồng/kg", "kg")]
        [InlineData("md", "m")]
        [InlineData("Bộ", "bộ")]
        public void ChuanHoaDonVi(string vao, string ra) => Assert.Equal(ra, VanBan.ChuanHoaDonVi(vao));

        [Fact]
        public void HeSoQuyDoi()
        {
            Assert.Equal(0.001, VanBan.HeSoQuyDoiGia("tấn", "kg"));
            Assert.Equal(0.001, VanBan.HeSoQuyDoiGia("1000 viên", "viên"));
            Assert.Equal(1, VanBan.HeSoQuyDoiGia("m3", "m3"));
            Assert.Null(VanBan.HeSoQuyDoiGia("bao", "kg"));
        }

        [Fact]
        public void CoCum_TheoRanhGioiTu()
        {
            Assert.True(VanBan.CoCum("ton 0.4 mm", "0.4"));
            Assert.False(VanBan.CoCum("ton 0.45 mm", "0.4"));
            Assert.False(VanBan.CoCum("thep d100", "d10"));
            Assert.True(VanBan.CoCum("thep d10-d12", "d10"));
        }

        [Fact]
        public void Slug() => Assert.Equal("thua-thien-hue", VanBan.Slug("Thừa Thiên Huế"));

        [Fact]
        public void DocDongCsv_NgoacKepVaXuongDong()
        {
            var d = DocBang.DocDongCsv("﻿a,b,c\n\"x, y\",\"dòng 1\ndòng 2\",\"có \"\"ngoặc\"\"\"\n");
            Assert.Equal(2, d.Count);
            Assert.Equal(new[] { "x, y", "dòng 1\ndòng 2", "có \"ngoặc\"" }, d[1]);
        }

        [Fact]
        public void DocDongCsv_ChamPhay()
        {
            var d = DocBang.DocDongCsv("a;b\n1,5;2\n");
            Assert.Equal(new[] { "1,5", "2" }, d[1]);
        }
    }

    public class KyCongBoTests
    {
        [Theory]
        [InlineData("10/2026", "2026-10")]
        [InlineData("T3/2026", "2026-03")]
        [InlineData("tháng 3/2026", "2026-03")]
        [InlineData("2026-07", "2026-07")]
        [InlineData("Q3/2026", "2026-Q3")]
        [InlineData("quý III/2026", "2026-Q3")]
        [InlineData("Quý 4 năm 2026", "2026-Q4")]
        [InlineData("2026", "2026")]
        public void Doc(string vao, string ra) => Assert.Equal(ra, KyCongBo.Doc(vao));

        [Theory]
        [InlineData("13/2026")]
        [InlineData("Q5/2026")]
        [InlineData("mười/2026")]
        public void Doc_Sai(string vao) => Assert.Throws<ArgumentException>(() => KyCongBo.Doc(vao));

        [Theory]
        [InlineData("CÔNG BỐ GIÁ VẬT LIỆU XÂY DỰNG THÁNG 10 NĂM 2026", "2026-10")]
        [InlineData("Phụ lục giá VLXD quý III/2026", "2026-Q3")]
        [InlineData("cong-bo-gia-thang-7-2026.xlsx", "2026-07")]
        public void TimTrongVanBan(string vao, string ra) => Assert.Equal(ra, KyCongBo.TimTrongVanBan(vao));

        [Fact]
        public void SapXep()
        {
            Assert.True(KyCongBo.KhoaSapXep("2026-10") > KyCongBo.KhoaSapXep("2026-Q3"));
            Assert.True(KyCongBo.KhoaSapXep("2026-Q3") > KyCongBo.KhoaSapXep("2026-08"));
            Assert.True(KyCongBo.KhoaSapXep("2027-01") > KyCongBo.KhoaSapXep("2026"));
        }

        [Fact]
        public void TenDoc() => Assert.Equal("quý 3/2026", KyCongBo.TenDoc("2026-Q3"));
    }
}
