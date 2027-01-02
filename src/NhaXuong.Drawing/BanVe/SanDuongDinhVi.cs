using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Drawing.BoCuc;

namespace NhaXuong.Drawing.BanVe
{
    public enum VatLieuSan { Nhua, Co, LatGach, LatDa, SonTrang }
    public enum LoaiVatSan { BienChuaChay, MuiTen, CotCo, CotCoToQuoc, NhaDeXe, Den, Xe, Cay }

    /// <summary>Đỉnh của một đảo có bó vỉa: R là bán kính bo góc, Via là cạnh từ đỉnh này đến đỉnh sau có bó vỉa hay không.</summary>
    public readonly record struct DinhSan(double X, double Y, double R = 0, bool Via = true);

    public abstract record VatSan(string Ten);
    /// <summary>Tấm chữ nhật: mặt đường, sân lát, vỉa hè, vạch sơn.</summary>
    public sealed record TamSan(string Ten, VatLieuSan VatLieu, double X0, double Y0, double X1, double Y1, double Z0, double Z1) : VatSan(Ten);
    /// <summary>Đảo cỏ viền bó vỉa.</summary>
    public sealed record DaoSan(string Ten, VatLieuSan VatLieu, double CaoMat, IReadOnlyList<DinhSan> Dinh) : VatSan(Ten);
    /// <summary>Bãi đỗ xe chữa cháy rộng 6 m; Ngang: chiều dài chạy theo x (phía sau nhà).</summary>
    public sealed record BaiChuaChay(double X, double Y, double Dai, bool Ngang) : VatSan("Bãi đỗ xe chữa cháy");
    /// <summary>Vật đặt trên sân; Goc là góc quay (độ) so với trục x, Ma là mã mẫu xe, cây.</summary>
    public sealed record VatDat(LoaiVatSan Loai, string Ten, double X, double Y, double Z, double Goc, string Ma) : VatSan(Ten);

    /// <summary>Sân đường trong tường rào: đường nội bộ chạy quanh nhà, bó vỉa, thảm cỏ, vỉa hè, vạch kẻ, bãi đỗ xe chữa cháy, cột cờ, nhà để xe, đèn, xe, cây. Dùng chung cho SketchUp, mặt bằng tổng thể, khối lượng.
    /// Hệ mặt tiền: x sang phải, y vào trong nhà, gốc ở góc trước bên trái vùng nhà, z tính từ cốt sân.</summary>
    public sealed partial class SanDuongDinhVi
    {
        /// <summary>Đường nội bộ rộng 7 m (hai làn); dải trước nhà từ mặt tiền đến mép đường; mặt nhựa cao hơn sân bê tông một chút để hai mặt không trùng nhau.</summary>
        public const double RongDuong = 7000, DaiTruoc = 6000, CaoNhua = 20, CaoVia = 140, RongVia = 150, CaoCo = 160;
        /// <summary>QCVN 06:2022/BXD: bãi đỗ xe chữa cháy rộng ít nhất 6 m (Bảng 14); mép đường cách tường không quá 5 m với nhà có chiều cao PCCC dưới 12 m (6.2.2.3).</summary>
        public const double RongBaiChuaChay = 6000, CachTuongToiDa = 5000, LeBai = 200;
        /// <summary>Ô đỗ xe con vuông góc với đường.</summary>
        public const double RongODo = 2500, DaiODo = 5300;
        /// <summary>Lối xe, từ mép biển cổng tới trụ rào bên phải; bước trụ rào.</summary>
        public const double RongCong = 12000, BuocTru = 4100;
        /// <summary>Từ mép trái nhà bảo vệ tới mép phải trụ cổng phụ; từ đó tới mép phải biển cổng.</summary>
        public const double DaiNhaBaoVe = 6005, DaiBienCong = 3043;
        /// <summary>Đất hai bên và phía sau nhà, sân trước, mép trong và mép ngoài đường ngoài hàng rào.</summary>
        public const double Ranh = 15000, SanTruoc = 30000, LeDuongNgoai = 34000, MepDuongNgoai = 46000;

