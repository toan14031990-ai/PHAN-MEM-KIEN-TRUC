using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ "MẶT BẰNG TỔNG THỂ": khu đất, hàng rào, nhà, đường nội bộ, bãi đỗ xe chữa cháy, cây xanh, kích thước, bảng diện tích sử dụng đất.
    /// Vẽ theo hệ mặt tiền (mặt đường ở phía dưới tờ), cùng hình với mô hình 3D vì cùng lấy từ <see cref="SanDuongDinhVi"/>.</summary>
    public sealed class MatBangTongThe : MatBangCoSo
    {
        public const string TenBanVe = "MẶT BẰNG TỔNG THỂ";
        private static readonly (byte, byte, byte) MauCo = (214, 232, 200), MauNhua = (232, 233, 235), MauLat = (240, 231, 214), MauNha = (250, 248, 240), MauDuongNgoai = (222, 222, 222);
        private static readonly int[] TyLeIn = { 200, 250, 300, 400, 500, 750, 1000 };
        private readonly SanDuongDinhVi _sd;

        /// <summary>Chỉ lập tờ này khi công trình bật phần sân đường, cảnh quan.</summary>
        public static bool CanLap(MoHinhDaDung m) => m.CongTrinh.KienTruc?.CanhQuan == true && SanDuongDinhVi.Dung(m) != null;

        public MatBangTongThe(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null) : base(m, c, tc) => _sd = SanDuongDinhVi.Dung(m) ?? throw new InvalidOperationException("Công trình chưa có nền nhà.");

        protected override string TieuDeTo => TenBanVe;
        protected override int? TangTrich => 1;
        protected override string KyHieuTo() => _tc.KyHieu ?? "";
        protected override IReadOnlyList<int> TyLeThu => TyLeIn.Select(_c.Quy).ToList();
        protected override Hop HopNha => new(_sd.X0, -SanDuongDinhVi.MepDuongNgoai, _sd.X1, _sd.Y1);
        private double Lop1 => _c.KichThuoc.KhoangCachLop; private const double CachHinh = 5;
        private double Vong => 2 * _c.DauTruc.BanKinh + 2;
        protected override double Chan(Phia phia, double s) => phia is Phia.Tren or Phia.Phai ? CachHinh + 4 + Vong : CachHinh + Lop1 + 4;
        public override IReadOnlyList<double> DuongCatUuTien => new[] { 0.0, _sd.Rong / 2, _sd.Rong };
        public override IReadOnlyList<double> DuongCatUuTienY => new[] { 0.0, _sd.Sau / 2, _sd.Sau };

        private void To(IEnumerable<Diem> p, (byte, byte, byte) mau) => _to.Them(new ToMau(MauMatNgoai.LopPhong, p, MauToMau.Dac) { MauRieng = mau });
        private void Vien(string lop, Hop h) => _to.Them(new DaTuyen(lop, DaGiac.TuHop(h), true));
        private void Net(string lop, double x0, double y0, double x1, double y1) => _to.Them(new DuongThang(lop, new Diem(x0, y0), new Diem(x1, y1)));
        private void Tron(string lop, Diem p, double r) => _to.Them(new DuongTron(lop, p, r));
        private static IEnumerable<Diem> D(IEnumerable<Diem3> p) => p.Select(q => new Diem(q.X, q.Y));
        private void Ghi(string s, Diem p, double co, double goc = 0, string kieu = "NX_CHU", string lop = "KT-CHU") => Them(new Chu { Lop = lop, NoiDung = s, ViTri = p, ChieuCao = Co(co) * _s, Goc = goc, CanLe = CanLe.Giua, KieuChu = kieu });
        private static readonly CultureInfo Vi = new("vi-VN");
        private static string Met(double mm) => (mm / 1000).ToString("0.##", Vi);
        private static string M2(double v) => v.ToString("#,##0.0", Vi);

        protected override void VeNoiDung()
        {
            var s = _sd;
            VeDuongNgoai();
            To(DaGiac.TuHop(new Hop(s.X0, s.Y0, s.X1, s.Y1)), MauNhua);
            foreach (var v in s.Vat.OfType<DaoSan>())
            {
                var trong = D(SanDuongDinhVi.BoGoc(v.Dinh, SanDuongDinhVi.RongVia)).ToList(); To(trong, MauCo);
                _to.Them(new DaTuyen("KT-NEN", D(SanDuongDinhVi.BoGoc(v.Dinh, 0)), true)); _to.Them(new DaTuyen("KT-MC-MANH", trong, true));
            }
            foreach (var t in s.Vat.OfType<TamSan>())
            {
                var h = new Hop(t.X0, t.Y0, t.X1, t.Y1);
                if (t.VatLieu is VatLieuSan.LatGach or VatLieuSan.LatDa) { To(DaGiac.TuHop(h), MauLat); Vien("KT-MC-MANH", h); }
                else if (t.VatLieu == VatLieuSan.SonTrang) { if (h.Rong > h.Cao) Net("KT-MC-MANH", h.XMin, h.Tam.Y, h.XMax, h.Tam.Y); else Net("KT-MC-MANH", h.Tam.X, h.YMin, h.Tam.X, h.YMax); }
            }
            VeNha();
            foreach (var q in s.Bai) VeBai(q);
            foreach (var v in s.Vat.OfType<VatDat>()) VeVat(v);
            VeRao();
            VeSoHangMuc();
            VeKichThuoc();
        }

        /// <summary>Đường ngoài hàng rào chỉ để định hướng, vị trí thật theo khu đất.</summary>
        private void VeDuongNgoai()
        {
            var s = _sd; double a = -SanDuongDinhVi.LeDuongNgoai, b = -SanDuongDinhVi.MepDuongNgoai, ho = SanDuongDinhVi.RongCong / 2 + 3000, tim = (a + b) / 2;
            To(DaGiac.TuHop(new Hop(s.X0, b, s.X1, a)), MauDuongNgoai); To(DaGiac.TuHop(new Hop(s.TimCong - ho, a, s.TimCong + ho, s.Y0)), MauDuongNgoai);
            Net("KT-NEN", s.X0, a, s.TimCong - ho, a); Net("KT-NEN", s.TimCong + ho, a, s.X1, a); Net("KT-NEN", s.X0, b, s.X1, b);
            Net("KT-NEN", s.TimCong - ho, a, s.TimCong - ho, s.Y0); Net("KT-NEN", s.TimCong + ho, a, s.TimCong + ho, s.Y0);
            Net("KT-NEN-KHE", s.X0, tim, s.X1, tim);
            Ghi("ĐƯỜNG NGOÀI HÀNG RÀO (THEO THỰC TẾ KHU ĐẤT)", new Diem(s.Rong / 2, (tim + b) / 2), 2.5, 0, "NX_TIEUDE");
        }

        private void VeNha()
        {
            var s = _sd; int n = _m.KienTruc.NhieuTang?.SoTang ?? 1; var k = s.KhoiNha[0]; bool dung = k.Cao > k.Rong; double g = dung ? 90 : 0; const double CoTen = 5;
            string ten = TenNha.ToUpper(Vi) + (n > 1 ? $" {n} TẦNG" : ""), phu = $"{Met(k.Rong)} × {Met(k.Cao)} m, cao {Met(_m.KienTruc.Mai.DinhMai)} m";
            Diem Dong(double d) => dung ? new Diem(k.Tam.X - d, k.Tam.Y) : new Diem(k.Tam.X, k.Tam.Y + d);
            // Chừa chỗ tên nhà và số hạng mục, nét gạch không cắt qua chữ.
            double w = Math.Max(DoDacChu.ChieuRong(ten, Co(CoTen) * _s), DoDacChu.ChieuRong(phu, Co(2.5) * _s)) * 1.1 + 5 * _s, cao = 15 * _s; var ho = Hop.TuTamVaKichThuoc(k.Tam, dung ? cao : w, dung ? w : cao); var so = ViTriSoNha(k);
            foreach (var h in s.KhoiNha)
            {
                To(DaGiac.TuHop(h), MauNha); Vien("KT-KYHIEU", h);
                foreach (var m in DaGiac.TruLo(DaGiac.TuHop(h), new[] { ho, new Hop(so.X - 3.5 * _s, so.Y - 3.5 * _s, so.X + 3.5 * _s, so.Y + 3.5 * _s) }))
                { var b = Hop.BaoQuanh(m); if (b.Rong > 0.3 * _s && b.Cao > 0.3 * _s) _to.Them(new ToMau("KT-HATCH", m, MauToMau.GachCheo) { TyLeMau = 6 * _sIn }); }
            }
            foreach (var c in PhuKienMau.Canopy(_m, _c))
            {
                Diem2 a = c.Tam + c.Huong * (-c.Dai / 2), b = c.Tam + c.Huong * (c.Dai / 2) + c.PhapTuyen * c.Vuon;
                Vien("KT-TUONG-TREN", Hop.BaoQuanh(new[] { s.Doi(a.X, a.Y), s.Doi(b.X, b.Y) }));
            }
            if (_m.KienTruc.NhieuTang?.DocXe is { } dx)
                foreach (var d in dx.Doan) Vien("KT-RAM", s.Doi(new Hop(Math.Min(d.X0, d.X1), dx.Y0, Math.Max(d.X0, d.X1), dx.Y1)));
            // Mũi tên lối vào: cửa xe và cửa chính.
            foreach (var (tam, trong) in LoiVao())
            {
                var p = s.Doi(tam.X, tam.Y); double nx = trong.X * s.Ux.X + trong.Y * s.Ux.Y, ny = trong.X * s.Uy.X + trong.Y * s.Uy.Y; VeTamGiac("KT-KYHIEU", new Diem(p.X - nx * 0.3 * _s, p.Y - ny * 0.3 * _s), nx, ny, 2.4 * _s);
            }
            Ghi(ten, Dong(3.4 * _s), CoTen, g, "NX_TIEUDE"); Ghi(phu, Dong(-3.4 * _s), 2.5, g);
        }

        private static Diem ViTriSoNha(Hop k) => new(k.Tam.X, k.YMin + Math.Min(9000, k.Cao * 0.2));
        private string TenNha => _m.CongTrinh.LaNhaVanPhong ? "Nhà văn phòng" : "Nhà xưởng";

        private IEnumerable<(Diem2 Tam, Diem2 Trong)> LoiVao()
        {
            foreach (var c in _m.KienTruc.Cua.Where(c => c.LaCuaXe && c.Tang == 1 && c.Tuong != null)) yield return (new Diem2(c.Tam.X, c.Tam.Y), new Diem2(c.PhapTuyenTrong.X, c.PhapTuyenTrong.Y));
            if (_m.KienTruc.GopLoiVao() is { } l) yield return (new Diem2(l.Tam.X, l.Tam.Y), new Diem2(l.PhapTuyenTrong.X, l.PhapTuyenTrong.Y));
        }

        /// <summary>Tam giác đặc, mũi tại <paramref name="mui"/> chỉ theo hướng (dx, dy).</summary>
        private void VeTamGiac(string lop, Diem mui, double dx, double dy, double c) =>
            _to.Them(new ToMau(lop, new[] { mui, new Diem(mui.X - dx * c - dy * c * 0.45, mui.Y - dy * c + dx * c * 0.45), new Diem(mui.X - dx * c + dy * c * 0.45, mui.Y - dy * c - dx * c * 0.45) }, MauToMau.Dac));

        private Hop HopBai(BaiChuaChay q) => q.Ngang ? new Hop(q.X, q.Y, q.X + q.Dai, q.Y + SanDuongDinhVi.RongBaiChuaChay) : new Hop(q.X, q.Y, q.X + SanDuongDinhVi.RongBaiChuaChay, q.Y + q.Dai);
        private void VeBai(BaiChuaChay q)
        {
            var h = HopBai(q); Vien("KT-CHIULUA", h); string nd = $"BÃI ĐỖ XE CHỮA CHÁY {Met(SanDuongDinhVi.RongBaiChuaChay)} × {Met(q.Dai)} m";
            double w = DoDacChu.ChieuRong(nd, Co(2.5) * _s) + 3 * _s; var ho = q.Ngang ? Hop.TuTamVaKichThuoc(h.Tam, w, 4 * _s) : Hop.TuTamVaKichThuoc(h.Tam, 4 * _s, w);
            foreach (var m in DaGiac.TruLo(DaGiac.TuHop(h), new[] { ho })) { var b = Hop.BaoQuanh(m); if (b.Rong > 0.3 * _s && b.Cao > 0.3 * _s) _to.Them(new ToMau("KT-CHIULUA", m, MauToMau.GachCheo) { TyLeMau = 2 * _sIn }); }
            Ghi(nd, h.Tam, 2.5, q.Ngang ? 0 : 90, "NX_TIEUDE", "KT-CHIULUA");
        }

        private void VeVat(VatDat v)
        {
            var p = new Diem(v.X, v.Y);
            switch (v.Loai)
            {
                case LoaiVatSan.Cay: VeCay(p, v.Ten == "Bụi" ? 700 : v.Ten == "Cây tán hẹp" ? 1700 : 3300, v.Ten != "Bụi"); break;
                case LoaiVatSan.Xe:
                    var h = Hop.TuTamVaKichThuoc(p, 1850, 4600); Vien("KT-MC-MANH", h); Vien("KT-MC-MANH", new Hop(h.XMin + 200, h.YMin + 900, h.XMax - 200, h.YMax - 1400)); break;
                case LoaiVatSan.Den: Tron("KT-KYHIEU-LOP", p, 0.6 * _s); Net("KT-KYHIEU-LOP", p.X, p.Y, p.X + (v.Goc == 180 ? -1 : 1) * 1.8 * _s, p.Y); break;
                case LoaiVatSan.BienChuaChay: VeBien(p); break;
                case LoaiVatSan.CotCo or LoaiVatSan.CotCoToQuoc: Tron("KT-KYHIEU-LOP", p, 250); break;
                case LoaiVatSan.MuiTen: double c = v.Goc == 180 ? -1 : 1; Net("KT-LOIXE", p.X, p.Y - c * 1500, p.X, p.Y + c * 1500); VeTamGiac("KT-LOIXE", new Diem(p.X, p.Y + c * 2600), 0, c, 1400); break;
                case LoaiVatSan.NhaDeXe:
                    var q = _sd.NhaXe!.Value; var n = new Hop(q.X, q.Y, q.X + q.Sau, q.Y + q.Dai); To(DaGiac.TuHop(n), MauNha); Vien("KT-NEN", n);
                    for (double y = q.Y + 3000; y < n.YMax - 1; y += 3000) Net("KT-MC-MANH", n.XMin, y, n.XMax, y);
                    break;
            }
        }
        private void VeCay(Diem p, double r, bool tan) { Tron("KT-GHICHU", p, r); if (!tan) return; Net("KT-GHICHU", p.X - r * 0.6, p.Y, p.X + r * 0.6, p.Y); Net("KT-GHICHU", p.X, p.Y - r * 0.6, p.X, p.Y + r * 0.6); }
        private void VeBien(Diem p) => _to.Them(new ToMau("KT-CHIULUA", DaGiac.TuHop(Hop.TuTamVaKichThuoc(p, 1.3 * _s, 1.3 * _s)), MauToMau.Dac));

        private void VeRao()
        {
            var s = _sd; var r = s.Rao; double tr = s.TimCong - SanDuongDinhVi.RongCong / 2, ph = s.TimCong + SanDuongDinhVi.RongCong / 2, bv = tr - SanDuongDinhVi.DaiBienCong - SanDuongDinhVi.DaiNhaBaoVe;
            _to.Them(new DaTuyen("KT-RANHDAT", DaGiac.TuHop(new Hop(s.X0, s.Y0, s.X1, s.Y1)), true));
            _to.Them(new DaTuyen("KT-TUONG", new[] { new Diem(bv, r.YMin), new Diem(r.XMin, r.YMin), new Diem(r.XMin, r.YMax), new Diem(r.XMax, r.YMax), new Diem(r.XMax, r.YMin), new Diem(ph, r.YMin) }, false));
            To(DaGiac.TuHop(s.NhaBaoVe), MauNha); Vien("KT-KYHIEU", s.NhaBaoVe);
            Vien("KT-NEN", new Hop(tr - SanDuongDinhVi.DaiBienCong + 150, r.YMin - 500, tr, r.YMin + 500));
            Net("KT-CUA-KHUAT", tr, r.YMin, ph, r.YMin); Net("KT-CUA-KHUAT", s.NhaBaoVe.XMax, r.YMin, tr - SanDuongDinhVi.DaiBienCong + 150, r.YMin);
        }

        // ───────────────────────────── số hạng mục, bảng ─────────────────────────────

        private List<(string Ten, string QuyMo, double? DienTich, Diem? ViTri)> HangMuc()
        {
            var s = _sd; var dt = s.DienTich(); int n = _m.KienTruc.NhieuTang?.SoTang ?? 1; var k = s.KhoiNha[0]; double nuaCong = SanDuongDinhVi.RongCong / 2, tamTr = (s.NgoaiTruoc - SanDuongDinhVi.DaiTruoc) / 2;
            var ds = new List<(string, string, double?, Diem?)>
            {
                (TenNha + (s.KhoiNha.Count > 1 ? ", khối văn phòng" : ""), $"{n} tầng", dt.Nha, ViTriSoNha(k)),
                ("Nhà bảo vệ", $"{Met(SanDuongDinhVi.RongNhaBaoVe)} × {Met(SanDuongDinhVi.SauNhaBaoVe)} m", dt.NhaBaoVe, new Diem(s.NhaBaoVe.XMin - 4.5 * _s, s.NhaBaoVe.Tam.Y + 2000)),
            };
            if (s.NhaXe is { } q) ds.Add(("Nhà để xe", $"{Met(q.Sau)} × {Met(q.Dai)} m", dt.NhaXe, new Diem(q.X + q.Sau / 2, q.Y + q.Dai / 2)));
            var sanDon = s.Vat.OfType<TamSan>().FirstOrDefault(t => t.Ten == "Sân đón lát đá");
            ds.Add(("Đường nội bộ, sân nhựa", $"đường rộng {Met(SanDuongDinhVi.RongDuong)} m", dt.Nhua, new Diem(s.TimCong - nuaCong - 6000, tamTr + 1700)));
            ds.Add(("Sân đón, vỉa hè lát", "", dt.Lat, sanDon == null ? null : new Diem(sanDon.X1 - 3.5 * _s, (sanDon.Y0 + sanDon.Y1) / 2 - 1500)));
            ds.Add(("Thảm cỏ, cây xanh, bó vỉa", $"{s.Vat.OfType<VatDat>().Count(v => v.Loai == LoaiVatSan.Cay && v.Ten != "Bụi")} cây", dt.Co, new Diem(s.TimCong - nuaCong - 9000, s.NgoaiTruoc - 3 * _s)));
            if (dt.Khac > 0.05) ds.Add(("Sân sát nhà, dốc xe", "", dt.Khac, null));
            ds.Add(("Bãi đỗ xe chữa cháy", $"tổng dài {Met(s.Bai.Sum(b => b.Dai))} m", null, null));
            if (s.SoODo > 0) ds.Add(("Bãi đỗ xe con", $"{s.SoODo} chỗ {Met(SanDuongDinhVi.RongODo)} × {Met(SanDuongDinhVi.DaiODo)} m", null, new Diem(s.ODoTu + s.SoODo * SanDuongDinhVi.RongODo + 3.2 * _s, s.NgoaiTruoc - SanDuongDinhVi.DaiODo / 2)));
            ds.Add(("Cổng chính, cổng xếp", $"rộng {Met(SanDuongDinhVi.RongCong)} m", null, new Diem(s.TimCong, s.Y0 - 2000)));
            ds.Add(("Cột cờ", "3 cột", null, new Diem(s.TimCong + nuaCong + 2600 + 900 + 3.4 * _s, s.Y0 + 8200)));
            return ds;
        }

        private void VeSoHangMuc()
        {
            int i = 0;
            foreach (var h in HangMuc()) { i++; if (h.ViTri is not { } p) continue; double r = 2.7 * _s; To(Enumerable.Range(0, 24).Select(k => new Diem(p.X + r * Math.Cos(k * Math.PI / 12), p.Y + r * Math.Sin(k * Math.PI / 12))), (255, 255, 255)); Tron("KT-CHITIET", p, r); Ghi(i.ToString(), p, 2.5, 0, "NX_TIEUDE"); }
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var s = _sd; double W = _c.KhungTen.Rong; var tam = new ToGiay(new ToBanVe(), _c); var dt = s.DienTich();
            var b1 = new BangChuanBi { TieuDe = "HẠNG MỤC, DIỆN TÍCH SỬ DỤNG ĐẤT", CoHangTieuDe = true, Cot = new() { new(0.08 * W, true), new(0.36 * W), new(0.28 * W), new(0.16 * W, true), new(0.12 * W, true) } };
            b1.Hang.Add(new[] { "SỐ", "HẠNG MỤC", "QUY MÔ", "m²", "%" }); int i = 0;
            foreach (var h in HangMuc()) b1.Hang.Add(new[] { (++i).ToString(), h.Ten, h.QuyMo, h.DienTich is double v ? M2(v) : "–", h.DienTich is double v2 ? (v2 / dt.KhuDat * 100).ToString("0.0", Vi) : "–" });
            b1.Hang.Add(new[] { "", "Khu đất", $"{Met(s.X1 - s.X0)} × {Met(s.Y1 - s.Y0)} m", M2(dt.KhuDat), "100" });
            b1.Hang.Add(new[] { "", "Mật độ xây dựng", "", M2(dt.XayDung), dt.MatDo.ToString("0.0", Vi) });

            var kh = new BangChuanBi { TieuDe = "KÝ HIỆU", Cot = new() { new(0.12 * W, true), new(0.38 * W), new(0.12 * W, true), new(0.38 * W) } };
            kh.Hang.Add(new[] { "", "Ranh khu đất", "", "Hàng rào" }); kh.Hang.Add(new[] { "", "Bãi đỗ xe chữa cháy", "", "Biển báo bãi đỗ xe" }); kh.Hang.Add(new[] { "", "Cây xanh", "", "Đèn đường" }); kh.Hang.Add(new[] { "", "Lối vào nhà", "", "Mái đón" });
            kh.VeO = (hg, c, x, y, w, h) =>
            {
                if (c % 2 != 0) return; var o = _to.TuGiay(x + w / 2, y + h / 2); double n = 0.35 * w * _s, k = 0.3 * h * _s;
                switch (hg * 2 + c / 2)
                {
                    case 0: Net("KT-RANHDAT", o.X - n, o.Y, o.X + n, o.Y); break; case 1: Net("KT-TUONG", o.X - n, o.Y, o.X + n, o.Y); break;
                    case 2: var b = Hop.TuTamVaKichThuoc(o, 2 * n, 2 * k); Vien("KT-CHIULUA", b); _to.Them(new ToMau("KT-CHIULUA", DaGiac.TuHop(b), MauToMau.GachCheo) { TyLeMau = 2 * _sIn }); break;
                    case 3: VeBien(o); break; case 4: VeCay(o, k, true); break;
                    case 5: Tron("KT-KYHIEU-LOP", new Diem(o.X - 0.8 * _s, o.Y), 0.6 * _s); Net("KT-KYHIEU-LOP", o.X - 0.8 * _s, o.Y, o.X + _s, o.Y); break;
                    case 6: VeTamGiac("KT-KYHIEU", new Diem(o.X, o.Y + 1.2 * _s), 0, 1, 2.4 * _s); break; case 7: Vien("KT-TUONG-TREN", Hop.TuTamVaKichThuoc(o, 2 * n, 1.4 * k)); break;
                }
            };

            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } }; double cot = _m.KienTruc.Nen.CotNgoaiNha;
            string Cot(double z) => (z / 1000).ToString("+0.000;-0.000;±0.000", CultureInfo.InvariantCulture);
            var dong = new List<string>
            {
                $"Kích thước ghi bằng mm. Cốt sân {Cot(cot)}, mặt đường {Cot(cot + SanDuongDinhVi.CaoNhua)}, đỉnh bó vỉa {Cot(cot + SanDuongDinhVi.CaoVia)} so với cốt nền nhà ±0.000.",
                "Ranh đất, hướng nhà, đường ngoài hàng rào là giả định của phần mềm. Phải lập lại theo trích lục, chỉ giới xây dựng và quy hoạch của khu đất trước khi dùng để xin phép.",
                $"Bãi đỗ xe chữa cháy rộng {Met(SanDuongDinhVi.RongBaiChuaChay)} m, tổng dài {Met(s.Bai.Sum(q => q.Dai))} m, cần {Met(s.CanBai)} m theo {s.BangBai} QCVN 06:2022/BXD (nhà nhóm {s.NhomNha}, không sprinkler). Mép bãi cách tường {(_m.CongTrinh.LaNhaVanPhong ? Met(SanDuongDinhVi.DaiTruoc + SanDuongDinhVi.LeBai) : "không quá " + Met(SanDuongDinhVi.CachTuongToiDa))} m, giữa bãi và nhà không trồng cây (6.2.7). Bố trí sơ bộ, hồ sơ PCCC phải kiểm tra lại.",
                $"Kết cấu mặt đường tạm tính: bê tông nhựa C12,5 dày {SanDuongDinhVi.DayNhuaTren / 10:0} cm, C19 dày {SanDuongDinhVi.DayNhuaDuoi / 10:0} cm, cấp phối đá dăm dày {SanDuongDinhVi.DayCapPhoiTren / 10:0} cm và {SanDuongDinhVi.DayCapPhoiDuoi / 10:0} cm. Thiết kế thật theo tải trọng xe và nền đất.",
                "Chưa thể hiện cấp thoát nước, điện và cao độ san nền ngoài nhà.",
            };
            for (int j = 0; j < dong.Count; j++) gc.Hang.Add(new[] { (j + 1) + ".", dong[j] });
            var ds = new List<BangChuanBi> { b1, kh, gc };
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b == gc ? 5.5 : 7);
            return ds;
        }

        // ───────────────────────────── kích thước ─────────────────────────────

        private void VeKichThuoc()
        {
            var s = _sd; double d = CachHinh * _s, l = Lop1 * _s; var h = HopNha; const double gan = 1; var kn = s.KhoiNha.Aggregate((a, b) => a.Gop(b));
            List<double> Gon(params double[] v) => v.OrderBy(x => x).Aggregate(new List<double>(), (a, x) => { if (a.Count == 0 || x - a[a.Count - 1] > gan) a.Add(x); return a; });
            ChuoiKichThuoc(Phia.Duoi, Gon(s.X0, s.NgoaiTrai, s.TrongTrai, kn.XMin, kn.XMax, s.TrongPhai, s.NgoaiPhai, s.X1), h.YMin - d); ChuoiKichThuoc(Phia.Duoi, new List<double> { s.X0, s.X1 }, h.YMin - d - l);
            ChuoiKichThuoc(Phia.Trai, Gon(s.Y0, s.NgoaiTruoc, -SanDuongDinhVi.DaiTruoc, kn.YMin, kn.YMax, s.TrongSau, s.NgoaiSau, s.Y1), h.XMin - d); ChuoiKichThuoc(Phia.Trai, new List<double> { s.Y0, s.Y1 }, h.XMin - d - l);
            // Trục đầu và trục cuối của nhà: định vị nhà trong khu đất.
            double r = _c.DauTruc.BanKinh * _s; bool ngangDoc = Math.Abs(s.Ux.X) > 0.5;
            List<(string Ten, double V)> Bien(List<Truc> t, bool ngang) => new[] { t.First(), t.Last() }.Select(q => (q.Ten, ngang ? s.Doi(q.ToaDo, 0) : s.Doi(0, q.ToaDo))).Select(q => (q.Ten, ngang == ngangDoc ? q.Item2.X : q.Item2.Y)).OrderBy(q => q.Item2).ToList();
            var dung = Bien((ngangDoc ? Luoi.TrucNgangChinh : Luoi.TrucDocChinh).ToList(), ngangDoc); var nam = Bien((ngangDoc ? Luoi.TrucDocChinh : Luoi.TrucNgangChinh).ToList(), !ngangDoc);
            foreach (var (ten, x) in dung) { Net("KT-TRUC", x, kn.YMax - 6 * _s, x, h.YMax + d + 4 * _s); VeVongTruc(new Diem(x, h.YMax + d + 4 * _s + r), ten, r, 180); }
            foreach (var (ten, y) in nam) { Net("KT-TRUC", kn.XMax - 6 * _s, y, h.XMax + d + 4 * _s, y); VeVongTruc(new Diem(h.XMax + d + 4 * _s + r, y), ten, r, 90); }
            ChuoiKichThuoc(Phia.Tren, dung.Select(q => q.V).ToList(), h.YMax + d); ChuoiKichThuoc(Phia.Phai, nam.Select(q => q.V).ToList(), h.XMax + d);
        }
    }
}
