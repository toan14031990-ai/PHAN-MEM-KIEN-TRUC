using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Một đường biểu đồ trên một thanh: các điểm trên trục thanh (m), hướng vẽ giá trị dương (vectơ đơn vị), giá trị lớn nhất / nhỏ nhất.
    /// Với một trường hợp tải đơn thì Min = null.</summary>
    public sealed class DuongBieuDo
    {
        public List<double> Y { get; } = new();
        public List<double> Z { get; } = new();
        public double HuongY { get; set; }
        public double HuongZ { get; set; }
        public List<double> Max { get; } = new();
        public List<double>? Min { get; set; }
    }

    public sealed class HinhBieuDo
    {
        public string TieuDe { get; set; } = "";
        public List<DuongBieuDo> Duong { get; } = new();
    }

    /// <summary>Dữ liệu trung lập cho tờ biểu đồ nội lực (không phụ thuộc NhaXuong.Structural). Đơn vị m, kN, kNm.</summary>
    public sealed class DuLieuBieuDo
    {
        public string TenKhung { get; set; } = "";
        public string DaiLuong { get; set; } = "M";
        public string TenDaiLuong { get; set; } = "MÔ MEN";
        public string DonVi { get; set; } = "kNm";
        public List<(double Y0, double Z0, double Y1, double Z1)> Thanh { get; } = new();
        public List<(double Y, double Z, bool Ngam)> Goi { get; } = new();
        /// <summary>Khớp đầu thanh: vị trí nút và hướng vào trong thanh.</summary>
        public List<(double Y, double Z, double HuongY, double HuongZ)> Khop { get; } = new();
        public HinhBieuDo Bao { get; set; } = new();
        public List<HinhBieuDo> TruongHop { get; } = new();
        public List<string> GhiChu { get; } = new();
        public NoiDungKhungTen KhungTen { get; set; } = new();
    }

    /// <summary>Tờ A1 "BIỂU ĐỒ M / N / V": hình lớn là bao nội lực tổ hợp tính toán (đường lớn nhất đỏ, nhỏ nhất xanh),
    /// bên dưới là biểu đồ từng trường hợp tải (giá trị tiêu chuẩn). Ghi giá trị ở đầu thanh và cực trị, tự né chữ chồng nhau.</summary>
    public sealed class BieuDoNoiLuc
    {
        private readonly DuLieuBieuDo _d;
        private readonly ChuanBanVe _c;
        private ToBanVe _to = null!;
        private ToGiay _g = null!;
        private readonly List<Hop> _chuDaDat = new();
        private readonly List<(string S, double X, double Y)> _nhanDaGhi = new();
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        public const string LopKhung = "KC-NL-KHUNG", LopMax = "KC-NL-BIEUDO-MAX", LopMin = "KC-NL-BIEUDO-MIN", LopGach = "KC-NL-GACH", LopChu = "KC-NL-CHU", LopGoi = "KC-NL-GOI";

        public BieuDoNoiLuc(DuLieuBieuDo d, ChuanBanVe c)
        {
            _d = d; _c = c;
            void Lop(string ten, short mau, short net, string moTa) { if (!_c.Layer.Any(l => l.Ten == ten)) _c.Layer.Add(new LayerChuan { Ten = ten, Mau = mau, NetIn = net, MoTa = moTa }); }
            Lop(LopKhung, 8, 35, "Trục thanh sơ đồ tính");
            Lop(LopMax, 1, 25, "Biểu đồ nội lực – giá trị lớn nhất / một trường hợp");
            Lop(LopMin, 5, 25, "Biểu đồ nội lực – giá trị nhỏ nhất");
            Lop(LopGach, 8, 9, "Gạch biểu đồ");
            Lop(LopChu, 7, 18, "Giá trị nội lực");
            Lop(LopGoi, 7, 25, "Ký hiệu gối, khớp");
        }

        private static string So(double v) => Math.Abs(v) < 0.05 ? "0" : v.ToString("0.0", Iv).Replace('.', ',');

        public ToBanVe Tao()
        {
            var (rong, cao) = _c.LayKhoGiay("A1");
            _to = new ToBanVe { Ten = $"BIỂU ĐỒ {_d.TenDaiLuong} {_d.DaiLuong} – {_d.TenKhung}", KhoGiay = "A1", TyLe = 1, RongGiay = rong, CaoGiay = cao, KyHieu = _d.KhungTen.KyHieu };
            _g = new ToGiay(_to, _c);
            _g.VeKhung();
            var le = _c.Le;
            double xT = le.Trai + 5, xP = rong - le.Phai - 5, yTren = cao - le.Tren - 5;
            string tieuDe = $"BIỂU ĐỒ {_d.TenDaiLuong} {_d.DaiLuong} ({_d.DonVi}) – {_d.TenKhung.ToUpperInvariant()}";
            DatChu(tieuDe, (xT + xP) / 2, yTren - 6, _c.CoChu.TenBanVe, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);

            // Hình học khung
            double yMin = _d.Thanh.Min(t => Math.Min(t.Z0, t.Z1)), yMaxK = _d.Thanh.Max(t => Math.Max(t.Z0, t.Z1));
            double xMinK = _d.Thanh.Min(t => Math.Min(t.Y0, t.Y1)), xMaxK = _d.Thanh.Max(t => Math.Max(t.Y0, t.Y1));
            double wK = xMaxK - xMinK, hK = yMaxK - yMin;

            // Hình bao lớn: chiếm phần trên, chừa cột ghi chú bên phải
            double wGhiChu = 200;
            double wLon = xP - xT - wGhiChu - 10, hLon = cao * 0.42;
            double kLon = Math.Min((wLon - 40) / wK, (hLon - 45) / hK);
            double cxLon = xT + wLon / 2, yDayLon = yTren - 14 - hLon / 2 - hK * kLon / 2;
            VeHinh(_d.Bao, kLon, cxLon - (xMinK + wK / 2) * kLon, yDayLon - yMin * kLon, 22, 3.0, true, cxLon, yTren - 14);

            // Ghi chú bên phải
            double xg = xP - wGhiChu, yg = yTren - 18;
            DatChu("GHI CHÚ", xg, yg, 3.5, CanLe.TraiDuoi, "NX_TIEUDE");
            yg -= 6;
            foreach (var gc in _d.GhiChu)
                foreach (var dong in ToGiay.NgatDong("- " + gc, wGhiChu - 4, 2.5))
                {
                    DatChu(dong, xg, yg, 2.5);
                    yg -= 4.2;
                }

            // Lưới hình từng trường hợp
            int n = _d.TruongHop.Count;
            if (n > 0)
            {
                double yLuoiTren = yTren - 14 - hLon - 4, yLuoiDuoi = le.Duoi + 3;
                double hKt = _c.KhungTen.Cao + 4, xKt = rong - le.Phai - _c.KhungTen.Rong - 4;
                int cot = Math.Max(3, Math.Min(6, (int)Math.Ceiling(Math.Sqrt(n * 2.2))));
                int hang;
                double wO, hO;
                while (true)
                {
                    hang = (int)Math.Ceiling(n / (double)cot);
                    wO = (xP - xT) / cot; hO = (yLuoiTren - yLuoiDuoi) / hang;
                    // ô trùng khung tên không dùng
                    int boDi = 0;
                    for (int r = 0; r < hang; r++) for (int c = 0; c < cot; c++) if (yLuoiTren - (r + 1) * hO < yLuoiDuoi + hKt && xT + (c + 1) * wO > xKt) boDi++;
                    if (hang * cot - boDi >= n) break;
                    cot++;
                }
                double k = Math.Min((wO - 16) / wK, (hO - 22) / hK);
                int i = 0;
                for (int r = 0; r < hang && i < n; r++)
                    for (int c = 0; c < cot && i < n; c++)
                    {
                        double ox = xT + c * wO, oyTren = yLuoiTren - r * hO;
                        if (oyTren - hO < yLuoiDuoi + hKt && ox + wO > xKt) continue;
                        double cx = ox + wO / 2, yDay = oyTren - 8 - (hO - 8 - hK * k) / 2 - hK * k;
                        VeHinh(_d.TruongHop[i], k, cx - (xMinK + wK / 2) * k, yDay - yMin * k, 8, 2.0, false, cx, oyTren - 2);
                        i++;
                    }
            }
            var kt = _d.KhungTen;
            kt.TenBanVe = $"BIỂU ĐỒ {_d.DaiLuong} – {_d.TenKhung.ToUpperInvariant()}";
            kt.TyLe ??= "—";
            _g.VeKhungTen(kt);
            return _to;
        }

        /// <summary>Vẽ một hình: khung, gối, khớp, biểu đồ, chữ. (ox, oy) là gốc giấy của Y = 0, Z = 0; k mm giấy / m.</summary>
        private void VeHinh(HinhBieuDo h, double k, double ox, double oy, double caoBieuDo, double coChu, bool lon, double xTieuDe, double yTieuDe)
        {
            (double X, double Y) P(double y, double z) => (ox + y * k, oy + z * k);
            DatChu(h.TieuDe, xTieuDe, yTieuDe - (lon ? 4 : 3), lon ? 3.5 : 2.5, CanLe.GiuaDuoi, "NX_TIEUDE");
            foreach (var t in _d.Thanh)
            {
                var a = P(t.Y0, t.Z0); var b = P(t.Y1, t.Z1);
                _g.Duong(LopKhung, a.X, a.Y, b.X, b.Y);
            }
            double s = lon ? 3 : 1.8;
            foreach (var (y, z, ngam) in _d.Goi)
            {
                var p = P(y, z);
                if (ngam)
                {
                    _g.Duong(LopGoi, p.X - s, p.Y, p.X + s, p.Y);
                    for (double x = -s; x < s; x += s / 2.5) _g.Duong(LopGoi, p.X + x, p.Y, p.X + x - s / 3, p.Y - s / 2.5);
                }
                else
                {
                    _to.Them(new DaTuyen(LopGoi, new[] { _to.TuGiay(p.X, p.Y), _to.TuGiay(p.X - s * 0.7, p.Y - s), _to.TuGiay(p.X + s * 0.7, p.Y - s) }, true));
                }
            }
            double rk = lon ? 0.9 : 0.6;
            foreach (var (y, z, hy, hz) in _d.Khop)
            {
                var p = P(y, z);
                _to.Them(new DuongTron(LopGoi, _to.TuGiay(p.X + hy * rk * 1.6, p.Y + hz * rk * 1.6), rk));
            }

            double vMax = h.Duong.SelectMany(d => d.Max.Concat(d.Min ?? new List<double>())).Select(Math.Abs).DefaultIfEmpty(0).Max();
            if (vMax < 1e-6)
            {
                DatChu("(bằng 0)", xTieuDe, oy + 0.4 * (_d.Thanh.Max(t => Math.Max(t.Z0, t.Z1)) - _d.Thanh.Min(t => Math.Min(t.Z0, t.Z1))) * k, coChu, CanLe.Giua);
                return;
            }
            double kv = caoBieuDo / vMax;
            var nhan = new List<(double X, double Y, double DX, double DY, double V, int UuTien)>();
            foreach (var d in h.Duong)
            {
                foreach (var (vals, lop) in new[] { (d.Max, LopMax), (d.Min, LopMin) })
                {
                    if (vals == null) continue;
                    var pts = new List<Diem>();
                    for (int i = 0; i < d.Y.Count; i++)
                    {
                        var a = P(d.Y[i], d.Z[i]);
                        pts.Add(new Diem(a.X + d.HuongY * vals[i] * kv, a.Y + d.HuongZ * vals[i] * kv));
                    }
                    var a0 = P(d.Y[0], d.Z[0]); var a1 = P(d.Y[d.Y.Count - 1], d.Z[d.Z.Count - 1]);
                    var poly = new List<Diem> { new(a0.X, a0.Y) };
                    poly.AddRange(pts);
                    poly.Add(new Diem(a1.X, a1.Y));
                    _to.Them(new DaTuyen(lop, poly.Select(q => _to.TuGiay(q.X, q.Y)), false));
                    // gạch vuông góc trục thanh
                    double buoc = lon ? 2.5 : 2.0, daDi = 0;
                    for (int i = 1; i < d.Y.Count - 1; i++)
                    {
                        var p0 = P(d.Y[i - 1], d.Z[i - 1]); var p1 = P(d.Y[i], d.Z[i]);
                        daDi += Math.Sqrt((p1.X - p0.X) * (p1.X - p0.X) + (p1.Y - p0.Y) * (p1.Y - p0.Y));
                        if (daDi < buoc || Math.Abs(vals[i]) * kv < 0.4) continue;
                        daDi = 0;
                        _g.Duong(LopGach, p1.X, p1.Y, pts[i].X, pts[i].Y);
                    }
                    // nhãn: hai đầu và cực trị (chỉ hình lớn); hình nhỏ chỉ cực trị toàn hình xét sau
                    int iMax = Enumerable.Range(0, vals.Count).OrderByDescending(i => Math.Abs(vals[i])).First();
                    if (lon)
                    {
                        foreach (int i in new[] { iMax, 0, vals.Count - 1 }.Distinct())
                        {
                            var p = P(d.Y[i], d.Z[i]);
                            nhan.Add((p.X, p.Y, d.HuongY * Math.Sign(vals[i]), d.HuongZ * Math.Sign(vals[i]), vals[i], i == iMax ? 0 : 1));
                        }
                    }
                    else
                    {
                        var p = P(d.Y[iMax], d.Z[iMax]);
                        nhan.Add((p.X, p.Y, d.HuongY * Math.Sign(vals[iMax]), d.HuongZ * Math.Sign(vals[iMax]), vals[iMax], 0));
                    }
                }
            }
            // Đặt nhãn: ưu tiên cực trị, giá trị lớn trước; né chữ đã đặt; hình nhỏ tối đa 6 nhãn
            int daDat = 0;
            foreach (var nh in nhan.Where(x => Math.Abs(x.V) >= 0.05 * vMax).OrderBy(x => x.UuTien).ThenByDescending(x => Math.Abs(x.V)))
            {
                if (!lon && daDat >= 6) break;
                double dx = nh.DX, dy = nh.DY;
                if (Math.Abs(dx) < 1e-9 && Math.Abs(dy) < 1e-9) dy = 1;
                double xx = nh.X + dx * (Math.Abs(nh.V) * kv + 1.2), yy = nh.Y + dy * (Math.Abs(nh.V) * kv + 1.2);
                var canLe = Math.Abs(dx) > Math.Abs(dy) ? (dx > 0 ? CanLe.TraiGiua : CanLe.PhaiGiua) : (dy > 0 ? CanLe.GiuaDuoi : CanLe.GiuaTren);
                if (ThuDatChu(So(nh.V), xx, yy, coChu, canLe)) daDat++;
            }
        }

        private Chu? DatChu(string s, double x, double y, double cao, CanLe cl = CanLe.TraiDuoi, string kieu = "NX_CHU", VaiTroChu vt = VaiTroChu.Thuong)
        {
            var c = _g.Chu(s, x, y, cao, cl, kieu, vt, LopChu);
            _chuDaDat.Add(DoDacChu.HopBao(c));
            return c;
        }

        /// <summary>Đặt chữ nếu không chồng chữ đã có (thử dịch dọc theo vài vị trí lân cận); trả false nếu bỏ.</summary>
        private bool ThuDatChu(string s, double x, double y, double cao, CanLe cl)
        {
            // cùng giá trị đã ghi ngay cạnh (nút chung của hai thanh liền nhau) thì không ghi lại
            if (_nhanDaGhi.Any(n => n.S == s && Math.Abs(n.X - x) < 4 * cao && Math.Abs(n.Y - y) < 4 * cao)) return false;
            _nhanDaGhi.Add((s, x, y));
            foreach (var (ddx, ddy) in new[] { (0.0, 0.0), (0, 1.6 * cao), (0, -1.6 * cao), (2.5 * cao, 0), (-2.5 * cao, 0), (0, 3.2 * cao), (0, -3.2 * cao) })
            {
                var thu = new Chu { NoiDung = s, ViTri = _to.TuGiay(x + ddx, y + ddy), ChieuCao = cao, CanLe = cl };
                var hop = DoDacChu.HopBao(thu);
                if (_chuDaDat.Any(h => h.Cat(hop, -0.5))) continue;
                if (hop.XMin < _c.Le.Trai + 1 || hop.XMax > _to.RongGiay - _c.Le.Phai - 1 || hop.YMin < _c.Le.Duoi + 1 || hop.YMax > _to.CaoGiay - _c.Le.Tren - 1) continue;
                _g.Chu(s, x + ddx, y + ddy, cao, cl, lop: LopChu);
                _chuDaDat.Add(hop);
                return true;
            }
            return false;
        }
    }
}
