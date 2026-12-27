using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.VideoThiCong;

namespace NhaXuong.Tests
{
    public class VideoThiCongTests
    {
        private static readonly byte[] CanhThu = Encoding.UTF8.GetBytes("{\"ten\":\"thử\"}");
        private static string TepTam() => Path.Combine(Path.GetTempPath(), "nx_video_" + Guid.NewGuid().ToString("N"), "nhà xưởng.mp4");

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json", false, 0)]
        [InlineData("mau3_btct_18x54_van_phong.json", true, 0)]
        [InlineData("mau4_thep_3tang_70x180.json", false, 2)]
        public void Canh_co_du_mo_hinh_va_tien_do(string tep, bool btct, int soSan)
        {
            var m = DungMoHinh.Dung(DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!).MoHinh!;
            var td = XuatTienDo.Lap(m, new TuyChonXuatTienDo { KhoiCong = new DateTime(2027, 3, 1) });
            var g = JsonDocument.Parse(GhiCanh.Ghi(m, ChuanBanVe.MacDinh(), td, new TuyChonVideo { ThoiLuong = 30, CoChu = false })).RootElement;
            Assert.Equal(btct, g.GetProperty("btct").GetBoolean());
            Assert.Equal(soSan, g.GetProperty("san").GetArrayLength());
            Assert.Equal(30, g.GetProperty("giay").GetInt32());
            Assert.False(g.GetProperty("coChu").GetBoolean());
            Assert.NotEmpty(g.GetProperty("khuon").EnumerateArray());
            var tienDo = g.GetProperty("tienDo");
            Assert.Equal("2027-03-01", tienDo.GetProperty("khoiCong").GetString());
            Assert.True(g.GetProperty("coMua").GetBoolean());
            Assert.True(g.GetProperty("lanCan").GetBoolean());
            int tong = tienDo.GetProperty("tongNgay").GetInt32();
            var viec = tienDo.GetProperty("viec").EnumerateArray().ToList();
            Assert.Contains(viec, v => v.GetProperty("ma").GetString() == "DAO");
            Assert.Contains(viec, v => v.GetProperty("ma").GetString() == "MAI");
            Assert.All(viec, v => Assert.InRange(v.GetProperty("b").GetInt32(), v.GetProperty("a").GetInt32(), tong));
        }

        [Fact]
        public async Task Dua_trang_quay_va_nhan_video()
        {
            var tep = TepTam();
            using var may = new MayChuVideo(CanhThu, tep);
            using var web = new HttpClient { BaseAddress = new Uri(may.DiaChi) };
            Assert.Contains("video.js", await web.GetStringAsync(""));
            Assert.True((await web.GetByteArrayAsync("video.js")).Length > 100_000);
            Assert.Equal(CanhThu, await web.GetByteArrayAsync("canh.json"));
            Assert.Equal("image/jpeg", (await web.GetAsync("van/co.jpg")).Content.Headers.ContentType!.MediaType);
            Assert.Equal("model/gltf-binary", (await web.GetAsync("mau/xe_sedan_trang.glb")).Content.Headers.ContentType!.MediaType);
            Assert.Equal(HttpStatusCode.NotFound, (await web.GetAsync("mau/khong_co.glb")).StatusCode);

            Assert.Equal(HttpStatusCode.NotFound, (await web.GetAsync("nhac")).StatusCode);

            int p = -1;
            may.TienDo += x => p = x;
            await web.PostAsync("tien-do?42", new StringContent(""));
            Assert.Equal(42, p);

            var phim = new byte[300_000];
            new Random(1).NextBytes(phim);
            var tra = await web.PostAsync("video", new ByteArrayContent(phim));
            Assert.Equal(tep, await tra.Content.ReadAsStringAsync());
            Assert.Equal(tep, await may.ChoAsync());
            Assert.Equal(phim, File.ReadAllBytes(tep));
            Assert.Single(Directory.GetFiles(Path.GetDirectoryName(tep)!));
            Directory.Delete(Path.GetDirectoryName(tep)!, true);
        }

