using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Cấu tạo liên kết bu lông bản bích dùng chung cho tờ chi tiết liên kết và tờ mặt đứng triển khai khung,
    /// để hai tờ luôn cùng số bu lông, cùng khoảng cách hàng.</summary>
    public static class CauTaoLienKetKc
    {
        /// <summary>Cao độ các hàng bu lông trên bản bích cao từ vDuoi đến vTren (tính theo phương bản bích):
        /// một hàng trong cánh trên, hai hàng quanh cánh dưới (trong + ngoài), giữa chia đều khoảng ≤ 150; keoDaiTren thêm hàng ngoài cánh trên.</summary>
        public static List<double> HangBuLong(double vTren, double vDuoi, double tf, double d, bool keoDaiTren)
        {
            var ds = new List<double>();
            double a = 2.5 * d;
            if (keoDaiTren) ds.Add(vTren + a);
            ds.Add(vTren - tf - a);
            ds.Add(vDuoi + tf + a);
            ds.Add(vDuoi - a);
            double g0 = vTren - tf - a, g1 = vDuoi + tf + a;
            int n = (int)Math.Floor((g0 - g1) / 150);
            for (int i = 1; i < n; i++) ds.Add(g0 - (g0 - g1) * i / n);
            return ds.OrderByDescending(v => v).ToList();
        }

        /// <summary>Khoảng cách hai dãy bu lông theo bề rộng cánh (gauge): ≈ b/2, làm tròn 10, trong 90…160.</summary>
        public static double KhoangCachDay(double b) => Math.Max(90, Math.Min(160, Math.Round(b / 2 / 10) * 10));

        /// <summary>Bề rộng bản bích: rộng hơn cánh 40 mm.</summary>
        public static double RongBanBich(double b) => b + 40;

        /// <summary>Đoạn bản bích kéo dài xuống dưới cánh dưới kèo (để đặt hàng bu lông ngoài cánh dưới): hàng bu lông cách cánh 2,5d = 50,
        /// cách mép bản 50 ≥ 1,5 d₀ (TCVN 5575).</summary>
        public const double KeoDaiDuoi = 100;

        /// <summary>Sườn tam giác đỡ phần bản bích kéo dài (sườn bản bích PL10), cao bằng đoạn kéo dài trừ 15, dài 1,5 lần chiều cao.</summary>
        public const double SuonBanBichDay = 10;

        /// <summary>Chiều dài bu lông: tập bản kẹp + 2 long đen + đai ốc 0,8d + 3 bước ren, làm tròn lên 10.</summary>
        public static double ChieuDaiBuLong(double kep, double d) => Core.KetCau.BuLongKc.ChieuDai(kep, d);

        /// <summary>Tên bu lông kiểu bản vẽ: M20x80.</summary>
        public static string TenBuLong(double d, double l) => $"M{d:0}x{l:0}";
    }
}
