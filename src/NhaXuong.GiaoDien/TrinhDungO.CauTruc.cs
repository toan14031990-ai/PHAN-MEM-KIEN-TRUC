using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;

namespace NhaXuong.GiaoDien
{
    /// <summary>Ô "Cầu trục" của trang gọn: có / không, sức nâng, nhịp có cầu trục; các số còn lại do <see cref="CauTrucCoBan"/> chọn.</summary>
    internal sealed partial class TrinhDungO
    {
        private const string DuongCauTruc = "cauTruc";
        private CauTrucCoBan? _cauTruc;
        private Label? _moTaCauTruc;
        private FlowLayoutPanel? _hangNhipCauTruc;
        /// <summary>Các ô chỉ hiện khi chọn "Có"; hàng nhịp còn cần nhà từ hai nhịp.</summary>
        private readonly List<Control> _oSucNang = new(), _oNhipCauTruc = new();

        /// <summary>Chọn lại đỉnh ray theo kích thước nhà vừa nhập; gọi trước khi dựng mô hình ở giao diện gọn.</summary>
        public void CapNhatCauTruc()
        {
            if (_moTaCauTruc is { IsDisposed: false } && _cauTruc != null && ReferenceEquals(_cauTruc.CongTrinh, _pa.CongTrinh)) _cauTruc.CapNhat();
        }

        private int ThemOCauTruc(TableLayoutPanel bang, int h, Color mau)
        {
            if (_cauTruc == null || !ReferenceEquals(_cauTruc.CongTrinh, _pa.CongTrinh)) _cauTruc = new CauTrucCoBan(_pa.CongTrinh);
            var ct = _cauTruc;
            _oSucNang.Clear(); _oNhipCauTruc.Clear();
            Label Nhan(string t) => new() { Text = t, AutoSize = false, Width = 200, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 1, 3, 1), Font = KieuDang.Phong(10f), ForeColor = mau };

            var coKhong = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(3, 1, 3, 1) };
            foreach (var (ten, co) in new[] { ("Có", true), ("Không", false) })
            {
                var r = new OTron { Text = ten, Margin = new Padding(3, 4, 14, 3), Checked = ct.Co == co, Font = KieuDang.Phong(10f), ForeColor = mau };
                r.CheckedChanged += (_, _) =>
                {
                    if (!r.Checked || ct.Co == co) return;
                    ct.DatCo(co);
                    HienOCauTruc();
                    _pa.DanhDauDaSua();
                };
                _tip.SetToolTip(r, co ? "Nhà có cầu trục: nhập sức nâng, phần mềm tự chọn đỉnh ray và khoảng cách ray tới cột." : "Nhà không có cầu trục.");
                coKhong.Controls.Add(r);
            }
            bang.Controls.Add(Nhan("Nhà có cầu trục"), 0, h); bang.Controls.Add(coKhong, 1, h++);
            OTheoDuongDan[DuongCauTruc] = coKhong;

