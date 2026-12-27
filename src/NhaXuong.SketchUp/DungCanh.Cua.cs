using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;

namespace NhaXuong.SketchUp
{
    /// <summary>Cửa: khung, đố, cánh, kính, nan đặt đúng các nét của mặt đứng và tờ chi tiết cửa (HinhDungCoSo.NetCuaDung).
    /// Hệ cục bộ: x theo bề rộng (trái sang phải khi đứng ngoài nhìn vào), y vào trong nhà, z lên; gốc ở góc dưới trái lỗ cửa, trên tim tường.</summary>
    public sealed partial class DungCanh
    {
        private const double DayKinh = 8;

        private void Cua(Cua3D c)
        {
            var y = new Diem3(c.PhapTuyenTrong.X, c.PhapTuyenTrong.Y, 0).DonVi;
            var x = y.Cheo(Diem3.TrucZ);
            bool leTrai = c.BanLeBenTrai;
            var k = _c.Lay($"CUA|{c.KyHieu}|{c.LoaiCua}|{c.Rong:0.#}|{c.Cao:0.#}|{c.DayTuong:0.#}|{c.HaiCanh}|{leTrai}|{c.HuongMo}|{c.SoO}|{c.VatLieu}", () => KhuonCua(c, leTrai));
            _c.Dat(k, "Cửa", $"{c.KyHieu} {c.ViTri}", new Diem3(c.Tam.X, c.Tam.Y, c.ZBau) - x * (c.Rong / 2), x, y);
        }

        private KhuonSk KhuonCua(Cua3D c, bool leTrai)
        {
            string loai = c.LoaiCua switch
            {
                LoaiCua.CuaCuon => "Cửa cuốn", LoaiCua.CuaTruot => "Cửa trượt", LoaiCua.CuaThoatHiem => "Cửa thoát hiểm",
                LoaiCua.CuaSo => "Cửa sổ", LoaiCua.Louver => "Cửa chớp", _ => c.HaiCanh ? "Cửa đi 2 cánh" : "Cửa đi 1 cánh",
            };
            var k = new KhuonSk { Ten = $"{loai} {c.KyHieu} {c.Rong:0}x{c.Cao:0}", MoTa = c.VatLieu };
            double b = c.Rong, h = c.Cao, day = Math.Max(c.DayTuong, 5);
            switch (c.LoaiCua)
            {
                case LoaiCua.CuaCuon: CuaCuon(k, b, h, day); break;
                case LoaiCua.Louver: CuaChop(k, b, h); break;
                case LoaiCua.CuaSo when c.VatLieu.StartsWith("Vách kính mặt tiền", StringComparison.Ordinal): VachKinh(k, b, h, LoiVaoTrenCao.LaVatLieu(c.VatLieu)); break;
                case LoaiCua.CuaSo: CuaSo(k, b, h, LoiVaoTrenCao.LaVatLieu(c.VatLieu), c.SoO); break;
                case LoaiCua.CuaTruot: CuaTruot(k, b, h); break;
                default: CuaDi(k, c, leTrai); break;
            }
            return k;
        }

        /// <summary>Khung chữ nhật rỗng trong mặt phẳng xz, dày từ y0 đến y1.</summary>
        private static KhoiSk Khung(string ten, string vl, double x0, double z0, double x1, double z1, double y0, double y1, params (double X0, double Z0, double X1, double Z1)[] lo)
        {
            Diem3[] V(double a, double c, double b, double d) => new Diem3[] { new(a, y0, c), new(b, y0, c), new(b, y0, d), new(a, y0, d) };
            return CanhSketchUp.Keo(ten, vl, V(x0, z0, x1, z1), new Diem3(0, y1 - y0, 0), lo.Where(l => l.X1 - l.X0 > 1 && l.Z1 - l.Z0 > 1).Select(l => (IEnumerable<Diem3>)V(l.X0, l.Z0, l.X1, l.Z1)));
        }
        private static KhoiSk Hop(string ten, string vl, double x0, double y0, double z0, double x1, double y1, double z1) => CanhSketchUp.Hop(ten, vl, x0, y0, z0, x1, y1, z1);
        /// <summary>Tấm kính ăn vào khung 10 mm mỗi phía.</summary>
        private KhoiSk Kinh(double x0, double z0, double x1, double z1, double y = 0) => Hop("Kính", VlKinh, x0 - 10, y - DayKinh / 2, z0 - 10, x1 + 10, y + DayKinh / 2, z1 + 10);

