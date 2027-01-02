using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.GiaoDien
{
    /// <summary>Ô chọn màu trên trang gọn: bấm vào ô thì mở bảng màu có tên. Phương án vẫn lưu tên màu dạng chữ như ô nhập ở "Thông số đầy đủ".</summary>
    internal sealed partial class TrinhDungO
    {
        private Control DungOMau(NutTruong n)
        {
            (byte R, byte G, byte B)? macDinh = n.DuongDan switch
            {
                KichThuocCoBan.MauVach => MauMatNgoai.TamSang,
                KichThuocCoBan.MauVachDam => MauMatNgoai.TamDam,
                _ => null, // màu viền mặc định theo từng mẫu mặt tiền
            };
            return new OMau(n.Chuoi, macDinh, ten =>
            {
                if (n.DatChuoi(ten) == null) _pa.DanhDauDaSua();
            });
        }

        /// <summary>Ô tích phối hai màu cho tường dọc nhà; bỏ tích thì ô màu thứ hai mờ đi.</summary>
        private void NoiXenKe(CheckBox tich, Control mauThuHai)
        {
            mauThuHai.Enabled = tich.Checked;
            tich.CheckedChanged += (_, _) => mauThuHai.Enabled = tich.Checked;
        }
    }

    /// <summary>Nút hiện màu đang chọn: ô màu, tên màu và mũi tên mở bảng.</summary>
    internal sealed class OMau : Button
    {
        private readonly (byte R, byte G, byte B)? _macDinh;
        private readonly Action<string> _ghi;
        private string _ten;
        private bool _tren;
        private BangMau? _bang;
        private int? _lucDong;

        public OMau(string? ten, (byte R, byte G, byte B)? macDinh, Action<string> ghi)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            (_ten, _macDinh, _ghi) = (ten?.Trim() ?? "", macDinh, ghi);
            Size = new Size(220, 28);
            Cursor = Cursors.Hand;
            DatTenDoc();
        }

        private void DatTenDoc() => AccessibleName = "Màu: " + ChuHien;
        private string ChuHien => _ten == "" ? "Mặc định" : _ten;

        private void Dat(string ten)
        {
            if (ten == _ten) return;
            _ten = ten; DatTenDoc(); Invalidate();
            _ghi(ten);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _tren = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _tren = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            KieuDang.VeO(e.Graphics, this, !Enabled || _tren ? KieuDang.NenPhu : Color.White, Focused || _bang != null ? KieuDang.Xanh : KieuDang.Vien, 5);
            int canh = Height - 12;
            var o = new Rectangle(7, 6, canh + 8, canh);
            var mau = _ten == "" ? _macDinh : MauMatNgoai.TheoTen(_ten) is { } m ? ((byte)m.R, (byte)m.G, (byte)m.B) : null;
            VeMau(e.Graphics, o, mau, Enabled);
            var chu = Enabled ? KieuDang.Chu : Color.FromArgb(150, 162, 172);
            TextRenderer.DrawText(e.Graphics, ChuHien, Font, new Rectangle(o.Right + 6, 0, Width - o.Right - 28, Height), chu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            int x = Width - 18, y = Height / 2 - 2;
            using var but = new Pen(KieuDang.ChuPhu, 1.5f);
            e.Graphics.DrawLines(but, new[] { new Point(x, y), new Point(x + 4, y + 4), new Point(x + 8, y) });
        }

        /// <summary>Ô màu có viền mảnh; chưa biết màu (theo mẫu, hoặc tên lạ) thì để trắng có gạch chéo.</summary>
        internal static void VeMau(Graphics g, Rectangle o, (byte R, byte G, byte B)? mau, bool bat = true)
        {
            var c = mau is { } m ? Color.FromArgb(bat ? 255 : 90, m.R, m.G, m.B) : Color.White;
            using (var co = new SolidBrush(c)) g.FillRectangle(co, o);
            using var but = new Pen(Color.FromArgb(170, 180, 188));
            if (mau == null) g.DrawLine(but, o.Left, o.Bottom, o.Right, o.Top);
            g.DrawRectangle(but, o);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            // Chính cú bấm vừa đóng bảng (bấm lại vào ô để đóng) không được mở bảng lên lại.
            if (_bang != null || _lucDong is int t && unchecked(Environment.TickCount - t) < SystemInformation.DoubleClickTime) return;
            if (FindForm() is not { } f) return;
            _bang = new BangMau(this, _ten, _macDinh, Dat, () => { _bang = null; _lucDong = Environment.TickCount; if (!IsDisposed) Invalidate(); });
            _bang.Mo(f);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _bang?.Dong(false);
            base.Dispose(disposing);
        }
    }

    /// <summary>Bảng màu nổi dưới ô chọn. Là khung con của hộp thoại chứ không phải menu bật ra, vì menu không hiện khi hộp thoại chạy trong AutoCAD.</summary>
    internal sealed class BangMau : TamTrang
    {
        private const int Cot = 5, RongO = 92, CaoO = 54, Mep = 8;
        private readonly Control _chu;
        private readonly Action _khiDong;
        private readonly List<Control> _nghe = new();
        private readonly List<ScrollableControl> _ngheCuon = new();
        private bool _daDong, _dangChonMauKhac;

        public BangMau(Control chu, string ten, (byte R, byte G, byte B)? macDinh, Action<string> chon, Action khiDong)
        {
            (_chu, _khiDong) = (chu, khiDong);
            Padding = Padding.Empty; TabStop = false;
            var ds = MauMatNgoai.BangChon;
            for (int i = 0; i < ds.Length; i++)
            {
                string t = ds[i];
                var (r, g, b) = MauMatNgoai.TheoTen(t)!.Value;
                var o = new NutMau(t, ((byte)r, (byte)g, (byte)b), string.Equals(t, ten, StringComparison.OrdinalIgnoreCase)) { TabIndex = i };
                o.SetBounds(Mep + i % Cot * RongO, Mep + i / Cot * CaoO, RongO, CaoO);
                o.Click += (_, _) => { Dong(true); chon(t); };
                Controls.Add(o);
            }
            int y = Mep + (ds.Length + Cot - 1) / Cot * CaoO + 6;
            var md = new NutBo("Mặc định") { AutoSize = false, TabIndex = ds.Length, DangChon = ten == "" };
            var khac = new NutBo("Màu khác…") { AutoSize = false, TabIndex = ds.Length + 1, DangChon = ten != "" && !ds.Contains(ten, StringComparer.OrdinalIgnoreCase) };
            var c1 = md.GetPreferredSize(Size.Empty); var c2 = khac.GetPreferredSize(Size.Empty);
            md.SetBounds(Mep, y, c1.Width, c1.Height); khac.SetBounds(md.Right + 8, y, c2.Width, c2.Height);
            md.Click += (_, _) => { Dong(true); chon(""); };
            khac.Click += (_, _) =>
            {
                using var d = new ColorDialog { FullOpen = true, AnyColor = true };
                if ((MauMatNgoai.TheoTen(ten) ?? (macDinh is { } m ? (m.R, m.G, m.B) : null)) is { } dau) d.Color = Color.FromArgb(dau.R, dau.G, dau.B);
                _dangChonMauKhac = true;
                var kq = d.ShowDialog(FindForm());
                _dangChonMauKhac = false;
                Dong(true);
                if (kq == DialogResult.OK) chon(MauMatNgoai.TenTuyY(d.Color.R, d.Color.G, d.Color.B));
            };
            Controls.Add(md); Controls.Add(khac);
            Size = new Size(Cot * RongO + 2 * Mep, y + c1.Height + Mep);
        }

        public void Mo(Form f)
        {
            var o = f.RectangleToClient(_chu.RectangleToScreen(_chu.ClientRectangle));
            int y = o.Bottom + 2 + Height <= f.ClientSize.Height ? o.Bottom + 2 : Math.Max(0, o.Top - 2 - Height);
            Location = new Point(Math.Max(0, Math.Min(o.Left, f.ClientSize.Width - Width)), y);
            f.Controls.Add(this);
            BringToFront();
            Nghe(f);
            for (var c = _chu.Parent; c != null; c = c.Parent)
                if (c is ScrollableControl s) { s.Scroll += KhiCuon; _ngheCuon.Add(s); }
            f.SizeChanged += KhiDoiCo;
            (Controls.OfType<NutMau>().FirstOrDefault(n => n.DangChon) ?? Controls[0]).Focus();
        }

        /// <summary>Bấm vào bất cứ chỗ nào khác của hộp thoại thì đóng bảng, kể cả chỗ không nhận con trỏ nhập.</summary>
        private void Nghe(Control c)
        {
            if (c == this) return;
            c.MouseDown += KhiBamNgoai; _nghe.Add(c);
            foreach (Control con in c.Controls) Nghe(con);
        }

        private void KhiBamNgoai(object? sender, MouseEventArgs e) => Dong(false);
        private void KhiCuon(object? sender, ScrollEventArgs e) => Dong(false);
        private void KhiDoiCo(object? sender, EventArgs e) => Dong(false);
        protected override void OnLeave(EventArgs e) { base.OnLeave(e); if (!_dangChonMauKhac) Dong(false); }

        protected override bool ProcessDialogKey(Keys phim)
        {
            if (phim == Keys.Escape) { Dong(true); return true; } // không để Esc đóng cả hộp thoại
            int buoc = phim switch { Keys.Left => -1, Keys.Right => 1, Keys.Up => -Cot, Keys.Down => Cot, _ => 0 };
            if (buoc == 0) return base.ProcessDialogKey(phim);
            var o = Controls.Cast<Control>().OrderBy(c => c.TabIndex).ToList();
            int i = o.FindIndex(c => c.Focused);
            o[Math.Max(0, Math.Min(o.Count - 1, i + buoc))].Focus();
            return true;
        }

        public void Dong(bool veO)
        {
            if (_daDong) return;
            _daDong = true;
            foreach (var c in _nghe) c.MouseDown -= KhiBamNgoai;
            foreach (var s in _ngheCuon) s.Scroll -= KhiCuon;
            var f = FindForm();
            if (f != null) f.SizeChanged -= KhiDoiCo;
            _khiDong();
            if (veO && !_chu.IsDisposed) _chu.Focus();
            // Nút vừa bấm còn đang chạy sự kiện của nó: huỷ sau khi xong.
            if (f is { IsHandleCreated: true, IsDisposed: false })
            {
                Visible = false;
                f.BeginInvoke(new Action(() => { f.Controls.Remove(this); Dispose(); }));
            }
        }

        /// <summary>Một ô trong bảng: mảng màu, tên bên dưới; màu đang dùng có viền xanh đậm.</summary>
        private sealed class NutMau : Button
        {
            private readonly (byte R, byte G, byte B) _mau;
            private bool _tren;
            public bool DangChon { get; }

            public NutMau(string ten, (byte R, byte G, byte B) mau, bool dangChon)
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                (_mau, DangChon) = (mau, dangChon);
                Text = AccessibleName = ten;
                Font = KieuDang.Phong(8.5f);
                Cursor = Cursors.Hand;
            }
            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _tren = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _tren = false; Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Color.White);
                var o = new Rectangle(5, 4, Width - 11, Height - 25);
                OMau.VeMau(e.Graphics, o, _mau);
                if (DangChon || Focused || _tren)
                {
                    using var but = new Pen(DangChon || Focused ? KieuDang.Xanh : KieuDang.ChuPhu, DangChon ? 3f : 1.5f);
                    o.Inflate(1, 1); e.Graphics.DrawRectangle(but, o);
                }
                TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(0, Height - 20, Width, 18), DangChon ? KieuDang.Xanh : KieuDang.Chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
        }
    }
}
