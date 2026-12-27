using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.SongNgu;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private Button DungNutTienDo()
        {
            var b = new NutBo("Tiến độ thi công…");
            _tip.SetToolTip(b, "Lập tiến độ thi công từ khối lượng của phương án đang nhập: trình tự, tổ đội, máy, cẩu, giàn giáo, đường găng.\n" +
                "Ghi Excel (biểu đồ ngang, sửa số tổ là tự tính lại) và tệp mở được bằng Microsoft Project.");
            b.Click += (_, _) => HoiXuatTienDo();
            return b;
        }

        private void HoiXuatTienDo()
        {
            ValidateChildren();
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) { MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi lập tiến độ.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var hoi = new HopThoaiTienDo(TuyChon.SongNgu);
            if (hoi.ShowDialog(this) != DialogResult.OK) return;
            string goiY = PhuongAn.DuongDanTep != null ? Path.GetFileNameWithoutExtension(PhuongAn.DuongDanTep) : PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong";
            using var d = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = goiY + "_TIEN-DO.xlsx", Title = "Lưu tiến độ thi công (Excel và Project)" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            KetQuaXuatTienDo kq;
            try
            {
                Cursor = Cursors.WaitCursor;
                kq = XuatTienDoRa(d.FileName, hoi.KhoiCong, hoi.LamChuNhat, hoi.SongNgu);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or FormatException)
            {
                MessageBox.Show(this, "Không xuất được tiến độ: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally { Cursor = Cursors.Default; }

            var tb = $"Đã ghi:\n{string.Join("\n", kq.Tep.Select(Path.GetFileName))}\n\nThư mục: {Path.GetDirectoryName(kq.TepExcel)}\n\n{kq.TomTat}";
            if (kq.TienDo.CanhBao.Count > 0) tb += "\n\n" + string.Join("\n", kq.TienDo.CanhBao.Select(c => "• " + c));
            if (hoi.MoProject && !TrinhDuyet.MoBangProject(kq.TepProject)) tb += "\n\nMáy này chưa có Microsoft Project. Trên máy có Project: File > Open, chọn tệp .xml ở trên.";
            if (hoi.MoExcel) try { TrinhDuyet.MoTepExcel(kq.TepExcel); } catch (Exception) { /* máy không có Excel */ }
            MessageBox.Show(this, tb, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Ghi tiến độ thi công của phương án đang nhập (đã kiểm tra không lỗi) ra Excel và Microsoft Project.</summary>
        public KetQuaXuatTienDo XuatTienDoRa(string tepXlsx, DateTime khoiCong, bool lamChuNhat = false, NgonNguDich songNgu = NgonNguDich.Khong)
        {
            var tc = TuyChonTienDo(khoiCong, lamChuNhat, ChuanDangChon());
            tc.SongNgu = songNgu;
            return XuatTienDo.Xuat(KetQuaKiemTra!.MoHinh!, tepXlsx, tc);
        }

        private ChuanBanVe ChuanDangChon() => _tepChuan.Text.Trim() is { Length: > 0 } t ? ChuanBanVe.DocTep(t) : ChuanBanVe.MacDinh();

        private TuyChonXuatTienDo TuyChonTienDo(DateTime khoiCong, bool lamChuNhat, ChuanBanVe chuan)
        {
            var tc = new TuyChonXuatTienDo { KhoiCong = khoiCong, CauHinh = CauHinhTienDo.MacDinh() };
            tc.CauHinh.LamChuNhat = lamChuNhat;
            tc.MatTien.AddRange(KhoiLuongNgoaiThat.MatTienMaiDon(KetQuaKiemTra!.MoHinh!, chuan));
            tc.SanDuong.AddRange(KhoiLuongNgoaiThat.SanDuong(KetQuaKiemTra!.MoHinh!));
            return tc;
        }
    }

    /// <summary>Hỏi ngày khởi công, có làm chủ nhật không, xuất xong mở chương trình nào.</summary>
    public sealed class HopThoaiTienDo : Form
    {
        private readonly DateTimePicker _ngay = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 140 };
        private readonly CheckBox _chuNhat = new() { Text = "Làm cả chủ nhật", AutoSize = true };
        private readonly CheckBox _excel = new() { Text = "Mở Excel sau khi xuất", AutoSize = true, Checked = true };
        private readonly CheckBox _project = new() { Text = "Mở Microsoft Project sau khi xuất", AutoSize = true };

        private readonly ComboBox _ngonNgu;

        public NgonNguDich SongNgu => ChonNgonNgu.Chon(_ngonNgu);
        public DateTime KhoiCong => _ngay.Value.Date;
        public bool LamChuNhat => _chuNhat.Checked;
        public bool MoExcel => _excel.Checked;
        public bool MoProject => _project.Checked;

        public HopThoaiTienDo(NgonNguDich songNgu = NgonNguDich.Khong)
        {
            Text = "Tiến độ thi công";
            Font = KieuDang.Phong(9.5f);
            BackColor = Color.White;
            ForeColor = KieuDang.Chu;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(430, 296);
            _ngay.Value = XuatTienDo.KhoiCongMacDinh(DateTime.Today);
            _ngay.Location = new Point(150, 20);
            _ngonNgu = ChonNgonNgu.Tao(songNgu);
            _ngonNgu.Location = new Point(150, 54);
            _chuNhat.Location = new Point(22, 92);
            _excel.Location = new Point(22, 120);
            _project.Location = new Point(22, 148);
            var ghiChu = new Label
            {
                Text = "Số tổ, số người, số máy là giả thiết ban đầu. Sửa ở trang \"To doi, nang suat\" trong Excel thì cả tiến độ tự tính lại.",
                ForeColor = KieuDang.ChuPhu, Bounds = new Rectangle(22, 182, 390, 44),
            };
            var xuat = new NutBo("Xuất Excel và Project…", true) { DialogResult = DialogResult.OK, Location = new Point(22, 240) };
            var huy = new NutBo("Huỷ") { DialogResult = DialogResult.Cancel, Location = new Point(230, 240) };
            Controls.AddRange(new Control[] { new Label { Text = "Ngày khởi công", AutoSize = true, Location = new Point(22, 24) }, _ngay, new Label { Text = "Ngôn ngữ", AutoSize = true, Location = new Point(22, 58) }, _ngonNgu, _chuNhat, _excel, _project, ghiChu, xuat, huy });
            AcceptButton = xuat;
            CancelButton = huy;
        }
    }
}
