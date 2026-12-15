using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Tên phần mềm và thông tin liên hệ hiện trên dải tên và thanh tiêu đề.
    /// Đọc từ tệp thuong_hieu.json đặt cạnh CapPhep.exe (không để trong mã nguồn để không lộ số điện thoại):
    /// { "ten": "Phần mềm cấp phép xây dựng", "lienHe": "Họ tên – ĐT: …" }
    /// </summary>
    internal sealed class ThuongHieu
    {
        [JsonPropertyName("ten")] public string Ten { get; set; } = "Phần mềm cấp phép xây dựng";
        [JsonPropertyName("lienHe")] public string LienHe { get; set; } = "";

        public static ThuongHieu Doc()
        {
            try
            {
                var p = Path.Combine(AppContext.BaseDirectory, "thuong_hieu.json");
                if (File.Exists(p))
                {
                    var t = JsonSerializer.Deserialize<ThuongHieu>(File.ReadAllText(p), new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                    if (t != null && !string.IsNullOrWhiteSpace(t.Ten)) { t.LienHe ??= ""; return t; }
                }
            }
            catch (Exception) { }
            return new ThuongHieu();
        }
    }
}
