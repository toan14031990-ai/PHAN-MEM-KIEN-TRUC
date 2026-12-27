using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Thanh chống xiên giữ cánh dưới kèo thép: một đầu bắt vào bụng xà gồ, đầu kia vào bản mã hàn ở bụng kèo.
    /// Bản vẽ chi tiết, thống kê thép hình, thống kê bu lông và dự toán cùng đọc từ đây.</summary>
    public sealed class ChongXienKc
    {
        /// <summary>Cứ n xà gồ một thanh, bằng giả thiết chiều dài tính toán trong thuyết minh khung thép (chongXienMoiNXaGo).</summary>
        public const int MoiNXaGo = 2;
        public const double Canh = 40, Day = 4, BanMaRong = 80, BanMaCao = 90, BanMaDay = 6;
        public TietDienKc TietDien { get; } = TietDienKc.ThepGoc(Canh, Day);
        public int SoThanh { get; }
        /// <summary>Tâm hai lỗ, gốc tại tim bụng kèo và mặt trên kèo; thanh nghiêng 45°: lỗ dưới cách mặt cánh dưới kèo 60, lỗ trên cách đáy xà gồ 45.</summary>
        public (double U0, double V0, double U1, double V1) Tim { get; }
        /// <summary>Chiều dài thanh ứng với kèo ngoài đoạn nách, mỗi đầu vượt lỗ 40.</summary>
        public double Dai => Math.Round((Math.Sqrt(2) * (Tim.V1 - Tim.V0) + 80) / 5) * 5;
        public double KgBanMa => BanMaRong * BanMaCao * BanMaDay * 7.85e-6;

        private ChongXienKc(TietDienKc keo, int soThanh)
        {
            double u0 = keo.Tw / 2 + 50, v0 = -keo.H + keo.Tf + 60, v1 = 45;
            Tim = (u0, v0, u0 + (v1 - v0), v1); SoThanh = soThanh;
        }

        /// <summary>null: khung không phải thép hoặc mái không đủ xà gồ để đặt thanh chống.</summary>
        public static ChongXienKc? Lap(MoHinhKetCau kc)
        {
            if (kc.VatLieuKhung != VatLieuKc.Thep) return null;
            int n = kc.KhungNgang.Count * kc.XaGoMaiDs.GroupBy(x => x.Mat).Sum(g => g.Select(x => Math.Round(x.Y)).Distinct().Count() / MoiNXaGo);
            return n > 0 ? new ChongXienKc(kc.Keo, n) : null;
        }

        public IEnumerable<DongThepHinh> ThongKe()
        {
            yield return new DongThepHinh("Mái", "Thanh chống xiên ở kèo", TietDien.Ten, SoThanh, Dai, TietDien.KgM);
            yield return new DongThepHinh("Mái", "Bản mã thanh chống xiên", $"PL{BanMaDay:0}x{BanMaRong:0}x{BanMaCao:0}", SoThanh, 1000, KgBanMa);
        }
    }
}
