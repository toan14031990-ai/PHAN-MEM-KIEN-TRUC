using System.IO;
using System.Linq;
using CapPhep.Core.BaoCao;
using CapPhep.Core.DocTep;
using CapPhep.Core.QuyTac;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Danh mục hồ sơ từng bộ theo mẫu (STT – Tên – Phiên bản – Ghi chú), thông tin GCN đánh dấu đỏ.</summary>
    public class DanhMucHoSoTests
    {
        private static readonly string ThuMuc = Path.Combine(System.AppContext.BaseDirectory, "mau");

        [Fact]
        public void KcnCoKhi_CoBoBaoCao_GPXD_KhoiCong_ThongTinGcnDo()
        {
            var hs = BaoCaoVanBan.DocHoSo(Path.Combine(ThuMuc, "kcn_co_khi.json"));
            hs.MaSoDuAn = "1234567890"; hs.CoQuanCapGcn = "BAN QUẢN LÝ CÁC KHU CÔNG NGHIỆP MẪU"; hs.NgayCapGcn = "lần đầu ngày 23 tháng 4 năm 2025";
            var kq = new PhanLoaiDuAn().PhanLoai(hs);
            var ds = DanhMucHoSoChiTiet.Lap(kq);
            var ma = ds.Select(b => b.Ma).ToList();
            Assert.Contains(kq.ChiLapBaoCaoKTKT ? "KTKT" : "BCNCKT", ma.Select(m => m.Replace("_CQCM", "")));
            Assert.Equal(!kq.MienGiayPhepToanDuAn, ma.Contains("GPXD"));
            Assert.Contains("KHOICONG", ma);
            var phapLy = ds[0].Muc.First(m => m.Ten.Contains("Giấy chứng nhận đăng ký đầu tư"));
            Assert.Contains("«1234567890»", phapLy.Ten);
            Assert.Contains("«BAN QUẢN LÝ CÁC KHU CÔNG NGHIỆP MẪU»", phapLy.Ten);
            Assert.Contains("«lần đầu ngày 23 tháng 4 năm 2025»", phapLy.Ten);
            Assert.Contains("«" + hs.NhaDauTu + "»", phapLy.Ten);
            Assert.All(ds, b => Assert.Equal(Enumerable.Range(1, b.Muc.Count), b.Muc.Select(m => m.Stt)));
        }

        [Fact]
        public void MienPhep_KhoiCong_KemHoSoGpxd_KhongGomDon()
        {
            var kq = new PhanLoaiDuAn().PhanLoai(BaoCaoVanBan.DocHoSo(Path.Combine(ThuMuc, "cai_tao_ben_trong.json")));
            Assert.True(kq.MienGiayPhepToanDuAn);
            var ds = DanhMucHoSoChiTiet.Lap(kq);
            Assert.DoesNotContain(ds, b => b.Ma == "GPXD");
            var kc = ds.Single(b => b.Ma == "KHOICONG");
            Assert.DoesNotContain(kc.Muc, m => m.Ten.StartsWith("Đơn đề nghị cấp giấy phép"));
            Assert.DoesNotContain(kc.Muc, m => m.Ten.StartsWith("Giấy phép xây dựng đã được cấp"));
            Assert.Contains(kc.Muc, m => m.Ten.StartsWith("Bản vẽ thiết kế"));
            Assert.Contains(kc.Muc, m => m.GhiChu.Contains("Đ43 k3"));
        }

        [Fact]
        public void DocGcn_NgayCap()
        {
            const string t = "Mã số dự án: 1234567890\nChứng nhận lần đầu: Ngày 23 tháng 4 năm 2025\nChứng nhận thay đổi lần thứ hai: ngày 10 tháng 6 năm 2026\nNhà đầu tư: CÔNG TY TNHH MẪU B\n";
            var hs = DocGiayChungNhan.Doc(t).HoSo;
            Assert.Equal("lần đầu ngày 23 tháng 4 năm 2025; thay đổi lần thứ hai ngày 10 tháng 6 năm 2026", hs.NgayCapGcn);
        }
    }
}
