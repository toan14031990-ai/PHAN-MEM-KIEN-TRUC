using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Text;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core;

namespace NhaXuong.SketchUp
{
    /// <summary>Ghi cảnh ra COLLADA 1.4.1 (File > Import của SketchUp). Mỗi khuôn là một node trong library_nodes, mỗi bản sao là một instance_node.</summary>
    public static class GhiDae
    {
        public static string Ghi(CanhSketchUp c, DateTime? thoiGian = null)
        {
            var sb = new StringBuilder();
            string tg = (thoiGian ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            sb.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<COLLADA xmlns=\"http://www.collada.org/2005/11/COLLADASchema\" version=\"1.4.1\">\n");
            sb.Append($"<asset><contributor><authoring_tool>{TenPhanMem.Ten}</authoring_tool></contributor><created>{tg}</created><modified>{tg}</modified><unit meter=\"0.001\" name=\"millimeter\"/><up_axis>Z_UP</up_axis></asset>\n");
            var vl = c.VatLieu.Values.ToList();
            var chiSo = vl.Select((v, i) => (v.Ten, i)).ToDictionary(p => p.Ten, p => p.i);
            sb.Append("<library_effects>\n");
            for (int i = 0; i < vl.Count; i++)
            {
                var v = ChoRender(vl[i]); var t = TinhChatVatLieu.Tra(v.Ten);
                // Thiếu độ bóng thì D5 lấy mặc định rất bóng, sân và đường loá trắng: mặt càng nhám phản chiếu càng yếu.
                double bong = 0.5 * (1 - t.Nham) * (1 + t.KimLoai), mu = Math.Min(200, Math.Max(1, 2 / Math.Pow(t.Nham, 4) - 2));
                sb.Append($"<effect id=\"E{i}\"><profile_COMMON><technique sid=\"COMMON\"><phong><diffuse><color>{S(v.R / 255.0)} {S(v.G / 255.0)} {S(v.B / 255.0)} 1</color></diffuse><specular><color>{S(bong)} {S(bong)} {S(bong)} 1</color></specular><shininess><float>{S(mu)}</float></shininess>");
                if (v.Duc < 1) sb.Append($"<transparent opaque=\"A_ONE\"><color>1 1 1 1</color></transparent><transparency><float>{S(v.Duc)}</float></transparency>");
                sb.Append("</phong></technique></profile_COMMON></effect>\n");
            }
            sb.Append("</library_effects>\n<library_materials>\n");
            for (int i = 0; i < vl.Count; i++) sb.Append($"<material id=\"M{i}\" name=\"{X(vl[i].Ten)}\"><instance_effect url=\"#E{i}\"/></material>\n");
            sb.Append("</library_materials>\n<library_geometries>\n");
            var khuon = c.Khuon.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i);
            foreach (var k in c.Khuon)
                for (int h = 0; h < k.Khoi.Count; h++) Khoi(sb, $"G{khuon[k]}_{h}", k.Khoi[h]);
            sb.Append("</library_geometries>\n<library_nodes>\n");
            foreach (var k in c.Khuon)
            {
                sb.Append($"<node id=\"K{khuon[k]}\" name=\"{X(k.Ten)}\">\n");
                for (int h = 0; h < k.Khoi.Count; h++)
                {
                    int m = chiSo[k.Khoi[h].VatLieu];
                    string hinh = $"<instance_geometry url=\"#G{khuon[k]}_{h}\"><bind_material><technique_common><instance_material symbol=\"VL\" target=\"#M{m}\"/></technique_common></bind_material></instance_geometry>";
                    // Khuôn một khối để hình ngay trong component; nhiều khối thì mỗi khối một node con.
                    sb.Append(k.Khoi.Count == 1 && k.Con.Count == 0 ? hinh + "\n" : $"<node id=\"K{khuon[k]}_{h}\" name=\"{X(k.Khoi[h].Ten)}\">{hinh}</node>\n");
                }
                for (int i = 0; i < k.Con.Count; i++) BanSao(sb, $"K{khuon[k]}c{i}", k.Con[i], khuon[k.Con[i].Khuon]);
                sb.Append("</node>\n");
            }
            sb.Append($"</library_nodes>\n<library_visual_scenes><visual_scene id=\"SCENE\" name=\"{X(c.Ten)}\">\n");
            int n = 0;
            foreach (var b in c.BanSao.Where(b => !c.NhanTatSan.Contains(b.Nhan))) BanSao(sb, $"B{n++}", b, khuon[b.Khuon]);
            sb.Append("</visual_scene></library_visual_scenes>\n<scene><instance_visual_scene url=\"#SCENE\"/></scene>\n</COLLADA>\n");
            return sb.ToString();
        }

