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
        private static readonly int[] Muc = { 20, 25, 30, 40, 50, 75, 100 };
        protected override int SoMuc => Muc.Length;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;
        private double C => _m.QuyTacKetCau.CotThep.LopBaoVeMong;
        private static readonly int[] TyLeChuan = { 20, 25, 30, 40, 50, 75, 100, 125, 150, 200, 250 };

        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc];
            var ds = new List<Hinh>();
            foreach (var t in KC.LoaiMong)
            {
                int tlMb = TyLeChuan.First(x => x >= tl && Math.Max(t.Bx, t.By) / x <= 160);
                ds.Add(HinhMatBang(t, tlMb));
                ds.Add(HinhMatCat(t, tl));
            }
            if (KC.GiangMong.Count > 0) ds.Add(HinhGiangMong(Math.Max(10, tl / 2)));
            return ds;
        }

        private double Lot => _m.QuyTacKetCau.Mong.LopLot;
        /// <summary>Tiết diện cột đứng trên loại móng này (để vẽ cột bị cắt đúng hình chữ I).</summary>
        private TietDienKc? CotCua(LoaiMongKc t) => KC.Cot.Select(c => c.TietDien).FirstOrDefault(d => Math.Abs(d.H - t.CotBy) < 1 && Math.Abs(d.B - t.CotBx) < 1);

        // ───────────── mặt bằng ─────────────
        private Hinh HinhMatBang(LoaiMongKc t, int tl)
        {
            double a = t.Bx / 2, b = t.By / 2; bool bang = t.Loai == LoaiMongDinhVi.Bang;
            var h = OHinh($"MẶT BẰNG MÓNG {t.Ma}", tl, -a, -b, a, b, 2, 2);
            h.LePhai -= 6;
            h.Ve = hh =>
            {
                var (px, bx) = t.ThepX; var (py, by) = t.ThepY; double tim = 3 * tl;
                // Lưới thép đáy chỉ vẽ ở một góc cho thoáng, trong phạm vi nét lượn
                double gu = -a + Math.Min(a * 0.8, Math.Max(4 * by, 14 * tl)), gv = -b + Math.Min(b * 0.8, Math.Max(4 * bx, 14 * tl));
                double Buoc(double buoc) => buoc * Math.Max(1, Math.Ceiling(1.3 * tl / Math.Max(buoc, 1)));
                double Lech(int i) => (i % 2 == 0 ? 0 : 1.5) * tl;
                if (bx > 0) { int i = 0; for (double v = -b + C; v <= gv; v += Buoc(bx)) Duong("KC-THEP", -a + C, v, gu - Lech(i++), v); }
                if (by > 0) { int i = 0; for (double u = -a + C; u <= gu; u += Buoc(by)) Duong("KC-THEP", u, -b + C, u, gv - Lech(i++)); }
                ChuNhat("KC-MONG", -a, -b, a, b);
                if (bang)
                {
                    ToChuNhat("KC-HATCH", -a, -t.SuonB / 2, a, t.SuonB / 2, MauToMau.GachCheo, 1.6);
                    foreach (var s in new[] { -1, 1 }) Duong("KC-MONG", -a, s * t.SuonB / 2, a, s * t.SuonB / 2);
                }
                foreach (var (cx, cy) in t.Coc)
                {
                    double c = t.CanhCoc / 2;
                    if (t.CocTron) { Tron("KC-MONG-KHUAT", cx, cy, c); Tron("KC-MONG-KHUAT", cx, cy, c - CocLyTam.Chon(t.CanhCoc).Day); } else ChuNhat("KC-MONG-KHUAT", cx - c, cy - c, cx + c, cy + c);
                    Duong(LopTim, cx - c - tl, cy, cx + c + tl, cy); Duong(LopTim, cx, cy - c - tl, cx, cy + c + tl);
                }
                var cc = t.ChanCot; var td = CotCua(t);
                foreach (var (ux, uy) in t.CotTren)
                {
                    double ox = t.CoBx / 2, oy = t.CoBy / 2;
                    if (!bang) ChuNhat("KC-MONG", ux - ox, uy - oy, ux + ox, uy + oy);
                    if (cc != null)
                    {
                        ChuNhat("KC-BANMA", ux - cc.BanDeX / 2, uy - cc.BanDeY / 2, ux + cc.BanDeX / 2, uy + cc.BanDeY / 2);
                        foreach (var (qx, qy) in cc.BuLong) { double r = Math.Max(cc.DuongKinh * 0.87, 0.5 * tl); Tron("KC-BULONG", ux + qx, uy + qy, r); }
                    }
                    if (td != null && Thep) ChuICat("KC-COT", td, ux, uy + td.H / 2, td.H);
                    else
                    {
                        double kx = t.CotBx / 2, ky = t.CotBy / 2; var vien = new[] { (ux - kx, uy - ky), (ux + kx, uy - ky), (ux + kx, uy + ky), (ux - kx, uy + ky) };
                        To("KC-HATCH", vien, MauToMau.GachCheo, 0.8); Da("KC-COT", vien);
                    }
                    Duong(LopTim, ux, -b - tim, ux, b + tim);
                }
                foreach (var y in t.CotTren.Select(p => p.Y).Distinct()) Duong(LopTim, -a - tim, y, a + tim, y);

                if (by > 0) GhiChu($"(2) Φ{py:0}a{by:0}", -a + C + Buoc(by) * Math.Floor((gu + a - C) / Buoc(by)), gv - 4 * tl);
                if (bx > 0) GhiChu($"(1) Φ{px:0}a{bx:0}", gu - 3 * tl, -b + C);
                var (tx, ty) = t.CotTren.Count > 0 ? t.CotTren[t.CotTren.Count - 1] : (0, 0);
                if (bang) GhiChu($"Sườn móng {t.SuonB:0}x{t.SuonH:0}", a * 0.8, t.SuonB / 4);
                else GhiChu($"Cổ móng {t.CoBx:0}x{t.CoBy:0}", tx + t.CoBx / 2, ty + t.CoBy * 0.4);
                if (cc != null) GhiChu($"Bản đế {cc.BanDeX:0}x{cc.BanDeY:0}, {cc.SoBuLong}M{cc.DuongKinh:0}", tx + cc.BanDeX / 2, ty - cc.BanDeY * 0.3);
                else GhiChu($"Cột {t.CotBx:0}x{t.CotBy:0}", tx + t.CotBx / 2, ty - t.CotBy * 0.25);
                if (t.Coc.Count > 0) { var c = t.Coc.OrderByDescending(q => q.X).ThenByDescending(q => q.Y).First(); GhiChu($"{t.Coc.Count} cọc {t.CoCoc}", c.X + t.CanhCoc / 2, c.Y + t.CanhCoc / 4); }
                VeGhiChu(a + 10 * tl, hh.V0, hh.V1, RongGhiChu - 6);

                // Kích thước: chuỗi trong là vị trí cổ móng, cọc; chuỗi ngoài là kích thước đế
                IEnumerable<double> Chuoi(double m, IEnumerable<double> tam, double co, IEnumerable<double> coc) =>
                    new[] { -m, m }.Concat(t.Coc.Count > 0 ? coc : tam.SelectMany(z => new[] { z - co / 2, z + co / 2 }));
                KtDuoi(bang ? new[] { -a, a }.Concat(t.CotTren.Select(p => p.X)) : Chuoi(a, t.CotTren.Select(p => p.X), t.CoBx, t.Coc.Select(p => p.X))); KtDuoi(new[] { -a, a }, 1);
                KtTrai(bang ? new[] { -b, -t.SuonB / 2, t.SuonB / 2, b } : Chuoi(b, t.CotTren.Select(p => p.Y), t.CoBy, t.Coc.Select(p => p.Y))); KtTrai(new[] { -b, b }, 1);
            };
            return h;
        }

        // ───────────── mặt cắt ─────────────
        private Hinh HinhMatCat(LoaiMongKc t, int tl)
        {
            var q = _m.QuyTacKetCau; var cc = t.ChanCot; double lot = Lot, b = t.By / 2;
            bool bang = t.Loai == LoaiMongDinhVi.Bang;
            double zd = t.ZDay, zh = zd + t.H;
            double coB = bang ? t.SuonB : t.CoBy, coTop = bang ? Math.Min(t.ZMat, zh + t.SuonH) : t.ZMat, cy0 = t.CotTren.Count == 0 ? 0 : t.CotTren[0].Y;
            double zTop = Math.Max(0, coTop) + (cc != null ? 450 : 550);
            // Đoạn cọc vẽ ra đủ dài để cột ghi chú không tràn xuống tên hình khi tỷ lệ nhỏ.
            double coc = t.Loai == LoaiMongDinhVi.Coc ? Math.Max(700, 56 * tl - (zTop - zd + lot)) : 0;
            var h = OHinh($"MẶT CẮT MÓNG {t.Ma}", tl, -b - 100, zd - lot - coc, b + 100, zTop, 1, 2, 17);
            h.Ve = hh =>
            {
                double c0 = cy0 - coB / 2, c1 = cy0 + coB / 2, zb = zd + C;
                LotCat(-b - 100, zd - lot, b + 100, zd);
                // Cọc ngàm vào đài 100
                foreach (var y in t.Coc.Select(p => p.Y).Distinct())
                {
                    double r = t.CanhCoc / 2, d0 = zd - lot - coc;
                    if (t.CocTron)
                    {
                        // Cọc rỗng: cắt qua hai thành, lòng cọc lấp bê tông đoạn đầu
                        double w = r - CocLyTam.Chon(t.CanhCoc).Day;
                        BeTongCat(new[] { (y - r, d0), (y - w, d0), (y - w, zd + 100), (y - r, zd + 100) });
                        BeTongCat(new[] { (y + w, d0), (y + r, d0), (y + r, zd + 100), (y + w, zd + 100) });
                        foreach (var x in new[] { -w, w }) Duong("KC-COC", y + x, d0, y + x, zd + 100);
                    }
                    else BeTongCat(new[] { (y - r, d0), (y + r, d0), (y + r, zd + 100), (y - r, zd + 100) });
                    Da("KC-COC", new[] { (y - r, d0), (y - r, zd + 100), (y + r, zd + 100), (y + r, d0) }, false); NetCat(y - r, y + r, d0);
                }
                // Đế và cổ móng đổ liền khối cùng ký hiệu bê tông
                var bt = new[] { (-b, zd), (b, zd), (b, zh), (c1, zh), (c1, coTop), (c0, coTop), (c0, zh), (-b, zh) };
                BeTongCat(bt); Da("KC-MONG", bt);
                MatDat(-b - 100 - 2 * tl, c0, 0); MatDat(c1, b + 100 + 2 * tl, 0);
                // Thép đáy: (1) nằm trong mặt cắt, (2) vuông góc
                var (px, bx) = t.ThepX; var (py, by) = t.ThepY;
                Da("KC-THEP", new[] { (-b + C, zb + 10 * py), (-b + C, zb), (b - C, zb), (b - C, zb + 10 * py) }, false);
                if (bx > 0) for (double u = -b + C + bx / 2; u < b - C; u += bx) Cham("KC-THEP", u, zb + Math.Max(px, 0.7 * tl), px / 2);
                GhiChu($"(2) Φ{py:0}a{by:0}, bẻ móc 10Φ", b - C, zb + 6 * py);
                if (bx > 0) GhiChu($"(1) Φ{px:0}a{bx:0}", -b + C + bx / 2 + bx * Math.Floor((2 * (b - C) - bx / 2 - 1) / bx), zb + Math.Max(px, 0.7 * tl));
                if (!bang && KC.ThepTietDien.TryGetValue("CO-" + t.Ma, out var co))
                {
                    double t0 = c0 + C, t1 = c1 - C, zv = zb + Math.Max(px + py, 1.4 * tl);
                    foreach (int s in new[] { -1, 1 }) { double u = s < 0 ? t0 : t1; Da("KC-THEP", new[] { (u + s * 20 * co.PhiCot, zv), (u, zv), (u, coTop - C) }, false); }
                    for (double z = zh + 50; z < coTop - C; z += 150) Duong("KC-THEP-DAI", t0, z, t1, z);
                    GhiChu($"(3) {t.ThepCo.So}Φ{t.ThepCo.Phi:0} thép cổ móng", t1, zh + (coTop - zh) * 0.62);
                    GhiChu($"(4) đai Φ{q.CotThep.DaiPhi:0}a150", (t1 + cy0) / 2, zh + 50 + 150 * Math.Floor((coTop - C - zh - 50) * 0.3 / 150));
                }
                if (bang) GhiChu($"Sườn móng {t.SuonB:0}x{t.SuonH:0}, đáy {t.By:0}x{t.H:0}", c1, (zh + coTop) / 2);
                if (cc != null)
                {
                    double l = cc.ChieuDaiNeo, v2 = coTop + 50 + cc.BanDeDay; var td = CotCua(t); double hc = t.CotBy / 2, tf = td?.Tf ?? 12;
                    if (cc.CoSuonDe && td != null)
                    {
                        double hs = Math.Min(cc.SuonCao, zTop - v2 - 20);
                        foreach (int s in new[] { -1, 1 }) Da("KC-BANMA", new[] { (cy0 + s * hc, v2 + hs), (cy0 + s * (hc + 20), v2 + hs), (cy0 + s * cc.BanDeY / 2, v2 + Math.Min(60, hs)), (cy0 + s * cc.BanDeY / 2, v2) }, false);
                        foreach (var u in cc.SuonBungTai(td.H - 2 * td.Tf)) ChuNhat("KC-BANMA", cy0 + u - cc.SuonDay / 2, v2, cy0 + u + cc.SuonDay / 2, v2 + hs);
                    }
                    if (cc.CoChot) ThepCat("KC-BANMA", cy0 - (cc.Xoay ? cc.ChotRong : cc.ChotDay) / 2, coTop + 50 - cc.ChotCao, cy0 + (cc.Xoay ? cc.ChotRong : cc.ChotDay) / 2, coTop + 50);
                    foreach (var u in cc.BuLong.Select(p => p.Y).Distinct().OrderBy(y => y))
                    {
                        double day = Math.Max(coTop - l, zb + 60);
                        BuLongNeo(cy0 + u, day, v2, cc.DuongKinh);
                        Duong("KC-BULONG", cy0 + u, day, cy0 + u + (u < 0 ? -4 : 4) * cc.DuongKinh, day);
                    }
                    VuaCat(cy0 - cc.BanDeY / 2, coTop, cy0 + cc.BanDeY / 2, coTop + 50); ChuNhat("KC-BANMA", cy0 - cc.BanDeY / 2, coTop, cy0 + cc.BanDeY / 2, coTop + 50);
                    ThepCat("KC-COT", cy0 - cc.BanDeY / 2, coTop + 50, cy0 + cc.BanDeY / 2, v2);
                    ThepCat("KC-COT", cy0 - hc, v2, cy0 - hc + tf, zTop); ThepCat("KC-COT", cy0 + hc - tf, v2, cy0 + hc, zTop); NetCat(cy0 - hc, cy0 + hc, zTop);
                    if (td != null) GhiChu($"Cột {td.Ten}", cy0 + hc, zTop - 100);
                    GhiChu($"Bản đế PL{cc.BanDeDay:0}x{cc.BanDeX:0}x{cc.BanDeY:0}, vữa không co ngót 50", cy0 + cc.BanDeY / 2, coTop + 50 + cc.BanDeDay / 2);
                    GhiChu($"{cc.SoBuLong}M{cc.DuongKinh:0} L={cc.DaiThanhNeo:0} ({q.ChanCot.MacBuLong})", cy0 + cc.BuLong.Max(p => p.Y) + cc.DuongKinh / 2, coTop - l * 0.2);
                }
                else
                {
                    double r = t.CotBy / 2; var cot = new[] { (cy0 - r, coTop), (cy0 + r, coTop), (cy0 + r, zTop), (cy0 - r, zTop) };
                    BeTongCat(cot); Da("KC-COT", new[] { (cy0 - r, zTop), (cy0 - r, coTop), (cy0 + r, coTop), (cy0 + r, zTop) }, false); NetCat(cy0 - r, cy0 + r, zTop);
                    GhiChu($"Cột {t.CotBx:0}x{t.CotBy:0}", cy0 + r, zTop - 150);
                }
                GhiChu($"Bê tông lót B7,5 dày {lot:0}", b + 100, zd - lot / 2);
                if (t.Coc.Count > 0) GhiChu($"{t.TenCoc}, L={t.DaiCoc / 1000:0.#} m, ngàm vào đài 100", t.Coc.Max(p => p.Y) + t.CanhCoc / 2, zd - lot - coc * 0.2);
                GhiChuPhai();
                KtDuoi(t.Coc.Count > 0 ? new[] { -b, b }.Concat(t.Coc.Select(p => p.Y)) : new[] { -b, c0, c1, b }); KtDuoi(new[] { -b, b }, 1);
                KtTrai(new[] { zd - lot, zd, zh, coTop });
                double uCd = hh.U0 - 14 * tl;
                MocCaoDo(-b, zd, CaoDo(zd), uCd); MocCaoDo(c0, coTop, CaoDo(coTop), uCd);
                if (Math.Abs(coTop) > 3.2 * tl) MocCaoDo(-b - 100, 0, "±0.000", uCd);
            };
            return h;
        }

        private Hinh HinhGiangMong(int tl)
        {
            var td = KC.GiangMongTd; double z = _m.QuyTacKetCau.Mong.CaoDoDinhGiangMong, r = td.B / 2, zd = z - td.H;
            var h = OHinh("MẶT CẮT GIẰNG MÓNG DGM", tl, -r - 100, zd - Lot, r + 100, Math.Max(z, 0) + 2 * tl, 1, 1, 17);
            h.Ve = hh =>
            {
                LotCat(-r - 100, zd - Lot, r + 100, zd);
                var bt = new[] { (-r, zd), (r, zd), (r, z), (-r, z) }; BeTongCat(bt); Da("KC-MONG", bt);
                if (z < -1) MatDat(-r - 100, r + 100, 0, -z); else { MatDat(-r - 100 - 2 * tl, -r, 0); MatDat(r, r + 100 + 2 * tl, 0); }
                if (KC.ThepTietDien.TryGetValue("DGM", out var t))
                {
                    double c = 30, d = t.PhiDai;
                    ChuNhat("KC-THEP-DAI", -r + c, zd + c, r - c, z - c); ChuNhat("KC-THEP-DAI", -r + c + d, zd + c + d, r - c - d, z - c - d);
                    void Hang(int n, double phi, double v) { double x = r - c - d - phi / 2; for (int i = 0; i < n; i++) Cham("KC-THEP", n == 1 ? 0 : -x + 2 * x * i / (n - 1), v, phi / 2); }
                    Hang(t.SoThanhDuoi, t.PhiDuoi, zd + c + d + t.PhiDuoi / 2); Hang(t.SoThanhTren, t.PhiTren, z - c - d - t.PhiTren / 2);
                    GhiChu($"{t.SoThanhTren}Φ{t.PhiTren:0}", r - c - d - t.PhiTren / 2, z - c - d - t.PhiTren / 2);
                    GhiChu($"{t.SoThanhDuoi}Φ{t.PhiDuoi:0}", r - c - d - t.PhiDuoi / 2, zd + c + d + t.PhiDuoi / 2);
                    GhiChu($"Đai Φ{t.PhiDai:0}a200", r - c, z - td.H / 2);
                }
                GhiChu($"Bê tông lót B7,5 dày {Lot:0}", r + 100, zd - Lot / 2);
                GhiChuPhai();
                KtDuoi(new[] { -r, r }); KtTrai(new[] { zd - Lot, zd, z });
                MocCaoDo(-r, z, CaoDo(z), hh.U0 - 14 * tl);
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
            string dieuKien = KC.LoaiMong.All(t => t.Loai == LoaiMongDinhVi.Coc) ? KC.GhiChuNen : $"p tb ≤ R = {So(KC.SucChiuTai, "0")} kPa, p max ≤ 1,2R ({KC.CanCuSucChiuTai})";
            ds.Add(BangGhiChu(new[]
            {
                KC.MongDaTinh
                    ? $"N, |M|: nội lực tính toán lớn nhất tại chân cột (bao tổ hợp của bộ giải khung, quy về đáy móng); {dieuKien}."
                    : $"N, M: tải chân cột sơ bộ (diện chịu tải, cầu trục, gió) theo ket_cau.json → taiSoBo; {dieuKien}.",
                $"Bê tông {q.Thep.CapBeTong}; thép Φ < 10 {q.CotThep.MacThepDai}, Φ ≥ 10 {q.CotThep.MacThepChu}; lớp bảo vệ thép đáy {C:0}, cổ móng {C:0}.",
                "Thép đáy hai phương (1)(2) đặt lưới (mặt bằng chỉ vẽ một góc), đầu thanh bẻ móc 10Φ; thép cổ (3) chân bẻ 20Φ tựa lên lưới đáy; đai cổ (4) a150.",
                Thep ? $"Bu lông neo đặt bằng khung định vị (dưỡng) trước khi đổ bê tông cổ móng; sai số tim ≤ 3 mm, cao độ đầu bu lông ±5 mm." : "Cột BTCT: thép chờ cột neo vào cổ móng ≥ 30Φ, nối chồng với thép cột.",
                KC.MongDaTinh
                    ? "Hố móng đào đến cao độ đáy lót; gặp nền khác mô tả địa chất thì báo thiết kế. Kích thước, thép đáy theo thuyết minh tính toán móng; thép cổ móng theo cấu tạo" + (KC.LoaiMong.Any(t => t.ChanCot?.DaTinh == true) ? "; bản đế, bu lông neo theo thuyết minh tính toán chân cột." : "; bu lông neo theo cấu tạo.")
                    : "Hố móng đào đến cao độ đáy lót; gặp nền khác mô tả địa chất thì báo thiết kế. Kích thước là SƠ BỘ, kiểm tra lại với nội lực chân cột của bộ giải.",
            }));
            return ds;
        }
    }
}
