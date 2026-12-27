using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.SketchUp;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private Button DungNutSketchUp()
        {
            var b = new NutBo("Xuất SketchUp…");
            _tip.SetToolTip(b, "Dựng mô hình 3D của phương án đang nhập trong SketchUp: cửa, kính, tôn, cầu thang, vách ngăn vệ sinh; cấu kiện giống nhau dùng chung một component.\nHộp thoại vẫn mở để sửa tiếp.");
            b.Click += (_, _) => HoiXuatSketchUp();
            return b;
        }

        private void HoiXuatSketchUp()
        {
            ValidateChildren();
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) { MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi xuất.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string goiY = PhuongAn.DuongDanTep != null ? Path.GetFileNameWithoutExtension(PhuongAn.DuongDanTep) : PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong";
            using var d = new SaveFileDialog { Filter = "Mô hình SketchUp (*.skp)|*.skp", FileName = XuatSketchUp.TenTep(goiY) + ".skp", OverwritePrompt = false, Title = "Lưu mô hình SketchUp" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            // Tên tệp đổi sang không dấu nên phải tự hỏi ghi đè theo tên sau khi đổi.
            string goc = Path.Combine(Path.GetDirectoryName(d.FileName)!, XuatSketchUp.TenTep(Path.GetFileNameWithoutExtension(d.FileName)));
            bool coSan = File.Exists(goc + ".skp");
            if (coSan && MessageBox.Show(this, $"{Path.GetFileName(goc)}.skp đã có. Thay bằng mô hình mới? Phần anh đã sửa tay trong tệp cũ sẽ mất.", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                XuatSketchUpRa(goc);
                if (XuatSketchUp.TimSketchUp() is not { } exe)
                {
                    MessageBox.Show(this, $"Đã xuất, nhưng không thấy SketchUp trên máy này.\nTrên máy có SketchUp: chép 3 tệp {Path.GetFileName(goc)}.bat, .rb, .dae rồi bấm đúp tệp .bat, hoặc File > Import tệp .dae.\n\nThư mục: {Path.GetDirectoryName(goc)}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                XuatSketchUp.Mo(exe, goc, coSan);
                MessageBox.Show(this, $"Đang mở SketchUp. Nếu SketchUp hiện màn hình chào, chọn một mẫu bất kỳ; mô hình tự dựng rồi lưu thành:\n{goc}.skp\n\nNếu mô hình không tự dựng, chọn File > Import và mở {Path.GetFileName(goc)}.dae.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or Win32Exception or System.Text.Json.JsonException)
            {
                MessageBox.Show(this, "Không xuất được SketchUp: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        /// <summary>Ghi các tệp SketchUp của phương án đang nhập (đã kiểm tra không lỗi), không mở SketchUp.</summary>
        public CanhSketchUp XuatSketchUpRa(string goc)
        {
            string chuan = _tepChuan.Text.Trim();
            return XuatSketchUp.Ghi(KetQuaKiemTra!.MoHinh!, chuan == "" ? ChuanBanVe.MacDinh() : ChuanBanVe.DocTep(chuan), goc);
        }
    }
}
