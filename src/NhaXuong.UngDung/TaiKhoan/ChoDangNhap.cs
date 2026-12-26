using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NhaXuong.Core;

namespace NhaXuong.UngDung.TaiKhoan
{
    /// <summary>
    /// Chờ trình duyệt quay về sau khi đăng nhập Google: mở một cổng chỉ nghe trên chính máy này (127.0.0.1), nhận
    /// <c>/oauth/done?session=…&amp;state=…</c>. Dùng TcpListener vì HttpListener có thể đòi quyền quản trị Windows.
    /// </summary>
    public sealed class ChoDangNhap : IDisposable
    {
        private readonly TcpListener _nghe = new(IPAddress.Loopback, 0);
        private readonly TaskCompletionSource<string> _xong = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int Cong { get; }
        /// <summary>Chuỗi ngẫu nhiên của lần đăng nhập này: trang khác gửi phiên lạ vào cổng thì bị bỏ qua.</summary>
        public string TrangThai { get; }

        public ChoDangNhap()
        {
            var b = new byte[16];
            using (var r = RandomNumberGenerator.Create()) r.GetBytes(b);
            TrangThai = BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
            _nghe.Start();
            Cong = ((IPEndPoint)_nghe.LocalEndpoint).Port;
            _ = NgheAsync();
        }

        public async Task<string> ChoAsync(CancellationToken huy)
        {
            using (huy.Register(() => _xong.TrySetCanceled())) return await _xong.Task.ConfigureAwait(false);
        }

        private async Task NgheAsync()
        {
            try
            {
                // Trình duyệt hay mở sẵn kết nối trống: mỗi kết nối xử lý riêng, không để kết nối trống chặn kết nối thật.
                while (!_xong.Task.IsCompleted) _ = TraLoiAsync(await _nghe.AcceptTcpClientAsync().ConfigureAwait(false));
            }
            catch (Exception e) when (e is ObjectDisposedException or SocketException or InvalidOperationException) { }
        }

        private async Task TraLoiAsync(TcpClient khach)
        {
            using (khach)
            {
                try
                {
                    var luong = khach.GetStream();
                    var dem = new byte[8192];
                    int n = 0;
                    while (n < dem.Length && Encoding.ASCII.GetString(dem, 0, n).IndexOf("\r\n\r\n", StringComparison.Ordinal) < 0)
                    {
                        int k = await luong.ReadAsync(dem, n, dem.Length - n).ConfigureAwait(false);
                        if (k == 0) return;
                        n += k;
                    }
                    var m = Regex.Match(Encoding.ASCII.GetString(dem, 0, n), @"^GET /oauth/done\?(\S*) HTTP/");
                    string phien = Lay(m.Groups[1].Value, "session");
                    bool dung = m.Success && Lay(m.Groups[1].Value, "state") == TrangThai && Regex.IsMatch(phien, "^[a-f0-9]{64}$");
                    var trang = Encoding.UTF8.GetBytes(dung ? Trang("Đã đăng nhập", "Đóng trang này và quay lại " + TenPhanMem.Ten + ".") : Trang("Không đăng nhập được", "Quay lại " + TenPhanMem.Ten + " và bấm đăng nhập lần nữa."));
                    var dau = Encoding.ASCII.GetBytes($"HTTP/1.1 {(dung ? "200 OK" : "400 Bad Request")}\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: {trang.Length}\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nConnection: close\r\n\r\n");
                    await luong.WriteAsync(dau, 0, dau.Length).ConfigureAwait(false);
                    await luong.WriteAsync(trang, 0, trang.Length).ConfigureAwait(false);
                    await luong.FlushAsync().ConfigureAwait(false);
                    if (dung) _xong.TrySetResult(phien);
                }
                catch (Exception e) when (e is IOException or ObjectDisposedException or SocketException or InvalidOperationException) { }
            }
        }

        private static string Lay(string truyVan, string ten) => Regex.Match(truyVan, "(?:^|&)" + ten + "=([^&]*)").Groups[1].Value;

        // replaceState: bỏ mã phiên khỏi thanh địa chỉ và lịch sử trình duyệt.
        private static string Trang(string tieuDe, string chu) =>
            "<!doctype html><html lang=\"vi\"><meta charset=\"utf-8\"><title>" + tieuDe + "</title><script>history.replaceState(null,'','/')</script>" +
            "<body style=\"font:17px/1.6 Segoe UI,system-ui,sans-serif;background:#eef2f5;color:#162d3d;text-align:center;padding-top:18vh\"><h1 style=\"color:#007a66;font-size:26px\">" + tieuDe + "</h1><p>" + chu + "</p></body></html>";

        public void Dispose()
        {
            _nghe.Stop();
            _xong.TrySetCanceled();
        }
    }
}
