using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BanVe;

namespace NhaXuong.SketchUp
{
    /// <summary>Sân đường trong tường rào: đường nội bộ chạy quanh nhà, bó vỉa, thảm cỏ, vỉa hè, vạch kẻ, bãi đỗ xe chữa cháy, cột cờ, nhà để xe, đèn.
    /// Hệ mặt tiền: x sang phải, y vào trong nhà, gốc ở góc trước bên trái vùng nhà, z tính từ cốt sân.</summary>
    public sealed partial class DungCanh
    {
        /// <summary>Đường nội bộ rộng 7 m (hai làn); dải trước nhà từ mặt tiền đến mép đường; mặt nhựa cao hơn sân bê tông một chút để hai mặt không trùng nhau.</summary>
        private const double RongDuong = 7000, DaiTruoc = 6000, CaoNhua = 20, CaoVia = 140, RongVia = 150, CaoCo = 160;
        /// <summary>QCVN 06:2022/BXD: bãi đỗ xe chữa cháy rộng ít nhất 6 m (Bảng 14); mép đường cách tường không quá 5 m với nhà có chiều cao PCCC dưới 12 m (6.2.2.3).</summary>
        private const double RongBaiChuaChay = 6000, CachTuongToiDa = 5000;

        /// <summary>Chiều dài bãi đỗ xe chữa cháy theo Bảng 16 QCVN 06:2022/BXD (Sửa đổi 1:2023), nhà nhóm F5 không có sprinkler; khối tích m3, chu vi và kết quả m.</summary>
        internal static double DaiBaiChuaChay(double khoiTich, double chuVi) =>
            khoiTich <= 28400 ? Math.Max(15, chuVi / 6) : khoiTich <= 56800 ? chuVi / 4 : khoiTich <= 85200 ? chuVi / 2 : khoiTich <= 113600 ? chuVi * 3 / 4 : chuVi;

        private readonly record struct Dinh(double X, double Y, double R = 0, bool Via = true);

        /// <summary>Đa giác bo góc; đỉnh lồi bán kính giảm, đỉnh lõm bán kính tăng khi lùi vào trong <paramref name="lui"/> ở các cạnh có bó vỉa. Via của một đỉnh là cạnh từ đỉnh đó đến đỉnh sau.</summary>
        private static List<Diem3> BoGoc(IReadOnlyList<Dinh> v, double lui)
        {
            int n = v.Count; double dt = 0;
            for (int i = 0; i < n; i++) { var a = v[i]; var b = v[(i + 1) % n]; dt += a.X * b.Y - b.X * a.Y; }
            int chieu = dt > 0 ? 1 : -1; var kq = new List<Diem3>();
            Diem3 Huong(int i) => (new Diem3(v[(i + 1) % n].X, v[(i + 1) % n].Y, 0) - new Diem3(v[i].X, v[i].Y, 0)).DonVi;
            for (int i = 0; i < n; i++)
            {
                int t = (i + n - 1) % n; var d1 = Huong(t); var d2 = Huong(i);
                double s1 = v[t].Via ? lui : 0, s2 = v[i].Via ? lui : 0;
                // Các cạnh kề nhau vuông góc: dời đỉnh theo hai pháp tuyến vào trong.
                var n1 = Diem3.TrucZ.Cheo(d1) * chieu; var n2 = Diem3.TrucZ.Cheo(d2) * chieu;
                var p = new Diem3(v[i].X, v[i].Y, 0) + n1 * s1 + n2 * s2;
                bool loi = (d1.X * d2.Y - d1.Y * d2.X) * chieu > 0;
                // Đảo hẹp thì bán kính nhỏ lại cho hai góc kề nhau không chờm lên nhau.
                double ngan = Math.Min(Math.Abs(v[i].X - v[t].X) + Math.Abs(v[i].Y - v[t].Y), Math.Abs(v[(i + 1) % n].X - v[i].X) + Math.Abs(v[(i + 1) % n].Y - v[i].Y)), rr = Math.Min(v[i].R, ngan * 0.48);
                double r = rr <= 0 ? 0 : loi ? Math.Max(0, rr - lui) : rr + lui;
                if (r < 1) { kq.Add(p); continue; }
                var tam = p - d1 * r + d2 * r; const int so = 8;
                for (int k = 0; k <= so; k++) { double g = Math.PI / 2 * k / so; kq.Add(tam - d2 * (r * Math.Cos(g)) + d1 * (r * Math.Sin(g))); }
            }
            return kq;
        }

