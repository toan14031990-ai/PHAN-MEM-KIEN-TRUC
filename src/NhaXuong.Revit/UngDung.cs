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
            panel.AddItem(dung);
            panel.AddItem(xoa);
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication app) => Result.Succeeded;
    }
}
