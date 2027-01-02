using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.NoiLuc;
using static NhaXuong.Core.ThuyetMinh.TmChung;

namespace NhaXuong.Structural.HoSo
{
    /// <summary>Hình sơ đồ không gian của mô hình ETABS.</summary>
    internal static class VeKhongGian
    {
        /// <summary>Tên nhóm, màu, nét, thứ tự vẽ (nhóm phụ vẽ trước để khung chính nằm trên).</summary>
        public static readonly (string Ma, string Ten, int Mau, double Net)[] Nhom =
        {
            ("XaGoTuong", "Xà gồ tường", 0xB8C4CE, 0.08), ("XaGoMai", "Xà gồ mái", 0x9FB3C8, 0.08), ("GiangMai", "Giằng mái", 0x2E8B57, 0.18), ("GiangCot", "Giằng cột", 0x2E8B57, 0.25),
            ("ThanhChong", "Thanh chống dọc", 0x8A6D3B, 0.18), ("DamDocVanPhong", "Dầm dọc văn phòng", 0x7A5195, 0.2), ("DamCauTruc", "Dầm cầu trục", 0xD98200, 0.4),
            ("CuaTroiDung", "Khung nóc gió", 0x5B6770, 0.18), ("MaiCuaTroi", "Khung nóc gió", 0x5B6770, 0.18), ("CotHoi", "Cột đầu hồi", 0x7A5195, 0.3), ("CotVanPhong", "Cột văn phòng", 0x7A5195, 0.3),
            ("DamSan", "Dầm sàn văn phòng", 0x7A5195, 0.25), ("DamSanXuong", "Dầm sàn chính", 0xC05A1C, 0.35), ("Keo", "Kèo, dầm mái", 0x1F6FB5, 0.32), ("Cot", "Cột khung", 0xB3202A, 0.4),
        };

        public static string TenNhom(string ma) => Nhom.FirstOrDefault(n => n.Ma == ma).Ten ?? ma;

        public static HinhVe Ve(MoHinhEtabs m)
        {
            const double rong = 160, le = 7;
            double th = 32 * Math.PI / 180, ph = 24 * Math.PI / 180;
            (double U, double V) Chieu(double x, double y, double z) => (x * Math.Cos(th) - y * Math.Sin(th), -(z * Math.Cos(ph) + (x * Math.Sin(th) + y * Math.Cos(th)) * Math.Sin(ph)));
            double xMin = m.Nut.Min(n => n.X), xMax = m.Nut.Max(n => n.X), yMin = m.Nut.Min(n => n.Y), yMax = m.Nut.Max(n => n.Y), zMin = m.Nut.Min(n => n.Z);
            double du = Math.Max(3, 0.05 * Math.Max(xMax - xMin, yMax - yMin));
            var bien = m.Nut.Select(n => Chieu(n.X, n.Y, n.Z)).Concat(new[] { Chieu(xMax, yMin - 2 * du, zMin), Chieu(xMin - 2 * du, yMax, zMin), Chieu(xMin - 2 * du, yMin, zMin), Chieu(xMin, yMin - 2 * du, zMin) }).ToList();
            double uMin = bien.Min(b => b.U), uMax = bien.Max(b => b.U), vMin = bien.Min(b => b.V), vMax = bien.Max(b => b.V);
            double k = Math.Min((rong - 2 * le) / (uMax - uMin), 115 / (vMax - vMin));
            double ox = (rong - k * (uMax - uMin)) / 2;
            (double X, double Y) P(double x, double y, double z) { var (u, v) = Chieu(x, y, z); return (ox + (u - uMin) * k, 4 + (v - vMin) * k); }
            double day = 4 + (vMax - vMin) * k;

            var co = Nhom.Where(n => m.Thanh.Any(t => t.Nhom == n.Ma)).ToList();
            var chuThich = co.GroupBy(n => n.Ten).Select(g => (g.Key, g.First().Mau, g.Max(x => x.Net), So: m.Thanh.Count(t => g.Any(x => x.Ma == t.Nhom)))).Reverse().ToList();
            const int cot = 4;
            var h = new HinhVe(rong, day + 6 + Math.Ceiling(chuThich.Count / (double)cot) * 4.2);

            // Lưới trục trên mặt móng.
            foreach (var (ten, x) in m.TrucX)
            {
                var a = P(x, yMin - 1.2 * du, zMin); var b = P(x, yMax, zMin); var c = P(x, yMin - 1.7 * du, zMin);
                h.Net(a.X, a.Y, b.X, b.Y, 0xD5D8DC, 0.1); TrucTron(h, c.X, c.Y, ten);
            }
            foreach (var (ten, y) in m.TrucY)
            {
                var a = P(xMin - 1.2 * du, y, zMin); var b = P(xMax, y, zMin); var c = P(xMin - 1.7 * du, y, zMin);
                h.Net(a.X, a.Y, b.X, b.Y, 0xD5D8DC, 0.1); TrucTron(h, c.X, c.Y, ten);
            }
            foreach (var n in co)
                foreach (var t in m.Thanh.Where(t => t.Nhom == n.Ma))
                {
                    var a = m.Nut[t.NutI]; var b = m.Nut[t.NutJ];
                    var p = P(a.X, a.Y, a.Z); var q = P(b.X, b.Y, b.Z);
                    h.Net(p.X, p.Y, q.X, q.Y, n.Mau, n.Net);
                }
            foreach (var n in m.Nut.Where(n => n.UX && n.UY && n.UZ && n.Z < zMin + 1.5))
            {
                var p = P(n.X, n.Y, n.Z);
                h.Tuyen(new[] { (p.X - 0.5, p.Y - 0.1), (p.X + 0.5, p.Y - 0.1), (p.X + 0.5, p.Y + 0.7), (p.X - 0.5, p.Y + 0.7) }, null, kin: true, mauTo: 0x222222);
            }
            for (int i = 0; i < chuThich.Count; i++)
            {
                double x = 4 + i % cot * (rong - 8) / cot, y = day + 6 + i / cot * 4.2;
                h.Net(x, y, x + 6, y, chuThich[i].Mau, Math.Max(0.3, chuThich[i].Item3));
                h.Chu($"{chuThich[i].Key} ({chuThich[i].So})", x + 7.5, y, 7, CanhChu.Trai);
            }
            return h;
        }