        /// <summary>Sân đường trong hàng rào. <paramref name="vao"/>: tim cổng; x0, x1, y0, y1: phạm vi đất.</summary>
        private void SanDuong(Func<double, double, double, Diem3> P, Diem3 ux, Diem3 uy, double W, double D, double vao, double x0, double x1, double y0, double y1)
        {
            string duong = VlBo("Đường nhựa", "duongNhua"), co = VlBo("Cỏ", "co"), vien = Vl("Bó vỉa bê tông", 206, 206, 200), lat = Vl("Vỉa hè lát gạch", 188, 178, 164), son = Vl("Vạch sơn đường", 240, 240, 236), sonVang = Vl("Vạch sơn đường vàng", 236, 184, 40);
            void Dat(KhuonSk k, string ten, double x, double y, double z = 0, bool ngang = false) => _c.Dat(k, NhanCanhQuan, ten, P(x, y, z), ngang ? uy : ux, ngang ? -ux : uy);
            void Tam(string ten, string vl, double a0, double b0, double a1, double b1, double z0, double z1)
            {
                if (a1 - a0 < 50 || b1 - b0 < 50) return;
                var k = new KhuonSk { Ten = ten }; k.Khoi.Add(Hop(ten, vl, 0, 0, 0, a1 - a0, b1 - b0, z1 - z0)); Dat(_c.Gop(k), ten, a0, b0, z0);
            }
            void Dao(string ten, string vl, double caoMat, double z, params Dinh[] v)
            {
                var goc = new Diem3(v[0].X, v[0].Y, 0); var k = new KhuonSk { Ten = ten };
                k.Khoi.Add(CanhSketchUp.Keo("Bó vỉa", vien, BoGoc(v, 0).Select(p => p - goc), Diem3.TrucZ * CaoVia));
                k.Khoi.Add(CanhSketchUp.Keo(ten, vl, BoGoc(v, RongVia).Select(p => p - goc), Diem3.TrucZ * caoMat));
                Dat(_c.Gop(k), ten, goc.X, goc.Y, z);
            }
            void Son(string ten, string vl, double a0, double b0, double a1, double b1) => Tam(ten, vl, a0, b0, a1, b1, CaoNhua, CaoNhua + 5);
            void DutDoc(double x, double b0, double b1) { for (double y = b0; y + 1500 <= b1; y += 4500) Son("Vạch tim đường nội bộ", son, x - 60, y, x + 60, y + 1500); }
            void DutNgang(double y, double a0, double a1) { for (double x = a0; x + 1500 <= a1; x += 4500) Son("Vạch tim đường nội bộ", son, x, y - 60, x + 1500, y + 60); }

            // Dải giữa tường và đường: hẹp vừa đủ để mép bãi đỗ xe chữa cháy cách tường không quá 5 m, kể cả khi ram dốc nhô ra khỏi tường.
            var nen = _m.KienTruc.Nen; var goc0 = P(0, 0, 0);
            (double A, double B) Theo(Diem3 u) { double a = (new Diem3(nen.XMin, nen.YMin, 0) - goc0).Nhan(u), b = (new Diem3(nen.XMax, nen.YMax, 0) - goc0).Nhan(u); return (Math.Min(a, b), Math.Max(a, b)); }
            var (tx0, tx1) = Theo(ux); var (_, ty1) = Theo(uy);
            double Dai(double nho) => Math.Max(2000, Math.Min(4000, CachTuongToiDa - 200 - nho));
            double dT = -Dai(tx0), dP = W + Dai(W - tx1), dS = D + Dai(D - ty1);   // mép trong của đường bên trái, phải, sau
            double nT = dT - RongDuong, nP = dP + RongDuong, nS = dS + RongDuong;    // mép ngoài
            double nTr = -DaiTruoc - RongDuong;                                      // mép ngoài đường trước nhà
            const double nuaCong = RongCong / 2, rNgoai = 7000, rTrong = 3500, rCong = 5000;

            // Mặt đường: một lớp nhựa quanh nhà, các đảo cỏ và vỉa hè đặt lên trên.
            const double hep = 300; // mặt nhựa thụt vào dưới thảm cỏ sát tường rào
            Tam("Đường nội bộ", duong, x0 + hep, y0, x1 - hep, -DaiTruoc, -100, CaoNhua); Tam("Đường nội bộ", duong, x0 + hep, dS, x1 - hep, y1 - hep, -100, CaoNhua);
            Tam("Đường nội bộ", duong, x0 + hep, -DaiTruoc, dT, dS, -100, CaoNhua); Tam("Đường nội bộ", duong, dP, -DaiTruoc, x1 - hep, dS, -100, CaoNhua);
            // Góc bo của các đảo quanh nhà lộ mặt sân bên dưới: lót nhựa cho liền mặt đường.
            foreach (var (x, y) in new[] { (dT, -DaiTruoc), (dP - rTrong, -DaiTruoc), (dT, dS - rTrong), (dP - rTrong, dS - rTrong) }) Tam("Đường nội bộ", duong, x, y, x + rTrong, y + rTrong, 5, CaoNhua);

            // Bãi đỗ xe con: ô vuông góc với đường trước nhà, bên phải cổng.
            const double oRong = 2500, oDai = 5300;
            double oTu = vao + nuaCong + 9000; int soO = (int)Math.Min(12, Math.Floor((nP - RongDuong - 1500 - oTu) / oRong)); if (soO < 3) soO = 0;
            double oDen = oTu + soO * oRong;

            // Đảo ngoài: thảm cỏ từ hai bên cổng vòng ra sát tường rào.
            var v1 = new List<Dinh> { new(vao + nuaCong, y0), new(vao + nuaCong, nTr, rCong) };
            if (soO > 0) v1.AddRange(new Dinh[] { new(oTu, nTr, 1000), new(oTu, nTr - oDai), new(oDen, nTr - oDai), new(oDen, nTr, 1000) });
            v1.AddRange(new Dinh[] { new(nP, nTr, rNgoai), new(nP, nS, rNgoai), new(nT, nS, rNgoai), new(nT, nTr, rNgoai), new(vao - nuaCong, nTr, rCong), new(vao - nuaCong, y0, 0, false), new(x0, y0, 0, false), new(x0, y1, 0, false), new(x1, y1, 0, false), new(x1, y0, 0, false) });
            Dao("Thảm cỏ", co, CaoCo, 0, v1.ToArray());

            // Sân lát quanh nhà bảo vệ và cổng phụ.
            double xBv = vao - nuaCong - DaiBienCong - DaiNhaBaoVe;
            Tam("Sân nhà bảo vệ", lat, xBv - 900, y0, vao - nuaCong - RongVia, y0 + 5400, CaoCo, CaoCo + 15);

            // Đảo quanh nhà: chừa lối vào cửa chính và đường xe vào các cửa cuốn.
            Diem3 Ve(double x, double y) => P(x, y, 0);
            var cuaXe = _m.KienTruc.Cua.Where(c => c.LaCuaXe && c.Tang == 1 && c.Tuong != null).ToList();
            List<(double A, double B)> Ho(Diem3 ra, Diem3 doc) => cuaXe.Where(c => new Diem3(c.PhapTuyenTrong.X, c.PhapTuyenTrong.Y, 0).Nhan(ra) < -0.9).Select(c => { double s = (new Diem3(c.Tam.X, c.Tam.Y, 0) - goc0).Nhan(doc); return (s - c.Rong / 2 - 1200, s + c.Rong / 2 + 1200); }).OrderBy(q => q.Item1).ToList();
            static List<(double A, double B, bool DauHo, bool CuoiHo)> Con(double a, double b, List<(double A, double B)> ho)
            {
                var kq = new List<(double, double, bool, bool)>(); double t = a; bool dau = false;
                foreach (var (p, q) in ho) { if (q <= t) continue; if (p >= b) break; if (p - t > 600) kq.Add((t, p, dau, true)); t = Math.Max(t, q); dau = true; }
                if (b - t > 600) kq.Add((t, b, dau, false));
                return kq;
            }
            const double rHo = 1000, vh = 1200;
            var hoTruoc = Ho(-uy, ux);
            var loiVao = _m.KienTruc.GopLoiVao(); bool loiTruoc = loiVao != null && new Diem3(loiVao.PhapTuyenTrong.X, loiVao.PhapTuyenTrong.Y, 0).Nhan(uy) > 0.9;
            if (loiTruoc)
            {
                double s = (new Diem3(loiVao!.Tam.X, loiVao.Tam.Y, 0) - goc0).Nhan(ux), nua = loiVao.Rong / 2 + 2600;
                hoTruoc = hoTruoc.Append((s - nua, s + nua)).OrderBy(q => q.Item1).ToList();
                Tam("Sân đón lát đá", Vl("Sân đón lát đá", 172, 166, 156), s - nua, -DaiTruoc, s + nua, 0, 0, CaoNhua + 5);
            }
            var hoSau = Ho(uy, ux);
            // Dốc xe lên tầng chạy dọc hông nhà: chừa thảm cỏ ở đầu có chân dốc.
            bool docTrai = false, docPhai = false;
            if (_m.KienTruc.NhieuTang?.DocXe is { } dx && Math.Abs(uy.X) > 0.5)
            {
                var chan = dx.Doan.SelectMany(d => new[] { (X: d.X0, Z: d.ZTai(d.X0)), (X: d.X1, Z: d.ZTai(d.X1)) }).OrderBy(q => q.Z).First();
                double a = (new Diem3(chan.X, dx.Y0, 0) - goc0).Nhan(ux), b = (new Diem3(chan.X, dx.Y1, 0) - goc0).Nhan(ux), y = (new Diem3(chan.X, dx.Y0, 0) - goc0).Nhan(uy);
                var h = (Math.Min(a, b) - 300, Math.Max(a, b) + 300);
                if (y < D / 2) hoTruoc = hoTruoc.Append(h).OrderBy(q => q.Item1).ToList(); else hoSau = hoSau.Append(h).OrderBy(q => q.Item1).ToList();
                if ((a + b) / 2 < W / 2) docTrai = true; else docPhai = true;
            }
            // Vỉa hè sát chân tường, trên mặt thảm cỏ.
            void ViaHe(double a0, double b0, double a1, double b1) => Tam("Vỉa hè quanh nhà", lat, a0, b0, a1, b1, CaoCo, CaoCo + 15);
            foreach (var (a, b, dau, cuoi) in Con(dT, dP, hoTruoc))
            {
                Dao("Thảm cỏ quanh nhà", co, CaoCo, 0, new(a, -DaiTruoc, dau ? rHo : rTrong), new(b, -DaiTruoc, cuoi ? rHo : rTrong, cuoi || b >= dP - 1), new(b, 0, 0, false), new(a, 0, 0, dau || a <= dT + 1));
                ViaHe(Math.Max(a + (dau ? RongVia : 0), 0), -vh, Math.Min(b - (cuoi ? RongVia : 0), W), 0);
            }
            foreach (var (a, b, dau, cuoi) in Con(dT, dP, hoSau))
            {
                Dao("Thảm cỏ quanh nhà", co, CaoCo, 0, new(b, dS, cuoi ? rHo : rTrong), new(a, dS, dau ? rHo : rTrong), new(a, D, 0, false), new(b, D));
                ViaHe(Math.Max(a + (dau ? RongVia : 0), 0), D, Math.Min(b - (cuoi ? RongVia : 0), W), D + vh);
            }
            foreach (int ben in new[] { -1, 1 })
                foreach (var (a, b, dau, cuoi) in Con(0, D, Ho(ux * ben, uy)))
                {
                    double ngoai = ben < 0 ? dT : dP, trong = ben < 0 ? 0 : W;
                    Dao("Thảm cỏ quanh nhà", co, CaoCo, 0, new(ngoai, a, dau ? rHo : 0), new(ngoai, b, cuoi ? rHo : 0, cuoi), new(trong, b, 0, false), new(trong, a, 0, dau));
                    if (!(ben < 0 ? docTrai : docPhai)) ViaHe(ben < 0 ? -vh : W, a + (dau ? RongVia : 0), ben < 0 ? 0 : W + vh, b - (cuoi ? RongVia : 0));
                }

            // Bãi đỗ xe chữa cháy: hai bên hông trước, thiếu thì thêm phía sau.
            double rongNha = (tx1 - tx0) / 1000, sauNha = (nen.XMax - nen.XMin + nen.YMax - nen.YMin) / 1000 - rongNha, caoNha = Math.Max(3000, _m.KienTruc.Mai.DinhMai) / 1000;
            double can = DaiBaiChuaChay(rongNha * sauNha * caoNha, 2 * (rongNha + sauNha)) * 1000, conThieu = can;
            const double le = 200;
            var bai = new List<(double X, double Y, double Dai, bool Ngang)>();
            foreach (int ben in new[] { 1, -1 }) { double l = Math.Min(D, Math.Max(15000, conThieu)); if (conThieu <= 0 || l < 15000) break; bai.Add((ben > 0 ? dP + le : dT - le - RongBaiChuaChay, 0, l, false)); conThieu -= l; }
            if (conThieu > 0 && W >= 15000) { double l = Math.Min(W, Math.Max(15000, conThieu)); bai.Add((0, dS + le, l, true)); conThieu -= l; }
            string ghi = $"Bãi đỗ xe chữa cháy rộng {RongBaiChuaChay / 1000:0} m, tổng dài {bai.Sum(q => q.Dai) / 1000:0} m; Bảng 16 QCVN 06:2022/BXD cần {can / 1000:0} m (nhà nhóm F5, không sprinkler, khối tích tính đến đỉnh mái). Bố trí sơ bộ để trình bày, hồ sơ PCCC phải kiểm tra lại.";
            foreach (var (x, y, l, ngang) in bai)
            {
                const double b = RongBaiChuaChay, nv = 150;
                var k = new KhuonSk { Ten = $"Bãi đỗ xe chữa cháy {b:0}x{l:0}", MoTa = ghi };
                foreach (var (a0, b0, a1, b1) in new[] { (0.0, 0.0, b, nv), (0, l - nv, b, l), (0, nv, nv, l - nv), (b - nv, nv, b, l - nv) }) k.Khoi.Add(Hop("Vạch viền", sonVang, a0, b0, 0, a1, b1, 5));
                // Mỗi đoạn chừng 20 m một cụm chữ, đọc theo chiều xe chạy vào.
                int cum = Math.Max(1, (int)Math.Round(l / 22000));
                for (int i = 0; i < cum; i++) k.Con.Add(new BanSaoSk { Khuon = _c.Lay("CHUCHUACHAY", ChuChuaChay), Goc = new Diem3(b / 2, l * (i + 0.5) / cum, 0), Ten = "Chữ bãi đỗ xe chữa cháy" });
                // Phía sau nhà xoay một góc vuông: chiều dài bãi chạy theo x.
                if (ngang) _c.Dat(_c.Gop(k), NhanCanhQuan, "Bãi đỗ xe chữa cháy", P(x + l, y, CaoNhua), uy, -ux); else Dat(_c.Gop(k), "Bãi đỗ xe chữa cháy", x, y, CaoNhua);
                // Biển báo ở hai đầu và cách nhau không quá 30 m để không chỗ nào của bãi xa biển quá 15 m.
                int bien = Math.Max(1, (int)Math.Ceiling(l / 28000));
                for (int i = 0; i <= bien; i++)
                {
                    double s = l * i / bien;
                    if (ngang) Dat(BienChuaChay(), "Biển bãi đỗ xe chữa cháy", x + s, nS + 500); else if (x > 0) Dat(BienChuaChay(), "Biển bãi đỗ xe chữa cháy", nP + 500, y + s, 0, true); else _c.Dat(BienChuaChay(), NhanCanhQuan, "Biển bãi đỗ xe chữa cháy", P(nT - 500, y + s, 0), -uy, ux);
                }
            }

            // Vạch tim đường ở chỗ không có bãi đỗ xe chữa cháy, mũi tên chỉ chiều, vạch dừng ở cổng.
            double tamTr = -DaiTruoc - RongDuong / 2;
            DutNgang(tamTr, dT, vao - nuaCong - 1000); DutNgang(tamTr, vao + nuaCong + 1000, dP);
            foreach (int ben in new[] { 1, -1 })
            {
                double x = ben > 0 ? dP + RongDuong / 2 : dT - RongDuong / 2;
                var co1 = bai.Where(q => !q.Ngang && (q.X > 0) == (ben > 0)).Select(q => q.Dai).DefaultIfEmpty(0).Max();
                if (co1 < D - 3000) DutDoc(x, co1 + 2000, D);
            }
            { double co1 = bai.Where(q => q.Ngang).Select(q => q.Dai).DefaultIfEmpty(0).Max(); if (co1 < W - 3000) DutNgang(dS + RongDuong / 2, co1 + 2000, W); }
            DutDoc(vao, y0 + 7000, nTr - 1500);
            Son("Vạch dừng xe", son, vao - nuaCong + 300, y0 + 6000, vao - 300, y0 + 6300);
            foreach (var (x, y, lat1) in new[] { (vao + nuaCong / 2, y0 + 9000, false), (vao - nuaCong / 2, y0 + 12000, true) })
                _c.Dat(_c.Lay("MUITEN", MuiTen), NhanCanhQuan, "Mũi tên chỉ chiều", P(x, y, CaoNhua), lat1 ? -ux : ux, lat1 ? -uy : uy);

            if (soO > 0)
            {
                for (int i = 0; i <= soO; i++) Son("Vạch ô đỗ", son, oTu + i * oRong - 60, nTr - oDai + 160, oTu + i * oRong + 60, nTr);
                XeTrongO(P, ux, uy, oTu + oRong / 2, nTr, oRong, oDai, soO);
            }

            // Cột cờ trên bệ, bên phải cổng.
            double xCo = vao + nuaCong + 2600;
            Tam("Bệ cột cờ", Vl("Sân đón lát đá", 172, 166, 156), xCo - 900, y0 + 5200, xCo + 900, y0 + 11200, CaoCo, CaoCo + 200);
            for (int i = 0; i < 3; i++) Dat(CotCo(i == 1), "Cột cờ", xCo, y0 + 6200 + i * 2000, CaoCo + 200);

            // Nhà để xe dọc tường rào bên phải.
            double sauXe = Math.Min(2600, x1 - 700 - (nP + 700)), daiXe = Math.Floor(Math.Min(48000, D * 0.6) / 3000) * 3000, yXe = D * 0.12;
            bool coNhaXe = sauXe >= 1900 && daiXe >= 9000;
            if (coNhaXe) Dat(_c.Gop(NhaDeXe(sauXe, daiXe)), "Nhà để xe", x1 - 700 - sauXe, yXe, CaoCo);

            // Đèn đường trên thảm cỏ ngoài, cần đèn vươn ra đường; bên phải tránh nhà để xe.
            var den = _c.Lay("DENDUONG", DenDuong);
            var yDen = new List<double>();
            int soDen = Math.Max(1, (int)Math.Round((nS - nTr) / 26000));
            for (int i = 0; i <= soDen; i++)
            {
                double y = nTr + 6500 + (nS - nTr - 13000) * i / soDen; yDen.Add(y);
                Dat(den, "Đèn đường", nT - 450, y, CaoCo); _c.Dat(den, NhanCanhQuan, "Đèn đường", P(nP + 450, y, CaoCo), -ux, -uy);
            }
            Cay(P, ux, uy, W, x0, x1, y0, y1, nT, nP, nTr, nS, xBv, yDen, coNhaXe ? (yXe, yXe + daiXe) : (0, -1e6), (oTu, oDen), nTr - oDai, Con(dT, dP, hoTruoc).Select(q => (q.A, q.B)));
        }

