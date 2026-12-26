using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NhaXuong.GiaoDien
{
    /// <summary>Bảng chọn nhỏ nổi trên hình. Là khung con của hộp thoại chứ không phải ContextMenuStrip: menu bật ra dạng cửa sổ riêng
    /// không hiện khi hộp thoại chạy trong AutoCAD.</summary>
    public sealed partial class KhungXemTruoc
    {
        private TamTrang? _bangChon;

        public bool DangMoBangChon => _bangChon != null;

        private int _lucMo;
        private int? _lucDong;
        /// <summary>Bảng chọn vừa đóng: cú bấm còn lại (bấm đúp, hoặc chính lần bấm đã làm bảng đóng) không được mở bảng lên lại.</summary>
        public bool VuaDong => _lucDong is int t && unchecked(Environment.TickCount - t) < SystemInformation.DoubleClickTime;
        /// <summary>Vừa mở bảng chọn hoặc vừa vào lúc chờ bấm chỗ: lần bấm thứ hai của một cú bấm đúp rơi vào đây, không tính là đóng bảng hay chọn chỗ.</summary>
        public bool VuaMo => unchecked(Environment.TickCount - _lucMo) < SystemInformation.DoubleClickTime;

        /// <summary>Mở bảng chọn, góc trên trái ở <paramref name="cho"/> (đẩy vào trong nếu tràn khung). Mũi tên và Enter chọn được; Esc hoặc bấm chỗ khác thì đóng.</summary>
        public void MoBangChon(Point cho, IReadOnlyList<(string Chu, Action Lam)> muc)
        {
            DongBangChon();
            if (_baoNoi != null) { _baoNoi = null; Invalidate(); }
            var nut = muc.Select((m, i) =>
            {
                var n = new NutBo(m.Chu) { AutoSize = false, TabIndex = i };
                n.Click += (_, _) => { DongBangChon(); m.Lam(); };
                return n;
            }).ToList();
            var bang = new TamTrang { Padding = Padding.Empty, TabStop = false };
            const int mep = 7, khe = 4;
            var co = nut.Select(n => n.GetPreferredSize(Size.Empty)).ToList();
            int rong = co.Max(c => c.Width), y = mep;
            for (int i = 0; i < nut.Count; i++) { nut[i].SetBounds(mep, y, rong, co[i].Height); y += co[i].Height + khe; bang.Controls.Add(nut[i]); }
            bang.Size = new Size(rong + 2 * mep, y - khe + mep);
            bang.Location = new Point(Math.Max(0, Math.Min(cho.X, Width - bang.Width)), Math.Max(0, Math.Min(cho.Y, Height - bang.Height)));
            _bangChon = bang; _lucMo = Environment.TickCount;
            Controls.Add(bang);
            bang.BringToFront();
            nut[0].Focus();
        }

        public void DongBangChon()
        {
            if (_bangChon is not { } b) return;
            _bangChon = null; _lucDong = Environment.TickCount;
            if (b.ContainsFocus) Focus();
            Controls.Remove(b);
            // Nút vừa bấm còn đang chạy sự kiện Click của nó: huỷ sau khi xong.
            if (IsHandleCreated) BeginInvoke(new Action(b.Dispose)); else b.Dispose();
        }
    }
}
