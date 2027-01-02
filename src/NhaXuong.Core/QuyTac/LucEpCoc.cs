using System;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Lực ép nhỏ nhất và lớn nhất khi ép cọc (TCVN 9394:2012, 3.5 và 3.6, đọc trên thuvienphapluat.vn và caselaw.vn, chưa đối chiếu bản in):
    /// nhỏ nhất thường lấy 150–200% tải trọng thiết kế; lớn nhất thường lấy 200–300% tải trọng thiết kế khi chưa có xuyên tĩnh, không vượt sức chịu tải vật liệu cọc.
    /// Phần mềm lấy cận dưới của cả hai khoảng, để cọc không bị ép quá tải.
    /// </summary>
    public sealed class LucEpCoc
    {
        public const double HeSoNhoNhat = 1.5, HeSoLonNhat = 2.0, HeSoMay = 1.4, HeSoDoiTrong = 1.1;

        public LucEpCoc(double taiThietKe, double sucChiuVatLieu)
        {
            TaiThietKe = taiThietKe; SucChiuVatLieu = sucChiuVatLieu;
            // Làm tròn 10 kN về phía an toàn: nhỏ nhất làm tròn lên, lớn nhất làm tròn xuống.
            NhoNhat = Math.Ceiling(HeSoNhoNhat * taiThietKe / 10 - 1e-9) * 10;
            LonNhat = Math.Floor(Math.Min(HeSoLonNhat * taiThietKe, sucChiuVatLieu) / 10 + 1e-9) * 10;
        }

        /// <summary>Tải trọng thiết kế lên cọc và sức chịu tải theo vật liệu, kN.</summary>
        public double TaiThietKe { get; }
        public double SucChiuVatLieu { get; }
        public double NhoNhat { get; }
        public double LonNhat { get; }
        /// <summary>false: vật liệu cọc không đủ cho lực ép nhỏ nhất, thiết kế phải chọn lại cọc.</summary>
        public bool HopLe => NhoNhat <= LonNhat;
        public double MayNhoNhat => Math.Ceiling(HeSoMay * LonNhat / 10 - 1e-9) * 10;
        public double DoiTrongNhoNhat => Math.Ceiling(HeSoDoiTrong * LonNhat / 10 - 1e-9) * 10;

        public string DienGiai => (HopLe
            ? $"Lực ép nhỏ nhất Pmin = {HeSoNhoNhat:0.0} × {TaiThietKe:0} = {NhoNhat:0} kN; lực ép lớn nhất Pmax = min({HeSoLonNhat:0.0} × {TaiThietKe:0}; {Math.Floor(SucChiuVatLieu + 1e-6):0}) = {LonNhat:0} kN (làm tròn xuống), trong đó {Math.Floor(SucChiuVatLieu + 1e-6):0} kN là sức chịu tải theo vật liệu cọc"
            : $"Pmin = {HeSoNhoNhat:0.0} × {TaiThietKe:0} = {NhoNhat:0} kN lớn hơn mức vật liệu cọc cho phép {LonNhat:0} kN: thiết kế phải chọn cọc lớn hơn hoặc giảm tải mỗi cọc").Replace('.', ',')
            + " (TCVN 9394:2012, 3.5 và 3.6)." + (HopLe ? " Tiêu chuẩn cho lấy Pmin 150 đến 200%, Pmax 200 đến 300% tải trọng thiết kế; ở đây lấy cận dưới. Thiết kế chốt lại theo kết quả ép và nén tĩnh cọc thử." : "");
    }
}
