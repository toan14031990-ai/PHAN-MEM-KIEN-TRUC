using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.SketchUp
{
    /// <summary>Cầu thang (bậc, bản thang hoặc limông, chiếu nghỉ, lan can) và vách ngăn, cửa buồng vệ sinh.</summary>
    public sealed partial class DungCanh
    {
        private void CauThang(CauThangDinhVi t, bool tren)
        {
            // Hệ cục bộ của khuôn: gốc ở chân thang, trục U hướng lên vế đầu; các tầng giống nhau ra cùng một component.
            var g = new Diem3(t.Goc.X, t.Goc.Y, t.ZChan);
            var x = new Diem3(t.U.X, t.U.Y, 0); var y = Diem3.TrucZ.Cheo(x);
            Diem3 L(Diem2 p, double z) { var d = new Diem3(p.X, p.Y, z) - g; return new Diem3(d.Nhan(x), d.Nhan(y), d.Z); }
            var k = new KhuonSk { Ten = $"Cầu thang {t.Ma} cao {t.ChieuCao:0}", MoTa = t.MoTa };
            bool bt = t.VatLieu == VatLieuCauThang.Btct;
            string vl = bt ? VlBeTong : VlThepSon;
            foreach (var v in t.Ve) VeThang(k, t, v, L, bt, vl);
            foreach (var c in t.ChieuNghi)
            {
                // Chiếu tới trùng bản sàn tầng: chỉ dựng khi chỗ đó không có sàn.
                if (c.LaChieuToi && CoSan(c.Bien, c.Z)) continue;
                double day = Math.Max(c.Day, bt ? 100 : 6);
                k.Khoi.Add(CanhSketchUp.Keo("Chiếu nghỉ", vl, c.Bien.Select(p => L(p, c.Z - day)), new Diem3(0, 0, day)));
            }
            foreach (var l in t.LanCan)
            {
                if (l.ChiTangTren && !tren) continue;
                LanCan(k, t, l, L);
            }
            var b = _c.Gop(k);
            _c.Dat(b, "Cầu thang", $"{t.Ma} tầng {t.TangChan}–{t.TangDinh}", g, x, y);
        }

        private bool CoSan(List<Diem2> bien, double z)
        {
            double cx = bien.Average(p => p.X), cy = bien.Average(p => p.Y);
            bool Trong(List<Diem2> d) => cx > d.Min(p => p.X) && cx < d.Max(p => p.X) && cy > d.Min(p => p.Y) && cy < d.Max(p => p.Y);
            return _m3.Loai<San3D>().Any(s => Math.Abs(s.ZMat - z) < 5 && Trong(s.Bien) && !s.Lo.Any(Trong));
        }

        private static void VeThang(KhuonSk k, CauThangDinhVi t, VeThangDinhVi v, Func<Diem2, double, Diem3> L, bool bt, string vl)
        {
            int n = v.SoBac;
            if (n < 1) return;
            if (v.Xoan)
            {
                for (int i = 0; i + 1 < v.CoBac.Count; i++)
                    k.Khoi.Add(CanhSketchUp.Keo($"Bậc {i + 1}", vl, new[] { v.CoBac[i].A, v.CoBac[i].B, v.CoBac[i + 1].B, v.CoBac[i + 1].A }.Select(p => L(p, v.ZBac[i] - 50)), new Diem3(0, 0, 50)));
                return;
            }
            var d = v.HuongLen; var (a0, b0) = v.CoBac[0];
            double S(int i) => (v.CoBac[i].A - a0).Nhan(d);
            double zc = v.Z0, zd = v.Z1, sc = S(n - 1);
            if (bt)
            {
                // Bản thang răng cưa: cổ bậc và mặt bậc phía trên, mặt dưới song song đường dốc.
                double doc = n > 1 ? (zd - v.ZBac[0]) / sc : 0, day = Math.Max(t.DayBanThang, 80) * Math.Sqrt(1 + doc * doc);
                var p = new List<(double S, double Z)> { (0, zc) };
                for (int i = 0; i < n; i++) { p.Add((S(i), v.ZBac[i])); if (i + 1 < n) p.Add((S(i + 1), v.ZBac[i])); }
                p.Add((sc, v.Z0 + doc * sc - day)); p.Add((0, zc - day));
                var w = b0 - a0; var goc = L(a0, 0); var ngang = L(b0, 0) - goc;
                k.Khoi.Add(CanhSketchUp.Keo("Bản thang", vl, p.Select(q => L(a0 + d * q.S, q.Z)), ngang));
                return;
            }
            double dayBac = Math.Max(t.DayBacThep, 5);
            for (int i = 0; i + 1 < n; i++)
            {
                var (a, b) = v.CoBac[i];
                k.Khoi.Add(CanhSketchUp.Keo($"Bậc {i + 1}", vl, new[] { a, b, b + d * (S(i + 1) - S(i)), a + d * (S(i + 1) - S(i)) }.Select(q => L(q, v.ZBac[i] - dayBac)), new Diem3(0, 0, dayBac)));
            }
            double cao = t.Limong.H > 0 ? t.Limong.H : 200, rong = t.Limong.B > 0 ? Math.Min(t.Limong.B, 100) : 10;
            var ng = (b0 - a0).DonVi;
            var li = t.VatLieu == VatLieuCauThang.ThepXuongCa ? new[] { (a0 + b0) * 0.5 } : new[] { a0 - ng * (rong / 2), b0 + ng * (rong / 2) };
            foreach (var q in li)
                k.Khoi.Add(CanhSketchUp.ThanhHop("Limông", vl, L(q, zc - cao / 4), L(q + d * sc, zd - (zd - zc) / n - cao / 4 + 0.001), rong, cao));
        }

        /// <summary>Một đoạn thẳng của lan can; TheoVe: chạy dọc vế thang (trụ đứng trên mũi bậc), ngược lại nằm trên chiếu nghỉ hoặc sàn.</summary>
        private readonly record struct DoanLanCan(Diem2 A, Diem2 B, double Za, double Zb, bool TheoVe, double B3);

        /// <summary>
        /// Đường lan can của bản vẽ chỉ có mặt bằng; ở đây trả lại cao độ cho từng đoạn. Thang nhiều đợt có các vế chồng nhau trên mặt bằng:
        /// một nét trên mặt bằng thành nhiều đoạn, mỗi vế, mỗi chiếu nghỉ một đoạn, và thêm đoạn nối ở chiếu nghỉ phía chân thang.
        /// </summary>
        private static List<DoanLanCan> CacDoanLanCan(CauThangDinhVi t, LanCanDuong l)
        {
            var kq = new List<DoanLanCan>();
            var ve = t.Ve.Where(v => !v.Xoan && v.SoBac > 1).ToList();
            static bool Trong(List<Diem2> bien, Diem2 g, double du) => g.X > bien.Min(p => p.X) - du && g.X < bien.Max(p => p.X) + du && g.Y > bien.Min(p => p.Y) - du && g.Y < bien.Max(p => p.Y) + du;
            double zt = t.ZChan;
            var theoVe = new Dictionary<VeThangDinhVi, DoanLanCan>();
            for (int i = 0; i + 1 < l.Diem.Count; i++)
            {
                Diem2 a = l.Diem[i], b = l.Diem[i + 1], ab = b - a; double dai = ab.DoDai;
                if (dai < 1) continue;
                if (l.ChiTangTren) { kq.Add(new DoanLanCan(a, b, t.ZDinh, t.ZDinh, false, 0)); continue; }
                var d = ab.DonVi;
                // Cắt đoạn tại đầu và cuối các vế để phần dốc và phần nằm ngang không lẫn nhau.
                var moc = new List<double> { 0, dai };
                foreach (var v in ve.Where(v => Math.Abs(v.HuongLen.Nhan(d)) > 0.9))
                    foreach (var c in new[] { v.CoBac[0].A, v.CoBac[v.SoBac - 1].A }) { double s = (c - a).Nhan(d); if (s > 1 && s < dai - 1) moc.Add(s); }
                moc.Sort();
                for (int j = 0; j + 1 < moc.Count; j++)
                {
                    if (moc[j + 1] - moc[j] < 1) continue;
                    Diem2 p = a + d * moc[j], q = a + d * moc[j + 1], g = (p + q) * 0.5;
                    var trung = ve.Where(v => Math.Abs(v.HuongLen.Nhan(d)) > 0.9 && Trong(v.Bien, g, 1)).ToList();
                    foreach (var v in trung)
                    {
                        if (theoVe.ContainsKey(v)) continue;
                        // Vế chồng nhau dài ngắn khác nhau: mỗi vế lấy đúng chiều dài của nó.
                        Diem2 c0 = v.CoBac[0].A, dau = p + v.HuongLen * (c0 - p).Nhan(v.HuongLen), cuoi = p + v.HuongLen * (v.CoBac[v.SoBac - 1].A - p).Nhan(v.HuongLen);
                        theoVe[v] = new DoanLanCan(dau, cuoi, v.ZBac[0], v.Z1, true, 3 * (cuoi - dau).DoDai / (v.SoBac - 1));
                    }
                    if (trung.Count > 0) { zt = trung[0].HuongLen.Nhan(d) > 0 ? trung[0].Z1 : trung[0].ZBac[0]; continue; }
                    var cao = t.ChieuNghi.Where(c => Trong(c.Bien, g, 1)).Select(c => c.Z).Distinct().ToList();
                    if (cao.Count == 0) cao.Add(zt);
                    foreach (var z in cao) kq.Add(new DoanLanCan(p, q, z, z, false, 0));
                    zt = cao[0];
                }
            }
            for (int i = 0; i < ve.Count; i++)
            {
                if (!theoVe.TryGetValue(ve[i], out var x)) continue;
                kq.Add(x);
                // Nối hai vế liền nhau qua giếng thang ở chiếu nghỉ mà nét mặt bằng không đi qua.
                if (i + 1 < ve.Count && theoVe.TryGetValue(ve[i + 1], out var y) && (y.A - x.B).DoDai is > 20 and < 600
                    && !kq.Any(k => !k.TheoVe && Math.Abs(k.Za - x.Zb) < 1 && ((k.A + k.B) * 0.5 - (x.B + y.A) * 0.5).DoDai < 100))
                    kq.Add(new DoanLanCan(x.B, y.A, x.Zb, x.Zb, false, 0));
            }
            return kq;
        }

        /// <summary>Lan can theo hình chi tiết của tờ thang: trụ Ø38 có bản đế ở hai đầu và cách 3 bậc, tay vịn, thanh đứng (đáy cách mũi bậc 60)
        /// với thanh dưới, hoặc các thanh ngang song song dốc.</summary>
        private void LanCan(KhuonSk k, CauThangDinhVi t, LanCanDuong l, Func<Diem2, double, Diem3> L)
        {
            if (t.Loai == LoaiCauThang.Xoan) { _c.ChuaXuat.Add($"Lan can thang xoắn {t.Ma}."); return; }
            double cao = t.CaoLanCan > 0 ? t.CaoLanCan : 900, buoc = t.KhoangCachThanh > 20 ? t.KhoangCachThanh : 110, co = t.CoThanh > 0 ? t.CoThanh : 16;
            bool dung = t.KieuLanCan == KieuLanCan.ThanhDung;
            double caoTru = cao - 38, caoThanh = cao - 40 - 60, coTru = dung ? 38 : LanCanThanhNgang.CoTru;
            KhuonSk Tru(double caoTru) => _c.Lay($"TRULC|{coTru:0}|{caoTru:0.#}", () =>
            {
                var n = new KhuonSk { Ten = $"Trụ lan can D{coTru:0} cao {caoTru:0}" };
                n.Khoi.Add(Hop("Bản đế", VlLanCan, -52, -52, 0, 52, 52, 5));
                n.Khoi.Add(CanhSketchUp.Ong("Trụ", VlLanCan, new Diem3(0, 0, 5), new Diem3(0, 0, caoTru), coTru));
                return n;
            });
            KhuonSk Thanh() => _c.Lay($"THANHLC|{co:0.#}|{caoThanh:0.#}", () =>
            {
                var n = new KhuonSk { Ten = $"Thanh lan can {co:0}x{co:0} cao {caoThanh:0}" };
                n.Khoi.Add(Hop("Thanh", VlLanCan, -co / 2, -co / 2, 60, co / 2, co / 2, 60 + caoThanh));
                return n;
            });
            var daTru = new List<Diem3>();
            foreach (var x in CacDoanLanCan(t, l))
            {
                double dai = (x.B - x.A).DoDai;
                Diem3 P(double s, double dz) => L(x.A + (x.B - x.A) * (s / dai), x.Za + (x.Zb - x.Za) * (s / dai) + dz);
                k.Khoi.Add(dung ? CanhSketchUp.ThanhHop("Tay vịn", VlTayVin, P(0, cao - 20), P(dai, cao - 20), 60, 40) : CanhSketchUp.Ong("Tay vịn", VlLanCan, P(0, cao - 25), P(dai, cao - 25), LanCanThanhNgang.CoTayVin));
                if (dai < 60) continue;
                var viTri = new List<double> { 0 };
                double bac = x.B3 / 3; int soMat = x.TheoVe ? (int)Math.Round(dai / bac) : 0;
                bool ngangTheoVe = !dung && x.TheoVe;
                if (ngangTheoVe)
                {
                    // Trụ giữa ở giữa mặt bậc, như bản vẽ mẫu.
                    var ds = LanCanThanhNgang.ViTriTru(soMat, bac);
                    viTri.AddRange(ds.GetRange(1, ds.Count - 2));
                }
                else
                {
                    double cach = x.TheoVe ? x.B3 : dai / Math.Ceiling(dai / (dung ? 1200 : LanCanThanhNgang.BuocTruMax));
                    for (double s = cach; s < dai - cach / 2; s += cach) viTri.Add(s);
                }
                viTri.Add(dai);
                foreach (var s in viTri)
                {
                    // Đường mũi bậc ở giữa mặt bậc cao hơn mặt bậc nửa chiều cao bậc: hạ chân trụ xuống đúng mặt bậc.
                    double ha = ngangTheoVe && s > 0 && s < dai ? (x.Zb - x.Za) / soMat / 2 : 0;
                    var p = P(s, -ha);
                    if (daTru.Any(q => (q - p).DoDai < 80)) continue;
                    daTru.Add(p); k.Con.Add(new BanSaoSk { Khuon = Tru(caoTru + ha), Goc = p, Ten = "Trụ lan can" });
                }
                if (dung)
                {
                    k.Khoi.Add(CanhSketchUp.ThanhHop("Thanh dưới", VlLanCan, P(0, 100), P(dai, 100), 20, 20));
                    int n = (int)Math.Floor(dai / buoc);
                    for (int i = 1; i <= n; i++)
                        if (i * buoc < dai - 30 && !viTri.Any(s => Math.Abs(s - i * buoc) < 40)) k.Con.Add(new BanSaoSk { Khuon = Thanh(), Goc = P(i * buoc, 0), Ten = "Thanh lan can" });
                }
                else
                    foreach (var h in LanCanThanhNgang.CaoThanh(cao, buoc)) k.Khoi.Add(CanhSketchUp.Ong("Thanh ngang", VlLanCan, P(0, h), P(dai, h), co, 8));
            }
        }

        // ───────────────────────── vách ngăn, cửa buồng WC ─────────────────────────

        private const double CaoCompact = 1900, ChanCompact = 150, DayCompact = 12;

        private void BanLeTan()
        {
            foreach (var b in _m.KienTruc.BanLeTan)
            {
                double n = b.Dai / 2; const double S = BanLeTanDinhVi.Sau, Q = BanLeTanDinhVi.SauQuayCao, C = BanLeTanDinhVi.Cao, M = BanLeTanDinhVi.CaoMatLamViec;
                var k = _c.Lay($"BANLETAN|{b.Dai:0}", () =>
                {
                    var x = new KhuonSk { Ten = $"Bàn lễ tân dài {b.Dai:0}" };
                    x.Khoi.Add(Hop("Thân quầy", VlCuaGo, -n, S - Q + 30, 0, n, S - 20, C - 30));
                    x.Khoi.Add(Hop("Mặt quầy đá", VlDaTru, -n, S - Q, C - 30, n, S, C));
                    x.Khoi.Add(Hop("Mặt bàn làm việc", VlCuaGo, -n, 0, M - 30, n, S - Q + 30, M));
                    foreach (var x0 in new[] { -n, n - 30 }) x.Khoi.Add(Hop("Hông bàn", VlCuaGo, x0, 0, 0, x0 + 30, S - Q + 30, M - 30));
                    return x;
                });
                // Trục Y của khuôn hướng về phía khách.
                var y3 = new Diem3(b.Huong.X, b.Huong.Y, 0).DonVi;
                _c.Dat(k, "Nội thất", "Bàn lễ tân", new Diem3(b.Goc.X, b.Goc.Y, ZTang(b.Tang)), y3.Cheo(Diem3.TrucZ), y3);
            }
        }

        private void VachWc()
        {
            var kt = _m.KienTruc;
            foreach (var v in kt.VachVs)
            {
                double z = ZTang(v.Tang), dai = (v.Cuoi - v.Dau).DoDai;
                if (dai < 20) continue;
                double z0 = v.ChanTieu ? 400 : ChanCompact, cao = v.ChanTieu ? 900 : CaoCompact;
                var k = _c.Lay($"COMPACT|{dai:0}|{v.ChanTieu}", () =>
                {
                    var n = new KhuonSk { Ten = v.ChanTieu ? $"Vách chắn tiểu nam {dai:0}" : $"Vách compact WC dài {dai:0}" };
                    n.Khoi.Add(Hop("Tấm compact", VlCompact, 0, -DayCompact / 2, z0, dai, DayCompact / 2, z0 + cao));
                    if (!v.ChanTieu) foreach (var s in new[] { 80, dai - 80 }) if (dai > 300 || s == 80) n.Khoi.Add(CanhSketchUp.Ong("Chân inox", VlInox, new Diem3(s, 0, 0), new Diem3(s, 0, z0), 30));
                    return n;
                });
                var x = (v.Cuoi - v.Dau).DonVi; var x3 = new Diem3(x.X, x.Y, 0);
                _c.Dat(k, "Vách WC", $"Vách WC tầng {v.Tang}", new Diem3(v.Dau.X, v.Dau.Y, z), x3, Diem3.TrucZ.Cheo(x3));
            }
            foreach (var c in kt.CuaBuong)
            {
                var x3 = new Diem3(c.Doc.X, c.Doc.Y, 0).DonVi; var y3 = Diem3.TrucZ.Cheo(x3);
                // Bản lề ở gốc; khoá, tay nắm quay ra phía ngoài buồng.
                int trong = y3.X * c.MoVao.X + y3.Y * c.MoVao.Y > 0 ? 1 : -1;
                var k = _c.Lay($"CUABUONG|{c.Rong:0}|{trong}", () =>
                {
                    var n = new KhuonSk { Ten = $"Cửa buồng WC {c.Rong:0}x{CaoCompact - 50:0}" };
                    n.Khoi.Add(Hop("Cánh compact", VlCuaBuong, 4, -DayCompact / 2, ChanCompact, c.Rong - 4, DayCompact / 2, ChanCompact + CaoCompact - 50));
                    foreach (var z in new[] { ChanCompact + 200, ChanCompact + CaoCompact - 300 }) n.Khoi.Add(Hop("Bản lề", VlInox, 0, trong * 6, z, 40, trong * 14, z + 60));
                    n.Khoi.Add(Hop("Khoá", VlInox, c.Rong - 70, -trong * 6, 1000, c.Rong - 30, -trong * 24, 1060));
                    return n;
                });
                _c.Dat(k, "Vách WC", $"Cửa buồng WC tầng {c.Tang}", new Diem3(c.BanLe.X, c.BanLe.Y, ZTang(c.Tang)), x3, y3);
            }
        }
    }
}
