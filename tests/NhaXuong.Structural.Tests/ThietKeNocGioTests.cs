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
    /// <summary>Kiểm tra bền nóc gió: cỡ thép chọn sẵn phải đạt ở mọi vùng gió, lực dọc nhà có lời giải tay, khung BTCT cũng được kiểm tra.</summary>
    public class ThietKeNocGioTests
    {
        private static CongTrinh Mau(string vung, double buoc = 6000) =>
            DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 8 * buoc, Buoc = buoc, VungGio = vung }).CongTrinh;

        [Theory]
        [InlineData("I-A", "I150x75x5x7")]
        [InlineData("II-B", "I150x75x5x7")]
        [InlineData("III-B", "H148x100x6x9")]
        [InlineData("V-B", "H148x100x6x9")]
        [InlineData("II-B", "H148x100x6x9", 7500)]
        [InlineData("II-B", "H148x100x6x9", 8000)]
        [InlineData("II-B", "H148x100x6x9", 9000)]
        public void Thep_chon_san_dat_moi_vung_gio(string vung, string thep, double buoc = 6000)
        {
            var kq = new ThietKeKhungThep().ThietKe(Mau(vung, buoc));
            var ng = kq.Phu!.NocGio;
            Assert.Equal(new[] { "Khung nóc gió", "Liên kết nóc gió", "Xà gồ nóc gió", "Giằng dọc nóc gió", "Dầm phụ đỡ khung đầu nóc gió" }, ng.Select(p => p.Ten));
            Assert.Equal(thep, ng[0].TietDien);
            foreach (var k in ng.SelectMany(p => p.Muc)) { Assert.True(k.GiaTri >= 0 && k.GioiHan > 0, k.Ten); Assert.True(k.Dat, $"{vung} {k.Ten}: {k.CongThuc}"); }
        }

        [Fact]
        public void Tai_gio_vuot_suc_thi_bao_khong_dat()
        {
            var m = DungMoHinh.Dung(Mau("II-B")).MoHinh!;
            var l = new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong()); var tai = l.Lap();
            var truoc = new ThietKeNocGio(CauHinhThietKeThep.MacDinh()).ThietKe(m, tai, l);
            tai.Gio!.W3s10 *= 2;
            var sau = new ThietKeNocGio(CauHinhThietKeThep.MacDinh()).ThietKe(m, tai, l);
            // Lực giằng tỷ lệ thuận với áp lực gió; đường hàn góc trụ vượt sức.
            double Keo(System.Collections.Generic.List<KetQuaCauKienPhu> k) => k[3].Muc[0].GiaTri;
            Assert.Equal(2 * Keo(truoc), Keo(sau), 6);
            Assert.False(sau[1].Dat);
        }

        [Fact]
        public void Khung_btct_cung_kiem_tra_noc_gio()
        {
            var ct = Mau("II-B"); ct.KhoiNha.LoaiKhung = LoaiKhung.Btct;
            var kq = new ThietKeBtct(ct).Chay();
            var ng = kq.CauKien.Where(c => c.Nhom == "Nóc gió").ToList();
            Assert.Equal(5, ng.Count);
            Assert.Contains(ng[1].KiemTra, k => k.Ten.Contains("bu lông hoá chất"));
            foreach (var k in ng.SelectMany(c => c.KiemTra)) Assert.True(k.Dat, $"{k.Ten}: {k.BieuThuc}");
        }
    }
}
