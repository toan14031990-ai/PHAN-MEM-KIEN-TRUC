using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NhaXuong.Core.SongNgu;

namespace NhaXuong.Drawing.BoCuc
{
    /// <summary>Nhớ dòng chữ nào được ngắt ra từ đoạn nào và dòng nào là bản dịch ghi kèm. Khoá là chính đối tượng chuỗi của dòng (không so theo nội dung),
    /// nên dòng đi qua mọi bước dàn chữ mà không phải đổi kiểu dữ liệu, và tự mất khi dòng không còn dùng.</summary>
    public sealed class DoanNgat
    {
        public string Doan { get; }
        /// <summary>Dòng thứ mấy trong đoạn, từ 0.</summary>
        public int Thu { get; }
        public int SoDong { get; }
        /// <summary>Dòng này là bản dịch của <see cref="Doan"/>; vẽ thu theo <see cref="TyLe"/>.</summary>
        public bool BanDich { get; }
        public double TyLe { get; } = 1;
        /// <summary>Đoạn đã có dòng dịch ghi kèm ngay sau.</summary>
        public bool CoDich { get; }
        /// <summary>Chung cho mọi dòng của một lần ngắt, cả dòng tiếng Việt lẫn dòng dịch.</summary>
        public object Nhom { get; }
        private DoanNgat(string doan, int thu, int soDong, bool banDich, double tyLe, object nhom, bool coDich) { CoDich = coDich; Doan = doan; Thu = thu; SoDong = soDong; BanDich = banDich; TyLe = tyLe; Nhom = nhom; }

        private static readonly ConditionalWeakTable<string, DoanNgat> _bang = new();
        private static volatile bool _coBanDich;

        public static DoanNgat? Cua(string dong) => _bang.TryGetValue(dong, out var d) ? d : null;

        /// <summary>Hệ số thu của dòng dịch so với cỡ chữ của đoạn; 1 với mọi chữ khác.</summary>
        public static double HeSo(string dong) => _coBanDich && _bang.TryGetValue(dong, out var d) ? d.TyLe : 1;

        /// <summary>Ghi nhớ các dòng của một đoạn, thêm các dòng dịch vào sau; mỗi dòng là một đối tượng chuỗi riêng.</summary>
        internal static List<string> Nho(string doan, List<string> dong, List<string>? dich = null, double tyLe = 1)
        {
            if (dong.Count < 2 && dich == null) return dong;
            var nhom = new object(); int n = dong.Count;
            void Gan(int i, int thu, int so, bool laDich)
            {
                if (dong[i].Length == 0) return;
                dong[i] = new string(dong[i].ToCharArray());
                _bang.Add(dong[i], new DoanNgat(doan, thu, so, laDich, laDich ? tyLe : 1, nhom, dich != null));
            }
            for (int i = 0; i < n; i++) Gan(i, i, n, false);
            if (dich != null)
            {
                _coBanDich = true;
                dong.AddRange(dich);
                for (int i = 0; i < dich.Count; i++) Gan(n + i, i, dich.Count, true);
            }
            return dong;
        }
    }

    /// <summary>Cỡ chữ, phông, layer và cách ngắt dòng của chữ dịch ghi kèm.</summary>
    public static class ChuDich
    {
        /// <summary>Layer riêng của từng thứ tiếng, tắt / in riêng được.</summary>
        public static string Lop(NgonNguDich n) => n switch { NgonNguDich.Trung => "DICH-TRUNG", NgonNguDich.Anh => "DICH-ANH", NgonNguDich.Han => "DICH-HAN", _ => "0" };
        public static string KieuChu(NgonNguDich n) => n switch { NgonNguDich.Trung => "NX_DICH_TRUNG", NgonNguDich.Anh => "NX_DICH_ANH", NgonNguDich.Han => "NX_DICH_HAN", _ => "NX_CHU" };
        public static bool LaLopDich(string lop) => lop.StartsWith("DICH-", System.StringComparison.OrdinalIgnoreCase);
        public static bool LaKieuDich(string kieu) => kieu.StartsWith("NX_DICH_", System.StringComparison.OrdinalIgnoreCase);

