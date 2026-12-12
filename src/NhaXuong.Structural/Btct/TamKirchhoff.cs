using System;
using System.Collections.Generic;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Hệ số nội lực ô bản chữ nhật chịu tải phân bố đều q, chuẩn hoá theo cạnh ngắn l1:
    /// M = α·q·l1², w = αw·q·l1⁴/D. Mx: mô men làm việc theo phương x (cốt thép chạy theo x).</summary>
    public sealed record HeSoOBan(double Lx, double Ly, double AlphaX, double AlphaY, double AlphaXTrai, double AlphaXPhai, double AlphaYDuoi, double AlphaYTren, double AlphaW);

    /// <summary>Giải tấm mỏng Kirchhoff chữ nhật bằng sai phân hữu hạn (lưới đều, sơ đồ 13 điểm).
    /// Cạnh ngàm: w = 0, ∂w/∂n = 0 (nút ảo w₋₁ = w₁); cạnh tựa khớp: w = 0, M = 0 (w₋₁ = −w₁).</summary>
    public static class TamKirchhoff
    {
        private static readonly Dictionary<string, HeSoOBan> _cache = new();

        /// <param name="ngam">ngàm theo thứ tự cạnh: x = 0, x = lx, y = 0, y = ly.</param>
        public static HeSoOBan Giai(double lx, double ly, bool[] ngam, double nu, int chiaCanhNgan = 24)
        {
            string khoa = $"{lx:0.###}|{ly:0.###}|{string.Join(",", ngam)}|{nu}|{chiaCanhNgan}";
            lock (_cache) if (_cache.TryGetValue(khoa, out var c)) return c;
            double l1 = Math.Min(lx, ly);
            int nx = Math.Max(4, 2 * (int)Math.Round(chiaCanhNgan * lx / l1 / 2));
            int ny = Math.Max(4, 2 * (int)Math.Round(chiaCanhNgan * ly / l1 / 2));
            double hx = lx / nx, hy = ly / ny;
            int mx = nx - 1, my = ny - 1, n = mx * my;
            int bw = 2 * mx; // nửa bề rộng dải
            var a = new double[n, 2 * bw + 1];
            var f = new double[n];
            double sx0 = ngam[0] ? 1 : -1, sx1 = ngam[1] ? 1 : -1, sy0 = ngam[2] ? 1 : -1, sy1 = ngam[3] ? 1 : -1;
            int K(int i, int j) => (j - 1) * mx + (i - 1);
            void Them(int row, int i, int j, double v)
            {
                // ánh xạ nút ngoài biên về nút trong qua điều kiện biên
                if (i == 0 || i == nx || j == 0 || j == ny) return;
                if (i == -1) { i = 1; v *= sx0; }
                if (i == nx + 1) { i = nx - 1; v *= sx1; }
                if (j == -1) { j = 1; v *= sy0; }
                if (j == ny + 1) { j = ny - 1; v *= sy1; }
                int col = K(i, j);
                a[row, col - row + bw] += v;
            }
            double cx4 = 1 / Math.Pow(hx, 4), cy4 = 1 / Math.Pow(hy, 4), cxy = 2 / (hx * hx * hy * hy);
            double[] c4 = { 1, -4, 6, -4, 1 }, c2 = { 1, -2, 1 };
            for (int j = 1; j < ny; j++)
                for (int i = 1; i < nx; i++)
                {
                    int r = K(i, j);
                    for (int k = -2; k <= 2; k++) { Them(r, i + k, j, c4[k + 2] * cx4); Them(r, i, j + k, c4[k + 2] * cy4); }
                    for (int p = -1; p <= 1; p++) for (int q = -1; q <= 1; q++) Them(r, i + p, j + q, c2[p + 1] * c2[q + 1] * cxy);
                    f[r] = 1; // q/D = 1
                }
            var w = GiaiDai(a, f, bw);
            double W(int i, int j)
            {
                if (i == 0 || i == nx || j == 0 || j == ny) return 0;
                if (i == -1) return sx0 * W(1, j);
                if (i == nx + 1) return sx1 * W(nx - 1, j);
                if (j == -1) return sy0 * W(i, 1);
                if (j == ny + 1) return sy1 * W(i, ny - 1);
                return w[K(i, j)];
            }
            double Wxx(int i, int j) => (W(i - 1, j) - 2 * W(i, j) + W(i + 1, j)) / (hx * hx);
            double Wyy(int i, int j) => (W(i, j - 1) - 2 * W(i, j) + W(i, j + 1)) / (hy * hy);
            double mxMax = 0, myMax = 0, wMax = 0;
            for (int j = 1; j < ny; j++)
                for (int i = 1; i < nx; i++)
                {
                    double wxx = Wxx(i, j), wyy = Wyy(i, j);
                    mxMax = Math.Max(mxMax, -(wxx + nu * wyy));
                    myMax = Math.Max(myMax, -(wyy + nu * wxx));
                    wMax = Math.Max(wMax, W(i, j));
                }
            double Bien(int canh)
            {
                double m = 0;
                if (canh <= 1) { int i = canh == 0 ? 0 : nx; for (int j = 1; j < ny; j++) m = Math.Min(m, -Wxx(i, j)); }
                else { int j = canh == 2 ? 0 : ny; for (int i = 1; i < nx; i++) m = Math.Min(m, -Wyy(i, j)); }
                return ngam[canh] ? m : 0;
            }
            double s = l1 * l1;
            var kq = new HeSoOBan(lx, ly, mxMax / s, myMax / s, Bien(0) / s, Bien(1) / s, Bien(2) / s, Bien(3) / s, wMax / (s * s));
            lock (_cache) _cache[khoa] = kq;
            return kq;
        }

        /// <summary>Khử Gauss ma trận dải (đối xứng xác định dương, không đổi hàng).</summary>
        private static double[] GiaiDai(double[,] a, double[] f, int bw)
        {
            int n = f.Length;
            var b = (double[])f.Clone();
            for (int k = 0; k < n; k++)
            {
                double p = a[k, bw];
                int iMax = Math.Min(n - 1, k + bw);
                for (int i = k + 1; i <= iMax; i++)
                {
                    double l = a[i, k - i + bw];
                    if (l == 0) continue;
                    l /= p;
                    int jMax = Math.Min(n - 1, k + bw);
                    for (int j = k; j <= jMax; j++) a[i, j - i + bw] -= l * a[k, j - k + bw];
                    b[i] -= l * b[k];
                }
            }
            var x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double s = b[i];
                int jMax = Math.Min(n - 1, i + bw);
                for (int j = i + 1; j <= jMax; j++) s -= a[i, j - i + bw] * x[j];
                x[i] = s / a[i, bw];
            }
            return x;
        }
    }
}
