using System;
using System.IO;
using System.Windows.Forms;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.UngDung.DongBo;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private Button DungNutNhapCad()
        {
            var b = new NutBo("Nhập CAD đã sửa tay…");
            _tip.SetToolTip(b, "Chọn tệp DWG / DXF phần mềm đã xuất và anh đã sửa trong AutoCAD (dời, thêm, bớt cửa, cột, vách; kéo trục; sửa cao độ).\nPhần mềm đọc chỗ sửa, cập nhật thông số để mặt bằng, mặt đứng, mặt cắt vẽ lại khớp nhau;\nkhối lượng, dự toán, tiến độ, kết cấu tính lại theo bản vẽ đã sửa.");
            b.Click += (_, _) =>
            {
                using var d = new OpenFileDialog { Filter = "Bản vẽ CAD (*.dwg;*.dxf)|*.dwg;*.dxf|Mọi tệp|*.*", Title = "Chọn bản vẽ đã sửa tay" };
                if (d.ShowDialog(this) == DialogResult.OK) NhapCad(d.FileName);
            };
            return b;
        }

        /// <summary>Đọc bản vẽ sửa tay, cho người dùng duyệt các chỗ sửa rồi đưa vào phương án đang mở.</summary>
        public void NhapCad(string tep)
        {
            ValidateChildren();
            PhanTichSuaTay p; KetQuaDongBo thu;
            try
            {
                Cursor = Cursors.WaitCursor;
                string chuan = _tepChuan.Text.Trim(), cua = _tepCua.Text.Trim();
                p = PhanTichSuaTay.Chay(PhuongAn.CongTrinh, tep, chuan == "" ? null : ChuanBanVe.DocTep(chuan), cua == "" ? null : ThuVienCua.DocTep(cua));
                thu = p.Ap();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally { Cursor = Cursors.Default; }

            using var f = new HopThoaiDongBo(p, thu, Path.GetFileName(tep));
            if (f.ShowDialog(this) != DialogResult.OK || f.KetQua?.CongTrinh == null) return;
            PhuongAn.NhanMoHinh(f.KetQua.CongTrinh);
            DungLaiTatCa();
            KiemTraVaXemTruoc();
        }
    }
}
