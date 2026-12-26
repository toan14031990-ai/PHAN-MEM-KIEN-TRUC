using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Bảng "THỐNG KÊ TRẦN, ĐÈN": mỗi phòng, khu sản xuất, buồng thang một dòng, phòng giống nhau ở nhiều tầng gộp lại; cuối bảng là tổng diện tích từng loại trần, tổng số từng loại đèn.</summary>
    public sealed class BangThongKeTran
    {
        public const string TenBanVe = "THỐNG KÊ TRẦN, ĐÈN";
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;
        private readonly List<string[]> _dong;

        public BangThongKeTran(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null)
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang();
            _dong = Dong(m.KienTruc);
        }

        private static readonly CotBang[] Cot = { new(26, true), new(52), new(16, true), new(20, true), new(22, true), new(22, true), new(22, true), new(20, true), new(20, true), new(16, true), new(52, true) };
        private static readonly string[] TieuDe = { "TẦNG", "PHÒNG", "TRẦN", "CAO (mm)", "DIỆN TÍCH (m²)", "ĐÈN", "TIÊU CHUẨN TỐI THIỂU (lux)", "THIẾT KẾ (lux)", "TÍNH ĐƯỢC (lux)", "W/m²", "KHOẢNG CÁCH ĐÈN; CÁCH TƯỜNG (mm)" };
        private const double HHang = 7;

        public double RongBang => Cot.Sum(c => c.Rong);
        public int SoDong => _dong.Count;

        private static string So(double v, string d = "0") => v.ToString(d, CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>Các dòng phòng (dùng cho bản vẽ và kiểm thử).</summary>
        public static List<string[]> Dong(MoHinhKienTruc kt) => kt.Tran
            .Select(t => (t.Tang, O: new[] { t.Phong.Ten.ToUpperInvariant(), TranDinhVi.KyHieu(t.Loai), So(t.Cao), So(t.DienTich, "0.0"), t.Den.Count == 0 ? "–" : $"{t.Den.Count} {t.MauDen!.Ma}", So(t.LuxTieuChuan), So(t.LuxYeuCau), t.Den.Count == 0 ? "–" : So(t.LuxDat), t.Den.Count == 0 ? "–" : So(t.CongSuat / t.DienTich, "0.0"), KhoangCach(t) }))
            .Concat(kt.KhuDen.Select(k => (k.Tang, O: new[] { k.Ten, "–", So(k.CaoTreo), So(k.DienTich, "0.0"), $"{k.Den.Count} {k.MauDen!.Ma}", So(k.LuxTieuChuan), So(k.LuxYeuCau), So(k.LuxDat), So(k.CongSuat / k.DienTich, "0.0"),
                k.LaThang ? "ở chiếu nghỉ, chiếu tới" : $"{So(k.CachX)} × {So(k.CachY)}" })))
            .GroupBy(x => string.Join("|", x.O)).OrderBy(g => g.Min(x => x.Tang))
            .Select(g => new[] { string.Join(", ", g.GroupBy(x => x.Tang).OrderBy(x => x.Key).Select(x => x.Count() > 1 ? $"{x.Key} (×{x.Count()})" : $"{x.Key}")) }.Concat(g.First().O).ToArray()).ToList();

        /// <summary>Bước đèn theo hai phương nhà và khoảng cách từ tim đèn mép tới mặt tường.</summary>
        private static string KhoangCach(TranDinhVi t)
        {
            if (t.Den.Count == 0) return "–";
            (string Buoc, double Mep) Doc(Func<DenDinhVi, double> f, double goc)
            {
                // Hàng, cột phổ biến nhất; đèn dời tránh cột không tính vào bước.
                var ds = t.Den.GroupBy(d => Math.Round(f(d))).Where(g => g.Count() * 2 > t.Den.GroupBy(d => Math.Round(f(d))).Max(x => x.Count())).Select(g => g.Key).OrderBy(v => v).ToList();
                var b = ds.Zip(ds.Skip(1), (p, q) => q - p).GroupBy(v => Math.Round(v)).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
                return (ds.Count < 2 ? "–" : So(b), ds[0] - goc);
            }
            var x = Doc(d => d.X, t.X0); var y = Doc(d => d.Y, t.Y0);
            return $"{x.Buoc} × {y.Buoc}; {So(x.Mep)} / {So(y.Mep)}";
        }

        private List<string[]> Hang(int tu, int den)
        {
            var hang = new List<string[]> { TieuDe };
            hang.AddRange(_dong.Skip(tu).Take(den - tu));
            return hang;
        }

        /// <summary>Dòng tổng hợp cuối bảng.</summary>
        public static List<string> TongHop(MoHinhKienTruc kt)
        {
            var kq = kt.Tran.GroupBy(t => t.Loai).OrderBy(g => g.Key).Select(g => $"{TranDinhVi.KyHieu(g.Key)}: {MatBangTran.MoTa(g.Key)}; tổng {So(g.Sum(t => t.DienTich), "0.0")} m².").ToList();
            kq.AddRange(kt.CacDen().GroupBy(d => d.Mau.Ma).OrderBy(g => g.Key.Length).ThenBy(g => g.Key).Select(g => { var d = g.First().Mau; return $"{d.Ma}: {d.MoTa()}; tổng {g.Count()} bộ."; }));
            return kq;
        }

        private List<string> GhiChu()
        {
            var q = _m.QuyTacKienTruc.Tran;
            var ds = TongHop(_m.KienTruc);
            if (_m.KienTruc.CacDen().Any())
                ds.Add($"Mức tối thiểu theo {q.NguonDoRoi}. Số đèn N = E × S / (Φ × U × M), M = {So(q.HeSoSuyGiam, "0.##")}. {q.NguonHeSo}");
            if (_m.KienTruc.KhuDen.Any(k => k.LaThang)) ds.Add("Diện tích buồng thang tính theo số chiếu: mỗi chiếu nghỉ, chiếu tới lo nửa buồng thang. Cao đèn tính từ mặt sàn tầng tới đáy đèn thấp nhất.");
            double w = RongBang;
            return ds.SelectMany(d => ToGiay.NgatDong(d, w, _c.CoChu.GhiChu)).ToList();
        }

        private double CaoGhiChu => GhiChu().Count * _c.CoChu.GhiChu * BoCuc.DoDacChu.BuocDongBang + 4;

        public double CaoKhungNhin(int tu, int den) =>
            16 + new ToGiay(new ToBanVe { TyLe = 1 }, _c).DoCaoBang(Cot, Hang(tu, den), HHang) + (den >= SoDong ? CaoGhiChu : 0);

        public ToBanVe TaoKhungNhin(int tu, int den)
        {
            string ten = tu == 0 ? TenBanVe : TenBanVe + " (TIẾP THEO)";
            var to = new ToBanVe { Ten = ten, KhoGiay = _tc.KhoGiay, TyLe = 1, RongGiay = RongBang + 10, CaoGiay = 2000, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(0, 0) };
            var g = new ToGiay(to, _c);
            double x0 = 5, y = 1990, co = _c.Co(5.0);
            g.Chu(ten, x0 + RongBang / 2, y, co, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);
            double wt = BoCuc.DoDacChu.ChieuRong(ten, co, true), yg = y - 0.35 * co - 0.4;
            g.Duong("KT-CHU", x0 + RongBang / 2 - wt / 2, yg, x0 + RongBang / 2 + wt / 2, yg);
            to.ViTriTieuDe = new Diem(x0 + RongBang / 2, y + co);
            double cao = g.VeBang("", x0, y - 8, Cot, Hang(tu, den), true, HHang);
            if (den >= SoDong)
            {
                double yc = y - 8 - cao;
                foreach (var d in GhiChu()) { g.Chu(d, x0, yc, _c.CoChu.GhiChu, CanLe.TraiTren, vaiTro: VaiTroChu.Bang); yc -= _c.CoChu.GhiChu * BoCuc.DoDacChu.BuocDongBang; }
            }
            BoCuc.PhamViNoiDung.ThuGon(to);
            return to;
        }
    }
}
