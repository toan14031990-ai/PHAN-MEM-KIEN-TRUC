using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using NhaXuong.Revit.KeHoach;
using static NhaXuong.Revit.DonVi;

namespace NhaXuong.Revit
{
    /// <summary>Phần bổ sung: thông tin dự án, thiết bị vệ sinh, phòng, cầu thang + lan can.</summary>
    public sealed partial class DungTrongRevit
    {
        /// <summary>Category cho DirectShape: dùng đúng category nếu Revit cho phép, không thì Generic Models.</summary>
        private ElementId DanhMucDs(BuiltInCategory dm) =>
            DirectShape.IsValidCategoryId(new ElementId(dm), _doc) ? new ElementId(dm) : new ElementId(BuiltInCategory.OST_GenericModel);

        // ───────────────────────── Thông tin dự án ─────────────────────────

        private void ThongTinDuAn(KeHoachRevit k)
        {
            var pi = _doc.ProjectInformation;
            if (pi == null) return;
            void Dat(BuiltInParameter bip, string v)
            {
                if (string.IsNullOrWhiteSpace(v)) return;
                var p = pi.get_Parameter(bip);
                if (p != null && !p.IsReadOnly) p.Set(v);
            }
            Dat(BuiltInParameter.PROJECT_NAME, k.TenCongTrinh);
            Dat(BuiltInParameter.PROJECT_ADDRESS, k.DiaDiem);
            Dat(BuiltInParameter.CLIENT_NAME, k.ChuDauTu);
            Dat(BuiltInParameter.PROJECT_NUMBER, k.MaHoSo);
            Dat(BuiltInParameter.PROJECT_BUILDING_NAME, k.HangMuc);
            _nk.Ghi("Đã ghi Project Information: tên công trình, địa điểm, chủ đầu tư, mã hồ sơ, hạng mục.");
        }

        // ───────────────────────── Thiết bị vệ sinh ─────────────────────────

        private string DungThietBi(ThietBiRevit t)
        {
            var lv = Muc(t.Muc);
            if (t.LoaiFamily.Length > 0 && _loai.TryGetValue(t.LoaiFamily, out var lp) && lp.Symbol != null)
            {
                try
                {
                    var diem = P(t.X, t.Y, t.Z);
                    var fi = _doc.Create.NewFamilyInstance(diem, lp.Symbol, lv, StructuralType.NonStructural);
                    fi.get_Parameter(BuiltInParameter.INSTANCE_ELEVATION_PARAM)?.Set(Ft(t.Z) - lv.ProjectElevation);
                    // Family Revit quay mặt trước về −Y: xoay cho mặt trước theo hướng kế hoạch (+ góc bù trong cấu hình).
                    double goc = t.Goc + 90 + (lp.Family?.XoayThem ?? 0);
                    if (Math.Abs(goc % 360) > 1e-6) ElementTransformUtils.RotateElement(_doc, fi.Id, Line.CreateBound(diem, diem + XYZ.BasisZ), Rad(goc));
                    DanhDau(fi, t.Ma, t.Phong);
                    return "family";
                }
                catch (Exception ex) { _nk.Ghi($"{t.Ma}: không đặt được family '{lp.Symbol.FamilyName}' ({ex.Message}; family gắn tường / gắn mặt?) → hình khối."); }
            }
            var dm = t.Loai == LoaiThietBiRevit.CuaBuongWc ? BuiltInCategory.OST_GenericModel : BuiltInCategory.OST_PlumbingFixtures;
            HopKhoi(dm, t.Tx, t.Ty, t.Z + t.ZDay, t.Z + t.ZDay + t.Cao, t.Rong, t.Sau, t.Goc - 90, t.Ten, t.Ma);
            return "hình khối DirectShape";
        }

        // ───────────────────────── Phòng ─────────────────────────

        private string DungPhong(PhongRevit p)
        {
            var lv = Muc(p.Muc);
            var r = _doc.Create.NewRoom(lv, new UV(Ft(p.X), Ft(p.Y)));
            try { r.Name = p.Ten; } catch { /* tên trùng: giữ mặc định */ }
            try { r.Number = p.So; } catch { /* số trùng phòng có sẵn */ }
            DanhDau(r, p.Ma);
            return "phòng";
        }

        // ───────────────────────── Cầu thang ─────────────────────────

