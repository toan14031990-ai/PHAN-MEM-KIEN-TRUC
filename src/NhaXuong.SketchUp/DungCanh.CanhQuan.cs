using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;

namespace NhaXuong.SketchUp
{
    /// <summary>Cảnh quan quanh nhà cho góc quay: đường, vạch kẻ, bãi cỏ, bồn cây, tường rào, xe, người. Chỉ để trình bày, không vào bản vẽ và khối lượng;
    /// nằm riêng ở tag "Cảnh quan" nên tắt một lần là hết.</summary>
    public sealed partial class DungCanh
    {
        private const string NhanCanhQuan = "Cảnh quan";

        /// <summary>Đặt sau khi có góc nhìn: cây cao không đứng chắn giữa máy quay và mặt tiền.</summary>
        private void CanhQuan()
        {
            var n = _m.KienTruc.Nen;
            if (n.XMax <= n.XMin) return;
            var (goc, ux, uy, W, D) = HeTien();
            Diem3 P(double x, double y, double z = 0) => goc + ux * x + uy * y + Diem3.TrucZ * z;
            void Dat(KhuonSk k, string ten, double x, double y, double z = 0, bool ngang = false) => _c.Dat(k, NhanCanhQuan, ten, P(x, y, z), ngang ? uy : ux, ngang ? -ux : uy);
            void Tam(string ten, string vl, double x0, double y0, double x1, double y1, double z0, double z1)
            {
                if (x1 - x0 < 200 || y1 - y0 < 200) return;
                var k = new KhuonSk { Ten = ten }; k.Khoi.Add(Hop(ten, vl, 0, 0, 0, x1 - x0, y1 - y0, z1 - z0)); Dat(_c.Gop(k), ten, x0, y0, z0);
            }
            string co = VlBo("Cỏ", "co"), via = Vl("Bó vỉa bê tông", 205, 206, 202), duong = VlBo("Đường nhựa", "duongNhua"), vach = Vl("Vạch sơn đường", 240, 240, 236), san = VlBo("Sân, đường nội bộ", "sanDuong");
            const double bien = 6000, ranh = 15000, sanTruoc = 22000, leDuong = 26000, duongNgoai = 38000;
            double x0 = -ranh, x1 = W + ranh;

            // Lối xe từ cửa cuốn mặt tiền ra đường.
            var cuaXe = _m.KienTruc.Cua.Where(c => c.LaCuaXe && c.Tang == 1 && c.PhapTuyenTrong.Nhan(_raTien) < -0.9).Select(c => (new Diem3(c.Tam.X, c.Tam.Y, goc.Z) - goc).Nhan(ux)).OrderBy(x => x).ToList();
            if (cuaXe.Count == 0) cuaXe.Add(W / 2);
            var loi = cuaXe.Select(x => (A: x - 4500, B: x + 4500)).ToList();

            Tam("Sân trước", san, -bien, -sanTruoc, W + bien, -bien, -100, 0);
            Tam("Bãi cỏ", co, x0, -sanTruoc, -bien, D + ranh, -100, 40); Tam("Bãi cỏ", co, W + bien, -sanTruoc, x1, D + ranh, -100, 40); Tam("Bãi cỏ", co, -bien, D + bien, W + bien, D + ranh, -100, 40);
            double xl0 = x0 - 40000, xl1 = x1 + 40000, vao = cuaXe.OrderBy(x => Math.Abs(x - W / 2)).First();
            Tam("Đường", duong, xl0, -duongNgoai, xl1, -leDuong, -160, -60);
            Tam("Lối vào", san, vao - 6000, -leDuong, vao + 6000, -sanTruoc, -160, -20);
            Tam("Dải cỏ ven đường", co, xl0, -leDuong, vao - 6000, -sanTruoc, -160, 40); Tam("Dải cỏ ven đường", co, vao + 6000, -leDuong, xl1, -sanTruoc, -160, 40);
            Tam("Dải cỏ ven đường", co, xl0, -duongNgoai - 5000, xl1, -duongNgoai, -160, 40);
            var vk = _c.Lay("VACHDUONG", () => { var g = new KhuonSk { Ten = "Vạch tim đường 3000" }; g.Khoi.Add(Hop("Vạch", vach, 0, -75, 0, 3000, 75, 5)); return g; });
            for (double x = xl0 + 1500; x + 3000 < xl1; x += 7500) Dat(vk, "Vạch tim đường", x, -(leDuong + duongNgoai) / 2, -60);
            foreach (double y in new[] { -leDuong - 400, -duongNgoai + 400 }) Tam("Vạch mép đường", vach, xl0, y - 100, xl1, y + 100, -60, -55);

            var cay = Cay(); var hoa = CayHoa(); var bui = Bui();
            // Bồn cây trong sân, chừa lối xe; bụi thấp và cây hoa không che cửa sổ.
            foreach (var (a, b) in Nha(-bien + 1000, W + bien - 1000, loi))
            {
                if (b - a < 3000) continue;
                double y0 = -13500, y1 = -10000;
                Tam("Bó vỉa bồn cây", via, a, y0, b, y1, 0, 150); Tam("Cỏ bồn cây", co, a + 150, y0 + 150, b - 150, y1 - 150, 150, 180);
                int so = (int)((b - a - 1200) / 1500); double buoc = (b - a - 1200) / Math.Max(1, so);
                for (int i = 0; i <= so; i++) Dat(bui, "Bụi cây", a + 600 + i * buoc, y0 + 700, 180);
                int sh = Math.Max(1, (int)((b - a) / 6500));
                for (int i = 0; i < sh; i++) Dat(hoa, "Cây hoa", a + (b - a) * (i + 0.5) / sh, y1 - 1100, 180);
            }

            // Cây cao: hàng ven đường và quanh bãi cỏ.
            var may = _c.GocNhin.Where(g => g.Ten.StartsWith("1 ", StringComparison.Ordinal) || g.Ten.StartsWith("2 ", StringComparison.Ordinal) || g.Ten.StartsWith("4 ", StringComparison.Ordinal)).ToList();
            bool Che(double x, double y)
            {
                var p = P(x, y);
                foreach (var g in may)
                {
                    double ax = g.Dich.X - g.Mat.X, ay = g.Dich.Y - g.Mat.Y, l = Math.Sqrt(ax * ax + ay * ay), px = p.X - g.Mat.X, py = p.Y - g.Mat.Y;
                    double doc = (px * ax + py * ay) / l, ngang = Math.Abs(px * ay - py * ax) / l;
                    if (doc > -3000 && doc < l && ngang < Math.Max(4500, doc * 0.72 + 3000)) return true;
                }
                return false;
            }
            void DatCay(double x, double y) { if (!Che(x, y)) Dat(cay, "Cây bóng mát", x, y, 40); }
            for (double x = x0 - 32000; x <= x1 + 32000; x += 8000) { if (Math.Abs(x - vao) > 8500) DatCay(x, -24000); DatCay(x, -duongNgoai - 2500); }
            for (double y = -18000; y <= D + ranh - 4000; y += 9000) { DatCay(-bien - 5500, y); DatCay(W + bien + 5500, y); }
            for (double x = 0; x <= W; x += 9000) DatCay(x, D + ranh - 4000);

            // Tường rào hai bên và phía sau; phía trước để thoáng.
            const double bRao = 3000;
            var rao = _c.Lay("RAO", () =>
            {
                var g = new KhuonSk { Ten = "Tường rào khoang 3000" }; string tr = Vl("Trụ rào sơn trắng", 232, 233, 230), th = Vl("Song rào sơn ghi", 96, 104, 110);
                g.Khoi.Add(Hop("Trụ", tr, -150, -150, 0, 150, 150, 2200)); g.Khoi.Add(Hop("Chân rào", tr, 150, -60, 0, bRao - 150, 60, 600));
                foreach (double z in new[] { 750.0, 1850 }) g.Khoi.Add(Hop("Thanh ngang", th, 150, -20, z, bRao - 150, 20, z + 50));
                for (double x = 300; x < bRao - 200; x += 200) g.Khoi.Add(Hop("Song", th, x - 12, -12, 600, x + 12, 12, 2000));
                return g;
            });
            for (double y = -sanTruoc; y + bRao <= D + ranh; y += bRao) { Dat(rao, "Tường rào", x0 + 300, y, 40, ngang: true); Dat(rao, "Tường rào", x1 - 300, y, 40, ngang: true); }
            for (double x = x0 + 300; x + bRao <= x1; x += bRao) Dat(rao, "Tường rào", x, D + ranh - 300, 40);

            // Xe, người: đứng ngoài lối nhìn thẳng vào mặt tiền.
            Dat(XeTai(), "Xe tải", -bien + 2700, -20500, 0, ngang: true);
            var oto = OTo("trắng", 236, 238, 238); var oto2 = OTo("xanh", 44, 74, 110);
            Dat(oto, "Xe con", W + bien - 2300, Math.Min(D * 0.3, 11000), 0, ngang: true); if (D > 24000) Dat(oto2, "Xe con", W + bien - 2300, Math.Min(D * 0.3, 11000) + 7000, 0, ngang: true);
            foreach (var (dx, dy, i) in new[] { (-3300.0, -6500.0, 0), (-2600, -6900, 1), (3400, -8600, 2) }) Dat(Nguoi(i), "Người", vao + dx, dy);
        }

