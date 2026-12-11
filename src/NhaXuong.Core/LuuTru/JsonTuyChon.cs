using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NhaXuong.Core.LuuTru
{
    /// <summary>Tuỳ chọn JSON dùng chung: tên thuộc tính camelCase, enum dạng chuỗi, giữ nguyên chữ tiếng Việt.</summary>
    public static class JsonTuyChon
    {
        public static readonly JsonSerializerOptions MacDinh = Tao();

        private static JsonSerializerOptions Tao()
        {
            var o = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            o.Converters.Add(new JsonStringEnumConverter());
            return o;
        }

        public static T Doc<T>(string json) => JsonSerializer.Deserialize<T>(json, MacDinh)!;
        public static string Ghi<T>(T obj) => JsonSerializer.Serialize(obj, MacDinh);
    }
}
