using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using static NhaXuong.Structural.ThietKeThep.KiemTraCauKienI;
using LK = NhaXuong.Core.KetCau.LienKetNocGio;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Bộ phận nóc gió tăng cỡ được: khung (kể cả liên kết đi theo cỡ khung), xà gồ đỡ tôn, xà gồ mái, neo vào bê tông, dầm phụ.</summary>
    internal enum BoPhanNocGio { Khung, XaGoDo, XaGoMai, NeoBeTong, DamPhu }

    /// <summary>Kiểm tra nóc gió theo tải của công trình (TCVN 2737:2023, TCVN 5575:2024): khung trụ – kèo nóc – đoạn treo, bu lông, bản thép,
    /// đường hàn, xà gồ và giằng dọc nhà. Kích thước lấy ở <see cref="HinhNocGio"/>, <see cref="LienKetNocGio"/>
    /// nên bản vẽ và bản tính luôn cùng số.
    /// Chân trụ tính là khớp, giống sơ đồ khung chính: 4 bu lông nằm giữa hai cánh trụ nên bản đế và cánh kèo xoay được.
    /// Lực dọc nhà do giằng chéo ở <see cref="NocGioKc.Giang"/> chịu.</summary>
    public sealed class ThietKeNocGio
    {
        // Cường độ liên kết, MPa: TCVN 5575:2024 Bảng 4, Bảng 5 (fub = 800 với cấp 8.8; que hàn N42, fwun = 410, γwm = 1,25; fud = fu/1,05).
        private const double Fvb88 = 0.4 * 800, Ftb88 = 0.54 * 800, Fwf = 0.55 * 410 / 1.25, BetaF = 0.7, BetaS = 1.0;
        /// <summary>Bu lông xà gồ cấp 4.6: TCVN 5575:2012 (bản 2024 không còn cấp này).</summary>
        private const double Fvb46 = 150;
        private const double GammaB = 0.9;
        /// <summary>Lực nhổ thêm do bản thép uốn (prying).</summary>
        private const double KNho = 1.25;
        /// <summary>Hệ số ma sát gió dọc trên tôn có sóng vuông góc hướng gió.</summary>
        private const double MaSat = 0.04;

        private readonly CauHinhThietKeThep _c;
        public ThietKeNocGio(CauHinhThietKeThep c) { _c = c; }

        /// <summary>Nội lực lớn nhất tại một vị trí (kN, kNm).</summary>
        private readonly record struct NL(double N, double V, double M, string ToHop);

        private static double AbnBuLong(double d) => d switch { 12 => 84.3, 16 => 157, 20 => 245, _ => 0.78 * Math.PI * d * d / 4 };

        public List<KetQuaCauKienPhu> ThietKe(MoHinhDaDung m, KetQuaTaiTrong tai, LapTaiTrong l) =>
            Chinh(m) is { } n && tai.Gio is { } g ? KiemTra(m, g, l, n) : new();

        /// <summary>Nóc gió có khung nhận tải rộng nhất, đại diện cho mọi nóc gió của nhà.</summary>
        private static NocGioKc? Chinh(MoHinhDaDung m) => m.KetCau.NocGio.Where(x => x.X.Count > 0).OrderByDescending(BeRongTai).FirstOrDefault();

        private List<KetQuaCauKienPhu> KiemTra(MoHinhDaDung m, KetQuaGio g, LapTaiTrong l, NocGioKc n)
        {
            var t = new Tinh(this, m, g, l, n);
            var ds = new List<KetQuaCauKienPhu> { t.Khung(), t.LienKet(), t.XaGo(), t.DocNha() };
            if (n.DamPhu.Count > 0) ds.Add(t.DamPhu());
            return ds;
        }

        /// <summary>Xà gồ C đỡ tôn (cao, cánh, dày) thử lần lượt khi cỡ lấy sẵn không đủ.</summary>
        private static readonly (double H, double B, double T)[] CoXaGoDo =
        {
            (180, 65, 2.5), (180, 75, 3), (200, 75, 3), (250, 75, 3), (300, 80, 3), (300, 100, 3),
        };
        private const int HangXaGoMaiToiDa = 4;

        /// <summary>Kiểm tra với cỡ thép đang có; chỗ nào không đạt thì tăng đúng bộ phận đó rồi kiểm tra lại.
        /// Trả về kết quả của cỡ cuối cùng và các cỡ đã tăng (null khi cỡ đang có đã đủ).</summary>
        public (List<KetQuaCauKienPhu> KetQua, Core.MoHinh.NocGioTuChon? Tang) TuChon(MoHinhDaDung m, KetQuaTaiTrong tai, LapTaiTrong l)
        {
            if (Chinh(m) is not { } n || tai.Gio is not { } g) return (new(), null);
            string capBen = m.QuyTacKetCau.ChanCot.MacBuLongLienKet; var goc = n.ViTri;
            var kq = KiemTra(m, g, l, n); Core.MoHinh.NocGioTuChon? tang = null;
            for (int lan = 0; lan < 20 && kq.Any(k => !k.Dat); lan++)
            {
                var moi = TangCo(n, kq, m.KetCau);
                if (moi == null) break;
                tang = moi;
                n = NocGioKc.Dung(goc.VoiCo(moi), l.Mai, m.KetCau, capBen); kq = KiemTra(m, g, l, n);
            }
            return (kq, tang);
        }

        /// <summary>Cỡ kế tiếp cho các bộ phận chưa đạt của <paramref name="n"/>; null khi đã hết cỡ để tăng.</summary>
        private static Core.MoHinh.NocGioTuChon? TangCo(NocGioKc n, List<KetQuaCauKienPhu> kq, MoHinhKetCau kc)
        {
            var c = n.ViTri; bool doi = false;
            var t = new Core.MoHinh.NocGioTuChon
            {
                Khung = c.Thep.Ten, XaGoCao = c.CaoXaGo, XaGoCanh = c.CanhXaGo, XaGoDay = c.DayXaGo, HangXaGoMai = c.HangXaGoMai,
                DamPhu = n.DamPhu.Count > 0 ? n.DamPhu[0].TietDien.Ten : null, BuLongXuyenDam = n.BuLongXuyenDam ? true : null,
            };
            bool Hong(Func<KetQuaCauKienPhu, MucKiemTra, bool> loc) => kq.Any(k => k.Muc.Any(x => !x.Dat && loc(k, x)));
            if (Hong((k, x) => x.Bo == BoPhanNocGio.XaGoDo))
            {
                double Wx(double h, double b, double d) => ThietKePhu.DacTrungXaGo(DangTietDien.C, h, b, 20, d).Wx;
                double hien = Wx(c.CaoXaGo, c.CanhXaGo, c.DayXaGo);
                // Xà gồ cao hơn đẩy trụ vào phía nóc: nóc gió hẹp quá thì không tăng được nữa
                var lon = CoXaGoDo.FirstOrDefault(q => Wx(q.H, q.B, q.T) > hien * 1.001 && HinhNocGio.TimTru(c.VoiCo(new() { XaGoCao = q.H })) >= HinhNocGio.TimTruMin);
                if (lon.H > 0) { (t.XaGoCao, t.XaGoCanh, t.XaGoDay) = (lon.H, lon.B, lon.T); doi = true; }
            }
            if (Hong((k, x) => x.Bo == BoPhanNocGio.XaGoMai) && c.HangXaGoMai < HangXaGoMaiToiDa) { t.HangXaGoMai = c.HangXaGoMai + 1; doi = true; }
            if (Hong((k, x) => x.Bo == BoPhanNocGio.NeoBeTong) && kc.VatLieuKhung != VatLieuKc.Thep && !n.BuLongXuyenDam) { t.BuLongXuyenDam = true; doi = true; }
            if (Hong((k, x) => x.Bo == BoPhanNocGio.DamPhu))
            {
                int i = NocGioKc.CoDamPhu.ToList().FindIndex(q => q.Ten == t.DamPhu);
                if (i >= 0 && i + 1 < NocGioKc.CoDamPhu.Count) { t.DamPhu = NocGioKc.CoDamPhu[i + 1].Ten; doi = true; }
            }
            if (Hong((k, x) => x.Bo == BoPhanNocGio.Khung) && !c.Thep.LaNang) { t.Khung = ThepNocGio.Nang.Ten; doi = true; }
            return doi ? t : null;
        }

        /// <summary>Bề rộng nhận tải lớn nhất của một khung nóc gió, m.</summary>
        public static double BeRongTai(NocGioKc n)
        {
            double b = 0;
            for (int i = 0; i < n.X.Count; i++)
                b = Math.Max(b, (i + 1 < n.X.Count ? (n.X[i] + n.X[i + 1]) / 2 : n.ViTri.X1) - (i > 0 ? (n.X[i - 1] + n.X[i]) / 2 : n.ViTri.X0));
            return b / 1000;
        }

        /// <summary>Lực mỗi hàng xà gồ mái nhận, quy ra bề rộng dải mái (m theo dốc): tôn gác nhịp đơn giữa các hàng, hai đầu thừa ra.</summary>
        internal static double[] DaiXaGoMai(IReadOnlyList<double> s, double L)
        {
            int n = s.Count; var r = new double[n];
            for (int i = 1; i < n; i++) { double nhip = s[i] - s[i - 1]; r[i - 1] += nhip / 2; r[i] += nhip / 2; }
            void Mut(double a, int goi, int trong, double nhip) { r[goi] += a + a * a / (2 * nhip); r[trong] -= a * a / (2 * nhip); }
            Mut(s[0], 0, 1, s[1] - s[0]); Mut(L - s[n - 1], n - 1, n - 2, s[n - 1] - s[n - 2]);
            return r;
        }

        private sealed class Tinh
        {
            private readonly CauHinhThietKeThep _c;
            private readonly MoHinhDaDung _m; private readonly KetQuaGio _g; private readonly NocGioKc _n; private readonly LapTaiTrong _l;
            private readonly TietDienKc _td;
            private readonly double _b, _w, _f, _fv, _e, _gMai, _gTon, _gamG, _p, _gamP, _gamW, _caoDiem, _caoChan, _chanHo, _cosA, _tru;
            private readonly GiaiKhung _giai;
            private readonly List<(string Ma, Dictionary<string, double> HeSo)> _th = new();
            private readonly double[] _r;           // phần rộng mái nóc về từng hàng xà gồ, từ nóc ra mép (m theo dốc)
            private int _nutDinhTru;

            public Tinh(ThietKeNocGio cha, MoHinhDaDung m, KetQuaGio g, LapTaiTrong l, NocGioKc n)
            {
                _c = cha._c; _m = m; _g = g; _n = n; _l = l; _td = n.Khung;
                _b = BeRongTai(n); _w = g.WDonVi; _gamW = g.GammaF; _e = _c.VatLieu.E; _f = _c.VatLieu.FTheoDay(Math.Max(_td.Tf, _td.Tw)); _fv = _c.VatLieu.HeSoCat * _f;
                var lop = TinhTinhTai.LopMai(l); _gMai = lop.Sum(x => x.G);
                _gTon = TinhTinhTai.TamBaoChe(l, Core.MoHinh.LoaiTamBaoChe.Ton1Lop, l.Mai.DayTon)!.G;
                _gamG = lop.Max(x => l.GammaNhom(x.Nhom));
                _p = l.Ch.HoatTai.Mai.GiaTri; _gamP = l.Ch.HoatTai.Mai.GammaF; _cosA = l.Mai.CosAlpha;
                _caoDiem = HinhNocGio.CaoTon(n.ViTri, l.Mai, PhanNocGio.TonDiem) / 1000; _caoChan = HinhNocGio.CaoTon(n.ViTri, l.Mai, PhanNocGio.TonChan) / 1000;
                // Tôn chân nằm sau tôn diềm: khung chỉ nhận gió ở phần tôn chân thò xuống dưới mép tôn diềm
                var hinh = HinhNocGio.Dung(n.ViTri, l.Mai); double Day(PhanNocGio p) => hinh.Where(h => h.Phan == p).Min(h => h.Bien.Min(q => q.Z));
                _chanHo = Math.Max(0, Day(PhanNocGio.TonDiem) - Day(PhanNocGio.TonChan)) / 1000;
                _tru = n.Thanh.First(x => x.Phan == PhanNocGio.Tru).Dai / 1000 + (_td.H / 2 + HinhNocGio.DayBanDe) / 1000;
                double yT = n.ViTri.YTim; var xgm = n.Thanh.Where(x => x.Phan == PhanNocGio.XaGoMai && x.Ben > 0).Select(x => (x.Dau.Y - yT) / 1000 / _cosA).OrderBy(x => x).ToList();
                double L = (n.ViTri.Rong / 2 + n.ViTri.Vuon) / 1000 / _cosA;
                _r = DaiXaGoMai(xgm, L);
                (_cMaiDoc, _cTuongDoc) = GioDoc();
                _giai = GiaiKhung.Giai(So());
                void Th(string ma, double tt, double ht, string gio, double w)
                {
                    var h = new Dictionary<string, double> { ["TT"] = tt };
                    if (ht > 0) h["HT"] = ht;
                    if (gio != "") h[gio] = w;
                    _th.Add((ma, h));
                }
                Th("TT + HT", _gamG, _gamP, "", 0);
                foreach (var gio in new[] { "GN1", "GN2", "GD" })
                {
                    Th($"TT + {gio}", _gamG, 0, gio, _gamW); Th($"0,9TT + {gio}", 0.9, 0, gio, _gamW);
                    Th($"TT + {gio} + 0,9HT", _gamG, 0.9 * _gamP, gio, _gamW); Th($"TT + HT + 0,9{gio}", _gamG, _gamP, gio, 0.9 * _gamW);
                }
            }

            // ───────────── hệ số gió (ce − ci) ─────────────
            private CauHinhGioCuaTroi Ct => _l.Ch.Gio.CuaTroi;
            private double CiD => Math.Max(_g.CiDuong, 0); private double CiA => Math.Min(_g.CiAm, 0);
            // Khung: mỗi trường hợp một dấu ci cho cả hai mặt. GN1: ci = +; GN2: ci = −.
            private double CDon(bool ciDuong) => Ct.MatDonGio - (ciDuong ? CiD : CiA);
            private double CKhuat(bool ciDuong) => -(Ct.MatKhuatGio - (ciDuong ? CiD : CiA));
            private double CMai(bool ciDuong) => -(Ct.Mai - (ciDuong ? CiD : CiA));
            /// <summary>Mái phần vươn phía đón gió: gió thổi vào khe giữa tôn diềm và tôn chân đẩy thêm từ dưới lên.</summary>
            private double CMep => -Ct.Mai + Ct.MatDonGio;
            /// <summary>Xà gồ (cục bộ): trị số lớn nhất của mọi hướng gió, mọi dấu ci.</summary>
            private double CDungLon => new[] { CDon(false), CKhuat(true), -(_l.Ch.Gio.TuongABC.Values.Min() - CiD) }.Max();
            private double CMaiDocLon => -(_g.Mai90.Values.Min(v => v[0]) - CiD);
            private readonly double _cMaiDoc, _cTuongDoc;

            /// <summary>Gió dọc: hệ số lấy trung bình trên dải của từng khung (vùng G/H/I của mái, A/B/C của mặt đứng, tính từ đầu hồi đón gió),
            /// trả về trị số lớn nhất của c·b quy về bề rộng nhận tải _b.</summary>
            private (double Mai, double Tuong) GioDoc()
            {
                double e = _g.E90, x0 = _n.ViTri.X0 / 1000, x1 = _n.ViTri.X1 / 1000, dau = _l.Mai.XMin / 1000, m = 0, t = 0;
                var abc = _l.Ch.Gio.TuongABC; var m90 = _g.Mai90;
                for (int i = 0; i < _n.X.Count; i++)
                {
                    double a = i > 0 ? (_n.X[i - 1] + _n.X[i]) / 2000 : x0, b = i + 1 < _n.X.Count ? (_n.X[i] + _n.X[i + 1]) / 2000 : x1;
                    m = Math.Max(m, TinhGio.TichPhan(a - dau, b - dau, new[] { e / 10, e / 2 }, x => CiD - (x < e / 10 ? m90["G"][0] : x < e / 2 ? m90["H"][0] : m90["I"][0])));
                    t = Math.Max(t, TinhGio.TichPhan(a - dau, b - dau, new[] { e / 5, e }, x => CiD - (x < e / 5 ? abc["A"] : x < e ? abc["B"] : abc["C"])));
                }
                return (m / _b, t / _b);
            }

            /// <summary>Sơ đồ khung phẳng theo trục thanh; tải tiêu chuẩn đặt ở đúng chỗ xà gồ truyền vào.</summary>
            private SoDoTinh So()
            {
                var s = new SoDoTinh { Ten = "Nóc gió" };
                double yT = _n.ViTri.YTim / 1000, z0 = _l.Mai.Zt(_n.ViTri.YTim) / 1000;
                var td = new TietDienTinh { Ten = _td.Ten, E = _e * 1000, A = _td.A * 1e-6, I = _td.Ix * 1e-12, HinhDang = _td };
                foreach (var ma in new[] { "TT", "HT", "GN1", "GN2", "GD" }) s.LayTruongHop(ma);
                (double Y, double Z) P((double Y, double Z) q) => (q.Y / 1000 - yT, q.Z / 1000 - z0);
                int noc = -1;
                foreach (int ben in new[] { -1, 1 })
                {
                    ThanhNocGio T(PhanNocGio p) => _n.Thanh.First(x => x.Phan == p && x.Ben == ben);
                    var keo = T(PhanNocGio.KeoNoc); var tru = T(PhanNocGio.Tru); var treo = T(PhanNocGio.DiemTreo);
                    var k0 = P(keo.Dau); var k1 = P(keo.Cuoi); double lk = Math.Sqrt(Math.Pow(k1.Y - k0.Y, 2) + Math.Pow(k1.Z - k0.Z, 2));
                    double eY = (k1.Y - k0.Y) / lk, eZ = (k1.Z - k0.Z) / lk;
                    double Doc((double Y, double Z) q) => Math.Max(0, Math.Min(lk, (q.Y - k0.Y) * eY + (q.Z - k0.Z) * eZ));
                    (double Y, double Z) Tai(double sx) => (k0.Y + eY * sx, k0.Z + eZ * sx);
                    if (noc < 0) noc = s.ThemNut(k0.Y, k0.Z);
                    double sT = Doc(P(tru.Cuoi)), sH = Doc(P(treo.Dau.Z > treo.Cuoi.Z ? treo.Dau : treo.Cuoi));
                    var xg = _n.Thanh.Where(x => x.Phan == PhanNocGio.XaGoMai && x.Ben == ben).Select(x => Doc(P(x.Dau))).OrderBy(x => x).ToList();
                    var moc = new[] { 0.0, sT, sH, lk }.Concat(xg).OrderBy(x => x).ToList();
                    var nut = new List<(double S, int I)> { (0, noc) };
                    foreach (var x in moc) if (x - nut[nut.Count - 1].S > 0.005) { var q = Tai(x); nut.Add((x, s.ThemNut(q.Y, q.Z))); }
                    int Nut(double x) => nut.OrderBy(q => Math.Abs(q.S - x)).First().I;
                    void Bt(int th) => s.LayTruongHop("TT").Thanh.Add(new TaiThanh(th, 0, -_td.KgM * 9.81e-3 * 1.1, 0, -_td.KgM * 9.81e-3 * 1.1));
                    for (int i = 1; i < nut.Count; i++) Bt(s.ThemThanh(nut[i - 1].I, nut[i].I, td, "KEO", "KeoNoc"));
                    // Trụ và đoạn treo: chia tại xà gồ đỡ tôn
                    var xgDo = _n.Thanh.Where(x => x.Phan == PhanNocGio.XaGoDo && x.Ben == ben).Select(x => P(x.Dau)).ToList();
                    int DungThanh(int dinh, (double Y, double Z) cuoi, string ten, LoaiGoi g, (double Y, double Z) xgo, double cao, double caoGio)
                    {
                        var d = s.Nut[dinh]; double dy = cuoi.Y - d.Y, dz = cuoi.Z - d.Z, l = Math.Sqrt(dy * dy + dz * dz);
                        double sx = Math.Max(0.02, Math.Min(l - 0.02, ((xgo.Y - d.Y) * dy + (xgo.Z - d.Z) * dz) / l));
                        int nx = s.ThemNut(d.Y + dy * sx / l, d.Z + dz * sx / l), nc = s.ThemNut(cuoi.Y, cuoi.Z, g);
                        // thanh đi từ dưới lên: chân → xà gồ → đỉnh
                        Bt(s.ThemThanh(nc, nx, td, ten, ten)); Bt(s.ThemThanh(nx, dinh, td, ten, ten));
                        double g0 = (_gTon * cao + _n.XaGoDo.KgM * 9.81e-3) * _b;
                        s.LayTruongHop("TT").Nut.Add(new TaiNut(nx, 0, -g0, -g0 * (xgo.Y - s.Nut[nx].Y), "tôn đứng + xà gồ"));
                        double q = _w * caoGio * _b;
                        foreach (bool cd in new[] { true, false }) s.LayTruongHop(cd ? "GN1" : "GN2").Nut.Add(new TaiNut(nx, (ben < 0 ? CDon(cd) : CKhuat(cd)) * q, 0, 0));
                        s.LayTruongHop("GD").Nut.Add(new TaiNut(nx, ben * _cTuongDoc * q, 0, 0));
                        return nc;
                    }
                    // Trục trụ kéo dài xuống mặt kèo chính
                    var b0 = P(tru.Dau); var b1 = P(tru.Cuoi); double lt = Math.Sqrt(Math.Pow(b1.Y - b0.Y, 2) + Math.Pow(b1.Z - b0.Z, 2)), kd = HinhNocGio.DayBanDe / 1000.0;
                    var chan = (b0.Y - (b1.Y - b0.Y) / lt * kd, b0.Z - (b1.Z - b0.Z) / lt * kd);
                    var trong = xgDo.OrderBy(q => Math.Abs(q.Y)).First(); var ngoai = xgDo.OrderByDescending(q => Math.Abs(q.Y)).First();
                    int dt = Nut(sT); if (ben > 0) _nutDinhTru = dt;
                    DungThanh(dt, chan, ben < 0 ? "TRU-T" : "TRU-P", LoaiGoi.Khop, trong, _caoChan, _chanHo);
                    int hd = Nut(sH);
                    DungThanh(hd, P(treo.Dau.Z > treo.Cuoi.Z ? treo.Cuoi : treo.Dau), "TREO", LoaiGoi.Khong, ngoai, _caoDiem, _caoDiem / 2);
                    // Nửa trên tôn diềm truyền vào đầu kèo nóc
                    int dau = nut[nut.Count - 1].I; double qd = _w * _caoDiem / 2 * _b;
                    foreach (bool cd in new[] { true, false }) s.LayTruongHop(cd ? "GN1" : "GN2").Nut.Add(new TaiNut(dau, (ben < 0 ? CDon(cd) : CKhuat(cd)) * qd, 0, 0));
                    s.LayTruongHop("GD").Nut.Add(new TaiNut(dau, ben * _cTuongDoc * qd, 0, 0));
                    // Mái nóc qua các hàng xà gồ mỗi bên; gió pháp tuyến hướng lên
                    for (int h = 0; h < xg.Count; h++)
                    {
                        double r = _r[h]; bool mep = h == xg.Count - 1; int i = Nut(xg[h]);
                        s.LayTruongHop("TT").Nut.Add(new TaiNut(i, 0, -_gMai * r * _b, 0));
                        s.LayTruongHop("HT").Nut.Add(new TaiNut(i, 0, -_p * r * _cosA * _b, 0));
                        void Gio(string ma, double c) => s.LayTruongHop(ma).Nut.Add(new TaiNut(i, -eZ * c * _w * r * _b * Math.Sign(eY), Math.Abs(eY) * c * _w * r * _b, 0));
                        Gio("GN1", mep && ben < 0 ? CMep : CMai(true)); Gio("GN2", mep && ben < 0 ? CMep : CMai(false)); Gio("GD", _cMaiDoc);
                    }
                }
                return s;
            }

            /// <summary>Mọi cặp nội lực tính toán của các thanh có mã bắt đầu bằng <paramref name="phan"/>: đầu, giữa, cuối đoạn; hoặc chỉ ở đỉnh thanh, ở chân thanh.</summary>
            private IEnumerable<NL> Lay(string phan, bool chan = false, bool dinh = false)
            {
                var s = _giai.SoDo;
                foreach (var t in s.Thanh.Where(t => t.PhanTu.StartsWith(phan, StringComparison.Ordinal)))
                {
                    double L = s.ChieuDai(t);
                    bool laChan = s.Nut[t.NutDau].Goi != LoaiGoi.Khong, laDinh = !s.Thanh.Any(u => u != t && u.PhanTu == t.PhanTu && u.NutDau == t.NutCuoi);
                    if (chan && !laChan || dinh && !laDinh) continue;
                    foreach (double x in chan ? new[] { 0.0 } : dinh ? new[] { L } : new[] { 0, L / 2, L })
                        foreach (var v in TaiMatCat(t.So, x)) yield return v;
                }
            }

            private IEnumerable<NL> TaiMatCat(int thanh, double x)
            {
                foreach (var (ma, hs) in _th)
                {
                    var nl = new NoiLucTietDien();
                    foreach (var kv in hs) nl += _giai.NoiLucTai(kv.Key, thanh, x) * kv.Value;
                    yield return new NL(nl.N, Math.Abs(nl.V), Math.Abs(nl.M), ma);
                }
            }

            /// <summary>Nội lực tại nóc (nút 0 là nút đầu tiên của sơ đồ).</summary>
            private IEnumerable<NL> TaiNoc() => _giai.SoDo.Thanh.Where(t => t.PhanTu == "KEO" && t.NutDau == 0).SelectMany(t => TaiMatCat(t.So, 0));

            private static (NL X, double U) Max(IEnumerable<NL> ds, Func<NL, double> u) => ds.Select(x => (x, u(x))).OrderByDescending(x => x.Item2).First();

            private static MucKiemTra Muc(NhomKiemTra nhom, string ten, double gt, double gh, string dv, string ct, string th = "") =>
                new() { Nhom = nhom, Ten = ten, GiaTri = gt, GioiHan = gh, DonVi = dv, CongThuc = ct, ToHop = th };

            private static MucKiemTra Bo(BoPhanNocGio b, MucKiemTra k) { k.Bo = b; return k; }

            // ───────────── khung ─────────────
            private double Wx => _td.Ix / (_td.H / 2); private double Wy => _td.Iy / (_td.B / 2);
            private double RIx => Math.Sqrt(_td.Ix / _td.A); private double RIy => Math.Sqrt(_td.Iy / _td.A);

            private double PhiB(double lo) => TieuChuanThep.PhiB(_td, lo * 1000, _f, _e, TruongHopPsi.TapTrungCanhTren).PhiB;

            public KetQuaCauKienPhu Khung()
            {
                var kq = new KetQuaCauKienPhu { Ten = "Khung nóc gió", SoBo = _td.Ten, TietDien = _td.Ten, Td = _td };
                double gc = _c.GammaC.Cot;
                kq.SoLieu.Add($"Trụ, kèo nóc, đoạn treo {_td.Ten}: A = {S(_td.A, "0")} mm², Wx = {S(Wx, "0")} mm³, Wy = {S(Wy, "0")} mm³; f = {S(_f)} MPa.");
                kq.SoLieu.Add($"Bề rộng nhận tải lớn nhất {S(_b)} m; mái nóc g = {S(_gMai, "0.###")} kN/m² (γf = {S(_gamG)}), hoạt tải {S(_p)} kN/m² (γf = {S(_gamP)}); gió Wk/c = {S(_w, "0.###")} kN/m² (γf = {S(_gamW)}).");
                kq.SoLieu.Add($"Hệ số gió (ce − ci), GN1 lấy ci dương / GN2 lấy ci âm: mặt đón gió {S(CDon(true))} / {S(CDon(false))}, mặt khuất gió {S(CKhuat(true))} / {S(CKhuat(false))}, mái bốc {S(CMai(true))} / {S(CMai(false))}, phần mái vươn phía đón gió {S(CMep)}; GD gió dọc nhà (trung bình trên dải của khung bất lợi nhất): mái bốc {S(_cMaiDoc)}, hai mặt đứng hút ra {S(_cTuongDoc)}. " +
                    "Tôn chân nằm sau tôn diềm nên chỉ tính gió ở phần không bị che.");
                kq.SoLieu.Add("Chân trụ khớp, các góc trụ – kèo nóc – đoạn treo cứng.");
                foreach (var (ma, ten) in new[] { ("TRU", "Trụ"), ("KEO", "Kèo nóc"), ("TREO", "Đoạn treo") })
                {
                    var (x, u) = Max(Lay(ma), v => Math.Abs(v.N) * 1e3 / _td.A + v.M * 1e6 / Wx);
                    kq.Muc.Add(Muc(NhomKiemTra.Ben, $"{ten}: ứng suất pháp", u, _f * gc, "MPa", $"σ = N/A + M/Wx = {S(Math.Abs(x.N))}·10³/{S(_td.A, "0")} + {S(x.M)}·10⁶/{S(Wx, "0")} = {S(u, "0.#")} MPa", x.ToHop));
                    var (y, tau) = Max(Lay(ma), v => v.V * 1e3 / ((_td.H - 2 * _td.Tf) * _td.Tw));
                    kq.Muc.Add(Muc(NhomKiemTra.Ben, $"{ten}: ứng suất tiếp", tau, _fv * gc, "MPa", $"τ = V/(hw·tw) = {S(y.V)}·10³/({S(_td.H - 2 * _td.Tf)}·{S(_td.Tw)}) = {S(tau, "0.#")} MPa", y.ToHop));
                }
                // Ổn định trụ: trong mặt phẳng khung tự do chuyển vị ngang, chân khớp; ngoài mặt phẳng có giằng dọc giữ đỉnh nên μ = 1
                double nCung = _tru / (2 * HinhNocGio.TimTru(_n.ViTri) / 1000 / _cosA), mu = TieuChuanThep.MuCotKhung(nCung, false);
                double lam = _tru * 1000 / RIy, lx = mu * _tru * 1000 / RIx;
                double phiT = Math.Min(TieuChuanThep.Phi(TieuChuanThep.LamDaQuyUoc(lam, _f, _e), LoaiDuongCong.C), TieuChuanThep.Phi(TieuChuanThep.LamDaQuyUoc(lx, _f, _e), LoaiDuongCong.B)), pbT = PhiB(_tru);
                var (o, uo) = Max(Lay("TRU"), v => Math.Max(0, -v.N) * 1e3 / (phiT * _td.A) + v.M * 1e6 / (pbT * Wx));
                kq.Muc.Add(Muc(NhomKiemTra.OnDinhTongThe, "Trụ: ổn định nén – uốn", uo, _f * gc, "MPa", $"N/(φ·A) + M/(φb·Wx), φ = {S(phiT, "0.###")}, φb = {S(pbT, "0.###")}: {S(Math.Max(0, -o.N))}·10³/({S(phiT, "0.###")}·{S(_td.A, "0")}) + {S(o.M)}·10⁶/({S(pbT, "0.###")}·{S(Wx, "0")}) = {S(uo, "0.#")} MPa", o.ToHop));
                double lk = _n.Thanh.First(z => z.Phan == PhanNocGio.KeoNoc).Dai / 1000, pbK = PhiB(lk), phiK = TieuChuanThep.Phi(TieuChuanThep.LamDaQuyUoc(lk * 1000 / RIy, _f, _e), LoaiDuongCong.C);
                var (o2, uk) = Max(Lay("KEO"), v => Math.Max(0, -v.N) * 1e3 / (phiK * _td.A) + v.M * 1e6 / (pbK * Wx));
                kq.Muc.Add(Muc(NhomKiemTra.OnDinhTongThe, "Kèo nóc: ổn định tổng thể", uk, _f * _c.GammaC.Keo, "MPa", $"cánh dưới nén khi gió bốc, không kể xà gồ giữ: lo = {S(lk, "0.###")} m, φb = {S(pbK, "0.###")}; N/(φy·A) + M/(φb·Wx) = {S(uk, "0.#")} MPa (M = {S(o2.M)} kNm)", o2.ToHop));
                kq.Muc.Add(Muc(NhomKiemTra.DoManh, "Trụ: độ mảnh", Math.Max(lam, lx), _c.DoManhGioiHan.CotNhoNhat, "", $"λy = {S(_tru * 1000, "0")}/{S(RIy, "0.#")} = {S(lam, "0")}; λx = {S(mu)}·{S(_tru * 1000, "0")}/{S(RIx, "0.#")} = {S(lx, "0")}"));
                double bo = (_td.B - _td.Tw) / 2 / _td.Tf, bw = (_td.H - 2 * _td.Tf) / _td.Tw;
                kq.Muc.Add(Muc(NhomKiemTra.OnDinhCucBo, "Cánh: bo/tf", bo, TieuChuanThep.GioiHanCanhNen(0.8, _f, _e), "", $"bo/tf = {S(bo, "0.#")}"));
                kq.Muc.Add(Muc(NhomKiemTra.OnDinhCucBo, "Bụng: hw/tw", bw, 1.3 * Math.Sqrt(_e / _f), "", $"hw/tw = {S(bw, "0.#")}"));
                double cv = 0; string gv = "";
                foreach (var gn in new[] { "GN1", "GN2" }) { double u = Math.Abs(_giai.ChuyenViNut(gn, _nutDinhTru).UY) * 1000; if (u > cv) { cv = u; gv = gn; } }
                kq.Muc.Add(Muc(NhomKiemTra.BienDang, "Chuyển vị ngang đỉnh trụ", cv, _tru * 1000 / _c.BienDang.ChuyenViDinhCotKhongCauTruc, "mm", $"gió tiêu chuẩn: u = {S(cv, "0.0")} mm ≤ H/{S(_c.BienDang.ChuyenViDinhCotKhongCauTruc, "0")}", gv));
                return kq;
            }

            // ───────────── liên kết ─────────────
            /// <summary>Cường độ chịu nén tính toán của bê tông B20 (TCVN 5574:2018 Bảng 7), mức thấp nhất dùng cho dầm mái.</summary>
            private const double RbB20 = 11.5;
            private double RHan => Math.Min(BetaF * Fwf, BetaS * 0.45 * _c.VatLieu.Fu);
            private double Fcb => 1.35 * _c.VatLieu.Fu / 1.05;

            /// <summary>Đường hàn vòng quanh thép I: cánh nhận mô men và lực dọc, bụng nhận lực cắt.</summary>
            private MucKiemTra Han(string ten, IEnumerable<NL> ds, double hf, double my = 0, double vy = 0)
            {
                double lc = 2 * _td.B - _td.Tw - 4 * hf, lb = 2 * (_td.H - 2 * _td.Tf - 2 * hf), z = _td.H - _td.Tf;
                double aw = hf * (2 * lc + lb), wy = 2 * hf * _td.B * _td.B / 6 * 2;
                double Ud(NL v) => Math.Abs(v.N) * 1e3 / aw + v.M * 1e6 / (z * lc * hf) + my * 1e6 / wy;
                double Uv(NL v) => v.V * 1e3 / (hf * lb) + vy * 1e3 / (hf * 2 * lc);
                var (x, u) = Max(ds, v => Math.Sqrt(Ud(v) * Ud(v) + Uv(v) * Uv(v)));
                return Muc(NhomKiemTra.Ben, ten, u, RHan * _c.GammaC.Cot, "MPa", $"hf = {S(hf)}; σ = N/(hf·Σl) + M/(z·lc·hf) = {S(Ud(x), "0.#")}, τ = V/(hf·lb) = {S(Uv(x), "0.#")}; √(σ² + τ²) = {S(u, "0.#")} MPa ≤ min(0,7·fwf; fws) = {S(RHan, "0.#")} MPa (N = {S(x.N)} kN, V = {S(x.V)} kN, M = {S(x.M)} kNm)", x.ToHop);
            }

            /// <summary>Kéo lớn nhất ở một bu lông của nhóm 4 bu lông (2 hàng cách a, 2 cột cách g), kể mô men phương yếu my.</summary>
            private static double KeoBuLong(NL v, double a, double g, double my) => KNho * Math.Max(0, v.N / 4 + v.M * 1000 / (2 * a) + my * 1000 / (2 * g));

            private void NhomBuLong(KetQuaCauKienPhu kq, string ten, List<NL> ds, double a, double g, double dayMin, double dayBan, double rongBan, double my, double vy)
            {
                const double d = LK.DBuLong;
                double rt = AbnBuLong(d) * Ftb88 / 1e3, rv = GammaB * Math.PI * d * d / 4 * Fvb88 / 1e3, rc = GammaB * d * dayMin * Fcb / 1e3, r = Math.Min(rv, rc);
                double Vb(NL v) => Math.Sqrt(v.V * v.V + vy * vy) / 4;
                var (x, u) = Max(ds, v => Math.Sqrt(Math.Pow(KeoBuLong(v, a, g, my) / rt, 2) + Math.Pow(Vb(v) / r, 2)));
                double t = KeoBuLong(x, a, g, my);
                kq.Muc.Add(Muc(NhomKiemTra.Ben, $"{ten}: bu lông M{d:0} kéo + cắt", u, 1, "", $"kéo Nt = {S(KNho)}·(N/4 + M/2a{(my > 0 ? " + My/2g" : "")}) = {S(t)} kN ≤ {S(rt, "0.#")} kN; cắt Nv = {S(Vb(x))} kN ≤ min(cắt {S(rv, "0.#")}; ép mặt {S(rc, "0.#")}) kN; √((Nt/Rt)² + (Nv/Rv)²) = {S(u, "0.###")}", x.ToHop));
                double hf = dayBan >= 12 ? LK.DuongHanDe : LK.DuongHan;
                kq.Muc.Add(BanUon($"{ten}: bản thép dày {dayBan:0} chịu uốn", ds, a, g, my, dayBan, rongBan, _td.Tw, hf));
            }

            /// <summary>Sức chịu uốn của bản thép quanh bu lông theo đường chảy dẻo, chữ T tương đương của EN 1993-1-8 (TCVN 5575 không có công thức riêng):
            /// một bu lông F = 0,5·lef·t²·f/m.</summary>
            private MucKiemTra BanUon(string ten, List<NL> ds, double a, double g, double my, double day, double rong, double bung, double hf)
            {
                double m = g / 2 - bung / 2 - 0.8 * hf, e = Math.Min(rong / 2 - g / 2, 1.25 * m), f = _c.VatLieu.FTheoDay(day);
                double lef = new[] { 2 * Math.PI * m, 4 * m + 1.25 * e, Math.PI * m + a, (4 * m + 1.25 * e + a) / 2 }.Min(), r = 0.5 * lef * day * day * f / m / 1e3;
                var (y, nt) = Max(ds, v => KeoBuLong(v, a, g, my));
                return Muc(NhomKiemTra.Ben, ten, nt, r, "kN", $"m = {S(m)} mm, lef = {S(lef, "0")} mm; F = 0,5·lef·t²·f/m = {S(r, "0.#")} kN mỗi bu lông", y.ToHop);
            }

            private bool Thep => _m.KetCau.VatLieuKhung == VatLieuKc.Thep;

            public KetQuaCauKienPhu LienKet()
            {
                var kc = _m.KetCau;
                var kq = new KetQuaCauKienPhu { Ten = "Liên kết nóc gió", SoBo = "", TietDien = $"M{LK.DBuLong:0} (8.8), bản đế PL{HinhNocGio.DayBanDe:0}, bản bích PL{LK.DayBich:0}, hf {LK.DuongHanDe:0} / {LK.DuongHan:0}" };
                kq.SoLieu.Add($"Bu lông 8.8: fvb = {S(Fvb88)}, ftb = {S(Ftb88)} MPa; ép mặt fcb = {S(Fcb, "0")} MPa; đường hàn que N42: fwf = {S(Fwf, "0.#")} MPa (TCVN 5575:2024 Bảng 4, Bảng 5). Lực kéo bu lông nhân {S(KNho)} kể bản thép uốn.");
                var gd = LucDoc();
                double my = gd.H * (LK.GiangCachMep + HinhNocGio.DayBanDe) / 1000, vy = gd.H;
                kq.SoLieu.Add($"Chân trụ ở khoang giằng kể thêm lực giằng dọc: ngang {S(gd.H)} kN đặt cao {S(LK.GiangCachMep + HinhNocGio.DayBanDe)} mm (My = {S(my)} kNm), nhổ thêm {S(gd.Nho)} kN; cộng vào mọi tổ hợp (thiên về an toàn).");
                var chan = Lay("TRU", chan: true).Select(v => v with { N = v.N + gd.Nho }).ToList();
                double dayMin = Thep ? Math.Min(HinhNocGio.DayBanDe, kc.Keo.Tf) : HinhNocGio.DayBanDe;
                NhomBuLong(kq, "Chân trụ", chan, LK.BuLongDoc, LK.BuLongNgang, dayMin, HinhNocGio.DayBanDe, LK.RongBanDe, my, vy);
                kq.Muc.Add(Han("Chân trụ: đường hàn", chan, LK.DuongHanDe, my, vy));
                if (Thep)
                {
                    // Cánh trụ tì lên cánh kèo: ứng suất cục bộ ở bụng kèo dưới một cánh trụ
                    double lz = _td.Tf + 2 * LK.DuongHanDe + 2 * (HinhNocGio.DayBanDe + kc.Keo.Tf);
                    var (x, s) = Max(chan, v => (Math.Abs(v.N) / 2 + v.M * 1000 / (_td.H - _td.Tf)) * 1e3 / (kc.Keo.Tw * lz));
                    kq.Muc.Add(Muc(NhomKiemTra.Ben, "Kèo chính: ép cục bộ bụng dưới cánh trụ", s, _c.VatLieu.FTheoDay(kc.Keo.Tw), "MPa", $"σc = F/(tw·lz), lz = {S(lz)} mm → {S(s, "0.#")} MPa", x.ToHop));
                    kq.Muc.Add(BanUon("Kèo chính: cánh trên chịu uốn tại bu lông", chan, LK.BuLongDoc, LK.BuLongNgang, my, kc.Keo.Tf, kc.Keo.B, kc.Keo.Tw, 5));
                }
                else if (_n.BuLongXuyenDam)
                {
                    // Bu lông xuyên suốt dầm: lực nhổ truyền qua bản đệm ép lên đáy dầm, không còn phá hoại nón bê tông
                    var (x, nk) = Max(chan, v => Math.Max(0, v.N) + 2 * v.M * 1000 / (2 * LK.BuLongDoc));
                    double rong = Math.Min(LK.RongBanDe, kc.Keo.B), sb = nk * 1e3 / (rong * HinhNocGio.DaiBanDe);
                    kq.Muc.Add(Muc(NhomKiemTra.Ben, "Chân trụ: ép bê tông đáy dầm dưới bản đệm", sb, RbB20, "MPa", $"σ = N/(b·l) = {S(nk, "0.#")}·10³/({S(rong)}·{S(HinhNocGio.DaiBanDe)}) = {S(sb, "0.##")} MPa ≤ Rb = {S(RbB20)} MPa (lấy theo B20)", x.ToHop));
                }
                else
                {
                    // Phá hoại nón bê tông của nhóm neo (bê tông có vết nứt), chỉ để ước lượng khi chưa có số liệu nhà sản xuất
                    double hef = LK.SauNeo, fck = 20, n0 = 7.7 * Math.Sqrt(fck) * Math.Pow(hef, 1.5) / 1e3;
                    double ac = Math.Min(kc.Keo.B, 3 * hef + LK.BuLongNgang) * (3 * hef + LK.BuLongDoc) / (9 * hef * hef), rn = n0 * Math.Min(ac, 2) / 1.5;
                    var (x, nk) = Max(chan, v => Math.Max(0, v.N) + 2 * v.M * 1000 / (2 * LK.BuLongDoc));
                    kq.Muc.Add(Bo(BoPhanNocGio.NeoBeTong, Muc(NhomKiemTra.Ben, "Chân trụ: bê tông quanh bu lông hoá chất", nk, rn, "kN", $"lực nhổ nhóm {S(nk, "0.#")} kN ≤ 7,7·√fck·hef^1,5·(Ac/Ac0)/1,5 = {S(rn, "0.#")} kN (hef = {S(hef)} mm, fck = {S(fck)} MPa, dầm rộng {S(kc.Keo.B)})", x.ToHop)));
                }
                if (_n.ViTri.Thep.LaNang)
                {
                    // Cánh trụ hàn thấu: đường hàn đối đầu kiểm tra chất lượng thông thường, fwt = 0,85·f
                    var (xh, sh) = Max(Lay("TRU", dinh: true), v => Math.Abs(v.N) * 1e3 / _td.A + v.M * 1e6 / Wx);
                    kq.Muc.Add(Muc(NhomKiemTra.Ben, "Đỉnh trụ – kèo nóc: hàn thấu cánh", sh, 0.85 * _f, "MPa", $"σ = N/A + M/Wx = {S(sh, "0.#")} MPa ≤ fwt = 0,85·f = {S(0.85 * _f, "0.#")} MPa (M = {S(xh.M)} kNm)", xh.ToHop));
                }
                else kq.Muc.Add(Han("Đỉnh trụ – kèo nóc: đường hàn", Lay("TRU", dinh: true), LK.DuongHanDe));
                kq.Muc.Add(Han("Đoạn treo – kèo nóc: đường hàn", Lay("TREO", dinh: true), LK.DuongHan));
                // Góc cứng trụ – kèo nóc: sườn nhận lực cánh trụ, bụng kèo nóc giữa hai sườn chịu cắt
                var dinhTru = Lay("TRU", dinh: true).ToList(); double zT = _td.H - _td.Tf, hw = _td.H - 2 * _td.Tf;
                double rs = ((_td.B - _td.Tw) * LK.DaySuonKeoNoc + _td.Tw * (_td.Tf + 2 * LK.DuongHanDe + 2 * _td.Tf)) * _f / 1e3;
                var (xs, fs) = Max(dinhTru, v => v.M * 1000 / zT + Math.Abs(v.N) / 2);
                kq.Muc.Add(Muc(NhomKiemTra.Ben, "Góc trụ – kèo nóc: sườn và bụng dưới cánh trụ", fs, rs, "kN", $"F = M/z + N/2 = {S(fs, "0.#")} kN ≤ (2 sườn PL{LK.DaySuonKeoNoc:0} + bụng)·f = {S(rs, "0.#")} kN", xs.ToHop));
                // Lực cánh trụ chia cho hai phía kèo nóc theo mô men, trừ lực cắt kèo nóc ở phía ngoài nên lấy cả lực cánh là thiên về an toàn
                var (xc, tc) = Max(dinhTru, v => v.M * 1e6 / zT / (hw * _td.Tw));
                if (_n.ViTri.Thep.LaNang)
                {
                    double vq = xc.M * 1000 / zT, bs = (_td.B - _td.Tw) / 2, rv = (hw * _td.Tw * _fv + 2 * bs * LK.DaySuonKeoNoc * _f * _td.H / Math.Sqrt(_td.H * _td.H + hw * hw)) / 1e3;
                    kq.Muc.Add(Muc(NhomKiemTra.Ben, "Góc trụ – kèo nóc: bụng và sườn chéo chịu cắt", vq, rv, "kN", $"V = M/z = {S(vq, "0.#")} kN ≤ hw·tw·fv + 2 sườn PL{LK.DaySuonKeoNoc:0}x{bs:0}·f·cosθ = {S(rv, "0.#")} kN", xc.ToHop));
                }
                else kq.Muc.Add(Muc(NhomKiemTra.Ben, "Góc trụ – kèo nóc: bụng chịu cắt", tc, _fv, "MPa", $"τ = M/(z·hw·tw) = {S(xc.M)}·10⁶/({S(zT)}·{S(hw)}·{S(_td.Tw)}) = {S(tc, "0.#")} MPa", xc.ToHop));
                var noc = TaiNoc().ToList();
                NhomBuLong(kq, "Đỉnh kèo nóc", noc, LK.HangBich, LK.DayBuLongBich, LK.DayBich, LK.DayBich, LK.RongBich, 0, 0);
                kq.Muc.Add(Han("Đỉnh kèo nóc: đường hàn bản bích", noc, LK.DuongHan));
                kq.GhiChu = Thep ? ""
                    : _n.BuLongXuyenDam ? "Bu lông chân trụ xuyên suốt dầm mái: đặt ống chờ trước khi đổ bê tông, tránh cốt thép dọc; thêm đai hai bên bu lông."
                    : "Bu lông hoá chất trên dầm mái BTCT: phải lấy sức chịu tải, cự ly mép theo tài liệu nhà sản xuất keo và bê tông thật.";
                return kq;
            }

            // ───────────── xà gồ ─────────────
            private double Nhip { get { double b = 0; for (int i = 1; i < _n.X.Count; i++) b = Math.Max(b, _n.X[i] - _n.X[i - 1]); return b > 0 ? b / 1000 : _b; } }

            public KetQuaCauKienPhu XaGo()
            {
                var c = _n.XaGoDo; var z = _n.XaGoMai; double L = Nhip, f = _c.ThuVien.XaGo.F, gc = _c.GammaC.XaGo;
                var kq = new KetQuaCauKienPhu { Ten = "Xà gồ nóc gió", SoBo = "", TietDien = $"{c.Ten} (đỡ tôn); {z.Ten} (mái nóc)", GhiChu = "Tính theo tiết diện nguyên như xà gồ mái chính; đối chiếu bảng tải của nhà sản xuất." };
                kq.SoLieu.Add($"Nhịp lớn nhất {S(L)} m, dầm đơn giản; f·γc = {S(f * gc, "0.#")} MPa.");
                var dc = ThietKePhu.DacTrungXaGo(DangTietDien.C, c.H, c.B, c.Tf, c.Tw); var dz = ThietKePhu.DacTrungXaGo(z.Dang, z.H, z.B, z.Tf, z.Tw);
                // Tôn đứng bắt cả vào đỉnh (hoặc chân) và xà gồ nên mỗi chỗ nhận nửa trọng lượng tôn, như nửa áp lực gió.
                // C đỡ tôn: gió ngang uốn quanh trục khoẻ (bụng nằm ngang), trọng lượng uốn quanh trục yếu
                double cao = Math.Max(_caoDiem, _caoChan), cMax = CDungLon;
                double qw = cMax * _w * cao / 2 * _gamW, qg = (_gTon * cao / 2 + dc.A * 78.5e-6 * 1.05) * 1.2;
                double s1 = qw * L * L / 8 * 1e6 / dc.Wx + qg * L * L / 8 * 1e6 / dc.Wy;
                kq.Muc.Add(Bo(BoPhanNocGio.XaGoDo, Muc(NhomKiemTra.Ben, $"{c.Ten}: gió ngang + trọng lượng", s1, f * gc, "MPa", $"qw = {S(qw, "0.###")}, qg = {S(qg, "0.###")} kN/m; σ = qw·L²/(8Wx) + qg·L²/(8Wy) = {S(s1, "0.#")} MPa")));
                double v1 = 5 * qw / _gamW * Math.Pow(L * 1000, 4) / (384 * _e * dc.Ix);
                kq.Muc.Add(Bo(BoPhanNocGio.XaGoDo, Muc(NhomKiemTra.BienDang, $"{c.Ten}: độ võng ngang", v1, L * 1000 / _c.BienDang.XaGoVong, "mm", $"δ = 5qL⁴/(384EIx) = {S(v1, "0.#")} mm")));
                // Z mái nóc: gió bốc và tĩnh + hoạt tải
                double gz = dz.A * 78.5e-6, r = _r.Max();
                double qb = Math.Max(CMep * _r[_r.Length - 1], Math.Max(CMai(true), CMaiDocLon) * r) * _w * _gamW - 0.9 * (_gMai * r * _cosA), qd = (_gMai * r + gz) * _gamG + _p * r * _cosA * _gamP, sin = Math.Sqrt(1 - _cosA * _cosA);
                double sb = Math.Max(0, qb) * L * L / 8 * 1e6 / dz.Wx, sd = qd * _cosA * L * L / 8 * 1e6 / dz.Wx + qd * sin * L * L / 32 * 1e6 / dz.Wy;
                kq.Muc.Add(Bo(BoPhanNocGio.XaGoMai, Muc(NhomKiemTra.Ben, $"{z.Ten} mái nóc: gió bốc", sb, f * gc, "MPa", $"dải mái {S(r, "0.##")} m; q = {S(qb, "0.###")} kN/m → {S(sb, "0.#")} MPa")));
                kq.Muc.Add(Bo(BoPhanNocGio.XaGoMai, Muc(NhomKiemTra.Ben, $"{z.Ten} mái nóc: tĩnh + hoạt tải", sd, f * gc, "MPa", $"q = {S(qd, "0.###")} kN/m, uốn xiên → {S(sd, "0.#")} MPa")));
                // Bu lông và bản mã
                double d = LK.DBuLongXaGo(_n.ViTri.Thep), rv = GammaB * Math.PI * d * d / 4 * Fvb46 / 1e3, rc = GammaB * d * Math.Min(c.Tw, z.Tw) * Fcb / 1e3, rb = Math.Min(rv, rc);
                double vb = Math.Max(qw, Math.Max(qb, qd)) * _b / LK.BuLongMoiXaGo;
                kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Bu lông M{d:0} xà gồ", vb, rb, "kN", $"N = q·b/2 = {S(vb)} kN ≤ min(cắt {S(rv, "0.#")}; ép mặt {S(rc, "0.#")}) kN"));
                // Bản đỡ xà gồ C hàn một cạnh vào cánh I (gió ngang kéo, trọng lượng uốn)
                double lh = _td.B - 2 * LK.DuongHan, nk = qw * _b, mg = qg * _b * _n.ViTri.CaoXaGo / 2;
                double sh = nk * 1e3 / (2 * LK.DuongHan * lh) + mg * 1e3 / (LK.DuongHan * lh * (LK.DayBanDo(_n.ViTri) + LK.DuongHan));
                kq.Muc.Add(Muc(NhomKiemTra.Ben, "Bản đỡ xà gồ C: đường hàn", sh, RHan, "MPa", $"hàn hai mặt, l = {S(lh)} mm: kéo {S(nk)} kN, M = {S(mg, "0")} kN·mm → {S(sh, "0.#")} MPa"));
                double st = nk * 1e3 / (_td.B * LK.DayBanDo(_n.ViTri)) + mg * 1e3 / (_td.B * LK.DayBanDo(_n.ViTri) * LK.DayBanDo(_n.ViTri) / 6);
                kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Bản đỡ xà gồ C dày {LK.DayBanDo(_n.ViTri):0}", st, _f, "MPa", $"σ = N/A + M/W = {S(st, "0.#")} MPa"));
                return kq;
            }

            // ───────────── dầm phụ đỡ khung đầu ─────────────
            /// <summary>Dầm đơn giản gác giữa hai kèo, chịu phản lực chân trụ khung đầu. Lực theo dốc mái đặt ở mặt trên dầm nên coi như một mình cánh trên chịu.</summary>
            public KetQuaCauKienPhu DamPhu()
            {
                (double L, double A, double B, double K) xau = (0, 0, 0, 0); double lon = -1;
                foreach (double x in _n.XDau)
                {
                    var g = _n.DamPhu.First(q => q.X0 < x && q.X1 > x); int i = _n.X.IndexOf(x);
                    double l = (g.X1 - g.X0) / 1000, a = (x - g.X0) / 1000, ke = Math.Abs(i > 0 ? _n.X[i - 1] - x : i + 1 < _n.X.Count ? _n.X[i + 1] - x : 0) / 1000, k = (ke / 2 + LK.LuiKhungDau / 1000) / _b, m = k * a * (l - a) / l;
                    if (m > lon) { lon = m; xau = (l, a, l - a, k); }
                }
                var (L, A, B, K) = xau; var d = _n.DamPhu[0].TietDien; double gc = _c.GammaC.Keo, f = _c.VatLieu.FTheoDay(d.Tf), wx = d.Ix / (d.H / 2), wc = d.Tf * d.B * d.B / 6, gbt = d.KgM * 9.81e-3 * _gamG, bt = gbt * L * L / 8;
                var kq = new KetQuaCauKienPhu { Ten = "Dầm phụ đỡ khung đầu nóc gió", SoBo = "", TietDien = d.Ten, Td = d };
                kq.SoLieu.Add($"Đầu nóc gió lùi vào trong nên khung đầu đứng trên hai dầm {d.Ten} gác giữa hai kèo: nhịp {S(L)} m, trụ cách gối {S(A)} m. Khung đầu nhận {S(K * _b)} m nóc gió, phản lực chân trụ bằng {S(K, "0.###")} lần khung giữa.");
                var chan = Lay("TRU", chan: true).Select(v => new NL(v.N * K, v.V * K, 0, v.ToHop)).ToList();
                double Mx(NL v) => Math.Abs(v.N) * A * B / L + bt; double My(NL v) => v.V * A * B / L;
                double pb = TieuChuanThep.PhiB(d, L * 1000, f, _e, TruongHopPsi.TapTrungCanhTren).PhiB;
                var (x1, s1) = Max(chan, v => Mx(v) * 1e6 / (pb * wx) + My(v) * 1e6 / wc);
                kq.Muc.Add(Muc(NhomKiemTra.OnDinhTongThe, "Uốn hai phương, ổn định tổng thể", s1, f * gc, "MPa", $"Mx = N·a·b/L + g·L²/8 = {S(Mx(x1))} kNm, My = V·a·b/L = {S(My(x1))} kNm (cánh trên chịu); Mx/(φb·Wx) + My/Wcánh, φb = {S(pb, "0.###")} → {S(s1, "0.#")} MPa", x1.ToHop));
                double hw = d.H - 2 * d.Tf; var (x2, q2) = Max(chan, v => Math.Abs(v.N) * Math.Max(A, B) / L + gbt * L / 2);
                kq.Muc.Add(Muc(NhomKiemTra.Ben, "Ứng suất tiếp tại gối", q2 * 1e3 / (hw * d.Tw), _c.VatLieu.HeSoCat * f * gc, "MPa", $"V = {S(q2)} kN; τ = V/(hw·tw)", x2.ToHop));
                // Độ võng: tải tiêu chuẩn lấy gần đúng bằng tải tính toán chia hệ số nhỏ nhất, tại điểm đặt lực
                double vong = chan.Max(v => Math.Abs(v.N)) / 1.2 * 1e3 * Math.Pow(A * B * 1e6, 2) / (3 * _e * d.Ix * L * 1000);
                kq.Muc.Add(Muc(NhomKiemTra.BienDang, "Độ võng dầm phụ", vong, L * 1000 / 250, "mm", $"δ = P·a²·b²/(3EI·L) = {S(vong, "0.#")} mm ≤ L/250"));
                NhomBuLong(kq, "Chân trụ khung đầu", chan, LK.BuLongDoc, LK.BuLongNgang, Math.Min(HinhNocGio.DayBanDe, d.Tf), HinhNocGio.DayBanDe, LK.RongBanDe, 0, 0);
                kq.Muc.Add(BanUon("Cánh trên dầm phụ chịu uốn tại bu lông", chan, LK.BuLongDoc, LK.BuLongNgang, 0, d.Tf, d.B, d.Tw, 5));
                double rb = Math.Min(GammaB * Math.PI * LK.DBuLong * LK.DBuLong / 4 * Fvb88, GammaB * LK.DBuLong * Math.Min(LK.DayBanMaDam, d.Tw) * Fcb) / 1e3;
                int nb = Thep ? LK.BuLongDauDam : LK.BuLongDauDamBt; var (x3, q3) = Max(chan, v => Math.Sqrt(Math.Pow(Math.Abs(v.N) * Math.Max(A, B) / L + gbt * L / 2, 2) + Math.Pow(v.V * Math.Max(A, B) / L, 2)) / nb);
                kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Đầu dầm phụ: {nb} bu lông M{LK.DBuLong:0}", q3, rb, "kN", $"mỗi bu lông {S(q3)} kN ≤ min(cắt; ép mặt) = {S(rb, "0.#")} kN", x3.ToHop));
                foreach (var k in kq.Muc) k.Bo = BoPhanNocGio.DamPhu;
                kq.GhiChu = Thep ? "" : "Bu lông hoá chất ở má dầm mái BTCT: lấy sức chịu tải theo tài liệu nhà sản xuất và bê tông thật.";
                return kq;
            }

            // ───────────── dọc nhà ─────────────
            /// <summary>Lực dọc nhà (tính toán) về một khoang giằng, một hàng trụ: gió hai đầu hồi nóc gió + ma sát gió trên tôn.</summary>
            private (double H, double Nho, double Keo, string DienGiai) LucDoc()
            {
                double a = HinhNocGio.BitDau(_n.ViTri, _l.Mai).Sum(p => { double s = 0; for (int i = 0; i < p.Length; i++) { var q = p[(i + 1) % p.Length]; s += p[i].Y * q.Z - q.Y * p[i].Z; } return Math.Abs(s) / 2; }) / 1e6;
                double fHoi = (Ct.MatDonGio + Math.Abs(Ct.MatKhuatGio)) * a * _w * _gamW / 2, L = _n.Dai / 1000;
                double rong = 2 * ((_n.ViTri.Rong / 2 + _n.ViTri.Vuon) / 1000 / _cosA + _caoDiem + _chanHo), fMs = MaSat * rong * L * _w * _gamW / 2;
                int nk = Math.Max(1, _n.SoKhoangGiang); double h = (fHoi + fMs) / nk, nho = 0, keo = h;
                if (_n.Giang.Count > 0) { var g = _n.Giang.OrderBy(q => Math.Abs(q.X1 - q.X0)).First(); double dz = Math.Abs(g.Z1 - g.Z0), dx = Math.Abs(g.X1 - g.X0); nho = h * dz / dx; keo = h * g.ChieuDai / dx; }
                return (h, nho, keo, $"mỗi hàng trụ: gió hai đầu hồi {S(a, "0.#")} m² = {S(fHoi)} kN, ma sát gió (cf = {S(MaSat)}) trên {S(L, "0.#")} m = {S(fMs)} kN; chia {nk} khoang giằng = {S(h)} kN.");
            }

            public KetQuaCauKienPhu DocNha()
            {
                const double d = LK.DGiang;
                var kq = new KetQuaCauKienPhu { Ten = "Giằng dọc nóc gió", SoBo = "", TietDien = $"Φ{d:0} chữ thập, {_n.SoKhoangGiang} khoang" };
                var g = LucDoc(); kq.SoLieu.Add(char.ToUpperInvariant(g.DienGiai[0]) + g.DienGiai.Substring(1));
                // Không giằng: trụ là công xôn theo phương yếu, lực chia đều cho mọi trụ
                double v = g.H * Math.Max(1, _n.SoKhoangGiang) / _n.X.Count, my = v * (_tru + _td.H / 2000);
                kq.SoLieu.Add($"Nếu không giằng, mỗi trụ chịu My = {S(my)} kNm theo phương yếu, riêng phần này đã {S(my * 1e6 / Wy, "0")} MPa và cánh kèo chính bị xoắn, nên bố trí giằng chéo ở khoang đầu, khoang cuối và cách nhau không quá {LK.NhipGiangToiDa / 1000:0} m.");
                double r = AbnBuLong(d) * _f * _c.GammaC.GiangTron / 1e3;
                kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Thanh giằng Φ{d:0} chịu kéo", g.Keo, r, "kN", $"một thanh kéo làm việc: N = {S(g.Keo)} kN ≤ Abn·f·γc = {S(AbnBuLong(d), "0")}·{S(_f)}·{S(_c.GammaC.GiangTron)} = {S(r, "0.#")} kN"));
                // Bụng trụ tại lỗ luồn giằng: bản tròn chịu lực tập trung qua bản đệm (đường chảy dẻo hình quạt)
                double rb = 2 * Math.PI * _td.Tw * _td.Tw * _f / 4 / (1 - LK.CanhDemGiang / (_td.H - 2 * _td.Tf)) / 1e3;
                kq.Muc.Add(Muc(NhomKiemTra.Ben, "Bụng trụ tại đầu giằng", g.Keo, rb, "kN", $"bản đệm {LK.CanhDemGiang:0}x{LK.CanhDemGiang:0}: F = 2π·(t²f/4)/(1 − c/hw) = {S(rb, "0.#")} kN"));
                return kq;
            }
        }
    }
}
