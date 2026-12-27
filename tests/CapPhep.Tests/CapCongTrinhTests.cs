using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Ca kiểm tra lấy từ các ví dụ Phụ lục III Thông tư 34/2026/TT-BXD.</summary>
    public class CapCongTrinhTests
    {
        private static readonly XacDinhCapCongTrinh X = new XacDinhCapCongTrinh(CauHinhCapPhep.MacDinh());

        [Fact]
        public void ViDu6_KhoHang_CapIII()
        {
            // Kho hàng: 1 tầng, nhịp 24 m, sàn 6.000 m², cao 12 m → cao: III, tầng: IV, sàn: III, nhịp: III → cấp III.
            var (cap, dg) = X.Tinh(new CongTrinh { Loai = "NhaKho", SoTang = 1, NhipLonNhat = 24, TongDienTichSan = 6000, ChieuCao = 12 });
            Assert.Equal(CapCongTrinh.III, cap);
            Assert.Contains(dg, s => s.Contains("Số tầng cao = 1 → Cấp IV"));
        }

        [Fact]
        public void ViDu6_NhaSanXuatChinh_CapII()
        {
            // Nhà SX: 1 tầng, nhịp 60 m, 10.000 m², cao 18 m → cao III, tầng IV, sàn III (10.000 thuộc 1÷10 nghìn), nhịp II → cấp II.
            var (cap, dg) = X.Tinh(new CongTrinh { Loai = "NhaSanXuat", SoTang = 1, NhipLonNhat = 60, TongDienTichSan = 10000, ChieuCao = 18 });
            Assert.Equal(CapCongTrinh.II, cap);
            Assert.Contains(dg, s => s.Contains("Tổng diện tích sàn (m²) = 10.000 → Cấp III"));
            Assert.Contains(dg, s => s.Contains("Nhịp kết cấu lớn nhất (m) = 60 → Cấp II"));
        }

        [Fact]
        public void ViDu4_KhoThan_CapI()
        {
            // Kho than tròn: sàn 11.300 m² → II; nhịp 120 m → I; cao 20 m → III → cấp I.
            var (cap, _) = X.Tinh(new CongTrinh { Loai = "NhaKho", SoTang = 1, NhipLonNhat = 120, TongDienTichSan = 11300, ChieuCao = 20 });
            Assert.Equal(CapCongTrinh.I, cap);
        }

        [Fact]
        public void ViDu4_ThapTraoDoiNhiet_CapI()
        {
            // Tháp trao đổi nhiệt: 8 tầng (II), cao 82 m (I), sàn 5.400 m² (III) → cấp I.
            var (cap, _) = X.Tinh(new CongTrinh { Loai = "NhaSanXuat", SoTang = 8, ChieuCao = 82, TongDienTichSan = 5400 });
            Assert.Equal(CapCongTrinh.I, cap);
        }

        [Theory]
        [InlineData(6, 1, CapCongTrinh.IV)]
        [InlineData(6.1, 1, CapCongTrinh.III)]
        [InlineData(28, 7, CapCongTrinh.III)]
        [InlineData(28.5, 8, CapCongTrinh.II)]
        [InlineData(75, 24, CapCongTrinh.II)]
        [InlineData(76, 25, CapCongTrinh.I)]
        [InlineData(201, 51, CapCongTrinh.DacBiet)]
        public void Bang2_Muc21_ChieuCao_SoTang(double cao, int tang, CapCongTrinh mongDoi)
        {
            var (cap, _) = X.Tinh(new CongTrinh { Loai = "NhaSanXuat", ChieuCao = cao, SoTang = tang });
            Assert.Equal(mongDoi, cap);
        }

        [Fact]
        public void ChungCu_ChieuCaoPccc_HSao150()
        {
            // Nhà nhóm F1.3 (chung cư): H* = 150 m → cao 160 m là cấp đặc biệt.
            var (cap, _) = X.Tinh(new CongTrinh { Loai = "ChungCu", ChieuCao = 160, SoTang = 45 });
            Assert.Equal(CapCongTrinh.DacBiet, cap);
            var (cap2, _) = X.Tinh(new CongTrinh { Loai = "NhaSanXuat", ChieuCao = 160, SoTang = 45 });
            Assert.Equal(CapCongTrinh.I, cap2);
        }

        [Fact]
        public void TangHam_DoSau()
        {
            Assert.Equal(CapCongTrinh.II, X.Tinh(new CongTrinh { Loai = "VanPhong", SoTang = 3, ChieuCao = 12, SoTangHam = 2 }).cap);
            Assert.Equal(CapCongTrinh.II, X.Tinh(new CongTrinh { Loai = "VanPhong", SoTang = 3, ChieuCao = 12, DoSauNgam = 19 }).cap);
        }

        [Fact]
        public void PhuLucI_BenhVien100Giuong_CapIII()
        {
            // Ví dụ 2 Phụ lục III: 100 giường bệnh lưu trú → cấp III theo quy mô công suất.
            var (cap, _) = X.Tinh(new CongTrinh { Loai = "YTe", SoTang = 2, ChieuCao = 8, MaPhuLucI = "1.1.2.1", CongSuat = 100 });
            Assert.Equal(CapCongTrinh.III, cap);
        }

        [Fact]
        public void PhuLucI_CongSuatCaoHonKetCau()
        {
            // Nhà máy sản phẩm nhựa 20 nghìn tấn/năm → cấp I dù nhà chỉ cấp III.
            var (cap, _) = X.Tinh(new CongTrinh { Loai = "NhaSanXuat", SoTang = 1, ChieuCao = 10, TongDienTichSan = 5000, MaPhuLucI = "1.2.7.2e", CongSuat = 20 });
            Assert.Equal(CapCongTrinh.I, cap);
        }
    }
}
