using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using NhaXuong.Core.MoHinh3D;

namespace NhaXuong.Ifc
{
    /// <summary>Bảng giá trị kỳ vọng để kiểm tra tệp IFC bằng công cụ độc lập (tools/kiem_tra_ifc.py, IfcOpenShell):
    /// cao độ, trục, và với mỗi phần tử: GlobalId, lớp IFC, tầng, hộp bao kỳ vọng tính trực tiếp từ hình học mô hình (không qua placement IFC),
    /// điểm đặc trưng (chân / đỉnh cột, tâm móng, cửa thuộc tường nào).</summary>
    public static class BangKiemTraIfc
    {
        public static (double[] Min, double[] Max) HopBao(PhanTu3D p)
        {
            var pts = new List<Diem3>();
            switch (p)
            {
                case Thanh3D t:
                    {
                        var (_, x, y) = DiemThanh(t);
                        void Dau(Diem3 goc, Core.KetCau.TietDienKc td, double lech)
                        {
                            var c = goc - y * lech;
                            double bw = RongBao(td) / 2, h = Math.Max(td.H, 1) / 2;
                            foreach (var sx in new[] { -1, 1 }) foreach (var sy in new[] { -1, 1 }) pts.Add(c + x * (sx * bw) + y * (sy * h));
                        }
                        Dau(t.Dau, t.TdDau, t.LechDau); Dau(t.Cuoi, t.TdCuoi, t.LechCuoi);
                        break;
                    }
                case Tuong3D w:
                    {
                        var n = new Diem3(-w.Huong.Y, w.Huong.X, 0) * (w.Day / 2);
                        foreach (var q in new[] { w.Dau, w.Cuoi })
                            foreach (var z in new[] { w.ZChan, w.ZDinhMax })
                            { pts.Add(new Diem3(q.X, q.Y, z) + n); pts.Add(new Diem3(q.X, q.Y, z) - n); }
                        break;
                    }
                case San3D s:
                    foreach (var q in s.Bien) { pts.Add(new Diem3(q.X, q.Y, s.ZMat)); pts.Add(new Diem3(q.X, q.Y, s.ZMat - s.Day)); }
                    break;
                case Den3D d:
                    foreach (var sx in new[] { -0.5, 0.5 }) foreach (var sy in new[] { -0.5, 0.5 }) foreach (var z in new[] { d.ZTren, d.ZTren - d.Cao })
                        pts.Add(new Diem3(d.X + sx * d.RongX, d.Y + sy * d.RongY, z));
                    break;
                case MatMai3D m:
                    pts.Add(new Diem3(m.X0, m.Y0, m.Z0)); pts.Add(new Diem3(m.X1, m.Y1, m.Z1));
                    pts.Add(new Diem3(m.X0, m.Y0, m.Z0 - m.Day)); pts.Add(new Diem3(m.X1, m.Y1, m.Z1 - m.Day));
                    break;
                case Mong3D g:
                    pts.Add(new Diem3(g.X - g.Bx / 2, g.Y - g.By / 2, g.ZDay)); pts.Add(new Diem3(g.X + g.Bx / 2, g.Y + g.By / 2, g.ZDay + g.H + g.SuonH));
                    foreach (var c in g.CoMong) { pts.Add(new Diem3(c.X - c.Bx / 2, c.Y - c.By / 2, c.ZDuoi)); pts.Add(new Diem3(c.X + c.Bx / 2, c.Y + c.By / 2, c.ZTren)); }
                    break;
                case Coc3D c:
                    pts.Add(new Diem3(c.X - c.Canh / 2, c.Y - c.Canh / 2, c.ZMui)); pts.Add(new Diem3(c.X + c.Canh / 2, c.Y + c.Canh / 2, c.ZDinh));
                    break;
                case Cua3D d:
                    {
                        double tk = Math.Max(20, Math.Min(d.DayTuong, 60)) / 2;
                        var h = new Diem3(d.HuongTuong.X, d.HuongTuong.Y, 0);
                        var n = new Diem3(-d.HuongTuong.Y, d.HuongTuong.X, 0);
                        foreach (var s in new[] { -1, 1 }) foreach (var t in new[] { -1, 1 }) foreach (var z in new[] { d.ZBau, d.ZBau + d.Cao })
                                    pts.Add(new Diem3(d.Tam.X, d.Tam.Y, z) + h * (s * d.Rong / 2) + n * (t * tk));
                        break;
                    }
            }
            if (pts.Count == 0) return (new double[3], new double[3]);
            return (new[] { pts.Min(q => q.X), pts.Min(q => q.Y), pts.Min(q => q.Z) }, new[] { pts.Max(q => q.X), pts.Max(q => q.Y), pts.Max(q => q.Z) });
        }