        private readonly MoHinhDaDung _m;
        public Diem3 Goc { get; }
        public Diem3 Ux { get; }
        public Diem3 Uy { get; }
        /// <summary>Kích thước vùng nhà theo hai phương mặt tiền.</summary>
        public double Rong { get; }
        public double Sau { get; }
        /// <summary>Tim cổng; phạm vi đất. Tường rào nằm trong ranh đất: hai bên và phía sau lùi 300, phía trước 500.</summary>
        public double TimCong { get; }
        public double X0 { get; }
        public double X1 { get; }
        public double Y0 { get; }
        public double Y1 { get; }
        public Hop Rao => new(X0 + 300, Y0 + 500, X1 - 300, Y1 - 300);

        /// <summary>Mép trong (phía nhà) và mép ngoài của đường quanh nhà.</summary>
        public double TrongTrai { get; private set; }
        public double TrongPhai { get; private set; }
        public double TrongSau { get; private set; }
        public double NgoaiTrai { get; private set; }
        public double NgoaiPhai { get; private set; }
        public double NgoaiSau { get; private set; }
        public double NgoaiTruoc { get; private set; }
        public int SoODo { get; private set; }
        public double ODoTu { get; private set; }
        public (double X, double Y, double Sau, double Dai)? NhaXe { get; private set; }
        /// <summary>Chiều dài bãi đỗ xe chữa cháy cần theo <see cref="BangBai"/> QCVN 06:2022/BXD, mm.</summary>
        public double CanBai { get; private set; }
        public string BangBai => _m.CongTrinh.LaNhaVanPhong ? "Bảng 15" : "Bảng 16";
        public string NhomNha => _m.CongTrinh.LaNhaVanPhong ? "F4.3" : "F5";
        public IReadOnlyList<BaiChuaChay> Bai { get; private set; } = Array.Empty<BaiChuaChay>();
        /// <summary>Mọi vật theo thứ tự dựng.</summary>
        public List<VatSan> Vat { get; } = new();

        /// <summary>Nhà chưa có nền thì không có sân.</summary>
        public static SanDuongDinhVi? Dung(MoHinhDaDung m) => m.KienTruc.Nen.XMax <= m.KienTruc.Nen.XMin ? null : new SanDuongDinhVi(m);

        private SanDuongDinhVi(MoHinhDaDung m)
        {
            _m = m; var ra = MatTien.HuongRa(m);
            (Goc, Ux, Uy, Rong, Sau) = HeTien(m, ra);
            // Lối xe từ cửa cuốn mặt tiền ra đường.
            var cuaXe = _m.KienTruc.Cua.Where(c => c.LaCuaXe && c.Tang == 1 && c.PhapTuyenTrong.Nhan(ra) < -0.9).Select(c => (new Diem3(c.Tam.X, c.Tam.Y, Goc.Z) - Goc).Nhan(Ux)).OrderBy(x => x).ToList();
            if (_m.KienTruc.GopLoiVao() is { } lv && lv.PhapTuyenTrong.Nhan(ra) < -0.9) cuaXe = new List<double> { (new Diem3(lv.Tam.X, lv.Tam.Y, Goc.Z) - Goc).Nhan(Ux) };
            if (cuaXe.Count == 0) cuaXe.Add(Rong / 2);
            // Cổng thẳng cửa xe gần giữa nhà; đất rộng thêm khi cổng và nhà bảo vệ cần chỗ.
            double vao = cuaXe.OrderBy(x => Math.Abs(x - Rong / 2)).First();
            TimCong = vao; X0 = Math.Min(-Ranh, vao - RongCong / 2 - DaiBienCong - DaiNhaBaoVe - BuocTru - 450); X1 = Math.Max(Rong + Ranh, vao + RongCong / 2 + BuocTru + 450);
            Y0 = -SanTruoc; Y1 = Sau + Ranh;
            BoTri(Rong, Sau, vao, X0, X1, Y0, Y1);
        }

