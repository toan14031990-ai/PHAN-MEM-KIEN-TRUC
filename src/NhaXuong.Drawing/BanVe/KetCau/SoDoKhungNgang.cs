using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Số hiệu các chi tiết liên kết dùng chung giữa sơ đồ khung, mặt bằng mái và tờ chi tiết liên kết.</summary>
    public static class SoChiTietKc
    {
        public const int ChanCot = 1, DinhCot = 2, DinhNoc = 3, MoiNoi = 4, XaGo = 5, VaiCot = 6;
        public static string Ten(int so, bool thep) => so switch
        {
            ChanCot => thep ? "CHÂN CỘT – BẢN ĐẾ, BU LÔNG NEO" : "CHÂN CỘT – CỔ MÓNG",
            DinhCot => thep ? "ĐỈNH CỘT – KÈO" : "GỐI DẦM MÁI LÊN CỘT",
            DinhNoc => "ĐỈNH KÈO (ĐỈNH NÓC)",
            MoiNoi => "MỐI NỐI KÈO",
            XaGo => "LIÊN KẾT XÀ GỒ – KÈO",
            _ => "VAI CỘT – DẦM CẦU TRỤC",
        };
    }

    /// <summary>Tờ "SƠ ĐỒ KHUNG NGANG": khung điển hình (tiết diện thật, ghi tiết diện, cao độ, kích thước, ký hiệu chi tiết),
    /// khung đầu hồi (có cột hồi) và sơ đồ tính (tim thanh, số nút, mã thanh, gối ngàm/khớp, khớp đầu thanh) cùng bảng thanh – đúng dữ liệu bộ giải đọc.</summary>
    public sealed class SoDoKhungNgang : ToNhieuHinhKc
    {
        public const string TenBanVe = "SƠ ĐỒ KHUNG NGANG";
        private readonly string _toChiTiet, _toNocGio;
        public SoDoKhungNgang(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, string toChiTiet, string toNocGio = "") : base(m, c, tc) { _toChiTiet = toChiTiet; _toNocGio = toNocGio; }
        protected override string TieuDeTo => TenBanVe;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;

        private static readonly int[][] Muc = { new[] { 50, 100 }, new[] { 100, 100 }, new[] { 100, 150 }, new[] { 150, 200 }, new[] { 200, 250 }, new[] { 250, 300 }, new[] { 300, 400 }, new[] { 400, 500 }, new[] { 500, 500 } };
        protected override int SoMuc => Muc.Length;

        protected override List<Hinh> TaoHinh(int muc)
        {
            var (tk, ts) = (Muc[muc][0], Muc[muc][1]);
            var ds = new List<Hinh>();
            var k = KC.KhungDienHinh;
            ds.Add(HinhKhung(k, tk, $"KHUNG NGANG ĐIỂN HÌNH {k.Ten} ({TrucApDung(k)})", true));
            var kh = KC.KhungDauHoi;
            if (kh != null && kh.Thanh.Any(t => t.Loai == LoaiThanhKhung.CotHoi)) ds.Add(HinhKhung(kh, tk, $"KHUNG ĐẦU HỒI {kh.Ten}", false));
            ds.Add(HinhSoDo(k, ts));
            return ds;
        }

        private string TrucApDung(KhungNgangKc k)
        {
            var cung = KC.KhungNgang.Where(x => !x.DauHoi).Select(x => x.Ten.Substring(2)).ToList();
            return cung.Count <= 1 ? $"TRỤC {k.Truc}" : $"TRỤC {cung.First()}÷{cung.Last()}";
        }

        /// <summary>Nóc gió khung này đỡ (nóc gió có thể chỉ chạy một đoạn nhà).</summary>
        private List<CuaTroiDinhVi> NocGio(KhungNgangKc k) => Mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio && c.CoKhung(k.X)).ToList();

        private double DinhCaoNhat(KhungNgangKc k) => Math.Max(Mai.DinhMai, Math.Max(Mai.ChanMai?.ZDinh ?? 0, NocGio(k).Select(c => c.ZDinh).DefaultIfEmpty(0).Max()));

        private double ZDuoi(double y) => Mai.ZDuoiKeo(y, BoTriKienTruc.MatCotNhip(Mai, Luoi, 0));

        private Hinh HinhKhung(KhungNgangKc k, int tl, string ten, bool day)
        {
            double B = RongNha;
            double mongDay = KC.ZDayMong;
            var h = new Hinh { Ten = ten, TyLe = tl, U0 = -3000, U1 = B + 3000, V0 = mongDay - 600, V1 = DinhCaoNhat(k) + 800, LeTrai = 30, LePhai = day ? 62 : 14, LeDuoi = 34, LeTren = 6, ChoThat = KhungTai(k.X) };
            h.Ve = hh =>
            {
                // Mặt đất, nền
                Duong("KT-DAT", -2500, 0, B + 2500, 0);
                // Móng (mặt cắt qua tim cột, theo phương ngang nhà)
                foreach (var c in Cot(k))
                {
                    var m = KC.Mong.FirstOrDefault(x => Math.Abs(x.X - k.X) <= KC.TimLoaiMong(x.Ma)!.Bx / 2 + 1 && Math.Abs(x.Y - c.Kc.YChan) <= KC.TimLoaiMong(x.Ma)!.By / 2 + 1);
                    var t = m == null ? null : KC.TimLoaiMong(m.Ma);
                    if (t == null) continue;
                    double ym = m!.Y;
                    ChuNhat("KC-MONG", ym - t.By / 2, t.ZDay, ym + t.By / 2, t.ZDay + t.H);
                    ChuNhat("KC-MONG", c.Kc.YChan - t.CoBy / 2, t.ZDay + t.H, c.Kc.YChan + t.CoBy / 2, t.ZMat);
                    ToChuNhat("KC-HATCH", ym - t.By / 2, t.ZDay, ym + t.By / 2, t.ZDay + t.H, MauToMau.GachCheo, 1.0);
                    if (!day) continue;
                    // Móng biên phải rộng: mã móng sang trái, không lấn cột ghi chú.
                    bool vuong = ym + t.By / 2 + 150 + DoDacChu.ChieuRong(t.Ma, 2.2) * hh.TyLe > B + 3200;
                    Chu(t.Ma, ym + (vuong ? -1 : 1) * (t.By / 2 + 150), t.ZDay + t.H / 2, 2.2, vuong ? CanLe.PhaiGiua : CanLe.TraiGiua, kieu: "NX_TIEUDE");
                }
                // Cột khung
                foreach (var c in Cot(k))
                {
                    double a = c.Y - c.Td.H / 2, b = c.Y + c.Td.H / 2;
                    var cc = c.Kc.ChanCot; double z0 = ZThanCot(cc);
                    var bc = new BienCotKc(c.Kc, z0);
                    Da("KC-COT", bc.Bao(Thep ? Mai.Zt(a) : ZDuoi(a), Thep ? Mai.Zt(b) : ZDuoi(b)));
                    if (Thep) { Da("KC-COT", bc.Mep(-1, ZDuoi(a + c.Td.Tf), c.Td.Tf), false); Da("KC-COT", bc.Mep(1, ZDuoi(b - c.Td.Tf), c.Td.Tf), false); }
                    if (cc != null) VeChanCot(c.Kc.YChan, cc, c.Kc.TdChan, false);
                }
                // Kèo
                var cots = Cot(k);
                double y0 = cots.First().Y - cots.First().Td.H / 2, y1 = cots.Last().Y + cots.Last().Td.H / 2;
                var ys = new List<double>();
                for (double y = y0; y < y1; y += 150) ys.Add(y);
                ys.Add(y1); ys.AddRange(Mai.Noc); ys.AddRange(cots.SelectMany(c => new[] { c.Y - c.Td.H / 2, c.Y + c.Td.H / 2 }));
                ys = ys.Where(y => y >= y0 - 0.5 && y <= y1 + 0.5).Distinct().OrderBy(y => y).ToList();
                Da("KC-KEO", ys.Select(y => (y, Mai.Zt(y))), false);
                Da("KC-KEO", ys.Select(y => (y, ZDuoi(y))), false);
                // Liên kết bu lông (thép): bản bích cột – kèo, đỉnh nóc, mối nối kèo, sườn — cùng bộ vẽ với tờ triển khai khung
                if (Thep)
                {
                    var cv = HHK.Cots;
                    for (int j = 0; j + 1 < cv.Count; j++)
                    {
                        VeLienKetCot(cv[j], +1);
                        VeLienKetCot(cv[j + 1], -1);
                        foreach (var mnk in HHK.MoiNoiNhip(cv[j], cv[j + 1])) VeMoiNoi(mnk);
                        foreach (var yn in new[] { cv[j].Phai + KC.NachDai, cv[j + 1].Trai - KC.NachDai }.Where(y => KC.NachDai > 0 && y > cv[j].Phai && y < cv[j + 1].Trai && KC.Nach.H > KC.Keo.H + 0.5))
                            VeSuonBung(yn);
                    }
                    foreach (var c in cv) foreach (var z in HHK.SuonCotZ(c).Where(z => !k.Vai.Any(v => Math.Abs(v.YCot - c.Y) < 1 && (Math.Abs(v.ZVai - 6 - z) < 1 || Math.Abs(v.ZVai - v.ChieuCao + 6 - z) < 1)))) SuonCot(c, z);
                }
                else foreach (var y in k.MoiNoi) Duong("KC-BANMA", y, ZDuoi(y) - 60, y, Mai.Zt(y) + 60);
                // Cột hồi
                foreach (var t in k.Thanh.Where(t => t.Loai == LoaiThanhKhung.CotHoi).GroupBy(t => Math.Round(k.TimNut(t.NutDau).Y)).Select(g => g.First()))
                {
                    var n = k.TimNut(t.NutDau);
                    double hb = t.TietDienDau.B / 2;
                    var cc = ChanCotTai(k.X, n.Y, true);
                    ChuNhat("KC-COT", n.Y - hb, ZThanCot(cc), n.Y + hb, ZDuoi(n.Y));
                    if (cc != null) VeChanCot(n.Y, cc, t.TietDienDau, true);
                    if (Thep)
                    {
                        // Đầu cột hồi: bản đầu cột PL12 + 2 bu lông M16 bắt cánh dưới kèo (lỗ ô van cho kèo võng)
                        double zk = ZDuoi(n.Y);
                        ChuNhat("KC-BANMA", n.Y - hb - 30, zk - 12, n.Y + hb + 30, zk);
                        foreach (int g in new[] { -1, 1 }) VeBuLongCanh(n.Y + g * Math.Min(hb - 10, 45), zk - 6, 0, 1, 12 + KC.Keo.Tf, 16);
                    }
                    if (day == false) Chu(t.TietDienDau.Ten, n.Y + hb + 100, (KC.ZMatMong + ZDuoi(n.Y)) / 2, 1.8, CanLe.Giua, 90);
                }
                // Xưởng nhiều tầng: dầm sàn chính (nhìn bên) giữa các mặt cột + bản sàn BTCT bị cắt
                var ntv = _m.KienTruc.NhieuTang;
                if (ntv != null && KC.NhieuTang)
                {
                    var dsC = k.Thanh.Where(t => t.Loai is LoaiThanhKhung.Cot or LoaiThanhKhung.CotHoi).Select(t => (Y: k.TimNut(t.NutDau).Y, R: t.Loai == LoaiThanhKhung.Cot ? t.TietDienDau.H / 2 : t.TietDienDau.B / 2))
                        .GroupBy(c => Math.Round(c.Y)).Select(g => g.First()).OrderBy(c => c.Y).ToList();
                    var dc = KC.DamChinhSan;
                    foreach (var sn in ntv.San)
                    {
                        double zb = sn.Z - KC.SanXuongDay;
                        ToChuNhat("KC-HATCH", y0, zb, y1, sn.Z, MauToMau.Dac, 0.5);
                        ChuNhat("KC-MONG", y0, zb, y1, sn.Z);
                        if (Thep && HHK.DamSans.Count > 0) continue; // dầm sàn thép: vẽ kèm bản bích + bu lông bên dưới
                        for (int i = 0; i + 1 < dsC.Count; i++)
                        {
                            double a = dsC[i].Y + dsC[i].R, b = dsC[i + 1].Y - dsC[i + 1].R;
                            if (b - a < 300) continue;
                            ChuNhat("KC-KEO", a, zb - dc.H, b, zb);
                            Duong("KC-KEO", a, zb - dc.Tf, b, zb - dc.Tf);
                            Duong("KC-KEO", a, zb - dc.H + dc.Tf, b, zb - dc.H + dc.Tf);
                        }
                    }
                }
                if (Thep) foreach (var dam in HHK.DamSans) VeDamSan(dam, hh.TyLe, ghiTen: false, kichThuoc: false);
                // Xà gồ trên kèo: thép — xà gồ + bản mã + 2 bu lông M12; BTCT — tiết diện nhỏ
                if (Thep) foreach (var x in KC.XaGoMaiDs.GroupBy(x => Math.Round(x.Y)).Select(g => g.First())) VeXaGo(x.Y, x.Z);
                else foreach (var x in KC.XaGoMaiDs) ChuNhat("KC-XAGO", x.Y - KC.XaGoMai.B / 2, x.Z, x.Y + KC.XaGoMai.B / 2, x.Z + KC.XaGoMai.H);
                // Nóc gió: trụ, kèo nóc, đoạn treo, xà gồ (cùng hình với mặt cắt kiến trúc và SketchUp)
                foreach (var c in NocGio(k))
                {
                    // Giữ chỗ để ký hiệu chi tiết, ghi chú không đè lên nóc gió.
                    double r = c.Rong / 2 + c.Vuon; var d0 = M(c.YTim - r, c.ZChan + 150); var d1 = M(c.YTim + r, c.ZDinh);
                    _daDat.Add(new Hop(d0.X, d0.Y, d1.X, d1.Y));
                    foreach (var g in HinhNocGio.Dung(c, Mai).Where(g => g.Phan is not (PhanNocGio.TonMai or PhanNocGio.TonDiem or PhanNocGio.TonChan)))
                        Da(g.Phan is PhanNocGio.XaGoDo or PhanNocGio.XaGoMai ? "KC-XAGO" : g.Phan == PhanNocGio.BanDe ? "KC-BANMA" : "KC-KEO", g.Bien.Select(q => (q.Y, q.Z)));
                }
                // Tường chắn mái: trụ trên đầu kèo, bản đế, xà gồ
                if (KC.ChanMai is { } cmk)
                    foreach (var t in cmk.TruDs.Where(t => !ChanMaiKc.TruHoi(t) && Math.Abs(t.X0 - k.X) < 1))
                    {
                        double r = cmk.Tru.H / 2, de = ChanMaiKc.BanDeDai(cmk.ViTri.Tru) / 2, tf = cmk.Tru.Tf, vao = t.Y0 < Luoi.ChieuRong / 2 ? 1 : -1, lung = t.Y0 - vao * r;
                        ChuNhat("KC-KEO", t.Y0 - r, t.Z0, t.Y0 + r, t.Z1);
                        foreach (var y in new[] { t.Y0 - r + tf, t.Y0 + r - tf }) Duong("KC-KEO", y, t.Z0, y, t.Z1);
                        ChuNhat("KC-BANMA", t.Y0 - de, t.Z0 - cmk.ViTri.Tru.DayBanDe, t.Y0 + de, t.Z0);
                        foreach (var x in cmk.XaGoDs.Where(x => x.Mat == "DOC" && Math.Abs(x.Y0 - t.Y0) < 1500))
                            ChuNhat("KC-XAGO", Math.Min(x.Y0 - cmk.XaGo.H / 2, x.Y0 + cmk.XaGo.H / 2), x.Z0 - cmk.XaGo.B / 2, x.Y0 + cmk.XaGo.H / 2, x.Z0 + cmk.XaGo.B / 2);
                        var d0 = M(Math.Min(lung, t.Y0 - de), t.Z0); var d1 = M(Math.Max(lung, t.Y0 + de), t.Z1);
                        _daDat.Add(new Hop(d0.X, d0.Y, d1.X, d1.Y));
                    }
                // Vai cột, dầm cầu trục, ray
                foreach (var v in k.Vai)
                {
                    int hu = Math.Sign(v.YRay - v.YCot);
                    var c = cots.First(x => Math.Abs(x.Y - v.YCot) < 1);
                    double mat = v.YCot + hu * c.Td.H / 2, dau = mat + hu * v.ConSon;
                    Da("KC-BANMA", new[] { (mat, v.ZVai), (dau, v.ZVai), (dau, v.ZVai - v.ChieuCao * 0.5), (mat, v.ZVai - v.ChieuCao) });
                    var d = KC.DamCauTruc!;
                    double hd = d.H, bd = d.B;
                    Da("KC-DAMCT", new[] { (v.YRay - bd / 2, v.ZVai), (v.YRay + bd / 2, v.ZVai), (v.YRay + bd / 2, v.ZVai + d.Tf), (v.YRay + d.Tw / 2, v.ZVai + d.Tf), (v.YRay + d.Tw / 2, v.ZVai + hd - d.Tf), (v.YRay + bd / 2, v.ZVai + hd - d.Tf), (v.YRay + bd / 2, v.ZVai + hd), (v.YRay - bd / 2, v.ZVai + hd), (v.YRay - bd / 2, v.ZVai + hd - d.Tf), (v.YRay - d.Tw / 2, v.ZVai + hd - d.Tf), (v.YRay - d.Tw / 2, v.ZVai + d.Tf), (v.YRay - bd / 2, v.ZVai + d.Tf) });
                    double zr = v.ZVai + hd, hr = _m.QuyTacKienTruc.CauTruc.ChieuCaoRay;
                    ChuNhat("KC-DAMCT", v.YRay - (KC.Ray?.B ?? 100) / 2, zr, v.YRay + (KC.Ray?.B ?? 100) / 2, zr + hr);
                }
                // Trục, kích thước
                double vTruc = mongDay - 400;
                var doc = Luoi.TrucDocChinh.ToList();
                foreach (var t in doc) DauTruc(t.ToaDo, vTruc - 2.5 * _c.DauTruc.BanKinh * hh.TyLe, t.Ten, DinhCaoNhat(k) + 300);
                var ctY = new List<double>(doc.Select(t => t.ToaDo));
                foreach (var v in k.Vai) ctY.Add(v.YRay);
                if (day) KichThuoc(true, ctY, vTruc + 0 * hh.TyLe);
                KichThuoc(true, doc.Select(t => t.ToaDo).ToList(), vTruc - 1.0 * 7 * hh.TyLe + 0);
                // Cao độ bên trái
                var mocs = new List<(double Z, string T)> { (0, "±0.000 NỀN"), (KC.ZMatMong, $"{CaoDo(KC.ZMatMong)} MẶT MÓNG"), (KC.ZDayMong, $"{CaoDo(KC.ZDayMong)} ĐÁY MÓNG"), (Mai.CaoDoDinhCot, $"{CaoDo(Mai.CaoDoDinhCot)} ĐỈNH CỘT"), (Mai.DinhMai, $"{CaoDo(Mai.DinhMai)} ĐỈNH MÁI") };
                foreach (var ngc in NocGio(k).Take(1)) mocs.Add((ngc.ZDinh - Mai.DayMaiDung, $"{CaoDo(ngc.ZDinh - Mai.DayMaiDung)} ĐỈNH KÈO NÓC GIÓ"));
                foreach (var v in k.Vai.GroupBy(v => Math.Round(v.ZVai)).Select(g => g.First()))
                {
                    mocs.Add((v.ZVai, $"{CaoDo(v.ZVai)} VAI CỘT"));
                    var ctr = _m.CongTrinh.CauTruc[v.CauTruc];
                    mocs.Add((ctr.CaoDoDinhRay, $"{CaoDo(ctr.CaoDoDinhRay)} ĐỈNH RAY"));
                }
                if (_m.KienTruc.NhieuTang is { } ntm && KC.NhieuTang) foreach (var sn in ntm.San) mocs.Add((sn.Z, $"{CaoDo(sn.Z)} SÀN TẦNG {sn.Tang}"));
                mocs = mocs.GroupBy(x => Math.Round(x.Z)).Select(g => g.First()).OrderBy(x => x.Z).ToList();
                double uChu = -1800;
                double vTruoc = double.MinValue;
                foreach (var (z, t) in mocs)
                {
                    double vv = Math.Max(z, vTruoc + 4 * hh.TyLe);
                    MocCaoDoLech(y0, z, vv, t, uChu);
                    vTruoc = vv;
                }
                // Kích thước đứng bên phải: mặt móng – vai – đỉnh cột – đỉnh mái
                var ctz = new List<double> { KC.ZMatMong, Mai.CaoDoDinhCot, Mai.DinhMai, 0 };
                ctz.AddRange(NocGio(k).Take(1).Select(c => c.ZDinh - Mai.DayMaiDung));
                ctz.AddRange(k.Vai.Select(v => v.ZVai));
                if (_m.KienTruc.NhieuTang is { } ntz && KC.NhieuTang) ctz.AddRange(ntz.San.Select(x => x.Z));
                KichThuoc(false, ctz.Distinct().ToList(), B + 1600);
                if (!day) return;
                // Ghi chú tiết diện
                var cb = cots.First(); var cm = cots.FirstOrDefault(c => c.Loai == Core.CauHinh.LoaiCot.Giua);
                GhiChu($"Cột biên C1: {cb.Kc.TenTietDien}{(cb.Kc.ChiVatTangTren ? ", chỉ vát tầng trên cùng" : "")} ({cb.Td.NguonGoc})", cots.Last().Y, (KC.ZMatMong + Mai.CaoDoDinhCot) * 0.35);
                if (cm != null) GhiChu($"Cột giữa C2: {cm.Td.Ten}", cm.Y + cm.Td.H / 2, (KC.ZMatMong + Mai.CaoDoDinhCot) * 0.25);
                double yk = (Mai.Noc.FirstOrDefault(n => n > 0) + cots.Last().Y) / 2;
                if (yk <= 0) yk = B * 0.7;
                GhiChu(Thep ? $"Kèo: {KC.Keo.Ten} ({KC.Keo.NguonGoc})" : $"Dầm mái BTCT {KC.Keo.Ten} ({KC.Keo.NguonGoc}), gối {(KC.KeoKhopVoiCot ? "khớp" : "cứng")} lên cột", yk, (Mai.Zt(yk) + ZDuoi(yk)) / 2);
                if (Thep && KC.Nach != KC.Keo)
                {
                    double yn = cots.Last().Y - cots.Last().Td.H / 2 - KC.NachDai / 2;
                    GhiChu($"Nách khung vát h = {KC.Nach.H:0} → {KC.Keo.H:0}, dài {KC.NachDai:0}", yn, ZDuoi(yn));
                }
                if (KC.NhieuTang && _m.KienTruc.NhieuTang is { } ntg && ntg.San.Count > 0)
                {
                    var sn0 = ntg.San[0]; double yg = cots.Count > 1 ? (cots[0].Y + cots[1].Y) / 2 : B / 2;
                    GhiChu($"Dầm sàn chính {KC.DamChinhSan.Ten} ({(KC.DamSanCung ? "liên kết cứng" : "liên kết khớp")} với cột); sàn BTCT dày {KC.SanXuongDay:0} trên dầm phụ {KC.DamPhuSan.Ten}", yg, sn0.Z - KC.SanXuongDay - KC.DamChinhSan.H / 2);
                }
                if (NocGio(k).FirstOrDefault() is { } ng)
                    GhiChu($"Nóc gió: trụ, kèo nóc {ng.Thep.Ten}, xà gồ C{ng.CaoXaGo:0} đỡ tôn diềm{(_toNocGio.Contains("KC-") ? $"; chi tiết tờ {_toNocGio.Substring(_toNocGio.LastIndexOf("KC-", StringComparison.Ordinal))}" : "")}", ng.YTim + HinhNocGio.TimTru(ng), Mai.Zt(ng.YTim) + ng.Cao * 0.7);
                if (KC.ChanMai is { } cmg && cmg.TruDs.Where(t => !ChanMaiKc.TruHoi(t) && Math.Abs(t.X0 - k.X) < 1).OrderByDescending(t => t.Y0).FirstOrDefault() is { } tcm)
                    GhiChu($"Tường chắn mái: trụ {cmg.Tru.Ten} cao {tcm.ChieuDai:0}, bản đế {cmg.BanThep[0].QuyCach}, {ChanMaiKc.BuLongMoiTru} bu lông {cmg.BuLong[0].QuyCach}; xà gồ {cmg.XaGo.Ten} a ≤ {TuongChanMaiDinhVi.BuocXaGo:0}", tcm.Y0 + cmg.Tru.H / 2, tcm.Z0 + tcm.ChieuDai * 0.6);
                GhiChu($"Xà gồ {KC.XaGoMai.Ten}, a ≤ {KC.KhoangCachXaGoMai:0}", KC.XaGoMaiDs.OrderBy(x => Math.Abs(x.Y - B * 0.8)).First().Y, KC.XaGoMaiDs.OrderBy(x => Math.Abs(x.Y - B * 0.8)).First().Z + KC.XaGoMai.H);
                if (k.Vai.Count > 0)
                {
                    var v = k.Vai.OrderByDescending(x => x.YRay).First();
                    GhiChu($"Dầm cầu trục {KC.DamCauTruc!.Ten}; {KC.Ray?.Ten}", v.YRay, v.ZVai + KC.DamCauTruc.H * 0.6);
                    GhiChu($"Vai cột: công xôn {v.ConSon:0}, cao {v.ChieuCao:0}", v.YCot - Math.Sign(v.YRay - v.YCot) * -1 * cots.Last().Td.H / 2 + Math.Sign(v.YRay - v.YCot) * v.ConSon * 0.5, v.ZVai - v.ChieuCao * 0.6);
                }
                var ccb = cots.Last().Kc.ChanCot;
                GhiChu($"Chân cột {(KC.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp")}" + (ccb != null ? $": bản đế PL{ccb.BanDeDay:0}x{ccb.BanDeB:0}x{ccb.BanDeH:0}, {ccb.SoBuLong} bu lông neo M{ccb.DuongKinh:0} chôn {ccb.ChieuDaiNeo:0}" : " (cột đổ liền cổ móng)"), cots.Last().Y + cots.Last().Td.H / 2, KC.ZMatMong + 50);
                VeGhiChu(B + 3400, KC.ZDayMong, Mai.DinhMai, 52);
                // Ký hiệu chi tiết
                var c0 = cots.First();
                KyHieuCT(SoChiTietKc.ChanCot, c0.Kc.YChan - c0.Kc.TdChan.H / 2, KC.ZMatMong, _toChiTiet);
                KyHieuCT(SoChiTietKc.DinhCot, c0.Y - c0.Td.H / 2, Mai.Zt(c0.Y - c0.Td.H / 2), _toChiTiet);
                if (Mai.Noc.Count > 0) KyHieuCT(SoChiTietKc.DinhNoc, Mai.Noc[0], Mai.Zt(Mai.Noc[0]), _toChiTiet);
                var mn = k.MoiNoi.FirstOrDefault(y => !Mai.Noc.Any(n => Math.Abs(n - y) < 1));
                if (Thep && mn > 0) KyHieuCT(SoChiTietKc.MoiNoi, mn, ZDuoi(mn), _toChiTiet);
                var xg = KC.XaGoMaiDs.OrderBy(x => Math.Abs(x.Y - B * 0.3)).First();
                KyHieuCT(SoChiTietKc.XaGo, xg.Y, xg.Z + KC.XaGoMai.H, _toChiTiet);
                if (k.Vai.Count > 0) { var v = k.Vai.OrderBy(x => x.YRay).First(); KyHieuCT(SoChiTietKc.VaiCot, v.YRay, v.ZVai, _toChiTiet); }
            };
            return h;
        }

        private void MocCaoDoLech(double u, double z, double vChu, string nhan, double uChu)
        {
            string nhom = $"CD-{_h.X:0}-{z:0}";
            var p = M(u, z); var q = M(uChu, z); var qc = M(uChu, vChu);
            double hh = 1.6 * _s, b = 1.1 * _s;
            _to.Them(new DuongThang("KC-COTCAO-DAN", new Diem(q.X, p.Y), p) { Nhom = nhom });
            _to.Them(new DaTuyen("KC-COTCAO", new[] { q, new Diem(q.X - b, q.Y + hh), new Diem(q.X + b, q.Y + hh) }, true) { Nhom = nhom });
            if (Math.Abs(vChu - z) > 1) _to.Them(new DuongThang("KC-COTCAO", new Diem(q.X - b, q.Y + hh), new Diem(qc.X - b, qc.Y + hh)) { Nhom = nhom });
            Them(new Chu { Lop = "KC-COTCAO", NoiDung = nhan, ViTri = new Diem(qc.X - b - 0.8 * _s, qc.Y + hh), ChieuCao = G(2.0), CanLe = CanLe.PhaiDuoi, Nhom = nhom });
        }

        private sealed record CotVe(double Y, TietDienKc Td, Core.CauHinh.LoaiCot Loai, CotKc Kc);

        private List<CotVe> Cot(KhungNgangKc k) => k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).GroupBy(t => t.ViTri)
            .Select(g => { var tren = g.OrderByDescending(t => k.TimNut(t.NutCuoi).Z).First(); var n = k.TimNut(tren.NutCuoi); var c = KC.Cot.First(x => x.Cot.TrucDoc == g.Key && Math.Abs(x.Cot.Y - n.Y) < 1 && x.Cot.Loai != Core.CauHinh.LoaiCot.Hoi); return new CotVe(n.Y, tren.TietDienCuoi, c.Cot.Loai, c); })
            .OrderBy(c => c.Y).ToList();

        private Hinh HinhSoDo(KhungNgangKc k, int tl)
        {
            double B = RongNha;
            var h = new Hinh { Ten = $"SƠ ĐỒ TÍNH KHUNG {k.Ten}", TyLe = tl, U0 = -1500, U1 = B + 1500, V0 = KC.ZMatMong - 1500, V1 = k.Nut.Max(n => n.Z) + 1500, LeTrai = 10, LePhai = 10, LeDuoi = 20, LeTren = 6 };
            h.Ve = hh =>
            {
                // Vai cột đặt chữ trước, mã thanh và số nút sau tự tránh ra.
                foreach (var v in k.Vai)
                {
                    var n = k.TimNut(v.Nut);
                    Duong("KC-SODO", n.Y, n.Z, v.YRay, n.Z);
                    Cham("KC-SODO", v.YRay, n.Z, 0.4 * hh.TyLe);
                    // Chữ nằm phía ngoài điểm ray, không chen vào mã các đoạn cột ngắn trên dưới vai.
                    int phia = v.YRay >= n.Y ? 1 : -1;
                    Chu($"e={Math.Abs(v.LechTam):0}", v.YRay + phia * hh.TyLe, n.Z, 1.8, phia > 0 ? CanLe.TraiGiua : CanLe.PhaiGiua);
                }
                foreach (var t in k.Thanh)
                {
                    var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
                    Duong("KC-SODO", a.Y, a.Z, b.Y, b.Z);
                    double du = b.Y - a.Y, dv = b.Z - a.Z, l = Math.Sqrt(du * du + dv * dv);
                    double r = 0.9 * hh.TyLe;
                    if (t.KhopDau) Tron("KC-SODO", a.Y + du / l * 2 * r, a.Z + dv / l * 2 * r, r);
                    if (t.KhopCuoi) Tron("KC-SODO", b.Y - du / l * 2 * r, b.Z - dv / l * 2 * r, r);
                    // Mã thanh ở giữa, lệch sang trái/phải
                    double nu = -dv / l, nv = du / l;
                    if (nv < 0) { nu = -nu; nv = -nv; }
                    double um = (a.Y + b.Y) / 2, vm = (a.Z + b.Z) / 2;
                    // Cột: mã nằm hẳn bên trái, không đè lên nét cột. Đoạn cột rất ngắn (hai vai lệch cao độ): mã sang phải, phía trên chữ độ lệch vai.
                    if (Math.Abs(du) < 1 && l < 4 * hh.TyLe) Chu($"[{t.Ma}]", um + 1.2 * hh.TyLe, vm + 3.9 * hh.TyLe, 1.8, CanLe.TraiGiua);
                    else if (Math.Abs(nu) > 0.9) Chu($"[{t.Ma}]", um - 1.0 * hh.TyLe, vm, 1.8, CanLe.PhaiGiua);
                    else Chu($"[{t.Ma}]", um + nu * 2.5 * hh.TyLe, vm + nv * 2.5 * hh.TyLe, 1.8, CanLe.Giua);
                }
                foreach (var n in k.Nut)
                {
                    Cham("KC-SODO", n.Y, n.Z, 0.5 * hh.TyLe);
                    // Nhịp bên trái hẹp thì số nút sang phải, không đè mã dầm sàn của nhịp đó
                    bool nhipHep = k.Thanh.Any(t => t.Loai == LoaiThanhKhung.DamSan && t.NutCuoi == n.So && Math.Abs(n.Y - k.TimNut(t.NutDau).Y) / hh.TyLe < 14);
                    double ngang = (nhipHep ? 1.2 : -1.2) * hh.TyLe;
                    // Có nút khác ngay phía trên thì số nút này xuống dưới bên phải, chừa bên trái cho mã đoạn cột dưới
                    if (k.Nut.Any(m => Math.Abs(m.Y - n.Y) < 1 && m.Z > n.Z && m.Z - n.Z < 4 * hh.TyLe))
                        Chu(n.So.ToString(), n.Y + 1.2 * hh.TyLe, n.Z - 2.9 * hh.TyLe, 1.8, CanLe.TraiTren, kieu: "NX_TIEUDE");
                    else Chu(n.So.ToString(), n.Y + ngang, n.Z + 0.6 * hh.TyLe, 1.8, nhipHep ? CanLe.TraiDuoi : CanLe.PhaiDuoi, kieu: "NX_TIEUDE");
                    if (n.Goi == LienKetGoi.Ngam)
                    {
                        double w = 2.5 * hh.TyLe;
                        Duong("KC-SODO", n.Y - w, n.Z, n.Y + w, n.Z);
                        for (int i = 0; i <= 4; i++) { double u = n.Y - w + i * w / 2; Duong("KC-SODO", u, n.Z, u - 0.8 * hh.TyLe, n.Z - 0.8 * hh.TyLe); }
                    }
                    else if (n.Goi == LienKetGoi.Khop)
                    {
                        double w = 1.4 * hh.TyLe, d = 2.0 * hh.TyLe;
                        Da("KC-SODO", new[] { (n.Y, n.Z), (n.Y - w, n.Z - d), (n.Y + w, n.Z - d) });
                        Duong("KC-SODO", n.Y - 1.6 * w, n.Z - d, n.Y + 1.6 * w, n.Z - d);
                    }
                }
                KichThuoc(true, k.Nut.Where(n => n.Goi != null).Select(n => n.Y).Distinct().ToList(), KC.ZMatMong - 1000);
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var k = KC.KhungDienHinh;
            var hang = new List<string[]> { new[] { "PHẦN TỬ TÍNH", "NÚT", "TIẾT DIỆN ĐẦU → CUỐI", "L (mm)", "LIÊN KẾT" } };
            // Song ngữ, bảng dài: ghi tắt liên kết để mỗi thanh chỉ chiếm một dòng, chú giải nằm ở phần ghi chú.
            bool tat = k.Thanh.Count > 16 && Core.SongNgu.NgonNgu.DangDung != Core.SongNgu.NgonNguDich.Khong;
            foreach (var t in k.Thanh)
            {
                var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
                double l = Math.Sqrt((b.Y - a.Y) * (b.Y - a.Y) + (b.Z - a.Z) * (b.Z - a.Z));
                string lk = tat ? (t.KhopDau ? "K" : "C") + " – " + (t.KhopCuoi ? "K" : "C") : (t.KhopDau ? "khớp" : "cứng") + " – " + (t.KhopCuoi ? "khớp" : "cứng");
                hang.Add(new[] { $"[{t.Ma}]", $"{t.NutDau}–{t.NutCuoi}", t.Vat ? $"{t.TietDienDau.Ten} → {t.TietDienCuoi.Ten}" : t.TietDienDau.Ten, So(l, "0"), lk });
            }
            // Khung nhiều nhịp / nhiều tầng: dòng thấp hơn để các bảng vừa cột bảng của tờ.
            var ds = new List<BangChuanBi> { Bang($"BẢNG THANH KHUNG {k.Ten}", new double[] { 26, 16, 82, 20, 41 }, new[] { true, true, true, true, true }, hang, hHang: k.Thanh.Count > 30 ? 5.5 : null) };
            string Goi(LienKetGoi? g) => g == null ? "" : g == LienKetGoi.Ngam ? "ngàm" : "khớp";
            if (k.Nut.Count <= 24)
            {
                var nut = new List<string[]> { new[] { "NÚT", "Y (mm)", "Z (mm)", "GỐI", "MÔ TẢ" } };
                foreach (var n in k.Nut) nut.Add(new[] { n.So.ToString(), So(n.Y, "0"), So(n.Z, "0"), Goi(n.Goi), n.MoTa });
                ds.Add(Bang($"TOẠ ĐỘ NÚT KHUNG {k.Ten}", new double[] { 14, 26, 26, 18, 101 }, new[] { true, true, true, true, false }, nut, hHang: 5.5));
            }
            // Nhiều nút (khung nhiều nhịp, nhiều tầng): không đủ chỗ trên tờ – toạ độ nút xem thuyết minh / mô hình ETABS (ghi chú).
            var tdMoi = new Dictionary<string, TietDienKc>();
            foreach (var t in KC.KhungNgang.SelectMany(x => x.Thanh)) { tdMoi[t.TietDienDau.Ten] = t.TietDienDau; tdMoi[t.TietDienCuoi.Ten] = t.TietDienCuoi; }
            var td = new List<string[]> { new[] { "TIẾT DIỆN", "A (cm²)", "Ix (cm⁴)", "E (MPa)", "kg/m" } };
            foreach (var t in tdMoi.Values) td.Add(new[] { t.Ten, So(t.A / 100, "0.0"), So(t.Ix / 1e4, "0"), So(t.E, "0"), So(t.KgM, "0.0") });
            ds.Add(Bang(KC.TietDienDaTinh ? "ĐẶC TRƯNG TIẾT DIỆN (ĐÃ TÍNH)" : "ĐẶC TRƯNG TIẾT DIỆN (SƠ BỘ)", new double[] { 55, 30, 40, 30, 30 }, new[] { false, true, true, true, true }, td, hHang: 5.5));
            ds.Add(BangGhiChu(new[]
            {
                KC.GhiChuNguonTietDien,
                $"Chân cột {(KC.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp")}: {KC.CanCuChanCot}.",
                "Sơ đồ tính: nút trên đường tim cột / tim kèo; Y tính từ trục đầu, Z theo cao độ ±0.000. Vòng tròn nhỏ ở đầu thanh: khớp xoay trong mặt phẳng khung.",
                "Mã trong ngoặc vuông [K-A-B-1] là phần tử tính toán; mã cấu kiện gia công (C-A, K-A-B.1 …) xem tờ mặt đứng triển khai khung và tờ chi tiết cấu kiện.",
                $"Vòng tròn số: chi tiết liên kết, xem tờ {_toChiTiet}.",
            }.Concat(k.Nut.Count > 24 ? new[] { $"Toạ độ {k.Nut.Count} nút khung {k.Ten}: xem thuyết minh tính toán kết cấu và mô hình ETABS (.e2k) xuất kèm." } : Array.Empty<string>()).Concat(tat ? new[] { "Cột liên kết: C là liên kết cứng, K là liên kết khớp." } : Array.Empty<string>())));
            return ds;
        }
    }
}
