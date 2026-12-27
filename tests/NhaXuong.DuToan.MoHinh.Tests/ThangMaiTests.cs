using System;
using System.IO;
using System.Linq;
using NhaXuong.DuToan.MoHinh.LapDuToan;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.DuToan.MoHinh.Xuat;
using Xunit;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    /// <summary>Thang thép lên mái đưa từ lớp vẽ vào dự toán và tiến độ (mô tả như CauTaoThangMai ở lớp vẽ).</summary>
    public class ThangMaiTests
    {
        private static readonly (string MoTa, string DonVi, string DienGiai, double GiaTri)[] Dong =
        {
            ("Gia công, lắp dựng thang thép lên mái, kể cả lồng bảo vệ", "tấn", "Thang", 0.4), ("Sơn sắt thép thang lên mái bằng sơn tổng hợp, 1 nước chống gỉ 2 nước phủ", "m2", "Thang", 15),
            ("Lắp dựng lam nhôm hộp đứng 50x100 mặt tiền", "m", "L", 100),
        };

        [Fact]
        public void Du_toan_xep_vao_phu_kien_mai_va_ghi_can_chon_ma()
        {
            var goc = Path.Combine(Path.GetTempPath(), "tm_" + Guid.NewGuid().ToString("N"), "x.xlsx"); var tc = new TuyChonXuatDuToan(); tc.MatTien.AddRange(Dong);
            var kq = XuatDuToanMoHinh.Xuat(DuToanKienTrucTests.Dung("mau4_thep_3tang_70x180"), goc, tc); Directory.Delete(Path.GetDirectoryName(goc)!, true);
            var ds = kq.DuToan.Dong.Where(d => d.KhoiLuong.MoTa.Contains("lên mái")).ToList();
            Assert.Equal(new[] { "TT.THANG.MAI", "AK.83411" }, ds.Select(d => d.Ma!.MaHieu));
            Assert.All(ds, d => { Assert.Equal(HangMucKt.Mai, d.KhoiLuong.HangMuc); Assert.NotEmpty(d.HaoPhi); Assert.Empty(d.ThieuGia); });
            Assert.Equal(TrangThaiDong.CanChonTamDung, ds[0].TrangThai);
            Assert.Equal(HangMucKt.MatTien, Assert.Single(kq.DuToan.Dong, d => d.KhoiLuong.MoTa.Contains("lam nhôm hộp")).KhoiLuong.HangMuc);
        }

        [Fact]
        public void Tien_do_tinh_cong_thang_vao_viec_lop_mai()
        {
            var m = DuToanKienTrucTests.Dung("mau4_thep_3tang_70x180"); var tc = new TuyChonXuatTienDo(); tc.MatTien.AddRange(Dong.Take(2));
            var truoc = XuatTienDo.Lap(m).CongViec.Single(v => v.Ma == "MAI"); var sau = XuatTienDo.Lap(m, tc).CongViec.Single(v => v.Ma == "MAI");
            Assert.True(sau.Cong > truoc.Cong + 0.4 * 28 - 0.01); Assert.Equal(truoc.KhoiLuong, sau.KhoiLuong);
        }
    }
}
