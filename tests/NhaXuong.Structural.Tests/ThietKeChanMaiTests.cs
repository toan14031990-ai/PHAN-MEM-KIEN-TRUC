using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Tường chắn mái: thép chọn sẵn phải đạt ở mọi vùng gió, gió trên tường được đưa vào khung chính.</summary>
    public class ThietKeChanMaiTests
    {
        private static CongTrinh Mau(string vung, double buoc = 6000, double cao = 0, bool co = true)
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 8 * buoc, Buoc = buoc, VungGio = vung, TuongChanMai = co }).CongTrinh;
            if (cao > 0) ct.KienTruc!.Mai!.CaoTuongChanMai = cao;
            return ct;
        }

        private static (MoHinhDaDung M, KetQuaTaiTrong Tai) Lap(CongTrinh ct)
        {
            var m = DungMoHinh.Dung(ct).MoHinh!;
            return (m, new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong()).Lap());
        }

        [Theory]
        [InlineData("I-A", 6000, 0)]
        [InlineData("II-B", 6000, 0)]
        [InlineData("II-B", 8000, 3000)]
        [InlineData("III-B", 7500, 2000)]
        [InlineData("V-B", 6000, 3000)]
        [InlineData("II-B", 9000, 3500)]
        public void Thep_chon_san_dat(string vung, double buoc, double cao)
        {
            var (m, tai) = Lap(Mau(vung, buoc, cao));
            var ds = new ThietKeChanMai(CauHinhThietKeThep.MacDinh()).ThietKe(m, tai);
            Assert.Equal(new[] { "Trụ tường chắn mái", "Xà gồ tường chắn mái" }, ds.Select(d => d.Ten));
            foreach (var k in ds.SelectMany(d => d.Muc)) Assert.True(k.GiaTri >= 0 && k.Dat, $"{vung} {buoc} {cao} {ds[0].TietDien} {k.Ten}: {k.CongThuc}");
        }

        [Fact]
        public void Khung_btct_cung_kiem_tra()
        {
            var ct = Mau("II-B"); ct.KhoiNha.LoaiKhung = LoaiKhung.Btct;
            var ds = new ThietKeBtct(ct).Chay().CauKien.Where(c => c.Nhom == "Tường chắn mái").ToList();
            Assert.Equal(2, ds.Count);
            foreach (var k in ds.SelectMany(c => c.KiemTra)) Assert.True(k.Dat, $"{k.Ten}: {k.BieuThuc}");
        }

        [Fact]
        public void Gio_tuong_chan_vao_dinh_cot_hai_ben_cung_chieu()
        {
            var (m, tai) = Lap(Mau("II-B"));
            var tc = tai.Khung.SelectMany(k => k.Tai).Where(t => t.DienGiai.Contains("Tường chắn mái cao")).ToList();
            var mo = tai.Khung.SelectMany(k => k.Tai).Where(t => t.DienGiai.Contains("Tường chắn mái: M")).ToList();
            Assert.NotEmpty(tc); Assert.Equal(tc.Count, mo.Count);
            double h = (m.KienTruc.Mai.ChanMai!.ZDinh - m.KienTruc.Mai.CaoDoDinhCot) / 1000;
            // Đỉnh cột trong sơ đồ tính lệch vài cm so với cao độ đỉnh cột kiến trúc.
            foreach (var (f, q) in tc.Zip(mo)) Assert.InRange(-q.Q1 / (f.Q1 * h / 2), 0.95, 1.05);
            Assert.Contains(tc, t => t.Q1 > 0); Assert.Contains(tc, t => t.Q1 < 0);
        }

        [Fact]
        public void Chi_tinh_khi_co_tuong_chan()
        {
            var co = new ThietKeKhungThep().ThietKe(Mau("II-B"));
            Assert.Equal(2, co.Phu!.ChanMai.Count);
            var khong = new ThietKeKhungThep().ThietKe(Mau("II-B", co: false));
            Assert.Empty(khong.Phu!.ChanMai);
        }
    }
}
