using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.BoCuc;

namespace NhaXuong.Drawing.TrungGian
{
    /// <summary>
    /// Mẫu tô vật liệu theo bản vẽ mẫu xưởng (241206_TSL.NX2, lớp DTC-A-HATCH). Tỷ lệ 1 = đúng cỡ của bản vẽ mẫu (mm thật):
    /// bê tông "BETONG" 50 = nét chéo 45° cách 75 + cốt liệu AR-CONC; lớp lót, đá dăm, vữa = cốt liệu AR-CONC thưa, không nét chéo;
    /// cát = AR-SAND 30; đất = HOUND 1000 xoay 45°.
    /// Mỗi họ nét: góc, gốc X, gốc Y, dời dọc nét, dời ngang nét, rồi các đoạn vẽ (dương), hở (âm), chấm (0) – đúng thứ tự của tệp .pat.
    /// </summary>
    public static class MauVatLieu
    {
        /// <summary>Bước nét chéo 45° của bê tông ở tỷ lệ 1.</summary>
        public const double BuocCheo = 75;
        /// <summary>Hệ số của mẫu có sẵn trong AutoCAD (acadiso.pat) ứng với tỷ lệ 1.</summary>
        public const double CoAcBeTong = 50 / 25.4, CoAcLot = 62.5 / 25.4, CoAcCat = 30 / 25.4, CoAcDat = 1000 / 25.4;
        /// <summary>Vữa chèn chân cột trong mẫu: AR-CONC 10, tức 0,16 lần mẫu của lớp lót.</summary>
        public const double TyLeVua = 0.16;

        /// <summary>Tỷ lệ mẫu cho hình phóng to (chi tiết) ở mẫu số tỷ lệ s: nét chéo bê tông cách khoảng 2,5 mm trên giấy.</summary>
        public static double ChiTiet(double s) => 0.033 * s;
        /// <summary>Tỷ lệ mẫu cho mặt cắt tổng thể: 1:100 đúng cỡ bản vẽ mẫu, nét chéo cách 0,75 mm trên giấy.</summary>
        public static double TongThe(double s) => 0.01 * s;
        /// <summary>Tỷ lệ mẫu vữa chèn: đúng cỡ mẫu, thưa ra khi hình nhỏ.</summary>
        public static double Vua(double s) => Math.Max(TyLeVua, 0.006 * s);

        public static bool Co(MauToMau m) => m is MauToMau.BeTong or MauToMau.BeTongLot or MauToMau.Cat or MauToMau.Dat;

        /// <summary>AR-CONC của acadiso.pat.</summary>
        private static readonly double[][] ArConc =
        {
            new[] { 50, 0, 0, 104.896, -149.807, 19.05, -209.55 },
            new[] { 355, 0, 0, -51.76, 187.258, 15.24, -167.64 },
            new[] { 100.451, 15.182, -1.328, 145.557, -176.27, 16.19, -178.09 },
            new[] { 46.184, 0, 50.8, 157.343, -224.71, 28.575, -314.325 },
            new[] { 96.636, 22.59, 47.297, 218.335, -264.405, 24.285, -267.135 },
            new[] { 351.184, 0, 50.8, 196.679, 280.887, 22.86, -251.46 },
            new[] { 21, 25.4, 38.1, 104.896, -149.807, 19.05, -209.55 },
            new[] { 326, 25.4, 38.1, -51.76, 187.258, 15.24, -167.64 },
            new[] { 71.451, 38.034, 29.578, 145.557, -176.27, 16.19, -178.09 },
            new[] { 37.5, 0, 0, 53.924, 65.202, 0, -165.608, 0, -170.18, 0, -168.275 },
            new[] { 7.5, 0, 0, 79.324, 90.602, 0, -97.028, 0, -161.798, 0, -64.135 },
            new[] { 327.5, -56.642, 0, 117.434, 68.021, 0, -63.5, 0, -198.12, 0, -262.89 },
            new[] { 317.5, -82.042, 0, 92.034, 118.821, 0, -82.55, 0, -131.572, 0, -186.69 },
        };
        /// <summary>AR-SAND của acadiso.pat.</summary>
        private static readonly double[][] ArSand =
        {
            new[] { 37.5, 0, 0, 28.524, 39.802, 0, -38.608, 0, -43.18, 0, -41.275 },
            new[] { 7.5, 0, 0, 53.924, 65.202, 0, -20.828, 0, -34.798, 0, -13.335 },
            new[] { 327.5, -31.242, 0, 66.634, 42.621, 0, -12.7, 0, -45.72, 0, -59.69 },
            new[] { 317.5, -31.242, 0, 41.234, 68.021, 0, -6.35, 0, -29.972, 0, -34.29 },
        };
        private static readonly double[][] BeTong = Phong(ArConc, CoAcBeTong).Append(new[] { 45, 0, 0, 0, BuocCheo }).ToArray();
        private static readonly double[][] Lot = Phong(ArConc, CoAcLot);
        private static readonly double[][] Cat_ = Phong(ArSand, CoAcCat);
        private static readonly double[][] Dat = { new[] { 45, 0, 0, 250, 62.5, 1000, -500 }, new[] { 135, 0, 0, -250, 62.5, 1000, -500 } };

        private static double[][] Phong(double[][] net, double k) => net.Select(n => n.Select((v, i) => i == 0 ? v : v * k).ToArray()).ToArray();

        /// <summary>Tên mẫu ghi trong DXF và các họ nét ở tỷ lệ 1.</summary>
        public static (string Ten, double[][] Net) Mau(MauToMau m) => m switch
        {
            MauToMau.BeTong => ("NX_BETONG", BeTong),
            MauToMau.BeTongLot => ("NX_LOT", Lot),
            MauToMau.Cat => ("NX_CAT", Cat_),
            MauToMau.Dat => ("NX_DAT", Dat),
            _ => throw new ArgumentOutOfRangeException(nameof(m)),
        };

        /// <summary>Các đoạn nét của mẫu trong hộp bao (chưa cắt theo biên), cho bộ ghi không có hatch.</summary>
        public static IEnumerable<(Diem A, Diem B)> Doan(MauToMau mau, Hop h, double k)
        {
            foreach (var n in Mau(mau).Net)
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
                            double dai = n[j] == 0 ? 4 * k : n[j] * k;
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
