using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Nhà mẫu 3 tầng khung thép và khung BTCT: bước khung 9 m, thiết kế xong không còn cấu kiện nào không đạt.</summary>
    public class NhaMauNhieuTangTests
    {
        private static CongTrinh Mau(string ma) => DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim(ma)!.ThongSo).CongTrinh;

        [Theory]
        [InlineData("T3T-60x90")]
        [InlineData("T3T-30x54")]
        public void Xa_go_nhip_9m_giam_khoang_cach_cho_den_khi_dat(string ma)
        {
            var ct = Mau(ma);
            KetQuaCauKienPhu XaGo(bool tuChon, out LapTaiTrong l)
            {
                var m = DungMoHinh.Dung(ct).MoHinh!;
                l = new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong());
                return new ThietKePhu(CauHinhThietKeThep.MacDinh()).ThietKe(ct, m, l.Lap(), l, tuChon).XaGo!;
            }
            var chon = XaGo(true, out _);
            Assert.True(chon.Dat); Assert.InRange(chon.HeSoMax, 0.5, 0.95); Assert.InRange(chon.KhoangCach!.Value, 800, 1100);
            // Ghi vào hồ sơ rồi dựng lại: hàng xà gồ thật sự dày lên và kiểm tra lại vẫn đạt.
            new KetQuaPhu { XaGo = chon }.GhiVaoMoHinh(ct);
            Assert.Equal(chon.KhoangCach.Value, DungMoHinh.Dung(ct).MoHinh!.KetCau.KhoangCachXaGoMai, 3);
            Assert.True(XaGo(false, out _).Dat);
        }

        [Fact]
        public void Xa_go_nhip_6m_giu_khoang_cach_theo_ton()
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, Buoc = 6000 }).CongTrinh;
            var m = DungMoHinh.Dung(ct).MoHinh!; var l = new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), new KhaiBaoTaiTrong());
            var xg = new ThietKePhu(CauHinhThietKeThep.MacDinh()).ThietKe(ct, m, l.Lap(), l, true).XaGo!;
            Assert.True(xg.Dat); Assert.Null(xg.KhoangCach);
        }

        [Fact]
        public void Nha_btct_3_tang_thiet_ke_du_dam_san_va_moi_cau_kien_dat()
        {
            var ct = Mau("B3T-60x90"); var tk = new ThietKeBtct(ct); var kq = tk.Chay();
            foreach (var c in kq.CauKien) foreach (var k in c.KiemTra) Assert.True(k.Dat, $"{c.Ten} – {k.Ten}: {k.BieuThuc}");
            foreach (var nhom in new[] { "DamChinhSan", "DamPhuSan" })
            {
                var t = kq.CotThep[KetQuaThietKeBtct.KhoaNhom(nhom)];
                Assert.True(t.SoThanhTren >= 2 && t.SoThanhDuoi >= 2); Assert.True(t.BuocDaiGiua >= t.BuocDai && t.BuocDaiGiua <= 300);
            }
            // Dựng lại từ hồ sơ đã thiết kế: dầm sàn từng tầng, thép sàn, móng đơn không còn cọc của phương án sơ bộ.
            ct = JsonTuyChon.Doc<CongTrinh>(XuatThietKeBtct.CapNhatJson(JsonTuyChon.Ghi(ct), kq, ct.KetCau, tk.KhaiBaoMong()))!;
            var kc = DungMoHinh.Dung(ct).MoHinh!.KetCau;
            Assert.True(kc.ThepSanXuong.DaTinh);
            for (int tang = 2; tang <= 3; tang++)
                foreach (var ten in new[] { "dầm chính", "dầm phụ" })
                    Assert.Contains(kc.ThongKeCotThep, t => t.CauKien.StartsWith($"Dầm sàn tầng {tang} – {ten}"));
            Assert.All(kc.LoaiMong, t => { Assert.Equal(LoaiMongDinhVi.Don, t.Loai); Assert.StartsWith("M", t.Ma); Assert.Empty(t.Coc); });
            Assert.Equal(kc.LoaiMong.Count, kc.LoaiMong.Select(t => t.Ma).Distinct().Count());
            Assert.Equal(kc.Mong.Count, kc.LoaiMong.Sum(t => t.SoLuong));
            Assert.All(kc.NocGio, n => Assert.True(n.BuLongXuyenDam));
        }
    }
}
