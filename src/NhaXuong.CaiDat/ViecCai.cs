using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Win32;
using NhaXuong.UngDung.CapNhat;
using NhaXuong.Core;

namespace NhaXuong.CaiDat
{
    /// <summary>Cài và gỡ plugin cho tài khoản Windows đang dùng.</summary>
    internal static class ViecCai
    {
        private const string KhoaGo = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\NhaXuong";
        private static readonly string ThuMucGoi = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Autodesk", "ApplicationPlugins", GoiCai.TenGoi);
        private static readonly string BanGo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NhaXuong", "NhaXuong_CaiDat.exe");
        private static string MucTinCay => ThuMucGoi + @"\...";

        public static Version PhienBan
        {
            get { var v = Assembly.GetExecutingAssembly().GetName().Version; return new Version(v.Major, v.Minor, v.Build); }
        }

        public static bool AutoCadDangMo => Process.GetProcessesByName("acad").Length > 0;

        public static bool RevitDangMo => Process.GetProcessesByName("Revit").Length > 0;

        /// <summary>Có AutoCAD 2017–2027 bản đầy đủ (R21–R26) trong máy không. AutoCAD LT không nạp được plugin .NET.</summary>
        public static bool CoAutoCad()
        {
            using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var k = hklm.OpenSubKey(@"SOFTWARE\Autodesk\AutoCAD");
            return k != null && k.GetSubKeyNames().Any(t => t.StartsWith("R", StringComparison.Ordinal) && Version.TryParse(t.Substring(1), out var v) && v.Major is >= 21 and <= 26);
        }

        /// <summary>Cài được cả khi AutoCAD, Revit đang mở; bản mới chạy từ lần mở sau. Máy không có Revit 2026 thì bỏ qua phần Revit.</summary>
        public static void Cai()
        {
            using var zip = Assembly.GetExecutingAssembly().GetManifestResourceStream("goi.zip") ?? throw new InvalidDataException("Bộ cài này không chứa phần mềm. Tải lại bộ cài.");
            var goi = new GoiCai(ThuMucGoi);
            if (goi.DangDung is { } co && co > PhienBan) throw new InvalidOperationException($"Máy đã có bản {co}, mới hơn bộ cài này ({PhienBan}). Không cần cài lại.");
            goi.DatCho(zip, PhienBan);
            goi.ApDung();
            AddinRevit.DongBo(goi);
            goi.DonDep();
            SuaTinCay(them: true);

            Directory.CreateDirectory(Path.GetDirectoryName(BanGo));
            var toi = Assembly.GetExecutingAssembly().Location;
            if (!string.Equals(toi, BanGo, StringComparison.OrdinalIgnoreCase)) File.Copy(toi, BanGo, true);
            using var k = Registry.CurrentUser.CreateSubKey(KhoaGo);
            k.SetValue("DisplayName", TenPhanMem.Ten + " (AutoCAD, Revit)");
            k.SetValue("Publisher", "TOẢN");
            k.SetValue("UninstallString", $"\"{BanGo}\" /go");
            k.SetValue("HelpTelephone", TenPhanMem.DienThoai);
            k.SetValue("NoModify", 1);
            k.SetValue("NoRepair", 1);
        }

        /// <summary>Gỡ plugin. Phương án đã lưu và phiên đăng nhập của người dùng để nguyên.</summary>
        public static void Go()
        {
            if (AutoCadDangMo) throw new InvalidOperationException("AutoCAD đang mở. Đóng AutoCAD rồi gỡ lại.");
            if (RevitDangMo) throw new InvalidOperationException("Revit đang mở. Đóng Revit rồi gỡ lại.");
            AddinRevit.GoBo(new GoiCai(ThuMucGoi));
            if (Directory.Exists(ThuMucGoi)) Directory.Delete(ThuMucGoi, true);
            SuaTinCay(them: false);
            Registry.CurrentUser.DeleteSubKeyTree(KhoaGo, false);
        }

        /// <summary>
        /// Thêm hoặc bỏ đúng thư mục của plugin trong danh sách tin cậy (TRUSTEDPATHS) của từng cấu hình AutoCAD, để AutoCAD không hỏi mỗi lần có
        /// bản mới. AutoCAD đang mở sẽ ghi đè lúc đóng; khi đó plugin tự thêm lại ở lần nạp đầu.
        /// </summary>
        private static void SuaTinCay(bool them)
        {
            using var acad = Registry.CurrentUser.OpenSubKey(@"Software\Autodesk\AutoCAD");
            if (acad == null) return;
            foreach (var ban in acad.GetSubKeyNames())
            {
                using var kBan = acad.OpenSubKey(ban);
                foreach (var sp in kBan?.GetSubKeyNames() ?? new string[0])
                {
                    using var ho = kBan!.OpenSubKey(sp + @"\Profiles");
                    foreach (var ten in ho?.GetSubKeyNames() ?? new string[0])
                    {
                        using var bien = ho!.OpenSubKey(ten + @"\Variables", true);
                        if (bien == null) continue;
                        var cu = bien.GetValue("TRUSTEDPATHS") as string ?? "";
                        var khac = cu.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Where(x => !string.Equals(x.Trim(), MucTinCay, StringComparison.OrdinalIgnoreCase)).ToList();
                        if (them) khac.Add(MucTinCay);
                        var moi = string.Join(";", khac);
                        if (moi != cu) bien.SetValue("TRUSTEDPATHS", moi, RegistryValueKind.String);
                    }
                }
            }
        }
    }
}
