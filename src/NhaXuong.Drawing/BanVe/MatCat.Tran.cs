using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Trần phòng bị mặt cắt đi qua, kèm đèn nằm gần mặt cắt.</summary>
    public sealed partial class MatCat
    {
        /// <summary>Đèn cách mặt cắt không quá khoảng này thì vẽ, mm.</summary>
        private const double GanMatCat = 1200;

        private void VeTran()
        {
            var cot = _cot.Select(c => (A: Math.Min(US(c.SA), US(c.SB)), B: Math.Max(US(c.SA), US(c.SB)), c.Z0, c.Z1)).ToList();
            foreach (var t in KT.Tran)
            {
                if (_cat < (_ngang ? t.X0 : t.Y0) || _cat > (_ngang ? t.X1 : t.Y1)) continue;
                double u0 = US(_ngang ? t.Y0 : t.X0), u1 = US(_ngang ? t.Y1 : t.X1);
                double a = Math.Min(u0, u1), b = Math.Max(u0, u1), day = Math.Max(TranDayVe(t.Loai), 0.5 * _s);
                // Tấm trần dừng ở mặt cột nằm trong phòng.
                foreach (var (x0, x1) in TruKhoang(a, b, cot.Where(c => c.Z0 < t.Z && c.Z1 > t.Z).Select(c => (c.A, c.B))))
                    DaTuyen("KT-TRAN-CAT", new[] { P(x0, t.Z), P(x1, t.Z), P(x1, t.Z + day), P(x0, t.Z + day) }, true);
                _daDat.Add(new Hop(a, t.Z, b, t.Z + day));
                if (t.Den.Count == 0) continue;
                double gan = t.Den.Min(d => Math.Abs((_ngang ? d.X : d.Y) - _cat));
                if (gan > GanMatCat) continue;
                foreach (var d in t.Den.Where(d => Math.Abs((_ngang ? d.X : d.Y) - _cat) < gan + 1))
                {
                    double u = US(_ngang ? d.Y : d.X), r = (_ngang ? d.RongY : d.RongX) / 2, h = 0.9 * _s;
                    DaTuyen("KT-DEN", new[] { P(u - r, t.Z - h), P(u + r, t.Z - h), P(u + r, t.Z), P(u - r, t.Z) }, true);
                }
            }
        }

        /// <summary>Đèn khu sản xuất ở hàng gần mặt cắt nhất; đèn buồng thang khi mặt cắt đi qua buồng thang.</summary>
        private void VeDenTreo()
        {
            foreach (var k in KT.KhuDen.Where(k => k.MauDen != null && k.Den.Count > 0))
            {
                if (_cat < (_ngang ? k.X0 : k.Y0) || _cat > (_ngang ? k.X1 : k.Y1)) continue;
                double Cach(DenTreoDinhVi d) => Math.Abs((_ngang ? d.X : d.Y) - _cat);
                double gan = k.LaThang ? double.MaxValue : k.Den.Min(Cach) + 1, r = k.MauDen!.Rong / 2, h = Math.Max(k.MauDen.Cao, 0.9 * _s);
                foreach (var d in k.Den.Where(d => Cach(d) < gan).GroupBy(d => (_ngang ? d.Y : d.X, d.Z)).Select(g => g.First()))
                {
                    double u = US(_ngang ? d.Y : d.X);
                    DaTuyen("KT-DEN", k.LaThang ? new[] { P(u - r, d.Z - h), P(u + r, d.Z - h), P(u + r, d.Z), P(u - r, d.Z) }
                        : new[] { P(u - r, d.Z - h), P(u + r, d.Z - h), P(u + r * 0.4, d.Z), P(u - r * 0.4, d.Z) }, true);
                }
            }
        }

        private static double TranDayVe(LoaiTran l) => l == LoaiTran.Panel ? 50 : 30;

        private static IEnumerable<(double, double)> TruKhoang(double a, double b, IEnumerable<(double A, double B)> bo)
        {
            foreach (var (x0, x1) in bo.OrderBy(k => k.A))
            {
                if (x1 <= a || x0 >= b) continue;
                if (x0 > a + 1) yield return (a, x0);
                a = Math.Max(a, x1);
            }
            if (b > a + 1) yield return (a, b);
        }
    }
}
