using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.LuuTru
{
    public sealed class KetQuaDoc
    {
        public CongTrinh? CongTrinh { get; init; }
        public DanhSachThongBao ThongBao { get; init; } = new();
    }

    /// <summary>Đọc/ghi mô hình công trình dạng JSON có số phiên bản schema.</summary>
    public static class DocGhiMoHinh
    {
        public static KetQuaDoc DocTep(string duongDan) => DocChuoi(File.ReadAllText(duongDan));

        public static KetQuaDoc DocChuoi(string json)
        {
            var tb = new DanhSachThongBao();
            // Kiểm tra phiên bản schema trước để báo lỗi rõ nếu tệp quá mới/quá cũ.
            try
            {
                using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                {
                    tb.Loi("$", "Tệp mô hình phải là một đối tượng JSON { ... }.");
                    return new KetQuaDoc { ThongBao = tb };
                }
                if (!doc.RootElement.TryGetProperty("schemaVersion", out var sv) || sv.ValueKind != JsonValueKind.String)
                    tb.Loi("schemaVersion", $"Thiếu số phiên bản schema. Hãy thêm \"schemaVersion\": \"{PhienBanSchema.HienTai}\".");
                else if (!PhienBanSchema.HoTro.Contains(sv.GetString()))
                    tb.Loi("schemaVersion", $"Phiên bản schema '{sv.GetString()}' chưa được hỗ trợ. Các phiên bản hỗ trợ: {string.Join(", ", PhienBanSchema.HoTro)}.");
            }
            catch (JsonException ex)
            {
                tb.Loi("", $"Tệp JSON sai cú pháp ở dòng {ex.LineNumber + 1}, cột {ex.BytePositionInLine + 1}. Kiểm tra dấu phẩy, ngoặc và dấu nháy.");
                return new KetQuaDoc { ThongBao = tb };
            }
            if (tb.CoLoi) return new KetQuaDoc { ThongBao = tb };

            try
            {
                var ct = JsonSerializer.Deserialize<CongTrinh>(json, JsonTuyChon.MacDinh);
                if (ct == null) { tb.Loi("$", "Tệp mô hình rỗng."); return new KetQuaDoc { ThongBao = tb }; }
                NangPhienBan(ct);
                return new KetQuaDoc { CongTrinh = ct, ThongBao = tb };
            }
            catch (JsonException ex)
            {
                var duong = ChuanHoaDuongDan(ex.Path);
                tb.Loi(duong, MoTaKieuMongDoi(ex.Path) + (ex.LineNumber is long d ? $" (dòng {d + 1})" : ""));
                return new KetQuaDoc { ThongBao = tb };
            }
        }

        /// <summary>Đến 1.5, ô dạng mái để trống nghĩa là mỗi nhịp một nóc khi nhà nhiều nhịp rộng hơn 36 m; từ 1.6 để trống là một nóc giữa nhà.
        /// Ghi rõ dạng mái cũ vào mô hình để tệp đã lưu (có thể đã tính kết cấu theo mái đó) không đổi hình khi mở lại.</summary>
        private static void NangPhienBan(CongTrinh ct)
        {
            if (ct.SchemaVersion == PhienBanSchema.HienTai) return;
            ct.SchemaVersion = PhienBanSchema.HienTai;
            var k = ct.KhoiNha;
            if (k == null || ct.KienTruc?.Mai?.Dang != null) return;
            double rong = k.Nhip is { Count: > 0 } ? k.Nhip.Sum() : (k.ChieuRong ?? 0) - (k.BaoChe?.TinhPhuBi == true ? 2 * k.BaoChe.MepNgoaiDenTruc : 0);
            // Nhà một nhịp thì "mỗi nhịp một nóc" cũng chính là một nóc.
            if (rong <= 36001 || k.Nhip is { Count: 1 }) return;
            ((ct.KienTruc ??= new KienTruc()).Mai ??= new MaiKhaiBaoKt()).Dang = DangMai.NhieuNhipMangXoiGiua;
        }

        public static void GhiTep(CongTrinh ct, string duongDan) => File.WriteAllText(duongDan, JsonTuyChon.Ghi(ct));

        internal static string ChuanHoaDuongDan(string? path) =>
            string.IsNullOrEmpty(path) ? "" : path!.StartsWith("$.") ? path.Substring(2) : path.TrimStart('$');

        /// <summary>Lần theo đường dẫn JSON trong kiểu CongTrinh để nói rõ ô đó cần kiểu dữ liệu gì.</summary>
        private static string MoTaKieuMongDoi(string? path)
        {
            var kieu = TimKieu(path);
            if (kieu == null) return "Giá trị không đúng kiểu dữ liệu.";
            kieu = Nullable.GetUnderlyingType(kieu) ?? kieu;
            if (kieu.IsEnum) return "Giá trị không hợp lệ. Chỉ chấp nhận: " + string.Join(", ", Enum.GetNames(kieu)) + ".";
            if (kieu == typeof(double) || kieu == typeof(int)) return "Ô này phải là một số (không đặt trong dấu nháy, dùng dấu chấm thập phân).";
            if (kieu == typeof(bool)) return "Ô này phải là true hoặc false.";
            if (kieu == typeof(string)) return "Ô này phải là chuỗi chữ đặt trong dấu nháy.";
            if (typeof(IEnumerable).IsAssignableFrom(kieu)) return "Ô này phải là một danh sách [ ... ].";
            return "Ô này phải là một đối tượng { ... }.";
        }

        private static Type? TimKieu(string? path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            Type? t = typeof(CongTrinh);
            foreach (var phan in ChuanHoaDuongDan(path).Split('.'))
            {
                if (t == null) return null;
                var ten = phan;
                int ngoac = ten.IndexOf('[');
                bool laPhanTu = ngoac >= 0;
                if (laPhanTu) ten = ten.Substring(0, ngoac);
                if (ten.Length > 0)
                {
                    var p = t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .FirstOrDefault(x => string.Equals(x.Name, ten, StringComparison.OrdinalIgnoreCase));
                    t = p?.PropertyType;
                }
                if (laPhanTu && t != null)
                {
                    t = Nullable.GetUnderlyingType(t) ?? t;
                    t = t.IsGenericType ? t.GetGenericArguments()[0] : t.GetElementType();
                }
            }
            return t;
        }
    }
}
