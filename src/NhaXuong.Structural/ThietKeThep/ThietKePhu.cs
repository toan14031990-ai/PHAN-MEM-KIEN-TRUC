using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using static NhaXuong.Structural.ThietKeThep.KiemTraCauKienI;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Kết quả một cấu kiện phụ (xà gồ, dầm cầu trục, giằng): số liệu, các mục kiểm tra, tiết diện chọn.</summary>
    public sealed class KetQuaCauKienPhu
    {
        public string Ten { get; set; } = "";
        public string SoBo { get; set; } = "";
        public string TietDien { get; set; } = "";
        public TietDienKc? Td { get; set; }
        public List<string> SoLieu { get; } = new();
        public List<MucKiemTra> Muc { get; } = new();
        public double HeSoMax => Muc.Count == 0 ? 0 : Muc.Max(m => m.HeSo);
        public bool Dat => Muc.All(m => m.Dat);
        public string GhiChu { get; set; } = "";
        /// <summary>Xà gồ mái: khoảng cách đã chọn theo mặt dốc, mm (null: không đổi).</summary>
        public double? KhoangCach { get; set; }
        public double KgM => Td?.KgM ?? 0;
        /// <summary>Số liệu đầu vào dạng số (để xuất kiểm chứng tính tay).</summary>
        public Dictionary<string, object> ThamSo { get; } = new();
    }

    public sealed class KetQuaPhu
    {
        public KetQuaCauKienPhu? XaGo { get; set; }
        public List<(int CauTruc, KetQuaCauKienPhu Kq)> DamCauTruc { get; } = new();
        public KetQuaCauKienPhu? GiangMai { get; set; }
        public KetQuaCauKienPhu? GiangCot { get; set; }
        /// <summary>Thanh chống dọc nhà ở giữa chiều cao cột (nhà cao).</summary>
        public KetQuaCauKienPhu? ThanhChongCot { get; set; }
        /// <summary>Nóc gió: khung, liên kết, xà gồ, ổn định dọc nhà (rỗng khi không có nóc gió).</summary>
        public List<KetQuaCauKienPhu> NocGio { get; } = new();
        /// <summary>Tường chắn mái: trụ và chân trụ, xà gồ (rỗng khi không có).</summary>
        public List<KetQuaCauKienPhu> ChanMai { get; } = new();
        /// <summary>Cỡ nóc gió, tường chắn mái phải tăng so với mô hình đang tính; null khi không đổi.</summary>
        public NocGioTuChon? NocGioTang { get; set; }
        public ChanMaiTuChon? ChanMaiTang { get; set; }
        public IEnumerable<KetQuaCauKienPhu> TatCa => new[] { XaGo, GiangMai, GiangCot, ThanhChongCot }.Concat(DamCauTruc.Select(d => d.Kq)).Concat(NocGio).Concat(ChanMai).Where(x => x != null)!;

        /// <summary>Ghi tiết diện đã chọn vào mục ketCau (và chiều cao dầm cầu trục vào cauTruc[i].damCauTruc để vai cột khớp).</summary>
        public void GhiVaoMoHinh(CongTrinh ct)
        {
            ct.KetCau ??= new KetCauKhaiBao();
            if (XaGo?.Td is TietDienKc x)
                ct.KetCau.XaGoMai = new XaGoKhaiBao { Loai = x.Dang == DangTietDien.Z ? LoaiXaGo.Z : LoaiXaGo.C, H = x.H, B = x.B, C = x.Tf, T = x.Tw, KhoangCach = XaGo.KhoangCach ?? ct.KetCau.XaGoMai?.KhoangCach };
            if (DamCauTruc.Count > 0)
            {
                var lon = DamCauTruc.Select(d => d.Kq.Td!).OrderByDescending(t => t.A).First();
                ct.KetCau.DamCauTruc = new TietDienIKhaiBao { H = lon.H, B = lon.B, Tw = lon.Tw, Tf = lon.Tf };
                foreach (var c in ct.CauTruc)
                {
                    c.DamCauTruc ??= new Core.MoHinh.DamCauTruc();
                    c.DamCauTruc.ChieuCao = lon.H; c.DamCauTruc.BeRongCanh = lon.B;
                }
            }
            if (GiangMai?.Td != null) ct.KetCau.GiangMai = GiangMai.TietDien;
            if (GiangCot?.Td != null) ct.KetCau.GiangCot = GiangCot.TietDien;
            if (ThanhChongCot?.Td != null) ct.KetCau.ThanhChongCot = ThanhChongCot.TietDien;
            GhiTuChon(ct);
        }

        /// <summary>Ghi cỡ nóc gió, tường chắn mái đã tăng vào ketCau.tuChon; trả về true khi có thay đổi. Cỡ cũ của bộ phận không phải tăng thêm được giữ.</summary>
        internal bool GhiTuChon(CongTrinh ct)
        {
            if (NocGioTang == null && ChanMaiTang == null) return false;
            var t = (ct.KetCau ??= new KetCauKhaiBao()).TuChon ??= new TuChonKhaiBao();
            if (NocGioTang != null) t.NocGio = NocGioTang;
            if (ChanMaiTang is { } c) t.ChanMai = new ChanMaiTuChon { Tru = c.Tru ?? t.ChanMai?.Tru, BuocXaGo = c.BuocXaGo ?? t.ChanMai?.BuocXaGo };
            return true;
        }
    }

    /// <summary>Thiết kế cấu kiện phụ: xà gồ mái (uốn xiên), dầm cầu trục (tải bánh xe di động), giằng mái / giằng cột (gần đúng).</summary>
    public sealed class ThietKePhu
    {
        private readonly CauHinhThietKeThep _c;
        public ThietKePhu(CauHinhThietKeThep c) { _c = c; }

        public KetQuaPhu ThietKe(CongTrinh ct, MoHinhDaDung m, KetQuaTaiTrong tai, LapTaiTrong l, bool tuChon)
        {
            var kq = new KetQuaPhu();
            kq.XaGo = XaGo(m, tai, l, tuChon);
            for (int i = 0; i < tai.CauTruc.Count; i++) kq.DamCauTruc.Add((i, DamCauTruc(m, tai.CauTruc[i], tuChon)));
            (kq.GiangMai, kq.GiangCot) = Giang(m, tai, tuChon);
            NocGioVaChanMai(kq, m, tai, l, tuChon);
            return kq;
        }

        /// <summary>Kết cấu thép đặt trên mái: nóc gió, tường chắn mái (nhà khung thép và khung BTCT dùng chung).</summary>
        internal void NocGioVaChanMai(KetQuaPhu kq, MoHinhDaDung m, KetQuaTaiTrong tai, LapTaiTrong l, bool tuChon)
        {
            var ng = new ThietKeNocGio(_c); var cm = new ThietKeChanMai(_c);
            if (tuChon)
            {
                var (a, coNg) = ng.TuChon(m, tai, l); var (b, coCm) = cm.TuChon(m, tai);
                kq.NocGio.AddRange(a); kq.ChanMai.AddRange(b); kq.NocGioTang = coNg; kq.ChanMaiTang = coCm;
            }
            else { kq.NocGio.AddRange(ng.ThietKe(m, tai, l)); kq.ChanMai.AddRange(cm.ThietKe(m, tai)); }
        }

        // ───────────────────────── xà gồ ─────────────────────────

        /// <summary>Đặc trưng tiết diện C / Z thành mỏng theo đường trung bình: Ix, Wx, Iy, Wy (trục song song bụng qua trọng tâm).</summary>
        public static (double Ix, double Wx, double Iy, double Wy, double A) DacTrungXaGo(DangTietDien dang, double h, double b, double c, double t)
        {
            double hm = h - t, bm = b - t, cm = c - t / 2;
            double a = t * (hm + 2 * bm + 2 * cm);
            double ix = t * hm * hm * hm / 12 + 2 * bm * t * (hm / 2) * (hm / 2) + 2 * (t * cm * cm * cm / 12 + cm * t * Math.Pow(hm / 2 - cm / 2, 2));
            double iy, wy;
            if (dang == DangTietDien.C)
            {
                double xb = t * (bm * bm + 2 * cm * bm) / a;
                iy = t * (hm * xb * xb + 2 * (bm * bm * bm / 12 + bm * Math.Pow(bm / 2 - xb, 2)) + 2 * cm * Math.Pow(bm - xb, 2));
                wy = iy / Math.Max(xb, bm - xb);
            }
            else
            {
                iy = t * (2 * (bm * bm * bm / 12 + bm * (bm / 2) * (bm / 2)) + 2 * cm * bm * bm);
                wy = iy / bm;
            }
            return (ix, ix / (h / 2), iy, wy, a);
        }

        /// <summary>Khi tự chọn: mỗi lần giảm khoảng cách xà gồ 0,1 m, không dày hơn 0,6 m.</summary>
        private const double BuocGiamXaGo = 0.1, KhoangCachXaGoMin = 0.6;

        internal KetQuaCauKienPhu XaGo(MoHinhDaDung m, KetQuaTaiTrong tai, LapTaiTrong l, bool tuChon)
        {
            var kc = m.KetCau; var mai = l.Mai;
            var kq = new KetQuaCauKienPhu { Ten = "Xà gồ mái", SoBo = kc.XaGoMai.Ten };
            double cosA = mai.CosAlpha, sinA = Math.Sqrt(1 - cosA * cosA);
            double a = kc.KhoangCachXaGoMai / 1000;         // m theo mặt dốc
            double L = m.BuocCot.Max() / 1000;               // m
            int nChong = L * 1000 <= m.QuyTacKetCau.XaGo.BuocMotHang ? 1 : 2;
            double ly = L / (nChong + 1);
            var lop = TinhTinhTai.LopMai(l).Where(x => !x.Ten.StartsWith("Xà gồ")).ToList();
            double g = lop.Sum(x => x.G);                     // kN/m² mặt dốc (không kể xà gồ)
            double gGam = lop.Sum(x => x.G * l.GammaNhom(x.Nhom)) / Math.Max(g, 1e-9);
            var ht = l.Ch.HoatTai.Mai;
            double p = ht.GiaTri, pGam = ht.GammaF;          // kN/m² mặt bằng
            var gio = tai.Gio;
            double ceMin = gio == null ? 0 : gio.Mai0.Values.Concat(gio.Mai90.Values).Select(v => v.Min()).DefaultIfEmpty(0).Min();
            double w = gio == null ? 0 : gio.WDonVi * Math.Abs(Math.Min(0, ceMin) - Math.Max(0, gio.CiDuong));
            double wGam = gio?.GammaF ?? 1.2;
            double f = _c.ThuVien.XaGo.F, gc = _c.GammaC.XaGo, e = _c.VatLieu.E;
            string NhipVaKhoangCach() => $"Nhịp xà gồ L = {S(L, "0.###")} m (bước cột lớn nhất, sơ đồ dầm đơn giản); khoảng cách xà gồ a = {S(a, "0.###")} m theo mặt dốc; độ dốc cos α = {S(cosA, "0.####")}";
            kq.SoLieu.Add($"Thanh chống xà gồ {nChong} hàng → nhịp theo phương yếu ly = L/{nChong + 1} = {S(ly, "0.###")} m");
            kq.SoLieu.Add($"Tĩnh tải lớp mái (không kể xà gồ) g = {S(g, "0.###")} kN/m² mặt dốc, γf trung bình = {S(gGam, "0.###")}; hoạt tải mái p = {S(p, "0.##")} kN/m² mặt bằng, γf = {S(pGam, "0.##")} ({ht.Nguon})");
            if (gio != null) kq.SoLieu.Add($"Gió bốc mái: w = W3s,10·k·Gf·|ce,min − ci| = {S(gio.WDonVi, "0.###")}·|{S(ceMin, "0.##")} − {S(gio.CiDuong, "0.##")}| = {S(w, "0.###")} kN/m², γf = {S(wGam, "0.##")} (bảng gió)");
            kq.SoLieu.Add($"Vật liệu: {_c.ThuVien.XaGo.Nguon}; γc = {S(gc)}");

            List<MucKiemTra> KiemTra(DangTietDien dang, double h, double b, double c, double t, bool nhanh)
            {
                var (ix, wx, iy, wy, ar) = DacTrungXaGo(dang, h, b, c, t);
                double gx = ar * 1e-6 * 78.5 * 1.1;                        // kN/m kể phụ kiện 10 %
                double qD = (g * a * gGam + gx * 1.05) + p * a * cosA * pGam;   // kN/m (đứng; hoạt tải theo mặt bằng × a·cos α)
                double qx = qD * cosA, qy = qD * sinA;
                double qU = w * a * wGam - 0.9 * (g * a + gx) * cosA;     // pháp tuyến, bốc lên
                double mx1 = qx * L * L / 8, my1 = qy * ly * ly / 8, mx2 = Math.Max(0, qU) * L * L / 8;
                double s1 = mx1 * 1e6 / wx + my1 * 1e6 / wy, s2 = mx2 * 1e6 / wx;
                double qTc = (g * a + gx + p * a * cosA) * cosA;
                double dv = 5 * qTc * Math.Pow(L * 1000, 4) / (384 * e * ix);
                var ds = new List<MucKiemTra>
                {
                    new() { Nhom = NhomKiemTra.Ben, Ten = "Uốn xiên (tĩnh + hoạt tải)", GiaTri = s1, GioiHan = f * gc, DonVi = "MPa",
                        CongThuc = nhanh ? "" : $"q = (g·a·γg + gxg·1,05) + p·a·cos α·γp = {S(qD, "0.###")} kN/m; qx = q·cos α = {S(qx, "0.###")}, qy = q·sin α = {S(qy, "0.###")} kN/m; Mx = qx·L²/8 = {S(mx1, "0.###")} kNm, My = qy·ly²/8 = {S(my1, "0.###")} kNm; σ = Mx/Wx + My/Wy = {S(mx1, "0.###")}·10⁶/{S(wx, "0")} + {S(my1, "0.###")}·10⁶/{S(wy, "0")} = {S(s1, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa" },
                    new() { Nhom = NhomKiemTra.Ben, Ten = "Uốn do gió bốc mái", GiaTri = s2, GioiHan = f * gc, DonVi = "MPa",
                        CongThuc = nhanh ? "" : $"qn = w·a·γw − 0,9·(g·a + gxg)·cos α = {S(qU, "0.###")} kN/m; M = qn·L²/8 = {S(mx2, "0.###")} kNm; σ = M/Wx = {S(s2, "0.#")} MPa ≤ {S(f * gc, "0.#")} MPa (cánh dưới chịu nén: cần thanh chống / giằng cánh dưới theo catalogue)" },
                    new() { Nhom = NhomKiemTra.BienDang, Ten = "Độ võng xà gồ", GiaTri = dv, GioiHan = L * 1000 / _c.BienDang.XaGoVong, DonVi = "mm",
                        CongThuc = nhanh ? "" : $"qtc = (g·a + gxg + p·a·cos α)·cos α = {S(qTc, "0.###")} kN/m; δ = 5·qtc·L⁴/(384·E·Ix) = {S(dv, "0.#")} mm ≤ L/{S(_c.BienDang.XaGoVong, "0")} = {S(L * 1000 / _c.BienDang.XaGoVong, "0.#")} mm" },
                };
                return ds;
            }

            var hien = kc.XaGoMai;
            var dangHien = hien.Dang == DangTietDien.Z ? DangTietDien.Z : DangTietDien.C;
            var chon = (dang: dangHien, h: hien.H, b: hien.B, c: hien.Tf, t: hien.Tw);
            if (tuChon)
            {
                bool dat = false;
                var ung = new List<(DangTietDien, double, double, double, double, double)>();
                foreach (var k in _c.ThuVien.XaGo.KichThuoc) foreach (var t in _c.ThuVien.XaGo.T)
                    if (k.H / t <= _c.ThuVien.XaGo.HTrenTMax + 1e-9) ung.Add((dangHien, k.H, k.B, k.C, t, DacTrungXaGo(dangHien, k.H, k.B, k.C, t).A));
                foreach (var u in ung.OrderBy(x => x.Item6))
                {
                    if (KiemTra(u.Item1, u.Item2, u.Item3, u.Item4, u.Item5, true).All(x => x.HeSo <= _c.HeSoSuDung.ToiDa)) { chon = (u.Item1, u.Item2, u.Item3, u.Item4, u.Item5); dat = true; break; }
                }
                // Bước khung lớn, tiết diện nặng nhất vẫn không đủ: giảm dần khoảng cách xà gồ, lấy khoảng cách lớn nhất còn đạt.
                double a0 = a;
                while (!dat && a - BuocGiamXaGo >= KhoangCachXaGoMin - 1e-9)
                {
                    a -= BuocGiamXaGo;
                    foreach (var u in ung.OrderBy(x => x.Item6))
                        if (KiemTra(u.Item1, u.Item2, u.Item3, u.Item4, u.Item5, true).All(x => x.HeSo <= _c.HeSoSuDung.ToiDa)) { chon = (u.Item1, u.Item2, u.Item3, u.Item4, u.Item5); dat = true; break; }
                }
                if (!dat && ung.Count > 0)
                {
                    var u = ung.OrderBy(x => KiemTra(x.Item1, x.Item2, x.Item3, x.Item4, x.Item5, true).Max(k => k.HeSo)).First();
                    chon = (u.Item1, u.Item2, u.Item3, u.Item4, u.Item5);
                }
                if (a < a0 - 1e-9)
                {
                    kq.KhoangCach = Math.Round(a * 1000);
                    kq.SoLieu.Add($"Khoảng cách xà gồ giảm từ {S(a0, "0.###")} m xuống {S(a, "0.###")} m vì nhịp {S(L, "0.###")} m: ở khoảng cách cũ tiết diện lớn nhất trong thư viện chưa đạt.");
                }
            }
            kq.SoLieu.Insert(0, NhipVaKhoangCach());
            kq.Td = TietDienKc.ThepHinhMong(chon.dang, chon.h, chon.b, chon.c, chon.t);
            kq.TietDien = kq.Td.Ten;
            kq.Muc.AddRange(KiemTra(chon.dang, chon.h, chon.b, chon.c, chon.t, false));
            kq.GhiChu = $"Tính theo tiết diện nguyên (chưa xét tiết diện hữu hiệu thành mỏng); Z dùng trục hình học. Khi tự chọn chỉ lấy h/t ≤ {S(_c.ThuVien.XaGo.HTrenTMax, "0")} để hạn chế mất ổn định cục bộ thành mỏng. Kỹ sư đối chiếu bảng khả năng chịu tải của nhà sản xuất xà gồ.";
            return kq;
        }

        // ───────────────────────── dầm cầu trục ─────────────────────────

        /// <summary>Mô men lớn nhất (đơn vị lực × m) và phản lực gối lớn nhất của dầm đơn giản nhịp L dưới đoàn bánh xe P tại các khoảng cách 'viTri' (m).</summary>
        /// <summary>Độ võng lớn nhất (mm) của dầm đơn giản nhịp L (m) dưới đoàn lực P (kN) di động + tải phân bố q (kN/m); EI theo N·mm².
        /// Chồng nghiệm đường đàn hồi của lực tập trung: y(x) = P·b·x·(L² − b² − x²)/(6EIL) với x ≤ a.</summary>
        public static double VongDoanTai(double L, IReadOnlyList<double> viTri, double p, double q, double ei)
        {
            double l = L * 1000, tong = viTri[viTri.Count - 1] * 1000, best = 0;
            const int nViTri = 400, nDiem = 100;
            for (int s = 0; s <= nViTri; s++)
            {
                double x0 = -tong + (l + tong) * s / nViTri;
                var ps = viTri.Select(v => x0 + v * 1000).Where(x => x >= 0 && x <= l).ToList();
                if (ps.Count == 0) continue;
                for (int i = 1; i < nDiem; i++)
                {
                    double x = l * i / nDiem, y = q * x * (l * l * l - 2 * l * x * x + x * x * x) / (24 * ei);
                    foreach (var a in ps)
                    {
                        double b = l - a;
                        y += x <= a ? p * 1e3 * b * x * (l * l - b * b - x * x) / (6 * ei * l) : p * 1e3 * a * (l - x) * (l * l - a * a - (l - x) * (l - x)) / (6 * ei * l);
                    }
                    best = Math.Max(best, y);
                }
            }
            return best;
        }

        public static (double MMax, double VMax, double XDoan) DoanTai(double L, IReadOnlyList<double> viTri, double p)
        {
            double mMax = 0, vMax = 0, xBest = 0;
            double tong = viTri[viTri.Count - 1];
            int n = 2000;
            for (int s = 0; s <= n; s++)
            {
                double x0 = -tong + (L + tong) * s / n;
                var ps = viTri.Select(v => x0 + v).Where(x => x >= 0 && x <= L).ToList();
                if (ps.Count == 0) continue;
                double ra = ps.Sum(x => p * (L - x) / L), rb = ps.Count * p - ra;
                vMax = Math.Max(vMax, Math.Max(ra, rb));
                foreach (var xi in ps)
                {
                    double mm = ra * xi - ps.Where(x => x < xi).Sum(x => p * (xi - x));
                    if (mm > mMax) { mMax = mm; xBest = x0; }
                }
            }
            return (mMax, vMax, xBest);
        }

        private KetQuaCauKienPhu DamCauTruc(MoHinhDaDung m, KetQuaCauTruc ct, bool tuChon)
        {
            var kc = m.KetCau;
            var kq = new KetQuaCauKienPhu { Ten = $"Dầm cầu trục nhịp {ct.Nhip} (Q = {S(ct.SucNang, "0.#")} T)", SoBo = kc.DamCauTruc?.Ten ?? "" };
            var dc = _c.DamCauTruc;
            double L = m.BuocCot.Max() / 1000;
            var banh = new List<double> { 0 };
            for (int i = 1; i < ct.SoBanhMotBen; i++) banh.Add(ct.K * i / (ct.SoBanhMotBen - 1));   // K, B của tải cầu trục đã tính bằng m
            if (ct.SoCauTruc >= 2)
            {
                double kb = banh.Last();
                double cach = ct.BeRong - kb;
                var them = banh.Select(x => kb + cach + x).ToList();
                banh.AddRange(them);
            }
            double psi = ct.SoCauTruc >= 2 ? dc.PsiHaiCauTruc : 1;
            double gf = 1.1, kd = dc.HeSoDong;
            var (m1, v1, _) = DoanTai(L, banh, 1);            // trên P = 1
            int nMot = ct.SoBanhMotBen;
            var (mMot, _, _) = DoanTai(L, banh.Take(nMot).ToList(), 1);
            double rayKgM = kc.Ray?.KgM ?? 0;
            double f0 = _c.VatLieu.FTheoDay(20), e = _c.VatLieu.E, gc = _c.GammaC.DamCauTruc;
            kq.SoLieu.Add($"Nhịp dầm L = {S(L, "0.###")} m (dầm đơn giản); {ct.SoCauTruc} cầu trục, {ct.SoBanhMotBen} bánh/bên, K = {S(ct.K, "0.###")} m, B = {S(ct.BeRong, "0.###")} m; Pmax = {S(ct.PMax, "0.#")} kN, T1 = {S(ct.T1, "0.##")} kN/bánh ({ct.NguonP})");
            kq.SoLieu.Add($"Vị trí bánh xe (m): {string.Join("; ", banh.Select(x => S(x, "0.###")))}; đường ảnh hưởng: ΣM(P = 1) = {S(m1, "0.###")} m, ΣR(P = 1) = {S(v1, "0.###")}");
            kq.ThamSo["L_m"] = L; kq.ThamSo["Pmax_kN"] = ct.PMax; kq.ThamSo["T1_kN"] = ct.T1; kq.ThamSo["banh_m"] = banh.ToArray(); kq.ThamSo["soBanhMotBen"] = nMot;
            kq.ThamSo["psi"] = psi; kq.ThamSo["gammaF"] = gf; kq.ThamSo["kd"] = kd; kq.ThamSo["gammaF1"] = dc.GammaF1; kq.ThamSo["lefHeSo"] = dc.LefHeSo; kq.ThamSo["rayKgM"] = rayKgM;
            kq.SoLieu.Add($"Hệ số: γf = {S(gf)}, hệ số động kd = {S(kd)}, tổ hợp {ct.SoCauTruc} cầu trục ψ = {S(psi)} ({dc.Nguon}); ray {kc.Ray?.Ten} {S(rayKgM, "0.#")} kg/m");

            List<MucKiemTra> KiemTra(TietDienKc t, bool nhanh)
            {
                double f = _c.VatLieu.FTheoDay(Math.Max(t.Tf, t.Tw)), fv = _c.VatLieu.HeSoCat * f;
                double g = (t.KgM + rayKgM) * 9.81e-3 * 1.05;       // kN/m
                double p = ct.PMax * gf * kd * psi;
                double mx = p * m1 + g * L * L / 8 * 1.05, v = p * v1 + g * L / 2 * 1.05;
                double my = ct.T1 * gf * psi * m1;
                double wx = t.Ix / (t.H / 2), wyf = t.Tf * t.B * t.B / 6;
                double s1 = mx * 1e6 / wx + my * 1e6 / wyf;
                var (sT, _) = TieuChuanThep.MoMenTinh(t);
                double tau = v * 1e3 * sT / (t.Ix * t.Tw);
                double iF = t.B * Math.Pow(t.Tf, 3) / 12;
                double lef = dc.LefHeSo * Math.Pow(iF / t.Tw, 1.0 / 3);
                double sLoc = dc.GammaF1 * ct.PMax * gf * kd * 1e3 / (t.Tw * lef);
                var pb = TieuChuanThep.PhiB(t, L * 1000, f, e, TruongHopPsi.TapTrungCanhTren);
                double sOd = mx * 1e6 / (pb.PhiB * wx) + my * 1e6 / wyf;
                double hw = t.H - 2 * t.Tf, lw = hw / t.Tw * Math.Sqrt(f / e), b0 = (t.B - t.Tw) / 2;
                double mTc = ct.PMax * mMot + (t.KgM + rayKgM) * 9.81e-3 * L * L / 8;
                double dv = VongDoanTai(L, banh.Take(nMot).ToList(), ct.PMax, (t.KgM + rayKgM) * 9.81e-3, e * t.Ix);
                string N(Func<string> s) => nhanh ? "" : s();
                return new List<MucKiemTra>
                {
                    new() { Nhom = NhomKiemTra.Ben, Ten = "Ứng suất pháp (cánh trên)", GiaTri = s1, GioiHan = f * gc, DonVi = "MPa",
                        CongThuc = N(() => $"P = Pmax·γf·kd·ψ = {S(ct.PMax, "0.#")}·{S(gf)}·{S(kd)}·{S(psi)} = {S(p, "0.#")} kN; Mx = P·ΣM + α·g·L²/8 = {S(mx, "0.#")} kNm (g = 1,05·(dầm + ray) = {S(g, "0.###")} kN/m, α = 1,05 kể sườn, chi tiết); My = T1·γf·ψ·ΣM = {S(my, "0.##")} kNm; σ = Mx/Wx + My/Wyf = {S(mx, "0.#")}·10⁶/{S(wx, "0")} + {S(my, "0.##")}·10⁶/{S(wyf, "0")} = {S(s1, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa") },
                    new() { Nhom = NhomKiemTra.Ben, Ten = "Ứng suất tiếp (gối)", GiaTri = tau, GioiHan = fv * gc, DonVi = "MPa",
                        CongThuc = N(() => $"V = P·ΣR + α·g·L/2 = {S(v, "0.#")} kN; τ = V·S/(Ix·tw) = {S(tau, "0.#")} MPa ≤ fv·γc = {S(fv * gc, "0.#")} MPa") },
                    new() { Nhom = NhomKiemTra.Ben, Ten = "Ứng suất cục bộ dưới bánh xe", GiaTri = sLoc, GioiHan = f * gc, DonVi = "MPa",
                        CongThuc = N(() => $"lef = {S(dc.LefHeSo)}·∛(If/tw) = {S(dc.LefHeSo)}·∛({S(iF, "0")}/{S(t.Tw)}) = {S(lef, "0")} mm (không kể ray, thiên về an toàn); σloc = γf1·Pmax·γf·kd/(tw·lef) = {S(sLoc, "0.#")} MPa ≤ {S(f * gc, "0.#")} MPa") },
                    new() { Nhom = NhomKiemTra.OnDinhTongThe, Ten = "Ổn định tổng thể (không có dàn hãm)", GiaTri = sOd, GioiHan = f * gc, DonVi = "MPa",
                        CongThuc = N(() => $"lo = L = {S(L * 1000, "0")} mm; α = {S(pb.Alpha, "0.##")}, ψ = {S(pb.Psi, "0.###")}, φ1 = {S(pb.Phi1, "0.###")} → φb = {S(pb.PhiB, "0.###")}; Mx/(φb·Wx) + My/Wyf = {S(sOd, "0.#")} MPa ≤ {S(f * gc, "0.#")} MPa") },
                    new() { Nhom = NhomKiemTra.OnDinhCucBo, Ten = "Bản cánh b0/tf", GiaTri = b0 / t.Tf, GioiHan = TieuChuanThep.GioiHanCanhDam(f, e),
                        CongThuc = N(() => $"b0/tf = {S(b0, "0.#")}/{S(t.Tf)} = {S(b0 / t.Tf, "0.##")} ≤ 0,5√(E/f) = {S(TieuChuanThep.GioiHanCanhDam(f, e), "0.##")}") },
                    new() { Nhom = NhomKiemTra.OnDinhCucBo, Ten = "Bản bụng λ̄w (có ứng suất cục bộ)", GiaTri = lw, GioiHan = 2.5,
                        CongThuc = N(() => $"λ̄w = (hw/tw)√(f/E) = {S(lw, "0.##")} ≤ 2,5: không cần kiểm tra ổn định ô bụng (đặt sườn cấu tạo a ≤ 2hw)") },
                    new() { Nhom = NhomKiemTra.BienDang, Ten = "Độ võng (1 cầu trục, tiêu chuẩn)", GiaTri = dv, GioiHan = L * 1000 / _c.BienDang.DamCauTrucVong, DonVi = "mm",
                        CongThuc = N(() => $"tải tiêu chuẩn 1 cầu trục Pmax = {S(ct.PMax, "0.#")} kN/bánh di động + gtc; δ = max theo vị trí đoàn bánh của Σ đường đàn hồi dầm đơn giản (Mtc = {S(mTc, "0.#")} kNm) = {S(dv, "0.#")} mm ≤ L/{S(_c.BienDang.DamCauTrucVong, "0")} = {S(L * 1000 / _c.BienDang.DamCauTrucVong, "0.#")} mm") },
                };
            }

            var chon = kc.DamCauTruc ?? TietDienKc.ChuI(500, 250, 8, 12);
            if (tuChon)
            {
                var tv = _c.ThuVien.I;
                var ds = new List<TietDienKc>();
                foreach (var h in tv.H) foreach (var b in tv.B) foreach (var tw in tv.Tw) foreach (var tf in tv.Tf)
                {
                    if (b < tv.BTrenHMin * h || b > tv.BTrenHMax * h || b / tf > tv.BTrenTfMax || tf < tw || b < 200) continue;
                    var t = TietDienKc.ChuI(h, b, tw, tf); t.E = e; ds.Add(t);
                }
                foreach (var t in ds.OrderBy(x => x.A))
                    if (KiemTra(t, true).All(x => x.HeSo <= _c.HeSoSuDung.ToiDa)) { chon = t; break; }
            }
            kq.Td = chon; kq.TietDien = chon.Ten;
            kq.Muc.AddRange(KiemTra(chon, false));
            kq.GhiChu = "Chưa kiểm tra mỏi (chế độ làm việc nặng phải kiểm tra theo TCVN 5575) và mối hàn cánh – bụng; ray không kể vào tiết diện.";
            return kq;
        }

        // ───────────────────────── giằng ─────────────────────────

        private (KetQuaCauKienPhu? Mai, KetQuaCauKienPhu? Cot) Giang(MoHinhDaDung m, KetQuaTaiTrong tai, bool tuChon)
        {
            var kc = m.KetCau; var gio = tai.Gio;
            if (gio == null || kc.KhoangGiang.Count == 0) return (null, null);
            int soKhoi = m.KheNhiet.Count + 1;
            double nk = Math.Max(1, kc.KhoangGiang.Count / (double)soKhoi);
            double buoc = kc.KhoangGiang.Max(k => k.X1 - k.X0) / 1000;
            double fd = gio.LucDocNha * gio.GammaF;
            double rong = m.QuyTacKetCau.Giang.RongOGiangMai / 1000;
            // Tường hồi đón gió nhận phần D của lực dọc nhà: Fh = Fd·ceD/(ceD − ceE); nửa trên truyền qua đầu cột hồi vào dàn giằng gió mái ở khoang đầu hồi
            double tyLeD = Math.Abs(gio.CeD90) / Math.Max(1e-6, Math.Abs(gio.CeD90) + Math.Abs(gio.CeE90));
            double fh = fd * tyLeD, fm = fh / 2;
            var ntm = m.CongTrinh.KhoiNha.NhieuTang;
            double zSanTren = kc.NhieuTang && ntm != null ? ntm.CaoDoSan(ntm.SoTang) / 1000.0 : 0, hNha = m.CongTrinh.KhoiNha.CaoDoDinhCot / 1000.0;
            // Xưởng nhiều tầng: tường hồi gối lên sàn tầng trên cùng và mái → mái chỉ nhận nửa phần tường phía trên sàn tầng trên cùng
            if (zSanTren > 0 && hNha > zSanTren) fm = fh * (hNha - zSanTren) / 2 / hNha;
            int soNhip = Math.Max(1, m.CongTrinh.KhoiNha.Nhip.Count);
            // dàn giằng gió mái gối lên các hàng cột dọc, mỗi nhịp là một dàn: phản lực / lực cắt lớn nhất ở đầu dàn V = (Fm/số nhịp)/2
            double vMai = fm / soNhip / 2;
            double dMai = Math.Sqrt(buoc * buoc + rong * rong);
            double nMai = vMai * dMai / buoc;
            var gTd = kc.GiangMai; var cTd = kc.GiangCot;
            double tdc = tai.CauTruc.Sum(c => c.TDoc) * 1.1;
            double hCot = kc.Cot.Where(c => c.Cot.Loai is Core.CauHinh.LoaiCot.Bien).Select(c => c.ChieuDai).DefaultIfEmpty(6000).Max() / 1000;
            int soTang = kc.GiangCotDs.Count > 0 && hCot > 2 * buoc ? 2 : 1;
            double hO = hCot / soTang;
            // Có thanh chống giữa cột: chữ X chia theo cao độ thanh chống, lấy ô cao nhất.
            if (kc.ThanhChongCotDs.Any()) { hO = kc.GiangCotDs.Max(g => Math.Abs(g.Z1 - g.Z0)) / 1000; soTang = Math.Max(1, (int)Math.Round(hCot / hO)); }
            // hàng cột giữa nhận phản lực của hai dàn (Fm/số nhịp), hàng biên một nửa; chia cho các khoang giằng cột của khối + lực hãm dọc cầu trục
            double fCot = fm;
            var nt = m.CongTrinh.KhoiNha.NhieuTang;
            if (kc.NhieuTang && nt != null)
            {
                // Xưởng nhiều tầng: nửa dưới tường hồi truyền qua sàn tầng (sàn cứng trong mặt phẳng) cũng về giằng cột → ô dưới cùng nhận toàn bộ Fh
                fCot = fh; soTang = Math.Max(soTang, nt.SoTang); hO = nt.CaoTang(1) / 1000.0;
            }
            double rHang = soNhip > 1 ? fCot / soNhip : fCot / 2;
            double vCot = rHang / nk + tdc / nk;
            double dCot = Math.Sqrt(buoc * buoc + hO * hO);
            double nCot = vCot * dCot / buoc;
            bool coCt = m.CongTrinh.CauTruc.Count > 0;

            KetQuaCauKienPhu Mot(string ten, TietDienKc soBo, double n, double lDai, bool laMai)
            {
                var kq = new KetQuaCauKienPhu { Ten = ten, SoBo = soBo.Ten };
                List<MucKiemTra> KiemTra(TietDienKc t)
                {
                    bool tron = t.Dang == DangTietDien.Tron;
                    double gc = tron ? _c.GammaC.GiangTron : _c.GammaC.Giang, f = _c.VatLieu.FTheoDay(Math.Max(t.Tw, t.H / 4));
                    double an = tron ? Math.PI * Math.Pow(t.H - 2.5, 2) / 4 : t.A;  // thanh ren: trừ ren ≈ 2,5 mm đường kính
                    double s = n * 1e3 / an;
                    var ds = new List<MucKiemTra>
                    {
                        new() { Nhom = NhomKiemTra.Ben, Ten = "Bền chịu kéo", GiaTri = s, GioiHan = f * gc, DonVi = "MPa",
                            CongThuc = $"N = {S(n, "0.##")} kN; σ = N/An = {S(n * 1e3, "0")}/{S(an, "0")} = {S(s, "0.#")} MPa ≤ f·γc = {S(f)}·{S(gc)} = {S(f * gc, "0.#")} MPa{(tron ? " (An tại chân ren)" : "")}" },
                    };
                    if (!tron)
                    {
                        double i = Math.Sqrt(t.Iy / t.A) * (t.Ten.StartsWith("2") ? 1 : 0.62);  // thép góc đơn: i_min ≈ 0,62·i trục song song cánh
                        double lam = lDai * 1000 / 2 / i, gh = coCt ? _c.DoManhGioiHan.GiangKeoCoCauTruc : _c.DoManhGioiHan.GiangKeo;
                        ds.Add(new MucKiemTra { Nhom = NhomKiemTra.DoManh, Ten = "Độ mảnh thanh kéo", GiaTri = lam, GioiHan = gh,
                            CongThuc = $"λ = (d/2)/i_min = {S(lDai * 500, "0")}/{S(i, "0.#")} = {S(lam, "0.#")} ≤ {S(gh, "0")} (giằng chữ thập, nút giao giữa)" });
                    }
                    return ds;
                }
                var chon = soBo;
                if (tuChon)
                {
                    var ds = new List<TietDienKc>();
                    // Thép tròn lớn nhất vẫn không đủ (nhà cao, nhịp lớn) thì chuyển sang thép góc
                    if (soBo.Dang == DangTietDien.Tron) ds.AddRange(_c.ThuVien.GiangTron.OrderBy(d => d).Select(TietDienKc.Tron));
                    ds.AddRange(_c.ThuVien.GiangGoc.Select(DungKetCau.DocTenTietDien).OrderBy(x => x.A));
                    foreach (var t in ds)
                        if (KiemTra(t).All(x => x.HeSo <= _c.HeSoSuDung.ToiDa)) { chon = t; break; }
                }
                kq.Td = chon; kq.TietDien = chon.Ten;
                kq.Muc.AddRange(KiemTra(chon));
                kq.SoLieu.Add($"Lực gió dọc nhà lên hai tường hồi (tính toán) Fd = {S(gio.LucDocNha, "0.##")}·{S(gio.GammaF)} = {S(fd, "0.##")} kN; tường đón gió Fh = Fd·ceD/(ceD + |ceE|) = {S(fd, "0.#")}·{S(tyLeD, "0.###")} = {S(fh, "0.##")} kN; {(zSanTren > 0 ? $"mái nhận nửa phần tường trên sàn tầng trên cùng Fm = Fh·(H − zsàn)/2H = {S(fm, "0.##")} kN" : $"nửa trên vào mái Fm = Fh/2 = {S(fm, "0.##")} kN")}; {soKhoi} khối nhiệt độ, {S(nk, "0.#")} khoang giằng mỗi khối, bước khoang {S(buoc, "0.##")} m");
                if (laMai) kq.SoLieu.Add($"Dàn giằng gió mái ở khoang đầu hồi, mỗi nhịp một dàn gối lên hàng cột dọc ({soNhip} nhịp): lực cắt đầu dàn V = Fm/{soNhip}/2 = {S(vMai, "0.##")} kN; thanh xiên d = √({S(buoc, "0.##")}² + {S(rong, "0.##")}²) = {S(dMai, "0.##")} m → N = V·d/bước = {S(n, "0.##")} kN (chỉ thanh chịu kéo làm việc)");
                else kq.SoLieu.Add($"Giằng cột: hàng cột nhận {(fCot > fm ? "toàn bộ lực tường hồi (dàn mái + sàn tầng)" : "phản lực dàn mái")} R = {S(rHang, "0.##")} kN (hàng giữa nhận hai dàn) + lực hãm dọc cầu trục ΣTdọc·1,1 = {S(tdc, "0.##")} kN, chia {S(nk, "0.#")} khoang: V = {S(vCot, "0.##")} kN; {soTang} ô theo chiều cao, h ô = {S(hO, "0.##")} m, d = {S(dCot, "0.##")} m → N = V·d/bước = {S(n, "0.##")} kN");
                kq.GhiChu = _c.Giang.Nguon + (kq.Dat ? "" : " – KHÔNG có tiết diện trong thư viện đạt: tăng số khoang giằng, dùng giằng kép hoặc thép hình, kỹ sư quyết định.");
                return kq;
            }
            return (Mot("Giằng mái (chữ thập)", gTd, nMai, dMai, true), Mot("Giằng cột (chữ thập)", cTd, nCot, dCot, false));
        }
    }
}