        internal static void TrucTron(HinhVe h, double x, double y, string ten)
        {
            h.Tron(x, y, 1.9, 0x444444, 0.15, 0xFFFFFF);
            h.Chu(ten, x, y, ten.Length > 2 ? 5 : 6.5);
        }
    }

    /// <summary>Vẽ một khung ngang phẳng: trục, cao độ, thanh, gối, khớp, rồi thêm tên, tải, biểu đồ hoặc hình biến dạng. Nhà thấp và rộng nên phương đứng được phóng thêm để đọc được.</summary>
    internal sealed class VeKhung
    {
        private const double Rong = 160, LeTrai = 23, LePhai = 12;
        private const int MauThanh = 0x333A40, MauMo = 0xA9B1B8, MauDo = 0xB3202A, MauXanh = 0x1F5FA8;
        private readonly PhanTichNoiLuc _pt;
        private readonly SoDoTinh _sd;
        private readonly double _ky, _kz, _yMin, _zMax, _tren, _ox;
        private readonly List<(double X0, double Y0, double X1, double Y1)> _chu = new();
        public HinhVe H { get; }
        /// <summary>Số nhãn không còn chỗ đặt.</summary>
        public int BoNhan { get; private set; }
        /// <summary>Phương đứng phóng gấp mấy lần phương ngang.</summary>
        public double PhongDung => _kz / _ky;

