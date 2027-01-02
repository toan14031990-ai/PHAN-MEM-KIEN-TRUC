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

    /// <summary>Phép hình học trên đa giác lồi: trừ lỗ chữ nhật (để hatch không phủ lên cửa) và kiểm tra hai đa giác chồng nhau.</summary>
    public static class DaGiac
    {
        private const double Eps = 0.01;

        private static (double Lo, double Hi) CatDung(IReadOnlyList<Diem> p, double x)
        {
            double lo = double.MaxValue, hi = double.MinValue;
            for (int i = 0; i < p.Count; i++)
            {
                var a = p[i]; var b = p[(i + 1) % p.Count];
                double x0 = Math.Min(a.X, b.X), x1 = Math.Max(a.X, b.X);
                if (x < x0 - 1e-9 || x > x1 + 1e-9) continue;
                if (Math.Abs(b.X - a.X) < 1e-9) { lo = Math.Min(lo, Math.Min(a.Y, b.Y)); hi = Math.Max(hi, Math.Max(a.Y, b.Y)); continue; }
                double y = a.Y + (b.Y - a.Y) * (x - a.X) / (b.X - a.X);
                lo = Math.Min(lo, y); hi = Math.Max(hi, y);
            }
            return (lo, hi);
        }

        /// <summary>Chia (đa giác lồi − các lỗ chữ nhật) thành các đa giác lồi (dải đứng, gộp dải liền kề cùng biên).</summary>
        public static List<List<Diem>> TruLo(IReadOnlyList<Diem> p, IEnumerable<Hop> lo)
        {
            var kq = new List<List<Diem>>();
            if (p.Count < 3) return kq;
            double xMin = p.Min(d => d.X), xMax = p.Max(d => d.X);
            var lo2 = lo.Where(h => h.XMax > xMin + Eps && h.XMin < xMax - Eps).ToList();
            var xs = new List<double> { xMin, xMax };
            xs.AddRange(p.Select(d => d.X));
            foreach (var h in lo2)
            {
                xs.Add(h.XMin); xs.Add(h.XMax);
                foreach (var y in new[] { h.YMin, h.YMax })
                    for (int i = 0; i < p.Count; i++)
                    {
                        var a = p[i]; var b = p[(i + 1) % p.Count];
                        if ((a.Y - y) * (b.Y - y) < 0 && Math.Abs(b.Y - a.Y) > 1e-9) xs.Add(a.X + (b.X - a.X) * (y - a.Y) / (b.Y - a.Y));
                    }
            }
            xs = xs.Where(x => x >= xMin - 1e-9 && x <= xMax + 1e-9).Select(x => Math.Max(xMin, Math.Min(xMax, x))).OrderBy(x => x).ToList();
            var moc = new List<double>();
            foreach (var x in xs) if (moc.Count == 0 || x - moc[moc.Count - 1] > Eps) moc.Add(x);

            // Mảnh đang mở: (xa, ybA, ytA, xb, ybB, ytB)
            var mo = new List<double[]>();
            for (int k = 0; k + 1 < moc.Count; k++)
            {
                double a = moc[k], b = moc[k + 1], m = (a + b) / 2;
                var loM = lo2.Where(h => h.XMin < m && h.XMax > m).Select(h => (h.YMin, h.YMax)).OrderBy(h => h.YMin).ToList();
                var (la, ha) = CatDung(p, a); var (lb, hb) = CatDung(p, b);
                var (lm, hm) = CatDung(p, m);
                // Các khoảng trống tại x = m: [đáy, đỉnh] với đáy/đỉnh là biên đa giác hoặc mép lỗ.
                var trong = new List<(double? D, double? T)>();
                double? day = null; double muc = lm; bool het = false;
                foreach (var (y0, y1) in loM)
                {
                    if (y1 <= muc + Eps) continue;
                    if (y0 >= hm - Eps) break;
                    if (y0 > muc + Eps) trong.Add((day, y0));
                    if (y1 >= hm - Eps) { het = true; break; }
                    muc = y1; day = y1;
                }
                if (!het && hm > muc + Eps) trong.Add((day, null));
                var moi = new List<double[]>();
                foreach (var (d, t) in trong)
                {
                    double ybA = d ?? la, ybB = d ?? lb, ytA = t ?? ha, ytB = t ?? hb;
                    if (d != null) { ybA = Math.Max(ybA, la); ybB = Math.Max(ybB, lb); }
                    if (t != null) { ytA = Math.Min(ytA, ha); ytB = Math.Min(ytB, hb); }
                    if (ytA - ybA < Eps && ytB - ybB < Eps) continue;
                    var cu = mo.FirstOrDefault(q => Math.Abs(q[3] - a) < Eps && Math.Abs(q[4] - ybA) < Eps && Math.Abs(q[5] - ytA) < Eps
                        && Math.Abs((q[4] - q[1]) / (q[3] - q[0]) - (ybB - ybA) / (b - a)) < 1e-6
                        && Math.Abs((q[5] - q[2]) / (q[3] - q[0]) - (ytB - ytA) / (b - a)) < 1e-6);
                    if (cu != null) { mo.Remove(cu); moi.Add(new[] { cu[0], cu[1], cu[2], b, ybB, ytB }); }
                    else moi.Add(new[] { a, ybA, ytA, b, ybB, ytB });
                }
                foreach (var q in mo) kq.Add(TaoManh(q));
                mo = moi;
            }
            foreach (var q in mo) kq.Add(TaoManh(q));
            return kq.Where(q => q.Count >= 3).ToList();
        }

        private static List<Diem> TaoManh(double[] q)
        {
            var d = new List<Diem> { new(q[0], q[1]), new(q[3], q[4]) };
            if (q[5] - q[4] > Eps) d.Add(new(q[3], q[5]));
            if (q[2] - q[1] > Eps) d.Add(new(q[0], q[2]));
            return d;
        }

        public static List<Diem> TuHop(Hop h) => new() { new(h.XMin, h.YMin), new(h.XMax, h.YMin), new(h.XMax, h.YMax), new(h.XMin, h.YMax) };

        /// <summary>Hai đa giác lồi chồng lên nhau quá dung sai (định lý trục phân tách).</summary>
        public static bool Chong(IReadOnlyList<Diem> a, IReadOnlyList<Diem> b, double dungSai)
        {
            foreach (var p in new[] { a, b })
                for (int i = 0; i < p.Count; i++)
                {
                    var e = p[(i + 1) % p.Count] - p[i];
                    double l = e.DoDai; if (l < 1e-9) continue;
                    var n = new Diem(-e.Y / l, e.X / l);
                    double aMin = a.Min(d => d.X * n.X + d.Y * n.Y), aMax = a.Max(d => d.X * n.X + d.Y * n.Y);
                    double bMin = b.Min(d => d.X * n.X + d.Y * n.Y), bMax = b.Max(d => d.X * n.X + d.Y * n.Y);
                    if (aMax <= bMin + dungSai || bMax <= aMin + dungSai) return false;
                }
            // Trục phân tách chỉ đúng với đa giác lồi. Hình chữ L, chữ T toàn cạnh vuông góc (sàn liền dầm) thì xét từng ô lưới theo các đỉnh.
            if (!VuongGoc(a) || !VuongGoc(b) || (a.Count <= 4 && b.Count <= 4)) return true;
            var xs = a.Concat(b).Select(d => d.X).Distinct().OrderBy(v => v).ToList(); var ys = a.Concat(b).Select(d => d.Y).Distinct().OrderBy(v => v).ToList();
            for (int i = 0; i + 1 < xs.Count; i++)
                for (int j = 0; j + 1 < ys.Count; j++)
                {
                    if (xs[i + 1] - xs[i] <= dungSai || ys[j + 1] - ys[j] <= dungSai) continue;
                    var tam = new Diem((xs[i] + xs[i + 1]) / 2, (ys[j] + ys[j + 1]) / 2);
                    if (ChuaDiem(a, tam) && ChuaDiem(b, tam)) return true;
                }
            return false;
        }

        private static bool VuongGoc(IReadOnlyList<Diem> p) => Enumerable.Range(0, p.Count).All(i => { var e = p[(i + 1) % p.Count] - p[i]; return Math.Abs(e.X) < 1e-6 || Math.Abs(e.Y) < 1e-6; });

        private static bool ChuaDiem(IReadOnlyList<Diem> p, Diem t)
        {
            bool trong = false;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
                if (p[i].Y > t.Y != p[j].Y > t.Y && t.X < (p[j].X - p[i].X) * (t.Y - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X) trong = !trong;
            return trong;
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
            if (Core.SongNgu.NgonNgu.LaChuVuong(ch)) return 1000;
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
            return em / 1000.0 / ChieuCaoChuHoaTheoEm * cao * HeSoRong * DuPhong * (dam ? 1.06 : 1.0) * DoanNgat.HeSo(s);
        }

        /// <summary>Bước dòng của ghi chú nhiều dòng (lần cao chữ): dấu chồng của dòng dưới (Ờ, Ấ…) không chạm dấu nặng của dòng trên.</summary>
        public const double BuocDong = 2.05;

        /// <summary>Bước dòng trong ô bảng (lần cao chữ).</summary>
        public const double BuocDongBang = 1.9;

        /// <summary>Đỉnh chữ tính từ chân dòng, lần cao chữ hoa: chữ hoa có dấu thanh, dấu mũ cao hơn thân chữ tới 0,6 lần.</summary>
        public static double Dinh(string s) => s.Any(ch => char.IsUpper(ch) && ch != 'Đ' && ch != 'Ơ' && ch != 'Ư' && ch > 127 && CoDauTren(ch)) ? 1.6 : 1.3;
        /// <summary>Phần dưới chân dòng, lần cao chữ (dấu nặng, chân chữ thường).</summary>
        public static double Chan(string s) => s.Any(ch => ch > 127 && ch.ToString().Normalize(System.Text.NormalizationForm.FormD).IndexOf('\u0323') >= 0) ? 0.35 : 0.25;
        private static bool CoDauTren(char ch) => ch.ToString().Normalize(System.Text.NormalizationForm.FormD).Any(d => d is '\u0300' or '\u0301' or '\u0302' or '\u0303' or '\u0306' or '\u0309');

        /// <summary>Hộp bao của chữ (gồm dấu tiếng Việt phía trên, phần chân phía dưới), chỉ hỗ trợ góc 0 và 90 độ.</summary>
        public static Hop HopBao(Chu c)
        {
            double w = ChieuRong(c.NoiDung, c.ChieuCao, c.KieuChu == "NX_TIEUDE"), h = c.ChieuCao;
            double y0 = -Chan(c.NoiDung) * h, y1 = Dinh(c.NoiDung) * h; // dưới chân chữ, trên dấu thanh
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
