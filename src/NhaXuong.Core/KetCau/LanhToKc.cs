using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Một kiểu lanh tô BTCT trên lỗ cửa tường xây: cùng bề dày tường và cùng nấc bề rộng cửa.</summary>
    public sealed class LanhToKc
    {
        /// <summary>Đoạn gối lên tường mỗi bên; lớp bảo vệ thép.</summary>
        public const double Goi = 250, BaoVe = 20;
        private static readonly double[] Nac = { 1000, 1300, 1600, 2000, 2500, 3000, 3600, 4200, 5000, 6000 };
        private static readonly double[] CaoLanhTo = { 100, 150, 200, 250, 300, 350, 400, 500 };

        public string Ma { get; private set; } = "";
        public double DayTuong { get; private set; }
        /// <summary>Bề rộng cửa lớn nhất của kiểu, dùng để tính thép.</summary>
        public double RongMax { get; private set; }
        public double Cao { get; private set; }
        public (int So, double Phi) Duoi { get; private set; }
        /// <summary>Tường mỏng: không có thép trên, đai thay bằng thanh ngang một nhánh.</summary>
        public (int So, double Phi) Tren { get; private set; }
        public (double Phi, double Buoc) Dai { get; private set; } = (6, 200);
        public bool Dat { get; private set; } = true;
        public double Tai { get; private set; }
        public double MoMen { get; private set; }
        public List<CuaDinhVi> Cua { get; private set; } = new();
        public bool HaiThanhMotHang => DayTuong < 150;
        public double BeTong => Cua.Sum(TheTich);
        public double KgThep => Thanh().Sum(t => 0.00617 * t.Phi * t.Phi * t.Dai / 1000 * t.SoThanh * t.SoCk);
        /// <summary>Cao độ mặt trên lanh tô của từng cửa.</summary>
        public Dictionary<CuaDinhVi, double> ZMat { get; } = new();
        /// <summary>Chiều cao khối xây còn lại phía trên từng cửa, lanh tô không cao hơn phần này.</summary>
        public Dictionary<CuaDinhVi, double> XayTren { get; } = new();
        /// <summary>Thể tích khối xây bị lanh tô chiếm chỗ (m³).</summary>
        public double ChiemXay(CuaDinhVi c) => TheTich(c) * Math.Min(1, XayTren[c] / Cao);
        public double TheTich(CuaDinhVi c) => (c.Rong + 2 * Goi) * Cao * DayTuong / 1e9;

        /// <summary>Thanh thép theo số hiệu trên tờ chi tiết, tách theo bề rộng cửa vì chiều dài thanh khác nhau.</summary>
        public IEnumerable<(double Rong, string So, double Phi, double Dai, int SoThanh, int SoCk, string Hinh)> Thanh()
        {
            foreach (var g in Cua.GroupBy(c => Math.Round(c.Rong)).OrderBy(g => g.Key))
            {
                double l = Math.Round((g.Key + 2 * Goi - 2 * BaoVe) / 10) * 10; int n = g.Count();
                double dai = Math.Round(((HaiThanhMotHang ? Cao - 2 * BaoVe : 2 * (Cao + DayTuong - 4 * BaoVe)) + 100) / 10) * 10;
                yield return (g.Key, "1", Duoi.Phi, l, Duoi.So, n, "lớp dưới, thẳng");
                yield return (g.Key, "2", Tren.Phi, l, Tren.So, n, "lớp trên, thẳng");
                yield return (g.Key, "3", Dai.Phi, dai, (int)Math.Ceiling(l / Dai.Buoc) + 1, n, HaiThanhMotHang ? "đai móc một nhánh" : "đai kín");
            }
        }

        private static double CaoTheoNhip(double l) => CaoLanhTo.FirstOrDefault(h => h >= l / 15);

        /// <summary>Cửa nằm trong tường xây và phía trên cửa còn khối xây: tường bao chỉ xây tới CaoXay, cửa cao tới sát đáy dầm sàn thì dầm đỡ luôn.</summary>
        private static bool CanLanhTo(CuaDinhVi c, Func<CuaDinhVi, double> tranXay)
        {
            if (c.Tuong == null || c.Tuong.VatLieu is not (VatLieuCat.GachDac or VatLieuCat.GachRong or VatLieuCat.Block) || c.Rong <= 0) return false;
            double dinhCua = c.CaoDoBau + c.Cao;
            return tranXay(c) - dinhCua >= 150;
        }

        public static List<LanhToKc> Lap(MoHinhKienTruc kt, MoHinhKetCau kc, QuyTacKetCau q)
        {
            // Phần tường xây phía trên cửa, tính từ mặt sàn của tầng có cửa: tới đỉnh phần xây hoặc đáy dầm sàn tầng trên, lấy số nhỏ hơn.
            var san = kc.SanVanPhong.Count > 0 ? kc.SanVanPhong : kc.SanXuong;
            double Z(int tang) => san.Where(s => s.Tang == tang).Select(s => s.Z).DefaultIfEmpty(0).First();
            double TranXay(CuaDinhVi c)
            {
                var w = c.Tuong!; double day = double.MaxValue;
                double hd = kc.SanVanPhong.Count > 0 && kc.DamVanPhong.Count > 0 ? kc.DamVanPhong[0].TietDien.H : kc.DamPhuSan.H;
                double xay = w.CaoXay - (Z(c.Tang) - Z(w.TangTu));
                if (san.Any(s => s.Tang == c.Tang + 1) && (kc.SanVanPhong.Count == 0 || w.Loai != LoaiTuong.BaoChe)) day = Z(c.Tang + 1) - Z(c.Tang) - hd;
                return Math.Min(xay, day);
            }
            var (rb, _) = VatLieuBtct.LayBeTong(q.Thep.CapBeTong); var (rs, _) = VatLieuBtct.LayThep(q.CotThep.MacThepChu);
            var ds = kt.Cua.Where(c => CanLanhTo(c, TranXay)).GroupBy(c =>
                {
                    // Khối xây trên cửa thấp hơn lanh tô thường dùng: tách kiểu riêng, thấp hơn
                    double con = TranXay(c) - c.CaoDoBau - c.Cao;
                    return (Day: Math.Round(c.Tuong!.Day), Nac: Nac.FirstOrDefault(n => c.Rong <= n + 1), Thap: con < CaoTheoNhip(c.Rong + Goi) ? Math.Floor(con / 50 + 0.02) * 50 : 0);
                })
                .Select(g => Tinh(g.Key.Day, g.ToList(), c => TranXay(c) - c.CaoDoBau - c.Cao, rb, rs)).OrderBy(l => l.DayTuong).ThenBy(l => l.RongMax).ToList();
            for (int i = 0; i < ds.Count; i++)
            {
                ds[i].Ma = $"LT-{i + 1:00}";
                foreach (var c in ds[i].Cua) ds[i].ZMat[c] = Z(c.Tang) + c.CaoDoBau + c.Cao + ds[i].Cao;
            }
            return ds;
        }

        private static LanhToKc Tinh(double day, List<CuaDinhVi> cua, Func<CuaDinhVi, double> xayTren, double rb, double rs)
        {
            var r = new LanhToKc { DayTuong = day, Cua = cua, RongMax = cua.Max(c => c.Rong), Dat = false };
            foreach (var c in cua) r.XayTren[c] = xayTren(c);
            double l = r.RongMax + Goi, tran = r.XayTren.Values.Min() + 1;
            // Ưu tiên cao từ 1/15 nhịp; vướng đỉnh tường thì cho tới 1/20 nhịp; vẫn không đủ thì theo nhịp, tường phải xây cao thêm
            foreach (double h in CaoLanhTo.Where(h => h >= l / 15 && h <= tran).Concat(CaoLanhTo.Where(h => h >= l / 20 && h < l / 15 && h <= tran).Reverse()).Concat(CaoLanhTo.Where(h => h >= l / 15 && h > tran)))
            {
                // Khối xây phía trên cao bằng nửa nhịp (hệ số 1,2) + bản thân (1,1), dầm đơn giản
                r.Cao = h; r.Tai = 18 * 1.2 * day / 1000 * l / 2000 + 25 * 1.1 * day * h / 1e6; r.MoMen = r.Tai * l * l / 8e6;
                double h0 = h - BaoVe - 6 - 6;
                var a = VatLieuBtct.ThepUon(r.MoMen, day, h0, rb, rs);
                var n = a == null ? null : r.HaiThanhMotHang ? VatLieuBtct.ChonThanh(a.Value, new double[] { 10, 12, 14, 16 }, 1, 1) : VatLieuBtct.ChonThanh(a.Value, new double[] { 10, 12, 14, 16, 18 }, 2, 3);
                if (n == null) continue;
                r.Duoi = n.Value; r.Tren = (r.HaiThanhMotHang ? 1 : 2, 10); r.Dat = true;
                break;
            }
            if (!r.Dat) { r.Duoi = (r.HaiThanhMotHang ? 1 : 3, 18); r.Tren = (r.HaiThanhMotHang ? 1 : 2, 10); }
            return r;
        }
    }
}
