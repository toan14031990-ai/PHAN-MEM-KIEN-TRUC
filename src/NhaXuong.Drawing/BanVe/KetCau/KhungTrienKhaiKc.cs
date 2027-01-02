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
    /// sườn bụng kèo, xà gồ cắt ngang + bản mã + 2 bu lông, chân cột (bản đế, vữa, bu lông neo), vai cột + dầm cầu trục;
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
        private static readonly int[] Muc = { 40, 50, 60, 75, 100, 125, 150 };
        protected override int SoMuc => Muc.Length;

        private QuyTacChanCot QC => _m.QuyTacKetCau.ChanCot;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        private double D => QC.DuongKinhBuLongLienKet;
        private double TBich => QC.DayBanBichKeo;
        private KhungNgangKc Khung => KC.KhungDienHinh;
        private string TenNhip => $"{Cots[_nhip].Truc}-{Cots[_nhip + 1].Truc}";
        private int SoKhung => Math.Max(1, KC.KhungNgang.Count(k => !k.DauHoi));

        // ───────────────────────────── hình học khung (dùng chung HinhHocKhungKc) ─────────────────────────────
        private HinhHocKhungKc? _hhk;
        private HinhHocKhungKc HH => _hhk ??= new HinhHocKhungKc(_m);
        private List<HinhHocKhungKc.CotVe> Cots => HH.Cots;
        private double Doc(double y, int phia = 1) => HH.Doc(y, phia);
        private static double CosOf(double s) => HinhHocKhungKc.CosOf(s);
        private double HKeo(double y) => HH.HKeo(y);
        private double ZDuoi(double y) => HH.ZDuoi(y);
        private List<HinhHocKhungKc.MoiNoiVe> MoiNoiNhip(HinhHocKhungKc.CotVe a, HinhHocKhungKc.CotVe b) => HH.MoiNoiNhip(a, b);
        private List<HinhHocKhungKc.DoanKeo> DoanNhip(int j) => HH.DoanNhip(j);
        private List<(double Y0, double Y1)> MatDocNhip(HinhHocKhungKc.CotVe a, HinhHocKhungKc.CotVe b) => HH.MatDocNhip(a, b);
        private ChanCotKc ChanCot => HH.ChanCot;
        private const double Vua = HinhHocKhungKc.Vua;
        /// <summary>Đường kích thước trục nằm dưới đoạn cổ móng vẽ kèm bu lông neo dài nhất.</summary>
        private double VTruc => KC.ZMatMong - Math.Max(1050, HH.Cots.Max(c => HH.ChanCotCua(c.TdChan).ChieuDaiNeo) + 750);
        private double ZChanCot => HH.ZChanCot;

        // ───────────────────────────── vẽ ─────────────────────────────
        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc];
            var a = Cots[_nhip]; var b = Cots[_nhip + 1];
            double u0 = a.Trai - 2600, u1 = b.Phai + 1200;
            double v1 = Math.Max(Mai.Zt(a.Y), Mai.Noc.Where(n => n > a.Y && n < b.Y).Select(n => Mai.Zt(n)).DefaultIfEmpty(Mai.Zt(b.Y)).Max()) + 900;
            // Nhãn "+16.000 SÀN TẦNG 4" dài, phải chừa đủ lề trái (chữ kết thúc cách mép cột 1500 mm).
            double leNhan = HH.DamSanNhip(_nhip).Any() ? Math.Max(8, 36 - 1100.0 / tl) : 8;
            // Hai chuỗi kích thước trên mái cách kèo theo mm giấy (12 + chữ của đoạn ngắn), tỷ lệ càng nhỏ càng vượt quá phần chừa 900 mm.
            double leTren = Math.Max(4, 17.5 + (KC.XaGoMai.H - 900) / tl);
            var h = new Hinh { Ten = $"MẶT ĐỨNG TRIỂN KHAI KHUNG {Khung.Ten} – NHỊP {TenNhip}", TyLe = tl, U0 = u0, U1 = u1, V0 = VTruc - 350, V1 = v1, LeTrai = leNhan, LePhai = 8, LeDuoi = 30, LeTren = leTren, ChoThat = KhungTai(Khung.X) };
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
            var dam0 = HH.DamSanNhip(_nhip).FirstOrDefault();
            if (dam0 != null)
            {
                var lk = HH.LienKetDamSan(dam0);
                ds.Add(HinhMatBich($"MẶT BÍCH B4 – DẦM SÀN {dam0.Td.Ten} TẠI CỘT", tb, dam0.Td, dam0.Td.H, lk.ZTren - dam0.ZTren, CauTaoLienKetKc.KeoDaiDuoi, lk.Hang.Select(z => z - dam0.ZTren).ToList(), D, TBich, QC.MacBuLongLienKet));
                if (HH.MoiNoiDam(dam0).Count > 0)
                    ds.Add(HinhMatBich("MẶT BÍCH B5 – NỐI DẦM SÀN", tb, dam0.Td, dam0.Td.H, 0, CauTaoLienKetKc.KeoDaiDuoi, HH.LienKetNoiDam(dam0), D, TBich, QC.MacBuLongLienKet));
            }
            return ds;
        }

        private void VeNhip(Hinh hh, HinhHocKhungKc.CotVe a, HinhHocKhungKc.CotVe b)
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
            // Dầm sàn tầng + liên kết dầm – cột (xưởng nhiều tầng)
            foreach (var dam in HH.DamSanNhip(_nhip)) VeDamSan(dam, tl);
            // Mặt đất
            Duong("KT-DAT", a.Trai - 2200, 0, b.Phai + 1000, 0);
            // Trục, kích thước
            double vTruc = VTruc;
            foreach (var c in new[] { a, b }) DauTruc(c.Y + (c.Loai == Core.CauHinh.LoaiCot.Bien ? (c == Cots[0] ? -c.Td.H / 2 : c.Td.H / 2) : 0), vTruc - 2.2 * _c.DauTruc.BanKinh * tl, c.Truc, Mai.Zt(c.Y) + 400);
            var ba = HH.BienCot(a); var bb = HH.BienCot(b);
            var ctNgang = new List<double> { ba.Trai(ba.Z0), ba.Phai(ba.Z0), bb.Trai(bb.Z0), bb.Phai(bb.Z0) };
            ctNgang.AddRange(MoiNoiNhip(a, b).Select(m => m.Y));
            if (KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5) { ctNgang.Add(a.Phai + KC.NachDai); ctNgang.Add(b.Trai - KC.NachDai); }
            KichThuoc(true, ctNgang.Distinct().OrderBy(x => x).ToList(), vTruc + 9 * tl);
            KichThuoc(true, new List<double> { TrucY(a), TrucY(b) }, vTruc + 1.5 * tl);
            // Cao độ, kích thước đứng bên trái
            double uCd = a.Trai - 1500;
            var mocs = new List<(double Z, string T)> { (KC.ZMatMong, CaoDo(KC.ZMatMong) + " MẶT MÓNG"), (0, "±0.000 NỀN"), (Mai.Zt(a.Trai), CaoDo(Mai.Zt(a.Trai)) + (_nhip == 0 ? " ĐỈNH CỘT" : "")) };
            foreach (var n in Mai.Noc.Where(n => n > a.Y && n < b.Y)) mocs.Add((Mai.Zt(n), CaoDo(Mai.Zt(n)) + " ĐỈNH KÈO"));
            foreach (var v in Khung.Vai.Where(v => v.YRay > a.Y && v.YRay < b.Y)) mocs.Add((v.ZVai, CaoDo(v.ZVai) + " VAI CỘT"));
            foreach (var t in HH.DamSanNhip(_nhip).GroupBy(d => d.Tang)) mocs.Add((t.First().ZTren + KC.SanXuongDay, CaoDo(t.First().ZTren + KC.SanXuongDay) + $" SÀN TẦNG {t.Key}"));
            double vTruoc = double.MinValue;
            foreach (var (z, t) in mocs.GroupBy(x => Math.Round(x.Z / 10)).Select(g => g.First()).OrderBy(x => x.Z))
            {
                if (z - vTruoc < 4 * tl) continue;
                MocCaoDo(a.Trai, z, t, uCd);
                vTruoc = z;
            }
            KichThuoc(false, new List<double> { KC.ZMatMong, HH.ZChanCotCua(a.TdChan), Mai.Zt(a.Trai) }.Concat(Khung.Vai.Where(v => Math.Abs(v.YCot - a.Y) < 1).Select(v => v.ZVai))
                .Concat(HH.DamSanNhip(_nhip).Select(d => d.ZTren + KC.SanXuongDay)).Select(z => Math.Round(z)).Distinct().ToList(), a.Trai - 700);
            // Ký hiệu chi tiết (tham chiếu tờ chi tiết liên kết)
            KyHieuCT(SoChiTietKc.ChanCot, a.YChan - Math.Max(HH.ChanCotCua(a.TdChan).BanDeY, a.TdChan.H + 100) / 2, KC.ZMatMong + Vua / 2, _toChiTiet);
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

        private double TrucY(HinhHocKhungKc.CotVe c)
        {
            var t = Luoi.TrucDocChinh.FirstOrDefault(x => x.Ten == c.Truc);
            return t?.ToaDo ?? c.Y;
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
        private void VeCot(HinhHocKhungKc.CotVe c, int tl)
        {
            var td = c.Td; var bc = HH.BienCot(c);
            double z0 = bc.Z0;
            double zt(double y) => Mai.Zt(y);
            // Đỉnh cột: theo mặt trên kèo tại hai mép và tim (cột giữa có thể là đáy máng)
            var dinh = new List<(double U, double V)> { (c.Trai, zt(c.Trai)), (c.Y, zt(c.Y)), (c.Phai, zt(c.Phai)) };
            var bien = bc.Mep(-1, zt(c.Trai));
            bien.Add((c.Y, zt(c.Y)));
            bien.AddRange(Enumerable.Reverse(bc.Mep(1, zt(c.Phai))));
            Da("KC-COT", bien);
            Da("KC-COT", bc.Mep(-1, zt(c.Trai + td.Tf) - 12, td.Tf), false);
            Da("KC-COT", bc.Mep(1, zt(c.Phai - td.Tf) - 12, td.Tf), false);
            // Bản đầu cột (cap) dày 12 theo dốc
            Da("KC-BANMA", dinh.Concat(dinh.AsEnumerable().Reverse().Select(p => (p.U, p.V - 12))), true);
            // Tên cột + tiết diện (chữ đứng giữa bụng)
            double zm = (z0 + zt(c.Y)) * 0.42;
            // Chỉ vát tầng trên cùng: đặt chữ giữa đoạn từ nền tới đáy dầm sàn đầu tiên, khỏi đè chỗ giật cấp.
            if (c.GiatCap && KC.SanXuong.Count > 0) zm = (z0 + KC.SanXuong.Min(s => s.Z) - KC.SanXuongDay - KC.DamChinhSan.H) / 2;
            NhanDung($"C-{c.Truc}", c.Ten, bc.Tim(zm), zm, tl);
            // Chân cột: vữa, bản đế, sườn đế, bu lông neo, cổ móng
            var cc = HH.ChanCotCua(c.TdChan); double yc = c.YChan;
            double w = cc.BanDeH / 2;
            VuaCat(yc - w, KC.ZMatMong, yc + w, KC.ZMatMong + Vua);
            VeChanCot(yc, cc, c.TdChan, false, false);
            var mong = KC.LoaiMong.FirstOrDefault(m => m.ChanCot == cc) ?? KC.LoaiMong.FirstOrDefault();
            double sau = cc.ChieuDaiNeo + 150, co = Math.Max(w + 100, (mong?.CoBy ?? 0) / 2);
            Da("KC-MONG", new[] { (yc - co, KC.ZMatMong - sau), (yc - co, KC.ZMatMong), (yc + co, KC.ZMatMong), (yc + co, KC.ZMatMong - sau) }, false);
            NetCatNgang(yc - co, yc + co, KC.ZMatMong - sau);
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
            foreach (var z in HH.SuonDamSanZ(c)) SuonCot(c, z);
        }



        /// <summary>Nét cắt lượn ngang tại v, từ u0 đến u1.</summary>
        private void NetCatNgang(double u0, double u1, double v)
        {
            double m = (u0 + u1) / 2, a = Math.Max(20, (u1 - u0) * 0.07);
            Da("KC-CHITIET", new[] { (u0 - 40, v), (m - a, v), (m - a / 2, v + a), (m + a / 2, v - a), (m + a, v), (u1 + 40, v) }, false);
        }

        /// <summary>Hai đường cánh trong của kèo (song song mặt trên / mặt dưới).</summary>
        private void VeBanCanh(HinhHocKhungKc.DoanKeo d)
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
        private void VeMaCauKien(HinhHocKhungKc.DoanKeo d, int tl)
        {
            var b = d.Bien;
            double um = (b[0].U + b[1].U) / 2;
            double s = (b[1].V - b[0].V) / (b[1].U - b[0].U);
            double goc = Math.Atan(s) * 180 / Math.PI;
            double vTren = Mai.Zt(um);
            double h = vTren - HH.ZDuoi(um); // chiều cao thật tại vị trí ghi (kể cả đoạn nách vát)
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
            Chu(td, u, v + hw + 2.5 * tl + DoDacChu.ChieuRong(td, 1.8) / 2 * tl, 1.8, CanLe.Giua, 90);
        }















        /// <summary>Vai cột thép (công xôn vát), sườn cột tại cánh vai, dầm cầu trục cắt ngang + ray + bu lông dầm – vai.</summary>
        private void VeVai(VaiCotKc v, HinhHocKhungKc.CotVe c)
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
                VeBuLongCanh(u0 + s * (d.B / 2 - 35), z - 6, 0, 1, d.Tf + 12, 20);
                VeBuLongCanh(u0 + s * (rb / 2 + 35), z + d.H - d.Tf / 2 + 7, 0, 1, d.Tf + 14, 16);
                ChuNhat("KC-BANMA", u0 + s * rb / 2, z + d.H, u0 + s * (rb / 2 + 60), z + d.H + 14);
            }
            Duong("KT-TRUC", u0, z - v.ChieuCao * 0.5 - 100, u0, z + d.H + hr + 150);
            Chu($"DCT {d.Ten}", u0 + g * (d.B / 2 + 80), z + d.H * 0.5, 1.8, g > 0 ? CanLe.TraiGiua : CanLe.PhaiGiua);
        }



        // ───────────────────────────── bảng ─────────────────────────────
        protected override List<BangChuanBi> ChuanBiBang()
        {
            var a = Cots[_nhip]; var b = Cots[_nhip + 1];
            int sl = SoKhung;
            var doan = DoanNhip(_nhip);
            var hang = new List<string[]> { new[] { "KÝ HIỆU", "TIẾT DIỆN", "DÀI (mm)", "SL", "KG/CK" } };
            var cotCuaTo = new List<HinhHocKhungKc.CotVe> { a };
            if (_nhip + 1 == Cots.Count - 1) cotCuaTo.Add(b);
            foreach (var c in cotCuaTo)
            {
                double l = Mai.Zt(c.Y) - HH.ZChanCotCua(c.TdChan);
                hang.Add(new[] { $"C-{c.Truc}", c.Ten, So(l, "0"), sl.ToString(), So((c.Kc?.KgM ?? c.Td.KgM) * l / 1000, "0") });
            }
            foreach (var d in doan)
            {
                double kg = (d.TdDau.KgM + d.TdCuoi.KgM) / 2 * d.Dai / 1000;
                string td = d.TdDau.Ten == d.TdCuoi.Ten ? d.TdDau.Ten : $"{d.TdDau.Ten}→{d.TdCuoi.Ten.Split('x')[0].TrimStart('I')}";
                hang.Add(new[] { d.Ma, td, So(d.Dai, "0"), sl.ToString(), So(kg, "0") });
            }
            foreach (var dam in HH.DamSanNhip(_nhip))
                foreach (var dd in HH.DoanDam(dam))
                    hang.Add(new[] { dd.Ma, dam.Td.Ten, So(dd.Dai, "0"), sl.ToString(), So(dam.Td.KgM * dd.Dai / 1000, "0") });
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
            foreach (var g in cotCuaTo.GroupBy(c => { var cc = HH.ChanCotCua(c.TdChan); return $"M{cc.DuongKinh:0} L={cc.DaiThanhNeo:0}"; }))
                bl.Add(new[] { "Chân cột – móng (CT1)", g.Key, g.Sum(c => HH.ChanCotCua(c.TdChan).SoBuLong).ToString(), QC.MacBuLong });
            if (Khung.Vai.Any(v => v.YRay > a.Y && v.YRay < b.Y)) bl.Add(new[] { "Dầm cầu trục – vai (CT6)", "M20x60", (4 * Khung.Vai.Count(v => v.YRay > a.Y && v.YRay < b.Y)).ToString(), "lỗ ô van" });
            foreach (var t in HH.DamSanNhip(_nhip).GroupBy(d => d.Tang))
            {
                int n = t.Sum(d => 2 * 2 * HH.LienKetDamSan(d).Hang.Count), nn = t.Sum(d => HH.MoiNoiDam(d).Count * 2 * HH.LienKetNoiDam(d).Count);
                bl.Add(new[] { $"Dầm sàn tầng {t.Key} – cột (B4)", CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(TBich + a.Td.Tf, D)), n.ToString(), QC.MacBuLongLienKet });
                if (nn > 0) bl.Add(new[] { $"Nối dầm sàn tầng {t.Key} (B5)", blNoi, nn.ToString(), QC.MacBuLongLienKet });
            }
            ds.Add(Bang($"BẢNG BU LÔNG – NHỊP {TenNhip} (1 KHUNG)", new double[] { 62, 34, 22, 67 }, new[] { false, true, true, false }, bl, hHang: 6));
            ds.Add(BangGhiChu(new[]
            {
                $"Áp dụng cho {sl} khung điển hình {(sl > 1 ? "(" + string.Join(", ", KC.KhungNgang.Where(k => !k.DauHoi).Select(k => k.Ten).Take(3)) + (sl > 3 ? "…" : "") + ")" : Khung.Ten)}; khung đầu hồi xem tờ sơ đồ khung ngang.",
                $"Ký hiệu cấu kiện: C-<trục> cột; K-<trục>-<trục>.n đoạn kèo thứ n kể từ trái. Tiết diện I, H: h x b x tw x tf (mm), nách ghi h đầu → h cuối.",
                $"Bản bích dày {TBich:0}, rộng b + 40; bu lông liên kết {QC.MacBuLongLienKet}, lỗ Φ{D + 2:0}; xiết đủ lực theo quy định nhà sản xuất. Sườn cột PL12 tại cao độ cánh kèo.",
                $"Xà gồ {KC.XaGoMai.Ten} gác trên bản mã PL6 hàn cánh kèo, 2 bu lông M12 mỗi đầu; khoảng cách xà gồ ≤ {KC.KhoangCachXaGoMai:0}.",
                $"Vòng tròn số: chi tiết liên kết phóng to, xem tờ {_toChiTiet}. Chiều dài cấu kiện đo theo mặt trên kèo; khối lượng chưa gồm bản mã, bu lông.",
            }));
            return ds;
        }
    }
}
