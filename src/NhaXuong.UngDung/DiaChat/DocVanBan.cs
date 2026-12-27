using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace NhaXuong.UngDung.DiaChat
{
    /// <summary>Một ô chữ trên dòng, có bề ngang để dóng cột của bảng.</summary>
    public sealed class OChu
    {
        public OChu(double x0, double x1, string chu) { X0 = x0; X1 = x1; Chu = chu; }
        public double X0 { get; }
        public double X1 { get; }
        public string Chu { get; }
        public double Tam => (X0 + X1) / 2;
    }

    /// <summary>Một dòng chữ của báo cáo: đoạn văn (một ô) hoặc dòng bảng (nhiều ô).</summary>
    public sealed class DongChu
    {
        public DongChu(int trang, List<OChu> o) { Trang = trang; O = o; Chu = string.Join("  ", o.Select(x => x.Chu)); Khoa = PhongChuCu.BoDau(Chu); }
        /// <summary>Số trang PDF; Word không có số trang nên bằng 0.</summary>
        public int Trang { get; }
        public List<OChu> O { get; }
        public string Chu { get; }
        /// <summary>Chữ thường không dấu để so từ khoá.</summary>
        public string Khoa { get; }
    }

    public sealed class VanBanBaoCao
    {
        public List<DongChu> Dong { get; } = new();
        public int SoTrang { get; set; }
        /// <summary>Các trang PDF chỉ có ảnh, không có chữ đọc được.</summary>
        public List<int> TrangAnh { get; } = new();
        public string ToanVan
        {
            get
            {
                var b = new StringBuilder(); int tr = 0;
                foreach (var d in Dong) { if (d.Trang != tr) { tr = d.Trang; b.Append("\r\n── Trang ").Append(tr).Append(" ──\r\n"); } b.Append(d.Chu).Append("\r\n"); }
                return b.ToString();
            }
        }
    }

    /// <summary>Lấy chữ và bảng từ báo cáo PDF hoặc Word (.docx đọc thẳng; .doc nhờ Microsoft Word trên máy đổi hộ).</summary>
    public static class DocVanBan
    {
        private const long GioiHanXml = 200L * 1024 * 1024;

        public static VanBanBaoCao Doc(string tep)
        {
            if (!File.Exists(tep)) throw new FileNotFoundException("Không thấy tệp: " + tep);
            var dau = new byte[8]; int n;
            using (var f = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) n = f.Read(dau, 0, 8);
            // Nhận theo nội dung tệp, không theo đuôi: hay gặp tệp .doc thật ra là .docx.
            if (n >= 4 && dau[0] == '%' && dau[1] == 'P' && dau[2] == 'D' && dau[3] == 'F') return DocPdf(tep);
            if (n >= 2 && dau[0] == 'P' && dau[1] == 'K') return DocDocx(tep);
            if (n >= 4 && dau[0] == 0xD0 && dau[1] == 0xCF || n >= 5 && dau[0] == '{' && dau[1] == '\\') return DocDocCu(tep);
            throw new InvalidDataException("Tệp không phải PDF hoặc Word.");
        }

        // ---------------- PDF ----------------

        private static VanBanBaoCao DocPdf(string tep)
        {
            var kq = new VanBanBaoCao();
            try
            {
                byte[] duLieu;
                using (var f = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var m = new MemoryStream()) { f.CopyTo(m); duLieu = m.ToArray(); }
                using var pdf = PdfDocument.Open(duLieu);
                kq.SoTrang = pdf.NumberOfPages;
                var trang = new List<(int So, List<Word> Tu)>();
                for (int i = 1; i <= pdf.NumberOfPages; i++)
                {
                    List<Word> tu;
                    try { tu = pdf.GetPage(i).GetWords().Where(w => !string.IsNullOrWhiteSpace(w.Text)).ToList(); }
                    catch (Exception ex) when (ex is not OutOfMemoryException) { tu = new List<Word>(); }
                    if (tu.Sum(w => w.Text.Length) < 30) kq.TrangAnh.Add(i);
                    trang.Add((i, tu));
                }
                var chung = PhongChuCu.Doan(string.Join(" ", trang.SelectMany(t => t.Tu).Select(w => w.Text)));
                foreach (var (so, tu) in trang) kq.Dong.AddRange(XepDong(so, tu, chung));
            }
            catch (UglyToad.PdfPig.Exceptions.PdfDocumentEncryptedException) { throw new InvalidDataException("Tệp PDF có mật khẩu. Hãy bỏ mật khẩu rồi nhập lại."); }
            catch (Exception ex) when (ex is not (IOException or InvalidDataException or UnauthorizedAccessException or OutOfMemoryException)) { throw new InvalidDataException("Không đọc được tệp PDF: " + ex.Message, ex); }
            return kq;
        }

        private static IEnumerable<DongChu> XepDong(int trang, List<Word> tu, PhongChuCu.Bang chung)
        {
            var hang = new List<List<Word>>();
            foreach (var w in tu.OrderByDescending(w => Day(w)))
            {
                double cao = Math.Max(4, Cao(w));
                var h = hang.Count > 0 ? hang[hang.Count - 1] : null;
                // Chỉ số trên (cm², 17°06') nhô lên nhưng vẫn thuộc dòng.
                if (h != null && Math.Abs(h.Average(Day) - Day(w)) < 0.45 * Math.Max(cao, h.Max(Cao))) h.Add(w); else hang.Add(new List<Word> { w });
            }
            foreach (var h in hang)
            {
                var o = new List<OChu>(); var b = new StringBuilder(); double x0 = 0, x1 = 0;
                foreach (var w in h.OrderBy(w => w.BoundingBox.Left))
                {
                    double l = w.BoundingBox.Left, r = Math.Max(l, w.BoundingBox.Right), cao = Math.Max(4, Cao(w));
                    var bang = PhongChuCu.TheoTenPhong(w.FontName);
                    string chu = PhongChuCu.Doi(w.Text, bang != PhongChuCu.Bang.Unicode ? bang : chung);
                    if (b.Length > 0 && l - x1 > 0.95 * cao) { o.Add(new OChu(x0, x1, b.ToString())); b.Clear(); }
                    if (b.Length == 0) x0 = l; else if (l - x1 > 0.12 * cao) b.Append(' ');
                    b.Append(chu); x1 = r;
                }
                if (b.Length > 0) o.Add(new OChu(x0, x1, b.ToString()));
                if (o.Count > 0) yield return new DongChu(trang, o);
            }
        }

        private static double Day(Word w) => w.Letters.Count > 0 ? w.Letters[0].StartBaseLine.Y : w.BoundingBox.Bottom;
        private static double Cao(Word w) => w.Letters.Count > 0 && w.Letters[0].PointSize > 1 ? w.Letters[0].PointSize : w.BoundingBox.Height;

        // ---------------- Word ----------------

        private static VanBanBaoCao DocDocx(string tep)
        {
            var kq = new VanBanBaoCao();
            XDocument x; var phongKieu = new Dictionary<string, string>();
            try
            {
                using var f = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var z = new ZipArchive(f, ZipArchiveMode.Read);
                var e = z.GetEntry("word/document.xml") ?? throw new InvalidDataException("Tệp không phải tài liệu Word (.docx).");
                x = NapXml(e);
                if (z.GetEntry("word/styles.xml") is { } st)
                {
                    var xs = NapXml(st);
                    var w0 = xs.Root!.Name.Namespace;
                    string? Phong(XElement? rpr) => (string?)rpr?.Element(w0 + "rFonts")?.Attribute(w0 + "ascii") ?? (string?)rpr?.Element(w0 + "rFonts")?.Attribute(w0 + "hAnsi");
                    if (Phong(xs.Root.Element(w0 + "docDefaults")?.Element(w0 + "rPrDefault")?.Element(w0 + "rPr")) is string md) phongKieu[""] = md;
                    foreach (var s in xs.Root.Elements(w0 + "style"))
                        if (Phong(s.Element(w0 + "rPr")) is string p && (string?)s.Attribute(w0 + "styleId") is string id)
                        { phongKieu[id] = p; if ((string?)s.Attribute(w0 + "type") == "paragraph" && (string?)s.Attribute(w0 + "default") is "1" or "true") phongKieu[""] = p; }
                }
            }
            catch (Exception ex) when (ex is XmlException or InvalidDataException) { throw new InvalidDataException("Không đọc được tệp Word: " + ex.Message, ex); }
            var w = x.Root!.Name.Namespace;
            var than = x.Root.Element(w + "body") ?? throw new InvalidDataException("Tệp Word không có nội dung.");
            var chung = PhongChuCu.Doan(string.Concat(than.Descendants(w + "t").Select(t => t.Value)));

            string ChuDoan(XElement p)
            {
                var b = new StringBuilder();
                string? kieu = (string?)p.Element(w + "pPr")?.Element(w + "pStyle")?.Attribute(w + "val");
                foreach (var r in p.Descendants(w + "r"))
                {
                    if (r.Ancestors(w + "del").Any()) continue;
                    var rpr = r.Element(w + "rPr");
                    string? phong = (string?)rpr?.Element(w + "rFonts")?.Attribute(w + "ascii");
                    if (phong == null && kieu != null) phongKieu.TryGetValue(kieu, out phong);
                    if (phong == null) phongKieu.TryGetValue("", out phong);
                    var bang = PhongChuCu.TheoTenPhong(phong); if (bang == PhongChuCu.Bang.Unicode) bang = chung;
                    foreach (var c in r.Elements())
                    {
                        if (c.Name == w + "t") b.Append(PhongChuCu.Doi(c.Value, bang));
                        else if (c.Name == w + "tab" || c.Name == w + "br") b.Append(' ');
                        else if (c.Name == w + "noBreakHyphen") b.Append('-');
                        else if (c.Name == w + "sym" && int.TryParse((string?)c.Attribute(w + "char"), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int ma))
                            b.Append((ma & 0xFF) switch { 0x67 => 'γ', 0x6A or 0x66 => 'φ', 0x44 => 'Δ', 0xB0 => '°', 0xB1 => '±', _ => ' ' });
                    }
                }
                return b.ToString().Trim();
            }

            void Duyet(XElement cha)
            {
                foreach (var e in cha.Elements())
                {
                    if (e.Name == w + "p") { string s = ChuDoan(e); if (s != "") kq.Dong.Add(new DongChu(0, new List<OChu> { new OChu(0, 1000, s) })); }
                    else if (e.Name == w + "tbl") Bang(e);
                    else if (e.Name == w + "sdt") { if (e.Element(w + "sdtContent") is { } sc) Duyet(sc); }
                }
            }

            void Bang(XElement tbl)
            {
                foreach (var tr in tbl.Elements(w + "tr"))
                {
                    int cot = (int?)tr.Element(w + "trPr")?.Element(w + "gridBefore")?.Attribute(w + "val") ?? 0;
                    var o = new List<OChu>(); var long_ = new List<XElement>();
                    foreach (var tc in tr.Elements(w + "tc"))
                    {
                        int rong = (int?)tc.Element(w + "tcPr")?.Element(w + "gridSpan")?.Attribute(w + "val") ?? 1;
                        string s = string.Join(" ", tc.Elements(w + "p").Select(ChuDoan).Where(t => t != ""));
                        if (s != "") o.Add(new OChu(cot * 100, (cot + rong) * 100 - 10, s));
                        long_.AddRange(tc.Elements(w + "tbl"));
                        cot += rong;
                    }
                    if (o.Count > 0) kq.Dong.Add(new DongChu(0, o));
                    foreach (var t in long_) Bang(t);
                }
            }

            Duyet(than);
            return kq;
        }

        private static XDocument NapXml(ZipArchiveEntry e)
        {
            if (e.Length > GioiHanXml) throw new InvalidDataException("tệp quá lớn.");
            using var s = e.Open();
            using var r = XmlReader.Create(s, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = GioiHanXml });
            return XDocument.Load(r);
        }

        /// <summary>Tệp .doc / .rtf đời cũ: mở bằng Microsoft Word (chạy ngầm, tắt macro, chỉ đọc), lưu tạm sang .docx rồi đọc.</summary>
        private static VanBanBaoCao DocDocCu(string tep)
        {
            const string caoLai = "Hãy mở tệp bằng Word, chọn File > Save As, kiểu Word Document (.docx), rồi nhập lại tệp mới.";
            var kieu = Environment.OSVersion.Platform == PlatformID.Win32NT ? Type.GetTypeFromProgID("Word.Application") : null;
            if (kieu == null) throw new InvalidDataException("Đây là tệp Word đời cũ (.doc) và máy này không có Microsoft Word để đổi. " + caoLai);
            string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_diachat_" + Guid.NewGuid().ToString("N") + ".docx");
            object? word = null, doc = null;
            object? Goi(object o, string ten, params object[] ts) => o.GetType().InvokeMember(ten, BindingFlags.InvokeMethod, null, o, ts);
            object Lay(object o, string ten) => o.GetType().InvokeMember(ten, BindingFlags.GetProperty, null, o, null)!;
            void Dat(object o, string ten, object v) => o.GetType().InvokeMember(ten, BindingFlags.SetProperty, null, o, new[] { v });
            try
            {
                word = Activator.CreateInstance(kieu)!;
                Dat(word, "Visible", false); Dat(word, "DisplayAlerts", 0);
                Dat(word, "AutomationSecurity", 3); // msoAutomationSecurityForceDisable
                doc = Goi(Lay(word, "Documents"), "Open", Path.GetFullPath(tep), false, true, false)!;
                Goi(doc, "SaveAs", tam, 16); // wdFormatDocumentDefault
                Goi(doc, "Close", false); doc = null;
                return DocDocx(tam);
            }
            catch (Exception ex) when (ex is TargetInvocationException or System.Runtime.InteropServices.COMException or MissingMethodException)
            {
                throw new InvalidDataException("Microsoft Word không đổi được tệp .doc này (" + (ex.InnerException ?? ex).Message.Trim() + "). " + caoLai, ex);
            }
            finally
            {
                if (word != null) { try { Goi(word, "Quit", false); } catch (Exception) { /* Word đã đóng */ } System.Runtime.InteropServices.Marshal.FinalReleaseComObject(word); }
                try { File.Delete(tam); } catch (IOException) { }
            }
        }
    }
}
