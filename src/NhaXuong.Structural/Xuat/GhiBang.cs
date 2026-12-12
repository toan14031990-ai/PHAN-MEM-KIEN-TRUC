using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.Xuat
{
    /// <summary>Ghi các bảng thuyết minh ra Excel (.xlsx, không cần thư viện ngoài) và CSV (UTF-8 có BOM, dấu phẩy, số thập phân dấu chấm).</summary>
    public static class GhiBang
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;
        /// <summary>Hàng Excel của dòng dữ liệu đầu tiên (1: tiêu đề, 2: trống, 3: đầu cột).</summary>
        public const int HangDau = 4;

        public static string CongThucTaiHang(string bieuThuc, int hang) =>
            Regex.Replace(bieuThuc, @"\{r([+-]\d+)?\}", m => (hang + (m.Groups[1].Success ? int.Parse(m.Groups[1].Value, Iv) : 0)).ToString(Iv));

        // ───────────────────────────── CSV ─────────────────────────────

        public static void GhiCsv(BangTinh b, string duong)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", b.Cot.Select(Csv)));
            foreach (var h in b.Hang) sb.AppendLine(string.Join(",", h.Select(o => Csv(GiaTri(o)))));
            File.WriteAllText(duong, sb.ToString(), new UTF8Encoding(true));
        }

        private static string GiaTri(object? o) => o switch
        {
            null => "",
            double d => d.ToString("0.######", Iv),
            int i => i.ToString(Iv),
            CongThuc c => c.GiaTri.ToString("0.######", Iv),
            _ => o.ToString() ?? "",
        };

        private static string Csv(string s) => s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

        // ───────────────────────────── XLSX ─────────────────────────────

        public static void GhiXlsx(IReadOnlyList<BangTinh> bang, string duong)
        {
            if (File.Exists(duong)) File.Delete(duong);
            using var fs = File.Create(duong);
            using var z = new ZipArchive(fs, ZipArchiveMode.Create);
            void Ghi(string ten, string noiDung)
            {
                var e = z.CreateEntry(ten, CompressionLevel.Optimal);
                using var w = new StreamWriter(e.Open(), new UTF8Encoding(false));
                w.Write(noiDung);
            }
            var ct = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>");
            for (int i = 1; i <= bang.Count; i++) ct.Append($"<Override PartName=\"/xl/worksheets/sheet{i}.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>");
            ct.Append("</Types>");
            Ghi("[Content_Types].xml", ct.ToString());
            Ghi("_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
            var wb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets>");
            var rel = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            var tenDaDung = new HashSet<string>();
            for (int i = 1; i <= bang.Count; i++)
            {
                string ten = TenTrang(bang[i - 1].Ten, tenDaDung);
                wb.Append($"<sheet name=\"{SecurityElement.Escape(ten)}\" sheetId=\"{i}\" r:id=\"rId{i}\"/>");
                rel.Append($"<Relationship Id=\"rId{i}\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet{i}.xml\"/>");
            }
            wb.Append("</sheets><calcPr calcId=\"191029\" fullCalcOnLoad=\"1\"/></workbook>");
            rel.Append($"<Relationship Id=\"rId{bang.Count + 1}\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
            Ghi("xl/workbook.xml", wb.ToString());
            Ghi("xl/_rels/workbook.xml.rels", rel.ToString());
            Ghi("xl/styles.xml", KieuChu);
            for (int i = 1; i <= bang.Count; i++) Ghi($"xl/worksheets/sheet{i}.xml", Trang(bang[i - 1]));
        }

        private static string TenTrang(string ten, HashSet<string> daDung)
        {
            var s = new string(ten.Where(c => !"[]:*?/\\".Contains(c)).ToArray());
            if (s.Length > 31) s = s.Substring(0, 31);
            if (s.Length == 0) s = "Trang";
            string goc = s; int n = 2;
            while (!daDung.Add(s)) s = (goc.Length > 28 ? goc.Substring(0, 28) : goc) + "_" + n++;
            return s;
        }

        // 0 thường, 1 đầu cột (đậm, nền xám, viền), 2 tiêu đề (đậm 13), 3 ghi chú nghiêng, 4 số 0.000 có viền, 5 chữ có viền
        private const string KieuChu = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"0.000\"/></numFmts>" +
            "<fonts count=\"4\"><font><sz val=\"10\"/><name val=\"Arial\"/></font><font><b/><sz val=\"10\"/><name val=\"Arial\"/></font><font><b/><sz val=\"13\"/><name val=\"Arial\"/></font><font><i/><sz val=\"9\"/><name val=\"Arial\"/></font></fonts>" +
            "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFD9E1F2\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
            "<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border><border><left style=\"thin\"/><right style=\"thin\"/><top style=\"thin\"/><bottom style=\"thin\"/><diagonal/></border></borders>" +
            "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
            "<cellXfs count=\"6\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
            "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment wrapText=\"1\" vertical=\"center\" horizontal=\"center\"/></xf>" +
            "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
            "<xf numFmtId=\"0\" fontId=\"3\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
            "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyBorder=\"1\"/></cellXfs>" +
            "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>";

        public static string TenCot(int i)
        {
            string s = "";
            i++;
            while (i > 0) { int m = (i - 1) % 26; s = (char)('A' + m) + s; i = (i - 1) / 26; }
            return s;
        }

        private static string Trang(BangTinh b)
        {
            var sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            sb.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"3\" topLeftCell=\"A4\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
            if (b.Cot.Count > 0)
            {
                sb.Append("<cols>");
                for (int i = 0; i < b.Cot.Count; i++)
                {
                    double w = i < b.DoRong.Count ? b.DoRong[i] : 12;
                    sb.Append($"<col min=\"{i + 1}\" max=\"{i + 1}\" width=\"{w.ToString(Iv)}\" customWidth=\"1\"/>");
                }
                sb.Append("</cols>");
            }
            sb.Append("<sheetData>");
            sb.Append($"<row r=\"1\">{O("A1", b.TieuDe, 2)}</row>");
            sb.Append("<row r=\"3\">");
            for (int i = 0; i < b.Cot.Count; i++) sb.Append(O($"{TenCot(i)}3", b.Cot[i], 1));
            sb.Append("</row>");
            int r = HangDau;
            foreach (var h in b.Hang)
            {
                sb.Append($"<row r=\"{r}\">");
                for (int i = 0; i < h.Length; i++)
                {
                    string ref_ = $"{TenCot(i)}{r}";
                    switch (h[i])
                    {
                        case null: sb.Append($"<c r=\"{ref_}\" s=\"5\"/>"); break;
                        case double d: sb.Append($"<c r=\"{ref_}\" s=\"4\"><v>{d.ToString("R", Iv)}</v></c>"); break;
                        case int n: sb.Append($"<c r=\"{ref_}\" s=\"5\"><v>{n.ToString(Iv)}</v></c>"); break;
                        case CongThuc c:
                            sb.Append($"<c r=\"{ref_}\" s=\"4\"><f>{SecurityElement.Escape(CongThucTaiHang(c.BieuThuc, r).TrimStart('='))}</f><v>{c.GiaTri.ToString("R", Iv)}</v></c>");
                            break;
                        default: sb.Append(O(ref_, h[i]!.ToString() ?? "", 5)); break;
                    }
                }
                sb.Append("</row>");
                r++;
            }
            r++;
            foreach (var g in b.GhiChu) { sb.Append($"<row r=\"{r}\">{O($"A{r}", g, 3)}</row>"); r++; }
            sb.Append("</sheetData></worksheet>");
            return sb.ToString();
        }

        private static string O(string r, string s, int kieu) =>
            $"<c r=\"{r}\" t=\"inlineStr\" s=\"{kieu}\"><is><t xml:space=\"preserve\">{SecurityElement.Escape(LocKyTu(s))}</t></is></c>";

        private static string LocKyTu(string s) => new string(s.Where(c => c == '\t' || c == '\n' || c >= ' ').ToArray());
    }
}