        private static (Diem3 Z, Diem3 X, Diem3 Y) DiemThanh(Thanh3D t)
        {
            // Tính lại độc lập với bộ ghi: y theo HuongCao trực giao hoá, x = y × z.
            var d = (t.Cuoi - t.Dau).DonVi;
            var u = (t.HuongCao - d * t.HuongCao.Nhan(d)).DonVi;
            return (d, u.Cheo(d).DonVi, u);
        }

        private static double RongBao(Core.KetCau.TietDienKc t) => t.Dang switch
        {
            Core.KetCau.DangTietDien.Z => 2 * t.B - t.Tw,
            Core.KetCau.DangTietDien.Tron or Core.KetCau.DangTietDien.Ong => t.H,
            _ => Math.Max(t.B, 1),
        };

        public static string Tao(MoHinh3D m, KetQuaIfc kq, string tepIfc)
        {
            var phanTu = new List<object>();
            foreach (var p in m.PhanTu)
            {
                if (!kq.GlobalId.TryGetValue(p.Ma, out var gid)) continue;
                var (mn, mx) = HopBao(p);
                var d = new Dictionary<string, object?>
                {
                    ["ma"] = p.Ma, ["gid"] = gid, ["lop"] = kq.Lop[p.Ma], ["kieu"] = GhiIfc.KieuIfc(p), ["nhom"] = p.Nhom.ToString(), ["ten"] = p.Ten,
                    ["tang"] = p.Tang, ["min"] = mn.Select(v => Math.Round(v, 2)).ToArray(), ["max"] = mx.Select(v => Math.Round(v, 2)).ToArray(),
                    ["vatLieu"] = p.VatLieu,
                };
                switch (p)
                {
                    case Thanh3D t:
                        d["dau"] = new[] { t.Dau.X, t.Dau.Y, t.Dau.Z }.Select(v => Math.Round(v, 2)).ToArray();
                        d["cuoi"] = new[] { t.Cuoi.X, t.Cuoi.Y, t.Cuoi.Z }.Select(v => Math.Round(v, 2)).ToArray();
                        d["tietDien"] = t.TdDau.Ten; d["tietDienCuoi"] = t.TdCuoi.Ten; d["h"] = t.TdDau.H; d["hCuoi"] = t.TdCuoi.H; d["b"] = t.TdDau.B; d["hTheoX"] = t.HTheoX;
                        d["tron"] = t.TdDau.Dang is Core.KetCau.DangTietDien.Tron or Core.KetCau.DangTietDien.Ong;
                        break;
                    case Cua3D c:
                        {
                            d["tuong"] = c.MaTuong; d["tuongGid"] = kq.GlobalId.TryGetValue(c.MaTuong, out var g) ? g : null;
                            // hộp bao các phần (xây + tấm) của cùng tường gốc: cửa cao có thể đi qua cả hai phần
                            var goc = (m.Tim(c.MaTuong) as Tuong3D)?.MaGoc;
                            var hop = m.Loai<Tuong3D>().Where(w => w.MaGoc == goc).Select(HopBao).ToList();
                            if (hop.Count > 0)
                                d["hopTuong"] = new[] { Enumerable.Range(0, 3).Select(i => Math.Round(hop.Min(h => h.Min[i]), 2)).ToArray(), Enumerable.Range(0, 3).Select(i => Math.Round(hop.Max(h => h.Max[i]), 2)).ToArray() };
                            break;
                        }
                    case Mong3D g2: d["tam"] = new[] { g2.X, g2.Y }; d["coMong"] = g2.CoMong.Select(c => new[] { c.X, c.Y, c.Bx, c.By, c.ZTren }).ToArray(); d["soCoc"] = g2.MaCoc.Count; break;
                    case Tuong3D w: d["soLo"] = w.Lo.Count(l => l.S1 - l.S0 >= 1 && l.Z1 - l.Z0 >= 1); break;
                }
                phanTu.Add(d);
            }
            var doc = new Dictionary<string, object?>
            {
                ["tep"] = tepIfc, ["congTrinh"] = m.TenCongTrinh, ["vatLieuKhung"] = m.VatLieuKhung.ToString(), ["tietDienDaTinh"] = m.TietDienDaTinh,
                ["caoDo"] = m.CaoDo.Select(c => new Dictionary<string, object> { ["ma"] = c.Ma, ["ten"] = c.Ten, ["z"] = c.Z, ["gid"] = kq.GlobalIdCaoDo[c.Ma] }).ToArray(),
                ["truc"] = m.Truc.Select(t => new Dictionary<string, object> { ["ten"] = t.Ten, ["ngang"] = t.Ngang, ["toaDo"] = t.ToaDo, ["tu"] = t.Tu, ["den"] = t.Den }).ToArray(),
                ["demLop"] = kq.DemLop, ["soLo"] = kq.SoLo, ["chuaXuat"] = m.ChuaXuat,
                ["phanTu"] = phanTu,
            };
            return JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = false, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        }
    }
}
