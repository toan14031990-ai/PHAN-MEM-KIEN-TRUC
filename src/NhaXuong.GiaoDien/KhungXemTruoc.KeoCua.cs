using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NhaXuong.GiaoDien
{
    /// <summary>Kéo cửa, buồng thang ngay trên mặt bằng của khung xem trước: bấm vào vật, kéo sang gian khác rồi thả. Toạ độ trao đổi với hộp thoại là toạ độ mặt bằng, mm.</summary>
    public sealed partial class KhungXemTruoc
    {
        /// <summary>Độ dời của mặt bằng trong tờ đang hiện so với toạ độ mặt bằng thật.</summary>
        private PointF _dichMatBang;
        private IReadOnlyList<RectangleF> _vatKeo = Array.Empty<RectangleF>();
        private int _dangKeoVat = -1;
        private PointF _chuotMb, _bamMb;
        private Point _bam;
        private bool _daDiChuyen;
        private (string Chu, Color Mau)? _baoNoi;

        /// <summary>Chỗ vật có chỉ số cho trước sẽ về nếu bấm ở điểm thứ nhất, thả ở điểm thứ hai: vùng đang nhắm (có thể không có) và bóng của vật; null là không thả được.</summary>
        public Func<int, PointF, PointF, (RectangleF? Vung, RectangleF Bong)?>? XemCho { get; set; }
        /// <summary>Đã thả vật: chỉ số, điểm bấm, điểm thả trên mặt bằng.</summary>
        public Action<int, PointF, PointF>? DaTha { get; set; }

        /// <summary>Các vật kéo được trên hình đang hiện, vật được ưu tiên bấm trúng đứng trước; rỗng khi hình không phải mặt bằng xưởng.</summary>
        public void DatVatKeo(IReadOnlyList<RectangleF> vat) { _vatKeo = vat; _dangKeoVat = -1; }

        /// <summary>Dòng báo nổi trên hình, mất đi ở lần bấm chuột sau.</summary>
        public void BaoNoi(string chu, Color mau) { _baoNoi = chu == "" ? null : (chu, mau); Invalidate(); }

        /// <summary>Bán kính bắt điểm theo mm mặt bằng: 10 điểm ảnh, để vật nhỏ trên màn hình vẫn bấm trúng.</summary>
        public float XaBatDiem => 10 / Math.Max(_k, 1e-9f);

        private PointF VeMatBang(Point p) => new(_x0 + p.X / _k - _dichMatBang.X, _y0 + (Height - p.Y) / _k - _dichMatBang.Y);
        private RectangleF RaManHinh(RectangleF r)
        {
            var a = S(new PointF(r.Left + _dichMatBang.X, r.Bottom + _dichMatBang.Y)); var b = S(new PointF(r.Right + _dichMatBang.X, r.Top + _dichMatBang.Y));
            return RectangleF.FromLTRB(a.X, a.Y, b.X, b.Y);
        }

        private int VatTai(Point p)
        {
            if (_be == null) return -1;
            var w = VeMatBang(p);
            // Trúng hẳn vào vật nào thì lấy vật đó; không thì lấy vật gần con trỏ nhất trong vòng bắt điểm.
            int chon = -1; float gan = XaBatDiem;
            for (int i = 0; i < _vatKeo.Count; i++)
            {
                var r = _vatKeo[i];
                if (r.Contains(w)) return i;
                float dx = Math.Max(0, Math.Max(r.Left - w.X, w.X - r.Right)), dy = Math.Max(0, Math.Max(r.Top - w.Y, w.Y - r.Bottom)), d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d < gan) { gan = d; chon = i; }
            }
            return chon;
        }

        private bool BatDauKeoCua(MouseEventArgs e)
        {
            if (_baoNoi != null) { _baoNoi = null; Invalidate(); }
            if (e.Button != MouseButtons.Left || (_dangKeoVat = VatTai(e.Location)) < 0) return false;
            _chuotMb = _bamMb = VeMatBang(e.Location); _bam = e.Location; _daDiChuyen = false;
            Invalidate();
            return true;
        }

        private bool DangKeoCua(MouseEventArgs e)
        {
            if (_dangKeoVat < 0)
            {
                if (_keo == null) Cursor = VatTai(e.Location) >= 0 ? Cursors.Hand : Cursors.Default;
                return false;
            }
            _daDiChuyen |= Math.Abs(e.X - _bam.X) + Math.Abs(e.Y - _bam.Y) > 5;
            _chuotMb = VeMatBang(e.Location);
            Cursor = !_daDiChuyen || XemCho?.Invoke(_dangKeoVat, _bamMb, _chuotMb) != null ? Cursors.Hand : Cursors.No;
            Invalidate();
            return true;
        }

        private void ThaCua(MouseEventArgs e)
        {
            if (_dangKeoVat < 0) return;
            int i = _dangKeoVat; _dangKeoVat = -1;
            Cursor = Cursors.Default;
            Invalidate();
            if (_daDiChuyen) DaTha?.Invoke(i, _bamMb, VeMatBang(e.Location));
        }

        private void VeKeoCua(Graphics g)
        {
            if (_dangKeoVat >= 0 && _dangKeoVat < _vatKeo.Count)
            {
                var vat = _vatKeo[_dangKeoVat];
                using (var but = new Pen(Color.FromArgb(0, 90, 220), 2f)) { var r = RaManHinh(vat); r.Inflate(3, 3); g.DrawRectangle(but, r.X, r.Y, r.Width, r.Height); }
                if (_daDiChuyen && XemCho?.Invoke(_dangKeoVat, _bamMb, _chuotMb) is { } cho)
                {
                    if (cho.Vung is { } vung)
                    {
                        var r = RaManHinh(vung); r.Inflate(2, 2);
                        using var nen = new SolidBrush(Color.FromArgb(70, 0, 170, 70));
                        g.FillRectangle(nen, r);
                    }
                    // Bóng nằm đúng chỗ vật sẽ về khi thả.
                    var bong = RaManHinh(cho.Bong); bong.Inflate(1, 1);
                    using var dam = new SolidBrush(Color.FromArgb(150, 0, 90, 220));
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
