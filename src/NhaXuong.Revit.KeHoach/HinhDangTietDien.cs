using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Đường bao tiết diện trong hệ toạ độ mặt cắt (u ngang theo bề rộng b, v theo chiều cao h), mm; dùng dựng hình khối DirectShape
    /// khi không có family phù hợp. Mỗi tiết diện là một hoặc hai vòng kín (ống: vòng ngoài + vòng trong), vòng ngoài ngược chiều kim đồng hồ.</summary>
    public static class HinhDangTietDien
    {
        public static double Kt(LoaiRevit l, string k) => l.KichThuoc.TryGetValue(k, out var v) ? v : 0;

        /// <summary>Đường bao tiết diện, gốc tại tâm khung bao; dịch theo cạnh đặt (Tren: mặt trên ở v = 0; Duoi: mặt dưới ở v = 0).</summary>
        public static List<List<(double U, double V)>> DuongBao(LoaiRevit l, CanhDung canh = CanhDung.Giua)
        {
            var ds = DuongBaoTam(l);
            double h = ChieuCao(l);
            double dv = canh switch { CanhDung.Tren => -h / 2, CanhDung.Duoi => h / 2, _ => 0 };
            return ds.Select(v => v.Select(p => (p.U, p.V + dv)).ToList()).ToList();
        }

        public static double ChieuCao(LoaiRevit l) => l.Dang switch
        {
            DangTietDienRevit.Tron or DangTietDienRevit.Ong => Kt(l, "d"),
            _ => Kt(l, "h"),
        };

        private static List<List<(double U, double V)>> DuongBaoTam(LoaiRevit l)
        {
            double h = Kt(l, "h"), b = Kt(l, "b");
            switch (l.Dang)
            {
                case DangTietDienRevit.I:
                {
                    double tw = Kt(l, "tw"), tf = Kt(l, "tf");
                    double x = b / 2, y = h / 2, w = tw / 2, yi = y - tf;
                    return new() { new() { (-x, -y), (x, -y), (x, -yi), (w, -yi), (w, yi), (x, yi), (x, y), (-x, y), (-x, yi), (-w, yi), (-w, -yi), (-x, -yi) } };
                }
                case DangTietDienRevit.ChuNhat:
                    return new() { new() { (-b / 2, -h / 2), (b / 2, -h / 2), (b / 2, h / 2), (-b / 2, h / 2) } };
                case DangTietDienRevit.C:
                {
                    // Chữ C mép gấp, bụng ở u = -b/2, mở về +u.
                    double t = Kt(l, "t"), c = Math.Max(Kt(l, "c"), t);
                    double x0 = -b / 2, x1 = b / 2, y = h / 2;
                    return new() { new() {
                        (x0, -y), (x1, -y), (x1, -y + c), (x1 - t, -y + c), (x1 - t, -y + t), (x0 + t, -y + t),
                        (x0 + t, y - t), (x1 - t, y - t), (x1 - t, y - c), (x1, y - c), (x1, y), (x0, y) } };
                }
                case DangTietDienRevit.Z:
                {
                    // Chữ Z mép gấp: bụng tại u = 0, cánh dưới về -u, cánh trên về +u.
                    double t = Kt(l, "t"), c = Math.Max(Kt(l, "c"), t);
                    double y = h / 2, B = b - t / 2, w = t / 2;
                    return new() { new() {
                        (-B, -y), (w, -y), (w, y - t), (B - t, y - t), (B - t, y - c), (B, y - c), (B, y), (-w, y),
                        (-w, -y + t), (-B + t, -y + t), (-B + t, -y + c), (-B, -y + c) } };
                }
                case DangTietDienRevit.L:
                {
                    double t = Kt(l, "t");
                    if (b <= 0) b = h;
                    // Góc tại (-b/2, -h/2): cánh đứng dọc v, cánh ngang dọc u.
                    double x0 = -b / 2, y0 = -h / 2;
                    return new() { new() { (x0, y0), (x0 + b, y0), (x0 + b, y0 + t), (x0 + t, y0 + t), (x0 + t, y0 + h), (x0, y0 + h) } };
                }
                case DangTietDienRevit.Tron:
                    return new() { Tron(Kt(l, "d") / 2, false) };
                case DangTietDienRevit.Ong:
                {
                    double d = Kt(l, "d"), t = Kt(l, "t");
                    return new() { Tron(d / 2, false), Tron(d / 2 - t, true) };
                }
                default:
                    return new();
            }
        }

        private static List<(double U, double V)> Tron(double r, bool nguoc, int n = 24)
        {
            var ds = new List<(double, double)>();
            for (int i = 0; i < n; i++)
            {
                double a = 2 * Math.PI * i / n * (nguoc ? -1 : 1);
                ds.Add((Math.Round(r * Math.Cos(a), 4), Math.Round(r * Math.Sin(a), 4)));
            }
            return ds;
        }

        /// <summary>Diện tích có dấu (dương nếu ngược chiều kim đồng hồ).</summary>
        public static double DienTich(IReadOnlyList<(double U, double V)> p)
        {
            double s = 0;
            for (int i = 0; i < p.Count; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; s += a.U * b.V - b.U * a.V; }
            return s / 2;
        }
    }
}
