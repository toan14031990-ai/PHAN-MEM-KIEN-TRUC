using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Structural.CauHinh;

namespace NhaXuong.Structural.ThietKeThep
{
    public enum NhomKiemTra { Ben, OnDinhTongThe, OnDinhCucBo, DoManh, BienDang }

    /// <summary>Một mục kiểm tra: công thức có thay số, giá trị, giới hạn, hệ số sử dụng = giá trị / giới hạn.</summary>
    public sealed class MucKiemTra
    {
        public NhomKiemTra Nhom { get; set; }
        public string Ten { get; set; } = "";
        public string CongThuc { get; set; } = "";
        public double GiaTri { get; set; }
        public double GioiHan { get; set; }
        public double HeSo => GioiHan > 0 ? GiaTri / GioiHan : 0;
        public bool Dat => HeSo <= 1 + 1e-9;
        public string ToHop { get; set; } = "";
        public string ViTri { get; set; } = "";
        public string DonVi { get; set; } = "";
        /// <summary>Nóc gió: bộ phận phải tăng cỡ khi mục này không đạt.</summary>
        internal BoPhanNocGio Bo { get; set; }
        public static string TenNhom(NhomKiemTra n) => n switch
        {
            NhomKiemTra.Ben => "Bền",
            NhomKiemTra.OnDinhTongThe => "Ổn định tổng thể",
            NhomKiemTra.OnDinhCucBo => "Ổn định cục bộ",
            NhomKiemTra.DoManh => "Độ mảnh",
            _ => "Biến dạng",
        };
    }

    /// <summary>Một cặp nội lực tại một điểm (N nén âm như bộ giải; đơn vị kN, kNm).</summary>
    public readonly record struct NoiLucDiem(double N, double M, double V);

    /// <summary>Một điểm kiểm tra trên cấu kiện: toạ độ dọc cấu kiện s (m), tham số tiết diện vát (0 = nách kèo hoặc chân cột vát, 1 = thân kèo hoặc đầu cột) và nội lực theo từng tổ hợp.</summary>
    public sealed class DiemCauKien
    {
        public double S { get; set; }
        public double ThamSoVat { get; set; } = 1;
        public NoiLucDiem[] NoiLuc { get; set; } = Array.Empty<NoiLucDiem>();
        public string ViTri { get; set; } = "";
    }

    public enum LoaiCauKien { CotBien, CotGiua, Keo, CotHoi, DamSan, DamPhu }

    /// <summary>Một cấu kiện (cột, kèo một nhịp, cột hồi) của một khung, với nội lực tổ hợp tại các điểm và thông số chiều dài tính toán.</summary>
    public sealed class CauKienKhung
    {
        public string Ma { get; set; } = "";
        public string Khung { get; set; } = "";
        public LoaiCauKien Loai { get; set; }
        public List<DiemCauKien> Diem { get; set; } = new();
        /// <summary>Mã các tổ hợp nguy hiểm (song song với NoiLuc của mỗi điểm).</summary>
        public List<string> ToHop { get; set; } = new();
        public double ChieuDai { get; set; }
        /// <summary>Điểm giữa cấu kiện trên khung (m), để ghi hệ số sử dụng lên hình.</summary>
        public double YGiua { get; set; }
        public double ZGiua { get; set; }
        /// <summary>Chiều dài tính toán trong mặt phẳng khung (m) và cách tính.</summary>
        public double Lx { get; set; }
        public string CanCuLx { get; set; } = "";
        /// <summary>Các điểm giằng ngoài mặt phẳng (toạ độ s, m) – cột, cột hồi.</summary>
        public List<double> DiemGiang { get; set; } = new();
        /// <summary>Kèo: chiều dài tính toán ngoài mặt phẳng khi cánh trên / cánh dưới chịu nén (m).</summary>
        public double LyCanhTren { get; set; }
        public double LyCanhDuoi { get; set; }
        /// <summary>Mô men thêm từ gió hồi (cột hồi), kNm tại giữa cột, cộng vào mọi tổ hợp.</summary>
        public double MGioHoi { get; set; }
        /// <summary>Cột khung: Σ(Is/ls) của các kèo nối vào đỉnh cột (mm³) và chân ngàm – để tính μ theo độ cứng cột ứng viên.</summary>
        public double TongIsTrenLs { get; set; }
        public bool ChanNgam { get; set; }
        public string DienGiaiGioHoi { get; set; } = "";
        /// <summary>Đoạn cột các tầng dưới của cột chỉ vát tầng trên cùng: luôn dùng tiết diện đầy đủ, bỏ qua tiết diện chân đoạn vát.</summary>
        public bool KhongVat { get; set; }
    }