        /// <summary>Phần còn lại của [a, b] sau khi bỏ các khoảng.</summary>
        private static IEnumerable<(double A, double B)> Nha(double a, double b, IEnumerable<(double A, double B)> bo)
        {
            double x = a;
            foreach (var (p, q) in bo.OrderBy(k => k.A)) { if (p > x) yield return (x, Math.Min(p, b)); x = Math.Max(x, q); }
            if (x < b) yield return (x, b);
        }

        /// <summary>Khối cầu dẹt ít mặt, hơi méo cho giống tán lá.</summary>
        private static KhoiSk Tan(string ten, string vl, Diem3 tam, double r, double cao, int hat)
        {
            const int kinh = 9, vi = 5; var rd = new Random(hat);
            var vong = new List<Diem3[]>();
            for (int j = 1; j < vi; j++)
            {
                double g = Math.PI * j / vi - Math.PI / 2, m = 0.88 + rd.NextDouble() * 0.24, xoay = rd.NextDouble() * 0.5;
                vong.Add(Enumerable.Range(0, kinh).Select(i => { double t = 2 * Math.PI * i / kinh + xoay; return tam + new Diem3(Math.Cos(t) * Math.Cos(g) * r * m, Math.Sin(t) * Math.Cos(g) * r * m, Math.Sin(g) * cao); }).ToArray());
            }
            var k = CanhSketchUp.Hop(ten, vl, 0, 0, 0, 1, 1, 1); k.Mat.Clear(); k.AnNet = true;
            void Mat(params Diem3[] v) => k.Mat.Add(new MatSk { Vong = v.ToList() });
            var day = tam - Diem3.TrucZ * cao; var dinh = tam + Diem3.TrucZ * cao;
            for (int i = 0; i < kinh; i++)
            {
                int s = (i + 1) % kinh;
                Mat(day, vong[0][s], vong[0][i]); Mat(dinh, vong[vi - 2][i], vong[vi - 2][s]);
                for (int j = 0; j + 1 < vi - 1; j++) { Mat(vong[j][i], vong[j][s], vong[j + 1][s]); Mat(vong[j][i], vong[j + 1][s], vong[j + 1][i]); }
            }
            return k;
        }