        /// <summary>Chữ sơn trắng trên mặt đường, ba dòng; cao chữ kéo dài theo chiều xe chạy cho dễ đọc. Gốc giữa cụm.</summary>
        private KhuonSk ChuChuaChay()
        {
            var g = new KhuonSk { Ten = "Chữ bãi đỗ xe chữa cháy, cấm đỗ xe" }; string son = Vl("Vạch sơn đường", 240, 240, 236);
            const double rong = 4700, cao = 1500, buoc = 2100; int i = 0;
            foreach (var dong in new[] { "BÃI ĐỖ XE", "CHỮA CHÁY", "CẤM ĐỖ XE" })
            {
                var chu = ChuLogo.Dong(dong); double y = (0.5 - i++) * buoc - cao / 2 + 0.5 * buoc;
                foreach (var (vien, lo) in chu.CacManh)
                {
                    Diem3[] V(List<(double X, double Y)> d) => d.Select(q => new Diem3((q.X / chu.TyLe - 0.5) * rong, y + q.Y * cao, 0)).ToArray();
                    g.Khoi.Add(CanhSketchUp.Keo("Chữ", son, V(vien), Diem3.TrucZ * 5, lo.Select(v => (IEnumerable<Diem3>)V(v))));
                }
            }
            return g;
        }

