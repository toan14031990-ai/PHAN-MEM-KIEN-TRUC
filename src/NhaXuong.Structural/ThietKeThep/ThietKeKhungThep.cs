using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using static NhaXuong.Structural.ThietKeThep.KiemTraCauKienI;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Kiểm tra biến dạng (TTGH II) của một khung.</summary>
    public sealed class KetQuaBienDang
    {
        public string Khung { get; set; } = "";
        public string Ten { get; set; } = "";
        public LoaiCauKien Nhom { get; set; }
        public string ViTri { get; set; } = "";
        public double GiaTri { get; set; }     // mm
        public double ChieuDai { get; set; }   // mm (L hoặc H)
        public double MauSo { get; set; }      // [L/n] → n
        public double GioiHan => ChieuDai / MauSo;
        public double HeSo => GiaTri / GioiHan;
        public string ToHop { get; set; } = "";
        /// <summary>Mô men quán tính của nhóm cấu kiện chi phối khi tính (mm⁴) – để quy đổi gần đúng khi đổi tiết diện.</summary>
        public double IGoc { get; set; }
    }

    /// <summary>Kết quả chọn tiết diện một nhóm cấu kiện (cột biên, cột giữa, kèo, cột hồi).</summary>
    public sealed class KetQuaNhom
    {
        public LoaiCauKien Loai { get; set; }
        public string Ten => Loai switch { LoaiCauKien.CotBien => "Cột biên", LoaiCauKien.CotGiua => "Cột giữa", LoaiCauKien.Keo => "Kèo (xà ngang)", LoaiCauKien.DamSan => "Dầm sàn chính", LoaiCauKien.DamPhu => "Dầm sàn phụ", _ => "Cột hồi" };
        public TietDienKc SoBo { get; set; } = null!;
        public TietDienKc? NachSoBo { get; set; }
        public TietDienKc TietDien { get; set; } = null!;
        public TietDienKc? Nach { get; set; }
        public List<KetQuaCauKien> CauKien { get; set; } = new();
        public List<KetQuaBienDang> BienDang { get; set; } = new();
        public double HeSoSoBo { get; set; }
        public double HeSoMax => Math.Max(CauKien.Count == 0 ? 0 : CauKien.Max(c => c.HeSoMax), BienDang.Count == 0 ? 0 : BienDang.Max(b => b.HeSo));
        public bool Dat => CauKien.All(c => c.Dat) && BienDang.All(b => b.HeSo <= 1 + 1e-9);
        public string QuyetDinh
        {
            get
            {
                var m = CauKien.SelectMany(c => c.Muc.Select(x => (c, x))).OrderByDescending(x => x.x.HeSo).FirstOrDefault();
                var b = BienDang.OrderByDescending(x => x.HeSo).FirstOrDefault();
                if (b != null && (m.x == null || b.HeSo > m.x.HeSo)) return $"{b.Ten} ({b.Khung})";
                return m.x == null ? "" : $"{m.x.Ten} – {m.c.CauKien.Ma} khung {m.c.CauKien.Khung}";
            }
        }
        public double KhoiLuongKg { get; set; }
        public int SoUngVien { get; set; }
        public string GhiChu { get; set; } = "";
    }

    /// <summary>Kết quả thiết kế thép của công trình.</summary>
    public sealed class KetQuaThietKeThep
    {
        public CongTrinh CongTrinh { get; set; } = null!;
        public MoHinhDaDung MoHinh { get; set; } = null!;
        public KetQuaTaiTrong Tai { get; set; } = null!;
        public List<KetQuaNhom> Nhom { get; } = new();
        public List<string> NhatKy { get; } = new();
        public DanhSachThongBao ThongBao { get; } = new();
        public List<(string Khung, SoDoKhung So, PhanTichNoiLuc Pt)> Khung { get; } = new();
        public KetQuaPhu? Phu { get; set; }
        public CauHinhThietKeThep CauHinh { get; set; } = null!;
        public int SoVongLap { get; set; }
        public bool HoiTu { get; set; }
    }

    /// <summary>Thiết kế khung thép: lấy nội lực từ bộ giải (mốc 6), kiểm tra mọi cấu kiện, dò thư viện chọn tiết diện nhẹ nhất đạt,
    /// cập nhật vào mô hình (ketCau) rồi giải lại đến khi tiết diện ổn định.</summary>
    public sealed partial class ThietKeKhungThep
    {
        private readonly CauHinhThietKeThep _c;
        private readonly CauHinhTaiTrong _chTai;
        private readonly KhaiBaoTaiTrong _kbTai;
        private readonly CauHinhNoiLuc _chNl;
        private readonly KhaiBaoNoiLuc _kbNl;
        private readonly QuyTacThietKe? _qt;
        private readonly QuyTacKienTruc? _qkt;
        private readonly QuyTacKetCau? _qkc;
        private readonly KiemTraCauKienI _kt;
        public int SoVongToiDa { get; set; } = 12;
        /// <summary>false: chỉ kiểm tra tiết diện hiện có (không chọn lại).</summary>
        public bool TuChon { get; set; } = true;

        public ThietKeKhungThep(CauHinhThietKeThep? c = null, CauHinhTaiTrong? chTai = null, KhaiBaoTaiTrong? kbTai = null, CauHinhNoiLuc? chNl = null, KhaiBaoNoiLuc? kbNl = null,
            QuyTacThietKe? qt = null, QuyTacKienTruc? qkt = null, QuyTacKetCau? qkc = null)
        {
            _c = c ?? CauHinhThietKeThep.MacDinh(); _chTai = chTai ?? CauHinhTaiTrong.MacDinh(); _kbTai = kbTai ?? new KhaiBaoTaiTrong();
            _chNl = chNl ?? CauHinhNoiLuc.MacDinh(); _kbNl = kbNl ?? new KhaiBaoNoiLuc(); _qt = qt; _qkt = qkt; _qkc = qkc;
            _kt = new KiemTraCauKienI(_c);
        }

        // ───────────────────────────── phân tích một lượt ─────────────────────────────

        internal sealed class LuotPhanTich
        {
            public MoHinhDaDung M = null!;
            public KetQuaTaiTrong Tai = null!;
            public LapTaiTrong Lap = null!;
            public List<(string Ten, SoDoKhung So, PhanTichNoiLuc Pt)> Khung = new();
            public List<CauKienKhung> CauKien = new();
            public List<KetQuaBienDang> BienDang = new();
        }

        /// <summary>Cột biên của mô hình đang thiết kế chỉ vát tầng trên cùng (nhà nhiều tầng).</summary>
        private bool _chiVatTangTren;

        private LuotPhanTich PhanTich(CongTrinh ct)
        {
            var d = DungMoHinh.Dung(ct, _qt, _qkt, _qkc);
            if (!d.ThanhCong) throw new ArgumentException("Dữ liệu mô hình có lỗi: " + string.Join("; ", d.ThongBao.Where(t => t.MucDo == MucDo.Loi).Select(t => t.ToString())));
            var l = new LapTaiTrong(d.MoHinh!, _chTai, _kbTai);
            _chiVatTangTren = d.MoHinh!.KetCau.ChiVatTangTren;
            var tai = l.Lap();
            var dsd = new DungSoDoTinh(l, _chNl, _kbNl);
            var lp = new LuotPhanTich { M = d.MoHinh!, Tai = tai, Lap = l };
            // khung giống nhau (cùng bề rộng nhận tải, cùng tải) chỉ giải một lần
            var daCo = new HashSet<string>();
            foreach (var kn in tai.Khung)
            {
                string khoa = $"{Math.Round(kn.BeRongTai, 2)}|{kn.KhungDau}|{kn.PhanTu.Count}|" + string.Join(",", tai.TruongHop.Select(th => Math.Round(kn.TongDung(th.Ma), 2)));
                if (!daCo.Add(khoa)) continue;
                var sk = dsd.Dung(kn.Ten);
                if (sk.KhungKc == null) continue;
                var pt = new PhanTichNoiLuc(sk);
                lp.Khung.Add((sk.KhungKc.Ten, sk, pt));
                TrichCauKien(lp, sk, pt);
                BienDangKhung(lp, sk, pt);
            }
            DamPhuSan(lp);
            return lp;
        }

        private static List<int> ToHopNguyHiem(PhanTichNoiLuc pt, IEnumerable<int> diem)
        {
            var hs = new HashSet<int>();
            foreach (int i in diem)
            {
                var b = pt.Bao[i];
                foreach (var h in new[] { b.M.ToHopMax, b.M.ToHopMin, b.N.ToHopMax, b.N.ToHopMin, b.V.ToHopMax, b.V.ToHopMin }) if (h >= 0) hs.Add(h);
            }
            return hs.OrderBy(h => h).ToList();
        }

        private static void GanNoiLuc(CauKienKhung ck, PhanTichNoiLuc pt, List<(int I, DiemCauKien D)> ds)
        {
            var th = ToHopNguyHiem(pt, ds.Select(x => x.I));
            ck.ToHop = th.Select(h => pt.ToHopTinhToan[h].Ma).ToList();
            foreach (var (i, d) in ds)
            {
                d.NoiLuc = th.Select(h => { var v = pt.TheoToHop(pt.ToHopTinhToan[h], i); return new NoiLucDiem(v.N, v.M, v.V); }).ToArray();
                ck.Diem.Add(d);
            }
            var giua = pt.Diem[ds[ds.Count / 2].I];
            (ck.YGiua, ck.ZGiua) = (giua.Y, giua.Z);
        }

        private void TrichCauKien(LuotPhanTich lp, SoDoKhung sk, PhanTichNoiLuc pt)
        {
            var kk = sk.KhungKc!;
            var m = lp.M; var kc = m.KetCau;
            var sd = sk.SoDo;
            var cotPt = sk.PhanTu.Where(p => p.Loai == "Cot").OrderBy(p => p.Y0).ToList();
            double cosA = lp.Lap.Mai.CosAlpha;
            // Cột khung
            var zSan = sk.PhanTu.Where(p => p.Loai == "DamSanXuong").Select(p => p.Z0).Distinct().OrderBy(z => z).ToList();
            foreach (var p in cotPt)
            {
                var cot = m.Cot.FirstOrDefault(c => Math.Abs(c.X - kk.X) < 1 && Math.Abs(c.Y / 1000 - p.Y0) < 0.005);
                if (cot == null) continue;
                if (zSan.Count > 0) { CotNhieuTang(lp, sk, pt, p, cot, cotPt, zSan); continue; }
                var loai = cot.Loai == LoaiCot.Giua ? LoaiCauKien.CotGiua : LoaiCauKien.CotBien;
                var kcCot = kc.Cot.FirstOrDefault(c => c.Cot == cot);
                var ck = new CauKienKhung { Ma = "C-" + cot.TrucDoc, Khung = kk.Ten, Loai = loai, ChieuDai = p.Z1 - p.Z0, ChanNgam = kc.ChanCot == LienKetGoi.Ngam };
                var ds = pt.Diem.Select((d, i) => (d, i)).Where(x => x.d.PhanTu == p.Ma).OrderBy(x => x.d.Z)
                    .Select(x => (x.i, new DiemCauKien { S = x.d.Z - p.Z0, ThamSoVat = kcCot?.ThamSoVat(x.d.Z * 1000) ?? 1, ViTri = $"{ck.Ma}, z = {S(x.d.Z, "0.##")} m" })).ToList();
                GanNoiLuc(ck, pt, ds);
                // giằng ngoài mặt phẳng: chân, vai đỡ dầm cầu trục, đỉnh
                foreach (var v in kk.Vai.Where(v => Math.Abs(v.YCot / 1000 - p.Y0) < 0.005)) ck.DiemGiang.Add(v.ZVai / 1000 - p.Z0);
                foreach (var z in kc.ThanhChongCotDs.Where(t => t.Mat == cot.TrucDoc && t.X0 <= kk.X + 1 && t.X1 >= kk.X - 1).Select(t => t.Z0).Distinct()) ck.DiemGiang.Add(z / 1000 - p.Z0);
                // μ trong mặt phẳng: Σ(Is/ls) các kèo nối vào đỉnh cột
                int j = cotPt.IndexOf(p);
                double tong = 0;
                foreach (var q in new[] { j - 1, j + 1 }.Where(q => q >= 0 && q < cotPt.Count))
                    tong += kc.Keo.Ix / (Math.Abs(cotPt[q].Y0 - p.Y0) * 1000 / cosA);
                ck.TongIsTrenLs = tong;
                lp.CauKien.Add(ck);
            }
            // Kèo theo nhịp (A–B), đoạn vươn mái gán vào nhịp liền kề
            var keoThanh = kk.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo).ToList();
            for (int j = 0; j + 1 < cotPt.Count; j++)
            {
                double ya = cotPt[j].Y0, yb = cotPt[j + 1].Y0;
                var ca = m.Cot.First(c => Math.Abs(c.X - kk.X) < 1 && Math.Abs(c.Y / 1000 - ya) < 0.005);
                var cb = m.Cot.First(c => Math.Abs(c.X - kk.X) < 1 && Math.Abs(c.Y / 1000 - yb) < 0.005);
                double L = (yb - ya) / cosA;
                var ck = new CauKienKhung
                {
                    Ma = $"K-{ca.TrucDoc}-{cb.TrucDoc}", Khung = kk.Ten, Loai = LoaiCauKien.Keo, ChieuDai = L,
                    Lx = L, CanCuLx = $"kèo: lx = chiều dài nhịp theo mặt dốc = {S(L, "0.###")} m (cấu hình)",
                    LyCanhTren = kc.KhoangCachXaGoMai / 1000, LyCanhDuoi = _c.ChieuDaiTinhToan.ChongXienMoiNXaGo * kc.KhoangCachXaGoMai / 1000,
                };
                bool dau = j == 0, cuoi = j + 2 == cotPt.Count;
                var ds = new List<(int, DiemCauKien)>();
                for (int i = 0; i < pt.Diem.Count; i++)
                {
                    var d = pt.Diem[i];
                    var th = sd.Thanh[d.Thanh];
                    if (th.Loai != "Keo") continue;
                    bool trong = d.Y >= ya - 1e-6 && d.Y <= yb + 1e-6;
                    bool vuon = (dau && d.Y < ya - 1e-6) || (cuoi && d.Y > yb + 1e-6);
                    if (!trong && !vuon) continue;
                    double sv = 1;
                    var tk = keoThanh.FirstOrDefault(t => t.Ma == th.MaKc);
                    if (tk != null && tk.Vat)
                    {
                        var na = kk.TimNut(tk.NutDau); var nb = kk.TimNut(tk.NutCuoi);
                        double u = (d.Y * 1000 - na.Y) / (nb.Y - na.Y);
                        sv = tk.TietDienDau.H > tk.TietDienCuoi.H ? u : 1 - u;
                        sv = Math.Max(0, Math.Min(1, sv));
                    }
                    ds.Add((i, new DiemCauKien { S = Math.Max(0, (d.Y - ya) / cosA), ThamSoVat = sv, ViTri = $"{ck.Ma}, y = {S(d.Y, "0.##")} m" }));
                }
                GanNoiLuc(ck, pt, ds);
                lp.CauKien.Add(ck);
            }
            DamSanKhung(lp, sk, pt);
            // Cột hồi (khung đầu hồi thép): N từ khung, M do gió lên tường hồi
            var choi = sk.PhanTu.Where(p => p.Loai == "CotHoi").OrderBy(p => p.Y0).ToList();
            if (choi.Count > 0 && lp.Tai.Gio is KetQuaGio g)
            {
                var ys = cotPt.Select(c => c.Y0).Concat(choi.Select(c => c.Y0)).OrderBy(y => y).ToList();
                double c = Math.Abs(g.CeD90) + Math.Max(Math.Abs(g.CiAm), Math.Abs(g.CiDuong));
                foreach (var p in choi)
                {
                    int i0 = ys.IndexOf(p.Y0);
                    double bRong = ((i0 + 1 < ys.Count ? ys[i0 + 1] : p.Y0) - (i0 > 0 ? ys[i0 - 1] : p.Y0)) / 2;
                    double H = p.Z1 - p.Z0;
                    double q = g.WDonVi * c * bRong * g.GammaF;
                    var ck = new CauKienKhung
                    {
                        Ma = p.Ma, Khung = kk.Ten, Loai = LoaiCauKien.CotHoi, ChieuDai = H, Lx = H,
                        CanCuLx = $"cột hồi hai đầu khớp: lx = H = {S(H, "0.###")} m (uốn do gió hồi quanh trục khoẻ)",
                        MGioHoi = q * H * H / 8,
                        DienGiaiGioHoi = $"gió lên tường hồi: q = W·c·b·γf = {S(g.WDonVi, "0.###")}·{S(c, "0.##")}·{S(bRong, "0.##")}·{S(g.GammaF, "0.##")} = {S(q, "0.###")} kN/m; M = qH²/8 = {S(q * H * H / 8, "0.##")} kNm (cộng vào mọi tổ hợp – thiên về an toàn)",
                    };
                    double buoc = 2 * (lp.M.QuyTacKetCau.XaGo.KhoangCachTuong / 1000);
                    for (double z = buoc; z < H - 0.5; z += buoc) ck.DiemGiang.Add(z);
                    var ds = pt.Diem.Select((d, i) => (d, i)).Where(x => x.d.PhanTu == p.Ma).OrderBy(x => x.d.Z)
                        .Select(x => (x.i, new DiemCauKien { S = x.d.Z - p.Z0, ViTri = $"{ck.Ma}, z = {S(x.d.Z, "0.##")} m" })).ToList();
                    GanNoiLuc(ck, pt, ds);
                    lp.CauKien.Add(ck);
                }
            }
        }

        private double[] ChuyenViToHop(PhanTichNoiLuc pt, ToHopTinh th)
        {
            var u = new double[pt.SoDo.Nut.Count * 3];
            foreach (var kv in th.HeSo)
            {
                var kq = pt.Giai.KetQua.FirstOrDefault(k => k.Ma == kv.Key);
                if (kq == null || kv.Value == 0) continue;
                for (int i = 0; i < u.Length; i++) u[i] += kv.Value * kq.ChuyenVi[i];
            }
            return u;
        }

        private void BienDangKhung(LuotPhanTich lp, SoDoKhung sk, PhanTichNoiLuc pt)
        {
            var kk = sk.KhungKc!; var sd = sk.SoDo; var m = lp.M; var kc = m.KetCau;
            bool coCt = m.CongTrinh.CauTruc.Count > 0;
            double nCot = coCt ? _c.BienDang.ChuyenViDinhCotCoCauTruc : _c.BienDang.ChuyenViDinhCotKhongCauTruc;
            var cotPt = sk.PhanTu.Where(p => p.Loai == "Cot").OrderBy(p => p.Y0).ToList();
            int NutTai(double y, double z) => sd.Nut.OrderBy(n => Math.Abs(n.Y - y) + Math.Abs(n.Z - z)).First().So;
            var dinh = cotPt.Select(p => NutTai(p.Y0, p.Z1)).ToList();
            var tops = new KetQuaBienDang[cotPt.Count];
            var keo = new List<KetQuaBienDang>();
            var nutKeo = sd.Nut.Where(n => sd.Thanh.Any(t => t.Loai == "Keo" && (t.NutDau == n.So || t.NutCuoi == n.So))).ToList();
            foreach (var th in pt.ToHopTieuChuan)
            {
                var u = ChuyenViToHop(pt, th);
                for (int j = 0; j < cotPt.Count; j++)
                {
                    var p = cotPt[j];
                    var cot = m.Cot.First(c => Math.Abs(c.X - kk.X) < 1 && Math.Abs(c.Y / 1000 - p.Y0) < 0.005);
                    double uy = Math.Abs(u[3 * dinh[j]]) * 1000;
                    if (tops[j] == null || uy > tops[j].GiaTri)
                        tops[j] = new KetQuaBienDang
                        {
                            Khung = kk.Ten, Ten = $"Chuyển vị ngang đỉnh cột C-{cot.TrucDoc}", Nhom = cot.Loai == LoaiCot.Giua ? LoaiCauKien.CotGiua : LoaiCauKien.CotBien,
                            ViTri = "C-" + cot.TrucDoc, GiaTri = uy, ChieuDai = (p.Z1 - p.Z0) * 1000, MauSo = nCot, ToHop = th.Ma,
                            IGoc = (cot.Loai == LoaiCot.Giua ? kc.CotGiua : TdDoCung(LoaiCauKien.CotBien, kc.CotBien, kc.CotBienChan, kc.ChiVatTangTren)).Ix,
                        };
                }
                for (int j = 0; j + 1 < cotPt.Count; j++)
                {
                    double ya = cotPt[j].Y0, yb = cotPt[j + 1].Y0;
                    double ua = u[3 * dinh[j] + 1], ub = u[3 * dinh[j + 1] + 1];
                    foreach (var n in nutKeo.Where(n => n.Y > ya + 1e-6 && n.Y < yb - 1e-6))
                    {
                        double rel = Math.Abs(u[3 * n.So + 1] - (ua + (ub - ua) * (n.Y - ya) / (yb - ya))) * 1000;
                        string ten = $"Độ võng kèo nhịp {cotPt[j].Ma.Replace("C-", "")}–{cotPt[j + 1].Ma.Replace("C-", "")}";
                        var cu = keo.FirstOrDefault(x => x.Ten == ten);
                        if (cu == null) keo.Add(cu = new KetQuaBienDang { Khung = kk.Ten, Ten = ten, Nhom = LoaiCauKien.Keo, ChieuDai = (yb - ya) * 1000, MauSo = _c.BienDang.KeoVong, IGoc = kc.Keo.Ix });
                        if (rel > cu.GiaTri) { cu.GiaTri = rel; cu.ToHop = th.Ma; cu.ViTri = $"y = {S(n.Y, "0.##")} m"; }
                    }
                }
            }
            lp.BienDang.AddRange(tops.Where(t => t != null));
            lp.BienDang.AddRange(keo);
            BienDangDamSan(lp, sk, pt);
        }

        // ───────────────────────────── thư viện ─────────────────────────────

        private IEnumerable<TietDienKc> ThuVienI(LoaiCauKien? loai = null, bool nhieuTang = false)
        {
            var tv = _c.ThuVien.I;
            // Dầm sàn chính nhịp lớn: thư viện mở rộng (h tới 2000, b tới 500, bản tới 16/32 mm);
            // cột khung xưởng nhiều tầng (lực dọc lớn): b tới 600, bản tới 20/40 mm – không đổi kết quả các nhóm khác / xưởng 1 tầng.
            bool rong = loai == LoaiCauKien.DamSan;
            bool cotLon = nhieuTang && loai is LoaiCauKien.CotBien or LoaiCauKien.CotGiua;
            var hs = rong ? tv.H.Concat(new double[] { 1300, 1400, 1500, 1600, 1700, 1800, 1900, 2000 }).Distinct().ToList() : tv.H;
            var bs = rong ? tv.B.Concat(new double[] { 450, 500 }).Distinct().ToList() : cotLon ? tv.B.Where(b => b >= 250).Concat(new double[] { 450, 500, 550, 600 }).Distinct().ToList() : tv.B;
            var tws = rong ? tv.Tw.Concat(new double[] { 14, 16 }).Distinct().ToList() : cotLon ? tv.Tw.Concat(new double[] { 14, 16, 20 }).Distinct().ToList() : tv.Tw;
            var tfs = rong ? tv.Tf.Concat(new double[] { 28, 32 }).Distinct().ToList() : cotLon ? tv.Tf.Concat(new double[] { 28, 32, 36, 40 }).Distinct().ToList() : tv.Tf;
            return ToHopI(hs, bs, tws, tfs);
        }

        private IEnumerable<TietDienKc> ToHopI(List<double> hs, List<double> bs, List<double> tws, List<double> tfs)
        {
            var tv = _c.ThuVien.I;
            foreach (var h in hs) foreach (var b in bs) foreach (var tw in tws) foreach (var tf in tfs)
            {
                if (b < tv.BTrenHMin * h || b > tv.BTrenHMax * h || b / tf > tv.BTrenTfMax || tf < tw) continue;
                double hw = h - 2 * tf;
                if (hw / tw * Math.Sqrt(_c.VatLieu.FTheoDay(tf) / _c.VatLieu.E) > _c.SuonBung.LamDaMax) continue;
                var t = TietDienKc.ChuI(h, b, tw, tf); t.E = _c.VatLieu.E;
                yield return t;
            }
        }

        /// <summary>Cột thép hình H cán nóng: chỉ chọn trong bảng cỡ có sẵn.</summary>
        private IEnumerable<TietDienKc> ThuVienH() => ThepHinhH.Bang.Select(x => { var t = ThepHinhH.Chep(x); t.E = _c.VatLieu.E; return t; });

        private static bool Trung(TietDienKc a, TietDienKc b) => Math.Abs(a.H - b.H) < 0.5 && Math.Abs(a.B - b.B) < 0.5 && Math.Abs(a.Tw - b.Tw) < 0.05 && Math.Abs(a.Tf - b.Tf) < 0.05;

        /// <summary>Tiết diện quy đổi độ cứng khi so biến dạng: cột vát lấy tiết diện giữa chân và đầu; cột chỉ vát tầng trên cùng lấy
        /// tiết diện các tầng dưới (chuyển vị do chúng quyết định). Khung được giải lại với tiết diện cuối nên quy đổi chỉ dùng khi dò.</summary>
        private static TietDienKc TdDoCung(LoaiCauKien l, TietDienKc td, TietDienKc? nach, bool chiVatTangTren) => l == LoaiCauKien.CotBien && nach != null && !chiVatTangTren ? CotVat.TuongDuong(nach, td) : td;

        /// <summary>Tiết diện đầu vát hiện có trong mô hình: nách kèo hoặc chân cột biên vát.</summary>
        private static TietDienKc? VatHienCo(MoHinhKetCau kc, LoaiCauKien l) =>
            l == LoaiCauKien.Keo ? (kc.Nach.H > kc.Keo.H + 0.5 ? kc.Nach : null) : l == LoaiCauKien.CotBien && kc.CotBienChan is { } c && c.H < kc.CotBien.H - 0.5 ? c : null;

        /// <summary>Kiểm tra nhóm với một tiết diện (gồm biến dạng quy đổi theo tỷ lệ mô men quán tính). <paramref name="nhanh"/>: chỉ cần hệ số U, danh sách cấu kiện để trống.</summary>
        private (double U, List<KetQuaCauKien> Ck, List<KetQuaBienDang> Bd) KiemTraNhom(LuotPhanTich lp, LoaiCauKien loai, TietDienKc td, TietDienKc? nach, bool nhanh, double dungSai)
        {
            var dsCk = new List<KetQuaCauKien>();
            double u = 0;
            var bd = new List<KetQuaBienDang>();
            foreach (var b in lp.BienDang.Where(b => b.Nhom == loai))
            {
                double iMoi = TdDoCung(loai, td, nach, _chiVatTangTren).Ix;
                var x = new KetQuaBienDang { Khung = b.Khung, Ten = b.Ten, Nhom = b.Nhom, ViTri = b.ViTri, ChieuDai = b.ChieuDai, MauSo = b.MauSo, ToHop = b.ToHop, IGoc = iMoi, GiaTri = b.GiaTri * b.IGoc / iMoi };
                bd.Add(x);
                u = Math.Max(u, x.HeSo);
                if (nhanh && u > dungSai) return (u, dsCk, bd);
            }
            foreach (var ck in lp.CauKien.Where(c => c.Loai == loai))
            {
                if (nhanh) u = Math.Max(u, _kt.HeSoNhanh(ck, td, nach, dungSai));
                else
                {
                    var kq = _kt.KiemTra(ck, td, nach);
                    dsCk.Add(kq);
                    u = Math.Max(u, kq.HeSoMax);
                }
                if (nhanh && u > dungSai) return (u, dsCk, bd);
            }
            return (u, dsCk, bd);
        }

        private static double KhoiLuong(TietDienKc td, TietDienKc? nach, double tyLeNach) =>
            nach == null ? td.A : td.A * (1 - tyLeNach) + (td.A + nach.A) / 2 * tyLeNach;

        /// <summary>Chọn tiết diện nhẹ nhất đạt (hệ số sử dụng ≤ toiDa). Trả null nếu không có.</summary>
        private (TietDienKc Td, TietDienKc? Nach, int SoUngVien, double W)? Chon(LuotPhanTich lp, LoaiCauKien loai, double aToiThieu, bool coLon)
        {
            var ds = UngVien(lp, loai, false);
            if (DoCo(lp, loai, ds, aToiThieu) is { } r) return r;
            // Cột nhà cao: cỡ thường dùng không đủ thì dò tiếp cỡ lớn. Cỡ thường đã đạt thì kết quả không đổi.
            if (!coLon || !CoCoLon(lp, loai)) return null;
            return DoCo(lp, loai, UngVien(lp, loai, true), aToiThieu);
        }

        private (TietDienKc Td, TietDienKc? Nach, int SoUngVien, double W)? DoCo(LuotPhanTich lp, LoaiCauKien loai, List<(TietDienKc Td, TietDienKc? Nach, double W)> ds, double aToiThieu)
        {
            int dem = 0;
            var bienDang = lp.BienDang.Where(b => b.Nhom == loai).ToList();
            var cauKien = lp.CauKien.Where(c => c.Loai == loai).ToList();
            foreach (var (td, nach, w) in ds.Where(x => x.W >= aToiThieu - 1e-6).OrderBy(x => x.W).ThenBy(x => x.Td.H))
            {
                dem++;
                if (NhomDat(bienDang, cauKien, loai, td, nach, _c.HeSoSuDung.ToiDa)) return (td, nach, dem, w);
            }
            return null;
        }

        /// <summary>Mọi cấu kiện của nhóm đạt (hệ số ≤ <paramref name="gioiHan"/>) với tiết diện này không; cùng phép kiểm tra với <see cref="KiemTraNhom"/>.
        /// Cấu kiện vừa làm rớt được đưa lên đầu danh sách: tiết diện kế tiếp thường cũng rớt ở đó nên khỏi tính các cấu kiện còn lại. Thứ tự không ảnh hưởng đạt / không đạt.</summary>
        private bool NhomDat(List<KetQuaBienDang> bienDang, List<CauKienKhung> cauKien, LoaiCauKien loai, TietDienKc td, TietDienKc? nach, double gioiHan)
        {
            if (bienDang.Count > 0)
            {
                double iMoi = TdDoCung(loai, td, nach, _chiVatTangTren).Ix;
                foreach (var b in bienDang) if (b.GiaTri * b.IGoc / iMoi / b.GioiHan > gioiHan) return false;
            }
            for (int i = 0; i < cauKien.Count; i++)
            {
                var ck = cauKien[i];
                if (_kt.HeSoNhanh(ck, td, nach, gioiHan) <= gioiHan) continue;
                if (i > 0) { cauKien.RemoveAt(i); cauKien.Insert(0, ck); }
                return false;
            }
            return true;
        }

        private List<(TietDienKc Td, TietDienKc? Nach, double W)> UngVien(LuotPhanTich lp, LoaiCauKien loai, bool coLon)
        {
            bool laKeo = loai == LoaiCauKien.Keo;
            var kc = lp.M.KetCau;
            double tyLeNach = 0;
            if (laKeo && kc.NachDai > 0)
            {
                var nhip = lp.CauKien.Where(c => c.Loai == LoaiCauKien.Keo).Select(c => c.ChieuDai * 1000).DefaultIfEmpty(1).Average();
                tyLeNach = Math.Min(0.6, 2 * (kc.NachDai + kc.CotBien.H / 2) / nhip);
            }
            var ds = new List<(TietDienKc Td, TietDienKc? Nach, double W)>();
            // Cột biên vát: mỗi tiết diện đầu cột thử với các chiều cao chân; khối lượng lấy trung bình theo chiều cao cột.
            var cotV = loai == LoaiCauKien.CotBien ? kc.Cot.FirstOrDefault(c => c.TietDienChan != null) : null;
            double tyLeVat = cotV == null ? 0 : (cotV.ZHetVat - cotV.ZBatDauVat) / cotV.ChieuDai;
            bool cotH = ThepHinhH.Dung(lp.M.CongTrinh.KhoiNha) && loai is (LoaiCauKien.CotBien or LoaiCauKien.CotGiua or LoaiCauKien.CotHoi);
            foreach (var t in cotH ? ThuVienH() : coLon ? ThuVienCotLon() : ThuVienI(loai, kc.NhieuTang))
            {
                if (cotV != null)
                {
                    var daThu = new HashSet<double>();
                    foreach (var r in _c.ThuVien.I.ChanTrenDauCot)
                    {
                        double hc = Math.Max(CotVat.ChanNhoNhat, Math.Round(t.H * r / 50) * 50);
                        // Chân cột không hẹp hơn bề rộng cánh; cột nhà nhiều tầng cánh rộng vì lực dọc nên cho chân đoạn vát tới 0,8b.
                        if (hc >= t.H || hc < (_chiVatTangTren ? 0.8 : 1) * t.B || !daThu.Add(hc)) continue;
                        var n = TietDienKc.ChuI(hc, t.B, t.Tw, t.Tf); n.E = t.E;
                        ds.Add((t, n, KhoiLuong(t, n, tyLeVat)));
                    }
                    continue;
                }
                if (!laKeo) { ds.Add((t, null, t.A)); continue; }
                if (kc.NachDai <= 0) { ds.Add((t, null, t.A)); continue; }
                foreach (var r in _c.ThuVien.I.NachTrenKeo)
                {
                    double hn = Math.Round(t.H * r / 50) * 50;
                    if (r > 1 && hn <= t.H) continue;
                    TietDienKc? n = r <= 1 ? null : TietDienKc.ChuI(hn, t.B, t.Tw, t.Tf);
                    if (n != null) { n.E = t.E; if (hn / t.Tw * Math.Sqrt(_c.VatLieu.FTheoDay(t.Tf) / _c.VatLieu.E) > _c.SuonBung.LamDaMax) continue; }
                    ds.Add((t, n, KhoiLuong(t, n, tyLeNach)));
                }
            }
            return ds;
        }

        private static TietDienIKhaiBao KhaiBao(TietDienKc t) => new() { H = t.H, B = t.B, Tw = t.Tw, Tf = t.Tf };

        private static void GhiVaoMoHinh(CongTrinh ct, LoaiCauKien l, TietDienKc td, TietDienKc? nach)
        {
            ct.KetCau ??= new KetCauKhaiBao();
            switch (l)
            {
                case LoaiCauKien.CotBien: ct.KetCau.CotBien = KhaiBao(td); if (nach != null) ct.KetCau.CotBienHChan = nach.H; break;
                case LoaiCauKien.CotGiua: ct.KetCau.CotGiua = KhaiBao(td); break;
                case LoaiCauKien.CotHoi: ct.KetCau.CotHoi = KhaiBao(td); break;
                case LoaiCauKien.DamSan: (ct.KetCau.SanXuong ??= new SanXuongKetCauKhaiBao()).DamChinh = KhaiBao(td); break;
                case LoaiCauKien.DamPhu: (ct.KetCau.SanXuong ??= new SanXuongKetCauKhaiBao()).DamPhu = KhaiBao(td); break;
                case LoaiCauKien.Keo:
                    ct.KetCau.Keo = KhaiBao(td);
                    ct.KetCau.Nach = KhaiBao(nach ?? td);
                    break;
            }
        }

        private static TietDienKc HienCo(MoHinhKetCau kc, LoaiCauKien l) => l switch
        {
            LoaiCauKien.CotBien => kc.CotBien, LoaiCauKien.CotGiua => kc.CotGiua, LoaiCauKien.CotHoi => kc.CotHoi, LoaiCauKien.DamSan => kc.DamChinhSan, LoaiCauKien.DamPhu => kc.DamPhuSan, _ => kc.Keo,
        };

        // ───────────────────────────── vòng thiết kế ─────────────────────────────

        public KetQuaThietKeThep ThietKe(CongTrinh ctGoc)
        {
            if (ctGoc.KhoiNha.LoaiKhung != LoaiKhung.ThepTienChe) throw new ArgumentException("Thiết kế thép chỉ áp dụng cho khung thép tiền chế (khoiNha.loaiKhung = ThepTienChe); khung BTCT do phần thiết kế BTCT xử lý.");
            var ct = JsonTuyChon.Doc<CongTrinh>(JsonTuyChon.Ghi(ctGoc));
            var kq = new KetQuaThietKeThep { CauHinh = _c };
            if (TuChon && ct.KetCau != null) ct.KetCau.TuChon = null; // cỡ tự tăng của lần trước: tính lại từ cỡ lấy sẵn
            var lp = PhanTich(ct);
            var soBoPhu = new Dictionary<string, string>();
            if (TuChon)
            {
                // Cấu kiện phụ trước (xà gồ đổi tĩnh tải mái, dầm cầu trục đổi cao độ vai cột) rồi mới chọn khung
                var phu0 = new ThietKePhu(_c).ThietKe(ct, lp.M, lp.Tai, lp.Lap, true);
                phu0.GhiVaoMoHinh(ct);
                foreach (var p in phu0.TatCa) soBoPhu[p.Ten] = p.SoBo;
                kq.NhatKy.Add("Cấu kiện phụ chọn trước vòng khung: " + string.Join("; ", phu0.TatCa.Select(p => $"{p.Ten} {p.TietDien}")) + " → giải lại khung");
                lp = PhanTich(ct);
            }
            var loaiCo = lp.CauKien.Select(c => c.Loai).Distinct().OrderBy(l => l).ToList();
            var soBo = loaiCo.ToDictionary(l => l, l => (Td: HienCo(lp.M.KetCau, l), Nach: VatHienCo(lp.M.KetCau, l)));
            var heSoSoBo = loaiCo.ToDictionary(l => l, l => KiemTraNhom(lp, l, soBo[l].Td, soBo[l].Nach, true, double.PositiveInfinity).U);
            kq.NhatKy.Add($"Tiết diện ban đầu: " + string.Join("; ", loaiCo.Select(l => $"{TenNhom(l)} {KiemTraCauKienI.TenTd(soBo[l].Td, soBo[l].Nach)} (hệ số {S(heSoSoBo[l], "0.##")})")));
            var daChon = new Dictionary<LoaiCauKien, (TietDienKc Td, TietDienKc? Nach, int N)>();
            var aMin = loaiCo.ToDictionary(l => l, l => 0.0);
            bool hoiTu = !TuChon;
            int vong = 0, vongDot2 = 0;
            HashSet<LoaiCauKien> daBao = new(), daBaoCo = new();
            (string Json, double U) dot1 = ("", 0);
            double HeSoHienCo(LuotPhanTich x) => loaiCo.Max(l => KiemTraNhom(x, l, HienCo(x.M.KetCau, l), VatHienCo(x.M.KetCau, l), true, double.PositiveInfinity).U);
            bool coLon = false; // đợt 2: cột nhà cao không cỡ thường nào đạt thì dò thêm cỡ lớn, chọn lại từ đầu
            while (TuChon && vong - vongDot2 < SoVongToiDa)
            {
                vong++;
                bool dot2 = false;
                bool doi = false;
                foreach (var l in loaiCo)
                {
                    var r = Chon(lp, l, aMin[l], coLon);
                    // Cột vát có nhiều cặp chân – đầu nặng gần bằng nhau: từ vòng 3, cặp đang dùng còn đạt thì giữ, khỏi nhảy qua lại.
                    if (vong - vongDot2 >= 3 && r != null && r.Value.Nach != null && l == LoaiCauKien.CotBien && daChon.TryGetValue(l, out var cuV)
                        && KiemTraNhom(lp, l, cuV.Td, cuV.Nach, true, _c.HeSoSuDung.ToiDa).U <= _c.HeSoSuDung.ToiDa)
                        r = (cuV.Td, cuV.Nach, cuV.N, aMin[l]);
                    if (r == null && CoCoLon(lp, l))
                    {
                        if (!coLon) { dot2 = true; continue; }
                        // Không cỡ nào đạt: đưa vào cỡ gần đạt nhất một lần để bảng kiểm tra nói đúng điều kiện còn thiếu.
                        if (daBao.Add(l))
                        {
                            var (td, n) = GanDatNhat(lp, l);
                            GhiVaoMoHinh(ct, l, td, n); daChon[l] = (td, n, 0); doi = true;
                        }
                        continue;
                    }
                    if (r == null)
                    {
                        if (daBaoCo.Add(l)) kq.ThongBao.CanhBao("", $"{TenNhom(l)}: không có tiết diện nào trong thư viện đạt mọi điều kiện – giữ tiết diện hiện có, xem bảng kiểm tra." +
                            (ThepHinhH.Dung(ct.KhoiNha) && l is (LoaiCauKien.CotBien or LoaiCauKien.CotGiua or LoaiCauKien.CotHoi) ? " Vượt cỡ thép hình H lớn nhất: đổi loại cột sang THÉP I (tổ hợp hàn)." : ""));
                        continue;
                    }
                    var cu = daChon.TryGetValue(l, out var c0) ? c0 : (HienCo(lp.M.KetCau, l), VatHienCo(lp.M.KetCau, l), 0);
                    bool khac = !Trung(cu.Item1, r.Value.Td) || !Trung(cu.Item2 ?? cu.Item1, r.Value.Nach ?? r.Value.Td);
                    daChon[l] = (r.Value.Td, r.Value.Nach, r.Value.SoUngVien);
                    if (khac) doi = true;
                    // sau 3 vòng chỉ cho tăng để tránh dao động
                    if (vong - vongDot2 >= 3) aMin[l] = Math.Max(aMin[l], r.Value.W);   // cùng thước đo khối lượng với lúc xếp ứng viên
                    GhiVaoMoHinh(ct, l, r.Value.Td, r.Value.Nach);
                }
                kq.NhatKy.Add($"Vòng {vong}: " + string.Join("; ", daChon.Select(x => $"{TenNhom(x.Key)} {KiemTraCauKienI.TenTd(x.Value.Td, x.Value.Nach)}")) + (doi ? " → giải lại khung" : " → không đổi, hội tụ"));
                bool xong = !doi && vong - vongDot2 > 1;
                if (!xong) { lp = PhanTich(ct); xong = !doi; }
                if (dot2 && (xong || vong - vongDot2 >= SoVongToiDa))
                {
                    kq.NhatKy.Add("Cột cao, cỡ thường dùng không đủ → dò thêm cỡ cột lớn");
                    coLon = true; vongDot2 = vong; dot1 = (JsonTuyChon.Ghi(ct), HeSoHienCo(lp));
                    foreach (var l in loaiCo) aMin[l] = 0;
                    continue;
                }
                if (xong) { hoiTu = true; break; }
            }
            if (coLon && hoiTu && daBao.Count == 0) lp = GiamCot(ct, lp, loaiCo, kq);
            else if (daBao.Count > 0 && HeSoHienCo(lp) > dot1.U)
            {
                // Cỡ lớn cũng không đạt mà còn kém hơn cỡ thường: quay lại cỡ thường.
                ct = JsonTuyChon.Doc<CongTrinh>(dot1.Json); lp = PhanTich(ct);
                kq.NhatKy.Add("Cỡ cột lớn không tốt hơn → giữ cỡ thường dùng");
            }
            kq.HoiTu = hoiTu; kq.SoVongLap = vong;
            if (TuChon && !hoiTu) kq.ThongBao.CanhBao("", $"Chọn tiết diện chưa hội tụ sau {vong} vòng – kết quả kiểm tra dưới đây là với tiết diện cuối và nội lực đã giải lại, vẫn đúng cho tiết diện đó.");

            // Kiểm tra cuối (đầy đủ công thức) với nội lực của tiết diện cuối
            foreach (var l in loaiCo)
            {
                var td = HienCo(lp.M.KetCau, l);
                TietDienKc? nach = VatHienCo(lp.M.KetCau, l);
                var (u, dsCk, bd) = KiemTraNhom(lp, l, td, nach, false, double.PositiveInfinity);
                var nh = new KetQuaNhom
                {
                    Loai = l, SoBo = soBo[l].Td, NachSoBo = soBo[l].Nach, TietDien = td, Nach = nach, CauKien = dsCk, BienDang = bd, HeSoSoBo = heSoSoBo[l],
                    SoUngVien = daChon.TryGetValue(l, out var dc) ? dc.N : 0,
                };
                nh.KhoiLuongKg = KhoiLuongNhom(lp, l, td, nach);
                if (nh.HeSoMax < _c.HeSoSuDung.HopLyTu && nh.Dat)
                    nh.GhiChu = nh.SoUngVien == 1 ? $"hệ số {S(nh.HeSoMax, "0.##")} < {S(_c.HeSoSuDung.HopLyTu)}: tiết diện nhỏ nhất của thư viện đã đủ (cấu tạo)" :
                        $"hệ số {S(nh.HeSoMax, "0.##")} < {S(_c.HeSoSuDung.HopLyTu)}: tiết diện nhẹ hơn kế tiếp không đạt điều kiện khác hoặc vượt {S(_c.HeSoSuDung.ToiDa)} – điều kiện quyết định: {nh.QuyetDinh}";
                if (daBao.Contains(l) && !nh.Dat) kq.ThongBao.CanhBao("", $"{TenNhom(l)}: {GoiYKhongDat(lp, nh)}");
                kq.Nhom.Add(nh);
            }
            kq.CongTrinh = ct; kq.MoHinh = lp.M; kq.Tai = lp.Tai;
            foreach (var k in lp.Khung) kq.Khung.Add((k.Ten, k.So, k.Pt));
            kq.Phu = new ThietKePhu(_c).ThietKe(ct, lp.M, lp.Tai, lp.Lap, TuChon);
            kq.Phu.ThanhChongCot = ThanhChongCot(lp, kq.Nhom);
            if (TuChon) kq.Phu.GhiVaoMoHinh(ct);
            foreach (var p in kq.Phu.TatCa) if (soBoPhu.TryGetValue(p.Ten, out var sb)) p.SoBo = sb;
            return kq;
        }


        /// <summary>Khối lượng thép nhóm (kg) trên toàn công trình (mọi khung, kể cả khung giống nhau).</summary>
        private static double KhoiLuongNhom(LuotPhanTich lp, LoaiCauKien l, TietDienKc td, TietDienKc? nach)
        {
            var kc = lp.M.KetCau;
            double tong = 0;
            foreach (var k in kc.KhungNgang)
                foreach (var t in k.Thanh)
                {
                    var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
                    double len = Math.Sqrt(Math.Pow(b.Y - a.Y, 2) + Math.Pow(b.Z - a.Z, 2)) / 1000;
                    bool laCot = t.Loai == LoaiThanhKhung.Cot;
                    if (laCot)
                    {
                        var cot = lp.M.Cot.FirstOrDefault(c => Math.Abs(c.X - k.X) < 1 && Math.Abs(c.Y - b.Y) < 5);
                        var lc = cot?.Loai == LoaiCot.Giua ? LoaiCauKien.CotGiua : LoaiCauKien.CotBien;
                        if (lc == l) tong += (t.Vat && nach != null ? (td.A + nach.A) / 2 : td.A) * 1e-6 * 7850 * len;
                    }
                    else if (t.Loai == LoaiThanhKhung.Keo && l == LoaiCauKien.Keo) tong += (t.Vat && nach != null ? (td.A + nach.A) / 2 : td.A) * 1e-6 * 7850 * len;
                    else if (t.Loai == LoaiThanhKhung.CotHoi && l == LoaiCauKien.CotHoi) tong += td.A * 1e-6 * 7850 * len;
                    else if (t.Loai == LoaiThanhKhung.DamSan && l == LoaiCauKien.DamSan) tong += td.A * 1e-6 * 7850 * len;
                }
            if (l == LoaiCauKien.DamPhu) tong += kc.DamSanPhu.Sum(d => d.ChieuDai / 1000) * td.A * 1e-6 * 7850;
            return tong;
        }

        internal static string TenNhom(LoaiCauKien l) => l switch { LoaiCauKien.CotBien => "cột biên", LoaiCauKien.CotGiua => "cột giữa", LoaiCauKien.Keo => "kèo", LoaiCauKien.DamSan => "dầm sàn chính", LoaiCauKien.DamPhu => "dầm sàn phụ", _ => "cột hồi" };
    }
}
