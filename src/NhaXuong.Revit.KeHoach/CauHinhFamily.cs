using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Một ứng viên family cho một nhóm: tìm theo tên family (đã nạp trong dự án) hoặc tên tệp .rfa (trong thư mục family công ty / thư viện Revit).</summary>
    public sealed class UngVienFamily
    {
        /// <summary>Tên family trong Revit (bỏ trống = lấy theo tên tệp).</summary>
        public string Family { get; set; } = "";
        /// <summary>Tên tệp .rfa (không cần đường dẫn) hoặc đường dẫn tuyệt đối.</summary>
        public string Tep { get; set; } = "";
        /// <summary>Tên tham số của family cho từng khoá kích thước (h, b, tw, tf, d, t, c, rong, dai, day, cao). Thiếu khoá thì dùng <see cref="CauHinhFamily.ThamSoMacDinh"/>.</summary>
        public Dictionary<string, List<string>> ThamSo { get; set; } = new();
        /// <summary>Ghi chú nguồn (công ty / thư viện Revit).</summary>
        public string Nguon { get; set; } = "";
        /// <summary>Tìm tệp theo đường dẫn chứa đủ các cụm này (không phân biệt hoa thường), vd ["\Doors\", "Double"]:
        /// dùng khi tên tệp thư viện đổi theo phiên bản Revit. Chọn tệp tên ngắn nhất trong số khớp.</summary>
        public List<string> TimTheo { get; set; } = new();
        /// <summary>Góc xoay thêm (độ) khi family đặt chiều cao tiết diện khác quy ước NX (cột: h theo Y ở góc 0; dầm: bụng đứng).</summary>
        public double XoayThem { get; set; }
        public string TenHienThi => !string.IsNullOrWhiteSpace(Family) ? Family : Path.GetFileNameWithoutExtension(Tep);
    }

    /// <summary>Cấu hình chọn family cho add-in Revit: thứ tự ưu tiên family công ty → thư viện Revit → family đã nạp cùng loại → hình khối DirectShape.
    /// Mặc định nhúng trong <c>CauHinh/nhaxuong_revit.json</c>; công ty thay bằng tệp cùng tên đặt cạnh add-in hoặc trong %APPDATA%\NhaXuong.</summary>
    public sealed class CauHinhFamily
    {
        public string GhiChu { get; set; } = "";
        /// <summary>Thư mục chứa family công ty (.rfa), tìm đệ quy. Được ưu tiên trước thư viện Revit.</summary>
        public List<string> ThuMucFamilyCongTy { get; set; } = new();
        /// <summary>Thư mục thư viện Revit (tìm đệ quy). Thêm thư mục thư viện của Revit (Options → File Locations) nếu khác mặc định.</summary>
        public List<string> ThuMucThuVienRevit { get; set; } = new();
        public Dictionary<NhomFamily, List<UngVienFamily>> Family { get; set; } = new();
        /// <summary>Tên tham số thường gặp cho từng khoá kích thước, thử lần lượt (không phân biệt hoa thường).</summary>
        public Dictionary<string, List<string>> ThamSoMacDinh { get; set; } = new();
        /// <summary>Loại hệ thống công ty dùng thay loại NX tự tạo: tên loại NX → tên loại có sẵn trong dự án/template (tường, sàn, mái).</summary>
        public Dictionary<string, string> LoaiHeThongCongTy { get; set; } = new();
        /// <summary>Cho phép dùng bất kỳ family đã nạp cùng nhóm (category) nếu có đủ tham số kích thước.</summary>
        public bool DungFamilyDaNapCungLoai { get; set; } = true;
        /// <summary>Không có family phù hợp: dựng hình khối DirectShape đúng tiết diện, đúng category (true) hay bỏ qua (false).</summary>
        public bool HinhKhoiDuPhong { get; set; } = true;
        /// <summary>Màu vật liệu NX (R, G, B) theo tên vật liệu.</summary>
        public Dictionary<string, int[]> MauVatLieu { get; set; } = new();

        private static readonly JsonSerializerOptions Tc = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true, PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() },
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        public static CauHinhFamily MacDinh()
        {
            using var s = typeof(CauHinhFamily).GetTypeInfo().Assembly.GetManifestResourceStream("NhaXuong.Revit.KeHoach.CauHinh.nhaxuong_revit.json")!;
            using var r = new StreamReader(s);
            return Doc(r.ReadToEnd());
        }

        public static CauHinhFamily Doc(string json) => JsonSerializer.Deserialize<CauHinhFamily>(json, Tc)!;
        public static CauHinhFamily DocTep(string duongDan) => Doc(File.ReadAllText(duongDan));
        public string Ghi() => JsonSerializer.Serialize(this, Tc);

        /// <summary>Danh sách tên tham số thử cho một khoá: của ứng viên trước, rồi mặc định.</summary>
        public IEnumerable<string> TenThamSo(UngVienFamily? uv, string khoa)
        {
            if (uv != null && uv.ThamSo.TryGetValue(khoa, out var a)) foreach (var x in a) yield return x;
            if (ThamSoMacDinh.TryGetValue(khoa, out var b)) foreach (var x in b) yield return x;
        }
    }

    /// <summary>Danh mục (category) Revit tương ứng nhóm family.</summary>
    public enum DanhMucRevit { CotKetCau, KhungKetCau, MongKetCau, Cua, CuaSo, ThietBiVeSinh }

    /// <summary>Logic chọn family thuần (không gọi Revit API) để kiểm thử: khoá bắt buộc theo nhóm, ánh xạ tên tham số, thứ tự ứng viên.</summary>
    public static class ChonFamily
    {
        public static DanhMucRevit DanhMuc(NhomFamily n) => n switch
        {
            NhomFamily.CotThepI or NhomFamily.CotBtct or NhomFamily.CocTron => DanhMucRevit.CotKetCau,
            NhomFamily.MongDon => DanhMucRevit.MongKetCau,
            NhomFamily.XiBet or NhomFamily.TieuNam or NhomFamily.Lavabo => DanhMucRevit.ThietBiVeSinh,
            NhomFamily.CuaSo or NhomFamily.Louver => DanhMucRevit.CuaSo,
            NhomFamily.CuaCuon or NhomFamily.CuaTruot or NhomFamily.CuaDi1Canh or NhomFamily.CuaDi2Canh or NhomFamily.CuaThoatHiem => DanhMucRevit.Cua,
            _ => DanhMucRevit.KhungKetCau,
        };

        /// <summary>Khoá kích thước family phải có để dựng đúng kích thước loại.</summary>
        public static IReadOnlyList<string> KhoaBatBuoc(NhomFamily n) => n switch
        {
            NhomFamily.CotThepI or NhomFamily.DamThepI => new[] { "h", "b", "tw", "tf" },
            NhomFamily.CotBtct or NhomFamily.DamBtct => new[] { "b", "h" },
            NhomFamily.XaGoC or NhomFamily.XaGoZ => new[] { "h", "b", "t" },
            NhomFamily.ThanhTron => new[] { "d" },
            NhomFamily.Ong or NhomFamily.CocTron => new[] { "d", "t" },
            NhomFamily.ThepGoc => new[] { "h", "b", "t" },
            NhomFamily.MongDon => new[] { "rong", "dai", "day" },
            // Thiết bị vệ sinh: family thư viện không có kích thước tham số, dùng nguyên kích thước family.
            NhomFamily.XiBet or NhomFamily.TieuNam or NhomFamily.Lavabo => Array.Empty<string>(),
            _ => new[] { "rong", "cao" },
        };

        /// <summary>Khoá tuỳ chọn: đặt nếu family có (mép gấp xà gồ C/Z).</summary>
        public static IReadOnlyList<string> KhoaTuyChon(NhomFamily n) => n is NhomFamily.XaGoC or NhomFamily.XaGoZ ? new[] { "c", "tf" } : Array.Empty<string>();

        /// <summary>Ánh xạ khoá → tên tham số có trong family (so khớp không phân biệt hoa thường). Trả null nếu thiếu khoá bắt buộc.</summary>
        public static Dictionary<string, string>? AnhXaThamSo(CauHinhFamily ch, UngVienFamily? uv, NhomFamily nhom, IEnumerable<string> thamSoFamily, List<string>? thieu = null)
        {
            var co = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in thamSoFamily) if (!co.ContainsKey(t)) co[t] = t;
            var kq = new Dictionary<string, string>();
            foreach (var khoa in KhoaBatBuoc(nhom).Concat(KhoaTuyChon(nhom)))
            {
                var ten = ch.TenThamSo(uv, khoa).FirstOrDefault(x => co.ContainsKey(x));
                if (ten != null) kq[khoa] = co[ten];
                else if (KhoaBatBuoc(nhom).Contains(khoa)) thieu?.Add(khoa);
            }
            return KhoaBatBuoc(nhom).All(kq.ContainsKey) ? kq : null;
        }

        /// <summary>Ánh xạ các khoá tìm được (bỏ qua khoá thiếu) — dùng cho cửa: family vẫn dùng được, kích thước thiếu giữ mặc định.</summary>
        public static Dictionary<string, string> AnhXaMotPhan(CauHinhFamily ch, UngVienFamily? uv, NhomFamily nhom, IEnumerable<string> thamSoFamily)
        {
            var co = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in thamSoFamily) if (!co.ContainsKey(t)) co[t] = t;
            var kq = new Dictionary<string, string>();
            foreach (var khoa in KhoaBatBuoc(nhom).Concat(KhoaTuyChon(nhom)))
            {
                var ten = ch.TenThamSo(uv, khoa).FirstOrDefault(x => co.ContainsKey(x));
                if (ten != null) kq[khoa] = co[ten];
            }
            return kq;
        }

        /// <summary>Tên tham số gần đúng cho rộng / cao cửa khi family đặt tên khác danh sách (vd "Door Width", "Opening Height"):
        /// tên chứa width / rộng (height / cao), bỏ các tham số khung, bậu, đầu cửa.</summary>
        public static string? ThamSoGanDung(IEnumerable<string> thamSo, string khoa)
        {
            string[] co = khoa == "rong" ? new[] { "width", "rộng" } : khoa == "cao" ? new[] { "height", "cao" } : Array.Empty<string>();
            string[] bo = { "frame", "trim", "jamb", "sill", "head", "casing", "khung", "bậu", "offset", "thickness", "depth", "panel", "glass", "kính" };
            return thamSo.Where(t => co.Any(c => t.IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0) && !bo.Any(b => t.IndexOf(b, StringComparison.OrdinalIgnoreCase) >= 0))
                .OrderBy(t => t.Length).FirstOrDefault();
        }

        /// <summary>Ứng viên theo thứ tự cấu hình (family công ty đứng trước trong tệp cấu hình).</summary>
        public static IReadOnlyList<UngVienFamily> UngVien(CauHinhFamily ch, NhomFamily n) =>
            ch.Family.TryGetValue(n, out var ds) ? ds : (IReadOnlyList<UngVienFamily>)Array.Empty<UngVienFamily>();

        /// <summary>Ứng viên có khớp family tên <paramref name="tenFamily"/> (theo tên family hoặc tên tệp) không.</summary>
        public static bool Khop(UngVienFamily uv, string tenFamily)
        {
            string a = uv.TenHienThi.Trim();
            return a.Length > 0 && string.Equals(a, tenFamily.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Tìm tệp .rfa của ứng viên trong danh sách tệp đã quét (theo tên tệp, không phân biệt hoa thường); đường dẫn tuyệt đối thì dùng thẳng.</summary>
        public static string? TimTep(UngVienFamily uv, IEnumerable<string> tepDaQuet)
        {
            if (!string.IsNullOrWhiteSpace(uv.Tep))
            {
                if (Path.IsPathRooted(uv.Tep)) return uv.Tep;
                string ten = uv.Tep.EndsWith(".rfa", StringComparison.OrdinalIgnoreCase) ? uv.Tep : uv.Tep + ".rfa";
                var f = tepDaQuet.FirstOrDefault(x => string.Equals(TenTep(x), ten, StringComparison.OrdinalIgnoreCase));
                if (f != null) return f;
            }
            if (uv.TimTheo.Count == 0) return null;
            string Chuan(string x) => x.Replace('/', '\\');
            var cum = uv.TimTheo.Select(Chuan).ToList();
            // Ưu tiên thư viện metric (English\US), tệp hệ Anh (English-Imperial) xếp sau.
            return tepDaQuet.Where(x => cum.All(c => Chuan(x).IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0))
                .OrderBy(x => x.IndexOf("Imperial", StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : 0).ThenBy(x => TenTep(x).Length).ThenBy(x => x, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
        }

        /// <summary>Nhóm được phép lấy "family đã nạp bất kỳ cùng category": chỉ cột / dầm I, chữ nhật và móng (tránh thanh tròn lấy nhầm thép chữ C có tham số d).</summary>
        public static bool ChoPhepFamilyDaNap(NhomFamily n) =>
            n is NhomFamily.CotThepI or NhomFamily.DamThepI or NhomFamily.CotBtct or NhomFamily.DamBtct or NhomFamily.MongDon;

        /// <summary>Tên tệp sau dấu phân cách cuối ('\' hoặc '/'), không phụ thuộc hệ điều hành chạy kiểm thử.</summary>
        public static string TenTep(string duong)
        {
            int i = Math.Max(duong.LastIndexOf('\\'), duong.LastIndexOf('/'));
            return i < 0 ? duong : duong.Substring(i + 1);
        }
    }
}
