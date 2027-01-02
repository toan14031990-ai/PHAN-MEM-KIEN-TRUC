using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NhaXuong.SketchUp;

namespace NhaXuong.VideoThiCong
{
    /// <summary>
    /// Đưa trang quay video cho Chrome và nhận tệp MP4 trang gửi về. Chỉ nghe trên chính máy này (127.0.0.1), địa chỉ có mã ngẫu nhiên nên trang web khác
    /// không đọc được mô hình, không ghi được tệp. Dùng TcpListener vì HttpListener có thể đòi quyền quản trị Windows.
    /// </summary>
    public sealed class MayChuVideo : IDisposable
    {
        private const long ToiDa = 2L << 30;
        private readonly TcpListener _nghe = new(IPAddress.Loopback, 0);
        private readonly TaskCompletionSource<string> _xong = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly byte[] _canh;
        private readonly string _tepRa, _ma, _may;
        private readonly string? _tepNhac;
        private int _dangNhan;

        /// <summary>Phần trăm đã quay; gọi từ luồng phụ.</summary>
        public event Action<int>? TienDo;
        public string DiaChi { get; }

        /// <param name="canh">Cảnh do <see cref="GhiCanh"/> ghi.</param>
        /// <param name="tepRa">Tệp .mp4 sẽ ghi, thay tệp cũ khi đã nhận đủ.</param>
        /// <param name="tepNhac">Tệp nhạc nền trang quay sẽ xin đọc, như <see cref="TuyChonVideo.TepNhac"/> khi ghi cảnh.</param>
        public MayChuVideo(byte[] canh, string tepRa, string? tepNhac = null)
        {
            _tepNhac = tepNhac;
            _canh = canh; _tepRa = Path.GetFullPath(tepRa);
            var b = new byte[16];
            using (var r = RandomNumberGenerator.Create()) r.GetBytes(b);
            _ma = BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
            _nghe.Start();
            _may = "127.0.0.1:" + ((IPEndPoint)_nghe.LocalEndpoint).Port;
            DiaChi = $"http://{_may}/{_ma}/";
            _ = NgheAsync();
        }

        /// <summary>Chờ tới khi tệp video ghi xong, trả về đường dẫn. Trang báo lỗi thì ném <see cref="InvalidOperationException"/>.</summary>
        public async Task<string> ChoAsync(CancellationToken huy = default)
        {
            using (huy.Register(() => _xong.TrySetCanceled())) return await _xong.Task.ConfigureAwait(false);
        }

        private async Task NgheAsync()
        {
            try { while (true) _ = TraLoiAsync(await _nghe.AcceptTcpClientAsync().ConfigureAwait(false)); }
            catch (Exception e) when (e is ObjectDisposedException or SocketException or InvalidOperationException) { }
        }

        private async Task TraLoiAsync(TcpClient khach)
        {
            using (khach)
                try
                {
                    var luong = khach.GetStream();
                    var dem = new byte[65536];
                    int n = 0, het;
                    while ((het = HetDau(dem, n)) < 0)
                    {
                        if (n == dem.Length) return;
                        int k = await luong.ReadAsync(dem, n, dem.Length - n).ConfigureAwait(false);
                        if (k == 0) return;
                        n += k;
                    }
                    string dau = Encoding.ASCII.GetString(dem, 0, het + 2);
                    var m = Regex.Match(dau, @"^(GET|POST) /" + _ma + @"/([\w.\-/]*)(?:\?(\S*))? HTTP/");
                    bool dungMay = Regex.IsMatch(dau, @"\r\nHost: " + Regex.Escape(_may) + @"\r\n", RegexOptions.IgnoreCase);
                    if (!m.Success || !dungMay) { await Gui(luong, 404, "text/plain", new byte[0]).ConfigureAwait(false); return; }
                    string viec = m.Groups[2].Value;
                    if (m.Groups[1].Value == "GET")
                    {
                        var (loai, than) = Lay(viec);
                        await Gui(luong, than == null ? 404 : 200, loai, than ?? new byte[0]).ConfigureAwait(false);
                        return;
                    }
                    long dai = long.TryParse(Regex.Match(dau, @"\r\nContent-Length: (\d+)", RegexOptions.IgnoreCase).Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var d) ? d : -1;
                    if (viec == "tien-do")
                    {
                        if (int.TryParse(m.Groups[3].Value, out int p)) TienDo?.Invoke(Math.Max(0, Math.Min(100, p)));
                        await Gui(luong, 204, "text/plain", new byte[0]).ConfigureAwait(false);
                    }
                    else if (viec == "loi" && dai is >= 0 and < 20000)
                    {
                        using var s = new MemoryStream();
                        await Chep(luong, dem, het + 4, n, dai, s).ConfigureAwait(false);
                        await Gui(luong, 204, "text/plain", new byte[0]).ConfigureAwait(false);
                        _xong.TrySetException(new InvalidOperationException(Encoding.UTF8.GetString(s.ToArray())));
                    }
                    else if (viec == "video" && dai is > 0 and < ToiDa && Interlocked.Exchange(ref _dangNhan, 1) == 0) await NhanVideo(luong, dem, het + 4, n, dai).ConfigureAwait(false);
                    else await Gui(luong, 400, "text/plain", new byte[0]).ConfigureAwait(false);
                }
                catch (Exception e) when (e is IOException or ObjectDisposedException or SocketException or InvalidOperationException) { }
        }

