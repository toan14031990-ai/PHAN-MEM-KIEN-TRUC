using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ "CHI TIẾT LIÊN KẾT". Khung thép: 1 chân cột (mặt đứng + mặt bằng bản đế), 2 đỉnh cột – kèo (nách khung, bản bích),
    /// 3 đỉnh nóc, 4 mối nối kèo, 5 xà gồ – kèo, 6 vai cột – dầm cầu trục. Khung BTCT: chân cột – cổ móng, gối dầm mái lên cột,
    /// đỉnh dầm mái, xà gồ – dầm mái, vai cột. Kích thước lấy từ tiết diện sơ bộ và cấu tạo trong ket_cau.json.</summary>
    public sealed partial class ChiTietLienKetKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT LIÊN KẾT";
        public ChiTietLienKetKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, ChuLon(c, tc), tc) { }
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] Muc = { 10, 15, 20, 25, 30 };
        protected override int SoMuc => Muc.Length;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;
        private QuyTacChanCot QC => _m.QuyTacKetCau.ChanCot;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        private double D => QC.DuongKinhBuLongLienKet;
        private double TBich => QC.DayBanBichKeo;
        private double DoDoc
        {
            get
            {
                var m = Mai.Mat.FirstOrDefault(x => x.Rong > 1);
                return m == null ? 0.1 : Math.Abs(m.Zt1 - m.Zt0) / m.Rong;
            }
        }
        private double Cos => 1 / Math.Sqrt(1 + DoDoc * DoDoc);

        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc];
            var ds = new List<Hinh>();
            var k = KC.KhungDienHinh;
            if (Thep)
            {
                ds.Add(HinhMatDungChanCot(tl));
                ds.Add(HinhBanDe(tl));
                ds.Add(HinhDinhCot(tl));
                if (Mai.Noc.Count > 0) ds.Add(HinhDinhNoc(tl));
                if (k.MoiNoi.Any(y => !Mai.Noc.Any(n => Math.Abs(n - y) < 1))) ds.Add(HinhMoiNoi(tl));
                ds.Add(HinhXaGo(TyLeNho(tl)));
                if (k.Vai.Count > 0) ds.Add(HinhVaiCot(tl));
                if (KC.GiangCotDs.Count > 0) ds.Add(HinhBanMaGiang(TyLeNho(tl)));
                if (KC.DamSanPhu.Count > 0) ds.Add(HinhDamPhu(tl));
                // Mặt bích nhìn chính diện: vị trí lỗ bu lông, khoảng cách hàng / dãy
                double hn = KC.Nach.H / Cos;
                ds.Add(HinhMatBich("MẶT BÍCH CHI TIẾT 2 (NHÌN TỪ NHỊP)", tl, KC.Nach, hn, 0, CauTaoLienKetKc.KeoDaiDuoi, HangBuLong(0, -hn, KC.Nach.Tf, false), D, TBich, QC.MacBuLongLienKet));
                if (Mai.Noc.Count > 0)
                {
                    double hk = KC.Keo.H / Cos;
                    ds.Add(HinhMatBich("MẶT BÍCH CHI TIẾT 3", tl, KC.Keo, hk, 0, CauTaoLienKetKc.KeoDaiDuoi, HangBuLong(0, -hk, KC.Keo.Tf, false).Where(v => v > -hk - CauTaoLienKetKc.KeoDaiDuoi + 20).ToList(), D, TBich, QC.MacBuLongLienKet));
                }
                if (k.MoiNoi.Any(y => !Mai.Noc.Any(n => Math.Abs(n - y) < 1)))
                    ds.Add(HinhMatBich("MẶT BÍCH CHI TIẾT 4", tl, KC.Keo, KC.Keo.H, 0, 100, HangBuLong(0, -KC.Keo.H, KC.Keo.Tf, false), D, TBich, QC.MacBuLongLienKet));
            }
            else
            {
                ds.Add(HinhChanCotBtct(tl));
                ds.Add(HinhGoiDamMai(tl));
                if (Mai.Noc.Count > 0) ds.Add(HinhXaGoBtct(TyLeNho(tl), true));
                ds.Add(HinhXaGoBtct(TyLeNho(tl), false));
                if (k.Vai.Count > 0) ds.Add(HinhVaiCot(tl));
            }
            return ds;
        }

        private static int TyLeNho(int tl) => tl <= 10 ? 5 : tl <= 20 ? 10 : 15;

        private string TenCT(int so) => $"CHI TIẾT {so} – {SoChiTietKc.Ten(so, Thep)}";

        // ─────────── tiện ích ───────────
        /// <summary>Bu lông nhìn cạnh, trục theo phương U từ u0 đến u1 tại cao độ v: thân + đai ốc hai đầu.</summary>
        private void BuLongCanh(double u0, double u1, double v, double d)
        {
            ChuNhat("KC-BULONG", u0, v - d / 2, u1, v + d / 2);
            double e = 0.8 * d, w = 0.9 * d;
            ChuNhat("KC-BULONG", u0 - e, v - w, u0, v + w);
            ChuNhat("KC-BULONG", u1, v - w, u1 + e, v + w);
            Duong("KT-TRUC", u0 - e - 15, v, u1 + e + 15, v);
        }

        /// <summary>Bu lông nhìn cạnh theo phương bất kỳ (đi qua (u, v), hướng (cu, cv), dài l).</summary>
        private void BuLongXien(double u, double v, double cu, double cv, double l, double d)
        {
            double nu = -cv, nv = cu;
            Da("KC-BULONG", new[] { (u + nu * d / 2, v + nv * d / 2), (u + nu * d / 2 + cu * l, v + nv * d / 2 + cv * l), (u - nu * d / 2 + cu * l, v - nv * d / 2 + cv * l), (u - nu * d / 2, v - nv * d / 2) });
            Duong("KT-TRUC", u - cu * 20, v - cv * 20, u + cu * (l + 20), v + cv * (l + 20));
        }

        /// <summary>Cột chữ I nhìn mặt bên (phương h nằm ngang): hai cánh và đường bụng ẩn, từ v0 đến v1 (đỉnh có thể nghiêng).</summary>
        private void CotI(TietDienKc c, double u0, double v0, double vTrai, double vPhai)
        {
            Da("KC-COT", new[] { (u0, v0), (u0, vTrai), (u0 + c.H, vPhai), (u0 + c.H, v0) }, false);
            double vt(double u) => vTrai + (vPhai - vTrai) * (u - u0) / c.H;
            Duong("KC-COT", u0 + c.Tf, v0, u0 + c.Tf, vt(u0 + c.Tf));
            Duong("KC-COT", u0 + c.H - c.Tf, v0, u0 + c.H - c.Tf, vt(u0 + c.H - c.Tf));
        }

        /// <summary>Hàng bu lông trên bản bích cao từ vDuoi đến vTren: dùng chung với tờ mặt đứng triển khai khung.</summary>
        private List<double> HangBuLong(double vTren, double vDuoi, double tf, bool keoDaiTren) => CauTaoLienKetKc.HangBuLong(vTren, vDuoi, tf, D, keoDaiTren);

        // ─────────── 1. chân cột thép ───────────
        /// <summary>Móng của chính cột biên đang vẽ (cột giữa có thể khác tiết diện nên bản đế, cổ móng khác).</summary>
        /// <summary>Tiết diện cột biên tại chân (cột vát: chân hẹp hơn đầu cột).</summary>
        private TietDienKc CotChan => KC.CotBienChan ?? KC.CotBien;
        private LoaiMongKc MongBien => KC.LoaiMong.OrderBy(t => t.ChanCot == null).ThenBy(t => Math.Round(Math.Abs(t.CotBy - CotChan.H) + Math.Abs(t.CotBx - KC.CotBien.B))).ThenByDescending(t => t.NTinhToan).First();
        private ChanCotKc ChanCot => MongBien.ChanCot
            ?? new ChanCotKc { LienKet = KC.ChanCot, BanDeX = KC.CotBien.B + 150, BanDeY = CotChan.H + 200, BanDeDay = 20, SoBuLong = 4, DuongKinh = 24, ChieuDaiNeo = 600 };

        private static string HanChanCot(ChanCotKc cc) => cc.HanCanh > 0 ? $"Hàn bao quanh chân cột hf = {cc.HanCanh:0}" : "Cánh cột vát mép, hàn ngấu hoàn toàn";
        private static string TenSuonDe(ChanCotKc cc) => $"Sườn đế PL{cc.SuonDay:0} cao {cc.SuonCao:0}, hf = {cc.HanSuon:0}" + (cc.SoSuonBung > 0 ? $"; {cc.SoSuonBung} sườn mỗi bên bụng" : "");
        private static string TenChot(ChanCotKc cc) => $"Chốt chịu cắt PL{cc.ChotDay:0}x{cc.ChotRong:0}x{cc.ChotCao:0}";

        private Hinh HinhMatDungChanCot(int tl)
        {
            var c = CotChan; var cc = ChanCot;
            var t = MongBien;
            double rong = Math.Max(cc.BanDeY, t.CoBy) / 2 + 150, sau = cc.ChieuDaiNeo + 100;
            var h = new Hinh { Ten = TenCT(1), TyLe = tl, U0 = -rong, U1 = rong, V0 = -sau - 100, V1 = 950, LeTrai = 16, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                double v1 = 50, v2 = 50 + cc.BanDeDay;
                // Cổ móng
                double co = t.CoBy / 2;
                Da("KC-MONG", new[] { (-co, -sau), (-co, 0.0), (co, 0.0), (co, -sau) }, false);
                NetCat(-co, co, -sau);
                // Vữa, bản đế
                VuaCat(-cc.BanDeY / 2, 0, cc.BanDeY / 2, v1);
                foreach (var n in HinhChanCot.Ve(cc, c, false, false))
                    Da(n.Phan switch { HinhChanCot.Phan.BuLong => "KC-BULONG", HinhChanCot.Phan.Khuat => "KC-MONG-KHUAT", HinhChanCot.Phan.Tim => "KT-TRUC", _ => "KC-BANMA" }, n.Diem, n.Kin);
                // Cột
                CotI(c, -c.H / 2, v2, 850, 850);
                NetCat(-c.H / 2, c.H / 2, 850);
                GhiChu($"Cột {c.Ten}", c.H / 2, 700);
                GhiChu(HanChanCot(cc), c.H / 2, v2 + 5);
                if (cc.CoSuonDe) GhiChu(TenSuonDe(cc), cc.BanDeY / 2 - 30, v2 + 40);
                GhiChu($"Bản đế PL{cc.BanDeDay:0}x{cc.BanDeX:0}x{cc.BanDeY:0}", cc.BanDeY / 2, v1 + cc.BanDeDay / 2);
                GhiChu("Vữa không co ngót dày 50", cc.BanDeY / 2, v1 / 2);
                GhiChu($"{cc.SoBuLong}M{cc.DuongKinh:0} neo L ≥ {cc.ChieuDaiNeo:0}, 2 đai ốc + long đen ({QC.MacBuLong})", cc.BuLong.Max(p => p.Y), -300);
                GhiChu($"Cổ móng {t.CoBx:0}x{t.CoBy:0}", co, -500);
                if (cc.CoChot) GhiChu(TenChot(cc), cc.ChotDay / 2, 50 - cc.ChotCao * 0.8);
                VeGhiChu(rong + 150, -sau - 100, 950, 46);
                KichThuoc(true, new List<double> { -cc.BanDeY / 2, cc.BanDeY / 2 }.Concat(cc.BuLong.Select(p => p.Y)).Distinct().ToList(), -sau - 70);
                MocCaoDo(-cc.BanDeY / 2, 0, CaoDo(KC.ZMatMong), -rong - 60);
            };
            return h;
        }

        private Hinh HinhBanDe(int tl)
        {
            var c = CotChan; var cc = ChanCot;
            var h = new Hinh { Ten = "MẶT BẰNG BẢN ĐẾ CHÂN CỘT", TyLe = tl, U0 = -cc.BanDeY / 2 - 120, U1 = cc.BanDeY / 2 + 120, V0 = -cc.BanDeX / 2 - 150, V1 = cc.BanDeX / 2 + 60, LeTrai = 14, LePhai = 8, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-BANMA", -cc.BanDeY / 2, -cc.BanDeX / 2, cc.BanDeY / 2, cc.BanDeX / 2);
                foreach (var s in new[] { -1, 1 })
                    ToChuNhat("KC-COT", s > 0 ? c.H / 2 - c.Tf : -c.H / 2, -c.B / 2, s > 0 ? c.H / 2 : -c.H / 2 + c.Tf, c.B / 2, MauToMau.Dac);
                ToChuNhat("KC-COT", -c.H / 2 + c.Tf, -c.Tw / 2, c.H / 2 - c.Tf, c.Tw / 2, MauToMau.Dac);
                if (cc.CoSuonDe)
                    foreach (var s in new[] { -1, 1 }) foreach (var b in cc.SuonNgang) ChuNhat("KC-BANMA", s > 0 ? c.H / 2 : -cc.BanDeY / 2, b - cc.SuonDay / 2, s > 0 ? cc.BanDeY / 2 : -c.H / 2, b + cc.SuonDay / 2);
                foreach (var s in new[] { -1, 1 }) foreach (var u in cc.SuonBungTai(c.H - 2 * c.Tf)) ChuNhat("KC-BANMA", u - cc.SuonDay / 2, s > 0 ? c.Tw / 2 : -cc.BanDeX / 2, u + cc.SuonDay / 2, s > 0 ? cc.BanDeX / 2 : -c.Tw / 2);
                foreach (var (x, y) in cc.BuLong) BuLong("KC-BULONG", y, x, cc.DuongKinh);
                Duong("KT-TRUC", -cc.BanDeY / 2 - 80, 0, cc.BanDeY / 2 + 80, 0);
                Duong("KT-TRUC", 0, -cc.BanDeX / 2 - 60, 0, cc.BanDeX / 2 + 40);
                KichThuoc(true, new List<double> { -cc.BanDeY / 2, cc.BanDeY / 2 }.Concat(cc.BuLong.Select(p => p.Y)).Distinct().ToList(), -cc.BanDeX / 2 - 80);
                KichThuoc(false, new List<double> { -cc.BanDeX / 2, cc.BanDeX / 2 }.Concat(cc.BuLong.Select(p => p.X)).Distinct().ToList(), -cc.BanDeY / 2 - 70);
                Chu($"lỗ bu lông Φ{cc.DuongKinh + 6:0}", cc.BuLong.Max(p => p.Y) + 40, cc.BuLong.Max(p => p.X) + 40, 1.8, CanLe.TraiDuoi);
            };
            return h;
        }

        // ─────────── 2. đỉnh cột – kèo ───────────
        private Hinh HinhDinhCot(int tl)
        {
            var c = KC.CotBien; var n = KC.Nach; var k = KC.Keo;
            double s = DoDoc, hc = c.H, l = KC.NachDai > 0 ? KC.NachDai : 1500;
            double u0 = hc + TBich;
            double hn = n.H / Cos, hk = k.H / Cos;
            double uMax = u0 + Math.Min(l, 1800) + 400;
            var h = new Hinh { Ten = TenCT(2), TyLe = tl, U0 = -250, U1 = uMax + 100, V0 = -hn - 700, V1 = s * uMax + 250, LeTrai = 10, LePhai = 46, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                double vTop(double u) => s * u;
                // Cột: đỉnh theo dốc mái
                CotI(c, 0, -hn - 550, 0, vTop(hc));
                NetCat(0, hc, -hn - 550);
                Da("KC-BANMA", new[] { (0.0, 0.0), (hc, vTop(hc)), (hc, vTop(hc) + 20), (0.0, 20.0) });
                // Bản bích đầu kèo
                double bTop = vTop(u0) + 0, bBot = vTop(u0) - hn - 80;
                ChuNhat("KC-BANMA", hc, bBot, u0, bTop);
                // Nách khung (cánh trên dốc, cánh dưới vát đến cuối nách), tiếp kèo
                double uN = u0 + Math.Min(l, 1800);
                double lDai = Math.Min(l, 1800) / l;
                double hEnd = hn + (hk - hn) * lDai;
                Da("KC-KEO", new[] { (uMax, vTop(uMax)), (u0, vTop(u0)), (u0, vTop(u0) - hn), (uN, vTop(uN) - hEnd), (uMax, vTop(uMax) - hEnd) }, false);
                Duong("KC-KEO", u0, vTop(u0) - k.Tf / Cos, uMax, vTop(uMax) - k.Tf / Cos);
                Da("KC-KEO", new[] { (u0, vTop(u0) - hn + n.Tf / Cos), (uN, vTop(uN) - hEnd + n.Tf / Cos), (uMax, vTop(uMax) - hEnd + n.Tf / Cos) }, false);
                NetCatDung(vTop(uMax) - hEnd, vTop(uMax), uMax);
                // Sườn cột tại cao độ cánh kèo
                foreach (var v in new[] { vTop(hc) - k.Tf / Cos / 2, vTop(hc) - hn + n.Tf / Cos / 2 })
                    ChuNhat("KC-BANMA", c.Tf, v - 6, hc - c.Tf, v + 6);
                // Bu lông
                var hang = HangBuLong(vTop(u0), vTop(u0) - hn, n.Tf, false);
                foreach (var v in hang) BuLongCanh(hc - c.Tf, u0, v, D);
                GhiChu($"Bản bích PL{TBich:0}x{n.B + 40:0}", u0, bBot + 30);
                GhiChu($"{hang.Count * 2}M{D:0} ({QC.MacBuLongLienKet}), lỗ Φ{D + 2:0}", u0 + 10, hang[hang.Count / 2]);
                GhiChu($"Sườn cột PL12 tại cánh kèo", hc - c.Tf - 20, vTop(hc) - hn + n.Tf / Cos / 2);
                GhiChu($"Nách {n.Ten} → {k.Ten}, dài {l:0}", uN, vTop(uN) - hEnd);
                GhiChu($"Kèo {k.Ten}", uMax - 200, vTop(uMax - 200) - hEnd / 2);
                GhiChu($"Cột {c.Ten}", hc, -hn - 400);
                GhiChu($"Hàn bản bích với kèo hf = {QC.ChieuCaoDuongHan:0}", u0 + 30, vTop(u0 + 30) - 10);
                VeGhiChu(uMax + 300, -hn - 700, vTop(uMax) + 200, 44);
                KichThuoc(false, hang.Concat(new[] { bBot, bTop }).Distinct().ToList(), -150);
                KichThuoc(true, new List<double> { 0, hc, u0, uN }, -hn - 650);
            };
            return h;
        }

        // ─────────── 3. đỉnh nóc ───────────
        private Hinh HinhDinhNoc(int tl)
        {
            var k = KC.Keo;
            double s = DoDoc, hk = k.H / Cos, L = 900;
            double hNoc = hk + CauTaoLienKetKc.KeoDaiDuoi;
            var h = new Hinh { Ten = TenCT(3), TyLe = tl, U0 = -L - 50, U1 = L + 50, V0 = -s * L - hk - 250, V1 = 250, LeTrai = 10, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                double t = TBich;
                foreach (var g in new[] { -1, 1 })
                {
                    double ua = g * t, ub = g * L;
                    Da("KC-KEO", new[] { (ub, -s * L), (ua, -s * t), (ua, -s * t - hk), (ub, -s * L - hk) }, false);
                    Duong("KC-KEO", ua, -s * t - k.Tf / Cos, ub, -s * L - k.Tf / Cos);
                    Duong("KC-KEO", ua, -s * t - hk + k.Tf / Cos, ub, -s * L - hk + k.Tf / Cos);
                    NetCatDung(-s * L - hk, -s * L, ub);
                    ChuNhat("KC-BANMA", Math.Min(0, ua), -s * t - hNoc, Math.Max(0, ua), 0);
                }
                var hang = HangBuLong(-s * t, -s * t - hk, k.Tf, false).Where(v => v > -s * t - hNoc + 30).ToList();
                foreach (var v in hang) BuLongCanh(-t, t, v, D);
                // Xà gồ nóc hai bên
                double xg = _m.QuyTacKetCau.XaGo.CachNoc;
                foreach (var g in new[] { -1, 1 })
                {
                    double u = g * xg;
                    ChuNhat("KC-XAGO", u - KC.XaGoMai.B / 2, -s * xg, u + KC.XaGoMai.B / 2, -s * xg + KC.XaGoMai.H);
                }
                GhiChu($"2 bản bích PL{t:0}x{k.B + 40:0}", t, -s * t - hNoc + 30);
                GhiChu($"{hang.Count * 2}M{D:0} ({QC.MacBuLongLienKet})", t + 10, hang[hang.Count / 2]);
                GhiChu($"Kèo {k.Ten}", L - 150, -s * (L - 150) - hk / 2);
                GhiChu($"Xà gồ nóc {KC.XaGoMai.Ten}", xg + KC.XaGoMai.B / 2, -s * xg + KC.XaGoMai.H / 2);
                VeGhiChu(L + 200, -s * L - hk - 200, 200, 40);
                KichThuoc(false, hang.Concat(new[] { -s * t - hNoc, 0.0 }).Distinct().ToList(), -L - 40 + 0 * hh.TyLe);
            };
            return h;
        }

        // ─────────── 4. mối nối kèo ───────────
        private Hinh HinhMoiNoi(int tl)
        {
            var k = KC.Keo;
            double L = 700, t = TBich, hk = k.H;
            var h = new Hinh { Ten = TenCT(4), TyLe = tl, U0 = -L - 50, U1 = L + 50, V0 = -hk - 250, V1 = 200, LeTrai = 10, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                foreach (var g in new[] { -1, 1 })
                {
                    double ua = g * t, ub = g * L;
                    Da("KC-KEO", new[] { (ub, 0.0), (ua, 0.0), (ua, -hk), (ub, -hk) }, false);
                    Duong("KC-KEO", ua, -k.Tf, ub, -k.Tf);
                    Duong("KC-KEO", ua, -hk + k.Tf, ub, -hk + k.Tf);
                    NetCatDung(-hk, 0, ub);
                    ChuNhat("KC-BANMA", Math.Min(0, ua), -hk - 100, Math.Max(0, ua), 0);
                    // sườn gia cường cạnh bản bích phần kéo dài
                }
                var hang = HangBuLong(0, -hk, k.Tf, false);
                foreach (var v in hang) BuLongCanh(-t, t, v, D);
                GhiChu($"2 bản bích PL{t:0}x{k.B + 40:0}x{hk + 100:0}", t, -hk - 70);
                GhiChu($"{hang.Count * 2}M{D:0} ({QC.MacBuLongLienKet}), xiết đủ lực", t + 10, hang[1]);
                GhiChu($"Kèo {k.Ten} (vẽ theo phương trục kèo)", L - 150, -hk / 2);
                GhiChu($"Hàn bản bích – kèo hf = {QC.ChieuCaoDuongHan:0}, hàn hai phía cánh và bụng", t + 10, -k.Tf / 2);
                VeGhiChu(L + 200, -hk - 200, 150, 40);
                KichThuoc(false, hang.Concat(new[] { -hk - 100, 0.0 }).Distinct().ToList(), -L - 40);
            };
            return h;
        }

        // ─────────── 7. bản mã giằng cột ───────────
        private Hinh HinhBanMaGiang(int tl)
        {
            var g0 = KC.GiangCotDs.OrderByDescending(g => HinhHocKhungKc.BuLongGiang(g.TietDien).MoiDau).First();
            var td = g0.TietDien; var c = KC.CotBien;
            var (md, gx) = HinhHocKhungKc.BuLongGiang(td);
            double L0 = Math.Sqrt((g0.X1 - g0.X0) * (g0.X1 - g0.X0) + (g0.Z1 - g0.Z0) * (g0.Z1 - g0.Z0));
            double du = Math.Abs(g0.X1 - g0.X0) / L0, dv = Math.Abs(g0.Z1 - g0.Z0) / L0;
            double bc = c.B / 2, p = 70, e = 40, nb = Math.Max(md, 1);
            double t0 = bc / du + 60, tEnd = t0 + (nb - 1) * p + e + 20, tVe = tEnd + 350;
            var h = new Hinh { Ten = "CHI TIẾT 7 – BẢN MÃ GIẰNG CỘT", TyLe = tl, U0 = -bc - 250, U1 = du * tVe + 150, V0 = -250, V1 = dv * tVe + 200, LeTrai = 12, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                // Cột nhìn mặt cánh (bề rộng b), cắt hai đầu
                ChuNhat("KC-COT", -bc, -200, bc, dv * tVe + 150);
                NetCat(-bc, bc, -200); NetCat(-bc, bc, dv * tVe + 150);
                (double, double) Q(double t, double n) => (du * t - dv * n, dv * t + du * n);
                // Bản mã PL10 hàn vào cánh cột
                Da("KC-BANMA", BanMaGiang(0, 0, du, dv, bc, tEnd, 90));
                // Thanh giằng (thép góc: hai mép + mép cánh; thanh tròn: hai mép)
                double w = Math.Max(td.B > 0 ? td.B : td.H, 20);
                Duong("KC-CHITIET", Q(t0 - e, -w / 2).Item1, Q(t0 - e, -w / 2).Item2, Q(tVe, -w / 2).Item1, Q(tVe, -w / 2).Item2);
                Duong("KC-CHITIET", Q(t0 - e, w / 2).Item1, Q(t0 - e, w / 2).Item2, Q(tVe, w / 2).Item1, Q(tVe, w / 2).Item2);
                Duong("KC-CHITIET", Q(t0 - e, -w / 2).Item1, Q(t0 - e, -w / 2).Item2, Q(t0 - e, w / 2).Item1, Q(t0 - e, w / 2).Item2);
                Duong("KT-TRUC", Q(t0 - 120, 0).Item1, Q(t0 - 120, 0).Item2, Q(tVe + 80, 0).Item1, Q(tVe + 80, 0).Item2);
                var lo = new List<(double, double)>();
                for (int i = 0; i < md; i++) { var (a, b) = Q(t0 + i * p, 0); BuLong("KC-BULONG", a, b, HinhHocKhungKc.DBuLongGiang); lo.Add((a, b)); }
                KyHieuHan(bc + 8, dv * tEnd * 0.5, 1);
                GhiChu($"Bản mã PL10 hàn vào cánh cột, hf = {QC.ChieuCaoDuongHan:0}", bc, dv * tEnd + 60);
                GhiChu(md > 0 ? $"{md}M16 ({QC.MacBuLongLienKet}) mỗi đầu, bước {p:0}, mép {e:0}" : $"Thanh tròn {td.Ten}: ren đầu, đai ốc kép + long đen vát qua bản mã", lo.Count > 0 ? lo[0].Item1 : Q(t0, 0).Item1, lo.Count > 0 ? lo[0].Item2 : Q(t0, 0).Item2);
                GhiChu(md > 0 ? $"Giằng {td.Ten}; giao điểm chữ X: {gx}M16 + bản đệm" : $"Giằng {td.Ten}, căng bằng tăng đơ giữa thanh", Q(tVe - 100, w / 2).Item1, Q(tVe - 100, w / 2).Item2);
                GhiChu($"Cột {c.Ten} (nhìn mặt cánh)", -bc * 0.5, -120);
                VeGhiChu(du * tVe + 250, -200, dv * tVe + 150, 40);
            };
            return h;
        }

        // ─────────── 8. dầm phụ sàn – dầm chính ───────────
        private Hinh HinhDamPhu(int tl)
        {
            var dc = KC.DamChinhSan; var dp = KC.DamPhuSan;
            var hhk = new HinhHocKhungKc(_m);
            int n = hhk.BuLongDamPhu; double p = 70, hm = hhk.BanMaDamPhuCao, L = 650, khe = 15;
            double bc = dc.B / 2, cope = hhk.CatVatDamPhu, vTopMa = -cope - 10;
            var h = new Hinh { Ten = "CHI TIẾT 8 – DẦM PHỤ SÀN – DẦM CHÍNH", TyLe = tl, U0 = -bc - 200, U1 = L + 150, V0 = -dc.H - 200, V1 = 250, LeTrai = 12, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                // Dầm chính cắt ngang (chữ I) + bản sàn
                Da("KC-KEO", new[] { (-bc, 0.0), (bc, 0.0), (bc, -dc.Tf), (dc.Tw / 2, -dc.Tf), (dc.Tw / 2, -dc.H + dc.Tf), (bc, -dc.H + dc.Tf), (bc, -dc.H), (-bc, -dc.H), (-bc, -dc.H + dc.Tf), (-dc.Tw / 2, -dc.H + dc.Tf), (-dc.Tw / 2, -dc.Tf), (-bc, -dc.Tf) });
                ChuNhat("KC-MONG", -bc - 150, 0, L + 100, KC.SanXuongDay);
                // Bản mã PL10 hàn vào bụng dầm chính (+ sườn), nhô ra phía dầm phụ
                double u0 = dc.Tw / 2, u1 = bc + khe + 90;
                ChuNhat("KC-BANMA", u0, vTopMa - hm, u1, vTopMa);
                // Dầm phụ nhìn cạnh: cắt vát cánh trên (cope) để luồn dưới cánh dầm chính
                double ud = bc + khe;
                Da("KC-XAGO", new[] { (L, 0.0), (ud + 60, 0.0), (ud + 60, -cope), (ud, -cope), (ud, -dp.H), (L, -dp.H) }, false);
                Duong("KC-XAGO", ud + 60, -dp.Tf, L, -dp.Tf); Duong("KC-XAGO", ud, -dp.H + dp.Tf, L, -dp.H + dp.Tf);
                NetCatDung(-dp.H, 0, L);
                var hang = Enumerable.Range(0, n).Select(i => vTopMa - 40 - i * p).ToList();
                foreach (var v in hang) BuLong("KC-BULONG", ud + 45, v, 16);
                KyHieuHan(u0 + 8, vTopMa - hm / 2, 1);
                GhiChu($"Bản mã PL10x{u1 - u0:0}x{hm:0} hàn bụng dầm chính hf = {QC.ChieuCaoDuongHan:0}", u1, vTopMa - 10);
                GhiChu($"{n}M16 ({QC.MacBuLongLienKet}) mỗi đầu dầm phụ, bước {p:0}", ud + 45, hang[0]);
                GhiChu($"Dầm phụ {dp.Ten}, cắt vát cánh trên {cope:0}", L - 120, -dp.H / 2);
                GhiChu($"Dầm chính {dc.Ten}", -bc, -dc.H / 2);
                GhiChu($"Sàn BTCT dày {KC.SanXuongDay:0}", L - 50, KC.SanXuongDay / 2);
                VeGhiChu(L + 260, -dc.H - 150, 200, 40);
                KichThuoc(false, new List<double> { vTopMa }.Concat(hang).Concat(new[] { vTopMa - hm }).Distinct().OrderBy(v => v).ToList(), -bc - 120);
            };
            return h;
        }

        // ─────────── 5. xà gồ – kèo (dầm mái) ───────────
        private Hinh HinhXaGo(int tl)
        {
            var x = KC.XaGoMai; var k = KC.Keo;
            double hx = x.H, bx = x.B, tm = 6, hm = hx - 30;
            double hBe = 250;
            var h = new Hinh { Ten = TenCT(5), TyLe = tl, U0 = -380, U1 = 380, V0 = -hBe - 80, V1 = hx + 120, LeTrai = 10, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-KEO", -350, -k.Tf, 350, 0);
                Duong("KC-KEO", -350, -hBe, 350, -hBe);
                Duong("KC-KEO", -k.Tw / 2, -k.Tf, -k.Tw / 2, -hBe);
                NetCatDung(-hBe, 0, -350); NetCatDung(-hBe, 0, 350);
                ChuNhat("KC-BANMA", -tm, 0, 0, hm);
                Da("KC-XAGO", TietDienXaGo(x.Dang == DangTietDien.Z, hx, bx, Math.Max(x.Tw, 2), 20, 1).Select(q => (q.A, q.B)), true);
                foreach (var v in new[] { hm * 0.3, hm * 0.75 }) BuLongCanh(-tm, 18, v, 12);
                Duong("KC-CHITIET", -350, hx + 3, 350, hx + 3);
                GhiChu($"Tôn mái {_m.KienTruc.Mai.DayTon:0.##} mm", 300, hx + 3);
                GhiChu($"Xà gồ {x.Ten}", bx, hx * 0.6);
                GhiChu($"Bản mã PL{tm:0}x{hm:0}x120, hàn vào cánh kèo hf = {QC.ChieuCaoDuongHan - 2:0}", 0, hm * 0.95);
                GhiChu("2 bu lông M12 (4.6) liên kết xà gồ – bản mã", 18, hm * 0.3);
                GhiChu($"Cánh trên kèo {k.Ten}", 300, -k.Tf / 2);
                VeGhiChu(480, -hBe, hx + 100, 40);
                KichThuoc(false, new List<double> { 0, hm, hx }, -330);
            };
            return h;
        }

        // ─────────── 6. vai cột – dầm cầu trục ───────────
        private Hinh HinhVaiCot(int tl)
        {
            var k = KC.KhungDienHinh;
            var vai = k.Vai.OrderBy(v => v.YCot).First();
            var c = KC.Cot.First(x => Math.Abs(x.Cot.Y - vai.YCot) < 1 && x.Cot.Loai != Core.CauHinh.LoaiCot.Hoi).TietDien;
            var d = KC.DamCauTruc!; var ray = KC.Ray;
            int g = Math.Sign(vai.YRay - vai.YCot);
            double mat = g * c.H / 2, dau = mat + g * vai.ConSon;
            double uR = vai.LechTam; // tim ray so với tim cột
            double v0 = 0; // cao độ vai (mặt trên vai)
            double hR = _m.QuyTacKienTruc.CauTruc.ChieuCaoRay;
            double uMin = Math.Min(-c.H / 2, uR - d.B / 2) - 250, uMax = Math.Max(c.H / 2, uR + d.B / 2) + 250;
            var h = new Hinh { Ten = TenCT(6), TyLe = tl, U0 = uMin, U1 = uMax, V0 = -vai.ChieuCao - 500, V1 = d.H + hR + 250, LeTrai = 16, LePhai = 44, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                double top = d.H + hR + 200, bot = -vai.ChieuCao - 450;
                if (Thep)
                {
                    CotI(c, -c.H / 2, bot, top, top);
                    NetCat(-c.H / 2, c.H / 2, bot); NetCat(-c.H / 2, c.H / 2, top);
                    // Vai: cánh trên, cánh dưới vát, bản bụng; sườn cột tại cánh vai
                    double t = 12;
                    Da("KC-BANMA", new[] { (mat, v0), (dau, v0), (dau, v0 - vai.ChieuCao * 0.5), (mat, v0 - vai.ChieuCao) });
                    Duong("KC-BANMA", mat, v0 - t, dau, v0 - t);
                    foreach (var v in new[] { v0 - t / 2, v0 - vai.ChieuCao + t / 2 }) ChuNhat("KC-BANMA", -c.H / 2 + c.Tf, v - 6, c.H / 2 - c.Tf, v + 6);
                    GhiChu($"Vai cột: bụng PL12, cánh PL{t:0}x{c.B:0}; công xôn {vai.ConSon:0}, cao {vai.ChieuCao:0} → {vai.ChieuCao * 0.5:0}", (mat + dau) / 2, v0 - vai.ChieuCao * 0.6);
                    GhiChu("Sườn cột PL12 tại cao độ cánh vai", -c.H / 2 + c.Tf + 10, v0 - vai.ChieuCao + 6);
                }
                else
                {
                    Da("KC-BETONG", new[] { (-c.H / 2, bot), (-c.H / 2, top) }, false);
                    Da("KC-BETONG", new[] { (c.H / 2, top), (c.H / 2, mat > 0 ? v0 - vai.ChieuCao : bot) }, false);
                    Da("KC-BETONG", new[] { (mat, v0 - vai.ChieuCao), (dau, v0 - vai.ChieuCao * 0.5), (dau, v0), (mat, v0) }, false);
                    NetCat(-c.H / 2, c.H / 2, bot); NetCat(-c.H / 2, c.H / 2, top);
                    ChuNhat("KC-BANMA", uR - d.B / 2 - 30, v0 - 12, uR + d.B / 2 + 30, v0);
                    GhiChu($"Vai cột BTCT công xôn {vai.ConSon:0}, cao {vai.ChieuCao:0}; thép vai 4Φ18 neo vào cột ≥ 30Φ; bản mã chôn sẵn PL12", (mat + dau) / 2, v0 - vai.ChieuCao * 0.6);
                }
                // Dầm cầu trục (mặt cắt) đặt trên vai
                double u0 = uR;
                var p = new List<(double, double)>
                {
                    (u0 - d.B / 2, v0), (u0 + d.B / 2, v0), (u0 + d.B / 2, v0 + d.Tf), (u0 + d.Tw / 2, v0 + d.Tf), (u0 + d.Tw / 2, v0 + d.H - d.Tf), (u0 + d.B / 2, v0 + d.H - d.Tf),
                    (u0 + d.B / 2, v0 + d.H), (u0 - d.B / 2, v0 + d.H), (u0 - d.B / 2, v0 + d.H - d.Tf), (u0 - d.Tw / 2, v0 + d.H - d.Tf), (u0 - d.Tw / 2, v0 + d.Tf), (u0 - d.B / 2, v0 + d.Tf),
                };
                Da("KC-DAMCT", p);
                // Sườn đầu dầm (nét khuất phía sau)
                Duong("KC-DAMCT", u0 - d.B / 2 + 10, v0 + d.Tf, u0 - d.B / 2 + 10, v0 + d.H - d.Tf);
                // Ray
                double rb = ray?.B ?? 100;
                Da("KC-DAMCT", new[] { (u0 - rb / 2, v0 + d.H), (u0 + rb / 2, v0 + d.H), (u0 + rb / 4, v0 + d.H + hR * 0.3), (u0 + rb / 6, v0 + d.H + hR * 0.7), (u0 + rb / 3, v0 + d.H + hR * 0.75), (u0 + rb / 3, v0 + d.H + hR), (u0 - rb / 3, v0 + d.H + hR), (u0 - rb / 3, v0 + d.H + hR * 0.75), (u0 - rb / 6, v0 + d.H + hR * 0.7), (u0 - rb / 4, v0 + d.H + hR * 0.3) });
                // Kẹp ray + bu lông
                foreach (var s in new[] { -1, 1 })
                {
                    ChuNhat("KC-BANMA", u0 + s * rb / 2, v0 + d.H, u0 + s * (rb / 2 + 60), v0 + d.H + 14);
                    BuLongXien(u0 + s * (rb / 2 + 35), v0 + d.H - d.Tf - 20, 0, 1, d.Tf + 60, 16);
                    BuLongXien(u0 + s * (d.B / 2 - 35), v0 - 12 - 20, 0, 1, d.Tf + 12 + 50, 20);
                }
                Duong("KT-TRUC", u0, v0 - vai.ChieuCao * 0.5 - 60, u0, v0 + d.H + hR + 120);
                Duong("KT-TRUC", 0, bot - 30, 0, top + 30);
                GhiChu($"Dầm cầu trục {d.Ten}", u0 + d.B / 2, v0 + d.H * 0.55);
                GhiChu($"{TenRay}, kẹp ray + bu lông M16 a600", u0 + rb / 3, v0 + d.H + hR * 0.85);
                GhiChu($"4M20 liên kết dầm – vai, lỗ ô van chỉnh ray", u0 + d.B / 2 - 35, v0 - 5);
                VeGhiChu(uMax + 100, -vai.ChieuCao - 500, d.H + hR + 200, 44);
                KichThuoc(true, new List<double> { 0, u0 }, -vai.ChieuCao - 420);
                KichThuoc(false, new List<double> { v0 - vai.ChieuCao, v0, v0 + d.H, v0 + d.H + hR }, uMin + 60);
                MocCaoDo(Math.Min(mat, dau), v0, CaoDo(vai.ZVai) + " VAI", uMin + 30);
                MocCaoDo(u0, v0 + d.H + hR, CaoDo(vai.ZVai + d.H + hR) + " RAY", uMin + 30);
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var ds = new List<BangChuanBi>();
            var hang = new List<string[]> { new[] { "CT", "LIÊN KẾT", "CẤU TẠO CHÍNH" } };
            var cc = ChanCot;
            if (Thep)
            {
                hang.Add(new[] { "1", "Chân cột " + (KC.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp"), $"PL{cc.BanDeDay:0}x{cc.BanDeX:0}x{cc.BanDeY:0}; {cc.SoBuLong}M{cc.DuongKinh:0} L≥{cc.ChieuDaiNeo:0}" + (cc.CoSuonDe ? $"; sườn PL{cc.SuonDay:0}x{cc.SuonCao:0}" : "") + (cc.CoChot ? "; có chốt chịu cắt" : "") + (cc.DaTinh ? $"; đã tính, {Math.Round(cc.HeSoSuDung * 100):0}%" : "; cấu tạo sơ bộ") });
                hang.Add(new[] { "2", "Đỉnh cột – kèo (cứng)", $"bản bích PL{TBich:0}; bu lông M{D:0} {QC.MacBuLongLienKet}; sườn cột PL12" });
                if (Mai.Noc.Count > 0) hang.Add(new[] { "3", "Đỉnh nóc", $"2 bản bích PL{TBich:0}; bu lông M{D:0}" });
                if (KC.KhungDienHinh.MoiNoi.Any(y => !Mai.Noc.Any(n => Math.Abs(n - y) < 1))) hang.Add(new[] { "4", "Mối nối kèo", $"2 bản bích PL{TBich:0}, kéo dài cánh dưới 100; M{D:0}" });
            }
            else
            {
                hang.Add(new[] { "1", "Chân cột – cổ móng (ngàm)", "thép chờ nối chồng 30Φ, đổ liền khối" });
                hang.Add(new[] { "2", "Gối dầm mái (khớp)", "bản mã chôn sẵn PL12 + hàn, 2M20 chờ" });
                if (Mai.Noc.Count > 0) hang.Add(new[] { "3", "Đỉnh dầm mái", "xà gồ nóc trên bản mã chôn sẵn" });
            }
            hang.Add(new[] { "5", "Xà gồ – kèo", $"bản mã PL6, 2M12; xà gồ {KC.XaGoMai.Ten}" });
            if (KC.KhungDienHinh.Vai.Count > 0) hang.Add(new[] { "6", "Vai cột – dầm cầu trục", $"dầm {KC.DamCauTruc?.Ten}; {TenRay}; 4M20" });
            if (Thep && KC.GiangCotDs.Count > 0) { var (md, _) = HinhHocKhungKc.BuLongGiang(KC.GiangCotDs[0].TietDien); hang.Add(new[] { "7", "Bản mã giằng cột", md > 0 ? $"PL10 hàn cánh cột; {md}M16/đầu + 1M16 giao X" : "PL10 hàn cánh cột; thanh tròn ren đầu + tăng đơ" }); }
            if (Thep && KC.DamSanPhu.Count > 0) hang.Add(new[] { "8", "Dầm phụ – dầm chính sàn", $"bản mã PL10 hàn bụng dầm chính; {new HinhHocKhungKc(_m).BuLongDamPhu}M16/đầu" });
            ds.Add(Bang("DANH MỤC CHI TIẾT LIÊN KẾT", new double[] { 12, 55, _c.KhungTen.Rong - 67 }, new[] { true, false, false }, hang));
            var q = _m.QuyTacKetCau;
            ds.Add(BangGhiChu(new[]
            {
                $"Thép bản, thép hình {q.Thep.MacThep}; bu lông liên kết {QC.MacBuLongLienKet}, bu lông neo {QC.MacBuLong}; que hàn N42 (E43xx), chiều cao đường hàn góc tối thiểu {QC.ChieuCaoDuongHan:0} mm nếu không ghi.",
                "Lỗ bu lông khoan, đường kính lỗ = d + 2 (bu lông neo d + 6); bu lông bản bích xiết đủ lực theo quy định của nhà sản xuất.",
                (cc.DaTinh ? "Chân cột (bản đế, bu lông neo, sườn, đường hàn) đã tính theo phản lực, xem thuyết minh. Các liên kết còn lại" : "Kích thước bản mã, số bu lông, đường hàn") + " là SƠ BỘ theo cấu tạo (CHƯA tính liên kết); kỹ sư tính kiểm tra với nội lực trong thuyết minh trước khi phát hành.",
                "Làm sạch bề mặt Sa 2,5, sơn lót chống gỉ + 2 lớp sơn phủ; mối hàn hiện trường sơn dặm sau khi lắp.",
            }));
            return ds;
        }
    }
}
