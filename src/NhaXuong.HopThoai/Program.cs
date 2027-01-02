using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.GiaoDien;
using NhaXuong.UngDung;
using NhaXuong.Core;

namespace NhaXuong.HopThoai
{
    /// <summary>
    /// NhaXuongHopThoai.exe [phuong_an.json]: mở hộp thoại NHAXUONG không cần AutoCAD; nút "Xuất bộ DXF…" ghi mỗi bộ hồ sơ
    /// một tệp DXF nhiều layout (mở bằng AutoCAD rồi lưu DWG). Tuỳ chọn chụp ảnh demo:
    /// --anh &lt;tep.png&gt; [--trang &lt;số tab, mở chế độ đầy đủ&gt;] [--mau &lt;MA&gt;] [--mota "&lt;mô tả&gt;"] [--tu-mau] [--hinh "&lt;tên hình xem trước&gt;"] [--diachat &lt;báo cáo | mã nền mẫu&gt;] [--thuyet-minh] [--cho &lt;ms&gt;]
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string? Lay(string k) { int i = Array.IndexOf(args, k); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            var pa = new PhuongAnNhap();
            var tep = args.FirstOrDefault(a => a.EndsWith(".json", StringComparison.OrdinalIgnoreCase) && File.Exists(a));
            if (tep != null) pa.Mo(tep);
            if (Lay("--mau") is string ma) pa.NapMau(ma);

            using var f = new HopThoaiNhaXuong(pa, cheDoAutoCad: false) { ChuNutVe = "Xuất bộ DXF…" };
            string? anh = Lay("--anh");
            if (anh != null)
            {
                f.StartPosition = FormStartPosition.Manual;
                f.Location = new Point(0, 0);
                HopThoaiDiaChat? dia = null;
                HopThoaiThuyetMinh? tm = null;
                var hen = new Timer { Interval = int.TryParse(Lay("--cho"), out var c) ? c : 2500 };
                f.Shown += (_, _) =>
                {
                    if (Lay("--mota") is string mt) f.GhiMoTa(mt, args.Contains("--tu-mau"));
                    if (int.TryParse(Lay("--trang"), out var t)) { f.DatCheDoGon(false); f.ChonTrang(t); }
                    f.KiemTraVaXemTruoc();
                    if (Lay("--hinh") is string h) f.ChonHinhXemTruoc(h);
                    if (Lay("--diachat") is string dc)
                    {
                        // Chụp hộp thoại khảo sát địa chất: đường dẫn báo cáo, hoặc mã nền đất mẫu.
                        dia = f.DungHopThoaiDiaChat();
                        dia.StartPosition = FormStartPosition.Manual; dia.Location = new Point(0, 0);
                        dia.Show(f);
                        if (File.Exists(dc)) dia.NapTep(dc);
                        else if (Core.QuyTac.NenDatMau.DanhSach().FirstOrDefault(m => m.Ma == dc) is { } nm) dia.NapMau(nm);
                    }
                    if (args.Contains("--thuyet-minh"))
                    {
                        tm = new HopThoaiThuyetMinh { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) };
                        tm.Show(f);
                    }
                    hen.Start();
                };
                hen.Tick += (_, _) =>
                {
                    hen.Stop();
                    Form chup = (Form?)dia ?? (Form?)tm ?? f;
                    using var bmp = new Bitmap(chup.Width, chup.Height);
                    using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(chup.Location, Point.Empty, chup.Size);
                    bmp.Save(anh, ImageFormat.Png);
                    dia?.Close();
                    tm?.Close();
                    f.DialogResult = DialogResult.Cancel;
                    pa.Luu(Path.Combine(Path.GetTempPath(), "nx_demo_tam.json")); // bỏ cờ "chưa lưu" để đóng không hỏi
                    f.Close();
                };
                Application.Run(f);
                return 0;
            }

            if (args.Contains("--tai-khoan")) { CongTaiKhoan.XemTaiKhoan(h => h.ShowDialog()); return 0; }
            if (!CongTaiKhoan.ChoPhep(h => h.ShowDialog())) return 0;
            if (f.ShowDialog() != DialogResult.OK) return 0;
            using var d = new SaveFileDialog { Filter = "Bản vẽ DXF (*.dxf)|*.dxf", FileName = (pa.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong") + ".dxf" };
            if (d.ShowDialog() != DialogResult.OK) return 0;
            var kq = LapBoBanVe.Lap(pa.CongTrinh, f.TuyChon);
            if (!kq.ThanhCong) { MessageBox.Show(string.Join("\n", kq.ThongBao.Select(x => x.ToString())), TenPhanMem.Ten, MessageBoxButtons.OK, MessageBoxIcon.Error); return 2; }
            // Mỗi bộ một tệp DXF đầy đủ, mỗi tờ một layout: <tên>_KIEN-TRUC.dxf (BIA, KT-01…) và <tên>_KET-CAU.dxf (BIA, KC-01…).
            var ds = new System.Collections.Generic.List<string>();
            foreach (var bo in kq.Bo)
            {
                string duoi = bo.Ten == "KT" ? "KIEN-TRUC" : bo.Ten == "KC" ? "KET-CAU" : bo.Ten;
                string p = kq.Bo.Count == 1 ? d.FileName : Path.Combine(Path.GetDirectoryName(d.FileName)!, Path.GetFileNameWithoutExtension(d.FileName) + "_" + duoi + ".dxf");
                new BoGhiHoSoDxf { InDenTrang = f.TuyChon.InDenTrang }.Ghi(bo.Bo, kq.Chuan, p, true);
                ds.Add($"{p}  ({bo.Bo.To.Count} layout{(bo.LoiTuKiemTra.Count > 0 ? $", tự kiểm tra: {bo.LoiTuKiemTra.Count} vấn đề" : "")})");
            }
            MessageBox.Show("Đã xuất:\n" + string.Join("\n", ds) + "\n\nMở bằng AutoCAD, lưu thành DWG nếu cần.", TenPhanMem.Ten, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }
    }
}
