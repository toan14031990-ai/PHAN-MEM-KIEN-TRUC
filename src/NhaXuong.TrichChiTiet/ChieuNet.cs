using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Một hướng chiếu song song: u, v là toạ độ trên hình, w hướng về phía người nhìn.</summary>
    public sealed record HuongChieu(Diem3 U, Diem3 V, Diem3 W)
    {
        public static readonly HuongChieu TuTren = new(Diem3.TrucX, Diem3.TrucY, Diem3.TrucZ);
        /// <summary>Mặt bằng trần: thấy mặt dưới của trần nhưng giữ nguyên x, y của mặt bằng.</summary>
        public static readonly HuongChieu TuDuoi = new(Diem3.TrucX, Diem3.TrucY, -Diem3.TrucZ);
        /// <summary>Nhìn ngang theo hướng <paramref name="nhin"/>: u theo tay phải người nhìn, v là cao độ.</summary>
        public static HuongChieu Ngang(Core.QuyTac.Diem2 nhin)
        {
            var n = nhin.DonVi;
            return new(new(n.Y, -n.X, 0), Diem3.TrucZ, new(-n.X, -n.Y, 0));
        }
        public Diem Chieu(Diem3 p) => new(p.Nhan(U), p.Nhan(V));
    }

    /// <summary>Nét của hình chiếu; <see cref="Chu"/> là khối gần người nhìn nhất bên cạnh nét.</summary>
    public sealed record NetChieu(Diem A, Diem B, bool Cat, KhoiVung Chu);

    /// <summary>Vùng vật liệu bị cắt: biên kín, lỗ đã nối vào biên ngoài bằng một khe rộng bằng không.</summary>
    public sealed record MangCat(string VatLieu, KhoiVung Khoi, List<Diem> Bien);

    /// <summary>Cắt các khối kín bằng một mặt phẳng rồi vẽ phần còn lại nhìn từ phía mặt cắt, bỏ nét khuất. Mọi cạnh được chẻ tại chỗ giao nhau;
    /// mỗi đoạn nhỏ chỉ được vẽ khi bề mặt trên cùng ở hai bên khác nhau (khác vật liệu, khác độ sâu hoặc gãy góc), nên mạch ghép giữa các khối
    /// cùng vật liệu không hiện ra.</summary>
    public sealed class ChieuNet
    {
        private const double Lech = 0.2, Chum = 0.08;
        private readonly HuongChieu _h;
        private readonly double _cat, _xa;
        private readonly List<Diem> _cua;
        private readonly Hop _hop;
        private readonly Func<KhoiVung, bool> _khongCat;
        private readonly List<MatChieu> _mat = new();
        private readonly List<KhoiCat> _khoiCat = new();
        private readonly Luoi _luoi;

        public List<NetChieu> Net { get; } = new();
        public List<MangCat> Mang { get; } = new();

        private sealed class MatChieu
        {
            public MatVung Mat = null!;
            public List<Diem[]> Vong = new();
            public Hop Hop;
            public double A, B, C;
            public double Sau(Diem p) => A * p.X + B * p.Y + C;
        }

        private sealed class KhoiCat { public KhoiVung Khoi = null!; public List<(Diem A, Diem B)> Doan = new(); public Hop Hop; public int UuTien; }

        private readonly record struct Mat1(KhoiCat? Cat, MatChieu? Mat)
        {
            public bool Trong => Cat == null && Mat == null;
        }

        /// <param name="cat">Độ sâu mặt phẳng cắt theo trục w (phần gần người nhìn hơn bị bỏ).</param>
        /// <param name="xa">Độ sâu xa nhất còn vẽ.</param>
        /// <param name="cua">Cửa sổ nhìn, đa giác lồi ngược chiều kim đồng hồ.</param>
        /// <param name="khongCat">Khối vẽ nguyên, không bị mặt phẳng cắt (thang trên mặt bằng).</param>
        /// <param name="chiDo">Chỉ để hỏi bề mặt tại từng điểm, không dựng nét.</param>
        public ChieuNet(IEnumerable<KhoiVung> khoi, HuongChieu h, double cat, double xa, List<Diem> cua, Func<KhoiVung, bool>? khongCat = null, bool chiDo = false)
        {
            // Lệch một phần nhỏ để mặt phẳng cắt không trùng đúng một mặt khối.
            _h = h; _cat = cat - 0.013; _xa = xa; _cua = cua; _hop = Hop.BaoQuanh(cua); _khongCat = khongCat ?? (_ => false);
            _luoi = new Luoi(_hop, 64);
            foreach (var k in khoi) Nap(k);
            for (int i = 0; i < _mat.Count; i++) _luoi.Them(i, _mat[i].Hop);
            if (!chiDo) Dung();
        }

        private void Nap(KhoiVung k)
        {
            bool nguyen = _khongCat(k); bool qua = false, duoi = false;
            foreach (var m in k.Mat)
                foreach (var p in m.Vong[0]) { double d = p.Nhan(_h.W); if (d > _cat) qua = true; else if (d >= _xa) duoi = true; }
            if (!nguyen && qua) CatKhoi(k);
            if (!nguyen && !duoi) return;
            foreach (var m in k.Mat)
            {
                double c = m.PhapTuyen.Nhan(_h.W);
                if (c < 1e-3) continue;
                var c0 = m.Vong[0].Select(_h.Chieu).ToArray(); var hop = Hop.BaoQuanh(c0);
                if (!hop.Cat(_hop)) continue;
                double sauMax = m.Vong[0].Max(p => p.Nhan(_h.W)), sauMin = m.Vong[0].Min(p => p.Nhan(_h.W));
                if (sauMax < _xa || (!nguyen && sauMin > _cat)) continue;
                double nu = m.PhapTuyen.Nhan(_h.U), nv = m.PhapTuyen.Nhan(_h.V), d = m.PhapTuyen.Nhan(m.Vong[0][0]);
                var mc = new MatChieu { Mat = m, Hop = hop, A = -nu / c, B = -nv / c, C = d / c };
                mc.Vong.Add(c0); foreach (var l in m.Vong.Skip(1)) mc.Vong.Add(l.Select(_h.Chieu).ToArray());
                _mat.Add(mc);
            }
        }

        private void CatKhoi(KhoiVung k)
        {
            var kc = new KhoiCat { Khoi = k, UuTien = NhanDang.UuTienCat(k) };
            foreach (var m in k.Mat)
            {
                var huong = _h.W.Cheo(m.PhapTuyen);
                if (huong.DoDai < 1e-6) continue;
                var giao = new List<Diem3>();
                foreach (var v in m.Vong)
                    for (int i = 0; i < v.Length; i++)
                    {
                        var a = v[i]; var b = v[(i + 1) % v.Length]; double da = a.Nhan(_h.W) - _cat, db = b.Nhan(_h.W) - _cat;
                        if (da > 0 != db > 0) giao.Add(a + (b - a) * (da / (da - db)));
                    }
                giao.Sort((p, q) => p.Nhan(huong).CompareTo(q.Nhan(huong)));
                for (int i = 0; i + 1 < giao.Count; i += 2) kc.Doan.Add((_h.Chieu(giao[i]), _h.Chieu(giao[i + 1])));
            }
            if (kc.Doan.Count < 2) return;
            kc.Hop = Hop.BaoQuanh(kc.Doan.SelectMany(d => new[] { d.A, d.B }));
            if (kc.Hop.Cat(_hop)) _khoiCat.Add(kc);
        }

        // ───────────── bề mặt trên cùng tại một điểm ─────────────

        private static bool TrongDaGiac(IReadOnlyList<Diem> v, Diem p)
        {
            bool t = false;
            for (int i = 0, j = v.Count - 1; i < v.Count; j = i++)
                if (v[i].Y > p.Y != v[j].Y > p.Y && p.X < (v[j].X - v[i].X) * (p.Y - v[i].Y) / (v[j].Y - v[i].Y) + v[i].X) t = !t;
            return t;
        }

        private static bool TrongHop(Hop h, Diem p) => p.X >= h.XMin && p.X <= h.XMax && p.Y >= h.YMin && p.Y <= h.YMax;

        private Mat1 Tren(Diem p)
        {
            if (!TrongDaGiac(_cua, p)) return default;
            KhoiCat? kc = null;
            foreach (var k in _khoiCat)
            {
                if (kc != null && k.UuTien <= kc.UuTien || !TrongHop(k.Hop, p)) continue;
                bool t = false;
                foreach (var (a, b) in k.Doan) if (a.Y > p.Y != b.Y > p.Y && p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X) t = !t;
                if (t) kc = k;
            }
            if (kc != null) return new(kc, null);
            MatChieu? tot = null; double sau = _xa;
            foreach (int i in _luoi.Tai(p))
            {
                var m = _mat[i];
                if (!TrongHop(m.Hop, p)) continue;
                double s = m.Sau(p);
                if (s <= sau + 1e-6 || (s > _cat && !_khongCat(m.Mat.Khoi))) continue;
                bool t = false; foreach (var v in m.Vong) if (TrongDaGiac(v, p)) t = !t;
                if (t) { tot = m; sau = s; }
            }
            return new(null, tot);
        }

        /// <summary>Khối nhìn thấy tại một điểm trên hình, và khối đó có bị cắt tại đây không.</summary>
        public (KhoiVung? Khoi, bool Cat) Tai(Diem p) { var t = Tren(p); return t.Cat != null ? (t.Cat.Khoi, true) : (t.Mat?.Mat.Khoi, false); }

        /// <summary>Độ sâu theo trục w của bề mặt nhìn thấy; null nếu không có gì.</summary>
        public double? Sau(Diem p) { var t = Tren(p); return t.Cat != null ? _cat : t.Mat?.Sau(p); }

        // ───────────── chẻ cạnh, chọn nét ─────────────

        private void Dung()
        {
            var canh = new List<(Diem A, Diem B)>();
            foreach (var k in _khoiCat) canh.AddRange(k.Doan);
            foreach (var m in _mat)
                foreach (var v in m.Mat.Vong)
                    for (int i = 0; i < v.Length; i++)
                    {
                        var a = v[i]; var b = v[(i + 1) % v.Length];
                        if (!_khongCat(m.Mat.Khoi) && !Xen(ref a, ref b, p => _cat - p.Nhan(_h.W))) continue;
                        if (!Xen(ref a, ref b, p => p.Nhan(_h.W) - _xa)) continue;
                        canh.Add((_h.Chieu(a), _h.Chieu(b)));
                    }
            var nut = new Nut(_hop);
            var doan = new List<(int A, int B)>();
            var da = new HashSet<(int, int)>();
            void Dua(Diem a, Diem b)
            {
                int i = nut.Lay(a), j = nut.Lay(b);
                if (i != j && da.Add(i < j ? (i, j) : (j, i))) doan.Add((i, j));
            }
            foreach (var (a0, b0) in canh) { var a = a0; var b = b0; if (XenHop(ref a, ref b)) Dua(a, b); }
            for (int i = 0; i < _cua.Count; i++) Dua(_cua[i], _cua[(i + 1) % _cua.Count]);

            var nho = Che(doan, nut);
            var tho = new List<(Diem A, Diem B, bool Cat, KhoiVung Chu)>();
            var bien = new Dictionary<string, List<(int A, int B, KhoiVung K)>>();
            foreach (var (i, j) in nho)
            {
                var a = nut.Diem[i]; var b = nut.Diem[j]; double l = (b - a).DoDai;
                if (l < 0.02) continue;
                var giua = (a + b) * 0.5; var n = new Diem(-(b.Y - a.Y) / l, (b.X - a.X) / l) * Lech;
                var t = Tren(giua + n); var p = Tren(giua - n);
                string? lt = t.Cat == null ? null : NhanDang.LoaiCat(t.Cat.Khoi), lp = p.Cat == null ? null : NhanDang.LoaiCat(p.Cat.Khoi);
                if (lt != lp)
                {
                    if (lt != null) Vao(bien, lt).Add((i, j, t.Cat!.Khoi));
                    if (lp != null) Vao(bien, lp).Add((j, i, p.Cat!.Khoi));
                }
                bool ngoaiT = !TrongDaGiac(_cua, giua + n), ngoaiP = !TrongDaGiac(_cua, giua - n);
                if (ngoaiT || ngoaiP) continue;
                if (lt != lp) tho.Add((a, b, true, (t.Cat ?? p.Cat)!.Khoi));
                else if (lt == null && KhacMat(t.Mat, p.Mat, giua) is { } chu) tho.Add((a, b, false, chu));
            }
            GopNet(tho);
            foreach (var kv in bien) DungMang(kv.Key, kv.Value, nut);
        }

        private static List<(int, int, KhoiVung)> Vao(Dictionary<string, List<(int, int, KhoiVung)>> d, string k) { if (!d.TryGetValue(k, out var l)) d[k] = l = new(); return l; }

        /// <summary>Hai bề mặt hai bên một cạnh có phải vẽ nét ngăn không; trả về khối gần người nhìn hơn.</summary>
        private static KhoiVung? KhacMat(MatChieu? a, MatChieu? b, Diem p)
        {
            if (a == b) return null;
            if (a == null) return b!.Mat.Khoi;
            if (b == null) return a.Mat.Khoi;
            KhoiVung ka = a.Mat.Khoi, kb = b.Mat.Khoi;
            double sa = a.Sau(p), sb = b.Sau(p), chenh = Math.Abs(sa - sb), goc = a.Mat.PhapTuyen.Nhan(b.Mat.PhapTuyen);
            var truoc = sa >= sb ? ka : kb;
            bool cungVl = ka.VatLieu == kb.VatLieu;
            // Thân cây, tán lá, thân xe là lưới tam giác: chỉ vẽ đường bao.
            if (ka == kb && ka.Muot) return null;
            // Sóng tôn, nan cửa cuốn: nét từng sóng dày thành mảng đen, chỉ giữ nét ở chỗ lùi hẳn vào.
            if (cungVl && ka.AnNet && kb.AnNet && chenh < 100) return null;
            if (chenh > 0.8) return truoc;
            if (goc > 0.999) return cungVl ? null : truoc;
            if (ka == kb && ka.Tron && goc > 0.6) return null;
            return truoc;
        }

        private static bool Xen(ref Diem3 a, ref Diem3 b, Func<Diem3, double> f)
        {
            double fa = f(a), fb = f(b);
            if (fa < 0 && fb < 0) return false;
            if (fa < 0) a += (b - a) * (fa / (fa - fb)); else if (fb < 0) b = a + (b - a) * (fa / (fa - fb));
            return true;
        }

        private bool XenHop(ref Diem a, ref Diem b)
        {
            for (int k = 0; k < 4; k++)
            {
                double F(Diem p) => k switch { 0 => p.X - _hop.XMin, 1 => _hop.XMax - p.X, 2 => p.Y - _hop.YMin, _ => _hop.YMax - p.Y };
                double fa = F(a), fb = F(b);
                if (fa < 0 && fb < 0) return false;
                if (fa < 0) a += (b - a) * (fa / (fa - fb)); else if (fb < 0) b = a + (b - a) * (fa / (fa - fb));
            }
            return true;
        }

        private List<(int A, int B)> Che(List<(int A, int B)> doan, Nut nut)
        {
            var luoi = new Luoi(_hop, 96); var d = nut.Diem;
            var moc = new List<(double T, int N)>[doan.Count];
            for (int i = 0; i < doan.Count; i++)
            {
                var (a, b) = doan[i]; moc[i] = new() { (0, a), (1, b) };
                Diem p = d[a], q = d[b], v = q - p; double l2 = v.X * v.X + v.Y * v.Y, l = Math.Sqrt(l2);
                foreach (int j in luoi.QuaDoan(p, q))
                {
                    var (c, e) = doan[j]; Diem r = d[c], s = d[e], w = s - r; double m = w.DoDai;
                    bool cham = false;
                    // Đầu cạnh này nằm trên cạnh kia (và ngược lại): chẻ đúng tại nút sẵn có.
                    foreach (int n in new[] { c, e })
                    {
                        var x = d[n] - p; double t = (x.X * v.X + x.Y * v.Y) / l2;
                        if (t > 0 && t < 1 && Math.Abs(x.X * v.Y - x.Y * v.X) / l < Chum) { moc[i].Add((t, n)); cham = true; }
                    }
                    foreach (int n in new[] { a, b })
                    {
                        var x = d[n] - r; double t = (x.X * w.X + x.Y * w.Y) / (m * m);
                        if (t > 0 && t < 1 && Math.Abs(x.X * w.Y - x.Y * w.X) / m < Chum) { moc[j].Add((t, n)); cham = true; }
                    }
                    if (cham) continue;
                    double den = v.X * w.Y - v.Y * w.X;
                    if (Math.Abs(den) < 1e-9 * l * m) continue;
                    var o = r - p; double ti = (o.X * w.Y - o.Y * w.X) / den, tj = (o.X * v.Y - o.Y * v.X) / den;
                    if (ti <= 0 || ti >= 1 || tj <= 0 || tj >= 1) continue;
                    int g = nut.Lay(p + v * ti);
                    moc[i].Add((ti, g)); moc[j].Add((tj, g));
                }
                luoi.ThemDoan(i, p, q);
            }
            var kq = new List<(int, int)>(); var da = new HashSet<(int, int)>();
            foreach (var m in moc)
            {
                m.Sort((x, y) => x.T.CompareTo(y.T));
                for (int k = 0; k + 1 < m.Count; k++)
                {
                    int a = m[k].N, b = m[k + 1].N;
                    if (a != b && da.Add(a < b ? (a, b) : (b, a))) kq.Add((a, b));
                }
            }
            return kq;
        }

        /// <summary>Nối các đoạn thẳng hàng cùng loại thành nét dài.</summary>
        private void GopNet(List<(Diem A, Diem B, bool Cat, KhoiVung Chu)> tho)
        {
            foreach (var g in tho.GroupBy(t =>
            {
                var v = t.B - t.A; double l = v.DoDai, x = v.X / l, y = v.Y / l;
                if (x < -1e-4 || (Math.Abs(x) <= 1e-4 && y < 0)) { x = -x; y = -y; }
                return (t.Cat, t.Cat ? null : t.Chu, Math.Round(x, 3), Math.Round(y, 3), Math.Round((t.A.X * y - t.A.Y * x) / 0.5));
            }))
            {
                double x = g.Key.Item3, y = g.Key.Item4;
                double T(Diem p) => p.X * x + p.Y * y;
                Diem? a = null, b = null; KhoiVung chu = null!;
                void Xa() { if (a is Diem p && b is Diem q && (q - p).DoDai > 0.5) Net.Add(new(p, q, g.Key.Cat, chu)); }
                foreach (var (p, q, c) in g.Select(t => T(t.A) <= T(t.B) ? (t.A, t.B, t.Chu) : (t.B, t.A, t.Chu)).OrderBy(t => T(t.Item1)))
                {
                    if (b is Diem cu && T(p) <= T(cu) + 0.2) { if (T(q) > T(cu)) b = q; continue; }
                    Xa(); a = p; b = q; chu = c;
                }
                Xa();
            }
        }

        // ───────────── mảng bị cắt ─────────────

        private void DungMang(string loai, List<(int A, int B, KhoiVung K)> canh, Nut nut)
        {
            var ra = canh.GroupBy(c => c.A).ToDictionary(g => g.Key, g => g.ToList());
            var ngoai = new List<(List<Diem> V, KhoiVung K)>(); var lo = new List<List<Diem>>();
            foreach (var c0 in canh)
            {
                if (!ra.TryGetValue(c0.A, out var l0) || !l0.Remove(c0)) continue;
                var vong = new List<Diem> { nut.Diem[c0.A] }; var c = c0; bool kin = false;
                for (int dem = 0; dem < canh.Count + 1; dem++)
                {
                    if (c.B == c0.A) { kin = true; break; }
                    vong.Add(nut.Diem[c.B]);
                    if (!ra.TryGetValue(c.B, out var tiep) || tiep.Count == 0) break;
                    // Chỗ hai vòng chạm nhau tại một đỉnh: rẽ trái gắt nhất để mỗi vòng đi riêng.
                    var vao = nut.Diem[c.B] - nut.Diem[c.A];
                    var sau = tiep.OrderByDescending(t => { var v = nut.Diem[t.B] - nut.Diem[t.A]; return Math.Atan2(vao.X * v.Y - vao.Y * v.X, vao.X * v.X + vao.Y * v.Y); }).First();
                    tiep.Remove(sau); c = sau;
                }
                if (!kin) continue;
                vong = BoThang(vong);
                if (vong.Count < 3) continue;
                double s = DienTich(vong);
                if (s > 1) ngoai.Add((vong, c0.K)); else if (s < -1) lo.Add(vong);
            }
            foreach (var l in lo)
            {
                int i = -1; double nho = double.MaxValue;
                for (int k = 0; k < ngoai.Count; k++) { double s = Math.Abs(DienTich(ngoai[k].V)); if (s < nho && TrongDaGiac(ngoai[k].V, l[0])) { nho = s; i = k; } }
                if (i < 0) continue;
                var v = ngoai[i].V; int m = Enumerable.Range(0, v.Count).OrderBy(k => (v[k] - l[0]).DoDai).First();
                v.InsertRange(m + 1, l.Append(l[0]).Append(v[m]).ToList());
            }
            foreach (var (v, k) in ngoai) Mang.Add(new(loai, k, v));
        }

        private static double DienTich(List<Diem> v)
        {
            double s = 0; var g = v[0];
            for (int i = 1; i + 1 < v.Count; i++) s += (v[i].X - g.X) * (v[i + 1].Y - g.Y) - (v[i].Y - g.Y) * (v[i + 1].X - g.X);
            return s / 2;
        }

        private static List<Diem> BoThang(List<Diem> v)
        {
            for (int i = 0; i < v.Count && v.Count > 3;)
            {
                var a = v[(i + v.Count - 1) % v.Count]; var b = v[i]; var c = v[(i + 1) % v.Count]; var p = b - a; var q = c - b;
                if (Math.Abs(p.X * q.Y - p.Y * q.X) < 0.02 * (p.DoDai + q.DoDai)) v.RemoveAt(i); else i++;
            }
            return v;
        }

        /// <summary>Danh sách đỉnh dùng chung: hai điểm gần nhau hơn dung sai là một.</summary>
        private sealed class Nut
        {
            private readonly Hop _h; private readonly Dictionary<(long, long), List<int>> _o = new();
            public readonly List<Diem> Diem = new();
            public Nut(Hop h) { _h = h; }
            public int Lay(Diem p)
            {
                long x = (long)Math.Floor((p.X - _h.XMin) / 0.2), y = (long)Math.Floor((p.Y - _h.YMin) / 0.2);
                for (long i = x - 1; i <= x + 1; i++)
                    for (long j = y - 1; j <= y + 1; j++)
                        if (_o.TryGetValue((i, j), out var l)) foreach (int n in l) if ((Diem[n] - p).DoDai < Chum) return n;
                Diem.Add(p);
                if (!_o.TryGetValue((x, y), out var o)) _o[(x, y)] = o = new();
                o.Add(Diem.Count - 1); return Diem.Count - 1;
            }
        }

        /// <summary>Lưới ô để chỉ xét các cạnh, các mặt ở gần.</summary>
        private sealed class Luoi
        {
            private readonly Hop _h; private readonly int _n; private readonly List<int>?[] _o;
            public Luoi(Hop h, int n) { _h = h; _n = n; _o = new List<int>?[n * n]; }
            private int X(double x) => Math.Max(0, Math.Min(_n - 1, (int)((x - _h.XMin) / _h.Rong * _n)));
            private int Y(double y) => Math.Max(0, Math.Min(_n - 1, (int)((y - _h.YMin) / _h.Cao * _n)));
            public void Them(int i, Hop h)
            {
                for (int x = X(h.XMin); x <= X(h.XMax); x++) for (int y = Y(h.YMin); y <= Y(h.YMax); y++) (_o[y * _n + x] ??= new()).Add(i);
            }
            public IEnumerable<int> Tai(Diem p) => _o[Y(p.Y) * _n + X(p.X)] ?? (IEnumerable<int>)Array.Empty<int>();

            private IEnumerable<int> O(Diem a, Diem b)
            {
                double le = 0.2; int x0 = X(Math.Min(a.X, b.X) - le), x1 = X(Math.Max(a.X, b.X) + le), y0 = Y(Math.Min(a.Y, b.Y) - le), y1 = Y(Math.Max(a.Y, b.Y) + le);
                double rx = _h.Rong / _n, ry = _h.Cao / _n;
                for (int x = x0; x <= x1; x++)
                    for (int y = y0; y <= y1; y++)
                        if (x0 == x1 || y0 == y1 || new Hop(_h.XMin + x * rx, _h.YMin + y * ry, _h.XMin + (x + 1) * rx, _h.YMin + (y + 1) * ry).No(le).CatDoan(a, b)) yield return y * _n + x;
            }
            public void ThemDoan(int i, Diem a, Diem b) { foreach (int o in O(a, b)) (_o[o] ??= new()).Add(i); }
            public IEnumerable<int> QuaDoan(Diem a, Diem b)
            {
                var da = new HashSet<int>();
                foreach (int o in O(a, b)) if (_o[o] is { } l) foreach (int i in l) if (da.Add(i)) yield return i;
            }
        }
    }
}
