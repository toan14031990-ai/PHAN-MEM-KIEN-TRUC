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
    /// <summary>Tờ "MẶT ĐỨNG TRIỂN KHAI KHUNG" (khung thép, mỗi nhịp một tờ, tỷ lệ lớn ~1:50): cột, kèo vẽ đủ bản cánh / nách vát,
    /// kèo chia thành từng cấu kiện gia công theo mối nối, mỗi liên kết có bản bích + từng bu lông, sườn gia cường cột tại cánh kèo,
    /// sườn bụng kèo, xà gồ C cắt ngang + bản mã + 2 bu lông, chân cột (bản đế, vữa, bu lông neo), vai cột + dầm cầu trục;
    /// ghi tên cấu kiện (C-A, K-A-B.1…) và tiết diện trên từng thanh; bảng cấu kiện và bảng bu lông theo nhịp.
    /// Hình học lấy từ cùng mô hình với sơ đồ khung, chi tiết liên kết dùng chung <see cref="CauTaoLienKetKc"/>.</summary>
    public sealed class KhungTrienKhaiKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "MẶT ĐỨNG TRIỂN KHAI KHUNG";
        private readonly int _nhip;
        private readonly string _toChiTiet;
        public KhungTrienKhaiKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, int nhip, string toChiTiet) : base(m, c, tc) { _nhip = nhip; _toChiTiet = toChiTiet; }

        /// <summary>Số tờ (số nhịp khung điển hình) khi khung là thép; 0 khi BTCT.</summary>
        public static int SoTo(MoHinhKetCau kc) => kc.VatLieuKhung != VatLieuKc.Thep || kc.KhungNgang.Count == 0 ? 0
            : Math.Max(0, kc.KhungDienHinh.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).Select(t => t.ViTri).Distinct().Count() - 1);

        protected override string TieuDeTo => SoTo(KC) > 1 ? $"{TenBanVe} (NHỊP {TenNhip})" : TenBanVe;
        private static readonly int[] Muc = { 40, 50, 60, 75, 100 };
        protected override int SoMuc => Muc.Length;

        private QuyTacChanCot QC => _m.QuyTacKetCau.ChanCot;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        private double D => QC.DuongKinhBuLongLienKet;
        private double TBich => QC.DayBanBichKeo;
        private KhungNgangKc Khung => KC.KhungDienHinh;
        private string TenNhip => $"{Cots[_nhip].Truc}-{Cots[_nhip + 1].Truc}";
        private int SoKhung => Math.Max(1, KC.KhungNgang.Count(k => !k.DauHoi));

        // ───────────────────────────── hình học khung ─────────────────────────────
        private sealed record CotVe(double Y, TietDienKc Td, string Truc, Core.CauHinh.LoaiCot Loai)
        {
            public double Trai => Y - Td.H / 2;
            public double Phai => Y + Td.H / 2;
        }

        private List<CotVe>? _cots;
        private List<CotVe> Cots => _cots ??= Khung.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).GroupBy(t => t.ViTri)
            .Select(g =>
            {
                var n = Khung.TimNut(g.First().NutDau);
                var c = KC.Cot.FirstOrDefault(x => x.Cot.TrucDoc == g.Key && Math.Abs(x.Cot.Y - n.Y) < 1 && x.Cot.Loai != Core.CauHinh.LoaiCot.Hoi);
                return new CotVe(n.Y, g.First().TietDienDau, g.Key, c?.Cot.Loai ?? Core.CauHinh.LoaiCot.Bien);
            })
            .OrderBy(c => c.Y).ToList();

        /// <summary>Độ dốc mặt trên kèo tại y (dz/dy), lấy phía bên phải nếu nhảy dấu ở đỉnh nóc.</summary>
        private double Doc(double y, int phia = 1) => (Mai.Zt(y + phia * 2) - Mai.Zt(y)) / (phia * 2);
        private static double CosOf(double s) => 1 / Math.Sqrt(1 + s * s);

        /// <summary>Chiều cao kèo (vuông góc trục kèo) tại y: nách vát cạnh mặt cột, ngoài nách là tiết diện kèo.</summary>
        private double HKeo(double y)
        {
            double h = KC.Keo.H;
            if (KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5)
                foreach (var c in Cots)
                {
                    double d = y >= c.Y ? y - c.Phai : c.Trai - y;
                    if (d < -1 || d > KC.NachDai) continue;
                    double t = Math.Max(0, d) / KC.NachDai;
                    h = Math.Max(h, KC.Nach.H + (KC.Keo.H - KC.Nach.H) * t);
                }
            return h;
        }
        private TietDienKc TdKeo(double y) => HKeo(y) > KC.Keo.H + 0.5 ? KC.Nach : KC.Keo;
        private double ZDuoi(double y) => Mai.Zt(y) - HKeo(y) / CosOf(Doc(y));

        /// <summary>Một mối nối trên kèo: Y trên mặt trên kèo, loại (đỉnh nóc: bản bích đứng; mối nối thường: vuông góc trục kèo).</summary>
        private sealed record MoiNoiVe(double Y, bool Noc);

        private List<MoiNoiVe> MoiNoiNhip(CotVe a, CotVe b)
        {
            var ds = Khung.MoiNoi.Where(y => y > a.Phai + 1 && y < b.Trai - 1).Select(y => new MoiNoiVe(y, Mai.Noc.Any(n => Math.Abs(n - y) < 1))).ToList();
            foreach (var n in Mai.Noc.Where(n => n > a.Phai + 1 && n < b.Trai - 1 && !ds.Any(x => Math.Abs(x.Y - n) < 1))) ds.Add(new MoiNoiVe(n, true));
            return ds.OrderBy(x => x.Y).ToList();
        }

        /// <summary>Một cấu kiện kèo gia công: từ đầu trái đến đầu phải (mặt bản bích), có mã và tiết diện.</summary>
        private sealed record DoanKeo(string Ma, double Y0, double Y1, (double U, double V)[] Bien, TietDienKc TdDau, TietDienKc TdCuoi, double Dai);

        /// <summary>Đầu kèo: hai điểm (trên, dưới) của mặt cắt cuối thanh. phia = +1 khi thanh nằm bên phải mặt cắt.</summary>
        private ((double U, double V) Tren, (double U, double V) Duoi) DauKeo(double y, bool dung, int phia, double lui)
        {
            if (dung)
            {
                double yy = y + phia * lui;
                return ((yy, Mai.Zt(yy)), (yy, ZDuoi(yy)));
            }
            double s = Doc(y, phia);
            double c = CosOf(s), sn = s * c; // e = (c, sn), n = (-sn, c)
            double u0 = y + phia * lui * c, v0 = Mai.Zt(y) + phia * lui * sn;
            double h = HKeo(y);
            return ((u0, v0), (u0 + sn * h, v0 - c * h));
        }

        private List<DoanKeo> DoanNhip(int j)
        {
            var a = Cots[j]; var b = Cots[j + 1];
            var moc = new List<(double Y, bool Dung, bool LaCot)> { (a.Phai + TBich, true, true) };
            moc.AddRange(MoiNoiNhip(a, b).Select(m => (m.Y, m.Noc, false)));
            moc.Add((b.Trai - TBich, true, true));
            var ds = new List<DoanKeo>();
            string ten = $"K-{a.Truc}-{b.Truc}";
            for (int i = 0; i + 1 < moc.Count; i++)
            {
                var (y0, d0, c0) = moc[i]; var (y1, d1, c1) = moc[i + 1];
                var trai = c0 ? DauKeo(y0, true, 1, 0) : DauKeo(y0, d0, 1, TBich);
                var phai = c1 ? DauKeo(y1, true, -1, 0) : DauKeo(y1, d1, -1, TBich);
                var duoi = new List<(double, double)> { trai.Duoi };
                foreach (var yn in Cots.SelectMany(c => new[] { c.Trai - KC.NachDai, c.Phai + KC.NachDai }).Where(yn => yn > trai.Duoi.U + 1 && yn < phai.Duoi.U - 1).OrderBy(x => x))
                    duoi.Add((yn, ZDuoi(yn)));
                duoi.Add(phai.Duoi);
                var bien = new List<(double U, double V)> { trai.Tren, phai.Tren };
                bien.AddRange(Enumerable.Reverse(duoi));
                double dai = Math.Sqrt(Math.Pow(phai.Tren.U - trai.Tren.U, 2) + Math.Pow(phai.Tren.V - trai.Tren.V, 2));
                double ym = (trai.Tren.U + phai.Tren.U) / 2;
                ds.Add(new DoanKeo($"{ten}.{i + 1}", trai.Tren.U, phai.Tren.U, bien.ToArray(), TdKeo(trai.Tren.U + 1), TdKeo(phai.Tren.U - 1), dai));
                _ = ym;
            }
            return ds;
        }

        private ChanCotKc ChanCot => KC.LoaiMong.Where(t => t.ChanCot != null).OrderByDescending(t => t.NTinhToan).Select(t => t.ChanCot!).FirstOrDefault()
            ?? new ChanCotKc { LienKet = KC.ChanCot, BanDeX = KC.CotBien.B + 150, BanDeY = KC.CotBien.H + 200, BanDeDay = 20, SoBuLong = 4, DuongKinh = 24, ChieuDaiNeo = 600, BuLong = new() { (-60, -(KC.CotBien.H / 2 + 50)), (60, -(KC.CotBien.H / 2 + 50)), (-60, KC.CotBien.H / 2 + 50), (60, KC.CotBien.H / 2 + 50) } };

        private const double Vua = 50; // vữa không co ngót dưới bản đế
        private double ZChanCot => KC.ZMatMong + Vua + ChanCot.BanDeDay;

        // ───────────────────────────── vẽ ─────────────────────────────
        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc];
            var a = Cots[_nhip]; var b = Cots[_nhip + 1];
            double u0 = a.Trai - 2600, u1 = b.Phai + 1200;
            double v1 = Math.Max(Mai.Zt(a.Y), Mai.Noc.Where(n => n > a.Y && n < b.Y).Select(n => Mai.Zt(n)).DefaultIfEmpty(Mai.Zt(b.Y)).Max()) + 900;
            var h = new Hinh { Ten = $"MẶT ĐỨNG TRIỂN KHAI KHUNG {Khung.Ten} – NHỊP {TenNhip}", TyLe = tl, U0 = u0, U1 = u1, V0 = KC.ZMatMong - 1400, V1 = v1, LeTrai = 8, LePhai = 8, LeDuoi = 30, LeTren = 4 };
            h.Ve = hh => VeNhip(hh, a, b);
            var ds = new List<Hinh> { h };
            int tb = muc <= 1 ? 10 : 15;
            // Mặt bích đầu kèo tại cột (nhìn từ phía nhịp), đỉnh nóc / mối nối kèo
            double csA = CosOf(Doc(a.Phai, 1));
            double hvA = HKeo(a.Phai + 2) / csA;
            ds.Add(HinhMatBich($"MẶT BÍCH B1 – ĐẦU KÈO TẠI CỘT {a.Truc} (CT2)", tb, KC.Nach, hvA, 0, CauTaoLienKetKc.KeoDaiDuoi,
                CauTaoLienKetKc.HangBuLong(0, -hvA, KC.Nach.Tf / csA, D, false), D, TBich, QC.MacBuLongLienKet));
            var mn = MoiNoiNhip(a, b);
            var noc = mn.FirstOrDefault(m => m.Noc);
            if (noc != null)
            {
                double cs = CosOf(Doc(noc.Y, 1)), hv = HKeo(noc.Y) / cs;
                var hang = CauTaoLienKetKc.HangBuLong(0, -hv, KC.Keo.Tf / cs, D, false).Where(v => v > -hv - CauTaoLienKetKc.KeoDaiDuoi + 20).ToList();
                ds.Add(HinhMatBich($"MẶT BÍCH B2 – ĐỈNH NÓC Y = {So(noc.Y / 1000, "0.###")} m (CT3)", tb, KC.Keo, hv, 0, CauTaoLienKetKc.KeoDaiDuoi, hang, D, TBich, QC.MacBuLongLienKet));
            }
            var mt = mn.FirstOrDefault(m => !m.Noc);
            if (mt != null)
            {
                double hk = HKeo(mt.Y);
                ds.Add(HinhMatBich($"MẶT BÍCH B3 – NỐI KÈO Y = {So(mt.Y / 1000, "0.###")} m (CT4)", tb, KC.Keo, hk, 0, 100, CauTaoLienKetKc.HangBuLong(0, -hk, KC.Keo.Tf, D, false), D, TBich, QC.MacBuLongLienKet));
            }
            return ds;
        }

        private void VeNhip(Hinh hh, CotVe a, CotVe b)
        {
            int tl = hh.TyLe;
            var doan = DoanNhip(_nhip);
            // Cột hai đầu nhịp
            foreach (var c in new[] { a, b }) VeCot(c, tl);
            // Kèo: từng cấu kiện + bản cánh
            foreach (var d in doan)
            {
                Da("KC-KEO", d.Bien);
                VeBanCanh(d);
                VeMaCauKien(d, tl);
            }
            // Liên kết cột – kèo (bản bích đứng, bu lông xuyên cánh cột)
            VeLienKetCot(a, +1);
            VeLienKetCot(b, -1);
            // Mối nối kèo, đỉnh nóc
            foreach (var m in MoiNoiNhip(a, b)) VeMoiNoi(m);
            // Sườn bụng kèo tại cuối nách
            foreach (var yn in new[] { a.Phai + KC.NachDai, b.Trai - KC.NachDai }.Where(y => KC.NachDai > 0 && y > a.Phai && y < b.Trai && KC.Nach.H > KC.Keo.H + 0.5))
                VeSuonBung(yn);
            // Xà gồ + bản mã
            var xgs = KC.XaGoMaiDs.Where(x => x.Y > a.Y && x.Y < b.Y).GroupBy(x => Math.Round(x.Y)).Select(g => g.First()).OrderBy(x => x.Y).ToList();
            foreach (var x in xgs) VeXaGo(x.Y, x.Z);
            // Kích thước theo phương dốc mái: bước xà gồ (sát kèo) và chiều dài từng cấu kiện kèo (ngoài)
            foreach (var mat in MatDocNhip(a, b))
            {
                var py = new List<double> { mat.Y0 };
                py.AddRange(xgs.Where(x => x.Y > mat.Y0 + 1 && x.Y < mat.Y1 - 1).Select(x => x.Y));
                py.Add(mat.Y1);
                KichThuocDoc(py, KC.XaGoMai.H + 6 * tl, tl);
                var pj = new List<double> { mat.Y0 };
                pj.AddRange(doan.SelectMany(d => new[] { d.Y0, d.Y1 }).Where(y => y > mat.Y0 + TBich + 1 && y < mat.Y1 - TBich - 1));
                pj.Add(mat.Y1);
                KichThuocDoc(pj.Distinct().OrderBy(y => y).ToList(), KC.XaGoMai.H + 12 * tl, tl);
            }
            // Vai cột + dầm cầu trục
            foreach (var v in Khung.Vai.Where(v => v.YRay > a.Y && v.YRay < b.Y)) VeVai(v, Math.Abs(v.YCot - a.Y) < 1 ? a : b);
            // Mặt đất
            Duong("KT-DAT", a.Trai - 2200, 0, b.Phai + 1000, 0);
            // Trục, kích thước
            double vTruc = KC.ZMatMong - 1050;
            foreach (var c in new[] { a, b }) DauTruc(c.Y + (c.Loai == Core.CauHinh.LoaiCot.Bien ? (c == Cots[0] ? -c.Td.H / 2 : c.Td.H / 2) : 0), vTruc - 2.2 * _c.DauTruc.BanKinh * tl, c.Truc, Mai.Zt(c.Y) + 400);
            var ctNgang = new List<double> { a.Trai, a.Phai, b.Trai, b.Phai };
            ctNgang.AddRange(MoiNoiNhip(a, b).Select(m => m.Y));
            if (KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5) { ctNgang.Add(a.Phai + KC.NachDai); ctNgang.Add(b.Trai - KC.NachDai); }
            KichThuoc(true, ctNgang.Distinct().OrderBy(x => x).ToList(), vTruc + 9 * tl);
            KichThuoc(true, new List<double> { TrucY(a), TrucY(b) }, vTruc + 1.5 * tl);
            // Cao độ, kích thước đứng bên trái
            double uCd = a.Trai - 1500;
            var mocs = new List<(double Z, string T)> { (KC.ZMatMong, CaoDo(KC.ZMatMong) + " MẶT MÓNG"), (0, "±0.000 NỀN"), (Mai.Zt(a.Trai), CaoDo(Mai.Zt(a.Trai)) + (_nhip == 0 ? " ĐỈNH CỘT" : "")) };
            foreach (var n in Mai.Noc.Where(n => n > a.Y && n < b.Y)) mocs.Add((Mai.Zt(n), CaoDo(Mai.Zt(n)) + " ĐỈNH KÈO"));
            foreach (var v in Khung.Vai.Where(v => v.YRay > a.Y && v.YRay < b.Y)) mocs.Add((v.ZVai, CaoDo(v.ZVai) + " VAI CỘT"));
            double vTruoc = double.MinValue;
            foreach (var (z, t) in mocs.GroupBy(x => Math.Round(x.Z / 10)).Select(g => g.First()).OrderBy(x => x.Z))
            {
                if (z - vTruoc < 3.5 * tl) continue;
                MocCaoDo(a.Trai, z, t, uCd);
                vTruoc = z;
            }
            KichThuoc(false, new List<double> { KC.ZMatMong, ZChanCot, Mai.Zt(a.Trai) }.Concat(Khung.Vai.Where(v => Math.Abs(v.YCot - a.Y) < 1).Select(v => v.ZVai)).Distinct().ToList(), a.Trai - 700);
            // Ký hiệu chi tiết (tham chiếu tờ chi tiết liên kết)
            KyHieuCT(SoChiTietKc.ChanCot, a.Y - Math.Max(ChanCot.BanDeY, a.Td.H + 100) / 2, KC.ZMatMong + Vua / 2, _toChiTiet);
            KyHieuCT(SoChiTietKc.DinhCot, a.Trai, Mai.Zt(a.Trai) - 150, _toChiTiet);
            var mnN = MoiNoiNhip(a, b);
            var noc = mnN.FirstOrDefault(m => m.Noc);
            if (noc != null) KyHieuCT(SoChiTietKc.DinhNoc, noc.Y, Mai.Zt(noc.Y) + 300, _toChiTiet);
            var mt = mnN.FirstOrDefault(m => !m.Noc);
            if (mt != null) KyHieuCT(SoChiTietKc.MoiNoi, mt.Y, ZDuoi(mt.Y), _toChiTiet);
            var xg0 = xgs.Skip(xgs.Count / 3).FirstOrDefault();
            if (xg0 != null) KyHieuCT(SoChiTietKc.XaGo, xg0.Y, xg0.Z + KC.XaGoMai.H, _toChiTiet);
            var vai = Khung.Vai.FirstOrDefault(v => v.YRay > a.Y && v.YRay < b.Y);
            if (vai != null) KyHieuCT(SoChiTietKc.VaiCot, vai.YRay, vai.ZVai, _toChiTiet);
        }

        private double TrucY(CotVe c)
        {
            var t = Luoi.TrucDocChinh.FirstOrDefault(x => x.Ten == c.Truc);
            return t?.ToaDo ?? c.Y;
        }

        /// <summary>Các mặt dốc phẳng trong nhịp (giữa mặt cột và đỉnh nóc / đáy máng).</summary>
        private List<(double Y0, double Y1)> MatDocNhip(CotVe a, CotVe b)
        {
            var moc = new List<double> { a.Phai };
            moc.AddRange(Mai.Noc.Where(n => n > a.Phai + 1 && n < b.Trai - 1));
            moc.Add(b.Trai);
            var ds = new List<(double, double)>();
            for (int i = 0; i + 1 < moc.Count; i++) ds.Add((moc[i], moc[i + 1]));
            return ds;
        }

        /// <summary>Chuỗi kích thước song song mặt trên kèo (đo theo phương dốc), cách mặt kèo một khoảng lech (mm thật).</summary>
        private void KichThuocDoc(List<double> ys, double lech, int tl)
        {
            if (ys.Count < 2) return;
            double ym = (ys[0] + ys[ys.Count - 1]) / 2;
            double s = (Mai.Zt(ys[ys.Count - 1] - 1) - Mai.Zt(ys[0] + 1)) / (ys[ys.Count - 1] - ys[0] - 2);
            double c = CosOf(s), sn = s * c, nu = -sn, nv = c;
            double goc = Math.Atan(s) * 180 / Math.PI;
            (double U, double V) Q(double y, double off) { double z = Mai.Zt(ys[0] + 1) + s * (y - ys[0] - 1); return (y + nu * off, z + nv * off); }
            var p0 = Q(ys[0], lech); var p1 = Q(ys[ys.Count - 1], lech);
            Duong("KT-KICHTHUOC", p0.U - c * 2 * tl, p0.V - sn * 2 * tl, p1.U + c * 2 * tl, p1.V + sn * 2 * tl);
            for (int i = 0; i < ys.Count; i++)
            {
                var g = Q(ys[i], 1.5 * tl); var e = Q(ys[i], lech + 1.5 * tl); var m = Q(ys[i], lech);
                Duong("KT-KICHTHUOC", g.U, g.V, e.U, e.V);
                Duong("KT-KICHTHUOC", m.U - 0.9 * tl * (c - sn), m.V - 0.9 * tl * (sn + c), m.U + 0.9 * tl * (c - sn), m.V + 0.9 * tl * (sn + c));
                if (i == 0) continue;
                double l = (ys[i] - ys[i - 1]) / c;
                var t = Q((ys[i] + ys[i - 1]) / 2, lech + 0.8 * tl);
                string nd = So(l, "0");
                if (DoDacChu.ChieuRong(nd, 1.8) * tl > (ys[i] - ys[i - 1]) / c * 0.95) t = Q((ys[i] + ys[i - 1]) / 2, lech + 3.0 * tl);
                Chu(nd, t.U, t.V, 1.8, CanLe.GiuaDuoi, goc, lop: "KT-KICHTHUOC", batBuoc: true);
            }
            _ = ym;
        }

        /// <summary>Cột chữ I nhìn trong mặt phẳng khung: bao ngoài, hai đường cánh, đỉnh theo dốc mái, bản đầu cột, bản đế, bu lông neo, sườn tại cao độ cánh kèo.</summary>
        private void VeCot(CotVe c, int tl)
        {
            var td = c.Td;
            double z0 = ZChanCot;
            double zt(double y) => Mai.Zt(y);
            // Đỉnh cột: theo mặt trên kèo tại hai mép và tim (cột giữa có thể là đáy máng)
            var dinh = new List<(double U, double V)> { (c.Trai, zt(c.Trai)), (c.Y, zt(c.Y)), (c.Phai, zt(c.Phai)) };
            var bien = new List<(double U, double V)> { (c.Trai, z0) };
            bien.AddRange(dinh);
            bien.Add((c.Phai, z0));
            Da("KC-COT", bien);
            Duong("KC-COT", c.Trai + td.Tf, z0, c.Trai + td.Tf, zt(c.Trai + td.Tf) - 12);
            Duong("KC-COT", c.Phai - td.Tf, z0, c.Phai - td.Tf, zt(c.Phai - td.Tf) - 12);
            // Bản đầu cột (cap) dày 12 theo dốc
            Da("KC-BANMA", dinh.Concat(dinh.AsEnumerable().Reverse().Select(p => (p.U, p.V - 12))), true);
            // Tên cột + tiết diện (chữ đứng giữa bụng)
            double zm = (z0 + zt(c.Y)) * 0.42;
            NhanDung($"C-{c.Truc}", td.Ten, c.Y, zm, tl);
            // Chân cột: vữa, bản đế, sườn đế, bu lông neo, cổ móng
            var cc = ChanCot;
            double w = Math.Max(cc.BanDeY, td.H + 100) / 2;
            ToChuNhat("KC-HATCH", c.Y - w, KC.ZMatMong, c.Y + w, KC.ZMatMong + Vua, MauToMau.LuoiCheo, 0.5);
            ChuNhat("KC-BANMA", c.Y - w, KC.ZMatMong, c.Y + w, KC.ZMatMong + Vua);
            ChuNhat("KC-BANMA", c.Y - w, KC.ZMatMong + Vua, c.Y + w, z0);
            if (cc.CoSuonDe)
                foreach (var s in new[] { -1, 1 })
                {
                    double ua = c.Y + s * td.H / 2, ub = c.Y + s * w;
                    Da("KC-BANMA", new[] { (ua, z0), (ub, z0), (ub, z0 + 60), (ua, z0 + 250) }, false);
                }
            var mong = KC.LoaiMong.FirstOrDefault(m => m.ChanCot == cc) ?? KC.LoaiMong.FirstOrDefault();
            double co = Math.Max(w + 100, (mong?.CoBy ?? 0) / 2);
            Da("KC-MONG", new[] { (c.Y - co, KC.ZMatMong - 700), (c.Y - co, KC.ZMatMong), (c.Y + co, KC.ZMatMong), (c.Y + co, KC.ZMatMong - 700) }, false);
            NetCatNgang(c.Y - co, c.Y + co, KC.ZMatMong - 700);
            foreach (var y in cc.BuLong.Select(p => p.Y).Distinct())
            {
                double u = c.Y + y, dd = cc.DuongKinh;
                Duong("KC-BULONG", u - dd / 2, KC.ZMatMong - 600, u - dd / 2, z0 + 2.2 * dd);
                Duong("KC-BULONG", u + dd / 2, KC.ZMatMong - 600, u + dd / 2, z0 + 2.2 * dd);
                Duong("KC-BULONG", u - dd / 2, z0 + 2.2 * dd, u + dd / 2, z0 + 2.2 * dd);
                ChuNhat("KC-BULONG", u - 1.3 * dd, z0, u + 1.3 * dd, z0 + 5);
                ChuNhat("KC-BULONG", u - 0.95 * dd, z0 + 5, u + 0.95 * dd, z0 + 5 + 0.8 * dd);
                ChuNhat("KC-BULONG", u - 0.95 * dd, z0 + 5 + 0.8 * dd, u + 0.95 * dd, z0 + 5 + 1.6 * dd);
                Duong("KT-TRUC", u, KC.ZMatMong - 650, u, z0 + 2.2 * dd + 60);
            }
            // Sườn cột tại cao độ cánh trên / dưới kèo (hai phía nếu có kèo hai bên)
            foreach (int phia in new[] { -1, 1 })
            {
                double yMat = phia > 0 ? c.Phai : c.Trai;
                bool coKeo = phia > 0 ? c != Cots[Cots.Count - 1] : c != Cots[0];
                if (!coKeo) continue;
                double s = Doc(yMat, phia), cs = CosOf(s);
                foreach (var v in new[] { zt(yMat) - KC.Nach.Tf / cs / 2 - 12, ZDuoi(yMat + phia * 2) + KC.Nach.Tf / cs / 2 })
                    SuonCot(c, v);
            }
        }

        private void SuonCot(CotVe c, double v)
        {
            ChuNhat("KC-BANMA", c.Trai + c.Td.Tf, v - 6, c.Phai - c.Td.Tf, v + 6);
        }

        /// <summary>Nét cắt lượn ngang tại v, từ u0 đến u1.</summary>
        private void NetCatNgang(double u0, double u1, double v)
        {
            double m = (u0 + u1) / 2, a = Math.Max(20, (u1 - u0) * 0.07);
            Da("KC-CHITIET", new[] { (u0 - 40, v), (m - a, v), (m - a / 2, v + a), (m + a / 2, v - a), (m + a, v), (u1 + 40, v) }, false);
        }

        /// <summary>Hai đường cánh trong của kèo (song song mặt trên / mặt dưới).</summary>
        private void VeBanCanh(DoanKeo d)
        {
            var b = d.Bien;
            var tren0 = b[0]; var tren1 = b[1];
            double tf = d.TdDau.Tf;
            double s = (tren1.V - tren0.V) / (tren1.U - tren0.U), cs = CosOf(s);
            Duong("KC-KEO", tren0.U, tren0.V - tf / cs, tren1.U, tren1.V - tf / cs);
            var duoi = b.Skip(2).Reverse().ToList();
            var dsDuoi = duoi.Select(p => (p.U, p.V + KC.Keo.Tf / cs)).ToList();
            Da("KC-KEO", dsDuoi, false);
        }

        /// <summary>Tên cấu kiện (khung chữ nhật) + tiết diện, nằm giữa bụng kèo, nghiêng theo dốc.</summary>
        private void VeMaCauKien(DoanKeo d, int tl)
        {
            var b = d.Bien;
            double um = (b[0].U + b[1].U) / 2;
            double s = (b[1].V - b[0].V) / (b[1].U - b[0].U);
            double goc = Math.Atan(s) * 180 / Math.PI;
            double vTren = b[0].V + s * (um - b[0].U);
            double h = HKeo(um) / CosOf(s);
            double vm = vTren - h / 2;
            string td = d.TdDau.Ten == d.TdCuoi.Ten ? d.TdDau.Ten : $"{d.TdDau.Ten} → {d.TdCuoi.Ten}";
            NhanNghieng(d.Ma, td, um, vm, goc, tl, h);
        }

        private void NhanDung(string ma, string td, double u, double v, int tl)
        {
            double co = 2.5, w = DoDacChu.ChieuRong(ma, co, dam: true) + 1.6;
            // chữ quay 90°: chiều dài chữ theo phương đứng
            double hw = w / 2 * tl, hh = (co + 1.6) / 2 * tl;
            ChuNhat("KC-CHU", u - hh, v - hw, u + hh, v + hw);
            Chu(ma, u, v, co, CanLe.Giua, 90, kieu: "NX_TIEUDE");
            Chu(td, u, v + hw + 1.5 * tl + DoDacChu.ChieuRong(td, 1.8) / 2 * tl, 1.8, CanLe.Giua, 90);
        }

        private void NhanNghieng(string ma, string td, double u, double v, double goc, int tl, double hBung)
        {
            double co = 2.5;
            double w = DoDacChu.ChieuRong(ma, co, dam: true) + 1.6, hh = co + 1.4;
            double r = goc * Math.PI / 180, cu = Math.Cos(r), cv = Math.Sin(r);
            bool haiDong = hBung / tl > 9.5;
            double dv = haiDong ? 1.6 * tl : 0;
            double uc = u - cv * dv, vc = v + cu * dv; // tâm khung mã (lệch lên trên theo pháp tuyến)
            (double, double) P(double a, double b) => (uc + cu * a * tl - cv * b * tl, vc + cv * a * tl + cu * b * tl);
            Da("KC-CHU", new[] { P(-w / 2, -hh / 2), P(w / 2, -hh / 2), P(w / 2, hh / 2), P(-w / 2, hh / 2) });
            Chu(ma, uc, vc, co, CanLe.Giua, goc, kieu: "NX_TIEUDE");
            if (haiDong) Chu(td, u + cv * 1.8 * tl, v - cu * 1.8 * tl, 1.8, CanLe.Giua, goc);
            else Chu(td, uc + cu * (w / 2 + 2) * tl, vc + cv * (w / 2 + 2) * tl, 1.8, CanLe.TraiGiua, goc);
        }

        /// <summary>Bu lông nhìn cạnh: thân dài l theo phương (cu, cv), tâm tại (u, v), đai ốc + long đen hai đầu, đường tim.</summary>
        private void BuLong(double u, double v, double cu, double cv, double kep, double d)
        {
            double nu = -cv, nv = cu;
            (double, double) P(double a, double b) => (u + cu * a + nu * b, v + cv * a + nv * b);
            double l = kep / 2;
            Da("KC-BULONG", new[] { P(-l - 0.8 * d, -d / 2), P(l + 0.8 * d + 0.4 * d, -d / 2), P(l + 0.8 * d + 0.4 * d, d / 2), P(-l - 0.8 * d, d / 2) });
            foreach (int g in new[] { -1, 1 })
            {
                double a0 = g * l, a1 = g * (l + 0.8 * d);
                Da("KC-BULONG", new[] { P(a0, -0.95 * d), P(a1, -0.95 * d), P(a1, 0.95 * d), P(a0, 0.95 * d) });
            }
            Duong("KT-TRUC", P(-l - 1.6 * d, 0).Item1, P(-l - 1.6 * d, 0).Item2, P(l + 1.8 * d, 0).Item1, P(l + 1.8 * d, 0).Item2);
        }

        /// <summary>Liên kết cột – kèo: bản bích đứng sát mặt cột, kéo dài dưới cánh dưới kèo, bu lông xuyên cánh cột.</summary>
        private void VeLienKetCot(CotVe c, int phia)
        {
            double yMat = phia > 0 ? c.Phai : c.Trai;
            double yB = yMat + phia * TBich;
            double vTop = Mai.Zt(yMat), vBot = ZDuoi(yMat + phia * 2) - CauTaoLienKetKc.KeoDaiDuoi;
            Da("KC-BANMA", new[] { (yMat, vTop), (yB, Mai.Zt(yB)), (yB, vBot), (yMat, vBot) });
            double s = Doc(yMat, phia), cs = CosOf(s);
            var hang = CauTaoLienKetKc.HangBuLong(vTop, ZDuoi(yMat + phia * 2), KC.Nach.Tf / cs, D, false);
            double kep = TBich + c.Td.Tf;
            double um = yMat + phia * (TBich - kep / 2) ;
            foreach (var v in hang) BuLong(um - phia * 0, v, 1, 0, kep, D);
            // Hàn bản bích – kèo
            KyHieuHan(yB + phia * 8, vTop - 60, phia);
        }

        /// <summary>Mối nối kèo (hai bản bích, bu lông song song trục kèo) hoặc đỉnh nóc (bản bích đứng).</summary>
        private void VeMoiNoi(MoiNoiVe m)
        {
            if (m.Noc)
            {
                double vt = Mai.Zt(m.Y), h = HKeo(m.Y) / CosOf(Doc(m.Y, 1));
                double vb = vt - h - CauTaoLienKetKc.KeoDaiDuoi;
                foreach (int g in new[] { -1, 1 })
                    Da("KC-BANMA", new[] { (m.Y, vt), (m.Y + g * TBich, Mai.Zt(m.Y + g * TBich)), (m.Y + g * TBich, vb), (m.Y, vb) });
                double cs = CosOf(Doc(m.Y, 1));
                foreach (var v in CauTaoLienKetKc.HangBuLong(vt, vt - h, KC.Keo.Tf / cs, D, false).Where(v => v > vb + 20))
                    BuLong(m.Y, v, 1, 0, 2 * TBich, D);
                return;
            }
            double s = Doc(m.Y, 1), c = CosOf(s), sn = s * c;
            double hk = HKeo(m.Y);
            // Bản bích dài hk + 100 (thò 50 mỗi phía), vuông góc trục kèo
            double u0 = m.Y, v0 = Mai.Zt(m.Y);
            (double, double) P(double a, double b) => (u0 + c * a + sn * b, v0 + sn * a - c * b); // a dọc trục, b xuống theo pháp tuyến
            foreach (int g in new[] { -1, 1 })
                Da("KC-BANMA", new[] { P(0, 0), P(g * TBich, 0), P(g * TBich, hk + 100), P(0, hk + 100) });
            var hang = CauTaoLienKetKc.HangBuLong(0, -hk, KC.Keo.Tf, D, false);
            foreach (var v in hang)
            {
                var (pu, pv) = P(0, -v);
                BuLong(pu, pv, c, sn, 2 * TBich, D);
            }
        }

        /// <summary>Sườn bụng kèo (cặp sườn hai phía bụng, vẽ một nét đôi vuông góc trục kèo) tại y.</summary>
        private void VeSuonBung(double y)
        {
            double s = Doc(y, 1), c = CosOf(s), sn = s * c;
            double h = HKeo(y), tf = KC.Keo.Tf;
            double u0 = y, v0 = Mai.Zt(y);
            (double, double) P(double a, double b) => (u0 + c * a + sn * b, v0 + sn * a - c * b);
            Da("KC-BANMA", new[] { P(-5, tf), P(5, tf), P(5, h - tf), P(-5, h - tf) });
        }

        /// <summary>Xà gồ C cắt ngang trên kèo (bụng vuông góc mặt mái), bản mã hàn cánh kèo, 2 bu lông M12 xuyên bụng xà gồ.</summary>
        private void VeXaGo(double y, double z)
        {
            var x = KC.XaGoMai;
            double s = Doc(y, 1), c = CosOf(s), sn = s * c;
            // hướng dốc xuống: mở cánh C về phía thấp
            int g = s > 0 ? -1 : 1;
            double hx = x.H, bx = x.B, t = Math.Max(x.Tw, 2), lip = Math.Min(20, 0.25 * hx);
            (double, double) P(double a, double b) => (y + c * a - sn * b, z + sn * a + c * b); // a dọc mặt mái, b vuông góc lên trên
            var ngoai = new[] { P(g * bx, lip), P(g * bx, 0), P(0, 0), P(0, hx), P(g * bx, hx), P(g * bx, hx - lip) };
            Da("KC-XAGO", ngoai, false);
            Da("KC-XAGO", new[] { P(g * (bx - t), lip), P(g * (bx - t), t), P(g * t, t), P(g * t, hx - t), P(g * (bx - t), hx - t), P(g * (bx - t), hx - lip) }, false);
            Duong("KC-XAGO", P(g * bx, lip).Item1, P(g * bx, lip).Item2, P(g * (bx - t), lip).Item1, P(g * (bx - t), lip).Item2);
            Duong("KC-XAGO", P(g * bx, hx - lip).Item1, P(g * bx, hx - lip).Item2, P(g * (bx - t), hx - lip).Item1, P(g * (bx - t), hx - lip).Item2);
            // Bản mã dày 6 phía đối diện, cao hx - 30
            double tm = 6, hm = hx - 30;
            Da("KC-BANMA", new[] { P(0, 0), P(-g * tm, 0), P(-g * tm, hm), P(0, hm) });
            foreach (var b in new[] { hm * 0.3, hm * 0.75 })
            {
                var (pu, pv) = P(-g * tm / 2 + g * t / 2, b);
                BuLong(pu, pv, c, sn, tm + t, 12);
            }
        }

        /// <summary>Vai cột thép (công xôn vát), sườn cột tại cánh vai, dầm cầu trục cắt ngang + ray + bu lông dầm – vai.</summary>
        private void VeVai(VaiCotKc v, CotVe c)
        {
            int g = Math.Sign(v.YRay - v.YCot);
            double mat = g > 0 ? c.Phai : c.Trai, dau = mat + g * v.ConSon;
            double z = v.ZVai;
            Da("KC-BANMA", new[] { (mat, z), (dau, z), (dau, z - v.ChieuCao * 0.5), (mat, z - v.ChieuCao) });
            Duong("KC-BANMA", mat, z - 12, dau, z - 12);
            Duong("KC-BANMA", dau - g * 12, z - 12, dau - g * 12, z - v.ChieuCao * 0.5 + 6);
            SuonCot(c, z - 6);
            SuonCot(c, z - v.ChieuCao + 6);
            var d = KC.DamCauTruc;
            if (d == null) return;
            double u0 = v.YRay;
            Da("KC-DAMCT", new[]
            {
                (u0 - d.B / 2, z), (u0 + d.B / 2, z), (u0 + d.B / 2, z + d.Tf), (u0 + d.Tw / 2, z + d.Tf), (u0 + d.Tw / 2, z + d.H - d.Tf), (u0 + d.B / 2, z + d.H - d.Tf),
                (u0 + d.B / 2, z + d.H), (u0 - d.B / 2, z + d.H), (u0 - d.B / 2, z + d.H - d.Tf), (u0 - d.Tw / 2, z + d.H - d.Tf), (u0 - d.Tw / 2, z + d.Tf), (u0 - d.B / 2, z + d.Tf),
            });
            double hr = _m.QuyTacKienTruc.CauTruc.ChieuCaoRay, rb = KC.Ray?.B ?? 100;
            Da("KC-DAMCT", new[] { (u0 - rb / 2, z + d.H), (u0 + rb / 2, z + d.H), (u0 + rb / 4, z + d.H + hr * 0.3), (u0 + rb / 6, z + d.H + hr * 0.7), (u0 + rb / 3, z + d.H + hr * 0.75), (u0 + rb / 3, z + d.H + hr), (u0 - rb / 3, z + d.H + hr), (u0 - rb / 3, z + d.H + hr * 0.75), (u0 - rb / 6, z + d.H + hr * 0.7), (u0 - rb / 4, z + d.H + hr * 0.3) });
            foreach (int s in new[] { -1, 1 })
            {
                BuLong(u0 + s * (d.B / 2 - 35), z - 6, 0, 1, d.Tf + 12, 20);
                BuLong(u0 + s * (rb / 2 + 35), z + d.H - d.Tf / 2 + 7, 0, 1, d.Tf + 14, 16);
                ChuNhat("KC-BANMA", u0 + s * rb / 2, z + d.H, u0 + s * (rb / 2 + 60), z + d.H + 14);
            }
            Duong("KT-TRUC", u0, z - v.ChieuCao * 0.5 - 100, u0, z + d.H + hr + 150);
            Chu($"DCT {d.Ten}", u0 + g * (d.B / 2 + 80), z + d.H * 0.5, 1.8, g > 0 ? CanLe.TraiGiua : CanLe.PhaiGiua);
        }

        /// <summary>Ký hiệu hàn góc (tam giác nhỏ trên đường dẫn ngắn).</summary>
        private void KyHieuHan(double u, double v, int phia)
        {
            double k = 1.2 * _h.TyLe;
            Da("KC-HAN", new[] { (u, v), (u + phia * k, v), (u, v + k) });
        }

        // ───────────────────────────── bảng ─────────────────────────────
        protected override List<BangChuanBi> ChuanBiBang()
        {
            var a = Cots[_nhip]; var b = Cots[_nhip + 1];
            int sl = SoKhung;
            var doan = DoanNhip(_nhip);
            var hang = new List<string[]> { new[] { "KÝ HIỆU", "TIẾT DIỆN", "DÀI (mm)", "SL", "KG/CK" } };
            var cotCuaTo = new List<CotVe> { a };
            if (_nhip + 1 == Cots.Count - 1) cotCuaTo.Add(b);
            foreach (var c in cotCuaTo)
            {
                double l = Mai.Zt(c.Y) - ZChanCot;
                hang.Add(new[] { $"C-{c.Truc}", c.Td.Ten, So(l, "0"), sl.ToString(), So(c.Td.KgM * l / 1000, "0") });
            }
            foreach (var d in doan)
            {
                double kg = (d.TdDau.KgM + d.TdCuoi.KgM) / 2 * d.Dai / 1000;
                string td = d.TdDau.Ten == d.TdCuoi.Ten ? d.TdDau.Ten : $"{d.TdDau.Ten}→{d.TdCuoi.Ten.Split('x')[0].TrimStart('I')}";
                hang.Add(new[] { d.Ma, td, So(d.Dai, "0"), sl.ToString(), So(kg, "0") });
            }
            var ds = new List<BangChuanBi> { Bang($"BẢNG CẤU KIỆN KHUNG {Khung.Ten} – NHỊP {TenNhip}", new double[] { 28, 66, 24, 14, 53 }, new[] { true, true, true, true, true }, hang, hHang: 6) };

            // Bảng bu lông theo liên kết của nhịp
            var bl = new List<string[]> { new[] { "LIÊN KẾT", "BU LÔNG", "SL/KHUNG", "GHI CHÚ" } };
            double cs = CosOf(Doc(a.Phai, 1));
            int nCot = 2 * CauTaoLienKetKc.HangBuLong(0, -HKeo(a.Phai + 2) / cs, KC.Nach.Tf / cs, D, false).Count;
            string blCot = CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(TBich + a.Td.Tf, D));
            string blNoi = CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(2 * TBich, D));
            bl.Add(new[] { $"Cột {a.Truc} – kèo (CT2)", blCot, nCot.ToString(), QC.MacBuLongLienKet });
            bl.Add(new[] { $"Cột {b.Truc} – kèo (CT2)", CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(TBich + b.Td.Tf, D)), nCot.ToString(), QC.MacBuLongLienKet });
            foreach (var m in MoiNoiNhip(a, b))
            {
                double hk = HKeo(m.Y);
                int n = m.Noc
                    ? 2 * CauTaoLienKetKc.HangBuLong(0, -hk / CosOf(Doc(m.Y, 1)), KC.Keo.Tf, D, false).Count
                    : 2 * CauTaoLienKetKc.HangBuLong(0, -hk, KC.Keo.Tf, D, false).Count;
                bl.Add(new[] { m.Noc ? $"Đỉnh nóc Y={So(m.Y / 1000, "0.###")} m (CT3)" : $"Nối kèo Y={So(m.Y / 1000, "0.###")} m (CT4)", blNoi, n.ToString(), QC.MacBuLongLienKet });
            }
            int nXg = KC.XaGoMaiDs.Where(x => x.Y > a.Y && x.Y < b.Y).GroupBy(x => Math.Round(x.Y)).Count();
            bl.Add(new[] { "Xà gồ – bản mã (CT5)", "M12x35", (2 * nXg).ToString(), "cấp bền 4.6" });
            var cc = ChanCot;
            int nNeo = cotCuaTo.Count * cc.SoBuLong;
            bl.Add(new[] { "Chân cột – móng (CT1)", $"M{cc.DuongKinh:0} L={cc.ChieuDaiNeo:0}", nNeo.ToString(), QC.MacBuLong });
            if (Khung.Vai.Any(v => v.YRay > a.Y && v.YRay < b.Y)) bl.Add(new[] { "Dầm cầu trục – vai (CT6)", "M20x60", (4 * Khung.Vai.Count(v => v.YRay > a.Y && v.YRay < b.Y)).ToString(), "lỗ ô van" });
            ds.Add(Bang($"BẢNG BU LÔNG – NHỊP {TenNhip} (1 KHUNG)", new double[] { 62, 34, 22, 67 }, new[] { false, true, true, false }, bl, hHang: 6));
            ds.Add(BangGhiChu(new[]
            {
                $"Áp dụng cho {sl} khung điển hình {(sl > 1 ? "(" + string.Join(", ", KC.KhungNgang.Where(k => !k.DauHoi).Select(k => k.Ten).Take(3)) + (sl > 3 ? "…" : "") + ")" : Khung.Ten)}; khung đầu hồi xem tờ sơ đồ khung ngang.",
                $"Ký hiệu cấu kiện: C-<trục> cột; K-<trục>-<trục>.n đoạn kèo thứ n kể từ trái. Tiết diện I: h x b x tw x tf (mm), nách ghi h đầu → h cuối.",
                $"Bản bích dày {TBich:0}, rộng b + 40; bu lông liên kết {QC.MacBuLongLienKet}, lỗ Φ{D + 2:0}; xiết đủ lực theo quy định nhà sản xuất. Sườn cột PL12 tại cao độ cánh kèo.",
                $"Xà gồ {KC.XaGoMai.Ten} gác trên bản mã PL6 hàn cánh kèo, 2 bu lông M12 mỗi đầu; khoảng cách xà gồ ≤ {KC.KhoangCachXaGoMai:0}.",
                $"Vòng tròn số: chi tiết liên kết phóng to, xem tờ {_toChiTiet}. Chiều dài cấu kiện đo theo mặt trên kèo; khối lượng chưa gồm bản mã, bu lông.",
            }));
            return ds;
        }
    }
}
