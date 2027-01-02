using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace NhaXuong.UngDung.CapNhat
{
    /// <param name="BanMoi">Bản đã tải xong, dùng được sau khi đóng mở lại AutoCAD; null khi đang dùng bản mới nhất hoặc chưa tải được.</param>
    public sealed record KetQuaCapNhat(Version? BanMoi, string GhiChu, string? Loi);

    /// <summary>
    /// Tự cập nhật: đọc latest.json trên kho phát hành công khai (cùng kho với ANDROMEDA, thư mục nhaxuong), có bản mới thì tải, đối chiếu
    /// SHA-256 rồi đặt chờ trong <see cref="GoiCai"/>. Không hỏi người dùng và không đụng bản đang chạy.
    /// </summary>
    public sealed class TuCapNhat
    {
        public const string DiaChiMacDinh = "https://raw.githubusercontent.com/toan14031990-ai/an-update/main/nhaxuong/";
        public static readonly TimeSpan HoiLaiSau = TimeSpan.FromHours(6);
        private const long ToiDa = 200L * 1024 * 1024;

        private readonly GoiCai _goi;
        private readonly Version _dangChay;
        private readonly string _diaChi;
        private readonly HttpClient _http;

        public KetQuaCapNhat KetQua { get; private set; } = new(null, "", null);

        /// <param name="diaChi">Thư mục phát hành, kết thúc bằng "/". Gói cài phải nằm trong thư mục này.</param>
        public TuCapNhat(GoiCai goi, Version dangChay, string diaChi = DiaChiMacDinh)
        {
            (_goi, _dangChay, _diaChi) = (goi, dangChay, diaChi);
#if NETFRAMEWORK
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
#endif
            _http = new HttpClient { Timeout = TimeSpan.FromMinutes(15) };
        }

        /// <summary>Kiểm tra ngay rồi lặp lại, vì nhiều người để AutoCAD mở cả ngày.</summary>
        public async Task ChayNenAsync(CancellationToken huy)
        {
            try
            {
                while (true)
                {
                    await KiemTraAsync(huy).ConfigureAwait(false);
                    await Task.Delay(HoiLaiSau, huy).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) { }
        }

        public async Task<KetQuaCapNhat> KiemTraAsync(CancellationToken huy = default)
        {
            try { return KetQua = await LamAsync(huy).ConfigureAwait(false); }
            catch (Exception e) when (e is HttpRequestException or WebException || (e is OperationCanceledException && !huy.IsCancellationRequested))
            { return KetQua = new(ChoMoi(), "", "Không kết nối được máy chủ cập nhật."); }
            catch (Exception e) when (e is JsonException or InvalidDataException or System.Xml.XmlException)
            { return KetQua = new(ChoMoi(), "", "Bản cập nhật bị lỗi: " + e.Message); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            { return KetQua = new(ChoMoi(), "", "Không ghi được bản cập nhật vào máy: " + e.Message); }
        }

        private Version? ChoMoi() => _goi.DangCho is { } c && c > _dangChay ? c : _goi.DangDung is { } d && d > _dangChay ? d : null;

        private async Task<KetQuaCapNhat> LamAsync(CancellationToken huy)
        {
            string json;
            using (var han = CancellationTokenSource.CreateLinkedTokenSource(huy))
            {
                han.CancelAfter(TimeSpan.FromSeconds(20));
                using var r = await _http.GetAsync(_diaChi + "latest.json", han.Token).ConfigureAwait(false);
                r.EnsureSuccessStatusCode();
                json = await r.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            var (moi, url, bam, ghiChu) = DocTep(json);
            // Bản đang chờ đã bị rút lại (anh Toản phát hành nhầm rồi hạ xuống): không thay nữa.
            if (_goi.DangCho is { } cho && cho > moi) _goi.BoCho();
            if (moi <= _dangChay) return new(null, "", null);
            if (_goi.DangCho == moi || _goi.DangDung == moi) return new(moi, ghiChu, null);

            FileStream khoa;
            Directory.CreateDirectory(_goi.ThuMuc);
            // Mở nhiều cửa sổ AutoCAD thì chỉ một cửa sổ tải.
            try { khoa = new FileStream(Path.Combine(_goi.ThuMuc, "cap_nhat.khoa"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose); }
            catch (IOException) { return new(null, "", "Một cửa sổ AutoCAD khác đang tải bản mới."); }
            using (khoa)
            {
                var tep = Path.GetTempFileName();
                try
                {
                    using (var f = new FileStream(tep, FileMode.Create, FileAccess.ReadWrite))
                    {
                        await TaiAsync(url, f, huy).ConfigureAwait(false);
                        f.Position = 0;
                        string coDuoc;
                        using (var s = SHA256.Create()) coDuoc = BitConverter.ToString(s.ComputeHash(f)).Replace("-", "");
                        if (!string.Equals(coDuoc, bam, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("tệp tải về không khớp mã kiểm tra.");
                        f.Position = 0;
                        _goi.DatCho(f, moi);
                    }
                }
                finally { File.Delete(tep); }
            }
            return new(moi, ghiChu, null);
        }

        private (Version Ban, string Url, string Bam, string GhiChu) DocTep(string json)
        {
            using var d = JsonDocument.Parse(json);
            string Lay(string k) => d.RootElement.ValueKind == JsonValueKind.Object && d.RootElement.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
            if (!Version.TryParse(Lay("version"), out var ban)) throw new InvalidDataException("latest.json thiếu số phiên bản.");
            var url = Lay("url");
            if (!url.StartsWith(_diaChi, StringComparison.Ordinal)) throw new InvalidDataException("địa chỉ tải nằm ngoài kho phát hành.");
            return (ban, url, Lay("sha256"), Lay("notes"));
        }

        private async Task TaiAsync(string url, Stream ra, CancellationToken huy)
        {
            using var r = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, huy).ConfigureAwait(false);
            r.EnsureSuccessStatusCode();
            using var vao = await r.Content.ReadAsStreamAsync().ConfigureAwait(false);
            var dem = new byte[81920];
            long tong = 0;
            int n;
            while ((n = await vao.ReadAsync(dem, 0, dem.Length, huy).ConfigureAwait(false)) > 0)
            {
                if ((tong += n) > ToiDa) throw new InvalidDataException("tệp tải về quá lớn.");
                await ra.WriteAsync(dem, 0, n, huy).ConfigureAwait(false);
            }
        }
    }
}
