using System.IO;
using System.Linq;
using CapPhep.Core.DocTep;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using Xunit;

namespace CapPhep.Tests
{
    public class DocGcnTests
    {
        private static string Mau(string ten) => File.ReadAllText(Path.Combine(System.AppContext.BaseDirectory, "MauGcn", ten));

        [Fact]
        public void DocGcn_KhuCongNghiep()
        {
            var r = DocGiayChungNhan.Doc(Mau("gcn_kcn_co_khi.txt"));
            var hs = r.HoSo;
            Assert.Equal("1234567890", hs.MaSoDuAn);
            Assert.Contains("MẪU A", hs.NhaDauTu);
            Assert.Contains("NHÀ MÁY", hs.TenDuAn);
            Assert.Equal(KhuVuc.KhuCongNghiep, hs.KhuVuc);
            Assert.Equal(12204, hs.DienTichDat);
            Assert.Equal(90e9, hs.TongVonDauTu);
            Assert.Equal(new[] { "2599", "3311" }, hs.MucTieu.Select(m => m.MaVSIC).ToArray());
            Assert.False(hs.ThueNhaXuongCoSan);
            Assert.EndsWith("bàn thao tác.", hs.MucTieu[0].NoiDung);
            Assert.StartsWith("Sửa chữa", hs.MucTieu[1].NoiDung);
        }

        /// <summary>Chữ OCR mất dấu (bộ OCR Windows không có tiếng Việt) vẫn phải tự điền được các ô.</summary>
        [Fact]
        public void DocGcn_ChuMatDau_VanDocDuoc()
        {
            var r = DocGiayChungNhan.Doc(Mau("gcn_kcn_khong_dau.txt"));
            var hs = r.HoSo;
            Assert.Equal("1234567890", hs.MaSoDuAn);
            Assert.Equal("CONG TY TNHH MAU A", hs.NhaDauTu);
            Assert.StartsWith("NHA MAY", hs.TenDuAn);
            Assert.Equal(KhuVuc.KhuCongNghiep, hs.KhuVuc);
            Assert.Equal(12204, hs.DienTichDat);
            Assert.Equal(90e9, hs.TongVonDauTu);
            Assert.Equal(new[] { "2599", "3311" }, hs.MucTieu.Select(m => m.MaVSIC).ToArray());
            Assert.True(r.DaDoc.Count >= 8);
        }

        [Fact]
        public void BoDau_GiuDoDai()
        {
            const string s = "Nhà đầu tư: CÔNG TY Đức";
            Assert.Equal(s.Length, DocGiayChungNhan.BoDau(s).Length);
            Assert.Equal("nha dau tu: cong ty duc", DocGiayChungNhan.BoDau(s));
        }

        [Fact]
        public void DocGcn_CumCongNghiep_ThueXuong()
        {
            var hs = DocGiayChungNhan.Doc(Mau("gcn_ccn_thue_xuong.txt")).HoSo;
            Assert.Equal("9876543210", hs.MaSoDuAn);
            Assert.Equal(KhuVuc.CumCongNghiep, hs.KhuVuc);
            Assert.True(hs.ThueNhaXuongCoSan);
            Assert.Equal(119.25e9, hs.TongVonDauTu);
            Assert.Contains("2599", hs.MucTieu.Select(m => m.MaVSIC));
        }

        [Fact]
        public void DocGcn_RoiPhanLoai_ChayDuoc()
        {
            var hs = DocGiayChungNhan.Doc(Mau("gcn_kcn_co_khi.txt")).HoSo;
            var kq = new PhanLoaiDuAn().PhanLoai(hs);
            Assert.Equal("C", kq.NhomDuAn);
            Assert.False(kq.ChiLapBaoCaoKTKT);
            Assert.StartsWith("II.", kq.MaPhuLucIIIDuAn);
        }

        [Theory]
        [InlineData("90.000.000.000", 90e9)]
        [InlineData("12.204", 12204)]
        [InlineData("10.336,4", 10336.4)]
        [InlineData("1,5", 1.5)]
        public void DocSo_KieuViet(string s, double mong)
        {
            Assert.Equal(mong, DocGiayChungNhan.DocSo(s), 3);
        }
    }
}
