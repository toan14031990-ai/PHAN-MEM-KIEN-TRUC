using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NhaXuong.UngDung.TaiKhoan;
using Xunit;

namespace NhaXuong.Tests;

/// <summary>Đăng nhập tài khoản: chạy với máy chủ giả trên máy, trả lời cùng dạng với may_chu/worker.js của ANDROMEDA.</summary>
public sealed class TaiKhoanTests : IDisposable
{
    private static readonly string Phien = new('a', 64);
    private readonly string _tep = Path.Combine(Path.GetTempPath(), "nx_tk_" + Guid.NewGuid().ToString("N"), "tai_khoan.dat");
    private readonly HttpListener _may = new();
    private readonly string _diaChi;
    private DateTimeOffset _gio = new(2026, 12, 23, 8, 0, 0, TimeSpan.Zero);
    private (int Ma, string NoiDung) _traLoi;
    private int _soLanHoi;
    private string? _maUngDung, _phienNhan;

    public TaiKhoanTests()
    {
        var t = new TcpListener(IPAddress.Loopback, 0); t.Start();
        _diaChi = $"http://127.0.0.1:{((IPEndPoint)t.LocalEndpoint).Port}"; t.Stop();
        _may.Prefixes.Add(_diaChi + "/"); _may.Start();
        _ = Task.Run(async () =>
        {
            while (_may.IsListening)
            {
                HttpListenerContext c;
                try { c = await _may.GetContextAsync(); } catch { return; }
                _soLanHoi++; _maUngDung = c.Request.Headers["X-An-App"]; _phienNhan = c.Request.Headers["X-An-Session"];
                c.Response.StatusCode = _traLoi.Ma;
                await c.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(_traLoi.NoiDung));
                c.Response.Close();
            }
        });
        _traLoi = ConHan();
    }

    public void Dispose()
    {
        _may.Close();
        if (Directory.Exists(Path.GetDirectoryName(_tep)!)) Directory.Delete(Path.GetDirectoryName(_tep)!, true);
    }

    private (int, string) NguoiDung(bool active, long expires, string days) => (200,
        $"{{\"user\":{{\"email\":\"thu@example.com\",\"name\":\"Thử\",\"picture\":\"\"}},\"license\":{{\"forever\":false,\"expires\":{expires},\"days_left\":{days},\"active\":{(active ? "true" : "false")},\"trial\":true}},\"contact\":\"anh Toản\"}}");
    private (int, string) ConHan(int ngay = 10) => NguoiDung(true, _gio.AddDays(ngay).ToUnixTimeMilliseconds(), ngay.ToString());

    private KhoPhien Kho() => new(_tep, b => b, b => b);
    private KiemSoatTaiKhoan Moi() => new(new MayChuTaiKhoan(_diaChi, "ma-thu"), Kho(), () => _gio);
    private void DaDangNhap() => Kho().Ghi(new PhienLuu { Phien = Phien });

    [Fact]
    public async Task Chua_dang_nhap_thi_khong_hoi_may_chu()
    {
        var k = await Moi().KiemTraAsync();
        Assert.Equal(TrangThaiTaiKhoan.ChuaDangNhap, k.TrangThai);
        Assert.Equal(0, _soLanHoi);
    }

    [Fact]
    public async Task Dang_nhap_qua_trinh_duyet_roi_nho_phien()
    {
        var ks = Moi();
        using var http = new HttpClient();
        var k = await ks.DangNhapAsync(url => _ = Task.Run(async () =>
        {
            var q = System.Web.HttpUtility.ParseQueryString(new Uri(url).Query);
            Assert.StartsWith(_diaChi + "/auth/start?", url);
            Assert.Matches("^[a-f0-9]{16,64}$", q["state"]);
            var ve = $"http://127.0.0.1:{q["port"]}/oauth/done?session=";
            using var trong = new TcpClient("127.0.0.1", int.Parse(q["port"]!)); // kết nối mở sẵn của trình duyệt, không gửi gì
            var sai = await http.GetAsync(ve + new string('b', 64) + "&state=0000000000000000");
            Assert.Equal(HttpStatusCode.BadRequest, sai.StatusCode);
            await http.GetAsync(ve + Phien + "&state=" + q["state"]);
        }), new CancellationTokenSource(10000).Token);
        Assert.True(k.DuocDung, k.ThongBao);
        Assert.Equal("thu@example.com", k.TaiKhoan!.Email);
        Assert.Equal(("ma-thu", Phien), (_maUngDung, _phienNhan));
        Assert.True(ks.VuaXacNhan);
        Assert.True((await Moi().KiemTraAsync()).DuocDung);
        _gio += TimeSpan.FromMinutes(61);
        Assert.False(ks.VuaXacNhan);
    }

    [Fact]
    public async Task Huy_dang_nhap_thi_dung_cho()
    {
        using var h = new CancellationTokenSource(100);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Moi().DangNhapAsync(_ => { }, h.Token));
    }

    [Fact]
    public async Task Bi_khoa_thi_chan_ke_ca_khi_rut_mang_sau_do()
    {
        DaDangNhap();
        Assert.True((await Moi().KiemTraAsync()).DuocDung);
        _traLoi = (403, "{\"error\":{\"code\":403,\"message\":\"Tài khoản này đã bị khóa.\"}}");
        Assert.Equal(TrangThaiTaiKhoan.BiKhoa, (await Moi().KiemTraAsync()).TrangThai);
        _may.Stop();
        Assert.Equal(TrangThaiTaiKhoan.KhongCoMang, (await Moi().KiemTraAsync()).TrangThai);
    }

    [Fact]
    public async Task Het_han_thi_chan_gia_han_thi_dung_lai_duoc()
    {
        DaDangNhap();
        _traLoi = NguoiDung(false, _gio.AddDays(-1).ToUnixTimeMilliseconds(), "0");
        var k = await Moi().KiemTraAsync();
        Assert.Equal(TrangThaiTaiKhoan.HetHan, k.TrangThai);
        Assert.Contains("anh Toản", k.ThongBao);
        _traLoi = NguoiDung(true, -1, "null");
        k = await Moi().KiemTraAsync();
        Assert.True(k.DuocDung);
        Assert.Null(k.TaiKhoan!.HetHan);
    }

    [Fact]
    public async Task Phien_het_hieu_luc_thi_phai_dang_nhap_lai()
    {
        DaDangNhap();
        _traLoi = (200, "{\"user\":null,\"login_required\":true}");
        Assert.Equal(TrangThaiTaiKhoan.ChuaDangNhap, (await Moi().KiemTraAsync()).TrangThai);
        Assert.Equal("", Kho().Doc().Phien);
    }

    [Theory]
    [InlineData(2.9, 10, true)]
    [InlineData(3.1, 10, false)]
    [InlineData(1.5, 1, false)]  // hết hạn trong lúc mất mạng
    [InlineData(-1, 10, false)]  // vặn lùi đồng hồ máy
    public async Task Mat_mang_dung_tiep_toi_da_ba_ngay(double sauNgay, int hanNgay, bool duoc)
    {
        DaDangNhap();
        _traLoi = ConHan(hanNgay);
        await Moi().KiemTraAsync();
        _may.Stop();
        _gio += TimeSpan.FromDays(sauNgay);
        Assert.Equal(duoc, (await Moi().KiemTraAsync()).DuocDung);
    }

    [Fact]
    public async Task May_chu_loi_hoac_tra_loi_la_thi_khong_bao_la_bi_khoa()
    {
        DaDangNhap();
        foreach (var t in new[] { (500, "loi"), (403, "{\"error\":{\"message\":\"Không phải ứng dụng ANDROMEDA\"}}"), (200, "<html>"), (200, "[]") })
        {
            _traLoi = t;
            Assert.Equal(TrangThaiTaiKhoan.KhongCoMang, (await Moi().KiemTraAsync()).TrangThai);
        }
        Assert.Equal(Phien, Kho().Doc().Phien);
    }

    [Fact]
    public async Task Dang_xuat_xoa_phien_giu_ma_may()
    {
        DaDangNhap();
        var ma = Kho().Doc().MaMay;
        await Moi().DangXuatAsync();
        Assert.Equal(("", ma), (Kho().Doc().Phien, Kho().Doc().MaMay));
        Assert.Matches("^[a-f0-9]{32}$", ma);
    }
}
