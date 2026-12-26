using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Cắt nét của block theo đường khoanh (đa giác lồi ngược chiều kim đồng hồ).</summary>
    internal static class CatHinh
    {
        /// <summary>Đổi thực thể thành các đường gấp khúc; chữ, mảng tô không có nét nên bỏ qua.</summary>
        public static IEnumerable<List<Diem>> Net(ThucThe t)
        {
            switch (t)
            {
                case DuongThang d: yield return new() { d.Dau, d.Cuoi }; break;
                case DaTuyen p: yield return p.Kin ? p.Dinh.Append(p.Dinh[0]).ToList() : p.Dinh.ToList(); break;
                case DuongTron c: yield return Cung(c.Tam, c.BanKinh, 0, 360); break;
                case CungTron a: yield return Cung(a.Tam, a.BanKinh, a.GocDau, a.GocCuoi <= a.GocDau ? a.GocCuoi + 360 : a.GocCuoi); break;
            }
        }

        private static List<Diem> Cung(Diem o, double r, double a, double b)
        {
            int n = Math.Max(2, (int)Math.Ceiling((b - a) / 7.5));
            return Enumerable.Range(0, n + 1).Select(i => (a + (b - a) * i / n) * Math.PI / 180).Select(g => new Diem(o.X + r * Math.Cos(g), o.Y + r * Math.Sin(g))).ToList();
        }

        /// <summary>Điểm trong block ra toạ độ hình.</summary>
        public static Diem Ra(ChenKhoi k, Diem p)
        {
            double x = (k.LatX ? -p.X : p.X) * k.TyLe, y = (k.LatY ? -p.Y : p.Y) * k.TyLe, g = k.Goc * Math.PI / 180;
            return new(k.ViTri.X + x * Math.Cos(g) - y * Math.Sin(g), k.ViTri.Y + x * Math.Sin(g) + y * Math.Cos(g));
        }

        private static double Ben(Diem a, Diem b, Diem p) => (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

        public static bool Trong(List<Diem> bien, Diem p) => Enumerable.Range(0, bien.Count).All(i => Ben(bien[i], bien[(i + 1) % bien.Count], p) >= 0);

        public static IEnumerable<List<Diem>> Cat(List<Diem> bien, List<Diem> duong)
        {
            var dang = new List<Diem>();
            for (int i = 0; i + 1 < duong.Count; i++)
            {
                var a = duong[i]; var v = duong[i + 1] - a; double t0 = 0, t1 = 1;
                for (int k = 0; k < bien.Count && t0 < t1; k++)
                {
                    double fa = Ben(bien[k], bien[(k + 1) % bien.Count], a), fb = Ben(bien[k], bien[(k + 1) % bien.Count], duong[i + 1]);
                    if (fa < 0 && fb < 0) t1 = -1; else if (fa < 0) t0 = Math.Max(t0, fa / (fa - fb)); else if (fb < 0) t1 = Math.Min(t1, fa / (fa - fb));
                }
                if (t0 >= t1) { if (dang.Count > 1) yield return dang; dang = new(); continue; }
                if (dang.Count == 0 || t0 > 0) { if (dang.Count > 1) yield return dang; dang = new() { a + v * t0 }; }
                dang.Add(a + v * t1);
                if (t1 < 1) { yield return dang; dang = new(); }
            }
            if (dang.Count > 1) yield return dang;
        }
    }
}
