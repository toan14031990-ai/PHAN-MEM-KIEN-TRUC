using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Một đường dầm (một hay nhiều phần tử nối tiếp) trên một khung: điểm tính, bao nội lực TTGH I, mô men tiêu chuẩn từng tổ hợp và phần dài hạn.</summary>
    internal sealed class DuongDam
    {
        public string Khung = "", Ten = "";
        public List<double> S = new(), Y = new(), MMax = new(), MMin = new(), V = new(), ML = new();
        public List<string> ToHopMax = new(), ToHopMin = new();
        /// <summary>Mô men tiêu chuẩn theo các tổ hợp tiêu chuẩn đã lọc: [tổ hợp][điểm].</summary>
        public List<double[]> MTc = new();
        public List<string> TenTc = new();
        public List<double> Goi = new();
        public double NMax;
    }

    internal sealed class ThepDamKq
    {
        public double B, H, H0Duoi, H0Tren, MDuong, MAm, VMax;
        public NhomThanh Duoi = NhomThanh.Rong, Tren = NhomThanh.Rong;
        public KetQuaUon UonDuoi = null!, UonTren = null!;
        public double MghDuoi, MghTren, AsMinDuoi;
        public CotDai Dai = null!; public KetQuaCat Cat = null!;
        public KetQuaNut? NutDuoi, NutTren; public string ViTriNutDuoi = "", ViTriNutTren = "";
        public double DoVong, DoVongGh, NhipVong; public string ViTriVong = "";
        public double Gia, TyLeNut, TyLeVong, HeSoTang = 1;
        public double MuDuoi => Duoi.As / (B * H0Duoi);
    }

    public sealed partial class ThietKeBtct
    {
        internal readonly List<DuongDam> DuongDamPhu = new();

        private List<DuongDam> LayDuongDam(string nhom)
        {
            var kq = new List<DuongDam>();
            foreach (var (ten, k, _, p) in Khung)
            {
                if (p == null) continue;
                var pts = k.PhanTu.Where(x => ThuocNhom(nhom, k, x)).OrderBy(x => Math.Min(x.Y0, x.Y1)).ToList();
                if (pts.Count == 0) continue;
                // nhóm thành chuỗi liên tục
                var chuoi = new List<List<PhanTuTinh>>();
                foreach (var pt in pts)
                {
                    var cuoi = chuoi.Count > 0 ? chuoi[chuoi.Count - 1] : null;
                    if (cuoi != null && Math.Abs(cuoi[cuoi.Count - 1].Y1 - pt.Y0) < 0.01 && Math.Abs(cuoi[cuoi.Count - 1].Z1 - pt.Z0) < 0.05) cuoi.Add(pt);
                    else chuoi.Add(new List<PhanTuTinh> { pt });
                }
                foreach (var ch in chuoi) kq.Add(TaoDuongDam(ten, k, p, ch));
            }
            if (nhom == "DamVanPhong") kq.AddRange(DuongDamPhu);
            if (nhom == "DamPhuSan") kq.AddRange(_duongDamPhuXuong);
            return kq;
        }

        internal DuongDam TaoDuongDam(string ten, SoDoKhung k, PhanTichNoiLuc p, List<PhanTuTinh> ch)
        {
            var d = new DuongDam { Khung = ten, Ten = string.Join("+", ch.Select(x => x.Ma)) };
            var idx = new List<int>();
            foreach (var pt in ch)
                for (int i = 0; i < p.Diem.Count; i++) if (p.Diem[i].PhanTu == pt.Ma) idx.Add(i);
            var maCase = p.Giai.KetQua.Select(x => x.Ma).ToList();
            var ttIdx = maCase.Select((m, c) => (m, c)).Where(x => CaseTT.Contains(x.m)).Select(x => x.c).ToList();
            double s = 0; double? py = null, pz = null;
            foreach (var i in idx)
            {
                var dm = p.Diem[i];
                if (py != null) s += Math.Sqrt(Math.Pow(dm.Y - py.Value, 2) + Math.Pow(dm.Z - pz!.Value, 2));
                py = dm.Y; pz = dm.Z;
                d.S.Add(s); d.Y.Add(dm.Y);
                var b = p.Bao[i];
                d.MMax.Add(b.M.Max); d.MMin.Add(b.M.Min); d.V.Add(Math.Max(Math.Abs(b.V.Max), Math.Abs(b.V.Min)));
                d.ToHopMax.Add(p.TenToHopTinhToan(b.M.ToHopMax)); d.ToHopMin.Add(p.TenToHopTinhToan(b.M.ToHopMin));
                d.NMax = Math.Max(d.NMax, Math.Max(Math.Abs(b.N.Max), Math.Abs(b.N.Min)));
                d.ML.Add(ttIdx.Sum(c => p.TheoTruongHop[c][i].M));
            }
            // tổ hợp tiêu chuẩn: giữ các tổ hợp gây mô men dương / âm lớn nhất
            var tc = p.ToHopTieuChuan.Select(th => (th, m: idx.Select(i => p.TheoToHop(th, i).M).ToArray())).ToList();
            foreach (var x in tc.OrderByDescending(x => x.m.Max()).Take(3).Concat(tc.OrderBy(x => x.m.Min()).Take(2)).Distinct())
            { d.MTc.Add(x.m); d.TenTc.Add(x.th.Ma); }
            // gối: cấu kiện đứng giao với đường dầm
            double y0 = d.Y.First(), y1 = d.Y.Last();
            foreach (var c in k.PhanTu.Where(x => Math.Abs(x.Y1 - x.Y0) < 1e-9 && x.Loai is "Cot" or "CotVanPhong" or "CotHoi"))
            {
                if (c.Y0 < y0 - 1e-6 || c.Y0 > y1 + 1e-6) continue;
                double z = ZTren(ch, c.Y0);
                if (z >= c.Z0 - 0.05 && z <= c.Z1 + 0.05) d.Goi.Add(c.Y0);
            }
            d.Goi = d.Goi.Distinct().OrderBy(x => x).ToList();
            return d;
        }

        private static double ZTren(List<PhanTuTinh> ch, double y)
        {
            foreach (var p in ch)
                if (y >= Math.Min(p.Y0, p.Y1) - 1e-6 && y <= Math.Max(p.Y0, p.Y1) + 1e-6)
                    return Math.Abs(p.Y1 - p.Y0) < 1e-9 ? p.Z0 : p.Z0 + (p.Z1 - p.Z0) * (y - p.Y0) / (p.Y1 - p.Y0);
            return double.NaN;
        }

        /// <summary>Độ võng lớn nhất các nhịp (giữa nhịp, so với dây cung nối hai gối) theo nguyên lý công khả dĩ với độ cong κ = ML/BL + (M − ML)/BS.</summary>
        private (double F, double L, string ViTri, double Gh) DoVong(DuongDam d, ThepDamKq t)
        {
            double tot = 0, lTot = 0, gh = 1; string vt = "";
            double hs = 1;
            for (int g = 0; g + 1 < d.Goi.Count; g++)
            {
                double ya = d.Goi[g], yb = d.Goi[g + 1], L = yb - ya;
                if (L < 1) continue;
                double ym = (ya + yb) / 2;
                for (int c = 0; c < d.MTc.Count; c++)
                {
                    double f = 0;
                    for (int i = 0; i + 1 < d.S.Count; i++)
                    {
                        double ds = d.S[i + 1] - d.S[i];
                        if (ds <= 0) continue;
                        double k0 = Kappa(d, t, c, i), k1 = Kappa(d, t, c, i + 1);
                        double m0 = MBar(d.Y[i], ya, yb, ym), m1 = MBar(d.Y[i + 1], ya, yb, ym);
                        f += (k0 * m0 + k1 * m1) / 2 * ds;
                    }
                    double fgh = L / _ch.TyLeDoVong(L);
                    if (f / fgh > tot / gh || vt == "") { tot = f; lTot = L; gh = fgh; vt = $"khung {d.Khung} {d.Ten}, nhịp y = {Dd.S(ya)}–{Dd.S(yb)} m, {d.TenTc[c]}"; }
                }
            }
            _ = hs;
            return (tot, lTot, vt, gh);
        }

        private static double MBar(double y, double ya, double yb, double ym)
        {
            if (y <= ya || y >= yb) return 0;
            double L = yb - ya;
            return y <= ym ? (yb - ym) * (y - ya) / L : (ym - ya) * (yb - y) / L;
        }

        private double Kappa(DuongDam d, ThepDamKq t, int c, int i)
        {
            double m = d.MTc[c][i] * 1e6, ml = d.ML[i] * 1e6;
            if (Math.Abs(m) < 1e-6) return 0;
            bool duong = m > 0;
            double As = duong ? t.Duoi.As : t.Tren.As, AsN = duong ? t.Tren.As : t.Duoi.As;
            double h0 = duong ? t.H0Duoi : t.H0Tren, aN = duong ? t.H - t.H0Tren : t.H - t.H0Duoi;
            double bL = TinhTietDien.DoCung(Math.Abs(m), t.B, t.H, h0, As, AsN, aN, true, Bt, ThDoc, _ch);
            double bS = TinhTietDien.DoCung(Math.Abs(m), t.B, t.H, h0, As, AsN, aN, false, Bt, ThDoc, _ch);
            // κ (1/m) với M tính N·mm, B N·mm² → 1/mm; đổi sang 1/m nhân 1000; độ võng tích phân theo m → m
            double ml2 = Math.Sign(m) == Math.Sign(ml) ? Math.Min(Math.Abs(ml), Math.Abs(m)) * Math.Sign(m) : 0;
            return (ml2 / bL + (m - ml2) / bS) * 1000;
        }

        /// <summary>Tính thép, kiểm tra cắt, nứt, võng cho dầm b × h với các đường dầm của nhóm. null nếu không đạt (khi dò).</summary>
        private ThepDamKq? ThepDam(List<DuongDam> ds, double b, double h, bool day)
        {
            ThepDamKq? t = null;
            foreach (var k in new[] { 1.0, 1.15, 1.3, 1.5, 1.75, 2.0 })
            {
                t = ThepDam(ds, b, h, day, k);
                if (t == null) return null;
                if (t.TyLeNut <= 1 && t.TyLeVong <= 1) return t;
            }
            return day ? t : null;
        }

        private ThepDamKq? ThepDam(List<DuongDam> ds, double b, double h, bool day, double kTang)
        {
            double c = _ch.LopBaoVe.Dam, dDai = h > 800 ? 10 : 8;
            var t = new ThepDamKq { B = b, H = h, HeSoTang = kTang };
            t.MDuong = Math.Max(0, ds.Max(d => d.MMax.Max())) * 1e6;
            t.MAm = Math.Max(0, -ds.Min(d => d.MMin.Min())) * 1e6;
            t.VMax = ds.Max(d => d.V.Max()) * 1e3;
            var dsD = _ch.DuongKinh.Doc.Where(x => x >= 14 && x <= 32).ToList();
            double h0 = h - (c + dDai + 10);
            for (int lap = 0; lap < 3; lap++)
            {
                t.UonDuoi = TinhTietDien.Uon(t.MDuong, b, h0, 45, Bt, ThDoc);
                if (t.UonDuoi.CanThepNen && !day) return null;
                double asYc = Math.Max(t.UonDuoi.AsYc * kTang, _ch.Dam.MuMin * b * h0);
                var nt = TinhTietDien.ChonThanh(asYc, b, c, dDai, dsD, _ch.KhoangHoThanhMin, 2);
                if (nt == null) { if (!day) return null; nt = new NhomThanh(2, dsD.Max(), 2, c + dDai + 16); }
                t.Duoi = nt; t.AsMinDuoi = _ch.Dam.MuMin * b * h0;
                double h0n = h - nt.A;
                if (Math.Abs(h0n - h0) < 1) { h0 = h0n; break; }
                h0 = h0n;
            }
            t.H0Duoi = h0;
            double h0t = h - (c + dDai + 8);
            t.UonTren = TinhTietDien.Uon(t.MAm, b, h0t, t.Duoi.A, Bt, ThDoc);
            if (t.UonTren.CanThepNen && !day) return null;
            var ntt = TinhTietDien.ChonThanh(Math.Max(t.UonTren.AsYc * kTang, Math.Max(_ch.Dam.MuMin * b * h0t, 2 * TinhTietDien.DienTich(14))), b, c, dDai, dsD, 30, 2);
            if (ntt == null) { if (!day) return null; ntt = new NhomThanh(2, 14, 1, c + dDai + 7); }
            t.Tren = ntt; t.H0Tren = h - ntt.A;
            t.MghDuoi = TinhTietDien.MGh(b, t.H0Duoi, t.Duoi.As, t.Tren.As, t.Tren.A, Bt, ThDoc).Mgh;
            t.MghTren = TinhTietDien.MGh(b, t.H0Tren, t.Tren.As, t.Duoi.As, t.Duoi.A, Bt, ThDoc).Mgh;
            if (!day && (t.MDuong > t.MghDuoi || t.MAm > t.MghTren)) return null;
            if (t.MDuong / (b * t.H0Duoi * t.H0Duoi * Bt.Rb) > 0 && t.Duoi.As / (b * t.H0Duoi) > _ch.Dam.MuMax && !day) return null;
            (t.Dai, t.Cat) = TinhTietDien.ChonDai(t.VMax, b, h, Math.Min(t.H0Duoi, t.H0Tren), Math.Max(t.Duoi.D, t.Tren.D), Bt, ThDai, _ch);
            if (!day && t.Cat.QGh < t.VMax) return null;
            // nứt
            double tyLeNut = 0;
            foreach (var d in ds)
                for (int c2 = 0; c2 < d.MTc.Count; c2++)
                    for (int i = 0; i < d.S.Count; i++)
                    {
                        double m = d.MTc[c2][i];
                        if (Math.Abs(m) < 1e-6) continue;
                        bool duong = m > 0;
                        double ml = Math.Sign(d.ML[i]) == Math.Sign(m) ? Math.Min(Math.Abs(d.ML[i]), Math.Abs(m)) : 0;
                        var nhom = duong ? t.Duoi : t.Tren;
                        if (nhom.As <= 0) continue;
                        if (Math.Abs(m) * 1e6 < TinhTietDien.MCrc(b, h, Bt) && !(duong ? t.NutDuoi == null : t.NutTren == null)) continue;
                        var n = TinhTietDien.Nut(ml * 1e6, Math.Abs(m) * 1e6, b, h, duong ? t.H0Duoi : t.H0Tren, nhom.A, nhom, (duong ? t.Tren : t.Duoi).As, (duong ? t.Tren : t.Duoi).A, Bt, ThDoc, _ch);
                        double r = Math.Max(n.AcrcDaiHan / _ch.Nut.AcrcDaiHan, n.AcrcNganHan / _ch.Nut.AcrcNganHan);
                        var cu = duong ? t.NutDuoi : t.NutTren;
                        double rCu = cu == null ? -1 : Math.Max(cu.AcrcDaiHan / _ch.Nut.AcrcDaiHan, cu.AcrcNganHan / _ch.Nut.AcrcNganHan);
                        if (r > rCu)
                        {
                            string vt = $"khung {d.Khung} {d.Ten} y = {Dd.S(d.Y[i])} m, {d.TenTc[c2]}: M = {Dd.S(Math.Abs(m), "0.#")} kNm, ML = {Dd.S(ml, "0.#")} kNm";
                            if (duong) { t.NutDuoi = n; t.ViTriNutDuoi = vt; } else { t.NutTren = n; t.ViTriNutTren = vt; }
                        }
                        tyLeNut = Math.Max(tyLeNut, r);
                    }
            t.TyLeNut = tyLeNut;
            // võng
            double fMax = 0;
            foreach (var d in ds)
            {
                var (f, L, vt, gh) = DoVong(d, t);
                if (L > 0 && (t.DoVongGh == 0 || f / gh > fMax)) { fMax = f / gh; t.DoVong = f; t.DoVongGh = gh; t.NhipVong = L; t.ViTriVong = vt; }
            }
            t.TyLeVong = fMax;
            double dai = t.Dai.Asw / t.Dai.S * 2 * (b + h);
            t.Gia = b * h + _ch.GiaThanh.HeSoThepBeTong * (t.Duoi.As + t.Tren.As + dai);
            return t;
        }

        private (double B, double H)? ThietKeNhomDam(string nhom, bool ghi)
        {
            var ds = LayDuongDam(nhom);
            if (ds.Count == 0) return null;
            if (!ghi)
            {
                var dc = _ch.Dam;
                (double B, double H, double Gia, bool HopLy)? tot = null;
                var (bMin, hMax) = GioiHanDam(nhom);
                foreach (var b in dc.B.Where(x => x >= bMin))
                    for (double h = Math.Max(dc.HMin, Math.Ceiling(dc.TyLeHbMin * b / dc.BuocH) * dc.BuocH); h <= Math.Min(Math.Min(dc.HMax, hMax), dc.TyLeHbMax * b) + 1e-9; h += dc.BuocH)
                    {
                        var t = ThepDam(ds, b, h, false);
                        if (t == null) continue;
                        bool hl = t.MuDuoi >= dc.MuHopLyMin && t.MuDuoi <= dc.MuHopLyMax;
                        if (tot == null || (hl && !tot.Value.HopLy) || (hl == tot.Value.HopLy && t.Gia < tot.Value.Gia)) tot = (b, h, t.Gia, hl);
                    }
                if (tot == null) { Kq.CanhBao.Add($"{TenNhom(nhom)}: không tìm được tiết diện trong thư viện thoả mọi điều kiện – giữ tiết diện hiện tại."); return TdHienTai(nhom); }
                return (tot.Value.B, tot.Value.H);
            }
            var (B, H) = TdHienTai(nhom);
            var kq = ThepDam(ds, B, H, true)!;
            var tm = new ThuyetMinhCk { Ma = nhom, Ten = TenNhom(nhom), Nhom = "Dầm", TietDien = $"{B:0}×{H:0}" };
            tm.ViTri = string.Join(", ", ds.Select(d => d.Ten).Distinct()) + $" – {ds.Select(d => d.Khung).Distinct().Count()} khung/trục";
            Kq.CauKien.Add(tm);
            var dMax = ds.OrderByDescending(d => d.MMax.Max()).First(); int iMax = dMax.MMax.IndexOf(dMax.MMax.Max());
            var dMin = ds.OrderBy(d => d.MMin.Min()).First(); int iMin = dMin.MMin.IndexOf(dMin.MMin.Min());
            var dV = ds.OrderByDescending(d => d.V.Max()).First(); int iV = dV.V.IndexOf(dV.V.Max());
            tm.TieuDe("Số liệu");
            tm.Viet($"Cấu kiện: {TenNhom(nhom)} ({tm.ViTri}). Tiết diện b × h = {B:0} × {H:0} mm. Bê tông {Bt.Cap} (Rb = {Dd.S(Bt.Rb)}, Rbt = {Dd.S(Bt.Rbt, "0.###")}, Rb,ser = {Dd.S(Bt.RbSer)}, Rbt,ser = {Dd.S(Bt.RbtSer, "0.###")} MPa, Eb = {Dd.S(Bt.Eb, "0")} MPa, φb,cr = {Dd.S(Bt.PhiCr)}); thép dọc {ThDoc.Mac} (Rs = {Dd.S(ThDoc.Rs)} MPa, ξR = {Dd.S(ThDoc.XiR, "0.###")}), đai {ThDai.Mac} (Rsw = {Dd.S(ThDai.Rsw)} MPa). Lớp bảo vệ {_ch.LopBaoVe.Dam:0} mm.");
            tm.TieuDe("Nội lực (bao TTGH I của bộ giải khung)");
            tm.Bang(new[] { "Đại lượng", "Giá trị", "Vị trí", "Tổ hợp" },
                new[] { "M dương lớn nhất (căng thớ dưới)", Dd.S(kq.MDuong / 1e6, "0.#") + " kNm", $"{dMax.Khung} {dMax.Ten} y = {Dd.S(dMax.Y[iMax])} m", dMax.ToHopMax[iMax] },
                new[] { "M âm lớn nhất (căng thớ trên)", Dd.S(kq.MAm / 1e6, "0.#") + " kNm", kq.MAm > 0 ? $"{dMin.Khung} {dMin.Ten} y = {Dd.S(dMin.Y[iMin])} m" : "–", kq.MAm > 0 ? dMin.ToHopMin[iMin] : "–" },
                new[] { "Q lớn nhất", Dd.S(kq.VMax / 1e3, "0.#") + " kN", $"{dV.Khung} {dV.Ten} y = {Dd.S(dV.Y[iV])} m", "" });
            double nMax = ds.Max(d => d.NMax);
            if (nMax * 1e3 > 0.1 * Bt.Rb * B * H) tm.CB($"Lực dọc lớn nhất {Dd.S(nMax, "0.#")} kN > 0,1·Rb·A: kỹ sư kiểm tra thêm dầm như cấu kiện chịu nén/kéo lệch tâm.");
            else tm.Viet($"Lực dọc trong dầm |N| ≤ {Dd.S(nMax, "0.#")} kN < 0,1·Rb·A = {Dd.Kn(0.1 * Bt.Rb * B * H, "0")} kN: tính như cấu kiện chịu uốn.");
            void TmUon(string ten, KetQuaUon u, NhomThanh n, double h0, double mgh, double m)
            {
                tm.CT($"{ten}: h0 = h − a = {Dd.S(H, "0")} − {Dd.S(H - h0, "0.#")} = {Dd.S(h0, "0.#")} mm; αm = M/(Rb·b·h0²) = {Dd.Knm(m, "0.#")}·10⁶/({Dd.S(Bt.Rb)} × {B:0} × {Dd.S(h0, "0.#")}²) = {Dd.S(u.AlphaM, "0.####")}; αR = ξR(1 − 0,5ξR) = {Dd.S(u.XiR * (1 - 0.5 * u.XiR), "0.####")}");
                tm.CT(u.CanThepNen ? $"αm > αR: cần cốt chịu nén A's = {Dd.S(u.AsNenYc, "0")} mm², As = {Dd.S(u.AsYc, "0")} mm²"
                    : $"ξ = 1 − √(1 − 2αm) = {Dd.S(u.Xi, "0.####")} ≤ ξR; As = Rb·b·ξ·h0/Rs = {Dd.S(u.AsYc, "0")} mm² (μmin = {Dd.S(_ch.Dam.MuMin * 100, "0.##")} % → {Dd.S(_ch.Dam.MuMin * B * h0, "0")} mm²)");
                tm.CT($"Chọn {n} = {Dd.S(n.As, "0")} mm² (μ = {Dd.S(n.As / (B * h0) * 100, "0.##")} %); kiểm tra lại: Mgh = {Dd.Knm(mgh, "0.#")} kNm ≥ M = {Dd.Knm(m, "0.#")} kNm");
            }
            tm.TieuDe("1. Tính cốt thép dọc chịu uốn (TCVN 5574:2018 8.1.2.2)");
            TmUon("Thép dưới (M dương)", kq.UonDuoi, kq.Duoi, kq.H0Duoi, kq.MghDuoi, kq.MDuong);
            if (kq.HeSoTang > 1) tm.Viet($"Diện tích thép đã tăng {Dd.S(kq.HeSoTang)} lần so với yêu cầu chịu lực để thoả điều kiện bề rộng vết nứt / độ võng.");
            tm.Kiem("Chịu uốn – thớ dưới", "M ≤ Mgh", kq.MDuong / 1e6, kq.MghDuoi / 1e6, "kNm", "TCVN 5574:2018 (8.1)–(8.5)");
            if (kq.MAm > 0)
            {
                TmUon("Thép trên (M âm)", kq.UonTren, kq.Tren, kq.H0Tren, kq.MghTren, kq.MAm);
                tm.Kiem("Chịu uốn – thớ trên", "M ≤ Mgh", kq.MAm / 1e6, kq.MghTren / 1e6, "kNm", "TCVN 5574:2018 (8.1)–(8.5)");
            }
            else tm.CT($"Không có mô men âm: thép trên cấu tạo {kq.Tren}");
            tm.Kiem("Hàm lượng tối thiểu", "As ≥ μmin·b·h0", kq.Duoi.As, kq.AsMinDuoi, "mm²", "TCVN 5574:2018 10.3.6.1", true);
            tm.Kiem("Hàm lượng tối đa", "μ ≤ μmax", kq.MuDuoi * 100, _ch.Dam.MuMax * 100, "%", _ch.Dam.Nguon);
            tm.TieuDe("2. Tính cốt đai chịu cắt (TCVN 5574:2018 8.1.3.3)");
            var ct = kq.Cat;
            tm.CT($"Q = {Dd.Kn(kq.VMax, "0.#")} kN; kiểm tra dải nén: Q ≤ φb1·Rb·b·h0 = 0,3 × {Dd.S(Bt.Rb)} × {B:0} × {Dd.S(Math.Min(kq.H0Duoi, kq.H0Tren), "0")} = {Dd.Kn(ct.QDaiNen, "0.#")} kN");
            tm.CT($"Đai {kq.Dai}: qsw = Rsw·Asw/sw = {Dd.S(ThDai.Rsw)} × {Dd.S(kq.Dai.Asw, "0.#")}/{kq.Dai.S:0} = {Dd.S(ct.Qsw1, "0.##")} N/mm ({(ct.CoTinhDai ? "≥" : "<")} 0,25·Rbt·b = {Dd.S(0.25 * Bt.Rbt * B, "0.##")})");
            tm.CT($"Tiết diện nghiêng nguy hiểm c = {Dd.S(ct.C, "0")} mm: Qb = 1,5·Rbt·b·h0²/c = {Dd.Kn(ct.Qb, "0.#")} kN (0,5…2,5·Rbt·b·h0), Qsw = 0,75·qsw·c0 = {Dd.Kn(ct.Qsw, "0.#")} kN → Qb + Qsw = {Dd.Kn(ct.QGh, "0.#")} kN; sw ≤ sw,max = Rbt·b·h0²/Q = {Dd.S(ct.SwMax, "0")} mm");
            tm.Kiem("Chịu cắt tiết diện nghiêng", "Q ≤ Qb + Qsw", kq.VMax / 1e3, ct.QGh / 1e3, "kN", "TCVN 5574:2018 (8.55)");
            tm.Kiem("Bước đai", "sw ≤ sw,max", kq.Dai.S, Math.Min(ct.SwMax, Math.Min(0.5 * Math.Min(kq.H0Duoi, kq.H0Tren), 300)), "mm", "TCVN 5574:2018 8.1.3.3.1, 10.3.3.2");
            tm.TieuDe("3. Kiểm tra bề rộng vết nứt (TCVN 5574:2018 8.2.2)");
            tm.Viet($"Mô men tiêu chuẩn lấy theo các tổ hợp tiêu chuẩn của bộ giải; phần dài hạn ML là tĩnh tải tiêu chuẩn. Mcrc = Rbt,ser·1,3·b·h²/6 = {Dd.Knm(TinhTietDien.MCrc(B, H, Bt), "0.#")} kNm. acrc = φ1·φ2·φ3·ψs·(σs/Es)·ls với φ2 = 0,5, φ3 = 1, ψs = 1; σs = αs1·M·(h0 − x)/Ired, αs1 = Es/Eb,red, Eb,red = Rb,ser/0,0015.");
            void TmNut(string ten, KetQuaNut? n, string vt)
            {
                if (n == null) { tm.CT($"{ten}: không có mô men tiêu chuẩn đáng kể."); return; }
                if (!n.CoNut) { tm.CT($"{ten} ({vt}): M ≤ Mcrc – không hình thành vết nứt."); return; }
                tm.CT($"{ten} ({vt}): σs,L = {Dd.S(n.SigmaSL, "0.#")} MPa, σs = {Dd.S(n.SigmaS, "0.#")} MPa, ls = {Dd.S(n.Ls, "0")} mm");
                tm.CT($"acrc,1 = 1,4 × 0,5 × σs,L/Es × ls = {Dd.S(n.Acrc1, "0.###")} mm ≤ {Dd.S(_ch.Nut.AcrcDaiHan)} mm; acrc = acrc,1 + acrc,2 − acrc,3 = {Dd.S(n.Acrc1, "0.###")} + {Dd.S(n.Acrc2, "0.###")} − {Dd.S(n.Acrc3, "0.###")} = {Dd.S(n.AcrcNganHan, "0.###")} mm ≤ {Dd.S(_ch.Nut.AcrcNganHan)} mm");
                tm.Kiem($"Vết nứt dài hạn – {ten.ToLowerInvariant()}", "acrc,1 ≤ [acrc]", n.AcrcDaiHan, _ch.Nut.AcrcDaiHan, "mm", "TCVN 5574:2018 8.2.2, Bảng 17");
                tm.Kiem($"Vết nứt ngắn hạn – {ten.ToLowerInvariant()}", "acrc ≤ [acrc]", n.AcrcNganHan, _ch.Nut.AcrcNganHan, "mm", "TCVN 5574:2018 8.2.2, Bảng 17");
            }
            TmNut("Thớ dưới", kq.NutDuoi, kq.ViTriNutDuoi);
            if (kq.MAm > 0) TmNut("Thớ trên", kq.NutTren, kq.ViTriNutTren);
            tm.TieuDe("4. Kiểm tra độ võng (TCVN 5574:2018 8.2.3)");
            tm.Viet("Độ cong tại mỗi điểm κ = ML/BL + (M − ML)/BS; B dài hạn / ngắn hạn: tiết diện không nứt D = Eb1·Ired (Eb1 = Eb/(1 + φb,cr) hoặc 0,85Eb), có nứt D = Eb,red·Ired (εb1,red = 0,0028 dài hạn, 0,0015 ngắn hạn). Độ võng giữa nhịp so với dây cung hai gối f = ∫κ·m̄ ds (m̄: mô men do lực đơn vị đặt giữa nhịp dầm đơn giản) – tính được cả nhịp liên tục và dầm mái dốc.");
            if (kq.NhipVong > 0)
            {
                tm.CT($"Nhịp bất lợi: {kq.ViTriVong}; L = {Dd.S(kq.NhipVong)} m; f = {Dd.S(kq.DoVong * 1000, "0.#")} mm ≤ fu = L/{Dd.S(_ch.TyLeDoVong(kq.NhipVong), "0")} = {Dd.S(kq.DoVongGh * 1000, "0.#")} mm ({_ch.NguonDoVong})");
                tm.Kiem("Độ võng", "f ≤ fu", kq.DoVong * 1000, kq.DoVongGh * 1000, "mm", "TCVN 5574:2018 8.2.3");
            }
            if (nhom == "Keo")
            {
                double lMax = ds.SelectMany(d => d.Goi.Zip(d.Goi.Skip(1), (a, b) => b - a)).DefaultIfEmpty(0).Max();
                if (lMax >= 12) tm.CB($"Dầm mái BTCT nhịp {Dd.S(lMax)} m: thực tế thường dùng dầm/vì kèo ứng lực trước tiết diện chữ I thay đổi. Kết quả ở đây là dầm BTCT thường tiết diện chữ nhật không đổi – chỉ dùng để so sánh, kỹ sư chọn giải pháp cuối.");
            }
            tm.TieuDe("Kết luận");
            tm.Viet($"{TenNhom(nhom)}: {B:0} × {H:0} mm; thép dưới {kq.Duoi}, thép trên {kq.Tren}, đai {kq.Dai} (đoạn gần gối, giữa nhịp có thể giãn ≤ min(0,75h0; 500)). Hệ số sử dụng lớn nhất {Dd.S(tm.HeSoMax, "0.00")} – {tm.KetLuan}.");
            tm.CotThep = $"dưới {kq.Duoi}; trên {kq.Tren}; đai {kq.Dai}";
            // Dầm sàn nhiều tầng: lực cắt ở 1/3 giữa nhịp (sau dầm phụ gần gối nhất) nhỏ hơn 1/2 lực cắt tại gối nên đai giãn gấp đôi, không quá 300 mm và 0,75h0.
            bool damSan = nhom == "DamChinhSan" || nhom == "DamPhuSan";
            double buocGiua = damSan ? Math.Max(kq.Dai.S, Math.Floor(Math.Min(2 * kq.Dai.S, Math.Min(300, 0.75 * Math.Min(kq.H0Duoi, kq.H0Tren))) / 10) * 10) : kq.Dai.S;
            Kq.CotThep[KetQuaThietKeBtct.KhoaNhom(nhom)] = new NhaXuong.Core.MoHinh.BoTriThepKhaiBao { SoThanhDuoi = kq.Duoi.N, PhiDuoi = kq.Duoi.D, SoThanhTren = kq.Tren.N, PhiTren = kq.Tren.D, PhiDai = kq.Dai.D, BuocDai = kq.Dai.S, BuocDaiGiua = buocGiua, SoNhanhDai = kq.Dai.Nhanh, HeSoSuDung = Math.Round(tm.HeSoMax, 3) };
            tm.NoiLucChiPhoi = $"M+ = {Dd.S(kq.MDuong / 1e6, "0")} kNm, M− = {Dd.S(kq.MAm / 1e6, "0")} kNm, Q = {Dd.S(kq.VMax / 1e3, "0")} kN";
            Kq.Bang.Add(new DongTongHop("Dầm", TenNhom(nhom), tm.ViTri, tm.TietDien, tm.CotThep, tm.HeSoMax, tm.NoiLucChiPhoi, tm.KetLuan));
            return (B, H);
        }
    }
}
