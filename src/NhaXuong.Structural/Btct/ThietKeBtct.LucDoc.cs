using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Lực dọc nhà (phương X) xuống chân cột: gió đầu hồi qua cột hồi, qua mái và giằng cột; lực hãm dọc của cầu trục.</summary>
    public sealed partial class ThietKeBtct
    {
        /// <summary>Lực tiêu chuẩn tại một chân cột: ngang Q (kN), dọc trục ±N do giằng cột (kN), mô men M tại mặt móng của khung dọc không có giằng (kNm).</summary>
        private struct LucChan { public double Q, N, M; }

        private sealed class LucDocCot
        {
            public LucChan Gio;
            /// <summary>Lực hãm dọc theo từng nhịp có cầu trục.</summary>
            public Dictionary<int, LucChan> Ham { get; } = new();
            public string DienGiai = "";
            public double QMax => Gio.Q + Ham.Values.Select(h => h.Q).DefaultIfEmpty(0).Max();
        }

        /// <summary>Lực dọc nhà tại chân cột pt của khung k; null nếu không có.</summary>
        private LucDocCot? LucDocTai(SoDoKhung k, PhanTuTinh pt)
        {
            var kc = M.KetCau; var kn = _ct.KhoiNha; var nt = kc.NhieuTang ? kn.NhieuTang : null;
            double x = k.Khung.X, hNha = kn.CaoDoDinhCot / 1000.0, h1 = nt != null ? nt.CaoTang(1) / 1000.0 : pt.Z1 - pt.Z0;
            var kq = new LucDocCot(); var dg = new List<string>(); var gio = KqTai.Gio;
            if (pt.Loai is not ("Cot" or "CotHoi")) return null;
            // Gió đặt thẳng lên tường hồi: cột gối ở chân và ở mái (hoặc sàn tầng 2), chân nhận qh/2.
            if (gio != null && k.Khung.KhungDau)
            {
                var ys = k.PhanTu.Where(p => p.Loai is "Cot" or "CotHoi" && Math.Abs(p.Z0 - pt.Z0) < 1e-3).Select(p => p.Y0).Distinct().OrderBy(y => y).ToList();
                int i = ys.IndexOf(pt.Y0);
                double b = ((i + 1 < ys.Count ? ys[i + 1] : pt.Y0) - (i > 0 ? ys[i - 1] : pt.Y0)) / 2, c = Math.Abs(gio.CeD90) + Math.Max(Math.Abs(gio.CiAm), Math.Abs(gio.CiDuong));
                double q = gio.WDonVi * c * b * h1 / 2;
                kq.Gio.Q += q;
                dg.Add($"gió lên tường hồi q·h/2 = {Dd.S(gio.WDonVi, "0.###")}·{Dd.S(c, "0.##")}·{Dd.S(b, "0.##")}·{Dd.S(h1, "0.##")}/2 = {Dd.S(q, "0.#")} kN");
            }
            if (pt.Loai == "Cot")
            {
                int soKhoi = M.KheNhiet.Count + 1, soNhip = Math.Max(1, kn.Nhip.Count);
                var hang = new List<double> { 0 }; foreach (double n in kn.Nhip) hang.Add(hang[hang.Count - 1] + n / 1000);
                int iHang = Enumerable.Range(0, hang.Count).OrderBy(i => Math.Abs(hang[i] - pt.Y0)).First();
                bool bien = iHang == 0 || iHang == soNhip;
                // Xưởng nhiều tầng khung BTCT: cột, dầm dọc và sàn đổ liền là khung dọc cứng, lực chia cho mọi cột của hàng, không dồn về khoang giằng.
                var giang = LaBtct && nt != null ? new List<Core.KetCau.ThanhKhongGian>() : kc.GiangCotDs.Where(g => Math.Abs(g.Y0 / 1000 - pt.Y0) < 1).ToList();
                var khoang = giang.Select(g => (g.X0, g.X1)).Distinct().ToList();
                double nk = Math.Max(1, khoang.Count / (double)soKhoi);
                var o = khoang.Where(g => Math.Abs(g.X0 / 1000 - x) < 1 || Math.Abs(g.X1 / 1000 - x) < 1).ToList();
                LucChan Chan(double r, double z)
                {
                    if (khoang.Count > 0) return o.Count == 0 ? default : new LucChan { Q = r / nk, N = r / nk * z / o.Min(g => (g.X1 - g.X0) / 1000) };
                    double v = r / Math.Max(1, Khung.Count / (double)soKhoi);
                    return new LucChan { Q = v, M = v * h1 / 2 };
                }
                string ve = khoang.Count > 0 ? $"giằng cột, {Dd.S(nk, "0.#")} khoang" : "khung dọc, chia đều các cột của hàng";
                if (gio != null)
                {
                    // Một khối: gió đẩy và hút của hai tường hồi cùng xuống một hệ giằng; có khe nhiệt thì mỗi khối chỉ nhận một tường.
                    double d = Math.Abs(gio.CeD90), e = Math.Abs(gio.CeE90), f = gio.LucDocNha * (soKhoi == 1 ? 1 : d / Math.Max(1e-6, d + e));
                    double phan = nt != null ? 1 - h1 / 2 / hNha : 0.5, r = f * phan / soNhip / (bien ? 2 : 1);
                    var t = Chan(r, nt != null ? hNha : pt.Z1 - pt.Z0);
                    kq.Gio.Q += t.Q; kq.Gio.N += t.N; kq.Gio.M += t.M;
                    if (t.Q > 0) dg.Add($"gió dọc nhà về {ve}: hàng cột nhận R = {Dd.S(r, "0.#")} kN, chân cột Q = {Dd.S(t.Q, "0.#")} kN" + (t.N > 0 ? $", N = ±{Dd.S(t.N, "0.#")} kN" : ""));
                }
                foreach (var ct in KqTai.CauTruc.Where(c => c.Nhip == iHang || c.Nhip == iHang + 1))
                {
                    var t = Chan(ct.TDoc, ct.ZHam);
                    if (t.Q <= 0) continue;
                    kq.Ham[ct.Nhip] = t;
                    dg.Add($"hãm dọc cầu trục nhịp {ct.Nhip}: Q = {Dd.S(t.Q, "0.#")} kN" + (t.N > 0 ? $", N = ±{Dd.S(t.N, "0.#")} kN" : ""));
                }
            }
            if (kq.Gio.Q <= 0 && kq.Ham.Count == 0) return null;
            kq.DienGiai = string.Join("; ", dg);
            return kq;
        }

        /// <summary>
        /// Các tổ hợp có lực dọc nhà của một chân cột. Cầu trục hãm dọc và hãm ngang không xảy ra cùng lúc nên bỏ phần hãm ngang khi kể hãm dọc.
        /// </summary>
        private IEnumerable<TaiMong> ToHopDoc(string ma, ToHopTinh th, LucDocCot l, double dz, Func<string, double[]?> phanLuc)
        {
            double qx = 0, n = 0, mx = 0; bool ham = false;
            void Cong(LucChan c, double hs) { qx += hs * c.Q; n += hs * c.N; mx += hs * (c.M + c.Q * dz); }
            foreach (var kv in th.HeSo.Where(x => Math.Abs(x.Value) > 1e-9))
            {
                if (KqTai.TimTruongHop(kv.Key)?.Ten.StartsWith("Gió dọc nhà", StringComparison.Ordinal) == true) Cong(l.Gio, kv.Value);
                foreach (var h in l.Ham)
                    if (kv.Key == $"CT{h.Key}-DT" || kv.Key == $"CT{h.Key}-DP") { Cong(h.Value, kv.Value); ham = true; }
            }
            if (qx <= 1e-6) yield break;
            double ry = 0, rz = 0, rm = 0;
            foreach (var kv in th.HeSo)
            {
                if (ham && kv.Key.StartsWith("CT", StringComparison.Ordinal) && (kv.Key.EndsWith("-HT", StringComparison.Ordinal) || kv.Key.EndsWith("-HP", StringComparison.Ordinal))) continue;
                if (phanLuc(kv.Key) is not { } r) continue;
                ry += kv.Value * r[0]; rz += kv.Value * r[1]; rm += kv.Value * r[2];
            }
            yield return new TaiMong(ma, rz - n, -rm + dz * ry, ry, qx, mx);
            if (n > 1e-6) yield return new TaiMong(ma, rz + n, -rm + dz * ry, ry, qx, mx);
        }
    }
}