        private void CuaCuon(KhuonSk k, double b, double h, double day)
        {
            // Nan bước 150 như mặt đứng; thân cửa, ray dẫn hướng, hộp cuốn ở mặt trong tường.
            double y0 = day / 2, yNan = y0 + 40;
            var nan = _c.Lay($"NAN|{b:0.#}", () =>
            {
                var n = new KhuonSk { Ten = $"Nan cửa cuốn dài {b:0}" };
                double a = -60, l = b + 120;
                n.Khoi.Add(CanhSketchUp.Keo("Nan", VlCuaCuon, new Diem3[] { new(a, 10, 0), new(a, -4, 0), new(a, -14, 25), new(a, -14, 125), new(a, -4, 150), new(a, 10, 150) }, new Diem3(l, 0, 0)));
                n.Khoi[0].AnNet = true;
                return n;
            });
            int so = (int)Math.Ceiling(h / 150 - 1e-6);
            for (int i = 0; i < so; i++) k.Con.Add(new BanSaoSk { Khuon = nan, Goc = new Diem3(0, yNan, i * 150), Ten = $"Nan {i + 1}" });
            // Khung bao che khe giữa mặt ngoài tường và thân cửa (tôn mỏng hơn tường xây nên hở nếu không có khung).
            k.Khoi.Add(CanhSketchUp.Keo("Khung bao", VlThepSon, new Diem3[] { new(0, -day / 2 - 30, 0), new(30, -day / 2 - 30, 0), new(30, -day / 2 - 30, h - 30), new(b - 30, -day / 2 - 30, h - 30), new(b - 30, -day / 2 - 30, 0), new(b, -day / 2 - 30, 0), new(b, -day / 2 - 30, h), new(0, -day / 2 - 30, h) }, new Diem3(0, day + 54, 0)));
            k.Khoi.Add(Hop("Thanh đáy", VlThepSon, -60, yNan - 25, 0, b + 60, yNan - 15, 80));
            foreach (var x in new[] { -110.0, b + 60 }) k.Khoi.Add(Hop("Ray dẫn hướng", VlThepSon, x, y0, 0, x + 50, y0 + 90, h));
            k.Khoi.Add(Hop("Hộp cuốn", VlThepSon, -150, y0, h, b + 150, y0 + 450, h + 450));
        }

        private void CuaChop(KhuonSk k, double b, double h)
        {
            const double d = 50;
            bool doi = b >= 1800; double g = b / 2;
            var o = doi ? new[] { (d, d, g - 25, h - d), (g + 25, d, b - d, h - d) } : new[] { (d, d, b - d, h - d) };
            k.Khoi.Add(Khung("Khung chớp", VlNhom, 0, 0, b, h, -d, d, o));
            foreach (var (x0, _, x1, _) in o)
            {
                double l = x1 - x0;
                var la = _c.Lay($"LA|{l:0.#}", () =>
                {
                    var n = new KhuonSk { Ten = $"Lá chớp dài {l:0}" };
                    n.Khoi.Add(CanhSketchUp.Keo("Lá chớp", VlNhom, new Diem3[] { new(0, -40, 0), new(0, -40, 3), new(0, 40, 73), new(0, 40, 70) }, new Diem3(l, 0, 0)));
                n.Khoi[0].AnNet = true;
                    return n;
                });
                int i = 0;
                for (double z = 60; z + 75 < h - d; z += 100) k.Con.Add(new BanSaoSk { Khuon = la, Goc = new Diem3(x0, 0, z), Ten = $"Lá {++i}" });
            }
        }

        /// <summary>Vách kính mặt tiền, chia ô như mặt đứng.</summary>
        private void VachKinh(KhuonSk k, double b, double h, bool loiVao)
        {
            var (n, zd) = HinhDungCoSo.ChiaVachKinh(b, h);
            var hang = zd > 0 ? new[] { (50.0, zd - 25), (zd + 25, h - 50) } : new[] { (50.0, h - 50) };
            var o = Enumerable.Range(0, n).SelectMany(i => hang.Select(q => (i == 0 ? 50 : b * i / n + 25, q.Item1, i == n - 1 ? b - 50 : b * (i + 1) / n - 25, q.Item2))).ToArray();
            k.Khoi.Add(Khung("Khung bao", VlNhom, 0, 0, b, h, -60, 60, o));
            var mo = LoiVaoTrenCao.OMo(b, h, true); if (loiVao) CanhLoiVao(k, mo.X0, mo.Z0, mo.X1, mo.Z1, VlKinhTien);
            foreach (var (x0, z0, x1, z1) in o.Where(q => !loiVao || Math.Abs(q.Item1 - mo.X0) > 1 || q.Item2 > mo.Z0 + 1)) k.Khoi.Add(Hop("Kính", VlKinhTien, x0 - 10, -DayKinh / 2, z0 - 10, x1 + 10, DayKinh / 2, z1 + 10));
        }

