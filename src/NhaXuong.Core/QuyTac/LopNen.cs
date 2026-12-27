using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace NhaXuong.Core.QuyTac
{
    public enum VatLieuNen { BeTong, Lot, Cat, Dat, Khac }

    /// <summary>Một lớp cấu tạo nền đọc từ dòng mô tả ("Bê tông nền B20 dày 200…"): vật liệu để tô, chiều dày mm (0 = lớp mỏng, không vẽ bề dày).</summary>
    public sealed record LopNen(string MoTa, VatLieuNen VatLieu, double Day)
    {
        /// <summary>Lớp cát đắp không ghi tổng chiều dày: lấy 300 như phần dự toán.</summary>
        public const double CatMacDinh = 300;

        private static readonly Regex RxDay = new(@"d[àa]y\s*(\d+(?:[.,]\d+)?)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static LopNen Doc(string moTa)
        {
            var s = moTa.ToLowerInvariant();
            var m = RxDay.Match(s);
            double? day = m.Success ? double.Parse(m.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture) : null;
            if (s.Contains("bê tông lót") || s.Contains("bê tông gạch vỡ")) return new(moTa, VatLieuNen.Lot, day ?? 100);
            if (s.Contains("bê tông") || s.Contains("be tong")) return new(moTa, VatLieuNen.BeTong, day ?? 200);
            if (s.Contains("nilon") || s.Contains("ni lon")) return new(moTa, VatLieuNen.Khac, 0);
            if (s.Contains("đá dăm") || s.Contains("cấp phối") || s.Contains("base")) return new(moTa, VatLieuNen.Lot, day ?? 150);
            if (s.Contains("cát")) return new(moTa, VatLieuNen.Cat, day ?? CatMacDinh);
            if (s.Contains("đất")) return new(moTa, VatLieuNen.Dat, 0);
            return new(moTa, VatLieuNen.Khac, day ?? 0);
        }

        public static List<LopNen> Doc(IEnumerable<string> cauTao) => cauTao.Select(Doc).ToList();
    }
}
