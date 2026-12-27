using System;
using System.IO;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using W = DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace CapPhep.TepTin
{
    /// <summary>Lấy chữ từ tệp Giấy chứng nhận. PDF scan (không có lớp chữ) trả chuỗi rỗng – chương trình Windows sẽ chạy OCR.</summary>
    public static class DocChuTuTep
    {
        public static string Doc(string duongDan)
        {
            var duoi = Path.GetExtension(duongDan).ToLowerInvariant();
            return duoi switch
            {
                ".docx" => DocWord(duongDan),
                ".pdf" => DocPdf(duongDan),
                ".txt" => File.ReadAllText(duongDan, Encoding.UTF8),
                _ => throw new NotSupportedException($"Chưa hỗ trợ tệp {duoi}. Dùng .pdf, .docx hoặc .txt (tệp .doc: mở bằng Word rồi lưu thành .docx)."),
            };
        }

        public static string DocWord(string duongDan)
        {
            using var doc = WordprocessingDocument.Open(duongDan, false);
            var body = doc.MainDocumentPart?.Document?.Body;
            if (body == null) return "";
            var sb = new StringBuilder();
            foreach (var el in body.Elements())
            {
                if (el is W.Paragraph p) sb.AppendLine(p.InnerText);
                else if (el is W.Table t)
                    foreach (var r in t.Elements<W.TableRow>())
                        sb.AppendLine(string.Join(" ", r.Elements<W.TableCell>().Select(c => string.Join(" ", c.Elements<W.Paragraph>().Select(x => x.InnerText)))));
            }
            return sb.ToString();
        }

        public static string DocPdf(string duongDan)
        {
            using var pdf = PdfDocument.Open(duongDan);
            var sb = new StringBuilder();
            foreach (var trang in pdf.GetPages())
                sb.AppendLine(ContentOrderTextExtractor.GetText(trang));
            return sb.ToString();
        }

        /// <summary>PDF có lớp chữ đủ dùng không (bản scan thường chỉ có vài ký tự).</summary>
        public static bool CoLopChu(string chu) => chu.Count(char.IsLetter) >= 200;
    }
}
