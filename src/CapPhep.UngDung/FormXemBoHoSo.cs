using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CapPhep.Core.MoHinh;
using CapPhep.TepTin;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Xem bộ hồ sơ: trái là danh sách văn bản, giữa là bản xem (chữ đỏ = tự điền, nền vàng = còn thiếu),
    /// phải là bảng "Điền / sửa": sửa thông tin chữ đỏ, điền các ô vàng rồi bấm Áp dụng để lập lại cả bộ; xuất PDF cả bộ.
    /// </summary>
    internal sealed class FormXemBoHoSo : Form
    {
        private KetQuaXuatBoHoSo _bo;
        private List<VanBanHoSo> _ds = new List<VanBanHoSo>();
        private readonly HoSoDuAn _hs;
        private readonly Func<KetQuaXuatBoHoSo?> _lapLai;
        private readonly bool _tam;
        private readonly ListBox _danhSach = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10f), IntegralHeight = false, HorizontalScrollbar = true };
        private readonly Label _thongTin = new Label { Dock = DockStyle.Bottom, Height = 70, Padding = new Padding(4), Font = new Font("Segoe UI", 9f), ForeColor = Color.DimGray };
        private readonly RichTextBox _xem = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.None, DetectUrls = false, WordWrap = true };
        private readonly Label _tieuDeXem = new Label { Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(4, 0, 0, 0), AutoEllipsis = true };
        private readonly TrackBar _thuPhong = new TrackBar { Minimum = 50, Maximum = 150, Value = 90, TickFrequency = 25, Width = 130, SmallChange = 10, LargeChange = 10 };
        private readonly DataGridView _dien = new DataGridView
        {
            Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, BackgroundColor = SystemColors.Window,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells, SelectionMode = DataGridViewSelectionMode.CellSelect, Font = new Font("Segoe UI", 9f),
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize, EditMode = DataGridViewEditMode.EditOnEnter,
        };

        /// <summary>Dòng sửa: thông tin chữ đỏ (có hàm ghi vào hồ sơ) hoặc ô vàng (khóa gợi ý).</summary>
        private sealed class DongDien
        {
            public Action<HoSoDuAn, string>? Ghi;
            public string? GoiY;
            public string GiaTriCu = "";
        }

        public FormXemBoHoSo(KetQuaXuatBoHoSo bo, HoSoDuAn hs, string ghiChu, bool tam, Action? luu, Func<KetQuaXuatBoHoSo?> lapLai)
        {
            _bo = bo; _hs = hs; _tam = tam; _lapLai = lapLai;
            Text = (tam ? "Xem trước bộ hồ sơ (chưa lưu)" : "Bộ hồ sơ đã xuất") + " – " + Path.GetFileName(bo.ThuMuc);
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1500, 880);
            MinimumSize = new Size(900, 520);
            Font = new Font("Segoe UI", 9.5f);
            KeyPreview = true;

            var nhac = new Label
            {
                Dock = DockStyle.Top, AutoSize = false, Height = string.IsNullOrWhiteSpace(ghiChu) ? 30 : 52, Padding = new Padding(6, 4, 6, 4),
                BackColor = Color.FromArgb(255, 242, 204),
                Text = "Bấm từng văn bản bên trái để xem. Chữ ĐỎ = phần mềm tự điền; nền VÀNG = còn thiếu. Sửa/điền ở bảng bên phải rồi bấm \"Áp dụng\" – cả bộ được lập lại." +
                       (string.IsNullOrWhiteSpace(ghiChu) ? "" : "\n" + ghiChu.Trim()),
            };

            // trái | (giữa | phải)
            var tach = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
            var tach2 = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel2 };
            tach.Panel1.Controls.Add(_danhSach);
            tach.Panel1.Controls.Add(_thongTin);
            tach.Panel1.Controls.Add(new Label { Dock = DockStyle.Top, Height = 26, Text = "Văn bản trong bộ hồ sơ", Font = new Font("Segoe UI", 10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            tach.Panel2.Controls.Add(tach2);
            tach2.Panel1.Controls.Add(_xem);
            tach2.Panel1.Controls.Add(_tieuDeXem);

            _dien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mục", Width = 170, ReadOnly = true, DefaultCellStyle = { WrapMode = DataGridViewTriState.True } });
            _dien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nội dung (gõ để sửa / điền)", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DefaultCellStyle = { WrapMode = DataGridViewTriState.True } });
            _dien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số chỗ", Width = 52, ReadOnly = true });
            var apDung = new Button { Text = "✔  ÁP DỤNG – LẬP LẠI CẢ BỘ (Ctrl+Enter)", Dock = DockStyle.Bottom, Height = 38, Font = new Font("Segoe UI", 10f, FontStyle.Bold), BackColor = Color.FromArgb(198, 224, 180), FlatStyle = FlatStyle.Flat };
            apDung.Click += (s, e) => ApDung();
            tach2.Panel2.Controls.Add(_dien);
            tach2.Panel2.Controls.Add(apDung);
            tach2.Panel2.Controls.Add(new Label { Dock = DockStyle.Top, Height = 40, Text = "ĐIỀN / SỬA\nRê chuột lên ô vàng để xem câu chứa ô đó", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), BackColor = Color.FromArgb(221, 235, 247) });

            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
            Button Nut(string t, EventHandler h, bool dam = false)
            {
                var b = new Button { Text = t, AutoSize = true, Height = 30, Padding = new Padding(8, 0, 8, 0) };
                if (dam) { b.Font = new Font(Font, FontStyle.Bold); b.BackColor = Color.FromArgb(198, 224, 180); }
                b.Click += h; duoi.Controls.Add(b); return b;
            }
            Nut("Đóng", (s, e) => Close());
            if (luu != null) Nut("💾 Lưu bộ hồ sơ vào thư mục…", (s, e) => { Close(); luu(); }, true);
            else
            {
                Nut("📂 Mở thư mục", (s, e) => Mo(_bo.ThuMuc));
                Nut("📄 Xuất PDF cả bộ", (s, e) => XuatPdf(), true);
            }
            Nut("📝 Mở bằng Word", (s, e) => { if (_danhSach.SelectedIndex >= 0) Mo(_ds[_danhSach.SelectedIndex].DuongDan); });
            duoi.Controls.Add(_thuPhong);
            duoi.Controls.Add(new Label { Text = "Cỡ chữ xem:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            if (tam) duoi.Controls.Add(new Label { Text = "Xuất PDF: lưu bộ hồ sơ trước.", AutoSize = true, Padding = new Padding(0, 8, 12, 0), ForeColor = Color.DimGray });
            _thuPhong.ValueChanged += (s, e) => DatThuPhong();

            Controls.Add(tach);
            Controls.Add(duoi);
            Controls.Add(nhac);

            _danhSach.SelectedIndexChanged += (s, e) => Xem();
            _danhSach.DoubleClick += (s, e) => { if (_danhSach.SelectedIndex >= 0) Mo(_ds[_danhSach.SelectedIndex].DuongDan); };
            KeyDown += (s, e) => { if (e.Control && e.KeyCode == Keys.Enter) { ApDung(); e.Handled = true; e.SuppressKeyPress = true; } };
            Shown += (s, e) =>
            {
                tach.SplitterDistance = Math.Min(330, ClientSize.Width / 4);
                try { tach2.SplitterDistance = Math.Max(300, tach2.Width - 470); } catch (Exception) { }
                NapLai(0);
            };
        }

        // ------------------------------------------------------------ danh sách, xem
        private void NapLai(int chon)
        {
            _ds = _bo.VanBan.Where(v => File.Exists(v.DuongDan)).ToList();
            _danhSach.BeginUpdate();
            _danhSach.Items.Clear();
            foreach (var v in _ds) _danhSach.Items.Add(v.TenTep.Replace(".docx", ""));
            _danhSach.EndUpdate();
            NapBangDien();
            if (_danhSach.Items.Count > 0) _danhSach.SelectedIndex = Math.Min(Math.Max(chon, 0), _danhSach.Items.Count - 1);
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
            catch (Exception ex) { _xem.Text = "Không xem trước được tệp này (" + ex.Message + "). Bấm \"Mở bằng Word\" để xem."; }
            finally { Cursor = Cursors.Default; }
        }

        private void DatThuPhong()
        {
            try { _xem.ZoomFactor = 1f; _xem.ZoomFactor = _thuPhong.Value / 100f; } catch (ArgumentException) { }
        }

        // ------------------------------------------------------------ bảng điền / sửa
        private void NapBangDien()
        {
            _dien.Rows.Clear();
            void TieuDe(string t, Color nen)
            {
                int i = _dien.Rows.Add(t, "", "");
                var r = _dien.Rows[i];
                r.ReadOnly = true;
                r.DefaultCellStyle.BackColor = nen;
                r.DefaultCellStyle.Font = new Font(_dien.Font, FontStyle.Bold);
            }
            void Truong(string ten, string gt, Action<HoSoDuAn, string> ghi)
            {
                int i = _dien.Rows.Add(ten, gt, "");
                _dien.Rows[i].Tag = new DongDien { Ghi = ghi, GiaTriCu = gt };
                _dien.Rows[i].Cells[1].Style.ForeColor = Color.FromArgb(192, 0, 0);
            }
            TieuDe("THÔNG TIN TỰ ĐIỀN (chữ đỏ) – sửa ở đây là sửa luôn trang 1", Color.FromArgb(252, 228, 214));
            Truong("Tên dự án", _hs.TenDuAn, (h, v) => h.TenDuAn = v);
            Truong("Chủ đầu tư", _hs.NhaDauTu, (h, v) => h.NhaDauTu = v);
            Truong("Mã số dự án (GCN)", _hs.MaSoDuAn, (h, v) => h.MaSoDuAn = v);
            Truong("Cơ quan cấp GCN", _hs.CoQuanCapGcn, (h, v) => h.CoQuanCapGcn = v);
            Truong("Ngày cấp GCN", _hs.NgayCapGcn, (h, v) => h.NgayCapGcn = v);
            Truong("Mã số doanh nghiệp", _hs.MaSoDoanhNghiep, (h, v) => h.MaSoDoanhNghiep = v);
            Truong("Địa chỉ trụ sở", _hs.DiaChiTruSo, (h, v) => h.DiaChiTruSo = v);
            Truong("Người đại diện", _hs.NguoiDaiDien, (h, v) => h.NguoiDaiDien = v);
            Truong("Chức vụ", _hs.ChucVuNguoiDaiDien, (h, v) => h.ChucVuNguoiDaiDien = v);
            Truong("Điện thoại", _hs.SoDienThoai, (h, v) => h.SoDienThoai = v);
            Truong("Địa điểm xây dựng", _hs.DiaDiem, (h, v) => h.DiaDiem = v);
            Truong("Quy mô công suất", _hs.QuyMo, (h, v) => h.QuyMo = v);
            Truong("Tiến độ thực hiện", _hs.TienDoThucHien, (h, v) => h.TienDoThucHien = v);
            Truong("Thời hạn hoạt động", _hs.ThoiHanHoatDong, (h, v) => h.ThoiHanHoatDong = v);
            Truong("Đơn vị tư vấn", _hs.DonViTuVan, (h, v) => h.DonViTuVan = v);

            List<OTrong> o;
            try { o = XemTruocWord.TimOTrong(_ds.Where(v => v.Ma != "KetQua").Select(v => (v.DuongDan, v.TenTep.Replace(".docx", "")))); }
            catch (Exception) { o = new List<OTrong>(); }
            TieuDe($"Ô CÒN THIẾU (nền vàng): {o.Count} loại, {o.Sum(x => x.SoCho)} chỗ – điền một lần, mọi chỗ cùng gợi ý được điền", Color.FromArgb(255, 242, 0));
            foreach (var x in o.OrderByDescending(x => x.SoCho))
            {
                int i = _dien.Rows.Add(x.GoiY, "", x.SoCho.ToString());
                var r = _dien.Rows[i];
                r.Tag = new DongDien { GoiY = x.GoiY };
                r.Cells[0].Style.BackColor = Color.FromArgb(255, 242, 0);
                r.Cells[0].ToolTipText = "Có trong: " + string.Join("; ", x.VanBan) + "\n\n" + string.Join("\n\n", x.ViDu);
                r.Cells[1].ToolTipText = r.Cells[0].ToolTipText;
            }
            if (_hs.DienThem.Count > 0)
            {
                TieuDe("ĐÃ ĐIỀN TRƯỚC ĐÓ (xóa nội dung để trả lại ô vàng)", Color.FromArgb(226, 239, 218));
                foreach (var kv in _hs.DienThem)
                {
                    int i = _dien.Rows.Add(kv.Key, kv.Value, "");
                    _dien.Rows[i].Tag = new DongDien { GoiY = kv.Key, GiaTriCu = kv.Value };
                    _dien.Rows[i].Cells[1].Style.ForeColor = Color.FromArgb(192, 0, 0);
                }
            }
        }

        private void ApDung()
        {
            _dien.EndEdit();
            bool doi = false;
            foreach (DataGridViewRow r in _dien.Rows)
            {
                if (r.Tag is not DongDien d) continue;
                var gt = (Convert.ToString(r.Cells[1].Value) ?? "").Trim();
                if (gt == d.GiaTriCu.Trim()) continue;
                doi = true;
                if (d.Ghi != null) d.Ghi(_hs, gt);
                else if (d.GoiY != null)
                {
                    if (gt == "") _hs.DienThem.Remove(d.GoiY);
                    else _hs.DienThem[d.GoiY] = gt;
                }
            }
            if (!doi) { MessageBox.Show(this, "Chưa có gì thay đổi.", "Áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            int chon = _danhSach.SelectedIndex;
            try
            {
                Cursor = Cursors.WaitCursor;
                var moi = _lapLai();
                if (moi != null) _bo = moi;
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, "Không ghi được (tệp Word đang mở?): " + ex.Message + "\nĐóng Word rồi bấm Áp dụng lại.", "Áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { Cursor = Cursors.Default; }
            NapLai(chon);
        }

        // ------------------------------------------------------------ PDF
        private void XuatPdf()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var vb = _ds.Where(v => v.Ma != "KetQua" && v.Ma != "DanhMuc").ToList();
                var ten = Path.GetFileName(_bo.ThuMuc).Replace("Bộ hồ sơ - ", "");
                var kq = ChuyenPdf.Chuyen(vb, _bo.ThuMuc, ten);
                Cursor = Cursors.Default;
                var tb = $"Đã chuyển {kq.Tep.Count}/{vb.Count} văn bản sang PDF bằng {kq.CongCu}" +
                         (kq.TepGop != null ? $"\nTệp gộp để nộp trực tuyến: {Path.GetFileName(kq.TepGop)}" : "") +
                         (kq.Loi.Count > 0 ? "\n\nLỗi:\n" + string.Join("\n", kq.Loi) : "") + "\n\nMở thư mục PDF?";
                if (MessageBox.Show(this, tb, "Xuất PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes) Mo(kq.ThuMuc);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(this, ex.Message, "Không xuất được PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Mo(string duongDan)
        {
            try { Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không mở được", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
