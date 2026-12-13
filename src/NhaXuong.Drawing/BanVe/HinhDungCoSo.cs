using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
        /// <summary>Toạ độ ngang trên hình chiếu của điểm mặt bằng.</summary>
        protected double U(Diem2 p) => p.Nhan(_r);
        protected double U(double x, double y) => U(new Diem2(x, y));
        /// <summary>Độ sâu theo hướng nhìn (lớn = xa người xem).</summary>
        protected double Sau(Diem2 p) => p.Nhan(_n);
        protected static Diem P(double u, double z) => new(u, z);

        // ───────────── nội dung chuẩn bị trước khi chọn tỷ lệ ─────────────

        protected sealed class GhiChuMuc
        {
            public string NoiDung = "";
            /// <summary>Các điểm đích thử lần lượt (toạ độ hình chiếu); chọn điểm đầu tiên mà đường dẫn không cắt chữ.</summary>
            public List<Diem> Dich = new();
        }

        protected readonly List<(double Z, string Ten)> _cotCao = new();
        protected readonly List<GhiChuMuc> _ghiChu = new();
        protected readonly List<(double U, string Ten)> _truc = new();
        protected double U0, U1, Z0, Z1;
        private bool _daChuanBi;

        /// <summary>Tính phạm vi hình (U0..U1, Z0..Z1), danh sách cao độ, trục, ghi chú. Gọi một lần trước khi chọn tỷ lệ.</summary>
        protected abstract void ChuanBi();
        /// <summary>Vẽ hình (đường bao, hatch, cửa, kết cấu…). Chữ đặt bằng <see cref="MatBangCoSo.Them(Chu)"/> để tự tránh.</summary>
        protected abstract void VeHinh();
        protected virtual void VeSau() { }
        protected abstract List<BangChuanBi> BangRieng();

        private void DamBaoChuanBi() { if (!_daChuanBi) { ChuanBi(); _daChuanBi = true; } }

        protected override Hop HopNha { get { DamBaoChuanBi(); return new Hop(U0, Z0, U1, Z1); } }
        protected override IReadOnlyList<int> TyLeUuTien => new[] { 100, 150, 200 };
        public override IReadOnlyList<double> DuongCatUuTien { get { DamBaoChuanBi(); return _truc.Select(t => t.U).ToList(); } }
        public override IReadOnlyList<double> DuongCatUuTienY => Array.Empty<double>();

        protected const double CoChuCaoDo = 2.0, CoChuGhiChu = 2.2, RongGhiChuToiDa = 62;
        private double RongChuCaoDo => _cotCao.Select(c => DoDacChu.ChieuRong(NhanCaoDo(c.Z, c.Ten), CoChuCaoDo)).DefaultIfEmpty(20).Max();
        private double RongGhiChu => _ghiChu.SelectMany(g => ToGiay.NgatDong(g.NoiDung, RongGhiChuToiDa, CoChuGhiChu)).Select(d => DoDacChu.ChieuRong(d, CoChuGhiChu)).DefaultIfEmpty(20).Max();

        protected override double Chan(Phia phia, double s)
        {
            DamBaoChuanBi();
            return phia switch
            {
                Phia.Trai => 4 + 3 + RongChuCaoDo + 4,
                Phia.Phai => _ghiChu.Count == 0 ? 6 : 12 + RongGhiChu + 2,
                Phia.Tren => 6,
                _ => _c.KichThuoc.KhoangCachDenNha + (_truc.Count > 2 ? 2 : 1) * _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2,
            };
        }

        protected override List<BangChuanBi> ChuanBiBang() { DamBaoChuanBi(); return BangRieng(); }

        protected override void VeNoiDung()
        {
            VeHinh();
            VeTrucKichThuoc();
            VeCotCao();
            VeGhiChu();
            DatLaiKyHieuCatDuongDan();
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

        /// <summary>Hoành độ đáy dải hình (dưới mặt đất) để đặt kích thước trục.</summary>
        protected virtual double ZDuoiHinh => Z0;

        private void VeTrucKichThuoc()
        {
            if (_truc.Count == 0) return;
            var kt = _c.KichThuoc;
            double d0 = kt.KhoangCachDenNha * _s, dl = kt.KhoangCachLop * _s;
            var us = _truc.Select(t => t.U).ToList();
            double y1 = ZDuoiHinh - d0;
            ChuoiKichThuoc(Phia.Duoi, us, y1);
            int lop = 1;
            if (_truc.Count > 2) { ChuoiKichThuoc(Phia.Duoi, new List<double> { us.Min(), us.Max() }, y1 - dl); lop = 2; }
            double r = _c.DauTruc.BanKinh * _s, gap = _c.DauTruc.KhoangCachDenKichThuoc * _s;
            double zTam = y1 - (lop - 1) * dl - gap - r;
            var ds = _truc.OrderBy(t => t.U).Select(t => new Truc(t.Ten, Core.MoHinh.PhuongTruc.Ngang, t.U, false, 0)).ToList();
            var hang = DatDauTruc(ds, zTam, -1, true);
            for (int i = 0; i < ds.Count; i++)
            {
                Duong("KT-TRUC", P(ds[i].ToaDo, hang[i] + r), P(ds[i].ToaDo, ZDuoiHinh + 2 * _s));
                VeVongTruc(P(ds[i].ToaDo, hang[i]), ds[i].Ten, r);
            }
        }

        // ───────────── mốc cao độ (bên trái) ─────────────

        private void VeCotCao()
        {
            if (_cotCao.Count == 0) return;
            double xm = U0 - 4 * _s;
            double ch = CoChuCaoDo * _s, buoc = ch * 1.9;
            var ds = _cotCao.GroupBy(c => Math.Round(c.Z)).Select(g => (Z: g.Key, Ten: string.Join(", ", g.Select(x => x.Ten).Distinct()))).OrderBy(c => c.Z).ToList();
            var y = XepCot(ds.Select(d => d.Z).ToList(), buoc, Z0 - 1 * _s, double.MaxValue);
            for (int i = 0; i < ds.Count; i++)
            {
                string nhom = "CD-" + i;
                double z = ds[i].Z, h = 1.6 * _s, b = 1.1 * _s;
                Duong("KT-COTCAO-DAN", P(U0 - 0.5 * _s, z), P(xm, z), nhom);
                _to.Them(new DaTuyen("KT-COTCAO", new[] { P(xm, z), P(xm - b, z + h), P(xm + b, z + h) }, true) { Nhom = nhom });
                double xt = xm - 2.2 * _s;
                Duong("KT-COTCAO", P(xm - b, z), P(xt + 0.6 * _s, y[i]), nhom);
                var c = new Chu { Lop = "KT-COTCAO", NoiDung = NhanCaoDo(z, ds[i].Ten), ViTri = P(xt, y[i]), ChieuCao = ch, CanLe = CanLe.PhaiGiua, Nhom = nhom };
                Them(c);
            }
        }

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
            if (_ghiChu.Count == 0) return;
            double ch = CoChuGhiChu * _s, dong = ch * 1.55;
            double xKhuyu = U1 + 3 * _s, xChu = U1 + 12 * _s;
            // Chọn điểm đích: điểm đầu tiên mà đường dẫn (từ khuỷu vào) không cắt chữ đã đặt.
            var chon = new List<(GhiChuMuc G, Diem D, List<string> Dong)>();
            foreach (var g in _ghiChu)
            {
                if (g.Dich.Count == 0) continue;
                // Điểm cắt ít chữ nhất (ưu tiên thứ tự khai báo khi bằng nhau).
                var d = g.Dich.Select((p, i) => (p, i, n: _daDat.Count(h => h.No(0.3 * _s).CatDoan(P(xKhuyu, p.Y), p)))).OrderBy(x => x.n).ThenBy(x => x.i).First().p;
                chon.Add((g, d, ToGiay.NgatDong(g.NoiDung, RongGhiChuToiDa, CoChuGhiChu)));
            }
            chon = chon.OrderBy(c => c.D.Y).ToList();
            // Mỗi ghi chú chiếm (số dòng × dòng) + khoảng hở; xếp theo cao độ đích, giữ thứ tự để đường dẫn không cắt nhau.
            var cao = chon.Select(c => c.Dong.Count * dong + 1.2 * _s).ToList();
            var tam = new List<double>();
            for (int i = 0; i < chon.Count; i++)
            {
                double muon = chon[i].D.Y - (chon[i].Dong.Count - 1) * dong / 2;
                double t = i == 0 ? Math.Max(muon, Z0 + cao[0] / 2) : Math.Max(muon, tam[i - 1] + cao[i - 1] / 2 + cao[i] / 2);
                tam.Add(t);
            }
            for (int i = 0; i < chon.Count; i++)
            {
                var (g, d, ds) = chon[i];
                string nhom = "GC-" + i;
                double yTren = tam[i] + (ds.Count - 1) * dong / 2;
                for (int k = 0; k < ds.Count; k++)
                    Them(new Chu { Lop = "KT-GHICHU", NoiDung = ds[k], ViTri = P(xChu, yTren - k * dong), ChieuCao = ch, CanLe = CanLe.TraiGiua, Nhom = nhom });
                double yDan = yTren;
                // Chọn lại điểm đích theo đúng vị trí khuỷu thật (cao độ dòng chữ đã xếp).
                d = g.Dich.Select((p, j) => (p, j, n: _daDat.Count(h => h.No(0.3 * _s).CatDoan(P(xKhuyu, yDan), p)))).OrderBy(x => x.n).ThenBy(x => Math.Abs(x.p.Y - d.Y) > 1e-6 ? 1 : 0).ThenBy(x => x.j).First().p;
                Duong("KT-GHICHU", P(xChu - 0.8 * _s, yDan), P(xKhuyu, yDan), nhom);
                Duong("KT-GHICHU", P(xKhuyu, yDan), d, nhom);
                _to.Them(new DuongTron("KT-GHICHU", d, 0.35 * _s) { Nhom = nhom });
            }
        }

        /// <summary>Thêm ghi chú với các điểm đích thử dần.</summary>
        protected void GhiChu(string noiDung, IEnumerable<Diem> dich)
        {
            var ds = dich.ToList();
            if (ds.Count == 0 || string.IsNullOrWhiteSpace(noiDung)) return;
            var cu = _ghiChu.FirstOrDefault(g => g.NoiDung == noiDung);
            if (cu != null) return;
            _ghiChu.Add(new GhiChuMuc { NoiDung = noiDung, Dich = ds });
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

        // ───────────── ký hiệu chi tiết (vòng tròn số) ─────────────

        /// <summary>Vòng tròn số chi tiết <paramref name="so"/> cạnh điểm <paramref name="dich"/>, đường dẫn ngắn; thử các hướng để không đè chữ.
        /// Trả về false nếu không tìm được chỗ trống.</summary>
        protected bool KyHieuChiTiet(int so, Diem dich, bool uuTienDuoi = false) => KyHieuChiTiet(so, dich, uuTienDuoi, null);

        private readonly List<(int So, Diem Dich, bool Duoi, Hop Hop)> _kyHieuDaDat = new();

        /// <summary>Đường dẫn ghi chú vật liệu xếp SAU ký hiệu chi tiết; nếu một đường dẫn vẫn cắt qua vòng ký hiệu
        /// (vd ký hiệu ② sát tường biên, cùng cao độ với dòng ghi chú) thì đặt lại ký hiệu đó ở vị trí khác tránh đường dẫn.</summary>
        private void DatLaiKyHieuCatDuongDan()
        {
            var dan = _to.ThucThe.OfType<DuongThang>().Where(l => l.Lop == "KT-GHICHU" && (l.Nhom ?? "").StartsWith("GC-", StringComparison.Ordinal)).ToList();
            if (dan.Count == 0) return;
            bool Cat(Hop h) => dan.Any(l => h.CatDoan(l.Dau, l.Cuoi));
            foreach (var k in _kyHieuDaDat.ToList())
            {
                if (!Cat(k.Hop.No(0.3 * _s))) continue;
                string nhom = "CT-" + k.So;
                var cu = _to.ThucThe.Where(e => e.Nhom == nhom).ToList();
                _to.ThucThe.RemoveAll(e => e.Nhom == nhom);
                _daDat.Remove(k.Hop); _kyHieuDaDat.Remove(k);
                if (!KyHieuChiTiet(k.So, k.Dich, k.Duoi, h => Cat(h.No(0.5 * _s))))
                { _to.ThucThe.AddRange(cu); _daDat.Add(k.Hop); _kyHieuDaDat.Add(k); }
            }
        }

        private bool KyHieuChiTiet(int so, Diem dich, bool uuTienDuoi, Func<Hop, bool>? tranh)
        {
            double r = 3.5 * _s;
            string nhom = "CT-" + so;
            var dsKc = tranh == null ? new[] { 9.0, 13.0, 17.0, 22.0, 28.0 } : new[] { 9.0, 13.0, 17.0, 22.0, 28.0, 34.0, 40.0, 48.0 };
            var them = tranh == null ? Array.Empty<(double, double)>() : new[] { (-2.0, 1.0), (-2.0, -1.0), (-1.0, 2.0), (-1.0, -2.0), (2.0, 1.0), (2.0, -1.0), (1.0, 2.0), (1.0, -2.0) };
            foreach (var kc in dsKc)
                foreach (var huong in (uuTienDuoi ? new[] { (-1.0, -1.0), (0.0, -1.0), (1.0, -1.0), (-1.0, 1.0), (0.0, 1.0), (1.0, 1.0), (-1.0, 0.0), (1.0, 0.0) } : new[] { (-1.0, 1.0), (-1.0, -1.0), (0.0, 1.0), (0.0, -1.0), (1.0, 1.0), (1.0, -1.0), (-1.0, 0.0), (1.0, 0.0) }).Concat(them)) // ưu tiên phía trái: đường dẫn ghi chú đi từ phải sang
                {
                    var l = Math.Sqrt(huong.Item1 * huong.Item1 + huong.Item2 * huong.Item2);
                    var tam = P(dich.X + huong.Item1 / l * kc * _s, dich.Y + huong.Item2 / l * kc * _s);
                    var hop = new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r);
                    var mep = tam - new Diem((tam.X - dich.X) / (kc * _s) * r, (tam.Y - dich.Y) / (kc * _s) * r);
                    if (_daDat.Any(h => h.Cat(hop.No(0.5 * _s)) || h.No(0.3 * _s).CatDoan(dich, mep))) continue;
                    if (tranh != null && (tranh(hop))) continue;
                    var khung = new Hop(_to.GocGiay.X + (_c.Le.Trai + 2) * _s, _to.GocGiay.Y + (_c.Le.Duoi + 2) * _s, _to.GocGiay.X + (_to.RongGiay - _c.Le.Phai - 2) * _s, _to.GocGiay.Y + (_to.CaoGiay - _c.Le.Tren - 2) * _s);
                    if (hop.XMin < khung.XMin || hop.XMax > khung.XMax || hop.YMin < khung.YMin || hop.YMax > khung.YMax) continue;
                    if (hop.XMin < U0 || hop.XMax > U1) continue; // giữ trong dải hình: trái là cột cao độ, phải là cột ghi chú
                    _to.Them(new DuongTron("KT-CHITIET", tam, r) { Nhom = nhom });
                    _to.Them(new DuongThang("KT-CHITIET", P(tam.X - r, tam.Y), P(tam.X + r, tam.Y)) { Nhom = nhom });
                    _to.Them(new DuongThang("KT-CHITIET", dich, mep) { Nhom = nhom });
                    _to.Them(new DuongTron("KT-CHITIET", dich, 0.4 * _s) { Nhom = nhom });
                    _to.Them(new Chu { Lop = "KT-CHITIET", NoiDung = so.ToString(), ViTri = P(tam.X, tam.Y + 1.6 * _s), ChieuCao = 2.2 * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Nhom = nhom });
                    _to.Them(new Chu { Lop = "KT-CHITIET", NoiDung = "--", ViTri = P(tam.X, tam.Y - 1.6 * _s), ChieuCao = 1.8 * _s, CanLe = CanLe.Giua, Nhom = nhom });
                    _daDat.Add(hop);
                    _kyHieuDaDat.Add((so, dich, uuTienDuoi, hop));
                    return true;
                }
            return false;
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