    /// <summary>Kết quả kiểm tra một cấu kiện với một tiết diện.</summary>
    public sealed class KetQuaCauKien
    {
        public CauKienKhung CauKien { get; set; } = null!;
        public TietDienKc TietDien { get; set; } = null!;
        public TietDienKc? Nach { get; set; }
        public List<MucKiemTra> Muc { get; } = new();
        public MucKiemTra? QuyetDinh => Muc.OrderByDescending(m => m.HeSo).FirstOrDefault();
        public double HeSoMax => Muc.Count == 0 ? 0 : Muc.Max(m => m.HeSo);
        public bool Dat => Muc.All(m => m.Dat);
    }

    /// <summary>Kiểm tra cấu kiện chữ I (cột, kèo, cột hồi) theo TCVN 5575: bền, ổn định trong / ngoài mặt phẳng, ổn định cục bộ, độ mảnh.</summary>
    public sealed class KiemTraCauKienI
    {
        private readonly CauHinhThietKeThep _c;
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;
        internal static string S(double v, string f = "0.##") => v.ToString(f, Iv).Replace('.', ',');

        public KiemTraCauKienI(CauHinhThietKeThep c) { _c = c; }

        private double GammaC(LoaiCauKien l) => l is LoaiCauKien.Keo or LoaiCauKien.DamSan or LoaiCauKien.DamPhu ? _c.GammaC.Keo : _c.GammaC.Cot;

        /// <summary>Tên tiết diện; cấu kiện vát ghi thêm tiết diện đầu kia (kèo: nách, cột: chân).</summary>
        public static string TenTd(TietDienKc td, TietDienKc? nach) => nach == null ? td.Ten : $"{td.Ten} / {(nach.H < td.H ? "chân" : "nách")} {nach.Ten}";

        /// <summary>Tiết diện tại tham số vát s (0 = nách kèo hoặc chân cột, 1 = thân kèo hoặc đầu cột).</summary>
        public static TietDienKc TaiDiem(TietDienKc td, TietDienKc? nach, double s)
        {
            if (nach == null || s >= 1 - 1e-9 || Math.Abs(nach.H - td.H) < 0.5) return td;
            var t = TietDienKc.NoiSuyI(nach, td, Math.Max(0, s));
            t.E = td.E;
            return t;
        }

        /// <param name="nach">Kèo vát: tiết diện nách. Cột vát: tiết diện chân (<paramref name="td"/> là đầu cột).</param>
        public KetQuaCauKien KiemTra(CauKienKhung ck, TietDienKc td, TietDienKc? nach)
        {
            var kq = new KetQuaCauKien { CauKien = ck, TietDien = td, Nach = ck.KhongVat ? null : nach };
            Chay(ck, td, nach, kq, double.PositiveInfinity);
            return kq;
        }

        /// <summary>Hệ số sử dụng lớn nhất của cấu kiện, không lập thuyết minh – dùng khi dò thư viện (hàng triệu lần, nên không cấp phát danh sách hay chuỗi).
        /// Vượt <paramref name="dungSai"/> thì dừng sớm, trả về hệ số lớn nhất tính tới lúc đó.</summary>
        public double HeSoNhanh(CauKienKhung ck, TietDienKc td, TietDienKc? nach, double dungSai = double.PositiveInfinity) => Chay(ck, td, nach, null, dungSai);

