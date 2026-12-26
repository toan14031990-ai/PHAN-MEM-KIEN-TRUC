using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Structural.Btct
{
    /// <summary>
    /// Cọc đài thấp chịu lực ngang: dầm trên nền đàn hồi, hệ số nền cz = K·z/γc tăng theo độ sâu (mô hình phụ lục A, TCVN 10304), z tính từ đáy đài.
    /// Giải bằng phần tử thanh nên dùng được cho nền nhiều lớp; nền một lớp cho cùng kết quả với các hệ số A0, B0, C0 của phụ lục.
    /// Hệ tuyến tính: giải một lần với lực ngang 1 kN ở đầu cọc rồi nhân lên.
    /// </summary>
    public sealed class CocChiuNgang
    {
        /// <summary>Hệ số điều kiện làm việc của cọc đơn khi tính hệ số nền.</summary>
        public const double GammaC = 3;
        /// <summary>
        /// Giảm K: bản 2025 hạ hệ số tỷ lệ K so với bản 2014 nhưng chưa có bảng số mới, tạm lấy một nửa cận dưới của bản 2014 (giả định).
        /// </summary>
        public const double GiamK = 0.5;
        public const string DoiChieu = "Cọc chịu lực ngang: mô hình nền, γc = 3, bề rộng quy ước bp và bảng K lấy theo TCVN 10304:2014 (phụ lục A) qua tài liệu trích dẫn; bản 2025 hạ K nhưng chưa có bảng số mới nên tạm lấy một nửa cận dưới của bản 2014. Bùn, đất chảy (ngoài bảng) lấy K = 1000 kN/m⁴ trước khi giảm. CHƯA đối chiếu với bản in của tiêu chuẩn 2025.";

        public readonly struct Lop
        {
            public Lop(double day, double k, LopDatKhaiBao? dat) { Day = day; K = k; Dat = dat; }
            /// <summary>Độ sâu đáy lớp từ đáy đài, m.</summary>
            public double Day { get; }
            /// <summary>Hệ số tỷ lệ đã giảm, kN/m⁴.</summary>
            public double K { get; }
            public LopDatKhaiBao? Dat { get; }
        }

        public IReadOnlyList<Lop> CacLop { get; }
        /// <summary>Bề rộng quy ước của cọc, m.</summary>
        public double Bp { get; }
        /// <summary>Độ cứng uốn, kNm².</summary>
        public double EI { get; }
        /// <summary>Hệ số biến dạng αε của lớp đất ngay dưới đài, 1/m.</summary>
        public double Alpha { get; }
        /// <summary>Do lực ngang 1 kN: chuyển vị đầu cọc (m), mô men đầu cọc và lớn nhất dọc cọc (kNm, trị tuyệt đối).</summary>
        public double Y0 { get; private set; }
        public double MDau { get; private set; }
        public double MMax { get; private set; }
        private readonly double[] _y;
        private readonly double _dz;

        /// <param name="ngam">true: đầu cọc không xoay (ngàm vào đài cứng); false: đầu cọc xoay tự do.</param>
        public CocChiuNgang(double canhMm, double daiM, double ei, IReadOnlyList<Lop> lop, bool ngam = true)
        {
            double d = canhMm / 1000;
            CacLop = lop; EI = ei;
            Bp = d >= 0.8 ? d + 1 : 1.5 * d + 0.5;
            Alpha = Math.Pow(lop[0].K * Bp / (GammaC * ei), 0.2);
            int n = Math.Max(20, (int)Math.Ceiling(daiM / 0.2)), bac = 2 * (n + 1);
            _dz = daiM / n;
            var a = new double[bac, 4]; // nửa băng trên: a[i, j] = K(i, i + j)
            double h = _dz, k0 = ei / (h * h * h);
            double[,] ke = { { 12, 6 * h, -12, 6 * h }, { 6 * h, 4 * h * h, -6 * h, 2 * h * h }, { -12, -6 * h, 12, -6 * h }, { 6 * h, 2 * h * h, -6 * h, 4 * h * h } };
            for (int e = 0; e < n; e++)
                for (int i = 0; i < 4; i++) for (int j = i; j < 4; j++) a[2 * e + i, j - i] += k0 * ke[i, j];
            for (int i = 0; i <= n; i++) a[2 * i, 0] += Cz(i * h) * Bp * (i == 0 || i == n ? h / 2 : h);
            var f = new double[bac]; f[0] = 1;
            if (ngam) { a[1, 0] = 1; a[0, 1] = 0; for (int j = 1; j < 4; j++) a[1, j] = 0; }
            for (int i = 0; i < bac; i++)
                for (int j = 1; j < 4 && i + j < bac; j++)
                {
                    double t = a[i, j] / a[i, 0];
                    if (t == 0) continue;
                    for (int m = j; m < 4; m++) a[i + j, m - j] -= t * a[i, m];
                    f[i + j] -= t * f[i];
                }
            for (int i = bac - 1; i >= 0; i--)
            {
                for (int j = 1; j < 4 && i + j < bac; j++) f[i] -= a[i, j] * f[i + j];
                f[i] /= a[i, 0];
            }
            _y = Enumerable.Range(0, n + 1).Select(i => f[2 * i]).ToArray();
            Y0 = _y[0];
            for (int e = 0; e < n; e++)
            {
                double M(int r) => k0 * Enumerable.Range(0, 4).Sum(j => ke[r, j] * f[2 * e + j]);
                if (e == 0) MDau = Math.Abs(M(1));
                MMax = Math.Max(MMax, Math.Max(Math.Abs(M(1)), Math.Abs(M(3))));
            }
        }

        private double Cz(double z)
        {
            double k = CacLop[CacLop.Count - 1].K;
            foreach (var l in CacLop) if (z < l.Day) { k = l.K; break; }
            return k * z / GammaC;
        }

        /// <summary>Áp lực lên đất ở độ sâu z do lực ngang 1 kN, kPa.</summary>
        public double ApLuc(double z)
        {
            double t = Math.Min(z / _dz, _y.Length - 1); int i = Math.Min((int)t, _y.Length - 2);
            return Cz(z) * Math.Abs(_y[i] + (_y[i + 1] - _y[i]) * (t - i));
        }

        /// <summary>Hệ số tỷ lệ K, kN/m⁴: cận dưới của từng nhóm đất trong bảng TCVN 10304:2014, chưa nhân <see cref="GiamK"/>.</summary>
        public static double HeSoK(LopDatKhaiBao l)
        {
            double? il = NenDat.DoSetDung(l);
            switch (l.Loai)
            {
                case LoaiDat.Da: return 100000;
                case LoaiDat.CuoiSoi: return 50000;
                case LoaiDat.CatTho: return l.N < 10 ? 7000 : 18000;
                case LoaiDat.CatTrung: case LoaiDat.CatMin: return l.N < 10 ? 7000 : 12000;
                case LoaiDat.CatBui: return 7000;
                case LoaiDat.CatPha: return il is not double p ? 4000 : p < 0 ? 12000 : p <= 1 ? 7000 : 1000;
                case LoaiDat.Set: case LoaiDat.SetPha: return il is not double s ? 4000 : s < 0 ? 18000 : s <= 0.5 ? 12000 : s <= 0.75 ? 7000 : s <= 1 ? 4000 : 1000;
                case LoaiDat.BunSet: return 1000;
                default: return 4000; // đất lấp: không có trong bảng, lấy như đất dẻo chảy
            }
        }
    }
}
