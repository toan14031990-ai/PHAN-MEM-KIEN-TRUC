using System;
using System.Collections.Concurrent;
using NhaXuong.Core.KetCau;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Loại tiết diện theo đường cong ổn định (TCVN 5575:2024 Bảng 7 – theo SP 16.13330): a, b, c.</summary>
    public enum LoaiDuongCong { A, B, C }

    /// <summary>Trường hợp hệ số ψ khi tính φb (dầm chữ I hai trục đối xứng, TCVN 5575 Phụ lục tính φb).</summary>
    public enum TruongHopPsi { TapTrungCanhTren, PhanBoCanhTren, HaiDiemGiangTroLen }

    /// <summary>Các công thức TCVN 5575 cho cấu kiện thép chữ I tổ hợp hàn. Đơn vị: N, mm, MPa. Hàm thuần, có thể kiểm tra tay.</summary>
    public static class TieuChuanThep
    {
        /// <summary>Độ mảnh quy ước λ̄ = λ·√(f/E).</summary>
        public static double LamDaQuyUoc(double lamDa, double f, double e) => lamDa * Math.Sqrt(f / e);

        public static (double Alpha, double Beta) HeSoDuongCong(LoaiDuongCong l) => l switch
        {
            LoaiDuongCong.A => (0.03, 0.06),
            LoaiDuongCong.B => (0.04, 0.09),
            _ => (0.04, 0.14),
        };

        /// <summary>Hệ số ổn định nén đúng tâm φ: δ = 9,87(1 − α + βλ̄) + λ̄²; φ = 0,5(δ − √(δ² − 39,48λ̄²))/λ̄² ≤ 1; λ̄ &gt; 3,8: φ ≤ 7,6/λ̄².</summary>
        public static double Phi(double lamDaQuyUoc, LoaiDuongCong l)
        {
            double lb = lamDaQuyUoc;
            if (lb <= 1e-6) return 1;
            var (a, b) = HeSoDuongCong(l);
            double d = 9.87 * (1 - a + b * lb) + lb * lb;
            double phi = 0.5 * (d - Math.Sqrt(Math.Max(0, d * d - 39.48 * lb * lb))) / (lb * lb);
            if (lb > 3.8) phi = Math.Min(phi, 7.6 / (lb * lb));
            return Math.Min(1, phi);
        }

        // ───────────────────────── φe: ổn định trong mặt phẳng uốn của cấu kiện nén lệch tâm ─────────────────────────

        private static readonly ConcurrentDictionary<string, double> _e0 = new();

        /// <summary>Hệ số φe của thanh nén lệch tâm (uốn quanh trục x) bằng phương pháp Ježek – cơ sở lý thuyết của bảng φe trong TCVN 5575:
        /// thanh hai đầu khớp dài l, lực N đặt lệch tâm e, đường đàn hồi nửa sóng sin, vật liệu đàn hồi – dẻo lý tưởng, tích phân thớ tiết diện chữ I thật
        /// (không cần hệ số hình dạng η). Độ cong ban đầu tương đương e0 hiệu chỉnh sao cho φe(m = 0) = φ của công thức nén đúng tâm.
        /// Kết quả kỹ sư có thể đối chiếu bảng φe(λ̄, mef) của tiêu chuẩn.</summary>
        public static double PhiEJezek(TietDienKc t, double l, double e, double f, double eMod, LoaiDuongCong duongCong = LoaiDuongCong.B)
        {
            double ix = Math.Sqrt(t.Ix / t.A);
            double lb = LamDaQuyUoc(l / ix, f, eMod);
            double phi0 = Phi(lb, duongCong);
            string khoa = $"{t.H:0.#}|{t.B:0.#}|{t.Tw:0.#}|{t.Tf:0.#}|{l:0}|{f:0.#}|{duongCong}";
            double e0 = _e0.GetOrAdd(khoa, _ => HieuChinhE0(t, l, f, eMod, phi0));
            return Math.Min(phi0, NgioiHan(t, l, Math.Abs(e) + e0, f, eMod) / (t.A * f));
        }

        // Lưới bảng φe (không thứ nguyên): λ̄, m = e·A/Wx, ρ = Af/Aw (một cánh / bụng)
        public static readonly double[] LuoiLamDa = { 0.25, 0.5, 0.75, 1, 1.25, 1.5, 1.75, 2, 2.25, 2.5, 2.75, 3, 3.25, 3.5, 3.75, 4, 4.5, 5, 5.5, 6, 6.5 };
        public static readonly double[] LuoiM = { 0, 0.1, 0.25, 0.5, 0.75, 1, 1.25, 1.5, 2, 2.5, 3, 4, 5, 6, 7, 8.5, 10, 12, 14, 17, 20, 25, 30, 40, 50, 70, 100 };
        public static readonly double[] LuoiRho = { 0.25, 0.5, 1, 2 };

        /// <summary>Tiết diện chuẩn (h = 600, b = 300, tf = 12) có tỷ số Af/Aw = ρ – dùng lập bảng φe.</summary>
        public static TietDienKc TietDienChuan(double rho) { double hw = 576, af = 300 * 12; return TietDienKc.ChuI(600, 300, af / (rho * hw), 12); }

        /// <summary>Lập bảng φe[ρ][λ̄][m] bằng Ježek (song song). Bảng nhúng sẵn trong CauHinh/bang_phi_e.json; hàm này để tái lập / kiểm chứng.</summary>
        public static double[][][] TaoBangPhiE(double f = 230, double eMod = 2.06e5)
        {
            var kq = new double[LuoiRho.Length][][];
            for (int r = 0; r < LuoiRho.Length; r++)
            {
                var t = TietDienChuan(LuoiRho[r]);
                double ix = Math.Sqrt(t.Ix / t.A), wx = t.Ix / (t.H / 2);
                var bang = new double[LuoiLamDa.Length][];
                System.Threading.Tasks.Parallel.For(0, LuoiLamDa.Length, i =>
                {
                    double l = LuoiLamDa[i] / Math.Sqrt(f / eMod) * ix;
                    bang[i] = new double[LuoiM.Length];
                    for (int j = 0; j < LuoiM.Length; j++) bang[i][j] = Math.Round(PhiEJezek(t, l, LuoiM[j] * wx / t.A, f, eMod), 4);
                });
                kq[r] = bang;
            }
            return kq;
        }

        private static readonly Lazy<double[][][]> _bang = new(() =>
        {
            using var s = typeof(TieuChuanThep).Assembly.GetManifestResourceStream("NhaXuong.Structural.CauHinh.bang_phi_e.json");
            if (s == null) return TaoBangPhiE();
            using var doc = System.Text.Json.JsonDocument.Parse(s);
            return System.Text.Json.JsonSerializer.Deserialize<double[][][]>(doc.RootElement.GetProperty("phiE").GetRawText())!;
        });

        private static (int I, double T) ViTri(double[] luoi, double x)
        {
            if (x <= luoi[0]) return (0, 0);
            for (int i = 0; i + 1 < luoi.Length; i++) if (x <= luoi[i + 1]) return (i, (x - luoi[i]) / (luoi[i + 1] - luoi[i]));
            return (luoi.Length - 2, 1);
        }

        /// <summary>φe tra bảng (nội suy tuyến tính theo λ̄, m, ρ) – bảng lập bằng Ježek trên tiết diện I chuẩn, xem <see cref="TaoBangPhiE"/>.
        /// λ̄ &lt; 0,25 lấy như 0,25; m &gt; 100: φe = φe(100)·100/m.</summary>
        public static double PhiEBang(double lamDaQuyUoc, double m, double rho)
        {
            var b = _bang.Value;
            double mm = Math.Abs(m), heSo = 1;
            double mCuoi = LuoiM[LuoiM.Length - 1];
            if (mm > mCuoi) { heSo = mCuoi / mm; mm = mCuoi; }
            var (i, ti) = ViTri(LuoiLamDa, Math.Min(LuoiLamDa[LuoiLamDa.Length - 1], lamDaQuyUoc));
            var (j, tj) = ViTri(LuoiM, mm);
            var (r, tr) = ViTri(LuoiRho, Math.Max(LuoiRho[0], Math.Min(LuoiRho[LuoiRho.Length - 1], rho)));
            // theo m nội suy 1/φe (φe ≈ 1/(a + b·m) khi m lớn – nội suy tuyến tính φe sẽ lệch về phía không an toàn), theo λ̄ và ρ tuyến tính
            double Gm(int rr, int ii) => 1 / ((1 - tj) / b[rr][ii][j] + tj / b[rr][ii][j + 1]);
            double G(int rr) => (1 - ti) * Gm(rr, i) + ti * Gm(rr, i + 1);
            return heSo * ((1 - tr) * G(r) + tr * G(r + 1));
        }

        /// <summary>φe của tiết diện I thực: tra bảng theo λ̄x, m = e·A/Wx, ρ = Af/Aw; không lớn hơn φ nén đúng tâm.</summary>
        public static double PhiE(TietDienKc t, double l, double e, double f, double eMod, LoaiDuongCong duongCong = LoaiDuongCong.B)
        {
            double ix = Math.Sqrt(t.Ix / t.A);
            double lb = LamDaQuyUoc(l / ix, f, eMod);
            double m = Math.Abs(e) * t.A / (t.Ix / (t.H / 2));
            double rho = t.B * t.Tf / ((t.H - 2 * t.Tf) * t.Tw);
            return Math.Min(Phi(lb, duongCong), PhiEBang(lb, m, rho));
        }

        /// <summary>Tỷ số Af/Aw.</summary>
        public static double TySoCanhBung(TietDienKc t) => t.B * t.Tf / ((t.H - 2 * t.Tf) * t.Tw);

        private static double HieuChinhE0(TietDienKc t, double l, double f, double eMod, double phi0)
        {
            double lo = 0, hi = Math.Max(t.H, l / 50);
            if (NgioiHan(t, l, 0, f, eMod) / (t.A * f) <= phi0) return 0;
            while (NgioiHan(t, l, hi, f, eMod) / (t.A * f) > phi0) hi *= 2;
            for (int i = 0; i < 30; i++)
            {
                double m = (lo + hi) / 2;
                if (NgioiHan(t, l, m, f, eMod) / (t.A * f) > phi0) lo = m; else hi = m;
            }
            return (lo + hi) / 2;
        }

        /// <summary>Thớ tiết diện I (toạ độ y so với trọng tâm, diện tích).</summary>
        private static (double Y, double A)[] Tho(TietDienKc t)
        {
            const int nf = 4, nw = 24;
            var r = new (double, double)[2 * nf + nw];
            double h = t.H, hw = h - 2 * t.Tf; int k = 0;
            for (int i = 0; i < nf; i++)
            {
                double y = h / 2 - t.Tf * (i + 0.5) / nf;
                r[k++] = (y, t.B * t.Tf / nf); r[k++] = (-y, t.B * t.Tf / nf);
            }
            for (int i = 0; i < nw; i++) r[k++] = (-hw / 2 + hw * (i + 0.5) / nw, t.Tw * hw / nw);
            return r;
        }

        /// <summary>Mô men nội lực khi tiết diện chịu nén N (dương = nén) và độ cong κ (thớ y &gt; 0 nén thêm).</summary>
        private static double MNoi((double Y, double A)[] th, double n, double k, double f, double eMod)
        {
            double ey = f / eMod;
            double Luc(double e0) { double s = 0; foreach (var (y, a) in th) s += Math.Max(-f, Math.Min(f, eMod * (e0 + k * y))) * a; return s; }
            double lo = -ey - Math.Abs(k) * 1e4, hi = ey + Math.Abs(k) * 1e4;
            for (int i = 0; i < 44; i++) { double m = (lo + hi) / 2; if (Luc(m) < n) lo = m; else hi = m; }
            double eps = (lo + hi) / 2, mm = 0;
            foreach (var (y, a) in th) mm += Math.Max(-f, Math.Min(f, eMod * (eps + k * y))) * a * y;
            return mm;
        }

        /// <summary>Lực giới hạn (N) của thanh khớp hai đầu theo Ježek: lớn nhất N mà tồn tại độ võng v với M_trong(N, π²v/l²) = N(e + v).</summary>
        public static double NgioiHan(TietDienKc t, double l, double e, double f, double eMod)
        {
            var th = Tho(t);
            double np = t.A * f;
            double kMax = 30 * f / eMod / (t.H / 2);
            double vMax = kMax * l * l / (Math.PI * Math.PI);
            bool CanBang(double n)
            {
                // tìm max g(v) = M_trong − N(e + v) bằng quét thô + tìm vàng
                double G(double v) => MNoi(th, n, Math.PI * Math.PI * v / (l * l), f, eMod) - n * (e + v);
                const int nq = 24;
                double best = double.NegativeInfinity; int ib = 0;
                for (int i = 0; i <= nq; i++)
                {
                    double v = vMax * Math.Pow(i / (double)nq, 2);
                    double g = G(v);
                    if (g >= 0) return true;
                    if (g > best) { best = g; ib = i; }
                }
                double a = vMax * Math.Pow(Math.Max(0, ib - 1) / (double)nq, 2), b = vMax * Math.Pow(Math.Min(nq, ib + 1) / (double)nq, 2);
                for (int i = 0; i < 30; i++)
                {
                    double m1 = a + (b - a) * 0.382, m2 = a + (b - a) * 0.618;
                    double g1 = G(m1), g2 = G(m2);
                    if (g1 >= 0 || g2 >= 0) return true;
                    if (g1 > g2) b = m2; else a = m1;
                }
                return false;
            }
            double lo = 0, hi = np;
            for (int i = 0; i < 24; i++) { double m = (lo + hi) / 2; if (CanBang(m)) lo = m; else hi = m; }
            return lo;
        }

        // ───────────────────────── φb: ổn định tổng thể khi uốn ─────────────────────────

        /// <summary>Hệ số α cho dầm I tổ hợp hàn: α = 8(lo·tf/(h·bf))²·(1 + 0,5h·tw³/(bf·tf³)).</summary>
        public static double AlphaPhiB(TietDienKc t, double lo) =>
            8 * Math.Pow(lo * t.Tf / (t.H * t.B), 2) * (1 + 0.5 * t.H * Math.Pow(t.Tw, 3) / (t.B * Math.Pow(t.Tf, 3)));

        public static double Psi(TruongHopPsi th, double alpha)
        {
            double a = Math.Max(0.1, Math.Min(40, alpha));
            return th switch
            {
                TruongHopPsi.TapTrungCanhTren => 1.75 + 0.09 * a,
                TruongHopPsi.PhanBoCanhTren => 1.6 + 0.08 * a,
                _ => 2.25 + 0.07 * a,
            };
        }

        /// <summary>φ1 = ψ(Iy/Ix)(h/lo)²·E/f; φb = φ1 khi φ1 ≤ 0,85, ngược lại φb = 0,68 + 0,21φ1 ≤ 1.</summary>
        public static (double PhiB, double Phi1, double Psi, double Alpha) PhiB(TietDienKc t, double lo, double f, double eMod, TruongHopPsi th)
        {
            double al = AlphaPhiB(t, lo), psi = Psi(th, al);
            double phi1 = psi * (t.Iy / t.Ix) * Math.Pow(t.H / lo, 2) * eMod / f;
            double pb = phi1 <= 0.85 ? phi1 : Math.Min(1, 0.68 + 0.21 * phi1);
            return (pb, phi1, psi, al);
        }

        // ───────────────────────── ổn định ngoài mặt phẳng uốn ─────────────────────────

        /// <summary>Hệ số c (TCVN 5575, tiết diện hở chữ I): mx ≤ 5: c = β/(1 + αmx), α = 0,7 (mx ≤ 1) hoặc 0,65 + 0,05mx, β = 1 (λy ≤ λc) hoặc √(φc/φy);
        /// mx ≥ 10: c = 1/(1 + mx·φy/φb); 5 &lt; mx &lt; 10 nội suy; không lớn hơn c_max.</summary>
        public static (double C, double CMax) HeSoC(TietDienKc t, double mx, double lamDaY, double phiY, double phiB, double f, double eMod, double mOverNh, double it)
        {
            double lc = 3.14 * Math.Sqrt(eMod / f);
            double phiC = Phi(LamDaQuyUoc(lc, f, eMod), LoaiDuongCong.C);
            double beta = lamDaY <= lc ? 1 : Math.Sqrt(phiC / phiY);
            double C5(double m) { double al = m <= 1 ? 0.7 : 0.65 + 0.05 * m; return beta / (1 + al * m); }
            double C10(double m) => 1 / (1 + m * phiY / phiB);
            double c = mx <= 5 ? C5(mx) : mx >= 10 ? C10(mx) : C5(5) * (2 - 0.2 * mx) + C10(10) * (0.2 * mx - 1);
            // c_max: δ = 4ρ/μ, ρ = (Ix + Iy)/(A h²), μ = 8 + 0,156·It·λy²/(A h²)
            double h = t.H - t.Tf;
            double rho = (t.Ix + t.Iy) / (t.A * h * h);
            double mu = 8 + 0.156 * it / (t.A * h * h) * lamDaY * lamDaY;
            double delta = 4 * rho / mu;
            double cMax = 2 / (1 + delta + Math.Sqrt(Math.Pow(1 - delta, 2) + 16 / mu * mOverNh * mOverNh));
            return (Math.Min(c, cMax), cMax);
        }

        /// <summary>Mô men quán tính xoắn tiết diện I tổ hợp hàn It = (1/3)Σb·t³ (hệ số 1,0 cho tiết diện hàn).</summary>
        public static double It(TietDienKc t) => (2 * t.B * Math.Pow(t.Tf, 3) + (t.H - 2 * t.Tf) * Math.Pow(t.Tw, 3)) / 3;

        // ───────────────────────── ổn định cục bộ ─────────────────────────

        /// <summary>Giới hạn b0/tf bản cánh cấu kiện nén / nén – uốn: (0,36 + 0,1λ̄)√(E/f), λ̄ ∈ [0,8; 4].</summary>
        public static double GioiHanCanhNen(double lamDaQuyUoc, double f, double eMod) =>
            (0.36 + 0.1 * Math.Max(0.8, Math.Min(4, lamDaQuyUoc))) * Math.Sqrt(eMod / f);

        /// <summary>Giới hạn b0/tf bản cánh nén của dầm (làm việc đàn hồi): 0,5√(E/f).</summary>
        public static double GioiHanCanhDam(double f, double eMod) => 0.5 * Math.Sqrt(eMod / f);

        /// <summary>Giới hạn hw/tw bản bụng cấu kiện nén – uốn tiết diện I: α = (σ − σ1)/σ;
        /// α ≤ 0,5: λ̄uw√(E/f) như nén đúng tâm (λ̄uw = 1,3 + 0,15λ̄² khi λ̄ &lt; 2, 1,2 + 0,35λ̄ ≤ 2,3);
        /// α ≥ 1: 4,35√((2α − 1)E/(σ(2 − α + √(α² + 4β²)))) ≤ 3,8√(E/f), β = 1,4(2α − 1)τ/σ; 0,5 &lt; α &lt; 1 nội suy.</summary>
        public static double GioiHanBungNenUon(double lamDaQuyUoc, double sigma, double sigma1, double tau, double f, double eMod)
        {
            double lb = lamDaQuyUoc;
            double luw = lb < 2 ? 1.3 + 0.15 * lb * lb : Math.Min(2.3, 1.2 + 0.35 * lb);
            double g05 = luw * Math.Sqrt(eMod / f);
            if (sigma <= 1e-9) return 3.8 * Math.Sqrt(eMod / f);
            double al = (sigma - sigma1) / sigma;
            double G1(double a)
            {
                double be = 1.4 * (2 * a - 1) * tau / sigma;
                double v = 4.35 * Math.Sqrt((2 * a - 1) * eMod / (sigma * (2 - a + Math.Sqrt(a * a + 4 * be * be))));
                return Math.Min(v, 3.8 * Math.Sqrt(eMod / f));
            }
            if (al <= 0.5) return g05;
            if (al >= 1) return Math.Max(g05, G1(al));
            double g1 = Math.Max(g05, G1(1));
            return g05 + (g1 - g05) * (al - 0.5) / 0.5;
        }

        /// <summary>Hệ số ccr theo δ = β(bf/hw)(tf/tw)³ (β = 0,8) – bảng ổn định bản bụng dầm chịu ứng suất pháp.</summary>
        public static double Ccr(double delta)
        {
            double[] d = { 0.8, 1.0, 2.0, 4.0, 6.0, 10.0, 30.0 }, c = { 30.0, 31.5, 33.3, 34.6, 34.8, 35.1, 35.5 };
            if (delta <= d[0]) return c[0];
            for (int i = 1; i < d.Length; i++) if (delta <= d[i]) return c[i - 1] + (c[i] - c[i - 1]) * (delta - d[i - 1]) / (d[i] - d[i - 1]);
            return c[c.Length - 1];
        }

        /// <summary>Ổn định ô bản bụng có sườn ngang (khoảng cách a): √((σ/σcr)² + (τ/τcr)²) ≤ γc;
        /// σcr = ccr·f/λ̄w²; τcr = 10,3(1 + 0,76/μ²)fv/λ̄d², μ = cạnh dài/cạnh ngắn, d = cạnh ngắn.</summary>
        public static (double TyLe, double SigmaCr, double TauCr) OnDinhOBung(TietDienKc t, double a, double sigma, double tau, double f, double fv, double eMod)
        {
            double hw = t.H - 2 * t.Tf;
            double lw = hw / t.Tw * Math.Sqrt(f / eMod);
            double delta = 0.8 * (t.B / hw) * Math.Pow(t.Tf / t.Tw, 3);
            double sCr = Ccr(delta) * f / (lw * lw);
            double dNgan = Math.Min(a, hw), mu = Math.Max(a, hw) / dNgan;
            double ld = dNgan / t.Tw * Math.Sqrt(f / eMod);
            double tCr = 10.3 * (1 + 0.76 / (mu * mu)) * fv / (ld * ld);
            return (Math.Sqrt(Math.Pow(sigma / sCr, 2) + Math.Pow(tau / tCr, 2)), sCr, tCr);
        }

        // ───────────────────────── chiều dài tính toán cột khung ─────────────────────────

        /// <summary>Hệ số μ cột khung một tầng nhiều nhịp tự do chuyển vị ngang (TCVN 5575, cột tiết diện không đổi):
        /// chân ngàm μ = √((n + 0,56)/(n + 0,14)); chân khớp μ = 2√(1 + 0,38/n); n = Σ(Is/ls) / (Ic/lc) của các xà nối vào đỉnh cột.</summary>
        public static double MuCotKhung(double n, bool chanNgam) => chanNgam ? Math.Sqrt((n + 0.56) / (n + 0.14)) : 2 * Math.Sqrt(1 + 0.38 / Math.Max(n, 1e-6));

        /// <summary>Mô men tĩnh nửa tiết diện và của bản cánh (đối với trục trung hoà), mm³.</summary>
        public static (double S, double Sf) MoMenTinh(TietDienKc t)
        {
            double hw = t.H - 2 * t.Tf;
            double sf = t.B * t.Tf * (t.H - t.Tf) / 2;
            return (sf + t.Tw * hw / 2 * hw / 4, sf);
        }

        public static double FTheoTietDien(TietDienKc t, Structural.CauHinh.VatLieuThep vl) => vl.FTheoDay(Math.Max(t.Tf, t.Tw));
    }
}
