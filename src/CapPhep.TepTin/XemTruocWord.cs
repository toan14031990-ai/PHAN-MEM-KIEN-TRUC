using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CapPhep.TepTin
{
    /// <summary>Chuyển tệp Word (.docx) sang RTF để xem nhanh trong khung xem trước của phần mềm
    /// (giữ chữ đậm, nghiêng, chữ đỏ, nền vàng, căn lề và bảng). Chỉ để kiểm tra, không thay Word.</summary>
    /// <summary>Một ô vàng (còn thiếu) gặp trong bộ hồ sơ.</summary>
    public sealed class OTrong
    {
        public string GoiY { get; set; } = "";
        public int SoCho { get; set; }
        public List<string> VanBan { get; set; } = new List<string>();
        public List<string> ViDu { get; set; } = new List<string>();
    }

    public static class XemTruocWord
    {
        /// <summary>Gom các ô vàng có chữ (bỏ ô chỉ có dấu chấm, ô số liệu mẫu) trong các tệp, kèm tên văn bản và câu chứa ô đó.</summary>
        public static List<OTrong> TimOTrong(IEnumerable<(string duongDan, string tenVanBan)> tep)
        {
            var ds = new Dictionary<string, OTrong>();
            var thuTu = new List<string>();
            foreach (var (duongDan, tenVb) in tep)
            {
                using var doc = WordprocessingDocument.Open(duongDan, false);
                var body = doc.MainDocumentPart?.Document?.Body;
                if (body == null) continue;
                foreach (var p in body.Descendants<Paragraph>())
                    foreach (var r in p.Elements<Run>().Where(r => r.RunProperties?.Highlight != null))
                    {
                        var g = r.InnerText.Trim();
                        if (g.Length < 2 || !g.Any(char.IsLetter) || g.Contains("số liệu mẫu")) continue;
                        if (!ds.TryGetValue(g, out var o)) { o = new OTrong { GoiY = g }; ds[g] = o; thuTu.Add(g); }
                        o.SoCho++;
                        if (!o.VanBan.Contains(tenVb)) o.VanBan.Add(tenVb);
                        if (o.ViDu.Count < 3)
                        {
                            var cau = p.InnerText.Trim();
                            if (cau.Length > 160) { int i = Math.Max(0, cau.IndexOf(g, StringComparison.Ordinal) - 70); cau = (i > 0 ? "…" : "") + cau.Substring(i, Math.Min(160, cau.Length - i)) + "…"; }
                            if (!o.ViDu.Contains(cau)) o.ViDu.Add(cau);
                        }
                    }
            }
            return thuTu.Select(k => ds[k]).ToList();
        }

        // Bảng màu: 1 đen, 2 đỏ (tự điền), 3 vàng (còn thiếu), 4 nền tiêu đề bảng.
        private const string BangMau = @"{\colortbl;\red0\green0\blue0;\red192\green0\blue0;\red255\green255\blue0;\red217\green226\blue243;}";

        public static string Rtf(string duongDan)
        {
            using var doc = WordprocessingDocument.Open(duongDan, false);
            var body = doc.MainDocumentPart?.Document?.Body;
            var sb = new StringBuilder();
            sb.Append(@"{\rtf1\ansi\ansicpg1252\deff0\uc1{\fonttbl{\f0\froman\fcharset0 Times New Roman;}}").Append(BangMau).Append(@"\viewkind4\f0\fs26 ");
            if (body != null)
                foreach (var e in body.ChildElements)
                {
                    if (e is Paragraph p) DoanVan(sb, p, false);
                    else if (e is Table t) Bang(sb, t);
                }
            sb.Append('}');
            return sb.ToString();
        }

        private static void DoanVan(StringBuilder sb, Paragraph p, bool trongBang)
        {
            sb.Append(@"\pard");
            if (trongBang) sb.Append(@"\intbl");
            var can = p.ParagraphProperties?.Justification?.Val?.Value;
            if (can == JustificationValues.Center) sb.Append(@"\qc");
            else if (can == JustificationValues.Right) sb.Append(@"\qr");
            else if (can == JustificationValues.Both) sb.Append(@"\qj");
            else sb.Append(@"\ql");
            var thut = p.ParagraphProperties?.Indentation?.FirstLine?.Value;
            if (!trongBang && int.TryParse(thut, out var fi) && fi > 0) sb.Append(@"\fi").Append(fi);
            sb.Append(trongBang ? @"\sa0 " : @"\sa60 ");
            foreach (var r in p.Descendants<Run>()) Chu(sb, r);
            if (!trongBang) sb.Append(@"\par").Append('\n');
        }

        private static void Chu(StringBuilder sb, Run r)
        {
            var rp = r.RunProperties;
            bool dam = rp?.Bold != null && (rp.Bold.Val == null || rp.Bold.Val.Value);
            bool nghieng = rp?.Italic != null && (rp.Italic.Val == null || rp.Italic.Val.Value);
            bool vang = rp?.Highlight != null;
            bool mauDo = string.Equals(rp?.Color?.Val?.Value, VanBanWord.MauDo, StringComparison.OrdinalIgnoreCase);
            int.TryParse(rp?.FontSize?.Val?.Value, out var co);
            sb.Append('{');
            if (dam) sb.Append(@"\b");
            if (nghieng) sb.Append(@"\i");
            if (mauDo) sb.Append(@"\cf2");
            if (vang) sb.Append(@"\highlight3");
            if (co > 0) sb.Append(@"\fs").Append(co);
            sb.Append(' ');
            foreach (var c in r.ChildElements)
            {
                if (c is Text t) ThoatKyTu(sb, t.Text);
                else if (c is Break) sb.Append(@"\line ");
                else if (c is TabChar) sb.Append(@"\tab ");
            }
            sb.Append('}');
        }

        private static void Bang(StringBuilder sb, Table t)
        {
            bool coVien = t.GetFirstChild<TableProperties>()?.GetFirstChild<TableBorders>()?.TopBorder?.Val?.Value == BorderValues.Single;
            var luoi = t.GetFirstChild<TableGrid>()?.Elements<GridColumn>().Select(g => int.TryParse(g.Width?.Value, out var w) ? w : 1500).ToList();
            bool dongDau = true;
            foreach (var hang in t.Elements<TableRow>())
            {
                sb.Append(@"\trowd\trgaph70\trleft0");
                int x = 0, cot = 0;
                var o = hang.Elements<TableCell>().ToList();
                foreach (var c in o)
                {
                    int nhip = c.TableCellProperties?.GridSpan?.Val?.Value ?? 1;
                    int rong;
                    if (luoi != null && luoi.Count >= cot + nhip) rong = luoi.Skip(cot).Take(nhip).Sum();
                    else int.TryParse(c.TableCellProperties?.TableCellWidth?.Width?.Value, out rong);
                    if (rong <= 0) rong = 1500;
                    cot += nhip;
                    x += rong;
                    if (coVien) sb.Append(@"\clbrdrt\brdrs\brdrw10\clbrdrl\brdrs\brdrw10\clbrdrb\brdrs\brdrw10\clbrdrr\brdrs\brdrw10");
                    if (coVien && (dongDau || c.TableCellProperties?.Shading != null)) sb.Append(@"\clcbpat4");
                    sb.Append(@"\cellx").Append(x);
                }
                sb.Append('\n');
                foreach (var c in o)
                {
                    var ps = c.Elements<Paragraph>().ToList();
                    for (int i = 0; i < ps.Count; i++)
                    {
                        DoanVan(sb, ps[i], true);
                        if (i < ps.Count - 1) sb.Append(@"\par ");
                    }
                    if (ps.Count == 0) sb.Append(@"\pard\intbl ");
                    sb.Append(@"\cell ");
                }
                sb.Append(@"\row").Append('\n');
                dongDau = false;
            }
            sb.Append(@"\pard\sa60\par").Append('\n');
        }

        private static void ThoatKyTu(StringBuilder sb, string s)
        {
            foreach (var ch in s)
            {
                if (ch == '\\' || ch == '{' || ch == '}') sb.Append('\\').Append(ch);
                else if (ch < 128) sb.Append(ch);
                else sb.Append(@"\u").Append((short)ch).Append('?');
            }
        }
    }
}