        public VeKhung(PhanTichNoiLuc pt, MoHinhDaDung m, double caoKhung, double tren = 10)
        {
            _pt = pt; _sd = pt.SoDo; _tren = tren;
            _yMin = _sd.Nut.Min(n => n.Y); double yMax = _sd.Nut.Max(n => n.Y), zMin = _sd.Nut.Min(n => n.Z);
            _zMax = _sd.Nut.Max(n => n.Z);
            _ky = (Rong - LeTrai - LePhai) / Math.Max(1, yMax - _yMin);
            _kz = caoKhung / (_zMax - zMin);
            if (_kz < _ky) _ky = _kz;                         // nhà cao và hẹp: giữ đúng tỷ lệ
            else _kz = Math.Min(_kz, 2.5 * _ky);
            _ox = LeTrai + (Rong - LeTrai - LePhai - _ky * (yMax - _yMin)) / 2;
            double day = _tren + (_zMax - zMin) * _kz;
            H = new HinhVe(Rong, day + 13);

            // Trục, nhịp
            var truc = m.LuoiTruc.TrucDoc.Select(t => (t.Ten, Y: t.ToaDo / 1000)).ToList();
            double yTruc = day + 9.5, yKt = day + 5;
            foreach (var (ten, y) in truc)
            {
                double x = P(y, 0).X;
                H.NetDut(x, day + 2, x, yTruc - 2, MauMo, 0.1);
                VeKhongGian.TrucTron(H, x, yTruc, ten);
                H.Net(x - 0.7, yKt + 0.7, x + 0.7, yKt - 0.7, 0x444444, 0.2);
            }
            for (int i = 0; i + 1 < truc.Count; i++)
            {
                double a = P(truc[i].Y, 0).X, b = P(truc[i + 1].Y, 0).X;
                H.Net(a, yKt, b, yKt, 0x444444, 0.1);
                H.Chu(S((truc[i + 1].Y - truc[i].Y) * 1000, "0"), (a + b) / 2, yKt - 1.5, 6);
            }
            // Cao độ: chân, sàn, đỉnh cột, nóc
            var cao = new List<double> { zMin, _zMax };
            foreach (var p in pt.Khung.PhanTu) if (p.Loai is "Cot" or "DamSanXuong" or "DamSan") cao.Add(p.Z1);
            double truoc = double.NaN;
            foreach (var z in cao.Select(z => Math.Round(z, 3)).Distinct().OrderBy(z => z))
            {
                double y = P(0, z).Y;
                if (!double.IsNaN(truoc) && truoc - y < 2.6) continue;
                truoc = y;
                double x = P(_yMin, 0).X;
                x = Math.Max(12, x - 9);
                H.Net(x, y, x + 2.5, y, 0x444444, 0.1);
                H.Chu(CaoDo(z * 1000), x - 0.5, y, 6, CanhChu.Phai);
                _chu.Add((x - 9, y - 1, x + 2.5, y + 1));
            }
        }

        public (double X, double Y) P(double y, double z) => (_ox + (y - _yMin) * _ky, _tren + (_zMax - z) * _kz);
        private (double X, double Y) PNut(int so) => P(_sd.Nut[so].Y, _sd.Nut[so].Z);

        /// <summary>Hướng +y địa phương của thanh trên giấy (vuông góc trục thanh đã vẽ).</summary>
        private (double X, double Y) Phap(ThanhTinh t)
        {
            var a = PNut(t.NutDau); var b = PNut(t.NutCuoi);
            double dx = b.X - a.X, dy = b.Y - a.Y, l = Math.Sqrt(dx * dx + dy * dy);
            return (dy / l, -dx / l);
        }

