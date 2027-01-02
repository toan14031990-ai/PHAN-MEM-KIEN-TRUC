using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Sinh tờ "MẶT BẰNG KIẾN TRÚC" (toàn xưởng, tầng 1) hoặc mặt bằng một tầng của khối văn phòng, từ cùng mô hình kiến trúc.</summary>
    public sealed partial class MatBangKienTruc : MatBangCoSo
    {
        public const string TenBanVe = "MẶT BẰNG KIẾN TRÚC";
        public const string LopMaCua = "KT-CUA-TEN";

        private readonly int? _tangVp;
        private readonly ThuVienCua _tv;
        private readonly string _toThongKe;

        /// <param name="tangVanPhong">Bỏ trống: mặt bằng toàn xưởng. Có giá trị: mặt bằng tầng đó của khối văn phòng (phóng to, có kích thước trong nhà).</param>
        /// <param name="kyHieuToThongKe">Ký hiệu tờ thống kê cửa để ghi chú dẫn chiếu.</param>
        public MatBangKienTruc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null, ThuVienCua? tv = null, int? tangVanPhong = null, string kyHieuToThongKe = "")
            : base(m, c, tc)
        {
            _tangVp = tangVanPhong; _tv = (tv ?? ThuVienCua.MacDinh()).VoiBlockCua(m); _toThongKe = kyHieuToThongKe;
            if (tangVanPhong != null && (m.KienTruc.VanPhong == null || m.CongTrinh.KhoiVanPhong == null))
                throw new ArgumentException("Công trình không có khối văn phòng.");
        }

        private MoHinhKienTruc KT => _m.KienTruc;
        private bool LaVp => _tangVp != null;
        private int Tang => _tangVp ?? TangXuong ?? 1;
        public static string TenToVanPhong(int tang) => $"MẶT BẰNG TẦNG {tang} KHỐI VĂN PHÒNG";

        protected override string TieuDeTo => TieuDeThay ?? (_tangVp is int t ? TenToVanPhong(t) : LaTangTren ? TenToTangXuong(Tang, NT!.ZTang(Tang)) : NT != null ? TenBanVe + " TẦNG 1" : TenBanVe);

        // ── Mốc 12: tờ dẫn xuất (mặt bằng rà soát) dùng lại mặt bằng kiến trúc, thay tên, thêm bảng và lớp phủ ──
        /// <summary>Tên tờ thay cho tên mặc định (vd "MẶT BẰNG RÀ SOÁT THOÁT NẠN").</summary>
        public string? TieuDeThay { get; set; }
        /// <summary>Bảng thêm, xếp trước các bảng của mặt bằng: tiêu đề, độ rộng cột (mm giấy, cột đầu căn giữa), các hàng (hàng đầu là tiêu đề cột).</summary>
        public List<(string TieuDe, double[] Rong, List<string[]> Hang)> BangThem { get; } = new();
        /// <summary>Vẽ thêm sau nội dung mặt bằng, toạ độ mô hình (mm thật); dùng ToBanVe.Giay(mm giấy) để đổi cỡ chữ.</summary>
        public Action<ToBanVe>? VeThem { get; set; }
        protected override ThongTinHinh? HinhCuaTo => new(LoaiHinhVe.MatBang, Tang, default);
        protected override string KyHieuTo() => _tc.KyHieu ?? (string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.MaHoSo) ? "" : _m.CongTrinh.ThongTin.MaHoSo + "-") + (_tangVp is int t ? $"KT-{t + 2:00}" : LaTangTren ? $"KT-02.{Tang}" : "KT-02");
        protected override int TyLeInLonNhat => LaVp ? 100 : base.TyLeInLonNhat;
        protected override IReadOnlyList<int> TyLeUuTien => LaVp ? new[] { 50, 100 } : _c.TyLeUuTien;

        private Hop? _hopVp;
        private Hop HopVp
        {
            get
            {
                if (_hopVp is Hop h) return h;
                var (x0, y0, x1, y1) = KT.VanPhong!.Value;
                double Le(Func<TuongDinhVi, bool> tren, bool bien) => bien ? BaoChe : KT.Tuong.Where(w => w.Loai == LoaiTuong.VanPhong && tren(w)).Select(w => w.Day / 2).DefaultIfEmpty(110).Max();
                var hop = new Hop(
                    x0 - Le(w => !w.Ngang && Math.Abs(w.Dau.X - x0) < 1, x0 < 1), y0 - Le(w => w.Ngang && Math.Abs(w.Dau.Y - y0) < 1, y0 < 1),
                    x1 + Le(w => !w.Ngang && Math.Abs(w.Dau.X - x1) < 1, x1 > DaiNha - 1), y1 + Le(w => w.Ngang && Math.Abs(w.Dau.Y - y1) < 1, y1 > RongNha - 1));
                _hopVp = hop;
                return hop;
            }
        }

        protected override Hop HopNha => LaVp ? HopVp : HopNhaCoVp;

        private double NgoaiNhaToiDa => Math.Max(NgoaiDocXe, KT.Nen.Ram.Select(r => r.Bien.Max(p => KhoangRaNgoai(p))).DefaultIfEmpty(0).Max());
        private double KhoangRaNgoai(Diem2 p) => Math.Max(Math.Max(KT.Nen.XMin - p.X, p.X - KT.Nen.XMax), Math.Max(KT.Nen.YMin - p.Y, p.Y - KT.Nen.YMax));
        /// <summary>Tam cấp nhô ra ngoài hộp nhà bao nhiêu (mm), để đẩy kích thước ra ngoài, không cắt qua bậc.</summary>
        private double TamCapRaNgoai
        {
            get
            {
                var h = HopNha;
                return KT.TamCap.SelectMany(t => t.Bien).Select(p => Math.Max(Math.Max(h.XMin - p.X, p.X - h.XMax), Math.Max(h.YMin - p.Y, p.Y - h.YMax))).DefaultIfEmpty(0).Max();
            }
        }
        /// <summary>Tam cấp, cánh cửa mở ra ngoài ở một phía của khối văn phòng (mm thật): chuỗi kích thước phía đó lùi ra ngoài chúng.</summary>
        private (double TamCap, double Canh) NhoRa(Phia phia)
        {
            var h = HopNha;
            double Ra(Diem2 p) => phia switch { Phia.Duoi => h.YMin - p.Y, Phia.Tren => p.Y - h.YMax, Phia.Trai => h.XMin - p.X, _ => p.X - h.XMax };
            double tc = Tang != 1 ? 0 : KT.TamCap.SelectMany(t => t.Bien).Select(Ra).DefaultIfEmpty(0).Max();
            double canh = KT.CuaTang(Tang).Where(c => c.Loai != LoaiCua.CuaTroi && c.HuongMo == HuongMoCua.RaNgoai && TrongVung(c.Tam, c.Day + 10))
                .Select(c => Ra(c.Tam - c.PhapTuyenTrong * (c.Day / 2 + (c.HaiCanh ? c.Rong / 2 : c.Rong)))).DefaultIfEmpty(0).Max();
            return (Math.Max(0, tc), Math.Max(0, canh));
        }
        private double D0(double s, Phia? phia = null) => LaVp ? Math.Max(_c.KichThuoc.KhoangCachDenNha, phia is Phia ph && NhoRa(ph) is var nr ? Math.Max(nr.TamCap > 0 ? nr.TamCap / s + 10 : 0, nr.Canh > 0 ? nr.Canh / s + 4 : 0) : 0)
            : Math.Max(_c.MatBang.KhoangCachDenNha, Math.Max(Math.Max((KT.Nen.RongViaHe + KT.Nen.RongRanh) / s + 7, NgoaiNhaToiDa / s + (NgoaiDocXe > 0 ? 7 : 3)), TamCapRaNgoai > 0 ? TamCapRaNgoai / s + 7 : 0));
        private double DaiKyHieu => _tc.Gon ? 7 : 14;

        /// <summary>Phía trên và bên phải không có đầu trục, dim: chỉ chừa chỗ cho đoạn trục vượt, vỉa hè, ram, dốc xe, cánh cửa.</summary>
        private double ChanVuot(Phia phia, double s) => Math.Max(Math.Max(phia == Phia.Phai ? _c.MatBang.TrucVuotPhai : _c.MatBang.TrucVuotTren, ThangMai is { } t && (phia == Phia.Phai ? t.Ra.X : t.Ra.Y) > 0.5 ? ChoThangMai.Nho / s + 3 : 0),
            Math.Max(Math.Max((KT.Nen.RongViaHe + KT.Nen.RongRanh) / s + 7, NgoaiNhaToiDa / s + (NgoaiDocXe > 0 ? 7 : 3)), TamCapRaNgoai > 0 ? TamCapRaNgoai / s + 7 : 0));

        protected override double Chan(Phia phia, double s)
        {
            if (LaVp) return D0(s, phia) + 2 * _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2;
            if (phia is Phia.Tren or Phia.Phai) return ChanVuot(phia, s) + 2 + DaiKyHieu;
            return D0(s) + _c.MatBang.KhoangCachLop + _c.MatBang.KhoangCachDenDauTruc + (phia == Phia.Trai ? ThemDauTrucTrai : 0) + 2 * _c.DauTruc.BanKinh + 2 + DaiKyHieu;
        }

        private bool TrongVung(Diem2 p, double du = 1) { var h = HopNha; return p.X >= h.XMin - du && p.X <= h.XMax + du && p.Y >= h.YMin - du && p.Y <= h.YMax + du; }

        protected override void VeNoiDung()
        {
            TaoKhoiCot();
            foreach (var n in KT.ThongKeCua) _to.Khoi[ThuVienCua.TenKhoi(n.Ma)] = _tv.TaoKhoi(n, CaoCatCua);
            VeMauPhong();
            if (!LaVp && !LaTangTren) VeNen();
            VeNhieuTang();
            VeTuong();
            VeVungNhanDang();
            if (!LaVp && !LaTangTren) VeKheNhiet();
            VeCot(coMa: false, loc: c => TrongVung(new Diem2(c.X, c.Y), 300));
            VeCua();
            VeTenSanDo();
            VeChanKhungCong();
            VeThangLenMai();
            if (Tang == 1) VeTamCap();
            VeThietBiVeSinh();
            // Kích thước trong nhà vẽ TRƯỚC tên phòng: tên phòng tự dời tránh đường kích thước (phòng hẹp 4 m ở văn phòng 24 m sâu).
            if (LaVp) VeKichThuocTrong();
            VePhongVaThang();
            // Nhà nhiều tầng: cầu trục chạy dưới mái nên vẽ ở mặt bằng tầng trên cùng.
            if (!LaVp && Tang == (_m.CongTrinh.KhoiNha.LaNhieuTang ? _m.CongTrinh.KhoiNha.NhieuTang!.SoTang : 1)) VeCauTruc();
            if (!LaVp && !LaTangTren) VeNhanCuaTroi();
            if (LaVp) VeLuoiTrucVaKichThuocVanPhong(); else VeLuoiTrucTheoMau();
            VeCacCotCao();
            VeCauThang();
            if (!LaVp) VeTenTang();
            if (!LaVp) VeKyHieuCatDung();
            if (!LaVp && !_tc.Gon) VeChuRam();
            VeTenThangMai();
            VeHuongBac();
            VeThem?.Invoke(_to);
        }

        private static Diem D(Diem2 p) => new(p.X, p.Y);

        // ───────────────────────────── nền, ngoài nhà ─────────────────────────────

        private void VeNen()
        {
            var n = KT.Nen;
            // Các đoạn vỉa hè/rãnh bị ram dốc ngắt: tính theo từng cạnh của hình chữ nhật lệch ra ngoài.
            void VongLech(double d, bool ngatRam)
            {
                var canh = new[]
                {
                    (A: new Diem2(n.XMin - d, n.YMin - d), B: new Diem2(n.XMax + d, n.YMin - d)),
                    (A: new Diem2(n.XMax + d, n.YMin - d), B: new Diem2(n.XMax + d, n.YMax + d)),
                    (A: new Diem2(n.XMax + d, n.YMax + d), B: new Diem2(n.XMin - d, n.YMax + d)),
                    (A: new Diem2(n.XMin - d, n.YMax + d), B: new Diem2(n.XMin - d, n.YMin - d)),
                };
                foreach (var (a, b) in canh)
                {
                    var huong = (b - a).DonVi; double dai = (b - a).DoDai;
                    var lo = new List<(double, double)>();
                    if (ngatRam)
                        foreach (var r in n.Ram)
                        {
                            // Ram nằm trên cạnh này nếu cạnh ngoài ram song song và cắt đường lệch.
                            var ts = r.Bien.Select(p => (p - a).Nhan(huong)).ToList();
                            var ns = r.Bien.Select(p => Math.Abs((p - a).Nhan(huong.Xoay90))).ToList();
                            if (ns.Min() < 1 || ns.Max() < d - 1) { }
                            bool cat = r.Bien.Any(p => (p - a).Nhan(huong.Xoay90) > 1) && r.Bien.Any(p => (p - a).Nhan(huong.Xoay90) < -1) || ns.Max() > d && ns.Min() < 1;
                            if (cat && ts.Max() > 0 && ts.Min() < dai) lo.Add((ts.Min(), ts.Max()));
                        }
                    var dac = TuongDinhVi.CacDoanDac(dai, lo);
                    foreach (var (p, q) in dac) _to.Them(new DuongThang("KT-NEN", D(a + huong * p), D(a + huong * q)));
                    foreach (var (p, q) in lo) _to.Them(new DuongThang("KT-NEN-KHE", D(a + huong * Math.Max(0, p)), D(a + huong * Math.Min(dai, q))));
                }
            }
            if (_c.MatBang.VeViaHe) VongLech(n.RongViaHe, true);
            if (_c.MatBang.VeViaHe && n.RongRanh > 0) VongLech(n.RongViaHe + n.RongRanh, true);

            foreach (var r in n.Ram)
            {
                VeRam(r);
            }
            if (_c.MatBang.VeKheNen) foreach (var (a, b) in n.KheCoGian) _to.Them(new DuongThang("KT-NEN-KHE", D(a), D(b)));
        }

        /// <summary>Tam cấp trước cửa chính văn phòng: đường bao, mép các bậc, mũi tên "LÊN", ghi số bậc.</summary>
        /// <summary>Hai chân khung cổng mặt tiền bị mặt phẳng cắt đi qua.</summary>
        private void VeChanKhungCong()
        {
            if (Tang != 1 || LaVp || MatTien.Dung(_m, _c) is not { } mt) return;
            var w = KT.Tuong.First(t => t.Loai == LoaiTuong.BaoChe && t.Truc == mt.Truc && t.PhapTuyenTrong.Nhan(mt.Ra) < -0.9);
            var g = w.MatNgoaiTai(0);
            foreach (var (s, s1, v) in mt.ChanDat().Select(q => (q.S0, q.S1, mt.Nho)).Concat(mt.Tru.Select(q => (q.S0, q.S1, MatTien.TruNho))))
            {
                var a = mt.Ra.Y != 0 ? new Diem2(s, g.Y) : new Diem2(g.X, s); var d = mt.Ra.Y != 0 ? new Diem2(s1 - s, 0) : new Diem2(0, s1 - s);
                _to.Them(new DaTuyen("KT-MD-KHUNG", new[] { a, a + d, a + d + mt.Ra * v, a + mt.Ra * v }.Select(D), true));
            }
        }

        private void VeTamCap()
        {
            foreach (var tc in KT.TamCap)
            {
                _to.Them(new DaTuyen("KT-NEN", tc.Bien.Select(D), true));
                var a = tc.Bien[0]; var b = tc.Bien[1];
                var ra = tc.HuongLen * -1;
                for (int i = 0; i < tc.SoBac; i++)
                {
                    double d = tc.SauChieuNghi + i * tc.RongBac;
                    _to.Them(new DuongThang("KT-NEN", D(a + ra * d), D(b + ra * d)));
                }
                var giua = (a + b) * 0.5;
                double sau = tc.SauChieuNghi + tc.SoBac * tc.RongBac;
                MuiTen("KT-NEN", giua + ra * (sau - 100), giua + ra * (tc.SauChieuNghi * 0.4));
                var doc = (b - a).DonVi;
                bool dung = Math.Abs(doc.Y) > 0.5;
                // Tỷ lệ nhỏ: dòng chữ dài hơn bậc, dời ra ngoài cho khỏi mã cửa hai bên.
                Chu Ghi(double cach) => new() { Lop = "KT-NEN", NoiDung = $"TAM CẤP {tc.SoBac} BẬC h={tc.CaoBac:0}, b={tc.RongBac:0}", ViTri = D(giua + ra * (sau + cach * _s)),
                    ChieuCao = Co(2.0) * _s, CanLe = CanLe.Giua, Goc = dung ? 90 : 0 };
                // Nhà văn phòng: hàng kích thước sát tam cấp, ghi tên ở bên phải bậc.
                if (_m.CongTrinh.LaNhaVanPhong && !dung)
                {
                    var g0 = Ghi(0); double nua = (b - a).DoDai / 2 + (DoDacChu.ChieuRong(g0.NoiDung, Co(2.0)) / 2 + 6) * _s; // qua khỏi đường trục cạnh bậc
                    g0.ViTri = D(giua + new Diem2(1, 0) * nua + ra * (sau - 1.5 * _s));
                    if (!_daDat.Any(h => h.Cat(DoDacChu.HopBao(g0)))) { Them(g0); continue; }
                }
                double c = 2.6; while (c < 9 && _daDat.Any(h => h.Cat(DoDacChu.HopBao(Ghi(c))))) c += 0.4;
                Them(Ghi(c < 9 ? c : 2.6));
            }
        }

        private void MuiTen(string lop, Diem2 tu, Diem2 den)
        {
            _to.Them(new DuongThang(lop, D(tu), D(den)));
            var u = (den - tu).DonVi; var n = u.Xoay90;
            double l = 1.8 * _s, r = 0.6 * _s;
            var dinh = new[] { den, den - u * l + n * r, den - u * l - n * r };
            _to.Them(new ToMau(lop, dinh.Select(D), MauToMau.Dac));
        }

        // ───────────────────────────── tường ─────────────────────────────

        private (MauToMau Mau, double KhoangCach, string Lop) KieuTo(VatLieuCat v) => v switch
        {
            VatLieuCat.GachDac => (MauToMau.GachCheo, BuocHatchGach, "KT-TUONG-HATCH"),
            VatLieuCat.GachRong => (MauToMau.GachCheo, 1.4 * _sIn, "KT-TUONG-HATCH"),
            VatLieuCat.Block => (MauToMau.LuoiCheo, 1.2 * _sIn, "KT-TUONG-HATCH"),
            VatLieuCat.ThachCao => (MauToMau.GachCheo, 2.5 * _sIn, "KT-TUONG-HATCH"),
            _ => (MauToMau.Dac, 1, "KT-TUONG-PANEL"),
        };

        private IEnumerable<TuongDinhVi> TuongVe => KT.TuongTang(Tang).Where(w => !LaVp || TrongVung((w.Dau + w.Cuoi) * 0.5, w.Day + 1) || CatVung(w) != null);

        /// <summary>Đoạn [ta, tb] của tường nằm trong vùng vẽ (mặt bằng văn phòng chỉ lấy phần trong khối văn phòng).</summary>
        private (double A, double B)? CatVung(TuongDinhVi w)
        {
            if (!LaVp) return (0, w.ChieuDai);
            var h = HopNha;
            double k = w.KhoangCachPhapTuyen(D2(h.Tam));
            var tam = w.Dau;
            if (w.Ngang ? (tam.Y < h.YMin - 1 || tam.Y > h.YMax + 1) : (tam.X < h.XMin - 1 || tam.X > h.XMax + 1)) return null;
            double s0 = w.Ngang ? h.XMin : h.YMin, s1 = w.Ngang ? h.XMax : h.YMax;
            double a = w.ThamSo(w.Ngang ? new Diem2(s0, tam.Y) : new Diem2(tam.X, s0)), b = w.ThamSo(w.Ngang ? new Diem2(s1, tam.Y) : new Diem2(tam.X, s1));
            double lo = Math.Max(0, Math.Min(a, b)), hi = Math.Min(w.ChieuDai, Math.Max(a, b));
            return hi > lo + 1 ? (lo, hi) : null;
        }

        protected override IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => (theoX ? Luoi.TrucNgang : Luoi.TrucDoc).Select(t => t.ToaDo);
        private static Diem2 D2(Diem p) => new(p.X, p.Y);

        private void VeTuong()
        {
            foreach (var w in TuongVe)
            {
                if (CatVung(w) is not (double ta, double tb)) continue;
                var (dauVao, cuoiRa) = GiaoTuong(w, KT.TuongTang(Tang));
                ta = Math.Max(ta, dauVao); tb = Math.Min(tb, cuoiRa);
                var lo = KT.Cua.Where(c => c.Tuong == w && c.Tang == Tang && c.CatTuong(CaoCatCua)).Select(c => c.KhoangMo);
                var n = w.PhapTuyenTrong;
                foreach (var (a0, b0) in TuongDinhVi.CacDoanDac(w.ChieuDai, lo))
                {
                    double a = Math.Max(a0, ta), b = Math.Min(b0, tb);
                    if (b <= a + 1) continue;
                    if (w.VatLieu == VatLieuCat.Ton)
                    {
                        _to.Them(new DuongThang("KT-TUONG-TON", D(w.DiemTai(a)), D(w.DiemTai(b))));
                        continue;
                    }
                    var bien = new[] { w.DiemTai(a) - n * (w.Day / 2), w.DiemTai(b) - n * (w.Day / 2), w.DiemTai(b) + n * (w.Day / 2), w.DiemTai(a) + n * (w.Day / 2) }.Select(D).ToList();
                    if (w.Loai == LoaiTuong.BaoChe && w.CaoXay > 0)
                    {
                        // Tường bao theo mẫu: hai nét, tô gạch 45°; nét tôn/panel cách mép ngoài 50 mm.
                        _to.Them(new ToMau("KT-TUONG-HATCH", bien, MauToMau.GachCheo) { TyLeMau = BuocHatchGach });
                        _to.Them(new DaTuyen("KT-TUONG-BAO", bien, true) { DoiTuong = w });
                        if (w.PhanTren != LoaiTamBaoChe.Khong)
                            _to.Them(new DuongThang("KT-TUONG-BAO-TON", D(w.DiemTai(a) - n * (w.Day / 2 - 50)), D(w.DiemTai(b) - n * (w.Day / 2 - 50))));
                        continue;
                    }
                    var (mau, kc, lop) = KieuTo(w.VatLieu);
                    // Tường thấp hơn mặt phẳng cắt: chỉ nhìn thấy từ trên, không tô vật liệu.
                    if (w.Loai != LoaiTuong.VachNgan || w.CaoXay >= KT.CaoMatPhangCat || w.TangDen > w.TangTu) _to.Them(new ToMau(lop, bien, mau) { TyLeMau = kc });
                    _to.Them(new DaTuyen(w.VatLieu switch { VatLieuCat.Panel => "KT-VACH-PANEL", VatLieuCat.ThachCao => "KT-VACH-KHAC", _ => "KT-TUONG" }, bien, true) { DoiTuong = w });
                }
            }
        }

        /// <summary>Đoạn tường còn vẽ sau khi cắt hai đầu tại mặt bức tường vuông góc chạy suốt qua đó (giao chữ T):
        /// hai mảng hatch không chồng lên nhau. Góc chữ L để nguyên.</summary>
        internal static (double A, double B) GiaoTuong(TuongDinhVi w, IEnumerable<TuongDinhVi> ds)
        {
            double a = 0, b = w.ChieuDai;
            foreach (var v in ds)
            {
                if (v == w || v.Ngang == w.Ngang || v.VatLieu == VatLieuCat.Ton) continue;
                double t = w.ThamSo(v.Dau), n = v.Day / 2, q = v.ThamSo(w.Dau);
                if (q < w.Day / 2 - 1 || q > v.ChieuDai - w.Day / 2 + 1) continue;
                if (Math.Abs(t) <= n + 1) a = Math.Max(a, t + n);
                else if (Math.Abs(t - w.ChieuDai) <= n + 1) b = Math.Min(b, t - n);
            }
            return b > a + 1 ? (a, b) : (0, w.ChieuDai);
        }

        // ───────────────────────────── phòng, thang ─────────────────────────────

        private void VePhongVaThang()
        {
            var tbVs = HopThietBiVs().ToList();
            foreach (var r in KT.Phong.Where(p => p.Tang == Tang && TrongVung(p.Tam)))
            {
                double w = (r.X1 - r.X0) / _s - 2, h = (r.Y1 - r.Y0) / _s - 2;
                string ten = r.Ten.ToUpperInvariant();
                string dt = "S = " + r.DienTich.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + " m²";
                double c1 = _c.CoChu.TenPhong, c2 = Co(c1 * 0.8);
                double rong = Math.Max(DoDacChu.ChieuRong(ten, c1, true), DoDacChu.ChieuRong(dt, c2));
                bool xoay = rong > w && h > 1.1 * w; // phòng gần vuông: xoay chữ không rộng hơn bao nhiêu mà dễ chạm chữ phòng bên
                // Khổ nhỏ không thu chữ dưới cỡ ghi chú của khổ đó.
                double coNho = _c.HeSoGiay == 1 ? _c.KhungTen.CoChuNhoNhat : _c.CoChu.GhiChu;
                double cho = xoay ? h : w;
                if (rong > cho) { double k = Math.Max(0.7, cho / rong); c1 = Math.Max(coNho, c1 * k); c2 = Math.Max(coNho, c2 * k); }
                // Phòng nông (WC, kho nhỏ ở tỷ lệ 1:200): hai dòng tên + diện tích phải lọt chiều sâu phòng, nếu không chữ tràn sang phòng bên.
                double g = ToGiay.HoHaiDong(c1, c2), sau = xoay ? w : h, coMin = coNho;
                bool motDong = false;
                if (c1 + c2 + 2 * g > sau && sau > 0)
                {
                    double k = sau / (c1 + c2 + 2 * g);
                    if (c2 * k >= coMin) { c1 *= k; c2 *= k; g *= k; }
                    else
                    {
                        // Không đủ chỗ cho hai dòng ở cỡ chữ tối thiểu: gộp một dòng "TÊN – S = … m²".
                        motDong = true;
                        ten = ten + " – " + dt;
                        c1 = Math.Max(coMin, Math.Min(c1, sau - 0.6));
                        double r1 = DoDacChu.ChieuRong(ten, c1, true);
                        if (r1 > cho && c1 * cho / r1 >= coMin) c1 *= cho / r1;
                    }
                }
                var tam = r.Tam;
                // Tránh tâm phòng trùng cửa sổ/cột: chữ đặt ở tâm; hành lang hẹp thì xoay theo chiều dài.
                var u = xoay ? new Diem2(-1, 0) : new Diem2(0, 1);
                // Dời dọc chiều dài phòng nếu tâm vướng mã cửa / chữ đã đặt (vd hành lang hẹp có cửa hai bên).
                var doc = xoay ? new Diem2(0, 1) : new Diem2(1, 0);
                double dai = xoay ? (r.Y1 - r.Y0) : (r.X1 - r.X0);
                Chu c1Chu = null!, c2Chu = null!; int tot = int.MaxValue; double diem = double.MaxValue;
                double gioiHan = Math.Max(0, (dai / _s - DoDacChu.ChieuRong(ten, c1, true) - 2) / 2) * _s;
                double ngangHan = motDong ? 0 : Math.Max(0, (sau - c1 - c2 - 2 * g) / 2 - 0.5) * _s;
                // Thử lưới vị trí quanh tâm phòng: trước hết không đè chữ, đường kích thước, thiết bị; sau đó không để đường trục chạy qua chữ; rồi gần tâm nhất.
                // Phòng nông vẫn vướng thì chỉ ghi tên (diện tích có trong bảng phòng).
                var trucX = TrucNgangVe.Select(t => t.ToaDo).ToList(); var trucY = TrucDocVe.Select(t => t.ToaDo).ToList();
                // Hết chỗ cho hai dòng (mã cụm cửa lối vào nằm giữa sảnh nông): thử lại chỉ với tên phòng, như phòng nông.
                void ThuViTri(bool motDong, double ngangHan)
                {
                    var bienThe = from nd in motDong ? new[] { ten, r.Ten.ToUpperInvariant() } : new[] { ten } from j in Enumerable.Range(0, 13) from i in Enumerable.Range(0, 17) select (nd, i, j);
                    foreach (var (nd, i, j) in bienThe)
                    {
                        double k = (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * 0.05 * dai, v = (j % 2 == 0 ? 1 : -1) * ((j + 1) / 2) / 6.0 * ngangHan;
                        if (Math.Abs(k) > gioiHan + 1e-6 || j > 0 && ngangHan < 0.5 * _s) continue;
                        var p = tam + doc * k + u * v;
                        var a1 = motDong
                            ? new Chu { Lop = "KT-PHONG", NoiDung = nd, ViTri = D(p), ChieuCao = c1 * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Goc = xoay ? 90 : 0 }
                            : new Chu { Lop = "KT-PHONG", NoiDung = ten, ViTri = D(p + u * (g * _s)), ChieuCao = c1 * _s, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE", Goc = xoay ? 90 : 0 };
                        var a2 = motDong ? null : new Chu { Lop = "KT-PHONG", NoiDung = dt, ViTri = D(p - u * (g * _s)), ChieuCao = c2 * _s, CanLe = CanLe.GiuaTren, Goc = xoay ? 90 : 0 };
                        var h1 = DoDacChu.HopBao(a1).No(0.5 * _s); var h2 = a2 == null ? (Hop?)null : DoDacChu.HopBao(a2).No(0.5 * _s);
                        bool Cham(Hop o) => o.Cat(h1) || (h2 is Hop hh && o.Cat(hh));
                        int n = _daDat.Count(Cham) + tbVs.Count(Cham);
                        var bao = h2 is Hop hb ? h1.Gop(hb) : h1;
                        int truc = trucX.Count(x => x > bao.XMin && x < bao.XMax) + trucY.Count(y => y > bao.YMin && y < bao.YMax);
                        double d = 1e6 * n + 1e3 * truc + (Math.Abs(k) + Math.Abs(v)) / _s + (nd == ten ? 0 : 1e5);
                        if (d < diem) { diem = d; tot = n; c1Chu = a1; c2Chu = a2!; }
                    }
                }
                ThuViTri(motDong, ngangHan);
                if (tot > 0 && !motDong && r.ThietBiWc == null) ThuViTri(true, Math.Max(0, (sau - c1) / 2 - 0.5) * _s);
                if (tot > 0 && r.ThietBiWc != null && TenPhongWc(r, coNho, tbVs.Concat(ChiTietWc.HopKhoangDem(new[] { r }, KT.Tuong)).ToList()) is { } gon) { c1Chu = gon; c2Chu = null!; tot = 0; }
                // Phòng nhỏ trên hình tổng thể khổ nhỏ: chữ không lọt giữa các mã cửa thì để tên ở mặt bằng riêng của khối văn phòng.
                if (tot > 0 && KT.VanPhong != null && !LaVp && _c.HeSoGiay != 1) continue;
                Them(c1Chu);
                if (c2Chu != null) Them(c2Chu);
            }
        }

        /// <summary>Tên phòng vệ sinh đặt lọt lối đi giữa các thiết bị; diện tích đã ghi ở tờ chi tiết thiết bị vệ sinh. Không lọt thì ghi ngay trước cửa phòng.</summary>
        private Chu? TenPhongWc(PhongDinhVi r, double co, List<Hop> thietBi)
        {
            var (x0, y0, x1, y1) = BoTriKienTruc.LongThongThuy(r, KT.Tuong);
            Chu Tao(Diem2 p, bool dung) => new() { Lop = "KT-PHONG", NoiDung = r.Ten.ToUpperInvariant(), ViTri = D(p), ChieuCao = co * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Goc = dung ? 90 : 0 };
            bool Trong(Hop h) => !_daDat.Any(o => o.Cat(h)) && !thietBi.Any(o => o.Cat(h));
            var tam = new Diem2((x0 + x1) / 2, (y0 + y1) / 2);
            foreach (var p in from i in Enumerable.Range(1, 19) from j in Enumerable.Range(1, 19) let q = new Diem2(x0 + (x1 - x0) * i / 20, y0 + (y1 - y0) * j / 20) orderby (q - tam).DoDai select q)
                foreach (bool dung in new[] { false, true })
                {
                    var c = Tao(p, dung); var h = DoDacChu.HopBao(c);
                    if (h.XMin >= x0 && h.XMax <= x1 && h.YMin >= y0 && h.YMax <= y1 && Trong(h)) return c;
                }
            bool cuaTren = tam.Y < _m.LuoiTruc.ChieuRong / 2;
            for (double k = 2; k < 12; k += 0.5)
            {
                var c = Tao(new Diem2(tam.X, cuaTren ? r.Y1 + k * _s : r.Y0 - k * _s), false);
                if (Trong(DoDacChu.HopBao(c))) return c;
            }
            return null;
        }

        /// <summary>Cầu thang (mốc 4): vẽ đủ bậc, đường cắt, mũi tên; ô thang chưa có thang vẫn để trống như mốc 2.
        /// Gọi sau kích thước trong nhà và cốt cao độ để chữ của thang tránh chữ đã đặt.</summary>
        private void VeCauThang()
        {
            var dsThang = KT.CauThang.Where(c => TrongVung(TamThang(c))).ToList();
            foreach (var ct in dsThang)
            {
                bool chan = ct.TangChan == Tang;
                bool dinh = ct.TangDinh == Tang && !dsThang.Any(x => x.Ma == ct.Ma && x.TangChan == Tang);
                if (!chan && !dinh) continue;
                var ht = new HinhThang(_to, D, _s, _daDat, _c.Co);
                if (NT?.Buong.FirstOrDefault(b => b.Ma == ct.Ma) is { } bt)
                {
                    ht.MatBangTheoMau(ct, chan, KT.CaoMatPhangCat, coDuoi: Tang > 1, tenKhoi: $"THANG {ct.Ma}-T{Tang}");
                    VeTenThang(bt);
                    continue;
                }
                ht.MatBang(ct, chan, KT.CaoMatPhangCat, soBac: true);
                if (ToChiTietThang.TryGetValue(ct.Ma, out var to) && LaVp)
                {
                    var h = ct.HopBao; double d = 3.5 * _s;
                    var tam = TamThang(ct);
                    // Dẫn chiếu ngắn, chỉ đặt chỗ không đè tường: trong ô thang, hoặc ngoài cửa buồng.
                    string dan = $"XEM TỜ {to}"; double nuaW = DoDacChu.ChieuRong(dan, _c.Co(1.8)) / 2 * _s, nuaH = 1.2 * _c.Co(1.8) * _s;
                    var cho = from dy in new[] { h.Y1 - d, h.Y0 + d, h.Y1 + d, h.Y0 - d, h.Y1 + 2 * d, h.Y0 - 2 * d } from dx in new[] { 0.0, -0.2, 0.2, -0.3, 0.3 } select new Diem2(tam.X + dx * (h.X1 - h.X0), dy);
                    ht.DatChu(dan, cho.Where(p => !DeTuong(new Hop(p.X - nuaW, p.Y - nuaH, p.X + nuaW, p.Y + nuaH))), 1.8);
                }
            }
            foreach (var t in KT.OThang)
            {
                if (dsThang.Count(c => c.TrongVanPhong) > 0 || Tang < t.TangTu || Tang > t.TangDen || !TrongVung(new Diem2((t.X0 + t.X1) / 2, (t.Y0 + t.Y1) / 2))) continue;
                double e = 120;
                var hop = new[] { new Diem(t.X0 + e, t.Y0 + e), new Diem(t.X1 - e, t.Y0 + e), new Diem(t.X1 - e, t.Y1 - e), new Diem(t.X0 + e, t.Y1 - e) };
                _to.Them(new DaTuyen("KT-THANG", hop, true));
                var tam = new Diem2((t.X0 + t.X1) / 2, (t.Y0 + t.Y1) / 2);
                double ch = Co(2.2) * _s;
                double w = (t.X1 - t.X0 - 2 * e) / _s - 2;
                string a = "Ô THANG BỘ", b = "XEM CHI TIẾT THANG";
                double rong = DoDacChu.ChieuRong(b, Co(2.2));
                bool xoay = rong > w && (t.Y1 - t.Y0) > (t.X1 - t.X0);
                if (rong > (xoay ? (t.Y1 - t.Y0 - 2 * e) / _s - 2 : w)) ch *= Math.Max(0.7, (xoay ? (t.Y1 - t.Y0 - 2 * e) / _s - 2 : w) / rong);
                var u = xoay ? new Diem2(-1, 0) : new Diem2(0, 1);
                Them(new Chu { Lop = "KT-THANG", NoiDung = a, ViTri = D(tam + u * (0.6 * _s)), ChieuCao = ch, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE", Goc = xoay ? 90 : 0 });
                Them(new Chu { Lop = "KT-THANG", NoiDung = b, ViTri = D(tam - u * (0.6 * _s)), ChieuCao = Co(2.2 * 0.85) * _s, CanLe = CanLe.GiuaTren, Goc = xoay ? 90 : 0 });
            }
        }

        /// <summary>Hộp chữ có chạm tường nào của tầng không.</summary>
        private bool DeTuong(Hop h) => TuongVe.Any(w =>
        {
            double n = w.Day / 2;
            return new Hop(Math.Min(w.Dau.X, w.Cuoi.X) - (w.Ngang ? 0 : n), Math.Min(w.Dau.Y, w.Cuoi.Y) - (w.Ngang ? n : 0), Math.Max(w.Dau.X, w.Cuoi.X) + (w.Ngang ? 0 : n), Math.Max(w.Dau.Y, w.Cuoi.Y) + (w.Ngang ? n : 0)).Cat(h);
        });

        private static Diem2 TamThang(CauThangDinhVi c) { var h = c.HopBao; return new Diem2((h.X0 + h.X1) / 2, (h.Y0 + h.Y1) / 2); }

        /// <summary>Mã thang → ký hiệu tờ chi tiết cầu thang, để ghi dẫn chiếu trên mặt bằng.</summary>
        public Dictionary<string, string> ToChiTietThang { get; set; } = new();

        // ───────────────────────────── cửa ─────────────────────────────

        /// <summary>Cao độ cắt để vẽ cửa: cửa sổ đặt trên tường xây (bậu tới 1,6 m) vẫn vẽ như bị cắt, giống bản vẽ mẫu.</summary>
        private double CaoCatCua => Math.Max(KT.CaoMatPhangCat, 1601);

        private void VeCua()
        {
            double ch = _c.CoChu.MaCua * _s;
            // Cột cửa chồng nhau (cửa dưới, louver, cửa trên cùng vị trí): ghi một nhãn gộp "CS6/LV1/CS7". Cụm cửa kính lối vào cũng một nhãn ở cửa đi.
            var nhomCho = KT.CuaTang(Tang).Where(c => c.Loai != LoaiCua.CuaTroi && TrongVung(c.Tam, c.Day))
                .GroupBy(c => c.LaLoiVao ? (double.MaxValue, 0) : (Math.Round(c.Tam.X / 10), Math.Round(c.Tam.Y / 10))).ToList();
            var nhanGop = new Dictionary<CuaDinhVi, string?>();
            foreach (var g in nhomCho)
            {
                var ds = g.OrderBy(c => c.CaoDoBau).ThenBy(c => c.LaCuaDi ? 0 : 1).ToList();
                nhanGop[ds[0]] = string.Join("/", ds.Select(c => c.Ma).Distinct());
                foreach (var c in ds.Skip(1)) nhanGop[c] = null;
            }
            foreach (var c in KT.CuaTang(Tang).Where(c => c.Loai != LoaiCua.CuaTroi && TrongVung(c.Tam, c.Day)))
            {
                string? ma = nhanGop.TryGetValue(c, out var mg) ? mg : c.Ma;
                var y = c.Huong.Xoay90;
                bool latY = y.Nhan(c.PhapTuyenTrong) < 0;
                if (c.HuongMo == HuongMoCua.RaNgoai) latY = !latY;
                // Cửa sổ, louver nằm trên cao ngay trên một cửa đã vẽ: chỉ ghi mã trong nhãn gộp.
                if (ma != null || c.CatTuong(CaoCatCua)) _to.Them(new ChenKhoi
                {
                    Lop = ThuVienCua.LopChen(c.Loai), TenKhoi = ThuVienCua.TenKhoi(c.Ma), ViTri = D(c.Tam), Goc = Math.Atan2(c.Huong.Y, c.Huong.X) * 180 / Math.PI,
                    LatX = c.BanLe == BanLeCua.Phai, LatY = latY, DoiTuong = c,
                });

                // Lối vào từ trên cao: tam giác đỏ phía trong nhà, đỉnh chỉ hướng vào.
                if (c.LaLoiVaoTrenCao)
                {
                    double canh = 2.6 * _s; var n0 = c.PhapTuyenTrong; var chan = c.Tam + n0 * (c.Day / 2 + 0.6 * _s);
                    _to.Them(new ToMau(HinhDungCoSo.LopLoiVao, new[] { D(chan - c.Huong * (canh / 2)), D(chan + c.Huong * (canh / 2)), D(chan + n0 * (canh * 0.866)) }, MauToMau.Dac));
                }

                // Mã cửa đặt phía không có cánh mở: cửa đi → ngược phía cánh; cửa cuốn/trượt (có ram) → phía trong, ngoài hộp cuốn; cửa sổ → phía ngoài.
                var phiaCanh = latY ? y * -1 : y;
                // Cửa trên tường bao: luôn ghi phía ngoài (trong nhà vướng dầm cầu trục); cánh mở ra ngoài thì dời sang cạnh cánh.
                Diem2 huong; double them = 0, doc = 0;
                bool bao = c.Tuong?.Loai == LoaiTuong.BaoChe;
                if (ma == null || _tc.Gon) continue;
                double w = DoDacChu.ChieuRong(ma, _c.CoChu.MaCua, true) * _s;
                if (c.LaLoiVao) huong = c.PhapTuyenTrong; // phía ngoài có cánh mở và tam cấp
                else if (c.LaCuaXe) { huong = c.PhapTuyenTrong; them = 500; }
                else if (c.Loai is LoaiCua.CuaSo or LoaiCua.Louver) huong = c.PhapTuyenTrong * -1;
                else if (bao)
                {
                    huong = c.PhapTuyenTrong * -1;
                    if (phiaCanh.Nhan(huong) > 0) doc = c.Rong / 2 + (Math.Abs(huong.X) > 0.5 ? 1.6 * ch : w) / 2 + 0.8 * _s;
                }
                else huong = phiaCanh * -1;
                double ext = Math.Abs(huong.X) > 0.5 ? w : 1.6 * ch;
                // Mọi mã cửa cùng một phía của một hàng tường cách mặt tường như nhau, để chữ thẳng một hàng.
                double mat = MatNgoaiHangTuong(c, huong);
                var vt = c.Tam + huong * (mat + them + 0.8 * _s + ext / 2) + c.Huong * doc;
                // Cửa đi sát cửa sổ: nhãn vướng thì sang bên kia cánh cửa, rồi mới dời ra xa tường thêm một hàng.
                // Hai mã cạnh nhau hở ít nhất 2 mm; thiếu chỗ thì trượt dọc tường trước, giữ nguyên hàng chữ.
                bool dungHang = Math.Abs(huong.X) > 0.5; double nhich = dungHang ? 1.6 * ch : w;
                var dich = new List<Diem2> { c.Huong * (-2 * doc) };
                foreach (double k in new[] { 0.2, 0.4, 0.6, 0.8 }) { dich.Add(c.Huong * (Math.Sign(doc) * k * nhich + (doc == 0 ? k * nhich : 0))); if (doc == 0) dich.Add(c.Huong * (-k * nhich)); }
                dich.Add(huong * (1.3 * ext)); dich.Add(huong * (1.3 * ext) - c.Huong * (2 * doc));
                // Khổ giấy nhỏ, cửa sát nhau, có khung EI: tìm thêm ở các hàng xa dần, trượt sang hai bên.
                foreach (double hang in new[] { 0, 1.3, 2.6, 3.9 })
                    foreach (double k in new[] { 0, 0.5, -0.5, 1, -1, 1.5, -1.5, 2, -2 })
                        dich.Add(huong * (hang * ext) + c.Huong * (k * nhich));
                Chu Tai(Diem2 q) => new() { Lop = LopMaCua, NoiDung = ma, ViTri = D(q), ChieuCao = ch, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" };
                bool Thoang(Chu n, double ho) => ConCho(n, 0.1) && !_maCua.Any(o => o.Cat(DoDacChu.HopBao(n).No(ho * _s)));
                var cho = dich.Prepend(new Diem2(0, 0)).Select(d => Tai(vt + d)).ToList();
                var nhan = cho.FirstOrDefault(n => Thoang(n, 1)) ?? cho.FirstOrDefault(n => Thoang(n, -0.9)) ?? cho[0];
                Them(nhan); _maCua.Add(DoDacChu.HopBao(nhan).No(1 * _s));
                VeChiuLua(c, nhan, huong);
            }
            foreach (var c in KT.CuaTang(Tang).Where(c => c.Loai == LoaiCua.CuaTroi && TrongVung(c.Tam)))
                _to.Them(new ChenKhoi { Lop = "KT-CUA", TenKhoi = ThuVienCua.TenKhoi(c.Ma), ViTri = D(c.Tam) });
        }

        /// <summary>Hộp các mã cửa đã đặt, nới 1 mm giấy.</summary>
        private readonly List<Hop> _maCua = new();

        /// <summary>Từ tim cửa đến mặt tường xa nhất về phía ghi mã, tính trên mọi cửa của cùng hàng tường (lệch tim dưới 300 mm).</summary>
        private double MatNgoaiHangTuong(CuaDinhVi c, Diem2 huong) =>
            KT.CuaTang(Tang).Where(k => k.Loai != LoaiCua.CuaTroi && Math.Abs(k.Huong.Nhan(huong)) < 0.1 && Math.Abs((k.Tam - c.Tam).Nhan(huong)) < 300)
                .Select(k => (k.Tam - c.Tam).Nhan(huong) + k.Day / 2).DefaultIfEmpty(c.Day / 2).Max();

        private void VeNhanCuaTroi()
        {
            var ds = KT.Cua.Where(c => c.Loai == LoaiCua.CuaTroi).ToList();
            if (ds.Count == 0) return;
            var doc = Luoi.TrucDocChinh.ToList();
            for (int j = 0; j + 1 < doc.Count; j++)
            {
                double yc = (doc[j].ToaDo + doc[j + 1].ToaDo) / 2;
                var dau = ds.Where(c => Math.Abs(c.Tam.Y - yc) < (doc[j + 1].ToaDo - doc[j].ToaDo) / 2).OrderBy(c => c.Tam.X).FirstOrDefault();
                if (dau == null) continue;
                Them(new Chu { Lop = LopMaCua, NoiDung = $"{dau.Ma} – CỬA TRỜI", ViTri = new Diem(dau.Tam.X, yc), ChieuCao = _c.CoChu.MaCua * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
            }
        }

        // ───────────────────────────── cầu trục, khe nhiệt ─────────────────────────────

        private void VeCauTruc()
        {
            var doc = Luoi.TrucDocChinh.ToList();
            var vp = KT.VanPhong;
            foreach (var nhom in _m.CongTrinh.CauTruc.GroupBy(c => c.Nhip))
            {
                var ct = nhom.First();
                double y0 = doc[ct.Nhip - 1].ToaDo, y1 = doc[ct.Nhip].ToaDo;
                // Đường chạy cầu trục cùng mô hình kết cấu (ray dừng trước văn phòng khi văn phòng cao hơn đường chạy).
                var dc = DoanChayCauTruc.Tinh(ct, Luoi, _m.QuyTacKienTruc.CauTruc);
                double xa = dc.X0, xb = dc.X1;
                MatBangDinhVi.VeChanCuoiRay(_to, _m, nhom.Select(c => _m.CongTrinh.CauTruc.IndexOf(c)));
                double bf = ct.DamCauTruc?.BeRongCanh ?? 250;
                foreach (var y in new[] { y0 + ct.TimRayDenTruc, y1 - ct.TimRayDenTruc })
                {
                    _to.Them(new DuongThang("KT-CAUTRUC", new Diem(xa, y), new Diem(xb, y)));
                    foreach (var d in new[] { -bf / 2, bf / 2 }) _to.Them(new DuongThang("KT-DAMCAUTRUC", new Diem(xa, y + d), new Diem(xb, y + d)));
                }
                string sucNang = string.Join(" + ", nhom.Select(c => (c.SoLuong > 1 ? c.SoLuong + "×" : "") + c.SucNang.ToString("0.##", CultureInfo.InvariantCulture) + " T"));
                var xs = Luoi.TrucNgang.Select(t => t.ToaDo).Where(v => v >= xa - 1 && v <= xb + 1).ToList();
                double muc = xa + (xb - xa) * 0.5, tot = muc, kc = double.MaxValue;
                var tranh = KT.MatCat.Where(m => m.CatNgang).Select(m => m.ToaDo).Concat(_m.KheNhiet.Select(k => k.X)).ToList();
                for (int i = 0; i + 1 < xs.Count; i++)
                {
                    double m = (xs[i] + xs[i + 1]) / 2;
                    if (Math.Abs(m - muc) < kc && tranh.All(k => Math.Abs(k - m) > 1000)) { kc = Math.Abs(m - muc); tot = m; }
                }
                double ym = (y0 + y1) / 2 - (KT.Mai.CuaTroi.Count > 0 ? 0.25 * (y1 - y0) : 0);
                Them(new Chu { Lop = "KT-CHU", NoiDung = $"CẦU TRỤC Q = {sucNang}", ViTri = new Diem(tot, ym + 0.8 * _s), ChieuCao = _c.CoChu.GhiChu * _s, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
                Them(new Chu { Lop = "KT-CHU", NoiDung = $"Lk = {DinhDang.Met(ct.NhipCauTruc)}, ray +{(ct.CaoDoDinhRay / 1000).ToString("0.000", CultureInfo.InvariantCulture)}", ViTri = new Diem(tot, ym - 0.8 * _s), ChieuCao = Co(2.0) * _s, CanLe = CanLe.GiuaTren });
            }
        }

        private void VeKheNhiet()
        {
            foreach (var k in _m.KheNhiet)
            {
                double b = BaoChe, dx = Math.Min(k.BeRong / 2, 0.8 * _s);
                foreach (var x in new[] { k.X - dx, k.X + dx })
                    _to.Them(new DuongThang("KT-KHENHIET", new Diem(x, -b), new Diem(x, RongNha + b)));
                var doc = Luoi.TrucDocChinh.ToList();
                int nhip = Enumerable.Range(1, doc.Count - 1).FirstOrDefault(n => _m.CongTrinh.CauTruc.All(c => c.Nhip != n));
                if (nhip == 0) nhip = doc.Count - 1;
                double y = doc[nhip - 1].ToaDo + (doc[nhip].ToaDo - doc[nhip - 1].ToaDo) * 0.72;
                Them(new Chu { Lop = "KT-KHENHIET", NoiDung = "KHE NHIỆT ĐỘ", ViTri = new Diem(k.X + k.BeRong / 2 + 1.2 * _s, y), ChieuCao = _c.CoChu.GhiChu * _s, Goc = 90, CanLe = CanLe.GiuaTren });
            }
        }

        // ───────────────────────────── lưới trục, kích thước ─────────────────────────────

        private List<Truc> TrucNgangVe => LaVp ? GhepTruc(Luoi.TrucNgang.Where(t => t.ToaDo >= KT.VanPhong!.Value.X0 - 1 && t.ToaDo <= KT.VanPhong.Value.X1 + 1).ToList(), VpNgoai?.TrucNgang) : TrucNgangCoVp;
        private List<Truc> TrucDocVe => LaVp ? GhepTruc(Luoi.TrucDoc.Where(t => t.ToaDo >= KT.VanPhong!.Value.Y0 - 1 && t.ToaDo <= KT.VanPhong.Value.Y1 + 1).ToList(), VpNgoai?.TrucDoc) : TrucDocCoVp;

        private double _tamDuoi, _tamTren, _tamTrai, _tamPhai;

        /// <summary>Chữ kích thước tổng bên trái nằm giữa đường kích thước và đầu trục: chừa thêm đúng bề cao chữ (mm giấy).</summary>
        private double ThemDauTrucTrai => _c.CoChu.KichThuoc + _c.KichThuoc.KhoangCachChu;

        /// <summary>Lưới trục và kích thước đúng cách ghi của bản vẽ mẫu xưởng: đường trục nét liền chạy suốt nhà, đầu trục và hai chuỗi
        /// kích thước (tường – bước cột – tường; tổng phủ bì) chỉ đặt phía dưới và bên trái.</summary>
        private void VeLuoiTrucTheoMau()
        {
            var mb = _c.MatBang; var hop = HopNha;
            double d0 = D0(_s) * _s, dl = mb.KhoangCachLop * _s, r = _c.DauTruc.BanKinh * _s;
            var ngang = TrucNgangVe; var doc = TrucDocVe;
            ChuoiKichThuoc(Phia.Duoi, new List<double> { hop.XMin, hop.XMax }.Concat(ngang.Select(t => t.ToaDo)).ToList(), hop.YMin - d0);
            ChuoiKichThuoc(Phia.Duoi, new List<double> { hop.XMin, hop.XMax }, hop.YMin - d0 - dl, lop: "KT-DIM-TONG");
            ChuoiKichThuoc(Phia.Trai, new List<double> { hop.YMin, hop.YMax }.Concat(doc.Select(t => t.ToaDo)).ToList(), hop.XMin - d0);
            ChuoiKichThuoc(Phia.Trai, new List<double> { hop.YMin, hop.YMax }, hop.XMin - d0 - dl, lop: "KT-DIM-TONG");

            _tamDuoi = hop.YMin - d0 - dl - mb.KhoangCachDenDauTruc * _s - r;
            _tamTrai = hop.XMin - d0 - dl - (mb.KhoangCachDenDauTruc + ThemDauTrucTrai) * _s - r;
            // Hai phía không có đầu trục: các ký hiệu mặt đứng, mặt cắt nằm ngoài đoạn trục vượt.
            _tamTren = hop.YMax + ChanVuot(Phia.Tren, _s) * _s - r;
            _tamPhai = hop.XMax + ChanVuot(Phia.Phai, _s) * _s - r;
            var nd = DatDauTruc(ngang, _tamDuoi, -1, true); var dt = DatDauTruc(doc, _tamTrai, -1, false);
            for (int i = 0; i < ngang.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(ngang[i].ToaDo, nd[i] + r), new Diem(ngang[i].ToaDo, hop.YMax + mb.TrucVuotTren * _s)));
                VeVongTruc(new Diem(ngang[i].ToaDo, nd[i]), ngang[i].Ten, r);
            }
            for (int i = 0; i < doc.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(dt[i] + r, doc[i].ToaDo), new Diem(hop.XMax + mb.TrucVuotPhai * _s, doc[i].ToaDo)));
                VeVongTruc(new Diem(dt[i], doc[i].ToaDo), doc[i].Ten, r, -90);
            }
        }

        private void VeLuoiTrucVaKichThuocVanPhong()
        {
            var kt = _c.KichThuoc;
            var hop = HopNha;
            double dl = kt.KhoangCachLop * _s, dDuoi = D0(_s, Phia.Duoi) * _s, dTren = D0(_s, Phia.Tren) * _s, dTrai = D0(_s, Phia.Trai) * _s, dPhai = D0(_s, Phia.Phai) * _s;
            var ngang = TrucNgangVe; var doc = TrucDocVe;
            var ngangLop2 = (LaVp ? ngang : ngang.Where(t => !t.LaTrucPhu).ToList()).Select(t => t.ToaDo).ToList();
            var docLop2 = (LaVp ? doc : doc.Where(t => !t.LaTrucPhu).ToList()).Select(t => t.ToaDo).ToList();

            // Mép lỗ cửa trên tường nằm ở mỗi cạnh.
            List<double> MepCua(Func<CuaDinhVi, bool> tren, bool theoX) => KT.CuaTang(Tang)
                .Where(c => c.Tuong != null && c.Loai != LoaiCua.CuaTroi && TrongVung(c.Tam, c.Day + 10) && tren(c))
                .SelectMany(c => { double s = theoX ? c.Tam.X : c.Tam.Y; return new[] { s - c.Rong / 2, s + c.Rong / 2 }; }).ToList();
            bool Gan(double a, double b, CuaDinhVi c) => Math.Abs(a - b) <= c.Day + 10;
            var chiTiet = new Dictionary<Phia, List<double>>
            {
                [Phia.Duoi] = new List<double> { hop.XMin, hop.XMax }.Concat(ngang.Select(t => t.ToaDo)).Concat(MepCua(c => c.Tuong!.Ngang && Gan(c.Tam.Y, hop.YMin, c), true)).ToList(),
                [Phia.Tren] = new List<double> { hop.XMin, hop.XMax }.Concat(ngang.Select(t => t.ToaDo)).Concat(MepCua(c => c.Tuong!.Ngang && Gan(c.Tam.Y, hop.YMax, c), true)).ToList(),
                [Phia.Trai] = new List<double> { hop.YMin, hop.YMax }.Concat(doc.Select(t => t.ToaDo)).Concat(MepCua(c => !c.Tuong!.Ngang && Gan(c.Tam.X, hop.XMin, c), false)).ToList(),
                [Phia.Phai] = new List<double> { hop.YMin, hop.YMax }.Concat(doc.Select(t => t.ToaDo)).Concat(MepCua(c => !c.Tuong!.Ngang && Gan(c.Tam.X, hop.XMax, c), false)).ToList(),
            };
            ChuoiKichThuoc(Phia.Duoi, chiTiet[Phia.Duoi], hop.YMin - dDuoi);
            ChuoiKichThuoc(Phia.Duoi, ngangLop2, hop.YMin - dDuoi - dl);
            ChuoiKichThuoc(Phia.Duoi, new List<double> { ngangLop2.First(), ngangLop2.Last() }, hop.YMin - dDuoi - 2 * dl);
            ChuoiKichThuoc(Phia.Tren, chiTiet[Phia.Tren], hop.YMax + dTren);
            ChuoiKichThuoc(Phia.Tren, ngangLop2, hop.YMax + dTren + dl);
            ChuoiKichThuoc(Phia.Tren, new List<double> { ngangLop2.First(), ngangLop2.Last() }, hop.YMax + dTren + 2 * dl);
            ChuoiKichThuoc(Phia.Trai, chiTiet[Phia.Trai], hop.XMin - dTrai);
            ChuoiKichThuoc(Phia.Trai, docLop2, hop.XMin - dTrai - dl);
            ChuoiKichThuoc(Phia.Trai, new List<double> { docLop2.First(), docLop2.Last() }, hop.XMin - dTrai - 2 * dl);
            ChuoiKichThuoc(Phia.Phai, chiTiet[Phia.Phai], hop.XMax + dPhai);
            ChuoiKichThuoc(Phia.Phai, docLop2, hop.XMax + dPhai + dl);
            ChuoiKichThuoc(Phia.Phai, new List<double> { docLop2.First(), docLop2.Last() }, hop.XMax + dPhai + 2 * dl);

            double r = _c.DauTruc.BanKinh * _s, gap = _c.DauTruc.KhoangCachDenKichThuoc * _s;
            _tamDuoi = hop.YMin - dDuoi - 2 * dl - gap - r; _tamTren = hop.YMax + dTren + 2 * dl + gap + r;
            _tamTrai = hop.XMin - dTrai - 2 * dl - gap - r; _tamPhai = hop.XMax + dPhai + 2 * dl + gap + r;
            var nd = DatDauTruc(ngang, _tamDuoi, -1, true); var nt = DatDauTruc(ngang, _tamTren, 1, true);
            var dt = DatDauTruc(doc, _tamTrai, -1, false); var dp = DatDauTruc(doc, _tamPhai, 1, false);
            for (int i = 0; i < ngang.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(ngang[i].ToaDo, nd[i] + r), new Diem(ngang[i].ToaDo, nt[i] - r)));
                VeVongTruc(new Diem(ngang[i].ToaDo, nd[i]), ngang[i].Ten, r);
                VeVongTruc(new Diem(ngang[i].ToaDo, nt[i]), ngang[i].Ten, r, 180);
            }
            for (int i = 0; i < doc.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(dt[i] + r, doc[i].ToaDo), new Diem(dp[i] - r, doc[i].ToaDo)));
                VeVongTruc(new Diem(dt[i], doc[i].ToaDo), doc[i].Ten, r, -90);
                VeVongTruc(new Diem(dp[i], doc[i].ToaDo), doc[i].Ten, r, 90);
            }
        }

        /// <summary>Kích thước trong nhà của khối văn phòng: dọc mỗi dải phòng và một chuỗi ngang qua hành lang.</summary>
        private void VeKichThuocTrong()
        {
            var hl = KT.Phong.FirstOrDefault(p => p.Tang == Tang && p.LaHanhLang);
            if (hl == null) return;
            var (x0, y0, x1, y1) = KT.VanPhong!.Value;
            bool theoY = (hl.Y1 - hl.Y0) >= (hl.X1 - hl.X0);
            double u0 = theoY ? y0 : x0, u1 = theoY ? y1 : x1;
            var dai = new[] { (theoY ? x0 : y0, theoY ? hl.X0 : hl.Y0), (theoY ? hl.X1 : hl.Y1, theoY ? x1 : y1) };
            var phong = KT.Phong.Where(p => p.Tang == Tang && !p.LaHanhLang).ToList();
            foreach (var (va, vb) in dai)
            {
                if (vb - va < 1000) continue;
                var trong = phong.Where(p => theoY ? p.X0 >= va - 1 && p.X1 <= vb + 1 : p.Y0 >= va - 1 && p.Y1 <= vb + 1).ToList();
                var diem = new List<double> { u0, u1 };
                diem.AddRange(trong.SelectMany(p => theoY ? new[] { p.Y0, p.Y1 } : new[] { p.X0, p.X1 }));
                // Mép ô thang: ô thang 1 ghi ở mọi dải như trước; ô thang thứ hai chỉ ghi ở dải chứa nó (tránh số kích thước dồn ở đầu lối vào).
                for (int io = 0; io < KT.OThang.Count; io++)
                {
                    var t = KT.OThang[io];
                    bool trongDai = theoY ? t.X0 < vb - 1 && t.X1 > va + 1 : t.Y0 < vb - 1 && t.Y1 > va + 1;
                    if (io == 0 || trongDai) diem.AddRange(theoY ? new[] { t.Y0, t.Y1 } : new[] { t.X0, t.X1 });
                }
                double v = ViTriTranhThang(va, vb, theoY, u0, u1);
                // Ô thang phủ cả bề rộng dải (không còn chỗ đặt đường kích thước ngoài thang): ngắt chuỗi qua ô thang,
                // kích thước ô thang ghi ở tờ chi tiết cầu thang – tránh số kích thước đè số bậc.
                var chan = KT.CauThang.Where(c => c.TangChan == Tang || c.TangDinh == Tang).Select(c => c.HopBao)
                    .Where(h => theoY ? v > h.X0 && v < h.X1 && h.Y1 > u0 && h.Y0 < u1 : v > h.Y0 && v < h.Y1 && h.X1 > u0 && h.X0 < u1)
                    .Select(h => theoY ? (A: h.Y0, B: h.Y1) : (A: h.X0, B: h.X1)).OrderBy(k => k.A).ToList();
                // Mép ô thang cách mép dải chưa tới một chiều dày tường: bỏ, khỏi sinh đoạn vụn đè lên tường.
                var dsDiem = diem.Where(d => d >= u0 - 1 && d <= u1 + 1 && (Math.Abs(d - u0) < 1 || Math.Abs(d - u1) < 1 || (d - u0 > 300 && u1 - d > 300))).Distinct().OrderBy(d => d).ToList();
                _daDat.Add(theoY ? new Hop(v - 0.3 * _s, u0, v + 0.3 * _s, u1) : new Hop(u0, v - 0.3 * _s, u1, v + 0.3 * _s));
                if (chan.Count == 0) ChuoiKichThuoc(theoY ? Phia.Trai : Phia.Duoi, dsDiem, v);
                else
                {
                    double dau = u0;
                    foreach (var k in chan.Append((A: u1 + 1e9, B: u1 + 1e9)))
                    {
                        double cuoi = Math.Min(k.A, u1);
                        var doan = dsDiem.Where(d => d >= dau - 1 && d <= cuoi + 1).ToList();
                        if (cuoi - dau <= 300) { dau = Math.Max(dau, k.B); if (dau >= u1) break; continue; }
                        if (!doan.Any(d => Math.Abs(d - cuoi) < 1)) doan.Add(cuoi);
                        if (doan.Count >= 2) ChuoiKichThuoc(theoY ? Phia.Trai : Phia.Duoi, doan, v);
                        dau = Math.Max(dau, k.B);
                        if (dau >= u1) break;
                    }
                }
            }
            // Chuỗi ngang: mép các dải và hành lang, đặt gần đầu lối vào.
            var dauVao = phong.Where(p => theoY ? p.Y0 <= u0 + 1 : p.X0 <= u0 + 1).ToList();
            double uc = u0 + (dauVao.Count > 0 ? dauVao.Min(p => theoY ? p.Y1 - p.Y0 : p.X1 - p.X0) * 0.25 : 1000);
            var cheo = new List<double> { theoY ? x0 : y0, theoY ? x1 : y1, theoY ? hl.X0 : hl.Y0, theoY ? hl.X1 : hl.Y1 };
            // Ô thang ở đầu lối vào (ô thang thứ hai) nằm trên đường chuỗi ngang: bỏ đoạn qua ô thang (số bậc), kích thước ô thang ở tờ chi tiết.
            var oCat = KT.CauThang.Where(c => c.TangChan == Tang || c.TangDinh == Tang).Select(c => c.HopBao)
                .Where(h => theoY ? uc > h.Y0 - 1.5 * _s && uc < h.Y1 + 1.5 * _s : uc > h.X0 - 1.5 * _s && uc < h.X1 + 1.5 * _s)
                .Select(h => theoY ? (A: h.X0, B: h.X1) : (A: h.Y0, B: h.Y1)).ToList();
            if (oCat.Count > 0)
            {
                cheo = cheo.Distinct().OrderBy(d => d).ToList();
                var giu = new List<double>();
                for (int i2 = 0; i2 + 1 < cheo.Count; i2++)
                {
                    double a = cheo[i2], b = cheo[i2 + 1];
                    if (oCat.Any(k => Math.Min(b, k.B) - Math.Max(a, k.A) > 0.5 * (b - a))) continue;
                    giu.Add(a); giu.Add(b);
                }
                cheo = giu.Distinct().OrderBy(d => d).ToList();
                if (cheo.Count < 2) return;
            }
            double xa0 = cheo.Min(), xa1 = cheo.Max();
            _daDat.Add(theoY ? new Hop(xa0, uc - 0.3 * _s, xa1, uc + 0.3 * _s) : new Hop(uc - 0.3 * _s, xa0, uc + 0.3 * _s, xa1));
            ChuoiKichThuoc(theoY ? Phia.Duoi : Phia.Trai, cheo, uc);
        }

        /// <summary>Vị trí đường kích thước trong dải [va, vb]: mặc định 22 % bề rộng dải; nếu rơi vào ô cầu thang (số bậc, mũi tên)
        /// thì đặt vào khoảng trống lớn nhất của dải ngoài các ô thang.</summary>
        private double ViTriTranhThang(double va, double vb, bool theoY, double u0, double u1)
        {
            double dem = 1.5 * _s;
            var thang = KT.CauThang.Where(c => c.TangChan == Tang || c.TangDinh == Tang).Select(c => c.HopBao)
                .Where(h => (theoY ? h.Y1 > u0 && h.Y0 < u1 : h.X1 > u0 && h.X0 < u1))
                .Select(h => theoY ? (A: h.X0 - dem, B: h.X1 + dem) : (A: h.Y0 - dem, B: h.Y1 + dem)).OrderBy(k => k.A).ToList();
            double v = va + (vb - va) * 0.22;
            // Ưu tiên vị trí đường kích thước (cả chữ số hai bên) không cắt tên phòng / chữ đã đặt và không qua ô thang.
            double le = 3 * _s;
            int Vuong(double x)
            {
                var dai = theoY ? new Hop(x - le, u0, x + le, u1) : new Hop(u0, x - le, u1, x + le);
                return _daDat.Count(h => h.Cat(dai)) + (thang.Any(k => x > k.A && x < k.B) ? 100 : 0)
                    + HopThietBiVs().Count(h => h.Cat(dai));
            }
            var ung = new[] { 0.22, 0.15, 0.3, 0.1, 0.38, 0.06, 0.46, 0.54, 0.62, 0.7, 0.78, 0.86, 0.94 }.Select(f => va + (vb - va) * f)
                .Concat(new[] { va + 4 * _s, vb - 4 * _s, va + 6 * _s, vb - 6 * _s })
                .Where(x => x - va > 3.9 * _s && vb - x > 3.9 * _s).ToList();
            // Chỉ đặt trong phạm vi các phòng của dải (không ra khoảng hiên / mái đua ngoài tường).
            var phDai = KT.Phong.Where(p => p.Tang == Tang && !p.LaHanhLang && (theoY ? p.X0 >= va - 1 && p.X1 <= vb + 1 : p.Y0 >= va - 1 && p.Y1 <= vb + 1)).ToList();
            if (phDai.Count > 0)
            {
                double pa = phDai.Min(p => theoY ? p.X0 : p.Y0) + 2 * _s, pb = phDai.Max(p => theoY ? p.X1 : p.Y1) - 2 * _s;
                var loc = ung.Where(x => x > pa && x < pb).ToList();
                if (loc.Count > 0) ung = loc;
            }
            if (ung.Count > 0)
            {
                var tot = ung.Select((x, i) => (x, i, n: Vuong(x))).OrderBy(t => t.n).ThenBy(t => t.i).First();
                if (tot.n < 100) return tot.x;
            }
            if (!thang.Any(k => v > k.A && v < k.B)) return v;
            var trong = new List<(double A, double B)>(); double dau = va;
            foreach (var k in thang) { if (k.A > dau) trong.Add((dau, Math.Min(k.A, vb))); dau = Math.Max(dau, k.B); }
            if (dau < vb) trong.Add((dau, vb));
            trong = trong.Where(k => k.B - k.A > 4 * _s).ToList();
            if (trong.Count == 0) return v;
            var lon = trong.OrderByDescending(k => k.B - k.A).First();
            return lon.A + (lon.B - lon.A) * 0.4;
        }

        // ───────────────────────────── cốt cao độ, ký hiệu ─────────────────────────────

        /// <summary>Ký hiệu cốt cao độ trên mặt bằng theo cách trình bày của bộ mẫu: vòng tròn Ø2,4 mm tô hai góc phần tư đối đỉnh,
        /// đường gạch chân kéo sang phải, chữ cao độ trên đường gạch chân.</summary>
        private void VeCotCao(Diem2 p, double caoDo, string lop = "KT-COTCAO-MB")
        {
            double r = 1.2 * _s, ch = Co(2.0) * _s;
            string nd = Math.Abs(caoDo) < 0.5 ? "±0.000" : (caoDo / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
            double w = DoDacChu.ChieuRong(nd, Co(2.0)) * _s;
            _to.Them(new DuongTron(lop, new Diem(p.X, p.Y), r));
            foreach (var g0 in new[] { 0.0, 180.0 })
            {
                var bien = new List<Diem> { new(p.X, p.Y) };
                for (int i = 0; i <= 8; i++)
                {
                    double a = (g0 + 90.0 * i / 8) * Math.PI / 180;
                    bien.Add(new Diem(p.X + r * Math.Cos(a), p.Y + r * Math.Sin(a)));
                }
                _to.Them(new ToMau(lop, bien, MauToMau.Dac));
            }
            _to.Them(new DuongThang(lop, new Diem(p.X - r, p.Y), new Diem(p.X + r + w + 0.8 * _s, p.Y)));
            Them(new Chu { Lop = "KT-CHU", NoiDung = nd, ViTri = new Diem(p.X + r + 0.4 * _s, p.Y + 0.5 * _s), ChieuCao = ch, CanLe = CanLe.TraiDuoi, KieuChu = "NX_GHICHU" });
        }

        private void VeCacCotCao()
        {
            var vp = _m.CongTrinh.KhoiVanPhong;
            if (LaTangTren) return;  // cốt sàn tầng vẽ ở VeNhieuTang
            if (!LaVp)
            {
                var ngang = Luoi.TrucNgangChinh.ToList();
                // Cốt sân ngoài nhà: phía dưới, ngoài rãnh, tại trục thứ hai.
                double yN = KT.Nen.YMin - KT.Nen.RongViaHe - KT.Nen.RongRanh - 3.2 * _s;
                // Hình thu quá nhỏ: vỉa hè và rãnh không đủ chỗ cho hàng mã cửa phía trên cốt sân.
                if (5 * _s > KT.Nen.RongViaHe + KT.Nen.RongRanh && _c.HeSoGiay != 1) yN -= 3 * _s;
                // Trục thứ hai; vướng mã cửa, ghi chú thì sang trục kế tiếp còn trống.
                var dsX = ngang.Count > 1 ? ngang.Skip(1).Select(t => t.ToaDo).ToList() : new List<double> { DaiNha / 2 };
                double rong = DoDacChu.ChieuRong("-0.150", Co(2.0)) * _s + 2.8 * _s;
                double xN = dsX.FirstOrDefault(x => !_daDat.Any(o => o.Cat(new Hop(x - 0.8 * _s, yN - 1.4 * _s, x + 0.8 * _s + rong, yN + 0.8 * _s + Co(2.0) * _s))));
                if (xN == 0) xN = dsX[0];
                VeCotCao(new Diem2(xN + 0.6 * _s, yN), KT.Nen.CotNgoaiNha);
            }
            else if (vp != null)
            {
                var hl = KT.Phong.FirstOrDefault(p => p.Tang == Tang && p.LaHanhLang);
                if (hl != null)
                {
                    double cao = vp.CotNenTang1 + Enumerable.Range(1, Tang - 1).Sum(i => vp.CaoTang(i));
                    bool theoY = (hl.Y1 - hl.Y0) >= (hl.X1 - hl.X0);
                    // Chọn vị trí dọc hành lang xa các cửa (tránh chữ mã cửa).
                    var cua = KT.CuaTang(Tang).Select(c => theoY ? c.Tam.Y : c.Tam.X).ToList();
                    double f = new[] { 0.62, 0.7, 0.38, 0.8, 0.3, 0.75, 0.25 }
                        .Select(k => (k, u: theoY ? hl.Y0 + k * (hl.Y1 - hl.Y0) : hl.X0 + k * (hl.X1 - hl.X0)))
                        .OrderByDescending(x => Math.Min(cua.Select(c => Math.Abs(c - x.u)).DefaultIfEmpty(1e9).Min(), 2500)).ThenBy(x => Math.Abs(x.k - 0.62)).First().k;
                    var p = theoY ? new Diem2((hl.X0 + hl.X1) / 2 - 0.3 * (hl.X1 - hl.X0), hl.Y0 + f * (hl.Y1 - hl.Y0)) : new Diem2(hl.X0 + f * (hl.X1 - hl.X0), (hl.Y0 + hl.Y1) / 2 - 0.3 * (hl.Y1 - hl.Y0));
                    VeCotCao(p, cao);
                }
            }
        }

        private void VeKyHieuCatDung()
        {
            double r = _c.DauTruc.BanKinh * _s, g = 2 * _s;
            double yD = _tamDuoi - r - g, yT = _tamTren + r + g, xT = _tamTrai - r - g, xP = _tamPhai + r + g;
            double ch = _c.CoChu.GhiChu * _s, chCat = _c.CoChu.TyLe * _s;
            foreach (var mc in KT.MatCat)
            {
                // Hai đầu mặt cắt: nét đậm 6 mm, mũi tên chỉ hướng nhìn, tên mặt cắt.
                var dau = mc.CatNgang
                    ? new[] { (P: new Diem2(mc.ToaDo, yD), U: new Diem2(0, -1)), (P: new Diem2(mc.ToaDo, yT), U: new Diem2(0, 1)) }
                    : new[] { (P: new Diem2(xT, mc.ToaDo), U: new Diem2(-1, 0)), (P: new Diem2(xP, mc.ToaDo), U: new Diem2(1, 0)) };
                var nhin = mc.CatNgang ? new Diem2(mc.HuongNhin, 0) : new Diem2(0, mc.HuongNhin);
                string ten = mc.Ten.Split('-')[0];
                foreach (var (p, u) in dau)
                {
                    var q = p + u * (6 * _s);
                    _to.Them(new DuongThang("KT-KYHIEU", D(p), D(q)));
                    var m = q - u * (1.0 * _s);
                    MuiTen("KT-KYHIEU", m, m + nhin * (3.5 * _s));
                    var vt = q - u * (2.6 * _s) - nhin * (1.6 * _s);
                    var goc = new[] { p - nhin * (3.2 * _s), q + nhin * (3.5 * _s) };
                    _to.VungKyHieuCat.Add((mc.Ten, goc.Min(k => k.X), goc.Min(k => k.Y), goc.Max(k => k.X), goc.Max(k => k.Y)));
                    Them(new Chu { Lop = "KT-KYHIEU", NoiDung = ten, ViTri = D(vt), ChieuCao = chCat, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
                }
            }
            if (_tc.Gon) return;
            foreach (var md in KT.MatDung)
            {
                // Tam giác đặc chỉ vào mặt nhà + tên mặt đứng.
                var n = md.HuongNhin; // hướng nhìn vào nhà
                // Giữa mặt nhà; vướng ký hiệu mặt cắt thì trượt dọc mặt nhà tới chỗ trống gần nhất.
                bool dung = Math.Abs(n.Y) > 0.5; double canh = dung ? DaiNha : RongNha, nua = DoDacChu.ChieuRong(md.Ten, ch, true) / 2 + 3.5 * _s;
                double giua = Enumerable.Range(0, 41).Select(k => canh * (0.5 + (k % 2 == 0 ? 1 : -1) * ((k + 1) / 2) * 0.02)).Cast<double?>()
                    .FirstOrDefault(t => KT.MatCat.All(mc => mc.CatNgang != dung || Math.Abs(mc.ToaDo - t!.Value) > nua)) ?? canh / 2;
                Diem2 dinh = n.Y > 0.5 ? new Diem2(giua, yD) : n.Y < -0.5 ? new Diem2(giua, yT) : n.X > 0.5 ? new Diem2(xT, giua) : new Diem2(xP, giua);
                var day = dinh - n * (3.5 * _s); var ngang = n.Xoay90 * (2.2 * _s);
                _to.Them(new ToMau("KT-KYHIEU", new[] { D(dinh), D(day + ngang), D(day - ngang) }, MauToMau.Dac));
                var vt = day - n * (0.8 * _s);
                bool doc = Math.Abs(n.X) > 0.5;
                Them(new Chu
                {
                    Lop = "KT-KYHIEU", NoiDung = md.Ten, ViTri = D(vt), ChieuCao = ch, KieuChu = "NX_TIEUDE",
                    Goc = doc ? 90 : 0,
                    CanLe = n.Y > 0.5 ? CanLe.GiuaTren : n.Y < -0.5 ? CanLe.GiuaDuoi : n.X > 0.5 ? CanLe.GiuaDuoi : CanLe.GiuaTren,
                });
            }
        }

        private void VeHuongBac()
        {
            // Đặt bên phải tên bản vẽ, trong dải tiêu đề.
            double w = DoDacChu.ChieuRong(TieuDeTo, _c.CoChu.TenBanVe, true);
            var hop = KhoiGiay;
            double xg = hop.XMin + Chan(Phia.Trai, _s) + HopNha.Rong / _s / 2 + w / 2 + 22, yg = hop.YMin - 3 - 9;
            var tam = _to.TuGiay(xg, yg);
            double r = 6 * _s;
            _to.Them(new DuongTron("KT-KYHIEU", tam, r));
            double g = (90 + KT.HuongBac) * Math.PI / 180;
            var u = new Diem2(Math.Cos(g), Math.Sin(g)); var n = u.Xoay90;
            var t = D2(tam);
            _to.Them(new ToMau("KT-KYHIEU", new[] { D(t + u * r), D(t - u * (0.6 * r) + n * (0.45 * r)), D(t - u * (0.3 * r)) }, MauToMau.Dac));
            _to.Them(new DaTuyen("KT-KYHIEU", new[] { D(t + u * r), D(t - u * (0.3 * r)), D(t - u * (0.6 * r) - n * (0.45 * r)) }, true));
            Them(new Chu { Lop = "KT-KYHIEU", NoiDung = "BẮC", ViTri = D(t + u * (r + 2.2 * _s)), ChieuCao = Co(2.5) * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
        }

        // ───────────────────────────── bảng ─────────────────────────────

        private static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        private static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);

        public static string TenVatLieu(VatLieuCat v) => v switch
        {
            VatLieuCat.GachDac => "Tường gạch đặc", VatLieuCat.GachRong => "Tường gạch rỗng", VatLieuCat.Block => "Tường block bê tông",
            VatLieuCat.Panel => "Panel bao che (bị cắt)", VatLieuCat.Ton => "Tôn bao che 1 lớp (bị cắt)", _ => "Vách thạch cao",
        };

        public static string TenTam(LoaiTamBaoChe l) => l switch
        {
            LoaiTamBaoChe.Ton1Lop => "Tôn 1 lớp", LoaiTamBaoChe.PanelEps => "Panel EPS", LoaiTamBaoChe.PanelPu => "Panel PU",
            LoaiTamBaoChe.PanelBongKhoang => "Panel bông khoáng", _ => "Không",
        };

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var ds = new List<BangChuanBi>();
            double W = _c.KhungTen.Rong;
            var tam = new ToGiay(new ToBanVe(), _c);
            var tuong = KT.TuongTang(Tang).ToList();

            // 1. Ký hiệu vật liệu (mẫu tô vẽ trong ô).
            var vl = tuong.Select(w => w.VatLieu).Distinct().OrderBy(v => v).ToList();
            bool coTren = tuong.Any(w => w.CaoXay > 0 && w.PhanTren != LoaiTamBaoChe.Khong && w.Loai == LoaiTuong.BaoChe);
            var kh = new BangChuanBi { TieuDe = "KÝ HIỆU VẬT LIỆU", CoHangTieuDe = true, Cot = new() { new(32, true), new(W - 32) } };
            kh.Hang.Add(new[] { "KÝ HIỆU", "DIỄN GIẢI" });
            var mau = new List<Action<double, double, double, double>>();
            foreach (var v in vl)
            {
                kh.Hang.Add(new[] { "", TenVatLieu(v) });
                mau.Add((x, y, w, h) =>
                {
                    var p0 = _to.TuGiay(x + 4, y + h / 2 - 1.5); var p1 = _to.TuGiay(x + w - 4, y + h / 2 + 1.5);
                    if (v == VatLieuCat.Ton) { _to.Them(new DuongThang("KT-TUONG-TON", new Diem(p0.X, (p0.Y + p1.Y) / 2), new Diem(p1.X, (p0.Y + p1.Y) / 2))); return; }
                    var bien = new[] { p0, new Diem(p1.X, p0.Y), p1, new Diem(p0.X, p1.Y) };
                    var (m, kc, lop) = KieuTo(v);
                    _to.Them(new ToMau(lop, bien, m) { TyLeMau = kc });
                    _to.Them(new DaTuyen("KT-BANG", bien, true));
                });
            }
            if (coTren)
            {
                kh.Hang.Add(new[] { "", "Tôn/panel bao che phía ngoài, trên phần tường xây" });
                mau.Add((x, y, w, h) => _to.Them(new DuongThang("KT-TUONG-BAO-TON", _to.TuGiay(x + 4, y + h / 2), _to.TuGiay(x + w - 4, y + h / 2))));
            }
            if (KT.CuaTang(Tang).Any(c => !c.CatTuong(CaoCatCua)))
            {
                kh.Hang.Add(new[] { "", "Cửa sổ, louver, hộp cửa cuốn cao hơn mặt phẳng cắt" });
                mau.Add((x, y, w, h) => _to.Them(new DaTuyen("KT-CUA-KHUAT", new[] { _to.TuGiay(x + 4, y + h / 2 - 1.2), _to.TuGiay(x + w - 4, y + h / 2 - 1.2), _to.TuGiay(x + w - 4, y + h / 2 + 1.2), _to.TuGiay(x + 4, y + h / 2 + 1.2) }, true)));
            }
            if (!LaVp && _c.MatBang.VeKheNen && KT.Nen.KheCoGian.Count > 0)
            {
                kh.Hang.Add(new[] { "", $"Khe co giãn nền, lưới {So(KT.Nen.KheCoGianX / 1000)} × {So(KT.Nen.KheCoGianY / 1000)} m" });
                mau.Add((x, y, w, h) => _to.Them(new DuongThang("KT-NEN-KHE", _to.TuGiay(x + 4, y + h / 2), _to.TuGiay(x + w - 4, y + h / 2))));
            }
            kh.VeO = (r, c, x, y, w, h) => { if (c == 0 && r >= 1 && r - 1 < mau.Count) mau[r - 1](x, y, w, h); };
            ds.Add(kh);

            if (!LaVp)
            {
                // 2. Tường bao theo mặt.
                var tb = new BangChuanBi { TieuDe = "TƯỜNG BAO", CoHangTieuDe = true, Cot = new() { new(34), new(56), new(36), new(W - 126) } };
                tb.Hang.Add(new[] { "MẶT / ĐOẠN", "PHẦN XÂY", "PHẦN TRÊN", "GIẰNG TƯỜNG" });
                foreach (var w in tuong.Where(w => w.Loai == LoaiTuong.BaoChe))
                {
                    var ds2 = w.Ngang ? Luoi.TrucNgang : Luoi.TrucDoc;
                    double sa = w.Ngang ? Math.Min(w.Dau.X, w.Cuoi.X) : Math.Min(w.Dau.Y, w.Cuoi.Y), sb = w.Ngang ? Math.Max(w.Dau.X, w.Cuoi.X) : Math.Max(w.Dau.Y, w.Cuoi.Y);
                    string ta = ds2.OrderBy(t => Math.Abs(t.ToaDo - sa)).First().Ten, tbn = ds2.OrderBy(t => Math.Abs(t.ToaDo - sb)).First().Ten;
                    string xay = w.CaoXay > 0 ? $"{TenVatLieu(w.VatLieu).Replace("Tường ", "")} dày {w.Day:0}, cao {So(w.CaoXay / 1000)} m" : "Không xây";
                    string tren = w.CaoXay > 0 ? TenTam(w.PhanTren) + (w.PhanTren is LoaiTamBaoChe.Khong or LoaiTamBaoChe.Ton1Lop ? "" : $" {w.DayPhanTren:0}") : TenVatLieu(w.VatLieu).Replace(" (bị cắt)", "") + (w.VatLieu == VatLieuCat.Panel ? $" {w.Day:0}" : "");
                    string giang = w.GiangTuong.Count > 0 ? string.Join("; ", w.GiangTuong.Select(CaoDo)) : "—";
                    tb.Hang.Add(new[] { $"Trục {w.Truc} ({ta}÷{tbn})", xay, tren, giang });
                }
                ds.Add(tb);
            }
            else
            {
                // 2. Bảng diện tích phòng của tầng.
                var dt = new BangChuanBi { TieuDe = $"DIỆN TÍCH PHÒNG TẦNG {Tang}", CoHangTieuDe = true, Cot = new() { new(12, true), new(W - 12 - 40 - 40), new(40, true), new(40, true) } };
                dt.Hang.Add(new[] { "TT", "TÊN PHÒNG", "MONG MUỐN (m²)", "THÔNG THUỶ (m²)" });
                int i = 0;
                var phVp = KT.Phong.Where(p => p.Tang == Tang && (KT.VanPhong is not { } hv
                    || (p.Tam.X > hv.X0 && p.Tam.X < hv.X1 && p.Tam.Y > hv.Y0 && p.Tam.Y < hv.Y1))).ToList();
                foreach (var p in phVp)
                    dt.Hang.Add(new[] { (++i).ToString(), p.Ten, p.DienTichMongMuon > 0 ? So(p.DienTichMongMuon, "0.#") : "—", So(p.DienTich, "0.0") });
                dt.Hang.Add(new[] { "", "Tổng", "", So(phVp.Sum(p => p.DienTich), "0.0") });
                ds.Add(dt);
            }

            // 3. Ghi chú.
            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            var ct = _m.CongTrinh;
            var dong = new List<string>
            {
                ct.ChuTheoNha("Kích thước ghi bằng mm, cao độ ghi bằng m. Cốt ±0.000 là cốt nền hoàn thiện trong xưởng") + (ct.ThongTin.CotNen != 0 ? $" (cốt nền {CaoDo(ct.ThongTin.CotNen)} so với cốt chuẩn)." : "."),
                $"Mặt phẳng cắt tại cao độ {CaoDo(KT.CaoMatPhangCat)}: tường xây bị cắt tô theo vật liệu; tôn/panel phía trên và cửa cao hơn mặt cắt vẽ nét đứt.",
            };
            if (!LaVp)
            {
                var n = KT.Nen;
                if (!LaTangTren) dong.Add($"Vỉa hè rộng {n.RongViaHe:0}, rãnh thoát nước B{n.RongRanh:0} quanh nhà, cốt sân {CaoDo(n.CotNgoaiNha)}." + (n.Ram.Count > 0 ? $" Ram dốc i = {So(n.Ram[0].DoDoc, "0.#")}% tại cửa xe; đoạn rãnh dưới ram (nét đứt) có nắp đan." : ""));
                if (n.KheCoGian.Count > 0 && !LaTangTren) dong.Add($"Khe co giãn nền theo lưới {So(n.KheCoGianX / 1000)} × {So(n.KheCoGianY / 1000)} m; cấu tạo khe theo bản vẽ kết cấu nền.");
                if (ct.CauTruc.Count > 0) dong.Add("Nét đứt trong nhịp có cầu trục: dầm cầu trục và tim ray; Q là sức nâng, Lk là nhịp cầu trục; khối chữ nhật ở hai đầu ray là chặn cuối ray.");
                foreach (var (i, d) in _m.KetCau.DoanChay.Where(x => !x.Doan.SuotNha))
                    dong.Add($"Cầu trục nhịp {ct.CauTruc[i].Nhip} chạy {d.MoTa}, dừng trước khối văn phòng (chặn cuối ray cách trục {(d.DungDau ? d.TrucDau : d.TrucCuoi)} {DinhDang.Mm(Math.Abs(d.DungDau ? d.XChanDau - d.X0 : d.X1 - d.XChanCuoi))}).");
                dong.Add($"Ký hiệu mặt cắt {string.Join(", ", KT.MatCat.Select(x => x.Ten))} và mặt đứng: xem các tờ mặt đứng, mặt cắt.");
                if (NT != null)
                {
                    dong.Add($"{(ct.LaNhaVanPhong ? "Nhà văn phòng" : "Xưởng")} {NT.SoTang} tầng: sàn BTCT dày {NT.DaySan:0} mm, cốt sàn " + string.Join("; ", NT.San.Select(x => $"tầng {x.Tang} {CaoDo(x.Z)}")) +
                        $"; hoạt tải sàn {So(NT.HoatTaiSan, "0.#")} kN/m². Lỗ sàn (ngoài buồng thang) gạch chéo nét đứt.");
                    if (NT.DocXe is { } dx)
                        dong.Add($"Dốc xe lên cao dọc trục {dx.Truc}: làn {dx.RongLanXe:0} mm + gờ chắn {dx.GoChan:0} mm hai bên, i ≤ {So(dx.DoDoc, "0.#")}%, sân đỗ trước cửa cuốn mỗi tầng; phần dốc cao hơn mặt phẳng cắt vẽ nét đứt; khung đỡ BTCT độc lập, khe với nhà (xem kết cấu).");
                    if (NT.Buong.Count > 0)
                        dong.Add($"{NT.Buong.Count} buồng thang bộ thoát nạn kín (tường gạch 220, cửa thép chống cháy EI 60 tự đóng mỗi tầng), khoảng cách thoát nạn ≤ {So(NT.KhoangCachGioiHan, "0")} m ({NT.CanCuKhoangCach}).");
                }
            }
            if (!LaVp && Core.RaSoat.GhiChuPhongChay.Dong(ct) is { } pccc) dong.Add(pccc);
            if (KT.CuaTang(Tang).Count(c => c.LaLoiVaoTrenCao) is var soLoi && soLoi > 0)
                dong.Add($"Tam giác đỏ: {soLoi} lối vào từ trên cao cho chữa cháy (QCVN 06:2022/BXD, 6.3), tim cách nhau không quá 20 m dọc bãi đỗ xe chữa cháy, mép dưới cách sàn {HinhDungCoSo.MepDuoiLoiVao(KT.CuaTang(Tang))}; phía trong để trống tối thiểu 1 m.");
            var caoVach = TuongVe.Where(w => w.Loai == LoaiTuong.VachNgan && w.TangDen == w.TangTu).GroupBy(w => (w.TenLoai, w.CaoXay, w.CaoChu)).OrderByDescending(g => g.Key.CaoXay)
                .Select(g => $"{g.Key.TenLoai.ToLowerInvariant()} dày {string.Join(", ", g.Select(w => w.Day).Distinct().OrderBy(d => d).Select(d => So(d)))} cao {g.Key.CaoChu}").ToList();
            if (caoVach.Count > 0) dong.Add("Chiều cao tường trong nhà, tính từ mặt sàn tầng (mm): " + string.Join("; ", caoVach) + ".");
            dong.Add("Mã cửa theo bảng THỐNG KÊ CỬA" + (_toThongKe != "" ? $" (tờ {_toThongKe})" : "") + "; cửa tự bố trí theo quy tắc trong tệp cấu hình, kiến trúc sư điều chỉnh khi cần.");
            var maThang = KT.CauThang.Where(c => LaVp ? c.TrongVanPhong : true).Select(c => c.Ma).Distinct().ToList();
            if (maThang.Count > 0)
                dong.Add("Cầu thang " + string.Join(", ", maThang.Select(m => m + (ToChiTietThang.TryGetValue(m, out var to) ? $" (tờ {to})" : ""))) +
                    ": số trên mặt bậc là thứ tự bậc từ chân thang; đường gãy khúc là vị trí mặt phẳng cắt, phần thang phía trên vẽ nét đứt; CN là cao độ chiếu nghỉ.");
            else if (KT.OThang.Count > 0) dong.Add("Ô thang bộ khối văn phòng để trống: xem chi tiết thang.");
            if (LaVp) dong.Add("Diện tích phòng là diện tích thông thuỷ (đã trừ chiều dày tường), làm tròn 0,1 m².");
            dong.Add("Bản vẽ sinh tự động từ mô hình công trình. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.");
            for (int i = 0; i < dong.Count; i++) gc.Hang.Add(new[] { (i + 1) + ".", dong[i] });
            ds.Insert(0, gc);
            for (int i = BangThem.Count - 1; i >= 0; i--)
            {
                var (td, rong, hang) = BangThem[i];
                var bt = new BangChuanBi { TieuDe = td, CoHangTieuDe = true, HHang = 5.5 };
                for (int k = 0; k < rong.Length; k++) bt.Cot.Add(new CotBang(rong[k], k == 0));
                bt.Hang.AddRange(hang);
                ds.Insert(0, bt);
            }
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b == gc || BangThem.Any(x => x.TieuDe == b.TieuDe) ? 5.5 : 7);
            return ds;
        }
    }
}
