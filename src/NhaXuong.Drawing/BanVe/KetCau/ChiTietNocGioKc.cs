using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using LK = NhaXuong.Core.KetCau.LienKetNocGio;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ "CHI TIẾT NÓC GIÓ": khung nóc gió, 9 chân trụ – kèo chính, 10 đỉnh kèo nóc, 11 xà gồ đỡ tôn, bảng thép và bu lông một khung.
    /// Hình lấy ở <see cref="HinhNocGio"/>, bản thép và bu lông ở <see cref="LienKetNocGio"/> nên khớp thống kê, dự toán, IFC, SketchUp.</summary>
    public sealed class ChiTietNocGioKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT NÓC GIÓ";
        private readonly NocGioKc _n;
        private readonly string _toLienKet;
        public ChiTietNocGioKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, string toLienKet) : base(m, ChiTietLienKetKc.ChuLon(c, tc), tc)
        {
            _n = m.KetCau.NocGio.First(n => n.X.Count > 0); _toLienKet = toLienKet;
        }
        public static bool CanLap(MoHinhKetCau kc) => kc.NocGio.Any(n => n.X.Count > 0);
        protected override string TieuDeTo => TenBanVe;

        private static readonly int[] TlKhung = { 15, 20, 25, 30, 40 }, TlChiTiet = { 2, 5, 5, 10, 10 };
        protected override int SoMuc => TlKhung.Length;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        private CuaTroiDinhVi C => _n.ViTri;
        private double DoDoc => Mai.DoDoc / 100;
        private double Cos => Mai.CosAlpha;
        private string CapBen => _m.QuyTacKetCau.ChanCot.MacBuLongLienKet;
        private BuLongNocGio Bl(int i) => _n.BuLong[i];

        protected override List<Hinh> TaoHinh(int muc)
        {
            int a = TlKhung[muc], b = TlChiTiet[muc];
            return new List<Hinh> { OKhung(a), OChanTru(b), OBanDe(b), ODinh(b), OBich(b), OXaGoDo(b) };
        }

        // ─────────── khung nóc gió ───────────
        private Hinh OKhung(int tl)
        {
            var hinh = HinhNocGio.Dung(C, Mai);
            double z0 = Mai.Zt(C.YTim), t = HinhNocGio.TimTru(C), dMep = C.Rong / 2 + C.Vuon, uK = dMep + 150, hk = KC.Keo.H / Cos, tf = Thep ? KC.Keo.Tf / Cos : 0;
            double dDau = hinh.Where(g => g.Phan == PhanNocGio.KeoNoc).Max(g => g.Bien.Max(p => p.Y)) - C.YTim;
            double Zk(double u) => -DoDoc * Math.Abs(u);
            var h = OHinh("KHUNG NÓC GIÓ", tl, -uK, Zk(uK) - hk, uK, C.ZDinh - z0 + 10, 1, 2);
            h.Ve = hh =>
            {
                foreach (int g in new[] { -1, 1 })
                {
                    Duong("KC-KEO", 0, 0, g * uK, Zk(uK)); Duong("KC-KEO", 0, -hk, g * uK, Zk(uK) - hk);
                    if (Thep) { Duong("KC-KEO", 0, -tf, g * uK, Zk(uK) - tf); Duong("KC-KEO", 0, -hk + tf, g * uK, Zk(uK) - hk + tf); }
                    NetCatDung(Zk(uK) - hk, Zk(uK), g * uK);
                }
                foreach (var g in hinh)
                {
                    var b = g.Bien.Select(p => (U: p.Y - C.YTim, V: p.Z - z0)).ToList();
                    bool ton = g.Phan is PhanNocGio.TonMai or PhanNocGio.TonDiem or PhanNocGio.TonChan;
                    Da(ton ? "KC-CHITIET" : g.Phan is PhanNocGio.XaGoDo or PhanNocGio.XaGoMai ? "KC-XAGO" : g.Phan == PhanNocGio.BanDe ? "KC-BANMA" : "KC-KEO", b);
                    if (g.Phan is PhanNocGio.Tru or PhanNocGio.KeoNoc or PhanNocGio.DiemTreo)
                    {
                        // Nét cánh song song hai cạnh dài
                        (double, double) Lui((double U, double V) p, (double U, double V) q) { double du = q.U - p.U, dv = q.V - p.V, l = Math.Sqrt(du * du + dv * dv); return (p.U + du / l * HinhNocGio.DayCanh, p.V + dv / l * HinhNocGio.DayCanh); }
                        Da("KC-KEO", new[] { Lui(b[0], b[3]), Lui(b[1], b[2]) }, false); Da("KC-KEO", new[] { Lui(b[2], b[1]), Lui(b[3], b[0]) }, false);
                    }
                }
                double zn = C.Cao;
                Duong(LopTim, 0, -hk - 2 * tl, 0, C.ZDinh - z0 + 3 * tl);
                (double U, double V) Tam(PhanNocGio p) { var x = _n.Thanh.First(y => y.Phan == p && y.Ben > 0); return ((x.Dau.Y + x.Cuoi.Y) / 2 - C.YTim, (x.Dau.Z + x.Cuoi.Z) / 2 - z0); }
                var tru = Tam(PhanNocGio.Tru); var treo = Tam(PhanNocGio.DiemTreo);
                var diem = hinh.First(g => g.Phan == PhanNocGio.TonDiem && g.Ben > 0).Bien; var chan = hinh.First(g => g.Phan == PhanNocGio.TonChan && g.Ben > 0).Bien;
                var xgDo = _n.Thanh.Where(x => x.Phan == PhanNocGio.XaGoDo && x.Ben > 0).OrderByDescending(x => x.Dau.Z).First();
                GhiChu($"Tôn mái nóc dày {Mai.DayTon:0.##}", dMep - 250, C.ZDinh - z0 - DoDoc * (dMep - 250));
                GhiChu($"Kèo nóc {_n.Khung.Ten}, dài {_n.Thanh.First(x => x.Phan == PhanNocGio.KeoNoc).Dai:0}", dDau - 200, zn - DoDoc * (dDau - 200) - 80);
                GhiChu($"Đoạn treo {_n.Khung.Ten}, hàn góc quanh hf = {LK.DuongHan:0}", treo.U, treo.V);
                GhiChu("Tôn diềm", diem.Max(p => p.Y) - C.YTim, diem.Average(p => p.Z) - z0 - 60);
                GhiChu($"Xà gồ {_n.XaGoDo.Ten} đỡ tôn", xgDo.Dau.Y - C.YTim, xgDo.Dau.Z - z0);
                GhiChu($"Trụ {_n.Khung.Ten}, đỉnh hàn góc quanh vào kèo nóc hf = {LK.DuongHan:0}", tru.U, tru.V - 150);
                GhiChu("Tôn chân", chan.Max(p => p.Y) - C.YTim, chan.Min(p => p.Z) - z0 + 120);
                GhiChu(Thep ? $"Kèo chính {KC.Keo.Ten}" : $"Dầm mái BTCT {KC.Keo.Ten}", uK - 200, Zk(uK - 200) - hk * 0.6);
                GhiChuPhai();
                KtDuoi(new[] { -dDau, -t, 0, t, dDau }); KtDuoi(new[] { -dMep, dMep }, 1);
                KtTrai(new[] { 0, zn, C.ZDinh - z0 });
                KyHieuCT(9, -t, Zk(t)); KyHieuCT(10, 0, zn - 80);
                KyHieuCT(11, C.YTim - xgDo.Dau.Y, xgDo.Dau.Z - z0);
            };
            return h;
        }

        // ─────────── 9. chân trụ – kèo chính (vẽ theo phương mái: kèo nằm ngang, trụ đứng) ───────────
        private Hinh OChanTru(int tl)
        {
            const double B = 230, h2 = HinhNocGio.CaoThep / 2, tf = HinhNocGio.DayCanh, bd = HinhNocGio.DayBanDe, D = LK.DBuLong, dinh = 250;
            double duoi = -190, e = LK.BuLongDoc / 2;
            var h = OHinh($"CHI TIẾT 9 – CHÂN TRỤ – {(Thep ? "KÈO CHÍNH" : "DẦM MÁI")}", tl, -B, duoi, B, dinh, 1, 2);
            h.Ve = hh =>
            {
                if (Thep)
                {
                    ThepCat("KC-KEO", -B, -KC.Keo.Tf, B, 0);
                    Duong("KC-KEO", -B, -KC.Keo.Tf, -B, duoi); Duong("KC-KEO", B, -KC.Keo.Tf, B, duoi);
                    ThepCat("KC-BANMA", -LK.DaySuonKeo / 2, duoi, LK.DaySuonKeo / 2, -KC.Keo.Tf);
                    foreach (int s in new[] { -1, 1 }) Han(s * LK.DaySuonKeo / 2, -KC.Keo.Tf, s, -1, LK.DuongHan);
                }
                else { BeTongCat(new[] { (-B, duoi), (B, duoi), (B, 0.0), (-B, 0.0) }); Da("KC-MONG", new[] { (-B, duoi), (-B, 0.0), (B, 0.0), (B, duoi) }, false); }
                NetCat(-B, B, duoi);
                ThepCat("KC-BANMA", -HinhNocGio.DaiBanDe / 2, 0, HinhNocGio.DaiBanDe / 2, bd);
                foreach (int s in new[] { -1, 1 })
                {
                    ThepCat("KC-KEO", Math.Min(s * h2, s * (h2 - tf)), bd, Math.Max(s * h2, s * (h2 - tf)), dinh);
                    Han(s * h2, bd, s, 1, LK.DuongHan);
                    if (Thep) BuLongDep(s * e, -KC.Keo.Tf, 0, 1, LK.KepChanTru(KC.Keo), D);
                    else BuLongNeo(s * e, -125, bd, D);
                }
                NetCat(-h2, h2, dinh);
                Duong(LopTim, 0, duoi, 0, dinh + 3 * tl);
                GhiChu($"Trụ {_n.Khung.Ten}", h2, dinh - 50);
                GhiChu($"Hàn góc quanh chân trụ hf = {LK.DuongHan:0}", h2 + 3, bd + 3);
                GhiChu($"Bản đế {_n.BanThep[0].QuyCach}", HinhNocGio.DaiBanDe / 2, bd / 2);
                GhiChu(Thep ? $"{LK.BuLongChanTru}{Bl(0).QuyCach} ({CapBen}), lỗ Φ{D + 2:0}" : $"{LK.BuLongChanTru} bu lông hoá chất M{D:0} cắm sâu 125", e + D * 0.8, -KC.Keo.Tf * (Thep ? 1 : 0) - 6);
                if (Thep)
                {
                    GhiChu($"Cánh trên kèo chính {KC.Keo.Ten}", B - 40, -KC.Keo.Tf / 2);
                    GhiChu($"Sườn PL{LK.DaySuonKeo:0} hai bên bụng kèo dưới tim trụ, hàn hf = {LK.DuongHan:0}", LK.DaySuonKeo / 2, duoi + 45);
                }
                else GhiChu($"Dầm mái BTCT {KC.Keo.Ten}", B, duoi + 45);
                GhiChuPhai();
                KtDuoi(new[] { -HinhNocGio.DaiBanDe / 2, -e, e, HinhNocGio.DaiBanDe / 2 }); KtDuoi(new[] { -HinhNocGio.DaiBanDe / 2, HinhNocGio.DaiBanDe / 2 }, 1);
                KtTrai(new[] { 0, bd });
            };
            return h;
        }

        private Hinh OBanDe(int tl)
        {
            const double a = HinhNocGio.DaiBanDe / 2, b = LK.RongBanDe / 2, k = HinhNocGio.CaoThep / 2, m = HinhNocGio.RongCanh / 2, w = HinhNocGio.DayBung / 2, D = LK.DBuLong;
            double e = LK.BuLongDoc / 2, g = LK.BuLongNgang / 2, f = k - HinhNocGio.DayCanh;
            var h = OHinh("MẶT BẰNG BẢN ĐẾ TRỤ", tl, -a, -b, a, b, 2, 2);
            h.Ve = hh =>
            {
                ChuNhat("KC-BANMA", -a, -b, a, b);
                foreach (int s in new[] { -1, 1 }) ThepCat("KC-KEO", Math.Min(s * k, s * f), -m, Math.Max(s * k, s * f), m);
                ThepCat("KC-KEO", -f, -w, f, w);
                foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) BuLongMatDep(s * e, q * g, D);
                Duong(LopTim, -a - 3 * tl, 0, a + 3 * tl, 0); Duong(LopTim, 0, -b - tl, 0, b + 3 * tl);
                GhiChu($"{LK.BuLongChanTru}M{D:0}, lỗ Φ{D + 2:0}", e + D, g);
                GhiChu($"Trụ {_n.Khung.Ten}", k, -m * 0.3);
                GhiChu($"Bản đế {_n.BanThep[0].QuyCach}", a, -b + 12);
                GhiChuPhai();
                KtDuoi(new[] { -a, -e, e, a }); KtDuoi(new[] { -a, a }, 1);
                KtTrai(new[] { -b, -g, g, b }); KtTrai(new[] { -b, b }, 1);
            };
            return h;
        }

        // ─────────── 10. đỉnh kèo nóc ───────────
        private double CaoBich => LK.CaoBich(Cos);
        /// <summary>Hai hàng bu lông đối xứng qua tim kèo nóc tại mặt bích.</summary>
        private double[] HangBich { get { double tam = -HinhNocGio.CaoThep / Cos / 2 - DoDoc * LK.DayBich; return new[] { tam - LK.HangBich / 2, tam + LK.HangBich / 2 }; } }

        private Hinh ODinh(int tl)
        {
            const double L = 290, t = LK.DayBich, D = LK.DBuLong;
            double s = DoDoc, hk = HinhNocGio.CaoThep / Cos, tf = HinhNocGio.DayCanh / Cos, vB = -CaoBich;
            var h = OHinh("CHI TIẾT 10 – ĐỈNH KÈO NÓC GIÓ", tl, -L, Math.Min(vB, -s * L - hk), L, 0, 2, 0);
            h.Ve = hh =>
            {
                foreach (int g in new[] { -1, 1 })
                {
                    foreach (double v in new[] { 0, -hk + tf })
                    {
                        var d = new[] { (g * t, v - s * t), (g * L, v - s * L), (g * L, v - s * L - tf), (g * t, v - s * t - tf) };
                        To("KC-KEO", d, MauToMau.Dac); Da("KC-KEO", d);
                    }
                    NetCatDung(-s * L - hk, -s * L, g * L);
                    ThepCat("KC-BANMA", Math.Min(0, g * t), vB, Math.Max(0, g * t), 0);
                    Han(g * t, -s * t - tf, g, -1, LK.DuongHan); Han(g * t, -s * t - hk + tf, g, 1, LK.DuongHan);
                }
                foreach (var v in HangBich) BuLongDep(-t, v, 1, 0, 2 * t, D);
                Duong(LopTim, 0, vB - 3 * tl, 0, 3 * tl);
                GhiChu($"Kèo nóc {_n.Khung.Ten}", L - 50, -s * (L - 50) - tf / 2);
                GhiChu($"{LK.BuLongDinh}{Bl(1).QuyCach} ({CapBen}), lỗ Φ{D + 2:0}", t + D, HangBich[1]);
                GhiChu($"Hàn bản bích – kèo nóc hf = {LK.DuongHan:0}, hai phía cánh và bụng", t + 3, -s * t - hk + tf + 3);
                GhiChu($"2 bản bích {_n.BanThep.First(b => b.Ten.StartsWith("Bản bích")).QuyCach}", t, vB + 6);
                GhiChuPhai();
                KtTrai(HangBich.Concat(new[] { vB, 0.0 })); KtTrai(new[] { vB, 0.0 }, 1);
            };
            return h;
        }

        private Hinh OBich(int tl)
        {
            const double w = LK.RongBich / 2, g = LK.DayBuLongBich / 2, D = LK.DBuLong;
            double vB = -CaoBich;
            var h = OHinh("MẶT BÍCH CHI TIẾT 10", tl, -w, vB, w, 0, 2, 2);
            h.Ve = hh =>
            {
                ChuNhat("KC-BANMA", -w, vB, w, 0);
                ChuICat("KC-KEO", _n.Khung, 0, -DoDoc * LK.DayBich, Math.Min(HinhNocGio.CaoThep / Cos, CaoBich - DoDoc * LK.DayBich));
                foreach (var v in HangBich) foreach (int s in new[] { -1, 1 }) BuLongMatDep(s * g, v, D);
                Duong(LopTim, 0, vB - tl, 0, 3 * tl);
                GhiChu($"{LK.BuLongDinh}M{D:0}, lỗ Φ{D + 2:0}", g + D, HangBich[1]);
                GhiChu($"Bản bích {_n.BanThep.First(b => b.Ten.StartsWith("Bản bích")).QuyCach}", w, vB + 12);
                GhiChuPhai();
                KtTrai(HangBich.Concat(new[] { vB, 0.0 })); KtTrai(new[] { vB, 0.0 }, 1);
                KtDuoi(new[] { -w, -g, g, w }); KtDuoi(new[] { -w, w }, 1);
            };
            return h;
        }

        // ─────────── 11. xà gồ C đỡ tôn (vẽ theo phương trụ) ───────────
        private Hinh OXaGoDo(int tl)
        {
            const double H = HinhNocGio.CaoThep, tf = HinhNocGio.DayCanh, W = HinhNocGio.CaoXaGoDo, F = HinhNocGio.CanhXaGoDo, D = LK.DBuLongXaGo, tren = 90, duoi = -150;
            double t = _n.XaGoDo.Tw, mep = _n.XaGoDo.Tf;
            var h = OHinh("CHI TIẾT 11 – XÀ GỒ ĐỠ TÔN – TRỤ, ĐOẠN TREO", tl, -H, duoi, W + 25, tren, 1, 2);
            h.Ve = hh =>
            {
                ThepCat("KC-KEO", -H, duoi, -H + tf, tren); ThepCat("KC-KEO", -tf, duoi, 0, tren);
                NetCat(-H, 0, duoi); NetCat(-H, 0, tren);
                // Bản đỡ nằm trên bụng xà gồ
                ThepCat("KC-BANMA", 0, 0, LK.DaiBanDo, LK.DayBanDo); Han(0, LK.DayBanDo, 1, 1, LK.DuongHan);
                foreach (var (u0, v0, u1, v1) in new[] { (0.0, -t, W, 0.0), (0, -F, t, 0), (W - t, -F, W, 0), (t, -F, mep, -F + t), (W - mep, -F, W - t, -F + t) }) ThepCat("KC-XAGO", u0, v0, u1, v1, false);
                Da("KC-XAGO", new[] { (0.0, 0.0), (W, 0), (W, -F), (W - mep, -F), (W - mep, -F + t), (W - t, -F + t), (W - t, -t), (t, -t), (t, -F + t), (mep, -F + t), (mep, -F), (0, -F) });
                foreach (double u in new[] { LK.BuLongDo1, LK.BuLongDo2 }) BuLongDep(u, -t, 0, 1, t + LK.DayBanDo, D);
                // Tôn treo thẳng đứng nên nghiêng theo độ dốc mái so với trụ; vít tự khoan vào cánh xà gồ
                double k = DoDoc, v2 = duoi + 10, v3 = 20;
                double Ut(double v) => W + 1 - (v + F / 2) * k + F / 2 * k;
                Da("KC-CHITIET", new[] { (Ut(v3), v3), (Ut(v2), v2), (Ut(v2) + 1.5, v2), (Ut(v3) + 1.5, v3) });
                Duong("KC-BULONG", W - 18, -F / 2, Ut(-F / 2) + 5, -F / 2); ChuNhat("KC-BULONG", Ut(-F / 2) + 2, -F / 2 - 5, Ut(-F / 2) + 6, -F / 2 + 5);
                GhiChu($"{LK.BuLongMoiXaGo}{Bl(2).QuyCach} ({BuLongKc.CapBenXaGo})", LK.BuLongDo2 + D * 0.9, LK.DayBanDo + 8);
                GhiChu($"Bản đỡ {_n.BanThep.First(b => b.Ten.StartsWith("Bản đỡ")).QuyCach}, hàn vào cánh hf = {LK.DuongHan:0}", LK.DaiBanDo - 6, LK.DayBanDo / 2);
                GhiChu($"Xà gồ {_n.XaGoDo.Ten}, bụng nằm trên", W - t / 2, -8);
                GhiChu($"Vít tự khoan bắt tôn dày {Mai.DayTon:0.##}", Ut(-F / 2) + 6, -F / 2);
                GhiChu("Tôn diềm hoặc tôn chân, treo thẳng đứng", Ut(-105), -105);
                GhiChu($"Trụ hoặc đoạn treo {_n.Khung.Ten}", 0, duoi + 12);
                GhiChuPhai();
                KtDuoi(new[] { 0, LK.BuLongDo1, LK.BuLongDo2, W }); KtDuoi(new[] { -H, 0, W }, 1);
                KtTrai(new[] { -F, 0 });
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var hang = new List<string[]> { new[] { "TÊN", "QUY CÁCH", "SL", "L (mm)", "kg" } };
            double tong = 0;
            void T(string ten, string qc, int sl, string dai, double kg) { hang.Add(new[] { ten, qc, sl.ToString(), dai, So(kg, "0.0") }); tong += kg; }
            foreach (var (p, ten) in new[] { (PhanNocGio.Tru, "Trụ"), (PhanNocGio.KeoNoc, "Kèo nóc"), (PhanNocGio.DiemTreo, "Đoạn treo") })
            {
                var t = _n.Thanh.Where(x => x.Phan == p).ToList();
                T(ten, _n.Khung.Ten, t.Count, So(t[0].Dai, "0"), t.Sum(x => Math.Round(x.Dai)) / 1000 * _n.Khung.KgM);
            }
            foreach (var b in _n.BanThep.Where(b => b.SoMotKhung > 0)) T(b.Ten, b.QuyCach, b.SoMotKhung, "", b.SoMotKhung * b.Kg);
            foreach (var b in _n.BuLong) T("Bu lông " + char.ToLowerInvariant(b.Ten[0]) + b.Ten.Substring(1), b.QuyCach, b.SoMotKhung, "", b.SoMotKhung * b.Dai / 1000 * BuLongKc.KgM(b.D));
            hang.Add(new[] { "TỔNG MỘT KHUNG", "", "", "", So(tong, "0.0") });
            int soKhung = KC.NocGio.Sum(n => n.X.Count);
            string to = _toLienKet.Contains("KC-") ? _toLienKet.Substring(_toLienKet.LastIndexOf("KC-", StringComparison.Ordinal)) : _toLienKet;
            return new List<BangChuanBi>
            {
                Bang("THÉP MỘT KHUNG NÓC GIÓ (SƠ BỘ)", new double[] { 72, 44, 14, 20, 20 }, new[] { false, true, true, true, true }, hang, hHang: 5.5),
                BangGhiChu(new[]
                {
                    "Hình dạng theo bản vẽ mẫu khung K3. Bu lông, bản thép, đường hàn trên tờ này là CẤU TẠO SƠ BỘ, chưa kiểm tra bền.",
                    $"Số khung nóc gió: {soKhung}. Bề rộng cánh {HinhNocGio.RongCanh:0} của thép I{HinhNocGio.CaoThep:0} là giả định.",
                    "Mỗi nửa khung (trụ, kèo nóc, đoạn treo) hàn sẵn ở xưởng; ngoài công trường bắt bu lông chân trụ và đỉnh kèo nóc.",
                    "Chi tiết 9 và 11 vẽ theo phương mái (trụ vuông góc với kèo chính).",
                    Thep ? $"Xà gồ mái nóc gió {_n.XaGoMai.Ten} liên kết với kèo nóc như chi tiết 5, tờ {to}." : $"Xà gồ mái nóc gió {_n.XaGoMai.Ten} bắt 2M12 vào bản mã PL{LK.DayBanMaXaGo:0} hàn trên kèo nóc.",
                }),
            };
        }
    }
}
