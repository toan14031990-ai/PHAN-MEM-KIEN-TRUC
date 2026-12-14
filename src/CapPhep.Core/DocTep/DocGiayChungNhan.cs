using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CapPhep.Core.MoHinh;

namespace CapPhep.Core.DocTep
{
    /// <summary>Kết quả đọc Giấy chứng nhận đăng ký đầu tư: hồ sơ đã điền + những trường chưa đọc được.</summary>
    public sealed class KetQuaDocGcn
    {
        public HoSoDuAn HoSo { get; set; } = new HoSoDuAn();
        public List<string> DaDoc { get; set; } = new List<string>();
        public List<string> ChuaDoc { get; set; } = new List<string>();
    }

    /// <summary>
    /// Trích thông tin từ chữ của Giấy chứng nhận đăng ký đầu tư (chữ lấy từ Word, PDF có lớp chữ, hoặc OCR bản scan).
    /// Dựa trên bố cục mẫu theo TT 03/2021/TT-BKHĐT (sửa bởi TT 25/2023): Mã số dự án; Nhà đầu tư; Điều 1: 1. Tên dự án; 2. Mục tiêu (bảng mã VSIC);
    /// 3. Quy mô; 4. Địa điểm; 5. Diện tích đất; 6. Tổng vốn đầu tư.
    /// </summary>
    public static class DocGiayChungNhan
    {
        private static readonly RegexOptions Op = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

