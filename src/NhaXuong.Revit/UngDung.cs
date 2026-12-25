using System;
using System.Reflection;
using Autodesk.Revit.UI;
using NhaXuong.Core;

namespace NhaXuong.Revit
{
    /// <summary>Điểm vào add-in: tạo tab mang tên phần mềm trên ribbon với các nút dựng / xoá mô hình.</summary>
    public sealed class UngDung : IExternalApplication
    {
        public const string Tab = TenPhanMem.Ten;

        public Result OnStartup(UIControlledApplication app)
        {
            try { app.CreateRibbonTab(Tab); } catch (Autodesk.Revit.Exceptions.ArgumentException) { /* tab đã có */ }
            var panel = app.CreateRibbonPanel(Tab, "Mô hình");
            string dll = Assembly.GetExecutingAssembly().Location;
            var dung = new PushButtonData("NX_DungMoHinh", "Dựng\nmô hình", dll, typeof(LenhDungMoHinh).FullName)
            {
                ToolTip = "Chọn tệp mô hình nhà xưởng (.json) hoặc kế hoạch dựng (_KE-HOACH-REVIT.json), dựng lưới trục, Level, cột, kèo, dầm, giằng, móng, tường, cửa, sàn, mái bằng family Revit.",
                LongDescription = "Family chọn theo nhaxuong_revit.json: family công ty → thư viện Revit → family đã nạp cùng loại → hình khối DirectShape. Phần tử được đánh dấu Comments = \"NX:<mã>\" để dựng lại.",
            };
            var xoa = new PushButtonData("NX_XoaMoHinh", "Xoá\nphần tử NX", dll, typeof(LenhXoaMoHinh).FullName)
            {
                ToolTip = "Xoá mọi phần tử do phần mềm tạo (Comments bắt đầu bằng \"NX:\"); giữ Level và trục.",
            };
            dung.LargeImage = Anh("dung_32.png"); dung.Image = Anh("dung_16.png");
            xoa.LargeImage = Anh("xoa_32.png"); xoa.Image = Anh("xoa_16.png");
            panel.AddItem(dung);
            panel.AddItem(xoa);
            return Result.Succeeded;
        }

        /// <summary>Ảnh nút nhúng trong dll (BieuTuong/*.png); lỗi thì để nút không ảnh.</summary>
        private static System.Windows.Media.ImageSource? Anh(string ten)
        {
            try
            {
                using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("NhaXuong.Revit.BieuTuong." + ten);
                if (s == null) return null;
                var bm = new System.Windows.Media.Imaging.BitmapImage();
                bm.BeginInit();
                bm.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                bm.StreamSource = s;
                bm.EndInit();
                bm.Freeze();
                return bm;
            }
            catch { return null; }
        }

        public Result OnShutdown(UIControlledApplication app) => Result.Succeeded;
    }
}