        [Fact]
        public async Task Dua_dung_tep_nhac_da_chon()
        {
            var nhac = TepTam();
            Directory.CreateDirectory(Path.GetDirectoryName(nhac)!);
            File.WriteAllBytes(nhac, new byte[] { 1, 2, 3 });
            using var may = new MayChuVideo(CanhThu, TepTam(), nhac);
            using var web = new HttpClient { BaseAddress = new Uri(may.DiaChi) };
            Assert.Equal(new byte[] { 1, 2, 3 }, await web.GetByteArrayAsync("nhac"));
            Directory.Delete(Path.GetDirectoryName(nhac)!, true);
            Assert.Equal(HttpStatusCode.NotFound, (await web.GetAsync("nhac")).StatusCode);
        }

        [Fact]
        public async Task Trang_khac_khong_doc_duoc_mo_hinh()
        {
            using var may = new MayChuVideo(CanhThu, TepTam());
            var u = new Uri(may.DiaChi);
            using var web = new HttpClient();
            Assert.Equal(HttpStatusCode.NotFound, (await web.GetAsync($"http://{u.Authority}/canh.json")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await web.GetAsync($"http://{u.Authority}/{new string('0', 32)}/canh.json")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await web.GetAsync(may.DiaChi + "khong-co.txt")).StatusCode);
            var gia = new HttpRequestMessage(HttpMethod.Get, may.DiaChi + "canh.json");
            gia.Headers.Host = "trang.khac:" + u.Port;
            Assert.Equal(HttpStatusCode.NotFound, (await web.SendAsync(gia)).StatusCode);
        }

        /// <summary>Có chương trình gửi Host ở dòng cuối phần đầu.</summary>
        [Fact]
        public async Task Nhan_yeu_cau_co_Host_o_dong_cuoi()
        {
            using var may = new MayChuVideo(CanhThu, TepTam());
            var u = new Uri(may.DiaChi);
            using var k = new TcpClient();
            await k.ConnectAsync(IPAddress.Loopback, u.Port);
            var s = k.GetStream();
            await s.WriteAsync(Encoding.ASCII.GetBytes($"GET {u.AbsolutePath}canh.json HTTP/1.1\r\nHost: {u.Authority}\r\n\r\n"));
            Assert.StartsWith("HTTP/1.1 200", await new StreamReader(s).ReadToEndAsync());
        }

        [Fact]
        public async Task Trang_bao_loi_thi_viec_cho_dung_voi_loi_do()
        {
            using var may = new MayChuVideo(CanhThu, TepTam());
            using var web = new HttpClient { BaseAddress = new Uri(may.DiaChi) };
            await web.PostAsync("loi", new StringContent("Máy này không có bộ mã hoá video"));
            var e = await Assert.ThrowsAsync<InvalidOperationException>(() => may.ChoAsync());
            Assert.Equal("Máy này không có bộ mã hoá video", e.Message);
        }

        [Fact]
        public async Task Chua_ghi_duoc_tep_thi_cho_luu_lai()
        {
            var tep = TepTam();
            Directory.CreateDirectory(tep); // chỗ lưu đang bị chiếm
            using var may = new MayChuVideo(CanhThu, tep);
            using var web = new HttpClient { BaseAddress = new Uri(may.DiaChi) };
            Assert.Equal(HttpStatusCode.InternalServerError, (await web.PostAsync("video", new ByteArrayContent(new byte[10]))).StatusCode);
            Directory.Delete(tep);
            Assert.Equal(HttpStatusCode.OK, (await web.PostAsync("video", new ByteArrayContent(new byte[10]))).StatusCode);
            Assert.Equal(10, new FileInfo(await may.ChoAsync()).Length);
            Directory.Delete(Path.GetDirectoryName(tep)!, true);
        }

        [Fact]
        public async Task Dong_may_chu_thi_thoi_cho()
        {
            var may = new MayChuVideo(CanhThu, TepTam());
            var cho = may.ChoAsync();
            may.Dispose();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cho);
        }
    }
}
