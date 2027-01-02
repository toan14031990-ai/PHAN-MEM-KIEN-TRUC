using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        /// <summary>Bàn đá lavabo sâu từ tường ra, mm (theo mẫu WC trong tệp CAD của người dùng).</summary>
        public const double SauBanLavabo = 600;
        /// <summary>Vách chắn tiểu nam nhô khỏi tường, mm.</summary>
        public const double SauChanTieu = 450;
        /// <summary>Tim phễu thu sàn cách mặt tường, mm: nằm ở rìa phòng, không ở lối đi.</summary>
        private const double PheuCachTuong = 100;

        /// <summary>
        /// Bố trí thiết bị vệ sinh theo mẫu A01 (WC 01) cho mọi phòng WC (khu vệ sinh xưởng và WC văn phòng):
        /// buồng xí (sâu 1500, rộng ≈ 950–1000, vách compact, cửa buồng 600 mở vào) dãy theo tường đối diện cửa;
        /// bàn đá lavabo 600 × 950 ở góc gần cửa trên tường bên xa cửa; WC nam thêm tiểu nam cách 770, WC nữ thêm chậu giặt; một phễu thu sàn ở góc sát tường, trước dãy buồng xí.
        /// </summary>
        private void BoTriThietBiVeSinh()
        {
            foreach (var r in _kq.Phong.Where(p => p.LaWc).ToList())
            {
                var (x0, y0, x1, y1) = LongThongThuy(r, _kq.Tuong);
                if (x1 - x0 < 900 || y1 - y0 < 1500) continue;
                // Cửa vào phòng: cửa đi cùng tầng nằm trên biên phòng.
                var cua = _kq.Cua.Where(c => c.LaCuaDi && c.Tang == r.Tang
                        && c.Tam.X > r.X0 - 300 && c.Tam.X < r.X1 + 300 && c.Tam.Y > r.Y0 - 300 && c.Tam.Y < r.Y1 + 300)
                    .OrderBy(c => KhoangDenBien(c.Tam, x0, y0, x1, y1)).FirstOrDefault();
                // Cạnh có cửa: 0 dưới (y0), 1 trên (y1), 2 trái (x0), 3 phải (x1).
                int canh = 0;
                if (cua != null)
                {
                    var d = new[] { Math.Abs(cua.Tam.Y - y0), Math.Abs(cua.Tam.Y - y1), Math.Abs(cua.Tam.X - x0), Math.Abs(cua.Tam.X - x1) };
                    canh = Array.IndexOf(d, d.Min());
                }
                else canh = (y1 - y0) >= (x1 - x0) ? 0 : 2;
                // Hệ toạ độ cục bộ: n vào trong từ tường cửa, t dọc tường cửa sao cho cửa ở nửa t nhỏ.
                Diem2 n = canh switch { 0 => new(0, 1), 1 => new(0, -1), 2 => new(1, 0), _ => new(-1, 0) };
                Diem2 t = new(Math.Abs(n.Y), Math.Abs(n.X));
                double W = canh <= 1 ? x1 - x0 : y1 - y0, D = canh <= 1 ? y1 - y0 : x1 - x0;
                Diem2 C = new(canh == 3 ? x1 : x0, canh == 1 ? y1 : y0);
                double sCua = cua == null ? 0 : (cua.Tam - C).Nhan(t), rCua = cua?.Rong ?? 0;
                if (sCua > W / 2) { C = C + t * W; t = t * -1; sCua = W - sCua; }
                Diem2 P(double tt, double dd) => C + t * tt + n * dd;
                string ten = r.Ten.ToUpperInvariant();
                bool nam = ten.Contains("NAM"), nu = ten.Contains("NỮ") || ten.Contains("NU");
                int tg = r.Tang;
                void TB(LoaiThietBiVs l, Diem2 g, Diem2 h, double dai = 0) => _kq.ThietBiVs.Add(new ThietBiVsDinhVi { Loai = l, Tang = tg, Goc = g, Huong = h, Dai = dai, Phong = r.Ten });
                void Vach(Diem2 a, Diem2 b) { if ((b - a).DoDai > 50) _kq.VachVs.Add(new VachVsDinhVi { Tang = tg, Dau = a, Cuoi = b }); }

                // Mẫu khoảng đệm: s đo từ mặt vách chung ra tường đầu hồi, d từ mặt trong tường có lối vào tới tường ngoài.
                void ThietBiKhoangDem(ThietBiPhongWc so)
                {
                    int huong = so.XUot < (r.X0 + r.X1) / 2 ? 1 : -1;
                    var khu = _kq.KhuVeSinh.First(k => r.X0 >= k.X0 && r.X1 <= k.X1 && r.Y0 >= k.Y0 - 1 && r.Y1 <= k.Y1 + 1);
                    bool tren = _mat.First(q => q.Truc == khu.Truc).N.Y < 0; // khu áp mặt dưới của nhà thì tường ngoài ở phía Y nhỏ
                    var u = new Diem2(huong, 0); var v = new Diem2(0, tren ? 1 : -1); var g0 = new Diem2(huong > 0 ? x0 : x1, tren ? y0 : y1);
                    double rong = x1 - x0, sau = y1 - y0, dX = sau - SauBuongXi, daiTieu = so.Tieu > 0 ? RongDaiTieuDem : 0, b = Math.Min((rong - daiTieu) / so.Xi, RongBuongXiToiDa);
                    Diem2 Q(double s, double d) => g0 + u * s + v * d;
                    for (int k = 0; k < so.Xi; k++)
                    {
                        double a = k * b, c0 = a + (b - 600) / 2;
                        TB(LoaiThietBiVs.XiBet, Q(a + b / 2, sau), v * -1);
                        if (k > 0) Vach(Q(a, dX), Q(a, sau));
                        Vach(Q(a, dX), Q(c0, dX)); Vach(Q(c0 + 600, dX), Q(a + b, dX));
                        _kq.CuaBuong.Add(new CuaBuongDinhVi { Tang = tg, BanLe = Q(c0, dX), Doc = u, MoVao = v, Rong = 600 });
                    }
                    if (so.Xi * b < rong - 1) Vach(Q(so.Xi * b, dX), Q(so.Xi * b, sau));
                    bool hoi = LavaboTuongHoi(so.Tieu, so.Voi, sau);
                    for (int k = 0; k < so.Voi; k++)
                    {
                        double c = BuocLavabo * (k + 0.5);
                        if (hoi) TB(LoaiThietBiVs.Lavabo, Q(rong, c), u * -1, BuocLavabo); else TB(LoaiThietBiVs.Lavabo, Q(rong - c, 0), v, BuocLavabo);
                    }
                    for (int k = 0; k < so.Tieu; k++)
                    {
                        TB(LoaiThietBiVs.TieuNam, Q(rong, sau - BuocTieuDem * (k + 0.5)), u * -1);
                        ChanTieu(Q(rong, sau - BuocTieuDem * (k + 1)), u * -1);
                    }
                    // Phễu thu: nam ở góc giữa buồng xí và dải tiểu, nữ ở chân tường đầu hồi trước buồng xí.
                    TB(LoaiThietBiVs.PheuThu, so.Tieu > 0 ? Q(so.Xi * b + PheuCachTuong, sau - PheuCachTuong) : Q(rong - PheuCachTuong, dX - PheuCachTuong), v);
                }

                void ChanTieu(Diem2 g, Diem2 h) => _kq.VachVs.Add(new VachVsDinhVi { Tang = tg, Dau = g, Cuoi = g + h * SauChanTieu, ChanTieu = true });

                if (r.ThietBiWc is { } so)
                {
                    if (so.LaKhoangRuaTay)
                    {
                        // Cửa hai phòng ở tường trong nên d = D là tường ngoài; lavabo dồn về hai đầu, chừa lối vào ở giữa.
                        for (int k = 0; k < so.Voi; k++)
                        {
                            double x = k < so.VoiTrai ? x0 + BuocLavabo * (k + 0.5) : x1 - BuocLavabo * (k - so.VoiTrai + 0.5);
                            TB(LoaiThietBiVs.Lavabo, new Diem2(x, P(0, D).Y), n * -1, BuocLavabo);
                        }
                        TB(LoaiThietBiVs.PheuThu, new Diem2(so.XUot, P(0, PheuCachTuong).Y), n);
                        continue;
                    }
                    if (so.Mau == MauVeSinh.KhoangDem) { ThietBiKhoangDem(so); continue; }
                    // Số thiết bị theo số người: xí dãy tường ngoài, lavabo trên tường có cửa. Tiểu nam áp vách chung (mẫu vách che: tường bên phía cửa).
                    // Không đặt chậu giặt: cạnh dãy lavabo và dãy buồng xí đều kín chỗ, để giữa tường thì chắn lối đi.
                    if ((new Diem2(so.XUot, C.Y) - C).Nhan(t) < W / 2) { C = C + t * W; t = t * -1; }
                    bool motDay = so.Mau == MauVeSinh.MotDay;
                    double rongXi = W - (!motDay ? 0 : nu ? RongChiemHopKt : RongDayTieu(so.Tieu));
                    double b0 = Math.Min(rongXi / so.Xi, RongBuongXiToiDa), dT = D - SauBuongXi, dem = SauDemWc(so.Mau);
                    void BuongXi()
                    {
                        for (int k = 0; k < so.Xi; k++)
                        {
                            double a = k * b0;
                            TB(LoaiThietBiVs.XiBet, P(a + b0 / 2, D), n * -1);
                            if (k > 0) Vach(P(a, dT), P(a, D));
                            double t0 = a + (b0 - 600) / 2;
                            Vach(P(a, dT), P(t0, dT)); Vach(P(t0 + 600, dT), P(a + b0, dT));
                            _kq.CuaBuong.Add(new CuaBuongDinhVi { Tang = tg, BanLe = P(t0, dT), Doc = t, MoVao = n, Rong = 600 });
                        }
                        // Hết dãy mà chưa tới tường hoặc hộp kỹ thuật thì có vách khép.
                        if (so.Xi * b0 < (motDay && nu ? rongXi : W) - 1) Vach(P(so.Xi * b0, dT), P(so.Xi * b0, D));
                    }
                    if (motDay)
                    {
                        // t = W là vách chung, cửa ở phía đó. Từ vách chung ra: tiểu nam (nam) hoặc hộp kỹ thuật (nữ), rồi buồng xí; lavabo từ tường bên kia tới cửa.
                        BuongXi();
                        double buoc = Math.Min(BuocLavaboMotDay, (W - MaCuaWc - RongCuaWc - CachCuaLavabo) / Math.Max(1, so.Voi));
                        for (int k = 0; k < so.Voi; k++) TB(LoaiThietBiVs.Lavabo, P(buoc * (k + 0.5), 0), n, buoc);
                        for (int k = 0; k < so.Tieu; k++)
                        {
                            double tt = W - DauDayTieuMotDay - BuocTieuMotDay * k;
                            TB(LoaiThietBiVs.TieuNam, P(tt, D), n * -1);
                            if (k + 1 < so.Tieu) ChanTieu(P(tt - BuocTieuMotDay / 2, D), n * -1);
                        }
                        // Phễu thu: nam ở góc buồng xí cạnh dãy tiểu như bản vẽ gốc, nữ ở góc trước hộp kỹ thuật.
                        TB(LoaiThietBiVs.PheuThu, nu ? P(W - PheuCachTuong, dT - PheuCachTuong) : P(so.Xi * b0 - PheuCachTuong, D - PheuCachTuong), n);
                        continue;
                    }
                    bool che = so.Mau == MauVeSinh.VachChe;
                    if (che) Vach(P(0, dem), P(RongVachCheWc, dem));
                    double tTieu = che ? 0 : W; Diem2 hTieu = che ? t : t * -1;
                    if (so.Tieu > 0 && !che) ChanTieu(P(tTieu, dem), hTieu);
                    BuongXi();
                    for (int k = 0; k < so.Voi; k++) TB(LoaiThietBiVs.Lavabo, P(W - BuocLavabo * (k + 0.5), 0), n, BuocLavabo);
                    for (int k = 0; k < so.Tieu; k++)
                    {
                        // Tiểu nào cũng có chắn hai bên; mẫu vách che thì bên đầu dãy phía cửa là vách che.
                        TB(LoaiThietBiVs.TieuNam, P(tTieu, dem + BuocTieu * (k + 0.5)), hTieu);
                        ChanTieu(P(tTieu, dem + BuocTieu * (k + 1)), hTieu);
                    }
                    TB(LoaiThietBiVs.PheuThu, P(so.Tieu > 0 && !che ? W - PheuCachTuong : PheuCachTuong, dT - PheuCachTuong), n);
                    continue;
                }

                // Buồng xí dọc tường đối diện cửa.
                double sauBuong = 1500, Lw;
                int soBuong = 0;
                if (D >= 2400)
                {
                    double dTruoc = D - sauBuong;
                    var buong = _ct.LaNhaVanPhong ? BuongXiTranhCot(P, W, dTruoc, D) : null;
                    soBuong = buong?.Count ?? Math.Max(1, Math.Min(6, (int)Math.Floor(W / 950)));
                    for (int k = 0; k < soBuong; k++)
                    {
                        double bw = W / soBuong, a = k * bw, b = a + bw;
                        if (buong != null)
                        {
                            (a, b) = buong[k];
                            bw = b - a;
                            // Khe chứa cột (hoặc phần thừa sát tường) che bằng vách trước, có vách khép ở mép buồng.
                            double truoc = k == 0 ? 0 : buong[k - 1].B;
                            Vach(P(truoc, dTruoc), P(a, dTruoc));
                            if (a - truoc > 50 && k > 0) Vach(P(truoc, dTruoc), P(truoc, D));
                            if (k == soBuong - 1) { Vach(P(b, dTruoc), P(W, dTruoc)); if (W - b > 50) Vach(P(b, dTruoc), P(b, D)); }
                        }
                        TB(LoaiThietBiVs.XiBet, P((a + b) / 2, D), n * -1);
                        if (k > 0 || a > 50) Vach(P(a, dTruoc), P(a, D));
                        double rc = Math.Min(600, bw - 150), t0 = a + (bw - rc) / 2;
                        Vach(P(a, dTruoc), P(t0, dTruoc));
                        Vach(P(t0 + rc, dTruoc), P(b, dTruoc));
                        _kq.CuaBuong.Add(new CuaBuongDinhVi { Tang = tg, BanLe = P(t0, dTruoc), Doc = t, MoVao = n, Rong = rc });
                    }
                    Lw = dTruoc;
                }
                else
                {
                    soBuong = 1;
                    TB(LoaiThietBiVs.XiBet, P(W / 2, D), n * -1);
                    Lw = D - 900;
                }
                // Tường thiết bị: tường bên xa cửa (t = W), mặt trước quay về -t.
                double d0 = sCua + rCua / 2 + 100 > W - SauBanLavabo ? rCua + 100 : 0;
                bool coLavabo = W - SauBanLavabo >= 800 && d0 + 950 <= Lw - 100;
                double dTiep = d0;
                if (coLavabo) { TB(LoaiThietBiVs.Lavabo, P(W, d0 + 475), t * -1, 950); dTiep = d0 + 950; }
                if (nam && W - 300 >= 800)
                    for (double dc = dTiep + 449; dc + 230 <= Lw - 300 && (!_ct.LaNhaVanPhong || dc < dTiep + 449 + 3.5 * BuocTieu); dc += BuocTieu) // phòng văn phòng sâu: tối đa 4 chậu tiểu
                    {
                        TB(LoaiThietBiVs.TieuNam, P(W, dc), t * -1);
                        if (dc == dTiep + 449) ChanTieu(P(W, dc - BuocTieu / 2), t * -1);
                        ChanTieu(P(W, dc + BuocTieu / 2), t * -1);
                    }
                if (nu && W - 530 >= 800 && dTiep + 85 + 530 <= Lw - 100)
                    TB(LoaiThietBiVs.ChauGiat, P(W, dTiep + 85 + 265), t * -1);
                if (Lw > 1000) TB(LoaiThietBiVs.PheuThu, P(PheuCachTuong, Lw - PheuCachTuong), n);
            }
        }

        /// <summary>Chia dãy buồng xí [0, W] thành các buồng không vướng cột đứng trong dải sâu [d0, d1]; đoạn giữa hai cột hẹp hơn 850 mm thì bỏ trống.</summary>
        private List<(double A, double B)>? BuongXiTranhCot(Func<double, double, Diem2> p, double w, double d0, double d1)
        {
            const double RongItNhat = 850, RongNhieuNhat = 1200;
            Diem2 g0 = p(0, d0), g1 = p(w, d1), t = (p(w, 0) - p(0, 0)) * (1 / w);
            double xa = Math.Min(g0.X, g1.X), xb = Math.Max(g0.X, g1.X), ya = Math.Min(g0.Y, g1.Y), yb = Math.Max(g0.Y, g1.Y);
            var chan = _cot.Where(q => q.X + q.KichThuocX / 2 > xa + 1 && q.X - q.KichThuocX / 2 < xb - 1 && q.Y + q.KichThuocY / 2 > ya + 1 && q.Y - q.KichThuocY / 2 < yb - 1)
                .Select(q => { double c = (new Diem2(q.X, q.Y) - p(0, 0)).Nhan(t), n = Math.Abs(t.X) > 0.5 ? q.KichThuocX / 2 : q.KichThuocY / 2; return (A: c - n, B: c + n); })
                .OrderBy(c => c.A).ToList();
            if (chan.Count == 0) return null;
            var kq = new List<(double, double)>();
            double u = 0;
            foreach (var c in chan.Append((A: w, B: w)))
            {
                double dai = c.A - u;
                int n = (int)Math.Floor(dai / RongItNhat);
                if (n > 0)
                {
                    double b = Math.Min(RongNhieuNhat, dai / n);
                    // Phần thừa dồn về phía cột để buồng đầu và cuối dãy sát tường
                    double tu = c.B < w ? u : c.A - n * b;
                    for (int i = 0; i < n; i++) kq.Add((tu + i * b, tu + (i + 1) * b));
                }
                u = Math.Max(u, c.B);
            }
            return kq.Count > 0 ? kq : null;
        }

        private static double KhoangDenBien(Diem2 p, double x0, double y0, double x1, double y1) =>
            new[] { Math.Abs(p.Y - y0), Math.Abs(p.Y - y1), Math.Abs(p.X - x0), Math.Abs(p.X - x1) }.Min();
    }
}
