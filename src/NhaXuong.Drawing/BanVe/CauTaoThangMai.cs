using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Các thanh thép của thang lên mái, mm: mô hình 3D dựng theo đây và bảng khối lượng cân theo đây nên hai nơi luôn khớp nhau.
    /// Trục X dọc tường (gốc ở tim thang), Y từ mặt tường ra ngoài, Z từ chân thang.</summary>
    public sealed class CauTaoThangMai
    {
        public const double DocDay = 10, DocY0 = 350, DocY1 = 410, BanDoCao = 60, DuongKinhBac = 20, DaiDay = 5, DaiRong = 50, LongRong = 30, LongDay = 6, ZLong = 2500;
        private const double KhoiLuongRieng = 7850;
        private const int Doan = 8;

        public double Cao { get; }
        /// <summary>Nửa bề rộng thang (tim hai thanh dọc).</summary>
        public double R { get; }
        public CauTaoThangMai(double cao, double rong) { Cao = cao; R = rong / 2; }

        private static List<double> Rai(double tu, double buoc, Func<double, bool> con) { var kq = new List<double>(); for (double z = tu; con(z); z += buoc) kq.Add(z); return kq; }
        /// <summary>Cao độ các bản đỡ bắt vào tường (mỗi cao độ hai bản).</summary>
        public List<double> ZBanDo => Rai(1200, 2400, z => z < Cao - 1000);
        public List<double> ZBac => Rai(300, 300, z => z < Cao - 100);
        public List<double> ZDai => Rai(ZLong, 750, z => z <= Cao);
        /// <summary>Đường gãy của đai lồng bảo vệ, từ thanh dọc này sang thanh dọc kia.</summary>
        public List<Diem2> Dai => Enumerable.Range(0, Doan + 1).Select(i => Math.PI * i / Doan).Select(g => new Diem2(R * Math.Cos(g), DocY1 + 690 * Math.Sin(g))).ToList();
        /// <summary>Tim các thanh đứng của lồng; thang thấp thì không có lồng.</summary>
        public List<Diem2> ThanhLong => Cao > ZLong + 100 ? Dai.Skip(1).Take(Doan - 1).ToList() : new List<Diem2>();

        /// <summary>Từng loại thanh: tên kèm quy cách, số thanh, dài một thanh, diện tích tiết diện (mm²), chu vi sơn (mm).</summary>
        public List<(string Ten, int So, double Dai, double TietDien, double ChuVi)> Thanh()
        {
            static (string, int, double, double, double) La(string ten, int so, double dai, double a, double b) => ($"{ten} {a:0}x{b:0}", so, dai, a * b, 2 * (a + b));
            var dai = Dai; double lDai = dai.Zip(dai.Skip(1), (a, b) => (b - a).DoDai).Sum();
            return new List<(string Ten, int So, double Dai, double TietDien, double ChuVi)>
            {
                La("thanh dọc", 2, Cao, DocY1 - DocY0, DocDay),
                ($"bậc Φ{DuongKinhBac:0}", ZBac.Count, 2 * R, Math.PI * DuongKinhBac * DuongKinhBac / 4, Math.PI * DuongKinhBac),
                La("bản đỡ", 2 * ZBanDo.Count, DocY0, BanDoCao, DocDay),
                La("đai lồng", ZDai.Count, lDai, DaiRong, DaiDay),
                La("thanh lồng", ThanhLong.Count, Cao - ZLong, LongRong, LongDay),
            }.Where(t => t.So > 0).ToList();
        }

        /// <summary>Khối lượng thép (tấn) và diện tích sơn (m²) kèm diễn giải.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> KhoiLuong()
        {
            var vi = new CultureInfo("vi-VN"); string M(double mm) => (mm / 1000).ToString("0.00", vi);
            var t = Thanh(); string Ke(Func<(string Ten, int So, double Dai, double TietDien, double ChuVi), string> cuoi) => $"Thang cao {M(Cao)}: " + string.Join("; ", t.Select(q => $"{q.Ten}: {q.So} × {M(q.Dai)}{cuoi(q)}"));
            return new List<(string, string, string, double)>
            {
                (MoTaThep, "tấn", Ke(q => $" × {(q.TietDien * KhoiLuongRieng / 1e6).ToString("0.00", vi)} kg/m"), t.Sum(q => q.So * q.Dai * q.TietDien) * KhoiLuongRieng / 1e12),
                (MoTaSon, "m2", Ke(q => $" × {(q.ChuVi / 1000).ToString("0.000", vi)}"), t.Sum(q => q.So * q.Dai * q.ChuVi) / 1e6),
            };
        }

        public const string MoTaThep = "Gia công, lắp dựng thang thép lên mái, kể cả lồng bảo vệ";
        public const string MoTaSon = "Sơn sắt thép thang lên mái bằng sơn tổng hợp, 1 nước chống gỉ 2 nước phủ";
    }
}
