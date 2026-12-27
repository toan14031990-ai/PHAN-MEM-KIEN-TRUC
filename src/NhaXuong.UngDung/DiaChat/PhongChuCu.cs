using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace NhaXuong.UngDung.DiaChat
{
    /// <summary>Đổi chữ gõ bằng phông cũ TCVN3 (.VnTime…) và VNI (VNI-Times…) sang Unicode. Báo cáo khảo sát đời cũ còn dùng nhiều.</summary>
    public static class PhongChuCu
    {
        public enum Bang { Unicode, Tcvn3, Vni }

        private const string T3 = "µ¸¶·¹¨»¾¼½Æ©ÇÊÈÉË®ÌÐÎÏÑªÒÕÓÔÖ×ÝØÜÞßãáâä«åèæçé¬êíëìîïóñòô\u00ADõøö÷ùúýûüþ¡¢£¤¥¦§";
        private const string U3 = "àáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵĂÂÊÔƠƯĐ";
        private static readonly Dictionary<char, char> Tcvn3 = T3.Zip(U3, (a, b) => (a, b)).ToDictionary(x => x.a, x => x.b);
        // Chỉ có trong chữ TCVN3, gần như không gặp trong tiếng Việt Unicode.
        private const string DauHieuT3 = "®¸µμ·¶¹¨»¾¼½Æ©ÇË¬«ªÖ×ØÞß÷þ¤§";

        private static readonly Dictionary<string, char> Vni = DungVni();

        private static Dictionary<string, char> DungVni()
        {
            var d = new Dictionary<string, char>();
            void Them(string goc, string dau, string chu)
            {
                for (int i = 0; i < dau.Length; i++) { d[goc + dau[i]] = chu[i]; d[goc.ToUpperInvariant() + char.ToUpperInvariant(dau[i])] = char.ToUpperInvariant(chu[i]); }
            }
            Them("a", "ùøûõïâáàåãäêéèúüë", "áàảãạâấầẩẫậăắằẳẵặ");
            Them("e", "ùøûõïâáàåãä", "éèẻẽẹêếềểễệ");
            Them("o", "ùøûõïâáàåãä", "óòỏõọôốồổỗộ");
            Them("u", "ùøûõï", "úùủũụ");
            Them("y", "ùøûõ", "ýỳỷỹ");
            Them("ô", "ùøûõï", "ớờởỡợ");
            Them("ö", "ùøûõï", "ứừửữự");
            foreach (var (a, b) in new[] { ('ô', 'ơ'), ('ö', 'ư'), ('ñ', 'đ'), ('æ', 'ỉ'), ('ó', 'ĩ'), ('ò', 'ị'), ('î', 'ỵ') }) { d[a.ToString()] = b; d[char.ToUpperInvariant(a).ToString()] = char.ToUpperInvariant(b); }
            return d;
        }

        public static Bang TheoTenPhong(string? ten)
        {
            if (string.IsNullOrEmpty(ten)) return Bang.Unicode;
            int c = ten!.IndexOf('+'); if (c == 6) ten = ten.Substring(7); // tiền tố phông nhúng một phần của PDF
            string t = ten.TrimStart('.', ' ').ToLowerInvariant();
            if (t.StartsWith("vni")) return Bang.Vni;
            return t.StartsWith("vn") && !t.StartsWith("vna") && ten.IndexOf("Vn", System.StringComparison.Ordinal) is 0 or 1 ? Bang.Tcvn3 : Bang.Unicode;
        }

        /// <summary>Đoán bảng mã của cả văn bản khi tên phông không cho biết.</summary>
        public static Bang Doan(string s)
        {
            int uni = s.Count(c => c is >= '\u1EA0' and <= '\u1EF9' or 'đ' or 'Đ' or 'ơ' or 'ư' or 'ă' or 'Ơ' or 'Ư' or 'Ă');
            int t3 = s.Count(c => DauHieuT3.IndexOf(c) >= 0);
            if (t3 >= 8 && t3 > 3 * uni) return Bang.Tcvn3;
            int vni = 0;
            for (int i = 1; i < s.Length; i++) if ("aeouyôöAEOUYÔÖ".IndexOf(s[i - 1]) >= 0 && "ùøûõïåäëüñ".IndexOf(char.ToLowerInvariant(s[i])) >= 0) vni++;
            return vni >= 8 && vni > 3 * uni ? Bang.Vni : Bang.Unicode;
        }

        public static string Doi(string s, Bang b)
        {
            if (b == Bang.Unicode) return s.Normalize(NormalizationForm.FormC);
            var r = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (b == Bang.Tcvn3)
                {
                    if (c == '\u03BC') c = 'µ';
                    // Chữ "ư" (0xAD) hay bị tệp PDF ghi thành dấu trừ hoặc gạch nối.
                    if (c is '\u2212' or '-' && i > 0 && LaChu(s[i - 1]) && (i + 1 >= s.Length || !char.IsDigit(s[i + 1]))
                        || c is '\u2212' or '-' && i + 1 < s.Length && LaChu(s[i + 1]) && (i == 0 || s[i - 1] == ' ') && !(i + 1 < s.Length && s[i + 1] == ' ') && Tcvn3.ContainsKey(s[i + 1])) c = '\u00AD';
                    r.Append(Tcvn3.TryGetValue(c, out var u) ? u : c);
                    continue;
                }
                if (i + 1 < s.Length && Vni.TryGetValue(s.Substring(i, 2), out var v2)) { r.Append(v2); i++; continue; }
                r.Append(Vni.TryGetValue(c.ToString(), out var v1) ? v1 : c);
            }
            return r.ToString().Normalize(NormalizationForm.FormC);
        }

        private static bool LaChu(char c) => char.IsLetter(c) || Tcvn3.ContainsKey(c);

        /// <summary>Chữ thường, bỏ dấu tiếng Việt, để so khớp từ khoá. Giữ nguyên số ký tự.</summary>
        public static string BoDau(string s)
        {
            var r = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (c is 'đ' or 'Đ') { r.Append('d'); continue; }
                char g = c;
                if (c > 127 && char.IsLetter(c))
                {
                    string f = c.ToString().Normalize(NormalizationForm.FormD);
                    if (f[0] < 128 && CharUnicodeInfo.GetUnicodeCategory(f[0]) != UnicodeCategory.NonSpacingMark) g = f[0];
                }
                r.Append(char.ToLowerInvariant(g));
            }
            return r.ToString();
        }
    }
}
