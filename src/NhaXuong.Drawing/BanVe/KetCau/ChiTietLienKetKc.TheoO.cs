using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ chi tiết liên kết khung thép trình bày theo ô. Cấu tạo (bản, bu lông, đường hàn) cùng số liệu với cách vẽ cũ;
    /// mọi hình khai báo phạm vi đúng bằng nét vẽ, kích thước và ghi chú nằm ở lề tính theo mm giấy nên không đè lên hình.</summary>
    public sealed partial class ChiTietLienKetKc
    {
        /// <summary>Khổ lớn: chữ số kích thước 2,2 mm cho cân với chữ ghi chú 2,5 mm.</summary>
        internal static ChuanBanVe ChuLon(ChuanBanVe c, TuyChonMatBang? tc)
        {
            if ((tc?.KhoGiay ?? "A1") is not ("A0" or "A1" or "A2") || c.CoChu.KichThuoc >= 2.2) return c;
            var r = c.SaoChep(); r.CoChu.KichThuoc = 2.2;
            return r;
        }

        private static readonly int[] TlTo = { 10, 15, 20, 25, 30 }, TlNho = { 5, 5, 10, 10, 15 };
        private string TenRay { get { string t = KC.Ray?.Ten ?? "Ray"; return t.StartsWith("Ray", StringComparison.OrdinalIgnoreCase) ? t : "Ray " + t; } }
        private double Hf => QC.ChieuCaoDuongHan;
        private bool CoMoiNoi => KC.KhungDienHinh.MoiNoi.Any(y => !Mai.Noc.Any(n => Math.Abs(n - y) < 1));

        protected override List<Func<int, Hinh>>? HinhTheoO()
        {
            if (!Thep) return HinhTheoOBtct();
            var ds = new List<Func<int, Hinh>> { m => ODinhCot(TlTo[m]), m => OMatBich("MẶT BÍCH CHI TIẾT 2 (NHÌN TỪ NHỊP)", TlTo[m], KC.Nach, KC.Nach.H / Cos, CauTaoLienKetKc.KeoDaiDuoi) };
            ds.Insert(0, m => OBanDe(TlTo[m])); ds.Insert(0, m => OChanCot(TlTo[m]));
            if (Mai.Noc.Count > 0)
            {
                ds.Add(m => ODinhNoc(TlTo[m]));
                ds.Add(m => OMatBich("MẶT BÍCH CHI TIẾT 3", TlTo[m], KC.Keo, KC.Keo.H / Cos, CauTaoLienKetKc.KeoDaiDuoi));
            }
            if (CoMoiNoi)
            {
                ds.Add(m => OMoiNoi(TlTo[m]));
                ds.Add(m => OMatBich("MẶT BÍCH CHI TIẾT 4", TlTo[m], KC.Keo, KC.Keo.H, 100));
            }
            ds.Add(m => OXaGo(TlNho[m]));
            if (KC.KhungDienHinh.Vai.Count > 0) ds.Add(m => OVaiCot(TlTo[m]));
            if (KC.GiangCotDs.Count > 0) ds.Add(m => OBanMaGiang(TlNho[m]));
            if (KC.DamSanPhu.Count > 0) ds.Add(m => ODamPhu(TlTo[m]));
            return ds;
        }

        /// <summary>Hai cánh cột chữ I nhìn cạnh (cánh có gạch vật liệu), bụng để trắng.</summary>
        private void CotNhinCanh(TietDienKc c, double u0, double v0, double v1)
        {
            ThepCat("KC-COT", u0, v0, u0 + c.Tf, v1); ThepCat("KC-COT", u0 + c.H - c.Tf, v0, u0 + c.H, v1);
        }

        /// <summary>Cánh dốc của kèo nhìn cạnh, dày tf theo phương đứng.</summary>
        private void CanhDoc(double u0, double v0, double u1, double v1, double day)
        {
            var d = new[] { (u0, v0), (u1, v1), (u1, v1 - day), (u0, v0 - day) };
            bool mong = day / _h.TyLe < 0.9;
            To(mong ? "KC-KEO" : "KC-HATCH", d, mong ? MauToMau.Dac : MauToMau.GachCheo, 0.7); Da("KC-KEO", d);
        }

        /// <summary>Sườn bản bích (nhìn cạnh): tam giác dưới cánh dưới tại mặt bản bích u, cánh dưới ở vF (dốc s theo phía g), đáy bản bích vB;
        /// s là độ dốc cánh dưới khi đi về phía g.</summary>
        private void SuonBanBichCat(double u, double vF, double vB, int g, double s)
        {
            double hS = vF - vB - 15, w = 1.5 * hS;
            var d = new[] { (u, vF), (u + g * w, vF + s * w), (u, vF - hS) };
            Da("KC-BANMA", d);
            Han(u, vF - hS * 0.5, g, -1, Hf);
        }

        // 1. Chân cột: mặt đứng
        private Hinh OChanCot(int tl)
        {
            var c = KC.CotBien; var cc = ChanCot; var t = MongBien;
            double neo = cc.ChieuDaiNeo, co = t.CoBy / 2, rong = Math.Max(cc.BanDeY / 2, co), v2 = 50 + cc.BanDeDay, duoi = -neo - 90, dinh = v2 + Math.Max(480, (cc.CoSuonDe ? cc.SuonCao : 0) + 200);
            var h = OHinh(TenCT(1), tl, -rong, duoi, rong, dinh, 1, 2, 16);
            h.Ve = hh =>
            {
                BeTongCat(new[] { (-co, duoi), (co, duoi), (co, 0.0), (-co, 0.0) });
                Da("KC-MONG", new[] { (-co, duoi), (-co, 0.0), (co, 0.0), (co, duoi) }, false); NetCat(-co, co, duoi);
                VuaCat(-cc.BanDeY / 2, 0, cc.BanDeY / 2, 50); ChuNhat("KC-BANMA", -cc.BanDeY / 2, 0, cc.BanDeY / 2, 50);
                ThepCat("KC-COT", -cc.BanDeY / 2, 50, cc.BanDeY / 2, v2);
                CotNhinCanh(c, -c.H / 2, v2, dinh); NetCat(-c.H / 2, c.H / 2, dinh);
                foreach (int s in new[] { -1, 1 })
                {
                    if (cc.CoSuonDe)
                    {
                        // Sườn đế vát góc trong để tránh đường hàn bụng – cánh
                        double a = s * c.H / 2, b = s * (cc.BanDeY / 2 - 10);
                        Da("KC-BANMA", new[] { (a, v2 + 25), (a + s * 25, v2), (b, v2), (b, v2 + 60), (a + s * 20, v2 + cc.SuonCao), (a, v2 + cc.SuonCao) });
                    }
                    else Han(s * c.H / 2, v2, s, 1, Hf + 2);
                    Han(s * (c.H / 2 - c.Tf), v2, -s, 1, Hf + 2);
                }
                foreach (var u in cc.SuonBungTai(c.H - 2 * c.Tf)) ChuNhat("KC-BANMA", u - cc.SuonDay / 2, v2, u + cc.SuonDay / 2, v2 + cc.SuonCao);
                if (cc.CoChot) ThepCat("KC-BANMA", -cc.ChotDay / 2, 50 - cc.ChotCao, cc.ChotDay / 2, 50);
                var ys = cc.BuLong.Select(p => p.Y).Distinct().OrderBy(y => y).ToList();
                foreach (var y in ys) { BuLongNeo(y, -neo, v2, cc.DuongKinh); Duong("KC-BULONG", y, -neo, y + (y < 0 ? -4 : 4) * cc.DuongKinh, -neo); }
                Duong(LopTim, 0, duoi, 0, dinh);
                double yp = ys.Count > 0 ? ys[ys.Count - 1] : cc.BanDeY / 2;
                GhiChu($"Cột {c.Ten}", c.H / 2, dinh - 90);
                if (cc.CoSuonDe) GhiChu(TenSuonDe(cc), c.H / 2 + 25, v2 + cc.SuonCao * 0.65);
                GhiChu(HanChanCot(cc), c.H / 2, v2 + 8);
                GhiChu($"Bản đế PL{cc.BanDeDay:0}x{cc.BanDeX:0}x{cc.BanDeY:0}", cc.BanDeY / 2, 50 + cc.BanDeDay / 2);
                GhiChu("Vữa không co ngót dày 50", cc.BanDeY / 2, 25);
                GhiChu($"{cc.SoBuLong}M{cc.DuongKinh:0} neo L ≥ {cc.ChieuDaiNeo:0}, 2 đai ốc + long đen ({QC.MacBuLong})", yp + cc.DuongKinh / 2, -neo * 0.45);
                if (cc.CoChot) GhiChu(TenChot(cc) + ", chừa hốc chèn vữa", cc.ChotDay / 2, 50 - cc.ChotCao * 0.8);
                GhiChu($"Cổ móng {t.CoBx:0}x{t.CoBy:0}", co, -neo * 0.85);
                GhiChuPhai();
                KtDuoi(new[] { -cc.BanDeY / 2, cc.BanDeY / 2 }.Concat(ys)); KtDuoi(new[] { -co, co }, 1);
                KtTrai(new[] { -neo, 0.0 });
                MocCaoDo(-co, 0, CaoDo(KC.ZMatMong), hh.U0 - 14 * tl);
            };
            return h;
        }

        // Mặt bằng bản đế
        private Hinh OBanDe(int tl)
        {
            var c = KC.CotBien; var cc = ChanCot; double a = Math.Max(cc.BanDeY, c.H) / 2, b = cc.BanDeX / 2;
            var h = OHinh("MẶT BẰNG BẢN ĐẾ CHÂN CỘT", tl, -a, -b, a, b, 2, 2);
            h.Ve = hh =>
            {
                ChuNhat("KC-COT", -cc.BanDeY / 2, -b, cc.BanDeY / 2, b);
                foreach (int s in new[] { -1, 1 })
                {
                    ThepCat("KC-COT", s > 0 ? c.H / 2 - c.Tf : -c.H / 2, -c.B / 2, s > 0 ? c.H / 2 : -c.H / 2 + c.Tf, c.B / 2, false);
                    foreach (var u in cc.SuonNgang) ThepCat("KC-BANMA", s > 0 ? c.H / 2 : -cc.BanDeY / 2 + 10, u - cc.SuonDay / 2, s > 0 ? cc.BanDeY / 2 - 10 : -c.H / 2, u + cc.SuonDay / 2);
                    foreach (var u in cc.SuonBungTai(c.H - 2 * c.Tf)) ThepCat("KC-BANMA", u - cc.SuonDay / 2, s > 0 ? c.Tw / 2 : -b + 10, u + cc.SuonDay / 2, s > 0 ? b - 10 : -c.Tw / 2);
                    foreach (int g in new[] { -1, 1 }) Han(s * (c.H / 2 - c.Tf), g * c.Tw / 2, -s, g, Hf);
                }
                ThepCat("KC-COT", -c.H / 2 + c.Tf, -c.Tw / 2, c.H / 2 - c.Tf, c.Tw / 2, false);
                double k = c.H / 2, f = k - c.Tf, m = c.B / 2, w = c.Tw / 2;
                Da("KC-COT", new[] { (-k, -m), (-f, -m), (-f, -w), (f, -w), (f, -m), (k, -m), (k, m), (f, m), (f, w), (-f, w), (-f, m), (-k, m) });
                foreach (var (x, y) in cc.BuLong) BuLongMatDep(y, x, cc.DuongKinh);
                Duong(LopTim, -a - 3 * tl, 0, a + 3 * tl, 0); Duong(LopTim, 0, -b - tl, 0, b + 3 * tl);
                double yp = cc.BuLong.Select(p => p.Y).DefaultIfEmpty(0).Max(), xp = cc.BuLong.Select(p => p.X).DefaultIfEmpty(0).Max();
                GhiChu($"{cc.SoBuLong}M{cc.DuongKinh:0}, lỗ Φ{cc.DuongKinh + 6:0}", yp + cc.DuongKinh, xp);
                GhiChu($"Bản đế PL{cc.BanDeDay:0}x{cc.BanDeX:0}x{cc.BanDeY:0}", cc.BanDeY / 2, -b + 20);
                GhiChu($"Cột {c.Ten}", k, -m * 0.6);
                if (cc.CoSuonDe) GhiChu($"Sườn đế PL{cc.SuonDay:0}", cc.BanDeY / 2 - 30, cc.SuonNgang.Last());
                GhiChuPhai();
                KtDuoi(new[] { -cc.BanDeY / 2, cc.BanDeY / 2 }.Concat(cc.BuLong.Select(p => p.Y))); KtDuoi(new[] { -cc.BanDeY / 2, cc.BanDeY / 2 }, 1);
                KtTrai(new[] { -b, b }.Concat(cc.BuLong.Select(p => p.X))); KtTrai(new[] { -b, b }, 1);
            };
            return h;
        }

        // 2. Đỉnh cột – kèo
        private Hinh ODinhCot(int tl)
        {
            var c = KC.CotBien; var n = KC.Nach; var k = KC.Keo;
            double s = DoDoc, hc = c.H, u0 = hc + TBich, hn = n.H / Cos, hk = k.H / Cos, tfN = n.Tf / Cos;
            double l = KC.NachDai > 0 ? KC.NachDai : 1500, uMax = u0 + 1150, duoi = s * u0 - hn - 480;
            double Tren(double u) => s * u;
            // Kèo vát từ nách tới hết đoạn nách, sau đó cao không đổi; phần sau nét cắt không vẽ.
            double Cao(double u) => u - u0 >= l ? hk : hn + (hk - hn) * (u - u0) / l;
            var h = OHinh(TenCT(2), tl, 0, duoi, uMax, Tren(uMax) + 40, 2);
            h.Ve = hh =>
            {
                double bBot = Tren(u0) - hn - CauTaoLienKetKc.KeoDaiDuoi, bTop = Tren(u0);
                // Cột: đỉnh cắt theo dốc mái, bản đậy PL20
                foreach (var (a, b) in new[] { (0.0, c.Tf), (hc - c.Tf, hc) })
                {
                    var d = new[] { (a, duoi), (b, duoi), (b, Tren(b)), (a, Tren(a)) };
                    bool mong = c.Tf / tl < 0.9; To(mong ? "KC-COT" : "KC-HATCH", d, mong ? MauToMau.Dac : MauToMau.GachCheo, 0.7); Da("KC-COT", d);
                }
                NetCat(0, hc, duoi);
                Da("KC-COT", new[] { (0.0, 0.0), (hc, Tren(hc)), (hc, Tren(hc) + 20), (0.0, 20.0) });
                To("KC-HATCH", new[] { (0.0, 0.0), (hc, Tren(hc)), (hc, Tren(hc) + 20), (0.0, 20.0) }, MauToMau.GachCheo, 0.7);
                ThepCat("KC-KEO", hc, bBot, u0, bTop);
                // Kèo
                var moc = new List<double> { u0 }; if (u0 + l < uMax) moc.Add(u0 + l); moc.Add(uMax);
                CanhDoc(u0, Tren(u0), uMax, Tren(uMax), tfN);
                for (int i = 0; i + 1 < moc.Count; i++) CanhDoc(moc[i], Tren(moc[i]) - Cao(moc[i]) + tfN, moc[i + 1], Tren(moc[i + 1]) - Cao(moc[i + 1]) + tfN, tfN);
                NetCatDung(Tren(uMax) - Cao(uMax), Tren(uMax), uMax);
                // Cánh trên kèo truyền lực vào bản đậy đầu cột (cùng dốc mái); cánh dưới có sườn ngang
                foreach (var v in new[] { Tren(hc) - hn + tfN / 2 })
                {
                    ThepCat("KC-BANMA", c.Tf, v - 6, hc - c.Tf, v + 6);
                    foreach (int g in new[] { -1, 1 }) { Han(hc - c.Tf, v + g * 6, -1, g, Hf); Han(c.Tf, v + g * 6, 1, g, Hf); }
                }
                Han(u0, Tren(u0) - tfN, 1, -1, Hf); Han(u0, Tren(u0) - hn + tfN, 1, 1, Hf); Han(u0, Tren(u0) - hn, 1, -1, Hf);
                var hang = HangBuLong(Tren(u0), Tren(u0) - hn, n.Tf, false);
                foreach (var v in hang) BuLongDep(hc - c.Tf, v, 1, 0, c.Tf + TBich, D);
                // Sườn bản bích đỡ đoạn kéo dài dưới cánh dưới; tim cột
                SuonBanBichCat(u0, Tren(u0) - hn, bBot, 1, s);
                Duong(LopTim, hc / 2, duoi - tl, hc / 2, Tren(hc / 2) + 20 + 3 * tl);
                Chu($"i = {DoDoc * 100:0.#}%", u0 + 560, Tren(u0 + 560) + 2.6 * tl, 2.5, CanLe.Giua, Math.Atan(s) * 180 / Math.PI);
                GhiChu($"Kèo {k.Ten}", uMax - 120, Tren(uMax - 120) - tfN / 2);
                GhiChu($"Hàn bản bích – kèo hf = {Hf:0}, hàn hai phía cánh và bụng", u0 + 6, Tren(u0) - tfN - 6);
                GhiChu($"{hang.Count * 2}M{D:0} ({QC.MacBuLongLienKet}), lỗ Φ{D + 2:0}", u0 + D, hang[hang.Count / 2]);
                GhiChu($"Nách {n.Ten} vát về {k.Ten}, dài {l:0}", uMax - 260, Tren(uMax - 260) - Cao(uMax - 260) + tfN / 2);
                Chu("Bản đậy đầu cột", hc * 0.42, Tren(hc * 0.42) + 20 + 2.6 * tl, 2.5, CanLe.Giua, Math.Atan(s) * 180 / Math.PI);
                GhiChu("Sườn cột PL12 tại cánh dưới kèo", hc - c.Tf - 40, Tren(hc) - hn + tfN / 2 - 6);
                GhiChu($"Bản bích PL{TBich:0}x{CauTaoLienKetKc.RongBanBich(n.B):0}", u0, bBot + 12);
                GhiChu($"Sườn bản bích PL{CauTaoLienKetKc.SuonBanBichDay:0}, hàn hai phía hf = {Hf:0}", u0 + 40, Tren(u0) - hn - 25);
                GhiChu($"Cột {c.Ten}", hc, duoi + 120);
                GhiChuPhai();
                KtDuoi(new[] { 0, hc, u0 });
                KtTrai(hang.Concat(new[] { bBot, bTop }).Distinct()); KtTrai(new[] { bBot, Tren(u0) - hn, bTop }, 1); KtTrai(new[] { bBot, bTop }, 2);
            };
            return h;
        }

        // Mặt bích nhìn chính diện, tiết diện kèo bị cắt
        private Hinh OMatBich(string ten, int tl, TietDienKc td, double hv, double duoi) =>
            HinhMatBich(ten, tl, td, hv, 0, duoi, HangBuLong(0, -hv, td.Tf, false).Where(v => v > -hv - duoi + 20).ToList(), D, TBich, QC.MacBuLongLienKet);

        /// <summary>Xà gồ cắt ngang trên mặt cánh kèo tại (u, v), cánh dưới quay về phía g, kèm bản mã và 2 bu lông.</summary>
        private void XaGoCat(double u, double v, int g, double tm, double hm)
        {
            var x = KC.XaGoMai; double t = Math.Max(x.Tw, 0.45 * _h.TyLe);
            var bien = TietDienXaGo(x.Dang == DangTietDien.Z, x.H, x.B, t, 20, g).Select(q => (u + q.A, v + q.B)).ToList();
            _to.Them(new ToMau("KC-XAGO", bien.Select(p => M(p.Item1, p.Item2)), MauToMau.Dac));
            ThepCat("KC-BANMA", Math.Min(u, u - g * tm), v, Math.Max(u, u - g * tm), v + hm);
            Han(u - g * tm, v, -g, 1, Hf - 2);
            foreach (var z in new[] { hm * 0.3, hm * 0.75 }) BuLongDep(u - g * tm, v + z, g, 0, tm + t, 12);
        }

        // 3. Đỉnh nóc
        private Hinh ODinhNoc(int tl)
        {
            var k = KC.Keo; var x = KC.XaGoMai;
            double s = DoDoc, hk = k.H / Cos, tf = k.Tf / Cos, xg = _m.QuyTacKetCau.XaGo.CachNoc, L = Math.Max(620, xg + x.B + 200), t = TBich, hNoc = hk + CauTaoLienKetKc.KeoDaiDuoi, vB = -s * t - hNoc;
            var h = OHinh(TenCT(3), tl, -L, Math.Min(vB, -s * L - hk), L, -s * xg + x.H + 25, 2, 1);
            h.Ve = hh =>
            {
                foreach (int g in new[] { -1, 1 })
                {
                    CanhDoc(g * t, -s * t, g * L, -s * L, tf); CanhDoc(g * t, -s * t - hk + tf, g * L, -s * L - hk + tf, tf);
                    NetCatDung(-s * L - hk, -s * L, g * L);
                    ThepCat("KC-KEO", Math.Min(0, g * t), vB, Math.Max(0, g * t), 0);
                    Han(g * t, -s * t - tf, g, -1, Hf); Han(g * t, -s * t - hk + tf, g, 1, Hf); Han(g * t, -s * t - hk, g, -1, Hf);
                    XaGoCat(g * xg, -s * xg, g, 6, x.H - 30);
                }
                var hang = HangBuLong(-s * t, -s * t - hk, k.Tf, false).Where(v => v > vB + 20).ToList();
                foreach (var v in hang) BuLongDep(-t, v, 1, 0, 2 * t, D);
                foreach (int g in new[] { -1, 1 }) SuonBanBichCat(g * t, -s * t - hk, vB, g, -s);
                Duong(LopTim, 0, vB - tl, 0, 12 * tl);
                GhiChu($"Xà gồ nóc {x.Ten}", xg + 2, -s * xg + x.H * 0.55);
                GhiChu($"Kèo {k.Ten}", L - 90, -s * (L - 90) - tf / 2);
                GhiChu($"{hang.Count * 2}M{D:0} ({QC.MacBuLongLienKet}), lỗ Φ{D + 2:0}", t + D, hang[hang.Count / 2]);
                GhiChu($"Hàn bản bích – kèo hf = {Hf:0}", t + 6, -s * t - hk + tf + 6);
                GhiChu($"2 bản bích PL{t:0}x{CauTaoLienKetKc.RongBanBich(k.B):0}x{hNoc:0}", t, vB + 25);
                GhiChu($"Sườn bản bích PL{CauTaoLienKetKc.SuonBanBichDay:0}, hàn hf = {Hf:0}", t + 40, -s * (t + 40) - hk - 25);
                GhiChuPhai();
                KtTrai(hang.Concat(new[] { vB, 0.0 })); KtTrai(new[] { vB, 0.0 }, 1);
                KtDuoi(new[] { -xg, 0, xg });
            };
            return h;
        }

        // 4. Mối nối kèo
        private Hinh OMoiNoi(int tl)
        {
            var k = KC.Keo; double L = 520, t = TBich, hk = k.H, vB = -hk - 100;
            var h = OHinh(TenCT(4), tl, -L, vB, L, 20, 2, 0);
            h.Ve = hh =>
            {
                foreach (int g in new[] { -1, 1 })
                {
                    CanhDoc(g * t, 0, g * L, 0, k.Tf); CanhDoc(g * t, -hk + k.Tf, g * L, -hk + k.Tf, k.Tf);
                    NetCatDung(-hk, 0, g * L);
                    ThepCat("KC-KEO", Math.Min(0, g * t), vB, Math.Max(0, g * t), 0);
                    Han(g * t, -k.Tf, g, -1, Hf); Han(g * t, -hk + k.Tf, g, 1, Hf); Han(g * t, -hk, g, -1, Hf);
                }
                var hang = HangBuLong(0, -hk, k.Tf, false).Where(v => v > vB + 20).ToList();
                foreach (var v in hang) BuLongDep(-t, v, 1, 0, 2 * t, D);
                foreach (int g in new[] { -1, 1 }) SuonBanBichCat(g * t, -hk, vB, g, 0);
                GhiChu($"Hàn bản bích – kèo hf = {Hf:0}, hàn hai phía cánh và bụng", t + 6, -k.Tf - 6);
                GhiChu($"Sườn bản bích PL{CauTaoLienKetKc.SuonBanBichDay:0}, hàn hf = {Hf:0}", t + 40, -hk - 25);
                GhiChu($"{hang.Count * 2}M{D:0} ({QC.MacBuLongLienKet}), xiết đủ lực", t + D, hang[1]);
                GhiChu($"Kèo {k.Ten} (vẽ theo phương trục kèo)", L - 120, -hk + k.Tf / 2);
                GhiChu($"2 bản bích PL{t:0}x{CauTaoLienKetKc.RongBanBich(k.B):0}x{-vB:0}", t, vB + 25);
                GhiChuPhai();
                KtTrai(hang.Concat(new[] { vB, 0.0 })); KtTrai(new[] { vB, 0.0 }, 1);
            };
            return h;
        }

        // 5. Xà gồ – kèo
        private Hinh OXaGo(int tl)
        {
            var x = KC.XaGoMai; var k = KC.Keo; double hm = x.H - 30, tm = 6, B = 230, song = 30;
            var h = OHinh(TenCT(5), tl, -B, -90, B, x.H + song + 8, 2, 0);
            h.Ve = hh =>
            {
                ThepCat("KC-KEO", -B, -k.Tf, B, 0);
                Duong("KC-KEO", -B, -k.Tf, -B, -90); Duong("KC-KEO", B, -k.Tf, B, -90); NetCat(-B, B, -90);
                XaGoCat(0, 0, 1, tm, hm);
                // Tôn mái nhìn dọc sóng: đáy sóng tựa xà gồ, đỉnh sóng nét mảnh; vít tự khoan qua đỉnh sóng
                Da("KC-XAGO", new[] { (-B, x.H), (B, x.H), (B, x.H + 1.5), (-B, x.H + 1.5) }); Duong("KC-CHITIET", -B, x.H + song, B, x.H + song);
                double uv = x.Dang == DangTietDien.Z ? -x.B * 0.5 : x.B * 0.5;
                Duong("KC-BULONG", uv - 2.5, x.H - 22, uv - 2.5, x.H + song); Duong("KC-BULONG", uv + 2.5, x.H - 22, uv + 2.5, x.H + song); Duong("KC-BULONG", uv - 2.5, x.H - 22, uv, x.H - 30); Duong("KC-BULONG", uv + 2.5, x.H - 22, uv, x.H - 30);
                ChuNhat("KC-BULONG", uv - 9, x.H + song, uv + 9, x.H + song + 2.5); ChuNhat("KC-BULONG", uv - 5.5, x.H + song + 2.5, uv + 5.5, x.H + song + 8);
                GhiChu($"Tôn mái dày {_m.KienTruc.Mai.DayTon:0.##} mm, bắt vít tự khoan", B * 0.7, x.H + song);
                GhiChu($"Xà gồ {x.Ten}", Math.Max(x.Tw, 0.45 * tl), x.H * 0.62);
                GhiChu($"2M12 (4.6) liên kết xà gồ – bản mã", 24, hm * 0.3);
                GhiChu($"Bản mã PL{tm:0}x{hm:0}x120, hàn vào cánh kèo hf = {Hf - 2:0}", -tm / 2, 12);
                GhiChu($"Cánh trên kèo {k.Ten}", B * 0.75, -k.Tf / 2);
                GhiChuPhai();
                KtTrai(new[] { 0, hm * 0.3, hm * 0.75, hm, x.H }); KtTrai(new[] { 0, x.H }, 1);
            };
            return h;
        }

        // 6. Vai cột – dầm cầu trục
        private Hinh OVaiCot(int tl)
        {
            var k = KC.KhungDienHinh; var vai = k.Vai.OrderBy(v => v.YCot).First();
            var c = KC.Cot.First(x => Math.Abs(x.Cot.Y - vai.YCot) < 1 && x.Cot.Loai != Core.CauHinh.LoaiCot.Hoi).TietDien;
            var d = KC.DamCauTruc!; var ray = KC.Ray; int g = Math.Sign(vai.YRay - vai.YCot);
            double mat = g * c.H / 2, dau = mat + g * vai.ConSon, uR = vai.LechTam, hR = _m.QuyTacKienTruc.CauTruc.ChieuCaoRay, tv = 12;
            double top = d.H + hR + 90, bot = -vai.ChieuCao - 160;
            var h = OHinh(TenCT(6), tl, Math.Min(-c.H / 2, Math.Min(dau, uR - d.B / 2)), bot, Math.Max(c.H / 2, Math.Max(dau, uR + d.B / 2)), top, 1, 1, 26);
            h.Ve = hh =>
            {
                CotNhinCanh(c, -c.H / 2, bot, top); NetCat(-c.H / 2, c.H / 2, bot); NetCat(-c.H / 2, c.H / 2, top);
                double vd = -vai.ChieuCao * 0.5;
                Da("KC-BANMA", new[] { (mat, 0.0), (dau, 0.0), (dau, vd), (mat, -vai.ChieuCao) });
                ThepCat("KC-BANMA", Math.Min(mat, dau), -tv, Math.Max(mat, dau), 0);
                CanhVai(mat, -vai.ChieuCao + tv, dau, vd + tv, tv);
                foreach (var v in new[] { -tv / 2, -vai.ChieuCao + tv / 2 }) ThepCat("KC-BANMA", -c.H / 2 + c.Tf, v - 6, c.H / 2 - c.Tf, v + 6);
                Han(mat, -tv, g, -1, Hf); Han(mat, -vai.ChieuCao + tv, g, 1, Hf);
                // Sườn vai ngay dưới dầm cầu trục
                double yS(double u) => -vai.ChieuCao + (vd + vai.ChieuCao) * Math.Abs(u - mat) / vai.ConSon + tv;
                ThepCat("KC-BANMA", uR - 5, yS(uR), uR + 5, -tv);
                ChuICat("KC-DAMCT", d, uR, d.H, d.H);
                double rb = ray?.B ?? 100, z = d.H;
                var ry = new[] { (uR - rb / 2, z), (uR + rb / 2, z), (uR + rb / 4, z + hR * 0.3), (uR + rb / 6, z + hR * 0.7), (uR + rb / 3, z + hR * 0.75), (uR + rb / 3, z + hR), (uR - rb / 3, z + hR), (uR - rb / 3, z + hR * 0.75), (uR - rb / 6, z + hR * 0.7), (uR - rb / 4, z + hR * 0.3) };
                To("KC-HATCH", ry, MauToMau.GachCheo, 0.7); Da("KC-DAMCT", ry);
                foreach (int s in new[] { -1, 1 })
                {
                    ThepCat("KC-BANMA", Math.Min(uR + s * rb / 2, uR + s * (rb / 2 + 60)), z, Math.Max(uR + s * rb / 2, uR + s * (rb / 2 + 60)), z + 14);
                    BuLongDep(uR + s * (rb / 2 + 35), z - d.Tf, 0, 1, d.Tf + 14, 16);
                    BuLongDep(uR + s * (d.B / 2 - 35), -tv, 0, 1, d.Tf + tv, 20);
                }
                Duong(LopTim, uR, -vai.ChieuCao * 0.6, uR, top); Duong(LopTim, 0, bot - 3 * tl, 0, top + 3 * tl);
                GhiChu($"{TenRay}, kẹp ray + bu lông M16 a600", uR + rb / 3, z + hR * 0.88);
                GhiChu($"Dầm cầu trục {d.Ten}", uR + d.Tw / 2, d.H * 0.55);
                GhiChu("4M20 liên kết dầm – vai, lỗ ô van chỉnh ray", uR + d.B / 2 - 35 + 17, d.Tf + 12);
                GhiChu($"Vai cột: bụng PL12, cánh PL{tv:0}x{c.B:0}; công xôn {vai.ConSon:0}, cao {vai.ChieuCao:0} vát còn {vai.ChieuCao * 0.5:0}", (mat + dau) / 2, -vai.ChieuCao * 0.35);
                GhiChu("Sườn cột PL12 tại cao độ hai cánh vai", c.H / 2 - c.Tf - 30, -vai.ChieuCao + tv / 2);
                GhiChuPhai();
                KtDuoi(new[] { 0, mat, uR, dau });
                KtTrai(new[] { -vai.ChieuCao, 0, d.H, d.H + hR });
                MocCaoDo(Math.Min(mat, dau), 0, CaoDo(vai.ZVai) + " VAI", hh.U0 - 14 * tl); MocCaoDo(uR - rb / 3, d.H + hR, CaoDo(vai.ZVai + d.H + hR) + " RAY", hh.U0 - 14 * tl);
            };
            return h;
        }

        private void CanhVai(double u0, double v0, double u1, double v1, double t)
        {
            var d = new[] { (u0, v0), (u1, v1), (u1, v1 - t), (u0, v0 - t) };
            To(t / _h.TyLe < 0.9 ? "KC-BANMA" : "KC-HATCH", d, t / _h.TyLe < 0.9 ? MauToMau.Dac : MauToMau.GachCheo, 0.7); Da("KC-BANMA", d);
        }

        // 7. Bản mã giằng cột
        private Hinh OBanMaGiang(int tl)
        {
            var g0 = KC.GiangCotDs.OrderByDescending(g => HinhHocKhungKc.BuLongGiang(g.TietDien).MoiDau).First();
            var td = g0.TietDien; var c = KC.CotBien; var (md, gx) = HinhHocKhungKc.BuLongGiang(td);
            double dx = Math.Abs(g0.X1 - g0.X0), dz = Math.Abs(g0.Z1 - g0.Z0), L0 = Math.Sqrt(dx * dx + dz * dz), du = dx / L0, dv = dz / L0;
            double bc = c.B / 2, p = 70, e = 40, nb = Math.Max(md, 1), t0 = bc / du + 60, tEnd = t0 + (nb - 1) * p + e + 20, tVe = tEnd + 190, w = Math.Max(td.B > 0 ? td.B : td.H, 20);
            var bm = BanMaGiang(0, 0, du, dv, bc, tEnd, 90);
            double vDuoi = Math.Min(-60, bm.Min(q => q.V) - 60), vTren = dv * tVe + 40;
            var h = OHinh("CHI TIẾT 7 – BẢN MÃ GIẰNG CỘT", tl, -bc, vDuoi, du * tVe + dv * w / 2, vTren, 0, 1);
            h.Ve = hh =>
            {
                (double U, double V) Q(double t, double n) => (du * t - dv * n, dv * t + du * n);
                void Dg(string lop, double a, double b, double a1, double b1) { var q = Q(a, b); var r = Q(a1, b1); Duong(lop, q.U, q.V, r.U, r.V); }
                foreach (int s in new[] { -1, 1 }) { Duong("KC-COT", s * bc, vDuoi, s * bc, vTren); Duong("KC-MONG-KHUAT", s * c.Tw / 2, vDuoi, s * c.Tw / 2, vTren); }
                NetCat(-bc, bc, vDuoi); NetCat(-bc, bc, vTren);
                Da("KC-KEO", bm);
                // Đường hàn dọc mép bản mã – cánh cột: dãy vạch ngắn
                double a0 = Math.Min(bm[0].V, bm[3].V), a1 = Math.Max(bm[0].V, bm[3].V);
                for (double v = a0 + 1.2 * tl; v < a1; v += 1.2 * tl) Duong("KC-HAN", bc, v, bc - 1.4 * tl, v - 0.8 * tl);
                foreach (int s in new[] { -1, 1 }) Dg("KC-KEO", t0 - e, s * w / 2, tVe, s * w / 2);
                Dg("KC-KEO", t0 - e, -w / 2, t0 - e, w / 2);
                if (td.B > 0) Dg("KC-XAGO", t0 - e, -w / 2 + Math.Max(td.Tf, 6), tVe, -w / 2 + Math.Max(td.Tf, 6));
                Dg(LopTim, 0, 0, tVe + 3 * tl, 0); Duong(LopTim, 0, vDuoi - 3 * tl, 0, vTren + 3 * tl);
                // Nét cắt thanh giằng
                Dg("KC-CHITIET", tVe, -w / 2 - 1.5 * tl, tVe, -1.2 * tl); Dg("KC-CHITIET", tVe, -1.2 * tl, tVe + 1.2 * tl, -0.4 * tl); Dg("KC-CHITIET", tVe + 1.2 * tl, -0.4 * tl, tVe - 1.2 * tl, 0.4 * tl); Dg("KC-CHITIET", tVe - 1.2 * tl, 0.4 * tl, tVe, 1.2 * tl); Dg("KC-CHITIET", tVe, 1.2 * tl, tVe, w / 2 + 1.5 * tl);
                for (int i = 0; i < md; i++) { var q = Q(t0 + i * p, 0); BuLongMatDep(q.U, q.V, HinhHocKhungKc.DBuLongGiang); }
                var bl = Q(t0 + (nb - 1) * p, 0); var th = Q(tVe - 60, -w / 2); var goc = bm.OrderBy(q => q.V).First();
                GhiChu($"Giằng {td.Ten}" + (md > 0 ? $"; giao điểm chữ X: {gx}M16 + bản đệm" : ", căng bằng tăng đơ giữa thanh"), th.U, th.V);
                GhiChu(md > 0 ? $"{md}M16 ({QC.MacBuLongLienKet}) mỗi đầu, bước {p:0}, mép {e:0}" : $"Thanh tròn {td.Ten}: ren đầu, đai ốc kép + long đen vát qua bản mã", bl.U + 14, bl.V);
                GhiChu($"Bản mã PL10 hàn vào cánh cột hf = {Hf:0}", (bm[0].U + bm[1].U) / 2, (bm[0].V + bm[1].V) / 2);
                GhiChu($"Cột {c.Ten} (nhìn mặt cánh)", bc, vDuoi + 15);
                GhiChuPhai();
                KtDuoi(new[] { -bc, 0, bc });
            };
            return h;
        }

        // 8. Dầm phụ – dầm chính sàn
        private Hinh ODamPhu(int tl)
        {
            var dc = KC.DamChinhSan; var dp = KC.DamPhuSan; var hhk = HHK; int n = hhk.BuLongDamPhu;
            double p = 70, hm = hhk.BanMaDamPhuCao, bc = dc.B / 2, khe = 15, cope = hhk.CatVatDamPhu, vMa = -cope - 10, ud = bc + khe, L = ud + 420, san = KC.SanXuongDay;
            // Dầm chính cao: chỉ vẽ phần trên, cắt bỏ phần bụng không có liên kết
            double hVe = Math.Min(dc.H, Math.Max(dp.H, hm + cope) + 220); bool cat = hVe < dc.H;
            var h = OHinh("CHI TIẾT 8 – DẦM PHỤ SÀN – DẦM CHÍNH", tl, -bc - 60, -hVe, L, san, 1, 0);
            h.Ve = hh =>
            {
                BeTongCat(new[] { (-bc - 60, 0.0), (L, 0.0), (L, san), (-bc - 60, san) });
                Duong("KC-MONG", -bc - 60, 0, L, 0); Duong("KC-MONG", -bc - 60, san, L, san);
                if (!cat) ChuICat("KC-KEO", dc, 0, 0, dc.H);
                else
                {
                    ThepCat("KC-KEO", -bc, -dc.Tf, bc, 0, false); ThepCat("KC-KEO", -dc.Tw / 2, -hVe, dc.Tw / 2, -dc.Tf, false);
                    Da("KC-KEO", new[] { (-dc.Tw / 2, -hVe), (-dc.Tw / 2, -dc.Tf), (-bc, -dc.Tf), (-bc, 0), (bc, 0), (bc, -dc.Tf), (dc.Tw / 2, -dc.Tf), (dc.Tw / 2, -hVe) }, false);
                    NetCat(-60, 60, -hVe);
                }
                double u0 = dc.Tw / 2, u1 = ud + 90;
                // Bản mã nằm sau bụng dầm phụ: phần khuất nét đứt
                Da("KC-BANMA", new[] { (ud, vMa), (u0, vMa), (u0, vMa - hm), (ud, vMa - hm) }, false);
                Da("KC-MONG-KHUAT", new[] { (ud, vMa), (u1, vMa), (u1, vMa - hm), (ud, vMa - hm) }, false);
                Han(u0, vMa, 1, 1, Hf); Han(u0, vMa - hm, 1, -1, Hf);
                Da("KC-KEO", new[] { (L, 0.0), (ud + 60, 0.0), (ud + 60, -cope), (ud, -cope), (ud, -dp.H), (L, -dp.H) }, false);
                ThepCat("KC-KEO", ud + 60, -dp.Tf, L, 0); ThepCat("KC-KEO", ud, -dp.H, L, -dp.H + dp.Tf);
                NetCatDung(-dp.H, 0, L);
                var hang = Enumerable.Range(0, n).Select(i => vMa - 40 - i * p).ToList();
                foreach (var v in hang) BuLongMatDep(ud + 45, v, 16);
                GhiChu($"Sàn BTCT dày {san:0}", L - 60, san / 2);
                GhiChu($"Dầm phụ {dp.Ten}, cắt vát cánh trên {cope:0}", L - 100, -dp.Tf / 2);
                GhiChu($"{n}M16 ({QC.MacBuLongLienKet}) mỗi đầu dầm phụ, bước {p:0}", ud + 45 + 16, hang[Math.Min(1, n - 1)]);
                GhiChu($"Bản mã PL10x{u1 - u0:0}x{hm:0} hàn bụng dầm chính hf = {Hf:0}", (u0 + ud) / 2, vMa - hm + 8);
                GhiChu($"Dầm chính {dc.Ten}", dc.Tw / 2, -hVe + 70);
                GhiChuPhai();
                KtTrai(hang.Concat(new[] { vMa, vMa - hm }).Concat(new[] { 0.0 }));
            };
            return h;
        }
    }
}
