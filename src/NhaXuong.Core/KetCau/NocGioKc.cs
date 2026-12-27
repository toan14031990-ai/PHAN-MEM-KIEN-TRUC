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
        public static double DayBanDo(CuaTroiDinhVi c) => c.CaoXaGo > 200 ? 10 : c.CanhXaGo > 50 ? 8 : 6;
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
        /// <summary>Đầu nóc gió xa khung ngang quá trị số này thì thêm khung đầu, đứng trên dầm phụ gác giữa hai kèo.</summary>
        public const double ThoXaGoToiDa = 600;
        /// <summary>Tim khung đầu lùi vào trong tôn bịt đầu.</summary>
        public const double LuiKhungDau = 150;
        /// <summary>Đầu dầm phụ: bản mã hàn vào bụng kèo, 2 bu lông mỗi đầu (khung BTCT: bản áp má dầm, 4 bu lông hoá chất).</summary>
        public const double DayBanMaDam = 8, RongBanMaDam = 100, DaySuonDam = 8;
        public const int BuLongDauDam = 2, BuLongDauDamBt = 4;
        public const int BuLongChanTru = 4, BuLongDinh = 4, BuLongMoiXaGo = 2;
        public static double CaoBanMaXaGo(TietDienKc xaGo) => xaGo.H - 30;
        /// <summary>Chiều cao bản bích đỉnh nóc: hết chiều cao đứng của kèo nóc, tròn 5.</summary>
        public static double CaoBich(ThepNocGio t, double cosAlpha) => Math.Ceiling(t.H / cosAlpha / 5) * 5;
        public static double KepChanTru(TietDienKc keo) => HinhNocGio.DayBanDe + keo.Tf;
    }

    /// <summary>Chi tiết thuộc khung nào của nóc gió: mọi khung, khung đứng trên kèo chính, khung đầu đứng trên dầm phụ.</summary>
    public enum KhungNocGio { MoiKhung, TrenKeo, KhungDau }

    public sealed record BanThepNocGio(string Ten, double Day, double Rong, double Dai, int SoMotKhung, KhungNocGio Khung = KhungNocGio.MoiKhung)
    {
        public string QuyCach => $"PL{Day:0}x{Rong:0}x{Dai:0}";
        public double Kg => Day * Rong * Dai * 7.85e-6;
    }

    public sealed record BuLongNocGio(string Ten, double D, double Dai, string CapBen, int SoMotKhung, string DienGiai, KhungNocGio Khung = KhungNocGio.MoiKhung)
    {
        public string QuyCach => $"M{D:0}x{Dai:0}";
    }

    /// <summary>Kết cấu thép của một nóc gió: khung chữ I ở từng khung ngang, xà gồ chạy dọc, bản thép và bu lông mỗi khung.</summary>
    public sealed class NocGioKc
    {
        public CuaTroiDinhVi ViTri { get; set; } = new();
        /// <summary>Hoành độ mọi khung nóc gió, gồm khung đầu đứng trên dầm phụ.</summary>
        public List<double> X { get; set; } = new();
        /// <summary>Khung đầu không trùng kèo chính: đứng trên hai dầm phụ gác giữa hai kèo liền nhau.</summary>
        public List<double> XDau { get; set; } = new();
        /// <summary>Dầm phụ dưới chân trụ khung đầu, mặt trên ngang mặt trên kèo, bụng vuông góc mái (mỗi khung đầu 2 dầm).</summary>
        public List<ThanhKhongGian> DamPhu { get; set; } = new();
        public int SoKhung(KhungNocGio k) => k switch { KhungNocGio.KhungDau => XDau.Count, KhungNocGio.TrenKeo => X.Count - XDau.Count, _ => X.Count };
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
            khung.Select(k => k.X).Where(c.CoKhung).GroupBy(Math.Round).Select(g => g.First()).OrderBy(x => x).ToList();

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
            var xg = TietDienKc.ThepHinhMong(DangTietDien.C, c.CaoXaGo, c.CanhXaGo, 20, c.DayXaGo);
            xg.NguonGoc = c.CaoXaGo == HinhNocGio.CaoXaGoDo ? "theo bản vẽ mẫu" : "chọn theo bản tính";
            var n = new NocGioKc { ViTri = c, X = KhungDo(c, kc.KhungNgang), Khung = khung, XaGoDo = xg, XaGoMai = kc.XaGoMai, Thanh = HinhNocGio.TrucThanh(c, mai) };
            n.DungKhungDau(kc);
            int soXgMai = n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoMai), soXgDo = n.Thanh.Count(t => t.Phan == PhanNocGio.XaGoDo);
            bool thep = kc.VatLieuKhung == VatLieuKc.Thep;
            n.BanThep.Add(new("Bản đế trụ", HinhNocGio.DayBanDe, LienKetNocGio.RongBanDe, HinhNocGio.DaiBanDe, 2));
            n.BuLongXuyenDam = !thep && (c.BuLongXuyenDam || n.X.Zip(n.X.Skip(1), (a, b) => b - a).DefaultIfEmpty(0).Max() > LienKetNocGio.BuocKhungBuLongXuyen);
            if (n.BuLongXuyenDam)
                n.BanThep.Add(new("Bản đệm đáy dầm mái", LienKetNocGio.DayDemDayDam, LienKetNocGio.RongBanDe, HinhNocGio.DaiBanDe, 2, KhungNocGio.TrenKeo));
            if (thep)
                n.BanThep.Add(new("Sườn kèo dưới trụ", LienKetNocGio.DaySuonKeo, Math.Floor((kc.Keo.B - kc.Keo.Tw) / 2 / 5) * 5, Math.Floor(kc.Keo.H - 2 * kc.Keo.Tf), 4, KhungNocGio.TrenKeo));
            n.BanThep.Add(new("Sườn kèo nóc tại trụ", LienKetNocGio.DaySuonKeoNoc, (khung.B - khung.Tw) / 2, khung.H - 2 * khung.Tf - 1, 8));
            if (c.Thep.LaNang) n.BanThep.Add(new("Sườn chéo góc trụ", LienKetNocGio.DaySuonKeoNoc, (khung.B - khung.Tw) / 2, Math.Round(Math.Sqrt(2) * (khung.H - 2 * khung.Tf)), 4));
            n.BanThep.Add(new("Bản bích đỉnh kèo", LienKetNocGio.DayBich, LienKetNocGio.RongBich, LienKetNocGio.CaoBich(c.Thep, mai.CosAlpha), 2));
            n.BanThep.Add(new("Bản đỡ xà gồ C", LienKetNocGio.DayBanDo(c), LienKetNocGio.RongBanDo, LienKetNocGio.DaiBanDo, soXgDo));
            n.BanThep.Add(new("Bản mã xà gồ mái", LienKetNocGio.DayBanMaXaGo, LienKetNocGio.RongBanMaXaGo, LienKetNocGio.CaoBanMaXaGo(kc.XaGoMai), soXgMai));
            n.DungGiang();
            const double d = LienKetNocGio.DBuLong;
            double dx = LienKetNocGio.DBuLongXaGo(c.Thep);
            n.BuLong.Add(thep
                ? new("Chân trụ – kèo", d, BuLongKc.ChieuDai(LienKetNocGio.KepChanTru(kc.Keo), d), capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}", KhungNocGio.TrenKeo)
                : n.BuLongXuyenDam
                ? new("Chân trụ – dầm mái BTCT (bu lông xuyên dầm)", d, Math.Ceiling((kc.Keo.H + HinhNocGio.DayBanDe + LienKetNocGio.DayDemDayDam + 60) / 10) * 10, capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}, ống chờ đặt sẵn, bản đệm đáy dầm", KhungNocGio.TrenKeo)
                : new("Chân trụ – dầm mái BTCT (bu lông hoá chất)", d, 190, capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}, cắm sâu 125", KhungNocGio.TrenKeo));
            n.BuLong.Add(new("Đỉnh kèo nóc", d, BuLongKc.ChieuDai(2 * LienKetNocGio.DayBich, d), capBenLienKet, LienKetNocGio.BuLongDinh, $"{LienKetNocGio.BuLongDinh}/khung"));
            n.BuLong.Add(new("Xà gồ nóc gió", dx, dx > 12 || c.CanhXaGo > 50 ? 40 : 35, BuLongKc.CapBenXaGo, LienKetNocGio.BuLongMoiXaGo * (soXgDo + soXgMai), $"{soXgDo + soXgMai} xà gồ × {LienKetNocGio.BuLongMoiXaGo}"));
            if (n.XDau.Count > 0)
            {
                var t = n.DamPhu[0].TietDien; const KhungNocGio kd = KhungNocGio.KhungDau;
                double bs = Math.Floor((t.B - t.Tw) / 2), hs = Math.Floor(t.H - 2 * t.Tf) - 1, hm = Math.Floor((t.H - 2 * t.Tf - 10) / 10) * 10;
                n.BanThep.Add(new("Sườn dầm phụ dưới trụ", LienKetNocGio.DaySuonDam, bs, hs, 4, kd));
                n.BanThep.Add(thep
                    ? new("Bản mã đầu dầm phụ", LienKetNocGio.DayBanMaDam, LienKetNocGio.RongBanMaDam, hm, 4, kd)
                    : new("Bản đầu dầm phụ áp má dầm mái", HinhNocGio.DayBanDe, t.B + 100, t.H + 20, 4, kd));
                n.BuLong.Add(new("Chân trụ – dầm phụ", d, BuLongKc.ChieuDai(HinhNocGio.DayBanDe + t.Tf, d), capBenLienKet, 2 * LienKetNocGio.BuLongChanTru, $"2 trụ × {LienKetNocGio.BuLongChanTru}", kd));
                n.BuLong.Add(thep
                    ? new("Đầu dầm phụ – kèo", d, BuLongKc.ChieuDai(LienKetNocGio.DayBanMaDam + t.Tw, d), capBenLienKet, 4 * LienKetNocGio.BuLongDauDam, $"2 dầm × 2 đầu × {LienKetNocGio.BuLongDauDam}", kd)
                    : new("Đầu dầm phụ – dầm mái BTCT (bu lông hoá chất)", d, 190, capBenLienKet, 4 * LienKetNocGio.BuLongDauDamBt, $"2 dầm × 2 đầu × {LienKetNocGio.BuLongDauDamBt}, cắm sâu 125", kd));
            }
            return n;
        }

        /// <summary>Đầu nóc gió nằm giữa hai kèo: thêm khung đầu và hai dầm phụ đỡ chân trụ.</summary>
        private void DungKhungDau(MoHinhKetCau kc)
        {
            var keo = kc.KhungNgang.Select(k => k.X).GroupBy(Math.Round).Select(g => g.First()).OrderBy(x => x).ToList();
            var td = CoDamPhu.FirstOrDefault(t => t.Ten == ViTri.DamPhu) ?? CoDamPhu[ViTri.Thep.LaNang || keo.Zip(keo.Skip(1), (p, q) => q - p).DefaultIfEmpty().Max() > 7500 ? 1 : 0];
            foreach (int dau in new[] { 1, -1 })
            {
                double mep = dau > 0 ? ViTri.X0 : ViTri.X1;
                if (X.Count > 0 && Math.Abs((dau > 0 ? X[0] : X[X.Count - 1]) - mep) <= LienKetNocGio.ThoXaGoToiDa) continue;
                double x = mep + dau * LienKetNocGio.LuiKhungDau;
                if (!keo.Any(k => k < x) || !keo.Any(k => k > x)) continue;
                double a = keo.Last(k => k < x), b = keo.First(k => k > x);
                XDau.Add(x);
                foreach (var t in Thanh.Where(t => t.Phan == PhanNocGio.Tru).OrderBy(t => t.Ben))
                {
                    // Từ chân trụ lùi theo trục trụ: hết bản đế rồi nửa chiều cao dầm
                    double lui = HinhNocGio.DayBanDe + td.H / 2, y = t.Dau.Y - (t.Cuoi.Y - t.Dau.Y) / t.Dai * lui, z = t.Dau.Z - (t.Cuoi.Z - t.Dau.Z) / t.Dai * lui;
                    DamPhu.Add(new ThanhKhongGian { Ma = "DPN", Loai = "DẦM PHỤ NÓC GIÓ", X0 = a, Y0 = y, Z0 = z, X1 = b, Y1 = y, Z1 = z, TietDien = td, Mat = "NOC-GIO" });
                }
            }
            X = X.Concat(XDau).OrderBy(x => x).ToList(); XDau.Sort();
        }

        /// <summary>Thép hình cán nóng làm dầm phụ đỡ khung đầu, từ nhỏ đến lớn: hai cỡ đầu chọn sẵn theo bước khung, các cỡ sau dùng khi bản tính đòi hỏi.</summary>
        public static IReadOnlyList<TietDienKc> CoDamPhu => new[]
        {
            CanNong("H150x150x7x10", 150, 150, 7, 10, 3965, 1.62e7, 5.63e6), CanNong("H200x200x8x12", 200, 200, 8, 12, 6353, 4.72e7, 1.6e7),
            CanNong("H250x250x9x14", 250, 250, 9, 14, 9143, 1.07e8, 3.65e7), CanNong("H300x300x10x15", 300, 300, 10, 15, 11840, 2.02e8, 6.75e7),
        };
        private static TietDienKc CanNong(string ten, double h, double b, double tw, double tf, double a, double ix, double iy)
        {
            var t = TietDienKc.ChuI(h, b, tw, tf);
            t.Ten = ten; t.A = a; t.Ix = ix; t.Iy = iy; t.NguonGoc = "thép hình cán nóng";
            return t;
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
            // Giằng ở khoang giữa hai kèo chính, để lực giằng xuống thẳng kèo; nhà quá ngắn mới dùng khoang có khung đầu
            var X = this.X.Except(XDau).ToList();
            if (X.Count < 2) X = this.X;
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
            foreach (var b in BanThep) if (SoKhung(b.Khung) > 0 && b.SoMotKhung > 0) yield return new DongThepHinh(nhom, b.Ten + " nóc gió", b.QuyCach, b.SoMotKhung * SoKhung(b.Khung), 1000, b.Kg);
            foreach (var (phan, ten, td) in new[] { (PhanNocGio.XaGoDo, "Xà gồ đỡ tôn nóc gió (ΣL)", XaGoDo), (PhanNocGio.XaGoMai, "Xà gồ mái nóc gió (ΣL)", XaGoMai) })
                yield return new DongThepHinh(nhom, ten, td.Ten, 1, Thanh.Count(x => x.Phan == phan) * Dai, td.KgM);
            foreach (var g in DamPhu.GroupBy(d => Math.Round(d.ChieuDai / 100) * 100))
                yield return new DongThepHinh(nhom, "Dầm phụ đỡ khung đầu nóc gió", DamPhu[0].TietDien.Ten, g.Count(), g.Key, DamPhu[0].TietDien.KgM);
            if (Giang.Count > 0)
            {
                yield return new DongThepHinh(nhom, "Giằng dọc nóc gió", Giang[0].TietDien.Ten, Giang.Count, Math.Round(Giang.Average(g => g.ChieuDai)), Giang[0].TietDien.KgM);
                var dem = new BanThepNocGio("", LienKetNocGio.DayDemGiang, LienKetNocGio.CanhDemGiang, LienKetNocGio.CanhDemGiang, 0);
                yield return new DongThepHinh(nhom, "Bản đệm giằng nóc gió", dem.QuyCach, 2 * Giang.Count, 1000, dem.Kg);
            }
            foreach (var b in BuLong) if (SoKhung(b.Khung) > 0) yield return new DongThepHinh(nhom, $"Bu lông {char.ToLowerInvariant(b.Ten[0])}{b.Ten.Substring(1)}", b.QuyCach, b.SoMotKhung * SoKhung(b.Khung), b.Dai, BuLongKc.KgM(b.D));
        }
    }
}
