using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.GiaoDien
{
    /// <summary>Khoanh khung chữ nhật hoặc vòng tròn trên hình đang xem: kéo chuột, hoặc bấm hai lần (góc rồi góc đối diện; tâm rồi bán kính).</summary>
    public sealed partial class KhungXemTruoc
    {
        /// <summary>Các hình đang hiện, phạm vi và độ dời của từng hình trên tờ.</summary>
        private readonly List<(ToBanVe To, RectangleF Hop, PointF Dich)> _cacHinhKhoanh = new();
        private Action<ToBanVe, Diem, Diem>? _daKhoanh;
        private bool _khoanhTron, _choThaKhoanh;
        private PointF? _khoanhA;
        private PointF _khoanhB;
        private Point _khoanhBam;
        private string _nhacKhoanh = "";

        public bool DangKhoanh => _daKhoanh != null;
        /// <summary>Vào hoặc ra khỏi lúc khoanh.</summary>
        public event EventHandler? DoiKhoanh;

        /// <summary>Chờ người dùng khoanh. <paramref name="xong"/> nhận hình được khoanh và hai điểm theo toạ độ của hình: hai góc, hoặc tâm và một điểm trên vòng tròn.</summary>
        public void BatDauKhoanh(bool tron, string nhac, Action<ToBanVe, Diem, Diem> xong)
        {
            ThoiDatMoi();
            _daKhoanh = xong; _khoanhTron = tron; _nhacKhoanh = nhac; _khoanhA = null; _choThaKhoanh = false; _baoNoi = null; _lucMo = Environment.TickCount;
            Cursor = Cursors.Cross; Focus(); Invalidate(); DoiKhoanh?.Invoke(this, EventArgs.Empty);
        }

        public void ThoiKhoanh()
        {
            if (_daKhoanh == null) return;
            _daKhoanh = null; _khoanhA = null; Cursor = Cursors.Default;
            Invalidate(); DoiKhoanh?.Invoke(this, EventArgs.Empty);
        }

        private PointF VeTo(Point p) => new(_x0 + p.X / _k, _y0 + (Height - p.Y) / _k);

        private bool BamKhoanh(MouseEventArgs e)
        {
            if (_daKhoanh == null) return false;
            if (e.Button == MouseButtons.Right) { ThoiKhoanh(); return true; }
            if (e.Button != MouseButtons.Left) return false; // nút giữa: dời hình
            _choThaKhoanh = true; _khoanhBam = e.Location; _khoanhB = VeTo(e.Location);
            _khoanhA ??= _khoanhB;
            Invalidate();
            return true;
        }

        private bool DiKhoanh(MouseEventArgs e)
        {
            if (_daKhoanh == null) return false;
            Cursor = Cursors.Cross;
            if (_khoanhA != null) { _khoanhB = VeTo(e.Location); Invalidate(); }
            return true;
        }

        private bool ThaKhoanh(MouseEventArgs e)
        {
            if (_daKhoanh == null || !_choThaKhoanh || e.Button != MouseButtons.Left) return _daKhoanh != null;
            _choThaKhoanh = false; _khoanhB = VeTo(e.Location);
            var a = _khoanhA!.Value;
            // Bấm rồi thả tại chỗ là lần bấm đầu: chờ lần bấm thứ hai.
            if (Math.Abs(_khoanhB.X - a.X) * _k + Math.Abs(_khoanhB.Y - a.Y) * _k < 6) return true;
            var tam = _khoanhTron ? a : new PointF((a.X + _khoanhB.X) / 2, (a.Y + _khoanhB.Y) / 2);
            int i = _cacHinhKhoanh.FindIndex(h => h.Hop.Contains(tam));
            if (i < 0) { _khoanhA = null; Invalidate(); return true; }
            var (to, _, d) = _cacHinhKhoanh[i]; var xong = _daKhoanh; var b = _khoanhB;
            ThoiKhoanh();
            xong(to, new Diem(a.X - d.X, a.Y - d.Y), new Diem(b.X - d.X, b.Y - d.Y));
            return true;
        }

        private void VeKhoanh(Graphics g)
        {
            if (_daKhoanh == null) return;
            VeBao(g, _nhacKhoanh, KieuDang.Xanh);
            if (_khoanhA is not { } wa) return;
            var a = S(wa); var b = S(_khoanhB);
            float r = (float)Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
            var khung = _khoanhTron ? RectangleF.FromLTRB(a.X - r, a.Y - r, a.X + r, a.Y + r) : RectangleF.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
            using var nen = new SolidBrush(Color.FromArgb(40, 0, 90, 220));
            using var but = new Pen(Color.FromArgb(0, 90, 220), 2f);
            if (_khoanhTron) { g.FillEllipse(nen, khung); g.DrawEllipse(but, khung); } else { g.FillRectangle(nen, khung); g.DrawRectangle(but, khung.X, khung.Y, khung.Width, khung.Height); }
            string co = _khoanhTron ? $"Bán kính {r / _k:0}" : $"{khung.Width / _k:0} × {khung.Height / _k:0}";
            using var f = KieuDang.Phong(9f, true);
            using var chu = new SolidBrush(Color.FromArgb(0, 70, 180));
            g.DrawString(co, f, chu, khung.X, Math.Max(2, khung.Y - 20));
        }
    }
}
