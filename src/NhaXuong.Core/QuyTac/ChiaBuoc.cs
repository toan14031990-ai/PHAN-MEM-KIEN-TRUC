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

        /// <summary>Có nhập chiều dày tường bao thì mép ngoài bao che cách trục biên đúng một chiều dày tường: tường áp sát cột.
        /// Nhà nhập theo phủ bì giữ nguyên kích thước phủ bì, nhịp và bước biên khai theo danh sách được bù phần lệch. Gọi lại nhiều lần không đổi thêm.</summary>
        public static void ApDayTuongBao(CongTrinh ct)
        {
            if (ct.KienTruc?.ChieuCaoTuong?.DayTuongBao is not double day || day <= 0) return;
            var k = ct.KhoiNha;
            k.BaoChe ??= new BaoChe();
            double lech = day - k.BaoChe.MepNgoaiDenTruc;
            if (Math.Abs(lech) < 0.01) return;
            k.BaoChe.MepNgoaiDenTruc = day;
            if (!k.BaoChe.TinhPhuBi) return;
            foreach (var ds in new[] { k.Nhip, k.BuocCot })
                if (ds is { Count: > 0 }) { ds[0] -= lech; ds[ds.Count - 1] -= lech; }
        }

        /// <summary>Chia đều kích thước rồi thu hai bước biên lại để trục biên nằm trong mép ngoài tường.</summary>
        public static List<double> ChiaDeu(double tong, double buocMongMuon, double lui)
        {
            var ds = ChiaDeu(tong, buocMongMuon);
            ds[0] -= lui; ds[ds.Count - 1] -= lui;
            return ds;
        }

        /// <summary>Số bước nhiều nhất chia đều <paramref name="tong"/> mà mỗi bước vẫn ≥ <paramref name="can"/>; 0 nếu không có cách chia hợp lý.</summary>
        public static int SoBuocChoThang(double tong, double can)
        {
            if (can <= 0) return 0;
            int n = (int)Math.Floor(tong / can + 1e-9);
            while (n >= 1 && !DuChoThang(tong, n, can)) n--;
            return n >= 1 && tong / n <= QuyTacNhieuTang.BuocCotToiDaTuNoi ? n : 0;
        }

        private static bool DuChoThang(double tong, int n, double can) => tong / n >= can + (n <= 3 ? QuyTacNhieuTang.ChuaThemODauNha : 0) - 0.5;

        /// <summary>Bước cột của nhà khai theo <c>chiaBuoc</c>: chia đều gần bước mong muốn; xưởng nhiều tầng thì nới bước cho đủ chứa buồng thang nằm dọc tường ngoài.</summary>
        public static List<double> TuDong(CongTrinh ct, QuyTacThietKe qt, QuyTacKienTruc? qkt = null, DanhSachThongBao? tb = null)
        {
            var k = ct.KhoiNha; var cb = k.ChiaBuoc!;
            double lui = LuiTrucBien(k), tong = cb.ChieuDaiTong;
            var ds = ChiaDeu(tong, cb.BuocMongMuon, lui);
            double can = BoTriKienTruc.BuocCotChoThang(ct, qt, qkt ?? QuyTacKienTruc.MacDinh()), deu = tong / ds.Count;
            if (can <= 0 || DuChoThang(tong, ds.Count, can)) return ds;
            int n = SoBuocChoThang(tong, can);
            if (n == 0) return ds;   // nhà quá ngắn: giữ bước mong muốn, phần đặt thang sẽ cảnh báo
            tb?.CanhBao("khoiNha.chiaBuoc.buocMongMuon", $"Bước cột {DinhDang.Met(deu)} không chứa được thang bộ nằm dọc tường (cần ≥ {DinhDang.Met(can)}): tự nới thành {n} bước × {DinhDang.Met(tong / n)}. " +
                "Dầm sàn, xà gồ sẽ lớn hơn theo bước cột. Muốn giữ bước nhỏ thì nhập danh sách bước cột.");
            return ChiaDeu(tong, tong / n, lui);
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