        /// <summary>Biển nền trắng chữ đỏ, mép dưới cao 1,3 m (QCVN 06:2022/BXD, 6.2.8). Mặt biển quay về phía −y của khuôn.</summary>
        private KhuonSk BienChuaChay() => _c.Lay("BIENCHUACHAY", () =>
        {
            var g = new KhuonSk { Ten = "Biển bãi đỗ xe chữa cháy" }; string cot = Vl("Cột biển thép mạ kẽm", 176, 180, 184), trang = Vl("Biển báo nền trắng phản quang", 248, 248, 246), doChu = Vl("Chữ đỏ biển báo", 200, 28, 32);
            g.Khoi.Add(CanhSketchUp.Ong("Cột", cot, new Diem3(0, 45, 0), new Diem3(0, 45, 1900), 60, 10));
            g.Khoi.Add(Hop("Mặt biển", trang, -450, 0, 1300, 450, 12, 1900));
            int i = 0;
            foreach (var dong in new[] { "BÃI ĐỖ XE", "CHỮA CHÁY", "CẤM ĐỖ XE" })
            {
                var chu = ChuLogo.Dong(dong); const double h = 120; double x0 = -h * chu.TyLe / 2, z = 1715 - i++ * 180;
                foreach (var (vien, lo) in chu.CacManh)
                {
                    Diem3[] V(List<(double X, double Y)> d) => d.Select(q => new Diem3(x0 + q.X * h, 0, z + q.Y * h)).ToArray();
                    g.Khoi.Add(CanhSketchUp.Keo("Chữ", doChu, V(vien), new Diem3(0, -4, 0), lo.Select(v => (IEnumerable<Diem3>)V(v))));
                }
            }
            return g;
        });

