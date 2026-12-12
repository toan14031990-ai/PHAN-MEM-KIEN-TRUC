using System;
using System.Collections.Generic;
using System.Linq;

namespace ETABSv1
{
    internal sealed class TaiPb { public string Pat; public int Dir; public double D1, D2, V1, V2; public bool Rel; }

    /// <summary>Phần tử thanh không gian 12 bậc tự do (Euler–Bernoulli, bỏ biến dạng trượt), trục địa phương theo quy ước ETABS:
    /// trục 1 từ I đến J; thanh đứng: trục 2 = +X tổng thể; thanh khác: mặt 1-2 thẳng đứng, trục 2 hướng lên; trục 3 = 1 × 2;
    /// góc xoay quay trục 2, 3 quanh trục 1. Khớp đầu thanh khử tĩnh. Bậc tự do địa phương [u1 u2 u3 r1 r2 r3] tại I rồi J.</summary>
    internal sealed class PhanTu
    {
        public readonly int I, J;
        public readonly double L;
        private readonly double[,] _r = new double[3, 3];   // hàng = e1, e2, e3 theo toạ độ tổng thể
        private readonly double[,] _k;                      // độ cứng địa phương đã khử khớp
        private readonly bool[] _nha = new bool[12];
        public readonly double[,] Kg;                       // độ cứng tổng thể

        public PhanTu(int i, int j, double dx, double dy, double dz, double gocDo, double e, double g, double a, double i33, double i22, double jx, bool[] ki, bool[] kj)
        {
            I = i; J = j;
            L = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            var e1 = new[] { dx / L, dy / L, dz / L };
            double[] e2;
            if (Math.Abs(e1[2]) > 1 - 1e-9) e2 = new[] { 1.0, 0, 0 };
            else
            {
                e2 = new[] { -e1[2] * e1[0], -e1[2] * e1[1], 1 - e1[2] * e1[2] };
                double n = Math.Sqrt(e2[0] * e2[0] + e2[1] * e2[1] + e2[2] * e2[2]);
                for (int k = 0; k < 3; k++) e2[k] /= n;
            }
            var e3 = new[] { e1[1] * e2[2] - e1[2] * e2[1], e1[2] * e2[0] - e1[0] * e2[2], e1[0] * e2[1] - e1[1] * e2[0] };
            double t = gocDo * Math.PI / 180, c = Math.Cos(t), s = Math.Sin(t);
            for (int k = 0; k < 3; k++)
            {
                _r[0, k] = e1[k];
                _r[1, k] = c * e2[k] + s * e3[k];
                _r[2, k] = -s * e2[k] + c * e3[k];
            }
            var k0 = new double[12, 12];
            void D(int p, int q, double v) { k0[p, q] += v; if (p != q) k0[q, p] += v; }
            double ea = e * a / L, gj = g * jx / L;
            D(0, 0, ea); D(6, 6, ea); D(0, 6, -ea);
            D(3, 3, gj); D(9, 9, gj); D(3, 9, -gj);
            // uốn quanh trục 3 (u2, r3)
            double b = e * i33, l2 = L * L, l3 = l2 * L;
            D(1, 1, 12 * b / l3); D(7, 7, 12 * b / l3); D(1, 7, -12 * b / l3);
            D(1, 5, 6 * b / l2); D(1, 11, 6 * b / l2); D(5, 7, -6 * b / l2); D(7, 11, -6 * b / l2);
            D(5, 5, 4 * b / L); D(11, 11, 4 * b / L); D(5, 11, 2 * b / L);
            // uốn quanh trục 2 (u3, r2)
            b = e * i22;
            D(2, 2, 12 * b / l3); D(8, 8, 12 * b / l3); D(2, 8, -12 * b / l3);
            D(2, 4, -6 * b / l2); D(2, 10, -6 * b / l2); D(4, 8, 6 * b / l2); D(8, 10, 6 * b / l2);
            D(4, 4, 4 * b / L); D(10, 10, 4 * b / L); D(4, 10, 2 * b / L);
            for (int d = 0; d < 6; d++) { _nha[d] = ki[d]; _nha[6 + d] = kj[d]; }
            _kGoc = k0;
            _k = KhuTinh(k0, null, out _);
            Kg = new double[12, 12];
            var tk = new double[12, 12];
            for (int p = 0; p < 12; p++) for (int q = 0; q < 12; q++) { double v = 0; for (int m = 0; m < 12; m++) v += _k[p, m] * T(m, q); tk[p, q] = v; }
            for (int p = 0; p < 12; p++) for (int q = 0; q < 12; q++) { double v = 0; for (int m = 0; m < 12; m++) v += T(m, p) * tk[m, q]; Kg[p, q] = v; }
        }