        private void CuaSo(KhuonSk k, double b, double h, bool loiVao, int soO)
        {
            const double t = 50; // nửa bề dày khung bao
            double f = b / 3000;
            if (soO > 0)
            {
                // Người dùng chọn số ô: các ô kính bằng nhau, cao suốt cửa.
                double ez = Math.Min(50, h / 20); var o = LoiVaoTrenCao.CacOKinh(b, soO).Select(q => (q.X0, ez, q.X1, h - ez)).ToArray();
                k.Khoi.Add(Khung("Khung bao", VlNhom, 0, 0, b, h, -t, t, o));
                for (int i = 0; i < soO; i++)
                    if (loiVao && i == soO / 2) CanhLoiVao(k, o[i].Item1, ez, o[i].Item3, h - ez); else k.Khoi.Add(Kinh(o[i].Item1, ez, o[i].Item3, h - ez));
                return;
            }
            if (b >= 1800 && h >= 1600)
            {
                // Hai ô bên và ô thoáng trên cố định, ô giữa hai cánh lùa.
                double z0 = 50, z1 = h - 650, zt = h - 600, z2 = h - 50, a = 775 * f, e = 2225 * f, m = (a + e) / 2;
                var giua = new[] { (50.0, 725 * f), (a, e), (2275 * f, b - 50) };
                k.Khoi.Add(Khung("Khung bao", VlNhom, 0, 0, b, h, -t, t, giua.Select(o => (o.Item1, z0, o.Item2, z1)).Concat(giua.Select(o => (o.Item1, zt, o.Item2, z2))).ToArray()));
                foreach (var i in new[] { 0, 2 }) k.Khoi.Add(Kinh(giua[i].Item1, z0, giua[i].Item2, z1));
                foreach (var o in giua) k.Khoi.Add(Kinh(o.Item1, zt, o.Item2, z2));
                if (loiVao) { var o = LoiVaoTrenCao.OMo(b, h, false); CanhLoiVao(k, o.X0, o.Z0, o.X1, o.Z1); return; }
                Canh(k, "Cánh lùa trái", a, z0, m + 30, z1, a + 60, m - 30, -20);
                Canh(k, "Cánh lùa phải", m - 30, z0, e, z1, m + 30, e - 60, 20);
                foreach (var (x, y) in new[] { (m - 15, -42.0), (m + 15, 42.0) }) k.Khoi.Add(Hop("Tay nắm", VlInox, x - 8, y - 6, (z0 + z1) / 2 - 80, x + 8, y + 6, (z0 + z1) / 2 + 80));
            }
            else if (b >= 1800)
            {
                // Ba ô: hai bên cố định, ô giữa cánh lật.
                var o = new[] { (50 * f, 50.0, 950 * f, h - 50), (1000 * f, 50.0, 2000 * f, h - 50), (2050 * f, 50.0, 2950 * f, h - 50) };
                k.Khoi.Add(Khung("Khung bao", VlNhom, 0, 0, b, h, -t, t, o));
                foreach (var i in new[] { 0, 2 }) k.Khoi.Add(Kinh(o[i].Item1, o[i].Item2, o[i].Item3, o[i].Item4));
                Canh(k, "Cánh lật", 1000 * f, 50, 2000 * f, h - 50, 1060 * f, 1940 * f, 0);
            }
            else
            {
                if (loiVao) { k.Khoi.Add(Khung("Khung bao", VlNhom, 0, 0, b, h, -t, t, (50, 50, b - 50, h - 50))); CanhLoiVao(k, 50, 50, b - 50, h - 50); return; }
                double e = Math.Min(60, b / 10); int n = Math.Max(1, (int)Math.Round(b / 900));
                var o = Enumerable.Range(0, n).Select(i => (i == 0 ? e : b * i / n + 20, e, i == n - 1 ? b - e : b * (i + 1) / n - 20, h - e)).ToArray();
                k.Khoi.Add(Khung("Khung bao", VlNhom, 0, 0, b, h, -t, t, o));
                foreach (var (x0, z0, x1, z1) in o) k.Khoi.Add(Kinh(x0, z0, x1, z1));
            }
        }