        private KhuonSk Cay() => _c.Lay("CAY", () =>
        {
            var g = new KhuonSk { Ten = "Cây bóng mát cao 6 m" }; string than = Vl("Thân cây", 104, 82, 62), la = VlBo("Tán lá", "tanLa"), la2 = Vl("Tán lá sáng", 108, 142, 74);
            g.Khoi.Add(CanhSketchUp.Ong("Thân", than, new Diem3(0, 0, 0), new Diem3(0, 0, 3200), 260, 8));
            g.Khoi.Add(Tan("Tán", la, new Diem3(0, 0, 4300), 2000, 1500, 1)); g.Khoi.Add(Tan("Tán", la2, new Diem3(700, 500, 5100), 1300, 1000, 2)); g.Khoi.Add(Tan("Tán", la, new Diem3(-900, -400, 4900), 1300, 1000, 3)); g.Khoi.Add(Tan("Tán", la2, new Diem3(300, -1000, 4000), 1200, 900, 4));
            return g;
        });

        private KhuonSk CayHoa() => _c.Lay("CAYHOA", () =>
        {
            var g = new KhuonSk { Ten = "Cây hoa cao 2,2 m" }; string than = Vl("Thân cây", 104, 82, 62), hoa = Vl("Hoa hồng tím", 196, 92, 136), la = VlBo("Tán lá", "tanLa");
            g.Khoi.Add(CanhSketchUp.Ong("Thân", than, new Diem3(0, 0, 0), new Diem3(0, 0, 1100), 90, 6));
            g.Khoi.Add(Tan("Tán", la, new Diem3(0, 0, 1450), 700, 520, 5)); g.Khoi.Add(Tan("Hoa", hoa, new Diem3(250, 100, 1780), 520, 400, 6)); g.Khoi.Add(Tan("Hoa", hoa, new Diem3(-320, -150, 1680), 480, 380, 7)); g.Khoi.Add(Tan("Hoa", hoa, new Diem3(50, -400, 1500), 420, 340, 8));
            return g;
        });

        private KhuonSk Bui() => _c.Lay("BUI", () => { var g = new KhuonSk { Ten = "Bụi cây tròn" }; g.Khoi.Add(Tan("Bụi", VlBo("Tán lá", "tanLa"), new Diem3(0, 0, 330), 430, 360, 9)); return g; });

