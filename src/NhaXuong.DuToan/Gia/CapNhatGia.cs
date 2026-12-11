using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Cấu hình nguồn công bố giá của một tỉnh (xem <c>CauHinh/nguon_cong_bo_gia.json</c>).</summary>
    public sealed class NguonTinh
    {
        public List<string> TrangBatDau { get; set; } = new List<string>();
        public List<string> TuKhoa { get; set; } = new List<string>();
        public List<string> TuLoaiTru { get; set; } = new List<string>();
        public int DoSau { get; set; } = 2;
    }

    public sealed class CauHinhNguon
    {
        public Dictionary<string, NguonTinh> Tinh { get; set; } = new Dictionary<string, NguonTinh>();

        public static CauHinhNguon MacDinh()
        {
            using var s = typeof(CauHinhNguon).Assembly.GetManifestResourceStream("NhaXuong.DuToan.CauHinh.nguon_cong_bo_gia.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên nguon_cong_bo_gia.json.");
            using var r = new StreamReader(s, Encoding.UTF8);
            return Doc(r.ReadToEnd());
        }

        public static CauHinhNguon DocTep(string p) => Doc(File.ReadAllText(p, Encoding.UTF8));

        public static CauHinhNguon Doc(string json) =>
            JsonSerializer.Deserialize<CauHinhNguon>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })
            ?? new CauHinhNguon();

        public NguonTinh? TheoTinh(string tinh) =>
            Tinh.FirstOrDefault(kv => VanBan.Slug(kv.Key) == VanBan.Slug(tinh)).Value;
    }

    /// <summary>Một tệp công bố giá tìm thấy trên trang web.</summary>
    public sealed class UngVien
    {
        public string Url { get; set; } = "";
        /// <summary>Chữ của liên kết và của liên kết dẫn tới trang chứa nó, để đọc kỳ.</summary>
        public string MoTa { get; set; } = "";
        public string? Ky { get; set; }
        public override string ToString() => $"{(Ky != null ? KyCongBo.TenDoc(Ky) : "chưa rõ kỳ")}: {MoTa} <{Url}>";
    }

    /// <summary>Kết quả một lần cập nhật.</summary>
    public sealed class KetQuaCapNhat
    {
        public List<string> NhatKy { get; } = new List<string>();
        public List<KyGia> KyMoi { get; } = new List<KyGia>();
        public List<UngVien> UngVien { get; } = new List<UngVien>();
        public bool CoLoi { get; set; }
    }

    /// <summary>Hàm tải: trả (kiểu nội dung, dữ liệu). Thay được trong test.</summary>
    public delegate Task<(string KieuNoiDung, byte[] DuLieu)> HamTai(Uri url);

    /// <summary>
    /// Tự cập nhật công bố giá: dò trang Sở Xây dựng theo cấu hình, tìm liên kết tới tệp công bố giá (.xlsx, .xls, .pdf),
    /// đọc kỳ từ chữ liên kết/tên tệp, tải các kỳ chưa có trong kho, OCR nếu PDF là ảnh scan, nhập và lưu vào kho.
    /// Chạy lại nhiều lần không sao: kỳ đã có (cùng nội dung) thì bỏ qua.
    /// </summary>
    public sealed class CapNhatGia
    {
        private static readonly Regex RxLienKet = new Regex(@"<a\b[^>]*?href\s*=\s*([""'])(?<href>[^""']+)\1[^>]*>(?<chu>.*?)</a>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);
        private static readonly Regex RxThe = new Regex(@"<[^>]+>", RegexOptions.Compiled);
        private static readonly Regex RxTepGia = new Regex(@"\.(xlsx|xls|pdf|csv)(\b|$)|/documents/\d+/", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RxThangNgan = new Regex(@"(?:^|[^\d])(?:t|thang)?\s*(\d{1,2})\s*[\-_\./]\s*(20\d\d)(?:[^\d]|$)", RegexOptions.Compiled);

        private readonly HamTai _tai;
        private readonly KhoGia _kho;
        private readonly DanhMucVatTu _dm;
        public int SoUngVienChuaRoKyToiDa { get; set; } = 5;
        public int SoTrangToiDa { get; set; } = 60;

        public CapNhatGia(KhoGia kho, DanhMucVatTu dm, HamTai? tai = null)
        {
            _kho = kho; _dm = dm; _tai = tai ?? TaiHttp;
        }

        // ---------- Dò trang ----------

        public async Task<List<UngVien>> TimAsync(NguonTinh nguon, List<string> nhatKy)
        {
            var tuKhoa = nguon.TuKhoa.Select(VanBan.ChuanHoa).ToList();
            var loaiTru = nguon.TuLoaiTru.Select(VanBan.ChuanHoa).ToList();
            var daTham = new HashSet<string>();
            var ketQua = new Dictionary<string, UngVien>();
            var hangDoi = new Queue<(Uri Url, string NguCanh, int Tang)>();
            foreach (var t in nguon.TrangBatDau) if (Uri.TryCreate(t, UriKind.Absolute, out var u)) hangDoi.Enqueue((u, "", 0));

            while (hangDoi.Count > 0 && daTham.Count < SoTrangToiDa)
            {
                var (url, nguCanh, tang) = hangDoi.Dequeue();
                if (!daTham.Add(url.AbsoluteUri)) continue;
                string html;
                try
                {
                    var (kieu, dl) = await _tai(url).ConfigureAwait(false);
                    if (!kieu.Contains("html") && !kieu.Contains("text")) continue;
                    html = Encoding.UTF8.GetString(dl);
                }
                catch (Exception ex) { nhatKy.Add($"Không mở được {url}: {ex.Message}"); continue; }

                foreach (Match m in RxLienKet.Matches(html))
                {
                    var href = WebUtility.HtmlDecode(m.Groups["href"].Value.Trim());
                    if (href.StartsWith("#") || href.StartsWith("javascript", StringComparison.OrdinalIgnoreCase) || href.StartsWith("mailto:")) continue;
                    if (!Uri.TryCreate(url, href, out var dich) || (dich.Scheme != "http" && dich.Scheme != "https")) continue;
                    var chu = Regex.Replace(WebUtility.HtmlDecode(RxThe.Replace(m.Groups["chu"].Value, " ")), @"\s+", " ").Trim();
                    var tenTep = Uri.UnescapeDataString(dich.AbsolutePath.Replace('+', ' '));
                    var moTa = (chu + " " + Path.GetFileName(tenTep)).Trim();
                    var xet = VanBan.ChuanHoa(nguCanh + " " + moTa + " " + tenTep);
                    if (loaiTru.Any(x => x.Length > 0 && xet.Contains(x))) continue;
                    bool lienQuan = tuKhoa.Any(x => x.Length > 0 && xet.Contains(x));

                    if (RxTepGia.IsMatch(dich.AbsolutePath) && !dich.AbsolutePath.EndsWith("/"))
                    {
                        if (!lienQuan) continue;
                        if (!ketQua.ContainsKey(dich.AbsoluteUri))
                            ketQua[dich.AbsoluteUri] = new UngVien { Url = dich.AbsoluteUri, MoTa = (nguCanh.Length > 0 ? nguCanh + " › " : "") + moTa, Ky = DocKy(nguCanh + " " + moTa) };
                    }
                    else if (lienQuan && tang < nguon.DoSau && dich.Host == url.Host)
                        hangDoi.Enqueue((dich, chu.Length > 0 ? chu : nguCanh, tang + 1));
                }
            }
            nhatKy.Add($"Đã dò {daTham.Count} trang, thấy {ketQua.Count} tệp công bố giá.");
            return ketQua.Values.OrderByDescending(v => v.Ky == null ? 0 : KyCongBo.KhoaSapXep(v.Ky)).ToList();
        }

        /// <summary>Đọc kỳ từ chữ liên kết hoặc tên tệp: "tháng 10 năm 2026", "quý II-2024", "T10.2026", "10_2026".</summary>
        public static string? DocKy(string s)
        {
            var k = KyCongBo.TimTrongVanBan(s);
            if (k != null) return k;
            var t = VanBan.BoDau(s);
            foreach (Match m in RxThangNgan.Matches(t))
            {
                int th = int.Parse(m.Groups[1].Value);
                if (th >= 1 && th <= 12) return $"{m.Groups[2].Value}-{th:00}";
            }
            return null;
        }

        // ---------- Cập nhật ----------

        /// <param name="urlTrucTiep">Bỏ qua bước dò, tải đúng tệp này.</param>
        public async Task<KetQuaCapNhat> CapNhatAsync(string tinh, NguonTinh? nguon, string? urlTrucTiep = null, bool chiXem = false)
        {
            var kq = new KetQuaCapNhat();
            List<UngVien> ungVien;
            if (urlTrucTiep != null) ungVien = new List<UngVien> { new UngVien { Url = urlTrucTiep, MoTa = urlTrucTiep, Ky = DocKy(Uri.UnescapeDataString(urlTrucTiep)) } };
            else
            {
                if (nguon == null) { kq.NhatKy.Add($"Chưa có cấu hình nguồn cho tỉnh '{tinh}'. Thêm vào tệp nguồn (--nguon) hoặc dùng --url."); kq.CoLoi = true; return kq; }
                ungVien = await TimAsync(nguon, kq.NhatKy).ConfigureAwait(false);
            }
            kq.UngVien.AddRange(ungVien);
            if (ungVien.Count == 0) { kq.NhatKy.Add("Không tìm thấy tệp công bố giá nào. Kiểm tra trangBatDau trong cấu hình nguồn."); kq.CoLoi = urlTrucTiep == null; return kq; }
            if (chiXem) return kq;

            var daCo = new HashSet<string>(_kho.DocTatCa().Where(k => VanBan.Slug(k.Tinh) == VanBan.Slug(tinh)).Select(k => k.Ky));
            var kyMoiNhatDaCo = daCo.Select(KyCongBo.KhoaSapXep).DefaultIfEmpty(0).Max();
            // Chỉ lấy kỳ mới hơn kỳ mới nhất đã có (lần đầu: chỉ kỳ mới nhất), cộng vài tệp chưa rõ kỳ.
            var coKy = ungVien.Where(v => v.Ky != null && !daCo.Contains(v.Ky)).ToList();
            var chon = daCo.Count == 0
                ? coKy.Take(1).ToList()
                : coKy.Where(v => KyCongBo.KhoaSapXep(v.Ky!) > kyMoiNhatDaCo).ToList();
            // Không liên kết nào đọc được kỳ: tải vài tệp chưa xử lý và đọc kỳ trong nội dung.
            var thuMucTai = Path.Combine(_kho.ThuMuc, "tai_ve", VanBan.Slug(tinh));
            var pDaTai = Path.Combine(thuMucTai, "da_xu_ly.txt");
            var daTai = new HashSet<string>(File.Exists(pDaTai) ? File.ReadAllLines(pDaTai) : new string[0]);
            if (ungVien.All(v => v.Ky == null))
                chon.AddRange(ungVien.Where(v => !daTai.Contains(v.Url)).Take(SoUngVienChuaRoKyToiDa));
            if (chon.Count == 0) { kq.NhatKy.Add($"Không có kỳ mới. Kỳ mới nhất trong kho: {KyCongBo.TenDoc(daCo.OrderByDescending(KyCongBo.KhoaSapXep).First())}."); return kq; }

            Directory.CreateDirectory(thuMucTai);
            foreach (var v in chon.GroupBy(v => v.Ky ?? v.Url).Select(g => g.First()))
            {
                try
                {
                    var (_, dl) = await _tai(new Uri(v.Url)).ConfigureAwait(false);
                    File.AppendAllLines(pDaTai, new[] { v.Url });
                    var duoi = DoanDuoi(v.Url, dl);
                    if (duoi == null) { kq.NhatKy.Add($"Bỏ qua {v.Url}: không phải Excel/PDF."); continue; }
                    var bam = BitConverter.ToString(SHA256.Create().ComputeHash(dl)).Replace("-", "").Substring(0, 12).ToLowerInvariant();
                    var tep = Path.Combine(thuMucTai, $"{v.Ky ?? "chua-ro-ky"}_{bam}{duoi}");
                    File.WriteAllBytes(tep, dl);
                    var kg = NhapCoOcr(tep, tinh, v.Ky, kq.NhatKy);
                    if (kg == null) continue;
                    if (daCo.Contains(kg.Ky)) { kq.NhatKy.Add($"{Path.GetFileName(tep)}: kỳ {KyCongBo.TenDoc(kg.Ky)} đã có, bỏ qua."); continue; }
                    if (kg.Dong.Count == 0) { kq.NhatKy.Add($"{v.Url}: không đọc được dòng giá nào, bỏ qua."); continue; }
                    kg.TepNguon = v.Url;
                    _kho.Luu(kg);
                    daCo.Add(kg.Ky);
                    kq.KyMoi.Add(kg);
                    var s = BaoCao.Dem(kg);
                    kq.NhatKy.Add($"Đã nhập {KyCongBo.TenDoc(kg.Ky)}: {s.DongGia} dòng giá, {s.ChacChan + s.NguoiDungChon} đã khớp, {s.CanChon} cần chọn mã, {s.KhongKhop} không thuộc danh mục.");
                }
                catch (Exception ex) { kq.NhatKy.Add($"Lỗi khi tải/nhập {v.Url}: {ex.Message}"); kq.CoLoi = true; }
            }
            return kq;
        }

        private KyGia? NhapCoOcr(string tep, string tinh, string? ky, List<string> nhatKy)
        {
            try { return NhapUuTienKyTrongTep(tep, tinh, ky); }
            catch (InvalidOperationException ex) when (tep.EndsWith(".pdf") && ex.Message.Contains("không có lớp chữ"))
            {
                var ocr = Path.ChangeExtension(tep, ".ocr.pdf");
                nhatKy.Add($"{Path.GetFileName(tep)} là PDF dạng ảnh, chạy OCR (ocrmypdf, tiếng Việt)…");
                if (!ChayOcr(tep, ocr, out var loi)) { nhatKy.Add("Không OCR được: " + loi + " Cài: pip install ocrmypdf và Tesseract có gói ngôn ngữ 'vie'."); return null; }
                try { return NhapUuTienKyTrongTep(ocr, tinh, ky); }
                catch (Exception ex2) { nhatKy.Add("Đã OCR nhưng vẫn không đọc được bảng: " + ex2.Message); return null; }
            }
            catch (ArgumentException ex) { nhatKy.Add($"{Path.GetFileName(tep)}: {ex.Message}"); return null; }
        }

        /// <summary>Kỳ ghi trong tệp đáng tin hơn kỳ đoán từ liên kết (có thể là ngày ký văn bản); chỉ dùng kỳ liên kết khi tệp không ghi.</summary>
        private KyGia NhapUuTienKyTrongTep(string tep, string tinh, string? ky)
        {
            try { return NhapCongBoGia.Nhap(tep, tinh, null, _dm, _kho.DocTuDien()); }
            catch (ArgumentException) when (ky != null) { return NhapCongBoGia.Nhap(tep, tinh, ky, _dm, _kho.DocTuDien()); }
        }

        /// <summary>Gọi <c>ocrmypdf -l vie+eng --force-ocr</c>; false nếu không có công cụ hoặc lỗi.</summary>
        public static bool ChayOcr(string vao, string ra, out string loi)
        {
            loi = "";
            try
            {
                var psi = new ProcessStartInfo("ocrmypdf", $"-l vie+eng --force-ocr --output-type pdf \"{vao}\" \"{ra}\"")
                { UseShellExecute = false, RedirectStandardError = true, RedirectStandardOutput = true, CreateNoWindow = true };
                using var p = Process.Start(psi)!;
                var err = p.StandardError.ReadToEnd();
                p.WaitForExit(30 * 60 * 1000);
                if (p.ExitCode != 0) { loi = $"ocrmypdf trả mã {p.ExitCode}: {err.Split('\n').LastOrDefault(l => l.Trim().Length > 0)}"; return false; }
                return File.Exists(ra);
            }
            catch (Exception ex) { loi = "không chạy được ocrmypdf (" + ex.Message + ")."; return false; }
        }

        /// <summary>Đuôi tệp theo URL hoặc chữ ký nội dung (PDF: %PDF, XLSX: PK, XLS: D0 CF 11 E0).</summary>
        public static string? DoanDuoi(string url, byte[] dl)
        {
            if (dl.Length >= 4 && dl[0] == '%' && dl[1] == 'P' && dl[2] == 'D' && dl[3] == 'F') return ".pdf";
            if (dl.Length >= 4 && dl[0] == 0xD0 && dl[1] == 0xCF && dl[2] == 0x11 && dl[3] == 0xE0) return ".xls";
            if (dl.Length >= 2 && dl[0] == 'P' && dl[1] == 'K') return ".xlsx";
            var m = Regex.Match(url, @"\.(xlsx|xls|pdf|csv)(\b|$)", RegexOptions.IgnoreCase);
            return m.Success ? "." + m.Groups[1].Value.ToLowerInvariant() : null;
        }

        private static HttpClient? _http;

        private static async Task<(string, byte[])> TaiHttp(Uri url)
        {
            _http ??= TaoHttp();
            using var r = await _http.GetAsync(url).ConfigureAwait(false);
            r.EnsureSuccessStatusCode();
            var kieu = r.Content.Headers.ContentType?.MediaType ?? "";
            return (kieu, await r.Content.ReadAsByteArrayAsync().ConfigureAwait(false));
        }

        private static HttpClient TaoHttp()
        {
            var h = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true, AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate })
            { Timeout = TimeSpan.FromMinutes(3) };
            h.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) NhaXuong-CapNhatGia/0.1");
            return h;
        }
    }
}
