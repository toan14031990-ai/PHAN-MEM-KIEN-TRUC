using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NhaXuong.CaiDat
{
    /// <summary>
    /// Nhật ký bộ cài ở %LOCALAPPDATA%\NhaXuong\cai_dat.log: mở bằng tham số gì, nút nào được bấm bằng gì, kết quả ra sao. Để tìm nguyên nhân khi
    /// máy người dùng cài lỗi hoặc tự cài mà không ai bấm.
    /// </summary>
    internal static class NhatKy
    {
        private static readonly Stopwatch _dongHo = Stopwatch.StartNew();
        private static readonly string _tep = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NhaXuong", "cai_dat.log");

        public static void Ghi(string s)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_tep));
                File.AppendAllText(_tep, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} +{_dongHo.ElapsedMilliseconds} ms  {s}{Environment.NewLine}");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        /// <summary>Ghi mỗi lần nhấn phím hoặc bấm chuột vào cửa sổ bộ cài, kèm nguồn: người bấm thật hay chương trình khác gửi vào.</summary>
        internal sealed class LocThongDiep : IMessageFilter
        {
            private const int WM_KEYDOWN = 0x100, WM_LBUTTONDOWN = 0x201, WM_LBUTTONUP = 0x202, BM_CLICK = 0xF5;

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg is WM_KEYDOWN or WM_LBUTTONDOWN or WM_LBUTTONUP or BM_CLICK)
                    Ghi($"thông điệp {m.Msg:X} phím/nút {m.WParam.ToInt64():X}, nguồn {Nguon()}");
                return false;
            }

            private static string Nguon()
            {
                try
                {
                    if (!GetCurrentInputMessageSource(out var n)) return "không rõ";
                    return n.Goc switch { 1 => "thiết bị thật", 2 => "chương trình khác gửi", 4 => "Windows", _ => "không rõ" };
                }
                catch (EntryPointNotFoundException) { return "không rõ"; }
                catch (DllNotFoundException) { return "không rõ"; }
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct NguonNhap { public int Loai, Goc; }

            [DllImport("user32.dll")]
            private static extern bool GetCurrentInputMessageSource(out NguonNhap nguon);
        }
    }
}
