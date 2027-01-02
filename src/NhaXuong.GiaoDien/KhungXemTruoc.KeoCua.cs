using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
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

        /// <summary>Bấm vào vật rồi thả ngay, không kéo: chỉ số vật, chỗ bấm trên khung.</summary>
        public Action<int, Point>? DaBam { get; set; }

        // ---------------- Đặt vật mới ----------------

        private Func<PointF, RectangleF?>? _xemDatMoi;
        private Action<PointF>? _datMoi;
        private PointF? _choDatMoi;
        private string _nhacDatMoi = "", _loiDatMoi = "";
        private Func<PointF, string>? _lyDoDatMoi;

        /// <summary>Đang chờ người dùng bấm chọn chỗ trên mặt bằng.</summary>
        public bool DangDatMoi => _xemDatMoi != null;
        /// <summary>Vào hoặc ra khỏi lúc chờ bấm chọn chỗ.</summary>
        public event EventHandler? DoiDatMoi;

        /// <summary>Chờ một lần bấm trên mặt bằng. <paramref name="xem"/> cho bóng tại con trỏ (null: chỗ không đặt được, bấm vào thì hiện câu của <paramref name="lyDo"/>); chuột phải hoặc Esc để thôi.</summary>
        public void BatDauDatMoi(string nhac, Func<PointF, RectangleF?> xem, Action<PointF> dat, Func<PointF, string>? lyDo = null)
        {
            _nhacDatMoi = nhac; _xemDatMoi = xem; _datMoi = dat; _choDatMoi = null; _baoNoi = null; _lyDoDatMoi = lyDo; _loiDatMoi = ""; _lucMo = Environment.TickCount;
            Focus(); Invalidate(); DoiDatMoi?.Invoke(this, EventArgs.Empty);
        }

        public void ThoiDatMoi()
        {
            if (_xemDatMoi == null) return;
            _xemDatMoi = null; _datMoi = null; Cursor = Cursors.Default;
            Invalidate(); DoiDatMoi?.Invoke(this, EventArgs.Empty);
        }

        private bool BamDatMoi(MouseEventArgs e)
        {
            if (_xemDatMoi == null) return false;
            if (e.Button == MouseButtons.Right) { ThoiDatMoi(); return true; }
            if (e.Button != MouseButtons.Left) return false;
            if (VuaMo) return true;
            var p = VeMatBang(e.Location);
            if (_xemDatMoi(p) == null) { _loiDatMoi = _lyDoDatMoi?.Invoke(p) ?? ""; Invalidate(); return true; }
            var dat = _datMoi; ThoiDatMoi(); dat?.Invoke(p);
            return true;
        }

        private bool DiDatMoi(MouseEventArgs e)
        {
            if (_xemDatMoi == null) return false;
            _choDatMoi = VeMatBang(e.Location);
            bool duoc = _xemDatMoi(_choDatMoi.Value) != null;
            if (duoc) _loiDatMoi = "";
            Cursor = duoc ? Cursors.Cross : Cursors.No;
            Invalidate();
            return true;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys phim)
        {
            if (phim == Keys.Escape && DangMoBangChon) { DongBangChon(); return true; }
            if (phim == Keys.Enter && _nhanEnter is { } nhan && _bangChon?.Controls.OfType<TextBox>().Any(t => t.Focused) == true) { nhan(); return true; }
            if (phim is Keys.Up or Keys.Down && _bangChon is { } bang) { bang.SelectNextControl(bang.Controls.Cast<Control>().FirstOrDefault(c => c.Focused), phim == Keys.Down, true, false, true); return true; }
            if (phim == Keys.Escape && DangDatMoi) { ThoiDatMoi(); return true; }
            if (phim == Keys.Escape && DangKhoanh) { ThoiKhoanh(); return true; }
            return base.ProcessCmdKey(ref msg, phim);
        }

        private void VeDatMoi(Graphics g)
        {
            if (_xemDatMoi == null) return;
            if (_choDatMoi is { } p && _xemDatMoi(p) is { } bong) ToBong(g, bong);
            if (_loiDatMoi != "") VeBao(g, _loiDatMoi, KieuDang.Loi); else VeBao(g, _nhacDatMoi, KieuDang.Xanh);
        }

        /// <summary>Bóng nằm đúng chỗ vật sẽ về khi thả; vật mảnh như đường cắt thì vẽ thành vạch đậm.</summary>
        private void ToBong(Graphics g, RectangleF vung)
        {
            var bong = RaManHinh(vung); bong.Inflate(1, 1);
            using var dam = new SolidBrush(Color.FromArgb(150, 0, 90, 220));
            g.FillRectangle(dam, bong);
        }

        /// <summary>Khoanh cam mọi vật bấm được, để thấy ngay cửa nào chọn được.</summary>
        private bool _khoanhVat;
        /// <summary>Các vật từ chỉ số này trở đi là cửa đã xóa: khoanh đỏ nét đứt, bấm vào để lấy lại.</summary>
        private int _dauDaXoa = int.MaxValue;
        /// <summary>Vật chỉ bấm chọn: nhấn giữ rồi kéo trên vật này thì dời hình như kéo chỗ trống.</summary>
        public Func<int, bool>? ChiBam { get; set; }
        /// <summary>Đang giữ chuột kéo một vật.</summary>
        public bool DangKeoVat => _dangKeoVat >= 0;

        /// <summary>Các vật kéo được trên hình đang hiện, vật được ưu tiên bấm trúng đứng trước; rỗng khi hình không phải mặt bằng xưởng.</summary>
        public void DatVatKeo(IReadOnlyList<RectangleF> vat, bool khoanh = false, int dauDaXoa = int.MaxValue) { _dauDaXoa = dauDaXoa; _vatKeo = vat; _khoanhVat = khoanh; _dangKeoVat = -1; ThoiDatMoi(); ThoiKhoanh(); DongBangChon(); }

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
                if (_keo == null) Cursor = VatTai(e.Location) >= 0 || CuaMatDungTai(e.Location) != null ? Cursors.Hand : Cursors.Default;
                return false;
            }
            _daDiChuyen |= Math.Abs(e.X - _bam.X) + Math.Abs(e.Y - _bam.Y) > 5;
            if (_daDiChuyen && ChiBam?.Invoke(_dangKeoVat) == true) { _dangKeoVat = -1; _keo = _bam; Cursor = Cursors.Default; return false; }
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
            if (_daDiChuyen) DaTha?.Invoke(i, _bamMb, VeMatBang(e.Location)); else DaBam?.Invoke(i, e.Location);
        }

        private void VeKeoCua(Graphics g)
        {
            if (_khoanhVat)
            {
                VeKhoanhMatDung(g);
                using var nen = new SolidBrush(Color.FromArgb(60, 255, 140, 0));
                using var vien = new Pen(Color.FromArgb(230, 110, 0), 2f);
                using var nenXoa = new SolidBrush(Color.FromArgb(45, 215, 30, 30));
                using var vienXoa = new Pen(Color.FromArgb(205, 25, 25), 2f) { DashStyle = DashStyle.Dash };
                for (int i = 0; i < _vatKeo.Count; i++)
                {
                    var v = _vatKeo[i]; bool xoa = i >= _dauDaXoa;
                    // Trên tờ tổng hợp cửa chỉ vài điểm ảnh: khoanh rộng tối thiểu 14 điểm cho dễ thấy, dễ bấm.
                    var r = RaManHinh(v); r.Inflate(Math.Max(2, (14 - r.Width) / 2), Math.Max(2, (14 - r.Height) / 2));
                    g.FillRectangle(xoa ? nenXoa : nen, r); g.DrawRectangle(xoa ? vienXoa : vien, r.X, r.Y, r.Width, r.Height);
                    if (xoa) { g.DrawLine(vienXoa, r.Left, r.Top, r.Right, r.Bottom); g.DrawLine(vienXoa, r.Left, r.Bottom, r.Right, r.Top); }
                }
            }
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
                    ToBong(g, cho.Bong);
                }
            }
            if (_baoNoi is { } b) VeBao(g, b.Chu, b.Mau);
        }

        private void VeBao(Graphics g, string noiDung, Color mau)
        {
            using var f = KieuDang.Phong(9.5f, true);
            var khung = ChoBao(g, noiDung, f);
            using var nen = new SolidBrush(Color.FromArgb(240, 255, 253, 235));
            using var but = new Pen(mau);
            using var chu = new SolidBrush(mau);
            g.FillRectangle(nen, khung);
            g.DrawRectangle(but, khung.X, khung.Y, khung.Width, khung.Height);
            g.DrawString(noiDung, f, chu, new RectangleF(khung.X + 7, khung.Y + 4, khung.Width - 12, khung.Height - 6));
        }

        /// <summary>Chỗ đặt dòng báo: góc dưới phải; trên tờ tổng hợp thì tìm chỗ trống giữa các hình, thu hẹp dòng nếu cần, không còn chỗ nào thì che ít nhất.</summary>
        private RectangleF ChoBao(Graphics g, string noiDung, Font f)
        {
            var hinh = _cacHop.Select(h => { var a = S(new PointF(h.Left, h.Bottom)); return new RectangleF(a.X, a.Y, h.Width * _k, h.Height * _k); }).ToList();
            RectangleF tot = RectangleF.Empty; float itNhat = float.MaxValue;
            foreach (int rong in new[] { 430, 320, 230 })
            {
                var co = g.MeasureString(noiDung, f, Math.Max(100, Math.Min(rong, Width - 32)));
                float w = co.Width + 14, h = co.Height + 8;
                for (float y = Height - h - 8; y >= 8; y -= 16)
                    for (float x = Width - w - 8; x >= 8; x -= 24)
                    {
                        var r = new RectangleF(x, y, w, h);
                        float che = hinh.Sum(k => { var c = RectangleF.Intersect(k, r); return c.Width * c.Height; });
                        if (che < itNhat) { itNhat = che; tot = r; }
                        if (itNhat <= 0) return tot;
                    }
                if (tot.IsEmpty) tot = new RectangleF(Width - w - 8, Height - h - 8, w, h);
            }
            return tot;
        }
    }
}
