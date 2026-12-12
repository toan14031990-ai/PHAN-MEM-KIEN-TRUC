using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ "CHI TIẾT MÓNG": mỗi loại móng một mặt bằng (đế/đài, cổ móng, cột, cọc, lưới thép đáy, bu lông neo) và một mặt cắt
    /// (lót, đế, cổ móng, thép đáy, thép cổ + đai, bu lông neo, bản đế, cao độ); mặt cắt giằng móng; bảng thông số móng.</summary>
    public sealed class ChiTietMongKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT MÓNG";
        public ChiTietMongKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] Muc = { 20, 25, 30, 40, 50, 75 };
        protected override int SoMuc => Muc.Length;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;
        private double C => _m.QuyTacKetCau.CotThep.LopBaoVeMong;
        private static readonly int[] TyLeChuan = { 20, 25, 30, 40, 50, 75, 100, 150, 200 };

        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc];
            var ds = new List<Hinh>();
            foreach (var t in KC.LoaiMong)
            {
                int tlMb = TyLeChuan.First(x => x >= tl && Math.Max(t.Bx, t.By) / x <= 140);
                ds.Add(HinhMatBang(t, tlMb));
                ds.Add(HinhMatCat(t, tl));
            }
            if (KC.GiangMong.Count > 0) ds.Add(HinhGiangMong(Math.Max(10, tl / 2)));
            return ds;
        }

        private ChanCotKc? Chan(LoaiMongKc t) => t.ChanCot;

        private Hinh HinhMatBang(LoaiMongKc t, int tl)
        {
            double ex = t.Bx / 2 + 600, ey = t.By / 2 + 600;
            var h = new Hinh { Ten = $"MẶT BẰNG MÓNG {t.Ma}", TyLe = tl, U0 = -ex, U1 = ex, V0 = -ey, V1 = ey, LeTrai = 14, LePhai = 8, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-MONG", -t.Bx / 2, -t.By / 2, t.Bx / 2, t.By / 2);
                if (t.Loai == LoaiMongDinhVi.Bang)
                    foreach (var s in new[] { -1, 1 }) Duong("KC-MONG", -t.Bx / 2, s * t.SuonB / 2, t.Bx / 2, s * t.SuonB / 2);
                // Lưới thép đáy (nét mảnh)
                var (px, bx) = t.ThepX; var (py, by) = t.ThepY;
                if (bx > 0)
                    for (double v = -t.By / 2 + C; v <= t.By / 2 - C + 1; v += bx) Duong("KC-THEP", -t.Bx / 2 + C, v, t.Bx / 2 - C, v);
                if (by > 0 && t.Bx / by < 120)
                    for (double u = -t.Bx / 2 + C; u <= t.Bx / 2 - C + 1; u += by) Duong("KC-THEP", u, -t.By / 2 + C, u, t.By / 2 - C);
                foreach (var (cx, cy) in t.Coc)
                {
                    ChuNhat("KC-COC", cx - t.CanhCoc / 2, cy - t.CanhCoc / 2, cx + t.CanhCoc / 2, cy + t.CanhCoc / 2);
                    Duong("KC-COC", cx - t.CanhCoc / 2, cy - t.CanhCoc / 2, cx + t.CanhCoc / 2, cy + t.CanhCoc / 2);
                    Duong("KC-COC", cx - t.CanhCoc / 2, cy + t.CanhCoc / 2, cx + t.CanhCoc / 2, cy - t.CanhCoc / 2);
                }
                foreach (var (ux, uy) in t.CotTren)
                {
                    if (t.Loai != LoaiMongDinhVi.Bang)
                    {
                        ChuNhat("KC-MONG", ux - t.CoBx / 2, uy - t.CoBy / 2, ux + t.CoBx / 2, uy + t.CoBy / 2);
                        ToChuNhat("KC-HATCH", ux - t.CoBx / 2, uy - t.CoBy / 2, ux + t.CoBx / 2, uy + t.CoBy / 2, MauToMau.GachCheo, 0.8);
                    }
                    var cc = Chan(t);
                    if (cc != null)
                    {
                        ChuNhat("KC-BANMA", ux - cc.BanDeX / 2, uy - cc.BanDeY / 2, ux + cc.BanDeX / 2, uy + cc.BanDeY / 2);
                        foreach (var (bx2, by2) in cc.BuLong) BuLong("KC-BULONG", ux + bx2, uy + by2, cc.DuongKinh);
                    }
                    else ToChuNhat("KC-COT", ux - t.CotBx / 2, uy - t.CotBy / 2, ux + t.CotBx / 2, uy + t.CotBy / 2, MauToMau.Dac);
                    Duong("KT-TRUC", ux - t.Bx / 2 - 300, uy, ux + t.Bx / 2 + 300, uy);
                    Duong("KT-TRUC", ux, uy - t.By / 2 - 300, ux, uy + t.By / 2 + 300);
                }
                // Kích thước
                var dx = new List<double> { -t.Bx / 2, t.Bx / 2 };
                if (t.Loai != LoaiMongDinhVi.Bang) foreach (var (ux, _) in t.CotTren) { dx.Add(ux - t.CoBx / 2); dx.Add(ux + t.CoBx / 2); }
                foreach (var (cx, _) in t.Coc) dx.Add(cx);
                KichThuoc(true, dx.Distinct().ToList(), -t.By / 2 - 250);
                KichThuoc(true, new List<double> { -t.Bx / 2, t.Bx / 2 }, -t.By / 2 - 250 - 7 * hh.TyLe);
                var dy = new List<double> { -t.By / 2, t.By / 2 };
                if (t.Loai != LoaiMongDinhVi.Bang) foreach (var (_, uy) in t.CotTren) { dy.Add(uy - t.CoBy / 2); dy.Add(uy + t.CoBy / 2); }
                else { dy.Add(-t.SuonB / 2); dy.Add(t.SuonB / 2); }
                foreach (var (_, cy) in t.Coc) dy.Add(cy);
                KichThuoc(false, dy.Distinct().ToList(), -t.Bx / 2 - 250);
                KichThuoc(false, new List<double> { -t.By / 2, t.By / 2 }, -t.Bx / 2 - 250 - 7 * hh.TyLe);
                if (bx > 0) Chu($"(1) Φ{px:0}a{bx:0}", 0, -t.By / 2 + C + bx * 1.5, 1.8, CanLe.GiuaDuoi);
                if (by > 0) Chu($"(2) Φ{py:0}a{by:0}", t.Bx / 2 - C - by * 1.5, 0, 1.8, CanLe.GiuaDuoi, 90);
            };
            return h;
        }

        private Hinh HinhMatCat(LoaiMongKc t, int tl)
        {
            var q = _m.QuyTacKetCau;
            double lot = q.Mong.LopLot;
            var cc = Chan(t);
            double coc = t.Loai == LoaiMongDinhVi.Coc ? 1200 : 0;
            double zTop = Math.Max(0, t.ZMat) + (cc != null ? 400 : 600);
            double ey = t.By / 2 + 400;
            var h = new Hinh { Ten = $"MẶT CẮT MÓNG {t.Ma}", TyLe = tl, U0 = -ey, U1 = ey, V0 = t.ZDay - lot - coc - 300, V1 = zTop + 200, LeTrai = 30, LePhai = 34, LeDuoi = 10, LeTren = 4 };
            h.Ve = hh =>
            {
                double zd = t.ZDay, zh = t.ZDay + t.H;
                // Lót
                ChuNhat("KC-BETONG", -t.By / 2 - 100, zd - lot, t.By / 2 + 100, zd);
                ToChuNhat("KC-HATCH", -t.By / 2 - 100, zd - lot, t.By / 2 + 100, zd, MauToMau.GachCheo, 0.6);
                // Đế / đài
                ChuNhat("KC-MONG", -t.By / 2, zd, t.By / 2, zh);
                // Cọc (đoạn cắt)
                foreach (var cy in t.Coc.Select(p => p.Y).Distinct())
                {
                    Da("KC-COC", new[] { (cy - t.CanhCoc / 2, zd + 100), (cy - t.CanhCoc / 2, zd - lot - coc), (cy + t.CanhCoc / 2, zd - lot - coc), (cy + t.CanhCoc / 2, zd + 100) }, false);
                    Duong("KC-COC", cy - t.CanhCoc / 2 - 60, zd - lot - coc + 80, cy + t.CanhCoc / 2 + 60, zd - lot - coc - 80);
                }
                // Cổ móng / sườn băng
                double coB = t.Loai == LoaiMongDinhVi.Bang ? t.SuonB : t.CoBy;
                double coTop = t.Loai == LoaiMongDinhVi.Bang ? Math.Min(t.ZMat, zh + t.SuonH) : t.ZMat;
                double cy0 = t.CotTren.Count == 0 ? 0 : t.CotTren[0].Y;
                ChuNhat("KC-MONG", cy0 - coB / 2, zh, cy0 + coB / 2, coTop);
                // Cột phía trên
                if (cc == null) ChuNhat("KC-COT", cy0 - t.CotBy / 2, coTop, cy0 + t.CotBy / 2, zTop);
                // Mặt đất
                Duong("KT-DAT", -t.By / 2 - 300, 0, cy0 - coB / 2, 0);
                Duong("KT-DAT", cy0 + coB / 2, 0, t.By / 2 + 300, 0);
                // Thép đáy: thanh (1) theo phương cắt (đường), (2) vuông góc (chấm)
                var (px, bx) = t.ThepX; var (py, by) = t.ThepY;
                double zb = zd + C;
                Da("KC-THEP", new[] { (-t.By / 2 + C, zb + 10 * px), (-t.By / 2 + C, zb), (t.By / 2 - C, zb), (t.By / 2 - C, zb + 10 * px) }, false);
                if (bx > 0) for (double u = -t.By / 2 + C + bx / 2; u < t.By / 2 - C; u += bx) Cham("KC-THEP", u, zb + px / 2 + py / 2, py / 2);
                // Thép cổ móng + đai
                if (t.Loai != LoaiMongDinhVi.Bang && _m.KetCau.ThepTietDien.TryGetValue("CO-" + t.Ma, out var co))
                {
                    double a = cy0 - coB / 2 + C, b = cy0 + coB / 2 - C;
                    foreach (var u in new[] { a, b })
                    {
                        double moc = u < cy0 ? 20 * co.PhiCot : -20 * co.PhiCot;
                        Da("KC-THEP", new[] { (u - moc, zb + px), (u, zb + px), (u, t.ZMat - C) }, false);
                    }
                    for (double z = zh + 50; z < t.ZMat - C; z += 150) Duong("KC-THEP-DAI", a, z, b, z);
                    Chu($"(3) {t.ThepCo.So}Φ{t.ThepCo.Phi:0}", b + 0.6 * hh.TyLe, (zh + t.ZMat) / 2 + 300, 1.8, CanLe.TraiGiua);
                    Chu($"(4) Φ{q.CotThep.DaiPhi:0}a150", b + 0.6 * hh.TyLe, (zh + t.ZMat) / 2 - 300, 1.8, CanLe.TraiGiua);
                }
                if (bx > 0) Chu($"(1) Φ{px:0}a{bx:0}", 0, zb + 1.2 * hh.TyLe + 10 * px, 1.8, CanLe.GiuaDuoi);
                // Bu lông neo + bản đế
                if (cc != null)
                {
                    double l = cc.ChieuDaiNeo;
                    foreach (var u in cc.BuLong.Select(p => p.Y).Distinct())
                    {
                        double y = cy0 + u;
                        double day = Math.Max(t.ZMat - l, zh + 50);
                        Da("KC-BULONG", new[] { (y, t.ZMat + 50 + cc.BanDeDay + 60), (y, day), (y + (u < 0 ? -4 : 4) * cc.DuongKinh, day) }, false);
                    }
                    ChuNhat("KC-BANMA", cy0 - cc.BanDeY / 2, t.ZMat + 50, cy0 + cc.BanDeY / 2, t.ZMat + 50 + cc.BanDeDay);
                    ToChuNhat("KC-HATCH", cy0 - cc.BanDeY / 2, t.ZMat, cy0 + cc.BanDeY / 2, t.ZMat + 50, MauToMau.LuoiCheo, 0.6);
                    ChuNhat("KC-COT", cy0 - t.CotBy / 2, t.ZMat + 50 + cc.BanDeDay, cy0 + t.CotBy / 2, zTop);
                    GhiChu($"{cc.SoBuLong}M{cc.DuongKinh:0} L={Math.Round((l + 50 + cc.BanDeDay + 60 + 4 * cc.DuongKinh) / 10) * 10:0} ({q.ChanCot.MacBuLong})", cy0 + cc.BuLong.Max(p => p.Y), t.ZMat - l * 0.4);
                    GhiChu($"Bản đế PL{cc.BanDeDay:0}x{cc.BanDeX:0}x{cc.BanDeY:0}; vữa không co ngót 50", cy0 + cc.BanDeY / 2, t.ZMat + 50 + cc.BanDeDay / 2);
                }
                GhiChu($"Bê tông lót B7,5 dày {lot:0}", t.By / 2 + 50, zd - lot / 2);
                if (t.Loai == LoaiMongDinhVi.Coc) GhiChu($"Cọc BTCT {t.CanhCoc:0}x{t.CanhCoc:0}, L={t.DaiCoc / 1000:0.#} m, ngàm vào đài 100", t.Coc.Max(p => p.Y) + t.CanhCoc / 2, zd - lot - coc / 2);
                VeGhiChu(t.By / 2 + 1000, t.ZDay - lot - coc, zTop, 30);
                // Kích thước, cao độ
                KichThuoc(true, new List<double> { -t.By / 2, cy0 - coB / 2, cy0 + coB / 2, t.By / 2 }, zd - lot - coc - 150);
                KichThuoc(false, new List<double> { zd, zh, coTop }, -t.By / 2 - 250);
                MocCaoDo(-t.By / 2, zd, CaoDo(zd), -t.By / 2 - 250 - 8 * hh.TyLe);
                MocCaoDo(cy0 - coB / 2, coTop, CaoDo(coTop), -t.By / 2 - 250 - 8 * hh.TyLe);
                if (Math.Abs(coTop) > 3.2 * hh.TyLe) MocCaoDo(-t.By / 2 - 300, 0, "±0.000", -t.By / 2 - 250 - 8 * hh.TyLe);
            };
            return h;
        }

        private Hinh HinhGiangMong(int tl)
        {
            var td = KC.GiangMongTd;
            double z = _m.QuyTacKetCau.Mong.CaoDoDinhGiangMong;
            var h = new Hinh { Ten = "MẶT CẮT GIẰNG MÓNG DGM", TyLe = tl, U0 = -td.B / 2 - 300, U1 = td.B / 2 + 300, V0 = z - td.H - 300, V1 = Math.Max(0, z) + 200, LeTrai = 26, LePhai = 30, LeDuoi = 10, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-MONG", -td.B / 2, z - td.H, td.B / 2, z);
                Duong("KT-DAT", -td.B / 2 - 250, 0, td.B / 2 + 250, 0);
                if (KC.ThepTietDien.TryGetValue("DGM", out var t))
                {
                    double c = 30;
                    ChuNhat("KC-THEP-DAI", -td.B / 2 + c, z - td.H + c, td.B / 2 - c, z - c);
                    for (int i = 0; i < t.SoThanhDuoi; i++) Cham("KC-THEP", -td.B / 2 + c + t.PhiDuoi / 2 + 8 + i * (td.B - 2 * c - t.PhiDuoi - 16) / Math.Max(1, t.SoThanhDuoi - 1), z - td.H + c + 8 + t.PhiDuoi / 2, t.PhiDuoi / 2);
                    for (int i = 0; i < t.SoThanhTren; i++) Cham("KC-THEP", -td.B / 2 + c + t.PhiTren / 2 + 8 + i * (td.B - 2 * c - t.PhiTren - 16) / Math.Max(1, t.SoThanhTren - 1), z - c - 8 - t.PhiTren / 2, t.PhiTren / 2);
                    GhiChu($"{t.SoThanhTren}Φ{t.PhiTren:0}", td.B / 2 - c - 10, z - c - 10);
                    GhiChu($"{t.SoThanhDuoi}Φ{t.PhiDuoi:0}", td.B / 2 - c - 10, z - td.H + c + 10);
                    GhiChu($"Đai Φ{t.PhiDai:0}a200", td.B / 2 - c, z - td.H / 2);
                    VeGhiChu(td.B / 2 + 150, z - td.H, z, 20);
                }
                KichThuoc(true, new List<double> { -td.B / 2, td.B / 2 }, z - td.H - 150);
                KichThuoc(false, new List<double> { z - td.H, z }, -td.B / 2 - 120);
                MocCaoDo(-td.B / 2, z, CaoDo(z), -td.B / 2 - 120 - 7 * hh.TyLe);
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var hang = new List<string[]> { new[] { "MÃ", "N (kN)", "M (kNm)", "p tb / max (kPa)", "THÉP ĐÁY", "THÉP CỔ", "BU LÔNG" } };
            foreach (var t in KC.LoaiMong)
                hang.Add(new[]
                {
                    t.Ma, So(t.NTinhToan, "0"), So(t.MTinhToan, "0"),
                    t.Loai == LoaiMongDinhVi.Coc ? $"{t.Coc.Count} cọc" + (t.PCocMax > 0 ? $", Pmax {So(t.PCocMax, "0")} kN" : "") : $"{So(t.ApLucTb, "0")} / {So(t.ApLucMax, "0")}",
                    $"Φ{t.ThepX.Phi:0}a{t.ThepX.Buoc:0}", t.Loai == LoaiMongDinhVi.Bang ? "sườn" : $"{t.ThepCo.So}Φ{t.ThepCo.Phi:0}",
                    t.ChanCot != null ? $"{t.ChanCot.SoBuLong}M{t.ChanCot.DuongKinh:0}" : "thép chờ",
                });
            var ds = new List<BangChuanBi> { Bang(KC.MongDaTinh ? "THÔNG SỐ MÓNG (ĐÃ TÍNH)" : "THÔNG SỐ MÓNG (SƠ BỘ)", new double[] { 14, 20, 20, 33, 28, 30, 30 }, new[] { true, true, true, true, true, true, true }, hang) };
            var q = _m.QuyTacKetCau;
            ds.Add(BangGhiChu(new[]
            {
                KC.MongDaTinh
                    ? $"N, |M|: nội lực tính toán lớn nhất tại chân cột (bao tổ hợp của bộ giải khung, quy về đáy móng); p tb ≤ R = {So(KC.SucChiuTai, "0")} kPa, p max ≤ 1,2R ({KC.CanCuSucChiuTai})."
                    : $"N, M: tải chân cột sơ bộ (diện chịu tải, cầu trục, gió) theo ket_cau.json → taiSoBo; p tb ≤ R = {So(KC.SucChiuTai, "0")} kPa, p max ≤ 1,2R ({KC.CanCuSucChiuTai}).",
                $"Bê tông {q.Thep.CapBeTong}; thép Φ < 10 {q.CotThep.MacThepDai}, Φ ≥ 10 {q.CotThep.MacThepChu}; lớp bảo vệ thép đáy {C:0}, cổ móng {C:0}.",
                "Thép đáy hai phương (1)(2) đặt lưới, đầu thanh bẻ móc 10Φ; thép cổ (3) chân bẻ 20Φ tựa lên lưới đáy; đai cổ (4) a150.",
                Thep ? $"Bu lông neo đặt bằng khung định vị (dưỡng) trước khi đổ bê tông cổ móng; sai số tim ≤ 3 mm, cao độ đầu bu lông ±5 mm." : "Cột BTCT: thép chờ cột neo vào cổ móng ≥ 30Φ, nối chồng với thép cột.",
                KC.MongDaTinh
                    ? "Hố móng đào đến cao độ đáy lót; gặp nền khác mô tả địa chất thì báo thiết kế. Kích thước, thép đáy theo thuyết minh tính toán móng; thép cổ móng, bu lông neo theo cấu tạo."
                    : "Hố móng đào đến cao độ đáy lót; gặp nền khác mô tả địa chất thì báo thiết kế. Kích thước là SƠ BỘ, kiểm tra lại với nội lực chân cột của bộ giải.",
            }));
            return ds;
        }
    }
}
