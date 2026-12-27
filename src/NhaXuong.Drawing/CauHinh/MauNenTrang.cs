using System;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>
    /// Bảng màu in trên giấy trắng cho từng số màu AutoCAD (ACI 1–255). Màu layer của chuẩn trình bày chọn cho màn hình nền đen:
    /// vàng, xanh lơ, xanh lá để nguyên thì mờ trên giấy, nên ở đây đậm lại, giữ tông màu. Dùng chung cho bộ ghi PDF, khung xem trước
    /// và bảng nét in của AutoCAD (<see cref="BoGhi.BangNetIn"/>) để ba nơi ra cùng một màu.
    /// </summary>
    public static class MauNenTrang
    {
        /// <summary>Độ tương phản nhỏ nhất với giấy trắng của các màu (không kể màu xám dùng cho hatch, nét mảnh).</summary>
        public const double TuongPhanNhoNhat = 4;

        public static (byte R, byte G, byte B) Lay(int aci)
        {
            switch (aci)
            {
                case 1: return (208, 24, 24);
                case 2: return (170, 108, 0);
                case 3: return (0, 128, 48);
                case 4: return (0, 118, 140);
                case 5: return (24, 72, 200);
                case 6: return (160, 32, 150);
                // Xám: trên nền đen số nào sáng thì trên giấy trắng đậm, nét nền (251, 252) thì nhạt.
                case 8: return (125, 125, 125);
                case 9: return (105, 105, 105);
                case 250: return (175, 175, 175);
                case 251: return (150, 150, 150);
                case 252: return (130, 130, 130);
                case 253: return (105, 105, 105);
                case 254: return (70, 70, 70);
            }
            if (aci < 10 || aci > 249) return (0, 0, 0);

            var (r, g, b) = MauGoc(aci);
            // Màu quá tối nhìn như đen (vd 16 của lưới trục): nâng lên cho thấy tông màu.
            double max = Math.Max(r, Math.Max(g, b));
            if (max < 165) { double k = 165 / max; r *= k; g *= k; b *= k; }
            for (int i = 0; i < 100 && TuongPhan(r, g, b) < TuongPhanNhoNhat; i++) { r *= 0.97; g *= 0.97; b *= 0.97; }
            return ((byte)Math.Round(r), (byte)Math.Round(g), (byte)Math.Round(b));
        }

        /// <summary>Màu gốc của ACI 10–249: 24 tông cách nhau 15°, mỗi tông 5 độ sáng, số lẻ là bản nhạt.</summary>
        private static (double R, double G, double B) MauGoc(int aci)
        {
            double tong = (aci / 10 - 1) * 15 / 60.0;
            double v = new[] { 255.0, 165, 127, 76, 38 }[aci % 10 / 2];
            double x = 1 - Math.Abs(tong % 2 - 1);
            var (r, g, b) = (int)tong switch
            {
                0 => (1.0, x, 0.0), 1 => (x, 1.0, 0.0), 2 => (0.0, 1.0, x), 3 => (0.0, x, 1.0), 4 => (x, 0.0, 1.0), _ => (1.0, 0.0, x),
            };
            if (aci % 2 == 1) { r = (1 + r) / 2; g = (1 + g) / 2; b = (1 + b) / 2; }
            return (r * v, g * v, b * v);
        }

        /// <summary>Độ tương phản với nền trắng (WCAG: 1 = trùng nền, 21 = đen).</summary>
        public static double TuongPhan(double r, double g, double b)
        {
            static double T(double c) { c /= 255; return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4); }
            return 1.05 / (0.2126 * T(r) + 0.7152 * T(g) + 0.0722 * T(b) + 0.05);
        }
    }
}
