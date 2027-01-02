using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using NhaXuong.Core.MoHinh3D;

namespace NhaXuong.SketchUp
{
    /// <summary>Mẫu xe, cây có hình thật, mỗi mẫu một tệp GLB nhúng sẵn (mét, y hướng lên, gốc ở mặt đất giữa mẫu, đầu xe hướng +x). Trang quay video đọc thẳng tệp;
    /// SketchUp và .dae lấy hình qua <see cref="Doc"/>. Nguồn, giấy phép: mau/NGUON.md.</summary>
    public static class MauXeCay
    {
        /// <summary>Ảnh vân nằm trong các tệp mẫu cây.</summary>
        internal const string VanVo = "vo_cay", VanLa = "la_cay";

        public static bool LaVanMau(string van) => van is VanVo or VanLa;

        /// <summary>Nội dung tệp GLB; null = không có mẫu này.</summary>
        public static byte[]? Tep(string ma)
        {
            using var s = typeof(MauXeCay).Assembly.GetManifestResourceStream($"NhaXuong.SketchUp.mau.{ma}.glb");
            if (s == null) return null;
            using var m = new MemoryStream(); s.CopyTo(m);
            return m.ToArray();
        }

        /// <summary>Các khối của mẫu theo hệ mô hình (mm, z hướng lên, đầu xe theo +x) kèm màu 0–255 của vật liệu. Lá là mặt bốn đỉnh, còn lại là tam giác.</summary>
        internal static List<(string Vai, (int R, int G, int B) Mau, List<MatSk> Mat)> Doc(string ma)
        {
            var g = new Glb(ma); var kq = new List<(string, (int, int, int), List<MatSk>)>();
            foreach (var p in g.Json.GetProperty("meshes")[0].GetProperty("primitives").EnumerateArray())
            {
                var vl = g.Json.GetProperty("materials")[p.GetProperty("material").GetInt32()]; string vai = vl.GetProperty("name").GetString()!;
                var (d0, n, _) = g.Vung(p.GetProperty("attributes").GetProperty("POSITION").GetInt32()); var (i0, soI, kieu) = g.Vung(p.GetProperty("indices").GetInt32());
                var dinh = Enumerable.Range(0, n).Select(i => { float T(int k) => BitConverter.ToSingle(g.Tep, d0 + 12 * i + 4 * k); return new Diem3(Mm(T(0)), Mm(-T(2)), Mm(T(1))); }).ToArray();
                int So(int i) => kieu == 5125 ? (int)BitConverter.ToUInt32(g.Tep, i0 + 4 * i) : BitConverter.ToUInt16(g.Tep, i0 + 2 * i);
                var mat = new List<MatSk>();
                if (vai == "la")
                    // Bốn đỉnh theo thứ tự góc ảnh: trên trái, dưới trái, dưới phải, trên phải. Tính lại đỉnh cuối cho mặt phẳng tuyệt đối sau khi làm tròn.
                    for (int i = 0; i + 3 < n; i += 4) mat.Add(new MatSk { Vong = new List<Diem3> { dinh[i], dinh[i + 1], dinh[i + 2], dinh[i] + (dinh[i + 2] - dinh[i + 1]) } });
                else
                    for (int i = 0; i + 2 < soI; i += 3)
                    {
                        var (a, b, c) = (dinh[So(i)], dinh[So(i + 1)], dinh[So(i + 2)]);
                        // Tam giác quá nhỏ hoặc dẹt: SketchUp không dựng được.
                        if ((b - a).Cheo(c - a).DoDai > 4) mat.Add(new MatSk { Vong = new List<Diem3> { a, b, c } });
                    }
                var mau = vl.GetProperty("pbrMetallicRoughness").TryGetProperty("baseColorFactor", out var q) ? q.EnumerateArray().Take(3).Select(x => Mau(x.GetDouble())).ToArray() : new[] { 86, 122, 48 };
                kq.Add((vai, (mau[0], mau[1], mau[2]), mat));
            }
            return kq;
        }

        /// <summary>Ảnh vỏ cây (.jpg) hoặc ảnh lá nền trong (.png).</summary>
        internal static byte[] Anh(string van)
        {
            var g = new Glb("cay_bong_1"); var a = g.Json.GetProperty("images")[van == VanVo ? 0 : 1];
            var (d, l) = g.Khuc(a.GetProperty("bufferView").GetInt32()); var kq = new byte[l]; Array.Copy(g.Tep, d, kq, 0, l);
            return kq;
        }

        private static double Mm(double m) { double v = Math.Round(m * 1000); return v == 0 ? 0 : v; }
        private static int Mau(double c) => (int)Math.Round(255 * (c <= 0.0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1 / 2.4) - 0.055));

        private sealed class Glb
        {
            public byte[] Tep { get; }
            public JsonElement Json { get; }
            private readonly int _bin;

            public Glb(string ma)
            {
                Tep = MauXeCay.Tep(ma) ?? throw new InvalidOperationException($"Thiếu mẫu {ma}.");
                int dai = BitConverter.ToInt32(Tep, 12); _bin = 20 + dai + 8;
                using var d = JsonDocument.Parse(Encoding.UTF8.GetString(Tep, 20, dai)); Json = d.RootElement.Clone();
            }

            private static int So(JsonElement e, string ten) => e.TryGetProperty(ten, out var v) ? v.GetInt32() : 0;
            public (int Dau, int Dai) Khuc(int i) { var v = Json.GetProperty("bufferViews")[i]; return (_bin + So(v, "byteOffset"), So(v, "byteLength")); }
            public (int Dau, int So, int Kieu) Vung(int i) { var a = Json.GetProperty("accessors")[i]; return (Khuc(So(a, "bufferView")).Dau + So(a, "byteOffset"), So(a, "count"), So(a, "componentType")); }
        }
    }
}
