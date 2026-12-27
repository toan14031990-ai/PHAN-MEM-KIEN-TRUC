using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Phần dùng chung của mặt đứng và mặt cắt: hệ toạ độ hình chiếu (u ngang theo người nhìn, z cao độ),
    /// mốc cao độ bên trái (chữ tự giãn không chồng nhau), ghi chú vật liệu bên phải có đường dẫn, trục và kích thước phía dưới,
    /// hatch vùng vật liệu đã trừ lỗ cửa.</summary>
    public abstract class HinhDungCoSo : MatBangCoSo
    {
        /// <summary>Hướng nhìn (từ người xem vào công trình) và hướng tay phải người xem, trong toạ độ mặt bằng.</summary>
        protected readonly Diem2 _n, _r;

        protected HinhDungCoSo(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, Diem2 huongNhin) : base(m, c, tc)
        {
            _n = huongNhin.DonVi;
            _r = new Diem2(_n.Y, -_n.X);
        }

        protected MoHinhKienTruc KT => _m.KienTruc;
        protected MoHinhMai Mai => _m.KienTruc.Mai;
        protected override ThongTinHinh? HinhCuaTo => new(this is MatCat ? LoaiHinhVe.MatCat : LoaiHinhVe.MatDung, 0, _n);
        /// <summary>Toạ độ ngang trên hình chiếu của điểm mặt bằng.</summary>
        protected double U(Diem2 p) => p.Nhan(_r);
        protected double U(double x, double y) => U(new Diem2(x, y));
        /// <summary>Độ sâu theo hướng nhìn (lớn = xa người xem).</summary>
        protected double Sau(Diem2 p) => p.Nhan(_n);
        protected static Diem P(double u, double z) => new(u, z);

        // ───────────── nội dung chuẩn bị trước khi chọn tỷ lệ ─────────────

        /// <summary>Chỗ đặt ghi chú theo mẫu: phía trên hình, phía dưới đầu trục, hoặc cột bên phải.</summary>
        protected enum ViTriGhiChu { Tren, Duoi, Phai }

        protected sealed class GhiChuMuc
        {
            public string NoiDung = "";
            public ViTriGhiChu ViTri = ViTriGhiChu.Phai;
            public string Lop = "KT-GHICHU";
            /// <summary>Các điểm đích thử lần lượt (toạ độ hình chiếu); chọn điểm đầu tiên mà đường dẫn không cắt chữ.</summary>
            public List<Diem> Dich = new();
        }

        protected readonly List<(double Z, string Ten)> _cotCao = new();
        protected readonly List<GhiChuMuc> _ghiChu = new();
        /// <summary>Nội dung gốc (chưa đổi chữ hoa) của ghi chú, dùng khi đưa vào bảng.</summary>
        protected readonly Dictionary<GhiChuMuc, string> ChuThuong = new();
        protected readonly List<(double U, string Ten)> _truc = new();
        protected double U0, U1, Z0, Z1;
        private bool _daChuanBi;

        /// <summary>Tính phạm vi hình (U0..U1, Z0..Z1), danh sách cao độ, trục, ghi chú. Gọi một lần trước khi chọn tỷ lệ.</summary>
        protected abstract void ChuanBi();
        /// <summary>Vẽ hình (đường bao, hatch, cửa, kết cấu…). Chữ đặt bằng <see cref="MatBangCoSo.Them(Chu)"/> để tự tránh.</summary>
        protected abstract void VeHinh();
        protected virtual void VeSau() { }
        protected abstract List<BangChuanBi> BangRieng();

        private void DamBaoChuanBi()
        {
            if (_daChuanBi) return;
            ChuanBi(); _daChuanBi = true;
            // Mốc phụ (ray, vai cột, sàn văn phòng…) ghi ở cột bên phải kèm tên, để cột cao độ bên trái gọn như mẫu.
            foreach (var g in _cotCao.Where(c => !LaMocChinh(c.Ten)).GroupBy(c => Math.Round(c.Z)))
                GhiChu(NhanCaoDo(g.Key, string.Join(", ", g.Select(x => x.Ten).Distinct())), new[] { P(U1, g.Key) });
        }

        protected override IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => theoX ? _truc.Select(t => t.U) : Array.Empty<double>();
        protected override Hop HopNha { get { DamBaoChuanBi(); return new Hop(U0, Z0, U1, Z1); } }
        protected override IReadOnlyList<int> TyLeUuTien => new[] { 100, 150, 200 };
        public override IReadOnlyList<double> DuongCatUuTien { get { DamBaoChuanBi(); return _truc.Select(t => t.U).ToList(); } }
        public override IReadOnlyList<double> DuongCatUuTienY => Array.Empty<double>();

        /// <summary>Bề rộng một dòng ghi chú có đường dẫn, mm giấy: khoảng 24 lần cao chữ, dài hơn thì ngắt dòng.</summary>
        private double RongGhiChuToiDa => 24 * CoChuGhiChu;
        protected double CoChuCaoDo => Co(2.0);
        protected double CoChuGhiChu => Co(2.2);
        private double RongGhiChu => Phai.SelectMany(Dong).Select(d => DoDacChu.ChieuRong(d, CoChuGhiChu)).DefaultIfEmpty(20).Max();

        private List<string> Dong(GhiChuMuc g) => ToGiay.NgatGon(g.NoiDung, RongGhiChuToiDa, CoChuGhiChu);
        /// <summary>Từ gạch ngang đến chân dòng chữ phía trên, và đến đỉnh thân chữ dòng phía dưới (chừa dấu tiếng Việt), mm giấy.</summary>
        private double HoTrenGach => 0.35 * CoChuGhiChu + 0.5;
        private double HoDuoiGach => 0.6 * CoChuGhiChu + 0.6;
        private double CaoHangTren => Math.Max(6, HoTrenGach + (1.6 + DoDacChu.BuocDong * (_ghiChu.Where(g => g.ViTri == ViTriGhiChu.Tren).Select(g => Dong(g).Count).DefaultIfEmpty(1).Max() - 1)) * CoChuGhiChu + 0.8);
        /// <summary>Phần ghi chú nằm dưới gạch ngang (các dòng sau dòng đầu).</summary>
        private double CaoGhiChuDuoi => _ghiChu.Where(g => g.ViTri == ViTriGhiChu.Duoi).Select(g => Dong(g).Count - 1).DefaultIfEmpty(0).Max() is var n && n > 0
            ? HoDuoiGach + (1.35 + DoDacChu.BuocDong * (n - 1)) * CoChuGhiChu : 1;

        private IEnumerable<GhiChuMuc> Phai => _ghiChu.Where(g => g.ViTri == ViTriGhiChu.Phai);

        // Khoảng cách (mm giấy) đo từ bản vẽ mẫu mặt đứng, mặt cắt.
        private const double DimDung = 10, DimDungTong = 16, VuotTrai = 4, DimNgang = 6, GanDauTruc = 2.5;
        // Cột mốc cao độ dời ra và giãn theo cỡ chữ thật của khổ giấy (2,0 mm trình bày ở khổ lớn).
        private double CotMoc => Math.Max(28 + 8 * (CoChuCaoDo - 2.0),
            // Chữ cao độ không chạm số kích thước tổng nằm bên trái đường DimDungTong.
            DimDungTong + _c.KichThuoc.KhoangCachChu + 1.1 * _c.CoChu.KichThuoc + 1.3 + MocChinh.Select(z => DoDacChu.ChieuRong(CaoDo(z), CoChuCaoDo)).DefaultIfEmpty(0).Max());
        private double LopDim => 7.5 + 2 * (CoChuCaoDo - 2.0);
        private double RongMoc => 11 + 5 * (CoChuCaoDo - 2.0);

        /// <summary>Các mốc chính (đất, nền, sàn, đỉnh cột, đỉnh mái…) có đường cao độ chạy suốt hình và chuỗi kích thước đứng.</summary>
        private List<double> MocChinh => _cotCao.Where(c => LaMocChinh(c.Ten)).Select(c => Math.Round(c.Z)).Distinct().OrderBy(z => z).ToList();
        private static readonly HashSet<string> _tenChinh = new() { TenCaoDo.San, TenCaoDo.Nen, TenCaoDo.DinhCot, TenCaoDo.DinhMai, TenCaoDo.DinhSeno, TenCaoDo.DinhCuaTroi, TenCaoDo.DinhNocGio, "NỀN TẦNG 1", "SÀN MÁI", "ĐỈNH TƯỜNG CHẮN MÁI" };
        private static bool LaMocChinh(string ten) => _tenChinh.Contains(ten) || (ten.StartsWith("SÀN TẦNG", StringComparison.Ordinal) && !ten.Contains("VĂN PHÒNG"));

        /// <summary>Cột đặt từng mốc: hai mốc gần nhau (chữ chồng nhau) thì mốc sau dời sang cột kế bên trái.</summary>
        private List<int> CotCuaMoc(IReadOnlyList<double> z, double s)
        {
            var kq = new List<int>(); var dinh = new List<double>();
            for (int i = 0; i < z.Count; i++)
            {
                double z0 = i == 0 ? z[i] - 6.2 * s : z[i], z1 = i == 0 ? z[i] : z[i] + 6.2 * s;
                int c = 0; while (c < dinh.Count && dinh[c] > z0 + 1) c++;
                if (c == dinh.Count) dinh.Add(z1); else dinh[c] = z1;
                kq.Add(c);
            }
            return kq;
        }

        /// <summary>Hai trục gần nhau (hành lang nhà văn phòng ở tỷ lệ nhỏ) thì đầu trục so le hai hàng: chừa thêm chỗ để hàng dưới không đè tên hình.</summary>
        private double HangDauTrucPhu(double s)
        {
            double r = _c.DauTruc.BanKinh; var u = _truc.Select(t => t.U).OrderBy(x => x).ToList();
            return Enumerable.Range(1, Math.Max(0, u.Count - 1)).Any(i => (u[i] - u[i - 1]) / s < 2 * r + 0.8) ? 2 * r + 1.5 : 0;
        }

        private bool CoGhiChuDuoi => _ghiChu.Any(g => g.ViTri == ViTriGhiChu.Duoi);
        /// <summary>Từ mép phải hình đến cột ghi chú (mm giấy): ra khỏi thang lên mái, mái canopy nhìn nghiêng.</summary>
        private double CotGhiChu(double s) => Math.Max(12, Nho(1, s) + 4);
        private int SoHangTren(double s)
        {
            double rong = _ghiChu.Where(g => g.ViTri == ViTriGhiChu.Tren).Sum(g => RongGc(g, s) + 5 * s);
            return rong <= 0 ? 0 : rong < 0.85 * (U1 - U0) ? 1 : rong < 1.7 * (U1 - U0) ? 2 : 3;
        }
        private double RongGc(GhiChuMuc g, double s) => (Dong(g).Max(d => DoDacChu.ChieuRong(d, CoChuGhiChu)) + 1) * s;

        protected override double Chan(Phia phia, double s)
        {
            DamBaoChuanBi();
            return phia switch
            {
                Phia.Trai => DayTrai(s) + CotMoc + VuotTrai + 1 + (MocChinh.Count == 0 ? 0 : CotCuaMoc(MocChinh, s).Max()) * RongMoc,
                Phia.Phai => Math.Max(Math.Max(10, Nho(1, s) + 2), Phai.Any() ? CotGhiChu(s) + RongGhiChu + 2 : 0),
                Phia.Tren => 7 + (SoHangTren(s) > 0 ? 4 + CaoHangTren * SoHangTren(s) : 0),
                _ => DimNgang + (SoChuoiNgang - 1) * LopDim + GanDauTruc + 2 * _c.DauTruc.BanKinh + HangDauTrucPhu(s) + 2 + (CoGhiChuDuoi ? 6 + CaoGhiChuDuoi : 0),
            };
        }

        // ───────────── phụ kiện nhìn nghiêng hai bên nhà ─────────────

        private readonly List<(double U, int H, double Z, CanopyDinhVi C)> _canopyBen = new();
        private readonly List<(double U, int H, double Z)> _thangBen = new();
        /// <summary>Khung cổng mặt tiền nhìn nghiêng.</summary>
        private (double U, int H, double Z0, double Z1, double Nho)? _khungBen;
        private const double ThangNho = 1100;

        /// <summary>Mái canopy, thang lên mái ở hai mặt bên nhìn thấy (<paramref name="thay"/> lọc theo vị trí trên mặt bằng), nhô ra ngoài mép tường.
        /// Kích thước, cao độ bên trái được đẩy ra ngoài phần nhô như bản vẽ mẫu.</summary>
        protected void ChuanBiPhuKienBen(double uTrai, double uPhai, Func<Diem2, bool>? thay = null)
        {
            foreach (var c in PhuKienMau.Canopy(_m, _c).Where(c => Math.Abs(c.PhapTuyen.Nhan(_r)) > 0.5 && (thay == null || thay(c.Tam))))
            {
                int h = c.PhapTuyen.Nhan(_r) > 0 ? 1 : -1;
                if (!_canopyBen.Any(k => k.H == h && Math.Abs(k.Z - c.ZDay) < 1)) _canopyBen.Add((h > 0 ? uPhai : uTrai, h, c.ZDay, c));
            }
            if (MatTien.Dung(_m, _c) is { } mt && Math.Abs(mt.Ra.Nhan(_r)) > 0.5)
            {
                bool doc = mt.Ra.Y != 0; double g = (mt.Khung.S0 + mt.Khung.S1) / 2;
                var tam = doc ? new Diem2(g, mt.Ra.Y < 0 ? 0 : RongNha) : new Diem2(mt.Ra.X < 0 ? 0 : DaiNha, g);
                if (thay == null || thay(tam)) { int h = mt.Ra.Nhan(_r) > 0 ? 1 : -1; _khungBen = (h > 0 ? uPhai : uTrai, h, mt.Khung.Z0, mt.Khung.Z1, mt.Nho); Z1 = Math.Max(Z1, mt.Khung.Z1); }
            }
            if (PhuKienMau.ThangLenMai(_m, _c) is { } t)
            {
                double n = new Diem2(0, t.PhiaDau ? -1 : 1).Nhan(_r);
                if (Math.Abs(n) > 0.5 && (thay == null || thay(new Diem2(t.X, t.PhiaDau ? 0 : RongNha)))) _thangBen.Add((n > 0 ? uPhai : uTrai, n > 0 ? 1 : -1, t.ZDinh));
            }
        }

        /// <summary>Phần phụ kiện nhô ra ngoài phạm vi hình ở một bên, mm giấy.</summary>
        private double Nho(int h, double s) => _canopyBen.Where(c => c.H == h).Select(c => h * c.U + c.C.Vuon).Concat(_thangBen.Where(c => c.H == h).Select(c => h * c.U + ThangNho)).Concat(_khungBen is { } k && k.H == h ? new[] { h * k.U + k.Nho } : new double[0])
            .Select(x => (x - (h > 0 ? U1 : -U0)) / s).DefaultIfEmpty(0).Max();
        private double DayTrai(double s) => Nho(-1, s) is var n && n > 0 ? Math.Max(0, n + 4 - DimDung) : 0;

        protected void VePhuKienBen()
        {
            var md = _c.MatDung;
            if (_khungBen is { } kb) HinhChuNhat("KT-MD-KHUNG", kb.U, kb.Z0, kb.U + kb.H * kb.Nho, kb.Z1);
            foreach (var (u, h, z0, mai) in _canopyBen)
            {
                foreach (var t in mai.Treo.Take(1)) Duong("KT-CANOPY", P(u + h * t.Tren.Ra, t.Tren.Z), P(u + h * t.Duoi.Ra, t.Duoi.Z));
                if (_khungBen is { } k && k.H == h)
                {
                    // Chân khung cổng che phần trong của mái hiên.
                    double n = _khungBen?.Nho ?? 0; double zt = z0 + md.CanopyCao, vv = mai.Vuon;
                    DaTuyen("KT-CANOPY", new[] { P(u + h * n, z0), P(u + h * vv, z0), P(u + h * vv, zt - 250), P(u + h * (vv - 200), zt - 80), P(u + h * n, zt - 80 * n / (vv - 200)) }, false);
                    continue;
                }
                double z1 = z0 + md.CanopyCao, v = mai.Vuon;
                DaTuyen("KT-CANOPY", new[] { P(u, z0), P(u + h * v, z0), P(u + h * v, z1 - 250), P(u + h * (v - 200), z1 - 80), P(u, z1) }, false);
            }
            const string L = PhuKienMau.LopThangMai;
            // Block: gốc ở mặt ngoài tường, cốt ±0.000, trục X ra ngoài nhà.
            foreach (var (u, h, z) in _thangBen)
                PhuKienMau.ChenThangMai(_to, $"BEN_{z:0}", P(u, 0), k =>
                {
                    void Ln(double x0, double y0, double x1, double y1) => k.Add(new DuongThang(L, new Diem(x0, y0), new Diem(x1, y1)));
                    foreach (var d in new[] { 350.0, 410.0 }) Ln(d, 0, d, z);
                    foreach (var d in new[] { 560.0, 710.0, 860.0, ThangNho }) Ln(d, 2500, d, z);
                    for (double y = 2500; y <= z + 1; y += 750) Ln(350, Math.Min(y, z), ThangNho, Math.Min(y, z));
                    for (double y = 1200; y < z - 1000; y += 2400) k.Add(new DaTuyen(L, new[] { new Diem(0, y), new Diem(350, y), new Diem(350, y + 60), new Diem(0, y + 60) }, true));
                }, latX: h < 0);
        }

        /// <summary>Hoành độ mép lỗ cửa cho chuỗi kích thước trong cùng (mặt đứng); trống thì bỏ chuỗi này.</summary>
        protected readonly List<double> _mepCua = new();
        /// <summary>Hai mép ngoài tường, để chuỗi trục có đoạn chiều dày tường như mẫu.</summary>
        protected (double A, double B)? _mepNha;
        private int SoChuoiNgang => (_mepCua.Count > 0 ? 1 : 0) + (_truc.Count > 2 || _mepNha != null ? 2 : 1);

        protected override List<BangChuanBi> ChuanBiBang() { DamBaoChuanBi(); return BangRieng(); }

        protected override void VeNoiDung()
        {
            VeHinh();
            VeTrucKichThuoc();
            VeCotCao();
            VeGhiChuTren();
            VeGhiChuDuoi();
            VeGhiChu();
            VeSau();
        }

        // ───────────── tiện ích vẽ ─────────────

        protected static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
        protected static string NhanCaoDo(double z, string ten) => $"{CaoDo(z)} {ten}";
        protected static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        protected void Duong(string lop, Diem a, Diem b, string? nhom = null) => _to.Them(new DuongThang(lop, a, b) { Nhom = nhom });
        protected void DaTuyen(string lop, IEnumerable<Diem> d, bool kin) => _to.Them(new DaTuyen(lop, d, kin));
        protected void HinhChuNhat(string lop, double u0, double z0, double u1, double z1) => DaTuyen(lop, new[] { P(u0, z0), P(u1, z0), P(u1, z1), P(u0, z1) }, true);

        /// <summary>Tô vùng lồi trừ các lỗ (cửa), mỗi mảnh một hatch; đường bao vùng vẽ riêng nếu cần.</summary>
        protected void ToVung(string lop, IReadOnlyList<Diem> vung, IEnumerable<Hop> lo, MauToMau mau, double tyLeMau, double goc = 0)
        {
            foreach (var m in DaGiac.TruLo(vung, lo))
            {
                var h = Hop.BaoQuanh(m);
                if (h.Rong < 0.3 * _s || h.Cao < 0.3 * _s) continue; // mảnh quá nhỏ trên giấy
                _to.Them(new ToMau(lop, m, mau) { TyLeMau = tyLeMau });
            }
        }

        /// <summary>Nền màu vật liệu, vẽ trước nét và hatch của mảng đó.</summary>
        protected void ToNen(IEnumerable<Diem> bien, (byte R, byte G, byte B) mau) => _to.Them(new ToMau(MauMatNgoai.Lop, bien, MauToMau.Dac) { MauRieng = mau });
        protected void ToNen(IReadOnlyList<Diem> bien, IEnumerable<Hop> lo, (byte R, byte G, byte B) mau) { foreach (var m in DaGiac.TruLo(bien, lo)) ToNen(m, mau); }

        /// <summary>Nền màu của một cửa: nan cuốn, lá louver, cánh gỗ hay thép tô kín; cửa kính tô khung rồi tới kính bên trong.</summary>
        protected void ToNenCua(Hop h, CuaDinhVi c)
        {
            bool Co(string t) => c.VatLieu.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0;
            var dac = c.Loai switch
            {
                LoaiCua.CuaCuon => MauMatNgoai.CuaCuon,
                LoaiCua.Louver => MauMatNgoai.Lam,
                LoaiCua.CuaSo => ((byte, byte, byte)?)null,
                _ when Co("kính") => null,
                _ when Co("gỗ") => MauMatNgoai.CuaGo,
                _ when Co("nhựa") => MauMatNgoai.CuaNhua,
                _ => MauMatNgoai.CuaThep,
            };
            ToNen(DaGiac.TuHop(h), dac ?? MauMatNgoai.KhungCua);
            double e = Math.Min(50, h.Rong / 10);
            if (dac == null) ToNen(DaGiac.TuHop(new Hop(h.XMin + e, h.YMin + e, h.XMax - e, h.YMax - e)), Co("Vách kính") ? MauMatNgoai.KinhTien : MauMatNgoai.Kinh);
        }

        /// <summary>Hoành độ đáy dải hình (dưới mặt đất) để đặt kích thước trục.</summary>
        protected virtual double ZDuoiHinh => Z0;

        private double _dayDauTruc;

        private void VeTrucKichThuoc()
        {
            _dayDauTruc = ZDuoiHinh;
            if (_truc.Count == 0) return;
            var us = _truc.Select(t => t.U).ToList();
            var mep = _mepNha is var (ma, mb) ? new List<double> { ma, mb } : new List<double>();
            double y = ZDuoiHinh - DimNgang * _s;
            double yCua = y;
            if (_mepCua.Count > 0) y -= LopDim * _s;
            ChuoiKichThuoc(Phia.Duoi, GopGan(us.Concat(mep)), y);
            // Chuỗi mép cửa đặt sau để số của đoạn hẹp tránh số của chuỗi trục ngay dưới.
            if (_mepCua.Count > 0) ChuoiKichThuoc(Phia.Duoi, GopGan(us.Concat(mep).Concat(_mepCua)), yCua);
            if (_truc.Count > 2 || mep.Count > 0) { y -= LopDim * _s; ChuoiKichThuoc(Phia.Duoi, new List<double> { us.Concat(mep).Min(), us.Concat(mep).Max() }, y); }
            double r = _c.DauTruc.BanKinh * _s;
            double zTam = y - GanDauTruc * _s - r;
            var ds = _truc.OrderBy(t => t.U).Select(t => new Truc(t.Ten, Core.MoHinh.PhuongTruc.Ngang, t.U, false, 0)).ToList();
            var hang = DatDauTruc(ds, zTam, -1, true);
            for (int i = 0; i < ds.Count; i++)
            {
                Duong("KT-MD-TRUC", P(ds[i].ToaDo, hang[i] + r), P(ds[i].ToaDo, Z1 + 4 * _s));
                VeVongTruc(P(ds[i].ToaDo, hang[i]), ds[i].Ten, r);
            }
            _dayDauTruc = hang.Min() - r;
        }

        /// <summary>Sắp xếp và bỏ các điểm cách nhau dưới 30 mm (mép cửa trùng trục).</summary>
        private static List<double> GopGan(IEnumerable<double> ds)
        {
            var kq = new List<double>();
            foreach (var v in ds.OrderBy(v => v)) if (kq.Count == 0 || v - kq[kq.Count - 1] > 30) kq.Add(v);
            return kq;
        }

        // ───────────── cao độ và kích thước đứng (bên trái) ─────────────

        private void VeCotCao()
        {
            var z = MocChinh;
            if (z.Count == 0) return;
            var cot = CotCuaMoc(z, _s);
            double u0 = U0 - DayTrai(_s) * _s; // mép trái đã trừ phần canopy, thang nhô ra
            double xTrai = u0 - (CotMoc + VuotTrai + cot.Max() * RongMoc) * _s, xPhai = U1 + 8 * _s;
            ChuoiKichThuoc(Phia.Trai, z, u0 - DimDung * _s);
            if (z.Count > 2) ChuoiKichThuoc(Phia.Trai, new List<double> { z[0], z[z.Count - 1] }, u0 - DimDungTong * _s);
            for (int i = 0; i < z.Count; i++)
            {
                string nhom = "CD-" + i;
                double x = u0 - (CotMoc + cot[i] * RongMoc) * _s, h = i == 0 ? -1 : 1; // mốc thấp nhất (mặt đất) lật xuống dưới
                Duong("KT-MD-TRUC", P(xTrai, z[i]), P(i == 0 ? U0 : xPhai, z[i]), nhom);
                double b = 1.4 * _s, cao = 1.15 * _s, gach = 2.3 * _s;
                _to.Them(new ToMau("KT-COTCAO", new[] { P(x, z[i]), P(x - b, z[i] + h * cao), P(x + b, z[i] + h * cao) }, MauToMau.Dac) { Nhom = nhom });
                Duong("KT-COTCAO", P(x, z[i]), P(x, z[i] + h * 5.1 * _s), nhom);
                Duong("KT-COTCAO", P(x - b, z[i] + h * gach), P(x + 7.8 * _s, z[i] + h * gach), nhom);
                Them(new Chu { Lop = "KT-COTCAO-CHU", NoiDung = CaoDo(z[i]), ViTri = P(x + 0.8 * _s, z[i] + h * (gach + 0.5 * _s)), ChieuCao = CoChuCaoDo * _s, CanLe = h > 0 ? CanLe.TraiDuoi : CanLe.TraiTren, KieuChu = "NX_GHICHU", Nhom = nhom,
                    DoiTuong = new MocCaoDo(z[i], _cotCao.Where(c => Math.Round(c.Z) == z[i]).Select(c => c.Ten).Distinct().ToList()) });
            }
        }

        // ───────────── ghi chú phía trên và phía dưới hình (theo mẫu) ─────────────

        private void VeGhiChuTren()
        {
            var ds = _ghiChu.Where(g => g.ViTri == ViTriGhiChu.Tren && g.Dich.Count > 0).ToList();
            if (ds.Count == 0) return;
            int hang = SoHangTren(_s);
            // Rải đều các ghi chú theo chiều ngang, mỗi ghi chú chọn điểm đích gần chỗ của mình nhất.
            ds = ds.OrderBy(g => g.Dich.Average(p => p.X)).ToList();
            var dich = ds.Select((g, i) => g.Dich.OrderBy(p => Math.Abs(p.X - (U0 + (U1 - U0) * (i + 0.35) / ds.Count))).First()).ToList();
            var rong = ds.Select(g => RongGc(g, _s)).ToList(); var xs = new double[ds.Count];
            var cuoi = Enumerable.Repeat(U0, hang).ToArray(); var mepPhai = Enumerable.Repeat(U1 + 6 * _s, hang).ToArray();
            for (int i = 0; i < ds.Count; i++) { xs[i] = Math.Max(dich[i].X, cuoi[i % hang] + 4 * _s); cuoi[i % hang] = xs[i] + rong[i]; }
            // Hết chỗ bên phải thì đẩy cả các ghi chú trước nó trong hàng sang trái, không để chữ chồng nhau.
            for (int i = ds.Count - 1; i >= 0; i--) { xs[i] = Math.Min(xs[i], mepPhai[i % hang] - rong[i]); mepPhai[i % hang] = xs[i] - 4 * _s; }
            // Hình hẹp phải xếp nhiều hàng: đường dẫn của hàng trên phải lọt giữa các ghi chú hàng dưới.
            Hop HopChu(int i) { double yb = Z1 + (9 + CaoHangTren * (i % hang)) * _s; return new Hop(xs[i], yb, xs[i] + rong[i], yb + (HoTrenGach + (Dong(ds[i]).Count - 1) * DoDacChu.BuocDong * CoChuGhiChu + CoChuGhiChu) * _s); }
            var chon = new IReadOnlyList<Diem>?[ds.Count];
            for (int i = 0; i < ds.Count; i++)
            {
                int h = i % hang; if (h == 0) continue;
                double y = Z1 + (9 + CaoHangTren * h) * _s, w = rong[i];
                var duoi = Enumerable.Range(0, ds.Count).Where(j => j % hang < h).Select(j => HopChu(j).No(0.5 * _s)).ToList();
                int Cham(IReadOnlyList<Diem> duong) => duoi.Count(o => DuongDanGhiChu.QuaHop(o, duong));
                var d0 = DichGan(ds[i], dich[i], xs[i], w);
                if (Cham(DuongDanGhiChu.Dung(d0, P(Math.Min(Math.Max(d0.X, xs[i]), xs[i] + w), y))) == 0) continue;
                double tu = i - hang >= 0 ? xs[i - hang] + rong[i - hang] + 4 * _s : U0 - 25 * _s, den = (i + hang < ds.Count ? xs[i + hang] - 4 * _s : U1 + 6 * _s) - w;
                var thu = Enumerable.Range(0, Math.Max(1, (int)((den - tu) / _s) + 1)).Select(k => tu + k * _s).Append(xs[i]);
                var tot = (from x in thu
                           from d in ds[i].Dich
                           from gx in new[] { Math.Min(Math.Max(d.X, x), x + w), x, x + w }.Distinct()
                           from duong in new[] { DuongDanGhiChu.Dung(d, P(gx, y)), new[] { d, P(gx, y) } }
                           orderby Cham(duong), Math.Abs(gx - d.X) + 0.3 * Math.Abs(x - xs[i]) + (duong.Count == 2 ? 3 * _s : 0)
                           select (X: x, Duong: duong)).First();
                xs[i] = tot.X; chon[i] = tot.Duong;
            }
            for (int i = 0; i < ds.Count; i++)
            {
                var g = ds[i]; int h = i % hang; double w = rong[i], x = xs[i];
                // Ghi chú đã bị đẩy khỏi điểm đích ban đầu: chọn lại điểm đích gần chữ nhất để các đường dẫn không bắt chéo.
                var d = DichGan(g, dich[i], x, w);
                double y = Z1 + (9 + CaoHangTren * h) * _s;
                string nhom = "GT-" + i;
                var dong = Dong(g);
                for (int k = 0; k < dong.Count; k++)
                    Them(new Chu { Lop = "KT-CHU", NoiDung = dong[k], ViTri = P(x + 0.5 * _s, y + (HoTrenGach + (dong.Count - 1 - k) * DoDacChu.BuocDong * CoChuGhiChu) * _s), ChieuCao = CoChuGhiChu * _s, CanLe = CanLe.TraiDuoi, KieuChu = "NX_GHICHU", Nhom = nhom });
                Duong("KT-GHICHU", P(x, y), P(x + w, y), nhom);
                if (chon[i] is { } duong) DuongDanGhiChu.Ve(_to, "KT-GHICHU", duong, _s, nhom);
                else DanMuiTen(P(Math.Min(Math.Max(d.X, x), x + w), y), d, nhom);
            }
        }

        private static Diem DichGan(GhiChuMuc g, Diem dich, double x, double w) =>
            dich.X >= x && dich.X <= x + w ? dich : g.Dich.OrderBy(p => Math.Max(0, Math.Max(x - p.X, p.X - x - w))).First();

        private void VeGhiChuDuoi()
        {
            var ds = _ghiChu.Where(g => g.ViTri == ViTriGhiChu.Duoi && g.Dich.Count > 0).ToList();
            double cuoi = U0, y = _dayDauTruc - 6 * _s;
            for (int i = 0; i < ds.Count; i++)
            {
                var g = ds[i]; double w = RongGc(g, _s);
                double muc = U0 + (U1 - U0) * (0.2 + 0.6 * i / ds.Count);
                // Đường dẫn đứng đi qua dải kích thước và giữa hai đầu trục: chọn điểm không chạm chữ nào.
                double r = (_c.DauTruc.BanKinh + 1) * _s;
                var d = g.Dich.OrderBy(p => _truc.Any(t => Math.Abs(t.U - p.X) < r) ? 1 : 0).ThenBy(p => _daDat.Count(h => h.No(0.5 * _s).CatDoan(p, P(p.X, y)))).ThenBy(p => Math.Abs(p.X - muc)).First();
                // Đường dẫn đi lên từ đầu trái gạch ngang; hết chỗ bên phải thì từ đầu phải, để không cắt qua dòng chữ trên gạch.
                double x = d.X + w > U1 + 6 * _s && d.X - w >= cuoi ? d.X - w : Math.Max(d.X, cuoi);
                cuoi = x + w + 4 * _s;
                string nhom = "GD-" + i;
                var dong = Dong(g);
                Them(new Chu { Lop = "KT-CHU", NoiDung = dong[0], ViTri = P(x + 0.5 * _s, y + HoTrenGach * _s), ChieuCao = CoChuGhiChu * _s, CanLe = CanLe.TraiDuoi, KieuChu = "NX_GHICHU", Nhom = nhom });
                for (int k = 1; k < dong.Count; k++)
                    Them(new Chu { Lop = "KT-CHU", NoiDung = dong[k], ViTri = P(x + 0.5 * _s, y - (HoDuoiGach + (k - 1) * DoDacChu.BuocDong * CoChuGhiChu) * _s), ChieuCao = CoChuGhiChu * _s, CanLe = CanLe.TraiTren, KieuChu = "NX_GHICHU", Nhom = nhom });
                Duong("KT-GHICHU", P(x, y), P(x + w, y), nhom);
                DanMuiTen(P(Math.Min(Math.Max(d.X, x), x + w), y), d, nhom);
            }
        }

        private void DanMuiTen(Diem tu, Diem den, string nhom) => DuongDanGhiChu.Ve(_to, "KT-GHICHU", DuongDanGhiChu.Dung(den, tu), _s, nhom);

        /// <summary>Xếp các nhãn theo một cột: giữ thứ tự, cách nhau ít nhất <paramref name="buoc"/>, gần vị trí mong muốn nhất.</summary>
        protected static List<double> XepCot(List<double> muon, double buoc, double duoi, double tren)
        {
            int n = muon.Count;
            var y = muon.ToList();
            for (int lap = 0; lap < 50; lap++)
            {
                bool doi = false;
                for (int i = 1; i < n; i++)
                    if (y[i] - y[i - 1] < buoc - 1e-6)
                    {
                        double giua = (y[i] + y[i - 1]) / 2;
                        y[i - 1] = giua - buoc / 2; y[i] = giua + buoc / 2; doi = true;
                    }
                if (y.Count > 0 && y[0] < duoi) { double d = duoi - y[0]; for (int i = 0; i < n; i++) y[i] += d; doi = true; }
                if (y.Count > 0 && y[n - 1] > tren) { double d = y[n - 1] - tren; for (int i = 0; i < n; i++) y[i] -= d; doi = true; }
                if (!doi) break;
            }
            // Bảo đảm khoảng cách tối thiểu (đẩy lên) sau khi cân bằng.
            for (int i = 1; i < n; i++) if (y[i] - y[i - 1] < buoc) y[i] = y[i - 1] + buoc;
            return y;
        }

        // ───────────── ghi chú vật liệu (bên phải) ─────────────

        private void VeGhiChu()
        {
            if (!Phai.Any()) return;
            double ch = CoChuGhiChu * _s, dong = ch * DoDacChu.BuocDong;
            double xChu = U1 + CotGhiChu(_s) * _s;
            var ds = Phai.Where(g => g.Dich.Count > 0).ToList(); var dongs = ds.Select(Dong).ToList();
            var xep = DuongDanGhiChu.Xep(ds.Select((g, i) => new DuongDanGhiChu.Muc { Dich = g.Dich.Take(12).ToList(), SoDong = dongs[i].Count }).ToList(),
                xChu, Z0, 1e9, dong, _s, _daDat);
            for (int i = 0; i < ds.Count; i++)
            {
                string nhom = "GC-" + i;
                for (int k = 0; k < dongs[i].Count; k++)
                    Them(new Chu { Lop = "KT-CHU", NoiDung = dongs[i][k], ViTri = P(xChu, xep[i].YTren - k * dong), ChieuCao = ch, CanLe = CanLe.TraiGiua, KieuChu = "NX_GHICHU", Nhom = nhom });
                DuongDanGhiChu.Ve(_to, "KT-GHICHU", xep[i].Duong, _s, nhom);
            }
        }

        /// <summary>Thêm ghi chú với các điểm đích thử dần.</summary>
        protected void GhiChu(string noiDung, IEnumerable<Diem> dich, ViTriGhiChu viTri = ViTriGhiChu.Phai)
        {
            var ds = dich.ToList();
            if (_tc.Gon || ds.Count == 0 || string.IsNullOrWhiteSpace(noiDung)) return;
            var cu = _ghiChu.FirstOrDefault(g => g.NoiDung == noiDung.ToUpperInvariant());
            if (cu != null) return;
            var g = new GhiChuMuc { NoiDung = noiDung.ToUpperInvariant(), Dich = ds, ViTri = viTri };
            _ghiChu.Add(g); ChuThuong[g] = noiDung;
        }

        /// <summary>Các điểm thử trong một vùng chữ nhật, ưu tiên phía phải (gần cột ghi chú), tránh các lỗ.</summary>
        protected static IEnumerable<Diem> DiemTrongVung(double u0, double z0, double u1, double z1, IEnumerable<Hop> lo)
        {
            var l = lo.ToList();
            double zm = (z0 + z1) / 2;
            // Chừa cả dải mã cửa ghi dưới / cạnh lỗ.
            bool Trong(double u, double z) => !l.Any(h => u > h.XMin - 100 && u < h.XMax + 900 && z > h.YMin - 900 && z < h.YMax + 100);
            for (int k = 1; k <= 24; k++)
            {
                double u = u1 - (u1 - u0) * (k - 0.5) / 24;
                foreach (var z in new[] { zm, z0 + (z1 - z0) * 0.3, z0 + (z1 - z0) * 0.7 })
                    if (Trong(u, z)) yield return P(u, z);
            }
            // Vùng rộng nhiều hàng cửa (xưởng nhiều tầng): thêm điểm sát mép phải, nhiều cao độ – đường dẫn ngắn, ít cắt mã cửa.
            double buoc = Math.Min(500, (u1 - u0) / 60);
            for (int k = 1; k <= 12; k++)
                for (int j = 1; j <= 9; j++)
                {
                    double u = u1 - k * buoc, z = z0 + (z1 - z0) * j / 10;
                    if (Trong(u, z)) yield return P(u, z);
                }
        }

        /// <summary>Vẽ một cửa nhìn chính diện (mặt đứng, mặt cắt) theo block cửa của mẫu, không ghi mã.</summary>
        /// <summary>Cửa trên mặt đứng, mặt cắt: mỗi mã cửa một block, gốc ở góc dưới trái lỗ cửa.</summary>
        protected void VeCuaDung(Hop h, CuaDinhVi c) => DongKhoiCua(h, c, LePhai(c) ? "_LP" : "", () => { ToNenCua(h, c); VeNetCuaDung(h, c); });
        /// <summary>Cửa một cánh có bản lề nằm bên phải trên hình đang vẽ (cùng một cửa, nhìn từ ngoài và từ trong thì khác bên).</summary>
        private bool LePhai(CuaDinhVi c) => c.MoQuay && !c.HaiCanh && (c.BanLe == BanLeCua.Trai) != (c.Huong.Nhan(_r) > 0);

        /// <summary>Đóng các nét do <paramref name="ve"/> vẽ thành block <see cref="KhoiCuaDung"/> + mã cửa rồi chèn vào chỗ cũ.</summary>
        protected void DongKhoiCua(Hop h, CuaDinhVi c, string duoi, Action ve)
        {
            // Nan cửa cuốn, lá louver thưa ra ở tỷ lệ nhỏ nên block của tỷ lệ đó mang tên riêng.
            string ten = KhoiCuaDung + ThuVienCua.TenKhoi(c.Ma).Substring("NX_CUA_".Length) + duoi + (_s > 166 && c.Loai is (LoaiCua.CuaCuon or LoaiCua.Louver) ? "_" + _s.ToString("0") : "");
            int dau = _to.ThucThe.Count;
            ve();
            var net = _to.ThucThe.Skip(dau).ToList();
            _to.ThucThe.RemoveRange(dau, net.Count);
            if (!_to.Khoi.ContainsKey(ten))
            {
                Diem V(Diem d) => new(Math.Round(d.X - h.XMin, 3), Math.Round(d.Y - h.YMin, 3));
                var k = new KhoiVe { Ten = ten, RongX = h.Rong, CaoY = h.Cao };
                foreach (var t in net)
                    k.ThucThe.Add(t switch
                    {
                        DuongThang d => new DuongThang(d.Lop, V(d.Dau), V(d.Cuoi)),
                        DaTuyen d => new DaTuyen(d.Lop, d.Dinh.Select(V), d.Kin),
                        ToMau m => new ToMau(m.Lop, m.Bien.Select(V), m.Mau) { TyLeMau = m.TyLeMau, MauRieng = m.MauRieng },
                        _ => throw new InvalidOperationException("Nét cửa không đóng được thành block: " + t.GetType().Name),
                    });
                _to.Khoi[ten] = k;
            }
            _to.Them(new ChenKhoi { Lop = "KT-MD-CUA", TenKhoi = ten, ViTri = new Diem(h.XMin, h.YMin), DoiTuong = c });
        }

        /// <summary>Ghi chỗ các cửa của mặt tường đang vẽ (kể cả cửa đã xóa) để bấm được trên khung xem trước.</summary>
        protected void GhiChoCua(IEnumerable<(Hop Hop, CuaDinhVi Cua)> lo, ICollection<TuongDinhVi> tuong, Func<int, double> cot)
        {
            foreach (var (h, c) in lo) _to.CuaMatDung.Add((c, false, h.XMin, h.YMin, h.XMax, h.YMax));
            foreach (var c in KT.CuaDaXoa.Where(c => c.Tuong != null && tuong.Contains(c.Tuong)))
            {
                double u = U(c.Tam), z = cot(c.Tang) + c.CaoDoBau;
                _to.CuaMatDung.Add((c, true, u - c.Rong / 2, z, u + c.Rong / 2, z + c.Cao));
            }
        }

        public const string KhoiCuaDung = "NX_CUADUNG_";

        protected void VeNetCuaDung(Hop h, CuaDinhVi c) => NetCuaDung(h, c.Loai, c.HaiCanh, _sIn, Duong2, DaTuyen, LaVachKinh(c.VatLieu), LePhai(c), c.LaLoiVaoTrenCao, d => _to.Them(new ToMau(LopLoiVao, d, MauToMau.Dac)), (int?)c.SoO ?? 0);
        internal static bool LaVachKinh(string vatLieu) => LoiVaoTrenCao.LaVachKinh(vatLieu);
        /// <summary>Lối vào từ trên cao: ô giữa rộng quá 1200 thì hai cánh; hai dòng chữ mặt trong theo QCVN 06:2022/BXD, 6.3.3.</summary>
        public static int SoCanhLoiVao(double rongO) => rongO > 1200 ? 2 : 1;
        public static readonly string[] ChuLoiVao = { "LỐI VÀO TỪ TRÊN CAO", "KHÔNG ĐƯỢC GÂY CẢN TRỞ" };
        /// <summary>Cao độ mép dưới ô mở so với sàn (bậu cộng khung 50), các giá trị khác nhau nối bằng dấu phẩy.</summary>
        internal static string MepDuoiLoiVao(IEnumerable<CuaDinhVi> cua) => string.Join(", ", cua.Where(c => c.LaLoiVaoTrenCao).Select(c => Math.Round(c.CaoDoBau + 50)).Distinct().OrderBy(z => z).Select(z => z.ToString("0")));
        /// <summary>Lớp nét đỏ của tam giác lối vào từ trên cao; cạnh tam giác dán mặt ngoài kính.</summary>
        internal const string LopLoiVao = "KT-CHIULUA"; internal const double CanhTamGiac = 300;
        /// <summary>Tam giác đều cạnh cho trước, đỉnh lên trên, tâm chiều cao ở điểm cho trước.</summary>
        internal static Diem[] TamGiacDeu(double u, double z, double canh) => new[] { P(u - canh / 2, z - canh * 0.4330127), P(u + canh / 2, z - canh * 0.4330127), P(u, z + canh * 0.4330127) };
        /// <summary>Chia ô vách kính: số ô theo bề ngang và cao độ đố ngang (0 = không có), dùng chung cho CAD và SketchUp.</summary>
        public static (int SoO, double ZDo) ChiaVachKinh(double rong, double cao) => LoiVaoTrenCao.ChiaVachKinh(rong, cao);
        private void Duong2(string lop, Diem a, Diem b) => Duong(lop, a, b);

        /// <summary>Nét cửa nhìn chính diện, dùng chung cho mặt đứng, mặt cắt và tờ chi tiết cửa để ba chỗ vẽ giống nhau.</summary>
        internal static void NetCuaDung(Hop h, LoaiCua loai, bool haiCanh, double sIn, Action<string, Diem, Diem> Duong, Action<string, IEnumerable<Diem>, bool> DaTuyen, bool vachKinh = false, bool lePhai = false, bool loiVao = false, Action<IEnumerable<Diem>>? ToDo = null, int soO = 0)
        {
            void HinhChuNhat(string lop, double u0, double z0, double u1, double z1) => DaTuyen(lop, new[] { P(u0, z0), P(u1, z0), P(u1, z1), P(u0, z1) }, true);
            // Ba nét phản quang chéo trong ô kính.
            void Kinh(double a, double z0, double b2, double z1)
            {
                double w = b2 - a, ca = z1 - z0; if (w < 200 || ca < 200) return;
                double d = Math.Min(w, ca) * 0.45;
                foreach (var t in new[] { 0.35, 0.5, 0.65 })
                {
                    double u = a + w * t, z = z0 + ca * 0.5;
                    Duong("KT-KINH", P(Math.Max(a, u - d / 2), z - d / 2), P(Math.Min(b2, u + d / 2), z + d / 2));
                }
            }
            // Cánh mở quay của lối vào từ trên cao: khung cánh, nét chỉ bản lề, tam giác đỏ.
            void CanhLoiVao(double x0, double z0, double x1, double z1)
            {
                int so = SoCanhLoiVao(x1 - x0); double r = (x1 - x0) / so;
                for (int k = 0; k < so; k++)
                {
                    double p = x0 + r * k, q = p + r, bl = k == 0 ? p : q, mo = k == 0 ? q : p;
                    HinhChuNhat("KT-MD-CUA-CT", p, z0, q, z1);
                    Duong("KT-CUA-KHUAT", P(mo, z1), P(bl, (z0 + z1) / 2)); Duong("KT-CUA-KHUAT", P(bl, (z0 + z1) / 2), P(mo, z0));
                    var tg = TamGiacDeu((p + q) / 2, z0 + (z1 - z0) * 0.62, CanhTamGiac); DaTuyen(LopLoiVao, tg, true); ToDo?.Invoke(tg);
                }
            }
            {
                DaTuyen("KT-MD-CUA", DaGiac.TuHop(h), true);
                const string L = "KT-MD-CUA-CT";
                double e = Math.Min(60, h.Rong / 10);
                switch (loai)
                {
                    case LoaiCua.CuaCuon:
                        for (double z = h.YMin + 150; z < h.YMax - 1; z += Math.Max(150, 0.5 * sIn)) Duong(L, P(h.XMin, z), P(h.XMax, z));
                        break;
                    case LoaiCua.Louver:
                    {
                        // Mẫu A01: khung trong lùi 50, đố đứng đôi giữa, lá louver.
                        HinhChuNhat(L, h.XMin + 50, h.YMin + 50, h.XMax - 50, h.YMax - 50);
                        double ug = h.Tam.X;
                        if (h.Rong >= 1800) { Duong(L, P(ug - 25, h.YMin + 50), P(ug - 25, h.YMax - 50)); Duong(L, P(ug + 25, h.YMin + 50), P(ug + 25, h.YMax - 50)); }
                        for (double z = h.YMin + 150; z < h.YMax - 99; z += Math.Max(100, 0.33 * sIn))
                        {
                            if (h.Rong >= 1800) { Duong(L, P(h.XMin + 50, z), P(ug - 25, z)); Duong(L, P(ug + 25, z), P(h.XMax - 50, z)); }
                            else Duong(L, P(h.XMin + 50, z), P(h.XMax - 50, z));
                        }
                        break;
                    }
                    case LoaiCua.CuaSo when soO > 0 && !vachKinh:
                    {
                        // Người dùng chọn số ô: các ô kính bằng nhau, cao suốt cửa.
                        var o = LoiVaoTrenCao.CacOKinh(h.Rong, soO); double ez = Math.Min(50, h.Cao / 20);
                        for (int k = 0; k < soO; k++)
                        {
                            if (loiVao && k == soO / 2) { CanhLoiVao(h.XMin + o[k].X0, h.YMin + ez, h.XMin + o[k].X1, h.YMax - ez); continue; }
                            HinhChuNhat(L, h.XMin + o[k].X0, h.YMin + ez, h.XMin + o[k].X1, h.YMax - ez);
                            Kinh(h.XMin + o[k].X0, h.YMin + ez, h.XMin + o[k].X1, h.YMax - ez);
                        }
                        break;
                    }
                    case LoaiCua.CuaSo when loiVao && !vachKinh:
                    {
                        var (a0, c0, a1, c1) = LoiVaoTrenCao.OMo(h.Rong, h.Cao, false); double x0 = h.XMin + a0, z0 = h.YMin + c0, x1 = h.XMin + a1, z1 = h.YMin + c1;
                        if (a0 > 60)
                        {
                            // Ô bên và ô thoáng cố định quanh ô mở.
                            foreach (var (p, q) in new[] { (h.XMin + 50, x0 - 50 * h.Rong / 3000), (x1 + 50 * h.Rong / 3000, h.XMax - 50) }) { HinhChuNhat(L, p, z0, q, z1); HinhChuNhat(L, p, h.YMax - 600, q, h.YMax - 50); }
                            HinhChuNhat(L, x0, h.YMax - 600, x1, h.YMax - 50);
                        }
                        CanhLoiVao(x0, z0, x1, z1);
                        break;
                    }
                    case LoaiCua.CuaSo when vachKinh:
                    {
                        // Vách kính mặt tiền: đố đứng chia đều, đố ngang tách hàng ô lật phía trên.
                        var (n, zd) = ChiaVachKinh(h.Rong, h.Cao);
                        HinhChuNhat(L, h.XMin + 50, h.YMin + 50, h.XMax - 50, h.YMax - 50);
                        for (int k = 1; k < n; k++) foreach (var d in new[] { -25, 25 }) { double u = h.XMin + h.Rong * k / n + d; Duong(L, P(u, h.YMin + 50), P(u, h.YMax - 50)); }
                        if (zd > 0) foreach (var d in new[] { -25, 25 }) Duong(L, P(h.XMin + 50, h.YMin + zd + d), P(h.XMax - 50, h.YMin + zd + d));
                        int mo = loiVao ? n / 2 : -1;
                        if (loiVao) { var o = LoiVaoTrenCao.OMo(h.Rong, h.Cao, true); CanhLoiVao(h.XMin + o.X0, h.YMin + o.Z0, h.XMin + o.X1, h.YMin + o.Z1); }
                        for (int k = 0; k < n; k += 2) if (k != mo) Kinh(h.XMin + h.Rong * k / n + 50, h.YMin + 50, h.XMin + h.Rong * (k + 1) / n - 50, h.YMin + (zd > 0 ? zd : h.Cao) - 50);
                        break;
                    }
                    case LoaiCua.CuaSo when h.Rong >= 1800 && h.Cao >= 1600:
                    {
                        // Mẫu A01 cửa dưới: khung trong lùi 50; đố đứng đôi chia 3 (725/775, 2225/2275 trên 3000); đố ngang đôi cách đỉnh 600/650;
                        // ô giữa hai cánh lùa (khung cánh lùi 60), hai ô bên và ba ô trên cố định.
                        double f = h.Rong / 3000, x0 = h.XMin, y0 = h.YMin, y1 = h.YMax;
                        HinhChuNhat(L, x0 + 50, y0 + 50, h.XMax - 50, y1 - 50);
                        foreach (var dx in new[] { 725.0, 775.0, 2225.0, 2275.0 }) Duong(L, P(x0 + dx * f, y0 + 50), P(x0 + dx * f, y1 - 50));
                        double t0 = y1 - 650, t1 = y1 - 600;
                        Duong(L, P(x0 + 50, t0), P(h.XMax - 50, t0)); Duong(L, P(x0 + 50, t1), P(h.XMax - 50, t1));
                        double a = x0 + 775 * f, b = x0 + 2225 * f, m = (a + b) / 2;
                        Kinh(x0 + 50, y0 + 50, x0 + 725 * f, t0); Kinh(x0 + 2275 * f, y0 + 50, h.XMax - 50, t0); Kinh(x0 + 50, t1, h.XMax - 50, y1 - 50);
                        HinhChuNhat(L, a + 60, y0 + 110, m - 30, t0 - 60);
                        HinhChuNhat(L, m + 30, y0 + 110, b - 60, t0 - 60);
                        Duong(L, P(m, y0 + 50), P(m, t0));
                        break;
                    }
                    case LoaiCua.CuaSo when h.Rong >= 1800:
                    {
                        // Mẫu A01 cửa trên: 3 ô (hai ô bên cố định, ô giữa cánh lật – nét khuất chữ V từ đỉnh giữa xuống hai góc dưới).
                        double f = h.Rong / 3000, x0 = h.XMin, y0 = h.YMin, y1 = h.YMax;
                        foreach (var (pa, pb) in new[] { (50.0, 950.0), (1000.0, 2000.0), (2050.0, 2950.0) })
                        {
                            HinhChuNhat(L, x0 + pa * f, y0 + 50, x0 + pb * f, y1 - 50);
                            Kinh(x0 + pa * f, y0 + 50, x0 + pb * f, y1 - 50);
                        }
                        HinhChuNhat(L, x0 + 1060 * f, y0 + 110, x0 + 1940 * f, y1 - 110);
                        Duong("KT-CUA-KHUAT", P(x0 + 1500 * f, y1 - 60), P(x0 + 1990 * f, y0 + 60));
                        Duong("KT-CUA-KHUAT", P(x0 + 1500 * f, y1 - 60), P(x0 + 1010 * f, y0 + 60));
                        break;
                    }
                    case LoaiCua.CuaSo:
                    {
                        HinhChuNhat(L, h.XMin + e, h.YMin + e, h.XMax - e, h.YMax - e);
                        int n = Math.Max(1, (int)Math.Round(h.Rong / 900));
                        for (int k = 1; k < n; k++) { double u = h.XMin + h.Rong * k / n; Duong(L, P(u, h.YMin + e), P(u, h.YMax - e)); }
                        break;
                    }
                    default:
                    {
                        HinhChuNhat(L, h.XMin + e, h.YMin, h.XMax - e, h.YMax - e);
                        bool hai = loai == LoaiCua.CuaTruot || haiCanh;
                        if (hai) Duong(L, P(h.Tam.X, h.YMin), P(h.Tam.X, h.YMax - e));
                        // Nét khuất chữ V chỉ phía bản lề của từng cánh.
                        double za = h.YMin + 60, zb = h.YMax - e - 60, zg = (za + zb) / 2;
                        foreach (var (bl, mo) in hai ? new[] { (h.XMin + e + 60, h.Tam.X - 40), (h.XMax - e - 60, h.Tam.X + 40) } : lePhai ? new[] { (h.XMax - e - 60, h.XMin + e + 60) } : new[] { (h.XMin + e + 60, h.XMax - e - 60) })
                        { Duong("KT-CUA-KHUAT", P(mo, zb), P(bl, zg)); Duong("KT-CUA-KHUAT", P(bl, zg), P(mo, za)); }
                        break;
                    }
                }
            }
        }

        // ───────────── bảng chung ─────────────

        protected BangChuanBi BangGhiChuChung(IEnumerable<string> dong)
        {
            double W = _c.KhungTen.Rong;
            var b = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            int i = 0;
            foreach (var d in dong) b.Hang.Add(new[] { (++i).ToString(), d });
            b.Cao = GiayTam.DoCaoBang(b.Cot, b.Hang, 5.5);
            return b;
        }

        /// <summary>Mặt đứng/mặt cắt chữ: dùng ToGiay tạm để đo bảng trước khi có tờ.</summary>
        protected ToGiay GiayTam => _gTam ??= new ToGiay(new ToBanVe(), _c);
        private ToGiay? _gTam;
    }
}
