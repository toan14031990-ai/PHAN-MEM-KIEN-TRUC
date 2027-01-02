using System.Linq;
using NhaXuong.Core;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Ô chọn cầu trục ở giao diện gọn.</summary>
    public class CauTrucCoBanTests
    {
        private static PhuongAnNhap Nha(double cao, double rong = 48000, double? sucNang = null)
        {
            var pa = new PhuongAnNhap();
            pa.NhanMoHinh(DungTuThongSo.Dung(new ThongSoNhanh { BeRong = rong, ChieuDai = 72000, CaoDoDinhCot = cao, SucNangCauTruc = sucNang, LoaiKhung = LoaiKhung.ThepTienChe }).CongTrinh);
            return pa;
        }

        private static void KhongLoiCauTruc(PhuongAnNhap pa)
        {
            var kq = pa.KiemTra();
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo != MucDo.ThongTin && t.DuongDan.StartsWith("cauTruc"));
        }

        [Fact]
        public void BatCauTruc_TuChonDinhRay_DuKheHo()
        {
            var pa = Nha(9000);
            var o = new CauTrucCoBan(pa.CongTrinh);
            Assert.False(o.Co);
            o.DatCo(true);
            Assert.Null(o.DatSucNang(10));
            Assert.True(o.CapNhat());
            Assert.Equal(new[] { 1, 2 }, pa.CongTrinh.CauTruc.Select(c => c.Nhip));
            Assert.Equal(10, o.SucNang);
            KhongLoiCauTruc(pa);
            Assert.False(o.MoTa().Thieu);
            Assert.False(o.CapNhat()); // nhà không đổi thì không tính lại
        }

        [Fact]
        public void DinhRay_TrungVoiCachDungTuMoTa()
        {
            var mau = Nha(9000, sucNang: 10).CongTrinh.CauTruc;
            var pa = Nha(9000);
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.DatCo(true); o.DatSucNang(10); o.CapNhat();
            foreach (var (a, b) in mau.Zip(pa.CongTrinh.CauTruc, (a, b) => (a, b)))
            {
                Assert.Equal(a.TimRayDenTruc, b.TimRayDenTruc);
                Assert.InRange(b.CaoDoDinhRay, a.CaoDoDinhRay - 100, a.CaoDoDinhRay + 100);
                Assert.Equal((a.DamCauTruc.ChieuCao, a.DamCauTruc.BeRongCanh), (b.DamCauTruc.ChieuCao, b.DamCauTruc.BeRongCanh));
            }
        }

        [Fact]
        public void MoPhuongAnCoSan_KhongDoi_DenKhiSuaKichThuoc()
        {
            var pa = Nha(9000, sucNang: 5);
            string truoc = JsonTuyChon.Ghi(pa.CongTrinh.CauTruc);
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.CapNhat();
            Assert.Equal(truoc, JsonTuyChon.Ghi(pa.CongTrinh.CauTruc));
            double ray = pa.CongTrinh.CauTruc[0].CaoDoDinhRay;
            pa.CongTrinh.KhoiNha.CaoDoDinhCot = 12000;
            o.CapNhat();
            Assert.InRange(pa.CongTrinh.CauTruc[0].CaoDoDinhRay, ray + 2500, ray + 3200);
            KhongLoiCauTruc(pa);
        }

        [Fact]
        public void SoNhapTay_GiuNguyen()
        {
            var pa = Nha(9000, sucNang: 5);
            pa.CongTrinh.CauTruc[0].CaoDoDinhRay = 5000;
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.CapNhat();
            pa.CongTrinh.KhoiNha.CaoDoDinhCot = 12000;
            o.CapNhat();
            Assert.Equal(5000, pa.CongTrinh.CauTruc[0].CaoDoDinhRay);
            Assert.True(pa.CongTrinh.CauTruc[1].CaoDoDinhRay > 8000);
            Assert.Contains("nhập tay", o.MoTa().Chu);
        }

        [Fact]
        public void TatRoiBat_DuocSoCu_BoNhip_ConItNhatMotNhip()
        {
            var pa = Nha(9000, sucNang: 5);
            var c = pa.CongTrinh.CauTruc;
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.CapNhat();
            Assert.True(o.DatNhip(1, false));
            Assert.False(o.DatNhip(2, false));
            Assert.Equal(2, Assert.Single(c).Nhip);
            o.DatCo(false);
            Assert.Empty(c);
            o.DatCo(true);
            Assert.Equal(2, Assert.Single(c).Nhip);
            o.DatSucNang(10);
            o.DatNhip(1, true);
            Assert.Equal(new[] { 1, 2 }, c.Select(x => x.Nhip));
            Assert.Equal(10, o.SucNang);
        }

        [Fact]
        public void DoiChieuRong_CauTrucTheoSoNhipMoi()
        {
            var pa = Nha(10000, sucNang: 5);
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.CapNhat();
            foreach (var (rong, n) in new[] { ("72000", 3), ("24000", 1), ("48000", 2) })
            {
                KichThuocCoBan.Ghi(pa.CongTrinh.KhoiNha, KichThuocCoBan.Rong, rong);
                o.CapNhat();
                Assert.Equal(Enumerable.Range(1, n), pa.CongTrinh.CauTruc.Select(c => c.Nhip));
                KhongLoiCauTruc(pa);
            }
        }

        [Fact]
        public void NhaHaiTang_BaoDungChieuCaoTangTrenCan()
        {
            var pa = new PhuongAnNhap();
            pa.NhanMoHinh(DungTuThongSo.Dung(new ThongSoNhanh { BeRong = 33000, ChieuDai = 78000, SoTangXuong = 2, ChieuCaoTangXuong = 4500, CaoDoDinhCot = 9000, LoaiKhung = LoaiKhung.ThepTienChe }).CongTrinh);
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.DatCo(true); o.CapNhat();
            var (chu, thieu) = o.MoTa();
            Assert.True(thieu);
            var m = System.Text.RegularExpressions.Regex.Match(chu, @"cao từ ([\d.]+) m \(đang 4\.5 m\)");
            Assert.True(m.Success, chu);
            // Nâng tầng trên đúng mức đã báo thì dùng được.
            pa.CongTrinh.KhoiNha.CaoDoDinhCot = 4500 + 1000 * double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            o.CapNhat();
            Assert.False(o.MoTa().Thieu, o.MoTa().Chu);
            KhongLoiCauTruc(pa);
        }

        [Fact]
        public void NhaHaiTang_CauTrucVeOMatBangTangTrenCung()
        {
            var pa = new PhuongAnNhap();
            pa.NhanMoHinh(DungTuThongSo.Dung(new ThongSoNhanh { BeRong = 33000, ChieuDai = 78000, SoTangXuong = 2, ChieuCaoTangXuong = 6000, CaoDoDinhCot = 13000, LoaiKhung = LoaiKhung.ThepTienChe }).CongTrinh);
            var o = new CauTrucCoBan(pa.CongTrinh);
            o.DatCo(true); o.CapNhat();
            var m = pa.KiemTra().MoHinh!;
            var c = ChuanBanVe.MacDinh();
            foreach (int tang in new[] { 1, 2 })
            {
                var to = new MatBangKienTruc(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }) { TangXuong = tang == 1 ? null : tang }.Tao();
                Assert.Equal(tang == 2, to.ThucThe.OfType<Chu>().Any(x => x.NoiDung.StartsWith("CẦU TRỤC Q = 5 T")));
                Assert.Empty(KiemTraBanVe.KiemTra(to, c));
            }
        }

        [Theory]
        [InlineData(0)] [InlineData(-5)] [InlineData(5000)] [InlineData(double.NaN)]
        public void SucNangSai_BaoLoi(double tan) => Assert.NotNull(new CauTrucCoBan(Nha(9000, sucNang: 5).CongTrinh).DatSucNang(tan));
    }
}
