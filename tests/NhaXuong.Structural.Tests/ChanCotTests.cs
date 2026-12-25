using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.HoSo;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Chân cột thép: bản đế, bu lông neo tính từ phản lực chân cột. Giá trị "tay" ghi kèm phép tính.</summary>
    public class ChanCotTests
    {
        private static string Mau(string ten) => Path.Combine(AppContext.BaseDirectory, "mau", ten + ".json");

        [Fact]
        public void PhanBo_LechTamLon_KhopTinhTay()
        {
            // N = 1000 kN, M = 500 kNm, bản đế 600×1000, bu lông cách tim 400:
            // N/BL = 1,667; 6M/BL² = 5 → 6,667 / −3,333 MPa; c = 666,7; a = 500 − 222,2 = 277,8; y = 677,8; T = (500 − 1000·0,2778)/0,6778 = 327,9 kN
            var k = TinhChanCot.PhanBo(1000e3, 500e6, 600, 1000, 400);
            Assert.Equal(6.667, k.SMax, 3); Assert.Equal(-3.333, k.SMin, 3);
            Assert.Equal(327.87, k.T / 1e3, 2);
        }

        [Fact]
        public void PhanBo_NenDeu_KhongKeoBuLong_Va_NhoChiaHaiHang()
        {
            Assert.Equal(0, TinhChanCot.PhanBo(1000e3, 50e6, 600, 1000, 400).T);
            // Nhổ 100 kN, M = 0: mỗi hàng 50 kN; thêm M = 10 kNm trên cánh tay đòn 800: + 12,5 kN
            Assert.Equal(50e3, TinhChanCot.PhanBo(-100e3, 0, 600, 1000, 400).T, 3);
            Assert.Equal(62.5e3, TinhChanCot.PhanBo(-100e3, 10e6, 600, 1000, 400).T, 3);
        }

        [Fact]
        public void HeSoOBaCanh_NoiSuy_VaKhongLonHonCongXon()
        {
            Assert.Equal(0.112, TinhChanCot.Alpha3(1), 6);
            Assert.Equal(0.133, TinhChanCot.Alpha3(3), 6);
            Assert.Equal(0.5 * 5 * 40 * 40, TinhChanCot.MoMenBaCanh(5, 200, 40), 6);
            Assert.True(TinhChanCot.MoMenBaCanh(5, 200, 110) <= 0.5 * 5 * 110 * 110);
        }

        private static readonly ConcurrentDictionary<string, KetQuaThietKeTongHop> _kq = new();
        private static KetQuaThietKeTongHop Chay(string ten) => _kq.GetOrAdd(ten, t => ThietKeTongHop.Chay(Mau(t), "12/12/2026", "TM.pdf"));
        private static MoHinhDaDung MoHinh(string ten) => DungMoHinh.Dung(DocGhiMoHinh.DocChuoi(Chay(ten).JsonDaThietKe).CongTrinh!, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh()).MoHinh!;

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        public void ThietKe_GhiVaoMoHinh_BanVeVaMoHinhDungChungSoLieu(string ten)
        {
            Assert.True(Chay(ten).Dat);
            var kc = MoHinh(ten).KetCau;
            foreach (var c in kc.Cot.Where(c => c.Cot.Loai != LoaiCot.VanPhong))
            {
                var cc = c.ChanCot!;
                Assert.True(cc.DaTinh, c.Ma);
                Assert.InRange(cc.HeSoSuDung, 0.05, 1.0);
                Assert.True(cc.BanDeB >= c.TietDien.B && cc.BanDeH > c.TietDien.H);
                Assert.Equal(cc.SoBuLong, cc.BuLong.Distinct().Count());
                // Bu lông nằm trong bản đế, không trùng cánh, bụng cột
                foreach (var (b, h) in cc.BuLongCot)
                {
                    Assert.True(Math.Abs(b) + 1.2 * cc.DuongKinh <= cc.BanDeB / 2 && Math.Abs(h) + 1.2 * cc.DuongKinh <= cc.BanDeH / 2, c.Ma);
                    Assert.True(Math.Abs(h) - cc.DuongKinh > c.TietDien.H / 2 || Math.Abs(h) + cc.DuongKinh < c.TietDien.H / 2 - c.TietDien.Tf, c.Ma);
                }
                // Sườn đế tựa vào cánh cột, chốt nằm trong bản đế, bu lông không chạm đáy móng
                foreach (var s in cc.SuonNgang) Assert.True(Math.Abs(s) + cc.SuonDay / 2 <= c.TietDien.B / 2, c.Ma);
                Assert.True(cc.ChotRong <= cc.BanDeB);
                Assert.True(cc.ChieuDaiNeo <= kc.ZMatMong - kc.ZDayMong);
            }
        }

        [Fact]
        public void ThuyetMinh_CoMucChanCot()
        {
            var tm = Chay("mau1_thep_1nhip_24x72").ThuyetMinh;
            Assert.Contains(tm.Khoi, k => (k.Chu ?? "").ToUpperInvariant().Contains("CHÂN CỘT THÉP"));
        }

        [Fact]
        public void BanVe_KhungHeGiangMatCat_CoBuLongNeo()
        {
            var m = MoHinh("mau1_thep_1nhip_24x72");
            var c = ChuanBanVe.MacDinh();
            var kc = new XepHoSo(m, c, null, null, "24/12/2026", ketCau: true).Tao();
            foreach (var ten in new[] { "SƠ ĐỒ KHUNG NGANG", "HỆ GIẰNG CỘT", "MẶT BẰNG ĐỊNH VỊ CỘT", "TRIỂN KHAI KHUNG" })
            {
                var to = kc.To.First(t => t.Ten.Contains(ten));
                Assert.Contains(to.KhungNhin.SelectMany(k => k.Nguon.ThucThe), t => t.Lop == "KC-BANMA");
                Assert.Contains(to.KhungNhin.SelectMany(k => k.Nguon.ThucThe), t => t.Lop == "KC-BULONG");
            }
            // Mặt cắt kiến trúc: móc bu lông nằm sâu đúng chiều dài chôn dưới mặt cổ móng
            var kt = new XepHoSo(m, c, null, null, "24/12/2026", ketCau: false).Tao();
            var cc = m.KetCau.Cot.First(x => x.Cot.Loai == LoaiCot.Bien).ChanCot!;
            double day = m.KetCau.ZMatMong - cc.ChieuDaiNeo;
            foreach (var to in kt.To.Where(t => t.Ten.StartsWith("MẶT CẮT")))
                Assert.Contains(to.KhungNhin.SelectMany(k => k.Nguon.ThucThe).OfType<DaTuyen>(), d => d.Lop == "KT-KETCAU" && d.Dinh.Any(p => Math.Abs(p.Y - (day - cc.DuongKinh / 2)) < 1));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void HinhChanCot_DuBuLongTheoHuongNhin(bool theoB)
        {
            var cc = new ChanCotKc { BanDeX = 400, BanDeY = 800, BanDeDay = 30, SoBuLong = 6, DuongKinh = 30, ChieuDaiNeo = 900, CoSuonDe = true, SoSuonBung = 2,
                BuLong = new() { (-150, 300), (0, 300), (150, 300), (-150, -300), (0, -300), (150, -300) } };
            var td = new TietDienKc { H = 450, B = 250, Tw = 8, Tf = 12 };
            var net = HinhChanCot.Ve(cc, td, theoB, true);
            Assert.Equal(theoB ? 3 : 2, net.Count(n => n.Phan == HinhChanCot.Phan.BuLong && !n.Kin));
            Assert.Equal(-900, net.SelectMany(n => n.Diem).Min(p => p.V));
            // Nhìn theo b: 2 sườn giữa các bu lông; nhìn theo h: 2 sườn ngoài cánh + 2 sườn bụng
            Assert.Equal(theoB ? 2 : 4, net.Count(n => n.Phan == HinhChanCot.Phan.Suon));
        }
    }
}
