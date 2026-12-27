using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Hình nhìn đứng của chân cột thép (vữa, bản đế, sườn, bu lông neo, chốt chịu cắt), dùng chung cho bản vẽ kiến trúc và kết cấu.
    /// Gốc toạ độ: tim cột, mặt trên cổ móng; mm thật.</summary>
    public static class HinhChanCot
    {
        /// <summary>Lớp vữa không co ngót dưới bản đế, mm.</summary>
        public const double Vua = 50;

        public enum Phan { Vua, BanDe, Suon, BuLong, Khuat, Tim }

        public sealed record Net(Phan Phan, IReadOnlyList<(double U, double V)> Diem, bool Kin);

        /// <summary>Mặt trên bản đế so với mặt cổ móng, tức cao độ bắt đầu thân cột.</summary>
        public static double CaoBanDe(ChanCotKc cc) => Vua + cc.BanDeDay;

        /// <param name="theoB">true: nhìn thấy bề rộng cánh (phương ngang của hình là phương b); false: nhìn thấy chiều cao tiết diện h.</param>
        /// <param name="gon">Hình tỷ lệ nhỏ: thân bu lông vẽ một nét, gộp hai đai ốc.</param>
        public static List<Net> Ve(ChanCotKc cc, TietDienKc td, bool theoB, bool gon)
        {
            var kq = new List<Net>();
            void Hcn(Phan p, double u0, double v0, double u1, double v1) => kq.Add(new Net(p, new[] { (u0, v0), (u1, v0), (u1, v1), (u0, v1) }, true));
            void Gap(Phan p, bool kin, params (double, double)[] d) => kq.Add(new Net(p, d, kin));
            double w = (theoB ? cc.BanDeB : cc.BanDeH) / 2, z = CaoBanDe(cc), hs = cc.SuonCao;
            Hcn(Phan.Vua, -w, 0, w, Vua);
            Hcn(Phan.BanDe, -w, Vua, w, z);
            if (cc.CoSuonDe)
            {
                if (theoB) foreach (var b in cc.SuonNgang) Hcn(Phan.Suon, b - cc.SuonDay / 2, z, b + cc.SuonDay / 2, z + hs);
                else
                {
                    foreach (int s in new[] { -1, 1 })
                        Gap(Phan.Suon, false, (s * td.H / 2, z + hs), (s * (td.H / 2 + 20), z + hs), (s * w, z + Math.Min(60, hs)), (s * w, z));
                    foreach (var h in cc.SuonBungTai(td.H - 2 * td.Tf)) Hcn(Phan.Suon, h - cc.SuonDay / 2, z, h + cc.SuonDay / 2, z + hs);
                }
            }
            if (cc.CoChot)
            {
                double r = (theoB ? cc.ChotRong : cc.ChotDay) / 2;
                Gap(Phan.Khuat, false, (-r, Vua), (-r, Vua - cc.ChotCao), (r, Vua - cc.ChotCao), (r, Vua));
            }
            double d = cc.DuongKinh;
            foreach (var u in cc.BuLongCot.Select(p => Math.Round(theoB ? p.B : p.H, 1)).Distinct().OrderBy(x => x))
            {
                double moc = (u < 0 ? -4 : 4) * d, dinh = z + 5 + 2.2 * d;
                if (gon)
                {
                    Gap(Phan.BuLong, false, (u, dinh), (u, -cc.ChieuDaiNeo), (u + moc, -cc.ChieuDaiNeo));
                    Hcn(Phan.BuLong, u - 0.95 * d, z, u + 0.95 * d, z + 5 + 1.6 * d);
                    continue;
                }
                int g = Math.Sign(moc); double r = d / 2, day = -cc.ChieuDaiNeo;
                Gap(Phan.BuLong, false, (u - g * r, z), (u - g * r, day - r), (u + moc, day - r), (u + moc, day + r), (u + g * r, day + r), (u + g * r, z));
                Hcn(Phan.BuLong, u - 1.4 * d, z, u + 1.4 * d, z + 5);
                foreach (int i in new[] { 0, 1 }) Hcn(Phan.BuLong, u - 0.95 * d, z + 5 + 0.8 * d * i, u + 0.95 * d, z + 5 + 0.8 * d * (i + 1));
                Gap(Phan.BuLong, false, (u - r, z + 5 + 1.6 * d), (u - r, dinh), (u + r, dinh), (u + r, z + 5 + 1.6 * d));
                Gap(Phan.Tim, false, (u, day - 60), (u, dinh + 40));
            }
            return kq;
        }
    }
}
