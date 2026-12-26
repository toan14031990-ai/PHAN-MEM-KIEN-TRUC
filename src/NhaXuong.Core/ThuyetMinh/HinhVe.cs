using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NhaXuong.Core.ThuyetMinh
{
    public enum CanhChu { Trai, Giua, Phai }

    /// <summary>Một nét, vùng tô hoặc chữ của <see cref="HinhVe"/>; toạ độ mm, gốc ở góc trên bên trái, y hướng xuống.</summary>
    public sealed class PhanTuHinh
    {
        public List<(double X, double Y)> Diem { get; } = new();
        public bool Kin { get; set; }
        /// <summary>Màu RRGGBB; null: không vẽ nét.</summary>
        public int? MauNet { get; set; }
        public double DayNet { get; set; } = 0.2;
        public int? MauTo { get; set; }
        /// <summary>Khác null: phần tử là chữ, đặt tại Diem[0], y là giữa chiều cao chữ hoa.</summary>
        public string? Chu { get; set; }
        /// <summary>Cỡ chữ, point.</summary>
        public double CoChu { get; set; } = 7;
        public bool Dam { get; set; }
        public CanhChu Canh { get; set; } = CanhChu.Giua;
    }

    /// <summary>Hình vẽ nét trung lập của thuyết minh: PDF vẽ thẳng bằng nét, Word nhận tệp EMF từ <see cref="GhiEmf"/>, nên hai bản như nhau và phóng to không vỡ.</summary>
    public sealed class HinhVe
    {
        public const double MmMoiPt = 25.4 / 72;

        public HinhVe(double rong, double cao) { Rong = rong; Cao = cao; }

        /// <summary>mm; không quá 160 để vừa phần chữ của cả Word và PDF.</summary>
        public double Rong { get; }
        public double Cao { get; set; }
        public List<PhanTuHinh> PhanTu { get; } = new();

        public void Net(double x1, double y1, double x2, double y2, int mau = 0, double day = 0.2)
        {
            var p = new PhanTuHinh { MauNet = mau, DayNet = day };
            p.Diem.Add((x1, y1)); p.Diem.Add((x2, y2));
            PhanTu.Add(p);
        }

        /// <summary>Nét đứt chia sẵn thành từng đoạn vì EMF không giữ được kiểu nét khi nét dày hơn một điểm ảnh.</summary>
        public void NetDut(double x1, double y1, double x2, double y2, int mau = 0, double day = 0.15, double doan = 1.6, double ho = 0.9)
        {
            double l = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
            for (double s = 0; s < l; s += doan + ho)
            {
                double a = s / l, b = Math.Min(l, s + doan) / l;
                Net(x1 + (x2 - x1) * a, y1 + (y2 - y1) * a, x1 + (x2 - x1) * b, y1 + (y2 - y1) * b, mau, day);
            }
        }

        public void Tuyen(IEnumerable<(double X, double Y)> diem, int? mauNet, double day = 0.2, bool kin = false, int? mauTo = null)
        {
            var p = new PhanTuHinh { MauNet = mauNet, DayNet = day, Kin = kin, MauTo = mauTo };
            p.Diem.AddRange(diem);
            PhanTu.Add(p);
        }

        public void Tron(double x, double y, double r, int? mauNet = 0, double day = 0.2, int? mauTo = null) =>
            Tuyen(Enumerable.Range(0, 24).Select(i => (x + r * Math.Cos(i * Math.PI / 12), y + r * Math.Sin(i * Math.PI / 12))), mauNet, day, true, mauTo);

        public void Chu(string s, double x, double y, double coChu = 7, CanhChu canh = CanhChu.Giua, int mau = 0, bool dam = false)
        {
            var p = new PhanTuHinh { Chu = s, CoChu = coChu, Canh = canh, MauNet = mau, Dam = dam };
            p.Diem.Add((x, y));
            PhanTu.Add(p);
        }

        // Độ rộng chữ Arial (Liberation Sans cùng số đo), phần nghìn cỡ chữ, mã 32 đến 126.
        private static readonly int[] RongArial =
        {
            278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278, 556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
            1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778, 667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
            333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556, 556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584,
        };

        internal static double RongKyTu(char c, bool dam)
        {
            char g = c == 'đ' ? 'd' : c == 'Đ' ? 'D' : c;
            if (g > 126) g = g.ToString().Normalize(NormalizationForm.FormD)[0];
            double r = g switch { 'ơ' => 556, 'ư' => 556, >= ' ' and <= '~' => RongArial[g - 32], '−' or '×' or '±' or '≤' or '≥' => 584, '–' => 556, _ => 600 };
            return (dam ? 1.07 : 1) * r / 1000;
        }

        /// <summary>Bề rộng chữ, mm.</summary>
        public static double RongChu(string s, double coChu, bool dam = false) => s.Sum(c => RongKyTu(c, dam)) * coChu * MmMoiPt;
    }
}
