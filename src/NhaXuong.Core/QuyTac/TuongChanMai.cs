using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Trụ thép đỡ tường chắn mái, thép hình cán nóng (đặc trưng theo bảng nhà sản xuất, kể góc lượn).</summary>
    public sealed record ThepTruChanMai(string Ten, double H, double B, double Tw, double Tf, double A, double Ix, double Iy)
    {
        public static readonly IReadOnlyList<ThepTruChanMai> Bang = new[]
        {
            new ThepTruChanMai("H100x100x6x8", 100, 100, 6, 8, 2159, 3.78e6, 1.34e6),
            new ThepTruChanMai("H125x125x6.5x9", 125, 125, 6.5, 9, 3000, 8.39e6, 2.93e6),
            new ThepTruChanMai("H150x150x7x10", 150, 150, 7, 10, 3965, 1.62e7, 5.63e6),
            new ThepTruChanMai("H200x200x8x12", 200, 200, 8, 12, 6353, 4.72e7, 1.6e7),
            new ThepTruChanMai("H250x250x9x14", 250, 250, 9, 14, 9143, 1.07e8, 3.65e7),
        };

        /// <summary>Bu lông chân trụ và bề dày bản đế đi theo cỡ trụ.</summary>
        public double DBuLong => H <= 100 ? 16 : H <= 150 ? 20 : H <= 200 ? 27 : 36;
        public double DayBanDe => H <= 125 ? 20 : H <= 150 ? 25 : H <= 200 ? 32 : 40;
        /// <summary>Diện tích chịu kéo của một bu lông chân trụ, mm².</summary>
        public double AbnBuLong => DBuLong switch { 16 => 157, 20 => 245, 27 => 459, _ => 817 };
        /// <summary>Đường hàn góc cánh trụ vào bản đế: chiều cao hh và tổng chiều dài tính toán hai mặt cánh, mm.</summary>
        public double DuongHan => H <= 150 ? 8 : 10;
        public double DaiDuongHan => 2 * B - Tw - 40;
        /// <summary>Tay đòn từ hàng bu lông chịu kéo tới cánh nén, mm.</summary>
        public double TayDonBuLong => H + TuongChanMaiDinhVi.BuLongCachCanh - Tf / 2;

        /// <summary>Hệ số khí động của tường chắn (hai mặt đều hứng gió). Giả thiết của phần mềm, kỹ sư đối chiếu phụ lục F TCVN 2737:2023.</summary>
        public const double Cx = 1.4;
        /// <summary>Ứng suất uốn cho phép khi chọn cỡ, MPa.</summary>
        private const double SigmaChon = 185;

        /// <summary>Áp lực gió tính toán lên tường chắn, kN/m² (γf = 2,1; W3s,10 = 0,852·Wo; Gf = 0,85; k(z) tại đỉnh tường).</summary>
        public static double ApLuc(DiaDiem? noi, double zDinh)
        {
            string vung = (noi?.VungGio ?? "II-B").TrimEnd('A', 'B').TrimEnd('-');
            double w0 = vung switch { "I" => 0.65, "III" => 1.25, "IV" => 1.55, "V" => 1.85, _ => 0.95 }, z = Math.Max(5, zDinh);
            var (zg, al) = noi?.DangDiaHinh switch { DangDiaHinh.A => (213.36, 11.5), DangDiaHinh.C => (365.76, 7.0), _ => (274.32, 9.5) };
            return GammaF * 0.852 * 0.85 * w0 * 2.01 * Math.Pow(z / zg, 2 / al) * Cx;
        }
        private const double GammaF = 2.1;

        /// <summary>Xà gồ chữ C nhỏ nhất đủ bền và đủ cứng (võng ≤ L/200) cho nhịp <paramref name="buoc"/> (m), chia hàng tối đa BuocXaGo.</summary>
        public static TietDienKc ChonXaGo(DiaDiem? noi, double buoc, double zDinh)
        {
            double q = ApLuc(noi, zDinh) * TuongChanMaiDinhVi.BuocXaGo / 1000, m = q * buoc * buoc / 8 * 1e6;
            TietDienKc? kq = null;
            foreach (var (h, b, c, t) in new[] { (150.0, 50.0, 20.0, 1.8), (175, 62, 20, 2), (200, 65, 20, 2), (200, 65, 20, 2.5), (250, 72, 20, 2.5), (250, 72, 20, 3), (300, 80, 22, 3) })
            {
                kq = TietDienKc.ThepHinhMong(DangTietDien.C, h, b, c, t);
                if (m / kq.Wx <= 230 && 5 * q / GammaF * Math.Pow(buoc * 1000, 4) / (384 * kq.E * kq.Ix) <= buoc * 1000 / 200) break;
            }
            kq!.NguonGoc = "chọn theo gió tường chắn mái";
            return kq;
        }

        /// <summary>Mô men chân trụ tính toán, kNm: trụ công xôn chịu gió trên bề rộng một bước khung (m), cao <paramref name="cao"/> (m).</summary>
        public static double MoMen(DiaDiem? noi, double buoc, double zDinh, double cao)
            => ApLuc(noi, zDinh) * buoc * cao * cao / 2;

        /// <summary>Cỡ nhỏ nhất đủ bền. Chọn sẵn ở đây để hình, khối lượng cùng một cỡ; bản tính bền ở ThietKeChanMai kiểm tra lại.</summary>
        public static ThepTruChanMai Chon(DiaDiem? noi, double buoc, double zDinh, double cao)
        {
            double m = MoMen(noi, buoc, zDinh, cao) * 1e6, v = 2 * m / Math.Max(1, cao * 1000);
            return Bang.FirstOrDefault(t => m / (t.Ix / (t.H / 2)) <= SigmaChon && t.ChanTruDat(m, v)) ?? Bang[Bang.Count - 1];
        }

        /// <summary>Bu lông 8.8 (kéo và cắt cùng lúc), bản đế và đường hàn cánh đủ sức với mô men m (Nmm), lực cắt v (N).</summary>
        private bool ChanTruDat(double m, double v)
        {
            double nt = m / TayDonBuLong / 2, keo = nt / (0.54 * 800 * 0.9 * AbnBuLong), cat = v / 4 / (0.4 * 800 * 0.9 * AbnBuLong);
            return Math.Sqrt(keo * keo + cat * cat) <= 0.98 && 1.5 * nt / (DayBanDe * DayBanDe) <= 210 && m / (H - Tf) / (0.7 * DuongHan * DaiDuongHan) <= 175;
        }

        public TietDienKc TietDien()
        {
            var t = TietDienKc.ChuI(H, B, Tw, Tf);
            t.Ten = Ten; t.A = A; t.Ix = Ix; t.Iy = Iy; t.NguonGoc = "thép hình cán nóng";
            return t;
        }
    }

    /// <summary>
    /// Tường chắn mái theo bản mẫu "Nhà xưởng 2, mặt cắt 1-1": tấm bao che bốn mặt nhà chạy thẳng lên một cao độ che kín mái,
    /// đỉnh có tôn úp; máng xối tôn nằm phía trong tường dọc, thành phía tường cao hơn thành phía mái; nước qua tường ra hộp thu rồi vào ống đứng ngoài nhà.
    /// Khoảng cách "từ mặt ngoài" đo từ mặt ngoài tường vào trong nhà, mm. Mọi bản vẽ, khối lượng và mô hình 3D lấy hình ở đây.
    /// </summary>
    public sealed class TuongChanMaiDinhVi
    {
        /// <summary>Úp đỉnh: nhô khỏi mặt tường, cánh ngoài, cánh trong (mẫu 28, 145, 175).</summary>
        public const double UpNho = 28, UpCanhNgoai = 145, UpCanhTrong = 175;
        /// <summary>Bản đế trụ nhô khỏi cánh trụ; bu lông cách cánh trụ.</summary>
        public const double NhoBanDe = 75, BuLongCachCanh = 40;
        /// <summary>Hộp thu nước ngoài tường: rộng, cao, đáy thấp hơn đáy máng; cổ thoát xuyên tường cao 150 (mẫu 260 × 620).</summary>
        public const double HopRong = 260, HopCao = 620, HopDuoiMang = 246, CoThoatDay = 24, CoThoatCao = 150, HopCachTuong = 20;
        /// <summary>Xà gồ trong tường chắn cách nhau tối đa (mẫu 950).</summary>
        public const double BuocXaGo = 1000;
        /// <summary>Khoảng cách lớn nhất giữa hai hàng xà gồ của tường này; bước khung lớn thì bản tính giảm xuống.</summary>
        public double BuocHangXaGo { get; set; } = BuocXaGo;
        /// <summary>Mép tôn mái thò vào lòng máng.</summary>
        public const double TonThoMang = 50;

        /// <summary>Cao độ đỉnh tường, mm so với ±0.000.</summary>
        public double ZDinh { get; set; }
        /// <summary>Chiều cao tính từ đỉnh cột biên.</summary>
        public double Cao { get; set; }
        public LoaiTamBaoChe LoaiTam { get; set; }
        /// <summary>Chiều dày thật của tấm (tôn 0,45; panel 50…).</summary>
        public double DayTam { get; set; }
        /// <summary>Mặt sau tấm, từ mặt ngoài tường: tôn tính theo chiều cao sóng, không nhỏ hơn 50.</summary>
        public double LungTam => Math.Max(50, DayTam);
        public ThepTruChanMai Tru { get; set; } = ThepTruChanMai.Bang[0];
        public TietDienKc XaGoThep { get; set; } = new();
        /// <summary>Mặt ngoài trụ, từ mặt ngoài tường.</summary>
        public double TruTu { get; set; }
        public double TruDen => TruTu + Tru.H;
        /// <summary>Thành máng phía tường, phía mái; mép tôn mái (từ mặt ngoài tường).</summary>
        public double MangTu { get; set; }
        public double MangDen { get; set; }
        public double MepTon => MangDen - TonThoMang;

        public TuongChanMaiDinhVi VoiTru(ThepTruChanMai t) { var c = (TuongChanMaiDinhVi)MemberwiseClone(); c.Tru = t; return c; }

        /// <summary>Hình cắt tôn úp đỉnh: (từ mặt ngoài tường, cao độ).</summary>
        public (double D, double Z)[] UpDinh => new[] { (-UpNho, ZDinh - UpCanhNgoai), (-UpNho, ZDinh + 5), (TrongTuong, ZDinh + 5), (TrongTuong, ZDinh - UpCanhTrong) };
        /// <summary>Mặt trong của tường chắn (sau xà gồ).</summary>
        public double TrongTuong => TruTu;

        /// <summary>Cao độ các hàng xà gồ trong phần tường cao hơn <paramref name="zChan"/>, hàng trên cùng sát đỉnh.</summary>
        public List<double> XaGo(double zChan)
        {
            double z1 = ZDinh - 100, h = z1 - zChan;
            if (h < 150) return new();
            int n = Math.Max(1, (int)Math.Ceiling(h / BuocHangXaGo - 1e-6));
            return Enumerable.Range(1, n).Select(i => Math.Round(zChan + h * i / n)).ToList();
        }
    }
}
