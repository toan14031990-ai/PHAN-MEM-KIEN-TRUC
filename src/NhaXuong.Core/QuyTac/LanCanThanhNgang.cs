using System;
using System.Collections.Generic;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Lan can thang kiểu thanh ngang theo bản vẽ mẫu "241206_TSL.NX2" (mặt cắt 2-2): trụ D50, tay vịn D50, thanh ngang D16 chạy song song dốc
    /// thang và ngắt tại trụ. Mẫu là thang 11 mặt bậc 270×166,7, lan can cao 1100: trụ đầu và cuối cách cổ bậc 40 về phía sàn, hai trụ giữa ở giữa mặt bậc,
    /// 4 thanh cách nhau 206. Thang khác giữ nguyên cấu tạo, chỉ đổi kích thước. Tờ chi tiết, mặt cắt nhà và mô hình SketchUp cùng dùng lớp này.</summary>
    public static class LanCanThanhNgang
    {
        /// <summary>Đường kính trụ, mm.</summary>
        public const double CoTru = 50;
        /// <summary>Đường kính tay vịn, mm.</summary>
        public const double CoTayVin = 50;
        /// <summary>Tim trụ đầu, trụ cuối cách cổ bậc đầu, cổ bậc cuối về phía sàn, mm.</summary>
        public const double LechTruDau = 40;
        /// <summary>Khoảng cách trụ lớn nhất, mm (mẫu: 985 và 1080).</summary>
        public const double BuocTruMax = 1100;
        /// <summary>Trụ giữa của thang thép kéo xuống dưới mặt bậc để bắt vào má cốn thang, mm.</summary>
        public const double TruXuongCon = 127;

        /// <summary>Bề cao theo phương đứng của một thanh tròn nằm nghiêng theo dốc thang.</summary>
        public static double CaoDung(double duongKinh, double h, double b) => duongKinh * Math.Sqrt(h * h + b * b) / b;

        /// <summary>Độ cao tim các thanh ngang so với đường mũi bậc, từ dưới lên. <paramref name="buoc"/> là khoảng cách mong muốn;
        /// lan can thấp hơn hoặc cao hơn mẫu thì thêm bớt thanh, khoảng cách không lớn hơn <paramref name="buoc"/>.</summary>
        public static List<double> CaoThanh(double caoLanCan, double buoc, double caoTayVin = CoTayVin)
        {
            var kq = new List<double>();
            double thong = caoLanCan - caoTayVin;
            if (thong <= 0 || buoc <= 0) return kq;
            int khoang = Math.Max(2, (int)Math.Ceiling(thong / buoc - 0.15)); // khoảng trên cùng được rộng hơn tối đa 15%, như mẫu (217 so với 206)
            double d = Math.Min(buoc, thong / khoang);
            for (int i = 1; i < khoang; i++) kq.Add(i * d);
            return kq;
        }

        /// <summary>Vị trí tim trụ dọc vế, đo từ cổ bậc đầu theo hướng đi lên: trụ đầu, các trụ giữa mặt bậc, trụ cuối.</summary>
        public static List<double> ViTriTru(int soMatBac, double b)
        {
            var kq = new List<double> { -LechTruDau };
            int khoang = Math.Max(1, (int)Math.Ceiling(soMatBac * b / BuocTruMax - 1e-9));
            for (int i = 1; i < khoang; i++) kq.Add((Math.Floor(soMatBac * (double)i / khoang) + 0.5) * b);
            kq.Add(soMatBac * b + LechTruDau);
            return kq;
        }
    }
}
