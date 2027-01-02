using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.SongNgu;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private Button DungNutThuyetMinh()
        {
            var b = new NutBo("Thuyết minh…");
            _tip.SetToolTip(b, "Xuất thuyết minh kiến trúc, thuyết minh kết cấu và thuyết minh biện pháp thi công của phương án đang nhập.\n" +
                "Mỗi tập ghi ra Word và PDF cùng nội dung. Số liệu, ngày, máy, nhân công lấy từ cùng mô hình với bản vẽ và tiến độ.");
            b.Click += (_, _) => HoiXuatThuyetMinh();
            return b;
        }

        private void HoiXuatThuyetMinh()
        {
            ValidateChildren();
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) { MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi xuất thuyết minh.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var hoi = new HopThoaiThuyetMinh(TuyChon.SongNgu);
            if (hoi.ShowDialog(this) != DialogResult.OK) return;
            string goiY = PhuongAn.DuongDanTep != null ? Path.GetFileNameWithoutExtension(PhuongAn.DuongDanTep) : PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong";
            // Tên người dùng gõ là tên gốc; mỗi tập thêm phần tên riêng và đuôi .docx, .pdf nên hộp lưu không tự hỏi ghi đè được.
            using var d = new SaveFileDialog { Filter = "Tên gốc của các tệp thuyết minh|*.*", FileName = goiY, Title = "Chọn nơi lưu và tên gốc của các tệp thuyết minh", OverwritePrompt = false };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            var tc = hoi.TuyChon();
            string goc = XuatThuyetMinh.BoDuoi(d.FileName);
            var daCo = XuatThuyetMinh.TenTep(goc, tc).Where(File.Exists).Select(Path.GetFileName).ToList();
            if (daCo.Count > 0 && MessageBox.Show(this, "Đã có các tệp sau, ghi đè?\n" + string.Join("\n", daCo), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            KetQuaThuyetMinh kq;
            try
            {
                Cursor = Cursors.WaitCursor;
                kq = XuatThuyetMinhRa(goc, tc);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or FormatException or InvalidOperationException)
            {
                MessageBox.Show(this, "Không xuất được thuyết minh: " + ex.Message + (ex is IOException ? "\n\nNếu tệp đang mở trong Word thì đóng lại rồi xuất lần nữa." : ""), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally { Cursor = Cursors.Default; }

            var tb = $"Đã ghi:\n{string.Join("\n", kq.Tep.Select(Path.GetFileName))}\n\nThư mục: {Path.GetDirectoryName(Path.GetFullPath(goc))}";
            if (kq.CanhBao.Count > 0) tb += "\n\n" + string.Join("\n", kq.CanhBao.Take(8).Select(c => "• " + c)) + (kq.CanhBao.Count > 8 ? $"\n• … và {kq.CanhBao.Count - 8} ghi chú khác trong thuyết minh." : "");
            if (hoi.MoThuMuc) try { TrinhDuyet.MoThuMucChua(kq.Tep[0]); } catch (Exception) { /* không mở được thì đã có đường dẫn ở trên */ }
            MessageBox.Show(this, tb, Text, MessageBoxButtons.OK, kq.KetCauDat == false ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        /// <summary>Ghi thuyết minh của phương án đang nhập (đã kiểm tra không lỗi).</summary>
        public KetQuaThuyetMinh XuatThuyetMinhRa(string goc, TuyChonThuyetMinh tc)
        {
            tc.Chuan = ChuanDangChon();
            return XuatThuyetMinh.Xuat(PhuongAn.CongTrinh, goc, tc);
        }
    }

    /// <summary>Hỏi xuất tập nào, ra Word hay PDF, ngày khởi công của biện pháp thi công.</summary>
    public sealed class HopThoaiThuyetMinh : Form
    {
        private readonly CheckBox _kienTruc = new() { Text = "Thuyết minh kiến trúc", AutoSize = true, Checked = true };
        private readonly CheckBox _ketCau = new() { Text = "Thuyết minh kết cấu (tính toán có thể mất tới một phút)", AutoSize = true, Checked = true };
        private readonly CheckBox _thiCong = new() { Text = "Thuyết minh biện pháp thi công", AutoSize = true, Checked = true };
        private readonly CheckBox _word = new() { Text = "Word (.docx)", AutoSize = true, Checked = true };
        private readonly CheckBox _pdf = new() { Text = "PDF", AutoSize = true, Checked = true };
        private readonly DateTimePicker _ngay = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 140 };
        private readonly CheckBox _chuNhat = new() { Text = "Làm cả chủ nhật", AutoSize = true };
        private readonly CheckBox _mo = new() { Text = "Mở thư mục sau khi xuất", AutoSize = true, Checked = true };
        private readonly NutBo _xuat = new("Xuất thuyết minh…", true) { DialogResult = DialogResult.OK, Location = new Point(22, 370) };

        private readonly ComboBox _ngonNgu;

        public bool MoThuMuc => _mo.Checked;

        public TuyChonThuyetMinh TuyChon()
        {
            var tc = new TuyChonThuyetMinh
            {
                Word = _word.Checked, Pdf = _pdf.Checked, KhoiCong = _ngay.Value.Date, LamChuNhat = _chuNhat.Checked, SongNgu = ChonNgonNgu.Chon(_ngonNgu),
                Ngay = DateTime.Today.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
            };
            foreach (var (o, p) in new[] { (_kienTruc, PhanThuyetMinh.KienTruc), (_ketCau, PhanThuyetMinh.KetCau), (_thiCong, PhanThuyetMinh.ThiCong) }) if (o.Checked) tc.Phan.Add(p);
            return tc;
        }

        public HopThoaiThuyetMinh(NgonNguDich songNgu = NgonNguDich.Khong)
        {
            Text = "Xuất thuyết minh";
            Font = KieuDang.Phong(9.5f);
            BackColor = Color.White;
            ForeColor = KieuDang.Chu;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(470, 422);
            _ngay.Value = XuatTienDo.KhoiCongMacDinh(DateTime.Today);
            _kienTruc.Location = new Point(22, 44);
            _ketCau.Location = new Point(22, 70);
            _thiCong.Location = new Point(22, 96);
            _word.Location = new Point(22, 156);
            _pdf.Location = new Point(160, 156);
            _ngay.Location = new Point(150, 226);
            _chuNhat.Location = new Point(310, 228);
            _mo.Location = new Point(22, 262);
            _ngonNgu = ChonNgonNgu.Tao(songNgu);
            _ngonNgu.Location = new Point(150, 188);
            var ghiChu = new Label
            {
                Text = "Kết cấu tính theo địa chất và thông số đã nhập. Ngày, máy, nhân công của biện pháp thi công lấy từ phần tiến độ với ngày khởi công ở trên. Kỹ sư kiểm tra và ký trước khi phát hành.",
                ForeColor = KieuDang.ChuPhu, Bounds = new Rectangle(22, 294, 426, 62),
            };
            var huy = new NutBo("Huỷ") { DialogResult = DialogResult.Cancel, Location = new Point(230, 370) };
            Controls.AddRange(new Control[]
            {
                new Label { Text = "Chọn tập cần xuất", AutoSize = true, Location = new Point(22, 18), Font = KieuDang.Phong(9.5f, true) }, _kienTruc, _ketCau, _thiCong,
                new Label { Text = "Loại tệp", AutoSize = true, Location = new Point(22, 130), Font = KieuDang.Phong(9.5f, true) }, _word, _pdf,
                new Label { Text = "Ngôn ngữ", AutoSize = true, Location = new Point(22, 192) }, _ngonNgu,
                new Label { Text = "Chỉ cho biện pháp thi công", AutoSize = true, ForeColor = KieuDang.ChuPhu, Location = new Point(308, 192), Font = KieuDang.Phong(8.5f) },
                new Label { Text = "Ngày khởi công", AutoSize = true, Location = new Point(22, 230) }, _ngay, _chuNhat, _mo, ghiChu, _xuat, huy,
            });
            foreach (var o in new[] { _kienTruc, _ketCau, _thiCong, _word, _pdf }) o.CheckedChanged += (_, _) => CapNhat();
            AcceptButton = _xuat;
            CancelButton = huy;
            CapNhat();
        }

        private void CapNhat()
        {
            _ngay.Enabled = _chuNhat.Enabled = _ngonNgu.Enabled = _thiCong.Checked;
            _xuat.Enabled = (_kienTruc.Checked || _ketCau.Checked || _thiCong.Checked) && (_word.Checked || _pdf.Checked);
        }
    }
}
