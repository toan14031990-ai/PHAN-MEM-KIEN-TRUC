using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Thép một kiểu cầu thang BTCT (các đợt thang giống nhau gộp một kiểu). Bản thang làm việc một phương, kê lên dầm ở mép chiếu nghỉ và mép sàn;
    /// bản chiếu nghỉ kê lên dầm chiếu nghỉ và dầm biên buồng thang; dầm chiếu nghỉ kê lên hai tường, cột bên. Sơ đồ đều là dầm đơn giản.</summary>
    public sealed class ThepThangKc
    {
        /// <summary>Tải tính toán: hoàn thiện 1,2 kN/m² (hệ số 1,2); hoạt tải cầu thang 3 kN/m² (TCVN 2737:2023 vùng B4, hệ số 1,3); bậc xây gạch 18 kN/m³.</summary>
        public const double HoanThien = 1.2 * 1.2, HoatTai = 3.0 * 1.3, GammaGach = 18 * 1.2, GammaBt = 25 * 1.1;
        public const double BaoVeBan = 20, BaoVeDam = 25;

        public CauThangDinhVi Thang { get; private set; } = null!;
        /// <summary>Các đợt thang dùng chung kiểu này.</summary>
        public List<CauThangDinhVi> Dot { get; private set; } = new();
        /// <summary>Ký hiệu kiểu thang ghi trên tờ chi tiết và bảng thống kê.</summary>
        public string Kieu { get; internal set; } = "";
        public string Ten => string.Join(", ", Dot.GroupBy(d => d.Ma).Select(g => $"{g.Key} (tầng {string.Join("; ", g.OrderBy(d => d.TangChan).Select(d => $"{d.TangChan}→{d.TangDinh}"))})"));

        /// <summary>Nhịp tính toán bản thang (tim đến tim dầm, theo mặt bằng), bản chiếu nghỉ, dầm chiếu nghỉ, mm.</summary>
        public double NhipBan { get; private set; }
        public double NhipChieuNghi { get; private set; }
        public double NhipDam { get; private set; }
        public double DayChieuNghi { get; private set; }
        /// <summary>Tải tính toán (kN/m², dầm kN/m) và mô men (kNm trên 1 m bản, kNm cho dầm).</summary>
        public double QBan { get; private set; }
        public double QChieuNghi { get; private set; }
        public double QDam { get; private set; }
        public double MBan => QBan * NhipBan * NhipBan / 8e6;
        public double MChieuNghi => QChieuNghi * NhipChieuNghi * NhipChieuNghi / 8e6;
        public double MDam => QDam * NhipDam * NhipDam / 8e6;

        public (double Phi, double Buoc) ThepBan { get; private set; }
        /// <summary>Thép mũ hai đầu bản thang và lớp trên chiếu nghỉ.</summary>
        public (double Phi, double Buoc) ThepMu { get; private set; }
        public (double Phi, double Buoc) PhanBo { get; private set; }
        public (double Phi, double Buoc) ThepChieuNghi { get; private set; }
        public (int So, double Phi) DamDuoi { get; private set; }
        public (int So, double Phi) DamTren { get; private set; }
        public (double Phi, double Buoc) DamDai { get; private set; }
        /// <summary>Diện tích thép yêu cầu: bản thang, chiếu nghỉ (mm²/m), dầm (mm²).</summary>
        public (double Ban, double ChieuNghi, double Dam) AsYeuCau { get; private set; }
        /// <summary>false: chiều dày bản hoặc tiết diện dầm không đủ với thép nhiều nhất cho phép.</summary>
        public bool Dat { get; private set; } = true;

        /// <summary>Thép mũ vươn vào bản thang, theo mặt bằng.</summary>
        public double VuonMu => Math.Ceiling(NhipBan / 4 / 50) * 50;
        public double Doc => Thang.H / Thang.B;
        public double HeSoDoc => Math.Sqrt(1 + Doc * Doc);
        /// <summary>Vế dài nhất, quyết định thép của cả kiểu.</summary>
        public VeThangDinhVi Ve { get; private set; } = null!;

        private static bool TinhDuoc(CauThangDinhVi t) => t.VatLieu == VatLieuCauThang.Btct && t.DayBanThang > 0 && t.B > 0 && t.Ve.Count > 0 && t.Ve.All(v => !v.Xoan) && t.DamChieuNghi.H > 0;

        public static List<ThepThangKc> Lap(MoHinhKienTruc kt, QuyTacKetCau q)
        {
            string Khoa(CauThangDinhVi t) => string.Join("|", new[] { t.B, Math.Round(t.H, 1), t.DayBanThang, t.RongVe, t.DamChieuNghi.B, t.DamChieuNghi.H }.Select(v => v.ToString("0.#")))
                + "|" + string.Join(";", t.Ve.Select(v => $"{v.SoBac}/{v.ChieuDaiMatBang:0}")) + "|" + string.Join(";", t.ChieuNghi.Where(c => !c.LaChieuToi).Select(c => $"{c.S1 - c.S0:0}x{c.T1 - c.T0:0}"));
            return kt.CauThang.Where(TinhDuoc).GroupBy(Khoa).Select(g => Tinh(g.ToList(), q)).ToList();
        }

        private static ThepThangKc Tinh(List<CauThangDinhVi> dot, QuyTacKetCau q)
        {
            var t = dot[0]; var r = new ThepThangKc { Thang = t, Dot = dot };
            var (rb, rbt) = VatLieuBtct.LayBeTong(q.Thep.CapBeTong); var (rs, _) = VatLieuBtct.LayThep(q.CotThep.MacThepChu); var (rsDai, rsw) = VatLieuBtct.LayThep(q.CotThep.MacThepDai);
            double Rs(double phi) => phi < 10 ? rsDai : rs;
            r.Ve = t.Ve.OrderByDescending(v => v.ChieuDaiMatBang).First();
            var cn = t.ChieuNghi.Where(c => !c.LaChieuToi).ToList();
            r.DayChieuNghi = cn.Count > 0 && cn[0].Day > 0 ? cn[0].Day : t.DayBanThang;
            r.NhipBan = r.Ve.ChieuDaiMatBang + t.DamChieuNghi.B;
            r.NhipChieuNghi = cn.Count > 0 ? cn.Max(c => Math.Min(c.S1 - c.S0, c.T1 - c.T0)) : 0;
            r.NhipDam = Math.Max(cn.Select(c => c.T1 - c.T0).DefaultIfEmpty(0).Max(), 2 * t.RongVe + t.Gieng) + 200;

            // Bản thang, bản chiếu nghỉ: 1 m bề rộng
            r.QBan = t.DayBanThang / 1000 * GammaBt * r.HeSoDoc + t.H / 2000 * GammaGach + HoanThien + HoatTai;
            r.QChieuNghi = r.DayChieuNghi / 1000 * GammaBt + HoanThien + HoatTai;
            ((double, double) Luoi, double As) Ban(double m, double day)
            {
                double h0 = day - BaoVeBan - 6;
                var a = VatLieuBtct.ThepUon(m, 1000, h0, rb, Rs(10));
                var l = a == null ? null : VatLieuBtct.ChonLuoi(a.Value, new double[] { 10, 12, 14 }, new double[] { 200, 150, 120, 100 });
                if (l == null) { r.Dat = false; return ((14, 100), a ?? 0); }
                return (l.Value, a!.Value);
            }
            var ban = Ban(r.MBan, t.DayBanThang); var chieu = Ban(r.MChieuNghi, r.DayChieuNghi);
            r.ThepBan = ban.Luoi; r.ThepChieuNghi = chieu.Luoi;
            // Mũ: ngàm một phần ở gối, không ít hơn một phần ba thép nhịp; phân bố không ít hơn 10 % thép chịu lực
            r.ThepMu = VatLieuBtct.ChonLuoi(VatLieuBtct.DienTich(r.ThepBan.Phi) * 1000 / r.ThepBan.Buoc / 3, new double[] { 10 }, new double[] { 200, 150, 100 }) ?? (10, 100);
            r.PhanBo = VatLieuBtct.ChonLuoi(VatLieuBtct.DienTich(r.ThepBan.Phi) * 1000 / r.ThepBan.Buoc / 10, new double[] { 8 }, new double[] { 200, 150, 100 }) ?? (8, 100);

            // Dầm chiếu nghỉ: phản lực bản thang + nửa bản chiếu nghỉ + bản thân
            double b = t.DamChieuNghi.B, h = t.DamChieuNghi.H, h0d = h - BaoVeDam - 8 - 10;
            r.QDam = r.QBan * r.NhipBan / 2000 + r.QChieuNghi * r.NhipChieuNghi / 2000 + b * h / 1e6 * GammaBt;
            var ad = VatLieuBtct.ThepUon(r.MDam, b, h0d, rb, rs);
            var nd = ad == null ? null : VatLieuBtct.ChonThanh(ad.Value, new double[] { 14, 16, 18, 20, 22 }, 2, 3);
            if (nd == null) r.Dat = false;
            r.DamDuoi = nd ?? (3, 22); r.DamTren = (2, 14);
            r.AsYeuCau = (ban.As, chieu.As, ad ?? 0);
            // Đai hai nhánh Φ8: Q ≤ 0,5·Rbt·b·h0 + qsw·h0 (TCVN 5574:2018 mục 8.1.3.3), bước ≤ h0/2 và 300
            double Q = r.QDam * r.NhipDam / 2000, qb = 0.5 * rbt * b * h0d / 1000;
            var dai = new[] { (8.0, 150.0), (8.0, 100.0) }.Where(s => s.Item2 <= Math.Max(h0d / 2, 100) && Q <= qb + rsw * 2 * VatLieuBtct.DienTich(s.Item1) / s.Item2 * h0d / 1000).ToList();
            if (dai.Count == 0) r.Dat = false;
            r.DamDai = dai.Count > 0 ? dai[0] : (8, 100);
            return r;
        }

        /// <summary>Đoạn neo thép bản vào dầm: đến mép xa của dầm trừ lớp bảo vệ, bẻ móc 10Φ.</summary>
        private double Neo(double phi) => Thang.DamChieuNghi.B - BaoVeDam + 10 * phi;

        /// <summary>Thanh thép của một đợt thang, theo số hiệu ghi trên tờ chi tiết.</summary>
        public IEnumerable<(string So, double Phi, double Dai, int SoThanh, string Hinh)> Thanh()
        {
            int So(double rong, double buoc) => (int)Math.Floor((rong - 2 * BaoVeBan) / buoc) + 1;
            double c = RongTru(Thang.RongVe);
            int n1 = 0, n2 = 0, n3 = 0, n4 = 0; double daiVe = Ve.ChieuDaiMatBang * HeSoDoc;
            foreach (var v in Thang.Ve)
            {
                double l = v.ChieuDaiMatBang * HeSoDoc;
                n1 += So(Thang.RongVe, ThepBan.Buoc); n2 += (int)Math.Ceiling(l / PhanBo.Buoc) + 1;
                n3 += 2 * So(Thang.RongVe, ThepMu.Buoc); n4 += 2 * ((int)Math.Ceiling(VuonMu * HeSoDoc / PhanBo.Buoc) + 1);
            }
            yield return ("1", ThepBan.Phi, daiVe + 2 * Neo(ThepBan.Phi), n1, "chịu lực bản thang, neo vào dầm hai đầu");
            yield return ("2", PhanBo.Phi, c, n2, "phân bố bản thang");
            yield return ("3", ThepMu.Phi, VuonMu * HeSoDoc + Neo(ThepMu.Phi) + Thang.DayBanThang - 2 * BaoVeBan, n3, "mũ hai đầu bản thang");
            yield return ("4", PhanBo.Phi, c, n4, "phân bố giữ thép mũ");
            var cn = Thang.ChieuNghi.Where(x => !x.LaChieuToi).ToList();
            if (cn.Count > 0)
            {
                double ngan = Math.Min(cn[0].S1 - cn[0].S0, cn[0].T1 - cn[0].T0), dai = Math.Max(cn[0].S1 - cn[0].S0, cn[0].T1 - cn[0].T0);
                int k = cn.Count;
                yield return ("5", ThepChieuNghi.Phi, ngan + 20 * ThepChieuNghi.Phi, 2 * k * So(dai, ThepChieuNghi.Buoc), "chiếu nghỉ phương ngắn, hai lớp");
                yield return ("6", PhanBo.Phi, dai + 200, 2 * k * So(ngan, PhanBo.Buoc), "chiếu nghỉ phương dài, hai lớp");
            }
            int dam = SoDam; double ld = NhipDam + 200;
            yield return ("7", DamDuoi.Phi, ld + 20 * DamDuoi.Phi, dam * DamDuoi.So, "dầm thang, lớp dưới");
            yield return ("8", DamTren.Phi, ld + 20 * DamTren.Phi, dam * DamTren.So, "dầm thang, lớp trên");
            yield return ("9", DamDai.Phi, 2 * (Thang.DamChieuNghi.B + Thang.DamChieuNghi.H - 4 * BaoVeDam) + 2 * Math.Max(75, 10 * DamDai.Phi), dam * ((int)Math.Ceiling(NhipDam / DamDai.Buoc) + 1), "đai dầm thang");
        }

        /// <summary>Dầm ở mép mỗi chiếu nghỉ và mép sàn đến.</summary>
        public int SoDam => Thang.ChieuNghi.Count(c => !c.LaChieuToi) + 1;
        private static double RongTru(double rong) => rong - 2 * BaoVeBan;
    }
}
