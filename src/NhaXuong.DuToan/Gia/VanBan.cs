using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Chuẩn hoá chữ tiếng Việt, số kiểu Việt Nam và đơn vị tính để so khớp.</summary>
    public static class VanBan
    {
        /// <summary>Bỏ dấu tiếng Việt, đổi đ → d, chữ thường.</summary>
        public static string BoDau(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var d = s!.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (var c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(c switch { 'đ' => 'd', 'Đ' => 'd', _ => char.ToLowerInvariant(c) });
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static readonly Regex RxSoThapPhan = new Regex(@"(?<=\d),(?=\d)", RegexOptions.Compiled);
        private static readonly Regex RxNhanKichThuoc = new Regex(@"(?<=\d)\s*[x×\*]\s*(?=\d)", RegexOptions.Compiled);
        private static readonly Regex RxPhi = new Regex(@"(?:\bphi|ø|φ|Ø)\s*(?=\d)", RegexOptions.Compiled);
        private static readonly Regex RxTienToSo = new Regex(@"\b(pcb|pc|cb|d|m|mac|b|sd|gr|c|z|i|h|u|v|l)\s+(?=\d)", RegexOptions.Compiled);
        private static readonly Regex RxSoKhong = new Regex(@"(\d+\.\d*?)0+\b", RegexOptions.Compiled);
        private static readonly Regex RxKhongChu = new Regex(@"[^a-z0-9\.\-/ ]+", RegexOptions.Compiled);
        private static readonly Regex RxCach = new Regex(@"\s+", RegexOptions.Compiled);

        /// <summary>
        /// Chuẩn hoá để so khớp: bỏ dấu, "0,45" → "0.45", "1 x 2" → "1x2", "Ø 10"/"phi10" → "d10", "PCB 40" → "pcb40",
        /// "0.40" → "0.4", bỏ ký tự đặc biệt, gộp khoảng trắng.
        /// </summary>
        public static string ChuanHoa(string? s)
        {
            var t = BoDau(s);
            if (t.Length == 0) return "";
            t = t.Replace('–', '-').Replace('—', '-');
            t = RxSoThapPhan.Replace(t, ".");
            t = RxNhanKichThuoc.Replace(t, "x");
            t = RxPhi.Replace(t, "d");
            t = RxTienToSo.Replace(t, "$1");
            t = RxSoKhong.Replace(t, m => m.Groups[1].Value.TrimEnd('.'));
            t = RxKhongChu.Replace(t, " ");
            t = t.Replace(" - ", " ").Replace(" / ", " ");
            t = RxCach.Replace(t, " ").Trim(' ', '-', '.', '/');
            return t;
        }

        /// <summary>Có cụm từ (đã chuẩn hoá) nằm trọn trong chuỗi đã chuẩn hoá, tính theo ranh giới từ.</summary>
        public static bool CoCum(string chuoiChuanHoa, string cum)
        {
            if (cum.Length == 0) return false;
            int i = 0;
            while ((i = chuoiChuanHoa.IndexOf(cum, i, StringComparison.Ordinal)) >= 0)
            {
                bool dau = i == 0 || !char.IsLetterOrDigit(chuoiChuanHoa[i - 1]);
                int j = i + cum.Length;
                bool cuoi = j >= chuoiChuanHoa.Length || !char.IsLetterOrDigit(chuoiChuanHoa[j]);
                if (dau && cuoi) return true;
                i++;
            }
            return false;
        }

        /// <summary>Hệ số Dice trên bộ ba ký tự (0..1), dùng cho so khớp gần đúng.</summary>
        public static double DoGiong(string a, string b)
        {
            if (a.Length == 0 || b.Length == 0) return 0;
            var ta = BoBa(a); var tb = BoBa(b);
            int chung = 0;
            var dem = new Dictionary<string, int>();
            foreach (var x in tb) dem[x] = dem.TryGetValue(x, out var n) ? n + 1 : 1;
            foreach (var x in ta) if (dem.TryGetValue(x, out var n) && n > 0) { chung++; dem[x] = n - 1; }
            return 2.0 * chung / (ta.Count + tb.Count);
        }

        private static List<string> BoBa(string s)
        {
            var p = "  " + s + " ";
            var r = new List<string>(p.Length);
            for (int i = 0; i + 3 <= p.Length; i++) r.Add(p.Substring(i, 3));
            return r;
        }

        /// <summary>Tỷ lệ từ của chuỗi ngắn có mặt trong chuỗi dài (0..1).</summary>
        public static double TyLeTuChung(string a, string b)
        {
            var wa = a.Split(' ').Where(w => w.Length > 0).Distinct().ToList();
            var wb = new HashSet<string>(b.Split(' '));
            if (wa.Count == 0) return 0;
            return wa.Count(wb.Contains) / (double)wa.Count;
        }

        /// <summary>
        /// Đọc số kiểu Việt Nam hoặc quốc tế: "1.234.567", "1,234,567", "12.500,5", "125,5", "1 234 567".
        /// Trả null nếu không phải số (ví dụ "Liên hệ", "-").
        /// </summary>
        public static double? DocSo(object? o)
        {
            switch (o)
            {
                case null: return null;
                case double d: return d;
                case float f: return f;
                case int i: return i;
                case long l: return l;
                case decimal m: return (double)m;
            }
            var s = o.ToString()!.Trim();
            s = s.Replace(" ", "").Replace(" ", "").Replace("đ", "").Replace("Đ", "").Replace("VNĐ", "").Replace("vnđ", "");
            if (s.Length == 0 || !char.IsDigit(s[0]) && !(s.Length > 1 && s[0] == '-' && char.IsDigit(s[1]))) return null;
            int cham = s.Count(c => c == '.'), phay = s.Count(c => c == ',');
            if (cham > 0 && phay > 0)
            {
                // Dấu xuất hiện sau cùng là dấu thập phân.
                if (s.LastIndexOf(',') > s.LastIndexOf('.')) s = s.Replace(".", "").Replace(',', '.');
                else s = s.Replace(",", "");
            }
            else if (cham > 0) s = LaPhanNghin(s, '.') ? s.Replace(".", "") : s;
            else if (phay > 0) s = LaPhanNghin(s, ',') ? s.Replace(",", "") : s.Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
        }

        private static bool LaPhanNghin(string s, char dau)
        {
            var p = s.Split(dau);
            if (p.Length > 2) return true;
            return p[1].Length == 3 && p[0].Length >= 1 && p[0].Length <= 3 && p[0] != "0";
        }

        private static readonly (string[] Mau, string Chuan)[] BangDonVi =
        {
            (new[] { "m3", "m³", "m 3", "khoi", "met khoi" }, "m3"),
            (new[] { "m2", "m²", "m 2", "met vuong" }, "m2"),
            (new[] { "md", "m dai", "met dai", "m", "met" }, "m"),
            (new[] { "kg", "kilogam", "kilogram", "kí", "ki" }, "kg"),
            (new[] { "tan", "t" }, "tấn"),
            (new[] { "1000 vien", "1000vien", "nghin vien", "ngan vien" }, "1000 viên"),
            (new[] { "vien" }, "viên"),
            (new[] { "cai", "chiec" }, "cái"),
            (new[] { "bo" }, "bộ"),
            (new[] { "lit", "l" }, "lít"),
            (new[] { "thung" }, "thùng"),
            (new[] { "bao" }, "bao"),
            (new[] { "cuon" }, "cuộn"),
            (new[] { "tam" }, "tấm"),
            (new[] { "cay" }, "cây"),
            (new[] { "hop" }, "hộp"),
            (new[] { "lon" }, "lon"),
            (new[] { "kw" }, "kW"),
        };

        /// <summary>Chuẩn hoá đơn vị tính: "M3", "m³", "khối" → "m3"; "Tấn" → "tấn"; "1.000 viên" → "1000 viên".</summary>
        public static string ChuanHoaDonVi(string? dv)
        {
            var t = BoDau(dv).Replace(".", "").Replace(",", "").Trim();
            t = RxCach.Replace(t, " ").Trim('/', ' ', '(', ')');
            if (t.StartsWith("dong/") || t.StartsWith("d/")) t = t.Substring(t.IndexOf('/') + 1).Trim();
            foreach (var (mau, chuan) in BangDonVi)
                if (mau.Contains(t)) return chuan;
            return dv?.Trim() ?? "";
        }

        /// <summary>Hệ số nhân với giá theo đơn vị <paramref name="tu"/> để ra giá theo đơn vị <paramref name="den"/>; null nếu không quy đổi được.</summary>
        public static double? HeSoQuyDoiGia(string tu, string den)
        {
            if (tu == den) return 1;
            return (tu, den) switch
            {
                ("tấn", "kg") => 0.001,
                ("kg", "tấn") => 1000,
                ("1000 viên", "viên") => 0.001,
                ("viên", "1000 viên") => 1000,
                _ => null,
            };
        }

        /// <summary>Tạo tên tệp an toàn không dấu: "Bắc Ninh" → "bac-ninh".</summary>
        public static string Slug(string s)
        {
            var t = Regex.Replace(BoDau(s), @"[^a-z0-9]+", "-").Trim('-');
            return t.Length == 0 ? "khong-ten" : t;
        }

        /// <summary>Gộp khoảng trắng, bỏ xuống dòng trong ô Excel.</summary>
        public static string GonO(object? o) => o == null ? "" : RxCach.Replace(o.ToString()!, " ").Trim();
    }
}