        /// <summary>Kính sẫm lên gần đen khi render: trong tệp .dae kính sáng và trong hơn, thấy được đèn bên trong xưởng. Màu trong SketchUp giữ nguyên.</summary>
        private static VatLieuSk ChoRender(VatLieuSk v)
        {
            if (v.Duc >= 1 || v.Ten.IndexOf("kính", StringComparison.OrdinalIgnoreCase) < 0) return v;
            static int Sang(int m, int dich) => (int)Math.Round(m * 0.6 + dich * 0.4);
            return v with { R = Sang(v.R, 190), G = Sang(v.G, 215), B = Sang(v.B, 230), Duc = Math.Min(v.Duc, 0.45) };
        }

        private static void BanSao(StringBuilder sb, string id, BanSaoSk b, int khuon) =>
            sb.Append($"<node id=\"{id}\" name=\"{X(b.Ten)}\"><matrix>{T(b.X.X)} {T(b.Y.X)} {T(b.Z.X)} {S(b.Goc.X)} {T(b.X.Y)} {T(b.Y.Y)} {T(b.Z.Y)} {S(b.Goc.Y)} {T(b.X.Z)} {T(b.Y.Z)} {T(b.Z.Z)} {S(b.Goc.Z)} 0 0 0 1</matrix><instance_node url=\"#K{khuon}\"/></node>\n");

        private static void Khoi(StringBuilder sb, string id, KhoiSk k)
        {
            var diem = new Dictionary<(double, double, double), int>(); var toaDo = new StringBuilder(); var so = new StringBuilder(); var chi = new StringBuilder(); int mat = 0;
            foreach (var m in k.Mat)
                foreach (var v in k.AnhTungMat ? LaRoi(m) : CanhSketchUp.ChiaLoi(m))
                {
                    var ds = new List<int>();
                    foreach (var p in v)
                    {
                        var q = (Math.Round(p.X, 3), Math.Round(p.Y, 3), Math.Round(p.Z, 3));
                        if (!diem.TryGetValue(q, out int i)) { diem[q] = i = diem.Count; toaDo.Append(S(p.X)).Append(' ').Append(S(p.Y)).Append(' ').Append(S(p.Z)).Append(' '); }
                        ds.Add(i);
                    }
                    if (ds.Distinct().Count() < 3) continue;
                    mat++; so.Append(ds.Count).Append(' '); foreach (var i in ds) chi.Append(i).Append(' ');
                }
            sb.Append($"<geometry id=\"{id}\" name=\"{X(k.Ten)}\"><mesh><source id=\"{id}p\"><float_array id=\"{id}a\" count=\"{diem.Count * 3}\">{toaDo.ToString().TrimEnd()}</float_array><technique_common><accessor source=\"#{id}a\" count=\"{diem.Count}\" stride=\"3\"><param name=\"X\" type=\"float\"/><param name=\"Y\" type=\"float\"/><param name=\"Z\" type=\"float\"/></accessor></technique_common></source>");
            sb.Append($"<vertices id=\"{id}v\"><input semantic=\"POSITION\" source=\"#{id}p\"/></vertices><polylist count=\"{mat}\" material=\"VL\"><input semantic=\"VERTEX\" source=\"#{id}v\" offset=\"0\"/><vcount>{so.ToString().TrimEnd()}</vcount><p>{chi.ToString().TrimEnd()}</p></polylist></mesh></geometry>\n");
        }

        /// <summary>Tệp .dae không mang ảnh: mỗi tấm lá thành vài lá hình thoi trong mặt tấm, để tán không thành các ô vuông đặc.</summary>
        private static IEnumerable<List<Diem3>> LaRoi(MatSk m)
        {
            var goc = m.Vong[1]; var u = m.Vong[2] - goc; var v = m.Vong[0] - goc;
            foreach (var (x, y, dx, dy) in new[] { (0.5, 0.95, 0.0, 0.2), (0.12, 0.62, -0.1, 0.17), (0.88, 0.62, 0.1, 0.17), (0.3, 0.8, -0.07, 0.19), (0.7, 0.8, 0.07, 0.19), (0.5, 0.6, 0.0, 0.2), (0.22, 0.36, -0.15, 0.1), (0.78, 0.36, 0.15, 0.1) })
            {
                // Ngọn (x, y), nửa bề dài (dx, dy), nửa bề rộng vuông góc với nó.
                var n = goc + u * x + v * y; var d = u * dx + v * dy; var r = (u * dy - v * dx) * 0.4;
                yield return new List<Diem3> { n, n - d + r, n - d * 2, n - d - r };
            }
        }

        private static string S(double v) => CanhSketchUp.So(v);
        private static string T(double v) { v = Math.Round(v, 9); return v == 0 ? "0" : v.ToString("0.#########", CultureInfo.InvariantCulture); }
        private static string X(string s) => SecurityElement.Escape(s) ?? "";
    }
}
