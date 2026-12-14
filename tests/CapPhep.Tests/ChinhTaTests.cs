using System.Linq;
using CapPhep.Core.ChinhTa;
using CapPhep.Core.DocTep;
using Xunit;

namespace CapPhep.Tests
{
    public class ChinhTaTests
    {
        private static readonly KiemTraChinhTa Kt = KiemTraChinhTa.MacDinh;

        [Theory]
        [InlineData("Cụm công nghiệp Cao Thắng, thành phó Hải Phòng", "thành phố Hải Phòng")]
        [InlineData("SỞ TÀI CHÍNH THÀNH PHÓ HẢI PHÒNG", "THÀNH PHỐ HẢI PHÒNG")]
        [InlineData("Giá kệ, xe đầy và bàn thao tác.", "xe đẩy và bàn")]
        [InlineData("Sản xuất, giacông khuôn đùnnhôm địnhhình", "gia công khuôn đùn nhôm định hình")]
        [InlineData("Tổng vôn đầu tư của dự án", "Tổng vốn đầu tư")]
        [InlineData("Lô CN08, Khu công nghiệp Gia Bình H, xã Thái Bảo", "Gia Bình II, xã")]
        [InlineData("GIẦY CHỨNG NHẬN ĐĂNG KÝ ĐẦU TƯ", "GIẤY CHỨNG NHẬN")]
        public void TuSuaTheoNguCanh(string vao, string phaiCo) => Assert.Contains(phaiCo, Kt.Sua(vao).VanBan);

        [Theory]
        [InlineData("xã Thanh Miện, thành phố Hải Phòng")]          // tên riêng giữ nguyên
        [InlineData("90.000.000.000 VNĐ (Chín mươi tỷ đồng)")]       // viết tắt giữ nguyên
        [InlineData("CÔNG TY TNHH ALPHA TECHNOLOGY SAMPLE")]    // tên nước ngoài
        [InlineData("về việc ban hành quy định")]
        [InlineData("12.000 sản phẩm/năm tương đương 636 tấn/năm")]
        public void KhongSuaChuDung(string vao)
        {
            var kq = Kt.Sua(vao);
            Assert.Equal(vao, kq.VanBan);
            Assert.Empty(kq.NghiNgo);
        }

        [Fact]
        public void DonKyTuRac()
        {
            var kq = Kt.Sua("? ñ ˜ ˜ AA . Sản xuất khuôn ¡");
            Assert.DoesNotContain("ñ", kq.VanBan);
            Assert.DoesNotContain("˜", kq.VanBan);
            Assert.DoesNotContain("¡", kq.VanBan);
            Assert.True(kq.SoKyTuRac >= 4);
        }

        [Fact]
        public void DanhDauNghiNgo_ChuSaiCauTao()
        {
            var kq = Kt.Sua("sản phẩm xyzq khuôn");
            Assert.Contains(kq.NghiNgo, n => n.Goc == "xyzq");
        }

        [Theory]
        [InlineData("thành", true)] [InlineData("phố", true)] [InlineData("nghiêng", true)] [InlineData("quyền", true)]
        [InlineData("gì", true)] [InlineData("khuỷu", true)] [InlineData("tháp", true)] [InlineData("thàp", false)]
        [InlineData("chfrng", false)] [InlineData("ngk", false)]
        public void CauTaoAmTiet(string w, bool hopLe) => Assert.Equal(hopLe, KiemTraChinhTa.HopLe(w));

        [Fact]
        public void MucTieu_BoRacDauO()
        {
            const string gcn = "2. Mục tiêu dự án: Mã ngành VSIC\n1 ? ñ ˜ ˜ AA . Sản xuất, gia công khuôn đùn nhôm định hình 2599\n3. Quy mô dự án: 100 tấn\n";
            var hs = DocGiayChungNhan.Doc(Kt.Sua(gcn).VanBan).HoSo;
            Assert.StartsWith("Sản xuất", hs.MucTieu.Single().NoiDung);
        }
    }
}
