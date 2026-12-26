using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using NhaXuong.Core;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit
{
    /// <summary>Lệnh "Xoay quay video": xoay khung nhìn 3D một vòng quanh nhà (giữ góc nhìn từ trên xuống, nhà luôn ở giữa) để quay màn hình;
    /// tuỳ chọn dựng dần theo các bước (móng → cột → … → mái → thiết bị) trong lúc xoay. Esc để dừng. Xong thì khung nhìn về lại như cũ.</summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public sealed class LenhXoayVideo : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            var uidoc = data.Application.ActiveUIDocument;
            var doc = uidoc?.Document;
            if (doc == null || doc.IsFamilyDocument) { message = "Hãy mở dự án đã dựng mô hình."; return Result.Failed; }
            if (uidoc!.ActiveView is not View3D v || v.IsTemplate)
            {
                // Không đứng ở khung nhìn 3D thì mở khung nhìn tổng thể do lệnh dựng tạo.
                v = new FilteredElementCollector(doc).OfClass(typeof(View3D)).Cast<View3D>()
                    .FirstOrDefault(x => !x.IsTemplate && x.Name.StartsWith(DungTrongRevit.TienToKhungNhin + " – 0", StringComparison.Ordinal))!;
                if (v == null) { message = "Mở một khung nhìn 3D (hoặc dựng mô hình trước để có khung nhìn 'NX 3D – 0 Toàn bộ')."; return Result.Failed; }
                uidoc.ActiveView = v;
            }

            var hoi = new TaskDialog(TenPhanMem.Ten)
            {
                MainInstruction = "Xoay mô hình để quay video",
                MainContent = "Bật phần mềm quay màn hình trước, rồi chọn kiểu xoay. Nhấn giữ Esc để dừng giữa chừng. Xong khung nhìn tự về lại như cũ.",
                CommonButtons = TaskDialogCommonButtons.Cancel,
            };
            hoi.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Xoay một vòng – 20 giây");
            hoi.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Xoay chậm một vòng – 40 giây");
            hoi.AddCommandLink(TaskDialogCommandLinkId.CommandLink3, "Vừa xoay vừa dựng dần – 60 giây", "Móng → cột → kèo → xà gồ → nền → tường → cửa, mặt tiền → mái → thiết bị, rồi xoay hết vòng.");
            double giay; bool dungDan = false;
            switch (hoi.Show())
            {
                case TaskDialogResult.CommandLink1: giay = 20; break;
                case TaskDialogResult.CommandLink2: giay = 40; break;
                case TaskDialogResult.CommandLink3: giay = 60; dungDan = true; break;
                default: return Result.Cancelled;
            }

            var tam = TamXoay(doc, v);
            var goc0 = v.GetOrientation();
            var loc = dungDan ? BoLoc(doc) : new List<ElementId>();
            if (dungDan && loc.Count == 0) TaskDialog.Show(TenPhanMem.Ten, "Không thấy bộ lọc 'NX – <bước>' (dựng mô hình có tham số NX trước). Chỉ xoay, không dựng dần.");

            using var tg = new TransactionGroup(doc, "NhaXuong – xoay quay video");
            tg.Start();
            try
            {
                using (var t = new Transaction(doc, "Chuẩn bị xoay"))
                {
                    t.Start();
                    if (v.IsLocked) v.Unlock();
                    foreach (var id in loc) { if (!v.GetFilters().Contains(id)) v.AddFilter(id); v.SetFilterVisibility(id, false); }
                    t.Commit();
                }
                uidoc.RefreshActiveView();
                var dongHo = Stopwatch.StartNew();
                int daHien = 0;
                while (true)
                {
                    double k = Math.Min(1, dongHo.Elapsed.TotalSeconds / giay);
                    // Dựng dần trong 60 % đầu của vòng, mỗi bước hiện ra một lúc.
                    int canHien = loc.Count == 0 ? 0 : Math.Min(loc.Count, (int)Math.Floor(k / 0.6 * loc.Count) + 1);
                    using (var t = new Transaction(doc, "Xoay"))
                    {
                        t.Start();
                        v.SetOrientation(Xoay(goc0, tam, 2 * Math.PI * k));
                        for (; daHien < canHien; daHien++) v.SetFilterVisibility(loc[daHien], true);
                        t.Commit();
                    }
                    uidoc.RefreshActiveView();
                    if (k >= 1 || NhanEsc()) break;
                    System.Threading.Thread.Sleep(10);
                }
            }
            finally
            {
                // Trả khung nhìn về hướng nhìn và bộ lọc như trước khi xoay.
                tg.RollBack();
                uidoc.RefreshActiveView();
            }
            return Result.Succeeded;
        }

        /// <summary>Tâm xoay: giữa hộp cắt nếu đang bật, không thì giữa các phần tử nhìn thấy trong khung nhìn.</summary>
        private static XYZ TamXoay(Document doc, View3D v)
        {
            if (v.IsSectionBoxActive)
            {
                var h = v.GetSectionBox();
                return h.Transform.OfPoint((h.Min + h.Max) / 2);
            }
            XYZ? a = null, b = null;
            foreach (var e in new FilteredElementCollector(doc, v.Id).WhereElementIsNotElementType())
            {
                if (e.Category == null || e.Category.CategoryType != CategoryType.Model) continue;
                var bb = e.get_BoundingBox(null);
                if (bb == null) continue;
                a = a == null ? bb.Min : new XYZ(Math.Min(a.X, bb.Min.X), Math.Min(a.Y, bb.Min.Y), Math.Min(a.Z, bb.Min.Z));
                b = b == null ? bb.Max : new XYZ(Math.Max(b.X, bb.Max.X), Math.Max(b.Y, bb.Max.Y), Math.Max(b.Z, bb.Max.Z));
            }
            return a == null || b == null ? v.GetOrientation().EyePosition + v.GetOrientation().ForwardDirection.Multiply(100) : (a + b) / 2;
        }

        /// <summary>Hướng nhìn ban đầu quay một góc quanh trục đứng qua tâm (mắt, hướng nhìn, hướng lên cùng quay).</summary>
        private static ViewOrientation3D Xoay(ViewOrientation3D g, XYZ tam, double goc)
        {
            var t = Transform.CreateRotationAtPoint(XYZ.BasisZ, goc, tam);
            return new ViewOrientation3D(t.OfPoint(g.EyePosition), t.OfVector(g.UpDirection), t.OfVector(g.ForwardDirection));
        }

        /// <summary>Bộ lọc theo bước dựng do lệnh dựng tạo ("NX – 1 Móng"…), theo thứ tự bước.</summary>
        private static List<ElementId> BoLoc(Document doc)
        {
            var co = new FilteredElementCollector(doc).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>()
                .GroupBy(f => f.Name).ToDictionary(g => g.Key, g => g.First().Id);
            return BuocDung.DanhSach.Select(b => co.TryGetValue($"NX – {b.So} {b.Ten}", out var id) ? id : null).Where(id => id != null).Select(id => id!).ToList();
        }

        private static bool NhanEsc()
        {
            try { return System.Windows.Input.Keyboard.IsKeyDown(System.Windows.Input.Key.Escape); }
            catch { return false; }
        }
    }
}
