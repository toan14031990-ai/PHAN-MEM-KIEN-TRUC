using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace NhaXuong.SketchUp
{
    /// <summary>Bộ màu của mô hình SketchUp, đọc từ phoi_mau.json; tệp riêng của người dùng chỉ cần ghi các màu muốn đổi.</summary>
    public sealed class PhoiMau
    {
        private readonly Dictionary<string, (int R, int G, int B)> _mau = new();

        public (int R, int G, int B) this[string khoa] => _mau.TryGetValue(khoa, out var m) ? m : throw new ArgumentException($"Bộ phối màu không có màu '{khoa}'.");

        public static PhoiMau MacDinh()
        {
            using var s = typeof(PhoiMau).Assembly.GetManifestResourceStream("NhaXuong.SketchUp.phoi_mau.json") ?? throw new InvalidOperationException("Thiếu phoi_mau.json.");
            using var r = new StreamReader(s);
            var p = new PhoiMau(); p.Nap(r.ReadToEnd(), false);
            return p;
        }

        /// <summary>Bộ mặc định, thay bằng các màu ghi trong tệp.</summary>
        public static PhoiMau DocTep(string tep) { var p = MacDinh(); p.Nap(File.ReadAllText(tep), true); return p; }

        private void Nap(string json, bool chiKhoaDaCo)
        {
            JsonDocument d;
            try { d = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true }); }
            catch (JsonException ex) { throw new InvalidDataException("Tệp phối màu không đúng dạng JSON: " + ex.Message, ex); }
            using (d)
            {
                if (d.RootElement.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Tệp phối màu phải là một đối tượng JSON.");
                foreach (var o in d.RootElement.EnumerateObject())
                {
                    if (o.Name is "ghiChu" or "tenBo" or "xeTai") continue; // xeTai: màu của xe tải bản cũ, tệp phối màu của người dùng có thể còn ghi
                    if (chiKhoaDaCo && !_mau.ContainsKey(o.Name)) throw new InvalidDataException($"Phối màu: không có mục '{o.Name}'. Các mục: {string.Join(", ", _mau.Keys)}.");
                    string v = o.Value.ValueKind == JsonValueKind.String ? o.Value.GetString()! : "";
                    if (v.Length != 7 || v[0] != '#' || !int.TryParse(v.Substring(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int m))
                        throw new InvalidDataException($"Phối màu '{o.Name}': màu phải ghi dạng #RRGGBB.");
                    _mau[o.Name] = (m >> 16, m >> 8 & 255, m & 255);
                }
            }
        }
    }
}
