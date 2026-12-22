using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public static class ChiaBuoc
    {
        /// <summary>Chia đều tổng chiều dài thành số bước gần với bước mong muốn nhất.</summary>
        public static List<double> ChiaDeu(double chieuDaiTong, double buocMongMuon)
        {
            if (chieuDaiTong <= 0) throw new ArgumentOutOfRangeException(nameof(chieuDaiTong));
            if (buocMongMuon <= 0) throw new ArgumentOutOfRangeException(nameof(buocMongMuon));
            int n = Math.Max(1, (int)Math.Round(chieuDaiTong / buocMongMuon, MidpointRounding.AwayFromZero));
            double b = chieuDaiTong / n;
            return Enumerable.Repeat(b, n).ToList();
        }

        /// <summary>Kích thước đang nhập theo phủ bì tường thì trục biên lùi vào mỗi đầu một khoảng này, ngược lại bằng 0.</summary>
        public static double LuiTrucBien(KhoiNha k) => k.BaoChe is { TinhPhuBi: true } bc ? Math.Max(0, bc.MepNgoaiDenTruc) : 0;

        /// <summary>Chia đều kích thước rồi thu hai bước biên lại để trục biên nằm trong mép ngoài tường.</summary>
        public static List<double> ChiaDeu(double tong, double buocMongMuon, double lui)
        {
            var ds = ChiaDeu(tong, buocMongMuon);
            ds[0] -= lui; ds[ds.Count - 1] -= lui;
            return ds;
        }

        /// <summary>Cảnh báo những bước lệch các bước quy chuẩn hay dùng (6; 7,5; 9; 12 m) hoặc không chẵn bội số.</summary>
        public static void KiemTraQuyChuan(IReadOnlyList<double> buoc, QuyTacThietKe qt, string duongDan, DanhSachThongBao tb, bool coChiSo = true)
        {
            var dsQc = string.Join("; ", qt.BuocCotQuyChuan.Select(DinhDang.Met));
            var daBao = new HashSet<double>();
            for (int i = 0; i < buoc.Count; i++)
            {
                double b = buoc[i];
                if (!LaQuyChuan(b, qt) && daBao.Add(Math.Round(b, 3)))
                    tb.CanhBao(coChiSo ? $"{duongDan}[{i}]" : duongDan, $"Bước {DinhDang.Met(b)} lệch các bước quy chuẩn hay dùng ({dsQc}).");
                if (qt.BuocCotBoiSo > 0 && !LaBoiSo(b, qt.BuocCotBoiSo) && daBao.Add(-Math.Round(b, 3)))
                    tb.CanhBao(coChiSo ? $"{duongDan}[{i}]" : duongDan, $"Bước {DinhDang.Mm(b)} không chẵn bội số {DinhDang.Mm(qt.BuocCotBoiSo)}, khó thi công và đo đạc.");
            }
        }

        public static bool LaQuyChuan(double b, QuyTacThietKe qt) => qt.BuocCotQuyChuan.Any(q => Math.Abs(q - b) < 0.5);
        public static bool LaBoiSo(double gt, double boiSo) => Math.Abs(gt / boiSo - Math.Round(gt / boiSo)) * boiSo < 0.5;
    }
}