        private string DungCauThang(CauThangRevit t)
        {
            if (!t.Xoan && t.Ve.Count > 0)
            {
                ElementId? id = null;
                try { id = CauThangThat(t); }
                catch (Exception ex) { _nk.Ghi($"{t.Ma}: không dựng được Stairs ({ex.GetType().Name}: {ex.Message}{ChoLoi(ex)}) → hình khối."); }
                if (id != null)
                {
                    // Thang đã có: đánh dấu và lan can mỗi việc một transaction, lỗi lan can không làm mất thang.
                    using (var tr = BoQuaCanhBao.Tao(_doc, "NhaXuong – đánh dấu thang " + t.Ma, out _))
                    {
                        tr.Start();
                        DanhDau(_doc.GetElement(id), t.Ma, $"{t.SoBac} bậc {t.H:0.#}x{t.B:0}");
                        tr.Commit();
                    }
                    if (t.LanCan.Count > 0)
                    {
                        using var tr = BoQuaCanhBao.Tao(_doc, "NhaXuong – lan can " + t.Ma, out _);
                        tr.Start();
                        try { LanCanThat(t, id); tr.Commit(); }
                        catch (Exception ex) { tr.RollBack(); _nk.Loi("Lan can", $"{t.Ma}: {ex.Message} [{ex.GetType().Name}{ChoLoi(ex)}]"); }
                    }
                    return "cầu thang Revit (Stairs)";
                }
            }
            using (var tr = BoQuaCanhBao.Tao(_doc, "NhaXuong – cầu thang " + t.Ma, out _))
            {
                tr.Start();
                CauThangHinhKhoi(t);
                if (t.LanCan.Count > 0) _nk.Ghi($"{t.Ma}: thang dựng bằng hình khối nên chưa có lan can Revit ({t.LanCan.Count} đường lan can trong kế hoạch).");
                tr.Commit();
            }
            return "hình khối DirectShape";
        }

        /// <summary>Cầu thang thật: phiên StairsEditScope, mỗi vế một StairsRun thẳng theo tim vế, chiếu nghỉ tự động giữa hai vế.</summary>
        private ElementId CauThangThat(CauThangRevit t)
        {
            var l0 = Muc(t.MucChan); var l1 = Muc(t.MucDinh);
            using var scope = new StairsEditScope(_doc, "NhaXuong – cầu thang " + t.Ma);
            var id = scope.Start(l0.Id, l1.Id);
            using (var tr = BoQuaCanhBao.Tao(_doc, "NhaXuong – vế thang " + t.Ma, out _))
            {
                tr.Start();
                var st = (Stairs)_doc.GetElement(id);
                st.get_Parameter(BuiltInParameter.STAIRS_BASE_OFFSET)?.Set(Ft(t.ZChan) - l0.ProjectElevation);
                st.get_Parameter(BuiltInParameter.STAIRS_TOP_OFFSET)?.Set(Ft(t.ZDinh) - l1.ProjectElevation);
                // Loại thang riêng cho mỗi kích thước bậc: giới hạn cổ bậc / mặt bậc nới đúng theo thiết kế để Revit không chia lại.
                var goc = (StairsType)_doc.GetElement(st.GetTypeId());
                string ten = $"{t.TenLoai} {t.H:0.#}x{t.B:0}";
                var loai = new FilteredElementCollector(_doc).OfClass(typeof(StairsType)).Cast<StairsType>().FirstOrDefault(x => x.Name == ten)
                           ?? (StairsType)goc.Duplicate(ten);
                loai.MaxRiserHeight = Ft(t.H + 1);
                loai.MinTreadDepth = Ft(Math.Max(1, t.B - 1));
                loai.MinRunWidth = Ft(Math.Max(1, t.Ve.Min(v => v.Rong) - 1));
                if (st.GetTypeId() != loai.Id) st.ChangeTypeId(loai.Id);
                st.DesiredRisersNumber = t.SoBac;
                st.ActualTreadDepth = Ft(t.B);
                StairsRun? truoc = null;
                foreach (var v in t.Ve)
                {
                    double z = Ft(v.Z0); // cao độ tuyệt đối (toạ độ mô hình) của chân vế
                    var duong = Line.CreateBound(new XYZ(Ft(v.X0), Ft(v.Y0), z), new XYZ(Ft(v.X1), Ft(v.Y1), z));
                    var run = StairsRun.CreateStraightRun(_doc, id, duong, StairsRunJustification.Center);
                    run.ActualRunWidth = Ft(v.Rong);
                    if (truoc != null)
                        try { StairsLanding.CreateAutomaticLanding(_doc, truoc.Id, run.Id); }
                        catch (Exception ex) { _nk.Ghi($"{t.Ma}: chiếu nghỉ tự động không tạo được ({ex.Message})."); }
                    truoc = run;
                }
                tr.Commit();
            }
            scope.Commit(new BoQuaCanhBao());
            return id;
        }

        private RailingType? LoaiLanCan(double cao)
        {
            var ds = new FilteredElementCollector(_doc).OfClass(typeof(RailingType)).Cast<RailingType>().ToList();
            if (ds.Count == 0) return null;
            string ten = $"NX Lan can {cao:0}";
            var co = ds.FirstOrDefault(x => x.Name == ten);
            if (co != null) return co;
            var moi = (RailingType)ds[0].Duplicate(ten);
            try { moi.TopRailHeight = Ft(cao); } catch (Exception ex) { _nk.Ghi($"Loại lan can {ten}: không đặt được chiều cao ({ex.Message})."); }
            return moi;
        }

