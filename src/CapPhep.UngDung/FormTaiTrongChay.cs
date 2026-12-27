using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Tính tải trọng cháy riêng của một gian phòng: q = Σ(G × Q) / S (MJ/m²), rồi ra hạng C1…C4 theo QCVN 06 Bảng C.1.
    /// Danh sách vật liệu và nhiệt trị lấy từ CauHinh/tai_trong_chay.json (có ghi nguồn, sửa được).
    /// </summary>
    internal sealed class FormTaiTrongChay : Form
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly CauHinhTaiTrongChay _ch;
        private readonly XacDinhHangChayNo _hang;
        private readonly BindingList<VatLieuGianPhong> _ds;
        private readonly DataGridView _luoi = new DataGridView
        {
            Dock = DockStyle.Fill, AutoGenerateColumns = false, AllowUserToAddRows = true, AllowUserToDeleteRows = true,
            RowHeadersWidth = 28, BackgroundColor = SystemColors.Window, EditMode = DataGridViewEditMode.EditOnEnter,
        };
        private readonly TextBox _txtDienTich = new TextBox { Width = 100 };
        private readonly Label _lblKetQua = new Label { Dock = DockStyle.Bottom, Height = 56, Font = new Font("Segoe UI", 11f, FontStyle.Bold), Padding = new Padding(8, 4, 4, 4) };

        public double TaiTrong { get; private set; }

        public FormTaiTrongChay(GianPhong g, CauHinhCapPhep ch)
        {
            _ch = ch.TaiTrongChay;
            _hang = new XacDinhHangChayNo(ch);
            Text = "Tính tải trọng cháy riêng – " + (g.Ten == "" ? "gian phòng" : g.Ten);
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5f);

            _ds = new BindingList<VatLieuGianPhong>((g.VatLieu ?? new System.Collections.Generic.List<VatLieuGianPhong>())
                .Select(v => new VatLieuGianPhong { Ten = v.Ten, KhoiLuong = v.KhoiLuong, NhietTri = v.NhietTri }).ToList());

            var cotTen = new DataGridViewComboBoxColumn
            {
                DataPropertyName = nameof(VatLieuGianPhong.Ten), HeaderText = "Vật liệu cháy", Width = 320, FlatStyle = FlatStyle.Flat,
                DataSource = _ch.VatLieu.Select(v => v.Ten).Concat(new[] { "Vật liệu khác (nhập nhiệt trị)" })
                    .Concat(_ds.Select(v => v.Ten)).Distinct().ToList(),
            };
            _luoi.Columns.Add(cotTen);
            _luoi.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(VatLieuGianPhong.KhoiLuong), HeaderText = "Khối lượng (kg)", Width = 120,
                DefaultCellStyle = { Format = "#,##0.##", FormatProvider = Vi, Alignment = DataGridViewContentAlignment.MiddleRight },
            });
            _luoi.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(VatLieuGianPhong.NhietTri), HeaderText = "Nhiệt trị thấp (MJ/kg)", Width = 140,
                DefaultCellStyle = { Format = "0.##", FormatProvider = Vi, Alignment = DataGridViewContentAlignment.MiddleRight },
            });
            _luoi.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nhiệt lượng (MJ)", Width = 130, ReadOnly = true,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, BackColor = Color.FromArgb(242, 242, 242) } });
            _luoi.DataSource = _ds;
            _luoi.DataError += (s, e) => e.ThrowException = false;
            _luoi.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _ds.Count) return;
                var v = _ds[e.RowIndex];
                if (e.ColumnIndex == 0)
                {
                    var m = _ch.VatLieu.FirstOrDefault(x => x.Ten == v.Ten);
                    if (m != null) v.NhietTri = m.NhietTri;
                    _luoi.InvalidateRow(e.RowIndex);
                }
                TinhLai();
            };
            _luoi.CurrentCellDirtyStateChanged += (s, e) => { if (_luoi.CurrentCell is DataGridViewComboBoxCell) _luoi.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            _luoi.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == 3 && e.RowIndex >= 0 && e.RowIndex < _ds.Count)
                {
                    e.Value = (_ds[e.RowIndex].KhoiLuong * _ds[e.RowIndex].NhietTri).ToString("#,##0", Vi);
                    e.FormattingApplied = true;
                }
            };
            _ds.ListChanged += (s, e) => TinhLai();

            var tren = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(4) };
            tren.Controls.Add(new Label { Text = "Diện tích gian phòng / khu đặt vật liệu (m²):", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            _txtDienTich.Text = g.DienTich > 0 ? g.DienTich.ToString("#,##0.##", Vi) : "";
            _txtDienTich.TextChanged += (s, e) => TinhLai();
            tren.Controls.Add(_txtDienTich);
            var ghiChu = new Label
            {
                Dock = DockStyle.Top, Height = 54, ForeColor = Color.DimGray,
                Text = "Kê các vật liệu cháy có trong gian phòng (hàng hóa, bao bì, pallet, dầu mỡ…). q = Σ(khối lượng × nhiệt trị) / diện tích, " +
                       $"diện tích lấy không nhỏ hơn {_ch.DienTichToiThieu:0} m². Nhiệt trị là giá trị tham khảo (tệp tai_trong_chay.json) – sửa được trong bảng. " +
                       "Kết quả chia hạng C1 > 2200; C2 1401–2200; C3 181–1400; C4 1–180 MJ/m² (QCVN 06:2022/BXD Bảng C.1).",
            };
            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(4) };
            var ok = new Button { Text = "Ghi vào gian phòng", Width = 160, Height = 30, DialogResult = DialogResult.OK };
            var huy = new Button { Text = "Hủy", Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            duoi.Controls.Add(ok); duoi.Controls.Add(huy);
            AcceptButton = ok; CancelButton = huy;
            ok.Click += (s, e) =>
            {
                _luoi.EndEdit();
                g.VatLieu = _ds.Where(v => v.KhoiLuong > 0 && v.NhietTri > 0).ToList();
                if (g.DienTich <= 0) g.DienTich = DienTich();
                g.TaiTrongChay = Math.Round(TaiTrong, 1);
                var h = (g.Hang ?? "").Trim().ToUpperInvariant();
                if (h == "" || h.StartsWith("C", StringComparison.Ordinal)) g.Hang = null;   // để phần mềm tự chia C1…C4 theo tải trọng
            };

            Controls.Add(_luoi);
            Controls.Add(ghiChu);
            Controls.Add(tren);
            Controls.Add(_lblKetQua);
            Controls.Add(duoi);
            TinhLai();
        }

        private double DienTich()
        {
            var s = _txtDienTich.Text.Trim().Replace(".", "").Replace(",", ".");
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0;
        }

        private void TinhLai()
        {
            double S = DienTich();
            TaiTrong = _ch.Tinh(_ds.Select(v => (v.KhoiLuong, v.NhietTri)), S);
            double Q = _ds.Sum(v => v.KhoiLuong * v.NhietTri);
            var hang = TaiTrong > 0 ? _hang.HangC(TaiTrong) : "–";
            _lblKetQua.Text = $"Tổng nhiệt lượng Q = {Q.ToString("#,##0", Vi)} MJ;  q = {TaiTrong.ToString("#,##0.#", Vi)} MJ/m²  →  hạng {hang}" +
                              (S > 0 && S < _ch.DienTichToiThieu ? $"  (diện tích < {_ch.DienTichToiThieu:0} m² nên lấy {_ch.DienTichToiThieu:0} m²)" : "");
            _lblKetQua.ForeColor = hang is "C1" or "C2" ? Color.FromArgb(192, 0, 0) : Color.FromArgb(0, 97, 0);
        }
    }
}
