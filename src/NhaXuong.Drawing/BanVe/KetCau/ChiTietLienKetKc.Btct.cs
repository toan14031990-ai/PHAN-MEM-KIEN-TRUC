using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    // Chi tiết liên kết của khung bê tông cốt thép: chân cột – cổ móng, gối dầm mái, xà gồ trên dầm mái.
    public sealed partial class ChiTietLienKetKc
    {
        private static readonly int[] TlBtct = { 5, 10, 15, 20, 25 };
        private List<Func<int, Hinh>> HinhTheoOBtct()
        {
            var ds = new List<Func<int, Hinh>> { m => HinhChanCotBtct(TlBtct[m]), m => HinhGoiDamMai(TlBtct[m]) };
            if (Mai.Noc.Count > 0) ds.Add(m => HinhXaGoBtct(TlNho[m], true));
            ds.Add(m => HinhXaGoBtct(TlNho[m], false));
            return ds;
        }

        /// <summary>Thanh thép nhìn cạnh: hai nét khi đủ dày trên giấy, một nét đậm khi mảnh.</summary>
        private void ThanhThep(string lop, double phi, params (double U, double V)[] d)
        {
            if (phi / _h.TyLe < 0.9 || d.Length != 2) { Da(lop, d, false); return; }
            double du = d[1].U - d[0].U, dv = d[1].V - d[0].V, l = Math.Sqrt(du * du + dv * dv), nu = -dv / l * phi / 2, nv = du / l * phi / 2;
            Da(lop, new[] { (d[0].U + nu, d[0].V + nv), (d[1].U + nu, d[1].V + nv), (d[1].U - nu, d[1].V - nv), (d[0].U - nu, d[0].V - nv) });
        }

        private void KhoiBeTong(string lop, params (double U, double V)[] d) { BeTongCat(d); Da(lop, d); }

        private Hinh HinhChanCotBtct(int tl)
        {
            var c = KC.CotBien; var t = MongBien;
            KC.ThepTietDien.TryGetValue("COT-C1", out var tc);
            double co = t.CoBy / 2, r = c.H / 2, cv = tc?.LopBaoVe ?? 30, phi = tc?.PhiCot ?? 20, dai = tc?.PhiDai ?? 8, a1 = tc?.BuocDaiDau ?? 100, lap = 30 * phi, dinh = lap + 250, duoi = -500;
            var h = OHinh(TenCT(1), tl, -co, duoi, co, dinh, 1, 2, 16);
            h.Ve = hh =>
            {
                KhoiBeTong("KC-MONG", (-co, duoi), (co, duoi), (co, 0), (-co, 0));
                KhoiBeTong("KC-BETONG", (-r, 0), (r, 0), (r, dinh), (-r, dinh));
                NetCat(-co, co, duoi); NetCat(-r, r, dinh);
                double u = r - cv - dai - phi / 2, uCho = u - 1.3 * phi;
                foreach (var s in new[] { -1, 1 }) { ThanhThep("KC-THEP", phi, (s * u, 25), (s * u, dinh - 20)); ThanhThep("KC-THEP", phi, (s * uCho, duoi + 20), (s * uCho, lap)); }
                for (double v = 50; v < dinh - 40; v += a1) ThanhThep("KC-THEP-DAI", dai, (-r + cv, v), (r - cv, v));
                double bien = co - 50;
                foreach (var s in new[] { -1, 1 }) ThanhThep("KC-THEP", t.ThepCo.Phi, (s * (bien - 8 - t.ThepCo.Phi / 2), duoi + 20), (s * (bien - 8 - t.ThepCo.Phi / 2), -40));
                for (double v = -60; v > duoi + 30; v -= 150) ThanhThep("KC-THEP-DAI", 8, (-bien, v), (bien, v));
                Duong(LopTim, 0, duoi, 0, dinh);
                GhiChu($"Cột {c.Ten}" + (tc != null ? $", thép dọc {2 * tc.SoThanhCanhB + 2 * tc.SoThanhCanhH - 4}Φ{phi:0}" : ""), u + phi / 2, dinh - 110);
                GhiChu($"Thép chờ {(tc != null ? $"Φ{phi:0} " : "")}neo vào móng, nối chồng ≥ 30Φ = {lap:0}", uCho, lap * 0.7);
                GhiChu($"Đai cột Φ{dai:0}a{a1:0} đoạn chân", r - cv, 50 + 2 * a1);
                GhiChu("Mạch ngừng: đánh nhám, tưới nước xi măng trước khi đổ cột", r, 2);
                GhiChu($"Cổ móng {t.CoBx:0}x{t.CoBy:0}, {t.ThepCo.So}Φ{t.ThepCo.Phi:0}, đai Φ8a150", co, -260);
                GhiChuPhai();
                KtDuoi(new[] { -co, -r, r, co }); KtDuoi(new[] { -co, co }, 1); KtTrai(new[] { 0, lap });
                MocCaoDo(-co, 0, CaoDo(KC.ZMatMong), hh.U0 - 14 * tl);
            };
            return h;
        }

        private Hinh HinhGoiDamMai(int tl)
        {
            var c = KC.CotBien; var k = KC.Keo; double s = DoDoc, hGoi = Math.Max(400, k.H * 0.6), uMax = c.H + 550, duoi = -560, day = 24;
            double Tren(double u) => day + hGoi + s * (u - 50);
            var h = OHinh(TenCT(2), tl, 0, duoi, uMax, Tren(uMax), 1, 1);
            h.Ve = hh =>
            {
                KhoiBeTong("KC-BETONG", (0, duoi), (c.H, duoi), (c.H, 0), (0, 0)); NetCat(0, c.H, duoi);
                var dam = new[] { (50.0, day), (uMax, day), (uMax, Tren(uMax)), (50.0, Tren(50)) };
                BeTongCat(dam); Da("KC-BETONG", new[] { dam[1], dam[0], dam[3], dam[2] }, false); NetCatDung(day, Tren(uMax), uMax);
                // Thép cột, đai cột; thép dầm mái trên và dưới, đai dầm
                KC.ThepTietDien.TryGetValue("COT-C1", out var tc); KC.ThepTietDien.TryGetValue("KEO", out var td);
                double cv = tc?.LopBaoVe ?? 30, phi = tc?.PhiCot ?? 20;
                foreach (var u in new[] { cv + 8 + phi / 2, c.H - cv - 8 - phi / 2 }) ThanhThep("KC-THEP", phi, (u, duoi + 20), (u, -45));
                for (double v = -60; v > duoi + 30; v -= tc?.BuocDaiDau ?? 100) ThanhThep("KC-THEP-DAI", 8, (cv, v), (c.H - cv, v));
                double cd = td?.LopBaoVe ?? 30, pt = td?.PhiTren ?? 16, pd = td?.PhiDuoi ?? 20;
                Da("KC-THEP", new[] { (uMax - 15, Tren(uMax - 15) - cd - pt), (50 + cd, Tren(50 + cd) - cd - pt), (50 + cd, day + cd + pd + 60) }, false);
                Da("KC-THEP", new[] { (uMax - 15, day + cd + pd / 2), (50 + cd + 30, day + cd + pd / 2), (50 + cd + 30, day + cd + pd / 2 + 12 * pd) }, false);
                for (double u = 50 + cd + 60; u < uMax - 30; u += td?.BuocDaiDau ?? 100) ThanhThep("KC-THEP-DAI", 8, (u, day + cd), (u, Tren(u) - cd));
                ThepCat("KC-BANMA", 60, -12, c.H - 30, 0); ThepCat("KC-BANMA", 60, 12, c.H - 30, day);
                ChuNhat("KC-BANMA", 60, 0, c.H - 30, 12);
                foreach (var u in new[] { 110.0, c.H - 80 }) Da("KC-THEP", new[] { (u, -12.0), (u, -400), (u + (u < c.H / 2 ? 60 : -60), -400) }, false);
                foreach (var u in new[] { c.H / 2 - 100, c.H / 2 + 100 }) { ThanhThep("KC-BULONG", 20, (u, -350), (u, 250)); Duong(LopTim, u, -380, u, 280); }
                Han(c.H - 30, 0, 1, 1, 8); Han(60, 0, -1, 1, 8);
                GhiChu($"Dầm mái BTCT {k.Ten}, đầu dầm cao {hGoi:0}", uMax - 90, Tren(uMax - 90));
                if (td != null) { GhiChu($"Thép trên {td.SoThanhTren}Φ{pt:0}, bẻ xuống gối", uMax - 60, Tren(uMax - 60) - cd - pt); GhiChu($"Thép dưới {td.SoThanhDuoi}Φ{pd:0}", uMax - 60, day + cd + pd / 2); }
                GhiChu("2 bu lông neo M20 chờ sẵn đầu cột", c.H / 2 + 110, 170);
                GhiChu("2 bản mã PL12 (đáy dầm và đầu cột) hàn với nhau hf = 8, gối khớp", c.H - 30, 6);
                GhiChu("Râu neo 4Φ16 L=400 hàn sẵn vào bản mã đầu cột", c.H - 80, -250);
                GhiChu($"Cột {c.Ten}", c.H, -450);
                GhiChuPhai();
                KtDuoi(new[] { 0, c.H }); KtTrai(new[] { 0, day, Tren(50) });
            };
            return h;
        }

        private Hinh HinhXaGoBtct(int tl, bool noc)
        {
            var x = KC.XaGoMai; double hm = x.H - 30, tm = 6, xg = _m.QuyTacKetCau.XaGo.CachNoc, B = noc ? Math.Max(300, xg + x.B + 60) : 250, song = 30, be = 230, s = noc ? DoDoc : 0;
            double M0(double u) => -s * Math.Abs(u);
            var h = OHinh(noc ? "CHI TIẾT 3 – ĐỈNH DẦM MÁI (XÀ GỒ NÓC)" : TenCT(5), tl, -B, -be, B, x.H + song + 8, 2, noc ? 1 : 0);
            h.Ve = hh =>
            {
                var dam = new[] { (-B, -be), (B, -be), (B, M0(B)), (0.0, 0.0), (-B, M0(B)) };
                BeTongCat(dam); Da("KC-BETONG", new[] { dam[1], dam[2], dam[3], dam[4], dam[0] }, false); NetCat(-B, B, -be);
                double bm = noc ? xg + 60 : 120;
                foreach (int g in noc ? new[] { -1, 1 } : new[] { 1 })
                {
                    double u = noc ? g * xg : 0, u0 = noc ? g * (xg - 60) : -120, u1 = noc ? g * (xg + 60) : 120, v = M0(u);
                    To("KC-BANMA", new[] { (u0, M0(u0)), (u1, M0(u1)), (u1, M0(u1) - 10), (u0, M0(u0) - 10) }, MauToMau.Dac);
                    foreach (var ur in new[] { u0 + Math.Sign(u1 - u0) * 30, u1 - Math.Sign(u1 - u0) * 30 }) ThanhThep("KC-THEP", 12, (ur, v - 10), (ur, v - 200));
                    XaGoCat(u, v, g, tm, hm);
                }
                double uP = noc ? xg : 0, vP = M0(uP);
                foreach (int g in new[] { -1, 1 })
                {
                    Da("KC-XAGO", new[] { (0.0, x.H), (g * B, x.H + M0(B)), (g * B, x.H + M0(B) + 1.5), (0.0, x.H + 1.5) });
                    Duong("KC-CHITIET", 0, x.H + song, g * B, x.H + song + M0(B));
                }
                if (noc) Da("KC-XAGO", new[] { (-150, x.H + song + M0(150) + 2), (0.0, x.H + song + 2), (150, x.H + song + M0(150) + 2) }, false);
                GhiChu($"Tôn mái dày {_m.KienTruc.Mai.DayTon:0.##} mm" + (noc ? ", úp nóc tôn" : ", bắt vít tự khoan"), B * 0.8, x.H + song + M0(B * 0.8));
                GhiChu($"Xà gồ {x.Ten}", uP + Math.Max(x.Tw, 0.45 * tl), vP + x.H * 0.55);
                GhiChu("2M12 (4.6) liên kết xà gồ – bản mã", uP + 24, vP + hm * 0.3);
                GhiChu($"Bản mã PL{tm:0}x{hm:0}x120, hàn vào bản mã chôn sẵn", uP, vP + 8);
                GhiChu(noc ? "Bản mã chôn sẵn PL10x120x150 + 2 râu Φ12 L=200" : "Bản mã chôn sẵn PL10x240x150 + 2 râu Φ12 L=200", bm, M0(bm) - 5);
                GhiChu($"Dầm mái BTCT {KC.Keo.Ten}", B - 20, -be + 40);
                GhiChuPhai();
                KtTrai(new[] { vP, vP + hm, vP + x.H }); KtTrai(new[] { vP, vP + x.H }, 1);
                if (noc) KtDuoi(new[] { -xg, 0, xg });
            };
            return h;
        }
    }
}
