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
    /// <summary>Tờ "CHI TIẾT CẤU KIỆN" (bản vẽ gia công, mỗi cấu kiện một tờ): mặt đứng cấu kiện ở tỷ lệ lớn với từng bản thép đánh số,
    /// lỗ bu lông, sườn, bản mã; mặt cánh nhìn chính diện có lỗ; mặt bích hai đầu; mặt cắt tiết diện; bản đế (cột); sơ đồ vị trí trong khung;
    /// bảng chi tiết bản thép (quy cách, số lượng, số lỗ, khối lượng) và bảng bu lông. Số liệu lấy từ <see cref="HinhHocKhungKc.DanhSachCauKien"/>
    /// nên luôn khớp tờ mặt đứng triển khai khung.</summary>
    public sealed class ChiTietCauKienKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT CẤU KIỆN";
        private readonly int _so;
        private readonly string _toKhung;
        public ChiTietCauKienKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, int so, string toKhung) : base(m, c, tc) { _so = so; _toKhung = toKhung; }

        public static int SoTo(MoHinhDaDung m) => KhungTrienKhaiKc.SoTo(m.KetCau) == 0 ? 0 : new HinhHocKhungKc(m).DanhSachCauKien().Count;

        private HinhHocKhungKc? _hhk;
        private HinhHocKhungKc HH => _hhk ??= new HinhHocKhungKc(_m);
        private HinhHocKhungKc.CauKienGC CK => HH.DanhSachCauKien()[_so];
        private string TenCK => string.Join(", ", CK.Ma);
        /// <summary>Tên tờ (khung tên): tối đa 3 mã, nhiều hơn ghi "mã đầu … mã cuối (n CK)" để không tràn ô tên bản vẽ.</summary>
        protected override string TieuDeTo => $"{TenBanVe} {TenNgan}";
        /// <summary>Danh sách mã gọn cho tên tờ, tên hình, tên bảng: "DS2-AB.1 … DS3-CD.2" khi quá 3 mã / quá dài (danh sách đủ ở ghi chú 1 và sơ đồ vị trí).</summary>
        private string TenNgan => CK.Ma.Count <= 3 && TenCK.Length <= 26 ? TenCK : $"{CK.Ma[0]} … {CK.Ma[CK.Ma.Count - 1]}";
        private static readonly int[] Muc = { 15, 20, 25, 30, 40, 50, 75, 100 };
        protected override int SoMuc => Muc.Length;
        private double D => HH.D;

        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc], tn = muc == 0 ? 5 : muc <= 2 ? 10 : muc <= 5 ? 15 : 20;
            var ds = new List<Hinh>();
            if (CK.Cot != null)
            {
                ds.Add(HinhCot(tl));
                ds.Add(HinhCanhCot(tl));
                if (CK.Cot.Vat)
                {
                    var chan = CK.Cot.Kc!.TietDienChan!;
                    ds.Add(HinhMatCat(CK.Cot.GiatCap ? "MẶT CẮT CHÂN ĐOẠN VÁT" : "MẶT CẮT CHÂN CỘT", tn, chan, chan.H));
                    ds.Add(HinhMatCat(CK.Cot.GiatCap ? "MẶT CẮT ĐOẠN DƯỚI, ĐẦU CỘT" : "MẶT CẮT ĐẦU CỘT", tn, CK.Cot.Td, CK.Cot.Td.H));
                }
                else ds.Add(HinhMatCat("MẶT CẮT 1-1", tn, CK.Cot.Td, CK.Cot.Td.H));
                ds.Add(HinhBanDe(tn));
            }
            else if (CK.DoanDam is { } dd)
            {
                ds.Add(HinhDam(tl));
                ds.AddRange(MatBichDam(dd, tn));
                ds.Add(HinhMatCat("MẶT CẮT 1-1", tn, dd.Dam.Td, dd.Dam.Td.H));
            }
            else
            {
                var d = CK.Doan!;
                ds.Add(HinhKeo(tl));
                ds.Add(HinhCanhKeo(tl));
                ds.AddRange(MatBichKeo(d, tn));
                double h0 = HH.HKeo(d.Y0 + 1), h1 = HH.HKeo(d.Y1 - 1);
                ds.Add(HinhMatCat("MẶT CẮT 1-1", tn, KC.Keo, Math.Max(h0, h1)));
                if (Math.Abs(h0 - h1) > 1) ds.Add(HinhMatCat("MẶT CẮT 2-2", tn, KC.Keo, Math.Min(h0, h1)));
            }
            int tt = tn;
            foreach (var t in CK.Tam.Where(t => t.VeRieng)) ds.Add(HinhTam(t, t.Dai > 900 || t.Rong > 900 ? 2 * tt : tt));
            if (CK.Cot != null)
            {
                var cc = HH.ChanCotCua(CK.Cot!.TdChan);
                ds.Add(HinhBuLong(tt, cc.DuongKinh, cc.DaiThanhNeo, Math.Max(120, 4 * cc.DuongKinh), true, $"BU LÔNG NEO M{cc.DuongKinh:0} L={cc.DaiThanhNeo:0}"));
            }
            else
            {
                var b = CK.BuLong.FirstOrDefault(x => x.Ten.StartsWith("M") && !x.Ten.StartsWith("M12"));
                if (b != null && TachBuLong(b.Ten, out double dd, out double ll)) ds.Add(HinhBuLong(tn == 5 ? 2 : 5, dd, ll, Math.Min(ll - 10, 2 * dd + 6), false, $"BU LÔNG {b.Ten} ({b.Mac})"));
            }
            ds.Add(HinhViTri(muc <= 3 ? 300 : muc <= 5 ? 400 : 500));
            return ds;
        }

        // ───────────────────────────── tiện ích ─────────────────────────────
        private readonly List<(string So, double U, double V)> _bong = new();
        /// <summary>Đánh dấu bản thép số `so` tại điểm (u, v); vẽ gom thành hàng bóng số phía trên hình (VeBong).</summary>
        private void Bong(string so, double u, double v) { if (!_bong.Any(b => b.So == so)) _bong.Add((so, u, v)); }

        private void VeBong(double vHang, int tl)
        {
            double r = 2.6 * tl, kc = 7.5 * tl;
            double uTruoc = double.MinValue;
            foreach (var (so, u, v) in _bong.OrderBy(b => b.U))
            {
                double ub = Math.Max(u, uTruoc + kc);
                uTruoc = ub;
                Tron("KC-CHITIET", ub, vHang, r);
                Chu(so, ub, vHang, 2.2, CanLe.Giua, kieu: "NX_TIEUDE", lop: "KC-CHITIET");
                double dv = v - vHang, du = u - ub, l = Math.Sqrt(du * du + dv * dv);
                if (l > r) Duong("KC-CHITIET", ub + du / l * r, vHang + dv / l * r, u, v);
                Cham("KC-CHITIET", u, v, 0.35 * tl);
            }
            _bong.Clear();
        }

        /// <summary>Lỗ bu lông nhìn cạnh (xuyên tấm dày t theo phương (cu, cv)) tại (u, v): hai nét lỗ + đường tâm.</summary>
        private void LoCanh(double u, double v, double cu, double cv, double t, double d)
        {
            double nu = -cv, nv = cu, r = (d + 2) / 2;
            foreach (int g in new[] { -1, 1 }) Duong("KC-BULONG", u + nu * g * r, v + nv * g * r, u + nu * g * r + cu * t, v + nv * g * r + cv * t);
            Duong("KT-TRUC", u - cu * 1.5 * d, v - cv * 1.5 * d, u + cu * (t + 1.5 * d), v + cv * (t + 1.5 * d));
        }

        private static bool TachBuLong(string ten, out double d, out double l)
        {
            d = l = 0;
            var m = System.Text.RegularExpressions.Regex.Match(ten, @"^M(\d+)x(\d+)");
            return m.Success && double.TryParse(m.Groups[1].Value, out d) && double.TryParse(m.Groups[2].Value, out l);
        }

        private void Lo(double u, double v, double d)
        {
            Tron("KC-BULONG", u, v, (d + 2) / 2);
            Duong("KT-TRUC", u - 1.2 * d, v, u + 1.2 * d, v);
            Duong("KT-TRUC", u, v - 1.2 * d, u, v + 1.2 * d);
        }

        // ───────────────────────────── cột ─────────────────────────────
        /// <summary>Mặt đứng cột nằm ngang: x = cao độ – chân cột, y = khoảng cách tới tim cột (phía phải khung ở trên).</summary>
        private Hinh HinhCot(int tl)
        {
            var c = CK.Cot!; var td = c.Td; var tdC = c.TdChan;
            double z0 = HH.ZChanCotCua(tdC);
            // Mép dưới (phía trái khung), mép trên (phía phải) và tim cột so với tim đầu cột, theo x; cột vát có mép trong xiên.
            var bc = HH.BienCot(c); double lech = c.YChan - c.Y, xHet = c.Vat ? bc.ZHetVat - z0 : 0, xBat = c.GiatCap ? bc.ZBatDauVat - z0 : 0;
            double yT(double x) => bc.Trai(z0 + x) - c.Y; double yP(double x) => bc.Phai(z0 + x) - c.Y; double yTim(double x) => bc.Tim(z0 + x) - c.Y;
            double xt0(double y) => HH.Mai.Zt(y) - z0;
            double L = Math.Max(xt0(c.Trai), Math.Max(xt0(c.Phai), xt0(c.Y)));
            var cc = HH.ChanCotCua(CK.Cot!.TdChan);
            double wDe = cc.BanDeY / 2;
            var vai = HH.Khung.Vai.Where(v => Math.Abs(v.YCot - c.Y) < 1).ToList();
            double vMax = Math.Max(wDe + Math.Abs(lech), td.H / 2 + vai.Select(v => v.ConSon).DefaultIfEmpty(0).Max());
            var sz = HH.SuonCotZ(c);
            // Cắt ngắn (nét cắt lượn) đoạn thân cột không có chi tiết để vẽ được tỷ lệ lớn (như tờ gia công KC1).
            var moc = new List<double> { 0, cc.CoSuonDe ? cc.SuonCao : 0, L };
            if (c.Vat) moc.Add(xHet);
            if (c.GiatCap) moc.Add(xBat);
            moc.AddRange(sz.Select(z => z - z0));
            foreach (var v in vai) { moc.Add(v.ZVai - z0 - v.ChieuCao); moc.Add(v.ZVai - z0); }
            foreach (int phia in new[] { -1, 1 })
                if (phia > 0 ? c != HH.Cots[HH.Cots.Count - 1] : c != HH.Cots[0]) moc.Add(HH.LienKetCotKeo(c, phia).ZDuoi - z0);
            foreach (var dam in HH.DamSans.Where(dm => dm.CotTrai == c || dm.CotPhai == c)) { var lk = HH.LienKetDamSan(dam); moc.Add(lk.ZDuoi - z0); moc.Add(lk.ZTren - z0); }
            moc = moc.Distinct().OrderBy(x => x).ToList();
            // Mọi khoảng thân cột trơn dài > 1,5 m (giữa chân cột, vai, sàn tầng, vùng liên kết kèo) đều cắt ngắn còn Gap.
            const double Gap = 250;
            var cats = new List<(double A, double B)>();
            for (int i = 0; i + 1 < moc.Count; i++) if (moc[i + 1] - moc[i] - 800 > 1500) cats.Add((moc[i] + 400, moc[i + 1] - 400));
            bool cat = cats.Count > 0;
            double X(double x)
            {
                double bot = 0;
                foreach (var (a, b) in cats)
                {
                    if (x >= b) bot += b - a - Gap;
                    else if (x > a) return x - bot - (x - a) + (x - a) / (b - a) * Gap;
                }
                return x - bot;
            }
            double XN(double xv)
            {
                double them = 0;
                foreach (var (a, b) in cats)
                {
                    double av = a - them;
                    if (xv >= av + Gap) them += b - a - Gap;
                    else if (xv > av) return a + (xv - av) / Gap * (b - a);
                }
                return xv + them;
            }
            double xt(double y) => X(xt0(y));
            // Cột cắt ngắn: tỷ lệ lớn gấp đôi tỷ lệ tờ, nhưng nếu chiều dài sau cắt vẫn dài thì giữ tỷ lệ tờ
            double lVe = X(L) + 700;
            int tlv = cat && lVe / Math.Max(10, tl / 2) <= 520 ? Math.Max(10, tl / 2) : tl;
            string? Nhan(int i, double a, double b) => So(Math.Round(XN(b)) - Math.Round(XN(a)), "0");
            void DoanNgang(string lop, double x0, double x1, double v)
            {
                double u = x0;
                foreach (var (a, b) in cats.Where(c => c.B > x0 && c.A < x1))
                {
                    Duong(lop, X(u), v, X(a), v);
                    u = b;
                }
                Duong(lop, X(u), v, X(x1), v);
            }
            // Đường theo mép cột: thẳng với cột thường, gãy tại chỗ hết vát với cột vát, giật vào tại chỗ giật cấp; ngắt ở các đoạn cắt ngắn.
            void DoanMep(string lop, double x0, double x1, Func<double, double> v)
            {
                double u = x0;
                foreach (var (a, b) in cats.Where(q => q.B > x0 && q.A < x1).Concat(new[] { (A: x1, B: x1) }))
                {
                    var xs = new List<double> { u };
                    if (c.GiatCap && xBat > u + 1 && xBat < a - 1) { xs.Add(xBat - 0.6); xs.Add(xBat); }
                    if (c.Vat && xHet > u + 1 && xHet < a - 1) xs.Add(xHet);
                    xs.Add(a);
                    Da(lop, xs.Select(x => (X(x), v(x))), false);
                    u = b;
                }
            }
            var h = new Hinh { Ten = $"MẶT ĐỨNG CỘT {TenNgan} (SL: {CK.SoLuongMotKhung * HH.SoKhung})", TyLe = tlv, U0 = -24 * tlv, U1 = X(L) + 8 * tlv, V0 = -vMax - 20 * tlv, V1 = vMax + 18 * tlv, LeTrai = 6, LePhai = 8, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                // Bao ngoài + đường cánh
                Duong("KC-COT", 0, yT(0), 0, yP(0));
                DoanMep("KC-COT", 0, xt0(c.Trai) - 12, yT);
                DoanMep("KC-COT", 0, xt0(c.Phai) - 12, yP);
                Da("KC-COT", new[] { (xt(c.Trai) - 12, -td.H / 2), (xt(c.Y) - 12, 0.0), (xt(c.Phai) - 12, td.H / 2) }, false);
                DoanMep("KC-COT", 0, xt0(c.Trai + td.Tf) - 12, x => yT(x) + td.Tf);
                DoanMep("KC-COT", 0, xt0(c.Phai - td.Tf) - 12, x => yP(x) - td.Tf);
                DoanMep(LopTim, -3 * tlv, L + 3 * tlv, yTim);
                foreach (var (ca, cb) in cats)
                    foreach (var (xc, xThat) in new[] { (X(ca), ca), (X(ca) + Gap, cb) })
                    {
                        double e = 40, t = yTim(xThat);
                        Da("KC-COT", new[] { (xc, yT(xThat) - 60), (xc, t - e), (xc - e, t - e / 2), (xc + e, t + e / 2), (xc, t + e), (xc, yP(xThat) + 60) }, false);
                    }
                double xa = cat ? cats[0].A : L;
                double x1b = Math.Max(320, xa * 0.55), x2b = Math.Max(320, xa * 0.8), x3b = Math.Max(320, xa * 0.68);
                bool ngoaiTren = c.GiatCap && c.Kc!.LechVat > 0;   // số 1 luôn là cánh ngoài liền của cột giật cấp
                Bong(ngoaiTren ? "2" : "1", x1b, yT(x1b) + td.Tf / 2);
                if (!td.CanNong) Bong(ngoaiTren ? "1" : "2", x2b, yP(x2b) - td.Tf / 2);
                if (!td.CanNong) Bong("3", x3b, yTim(x3b));
                if (c.GiatCap)
                {
                    // Bản giật cấp và sườn đứng dưới cánh trong đoạn vát
                    double xb = X(xBat), tb = CotVat.DayBanGiatCap(td), dS = HH.DaiSuonGiatCap(c);
                    int trong = c.Kc!.LechVat > 0 ? -1 : 1;   // phía giữa nhà
                    double yNgoai = -trong * (td.H / 2 - td.Tf), yTrong = trong * td.H / 2, yCanh = trong > 0 ? yP(xBat) - td.Tf / 2 : yT(xBat) + td.Tf / 2;
                    ThepCat("KC-BANMA", xb - tb, Math.Min(yNgoai, yTrong), xb, Math.Max(yNgoai, yTrong));
                    ChuNhat("KC-BANMA", xb - tb - dS, yCanh - 6, xb - tb, yCanh + 6);
                    Bong("3b", xb - tb / 2, (yCanh + yTrong) / 2);
                    Bong("3c", xb - tb - dS * 0.6, yCanh);
                    Bong("2a", xb + 180, (trong > 0 ? yP(xBat + 180) : yT(xBat + 180)) - trong * td.Tf / 2);
                    Bong("3a", xb + 320, yTim(xBat + 320));
                }
                // Bản đế (cắt) + bản đầu cột
                ThepCat("KC-BANMA", -cc.BanDeDay, lech - wDe, 0, lech + wDe);
                Bong("4", -cc.BanDeDay / 2, lech + wDe - 20);
                foreach (var y in cc.BuLong.Select(p => p.Y).Distinct()) LoCanh(-cc.BanDeDay, lech + y, 1, 0, cc.BanDeDay, cc.DuongKinh + 4);
                Da("KC-BANMA", new[] { (xt(c.Trai) - 12, -td.H / 2), (xt(c.Y) - 12, 0.0), (xt(c.Phai) - 12, td.H / 2), (xt(c.Phai), td.H / 2), (xt(c.Y), 0.0), (xt(c.Trai), -td.H / 2) });
                Bong("5", xt(c.Phai) - 6, td.H / 2 - 30);
                if (cc.CoSuonDe)
                    foreach (int g in new[] { -1, 1 })
                        Da("KC-BANMA", new[] { (0.0, lech + g * tdC.H / 2), (0.0, lech + g * wDe), (60.0, lech + g * wDe), (cc.SuonCao, (g > 0 ? yP(cc.SuonCao) : yT(cc.SuonCao)) + g * 20), (cc.SuonCao, g > 0 ? yP(cc.SuonCao) : yT(cc.SuonCao)) }, false);
                foreach (var u in cc.SuonBungTai(tdC.H - 2 * tdC.Tf)) ChuNhat("KC-BANMA", 0, lech + u - cc.SuonDay / 2, cc.SuonCao, lech + u + cc.SuonDay / 2);
                if (cc.SoSuonBung > 0) Bong("7a", cc.SuonCao * 0.5, lech + cc.SuonBungTai(tdC.H - 2 * tdC.Tf)[0]);
                if (cc.CoChot) { ChuNhat("KC-BANMA", -cc.BanDeDay - cc.ChotCao, lech - cc.ChotDay / 2, -cc.BanDeDay, lech + cc.ChotDay / 2); Bong("7b", -cc.BanDeDay - cc.ChotCao / 2, lech); }
                if (cc.CoSuonDe) Bong("7", 120, lech + wDe - 30);
                // Sườn cột
                foreach (var z in sz) ThepCat("KC-BANMA", X(z - z0) - 6, -td.H / 2 + td.Tf, X(z - z0) + 6, td.H / 2 - td.Tf);
                if (sz.Count > 0) Bong("6", X(sz.Last() - z0), td.H / 4);
                // Lỗ trên cánh cột (liên kết kèo)
                var ctLo = new List<double>();
                foreach (int phia in new[] { -1, 1 })
                {
                    bool coKeo = phia > 0 ? c != HH.Cots[HH.Cots.Count - 1] : c != HH.Cots[0];
                    if (!coKeo) continue;
                    var lk = HH.LienKetCotKeo(c, phia);
                    double yF = phia * td.H / 2;
                    foreach (var z in lk.Hang) { LoCanh(X(z - z0), yF, 0, -phia, td.Tf, D); ctLo.Add(X(z - z0)); }
                    // bản bích kèo (nét khuất) để thấy vùng liên kết
                    Duong("KC-MONG-KHUAT", X(lk.ZDuoi - z0), yF + phia * HH.TBich, X(lk.ZTren - z0), yF + phia * HH.TBich);
                }
                // Lỗ liên kết dầm sàn tầng (bản bích đầu dầm bắt vào cánh cột)
                foreach (var dam in HH.DamSans.Where(dm => dm.CotTrai == c || dm.CotPhai == c))
                {
                    int phia = dam.CotTrai == c ? 1 : -1;
                    var lk = HH.LienKetDamSan(dam);
                    double yF = phia * td.H / 2;
                    foreach (var z in lk.Hang) { LoCanh(X(z - z0), yF, 0, -phia, td.Tf, D); ctLo.Add(X(z - z0)); }
                    Duong("KC-MONG-KHUAT", X(lk.ZDuoi - z0), yF + phia * HH.TBich, X(lk.ZTren - z0), yF + phia * HH.TBich);
                    Chu($"DẦM SÀN T{dam.Tang} {dam.Td.Ten}", X((lk.ZTren + lk.ZDuoi) / 2 - z0), yF - phia * (td.Tf + 5 * tlv), 2.5, CanLe.Giua);
                }
                // Vai cột
                foreach (var v in vai)
                {
                    int g = Math.Sign(v.YRay - v.YCot);
                    double x1 = X(v.ZVai - z0), x0 = X(v.ZVai - z0 - v.ChieuCao), xg = X(v.ZVai - z0 - v.ChieuCao * 0.5), ym = g * td.H / 2, yd = ym + g * v.ConSon;
                    Da("KC-BANMA", new[] { (x1, ym), (x1, yd), (xg, yd), (x0, ym) });
                    Duong("KC-BANMA", x1 - 12, ym, x1 - 12, yd);
                    foreach (var du in new[] { 35.0, v.ConSon - 35 }) LoCanh(x1 - 12, ym + g * du, 1, 0, 12, 22);
                    Bong("8", X(v.ZVai - z0 - v.ChieuCao * 0.4), ym + g * v.ConSon * 0.4);
                    Bong("9", x1 - 6, yd - g * 20);
                    Bong("10", xg + 6, yd - g * 20);
                    ctLo.Add(x1);
                }
                VeBong(vMax + 14 * tlv, tlv);
                // Kích thước (con số là kích thước thật, kể cả qua đoạn cắt ngắn)
                var ctX = new List<double> { -cc.BanDeDay, 0, xt(c.Trai), xt(c.Phai) };
                if (cc.CoSuonDe) ctX.Add(cc.SuonCao);
                ctX.AddRange(sz.Select(z => X(z - z0)));
                if (c.Vat) ctX.Add(X(xHet));   // chỗ hết vát
                if (c.GiatCap) ctX.Add(X(xBat));   // chỗ giật cấp
                KichThuoc(true, ctX.Select(x => Math.Round(x, 1)).Distinct().OrderBy(x => x).ToList(), -vMax - 6 * tlv, Nhan);
                KichThuoc(true, new List<double> { -cc.BanDeDay, X(L) }, -vMax - 13 * tlv, Nhan);
                if (ctLo.Count > 1) KichThuoc(true, ctLo.Select(x => Math.Round(x, 1)).Distinct().OrderBy(x => x).ToList(), vMax + 6 * tlv, Nhan);
                KichThuoc(false, new List<double> { yT(0), yP(0) }, -cc.BanDeDay - 13 * tlv);
                if (c.Vat) KichThuoc(false, new List<double> { -td.H / 2, td.H / 2 }, X(L) + 6 * tlv);
                KichThuoc(false, new List<double> { yT(0), yT(0) + td.Tf, yP(0) - td.Tf, yP(0) }, -cc.BanDeDay - 6 * tlv);
                KichThuoc(false, new List<double> { lech - wDe, lech + wDe }, -cc.BanDeDay - 20 * tlv);
                MocCaoDoCot(X(0), "CHÂN CỘT " + CaoDo(z0));
                MocCaoDoCot(xt(c.Y), "ĐỈNH CỘT " + CaoDo(HH.Mai.Zt(c.Y)));
                foreach (var v in vai) MocCaoDoCot(X(v.ZVai - z0), "VAI " + CaoDo(v.ZVai));
                void MocCaoDoCot(double x, string nd) => Chu(nd, x, -vMax - 17 * tlv, 2.2, CanLe.Giua);
            };
            return h;
        }

        /// <summary>Mặt cánh cột phía kèo nhìn chính diện: lỗ bu lông theo hàng / dãy, sườn (nét khuất), kích thước.</summary>
        private Hinh HinhCanhCot(int tl)
        {
            var c = CK.Cot!; var td = c.Td;
            double z0 = HH.ZChanCotCua(c.TdChan);
            int phia = c == HH.Cots[HH.Cots.Count - 1] ? -1 : 1;
            var lk = HH.LienKetCotKeo(c, phia);
            double x0 = lk.ZDuoi - z0 - 200, x1 = HH.Mai.Zt(phia > 0 ? c.Phai : c.Trai) - z0;
            double g = CauTaoLienKetKc.KhoangCachDay(KC.Nach.B);
            var h = new Hinh { Ten = $"MẶT CÁNH CỘT PHÍA KÈO – VÙNG LIÊN KẾT ({(phia > 0 ? "phải" : "trái")})", TyLe = Math.Max(10, tl / 2), U0 = x0, U1 = x1, V0 = -td.B / 2, V1 = td.B / 2, LeTrai = 12, LePhai = LeGhiChu, LeDuoi = 11, LeTren = 5 };
            h.Ve = hh =>
            {
                Da("KC-COT", new[] { (x0, -td.B / 2), (x1 - 12, -td.B / 2), (x1 - 12, td.B / 2), (x0, td.B / 2) }, false);
                NetCatDung(-td.B / 2, td.B / 2, x0);
                ChuNhat("KC-BANMA", x1 - 12, -td.B / 2, x1, td.B / 2);
                Duong(LopTim, x0 - 3 * hh.TyLe, 0, x1 + 3 * hh.TyLe, 0);
                foreach (var z in HH.SuonCotZ(c).Where(z => z - z0 > x0 && z - z0 < x1)) { Duong("KC-MONG-KHUAT", z - z0 - 6, -td.B / 2, z - z0 - 6, td.B / 2); Duong("KC-MONG-KHUAT", z - z0 + 6, -td.B / 2, z - z0 + 6, td.B / 2); }
                foreach (var z in lk.Hang) foreach (var y in new[] { -g / 2, g / 2 }) Lo(z - z0, y, D);
                GhiChu($"{2 * lk.Hang.Count} lỗ Φ{D + 2:0} khoan (liên kết bản bích kèo, {CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(HH.TBich + td.Tf, D))})", lk.Hang[0] - z0, g / 2);
                GhiChu($"Cánh {td.B:0}x{td.Tf:0}", (x0 + x1) / 2, -td.B / 2 + 10);
                GhiChuPhai();
                KichThuoc(true, lk.Hang.Select(z => Math.Round(z - z0)).Concat(new[] { Math.Round(x1) }).Distinct().OrderBy(x => x).ToList(), -td.B / 2 - 6 * hh.TyLe);
                KichThuoc(false, new List<double> { -td.B / 2, -g / 2, g / 2, td.B / 2 }, x0 - 6 * hh.TyLe);
            };
            return h;
        }

        private Hinh HinhMatCat(string ten, int tl, TietDienKc td, double hThuc)
        {
            double H = hThuc, a = td.B / 2, w = td.Tw / 2;
            var h = OHinh($"{ten} ({(Math.Abs(H - td.H) > 1 ? $"I{H:0}x{td.B:0}x{td.Tw:0}x{td.Tf:0}" : td.Ten)})", tl, -a, -H, a, 0);
            h.Ve = hh =>
            {
                ChuICat("KC-COT", td, 0, 0, H);
                if (!td.CanNong) foreach (int s in new[] { -1, 1 }) { Han(s * w, -td.Tf, s, -1, HH.QC.ChieuCaoDuongHan - 2); Han(s * w, -H + td.Tf, s, 1, HH.QC.ChieuCaoDuongHan - 2); }
                if (td.CanNong) GhiChu($"Thép hình cán nóng {td.Ten}, góc lượn R{td.BanKinhLuon:0}", a, -td.Tf / 2);
                else GhiChu($"2 cánh PL{td.B:0}x{td.Tf:0}", a, -td.Tf / 2);
                if (!td.CanNong) GhiChu($"Bụng PL{H - 2 * td.Tf:0}x{td.Tw:0}", w, -H / 2);
                if (!td.CanNong) GhiChu($"Hàn góc hai phía bụng – cánh hf = {HH.QC.ChieuCaoDuongHan - 2:0} (hàn tự động)", w + 0.5 * tl, -H + td.Tf + 0.5 * tl);
                GhiChuPhai();
                KtDuoi(new[] { -a, a }); KtTrai(new[] { -H, -H + td.Tf, -td.Tf, 0 });
            };
            return h;
        }

        private Hinh HinhBanDe(int tl)
        {
            var c = CK.Cot!; var td = c.TdChan; var cc = HH.ChanCotCua(td); double a = cc.BanDeY / 2, b = cc.BanDeX / 2, k = td.H / 2, m = td.B / 2, w = td.Tw / 2, f = k - td.Tf;
            var h = OHinh($"BẢN ĐẾ ({CK.Tam.First(t => t.Ma == "4").QuyCach})", tl, -a, -b, a, b, 2, 2);
            h.Ve = hh =>
            {
                ChuNhat("KC-COT", -a, -b, a, b);
                Da("KC-MONG-KHUAT", new[] { (-k, -m), (-f, -m), (-f, -w), (f, -w), (f, -m), (k, -m), (k, m), (f, m), (f, w), (-f, w), (-f, m), (-k, m) });
                foreach (int s in new[] { -1, 1 })
                {
                    foreach (var u in cc.SuonNgang) ChuNhat("KC-MONG-KHUAT", s * k, u - cc.SuonDay / 2, s * a, u + cc.SuonDay / 2);
                    foreach (var u in cc.SuonBungTai(2 * f)) ChuNhat("KC-MONG-KHUAT", u - cc.SuonDay / 2, s * w, u + cc.SuonDay / 2, s * b);
                }
                foreach (var (x, y) in cc.BuLong) Lo(y, x, cc.DuongKinh + 4);
                Duong(LopTim, -a - 3 * tl, 0, a + 3 * tl, 0); Duong(LopTim, 0, -b - 2 * tl, 0, b + 3 * tl);
                GhiChu($"{cc.SoBuLong} lỗ Φ{cc.DuongKinh + 6:0} (bu lông neo M{cc.DuongKinh:0})", cc.BuLong.Select(p => p.Y).DefaultIfEmpty(0).Max() + cc.DuongKinh / 2 + 3, cc.BuLong.Select(p => p.X).DefaultIfEmpty(0).Max());
                GhiChu($"Cột {td.Ten}, {(cc.HanCanh > 0 ? $"hàn bao quanh hf = {cc.HanCanh:0}" : "cánh vát mép, hàn ngấu")}", k, -m * 0.5);
                GhiChuPhai();
                KtDuoi(new[] { -a, a }.Concat(cc.BuLong.Select(p => p.Y))); KtDuoi(new[] { -a, a }, 1);
                KtTrai(new[] { -b, b }.Concat(cc.BuLong.Select(p => p.X))); KtTrai(new[] { -b, b }, 1);
            };
            return h;
        }

        // ───────────────────────────── kèo ─────────────────────────────
        private (double X0, double Y0, double C, double S) TrucKeo(HinhHocKhungKc.DoanKeo d)
        {
            var a = d.Bien[0]; var b = d.Bien[1];
            double l = Math.Sqrt(Math.Pow(b.U - a.U, 2) + Math.Pow(b.V - a.V, 2));
            return (a.U, a.V, (b.U - a.U) / l, (b.V - a.V) / l);
        }

        /// <summary>Đổi toạ độ khung → toạ độ cấu kiện (x dọc mặt trên kèo từ đầu trái, y vuông góc, mặt trên = 0).</summary>
        private Func<(double U, double V), (double, double)> Doi(HinhHocKhungKc.DoanKeo d)
        {
            var (x0, y0, c, s) = TrucKeo(d);
            return p => ((p.U - x0) * c + (p.V - y0) * s, -(p.U - x0) * s + (p.V - y0) * c);
        }

        private Hinh HinhKeo(int tl)
        {
            var d = CK.Doan!; var k = KC.Keo;
            var T = Doi(d);
            var (_, _, ec, es) = TrucKeo(d);
            var bien = d.Bien.Select(T).ToList();
            double L = d.Dai, hMax = -bien.Min(p => p.Item2);
            var a = HH.Cots[d.Nhip]; var b = HH.Cots[d.Nhip + 1];
            var xgs = HH.XaGoTrong(d.Y0, d.Y1);
            var h = new Hinh { Ten = $"MẶT ĐỨNG KÈO {TenNgan} (SL: {CK.SoLuongMotKhung * HH.SoKhung})", TyLe = tl, U0 = Math.Min(-10 * tl, bien.Min(p => p.Item1) - HH.TBich - 2 * tl), U1 = Math.Max(L + 10 * tl, bien.Max(p => p.Item1) + HH.TBich + 2 * tl), V0 = -hMax - 16 * tl, V1 = KC.XaGoMai.H + 18 * tl, LeTrai = 6, LePhai = 8, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                Da("KC-KEO", bien);
                Duong("KC-KEO", 0, -k.Tf, L, -k.Tf);
                var duoi = bien.Skip(2).Reverse().ToList();
                Da("KC-KEO", duoi.Select(p => (p.Item1, p.Item2 + k.Tf)), false);
                Bong("1", L * 0.3, -k.Tf / 2);
                Bong("2", L * 0.6, duoi[duoi.Count / 2].Item2 + k.Tf / 2);
                Bong("3", L * 0.45, -hMax * 0.4);
                int so = 4;
                // Bản bích hai đầu (vẽ trong toạ độ khung rồi đổi)
                foreach (var (loai, yN, phia) in new[] { (d.DauTrai, d.YNoiTrai, 1), (d.DauPhai, d.YNoiPhai, -1) })
                {
                    var poly = new List<(double U, double V)>();
                    var lo = new List<((double U, double V) P, (double U, double V) Dir)>();
                    if (loai == HinhHocKhungKc.LoaiDau.Cot)
                    {
                        var c = phia > 0 ? a : b;
                        var lk = HH.LienKetCotKeo(c, phia);
                        double yB = lk.YMat + phia * HH.TBich;
                        poly.AddRange(new[] { (lk.YMat, lk.ZTren), (yB, HH.Mai.Zt(yB)), (yB, lk.ZDuoi), (lk.YMat, lk.ZDuoi) });
                        foreach (var z in lk.Hang) lo.Add(((lk.YMat, z), (phia, 0)));
                    }
                    else if (loai == HinhHocKhungKc.LoaiDau.Noc)
                    {
                        var lk = HH.LienKetNoc(yN);
                        double y2 = yN - phia * HH.TBich;
                        poly.AddRange(new[] { (yN, lk.ZTren), (y2, HH.Mai.Zt(y2)), (y2, lk.ZDuoi), (yN, lk.ZDuoi) });
                        foreach (var z in lk.Hang) lo.Add(((y2, z), (phia, 0)));
                    }
                    else
                    {
                        double s = HH.Doc(yN, 1), cs = HinhHocKhungKc.CosOf(s), sn = s * cs, hk = HH.HKeo(yN);
                        double u0 = yN, v0 = HH.Mai.Zt(yN);
                        (double U, double V) P(double aa, double bb) => (u0 + cs * aa + sn * bb, v0 + sn * aa - cs * bb);
                        int g = -phia;
                        poly.AddRange(new[] { P(0, 0), P(g * HH.TBich, 0), P(g * HH.TBich, hk + 100), P(0, hk + 100) });
                        foreach (var v in HH.LienKetNoi(yN)) lo.Add((P(g * HH.TBich, -v), (cs * phia, sn * phia)));
                    }
                    var pl = poly.Select(T).ToList();
                    To("KC-BANMA", pl, MauToMau.Dac); Da("KC-BANMA", pl);
                    foreach (var (p, dir) in lo)
                    {
                        var q = T(p);
                        double cu = dir.U * ec + dir.V * es, cv = -dir.U * es + dir.V * ec;
                        LoCanh(q.Item1, q.Item2, cu, cv, HH.TBich, D);
                    }
                    Bong((so++).ToString(), pl.Average(x => x.Item1), pl.Min(x => x.Item2) + 40);
                }
                // Sườn bụng cuối nách
                var ySb = HH.Cots.SelectMany(c => new[] { c.Trai - KC.NachDai, c.Phai + KC.NachDai }).Where(y => KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5 && y > d.Y0 + 1 && y < d.Y1 - 1).ToList();
                foreach (var y in ySb)
                {
                    var q = T((y, HH.Mai.Zt(y)));
                    double hk = HH.HKeo(y);
                    ThepCat("KC-BANMA", q.Item1 - 5, -hk + k.Tf, q.Item1 + 5, -k.Tf);
                }
                if (ySb.Count > 0) Bong((so++).ToString(), T((ySb[0], HH.Mai.Zt(ySb[0]))).Item1, -HH.HKeo(ySb[0]) / 2);
                // Bản mã xà gồ
                var ctXg = new List<double>();
                foreach (var x in xgs)
                {
                    var q = T((x.Y, x.Z));
                    double hm = KC.XaGoMai.H - 30;
                    ChuNhat("KC-BANMA", q.Item1 - 3, 0, q.Item1 + 3, hm);
                    foreach (var vv in new[] { hm * 0.3, hm * 0.75 }) LoCanh(q.Item1 - 3, vv, 1, 0, 6, 12);
                    ctXg.Add(Math.Round(q.Item1));
                }
                if (xgs.Count > 0) Bong((so++).ToString(), ctXg[0], KC.XaGoMai.H - 40);
                VeBong(KC.XaGoMai.H + 14 * tl, tl);
                // Kích thước
                KichThuoc(true, new List<double> { 0 }.Concat(ctXg).Concat(new[] { Math.Round(L) }).Distinct().OrderBy(x => x).ToList(), KC.XaGoMai.H + 6 * tl);
                var ctDuoi = duoi.Select(p => Math.Round(p.Item1)).Concat(ySb.Select(y => Math.Round(T((y, HH.Mai.Zt(y))).Item1))).Distinct().OrderBy(x => x).ToList();
                KichThuoc(true, ctDuoi, -hMax - 6 * tl);
                KichThuoc(true, new List<double> { 0, Math.Round(L) }, -hMax - 13 * tl);
                KichThuoc(false, new List<double> { bien[bien.Count - 1].Item2, 0 }, -7 * tl);
                KichThuoc(false, new List<double> { bien[2].Item2, 0 }, L + 7 * tl);
            };
            return h;
        }

        /// <summary>Mặt cánh trên kèo nhìn từ trên: bản mã xà gồ (vị trí), tim cánh.</summary>
        private Hinh HinhCanhKeo(int tl)
        {
            var d = CK.Doan!; var k = KC.Keo;
            var T = Doi(d);
            double L = d.Dai;
            var xgs = HH.XaGoTrong(d.Y0, d.Y1);
            var h = new Hinh { Ten = "MẶT BẰNG CÁNH TRÊN KÈO (BẢN MÃ XÀ GỒ)", TyLe = tl, U0 = -100, U1 = L + 100, V0 = -k.B / 2 - 9 * tl, V1 = k.B / 2 + 2 * tl, LeTrai = 18, LePhai = 8, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-KEO", 0, -k.B / 2, L, k.B / 2);
                Duong("KC-MONG-KHUAT", 0, -k.Tw / 2, L, -k.Tw / 2);
                Duong("KC-MONG-KHUAT", 0, k.Tw / 2, L, k.Tw / 2);
                Duong("KT-TRUC", -60, 0, L + 60, 0);
                var ct = new List<double> { 0 };
                foreach (var x in xgs)
                {
                    double u = T((x.Y, x.Z)).Item1;
                    ChuNhat("KC-BANMA", u - 3, -60, u + 3, 60);
                    ct.Add(Math.Round(u));
                }
                ct.Add(Math.Round(L));
                KichThuoc(true, ct.Distinct().OrderBy(x => x).ToList(), -k.B / 2 - 6 * tl);
            };
            return h;
        }

        private IEnumerable<Hinh> MatBichKeo(HinhHocKhungKc.DoanKeo d, int tn)
        {
            var a = HH.Cots[d.Nhip]; var b = HH.Cots[d.Nhip + 1];
            foreach (var (loai, yN, ten, phia) in new[] { (d.DauTrai, d.YNoiTrai, "TRÁI", 1), (d.DauPhai, d.YNoiPhai, "PHẢI", -1) })
            {
                if (loai == HinhHocKhungKc.LoaiDau.Cot)
                {
                    var c = phia > 0 ? a : b;
                    var lk = HH.LienKetCotKeo(c, phia);
                    double cs = HinhHocKhungKc.CosOf(HH.Doc(lk.YMat, phia)), hv = HH.HKeo(lk.YMat + phia * 2) / cs;
                    yield return HinhMatBich($"MẶT BÍCH ĐẦU {ten} (CỘT {c.Truc})", tn, KC.Nach, hv, 0, CauTaoLienKetKc.KeoDaiDuoi, lk.Hang.Select(z => z - lk.ZTren).ToList(), D, HH.TBich, HH.QC.MacBuLongLienKet);
                }
                else if (loai == HinhHocKhungKc.LoaiDau.Noc)
                {
                    var lk = HH.LienKetNoc(yN);
                    double hv = lk.ZTren - lk.ZDuoi - CauTaoLienKetKc.KeoDaiDuoi;
                    yield return HinhMatBich($"MẶT BÍCH ĐẦU {ten} (ĐỈNH NÓC)", tn, KC.Keo, hv, 0, CauTaoLienKetKc.KeoDaiDuoi, lk.Hang.Select(z => z - lk.ZTren).ToList(), D, HH.TBich, HH.QC.MacBuLongLienKet);
                }
                else
                    yield return HinhMatBich($"MẶT BÍCH ĐẦU {ten} (NỐI KÈO)", tn, KC.Keo, HH.HKeo(yN), 0, 100, HH.LienKetNoi(yN), D, HH.TBich, HH.QC.MacBuLongLienKet);
            }
        }

        // ───────────────────────────── dầm sàn ─────────────────────────────
        /// <summary>Mặt đứng đoạn dầm sàn: bản bích hai đầu (lỗ nhìn cạnh), sườn bản bích (liên kết cứng), bóng số, kích thước.</summary>
        private Hinh HinhDam(int tl)
        {
            var dd = CK.DoanDam!; var dam = dd.Dam; var td = dam.Td;
            double L = dd.Dai, T = HH.TBich, H = td.H;
            var lkC = HH.LienKetDamSan(dam);
            double Tren(HinhHocKhungKc.LoaiDau l) => l == HinhHocKhungKc.LoaiDau.Cot ? lkC.ZTren - dam.ZTren : 0;
            double Duoi(HinhHocKhungKc.LoaiDau l) => l == HinhHocKhungKc.LoaiDau.Cot ? lkC.ZDuoi - dam.ZTren : -H - CauTaoLienKetKc.KeoDaiDuoi;
            IEnumerable<double> Hang(HinhHocKhungKc.LoaiDau l) => l == HinhHocKhungKc.LoaiDau.Cot ? lkC.Hang.Select(z => z - dam.ZTren) : HH.LienKetNoiDam(dam);
            double vTop = Math.Max(Tren(dd.DauTrai), Tren(dd.DauPhai)), vBot = Math.Min(Duoi(dd.DauTrai), Duoi(dd.DauPhai));
            var h = new Hinh { Ten = $"MẶT ĐỨNG DẦM SÀN {TenNgan} (SL: {CK.SoLuongMotKhung * HH.SoKhung})", TyLe = tl, U0 = -16 * tl, U1 = L + 10 * tl, V0 = vBot - 16 * tl, V1 = vTop + 13 * tl, LeTrai = 6, LePhai = 6, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-KEO", T, -H, L - T, 0);
                Duong("KC-KEO", T, -td.Tf, L - T, -td.Tf);
                Duong("KC-KEO", T, -H + td.Tf, L - T, -H + td.Tf);
                Duong(LopTim, -3 * tl, -H / 2, L + 3 * tl, -H / 2);
                Bong("1", L * 0.3, -td.Tf / 2);
                Bong("2", L * 0.55, -H + td.Tf / 2);
                Bong("3", L * 0.42, -H / 2);
                int so = 4;
                var ctV = new List<double> { 0, -H };
                foreach (var (loai, x0, g) in new[] { (dd.DauTrai, 0.0, 1), (dd.DauPhai, L - T, -1) })
                {
                    ThepCat("KC-BANMA", x0, Duoi(loai), x0 + T, Tren(loai));
                    foreach (var v in Hang(loai)) LoCanh(x0, v, 1, 0, T, D);
                    Bong((so++).ToString(), x0 + T / 2, Duoi(loai) + 30);
                    double xs = g > 0 ? x0 + T : x0;
                    if (loai == HinhHocKhungKc.LoaiDau.Cot && dam.Cung)
                    {
                        Da("KC-BANMA", new[] { (xs, 0.0), (xs, Tren(loai)), (xs + g * 40, Tren(loai)), (xs + g * 120, 0.0) }, false);
                        Da("KC-BANMA", new[] { (xs, -H), (xs, Duoi(loai)), (xs + g * 40, Duoi(loai)), (xs + g * 120, -H) }, false);
                    }
                    ctV.AddRange(Hang(loai)); ctV.Add(Tren(loai)); ctV.Add(Duoi(loai));
                }
                if (dam.Cung && (dd.DauTrai == HinhHocKhungKc.LoaiDau.Cot || dd.DauPhai == HinhHocKhungKc.LoaiDau.Cot))
                    Bong((so++).ToString(), dd.DauTrai == HinhHocKhungKc.LoaiDau.Cot ? T + 60 : L - T - 60, vTop - 20);
                VeBong(vTop + 9 * tl, tl);
                var vt = ctV.Select(v => Math.Round(v, 1)).Distinct().OrderBy(v => v).ToList();
                KichThuoc(false, vt, -6 * tl);
                KichThuoc(false, new List<double> { 0, -H }, -13 * tl);
                KichThuoc(true, new List<double> { 0, T, L - T, L }, vBot - 6 * tl);
                KichThuoc(true, new List<double> { 0, L }, vBot - 13 * tl);
            };
            return h;
        }

        private IEnumerable<Hinh> MatBichDam(HinhHocKhungKc.DoanDamSan dd, int tn)
        {
            var dam = dd.Dam;
            foreach (var (loai, ten) in new[] { (dd.DauTrai, "TRÁI"), (dd.DauPhai, "PHẢI") })
            {
                if (ten == "PHẢI" && loai == dd.DauTrai) yield break; // hai đầu giống nhau: một hình
                if (loai == HinhHocKhungKc.LoaiDau.Cot)
                {
                    var lk = HH.LienKetDamSan(dam);
                    yield return HinhMatBich($"MẶT BÍCH ĐẦU {ten} (CỘT)", tn, dam.Td, dam.Td.H, lk.ZTren - dam.ZTren, CauTaoLienKetKc.KeoDaiDuoi, lk.Hang.Select(z => z - dam.ZTren).ToList(), D, HH.TBich, HH.QC.MacBuLongLienKet);
                }
                else
                    yield return HinhMatBich($"MẶT BÍCH ĐẦU {ten} (NỐI DẦM)", tn, dam.Td, dam.Td.H, 0, CauTaoLienKetKc.KeoDaiDuoi, HH.LienKetNoiDam(dam), D, HH.TBich, HH.QC.MacBuLongLienKet);
            }
        }

        // ───────────────────────────── sơ đồ vị trí ─────────────────────────────
        private Hinh HinhViTri(int tl)
        {
            var cots = HH.Cots;
            double y0 = cots[0].Trai, y1 = cots[cots.Count - 1].Phai;
            double zTop = HH.Mai.Noc.Select(n => HH.Mai.Zt(n)).DefaultIfEmpty(HH.Mai.Zt(y0)).Max();
            var h = new Hinh { Ten = "SƠ ĐỒ VỊ TRÍ CẤU KIỆN", TyLe = tl, U0 = y0 - 1500, U1 = y1 + 1500, V0 = HH.ZChanCot - 2500, V1 = zTop + 1500, LeTrai = 4, LePhai = 4, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                var maCk = new HashSet<string>(CK.Ma);
                foreach (var c in cots)
                {
                    bool chon = maCk.Contains($"C-{c.Truc}");
                    Duong(chon ? "KC-COT" : "KC-SODO", c.Y, HH.ZChanCot, c.Y, HH.Mai.Zt(c.Y));
                    if (chon) { Duong("KC-COT", c.Y - 120, HH.ZChanCot, c.Y - 120, HH.Mai.Zt(c.Y)); Duong("KC-COT", c.Y + 120, HH.ZChanCot, c.Y + 120, HH.Mai.Zt(c.Y)); }
                    DauTruc(c.Y, HH.ZChanCot - 1300, c.Truc, HH.ZChanCot);
                }
                for (int j = 0; j + 1 < cots.Count; j++)
                    foreach (var d in HH.DoanNhip(j))
                    {
                        bool chon = maCk.Contains(d.Ma);
                        var a = d.Bien[0]; var b = d.Bien[1];
                        Duong(chon ? "KC-KEO" : "KC-SODO", a.U, a.V, b.U, b.V);
                        if (chon)
                        {
                            Da("KC-KEO", d.Bien);
                            Chu(d.Ma, (a.U + b.U) / 2, (a.V + b.V) / 2 + 700, 1.8, CanLe.Giua, kieu: "NX_TIEUDE");
                        }
                    }
                foreach (var dam in HH.DamSans)
                    foreach (var dd in HH.DoanDam(dam))
                    {
                        bool chon = maCk.Contains(dd.Ma);
                        double zm = dam.ZTren - dam.Td.H / 2;
                        Duong(chon ? "KC-KEO" : "KC-SODO", dd.Y0, zm, dd.Y1, zm);
                        if (chon)
                        {
                            ChuNhat("KC-KEO", dd.Y0, dam.ZTren - dam.Td.H, dd.Y1, dam.ZTren);
                            Chu(dd.Ma, (dd.Y0 + dd.Y1) / 2, dam.ZTren + 500, 1.8, CanLe.Giua, kieu: "NX_TIEUDE");
                        }
                    }
                foreach (var c in cots.Where(c => maCk.Contains($"C-{c.Truc}"))) Chu($"C-{c.Truc}", c.Y + 400, (HH.ZChanCot + HH.Mai.Zt(c.Y)) / 2, 1.8, CanLe.TraiGiua, kieu: "NX_TIEUDE");
            };
            return h;
        }

        // ───────────────────────────── chi tiết bản thép, bu lông ─────────────────────────────
        /// <summary>Chi tiết một bản thép trải phẳng: đường bao (vát góc hàn), lỗ / lỗ ô van, hình cạnh thể hiện chiều dày,
        /// chuỗi kích thước vị trí lỗ theo hai phương và kích thước bao, ghi quy cách + số lượng (như tờ gia công KC1: PL…x…x… SL:n).</summary>
        private Hinh HinhTam(HinhHocKhungKc.TamGC t, int tl)
        {
            double W = t.Rong, H = t.Dai, e = t.Vat;
            var xs = t.Lo.Select(p => Math.Round(p.X, 1)).Distinct().OrderBy(x => x).ToList();
            var ys = t.Lo.Select(p => Math.Round(p.Y, 1)).Distinct().OrderBy(y => y).ToList();
            double kc = 8.0 * tl, nDimX = xs.Count > 0 ? 2 : 1, nDimY = ys.Count > 0 ? 2 : 1;
            var h = new Hinh
            {
                Ten = $"CHI TIẾT {t.Ma} – {t.QuyCach}", TyLe = tl,
                U0 = -nDimY * kc - 20, U1 = W + 60 + t.Day + 3 * kc, V0 = -nDimX * kc - 20, V1 = H + 9.5 * tl,
                LeTrai = 4, LePhai = 4, LeDuoi = 4, LeTren = 4,
            };
            h.Ve = hh =>
            {
                var bao = e > 0
                    ? new List<(double, double)> { (e, 0), (W, 0), (W, H), (e, H), (0, H - e), (0, e) }
                    : new List<(double, double)> { (0, 0), (W, 0), (W, H), (0, H) };
                Da("KC-BANMA", bao);
                foreach (var (x, y) in t.Lo)
                {
                    if (t.OVan > 0)
                    {
                        double r = t.PhiLo / 2, l2 = (t.OVan - t.PhiLo) / 2;
                        var ov = new List<(double, double)>();
                        for (int i = 0; i <= 8; i++) { double a = Math.PI * i / 8; ov.Add((x + r * Math.Cos(a), y + l2 + r * Math.Sin(a))); }
                        for (int i = 0; i <= 8; i++) { double a = Math.PI + Math.PI * i / 8; ov.Add((x + r * Math.Cos(a), y - l2 + r * Math.Sin(a))); }
                        Da("KC-BULONG", ov);
                        Duong("KT-TRUC", x - 1.3 * t.PhiLo, y, x + 1.3 * t.PhiLo, y);
                        Duong("KT-TRUC", x, y - l2 - 1.3 * t.PhiLo, x, y + l2 + 1.3 * t.PhiLo);
                    }
                    else Lo(x, y, t.PhiLo - 2);
                }
                // Hình cạnh (chiều dày)
                double u0 = W + 60;
                ToChuNhat("KC-HATCH", u0, 0, u0 + t.Day, H, MauToMau.GachCheo);
                ChuNhat("KC-BANMA", u0, 0, u0 + t.Day, H);
                KichThuoc(true, new List<double> { u0, u0 + t.Day }, H + 2.5 * tl);
                // Kích thước vị trí lỗ + bao
                if (xs.Count > 0) KichThuoc(true, new List<double> { 0 }.Concat(xs).Concat(new[] { W }).Distinct().OrderBy(x => x).ToList(), -kc);
                KichThuoc(true, new List<double> { 0, W }, -nDimX * kc);
                if (ys.Count > 0) KichThuoc(false, new List<double> { 0 }.Concat(ys).Concat(new[] { H }).Distinct().OrderBy(y => y).ToList(), -kc);
                KichThuoc(false, new List<double> { 0, H }, -nDimY * kc);
                if (e > 0) KichThuoc(true, new List<double> { 0, e }, H + 2.5 * tl);
                string lo = t.Lo.Count == 0 ? "" : t.OVan > 0 ? $", {t.Lo.Count} lỗ ô van {t.PhiLo:0}x{t.OVan:0}" : $", {t.Lo.Count} lỗ Φ{t.PhiLo:0}";
                Chu($"SL: {t.SL}/CK{lo}", 0, H + 6 * tl, 2.5, CanLe.TraiDuoi);
            };
            return h;
        }

        /// <summary>Chi tiết bu lông: đầu, thân, phần ren, long đen, đai ốc; với bu lông neo có đoạn bẻ móc và 2 đai ốc + long đen trên bản đế.</summary>
        private Hinh HinhBuLong(int tl, double d, double l, double ren, bool neo, string ten)
        {
            double r = d / 2, hDau = 0.65 * d, hOc = 0.85 * d, wOc = 1.8 * d, lMoc = neo ? 4 * d : 0;
            var h = new Hinh { Ten = ten, TyLe = tl, U0 = -hDau - 3 * hOc - 20 - 2.0 * tl, U1 = l + 20 + lMoc, V0 = -wOc / 2 - 2 * 8.0 * tl - 10, V1 = wOc * 0.75 + 5 * tl + lMoc, LeTrai = 14, LePhai = 14, LeDuoi = 4, LeTren = 4 };
            h.Ve = hh =>
            {
                Duong("KT-TRUC", -hDau - 10, 0, l + 10, 0);
                ChuNhat("KC-BULONG", 0, -r, l, r);
                Duong("KC-BULONG", l - ren, -r * 0.82, l, -r * 0.82);
                Duong("KC-BULONG", l - ren, r * 0.82, l, r * 0.82);
                Duong("KC-BULONG", l - ren, -r, l - ren, r);
                if (neo)
                {
                    // Móc neo cuối thân (bẻ 90°) ở đầu chôn trong bê tông (x = 0)
                    ChuNhat("KC-BULONG", -r, r, r, r + lMoc);
                    // 2 đai ốc + long đen phía đầu ren
                    double x0 = l - ren * 0.7;
                    ChuNhat("KC-BULONG", x0, -wOc * 0.75, x0 + 0.2 * d, wOc * 0.75);
                    ChuNhat("KC-BULONG", x0 + 0.2 * d, -wOc / 2, x0 + 0.2 * d + hOc, wOc / 2);
                    ChuNhat("KC-BULONG", x0 + 0.2 * d + hOc, -wOc / 2, x0 + 0.2 * d + 2 * hOc, wOc / 2);
                    KichThuoc(true, new List<double> { 0, l - ren, l }, -wOc / 2 - 8.0 * tl);
                }
                else
                {
                    ChuNhat("KC-BULONG", -hDau, -wOc / 2, 0, wOc / 2);
                    Duong("KC-BULONG", -hDau, -wOc / 4, 0, -wOc / 4);
                    Duong("KC-BULONG", -hDau, wOc / 4, 0, wOc / 4);
                    double x0 = l - ren * 0.6;
                    ChuNhat("KC-BULONG", x0, -wOc * 0.75, x0 + 0.15 * d, wOc * 0.75);
                    ChuNhat("KC-BULONG", x0 + 0.15 * d, -wOc / 2, x0 + 0.15 * d + hOc, wOc / 2);
                    KichThuoc(true, new List<double> { -hDau, 0, l - ren, l }, -wOc / 2 - 8.0 * tl);
                }
                KichThuoc(true, new List<double> { 0, l }, -wOc / 2 - 2 * 8.0 * tl);
                KichThuoc(false, new List<double> { -r, r }, l + 10 + 1.5 * tl);
                Chu(neo ? $"Ren M{d:0} dài {ren:0}, 2 đai ốc + long đen" : $"Ren M{d:0} dài {ren:0}; 1 đai ốc, 2 long đen", l / 2, (neo ? wOc : wOc * 0.75) + 1.5 * tl, 2.5, CanLe.GiuaDuoi);
            };
            return h;
        }

        // ───────────────────────────── bảng ─────────────────────────────
        protected override List<BangChuanBi> ChuanBiBang()
        {
            int slNha = CK.SoLuongMotKhung * HH.SoKhung;
            var hang = new List<string[]> { new[] { "SỐ", "TÊN CHI TIẾT", "QUY CÁCH", "SL", "LỖ", "KG" } };
            foreach (var t in CK.Tam)
                hang.Add(new[] { t.Ma, t.Ten, t.QuyCach, t.SL.ToString(), t.SoLo > 0 ? $"{t.SoLo}Φ{t.PhiLo:0}" : "", So(t.Kg * t.SL, "0.0") });
            hang.Add(new[] { "", $"CỘNG 1 CẤU KIỆN (x{slNha} toàn nhà = {So(CK.Kg * slNha / 1000, "0.00")} t)", "", "", "", So(CK.Kg, "0.0") });
            var ds = new List<BangChuanBi> { Bang($"BẢNG CHI TIẾT {TenNgan}", new double[] { 10, 58, 46, 12, 22, 37 }, new[] { true, false, true, true, true, true }, hang, hHang: 6) };
            var bl = new List<string[]> { new[] { "VỊ TRÍ", "BU LÔNG", "SL/CK", "CẤP BỀN" } };
            foreach (var b in CK.BuLong) bl.Add(new[] { b.ViTri, b.Ten, b.SL.ToString(), b.Mac });
            ds.Add(Bang("BẢNG BU LÔNG CẤU KIỆN", new double[] { 66, 40, 22, 57 }, new[] { false, true, true, false }, bl, hHang: 6));
            ds.Add(BangGhiChu(new[]
            {
                $"Cấu kiện {TenCK}: {CK.Loai.ToLowerInvariant()} {CK.TietDien}, dài {So(CK.Dai, "0")} mm; số lượng {CK.SoLuongMotKhung}/khung × {HH.SoKhung} khung. Vị trí xem tờ {_toKhung}.",
                "Bóng số trên mặt đứng: số chi tiết trong bảng chi tiết. Thép bản CCT38 (Q235B); cắt CNC, khoan lỗ (không đột) đường kính d + 2.",
                (CK.Cot?.Td.CanNong == true ? $"Thân cột bằng thép hình cán nóng {CK.TietDien}, không hàn cánh – bụng" : "Hàn cánh – bụng tự động hai phía") + $"; bản bích, sườn, bản mã hàn góc hf = {HH.QC.ChieuCaoDuongHan:0}. Kiểm tra mối hàn theo TCVN 170:2007.",
                "Kích thước tính bằng mm; chiều dài cấu kiện đo theo mặt trên. Khối lượng chưa gồm bu lông, que hàn, sơn.",
            }.Concat(CK.DoanDam is { } dd ? new[] { dd.Dam.Cung
                ? $"Dầm sàn liên kết cứng với cột: bản bích thò trên + dưới 80, sườn bản bích PL10, bu lông {HH.QC.MacBuLongLienKet}; sườn cột PL12 tại cao độ cánh dầm."
                : $"Dầm sàn liên kết khớp với cột: bản bích ngang mặt trên dầm, thò dưới 80." } : Array.Empty<string>())));
            return ds;
        }
    }
}
