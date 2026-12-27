using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace NhaXuong.UngDung
{
    /// <summary>Máy không có Google Chrome.</summary>
    public sealed class KhongCoChromeException : Exception
    {
        public KhongCoChromeException() : base("Máy này chưa có Google Chrome.") { }
    }

    /// <summary>
    /// Nơi duy nhất trong phần mềm được mở trang web. Quy tắc của anh Toản: luôn mở bằng Google Chrome, không theo trình duyệt mặc định của
    /// máy. Máy không có Chrome thì báo để người dùng chọn, không tự mở trình duyệt khác.
    /// </summary>
    public static class TrinhDuyet
    {
        public const string TrangTaiChrome = "https://www.google.com/chrome/";

        public static void MoBangChrome(string diaChi)
        {
            var chrome = ChonTep(NoiCoTheCoChrome(), File.Exists) ?? throw new KhongCoChromeException();
            Process.Start(new ProcessStartInfo(chrome, ThamSo(diaChi)) { UseShellExecute = false })?.Dispose();
        }

        /// <summary>Chỉ dùng khi máy không có Chrome và chính người dùng bấm chọn.</summary>
        public static void MoBangTrinhDuyetCuaMay(string diaChi)
        {
            KiemDiaChi(diaChi);
            Process.Start(new ProcessStartInfo(diaChi) { UseShellExecute = true })?.Dispose();
        }

        /// <summary>Mở tệp Excel vừa ghi bằng chương trình bảng tính của máy. Chỉ nhận tệp .xlsx có trên đĩa, nên không mở được trang web qua đường này.</summary>
        public static void MoTepExcel(string tep)
        {
            var p = Path.GetFullPath(tep);
            if (!string.Equals(Path.GetExtension(p), ".xlsx", StringComparison.OrdinalIgnoreCase) || !File.Exists(p))
                throw new ArgumentException("Không phải tệp Excel có trên máy.", nameof(tep));
            Process.Start(new ProcessStartInfo(p) { UseShellExecute = true })?.Dispose();
        }

        /// <summary>Mở tệp tiến độ .xml bằng Microsoft Project. Không mở theo loại tệp, vì .xml thường gắn với trình duyệt.</summary>
        /// <returns>false khi máy không có Microsoft Project.</returns>
        public static bool MoBangProject(string tep)
        {
            var p = Path.GetFullPath(tep);
            if (!string.Equals(Path.GetExtension(p), ".xml", StringComparison.OrdinalIgnoreCase) || !File.Exists(p))
                throw new ArgumentException("Không phải tệp tiến độ có trên máy.", nameof(tep));
            try { Process.Start(new ProcessStartInfo("winproj.exe", "\"" + p + "\"") { UseShellExecute = true })?.Dispose(); return true; }
            catch (System.ComponentModel.Win32Exception) { return false; }
        }

        /// <summary>Mở thư mục chứa tệp vừa ghi và chọn sẵn tệp đó, để người dùng tự mở bằng Word hoặc trình đọc PDF quen dùng.</summary>
        public static void MoThuMucChua(string tep)
        {
            var p = Path.GetFullPath(tep);
            if (!File.Exists(p)) throw new ArgumentException("Không có tệp này trên máy.", nameof(tep));
            Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + p + "\"") { UseShellExecute = false })?.Dispose();
        }

        internal static string ThamSo(string diaChi)
        {
            KiemDiaChi(diaChi);
            return "\"" + diaChi + "\"";
        }

        private static void KiemDiaChi(string diaChi)
        {
            if (!Uri.TryCreate(diaChi, UriKind.Absolute, out var u) || (u.Scheme != "https" && u.Scheme != "http") || diaChi.Contains("\""))
                throw new ArgumentException("Không phải địa chỉ trang web.", nameof(diaChi));
        }

        internal static string? ChonTep(IEnumerable<string?> ds, Func<string, bool> coTep) =>
            ds.Select(t => t?.Trim().Trim('"')).FirstOrDefault(t => !string.IsNullOrEmpty(t) && coTep(t!));

        /// <summary>Chrome ghi chỗ cài vào registry (cài cho mọi người hoặc riêng một người); thư mục mặc định là phòng hờ.</summary>
        private static IEnumerable<string?> NoiCoTheCoChrome()
        {
            const string khoa = @"\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe";
            foreach (var goc in new[] { @"HKEY_CURRENT_USER\SOFTWARE", @"HKEY_LOCAL_MACHINE\SOFTWARE", @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node" })
                yield return DocRegistry(goc + khoa);
            foreach (var bien in new[] { "ProgramW6432", "ProgramFiles", "ProgramFiles(x86)", "LOCALAPPDATA" })
                if (Environment.GetEnvironmentVariable(bien) is { Length: > 0 } thuMuc)
                    yield return Path.Combine(thuMuc, "Google", "Chrome", "Application", "chrome.exe");
        }

        private static string? DocRegistry(string khoa)
        {
#pragma warning disable CA1416 // phần mềm chỉ phát hành cho Windows
            try { return Registry.GetValue(khoa, "", null) as string; }
#pragma warning restore CA1416
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException or PlatformNotSupportedException) { return null; }
        }
    }
}
