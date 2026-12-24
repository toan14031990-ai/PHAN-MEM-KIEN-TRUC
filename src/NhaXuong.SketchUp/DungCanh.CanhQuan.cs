using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.SketchUp
{
    /// <summary>Cảnh quanh nhà, chỉ để minh hoạ (không lấy từ bản vẽ): cỏ, cây, hàng rào, cổng, đường trước cổng, xe, người; và các góc nhìn đặt sẵn.
    /// Mỗi nhóm một tag để tắt riêng.</summary>
    public sealed partial class DungCanh
    {
        private const string CqCo = "Cảnh – cỏ, vỉa hè, đường", CqCay = "Cảnh – cây", CqRao = "Cảnh – hàng rào, cổng", CqXe = "Cảnh – xe", CqNguoi = "Cảnh – người";
        /// <summary>Bề rộng sân ở mặt tiền, ở ba mặt còn lại, dải cỏ trong hàng rào.</summary>
        private const double SanTruoc = 24000, SanBen = 8000, DaiCo = 3000;

        /// <summary>Hình chữ nhật phủ nhà, văn phòng, ram, dốc xe.</summary>
        private (double X0, double Y0, double X1, double Y1) VungNha()
        {
            var kt = _m.KienTruc; var n = kt.Nen;
            var bien = new List<(double, double, double, double)> { (n.XMin, n.YMin, n.XMax, n.YMax) };
            if (kt.VungVanPhong is { NgoaiXuong: true } v) bien.Add((v.X0 - 110, v.Y0 - 110, v.X1 + 110, v.Y1 + 110));
            bien.AddRange(n.Ram.Select(r => (r.Bien.Min(p => p.X), r.Bien.Min(p => p.Y), r.Bien.Max(p => p.X), r.Bien.Max(p => p.Y))));
            if (kt.NhieuTang?.DocXe is { } dx) foreach (var d in dx.Doan) bien.Add((Math.Min(d.X0, d.X1), Math.Min(dx.YNgoai, dx.YTrong), Math.Max(d.X0, d.X1), Math.Max(dx.YNgoai, dx.YTrong)));
            return (bien.Min(h => h.Item1), bien.Min(h => h.Item2), bien.Max(h => h.Item3), bien.Max(h => h.Item4));
        }

        private (double X0, double Y0, double X1, double Y1) VungSan()
        {
            var (x0, y0, x1, y1) = VungNha();
            if (!_canhQuan) return (x0 - 6000, y0 - 6000, x1 + 6000, y1 + 6000);
            double R(double h) => h > 0.5 ? SanTruoc : SanBen;
            return (x0 - R(-_raTien.X), y0 - R(-_raTien.Y), x1 + R(_raTien.X), y1 + R(_raTien.Y));
        }

        /// <summary>Hệ mặt tiền: đứng ngoài đường nhìn vào, x sang phải, y vào phía nhà, gốc ở góc trước bên trái vùng nhà, cao độ sân.
        /// Rong, Sau: kích thước vùng nhà theo hai phương đó.</summary>
        private (Diem3 Goc, Diem3 X, Diem3 Y, double Rong, double Sau) HeTien()
        {
            var (x0, y0, x1, y1) = VungNha();
            var y = new Diem3(-_raTien.X, -_raTien.Y, 0); var x = y.Cheo(Diem3.TrucZ);
            var tam = new Diem3((x0 + x1) / 2, (y0 + y1) / 2, _m.KienTruc.Nen.CotNgoaiNha);
            double rong = Math.Abs(x.X) * (x1 - x0) + Math.Abs(x.Y) * (y1 - y0), sau = Math.Abs(y.X) * (x1 - x0) + Math.Abs(y.Y) * (y1 - y0);
            return (tam - x * (rong / 2) - y * (sau / 2), x, y, rong, sau);
        }

        private void CanhQuan()
        {
            var n = _m.KienTruc.Nen;
            if (n.XMax <= n.XMin) return;
            var (goc, ux, uy, W, D) = HeTien();
            void Dat(KhuonSk k, string nhan, string ten, double x, double y, double z = 0, double gocXoay = 0)
            {
                double a = gocXoay * Math.PI / 180; var vx = (ux * Math.Cos(a) + uy * Math.Sin(a)).DonVi;
                _c.Dat(k, nhan, ten, goc + ux * x + uy * y + Diem3.TrucZ * z, vx, Diem3.TrucZ.Cheo(vx));
            }
            string vlCo = VlBo("Cỏ", "co"), vlDuong = VlBo("Sân, đường nội bộ", "sanDuong"), vlHe = VlBo("Vỉa hè", "viaHe"), vlBo = Vl("Bó vỉa bê tông", 200, 200, 196), vlVach = Vl("Vạch sơn đường", 240, 240, 236);
            double s0 = -SanBen, s1 = W + SanBen, t0 = -SanTruoc, t1 = D + SanBen, l0 = s0 - DaiCo, l1 = s1 + DaiCo, r0 = t0 - DaiCo, r1 = t1 + DaiCo;
            const double cong = 10000; double xc = W / 2, c0 = xc - cong / 2, c1 = xc + cong / 2;

            // Dải cỏ, bó vỉa trong hàng rào; đường vào ở cổng.
            var dat = new KhuonSk { Ten = "Dải cỏ, lối vào" };
            foreach (var (a, b, c, d) in new[] { (l0, r0, s0, r1), (s1, r0, l1, r1), (s0, t1, s1, r1), (s0, r0, c0, t0), (c1, r0, s1, t0) }) dat.Khoi.Add(Hop("Cỏ", vlCo, a, b, -100, c, d, 60));
            dat.Khoi.Add(Hop("Lối vào", vlDuong, c0, r0, -100, c1, t0, 0));
            foreach (var (a, b, c, d) in new[] { (s0, t0, s0 + 150, t1), (s1 - 150, t0, s1, t1), (s0 + 150, t1 - 150, s1 - 150, t1), (s0 + 150, t0, c0, t0 + 150), (c1, t0, s1 - 150, t0 + 150) }) dat.Khoi.Add(Hop("Bó vỉa", vlBo, a, b, 0, c, d, 110));
            Dat(_c.Gop(dat), CqCo, "Dải cỏ", 0, 0);

            // Vỉa hè, đường trước cổng.
            double e0 = l0 - 15000, e1 = l1 + 15000, h0 = r0 - 4000, d0 = h0 - 9000;
            var duong = new KhuonSk { Ten = "Đường trước cổng" };
            duong.Khoi.Add(Hop("Vỉa hè", vlHe, e0, h0, -100, c0, r0, 60)); duong.Khoi.Add(Hop("Vỉa hè", vlHe, c1, h0, -100, e1, r0, 60));
            duong.Khoi.Add(Hop("Lối vào", vlDuong, c0, h0, -100, c1, r0, 0));
            duong.Khoi.Add(Hop("Mặt đường", Vl("Nhựa đường", 82, 84, 88), e0, d0, -100, e1, h0, 0));
            duong.Khoi.Add(Hop("Cỏ bên kia đường", vlCo, e0, d0 - 6000, -100, e1, d0, 60));
            var vach = _c.Lay("VACH", () => { var g = new KhuonSk { Ten = "Vạch tim đường" }; g.Khoi.Add(Hop("Vạch", vlVach, 0, -75, 0, 3000, 75, 6)); return g; });
            for (double x = e0 + 1500; x + 3000 < e1; x += 7000) duong.Con.Add(new BanSaoSk { Khuon = vach, Goc = new Diem3(x, (d0 + h0) / 2, 0), Ten = "Vạch" });
            Dat(_c.Gop(duong), CqCo, "Đường trước cổng", 0, 0);

            // Hàng rào: nhịp chừng 3 m chia đều theo từng cạnh.
            void Rao(double xa, double ya, double dai, double xoay)
            {
                int so = Math.Max(1, (int)Math.Round(dai / 3000)); double b = dai / so; var k = KhuonRao(b);
                double a = xoay * Math.PI / 180;
                for (int i = 0; i < so; i++) Dat(k, CqRao, "Hàng rào", xa + Math.Cos(a) * b * i, ya + Math.Sin(a) * b * i, 60, xoay);
            }
            Rao(l0, r1, r1 - r0, -90); Rao(l1, r0, r1 - r0, 90); Rao(l1, r1, l1 - l0, 180);
            Rao(l0, r0, c0 - l0, 0); Rao(c1, r0, l1 - c1, 0);
            Dat(KhuonCong(cong), CqRao, "Cổng", c0, r0);
            Dat(KhuonNhaBaoVe(), CqRao, "Nhà bảo vệ", c1 + 1200, r0 + 250, 60);

            // Cây: bóng mát ba mặt trong hàng rào; mặt tiền chỉ cây bụi thấp để không che nhà.
            var cay = new[] { KhuonCay(1), KhuonCay(2), KhuonCay(3) }; int dem = 0;
            void Cay(double x, double y) { Dat(cay[dem % 3], CqCay, "Cây bóng mát", x, y, 60, dem * 67 % 360); dem++; }
            for (double y = t0 + 3000; y < r1; y += 8000) { Cay(l0 + 1500, y); Cay(l1 - 1500, y); }
            for (double x = s0 + 5000; x < s1 - 2000; x += 8000) Cay(x, r1 - 1500);
            var bui = KhuonBui();
            for (double x = l0 + 1200; x < l1 - 800; x += 1600) if (x < c0 - 900 || x > c1 + 5200) Dat(bui, CqCay, "Cây bụi", x, r0 + 1500, 60, x / 100 % 360);
            for (double x = e0 + 4000; x < e1; x += 12000) Cay(x, d0 - 3000);

            // Xe: chỗ đỗ dọc hàng rào trước bên phải, xe con cách ô; một xe công-ten-nơ lùi vào cửa cuốn ngoài cùng của mặt tiền.
            double xDo = c1 + 6500; int oDo = Math.Max(0, Math.Min(10, (int)((s1 - 800 - xDo) / 2500)));
            if (oDo > 0)
            {
                var o = new KhuonSk { Ten = $"Vạch {oDo} chỗ đỗ xe" };
                for (int i = 0; i <= oDo; i++) o.Khoi.Add(Hop("Vạch", vlVach, i * 2500 - 50, 0, 0, i * 2500 + 50, 5000, 6));
                Dat(_c.Gop(o), CqCo, "Chỗ đỗ xe", xDo, t0 + 600);
                (string, int, int, int)[] mau = { ("trắng", 236, 237, 238), ("đen", 44, 46, 50), ("đỏ", 158, 38, 36), ("bạc", 176, 181, 186) };
                for (int i = 0; i < oDo; i++) if (i % 4 != 2) { var (ten, r, g, b) = mau[i % 4]; Dat(KhuonXeCon(ten, r, g, b), CqXe, "Xe con", xDo + (i + 0.5) * 2500, t0 + 900); }
            }
            double Doc(Cua3D c) => (new Diem3(c.Tam.X, c.Tam.Y, goc.Z) - goc).Nhan(ux);
            var cuaXe = _m3.Loai<Cua3D>().Where(c => c.BenNgoai && c.LoaiCua == LoaiCua.CuaCuon && c.PhapTuyenTrong.Nhan(_raTien) < -0.9 && c.ZBau < 1500).OrderBy(Doc).FirstOrDefault();
            if (cuaXe != null) Dat(KhuonXeTai(), CqXe, "Xe công-ten-nơ", Doc(cuaXe), -1500 - DaiXeTai);

            (double X, double Y)[] nguoi = { (xc + 2500, -5000), (xc + 3300, -5300), (c1 + 6000, t0 + 7500), (c0 + 1200, r0 + 2500), (xc - 4500, -9000) };
            for (int i = 0; i < nguoi.Length; i++) Dat(KhuonNguoi(i % 3), CqNguoi, "Người", nguoi[i].X, nguoi[i].Y);
        }

        // ───────────────────────── khuôn cảnh quan ─────────────────────────

        private KhuonSk KhuonRao(double b) => _c.Lay($"RAO|{b:0.#}", () =>
        {
            string xay = VlBo("Hàng rào trát sơn", "hangRao"), thep = VlLanCan;
            var g = new KhuonSk { Ten = $"Nhịp hàng rào {b:0}" };
            g.Khoi.Add(Hop("Trụ", xay, -150, -150, -60, 150, 150, 2200)); g.Khoi.Add(Hop("Mũ trụ", VlDiem, -190, -190, 2200, 190, 190, 2260));
            g.Khoi.Add(Hop("Chân rào", xay, 150, -60, -60, b - 150, 60, 500));
            foreach (var z in new[] { 620.0, 1900 }) g.Khoi.Add(Hop("Thanh ngang", thep, 150, -15, z, b - 150, 15, z + 40));
            int so = (int)((b - 300) / 180);
            var song = _c.Lay("SONGRAO", () => { var s = new KhuonSk { Ten = "Song hàng rào" }; s.Khoi.Add(Hop("Song", thep, -8, -8, 500, 8, 8, 2050)); return s; });
            for (int i = 1; i <= so; i++) g.Con.Add(new BanSaoSk { Khuon = song, Goc = new Diem3(150 + (b - 300) * i / (so + 1), 0, 0), Ten = "Song" });
            return g;
        });

        /// <summary>Cổng rộng b: hai trụ lớn, cổng xếp mở hai phần ba, tường biển tên bên trái.</summary>
        private KhuonSk KhuonCong(double b) => _c.Lay($"CONG|{b:0}", () =>
        {
            var g = new KhuonSk { Ten = $"Cổng rộng {b:0}" };
            foreach (var x in new[] { -350, b + 350 }) { g.Khoi.Add(Hop("Trụ cổng", VlNhan, x - 350, -350, 0, x + 350, 350, 3200)); g.Khoi.Add(Hop("Mũ trụ", VlLogo, x - 400, -400, 3200, x + 400, 400, 3300)); }
            var nan = _c.Lay("CONGXEP", () =>
            {
                var s = new KhuonSk { Ten = "Khung cổng xếp" };
                foreach (var y in new[] { -200, 170 }) s.Khoi.Add(Hop("Thanh đứng", VlInox, -20, y, 60, 20, y + 30, 1500));
                foreach (var z in new[] { 300, 850, 1400 }) s.Khoi.Add(Hop("Thanh ngang", VlInox, -15, -170, z, 15, 170, z + 30));
                return s;
            });
            for (int i = 0; i < 12; i++) g.Con.Add(new BanSaoSk { Khuon = nan, Goc = new Diem3(200 + i * 280, 0, 0), Ten = "Khung cổng xếp" });
            g.Khoi.Add(Hop("Tường biển tên", VlNhan, -6900, -500, 0, -1100, -200, 1900));
            var chu = new KhuonSk { Ten = "Logo cổng (thay bằng tên công ty)" }; ChuLogo(chu, VlLogo, 900);
            g.Con.Add(new BanSaoSk { Khuon = _c.Gop(chu), Goc = new Diem3(-4000, -500, 550), Ten = "Logo cổng" });
            return g;
        });

        private KhuonSk KhuonNhaBaoVe() => _c.Lay("BAOVE", () =>
        {
            const double w = 3000, d = 2500, h = 2700, t = 100; string vl = VlBo("Hàng rào trát sơn", "hangRao");
            var g = new KhuonSk { Ten = "Nhà bảo vệ" };
            g.Khoi.Add(Hop("Nền", vl, 0, 0, -60, w, d, 100));
            g.Khoi.Add(Khung("Tường trước", vl, 0, 100, w, h, 0, t, (500, 1000, w - 500, 2200)));
            g.Khoi.Add(Khung("Tường sau", vl, 0, 100, w, h, d - t, d, (1100, 1000, w - 1100, 2200)));
            foreach (var x in new[] { 0, w - t })
            {
                Diem3[] V(double a, double c, double b, double e) => new Diem3[] { new(x, a, c), new(x, b, c), new(x, b, e), new(x, a, e) };
                g.Khoi.Add(CanhSketchUp.Keo("Tường bên", vl, V(t, 100, d - t, h), new Diem3(t, 0, 0), new[] { (IEnumerable<Diem3>)V(600, 1000, d - 600, 2200) }));
                g.Khoi.Add(Hop("Kính", VlKinh, x + 45, 590, 990, x + 53, d - 590, 2210));
            }
            g.Khoi.Add(Hop("Kính", VlKinh, 490, 45, 990, w - 490, 53, 2210)); g.Khoi.Add(Hop("Kính", VlKinh, 1090, d - 53, 990, w - 1090, d - 45, 2210));
            g.Khoi.Add(Hop("Mái", VlDiem, -400, -400, h, w + 400, d + 400, h + 180));
            return g;
        });

        private KhuonSk KhuonCay(int kieu) => _c.Lay($"CAY|{kieu}", () =>
        {
            string la = kieu == 2 ? Vl("Lá cây xanh sáng", 122, 152, 78) : Vl("Lá cây xanh đậm", 84, 118, 62), than = Vl("Thân cây", 112, 90, 70);
            double r = 1500 + kieu * 150, c = 2300 + kieu * 200;
            var g = new KhuonSk { Ten = $"Cây bóng mát {kieu}" };
            g.Khoi.Add(CanhSketchUp.Ong("Thân", than, new Diem3(0, 0, -60), new Diem3(0, 0, c + r * 0.6), 180, 8));
            g.Khoi.Add(CanhSketchUp.Cau("Tán", la, new Diem3(0, 0, c + r), r, r, r * 0.95, 0.12, kieu * 7));
            g.Khoi.Add(CanhSketchUp.Cau("Tán", la, new Diem3(r * 0.55, r * 0.25, c + r * 0.65), r * 0.7, r * 0.7, r * 0.6, 0.14, kieu * 7 + 1));
            g.Khoi.Add(CanhSketchUp.Cau("Tán", la, new Diem3(-r * 0.5, -r * 0.35, c + r * 0.8), r * 0.72, r * 0.68, r * 0.6, 0.14, kieu * 7 + 2));
            return g;
        });

        private KhuonSk KhuonBui() => _c.Lay("BUI", () => { var g = new KhuonSk { Ten = "Cây bụi" }; g.Khoi.Add(CanhSketchUp.Cau("Bụi", Vl("Lá cây xanh đậm", 84, 118, 62), new Diem3(0, 0, 330), 620, 560, 430, 0.12, 5)); return g; });

        private KhuonSk KhuonBanh(double r, double rong) => _c.Lay($"BANH|{r:0}|{rong:0}", () =>
        {
            var g = new KhuonSk { Ten = $"Bánh xe R{r:0}" };
            g.Khoi.Add(CanhSketchUp.Ong("Lốp", Vl("Lốp xe", 38, 38, 40), new Diem3(-rong / 2, 0, r), new Diem3(rong / 2, 0, r), 2 * r, 20));
            g.Khoi.Add(CanhSketchUp.Ong("La-zăng", VlInox, new Diem3(-rong / 2 - 8, 0, r), new Diem3(rong / 2 + 8, 0, r), r * 1.15, 12));
            return g;
        });

        /// <summary>Xe con 4,45 m: đầu xe ở y = 0 (quay ra đường), tim xe x = 0.</summary>
        private KhuonSk KhuonXeCon(string ten, int r, int g, int b) => _c.Lay("XECON|" + ten, () =>
        {
            string son = Vl("Sơn xe " + ten, r, g, b), kinh = Vl("Xe – kính sẫm", 40, 50, 58);
            var k = new KhuonSk { Ten = "Xe con " + ten };
            Diem3[] Yz(double x, params (double Y, double Z)[] p) => p.Select(q => new Diem3(x, q.Y, q.Z)).ToArray();
            k.Khoi.Add(CanhSketchUp.Keo("Thân", son, Yz(-890, (60, 280), (4400, 280), (4450, 620), (4380, 940), (3900, 1000), (1150, 960), (180, 820), (0, 560)), new Diem3(1780, 0, 0)));
            List<Diem3> Mb(double x, double y0, double y1, double z) => new() { new(-x, y0, z), new(x, y0, z), new(x, y1, z), new(-x, y1, z) };
            k.Khoi.Add(CanhSketchUp.Noi("Kính", kinh, Mb(810, 1180, 4150, 950), Mb(640, 1950, 3650, 1430)));
            k.Khoi.Add(CanhSketchUp.Noi("Nóc", son, Mb(645, 1930, 3670, 1430), Mb(600, 2000, 3600, 1475)));
            foreach (var x in new[] { -640.0, 640 }) { k.Khoi.Add(Hop("Đèn trước", VlLogo, x - 190, 20, 600, x + 190, 120, 730)); k.Khoi.Add(Hop("Đèn sau", Vl("Đèn sau xe", 170, 30, 28), x - 190, 4390, 720, x + 190, 4460, 860)); }
            foreach (var x in new[] { -800.0, 800 }) foreach (var y in new[] { 830.0, 3560 }) k.Con.Add(new BanSaoSk { Khuon = KhuonBanh(325, 215), Goc = new Diem3(x, y, 0), Ten = "Bánh" });
            return k;
        });

        private const double DaiXeTai = 14900;

        /// <summary>Đầu kéo và công-ten-nơ 40 feet; đầu xe ở y = 0, đuôi ở y = DaiXeTai.</summary>
        private KhuonSk KhuonXeTai() => _c.Lay("XETAI", () =>
        {
            string cabin = Vl("Sơn đầu kéo trắng", 232, 234, 235), cont = Vl("Sơn công-ten-nơ", 40, 92, 138), gam = Vl("Gầm xe", 52, 54, 58), kinh = Vl("Xe – kính sẫm", 40, 50, 58);
            var k = new KhuonSk { Ten = "Xe công-ten-nơ 40 feet" };
            Diem3[] Yz(double x, params (double Y, double Z)[] p) => p.Select(q => new Diem3(x, q.Y, q.Z)).ToArray();
            k.Khoi.Add(CanhSketchUp.Keo("Cabin", cabin, Yz(-1220, (0, 480), (2250, 480), (2250, 3350), (420, 3350), (60, 1950)), new Diem3(2440, 0, 0)));
            k.Khoi.Add(CanhSketchUp.Keo("Kính lái", kinh, Yz(-1080, (67, 2020), (350, 3120), (325, 3126), (42, 2026)), new Diem3(2160, 0, 0)));
            foreach (var x in new[] { -1235.0, 1215 }) k.Khoi.Add(CanhSketchUp.Keo("Kính cửa", kinh, Yz(x, (380, 1950), (1300, 1950), (1300, 2850), (600, 2850)), new Diem3(20, 0, 0)));
            k.Khoi.Add(Hop("Cản trước", gam, -1230, -60, 350, 1230, 20, 800)); k.Khoi.Add(Hop("Ga lăng", gam, -800, -20, 950, 800, 40, 1650));
            foreach (var x in new[] { -950.0, 950 }) k.Khoi.Add(Hop("Đèn", VlLogo, x - 170, -75, 520, x + 170, -50, 680));
            k.Khoi.Add(Hop("Khung gầm", gam, -430, 2000, 850, 430, DaiXeTai - 100, 1120)); k.Khoi.Add(Hop("Sàn moóc", gam, -1200, 2700, 1120, 1200, DaiXeTai, 1240));
            k.Khoi.Add(Hop("Công-ten-nơ", cont, -1200, DaiXeTai - 12192, 1240, 1200, DaiXeTai, 3830));
            var gan = _c.Lay("GANCONT", () => { var s = new KhuonSk { Ten = "Gân công-ten-nơ" }; s.Khoi.Add(Hop("Gân", cont, -1225, 0, 1380, 1225, 110, 3700)); return s; });
            for (int i = 0; i < 40; i++) k.Con.Add(new BanSaoSk { Khuon = gan, Goc = new Diem3(0, DaiXeTai - 12192 + 150 + i * 300, 0), Ten = "Gân" });
            foreach (var x in new[] { -1030.0, 1030 }) foreach (var y in new[] { 1100.0, 3300, 4550, 11200, 12450, 13700 }) k.Con.Add(new BanSaoSk { Khuon = KhuonBanh(500, y < 2000 ? 300 : 420), Goc = new Diem3(x, y, 0), Ten = "Bánh" });
            return k;
        });

        /// <summary>Người dạng hình cắt phẳng cao 1,7 m, tự quay về phía người xem trong SketchUp.</summary>
        private KhuonSk KhuonNguoi(int kieu) => _c.Lay($"NGUOI|{kieu}", () =>
        {
            var (r, g, b) = kieu switch { 0 => (52, 86, 128), 1 => (196, 110, 52), _ => (92, 96, 102) };
            string ao = Vl($"Áo {(kieu == 0 ? "xanh" : kieu == 1 ? "cam" : "ghi")}", r, g, b), quan = Vl("Quần sẫm", 48, 52, 62), da = Vl("Da", 214, 172, 140), mu = Vl("Mũ bảo hộ", 238, 206, 70);
            var k = new KhuonSk { Ten = $"Người {kieu + 1}", QuayTheoMat = true, MoTa = "Người minh hoạ, tự quay về phía người xem." };
            void P(string ten, string vl, params (double X, double Z)[] p) => k.Khoi.Add(CanhSketchUp.Keo(ten, vl, p.Select(q => new Diem3(q.X, -12, q.Z)), new Diem3(0, 24, 0)));
            P("Quần", quan, (-150, 0), (-35, 0), (-5, 700), (5, 700), (50, 0), (165, 0), (150, 880), (-145, 880));
            P("Áo", ao, (-145, 880), (150, 880), (155, 1120), (215, 860), (270, 880), (225, 1330), (150, 1430), (-150, 1430), (-225, 1330), (-270, 880), (-215, 860), (-155, 1120));
            P("Cổ", da, (-45, 1430), (45, 1430), (45, 1490), (-45, 1490));
            k.Khoi.Add(CanhSketchUp.Ong("Đầu", da, new Diem3(0, -12, 1580), new Diem3(0, 12, 1580), 200, 16));
            if (kieu != 2) P("Mũ", mu, (-125, 1600), (125, 1600), (105, 1665), (55, 1705), (-55, 1705), (-105, 1665));
            return k;
        });

        // ───────────────────────── góc nhìn, nắng ─────────────────────────

        private void DatGocNhin()
        {
            var n = _m.KienTruc.Nen;
            if (n.XMax <= n.XMin) return;
            var (goc, ux, uy, W, D) = HeTien();
            double H = Math.Max(_m.KienTruc.Mai.DinhMai, 5000), L = Math.Max(W, D);
            Diem3 P(double x, double y, double z) => goc + ux * x + uy * y + Diem3.TrucZ * z;
            var nhan = new HashSet<string>(_c.BanSao.Select(b => b.Nhan));
            void Them(string ten, Diem3 mat, Diem3 dich, double fov, params string[] an) => _c.GocNhin.Add(new GocNhinSk(ten, mat, dich, fov, an.Where(nhan.Contains).ToArray()));
            // Khoảng lùi để thấy trọn mặt tiền rộng W với góc mở ngang chừng 1,6 lần góc mở đứng.
            double lui = Math.Max(SanTruoc + DaiCo + 12000, W * 0.95);
            Them("1 Mặt tiền", P(W * 0.5, -lui, H * 0.75), P(W * 0.5, 0, H * 0.4), 40);
            Them("2 Phối cảnh góc", P(W + Math.Min(L * 0.35, 32000) + 4000, -Math.Max(26000, L * 0.42), H * 1.1 + 1500), P(W * 0.62, D * 0.18, H * 0.35), 42);
            Them("3 Toàn cảnh từ trên", P(W + L * 0.55, -L * 0.75 - 12000, L * 0.62 + 10000), P(W * 0.5, D * 0.38, 0), 40);
            Them("4 Ngang tầm mắt", P(W * 0.5 + 2500, -SanTruoc - 1500, 1650), P(W * 0.44, 0, H * 0.36), 52);
            Them("5 Góc sau", P(-Math.Min(L * 0.3, 26000), D + Math.Min(L * 0.38, 30000), H * 1.5), P(W * 0.4, D * 0.7, H * 0.3), 42);
            double xT = (n.XMin + n.XMax) / 2, yT = (n.YMin + n.YMax) / 2;
            var tamNha = new Diem3(xT, yT, 0); var gocTrong = tamNha - uy * (Math.Abs(uy.X) * (n.XMax - n.XMin) + Math.Abs(uy.Y) * (n.YMax - n.YMin)) * 0.44 + ux * (Math.Abs(ux.X) * (n.XMax - n.XMin) + Math.Abs(ux.Y) * (n.YMax - n.YMin)) * 0.12;
            Them("6 Bên trong", gocTrong + Diem3.TrucZ * 1700, tamNha + uy * D * 0.3 + Diem3.TrucZ * 2300, 60);
            Them("7 Bỏ mái nhìn xuống", P(W + L * 0.35, -L * 0.45, L * 0.75 + H), P(W * 0.5, D * 0.42, 0), 40, "Tôn mái", "Xà gồ", "Kèo, dầm mái", "Cửa trời", "Thoát nước mái", "Giằng");

            // Nắng chiếu vào mặt tiền theo hướng thật: phương vị mặt tiền so với hướng bắc của phương án.
            double lech = _m.KienTruc.HuongBac, bac = (360 - lech % 360) % 360;
            double phuongVi = (Math.Atan2(_raTien.X, _raTien.Y) * 180 / Math.PI + lech + 720) % 360;
            _c.Nang = phuongVi < 45 || phuongVi >= 315 ? (6, 9.5, bac) : phuongVi < 135 ? (12, 9, bac) : phuongVi < 225 ? (12, 10, bac) : (12, 15, bac);
        }
    }
}
