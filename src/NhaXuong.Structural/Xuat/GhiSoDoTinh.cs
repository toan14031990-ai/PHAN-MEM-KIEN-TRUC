using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Xuat
{
    /// <summary>Ghi sơ đồ tính + kết quả ra JSON trung lập (đơn vị kN, m): để đối chiếu bằng chương trình khác (tools/doi_chieu_pynite.py)
    /// và làm đầu vào cho xuất ETABS ở mốc sau.</summary>
    public static class GhiSoDoTinh
    {
        public static void Ghi(PhanTichNoiLuc pt, string duong)
        {
            var sd = pt.SoDo;
            using var fs = File.Create(duong);
            using var w = new Utf8JsonWriter(fs, new JsonWriterOptions { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
            w.WriteStartObject();
            w.WriteString("ten", sd.Ten);
            w.WriteString("donVi", "kN, m, rad");
            w.WriteStartArray("nut");
            foreach (var n in sd.Nut)
            {
                w.WriteStartObject();
                w.WriteNumber("so", n.So); w.WriteNumber("y", n.Y); w.WriteNumber("z", n.Z); w.WriteString("goi", n.Goi.ToString());
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteStartArray("thanh");
            foreach (var t in sd.Thanh)
            {
                w.WriteStartObject();
                w.WriteNumber("so", t.So); w.WriteString("phanTu", t.PhanTu); w.WriteNumber("dau", t.NutDau); w.WriteNumber("cuoi", t.NutCuoi);
                w.WriteNumber("E", t.TietDien.E); w.WriteNumber("A", t.TietDien.A); w.WriteNumber("I", t.TietDien.I);
                w.WriteBoolean("khopDau", t.KhopDau); w.WriteBoolean("khopCuoi", t.KhopCuoi);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteStartArray("truongHop");
            for (int c = 0; c < sd.TruongHop.Count; c++)
            {
                var th = sd.TruongHop[c];
                var kq = pt.Giai.KetQua[c];
                w.WriteStartObject();
                w.WriteString("ma", th.Ma);
                w.WriteStartArray("taiNut");
                foreach (var p in th.Nut) { w.WriteStartArray(); w.WriteNumberValue(p.Nut); w.WriteNumberValue(p.FY); w.WriteNumberValue(p.FZ); w.WriteNumberValue(p.M); w.WriteEndArray(); }
                w.WriteEndArray();
                w.WriteStartArray("taiThanh");
                foreach (var q in th.Thanh) { w.WriteStartArray(); w.WriteNumberValue(q.Thanh); w.WriteNumberValue(q.QY1); w.WriteNumberValue(q.QZ1); w.WriteNumberValue(q.QY2); w.WriteNumberValue(q.QZ2); w.WriteEndArray(); }
                w.WriteEndArray();
                w.WriteStartArray("chuyenVi");
                foreach (var v in kq.ChuyenVi) w.WriteNumberValue(v);
                w.WriteEndArray();
                w.WriteStartArray("lucDauThanh");
                foreach (var f in kq.LucDauThanh) { w.WriteStartArray(); foreach (var v in f) w.WriteNumberValue(v); w.WriteEndArray(); }
                w.WriteEndArray();
                w.WriteStartObject("phanLuc");
                foreach (var kv in kq.PhanLuc.OrderBy(k => k.Key)) { w.WriteStartArray(kv.Key.ToString()); foreach (var v in kv.Value) w.WriteNumberValue(v); w.WriteEndArray(); }
                w.WriteEndObject();
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
    }
}
