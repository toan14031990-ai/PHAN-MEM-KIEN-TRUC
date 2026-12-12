using System;
using System.IO;
using System.Text.Json;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Khai báo riêng cho thiết kế BTCT và móng (mục <c>thietKeBtct</c> của tệp mô hình; Core bỏ qua mục này).</summary>
    public sealed class KhaiBaoBtct
    {
        /// <summary>Cấp bê tông khung/dầm/sàn; bỏ trống lấy theo cấu hình kết cấu (ket_cau.json – nguồn E của bộ giải).</summary>
        public string? CapBeTong { get; set; }
        public string? CapBeTongMong { get; set; }
        public string? ThepDoc { get; set; }
        public string? ThepDai { get; set; }
        public DiaChatBtct? DiaChat { get; set; }
        /// <summary>Số vòng lặp chọn tiết diện – giải lại khung tối đa.</summary>
        public int? SoVongLap { get; set; }

        public static KhaiBaoBtct DocTuMoHinh(string tep)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(tep), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            foreach (var p in doc.RootElement.EnumerateObject())
                if (string.Equals(p.Name, "thietKeBtct", StringComparison.OrdinalIgnoreCase))
                    return JsonTuyChon.Doc<KhaiBaoBtct>(p.Value.GetRawText());
            return new KhaiBaoBtct();
        }
    }

    public sealed class DiaChatBtct
    {
        /// <summary>Mô đun biến dạng của đất nền dưới đáy móng E0, kPa.</summary>
        public double? ModunBienDang { get; set; }
        /// <summary>Trọng lượng riêng đất γ, kN/m³.</summary>
        public double? TrongLuongRieng { get; set; }
    }
}
