using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Thép hình H cán nóng (JIS G 3192, TCVN 7571-16) dùng làm cột: h × b × tw × tf, bán kính góc lượn R.
    /// A, Ix, Iy tính theo hình thật có kể góc lượn, khớp bảng nhà sản xuất trong 0,5 % (test ThepHinhHTests).</summary>
    public static class ThepHinhH
    {
        public static readonly IReadOnlyList<TietDienKc> Bang = new[]
        {
            (150, 150, 7, 10, 8), (194, 150, 6, 9, 8), (200, 200, 8, 12, 13), (244, 175, 7, 11, 13), (250, 250, 9, 14, 13), (294, 200, 8, 12, 13),
            (300, 300, 10, 15, 13), (340, 250, 9, 14, 13), (350, 350, 12, 19, 13), (390, 300, 10, 16, 13), (400, 400, 13, 21, 22), (414, 405, 18, 28, 22),
            (428, 407, 20, 35, 22), (440, 300, 11, 18, 13), (458, 417, 30, 50, 22), (488, 300, 11, 18, 13), (588, 300, 12, 20, 13), (700, 300, 13, 24, 18),
            (800, 300, 14, 26, 18), (900, 300, 16, 28, 18),
        }.Select(x => TietDienKc.HCanNong(x.Item1, x.Item2, x.Item3, x.Item4, x.Item5)).ToList();

        /// <summary>Khung thép có cột chọn thép hình H cán nóng.</summary>
        public static bool Dung(KhoiNha k) => k.LoaiKhung == LoaiKhung.ThepTienChe && k.KieuCotThep == KieuCotThep.HCanNong;

        /// <summary>Cỡ trong bảng gần h × b nhất (cỡ sơ bộ trước khi tính).</summary>
        public static TietDienKc GanNhat(double h, double b) => Chep(Bang.OrderBy(t => Math.Abs(t.H - h) + Math.Abs(t.B - b)).ThenBy(t => t.A).First());

        public static TietDienKc Chep(TietDienKc t) => TietDienKc.HCanNong(t.H, t.B, t.Tw, t.Tf, t.BanKinhLuon);
    }
}