        private double T(int p, int q) => p / 3 == q / 3 ? _r[p % 3, q % 3] : 0;

        public int[] Dof(int[] so)
        {
            var d = new int[12];
            for (int k = 0; k < 6; k++) { d[k] = so[I * 6 + k]; d[6 + k] = so[J * 6 + k]; }
            return d;
        }

        /// <summary>Khử tĩnh các bậc tự do nhả: K* = Kcc − Kcr Krr⁻¹ Krc; p* = pc − Kcr Krr⁻¹ pr (hàng/cột nhả = 0).</summary>
        private double[,] KhuTinh(double[,] k, double[] p, out double[] pc)
        {
            var r = new List<int>(); for (int d = 0; d < 12; d++) if (_nha[d]) r.Add(d);
            pc = p == null ? null : (double[])p.Clone();
            var kc = (double[,])k.Clone();
            if (r.Count == 0) return kc;
            int n = r.Count;
            var krr = new double[n, n];
            for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) krr[a, b] = k[r[a], r[b]];
            var inv = DaoNguoc(krr);
            for (int p1 = 0; p1 < 12; p1++)
                for (int q1 = 0; q1 < 12; q1++)
                {
                    if (_nha[p1] || _nha[q1]) { kc[p1, q1] = 0; continue; }
                    double s = 0;
                    for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) s += k[p1, r[a]] * inv[a, b] * k[r[b], q1];
                    kc[p1, q1] = k[p1, q1] - s;
                }
            if (pc != null)
            {
                for (int p1 = 0; p1 < 12; p1++)
                {
                    if (_nha[p1]) continue;
                    double s = 0;
                    for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) s += k[p1, r[a]] * inv[a, b] * p[r[b]];
                    pc[p1] = p[p1] - s;
                }
                foreach (var d in r) pc[d] = 0;
            }
            return kc;
        }

        private static double[,] DaoNguoc(double[,] a)
        {
            int n = a.GetLength(0);
            var m = new double[n, 2 * n];
            for (int i = 0; i < n; i++) { for (int j = 0; j < n; j++) m[i, j] = a[i, j]; m[i, n + i] = 1; }
            for (int c = 0; c < n; c++)
            {
                int p = c; for (int i = c + 1; i < n; i++) if (Math.Abs(m[i, c]) > Math.Abs(m[p, c])) p = i;
                if (Math.Abs(m[p, c]) < 1e-30) throw new InvalidOperationException("Khớp làm phần tử biến hình.");
                for (int j = 0; j < 2 * n; j++) { var t = m[c, j]; m[c, j] = m[p, j]; m[p, j] = t; }
                double d = m[c, c];
                for (int j = 0; j < 2 * n; j++) m[c, j] /= d;
                for (int i = 0; i < n; i++) if (i != c) { double f = m[i, c]; if (f != 0) for (int j = 0; j < 2 * n; j++) m[i, j] -= f * m[c, j]; }
            }
            var r = new double[n, n];
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) r[i, j] = m[i, n + j];
            return r;
        }

        // ───────── tải ─────────
        private static readonly double[] Gx = { -0.8611363115940526, -0.3399810435848563, 0.3399810435848563, 0.8611363115940526 };
        private static readonly double[] Gw = { 0.3478548451374538, 0.6521451548625461, 0.6521451548625461, 0.3478548451374538 };

        private IEnumerable<(double A, double B, double[] Qa, double[] Qb)> Doan(IEnumerable<TaiPb> tai)
        {
            foreach (var q in tai)
            {
                double d1 = q.D1, d2 = q.D2, v1 = q.V1, v2 = q.V2; int dir = q.Dir; bool rel = q.Rel;
                double a = rel ? d1 * L : d1, b = rel ? d2 * L : d2;
                int k = dir == 10 ? 2 : dir - 4; double dau = dir == 10 ? -1 : 1;
                var qa = new double[3]; var qb = new double[3];
                for (int m = 0; m < 3; m++) { qa[m] = _r[m, k] * dau * v1; qb[m] = _r[m, k] * dau * v2; }
                yield return (a, b, qa, qb);
            }
        }

        private static double[] Q(double[] qa, double[] qb, double a, double b, double x)
        {
            double t = b > a ? (x - a) / (b - a) : 0;
            return new[] { qa[0] + (qb[0] - qa[0]) * t, qa[1] + (qb[1] - qa[1]) * t, qa[2] + (qb[2] - qa[2]) * t };
        }

        /// <summary>Tải nút tương đương (địa phương, đã khử khớp) của danh sách tải phân bố.</summary>
        public double[] TaiQuyDoi(IEnumerable<TaiPb> tai)
        {
            var p = new double[12];
            foreach (var (a, b, qa, qb) in Doan(tai))
                for (int g = 0; g < 4; g++)
                {
                    double x = (a + b) / 2 + (b - a) / 2 * Gx[g], w = (b - a) / 2 * Gw[g];
                    var q = Q(qa, qb, a, b, x);
                    double s = x / L, s2 = s * s, s3 = s2 * s;
                    double n1 = 1 - s, n2 = s, h1 = 1 - 3 * s2 + 2 * s3, h2 = L * (s - 2 * s2 + s3), h3 = 3 * s2 - 2 * s3, h4 = L * (-s2 + s3);
                    p[0] += w * q[0] * n1; p[6] += w * q[0] * n2;
                    p[1] += w * q[1] * h1; p[5] += w * q[1] * h2; p[7] += w * q[1] * h3; p[11] += w * q[1] * h4;
                    p[2] += w * q[2] * h1; p[4] -= w * q[2] * h2; p[8] += w * q[2] * h3; p[10] -= w * q[2] * h4;
                }
            if (Array.IndexOf(_nha, true) < 0) return p;
            KhuTinhTai(p);
            return p;
        }

        private readonly double[,] _kGoc;

        private void KhuTinhTai(double[] p)
        {
            var r = new List<int>(); for (int d = 0; d < 12; d++) if (_nha[d]) r.Add(d);
            int n = r.Count;
            var krr = new double[n, n];
            for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) krr[a, b] = _kGoc[r[a], r[b]];
            var inv = DaoNguoc(krr);
            var pr = r.Select(d => p[d]).ToArray();
            for (int p1 = 0; p1 < 12; p1++)
            {
                if (_nha[p1]) continue;
                double s = 0;
                for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) s += _kGoc[p1, r[a]] * inv[a, b] * pr[b];
                p[p1] -= s;
            }
            foreach (var d in r) p[d] = 0;
        }

        public double[] RaTongThe(double[] v)
        {
            var g = new double[12];
            for (int p = 0; p < 12; p++) { double s = 0; for (int m = 0; m < 12; m++) s += T(m, p) * v[m]; g[p] = s; }
            return g;
        }

        /// <summary>Lực đầu thanh địa phương do nút tác dụng lên thanh: f = K*·u − p*.</summary>
        public double[] LucDau(double[] uTong, double[] p)
        {
            var ug = new double[12];
            for (int k = 0; k < 6; k++) { ug[k] = uTong[I * 6 + k]; ug[6 + k] = uTong[J * 6 + k]; }
            var ul = new double[12];
            for (int q = 0; q < 12; q++) { double s = 0; for (int m = 0; m < 12; m++) s += T(q, m) * ug[m]; ul[q] = s; }
            var f = new double[12];
            for (int q = 0; q < 12; q++) { double s = 0; for (int m = 0; m < 12; m++) s += _k[q, m] * ul[m]; f[q] = s - p[q]; }
            return f;
        }

        /// <summary>Nội lực tại x (mặt cắt dương, hệ địa phương): F = −(fI + ∫₀ˣq); M = −MI + x·(e1×fI) − ∫₀ˣ (s−x)(e1×q) ds. [P V2 V3 T M2 M3].</summary>
        public double[] NoiLuc(double[] f, IEnumerable<TaiPb> tai, double x)
        {
            double[] F = { -f[0], -f[1], -f[2] };
            double[] M = { -f[3], -f[4] - x * f[2], -f[5] + x * f[1] };
            foreach (var (a, b, qa, qb) in Doan(tai))
            {
                double e = Math.Min(b, x);
                if (e <= a) continue;
                for (int g = 0; g < 4; g++)
                {
                    double s = (a + e) / 2 + (e - a) / 2 * Gx[g], w = (e - a) / 2 * Gw[g];
                    var q = Q(qa, qb, a, b, s);
                    F[0] -= w * q[0]; F[1] -= w * q[1]; F[2] -= w * q[2];
                    // − ∫ (s−x)·(0, −q3, q2)
                    M[1] += w * (s - x) * q[2];
                    M[2] -= w * (s - x) * q[1];
                }
            }
            return new[] { F[0], F[1], F[2], M[0], M[1], M[2] };
        }
    }
}