        private KhuonSk MuiTen()
        {
            var g = new KhuonSk { Ten = "Mũi tên chỉ chiều 3000" };
            g.Khoi.Add(CanhSketchUp.Keo("Mũi tên", Vl("Vạch sơn đường", 240, 240, 236), new Diem3[] { new(-75, 0, 0), new(75, 0, 0), new(75, 1800, 0), new(300, 1800, 0), new(0, 3000, 0), new(-300, 1800, 0), new(-75, 1800, 0) }, Diem3.TrucZ * 5));
            return g;
        }

        /// <summary>Cột cờ inox cao 9 m; cột giữa treo cờ Tổ quốc, hai cột bên cờ màu công ty.</summary>
        private KhuonSk CotCo(bool toQuoc) => _c.Lay("COTCO|" + toQuoc, () =>
        {
            double cao = toQuoc ? 9500 : 9000; const double w = 1500, h = 1000;
            var g = new KhuonSk { Ten = toQuoc ? "Cột cờ Tổ quốc" : "Cột cờ công ty" }; string inox = Vl("Inox cột cờ", 200, 204, 208);
            g.Khoi.Add(CanhSketchUp.Ong("Thân cột", inox, new Diem3(0, 0, 0), new Diem3(0, 0, cao * 0.55), 110, 14)); g.Khoi.Add(CanhSketchUp.Ong("Thân cột", inox, new Diem3(0, 0, cao * 0.55), new Diem3(0, 0, cao), 76, 14));
            g.Khoi.Add(Hop("Bản đế", inox, -150, -150, 0, 150, 150, 20));
            double z = cao - h - 150;
            g.Khoi.Add(Hop("Lá cờ", toQuoc ? Vl("Vải cờ đỏ", 218, 32, 36) : VlVien, 45, -6, z, 45 + w, 6, z + h));
            if (toQuoc)
                foreach (double y in new[] { -6.0, 6 })
                    g.Khoi.Add(CanhSketchUp.Keo("Sao vàng", Vl("Sao vàng", 255, 214, 0), Enumerable.Range(0, 10).Select(i => { double r = i % 2 == 0 ? h * 0.3 : h * 0.3 * 0.382, t = Math.PI / 2 + i * Math.PI / 5; return new Diem3(45 + w / 2 + r * Math.Cos(t), y, z + h / 2 + r * Math.Sin(t)); }), new Diem3(0, Math.Sign(y) * 3, 0)));
            return g;
        });

