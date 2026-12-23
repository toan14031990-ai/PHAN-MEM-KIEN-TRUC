using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace NhaXuong.UngDung.TaiKhoan
{
    /// <summary>Tài khoản đang đăng nhập và hạn dùng do máy chủ trả về.</summary>
    public sealed record ThongTinTaiKhoan(string Email, string Ten, bool ConHan, DateTimeOffset? HetHan, int? ConNgay, bool DungThu, string LienHe);

    /// <summary>Máy chủ từ chối vì quản trị viên đã khoá tài khoản.</summary>
    public sealed class TaiKhoanBiKhoaException : Exception { }

    /// <summary>Không hỏi được máy chủ (mất mạng, quá hạn chờ, máy chủ lỗi).</summary>
    public sealed class MayChuKhongTraLoiException : Exception
    {
        public MayChuKhongTraLoiException(string thongBao, Exception? goc = null) : base(thongBao, goc) { }
    }

    /// <summary>
    /// Máy chủ tài khoản dùng chung với ANDROMEDA (Cloudflare Workers, đăng nhập Google). Quản trị viên gia hạn, khoá từng người ở
    /// trang <c>/admin</c> của máy chủ.
    /// </summary>
    public sealed class MayChuTaiKhoan
    {
        public const string DiaChiMacDinh = "https://an-proxy.toan14031990.workers.dev";
        private readonly HttpClient _http;
        private readonly string _maUngDung;

        public string DiaChi { get; }

        public MayChuTaiKhoan(string? diaChi = null, string? maUngDung = null)
        {
            DiaChi = (diaChi ?? DiaChiMacDinh).TrimEnd('/');
            _maUngDung = maUngDung ?? MaUngDungLucBuild();
#if NETFRAMEWORK
            // AutoCAD đời cũ có thể còn mặc định TLS 1.0, máy chủ chỉ nhận TLS 1.2 trở lên.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
#endif
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        }

        /// <summary>Mã ứng dụng không nằm trong kho mã công khai: build.ps1 / csproj đọc từ tệp cục bộ hoặc biến môi trường.</summary>
        private static string MaUngDungLucBuild() =>
            typeof(MayChuTaiKhoan).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "MaUngDung")?.Value ?? "";

        public string DiaChiDangNhap(int cong, string trangThai) => $"{DiaChi}/auth/start?port={cong}&state={trangThai}";

        /// <summary>Hỏi máy chủ phiên này là của ai, còn hạn không. Trả về null khi phiên không còn hiệu lực.</summary>
        public async Task<ThongTinTaiKhoan?> HoiAsync(string phien, string maMay, CancellationToken huy = default)
        {
            var (ma, noiDung) = await GuiAsync(HttpMethod.Get, "/me", phien, maMay, huy).ConfigureAwait(false);
            try
            {
                using var d = JsonDocument.Parse(noiDung);
                var goc = d.RootElement;
                if (ma == 403 && Chu(goc, "error", "message").Contains("bị khóa")) throw new TaiKhoanBiKhoaException();
                if (ma != 200) throw new MayChuKhongTraLoiException($"Máy chủ tài khoản báo lỗi {ma}: {Chu(goc, "error", "message")}");
                if (!goc.TryGetProperty("user", out var u) || u.ValueKind != JsonValueKind.Object) return null;
                var l = goc.GetProperty("license");
                long han = l.GetProperty("expires").GetInt64();
                return new ThongTinTaiKhoan(
                    Chu(u, "email"), Chu(u, "name"),
                    l.GetProperty("active").GetBoolean(),
                    han < 0 ? null : DateTimeOffset.FromUnixTimeMilliseconds(han),
                    l.TryGetProperty("days_left", out var n) && n.ValueKind == JsonValueKind.Number ? n.GetInt32() : null,
                    l.TryGetProperty("trial", out var t) && t.ValueKind == JsonValueKind.True,
                    Chu(goc, "contact"));
            }
            catch (Exception e) when (e is JsonException or System.Collections.Generic.KeyNotFoundException or InvalidOperationException or FormatException or ArgumentOutOfRangeException)
            {
                throw new MayChuKhongTraLoiException($"Máy chủ tài khoản trả lời không đúng dạng (mã {ma}).", e);
            }
        }

        public Task DangXuatAsync(string phien, string maMay, CancellationToken huy = default) => GuiAsync(HttpMethod.Post, "/logout", phien, maMay, huy);

        private async Task<(int Ma, string NoiDung)> GuiAsync(HttpMethod kieu, string duong, string phien, string maMay, CancellationToken huy)
        {
            if (_maUngDung == "") throw new MayChuKhongTraLoiException("Bản cài này thiếu mã ứng dụng nên không đăng nhập được. Cài lại bằng bộ cài anh Toản gửi.");
            using var y = new HttpRequestMessage(kieu, DiaChi + duong);
            y.Headers.Add("X-An-App", _maUngDung);
            y.Headers.Add("X-An-Id", maMay);
            y.Headers.Add("X-An-Session", phien);
            try
            {
                using var r = await _http.SendAsync(y, huy).ConfigureAwait(false);
                return ((int)r.StatusCode, await r.Content.ReadAsStringAsync().ConfigureAwait(false));
            }
            catch (Exception e) when (e is HttpRequestException or WebException || (e is OperationCanceledException && !huy.IsCancellationRequested))
            {
                throw new MayChuKhongTraLoiException("Không kết nối được máy chủ tài khoản. Kiểm tra mạng rồi thử lại.", e);
            }
        }

        private static string Chu(JsonElement e, params string[] duong)
        {
            foreach (var k in duong)
                if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty(k, out e)) return "";
            return e.ValueKind == JsonValueKind.String ? e.GetString() ?? "" : "";
        }
    }
}
