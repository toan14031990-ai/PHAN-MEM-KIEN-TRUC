using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using NhaXuong.Revit.KeHoach;
using static NhaXuong.Revit.DonVi;

namespace NhaXuong.Revit
{
    /// <summary>Khung nhìn 3D "NX 3D": nhà nằm giữa, hộp cắt ôm vừa nhà; bộ lọc theo bước dựng (NX_Nhom) để ẩn hiện từng nhóm,
    /// và một khung nhìn cho mỗi bước (nhà dựng dần: móng → cột → kèo → … → mái) để quay video.</summary>
    public sealed partial class DungTrongRevit
    {
        public const string TienToKhungNhin = "NX 3D";

        /// <summary>Khung nhìn tổng thể vừa tạo (lệnh mở và thu phóng vừa màn hình sau khi dựng).</summary>
        public View3D? KhungNhin3D { get; private set; }

        private void DungKhungNhin(bool coThuocTinh)
        {
            var bb = HopBaoNx();
            if (bb == null) { _nk.Ghi("Không có phần tử NX nào để dựng khung nhìn 3D."); return; }
            var loc = coThuocTinh ? BoLoc() : new Dictionary<int, ElementId>();
            var tong = KhungNhin($"{TienToKhungNhin} – 0 Toàn bộ", bb);
            foreach (var id in loc.Values) DatLoc(tong, id, true);
            KhungNhin3D = tong;
            if (loc.Count == 0) { _nk.Ghi("Khung nhìn NX 3D: không có tham số NX_Nhom nên không tạo bộ lọc ẩn hiện."); return; }
            foreach (var b in BuocDung.DanhSach)
            {
                var v = KhungNhin($"{TienToKhungNhin} – {b.So} {b.Ten}", bb);
                foreach (var kv in loc) DatLoc(v, kv.Value, kv.Key <= b.So);
            }
            _nk.Ghi($"Khung nhìn: '{tong.Name}' (nhà giữa khung, hộp cắt ôm sát nhà, ẩn trục / level / scope box) + {BuocDung.DanhSach.Count} khung nhìn dựng dần; bộ lọc 'NX – <bước>' bật / tắt trong Visibility/Graphics → Filters.");
        }

        /// <summary>Hộp bao mọi phần tử NX (không tính trục, level, phòng), nới 300 mm mỗi phía.</summary>
        private BoundingBoxXYZ? HopBaoNx()
        {
            XYZ? a = null, b = null;
            foreach (var e in new FilteredElementCollector(_doc).WhereElementIsNotElementType().Where(LaPhanTuNx))
            {
                if (e is Autodesk.Revit.DB.Architecture.Room) continue;
                var h = e.get_BoundingBox(null);
                if (h == null) continue;
                a = a == null ? h.Min : new XYZ(Math.Min(a.X, h.Min.X), Math.Min(a.Y, h.Min.Y), Math.Min(a.Z, h.Min.Z));
                b = b == null ? h.Max : new XYZ(Math.Max(b.X, h.Max.X), Math.Max(b.Y, h.Max.Y), Math.Max(b.Z, h.Max.Z));
            }
            if (a == null || b == null) return null;
            double n = Ft(300);
            return new BoundingBoxXYZ { Min = new XYZ(a.X - n, a.Y - n, a.Z - n), Max = new XYZ(b.X + n, b.Y + n, b.Z + n) };
        }

        private View3D KhungNhin(string ten, BoundingBoxXYZ bb)
        {
            var v = new FilteredElementCollector(_doc).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault(x => !x.IsTemplate && x.Name == ten);
            if (v == null)
            {
                var vft = new FilteredElementCollector(_doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().First(x => x.ViewFamily == ViewFamily.ThreeDimensional);
                v = View3D.CreateIsometric(_doc, vft.Id);
                try { v.Name = ten; } catch { /* tên trùng khung nhìn khác loại */ }
            }
            if (v.ViewTemplateId != ElementId.InvalidElementId) v.ViewTemplateId = ElementId.InvalidElementId;
            v.SetSectionBox(bb);
            v.IsSectionBoxActive = true;
            // Nhìn chéo từ góc trục 1-A (phía trước bên trái nhà), từ trên xuống 30°: nhà ở giữa khung.
            var tam = (bb.Min + bb.Max) / 2;
            var huong = new XYZ(1, 1, -Math.Tan(Rad(30)) * Math.Sqrt(2)).Normalize();
            var len = (XYZ.BasisZ - huong.Multiply(huong.Z)).Normalize();
            if (v.IsLocked) try { v.Unlock(); } catch { /* khung nhìn khoá */ }
            v.SetOrientation(new ViewOrientation3D(tam - huong.Multiply((bb.Max - bb.Min).GetLength()), len, huong));
            v.DisplayStyle = DisplayStyle.ShadingWithEdges;
            v.DetailLevel = ViewDetailLevel.Fine;
            // Khung nhìn sạch cho ảnh / video: ẩn hộp cắt (vẫn cắt), scope box của template, level, lưới trục, mặt phẳng tham chiếu
            // (đầu trục, level, scope box làm Zoom to Fit lệch nhà khỏi giữa). Bật lại trong Visibility/Graphics nếu cần.
            foreach (var bic in new[] { BuiltInCategory.OST_SectionBox, BuiltInCategory.OST_VolumeOfInterest, BuiltInCategory.OST_Levels,
                                        BuiltInCategory.OST_Grids, BuiltInCategory.OST_CLines })
            {
                var cat = Category.GetCategory(_doc, bic);
                if (cat != null && v.CanCategoryBeHidden(cat.Id)) v.SetCategoryHidden(cat.Id, true);
            }
            _nk.Dem("Khung nhìn 3D NX");
            return v;
        }

        /// <summary>Một bộ lọc cho mỗi bước dựng: NX_Nhom bắt đầu bằng một trong các tiền tố của bước.</summary>
        private Dictionary<int, ElementId> BoLoc()
        {
            var kq = new Dictionary<int, ElementId>();
            var sp = SharedParameterElement.Lookup(_doc, ThamSoChiaSe.GuidCua(LapKeHoach.TienToThamSo + "Nhom"));
            if (sp == null) return kq;
            var locDuoc = new HashSet<ElementId>(ParameterFilterUtilities.GetAllFilterableCategories());
            var cats = ThamSoChiaSe.DanhMucGan.Select(c => new ElementId(c)).Where(locDuoc.Contains).ToList();
            var co = new FilteredElementCollector(_doc).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>().ToDictionary(f => f.Name, f => f);
            foreach (var b in BuocDung.DanhSach)
            {
                string ten = $"NX – {b.So} {b.Ten}";
                try
                {
                    var hoac = b.TienTo.Select(t => (ElementFilter)new ElementParameterFilter(ParameterFilterRuleFactory.CreateBeginsWithRule(sp.Id, t))).ToList();
                    ElementFilter loc = hoac.Count == 1 ? hoac[0] : new LogicalOrFilter(hoac);
                    if (co.TryGetValue(ten, out var f)) { f.SetCategories(cats); f.SetElementFilter(loc); }
                    else f = ParameterFilterElement.Create(_doc, ten, cats, loc);
                    kq[b.So] = f.Id;
                }
                catch (Exception ex) { _nk.Loi("Bộ lọc", $"{ten}: {ex.Message}"); }
            }
            return kq;
        }

        private static void DatLoc(View v, ElementId loc, bool hien)
        {
            if (!v.GetFilters().Contains(loc)) v.AddFilter(loc);
            v.SetFilterVisibility(loc, hien);
        }
    }
}
