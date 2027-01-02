using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.DuToan.MoHinh.Xuat;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private readonly TextBox _tepBangGia = new() { Width = 150 };

        private Button DungNutDuToan()
        {
            var b = new NutBo("Xuất khối lượng…");
            _tip.SetToolTip(b, "Bóc khối lượng kiến trúc (tường, hoàn thiện, nền, cửa, mái, vách, thoát nước) và kết cấu sơ bộ (đào đắp, móng, giằng, cột, kèo, xà gồ, giằng, thép…) từ phương án đang nhập.\n" +
                "Ghi Excel dự toán (tổng hợp, dự toán chi tiết, sheet diễn giải khối lượng, đơn giá, vật tư) và tệp để nhập vào phần mềm G8.\nHộp thoại vẫn mở để sửa tiếp.");
            b.Click += (_, _) => HoiXuatDuToan();
            return b;
        }

        /// <summary>Bảng giá dùng khi xuất: ô "Bảng giá" (chế độ đầy đủ), nếu trống thì tìm du_lieu/gia/bang_gia_chung.csv cạnh tệp phương án hoặc cạnh chương trình.</summary>
        internal string? TimBangGia()
        {
            var o = _tepBangGia.Text.Trim();
            if (o.Length > 0) return o;
            foreach (var goc in new[] { PhuongAn.DuongDanTep != null ? Path.GetDirectoryName(Path.GetFullPath(PhuongAn.DuongDanTep)) : null, AppContext.BaseDirectory, Environment.CurrentDirectory })
            {
                if (string.IsNullOrEmpty(goc)) continue;
                var p = Path.Combine(goc!, "du_lieu", "gia", "bang_gia_chung.csv");
                if (File.Exists(p)) return p;
            }
            return null;
        }

        private void HoiXuatDuToan()
        {
            ValidateChildren();
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) { MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi xuất.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var bangGia = TimBangGia();
            if (bangGia != null && !File.Exists(bangGia)) { MessageBox.Show(this, "Không thấy tệp bảng giá: " + bangGia, Text); return; }
            string goiY = PhuongAn.DuongDanTep != null ? Path.GetFileNameWithoutExtension(PhuongAn.DuongDanTep) : PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong";
            using var d = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = goiY + "_DU-TOAN.xlsx", Title = "Lưu khối lượng và dự toán" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                var kq = XuatDuToanRa(d.FileName, bangGia);
                var dt = kq.DuToan;
                var tb = $"Đã ghi:\n{string.Join("\n", kq.Tep.Select(Path.GetFileName))}\n\nThư mục: {Path.GetDirectoryName(d.FileName)}\n\n" +
                         $"{dt.Dong.Count} công việc; cần chọn mã: {dt.SoCanChon}; thiếu mã: {dt.SoThieuMa}; thiếu giá: {dt.SoThieuGia}.";
                if (kq.CanhBao.Count > 0) tb += "\n\n" + string.Join("\n", kq.CanhBao.Select(c => "• " + c));
                tb += "\n\nMở tệp Excel?";
                if (MessageBox.Show(this, tb, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    try { TrinhDuyet.MoTepExcel(kq.Tep[0]); } catch (Exception) { /* máy không có Excel */ }
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or FormatException)
            {
                MessageBox.Show(this, "Không xuất được khối lượng: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        /// <summary>Ghi khối lượng + dự toán G8 của phương án đang nhập (đã kiểm tra không lỗi): kiến trúc + kết cấu sơ bộ.</summary>
        public KetQuaXuatDuToan XuatDuToanRa(string tepXlsx, string? bangGia = null)
        {
            var m = KetQuaKiemTra!.MoHinh!;
            var tc = new TuyChonXuatDuToan { Phan = "toanbo", TepBangGia = bangGia };
            string chuan = _tepChuan.Text.Trim();
            // Trang trí mặt tiền, mái đón, sân đường lấy cùng hình với mặt đứng CAD và SketchUp.
            tc.MatTien.AddRange(KhoiLuongNgoaiThat.MatTienMaiDon(m, chuan == "" ? ChuanBanVe.MacDinh() : ChuanBanVe.DocTep(chuan)));
            tc.SanDuong.AddRange(KhoiLuongNgoaiThat.SanDuong(m));
            return XuatDuToanMoHinh.Xuat(m, tepXlsx, tc);
        }
    }
}
