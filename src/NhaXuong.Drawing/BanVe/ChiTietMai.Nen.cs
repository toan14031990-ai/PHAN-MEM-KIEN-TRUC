using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    public sealed partial class ChiTietMai
    {
        /// <summary>
        /// Cấu tạo nền tại chân tường xây (hatch theo bản vẽ mẫu): bản bê tông, các lớp nền theo khai báo, tường gạch, giằng móng, đất ngoài nhà.
        /// Gốc: mặt ngoài tường, cốt nền ±0.000; trong nhà về phía x dương.
        /// </summary>
        private ToBanVe NenChanTuong(TuongDinhVi w, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT CẤU TẠO NỀN TẠI CHÂN TƯỜNG", S = tyLe };
            double D = w.Day, san = Mai.Moc(TenCaoDo.San)?.CaoDo ?? -150, xp = D + 900, xt = -350, tren = Math.Min(450, w.CaoXay), k = MauVatLieu.ChiTiet(tyLe);
            void To(double x0, double y0, double x1, double y1, MauToMau mau, double tl)
            {
                if (x1 - x0 < 1 || y1 - y0 < 1) return;
                h.Tt.Add(new ToMau("KT-MC-HATCH", new[] { new Diem(x0, y0), new Diem(x1, y0), new Diem(x1, y1), new Diem(x0, y1) }, mau) { TyLeMau = tl });
            }

            // Giằng móng thật gần tường nhất, song song tường (nếu hồ sơ có).
            var kc = _m.KetCau;
            double tTuong = w.Ngang ? w.Dau.Y : w.Dau.X; int huong = (w.Ngang ? w.PhapTuyenTrong.Y : w.PhapTuyenTrong.X) >= 0 ? 1 : -1;
            var giang = kc.GiangMong.Where(g => w.Ngang ? Math.Abs(g.Y1 - g.Y0) < 1 : Math.Abs(g.X1 - g.X0) < 1)
                .Select(g => (T: huong * ((w.Ngang ? g.Y0 : g.X0) - tTuong) + D / 2, g.ZTren)).OrderBy(g => Math.Abs(g.T - D / 2)).ToList();
            double gb = kc.GiangMongTd.B, gh = kc.GiangMongTd.H, lot = _m.QuyTacKetCau.Mong.LopLot;
            bool coGiang = giang.Count > 0 && gb > 0 && gh > 0 && giang[0].T + gb / 2 + 100 < xp - 260 && giang[0].T - gb / 2 - 100 > xt;
            double g0 = coGiang ? giang[0].T - gb / 2 : 0, g1 = coGiang ? giang[0].T + gb / 2 : 0, gz = coGiang ? giang[0].ZTren : 0;

            var lop = LopNen.Doc(Mai.LopNen);
            double dayNen = -lop.Sum(l => l.Day), day = Math.Min(dayNen, coGiang ? gz - gh - lot : san) - 10 * tyLe;

            // Vật dưới đất chắn các lớp nền: giằng và lót.
            var chanLop = coGiang ? new[] { (X0: g0, X1: g1, Z0: gz - gh, Z1: gz), (X0: g0 - 100, X1: g1 + 100, Z0: gz - gh - lot, Z1: gz - gh) } : Array.Empty<(double X0, double X1, double Z0, double Z1)>();
            void Lop(double x0, double y0, double x1, double y1, MauToMau mau, double tl, bool vien)
            {
                var ys = new[] { y0, y1 }.Concat(chanLop.SelectMany(c => new[] { c.Z0, c.Z1 })).Where(y => y >= y0 && y <= y1).Distinct().OrderBy(y => y).ToList();
                for (int i = 0; i + 1 < ys.Count; i++)
                {
                    double ym = (ys[i] + ys[i + 1]) / 2;
                    var c = chanLop.Where(q => ym > q.Z0 && ym < q.Z1).ToList();
                    var doan = c.Count == 0 ? new[] { (A: x0, B: x1) } : new[] { (A: x0, B: Math.Min(x1, c[0].X0)), (A: Math.Max(x0, c[0].X1), B: x1) };
                    foreach (var (a, b) in doan.Where(d => d.B > d.A + 1))
                    {
                        To(a, ys[i], b, ys[i + 1], mau, tl);
                        if (vien && i == 0) Ln(h, LManh, a, y0, b, y0);
                    }
                }
            }

            // Tường gạch đứng trên bản nền: nét chéo đơn, trát hai mặt.
            To(0, 0, D, tren, MauToMau.GachCheo, 2 * tyLe);
            Pl(h, LCat, false, 0, tren, 0, 0, D, 0, D, tren);
            Ln(h, LManh, -15, san, -15, tren); Ln(h, LManh, D + 15, 0, D + 15, tren);
            Ngat(h, -35, tren, D + 35, tren, tyLe);

            double z = 0;
            foreach (var l in lop.Where(l => l.Day > 0))
            {
                double z0 = z - l.Day;
                bool bt = l.VatLieu == VatLieuNen.BeTong;
                Lop(0, z0, xp, z, MatCat.MauNen(l.VatLieu), k * (l.VatLieu == VatLieuNen.Cat ? 1.5 : 1), !bt);
                if (bt)
                {
                    Pl(h, "KT-MC-BTCT", false, xp, z0, 0, z0, 0, z, xp, z);
                    // Lưới thép nền: thanh nằm trong mặt cắt và thanh vuông góc, cách mặt 50.
                    var t = Regex.Match(l.MoTa, @"D(\d+)\s*a\s*(\d+)", RegexOptions.IgnoreCase);
                    if (t.Success && l.Day > 100)
                    {
                        double phi = double.Parse(t.Groups[1].Value), buoc = Math.Max(50, double.Parse(t.Groups[2].Value)), yt = z - 50, r = Math.Max(phi / 2, 0.35 * tyLe);
                        Ln(h, "KT-MC-BTCT", 30, yt, xp, yt);
                        for (double x = 80; x < xp - 20; x += buoc)
                            h.Tt.Add(new ToMau("KT-MC-BTCT", Enumerable.Range(0, 12).Select(i => new Diem(x + r * Math.Cos(i * Math.PI / 6), yt - r - 0.2 * tyLe + r * Math.Sin(i * Math.PI / 6))), MauToMau.Dac));
                    }
                }
                z = z0;
            }
            Lop(0, day, xp, dayNen, MauToMau.Dat, k, false);
            Lop(xt, day, 0, san, MauToMau.Dat, k, false);
            Ln(h, "KT-DAT", xt, san, 0, san);
            Ngat(h, xp, 30, xp, day, tyLe);
            if (coGiang)
            {
                To(g0, gz - gh, g1, gz, MauToMau.BeTong, k); Hcn(h, "KT-MC-BTCT", g0, gz - gh, g1, gz);
                To(g0 - 100, gz - gh - lot, g1 + 100, gz - gh, MauToMau.BeTongLot, 0.8 * k); Hcn(h, LThay, g0 - 100, gz - gh - lot, g1 + 100, gz - gh);
            }

            // Ghi chú đúng thứ tự lớp; lớp mỏng (nilon) chỉ vào đường ranh, đất chỉ vào phần dưới cùng.
            z = 0; int thu = 0;
            foreach (var l in lop)
            {
                double y = l.VatLieu == VatLieuNen.Dat ? dayNen - 5 * tyLe : z - l.Day / 2;
                h.GhiChu.Add((l.MoTa.ToUpperInvariant(), new(xp - 60 - 50 * thu++, y)));
                z -= l.Day;
            }
            h.GhiChu.Add(($"TƯỜNG XÂY DÀY {D:0}, TRÁT HAI MẶT", new(D * 0.6, tren * 0.6)));
            if (coGiang) h.GhiChu.Add(($"GIẰNG MÓNG BTCT {gb:0}×{gh:0}, LÓT B7,5 DÀY {lot:0}", new((g0 + g1) / 2, gz - gh * 0.7)));
            h.Cd.Add((new Diem2(0, 0), "±0.000 (NỀN)"));
            if (san < -3.2 * tyLe) h.Cd.Add((new Diem2(xt, san), CaoDo(san) + " (SÂN)"));
            return Dong(h);
        }
    }
}
