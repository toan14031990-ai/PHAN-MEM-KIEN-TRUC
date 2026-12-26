using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>
    /// Nhà văn phòng nhiều tầng: tường bao và vách buồng thang xây chèn từng tầng, đứng trên dầm sàn nên truyền vào khung
    /// (nhà xưởng thì tường xây đứng trên dầm móng). Vách ngăn phòng đã quy đổi ra tải đều trên sàn (nhieuTang.tinhTaiThem), không tính ở đây.
    /// Không trừ lỗ cửa, thiên về an toàn.
    /// </summary>
    internal static class TuongTrenDam
    {
        /// <summary>Một mảng tường đứng trên dầm sàn của tầng <see cref="Tang"/> (m): chạy dọc X tại Y0 = Y1, hoặc dọc Y tại X0 = X1; Q là kN/m tiêu chuẩn.</summary>
        internal sealed record Mang(int Tang, bool DocX, double X0, double Y0, double X1, double Y1, double Q, string Ten);

        internal const double LechTruc = 0.6;

        /// <summary>Trọng lượng 1 m² tường xây, kể cả trát (kN/m²).</summary>
        internal static double GTuong(LapTaiTrong l, TuongDinhVi t)
        {
            var c = l.Ch.TinhTai;
            double gam = c.TrongLuongRieng.TryGetValue(t.VatLieu.ToString(), out var v) ? v.GiaTri : 18;
            return gam * t.Day / 1000 + c.TrongLuongRieng["VuaTrat"].GiaTri * c.DayTratTuong.GiaTri;
        }

        internal static List<Mang> CacMang(LapTaiTrong l)
        {
            var kq = new List<Mang>();
            var ct = l.M.CongTrinh; var nt = ct.KhoiNha.NhieuTang; var kc = l.M.KetCau;
            if (!ct.LaNhaVanPhong || nt == null) return kq;
            foreach (var w in l.M.KienTruc.Tuong.Where(w => w.LaXay && (w.Loai == LoaiTuong.BaoChe || w.Ma.StartsWith("VT-", StringComparison.Ordinal))))
            {
                double g = GTuong(l, w);
                foreach (var (tang, z) in kc.SanXuong.Where(s => w.CoTang(s.Tang)))
                {
                    double hDam = kc.SanXuongDay + (w.Ngang ? kc.DamPhuSan.H : kc.DamChinhSan.H);
                    double cao = tang < nt.SoTang ? nt.CaoTang(tang) - hDam : ct.KhoiNha.CaoDoDinhCot - z;
                    if (cao > 0) Them(tang, cao);
                }
                // Tường tầng 1 đứng trên dầm móng, dầm móng gác lên móng: chỉ cộng vào phản lực chân cột.
                if (w.CoTang(1)) Them(1, nt.CaoTang(1) - kc.SanXuongDay - (w.Ngang ? kc.DamPhuSan.H : kc.DamChinhSan.H));

                void Them(int tang, double cao) => kq.Add(new Mang(tang, w.Ngang, Math.Min(w.Dau.X, w.Cuoi.X) / 1000, Math.Min(w.Dau.Y, w.Cuoi.Y) / 1000, Math.Max(w.Dau.X, w.Cuoi.X) / 1000, Math.Max(w.Dau.Y, w.Cuoi.Y) / 1000,
                        g * cao / 1000, $"{(w.Loai == LoaiTuong.BaoChe ? $"tường bao trục {w.Truc}" : "vách buồng thang")} dày {w.Day:0}, cao {cao / 1000:0.##} m"));
            }
            return kq;
        }

        /// <summary>Truyền tường lên một khung: tường dọc nhà thành lực tập trung ở cột cùng trục dọc, tường ngang trùng khung thành tải đều trên dầm chính,
        /// vách ngang giữa hai khung chia về hai trục dọc rồi về hai khung kề theo tỉ lệ khoảng cách.</summary>
        internal static void TruyenVaoKhung(KhungNoiBo k, List<Mang> mang, List<double> xKhung, string ma, Func<int, (double Z, string Ma)> dam)
        {
            foreach (var m in mang)
            {
                bool nen = m.Tang == 1;
                var (zt, maDam) = nen ? (0, "") : dam(m.Tang);
                if (m.DocX)
                {
                    double w = Math.Min(m.X1, k.K.XPhai) - Math.Max(m.X0, k.K.XTrai);
                    if (w > 0) LucCot(m.Y0, m.Q * w, $"{m.Ten}: {m.Q:0.##} kN/m × {w:0.##} m");
                }
                else if (Math.Abs(m.X0 - k.X) <= LechTruc)
                {
                    double y0 = Math.Max(m.Y0, k.Cot.First().Y), y1 = Math.Min(m.Y1, k.Cot.Last().Y);
                    if (nen)
                    {
                        // Dầm móng giữa các cột: mỗi cột nhận nửa nhịp hai bên.
                        var cot = k.Cot.OrderBy(c => c.Y).ToList();
                        for (int i = 0; i + 1 < cot.Count; i++)
                        {
                            double nhip = Math.Min(y1, cot[i + 1].Y) - Math.Max(y0, cot[i].Y);
                            if (nhip > 0) foreach (var c in new[] { cot[i], cot[i + 1] }) LucCot(c.Y, m.Q * nhip / 2, $"{m.Ten}: {m.Q:0.##} kN/m × {nhip / 2:0.##} m, qua dầm móng");
                        }
                    }
                    else if (y1 > y0) k.PhanBo(ma, maDam, HuongTai.Dung, y0, y1, m.Q, m.Ten);
                }
                else if (xKhung.All(x => Math.Abs(m.X0 - x) > LechTruc))
                {
                    double trai = xKhung.Where(x => x < m.X0).DefaultIfEmpty(double.NaN).Max(), phai = xKhung.Where(x => x > m.X0).DefaultIfEmpty(double.NaN).Min();
                    double p = m.Q * (m.Y1 - m.Y0) / 2;
                    double phan = Math.Abs(k.X - trai) < 1e-6 ? (phai - m.X0) / (phai - trai) : Math.Abs(k.X - phai) < 1e-6 ? (m.X0 - trai) / (phai - trai) : 0;
                    if (phan > 0) foreach (double y in new[] { m.Y0, m.Y1 }) LucCot(y, p * phan, $"{m.Ten}, qua dầm mép lỗ thang và dầm dọc: {p:0.#} × {phan:0.##} kN");
                }

                void LucCot(double y, double p, string dg)
                {
                    var c = k.Cot.OrderBy(o => Math.Abs(o.Y - y)).First();
                    k.TapTrung(ma, c.Ma, HuongTai.Dung, nen ? k.K.Tim(c.Ma)!.Z0 : zt, p, dg);
                }
            }
        }
    }
}
