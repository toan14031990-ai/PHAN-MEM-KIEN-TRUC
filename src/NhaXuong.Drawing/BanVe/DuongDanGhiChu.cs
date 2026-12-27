using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Đường dẫn ghi chú dùng chung cho mọi tờ: mũi tên tại đích, một đoạn xiên 45°, rồi đoạn ngang vào giữa dòng chữ đầu.
    /// Chữ xếp thành một cột bên phải hình; thứ tự trong cột được chọn để các đường dẫn không cắt nhau và không đè chữ có sẵn.</summary>
    internal static class DuongDanGhiChu
    {
        /// <summary>Một ghi chú cần xếp: các điểm đích thử dần và số dòng chữ.</summary>
        internal sealed class Muc
        {
            public IReadOnlyList<Diem> Dich = Array.Empty<Diem>();
            public int SoDong = 1;
        }

        /// <summary>Kết quả: cao độ dòng chữ đầu và các đỉnh đường dẫn, từ đích đến sát chữ.</summary>
        internal sealed class KetQua
        {
            public double YTren;
            public IReadOnlyList<Diem> Duong = Array.Empty<Diem>();
        }

        private const double DaiMuiTen = 1.6, NuaRongMuiTen = 0.3, HoChu = 0.8, HoGiuaMuc = 1.4, NangLen = 3;

        /// <summary>Song ngữ: cột ghi chú có thêm dòng dịch cao hơn hình thì chụm bước dòng lại (tới 0,83 lần) để không tràn xuống tên hình.</summary>
        internal static double HeSoDong(int soDong, int soGhiChu, double buocDong, double cao) =>
            Core.SongNgu.NgonNgu.DangDung == Core.SongNgu.NgonNguDich.Khong ? 1 : Math.Max(0.83, Math.Min(1, cao / ((soDong + 0.6 * soGhiChu) * buocDong)));

        /// <summary>Xếp cột ghi chú có mép trái chữ tại <paramref name="xChu"/>, trong khoảng cao độ [<paramref name="day"/>, <paramref name="dinh"/>].
        /// Kết quả theo đúng thứ tự của <paramref name="ds"/>.</summary>
        internal static List<KetQua> Xep(IReadOnlyList<Muc> ds, double xChu, double day, double dinh, double buocDong, double s, IReadOnlyList<Hop>? tranh = null)
        {
            int n = ds.Count;
            var tt = Enumerable.Range(0, n).OrderBy(i => ds[i].Dich[0].Y).ThenByDescending(i => ds[i].Dich[0].X).ToList();
            var (tot, diem) = Thu(ds, tt, xChu, day, dinh, buocDong, s, tranh);
            for (bool doi = true; doi && diem >= PhatCat;)
            {
                doi = false;
                for (int a = 0; a < n && !doi; a++)
                    for (int b = a + 1; b < n && !doi; b++)
                    {
                        var moi = tt.ToList(); (moi[a], moi[b]) = (moi[b], moi[a]);
                        var (kq, d) = Thu(ds, moi, xChu, day, dinh, buocDong, s, tranh);
                        if (d < diem - 1e-6) { tt = moi; tot = kq; diem = d; doi = true; }
                    }
            }
            return tot;
        }

        private const double PhatCat = 100, PhatDeChu = 100;

        private static (List<KetQua> Kq, double Diem) Thu(IReadOnlyList<Muc> ds, List<int> thuTu, double xChu, double day, double dinh, double buocDong, double s, IReadOnlyList<Hop>? tranh)
        {
            var y = XepCao(ds, thuTu, day, dinh, buocDong, s);
            var kq = new KetQua[ds.Count]; double tong = 0;
            var da = new List<IReadOnlyList<Diem>>();
            for (int k = 0; k < thuTu.Count; k++)
            {
                int i = thuTu[k]; double totNhat = double.MaxValue;
                for (int j = 0; j < ds[i].Dich.Count; j++)
                    foreach (var (duong, phat) in CacDuong(ds[i].Dich[j], xChu - HoChu * s, y[k], s))
                    {
                        double d = phat + 0.5 * Math.Min(j, 20) + Math.Abs(ds[i].Dich[j].Y - y[k]) / s * 0.01;
                        // Đã thua đường tốt nhất thì khỏi dò va chạm.
                        if (d >= totNhat) continue;
                        d += PhatCat * da.Count(o => CatNhau(o, duong));
                        if (tranh != null && d < totNhat) d += PhatDeChu * tranh.Count(h => QuaHop(h.No(0.3 * s), duong));
                        if (d < totNhat) { totNhat = d; kq[i] = new KetQua { YTren = y[k], Duong = duong }; }
                    }
                da.Add(kq[i].Duong); tong += totNhat;
            }
            return (kq.ToList(), tong);
        }

        /// <summary>Các đường thử từ đích đến chữ, kèm điểm phạt: xiên 45° rồi ngang; đích gần ngang hàng chữ thì đi ngang trước, xiên sát cột chữ;
        /// thiếu chỗ ngang thì xiên 60°, sau cùng mới thẳng tới khuỷu.</summary>
        private static IEnumerable<(IReadOnlyList<Diem> Duong, double Phat)> CacDuong(Diem dich, double x, double y, double s)
        {
            double dy = y - dich.Y, cao = Math.Abs(dy), dx = x - dich.X;
            var cuoi = new Diem(x, y); double khuyu = x - 2 * s;
            if (cao < 1e-6) { yield return (new[] { dich, cuoi }, 0); yield break; }
            bool thap = cao < (DaiMuiTen + 0.4) * s;
            if (khuyu - cao > dich.X + DaiMuiTen * s) yield return (new[] { dich, new Diem(khuyu - cao, dich.Y), new Diem(khuyu, y), cuoi }, thap ? 0 : 6);
            if (!thap && dich.X + cao <= khuyu) yield return (new[] { dich, new Diem(dich.X + cao, y), cuoi }, 0);
            double x60 = dich.X + cao / Math.Sqrt(3);
            if (!thap && x60 <= khuyu) yield return (new[] { dich, new Diem(x60, y), cuoi }, 3);
            if (dx > 0) yield return (new[] { dich, new Diem(Math.Max(khuyu, dich.X), y), cuoi }, 20);
        }

        /// <summary>Cao độ dòng đầu từng mục theo thứ tự cho trước: gần đích nhất mà không chồng nhau (gộp khối bình phương tối thiểu).</summary>
        private static double[] XepCao(IReadOnlyList<Muc> ds, List<int> thuTu, double day, double dinh, double buocDong, double s)
        {
            int n = thuTu.Count; var doi = new double[n]; var kq = new double[n];
            // Chân mục i cách chân mục 0 một đoạn doi[i]; chỉ còn phải tìm dãy không giảm.
            double Cao(int k) => ds[thuTu[k]].SoDong * buocDong + HoGiuaMuc * s;
            double Dau(int k) => (ds[thuTu[k]].SoDong - 0.5) * buocDong + HoGiuaMuc * s / 2;
            for (int k = 1; k < n; k++) doi[k] = doi[k - 1] + Cao(k - 1);
            var khoi = new List<(double Tong, int So)>();
            for (int k = 0; k < n; k++)
            {
                khoi.Add((ds[thuTu[k]].Dich[0].Y + NangLen * s - Dau(k) - doi[k], 1));
                while (khoi.Count > 1 && khoi[khoi.Count - 1].Tong / khoi[khoi.Count - 1].So < khoi[khoi.Count - 2].Tong / khoi[khoi.Count - 2].So)
                {
                    var c = khoi[khoi.Count - 1]; khoi.RemoveAt(khoi.Count - 1);
                    khoi[khoi.Count - 1] = (khoi[khoi.Count - 1].Tong + c.Tong, khoi[khoi.Count - 1].So + c.So);
                }
            }
            double tren = dinh - (n == 0 ? 0 : doi[n - 1] + Cao(n - 1)); int m = 0;
            foreach (var (tong, so) in khoi)
                for (int j = 0; j < so; j++, m++) kq[m] = Math.Min(Math.Max(tong / so, day), tren) + doi[m] + Dau(m);
            return kq;
        }

        /// <summary>Đường dẫn từ gạch ngang của ghi chú nằm trên hoặc dưới hình: đi thẳng đứng từ đích, chỗ lệch thì xiên 45° vào đầu gạch.</summary>
        internal static IReadOnlyList<Diem> Dung(Diem dich, Diem gach)
        {
            double dx = Math.Abs(gach.X - dich.X), dy = gach.Y - dich.Y;
            if (dx < 1e-6 || dx >= Math.Abs(dy)) return new[] { dich, gach };
            return new[] { dich, new Diem(dich.X, gach.Y - Math.Sign(dy) * dx), gach };
        }

        /// <summary>Vẽ đường dẫn với mũi tên đặc tại đỉnh đầu.</summary>
        internal static void Ve(ToBanVe to, string lop, IReadOnlyList<Diem> duong, double s, string? nhom)
        {
            for (int i = 1; i < duong.Count; i++) to.Them(new DuongThang(lop, duong[i], duong[i - 1]) { Nhom = nhom });
            var p = duong[0]; var q = duong[1]; double l = (p - q).DoDai; if (l < 1e-6) return;
            double ux = (p.X - q.X) / l, uy = (p.Y - q.Y) / l, a = DaiMuiTen * s, r = NuaRongMuiTen * s;
            to.Them(new ToMau(lop, new[] { p, new Diem(p.X - ux * a - uy * r, p.Y - uy * a + ux * r), new Diem(p.X - ux * a + uy * r, p.Y - uy * a - ux * r) }, MauToMau.Dac) { Nhom = nhom });
        }

        /// <summary>Các đoạn thẳng của đường dẫn, để nơi khác tránh đặt chữ lên.</summary>
        internal static IEnumerable<(Diem A, Diem B)> Doan(IReadOnlyList<Diem> duong) => Enumerable.Range(1, duong.Count - 1).Select(i => (duong[i - 1], duong[i]));

        internal static bool CatNhau(IReadOnlyList<Diem> a, IReadOnlyList<Diem> b) => Doan(a).Any(p => Doan(b).Any(q => Cat(p.A, p.B, q.A, q.B)));

        internal static bool QuaHop(Hop h, IReadOnlyList<Diem> d) => Doan(d).Any(p => h.CatDoan(p.A, p.B));

        private static bool Cat(Diem a, Diem b, Diem c, Diem d)
        {
            double H(Diem o, Diem p, Diem q) => (p.X - o.X) * (q.Y - o.Y) - (p.Y - o.Y) * (q.X - o.X);
            return H(a, b, c) * H(a, b, d) < 0 && H(c, d, a) * H(c, d, b) < 0;
        }
    }
}
