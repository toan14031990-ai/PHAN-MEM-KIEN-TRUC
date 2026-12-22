using System;
using System.IO;
using ACadSharp.IO;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.UngDung.DongBo
{
    /// <summary>Đọc DWG khi không có AutoCAD: đổi sang DXF tạm bằng ACadSharp cho phần đọc block cửa.</summary>
    public static class DocDwg
    {
        /// <summary>Gán cách đổi DWG cho <see cref="DocHinhCad"/>, trừ khi plugin AutoCAD đã gán cách của AutoCAD.</summary>
        public static void CaiDat() => DocHinhCad.DoiDwgSangDxf ??= DoiSangDxf;

        public static string DoiSangDxf(string tepDwg)
        {
            var ra = Path.Combine(Path.GetTempPath(), "nhaxuong_block_" + Guid.NewGuid().ToString("N") + ".dxf");
            using var vao = new FileStream(tepDwg, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            try
            {
                using var r = new DwgReader(vao);
                var doc = r.Read();
                using var w = new DxfWriter(ra, doc, false);
                w.Write();
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                throw new InvalidOperationException($"Không đọc được tệp DWG '{Path.GetFileName(tepDwg)}' ({ex.Message}). Anh thử lưu lại sang DXF 2013.", ex);
            }
            return ra;
        }
    }
}
