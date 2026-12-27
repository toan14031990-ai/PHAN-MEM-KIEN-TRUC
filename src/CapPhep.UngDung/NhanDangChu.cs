using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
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
    /// Nhận dạng chữ (OCR) cho GCN bản scan.
    /// Chính: Tesseract với dữ liệu tiếng Việt (tessdata\vie.traineddata đi kèm phần mềm) – đọc đúng dấu.
    /// Dự phòng: bộ OCR có sẵn của Windows (không có tiếng Việt, mất dấu; bộ đọc GCN vẫn tìm được các nhãn chính).
    /// PDF được dựng thành ảnh ~300 dpi bằng Windows.Data.Pdf.
    /// </summary>
    internal static class NhanDangChu
    {
        private const double Dpi = 300;
        private static string ThuMucTessdata => Path.Combine(AppContext.BaseDirectory, "tessdata");
        public static bool CoTesseract => File.Exists(Path.Combine(ThuMucTessdata, "vie.traineddata"));

        public static string MoTa => CoTesseract ? "Tesseract tiếng Việt" : "OCR của Windows (thiếu tessdata\\vie.traineddata nên chữ có thể mất dấu)";

        /// <summary>Đọc chữ từ PDF scan hoặc ảnh (.jpg, .png, .tif). Báo tiến độ qua <paramref name="tienDo"/>.</summary>
        public static async Task<(string chu, string ngonNgu)> DocAsync(string duongDan, IProgress<string>? tienDo = null)
        {
            var anh = await LayAnhAsync(duongDan, tienDo);   // mỗi trang một ảnh PNG
            var sb = new StringBuilder();
            if (CoTesseract)
            {
                string chu = await Task.Run(() =>
                {
                    var kq = new StringBuilder();
                    using var bo = new Tesseract.TesseractEngine(ThuMucTessdata, "vie", Tesseract.EngineMode.LstmOnly);
                    for (int i = 0; i < anh.Length; i++)
                    {
                        tienDo?.Report($"Đang nhận dạng chữ trang {i + 1}/{anh.Length} (Tesseract tiếng Việt)…");
                        using var pix = Tesseract.Pix.LoadFromMemory(anh[i]);
                        using var trang = bo.Process(pix);
                        kq.AppendLine(trang.GetText());
                    }
                    return kq.ToString();
                });
                return (chu, "Tesseract tiếng Việt");
            }

            var win = OcrEngine.TryCreateFromLanguage(new Language("vi")) ?? OcrEngine.TryCreateFromUserProfileLanguages()
                      ?? throw new InvalidOperationException("Không có bộ nhận dạng chữ: thiếu tệp tessdata\\vie.traineddata cạnh CapPhep.exe.");
            for (int i = 0; i < anh.Length; i++)
            {
                tienDo?.Report($"Đang nhận dạng chữ trang {i + 1}/{anh.Length} (OCR Windows)…");
                using var luong = new InMemoryRandomAccessStream();
                await luong.WriteAsync(anh[i].AsBuffer());
                luong.Seek(0);
                var giaiMa = await BitmapDecoder.CreateAsync(luong);
                using var bmp = await giaiMa.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
                var kq = await win.RecognizeAsync(bmp);
                sb.AppendLine(string.Join(Environment.NewLine, kq.Lines.Select(d => d.Text)));
            }
            return (sb.ToString(), "OCR Windows " + win.RecognizerLanguage.DisplayName + " (mất dấu)");
        }

        private static async Task<byte[][]> LayAnhAsync(string duongDan, IProgress<string>? tienDo)
        {
            if (!Path.GetExtension(duongDan).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                return new[] { File.ReadAllBytes(duongDan) };
            var tep = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(duongDan));
            var pdf = await PdfWin.PdfDocument.LoadFromFileAsync(tep);
            var ds = new byte[pdf.PageCount][];
            for (uint i = 0; i < pdf.PageCount; i++)
            {
                tienDo?.Report($"Đang dựng ảnh trang {i + 1}/{pdf.PageCount}…");
                using var trang = pdf.GetPage(i);
                using var luong = new InMemoryRandomAccessStream();
                double tiLe = Dpi / 96.0;   // Size tính theo DIP (96 dpi)
                await trang.RenderToStreamAsync(luong, new PdfWin.PdfPageRenderOptions
                {
                    DestinationWidth = (uint)(trang.Size.Width * tiLe),
                    DestinationHeight = (uint)(trang.Size.Height * tiLe),
                    BitmapEncoderId = BitmapEncoder.PngEncoderId,
                });
                luong.Seek(0);
                using var ms = new MemoryStream();
                await luong.AsStreamForRead().CopyToAsync(ms);
                ds[i] = ms.ToArray();
            }
            return ds;
        }
    }
}
