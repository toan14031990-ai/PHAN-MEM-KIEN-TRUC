using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Cường độ tính toán theo TCVN 5574:2018 và phép chọn thép chịu uốn cho các cấu kiện nhỏ (bản thang, dầm chiếu nghỉ, lanh tô)
    /// mà bộ thiết kế khung, dầm sàn không tính.</summary>
    public static class VatLieuBtct
    {
        private static readonly Dictionary<string, (double Rb, double Rbt)> BeTong = new()
        {
            ["B15"] = (8.5, 0.75), ["B20"] = (11.5, 0.9), ["B25"] = (14.5, 1.05), ["B30"] = (17, 1.15), ["B35"] = (19.5, 1.3), ["B40"] = (22, 1.4),
        };
        private static readonly Dictionary<string, (double Rs, double Rsw)> Thep = new() { ["CB240-T"] = (210, 170), ["CB300-V"] = (260, 210), ["CB400-V"] = (350, 280), ["CB500-V"] = (435, 300) };

        /// <summary>Cấp không có trong bảng thì lấy cấp thấp nhất để thiên an toàn.</summary>
        public static (double Rb, double Rbt) LayBeTong(string cap) => BeTong.TryGetValue((cap ?? "").Split(' ')[0], out var v) ? v : BeTong["B15"];
        public static (double Rs, double Rsw) LayThep(string mac) => Thep.TryGetValue((mac ?? "").Split(' ')[0], out var v) ? v : Thep["CB240-T"];

        /// <summary>Diện tích thép chịu kéo (mm²) của tiết diện chữ nhật cốt đơn, M tính bằng kNm; null: tiết diện không đủ, phải tăng chiều cao.</summary>
        public static double? ThepUon(double m, double b, double h0, double rb, double rs)
        {
            double am = m * 1e6 / (rb * b * h0 * h0), xiR = 0.8 / (1 + rs / 200000 / 0.0035);
            if (h0 <= 0 || am >= xiR * (1 - 0.5 * xiR)) return null;
            double xi = 1 - Math.Sqrt(1 - 2 * am);
            return Math.Max(xi * rb * b * h0 / rs, 0.001 * b * h0);
        }

        public static double DienTich(double phi) => Math.PI * phi * phi / 4;

        /// <summary>Lưới nhẹ nhất đủ diện tích As (mm²/m); null: vượt lưới dày nhất.</summary>
        public static (double Phi, double Buoc)? ChonLuoi(double asYeuCau, IEnumerable<double> phi, IEnumerable<double> buoc)
        {
            var ds = phi.SelectMany(p => buoc.Select(s => (Phi: p, Buoc: s, As: DienTich(p) * 1000 / s))).Where(x => x.As >= asYeuCau).OrderBy(x => x.As).ToList();
            return ds.Count == 0 ? null : (ds[0].Phi, ds[0].Buoc);
        }

        /// <summary>Số thanh, đường kính nhẹ nhất đủ diện tích As (mm²).</summary>
        public static (int So, double Phi)? ChonThanh(double asYeuCau, IEnumerable<double> phi, int toiThieu, int toiDa)
        {
            var ds = phi.SelectMany(p => Enumerable.Range(toiThieu, toiDa - toiThieu + 1).Select(n => (So: n, Phi: p, As: n * DienTich(p)))).Where(x => x.As >= asYeuCau).OrderBy(x => x.As).ToList();
            return ds.Count == 0 ? null : (ds[0].So, ds[0].Phi);
        }
    }
}
