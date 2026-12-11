using System;
using System.Text;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Quy tắc đặt tên trục: trục ngang 1, 2, 3…; trục dọc A, B, C… (bỏ I và O để khỏi nhầm với số 1 và 0);
    /// trục phụ: 1a, 1b… sau trục ngang; A', A''… sau trục dọc.</summary>
    public static class DatTenTruc
    {
        /// <summary>Bảng chữ dùng cho trục dọc: 24 chữ cái Latin, bỏ I và O.</summary>
        public const string BangChu = "ABCDEFGHJKLMNPQRSTUVWXYZ";

        public static string TrucNgang(int chiSo)
        {
            if (chiSo < 0) throw new ArgumentOutOfRangeException(nameof(chiSo));
            return (chiSo + 1).ToString();
        }

        /// <summary>Tên trục dọc theo chỉ số từ 0: A…Z (bỏ I, O), sau đó AA, AB…</summary>
        public static string TrucDoc(int chiSo)
        {
            if (chiSo < 0) throw new ArgumentOutOfRangeException(nameof(chiSo));
            int n = BangChu.Length;
            var sb = new StringBuilder();
            int k = chiSo;
            do
            {
                sb.Insert(0, BangChu[k % n]);
                k = k / n - 1;
            } while (k >= 0);
            return sb.ToString();
        }

        /// <summary>Tên trục phụ thứ <paramref name="thuTu"/> (đếm từ 1) sau trục ngang chính: 1a, 1b…</summary>
        public static string TrucPhuNgang(string trucChinh, int thuTu)
        {
            if (thuTu < 1 || thuTu > 26) throw new ArgumentOutOfRangeException(nameof(thuTu));
            return trucChinh + (char)('a' + thuTu - 1);
        }

        /// <summary>Tên trục phụ thứ <paramref name="thuTu"/> (đếm từ 1) sau trục dọc chính: A', A''…</summary>
        public static string TrucPhuDoc(string trucChinh, int thuTu)
        {
            if (thuTu < 1) throw new ArgumentOutOfRangeException(nameof(thuTu));
            return trucChinh + new string('\'', thuTu);
        }
    }
}
