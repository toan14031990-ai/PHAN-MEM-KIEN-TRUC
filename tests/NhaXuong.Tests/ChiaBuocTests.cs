using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    public class ChiaBuocTests
    {
        private readonly QuyTacThietKe _qt = QuyTacThietKe.MacDinh();

        [Theory]
        [InlineData(72000, 6000, 12, 6000)]
        [InlineData(120000, 6000, 20, 6000)]
        [InlineData(54000, 6000, 9, 6000)]
        [InlineData(90000, 7500, 12, 7500)]
        [InlineData(100000, 6000, 17, 100000.0 / 17)]
        [InlineData(5000, 6000, 1, 5000)]
        public void ChiaDeu_SoBuocGanBuocMongMuonNhat(double tong, double mongMuon, int soBuoc, double buoc)
        {
            var ds = ChiaBuoc.ChiaDeu(tong, mongMuon);
            Assert.Equal(soBuoc, ds.Count);
            Assert.All(ds, b => Assert.Equal(buoc, b, 6));
            Assert.Equal(tong, ds.Sum(), 6);
        }

        [Fact]
        public void BuocQuyChuan_KhongCanhBao()
        {
            var tb = new DanhSachThongBao();
            ChiaBuoc.KiemTraQuyChuan(new double[] { 6000, 7500, 9000, 12000 }, _qt, "khoiNha.buocCot", tb);
            Assert.Empty(tb);
        }

        [Fact]
        public void BuocLech_CanhBaoChiRoO()
        {
            var tb = new DanhSachThongBao();
            ChiaBuoc.KiemTraQuyChuan(new double[] { 6000, 6500, 100000.0 / 17 }, _qt, "khoiNha.buocCot", tb);
            Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "khoiNha.buocCot[1]" && t.NoiDung.Contains("lệch các bước quy chuẩn"));
            Assert.Contains(tb, t => t.DuongDan == "khoiNha.buocCot[2]" && t.NoiDung.Contains("không chẵn bội số"));
            Assert.DoesNotContain(tb, t => t.DuongDan == "khoiNha.buocCot[0]");
        }

        [Fact]
        public void ChiaBuocTuDong_ThongBaoKetQuaVaCanhBaoKhiLech()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiNha.BuocCot = null;
            ct.KhoiNha.ChiaBuoc = new Core.MoHinh.ChiaBuocTuDong { ChieuDaiTong = 100000, BuocMongMuon = 6000 };
            var kq = DungMoHinh.Dung(ct, _qt);
            Assert.True(kq.ThanhCong);
            Assert.Equal(17, kq.MoHinh!.BuocCot.Count);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "khoiNha.chiaBuoc.buocMongMuon");
            Assert.Equal(18, kq.MoHinh.LuoiTruc.TrucNgang.Count);
            Assert.Equal("18", kq.MoHinh.LuoiTruc.TrucNgang.Last().Ten);
        }
    }
}
