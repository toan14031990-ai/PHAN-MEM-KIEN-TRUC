using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Đèn khu sản xuất và buồng thang bộ, cùng công thức quang thông với đèn các phòng.
    /// Khu sản xuất: đèn treo giữa các khung kèo, đáy đèn ngang đáy kèo (hoặc đáy dầm phụ) nên không vướng cầu trục, dầm, cột.
    /// Buồng thang: đèn gắn dưới bản chiếu nghỉ, chiếu tới phía trên; chỗ trên cùng không có bản thì gắn tường.
    /// </summary>
    public sealed partial class BoTriKienTruc
    {
        private void BoTriDenXuongThang()
        {
            var kb = _kt.Tran;
            if (_dungThu || !kb.BoTriDen) return;
            if (kb.Xuong != CongViecXuong.Khong && !_ct.LaNhaVanPhong)
                for (int t = 1; t <= (_kq.NhieuTang?.SoTang ?? 1); t++) DenKhuSanXuat(t);
            if (kb.DenThang) DenBuongThang();
            var xuong = _kq.KhuDen.Where(k => !k.LaThang).ToList(); var thang = _kq.KhuDen.Where(k => k.LaThang).ToList();
            if (xuong.Count > 0)
                _tb.ThongTin(PathTran + ".xuong", $"Đèn khu sản xuất: {string.Join("; ", xuong.Select(k => $"tầng {k.Tang} {k.Den.Count} bộ {k.MauDen!.CongSuat:0} W, {k.LuxDat:0} lux"))} (yêu cầu {xuong[0].LuxYeuCau:0} lux, {xuong[0].LoaiPhong}). Công nghệ cần sáng hơn thì sửa ô độ rọi khu sản xuất.");
            if (thang.Count > 0)
                _tb.ThongTin(PathTran + ".denThang", $"Đèn buồng thang: {thang.Sum(k => k.Den.Count)} bộ, độ rọi {_q.Tran.LuxThang:0} lux. Đèn sự cố, đèn chỉ dẫn thoát nạn theo hồ sơ phòng cháy.");
        }

        // ───────────────────────────── khu sản xuất ─────────────────────────────

        private void DenKhuSanXuat(int tang)
        {
            var q = _q.Tran; var kb = _kt.Tran;
            var cv = q.DoRoiXuong.FirstOrDefault(x => x.CongViec == kb.Xuong) ?? throw new InvalidOperationException($"Thiếu độ rọi cho công việc {kb.Xuong} trong mục \"tran\" của quy tắc kiến trúc.");
            var nt = _kq.NhieuTang;
            double zSan = nt?.ZTang(tang) ?? 0;
            bool duoiSan = nt != null && tang < nt.SoTang;
            var (x0, y0, x1, y1) = LongThongThuy(new PhongDinhVi { Tang = tang, X0 = 0, Y0 = 0, X1 = L, Y1 = B }, _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe));

            var tru = new List<(double X0, double Y0, double X1, double Y1)>();
            if (_kq.VungVanPhong is { NgoaiXuong: false } && _kq.VanPhong is { } vp && _ct.KhoiVanPhong is { } kvp && kvp.CotNenTang1 + kvp.TongChieuCao > zSan + 1) tru.Add(vp);
            tru.AddRange(_kq.Phong.Where(r => r.Tang == tang && !TrongKhoiVanPhong(r)).Select(r => (r.X0, r.Y0, r.X1, r.Y1)));
            if (nt != null) tru.AddRange(nt.Buong.Select(b => (b.X0, b.Y0, b.X1, b.Y1)));
            tru = tru.Select(r => (X0: Math.Max(r.X0, x0), Y0: Math.Max(r.Y0, y0), X1: Math.Min(r.X1, x1), Y1: Math.Min(r.Y1, y1))).Where(r => r.X1 > r.X0 + 1 && r.Y1 > r.Y0 + 1).ToList();
            double dt = (x1 - x0) * (y1 - y0) / 1e6 - DienTichHop(tru);
            if (dt < 5) return;

            // Đáy kèo theo mái dốc; dưới sàn tầng trên thì đáy dầm phụ (đèn nằm lọt giữa các dầm).
            double DayTreo(double y) => duoiSan ? nt!.ZTang(tang + 1) - nt.DaySan - nt.DamPhuH
                : _kq.Mai.Mat.Count > 0 ? _kq.Mai.Zt(y) - _kq.Mai.KetCau.KeoH / _kq.Mai.CosAlpha : _ct.KhoiNha.CaoDoDinhCot;
            double cao = Enumerable.Range(0, 9).Select(i => DayTreo(y0 + (y1 - y0) * (i + 0.5) / 9)).Average() - zSan;
            double hm = Math.Max(1, (cao - q.MatLamViec) / 1000), u = q.U(dt / (hm * (x1 - x0 + y1 - y0) / 1000));
            double lux = kb.DoRoiXuong is double e && e > 0 ? e : cv.Lux, cachMax = q.TyLeKhoangCachDen * hm * 1000;
            // Mẫu đúng tầm cao và mẫu nhỏ hơn một cỡ: lấy cách tốn ít điện hơn.
            int hop = Math.Max(0, q.DenXuong.FindIndex(d => d.CaoDen <= 0 || cao <= d.CaoDen));
            var cacMau = q.DenXuong.Skip(Math.Max(0, hop - 1)).Take(hop == 0 ? 1 : 2).Select(d => q.LayDen(d.Ma)).ToList();
            double r = cacMau.Max(d => d.Rong) / 2;

            // Chỗ không treo được: phần trừ, vách, cột (nới thêm nửa đèn).
            var cam = tru.Concat(_kq.Tuong.Where(w => w.Loai != LoaiTuong.BaoChe && w.CoTang(tang))
                    .Select(w => (Math.Min(w.Dau.X, w.Cuoi.X) - w.Day / 2, Math.Min(w.Dau.Y, w.Cuoi.Y) - w.Day / 2, Math.Max(w.Dau.X, w.Cuoi.X) + w.Day / 2, Math.Max(w.Dau.Y, w.Cuoi.Y) + w.Day / 2)))
                .Concat(_cot.Select(c => (c.X - c.KichThuocX / 2, c.Y - c.KichThuocY / 2, c.X + c.KichThuocX / 2, c.Y + c.KichThuocY / 2)))
                .Select(k => (X0: k.Item1 - r - 100, Y0: k.Item2 - r - 100, X1: k.Item3 + r + 100, Y1: k.Item4 + r + 100)).ToList();
            var damPhu = duoiSan ? nt!.YDamPhu : new List<double>();
            double gan = (duoiSan ? nt!.DamPhuB : 0) / 2 + r + 50;
            double TranhDam(double y)
            {
                double d = damPhu.Where(v => Math.Abs(v - y) < gan).DefaultIfEmpty(double.NaN).First();
                return double.IsNaN(d) ? y : d + (y >= d ? gan : -gan);
            }

            static List<(double A, double B)> Khoang(IEnumerable<double> truc, double a, double b)
            {
                var ds = truc.Where(v => v > a + 1500 && v < b - 1500).OrderBy(v => v).ToList();
                ds.Insert(0, a); ds.Add(b);
                return ds.Zip(ds.Skip(1), (p, s) => (p, s)).Where(k => k.s - k.p > 1500).ToList();
            }
            var kx = Khoang(_l.TrucNgangChinh.Select(t => t.ToaDo), x0, x1); var ky = Khoang(_l.TrucDocChinh.Select(t => t.ToaDo), y0, y1);
            static List<(double A, double B)> Chia(List<(double A, double B)> ks, double cach) => ks.SelectMany(k =>
            {
                int n = Math.Max(1, (int)Math.Ceiling((k.B - k.A) / cach - 0.1));
                return Enumerable.Range(0, n).Select(i => (k.A + (k.B - k.A) * i / n, k.A + (k.B - k.A) * (i + 1) / n));
            }).ToList();

            List<Diem2> Dat(double cx, double cy)
            {
                var kq = new List<Diem2>();
                var oy = Chia(ky, cy);
                foreach (var (xa, xb) in Chia(kx, cx))
                    foreach (var (ya, yb) in oy)
                    {
                        double x = (xa + xb) / 2, y = TranhDam((ya + yb) / 2);
                        var chan = cam.Where(c => c.X0 < xb && c.X1 > xa && c.Y0 < yb && c.Y1 > ya).ToList();
                        if (chan.Count > 0)
                        {
                            bool Trong(double px, double py) => px > x0 + r && px < x1 - r && py > y0 + r && py < y1 - r && !chan.Any(c => px > c.X0 && px < c.X1 && py > c.Y0 && py < c.Y1);
                            // Ô bị chiếm một phần: chỉ đặt đèn khi còn trống từ một phần tư, dời về giữa phần trống.
                            const int n = 12;
                            var trong = (from i in Enumerable.Range(0, n) from j in Enumerable.Range(0, n)
                                         let p = new Diem2(xa + (xb - xa) * (i + 0.5) / n, ya + (yb - ya) * (j + 0.5) / n)
                                         where Trong(p.X, p.Y) select p).ToList();
                            if (trong.Count < n * n / 4) continue;
                            if (!Trong(x, y))
                            {
                                var g = new Diem2(trong.Average(p => p.X), trong.Average(p => p.Y));
                                var cho = trong.Select(p => new Diem2(p.X, TranhDam(p.Y))).Where(p => Trong(p.X, p.Y)).OrderBy(p => (p - g).DoDai).ToList();
                                if (cho.Count == 0) continue;
                                (x, y) = (cho[0].X, cho[0].Y);
                            }
                        }
                        kq.Add(new Diem2(Math.Round(x), Math.Round(y)));
                    }
                return kq;
            }

            List<double> Buoc(List<(double A, double B)> ks) => ks.Select(k => Math.Round(k.B - k.A)).Distinct().OrderByDescending(v => v).Take(4).SelectMany(v => Enumerable.Range(1, 60).Select(n => v / n))
                .Where(c => c <= cachMax && c >= 3 * r + 300).DefaultIfEmpty(cachMax).ToList();
            var cacX = Buoc(kx).Select(c => (Cach: c, N: Chia(kx, c).Count)).GroupBy(c => c.N).Select(g => g.First()).ToList();
            var cacY = Buoc(ky).Select(c => (Cach: c, N: Chia(ky, c).Count)).GroupBy(c => c.N).Select(g => g.First()).ToList();
            double phanTrong = dt / ((x1 - x0) * (y1 - y0) / 1e6);
            var khu = new KhuDenDinhVi
            {
                Ten = "KHU SẢN XUẤT", Ma = "XUONG", Tang = tang, X0 = x0, Y0 = y0, X1 = x1, Y1 = y1, ZSan = zSan, Tru = tru, DienTich = dt, LuxYeuCau = lux, LuxTieuChuan = cv.LuxTieuChuan ?? cv.Lux,
                LoaiPhong = kb.DoRoiXuong is > 0 ? "độ rọi nhập tay" : cv.Ten,
            };
            double tot = double.MaxValue;
            foreach (var mau in cacMau)
            {
                double motDen = mau.QuangThong * u * q.HeSoSuyGiam / dt, canDen = lux / motDen;
                double Diem(double n, double cx, double cy) => n * (mau.CongSuat + 5) * (1 + 0.15 * Math.Abs(Math.Log(cx / cy)));
                // Xét từ cách ước tính tốt nhất; đủ sáng rồi thì chỉ thử tiếp những cách còn có thể tốt hơn.
                foreach (var (cx, cy, uoc) in cacX.SelectMany(a => cacY.Select(b => (a.Cach, b.Cach, a.N * b.N * phanTrong))).Where(c => c.Item3 >= canDen * 0.92)
                             .OrderBy(c => Diem(Math.Max(canDen, c.Item3), c.Item1, c.Item2)).Take(25))
                {
                    if (Diem(Math.Max(canDen, uoc * 0.95), cx, cy) >= tot) break;
                    var ds = Dat(cx, cy);
                    if (ds.Count == 0) continue;
                    bool du = ds.Count * motDen >= lux - 0.5;
                    double diem = du ? Diem(ds.Count, cx, cy) : 1e9 - ds.Count * mau.QuangThong;
                    if (diem >= tot) continue;
                    tot = diem; khu.CachX = cx; khu.CachY = cy; khu.MauDen = mau; khu.LuxDat = ds.Count * motDen;
                    khu.Den = ds.Select(p => new DenTreoDinhVi(p.X, p.Y, Math.Round(DayTreo(p.Y)) + mau.Cao)).ToList();
                }
            }
            if (khu.Den.Count == 0) { _tb.CanhBao(PathTran + ".xuong", $"Tầng {tang}: chưa đặt được đèn khu sản xuất."); return; }
            if (lux < khu.LuxTieuChuan) _tb.CanhBao(PathTran + ".doRoiXuong", $"Độ rọi khu sản xuất {lux:0} lux thấp hơn tiêu chuẩn {khu.LuxTieuChuan:0} lux ({cv.Ten}).");
            if (khu.LuxDat < lux - 0.5) _tb.CanhBao(PathTran + ".xuong", $"Tầng {tang}: không đủ chỗ treo đèn, khu sản xuất chỉ đạt {khu.LuxDat:0} lux dưới mức {lux:0} lux.");
            _kq.KhuDen.Add(khu);
        }

        /// <summary>Diện tích hợp của các hình chữ nhật (chồng nhau tính một lần), m².</summary>
        private static double DienTichHop(List<(double X0, double Y0, double X1, double Y1)> ds)
        {
            var xs = ds.SelectMany(r => new[] { r.X0, r.X1 }).Distinct().OrderBy(v => v).ToList();
            double s = 0;
            for (int i = 1; i < xs.Count; i++)
            {
                double giua = (xs[i - 1] + xs[i]) / 2, cuoi = double.MinValue, dai = 0;
                foreach (var r in ds.Where(r => r.X0 < giua && r.X1 > giua).OrderBy(r => r.Y0))
                {
                    dai += Math.Max(0, r.Y1 - Math.Max(r.Y0, cuoi));
                    cuoi = Math.Max(cuoi, r.Y1);
                }
                s += dai * (xs[i] - xs[i - 1]);
            }
            return s / 1e6;
        }

        // ───────────────────────────── buồng thang ─────────────────────────────

        private void DenBuongThang()
        {
            var q = _q.Tran;
            var buong = (_kq.NhieuTang?.Buong ?? new List<BuongThangDinhVi>()).Where(b => !b.LaThangMay).Select(b => (b.X0, b.Y0, b.X1, b.Y1)).ToList();
            foreach (var nhom in _kq.CauThang.GroupBy(c => c.Ma))
            {
                var ds = nhom.OrderBy(c => c.ZChan).ToList();
                var tam = new Diem2(ds.Average(c => (c.HopBao.X0 + c.HopBao.X1) / 2), ds.Average(c => (c.HopBao.Y0 + c.HopBao.Y1) / 2));
                bool vp = ds[0].TrongVanPhong;
                bool Chua((double X0, double Y0, double X1, double Y1) o) => tam.X > o.X0 && tam.X < o.X1 && tam.Y > o.Y0 && tam.Y < o.Y1;
                var hop = vp ? _kq.OThang.Select(o => (o.X0, o.Y0, o.X1, o.Y1)).FirstOrDefault(Chua) : buong.FirstOrDefault(Chua);
                if (hop.Item3 <= hop.Item1) continue; // thang hở trong xưởng: đèn khu sản xuất chiếu tới

                // Các mặt chiếu theo cao độ; mặt sàn chân thang nằm dưới chiếu tới của đợt đầu.
                var mat = new List<(double X0, double Y0, double X1, double Y1, double Z, double Day, int Tang)>();
                foreach (var c in ds)
                    foreach (var n in c.ChieuNghi.Where(n => n.Bien.Count > 2))
                        mat.Add((n.Bien.Min(p => p.X), n.Bien.Min(p => p.Y), n.Bien.Max(p => p.X), n.Bien.Max(p => p.Y), n.Z, n.Day, n.LaChieuToi ? c.TangDinh : c.TangChan));
                var toi = ds[0].ChieuNghi.FirstOrDefault(n => n.LaChieuToi && n.Bien.Count > 2);
                if (toi == null) continue;
                mat.Add((toi.Bien.Min(p => p.X), toi.Bien.Min(p => p.Y), toi.Bien.Max(p => p.X), toi.Bien.Max(p => p.Y), ds[0].ZChan, 0, ds[0].TangChan));

                double luot = (hop.Item3 - hop.Item1) * (hop.Item4 - hop.Item2) / 2e6; // mỗi mặt chiếu lo nửa buồng thang
                foreach (var g in mat.GroupBy(m => m.Tang).OrderBy(g => g.Key))
                {
                    var ch = g.OrderBy(m => m.Z).Select(m =>
                    {
                        var tren = mat.Where(k => k.Z > m.Z + 2000 && Math.Min(k.X1, m.X1) - Math.Max(k.X0, m.X0) > 300 && Math.Min(k.Y1, m.Y1) - Math.Max(k.Y0, m.Y0) > 300).OrderBy(k => k.Z).ToList();
                        return (M: m, Tuong: tren.Count == 0, Z: tren.Count > 0 ? tren[0].Z - tren[0].Day : m.Z + q.CaoDenTuongThang);
                    }).ToList();
                    double cao = ch.Average(c => c.Z - c.M.Z) / 1000, dt = luot * ch.Count;
                    double u = q.U(2 * luot / (cao * (hop.Item3 - hop.Item1 + hop.Item4 - hop.Item2) / 1000));
                    // Mẫu đèn tốn ít điện nhất; mỗi chiếu không quá ba bộ.
                    var chon = q.DenThang.Select(ma => q.LayDen(ma)).Select(d => (D: d, N: (int)Math.Ceiling(q.LuxThang * dt / (d.QuangThong * u * q.HeSoSuyGiam) / ch.Count - 1e-6)))
                        .OrderBy(x => x.N > 3).ThenBy(x => x.N * x.D.CongSuat).ThenBy(x => x.N).First();
                    var khu = new KhuDenDinhVi
                    {
                        LaThang = true, Ten = $"BUỒNG THANG {nhom.Key}", Ma = nhom.Key, Tang = g.Key, TrongVanPhong = vp, X0 = hop.Item1, Y0 = hop.Item2, X1 = hop.Item3, Y1 = hop.Item4,
                        ZSan = g.Min(m => m.Z), DienTich = dt, LuxYeuCau = q.LuxThang, LuxTieuChuan = q.LuxThang, LoaiPhong = "cầu thang", MauDen = chon.D,
                    };
                    foreach (var (m, tuong, z) in ch)
                    {
                        double r = chon.D.Rong / 2, w = m.X1 - m.X0, h = m.Y1 - m.Y0;
                        bool theoX = w >= h;
                        double cx = (m.X0 + m.X1) / 2, cy = (m.Y0 + m.Y1) / 2;
                        if (tuong)
                        {
                            // Sát tường phía xa giữa buồng thang.
                            double lui = r + 60, bx = (hop.Item1 + hop.Item3) / 2, by = (hop.Item2 + hop.Item4) / 2;
                            if (theoX) cy = cy > by ? m.Y1 - lui : m.Y0 + lui; else cx = cx > bx ? m.X1 - lui : m.X0 + lui;
                        }
                        // Dải dọc chiếu không bị cột chiếm, chia đều cho các đèn.
                        double dau = theoX ? m.X0 : m.Y0, cuoi = theoX ? m.X1 : m.Y1, giua = (dau + cuoi) / 2;
                        foreach (var c in _cot.Where(c => theoX ? Math.Abs(c.Y - cy) < c.KichThuocY / 2 + r + 30 && c.X > m.X0 - 300 && c.X < m.X1 + 300
                                                                : Math.Abs(c.X - cx) < c.KichThuocX / 2 + r + 30 && c.Y > m.Y0 - 300 && c.Y < m.Y1 + 300))
                        {
                            double v = theoX ? c.X : c.Y, nua = (theoX ? c.KichThuocX : c.KichThuocY) / 2;
                            if (v < giua) dau = Math.Max(dau, v + nua); else cuoi = Math.Min(cuoi, v - nua);
                        }
                        for (int i = 0; i < chon.N; i++)
                        {
                            double v = Math.Round(dau + (cuoi - dau) * (i + 0.5) / chon.N);
                            khu.Den.Add(new DenTreoDinhVi(theoX ? v : Math.Round(cx), theoX ? Math.Round(cy) : v, Math.Round(z), tuong));
                        }
                    }
                    khu.LuxDat = khu.Den.Count * chon.D.QuangThong * u * q.HeSoSuyGiam / dt;
                    _kq.KhuDen.Add(khu);
                }
            }
            _kq.KhuDen = _kq.KhuDen.OrderBy(k => k.LaThang).ThenBy(k => k.Tang).ThenBy(k => k.Ma, StringComparer.Ordinal).ToList();
        }
    }
}
