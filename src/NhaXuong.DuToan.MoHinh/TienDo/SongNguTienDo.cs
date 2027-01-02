using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.SongNgu;

namespace NhaXuong.DuToan.MoHinh.TienDo
{
    /// <summary>Tiến độ song ngữ: tiếng Việt ở trên, bản dịch ở dòng dưới trong cùng ô, khác màu. Công thức và số giữ nguyên.</summary>
    internal static class SongNguTienDo
    {
        private static readonly XLColor MauDich = XLColor.FromArgb(31, 78, 158);
        private static readonly string[] ThangAnh = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        public static bool Co => NgonNgu.DangDung != NgonNguDich.Khong;

        /// <summary>Bản dịch; null khi in một thứ tiếng, khi không có gì để dịch hoặc từ điển chưa có (ghi vào <paramref name="thieu"/>).</summary>
        public static string? Dich(string? s, ICollection<string>? thieu = null)
        {
            if (!Co || !TuDienDich.CanDich(s)) return null;
            var d = TuDienDich.MacDinh.Dich(s, NgonNgu.DangDung);
            if (d == null && thieu != null) foreach (var x in TuDienDich.MacDinh.ConThieu(s!, NgonNgu.DangDung)) thieu.Add(x);
            return d;
        }

        /// <summary>"Việt / dịch" trên một dòng, cho chỗ không xuống dòng được (tên việc trong Project, định dạng số).</summary>
        public static string MotDong(string s, ICollection<string>? thieu = null) => Dich(s, thieu) is { } d ? s + " / " + d : s;

        /// <summary>"Việt" rồi "dịch" ở dòng dưới.</summary>
        public static string HaiDong(string s, ICollection<string>? thieu = null) => Dich(s, thieu) is { } d ? s + "\n" + d : s;

        /// <summary>Đơn vị sau con số: "ngày / 天".</summary>
        public static string DonVi(string viet, string trung, string anh, string han) => NgonNgu.DangDung switch
        {
            NgonNguDich.Trung => viet + " / " + trung, NgonNguDich.Anh => viet + " / " + anh, NgonNguDich.Han => viet + " / " + han, _ => viet,
        };

        public static string Thang(DateTime d) => NgonNgu.DangDung switch
        {
            NgonNguDich.Trung => $"{d.Year}年{d.Month}月",
            NgonNguDich.Han => $"{d.Year}년 {d.Month}월",
            _ => $"{ThangAnh[d.Month - 1]} {d.Year}",
        };

        /// <summary>Công thức Excel ra cùng chữ với <see cref="Thang"/> cho ngày ở ô <paramref name="o"/>.</summary>
        public static string CongThucThang(string o) => NgonNgu.DangDung switch
        {
            NgonNguDich.Trung => $"YEAR({o})&\"年\"&MONTH({o})&\"月\"",
            NgonNguDich.Han => $"YEAR({o})&\"년 \"&MONTH({o})&\"월\"",
            _ => $"CHOOSE(MONTH({o}),{string.Join(",", ThangAnh.Select(t => $"\"{t}\""))})&\" \"&YEAR({o})",
        };

        /// <summary>Thêm dòng dịch vào mọi ô chữ của trang rồi nới chiều cao hàng cho đủ chữ.</summary>
        public static void ThemVao(IXLWorksheet ws, ICollection<string> thieu)
        {
            var hang = new Dictionary<int, double>();
            foreach (var o in ws.CellsUsed(XLCellsUsedOptions.Contents).ToList())
            {
                if (o.HasFormula || o.DataType != XLDataType.Text || o.WorksheetColumn().IsHidden) continue;
                string s = o.GetString();
                var d = Dich(s, thieu);
                var f = o.Style.Font;
                bool nenDam = f.FontColor.Equals(XLColor.White);
                if (d != null)
                {
                    var mau = f.FontColor; string phong = f.FontName; double co = f.FontSize; bool dam = f.Bold, nghieng = f.Italic;
                    var rt = o.CreateRichText();
                    rt.ClearText();
                    rt.AddText(s).SetFontName(phong).SetFontSize(co).SetBold(dam).SetItalic(nghieng).SetFontColor(mau);
                    rt.AddText("\n" + d).SetFontName(NgonNgu.DangDung == NgonNguDich.Anh ? phong : NgonNgu.PhongChu(NgonNgu.DangDung)).SetFontSize(Math.Max(7, Math.Round(co * 0.9)))
                        .SetBold(dam).SetItalic(false).SetFontColor(nenDam ? XLColor.FromArgb(255, 230, 153) : MauDich);
                    o.Style.Alignment.SetWrapText();
                }
                if (!o.Style.Alignment.WrapText) continue;
                var gop = o.IsMerged() ? o.MergedRange() : null;
                int c1 = o.Address.ColumnNumber, c2 = gop?.LastColumn().ColumnNumber() ?? c1, r1 = o.Address.RowNumber, r2 = gop?.LastRow().RowNumber() ?? r1;
                double rong = Enumerable.Range(c1, c2 - c1 + 1).Sum(c => ws.Column(c).Width) * 11 / f.FontSize - 1.5 - o.Style.Alignment.Indent * 2;
                double cao = (SoDong(s, rong, f.Bold) + (d == null ? 0 : SoDong(d, rong / 0.9, f.Bold))) * f.FontSize * 1.32 + 4;
                for (int r = r1 + 1; r <= r2; r++) cao -= ws.Row(r).Height;
                hang[r1] = Math.Max(cao, hang.TryGetValue(r1, out var cu) ? cu : 0);
            }
            // Excel giới hạn chiều cao hàng 409 điểm.
            foreach (var kv in hang) if (kv.Value > ws.Row(kv.Key).Height) ws.Row(kv.Key).Height = Math.Min(409, Math.Round(kv.Value));
        }

        /// <summary>Số dòng của chữ khi ngắt theo từ trong ô rộng <paramref name="rong"/> ký tự.</summary>
        private static int SoDong(string s, double rong, bool dam)
        {
            int n = 0; rong = Math.Max(3, rong / (dam ? 1.12 : 1.02));
            foreach (var doan in s.Split('\n'))
            {
                double x = 0; n++;
                foreach (var tu in doan.Split(' '))
                {
                    int vuong = tu.Count(NgonNgu.LaChuVuong);
                    double w = tu.Length - vuong + vuong * 1.95;
                    if (vuong > 0 && NgonNgu.DangDung == NgonNguDich.Trung) { x += w; while (x > rong) { n++; x -= rong - 1.5; } }
                    else if (x > 0 && x + w > rong) { n++; x = w; }
                    else x += w;
                    while (x > rong) { n++; x -= rong; }
                    x += 1;
                }
            }
            return n;
        }
    }
}