        private async Task NhanVideo(NetworkStream luong, byte[] dem, int tu, int den, long dai)
        {
            string tam = _tepRa + ".tam";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_tepRa)!);
                using (var f = new FileStream(tam, FileMode.Create, FileAccess.Write)) await Chep(luong, dem, tu, den, dai, f).ConfigureAwait(false);
                File.Delete(_tepRa);
                File.Move(tam, _tepRa);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                try { File.Delete(tam); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
                // Tệp cũ đang mở: trang giữ video, người dùng đóng tệp rồi bấm lưu lại.
                Interlocked.Exchange(ref _dangNhan, 0);
                await Gui(luong, 500, "text/plain", Encoding.UTF8.GetBytes(e.Message)).ConfigureAwait(false);
                return;
            }
            await Gui(luong, 200, "text/plain", Encoding.UTF8.GetBytes(_tepRa)).ConfigureAwait(false);
            _xong.TrySetResult(_tepRa);
        }

        private static async Task Chep(NetworkStream luong, byte[] dem, int tu, int den, long dai, Stream ra)
        {
            int k = (int)Math.Min(dai, den - tu);
            await ra.WriteAsync(dem, tu, k).ConfigureAwait(false);
            for (long con = dai - k; con > 0; con -= k)
            {
                k = await luong.ReadAsync(dem, 0, (int)Math.Min(con, dem.Length)).ConfigureAwait(false);
                if (k == 0) throw new IOException("Trang quay video đóng giữa chừng.");
                await ra.WriteAsync(dem, 0, k).ConfigureAwait(false);
            }
        }

        private (string Loai, byte[]? Than) Lay(string viec)
        {
            switch (viec)
            {
                case "": return ("text/html; charset=utf-8", TaiNguyen("index.html"));
                case "video.js": return ("text/javascript; charset=utf-8", TaiNguyen("video.js"));
                case "canh.json": return ("application/json", _canh);
                case "nhac": return ("application/octet-stream", DocNhac());
            }
            var mau = Regex.Match(viec, @"^mau/([a-z0-9_]+)\.glb$");
            if (mau.Success) return ("model/gltf-binary", MauXeCay.Tep(mau.Groups[1].Value));
            var van = Regex.Match(viec, @"^van/(da_op|nhua_duong|san_be_tong|co|be_tong)\.jpg$");
            return van.Success ? ("image/jpeg", TinhChatVatLieu.Anh(van.Groups[1].Value)) : ("text/plain", null);
        }

        private byte[]? DocNhac()
        {
            if (_tepNhac == null) return null;
            try { return File.ReadAllBytes(_tepNhac); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; } // trang báo người dùng chọn lại tệp
        }

        internal static byte[] TaiNguyen(string ten)
        {
            using var s = typeof(MayChuVideo).Assembly.GetManifestResourceStream("NhaXuong.VideoThiCong.web." + ten) ?? throw new InvalidOperationException($"Thiếu {ten}.");
            using var m = new MemoryStream(); s.CopyTo(m);
            return m.ToArray();
        }

        private static async Task Gui(NetworkStream luong, int ma, string loai, byte[] than)
        {
            string ten = ma switch { 200 => "OK", 204 => "No Content", 400 => "Bad Request", 404 => "Not Found", _ => "Internal Server Error" };
            var dau = Encoding.ASCII.GetBytes($"HTTP/1.1 {ma} {ten}\r\nContent-Type: {loai}\r\nContent-Length: {than.Length}\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nX-Content-Type-Options: nosniff\r\nConnection: close\r\n\r\n");
            await luong.WriteAsync(dau, 0, dau.Length).ConfigureAwait(false);
            await luong.WriteAsync(than, 0, than.Length).ConfigureAwait(false);
            await luong.FlushAsync().ConfigureAwait(false);
        }

        private static int HetDau(byte[] d, int n)
        {
            for (int i = 3; i < n; i++) if (d[i] == 10 && d[i - 1] == 13 && d[i - 2] == 10 && d[i - 3] == 13) return i - 3;
            return -1;
        }

        public void Dispose()
        {
            _nghe.Stop();
            _xong.TrySetCanceled();
        }
    }
}
