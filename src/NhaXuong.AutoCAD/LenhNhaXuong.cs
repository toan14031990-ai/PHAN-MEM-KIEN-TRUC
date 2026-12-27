using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.GiaoDien;
using NhaXuong.UngDung;
using NhaXuong.Core;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

[assembly: ExtensionApplication(typeof(NhaXuong.AutoCAD.UngDungNhaXuong))]
[assembly: CommandClass(typeof(NhaXuong.AutoCAD.LenhNhaXuong))]
[assembly: CommandClass(typeof(NhaXuong.AutoCAD.LenhTrichChiTiet))]

namespace NhaXuong.AutoCAD
{
    /// <summary>Nạp plugin: in lời chào và danh sách lệnh lên dòng lệnh.</summary>
    public sealed class UngDungNhaXuong : IExtensionApplication
    {
#if NET48
        /// <summary>AutoCAD 2017–2024 (.NET Framework 4.8) không có deps.json: thư viện đi kèm (System.Text.Json, NhaXuong.*…) phải tự tìm
        /// trong thư mục plugin, bỏ qua số phiên bản (vd cần System.Text.Json 8.0.0.0, gói mang 8.0.0.5).</summary>
        static UngDungNhaXuong()
        {
            var thuMuc = Path.GetDirectoryName(typeof(UngDungNhaXuong).Assembly.Location) ?? "";
            AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            {
                var ten = new System.Reflection.AssemblyName(e.Name).Name;
                var da = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == ten);
                if (da != null) return da;
                var tep = Path.Combine(thuMuc, ten + ".dll");
                return File.Exists(tep) ? System.Reflection.Assembly.LoadFrom(tep) : null;
            };
        }
#endif

        public void Initialize()
        {
            // Block cửa của người dùng ở tệp DWG: để chính AutoCAD đọc và đổi sang DXF tạm cho bộ đo block.
            NhaXuong.Drawing.CauHinh.DocHinhCad.DoiDwgSangDxf = DoiDwgSangDxf;
            CapNhatPlugin.BatDau();
            NhaXuong.UngDung.KhoiDongTruoc.ChayNen();
            var ed = AcApp.DocumentManager.MdiActiveDocument?.Editor;
            ed?.WriteMessage($"\n{TenPhanMem.Ten} {CapNhatPlugin.PhienBan} đã nạp. Lệnh: NHAXUONG (hộp thoại + vẽ bộ bản vẽ), TRICHCHITIET hoặc TCT (khoanh một chỗ, ra tờ chi tiết), NHAXUONG_DWG (xuất DWG riêng), NHAXUONG_CHUAN (nạp layer / kiểu chữ / kiểu dim chuẩn), NHAXUONG_TAIKHOAN (tài khoản, đăng xuất), NHAXUONG_CAPNHAT (phiên bản, cập nhật). {TenPhanMem.LienHe}.\n");
        }

        public void Terminate() => CapNhatPlugin.KetThuc();