        /// <summary>Cỡ chữ dịch so với chữ Việt. Chữ Hán, chữ Hàn nhìn to hơn chữ la-tinh cùng cỡ nên thu nhiều hơn.</summary>
        public static double TyLe(NgonNguDich n) => n == NgonNguDich.Anh ? 0.9 : 0.82;
        /// <summary>Bước dòng của chữ dịch, lần cao chữ.</summary>
        public const double BuocDong = 1.65;

        /// <summary>Dịch và ngắt dòng vừa bề rộng; null khi không có bản dịch. Từ dài hơn bề rộng thì thu cỡ, vẫn không vừa thì cắt giữa từ.</summary>
        public static (List<string> Dong, double TyLe)? Ngat(string s, double rong, double cao, NgonNguDich n)
        {
            if (n == NgonNguDich.Khong || TuDienDich.MacDinh.Dich(s, n) is not { } d) return null;
            double t = TyLe(n), dai = d.Split('\n').SelectMany(Tu).Select(x => DoDacChu.ChieuRong(x.Trim(), cao * t)).DefaultIfEmpty(0).Max();
            if (dai > rong && dai > 0) t = System.Math.Max(t * 0.65, t * rong / dai);
            return (NgatDong(d, rong, cao * t), t);
        }

        /// <summary>Ngắt dòng chữ dịch: ở khoảng trắng, và ở giữa hai chữ Hán.</summary>
        public static List<string> NgatDong(string s, double rong, double cao) => NgatDong(s, rong, x => DoDacChu.ChieuRong(x, cao));

        /// <param name="do_">Hàm đo bề rộng một dòng, cùng đơn vị với <paramref name="rong"/>.</param>
        public static List<string> NgatDong(string s, double rong, System.Func<string, double> do_)
        {
            var kq = new List<string>();
            foreach (var doan in s.Split('\n'))
            {
                string dong = "";
                foreach (var t0 in Tu(doan))
                {
                    string t = t0;
                    if (dong.Length > 0 && do_((dong + t).TrimEnd()) > rong) { kq.Add(dong.TrimEnd()); dong = ""; }
                    if (dong.Length == 0) t = t.TrimStart();
                    while (do_(t.TrimEnd()) > rong && t.TrimEnd().Length > 1)
                    {
                        int k = t.Length - 1;
                        while (k > 1 && do_(t.Substring(0, k)) > rong) k--;
                        kq.Add(t.Substring(0, k)); t = t.Substring(k);
                    }
                    dong += t;
                }
                if (dong.Trim().Length > 0) kq.Add(dong.TrimEnd());
            }
            return kq;
        }

        private static bool ChuHan(char c) => NgonNgu.LaChuVuong(c) && !(c >= '\u1100' && c <= '\u11FF') && !(c >= '\uAC00' && c <= '\uD7A3');
        private const string KhongDauDong = "，。；：、）】》％！？,.;:)]%", KhongCuoiDong = "（【《([";

        /// <summary>Các mảnh không được cắt đôi, nối lại đúng bằng câu gốc.</summary>
        private static List<string> Tu(string s)
        {
            var kq = new List<string>(); int tu = 0;
            for (int i = 1; i < s.Length; i++)
            {
                char a = s[i - 1], b = s[i];
                bool cat = a == ' ' && b != ' ' || (ChuHan(a) || ChuHan(b)) && a != ' ' && b != ' ';
                if (cat && (KhongDauDong.IndexOf(b) >= 0 || KhongCuoiDong.IndexOf(a) >= 0)) cat = false;
                if (cat) { kq.Add(s.Substring(tu, i - tu)); tu = i; }
            }
            if (tu < s.Length) kq.Add(s.Substring(tu));
            return kq;
        }
    }
}
