using System;
using System.Collections.Generic;
using NhaXuong.Drawing.BoCuc;

namespace NhaXuong.Drawing.TrungGian
{
    /// <summary>Mẫu tô bê tông "BT-DA1X2" chép từ bản vẽ mẫu xưởng: cốt liệu kiểu AR-CONC và cụm bốn nét chéo 45°.
    /// Mỗi họ nét: góc, gốc X, gốc Y, dời dọc nét, dời ngang nét, rồi các đoạn vẽ (dương), hở (âm), chấm (0) – đúng thứ tự của tệp .pat.</summary>
    public static class MauBtDa1x2
    {
        public const string Ten = "BT-DA1X2";
        public static readonly double[][] Net =
        {
            new[] { 50, 0, 0, 104.896, -149.807, 19.05, -209.55 },
            new[] { 355, 0, 0, -51.76, 187.258, 15.24, -167.64 },
            new[] { 100.451, 15.182, -1.328, 145.557, -176.27, 16.19, -178.09 },
            new[] { 50, 200, 200, 104.896, -149.807, 19.05, -209.55 },
            new[] { 355, 200, 200, -51.76, 187.258, 15.24, -167.64 },
            new[] { 100.451, 215.182, 198.672, 145.557, -176.27, 16.19, -178.09 },
            new[] { 46.184, 0, 50.8, 157.343, -224.71, 28.575, -314.325 },
            new[] { 96.636, 22.59, 47.297, 218.335, -264.405, 24.285, -267.135 },
            new[] { 351.184, 0, 50.8, 196.679, 280.887, 22.86, -251.46 },
            new[] { 46.184, 200, 250.8, 157.343, -224.71, 28.575, -314.325 },
            new[] { 96.636, 222.59, 247.297, 218.335, -264.405, 24.285, -267.135 },
            new[] { 351.184, 200, 250.8, 196.679, 280.887, 22.86, -251.46 },
            new[] { 21, 25.4, 38.1, 104.896, -149.807, 19.05, -209.55 },
            new[] { 326, 25.4, 38.1, -51.76, 187.258, 15.24, -167.64 },
            new[] { 71.451, 38.034, 29.578, 145.557, -176.27, 16.19, -178.09 },
            new[] { 21, 225.4, 238.1, 104.896, -149.807, 19.05, -209.55 },
            new[] { 326, 225.4, 238.1, -51.76, 187.258, 15.24, -167.64 },
            new[] { 71.451, 238.034, 229.578, 145.557, -176.27, 16.19, -178.09 },
            new[] { 37.5, 0, 0, 53.924, 65.202, 0, -165.608, 0, -170.18, 0, -168.275 },
            new[] { 7.5, 0, 0, 79.324, 90.602, 0, -97.028, 0, -161.798, 0, -64.135 },
            new[] { 327.5, -56.642, 0, 117.434, 68.021, 0, -63.5, 0, -198.12, 0, -262.89 },
            new[] { 317.5, -82.042, 0, 92.034, 118.821, 0, -82.55, 0, -131.572, 0, -186.69 },
            new[] { 45, 0, 0, 0, 190.5 },
            new[] { 45, 44.901, 0, 0, 190.5 },
            new[] { 45, 89.803, 0, 0, 190.5 },
            new[] { 45, 134.704, 0, 0, 190.5 },
        };

        /// <summary>Các đoạn nét của mẫu trong hộp bao (chưa cắt theo biên), cho bộ ghi không có hatch.</summary>
        public static IEnumerable<(Diem A, Diem B)> Doan(Hop h, double k)
        {
            foreach (var n in Net)
            {
                double a = n[0] * Math.PI / 180, ux = Math.Cos(a), uy = Math.Sin(a), buoc = n[4] * k;
                double c0 = double.MaxValue, c1 = double.MinValue;
                foreach (var (x, y) in new[] { (h.XMin, h.YMin), (h.XMax, h.YMin), (h.XMax, h.YMax), (h.XMin, h.YMax) })
                {
                    double c = (-(x - n[1] * k) * uy + (y - n[2] * k) * ux) / buoc;
                    c0 = Math.Min(c0, c); c1 = Math.Max(c1, c);
                }
                double chuKy = 0;
                for (int j = 5; j < n.Length; j++) chuKy += Math.Abs(n[j]) * k;
                for (double i = Math.Ceiling(c0); i <= c1; i++)
                {
                    double ox = n[1] * k + i * (n[3] * k * ux - buoc * uy), oy = n[2] * k + i * (n[3] * k * uy + buoc * ux);
                    double t0 = double.NegativeInfinity, t1 = double.PositiveInfinity;
                    if (!Cat(ox, ux, h.XMin, h.XMax, ref t0, ref t1) || !Cat(oy, uy, h.YMin, h.YMax, ref t0, ref t1) || t1 <= t0) continue;
                    if (chuKy <= 0) { yield return (new Diem(ox + ux * t0, oy + uy * t0), new Diem(ox + ux * t1, oy + uy * t1)); continue; }
                    for (double t = Math.Floor(t0 / chuKy) * chuKy; t < t1; t += chuKy)
                    {
                        double q = t;
                        for (int j = 5; j < n.Length; j++)
                        {
                            double dai = n[j] == 0 ? 2 * k : n[j] * k;
                            double p0 = Math.Max(q, t0), p1 = Math.Min(q + dai, t1);
                            if (n[j] >= 0 && p1 > p0) yield return (new Diem(ox + ux * p0, oy + uy * p0), new Diem(ox + ux * p1, oy + uy * p1));
                            q += Math.Abs(n[j]) * k;
                        }
                    }
                }
            }
        }

        private static bool Cat(double o, double u, double a, double b, ref double t0, ref double t1)
        {
            if (Math.Abs(u) < 1e-9) return o >= a && o <= b;
            double p = (a - o) / u, q = (b - o) / u;
            t0 = Math.Max(t0, Math.Min(p, q)); t1 = Math.Min(t1, Math.Max(p, q));
            return true;
        }
    }
}
