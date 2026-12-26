using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.DuToan.MoHinh.BocKhoiLuong
{
    public sealed partial class BocKhoiLuongKienTruc
    {
        private static double DienTich(IReadOnlyList<Diem2> p)
        {
            double a = 0;
            for (int i = 0; i < p.Count; i++) { var u = p[i]; var v = p[(i + 1) % p.Count]; a += u.X * v.Y - v.X * u.Y; }
            return Math.Abs(a) / 2;
        }

        private static bool TrongDaGiac(IReadOnlyList<Diem2> p, Diem2 q)
        {
            bool trong = false;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
                if ((p[i].Y > q.Y) != (p[j].Y > q.Y) && q.X < (p[j].X - p[i].X) * (q.Y - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X) trong = !trong;
            return trong;
        }

        // ───────────────────────────── cầu thang ─────────────────────────────

        /// <summary>Hoàn thiện cầu thang: lát mặt bậc + cổ bậc + chiếu nghỉ (thang BTCT), trát mặt dưới bản thang, lan can tay vịn theo đường lan can của mô hình.</summary>
        private void CauThang()
        {
            var ht = _ch.HoanThien;
            foreach (var t in Kt.CauThang)
            {
                string ten = $"Cầu thang {t.Ma} (tầng {t.TangChan}→{t.TangDinh})";
                double k = t.B > 0 ? Math.Sqrt(1 + t.H * t.H / (t.B * t.B)) : 1;
                if (t.VatLieu == VatLieuCauThang.Btct)
                {
                    for (int i = 0; i < t.Ve.Count; i++)
                    {
                        var ve = t.Ve[i];
                        double rong = ve.Xoan ? t.R1 - t.R0 : t.RongVe;
                        double lb = ve.Xoan ? Math.Abs(t.GocMoiBac) * Math.PI / 180 * (t.R0 + t.R1) / 2 * ve.SoBac : ve.ChieuDaiMatBang;
                        _b.Them(HangMucKt.CauThang, ht.LatBacThang, "m2", $"{ten} vế {i + 1}: {ve.SoBac} bậc × {So.M(rong)} × (mặt {So.M(t.B)} + cổ {So.M(t.H)})",
                            ve.SoBac * rong * (t.B + t.H) / 1e6, t.Ma);
                        _b.Them(HangMucKt.CauThang, $"Trát mặt dưới bản thang, chiếu nghỉ cầu thang, dày {So.Gon(ht.TratDayMm / 10)}cm, vữa XM mác {ht.MacVuaTrat}", "m2",
                            $"{ten} vế {i + 1}: {So.M(rong)} × {So.M(lb)} × {So.D(k, 3)} (dốc)", rong * lb * k / 1e6, t.Ma, tt => { tt.DatSo("day", ht.TratDayMm / 10); tt.DatSo("mac_vua", ht.MacVuaTrat); });
                    }
                    foreach (var cn in t.ChieuNghi.Where(c => !c.LaChieuToi && c.Bien.Count >= 3))
                    {
                        double a = DienTich(cn.Bien) / 1e6;
                        _b.Them(HangMucKt.CauThang, ht.LatBacThang, "m2", $"{ten} chiếu nghỉ ({So.M(cn.Z)}): {So.D(a)} m²", a, t.Ma);
                        _b.Them(HangMucKt.CauThang, $"Trát mặt dưới bản thang, chiếu nghỉ cầu thang, dày {So.Gon(ht.TratDayMm / 10)}cm, vữa XM mác {ht.MacVuaTrat}", "m2",
                            $"{ten} chiếu nghỉ ({So.M(cn.Z)}): {So.D(a)} m²", a, t.Ma, tt => { tt.DatSo("day", ht.TratDayMm / 10); tt.DatSo("mac_vua", ht.MacVuaTrat); });
                    }
                }
                // Lan can: đoạn nằm trên vế thang tính theo mặt dốc.
                double dai = 0, daiDoc = 0;
                foreach (var lc in t.LanCan)
                    for (int i = 0; i + 1 < lc.Diem.Count; i++)
                    {
                        var a = lc.Diem[i]; var b = lc.Diem[i + 1];
                        double l = (b - a).DoDai;
                        var giua = (a + b) * 0.5;
                        bool trenVe = t.Ve.Any(v => v.Bien.Count >= 3 && TrongDaGiac(v.Bien, giua));
                        if (trenVe) daiDoc += l; else dai += l;
                    }
                if (dai + daiDoc > 1)
                {
                    string vl = t.VatLieuLanCan.Length > 0 ? t.VatLieuLanCan : "thép sơn tĩnh điện";
                    string mt = $"Cung cấp, lắp dựng lan can cầu thang {vl}, cao {So.Gon(t.CaoLanCan)} mm{(t.TayVin.Length > 0 ? ", tay vịn " + t.TayVin : "")}";
                    if (daiDoc > 1) _b.Them(HangMucKt.CauThang, mt, "m", $"{ten} – lan can trên vế thang: {So.M(daiDoc)} (mặt bằng) × {So.D(k, 3)} (dốc)", daiDoc * k / 1000, t.Ma);
                    if (dai > 1) _b.Them(HangMucKt.CauThang, mt, "m", $"{ten} – lan can chiếu nghỉ, mép lỗ sàn: {So.M(dai)}", dai / 1000, t.Ma);
                }
            }
        }

        /// <summary>Tam cấp trước cửa văn phòng: xây bậc gạch đặc (chiếu nghỉ + bậc), lát đá mặt bậc, cổ bậc, chiếu nghỉ.</summary>
        private void TamCap()
        {
            foreach (var tc in Kt.TamCap.Where(t => t.Bien.Count >= 4))
            {
                double w = (tc.Bien[1] - tc.Bien[0]).DoDai, n = tc.SoBac, h = tc.CaoBac, b = tc.RongBac, d = tc.SauChieuNghi;
                string ten = $"Tam cấp cửa {tc.Cua?.Ma}";
                double v = w * (d * n * h + b * h * n * (n - 1) / 2) / 1e9;
                _b.Them(HangMucKt.CauThang, $"Xây bậc tam cấp gạch đặc 6,5x10,5x22, vữa XM mác {_ch.HoanThien.MacVuaXay}", "m3",
                    $"{ten}: rộng {So.M(w)} × (chiếu nghỉ {So.M(d)} × cao {So.M(n * h)} + {n - 1} bậc {So.M(b)} × {So.M(h)} × (1…{n - 1}))", v, "tamcap",
                    tt => tt.DatSo("mac_vua", _ch.HoanThien.MacVuaXay));
                double a = w * (d + (n - 1) * b + n * h) / 1e6;
                _b.Them(HangMucKt.CauThang, _ch.HoanThien.LatBacThang, "m2", $"{ten}: rộng {So.M(w)} × (chiếu nghỉ {So.M(d)} + {n - 1} mặt bậc × {So.M(b)} + {n} cổ bậc × {So.M(h)})", a, "tamcap");
            }
        }

        // ───────────────────────────── vệ sinh ─────────────────────────────

        private static readonly Dictionary<LoaiThietBiVs, string> MoTaTbvs = new()
        {
            [LoaiThietBiVs.XiBet] = "Cung cấp, lắp đặt xí bệt (kèm két nước, vòi xịt, phụ kiện)",
            [LoaiThietBiVs.TieuNam] = "Cung cấp, lắp đặt chậu tiểu nam treo tường (kèm van xả, phụ kiện)",
            [LoaiThietBiVs.Lavabo] = "Cung cấp, lắp đặt chậu rửa lavabo (kèm vòi, xi phông, gương)",
            [LoaiThietBiVs.ChauGiat] = "Cung cấp, lắp đặt chậu rửa, chậu giặt đặt sàn (kèm vòi, phụ kiện)",
            [LoaiThietBiVs.PheuThu] = "Lắp đặt phễu thu sàn vệ sinh inox, cầu chắn rác",
        };

        private void NoiThat()
        {
            foreach (var b in Kt.BanLeTan)
                _b.Them(HangMucKt.NoiThat, $"Gia công, lắp đặt bàn lễ tân gỗ công nghiệp, mặt quầy đá granite, sâu {So.M(BanLeTanDinhVi.Sau)}, cao {So.M(BanLeTanDinhVi.Cao)}", "m",
                    $"{b.Phong} tầng {b.Tang}: 1 bàn dài {So.M(b.Dai)}", b.Dai / 1000, "noithat");
        }

        /// <summary>Thiết bị vệ sinh (bộ, theo mặt bằng bố trí), bàn đá lavabo, vách ngăn compact buồng vệ sinh (kể cả cửa buồng).</summary>
        private void VeSinh()
        {
            foreach (var g in Kt.ThietBiVs.GroupBy(t => t.Loai).OrderBy(g => g.Key))
                foreach (var p in g.GroupBy(t => (t.Tang, t.Phong)).OrderBy(p => p.Key.Tang).ThenBy(p => p.Key.Phong))
                    _b.Them(HangMucKt.VeSinh, MoTaTbvs[g.Key], g.Key == LoaiThietBiVs.PheuThu ? "cái" : "bộ",
                        $"{(p.Key.Phong.Length > 0 ? p.Key.Phong : "Phòng vệ sinh")} tầng {p.Key.Tang}: {p.Count()}", p.Count(), "tbvs");
            foreach (var p in Kt.ThietBiVs.Where(t => t.Loai == LoaiThietBiVs.Lavabo && t.Dai > 0).GroupBy(t => (t.Tang, t.Phong)))
                _b.Them(HangMucKt.VeSinh, "Cung cấp, lắp đặt bàn đá granite đặt chậu lavabo, rộng 600", "m",
                    $"{(p.Key.Phong.Length > 0 ? p.Key.Phong : "Phòng vệ sinh")} tầng {p.Key.Tang}: {string.Join(" + ", p.Select(t => So.M(t.Dai)))}", p.Sum(t => t.Dai) / 1000, "tbvs");
            double cao = _ch.HoanThien.CaoVachVs;
            foreach (var g in Kt.VachVs.GroupBy(v => v.Tang).OrderBy(g => g.Key))
            {
                double l = g.Sum(v => (v.Cuoi - v.Dau).DoDai);
                _b.Them(HangMucKt.VeSinh, "Cung cấp, lắp dựng vách ngăn vệ sinh tấm compact HPL dày 12mm (kể cả chân, phụ kiện inox)", "m2",
                    $"Vách buồng vệ sinh tầng {g.Key}: {g.Count()} tấm, ΣL {So.M(l)} × cao {So.M(cao)}", l * cao / 1e6, "vachvs");
            }
            foreach (var g in Kt.CuaBuong.GroupBy(c => c.Tang).OrderBy(g => g.Key))
                _b.Them(HangMucKt.VeSinh, "Cung cấp, lắp dựng vách ngăn vệ sinh tấm compact HPL dày 12mm (kể cả chân, phụ kiện inox)", "m2",
                    $"Cửa buồng vệ sinh tầng {g.Key}: {g.Count()} cánh × {So.M(g.Average(c => c.Rong))} × cao {So.M(cao - 200)}", g.Sum(c => c.Rong) * (cao - 200) / 1e6, "vachvs");
            if (Kt.ThietBiVs.Count > 0)
                _b.ThongBao.Add($"Vệ sinh: thiết bị đếm theo mặt bằng bố trí; vách compact cao {So.M(cao)} (cấu hình hoanThien.caoVachVs), chưa gồm ống cấp thoát nước (phần cơ điện).");
        }
    }
}
