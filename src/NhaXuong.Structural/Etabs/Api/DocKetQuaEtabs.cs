using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Đọc lại kết quả do lệnh etabs-run ghi (_ETABS-KET-QUA.json, _ETABS-NOI-LUC.csv) để đưa vào thuyết minh.
    /// Chỉ nhận khi ETABS thật đã chạy và đúng mô hình đang xét: số phần mềm ghi trong tệp phải trùng lời giải hiện tại.</summary>
    public sealed class DocKetQuaEtabs
    {
        public const string DuoiKetQua = "_ETABS-KET-QUA.json", DuoiNoiLuc = "_ETABS-NOI-LUC.csv";

        public string PhienBan { get; private set; } = "";
        public string Ngay { get; private set; } = "";
        public string PhamVi { get; private set; } = "";
        public double SaiSoChuyenVi { get; private set; }
        public double SaiSoPhanLuc { get; private set; }
        public List<DongNoiLuc> NoiLuc { get; } = new();

        /// <summary>Đường dẫn kết quả ứng với tệp mô hình: thư mục etabs_run cạnh tệp, như lệnh etabs-run ghi mặc định.</summary>
        public static string DuongDanMacDinh(string tepMoHinh) =>
            Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tepMoHinh))!, "etabs_run", Path.GetFileNameWithoutExtension(tepMoHinh) + DuoiKetQua);

        /// <summary>null: không dùng được, <paramref name="lyDo"/> nói vì sao (rỗng khi chưa có tệp).</summary>
        public static DocKetQuaEtabs? Doc(string tepKetQua, IReadOnlyList<(string Ten, PhanTichNoiLuc Pt)> khung, out string lyDo)
        {
            lyDo = "";
            if (!File.Exists(tepKetQua)) return null;
            string csv = tepKetQua.Substring(0, tepKetQua.Length - DuoiKetQua.Length) + DuoiNoiLuc;
            if (!File.Exists(csv)) { lyDo = $"thiếu tệp {Path.GetFileName(csv)}"; return null; }
            var kq = new DocKetQuaEtabs();
            try
            {
                using var js = JsonDocument.Parse(File.ReadAllText(tepKetQua));
                var g = js.RootElement;
                kq.PhienBan = g.GetProperty("etabs").GetString() ?? ""; kq.Ngay = g.GetProperty("ngay").GetString() ?? ""; kq.PhamVi = g.GetProperty("phamVi").GetString() ?? "";
                var ss = g.GetProperty("soSanh");
                kq.SaiSoChuyenVi = ss.GetProperty("chuyenViSaiSoMax").GetDouble(); kq.SaiSoPhanLuc = ss.GetProperty("phanLucSaiSoMax").GetDouble();
                foreach (var dong in File.ReadLines(csv).Skip(1).Where(d => d.Length > 0))
                {
                    var o = dong.Split(';');
                    double S(int i) => double.Parse(o[i], NumberStyles.Float, CultureInfo.InvariantCulture);
                    kq.NoiLuc.Add(new DongNoiLuc(o[0], o[1], o[2], int.Parse(o[3], CultureInfo.InvariantCulture), o[4], o[5], S(6), S(7), S(8), S(9), S(10), S(11), S(12)));
                }
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or FormatException or IndexOutOfRangeException or InvalidOperationException or OverflowException)
            {
                lyDo = "tệp kết quả hỏng hoặc không đúng định dạng"; return null;
            }
            if (kq.PhienBan.IndexOf("GiaLap", StringComparison.OrdinalIgnoreCase) >= 0) { lyDo = "tệp do bộ giả lập tạo ra để chạy thử, không phải ETABS"; return null; }
            if (kq.NoiLuc.Count == 0) { lyDo = "tệp không có nội lực"; return null; }

            var theoTen = khung.ToDictionary(k => k.Ten, k => k.Pt);
            foreach (var d in kq.NoiLuc)
            {
                if (!theoTen.TryGetValue(d.Khung, out var pt) || d.Thanh2D < 0 || d.Thanh2D >= pt.SoDo.Thanh.Count || pt.SoDo.TruongHop.All(t => t.Ma != d.TruongHop)) { lyDo = KhacMoHinh; return null; }
                var nl = pt.Giai.NoiLucTai(d.TruongHop, d.Thanh2D, d.Dau == "đầu" ? 0 : pt.SoDo.ChieuDai(pt.SoDo.Thanh[d.Thanh2D]));
                bool Lech(double a, double b) => Math.Abs(a - b) > Math.Max(0.01, 1e-3 * Math.Abs(b));
                if (Lech(d.NPm, nl.N) || Lech(d.VPm, nl.V) || Lech(d.MPm, nl.M)) { lyDo = KhacMoHinh; return null; }
            }
            return kq;
        }

        private const string KhacMoHinh = "kết quả ETABS thuộc một phương án khác với phương án đang xuất";
    }
}
