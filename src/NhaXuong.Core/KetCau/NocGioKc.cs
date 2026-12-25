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

    /// <summary>Cấu tạo liên kết khung nóc gió; bền kiểm tra theo tải từng công trình ở ThietKeNocGio (NhaXuong.Structural). Bản mẫu không ghi bu lông, bản mã của nóc gió;
    /// tờ chi tiết, bảng thống kê và dự toán cùng lấy số ở đây.
    /// Mỗi nửa khung (trụ + kèo nóc + đoạn treo) hàn sẵn ở xưởng; ngoài công trường bắt bu lông chân trụ và đỉnh nóc.</summary>
    public static class LienKetNocGio
    {
        // Chân trụ: bản đế trên cánh kèo chính, 4 bu lông nằm giữa hai cánh trụ, hai bên bụng.
        public const double DBuLong = 16, RongBanDe = 140, BuLongDoc = 80, BuLongNgang = 60, DaySuonKeo = 8;
        // Đỉnh kèo nóc: hai bản bích đứng.
        public const double DayBich = 10, RongBich = 140, HangBich = 80, DayBuLongBich = 60;
        // Xà gồ C đỡ tôn: bản đỡ hàn vào cánh trụ / đoạn treo, nằm trên bụng xà gồ.
        public const double RongBanDo = 100, DaiBanDo = 160, BuLongDo1 = 50, BuLongDo2 = 120;
        public static double DayBanDo(CuaTroiDinhVi c) => c.CanhXaGo > 50 ? 8 : 6;
        public static double DBuLongXaGo(ThepNocGio t) => t.LaNang ? 16 : 12;
        // Bản mã xà gồ mái: như xà gồ mái chính.
        public const double DayBanMaXaGo = 6, RongBanMaXaGo = 120;
        /// <summary>Chiều cao đường hàn góc: chân trụ (bản đế 12) và các chỗ còn lại (bản ≤ 10), không nhỏ hơn mức cấu tạo và ≤ 1,2 lần bản mỏng.</summary>
        public const double DuongHanDe = 6, DuongHan = 5;
        /// <summary>Sườn kèo nóc đối đầu với hai cánh trụ (góc cứng).</summary>
        public const double DaySuonKeoNoc = 6;
        /// <summary>Giằng chéo dọc nhà giữa hai trụ liền nhau: thanh tròn ren hai đầu, luồn lỗ bụng trụ cách mép 80, bản đệm + long đen vát + 2 đai ốc.</summary>
        public const double DGiang = 16, GiangCachMep = 80, GiangLech = 30, DayDemGiang = 8, CanhDemGiang = 80, NhipGiangToiDa = 48000;
        /// <summary>Bu lông hoá chất chân trụ trên dầm mái BTCT: chiều sâu cắm.</summary>
        public const double SauNeo = 125;
        /// <summary>Bước khung lớn hơn trị số này thì lực nhổ chân trụ vượt sức chịu của bê tông quanh bu lông hoá chất:
        /// dùng bu lông xuyên suốt chiều cao dầm mái BTCT, đặt ống chờ trước khi đổ, bản đệm dưới đáy dầm.</summary>
        public const double BuocKhungBuLongXuyen = 7500;
        public const double DayDemDayDam = 12;
        public const int BuLongChanTru = 4, BuLongDinh = 4, BuLongMoiXaGo = 2;
        public static double CaoBanMaXaGo(TietDienKc xaGo) => xaGo.H - 30;
        /// <summary>Chiều cao bản bích đỉnh nóc: hết chiều cao đứng của kèo nóc, tròn 5.</summary>
        public static double CaoBich(ThepNocGio t, double cosAlpha) => Math.Ceiling(t.H / cosAlpha / 5) * 5;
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

    /// <summary>Kết cấu thép của một nóc gió: khung chữ I ở từng khung ngang, xà gồ chạy dọc, bản thép và bu lông mỗi khung.</summary>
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
        /// <summary>Giằng chéo dọc nhà trong mặt phẳng hai hàng trụ.</summary>
        public List<ThanhKhongGian> Giang { get; set; } = new();
        /// <summary>Số khoang có giằng chéo (mỗi khoang 2 thanh mỗi hàng trụ).</summary>
        public int SoKhoangGiang => Giang.Count / 4;
        public double Dai => ViTri.X1 - ViTri.X0;
        /// <summary>Khung BTCT: bu lông chân trụ xuyên suốt dầm mái (thay bu lông hoá chất).</summary>
        public bool BuLongXuyenDam { get; set; }

        /// <summary>Hoành độ các khung ngang nằm trong đoạn có nóc gió.</summary>
        public static List<double> KhungDo(CuaTroiDinhVi c, IEnumerable<KhungNgangKc> khung) =>
            khung.Select(k => k.X).Where(x => x > c.X0 - 1000 && x < c.X1 + 1000).GroupBy(Math.Round).Select(g => g.First()).OrderBy(x => x).ToList();

        private static TietDienKc ThepKhung(ThepNocGio thep)
        {
            var t = TietDienKc.ChuI(thep.H, thep.B, thep.Tw, thep.Tf);
            t.Ten = thep.Ten; t.A = thep.A; t.Ix = thep.Ix; t.Iy = thep.Iy;
            t.NguonGoc = "thép hình cán nóng";
            return t;
        }

        public static NocGioKc Dung(CuaTroiDinhVi c, MoHinhMai mai, MoHinhKetCau kc, string capBenLienKet)
        {
            var khung = ThepKhung(c.Thep);
            var xg = TietDienKc.ThepHinhMong(DangTietDien.C, HinhNocGio.CaoXaGoDo, c.CanhXaGo, 20, c.DayXaGo);
            xg.NguonGoc = "theo bản vẽ mẫu";
            var n = new NocGioKc { ViTri = c, X = KhungDo(c, kc.KhungNgang), Khung = khung, XaGoDo = xg, XaGoMai = kc.XaGoMai, Thanh = HinhNocGio.TrucThanh(c, mai) };
            int soXgMai = n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoMai), soXgDo = n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoDo);
            bool thep = kc.VatLieuKhung == VatLieuKc.Thep;
            n.BanThep.Add(new("Bản đế trụ", HinhNocGio.DayBanDe, LienKetNocGio.RongBanDe, HinhNocGio.DaiBanDe, 2));
            n.BuLongXuyenDam = !thep && n.X.Zip(n.X.Skip(1), (a, b) => b - a).DefaultIfEmpty(0).Max() > LienKetNocGio.BuocKhungBuLongXuyen;
            if (n.BuLongXuyenDam)
                n.BanThep.Add(new("Bản đệm đáy dầm mái", LienKetNocGio.DayDemDayDam, LienKetNocGio.RongBanDe, HinhNocGio.DaiBanDe, 2));
            if (thep)
                n.BanThep.Add(new("Sườn kèo dưới trụ", LienKetNocGio.DaySuonKeo, Math.Floor((kc.Keo.B - kc.Keo.Tw) / 2 / 5) * 5, Math.Floor(kc.Keo.H - 2 * kc.Keo.Tf), 4));
            n.BanThep.Add(new("Sườn kèo nóc tại trụ", LienKetNocGio.DaySuonKeoNoc, (khung.B - khung.Tw) / 2, khung.H - 2 * khung.Tf - 1, 8));
            if (c.Thep.LaNang) n.BanThep.Add(new("Sườn chéo góc trụ", LienKetNocGio.DaySuonKeoNoc, (khung.B - khung.Tw) / 2, Math.Round(Math.Sqrt(2) * (khung.H - 2 * khung.Tf)), 4));
            n.BanThep.Add(new("Bản bích đỉnh kèo", LienKetNocGio.DayBich, LienKetNocGio.RongBich, LienKetNocGio.CaoBich(c.Thep, mai.CosAlpha), 2));
            n.BanThep.Add(new("Bản đỡ xà gồ C", LienKetNocGio.DayBanDo(c), LienKetNocGio.RongBanDo, LienKetNocGio.DaiBanDo, soXgDo));
            n.BanThep.Add(new("Bản mã xà gồ mái", LienKetNocGio.DayBanMaXaGo, LienKetNocGio.RongBanMaXaGo, LienKetNocGio.CaoBanMaXaGo(kc.XaGoMai), soXgMai));
            n.DungGiang();
            const double d = LienKetNocGio.DBuLong;
            double dx = LienKetNocGio.DBuLongXaGo(c.Thep);
            n.BuLong.Add(thep
                ? new("Chân trụ – kèo", d, BuLongKc.ChieuDai(LienKetNocGio.KepChanTru(kc.Keo), d), capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}")
                : n.BuLongXuyenDam
                ? new("Chân trụ – dầm mái BTCT (bu lông xuyên dầm)", d, Math.Ceiling((kc.Keo.H + HinhNocGio.DayBanDe + LienKetNocGio.DayDemDayDam + 60) / 10) * 10, capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}, ống chờ đặt sẵn, bản đệm đáy dầm")
                : new("Chân trụ – dầm mái BTCT (bu lông hoá chất)", d, 190, capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}, cắm sâu 125"));
            n.BuLong.Add(new("Đỉnh kèo nóc", d, BuLongKc.ChieuDai(2 * LienKetNocGio.DayBich, d), capBenLienKet, LienKetNocGio.BuLongDinh, $"{LienKetNocGio.BuLongDinh}/khung"));
            n.BuLong.Add(new("Xà gồ nóc gió", dx, dx > 12 || c.CanhXaGo > 50 ? 40 : 35, BuLongKc.CapBenXaGo, LienKetNocGio.BuLongMoiXaGo * (soXgDo + soXgMai), $"{soXgDo + soXgMai} xà gồ × {LienKetNocGio.BuLongMoiXaGo}"));
            return n;
        }

        /// <summary>Khoang có giằng: khoang đầu, khoang cuối và thêm khoang giữa chia đều để hai khoang giằng cách nhau không quá 48 m. Bỏ khoang hẹp ở khe nhiệt.</summary>
        public static List<int> KhoangGiang(IReadOnlyList<double> x)
        {
            var k = Enumerable.Range(0, Math.Max(0, x.Count - 1)).Where(i => x[i + 1] - x[i] > 2000).ToList();
            if (k.Count == 0) return k;
            for (int doan = 1; ; doan++)
            {
                var kq = Enumerable.Range(0, doan + 1).Select(i => k[(int)Math.Round((double)i * (k.Count - 1) / doan)]).Distinct().ToList();
                if (doan >= k.Count - 1 || kq.Skip(1).Zip(kq, (sau, truoc) => x[sau] - x[truoc + 1]).All(d => d <= LienKetNocGio.NhipGiangToiDa)) return kq;
            }
        }

        private void DungGiang()
        {
            var td = TietDienKc.Tron(LienKetNocGio.DGiang);
            foreach (int k in KhoangGiang(X))
                foreach (var t in Thanh.Where(t => t.Phan == PhanNocGio.Tru).OrderBy(t => t.Ben))
                {
                    double y = (t.Cuoi.Y - t.Dau.Y) / t.Dai, z = (t.Cuoi.Z - t.Dau.Z) / t.Dai;
                    // Hai thanh lệch hai bên tim bụng để không chạm nhau ở chỗ giao
                    (double Y, double Z) P(double s, double lech) => (t.Dau.Y + y * s + t.HuongCao.Y * lech, t.Dau.Z + z * s + t.HuongCao.Z * lech);
                    foreach (int chieu in new[] { 1, -1 })
                    {
                        var a = P(chieu > 0 ? LienKetNocGio.GiangCachMep : t.Dai - LienKetNocGio.GiangCachMep, chieu * LienKetNocGio.GiangLech);
                        var b = P(chieu > 0 ? t.Dai - LienKetNocGio.GiangCachMep : LienKetNocGio.GiangCachMep, chieu * LienKetNocGio.GiangLech);
                        Giang.Add(new ThanhKhongGian { Ma = "GNG", Loai = "GIẰNG NÓC GIÓ", X0 = X[k], Y0 = a.Y, Z0 = a.Z, X1 = X[k + 1], Y1 = b.Y, Z1 = b.Z, TietDien = td, Mat = "NOC-GIO" });
                    }
                }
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
            if (Giang.Count > 0)
            {
                yield return new DongThepHinh(nhom, "Giằng dọc nóc gió", Giang[0].TietDien.Ten, Giang.Count, Math.Round(Giang.Average(g => g.ChieuDai)), Giang[0].TietDien.KgM);
                var dem = new BanThepNocGio("", LienKetNocGio.DayDemGiang, LienKetNocGio.CanhDemGiang, LienKetNocGio.CanhDemGiang, 0);
                yield return new DongThepHinh(nhom, "Bản đệm giằng nóc gió", dem.QuyCach, 2 * Giang.Count, 1000, dem.Kg);
            }
            foreach (var b in BuLong) if (X.Count > 0) yield return new DongThepHinh(nhom, $"Bu lông {char.ToLowerInvariant(b.Ten[0])}{b.Ten.Substring(1)}", b.QuyCach, b.SoMotKhung * X.Count, b.Dai, BuLongKc.KgM(b.D));
        }
    }
}
