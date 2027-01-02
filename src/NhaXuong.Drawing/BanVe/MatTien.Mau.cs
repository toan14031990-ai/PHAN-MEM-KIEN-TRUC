using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Hai mẫu mặt tiền: vách kính viền màu chữ L ngược và khung có chân chéo.</summary>
    public sealed partial class MatTien
    {
        /// <summary>Mảng tường mặt tiền từ A đến B: các lỗ cửa, cửa xe, cửa chính, các ô vách kính và chỗ vướng ống nước.</summary>
        private sealed record Mang(double A, double B, double ZSan, double ZXay, bool TheoX, List<O> Lo, List<O> Xe, O? Chinh, MatDungChuan Md, Func<double, double, double> DinhThap, bool CoLoiVao, List<O> Kinh, List<ChuLogo> Chu, List<double> San)
        {
            /// <summary>Phía bên phải khi đứng ngoài đường nhìn vào: +1 là phía S lớn.</summary>
            public int Phai(Diem2 ra) => TheoX ? (ra.Y < 0 ? 1 : -1) : (ra.X < 0 ? -1 : 1);
            public double VuotCua(O xe) => Md.VuotCua(CoLoiVao && xe == Chinh);
            public double DinhMaiHien(O xe) => Md.Canopy ? xe.Z1 + Md.CanopyCachCua + Md.CanopyCao : xe.Z1;
        }

        /// <summary>Bề rộng chân viền ở góc nhà, mẫu vách kính.</summary>
        public double RongChan { get; private set; } = 800;
        /// <summary>Diện tích nền ốp (đã trừ cửa), mm².</summary>
        public double DienTichNen { get; private set; }

        /// <summary>Phần nền nằm sau chân chéo, là tam giác nối tiếp <see cref="Nen"/>: (S, Z) chân, đỉnh; null = không có.</summary>
        public ((double S, double Z) Duoi, (double S, double Z) Tren)? MepNenCheo { get; private set; }

        private static double TruCua(O nen, IEnumerable<O> lo) => nen.Rong * nen.Cao - lo.Where(q => q.Cat(nen)).Sum(q => (Math.Min(q.S1, nen.S1) - Math.Max(q.S0, nen.S0)) * (Math.Min(q.Z1, nen.Z1) - Math.Max(q.Z0, nen.Z0)));

        private static MatTien? VachKinh(Mang g, string truc, Diem2 ra)
        {
            if (g.Kinh.Count == 0) return null;
            // Chân viền ở góc bên phải khi đứng ngoài đường nhìn vào.
            int ben = g.Phai(ra);
            double moDau = Math.Min(g.Kinh.Min(q => q.S0), g.Lo.Min(q => q.S0)), moCuoi = Math.Max(g.Kinh.Max(q => q.S1), g.Lo.Max(q => q.S1));
            double cho = ben < 0 ? moDau - g.A : g.B - moCuoi;
            double rongChan = Math.Floor(Math.Min(800, cho - 80) / 10) * 10;
            if (rongChan < 350) return null;
            double c0 = ben < 0 ? g.A : Math.Max(g.A + 300, moDau - 250), c1 = ben > 0 ? g.B : Math.Min(g.B - 300, moCuoi + 250);
            double zKinh = Math.Max(g.Kinh.Max(q => q.Z1) + 150, g.Xe.Select(q => g.DinhMaiHien(q) + 100).DefaultIfEmpty(0).Max());
            double zDinh = zKinh + VienKinhCao;
            if (zDinh > g.DinhThap(c0, c1) - 100) return null;
            var mt = new MatTien { Truc = truc, Ra = ra, Mau = MauMatTien.VachKinh, Ben = ben, RongChan = rongChan, Khung = new O(c0, c1, g.ZSan, zDinh) };
            mt.Nen = new O(ben < 0 ? c0 + rongChan : c0, ben > 0 ? c1 - rongChan : c1, 0, zKinh);
            mt.DienTichNen = TruCua(mt.Nen, g.Lo);

            mt.ThemTru(g, mt.Nen.S0, mt.Nen.S1, zKinh);

            // Nhà nhiều tầng: vạch màu chạy ngang ở mỗi sàn tầng, ngắt ở mái hiên và trụ.
            foreach (double z in g.San)
            {
                var v = new O(mt.Nen.S0, mt.Nen.S1, z - VachSanCao, z);
                if (v.Z0 < mt.Nen.Z0 + 300 || v.Z1 > mt.Nen.Z1 - 300 || g.Lo.Any(q => q.Cat(v, 20))) continue;
                var ngat = g.Xe.Where(q => g.DinhMaiHien(q) > v.Z0 && q.Z0 < v.Z1).Select(q => (q.S0 - g.VuotCua(q), q.S1 + g.VuotCua(q))).ToList();
                ngat.AddRange(mt.Tru.Where(t => t.Cat(v)).Select(t => (t.S0, t.S1)));
                foreach (var (s0, s1) in Bu(v.S0, v.S1, ngat)) if (s1 - s0 > 300) mt.Vach.Add(v with { S0 = s0, S1 = s1 });
            }

            mt.ThemNapDo(g);

            // Lam đứng giữa hai cột kính cạnh nhau, chạy suốt chiều cao vách kính.
            var cacCot = g.Kinh.Select(q => (q.S0, q.S1)).Distinct().OrderBy(q => q.S0).ToList();
            if (g.San.Count > 0)
                for (int i = 0; i + 1 < cacCot.Count; i++)
                {
                    double s = (cacCot[i].S1 + cacCot[i + 1].S0) / 2, ho = cacCot[i + 1].S0 - cacCot[i].S1;
                    var lam = new O(s - LamRong / 2, s + LamRong / 2, 0, zKinh);
                    if (ho < 400 || ho > 2500 || g.Lo.Any(q => q.Cat(lam, 50)) || mt.Tru.Any(q => q.Cat(lam, 200)) || g.Xe.Any(q => q.S0 - g.VuotCua(q) < s && q.S1 + g.VuotCua(q) > s)) continue;
                    mt.Lam.Add(lam);
                }

            // Logo trên dải tường phẳng phía trên viền, sát góc bên phải.
            mt.ChoLogo(g.Chu, (ben > 0 ? g.B : g.A) - ben * LogoCachGoc, zDinh + 200, (s0, s1) => g.DinhThap(s0, s1) - 250, (c1 - c0) * 0.6, g.Lo, 200, giuaCao: true, canh: ben);
            return mt;
        }

        /// <summary>Trụ ốp đá hai bên cửa chính, trong khoảng [s0, s1]: chạy hết chiều cao tới viền (zVien); vướng cửa tầng trên thì chỉ tới mái đón.</summary>
        private void ThemTru(Mang g, double s0, double s1, double zVien)
        {
            if (g.Chinh is not { } ch || !g.Md.Canopy) return;
            foreach (int phia in new[] { -1, 1 })
                foreach (double z in g.CoLoiVao ? new[] { zVien, g.DinhMaiHien(ch) + 40 } : new[] { g.DinhMaiHien(ch) + 40 })
                {
                    double a = phia < 0 ? ch.S0 - 100 - TruRong : ch.S1 + 100;
                    var tr = new O(a, a + TruRong, g.ZSan, z);
                    if (tr.S0 < s0 || tr.S1 > s1 || g.Lo.Any(q => q.Cat(tr, 40))) continue;
                    Tru.Add(tr); break;
                }
        }

        /// <summary>Mẫu tháp góc: dải mái ngang cao, tháp nhô ít nhất trên dải mái và trên đỉnh tường, độ nhô khỏi tường, bước mạch tấm alu trên tháp, bước lam ngang, độ xiên đầu lam (ngang/cao).</summary>
        public const double DaiMaiCao = 450, ThapVuot = 900, ThapVuotMai = 500, ThapNho = 600, MachThap = 1600;
        private const double BuocLamNgang = 200, XienLamNgang = 0.4, DutBang = 2500;

        /// <summary>Tháp ốp alu ở góc nhà cao hơn mái, dải mái ngang chạy suốt mặt tiền, kính nối dải đứng cạnh tháp với băng ngang trên cao, lam ngang ở mảng tường giữa.</summary>
        private static MatTien? ThapGoc(Mang g, string truc, Diem2 ra, double raDau, double raCuoi)
        {
            // Dải kính đứng sát tháp cho biết tháp ở góc nào (kính tạo ở BoTriKienTruc.KinhThapGoc).
            int ben = 0; O dai = default;
            foreach (int b in new[] { g.Phai(ra), -g.Phai(ra) })
            {
                var ngoai = g.Kinh.OrderByDescending(q => b > 0 ? q.S1 : -q.S0).ThenBy(q => q.Rong).Take(1).ToList();
                if (ngoai.Count == 0 || ngoai[0].Rong > 1700) continue;
                double cho = b > 0 ? g.B - ngoai[0].S1 : ngoai[0].S0 - g.A;
                if (cho < 900 || cho > 3000 || g.Lo.Any(q => b > 0 ? q.S1 > ngoai[0].S1 + 1 : q.S0 < ngoai[0].S0 - 1)) continue;
                (ben, dai) = (b, ngoai[0]); break;
            }
            if (ben == 0) return null;
            bool LaDai(O q) => Math.Abs(q.S0 - dai.S0) < 1 && Math.Abs(q.S1 - dai.S1) < 1;
            // Băng ngang: các hàng kính cùng cao độ với một ô của dải đứng, không kể kính sát nền.
            var bang = g.Kinh.Where(q => !LaDai(q) && g.Kinh.Any(d => LaDai(d) && Math.Abs(d.Z0 - q.Z0) < 1 && Math.Abs(d.Z1 - q.Z1) < 1)).GroupBy(q => Math.Round(q.Z0)).OrderByDescending(q => q.Key).ToList();
            if (bang.Count == 0) return null;
            double zKinh = g.Kinh.Max(q => q.Z1), z0 = Math.Max(zKinh + 150, g.Xe.Select(q => g.DinhMaiHien(q) + 100).DefaultIfEmpty(0).Max()), z1 = z0 + DaiMaiCao;
            if (z1 > g.DinhThap(g.A, g.B) - 50) return null;
            double s0 = g.A - raDau, s1 = g.B + raCuoi, thap = ben > 0 ? s1 - dai.S1 - 50 : dai.S0 - s0 - 50; // tới mặt ngoài tường hai bên
            double zThap = Math.Max(z1 + ThapVuot, (ben > 0 ? g.DinhThap(g.B - thap, g.B) : g.DinhThap(g.A, g.A + thap)) + ThapVuotMai);
            var mt = new MatTien { Truc = truc, Ra = ra, Mau = MauMatTien.ThapGoc, Ben = ben, RongChan = thap, ZDaiMai = z1, Khung = new O(s0, s1, g.ZSan, zThap) };
            // Nền kính tối nối các ô: dải đứng, rồi mỗi hàng băng ngang tới sát dải đứng.
            var dung = new O(dai.S0 - 50, dai.S1 + 50, g.Kinh.Where(LaDai).Min(q => q.Z0) - 50, zKinh + 50);
            // Băng ngang đứt ở chỗ cửa xe cao che mất ô kính.
            var ngang = new List<O>();
            foreach (var h in bang)
            {
                double h0 = h.Min(q => q.Z0), h1 = h.Max(q => q.Z1); var o = h.Select(q => (q.S0, q.S1)).Append((S0: dung.S0, S1: dung.S1)).OrderBy(q => q.S0).ToList();
                double dau = o[0].S0, cuoi = o[0].S1;
                foreach (var (q0, q1) in o.Skip(1).Append((double.MaxValue, 0)))
                {
                    if (q0 - cuoi < DutBang) { cuoi = Math.Max(cuoi, q1); continue; }
                    // Phần nằm trong dải đứng thì bỏ, dải đứng đã có nền riêng.
                    double n0 = ben > 0 ? dau - 50 : Math.Max(dung.S1, dau - 50), n1 = ben > 0 ? Math.Min(dung.S0, cuoi + 50) : cuoi + 50;
                    if (n1 - n0 > 100) ngang.Add(new O(n0, n1, h0 - 50, h1 + 50));
                    (dau, cuoi) = (q0, q1);
                }
            }
            double bangThap = ngang.Min(q => q.Z0);
            mt.Nen = ngang[0]; mt.NenThem.AddRange(ngang.Skip(1)); mt.NenThem.Add(dung);
            mt.DienTichNen = mt.CacNen.Sum(n => TruCua(n, g.Lo));
            mt.ThemTru(g, ben > 0 ? g.A + 300 : dung.S1, ben > 0 ? dung.S0 : g.B - 300, bangThap - 100);

            // Nắp đố ngang của băng kính chạy liền qua khoảng giữa các ô.
            foreach (var n in ngang)
            {
                var h = g.Kinh.First(q => q.Z0 > n.Z0 && q.Z1 < n.Z1 && q.Cat(n));
                double zd = HinhDungCoSo.ChiaVachKinh(h.Rong, h.Cao).ZDo;
                foreach (double z in zd > 0 ? new[] { h.Z0, h.Z0 + zd, h.Z1 } : new[] { h.Z0, h.Z1 })
                    foreach (var (d0, d1) in Bu(n.S0, n.S1, g.Lo.Concat(mt.Tru).Where(q => q.Z0 < z + 25 && q.Z1 > z - 25).Select(q => (q.S0, q.S1)).ToList()))
                        if (d1 - d0 > 150) mt.Do.Add(new O(d0, d1, z - 25, z + 25));
            }

            // Lam ngang ở mảng tường dưới băng kính thấp nhất, từ dải kính đứng chạy vào khoảng 60 % mặt tiền; vướng cửa, mái đón, trụ thì dừng trước đó.
            double lz1 = bangThap - 250;
            var tranh = g.Lo.Where(q => !LaDai(q)).Concat(mt.Tru).Concat(g.Xe.Select(q => new O(q.S0 - g.VuotCua(q), q.S1 + g.VuotCua(q), q.Z0, g.DinhMaiHien(q)))).ToList();
            double goc = ben > 0 ? dung.S0 : dung.S1, dich = ben > 0 ? g.A : g.B;
            O? vungLam = null;
            foreach (int so in new[] { 6, 5, 4, 3 })
            {
                double lz0 = lz1 - (so - 1) * BuocLamNgang - LamRong; if (lz0 < Math.Max(g.ZXay, 0) + 300) continue;
                double mep = goc + (dich - goc) * 0.6;
                foreach (var q in tranh.Where(q => q.Z0 < lz1 + 150 && q.Z1 > lz0 - 150)) if (ben > 0 ? q.S1 > mep && q.S0 < goc : q.S0 < mep && q.S1 > goc) mep = ben > 0 ? q.S1 + 300 : q.S0 - 300;
                double dai1 = (goc - mep) * ben; if (dai1 < 2500 || vungLam is { } cu && dai1 < cu.Rong * 1.5) continue;
                vungLam = new O(Math.Min(goc, mep), Math.Max(goc, mep), lz0, lz1);
            }
            if (vungLam is { } vl)
                for (double z = vl.Z0; z < vl.Z1; z += BuocLamNgang)
                {
                    double xien = (vl.Z1 - LamRong - z) * XienLamNgang; // đầu lam xiên: thanh trên cùng dài nhất
                    mt.LamNgang.Add(ben > 0 ? new O(vl.S0 + xien, vl.S1, z, z + LamRong) : new O(vl.S0, vl.S1 - xien, z, z + LamRong));
                }

            // Logo: trên dải mái ngang phía tháp nếu tường hồi còn chỗ, không thì ở mảng tường giữa phía không có lam.
            double canhLogo = ben > 0 ? g.B - thap - 600 : g.A + thap + 600;
            if (mt.ChoLogo(g.Chu, (g.A + g.B) / 2, z1 + 250, (s0, s1) => g.DinhThap(s0, s1) - 350, (g.B - g.A) * 0.5, g.Lo, 200, true, 800)
                || mt.ChoLogo(g.Chu, canhLogo, z1 + 200, (s0, s1) => g.DinhThap(s0, s1) - 250, (g.B - g.A) * 0.5, g.Lo, 200, true, 800, ben)) return mt;
            var can = tranh.Concat(mt.LamNgang).Concat(mt.CacNen).ToList();
            foreach (double tl in new[] { 0.2, 0.3, 0.4, 0.5, 0.15 })
                if (mt.ChoLogo(g.Chu, dich + (goc - dich) * tl, Math.Max(g.ZXay, 0) + 1200, (_, _) => bangThap - 200, Math.Abs(goc - dich) * 2 * tl - 700, can, 200, true, 500)) return mt;
            mt.ChoLogo(g.Chu, canhLogo, z1 + 150, (s0, s1) => g.DinhThap(s0, s1) - 200, (g.B - g.A) * 0.5, g.Lo, 200, true, 0, ben);
            return mt;
        }

        /// <summary>Mẫu full kính: viền nhôm đỉnh, viền hai bên, độ nhô.</summary>
        public const double VienFullCao = 300, VienFullBen = 150, VienFullNho = 200;
        /// <summary>Chỗ gắn thanh treo mái đón (tim S), ở hai trục cột cạnh cửa chính; mẫu full kính.</summary>
        public List<double> NeoTreo { get; } = new();

        /// <summary>goc0, goc1: bề dày tường hông ở hai góc nhà, viền phủ luôn cho hết bề ngang nhà.
        /// Vách kính phủ kín mặt tiền: các ô kính thật nối bằng kính ốp cùng màu, viền nhôm mảnh quanh mép, lam đứng ở từng trục cột, logo góc phải phía trên hàng kính trên cùng.</summary>
        private static MatTien? FullKinh(Mang g, string truc, Diem2 ra, double haDinh, double goc0, double goc1)
        {
            if (g.Kinh.Count == 0) return null;
            double zDinh = g.DinhThap(g.A, g.B) - haDinh, zKinh = g.Kinh.Max(q => q.Z1);
            double ben = Math.Floor(Math.Min(VienFullBen, Math.Min(g.Lo.Min(q => q.S0) - g.A, g.B - g.Lo.Max(q => q.S1)) - 20) / 10) * 10;
            if (ben < 50 || zDinh - VienFullCao < Math.Max(g.Lo.Max(q => q.Z1), g.Xe.Select(g.DinhMaiHien).DefaultIfEmpty(0).Max()) + 20) return null;
            int phai = g.Phai(ra);
            var mt = new MatTien { Truc = truc, Ra = ra, Mau = MauMatTien.FullKinh, Ben = phai, RongChan = ben + Math.Max(goc0, goc1), Khung = new O(g.A - goc0, g.B + goc1, g.ZSan, zDinh) };
            mt.Nen = new O(g.A + ben, g.B - ben, 0, zDinh - VienFullCao);
            mt.DienTichNen = TruCua(mt.Nen, g.Lo);
            mt.LogoTrongKhung = mt.ChoLogo(g.Chu, (phai > 0 ? g.B : g.A) - phai * LogoCachGoc, zKinh + 150, (_, _) => mt.Nen.Z1 - 150, (g.B - g.A) * 0.5, g.Lo, 100, giuaCao: true, canh: phai);
            mt.ThemNapDo(g);

            // Lam đứng ở từng trục cột, giữa hai ô kính cạnh nhau; gặp mái đón thì ngắt vừa bề dày mái, chạm cả mặt trên và mặt dưới; gặp logo thì dừng dưới logo.
            var o = g.Lo.Select(q => (q.S0, q.S1)).OrderBy(q => q.S0).ToList();
            for (int i = 0; i + 1 < o.Count; i++)
            {
                double s0 = o.Take(i + 1).Max(q => q.S1), s1 = o[i + 1].S0; if (s1 - s0 < 250 || s1 - s0 > 2500) continue;
                double s = (s0 + s1) / 2, z1 = mt.Nen.Z1;
                if (mt.Logo is { } lg && s + 200 > lg.S0 && s - 200 < lg.S1) z1 = lg.Z0 - 300;
                var mai = g.Xe.Where(q => g.Md.Canopy && q.S0 - g.VuotCua(q) < s + 200 && q.S1 + g.VuotCua(q) > s - 200).Select(q =>
                {
                    double tren = g.Lo.Where(x => x.Z0 > q.Z1 && x.S0 < q.S1 + g.VuotCua(q) && x.S1 > q.S0 - g.VuotCua(q)).Select(x => x.Z0).DefaultIfEmpty(double.MaxValue).Min(), z = PhuKienMau.ZMaiFullKinh(q.Z1, tren, g.Md);
                    return (z, z + g.Md.CanopyCao);
                }).ToList();
                foreach (var (a, b) in Bu(0, z1, mai)) if (b - a > 600) mt.Lam.Add(new O(s - LamRong / 2, s + LamRong / 2, a, b));
                // Hai trục cột sát cửa chính nhất.
                if (g.Chinh is { } ch && g.CoLoiVao && (s < ch.S0 || s > ch.S1 && mt.NeoTreo.All(q => q < ch.S1))) { if (s < ch.S0) mt.NeoTreo.Clear(); mt.NeoTreo.Add(s); }
            }
            return mt;
        }

        /// <summary>Nắp đố: nối tiếp đố của các ô kính, chạy kín phần kính ốp.</summary>
        private void ThemNapDo(Mang g)
        {
            const double nua = 25;
            var che = g.Lo.Concat(Tru).Concat(Vach).Concat(Logo is { } lg && LogoTrongKhung ? new[] { new O(lg.S0 - 150, lg.S1 + 150, lg.Z0 - 150, lg.Z1 + 150) } : Array.Empty<O>()).ToList();
            void Dung(double s, double d0, double d1) { if (s > Nen.S0 + 60 && s < Nen.S1 - 60) foreach (var (z0, z1) in Bu(d0, d1, che.Where(q => q.S0 < s + nua && q.S1 > s - nua).Select(q => (q.Z0, q.Z1)).ToList())) if (z1 - z0 > 150) Do.Add(new O(s - nua, s + nua, z0, z1)); }
            void Ngang(double z) { if (z > Nen.Z0 + 60 && z < Nen.Z1 - 60) foreach (var (s0, s1) in Bu(Nen.S0, Nen.S1, che.Where(q => q.Z0 < z + nua && q.Z1 > z - nua).Select(q => (q.S0, q.S1)).ToList())) if (s1 - s0 > 150) Do.Add(new O(s0, s1, z - nua, z + nua)); }
            if (Mau == MauMatTien.FullKinh)
                // Đố của mỗi ô chạy tiếp lên tới ô phía trên; ô dưới cùng thì chạy cả xuống nền.
                foreach (var o in g.Kinh)
                {
                    var cungCot = g.Kinh.Where(q => q.S0 < o.S1 - 100 && q.S1 > o.S0 + 100).ToList();
                    double zTren = cungCot.Where(q => q.Z0 >= o.Z1 - 1).Select(q => q.Z0).DefaultIfEmpty(Nen.Z1).Min(); bool day = !cungCot.Any(q => q.Z1 <= o.Z0 + 1);
                    int n = HinhDungCoSo.ChiaVachKinh(o.Rong, o.Cao).SoO;
                    for (int i = 0; i <= n; i++) { Dung(o.S0 + o.Rong * i / n, o.Z1, zTren); if (day) Dung(o.S0 + o.Rong * i / n, Nen.Z0, o.Z0); }
                }
            else foreach (var cot in g.Kinh.GroupBy(q => (Math.Round(q.S0), Math.Round(q.S1))).Select(q => q.First()))
            {
                int n = HinhDungCoSo.ChiaVachKinh(cot.Rong, cot.Cao).SoO;
                for (int i = 0; i <= n; i++) Dung(cot.S0 + cot.Rong * i / n, Nen.Z0, Nen.Z1);
            }
            foreach (var hang in g.Kinh.GroupBy(q => (Math.Round(q.Z0), Math.Round(q.Z1))).Select(q => q.First()))
            {
                double zd = HinhDungCoSo.ChiaVachKinh(hang.Rong, hang.Cao).ZDo;
                foreach (double z in zd > 0 ? new[] { hang.Z0, hang.Z0 + zd, hang.Z1 } : new[] { hang.Z0, hang.Z1 }) Ngang(z);
            }
            if (Mau != MauMatTien.FullKinh) return;
            // Mảng kính ốp cao phía trên hàng kính trên cùng: thêm đố ngang cách đều.
            double z0 = g.Kinh.Max(q => q.Z1), cao = Nen.Z1 - z0; int so = (int)Math.Round(cao / 1300);
            for (int i = 1; i < so; i++) Ngang(z0 + cao * i / so);
        }

        private const double LogoCachGoc = 1500;

        /// <summary>Đặt logo quanh tim s (canh = 0) hoặc có mép phía canh (±1) ở s, từ z0 đến đỉnh; false = không đủ chỗ hoặc người dùng bỏ logo.</summary>
        private bool ChoLogo(List<ChuLogo> chu, double s, double z0, Func<double, double, double> dinh, double rongToiDa, IReadOnlyCollection<O> tranh, double ho, bool giuaCao = false, double caoMin = 0, int canh = 0)
        {
            var q = ChuLogo.Chon(chu, CaoLogo.Where(h => h >= caoMin), (h, w) =>
            {
                if (w > rongToiDa) return null;
                double tam = s - canh * w / 2, z1 = dinh(tam - w / 2, tam + w / 2);
                for (double z = giuaCao ? (z0 + z1 - h) / 2 : z1 - h; z >= z0; z -= 100)
                {
                    var o = new O(tam - w / 2, tam + w / 2, z, z + h);
                    if (!tranh.Any(t => t.Cat(o, ho))) return o;
                }
                return null;
            });
            if (q is not { } k) return false;
            (Logo, HinhLogo) = (k.O, k.Hinh); return true;
        }

        private static MatTien? MangCheo(Mang g, string truc, Diem2 ra)
        {
            if (g.Chinh is not { } ch) return null;
            double zDinh = g.DinhThap(g.A + 600, g.B - 600);
            MatTien? tot = null;
            // Cột cửa chính: cửa xe và các ô kính ngay phía trên.
            var cot = g.Lo.Where(q => q.S1 > ch.S0 && q.S0 < ch.S1).ToList(); double cot0 = cot.Min(q => q.S0), cot1 = cot.Max(q => q.S1);
            foreach (int ben in new[] { -1, 1 })
            {
                // Khoảng tường trống phía chân chéo.
                double trong = ben < 0 ? cot0 - g.Lo.Where(q => q.S1 <= cot0).Select(q => q.S1 + 250).DefaultIfEmpty(g.A + 500).Max() : g.Lo.Where(q => q.S0 >= cot1).Select(q => q.S0 - 250).DefaultIfEmpty(g.B - 500).Min() - cot1;
                double trongKia = ben < 0 ? g.Lo.Where(q => q.S0 >= cot1).Select(q => q.S0).DefaultIfEmpty(g.B).Min() - cot1 : cot0 - g.Lo.Where(q => q.S1 <= cot0).Select(q => q.S1).DefaultIfEmpty(g.A).Max();
                if (trongKia < VienRong + 300) continue;
                // Chân chéo đứng sát cửa ở dưới, ngả ra ngoài ở trên.
                double nga = Math.Min(trong - ChanCheoRong - 250, (zDinh - g.ZSan) * 0.55);
                if (nga < 1200) continue;
                double hoKia = Math.Min(400, (trongKia - VienRong) / 2);
                double ngoai = ben < 0 ? cot0 - 250 - ChanCheoRong - nga : cot1 + 250 + ChanCheoRong + nga, kia = ben < 0 ? cot1 + hoKia + VienRong : cot0 - hoKia - VienRong;
                double s0 = Math.Min(ngoai, kia), s1 = Math.Max(ngoai, kia), zd = g.DinhThap(s0, s1) - 50;
                if (zd - VienRong < g.DinhMaiHien(ch) + 100 || zd - VienRong < cot.Max(q => q.Z1) + 50) continue;
                var mt = new MatTien { Truc = truc, Ra = ra, Mau = MauMatTien.MangCheo, Ben = ben, Khung = new O(s0, s1, g.ZSan, zd) };
                mt.Nga = nga * (zd - g.ZSan) / Math.Max(1, zDinh - g.ZSan);
                if (ben < 0) mt.Khung = mt.Khung with { S0 = cot0 - 250 - ChanCheoRong - mt.Nga }; else mt.Khung = mt.Khung with { S1 = cot1 + 250 + ChanCheoRong + mt.Nga };
                if (tot == null || mt.Nga > tot.Nga + 1) tot = mt;
            }
            if (tot == null) return null;
            double z0 = Math.Max(g.ZXay, 0), t = tot.Khung.Z1 - VienRong;
            double Trong(double z) => tot.Ben < 0 ? tot.Chan(-1, z).S1 : tot.Chan(1, z).S0; // mép trong chân chéo
            double sd = Trong(z0), st = Trong(t), doc = (st - sd) / (t - z0);
            tot.Nen = tot.Ben < 0 ? new O(sd, tot.Chan(1, z0).S0, z0, t) : new O(tot.Chan(-1, z0).S1, sd, z0, t);
            tot.MepNenCheo = ((sd, z0), (st, t));
            tot.DienTichNen = TruCua(tot.Nen, g.Lo) + Math.Abs(st - sd) * (t - z0) / 2;
            // Lam chéo song song chân chéo, từ mép chân vào tới cột cửa.
            double gioiHan = tot.Ben < 0 ? cot0 - 200 : cot1 + 200; int h = -tot.Ben;
            for (int k = 1; k <= 12; k++)
            {
                double a = st + h * k * LamCheoBuoc, z = t; // điểm trên cùng của lam
                if ((gioiHan - a) * h < 300) break;
                double zDuoi = Math.Max(z0 + 100, t + (gioiHan - a) / doc);
                if (t - zDuoi < 700) break;
                tot.LamCheo.Add((a + doc * (zDuoi - t), zDuoi, a, z));
            }
            return tot;
        }

        /// <summary>Logo của mẫu mảng chéo: dải tường trên hàng cửa cao nhất, sát góc bên phải; hết chỗ thì trong khung phía trên cửa, rồi mảng tường trống bên cạnh.</summary>
        private void DatLogo(Mang g)
        {
            int phai = g.Phai(Ra); double mep = (phai > 0 ? g.B : g.A) - phai * LogoCachGoc, tu = phai > 0 ? Khung.S1 : Khung.S0, rongPhai = Math.Abs(mep - tu) - 600;
            var benPhai = g.Lo.Concat(DaiOp).Where(q => phai > 0 ? q.S1 > tu : q.S0 < tu).ToList();
            if (rongPhai > 3500 && ChoLogo(g.Chu, mep, Math.Max(benPhai.Select(q => q.Z1).DefaultIfEmpty(0).Max(), Math.Max(g.ZXay, 0)) + 300, (s0, s1) => g.DinhThap(s0, s1) - 450, rongPhai, benPhai, 150, giuaCao: true, caoMin: 900, canh: phai)) return;
            var o = g.Lo.Where(q => q.S1 > Nen.S0 && q.S0 < Nen.S1).ToList();
            double z0 = Math.Max(o.Select(q => q.Z1).DefaultIfEmpty(0).Max(), g.Chinh is { } ch ? g.DinhMaiHien(ch) : 0) + 200;
            // Trong khung mà quá thấp thì mái hiên che mất chữ khi nhìn từ dưới đất: ưu tiên tường bên cạnh.
            bool TrongKhung(double caoMin) => LogoTrongKhung = ChoLogo(g.Chu, (Nen.S0 + Nen.S1) / 2, z0, (_, _) => Khung.Z1 - VienRong - 200, Nen.Rong - 300, g.Lo, 100, true, caoMin);
            if (!TrongKhung(800))
            {
                var tranh = g.Lo.Concat(DaiOp).Concat(Vach).ToList();
                foreach (var (a, b) in new[] { (g.A + 350, Khung.S0), (Khung.S1, g.B - 350) }.OrderByDescending(q => q.Item2 - q.Item1))
                    if (Logo == null && b - a > 3500) ChoLogo(g.Chu, (a + b) / 2, Math.Max(g.ZXay, 0) + 1200, (s0, s1) => g.DinhThap(s0, s1) - 450, (b - a) * 0.85, tranh, 150);
                if (Logo == null) TrongKhung(0);
            }
            // Lam không chạy qua chữ.
            if (LogoTrongKhung && Logo is { } l) LamCheo.RemoveAll(q => Enumerable.Range(0, 11).Any(i => { double s = q.S0 + (q.S1 - q.S0) * i / 10, z = q.Z0 + (q.Z1 - q.Z0) * i / 10; return s > l.S0 - 200 && s < l.S1 + 200 && z > l.Z0 - 100 && z < l.Z1 + 100; }));
        }
    }
}
