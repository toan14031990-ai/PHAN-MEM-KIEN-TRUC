using System;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Bãi đỗ xe chữa cháy cạnh nhà theo QCVN 06:2022/BXD và Sửa đổi 1:2023 (văn bản hợp nhất 92/2026/VBHN-TT-BXD). Dùng chung cho sân đường và lối vào từ trên cao.</summary>
    public static class BaiDoXeChuaChay
    {
        /// <summary>Nhà nhóm F1–F4 cao PCCC không quá mức này thì không bắt buộc có bãi đỗ xe chữa cháy (6.2.2.1) và lối vào từ trên cao (6.3.5), mm.</summary>
        public const double CaoBatBuocF4 = 15000;

        /// <summary>Nhà văn phòng (nhóm F4.3): chiều dài theo Bảng 15, nhà không có sprinkler; diện tích sàn tầng lớn nhất m2, chu vi và kết quả m.</summary>
        public static double ChieuDaiF4(double dienTichSan, double chuVi) =>
            dienTichSan <= 2000 ? Math.Max(15, chuVi / 6) : dienTichSan <= 4000 ? chuVi / 4 : dienTichSan <= 8000 ? chuVi / 2 : dienTichSan <= 16000 ? chuVi * 3 / 4 : chuVi;

        /// <summary>Nhà văn phòng: bãi nằm trên đường trước nhà, thiếu thì thêm hai hông và phía sau. TruocTu: đầu trái của bãi trước tính từ góc trái nhà; tránh lối cổng <paramref name="cong"/> (tim) khi đủ chỗ.</summary>
        public static (double Truoc, double TruocTu, double Phai, double Trai, double Sau) ChiaVanPhong(double can, double rong, double sau, double cong)
        {
            const double nuaCong = 6500, vuotGoc = 6000;
            double truoc = Math.Min(rong, Math.Max(15000, can)), tu = Math.Min(0, cong - nuaCong - truoc); if (tu < -vuotGoc) tu = 0;
            var con = Chia(can - truoc, rong, sau);
            return (truoc, tu, con.Phai, con.Trai, con.Sau);
        }

        /// <summary>Chiều dài theo Bảng 16 (nhà nhóm F5), nhà không có sprinkler; khối tích m3, chu vi và kết quả m.</summary>
        public static double ChieuDai(double khoiTich, double chuVi) =>
            khoiTich <= 28400 ? Math.Max(15, chuVi / 6) : khoiTich <= 56800 ? chuVi / 4 : khoiTich <= 85200 ? chuVi / 2 : khoiTich <= 113600 ? chuVi * 3 / 4 : chuVi;

        /// <summary>Chia chiều dài cần có (mm) cho hông phải, hông trái (đứng ngoài đường nhìn vào), rồi phía sau. Rong, Sau: cạnh nhà theo phương ngang mặt tiền và phương vào trong; bãi hông tính từ góc trước.</summary>
        public static (double Phai, double Trai, double Sau) Chia(double can, double rong, double sau)
        {
            var kq = new double[3];
            for (int i = 0; i < 3 && can > 0; i++)
            {
                double canh = i < 2 ? sau : rong, l = Math.Min(canh, Math.Max(15000, can));
                if (l < 15000) { if (i < 2) { i = 1; continue; } break; }
                kq[i] = l; can -= l;
            }
            return (kq[0], kq[1], kq[2]);
        }
    }
}