        /// <summary>Cánh mở quay của lối vào từ trên cao (QCVN 06:2022/BXD, 6.3.3): mặt ngoài mỗi cánh dán tam giác đều đỏ cạnh 300, mặt trong biển nền trắng chữ đỏ, chữ cao trên 25 mm.</summary>
        private void CanhLoiVao(KhuonSk k, double x0, double z0, double x1, double z1, string? kinh = null)
        {
            int n = HinhDungCoSo.SoCanhLoiVao(x1 - x0); double r = (x1 - x0) / n, zTay = (z0 + z1) / 2; string vlDo = Vl("Chữ đỏ biển báo", 200, 28, 32);
            for (int i = 0; i < n; i++)
            {
                double a = x0 + r * i, b = a + r, m = (a + b) / 2, z = z0 + (z1 - z0) * 0.62; const double canh = 300, cao = canh * 0.8660254;
                Canh(k, n == 1 ? "Cánh mở quay" : $"Cánh mở quay {i + 1}", a, z0, b, z1, a + 60, b - 60, 0, kinh);
                k.Khoi.Add(CanhSketchUp.Keo("Tam giác đỏ lối vào từ trên cao", vlDo, new Diem3[] { new(m - canh / 2, -DayKinh / 2, z - cao / 2), new(m + canh / 2, -DayKinh / 2, z - cao / 2), new(m, -DayKinh / 2, z + cao / 2) }, new Diem3(0, -3, 0)));
                k.Con.Add(new BanSaoSk { Khuon = _c.Lay("BIENLOIVAO", BienLoiVao), Goc = new Diem3(m, DayKinh / 2, z0 + 60 + (z1 - z0 - 120) * 0.24), Ten = "Biển lối vào từ trên cao" });
                foreach (double y in new[] { -30.0, 30 }) k.Khoi.Add(Hop("Tay nắm", VlInox, (i == 0 ? b : a) + (i == 0 ? -38 : 22), y - 8, zTay - 80, (i == 0 ? b : a) + (i == 0 ? -22 : 38), y + 8, zTay + 80));
            }
        }

        /// <summary>Biển 470 × 170 dán mặt trong cánh, đọc từ trong nhà. Gốc ở tim biển trên mặt kính.</summary>
        private KhuonSk BienLoiVao()
        {
            var g = new KhuonSk { Ten = "Biển lối vào từ trên cao 470x170" }; string vlDo = Vl("Chữ đỏ biển báo", 200, 28, 32); const double w = 470, h = 170;
            g.Khoi.Add(Hop("Mặt biển", Vl("Biển báo nền trắng phản quang", 248, 248, 246), -w / 2, 0, -h / 2, w / 2, 2, h / 2));
            int i = 0;
            foreach (var dong in HinhDungCoSo.ChuLoiVao)
            {
                var chu = ChuLogo.Dong(dong); double cao = Math.Min(48, (w - 40) / chu.TyLe), x0 = cao * chu.TyLe / 2, z = 14 - 70 * i++;
                foreach (var (vien, lo) in chu.CacManh)
                {
                    Diem3[] V(List<(double X, double Y)> d) => d.Select(q => new Diem3(x0 - q.X * cao, 2, z + q.Y * cao)).ToArray();
                    g.Khoi.Add(CanhSketchUp.Keo("Chữ", vlDo, V(vien), new Diem3(0, 1, 0), lo.Select(v => (IEnumerable<Diem3>)V(v))));
                }
            }
            return g;
        }

        /// <summary>Cánh kính: khung cánh trên dưới 60, kính ở giữa.</summary>
        private void Canh(KhuonSk k, string ten, double x0, double z0, double x1, double z1, double kx0, double kx1, double y, string? kinh = null)
        {
            k.Khoi.Add(Khung(ten, VlNhomCanh, x0 + 2, z0 + 2, x1 - 2, z1 - 2, y - 18, y + 18, (kx0, z0 + 60, kx1, z1 - 60)));
            k.Khoi.Add(kinh == null ? Kinh(kx0, z0 + 60, kx1, z1 - 60, y) : Hop("Kính", kinh, kx0 - 10, y - DayKinh / 2, z0 + 50, kx1 + 10, y + DayKinh / 2, z1 - 50));
        }

