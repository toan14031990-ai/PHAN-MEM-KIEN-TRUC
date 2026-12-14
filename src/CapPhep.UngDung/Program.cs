using System;
using System.Windows.Forms;

namespace CapPhep.UngDung
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            // Kiểm tra nhận dạng chữ không cần giao diện: CapPhep.exe --ocr <gcn.pdf> <ra.txt>
            if (args.Length == 3 && args[0] == "--ocr")
            {
                var (chu, ngonNgu) = NhanDangChu.DocAsync(args[1]).GetAwaiter().GetResult();
                var r = CapPhep.Core.DocTep.DocGiayChungNhan.Doc(chu);
                System.IO.File.WriteAllText(args[2], "OCR: " + ngonNgu + "\n\nĐÃ ĐỌC:\n" + string.Join("\n", r.DaDoc) +
                    "\n\nCHƯA ĐỌC:\n" + string.Join("\n", r.ChuaDoc) + "\n\n----- CHỮ -----\n" + chu, System.Text.Encoding.UTF8);
                return;
            }
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormChinh(args.Length > 0 ? args[0] : null));
        }
    }
}