        public void Khung(bool mo = false, double net = 0.45)
        {
            foreach (var t in _sd.Thanh)
            {
                var a = PNut(t.NutDau); var b = PNut(t.NutCuoi);
                H.Net(a.X, a.Y, b.X, b.Y, mo ? MauMo : MauThanh, mo ? 0.25 : net);
            }
            foreach (var n in _sd.Nut.Where(n => n.Goi != LoaiGoi.Khong))
            {
                var p = PNut(n.So);
                if (n.Goi == LoaiGoi.Ngam) H.Tuyen(new[] { (p.X - 1.3, p.Y), (p.X + 1.3, p.Y), (p.X + 1.3, p.Y + 0.9), (p.X - 1.3, p.Y + 0.9) }, null, kin: true, mauTo: 0x444444);
                else H.Tuyen(new[] { p, (p.X - 1.1, p.Y + 1.7), (p.X + 1.1, p.Y + 1.7) }, 0x444444, 0.2, true, 0xFFFFFF);
            }
            foreach (var t in _sd.Thanh)
                foreach (var (khop, dau, cuoi) in new[] { (t.KhopDau, t.NutDau, t.NutCuoi), (t.KhopCuoi, t.NutCuoi, t.NutDau) })
                {
                    if (!khop) continue;
                    var a = PNut(dau); var b = PNut(cuoi);
                    double l = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y)), d = Math.Min(1.1, l / 3);
                    H.Tron(a.X + (b.X - a.X) * d / l, a.Y + (b.Y - a.Y) * d / l, 0.55, MauDo, 0.18, 0xFFFFFF);
                }
        }

        /// <summary>Đặt chữ ở vị trí đầu tiên không đè chữ đã có, xê dịch vài mức; hết chỗ thì bỏ và đếm.</summary>
        private bool DatChu(string s, double x, double y, double co, CanhChu canh, int mau, bool dam = false, bool dem = true)
        {
            double w = HinhVe.RongChu(s, co, dam), h = co * HinhVe.MmMoiPt * 0.85;
            foreach (var (dx, dy) in new[] { (0.0, 0.0), (0, -h), (0, h), (0, -2 * h), (0, 2 * h), (w / 2 + 1, 0), (-w / 2 - 1, 0), (0, -3 * h), (0, 3 * h) })
            {
                double x0 = x + dx - (canh == CanhChu.Trai ? 0 : canh == CanhChu.Giua ? w / 2 : w), y0 = y + dy - h / 2;
                if (x0 < 0.5 || x0 + w > Rong - 0.5 || y0 < 0 || y0 + h > H.Cao) continue;
                if (_chu.Any(c => c.X0 < x0 + w + 0.4 && c.X1 > x0 - 0.4 && c.Y0 < y0 + h + 0.1 && c.Y1 > y0 - 0.1)) continue;
                _chu.Add((x0, y0, x0 + w, y0 + h));
                H.Tuyen(new[] { (x0 - 0.2, y0 - 0.1), (x0 + w + 0.2, y0 - 0.1), (x0 + w + 0.2, y0 + h + 0.1), (x0 - 0.2, y0 + h + 0.1) }, null, kin: true, mauTo: 0xFFFFFF);
                H.Chu(s, x0, y0 + h / 2, co, CanhChu.Trai, mau, dam);
                return true;
            }
            if (dem) BoNhan++;
            return false;
        }

        /// <summary>Các đoạn liền nhau cùng tiết diện của một phần tử.</summary>
        private IEnumerable<(PhanTuTinh P, string TietDien, double Y, double Z)> DoanTietDien()
        {
            foreach (var p in _pt.Khung.PhanTu)
                foreach (var g in p.Thanh.Select(i => _sd.Thanh[i]).GroupBy(t => t.TietDien.Ten))
                {
                    var t = g.OrderByDescending(_sd.ChieuDai).First();
                    var a = _sd.Nut[t.NutDau]; var b = _sd.Nut[t.NutCuoi];
                    yield return (p, g.Key, (a.Y + b.Y) / 2, (a.Z + b.Z) / 2);
                }
        }

        public void TenCauKien()
        {
            foreach (var p in _pt.Khung.PhanTu)
            {
                // Tên ghi ở giữa đoạn dài nhất, tránh đúng nút giao với cột.
                var t = p.Thanh.Select(i => _sd.Thanh[i]).OrderByDescending(x => Math.Round(_sd.ChieuDai(x), 2)).First();
                var a = PNut(t.NutDau); var b = PNut(t.NutCuoi);
                bool dung = Math.Abs(a.X - b.X) < 0.01;
                DatChu(p.Ma, (a.X + b.X) / 2 + (dung ? 1 : 0), (a.Y + b.Y) / 2 - (dung ? 0 : 1.9), 7, dung ? CanhChu.Trai : CanhChu.Giua, MauDo, true);
            }
            foreach (var n in _sd.Nut.Where(n => n.Goi != LoaiGoi.Khong)) { var p = PNut(n.So); DatChu(n.So.ToString(), p.X + 1.8, p.Y - 1.4, 5.5, CanhChu.Trai, MauXanh, dem: false); }
        }

        public void TietDien()
        {
            var cotHoi = new HashSet<string>();
            foreach (var (p, td, y, z) in DoanTietDien())
            {
                if (td.StartsWith("Nách")) continue; // đoạn vút chia lăng trụ, kích thước có trong bảng tiết diện
                if (p.Loai == "CotHoi" && !cotHoi.Add(td)) continue; // cột hồi dày, ghi một lần cho đỡ rối
                var q = P(y, z);
                bool dung = p.Dung;
                DatChu(td, q.X + (dung ? 0.9 : 0), q.Y - (dung ? 0 : 1.9), 5.5, dung ? CanhChu.Trai : CanhChu.Giua, MauXanh);
            }
        }

        // ───────────────────────────── tải ─────────────────────────────

        private void MuiTen(double x0, double y0, double x1, double y1, int mau, double net = 0.15)
        {
            H.Net(x0, y0, x1, y1, mau, net);
            double dx = x1 - x0, dy = y1 - y0, l = Math.Sqrt(dx * dx + dy * dy);
            if (l < 0.3) return;
            dx /= l; dy /= l;
            double d = Math.Min(1.2, 0.6 * l);
            H.Tuyen(new[] { (x1, y1), (x1 - dx * d - dy * d * 0.35, y1 - dy * d + dx * d * 0.35), (x1 - dx * d + dy * d * 0.35, y1 - dy * d - dx * d * 0.35) }, null, kin: true, mauTo: mau);
        }

        /// <summary>Một trường hợp tải: tải phân bố (kN/m), lực tập trung (kN), mô men (kNm) đúng như đặt vào mô hình.</summary>
        public void Tai(TaiTruongHop th)
        {
            var tai = th.Thanh.GroupBy(q => q.Thanh).ToDictionary(g => g.Key, g => (Y1: g.Sum(q => q.QY1), Z1: g.Sum(q => q.QZ1), Y2: g.Sum(q => q.QY2), Z2: g.Sum(q => q.QZ2)));
            double qMax = tai.Values.SelectMany(q => new[] { q.Y1, q.Z1, q.Y2, q.Z2 }).Select(Math.Abs).DefaultIfEmpty(0).Max();
            const double cao = 6;
            foreach (var p in _pt.Khung.PhanTu)
            {
                foreach (bool dung in new[] { true, false })
                {
                    double truoc = double.NaN, cachMui = 0;
                    foreach (int so in p.Thanh)
                    {
                        if (!tai.TryGetValue(so, out var q)) { truoc = double.NaN; continue; }
                        double q1 = dung ? q.Z1 : q.Y1, q2 = dung ? q.Z2 : q.Y2;
                        if (Math.Abs(q1) < 1e-6 && Math.Abs(q2) < 1e-6) { truoc = double.NaN; continue; }
                        var t = _sd.Thanh[so];
                        var a = PNut(t.NutDau); var b = PNut(t.NutCuoi);
                        int mau = dung ? MauXanh : MauDo;
                        // Tải nằm dọc theo trục thanh (trọng lượng cột) không vẽ được dải: vẽ một mũi tên cạnh thanh.
                        bool doc = dung ? Math.Abs(a.X - b.X) < 0.01 : Math.Abs(a.Y - b.Y) < 0.01;
                        double Dai(double v) => v / qMax * cao;
                        if (doc)
                        {
                            double xm = (a.X + b.X) / 2 - 1.2, ym = (a.Y + b.Y) / 2, s = Math.Sign(q1 + q2) * 2;
                            if (dung) MuiTen(xm, ym + s, xm, ym - s, mau); else MuiTen(xm - s, ym - 1.2, xm + s, ym - 1.2, mau);
                        }
                        else
                        {
                            // Dải đặt phía mũi tên đi tới, mũi tên chạm vào thanh.
                            (double X, double Y) G((double X, double Y) o, double v) => dung ? (o.X, o.Y + Dai(v)) : (o.X - Dai(v), o.Y);
                            H.Tuyen(new[] { a, G(a, q1), G(b, q2), b }, mau, 0.12, true, dung ? 0xE3ECF7 : 0xF8E4E5);
                            double l = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                            // Khoảng cách mũi tên tính nối tiếp qua các thanh, vì kèo bị chia nhỏ tại từng điểm nối.
                            double s = cachMui;
                            for (; s <= l + 1e-6; s += 3.2)
                            {
                                double r = s / l, v = q1 + (q2 - q1) * r;
                                (double X, double Y) o = (a.X + (b.X - a.X) * r, a.Y + (b.Y - a.Y) * r);
                                if (Math.Abs(Dai(v)) > 0.5) { var g = G(o, v); MuiTen(g.X, g.Y, o.X, o.Y, mau, 0.1); }
                            }
                            cachMui = s - l;
                        }
                        // Giá trị ghi một lần cho mỗi đoạn tải không đổi; tải hình thang ghi hai đầu.
                        void Ghi(double v, double r)
                        {
                            if (p.Loai is "CuaTroiDung" or "MaiCuaTroi") return; // nóc gió quá nhỏ trên hình
                            double x = a.X + (b.X - a.X) * r, y = a.Y + (b.Y - a.Y) * r;
                            if (doc) DatChu(S(Math.Abs(v)), x - 2.2, y, 6, CanhChu.Phai, mau);
                            else if (dung) DatChu(S(Math.Abs(v)), x, y + Dai(v) - Math.Sign(-v) * 1.4, 6, CanhChu.Giua, mau);
                            else DatChu(S(Math.Abs(v)), x - Dai(v) - Math.Sign(v) * 0.8, y, 6, v > 0 ? CanhChu.Phai : CanhChu.Trai, mau);
                        }
                        if (Math.Abs(q1 - q2) < 0.005) { if (double.IsNaN(truoc) || Math.Abs(q1 - truoc) > 0.005) Ghi(q1, 0.5); }
                        else { if (double.IsNaN(truoc) || Math.Abs(q1 - truoc) > 0.005) Ghi(q1, 0); Ghi(q2, 1); }
                        truoc = q2;
                    }
                }
            }
            Khung();
            foreach (var g in th.Nut.GroupBy(n => n.Nut))
            {
                double fy = g.Sum(n => n.FY), fz = g.Sum(n => n.FZ), mm = g.Sum(n => n.M);
                var p = PNut(g.Key);
                const double l = 6;
                if (Math.Abs(fz) > 0.005) { double s = Math.Sign(-fz); MuiTen(p.X, p.Y - s * l, p.X, p.Y, MauXanh, 0.3); DatChu($"{S(Math.Abs(fz), "0.#")} kN", p.X, p.Y - s * (l + 1.2), 6, CanhChu.Giua, MauXanh, true); }
                if (Math.Abs(fy) > 0.005) { double s = Math.Sign(fy); MuiTen(p.X - s * l, p.Y, p.X, p.Y, MauDo, 0.3); DatChu($"{S(Math.Abs(fy), "0.#")} kN", p.X - s * (l + 0.6), p.Y, 6, s > 0 ? CanhChu.Phai : CanhChu.Trai, MauDo, true); }
                if (Math.Abs(mm) > 0.005)
                {
                    // Dấu dương quay từ Y sang Z: ngược chiều kim đồng hồ trên hình.
                    var cung = Enumerable.Range(0, 13).Select(i => (-40 + i * 260 / 12.0) * Math.PI / 180).Select(r => (p.X + 1.9 * Math.Cos(r), p.Y - 1.9 * Math.Sin(r))).ToList();
                    if (mm < 0) cung.Reverse();
                    H.Tuyen(cung, 0x7A5195, 0.25);
                    var (c0, c1) = (cung[cung.Count - 2], cung[cung.Count - 1]);
                    MuiTen(c0.Item1, c0.Item2, c1.Item1 + (c1.Item1 - c0.Item1) * 0.6, c1.Item2 + (c1.Item2 - c0.Item2) * 0.6, 0x7A5195, 0.25);
                    DatChu($"{S(Math.Abs(mm), "0.#")} kNm", p.X + 2.5, p.Y + 2.6, 6, CanhChu.Trai, 0x7A5195, true);
                }
            }
        }

        // ───────────────────────────── nội lực, biến dạng ─────────────────────────────

        /// <summary>Bao nội lực các tổ hợp tính toán. Mô men vẽ về thớ căng; lực dọc, lực cắt dương vẽ phía trên thanh ngang, bên trái cột.</summary>
        public void BaoNoiLuc(char dl)
        {
            GiaTriBao B(int i) => dl == 'M' ? _pt.Bao[i].M : dl == 'N' ? _pt.Bao[i].N : _pt.Bao[i].V;
            double vMax = _pt.Bao.Select((_, i) => Math.Max(Math.Abs(B(i).Max), Math.Abs(B(i).Min))).Max();
            if (vMax < 1e-6) { Khung(); return; }
            double k = 9 / vMax;
            var nhom = Enumerable.Range(0, _pt.Diem.Count).GroupBy(i => _pt.Diem[i].Thanh).Select(g => (T: _sd.Thanh[g.Key], I: g.ToList())).ToList();
            foreach (var (max, mau, nen) in new[] { (true, MauDo, 0xF8E4E5), (false, MauXanh, 0xE3ECF7) })
                foreach (var (t, ii) in nhom)
                {
                    var n = Phap(t); double s = dl == 'M' ? -k : k;
                    var d = ii.Select(i => { double v = max ? B(i).Max : B(i).Min; var o = P(_pt.Diem[i].Y, _pt.Diem[i].Z); return (o.X + n.X * v * s, o.Y + n.Y * v * s); }).ToList();
                    H.Tuyen(d.Prepend(PNut(t.NutDau)).Append(PNut(t.NutCuoi)), null, kin: true, mauTo: nen);
                    H.Tuyen(d.Prepend(PNut(t.NutDau)).Append(PNut(t.NutCuoi)), mau, 0.18);
                }
            Khung(net: 0.35);
            // Dầm, kèo ghi theo từng nửa nhịp giữa hai cột, cột ghi theo từng nửa tầng. Trị lớn đặt trước để không bị mất chỗ.
            var truc = _pt.Khung.PhanTu.Where(p => p.Loai == "Cot").Select(p => p.Y0).OrderBy(y => y).ToList();
            var tang = _pt.Khung.PhanTu.Where(p => p.Loai == "DamSanXuong").Select(p => p.Z0).Concat(new[] { _sd.Nut.Min(n => n.Z), _pt.Khung.PhanTu.Max(p => p.Z1) }).Distinct().OrderBy(z => z).ToList();
            static double GiuaDoan(List<double> moc, double v) { int i = 0; while (i + 2 < moc.Count && v > moc[i + 1]) i++; return moc.Count > 1 ? (moc[i] + moc[i + 1]) / 2 : double.NaN; }
            static int NuaDoan(List<double> moc, double v) { int i = 0; while (i + 2 < moc.Count && v > moc[i + 1]) i++; return 2 * i + (moc.Count > 1 && v > (moc[i] + moc[i + 1]) / 2 ? 1 : 0); }
            var nhan = new List<(double V, int I, ThanhTinh T, bool Max)>();
            foreach (var g in nhom.SelectMany(x => x.I.Select(i => (x.T, I: i))).GroupBy(x => (x.T.PhanTu, _pt.Khung.Tim(x.T.PhanTu)?.Dung == true
                         ? NuaDoan(tang, (_sd.Nut[x.T.NutDau].Z + _sd.Nut[x.T.NutCuoi].Z) / 2 + 1e-6 * _pt.Diem[x.I].XThanh) : NuaDoan(truc, _pt.Diem[x.I].Y))))
                foreach (bool max in new[] { true, false })
                {
                    var ii = g.Select(x => x.I).ToList();
                    double V(int i) => max ? B(i).Max : B(i).Min;
                    var tot = max ? ii.OrderByDescending(V).First() : ii.OrderBy(V).First();
                    // Trị nằm ngay chỗ chia đôi đoạn mà nửa kia còn lớn hơn thì không phải cực trị, không ghi.
                    bool dung = _pt.Khung.Tim(g.Key.PhanTu)?.Dung == true;
                    double Vt(int i) => dung ? _pt.Diem[i].Z : _pt.Diem[i].Y;
                    var moc = dung ? tang : truc; double giua = GiuaDoan(moc, Vt(tot));
                    if (Math.Abs(Vt(tot) - giua) < 0.3 && Enumerable.Range(0, _pt.Diem.Count).Any(i => _pt.Diem[i].PhanTu == g.Key.PhanTu && Math.Abs(Vt(i) - giua) < 0.8 && (max ? V(i) > V(tot) + 1e-6 : V(i) < V(tot) - 1e-6))) continue;
                    if (max ? V(tot) > 0 : V(tot) < 0) nhan.Add((V(tot), tot, _sd.Thanh[_pt.Diem[tot].Thanh], max));
                }
            var daGhi = new List<(double V, double X, double Y)>();
            foreach (var (v, i, t, max) in nhan.Where(x => Math.Abs(x.V) >= 0.05 * vMax).OrderByDescending(x => Math.Abs(x.V)))
            {
                var o = P(_pt.Diem[i].Y, _pt.Diem[i].Z);
                if (daGhi.Any(g => Math.Abs(g.V - v) < 0.02 * Math.Abs(v) && Math.Abs(g.X - o.X) < 9 && Math.Abs(g.Y - o.Y) < 6)) continue;
                daGhi.Add((v, o.X, o.Y));
                var n = Phap(t); double s = (dl == 'M' ? -1 : 1) * Math.Sign(v), d = Math.Abs(v) * k + 1.3;
                double dx = n.X * s, dy = n.Y * s;
                DatChu(S(v, Math.Abs(v) >= 100 ? "0" : "0.#"), o.X + dx * d, o.Y + dy * d, 6, Math.Abs(dx) > 0.7 ? dx > 0 ? CanhChu.Trai : CanhChu.Phai : CanhChu.Giua, max ? MauDo : MauXanh, dem: false);
            }
        }

        /// <summary>Hình biến dạng của một tổ hợp tiêu chuẩn; <paramref name="cv"/>: chuyển vị (m) tại từng điểm tính.</summary>
        public void BienDang((double UY, double UZ)[] cv, bool ngang)
        {
            Khung(mo: true);
            double uMax = cv.Max(c => Math.Sqrt(c.UY * c.UY + c.UZ * c.UZ));
            if (uMax < 1e-9) return;
            double k = 6 / uMax;
            foreach (var g in Enumerable.Range(0, _pt.Diem.Count).GroupBy(i => _pt.Diem[i].Thanh))
                H.Tuyen(g.Select(i => { var o = P(_pt.Diem[i].Y, _pt.Diem[i].Z); return (o.X + cv[i].UY * k, o.Y - cv[i].UZ * k); }), MauDo, 0.35);
            foreach (var p in _pt.Khung.PhanTu.Where(p => ngang ? p.Loai == "Cot" : !p.Dung && p.Loai is "Keo" or "DamSanXuong" or "DamSan"))
            {
                var ii = Enumerable.Range(0, _pt.Diem.Count).Where(i => _pt.Diem[i].PhanTu == p.Ma).ToList();
                if (ii.Count == 0) continue;
                // Cột: mọi nút của cột; dầm, kèo: điểm võng nhất trong từng nhịp giữa hai cột.
                var chon = ngang ? ii.Where(i => _pt.Diem[i].Z == ii.Max(j => _pt.Diem[j].Z) || _pt.Khung.PhanTu.Any(d => d.Loai == "DamSanXuong" && Math.Abs(d.Z0 - _pt.Diem[i].Z) < 1e-6)).GroupBy(i => Math.Round(_pt.Diem[i].Z, 3)).Select(g => g.First())
                    : ii.GroupBy(i => _pt.Khung.PhanTu.Count(c => c.Loai == "Cot" && c.Y0 < _pt.Diem[i].Y - 1e-6)).Select(g => g.OrderByDescending(i => Math.Abs(cv[i].UZ)).First());
                foreach (int i in chon)
                {
                    var o = P(_pt.Diem[i].Y, _pt.Diem[i].Z);
                    double u = (ngang ? cv[i].UY : cv[i].UZ) * 1000;
                    if (Math.Abs(u) < 0.05) continue;
                    if (ngang) DatChu(S(u, "0.0"), o.X + 2 + Math.Max(0, cv[i].UY * k), o.Y - 1.6 - cv[i].UZ * k, 6.5, CanhChu.Trai, MauDo);
                    else DatChu(S(u, "0.0"), o.X, o.Y - cv[i].UZ * k + 1.9, 6.5, CanhChu.Giua, MauDo);
                }
            }
        }

        /// <summary>Hệ số sử dụng ghi lên cấu kiện, tô theo mức.</summary>
        public void HeSo(IEnumerable<(double Y, double Z, double HeSo)> ds)
        {
            Khung();
            foreach (var (y, z, hs) in ds.OrderByDescending(d => d.HeSo))
            {
                var p = P(y, z);
                DatChu(S(hs, "0.00"), p.X, p.Y - 1.8, 7, CanhChu.Giua, MauHeSo(hs), true);
            }
        }

        public static int MauHeSo(double hs) => hs > 1 ? 0xC00000 : hs > 0.9 ? 0xB45F06 : hs > 0.7 ? 0x1F5FA8 : 0x2E7D32;
    }
}