        /// <summary>Nhà để xe mái tôn dốc một phía: x từ phía đường vào tường rào, y dọc tường rào, bước cột 3 m.</summary>
        private KhuonSk NhaDeXe(double sau, double dai)
        {
            var g = new KhuonSk { Ten = $"Nhà để xe {sau:0}x{dai:0}" }; string thep = VlThepSon, ton = Vl("Tôn mái nhà để xe xanh", 38, 104, 178);
            const double zThap = 2300, zCao = 2750;
            g.Khoi.Add(Hop("Nền", VlBeTong, 0, 0, 0, sau, dai, 30));
            double Z(double x) => zCao - (zCao - zThap) * x / sau;
            for (double y = 60; y <= dai; y += (dai - 120) / Math.Round(dai / 3000))
            {
                foreach (double x in new[] { 300.0, sau - 100 }) g.Khoi.Add(CanhSketchUp.ThanhHop("Cột", thep, new Diem3(x, y, 30), new Diem3(x, y, Z(x) - 60), 80, 80));
                g.Khoi.Add(CanhSketchUp.ThanhHop("Kèo", thep, new Diem3(-300, y, Z(-300) - 60), new Diem3(sau + 100, y, Z(sau + 100) - 60), 60, 100));
            }
            foreach (double x in new[] { -200.0, sau * 0.35, sau * 0.7, sau }) g.Khoi.Add(CanhSketchUp.ThanhHop("Xà gồ", thep, new Diem3(x, -150, Z(x) + 15), new Diem3(x, dai + 150, Z(x) + 15), 40, 50));
            g.Khoi.Add(CanhSketchUp.Keo("Mái tôn", ton, new Diem3[] { new(-350, -200, Z(-350) + 42), new(sau + 150, -200, Z(sau + 150) + 42), new(sau + 150, -200, Z(sau + 150) + 62), new(-350, -200, Z(-350) + 62) }, new Diem3(0, dai + 400, 0)));
            // Sóng tôn.
            for (double y = 0; y < dai + 100; y += 500) g.Khoi.Add(CanhSketchUp.ThanhHop("Sóng tôn", ton, new Diem3(-350, y, Z(-350) + 72), new Diem3(sau + 150, y, Z(sau + 150) + 72), 40, 22));
            return g;
        }

        /// <summary>Đèn đường cao 7 m, cần vươn về phía +x.</summary>
        private KhuonSk DenDuong()
        {
            var g = new KhuonSk { Ten = "Đèn đường cao 7 m" }; string thep = Vl("Cột đèn thép mạ kẽm", 176, 180, 184);
            g.Khoi.Add(Hop("Đế", VlBeTong, -200, -200, 0, 200, 200, 120));
            g.Khoi.Add(CanhSketchUp.Ong("Thân cột", thep, new Diem3(0, 0, 120), new Diem3(0, 0, 6600), 120, 12));
            g.Khoi.Add(CanhSketchUp.Ong("Cần đèn", thep, new Diem3(0, 0, 6550), new Diem3(1300, 0, 7000), 60, 10));
            g.Khoi.Add(Hop("Vỏ đèn", Vl("Vỏ đèn đường", 92, 98, 104), 1200, -130, 6980, 1850, 130, 7060)); g.Khoi.Add(Hop("Bóng đèn", Vl("Đèn tuýp", 250, 244, 224), 1300, -100, 6970, 1800, 100, 6980));
            return g;
        }
    }
}