        private void CuaTruot(KhuonSk k, double b, double h)
        {
            double e = Math.Min(60, b / 10), m = b / 2;
            KhungCuaDi(k, b, h, e, VlThepSon);
            int i = 0;
            foreach (var (x0, x1, y) in new[] { (e, m + 30, -28.0), (m - 30, b - e, 28.0) })
            {
                double z1 = h - e - 2, g = (z1 + 5) / 2;
                string ten = i++ == 0 ? "Cánh trượt trái" : "Cánh trượt phải";
                k.Khoi.Add(Khung(ten, VlThepSon, x0 + 2, 5, x1 - 2, z1, y - 25, y + 25, (x0 + 62, 65, x1 - 62, g - 30), (x0 + 62, g + 30, x1 - 62, z1 - 60)));
                k.Khoi.Add(Hop("Tôn bọc cánh", VlCuaThep, x0 + 60, y - 4, 60, x1 - 60, y + 4, z1 - 58));
                double xt = i == 1 ? x1 - 32 : x0 + 32, yt = y < 0 ? y - 33 : y + 33;
                k.Khoi.Add(Hop("Tay nắm", VlInox, xt - 12, yt - 8, 900, xt + 12, yt + 8, 1200));
            }
        }

        private static void KhungCuaDi(KhuonSk k, double b, double h, double e, string vl) =>
            k.Khoi.Add(CanhSketchUp.Keo("Khung bao", vl, new Diem3[] { new(0, -55, 0), new(e, -55, 0), new(e, -55, h - e), new(b - e, -55, h - e), new(b - e, -55, 0), new(b, -55, 0), new(b, -55, h), new(0, -55, h) }, new Diem3(0, 110, 0)));

        private void CuaDi(KhuonSk k, Cua3D c, bool leTrai)
        {
            double b = c.Rong, h = c.Cao, e = Math.Min(60, b / 10), m = b / 2, z0 = 8, z1 = h - e - 3;
            bool thoat = c.LoaiCua == LoaiCua.CuaThoatHiem;
            bool Co(string chu) => c.VatLieu.IndexOf(chu, StringComparison.OrdinalIgnoreCase) >= 0;
            bool kinh = Co("kính"), go = Co("cửa gỗ") || Co("cửa đi gỗ"), nhua = Co("uPVC");
            string vlCanh = go ? VlCuaGo : nhua ? VlCuaNhua : VlCuaThep;
            double yLe = c.HuongMo == HuongMoCua.RaNgoai ? -30 : 30; // bản lề ở phía cánh mở ra
            KhungCuaDi(k, b, h, e, kinh ? VlNhom : vlCanh);
            var canh = c.HaiCanh ? new[] { (e + 3, m - 2, true), (m + 2, b - e - 3, false) } : new[] { (e + 3, b - e - 3, leTrai) };
            foreach (var (x0, x1, trai) in canh)
            {
                double xt = trai ? x1 - 50 : x0 + 50, xb = trai ? x0 : x1; // mép khoá, mép bản lề
                if (kinh)
                {
                    double r = Math.Min(80, (x1 - x0) / 5);
                    k.Khoi.Add(Khung("Khung cánh", VlNhomCanh, x0, z0, x1, z1, -22, 22, (x0 + r, z0 + 120, x1 - r, z1 - r)));
                    k.Khoi.Add(Kinh(x0 + r, z0 + 120, x1 - r, z1 - r));
                }
                else k.Khoi.Add(Hop(go ? "Cánh gỗ" : nhua ? "Cánh nhựa" : "Cánh thép", vlCanh, x0, -25, z0, x1, 25, z1));
                foreach (var z in new[] { 250, h / 2, h - 300 }) k.Khoi.Add(CanhSketchUp.Ong("Bản lề", VlInox, new Diem3(xb, yLe, z - 50), new Diem3(xb, yLe, z + 50), 16, 8));
                if (thoat)
                {
                    // Thanh đẩy ở phía trong nhà, cao 1000 như tờ chi tiết cửa.
                    k.Khoi.Add(Hop("Thanh đẩy thoát hiểm", VlInox, x0 + 60, 60, 980, x1 - 60, 85, 1020));
                    foreach (var x in new[] { x0 + 60, x1 - 110 }) k.Khoi.Add(Hop("Hộp khoá", VlInox, x, 25, 960, x + 50, 60, 1040));
                }
                else
                    foreach (int s in new[] { -1, 1 })
                    {
                        k.Khoi.Add(Hop("Ốp khoá", VlInox, xt - 20, s * 22, 920, xt + 20, s * 30, 1100));
                        k.Khoi.Add(Hop("Tay nắm", VlInox, xt, s * 45, 1000, xt + (trai ? -120 : 120), s * 60, 1020));
                        k.Khoi.Add(Hop("Cổ tay nắm", VlInox, xt - 10, s * 30, 1000, xt + 10, s * 45, 1020));
                    }
            }
        }
    }
}
