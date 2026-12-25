using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Kết cấu thép của tường chắn mái: trụ thép hình đứng trên đầu kèo (tường dọc) và trên kèo hồi tại các cột hồi, xà gồ chữ C cùng loại xà gồ tường.
    /// Bản vẽ, thống kê, dự toán, mô hình 3D và bản tính bền cùng lấy số ở đây.</summary>
    public sealed class ChanMaiKc
    {
        /// <summary>Trụ ngắn hơn mức này thì bỏ: xà gồ bắt thẳng vào kèo.</summary>
        public const double TruToiThieu = 300;
        /// <summary>Sườn đứng hàn giữa cánh trụ và bản đế; sườn kèo dưới chân trụ.</summary>
        public const double DaySuon = 10;
        public const int BuLongMoiTru = 4, BuLongMoiXaGo = 2;

        public TuongChanMaiDinhVi ViTri { get; set; } = new();
        public TietDienKc Tru { get; set; } = new();
        public TietDienKc XaGo { get; set; } = new();
        public List<ThanhKhongGian> TruDs { get; set; } = new();
        /// <summary>Trụ nằm trên tường hồi (gió thổi dọc nhà) thì bụng trụ theo phương X.</summary>
        public static bool TruHoi(ThanhKhongGian t) => t.Mat == "HOI";
        public List<ThanhKhongGian> XaGoDs { get; set; } = new();
        public List<BanThepNocGio> BanThep { get; set; } = new();
        public List<BuLongNocGio> BuLong { get; set; } = new();
        /// <summary>Bước trụ lớn nhất, mm (bề rộng hứng gió của một trụ).</summary>
        public double Buoc { get; set; }
        public double CaoTru => TruDs.Count == 0 ? 0 : TruDs.Max(t => t.ChieuDai);
        /// <summary>Số hàng ty giằng Φ12 giữa hai trụ.</summary>
        public int HangTy => Buoc <= 6001 ? 1 : 2;
        /// <summary>Khối lượng thép (kg) trên 1 m tường dọc: xà gồ và trụ, để kể tĩnh tải.</summary>
        public double KgMotMet { get; set; }

        public static double BanDeDai(ThepTruChanMai t) => t.H + 2 * TuongChanMaiDinhVi.NhoBanDe;
        public static double BanDeRong(ThepTruChanMai t) => Math.Max(160, t.B + 20);

        public static ChanMaiKc Dung(TuongChanMaiDinhVi c, LuoiTruc luoi, IReadOnlyList<CotDinhVi> cot, MoHinhMai mai, MoHinhKetCau kc, double bc, string capBen)
        {
            var k = new ChanMaiKc { ViTri = c, Tru = c.Tru.TietDien(), XaGo = c.XaGoThep };
            double B = luoi.ChieuRong, L = luoi.ChieuDai, tim = c.TruTu + c.Tru.H / 2 - bc;
            var xk = kc.KhungNgang.Select(q => q.X).GroupBy(Math.Round).Select(g => g.First()).OrderBy(x => x).ToList();
            if (xk.Count == 0) return k;
            k.Buoc = xk.Skip(1).Zip(xk, (b, a) => b - a).DefaultIfEmpty(L).Max();
            void Them(double x, double y, string mat)
            {
                double z = mai.Zt(y) + c.Tru.DayBanDe;
                if (c.ZDinh - z >= TruToiThieu) k.TruDs.Add(new ThanhKhongGian { Ma = "TCM", Loai = "TRỤ TƯỜNG CHẮN MÁI", X0 = x, X1 = x, Y0 = y, Y1 = y, Z0 = z, Z1 = c.ZDinh - 20, TietDien = k.Tru, Mat = mat });
            }
            foreach (var x in xk)
                foreach (var y in new[] { tim, B - tim }) Them(x, y, "DOC");
            foreach (bool dau in new[] { true, false })
            {
                double x = dau ? xk[0] : xk[xk.Count - 1], goc = dau ? 0 : L;
                // Trụ hồi đứng trên kèo tại các cột hồi; chỗ cột hồi thưa hơn bước khung thì chia thêm để xà gồ không vượt nhịp.
                var moc = new List<double> { tim };
                moc.AddRange(cot.Where(q => (q.Loai is LoaiCot.Hoi or LoaiCot.Giua) && Math.Abs(q.X - goc) < 1000).Select(q => q.Y).GroupBy(Math.Round).Select(g => g.First()).Where(y => y > tim + 1000 && y < B - tim - 1000).OrderBy(y => y));
                moc.Add(B - tim);
                for (int i = 1; i < moc.Count; i++)
                {
                    int n = Math.Max(1, (int)Math.Ceiling((moc[i] - moc[i - 1]) / (k.Buoc + 1)));
                    for (int j = 1; j <= n; j++) if (i + 1 < moc.Count || j < n) Them(x, moc[i - 1] + (moc[i] - moc[i - 1]) * j / n, "HOI");
                }
            }
            // Xà gồ: tường dọc tiếp các hàng xà gồ tường; tường hồi chỉ ở phần cao hơn kèo (phần dưới đã có xà gồ tường).
            double lung = c.LungTam - bc + k.XaGo.H / 2, zTuong = kc.XaGoTuongDs.Where(h => h.DocNha).Select(h => h.Z).DefaultIfEmpty(mai.CaoDoDinhCot).Max();
            var hang = c.XaGo(zTuong);
            double x0 = -bc + c.LungTam, x1 = L + bc - c.LungTam, y0 = -bc + c.LungTam, y1 = B + bc - c.LungTam;
            foreach (var z in hang)
            {
                foreach (var y in new[] { lung, B - lung }) k.XaGoDs.Add(new ThanhKhongGian { Ma = "XGCM", Loai = "XÀ GỒ TƯỜNG CHẮN MÁI", X0 = x0, X1 = x1, Y0 = y, Y1 = y, Z0 = z, Z1 = z, TietDien = k.XaGo, Mat = "DOC" });
                bool Tren(double y) => mai.Zt(Math.Min(Math.Max(y, 0), B)) - kc.Keo.H / mai.CosAlpha - 100 <= z;
                double? a = null;
                for (double y = y0; ; y += 100)
                {
                    bool het = y >= y1, ok = !het && Tren(y);
                    if (ok) a ??= y;
                    else if (a is double s)
                    {
                        double e = Math.Min(y, y1);
                        if (e - s > 600)
                            foreach (var x in new[] { lung, L - lung }) k.XaGoDs.Add(new ThanhKhongGian { Ma = "XGCM", Loai = "XÀ GỒ TƯỜNG CHẮN MÁI", X0 = x, X1 = x, Y0 = s, Y1 = e, Z0 = z, Z1 = z, TietDien = k.XaGo, Mat = "HOI" });
                        a = null;
                    }
                    if (het) break;
                }
            }
            bool thep = kc.VatLieuKhung == VatLieuKc.Thep;
            var t = c.Tru;
            k.BanThep.Add(new("Bản đế trụ", t.DayBanDe, BanDeRong(t), BanDeDai(t), 1));
            k.BanThep.Add(new("Sườn chân trụ", DaySuon, TuongChanMaiDinhVi.NhoBanDe - 5, 150, 2));
            if (thep) k.BanThep.Add(new("Sườn kèo dưới trụ", DaySuon, Math.Floor((kc.Keo.B - kc.Keo.Tw) / 2 / 5) * 5, Math.Floor(kc.Keo.H - 2 * kc.Keo.Tf), 4));
            k.BanThep.Add(new("Bản mã xà gồ", 6, 120, Math.Round(c.TruTu - c.LungTam), hang.Count));
            k.BuLong.Add(thep
                ? new("Chân trụ – kèo", t.DBuLong, BuLongKc.ChieuDai(t.DayBanDe + kc.Keo.Tf, t.DBuLong), capBen, BuLongMoiTru, "2 mỗi phía cánh trụ")
                : new("Chân trụ – dầm mái BTCT (bu lông neo đặt sẵn)", t.DBuLong, 25 * t.DBuLong + 100, capBen, BuLongMoiTru, "2 mỗi phía cánh trụ, đặt khi đổ bê tông"));
            k.BuLong.Add(new("Xà gồ tường chắn", 12, 35, BuLongKc.CapBenXaGo, BuLongMoiXaGo * hang.Count, $"{hang.Count} hàng × {BuLongMoiXaGo}"));
            double truDoc = k.TruDs.Where(q => !TruHoi(q)).Sum(q => q.ChieuDai) / 1000 * k.Tru.KgM / Math.Max(1, 2 * L / 1000);
            k.KgMotMet = truDoc + hang.Count * k.XaGo.KgM;
            return k;
        }

        public IEnumerable<DongThepHinh> ThongKe()
        {
            const string nhom = "Tường chắn mái";
            foreach (var g in TruDs.GroupBy(t => Math.Round(t.ChieuDai)).OrderByDescending(g => g.Key))
                yield return new DongThepHinh(nhom, "Trụ tường chắn mái", Tru.Ten, g.Count(), g.Key, Tru.KgM);
            if (XaGoDs.Count > 0) yield return new DongThepHinh(nhom, "Xà gồ tường chắn mái (ΣL)", XaGo.Ten, 1, XaGoDs.Sum(x => x.ChieuDai), XaGo.KgM);
            if (XaGoDs.Count > 0 && Buoc > 0)
                yield return new DongThepHinh(nhom, "Ty giằng xà gồ chắn mái", "Φ12", (int)Math.Ceiling(XaGoDs.Sum(x => x.ChieuDai) / Buoc) * HangTy, TuongChanMaiDinhVi.BuocXaGo + 100, BuLongKc.KgM(12));
            if (TruDs.Count == 0) yield break;
            foreach (var b in BanThep) if (b.SoMotKhung > 0) yield return new DongThepHinh(nhom, b.Ten + " chắn mái", b.QuyCach, b.SoMotKhung * TruDs.Count, 1000, b.Kg);
            foreach (var b in BuLong) if (b.SoMotKhung > 0) yield return new DongThepHinh(nhom, $"Bu lông {char.ToLowerInvariant(b.Ten[0])}{b.Ten.Substring(1)}", b.QuyCach, b.SoMotKhung * TruDs.Count, b.Dai, BuLongKc.KgM(b.D));
        }
    }
}
