using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.Tests
{
    public sealed class CapNhatGiaTests : IDisposable
    {
        private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "cap_nhat_test_" + Guid.NewGuid().ToString("N"));
        private readonly Dictionary<string, (string Kieu, byte[] DuLieu)> _web = new Dictionary<string, (string, byte[])>();
        public int SoLanTai;

        public void Dispose() { if (Directory.Exists(_thuMuc)) Directory.Delete(_thuMuc, true); }

        private void Trang(string url, string html) => _web[url] = ("text/html", Encoding.UTF8.GetBytes(html));
        private void Tep(string url, string mau) => _web[url] = ("application/octet-stream", File.ReadAllBytes(NhanDienTests.Mau(mau)));

        private Task<(string, byte[])> Tai(Uri u)
        {
            SoLanTai++;
            return _web.TryGetValue(u.AbsoluteUri, out var x) ? Task.FromResult(x) : throw new System.Net.Http.HttpRequestException("404 " + u);
        }

        private static readonly NguonTinh Nguon = new NguonTinh
        {
            TrangBatDau = { "https://sxd.vidu.vn/" },
            TuKhoa = { "cong bo gia", "gia vat lieu" },
            TuLoaiTru = { "chi so gia" },
            DoSau = 2,
        };

        private void DungSite()
        {
            Trang("https://sxd.vidu.vn/", "<html><a href='/gioi-thieu'>Giới thiệu</a> <a href=\"/cong-bo-gia\">Công bố giá</a> <a href='https://facebook.com/x'>FB</a></html>");
            Trang("https://sxd.vidu.vn/cong-bo-gia",
                "<ul><li><a href='/tin/123'>Công bố giá vật liệu xây dựng tháng 10 năm 2026</a></li>" +
                "<li><a href='/tin/122'>Công bố giá vật liệu xây dựng tháng 9 năm 2026</a></li>" +
                "<li><a href='/tin/121'>Công bố chỉ số giá xây dựng tháng 10/2026</a></li></ul>");
            Trang("https://sxd.vidu.vn/tin/123", "<p>Tải về: <a href='/documents/21455/999/Phu+luc+gia.xlsx/abc'>Phụ lục</a></p>");
            Trang("https://sxd.vidu.vn/tin/122", "<p><a href='/files/cbg-t9.xls'>Tệp đính kèm</a></p>");
            Trang("https://sxd.vidu.vn/tin/121", "<p><a href='/files/chi-so.xlsx'>Chỉ số</a></p>");
            Tep("https://sxd.vidu.vn/documents/21455/999/Phu+luc+gia.xlsx/abc", "cbg_gia_lap_kieu_a.xlsx");
            Tep("https://sxd.vidu.vn/files/cbg-t9.xls", "cbg_gia_lap_kieu_a.xls");
        }

        private CapNhatGia Tao() => new CapNhatGia(new KhoGia(_thuMuc), DanhMucVatTu.MacDinh(), Tai);

        [Fact]
        public async Task Tim_TheoTuKhoa_BoLoaiTru_DocKyTuNguCanh()
        {
            DungSite();
            var nk = new List<string>();
            var uv = await Tao().TimAsync(Nguon, nk);
            Assert.Equal(2, uv.Count);
            Assert.Equal("2026-10", uv[0].Ky);
            Assert.Equal("2026-09", uv[1].Ky);
            Assert.DoesNotContain(uv, v => v.Url.Contains("chi-so"));
            Assert.DoesNotContain(nk, x => x.Contains("facebook"));
        }

        [Fact]
        public async Task LanDau_ChiNhapKyMoiNhat_LanSau_KhongCoKyMoi()
        {
            DungSite();
            var kq = await Tao().CapNhatAsync("Bắc Ninh", Nguon);
            var k = Assert.Single(kq.KyMoi);
            Assert.Equal("2026-10", k.Ky);
            Assert.Equal(75, k.Dong.Count);
            Assert.False(kq.CoLoi);
            Assert.True(File.Exists(new KhoGia(_thuMuc).DuongDanKy("Bắc Ninh", "2026-10", ".csv")));

            var lan2 = await Tao().CapNhatAsync("Bắc Ninh", Nguon);
            Assert.Empty(lan2.KyMoi);
            Assert.Contains(lan2.NhatKy, x => x.Contains("Không có kỳ mới"));
        }

        [Fact]
        public async Task KyMoiXuatHien_NhapThem_GiuLichSu()
        {
            DungSite();
            await Tao().CapNhatAsync("Bắc Ninh", Nguon);
            Trang("https://sxd.vidu.vn/cong-bo-gia",
                "<a href='/tin/124'>Công bố giá vật liệu xây dựng tháng 11 năm 2026</a><a href='/tin/123'>Công bố giá vật liệu xây dựng tháng 10 năm 2026</a>");
            Trang("https://sxd.vidu.vn/tin/124", "<a href='/files/dongia-t11.csv'>Bảng giá</a>");
            Tep("https://sxd.vidu.vn/files/dongia-t11.csv", "dongia_kieu_phan_mem_cu.csv");
            var kq = await Tao().CapNhatAsync("Bắc Ninh", Nguon);
            Assert.Equal("2026-11", Assert.Single(kq.KyMoi).Ky);       // tệp không ghi kỳ → dùng kỳ của liên kết
            Assert.Equal(new[] { "2026-10", "2026-11" }, new KhoGia(_thuMuc).DocTatCa().Select(x => x.Ky).OrderBy(x => x).ToArray());
        }

        [Fact]
        public async Task UrlTrucTiep()
        {
            DungSite();
            var kq = await Tao().CapNhatAsync("Bắc Ninh", null, "https://sxd.vidu.vn/files/cbg-t9.xls");
            Assert.Equal("2026-10", Assert.Single(kq.KyMoi).Ky);      // kỳ ghi trong tệp được ưu tiên hơn tên liên kết
        }

        [Fact]
        public async Task KhongTimThay_BaoLoi()
        {
            Trang("https://sxd.vidu.vn/", "<html>trống</html>");
            var kq = await Tao().CapNhatAsync("Bắc Ninh", Nguon);
            Assert.True(kq.CoLoi);
            Assert.Contains(kq.NhatKy, x => x.Contains("trangBatDau"));
        }

        [Theory]
        [InlineData("Công bố giá VLXD tháng 10 năm 2026", "2026-10")]
        [InlineData("CBG VLXD quý II-2024.pdf", "2024-Q2")]
        [InlineData("Cong bo gia VLXD Bac Giang 10_2020.pdf", "2020-10")]
        [InlineData("T1 Công bố giá Vật liệu tháng 01.2026.signed.pdf", "2026-01")]
        [InlineData("120231010145317.pdf", null)]
        public void DocKy(string s, string? ky) => Assert.Equal(ky, CapNhatGia.DocKy(s));

        [Fact]
        public void DoanDuoi()
        {
            Assert.Equal(".pdf", CapNhatGia.DoanDuoi("https://x/abc", Encoding.ASCII.GetBytes("%PDF-1.7")));
            Assert.Equal(".xlsx", CapNhatGia.DoanDuoi("https://x/abc", new byte[] { (byte)'P', (byte)'K', 3, 4 }));
            Assert.Equal(".xls", CapNhatGia.DoanDuoi("https://x/abc", new byte[] { 0xD0, 0xCF, 0x11, 0xE0 }));
            Assert.Null(CapNhatGia.DoanDuoi("https://x/abc", Encoding.ASCII.GetBytes("<html>")));
        }

        [Fact]
        public void CauHinhMacDinh_CoBacNinh()
        {
            var n = CauHinhNguon.MacDinh().TheoTinh("bac ninh");
            Assert.NotNull(n);
            Assert.NotEmpty(n!.TrangBatDau);
        }
    }
}
