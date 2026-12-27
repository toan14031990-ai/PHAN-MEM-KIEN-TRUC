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
    /// <summary>Tờ "MẶT BẰNG GIẰNG CỘT – HỆ GIẰNG DỌC": mặt đứng từng hàng cột dọc (cột, giằng cột chữ thập dưới / trên vai, dầm cầu trục,
    /// thanh chống đỉnh cột, xà gồ tường) và mặt đứng khung đầu hồi (cột hồi, xà gồ tường hồi). Hàng cột giống nhau gộp một hình.</summary>
    public sealed class HeGiangCotKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "HỆ GIẰNG CỘT – MẶT ĐỨNG";
        private const int HangCotMoiTo = 3;
        private readonly int _soTo;
        public HeGiangCotKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, int soTo = 0) : base(m, c, tc) { _soTo = soTo; }
        /// <summary>Số tờ: mái một nóc trên nhà nhiều nhịp thì mỗi hàng cột cao một khác, nhiều mặt đứng không vừa một tờ.</summary>
        public static int SoTo(MoHinhDaDung m, ChuanBanVe c) => Math.Max(1, (new HeGiangCotKc(m, c, null).NhomHangCot().Count + HangCotMoiTo - 1) / HangCotMoiTo);
        protected override string TieuDeTo => TenBanVe;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        /// <summary>Tỷ lệ và số đoạn cắt mặt đứng dọc nhà: nhà quá dài thì cắt tại trục thành nhiều đoạn xếp chồng, không thu nhỏ quá 1:400.</summary>
        private static readonly (int TyLe, int Doan)[] Muc = { (100, 1), (150, 1), (200, 1), (250, 1), (300, 1), (400, 1), (250, 2), (300, 2), (400, 2), (300, 3), (400, 3), (400, 4) };
        protected override int SoMuc => Muc.Length;

        /// <summary>Đường kích thước trục nằm dưới móc bu lông neo dài nhất.</summary>
        private double VTruc => KC.ZMatMong - Math.Max(700, KC.Cot.Select(c => c.ChanCot?.ChieuDaiNeo ?? 0).DefaultIfEmpty(0).Max() + 200);

        private double ZDuoi(double y) => Mai.ZDuoiKeo(y, BoTriKienTruc.MatCotNhip(Mai, Luoi, 0));

        /// <summary>Chữ ký một hàng cột dọc để gộp các hàng giống nhau: vị trí cột, giằng, xà gồ tường, dầm cầu trục.</summary>
        private string ChuKy(string truc)
        {
            double y = Luoi.TrucDoc.First(t => t.Ten == truc).ToaDo;
            var cot = KC.Cot.Where(c => c.Cot.TrucDoc == truc && c.Cot.Loai != LoaiCot.Hoi).Select(c => $"{c.Cot.X:0}:{c.TietDien.Ten}:{c.ZDinh:0}");
            var gc = KC.GiangCotDs.Where(g => g.Mat == truc).Select(g => $"{g.X0:0},{g.Z0:0},{g.X1:0},{g.Z1:0},{g.TietDien.Ten}");
            var xg = KC.XaGoTuongDs.Where(x => x.Mat == truc).Select(x => $"{x.Z:0}:{x.S0:0}-{x.S1:0}");
            var dct = KC.DamCauTrucDs.Where(d => Math.Abs(d.Y0 - y) < 2000).Select(d => $"{d.X0:0}-{d.X1:0}")
                .Concat(KC.ChanCuoiRayDs.Where(r => Math.Abs(r.Y - y) < 2000).Select(r => $"CR{r.X:0}"));
            return string.Join("|", cot) + "#" + string.Join("|", gc) + "#" + string.Join("|", xg) + "#" + string.Join("|", dct);
        }

        protected override List<Hinh> TaoHinh(int muc)
        {
            var (tl, doan) = Muc[muc];
            var ds = new List<Hinh>();
            var nhom = NhomHangCot();
            foreach (var ten in nhom.Skip(_soTo * HangCotMoiTo).Take(HangCotMoiTo)) ds.AddRange(CatDoan(doan).Select(d => HinhHangCot(ten, tl, d)));
            if ((_soTo + 1) * HangCotMoiTo < nhom.Count) return ds; // khung đầu hồi nằm ở tờ cuối
            // Đầu hồi xây kín (văn phòng cao hết mặt hồi) không có xà gồ tường thì vẽ đầu hồi kia.
            var hoi = new[] { Luoi.TrucNgangChinh.First(), Luoi.TrucNgangChinh.Last() }.OrderByDescending(t => KC.XaGoTuongDs.Any(x => x.Mat == t.Ten)).First();
            if (KC.Cot.Any(c => c.Cot.Loai == LoaiCot.Hoi) || KC.XaGoTuongDs.Any(x => x.Mat == hoi.Ten)) ds.Add(HinhDauHoi(hoi.Ten, TyLeHoi(Math.Max(100, tl / 2))));
            return ds;
        }

        /// <summary>Tỷ lệ khung đầu hồi: nhà rất rộng thì thu nhỏ thêm để hình không dài quá 500 mm trên giấy.</summary>
        private int TyLeHoi(int tl) => RongNha <= 500.0 * tl ? tl : new[] { 150, 200, 250, 300, 400, 500, 750, 1000 }.First(t => t > tl && RongNha <= 500.0 * t || t == 1000);

        /// <summary>Các hàng cột dọc, hàng giống nhau gộp một nhóm.</summary>
        private List<List<string>> NhomHangCot() => Luoi.TrucDocChinh.GroupBy(t => ChuKy(t.Ten)).Select(g => g.Select(t => t.Ten).ToList())
            .Where(ten => KC.Cot.Any(c => c.Cot.TrucDoc == ten[0] && c.Cot.Loai != LoaiCot.Hoi)).ToList();

        /// <summary>Các đoạn dọc nhà (cắt tại trục ngang chính), mỗi đoạn gần bằng nhau; một đoạn là cả nhà.</summary>
        private List<(double Dau, double Cuoi, string Ten)> CatDoan(int so)
        {
            var truc = Luoi.TrucNgangChinh.OrderBy(t => t.ToaDo).ToList();
            int khoang = truc.Count - 1;
            if (so <= 1 || khoang < so) return new() { (0, DaiNha, "") };
            return Enumerable.Range(0, so).Select(i => (A: khoang * i / so, B: khoang * (i + 1) / so))
                .Select(p => (p.A == 0 ? 0 : truc[p.A].ToaDo, p.B == khoang ? DaiNha : truc[p.B].ToaDo, $", ĐOẠN TRỤC {truc[p.A].Ten}÷{truc[p.B].Ten}")).ToList();
        }

        private Hinh HinhHangCot(List<string> trucs, int tl, (double Dau, double Cuoi, string Ten) doan)
        {
            var (xa, xb, _) = doan;
            bool Trong(double x) => x >= xa - 1000 && x <= xb + 1000;
            bool Giao(double p, double q) => Math.Min(Math.Max(p, q), xb) - Math.Max(Math.Min(p, q), xa) > 1;
            double Kep(double x) => (xa > 0 && x < xa) ? xa : (xb < DaiNha && x > xb) ? xb : x;
            string truc = trucs[0];
            double y = Luoi.TrucDoc.First(t => t.Ten == truc).ToaDo;
            var cots = KC.Cot.Where(c => c.Cot.TrucDoc == truc && c.Cot.Loai != LoaiCot.Hoi && Trong(c.Cot.X)).OrderBy(c => c.Cot.X).ToList();
            double yc = cots[0].Cot.Y;
            double zTop = Mai.Zt(yc);
            string ten = trucs.Count == 1 ? $"MẶT ĐỨNG HỆ GIẰNG TRỤC {truc}" : $"MẶT ĐỨNG HỆ GIẰNG TRỤC {truc} ({string.Join(", ", trucs.Skip(1))} TƯƠNG TỰ)";
            ten += doan.Ten;
            var h = new Hinh { Ten = ten, TyLe = tl, U0 = xa - 1500, U1 = xb + 1500, V0 = VTruc - 100, V1 = zTop + 800, LeTrai = 34, LePhai = 10, LeDuoi = 22, LeTren = 4, ChoThat = HangCotTai(yc) };
            h.Ve = hh =>
            {
                Duong("KT-DAT", xa - 1200, 0, xb + 1200, 0);
                // Cột (mặt đứng nhìn bề rộng cánh b)
                foreach (var c in cots)
                {
                    double b = c.TietDien.B / 2;
                    double zd = c.TietDien.VatLieu == VatLieuKc.Thep ? ZDuoi(c.Cot.Y) : ZDuoi(c.Cot.Y);
                    ChuNhat("KC-COT", c.Cot.X - b, ZThanCot(c.ChanCot), c.Cot.X + b, zd);
                    if (c.ChanCot != null) VeChanCot(c.Cot.X, c.ChanCot, c.TietDien, true);
                }
                // Kèo cắt ngang tại hàng cột (mặt trên, mặt dưới)
                Duong("KC-KEO", xa - 300, zTop, xb + 300, zTop);
                Duong("KC-KEO", xa - 300, ZDuoi(yc), xb + 300, ZDuoi(yc));
                // Dầm cầu trục gần hàng cột
                foreach (var d in KC.DamCauTrucDs.Where(d => Math.Abs(d.Y0 - y) < 2000 && Giao(d.X0, d.X1)))
                {
                    ChuNhat("KC-DAMCT", Kep(d.X0), d.ZTren - d.TietDien.H, Kep(d.X1), d.ZTren);
                }
                // Chặn cuối ray hai đầu đường chạy (khối thép trên mặt dầm cầu trục)
                foreach (var r in KC.ChanCuoiRayDs.Where(r => Math.Abs(r.Y - y) < 2000 && Trong(r.X)))
                    ChuNhat("KC-DAMCT", Math.Min(r.X, r.XNgoai), r.ZTren, Math.Max(r.X, r.XNgoai), r.ZTren + r.TietDien.H);
                // Thanh chống đỉnh cột trên hàng cột này
                foreach (var t in KC.ThanhChongDs.Where(t => Math.Abs(t.Y0 - yc) < 1500 && Giao(t.X0, t.X1)))
                {
                    double r = t.TietDien.H / 2;
                    ChuNhat("KC-THANHCHONG", Kep(t.X0), t.Z0 - r, Kep(t.X1), t.Z0 + r);
                }
                // Xà gồ tường
                foreach (var x in KC.XaGoTuongDs.Where(x => x.Mat == truc && Giao(x.S0, x.S1))) Duong("KC-XAGO", Kep(x.S0), x.Z + KC.XaGoTuong.H / 2, Kep(x.S1), x.Z + KC.XaGoTuong.H / 2);
                // Giằng cột
                var gc = KC.GiangCotDs.Where(g => g.Mat == truc && Giao(g.X0, g.X1)).ToList();
                foreach (var g in gc) Duong("KC-GIANG", g.X0, g.Z0, g.X1, g.Z1);
                // Liên kết giằng: bản mã + bu lông hai đầu tại mặt cột, bu lông giao điểm chữ X; thanh chống, dầm cầu trục, xà gồ tường
                double BCot(double x) => cots.OrderBy(c => Math.Abs(c.Cot.X - x)).First().TietDien.B / 2;
                foreach (var g in gc)
                {
                    int s0 = Math.Sign(g.X1 - g.X0);
                    VeBanMaGiang(g.X0, g.Z0, g.X1, g.Z1, g.X0 + s0 * BCot(g.X0), g.TietDien);
                    VeBanMaGiang(g.X1, g.Z1, g.X0, g.Z0, g.X1 - s0 * BCot(g.X1), g.TietDien);
                }
                foreach (var x in gc.GroupBy(g => (Math.Round(Math.Min(g.X0, g.X1)), Math.Round(Math.Min(g.Z0, g.Z1)), Math.Round(Math.Max(g.Z0, g.Z1)))))
                    if (HinhHocKhungKc.BuLongGiang(x.First().TietDien).GiaoX > 0 && x.Count() >= 2)
                    {
                        var g = x.First();
                        BuLongMat((g.X0 + g.X1) / 2, (g.Z0 + g.Z1) / 2, HinhHocKhungKc.DBuLongGiang);
                    }
                foreach (var t in KC.ThanhChongDs.Where(t => Math.Abs(t.Y0 - yc) < 1500 && Giao(t.X0, t.X1)))
                    foreach (var (xm, sg) in new[] { (t.X0, 1), (t.X1, -1) })
                    {
                        double xf = xm + sg * BCot(xm);
                        ChuNhat("KC-BANMA", xf, t.Z0 - t.TietDien.H / 2 - 40, xf + sg * 10, t.Z0 + t.TietDien.H / 2 + 40);
                        foreach (var dz in new[] { -t.TietDien.H / 4, t.TietDien.H / 4 }) BuLongMat(xf + sg * 60, t.Z0 + dz, HinhHocKhungKc.DBuLongGiang);
                    }
                foreach (var d in KC.DamCauTrucDs.Where(d => Math.Abs(d.Y0 - y) < 2000 && Giao(d.X0, d.X1)))
                    foreach (var xbl in new[] { d.X0 + 60, d.X1 - 60 }.Where(Trong))
                        BuLongMat(xbl, d.ZTren - d.TietDien.H + d.TietDien.Tf / 2, 20);
                foreach (var xt in KC.XaGoTuongDs.Where(x => x.Mat == truc && Giao(x.S0, x.S1)))
                    foreach (var c in cots.Where(c => c.Cot.X >= xt.S0 - 1 && c.Cot.X <= xt.S1 + 1))
                        foreach (var dz in new[] { 0.3, 0.7 }) BuLongMat(c.Cot.X, xt.Z + KC.XaGoTuong.H * dz, 12);
                // Trục, kích thước, cao độ
                double vTruc = VTruc;
                var ngang = Luoi.TrucNgang.Where(t => Trong(t.ToaDo)).ToList();
                foreach (var t in ngang) DauTruc(t.ToaDo, vTruc - 2.5 * _c.DauTruc.BanKinh * hh.TyLe, t.Ten, zTop + 300);
                KichThuoc(true, ngang.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList(), vTruc);
                var mocs = new List<(double Z, string T)> { (0, "±0.000"), (KC.ZMatMong, CaoDo(KC.ZMatMong)), (zTop, CaoDo(zTop)) };
                foreach (var d in KC.DamCauTrucDs.Where(d => Math.Abs(d.Y0 - y) < 2000 && Giao(d.X0, d.X1)).Take(1)) mocs.Add((d.ZTren - d.TietDien.H, $"{CaoDo(d.ZTren - d.TietDien.H)} VAI"));
                foreach (var z in KC.ThanhChongCotDs.Where(t => t.Mat == truc).Select(t => t.Z0).Distinct()) mocs.Add((z, CaoDo(z)));
                double vTruoc = double.MinValue;
                foreach (var (z, t) in mocs.OrderBy(m => m.Z))
                {
                    if (z - vTruoc < 3.2 * hh.TyLe) continue;
                    MocCaoDo(xa - 200, z, t, xa - 900);
                    vTruoc = z;
                }
                // Nhãn giằng: một nhãn mỗi tiết diện, ở khoang đầu
                foreach (var gtd in gc.GroupBy(g => g.TietDien.Ten))
                {
                    var g = gtd.OrderBy(x => x.X0).ThenBy(x => x.Z0).First();
                    double zm = (Math.Min(g.Z0, g.Z1) + Math.Max(g.Z0, g.Z1)) / 2;
                    var (md, _) = HinhHocKhungKc.BuLongGiang(gtd.First().TietDien);
                    Chu(md > 0 ? $"GC {gtd.Key} – BM PL10, {md}M16/đầu" : $"GC {gtd.Key} – BM PL10, tăng đơ", (g.X0 + g.X1) / 2, zm + 1.5 * hh.TyLe, 1.8, CanLe.GiuaDuoi);
                }
                var xg = KC.XaGoTuongDs.Where(x => x.Mat == truc && Giao(x.S0, x.S1)).OrderBy(x => x.Z).ToList();
                if (xg.Count > 1)
                {
                    double xm = ngang.Count > 5 ? (ngang[4].ToaDo + ngang[5].ToaDo) / 2 : (xa + xb) / 2;
                    var tai = xg.Where(x => x.S0 <= xm && x.S1 >= xm).ToList(); // các hàng chạy qua chỗ đặt chữ
                    if (tai.Count > 1) xg = tai;
                    Chu($"XGT {KC.XaGoTuong.Ten} a≤{_m.QuyTacKetCau.XaGo.KhoangCachTuong:0}", xm, (xg[0].Z + xg[1].Z) / 2 + KC.XaGoTuong.H / 2, 1.8, CanLe.Giua);
                }
                foreach (var cd in KC.ThanhChongDs.Where(t => Math.Abs(t.Y0 - yc) < 1500 && Giao(t.X0, t.X1)).GroupBy(t => (t.Ma, Math.Round(t.Z0))).Select(g => g.First()))
                {
                    double xm = ngang.Count > 6 ? (ngang[5].ToaDo + ngang[6].ToaDo) / 2 : xa + (xb - xa) * 0.6;
                    Chu($"{cd.Ma} {cd.TietDien.Ten}", xm, cd.Z0 - cd.TietDien.H / 2 - 1.2 * hh.TyLe, 1.8, CanLe.GiuaTren);
                }
                var dct = KC.DamCauTrucDs.FirstOrDefault(d => Math.Abs(d.Y0 - y) < 2000 && Giao(d.X0, d.X1));
                if (dct != null)
                {
                    double xm = ngang.Count > 7 ? (ngang[6].ToaDo + ngang[7].ToaDo) / 2 : xa + (xb - xa) * 0.7;
                    Chu($"DCT {dct.TietDien.Ten}", xm, dct.ZTren - dct.TietDien.H - 1.2 * hh.TyLe, 1.8, CanLe.GiuaTren);
                }
            };
            return h;
        }

        private Hinh HinhDauHoi(string truc, int tl)
        {
            double B = RongNha;
            var cotHoi = KC.Cot.Where(c => c.Cot.Loai == LoaiCot.Hoi && c.Cot.TrucNgang == truc).OrderBy(c => c.Cot.Y).ToList();
            var cotKhung = KC.Cot.Where(c => c.Cot.TrucNgang == truc && c.Cot.Loai != LoaiCot.Hoi).OrderBy(c => c.Cot.Y).ToList();
            var h = new Hinh { Ten = $"MẶT ĐỨNG KHUNG ĐẦU HỒI TRỤC {truc} (XÀ GỒ TƯỜNG HỒI)", TyLe = tl, U0 = -1500, U1 = B + 1500, V0 = VTruc - 100, V1 = Mai.DinhMai + 800, LeTrai = 30, LePhai = 10, LeDuoi = 22, LeTren = 4, ChoThat = KhungTai(cotHoi.Concat(cotKhung).First().Cot.X) };
            h.Ve = hh =>
            {
                Duong("KT-DAT", -1200, 0, B + 1200, 0);
                foreach (var c in cotKhung) { Da("KC-COT", new BienCotKc(c, ZThanCot(c.ChanCot)).Bao(ZDuoi(c.Cot.Y), ZDuoi(c.Cot.Y))); if (c.ChanCot != null) VeChanCot(c.YChan, c.ChanCot, c.TdChan, c.Cot.Loai == LoaiCot.Hoi); }
                foreach (var c in cotHoi) { double a = c.Cot.Y - c.TietDien.B / 2, b = c.Cot.Y + c.TietDien.B / 2; ChuNhat("KC-COT", a, ZThanCot(c.ChanCot), b, ZDuoi(c.Cot.Y)); if (c.ChanCot != null) VeChanCot(c.Cot.Y, c.ChanCot, c.TietDien, c.Cot.Loai == LoaiCot.Hoi); }
                var ys = new List<double>();
                for (double y = 0; y < B; y += 200) ys.Add(y);
                ys.Add(B); ys.AddRange(Mai.Noc.Where(n => n > 0 && n < B));
                ys = ys.Distinct().OrderBy(y => y).ToList();
                Da("KC-KEO", ys.Select(y => (y, Mai.Zt(y))), false);
                Da("KC-KEO", ys.Select(y => (y, ZDuoi(y))), false);
                foreach (var x in KC.XaGoTuongDs.Where(x => x.Mat == truc)) Duong("KC-XAGO", Math.Max(-200, x.S0), x.Z + KC.XaGoTuong.H / 2, Math.Min(B + 200, x.S1), x.Z + KC.XaGoTuong.H / 2);
                // Xà gồ tường hồi – bản mã cột: 2 bu lông M12 mỗi điểm gối
                foreach (var x in KC.XaGoTuongDs.Where(x => x.Mat == truc))
                    foreach (var c in cotHoi.Concat(cotKhung).Where(c => c.Cot.Y >= x.S0 - 1 && c.Cot.Y <= x.S1 + 1 && x.Z + KC.XaGoTuong.H < ZDuoi(c.Cot.Y)))
                        foreach (var dz in new[] { 0.3, 0.7 }) BuLongMat(c.Cot.Y, x.Z + KC.XaGoTuong.H * dz, 12);
                // Đầu cột hồi: bản đầu cột + 2 bu lông M16 vào cánh dưới kèo hồi
                foreach (var c in cotHoi)
                {
                    double zk = ZDuoi(c.Cot.Y), hb = c.TietDien.B / 2;
                    ChuNhat("KC-BANMA", c.Cot.Y - hb - 30, zk - 12, c.Cot.Y + hb + 30, zk);
                    foreach (int g in new[] { -1, 1 }) VeBuLongCanh(c.Cot.Y + g * Math.Min(hb - 10, 45), zk - 6, 0, 1, 12 + KC.Keo.Tf, 16);
                }
                double vTruc = VTruc;
                var doc = Luoi.TrucDocChinh.ToList();
                foreach (var t in doc) DauTruc(t.ToaDo, vTruc - 2.5 * _c.DauTruc.BanKinh * hh.TyLe, t.Ten, Mai.DinhMai + 300);
                var ct = doc.Select(t => t.ToaDo).Concat(cotHoi.Select(c => c.Cot.Y)).ToList();
                KichThuoc(true, ct, vTruc);
                MocCaoDo(-200, 0, "±0.000", -900);
                MocCaoDo(-200, Mai.CaoDoDinhCot, CaoDo(Mai.CaoDoDinhCot), -900);
                if (cotHoi.Count > 0) Chu($"CỘT HỒI {cotHoi[0].Ma} {cotHoi[0].TietDien.Ten}", cotHoi[0].Cot.Y + cotHoi[0].TietDien.B / 2 + 1.0 * hh.TyLe, Mai.CaoDoDinhCot * 0.45, 1.8, CanLe.TraiGiua);
                var xg = KC.XaGoTuongDs.Where(x => x.Mat == truc).OrderBy(x => x.Z).ToList();
                if (xg.Count > 1)
                {
                    double ym = cotHoi.Count > 1 ? (cotHoi[0].Cot.Y + cotHoi[1].Cot.Y) / 2 : B / 2;
                    Chu($"XGT {KC.XaGoTuong.Ten}", ym, (xg[1].Z + xg[2 < xg.Count ? 2 : 1].Z) / 2 + KC.XaGoTuong.H / 2, 1.8, CanLe.Giua);
                }
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var hang = new List<string[]> { new[] { "KÝ HIỆU", "CẤU KIỆN", "TIẾT DIỆN", "SL", "ΣL (m)", "kg" } };
            foreach (var g in KC.GiangCotDs.GroupBy(g => g.TietDien.Ten))
                hang.Add(new[] { "GC", "giằng cột chữ thập", g.Key, g.Count().ToString(), So(g.Sum(x => x.ChieuDai) / 1000, "0.0"), So(g.First().TietDien.KgM * g.Sum(x => x.ChieuDai) / 1000, "0") });
            if (KC.ThanhChongCotDs.Any())
            {
                double l = KC.ThanhChongCotDs.Sum(t => t.ChieuDai);
                hang.Add(new[] { MoHinhKetCau.MaChongCot, "thanh chống giữa cột", KC.ThanhChongCot.Ten, KC.ThanhChongCotDs.Count().ToString(), So(l / 1000, "0.0"), So(KC.ThanhChongCot.KgM * l / 1000, "0") });
            }
            if (KC.XaGoTuongDs.Count > 0)
            {
                double l = KC.XaGoTuongDs.Sum(x => x.S1 - x.S0);
                hang.Add(new[] { "XGT", "xà gồ tường", KC.XaGoTuong.Ten, KC.XaGoTuongDs.Count.ToString(), So(l / 1000, "0.0"), So(KC.XaGoTuong.KgM * l / 1000, "0") });
            }
            if (KC.DamCauTrucDs.Count > 0)
            {
                double l = KC.DamCauTrucDs.Sum(d => d.ChieuDai);
                hang.Add(new[] { "DCT", "dầm cầu trục", KC.DamCauTruc!.Ten, KC.DamCauTrucDs.Count.ToString(), So(l / 1000, "0.0"), So(KC.DamCauTruc.KgM * l / 1000, "0") });
                if (KC.Ray != null) hang.Add(new[] { "R", "ray cầu trục", KC.Ray.Ten, "", So(l / 1000, "0.0"), So(KC.Ray.KgM * l / 1000, "0") });
                if (KC.ChanCuoiRay != null && KC.ChanCuoiRayDs.Count > 0)
                {
                    double lc = KC.ChanCuoiRayDs.Sum(r => r.Dai);
                    hang.Add(new[] { "CR", "chặn cuối ray", KC.ChanCuoiRay.Ten, KC.ChanCuoiRayDs.Count.ToString(), So(lc / 1000, "0.0"), So(KC.ChanCuoiRay.KgM * lc / 1000, "0") });
                }
            }
            var bl = new List<string[]> { new[] { "LIÊN KẾT", "BU LÔNG", "SL", "DIỄN GIẢI" } };
            foreach (var d in new HinhHocKhungKc(_m).ThongKeBuLong().Where(d => d.HangMuc.StartsWith("Giằng cột") || d.HangMuc.StartsWith("Thanh chống") || d.HangMuc.StartsWith("Xà gồ tường") || d.HangMuc.StartsWith("Dầm cầu trục")))
                bl.Add(new[] { d.HangMuc, d.BuLong, d.SoLuong.ToString(), d.DienGiai });
            var ds = new List<BangChuanBi> { Bang("THỐNG KÊ HỆ GIẰNG DỌC", new double[] { 20, 46, 40, 12, 22, 45 }, new[] { true, false, true, true, true, true }, hang) };
            if (bl.Count > 1) ds.Add(Bang("BẢNG BU LÔNG HỆ GIẰNG (TOÀN CÔNG TRÌNH)", new double[] { 50, 26, 14, 95 }, new[] { false, true, true, false }, bl));
            var kg = KC.KhoangGiang.Select(k => $"{Luoi.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - k.X0)).First().Ten}-{Luoi.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - k.X1)).First().Ten}");
            var q = _m.QuyTacKetCau.Giang;
            var dong = new List<string>
            {
                $"Giằng cột chữ thập bố trí cùng khoang với giằng mái ({string.Join(", ", kg)}), tạo thành hệ giằng không gian; mỗi khối nhiệt độ có ít nhất một khoang giằng, khoảng cách giữa các khoang ≤ {q.KhoangCachKhoangGiangToiDa / 1000:0} m.",
                KC.DamCauTrucDs.Count > 0
                    ? $"Có cầu trục: giằng dưới vai {KC.GiangCotDuoi?.Ten ?? KC.GiangCot.Ten} (chịu lực hãm dọc cầu trục), giằng trên vai {KC.GiangCot.Ten}. Chặn cuối ray CR ({KC.ChanCuoiRay?.Ten}) hàn trên cánh dầm cầu trục ở hai đầu mỗi ray, có giảm chấn cao su; lực va truyền qua dầm cầu trục vào giằng dưới vai."
                      + string.Concat(KC.DoanChay.Where(x => !x.Doan.SuotNha).Select(x => $" Cầu trục nhịp {_m.CongTrinh.CauTruc[x.CauTruc].Nhip} chạy {x.Doan.MoTa}, dừng trước khối văn phòng."))
                    : KC.ThanhChongCotDs.Any() ? $"Giằng cột {KC.GiangCot.Ten}, chữ X chia theo cao độ thanh chống giữa cột." : $"Giằng cột {KC.GiangCot.Ten} căng bằng tăng đơ; khoang cao (cao/rộng > 1,6) chia hai chữ X.",
                $"Thanh chống đỉnh cột {KC.ThanhChong.Ten} liên tục dọc nhà, truyền lực gió đầu hồi về khoang giằng.",
                $"Xà gồ tường {KC.XaGoTuong.Ten}, khoảng cách ≤ {_m.QuyTacKetCau.XaGo.KhoangCachTuong:0}, hàng đầu trên đỉnh tường xây (nếu có).",
            };
            foreach (var g in KC.Cot.Where(c => c.ChanCot != null).GroupBy(c => c.Ma).OrderBy(g => g.Key))
            {
                var cc = g.First().ChanCot!;
                dong.Add($"Chân cột {g.Key}: bản đế PL{cc.BanDeDay:0}x{cc.BanDeB:0}x{cc.BanDeH:0}, {cc.SoBuLong} bu lông neo M{cc.DuongKinh:0} chôn {cc.ChieuDaiNeo:0}{(cc.DaTinh ? "" : " (cấu tạo sơ bộ, chưa tính)")}.");
            }
            if (KC.ThanhChongCotDs.Any()) dong.Insert(3, $"Thanh chống giữa cột {KC.ThanhChongCot.Ten} liên tục dọc nhà, nối vào nút giằng cột cùng cao độ. Bản mã hàn vào bụng cột, có sườn hai bên để giữ cả hai cánh cột.");
            if (KC.VatLieuKhung == VatLieuKc.Btct) dong.Add("Khung BTCT: giằng cột thép liên kết vào bản mã chờ chôn sẵn trong cột (đặt khi đổ bê tông cột).");
            ds.Add(BangGhiChu(dong));
            return ds;
        }
    }
}
