using System;
using System.IO;
using System.Xml.Linq;

namespace NhaXuong.UngDung.CapNhat
{
    /// <summary>
    /// Add-in Revit nằm chung gói với plugin AutoCAD (<c>Contents\&lt;phiên bản&gt;\Revit2026</c>), nên tự cập nhật theo cùng một đường. Revit tìm
    /// add-in qua tệp NhaXuong.addin trong thư mục Addins của người dùng; tệp đó được viết lại để trỏ vào bản đang dùng. Revit chỉ đọc tệp này
    /// lúc mở nên viết khi Revit đang chạy cũng được.
    /// </summary>
    public static class AddinRevit
    {
        public const string Nam = "2026", ThuMucCon = "Revit2026", TenTep = "NhaXuong.addin", TenDll = "NhaXuong.Revit.dll";

        /// <summary>Phần đuôi giống nhau ở thư mục chung của máy và thư mục riêng của người dùng.</summary>
        private static string Addins(Environment.SpecialFolder goc) => Path.Combine(Environment.GetFolderPath(goc), "Autodesk", "Revit", "Addins", Nam);

        public static string ThuMucAddin => Addins(Environment.SpecialFolder.ApplicationData);

        /// <summary>Thư mục Addins chung do bộ cài Revit tạo, nên nhận ra cả khi Revit nằm ở ổ khác.</summary>
        public static bool CoRevit() =>
            Directory.Exists(Addins(Environment.SpecialFolder.CommonApplicationData)) || Directory.Exists(ThuMucAddin)
            || File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Autodesk", "Revit " + Nam, "Revit.exe"));

        /// <summary>Trỏ Revit vào bản đang dùng. Trả về false khi máy không có Revit 2026 hoặc gói không kèm add-in.</summary>
        public static bool DongBo(GoiCai goi) => CoRevit() && DongBo(goi, ThuMucAddin);

        internal static bool DongBo(GoiCai goi, string thuMucAddin)
        {
            if (goi.DangDung is not { } ban) return false;
            var nguon = Path.Combine(goi.ThuMuc, "Contents", ban.ToString(), ThuMucCon);
            string mau = Path.Combine(nguon, TenTep), dll = Path.Combine(nguon, TenDll);
            if (!File.Exists(mau) || !File.Exists(dll)) return false;

            var x = XDocument.Load(mau);
            foreach (var a in x.Descendants("Assembly")) a.Value = dll;
            var dich = Path.Combine(thuMucAddin, TenTep);
            if (DllTrong(dich) == dll) return true;
            Directory.CreateDirectory(thuMucAddin);
            // Đuôi .tam để Revit mở đúng lúc này không đọc phải tệp viết dở.
            var tam = dich + "." + Guid.NewGuid().ToString("N") + ".tam";
            try
            {
                x.Save(tam);
                if (File.Exists(dich)) File.Replace(tam, dich, null); else File.Move(tam, dich);
            }
            finally { File.Delete(tam); }
            return true;
        }

        /// <summary>Gỡ khỏi Revit. Tệp .addin trỏ ra ngoài gói (bản tự build) thì để yên.</summary>
        public static void GoBo(GoiCai goi) => GoBo(goi, ThuMucAddin);

        internal static void GoBo(GoiCai goi, string thuMucAddin)
        {
            var dich = Path.Combine(thuMucAddin, TenTep);
            if (DllTrong(dich)?.StartsWith(goi.ThuMuc + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) == true) File.Delete(dich);
        }

        private static string? DllTrong(string tep)
        {
            try { return File.Exists(tep) ? (string?)XDocument.Load(tep).Root?.Element("AddIn")?.Element("Assembly") : null; }
            catch (System.Xml.XmlException) { return null; }
        }
    }
}