        private static string DoiDwgSangDxf(string tep)
        {
            var ra = Path.Combine(Path.GetTempPath(), "nhaxuong_block_" + Guid.NewGuid().ToString("N") + ".dxf");
            using var db = new Database(false, true);
            db.ReadDwgFile(tep, FileShare.ReadWrite, true, null);
            db.CloseInput(true);
            db.DxfOut(ra, 16, DwgVersion.AC1027);
            return ra;
        }
    }

    /// <summary>
    /// Các lệnh AutoCAD. NHAXUONG: hộp thoại nhập liệu → lập bộ hồ sơ (cùng mã với dòng lệnh) → vẽ thẳng vào bản vẽ đang mở qua
    /// <see cref="BeMatAutoCad"/> (cùng trình phát vẽ với bộ ghi DXF): hình ở model space đúng kích thước thật, mỗi tờ một layout khổ giấy
    /// thật có khung tên và viewport đúng tỷ lệ.
    /// </summary>
    public sealed class LenhNhaXuong
    {
        // Giữ phương án và tuỳ chọn trong phiên AutoCAD: mở lại hộp thoại thấy đúng thông số lần trước.
        private static PhuongAnNhap? _phuongAn;
        internal static readonly TuyChonVe _tuyChon = new();

        [CommandMethod("NHAXUONG", CommandFlags.Modal)]
        public void NhaXuong()
        {
            var doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            if (!CongTaiKhoan.ChoPhep(f => AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false))) return;
            var ed = doc.Editor;
            CapNhatPlugin.NhacBanMoi(ed);
            _phuongAn ??= new PhuongAnNhap();
            using (var f = new HopThoaiNhaXuong(_phuongAn, cheDoAutoCad: true, tuyChon: _tuyChon))
            {
                if (AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false) != DialogResult.OK) return;
            }

            var goc = ChonDiemDat(doc);
            if (goc == null) return;

            ed.WriteMessage("\nĐang lập bộ hồ sơ…");
            var dongHo = System.Diagnostics.Stopwatch.StartNew();
            var kq = LapBoBanVe.Lap(_phuongAn.CongTrinh, _tuyChon, s => ed.WriteMessage("\n  " + s));
            double giayLap = dongHo.Elapsed.TotalSeconds;
            if (!kq.ThanhCong)
            {
                foreach (var t in kq.ThongBao.Where(t => t.MucDo == Core.KiemTra.MucDo.Loi)) ed.WriteMessage("\n" + t);
                ed.WriteMessage("\n=> Không vẽ được vì dữ liệu nhập có lỗi.\n");
                return;
            }

            BeMatAutoCad be = null!;
            VeVaoBanVe(doc, tr =>
            {
                be = BeMat(doc, tr);
                VeCacBo(be, kq, goc.Value, doc.Database, tr);
            });
            BaoCao(ed, kq, be);
            ed.WriteMessage($"\n   Thời gian: tính và lập hồ sơ {giayLap:0.0} giây, vẽ vào AutoCAD {dongHo.Elapsed.TotalSeconds - giayLap:0.0} giây.\n");
            doc.SendStringToExecute("_.ZOOM _E ", true, false, false);
        }

        internal static BeMatAutoCad BeMat(Document doc, Transaction tr) =>
            new(doc.Database, tr, laBanVeDangMo: true) { GiuDinhNghiaCoSan = _tuyChon.GiuDinhNghiaCoSan, GhiDeLayout = _tuyChon.GhiDeLayout, InDenTrang = _tuyChon.InDenTrang };

        /// <summary>Vẽ trong một transaction, tắt viewport tự sinh khi tạo layout; xong thì về tab Model.</summary>
        internal static void VeVaoBanVe(Document doc, Action<Transaction> ve)
        {
            object? cuLcv = null;
            using (doc.LockDocument())
            {
                try
                {
                    cuLcv = AcApp.GetSystemVariable("LAYOUTCREATEVIEWPORT");
                    AcApp.SetSystemVariable("LAYOUTCREATEVIEWPORT", 0);
                }
                catch (Autodesk.AutoCAD.Runtime.Exception) { }
                try
                {
                    using var tr = doc.Database.TransactionManager.StartTransaction();
                    ve(tr);
                    tr.Commit();
                }
                finally
                {
                    try
                    {
                        LayoutManager.Current.CurrentLayout = "Model";
                        if (cuLcv != null) AcApp.SetSystemVariable("LAYOUTCREATEVIEWPORT", cuLcv);
                    }
                    catch (Autodesk.AutoCAD.Runtime.Exception) { }
                }
            }
        }

        /// <summary>Vẽ các bộ (KT, KC) qua trình phát vẽ chung; bộ sau đặt dưới bộ trước trong model space.</summary>
        internal static void VeCacBo(BeMatAutoCad be, KetQuaLapBo kq, Point3d goc, Database db, Transaction tran)
        {
            be.BatDau(kq.Chuan, 1);
            double y = goc.Y; var so = TrichTrenBanVe.SoMoi(kq, _tuyChon);
            foreach (var bo in kq.Bo)
            {
                var tr = new TrinhPhatVe(be) { GocModel = new Diem(goc.X, y), TenBia = kq.Bo.Count > 1 ? "BIA-" + bo.Ten : "BIA" };
                tr.DaPhatHinh = (to, doi) => so.Ghi(to, doi, be.LayMoc());
                tr.PhatHoSo(bo.Bo, kq.Chuan, khoiTao: false, taoLayout: _tuyChon.TaoLayout);
                y -= TrinhPhatVe.CaoModel(bo.Bo) + 40000;
            }
            be.KetThuc();
            if (so.Hinh.Count > 0) KhoSoTrich.Them(db, tran, so);
        }

        /// <summary>Điểm đặt bộ bản vẽ: mặc định (0,0) với bản vẽ trống, hoặc bên phải phần đã vẽ.</summary>
        private static Point3d? ChonDiemDat(Document doc)
        {
            var db = doc.Database;
            Point3d macDinh = Point3d.Origin;
            try
            {
                if (db.Extmax.X > db.Extmin.X && db.Extmax.X < 1e15) macDinh = new Point3d(Math.Ceiling((db.Extmax.X + 50000) / 10000) * 10000, 0, 0);
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { }
            var op = new PromptPointOptions($"\nĐiểm đặt bộ bản vẽ trong model space (góc dưới trái) <{macDinh.X:0},{macDinh.Y:0}>: ") { AllowNone = true };
            var r = doc.Editor.GetPoint(op);
            if (r.Status == PromptStatus.None) return macDinh;
            if (r.Status != PromptStatus.OK) return null;
            return r.Value;
        }

        private static void BaoCao(Editor ed, KetQuaLapBo kq, BeMatAutoCad be)
        {
            foreach (var t in kq.ThongBao.Where(t => t.MucDo == Core.KiemTra.MucDo.CanhBao).Take(20)) ed.WriteMessage("\n" + t);
            foreach (var bo in kq.Bo)
            {
                ed.WriteMessage($"\n=> {bo.Phan}: {bo.Bo.To.Count} tờ, khổ {bo.Bo.KhoGiay}.");
                if (bo.LoiTuKiemTra.Count > 0)
                {
                    ed.WriteMessage($"\n[TỰ KIỂM TRA] {bo.LoiTuKiemTra.Count} vấn đề trình bày:");
                    foreach (var l in bo.LoiTuKiemTra.Take(15)) ed.WriteMessage("\n  - " + l);
                }
            }
            foreach (var n in be.NhatKy.Distinct().Take(20)) ed.WriteMessage("\n  " + n);
            ed.WriteMessage($"\n=> Đã vẽ {be.SoDoiTuong} đối tượng, {be.LayoutDaTao.Count} layout ({string.Join(", ", be.LayoutDaTao.Take(6))}{(be.LayoutDaTao.Count > 6 ? ", …" : "")}).");
            ed.WriteMessage("\n   Bản vẽ là hồ sơ hỗ trợ thiết kế: kỹ sư có chứng chỉ kiểm tra và ký.\n");
        }

        /// <summary>NHAXUONG_DWG: hộp thoại như NHAXUONG nhưng ghi mỗi bộ (kiến trúc, kết cấu) ra một tệp DWG đầy đủ riêng (không đụng bản vẽ đang mở).</summary>
        [CommandMethod("NHAXUONG_DWG", CommandFlags.Session)]
        public void XuatDwg()
        {
            if (!CongTaiKhoan.ChoPhep(f => AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false))) return;
            var doc = AcApp.DocumentManager.MdiActiveDocument;
            var ed = doc?.Editor;
            CapNhatPlugin.NhacBanMoi(ed);
            _phuongAn ??= new PhuongAnNhap();
            using (var f = new HopThoaiNhaXuong(_phuongAn, cheDoAutoCad: false, tuyChon: _tuyChon) { ChuNutVe = "Xuất DWG…" })
                if (AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false) != DialogResult.OK) return;
            using var d = new SaveFileDialog { Filter = "Bản vẽ AutoCAD (*.dwg)|*.dwg", FileName = (_phuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong") + ".dwg" };
            if (d.ShowDialog() != DialogResult.OK) return;
            var kq = LapBoBanVe.Lap(_phuongAn.CongTrinh, _tuyChon, s => ed?.WriteMessage("\n  " + s));
            if (!kq.ThanhCong) { ed?.WriteMessage("\n=> Dữ liệu nhập có lỗi, không xuất.\n"); return; }
            // Mỗi bộ một tệp DWG đầy đủ, mỗi tờ một layout: <tên>_KIEN-TRUC.dwg và <tên>_KET-CAU.dwg.
            foreach (var bo in kq.Bo)
            {
                string duoi = bo.Ten == "KT" ? "KIEN-TRUC" : bo.Ten == "KC" ? "KET-CAU" : bo.Ten;
                string tep = kq.Bo.Count == 1 ? d.FileName : Path.Combine(Path.GetDirectoryName(d.FileName)!, Path.GetFileNameWithoutExtension(d.FileName) + "_" + duoi + ".dwg");
                int n = BoGhiAutoCad.GhiBoHoSo(bo.Bo, kq.Chuan, tep, _tuyChon.InDenTrang, bo.Ten == "KT" ? TrichTrenBanVe.SoMoi(kq, _tuyChon) : null);
                ed?.WriteMessage($"\n=> Đã ghi {tep} ({n} layout).");
            }
            ed?.WriteMessage("\n");
        }

        /// <summary>NHAXUONG_TAIKHOAN: xem tài khoản, hạn dùng, đăng xuất.</summary>
        [CommandMethod("NHAXUONG_TAIKHOAN", CommandFlags.Session)]
        public void TaiKhoan() => CongTaiKhoan.XemTaiKhoan(f => AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false));

        /// <summary>NHAXUONG_CAPNHAT: xem phiên bản đang dùng, hỏi bản mới ngay (bình thường phần mềm tự hỏi khi mở AutoCAD).</summary>
        [CommandMethod("NHAXUONG_CAPNHAT", CommandFlags.Session)]
        public void CapNhat() => AcApp.ShowAlertDialog(CapNhatPlugin.KiemTraNgay());

        /// <summary>NHAXUONG_CHUAN: chỉ nạp layer, kiểu nét, kiểu chữ, kiểu kích thước theo chuẩn trình bày vào bản vẽ đang mở.</summary>
        [CommandMethod("NHAXUONG_CHUAN", CommandFlags.Modal)]
        public void NapChuan()
        {
            var doc = AcApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            if (!CongTaiKhoan.ChoPhep(f => AcApp.ShowModalDialog(AcApp.MainWindow.Handle, f, false))) return;
            var chuan = LapBoBanVe.DocChuan(_tuyChon);
            using (doc.LockDocument())
            using (var tr = doc.Database.TransactionManager.StartTransaction())
            {
                var be = new BeMatAutoCad(doc.Database, tr, true) { GiuDinhNghiaCoSan = _tuyChon.GiuDinhNghiaCoSan };
                be.BatDau(chuan, 1);
                foreach (var tl in chuan.TyLeUuTien.Prepend(1)) be.KieuKichThuoc(tl);
                if (chuan.KhoGon.TryGetValue(_tuyChon.KhoGiay, out var gon)) foreach (var tl in gon.TyLe.Prepend(1)) be.KieuKichThuoc(tl, gon.Chu);
                tr.Commit();
            }
            doc.Editor.WriteMessage($"\n=> Đã nạp {chuan.Layer.Count} layer, {chuan.KieuNet.Count} kiểu nét, {chuan.KieuChu.Count} kiểu chữ, kiểu kích thước {chuan.KichThuoc.Ten} theo tỷ lệ {string.Join(", ", chuan.TyLeUuTien)}.\n");
        }
    }
}
