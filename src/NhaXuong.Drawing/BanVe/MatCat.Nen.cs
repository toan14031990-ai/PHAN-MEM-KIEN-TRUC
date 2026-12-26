using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Nền bị cắt theo bản vẽ mẫu: bản bê tông liền ra tới mép ngoài tường bao, chạy qua đầu cổ móng, tường xây đứng trên bản, dưới là các lớp cấu tạo nền dừng ở cạnh cổ móng, dưới cùng là đất.</summary>
    public sealed partial class MatCat
    {
        /// <summary>Cao độ đáy phần đất và cổ móng vẽ trên mặt cắt.</summary>
        private const double DayDatVe = -SauMong + 300;

        internal static MauToMau MauNen(VatLieuNen v) => v switch
        {
            VatLieuNen.BeTong => MauToMau.BeTong, VatLieuNen.Cat => MauToMau.Cat, VatLieuNen.Dat => MauToMau.Dat, _ => MauToMau.BeTongLot,
        };

        private void VeNen(double uNgoaiTrai, double uNgoaiPhai, double ext)
        {
            var lop = LopNen.Doc(Mai.LopNen).Where(l => l.Day > 0).ToList();
            if (lop.Count == 0) lop.Add(new LopNen("", VatLieuNen.BeTong, Q.DayBeTongNen));
            double dayBan = lop[0].Day;
            var co = CoMongCat(-dayBan);
            double k = MauVatLieu.TongThe(_sIn);

            // Vùng có nền trong nhà: xưởng, và khối văn phòng ngoài xưởng nếu bị cắt.
            var nen = new List<(double A, double B, double Z)> { (uNgoaiTrai, uNgoaiPhai, 0) };
            if (VpNgoai != null && VanPhongCat is (double s0, double s1))
            {
                double a = Math.Min(US(s0), US(s1)), b = Math.Max(US(s0), US(s1));
                if (b > uNgoaiPhai + 1) nen.Add((Math.Max(a, uNgoaiPhai), b, CotTang(1)));
                else if (a < uNgoaiTrai - 1) nen.Add((a, Math.Min(b, uNgoaiTrai), CotTang(1)));
            }

            foreach (var (a, b, z) in nen)
            {
                if (b - a < 1) continue;
                double tren = z;
                for (int i = 0; i < lop.Count && tren > DayDatVe + 1; i++)
                {
                    double duoi = Math.Max(DayDatVe, tren - lop[i].Day);
                    foreach (var (ca, cb) in i == 0 ? new List<(double, double)> { (a, b) } : TruCoMong(a, b, co))
                    {
                        var v = DaGiac.TuHop(new Hop(ca, duoi, cb, tren));
                        if (i == 0) DaTuyen("KT-MC-BTCT", v, true);
                        else Duong("KT-MC-MANH", P(ca, duoi), P(cb, duoi));
                        ToVung("KT-MC-HATCH", v, Array.Empty<Hop>(), MauNen(lop[i].VatLieu), k);
                    }
                    tren = duoi;
                }
                foreach (var (ca, cb) in TruCoMong(a, b, co)) ToDat(ca, cb, tren);
            }

            // Ngoài nhà: đất tới mặt sân.
            double u = U0 - ext;
            foreach (var (a, b, _) in nen.OrderBy(n => n.A).Append((A: U1 + ext, B: U1 + ext, Z: 0)))
            {
                foreach (var (ca, cb) in TruCoMong(u, a, co)) ToDat(ca, cb, San);
                u = Math.Max(u, b);
            }
            foreach (var (a, b) in new[] { (U0 - ext, uNgoaiTrai - 1), (uNgoaiPhai + 1, U1 + ext) })
            {
                double tu = a;
                foreach (var n in nen.Skip(1).Where(n => n.A < b && n.B > a)) { if (n.A > tu + 1) Duong("KT-DAT", P(tu, San), P(n.A, San)); tu = n.B; }
                if (b > tu + 1) Duong("KT-DAT", P(tu, San), P(b, San));
            }

            // Cổ móng bê tông, ngắt nét ở đáy.
            foreach (var c in co)
            {
                BeTongCat(DaGiac.TuHop(new Hop(c.A, DayDatVe, c.B, c.ZTren)));
                if (c.ZTren < -dayBan - 1 && !Mai.KetCau.LaThep) BeTongCat(DaGiac.TuHop(new Hop(c.CotA, c.ZTren, c.CotB, -dayBan)));
                double g = (c.A + c.B) / 2;
                DaTuyen("KT-MC-THAY", new[] { P(c.A - 150, DayDatVe), P(g - 60, DayDatVe), P(g - 20, DayDatVe + 110), P(g + 20, DayDatVe - 110), P(g + 60, DayDatVe), P(c.B + 150, DayDatVe) }, false);
            }
        }

        private void ToDat(double a, double b, double zTren) =>
            ToVung("KT-MC-HATCH", DaGiac.TuHop(new Hop(a, DayDatVe, b, zTren)), Array.Empty<Hop>(), MauToMau.Dat, MauVatLieu.TongThe(_sIn));

        /// <summary>Cổ móng tại các trục và các cột nhìn thấy: bề rộng theo móng của cột nhìn thấy (đủ chứa bản đế), mặt trên không cao hơn đáy bản nền.</summary>
        private List<(double A, double B, double ZTren, double CotA, double CotB)> CoMongCat(double zDayBan)
        {
            var kq = new List<(double A, double B, double ZTren, double CotA, double CotB)>();
            var kc = _m.KetCau;
            double them = (Mai.KetCau.LaThep ? _m.QuyTacKetCau.Mong.CoMongThemThep : _m.QuyTacKetCau.Mong.CoMongThemBtct) / 2;
            // Trục chính, và cột nằm giữa các trục (cột sườn tường đầu hồi).
            var tims = (_ngang ? Luoi.TrucDocChinh : Luoi.TrucNgangChinh).Select(t => US(t.ToaDo)).ToList();
            foreach (var q in _cot) { double tim = US((q.SA + q.SB) / 2); if (!tims.Any(t => Math.Abs(t - tim) < 700)) tims.Add(tim); }
            foreach (var u in tims)
            {
                double a = u - 250, b = u + 250, ca = double.MaxValue, cb = double.MinValue;
                var cot = _cot.Select(q => (q, A: Math.Min(US(q.SA), US(q.SB)), B: Math.Max(US(q.SA), US(q.SB)))).Where(q => Math.Abs((q.A + q.B) / 2 - u) < 700).ToList();
                foreach (var (q, qa, qb) in cot)
                {
                    double tim = (qa + qb) / 2, nua = (qb - qa) / 2;
                    if (q.De is { } de) nua = Math.Max(nua, (_ngang ? de.BanDeY : de.BanDeX) / 2);
                    ca = Math.Min(ca, tim - nua - them); cb = Math.Max(cb, tim + nua + them);
                }
                double cotA = a, cotB = b;
                if (cot.Count > 0) { (a, b) = (ca, cb); cotA = cot.Min(q => q.A); cotB = cot.Max(q => q.B); }
                double z = Math.Min(zDayBan, kc.ZMatMong);
                int j = kq.FindIndex(q => q.A < b && q.B > a); // hai trục sát nhau (khe nhiệt) chung một cổ móng
                if (j >= 0) kq[j] = (Math.Min(kq[j].A, a), Math.Max(kq[j].B, b), z, Math.Min(kq[j].CotA, cotA), Math.Max(kq[j].CotB, cotB));
                else kq.Add((a, b, z, cotA, cotB));
            }
            return kq;
        }

        private static List<(double A, double B)> TruCoMong(double a, double b, List<(double A, double B, double ZTren, double CotA, double CotB)> co)
        {
            var kq = new List<(double, double)>();
            foreach (var c in co.Where(c => c.B > a && c.A < b).OrderBy(c => c.A)) { if (c.A > a + 1) kq.Add((a, c.A)); a = Math.Max(a, c.B); }
            if (b > a + 1) kq.Add((a, b));
            return kq;
        }
    }
}
