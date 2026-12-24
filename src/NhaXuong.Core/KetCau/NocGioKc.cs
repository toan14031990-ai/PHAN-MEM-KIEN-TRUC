using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Quy cách bu lông dùng chung cho bản vẽ và bảng thống kê.</summary>
    public static class BuLongKc
    {
        /// <summary>Chiều dài bu lông: tập bản kẹp + 2 long đen + đai ốc 0,8d + 3 bước ren, làm tròn lên 10.</summary>
        public static double ChieuDai(double kep, double d) => Math.Ceiling((kep + 2 * 4 + 0.8 * d + 3 * 2.5) / 10) * 10;
        public static double KgM(double d) => 0.00617 * d * d;
        public const string CapBenXaGo = "cấp bền 4.6";
    }

    /// <summary>Cấu tạo liên kết khung nóc gió (SƠ BỘ, theo cấu tạo – chưa kiểm tra bền). Bản mẫu không ghi bu lông, bản mã của nóc gió;
    /// tờ chi tiết, bảng thống kê và dự toán cùng lấy số ở đây.
    /// Mỗi nửa khung (trụ + kèo nóc + đoạn treo) hàn sẵn ở xưởng; ngoài công trường bắt bu lông chân trụ và đỉnh nóc.</summary>
    public static class LienKetNocGio
    {
        // Chân trụ: bản đế trên cánh kèo chính, 4 bu lông nằm giữa hai cánh trụ, hai bên bụng.
        public const double DBuLong = 16, RongBanDe = 140, BuLongDoc = 80, BuLongNgang = 60, DaySuonKeo = 8;
        // Đỉnh kèo nóc: hai bản bích đứng.
        public const double DayBich = 10, RongBich = 140, HangBich = 80, DayBuLongBich = 60;
        // Xà gồ C đỡ tôn: bản đỡ hàn vào cánh trụ / đoạn treo, nằm trên bụng xà gồ.
        public const double DBuLongXaGo = 12, DayBanDo = 6, RongBanDo = 100, DaiBanDo = 160, BuLongDo1 = 50, BuLongDo2 = 120;
        // Bản mã xà gồ mái: như xà gồ mái chính.
        public const double DayBanMaXaGo = 6, RongBanMaXaGo = 120;
        public const double DuongHan = 4;
        public const int BuLongChanTru = 4, BuLongDinh = 4, BuLongMoiXaGo = 2;
        public static double CaoBanMaXaGo(TietDienKc xaGo) => xaGo.H - 30;
        /// <summary>Chiều cao bản bích đỉnh nóc: hết chiều cao đứng của kèo nóc, tròn 5.</summary>
        public static double CaoBich(double cosAlpha) => Math.Ceiling(HinhNocGio.CaoThep / cosAlpha / 5) * 5;
        public static double KepChanTru(TietDienKc keo) => HinhNocGio.DayBanDe + keo.Tf;
    }

    public sealed record BanThepNocGio(string Ten, double Day, double Rong, double Dai, int SoMotKhung)
    {
        public string QuyCach => $"PL{Day:0}x{Rong:0}x{Dai:0}";
        public double Kg => Day * Rong * Dai * 7.85e-6;
    }

    public sealed record BuLongNocGio(string Ten, double D, double Dai, string CapBen, int SoMotKhung, string DienGiai)
    {
        public string QuyCach => $"M{D:0}x{Dai:0}";
    }

    /// <summary>Kết cấu thép của một nóc gió: khung I160 ở từng khung ngang, xà gồ chạy dọc, bản thép và bu lông mỗi khung.</summary>
    public sealed class NocGioKc
    {
        public CuaTroiDinhVi ViTri { get; set; } = new();
        /// <summary>Hoành độ các khung đỡ nóc gió.</summary>
        public List<double> X { get; set; } = new();
        public TietDienKc Khung { get; set; } = new();
        public TietDienKc XaGoDo { get; set; } = new();
        public TietDienKc XaGoMai { get; set; } = new();
        /// <summary>Tim các thanh trên mặt phẳng khung (thanh theo khung và xà gồ dọc).</summary>
        public List<ThanhNocGio> Thanh { get; set; } = new();
        public List<BanThepNocGio> BanThep { get; set; } = new();
        public List<BuLongNocGio> BuLong { get; set; } = new();
        public double Dai => ViTri.X1 - ViTri.X0;

        /// <summary>Hoành độ các khung ngang nằm trong đoạn có nóc gió.</summary>
        public static List<double> KhungDo(CuaTroiDinhVi c, IEnumerable<KhungNgangKc> khung) =>
            khung.Select(k => k.X).Where(x => x > c.X0 - 1000 && x < c.X1 + 1000).GroupBy(Math.Round).Select(g => g.First()).OrderBy(x => x).ToList();

        public static NocGioKc Dung(CuaTroiDinhVi c, MoHinhMai mai, MoHinhKetCau kc, string capBenLienKet)
        {
            var khung = TietDienKc.ChuI(HinhNocGio.CaoThep, HinhNocGio.RongCanh, HinhNocGio.DayBung, HinhNocGio.DayCanh);
            khung.NguonGoc = "sơ bộ theo bản vẽ mẫu";
            var xg = TietDienKc.ThepHinhMong(DangTietDien.C, HinhNocGio.CaoXaGoDo, HinhNocGio.CanhXaGoDo, 20, 2);
            xg.NguonGoc = "sơ bộ theo bản vẽ mẫu";
            var n = new NocGioKc { ViTri = c, X = KhungDo(c, kc.KhungNgang), Khung = khung, XaGoDo = xg, XaGoMai = kc.XaGoMai, Thanh = HinhNocGio.TrucThanh(c, mai) };
            int soXgMai = n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoMai), soXgDo = n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoDo);
            bool thep = kc.VatLieuKhung == VatLieuKc.Thep;
            n.BanThep.Add(new("Bản đế trụ", HinhNocGio.DayBanDe, LienKetNocGio.RongBanDe, HinhNocGio.DaiBanDe, 2));
            if (thep)
                n.BanThep.Add(new("Sườn kèo dưới trụ", LienKetNocGio.DaySuonKeo, Math.Floor((kc.Keo.B - kc.Keo.Tw) / 2 / 5) * 5, Math.Floor(kc.Keo.H - 2 * kc.Keo.Tf), 4));
            n.BanThep.Add(new("Bản bích đỉnh kèo", LienKetNocGio.DayBich, LienKetNocGio.RongBich, LienKetNocGio.CaoBich(mai.CosAlpha), 2));
            n.BanThep.Add(new("Bản đỡ xà gồ C", LienKetNocGio.DayBanDo, LienKetNocGio.RongBanDo, LienKetNocGio.DaiBanDo, soXgDo));
            n.BanThep.Add(new("Bản mã xà gồ mái", LienKetNocGio.DayBanMaXaGo, LienKetNocGio.RongBanMaXaGo, LienKetNocGio.CaoBanMaXaGo(kc.XaGoMai), soXgMai));
            const double d = LienKetNocGio.DBuLong, dx = LienKetNocGio.DBuLongXaGo;
            n.BuLong.Add(thep
                ? new("Chân trụ – kèo", d, BuLongKc.ChieuDai(LienKetNocGio.KepChanTru(kc.Keo), d), capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}")
                : new("Chân trụ – dầm mái BTCT (bu lông hoá chất)", d, 190, capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}, cắm sâu 125"));
            n.BuLong.Add(new("Đỉnh kèo nóc", d, BuLongKc.ChieuDai(2 * LienKetNocGio.DayBich, d), capBenLienKet, LienKetNocGio.BuLongDinh, $"{LienKetNocGio.BuLongDinh}/khung"));
            n.BuLong.Add(new("Xà gồ nóc gió", dx, 35, BuLongKc.CapBenXaGo, LienKetNocGio.BuLongMoiXaGo * (soXgDo + soXgMai), $"{soXgDo + soXgMai} xà gồ × {LienKetNocGio.BuLongMoiXaGo}"));
            return n;
        }

        /// <summary>Các dòng thống kê thép hình của nóc gió.</summary>
        public IEnumerable<DongThepHinh> ThongKe()
        {
            const string nhom = "Nóc gió";
            foreach (var (phan, ten) in new[] { (PhanNocGio.Tru, "Trụ nóc gió"), (PhanNocGio.KeoNoc, "Kèo nóc của nóc gió"), (PhanNocGio.DiemTreo, "Đoạn treo nóc gió") })
            {
                var t = Thanh.Where(x => x.Phan == phan).ToList();
                if (t.Count > 0 && X.Count > 0) yield return new DongThepHinh(nhom, ten, Khung.Ten, t.Count * X.Count, Math.Round(t[0].Dai), Khung.KgM);
            }
            foreach (var b in BanThep) if (X.Count > 0 && b.SoMotKhung > 0) yield return new DongThepHinh(nhom, b.Ten + " nóc gió", b.QuyCach, b.SoMotKhung * X.Count, 1000, b.Kg);
            foreach (var (phan, ten, td) in new[] { (PhanNocGio.XaGoDo, "Xà gồ đỡ tôn nóc gió (ΣL)", XaGoDo), (PhanNocGio.XaGoMai, "Xà gồ mái nóc gió (ΣL)", XaGoMai) })
                yield return new DongThepHinh(nhom, ten, td.Ten, 1, Thanh.Count(x => x.Phan == phan) * Dai, td.KgM);
            foreach (var b in BuLong) if (X.Count > 0) yield return new DongThepHinh(nhom, $"Bu lông {char.ToLowerInvariant(b.Ten[0])}{b.Ten.Substring(1)}", b.QuyCach, b.SoMotKhung * X.Count, b.Dai, BuLongKc.KgM(b.D));
        }
    }
}
