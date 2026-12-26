using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Sức chịu tải một cọc ép tính từ các lớp đất.</summary>
    public sealed class KetQuaCocDat
    {
        public LoaiCoc Loai { get; set; }
        /// <summary>Đường kính cọc tròn hoặc cạnh cọc vuông, mm.</summary>
        public double Canh { get; set; }
        public string Ten => CocKhaiBao.TenDu(Loai, Canh);
        /// <summary>Chiều dài cọc kể cả đoạn ngàm vào đài, mm.</summary>
        public double ChieuDai { get; set; }
        /// <summary>Độ sâu mũi cọc từ miệng hố khoan, m.</summary>
        public double SauMui { get; set; }
        /// <summary>Mốc đo độ sâu khi tra bảng 2, 3 (m từ miệng hố khoan).</summary>
        public double MocTraBang { get; set; }
        public string LopMui { get; set; } = "";
        public string PhuongPhap { get; set; } = "";
        public double SucKhangMui { get; set; }
        public double SucKhangThan { get; set; }
        /// <summary>Sức chịu kéo (nhổ) tiêu chuẩn, kN: γc × sức kháng thân (7.2.2.4), chưa kể trọng lượng cọc.</summary>
        public double SucChiuNho => SucKhangThan * (ChieuDai < 4100 ? 0.6 : 0.8);
        public double CucHan => SucKhangMui + SucKhangThan;
        /// <summary>Sức chịu tải thiết kế, kN: Rd = Rk / (γn·γk) theo đất; cọc ly tâm lấy thêm giới hạn theo vật liệu.</summary>
        public double SucChiuTai { get; set; }
        public List<string> DienGiai { get; } = new();
        /// <summary>Bảng, biểu đồ tiêu chuẩn đã dùng và mức đã đối chiếu với bản văn.</summary>
        public List<string> DoiChieu { get; } = new();
        public CocKhaiBao KhaiBao(string nguon) => new() { Loai = Loai, Canh = Canh, ChieuDai = ChieuDai, SucChiuTai = SucChiuTai, SucChiuNho = SucChiuNho, CanCu = $"tính theo TCVN 10304:2025 từ các lớp đất ({nguon}); cần nén tĩnh kiểm tra" };
    }

    /// <summary>Kết luận về nền từ các lớp đất đã khai báo.</summary>
    public sealed class KetQuaNenDat
    {
        /// <summary>Sức chịu tải tính toán R tại đáy móng, kPa; null khi không đủ số liệu hoặc đáy móng nằm trong đất lấp.</summary>
        public double? R { get; set; }
        public string CanCuR { get; set; } = "";
        /// <summary>Chiều sâu đáy móng đã dùng, m tính từ ±0.000.</summary>
        public double SauDayMong { get; set; }
        public LopDatKhaiBao? LopDayMong { get; set; }
        /// <summary>Có lớp đất yếu trong vùng ảnh hưởng dưới đáy móng: nên dùng móng cọc.</summary>
        public bool NenDungCoc { get; set; }
        public string LyDo { get; set; } = "";
        public KetQuaCocDat? Coc { get; set; }
        public List<string> CanhBao { get; } = new();
        public List<string> DienGiai { get; } = new();
        /// <summary>Bảng tiêu chuẩn đã dùng để tính R và mức đã đối chiếu với bản văn.</summary>
        public List<string> DoiChieu { get; } = new();
        public string Nguon { get; set; } = "";
        public bool LaMau { get; set; }
        internal NenDat Dat { get; set; } = null!;
        public IEnumerable<LopDatKhaiBao> CacLop => Dat.Lop.Select(l => l.Lop);

        /// <summary>Mô đun biến dạng tại độ sâu z (m, từ ±0.000), kPa; null khi lớp đó thiếu E0.</summary>
        public double? E0Tai(double z) => Dat.LopTai(Dat.TuNenNha(z))?.E0 * 1000;
        /// <summary>Ứng suất bản thân (có đẩy nổi) tại độ sâu z từ ±0.000, kPa.</summary>
        public double UngSuatBanThan(double z) => Dat.SigmaBt(Dat.TuNenNha(z));
        /// <summary>Các lớp đất dọc thân cọc: đáy lớp tính từ đáy đài (m).</summary>
        public IEnumerable<(double Day, LopDatKhaiBao Lop)> LopDuoiDai(double zDai)
        {
            double goc = Dat.TuNenNha(zDai);
            for (int i = 0; i < Dat.Lop.Count; i++)
                if (Dat.Lop[i].Day > goc + 1e-6) yield return (Dat.Lop[i].Day - goc, Dat.Lop[i].Lop);
        }
        /// <summary>Mọi lớp từ đáy móng xuống hết hố khoan đều có E0.</summary>
        public bool DuE0 => Dat.Lop.Where(l => l.Day > Dat.TuNenNha(SauDayMong)).All(l => l.Lop.E0 > 0);
    }

    /// <summary>
    /// Tính nền từ các lớp đất khảo sát: sức kháng R theo TCVN 9362:2026, nhận ra lớp đất yếu, chọn mũi cọc và sức chịu tải cọc ép theo TCVN 10304:2025
    /// (7.2.2.1: tra bảng 2, 3, 4 theo độ sệt, loại cát). SPT chỉ dùng để xét đất yếu, độ chặt và lớp tựa mũi: chưa có bảng D.1 của phụ lục D bản 2025.
    /// </summary>
    public sealed class NenDat
    {
        public const double VungAnhHuong = 6; // m dưới đáy móng: khoảng 3 lần bề rộng móng thường gặp
        private const double GammaNuoc = 9.81;
        public const double GammaK = 1.4;  // TCVN 10304:2025 7.1.6.1: sức chịu tải xác định bằng tra bảng của tiêu chuẩn
        public const double GammaN = 1.15; // 7.1.6.1: công trình cấp C2

        /// <summary>Hệ số độ tin cậy γk của cọc chịu kéo theo số cọc trong móng, sức chịu tải tính theo bảng (7.1.6.1).</summary>
        public static double GammaKNho(int soCoc) => soCoc >= 21 ? 1.4 : soCoc >= 11 ? 1.55 : soCoc >= 6 ? 1.65 : 1.75;

        internal readonly struct LopM
        {
            public LopM(double dinh, double day, LopDatKhaiBao lop) { Dinh = dinh; Day = day; Lop = lop; }
            public double Dinh { get; }
            public double Day { get; }
            public LopDatKhaiBao Lop { get; }
        }

        internal List<LopM> Lop { get; } = new();
        private readonly double _nuoc, _mieng;

        private NenDat(DiaChatKhaiBao d)
        {
            _mieng = (d.CaoDoMiengHo ?? 0) / 1000;
            _nuoc = d.MucNuocNgam is double n ? n / 1000 : 0; // không ghi mực nước: coi ngập nước, thiên an toàn
            double z = 0;
            foreach (var l in d.Lop!) { double day = l.DayLop!.Value / 1000; Lop.Add(new LopM(z, day, l)); z = day; }
        }

        /// <summary>Độ sâu tính từ ±0.000 → độ sâu tính từ miệng hố khoan.</summary>
        internal double TuNenNha(double z) => z + _mieng;

        internal LopDatKhaiBao? LopTai(double z) => Lop.Count == 0 ? null : (Lop.Where(l => z < l.Day - 1e-6).Select(l => l.Lop).FirstOrDefault() ?? Lop[Lop.Count - 1].Lop);

        private static string S(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        public static bool LaCat(LoaiDat l) => l is LoaiDat.CatBui or LoaiDat.CatMin or LoaiDat.CatTrung or LoaiDat.CatTho or LoaiDat.CuoiSoi;
        public static bool LaDinh(LoaiDat l) => l is LoaiDat.BunSet or LoaiDat.Set or LoaiDat.SetPha or LoaiDat.CatPha;

        public static string TenLoai(LoaiDat l) => l switch
        {
            LoaiDat.DatLap => "Đất lấp", LoaiDat.BunSet => "Bùn", LoaiDat.Set => "Sét", LoaiDat.SetPha => "Sét pha", LoaiDat.CatPha => "Cát pha", LoaiDat.CatBui => "Cát bụi",
            LoaiDat.CatMin => "Cát hạt mịn", LoaiDat.CatTrung => "Cát hạt trung", LoaiDat.CatTho => "Cát hạt thô", LoaiDat.CuoiSoi => "Cuội sỏi", _ => "Đá",
        };

        private static string Ten(LopDatKhaiBao l) => $"lớp {l.Ma} ({(l.MoTa != "" ? l.MoTa : TenLoai(l.Loai).ToLowerInvariant())})";

        private static double Gamma(LopDatKhaiBao l) => l.Gamma ?? (l.Loai == LoaiDat.BunSet ? 16 : 18);

        internal double SigmaBt(double z)
        {
            double s = Math.Max(0, -_mieng) * 18; // đất tôn nền từ miệng hố khoan lên ±0.000
            foreach (var l in Lop)
            {
                double day = l.Day >= Lop[Lop.Count - 1].Day - 1e-9 ? Math.Max(l.Day, z) : l.Day, a = l.Dinh, b = Math.Min(day, z);
                if (b <= a) break;
                double kho = Math.Max(0, Math.Min(b, _nuoc) - a), uot = b - a - kho;
                s += Gamma(l.Lop) * kho + (Gamma(l.Lop) - GammaNuoc) * uot;
            }
            return s;
        }

        /// <summary>Lớp đất yếu: bùn, đất dính dẻo chảy trở đi (IL &gt; 0,75), N ≤ 4, cát rời N &lt; 5, hoặc E0 &lt; 5 MPa.</summary>
        public static bool LaYeu(LopDatKhaiBao l) =>
            l.Loai == LoaiDat.BunSet || LaDinh(l.Loai) && (l.DoSet > 0.75 || l.N <= 4) || l.Loai is LoaiDat.Set or LoaiDat.SetPha && DoSetDung(l) > 0.75 || LaCat(l.Loai) && l.N < 5 || l.Loai != LoaiDat.DatLap && l.E0 is > 0 and < 5;

        /// <summary>Lỗi khiến chưa tính được (rỗng = dùng được). Dùng cho hộp thoại và kiểm tra dữ liệu nhập.</summary>
        public static List<string> KiemTra(DiaChatKhaiBao? d)
        {
            var loi = new List<string>();
            if (d?.Lop == null || d.Lop.Count == 0) { loi.Add("Chưa có lớp đất nào."); return loi; }
            double truoc = 0;
            for (int i = 0; i < d.Lop.Count; i++)
            {
                var l = d.Lop[i]; string t = $"Lớp {(l.Ma != "" ? l.Ma : (i + 1).ToString())}";
                if (l.DayLop is not double day) { loi.Add($"{t}: chưa có độ sâu đáy lớp."); continue; }
                if (day <= truoc) loi.Add($"{t}: đáy lớp {S(day / 1000)} m không sâu hơn lớp trên ({S(truoc / 1000)} m).");
                truoc = Math.Max(truoc, day);
                void Khoang(double? v, double a, double b, string ten) { if (v is double x && (x < a || x > b)) loi.Add($"{t}: {ten} = {S(x)} ngoài khoảng thường gặp {S(a)}–{S(b)}; kiểm tra số hoặc đơn vị."); }
                Khoang(l.Gamma, 10, 27, "γ (kN/m³)"); Khoang(l.N, 0, 200, "N"); Khoang(l.GocMaSat, 0, 50, "φ (độ)"); Khoang(l.LucDinh, 0, 300, "c (kPa)");
                Khoang(l.HeSoRong, 0.2, 5, "e"); Khoang(l.DoSet, -2, 4, "IL"); Khoang(l.E0, 0.1, 500, "E0 (MPa)"); Khoang(l.R0, 5, 5000, "R0 (kPa)");
            }
            return loi;
        }

        /// <summary>Tính nền. Trả null khi chưa có lớp đất hoặc số liệu còn lỗi (xem <see cref="KiemTra"/>).</summary>
        /// <param name="sauMacDinh">Chiều sâu đáy móng dùng khi người dùng không nhập, mm.</param>
        public static KetQuaNenDat? Tinh(DiaChatKhaiBao? d, double sauMacDinh = 1500, double canhCoc = 300, LoaiMong loaiMong = LoaiMong.TuDong, LoaiCoc loaiCoc = LoaiCoc.LyTam)
        {
            if (d?.Lop == null || d.Lop.Count == 0 || KiemTra(d).Count > 0) return null;
            var n = new NenDat(d);
            var kq = new KetQuaNenDat { Dat = n, Nguon = string.IsNullOrWhiteSpace(d.Nguon) ? "số liệu các lớp đất đã nhập" : d.Nguon!.Trim(), LaMau = d.LaMau == true };
            if (kq.LaMau && kq.Nguon.StartsWith("nền mẫu ", StringComparison.Ordinal)) kq.Nguon = "địa chất tham khảo khu vực " + kq.Nguon.Substring(8); // tệp lưu trước 26/12/2026
            double sau = (d.ChieuSauChonMong ?? sauMacDinh) / 1000;
            double dayHo = n.Lop[n.Lop.Count - 1].Day;

            // 1. Lớp yếu trong vùng ảnh hưởng
            double z0 = n.TuNenNha(sau);
            var yeu = n.Lop.Where(l => l.Day > z0 + 1e-6 && l.Dinh < z0 + VungAnhHuong && LaYeu(l.Lop)).ToList();
            if (yeu.Count > 0)
            {
                kq.NenDungCoc = true;
                kq.LyDo = $"{Ten(yeu[0].Lop)} là đất yếu, nằm từ {S(yeu[0].Dinh)} đến {S(yeu[0].Day)} m, trong vùng {S(VungAnhHuong)} m dưới đáy móng";
            }
            // 2. Đáy móng rơi vào đất lấp: tự hạ qua đất lấp khi dùng móng nông và người dùng không ấn định chiều sâu
            var lopDay = n.LopTai(z0)!;
            if (lopDay.Loai == LoaiDat.DatLap && !kq.NenDungCoc)
            {
                double dayLap = n.Lop.TakeWhile(l => l.Lop.Loai == LoaiDat.DatLap).Select(l => l.Day).DefaultIfEmpty(0).Last();
                double moi = Math.Ceiling((dayLap + 0.2 - n._mieng) * 10 - 1e-6) / 10;
                if (d.ChieuSauChonMong == null && moi <= 3)
                {
                    kq.CanhBao.Add($"Đất lấp dày {S(dayLap)} m: hạ đáy móng xuống {S(moi)} m để đặt vào đất tự nhiên.");
                    sau = moi; z0 = n.TuNenNha(sau); lopDay = n.LopTai(z0)!;
                    yeu = n.Lop.Where(l => l.Day > z0 + 1e-6 && l.Dinh < z0 + VungAnhHuong && LaYeu(l.Lop)).ToList();
                    if (yeu.Count > 0) { kq.NenDungCoc = true; kq.LyDo = $"{Ten(yeu[0].Lop)} là đất yếu trong vùng {S(VungAnhHuong)} m dưới đáy móng"; }
                }
                else { kq.NenDungCoc = true; kq.LyDo = $"đáy móng sâu {S(sau)} m vẫn nằm trong đất lấp dày {S(dayLap)} m"; }
            }
            kq.SauDayMong = sau; kq.LopDayMong = lopDay;
            if (lopDay.Loai != LoaiDat.DatLap) n.TinhR(kq, lopDay, z0, sau);
            if (z0 + VungAnhHuong > dayHo && !kq.NenDungCoc) kq.CanhBao.Add($"Hố khoan chỉ sâu {S(dayHo)} m, chưa hết vùng {S(VungAnhHuong)} m dưới đáy móng.");
            if (kq.R == null && !kq.NenDungCoc) kq.CanhBao.Add($"Thiếu số liệu để tính R tại {Ten(lopDay)}: cần c và φ, hoặc R0, hoặc e và IL.");
            if (d.MucNuocNgam == null) kq.CanhBao.Add("Không có mực nước ngầm: tính như đất ngập nước từ mặt đất (thiên an toàn).");

            var thieuGamma = n.Lop.Where(l => l.Lop.Gamma == null && l.Lop.Loai != LoaiDat.DatLap && !LaCat(l.Lop.Loai)).Select(l => l.Lop.Ma).ToList();
            if (thieuGamma.Count > 0) kq.CanhBao.Add($"Lớp {string.Join(", ", thieuGamma)} thiếu trọng lượng riêng: tạm lấy 18 kN/m³ (bùn 16).");

            // 3. Cọc
            var (coc, viSao) = n.ChonCoc(z0, loaiCoc == LoaiCoc.LyTam ? CocLyTam.Chon(canhCoc).D : canhCoc, loaiCoc);
            kq.Coc = coc;
            if (coc == null && (kq.NenDungCoc || loaiMong == LoaiMong.Coc)) kq.CanhBao.Add("Chưa tính được sức chịu tải cọc: " + viSao + " Cần nhập tay chiều dài và sức chịu tải cọc.");
            if (loaiMong is LoaiMong.Don or LoaiMong.Bang && kq.NenDungCoc) kq.CanhBao.Add($"Đang chọn móng nông nhưng {kq.LyDo}; nên dùng cọc hoặc xử lý nền.");
            if (kq.LaMau) kq.CanhBao.Add("Đây là địa chất tham khảo của khu vực, không phải khảo sát tại công trình. Trước khi thi công phải thay bằng báo cáo khảo sát tại công trình.");
            return kq;
        }

        // ---------------- Sức chịu tải nền ----------------

        // Mức đối chiếu số liệu tra bảng (26/12/2026), in ra hộp thoại và thuyết minh.
        public const string DoiChieuR = "Công thức (6) và hệ số γc1 của TCVN 9362:2026: lấy theo bài hướng dẫn tính nền trên ktxdbinhdinh.vn; CHƯA đối chiếu với bản in của tiêu chuẩn.";
        public const string DoiChieuR0 = "R0 quy ước vẫn theo TCVN 9362:2012, phụ lục D (chưa có bảng của bản 2026); các trị số khớp bảng cùng nguồn gốc trong ДБН В.2.1-10-2009 (bảng Е.2, Е.3), CHƯA đối chiếu với bản văn TCVN.";
        public const string DoiChieuCoc = "Bảng 2, 3, 4 và các hệ số γn, γk của TCVN 10304:2025: đã so với bản văn đăng trên kiemdinhxaydungmiennam.com và dự thảo 2024 của Bộ Xây dựng; CHƯA đối chiếu với bản in của tiêu chuẩn.";
        public const string DoiChieuSpt = "Số búa SPT không dùng để tính sức chịu tải cọc vì chưa có bảng D.1 (phụ lục D, TCVN 10304:2025). Chỉ dùng để nhận ra đất yếu, độ chặt của cát và lớp tựa mũi cọc.";

        /// <summary>Hệ số Mγ, Mq, Mc của TCVN 9362:2026 (bảng 3) theo công thức giải tích.</summary>
        public static (double A, double B, double D) HeSoABD(double phiDo)
        {
            if (phiDo < 0.01) return (0, 1, Math.PI);
            double p = phiDo * Math.PI / 180, cot = 1 / Math.Tan(p), k = Math.PI / (cot + p - Math.PI / 2);
            return (k / 4, 1 + k, k * cot);
        }

        private void TinhR(KetQuaNenDat kq, LopDatKhaiBao l, double z0, double h)
        {
            var ung = new List<(double R, string CanCu)>();
            bool ngap = z0 >= _nuoc - 1e-6;
            if (l.GocMaSat is double phi && (l.LucDinh != null || LaCat(l.Loai)))
            {
                double c = l.LucDinh ?? 0;
                var (A, B, D) = HeSoABD(phi);
                bool roi = LaCat(l.Loai) && DoChat(l) == 0;
                double gc1 = roi ? 1 : l.Loai switch
                {
                    LoaiDat.CatTrung or LoaiDat.CatTho or LoaiDat.CuoiSoi => 1.4,
                    LoaiDat.CatMin => 1.3,
                    LoaiDat.CatBui => ngap ? 1.1 : 1.25,
                    _ => DoSetDung(l) is double il ? il <= 0.25 ? 1.25 : il <= 0.5 ? 1.2 : 1.1 : 1.1,
                };
                double gDuoi = ngap ? Gamma(l) - GammaNuoc : Gamma(l), sbt = SigmaBt(z0);
                double r = gc1 * (A * 1.0 * gDuoi + B * sbt + D * c);
                ung.Add((r, $"TCVN 9362:2026 với c = {S(c)} kPa, φ = {S(phi)}° của lớp {l.Ma}"));
                kq.DienGiai.Add($"R = (γc1·γc2/k)·(Mγ·kz·b·γII + Mq·d1·γ'II + Mc·cII) = ({S(gc1)}·1/1)·({S(A, "0.###")}·1·{S(gDuoi)} + {S(B, "0.###")}·{S(sbt, "0.#")} + {S(D, "0.###")}·{S(c)}) = {S(r, "0.#")} kPa");
                kq.DienGiai.Add($"Lấy bề rộng quy ước b = 1 m (kz = 1), γc2 = 1 và không kể tầng hầm; k = 1 vì c, φ lấy từ thí nghiệm. d1·γ'II là ứng suất bản thân tại đáy móng sâu {S(h)} m, có kể đẩy nổi.");
                kq.DoiChieu.Add(DoiChieuR);
            }
            if (l.R0 is double r0) { ung.Add((r0, $"R0 của lớp {l.Ma} ghi trong báo cáo")); kq.DienGiai.Add($"R0 ghi trong báo cáo cho lớp {l.Ma}: {S(r0, "0.#")} kPa."); }
            if (ung.Count == 0 && R0QuyUoc(l, ngap) is double rq)
            {
                ung.Add((rq, $"R0 quy ước theo tên và trạng thái đất của lớp {l.Ma} (TCVN 9362:2012, phụ lục D), vì thiếu c, φ"));
                kq.DienGiai.Add($"Thiếu c, φ và R0: tra R0 quy ước = {S(rq, "0")} kPa.");
                kq.DoiChieu.Add(DoiChieuR0);
            }
            if (ung.Count == 0) return;
            var min = ung.OrderBy(u => u.R).First();
            kq.R = Math.Floor(min.R); kq.CanCuR = min.CanCu;
            if (ung.Count > 1) kq.DienGiai.Add($"Dùng trị nhỏ hơn: R = {S(kq.R.Value, "0")} kPa.");
        }

        /// <summary>Sức chịu tải quy ước R0 (kPa) theo loại cát và độ chặt, hoặc theo e và IL của đất dính; null khi thiếu số liệu.</summary>
        internal static double? R0QuyUoc(LopDatKhaiBao l, bool ngap)
        {
            if (LaCat(l.Loai))
            {
                if (DoChat(l) is not int ch || ch == 0) return null;
                bool chat = ch == 2;
                return l.Loai switch { LoaiDat.CuoiSoi or LoaiDat.CatTho => chat ? 600 : 500, LoaiDat.CatTrung => chat ? 500 : 400, LoaiDat.CatMin => ngap ? (chat ? 300 : 200) : (chat ? 400 : 300), _ => ngap ? (chat ? 150 : 100) : (chat ? 300 : 250) };
            }
            if (l.HeSoRong is not double e || l.DoSet is not double il || il > 1) return null;
            il = Math.Max(0, il);
            var b = l.Loai switch
            {
                LoaiDat.CatPha => new[] { (0.5, 300.0, 300.0), (0.7, 250, 200) },
                LoaiDat.SetPha => new[] { (0.5, 300.0, 250.0), (0.7, 250, 180), (1.0, 200, 100) },
                LoaiDat.Set => new[] { (0.5, 600.0, 400.0), (0.6, 500, 300), (0.8, 300, 200), (1.1, 250, 100) },
                _ => null,
            };
            if (b == null || e > b[b.Length - 1].Item1 + 1e-9) return null;
            e = Math.Max(e, b[0].Item1);
            for (int i = 1; i < b.Length; i++)
                if (e <= b[i].Item1 + 1e-9)
                {
                    double t = (e - b[i - 1].Item1) / (b[i].Item1 - b[i - 1].Item1);
                    double r0 = b[i - 1].Item2 + t * (b[i].Item2 - b[i - 1].Item2), r1 = b[i - 1].Item3 + t * (b[i].Item3 - b[i - 1].Item3);
                    return r0 + il * (r1 - r0);
                }
            return null;
        }

        /// <summary>Độ chặt của cát: 0 rời, 1 chặt vừa, 2 chặt; theo N, thiếu N thì theo chữ trong mô tả.</summary>
        internal static int? DoChat(LopDatKhaiBao l)
        {
            if (l.N is double n) return n < 10 ? 0 : n <= 30 ? 1 : 2;
            string m = l.MoTa.ToLowerInvariant();
            if (m.Contains("rời") || m.Contains("xốp")) return 0;
            if (m.Contains("chặt vừa")) return 1;
            return m.Contains("chặt") ? 2 : null;
        }

        // ---------------- Cọc ----------------

        private static bool ChiuMui(LopDatKhaiBao l) => !LaYeu(l) && !(LaDinh(l.Loai) && DoSetDung(l) > 0.6) && (l.Loai is LoaiDat.CuoiSoi or LoaiDat.Da
            || LaCat(l.Loai) && (l.N != null ? l.N >= 20 : DoChat(l) >= 1)
            || LaDinh(l.Loai) && (l.N != null ? l.N >= 15 : DoSetDung(l) <= 0.25));

        /// <summary>Độ sệt dùng để tính: số trong báo cáo; thiếu số thì lấy cận trên (thiên an toàn) của trạng thái ghi trong mô tả (TCVN 5746:2024, bảng F.3).</summary>
        public static double? DoSetDung(LopDatKhaiBao l)
        {
            if (l.DoSet != null || !LaDinh(l.Loai)) return l.DoSet;
            string m = l.MoTa.ToLowerInvariant();
            if (l.Loai == LoaiDat.CatPha) return m.Contains("chảy") ? 1.01 : m.Contains("dẻo") ? 1 : m.Contains("cứng") ? 0 : null;
            string conLai = m.Replace("dẻo chảy", "").Replace("dẻo cứng", "").Replace("nửa cứng", "");
            return conLai.Contains("chảy") ? 1.01 : m.Contains("dẻo chảy") ? 1 : m.Contains("dẻo mềm") ? 0.75 : m.Contains("dẻo cứng") ? 0.5 : m.Contains("nửa cứng") ? 0.25 : conLai.Contains("cứng") ? 0 : null;
        }

        /// <summary>Mốc tính độ sâu tra bảng 2, 3 (m từ miệng hố khoan): mặt đất tự nhiên; chỗ đắp hoặc đào quá 3 m thì lấy thấp hơn mặt đắp, cao hơn đáy đào 3 m (chú thích bảng 2).</summary>
        private double MocDoSau()
        {
            double lap = Lop.TakeWhile(l => l.Lop.Loai == LoaiDat.DatLap).Select(l => l.Day).DefaultIfEmpty(0).Last();
            return Math.Max(0, Math.Max(Math.Min(lap, 3 + Math.Min(0, _mieng)), _mieng - 3));
        }

        /// <summary>Hệ số điều kiện làm việc của đất cho cọc ép (bảng 4, mục 7): dưới mũi và trên thân.</summary>
        public static (double Mui, double Than) HeSoCocEp(LopDatKhaiBao l) => l.Loai switch
        {
            LoaiDat.CatTho or LoaiDat.CatTrung or LoaiDat.CatMin => (1.1, 1),
            LoaiDat.CatBui => (1.1, 0.8),
            LoaiDat.CuoiSoi => (1, 1), // bảng 4 không nêu cuội sỏi: không tăng
            _ => (DoSetDung(l) < 0.5 ? 1.1 : 1, 1),
        };

        private (KetQuaCocDat? Coc, string ViSao) ChonCoc(double z0, double canh, LoaiCoc loai)
        {
            double d = canh / 1000, ngam = Math.Max(1.5, 5 * d);
            string viSao = $"hố khoan sâu {S(Lop[Lop.Count - 1].Day)} m chưa gặp lớp đủ tốt để tựa mũi cọc (cát chặt vừa N ≥ 20, sét N ≥ 15).";
            for (int i = 0; i < Lop.Count; i++)
            {
                var l = Lop[i];
                if (!ChiuMui(l.Lop)) continue;
                double canNgam = l.Lop.Loai == LoaiDat.Da ? 0.5 : ngam;
                double dai = Math.Ceiling((Math.Max(l.Dinh + canNgam, z0 + 3) - z0 + 0.1) * 2 - 1e-6) / 2; // bội 0,5 m, kể 0,1 m ngàm đài
                double mui = z0 + dai - 0.1;
                if (mui > l.Day - 1 * d && l.Lop.Loai != LoaiDat.Da) continue; // lớp mỏng, mũi chọc thủng xuống dưới
                if (Lop.Any(x => x.Dinh > mui - 1e-6 && x.Dinh < mui + 3 && LaYeu(x.Lop))) continue;
                if (l.Lop.Loai == LoaiDat.Da) { viSao = "mũi cọc tựa vào đá, sức chịu tải theo vật liệu cọc hoặc cường độ đá do kỹ sư quyết định."; continue; }
                var kq = TinhCoc(z0, mui, dai, d, loai, i, out var thieu);
                if (kq != null) return (kq, "");
                viSao = thieu;
            }
            return (null, viSao);
        }

        private KetQuaCocDat? TinhCoc(double z0, double mui, double dai, double d, LoaiCoc loai, int iMui, out string thieu)
        {
            thieu = "";
            bool tron = loai == LoaiCoc.LyTam;
            double u = tron ? Math.PI * d : 4 * d, ab = tron ? Math.PI * d * d / 4 : d * d; // cọc ly tâm: mũi bịt kín
            // Bỏ ma sát từ lớp yếu sâu nhất trở lên và trong đất lấp: đất yếu lún có thể kéo cọc xuống (ma sát âm).
            int iYeu = -1;
            for (int i = 0; i < iMui; i++) if (LaYeu(Lop[i].Lop) || Lop[i].Lop.Loai == LoaiDat.DatLap) iYeu = i;
            var than = Lop.Select((l, i) => (l, i)).Where(x => x.i > iYeu && x.i <= iMui).Select(x => (x.l, Tu: Math.Max(x.l.Dinh, z0), Den: Math.Min(x.l.Day, mui))).Where(x => x.Den > x.Tu + 1e-6).ToList();
            var dayMui = Lop[iMui].Lop;
            double moc = MocDoSau();
            var kq = new KetQuaCocDat { Loai = loai, Canh = d * 1000, ChieuDai = dai * 1000, SauMui = mui, LopMui = Ten(dayMui), MocTraBang = moc, PhuongPhap = "tra bảng theo độ sệt, loại cát (TCVN 10304:2025, 7.2.2.1)" };
            var cacLop = than.Select(x => x.l.Lop).Concat(new[] { dayMui }).Distinct().ToList();
            var hut = cacLop.FirstOrDefault(l => Cot(l) == null || LaCat(l.Loai) && DoChat(l) == null);
            if (hut != null) { thieu = $"{Ten(hut)} thiếu {(LaCat(hut.Loai) ? "độ chặt hoặc N (SPT)" : "độ sệt IL hoặc trạng thái (dẻo cứng, dẻo mềm…)")}."; return null; }
            var (gMui, _) = HeSoCocEp(dayMui);
            double qb = Bang2(mui - moc, dayMui);
            kq.DoiChieu.Add(DoiChieuCoc);
            if (cacLop.Any(l => l.N != null)) kq.DoiChieu.Add(DoiChieuSpt);
            kq.SucKhangMui = gMui * qb * ab;
            kq.DienGiai.Add($"{char.ToUpper(kq.Ten[0])}{kq.Ten.Substring(1)}, dài {S(dai)} m, mũi sâu {S(mui)} m từ miệng hố khoan, trong {Ten(dayMui)}. Phương pháp: {kq.PhuongPhap}.");
            if (moc > 0) kq.DienGiai.Add($"Độ sâu tra bảng 2 và 3 tính từ mốc sâu {S(moc)} m dưới miệng hố khoan (mặt đất tự nhiên hoặc cao độ quy ước).");
            foreach (var l in cacLop.Where(l => LaDinh(l.Loai) && l.DoSet == null)) kq.DienGiai.Add($"Không có số IL của {Ten(l)}: lấy IL = {S(DoSetDung(l)!.Value)}, cận trên của trạng thái ghi trong mô tả.");
            kq.DienGiai.Add($"Mũi: qb = {S(qb, "0")} kPa, γR,R = {S(gMui)}; {S(gMui)} × {S(qb, "0")} × {S(ab, "0.####")} = {S(kq.SucKhangMui, "0")} kN");
            foreach (var x in than)
            {
                double dz = x.Den - x.Tu;
                var l = x.l.Lop;
                if (LaCat(l.Loai) && DoChat(l) == 0) { kq.DienGiai.Add($"Thân, {Ten(l)}: cát rời, không tính ma sát."); continue; }
                // Bảng 3 dùng cho đoạn không dày quá 2 m
                int k = Math.Max(1, (int)Math.Ceiling(dz / 2 - 1e-9));
                double f = Enumerable.Range(0, k).Average(j => Bang3(x.Tu + dz * (j + 0.5) / k - moc, l)), g = HeSoCocEp(l).Than;
                kq.SucKhangThan += u * g * f * dz;
                kq.DienGiai.Add($"Thân, {Ten(l)}: {S(x.Tu)}–{S(x.Den)} m, f = {S(f, "0.#")} kPa, γR,f = {S(g)}; u·γR,f·f·h = {S(u)} × {S(g)} × {S(f, "0.#")} × {S(dz)} = {S(u * g * f * dz, "0")} kN");
            }
            kq.DienGiai.Add($"Chịu nhổ (7.2.2.4): Rk,nhổ = γc·u·ΣγR,f·f·h = {S(dai < 4.1 ? 0.6 : 0.8)} × {S(kq.SucKhangThan, "0")} = {S(kq.SucChiuNho, "0")} kN, chưa kể trọng lượng cọc; γk = 1,75 khi đài có 1–5 cọc, 1,65 khi có 6–10 cọc.");
            if (iYeu >= 0) kq.DienGiai.Add($"Bỏ ma sát thân cọc từ mặt đất đến {S(Lop[iYeu].Day)} m (đất lấp, đất yếu). Chưa trừ ma sát âm; nếu tôn nền trên đất yếu thì kỹ sư phải kể thêm.");
            kq.SucChiuTai = Math.Floor(kq.CucHan / (GammaN * GammaK) / 10) * 10;
            kq.DienGiai.Add($"Rk = {S(kq.CucHan, "0")} kN; Rd = Rk/(γn·γk) = {S(kq.CucHan, "0")}/({S(GammaN)} × {S(GammaK)}) → lấy {S(kq.SucChiuTai, "0")} kN (công trình cấp C2; γk = 1,4 vì tra bảng)");
            if (tron)
            {
                double a0 = CocLyTam.DienTich(d * 1000), ra = CocLyTam.SucChiuNen(d * 1000);
                int doan = CocLyTam.SoDoan(d * 1000, dai * 1000);
                kq.DienGiai.Add($"Theo vật liệu (TCVN 7888:2014, phụ lục B): thành dày {S(CocLyTam.Chon(d * 1000).Day)} mm, A0 = {S(a0, "0")} mm²; Ra = (σcu/{S(CocLyTam.HeSoAnToan)} − σce/4)·A0 = ({S(CocLyTam.SigmaCu)}/{S(CocLyTam.HeSoAnToan)} − {S(CocLyTam.SigmaCe)}/4)·A0 = {S(ra, "0")} kN {(ra >= kq.SucChiuTai ? "≥" : "<")} {S(kq.SucChiuTai, "0")} kN{(ra < kq.SucChiuTai ? ": vật liệu cọc quyết định" : "")}");
                kq.SucChiuTai = Math.Min(kq.SucChiuTai, Math.Floor(ra / 10) * 10);
                if (doan > 1) kq.DienGiai.Add($"Cọc ghép từ {doan} đoạn, mỗi đoạn không quá {S(CocLyTam.Chon(d * 1000).DoanDaiNhat / 1000)} m.");
                kq.DoiChieu.Add(CocLyTam.DoiChieu);
            }
            if (kq.SucChiuTai < 50) { thieu = "sức chịu tải tính ra quá nhỏ."; return null; }
            return kq;
        }

        private static double? Cot(LopDatKhaiBao l) => l.Loai switch
        {
            LoaiDat.CuoiSoi or LoaiDat.CatTho or LoaiDat.CatTrung or LoaiDat.CatMin or LoaiDat.CatBui => 0,
            LoaiDat.Set or LoaiDat.SetPha or LoaiDat.CatPha or LoaiDat.BunSet => DoSetDung(l),
            _ => null,
        };

        private static readonly double[] Sau2 = { 3, 4, 5, 7, 10, 15, 20, 25, 30, 35 };
        // Cột: cuội sỏi, cát thô, cát trung, cát mịn, cát bụi
        private static readonly double[][] Qb2Cat =
        {
            new double[] { 7500, 6600, 3100, 2000, 1100 }, new double[] { 8300, 6800, 3200, 2100, 1250 }, new double[] { 8800, 7000, 3400, 2200, 1300 }, new double[] { 9700, 7300, 3700, 2400, 1400 },
            new double[] { 10500, 7700, 4000, 2600, 1500 }, new double[] { 11700, 8200, 4400, 2900, 1650 }, new double[] { 12600, 8500, 4800, 3200, 1800 }, new double[] { 13400, 9000, 5200, 3500, 1950 },
            new double[] { 14200, 9500, 5600, 3800, 2100 }, new double[] { 15000, 10000, 6000, 4100, 2250 },
        };
        // Cột: IL = 0; 0,1; 0,2; 0,3; 0,4; 0,5; 0,6
        private static readonly double[][] Qb2Set =
        {
            new double[] { 7500, 4000, 3000, 2000, 1200, 1100, 600 }, new double[] { 8300, 5100, 3800, 2500, 1600, 1250, 700 }, new double[] { 8800, 6200, 4000, 2800, 2000, 1300, 800 }, new double[] { 9700, 6900, 4300, 3300, 2200, 1400, 850 },
            new double[] { 10500, 7300, 5000, 3500, 2400, 1500, 900 }, new double[] { 11700, 7500, 5600, 4000, 2900, 1650, 1000 }, new double[] { 12600, 8500, 6200, 4500, 3200, 1800, 1100 }, new double[] { 13400, 9000, 6800, 5200, 3500, 1950, 1200 },
            new double[] { 14200, 9500, 7400, 5600, 3800, 2100, 1300 }, new double[] { 15000, 10000, 8000, 6000, 4100, 2250, 1400 },
        };
        private static readonly double[] Sau3 = { 1, 2, 3, 4, 5, 6, 8, 10, 15, 20, 25, 30, 35 };
        // Cột: IL ≤ 0,2 (cát thô, trung); 0,3 (cát mịn); 0,4 (cát bụi); 0,5; 0,6; 0,7; 0,8; 0,9; 1,0
        private static readonly double[][] F3 =
        {
            new double[] { 35, 23, 15, 12, 8, 4, 4, 3, 2 }, new double[] { 42, 30, 21, 17, 12, 7, 5, 4, 4 }, new double[] { 48, 35, 25, 20, 14, 8, 7, 6, 5 }, new double[] { 53, 38, 27, 22, 16, 9, 8, 7, 5 },
            new double[] { 56, 40, 29, 24, 17, 10, 8, 7, 6 }, new double[] { 58, 42, 31, 25, 18, 10, 8, 7, 6 }, new double[] { 62, 44, 33, 26, 19, 10, 8, 7, 6 }, new double[] { 65, 46, 34, 27, 19, 10, 8, 7, 6 },
            new double[] { 72, 51, 38, 28, 20, 11, 8, 7, 6 }, new double[] { 79, 56, 41, 30, 20, 12, 8, 7, 6 }, new double[] { 86, 61, 44, 32, 20, 12, 8, 7, 6 }, new double[] { 93, 66, 47, 34, 21, 12, 9, 8, 7 },
            new double[] { 100, 70, 50, 36, 22, 13, 9, 8, 7 },
        };

        private static double Noi(double[] hang, double[][] bang, double z, double cot)
        {
            z = Math.Min(Math.Max(z, hang[0]), hang[hang.Length - 1]);
            cot = Math.Min(Math.Max(cot, 0), bang[0].Length - 1);
            int i = 1; while (i < hang.Length - 1 && z > hang[i]) i++;
            double tz = (z - hang[i - 1]) / (hang[i] - hang[i - 1]);
            int j = Math.Min((int)cot, bang[0].Length - 2); double tc = cot - j;
            double O(int a) => bang[a][j] + tc * (bang[a][j + 1] - bang[a][j]);
            return O(i - 1) + tz * (O(i) - O(i - 1));
        }

        internal static double Bang2(double z, LopDatKhaiBao l) => LaCat(l.Loai)
            ? Noi(Sau2, Qb2Cat, z, l.Loai switch { LoaiDat.CuoiSoi => 0, LoaiDat.CatTho => 1, LoaiDat.CatTrung => 2, LoaiDat.CatMin => 3, _ => 4 })
            : DoSetDung(l) > 0.6 ? 0 : Noi(Sau2, Qb2Set, z, DoSetDung(l)!.Value * 10);

        internal static double Bang3(double z, LopDatKhaiBao l) =>
            Noi(Sau3, F3, z, LaCat(l.Loai) ? l.Loai switch { LoaiDat.CatMin => 1, LoaiDat.CatBui => 2, _ => 0 } : (DoSetDung(l)!.Value - 0.2) * 10);
    }
}