        /// <summary>Đầu kéo và thùng dài 12,5 m; x dọc xe, đầu xe ở phía x nhỏ.</summary>
        private KhuonSk XeTai() => _c.Lay("XETAI", () =>
        {
            var g = new KhuonSk { Ten = "Xe tải thùng kín" }; string son = VlBo("Sơn đầu xe", "xeTai"), thung = Vl("Thùng xe trắng", 228, 231, 232), den = Vl("Lốp, gầm xe", 38, 40, 42), kinh = VlKinhTien;
            const double b = 1250;
            g.Khoi.Add(CanhSketchUp.Keo("Đầu xe", son, new Diem3[] { new(0, -b, 550), new(2300, -b, 550), new(2300, -b, 3300), new(700, -b, 3100), new(150, -b, 2000), new(0, -b, 1700) }, new Diem3(0, 2 * b, 0)));
            g.Khoi.Add(CanhSketchUp.Keo("Kính trước", kinh, new Diem3[] { new(135, -b + 120, 2010), new(640, -b + 120, 3020), new(600, -b + 120, 3040), new(95, -b + 120, 2030) }, new Diem3(0, 2 * b - 240, 0)));
            foreach (double y in new[] { -b - 10, b }) g.Khoi.Add(Hop("Kính cửa", kinh, 800, y, 1950, 1750, y + 10, 2750));
            g.Khoi.Add(Hop("Khung gầm", den, 300, -500, 550, 12300, 500, 850));
            g.Khoi.Add(Hop("Thùng", thung, 2650, -b, 950, 12500, b, 3900));
            foreach (double x in new[] { 1150.0, 3700, 9300, 10500, 11600 }) foreach (double y in new[] { -b + 20, b - 320 }) g.Khoi.Add(CanhSketchUp.Ong("Bánh xe", den, new Diem3(x, y, 500), new Diem3(x, y + 300, 500), 1000, 14));
            return g;
        });

        private KhuonSk OTo(string mau, int r, int gr, int bl) => _c.Lay("OTO|" + mau, () =>
        {
            var g = new KhuonSk { Ten = $"Xe con {mau}" }; string son = Vl($"Sơn xe {mau}", r, gr, bl), den = Vl("Lốp, gầm xe", 38, 40, 42), kinh = VlKinhTien;
            const double b = 880;
            g.Khoi.Add(CanhSketchUp.Keo("Thân", son, new Diem3[] { new(0, -b, 350), new(4400, -b, 350), new(4400, -b, 900), new(3500, -b, 1000), new(150, -b, 1000), new(0, -b, 800) }, new Diem3(0, 2 * b, 0)));
            g.Khoi.Add(CanhSketchUp.Keo("Khoang kính", kinh, new Diem3[] { new(500, -b + 90, 1000), new(3450, -b + 90, 1000), new(2750, -b + 90, 1480), new(1000, -b + 90, 1480) }, new Diem3(0, 2 * b - 180, 0)));
            g.Khoi.Add(Hop("Nóc", son, 1000, -b + 90, 1480, 2750, b - 90, 1530));
            foreach (double x in new[] { 850.0, 3500 }) foreach (double y in new[] { -b - 10, b - 200 }) g.Khoi.Add(CanhSketchUp.Ong("Bánh xe", den, new Diem3(x, y, 320), new Diem3(x, y + 210, 320), 640, 14));
            return g;
        });

        private KhuonSk Nguoi(int i) => _c.Lay("NGUOI|" + i, () =>
        {
            var (r, gr, b) = new[] { (238, 238, 234), (226, 120, 44), (60, 92, 138) }[i % 3];
            var g = new KhuonSk { Ten = $"Người {i + 1}" }; string ao = Vl($"Áo {i + 1}", r, gr, b), quan = Vl("Quần sẫm", 52, 56, 66), da = Vl("Da", 214, 172, 140), mu = Vl("Mũ bảo hộ", 240, 206, 60);
            g.Khoi.Add(CanhSketchUp.ThanhHop("Chân", quan, new Diem3(-150, -90, 0), new Diem3(0, -80, 850), 130, 130)); g.Khoi.Add(CanhSketchUp.ThanhHop("Chân", quan, new Diem3(170, 90, 0), new Diem3(0, 80, 850), 130, 130));
            g.Khoi.Add(Hop("Thân", ao, -110, -210, 830, 110, 210, 1420));
            g.Khoi.Add(CanhSketchUp.ThanhHop("Tay", ao, new Diem3(130, -260, 850), new Diem3(0, -250, 1390), 90, 90)); g.Khoi.Add(CanhSketchUp.ThanhHop("Tay", ao, new Diem3(-130, 260, 850), new Diem3(0, 250, 1390), 90, 90));
            g.Khoi.Add(Tan("Đầu", da, new Diem3(0, 0, 1570), 105, 130, 21)); g.Khoi.Add(Tan("Mũ", mu, new Diem3(0, 0, 1650), 130, 75, 22));
            return g;
        });
    }
}
