using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Phần mặt cắt đi qua thang bộ trong xưởng và ram dốc trước cửa cuốn: vế, chiếu nghỉ bị cắt tô bê tông, phần phía sau vẽ nét thấy.</summary>
    public sealed partial class MatCat
    {
        /// <summary>Lòng các buồng thang bị mặt phẳng cắt đi qua (kể cả vách).</summary>
        private readonly List<(BuongThangDinhVi B, Hop Long, bool VachSau)> _buongCat = new();
        private IEnumerable<Hop> LongBuongCat => _buongCat.Select(b => b.Long);
        /// <summary>Lòng buồng thang có vách của chính nó ở phía sau, che cột, giằng, cửa nằm xa hơn.</summary>
        private IEnumerable<Hop> BuongCheSau => _buongCat.Where(b => b.VachSau).Select(b => b.Long);

        private bool BiCat(BuongThangDinhVi b) => !b.LaThangMay && _cat > (_ngang ? b.X0 : b.Y0) + 1 && _cat < (_ngang ? b.X1 : b.Y1) - 1;
        private static bool LaVachCua(TuongDinhVi w, BuongThangDinhVi b) => w.Ma.StartsWith($"VT-{b.Ma}-", StringComparison.Ordinal);
        private bool LaVachBuongCat(TuongDinhVi w) => _buongCat.Any(b => LaVachCua(w, b.B));

        private double S(Diem2 p) => _ngang ? p.Y : p.X;

        private void ChuanBiThangCat()
        {
            foreach (var b in KT.NhieuTang?.Buong.Where(BiCat) ?? Enumerable.Empty<BuongThangDinhVi>())
            {
                double a = US(_ngang ? b.Y0 : b.X0), c = US(_ngang ? b.Y1 : b.X1);
                var long_ = new Hop(Math.Min(a, c), 0, Math.Max(a, c), Mai.CaoDoDinhCot);
                var sau = KT.Tuong.Where(w => LaVachCua(w, b) && (_ngang ? !w.Ngang : w.Ngang) && PhiaSau(T(w.Dau))).ToList();
                _buongCat.Add((b, long_, sau.Count > 0));
                if (sau.Count == 0) continue;
                _cuaThay.RemoveAll(q => Math.Min(q.Hop.XMax, long_.XMax) - Math.Max(q.Hop.XMin, long_.XMin) > 0.5 * q.Hop.Rong);
                _buongThay.RemoveAll(h => h.XMin >= long_.XMin - 1 && h.XMax <= long_.XMax + 1);
                foreach (var q in KT.Cua.Where(q => q.Tuong != null && sau.Contains(q.Tuong)))
                {
                    double u = U(q.Tam), z = CotTang(q.Tang) + q.CaoDoBau;
                    _cuaThay.Add((new Hop(u - q.Rong / 2, z, u + q.Rong / 2, z + q.Cao), q));
                }
            }
        }

        // ───────────── ram dốc trước cửa cuốn ─────────────

        private IEnumerable<RamDinhVi> RamCat => KT.Nen.Ram.Where(r => r.Cua?.Tuong is { } w && w.Ngang == _ngang && Math.Abs(T(r.Cua.Tam) - _cat) < r.Cua.Rong / 2);

        private void VeRamCat()
        {
            foreach (var r in RamCat)
            {
                double tu = US(S(r.Bien[2])), den = US(S(r.Bien[1]));
                if (Math.Abs(tu - den) < 1 || San > -1) continue;
                BeTongCat(new[] { P(tu, San), P(den, 0), P(den, San) });
            }
        }

        // ───────────── thang bộ ─────────────

        private void VeThangCat()
        {
            var thang = KT.CauThang.Where(c => !c.TrongVanPhong && c.Ve.Count > 0 && !c.Ve[0].Xoan && c.HopBao is var h && _cat > (_ngang ? h.X0 : h.Y0) + 1 && _cat < (_ngang ? h.X1 : h.Y1) - 1).ToList();
            // Phần bị cắt trước, rồi phần thấy phía sau: nét khuất sau bê tông bị cắt được bỏ.
            var dac = new List<IReadOnlyList<Diem>>();
            foreach (var ct in thang)
            {
                foreach (var c in ct.ChieuNghi.Where(c => c.Bien.Count > 2 && TrongKhoang(c.Bien.Select(T))))
                    ThemDac(ct, HopChieu(ct, c), dac);
                foreach (var v in ct.Ve.Where(v => v.CoBac.Count > 1 && TrongKhoang(v.CoBac.SelectMany(k => new[] { T(k.A), T(k.B) }))))
                    ThemDac(ct, SongSongMatCat(v) ? VeCatDoc(ct, v) : VeCatNgang(ct, v), dac);
            }
            foreach (var ct in thang)
            {
                foreach (var c in ct.ChieuNghi.Where(c => c.Bien.Count > 2 && c.Bien.All(p => PhiaSau(T(p) + _h))))
                    NetThay(HopChieu(ct, c), true, dac);
                foreach (var v in ct.Ve.Where(v => v.CoBac.Count > 1))
                {
                    if (SongSongMatCat(v))
                    {
                        if (TrongKhoang(new[] { T(v.CoBac[0].A), T(v.CoBac[0].B) })) LanCanVe(ct, v, dac);
                        else if (PhiaSau(T(Giua(v, 0)))) NetThay(VeCatDoc(ct, v), true, dac);
                    }
                    else VeNgangPhiaSau(v, dac);
                }
            }
        }

        private bool TrongKhoang(IEnumerable<double> t) { var ds = t.ToList(); return _cat > ds.Min() + 0.5 && _cat < ds.Max() - 0.5; }
        private static Diem2 Giua(VeThangDinhVi v, int i) => (v.CoBac[i].A + v.CoBac[i].B) * 0.5;
        private bool SongSongMatCat(VeThangDinhVi v) => Math.Abs(T(v.HuongLen)) < 0.5;
        private static double DayDung(CauThangDinhVi ct) => (ct.DayBanThang > 0 ? ct.DayBanThang : 60) * Math.Sqrt(ct.B * ct.B + ct.H * ct.H) / Math.Max(ct.B, 1);

        private void ThemDac(CauThangDinhVi ct, List<Diem> bien, List<IReadOnlyList<Diem>> dac)
        {
            if (ct.VatLieu == VatLieuCauThang.Btct) BeTongCat(bien); else DaTuyen("KT-KETCAU", bien, true);
            dac.Add(bien);
        }

        private List<Diem> HopChieu(CauThangDinhVi ct, ChieuNghiDinhVi c)
        {
            var u = c.Bien.Select(p => US(S(p))).ToList();
            double day = c.Day > 0 ? c.Day : ct.DayBanThang > 0 ? ct.DayBanThang : 60;
            return DaGiac.TuHop(new Hop(u.Min(), c.Z - day, u.Max(), c.Z)).ToList();
        }

        /// <summary>Biên dạng vế chạy theo mặt cắt: các bậc ở trên, mặt dưới bản thang ở dưới (vế từ nền: cắt tại mặt nền).</summary>
        private List<Diem> VeCatDoc(CauThangDinhVi ct, VeThangDinhVi v)
        {
            var kq = new List<Diem>(); double z = v.Z0; int n = v.CoBac.Count;
            for (int i = 0; i < n; i++)
            {
                double u = US(S(Giua(v, i)));
                kq.Add(P(u, z)); z = v.ZBac[i]; kq.Add(P(u, z));
                if (i + 1 < n) kq.Add(P(US(S(Giua(v, i + 1))), z));
            }
            double u0 = US(S(Giua(v, 0))), u1 = US(S(Giua(v, n - 1))), dz = DayDung(ct), z1 = n > 1 ? v.ZBac[n - 2] : v.Z0;
            kq.Add(P(u1, z1 - dz));
            if (v.Z0 > 1) kq.Add(P(u0, v.Z0 - dz));
            else if (z1 - dz > v.Z0) kq.Add(P(u0 + (u1 - u0) * dz / Math.Max(z1 - v.Z0, 1), v.Z0));
            return kq;
        }

        /// <summary>Vế chạy thẳng góc mặt cắt: tiết diện bản thang và bậc tại chỗ cắt.</summary>
        private List<Diem> VeCatNgang(CauThangDinhVi ct, VeThangDinhVi v)
        {
            int n = v.CoBac.Count, i = 0;
            double t0 = T(Giua(v, 0)), t1 = T(Giua(v, n - 1)), k = (_cat - t0) / (t1 - t0);
            while (i + 1 < n - 1 && (T(Giua(v, i + 1)) - t0) / (t1 - t0) < k) i++;
            double zDuoi = Math.Max(v.Z0 > 1 ? double.MinValue : v.Z0, v.Z0 + (v.ZBac[n - 1] - v.Z0) * (n - 1) / n * k - DayDung(ct));
            double ua = US(S(v.CoBac[0].A)), ub = US(S(v.CoBac[0].B));
            return DaGiac.TuHop(new Hop(Math.Min(ua, ub), zDuoi, Math.Max(ua, ub), v.ZBac[i])).ToList();
        }

        /// <summary>Các mặt bậc nhìn thấy phía sau mặt cắt của vế chạy theo hướng nhìn.</summary>
        private void VeNgangPhiaSau(VeThangDinhVi v, List<IReadOnlyList<Diem>> dac)
        {
            double ua = US(S(v.CoBac[0].A)), ub = US(S(v.CoBac[0].B));
            var z = Enumerable.Range(0, v.CoBac.Count).Where(i => PhiaSau(T(Giua(v, i)))).Select(i => v.ZBac[i]).ToList();
            if (z.Count == 0) return;
            foreach (var y in z) NetThay(new List<Diem> { P(ua, y), P(ub, y) }, false, dac);
            foreach (var u in new[] { ua, ub }) NetThay(new List<Diem> { P(u, z.Min()), P(u, z.Max()) }, false, dac);
        }

        private void LanCanVe(CauThangDinhVi ct, VeThangDinhVi v, List<IReadOnlyList<Diem>> dac)
        {
            int n = v.CoBac.Count; double h = ct.CaoLanCan > 0 ? ct.CaoLanCan : 900;
            Diem Mui(int i, double them) => P(US(S(Giua(v, i))), v.ZBac[i] + them);
            foreach (var d in new[] { h, h - 50 }) NetThay(new List<Diem> { Mui(0, d), Mui(n - 1, d) }, false, dac);
            for (int i = 0; i < n; i += 3) NetThay(new List<Diem> { Mui(i, 0), Mui(i, h - 50) }, false, dac);
        }

        /// <summary>Vẽ nét thấy, bỏ phần nằm trong các mảng bê tông bị cắt.</summary>
        private void NetThay(IReadOnlyList<Diem> d, bool kin, List<IReadOnlyList<Diem>> dac)
        {
            for (int i = 0; i + 1 < d.Count || kin && i < d.Count; i++)
            {
                Diem a = d[i], b = d[(i + 1) % d.Count];
                var moc = new List<double> { 0, 1 };
                foreach (var p in dac)
                    for (int k = 0; k < p.Count; k++) if (Giao(a, b, p[k], p[(k + 1) % p.Count]) is double t) moc.Add(t);
                moc.Sort();
                double? dau = null; double cuoi = 0;
                void Xa() { if (dau is double q && (cuoi - q) * (b - a).DoDai > 5) Duong("KT-MC-THAY", Noi(a, b, q), Noi(a, b, cuoi)); dau = null; }
                for (int k = 0; k + 1 < moc.Count; k++)
                {
                    if (moc[k + 1] - moc[k] < 1e-9) continue;
                    var g = Noi(a, b, (moc[k] + moc[k + 1]) / 2);
                    if (dac.Any(p => Trong(p, g))) { Xa(); continue; }
                    dau ??= moc[k]; cuoi = moc[k + 1];
                }
                Xa();
            }
        }
        private static Diem Noi(Diem a, Diem b, double t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
        private static double? Giao(Diem a, Diem b, Diem c, Diem d)
        {
            double rx = b.X - a.X, ry = b.Y - a.Y, sx = d.X - c.X, sy = d.Y - c.Y, m = rx * sy - ry * sx;
            if (Math.Abs(m) < 1e-9) return null;
            double t = ((c.X - a.X) * sy - (c.Y - a.Y) * sx) / m, u = ((c.X - a.X) * ry - (c.Y - a.Y) * rx) / m;
            return t > 0 && t < 1 && u >= 0 && u <= 1 ? t : null;
        }
        private static bool Trong(IReadOnlyList<Diem> p, Diem g)
        {
            bool kq = false;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
                if (p[i].Y > g.Y != p[j].Y > g.Y && g.X < (p[j].X - p[i].X) * (g.Y - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X) kq = !kq;
            return kq;
        }
    }
}
