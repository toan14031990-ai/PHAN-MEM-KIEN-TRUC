using System;
using System.IO;

namespace NhaXuong.Core.LuuTru
{
    /// <summary>Đường dẫn mô hình xuất cho Revit gần nhất, để lệnh "Dựng mô hình" trong Revit chọn sẵn tệp đó.</summary>
    public static class TepRevitGanNhat
    {
        private static string TepGhiNho => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NhaXuong", "revit_gan_nhat.txt");

        /// <summary>Ghi không được thì bỏ qua: chỉ mất tiện chọn sẵn, tệp đã xuất vẫn dùng được.</summary>
        public static void Ghi(string tepMoHinh) => Ghi(tepMoHinh, TepGhiNho);

        /// <summary>null khi chưa xuất lần nào hoặc tệp không còn.</summary>
        public static string? Doc() => Doc(TepGhiNho);

        public static void Ghi(string tepMoHinh, string ghiNho)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ghiNho)!);
                File.WriteAllText(ghiNho, Path.GetFullPath(tepMoHinh));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        public static string? Doc(string ghiNho)
        {
            try { return File.Exists(ghiNho) && File.ReadAllText(ghiNho).Trim() is { Length: > 0 } t && File.Exists(t) ? t : null; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
        }
    }
}
