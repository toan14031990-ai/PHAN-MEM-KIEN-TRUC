using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace NhaXuong.Core.SongNgu
{
    /// <summary>
    /// Dịch câu chữ do phần mềm sinh ra bằng từ điển soạn sẵn (tu_dien.tsv), không cần mạng. Số, mã hiệu, đơn vị trong câu được thay bằng "#" trước khi tra
    /// rồi trả lại nguyên vẹn, nên bản dịch luôn mang đúng số của câu gốc. Câu không có sẵn thì tách theo dấu câu, ngoặc và dịch từng phần; còn phần nào
    /// không dịch được thì cả câu coi như chưa có bản dịch (không ghép nửa nọ nửa kia).
    /// </summary>
    public sealed class TuDienDich
    {
        public const string TenTep = "tu_dien.tsv", TenTepRieng = "tu_dien_rieng.tsv";
        private readonly Dictionary<string, string[]> _muc = new(StringComparer.Ordinal);
        private readonly List<(Regex Mau, string[] Dich, int DoDai)> _mau = new();
        private readonly Dictionary<(string, NgonNguDich), string?> _nho = new();
        private readonly object _khoa = new();

        private static readonly Lazy<TuDienDich> _macDinh = new(() =>
        {
            using var s = typeof(TuDienDich).Assembly.GetManifestResourceStream("NhaXuong.Core.SongNgu." + TenTep) ?? throw new InvalidOperationException("Thiếu tài nguyên " + TenTep);
            using var r = new StreamReader(s, Encoding.UTF8);
            var t = new TuDienDich();
            t.Nap(r.ReadToEnd());
            // Từ điển riêng của người dùng (tên công trình, tên phòng tự đặt…) ghi đè từ điển có sẵn.
            foreach (var tep in CacTepRieng()) if (File.Exists(tep)) t.Nap(File.ReadAllText(tep, Encoding.UTF8));
            return t;
        });
        public static TuDienDich MacDinh => _macDinh.Value;

        /// <summary>Chỗ đặt tu_dien_rieng.tsv: thư mục Documents\NhaXuong của người dùng, hoặc cạnh chương trình.</summary>
        public static IEnumerable<string> CacTepRieng()
        {
            yield return Path.Combine(AppContext.BaseDirectory, TenTepRieng);
            var tl = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (!string.IsNullOrEmpty(tl)) yield return Path.Combine(tl, "NhaXuong", TenTepRieng);
        }

        public int SoMuc => _muc.Count + _mau.Count;

        /// <summary>Mỗi dòng: tiếng Việt, tiếng Trung, tiếng Anh, tiếng Hàn, cách nhau bằng tab. Dòng bắt đầu bằng "//" là ghi chú.
        /// "#" là số hoặc mã hiệu (bản dịch đảo thứ tự thì ghi #1, #2…); "{1}", "{2}" là một đoạn chữ bất kỳ, được dịch riêng.</summary>
        public void Nap(string noiDung)
        {
            foreach (var dong in noiDung.Split('\n'))
            {
                var d = dong.TrimEnd('\r').TrimStart('\uFEFF');
                if (d.Length == 0 || d.StartsWith("//", StringComparison.Ordinal)) continue;
                var c = d.Split('\t');
                if (c.Length < 4) throw new FormatException($"Từ điển song ngữ: dòng '{d}' phải có 4 cột cách nhau bằng tab.");
                var dich = new[] { c[1].Trim(), c[2].Trim(), c[3].Trim() };
                if (c[0].IndexOf('{') < 0) { _muc[Khoa(TachKhuon(c[0]).Khuon)] = dich; continue; }
                string k = Khoa(TachKhuon(Regex.Replace(c[0], @"\{(\d)\}", m => "\uE000" + (char)(0xE010 + m.Groups[1].Value[0] - '0'))).Khuon);
                var mau = Regex.Replace(Regex.Escape(k), "\uE000(.)", m => $"(?<g{m.Groups[1].Value[0] - 0xE010}>.+?)");
                _mau.Add((new Regex("^" + mau + "$", RegexOptions.Compiled | RegexOptions.CultureInvariant), dich, k.Length));
            }
            _mau.Sort((a, b) => b.DoDai.CompareTo(a.DoDai));
            lock (_khoa) _nho.Clear();
        }

        // ───────────────────────────── số, mã hiệu ─────────────────────────────

        private static readonly HashSet<string> DonVi = new(StringComparer.Ordinal)
        {
            "mm", "cm", "m", "m²", "m³", "mm²", "cm²", "cm³", "cm⁴", "kN", "kNm", "kN.m", "kPa", "MPa", "kN/m²", "kN/m", "kg", "T", "l/s", "l/(s·ha)", "m²/ống", "kg/m³", "%", "kg/m", "daN", "N/cm²", "cm/s", "°C", "lux", "W", "m/s", "kW", "MM", "CM",
        };
        private static readonly HashSet<string> Noi = new(StringComparer.Ordinal) { "×", "x", "÷", "→", "+", "-", "=", "≤", "≥", "≈", "/", "…", "<", ">", "±", "&", "–" };
        /// <summary>Ký hiệu cấu kiện, viết tắt giữ nguyên ở mọi thứ tiếng.</summary>
        private static readonly HashSet<string> VietTat = new(StringComparer.Ordinal)
        {
            "TCVN", "QCVN", "BXD", "JIS", "AWS", "ISO", "PHC", "SPT", "DC", "DP", "DM", "DD", "DS", "DCT", "GM", "GC", "TC", "XG", "XGT", "XGN", "CC", "CN", "CD", "CR", "ST", "PL", "BM", "DGM", "DPN", "GNG", "SH", "NX", "KC", "KT", "TN", "MB", "EI", "REI", "Lk", "Hk", "Rb", "Rbt", "Eb", "Rs", "Pmax", "Dmax", "Pmin", "hf", "Ix", "Iy", "Bx", "By", "Mx", "My", "SLOPE", "SĐT:", "SĐT", "NT", "CTR", "CTH", "LV", "CS", "CT", "CB", "CCT", "AASHTO", "ASTM", "HRB", "UTM", "VN", "ΣL", "γf", "tw", "tf", "fy", "hb", "max", "Wk/c", "KG",
        };

        /// <summary>Tên tệp người dùng đặt sau chữ "xem" (có thể có dấu cách, có dấu tiếng Việt): giữ nguyên như một mã.</summary>
        private static readonly Regex TenTepSauXem = new(@"(?<=\bxem )[^,;:()""\n]+?\.(?:pdf|docx|xlsx)(?![\p{L}\d_])", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private const char CachTrongTen = '\u0003';

        private static bool LaMa(string t)
        {
            if (t.Length == 0) return false;
            if (t.IndexOf(CachTrongTen) >= 0) return true;
            if (VietTat.Contains(t) || Regex.IsMatch(t, @"^ĐC\d+[A-Z]?$")) return true;
            if (t.Any(ch => ch > 127 && char.IsLetter(ch) && !"ΦφØΣλγηξψβαεσϕ".Contains(ch))) return false;
            if (t.Length == 1 && char.IsLetter(t[0])) return true;
            if (Regex.IsMatch(t, @"^[A-Z]{2,}(?:\.[A-Z0-9]+)+$")) return true; // mã định mức tạm: TT.LAT.BAC
            if (Regex.IsMatch(t, @"^[A-Z]{1,3}\d*(?:-[A-Z0-9.#]+)+$")) return true;
            if (Regex.IsMatch(t, @"[a-z]{4,}")) return false;
            return t.Any(char.IsDigit) || VietTat.Contains(t);
        }

        /// <summary>Tách câu thành khuôn (số, mã hiệu thay bằng "#") và danh sách mã theo thứ tự. Các mã đứng liền nhau gộp thành một.</summary>
        internal static (string Khuon, List<string> Ma) TachKhuon(string s)
        {
            var ma = new List<string>();
            var kq = new List<(string Chu, bool Ma)>();
            // Ký hiệu đứng đầu đánh dấu cả tên tệp là một mã; dấu cách bên trong đổi tạm để không bị cắt rời.
            s = TenTepSauXem.Replace(s, x => CachTrongTen + x.Value.Replace(' ', CachTrongTen));
            string TraTen(string m) => m.IndexOf(CachTrongTen) < 0 ? m : Regex.Replace(m, @"(^| )\u0003", "$1").Replace(CachTrongTen, ' ');
            foreach (var tu in s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                // Ngoặc và dấu câu bọc ngoài mã.
                var m = Regex.Match(tu, @"^([\(\[""]*)(.*?)([\)\],;:\.""…]*)$");
                string truoc = m.Groups[1].Value, loi = m.Groups[2].Value, sau = m.Groups[3].Value;
                if (loi == "") { kq.Add((tu, false)); continue; }
                bool laMa = tu == "#" || loi == "#" || LaMa(loi);
                bool noi = Noi.Contains(tu) || DonVi.Contains(loi);
                if (laMa) kq.Add((truoc + "\u0001" + loi + "\u0002" + sau, true));
                else if (noi && kq.Count > 0 && kq[kq.Count - 1].Ma && !KetThuc(kq[kq.Count - 1].Chu)) kq.Add((truoc + "\u0001" + loi + "\u0002" + sau, true));
                else kq.Add((tu, false));
            }
            // Gộp các mã liền nhau (kể cả dấu phẩy, ngoặc nằm trọn bên trong) thành một "#".
            var sb = new StringBuilder();
            for (int i = 0; i < kq.Count;)
            {
                if (sb.Length > 0) sb.Append(' ');
                if (!kq[i].Ma) { sb.Append(kq[i].Chu); i++; continue; }
                int j = i;
                while (j + 1 < kq.Count && kq[j + 1].Ma && !Regex.IsMatch(kq[j].Chu, @"\u0002.*[.:;]")) j++;
                // Dấu nối thừa ở cuối ("L ="): trả lại thành chữ thường không cần thiết, giữ trong mã.
                string gop = string.Join(" ", kq.Skip(i).Take(j - i + 1).Select(x => x.Chu));
                int dau = gop.IndexOf('\u0001'), cuoi = gop.LastIndexOf('\u0002');
                string trong = gop.Substring(dau + 1, cuoi - dau - 1).Replace("\u0001", "").Replace("\u0002", "");
                string t0 = gop.Substring(0, dau), t1 = gop.Substring(cuoi + 1);
                // Ngoặc mở / đóng lệch do gộp: đưa vào trong mã.
                int mo = trong.Count(c => c == '(') - trong.Count(c => c == ')');
                while (mo > 0 && t1.StartsWith(")", StringComparison.Ordinal)) { trong += ")"; t1 = t1.Substring(1); mo--; }
                while (mo < 0 && t0.EndsWith("(", StringComparison.Ordinal)) { trong = "(" + trong; t0 = t0.Substring(0, t0.Length - 1); mo++; }
                if (t0.EndsWith("(", StringComparison.Ordinal) && t1.StartsWith(")", StringComparison.Ordinal)) { trong = "(" + trong + ")"; t0 = t0.Substring(0, t0.Length - 1); t1 = t1.Substring(1); }
                ma.Add(TraTen(trong));
                sb.Append(t0).Append('#').Append(t1);
                i = j + 1;
            }
            // Số dính liền chữ ("6mm/khung", "2cánh"): thay riêng phần số.
            var khuon = sb.ToString();
            if (!Regex.IsMatch(khuon, @"\d")) return (khuon, ma);
            var ds = new List<string>(); int k = 0;
            khuon = Regex.Replace(khuon, @"#|\d+(?:[.,]\d+)*", x => { ds.Add(x.Value == "#" ? ma[k++] : x.Value); return "#"; });
            return (khuon, ds);
        }

        private static bool KetThuc(string t) => t.EndsWith(".", StringComparison.Ordinal) || t.EndsWith(";", StringComparison.Ordinal) || t.EndsWith(":", StringComparison.Ordinal);

        private static string Khoa(string khuon) => Regex.Replace(khuon.Normalize(NormalizationForm.FormC).ToLowerInvariant(), @"\s+", " ").Trim().TrimEnd('.', ':', ';', ',').Trim();

        // ───────────────────────────── dịch ─────────────────────────────

        /// <summary>Có chữ cần dịch hay không (chuỗi chỉ gồm số, mã hiệu, viết tắt thì không).</summary>
        public static bool CanDich(string? s) => !string.IsNullOrWhiteSpace(s) && TachKhuon(s!).Khuon.Split(' ').Any(t => !DonVi.Contains(t.Trim('(', ')', ',', '.', ';', ':')) && Regex.IsMatch(t, @"\p{L}{2}"));

        /// <summary>Bản dịch của <paramref name="s"/>; null khi không có gì để dịch hoặc từ điển chưa có.</summary>
        public string? Dich(string? s, NgonNguDich n)
        {
            if (n == NgonNguDich.Khong || !CanDich(s)) return null;
            lock (_khoa)
            {
                if (_nho.TryGetValue((s!, n), out var co)) return co;
                return _nho[(s!, n)] = DichCau(s!.Trim(), (int)n - 1, 0) is { } d && d != s!.Trim() ? d : null;
            }
        }

        private static readonly string[] DauTach = { "\n", ". ", "; ", " – ", " → ", ": ", ", ", " / ", " + ", " - " };

        private string? DichCau(string s, int n, int sau)
        {
            if (s.Length == 0) return "";
            if (!CanDich(s)) return s;
            if (sau > 12) return null;
            var (khuon, ma) = TachKhuon(s);
            string khoa = Khoa(khuon);
            // Dấu câu cuối tách riêng, ghép lại sau.
            string duoi = Regex.Match(khuon, @"[.:;,\s]*$").Value.Trim();
            if (_muc.TryGetValue(khoa, out var d) && d[n] != "") return NoiDuoi(Ghep(d[n], ma, s, n), DuoiCau(duoi, n));
            foreach (var (mau, dich, _) in _mau)
            {
                if (dich[n] == "") continue;
                // So khuôn trên chữ thường, lấy lại chữ gốc theo cùng vị trí.
                string gocKhuon = khuon.TrimEnd('.', ':', ';', ',', ' ');
                var m = mau.Match(gocKhuon.Normalize(NormalizationForm.FormC).ToLowerInvariant());
                if (!m.Success) continue;
                int dem = 0;
                var viTri = new List<int>();
                for (int i = 0; i < gocKhuon.Length; i++) if (gocKhuon[i] == '#') viTri.Add(i);
                string Khoi(Group g)
                {
                    string doan = gocKhuon.Substring(g.Index, g.Length); int k = viTri.Count(v => v < g.Index);
                    return Regex.Replace(doan, "#", _ => ma[k++]);
                }
                var trong = new HashSet<int>();
                var gt = new Dictionary<int, string>();
                for (int g = 1; g <= 9; g++)
                {
                    var gr = m.Groups["g" + g];
                    if (!gr.Success) continue;
                    for (int i = 0; i < viTri.Count; i++) if (viTri[i] >= gr.Index && viTri[i] < gr.Index + gr.Length) trong.Add(i);
                    string goc = Khoi(gr);
                    gt[g] = DichCau(goc, n, sau + 1) ?? goc;
                }
                var maNgoai = ma.Where((_, i) => !trong.Contains(i)).ToList();
                _ = dem;
                return NoiDuoi(Regex.Replace(Ghep(dich[n], maNgoai, s, n), @"\{(\d)\}", x => gt.TryGetValue(x.Groups[1].Value[0] - '0', out var v) ? v : ""), DuoiCau(duoi, n));
            }
            // Gạch đầu dòng, số thứ tự, bóng ghi chú.
            var dau = Regex.Match(s, @"^(?:[-–•*]\s+|\(?\d+(?:\.\d+)*[.)]\s+|\(\d+\)\s*)");
            if (dau.Success && dau.Length < s.Length) { var con = DichCau(s.Substring(dau.Length), n, sau + 1); if (con != null) return dau.Value + con; }
            // Tách theo dấu câu, chỉ ở ngoài ngoặc.
            foreach (var t in DauTach)
            {
                var phan = Tach(s, t);
                if (phan.Count < 2) continue;
                var kq = new List<string>();
                foreach (var p in phan) { var x = DichCau(p, n, sau + 1); if (x == null) { kq.Clear(); break; } kq.Add(x); }
                if (kq.Count > 0) return string.Join(DauCau(t, n), kq);
            }
            // "X (Y) Z"
            var ng = Regex.Match(s, @"^(.*?)\s*\(((?:[^()]|\([^()]*\))*)\)(.*)$", RegexOptions.Singleline);
            if (ng.Success && (ng.Groups[1].Length > 0 || ng.Groups[3].Length > 0 || CanDich(ng.Groups[2].Value)))
            {
                string? a = DichCau(ng.Groups[1].Value.Trim(), n, sau + 1), b = DichCau(ng.Groups[2].Value.Trim(), n, sau + 1), c = DichCau(ng.Groups[3].Value.Trim(), n, sau + 1);
                if (a != null && b != null && c != null) return (a + (a == "" ? "" : " ") + "(" + b + ")" + (c == "" || ",.;:".IndexOf(c[0]) >= 0 ? "" : " ") + c).Trim();
            }
            // Chữ xen mã hiệu: "Cánh 300x12 bụng 8" → dịch từng cụm chữ, giữ mã đúng chỗ.
            if (khuon.IndexOf('#') >= 0)
            {
                var sb = new StringBuilder(); int k = 0; bool duoc = true, coTach = false;
                foreach (var p in Regex.Split(khuon, "(#)"))
                {
                    if (p == "#") { sb.Append(ma[k++]); coTach = true; continue; }
                    var c = p.Trim();
                    if (c == "" || !Regex.IsMatch(c, @"\p{L}{2}")) { sb.Append(p); continue; }
                    if (c == s) { duoc = false; break; }
                    var x = DichCau(c, n, sau + 1);
                    if (x == null) { duoc = false; break; }
                    sb.Append(p.StartsWith(" ", StringComparison.Ordinal) ? " " : "").Append(x).Append(p.EndsWith(" ", StringComparison.Ordinal) ? " " : "");
                }
                if (duoc && coTach) return sb.ToString().Trim();
            }
            return null;
        }

        private static List<string> Tach(string s, string dau)
        {
            var kq = new List<string>(); int ngoac = 0, tu = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(' || s[i] == '[') ngoac++;
                else if (s[i] == ')' || s[i] == ']') ngoac = Math.Max(0, ngoac - 1);
                else if (ngoac == 0 && string.CompareOrdinal(s, i, dau, 0, dau.Length) == 0 && i > tu)
                {
                    kq.Add(s.Substring(tu, i - tu).Trim()); i += dau.Length - 1; tu = i + 1;
                }
            }
            kq.Add(s.Substring(tu).Trim());
            return kq.Where((x, i) => x != "" || i < kq.Count - 1).ToList();
        }

        private static string DauCau(string t, int n) => n != 0 ? t : t switch { ". " => "。", "; " => "；", ": " => "：", ", " => "，", _ => t };
        /// <summary>Bản dịch soạn cả câu có thể đã có sẵn dấu cuối: không ghi hai lần.</summary>
        private static string NoiDuoi(string s, string duoi) => duoi != "" && s.EndsWith(duoi, StringComparison.Ordinal) ? s : s + duoi;
        private static string DuoiCau(string d, int n) => n != 0 ? d : d switch { "." => "。", ";" => "；", ":" => "：", "," => "，", _ => d };

        /// <summary>Điền mã vào bản dịch, chỉnh hoa thường theo câu gốc.</summary>
        private static string Ghep(string dich, List<string> ma, string goc, int n)
        {
            if (n == 1)
            {
                var chu = goc.Where(char.IsLetter).ToList();
                var cuThe = Regex.Replace(TachKhuon(goc).Khuon, @"[^\p{L}]", "");
                if (cuThe.Length > 1 && cuThe.All(c => !char.IsLower(c))) dich = Regex.Replace(dich, @"\{\d\}|[^{]+", x => x.Value.StartsWith("{", StringComparison.Ordinal) ? x.Value : x.Value.ToUpperInvariant());
                else
                {
                    int i = 0; while (i < goc.Length && !char.IsLetter(goc[i])) i++;
                    if (i < goc.Length && char.IsLower(goc[i]) && dich.Length > 1 && char.IsUpper(dich[0]) && !char.IsUpper(dich[1])) dich = char.ToLowerInvariant(dich[0]) + dich.Substring(1);
                    else if (i == 0 && goc.Length > 0 && char.IsUpper(goc[0]) && dich.Length > 1 && char.IsLower(dich[0]) && char.IsLower(dich[1])) dich = char.ToUpperInvariant(dich[0]) + dich.Substring(1);
                }
            }
            int k = 0;
            return Regex.Replace(dich, @"#(\d)?", x =>
            {
                int i = x.Groups[1].Success ? x.Groups[1].Value[0] - '1' : k++;
                return i >= 0 && i < ma.Count ? ma[i] : "";
            });
        }

        /// <summary>Khuôn chưa có trong từ điển, để soạn bổ sung.</summary>
        public static string KhuonTra(string s) => Khoa(TachKhuon(s).Khuon);

        /// <summary>Phần nhỏ nhất còn thiếu của một câu chưa dịch được.</summary>
        public IEnumerable<string> ConThieu(string s, NgonNguDich n)
        {
            if (Dich(s, n) != null || !CanDich(s)) yield break;
            foreach (var t in DauTach)
            {
                var phan = Tach(s.Trim(), t);
                if (phan.Count < 2) continue;
                foreach (var p in phan) foreach (var x in ConThieu(p, n)) yield return x;
                yield break;
            }
            yield return s.Trim();
        }
    }
}
