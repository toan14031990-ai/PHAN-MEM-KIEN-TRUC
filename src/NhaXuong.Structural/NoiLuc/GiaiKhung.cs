using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Structural.NoiLuc
{
    /// <summary>Sơ đồ biến hình hoặc thiếu liên kết: ma trận độ cứng suy biến.</summary>
    public sealed class SoDoBienHinhException : InvalidOperationException
    {
        public SoDoBienHinhException(string m) : base(m) { }
    }

    /// <summary>Nội lực tại một tiết diện: N (+ kéo), V, M (+ căng thớ phía −y địa phương, tức thớ dưới với thanh nằm ngang đi từ trái sang phải). kN, kNm.</summary>
    public readonly record struct NoiLucTietDien(double N, double V, double M)
    {
        public static NoiLucTietDien operator +(NoiLucTietDien a, NoiLucTietDien b) => new(a.N + b.N, a.V + b.V, a.M + b.M);
        public static NoiLucTietDien operator *(NoiLucTietDien a, double k) => new(a.N * k, a.V * k, a.M * k);
    }

    /// <summary>Kết quả giải một trường hợp tải.</summary>
    public sealed class KetQuaTruongHop
    {
        public string Ma { get; set; } = "";
        /// <summary>Chuyển vị nút: [uY, uZ, θ] × số nút (m, rad).</summary>
        public double[] ChuyenVi { get; set; } = Array.Empty<double>();
        /// <summary>Lực đầu thanh trong hệ địa phương, do nút tác dụng lên thanh: [Nđ, Vđ, Mđ, Nc, Vc, Mc] mỗi thanh.</summary>
        public double[][] LucDauThanh { get; set; } = Array.Empty<double[]>();
        /// <summary>Tải phân bố trên thanh, hệ địa phương: [px đầu, py đầu, px cuối, py cuối] mỗi thanh (kN/m).</summary>
        public double[][] TaiDiaPhuong { get; set; } = Array.Empty<double[]>();
        /// <summary>Phản lực gối: nút → [RY, RZ, M] (kN, kNm), chỉ các nút có gối.</summary>
        public Dictionary<int, double[]> PhanLuc { get; set; } = new();
        /// <summary>Tổng ngoại lực đặt vào (FY, FZ, M quanh gốc toạ độ).</summary>
        public (double FY, double FZ, double M) TongTai { get; set; }
        /// <summary>Dư cân bằng: tổng tải + tổng phản lực (lý tưởng = 0).</summary>
        public (double FY, double FZ, double M) DuCanBang { get; set; }
    }

    /// <summary>Giải khung phẳng bằng phương pháp phần tử hữu hạn thanh (ma trận độ cứng trực tiếp, thanh Euler–Bernoulli,
    /// kể biến dạng dọc trục, bỏ qua biến dạng trượt và hiệu ứng bậc hai). Khớp đầu thanh xử lý bằng khử tĩnh (static condensation).
    /// Nội lực dọc thanh phục hồi chính xác từ lực đầu thanh và tải phân bố tuyến tính (M bậc ba, V bậc hai).</summary>
    public sealed class GiaiKhung
    {
        public SoDoTinh SoDo { get; }
        public List<KetQuaTruongHop> KetQua { get; } = new();
        /// <summary>Các bậc tự do xoay được giữ thêm vì mọi thanh nối vào nút đều khớp (xoay nút không xác định, không ảnh hưởng nội lực).</summary>
        public List<int> NutGiuXoayThem { get; } = new();

        private readonly int _n;

        public GiaiKhung(SoDoTinh s) { SoDo = s; _n = s.Nut.Count * 3; }

        public static GiaiKhung Giai(SoDoTinh s) { var g = new GiaiKhung(s); g.Chay(); return g; }

        public KetQuaTruongHop LayKetQua(string ma) => KetQua.First(k => k.Ma == ma);

        // ───────────────────────────── ma trận phần tử ─────────────────────────────

        internal static double[,] DoCungDiaPhuong(double e, double a, double i, double l)
        {
            double ea = e * a / l, k1 = 12 * e * i / (l * l * l), k2 = 6 * e * i / (l * l), k3 = 4 * e * i / l, k4 = 2 * e * i / l;
            return new double[,]
            {
                { ea, 0, 0, -ea, 0, 0 },
                { 0, k1, k2, 0, -k1, k2 },
                { 0, k2, k3, 0, -k2, k4 },
                { -ea, 0, 0, ea, 0, 0 },
                { 0, -k1, -k2, 0, k1, -k2 },
                { 0, k2, k4, 0, -k2, k3 },
            };
        }

        /// <summary>Lực đầu ngàm (do ngàm tác dụng lên thanh hai đầu ngàm) dưới tải phân bố tuyến tính địa phương.</summary>
        internal static double[] LucDauNgam(double pxa, double pya, double pxb, double pyb, double l)
        {
            double w = pya, t = pyb - pya;
            return new[]
            {
                -(2 * pxa + pxb) * l / 6,
                -w * l / 2 - 3 * t * l / 20,
                -w * l * l / 12 - t * l * l / 30,
                -(pxa + 2 * pxb) * l / 6,
                -w * l / 2 - 7 * t * l / 20,
                w * l * l / 12 + t * l * l / 20,
            };
        }

        /// <summary>Khử tĩnh các bậc tự do khớp (chỉ số 2 và/hoặc 5): k' = kcc − kcr·krr⁻¹·krc, R' = Rc − kcr·krr⁻¹·Rr.</summary>
        internal static void KhuKhop(double[,] k, double[] r, bool khopDau, bool khopCuoi)
        {
            var rel = new List<int>();
            if (khopDau) rel.Add(2);
            if (khopCuoi) rel.Add(5);
            if (rel.Count == 0) return;
            int m = rel.Count;
            var krr = new double[m, m];
            for (int a = 0; a < m; a++) for (int b = 0; b < m; b++) krr[a, b] = k[rel[a], rel[b]];
            var inv = DaoNguocNho(krr);
            var kOld = (double[,])k.Clone();
            var rOld = (double[])r.Clone();
            for (int p = 0; p < 6; p++)
            {
                for (int q = 0; q < 6; q++)
                {
                    double s = 0;
                    for (int a = 0; a < m; a++) for (int b = 0; b < m; b++) s += kOld[p, rel[a]] * inv[a, b] * kOld[rel[b], q];
                    k[p, q] = kOld[p, q] - s;
                }
                double sr = 0;
                for (int a = 0; a < m; a++) for (int b = 0; b < m; b++) sr += kOld[p, rel[a]] * inv[a, b] * rOld[rel[b]];
                r[p] = rOld[p] - sr;
            }
            foreach (var x in rel) { for (int q = 0; q < 6; q++) { k[x, q] = 0; k[q, x] = 0; } r[x] = 0; }
        }

        private static double[,] DaoNguocNho(double[,] a)
        {
            int m = a.GetLength(0);
            if (m == 1) return new[,] { { 1 / a[0, 0] } };
            double det = a[0, 0] * a[1, 1] - a[0, 1] * a[1, 0];
            if (Math.Abs(det) < 1e-300) throw new SoDoBienHinhException("Thanh có khớp ở cả hai đầu và không có độ cứng chống xoay.");
            return new[,] { { a[1, 1] / det, -a[0, 1] / det }, { -a[1, 0] / det, a[0, 0] / det } };
        }

        internal (double[,] K, double[] R) PhanTuDaKhu(ThanhTinh t, double[] taiDp)
        {
            var (_, _, l) = SoDo.Huong(t);
            var td = t.TietDien;
            var k = DoCungDiaPhuong(td.E, td.A, td.I, l);
            var r = LucDauNgam(taiDp[0], taiDp[1], taiDp[2], taiDp[3], l);
            KhuKhop(k, r, t.KhopDau, t.KhopCuoi);
            return (k, r);
        }

        // ───────────────────────────── giải ─────────────────────────────

        public void Chay()
        {
            var s = SoDo;
            if (s.Nut.Count == 0 || s.Thanh.Count == 0) throw new SoDoBienHinhException("Sơ đồ tính không có nút hoặc thanh.");
            foreach (var t in s.Thanh)
            {
                if (s.ChieuDai(t) < 1e-6) throw new SoDoBienHinhException($"Thanh {t.So} ({t.PhanTu}) có chiều dài bằng 0.");
                if (t.TietDien.E <= 0 || t.TietDien.A <= 0 || t.TietDien.I <= 0) throw new SoDoBienHinhException($"Thanh {t.So} ({t.PhanTu}) có E, A hoặc I không dương.");
            }
            int nth = s.TruongHop.Count;
            int nt = s.Thanh.Count;

            // Tải địa phương mỗi thanh, mỗi trường hợp
            var taiDp = new double[nth][][];
            for (int c = 0; c < nth; c++)
            {
                taiDp[c] = new double[nt][];
                for (int e = 0; e < nt; e++) taiDp[c][e] = new double[4];
                foreach (var q in s.TruongHop[c].Thanh)
                {
                    var t = s.Thanh[q.Thanh];
                    var (cs, sn, _) = s.Huong(t);
                    var p = taiDp[c][q.Thanh];
                    p[0] += cs * q.QY1 + sn * q.QZ1;
                    p[1] += -sn * q.QY1 + cs * q.QZ1;
                    p[2] += cs * q.QY2 + sn * q.QZ2;
                    p[3] += -sn * q.QY2 + cs * q.QZ2;
                }
            }

            // Ma trận độ cứng tổng thể (không phụ thuộc tải) và vectơ tải
            var K = new double[_n, _n];
            var F = new double[nth, _n];
            var kDaKhu = new double[nt][,];
            for (int e = 0; e < nt; e++)
            {
                var t = s.Thanh[e];
                var (k, _) = PhanTuDaKhu(t, new double[4]);
                kDaKhu[e] = k;
                var kg = DoiSangTongThe(k, t);
                var dof = Bac(t);
                for (int a = 0; a < 6; a++) for (int b = 0; b < 6; b++) K[dof[a], dof[b]] += kg[a, b];
            }
            var rDaKhu = new double[nth][][];
            for (int c = 0; c < nth; c++)
            {
                rDaKhu[c] = new double[nt][];
                for (int e = 0; e < nt; e++)
                {
                    var t = s.Thanh[e];
                    var (_, r) = PhanTuDaKhu(t, taiDp[c][e]);
                    rDaKhu[c][e] = r;
                    var rg = DoiVectoSangTongThe(r, t);
                    var dof = Bac(t);
                    for (int a = 0; a < 6; a++) F[c, dof[a]] -= rg[a];
                }
                foreach (var p in s.TruongHop[c].Nut)
                {
                    F[c, 3 * p.Nut] += p.FY; F[c, 3 * p.Nut + 1] += p.FZ; F[c, 3 * p.Nut + 2] += p.M;
                }
            }

            // Bậc tự do bị giữ
            var giu = new bool[_n];
            foreach (var nut in s.Nut)
            {
                giu[3 * nut.So] = nut.GiuY; giu[3 * nut.So + 1] = nut.GiuZ; giu[3 * nut.So + 2] = nut.GiuXoay;
            }
            double maxDiag = Enumerable.Range(0, _n).Max(i => Math.Abs(K[i, i]));
            foreach (var nut in s.Nut)
            {
                int d = 3 * nut.So + 2;
                if (!giu[d] && Math.Abs(K[d, d]) <= 1e-12 * maxDiag) { giu[d] = true; NutGiuXoayThem.Add(nut.So); }
            }
            foreach (var nut in s.Nut)
                if (!s.Thanh.Any(t => t.NutDau == nut.So || t.NutCuoi == nut.So))
                    throw new SoDoBienHinhException($"Nút {nut.So} (Y = {nut.Y:0.###}, Z = {nut.Z:0.###}) không nối với thanh nào.");

            var tu = Enumerable.Range(0, _n).Where(i => !giu[i]).ToArray();
            int m = tu.Length;
            var Kr = new double[m, m];
            for (int a = 0; a < m; a++) for (int b = 0; b < m; b++) Kr[a, b] = K[tu[a], tu[b]];
            var L = Cholesky(Kr, tu);

            for (int c = 0; c < nth; c++)
            {
                var f = new double[m];
                for (int a = 0; a < m; a++) f[a] = F[c, tu[a]];
                var x = GiaiTamGiac(L, f);
                var d = new double[_n];
                for (int a = 0; a < m; a++) d[tu[a]] = x[a];

                var kq = new KetQuaTruongHop { Ma = s.TruongHop[c].Ma, ChuyenVi = d, LucDauThanh = new double[nt][], TaiDiaPhuong = taiDp[c] };
                var nutLuc = new double[_n];
                for (int e = 0; e < nt; e++)
                {
                    var t = s.Thanh[e];
                    var dof = Bac(t);
                    var dg = new double[6];
                    for (int a = 0; a < 6; a++) dg[a] = d[dof[a]];
                    var dl = DoiVectoSangDiaPhuong(dg, t);
                    var fe = new double[6];
                    for (int a = 0; a < 6; a++)
                    {
                        double v = rDaKhu[c][e][a];
                        for (int b = 0; b < 6; b++) v += kDaKhu[e][a, b] * dl[b];
                        fe[a] = v;
                    }
                    kq.LucDauThanh[e] = fe;
                    var fg = DoiVectoSangTongThe(fe, t);
                    for (int a = 0; a < 6; a++) nutLuc[dof[a]] += fg[a];
                }
                // Phản lực = lực thanh tác dụng lên nút (ngược dấu) ... cân bằng nút: Σ lực thanh lên nút + tải nút + phản lực = 0
                var taiNut = new double[_n];
                foreach (var p in s.TruongHop[c].Nut) { taiNut[3 * p.Nut] += p.FY; taiNut[3 * p.Nut + 1] += p.FZ; taiNut[3 * p.Nut + 2] += p.M; }
                foreach (var nut in s.Nut)
                {
                    int i0 = 3 * nut.So;
                    if (!(giu[i0] || giu[i0 + 1] || giu[i0 + 2]) || NutGiuXoayThem.Contains(nut.So) && nut.Goi == LoaiGoi.Khong) continue;
                    // lực thanh tác dụng lên nút = −(lực nút tác dụng lên thanh)
                    var r = new double[3];
                    for (int a = 0; a < 3; a++) r[a] = giu[i0 + a] ? nutLuc[i0 + a] - taiNut[i0 + a] : 0;
                    kq.PhanLuc[nut.So] = r;
                }
                // Cân bằng tổng thể
                double fy = 0, fz = 0, mo = 0;
                foreach (var p in s.TruongHop[c].Nut)
                {
                    var nut = s.Nut[p.Nut];
                    fy += p.FY; fz += p.FZ; mo += p.M + nut.Y * p.FZ - nut.Z * p.FY;
                }
                foreach (var q in s.TruongHop[c].Thanh)
                {
                    var t = s.Thanh[q.Thanh];
                    var a = s.Nut[t.NutDau]; var b = s.Nut[t.NutCuoi];
                    double l = s.ChieuDai(t);
                    // hợp lực và điểm đặt của tải tuyến tính theo từng thành phần
                    (double P, double Y, double Z) Hop(double q1, double q2)
                    {
                        double p = (q1 + q2) / 2 * l;
                        double xi = Math.Abs(q1 + q2) < 1e-15 ? 0.5 : (q1 + 2 * q2) / (3 * (q1 + q2));
                        return (p, a.Y + xi * (b.Y - a.Y), a.Z + xi * (b.Z - a.Z));
                    }
                    // tách phần đều + phần tam giác để điểm đặt luôn xác định
                    foreach (var (u1, u2, w1, w2) in new[] { (q.QY1, q.QY1, q.QZ1, q.QZ1), (0.0, q.QY2 - q.QY1, 0.0, q.QZ2 - q.QZ1) })
                    {
                        var (py, yy, zy) = Hop(u1, u2);
                        var (pz, yz, zz) = Hop(w1, w2);
                        fy += py; fz += pz; mo += yz * pz - zy * py;
                    }
                }
                kq.TongTai = (fy, fz, mo);
                double ry = 0, rz = 0, rm = 0;
                foreach (var kv in kq.PhanLuc)
                {
                    var nut = s.Nut[kv.Key]; var r = kv.Value;
                    ry += r[0]; rz += r[1]; rm += r[2] + nut.Y * r[1] - nut.Z * r[0];
                }
                kq.DuCanBang = (fy + ry, fz + rz, mo + rm);
                KetQua.Add(kq);
            }
        }

        private int[] Bac(ThanhTinh t) => new[] { 3 * t.NutDau, 3 * t.NutDau + 1, 3 * t.NutDau + 2, 3 * t.NutCuoi, 3 * t.NutCuoi + 1, 3 * t.NutCuoi + 2 };

        private double[,] DoiSangTongThe(double[,] k, ThanhTinh t)
        {
            var (c, s, _) = SoDo.Huong(t);
            var T = MaTranQuay(c, s);
            var kg = new double[6, 6];
            for (int a = 0; a < 6; a++)
                for (int b = 0; b < 6; b++)
                {
                    double v = 0;
                    for (int p = 0; p < 6; p++)
                    {
                        if (T[p, a] == 0) continue;
                        for (int q = 0; q < 6; q++) if (T[q, b] != 0) v += T[p, a] * k[p, q] * T[q, b];
                    }
                    kg[a, b] = v;
                }
            return kg;
        }

        private static double[,] MaTranQuay(double c, double s)
        {
            var T = new double[6, 6];
            for (int o = 0; o < 6; o += 3) { T[o, o] = c; T[o, o + 1] = s; T[o + 1, o] = -s; T[o + 1, o + 1] = c; T[o + 2, o + 2] = 1; }
            return T;
        }

        internal double[] DoiVectoSangTongThe(double[] v, ThanhTinh t)
        {
            var (c, s, _) = SoDo.Huong(t);
            return new[] { c * v[0] - s * v[1], s * v[0] + c * v[1], v[2], c * v[3] - s * v[4], s * v[3] + c * v[4], v[5] };
        }

        internal double[] DoiVectoSangDiaPhuong(double[] v, ThanhTinh t)
        {
            var (c, s, _) = SoDo.Huong(t);
            return new[] { c * v[0] + s * v[1], -s * v[0] + c * v[1], v[2], c * v[3] + s * v[4], -s * v[3] + c * v[4], v[5] };
        }

        private double[,] Cholesky(double[,] a, int[] tu)
        {
            int m = a.GetLength(0);
            var l = new double[m, m];
            double maxD = 0;
            for (int i = 0; i < m; i++) maxD = Math.Max(maxD, Math.Abs(a[i, i]));
            for (int j = 0; j < m; j++)
            {
                double s = a[j, j];
                for (int k = 0; k < j; k++) s -= l[j, k] * l[j, k];
                if (s <= 1e-11 * maxD)
                {
                    int bac = tu[j], nut = bac / 3;
                    string[] ten = { "chuyển vị ngang Y", "chuyển vị đứng Z", "xoay" };
                    var n = SoDo.Nut[nut];
                    throw new SoDoBienHinhException($"Sơ đồ biến hình hoặc thiếu liên kết: {ten[bac % 3]} tại nút {nut} (Y = {n.Y:0.###} m, Z = {n.Z:0.###} m) không bị cản. Kiểm tra gối tựa và khớp.");
                }
                l[j, j] = Math.Sqrt(s);
                for (int i = j + 1; i < m; i++)
                {
                    double v = a[i, j];
                    for (int k = 0; k < j; k++) v -= l[i, k] * l[j, k];
                    l[i, j] = v / l[j, j];
                }
            }
            return l;
        }

        private static double[] GiaiTamGiac(double[,] l, double[] b)
        {
            int m = b.Length;
            var y = new double[m];
            for (int i = 0; i < m; i++)
            {
                double s = b[i];
                for (int k = 0; k < i; k++) s -= l[i, k] * y[k];
                y[i] = s / l[i, i];
            }
            var x = new double[m];
            for (int i = m - 1; i >= 0; i--)
            {
                double s = y[i];
                for (int k = i + 1; k < m; k++) s -= l[k, i] * x[k];
                x[i] = s / l[i, i];
            }
            return x;
        }

        // ───────────────────────────── nội lực dọc thanh ─────────────────────────────

        /// <summary>Nội lực tại khoảng cách x (m) từ đầu thanh, một trường hợp tải.</summary>
        public static NoiLucTietDien NoiLucTai(KetQuaTruongHop kq, int thanh, double x, double l)
        {
            var f = kq.LucDauThanh[thanh];
            var p = kq.TaiDiaPhuong[thanh];
            double pxa = p[0], pya = p[1], dpx = p[2] - p[0], dpy = p[3] - p[1];
            double ipx = pxa * x + dpx * x * x / (2 * l);
            double ipy = pya * x + dpy * x * x / (2 * l);
            double impy = pya * x * x / 2 + dpy * x * x * x / (6 * l);
            double n = -f[0] - ipx;
            double v = f[1] + ipy;
            double mm = -f[2] + x * f[1] + impy;
            return new NoiLucTietDien(n, v, mm);
        }

        public NoiLucTietDien NoiLucTai(string truongHop, int thanh, double x) => NoiLucTai(LayKetQua(truongHop), thanh, x, SoDo.ChieuDai(SoDo.Thanh[thanh]));

        /// <summary>Chuyển vị nút (uY, uZ m; θ rad).</summary>
        public (double UY, double UZ, double Xoay) ChuyenViNut(string truongHop, int nut)
        {
            var d = LayKetQua(truongHop).ChuyenVi;
            return (d[3 * nut], d[3 * nut + 1], d[3 * nut + 2]);
        }
    }
}
