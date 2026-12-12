using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Bố trí một nhóm thanh thép dọc: n thanh đường kính d, xếp thành số lớp; a = khoảng cách từ mép đến trọng tâm nhóm.</summary>
    public sealed record NhomThanh(int N, double D, int SoLop, double A)
    {
        public double As => N * Math.PI * D * D / 4;
        public override string ToString() => N == 0 ? "–" : $"{N}Ø{D:0}" + (SoLop > 1 ? $" ({SoLop} lớp)" : "");
        public static NhomThanh Rong => new(0, 0, 1, 0);
    }

    /// <summary>Cốt đai: số nhánh, đường kính, bước (mm).</summary>
    public sealed record CotDai(int Nhanh, double D, double S)
    {
        public double Asw => Nhanh * Math.PI * D * D / 4;
        public override string ToString() => $"Ø{D:0}a{S:0} ({Nhanh} nhánh)";
    }

    /// <summary>Kết quả tính cốt thép chịu uốn tiết diện chữ nhật (TCVN 5574:2018 8.1.2.2.3).</summary>
    public sealed record KetQuaUon(double M, double B, double H0, double AlphaM, double Xi, double XiR, double AsYc, bool CanThepNen, double AsNenYc);

    /// <summary>Kết quả kiểm tra khả năng chịu cắt (TCVN 5574:2018 8.1.3.3).</summary>
    public sealed record KetQuaCat(double Q, double Qb, double Qsw, double C, double QGh, double QDaiNen, double Qsw1, double SwMax, bool CoTinhDai);

    /// <summary>Kết quả kiểm tra nứt (TCVN 5574:2018 8.2.2).</summary>
    public sealed record KetQuaNut(double Mcrc, double SigmaSL, double SigmaS, double Ls, double Acrc1, double Acrc2, double Acrc3, bool CoNut)
    {
        public double AcrcDaiHan => Acrc1;
        public double AcrcNganHan => Acrc1 + Acrc2 - Acrc3;
    }

    /// <summary>Các hàm tính tiết diện chữ nhật BTCT theo TCVN 5574:2018. Đơn vị: N, mm, MPa (N·mm cho mô men).</summary>
    public static class TinhTietDien
    {
        public const double EpsB2 = 0.0035;

        public static double DienTich(double d) => Math.PI * d * d / 4;
        public static double KgM(double d) => 0.00617 * d * d;

        /// <summary>Cốt thép chịu kéo yêu cầu khi uốn (đặt cốt đơn; khi ξ &gt; ξR tính thêm cốt nén với ξ = ξR).</summary>
        public static KetQuaUon Uon(double m, double b, double h0, double aNen, BeTong bt, CotThep th)
        {
            m = Math.Abs(m);
            double xiR = th.XiR, amR = xiR * (1 - 0.5 * xiR);
            double am = m / (bt.Rb * b * h0 * h0);
            if (am <= amR)
            {
                double xi = 1 - Math.Sqrt(1 - 2 * am);
                return new KetQuaUon(m, b, h0, am, xi, xiR, bt.Rb * b * xi * h0 / th.Rs, false, 0);
            }
            double asn = (m - amR * bt.Rb * b * h0 * h0) / (th.Rsc * (h0 - aNen));
            double ask = (xiR * bt.Rb * b * h0 + th.Rsc * asn) / th.Rs;
            return new KetQuaUon(m, b, h0, am, xiR, xiR, ask, true, asn);
        }

        /// <summary>Khả năng chịu mô men của tiết diện có cốt kéo As, cốt nén As' (TCVN 5574:2018 (8.1)–(8.3)).</summary>
        public static (double Mgh, double X) MGh(double b, double h0, double As, double AsNen, double aNen, BeTong bt, CotThep th)
        {
            double xiR = th.XiR;
            double x = (th.Rs * As - th.Rsc * AsNen) / (bt.Rb * b);
            if (AsNen > 0 && x < 2 * aNen)
                // vùng nén nhỏ: bỏ qua cốt nén hoặc lấy mô men quanh cốt nén, chọn giá trị lớn hơn
                return (Math.Max(th.Rs * As * (h0 - aNen), MGh(b, h0, As, 0, aNen, bt, th).Mgh), Math.Max(x, 0));
            if (x > xiR * h0) x = xiR * h0;
            if (x < 0) x = 0;
            return (bt.Rb * b * x * (h0 - x / 2) + th.Rsc * AsNen * (h0 - aNen), x);
        }

        /// <summary>Chọn thanh cho diện tích yêu cầu trong bề rộng b (mm): ít lớp, đường kính hợp lý, khoảng hở ≥ max(d, hở min).
        /// Trả về null nếu không xếp được trong 2 lớp.</summary>
        public static NhomThanh? ChonThanh(double asYc, double b, double lopBaoVe, double dDai, IEnumerable<double> dsD, double hoMin, int nMin = 2, double dMin = 0)
        {
            NhomThanh? tot = null; double asTot = double.MaxValue;
            foreach (var d in dsD.Where(x => x >= dMin))
            {
                double rong = b - 2 * lopBaoVe - 2 * dDai;
                double ho = Math.Max(d, hoMin);
                int nLop = Math.Max(2, (int)Math.Floor((rong + ho) / (d + ho)));
                int n = Math.Max(nMin, (int)Math.Ceiling(asYc / DienTich(d) - 1e-9));
                int soLop = (int)Math.Ceiling((double)n / nLop);
                if (soLop > 2) continue;
                // trọng tâm nhóm (lớp 2 cách lớp 1 một khoảng hở ≥ max(d, 25))
                double a1 = lopBaoVe + dDai + d / 2;
                double a = soLop == 1 ? a1 : (a1 * nLop + (a1 + d + Math.Max(d, 25)) * (n - nLop)) / n;
                double asCo = n * DienTich(d);
                // ưu tiên: 1 lớp, diện tích thừa ít, đường kính không quá nhỏ so với số thanh
                double diem = asCo * (soLop == 1 ? 1 : 1.08) + (n > 6 ? 0.02 * asCo * (n - 6) : 0);
                if (diem < asTot) { asTot = diem; tot = new NhomThanh(n, d, soLop, a); }
            }
            return tot;
        }

        /// <summary>Khả năng chịu cắt nhỏ nhất theo các tiết diện nghiêng c ∈ [h0, 3h0] (TCVN 5574:2018 8.1.3.3.1–8.1.3.3.2),
        /// coi Q không giảm theo c (thiên về an toàn).</summary>
        public static KetQuaCat Cat(double q, double b, double h0, CotDai? dai, BeTong bt, CotThep thDai)
        {
            q = Math.Abs(q);
            double qsw1 = dai == null ? 0 : thDai.Rsw * dai.Asw / dai.S;
            bool coTinh = qsw1 >= 0.25 * bt.Rbt * b;
            double tot = double.MaxValue, cTot = h0, qbTot = 0, qswTot = 0;
            for (int i = 0; i <= 200; i++)
            {
                double c = h0 + 2 * h0 * i / 200.0;
                double qb = Math.Max(0.5 * bt.Rbt * b * h0, Math.Min(2.5 * bt.Rbt * b * h0, 1.5 * bt.Rbt * b * h0 * h0 / c));
                double qsw = coTinh ? 0.75 * qsw1 * Math.Min(c, 2 * h0) : 0;
                if (qb + qsw < tot) { tot = qb + qsw; cTot = c; qbTot = qb; qswTot = qsw; }
            }
            double qDai = 0.3 * bt.Rb * b * h0;
            double swMax = q > 0 ? bt.Rbt * b * h0 * h0 / q : double.PositiveInfinity;
            return new KetQuaCat(q, qbTot, qswTot, cTot, Math.Min(tot, qDai), qDai, qsw1, swMax, coTinh);
        }

        /// <summary>Chọn cốt đai nhẹ nhất đủ chịu Q, thoả bước tối đa cấu tạo.</summary>
        public static (CotDai Dai, KetQuaCat Kq) ChonDai(double q, double b, double h, double h0, double dDocMax, BeTong bt, CotThep thDai, CauHinhBtct ch, bool laCot = false, double dDocMin = 0)
        {
            int nhanh = b <= 350 ? 2 : 4;
            double dMin = Math.Max(6, laCot ? 0.25 * dDocMax : (h > 800 ? 8 : 6));
            double sMaxCt = laCot ? Math.Min(15 * (dDocMin > 0 ? dDocMin : dDocMax), 500) : Math.Min(0.5 * h0, 300);
            (CotDai, KetQuaCat)? tot = null; double kl = double.MaxValue;
            foreach (var d in ch.DuongKinh.Dai.Where(x => x >= dMin - 1e-9))
                foreach (var s in ch.DuongKinh.BuocDai.Where(x => x <= sMaxCt + 1e-9))
                {
                    var dai = new CotDai(nhanh, d, s);
                    var kq = Cat(q, b, h0, dai, bt, thDai);
                    if (kq.QGh < kq.Q || s > kq.SwMax) continue;
                    double w = dai.Asw / s;
                    if (w < kl - 1e-12) { kl = w; tot = (dai, kq); }
                }
            if (tot == null)
            {
                var dai = new CotDai(nhanh, ch.DuongKinh.Dai.Max(), ch.DuongKinh.BuocDai.Min());
                tot = (dai, Cat(q, b, h0, dai, bt, thDai));
            }
            return tot.Value;
        }

        /// <summary>Chiều cao vùng nén x và mô men quán tính quy đổi của tiết diện đã nứt (bỏ bê tông vùng kéo), hệ số quy đổi α.</summary>
        public static (double X, double I) TietDienNut(double b, double h0, double As, double AsNen, double aNen, double alpha)
        {
            // b x²/2 + α As'(x − a') − α As (h0 − x) = 0
            double A = b / 2, B = alpha * (As + AsNen), C = -alpha * (As * h0 + AsNen * aNen);
            double x = (-B + Math.Sqrt(B * B - 4 * A * C)) / (2 * A);
            double i = b * x * x * x / 3 + alpha * As * (h0 - x) * (h0 - x) + alpha * AsNen * (x - aNen) * (x - aNen);
            return (x, i);
        }

        /// <summary>Mô men hình thành vết nứt Mcrc = Rbt,ser · Wpl, Wpl = 1,3 W (tiết diện chữ nhật, TCVN 5574:2018 8.2.2.3).</summary>
        public static double MCrc(double b, double h, BeTong bt) => bt.RbtSer * 1.3 * b * h * h / 6;

        /// <summary>Ứng suất trong cốt thép kéo tại tiết diện có vết nứt: σs = α·M(h0 − x)/Ired với α = Es/Eb,red (εb1,red = 0,0015).</summary>
        public static double SigmaS(double m, double b, double h0, double As, double AsNen, double aNen, BeTong bt, CotThep th, double epsB1Red)
        {
            double ebRed = bt.RbSer / epsB1Red;
            double alpha = th.Es / ebRed;
            var (x, i) = TietDienNut(b, h0, As, AsNen, aNen, alpha);
            return alpha * Math.Abs(m) * (h0 - x) / i;
        }

        /// <summary>Bề rộng vết nứt (TCVN 5574:2018 8.2.2.2): acrc = φ1 φ2 φ3 ψs σs/Es ls; φ2 = 0,5, φ3 = 1, ψs = 1.</summary>
        public static KetQuaNut Nut(double mDaiHan, double mToanBo, double b, double h, double h0, double a, NhomThanh keo, double AsNen, double aNen, BeTong bt, CotThep th, CauHinhBtct ch)
        {
            double mcrc = MCrc(b, h, bt);
            double As = keo.As;
            double sL = SigmaS(mDaiHan, b, h0, As, AsNen, aNen, bt, th, ch.Nut.EpsB1RedNganHan);
            double s = SigmaS(mToanBo, b, h0, As, AsNen, aNen, bt, th, ch.Nut.EpsB1RedNganHan);
            // chiều cao vùng kéo yt = 0,5h, không nhỏ hơn 2a (TCVN 5574:2018 8.2.2.2.4)
            double abt = b * Math.Max(2 * a, 0.5 * h);
            double ls = 0.5 * abt / As * keo.D;
            ls = Math.Max(Math.Max(10 * keo.D, 100), Math.Min(ls, Math.Min(40 * keo.D, 400)));
            double A(double sig, double phi1) => phi1 * 0.5 * 1.0 * 1.0 * sig / th.Es * ls;
            bool coNut = Math.Abs(mToanBo) > mcrc;
            if (!coNut) return new KetQuaNut(mcrc, sL, s, ls, 0, 0, 0, false);
            return new KetQuaNut(mcrc, sL, s, ls, A(sL, 1.4), A(s, 1.0), A(sL, 1.0), true);
        }

        /// <summary>Độ cứng chống uốn D (N·mm²) theo TCVN 5574:2018 8.2.3.3: tiết diện không nứt D = Eb1·Ired (Eb1 = 0,85Eb ngắn hạn, Eb/(1+φb,cr) dài hạn);
        /// có nứt D = Eb,red·Ired với Eb,red = Rb,ser/εb1,red, αs2 = Es/Eb,red (ψs = 1).</summary>
        public static double DoCung(double m, double b, double h, double h0, double As, double AsNen, double aNen, bool daiHan, BeTong bt, CotThep th, CauHinhBtct ch)
        {
            if (Math.Abs(m) <= MCrc(b, h, bt))
            {
                double eb1 = daiHan ? bt.Eb / (1 + bt.PhiCr) : 0.85 * bt.Eb;
                double al = th.Es / eb1;
                double ired = b * h * h * h / 12 + al * As * Math.Pow(h0 - h / 2, 2) + al * AsNen * Math.Pow(h / 2 - aNen, 2);
                return eb1 * ired;
            }
            double ebRed = bt.RbSer / (daiHan ? ch.Nut.EpsB1RedDaiHan : ch.Nut.EpsB1RedNganHan);
            var (_, i) = TietDienNut(b, h0, As, AsNen, aNen, th.Es / ebRed);
            return ebRed * i;
        }
    }
}
