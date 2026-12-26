using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Drawing.BoCuc;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Bộ vẽ liên kết bu lông dùng chung cho mọi tờ thể hiện khung thép (sơ đồ khung ngang, mặt đứng triển khai, khung đầu hồi):
    /// bản bích cột – kèo, đỉnh nóc, mối nối kèo, dầm sàn – cột, xà gồ – bản mã, sườn cột / sườn bụng, ký hiệu hàn.
    /// Số hàng bu lông lấy từ <see cref="HinhHocKhungKc"/> nên mọi tờ cùng một số bu lông.</summary>
    public abstract partial class ToNhieuHinhKc
    {
        private HinhHocKhungKc? _hhk0;
        protected HinhHocKhungKc HHK => _hhk0 ??= new HinhHocKhungKc(_m);

        /// <summary>Sườn tam giác PL10 đỡ đoạn bản bích kéo dài: mặt bản bích tại u, đáy bản bích vB; cạnh trên bám mặt ngoài cánh dưới
        /// zCanh(u') về phía g, dài 1,5 lần chiều cao sườn.</summary>
        protected void SuonBanBich(double u, double vB, int g, Func<double, double> zCanh)
        {
            double vF = zCanh(u), hS = Math.Abs(vF - vB) - 15, w = 1.5 * hS;
            Da("KC-BANMA", new[] { (u, vF), (u + g * w, zCanh(u + g * w)), (u, vF - Math.Sign(vF - vB) * hS) });
        }

        /// <summary>Bu lông nhìn chính diện (đầu bu lông): chấm đặc đường kính d (tối thiểu 0,35 mm giấy).</summary>
        protected void BuLongMat(double u, double v, double d) => Cham("KC-BULONG", u, v, d / 2 + 2);

        /// <summary>Đa giác bản mã giằng: hình thang từ mặt cột uMat tới tEnd dọc trục thanh, rộng ±w hai bên trục, loe 30 tại mặt cột.</summary>
        protected static List<(double U, double V)> BanMaGiang(double u, double v, double du, double dv, double uMat, double tEnd, double w)
        {
            double nu = -dv, nv = du;
            (double U, double V) Q(double t, double n) => (u + du * t + nu * n, v + dv * t + nv * n);
            double tMat = Math.Abs(du) > 1e-6 ? (uMat - u) / du : 0;
            double vA = Q(tMat, -w).V, vB = Q(tMat, w).V, g = Math.Sign(vB - vA);
            return new List<(double U, double V)> { (uMat, vA - g * 30), Q(tEnd, -w), Q(tEnd, w), (uMat, vB + g * 30) };
        }

        /// <summary>Bản mã đầu thanh giằng tại mặt cột uMat: thanh từ (u, v) hướng tới (uK, vK). Thép góc: bản mã PL10 + md bu lông M16
        /// dọc trục thanh (bước 70); thanh tròn: bản mã + đai ốc kép. Trả về số bu lông đã vẽ.</summary>
        protected int VeBanMaGiang(double u, double v, double uK, double vK, double uMat, TietDienKc td)
        {
            double L = Math.Sqrt((uK - u) * (uK - u) + (vK - v) * (vK - v));
            if (L < 1) return 0;
            double du = (uK - u) / L, dv = (vK - v) / L, nu = -dv, nv = du;
            double tMat = Math.Abs(du) > 1e-6 ? (uMat - u) / du : 0;
            var (md, _) = HinhHocKhungKc.BuLongGiang(td);
            int nb = Math.Max(md, 1);
            double t0 = tMat + 60, tEnd = t0 + (nb - 1) * 70 + 50;
            (double, double) Q(double t, double n) => (u + du * t + nu * n, v + dv * t + nv * n);
            var bm = BanMaGiang(u, v, du, dv, uMat, tEnd, 90);
            Da("KC-BANMA", bm);
            if (md == 0)
            {
                Da("KC-BULONG", new[] { Q(t0, -18), Q(t0 + 24, -18), Q(t0 + 24, 18), Q(t0, 18) });
                return 0;
            }
            for (int i = 0; i < md; i++) { var (a, b) = Q(t0 + i * 70, 0); BuLongMat(a, b, HinhHocKhungKc.DBuLongGiang); }
            return md;
        }

        /// <summary>Bản đế, bu lông neo của cột tại vị trí (x, y); null với cột BTCT.</summary>
        protected ChanCotKc? ChanCotTai(double x, double y, bool hoi = false) =>
            KC.Cot.Where(c => c.ChanCot != null && (c.Cot.Loai == LoaiCot.Hoi) == hoi).OrderBy(c => Math.Abs(c.Cot.Y - y)).ThenBy(c => Math.Abs(c.Cot.X - x)).FirstOrDefault(c => Math.Abs(c.Cot.Y - y) < 50)?.ChanCot;

        /// <summary>Cao độ chân thân cột: mặt trên bản đế (cột thép) hoặc mặt cổ móng.</summary>
        protected double ZThanCot(ChanCotKc? cc) => KC.ZMatMong + (cc == null ? 0 : HinhChanCot.CaoBanDe(cc));

        /// <summary>Chân cột thép nhìn đứng tại tim cột u trên mặt cổ móng; hình từ 1:75 trở xuống vẽ gọn.</summary>
        protected void VeChanCot(double u, ChanCotKc cc, TietDienKc td, bool theoB, bool? gon = null)
        {
            foreach (var n in HinhChanCot.Ve(cc, td, theoB, gon ?? _h.TyLe >= 75))
            {
                string lop = n.Phan switch { HinhChanCot.Phan.BuLong => "KC-BULONG", HinhChanCot.Phan.Khuat => "KC-MONG-KHUAT", HinhChanCot.Phan.Tim => "KT-TRUC", _ => "KC-BANMA" };
                Da(lop, n.Diem.Select(p => (u + p.U, KC.ZMatMong + p.V)), n.Kin);
            }
        }

        protected void SuonCot(HinhHocKhungKc.CotVe c, double v)
        {
            ChuNhat("KC-BANMA", c.Trai + c.Td.Tf, v - 6, c.Phai - c.Td.Tf, v + 6);
        }

        /// <summary>Bu lông nhìn cạnh: thân dài l theo phương (cu, cv), tâm tại (u, v), đai ốc + long đen hai đầu, đường tim.</summary>
        protected void VeBuLongCanh(double u, double v, double cu, double cv, double kep, double d)
        {
            double nu = -cv, nv = cu;
            (double, double) P(double a, double b) => (u + cu * a + nu * b, v + cv * a + nv * b);
            double l = kep / 2;
            Da("KC-BULONG", new[] { P(-l - 0.8 * d, -d / 2), P(l + 0.8 * d + 0.4 * d, -d / 2), P(l + 0.8 * d + 0.4 * d, d / 2), P(-l - 0.8 * d, d / 2) });
            foreach (int g in new[] { -1, 1 })
            {
                double a0 = g * l, a1 = g * (l + 0.8 * d);
                Da("KC-BULONG", new[] { P(a0, -0.95 * d), P(a1, -0.95 * d), P(a1, 0.95 * d), P(a0, 0.95 * d) });
            }
            Duong("KT-TRUC", P(-l - 1.6 * d, 0).Item1, P(-l - 1.6 * d, 0).Item2, P(l + 1.8 * d, 0).Item1, P(l + 1.8 * d, 0).Item2);
        }

        /// <summary>Liên kết cột – kèo: bản bích đứng sát mặt cột, kéo dài dưới cánh dưới kèo, bu lông xuyên cánh cột.</summary>
        protected void VeLienKetCot(HinhHocKhungKc.CotVe c, int phia)
        {
            double yMat = phia > 0 ? c.Phai : c.Trai;
            double yB = yMat + phia * HHK.TBich;
            double vTop = HHK.Mai.Zt(yMat), vBot = HHK.ZDuoi(yMat + phia * 2) - CauTaoLienKetKc.KeoDaiDuoi;
            Da("KC-BANMA", new[] { (yMat, vTop), (yB, HHK.Mai.Zt(yB)), (yB, vBot), (yMat, vBot) });
            double s = HHK.Doc(yMat, phia), cs = HinhHocKhungKc.CosOf(s);
            var hang = CauTaoLienKetKc.HangBuLong(vTop, HHK.ZDuoi(yMat + phia * 2), KC.Nach.Tf / cs, HHK.D, false);
            double kep = HHK.TBich + c.Td.Tf;
            double um = yMat + phia * (HHK.TBich - kep / 2) ;
            foreach (var v in hang) VeBuLongCanh(um - phia * 0, v, 1, 0, kep, HHK.D);
            SuonBanBich(yB, vBot, phia, y => HHK.ZDuoi(y));
            // Hàn bản bích – kèo
            KyHieuHan(yB + phia * 8, vTop - 60, phia);
        }

        /// <summary>Mối nối kèo (hai bản bích, bu lông song song trục kèo) hoặc đỉnh nóc (bản bích đứng).</summary>
        protected void VeMoiNoi(HinhHocKhungKc.MoiNoiVe m)
        {
            if (m.Noc)
            {
                double vt = HHK.Mai.Zt(m.Y), h = HHK.HKeo(m.Y) / HinhHocKhungKc.CosOf(HHK.Doc(m.Y, 1));
                double vb = vt - h - CauTaoLienKetKc.KeoDaiDuoi;
                foreach (int g in new[] { -1, 1 })
                    Da("KC-BANMA", new[] { (m.Y, vt), (m.Y + g * HHK.TBich, HHK.Mai.Zt(m.Y + g * HHK.TBich)), (m.Y + g * HHK.TBich, vb), (m.Y, vb) });
                double cs = HinhHocKhungKc.CosOf(HHK.Doc(m.Y, 1));
                foreach (var v in CauTaoLienKetKc.HangBuLong(vt, vt - h, KC.Keo.Tf / cs, HHK.D, false).Where(v => v > vb + 20))
                    VeBuLongCanh(m.Y, v, 1, 0, 2 * HHK.TBich, HHK.D);
                foreach (int g in new[] { -1, 1 }) SuonBanBich(m.Y + g * HHK.TBich, vb, g, y => HHK.ZDuoi(y));
                return;
            }
            double s = HHK.Doc(m.Y, 1), c = HinhHocKhungKc.CosOf(s), sn = s * c;
            double hk = HHK.HKeo(m.Y);
            // Bản bích dài hk + 100 (thò 50 mỗi phía), vuông góc trục kèo
            double u0 = m.Y, v0 = HHK.Mai.Zt(m.Y);
            (double, double) P(double a, double b) => (u0 + c * a + sn * b, v0 + sn * a - c * b); // a dọc trục, b xuống theo pháp tuyến
            foreach (int g in new[] { -1, 1 })
            {
                Da("KC-BANMA", new[] { P(0, 0), P(g * HHK.TBich, 0), P(g * HHK.TBich, hk + 100), P(0, hk + 100) });
                // Sườn bản bích phía dưới cánh dưới (dọc trục kèo)
                double hS = 100 - 15, w = 1.5 * hS;
                Da("KC-BANMA", new[] { P(g * HHK.TBich, hk), P(g * (HHK.TBich + w), hk), P(g * HHK.TBich, hk + hS) });
            }
            var hang = CauTaoLienKetKc.HangBuLong(0, -hk, KC.Keo.Tf, HHK.D, false);
            foreach (var v in hang)
            {
                var (pu, pv) = P(0, -v);
                VeBuLongCanh(pu, pv, c, sn, 2 * HHK.TBich, HHK.D);
            }
        }

        /// <summary>Sườn bụng kèo (cặp sườn hai phía bụng, vẽ một nét đôi vuông góc trục kèo) tại y.</summary>
        protected void VeSuonBung(double y)
        {
            double s = HHK.Doc(y, 1), c = HinhHocKhungKc.CosOf(s), sn = s * c;
            double h = HHK.HKeo(y), tf = KC.Keo.Tf;
            double u0 = y, v0 = HHK.Mai.Zt(y);
            (double, double) P(double a, double b) => (u0 + c * a + sn * b, v0 + sn * a - c * b);
            Da("KC-BANMA", new[] { P(-5, tf), P(5, tf), P(5, h - tf), P(-5, h - tf) });
        }

        /// <summary>Xà gồ C hoặc Z cắt ngang trên kèo (bụng vuông góc mặt mái), bản mã hàn cánh kèo, 2 bu lông M12 xuyên bụng xà gồ.</summary>
        protected void VeXaGo(double y, double z)
        {
            var x = KC.XaGoMai;
            double s = HHK.Doc(y, 1), c = HinhHocKhungKc.CosOf(s), sn = s * c;
            // hướng dốc xuống: mở cánh C về phía thấp
            int g = s > 0 ? -1 : 1;
            double hx = x.H, bx = x.B, t = Math.Max(x.Tw, 2), lip = Math.Min(20, 0.25 * hx);
            (double, double) P(double a, double b) => (y + c * a - sn * b, z + sn * a + c * b); // a dọc mặt mái, b vuông góc lên trên
            // Chữ Z: cánh trên quay ngược phía cánh dưới (qua bên bản mã, cao hơn đỉnh bản mã).
            Da("KC-XAGO", TietDienXaGo(x.Dang == DangTietDien.Z, hx, bx, t, lip, g).Select(q => P(q.A, q.B)), true);
            // Bản mã dày 6 phía đối diện, cao hx - 30
            double tm = 6, hm = hx - 30;
            Da("KC-BANMA", new[] { P(0, 0), P(-g * tm, 0), P(-g * tm, hm), P(0, hm) });
            foreach (var b in new[] { hm * 0.3, hm * 0.75 })
            {
                var (pu, pv) = P(-g * tm / 2 + g * t / 2, b);
                VeBuLongCanh(pu, pv, c, sn, tm + t, 12);
            }
        }

        /// <summary>Đường bao tiết diện xà gồ thành mỏng: bụng đứng tại a = 0…g·t, cánh dưới quay về phía g; chữ C cánh trên cùng phía, chữ Z ngược phía.</summary>
        protected static IEnumerable<(double A, double B)> TietDienXaGo(bool z, double h, double b, double t, double lip, int g)
        {
            var duoi = new[] { (g * t, t), (g * (b - t), t), (g * (b - t), lip), (g * b, lip), (g * b, 0.0), (0.0, 0.0) };
            var tren = z
                ? new[] { (0.0, h - t), (-g * (b - 2 * t), h - t), (-g * (b - 2 * t), h - lip), (-g * (b - t), h - lip), (-g * (b - t), h), (g * t, h) }
                : new[] { (0.0, h), (g * b, h), (g * b, h - lip), (g * (b - t), h - lip), (g * (b - t), h - t), (g * t, h - t) };
            return duoi.Concat(tren);
        }

        /// <summary>Ký hiệu hàn góc (tam giác nhỏ trên đường dẫn ngắn).</summary>
        protected void KyHieuHan(double u, double v, int phia)
        {
            double k = 1.2 * _h.TyLe;
            Da("KC-HAN", new[] { (u, v), (u + phia * k, v), (u, v + k) });
        }

        /// <summary>Dầm sàn tầng nhìn bên: bao + cánh, bản sàn BTCT trên dầm, bản bích đầu dầm bắt vào cánh cột (bu lông nhìn cạnh),
        /// sườn bản bích (liên kết cứng), mối nối bản bích giữa dầm, ô tên đoạn dầm DS&lt;tầng&gt;-&lt;trục&gt;&lt;trục&gt;.n, kích thước đoạn.</summary>
        protected void VeDamSan(HinhHocKhungKc.DamSanVe dam, int tl, bool ghiTen = true, bool kichThuoc = true)
        {
            var td = dam.Td; double zt = dam.ZTren, zb = zt - td.H;
            // bản sàn BTCT (cắt)
            BeTongCat(new[] { (dam.Y0, zt), (dam.Y1, zt), (dam.Y1, zt + KC.SanXuongDay), (dam.Y0, zt + KC.SanXuongDay) });
            ChuNhat("KC-MONG", dam.Y0, zt, dam.Y1, zt + KC.SanXuongDay);
            var lk = HHK.LienKetDamSan(dam);
            double kepC(HinhHocKhungKc.CotVe? c) => HHK.TBich + (c?.Td.Tf ?? 12);
            foreach (var dd in HHK.DoanDam(dam))
            {
                double x0 = dd.Y0 + HHK.TBich, x1 = dd.Y1 - HHK.TBich;
                ChuNhat("KC-KEO", x0, zb, x1, zt);
                Duong("KC-KEO", x0, zt - td.Tf, x1, zt - td.Tf);
                Duong("KC-KEO", x0, zb + td.Tf, x1, zb + td.Tf);
                if (ghiTen) NhanNghieng(dd.Ma, td.Ten, (dd.Y0 + dd.Y1) / 2, zt - td.H / 2, 0, tl, td.H);
            }
            // đầu dầm tại cột
            foreach (var (y, g, c) in new[] { (dam.Y0, 1, dam.CotTrai), (dam.Y1, -1, dam.CotPhai) })
            {
                ChuNhat("KC-BANMA", y, lk.ZDuoi, y + g * HHK.TBich, lk.ZTren);
                foreach (var v in lk.Hang) VeBuLongCanh(y - g * (kepC(c) / 2 - HHK.TBich), v, 1, 0, kepC(c), HHK.D);
                if (dam.Cung)
                {
                    double xs = y + g * HHK.TBich;
                    Da("KC-BANMA", new[] { (xs, zt), (xs, lk.ZTren), (xs + g * 40, lk.ZTren), (xs + g * 120, zt) }, false);
                    Da("KC-BANMA", new[] { (xs, zb), (xs, lk.ZDuoi), (xs + g * 40, lk.ZDuoi), (xs + g * 120, zb) }, false);
                }
                KyHieuHan(y + g * (HHK.TBich + 8), zt - 60, g);
            }
            // mối nối giữa dầm
            foreach (var y in HHK.MoiNoiDam(dam))
            {
                foreach (int g in new[] { -1, 1 }) ChuNhat("KC-BANMA", y, zb - CauTaoLienKetKc.KeoDaiDuoi, y + g * HHK.TBich, zt);
                foreach (var r in HHK.LienKetNoiDam(dam)) VeBuLongCanh(y, zt + r, 1, 0, 2 * HHK.TBich, HHK.D);
            }
            // kích thước đoạn dầm (dưới dầm)
            if (!kichThuoc) return;
            var ct = new List<double> { dam.Y0, dam.Y1 }; ct.AddRange(HHK.MoiNoiDam(dam));
            KichThuoc(true, ct.Distinct().OrderBy(x => x).ToList(), zb - CauTaoLienKetKc.KeoDaiDuoi - 4 * tl);
        }
    
        protected void NhanNghieng(string ma, string td, double u, double v, double goc, int tl, double hBung)
        {
            double co = 2.5;
            double w = DoDacChu.ChieuRong(ma, co, dam: true) + 1.6, hh = co + 1.4;
            double r = goc * Math.PI / 180, cu = Math.Cos(r), cv = Math.Sin(r);
            // Nhãn nghiêng: khung bao của chữ dài bị phình theo dốc nên hai dòng chồng nhau dễ bị đẩy ra ngoài bụng → ghi cùng dòng
            bool haiDong = hBung / tl > 9.5 && Math.Abs(goc) < 2;
            double dv = haiDong ? Math.Min(1.6 * tl, 0.17 * hBung) : 0, dt = Math.Min(1.8 * tl, 0.22 * hBung);
            double uc = u - cv * dv, vc = v + cu * dv; // tâm khung mã (lệch lên trên theo pháp tuyến)
            (double, double) P(double a, double b) => (uc + cu * a * tl - cv * b * tl, vc + cv * a * tl + cu * b * tl);
            Da("KC-CHU", new[] { P(-w / 2, -hh / 2), P(w / 2, -hh / 2), P(w / 2, hh / 2), P(-w / 2, hh / 2) });
            Chu(ma, uc, vc, co, CanLe.Giua, goc, kieu: "NX_TIEUDE");
            if (haiDong) Chu(td, u + cv * dt, v - cu * dt, 1.8, CanLe.Giua, goc);
            else Chu(td, uc + cu * (w / 2 + 2) * tl, vc + cv * (w / 2 + 2) * tl, 1.8, CanLe.TraiGiua, goc);
        }
    }
}
