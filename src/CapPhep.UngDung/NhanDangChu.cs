using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Globalization;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage;
using Windows.Storage.Streams;
using PdfWin = Windows.Data.Pdf;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Nhận dạng chữ (OCR) bằng bộ OCR có sẵn của Windows 10/11 – không cần cài thêm phần mềm, chỉ cần gói ngôn ngữ tiếng Việt.
    /// Cài gói OCR tiếng Việt (PowerShell quyền Administrator):
    ///   Add-WindowsCapability -Online -Name "Language.OCR~~~vi-VN~0.0.1.0"
    /// </summary>
    internal static class NhanDangChu
    {
        public const string LenhCaiTiengViet = "Add-WindowsCapability -Online -Name \"Language.OCR~~~vi-VN~0.0.1.0\"";

        public static bool CoTiengViet => OcrEngine.IsLanguageSupported(new Language("vi"));

        private static OcrEngine TaoBoDoc(out string ngonNgu)
        {
            var vi = new Language("vi");
            if (OcrEngine.IsLanguageSupported(vi))
            {
                ngonNgu = "Tiếng Việt";
                return OcrEngine.TryCreateFromLanguage(vi);
            }
            var e = OcrEngine.TryCreateFromUserProfileLanguages()
                    ?? throw new InvalidOperationException("Windows không có bộ nhận dạng chữ nào. Cài gói OCR tiếng Việt: " + LenhCaiTiengViet);
            ngonNgu = e.RecognizerLanguage.DisplayName + " (chưa có gói tiếng Việt nên dấu có thể sai)";
            return e;
        }

        /// <summary>Đọc chữ từ PDF scan hoặc ảnh (.jpg, .png, .tif). Báo tiến độ qua <paramref name="tienDo"/>.</summary>
        public static async Task<(string chu, string ngonNgu)> DocAsync(string duongDan, IProgress<string>? tienDo = null)
        {
            var bo = TaoBoDoc(out var ngonNgu);
            var tep = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(duongDan));
            var sb = new StringBuilder();
            if (Path.GetExtension(duongDan).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                var pdf = await PdfWin.PdfDocument.LoadFromFileAsync(tep);
                for (uint i = 0; i < pdf.PageCount; i++)
                {
                    tienDo?.Report($"Đang nhận dạng chữ trang {i + 1}/{pdf.PageCount}…");
                    using var trang = pdf.GetPage(i);
                    using var luong = new InMemoryRandomAccessStream();
                    // Phóng ~3 lần (≈ 220 dpi) để chữ có dấu rõ hơn; giới hạn kích thước ảnh của OCR.
                    double tiLe = Math.Min(3.0, OcrEngine.MaxImageDimension / Math.Max(trang.Size.Width, trang.Size.Height));
                    var tuyChon = new PdfWin.PdfPageRenderOptions
                    {
                        DestinationWidth = (uint)(trang.Size.Width * tiLe),
                        DestinationHeight = (uint)(trang.Size.Height * tiLe),
                    };
                    await trang.RenderToStreamAsync(luong, tuyChon);
                    sb.AppendLine(await DocAnhAsync(bo, luong));
                }
            }
            else
            {
                tienDo?.Report("Đang nhận dạng chữ…");
                using var luong = await tep.OpenAsync(FileAccessMode.Read);
                sb.AppendLine(await DocAnhAsync(bo, luong));
            }
            return (sb.ToString(), ngonNgu);
        }

        private static async Task<string> DocAnhAsync(OcrEngine bo, IRandomAccessStream luong)
        {
            var giaiMa = await BitmapDecoder.CreateAsync(luong);
            using var anh = await giaiMa.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
            var kq = await bo.RecognizeAsync(anh);
            return string.Join(Environment.NewLine, kq.Lines.Select(d => d.Text));
        }
    }
}