        /// <summary>Hình chữ nhật phủ nhà, văn phòng, ram, dốc xe.</summary>
        public static (double X0, double Y0, double X1, double Y1) VungNha(MoHinhDaDung m)
        {
            var kt = m.KienTruc; var n = kt.Nen;
            var bien = new List<(double, double, double, double)> { (n.XMin, n.YMin, n.XMax, n.YMax) };
            if (kt.VungVanPhong is { NgoaiXuong: true } v) bien.Add((v.X0 - 110, v.Y0 - 110, v.X1 + 110, v.Y1 + 110));
            bien.AddRange(n.Ram.Select(r => (r.Bien.Min(p => p.X), r.Bien.Min(p => p.Y), r.Bien.Max(p => p.X), r.Bien.Max(p => p.Y))));
            if (kt.NhieuTang?.DocXe is { } dx) foreach (var d in dx.Doan) bien.Add((Math.Min(d.X0, d.X1), Math.Min(dx.YNgoai, dx.YTrong), Math.Max(d.X0, d.X1), Math.Max(dx.YNgoai, dx.YTrong)));
            return (bien.Min(h => h.Item1), bien.Min(h => h.Item2), bien.Max(h => h.Item3), bien.Max(h => h.Item4));
        }

        /// <summary>Hệ mặt tiền: đứng ngoài đường nhìn vào, x sang phải, y vào phía nhà, gốc ở góc trước bên trái vùng nhà, cao độ sân.
        /// Rong, Sau: kích thước vùng nhà theo hai phương đó.</summary>
        public static (Diem3 Goc, Diem3 X, Diem3 Y, double Rong, double Sau) HeTien(MoHinhDaDung m, Diem2 raTien)
        {
            var (x0, y0, x1, y1) = VungNha(m);
            var y = new Diem3(-raTien.X, -raTien.Y, 0); var x = y.Cheo(Diem3.TrucZ);
            var tam = new Diem3((x0 + x1) / 2, (y0 + y1) / 2, m.KienTruc.Nen.CotNgoaiNha);
            double rong = Math.Abs(x.X) * (x1 - x0) + Math.Abs(x.Y) * (y1 - y0), sau = Math.Abs(y.X) * (x1 - x0) + Math.Abs(y.Y) * (y1 - y0);
            return (tam - x * (rong / 2) - y * (sau / 2), x, y, rong, sau);
        }

        /// <summary>Đa giác bo góc; đỉnh lồi bán kính giảm, đỉnh lõm bán kính tăng khi lùi vào trong <paramref name="lui"/> ở các cạnh có bó vỉa. Via của một đỉnh là cạnh từ đỉnh đó đến đỉnh sau.</summary>
        public static List<Diem3> BoGoc(IReadOnlyList<DinhSan> v, double lui)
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

        private void Dat(LoaiVatSan loai, string ten, double x, double y, double z = 0, double goc = 0, string ma = "") => Vat.Add(new VatDat(loai, ten, x, y, z, goc, ma));

