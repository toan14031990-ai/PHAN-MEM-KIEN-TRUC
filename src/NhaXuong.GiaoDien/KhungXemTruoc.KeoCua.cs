using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NhaXuong.GiaoDien
{
    /// <summary>Kéo cửa ngay trên mặt bằng của khung xem trước: bấm vào cửa, kéo sang gian khác rồi thả. Toạ độ trao đổi với hộp thoại là toạ độ mặt bằng, mm.</summary>
    public sealed partial class KhungXemTruoc
    {
        /// <summary>Độ dời của mặt bằng trong tờ đang hiện so với toạ độ mặt bằng thật.</summary>
        private PointF _dichMatBang;
        private IReadOnlyList<RectangleF> _cuaKeo = Array.Empty<RectangleF>();
        private int _cuaDangKeo = -1;
        private PointF _chuotMb;
        private Point _bamCua;
        private bool _daDiChuyen;
        private (string Chu, Color Mau)? _baoNoi;

        /// <summary>Ô tường dưới con trỏ (hình chữ nhật cần tô) khi đang kéo cửa có chỉ số cho trước; null là không thả được ở đó.</summary>
        public Func<PointF, RectangleF?>? TimGian { get; set; }
        /// <summary>Đã thả cửa (chỉ số trong danh sách) tại một điểm trên mặt bằng.</summary>
        public Action<int, PointF>? DaThaCua { get; set; }

        /// <summary>Các cửa kéo được trên hình đang hiện; rỗng khi hình không phải mặt bằng tầng 1.</summary>
        public void DatCuaKeo(IReadOnlyList<RectangleF> cua) { _cuaKeo = cua; _cuaDangKeo = -1; }

        /// <summary>Dòng báo nổi trên hình, mất đi ở lần bấm chuột sau.</summary>
        public void BaoNoi(string chu, Color mau) { _baoNoi = chu == "" ? null : (chu, mau); Invalidate(); }

        /// <summary>Bán kính bắt điểm theo mm mặt bằng: 10 điểm ảnh, để cửa nhỏ trên màn hình vẫn bấm trúng.</summary>
        public float XaBatDiem => 10 / Math.Max(_k, 1e-9f);

        private PointF VeMatBang(Point p) => new(_x0 + p.X / _k - _dichMatBang.X, _y0 + (Height - p.Y) / _k - _dichMatBang.Y);
        private RectangleF RaManHinh(RectangleF r)
        {
            var a = S(new PointF(r.Left + _dichMatBang.X, r.Bottom + _dichMatBang.Y)); var b = S(new PointF(r.Right + _dichMatBang.X, r.Top + _dichMatBang.Y));
            return RectangleF.FromLTRB(a.X, a.Y, b.X, b.Y);
        }

        private int CuaTai(Point p)
        {
            if (_be == null) return -1;
            var w = VeMatBang(p);
            for (int i = 0; i < _cuaKeo.Count; i++) { var r = _cuaKeo[i]; r.Inflate(XaBatDiem, XaBatDiem); if (r.Contains(w)) return i; }
            return -1;
        }

        private bool BatDauKeoCua(MouseEventArgs e)
        {
            if (_baoNoi != null) { _baoNoi = null; Invalidate(); }
            if (e.Button != MouseButtons.Left || (_cuaDangKeo = CuaTai(e.Location)) < 0) return false;
            _chuotMb = VeMatBang(e.Location); _bamCua = e.Location; _daDiChuyen = false;
            Invalidate();
            return true;
        }

        private bool DangKeoCua(MouseEventArgs e)
        {
            if (_cuaDangKeo < 0)
            {
                if (_keo == null) Cursor = CuaTai(e.Location) >= 0 ? Cursors.Hand : Cursors.Default;
                return false;
            }
            _daDiChuyen |= Math.Abs(e.X - _bamCua.X) + Math.Abs(e.Y - _bamCua.Y) > 5;
            _chuotMb = VeMatBang(e.Location);
            Cursor = !_daDiChuyen || TimGian?.Invoke(_chuotMb) != null ? Cursors.Hand : Cursors.No;
            Invalidate();
            return true;
        }

        private void ThaCua(MouseEventArgs e)
        {
            if (_cuaDangKeo < 0) return;
            int i = _cuaDangKeo; _cuaDangKeo = -1;
            Cursor = Cursors.Default;
            Invalidate();
            if (_daDiChuyen) DaThaCua?.Invoke(i, VeMatBang(e.Location));
        }

        private void VeKeoCua(Graphics g)
        {
            if (_cuaDangKeo >= 0 && _cuaDangKeo < _cuaKeo.Count)
            {
                var cua = _cuaKeo[_cuaDangKeo];
                using (var but = new Pen(Color.FromArgb(0, 90, 220), 2f)) { var r = RaManHinh(cua); r.Inflate(3, 3); g.DrawRectangle(but, r.X, r.Y, r.Width, r.Height); }
                if (_daDiChuyen && TimGian?.Invoke(_chuotMb) is RectangleF o)
                {
                    var r = RaManHinh(o); r.Inflate(2, 2);
                    using var nen = new SolidBrush(Color.FromArgb(70, 0, 170, 70));
                    g.FillRectangle(nen, r);
                    // Bóng cửa nằm giữa ô, đúng chỗ cửa sẽ về khi thả.
                    float dai = Math.Max(cua.Width, cua.Height) * _k;
                    bool ngang = r.Width >= r.Height;
                    var bong = ngang ? new RectangleF(r.X + r.Width / 2 - dai / 2, r.Y, dai, r.Height) : new RectangleF(r.X, r.Y + r.Height / 2 - dai / 2, r.Width, dai);
                    using var dam = new SolidBrush(Color.FromArgb(170, 0, 90, 220));
                    g.FillRectangle(dam, bong);
                }
            }
            if (_baoNoi is { } b)
            {
                using var f = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                var co = g.MeasureString(b.Chu, f, Math.Max(100, Math.Min(430, Width - 32)));
                var khung = new RectangleF(Width - co.Width - 22, Height - co.Height - 16, co.Width + 14, co.Height + 8);
                using var nen = new SolidBrush(Color.FromArgb(240, 255, 253, 235));
                using var but = new Pen(b.Mau);
                using var chu = new SolidBrush(b.Mau);
                g.FillRectangle(nen, khung);
                g.DrawRectangle(but, khung.X, khung.Y, khung.Width, khung.Height);
                g.DrawString(b.Chu, f, chu, new RectangleF(khung.X + 7, khung.Y + 4, co.Width + 2, co.Height + 2));
            }
        }
    }
}
