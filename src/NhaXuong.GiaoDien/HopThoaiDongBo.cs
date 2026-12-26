using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.UngDung.DongBo;

namespace NhaXuong.GiaoDien
{
    /// <summary>Duyệt các chỗ sửa tay đọc được từ bản vẽ CAD: bỏ dấu chọn chỗ không muốn nhận, xem các nét phần mềm chưa hiểu, rồi áp dụng.</summary>
    public sealed class HopThoaiDongBo : Form
    {
        /// <summary>Kết quả sau khi bấm Áp dụng.</summary>
        public KetQuaDongBo? KetQua { get; private set; }

        private readonly PhanTichSuaTay _p;
        private readonly ListView _sua = new() { Dock = DockStyle.Fill, View = View.Details, CheckBoxes = true, FullRowSelect = true, ShowItemToolTips = true };
        private readonly ListView _chua = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, ShowItemToolTips = true };
        private readonly GroupBox _nhomChua = new KhungThe("") { Dock = DockStyle.Fill };
        private readonly Button _ap = new NutBo("Áp dụng, vẽ lại các hình", chinh: true);

        public HopThoaiDongBo(PhanTichSuaTay p, KetQuaDongBo thu, string tenTep)
        {
            _p = p;
            Text = "Nhập CAD đã sửa tay: " + tenTep;
            Font = KieuDang.Phong(9.5f);
            BackColor = KieuDang.Nen; ForeColor = KieuDang.Chu;
            Size = new Size(1080, 700);
            MinimumSize = new Size(760, 480);
            StartPosition = FormStartPosition.CenterParent;

            string dau = $"Đọc được {p.HinhTimThay.Count} hình: {string.Join(", ", p.HinhTimThay.Select(h => h.Ten))}.";
            if (p.HinhKhongThay.Count > 0) dau += $"\nKhông có trong tệp (vẫn được vẽ lại theo mô hình): {string.Join(", ", p.HinhKhongThay)}.";
            var nhan = new Label { Dock = DockStyle.Top, Text = dau, AutoEllipsis = true, Height = 58, Padding = new Padding(8, 8, 8, 0) };

            _sua.Columns.Add("Chỗ sửa", 690); _sua.Columns.Add("Sửa trên hình", 320);
            foreach (var t in p.ThayDoi) _sua.Items.Add(new ListViewItem(new[] { t.MoTa, t.Hinh }) { Checked = t.Chon, Tag = t, ToolTipText = t.MoTa });
            foreach (var c in p.CanhBao.Concat(thu.GhiChu).Concat(thu.ThongBao.Select(t => t.NoiDung)))
                _canhBao.Items.Add(c);
            KieuDang.Bang(_sua); KieuDang.Bang(_chua);
            _sua.Font = _chua.Font = _canhBao.Font = KieuDang.Phong(9.5f); // không lấy theo chữ đậm của tiêu đề khung
            _canhBao.BorderStyle = BorderStyle.None;
            var nhomSua = new KhungThe(p.ThayDoi.Count == 0 ? "Không thấy chỗ sửa nào về cửa, cột, vách, trục, cao độ" : $"{p.ThayDoi.Count} chỗ sửa phần mềm hiểu (bỏ dấu chọn chỗ không muốn nhận)") { Dock = DockStyle.Fill };
            nhomSua.Controls.Add(_sua);

            _chua.Columns.Add("Hình", 230); _chua.Columns.Add("Nét chưa đưa được vào mô hình", 500); _chua.Columns.Add("Layer", 130); _chua.Columns.Add("Toạ độ trong tệp", 150);
            _nhomChua.Controls.Add(_chua);
            HienChuaHieu(thu);

            var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(6) };
            luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            luoi.RowStyles.Add(_canhBao.Items.Count > 0 ? new RowStyle(SizeType.Absolute, 110) : new RowStyle(SizeType.Absolute, 0));
            luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            var nhomCb = new KhungThe("Cần xem lại") { Dock = DockStyle.Fill, Visible = _canhBao.Items.Count > 0 };
            nhomCb.Controls.Add(_canhBao);
            luoi.Controls.Add(nhomSua, 0, 0); luoi.Controls.Add(nhomCb, 0, 1); luoi.Controls.Add(_nhomChua, 0, 2);

            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 6) };
            var dong = new NutBo("Bỏ qua") { DialogResult = DialogResult.Cancel };
            _ap.Enabled = p.ThayDoi.Count > 0;
            _ap.Click += (_, _) => ApDung();
            duoi.Controls.Add(dong); duoi.Controls.Add(_ap);
            Controls.Add(luoi); Controls.Add(nhan); Controls.Add(duoi);
            CancelButton = dong; AcceptButton = _ap;
        }

        private readonly ListBox _canhBao = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true, IntegralHeight = false, ForeColor = KieuDang.Nhac };

        private void HienChuaHieu(KetQuaDongBo k)
        {
            _nhomChua.Text = k.ChuaHieu.Count == 0 ? "Mọi nét sửa trong bản vẽ đều đã hiểu" : $"{k.ChuaHieu.Count} chỗ phần mềm chưa hiểu: bản vẽ xuất lại sẽ KHÔNG có các nét này";
            _chua.Items.Clear();
            foreach (var n in k.ChuaHieu) _chua.Items.Add(new ListViewItem(new[] { n.Hinh, n.MoTa, n.Lop, $"{n.X:0}, {n.Y:0}" }) { ToolTipText = n.MoTa });
        }

        private void ApDung()
        {
            foreach (ListViewItem i in _sua.Items) ((ThayDoi)i.Tag).Chon = i.Checked;
            Cursor = Cursors.WaitCursor;
            string tieuDe = Text; string? tinhLai;
            try { KetQua = _p.Ap(); tinhLai = _p.ThietKeLai(KetQua, s => { Text = s; Update(); }); } finally { Cursor = Cursors.Default; Text = tieuDe; }
            if (!KetQua.ThanhCong)
            {
                MessageBox.Show(this, "Chưa áp dụng được, phương án giữ nguyên:\n" + string.Join("\n", KetQua.ThongBao.Select(t => t.NoiDung)), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HienChuaHieu(KetQua);
                return;
            }
            if (tinhLai != null) MessageBox.Show(this, tinhLai, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
