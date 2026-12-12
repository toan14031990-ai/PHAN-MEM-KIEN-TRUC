using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Đọc/ghi kế hoạch dựng dạng JSON (để soát, hoặc để add-in dựng lại đúng kế hoạch đã soát).</summary>
    public static class LuuKeHoach
    {
        public static readonly JsonSerializerOptions TuyChon = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true, PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() },
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        /// <summary>Khoá nhận dạng tệp kế hoạch (khác tệp mô hình có "schemaVersion").</summary>
        public const string KhoaNhanDang = "keHoachRevit";

        public static string Ghi(KeHoachRevit k)
        {
            var obj = new BocKeHoach { KeHoachRevit = k };
            return JsonSerializer.Serialize(obj, TuyChon);
        }

        public static KeHoachRevit Doc(string json) => JsonSerializer.Deserialize<BocKeHoach>(json, TuyChon)!.KeHoachRevit;

        public static void GhiTep(KeHoachRevit k, string duongDan) => File.WriteAllText(duongDan, Ghi(k));

        /// <summary>Tệp JSON là kế hoạch dựng (true) hay mô hình công trình (false).</summary>
        public static bool LaTepKeHoach(string json)
        {
            try
            {
                using var d = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                return d.RootElement.ValueKind == JsonValueKind.Object && d.RootElement.TryGetProperty(KhoaNhanDang, out _);
            }
            catch (JsonException) { return false; }
        }

        private sealed class BocKeHoach
        {
            public KeHoachRevit KeHoachRevit { get; set; } = new();
        }
    }
}