        private void BoTri(double W, double D, double vao, double x0, double x1, double y0, double y1)
        {
            void Tam(string ten, VatLieuSan vl, double a0, double b0, double a1, double b1, double z0, double z1) { if (a1 - a0 >= 50 && b1 - b0 >= 50) Vat.Add(new TamSan(ten, vl, a0, b0, a1, b1, z0, z1)); }
            void Dao(string ten, VatLieuSan vl, double caoMat, params DinhSan[] v) => Vat.Add(new DaoSan(ten, vl, caoMat, v));
            void Son(string ten, VatLieuSan vl, double a0, double b0, double a1, double b1) => Tam(ten, vl, a0, b0, a1, b1, CaoNhua, CaoNhua + 5);
            void DutDoc(double x, double b0, double b1) { for (double y = b0; y + 1500 <= b1; y += 4500) Son("Vạch tim đường nội bộ", VatLieuSan.SonTrang, x - 60, y, x + 60, y + 1500); }
            void DutNgang(double y, double a0, double a1) { for (double x = a0; x + 1500 <= a1; x += 4500) Son("Vạch tim đường nội bộ", VatLieuSan.SonTrang, x, y - 60, x + 1500, y + 60); }

            // Dải giữa tường và đường: hẹp vừa đủ để mép bãi đỗ xe chữa cháy cách tường không quá 5 m, kể cả khi ram dốc nhô ra khỏi tường.
            var nen = _m.KienTruc.Nen; var goc0 = Goc;
            (double A, double B) Theo(Diem3 u) { double a = (new Diem3(nen.XMin, nen.YMin, 0) - goc0).Nhan(u), b = (new Diem3(nen.XMax, nen.YMax, 0) - goc0).Nhan(u); return (Math.Min(a, b), Math.Max(a, b)); }
            var (tx0, tx1) = Theo(Ux); var (_, ty1) = Theo(Uy);
            double Dai(double nho) => Math.Max(2000, Math.Min(4000, CachTuongToiDa - 200 - nho));
            double dT = -Dai(tx0), dP = W + Dai(W - tx1), dS = D + Dai(D - ty1);   // mép trong của đường bên trái, phải, sau
            double nT = dT - RongDuong, nP = dP + RongDuong, nS = dS + RongDuong;    // mép ngoài
            double nTr = -DaiTruoc - RongDuong;                                      // mép ngoài đường trước nhà
            const double nuaCong = RongCong / 2, rNgoai = 7000, rTrong = 3500, rCong = 5000;

            // Mặt đường: một lớp nhựa quanh nhà, các đảo cỏ và vỉa hè đặt lên trên.
            const double hep = 300; // mặt nhựa thụt vào dưới thảm cỏ sát tường rào
            Tam("Đường nội bộ", VatLieuSan.Nhua, x0 + hep, y0, x1 - hep, -DaiTruoc, -100, CaoNhua); Tam("Đường nội bộ", VatLieuSan.Nhua, x0 + hep, dS, x1 - hep, y1 - hep, -100, CaoNhua);
            Tam("Đường nội bộ", VatLieuSan.Nhua, x0 + hep, -DaiTruoc, dT, dS, -100, CaoNhua); Tam("Đường nội bộ", VatLieuSan.Nhua, dP, -DaiTruoc, x1 - hep, dS, -100, CaoNhua);
            // Góc bo của các đảo quanh nhà lộ mặt sân bên dưới: lót nhựa cho liền mặt đường.
            foreach (var (x, y) in new[] { (dT, -DaiTruoc), (dP - rTrong, -DaiTruoc), (dT, dS - rTrong), (dP - rTrong, dS - rTrong) }) Tam("Đường nội bộ", VatLieuSan.Nhua, x, y, x + rTrong, y + rTrong, 5, CaoNhua);

            // Bãi đỗ xe con: ô vuông góc với đường trước nhà, bên phải cổng.
            const double oRong = RongODo, oDai = DaiODo;
            double oTu = vao + nuaCong + 9000; int soO = (int)Math.Min(12, Math.Floor((nP - RongDuong - 1500 - oTu) / oRong)); if (soO < 3) soO = 0;
            double oDen = oTu + soO * oRong;
            SoODo = soO; ODoTu = oTu; TrongTrai = dT; TrongPhai = dP; TrongSau = dS; NgoaiTrai = nT; NgoaiPhai = nP; NgoaiSau = nS; NgoaiTruoc = nTr;

            // Đảo ngoài: thảm cỏ từ hai bên cổng vòng ra sát tường rào.
            var v1 = new List<DinhSan> { new(vao + nuaCong, y0), new(vao + nuaCong, nTr, rCong) };
            if (soO > 0) v1.AddRange(new DinhSan[] { new(oTu, nTr, 1000), new(oTu, nTr - oDai), new(oDen, nTr - oDai), new(oDen, nTr, 1000) });
            v1.AddRange(new DinhSan[] { new(nP, nTr, rNgoai), new(nP, nS, rNgoai), new(nT, nS, rNgoai), new(nT, nTr, rNgoai), new(vao - nuaCong, nTr, rCong), new(vao - nuaCong, y0, 0, false), new(x0, y0, 0, false), new(x0, y1, 0, false), new(x1, y1, 0, false), new(x1, y0, 0, false) });
            Dao("Thảm cỏ", VatLieuSan.Co, CaoCo, v1.ToArray());

            // Sân lát quanh nhà bảo vệ và cổng phụ.
            double xBv = vao - nuaCong - DaiBienCong - DaiNhaBaoVe;
            Tam("Sân nhà bảo vệ", VatLieuSan.LatGach, xBv - 900, y0, vao - nuaCong - RongVia, y0 + 5400, CaoCo, CaoCo + 15);

            // Đảo quanh nhà: chừa lối vào cửa chính và đường xe vào các cửa cuốn.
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
            var hoTruoc = Ho(-Uy, Ux);
            var loiVao = _m.KienTruc.GopLoiVao(); bool loiTruoc = loiVao != null && new Diem3(loiVao.PhapTuyenTrong.X, loiVao.PhapTuyenTrong.Y, 0).Nhan(Uy) > 0.9;
            if (loiTruoc)
            {
                double s = (new Diem3(loiVao!.Tam.X, loiVao.Tam.Y, 0) - goc0).Nhan(Ux), nua = loiVao.Rong / 2 + 2600;
                hoTruoc = hoTruoc.Append((s - nua, s + nua)).OrderBy(q => q.Item1).ToList();
                Tam("Sân đón lát đá", VatLieuSan.LatDa, s - nua, -DaiTruoc, s + nua, 0, 0, CaoNhua + 5);
            }
            var hoSau = Ho(Uy, Ux);
            // Dốc xe lên tầng chạy dọc hông nhà: chừa thảm cỏ ở đầu có chân dốc.
            bool docTrai = false, docPhai = false;
            if (_m.KienTruc.NhieuTang?.DocXe is { } dx && Math.Abs(Uy.X) > 0.5)
            {
                var chan = dx.Doan.SelectMany(d => new[] { (X: d.X0, Z: d.ZTai(d.X0)), (X: d.X1, Z: d.ZTai(d.X1)) }).OrderBy(q => q.Z).First();
                double a = (new Diem3(chan.X, dx.Y0, 0) - goc0).Nhan(Ux), b = (new Diem3(chan.X, dx.Y1, 0) - goc0).Nhan(Ux), y = (new Diem3(chan.X, dx.Y0, 0) - goc0).Nhan(Uy);
                var h = (Math.Min(a, b) - 300, Math.Max(a, b) + 300);
                if (y < D / 2) hoTruoc = hoTruoc.Append(h).OrderBy(q => q.Item1).ToList(); else hoSau = hoSau.Append(h).OrderBy(q => q.Item1).ToList();
                if ((a + b) / 2 < W / 2) docTrai = true; else docPhai = true;
            }
            // Vỉa hè sát chân tường, trên mặt thảm cỏ.
            void ViaHe(double a0, double b0, double a1, double b1) => Tam("Vỉa hè quanh nhà", VatLieuSan.LatGach, a0, b0, a1, b1, CaoCo, CaoCo + 15);
            foreach (var (a, b, dau, cuoi) in Con(dT, dP, hoTruoc))
            {
                Dao("Thảm cỏ quanh nhà", VatLieuSan.Co, CaoCo, new(a, -DaiTruoc, dau ? rHo : rTrong), new(b, -DaiTruoc, cuoi ? rHo : rTrong, cuoi || b >= dP - 1), new(b, 0, 0, false), new(a, 0, 0, dau || a <= dT + 1));
                ViaHe(Math.Max(a + (dau ? RongVia : 0), 0), -vh, Math.Min(b - (cuoi ? RongVia : 0), W), 0);
            }
            foreach (var (a, b, dau, cuoi) in Con(dT, dP, hoSau))
            {
                Dao("Thảm cỏ quanh nhà", VatLieuSan.Co, CaoCo, new(b, dS, cuoi ? rHo : rTrong), new(a, dS, dau ? rHo : rTrong), new(a, D, 0, false), new(b, D));
                ViaHe(Math.Max(a + (dau ? RongVia : 0), 0), D, Math.Min(b - (cuoi ? RongVia : 0), W), D + vh);
            }
            foreach (int ben in new[] { -1, 1 })
                foreach (var (a, b, dau, cuoi) in Con(0, D, Ho(Ux * ben, Uy)))
                {
                    double ngoai = ben < 0 ? dT : dP, trong = ben < 0 ? 0 : W;
                    Dao("Thảm cỏ quanh nhà", VatLieuSan.Co, CaoCo, new(ngoai, a, dau ? rHo : 0), new(ngoai, b, cuoi ? rHo : 0, cuoi), new(trong, b, 0, false), new(trong, a, 0, dau));
                    if (!(ben < 0 ? docTrai : docPhai)) ViaHe(ben < 0 ? -vh : W, a + (dau ? RongVia : 0), ben < 0 ? 0 : W + vh, b - (cuoi ? RongVia : 0));
                }

            // Bãi đỗ xe chữa cháy: nhà xưởng hai bên hông trước, thiếu thì thêm phía sau; nhà văn phòng trên đường trước nhà.
            double rongNha = (tx1 - tx0) / 1000, sauNha = (nen.XMax - nen.XMin + nen.YMax - nen.YMin) / 1000 - rongNha, caoNha = Math.Max(3000, _m.KienTruc.Mai.DinhMai) / 1000;
            bool vanPhong = _m.CongTrinh.LaNhaVanPhong;
            double can = (vanPhong ? BaiDoXeChuaChay.ChieuDaiF4(rongNha * sauNha, 2 * (rongNha + sauNha)) : BaiDoXeChuaChay.ChieuDai(rongNha * sauNha * caoNha, 2 * (rongNha + sauNha))) * 1000;
            var (truoc, truocTu, phai, trai, sau) = vanPhong ? BaiDoXeChuaChay.ChiaVanPhong(can, W, D, vao) : (0, 0, 0, 0, 0); if (!vanPhong) (phai, trai, sau) = BaiDoXeChuaChay.Chia(can, W, D);
            const double le = LeBai;
            var bai = new List<(double X, double Y, double Dai, bool Ngang)>();
            if (truoc > 0) bai.Add((truocTu, -DaiTruoc - le - RongBaiChuaChay, truoc, true));
            if (phai > 0) bai.Add((dP + le, 0, phai, false)); if (trai > 0) bai.Add((dT - le - RongBaiChuaChay, 0, trai, false)); if (sau > 0) bai.Add((0, dS + le, sau, true));
            CanBai = can; Bai = bai.Select(q => new BaiChuaChay(q.X, q.Y, q.Dai, q.Ngang)).ToList();
            foreach (var q in Bai)
            {
                Vat.Add(q);
                // Biển báo ở hai đầu và cách nhau không quá 30 m để không chỗ nào của bãi xa biển quá 15 m.
                int bien = Math.Max(1, (int)Math.Ceiling(q.Dai / 28000));
                for (int i = 0; i <= bien; i++)
                {
                    double s = q.Dai * i / bien;
                    // Trước nhà: biển trên thảm cỏ phía ngoài đường, không đứng giữa lối cổng và ô đỗ xe.
                    if (q.Ngang && q.Y < 0) { double x = q.X + s; if (Math.Abs(x - vao) < nuaCong + 800) x = vao + (x < vao ? -1 : 1) * (nuaCong + 800); if (soO == 0 || x < oTu - 500 || x > oDen + 500) Dat(LoaiVatSan.BienChuaChay, "Biển bãi đỗ xe chữa cháy", x, nTr - 500, 0, 180); }
                    else if (q.Ngang) Dat(LoaiVatSan.BienChuaChay, "Biển bãi đỗ xe chữa cháy", q.X + s, nS + 500); else if (q.X > 0) Dat(LoaiVatSan.BienChuaChay, "Biển bãi đỗ xe chữa cháy", nP + 500, q.Y + s, 0, 90); else Dat(LoaiVatSan.BienChuaChay, "Biển bãi đỗ xe chữa cháy", nT - 500, q.Y + s, 0, 270);
                }
            }

            // Vạch tim đường ở chỗ không có bãi đỗ xe chữa cháy, mũi tên chỉ chiều, vạch dừng ở cổng.
            double tamTr = -DaiTruoc - RongDuong / 2;
            DutNgang(tamTr, dT, Math.Min(vao - nuaCong - 1000, truoc > 0 ? truocTu - 1000 : vao)); DutNgang(tamTr, Math.Max(vao + nuaCong + 1000, truocTu + truoc + 1000), dP);
            foreach (int ben in new[] { 1, -1 })
            {
                double x = ben > 0 ? dP + RongDuong / 2 : dT - RongDuong / 2;
                var co1 = bai.Where(q => !q.Ngang && (q.X > 0) == (ben > 0)).Select(q => q.Dai).DefaultIfEmpty(0).Max();
                if (co1 < D - 3000) DutDoc(x, co1 + 2000, D);
            }
            { double co1 = bai.Where(q => q.Ngang && q.Y > 0).Select(q => q.Dai).DefaultIfEmpty(0).Max(); if (co1 < W - 3000) DutNgang(dS + RongDuong / 2, co1 + 2000, W); }
            DutDoc(vao, y0 + 7000, nTr - 1500);
            Son("Vạch dừng xe", VatLieuSan.SonTrang, vao - nuaCong + 300, y0 + 6000, vao - 300, y0 + 6300);
            foreach (var (x, y, lat1) in new[] { (vao + nuaCong / 2, y0 + 9000, false), (vao - nuaCong / 2, y0 + 12000, true) })
                Dat(LoaiVatSan.MuiTen, "Mũi tên chỉ chiều", x, y, CaoNhua, lat1 ? 180 : 0);

            if (soO > 0)
            {
                for (int i = 0; i <= soO; i++) Son("Vạch ô đỗ", VatLieuSan.SonTrang, oTu + i * oRong - 60, nTr - oDai + 160, oTu + i * oRong + 60, nTr);
                XeTrongO(oTu + oRong / 2, nTr, oRong, oDai, soO);
            }

            // Cột cờ trên bệ, bên phải cổng.
            double xCo = vao + nuaCong + 2600;
            Tam("Bệ cột cờ", VatLieuSan.LatDa, xCo - 900, y0 + 5200, xCo + 900, y0 + 11200, CaoCo, CaoCo + 200);
            for (int i = 0; i < 3; i++) Dat(i == 1 ? LoaiVatSan.CotCoToQuoc : LoaiVatSan.CotCo, "Cột cờ", xCo, y0 + 6200 + i * 2000, CaoCo + 200);

            // Nhà để xe dọc tường rào bên phải.
            double sauXe = Math.Min(2600, x1 - 700 - (nP + 700)), daiXe = Math.Floor(Math.Min(48000, D * 0.6) / 3000) * 3000, yXe = D * 0.12;
            bool coNhaXe = sauXe >= 1900 && daiXe >= 9000;
            if (coNhaXe) { NhaXe = (x1 - 700 - sauXe, yXe, sauXe, daiXe); Dat(LoaiVatSan.NhaDeXe, "Nhà để xe", x1 - 700 - sauXe, yXe, CaoCo); }

            // Đèn đường trên thảm cỏ ngoài, cần đèn vươn ra đường; bên phải tránh nhà để xe.
            var yDen = new List<double>();
            int soDen = Math.Max(1, (int)Math.Round((nS - nTr) / 26000));
            for (int i = 0; i <= soDen; i++)
            {
                double y = nTr + 6500 + (nS - nTr - 13000) * i / soDen; yDen.Add(y);
                Dat(LoaiVatSan.Den, "Đèn đường", nT - 450, y, CaoCo); Dat(LoaiVatSan.Den, "Đèn đường", nP + 450, y, CaoCo, 180);
            }
            Cay(W, x0, x1, y0, y1, nT, nP, nTr, nS, xBv, yDen, coNhaXe ? (yXe, yXe + daiXe) : (0, -1e6), (oTu, oDen), nTr - oDai, Con(dT, dP, hoTruoc).Select(q => (q.A, q.B)));
        }

