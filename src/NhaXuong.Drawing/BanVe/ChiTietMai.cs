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
    /// <summary>
    /// Chi tiết bao che mái theo tờ mẫu A01 "CHI TIẾT": mặt cắt máng thoát nước mái (máng tôn, thanh đỡ, thép đỡ, cổ ống, ống thoát),
    /// tiết diện máng (có kích thước), nẹp đầu hồi, tiếp giáp tường gạch – tôn (tôn ngắt nước). Kích thước máng, ống, độ dốc, cao độ lấy theo mô hình.
    /// Mỗi chi tiết một khung nhìn, hệ toạ độ cục bộ (mm thật), ghi chú dẫn ra một cột bên phải.
    /// </summary>
    public sealed class ChiTietMai
    {
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;

        public ChiTietMai(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null)
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang { KhungNhin = true };
        }

        private MoHinhMai Mai => _m.KienTruc.Mai;
        private static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        private static string CaoDo(double z) => (z / 1000).ToString("+0.000;-0.000;±0.000", CultureInfo.InvariantCulture);

        public List<ToBanVe> TaoTatCa()
        {
            var ds = new List<ToBanVe>();
            var mx = Mai.MangXoi.Where(m => !m.Giua).OrderBy(m => m.Y).FirstOrDefault();
            if (mx != null)
            {
                ds.Add(MatCatMang(mx));
                ds.Add(TietDienMang(mx));
            }
            ds.Add(NepDauHoi());
            var tuong = _m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.CaoXay > 0).OrderBy(w => w.CaoXay).FirstOrDefault();
            if (tuong != null) ds.Add(TiepGiapTuongTon(tuong));
            return ds;
        }

        /// <summary>Tấm bao che phía trên tường bao: tên ghi trên chi tiết và chiều dày vẽ (tôn vẽ theo chiều cao sóng).</summary>
        private (string Ten, double Day, bool Panel) Tam(TuongDinhVi? w = null)
        {
            w ??= _m.KienTruc.Tuong.Where(x => x.Loai == LoaiTuong.BaoChe && x.LoaiTam != LoaiTamBaoChe.Khong).GroupBy(x => (x.LoaiTam, x.DayTam)).OrderByDescending(g => g.Count()).FirstOrDefault()?.First();
            bool panel = w != null && w.LoaiTam is not (LoaiTamBaoChe.Ton1Lop or LoaiTamBaoChe.Khong);
            return panel ? ($"{MatBangKienTruc.TenTam(w!.LoaiTam).ToUpperInvariant()} DÀY {So(w.DayTam)} MM", w.DayTam, true) : ("TÔN TƯỜNG", 15, false);
        }

        // ───────────────────────────── khung vẽ chung ─────────────────────────────

        private sealed class Hinh
        {
            public string Ten = "";
            public int S;
            public readonly List<ThucThe> Tt = new();
            public readonly List<(string Nd, Diem2 Dich)> GhiChu = new();
            public readonly List<KichThuocThang> Kt = new();
            public readonly List<(Diem2 P, string Nhan)> Cd = new();
        }

        private const string LCat = "KT-MC-CAT", LThay = "KT-MC-THAY", LManh = "KT-MC-MANH", LKhuat = "KT-CUA-KHUAT", LGc = "KT-GHICHU", LCt = "KT-CHITIET";

        private static Diem D(Diem2 p) => new(p.X, p.Y);
        private static void Pl(Hinh h, string lop, bool kin, params double[] xy)
        {
            var ds = new List<Diem>();
            for (int i = 0; i + 1 < xy.Length; i += 2) ds.Add(new Diem(xy[i], xy[i + 1]));
            h.Tt.Add(new DaTuyen(lop, ds, kin));
        }
        private static void Ln(Hinh h, string lop, double x1, double y1, double x2, double y2) => h.Tt.Add(new DuongThang(lop, new Diem(x1, y1), new Diem(x2, y2)));
        private static void Hcn(Hinh h, string lop, double x0, double y0, double x1, double y1) => Pl(h, lop, true, x0, y0, x1, y0, x1, y1, x0, y1);
        /// <summary>Đường ngắt (zig-zag) từ a đến b.</summary>
        private static void Ngat(Hinh h, double x1, double y1, double x2, double y2, double s)
        {
            double mx = (x1 + x2) / 2, my = (y1 + y2) / 2, dx = x2 - x1, dy = y2 - y1, l = Math.Sqrt(dx * dx + dy * dy);
            double ux = dx / l, uy = dy / l, nx = -uy, ny = ux, a = 1.5 * s;
            Pl(h, LManh, false, x1 - ux * a, y1 - uy * a, mx - ux * a, my - uy * a, mx - ux * a * 0.3 + nx * a, my - uy * a * 0.3 + ny * a,
                mx + ux * a * 0.3 - nx * a, my + uy * a * 0.3 - ny * a, mx + ux * a, my + uy * a, x2 + ux * a, y2 + uy * a);
        }
        /// <summary>Thép C (xà gồ) tiết diện: rộng b, cao hh, miệng quay về phía `mieng` (+1 phải, -1 trái).</summary>
        private static void ThepC(Hinh h, double x, double y, double b, double hh, int mieng)
        {
            double t = 3, l = 20;
            double xb = mieng > 0 ? x : x + b, xo = mieng > 0 ? x + b : x;
            Pl(h, LCat, false, xo, y + l, xo, y, xb, y, xb, y + hh, xo, y + hh, xo, y + hh - l);
            Pl(h, LCat, false, xo - mieng * t, y + l, xo - mieng * t, y + t, xb + mieng * t, y + t, xb + mieng * t, y + hh - t, xo - mieng * t, y + hh - t, xo - mieng * t, y + hh - l);
        }

        /// <summary>Thép Z (xà gồ mái): bụng tại x, cánh dưới quay phải, cánh trên quay trái.</summary>
        private static void ThepZ(Hinh h, double x, double y, double b, double hh)
        {
            const double t = 3, l = 20;
            Pl(h, LCat, true, x + t, y + t, x + b - t, y + t, x + b - t, y + l, x + b, y + l, x + b, y, x, y,
                x, y + hh - t, x - b + 2 * t, y + hh - t, x - b + 2 * t, y + hh - l, x - b + t, y + hh - l, x - b + t, y + hh, x + t, y + hh);
        }

        private ToBanVe Dong(Hinh h)
        {
            double s = h.S;
            // Phạm vi hình (mm thật).
            var diem = h.Tt.SelectMany(DiemCua).Concat(h.Kt.SelectMany(k => new[] { k.Diem1, k.Diem2, k.DiemDuongKichThuoc })).ToList();
            double x0 = diem.Min(p => p.X), x1 = diem.Max(p => p.X), y0 = diem.Min(p => p.Y), y1 = diem.Max(p => p.Y);
            double co = _c.Co(2.0), dong = co * DoDacChu.BuocDong;
            var dongs = h.GhiChu.OrderBy(g => g.Dich.Y).Select(g => (g, L: ToGiay.NgatGon(g.Nd, 25 * co, co))).ToList();
            double rongGc = dongs.Count == 0 ? 0 : dongs.Max(d => d.L.Max(t => DoDacChu.ChieuRong(t, co))) + 2;
            double leTrai = h.Cd.Count > 0 ? 36 : 4;                           // mốc cao độ ghi bên trái hình
            double xCot = leTrai + (x1 - x0) / s + 18;                         // cột ghi chú, mm giấy tính từ mép trái khung
            double leD = 22, leT = 8, cdW = 0;
            double rongHinh = (x1 - x0) / s, caoHinh = (y1 - y0) / s;
            double hGc = dongs.Sum(d => d.L.Count * dong + 1.5);
            double rong = xCot + rongGc + cdW + 4, cao = Math.Max(caoHinh, hGc) + leD + leT;
            var to = new ToBanVe { Ten = h.Ten, KhoGiay = _tc.KhoGiay, TyLe = h.S, RongGiay = rong, CaoGiay = cao, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(x0 - leTrai * s, y0 - leD * s) };
            foreach (var t in h.Tt) to.Them(t);
            foreach (var k in h.Kt) to.Them(k);
            Diem G(double px, double py) => to.TuGiay(px, py);
            // Ghi chú: xếp từ dưới lên theo cao độ đích, đường dẫn gãy một lần rồi kéo ngang dưới chữ.
            double yDuoi = leD, yTren = leD + Math.Max(caoHinh, hGc);
            var tam = new List<double>();
            for (int i = 0; i < dongs.Count; i++)
            {
                double c = dongs[i].L.Count * dong + 1.5;
                double muon = (dongs[i].g.Dich.Y - to.GocGiay.Y) / s;
                double t = i == 0 ? Math.Max(muon, yDuoi + c / 2) : Math.Max(muon, tam[i - 1] + (dongs[i - 1].L.Count * dong + 1.5) / 2 + c / 2);
                tam.Add(t);
            }
            if (tam.Count > 0)
            {
                double tran = tam[tam.Count - 1] + (dongs[dongs.Count - 1].L.Count * dong + 1.5) / 2 - yTren;
                if (tran > 0) for (int i = tam.Count - 1; i >= 0; i--)
                {
                    tam[i] -= tran;
                    if (i > 0) { double can = (dongs[i].L.Count * dong + 1.5) / 2 + (dongs[i - 1].L.Count * dong + 1.5) / 2; tran = Math.Max(0, tam[i - 1] - (tam[i] - can)); if (tran <= 0) break; }
                }
            }
            for (int i = 0; i < dongs.Count; i++)
            {
                var (g, l) = dongs[i];
                double yc = tam[i], yDong = yc + (l.Count - 1) * dong / 2 + co * 0.3;
                for (int k = 0; k < l.Count; k++)
                    to.Them(new Chu { Lop = LGc, NoiDung = l[k], ViTri = G(xCot, yDong - k * dong), ChieuCao = co * s, CanLe = CanLe.TraiDuoi });
                double yGach = yDong - (l.Count - 1) * dong - 0.35 * co - 0.4;
                double wChu = l.Max(t => DoDacChu.ChieuRong(t, co));
                to.Them(new DuongThang(LGc, G(xCot - 4, yGach), G(xCot + wChu, yGach)));
                to.Them(new DuongThang(LGc, G(xCot - 4, yGach), D(g.Dich)));
                to.Them(new DuongTron(LGc, D(g.Dich), 0.35 * s));
            }
            // Mốc cao độ: tam giác + chữ phía bên trái hình.
            foreach (var (p, nhan) in h.Cd)
            {
                double xm = x0 - 33 * s;
                to.Them(new DuongThang(LManh, D(p), new Diem(xm, p.Y)));
                double a = 1.5 * s;
                to.Them(new DaTuyen(LManh, new[] { new Diem(xm + a, p.Y), new Diem(xm, p.Y + a), new Diem(xm + 2 * a, p.Y + a) }, true));
                to.Them(new ToMau(LManh, new[] { new Diem(xm + a, p.Y), new Diem(xm, p.Y + a), new Diem(xm + 2 * a, p.Y + a) }, MauToMau.Dac));
                to.Them(new Chu { Lop = LCt, NoiDung = nhan, ViTri = new Diem(xm + 2.5 * a, p.Y + 0.4 * s), ChieuCao = _c.Co(2.0) * s, CanLe = CanLe.TraiDuoi });
            }
            // Tên hình (đậm, gạch chân) + tỷ lệ.
            var g2 = new ToGiay(to, _c);
            double cot = _c.CoChu.TenBanVe * 0.8, xm2 = leTrai + rongHinh / 2, yt = leD - 4;
            g2.TenHinh(h.Ten, "TỶ LỆ 1:" + to.TyLeIn, xm2, yt, cot, _c.CoChu.TyLe, MatBangCoSo.NhomTieuDeHinh);
            to.ViTriTieuDe = new Diem(xm2, yt);
            PhamViNoiDung.ThuGon(to);
            return to;
        }

        private static IEnumerable<Diem> DiemCua(ThucThe t) => t switch
        {
            DuongThang d => new[] { d.Dau, d.Cuoi },
            DaTuyen p => p.Dinh,
            DuongTron c => new[] { new Diem(c.Tam.X - c.BanKinh, c.Tam.Y - c.BanKinh), new Diem(c.Tam.X + c.BanKinh, c.Tam.Y + c.BanKinh) },
            ToMau m => m.Bien,
            _ => Array.Empty<Diem>(),
        };

        // ───────────────────────────── máng xối ─────────────────────────────

        /// <summary>Đường máng tôn (mẫu A01 330 × 345, co theo bề rộng W và chiều sâu H của mô hình). Gốc: đáy trong, mặt ngoài cột.</summary>
        private static double[] DuongMang(double W, double H)
        {
            double kx = W / 330, ky = H / 345;
            return new[] { -321 * kx, 376 * ky, -381 * kx, 370 * ky, -381 * kx, 210 * ky, -330 * kx, 190 * ky, -330 * kx, 0, 0, 0, 0, 345 * ky, -59 * kx, 339 * ky };
        }

        private ToBanVe MatCatMang(MangXoiDinhVi mx)
        {
            var h = new Hinh { Ten = "CHI TIẾT MÁNG NƯỚC – MẶT CẮT", S = _c.Quy(10) };
            double W = mx.Rong, H = mx.Sau, kx = W / 330, ky = H / 345, i = Mai.DoDoc / 100;
            var ong = mx.Ong.FirstOrDefault();
            double dOng = ong?.DuongKinh ?? 110;
            Pl(h, LCat, false, DuongMang(W, H));
            // Cột (mặt ngoài tại x = 0) và tôn tường bên ngoài.
            double yDayCot = -700, yDinhCot = 155 * ky;
            Pl(h, LThay, false, 0, yDayCot, 0, yDinhCot, 220, yDinhCot, 220, yDayCot);
            var tam = Tam();
            double xTam = tam.Panel ? -24 - tam.Day : -30;
            Ngat(h, Math.Min(-40, xTam - 10), yDayCot, 260, yDayCot, h.S);
            Ln(h, LCat, xTam, -20, xTam, yDayCot); Ln(h, LCat, -24, -20, -24, yDayCot);
            // Vì kèo: cánh trên dốc i vào trong, cao đầu kèo 450, đầu kèo có mặt bích.
            double xKeo = 1150, hKeo = 450;
            double Yk(double x) => yDinhCot + i * (x - 220);
            Pl(h, LThay, false, 220, Yk(220), xKeo, Yk(xKeo)); Pl(h, LThay, false, 220, Yk(220) - hKeo, xKeo, Yk(xKeo) - hKeo * 0.8);
            Hcn(h, LThay, 220, Yk(220) - hKeo - 40, 240, Yk(220) + 10);
            for (int k = 0; k < 3; k++) h.Tt.Add(new DuongTron(LThay, new Diem(230, Yk(220) - 60 - k * 130), 8));
            Ngat(h, xKeo, Yk(xKeo) + 40, xKeo, Yk(xKeo) - hKeo * 0.8 - 40, h.S);
            // Xà gồ đầu mái trên đỉnh cột (C, miệng quay vào trong).
            double yT0 = 342 * ky; // mặt dưới tôn mái tại x = -84
            double Yt(double x) => yT0 + i * (x + 84 * kx);
            ThepC(h, 20, yDinhCot + 5, 60, Math.Max(80, Yt(50) - yDinhCot - 5), 1);
            // Xà gồ trong nhà trên kèo.
            ThepZ(h, 900, Yk(900), 60, Yt(900) - Yk(900));
            // Tôn mái: thò vào lòng máng 84, dốc i vào trong.
            double xT0 = -84 * kx;
            Pl(h, LCat, false, xT0, Yt(xT0), xKeo + 150, Yt(xKeo + 150));
            Pl(h, LManh, false, xT0, Yt(xT0) + 28, xKeo + 150, Yt(xKeo + 150) + 28);
            Ln(h, LManh, xT0, Yt(xT0), xT0, Yt(xT0) + 28);
            // Thanh đỡ máng dẹt dày 30, vắt qua miệng máng, bắt vít vào xà gồ.
            Pl(h, LThay, true, -368 * kx, 333 * ky, 124, Math.Max(358 * ky, Yt(124)), 124, Math.Max(358 * ky, Yt(124)) - 6, -368 * kx, 333 * ky - 6);
            // Thép đỡ máng L50×2 dưới đáy.
            Pl(h, LThay, false, -381 * kx - 20, -6, 0, -6); Ln(h, LThay, -381 * kx - 20, -6, -381 * kx - 20, 44);
            // Cổ ống + ống thoát (nét khuất).
            double xc = -147 * kx, rc = Math.Max(dOng / 2 + 20, 97 * kx);
            Hcn(h, LCat, xc - rc, -14, xc + rc, 0);
            Ln(h, LCat, xc - dOng / 2 - 6, -14, xc - dOng / 2 - 6, -140); Ln(h, LCat, xc + dOng / 2 + 6, -14, xc + dOng / 2 + 6, -140);
            Ln(h, LKhuat, xc - dOng / 2, -14, xc - dOng / 2, yDayCot); Ln(h, LKhuat, xc + dOng / 2, -14, xc + dOng / 2, yDayCot);
            // Vít.
            foreach (var (x, y) in new[] { (-343 * kx, 383 * ky), (-38 * kx, 379 * ky), (54.0, Yt(54) + 20) }) h.Tt.Add(new DuongTron(LThay, new Diem(x, y), 8));

            string vl = string.IsNullOrWhiteSpace(mx.VatLieu) ? "Máng nước tôn dày 0,45 mm" : mx.VatLieu;
            h.GhiChu.Add(("VÍT LIÊN KẾT THANH ĐỠ MÁNG VÀO XÀ GỒ", new(54, Yt(54) + 20)));
            h.GhiChu.Add(("VÍT LIÊN KẾT MÁNG TÔN", new(-343 * kx, 383 * ky)));
            h.GhiChu.Add(("THANH ĐỠ MÁNG KHOẢNG CÁCH 1200 MM", new(-183 * kx, 340 * ky)));
            h.GhiChu.Add(("XÀ GỒ THÉP", new(50, (yDinhCot + Yt(50)) / 2)));
            h.GhiChu.Add(($"MÁI TÔN, i = {So(Mai.DoDoc)}%", new(1000, Yt(1000) + 14)));
            h.GhiChu.Add(("THÉP ĐỠ MÁNG L50×2 @1200; " + vl.ToUpperInvariant() + $", RỘNG {W:0}, SÂU {H:0}, DỐC {So(mx.DoDoc)}% VỀ ỐNG", new(-278 * kx, -6)));
            h.GhiChu.Add(($"ỐNG THOÁT NƯỚC MÁI {(ong?.VatLieu ?? "PVC").ToUpperInvariant()} D{dOng:0}", new(xc + dOng / 2, -400)));
            h.GhiChu.Add((tam.Ten, new((xTam - 24) / 2, -480)));
            h.GhiChu.Add((Mai.KetCau.LaThep ? "CỘT THÉP" : "CỘT BTCT", new(110, -560)));
            h.GhiChu.Add(("VÌ KÈO THÉP", new(1000, Yk(1000) - hKeo * 0.85)));
            h.Cd.Add((new Diem2(0, H), CaoDo(mx.CaoDoMieng) + " (MIỆNG MÁNG)"));
            h.Cd.Add((new Diem2(0, 0), CaoDo(mx.CaoDoMieng - H) + " (ĐÁY MÁNG)"));
            return Dong(h);
        }

        private ToBanVe TietDienMang(MangXoiDinhVi mx)
        {
            var h = new Hinh { Ten = "CHI TIẾT MÁNG NƯỚC – TIẾT DIỆN", S = _c.Quy(5) };
            double W = mx.Rong, H = mx.Sau, kx = W / 330, ky = H / 345;
            var p = DuongMang(W, H);
            Pl(h, LCat, false, p);
            string kieu = _c.KichThuoc.Ten;
            double lech = (_c.KichThuoc.KhoangCachChu + _c.CoChu.KichThuoc / 2) * h.S;
            void Kt(double ax, double ay, double bx, double by, bool ngang, double viTri)
            {
                var k = new KichThuocThang { Lop = "KT-KICHTHUOC", KieuKichThuoc = kieu, Goc = ngang ? 0 : 90, Diem1 = new Diem(ax, ay), Diem2 = new Diem(bx, by) };
                if (ngang) { k.DiemDuongKichThuoc = new Diem((ax + bx) / 2, viTri); k.ViTriChu = new Diem((ax + bx) / 2, viTri + lech); }
                else { k.DiemDuongKichThuoc = new Diem(viTri, (ay + by) / 2); k.ViTriChu = new Diem(viTri - lech, (ay + by) / 2); }
                if (Math.Abs(ngang ? bx - ax : by - ay) < DoDacChu.ChieuRong(k.ChuHienThi, _c.CoChu.KichThuoc) * h.S + h.S)
                    k.ViTriChu = ngang ? new Diem(Math.Max(ax, bx) + DoDacChu.ChieuRong(k.ChuHienThi, _c.CoChu.KichThuoc) * h.S, viTri + lech)
                                       : new Diem(viTri - lech, Math.Max(ay, by) + DoDacChu.ChieuRong(k.ChuHienThi, _c.CoChu.KichThuoc) * h.S);
                h.Kt.Add(k);
            }
            Kt(-330 * kx, 0, 0, 0, true, -9 * h.S);
            Kt(-381 * kx, 210 * ky, -330 * kx, 190 * ky, true, -4 * h.S);
            Kt(-381 * kx, 370 * ky, -321 * kx, 376 * ky, true, 376 * ky + 6 * h.S);
            Kt(-59 * kx, 339 * ky, 0, 345 * ky, true, 345 * ky + 10 * h.S);
            Kt(0, 0, 0, 345 * ky, false, 9 * h.S);
            Kt(-381 * kx, 0, -381 * kx, 370 * ky, false, -381 * kx - 16 * h.S);
            Kt(-381 * kx, 0, -381 * kx, 190 * ky, false, -381 * kx - 8 * h.S);
            string vl = string.IsNullOrWhiteSpace(mx.VatLieu) ? "Máng nước tôn dày 0,45 mm" : mx.VatLieu;
            h.GhiChu.Add((vl.ToUpperInvariant(), new(-200 * kx, 0)));
            return Dong(h);
        }

        // ───────────────────────────── nẹp đầu hồi ─────────────────────────────

        private ToBanVe NepDauHoi()
        {
            var h = new Hinh { Ten = "CHI TIẾT NẸP ĐẦU HỒI", S = _c.Quy(5) };
            // Nẹp diềm (mẫu A01): ôm đỉnh tường, 3 bậc trang trí ra ngoài 87, phủ lên tôn mái 45 rồi gập xuống.
            Pl(h, LCat, false, 0, 0, -16, 0, -16, 16, 0, 16, 0, 106, -33, 106, -33, 169, -56, 183, -56, 243, -87, 261, -87, 325, 142, 325, 142, 272, 187, 272, 187, 270, 177, 270);
            // Tôn mái (mặt dưới y = 268, sóng cao 28 bước 102).
            Pl(h, LCat, false, 120, 268, 760, 268);
            var song = new List<double>();
            for (double x = 130; x <= 760; x += 102) song.AddRange(new[] { x, 268.0, x + 20, 296.0, x + 50, 296.0, x + 70, 268.0 });
            Pl(h, LManh, false, song.ToArray());
            // Thép hộp 50×50, ke góc, vít.
            Hcn(h, LCat, 28, 3, 78, 53); Hcn(h, LManh, 31, 6, 75, 50);
            Pl(h, LThay, true, 78, 3, 110, 3, 78, 53);
            h.Tt.Add(new DuongTron(LThay, new Diem(10, 30), 5));
            // Xà gồ mái (C) dưới tôn mái.
            ThepC(h, 580, 118, 60, 150, -1);
            // Dầm thép I 200×300 trên cột BTCT.
            Pl(h, LThay, true, 245, 53, 445, 53, 445, 43, 349, 43, 349, -237, 445, -237, 445, -247, 245, -247, 245, -237, 341, -237, 341, 43, 245, 43);
            Pl(h, LThay, false, 245, -247, 245, -560); Pl(h, LThay, false, 445, -247, 445, -560);
            h.Tt.Add(new ToMau("KT-MC-HATCH", new[] { new Diem(245, -247), new Diem(445, -247), new Diem(445, -560), new Diem(245, -560) }, MauToMau.GachCheo) { TyLeMau = 1.2 * h.S });
            Ngat(h, 225, -560, 465, -560, h.S);
            // Tôn tường và xà gồ tường.
            var tam = Tam();
            Ln(h, LCat, 0, 0, 0, -600); Ln(h, tam.Panel ? LCat : LManh, tam.Day, 0, tam.Day, -600);
            ThepC(h, tam.Day + 15, -520, 60, 120, 1);
            Ngat(h, -30, -600, 100, -600, h.S);
            h.GhiChu.Add(("NẸP ĐẦU HỒI TÔN DÀY 0,45 MM", new(-14, 317)));
            h.GhiChu.Add(("TÔN MÁI", new(660, 296)));
            h.GhiChu.Add(("XÀ GỒ MÁI", new(610, 190)));
            h.GhiChu.Add(("THÉP HỘP 50×50", new(57, 28)));
            h.GhiChu.Add(("VÍT", new(10, 30)));
            h.GhiChu.Add(("KE GÓC", new(92, 20)));
            h.GhiChu.Add((tam.Ten, new(tam.Day / 2, -190)));
            h.GhiChu.Add(("DẦM THÉP", new(395, -100)));
            h.GhiChu.Add((Mai.KetCau.LaThep ? "CỘT THÉP" : "CỘT BTCT", new(352, -420)));
            h.GhiChu.Add(("XÀ GỒ TƯỜNG", new(tam.Day + 45, -460)));
            return Dong(h);
        }

        // ───────────────────────────── chân tường tôn ─────────────────────────────

        private ToBanVe TiepGiapTuongTon(TuongDinhVi w)
        {
            double caoXay = w.CaoXay, D = w.Day;
            var tam = Tam(w);
            var h = new Hinh { Ten = tam.Panel ? "CHI TIẾT TIẾP GIÁP TƯỜNG GẠCH VÀ PANEL" : "CHI TIẾT TIẾP GIÁP TƯỜNG GẠCH VÀ TÔN", S = _c.Quy(5) };
            // Tường gạch dày D (đỉnh tường y = 0, mặt ngoài x = 0).
            Pl(h, LCat, false, -D, -450, -D, 0, 0, 0, 0, -450);
            h.Tt.Add(new ToMau("KT-MC-HATCH", new[] { new Diem(-D, -450), new Diem(-D, 0), new Diem(0, 0), new Diem(0, -450) }, MauToMau.GachCheo) { TyLeMau = 1.0 * h.S });
            Ngat(h, -D - 20, -450, 20, -450, h.S);
            // Tôn ngắt nước: lên 202 sau tôn tường, phủ đỉnh tường, ra ngoài 27, gập xuống 60.
            Pl(h, LCat, false, -tam.Day - 5, 204, -tam.Day - 5, 2, 27, 2, 27, -58, 20, -58);
            // Tôn tường: chân tôn cách đỉnh tường 7, chạy lên.
            Ln(h, LCat, 0, 7, 0, 650); Ln(h, tam.Panel ? LCat : LManh, -tam.Day, 7, -tam.Day, 650);
            if (tam.Panel) Ln(h, LCat, 0, 7, -tam.Day, 7);
            Ngat(h, -tam.Day - 25, 650, 20, 650, h.S);
            // Xà gồ tường (C) trên đỉnh tường.
            double xXg = -tam.Day - 25;
            ThepC(h, xXg - 100, 100, 100, 75, 1);
            h.Tt.Add(new DuongTron(LThay, new Diem(xXg + 10, 140), 5));
            var k = new KichThuocThang { Lop = "KT-KICHTHUOC", KieuKichThuoc = _c.KichThuoc.Ten, Goc = 0, Diem1 = new Diem(-D, -300), Diem2 = new Diem(0, -300), DiemDuongKichThuoc = new Diem(-D / 2, -340) };
            k.ViTriChu = new Diem(-D / 2, -340 + (_c.KichThuoc.KhoangCachChu + _c.CoChu.KichThuoc / 2) * h.S);
            h.Kt.Add(k);
            h.GhiChu.Add((tam.Ten, new(-tam.Day / 2, 450)));
            h.GhiChu.Add(("VÍT TỰ KHOAN", new(xXg + 10, 140)));
            h.GhiChu.Add(("XÀ GỒ THÉP", new(xXg - 50, 175)));
            h.GhiChu.Add(("TÔN NGẮT NƯỚC DÀY 0,45 MM", new(27, -28)));
            h.GhiChu.Add(($"TƯỜNG GẠCH DÀY {D:0}", new(-D * 0.6, -200)));
            h.Cd.Add((new Diem2(0, 0), CaoDo(caoXay) + " (ĐỈNH TƯỜNG XÂY)"));
            return Dong(h);
        }
    }
}
