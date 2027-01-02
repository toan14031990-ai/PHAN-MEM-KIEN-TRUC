using System;
using System.IO;
using System.Linq;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.DuToan.MoHinh.Xuat;
using Xunit;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    /// <summary>Hạng mục sân đường, hàng rào, cây xanh đưa từ lớp vẽ vào dự toán và tiến độ.</summary>
    public class SanDuongTests
    {
        private static readonly (string MoTa, string DonVi, string DienGiai, double GiaTri)[] Dong =
        {
            ("Làm móng đường cấp phối đá dăm lớp dưới, lu lèn chặt, dày 25 cm", "m3", "S", 500), ("Tưới nhựa thấm bám trên móng cấp phối đá dăm", "m2", "S", 2000),
            ("Rải thảm mặt đường bê tông nhựa chặt C19 dày 7 cm", "m2", "S", 2000), ("Tưới nhựa dính bám giữa hai lớp bê tông nhựa", "m2", "S", 2000),
            ("Rải thảm mặt đường bê tông nhựa chặt C12,5 dày 5 cm", "m2", "S", 2000), ("Cung cấp, lắp đặt bó vỉa bê tông đúc sẵn 150x250, kể cả lót móng", "m", "L", 600),
            ("Cổng xếp tự động rộng 12 m, kể cả đầu máy, ray", "bộ", "Cổng chính", 1),
        };

        [Fact]
        public void Du_toan_gan_dung_ma_phan_ha_tang_bao_gia_con_thieu()
        {
            var goc = Path.Combine(Path.GetTempPath(), "sd_" + Guid.NewGuid().ToString("N"), "x.xlsx"); var tc = new TuyChonXuatDuToan(); tc.SanDuong.AddRange(Dong);
            var kq = XuatDuToanMoHinh.Xuat(DuToanKienTrucTests.Dung("mau4_thep_3tang_70x180"), goc, tc); Directory.Delete(Path.GetDirectoryName(goc)!, true);
            var ds = kq.DuToan.Dong.Where(d => d.KhoiLuong.HangMuc == HangMucKt.SanDuong).ToList();
            Assert.Equal(Dong.Length, ds.Count); Assert.All(ds, d => Assert.Equal(PhanDuToan.HaTang, d.KhoiLuong.Phan)); Assert.All(ds, d => Assert.NotEmpty(d.HaoPhi));
            string[] ma = { "TT.SD.CPDD", "TT.SD.TUOINHUA.TB", "TT.SD.BTN.C19", "TT.SD.TUOINHUA.DB", "TT.SD.BTN.C12", "TT.SD.BOVIA", "TT.SD.CONGXEP" };
            Assert.Equal(ma, ds.Select(d => d.Ma!.MaHieu));
            // Cổng, nhà bảo vệ, cây là hàng trọn gói phải có báo giá: để trống giá, không tự đặt số.
            Assert.Equal(new[] { "CONG.XEP" }, ds.SelectMany(d => d.ThieuGia));
        }

        [Fact]
        public void Tien_do_dung_khoi_luong_that_thay_so_uoc_theo_dien_tich_nen()
        {
            var m = DuToanKienTrucTests.Dung("mau4_thep_3tang_70x180"); var uoc = XuatTienDo.Lap(m).CongViec.Single(v => v.Ma == "NGOAI");
            var tc = new TuyChonXuatTienDo(); tc.SanDuong.AddRange(Dong); var kq = XuatTienDo.Lap(m, tc); var that = kq.CongViec.Single(v => v.Ma == "NGOAI");
            Assert.NotEqual(uoc.Cong, that.Cong); Assert.Equal(2000, that.KhoiLuong); Assert.Equal("m2", that.DonVi);
            Assert.Contains(kq.CongViec.Single(v => v.Ma == "BANGIAO").Ch.Truoc, t => t.Ma == "NGOAI");
        }
    }
}
