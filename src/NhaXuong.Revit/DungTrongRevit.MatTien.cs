using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using NhaXuong.Revit.KeHoach;
using static NhaXuong.Revit.DonVi;

namespace NhaXuong.Revit
{
    /// <summary>Trang trí mặt tiền (khung viền, kính ốp, dải ốp, vạch màu, nắp đố, trụ đá, lam, logo): mỗi nhóm một DirectShape Generic Model,
    /// khối lăng trụ mang vật liệu màu như SketchUp.</summary>
    public sealed partial class DungTrongRevit
    {
        private string DungTrangTri(TrangTriRevit t)
        {
            var vl = VatLieu(t.VatLieu);
            var tuyChon = new SolidOptions(vl, ElementId.InvalidElementId);
            var khoi = new List<GeometryObject>();
            int loi = 0;
            foreach (var l in t.Khoi)
            {
                try { khoi.Add(LangTru(l, tuyChon)); }
                catch (Exception ex)
                {
                    // Lỗ trong (chữ logo) làm hỏng khối thì dựng phần viền đặc.
                    if (l.Lo.Count > 0) try { khoi.Add(LangTru(new LangTruRevit { Vien = l.Vien, Dx = l.Dx, Dy = l.Dy, Dz = l.Dz }, tuyChon)); continue; } catch { /* bỏ khối */ }
                    if (loi++ == 0) _nk.Ghi($"{t.Ma}: bỏ khối lỗi ({ex.Message}).");
                }
            }
            if (khoi.Count == 0) throw new InvalidOperationException("không dựng được khối nào");
            var ds = DirectShape.CreateElement(_doc, DanhMucDs(BuiltInCategory.OST_GenericModel));
            ds.ApplicationId = UngDungId;
            ds.ApplicationDataId = t.Ma;
            ds.SetShape(khoi);
            ds.SetName(t.Ten);
            DanhDau(ds, t.Ma, t.Ten);
            return loi > 0 ? $"DirectShape ({loi} khối bỏ)" : "DirectShape";
        }

        /// <summary>Lăng trụ từ đa giác phẳng (mm) kéo theo véc tơ; viền ngoài ngược chiều kim đồng hồ nhìn từ hướng kéo, lỗ cùng chiều kim.</summary>
        private static Solid LangTru(LangTruRevit l, SolidOptions tc)
        {
            var huong = new XYZ(l.Dx, l.Dy, l.Dz);
            double dai = huong.GetLength();
            if (dai < 1) throw new InvalidOperationException("véc tơ kéo bằng 0");
            huong = huong.Normalize();
            var vong = new List<CurveLoop> { Vong(l.Vien, huong, true) };
            foreach (var lo in l.Lo) vong.Add(Vong(lo, huong, false));
            return GeometryCreationUtilities.CreateExtrusionGeometry(vong, huong, Ft(dai), tc);
        }

        private static CurveLoop Vong(List<Diem3R> diem, XYZ huong, bool ngoai)
        {
            var p = new List<XYZ>();
            foreach (var d in diem)
            {
                var x = new XYZ(Ft(d.X), Ft(d.Y), Ft(d.Z));
                if (p.Count == 0 || p[^1].DistanceTo(x) > Ft(1)) p.Add(x);
            }
            if (p.Count > 1 && p[^1].DistanceTo(p[0]) <= Ft(1)) p.RemoveAt(p.Count - 1);
            if (p.Count < 3) throw new InvalidOperationException("đa giác suy biến");
            // Pháp tuyến Newell: chiều của đa giác so với hướng kéo.
            var n = XYZ.Zero;
            for (int i = 0; i < p.Count; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; n += new XYZ((a.Y - b.Y) * (a.Z + b.Z), (a.Z - b.Z) * (a.X + b.X), (a.X - b.X) * (a.Y + b.Y)); }
            if ((n.DotProduct(huong) > 0) != ngoai) p.Reverse();
            var cl = new CurveLoop();
            for (int i = 0; i < p.Count; i++) cl.Append(Line.CreateBound(p[i], p[(i + 1) % p.Count]));
            return cl;
        }
    }
}
