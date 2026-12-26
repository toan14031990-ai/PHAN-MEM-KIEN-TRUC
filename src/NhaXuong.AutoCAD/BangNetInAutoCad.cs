using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NhaXuong.Drawing.BoGhi;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace NhaXuong.AutoCAD
{
    /// <summary>Chép bảng nét in màu của phần mềm (<see cref="BangNetIn.TenMau"/>) vào thư mục Plot Styles của AutoCAD để layout in ra PDF có màu.</summary>
    internal static class BangNetInAutoCad
    {
        private static bool _daChep;

        /// <summary>Chép một lần mỗi phiên AutoCAD; tệp đã có và giống hệt thì để nguyên. Không chép được thì ghi nhật ký, layout dùng acad.ctb.</summary>
        public static void ChepBangMau(ICollection<string> nhatKy)
        {
            if (_daChep) return;
            _daChep = true;
            try
            {
                var thuMuc = ThuMucPlotStyles().FirstOrDefault(Directory.Exists);
                if (thuMuc == null) { nhatKy.Add("Không tìm thấy thư mục Plot Styles của AutoCAD, bản in dùng màu gốc của layer."); return; }
                var tep = Path.Combine(thuMuc, BangNetIn.TenMau);
                var moi = BangNetIn.TaoTepMau();
                if (File.Exists(tep) && File.ReadAllBytes(tep).SequenceEqual(moi)) return;
                File.WriteAllBytes(tep, moi);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                nhatKy.Add($"Không chép được bảng nét in {BangNetIn.TenMau}: {ex.Message}");
            }
        }

        /// <summary>Thư mục người dùng khai trong Options &gt; Files &gt; Plot Style Table Search Path, rồi thư mục mặc định của AutoCAD.</summary>
        private static IEnumerable<string> ThuMucPlotStyles()
        {
            string khai = "";
            try
            {
                // Đọc qua COM bằng reflection để không phải kèm thư viện interop theo từng đời AutoCAD.
                object pref = AcApp.Preferences;
                object? files = pref.GetType().InvokeMember("Files", BindingFlags.GetProperty, null, pref, null);
                khai = files?.GetType().InvokeMember("PrinterStyleSheetPath", BindingFlags.GetProperty, null, files, null) as string ?? "";
            }
            catch (Exception ex) when (ex is TargetInvocationException or MissingMethodException or System.Runtime.InteropServices.COMException) { }
            foreach (var t in khai.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) yield return Environment.ExpandEnvironmentVariables(t.Trim());
            if (AcApp.GetSystemVariable("ROAMABLEROOTPREFIX") is string goc && goc.Length > 0)
            {
                yield return Path.Combine(goc, "Plotters", "Plot Styles");
                yield return Path.Combine(goc, "Plot Styles");
            }
        }
    }
}
