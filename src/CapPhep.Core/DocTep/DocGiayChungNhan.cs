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

            hs.MaSoDuAn = Lay(t, @"M[ãa] s[ốo] d[ựu] [áa]n\s*[:：]?\s*([0-9 ]{6,})")?.Replace(" ", "") ?? "";
            hs.NhaDauTu = Lay(t, @"Nh[àa] đ[ầa]u t[ưu]\s*[:：]\s*([^\n]+(?:\n(?!\s*(Gi[ấa]y|Lo[ạa]i h[ìi]nh|Đ[ịi]a ch[ỉi]))[^\n:]{0,60})?)")?.Replace("\n", " ").Trim() ?? "";
            hs.TenDuAn = Lay(t, @"T[êe]n d[ựu] [áa]n(?: đ[ầa]u t[ưu])?\s*[:：]\s*([^\n]+(?:\n(?!\s*\d\s*[\.\)]|\s*Stt|\s*STT|\s*2\.)[^\n]{0,60})?)")?.Replace("\n", " ").Trim() ?? "";
            var diaDiem = Lay(t, @"Đ[ịi]a đi[ểe]m th[ựu]c hi[ệe]n d[ựu] [áa]n\s*[:：]\s*(.+?)(?=\n\s*\d\s*\.|\n\s*\(|$)", RegexOptions.Singleline);
            hs.DiaDiem = diaDiem == null ? "" : Regex.Replace(diaDiem, @"\s+", " ").Trim().TrimEnd('.');

            // Mục tiêu: các dòng có mã VSIC 4 chữ số trong phần "Mục tiêu".
            int iMt = Tim(t, @"M[ụu]c ti[êe]u");
            int iQm = Tim(t, @"Quy m[ôo] (c[ủu]a )?d[ựu] [áa]n", iMt < 0 ? 0 : iMt);
            if (iMt >= 0)
            {
                string doan = t.Substring(iMt, (iQm > iMt ? iQm : Math.Min(t.Length, iMt + 3000)) - iMt);
                hs.MucTieu = DocMucTieu(doan);
            }
            if (iQm >= 0)
            {
                int het = Tim(t, @"\n\s*4\s*\.\s*Đ[ịi]a đi[ểe]m", iQm);
                var qm = t.Substring(iQm, (het > iQm ? het : Math.Min(t.Length, iQm + 800)) - iQm);
                hs.QuyMo = Regex.Replace(Regex.Replace(qm, @"^Quy m[ôo][^:]*:\s*", "", Op), @"\s+", " ").Trim();
            }

            // Diện tích đất hoặc nhà xưởng thuê.
            var dt = Regex.Match(t, @"Di[ệe]n t[íi]ch (đ[ấa]t[^:\n]*|nh[àa] x[ưu][ởo]ng thu[êe][^:\n]*|m[ặa]t đ[ấa]t[^:\n]*)\s*[:：]\s*([0-9][0-9\.\,]*)\s*m", Op);
            if (dt.Success)
            {
                hs.DienTichDat = DocSo(dt.Groups[2].Value);
                if (dt.Groups[1].Value.IndexOf("thu", StringComparison.OrdinalIgnoreCase) >= 0 && dt.Groups[1].Value.IndexOf("x", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hs.ThueNhaXuongCoSan = true;
                    kq.DaDoc.Add("Thuê nhà xưởng có sẵn");
                }
            }
            if (Regex.IsMatch(t, @"thu[êe] (l[ạa]i )?nh[àa] x[ưu][ởo]ng", Op)) hs.ThueNhaXuongCoSan = true;

            // Tổng vốn đầu tư (VNĐ).
            var von = Regex.Match(t, @"T[ổo]ng v[ốo]n đ[ầa]u t[ưu][^:\n]*[:：]\s*([0-9][0-9\.\, ]{4,})", Op);
            if (von.Success) hs.TongVonDauTu = DocSo(von.Groups[1].Value);

            // Khu vực.
            string vung = (hs.DiaDiem + " " + t.Substring(0, Math.Min(t.Length, 4000))).ToLowerInvariant();
            string dd = hs.DiaDiem.ToLowerInvariant();
            var khu = PhanKhu(dd.Length > 0 ? dd : vung);
            if (khu != null) { hs.KhuVuc = khu.Value.khu; hs.TenKhu = khu.Value.ten; }
            else kq.ChuaDoc.Add("Khu vực (KCN, cụm công nghiệp, đô thị…) – cần chọn");

            Ghi(kq, "Mã số dự án", hs.MaSoDuAn);
            Ghi(kq, "Nhà đầu tư", hs.NhaDauTu);
            Ghi(kq, "Tên dự án", hs.TenDuAn);
            Ghi(kq, "Địa điểm", hs.DiaDiem);
            Ghi(kq, "Mục tiêu (mã VSIC)", hs.MucTieu.Count > 0 ? string.Join(", ", hs.MucTieu.Select(m => m.MaVSIC)) : "");
            Ghi(kq, "Quy mô", hs.QuyMo);
            Ghi(kq, hs.ThueNhaXuongCoSan ? "Diện tích nhà xưởng thuê" : "Diện tích đất", hs.DienTichDat > 0 ? hs.DienTichDat.ToString("#,##0.#", CultureInfo.GetCultureInfo("vi-VN")) + " m²" : "");
            Ghi(kq, "Tổng vốn đầu tư", hs.TongVonDauTu > 0 ? hs.TongVonDauTu.ToString("#,##0", CultureInfo.GetCultureInfo("vi-VN")) + " đồng" : "");
            return kq;
        }

        private static (KhuVuc khu, string ten)? PhanKhu(string s)
        {
            (string mau, KhuVuc k)[] ds =
            {
                ("khu chế xuất", KhuVuc.KhuCheXuat),
                ("khu công nghệ cao", KhuVuc.KhuCongNgheCao),
                ("khu công nghiệp", KhuVuc.KhuCongNghiep),
                ("kcn", KhuVuc.KhuCongNghiep),
                ("cụm công nghiệp", KhuVuc.CumCongNghiep),
                ("ccn", KhuVuc.CumCongNghiep),
                ("khu kinh tế", KhuVuc.KhuKinhTe),
            };
            foreach (var (mau, k) in ds)
            {
                int i = s.IndexOf(mau, StringComparison.Ordinal);
                if (i < 0) continue;
                var m = Regex.Match(s.Substring(i), @"^[^,;\n]+");
                return (k, CultureInfo.GetCultureInfo("vi-VN").TextInfo.ToTitleCase(m.Value.Trim()));
            }
            if (Regex.IsMatch(s, @"\b(phường|thành phố|thị xã|quận)\b")) return (KhuVuc.DoThi, "");
            return null;
        }

        private static List<MucTieu> DocMucTieu(string doan)
        {
            var ds = new List<MucTieu>();
            var dong = doan.Split('\n');
            var cho = new StringBuilder();
            foreach (var raw in dong)
            {
                var d = raw.Trim();
                if (d.Length == 0) continue;
                if (Regex.IsMatch(d, @"M[ãa] ng[àa]nh|VSIC|CPC|M[ụu]c ti[êe]u|Stt|STT", Op) && !Regex.IsMatch(d, @"\b\d{4}\b")) { cho.Clear(); continue; }
                var m = Regex.Match(d, @"(?<![\d\.])(\d{4})(?![\d\.])");
                if (m.Success && !Regex.IsMatch(d, @"\d{4}/|/\d{4}|năm \d{4}", Op))
                {
                    var nd = (cho + " " + d.Substring(0, m.Index)).Trim();
                    nd = Regex.Replace(nd, @"^\s*\d{1,2}\s+", "");
                    nd = Regex.Replace(nd, @"\s+", " ").Trim(' ', '|', '.');
                    var sau = d.Substring(m.Index + m.Length).Trim();
                    if (Regex.IsMatch(sau, @"\p{L}")) nd = (nd + " " + sau).Trim();
                    ds.Add(new MucTieu { NoiDung = nd, MaVSIC = m.Groups[1].Value });
                    cho.Clear();
                }
                else if (!Regex.IsMatch(d, @"^\(|^\d+\s*\.\s"))
                {
                    // Ô bảng xuống dòng: dòng không mở đầu bằng số thứ tự ngay sau dòng có mã là phần đuôi của mục tiêu trước.
                    if (cho.Length == 0 && ds.Count > 0 && !Regex.IsMatch(d, @"^\d{1,2}\s+\S"))
                        ds[ds.Count - 1].NoiDung = Regex.Replace(ds[ds.Count - 1].NoiDung + " " + d, @"\s+", " ").Trim(' ', '|');
                    else
                        cho.Append(' ').Append(d);
                }
            }
            return ds;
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

        private static string? Lay(string t, string mau, RegexOptions them = RegexOptions.None)
        {
            var m = Regex.Match(t, mau, Op | them);
            return m.Success ? m.Groups[1].Value.Trim() : null;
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
