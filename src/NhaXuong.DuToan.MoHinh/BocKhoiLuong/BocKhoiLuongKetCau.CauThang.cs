using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.DuToan.MoHinh.BocKhoiLuong
{
    public sealed partial class BocKhoiLuongKetCau
    {
        /// <summary>Bê tông của cấu kiện chưa có bảng thống kê thép (sàn xưởng tầng, dốc xe, cầu thang): cốt thép tính sơ bộ theo hàm lượng.</summary>
        private readonly List<(NhomThep Nhom, string Ten, double M3, double Cao, double KgM3)> _hamLuong = new();

        private void GhiHamLuong(NhomThep n, string ten, double m3, double cao, double? kgM3 = null)
        {
            double k = kgM3 ?? n switch { NhomThep.San => _c.HamLuongThepSan, NhomThep.Cot => _c.HamLuongThepCot, _ => _c.HamLuongThepDam };
            if (m3 > 1e-6 && k > 0) _hamLuong.Add((n, ten, m3, cao, k));
        }

        private void CotThepHamLuong()
        {
            foreach (var g in _hamLuong.GroupBy(h => (h.Nhom, LaCauThang: h.Ten.StartsWith("Cầu thang"), Cao28: h.Cao > 6)))
            {
                var (nhom, laThang, cao28) = g.Key;
                string ten = laThang ? "cầu thang" : nhom switch { NhomThep.San => "sàn mái, sàn", NhomThep.Cot => "cột, trụ", _ => "xà dầm, giằng" };
                double d = nhom is NhomThep.San ? 10 : 16;
                string lop = Lop(d, nhom);
                string mt = $"Sản xuất, lắp dựng cốt thép {ten}, đường kính {lop}, cao {(cao28 ? "≤28m" : "≤6m")}";
                double cao = g.Max(h => h.Cao);
                foreach (var h in g)
                    _b.Them(HangMucKc.Btct, mt, "tấn",
                        $"{h.Ten}: {So.D(h.M3, 3)} m³ bê tông × {So.Gon(h.KgM3)} kg/m³ (SƠ BỘ theo hàm lượng, chưa có bảng thống kê thép)", h.M3 * h.KgM3 / 1000, "HAMLUONG",
                        tt => { tt.DatSo("d", d); tt.DatSo("cao", cao); });
            }
            if (_hamLuong.Count > 0)
                _b.ThongBao.Add("Cốt thép sàn xưởng tầng, dốc xe, cầu thang: SƠ BỘ theo hàm lượng kg/m³ (cấu hình ketCau.hamLuongThepSan/Dam/Cot/CauThang); thay bằng bảng thống kê thép khi có bản vẽ chi tiết.");
        }

        private static double DienTich(IReadOnlyList<Diem2> p)
        {
            double a = 0;
            for (int i = 0; i < p.Count; i++) { var u = p[i]; var v = p[(i + 1) % p.Count]; a += u.X * v.Y - v.X * u.Y; }
            return Math.Abs(a) / 2;
        }

        /// <summary>Cầu thang BTCT: bản thang (theo mặt dốc) + bậc + chiếu nghỉ; ván khuôn đáy bản, chiếu nghỉ, cổ bậc; cốt thép theo hàm lượng.
        /// Cầu thang thép: khối lượng thép ước theo chiều dài limông + bậc thép tấm.</summary>
        private void CauThangBtct()
        {
            foreach (var t in _m.KienTruc.CauThang)
            {
                string ten = $"Cầu thang {t.Ma} (tầng {t.TangChan}→{t.TangDinh})";
                double cao = t.ZDinh / 1000, k = t.B > 0 ? Math.Sqrt(1 + t.H * t.H / (t.B * t.B)) : 1;
                if (t.VatLieu != VatLieuCauThang.Btct)
                {
                    ThepCauThang(t, ten, k);
                    continue;
                }
                double day = t.DayBanThang > 0 ? t.DayBanThang : 120;
                string mt = $"Bê tông bản thang, chiếu nghỉ cầu thang, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}";
                string mtVk = "Ván khuôn sàn bản thang, chiếu nghỉ, cổ bậc cầu thang (vận dụng ván khuôn sàn), ván khuôn công nghiệp";
                double vTong = 0;
                for (int i = 0; i < t.Ve.Count; i++)
                {
                    var ve = t.Ve[i];
                    double lb = ve.Xoan ? Math.Abs(t.GocMoiBac) * Math.PI / 180 * (t.R0 + t.R1) / 2 * ve.SoBac : ve.ChieuDaiMatBang;
                    double rong = ve.Xoan ? t.R1 - t.R0 : t.RongVe, lin = lb * k;
                    double vBan = rong * lin * day / 1e9, vBac = rong * ve.SoBac * t.H * t.B / 2 / 1e9;
                    _b.Them(HangMucKc.Btct, mt, "m3", $"{ten} vế {i + 1}: bản {So.M(rong)} × {So.M(lb)} × {So.D(k, 3)} (dốc) × dày {So.M(day)}", vBan, "CAUTHANG", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                    _b.Them(HangMucKc.Btct, mt, "m3", $"{ten} vế {i + 1}: {ve.SoBac} bậc × {So.M(rong)} × {So.M(t.H)} × {So.M(t.B)} / 2", vBac, "CAUTHANG", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                    _b.Them(HangMucKc.Btct, mtVk, "m2", $"{ten} vế {i + 1}: đáy bản {So.M(rong)} × {So.M(lin)} + cổ bậc {ve.SoBac} × {So.M(rong)} × {So.M(t.H)}",
                        (rong * lin + ve.SoBac * rong * t.H) / 1e6, "CAUTHANG", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                    vTong += vBan + vBac;
                }
                foreach (var cn in t.ChieuNghi.Where(c => !c.LaChieuToi && c.Bien.Count >= 3))
                {
                    double a = DienTich(cn.Bien), d = cn.Day > 0 ? cn.Day : day;
                    _b.Them(HangMucKc.Btct, mt, "m3", $"{ten} chiếu nghỉ ({So.M(cn.Z)}): {So.D(a / 1e6)} m² × dày {So.M(d)}", a * d / 1e9, "CAUTHANG", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                    _b.Them(HangMucKc.Btct, mtVk, "m2", $"{ten} chiếu nghỉ ({So.M(cn.Z)}): {So.D(a / 1e6)} m²", a / 1e6, "CAUTHANG", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                    vTong += a * d / 1e9;
                }
                if (!Kc.ThepThang.Any(x => x.Dot.Contains(t))) GhiHamLuong(NhomThep.San, ten, vTong, cao, _c.HamLuongThepCauThang);
            }
            if (_m.KienTruc.CauThang.Count > 0)
                _b.ThongBao.Add("Cầu thang: bản thang theo mặt dốc, bậc tam giác, chiếu nghỉ theo mặt bằng; dầm chiếu nghỉ, limông, cột chống chưa tách riêng (SƠ BỘ).");
        }

        /// <summary>Cầu thang thép (bản / xương cá): limông hoặc dầm giữa theo chiều dài vế (mặt dốc) + bậc thép tấm, khối lượng SƠ BỘ.</summary>
        private void ThepCauThang(CauThangDinhVi t, string ten, double k)
        {
            // Limông coi như thép chữ C dày 6 mm (mô hình chỉ có H × B).
            double kgLimong = t.Limong.H > 0 ? (t.Limong.H + 2 * t.Limong.B) * 6 * 7.85e-3 : 25;
            int soLimong = t.VatLieu == VatLieuCauThang.ThepXuongCa ? 1 : 2;
            double dayBac = t.DayBacThep > 0 ? t.DayBacThep : 4;
            double kgTong = 0;
            var dg = new List<(string, double)>();
            for (int i = 0; i < t.Ve.Count; i++)
            {
                var ve = t.Ve[i];
                double lin = ve.ChieuDaiMatBang * k / 1000;
                double kgL = soLimong * lin * kgLimong;
                double kgB = ve.SoBac * t.RongVe / 1000 * (t.B + t.H) / 1000 * dayBac * 7.85;
                dg.Add(($"{ten} vế {i + 1}: limông {t.Limong.Ten} {soLimong} × {So.D(lin)} m × {So.D(kgLimong, 1)} kg/m (coi như C dày 6) = {So.D(kgL, 1)} kg; bậc thép tấm {ve.SoBac} × {So.M(t.RongVe)} × ({So.M(t.B)} + {So.M(t.H)}) × {So.Gon(dayBac)} mm = {So.D(kgB, 1)} kg", (kgL + kgB) / 1000));
                kgTong += kgL + kgB;
            }
            foreach (var (nd, v) in dg)
            {
                _b.Them(HangMucKc.ThepMai, "Sản xuất xà, dầm, giằng thép (cầu thang thép: limông, bậc thép tấm)", "tấn", nd, v, "CAUTHANG");
                _b.Them(HangMucKc.ThepMai, "Lắp dựng xà, dầm, giằng thép (cầu thang thép)", "tấn", nd, v, "CAUTHANG");
            }
            _b.ThongBao.Add($"{ten} bằng thép: khối lượng SƠ BỘ theo limông + bậc thép tấm, chưa gồm chiếu nghỉ thép, bản mã ({So.D(kgTong, 0)} kg).");
        }
    }
}
