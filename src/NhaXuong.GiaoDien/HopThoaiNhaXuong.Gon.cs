using System.Collections.Generic;
using System.Windows.Forms;

namespace NhaXuong.GiaoDien
{
    /// <summary>
    /// Giao diện gọn: một trang nhập duy nhất với các ô cơ bản (mặc định khi mở). Các trang chi tiết và tuỳ chọn vẽ không bị bỏ,
    /// chỉ ẩn đi; nút "Thông số đầy đủ" bật lại. Hai chế độ sửa chung một phương án nên đổi qua lại không mất dữ liệu.
    /// </summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private bool _cheDoGon = true;
        private readonly Panel _khungGon = new() { Dock = DockStyle.Fill };
        /// <summary>Các ô tuỳ chọn vẽ chỉ hiện ở chế độ đầy đủ; ở chế độ gọn vẫn giữ giá trị đang có.</summary>
        private readonly List<Control> _chiDayDu = new();
        private FlowLayoutPanel _khungTuyChon = null!;
        private readonly Button _nutCheDo = new NutBo("");

        private Button DungNutCheDo()
        {
            _tip.SetToolTip(_nutCheDo, "Đổi giữa trang nhập gọn và toàn bộ các trang thông số (mẫu, mô tả, cửa, tường, cầu trục, văn phòng, mái, cầu thang, kết cấu…). Số đã nhập giữ nguyên.");
            _nutCheDo.Click += (_, _) => { DatCheDoGon(!_cheDoGon); KiemTraVaXemTruoc(); };
            return _nutCheDo;
        }

        /// <summary>Khung nút phía dưới cao vừa đủ số hàng đang có, để không nút nào bị khuất khi cửa sổ hẹp hay nhiều tuỳ chọn.</summary>
        private void DatCaoKhungTuyChon()
        {
            int day = 0;
            foreach (Control c in _khungTuyChon.Controls) if (c.Visible) day = System.Math.Max(day, c.Bottom + c.Margin.Bottom);
            if (day > 0 && _khungTuyChon.Height != day + _khungTuyChon.Padding.Bottom) _khungTuyChon.Height = day + _khungTuyChon.Padding.Bottom;
        }

        /// <summary>Bật (true) giao diện gọn một trang, hoặc (false) toàn bộ các trang thông số.</summary>
        public void DatCheDoGon(bool gon)
        {
            _cheDoGon = gon;
            _nutCheDo.Text = gon ? "Thông số đầy đủ…" : "◂ Về giao diện gọn";
            _khungTuyChon.SuspendLayout();
            foreach (var c in _chiDayDu) c.Visible = !gon;
            _khungTuyChon.ResumeLayout(true);
            DatCaoKhungTuyChon();
            _khungGon.Visible = gon;
            _khungDayDu.Visible = !gon;
            _thongBao.Columns[1].Width = gon ? 0 : 170; // cột đường dẫn ô chỉ cần khi sửa chi tiết
            _tach.SplitterDistance = gon ? System.Math.Min(620, _tach.Width / 2) : (int)(_tach.Width * 0.55);
            _tachPhai.SplitterDistance = (int)(_tachPhai.Height * (gon ? 0.8 : 0.62));
            DungLaiTatCa();
        }

        private void DungTrangGon()
        {
            int cuon = _khungGon.Controls.Count > 0 && _khungGon.Controls[0] is ScrollableControl cu ? -cu.AutoScrollPosition.Y : 0;
            _khungGon.SuspendLayout();
            foreach (Control c in new List<Control>(System.Linq.Enumerable.Cast<Control>(_khungGon.Controls))) c.Dispose();
            _khungGon.Controls.Clear();
            _khungGon.Controls.Add(_dung.DungTrangGon(PhuongAn.Nhan.TrangGon));
            _khungGon.ResumeLayout();
            if (cuon > 0 && _khungGon.Controls[0] is ScrollableControl moi) moi.AutoScrollPosition = new System.Drawing.Point(0, cuon);
            CapNhatGon();
            ToLoiTrenO();
        }

        private void CapNhatGon()
        {
            _dung.CapNhatGhiChuCot();
            if (_cheDoGon) _dung.CapNhatTrangGon(KetQuaKiemTra?.ThanhCong == true ? KetQuaKiemTra.MoHinh : null);
        }
    }
}
