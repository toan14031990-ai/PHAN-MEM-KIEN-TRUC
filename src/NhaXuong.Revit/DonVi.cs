using Autodesk.Revit.DB;

namespace NhaXuong.Revit
{
    /// <summary>Đổi đơn vị mm (mô hình NhaXuong) sang đơn vị nội bộ Revit (feet) và dựng điểm.</summary>
    internal static class DonVi
    {
        public const double MmMotFeet = 304.8;
        public static double Ft(double mm) => mm / MmMotFeet;
        public static double Mm(double ft) => ft * MmMotFeet;
        public static XYZ P(double x, double y, double z) => new(Ft(x), Ft(y), Ft(z));
        public static double Rad(double doDo) => doDo * System.Math.PI / 180;
    }
}
