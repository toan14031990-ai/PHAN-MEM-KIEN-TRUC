using System;
using System.Collections.Generic;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Ký hiệu bê tông trong cột, chép từ mẫu tô "BTCT" của bản vẽ mẫu xưởng (cặp nét chéo và các tam giác cốt liệu).
    /// Vẽ thành nét thật trong block cột để DXF, AutoCAD, PDF ra giống nhau mà không cần tệp .pat.</summary>
    internal static class MauBeTong
    {
        // Mỗi họ nét: góc (độ), điểm gốc, bước dời, đoạn vẽ, đoạn hở (mm thật, ở tỷ lệ 266,67 của mẫu; đoạn vẽ 0 = nét liền).
        private static readonly double[][] Net =
        {
            new[] { 135, 0, 0, -176.777, -176.777, 0, 0 },
            new[] { 135, 0, 120, -176.777, -176.777, 0, 0 },
            new[] { 135, -140.7, 533.28, -666.667, 0, 53.33, 889.48 },
            new[] { 225, -178.41, 570.99, 0, -666.667, 53.33, 889.48 },
            new[] { 0, -216.13, 533.28, 0, 666.667, 75.42, 591.24 },
            new[] { 270, -149.19, 510.13, 666.667, 0, 80, 586.67 },
            new[] { 0, -149.19, 430.13, 0, 666.667, 80, 586.67 },
            new[] { 135, -69.19, 430.13, -666.667, 0, 113.14, 829.67 },
            new[] { 180, -195.3, 263.42, 0, -666.667, 112, 554.67 },
            new[] { 270, -307.3, 263.42, 666.667, 0, 112, 554.67 },
            new[] { 45, -307.3, 151.42, 0, 666.667, 158.39, 784.42 },
            new[] { 225, -75.42, 168.55, 0, -666.667, 46.67, 896.14 },
            new[] { 315, -108.42, 135.56, 666.667, 0, 46.67, 896.14 },
            new[] { 90, -75.42, 102.56, -666.667, 0, 66, 600.67 },
            new[] { 90, -526.12, 412.23, -666.667, 0, 91.67, 575 },
            new[] { 180, -526.12, 503.9, 0, -666.667, 91.67, 575 },
            new[] { 315, -617.78, 503.9, 666.667, 0, 129.64, 813.17 },
            new[] { 0, -539.4, 335.14, 0, 666.667, 83.33, 583.33 },
            new[] { 90, -456.06, 335.14, -666.667, 0, 83.33, 583.33 },
            new[] { 225, -456.06, 418.47, 0, -666.667, 117.85, 824.96 },
            new[] { 135, -565.07, 377.54, -666.667, 0, 56.67, 886.14 },
            new[] { 225, -605.14, 417.61, 0, -666.667, 56.67, 886.14 },
            new[] { 0, -645.21, 377.54, 0, 666.667, 80.14, 586.53 },
            new[] { 225, -517.07, 115.77, 0, -666.667, 94.28, 848.53 },
            new[] { 90, -517.07, 49.1, -666.667, 0, 66.67, 600 },
        };

        /// <summary>Nét ký hiệu trong hình chữ nhật b × h tâm tại gốc.</summary>
        public static IEnumerable<ThucThe> Ve(string lop, double b, double h)
        {
            double k = Math.Min(1, Math.Max(0.4, Math.Min(b, h) / 700));   // cột nhỏ thu mẫu lại (mẫu: cột 600 dùng tỷ lệ 200, cột 800 dùng 266,67)
            double xm = b / 2, ym = h / 2, ban = Math.Sqrt(xm * xm + ym * ym);
            foreach (var n in Net)
            {
                double a = n[0] * Math.PI / 180, ux = Math.Cos(a), uy = Math.Sin(a);
                double px = n[1] * k, py = n[2] * k, dx = n[3] * k, dy = n[4] * k, ve = n[5] * k, chuKy = (n[5] + n[6]) * k;
                double buoc = -dx * uy + dy * ux, c0 = -px * uy + py * ux;
                int i0 = (int)Math.Floor(Math.Min((-ban - c0) / buoc, (ban - c0) / buoc)), i1 = (int)Math.Ceiling(Math.Max((-ban - c0) / buoc, (ban - c0) / buoc));
                for (int i = i0; i <= i1; i++)
                {
                    double ox = px + i * dx, oy = py + i * dy, t0 = double.NegativeInfinity, t1 = double.PositiveInfinity;
                    if (!Cat(ox, ux, xm, ref t0, ref t1) || !Cat(oy, uy, ym, ref t0, ref t1) || t1 - t0 < 1) continue;
                    if (ve <= 0) { yield return Doan(lop, ox, oy, ux, uy, t0, t1); continue; }
                    for (double t = Math.Floor(t0 / chuKy) * chuKy; t < t1; t += chuKy)
                    {
                        double p = Math.Max(t, t0), q = Math.Min(t + ve, t1);
                        if (q - p > 1) yield return Doan(lop, ox, oy, ux, uy, p, q);
                    }
                }
            }
        }

        private static DuongThang Doan(string lop, double ox, double oy, double ux, double uy, double p, double q) =>
            new(lop, new Diem(ox + ux * p, oy + uy * p), new Diem(ox + ux * q, oy + uy * q));

        /// <summary>Thu khoảng tham số của đường thẳng vào dải |o + u·t| ≤ m.</summary>
        private static bool Cat(double o, double u, double m, ref double t0, ref double t1)
        {
            if (Math.Abs(u) < 1e-9) return Math.Abs(o) <= m;
            double a = (-m - o) / u, b = (m - o) / u;
            t0 = Math.Max(t0, Math.Min(a, b)); t1 = Math.Min(t1, Math.Max(a, b));
            return t0 < t1;
        }
    }
}
