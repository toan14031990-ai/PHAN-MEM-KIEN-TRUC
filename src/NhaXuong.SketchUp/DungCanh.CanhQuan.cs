using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BanVe;

namespace NhaXuong.SketchUp
{
    /// <summary>Cảnh quan quanh nhà cho góc quay: đường ngoài, vỉa hè, người, sân đường, xe, cây trong rào (<see cref="SanDuong"/>); hàng rào, cổng, nhà bảo vệ ở tag riêng. Đường ngoài, người chỉ để trình bày;
    /// nằm riêng ở tag "Cảnh quan" nên tắt là hết.</summary>
    public sealed partial class DungCanh
    {
        private const string NhanCanhQuan = "Cảnh quan";

        private void CanhQuan()
        {
            if (SanDuongDinhVi.Dung(_m) is not { } san) return;
            var (goc, ux, uy, W, D) = HeTien();
            Diem3 P(double x, double y, double z = 0) => goc + ux * x + uy * y + Diem3.TrucZ * z;
            void Dat(KhuonSk k, string ten, double x, double y, double z = 0, bool ngang = false) => _c.Dat(k, NhanCanhQuan, ten, P(x, y, z), ngang ? uy : ux, ngang ? -ux : uy);
            void Tam(string ten, string vl, double x0, double y0, double x1, double y1, double z0, double z1)
            {
                if (x1 - x0 < 200 || y1 - y0 < 200) return;
                var k = new KhuonSk { Ten = ten }; k.Khoi.Add(Hop(ten, vl, 0, 0, 0, x1 - x0, y1 - y0, z1 - z0)); Dat(_c.Gop(k), ten, x0, y0, z0);
            }
            string co = VlBo("Cỏ", "co"), duong = VlBo("Đường nhựa", "duongNhua"), vach = Vl("Vạch sơn đường", 240, 240, 236), lat = Vl("Vỉa hè lát gạch", 188, 178, 164), vien = Vl("Bó vỉa bê tông", 206, 206, 200);
            const double ranh = SanDuongDinhVi.Ranh, sanTruoc = SanDuongDinhVi.SanTruoc, leDuong = SanDuongDinhVi.LeDuongNgoai, duongNgoai = SanDuongDinhVi.MepDuongNgoai, yRao = -sanTruoc + 500;

            double vao = san.TimCong, x0 = san.X0, x1 = san.X1;
            SanDuong(san);
            const double rVia = 3500; double xl0 = x0 - 40000, xl1 = x1 + 40000;
            Tam("Đường", duong, xl0, -duongNgoai, xl1, -leDuong, -160, -60);
            Tam("Lối vào", duong, vao - 6000 - rVia, -leDuong, vao + 6000 + rVia, -sanTruoc, -160, 10);
            // Vỉa hè lát gạch hai bên cổng, bó vỉa lượn vào lối xe.
            foreach (var v in new[] { new DinhSan[] { new(xl0, -leDuong), new(vao - 6000, -leDuong, rVia), new(vao - 6000, -sanTruoc, 0, false), new(xl0, -sanTruoc, 0, false) }, new DinhSan[] { new(vao + 6000, -leDuong, rVia), new(xl1, -leDuong, 0, false), new(xl1, -sanTruoc, 0, false), new(vao + 6000, -sanTruoc) } })
            {
                var g = new Diem3(v[0].X, v[0].Y, 0); var k = new KhuonSk { Ten = "Vỉa hè trước cổng" };
                k.Khoi.Add(CanhSketchUp.Keo("Bó vỉa", vien, SanDuongDinhVi.BoGoc(v, 0).Select(p => p - g), Diem3.TrucZ * 220)); k.Khoi.Add(CanhSketchUp.Keo("Vỉa hè", lat, SanDuongDinhVi.BoGoc(v, RongVia).Select(p => p - g), Diem3.TrucZ * 230));
                Dat(_c.Gop(k), "Vỉa hè trước cổng", g.X, g.Y, -160);
            }
            // Vạch cho người đi bộ qua lối xe.
            for (double x = vao - 5400; x + 500 <= vao + 5500; x += 1000) { var vq = _c.Lay("VACHBO", () => { var g = new KhuonSk { Ten = "Vạch đi bộ 500x2000" }; g.Khoi.Add(Hop("Vạch", vach, 0, 0, 0, 500, 2000, 5)); return g; }); Dat(vq, "Vạch người đi bộ", x, -sanTruoc - 2300, 10); }
            Tam("Dải cỏ ven đường", co, xl0, -duongNgoai - 5000, xl1, -duongNgoai, -160, 40);
            var vk = _c.Lay("VACHDUONG", () => { var g = new KhuonSk { Ten = "Vạch tim đường 3000" }; g.Khoi.Add(Hop("Vạch", vach, 0, -75, 0, 3000, 75, 5)); return g; });
            for (double x = xl0 + 1500; x + 3000 < xl1; x += 7500) Dat(vk, "Vạch tim đường", x, -(leDuong + duongNgoai) / 2, -60);
            foreach (double y in new[] { -leDuong - 400, -duongNgoai + 400 }) Tam("Vạch mép đường", vach, xl0, y - 100, xl1, y + 100, -60, -55);

            HangRao(P, ux, uy, x0 + 300, x1 - 300, yRao, D + ranh - 300, vao - RongCong / 2);

            // Người ở sân đón; đường ngoài để trống cho khỏi che mặt tiền.
            foreach (var (dx, dy, i) in new[] { (-3300.0, -4600.0, 0), (-2600, -5000, 1), (2900, -5300, 2) }) Dat(Nguoi(i), "Người", vao + dx, dy);
        }

        /// <summary>Khối cầu dẹt ít mặt (đầu, mũ người).</summary>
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
