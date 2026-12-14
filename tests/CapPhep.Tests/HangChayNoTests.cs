using System.Collections.Generic;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>QCVN 06:2022/BXD (SĐ1:2023) Phụ lục C.</summary>
    public class HangChayNoTests
    {
        private static readonly XacDinhHangChayNo X = new XacDinhHangChayNo(CauHinhCapPhep.MacDinh());

        [Theory]
        [InlineData(2500, "C1")]
        [InlineData(2200, "C2")]
        [InlineData(1401, "C2")]
        [InlineData(1400, "C3")]
        [InlineData(181, "C3")]
        [InlineData(180, "C4")]
        [InlineData(1, "C4")]
        public void BangC1_TaiTrongChay(double q, string hang) => Assert.Equal(hang, X.HangC(q));

        private static GianPhong P(double s, string h, bool cctd = false) => new GianPhong { DienTich = s, Hang = h, CoChuaChayTuDong = cctd };

        [Fact]
        public void HangA_Vuot200m2()
        {
            var (h, _) = X.HangNha(new List<GianPhong> { P(250, "A"), P(10000, "E") }, null);
            Assert.Equal("A", h);
        }

        [Fact]
        public void HangA_Vuot5PhanTram()
        {
            var (h, _) = X.HangNha(new List<GianPhong> { P(150, "A"), P(1000, "E") }, null);
            Assert.Equal("A", h); // 150 / 1150 = 13 %
        }

        [Fact]
        public void HangA_NgoaiLe_C212_ChuaChayTuDong_ThanhHangB()
        {
            // A = 250 m² (≤ 25 %, ≤ 1000 m²) có chữa cháy tự động → không xếp A; xét B: A+B = 250 > 200 → B (không đủ ngoại lệ vì phòng A đã có CCTĐ → C.2.2.2 cũng thỏa → xuống C?).
            var (h, _) = X.HangNha(new List<GianPhong> { P(250, "A", true), P(1500, "E") }, null);
            // A+B = 250 ≤ 25 % và ≤ 1000, phòng A có CCTĐ → không xếp B; xét C: A+B+C1–3 = 250 > 5 % → C, ngoại lệ C.2.3.2 (≤ 25 %, ≤ 3500, có CCTĐ) → không C; D: 250 > 5 %, ngoại lệ C.2.4.2 thỏa → E.
            Assert.Equal("E", h);
        }

        [Fact]
        public void HangB()
        {
            var (h, _) = X.HangNha(new List<GianPhong> { P(100, "A"), P(150, "B"), P(5000, "C3") }, null);
            Assert.Equal("B", h); // A = 100 (< 5 % của 5250 = 262, < 200) → không A; A+B = 250 > 200 → B
        }

        [Fact]
        public void HangC_CoAB_Nguong5PhanTram_KhongCoAB_10PhanTram()
        {
            // Không có phòng A, B: C2 chiếm 6 % < 10 % → không C; A+B+C1–3+D = 6 % > 5 % → D.
            Assert.Equal("D", X.HangNha(new List<GianPhong> { P(600, "C2"), P(9400, "E") }, null).hang);
            // Có phòng A (50 m², dưới ngưỡng A, B): ngưỡng C là 5 % → 650 / 10000 = 6,5 % → C.
            Assert.Equal("C", X.HangNha(new List<GianPhong> { P(50, "A"), P(600, "C2"), P(9350, "E") }, null).hang);
        }

        [Fact]
        public void HangC_KhongCoAB_DuoiNguong10PhanTram_ThanhD()
        {
            var (h, _) = X.HangNha(new List<GianPhong> { P(600, "C2"), P(9400, "D") }, null);
            Assert.Equal("D", h);
        }

        [Fact]
        public void HangC4_KhongTinhVaoC()
        {
            // C.2.3.1 chỉ cộng C1, C2, C3; toàn nhà C4 → không C, không D → E.
            var (h, _) = X.HangNha(new List<GianPhong> { P(5000, "C4") }, null);
            Assert.Equal("E", h);
        }

        [Fact]
        public void GianPhongTrong_DungGoiYNganh()
        {
            var (h, _) = X.HangNha(new List<GianPhong> { new GianPhong { DienTich = 3000 } }, "C");
            Assert.Equal("C", h);
        }

        [Fact]
        public void TaiTrongChay_TuXepC()
        {
            var (h, _) = X.HangNha(new List<GianPhong> { new GianPhong { DienTich = 3000, TaiTrongChay = 100 } }, null);
            Assert.Equal("E", h); // C4 → nhà E theo C.2
        }

        [Fact]
        public void ChiCoGianKhongPhanHang_E()
        {
            Assert.Equal("E", X.HangNha(new List<GianPhong> { P(500, "KPH") }, null).hang);
        }
    }
}