        /// <summary>Lan can: dọc vế thì gắn vào cầu thang (Revit tự chạy theo bậc), mép lỗ sàn thì là lan can phẳng theo đường kế hoạch.</summary>
        private void LanCanThat(CauThangRevit t, ElementId stairsId)
        {
            if (t.LanCan.Count == 0) return;
            var loai = LoaiLanCan(t.CaoLanCan);
            if (loai == null) { _nk.Ghi("Dự án chưa có loại lan can (Railing Type) nào: bỏ qua lan can."); return; }
            var theoThang = t.LanCan.Where(l => l.TheoThang).ToList();
            if (theoThang.Count > 0)
            {
                // Revit thường tự sinh lan can khi tạo thang (theo thiết lập lan can của công cụ thang): dùng lại, đổi sang loại NX.
                var st = (Stairs)_doc.GetElement(stairsId);
                var ids = st.GetAssociatedRailings().ToList();
                if (ids.Count == 0) ids = Railing.Create(_doc, stairsId, loai.Id, RailingPlacementPosition.Treads).ToList();
                for (int i = 0; i < ids.Count; i++)
                {
                    var r = _doc.GetElement(ids[i]);
                    if (r.GetTypeId() != loai.Id) try { r.ChangeTypeId(loai.Id); } catch { /* giữ loại tự sinh */ }
                    DanhDau(r, i < theoThang.Count ? theoThang[i].Ma : $"{theoThang[0].Ma}/{i + 1}");
                }
                _nk.Dem("Lan can theo thang", ids.Count);
            }
            foreach (var l in t.LanCan.Where(l => !l.TheoThang))
            {
                try
                {
                    var lv = Muc(l.Muc);
                    var duong = new CurveLoop();
                    for (int i = 0; i + 1 < l.Diem.Count; i++)
                    {
                        var a = P(l.Diem[i].X, l.Diem[i].Y, Mm(lv.ProjectElevation)); var b = P(l.Diem[i + 1].X, l.Diem[i + 1].Y, Mm(lv.ProjectElevation));
                        if (a.DistanceTo(b) > Ft(1)) duong.Append(Line.CreateBound(a, b));
                    }
                    var r = Railing.Create(_doc, duong, loai.Id, lv.Id);
                    r.get_Parameter(BuiltInParameter.STAIRS_RAILING_HEIGHT_OFFSET)?.Set(Ft(l.Z) - lv.ProjectElevation);
                    DanhDau(r, l.Ma);
                    _nk.Dem("Lan can mép sàn");
                }
                catch (Exception ex) { _nk.Loi("Lan can", $"{l.Ma}: {ex.Message}"); }
            }
        }

        /// <summary>Thang dự phòng (xoắn hoặc Stairs lỗi): khối bậc + chiếu nghỉ, một DirectShape category Stairs.</summary>
        private void CauThangHinhKhoi(CauThangRevit t)
        {
            var khoi = new List<GeometryObject>();
            void Ep(IList<XYZ> day, double cao)
            {
                if (cao <= 0 || day.Count < 3) return;
                var cl = new CurveLoop();
                for (int i = 0; i < day.Count; i++) cl.Append(Line.CreateBound(day[i], day[(i + 1) % day.Count]));
                if (!cl.IsCounterclockwise(XYZ.BasisZ)) cl.Flip();
                khoi.Add(GeometryCreationUtilities.CreateExtrusionGeometry(new[] { cl }, XYZ.BasisZ, Ft(cao)));
            }
            double dayBac = Math.Max(t.DayBanThang, 50);
            foreach (var v in t.Ve)
            {
                var d = new XYZ(v.X1 - v.X0, v.Y1 - v.Y0, 0);
                double dai = d.GetLength();
                int n = Math.Max(1, v.SoBac);
                if (dai < 1) continue;
                d = d.Normalize();
                var w = new XYZ(-d.Y, d.X, 0) * (v.Rong / 2);
                double b = dai / Math.Max(1, n - 1), h = (v.Z1 - v.Z0) / n;
                for (int i = 0; i + 1 < n; i++)
                {
                    var g0 = new XYZ(v.X0, v.Y0, 0) + d * (i * b); var g1 = g0 + d * b;
                    double zTren = v.Z0 + (i + 1) * h, zDuoi = Math.Max(v.Z0, zTren - h - dayBac);
                    Ep(new[] { g0 - w, g0 + w, g1 + w, g1 - w }.Select(q => P(q.X, q.Y, zDuoi)).ToList(), zTren - zDuoi);
                }
            }
            foreach (var c in t.ChieuNghi.Where(c => !c.LaChieuToi))
                Ep(c.Bien.Select(q => P(q.X, q.Y, c.Z - c.Day)).ToList(), c.Day);
            foreach (var bx in t.BacXoan)
                Ep(bx.Bien.Select(q => P(q.X, q.Y, bx.Z - dayBac)).ToList(), dayBac);
            if (khoi.Count == 0) throw new InvalidOperationException("thang không có vế / bậc để dựng");
            var ds = DirectShape.CreateElement(_doc, DanhMucDs(BuiltInCategory.OST_Stairs));
            ds.ApplicationId = UngDungId;
            ds.ApplicationDataId = t.Ma;
            ds.SetShape(khoi);
            ds.SetName(t.TenLoai);
            DanhDau(ds, t.Ma, $"{t.SoBac} bậc {t.H:0.#}x{t.B:0}");
        }
    }
}
