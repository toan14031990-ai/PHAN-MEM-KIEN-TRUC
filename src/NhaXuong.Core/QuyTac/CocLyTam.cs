using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Cọc tròn bê tông ly tâm ứng suất trước PHC loại A (TCVN 7888:2014, bảng 1). Kích thước, cường độ, ứng suất hữu hiệu lấy từ bản văn
    /// đăng trên phanvu.vn và luatminhkhue.vn, chưa đối chiếu với bản in.
    /// </summary>
    public static class CocLyTam
    {
        public readonly struct Co
        {
            public Co(double d, double day, double doan) { D = d; Day = day; DoanDaiNhat = doan; }
            /// <summary>Đường kính ngoài, chiều dày thành, chiều dài lớn nhất một đoạn đúc, mm.</summary>
            public double D { get; }
            public double Day { get; }
            public double DoanDaiNhat { get; }
        }

        public static readonly IReadOnlyList<Co> CacCo = new[]
        {
            new Co(300, 60, 13000), new Co(350, 60, 15000), new Co(400, 65, 16000), new Co(500, 80, 20000), new Co(600, 90, 24000),
        };

        /// <summary>Cường độ nén mẫu trụ của bê tông cọc PHC và ứng suất hữu hiệu loại A, MPa.</summary>
        public const double SigmaCu = 80, SigmaCe = 4;
        /// <summary>
        /// Hệ số an toàn của cường độ nén (phụ lục B). Các nguồn đọc được ghi khác nhau cho cọc PHC (3,5 hoặc 4): lấy 4, thiên an toàn.
        /// </summary>
        public const double HeSoAnToan = 4;
        public const string DoiChieu = "Cọc ly tâm PHC loại A: kích thước và cách tính theo vật liệu (TCVN 7888:2014, phụ lục B) lấy theo bản đăng trên mạng; hệ số an toàn các nguồn ghi 3,5 hoặc 4, phần mềm lấy 4. CHƯA đối chiếu với bản in. Giả thiết mũi cọc bịt kín; nếu dùng mũi hở thì phải tính lại sức kháng mũi.";

        public static bool CoTrongBang(double d) => CacCo.Any(c => Math.Abs(c.D - d) < 0.5);
        /// <summary>Cỡ nhỏ nhất không nhỏ hơn d; lớn hơn mọi cỡ thì lấy cỡ lớn nhất.</summary>
        public static Co Chon(double d) => CacCo.Where(c => c.D >= d - 0.5).DefaultIfEmpty(CacCo[CacCo.Count - 1]).First();
        /// <summary>Diện tích bê tông thân cọc, mm².</summary>
        public static double DienTich(double d) { var c = Chon(d); return Math.PI / 4 * (c.D * c.D - Math.Pow(c.D - 2 * c.Day, 2)); }
        /// <summary>Sức chịu nén dài hạn theo vật liệu, kN: (σcu/a − σce/4)·A0.</summary>
        public static double SucChiuNen(double d) => (SigmaCu / HeSoAnToan - SigmaCe / 4) * DienTich(d) / 1000;
        /// <summary>Lực kéo làm mất ứng suất nén trước trong bê tông, kN: σce·A0.</summary>
        public static double SucChiuKeo(double d) => SigmaCe * DienTich(d) / 1000;
        /// <summary>
        /// Mô men uốn nứt (kNm) và khả năng bền cắt (kN) của cọc loại A theo bảng 1 TCVN 7888, đọc từ bản 2008 đăng trên thuvienphapluat.vn; chưa đối chiếu bản 2014.
        /// </summary>
        public static (double MNut, double Cat) Uon(double d) => Chon(d).D switch { 300 => (24.5, 99.1), 350 => (34.3, 118.7), 400 => (54.0, 148.1), 500 => (103.0, 228.6), _ => (166.8, 311.0) };
        /// <summary>Mô men quán tính, m⁴, và mô đun đàn hồi bê tông cọc, MPa.</summary>
        public static double QuanTinh(double d) { var c = Chon(d); return Math.PI / 64 * (Math.Pow(c.D / 1000, 4) - Math.Pow((c.D - 2 * c.Day) / 1000, 4)); }
        public const double E = 40000;
        /// <summary>Số đoạn cọc ghép thành chiều dài L (mm).</summary>
        public static int SoDoan(double d, double dai) => Math.Max(1, (int)Math.Ceiling(dai / Chon(d).DoanDaiNhat - 1e-9));
    }
}
