using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Bố trí thép cột chữ nhật: nB thanh mỗi cạnh b (chịu uốn trong mặt phẳng khung, gồm thanh góc), nH thanh mỗi cạnh h, đường kính d, đai.</summary>
    internal sealed class ThepCotKq
    {
        public double B, H, D, A, AsTrong, AsNgoai, AsYcTrong, AsYcNgoai, MuMinTrong, MuMinNgoai, LamdaTrong, LamdaNgoai;
        public int NB, NH;
        public int SoThanh => 2 * NB + 2 * NH - 4;
        public double AsTong => SoThanh * TinhTietDien.DienTich(D);
        public double Mu => AsTong / (B * H);
        public KetQuaNenLechTam? ChiPhoiTrong, ChiPhoiNgoai;
        public CapNoiLuc? CapTrong, CapNgoai;
        public CotDai? Dai;
        public KetQuaCat? Cat;
        public string Ten => $"{SoThanh}Ø{D:0} ({NB} thanh/cạnh b, {NH} thanh/cạnh h)";
    }

    public sealed partial class ThietKeBtct
    {
        /// <summary>Lọc cặp nội lực theo bao lồi (N, |M|) – dùng khi dò tiết diện; kiểm tra cuối dùng toàn bộ cặp.</summary>
        private static List<CapNoiLuc> LocCap(List<CapNoiLuc> ds)
        {
            var hull = TinhMong.BaoLoi(ds.Select((c, i) => new TaiMong(i.ToString(), c.N, Math.Abs(c.M), 0)));
            var chon = new HashSet<int>(hull.Select(h => int.Parse(h.Ma)));
            // thêm cặp có độ lệch tâm lớn nhất và N lớn nhất (khuếch đại η phụ thuộc N)
            if (ds.Count > 0)
            {
                chon.Add(ds.Select((c, i) => (c, i)).OrderByDescending(x => Math.Abs(x.c.M) / Math.Max(1, Math.Abs(x.c.N))).First().i);
                chon.Add(ds.Select((c, i) => (c, i)).OrderByDescending(x => x.c.N).First().i);
            }
            return chon.Select(i => ds[i]).ToList();
        }

        private double HeSoMax(IEnumerable<CapNoiLuc> ds, double b, double h, double a, double As, double l, double l0, bool trong, out KetQuaNenLechTam? cp, out CapNoiLuc? cap)
        {
            double max = 0; cp = null; cap = null;
            foreach (var c in ds)
            {
                var r = trong
                    ? TinhCot.KiemTra(c.N * 1e3, c.M * 1e6, c.ML * 1e6, c.NL * 1e3, b, h, a, As, l, l0, Bt, ThDoc)
                    : TinhCot.KiemTra(c.N * 1e3, 0, 0, c.NL * 1e3, b, h, a, As, l, l0, Bt, ThDoc);
                if (cp == null || r.HeSo > max) { max = r.HeSo; cp = r; cap = c; }
            }
            return max;
        }

        private double AsYeuCau(IEnumerable<CapNoiLuc> ds, double b, double h, double a, double l, double l0, bool trong)
        {
            double hi = 0.03 * b * h;
            if (HeSoMax(ds, b, h, a, hi, l, l0, trong, out _, out _) > 1) return double.NaN;
            if (HeSoMax(ds, b, h, a, 0, l, l0, trong, out _, out _) <= 1) return 0;
            double lo = 0;
            for (int k = 0; k < 30; k++) { double mid = (lo + hi) / 2; if (HeSoMax(ds, b, h, a, mid, l, l0, trong, out _, out _) <= 1) hi = mid; else lo = mid; }
            return hi;
        }

        /// <summary>Tính và bố trí thép cột b × h (mm; h trong mặt phẳng khung). null nếu không bố trí được.</summary>
        private ThepCotKq? ThepCot(List<CapNoiLuc> ds, double b, double h, double l, double l0Trong, double l0Ngoai, bool day)
        {
            double c = _ch.LopBaoVe.Cot, dDai = 8;
            ThepCotKq? tot = null;
            double lamT = l0Trong / (h / Math.Sqrt(12)), lamN = l0Ngoai / (b / Math.Sqrt(12));
            if (lamT > _ch.Cot.LamdaMax || lamN > _ch.Cot.LamdaMax) return null;
            foreach (var d in _ch.DuongKinh.Doc.Where(x => x >= 16 && x <= 32))
            {
                double a = c + dDai + d / 2, a1 = TinhTietDien.DienTich(d);
                double asT = AsYeuCau(ds, b, h, a, l, l0Trong, true);
                if (double.IsNaN(asT)) continue;
                double asN = AsYeuCau(ds, h, b, a, l, l0Ngoai, false);
                if (double.IsNaN(asN)) continue;
                double muT = TinhCot.MuMinMotPhia(lamT), muN = TinhCot.MuMinMotPhia(lamN);
                int nB = Math.Max(2, (int)Math.Ceiling(Math.Max(asT, muT * b * (h - a)) / a1 - 1e-9));
                int nH = Math.Max(2, (int)Math.Ceiling(Math.Max(asN, muN * h * (b - a)) / a1 - 1e-9));
                nH = Math.Max(nH, (int)Math.Ceiling((h - 2 * a) / 400 - 1e-9) + 1);
                nB = Math.Max(nB, (int)Math.Ceiling((b - 2 * a) / 400 - 1e-9) + 1);
                double hoB = (b - 2 * c - 2 * dDai - nB * d) / Math.Max(1, nB - 1), hoH = (h - 2 * c - 2 * dDai - nH * d) / Math.Max(1, nH - 1);
                if (hoB < Math.Max(d, 50) || hoH < Math.Max(d, 50)) continue;
                var kq = new ThepCotKq { B = b, H = h, D = d, A = a, NB = nB, NH = nH, AsYcTrong = asT, AsYcNgoai = asN, AsTrong = nB * a1, AsNgoai = nH * a1, MuMinTrong = muT, MuMinNgoai = muN, LamdaTrong = lamT, LamdaNgoai = lamN };
                if (kq.Mu > _ch.Cot.MuMaxTong) continue;
                if (tot == null || kq.AsTong < tot.AsTong - 1e-6 || Math.Abs(kq.AsTong - tot.AsTong) < 1e-6 && d > tot.D) tot = kq;
            }
            if (tot != null && day)
            {
                HeSoMax(ds, b, h, tot.A, tot.AsTrong, l, l0Trong, true, out tot.ChiPhoiTrong, out tot.CapTrong);
                HeSoMax(ds, h, b, tot.A, tot.AsNgoai, l, l0Ngoai, false, out tot.ChiPhoiNgoai, out tot.CapNgoai);
            }
            return tot;
        }

        /// <summary>Thiết kế một nhóm cột: dò tiết diện (ghi = false) hoặc tính thép + thuyết minh với tiết diện hiện tại (ghi = true).</summary>
        private (double B, double H)? ThietKeNhomCot(string nhom, bool ghi)
        {
            var ds = CapCot(nhom, out double lM, out double vMax, out var dsPt);
            if (ds.Count == 0) return null;
            double l = lM * 1000, l0T = HeSoL0(nhom, true) * l, l0N = HeSoL0(nhom, false) * l;
            var loc = LocCap(ds);
            if (!ghi)
            {
                var cc = _ch.Cot;
                (double B, double H, double Gia, bool HopLy)? tot = null;
                double bMin = BCotMin(nhom);
                foreach (var b in cc.B.Where(x => x >= bMin))
                    for (double h = b; h <= cc.HMax + 1e-9; h += cc.BuocH)
                    {
                        var t = ThepCot(loc, b, h, l, l0T, l0N, false);
                        if (t == null) continue;
                        bool hl = t.Mu >= cc.MuHopLyMin && t.Mu <= cc.MuHopLyMax;
                        double gia = b * h + _ch.GiaThanh.HeSoThepBeTong * t.AsTong;
                        if (tot == null || (hl && !tot.Value.HopLy) || (hl == tot.Value.HopLy && gia < tot.Value.Gia)) tot = (b, h, gia, hl);
                    }
                if (tot == null) { Kq.CanhBao.Add($"{TenNhom(nhom)}: không tìm được tiết diện trong thư viện thoả mọi điều kiện – giữ tiết diện hiện tại."); return TdHienTai(nhom); }
                return (tot.Value.B, tot.Value.H);
            }
            var (B, H) = TdHienTai(nhom);
            var tm = new ThuyetMinhCk { Ma = nhom, Ten = TenNhom(nhom), Nhom = "Cột", TietDien = $"{B:0}×{H:0}" };
            tm.ViTri = string.Join(", ", dsPt.Select(x => x.P.Ma).Distinct()) + $" – {dsPt.Select(x => x.Khung).Distinct().Count()} khung";
            Kq.CauKien.Add(tm);
            var kq = ThepCot(ds, B, H, l, l0T, l0N, true);
            tm.TieuDe("Số liệu");
            tm.Viet($"Cấu kiện: {TenNhom(nhom)} ({tm.ViTri}). Tiết diện b × h = {B:0} × {H:0} mm (h trong mặt phẳng khung). Chiều dài lớn nhất l = {Dd.S(l, "0")} mm (từ mặt móng).");
            tm.Viet($"Bê tông {Bt.Cap}: Rb = {Dd.S(Bt.Rb)} MPa, Rbt = {Dd.S(Bt.Rbt, "0.###")} MPa, Eb = {Dd.S(Bt.Eb, "0")} MPa. Thép dọc {ThDoc.Mac}: Rs = Rsc = {Dd.S(ThDoc.Rs)} MPa, Es = {Dd.S(ThDoc.Es, "0")} MPa; ξR = 0,8/(1 + Rs/(Es·0,0035)) = {Dd.S(ThDoc.XiR, "0.###")}. Đai {ThDai.Mac}: Rsw = {Dd.S(ThDai.Rsw)} MPa.");
            tm.CT($"Chiều dài tính toán trong mặt phẳng khung l0 = {Dd.S(HeSoL0(nhom, true))}·l = {Dd.S(l0T, "0")} mm; ngoài mặt phẳng l0y = {Dd.S(HeSoL0(nhom, false))}·l = {Dd.S(l0N, "0")} mm ({_ch.ChieuDaiTinhToan.Nguon})");
            tm.TieuDe("Nội lực");
            tm.Viet($"Lấy từ bao nội lực TTGH I của bộ giải khung (mốc 6), tại mọi điểm tính trên các cột thuộc nhóm ({ds.Count} cặp: Mmax, Mmin, Nmax, Nmin kèm nội lực tương ứng). N dương là nén. Phần dài hạn NL, ML là phần tĩnh tải trong cùng tổ hợp (để tính φL).");
            var top = ds.OrderByDescending(x => TinhCot.KiemTra(x.N * 1e3, x.M * 1e6, x.ML * 1e6, x.NL * 1e3, B, H, kq?.A ?? 50, kq?.AsTrong ?? 0, l, l0T, Bt, ThDoc).HeSo).GroupBy(x => (x.Khung, x.PhanTu, x.ToHop)).Select(g => g.First()).Take(8).ToList();
            var bang = new List<string[]> { new[] { "Khung", "Cột", "z (m)", "Cặp", "Tổ hợp", "N (kN)", "M (kNm)", "NL (kN)", "ML (kNm)" } };
            bang.AddRange(top.Select(x => new[] { x.Khung, x.PhanTu, Dd.S(x.X), x.Loai, x.ToHop, Dd.S(x.N, "0.#"), Dd.S(x.M, "0.#"), Dd.S(x.NL, "0.#"), Dd.S(x.ML, "0.#") }));
            tm.Bang(bang);
            tm.Viet("(tối đa 8 cặp bất lợi nhất theo hệ số sử dụng, mỗi cột – tổ hợp một dòng; toàn bộ cặp được kiểm tra.)");
            if (kq == null)
            {
                tm.CB($"Không bố trí được cốt thép cho tiết diện {B:0}×{H:0} (vượt hàm lượng {Dd.S(_ch.Cot.MuMaxTong * 100)} % hoặc độ mảnh > {_ch.Cot.LamdaMax}).");
                tm.Kiem("Bố trí được cốt thép", "μ ≤ μmax", 1, 0, "", "");
                Kq.Bang.Add(new DongTongHop("Cột", TenNhom(nhom), tm.ViTri, tm.TietDien, "–", 99, "", "KHÔNG ĐẠT"));
                return (B, H);
            }
            var cp = kq.ChiPhoiTrong!; var cap = kq.CapTrong!;
            double h0 = H - kq.A, zs = h0 - kq.A;
            tm.TieuDe("1. Tính toán trong mặt phẳng khung (nén lệch tâm, TCVN 5574:2018 8.1.2.4)");
            tm.Viet($"Cặp chi phối: khung {cap.Khung}, {cap.PhanTu} tại z = {Dd.S(cap.X)} m, {cap.ToHop} ({cap.Loai}): N = {Dd.S(cap.N, "0.#")} kN, M = {Dd.S(cap.M, "0.#")} kNm, NL = {Dd.S(cap.NL, "0.#")} kN, ML = {Dd.S(cap.ML, "0.#")} kNm.");
            tm.CT($"a = a' = c + Øđ + d/2 = {_ch.LopBaoVe.Cot:0} + 8 + {kq.D / 2:0.#} = {Dd.S(kq.A, "0.#")} mm; h0 = {Dd.S(h0, "0.#")} mm; zs = h0 − a' = {Dd.S(zs, "0.#")} mm");
            if (!cp.Keo)
            {
                tm.CT($"ea = max(l/600; h/30; 10) = {Dd.S(cp.Ea, "0.#")} mm; e0 = max(M/N; ea) = {Dd.S(cp.E0, "0.#")} mm (kết cấu siêu tĩnh, 8.1.2.4.1)");
                tm.CT($"λ = l0/i = {Dd.S(l0T, "0")}/{Dd.S(H / Math.Sqrt(12), "0.#")} = {Dd.S(kq.LamdaTrong, "0.#")} ≤ {_ch.Cot.LamdaMax}");
                if (cp.Ncr > 0)
                {
                    tm.CT($"φL = 1 + M1L/M1 = {Dd.S(cp.PhiL, "0.###")} ≤ 2; δe = e0/h = {Dd.S(cp.DeltaE, "0.###")} (0,15 ≤ δe ≤ 1,5); kb = 0,15/(φL(0,3 + δe)) = {Dd.S(0.15 / (cp.PhiL * (0.3 + cp.DeltaE)), "0.####")}");
                    tm.CT($"D = kb·Eb·I + 0,7·Es·Is = {Dd.S(cp.D / 1e12, "0.##")}·10¹² N·mm²; Ncr = π²D/l0² = {Dd.Kn(cp.Ncr, "0")} kN; η = 1/(1 − N/Ncr) = {Dd.S(cp.Eta, "0.###")}");
                }
                else tm.CT("l0/h ≤ 4: bỏ qua ảnh hưởng uốn dọc, η = 1");
                tm.CT($"e = η·e0 + zs/2 = {Dd.S(cp.Eta, "0.###")} × {Dd.S(cp.E0, "0.#")} + {Dd.S(zs / 2, "0.#")} = {Dd.S(cp.E, "0.#")} mm");
                tm.CT($"Chiều cao vùng nén từ N = Rb·b·x + Rsc·A's − σs·As (σs theo (8.15) khi ξ > ξR): x = {Dd.S(cp.X, "0.#")} mm, ξ = {Dd.S(cp.Xi, "0.###")}, σs = {Dd.S(cp.SigmaS, "0.#")} MPa – {cp.TruongHop}");
                if (cp.VungNenNho && cp.E0 * cp.Eta - (H - 2 * kq.A) / 2 > 0)
                tm.CT($"Với As = A's = {kq.NB}Ø{kq.D:0} = {Dd.S(kq.AsTrong, "0")} mm², x < 2a' = {Dd.S(2 * kq.A, "0")} mm: e' = η·e0 − zs/2 = {Dd.S(cp.E0 * cp.Eta - (H - 2 * kq.A) / 2, "0.#")} mm; N·e' = {Dd.Knm(cp.NeVe, "0.#")} kNm ≤ Rs·As·zs = {Dd.Knm(cp.MGh, "0.#")} kNm");
            else if (cp.VungNenNho)
                tm.CT($"Với As = A's = {kq.NB}Ø{kq.D:0} = {Dd.S(kq.AsTrong, "0")} mm², x < 2a', e' ≤ 0: bỏ qua A's, x = (N + Rs·As)/(Rb·b): [N·e] = Rb·b·x(h0 − x/2) = {Dd.Knm(cp.MGh, "0.#")} kNm; N·e = {Dd.Knm(cp.NeVe, "0.#")} kNm");
            else
                tm.CT($"Với As = A's = {kq.NB}Ø{kq.D:0} = {Dd.S(kq.AsTrong, "0")} mm²: [N·e] = Rb·b·x(h0 − x/2) + Rsc·A's·zs = {Dd.Knm(cp.MGh, "0.#")} kNm; N·e = {Dd.Knm(cp.NeVe, "0.#")} kNm");
            }
            else tm.CT($"Kéo lệch tâm: N·e = {Dd.Knm(cp.NeVe, "0.#")} kNm ≤ Rs·As·zs = {Dd.Knm(cp.MGh, "0.#")} kNm (thiên an toàn, toàn bộ do cặp cốt thép chịu)");
            tm.Kiem("Nén (kéo) lệch tâm trong mặt phẳng", "N·e ≤ [N·e]", cp.NeVe / 1e6, cp.MGh / 1e6, "kNm", "TCVN 5574:2018 (8.10), (8.14)");
            tm.Kiem("Độ mảnh trong mặt phẳng", "λ ≤ λgh", kq.LamdaTrong, _ch.Cot.LamdaMax, "", "TCVN 5574:2018 10.2.2");
            var cn = kq.ChiPhoiNgoai!;
            tm.TieuDe("2. Tính toán ngoài mặt phẳng khung");
            tm.Viet($"Khung phẳng không cho mô men ngoài mặt phẳng: kiểm tra nén lệch tâm với độ lệch tâm ngẫu nhiên ea, tiết diện quay (chiều cao b = {B:0} mm), cốt thép cạnh h: As = {kq.NH}Ø{kq.D:0} = {Dd.S(kq.AsNgoai, "0")} mm² mỗi phía.");
            tm.CT($"λy = l0y/iy = {Dd.S(kq.LamdaNgoai, "0.#")}; e0 = ea = {Dd.S(cn.E0, "0.#")} mm; η = {Dd.S(cn.Eta, "0.###")}; N = {Dd.S(kq.CapNgoai!.N, "0.#")} kN: N·e = {Dd.Knm(cn.NeVe, "0.#")} kNm ≤ {Dd.Knm(cn.MGh, "0.#")} kNm");
            tm.Kiem("Nén lệch tâm ngoài mặt phẳng", "N·e ≤ [N·e]", cn.NeVe / 1e6, cn.MGh / 1e6, "kNm", "TCVN 5574:2018 8.1.2.4");
            tm.Kiem("Độ mảnh ngoài mặt phẳng", "λy ≤ λgh", kq.LamdaNgoai, _ch.Cot.LamdaMax, "", "TCVN 5574:2018 10.2.2");
            tm.TieuDe("3. Bố trí cốt thép dọc");
            tm.CT($"As yêu cầu mỗi cạnh b (trong mặt phẳng): {Dd.S(kq.AsYcTrong, "0")} mm²; μmin = {Dd.S(kq.MuMinTrong * 100, "0.###")} % (λ = {Dd.S(kq.LamdaTrong, "0")}) → As,min = {Dd.S(kq.MuMinTrong * B * h0, "0")} mm² → chọn {kq.NB}Ø{kq.D:0} = {Dd.S(kq.AsTrong, "0")} mm²");
            tm.CT($"As yêu cầu mỗi cạnh h (ngoài mặt phẳng): {Dd.S(kq.AsYcNgoai, "0")} mm²; μmin = {Dd.S(kq.MuMinNgoai * 100, "0.###")} % → chọn {kq.NH}Ø{kq.D:0} (gồm 2 thanh góc); khoảng cách thanh ≤ 400 mm");
            tm.CT($"Tổng: {kq.SoThanh}Ø{kq.D:0}, As = {Dd.S(kq.AsTong, "0")} mm², μ = {Dd.S(kq.Mu * 100, "0.##")} % (khoảng hợp lý {Dd.S(_ch.Cot.MuHopLyMin * 100)}–{Dd.S(_ch.Cot.MuHopLyMax * 100)} %, tối đa {Dd.S(_ch.Cot.MuMaxTong * 100)} %)");
            tm.Kiem("Hàm lượng thép tối thiểu mỗi phía", "As ≥ μmin·b·h0", kq.AsTrong, kq.MuMinTrong * B * h0, "mm²", "TCVN 5574:2018 10.3.6.1", true);
            tm.Kiem("Hàm lượng thép tối đa", "μ ≤ μmax", kq.Mu * 100, _ch.Cot.MuMaxTong * 100, "%", _ch.Cot.Nguon);
            if (kq.Mu < _ch.Cot.MuHopLyMin) tm.Viet($"Ghi chú: μ = {Dd.S(kq.Mu * 100)} % thấp hơn khoảng hợp lý vì tiết diện nhỏ nhất trong thư viện thoả độ mảnh/cấu tạo đã đủ khả năng chịu lực.");
            var (dai, cat) = TinhTietDien.ChonDai(vMax * 1e3, B, H, h0, kq.D, Bt, ThDai, _ch, true, kq.D);
            kq.Dai = dai; kq.Cat = cat;
            tm.TieuDe("4. Cốt đai và khả năng chịu cắt (TCVN 5574:2018 8.1.3, 10.3.3)");
            tm.CT($"Qmax = {Dd.S(vMax, "0.#")} kN; đai {dai} – Øđ ≥ max(6; 0,25·{kq.D:0}), s ≤ min(15·d; 500) = {Dd.S(Math.Min(15 * kq.D, 500), "0")} mm");
            tm.CT($"qsw = Rsw·Asw/s = {Dd.S(cat.Qsw1, "0.##")} N/mm {(cat.CoTinhDai ? "≥" : "< ")}0,25·Rbt·b = {Dd.S(0.25 * Bt.Rbt * B, "0.##")} N/mm{(cat.CoTinhDai ? "" : " → không kể đai vào khả năng chịu cắt (8.1.3.3.2)")}; Qb = {Dd.Kn(cat.Qb, "0.#")} kN, Qsw = 0,75·qsw·c0 = {Dd.Kn(cat.Qsw, "0.#")} kN tại c = {Dd.S(cat.C, "0")} mm → Qgh = {Dd.Kn(cat.QGh, "0.#")} kN (bỏ qua ảnh hưởng có lợi của lực nén)");
            tm.Kiem("Chịu cắt", "Q ≤ Qb + Qsw", vMax, cat.QGh / 1e3, "kN", "TCVN 5574:2018 (8.55)");
            if (nhom == "CotHoi") tm.CB("Cột hồi: khung phẳng đầu hồi không gồm gió thổi vào tường hồi (uốn ngoài mặt phẳng khung). Kỹ sư bổ sung tải gió tường hồi lên cột hồi (lực ghi riêng trong bảng tải mốc 4).");
            if (_ct.CauTruc?.Count > 0) tm.CB("Nhà có cầu trục: cột BTCT có vai/cột bậc cần thiết kế riêng vai cột và phần cột trên – chưa tự động.");
            tm.TieuDe("Kết luận");
            tm.Viet($"{TenNhom(nhom)}: {B:0} × {H:0} mm, thép dọc {kq.SoThanh}Ø{kq.D:0} ({kq.NB} thanh mỗi cạnh {B:0}, {kq.NH} thanh mỗi cạnh {H:0}), đai {dai}. Hệ số sử dụng lớn nhất {Dd.S(tm.HeSoMax, "0.00")} – {tm.KetLuan}.");
            tm.CotThep = $"{kq.SoThanh}Ø{kq.D:0}; đai {dai}";
            Kq.CotThep[KetQuaThietKeBtct.KhoaNhom(nhom)] = new NhaXuong.Core.MoHinh.BoTriThepKhaiBao { SoThanhCanhB = kq.NB, SoThanhCanhH = kq.NH, PhiCot = kq.D, PhiDai = dai.D, BuocDai = dai.S, BuocDaiGiua = dai.S, SoNhanhDai = dai.Nhanh, HeSoSuDung = Math.Round(tm.HeSoMax, 3) };
            tm.NoiLucChiPhoi = $"{cap.Khung} {cap.PhanTu} z={Dd.S(cap.X)} m {cap.ToHop}: N={Dd.S(cap.N, "0")} kN, M={Dd.S(cap.M, "0")} kNm";
            Kq.Bang.Add(new DongTongHop("Cột", TenNhom(nhom), tm.ViTri, tm.TietDien, tm.CotThep, tm.HeSoMax, tm.NoiLucChiPhoi, tm.KetLuan));
            return (B, H);
        }
    }
}
