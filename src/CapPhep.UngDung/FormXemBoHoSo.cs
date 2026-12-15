using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CapPhep.TepTin;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Xem bộ hồ sơ: bên trái danh sách văn bản, bấm vào văn bản nào thì khung bên phải hiện bản xem trước
    /// (chữ đỏ = phần mềm tự điền, nền vàng = còn thiếu) để kiểm tra trước khi mở Word.
    /// </summary>
    internal sealed class FormXemBoHoSo : Form
    {
        private readonly List<VanBanHoSo> _ds;
        private readonly string _thuMuc;
        private readonly ListBox _danhSach = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10f), IntegralHeight = false, HorizontalScrollbar = true };
        private readonly Label _thongTin = new Label { Dock = DockStyle.Bottom, Height = 70, Padding = new Padding(4), Font = new Font("Segoe UI", 9f), ForeColor = Color.DimGray };
        private readonly RichTextBox _xem = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.None, DetectUrls = false, WordWrap = true };
        private readonly Label _tieuDeXem = new Label { Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(4, 0, 0, 0) };
        private readonly TrackBar _thuPhong = new TrackBar { Minimum = 50, Maximum = 150, Value = 90, TickFrequency = 25, Width = 140, SmallChange = 10, LargeChange = 10 };

        /// <param name="ghiChu">dòng nhắc ở đầu (số liệu mẫu, ô còn thiếu…)</param>
        /// <param name="luu">khác null khi đang xem bản tạm: nút "Lưu bộ hồ sơ" gọi hàm này.</param>
        public FormXemBoHoSo(string thuMuc, List<VanBanHoSo> ds, string ghiChu, Action? luu)
        {
            _thuMuc = thuMuc;
            _ds = ds.Where(v => File.Exists(v.DuongDan)).ToList();
            Text = (luu != null ? "Xem trước bộ hồ sơ (chưa lưu)" : "Bộ hồ sơ đã xuất") + " – " + Path.GetFileName(thuMuc);
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1280, 820);
            MinimumSize = new Size(800, 500);
            Font = new Font("Segoe UI", 9.5f);

            var nhac = new Label
            {
                Dock = DockStyle.Top, AutoSize = false, Height = string.IsNullOrWhiteSpace(ghiChu) ? 28 : 52, Padding = new Padding(6, 4, 6, 4),
                BackColor = Color.FromArgb(255, 242, 204),
                Text = "Bấm vào từng văn bản bên trái để xem bên phải. Chữ ĐỎ = phần mềm tự điền (kiểm tra lại); nền VÀNG = còn thiếu, phải điền." +
                       (string.IsNullOrWhiteSpace(ghiChu) ? "" : "\n" + ghiChu.Trim()),
            };

            var tach = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
            tach.Panel1.Controls.Add(_danhSach);
            tach.Panel1.Controls.Add(_thongTin);
            tach.Panel1.Controls.Add(new Label { Dock = DockStyle.Top, Height = 26, Text = "Văn bản trong bộ hồ sơ (" + _ds.Count + ")", Font = new Font("Segoe UI", 10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            tach.Panel2.Controls.Add(_xem);
            tach.Panel2.Controls.Add(_tieuDeXem);

            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
            Button Nut(string t, EventHandler h, bool dam = false)
            {
                var b = new Button { Text = t, AutoSize = true, Height = 30, Padding = new Padding(8, 0, 8, 0) };
                if (dam) { b.Font = new Font(Font, FontStyle.Bold); b.BackColor = Color.FromArgb(198, 224, 180); }
                b.Click += h; duoi.Controls.Add(b); return b;
            }
            Nut("Đóng", (s, e) => Close());
            if (luu != null) Nut("💾 Lưu bộ hồ sơ vào thư mục…", (s, e) => { Close(); luu(); }, true);
            else Nut("📂 Mở thư mục", (s, e) => Mo(_thuMuc));
            Nut("📝 Mở bằng Word", (s, e) => { if (_danhSach.SelectedIndex >= 0) Mo(_ds[_danhSach.SelectedIndex].DuongDan); });
            var lblCo = new Label { Text = "Cỡ chữ xem:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
            duoi.Controls.Add(_thuPhong);
            duoi.Controls.Add(lblCo);
            _thuPhong.ValueChanged += (s, e) => DatThuPhong();

            Controls.Add(tach);
            Controls.Add(duoi);
            Controls.Add(nhac);

            foreach (var v in _ds) _danhSach.Items.Add(v.TenTep);
            _danhSach.SelectedIndexChanged += (s, e) => Xem();
            _danhSach.DoubleClick += (s, e) => { if (_danhSach.SelectedIndex >= 0) Mo(_ds[_danhSach.SelectedIndex].DuongDan); };
            Shown += (s, e) =>
            {
                tach.SplitterDistance = Math.Min(420, ClientSize.Width / 3);
                if (_danhSach.Items.Count > 0) _danhSach.SelectedIndex = 0;
            };
        }

        private void Xem()
        {
            if (_danhSach.SelectedIndex < 0) return;
            var v = _ds[_danhSach.SelectedIndex];
            _tieuDeXem.Text = v.TenVanBan;
            _thongTin.Text = (v.NopCho != "" ? "Nộp: " + v.NopCho + "\n" : "") + (v.CanCu != "" ? "Căn cứ: " + v.CanCu : "");
            try
            {
                Cursor = Cursors.WaitCursor;
                _xem.Rtf = XemTruocWord.Rtf(v.DuongDan);
                DatThuPhong();
                _xem.SelectionStart = 0;
                _xem.ScrollToCaret();
            }
            catch (Exception ex)
            {
                _xem.Text = "Không xem trước được tệp này (" + ex.Message + "). Bấm \"Mở bằng Word\" để xem.";
            }
            finally { Cursor = Cursors.Default; }
        }

        private void DatThuPhong()
        {
            try { _xem.ZoomFactor = 1f; _xem.ZoomFactor = _thuPhong.Value / 100f; } catch (ArgumentException) { }
        }

        private void Mo(string duongDan)
        {
            try { Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không mở được", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