        /// <summary>Xe trong các ô đỗ, đầu xe quay ra đường, chừa vài ô trống. tim: tim ô đầu tiên; mep: mép ô phía đường trước nhà.</summary>
        private void XeTrongO(double tim, double mep, double rongO, double daiO, int soO)
        {
            var ds = new[] { (0, "xe_sedan_trang", "Xe con trắng"), (1, "xe_suv_do", "Xe gầm cao đỏ"), (3, "xe_gam_cao_xanh", "Xe gầm cao xanh"), (4, "xe_sedan_bac", "Xe con bạc"), (6, "xe_suv_den", "Xe gầm cao đen"), (7, "xe_sedan_trang", "Xe con trắng"), (9, "xe_gam_cao_xanh", "Xe gầm cao xanh"), (10, "xe_van_trang", "Xe van trắng") };
            foreach (var (i, ma, ten) in ds) if (i < soO) Dat(LoaiVatSan.Xe, ten, tim + i * rongO, mep - daiO / 2, CaoNhua, -90, ma);
        }

        /// <summary>Cây bóng mát ở hai đầu bãi cỏ trước, cây tán hẹp sát rào hai bên và phía sau, bụi thấp sau ô đỗ và trước nhà.
        /// Không cây nào đứng giữa bãi đỗ xe chữa cháy và nhà (QCVN 06:2022/BXD, 6.2.7), không che cửa chính và logo.</summary>
        private void Cay(double W, double x0, double x1, double y0, double y1, double nT, double nP, double nTr, double nS, double xNhaBaoVe, IReadOnlyList<double> den, (double A, double B) nhaDeXe, (double A, double B) oDo, double dayODo, IEnumerable<(double A, double B)> daiTruoc)
        {
            int n = 0;
            void DatCay(string ma, string ten, double x, double y) => Dat(LoaiVatSan.Cay, ten, x, y, CaoCo, (n++ * 137) % 360, ma);
            const double tan = 3900, tanHep = 2000;
            // Bãi cỏ trước, đầu trái: từ rào tới sân nhà bảo vệ. Đầu phải: chỉ ngoài phạm vi nhà để không che logo.
            for (double x = x0 + tan + 700; x + tan < Math.Min(xNhaBaoVe - 1200, W * 0.3); x += 8800) DatCay(n % 2 == 0 ? "cay_bong_1" : "cay_bong_2", "Cây bóng mát", x, y0 + 8000);
            if (x1 - tan - 700 > Math.Max(W + 1500, oDo.B + 1000)) DatCay("cay_bong_2", "Cây bóng mát", x1 - tan - 700, y0 + 7000);
            // Hai bên và phía sau: dải cỏ giữa đường và rào, xen giữa các đèn.
            foreach (int ben in new[] { -1, 1 })
            {
                double rong = ben < 0 ? nT - x0 : x1 - nP; if (rong < 2 * tanHep - 100) continue;
                double x = ben < 0 ? x0 + 300 + tanHep - 200 : x1 - 300 - tanHep + 200;
                for (int i = 0; i + 1 < den.Count; i++)
                    foreach (double k in new[] { 1 / 3.0, 2 / 3.0 })
                    {
                        double y = den[i] + (den[i + 1] - den[i]) * k;
                        if (ben > 0 && y > nhaDeXe.A - tanHep - 300 && y < nhaDeXe.B + tanHep + 300) continue;
                        DatCay("cay_hep", "Cây tán hẹp", x, y);
                    }
            }
            if (y1 - nS >= 2 * tanHep - 100) for (double x = nT + 4000; x <= nP - 4000; x += 9000) DatCay("cay_hep", "Cây tán hẹp", x, y1 - 300 - tanHep + 200);
            // Bụi thấp.
            if (oDo.B > oDo.A) for (double x = oDo.A + 900; x <= oDo.B - 800; x += 2300) DatCay(n % 2 == 0 ? "bui_1" : "bui_2", "Bụi", x, dayODo - 1100);
            foreach (var (a, b) in daiTruoc) for (double x = a + 1600; x <= b - 1500; x += 2600) DatCay(n % 2 == 0 ? "bui_1" : "bui_2", "Bụi", x, -DaiTruoc + 1300);
        }
    }
}