        public static KetQuaDocGcn Doc(string vanBan)
        {
            var kq = new KetQuaDocGcn();
            var hs = kq.HoSo;
            string t = ChuanHoa(vanBan);
            // Bản bỏ dấu, chữ thường, cùng độ dài với t: tìm nhãn trên f (chịu được OCR sai/mất dấu), cắt giá trị từ t (giữ dấu).
            string f = BoDau(t);

            hs.MaSoDuAn = Regex.Replace(Lay(t, f, @"ma so du an\s*[:;]?\s*([0-9 ]{6,})") ?? "", @"\s", "");
            hs.NhaDauTu = Gon(Lay(t, f, @"(?:^|\n)[^a-z0-9\n]{0,3}nha dau tu\s*[:;]\s*([^\n]+(?:\n(?!\s*(giay|loai hinh|dia chi|ma so))[^\n:]{0,60})?)") ?? "");
            hs.TenDuAn = Gon(Lay(t, f, @"ten du an(?: dau tu)?\s*[:;]\s*([^\n]+(?:\n(?!\s*\d\s*[\.\)]|\s*stt|\s*2\.|\s*ma ?nganh)[^\n]{0,60})?)") ?? "");
            hs.TenDuAn = Regex.Replace(hs.TenDuAn, @"\s*M[ãa] ?ng[àa]nh.*$", "", Op).Trim();
            hs.DiaDiem = Gon(Lay(t, f, @"dia diem thuc hien du an\s*[:;]\s*(.+?)(?=\n\s*\d\s*\.|\n\s*\(|$)", RegexOptions.Singleline) ?? "").TrimEnd('.', '-', '—', ' ');

            // Mục tiêu: các dòng có mã VSIC 4 chữ số trong phần "Mục tiêu".
            int iMt = Tim(f, @"muc tieu");
            int iQm = Tim(f, @"quy mo (cua )?du an", iMt < 0 ? 0 : iMt);
            if (iMt >= 0)
            {
                int het = iQm > iMt ? iQm : Math.Min(t.Length, iMt + 3000);
                hs.MucTieu = DocMucTieu(t.Substring(iMt, het - iMt));
            }
            if (iQm >= 0)
            {
                int het = Tim(f, @"\n\s*4\s*\.\s*dia diem", iQm);
                var qm = t.Substring(iQm, (het > iQm ? het : Math.Min(t.Length, iQm + 800)) - iQm);
                hs.QuyMo = Gon(Regex.Replace(qm, @"^[^:]*:\s*", ""));
            }

            // Diện tích đất hoặc nhà xưởng thuê.
            var dt = Regex.Match(f, @"dien tich (dat[^:\n]*|nha xuong thue[^:\n]*|mat dat[^:\n]*|san xuat thue[^:\n]*)\s*[:;]\s*([0-9][0-9\.\, ]*)\s*m", Op);
            if (dt.Success)
            {
                hs.DienTichDat = DocSo(dt.Groups[2].Value);
                if (dt.Groups[1].Value.Contains("thue"))
                {
                    hs.ThueNhaXuongCoSan = true;
                    kq.DaDoc.Add("Thuê nhà xưởng có sẵn");
                }
            }
            if (Regex.IsMatch(f, @"thue (lai )?nha xuong")) hs.ThueNhaXuongCoSan = true;

            // Tổng vốn đầu tư (VNĐ).
            var von = Regex.Match(f, @"tong von dau tu[^:\n]*[:;]\s*([0-9][0-9\.\, ]{4,})", Op);
            if (von.Success) hs.TongVonDauTu = DocSo(von.Groups[1].Value);

            // Khu vực.
            string dd = BoDau(hs.DiaDiem);
            var khu = PhanKhu(dd.Length > 0 ? dd : f.Substring(0, Math.Min(f.Length, 4000)), hs.DiaDiem);
            if (khu != null) { hs.KhuVuc = khu.Value.khu; hs.TenKhu = khu.Value.ten; }
            else kq.ChuaDoc.Add("Khu vực (KCN, cụm công nghiệp, đô thị…) – cần chọn");

            Ghi(kq, "Mã số dự án", hs.MaSoDuAn);
            Ghi(kq, "Nhà đầu tư", hs.NhaDauTu);
            Ghi(kq, "Tên dự án", hs.TenDuAn);
            Ghi(kq, "Địa điểm", hs.DiaDiem);
            Ghi(kq, "Mục tiêu (mã VSIC)", hs.MucTieu.Count > 0 ? string.Join(", ", hs.MucTieu.Select(m => m.MaVSIC)) : "");
            Ghi(kq, "Quy mô", hs.QuyMo);
            Ghi(kq, "Diện tích đất", hs.DienTichDat > 0 ? hs.DienTichDat.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN")) + " m²" : "");
            Ghi(kq, "Tổng vốn đầu tư", hs.TongVonDauTu > 0 ? hs.TongVonDauTu.ToString("#,##0", CultureInfo.GetCultureInfo("vi-VN")) + " đồng" : "");
            return kq;
        }

        private static string Gon(string s) => Regex.Replace(s, @"\s+", " ").Trim().Trim('|', '!', '¡', ' ');

        private static (KhuVuc khu, string ten)? PhanKhu(string f, string goc)
        {
            (string mau, KhuVuc k)[] ds =
            {
                ("khu che xuat", KhuVuc.KhuCheXuat),
                ("khu cong nghe cao", KhuVuc.KhuCongNgheCao),
                ("khu cong nghiep", KhuVuc.KhuCongNghiep),
                ("kcn", KhuVuc.KhuCongNghiep),
                ("cum cong nghiep", KhuVuc.CumCongNghiep),
                ("ccn", KhuVuc.CumCongNghiep),
                ("khu kinh te", KhuVuc.KhuKinhTe),
            };
            foreach (var (mau, k) in ds)
            {
                var m = Regex.Match(f, @"\b" + mau + @"\b[^,;\n]*");
                if (!m.Success) continue;
                string ten = goc.Length >= m.Index + m.Length ? goc.Substring(m.Index, m.Length) : m.Value;
                return (k, CultureInfo.GetCultureInfo("vi-VN").TextInfo.ToTitleCase(ten.Trim().ToLowerInvariant()));
            }
            if (Regex.IsMatch(f, @"\b(phuong|thanh pho|thi xa|quan)\b")) return (KhuVuc.DoThi, "");
            return null;
        }

        private static List<MucTieu> DocMucTieu(string doan)
        {
            var ds = new List<MucTieu>();
            var cho = new StringBuilder();
            bool trongNgoac = false;
            foreach (var raw in doan.Split('\n'))
            {
                var d = raw.Trim().Trim('|', '!', '¡', ' ');
                if (d.Length == 0) continue;
                var fd = BoDau(d);
                // Ghi chú trong ngoặc sau bảng (có thể nhiều dòng): bỏ qua.
                if (trongNgoac) { if (d.Contains(")")) trongNgoac = false; continue; }
                if (d.StartsWith("(")) { trongNgoac = !d.Contains(")"); continue; }
                if (Regex.IsMatch(d, @"^\d+\s*\.\s*$")) continue;   // "3." còn sót của mục kế tiếp
                if (Regex.IsMatch(fd, @"ma ?nganh|vsic|cpc|muc tieu|\bstt\b") && !Regex.IsMatch(d, @"\b\d{4}\b")) { cho.Clear(); continue; }
                var m = Regex.Match(d, @"(?<![\d\.])(\d{4})(?![\d\.])");
                if (m.Success && !Regex.IsMatch(d, @"\d{4}/|/\d{4}|n[ăa]m \d{4}", Op))
                {
                    var nd = (cho + " " + d.Substring(0, m.Index)).Trim();
                    var sau = d.Substring(m.Index + m.Length).Trim();
                    if (Regex.IsMatch(sau, @"\p{Ll}")) nd = nd + " " + sau;
                    ds.Add(new MucTieu { NoiDung = DonMucTieu(nd), MaVSIC = m.Groups[1].Value });
                    cho.Clear();
                }
                else if (!Regex.IsMatch(d, @"^\d+\s*\.\s"))
                {
                    // Ô bảng xuống dòng: dòng không mở đầu bằng số thứ tự ngay sau dòng có mã là phần đuôi của mục tiêu trước.
                    if (cho.Length == 0 && ds.Count > 0 && !Regex.IsMatch(d, @"^\d{1,2}\s*[\s\|]\s*\S"))
                        ds[ds.Count - 1].NoiDung = DonMucTieu(ds[ds.Count - 1].NoiDung + " " + d);
                    else
                        cho.Append(' ').Append(d);
                }
            }
            return ds;
        }

        private static string DonMucTieu(string nd)
        {
            nd = Regex.Replace(nd, @"\s+", " ").Trim();
            nd = Regex.Replace(nd, @"^([^\p{Ll}\s]{1,3}\s+)+(?=\p{Lu}\p{Ll})", "");   // rác OCR đầu ô: "? AA . Sản xuất"
            nd = Regex.Replace(nd, @"^(\S{1,2}\s*\|\s*)+", "");            // rác OCR đầu ô: "Ì |", "1 |"
            nd = Regex.Replace(nd, @"^\d{1,2}\s*\|?\s*", "");
            nd = Regex.Replace(nd, @"\s\d{1,2}\s(?=\p{Ll})", " ");        // số thứ tự bị OCR chèn giữa câu
            nd = Regex.Replace(nd, @"\s+\d+\s*\.?$", "");                 // "… 3." cuối đoạn
            nd = Regex.Replace(nd, @"\s+[\p{Lu}\W]{1,3}$", "");            // rác OCR ngắn cuối dòng: "SE", "XI", "—"
            return nd.Trim(' ', '|', '-');
        }

        /// <summary>Đọc số kiểu Việt Nam: "90.000.000.000" hoặc "10.336,4" hoặc "12.204".</summary>
        public static double DocSo(string s)
        {
            s = Regex.Replace(s, @"\s", "");
            s = s.TrimEnd('.', ',');
            if (Regex.IsMatch(s, @"^\d{1,3}(\.\d{3})+(,\d+)?$")) s = s.Replace(".", "").Replace(',', '.');
            else if (Regex.IsMatch(s, @"^\d{1,3}(,\d{3})+(\.\d+)?$")) s = s.Replace(",", "");
            else s = s.Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;
        }

        private static void Ghi(KetQuaDocGcn kq, string ten, string gt)
        {
            if (string.IsNullOrWhiteSpace(gt)) kq.ChuaDoc.Add(ten);
            else kq.DaDoc.Add($"{ten}: {gt}");
        }

        /// <summary>Tìm mẫu trên bản bỏ dấu <paramref name="f"/>, trả về đoạn tương ứng trong bản gốc <paramref name="t"/>.</summary>
        private static string? Lay(string t, string f, string mau, RegexOptions them = RegexOptions.None)
        {
            var m = Regex.Match(f, mau, Op | them);
            return m.Success ? t.Substring(m.Groups[1].Index, m.Groups[1].Length).Trim() : null;
        }

        /// <summary>Bỏ dấu tiếng Việt từng ký tự, chữ thường, giữ nguyên độ dài (đ → d).</summary>
        public static string BoDau(string s)
        {
            var c = new char[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                char x = char.ToLowerInvariant(s[i]);
                if (x == 'đ' || x == 'ð') { c[i] = 'd'; continue; }
                if (x < 128) { c[i] = x; continue; }
                var d = x.ToString().Normalize(NormalizationForm.FormD);
                c[i] = d.Length > 0 && d[0] < 128 ? d[0] : x;
            }
            return new string(c);
        }

        private static int Tim(string t, string mau, int tu = 0)
        {
            if (tu < 0) tu = 0;
            var m = new Regex(mau, Op).Match(t, tu);
            return m.Success ? m.Index : -1;
        }

        /// <summary>Chuẩn hóa Unicode (NFC), khoảng trắng, dấu gạch đầu dòng từ OCR.</summary>
        public static string ChuanHoa(string s)
        {
            s = s.Normalize(NormalizationForm.FormC).Replace("\r\n", "\n").Replace('\r', '\n').Replace(' ', ' ');
            s = Regex.Replace(s, @"[ \t]+", " ");
            return s;
        }
    }
}
