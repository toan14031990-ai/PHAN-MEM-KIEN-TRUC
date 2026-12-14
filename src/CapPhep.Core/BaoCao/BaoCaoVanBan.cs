using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Encodings.Web;
using CapPhep.Core.MoHinh;

namespace CapPhep.Core.BaoCao
{
    /// <summary>Báo cáo dạng Markdown (xem nhanh, CLI) và đọc/ghi hồ sơ JSON.</summary>
    public static class BaoCaoVanBan
    {
        public static readonly JsonSerializerOptions TuyChonJson = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() },
        };

        public static HoSoDuAn DocHoSo(string duongDan) =>
            JsonSerializer.Deserialize<HoSoDuAn>(File.ReadAllText(duongDan), TuyChonJson) ?? new HoSoDuAn();

        public static void GhiHoSo(HoSoDuAn hs, string duongDan) =>
            File.WriteAllText(duongDan, JsonSerializer.Serialize(hs, TuyChonJson), new UTF8Encoding(false));

        /// <summary>Tóm tắt 1 khối: các kết luận chính.</summary>
        public static string[] TomTat(KetQuaPhanLoai kq)
        {
            var hangNha = kq.CongTrinh.Where(c => c.HangChayNo != null).Select(c => $"{c.CongTrinh.Ten}: {c.HangChayNo}{(c.HangLaGoiY ? " (gợi ý)" : "")}").ToList();
            return new[]
            {
                "Nhóm dự án: " + kq.NhomDuAn,
                "Cấp công trình: " + (kq.CapCaoNhat?.Ten() ?? "chưa xác định") + (kq.CapCongTrinhChinh != null && kq.CapCongTrinhChinh != kq.CapCaoNhat ? $" (công trình chính {kq.CapCongTrinhChinh.Value.Ten()})" : "") +
                    (kq.CongTrinh.Count > 1 ? " – từng nhà: " + string.Join("; ", kq.CongTrinh.Select(c => $"{c.CongTrinh.Ten} {c.Cap.Ten().Replace("Cấp", "cấp")}")) : ""),
                "Hạng nguy hiểm cháy nổ: " + (hangNha.Count > 0 ? string.Join("; ", hangNha) : "không phân hạng / chưa có công trình"),
                "Loại báo cáo: " + (kq.ChiLapBaoCaoKTKT ? "Báo cáo kinh tế - kỹ thuật" : "Báo cáo nghiên cứu khả thi"),
                "Thẩm định: " + (kq.ThamDinhTaiCoQuanChuyenMon ? "tại cơ quan chuyên môn về xây dựng – " + kq.CoQuanThamDinh + (kq.ThoiGianThamDinh != "" ? "; " + kq.ThoiGianThamDinh : "") : "người quyết định đầu tư tự thẩm định"),
                "Giấy phép xây dựng: " + (kq.MienGiayPhepToanDuAn ? "MIỄN (gửi thông báo khởi công)" : kq.LoaiGiayPhep + (kq.CoQuanCapPhep != "" ? " – " + kq.CoQuanCapPhep : "")),
                "Thẩm định thiết kế PCCC: " + (kq.CoCongTrinhThamDinhPccc ? "CÓ – " + string.Join(", ", kq.CongTrinh.Where(c => c.ThuocDienThamDinhPccc).Select(c => c.CongTrinh.Ten)) : "không thuộc diện"),
            };
        }

        public static string Markdown(KetQuaPhanLoai kq)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# KẾT QUẢ PHÂN LOẠI HỒ SƠ DỰ ÁN ĐẦU TƯ XÂY DỰNG");
            sb.AppendLine();
            if (kq.HoSo.TenDuAn != "") sb.AppendLine($"**{kq.HoSo.TenDuAn}**").AppendLine();
            sb.AppendLine("## Tóm tắt");
            foreach (var s in TomTat(kq)) sb.AppendLine("- " + s);
            sb.AppendLine();
            foreach (var c in kq.CanhBao) sb.AppendLine("> ⚠ " + c);
            if (kq.CanhBao.Count > 0) sb.AppendLine();
            foreach (var n in kq.Nhom)
            {
                sb.AppendLine("## " + n.Ten);
                sb.AppendLine();
                sb.AppendLine("| Nội dung | Kết quả | Căn cứ | Diễn giải |");
                sb.AppendLine("|---|---|---|---|");
                foreach (var d in n.Dong)
                    sb.AppendLine($"| {O(d.TieuDe)} | {(d.MucDo == MucDo.CanhBao ? "⚠ " : d.MucDo == MucDo.LuuY ? "ⓘ " : "")}{O(d.GiaTri)} | {O(d.CanCu)} | {O(d.GiaiThich)} |");
                sb.AppendLine();
            }
            sb.AppendLine("## Danh mục hồ sơ cần chuẩn bị");
            foreach (var d in kq.DanhMucHoSo)
                sb.AppendLine(char.IsUpper(d[0]) && d.Length > 2 && d[1] == '.' ? "\n**" + d + "**\n" : "- " + d);
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine("*Kết quả do phần mềm tự xác định để tham khảo; hạng nguy hiểm cháy nổ ghi \"gợi ý\" cần kỹ sư PCCC xác nhận. Đối chiếu văn bản hiện hành trước khi nộp hồ sơ.*");
            return sb.ToString();
        }

        private static string O(string s) => (s ?? "").Replace("|", "/").Replace("\n", "<br>");
    }
}
