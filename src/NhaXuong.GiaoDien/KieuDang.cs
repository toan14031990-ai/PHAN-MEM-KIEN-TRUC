using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NhaXuong.GiaoDien
{
    /// <summary>
    /// Kiểu dáng chung của các hộp thoại: nền xám rất nhạt, khung trắng bo góc viền mảnh, nút chính xanh lá đậm.
    /// Đổi màu cho cả phần mềm ở đây, không khai màu riêng ở từng trang.
    /// </summary>
    internal static class KieuDang
    {
        public static readonly Color Nen = Color.FromArgb(238, 242, 245);
        public static readonly Color Vien = Color.FromArgb(214, 222, 228);
        public static readonly Color VienO = Color.FromArgb(196, 206, 214);
        public static readonly Color Chu = Color.FromArgb(22, 45, 61);
        public static readonly Color ChuPhu = Color.FromArgb(91, 107, 120);
        public static readonly Color Xanh = Color.FromArgb(0, 122, 102);
        public static readonly Color XanhNhat = Color.FromArgb(232, 247, 241);
        public static readonly Color NenPhu = Color.FromArgb(243, 247, 250);
        public static readonly Color Tot = Color.FromArgb(0, 110, 80);
        public static readonly Color Nhac = Color.FromArgb(160, 95, 0);
        public static readonly Color Loi = Color.FromArgb(196, 30, 30);

        public static Font Phong(float co, bool dam = false) => new("Segoe UI", co, dam ? FontStyle.Bold : FontStyle.Regular);

        public static GraphicsPath BoGoc(Rectangle r, int bk)
        {
            var p = new GraphicsPath();
            int d = Math.Min(bk * 2, Math.Min(r.Width, r.Height));
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Tô nền của khung cha rồi vẽ ô bo góc có viền phủ kín điều khiển.</summary>
        public static void VeO(Graphics g, Control c, Color nen, Color vien, int bk, float net = 1f)
        {
            g.Clear(c.Parent?.BackColor ?? Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = BoGoc(new Rectangle(0, 0, c.Width - 1, c.Height - 1), bk))
            {
                using (var b = new SolidBrush(nen)) g.FillPath(b, p);
                using var but = new Pen(vien, net);
                g.DrawPath(but, p);
            }
            g.SmoothingMode = SmoothingMode.Default;
        }

        /// <summary>Bọc ô nhập trong viền mảnh bo góc. Điều khiển khác trả về nguyên. Gọi sau khi đã đặt chữ, bề rộng, lề của ô.</summary>
        public static Control Boc(Control o)
        {
            if (o is not (TextBox or ComboBox or NumericUpDown)) return o;
            var v = new VienONhap { Width = o.Width, Margin = o.Margin };
            int leX = 8, leY = 5;
            switch (o)
            {
                case TextBox t: t.BorderStyle = BorderStyle.None; break;
                case NumericUpDown n: n.BorderStyle = BorderStyle.None; leY = 4; break;
                case ComboBox c: c.FlatStyle = FlatStyle.Flat; leX = 4; leY = 2; break;
            }
            o.Margin = new Padding(0);
            v.Height = Math.Max(o.PreferredSize.Height, o.Font.Height + 2) + 2 * leY;
            o.Location = new Point(leX, leY);
            o.Width = v.Width - 2 * leX;
            v.Controls.Add(o);
            v.TheoO(o);
            // Chiều cao thật của ô chỉ chắc chắn sau khi Windows tạo ô.
            o.SizeChanged += (_, _) => v.Height = Math.Max(o.Height, o.Font.Height) + 2 * leY;
            return v;
        }

        /// <summary>Đặt nội dung nhiều dòng (danh sách, ô mô tả) vào khung viền mảnh.</summary>
        public static Panel BocKhoi(Control o, int le = 1)
        {
            var v = new VienONhap { Dock = o.Dock, Size = new Size(o.Width + 2 * le, o.Height + 2 * le), Margin = o.Margin, Padding = new Padding(le) };
            switch (o)
            {
                case TextBox t: t.BorderStyle = BorderStyle.None; break;
                case ListBox l: l.BorderStyle = BorderStyle.None; l.BackColor = Color.White; break;
                case ListView w: w.BorderStyle = BorderStyle.None; break;
            }
            o.Dock = DockStyle.Fill;
            v.Controls.Add(o);
            v.TheoO(o);
            return v;
        }

        /// <summary>Bảng danh sách: đầu cột nền nhạt chữ xám, không khung nổi.</summary>
        public static void Bang(ListView v)
        {
            v.BorderStyle = BorderStyle.None;
            v.ForeColor = Chu;
            v.OwnerDraw = true;
            v.DrawItem += (_, e) => e.DrawDefault = true;
            v.DrawSubItem += (_, e) => e.DrawDefault = true;
            v.DrawColumnHeader += (_, e) =>
            {
                using (var b = new SolidBrush(NenPhu)) e.Graphics.FillRectangle(b, e.Bounds);
                using (var but = new Pen(Vien)) e.Graphics.DrawLine(but, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                using var f = Phong(9f, true);
                var r = e.Bounds; r.X += 4; r.Width -= 4;
                TextRenderer.DrawText(e.Graphics, e.Header?.Text ?? "", f, r, ChuPhu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            };
        }
    }

    /// <summary>Khung trắng bo góc có tiêu đề đậm, thay cho GroupBox viền nổi.</summary>
    internal class KhungThe : GroupBox
    {
        /// <summary>Chỗ đặt nội dung bên trong khung.</summary>
        public static readonly Point GocNoiDung = new(12, 31);
        private readonly bool _con;

        /// <param name="con">Khung nằm trong khung khác: tiêu đề nhỏ hơn.</param>
        public KhungThe(string tieuDe, bool con = false)
        {
            _con = con;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = tieuDe;
            BackColor = Color.White;
            ForeColor = KieuDang.Chu;
            Font = KieuDang.Phong(con ? 10f : 11.5f, true);
            Padding = new Padding(12, 14, 12, 12); // với nội dung Dock = Fill, GroupBox tự chừa thêm chiều cao dòng tiêu đề
        }

        public override Size GetPreferredSize(Size de)
        {
            int r = 0, b = GocNoiDung.Y;
            foreach (Control c in Controls)
            {
                var s = c.AutoSize ? c.GetPreferredSize(Size.Empty) : c.Size;
                r = Math.Max(r, c.Left + s.Width); b = Math.Max(b, c.Top + s.Height);
            }
            r = Math.Max(r, Math.Min(720, TextRenderer.MeasureText(Text, Font).Width + 16));
            return new Size(Math.Max(MinimumSize.Width, r + 12), b + (Controls.Count > 0 ? 10 : 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            KieuDang.VeO(e.Graphics, this, BackColor, KieuDang.Vien, _con ? 6 : 9);
            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(12, 5, Width - 24, 25), ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Khung trắng bo góc không tiêu đề, dùng cho vùng xem trước và bảng kiểm tra.</summary>
    internal sealed class TamTrang : Panel
    {
        public TamTrang()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Padding = new Padding(10, 8, 10, 8);
        }
        protected override void OnPaint(PaintEventArgs e) => KieuDang.VeO(e.Graphics, this, BackColor, KieuDang.Vien, 9);
        protected override void OnPaintBackground(PaintEventArgs e) { }
    }

    /// <summary>Viền mảnh quanh ô nhập: nền theo ô (kể cả khi ô báo lỗi đổi nền hồng), viền xanh khi đang nhập.</summary>
    internal sealed class VienONhap : Panel
    {
        private Control? _o;
        private bool _dangNhap;
        public VienONhap()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.IBeam;
        }
        public void TheoO(Control o)
        {
            _o = o;
            if (o is not TextBox) Cursor = Cursors.Default;
            BackColor = o.BackColor;
            o.BackColorChanged += (_, _) => { BackColor = o.BackColor; Invalidate(); };
            o.Enter += (_, _) => { _dangNhap = true; Invalidate(); };
            o.Leave += (_, _) => { _dangNhap = false; Invalidate(); };
        }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _o?.Focus(); }
        protected override void OnPaint(PaintEventArgs e) => KieuDang.VeO(e.Graphics, this, BackColor, _dangNhap ? KieuDang.Xanh : KieuDang.VienO, 4);
        protected override void OnPaintBackground(PaintEventArgs e) { }
    }

    /// <summary>Nút bo góc: nút chính xanh lá đậm chữ trắng, nút phụ trắng viền mảnh, thẻ đang chọn nền xanh nhạt viền xanh.</summary>
    internal sealed class NutBo : Button
    {
        private readonly bool _chinh;
        private bool _tren, _nhan, _chon;
        /// <summary>Thẻ đang được chọn (dùng cho hàng thẻ chuyển trang).</summary>
        public bool DangChon { get => _chon; set { if (_chon == value) return; _chon = value; Invalidate(); } }

        public NutBo(string chu, bool chinh = false)
        {
            _chinh = chinh;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = chu;
            Font = KieuDang.Phong(9.5f, true);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Cursor = Cursors.Hand;
            Margin = new Padding(3, 3, 5, 3);
        }

        public override Size GetPreferredSize(Size de)
        {
            var s = TextRenderer.MeasureText(Text, Font);
            return new Size(s.Width + 22, s.Height + 13);
        }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _tren = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _tren = _nhan = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _nhan = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _nhan = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color nen, vien, chu;
            if (!Enabled) (nen, vien, chu) = (KieuDang.NenPhu, KieuDang.Vien, Color.FromArgb(150, 162, 172));
            else if (_chinh) { nen = _nhan ? Color.FromArgb(0, 92, 77) : _tren ? Color.FromArgb(0, 106, 89) : KieuDang.Xanh; vien = nen; chu = Color.White; }
            else if (_chon) (nen, vien, chu) = (KieuDang.XanhNhat, KieuDang.Xanh, KieuDang.Xanh);
            else (nen, vien, chu) = (_nhan ? KieuDang.Nen : _tren ? KieuDang.NenPhu : Color.White, Focused && ShowFocusCues ? KieuDang.Xanh : KieuDang.Vien, KieuDang.Chu);
            KieuDang.VeO(e.Graphics, this, nen, vien, 5);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Thẻ chọn một trong nhiều (loại cột…): thẻ đang chọn nền xanh nhạt, viền xanh.</summary>
    internal sealed class TheChon : RadioButton
    {
        public TheChon(string chu)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Appearance = Appearance.Button;
            FlatStyle = FlatStyle.Flat;
            Cursor = Cursors.Hand;
            Text = chu;
        }
        protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            KieuDang.VeO(e.Graphics, this, Checked ? KieuDang.XanhNhat : Color.White, Checked ? KieuDang.Xanh : KieuDang.Vien, 5);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Checked ? KieuDang.Xanh : KieuDang.Chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>Ô đánh dấu vẽ cùng màu với nút chính.</summary>
    internal sealed class ODau : CheckBox
    {
        public ODau()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = true;
        }
        public override Size GetPreferredSize(Size de) => VeDau.Co(this);
        protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e) => VeDau.Ve(e.Graphics, this, Checked, false);
    }

    /// <summary>Nút tròn chọn một, vẽ cùng màu với nút chính.</summary>
    internal sealed class OTron : RadioButton
    {
        public OTron()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = true;
        }
        public override Size GetPreferredSize(Size de) => VeDau.Co(this);
        protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e) => VeDau.Ve(e.Graphics, this, Checked, true);
    }

    /// <summary>Hộp gợi ý khi rê chuột. Câu dài tự xuống dòng: để một dòng thì hộp rộng bằng cả màn hình và che ô nhập bên trái.</summary>
    internal sealed class GoiYNoi : ToolTip
    {
        private const int SoChuMoiDong = 80;
        public new void SetToolTip(Control o, string? chu) =>
            base.SetToolTip(o, string.Join("\n", NhaXuong.Drawing.BoCuc.ChuDich.NgatDong(chu ?? "", SoChuMoiDong, x => x.Length)));
    }

    internal static class VeDau
    {
        private const int Canh = 15;
        public static Size Co(Control c)
        {
            var s = c.Text == "" ? Size.Empty : TextRenderer.MeasureText(c.Text, c.Font);
            return new Size(Canh + 2 + (c.Text == "" ? 0 : s.Width + 5), Math.Max(Canh + 4, s.Height + 2));
        }
        public static void Ve(Graphics g, Control c, bool dau, bool tron)
        {
            g.Clear(c.Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, (c.Height - Canh) / 2, Canh - 1, Canh - 1);
            using (var p = KieuDang.BoGoc(r, tron ? Canh : 3))
            {
                using var nen = new SolidBrush(dau && !tron ? KieuDang.Xanh : Color.White);
                using var but = new Pen(dau || c.Focused ? KieuDang.Xanh : KieuDang.VienO, 1.4f);
                g.FillPath(nen, p); g.DrawPath(but, p);
            }
            if (dau && tron) { using var b = new SolidBrush(KieuDang.Xanh); g.FillEllipse(b, r.X + 3.5f, r.Y + 3.5f, r.Width - 7f, r.Height - 7f); }
            if (dau && !tron) { using var but = new Pen(Color.White, 2f); g.DrawLines(but, new[] { new PointF(r.X + 3, r.Y + 7), new PointF(r.X + 6, r.Y + 10), new PointF(r.X + 11, r.Y + 4) }); }
            g.SmoothingMode = SmoothingMode.Default;
            if (c.Text != "")
                TextRenderer.DrawText(g, c.Text, c.Font, new Rectangle(Canh + 4, 0, c.Width - Canh - 4, c.Height), c.Enabled ? c.ForeColor : KieuDang.ChuPhu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
