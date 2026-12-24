using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Cầu trục vẽ theo khối cầu trục của bản vẽ mẫu. Hình mẫu giữ nguyên, chỉ co giãn kích thước:
    /// cả cụm theo Hk, dầm chính kéo dài theo nhịp Lk, mép ngoài đầu dầm đúng B1, móc và tay bấm không thấp hơn mức cho phép trên sàn.</summary>
    public static class HinhCauTruc
    {
        public const string Lop = "KT-CAUTRUC-MC", LopKhuat = "KT-CAUTRUC", LopTim = "KT-MD-TRUC";
        public const string TenKhoiDung = "NX_CAUTRUC_DUNG_", TenKhoiBen = "NX_CAUTRUC_BEN_";

        // Kích thước hình mẫu, mm, tính từ đỉnh ray (trừ khi ghi khác).
        private const double MauHk = 1095.2, MauCaoRay = 89.8, MauB1 = 94, MauRMoTo = 106.6;
        private const double MauDamTren = 659, MauDamGiua = 613.9, MauBungDam = -91, MauDayDauDam = 65.4, MauMepTrong = 198.9, MauVat = 1235.8;
        private const double MauXeTraiSau = 476.3, MauXePhai = 423.5;      // hai mép chân xe con tính từ tim tang cuốn
        private const double MauViTriXe = 0.3521;                          // vị trí tim xe con theo Lk
        private const double MauMoc = -1056.1, MauMocDay = -454.6, MauMocTren = 184.9, MauLechMoc = -31.7;
        private const double MauTayBam = -2954.8, MauLechTayBam = 569, MauDayTayBamTren = 437.2, MauHopTayBam = 274.4;

        /// <summary>Khoảng hở nhỏ nhất từ sàn đến đáy móc và đáy hộp nút bấm trên hình, mm.</summary>
        private const double HoMoc = 2000, HoTayBam = 1000;

        /// <summary>Nhìn thẳng (mặt cắt ngang nhà). Gốc khối: tim ray trái, đỉnh ray.</summary>
        /// <param name="caoRay">Từ mặt sàn đến đỉnh ray, mm.</param>
        public static KhoiVe NhinThang(double sucNang, double lk, double hk, double b1, double caoRay)
        {
            double k = hk / MauHk;
            double yMoc = CaoMoc(k, caoRay);
            double yTay = Math.Min(Math.Max(MauTayBam * k, HoTayBam - caoRay), (MauBungDam - 2 * MauHopTayBam) * k);
            var khoi = new KhoiVe { Ten = Ten(TenKhoiDung, sucNang, lk, hk, b1, Math.Round(yMoc), Math.Round(yTay)), RongX = lk, CaoY = hk };
            var t = khoi.ThucThe;
            void Net(double x0, double y0, double x1, double y1, string lop = Lop) => t.Add(new DuongThang(lop, new Diem(x0, y0), new Diem(x1, y1)));

            // Hai đầu dầm: cỡ theo Hk nhưng mô tơ không vượt B1; mép ngoài thân dời ra đúng B1.
            double kx = Math.Min(k, b1 / MauRMoTo), dich = b1 - MauB1 * kx;
            double XDau(double x) => Math.Max(-b1, x <= -74 ? x * kx - dich : x * kx);
            foreach (int g in new[] { 1, -1 })
            {
                double o = g > 0 ? 0 : lk;
                ThemNet(t, MauCauTruc.DauDam, (x, y) => new Diem(o + g * XDau(x), y * k), kx, g < 0);
            }

            // Dầm chính, vát bụng hai đầu, ray xe con.
            double mep = MauMepTrong * kx, vat = Math.Max(mep, Math.Min(MauVat * k, lk / 5));
            double xe = lk * MauViTriXe, tren = MauDamTren * k, giua = MauDamGiua * k, bung = MauBungDam * k, day = MauDayDauDam * k;
            Net(-MauB1 * kx * 0.79 - dich, giua, lk + MauB1 * kx * 0.79 + dich, giua);
            Net(0, tren, xe - MauXeTraiSau * k, tren);
            Net(xe + MauXePhai * k, tren, lk, tren);
            Net(mep, day, vat, bung); Net(vat, bung, lk - vat, bung); Net(lk - vat, bung, lk - mep, day);

            // Xe con, cáp, móc.
            ThemNet(t, MauCauTruc.XeCon, (x, y) => new Diem(xe + x * k, Math.Min(hk, y * k)), k, false);
            double xm = xe + MauLechMoc * k;
            ThemNet(t, MauCauTruc.Moc, (x, y) => new Diem(xm + x * k, yMoc + y * k), k, false);
            foreach (var (a, b, c, d) in new[] { (-148.2, 77.4, -138.6, 0.0), (-143.9, 84.1, -134.7, 0.0), (143.9, 84.1, 134.6, 0.0), (148.1, 77.4, 138.6, 0.0) })
            {
                Net(xm + a * k, MauCap * k, xm + c * k, yMoc + b * k, LopKhuat);
                Net(xm + a * k, MauCap * k, xm + (a - Math.Sign(a)) * k, tren - 8 * k);
            }

            // Tay bấm treo theo xe con.
            double xt = xe + MauLechTayBam * k;
            Net(xt, MauDayTayBamTren * k, xt, yTay + MauHopTayBam * k);
            ThemNet(t, MauCauTruc.TayBam, (x, y) => new Diem(xt + x * k, yTay + y * k), k, false);
            return khoi;
        }

        private const double MauCap = 629.4;

        /// <summary>Nhìn đầu (mặt cắt dọc nhà) theo tờ mặt cắt dọc của bản mẫu: hai dầm chính trên dầm đầu, xe con, cáp và móc.
        /// Gốc khối: giữa cầu trục, đỉnh ray. Mức móc và đỉnh xe con trùng với hình nhìn thẳng.</summary>
        public static KhoiVe NhinDau(double sucNang, double lk, double hk, double caoRay)
        {
            // Bản mẫu: dầm đầu 2600x150, hai dầm 400x1000 cách tim 1800, xe con 900x500; cao tổng 1650. Bánh xe thêm dưới dầm đầu.
            double kd = hk / MauHk, yMoc = CaoMoc(kd, caoRay), r = 0.1 * hk, z0 = 0.12 * hk, k = (hk - z0) / 1650;
            var khoi = new KhoiVe { Ten = Ten(TenKhoiBen, sucNang, lk, hk, Math.Round(yMoc)), RongX = 2600 * k, CaoY = hk };
            var t = khoi.ThucThe;
            void Hcn(double x0, double y0, double x1, double y1) =>
                t.Add(new DaTuyen(Lop, new[] { new Diem(x0, y0), new Diem(x1, y0), new Diem(x1, y1), new Diem(x0, y1) }, true));
            Hcn(-1300 * k, z0, 1300 * k, z0 + 150 * k);
            foreach (int g in new[] { -1, 1 })
            {
                Hcn(g * 900 * k - 200 * k, z0 + 150 * k, g * 900 * k + 200 * k, z0 + 1150 * k);
                t.Add(new DuongTron(Lop, new Diem(g * 1050 * k, r), r));
                t.Add(new DuongThang(Lop, new Diem(g * 60 * k, z0), new Diem(g * 60 * k, yMoc + MauMocTren * kd)));
            }
            Hcn(-450 * k, z0 + 1150 * k, 450 * k, hk);
            Hcn(-180 * k, yMoc + MauMocDay * kd, 180 * k, yMoc + MauMocTren * kd);
            return khoi;
        }

        /// <summary>Ray theo biên dạng ray của bản mẫu, đỉnh ray tại <paramref name="dinh"/>.</summary>
        public static IEnumerable<ThucThe> Ray(string lop, Diem dinh, double caoRay)
        {
            double k = caoRay / MauCaoRay;
            var kq = new List<ThucThe>();
            ThemNet(kq, MauCauTruc.Ray, (x, y) => dinh + new Diem(x * k, y * k), k, false);
            kq.Add(new DuongThang(lop, dinh + new Diem(-28.7 * k, 0), dinh + new Diem(28.8 * k, 0)));
            foreach (var t in kq) t.Lop = lop;
            return kq;
        }

        /// <summary>Phần đặc của hình (toạ độ khối): thân cầu trục phía trên bụng dầm và cụm móc, tay bấm treo phía dưới.</summary>
        public static IEnumerable<Hop> VungTranh(KhoiVe khoi)
        {
            var d = khoi.ThucThe.Where(t => t.Lop != LopTim).SelectMany(t => t switch
            {
                DuongThang a => new[] { a.Dau, a.Cuoi },
                DaTuyen a => a.Dinh.ToArray(),
                DuongTron a => new[] { a.Tam + new Diem(-a.BanKinh, -a.BanKinh), a.Tam + new Diem(a.BanKinh, a.BanKinh) },
                _ => Array.Empty<Diem>(),
            }).ToList();
            double bung = MauBungDam * khoi.CaoY / MauHk - 1;
            foreach (var nhom in new[] { d.Where(p => p.Y >= bung).ToList(), d.Where(p => p.Y < bung).ToList() })
                if (nhom.Count > 0) yield return new Hop(nhom.Min(p => p.X), nhom.Min(p => p.Y), nhom.Max(p => p.X), Math.Max(nhom.Max(p => p.Y), bung));
        }

        /// <summary>Tim puli móc so với đỉnh ray: theo bản mẫu, nâng lên khi móc quá gần sàn, không chạm bụng dầm.</summary>
        private static double CaoMoc(double k, double caoRay) =>
            Math.Min(Math.Max(MauMoc * k, HoMoc - caoRay - MauMocDay * k), (MauBungDam - MauMocTren - 50) * k);

        private static string Ten(string dau, params double[] so) =>
            dau + string.Join("_", so.Select(x => Math.Abs(x).ToString("0.##", CultureInfo.InvariantCulture).Replace('.', '-')));

        private static void ThemNet(List<ThucThe> t, double[][] net, Func<double, double, Diem> bd, double tyLe, bool lat)
        {
            foreach (var n in net)
            {
                string lop = n[0] switch { 1 => LopKhuat, 2 => LopTim, _ => Lop };
                t.Add(n.Length switch
                {
                    4 => new DuongTron(lop, bd(n[1], n[2]), n[3] * tyLe),
                    5 => new DuongThang(lop, bd(n[1], n[2]), bd(n[3], n[4])),
                    _ => lat ? new CungTron(lop, bd(n[1], n[2]), n[3] * tyLe, (540 - n[5]) % 360, (540 - n[4]) % 360)
                             : new CungTron(lop, bd(n[1], n[2]), n[3] * tyLe, n[4], n[5]),
                });
            }
        }
    }
}
