using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoCuc
{
    /// <summary>Xếp các hình của một tờ chi tiết thành ô kín vùng vẽ: chia thành hàng (hoặc cột) liên tiếp theo thứ tự,
    /// chọn cho mỗi hình tỷ lệ lớn nhất còn vừa, phần giấy dư chia đều cho các ô để tờ không trống một góc.</summary>
    public static class XepO
    {
        public sealed class KetQua
        {
            /// <summary>Mức tỷ lệ đã chọn cho từng hình (0 = phóng to nhất).</summary>
            public int[] Muc = Array.Empty<int>();
            /// <summary>Ô của từng hình, mm giấy.</summary>
            public Hop[] O = Array.Empty<Hop>();
            /// <summary>Các vạch ngăn giữa hai ô, mm giấy.</summary>
            public List<(Diem A, Diem B)> Vach = new();
            public double Diem;
        }

        /// <summary>Số hình tối đa thử mọi cách chia (2^(n−1) cách).</summary>
        private const int ToiDa = 15;

        /// <param name="kichThuoc">Bề rộng, chiều cao (mm giấy, kể cả chú thích và tên hình) của từng hình ở từng mức tỷ lệ.</param>
        /// <param name="nhom">Các hình cùng số nhóm luôn cùng mức tỷ lệ (vd mọi mặt bằng của một thang).</param>
        /// <param name="canDoi">Nhiều cách chia cùng điểm (mọi hình đã ở tỷ lệ to nhất) thì lấy cách mà ô ôm hình đều nhất; false: lấy cách gặp trước.</param>
        /// <returns>null nếu không cách chia nào vừa, kể cả ở mức nhỏ nhất.</returns>
        public static KetQua? Chon(IReadOnlyList<(double W, double H)[]> kichThuoc, IReadOnlyList<int> nhom, Hop vung, bool canDoi = false)
        {
            int n = kichThuoc.Count;
            if (n == 0 || n > ToiDa) return null;
            var cacNhom = nhom.Distinct().ToList();
            KetQua? tot = null; double lech = 0;
            for (int cat = 0; cat < 1 << (n - 1); cat++)
            {
                var day = new List<List<int>> { new() { 0 } };
                for (int i = 1; i < n; i++) { if ((cat >> (i - 1) & 1) == 1) day.Add(new List<int>()); day[day.Count - 1].Add(i); }
                foreach (bool theoHang in new[] { true, false })
                {
                    // Một dải duy nhất: chia theo hàng và theo cột là hai cách khác nhau, còn lại cũng vậy.
                    var muc = kichThuoc.Select(k => k.Length - 1).ToArray();
                    if (!Vua(kichThuoc, muc, day, theoHang, vung)) continue;
                    var xong = new HashSet<int>();
                    while (xong.Count < cacNhom.Count)
                    {
                        // Phóng dần nhóm đang nhỏ nhất để các hình to đều nhau.
                        int g = cacNhom.Where(x => !xong.Contains(x)).OrderByDescending(x => muc[ViTri(nhom, x)]).First();
                        var thu = (int[])muc.Clone(); bool het = false;
                        for (int i = 0; i < n; i++) if (nhom[i] == g) { if (muc[i] == 0) het = true; else thu[i]--; }
                        if (het || !Vua(kichThuoc, thu, day, theoHang, vung)) { xong.Add(g); continue; }
                        muc = thu;
                    }
                    double diem = Enumerable.Range(0, n).Sum(i => kichThuoc[i][muc[i]].W * kichThuoc[i][muc[i]].H) / (vung.Rong * vung.Cao) - 0.06 * muc.Sum();
                    if (tot != null && (canDoi ? diem < tot.Diem - 1e-9 : diem <= tot.Diem + 1e-9)) continue;
                    var moi = Dat(kichThuoc, muc, day, theoHang, vung); moi.Diem = diem;
                    if (canDoi)
                    {
                        double l = Enumerable.Range(0, n).Max(i => Math.Max(moi.O[i].Rong / kichThuoc[i][muc[i]].W, moi.O[i].Cao / kichThuoc[i][muc[i]].H));
                        if (tot != null && diem <= tot.Diem + 1e-9 && l >= lech - 1e-9) continue;
                        lech = l;
                    }
                    tot = moi;
                }
            }
            return tot;
        }

        private static int ViTri(IReadOnlyList<int> ds, int g) { for (int i = 0; i < ds.Count; i++) if (ds[i] == g) return i; return -1; }

        private static bool Vua(IReadOnlyList<(double W, double H)[]> kt, int[] muc, List<List<int>> day, bool theoHang, Hop v)
        {
            double chinh = 0, W = theoHang ? v.Rong : v.Cao, H = theoHang ? v.Cao : v.Rong;
            foreach (var d in day)
            {
                double doc = 0, ngang = 0;
                foreach (var i in d)
                {
                    var (w, h) = kt[i][muc[i]];
                    doc += theoHang ? w : h; ngang = Math.Max(ngang, theoHang ? h : w);
                }
                if (doc > W + 1e-6) return false;
                chinh += ngang;
            }
            return chinh <= H + 1e-6;
        }

        private static KetQua Dat(IReadOnlyList<(double W, double H)[]> kt, int[] muc, List<List<int>> day, bool theoHang, Hop v)
        {
            var kq = new KetQua { Muc = muc, O = new Hop[kt.Count] };
            double Doc(int i) => theoHang ? kt[i][muc[i]].W : kt[i][muc[i]].H;
            double Ngang(int i) => theoHang ? kt[i][muc[i]].H : kt[i][muc[i]].W;
            double tong = theoHang ? v.Cao : v.Rong, dai = theoHang ? v.Rong : v.Cao;
            double duNgang = (tong - day.Sum(d => d.Max(Ngang))) / day.Count, q = 0;
            foreach (var d in day)
            {
                double b = d.Max(Ngang) + duNgang, du = (dai - d.Sum(Doc)) / d.Count, p = 0;
                foreach (var i in d)
                {
                    double l = Doc(i) + du;
                    // Hàng: trái → phải, trên → dưới. Cột: trên → dưới, trái → phải.
                    kq.O[i] = theoHang ? new Hop(v.XMin + p, v.YMax - q - b, v.XMin + p + l, v.YMax - q) : new Hop(v.XMin + q, v.YMax - p - l, v.XMin + q + b, v.YMax - p);
                    p += l;
                    if (i != d[d.Count - 1])
                        kq.Vach.Add(theoHang ? (new Diem(v.XMin + p, v.YMax - q - b), new Diem(v.XMin + p, v.YMax - q)) : (new Diem(v.XMin + q, v.YMax - p), new Diem(v.XMin + q + b, v.YMax - p)));
                }
                q += b;
                if (d != day[day.Count - 1])
                    kq.Vach.Add(theoHang ? (new Diem(v.XMin, v.YMax - q), new Diem(v.XMax, v.YMax - q)) : (new Diem(v.XMin + q, v.YMin), new Diem(v.XMin + q, v.YMax)));
            }
            return kq;
        }
    }
}
