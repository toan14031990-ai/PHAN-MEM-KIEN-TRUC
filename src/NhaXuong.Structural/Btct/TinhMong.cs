using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Một cặp nội lực tại đáy móng: N (kN, nén dương), M (kNm, quanh trục X – trong mặt phẳng khung, đã kể Q × chiều sâu), Q (kN).</summary>
    public sealed record TaiMong(string Ma, double N, double M, double Q);

    /// <summary>Số liệu đầu vào thiết kế một móng (đơn vị kN, m, kPa). Phương L (dài) theo phương Y – mặt phẳng khung; B theo X.</summary>
    public sealed class DauVaoMong
    {
        public string Ma { get; set; } = "";
        public string ViTri { get; set; } = "";
        /// <summary>Cạnh cổ móng theo phương L và B (m).</summary>
        public double CoL { get; set; }
        public double CoB { get; set; }
        /// <summary>Chiều sâu đặt đáy móng tính từ ±0.000 (m).</summary>
        public double D { get; set; } = 1.5;
        public double R { get; set; } = 150;
        public string CanCuR { get; set; } = "";
        public double E0 { get; set; } = 10000;
        public double GammaDat { get; set; } = 18;
        public string CanCuDat { get; set; } = "";
        public double LunGioiHan { get; set; } = 0.08;
        public List<TaiMong> TieuChuan { get; set; } = new();
        public List<TaiMong> TinhToan { get; set; } = new();
        /// <summary>Cưỡng bức dùng móng cọc.</summary>
        public bool DungCoc { get; set; }
        public CocCh? Coc { get; set; }
        /// <summary>Nền nhiều lớp theo khảo sát: lún tính với E0 và ứng suất bản thân của từng lớp. Null: dùng E0, γ chung.</summary>
        public Core.QuyTac.KetQuaNenDat? Nen { get; set; }
        public bool KhungThep { get; set; }
    }

    public sealed class KetQuaMong
    {
        public string Ma { get; set; } = "";
        public bool LaCoc { get; set; }
        public double L, B, H, CoL, CoB, D;
        public double PhiL, SL, PhiB, SB;
        public int NL, NB;
        public double PTb, PMax, PMin, Lun;
        public int SoCoc, CocNL, CocNB;
        public double KhoangCachCoc, PCocMax, PCocMin, RcD;
        public List<(double X, double Y)> ViTriCoc { get; } = new();
        public double TheTich => L * B * H;
        public double KhoiLuongThep;
        /// <summary>Nội lực tính toán lớn nhất tại chân cột (bao tổ hợp): N (kN), |M| (kNm).</summary>
        public double NMax, MMax;
        public ThuyetMinhCk Tm { get; set; } = new();
        public string TenTietDien => LaCoc ? $"Đài {Dd.S(L * 1000, "0")}×{Dd.S(B * 1000, "0")}×{Dd.S(H * 1000, "0")}, {SoCoc} cọc" : $"{Dd.S(L * 1000, "0")}×{Dd.S(B * 1000, "0")}×{Dd.S(H * 1000, "0")}";
        public string TenThep => $"L: Ø{PhiL:0}a{SL:0}; B: Ø{PhiB:0}a{SB:0}";
    }

    /// <summary>Thiết kế móng đơn BTCT trên nền thiên nhiên (TCVN 9362:2026, TCVN 5574:2018) và móng cọc đài thấp (TCVN 10304:2025).</summary>
    public static class TinhMong
    {
        /// <summary>Lọc các cặp (N, |M|) nằm trên bao lồi – đủ cho mọi kiểm tra tuyến tính theo N và M.</summary>
        public static List<TaiMong> BaoLoi(IEnumerable<TaiMong> ds)
        {
            var p = ds.Select(t => t with { M = Math.Abs(t.M) }).GroupBy(t => (Math.Round(t.N, 3), Math.Round(t.M, 3))).Select(g => g.First()).OrderBy(t => t.N).ThenBy(t => t.M).ToList();
            if (p.Count <= 3) return p;
            double Cross(TaiMong o, TaiMong a, TaiMong b) => (a.N - o.N) * (b.M - o.M) - (a.M - o.M) * (b.N - o.N);
            var duoi = new List<TaiMong>(); var tren = new List<TaiMong>();
            foreach (var x in p) { while (duoi.Count >= 2 && Cross(duoi[duoi.Count - 2], duoi[duoi.Count - 1], x) <= 0) duoi.RemoveAt(duoi.Count - 1); duoi.Add(x); }
            for (int i = p.Count - 1; i >= 0; i--) { var x = p[i]; while (tren.Count >= 2 && Cross(tren[tren.Count - 2], tren[tren.Count - 1], x) <= 0) tren.RemoveAt(tren.Count - 1); tren.Add(x); }
            var kq = duoi.Concat(tren).GroupBy(t => t.Ma + t.N + t.M).Select(g => g.First()).ToList();
            // giữ thêm cặp có Q lớn nhất (kiểm tra trượt / cắt)
            var qMax = ds.OrderByDescending(t => Math.Abs(t.Q)).First();
            if (!kq.Any(t => t.Ma == qMax.Ma)) kq.Add(qMax with { M = Math.Abs(qMax.M) });
            return kq;
        }

        /// <summary>Hệ số ứng suất tại điểm góc móng chữ nhật B×L chịu tải đều (lời giải Boussinesq tích phân).</summary>
        public static double KGoc(double b, double l, double z)
        {
            if (z <= 1e-9) return 0.25;
            double m = l / b, n = z / b, s = Math.Sqrt(1 + m * m + n * n);
            return (m * n * (1 + m * m + 2 * n * n) / ((m * m + n * n) * (1 + n * n) * s) + Math.Atan(m / (n * s))) / (2 * Math.PI);
        }

        /// <summary>
        /// Lún tại tâm móng theo phương pháp cộng lún từng lớp (TCVN 9362:2026, 5.6.3, móng sâu dưới 5 m nên bỏ số hạng nén lại).
        /// Vùng chịu nén: σzp ≤ 0,5σbt (đất có E ≤ 7 MPa thì ≤ 0,2σbt) và không nông hơn b/2; giữ thêm mức σz ≤ 0,2σbt của bản 2012, thiên an toàn.
        /// </summary>
        public static (double S, double Ha, List<string[]> Bang) Lun(double l, double b, double d, double ptb, double gamma, double e0, double beta, bool ghi, Core.QuyTac.KetQuaNenDat? nen = null)
        {
            double sgl = Math.Max(0, ptb - (nen?.UngSuatBanThan(d) ?? gamma * d));
            double hi = Math.Max(0.2, Math.Round(0.2 * b, 2));
            double s = 0, z = 0;
            var bang = new List<string[]>();
            if (ghi) bang.Add(new[] { "Lớp", "z (m)", "2z/b", "k0", "σz (kPa)", "σbt (kPa)", "Si (mm)" });
            for (int i = 1; i <= 200; i++)
            {
                double zm = z + hi / 2;
                double k0 = 4 * KGoc(b / 2, l / 2, zm);
                double sz = k0 * sgl, sbt = nen?.UngSuatBanThan(d + zm) ?? gamma * (d + zm);
                double ez = nen?.E0Tai(d + zm) ?? e0;
                if (sz <= 0.2 * sbt && k0 * ptb <= (ez <= 7000 ? 0.2 : 0.5) * sbt && z >= b / 2 - 1e-9) { if (ghi) bang.Add(new[] { "", Dd.S(zm), Dd.S(2 * zm / b), Dd.S(k0, "0.###"), Dd.S(sz, "0.#"), Dd.S(sbt, "0.#"), "dừng: hết vùng chịu nén" }); break; }
                double si = beta * sz * hi / ez;
                s += si;
                if (ghi) bang.Add(new[] { i.ToString(), Dd.S(zm), Dd.S(2 * zm / b), Dd.S(k0, "0.###"), Dd.S(sz, "0.#"), Dd.S(sbt, "0.#"), Dd.S(si * 1000, "0.##") });
                z += hi;
            }
            return (s, z, bang);
        }

        private static (double Phi, double S, double AsCo)? ChonLuoi(double asYcTrenM, IEnumerable<double> dsPhi, IEnumerable<double> dsS, double phiMin)
        {
            (double, double, double)? tot = null; double w = double.MaxValue;
            foreach (var p in dsPhi.Where(x => x >= phiMin))
                foreach (var s in dsS)
                {
                    double a = TinhTietDien.DienTich(p) * 1000 / s;
                    if (a < asYcTrenM) continue;
                    if (a < w - 1e-9) { w = a; tot = (p, s, a); }
                }
            return tot;
        }

        /// <summary>Thiết kế móng đơn: dò L × B × H (bước cấu hình), chọn phương án rẻ nhất đạt mọi điều kiện; trả về null nếu không có.</summary>
        public static KetQuaMong? ThietKeMongDon(DauVaoMong v, BeTong bt, CotThep th, CauHinhBtct ch)
        {
            var tc = BaoLoi(v.TieuChuan); var tt = BaoLoi(v.TinhToan);
            var mc = ch.Mong;
            KetQuaMong? tot = null; double giaTot = double.MaxValue;
            double nMax = tc.Max(t => t.N);
            double aMin = Math.Max(nMax / (v.R - mc.GammaTb * v.D), 0.1);
            for (double b = Math.Max(mc.CanhMin, Math.Ceiling((v.CoB + 0.2) * 10) * 100) / 1000; b <= mc.CanhDonToiDa / 1000 + 1e-9; b += mc.BuocCanh / 1000)
                for (double l = Math.Max(b, (v.CoL + 0.2)); l <= Math.Min(mc.TyLeCanhMax * b, mc.CanhDonToiDa / 1000) + 1e-9; l += mc.BuocCanh / 1000)
                {
                    double lr = Math.Round(l, 2), br = Math.Round(b, 2);
                    if (lr * br < aMin * 0.999) continue;
                    if (lr * br * mc.GammaTb * 0 + lr * br * v.R * mc.HeSoPMax < 0) continue;
                    for (double h = mc.HMin / 1000; h <= mc.HMax / 1000 + 1e-9; h += mc.BuocH / 1000)
                    {
                        var kq = DanhGia(v, lr, br, Math.Round(h, 3), tc, tt, bt, th, ch, false);
                        if (kq == null) continue;
                        double gia = kq.TheTich + ch.GiaThanh.HeSoThepBeTong * kq.KhoiLuongThep / 7850;
                        if (gia < giaTot - 1e-9) { giaTot = gia; tot = kq; }
                        break; // H nhỏ nhất đạt cho L × B này
                    }
                }
            if (tot == null) return null;
            return DanhGia(v, tot.L, tot.B, tot.H, tc, tt, bt, th, ch, true);
        }

        /// <summary>Kiểm tra một phương án móng đơn L × B × H. Không ghi thuyết minh thì trả về null khi có điều kiện không đạt.</summary>
        public static KetQuaMong? DanhGia(DauVaoMong v, double l, double b, double h, List<TaiMong> tc, List<TaiMong> tt, BeTong bt, CotThep th, CauHinhBtct ch, bool ghi)
        {
            var mc = ch.Mong;
            var kq = new KetQuaMong { Ma = v.Ma, L = l, B = b, H = h, CoL = v.CoL, CoB = v.CoB, D = v.D };
            var tm = new ThuyetMinhCk { Ma = v.Ma, Ten = $"Móng đơn {v.Ma}", Nhom = "Móng", ViTri = v.ViTri };
            kq.Tm = tm;
            double f = l * b, w = b * l * l / 6, g = mc.GammaTb * v.D;
            double rbt = bt.Rbt * 1000, rs = th.Rs * 1000;
            if (ghi)
            {
                tm.TieuDe("Số liệu");
                tm.Viet($"Vị trí: {v.ViTri}. Đáy móng sâu D = {Dd.S(v.D)} m so với ±0.000; cổ móng {Dd.S(v.CoL * 1000, "0")} × {Dd.S(v.CoB * 1000, "0")} mm (theo phương L × B).");
                tm.Viet($"Nền: R = {Dd.S(v.R)} kPa ({v.CanCuR}); E0 = {Dd.S(v.E0, "0")} kPa, γ = {Dd.S(v.GammaDat)} kN/m³ ({v.CanCuDat}).");
                tm.Viet($"Vật liệu: bê tông {bt.Cap} (Rb = {Dd.S(bt.Rb)} MPa, Rbt = {Dd.S(bt.Rbt, "0.###")} MPa), thép {th.Mac} (Rs = {Dd.S(th.Rs)} MPa). Lớp bảo vệ {Dd.S(ch.LopBaoVe.Mong, "0")} mm.");
                tm.Viet($"Kích thước chọn: L × B × H = {Dd.S(l * 1000, "0")} × {Dd.S(b * 1000, "0")} × {Dd.S(h * 1000, "0")} mm (L theo phương mặt phẳng khung, chịu mô men).");
                tm.TieuDe("Nội lực tại đáy móng");
                tm.Viet("Giá trị tiêu chuẩn (kiểm tra nền) và tính toán (kiểm tra cường độ móng) lấy từ phản lực chân cột của bộ giải khung (mốc 6), mô men quy về đáy móng: Mđ = M + Q·D. Chỉ giữ các cặp nằm trên bao lồi (N, |M|) – đủ để bao mọi tổ hợp vì các điều kiện tuyến tính theo N và M.");
                var bang = new List<string[]> { new[] { "Loại", "Tổ hợp", "N (kN)", "Mđ (kNm)", "Q (kN)" } };
                bang.AddRange(tc.Select(t => new[] { "tiêu chuẩn", t.Ma, Dd.S(t.N, "0.#"), Dd.S(t.M, "0.#"), Dd.S(t.Q, "0.#") }));
                bang.AddRange(tt.Select(t => new[] { "tính toán", t.Ma, Dd.S(t.N, "0.#"), Dd.S(t.M, "0.#"), Dd.S(t.Q, "0.#") }));
                tm.Bang(bang);
            }
            // 1. áp lực nền
            double ptbMax = double.MinValue, pmaxMax = double.MinValue, pminMin = double.MaxValue; TaiMong? tb1 = null, tb2 = null, tb3 = null;
            foreach (var t in tc)
            {
                double ptb = t.N / f + g, dp = Math.Abs(t.M) / w;
                if (ptb > ptbMax) { ptbMax = ptb; tb1 = t; }
                if (ptb + dp > pmaxMax) { pmaxMax = ptb + dp; tb2 = t; }
                if (ptb - dp < pminMin) { pminMin = ptb - dp; tb3 = t; }
            }
            kq.PTb = ptbMax; kq.PMax = pmaxMax; kq.PMin = pminMin;
            bool ok = ptbMax <= v.R + 1e-9 && pmaxMax <= mc.HeSoPMax * v.R + 1e-9 && (mc.ChoPhepPMinAm || pminMin >= -1e-9);
            if (!ok && !ghi) return null;
            if (ghi)
            {
                tm.TieuDe("1. Kiểm tra áp lực dưới đáy móng (TCVN 9362:2026)");
                tm.CT($"F = L·B = {Dd.S(l)} × {Dd.S(b)} = {Dd.S(f, "0.###")} m²; W = B·L²/6 = {Dd.S(w, "0.###")} m³; γtb·D = {Dd.S(mc.GammaTb)} × {Dd.S(v.D)} = {Dd.S(g)} kPa");
                tm.CT($"ptb = N/F + γtb·D = {Dd.S(tb1!.N, "0.#")}/{Dd.S(f, "0.###")} + {Dd.S(g)} = {Dd.S(ptbMax, "0.#")} kPa ({tb1.Ma}) ≤ R = {Dd.S(v.R)} kPa");
                tm.CT($"pmax = N/F + γtb·D + M/W = {Dd.S(tb2!.N / f + g, "0.#")} + {Dd.S(tb2.M, "0.#")}/{Dd.S(w, "0.###")} = {Dd.S(pmaxMax, "0.#")} kPa ({tb2.Ma}) ≤ 1,2R = {Dd.S(mc.HeSoPMax * v.R)} kPa");
                tm.CT($"pmin = N/F + γtb·D − M/W = {Dd.S(pminMin, "0.#")} kPa ({tb3!.Ma}) ≥ 0");
                tm.Kiem("Áp lực trung bình", "ptb ≤ R", ptbMax, v.R, "kPa", "TCVN 9362:2026 (ptb ≤ R)");
                tm.Kiem("Áp lực mép lớn nhất", "pmax ≤ 1,2R", pmaxMax, mc.HeSoPMax * v.R, "kPa", "TCVN 9362:2026 (pmax ≤ 1,2R)");
                if (!mc.ChoPhepPMinAm) tm.Kiem("Không tách đáy móng", "pmin ≥ 0", pminMin, 0, "kPa", "Yêu cầu của phần mềm: không cho tách đáy móng", true);
            }
            // 2. lún
            var (s, ha, bangLun) = Lun(l, b, v.D, ptbMax, v.GammaDat, v.E0, mc.BetaLun, ghi, v.Nen);
            kq.Lun = s;
            if (s > v.LunGioiHan + 1e-9 && !ghi) return null;
            if (ghi)
            {
                tm.TieuDe("2. Kiểm tra lún (phương pháp cộng lún từng lớp, TCVN 9362:2026 5.6.3)");
                tm.CT($"σgl = ptb − σbt,D = {Dd.S(ptbMax, "0.#")} − {Dd.S(v.Nen?.UngSuatBanThan(v.D) ?? v.GammaDat * v.D, "0.#")} = {Dd.S(Math.Max(0, ptbMax - (v.Nen?.UngSuatBanThan(v.D) ?? v.GammaDat * v.D)), "0.#")} kPa; chia lớp hi = 0,2b = {Dd.S(Math.Max(0.2, Math.Round(0.2 * b, 2)))} m; σz = k0·σgl, k0 theo lời giải Boussinesq tại tâm móng (L/B = {Dd.S(l / b)}); Si = β·σz·hi/E0, β = {Dd.S(mc.BetaLun)}");
                tm.Bang(bangLun);
                tm.CT("Vùng chịu nén lấy tới khi σz ≤ 0,2σbt, đồng thời k0·ptb ≤ 0,5σbt (đất có E ≤ 7 MPa: ≤ 0,2σbt) và sâu ít nhất b/2.");
                tm.CT($"S = ΣSi = {Dd.S(s * 1000, "0.#")} mm (vùng chịu nén Ha = {Dd.S(ha)} m) ≤ Sgh = {Dd.S(v.LunGioiHan * 1000, "0")} mm");
                tm.Kiem("Độ lún", "S ≤ Sgh", s * 1000, v.LunGioiHan * 1000, "mm", "Sgh theo TCVN 9362:2012 (biến dạng giới hạn của nền)");
            }
            // 3. chọc thủng
            double a = ch.LopBaoVe.Mong / 1000;
            double dGia = 0.014;
            double h0 = h - a - dGia / 2;
            double lc = v.CoL + h0, bcp = v.CoB + h0;
            double heSoCt = 0; TaiMong? tCt = null; double fCt = 0, mCt = 0, fbu = 0, mbu = 0;
            bool coCt = v.CoL + 2 * h0 < l && v.CoB + 2 * h0 < b;
            if (coCt)
            {
                double u = 2 * (lc + bcp);
                fbu = rbt * u * h0;
                double wb = lc * lc / 3 + lc * bcp;
                mbu = rbt * wb * h0;
                foreach (var t in tt)
                {
                    double fct = t.N - t.N / f * (v.CoL + 2 * h0) * (v.CoB + 2 * h0);
                    double r1 = fct / fbu, r2 = Math.Min(Math.Abs(t.M) / mbu, r1);
                    if (r1 + r2 > heSoCt) { heSoCt = r1 + r2; tCt = t; fCt = fct; mCt = Math.Abs(t.M); }
                }
            }
            if (heSoCt > 1 + 1e-9 && !ghi) return null;
            if (ghi)
            {
                tm.TieuDe("3. Kiểm tra chọc thủng (TCVN 5574:2018 8.1.6.3)");
                tm.CT($"h0 = H − a − d/2 = {Dd.S(h * 1000, "0")} − {Dd.S(a * 1000, "0")} − 7 = {Dd.S(h0 * 1000, "0")} mm");
                if (!coCt) tm.Viet("Tháp chọc thủng (góc 45° từ mép cổ móng) phủ ra ngoài đáy móng: không xảy ra chọc thủng.");
                else
                {
                    tm.CT($"Chu vi tính toán (cách mép cổ h0/2): u = 2·({Dd.S(lc, "0.###")} + {Dd.S(bcp, "0.###")}) = {Dd.S(2 * (lc + bcp), "0.###")} m; Fb,ult = Rbt·u·h0 = {Dd.S(rbt, "0")} × {Dd.S(2 * (lc + bcp), "0.###")} × {Dd.S(h0, "0.###")} = {Dd.S(fbu, "0.#")} kN");
                    tm.CT($"Wb = Lx²/3 + Lx·Ly = {Dd.S(lc * lc / 3 + lc * bcp, "0.####")} m²; Mb,ult = Rbt·Wb·h0 = {Dd.S(mbu, "0.#")} kNm");
                    tm.CT($"F = N − (N/F)·(ac + 2h0)(bc + 2h0) = {Dd.S(fCt, "0.#")} kN; M = {Dd.S(mCt, "0.#")} kNm ({tCt!.Ma}); lấy M/Mb,ult ≤ F/Fb,ult");
                    tm.CT($"F/Fb,ult + M/Mb,ult = {Dd.S(fCt / fbu, "0.###")} + {Dd.S(Math.Min(mCt / mbu, fCt / fbu), "0.###")} = {Dd.S(heSoCt, "0.###")} ≤ 1");
                    tm.Kiem("Chọc thủng", "F/Fb,ult + M/Mb,ult ≤ 1", heSoCt, 1, "", "TCVN 5574:2018 (8.96), (8.97)");
                }
            }
            // 4. cắt theo tiết diện nghiêng (bản móng không cốt đai)
            double lCan = (l - v.CoL) / 2, bCan = (b - v.CoB) / 2;
            double heSoCat = 0; string dgCat = "";
            foreach (var t in tt)
            {
                double pmax = t.N / f + Math.Abs(t.M) / w, pmin = t.N / f - Math.Abs(t.M) / w;
                for (int i = 0; i <= 20; i++)
                {
                    double c = h0 + 2 * h0 * i / 20.0;
                    if (c >= lCan) break;
                    double x0 = l - (lCan - c); // phần ngoài tiết diện: từ x0 đến l (x đo từ mép pmin)
                    double p0 = pmin + (pmax - pmin) * x0 / l;
                    double q = (p0 + pmax) / 2 * (lCan - c) * b;
                    double qb = Math.Max(0.5 * rbt * b * h0, Math.Min(2.5 * rbt * b * h0, 1.5 * rbt * b * h0 * h0 / c));
                    if (q / qb > heSoCat) { heSoCat = q / qb; dgCat = $"{t.Ma}: c = {Dd.S(c * 1000, "0")} mm, Q = {Dd.S(q, "0.#")} kN, Qb = 1,5·Rbt·B·h0²/c = {Dd.S(qb, "0.#")} kN"; }
                }
            }
            if (heSoCat > 1 + 1e-9 && !ghi) return null;
            if (ghi)
            {
                tm.TieuDe("4. Kiểm tra cắt theo tiết diện nghiêng (bản móng không đặt cốt đai, TCVN 5574:2018 8.1.3.3.4)");
                if (heSoCat == 0) tm.Viet("Công xôn móng ngắn hơn h0: không cần kiểm tra.");
                else { tm.CT(dgCat); tm.Kiem("Cắt (không cốt đai)", "Q ≤ Qb", heSoCat, 1, "", "TCVN 5574:2018 (8.57)"); }
            }
            // 5. cốt thép
            double mI = 0, mII = 0; string tI = "", tII = "";
            foreach (var t in tt)
            {
                double pmax = t.N / f + Math.Abs(t.M) / w, pmin = t.N / f - Math.Abs(t.M) / w;
                double p1 = pmin + (pmax - pmin) * (l - lCan) / l;
                double m1 = b * lCan * lCan * (2 * pmax + p1) / 6;
                double m2 = l * bCan * bCan * (t.N / f) / 2;
                if (m1 > mI) { mI = m1; tI = $"{t.Ma}: pmax = {Dd.S(pmax, "0.#")}, p1 = {Dd.S(p1, "0.#")} kPa"; }
                if (m2 > mII) { mII = m2; tII = $"{t.Ma}: ptb = {Dd.S(t.N / f, "0.#")} kPa"; }
            }
            double h0I = h0, h0II = h0 - dGia;
            double asI = mI / (0.9 * rs * h0I), asII = mII / (0.9 * rs * h0II);
            double asMinI = mc.MuMin * b * h0I, asMinII = mc.MuMin * l * h0II;
            var cI = ChonLuoi(Math.Max(asI, asMinI) * 1e6 / b, ch.DuongKinh.Mong, ch.DuongKinh.BuocMong, 12);
            var cII = ChonLuoi(Math.Max(asII, asMinII) * 1e6 / l, ch.DuongKinh.Mong, ch.DuongKinh.BuocMong, 12);
            if ((cI == null || cII == null) && !ghi) return null;
            if (cI != null) { kq.PhiL = cI.Value.Phi; kq.SL = cI.Value.S; kq.NL = (int)Math.Floor((b - 2 * a) * 1000 / cI.Value.S) + 1; }
            if (cII != null) { kq.PhiB = cII.Value.Phi; kq.SB = cII.Value.S; kq.NB = (int)Math.Floor((l - 2 * a) * 1000 / cII.Value.S) + 1; }
            kq.KhoiLuongThep = (kq.NL * TinhTietDien.KgM(kq.PhiL) * (l - 2 * a) + kq.NB * TinhTietDien.KgM(kq.PhiB) * (b - 2 * a));
            if (ghi)
            {
                tm.TieuDe("5. Tính cốt thép bản móng");
                tm.CT($"Phương L (mô men tại mép cổ móng, công xôn l = (L − ac)/2 = {Dd.S(lCan * 1000, "0")} mm): MI = B·l²·(2pmax + p1)/6 = {Dd.S(mI, "0.#")} kNm ({tI})");
                tm.CT($"As,I = MI/(0,9·Rs·h0) = {Dd.S(mI, "0.#")}/(0,9 × {Dd.S(rs, "0")} × {Dd.S(h0I, "0.###")}) = {Dd.S(asI * 1e6, "0")} mm² (μmin → {Dd.S(asMinI * 1e6, "0")} mm²) → chọn Ø{kq.PhiL:0}a{kq.SL:0} ({kq.NL} thanh, {Dd.S((cI?.AsCo ?? 0) * b, "0")} mm²)");
                tm.CT($"Phương B (công xôn l' = (B − bc)/2 = {Dd.S(bCan * 1000, "0")} mm): MII = L·l'²·ptb/2 = {Dd.S(mII, "0.#")} kNm ({tII}); h0 = {Dd.S(h0II * 1000, "0")} mm");
                tm.CT($"As,II = {Dd.S(asII * 1e6, "0")} mm² (μmin → {Dd.S(asMinII * 1e6, "0")} mm²) → chọn Ø{kq.PhiB:0}a{kq.SB:0} ({kq.NB} thanh, {Dd.S((cII?.AsCo ?? 0) * l, "0")} mm²)");
                tm.Kiem("Cốt thép phương L", "As,yc ≤ As,chọn", Math.Max(asI, asMinI) * 1e6, (cI?.AsCo ?? 0) * b, "mm²", "TCVN 5574:2018 8.1.2.2");
                tm.Kiem("Cốt thép phương B", "As,yc ≤ As,chọn", Math.Max(asII, asMinII) * 1e6, (cII?.AsCo ?? 0) * l, "mm²", "TCVN 5574:2018 8.1.2.2");
                tm.TieuDe("Kết luận");
                tm.Viet($"Móng {v.Ma}: {kq.TenTietDien} mm, lưới thép đáy {kq.TenThep}, bê tông {bt.Cap}, thép {th.Mac}. Hệ số sử dụng lớn nhất {Dd.S(tm.HeSoMax, "0.00")} – {tm.KetLuan}.");
            }
            tm.TietDien = kq.TenTietDien; tm.CotThep = kq.TenThep;
            return kq;
        }

        /// <summary>Thiết kế móng cọc đài thấp: số cọc, bố trí lưới chữ nhật, chiều cao đài theo chọc thủng, thép đài.</summary>
        public static KetQuaMong? ThietKeMongCoc(DauVaoMong v, CocCh coc, BeTong bt, CotThep th, CauHinhBtct ch)
        {
            var tt = BaoLoi(v.TinhToan);
            double d = coc.Canh / 1000, sC = coc.KhoangCachMin * d, e = coc.TamCocDenMepDai * d;
            var btCoc = ch.LayBeTong(coc.CapBeTong); var thCoc = ch.LayThep(coc.Thep);
            double pvl = coc.Tron ? CocLyTam.SucChiuNen(coc.Canh) : (btCoc.Rb * d * d * 1e6 + thCoc.Rsc * coc.SoThanh * TinhTietDien.DienTich(coc.Phi)) / 1000;
            double rcd = Math.Min(coc.SucChiuTai, pvl);
            double rtd = Math.Min(coc.TyLeSucKhangNho * coc.SucChiuTai, coc.Tron ? CocLyTam.SucChiuKeo(coc.Canh) : thCoc.Rs * coc.SoThanh * TinhTietDien.DienTich(coc.Phi) / 1000);
            double nMax = tt.Max(t => t.N);
            var luoi = new[] { (2, 1), (2, 2), (3, 2), (3, 3), (4, 3), (4, 4), (5, 4), (5, 5) };
            foreach (var (nl, nb) in luoi)
            {
                int n = nl * nb;
                if (n < coc.HeSoTangN * nMax / rcd) continue;
                double l = (nl - 1) * sC + 2 * e, b = Math.Max((nb - 1) * sC + 2 * e, v.CoB + 2 * 0.2);
                l = Math.Max(l, v.CoL + 0.4);
                l = Math.Ceiling(l * 10 - 1e-9) / 10; b = Math.Ceiling(b * 10 - 1e-9) / 10;
                for (double h = coc.HDaiMin / 1000; h <= 2.0 + 1e-9; h += 0.05)
                {
                    var kq = DanhGiaCoc(v, coc, l, b, Math.Round(h, 3), nl, nb, sC, rcd, rtd, pvl, tt, bt, th, ch, false);
                    if (kq == null) continue;
                    return DanhGiaCoc(v, coc, l, b, Math.Round(h, 3), nl, nb, sC, rcd, rtd, pvl, tt, bt, th, ch, true);
                }
            }
            return null;
        }

        private static KetQuaMong? DanhGiaCoc(DauVaoMong v, CocCh coc, double l, double b, double h, int nl, int nb, double sC, double rcd, double rtd, double pvl, List<TaiMong> tt, BeTong bt, CotThep th, CauHinhBtct ch, bool ghi)
        {
            var kq = new KetQuaMong { Ma = v.Ma, LaCoc = true, L = l, B = b, H = h, CoL = v.CoL, CoB = v.CoB, D = v.D, SoCoc = nl * nb, CocNL = nl, CocNB = nb, KhoangCachCoc = sC, RcD = rcd };
            var tm = new ThuyetMinhCk { Ma = v.Ma, Ten = $"Móng cọc {v.Ma}", Nhom = "Móng", ViTri = v.ViTri };
            kq.Tm = tm;
            for (int i = 0; i < nl; i++) for (int j = 0; j < nb; j++) kq.ViTriCoc.Add(((j - (nb - 1) / 2.0) * sC, (i - (nl - 1) / 2.0) * sC));
            double sy2 = kq.ViTriCoc.Sum(p => p.Y * p.Y), ymax = kq.ViTriCoc.Max(p => Math.Abs(p.Y));
            double gDai = 1.1 * ch.Mong.GammaTb * l * b * v.D;
            double pmax = double.MinValue, pmin = double.MaxValue; TaiMong? t1 = null, t2 = null;
            foreach (var t in tt)
            {
                double p0 = (t.N + gDai) / kq.SoCoc, dp = sy2 > 0 ? Math.Abs(t.M) * ymax / sy2 : 0;
                if (p0 + dp > pmax) { pmax = p0 + dp; t1 = t; }
                if (p0 - dp < pmin) { pmin = p0 - dp; t2 = t; }
            }
            kq.PCocMax = pmax; kq.PCocMin = pmin;
            if ((pmax > rcd + 1e-9 || pmin < -rtd - 1e-9) && !ghi) return null;
            double a = ch.LopBaoVe.Mong / 1000 + 0.1; // đầu cọc ngàm 100 mm vào đài
            double h0 = h - a, rbt = bt.Rbt * 1000, rs = th.Rs * 1000, d = coc.Canh / 1000;
            if (ghi)
            {
                tm.TieuDe("Số liệu");
                tm.Viet($"Vị trí: {v.ViTri}. {(coc.Tron ? $"Cọc ly tâm PHC loại A D{coc.Canh:0}, thành dày {CocLyTam.Chon(coc.Canh).Day:0} mm, bê tông {CocLyTam.SigmaCu:0} MPa (mẫu trụ), dài {Dd.S(coc.ChieuDai / 1000)} m" : $"Cọc BTCT {coc.Canh:0}×{coc.Canh:0} dài {Dd.S(coc.ChieuDai / 1000)} m, bê tông {coc.CapBeTong}, {coc.SoThanh}Ø{coc.Phi:0} {coc.Thep}")}.");
                tm.CT($"Sức chịu tải theo vật liệu: Pvl = {(coc.Tron ? $"(σcu/{Dd.S(CocLyTam.HeSoAnToan)} − σce/4)·A0 (TCVN 7888:2014, phụ lục B)" : "Rb·Ab + Rsc·As")} = {Dd.S(pvl, "0")} kN; sức chịu tải thiết kế theo đất nền Rc,d = {Dd.S(coc.SucChiuTai, "0")} kN ({coc.Nguon}) → [P] = min = {Dd.S(rcd, "0")} kN");
                tm.Viet($"Đài {Dd.S(l * 1000, "0")} × {Dd.S(b * 1000, "0")} × {Dd.S(h * 1000, "0")} mm, đáy đài sâu {Dd.S(v.D)} m; {kq.SoCoc} cọc ({nl} × {nb}), khoảng cách {Dd.S(sC * 1000, "0")} mm = {Dd.S(coc.KhoangCachMin)}d, tim cọc cách mép đài {Dd.S(coc.TamCocDenMepDai)}d.");
                tm.TieuDe("1. Tải trọng lên cọc (TCVN 10304:2025)");
                tm.CT($"Số cọc theo lực dọc n ≥ {Dd.S(coc.HeSoTangN)}·Nmax/[P] = {Dd.S(coc.HeSoTangN)} × {Dd.S(tt.Max(x => x.N), "0.#")}/{Dd.S(rcd, "0")} = {Dd.S(coc.HeSoTangN * tt.Max(x => x.N) / rcd)} → chọn {kq.SoCoc}");
                tm.CT($"Pi = (N + Gđ)/n ± M·yi/Σy², Gđ = 1,1 × γtb × L × B × D = {Dd.S(gDai, "0.#")} kN, Σy² = {Dd.S(sy2, "0.###")} m², ymax = {Dd.S(ymax, "0.###")} m");
                tm.CT($"Pmax = {Dd.S(pmax, "0.#")} kN ({t1!.Ma}) ≤ [P] = {Dd.S(rcd, "0")} kN; Pmin = {Dd.S(pmin, "0.#")} kN ({t2!.Ma}) ≥ −Rt,d = −{Dd.S(rtd, "0.#")} kN (Rt,d = min({Dd.S(coc.TyLeSucKhangNho)}·Rc,d; {(coc.Tron ? "σce·A0" : "Rs·As cọc")}){(pmin < 0 ? " – cọc chịu nhổ: nối thép cọc vào đài đủ neo" : "")}");
                tm.Kiem("Tải lớn nhất lên cọc", "Pmax ≤ [P]", pmax, rcd, "kN", "TCVN 10304:2025 7.1.6.1");
                tm.Kiem("Lực nhổ cọc", "Pmin ≥ −Rt,d", pmin, -rtd, "kN", "TCVN 10304:2025 7.1.6.1; Rt,d giả định theo cấu hình (tyLeSucKhangNho)", true);
            }
            // chọc thủng do cổ cột: cọc nằm ngoài tháp 45°
            double heSoCt = 0; double fct = 0; TaiMong? tCt = null;
            double u = 2 * (v.CoL + h0 + v.CoB + h0), fbu = rbt * u * h0;
            foreach (var t in tt)
            {
                double p0 = t.N / kq.SoCoc;
                double f = kq.ViTriCoc.Where(p => Math.Abs(p.Y) + d / 2 > v.CoL / 2 + h0 || Math.Abs(p.X) + d / 2 > v.CoB / 2 + h0)
                    .Sum(p => p0 + (sy2 > 0 ? Math.Abs(t.M) * Math.Abs(p.Y) / sy2 : 0));
                if (f / fbu > heSoCt) { heSoCt = f / fbu; fct = f; tCt = t; }
            }
            if (heSoCt > 1 + 1e-9 && !ghi) return null;
            if (ghi)
            {
                tm.TieuDe("2. Chọc thủng đài do cột (TCVN 5574:2018 8.1.6.3)");
                tm.CT($"h0 = H − 50 − 100 (đầu cọc ngàm) = {Dd.S(h0 * 1000, "0")} mm; u = {Dd.S(u, "0.###")} m; Fb,ult = Rbt·u·h0 = {Dd.S(fbu, "0.#")} kN");
                tm.CT($"Lực chọc thủng = tổng phản lực các cọc nằm ngoài tháp 45°: F = {Dd.S(fct, "0.#")} kN{(tCt != null ? $" ({tCt.Ma})" : "")}");
                tm.Kiem("Chọc thủng đài", "F ≤ Fb,ult", fct, fbu, "kN", "TCVN 5574:2018 (8.88)");
            }
            // thép đài
            double mI = 0, mII = 0;
            foreach (var t in tt)
            {
                double p0 = t.N / kq.SoCoc;
                mI = Math.Max(mI, kq.ViTriCoc.Where(p => p.Y > v.CoL / 2).Sum(p => (p0 + (sy2 > 0 ? Math.Abs(t.M) * p.Y / sy2 : 0)) * (p.Y - v.CoL / 2)));
                mII = Math.Max(mII, kq.ViTriCoc.Where(p => p.X > v.CoB / 2).Sum(p => (p0 + (sy2 > 0 ? Math.Abs(t.M) * Math.Abs(p.Y) / sy2 : 0)) * (p.X - v.CoB / 2)));
            }
            double asI = mI / (0.9 * rs * h0), asII = mII / (0.9 * rs * (h0 - 0.016));
            var cI = ChonLuoi(Math.Max(asI, ch.Mong.MuMin * b * h0) * 1e6 / b, ch.DuongKinh.Mong, ch.DuongKinh.BuocMong, 12);
            var cII = ChonLuoi(Math.Max(asII, ch.Mong.MuMin * l * h0) * 1e6 / l, ch.DuongKinh.Mong, ch.DuongKinh.BuocMong, 12);
            if ((cI == null || cII == null) && !ghi) return null;
            if (cI != null) { kq.PhiL = cI.Value.Phi; kq.SL = cI.Value.S; kq.NL = (int)Math.Floor((b - 0.1) * 1000 / cI.Value.S) + 1; }
            if (cII != null) { kq.PhiB = cII.Value.Phi; kq.SB = cII.Value.S; kq.NB = (int)Math.Floor((l - 0.1) * 1000 / cII.Value.S) + 1; }
            kq.KhoiLuongThep = kq.NL * TinhTietDien.KgM(kq.PhiL) * l + kq.NB * TinhTietDien.KgM(kq.PhiB) * b;
            if (ghi)
            {
                tm.TieuDe("3. Cốt thép đài");
                tm.CT($"MI = Σ Pi·(yi − ac/2) = {Dd.S(mI, "0.#")} kNm → As = MI/(0,9·Rs·h0) = {Dd.S(asI * 1e6, "0")} mm² → Ø{kq.PhiL:0}a{kq.SL:0}");
                tm.CT($"MII = Σ Pi·(xi − bc/2) = {Dd.S(mII, "0.#")} kNm → As = {Dd.S(asII * 1e6, "0")} mm² → Ø{kq.PhiB:0}a{kq.SB:0}");
                tm.Kiem("Cốt thép đài phương L", "As,yc ≤ As,chọn", Math.Max(asI, ch.Mong.MuMin * b * h0) * 1e6, (cI?.AsCo ?? 0) * b, "mm²", "TCVN 5574:2018 8.1.2.2");
                tm.Kiem("Cốt thép đài phương B", "As,yc ≤ As,chọn", Math.Max(asII, ch.Mong.MuMin * l * h0) * 1e6, (cII?.AsCo ?? 0) * l, "mm²", "TCVN 5574:2018 8.1.2.2");
                tm.CB("Lún móng cọc (khối móng quy ước) chưa kiểm tra – kỹ sư bổ sung theo TCVN 10304:2025.");
                tm.TieuDe("Kết luận");
                tm.Viet($"Móng {v.Ma}: {kq.TenTietDien}, thép đài {kq.TenThep}. Hệ số sử dụng lớn nhất {Dd.S(tm.HeSoMax, "0.00")} – {tm.KetLuan}.");
            }
            tm.TietDien = kq.TenTietDien; tm.CotThep = kq.TenThep;
            return kq;
        }
    }
}
