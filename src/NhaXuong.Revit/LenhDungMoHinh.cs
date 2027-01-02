using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Revit.KeHoach;
using NhaXuong.Core;

namespace NhaXuong.Revit
{
    /// <summary>Lệnh "Dựng mô hình": chọn tệp JSON → (mô hình: dựng mô hình NhaXuong, lập kế hoạch) → chọn nhóm phần tử → dựng trong Revit → nhật ký.</summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public sealed class LenhDungMoHinh : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            var uiapp = data.Application;
            var doc = uiapp.ActiveUIDocument?.Document;
            if (doc == null || doc.IsFamilyDocument) { message = "Hãy mở một dự án Revit (không phải family) trước khi dựng."; return Result.Failed; }

            using var hop = new OpenFileDialog { Title = "Chọn mô hình nhà xưởng (.json)", Filter = "Mô hình / kế hoạch NhaXuong (*.json)|*.json", CheckFileExists = true };
            // Tệp vừa xuất bằng nút "Xuất Revit" được chọn sẵn; vẫn đổi sang tệp khác được.
            if (TepRevitGanNhat.Doc() is { } ganNhat) { hop.InitialDirectory = Path.GetDirectoryName(ganNhat)!; hop.FileName = Path.GetFileName(ganNhat); }
            if (hop.ShowDialog() != DialogResult.OK) return Result.Cancelled;
            string tep = hop.FileName;
            string json = File.ReadAllText(tep);
            bool laKeHoach = LuuKeHoach.LaTepKeHoach(json);

            using var form = new FormTuyChon(Path.GetFileName(tep), laKeHoach);
            if (form.ShowDialog() != DialogResult.OK) return Result.Cancelled;

            KeHoachRevit kh;
            if (laKeHoach) kh = LuuKeHoach.Doc(json);
            else
            {
                var doc1 = DocGhiMoHinh.DocChuoi(json);
                if (doc1.CongTrinh == null) { HienLoi("Tệp mô hình có lỗi", doc1.ThongBao.Select(t => t.ToString())); return Result.Failed; }
                var kq = DungMoHinh.Dung(doc1.CongTrinh);
                if (!kq.ThanhCong) { HienLoi("Mô hình có lỗi, chưa dựng được", kq.ThongBao.Where(t => t.MucDo == NhaXuong.Core.KiemTra.MucDo.Loi).Select(t => t.ToString())); return Result.Failed; }
                kh = LapKeHoach.Lap(kq.MoHinh!, form.TuyChon, Path.GetFileName(tep));
                // Lưu kế hoạch cạnh mô hình để soát / dựng lại đúng như lần này.
                TryGhi(Path.Combine(Path.GetDirectoryName(tep)!, Path.GetFileNameWithoutExtension(tep) + "_KE-HOACH-REVIT.json"), LuuKeHoach.Ghi(kh));
            }

            var ch = DocCauHinh(out string nguonCh);
            var nk = new NhatKy();
            nk.Ghi($"NhaXuong.Revit {Assembly.GetExecutingAssembly().GetName().Version} – {DateTime.Now:dd/MM/yyyy HH:mm}");
            nk.Ghi($"Cấu hình family: {nguonCh}");
            var thuVien = new List<string>();
            try { thuVien.AddRange(uiapp.Application.GetLibraryPaths().Values); } catch { /* bỏ qua */ }
            var dung = new DungTrongRevit(doc, ch, nk, thuVien);
            dung.Dung(kh, form.XoaCu);
            // Mở khung nhìn NX 3D, thu phóng vừa nhà.
            if (dung.KhungNhin3D is { } v3 && uiapp.ActiveUIDocument is { } uidoc)
            {
                try
                {
                    uidoc.ActiveView = v3;
                    uidoc.GetOpenUIViews().FirstOrDefault(x => x.ViewId == v3.Id)?.ZoomToFit();
                }
                catch (Exception ex) { nk.Ghi("Không mở được khung nhìn NX 3D: " + ex.Message); }
            }

            string tepNk = Path.Combine(Path.GetDirectoryName(tep)!, Path.GetFileNameWithoutExtension(tep) + "_REVIT_NHAT_KY.txt");
            TryGhi(tepNk, nk.ToanBo());
            var td = new TaskDialog(TenPhanMem.Ten)
            {
                MainInstruction = nk.SoLoi == 0 ? "Đã dựng xong mô hình" : $"Đã dựng, còn {nk.SoLoi} lỗi",
                MainContent = nk.TomTat(),
                FooterText = "Nhật ký: " + tepNk,
            };
            td.Show();
            return Result.Succeeded;
        }

        private static void HienLoi(string tieuDe, IEnumerable<string> dong) =>
            TaskDialog.Show(TenPhanMem.Ten, tieuDe + ":\n" + string.Join("\n", dong.Take(20)));

        private static void TryGhi(string duong, string noiDung)
        {
            try { File.WriteAllText(duong, noiDung); } catch { /* thư mục chỉ đọc: bỏ qua */ }
        }

        /// <summary>Cấu hình family: tệp cạnh add-in → %APPDATA%\NhaXuong → mặc định nhúng sẵn.</summary>
        internal static CauHinhFamily DocCauHinh(out string nguon)
        {
            var ds = new[]
            {
                Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "nhaxuong_revit.json"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NhaXuong", "nhaxuong_revit.json"),
            };
            foreach (var d in ds)
                if (File.Exists(d))
                {
                    try { nguon = d; return CauHinhFamily.DocTep(d); }
                    catch (Exception ex) { TaskDialog.Show(TenPhanMem.Ten, $"Tệp cấu hình {d} sai cú pháp ({ex.Message}); dùng cấu hình mặc định."); }
                }
            nguon = "mặc định nhúng sẵn";
            return CauHinhFamily.MacDinh();
        }
    }

    /// <summary>Lệnh "Xoá phần tử NX": xoá mọi phần tử add-in đã tạo (giữ Level, trục, loại).</summary>
    [Transaction(TransactionMode.Manual)]
    public sealed class LenhXoaMoHinh : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            var doc = data.Application.ActiveUIDocument?.Document;
            if (doc == null) return Result.Failed;
            var hoi = TaskDialog.Show(TenPhanMem.Ten, "Xoá mọi phần tử do phần mềm tạo (Comments bắt đầu bằng \"NX:\")? Level và trục được giữ lại.",
                TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No, TaskDialogResult.No);
            if (hoi != TaskDialogResult.Yes) return Result.Cancelled;
            using var t = new Transaction(doc, "NhaXuong – xoá phần tử NX");
            t.Start();
            int n = DungTrongRevit.XoaPhanTuNx(doc);
            t.Commit();
            TaskDialog.Show(TenPhanMem.Ten, $"Đã xoá {n} phần tử.");
            return Result.Succeeded;
        }
    }
}
