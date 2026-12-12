using System;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Kết quả kiểm tra tiết diện chữ nhật cốt đối xứng chịu nén (kéo) lệch tâm phẳng (TCVN 5574:2018 8.1.2.4, 8.1.2.5).</summary>
    public sealed class KetQuaNenLechTam
    {
        public double N, M, Ea, E0, L0, Lamda, PhiL, DeltaE, D, Ncr, Eta, E, X, Xi, SigmaS, MGh, NeVe, HeSo;
        public bool Keo, VungNenNho, VuotNcr;
        public string TruongHop = "";
    }

    public static class TinhCot
    {
        /// <summary>Kiểm tra tiết diện b×h (h trong mặt phẳng uốn), cốt mỗi phía As (= As'), khoảng cách trọng tâm a.
        /// N dương khi NÉN (N, M: N, N·mm). l = chiều dài thực (để tính ea), l0 = chiều dài tính toán. mL, nL: phần dài hạn của M, N (để tính φL).</summary>
        public static KetQuaNenLechTam KiemTra(double n, double m, double mL, double nL, double b, double h, double a, double As, double l, double l0, BeTong bt, CotThep th)
        {
            var r = new KetQuaNenLechTam { N = n, M = m, L0 = l0 };
            double h0 = h - a, zs = h0 - a;
            r.Ea = Math.Max(Math.Max(l / 600, h / 30), 10);
            if (n <= 0)
            {
                // kéo lệch tâm: toàn bộ mô men và lực kéo do cặp cốt thép chịu (thiên an toàn)
                r.Keo = true;
                double nk = -n;
                r.E0 = nk > 1e-9 ? Math.Abs(m) / nk : 0;
                r.E = r.E0 + zs / 2;
                r.MGh = th.Rs * As * zs;
                r.NeVe = nk * r.E + (nk < 1e-9 ? Math.Abs(m) : 0);
                r.HeSo = r.NeVe / r.MGh;
                r.Eta = 1; r.TruongHop = "kéo lệch tâm";
                return r;
            }
            r.E0 = Math.Max(Math.Abs(m) / n, r.Ea);
            double i = h / Math.Sqrt(12);
            r.Lamda = l0 / i;
            if (l0 / h <= 4) { r.Eta = 1; r.PhiL = 1; }
            else
            {
                double m1 = Math.Abs(m) + n * zs / 2, m1L = Math.Abs(mL) + Math.Max(0, nL) * zs / 2;
                r.PhiL = Math.Min(2, 1 + (m1 > 0 ? m1L / m1 : 1));
                r.DeltaE = Math.Max(0.15, Math.Min(1.5, r.E0 / h));
                double kb = 0.15 / (r.PhiL * (0.3 + r.DeltaE));
                double ib = b * h * h * h / 12, iS = 2 * As * Math.Pow(h / 2 - a, 2);
                r.D = kb * bt.Eb * ib + 0.7 * th.Es * iS;
                r.Ncr = Math.PI * Math.PI * r.D / (l0 * l0);
                if (n >= r.Ncr) { r.VuotNcr = true; r.Eta = double.PositiveInfinity; r.HeSo = 99; r.TruongHop = "N ≥ Ncr: mất ổn định"; return r; }
                r.Eta = 1 / (1 - n / r.Ncr);
            }
            r.E = r.E0 * r.Eta + zs / 2;
            double xiR = th.XiR;
            double SigS(double x)
            {
                double xi = x / h0;
                if (xi <= xiR) return th.Rs;
                return Math.Max(-th.Rsc, (2 * (1 - xi) / (1 - xiR) - 1) * th.Rs);
            }
            double F(double x) => bt.Rb * b * x + th.Rsc * As - SigS(x) * As - n;
            double xMax = h;
            if (F(xMax) < 0)
            {
                // lực dọc vượt khả năng chịu nén đúng tâm của tiết diện
                double nMax = bt.Rb * b * h + 2 * th.Rsc * As;
                r.X = h; r.Xi = h / h0; r.SigmaS = -th.Rsc;
                r.MGh = bt.Rb * b * h * (h0 - h / 2) + th.Rsc * As * zs;
                r.NeVe = n * r.E;
                r.HeSo = Math.Max(n / nMax, r.NeVe / r.MGh);
                r.TruongHop = "nén lệch tâm bé – vượt khả năng chịu nén";
                return r;
            }
            double lo = 0, hi = xMax;
            if (F(0) >= 0) hi = 0;
            for (int k = 0; k < 100 && hi > 0; k++) { double mid = (lo + hi) / 2; if (F(mid) < 0) lo = mid; else hi = mid; }
            double xx = hi;
            r.X = xx; r.Xi = xx / h0; r.SigmaS = SigS(xx);
            if (xx < 2 * a)
            {
                // vùng nén nhỏ (x < 2a'): cốt nén không đạt Rsc – lấy mô men quanh trọng tâm cốt nén: N·e' ≤ Rs·As·(h0 − a'),
                // e' = η·e0 − zs/2 (TCVN 5574:2018 8.1.2.4, cách tính thông dụng). Nếu e' ≤ 0 (lực gần tâm) bỏ qua A's: x = (N + Rs·As)/(Rb·b).
                r.VungNenNho = true;
                double e1 = r.E0 * r.Eta - zs / 2;
                if (e1 > 0) { r.MGh = th.Rs * As * zs; r.NeVe = n * e1; }
                else
                {
                    double x2 = Math.Min(h0, (n + th.Rs * As) / (bt.Rb * b));
                    r.MGh = bt.Rb * b * x2 * (h0 - x2 / 2); r.NeVe = n * r.E;
                }
                r.HeSo = r.NeVe / r.MGh;
                r.TruongHop = "nén lệch tâm lớn, x < 2a' (cốt nén chưa đạt Rsc)";
                return r;
            }
            double xm = Math.Min(xx, h0);
            r.MGh = bt.Rb * b * xm * (h0 - xm / 2) + th.Rsc * As * zs;
            r.NeVe = n * r.E;
            r.HeSo = r.NeVe / r.MGh;
            r.TruongHop = r.Xi <= xiR ? "nén lệch tâm lớn (ξ ≤ ξR)" : "nén lệch tâm bé (ξ > ξR)";
            return r;
        }

        /// <summary>Hệ số μmin mỗi phía theo độ mảnh λ = l0/i (TCVN 5574:2018 10.3.6.1).</summary>
        public static double MuMinMotPhia(double lamda) =>
            lamda <= 17 ? 0.001 : lamda >= 87 ? 0.0025 : 0.001 + 0.0015 * (lamda - 17) / 70;
    }
}
