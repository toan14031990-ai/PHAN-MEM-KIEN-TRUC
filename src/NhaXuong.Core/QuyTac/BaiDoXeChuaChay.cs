using System;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Bãi đỗ xe chữa cháy cạnh nhà nhóm F5 theo QCVN 06:2022/BXD và Sửa đổi 1:2023 (văn bản hợp nhất 92/2026/VBHN-TT-BXD). Dùng chung cho sân đường và lối vào từ trên cao.</summary>
    public static class BaiDoXeChuaChay
    {
        /// <summary>Chiều dài theo Bảng 16, nhà không có sprinkler; khối tích m3, chu vi và kết quả m.</summary>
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
