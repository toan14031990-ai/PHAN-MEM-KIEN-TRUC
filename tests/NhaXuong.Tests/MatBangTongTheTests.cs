using System;
using System.Linq;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mặt bằng tổng thể, diện tích sử dụng đất và khối lượng sân đường, mái đón.</summary>
    public class MatBangTongTheTests
    {
        private static MoHinhDaDung Dung(string mau, bool canhQuan = true)
        {
            var ct = DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim(mau)!.ThongSo).CongTrinh; ct.KienTruc.CanhQuan = canhQuan;
            return DungMoHinh.Dung(ct).MoHinh!;
        }

        [Theory]
        [InlineData("T3T-30x54"), InlineData("B3T-60x90"), InlineData("T24-6-8-5T"), InlineData("T2x24-8-9-10T-VP2")]
        public void To_tong_the_sach_loi_dien_tich_khop_khu_dat(string mau)
        {
            var m = Dung(mau); var c = ChuanBanVe.MacDinh(); var s = SanDuongDinhVi.Dung(m)!; var d = s.DienTich();
            foreach (var kho in new[] { "A3", "A1" })
            {
                var to = new MatBangTongThe(m, c, new TuyChonMatBang { KhoGiay = kho }).Tao();
                Assert.False(to.QuaKho); Assert.Empty(KiemTraBanVe.KiemTra(to, c));
            }
            Assert.Equal(d.KhuDat, d.Nha + d.NhaBaoVe + d.NhaXe + d.Nhua + d.Lat + d.Co + d.Khac, 3);
            Assert.All(new[] { d.Nha, d.Nhua, d.Lat, d.Co }, v => Assert.True(v > 0)); Assert.True(d.Khac >= -1e-6);
            Assert.InRange(d.MatDo, 10, 70);
            // Mọi vật nằm trong khu đất; bãi đỗ xe chữa cháy vẽ ra không ngắn hơn chiều dài cần quá một bước làm tròn khi đủ chỗ quanh nhà.
            Assert.All(s.Vat.OfType<VatDat>(), v => { Assert.InRange(v.X, s.X0, s.X1); Assert.InRange(v.Y, s.Y0, s.Y1); });
        }

        [Fact]
        public void Chi_co_to_tong_the_khi_bat_canh_quan()
        {
            static string[] Ma(MoHinhDaDung m) => new XepHoSo(m, ChuanBanVe.MacDinh(), CauHinhHoSo.MacDinh(), null, "01/01/2027").Tao().ToDanhSo.SelectMany(t => t.MaHinh).ToArray();
            var co = Ma(Dung("T3T-30x54")); Assert.Equal("MB-TONG-THE", co[0]); Assert.Single(co, "MB-TONG-THE");
            var khong = Dung("T3T-30x54", false); Assert.DoesNotContain("MB-TONG-THE", Ma(khong));
            Assert.Empty(KhoiLuongNgoaiThat.SanDuong(khong)); Assert.DoesNotContain(XemTruoc.HinhTongThe, XemTruoc.CacHinh(khong));
        }

        [Fact]
        public void Khoi_luong_san_duong_khop_hinh_ve()
        {
            var m = Dung("B3T-60x90"); var s = SanDuongDinhVi.Dung(m)!; var d = s.DienTich(); var kl = s.KhoiLuong();
            double V(string dau) => kl.Single(q => q.MoTa.StartsWith(dau, StringComparison.Ordinal)).GiaTri;
            Assert.Equal(d.Nhua, V("Rải thảm mặt đường bê tông nhựa chặt C12,5"), 6); Assert.Equal(d.Nhua * 0.25, V("Làm móng đường cấp phối đá dăm lớp dưới"), 6);
            Assert.Equal(s.Vat.OfType<VatDat>().Count(v => v.Loai == LoaiVatSan.Den), V("Cung cấp, lắp đặt cột đèn đường")); Assert.Equal(3, V("Cung cấp, lắp đặt cột cờ"));
            Assert.Equal(d.Co, V("Trồng thảm cỏ") + V("Cung cấp, lắp đặt bó vỉa") * 0.15, 6);
            // Bó vỉa tính tay: đường nội bộ có hai mép nên không ngắn hơn chu vi mép ngoài đường trừ cổng, trừ phần bo góc.
            double ngoai = 2 * (s.NgoaiPhai - s.NgoaiTrai + s.NgoaiSau - s.NgoaiTruoc) / 1000; Assert.InRange(V("Cung cấp, lắp đặt bó vỉa"), ngoai, 3 * ngoai);
        }

        [Fact]
        public void Mai_don_co_trong_khoi_luong_mat_tien()
        {
            var m = Dung("T3T-30x54", false); var c = ChuanBanVe.MacDinh(); var mai = PhuKienMau.Canopy(m, c); Assert.NotEmpty(mai);
            var kl = KhoiLuongNgoaiThat.MatTienMaiDon(m, c); double h = c.MatDung.CanopyCao;
            Assert.Equal(mai.Sum(q => 2 * q.Dai * q.Vuon + (q.Dai + 2 * q.Vuon) * h) / 1e6, kl.Where(q => q.MoTa.Contains("mái đón ốp")).Sum(q => q.GiaTri), 2);
            Assert.Equal(mai.Any(q => q.Treo.Count > 0), kl.Any(q => q.MoTa.Contains("thanh treo mái đón")));
        }

    }
}
