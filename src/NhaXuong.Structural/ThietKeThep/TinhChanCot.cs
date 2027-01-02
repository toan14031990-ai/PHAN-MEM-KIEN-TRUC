using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Phản lực tính toán tại mặt bản đế của một tổ hợp: N (kN, nén dương), M (kNm), Q (kN).</summary>
    public sealed record TaiChanCot(string Ma, double N, double M, double Q);

    /// <summary>Phương án chân cột: kích thước mm, theo trục cột (B theo bề rộng cánh, H theo chiều cao tiết diện).</summary>
    public sealed record PhuongAnChanCot(double B, double H, double T, int NBuLong, double D, double Neo, double V, double Mep,
        double SuonDay, double SuonCao, int SuonBung, double HanSuon, double HanCanh, double ChotB, double ChotH, double ChotT)
    {
        public int MoiPhia => NBuLong / 2;
        public bool CoSuon => SuonDay > 0;
        /// <summary>Toạ độ bu lông theo phương b.</summary>
        public double[] U => Enumerable.Range(0, MoiPhia).Select(i => -(B / 2 - Mep) + (B - 2 * Mep) * i / (MoiPhia - 1)).ToArray();
    }

    public sealed class KetQuaChanCot
    {
        public PhuongAnChanCot PhuongAn { get; set; } = null!;
        public ThuyetMinhCk Tm { get; set; } = new();
        public double NMax, NhoMax, MMax, QMax;
    }

    /// <summary>Tính chân cột thép chữ I trên cổ móng BTCT: ép bê tông dưới bản đế (TCVN 5574:2018), bu lông neo, bản đế, sườn, đường hàn, truyền lực cắt (TCVN 5575:2024).
    /// Ứng suất dưới bản đế phân bố bậc nhất (bản đế cứng); vùng kéo do bu lông neo phía chịu kéo nhận. Đơn vị trong hàm: N, mm, MPa.</summary>
    public sealed class TinhChanCot
    {
        private readonly TietDienKc _td;
        private readonly bool _ngam, _cauTruc;
        private readonly BeTong _bt;
        private readonly CauHinhThietKeThep _c;
        private readonly ChanCotThep _q;
        private readonly double _sauToiDa;
        private readonly int _soToHop;
        private readonly List<TaiChanCot> _ds, _bao;

        public TinhChanCot(TietDienKc td, bool ngam, bool cauTruc, BeTong bt, double sauToiDa, IEnumerable<TaiChanCot> tai, CauHinhThietKeThep c)
        {
            _td = td; _ngam = ngam; _cauTruc = cauTruc; _bt = bt; _sauToiDa = sauToiDa; _c = c; _q = c.ChanCot;
            var tat = tai.ToList();
            _soToHop = tat.Count;
            _ds = LocCat(tat);
            _bao = TinhMong.BaoLoi(tat.Select(t => new TaiMong(t.Ma, t.N, t.M, t.Q))).Select(t => new TaiChanCot(t.Ma, t.N, t.M, t.Q)).ToList();
        }

        private TinhChanCot(TinhChanCot goc, double sauToiDa)
        {
            (_td, _ngam, _cauTruc, _bt, _sauToiDa, _c, _q) = (goc._td, goc._ngam, goc._cauTruc, goc._bt, sauToiDa, goc._c, goc._q);
            (_soToHop, _ds, _bao) = (goc._soToHop, goc._ds, goc._bao);
        }

        /// <summary>Cùng chân cột, cùng tải, chỉ khác chiều sâu chôn neo cho phép: dùng lại các tổ hợp đã lọc.</summary>
        internal TinhChanCot VoiChoNeo(double sauToiDa) => new(this, sauToiDa);

        /// <summary>Phần tử có giá trị lớn nhất, bằng nhau thì lấy phần tử đứng trước (như OrderByDescending().First() nhưng không cấp phát để sắp xếp).</summary>
        private static T LonNhat<T>(List<T> ds, Func<T, double> giaTri)
        {
            var tot = ds[0]; double max = giaTri(tot);
            for (int i = 1; i < ds.Count; i++) { double v = giaTri(ds[i]); if (v > max) { max = v; tot = ds[i]; } }
            return tot;
        }

        /// <summary>Các tổ hợp quyết định truyền lực cắt: bỏ tổ hợp thua một tổ hợp khác cả ba mặt (|Q| lớn hơn, N nhỏ hơn, |M| nhỏ hơn).</summary>
        private static List<TaiChanCot> LocCat(List<TaiChanCot> tat)
        {
            var kq = new List<TaiChanCot>();
            foreach (var t in tat.OrderByDescending(t => Math.Abs(t.Q)).ThenBy(t => t.N).ThenBy(t => Math.Abs(t.M)))
            {
                bool thua = false; double m = Math.Abs(t.M);
                foreach (var k in kq) if (k.N <= t.N && Math.Abs(k.M) <= m) { thua = true; break; }
                if (!thua) kq.Add(t);
            }
            return kq;
        }

        /// <summary>Diện tích thực của bu lông (ren bước lớn), mm².</summary>
        public static double Abn(double d) => d switch { 20 => 245, 22 => 303, 24 => 353, 27 => 459, 30 => 561, 36 => 817, 42 => 1121, 48 => 1473, 56 => 2030, _ => 0.75 * Math.PI * d * d / 4 };

        public double Fba => _q.HeSoFba * _q.FyBuLong;
        public double K0 => _cauTruc ? _q.K0Dong : _q.K0Tinh;
        private double GammaC(double t) => _cauTruc ? 1 : t <= 40 ? _q.GammaBanDe40 : _q.GammaBanDe60;
        private double F(double t) => _c.VatLieu.FTheoDay(t);
        private double Fv(double t) => _c.VatLieu.HeSoCat * F(t);
        /// <summary>Khả năng quy đổi của đường hàn góc trên 1 mm chiều cao đường hàn, MPa: min(βf·fwf; βs·fws).</summary>
        public double Fw => Math.Min(_q.BetaF * _q.Fwf, _q.BetaS * 0.45 * _c.VatLieu.Fu);

        /// <summary>Hệ số mô men của ô bản kê ba cạnh theo tỷ số b1/a1 (a1 là cạnh tự do); dưới 0,5 tính như công xôn.</summary>
        public static double Alpha3(double r)
        {
            double[] x = { 0.5, 0.6, 0.7, 0.8, 0.9, 1.0, 1.2, 1.4, 2.0 }, y = { 0.060, 0.074, 0.088, 0.097, 0.107, 0.112, 0.120, 0.126, 0.132 };
            if (r >= 2) return 0.133;
            for (int i = 0; i + 1 < x.Length; i++) if (r <= x[i + 1]) return y[i] + (y[i + 1] - y[i]) * Math.Max(0, r - x[i]) / (x[i + 1] - x[i]);
            return 0.133;
        }

        /// <summary>Mô men dải 1 mm của ô ba cạnh: a1 cạnh tự do, b1 chiều sâu; không lớn hơn công xôn từ cạnh trong.</summary>
        public static double MoMenBaCanh(double q, double a1, double b1) => b1 / a1 < 0.5 ? 0.5 * q * b1 * b1 : Math.Min(0.5 * q * b1 * b1, Alpha3(b1 / a1) * q * a1 * a1);

        /// <summary>Ứng suất mép bản đế và lực kéo hàng bu lông một phía (N) của một tổ hợp.</summary>
        public static (double SMax, double SMin, double T, double C, double A, double Y) PhanBo(double n, double m, double b, double h, double vBuLong)
        {
            m = Math.Abs(m);
            double f = b * h, w = b * h * h / 6, s1 = n / f + m / w, s2 = n / f - m / w;
            if (s2 >= 0) return (s1, s2, 0, h, 0, 0);
            if (s1 <= 0) return (0, s2, -n / 2 + m / (2 * vBuLong), 0, 0, 2 * vBuLong); // nhổ cả bản đế: hai hàng cùng chịu kéo
            double c = s1 / (s1 - s2) * h, a = h / 2 - c / 3, y = a + vBuLong;
            return (s1, s2, Math.Max(0, (m - n * a) / y), c, a, y);
        }

        private sealed class KiemTra1
        {
            public string Ten = "", BieuThuc = "", DonVi = "", CanCu = "", Ma = "";
            public double S, R;
            public bool LaSuon => Ten.Contains("ườn");
            public double HeSo => R > 0 ? S / R : S > 0 ? 99 : 0;
        }

        private double LucDocCanh(double n, double m) => Math.Abs(n) * _td.B * _td.Tf / _td.A + Math.Abs(m) / (_td.H - _td.Tf);

        /// <summary>Chiều sâu chôn bu lông móc: 25d của bu lông thép CT3 trong bê tông B12,5, nhân tỷ số cường độ bê tông và cường độ thép; không dưới 25d.</summary>
        /// <summary>Chiều sâu chôn neo của các cỡ bu lông trong thư viện cần sâu hơn chỗ đang có, từ nhỏ đến lớn, mm.</summary>
        internal IEnumerable<double> CacChieuSauLonHon() => _q.DuongKinh.Select(ChieuSauNeo).Where(x => x > _sauToiDa).Distinct().OrderBy(x => x);

        private double ChieuSauNeo(double d) => Math.Ceiling(Math.Max(_q.HeSoNeo, _q.HeSoNeo * (_q.RbtGoc / _bt.Rbt) * (Fba / _q.RbaGoc)) * d / 50 - 1e-9) * 50;

        /// <summary>Mọi điều kiện của một phương án (mỗi điều kiện lấy tổ hợp bất lợi nhất).</summary>
        private List<KiemTra1> Kiem(PhuongAnChanCot p)
        {
            var kq = new List<KiemTra1>();
            void Them(string ten, string bt, double s, double r, string dv, string cc, string ma) => kq.Add(new KiemTra1 { Ten = ten, BieuThuc = bt, S = s, R = r, DonVi = dv, CanCu = cc, Ma = ma });
            var pb = _bao.Select(t => (T: t, K: PhanBo(t.N * 1e3, t.M * 1e6, p.B, p.H, p.V))).ToList();
            // 1. Ép bê tông
            double psi = _ngam ? _q.PsiKhongDeu : 1, rb = psi * _bt.Rb;
            var ep = LonNhat(pb, x => x.K.SMax);
            Them("Ép bê tông dưới bản đế", "σmax = N/(BL) + 6M/(BL²) ≤ ψ·φb·Rb", ep.K.SMax, rb, "MPa", "TCVN 5574:2018, 8.1.6 (φb = 1)", ep.T.Ma);
            // 2. Bu lông neo chịu kéo
            var keo = LonNhat(pb, x => x.K.T);
            double t1 = keo.K.T / p.MoiPhia, abn = Abn(p.D);
            Them("Bu lông neo chịu kéo", "k0·T/(n·Abn) ≤ fba", K0 * t1 / abn, Fba, "MPa", "TCVN 5575:2024, 6.5: fba = 0,8fy", keo.T.Ma);
            // 3. Bản đế chịu uốn
            double sq = ep.K.SMax, sMin = ep.K.SMin, ch = (p.H - _td.H) / 2;
            double Sig(double cach) => Math.Max(0, sq + (sMin - sq) * cach / p.H);
            double gt = GammaC(p.T), mr = F(p.T) * gt * p.T * p.T / 6;
            double hw = _td.H - 2 * _td.Tf, a1 = (hw - p.SuonBung * p.SuonDay) / (p.SuonBung + 1), b1 = (p.B - _td.Tw) / 2;
            double mBung = MoMenBaCanh(Sig(ch + _td.Tf), a1, b1);
            Them("Bản đế – ô trong lòng cột", "M = α3·σ·a1² (hoặc 0,5σb1²) ≤ f·γc·t²/6", mBung / 1e3, mr / 1e3, "kNmm/mm", "TCVN 5575:2024, 8.6", ep.T.Ma);
            var u = p.U; double sp = p.MoiPhia > 1 ? u[1] - u[0] : p.B;
            double mNgoai, wBien = 0;
            if (p.CoSuon)
            {
                wBien = p.B / 2 - (u[u.Length - 1] - sp / 2) - p.SuonDay / 2; // từ sườn ngoài cùng tới mép bản đế
                double duongCheo = Math.Sqrt(wBien * wBien + ch * ch), haiCanh = Alpha3(wBien * ch / (duongCheo * duongCheo)) * sq * duongCheo * duongCheo;
                double vuotCanh = Math.Max(0, (p.B - _td.B) / 2);
                mNgoai = 0.5 * sq * wBien * wBien;
                if (vuotCanh <= 0.5 * ch) mNgoai = Math.Min(mNgoai, Math.Min(0.5 * sq * ch * ch, haiCanh));
                if (p.MoiPhia > 2) mNgoai = Math.Max(mNgoai, MoMenBaCanh(sq, sp - p.SuonDay, ch));
            }
            else mNgoai = Math.Max(0.5 * sq * ch * ch, 0.5 * sq * Math.Pow(Math.Max(0, (p.B - _td.B) / 2), 2));
            Them("Bản đế – phần ngoài cánh cột", "M = α3·σ·d² hoặc 0,5σc² ≤ f·γc·t²/6", mNgoai / 1e3, mr / 1e3, "kNmm/mm", "TCVN 5575:2024, 8.6", ep.T.Ma);
            // Lực một bu lông truyền 45° về các cạnh đỡ: bu lông trong bề rộng cánh có 2 cạnh (cánh, sườn); bu lông ngoài bề rộng cánh, xa cánh hoặc trong lòng cột khớp chỉ có 1 cạnh
            bool haiCanhDo = p.CoSuon && u[u.Length - 1] <= _td.B / 2 && p.V - _td.H / 2 <= CachCanh(p.D) + 60;
            double mBl = t1 / (haiCanhDo ? 4 : 2);
            if (t1 > 0) Them("Bản đế tại bu lông chịu kéo", haiCanhDo ? "M = T1/4 (truyền 45° về cánh và sườn) ≤ f·γc·t²/6" : $"M = T1/2 (truyền 45° về {(p.CoSuon ? "sườn" : "bụng")}) ≤ f·γc·t²/6", mBl / 1e3, mr / 1e3, "kNmm/mm", "Cơ học, dải làm việc 45°", keo.T.Ma);
            // 4. Sườn đế
            if (p.CoSuon)
            {
                int ns = p.MoiPhia - 1; double sTai = ns == 1 ? p.B : Math.Max(sp, wBien + p.SuonDay / 2 + sp / 2);
                double vN = sq * sTai * ch, mN = vN * ch / 2, vK = keo.K.T / ns, mK = vK * (p.V - _td.H / 2);
                double v = Math.Max(vN, vK), m = Math.Max(mN, mK), hs = p.SuonCao, ts = p.SuonDay, lw = hs - 20; // vát góc 20
                string ma = vN >= vK ? ep.T.Ma : keo.T.Ma;
                Them("Sườn đế chịu uốn", "6M/(ts·hs²) ≤ f·γc", 6 * m / (ts * hs * hs), F(ts), "MPa", "TCVN 5575:2024, 8.2", ma);
                Them("Sườn đế chịu cắt", "1,5V/(ts·hs) ≤ fv·γc", 1.5 * v / (ts * hs), Fv(ts), "MPa", "TCVN 5575:2024, 8.2", ma);
                Them("Hàn sườn vào cánh cột", "√(τV² + τM²) ≤ (βfw)min, hai đường hàn", Math.Sqrt(Math.Pow(v / (2 * p.HanSuon * lw), 2) + Math.Pow(6 * m / (2 * p.HanSuon * lw * lw), 2)), Fw, "MPa", "TCVN 5575:2024, 14.1", ma);
                Them("Ổn định cục bộ mép sườn", "c/ts ≤ 0,5√(E/f)", ch / ts, 0.5 * Math.Sqrt(_c.VatLieu.E / F(ts)), "", "TCVN 5575:2024, 7.3 (phần nhô)", "");
                if (p.SuonBung > 0)
                {
                    double vb = Sig(ch + _td.Tf) * (a1 + ts) * b1, mb = vb * b1 / 2;
                    Them("Sườn bụng: uốn", "6M/(ts·hs²) ≤ f·γc", 6 * mb / (ts * hs * hs), F(ts), "MPa", "TCVN 5575:2024, 8.2", ep.T.Ma);
                    Them("Hàn sườn bụng vào bụng cột", "√(τV² + τM²) ≤ (βfw)min, hai đường hàn", Math.Sqrt(Math.Pow(vb / (2 * p.HanSuon * lw), 2) + Math.Pow(6 * mb / (2 * p.HanSuon * lw * lw), 2)), Fw, "MPa", "TCVN 5575:2024, 14.1", ep.T.Ma);
                }
            }
            // 5. Hàn cánh cột vào bản đế
            var hc = LonNhat(_bao, t => LucDocCanh(t.N * 1e3, t.M * 1e6));
            double fc = LucDocCanh(hc.N * 1e3, hc.M * 1e6), lwc = 2 * _td.B - _td.Tw - 40;
            if (p.HanCanh > 0) Them("Hàn cánh cột vào bản đế", "Fcánh/(hf·Σlw) ≤ (βfw)min", fc / (p.HanCanh * lwc), Fw, "MPa", "TCVN 5575:2024, 14.1", hc.Ma);
            // 6. Lực cắt
            var tms = LonNhat(_ds, t => Math.Abs(t.Q) * 1e3 - MaSat(p, t)); var ms = (T: tms, K: MaSat(p, tms));
            double q1 = Math.Abs(ms.T.Q) * 1e3;
            if (p.ChotT <= 0) Them("Lực cắt: ma sát dưới bản đế", "Q ≤ 0,25·[N + max(ΣT; n·Abn·fba/4)]", q1 / 1e3, ms.K / 1e3, "kN", "Hệ số ma sát 0,25; lực siết fba/4", ms.T.Ma);
            else
            {
                var qm = LonNhat(_ds, t => Math.Abs(t.Q)); double qx = Math.Abs(qm.Q) * 1e3; // chốt nhận toàn bộ lực cắt, bỏ qua ma sát
                double sau = p.ChotH - Vua;
                Them("Chốt chịu cắt: ép bê tông", "Q ≤ Rb·bc·(hc − 50)", qx / 1e3, _bt.Rb * p.ChotB * sau / 1e3, "kN", "TCVN 5574:2018, 8.1.6", qm.Ma);
                double mc = qx * (Vua + sau / 2);
                Them("Chốt chịu cắt: uốn", "6Q·e/(bc·tc²) ≤ f", 6 * mc / (p.ChotB * p.ChotT * p.ChotT), F(p.ChotT), "MPa", "TCVN 5575:2024, 8.2", qm.Ma);
            }
            // 7. Chiều sâu chôn bu lông
            Them("Chiều sâu chôn bu lông trong cổ móng và đế", "ℓneo ≤ chiều cao bê tông − lớp bảo vệ", p.Neo, _sauToiDa, "mm", $"Bu lông móc {_q.HeSoNeo:0}d, quy đổi theo Rbt và fba", "");
            return kq;
        }

        private bool Dat(PhuongAnChanCot p, bool chiSuon, double gh) => Kiem(p).All(k => chiSuon && !k.LaSuon || k.HeSo <= (k.DonVi == "mm" ? 1 : gh));

        private const double Vua = 50;

        /// <summary>Khoảng cách nhỏ nhất từ mặt cánh cột tới tim bu lông để xiết được đai ốc.</summary>
        private static double CachCanh(double d) => Math.Ceiling(Math.Max(60, 2 * d) / 5) * 5;

        private double MaSat(PhuongAnChanCot p, TaiChanCot t)
        {
            var k = PhanBo(t.N * 1e3, t.M * 1e6, p.B, p.H, p.V);
            double siet = p.NBuLong * Abn(p.D) * Fba / 4;
            // Nhổ cả bản đế: hai hàng bu lông giữ lực siết, lực nhổ làm giảm lực ép.
            return _q.HeSoMaSat * Math.Max(0, t.N * 1e3 + Math.Max(k.C > 0 ? k.T : 0, siet));
        }

        private double KhoiLuong(PhuongAnChanCot p)
        {
            double r = 7.85e-6, kg = p.B * p.H * p.T * r;
            if (p.CoSuon) kg += 1.5 * r * p.SuonDay * p.SuonCao * (2 * (p.MoiPhia - 1) * (p.H - _td.H) / 2 + 2 * p.SuonBung * (p.B - _td.Tw) / 2);
            kg += 1.5 * p.NBuLong * (p.Neo + 250) / 1000 * 0.00617 * p.D * p.D;
            kg += p.ChotT > 0 ? 8 + 1.5 * r * p.ChotB * p.ChotH * p.ChotT : 0;
            return kg + 1.0 * p.NBuLong;
        }

        private static readonly double[] Day = { 16, 18, 20, 22, 25, 28, 30, 32, 36, 40, 45, 50, 56, 60 };

        /// <summary>Tìm phương án nhẹ nhất đạt mọi điều kiện với hệ số sử dụng không quá giới hạn; null nếu không có.</summary>
        public KetQuaChanCot? ThietKe(double dMin, double tMin)
        {
            if (_ds.Count == 0) return null;
            double gh = _c.HeSoSuDung.ToiDa;
            PhuongAnChanCot? tot = null; double kgTot = double.MaxValue;
            double tCanh = _bao.Max(t => LucDocCanh(t.N * 1e3, t.M * 1e6)) / ((2 * _td.B - _td.Tw - 40) * Fw * gh);
            double hanCanh = Math.Max(6, Math.Ceiling(tCanh));
            if (hanCanh > Math.Min(14, 1.2 * _td.Tf)) hanCanh = 0; // đường hàn góc quá lớn: hàn ngấu hoàn toàn
            foreach (double d in _q.DuongKinh.Where(x => x >= dMin))
            {
                double neo = ChieuSauNeo(d);
                if (neo > _sauToiDa) continue;
                double mep = Math.Ceiling(1.8 * d / 5) * 5, eCanh = CachCanh(d);
                foreach (int moiPhia in _ngam ? new[] { 2, 3, 4 } : new[] { 2 })
                    for (double b = Math.Ceiling((_td.B + 40) / 50) * 50; b <= _td.B + 450; b += 50)
                    {
                        if (moiPhia > 1 && (b - 2 * mep) / (moiPhia - 1) < 3.5 * d + 20) continue;
                        // Sườn ngoài cùng phải tựa vào cánh cột để hàn được
                        if (_ngam && (b - 2 * mep) / (moiPhia - 1) * (moiPhia - 2) / 2 > _td.B / 2 - 15) continue;
                        double h0 = _ngam ? Math.Ceiling((_td.H + 2 * (eCanh + mep)) / 50) * 50 : Math.Ceiling((_td.H + 60) / 10) * 10;
                        for (double h = h0; h <= _td.H + (_ngam ? 700 : 160); h += 50)
                        // Hàng bu lông: gần cánh cột (bản đế làm việc hai cạnh) hoặc sát mép bản đế (cánh tay đòn lớn nhất)
                        foreach (double v in _ngam ? new[] { Math.Min(h / 2 - mep, _td.H / 2 + eCanh + 60), h / 2 - mep }.Distinct() : new[] { Math.Max(50, _td.H / 2 - _td.Tf - Math.Max(50, 2 * d)) })
                        {
                            // Ép bê tông và bu lông không phụ thuộc bản đế dày mỏng: loại sớm
                            var p0 = new PhuongAnChanCot(b, h, 20, 2 * moiPhia, d, neo, v, _ngam ? mep : Math.Max(mep, b / 2 - Math.Max(50, Math.Min(75, (b - 2 * mep) / 2))), 0, 0, 0, 0, hanCanh, 0, 0, 0);
                            double sm = 0, tk = 0;
                            foreach (var t in _bao) { var k = PhanBo(t.N * 1e3, t.M * 1e6, b, h, v); sm = Math.Max(sm, k.SMax); tk = Math.Max(tk, k.T); }
                            if (sm > gh * (_ngam ? _q.PsiKhongDeu : 1) * _bt.Rb || K0 * tk / (moiPhia * Abn(d)) > gh * Fba) continue;
                            p0 = ThemChot(p0, gh);
                            foreach (int sb in _ngam ? new[] { 0, 1, 2, 3, 4 } : new[] { 0 })
                            {
                                // Sườn không phụ thuộc chiều dày bản đế: lấy sườn nhẹ nhất đạt, rồi bản đế mỏng nhất đạt
                                var ps = p0 with { SuonBung = sb, T = tMin };
                                if (_ngam)
                                {
                                    var s = Suon.Select(x => ps with { SuonDay = x.Ts, SuonCao = x.Hs, HanSuon = x.Hf }).TakeWhile(x => KhoiLuong(x) < kgTot).FirstOrDefault(x => Dat(x, true, gh));
                                    if (s == null) continue;
                                    ps = s;
                                }
                                foreach (double tp in Day.Where(x => x >= tMin))
                                {
                                    var p = ps with { T = tp }; double kg = KhoiLuong(p);
                                    if (kg >= kgTot) break;
                                    if (!Dat(p, false, gh)) continue;
                                    tot = p; kgTot = kg; break;
                                }
                            }
                        }
                    }
            }
            return tot == null ? null : ThuyetMinh(tot);
        }

        private static readonly (double Ts, double Hs, double Hf)[] Suon = (from ts in new[] { 10.0, 12, 14, 16, 18, 20, 22, 25 } from hs in new[] { 200.0, 250, 300, 350, 400, 450, 500 } from hf in new[] { 6.0, 8, 10, 12, 14 } where hf <= 1.2 * ts orderby ts * hs, hf select (ts, hs, hf)).ToArray();

        private PhuongAnChanCot ThemChot(PhuongAnChanCot p, double gh)
        {
            if (_ds.All(t => Math.Abs(t.Q) * 1e3 <= gh * MaSat(p, t))) return p;
            double q = _ds.Max(t => Math.Abs(t.Q)) * 1e3 / gh, hep = Math.Max(100, Math.Floor((_td.B - 40) / 10) * 10);
            (double Sau, double T) Chon(double bc)
            {
                double sau = Math.Max(60, Math.Ceiling(q / (_bt.Rb * bc) / 10) * 10);
                return (sau, Math.Sqrt(6 * q * (Vua + sau / 2) / (bc * F(50))));
            }
            // Chốt rộng theo cánh cột; lực cắt lớn thì mở rộng gần hết bề rộng bản đế để chốt mỏng lại
            double b = hep; var k = Chon(b);
            while (k.T > 40 && b + 10 <= p.B - 100) { b += 10; k = Chon(b); }
            return p with { ChotB = b, ChotH = Vua + k.Sau, ChotT = Day.Append(80).First(x => x >= Math.Min(80, k.T)) };
        }

        private static string S(double v, string f = "0.##") => Dd.S(v, f);

        public static string TenHanCanh(double hf) => hf > 0 ? $"hàn góc hf = {hf:0}" : "vát mép, hàn ngấu hoàn toàn";

        private KetQuaChanCot ThuyetMinh(PhuongAnChanCot p)
        {
            var kq = new KetQuaChanCot { PhuongAn = p, NMax = Math.Max(0, _bao.Max(t => t.N)), NhoMax = Math.Max(0, -_bao.Min(t => t.N)), MMax = _bao.Max(t => Math.Abs(t.M)), QMax = _ds.Max(t => Math.Abs(t.Q)) };
            var tm = kq.Tm;
            tm.Nhom = "Chân cột"; tm.TietDien = $"bản đế PL{p.T:0}×{p.B:0}×{p.H:0}";
            tm.CotThep = $"{p.NBuLong}M{p.D:0}, chôn {p.Neo:0}" + (p.CoSuon ? $"; sườn PL{p.SuonDay:0}×{p.SuonCao:0}" : "") + (p.ChotT > 0 ? $"; chốt chịu cắt PL{p.ChotT:0}×{p.ChotB:0}×{p.ChotH:0}" : "");
            tm.TieuDe("Số liệu");
            tm.Viet($"Cột {_td.Ten}, chân cột {(_ngam ? "ngàm" : "khớp")}. Bê tông cổ móng {_bt.Cap}: Rb = {S(_bt.Rb)} MPa. Thép bản đế, sườn {_c.VatLieu.Mac}. Bu lông neo cấp bền {_q.CapBen}: fy = {S(_q.FyBuLong)} MPa, fba = {S(_q.HeSoFba)}·fy = {S(Fba)} MPa; k0 = {S(K0)} ({(_cauTruc ? "có cầu trục, tải động" : "tải tĩnh")}).");
            tm.Viet($"Phản lực tính toán lớn nhất tại chân cột ({_soToHop} tổ hợp × vị trí): nén N = {S(kq.NMax, "0")} kN, nhổ {S(kq.NhoMax, "0")} kN, |M| = {S(kq.MMax, "0")} kNm, |Q| = {S(kq.QMax, "0")} kN.");
            tm.TieuDe("Ứng suất dưới bản đế và lực kéo bu lông neo");
            tm.CT("σmax, σmin = N/(B·L) ± 6M/(B·L²);  c = σmax·L/(σmax + |σmin|);  a = L/2 − c/3;  T = (M − N·a)/y");
            var bang = new List<string[]> { new[] { "Tổ hợp", "N (kN)", "M (kNm)", "σmax (MPa)", "σmin (MPa)", "T một phía (kN)" } };
            var pb = _bao.Select(t => (T: t, K: PhanBo(t.N * 1e3, t.M * 1e6, p.B, p.H, p.V))).ToList();
            foreach (var x in pb.OrderByDescending(x => x.K.SMax).Take(3).Concat(pb.OrderByDescending(x => x.K.T).Take(3)).GroupBy(x => x.T).Select(g => g.First()))
                bang.Add(new[] { x.T.Ma, S(x.T.N, "0.#"), S(x.T.M, "0.#"), S(x.K.SMax), S(x.K.SMin), Dd.Kn(x.K.T, "0.#") });
            tm.Bang(bang);
            tm.TieuDe("Phương án chọn");
            tm.Viet($"Bản đế B × L × t = {p.B:0} × {p.H:0} × {p.T:0} mm; {p.NBuLong} bu lông neo M{p.D:0} (Abn = {S(Abn(p.D))} mm²), hai hàng cách tim cột {S(p.V, "0")} mm, chôn sâu {p.Neo:0} mm có móc." +
                (p.CoSuon ? $" Sườn đế PL{p.SuonDay:0} cao {p.SuonCao:0} mm, {p.MoiPhia - 1} sườn mỗi phía" + (p.SuonBung > 0 ? $", {p.SuonBung} sườn ngang mỗi bên bụng" : "") + $", hàn hai mặt hf = {p.HanSuon:0} mm." : "") +
                $" Cánh cột vào bản đế: {TenHanCanh(p.HanCanh)}." + (p.ChotT > 0 ? $" Chốt chịu cắt PL{p.ChotT:0}×{p.ChotB:0}×{p.ChotH:0} hàn ngấu dưới bản đế (chừa hốc trong cổ móng, chèn vữa không co ngót)." : ""));
            var ds = Kiem(p);
            foreach (var k in ds) tm.Kiem(k.Ten + (k.Ma == "" ? "" : $" [{k.Ma}]"), k.BieuThuc, k.S, k.R, k.DonVi, k.CanCu);
            var cp = ds.Where(k => k.DonVi != "mm").OrderByDescending(k => k.HeSo).First();
            tm.NoiLucChiPhoi = $"{cp.Ten}: {S(cp.HeSo, "0.00")}";
            tm.Viet("Cột hồi đã kể lực cắt do gió lên tường hồi. Chưa kể: lực giằng cột ở khoang giằng, lực cắt ngoài mặt phẳng khung, phá hoại bê tông dạng nón quanh bu lông (cổ móng có thép dọc nối chồng). Kỹ sư kiểm tra trước khi phát hành.");
            return kq;
        }

        /// <summary>Khai báo ghi vào ketCau.chanCotThep của mô hình.</summary>
        public static ChanCotKhaiBao KhaiBao(NhaXuong.Core.CauHinh.LoaiCot loai, KetQuaChanCot k)
        {
            var p = k.PhuongAn;
            return new ChanCotKhaiBao
            {
                LoaiCot = loai, BanDeB = p.B, BanDeH = p.H, BanDeDay = p.T, SoBuLong = p.NBuLong, DuongKinh = p.D, ChieuDaiNeo = p.Neo, BuLongCachTim = p.V, BuLongCachMep = p.Mep,
                SuonDay = p.CoSuon ? p.SuonDay : null, SuonCao = p.CoSuon ? p.SuonCao : null, SoSuonBung = p.SuonBung > 0 ? p.SuonBung : null, HanCanh = p.HanCanh, HanSuon = p.CoSuon ? p.HanSuon : null,
                ChotRong = p.ChotT > 0 ? p.ChotB : null, ChotCao = p.ChotT > 0 ? p.ChotH : null, ChotDay = p.ChotT > 0 ? p.ChotT : null,
                NTinhToan = Math.Round(k.NMax, 1), NhoTinhToan = Math.Round(k.NhoMax, 1), MTinhToan = Math.Round(k.MMax, 1), QTinhToan = Math.Round(k.QMax, 1), HeSoSuDung = Math.Round(k.Tm.KiemTra.Where(x => x.DonVi != "mm").Max(x => x.HeSo), 3),
            };
        }
    }
}
