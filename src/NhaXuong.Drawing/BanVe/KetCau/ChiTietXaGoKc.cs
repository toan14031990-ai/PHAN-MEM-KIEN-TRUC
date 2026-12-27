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
    /// <summary>Tờ "CHI TIẾT XÀ GỒ, GIẰNG": xà gồ mái, xà gồ tường và lỗ khoan từng thanh, bản mã xà gồ nhìn chính diện, thanh giằng xà gồ,
    /// thanh chống xiên giữ cánh dưới kèo, liên kết giằng mái thanh tròn với bụng kèo, thanh giằng có tăng đơ; bảng thống kê các chi tiết này.</summary>
    public sealed class ChiTietXaGoKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT XÀ GỒ, GIẰNG";
        public ChiTietXaGoKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, ChiTietLienKetKc.ChuLon(c, tc), tc)
        {
            _mai = LietKeXaGoMai(m); _tuong = LietKeXaGoTuong(m);
        }
        public static bool CanLap(MoHinhKetCau kc) => kc.XaGoMaiDs.Count > 0 && kc.KhungNgang.Count > 1 && kc.XaGoMai.H >= 100;
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] TlTo = { 2, 5, 5, 10, 10 }, TlKeo = { 5, 10, 15, 20, 25 };
        protected override bool OCanDoi => true;
        protected override int SoMuc => TlTo.Length;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;
        private double Hf => _m.QuyTacKetCau.ChanCot.ChieuCaoDuongHan;

        /// <summary>Cánh dưới kèo có thanh chống xiên cách mỗi n xà gồ, bằng giả thiết chiều dài tính toán trong thuyết minh khung thép (chongXienMoiNXaGo).</summary>
        public const int ChongXienMoiNXaGo = 2;
        /// <summary>Đầu xà gồ vượt tim khung; hai thanh kề nhau chồng lên nhau tại bản mã và chung hai bu lông.</summary>
        public const double VuotTim = 45;
        /// <summary>Hai lỗ thanh giằng xà gồ cách mép trên, mép dưới bụng xà gồ.</summary>
        private const double MepLoGiang = 40;
        /// <summary>Đoạn ren mỗi đầu thanh giằng xà gồ.</summary>
        private const double RenGiang = 100;

        private readonly List<ThanhXaGo> _mai, _tuong;

        /// <summary>Một loại thanh xà gồ: chiều dài, vị trí các hàng lỗ bu lông bản mã và hàng lỗ thanh giằng tính từ đầu trái, số thanh.</summary>
        public sealed record ThanhXaGo(string Ma, double Dai, IReadOnlyList<double> LoGoi, IReadOnlyList<double> LoGiang, int SoThanh);

        /// <summary>Cắt một hàng xà gồ s0…s1 thành từng thanh nối tại các gối.</summary>
        private static IEnumerable<(double Dai, List<double> Goi, List<double> Giang)> Cat(double s0, double s1, IEnumerable<double> goi, IReadOnlyList<double> giang)
        {
            var g = goi.Where(x => x >= s0 - 1 && x <= s1 + 1).Select(x => Math.Round(x)).Distinct().OrderBy(x => x).ToList();
            // Cột đôi khe nhiệt: hai gối sát nhau thuộc cùng một thanh
            var nhom = new List<List<double>>();
            foreach (var x in g) if (nhom.Count > 0 && x - nhom[nhom.Count - 1][nhom[nhom.Count - 1].Count - 1] < 1500) nhom[nhom.Count - 1].Add(x); else nhom.Add(new List<double> { x });
            for (int i = 0; i + 1 < nhom.Count; i++)
            {
                double a = i == 0 ? Math.Min(s0, nhom[0][0] - VuotTim) : nhom[i][nhom[i].Count - 1] - VuotTim, b = i + 2 == nhom.Count ? Math.Max(s1, nhom[i + 1][nhom[i + 1].Count - 1] + VuotTim) : nhom[i + 1][0] + VuotTim;
                var lo = (i == 0 ? nhom[0] : nhom[i].Skip(nhom[i].Count - 1)).Concat(i + 2 == nhom.Count ? nhom[i + 1] : nhom[i + 1].Take(1));
                yield return (Math.Round(b - a), lo.Select(x => Math.Round(x - a)).ToList(), giang.Where(x => x > a && x < b).Select(x => Math.Round(x - a)).OrderBy(x => x).ToList());
            }
        }

        private static List<ThanhXaGo> Gop(string ma, IEnumerable<(double Dai, List<double> Goi, List<double> Giang)> thanh)
        {
            // Thanh đảo đầu là cùng một loại
            string Khoa(double dai, IEnumerable<double> goi, IEnumerable<double> giang) => $"{dai:0}|{string.Join(",", goi.Select(x => $"{x:0}"))}|{string.Join(",", giang.Select(x => $"{x:0}"))}";
            string Chuan((double Dai, List<double> Goi, List<double> Giang) t)
            {
                string a = Khoa(t.Dai, t.Goi, t.Giang), b = Khoa(t.Dai, t.Goi.Select(x => t.Dai - x).Reverse(), t.Giang.Select(x => t.Dai - x).Reverse());
                return string.CompareOrdinal(a, b) <= 0 ? a : b;
            }
            return thanh.GroupBy(Chuan).OrderByDescending(g => g.Count()).ThenByDescending(g => g.First().Dai)
                .Select((g, i) => new ThanhXaGo($"{ma}-{i + 1}", g.First().Dai, g.First().Goi, g.First().Giang, g.Count())).ToList();
        }

        public static List<ThanhXaGo> LietKeXaGoMai(MoHinhDaDung m)
        {
            var kc = m.KetCau; var khung = kc.KhungNgang.Select(k => k.X).ToList();
            var giang = kc.ThanhChongXaGoDs.Select(t => Math.Round(t.X0)).Distinct().ToList();
            return Gop("XG", kc.XaGoMaiDs.SelectMany(h => Cat(h.X0, h.X1, khung, giang)));
        }

        public static List<ThanhXaGo> LietKeXaGoTuong(MoHinhDaDung m)
        {
            var kc = m.KetCau;
            return Gop("XGT", kc.XaGoTuongDs.SelectMany(x => Cat(x.S0, x.S1, kc.Cot.Where(c => x.DocNha ? c.Cot.TrucDoc == x.Mat && c.Cot.Loai != LoaiCot.Hoi : c.Cot.TrucNgang == x.Mat).Select(c => x.DocNha ? c.Cot.X : c.Cot.Y), Array.Empty<double>())));
        }

        /// <summary>Số thanh chống xiên: mỗi khung, mỗi mặt mái cứ hai xà gồ một thanh.</summary>
        public static int SoThanhChongXien(MoHinhKetCau kc) => kc.VatLieuKhung != VatLieuKc.Thep ? 0 : kc.KhungNgang.Count * kc.XaGoMaiDs.GroupBy(x => x.Mat).Sum(g => g.Select(x => Math.Round(x.Y)).Distinct().Count() / ChongXienMoiNXaGo);

        private static readonly double[] TiLeLo = { 0.3, 0.75 };
        /// <summary>Hai lỗ bu lông bản mã trên bụng xà gồ (tính từ đáy), khớp chi tiết 5.</summary>
        private static IEnumerable<double> LoBanMa(TietDienKc x) => TiLeLo.Select(q => Math.Round((x.H - 30) * q));

        protected override List<Hinh> TaoHinh(int muc)
        {
            int a = TlTo[muc], b = TlKeo[muc];
            var ds = new List<Hinh>();
            if (_mai.Count > 0) ds.Add(HinhThanh("XÀ GỒ MÁI", KC.XaGoMai, _mai[0], b));
            if (_tuong.Count > 0) ds.Add(HinhThanh("XÀ GỒ TƯỜNG", KC.XaGoTuong, _tuong[0], b));
            if (Thep) ds.Add(HinhChongXien(b));
            ds.Add(HinhBanMa(a));
            if (KC.ThanhChongXaGoDs.Count > 0) { ds.Add(HinhGiangXaGo(b)); ds.Add(HinhThanhGiang(a)); }
            if (GiangTron is { } g) { if (Thep) ds.Add(HinhGiangBungKeo(g, a)); ds.Add(HinhTangDo(g, a)); }
            return ds;
        }

        private TietDienKc? GiangTron => KC.GiangMaiDs.Select(g => g.TietDien).FirstOrDefault(HinhHocKhungKc.LaThanhTron);

        // ─────────── thanh xà gồ và lỗ khoan (vẽ ngắt đoạn, kích thước ghi số thật) ───────────
        private Hinh HinhThanh(string ten, TietDienKc x, ThanhXaGo t, int tl)
        {
            // Mốc thật → chỗ vẽ: các mốc cách xa được kéo lại gần, có nét cắt giữa
            var moc = new[] { 0.0, t.Dai }.Concat(t.LoGoi).Concat(t.LoGiang).Distinct().OrderBy(v => v).ToList();
            var ve = new List<double> { 0 }; double ngan = 26 * tl;
            for (int i = 1; i < moc.Count; i++) ve.Add(ve[i - 1] + Math.Max(Math.Min(moc[i] - moc[i - 1], ngan), 9 * tl));
            double U(double v) => ve[moc.IndexOf(v)];
            double L = ve[ve.Count - 1], H = x.H; bool z = x.Dang == DangTietDien.Z;
            var h = OHinh($"{ten} {t.Ma} – {t.SoThanh} THANH", tl, 0, 0, L, H, 2, 2);
            h.Ve = hh =>
            {
                double lip = Math.Min(20, H / 5);
                // Đoạn liền giữa hai nét cắt
                var cat = Enumerable.Range(1, moc.Count - 1).Where(i => moc[i] - moc[i - 1] > ve[i] - ve[i - 1] + 1).Select(i => (ve[i] + ve[i - 1]) / 2).ToList();
                double tu = 0;
                foreach (var den in cat.Concat(new[] { L }))
                {
                    double a = tu, b = den;
                    foreach (var v in new[] { 0.0, H }) Duong("KC-XAGO", a, v, b, v);
                    Duong("KC-XAGO", a, lip, b, lip); Duong(z ? "KC-MONG-KHUAT" : "KC-XAGO", a, H - lip, b, H - lip);
                    if (a < 1) Duong("KC-XAGO", 0, 0, 0, H); if (b > L - 1) Duong("KC-XAGO", L, 0, L, H);
                    if (a > 1) NetCatDung(0, H, a); if (b < L - 1) NetCatDung(0, H, b);
                    tu = den + 1.6 * tl;
                }
                foreach (var g in t.LoGoi) foreach (var v in LoBanMa(x)) LoOvan(U(g), v, 14, 20);
                foreach (var g in t.LoGiang) foreach (var v in new[] { MepLoGiang, H - MepLoGiang }) { Tron("KC-BULONG", U(g), v, 7); DauTam(U(g), v, 7); }
                double cuoi = U(t.LoGoi[t.LoGoi.Count - 1]);
                GhiChu($"Xà gồ {x.Ten}", L - 1, H * 0.94);
                GhiChu("Lỗ ô van 14x20, 2 lỗ mỗi gối, bu lông M12", cuoi + 7, LoBanMa(x).Last());
                if (t.LoGiang.Count > 0) GhiChu("2 lỗ tròn Φ14 cho thanh giằng xà gồ", U(t.LoGiang[t.LoGiang.Count - 1]) + 7, MepLoGiang);
                GhiChuPhai();
                KichThuoc(true, ve, hh.V0 - 6 * tl, (i, a, b) => So(Math.Abs(moc[i + 1] - moc[i]), "0"));
                KichThuoc(true, new List<double> { 0, L }, hh.V0 - 12.5 * tl, (i, a, b) => So(t.Dai, "0"));
                KtTrai(LoBanMa(x).Concat(new[] { 0, H })); KtTrai(new[] { 0, H }, 1);
            };
            return h;
        }

        private void DauTam(double u, double v, double r)
        {
            double l = r + 1.2 * _h.TyLe; Duong("KT-TRUC", u - l, v, u + l, v); Duong("KT-TRUC", u, v - l, u, v + l);
        }
        /// <summary>Lỗ ô van dài theo phương ngang.</summary>
        private void LoOvan(double u, double v, double d, double dai)
        {
            double r = d / 2, k = (dai - d) / 2;
            Da("KC-BULONG", Enumerable.Range(0, 9).Select(i => -Math.PI / 2 + i * Math.PI / 8).Select(g => (u + k + r * Math.Cos(g), v + r * Math.Sin(g)))
                .Concat(Enumerable.Range(0, 9).Select(i => Math.PI / 2 + i * Math.PI / 8).Select(g => (u - k + r * Math.Cos(g), v + r * Math.Sin(g)))));
            DauTam(u, v, dai / 2);
        }

        // ─────────── thanh chống xiên cánh dưới kèo ───────────
        private const double CanhL = 40, DayL = 4, BanChong = 80;
        /// <summary>Thanh chống 45°: lỗ trên tại xà gồ cách đáy xà gồ 45, lỗ dưới cách mặt cánh dưới kèo 60.</summary>
        private (double U0, double V0, double U1, double V1) TimChong
        {
            get { var k = KC.Keo; double u0 = k.Tw / 2 + 50, v0 = -k.H + k.Tf + 60, v1 = 45; return (u0, v0, u0 + (v1 - v0), v1); }
        }
        private double DaiChong { get { var t = TimChong; return Math.Round((Math.Sqrt(2) * (t.V1 - t.V0) + 80) / 5) * 5; } }
        private const double KgL40 = 2.42;

        private Hinh HinhChongXien(int tl)
        {
            var k = KC.Keo; var x = KC.XaGoMai; var (u0, v0, u1, v1) = TimChong;
            double tr = -Math.Max(k.B / 2, 60) - 12 * tl, ph = u1 + 100;
            var h = OHinh("THANH CHỐNG XIÊN Ở KÈO", tl, tr, -k.H, ph, x.H, 2, 1);
            h.Ve = hh =>
            {
                ChuICat("KC-KEO", k, 0, 0, k.H);
                foreach (var v in new[] { 0.0, x.H }) Duong("KC-XAGO", tr, v, ph, v);
                Duong("KC-XAGO", tr, 20, ph, 20); Duong(x.Dang == DangTietDien.Z ? "KC-MONG-KHUAT" : "KC-XAGO", tr, x.H - 20, ph, x.H - 20);
                NetCatDung(0, x.H, tr); NetCatDung(0, x.H, ph);
                ChuNhat("KC-BANMA", -60, 0, 60, x.H - 30);
                foreach (var v in LoBanMa(x)) BuLongMatDep(0, v, 12);
                // Bản mã hàn vào bụng và cánh dưới kèo
                ChuNhat("KC-BANMA", k.Tw / 2, -k.H + k.Tf, k.Tw / 2 + BanChong, -k.H + k.Tf + BanChong + 10);
                Han(k.Tw / 2, -k.H + k.Tf, 1, 1, 5);
                double c = Math.Sqrt(0.5), e = 40, w = CanhL / 2;
                (double, double) P(double t, double n) => (u0 + c * t - c * n, v0 + c * t + c * n);
                double l = Math.Sqrt(2) * (v1 - v0);
                Da("KC-KEO", new[] { P(-e, -w), P(l + e, -w), P(l + e, w), P(-e, w) });
                Da("KC-KEO", new[] { P(-e, w - DayL), P(l + e, w - DayL) }, false);
                BuLongMatDep(u0, v0, 12); BuLongMatDep(u1, v1, 12);
                GhiChu($"Xà gồ {x.Ten}", ph - 30, x.H - 6);
                GhiChu("1M12x40, lỗ Φ14 khoan khi lắp", u1 + 12, v1);
                GhiChu($"Thanh chống L{CanhL:0}x{DayL:0}, L = {DaiChong:0} với kèo cao {k.H:0}; đoạn kèo cao hơn thì dài theo kèo", (u0 + u1) / 2 + 14, (v0 + v1) / 2 - 14);
                GhiChu("1M12x40, lỗ Φ14", u0 + 12, v0);
                GhiChu($"Bản mã PL6x{BanChong:0}x{BanChong + 10:0} hàn hf = 5", k.Tw / 2 + BanChong, -k.H + k.Tf + 14);
                GhiChu($"Kèo {k.Ten}", k.B / 2, -k.H + k.Tf / 2);
                GhiChuPhai();
                KtTrai(new[] { -k.H, v0, 0, v1, x.H }); KtTrai(new[] { -k.H, 0, x.H }, 1); KtDuoi(new[] { 0, u0, u1 });
            };
            return h;
        }

        // ─────────── bản mã xà gồ nhìn chính diện ───────────
        private Hinh HinhBanMa(int tl)
        {
            var x = KC.XaGoMai; double hm = x.H - 30; var k = KC.Keo; double b = Math.Max(k.B / 2, 60);
            var h = OHinh("BẢN MÃ XÀ GỒ MÁI", tl, -b, Thep ? -k.Tf : -40, b, hm, 2, 2);
            h.Ve = hh =>
            {
                if (Thep) ThepCat("KC-KEO", -b, -k.Tf, b, 0); else { ChuNhat("KC-KEO", -b, -40, b, 0); }
                ChuNhat("KC-BANMA", -60, 0, 60, hm);
                foreach (var v in LoBanMa(x)) { Tron("KC-BULONG", 0, v, 7); DauTam(0, v, 7); }
                foreach (var u in Enumerable.Range(0, (int)(120 / (1.6 * tl)))) Duong("KC-HAN", -60 + u * 1.6 * tl, 0, -60 + u * 1.6 * tl + 0.8 * tl, 1.1 * tl);
                GhiChu("2 lỗ Φ14, bu lông M12 cấp bền 4.6", 7, LoBanMa(x).Last());
                GhiChu($"Bản mã PL6x120x{hm:0}", 60, hm * 0.5);
                GhiChu($"Hàn góc hai mặt hf={Hf - 2:0} vào {(Thep ? "cánh trên kèo" : "bản chôn sẵn trên dầm mái")}", 56, 2);
                GhiChuPhai();
                KtDuoi(new[] { -60.0, 0, 60 }); if (Thep) KtDuoi(new[] { -k.B / 2, k.B / 2 }, 1);
                KtTrai(LoBanMa(x).Concat(new[] { 0, hm })); KtTrai(new[] { 0, hm }, 1);
            };
            return h;
        }

        // ─────────── thanh giằng xà gồ ───────────
        private Hinh HinhGiangXaGo(int tl)
        {
            var x = KC.XaGoMai; double a = KC.KhoangCachXaGoMai, d = KC.ThanhChongXaGo.H > 0 ? KC.ThanhChongXaGo.H : _m.QuyTacKetCau.XaGo.DuongKinhThanhChong;
            double L = 150 + a + 150;
            var h = OHinh("GIẰNG XÀ GỒ MÁI", tl, 0, -20, L, x.H + 35, 1, 1);
            h.Ve = hh =>
            {
                Duong("KC-KEO", 0, 0, L, 0); Duong("KC-KEO", 0, -20, L, -20);
                Duong("KC-CHITIET", 0, x.H, L, x.H); Duong("KC-CHITIET", 0, x.H + 30, L, x.H + 30);
                double t = Math.Max(x.Tw, 0.45 * tl);
                foreach (var u in new[] { 150, 150 + a })
                {
                    _to.Them(new ToMau("KC-XAGO", TietDienXaGo(x.Dang == DangTietDien.Z, x.H, x.B, t, 20, 1).Select(q => M(u + q.A, q.B)), MauToMau.Dac));
                }
                // Mỗi khoang một thanh: lỗ trên xà gồ này sang lỗ dưới xà gồ kia, đai ốc hai phía bụng
                void Thanh(double ua, double va, double ub, double vb)
                {
                    double l = Math.Sqrt((ub - ua) * (ub - ua) + (vb - va) * (vb - va)), cu = (ub - ua) / l, cv = (vb - va) / l, r = d / 2;
                    foreach (int s in new[] { -1, 1 }) Duong("KC-KEO", ua - s * cv * r, va + s * cu * r, ub - s * cv * r, vb + s * cu * r);
                }
                double vD = MepLoGiang, vT = x.H - MepLoGiang;
                Thanh(150 - 45, vD, 150 + a + 45, vT); Thanh(0, vT - 5, 150 + 45, vT); Thanh(150 + a - 45, vD, L, vD + 5);
                foreach (var (u, v) in new[] { (150.0, vD), (150.0, vT), (150 + a, vD), (150 + a, vT) })
                    foreach (int s in new[] { -1, 1 }) { double m = u + (s < 0 ? -2 : t + 2); ChuNhat("KC-BULONG", Math.Min(m, m + s * 0.8 * d), v - 0.9 * d, Math.Max(m, m + s * 0.8 * d), v + 0.9 * d); }
                GhiChu("Tôn mái", L - 40, x.H + 30);
                GhiChu($"Xà gồ {x.Ten}", 150 + a + t, x.H * 0.5);
                GhiChu($"Thanh giằng xà gồ Φ{d:0}, 4 đai ốc + 4 long đen mỗi thanh", 150 + a * 0.6, vD + (vT - vD) * 0.6);
                GhiChu(Thep ? $"Kèo {KC.Keo.Ten}" : $"Dầm mái {KC.Keo.Ten}", L - 60, -10);
                GhiChuPhai();
                KichThuoc(true, new List<double> { 150, 150 + a }, hh.V0 - 6 * tl, (i, p, q) => $"a ≤ {So(a, "0")}"); KtTrai(new[] { 0, vD, vT, x.H });
            };
            return h;
        }

        private double DGiang => KC.ThanhChongXaGo.H > 0 ? KC.ThanhChongXaGo.H : _m.QuyTacKetCau.XaGo.DuongKinhThanhChong;
        private double DaiGiang => Math.Round((KC.KhoangCachXaGoMai + 2 * RenGiang) / 10) * 10;

        private Hinh HinhThanhGiang(int tl)
        {
            double d = DGiang, giua = 26 * tl, L = 2 * RenGiang + giua, r = d / 2;
            var h = OHinh($"THANH GIẰNG XÀ GỒ Φ{d:0}", tl, 0, -1.6 * d, L, 1.6 * d, 0, 2);
            h.Ve = hh =>
            {
                double m0 = L / 2 - tl, m1 = L / 2 + tl;
                foreach (int s in new[] { -1, 1 }) { Duong("KC-KEO", 0, s * r, m0, s * r); Duong("KC-KEO", m1, s * r, L, s * r); }
                foreach (var u in new[] { 0, L }) Duong("KC-KEO", u, -r, u, r);
                NetCatDung(-r, r, m0); NetCatDung(-r, r, m1);
                foreach (int s in new[] { 0, 1 })
                {
                    double G(double u) => s == 0 ? u : L - u;
                    for (double u = 0; u < RenGiang - 1; u += Math.Max(3, 0.7 * tl)) Duong("KC-KEO", G(u), -r, G(u + 1), r);
                    foreach (var u in new[] { 40.0, 40 + 0.8 * d + 14 }) ChuNhat("KC-BULONG", Math.Min(G(u), G(u + 0.8 * d)), -0.9 * d, Math.Max(G(u), G(u + 0.8 * d)), 0.9 * d);
                    foreach (var u in new[] { 40 + 0.8 * d, 40 + 0.8 * d + 11 }) ThepCat("KC-BANMA", Math.Min(G(u), G(u + 3)), -1.3 * d, Math.Max(G(u), G(u + 3)), 1.3 * d);
                }
                GhiChu($"Thép tròn Φ{d:0} mạ kẽm, ren hai đầu", L - RenGiang - 4 * tl, r);
                GhiChu("Đai ốc, long đen kẹp hai mặt bụng xà gồ", L - 40, 0.9 * d);
                GhiChuPhai();
                KichThuoc(true, new List<double> { 0, RenGiang, L - RenGiang, L }, hh.V0 - 6 * tl, (i, a, b) => So(i == 1 ? DaiGiang - 2 * RenGiang : RenGiang, "0"));
                KichThuoc(true, new List<double> { 0, L }, hh.V0 - 12.5 * tl, (i, a, b) => So(DaiGiang, "0"));
            };
            return h;
        }

        // ─────────── giằng mái thanh tròn ───────────
        private static double DGiangTron(TietDienKc g) => g.H > 0 ? g.H : double.Parse(new string(g.Ten.Skip(1).TakeWhile(char.IsDigit).ToArray()));
        /// <summary>Đệm nửa ống thép dưới đai ốc cho thanh giằng xiên qua bụng kèo.</summary>
        private const double OngDem = 113.5, DayOng = 6, DaiDem = 100;

        private Hinh HinhGiangBungKeo(TietDienKc g, int tl)
        {
            double d = DGiangTron(g), t = KC.Keo.Tw, R = OngDem / 2, L = 260;
            var g0 = KC.GiangMaiDs.First(x => x.TietDien == g || x.TietDien.Ten == g.Ten);
            double dx = Math.Abs(g0.X1 - g0.X0), dy = Math.Abs(g0.Y1 - g0.Y0), l0 = Math.Sqrt(dx * dx + dy * dy), cu = dx / l0, cv = dy / l0;
            var h = OHinh("GIẰNG MÁI – BỤNG KÈO (NHÌN TỪ TRÊN)", tl, -150, -130, L, 170, 1, 1);
            h.Ve = hh =>
            {
                // Bụng kèo cắt ngang chạy đứng; thanh xiên xuyên lỗ, đệm nửa ống phía ngoài
                ThepCat("KC-KEO", -t / 2, -130, t / 2, 170); NetCat(-t / 2, t / 2, -130); NetCat(-t / 2, t / 2, 170);
                double r = d / 2, dau = R + 2 * 0.8 * d + 12 + 0.5 * d, dVe = Math.Min(L / cu, 160 / Math.Max(cv, 0.01));
                (double, double) P(double a, double n) => (cu * a - cv * n, cv * a + cu * n);
                Da("KC-KEO", new[] { P(-t / 2 - dau, -r), P(dVe, -r) }, false); Da("KC-KEO", new[] { P(-t / 2 - dau, r), P(dVe, r) }, false); Da("KC-KEO", new[] { P(-t / 2 - dau, -r), P(-t / 2 - dau, r) }, false);
                // Đệm nửa ống, tâm tại mặt bụng
                var ngoai = Enumerable.Range(0, 17).Select(i => Math.PI / 2 + i * Math.PI / 16).Select(a => (-t / 2 + R * Math.Cos(a), R * Math.Sin(a))).ToList();
                var trong = Enumerable.Range(0, 17).Select(i => 3 * Math.PI / 2 - i * Math.PI / 16).Select(a => (-t / 2 + (R - DayOng) * Math.Cos(a), (R - DayOng) * Math.Sin(a)));
                var ong = ngoai.Concat(trong).ToList(); To(DayOng / tl < 0.9 ? "KC-BANMA" : "KC-HATCH", ong, DayOng / tl < 0.9 ? MauToMau.Dac : MauToMau.GachCheo, 0.7); Da("KC-BANMA", ong);
                double a0 = -(t / 2 + R) - 2;
                Da("KC-BULONG", new[] { P(a0, -1.4 * d), P(a0 - 4, -1.4 * d), P(a0 - 4, 1.4 * d), P(a0, 1.4 * d) });
                foreach (var e in new[] { a0 - 4, a0 - 4 - 0.8 * d }) Da("KC-BULONG", new[] { P(e, -0.87 * d), P(e - 0.8 * d, -0.87 * d), P(e - 0.8 * d, 0.87 * d), P(e, 0.87 * d) });
                var th = P(dVe * 0.7, r);
                GhiChu($"Thanh giằng {g.Ten}, căng bằng tăng đơ", th.Item1, th.Item2);
                GhiChu($"Bụng kèo PL{t:0}, lỗ ô van {d + 2:0}x{Math.Ceiling((d + 2 + (t + 4) * cv / cu) / 5) * 5 + 5:0} theo hướng thanh", t / 2, -40);
                GhiChu($"Đệm nửa ống Φ{So(OngDem)}x{DayOng:0}, dài {DaiDem:0}, lỗ ô van như bụng kèo", -t / 2 - R * 0.7, -R * 0.7);
                var ec = P(a0 - 4 - 0.8 * d, -0.87 * d); GhiChu("2 đai ốc + long đen", ec.Item1, ec.Item2);
                GhiChuPhai();
                KtTrai(new[] { -R, 0, R }); KtDuoi(new[] { -t / 2 - R, -t / 2 });
            };
            return h;
        }

        private Hinh HinhTangDo(TietDienKc g, int tl)
        {
            double d = DGiangTron(g), r = d / 2, than = 12 * d, ngoai = 14 * tl, L = than + 2 * ngoai, w = 1.6 * d;
            var h = OHinh($"THANH GIẰNG {g.Ten} VÀ TĂNG ĐƠ", tl, 0, -w, L, w, 0, 1);
            h.Ve = hh =>
            {
                double a = ngoai, b = ngoai + than;
                foreach (int s in new[] { -1, 1 })
                {
                    Duong("KC-KEO", 0, s * r, a + 2.5 * d, s * r); Duong("KC-KEO", b - 2.5 * d, s * r, L, s * r);
                    // Hai má tăng đơ
                    ChuNhat("KC-BULONG", a + d, Math.Min(s * w, s * (w - 0.45 * d)), b - d, Math.Max(s * w, s * (w - 0.45 * d)));
                }
                foreach (var u in new[] { a, b - 1.2 * d }) ChuNhat("KC-BULONG", u, -w, u + 1.2 * d, w);
                Duong("KC-KEO", a + 2.5 * d, -r, a + 2.5 * d, r); Duong("KC-KEO", b - 2.5 * d, -r, b - 2.5 * d, r);
                for (double u = 0; u < 2.5 * d; u += Math.Max(d / 6, 0.6 * tl)) { Duong("KC-KEO", a + u, -r, a + u + d / 8, r); Duong("KC-KEO", b - u, -r, b - u - d / 8, r); }
                NetCatDung(-r, r, 0); NetCatDung(-r, r, L); Duong(LopTim, -2 * tl, 0, L + 2 * tl, 0);
                GhiChu($"Tăng đơ thép cho ren M{d:0}, một đầu ren trái, một đầu ren phải", b - d, w * 0.9);
                GhiChu($"Thanh {g.Ten}, chiều dài theo mặt bằng giằng", L - 4 * tl, -r);
                GhiChuPhai();
                KichThuoc(true, new List<double> { 0, L }, hh.V0 - 6 * tl, (i, p, q) => "L theo mặt bằng giằng");
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            double W = _c.KhungTen.Rong; var x = KC.XaGoMai;
            string Lo(ThanhXaGo t) => string.Join(" / ", t.LoGoi.Select(v => So(v, "0")));
            string Lg(ThanhXaGo t) => t.LoGiang.Count == 0 ? "–" : string.Join(" / ", t.LoGiang.Select(v => So(v, "0")));
            const int toiDa = 12;
            var hang = new List<string[]> { new[] { "MÃ", "SỐ THANH", "DÀI (mm)", "LỖ GỐI CÁCH ĐẦU TRÁI", "LỖ GIẰNG CÁCH ĐẦU TRÁI" } };
            hang.AddRange(_mai.Concat(_tuong.Take(Math.Max(2, toiDa - _mai.Count))).Select(t => new[] { t.Ma, t.SoThanh.ToString(), So(t.Dai, "0"), Lo(t), Lg(t) }));
            var ds = new List<BangChuanBi> { Bang("THỐNG KÊ THANH XÀ GỒ", new[] { 20, 24, 28, (W - 72) / 2, (W - 72) / 2 }, new[] { true, true, true, true, true }, hang) };
            int soGiang = KC.ThanhChongXaGoDs.Sum(t => Math.Max(0, KC.XaGoMaiDs.Count(q => q.Y >= Math.Min(t.Y0, t.Y1) - 1 && q.Y <= Math.Max(t.Y0, t.Y1) + 1) - 1)), soChong = SoThanhChongXien(KC);
            var ct = new List<string[]> { new[] { "CHI TIẾT", "QUY CÁCH", "DÀI (mm)", "SỐ LƯỢNG", "KHỐI LƯỢNG (kg)" } };
            if (soGiang > 0) ct.Add(new[] { "Thanh giằng xà gồ", $"Φ{DGiang:0}", So(DaiGiang, "0"), soGiang.ToString(), "theo tờ thống kê" });
            if (soChong > 0)
            {
                ct.Add(new[] { "Thanh chống xiên", $"L{CanhL:0}x{DayL:0}", So(DaiChong, "0"), soChong.ToString(), So(soChong * DaiChong / 1000 * KgL40, "0") });
                ct.Add(new[] { "Bản mã thanh chống xiên", $"PL6x{BanChong:0}", So(BanChong + 10, "0"), soChong.ToString(), So(soChong * 6 * BanChong * (BanChong + 10) * 7.85e-6, "0") });
            }
            if (GiangTron != null && Thep) ct.Add(new[] { "Đệm nửa ống giằng mái", $"Φ{So(OngDem)}x{DayOng:0}", So(DaiDem, "0"), (2 * KC.GiangMaiDs.Count).ToString(), So(2 * KC.GiangMaiDs.Count * Math.PI * (OngDem - DayOng) / 2 * DayOng * DaiDem * 7.85e-6, "0") });
            if (ct.Count > 1) ds.Add(Bang("THỐNG KÊ CHI TIẾT GIẰNG", new[] { 52, 34, 28, 30, W - 144 }, new[] { false, true, true, true, true }, ct));
            var g = new List<string>
            {
                $"Đầu xà gồ vượt tim khung {VuotTim:0}, hai thanh kề nhau {(x.Dang == DangTietDien.Z ? "lồng vào nhau" : "áp hai mặt bản mã")}, chung 2 bu lông M12.{(_tuong.Count > 0 && KC.XaGoTuong.Dang == DangTietDien.C ? " Xà gồ tường chữ C: hai thanh kề nhau áp hai mặt bản mã." : "")}",
                "Bản vẽ thanh ngắt đoạn, chiều dài và khoảng cách lỗ theo số ghi. Lỗ dập trước khi mạ, không khoét bằng mỏ cắt.",
            };
            if (soGiang > 0) g.Add("Thanh giằng xà gồ đi từ lỗ trên của xà gồ này sang lỗ dưới của xà gồ kế; siết thẳng xà gồ trước khi lợp tôn.");
            if (soChong > 0) g.Add($"Thanh chống xiên giữ cánh dưới kèo khi cánh dưới chịu nén, đặt mỗi khung, cứ {ChongXienMoiNXaGo} xà gồ một thanh, theo giả thiết trong thuyết minh tính khung.");
            if (soChong > 0) g.Add("Thanh chống xiên, bản mã của thanh chống và đệm nửa ống chưa có trong tờ thống kê thép hình; cộng thêm theo bảng trên.");
            if (_tuong.Count > Math.Max(2, toiDa - _mai.Count)) g.Add($"Bảng ghi {Math.Max(2, toiDa - _mai.Count)} loại xà gồ tường nhiều thanh nhất trong {_tuong.Count} loại; các loại còn lại cắt theo mặt đứng.");
            ds.Add(BangGhiChu(g));
            return ds;
        }
    }
}
