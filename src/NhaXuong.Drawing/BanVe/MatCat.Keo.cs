using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Kèo thép trên mặt cắt: bản bích, bu lông, sườn, xà gồ, tấm mái chép nguyên từ mặt cắt mẫu xưởng; chỉ đổi vị trí và độ dốc theo nhà.</summary>
    public sealed partial class MatCat
    {
        // Chiều cao kèo của mẫu, đo đứng (mm): đầu cột, mối nối 1, mối nối 2, đỉnh; nửa nhịp mẫu 16,5 m.
        private const double SauDauCot = 825, SauNoi1 = 465, SauNoi2 = 365, SauDinh = 475, NuaNhipMau = 16500;
        private const double DayBich = 20, DayCanh = 12, DayMaiTam = 30, DayDe = 25, DayVua = 50;

        /// <summary>Một mái dốc của kèo: mép thấp (mặt ngoài cột hoặc máng giữa), mép cao (đỉnh), các mối nối giữa mái.</summary>
        private sealed record DocKeo(double YThap, double YCao, bool TaiBien, List<double> Noi, double K)
        {
            public int Len => YCao >= YThap ? 1 : -1;
            public double Dai => Math.Abs(YCao - YThap);
        }

        private bool KeoThep => Mai.KetCau.KeoThep;
        /// <summary>Kèo thép gác trên đầu cột bê tông (mẫu xưởng): cột dừng dưới bản đế, kèo chạy liên tục qua đầu cột.</summary>
        private bool KeoTrenCot => KeoThep && !Mai.KetCau.LaThep;

        private List<DocKeo>? _doc;
        private List<DocKeo> CacDoc => _doc ??= TinhDoc();

        private List<DocKeo> TinhDoc()
        {
            var cot = _m.Cot.Where(c => c.Loai is Core.CauHinh.LoaiCot.Bien or Core.CauHinh.LoaiCot.Giua).Select(c => (A: c.Y - c.KichThuocY / 2, B: c.Y + c.KichThuocY / 2)).Distinct().ToList();
            double y0 = cot.Count > 0 ? cot.Min(c => c.A) : 0, y1 = cot.Count > 0 ? cot.Max(c => c.B) : Bn;
            var kq = new List<DocKeo>();
            foreach (var m in Mai.Mat)
            {
                double thap = Math.Max(y0, Math.Min(y1, m.ThapOY0 ? m.Y0 : m.Y1)), cao = Math.Max(y0, Math.Min(y1, m.ThapOY0 ? m.Y1 : m.Y0));
                double dai = Math.Abs(cao - thap);
                if (dai < 1000) continue;
                int len = cao >= thap ? 1 : -1;
                var noi = new List<double>();
                foreach (var t in ViTriNoi(dai))
                {
                    double y = thap + len * Math.Round(dai * t / 50) * 50;
                    // Mối nối không nằm trên đầu cột giữa: dời về phía đầu cột biên.
                    foreach (var c in cot.Where(c => y > c.A - 400 && y < c.B + 400)) y = len > 0 ? c.A - 400 : c.B + 400;
                    noi.Add(y);
                }
                kq.Add(new DocKeo(thap, cao, Math.Abs(thap - y0) < 1 || Math.Abs(thap - y1) < 1, noi, Math.Max(0.7, Math.Min(1.6, dai / NuaNhipMau))));
            }
            return kq;
        }

        /// <summary>Chia mỗi mái dốc thành 2 đoạn (tới 12 m) hoặc 3 đoạn như mẫu; mái dài hơn thì thêm đoạn để không đoạn nào quá 12 m (chở bằng xe thường).</summary>
        public static double[] ViTriNoi(double dai)
        {
            if (dai < 6000) return new double[0];
            if (dai <= 12000) return new[] { 0.5 };
            if (dai * 0.384 <= 12000) return new[] { 0.352, 0.736 };
            int n = (int)Math.Ceiling(dai / 11900);
            return Enumerable.Range(1, n - 1).Select(i => (double)i / n).ToArray();
        }

        private DocKeo? DocTai(double y) => CacDoc.FirstOrDefault(d => y >= Math.Min(d.YThap, d.YCao) - 1 && y <= Math.Max(d.YThap, d.YCao) + 1);
        private static double DaiDe(DocKeo d) => (d.TaiBien ? 990 : 500) * Math.Min(1, d.K);

        /// <summary>Chiều cao kèo đo đứng tại các mốc dọc mái dốc (khoảng cách từ mép thấp).</summary>
        private static List<(double S, double Sau)> MocSau(DocKeo d)
        {
            var kq = new List<(double, double)> { (DaiDe(d), SauDauCot * d.K) };
            for (int i = 0; i < d.Noi.Count; i++)
                kq.Add((Math.Abs(d.Noi[i] - d.YThap), (d.Noi.Count == 1 ? (SauNoi1 + SauNoi2) / 2 : i == 0 ? SauNoi1 : SauNoi2) * d.K));
            kq.Add((d.Dai, SauDinh * d.K));
            return kq;
        }

        /// <summary>Cao độ mặt dưới kèo tại y.</summary>
        private double ZDuoiKeo(double y)
        {
            y = Kep(y);
            if (!KeoTrenCot || DocTai(y) is not { } d) return Mai.ZDuoiKeo(y, MatCot);
            var moc = MocSau(d);
            double s = Math.Abs(y - d.YThap);
            double ZMoc(int i) => Mai.Zt(d.YThap + d.Len * moc[i].S) - moc[i].Sau;
            if (s <= moc[0].S) return ZMoc(0);   // bản đế nằm ngang
            for (int i = 0; i + 1 < moc.Count; i++)
                if (s <= moc[i + 1].S) return ZMoc(i) + (ZMoc(i + 1) - ZMoc(i)) * (s - moc[i].S) / (moc[i + 1].S - moc[i].S);
            return ZMoc(moc.Count - 1);
        }

        /// <summary>Đỉnh cột bê tông dưới kèo thép (dưới bản đế và lớp vữa).</summary>
        private double ZDinhCotDuoiKeo(double sa, double sb) => Math.Min(ZDuoiKeo(sa), ZDuoiKeo(sb)) - DayDe - DayVua;

        private void VeKeoThep()
        {
            // Khoảng kèo: chạy liên tục trên đầu cột bê tông; khung thép thì ngắt ở mặt cột.
            var khoang = new List<(double A, double B)>();
            var cot = _cot.OrderBy(c => c.SA).ToList();
            if (KeoTrenCot) { if (CacDoc.Count > 0) khoang.Add((CacDoc.Min(d => Math.Min(d.YThap, d.YCao)), CacDoc.Max(d => Math.Max(d.YThap, d.YCao)))); }
            else for (int i = 0; i + 1 < cot.Count; i++) if (cot[i + 1].SA - cot[i].SB >= 100) khoang.Add((cot[i].SB, cot[i + 1].SA));
            bool TrongKhoang(double y, double du) => khoang.Any(k => y > k.A + du && y < k.B - du);
            bool TrenCotGiua(double y) => cot.Any(c => y > c.SA - 150 && y < c.SB + 150);

            var ngat = new List<double>();   // chỗ cánh dưới ngắt ở bản bích
            foreach (var d in CacDoc)
            {
                double goc = Math.Atan2(Mai.Zt(d.YCao) - Mai.Zt(d.YThap), d.Dai);
                foreach (var y in d.Noi.Where(y => TrongKhoang(y, 300)))
                {
                    // Bản bích vuông góc cánh trên: mặt dưới lệch về phía đỉnh.
                    double yd = y;
                    for (int l = 0; l < 3; l++) yd = y + d.Len * (Mai.Zt(y) - ZDuoiKeo(yd)) * Math.Sin(goc) * Math.Cos(goc);
                    var o = P(US(y), Mai.Zt(y)); var od = P(US(yd), ZDuoiKeo(yd));
                    int h = Math.Sign(US(d.YCao) - US(d.YThap));
                    double sau = (od - o).DoDai;
                    foreach (var x in new[] { -DayBich, 0 }) TamXoay(o, h * goc, x, -sau - 101.7, x + DayBich, 80);
                    Chen("NX_KEO_NOI_TREN", HinhKeoMau.NoiTren, o, h, goc);
                    Chen("NX_KEO_NOI_DUOI", HinhKeoMau.NoiDuoi, od, h, goc);
                    ngat.Add(yd);
                }
            }
            // Mối nối ở đỉnh mái: bản bích đứng.
            var dinh = Mai.Noc.Where(n => CacDoc.Count(d => Math.Abs(d.YCao - n) < 1) == 2 && TrongKhoang(n, 300) && !TrenCotGiua(n)).ToList();
            foreach (var n in dinh)
            {
                var o = P(US(n), Mai.Zt(n)); var od = P(US(n), ZDuoiKeo(n));
                foreach (var x in new[] { -DayBich, 0 }) TamXoay(o, 0, x, od.Y - o.Y - 108.7, x + DayBich, 89.4);
                Chen("NX_KEO_DINH_TREN", HinhKeoMau.DinhTren, o, 1, 0);
                Chen("NX_KEO_DINH_DUOI", HinhKeoMau.DinhDuoi, od, 1, 0);
                ngat.Add(n);
            }

            // Cánh trên, cánh dưới: mỗi cánh hai nét.
            foreach (var (a, b) in khoang)
            {
                double le = KeoTrenCot ? 10 : 0;
                var gay = Mai.Noc.Concat(Mai.Mat.SelectMany(m => new[] { m.Y0, m.Y1 })).ToList();
                var tren = gay.Where(y => y > a + le && y < b - le).Append(a + le).Append(b - le).Distinct().OrderBy(y => y).ToList();
                foreach (var dz in new[] { 0, -DayCanh }) DaTuyen("KT-KETCAU", tren.Select(y => P(US(y), Mai.Zt(y) + dz)), false);

                var moc = gay.Concat(CacDoc.SelectMany(d => MocSau(d).Select(m => d.YThap + d.Len * m.S))).Concat(CacDoc.SelectMany(d => d.Noi));
                if (!KeoTrenCot) moc = moc.Concat(MatCot.SelectMany(m => new[] { m.YMat, m.YMat + m.Huong * Mai.KetCau.NachDai }));
                // Cánh dưới bắt đầu từ mép trong bản đế.
                double da = a, db = b;
                if (KeoTrenCot)
                {
                    if (DocTai(a) is { TaiBien: true, Len: 1 } d0) da = a + DaiDe(d0);
                    if (DocTai(b) is { TaiBien: true, Len: -1 } d1) db = b - DaiDe(d1);
                }
                var mocY = moc.Where(y => y > da + 1 && y < db - 1).ToList();
                double tu = da;
                foreach (var g in ngat.Where(y => y > da && y < db).OrderBy(y => y).Append(double.NaN))
                {
                    double den = double.IsNaN(g) ? db : g - DayBich;
                    var ys = mocY.Where(y => y > tu + 1 && y < den - 1).Append(tu).Append(den).Distinct().OrderBy(y => y).ToList();
                    foreach (var dz in new[] { 0, 10.0 }) DaTuyen("KT-KETCAU", ys.Select(y => P(US(y), ZDuoiKeo(y) + dz)), false);
                    if (!double.IsNaN(g)) tu = g + DayBich;
                }
            }
            if (KeoTrenCot) VeDauKeo(cot);
            else
            {
                // Khung thép: đầu kèo bắt vào cánh cột bằng bản bích đứng, bu lông như mối nối đỉnh.
                foreach (var (a, b) in khoang)
                    foreach (var (y, trong) in new[] { (a, 1), (b, -1) })
                    {
                        int h = Math.Sign(US(y + trong) - US(y));
                        double zt = Mai.Zt(y), zd = ZDuoiKeo(y);
                        HinhChuNhat("KT-KETCAU", Math.Min(US(y), US(y) + h * DayBich), zd - 108.7, Math.Max(US(y), US(y) + h * DayBich), zt);
                        Chen("NX_KEO_COT_TREN", NuaPhai(HinhKeoMau.DinhTren, false), P(US(y), zt), h, 0);
                        Chen("NX_KEO_COT_DUOI", NuaPhai(HinhKeoMau.DinhDuoi, true), P(US(y), zd), h, 0);
                    }
            }
            VeXaGo(TrongKhoang);
        }

        /// <summary>Đầu kèo trên cột biên: bản đế, vữa đệm, bản bịt đầu, sườn xiên như mẫu; cột giữa: bản đế trên đầu cột.</summary>
        private void VeDauKeo(List<(double SA, double SB, double Z0, double Z1, string Ma, ChanCotKc? De, TietDienKc? Td, bool TheoB, CotKc? Vat)> cot)
        {
            void De(double ya, double yb, double z)
            {
                double u0 = Math.Min(US(ya), US(yb)), u1 = Math.Max(US(ya), US(yb));
                HinhChuNhat("KT-KETCAU", u0, z - DayDe, u1, z);
                var vua = DaGiac.TuHop(new Hop(u0, z - DayDe - DayVua, u1, z - DayDe));
                DaTuyen("KT-MC-THAY", vua, true);
                _to.Them(new ToMau("KT-MC-HATCH", vua, MauToMau.BeTongLot) { TyLeMau = MauVatLieu.Vua(_sIn) });
                // Hai hàng bu lông neo, cách mép bản đế 160 (đủ chỗ sườn hai đầu), đai ốc nằm trên bản đế hoặc trên cánh dưới kèo.
                double mep = Math.Min(160, (u1 - u0) / 4);
                foreach (var (u, h) in new[] { (u0 + mep, 1), (u1 - mep, -1) })
                {
                    double y = US(0) == 0 ? u / US(1) : (u - US(0)) / (US(1) - US(0));
                    ChenNeo(P(u, Math.Max(z, NamTrongDe(y) ? z : ZDuoiKeo(y) + 10)), h);
                }
            }
            bool NamTrongDe(double y) => CacDoc.Any(d => d.TaiBien && Math.Abs(y - d.YThap) <= DaiDe(d) + 1);
            foreach (var d in CacDoc.Where(d => d.TaiBien))
            {
                double y0 = d.YThap, y1 = y0 + d.Len * DaiDe(d), z = ZDuoiKeo(y0), goc = Math.Atan2(Mai.Zt(d.YCao) - Mai.Zt(y0), d.Dai);
                De(y0, y1, z);
                foreach (var x in new[] { 10, 22 }) Duong("KT-KETCAU", P(US(y0 + d.Len * x), z), P(US(y0 + d.Len * x), Mai.Zt(y0 + d.Len * x) - DayCanh));
                foreach (var x in new[] { 0, 16 })
                {
                    double ya = y1 - d.Len * x, h = Mai.Zt(ya) - DayCanh - z, yb = ya - d.Len * h * Math.Tan(goc);
                    Duong("KT-KETCAU", P(US(ya), z), P(US(yb), Mai.Zt(yb) - DayCanh));
                }
            }
            foreach (var c in cot.Where(c => !CacDoc.Any(d => d.TaiBien && c.SA <= d.YThap + 1 && c.SB >= d.YThap - 1)))
            {
                double z = Math.Min(ZDuoiKeo(c.SA), ZDuoiKeo(c.SB));
                De(c.SA, c.SB, z);
                foreach (var y in new[] { c.SA, c.SB }) if (ZDuoiKeo(y) > z + 1) Duong("KT-KETCAU", P(US(y), z), P(US(y), ZDuoiKeo(y)));
            }
        }

        /// <summary>Xà gồ chữ Z trên bản đỡ hai bu lông, cách 1200 theo mái như mẫu; xà gồ biên đặt đứng ở mép cột.</summary>
        private void VeXaGo(Func<double, double, bool> trongKhoang)
        {
            double cao = Mai.KetCau.XaGoCao + Mai.DaySongTon - DayMaiTam, k = cao / 250;
            var hong = Mai.CuaTroi.Where(c => _cat >= Math.Min(c.X0, c.X1) - 1 && _cat <= Math.Max(c.X0, c.X1) + 1).Select(c => (A: c.YTim - c.Rong / 2, B: c.YTim + c.Rong / 2)).ToList();
            foreach (var d in CacDoc)
            {
                double goc = Math.Atan2(Mai.Zt(d.YCao) - Mai.Zt(d.YThap), d.Dai), buoc = 1200 * Math.Cos(goc);
                int h = Math.Sign(US(d.YCao) - US(d.YThap));
                for (double s = d.TaiBien && Mai.ChanMai != null ? Math.Max(400, (d.Len > 0 ? Mai.MepTon0 - d.YThap : d.YThap - Mai.MepTon1) + TuongChanMaiDinhVi.TonThoMang + 150) : 817; s <= d.Dai - 250; s += buoc)
                {
                    double y = d.YThap + d.Len * s;
                    if (!NocGioGiuXaGo && hong.Any(x => y > x.A - 100 && y < x.B + 100)) continue;
                    Chen("NX_XAGO_Z", HinhKeoMau.XaGo, P(US(y), Mai.Zt(y)), h, goc, k);
                }
                if (d.TaiBien && Mai.ChanMai == null) Chen("NX_XAGO_BIEN", HinhKeoMau.XaGoBien, P(US(d.YThap), Mai.Zt(d.YThap)), h, 0, k);
            }
        }

        /// <summary>Kèo bị cắt trên mặt cắt dọc: tiết diện chữ I như mẫu (cánh 12, bụng 12).</summary>
        private void VeKeoChuI(double u, double z0, double z1, double rong)
        {
            HinhChuNhat("KT-KETCAU", u - rong / 2, z1 - DayCanh, u + rong / 2, z1);
            HinhChuNhat("KT-KETCAU", u - rong / 2, z0, u + rong / 2, z0 + DayCanh);
            foreach (var x in new[] { -DayCanh / 2, DayCanh / 2 }) Duong("KT-KETCAU", P(u + x, z0 + DayCanh), P(u + x, z1 - DayCanh));
        }

        // ───────────── bu lông neo ─────────────

        /// <summary>Bu lông neo M24 chôn sâu 25d theo quy tắc chân cột của phần mềm (bản vẽ mẫu không vẽ bu lông ở đầu cột).</summary>
        private const double NeoD = 24, NeoL = 600, NeoMoc = 100;

        /// <summary>Chèn bu lông neo đứng, gốc ở mặt trên bản đế; <paramref name="huong"/>: móc bẻ sang phải (+1) hay trái (−1).</summary>
        private void ChenNeo(Diem o, int huong)
        {
            const string ten = "NX_BULONG_NEO_M24";
            if (!_to.Khoi.ContainsKey(ten)) _to.Khoi[ten] = KhoiNeo(ten);
            _to.Them(new ChenKhoi { Lop = "KT-KETCAU", TenKhoi = ten, ViTri = o, LatX = huong < 0 });
        }

        private static KhoiVe KhoiNeo(string ten)
        {
            const string L = "KT-KETCAU"; const double r = NeoD / 2;
            var k = new KhoiVe { Ten = ten, RongX = 2 * NeoMoc, CaoY = 2 * NeoL };
            void Hcn(double x, double y0, double y1) => k.ThucThe.Add(new DaTuyen(L, new[] { new Diem(-x, y0), new Diem(x, y0), new Diem(x, y1), new Diem(-x, y1) }, true));
            Hcn(27, 0, 4);                       // long đen
            foreach (var (y0, y1) in new[] { (4.0, 24.0), (24.0, 44.0) })   // hai đai ốc
            {
                Hcn(20.8, y0, y1);
                foreach (var x in new[] { -10.4, 10.4 }) k.ThucThe.Add(new DuongThang(L, new Diem(x, y0), new Diem(x, y1)));
            }
            Hcn(r, 44, 64);                      // đầu ren nhô
            for (double y = 48; y < 63; y += 4) k.ThucThe.Add(new DuongThang(L, new Diem(-r, y), new Diem(r, y + 2)));
            // Thân và móc chôn trong bê tông.
            k.ThucThe.Add(new DaTuyen(L, new[] { new Diem(-r, 0), new Diem(-r, -NeoL - r), new Diem(NeoMoc, -NeoL - r), new Diem(NeoMoc, -NeoL + r), new Diem(r, -NeoL + r), new Diem(r, 0) }, false));
            k.ThucThe.Add(new DuongThang("KT-MD-TRUC", new Diem(0, 75), new Diem(0, -NeoL)));
            return k;
        }

        /// <summary>Chân cột thép theo mô hình kết cấu: thân cột xuống tới bản đế dưới nền, sườn, bu lông neo chôn trong cổ móng.</summary>
        private void VeChanCotThep(double a, double b, ChanCotKc cc, TietDienKc td, bool theoB)
        {
            double tim = (a + b) / 2, z = _m.KetCau.ZMatMong, zd = z + HinhChanCot.CaoBanDe(cc);
            foreach (var u in new[] { a, b }) Duong("KT-KETCAU", P(u, zd), P(u, 0));
            var hinh = HinhChanCot.Ve(cc, td, theoB, false).ToList();
            foreach (var n in hinh.Where(n => n.Phan == HinhChanCot.Phan.Vua && n.Diem.Count() > 2))
                ToVung("KT-MC-HATCH", n.Diem.Select(p => P(tim + p.U, z + p.V)).ToList(), Array.Empty<Hop>(), MauToMau.BeTongLot, MauVatLieu.Vua(_sIn));
            foreach (var n in hinh)
                DaTuyen(n.Phan switch { HinhChanCot.Phan.Tim => "KT-MD-TRUC", HinhChanCot.Phan.Vua => "KT-MC-THAY", _ => "KT-KETCAU" }, n.Diem.Select(p => P(tim + p.U, z + p.V)).ToList(), n.Kin);
        }

        /// <summary>Hình mối nối đỉnh bỏ sườn phía cột: chỉ giữ sườn phía kèo; bỏ luôn phần nhô trên cánh kèo khi <paramref name="duoi"/> = false.</summary>
        private static string[] NuaPhai(string[] hinh, bool duoi) => hinh.Where(d =>
        {
            var p = d.Split(' ').Skip(2).Select(t => t.Split(',').Select(v => double.Parse(v, CultureInfo.InvariantCulture)).ToArray()).ToList();
            if (!duoi && p.Max(q => q[1]) > 0) return false;
            return !(p.Min(q => q[0]) < -60);
        }).ToArray();

        private void TamXoay(Diem o, double goc, double x0, double y0, double x1, double y1)
        {
            double c = Math.Cos(goc), s = Math.Sin(goc);
            DaTuyen("KT-KETCAU", new[] { (x0, y0), (x1, y0), (x1, y1), (x0, y1) }.Select(p => P(o.X + p.Item1 * c - p.Item2 * s, o.Y + p.Item1 * s + p.Item2 * c)), true);
        }

        /// <summary>Chèn hình mẫu thành block; <paramref name="huong"/> = −1 thì lật cho mái dốc lên phía trái.</summary>
        private void Chen(string ten, string[] hinh, Diem o, int huong, double goc, double k = 1)
        {
            if (!_to.Khoi.ContainsKey(ten)) _to.Khoi[ten] = DungKhoi(ten, hinh);
            _to.Them(new ChenKhoi { Lop = "KT-KETCAU", TenKhoi = ten, ViTri = o, Goc = huong * goc * 180 / Math.PI, TyLe = k, LatX = huong < 0 });
        }

        private static KhoiVe DungKhoi(string ten, string[] hinh)
        {
            var kq = new KhoiVe { Ten = ten };
            foreach (var dong in hinh)
            {
                var f = dong.Split(' ');
                string lop = f[0] switch { "G" => "KT-XAGO", "C" => "KT-MAI-VIEN", "T" => "KT-MD-TRUC", _ => "KT-KETCAU" };
                var d = f.Skip(2).Select(t => t.Split(',')).Select(t => new Diem(double.Parse(t[0], CultureInfo.InvariantCulture), double.Parse(t[1], CultureInfo.InvariantCulture))).ToList();
                if (f[1] == "H") kq.ThucThe.Add(new ToMau(lop, d, MauToMau.Dac));
                else if (f[1] == "L" && d.Count == 2) kq.ThucThe.Add(new DuongThang(lop, d[0], d[1]));
                else kq.ThucThe.Add(new DaTuyen(lop, d, f[1] == "P"));
            }
            var hop = kq.ThucThe.OfType<DuongThang>().SelectMany(l => new[] { l.Dau, l.Cuoi }).ToList();
            kq.RongX = 2 * hop.Max(p => Math.Abs(p.X)); kq.CaoY = 2 * hop.Max(p => Math.Abs(p.Y));
            return kq;
        }
    }
}
