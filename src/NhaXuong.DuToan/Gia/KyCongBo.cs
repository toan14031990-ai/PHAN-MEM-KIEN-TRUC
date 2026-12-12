using System;
using System.Text.RegularExpressions;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Kỳ công bố giá: tháng, quý hoặc năm. Chuỗi mã sắp xếp được theo thời gian: "2026-10", "2026-Q3", "2026".</summary>
    public static class KyCongBo
    {
        private static readonly Regex RxThang = new Regex(@"^(?:t|thang)?\s*(\d{1,2})\s*[/\-\.]\s*(\d{4})$");
        private static readonly Regex RxNamThang = new Regex(@"^(\d{4})\s*-\s*(\d{1,2})$");
        private static readonly Regex RxQuy = new Regex(@"^(?:q|quy)\s*(\d|i{1,3}|iv)\s*[/\-\.]?\s*(\d{4})$");
        private static readonly Regex RxNamQuy = new Regex(@"^(\d{4})\s*-\s*q(\d)$");
        private static readonly Regex RxNam = new Regex(@"^(?:nam)?\s*(\d{4})$");

        /// <summary>Đọc kỳ người dùng gõ: "10/2026", "T10/2026", "Q3/2026", "quý III/2026", "2026-10", "2026". Ném ArgumentException nếu sai.</summary>
        public static string Doc(string s)
        {
            var t = VanBan.BoDau(s).Trim().Replace(" nam ", "/");
            Match m;
            if ((m = RxThang.Match(t)).Success) return Thang(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[1].Value), s);
            if ((m = RxNamThang.Match(t)).Success) return Thang(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), s);
            if ((m = RxQuy.Match(t)).Success) return Quy(int.Parse(m.Groups[2].Value), SoQuy(m.Groups[1].Value), s);
            if ((m = RxNamQuy.Match(t)).Success) return Quy(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), s);
            if ((m = RxNam.Match(t)).Success) return m.Groups[1].Value;
            throw new ArgumentException($"Không hiểu kỳ công bố '{s}'. Ví dụ hợp lệ: 10/2026, Q3/2026, quý III/2026, 2026.");
        }

        /// <summary>Tìm kỳ trong tiêu đề tệp công bố ("tháng 10 năm 2026", "quý III/2026"); null nếu không thấy.</summary>
        public static string? TimTrongVanBan(string vanBan)
        {
            var t = VanBan.BoDau(vanBan);
            var m = Regex.Match(t, @"thang[\s\-_]*(\d{1,2})[\s\-_]*(?:nam|/|-|_|\.)[\s\-_]*(\d{4})");
            if (m.Success) { try { return Thang(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[1].Value), vanBan); } catch (ArgumentException) { } }
            m = Regex.Match(t, @"quy[\s\-_]*(iv|i{1,3}|\d)[\s\-_]*(?:nam|/|-|_|\.)[\s\-_]*(\d{4})");
            if (m.Success) { try { return Quy(int.Parse(m.Groups[2].Value), SoQuy(m.Groups[1].Value), vanBan); } catch (ArgumentException) { } }
            return null;
        }

        /// <summary>Tên đọc được: "2026-10" → "tháng 10/2026", "2026-Q3" → "quý 3/2026".</summary>
        public static string TenDoc(string ky)
        {
            if (Regex.IsMatch(ky, @"^\d{4}-\d{2}$")) return $"tháng {int.Parse(ky.Substring(5))}/{ky.Substring(0, 4)}";
            if (Regex.IsMatch(ky, @"^\d{4}-Q\d$")) return $"quý {ky.Substring(6)}/{ky.Substring(0, 4)}";
            return "năm " + ky;
        }

        /// <summary>Khoá sắp xếp theo thời gian (tháng cuối của kỳ).</summary>
        public static int KhoaSapXep(string ky)
        {
            if (ky.Length < 4 || !int.TryParse(ky.Substring(0, 4), out var nam)) return 0;
            if (ky.Length == 7 && int.TryParse(ky.Substring(5), out var th)) return nam * 100 + th;
            if (ky.Length == 7 && ky[5] == 'Q') return nam * 100 + (ky[6] - '0') * 3;
            return nam * 100 + 12;
        }

        private static int SoQuy(string q) => q switch { "i" => 1, "ii" => 2, "iii" => 3, "iv" => 4, _ => int.Parse(q) };

        private static string Thang(int nam, int thang, string goc)
        {
            if (thang < 1 || thang > 12 || nam < 2000 || nam > 2100) throw new ArgumentException($"Kỳ '{goc}' không hợp lệ (tháng 1–12, năm 2000–2100).");
            return $"{nam:0000}-{thang:00}";
        }

        private static string Quy(int nam, int quy, string goc)
        {
            if (quy < 1 || quy > 4 || nam < 2000 || nam > 2100) throw new ArgumentException($"Kỳ '{goc}' không hợp lệ (quý 1–4).");
            return $"{nam:0000}-Q{quy}";
        }
    }
}
