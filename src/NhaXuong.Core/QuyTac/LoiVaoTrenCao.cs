using System;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Hình dạng ô mở quay của lối vào từ trên cao (QCVN 06:2022/BXD, 6.3), dùng chung cho chỗ bố trí, bản vẽ CAD và SketchUp.</summary>
    public static class LoiVaoTrenCao
    {
        /// <summary>Ô mở thông thuỷ tối thiểu (6.3.4).</summary>
        public const double RongToiThieu = 850, CaoToiThieu = 1000, MepDuoiToiDa = 1100, MepTrenToiThieu = 1800;

        public static bool LaVatLieu(string vatLieu) => vatLieu is BoTriKienTruc.VatLieuLoiVaoTrenCao or BoTriKienTruc.VatLieuKinhLoiVaoTrenCao;
        public static bool LaVachKinh(string vatLieu) => vatLieu.StartsWith("Vách kính mặt tiền", StringComparison.Ordinal);

        /// <summary>Chia ô vách kính: số ô theo bề ngang và cao độ đố ngang (0 = không có).</summary>
        public static (int SoO, double ZDo) ChiaVachKinh(double rong, double cao) => (Math.Max(1, (int)Math.Round(rong / 1200)), cao >= 1900 ? Math.Round(cao * 0.7 / 50) * 50 : 0);

        /// <summary>Các ô kính bằng nhau của cửa sổ chọn số ô: khung bao 50, đố đứng 50 (cửa nhỏ thì mảnh theo), dùng chung cho CAD và SketchUp.</summary>
        public static (double X0, double X1)[] CacOKinh(double rong, int soO)
        {
            var o = new (double, double)[soO]; double e = Math.Min(50, rong / 20), d = e / 2;
            for (int i = 0; i < soO; i++) o[i] = (i == 0 ? e : rong * i / soO + d, i == soO - 1 ? rong - e : rong * (i + 1) / soO - d);
            return o;
        }

        /// <summary>Ô mở quay trong lỗ cửa rộng, cao cho trước (gốc góc dưới trái). Vách kính: ô giữa của hàng dưới. Cửa sổ rộng từ 1800: ô giữa dưới ô thoáng; cửa hẹp: cả ô.</summary>
        public static (double X0, double Z0, double X1, double Z1) OMo(double rong, double cao, bool vachKinh, int soO = 0)
        {
            // Cửa sổ chia ô đều theo lựa chọn của người dùng: cả ô giữa là cánh mở.
            if (!vachKinh && soO > 0) { var g = CacOKinh(rong, soO)[soO / 2]; return (g.X0, 50, g.X1, cao - 50); }
            if (!vachKinh) return rong >= 1800 && cao >= 1600 ? (775 * rong / 3000, 50, 2225 * rong / 3000, cao - 650) : (50, 50, rong - 50, cao - 50);
            var (n, zd) = ChiaVachKinh(rong, cao); int i = n / 2;
            return (i == 0 ? 50 : rong * i / n + 25, 50, i == n - 1 ? rong - 50 : rong * (i + 1) / n - 25, zd > 0 ? zd - 25 : cao - 50);
        }

        /// <summary>Lỗ cửa có bậu cho trước làm được lối vào theo kích thước và cao độ ở 6.3.4.</summary>
        public static bool DatKichThuoc(double bau, double rong, double cao, bool vachKinh, int soO = 0)
        {
            var o = OMo(rong, cao, vachKinh, soO);
            return o.X1 - o.X0 >= RongToiThieu && o.Z1 - o.Z0 >= CaoToiThieu && bau + o.Z0 <= MepDuoiToiDa && bau + o.Z1 >= MepTrenToiThieu;
        }
    }
}
