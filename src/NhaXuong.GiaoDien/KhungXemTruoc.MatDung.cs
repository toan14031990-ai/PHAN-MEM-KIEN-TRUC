using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.GiaoDien
{
    /// <summary>Bấm vào cửa, cửa sổ, ô chớp trên mặt đứng. Nhấn giữ rồi kéo vẫn là dời hình.</summary>
    public sealed partial class KhungXemTruoc
    {
        private (CuaDinhVi Cua, bool DaXoa)? _bamMatDung;

        /// <summary>Bấm trúng một cửa trên mặt đứng: cửa, đã xóa hay còn, chỗ bấm trên khung.</summary>
        public Action<CuaDinhVi, bool, Point>? DaBamMatDung { get; set; }

        private IEnumerable<(CuaDinhVi Cua, bool DaXoa, RectangleF O)> CacCuaMatDung()
        {
            foreach (var (to, _, d) in _cacHinhKhoanh)
                foreach (var c in to.CuaMatDung)
                    if (!c.DaXoa || _khoanhVat)
                    {
                        var a = S(new PointF((float)c.X0 + d.X, (float)c.Y1 + d.Y)); var b = S(new PointF((float)c.X1 + d.X, (float)c.Y0 + d.Y));
                        yield return (c.Cua, c.DaXoa, RectangleF.FromLTRB(a.X, a.Y, b.X, b.Y));
                    }
        }

        /// <summary>Cửa dưới con trỏ, nới 3 điểm ảnh cho ô nhỏ; nhiều cửa trùng chỗ thì lấy ô nhỏ nhất, cửa còn trước cửa đã xóa.</summary>
        private (CuaDinhVi Cua, bool DaXoa)? CuaMatDungTai(Point p)
        {
            if (_be == null) return null;
            (CuaDinhVi, bool)? chon = null; float nho = float.MaxValue;
            foreach (var (c, xoa, o) in CacCuaMatDung())
            {
                var r = o; r.Inflate(3, 3); float dt = r.Width * r.Height * (xoa ? 1000 : 1);
                if (dt < nho && r.Contains(p)) { nho = dt; chon = (c, xoa); }
            }
            return chon;
        }

        private void BatDauBamMatDung(MouseEventArgs e) { _bam = e.Location; _bamMatDung = e.Button == MouseButtons.Left ? CuaMatDungTai(e.Location) : null; }

        private bool ThaMatDung(MouseEventArgs e)
        {
            if (_bamMatDung is not { } b) return false;
            _bamMatDung = null;
            if (Math.Abs(e.X - _bam.X) + Math.Abs(e.Y - _bam.Y) <= 5) DaBamMatDung?.Invoke(b.Cua, b.DaXoa, e.Location);
            return true;
        }

        private void VeKhoanhMatDung(Graphics g)
        {
            using var nen = new SolidBrush(Color.FromArgb(45, 255, 140, 0));
            using var vien = new Pen(Color.FromArgb(230, 110, 0), 1.5f);
            using var nenXoa = new SolidBrush(Color.FromArgb(45, 215, 30, 30));
            using var vienXoa = new Pen(Color.FromArgb(205, 25, 25), 1.5f) { DashStyle = DashStyle.Dash };
            foreach (var (_, xoa, o) in CacCuaMatDung())
            {
                var r = o; r.Inflate(1, 1);
                g.FillRectangle(xoa ? nenXoa : nen, r); g.DrawRectangle(xoa ? vienXoa : vien, r.X, r.Y, r.Width, r.Height);
                if (xoa) { g.DrawLine(vienXoa, r.Left, r.Top, r.Right, r.Bottom); g.DrawLine(vienXoa, r.Left, r.Bottom, r.Right, r.Top); }
            }
        }
    }
}