            var sucNang = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, Width = 120, Margin = new Padding(3, 1, 3, 1), Font = KieuDang.Phong(10f), ForeColor = mau, Tag = DuongCauTruc };
            foreach (var t in CauTrucCoBan.SucNangHayDung) sucNang.Items.Add(So(t));
            sucNang.Text = ct.SucNang is double q ? So(q) : ct.Co ? "" : So(CauTrucCoBan.SucNangMacDinh);
            _tip.SetToolTip(sucNang, "Chọn trong danh sách hoặc gõ số tấn. Áp dụng cho mọi nhịp có cầu trục.");
            sucNang.TextChanged += (_, _) =>
            {
                if (!ct.Co || sucNang.Text.Trim() == "") { _loi.SetError(sucNang, ""); return; }
                string? loi = NutTruong.DocSo(sucNang.Text, out var v) ? v == ct.SucNang ? null : ct.DatSucNang(v) ?? "" : "Nhập sức nâng bằng số tấn, ví dụ 5.";
                _loi.SetError(sucNang, loi ?? "");
                if (loi == "") _pa.DanhDauDaSua();
            };
            var oSucNang = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            var nhanQ = Nhan("Sức nâng");
            oSucNang.Controls.Add(Boc(sucNang));
            oSucNang.Controls.Add(new Label { Text = "tấn", AutoSize = true, Margin = new Padding(3, 8, 3, 0), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.ChuPhu });
            bang.Controls.Add(nhanQ, 0, h); bang.Controls.Add(oSucNang, 1, h++);
            _oSucNang.AddRange(new Control[] { nhanQ, oSucNang });

            _hangNhipCauTruc = new FlowLayoutPanel { AutoSize = true, WrapContents = true, MaximumSize = new Size(340, 0), Margin = new Padding(3, 1, 3, 1), ForeColor = mau };
            var nhanN = Nhan("Đặt ở nhịp");
            bang.Controls.Add(nhanN, 0, h); bang.Controls.Add(_hangNhipCauTruc, 1, h); bang.SetColumnSpan(_hangNhipCauTruc, 2); h++;
            _oNhipCauTruc.AddRange(new Control[] { nhanN, _hangNhipCauTruc });

            _moTaCauTruc = new Label { AutoSize = true, MaximumSize = new Size(560, 0), Margin = new Padding(3, 3, 3, 0), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.ChuPhu };
            bang.Controls.Add(_moTaCauTruc, 0, h); bang.SetColumnSpan(_moTaCauTruc, 3);
            _oSucNang.Add(_moTaCauTruc);
            HienOCauTruc();
            return h + 1;
        }

        private static string So(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

        /// <summary>Hiện / ẩn các ô theo lựa chọn, và ghi lại dòng đỉnh ray sau mỗi lần dựng mô hình.</summary>
        private void HienOCauTruc()
        {
            if (_cauTruc == null || _moTaCauTruc is not { IsDisposed: false } || !ReferenceEquals(_cauTruc.CongTrinh, _pa.CongTrinh)) return;
            var (chu, thieu) = _cauTruc.MoTa();
            _moTaCauTruc.Text = chu;
            _moTaCauTruc.ForeColor = thieu ? KieuDang.Nhac : KieuDang.ChuPhu;
            DungONhipCauTruc();
            foreach (var o in _oSucNang) o.Visible = _cauTruc.Co;
            foreach (var o in _oNhipCauTruc) o.Visible = _cauTruc.Co && _cauTruc.SoNhip > 1;
        }

        /// <summary>Mỗi nhịp một ô tích; dựng lại khi số nhịp đổi, còn lại chỉ cập nhật dấu tích.</summary>
        private void DungONhipCauTruc()
        {
            var ct = _cauTruc!; var hang = _hangNhipCauTruc!;
            if (hang.Controls.Count != ct.SoNhip)
            {
                hang.SuspendLayout();
                foreach (var c in hang.Controls.Cast<Control>().ToList()) c.Dispose();
                hang.Controls.Clear();
                for (int i = 1; i <= ct.SoNhip; i++)
                {
                    int nhip = i;
                    var o = new CheckBox { Text = nhip.ToString(CultureInfo.InvariantCulture), AutoSize = true, Checked = ct.CoTaiNhip(nhip), Margin = new Padding(3, 4, 10, 3), Font = KieuDang.Phong(10f) };
                    _tip.SetToolTip(o, $"Nhịp {nhip}, đếm từ trục A. Bỏ cầu trục ở mọi nhịp thì chọn \"Không\" ở trên.");
                    o.CheckedChanged += (_, _) =>
                    {
                        if (o.Checked == ct.CoTaiNhip(nhip)) return;
                        if (!ct.DatNhip(nhip, o.Checked)) { o.Checked = true; return; } // nhịp cuối cùng còn cầu trục
                        _pa.DanhDauDaSua();
                    };
                    hang.Controls.Add(o);
                }
                hang.ResumeLayout(true);
            }
            else foreach (var (o, i) in hang.Controls.Cast<CheckBox>().Select((o, i) => (o, i))) o.Checked = ct.CoTaiNhip(i + 1);
        }
    }
}
