using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoCuc
{
    /// <summary>Hộp chữ nhật theo trục toạ độ.</summary>
    public readonly record struct Hop(double XMin, double YMin, double XMax, double YMax)
    {
        public double Rong => XMax - XMin;
        public double Cao => YMax - YMin;
        public Diem Tam => new((XMin + XMax) / 2, (YMin + YMax) / 2);
        public bool Cat(Hop o, double dungSai = 0) =>
            XMin < o.XMax - dungSai && o.XMin < XMax - dungSai && YMin < o.YMax - dungSai && o.YMin < YMax - dungSai;
        public Hop No(double d) => new(XMin - d, YMin - d, XMax + d, YMax + d);
        public static Hop TuTamVaKichThuoc(Diem tam, double rong, double cao) => new(tam.X - rong / 2, tam.Y - cao / 2, tam.X + rong / 2, tam.Y + cao / 2);
        public static Hop BaoQuanh(IEnumerable<Diem> ds)
        {
            var l = ds.ToList();
            return new Hop(l.Min(d => d.X), l.Min(d => d.Y), l.Max(d => d.X), l.Max(d => d.Y));
        }
        public Hop Gop(Hop o) => new(Math.Min(XMin, o.XMin), Math.Min(YMin, o.YMin), Math.Max(XMax, o.XMax), Math.Max(YMax, o.YMax));

        /// <summary>Đoạn thẳng có cắt hộp không (thuật toán Liang–Barsky).</summary>
        public bool CatDoan(Diem a, Diem b)
        {
            double t0 = 0, t1 = 1, dx = b.X - a.X, dy = b.Y - a.Y;
            bool Kep(double p, double q)
            {
                if (Math.Abs(p) < 1e-12) return q >= 0;
                double r = q / p;
                if (p < 0) { if (r > t1) return false; if (r > t0) t0 = r; }
                else { if (r < t0) return false; if (r < t1) t1 = r; }
                return true;
            }
            return Kep(-dx, a.X - XMin) && Kep(dx, XMax - a.X) && Kep(-dy, a.Y - YMin) && Kep(dy, YMax - a.Y);
        }
    }

    /// <summary>Đo bề rộng chữ theo bảng độ rộng ký tự của font Arial (đơn vị 1/1000 em).
    /// Chiều cao chữ trong DXF là chiều cao chữ hoa (≈ 0,716 em), nên bề rộng = Σ(độ rộng em) × h / 0,716 × hệ số rộng.</summary>
    public static class DoDacChu
    {
        public static double HeSoRong { get; set; } = 0.85;
        private const double ChieuCaoChuHoaTheoEm = 0.716;
        private const double DuPhong = 1.04;

        private static readonly Dictionary<char, int> BangRong = TaoBang();

        private static Dictionary<char, int> TaoBang()
        {
            var d = new Dictionary<char, int>();
            void Gan(string ky, params int[] rong) { for (int i = 0; i < ky.Length; i++) d[ky[i]] = rong[i]; }
            Gan("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778, 667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611);
            Gan("abcdefghijklmnopqrstuvwxyz", 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556, 556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500);
            Gan("0123456789", 556, 556, 556, 556, 556, 556, 556, 556, 556, 556);
            Gan(" .,:;'\"-()/[]!?%+=×÷±_*&#λ…–", 278, 278, 278, 278, 278, 191, 355, 333, 333, 333, 278, 278, 278, 278, 556, 889, 584, 584, 584, 584, 584, 556, 389, 667, 556, 556, 1000, 556);
            d['Đ'] = 722; d['đ'] = 556; d['Ơ'] = 860; d['ơ'] = 640; d['Ư'] = 820; d['ư'] = 640;
            return d;
        }

        private static int RongKyTu(char ch)
        {
            if (BangRong.TryGetValue(ch, out var w)) return w;
            // Chữ có dấu tiếng Việt: lấy chữ gốc sau khi tách dấu.
            var tach = ch.ToString().Normalize(System.Text.NormalizationForm.FormD);
            foreach (var c in tach)
            {
                if (c == '\u031B') continue; // dấu móc của ơ/ư cộng thêm bên dưới
                if (BangRong.TryGetValue(c, out w)) return tach.Contains("\u031B") ? w + 90 : w;
            }
            return 600;
        }

        public static double ChieuRong(string s, double cao, bool dam = false)
        {
            double em = 0;
            foreach (var ch in s) em += RongKyTu(ch);
            return em / 1000.0 / ChieuCaoChuHoaTheoEm * cao * HeSoRong * DuPhong * (dam ? 1.06 : 1.0);
        }

        /// <summary>Hộp bao của chữ (gồm dấu tiếng Việt phía trên, phần chân phía dưới), chỉ hỗ trợ góc 0 và 90 độ.</summary>
        public static Hop HopBao(Chu c)
        {
            double w = ChieuRong(c.NoiDung, c.ChieuCao, c.KieuChu == "NX_TIEUDE"), h = c.ChieuCao;
            double y0 = -0.25 * h, y1 = 1.3 * h; // dưới chân chữ, trên dấu thanh
            double x0 = c.CanLe switch { CanLe.TraiDuoi or CanLe.TraiGiua or CanLe.TraiTren => 0, CanLe.PhaiDuoi or CanLe.PhaiGiua or CanLe.PhaiTren => -w, _ => -w / 2 };
            double dy = c.CanLe switch { CanLe.TraiGiua or CanLe.Giua or CanLe.PhaiGiua => -h / 2, CanLe.TraiTren or CanLe.GiuaTren or CanLe.PhaiTren => -h, _ => 0 };
            return XoayHop(new Hop(x0, y0 + dy, x0 + w, y1 + dy), c.ViTri, c.Goc);
        }

        public static Hop HopChuKichThuoc(KichThuocThang k, double caoChu)
        {
            var tam = k.ViTriChu ?? new Diem((k.Diem1.X + k.Diem2.X) / 2, (k.Diem1.Y + k.Diem2.Y) / 2);
            double w = ChieuRong(k.ChuHienThi, caoChu);
            return XoayHop(new Hop(-w / 2, -0.6 * caoChu, w / 2, 0.6 * caoChu), tam, k.Goc);
        }

        private static Hop XoayHop(Hop cucBo, Diem goc, double doXoay)
        {
            double r = doXoay * Math.PI / 180, c = Math.Cos(r), s = Math.Sin(r);
            var dinh = new[] { new Diem(cucBo.XMin, cucBo.YMin), new Diem(cucBo.XMax, cucBo.YMin), new Diem(cucBo.XMax, cucBo.YMax), new Diem(cucBo.XMin, cucBo.YMax) }
                .Select(p => new Diem(goc.X + p.X * c - p.Y * s, goc.Y + p.X * s + p.Y * c));
            return Hop.BaoQuanh(dinh);
        }
    }
}