        /// <param name="kq">Nơi ghi các mục kiểm tra kèm công thức; null = chỉ cần hệ số (<see cref="HeSoNhanh"/>).</param>
        private double Chay(CauKienKhung ck, TietDienKc td, TietDienKc? nach, KetQuaCauKien? kq, double dungSai)
        {
            bool nhanh = kq == null;
            if (ck.KhongVat) nach = null;
            double heSoMax = 0;
            var vl = _c.VatLieu;
            double eM = vl.E, gc = GammaC(ck.Loai);
            double tMax = Math.Max(Math.Max(td.Tf, td.Tw), nach != null ? Math.Max(nach.Tf, nach.Tw) : 0);
            double f = vl.FTheoDay(tMax), fv = vl.HeSoCat * f;
            int nTh = ck.ToHop.Count;
            bool laKeo = ck.Loai is LoaiCauKien.Keo or LoaiCauKien.DamSan or LoaiCauKien.DamPhu;
            // Mục này có phải ghi vào kết quả không (chưa có, hoặc bất lợi hơn mục cùng tên). Chuỗi công thức chỉ dựng khi trả về true.
            bool Can(string ten, double gt, double gh)
            {
                double h = gh > 0 ? gt / gh : 0;
                if (h > heSoMax) heSoMax = h;
                if (kq == null) return false;
                foreach (var m in kq.Muc) if (m.Ten == ten) return !(m.HeSo >= gt / gh);
                return true;
            }
            void Ghi(NhomKiemTra n, string ten, double gt, double gh, string ct, string th = "", string vt = "", string dv = "")
            {
                kq!.Muc.RemoveAll(m => m.Ten == ten);
                kq.Muc.Add(new MucKiemTra { Nhom = n, Ten = ten, GiaTri = gt, GioiHan = gh, CongThuc = ct, ToHop = th, ViTri = vt, DonVi = dv });
            }
            double MGio(DiemCauKien d) => ck.MGioHoi > 0 ? ck.MGioHoi * 4 * (d.S / ck.ChieuDai) * (1 - d.S / ck.ChieuDai) : 0;

            // ── 1. Bền tại mọi điểm (tiết diện tại điểm) ──
            foreach (var d in ck.Diem)
            {
                var t = TaiDiem(td, nach, d.ThamSoVat);
                var (sT, sF) = TieuChuanThep.MoMenTinh(t);
                double hw = t.H - 2 * t.Tf;
                for (int k = 0; k < nTh; k++)
                {
                    var nl = d.NoiLuc[k];
                    double mAdd = MGio(d);
                    double n = Math.Abs(nl.N) * 1e3, m = (Math.Abs(nl.M) + mAdd) * 1e6, v = Math.Abs(nl.V) * 1e3;
                    double wx = t.Ix / (t.H / 2);
                    double sig = n / t.A + m / wx;
                    if (Can("Ứng suất pháp", sig, f * gc)) Ghi(NhomKiemTra.Ben, "Ứng suất pháp", sig, f * gc, $"σ = N/A + M/Wx = {S(n / 1e3, "0.#")}·10³/{S(t.A, "0")} + {S(m / 1e6, "0.#")}·10⁶/{S(wx, "0")} = {S(sig, "0.#")} MPa ≤ f·γc = {S(f)}·{S(gc)} = {S(f * gc, "0.#")} MPa", ck.ToHop[k], d.ViTri, "MPa");
                    double tau = v * sT / (t.Ix * t.Tw);
                    if (Can("Ứng suất tiếp", tau, fv * gc)) Ghi(NhomKiemTra.Ben, "Ứng suất tiếp", tau, fv * gc, $"τ = V·S/(Ix·tw) = {S(v / 1e3, "0.#")}·10³·{S(sT, "0")}/({S(t.Ix, "0.###E+0")}·{S(t.Tw)}) = {S(tau, "0.#")} MPa ≤ fv·γc = {S(fv * gc, "0.#")} MPa", ck.ToHop[k], d.ViTri, "MPa");
                    double s1 = n / t.A + m * (hw / 2) / t.Ix, t1 = v * sF / (t.Ix * t.Tw);
                    double std = Math.Sqrt(s1 * s1 + 3 * t1 * t1);
                    if (Can("Ứng suất tương đương (mép bụng)", std, 1.15 * f * gc)) Ghi(NhomKiemTra.Ben, "Ứng suất tương đương (mép bụng)", std, 1.15 * f * gc, $"σtđ = √(σ1² + 3τ1²) = √({S(s1, "0.#")}² + 3·{S(t1, "0.#")}²) = {S(std, "0.#")} MPa ≤ 1,15·f·γc = {S(1.15 * f * gc, "0.#")} MPa", ck.ToHop[k], d.ViTri, "MPa");
                }
                if (nhanh && heSoMax > dungSai) return heSoMax;
            }

            // ── 2. Độ mảnh ──
            // Tiết diện dùng cho ổn định tổng thể: thân kèo, thân cột; cột vát lấy tiết diện giữa chân và đầu để tính độ mảnh,
            // còn ứng suất ổn định kiểm tra tại từng điểm với tiết diện của điểm đó.
            bool cotVat = !laKeo && nach != null;
            var tdOd = cotVat ? CotVat.TuongDuong(nach!, td) : td;
            double ix = Math.Sqrt(tdOd.Ix / tdOd.A), iy = Math.Sqrt(tdOd.Iy / tdOd.A);
            double lx = ck.Lx * 1000;
            if (ck.TongIsTrenLs > 0)
            {
                double nKc = ck.TongIsTrenLs / (tdOd.Ix / (ck.ChieuDai * 1000));
                double mu = TieuChuanThep.MuCotKhung(nKc, ck.ChanNgam);
                lx = mu * ck.ChieuDai * 1000;
                ck.Lx = lx / 1000;
                if (!nhanh) ck.CanCuLx = $"{(cotVat ? $"cột vát, Ic lấy tại tiết diện giữa h = {S(tdOd.H, "0")} mm; " : "")}cột khung tự do chuyển vị ngang, chân {(ck.ChanNgam ? "ngàm: μ = √((n + 0,56)/(n + 0,14))" : "khớp: μ = 2√(1 + 0,38/n)")}, n = Σ(Is/ls)/(Ic/lc) = {S(nKc, "0.###")} → μ = {S(mu, "0.###")}, lx = μ·H = {S(lx, "0")} mm";
            }
            var doanGiang = new List<(double A, double B)>();
            if (!laKeo)
            {
                var dg = ck.DiemGiang.Concat(new[] { 0.0, ck.ChieuDai }).Distinct().OrderBy(x => x).ToList();
                for (int i = 0; i + 1 < dg.Count; i++) if (dg[i + 1] - dg[i] > 1e-3) doanGiang.Add((dg[i], dg[i + 1]));
            }
            // Các đoạn kiểm tra ngoài mặt phẳng; Tren: cánh trên nén (chỉ dùng với kèo, dầm)
            var doan = new List<(double A, double B, double Ly, TruongHopPsi Psi, string Ten, bool Tren)>(4);
            if (laKeo)
            {
                doan.Add((0, ck.ChieuDai, ck.LyCanhTren * 1000, TruongHopPsi.HaiDiemGiangTroLen, "cánh trên nén (giằng bởi xà gồ)", true));
                doan.Add((0, ck.ChieuDai, ck.LyCanhDuoi * 1000, TruongHopPsi.HaiDiemGiangTroLen, "cánh dưới nén (giằng bởi thanh chống xiên)", false));
            }
            else foreach (var (a, b) in doanGiang) doan.Add((a, b, (b - a) * 1000, TruongHopPsi.PhanBoCanhTren, nhanh ? "" : $"đoạn {S(a, "0.##")}–{S(b, "0.##")} m", false));
            double lyMax = laKeo ? Math.Max(ck.LyCanhTren, ck.LyCanhDuoi) * 1000 : doanGiang.Max(x => x.B - x.A) * 1000;
            double lamX = lx / ix, lamY = lyMax / iy;
            double lbx = TieuChuanThep.LamDaQuyUoc(lamX, f, eM), lby = TieuChuanThep.LamDaQuyUoc(lamY, f, eM);
            double phiX = TieuChuanThep.Phi(lbx, LoaiDuongCong.B), phiY = TieuChuanThep.Phi(lby, LoaiDuongCong.C);
            double nMax = 0; int kN = 0;
            for (int k = 0; k < nTh; k++) foreach (var d in ck.Diem) if (-d.NoiLuc[k].N > nMax) { nMax = -d.NoiLuc[k].N; kN = k; }
            double alphaM = Math.Max(0.5, nMax * 1e3 / (Math.Min(phiX, phiY) * tdOd.A * f * gc));
            double lamGh = Math.Max(_c.DoManhGioiHan.CotNhoNhat, 180 - 60 * Math.Min(1, alphaM));
            if (Can("Độ mảnh trong mặt phẳng λx", lamX, lamGh)) Ghi(NhomKiemTra.DoManh, "Độ mảnh trong mặt phẳng λx", lamX, lamGh, $"λx = lx/ix = {S(lx, "0")}/{S(ix, "0.#")} = {S(lamX, "0.#")} ≤ [λ] = 180 − 60α = {S(lamGh, "0.#")} (α = {S(Math.Min(1, alphaM), "0.###")})", "", "", "");
            if (Can("Độ mảnh ngoài mặt phẳng λy", lamY, lamGh)) Ghi(NhomKiemTra.DoManh, "Độ mảnh ngoài mặt phẳng λy", lamY, lamGh, $"λy = ly/iy = {S(lyMax, "0")}/{S(iy, "0.#")} = {S(lamY, "0.#")} ≤ [λ] = {S(lamGh, "0.#")}", "", "", "");
            if (nhanh && heSoMax > dungSai) return heSoMax;

            // ── 3. Ổn định tổng thể ──
            double it = TieuChuanThep.It(tdOd);
            for (int k = 0; k < nTh; k++)
            {
                double n = 0, mMax = 0; DiemCauKien? dM = null;
                foreach (var d in ck.Diem)
                {
                    n = Math.Max(n, -d.NoiLuc[k].N);
                    double mm = Math.Abs(d.NoiLuc[k].M) + MGio(d);
                    if (mm > mMax) { mMax = mm; dM = d; }
                }
                double nN = n * 1e3;
                // 3a. Trong mặt phẳng: N/(φe·A) ≤ f·γc (cấu kiện nén – uốn)
                if (cotVat)
                {
                    foreach (var d in ck.Diem)
                    {
                        double nD = -d.NoiLuc[k].N * 1e3;
                        var t = TaiDiem(td, nach, d.ThamSoVat);
                        if (nD <= 1e-3 * t.A * f) continue;
                        double mD = Math.Abs(d.NoiLuc[k].M), e = mD * 1e6 / nD, lxD = lamX * Math.Sqrt(t.Ix / t.A);
                        double phiE = TieuChuanThep.PhiE(t, lxD, e, f, eM), sig = nD / (phiE * t.A);
                        if (Can("Ổn định trong mặt phẳng (nén – uốn)", sig, f * gc)) Ghi(NhomKiemTra.OnDinhTongThe, "Ổn định trong mặt phẳng (nén – uốn)", sig, f * gc,
                            $"cột vát, λ̄x = {S(lbx, "0.###")} theo tiết diện giữa; tại {d.ViTri}: h = {S(t.H, "0")} mm, A = {S(t.A, "0")} mm²; e = M/N = {S(mD, "0.#")}/{S(nD / 1e3, "0.#")} = {S(e, "0")} mm; φe = {S(phiE, "0.###")} (Ježek, tiết diện thực); " +
                            $"N/(φe·A) = {S(nD, "0")}/({S(phiE, "0.###")}·{S(t.A, "0")}) = {S(sig, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa", ck.ToHop[k], d.ViTri, "MPa");
                    }
                }
                else if (nN > 1e-3 * tdOd.A * f)
                {
                    double wx = tdOd.Ix / (tdOd.H / 2);
                    // kèo vát: M lấy ngoài đoạn nách (thân kèo) – trong đoạn nách tiết diện lớn hơn đã kiểm tra bền; cột: M lớn nhất chiều dài cột
                    double mOd = mMax;
                    if (laKeo)
                    {
                        double mThan = -1;
                        foreach (var d in ck.Diem) if (d.ThamSoVat >= 1 - 1e-9) mThan = Math.Max(mThan, Math.Abs(d.NoiLuc[k].M));
                        if (mThan >= 0) mOd = mThan;
                    }
                    double e = mOd * 1e6 / nN, m = e * tdOd.A / wx;
                    double phiE = TieuChuanThep.PhiE(tdOd, lx, e, f, eM);
                    double sig = nN / (phiE * tdOd.A);
                    if (Can("Ổn định trong mặt phẳng (nén – uốn)", sig, f * gc)) Ghi(NhomKiemTra.OnDinhTongThe, "Ổn định trong mặt phẳng (nén – uốn)", sig, f * gc,
                        $"lx = {S(lx, "0")} mm, λ̄x = {S(lbx, "0.###")}; e = M/N = {S(mOd, "0.#")}/{S(n, "0.#")} = {S(e, "0")} mm; m = e·A/Wx = {S(m, "0.###")}; φe = {S(phiE, "0.###")} (Ježek, tiết diện thực); " +
                        $"N/(φe·A) = {S(nN, "0")}/({S(phiE, "0.###")}·{S(tdOd.A, "0")}) = {S(sig, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa", ck.ToHop[k], dM?.ViTri ?? "", "MPa");
                }
                // 3b. Ngoài mặt phẳng / ổn định tổng thể khi uốn
                foreach (var (a, b, ly, psiTh, ten, tren) in doan)
                {
                    // kèo: chỉ xét điểm thân kèo có mô men làm nén cánh tương ứng (M > 0 nén cánh trên)
                    bool Trong(DiemCauKien d) => d.S >= a - 1e-6 && d.S <= b + 1e-6
                        && (!laKeo || d.ThamSoVat >= 1 - 1e-9 && (tren ? d.NoiLuc[k].M >= 0 : d.NoiLuc[k].M < 0));
                    double l3a = a + (b - a) / 3, l3b = b - (b - a) / 3;
                    double mSeg = 0, nLon = double.NegativeInfinity, mGiua3 = -1;
                    bool coDiem = false;
                    foreach (var d in ck.Diem)
                    {
                        if (!Trong(d)) continue;
                        coDiem = true;
                        double mD = Math.Abs(d.NoiLuc[k].M) + MGio(d);
                        mSeg = Math.Max(mSeg, mD);
                        nLon = Math.Max(nLon, -d.NoiLuc[k].N);
                        if (d.S >= l3a - 1e-6 && d.S <= l3b + 1e-6) mGiua3 = Math.Max(mGiua3, mD);
                    }
                    if (!coDiem) continue;
                    double mGiua = laKeo ? mSeg : Math.Max(0.5 * mSeg, mGiua3 >= 0 ? mGiua3 : mSeg);
                    double nSeg = Math.Max(0, nLon) * 1e3;
                    if (cotVat)
                    {
                        // Mỗi điểm với tiết diện của nó; điểm ngoài một phần ba giữa lấy nửa mô men (như quy tắc cho cột không đổi tiết diện).
                        foreach (var d in ck.Diem)
                        {
                            if (!Trong(d)) continue;
                            var t = TaiDiem(td, nach, d.ThamSoVat);
                            double mD = Math.Abs(d.NoiLuc[k].M);
                            NgoaiMatPhang(t, d.S >= l3a - 1e-6 && d.S <= l3b + 1e-6 ? mD : 0.5 * mD, mD, TieuChuanThep.It(t), nhanh ? "" : $"{ten}, tại s = {S(d.S, "0.##")} m (h = {S(t.H, "0")} mm)");
                        }
                        continue;
                    }
                    NgoaiMatPhang(tdOd, mGiua, mSeg, it, ten);

                    void NgoaiMatPhang(TietDienKc tdOd, double mGiua, double mSeg, double it, string ten)
                    {
                    double iyS = Math.Sqrt(tdOd.Iy / tdOd.A), lamYs = ly / iyS, lbyS = TieuChuanThep.LamDaQuyUoc(lamYs, f, eM);
                    double phiYs = TieuChuanThep.Phi(lbyS, LoaiDuongCong.C);
                    var pb = TieuChuanThep.PhiB(tdOd, ly, f, eM, psiTh);
                    double wx = tdOd.Ix / (tdOd.H / 2);
                    if (nSeg > 1e-3 * tdOd.A * f)
                    {
                        double mx = mGiua * 1e6 / nSeg * tdOd.A / wx;
                        var (c, cMax) = TieuChuanThep.HeSoC(tdOd, mx, lamYs, phiYs, pb.PhiB, f, eM, mGiua * 1e6 / (nSeg * tdOd.H), it);
                        double sig = nSeg / (c * phiYs * tdOd.A);
                        if (Can("Ổn định ngoài mặt phẳng", sig, f * gc)) Ghi(NhomKiemTra.OnDinhTongThe, "Ổn định ngoài mặt phẳng", sig, f * gc,
                            $"{ten}: ly = {S(ly, "0")} mm, λy = {S(lamYs, "0.#")}, φy = {S(phiYs, "0.###")}; M = {S(mGiua, "0.#")} kNm, N = {S(nSeg / 1e3, "0.#")} kN, mx = {S(mx, "0.###")}; " +
                            $"φb = {S(pb.PhiB, "0.###")}; c = {S(c, "0.###")} (c_max = {S(cMax, "0.###")}); N/(c·φy·A) = {S(sig, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa", ck.ToHop[k], ten, "MPa");
                    }
                    if (mSeg > 1e-6)
                    {
                        double sig = mSeg * 1e6 / (pb.PhiB * wx) + nSeg / tdOd.A;
                        if (Can("Ổn định tổng thể khi uốn (φb)", sig, f * gc)) Ghi(NhomKiemTra.OnDinhTongThe, "Ổn định tổng thể khi uốn (φb)", sig, f * gc,
                            $"{ten}: lo = {S(ly, "0")} mm; α = {S(pb.Alpha, "0.##")}, ψ = {S(pb.Psi, "0.###")}, φ1 = {S(pb.Phi1, "0.###")} → φb = {S(pb.PhiB, "0.###")}; " +
                            $"M/(φb·Wx) + N/A = {S(mSeg, "0.#")}·10⁶/({S(pb.PhiB, "0.###")}·{S(wx, "0")}) + {S(nSeg / 1e3, "0.#")}·10³/{S(tdOd.A, "0")} = {S(sig, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa", ck.ToHop[k], ten, "MPa");
                    }
                    }
                }
                if (nhanh && heSoMax > dungSai) return heSoMax;
            }

            // ── 4. Ổn định cục bộ (tại điểm, tiết diện tại điểm) ──
            foreach (var d in ck.Diem)
            {
                var t = TaiDiem(td, nach, d.ThamSoVat);
                double hw = t.H - 2 * t.Tf, b0 = (t.B - t.Tw) / 2;
                double canh = b0 / t.Tf;
                double ghCanh = laKeo ? TieuChuanThep.GioiHanCanhDam(f, eM) : TieuChuanThep.GioiHanCanhNen(Math.Max(lbx, lby), f, eM);
                if (Can("Bản cánh b0/tf", canh, ghCanh)) Ghi(NhomKiemTra.OnDinhCucBo, "Bản cánh b0/tf", canh, ghCanh, laKeo
                    ? $"b0/tf = {S(b0, "0.#")}/{S(t.Tf)} = {S(canh, "0.##")} ≤ 0,5√(E/f) = {S(ghCanh, "0.##")}"
                    : $"b0/tf = {S(b0, "0.#")}/{S(t.Tf)} = {S(canh, "0.##")} ≤ (0,36 + 0,1λ̄)√(E/f) = {S(ghCanh, "0.##")} (λ̄ = {S(Math.Max(lbx, lby), "0.##")})", "", d.ViTri);
                double lw = hw / t.Tw * Math.Sqrt(f / eM);
                if (laKeo)
                {
                    if (lw <= 3.5)
                    {
                        if (Can("Bản bụng λ̄w", lw, 3.5)) Ghi(NhomKiemTra.OnDinhCucBo, "Bản bụng λ̄w", lw, 3.5, $"λ̄w = (hw/tw)√(f/E) = ({S(hw, "0")}/{S(t.Tw)})·√({S(f)}/{S(eM, "0")}) = {S(lw, "0.##")} ≤ 3,5: không cần kiểm tra ổn định bản bụng", "", d.ViTri);
                    }
                    else
                    {
                        if (Can("Bản bụng λ̄w (cấu tạo)", lw, _c.SuonBung.LamDaMax)) Ghi(NhomKiemTra.OnDinhCucBo, "Bản bụng λ̄w (cấu tạo)", lw, _c.SuonBung.LamDaMax, $"λ̄w = {S(lw, "0.##")} > 3,5: đặt sườn ngang a = {S(_c.SuonBung.KhoangCachTheoHw)}hw; λ̄w ≤ {S(_c.SuonBung.LamDaMax)}", "", d.ViTri);
                        double a = _c.SuonBung.KhoangCachTheoHw * hw;
                        for (int k = 0; k < nTh; k++)
                        {
                            var nl = d.NoiLuc[k];
                            double sig = Math.Abs(nl.N) * 1e3 / t.A + Math.Abs(nl.M) * 1e6 * (hw / 2) / t.Ix, tau = Math.Abs(nl.V) * 1e3 / (t.Tw * hw);
                            var (tl, sCr, tCr) = TieuChuanThep.OnDinhOBung(t, a, sig, tau, f, fv, eM);
                            if (Can("Ổn định ô bản bụng (có sườn)", tl, gc)) Ghi(NhomKiemTra.OnDinhCucBo, "Ổn định ô bản bụng (có sườn)", tl, gc, $"a = {S(a, "0")} mm; σ = {S(sig, "0.#")}, σcr = {S(sCr, "0.#")}; τ = {S(tau, "0.#")}, τcr = {S(tCr, "0.#")} MPa; √((σ/σcr)² + (τ/τcr)²) = {S(tl, "0.###")} ≤ γc = {S(gc)}", ck.ToHop[k], d.ViTri);
                        }
                    }
                }
                else
                {
                    for (int k = 0; k < nTh; k++)
                    {
                        var nl = d.NoiLuc[k];
                        double n = -nl.N * 1e3, m = Math.Abs(nl.M) * 1e6;
                        double sig = n / t.A + m * (hw / 2) / t.Ix, sig1 = n / t.A - m * (hw / 2) / t.Ix;
                        double tau = Math.Abs(nl.V) * 1e3 / (t.Tw * hw);
                        double gh = TieuChuanThep.GioiHanBungNenUon(Math.Max(lbx, lby), Math.Max(sig, 1e-6), sig1, tau, f, eM);
                        if (Can("Bản bụng hw/tw", hw / t.Tw, gh)) Ghi(NhomKiemTra.OnDinhCucBo, "Bản bụng hw/tw", hw / t.Tw, gh, $"hw/tw = {S(hw, "0")}/{S(t.Tw)} = {S(hw / t.Tw, "0.#")} ≤ [hw/tw] = {S(gh, "0.#")} (σ = {S(sig, "0.#")}, σ1 = {S(sig1, "0.#")}, α = {S(sig > 0 ? (sig - sig1) / sig : 0, "0.##")})", ck.ToHop[k], d.ViTri);
                    }
                }
                if (nhanh && heSoMax > dungSai) return heSoMax;
            }
            return heSoMax;
        }
    }
}
