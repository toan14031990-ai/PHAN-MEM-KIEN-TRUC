using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using NhaXuong.Revit.KeHoach;
using static NhaXuong.Revit.DonVi;

namespace NhaXuong.Revit
{
    /// <summary>Trần treo (Ceiling của Revit) và bộ đèn (khối đúng cỡ, danh mục Lighting Fixtures).</summary>
    public sealed partial class DungTrongRevit
    {
        private string DungTran(SanRevit t)
        {
            try
            {
                var loai = LoaiHeThong<CeilingType>(t.LoaiSan, t.Day, t.VatLieu, c => c.GetCompoundStructure() != null);
                var lv = Muc(t.Muc);
                var tran = Ceiling.Create(_doc, new List<CurveLoop> { Vong(t.Bien, Mm(lv.ProjectElevation)) }, loai.Id, lv.Id);
                // Cao trần trong Revit tính tới mặt dưới.
                tran.get_Parameter(BuiltInParameter.CEILING_HEIGHTABOVELEVEL_PARAM)?.Set(Ft(t.ZMat - t.Day) - lv.ProjectElevation);
                DanhDau(tran, t.Ma);
                return "trần hệ thống";
            }
            catch (Exception ex)
            {
                _nk.Ghi($"{t.Ma}: không dựng được trần hệ thống ({ex.GetType().Name}: {ex.Message}{ChoLoi(ex)}) → hình khối Ceilings.");
                KhoiTheoVong(BuiltInCategory.OST_Ceilings, Vong(t.Bien, t.ZMat - t.Day), Math.Max(t.Day, 1), t.LoaiSan, t.Ma);
                return "hình khối DirectShape (Ceilings)";
            }
        }

        private string DungDen(DenRevit d)
        {
            if (!d.Tron) return HopKhoi(BuiltInCategory.OST_LightingFixtures, d.X, d.Y, d.ZDay, d.ZDay + d.Cao, d.RongX, d.RongY, 0, d.Ten, d.Ma);
            var tam = P(d.X, d.Y, d.ZDay); double r = Ft(d.RongX / 2);
            var vong = new CurveLoop();
            vong.Append(Arc.Create(tam, r, 0, Math.PI, XYZ.BasisX, XYZ.BasisY));
            vong.Append(Arc.Create(tam, r, Math.PI, 2 * Math.PI, XYZ.BasisX, XYZ.BasisY));
            return KhoiTheoVong(BuiltInCategory.OST_LightingFixtures, vong, d.Cao, d.Ten, d.Ma);
        }

        private string KhoiTheoVong(BuiltInCategory dm, CurveLoop vong, double cao, string ten, string ma)
        {
            var khoi = GeometryCreationUtilities.CreateExtrusionGeometry(new[] { vong }, XYZ.BasisZ, Ft(cao));
            var ds = DirectShape.CreateElement(_doc, DanhMucDs(dm));
            ds.ApplicationId = UngDungId;
            ds.ApplicationDataId = ma;
            ds.SetShape(new GeometryObject[] { khoi });
            ds.SetName(ten);
            DanhDau(ds, ma);
            return "hình khối DirectShape";
        }
    }
}
