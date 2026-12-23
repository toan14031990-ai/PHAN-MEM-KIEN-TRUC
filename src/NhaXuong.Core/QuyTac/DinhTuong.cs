using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Đường đỉnh của tường: chiều cao đã nhập, chỗ nào vượt mái thì cắt theo mặt mái (tường hồi, tường thu hồi thành hình thang / tam giác).
    /// Mặt đứng, mặt cắt, khối lượng và mô hình 3D (IFC, Revit) dùng chung cách cắt này.
    /// </summary>
    public static class DinhTuong
    {
        /// <summary>Các điểm (S dọc tường, cao độ mặt mái), gồm hai đầu và các chỗ mái gãy.</summary>
        private static List<(double S, double Z)> MatMai(TuongDinhVi w, MoHinhMai mai, Func<double, double> zMai)
        {
            double len = w.ChieuDai;
            var ds = new SortedSet<double> { 0, len };
            double dy = w.Cuoi.Y - w.Dau.Y;
            if (Math.Abs(dy) > 1)
                foreach (var y in mai.Mat.SelectMany(m => new[] { m.Y0, m.Y1 }).Concat(mai.Noc))
                {
                    double s = (y - w.Dau.Y) / dy * len;
                    if (s > 1 && s < len - 1) ds.Add(Math.Round(s, 1));
                }
            return ds.Select(s => (s, zMai(w.DiemTai(s).Y))).ToList();
        }

        /// <summary>Thêm vào đường mặt mái các điểm mặt mái cắt cao độ <paramref name="z"/>.</summary>
        private static List<(double S, double Z)> ChenGiaoDiem(List<(double S, double Z)> mai, double z)
        {
            var kq = new List<(double S, double Z)> { mai[0] };
            for (int i = 1; i < mai.Count; i++)
            {
                var (a, b) = (mai[i - 1], mai[i]);
                if ((a.Z - z) * (b.Z - z) < 0)
                {
                    double s = Math.Round(a.S + (b.S - a.S) * (z - a.Z) / (b.Z - a.Z), 1);
                    if (s > a.S + 0.5 && s < b.S - 0.5) kq.Add((s, z));
                }
                kq.Add(b);
            }
            return kq;
        }

        /// <summary>Đỉnh tường cao tới cao độ <paramref name="z"/>, phần vượt mặt <paramref name="zMai"/>(y) cắt theo mặt đó.</summary>
        public static List<(double S, double Z)> Dinh(TuongDinhVi w, double z, MoHinhMai mai, Func<double, double> zMai)
        {
            if (mai.Mat.Count == 0) return new() { (0, Math.Round(z, 1)), (w.ChieuDai, Math.Round(z, 1)) };
            var m = MatMai(w, mai, zMai);
            if (m.All(p => p.Z >= z)) return new() { (0, Math.Round(z, 1)), (w.ChieuDai, Math.Round(z, 1)) };
            return ChenGiaoDiem(m, z).Select(p => (p.S, Math.Round(Math.Min(p.Z, z), 1))).ToList();
        }

        /// <summary>Các phần mặt mái nằm cao hơn <paramref name="z"/> (chỗ còn tấm bao che phía trên phần xây): mỗi phần là đường đỉnh theo S.</summary>
        public static List<List<(double S, double Z)>> PhanTren(TuongDinhVi w, double z, MoHinhMai mai, Func<double, double> zMai)
        {
            var kq = new List<List<(double S, double Z)>>();
            var ds = ChenGiaoDiem(MatMai(w, mai, zMai), z);
            List<(double S, double Z)>? dang = null;
            for (int i = 0; i + 1 < ds.Count; i++)
            {
                var (a, b) = (ds[i], ds[i + 1]);
                if (Math.Max(a.Z, b.Z) <= z + 1) { dang = null; continue; }
                if (dang == null) kq.Add(dang = new() { (a.S, Math.Round(Math.Max(a.Z, z), 1)) });
                dang.Add((b.S, Math.Round(Math.Max(b.Z, z), 1)));
            }
            return kq;
        }

        /// <summary>Diện tích mặt tường (m²) từ cao độ <paramref name="z0"/> đến đường đỉnh.</summary>
        public static double DienTich(IReadOnlyList<(double S, double Z)> dinh, double z0)
        {
            double a = 0;
            for (int i = 0; i + 1 < dinh.Count; i++)
                a += (dinh[i + 1].S - dinh[i].S) * (Math.Max(0, dinh[i].Z - z0) + Math.Max(0, dinh[i + 1].Z - z0)) / 2;
            return a / 1e6;
        }
    }
}
