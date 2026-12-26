using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.HoSo;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Các cỡ nhà từng làm phần mềm dừng giữa chừng hoặc ra cấu kiện không đạt vì kích thước lấy sẵn quá nhỏ.</summary>
    public class CoNhaKhacNhauTests
    {
        private static CongTrinh Nha(double rong, double buoc = 6000, double? cao = null, double? cauTruc = null, LoaiKhung? khung = null, int soBuoc = 8) =>
            DungTuThongSo.Dung(new ThongSoNhanh { BeRong = rong, ChieuDai = soBuoc * buoc, Buoc = buoc, CaoDoDinhCot = cao, SucNangCauTruc = cauTruc, LoaiKhung = khung }).CongTrinh;

        private static KetQuaThietKeTongHop ThietKe(CongTrinh ct)
        {
            string tep = Path.Combine(Path.GetTempPath(), $"conha_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(ct));
            try { return ThietKeTongHop.Chay(tep, "26/12/2026", "TM.pdf"); }
            finally { File.Delete(tep); }
        }

        /// <summary>Chân đố nóc gió rơi cách điểm chia có sẵn vài mm: trước đây sinh thanh cực ngắn, ma trận độ cứng suy biến.</summary>
        [Theory]
        [InlineData(12500)]
        [InlineData(13000)]
        [InlineData(13500)]
        public void Nha_cao_co_noc_gio_giai_duoc_va_giu_nguyen_tong_tai(double cao)
        {
            double Tong(double h)
            {
                var m = DungMoHinh.Dung(Nha(24000, cao: h)).MoHinh!;
                var l = new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong()); l.Lap();
                var ds = new DungSoDoTinh(l, CauHinhNoiLuc.MacDinh(), new KhaiBaoNoiLuc());
                var g = GiaiKhung.Giai(ds.Dung(ds.TenKhung.ElementAt(1)).SoDo);
                foreach (var t in g.SoDo.Thanh) Assert.True(g.SoDo.ChieuDai(t) > 0.015, $"thanh {t.So} dài {g.SoDo.ChieuDai(t)} m");
                // Hoạt tải mái không phụ thuộc chiều cao cột
                return g.KetQua.Where(k => k.Ma.StartsWith("HT", StringComparison.Ordinal)).Sum(k => k.PhanLuc.Values.Sum(r => r[1]));
            }
            double chuan = Tong(8000);
            Assert.True(chuan > 1);
            Assert.Equal(1, Tong(cao) / chuan, 3);
        }

        [Fact]
        public void Nha_co_cau_truc_tu_ha_day_mong_de_chon_bu_long_neo()
        {
            var kq = ThietKe(Nha(24000, cao: 8000, cauTruc: 10));
            Assert.True(kq.Dat, string.Join("\n", kq.Btct.Bang.Where(b => b.KetLuan != "ĐẠT").Select(b => b.Ma + " " + b.ChiPhoi)));
            double sau = kq.Btct.ChieuSauMongTuDong!.Value;
            Assert.InRange(sau, 1600, 3000);
            var ct = DocGhiMoHinh.DocChuoi(kq.JsonDaThietKe).CongTrinh!;
            Assert.Null(ct.KetCau!.DiaChat?.ChieuSauChonMong);
            Assert.Equal(-sau, DungMoHinh.Dung(ct).MoHinh!.KetCau.ZDayMong);
            Assert.Contains(kq.Btct.CanhBao, c => c.Contains("tự hạ"));
        }

        [Fact]
        public void Nguoi_dung_an_dinh_chieu_sau_mong_thi_giu_va_noi_can_sau_bao_nhieu()
        {
            var ct = Nha(24000, cao: 8000, cauTruc: 10); (ct.KetCau ??= new()).DiaChat = new DiaChatKhaiBao { SucChiuTai = 150, ChieuSauChonMong = 1500 };
            var kq = new ThietKeBtct(ThietKeThepXong(ct)).Chay();
            Assert.False(kq.Dat); Assert.Null(kq.ChieuSauMongTuDong);
            Assert.Contains(kq.CanhBao, c => c.Contains("Cần đáy móng sâu ít nhất"));
        }

        private static CongTrinh ThietKeThepXong(CongTrinh ct) => new ThietKeKhungThep().ThietKe(ct).CongTrinh;

        [Theory]
        [InlineData(10000)]
        [InlineData(12000)]
        public void Buoc_khung_lon_noc_gio_tu_tang_co(double buoc)
        {
            var kq = new ThietKeKhungThep().ThietKe(Nha(24000, buoc, soBuoc: 6));
            foreach (var k in kq.Phu!.NocGio.Concat(kq.Phu.ChanMai).SelectMany(p => p.Muc)) Assert.True(k.Dat, $"{k.Ten}: {k.CongThuc}");
            var tang = kq.CongTrinh.KetCau!.TuChon!.NocGio!;
            // Bản vẽ dựng lại từ mô hình đã ghi phải mang đúng cỡ đã tính, kiểm tra lại vẫn đạt
            var m = DungMoHinh.Dung(JsonTuyChon.Doc<CongTrinh>(JsonTuyChon.Ghi(kq.CongTrinh))).MoHinh!;
            var n = m.KetCau.NocGio[0];
            Assert.Equal(tang.XaGoCao, n.XaGoDo.H); Assert.Equal(tang.HangXaGoMai, n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoMai && t.Ben > 0));
            var l = new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong()); var tai = l.Lap();
            foreach (var k in new ThietKeNocGio(CauHinhThietKeThep.MacDinh()).ThietKe(m, tai, l).SelectMany(p => p.Muc)) Assert.True(k.Dat, $"{k.Ten}: {k.CongThuc}");
        }

        [Fact]
        public void Khung_btct_dam_mai_hep_thi_tru_noc_gio_dung_bu_long_xuyen_dam()
        {
            var ct = Nha(36000, cao: 8000, khung: LoaiKhung.Btct);
            var kq = new ThietKeBtct(ct).Chay();
            Assert.All(kq.CauKien.Where(c => c.Nhom == "Nóc gió").SelectMany(c => c.KiemTra), k => Assert.True(k.Dat, $"{k.Ten}: {k.BieuThuc}"));
            Assert.True(ct.KetCau!.TuChon!.NocGio!.BuLongXuyenDam);
            Assert.True(DungMoHinh.Dung(ct).MoHinh!.KetCau.NocGio[0].BuLongXuyenDam);
        }

        [Fact]
        public void Tru_tuong_chan_mai_va_giang_mai_tu_tang_co()
        {
            var chanMai = new ThietKeKhungThep().ThietKe(Nha(24000, cao: 8000, cauTruc: 5)).Phu!.ChanMai;
            Assert.All(chanMai, p => Assert.True(p.Dat, p.Ten));
            Assert.NotEqual(chanMai[0].SoBo, chanMai[0].TietDien);
            var cao = new ThietKeKhungThep().ThietKe(Nha(24000, cao: 20000)).Phu!;
            Assert.True(cao.GiangMai!.Dat, cao.GiangMai.TietDien); Assert.StartsWith("2L", cao.GiangMai.TietDien);
        }

        [Fact]
        public void Dai_mai_cac_hang_xa_go_cong_lai_bang_ca_mai()
        {
            // Hai hàng: dầm đơn giản có hai đầu thừa, lời giải tay R2 = L(L/2 − s1)/(s2 − s1)
            var r = ThietKeNocGio.DaiXaGoMai(new[] { 0.2, 1.4 }, 1.75);
            Assert.Equal(1.75 * (0.875 - 0.2) / 1.2, r[1], 9); Assert.Equal(1.75, r.Sum(), 9);
            Assert.Equal(1.75, ThietKeNocGio.DaiXaGoMai(new[] { 0.2, 0.7, 1.1, 1.6 }, 1.75).Sum(), 9);
        }
    }
}
