using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.GiaoDien
{
    /// <summary>Một hình đã dựng sẵn để vẽ nhanh trên màn hình (toạ độ thế giới, mm).</summary>
    internal sealed class HinhGdi
    {
        public PointF[] Diem = Array.Empty<PointF>();
        public bool Kin;
        public bool To;
        public Color Mau;
        /// <summary>Kiểu nét của layer; null = nét liền.</summary>
        public NetGdi? Net;
        public string? Chu;
        public float CaoChu;
        public float Goc;
        public CanLe CanLe;
    }

    /// <summary>Kiểu nét đứt (mm giấy) kèm mẫu số tỷ lệ của hình.</summary>
    internal sealed class NetGdi
    {
        public NetGdi(IReadOnlyList<double> doan, double tyLe) { Doan = doan; TyLe = tyLe; }
        public IReadOnlyList<double> Doan { get; }
        public double TyLe { get; }
    }

    /// <summary>
    /// Mặt vẽ GDI+ cho khung xem trước: nhận đúng các lệnh mà bộ ghi DXF và lớp vẽ AutoCAD nhận (<see cref="IBeMatVe"/>),
    /// dựng danh sách hình theo toạ độ thế giới. Cung / tròn đổi thành đa tuyến; block bung ra lúc chèn.
    /// </summary>
    public sealed class BeMatGdi : IBeMatVe
    {
        internal readonly List<HinhGdi> Hinh = new();
        private readonly Dictionary<string, List<HinhGdi>> _khoi = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Color> _mauLop = new(StringComparer.OrdinalIgnoreCase);
        private List<HinhGdi>? _dangKhoi;
        private string? _tenKhoi;
        private bool _trongLayout;

        public void BatDau(ChuanBanVe chuan, double ltScale)
        {
            var kieu = chuan.KieuNet.GroupBy(n => n.Ten, StringComparer.OrdinalIgnoreCase).ToDictionary(n => n.Key, n => n.First().Doan, StringComparer.OrdinalIgnoreCase);
            foreach (var l in chuan.Layer)
            {
                _mauLop[l.Ten] = MauAci(l.Mau);
                if (kieu.TryGetValue(l.KieuNet, out var d) && d.Count > 1) _doanLop[l.Ten] = d;
            }
            _coChuKt = chuan.CoChu.KichThuoc;
        }
        private double _coChuKt = 2.5;
        private readonly Dictionary<string, IReadOnlyList<double>> _doanLop = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, NetGdi> _netLop = new(StringComparer.OrdinalIgnoreCase);
        private double _tyLeNet = 1;

        public void TyLeNet(double tyLe) { _tyLeNet = tyLe; _netLop.Clear(); }
        private NetGdi? Net(string lop)
        {
            if (_netLop.TryGetValue(lop, out var n)) return n;
            return _doanLop.TryGetValue(lop, out var d) ? _netLop[lop] = new NetGdi(d, _tyLeNet) : null;
        }

        /// <summary>Màu ACI trên nền trắng, cùng bảng với bản in PDF (<see cref="MauNenTrang"/>); 7 là đen nhạt cho dịu mắt.</summary>
        public static Color MauAci(short aci)
        {
            var (r, g, b) = MauNenTrang.Lay(aci);
            return r + g + b == 0 ? Color.FromArgb(25, 25, 25) : Color.FromArgb(r, g, b);
        }

        private Color Mau(string lop) => _mauLop.TryGetValue(lop, out var m) ? m : Color.FromArgb(25, 25, 25);
        private void Them(HinhGdi h) { if (!_trongLayout) (_dangKhoi ?? Hinh).Add(h); }
        private static PointF P(Diem d) => new((float)d.X, (float)d.Y);

        public string KieuKichThuoc(int tyLe, double? coChu = null) => "NX_KT_" + tyLe;
        public bool CoKhoi(string ten) => _khoi.ContainsKey(ten);
        public void BatDauKhoi(string ten) { _tenKhoi = ten; _dangKhoi = new List<HinhGdi>(); }
        public void ChenKhoiNgoai(NguonKhoiNgoai nguon) { }
        public void KetThucKhoi() { _khoi[_tenKhoi!] = _dangKhoi!; _dangKhoi = null; }
        // Xem trước chỉ hiện model space: bỏ phần khung giấy của layout.
        public void BatDauLayout(string ten, string khoGiay, double rong, double cao) => _trongLayout = true;
        public void KhungNhin(Diem tamGiay, double rongGiay, double caoGiay, Diem tamModel, double caoModel, string lop) { }
        public void VeModel() => _trongLayout = false;

        public void Duong(string lop, Diem dau, Diem cuoi) => Them(new HinhGdi { Diem = new[] { P(dau), P(cuoi) }, Mau = Mau(lop), Net = Net(lop) });
        public void DaTuyen(string lop, IReadOnlyList<Diem> dinh, bool kin) => Them(new HinhGdi { Diem = dinh.Select(P).ToArray(), Kin = kin, Mau = Mau(lop), Net = Net(lop) });
        public void Tron(string lop, Diem tam, double banKinh) => Cung(lop, tam, banKinh, 0, 360);

        public void Cung(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi)
        {
            double a0 = gocDau, a1 = gocCuoi;
            if (a1 <= a0) a1 += 360;
            int n = Math.Max(8, (int)((a1 - a0) / 10));
            var pts = new PointF[n + 1];
            for (int i = 0; i <= n; i++)
            {
                double a = (a0 + (a1 - a0) * i / n) * Math.PI / 180;
                pts[i] = new PointF((float)(tam.X + banKinh * Math.Cos(a)), (float)(tam.Y + banKinh * Math.Sin(a)));
            }
            Them(new HinhGdi { Diem = pts, Mau = Mau(lop), Net = Net(lop) });
        }

        public void Chu(string lop, string noiDung, Diem viTri, double chieuCao, double goc, CanLe canLe, string kieuChu)
            => Them(new HinhGdi { Diem = new[] { P(viTri) }, Chu = noiDung, CaoChu = (float)chieuCao, Goc = (float)goc, CanLe = canLe, Mau = Mau(lop) });

        public void KichThuoc(string lop, Diem d1, Diem d2, Diem dd, double goc, string? noiDung, Diem? viTriChu, string kieu)
        {
            var m = Mau(lop);
            Diem a, b;
            if (Math.Abs(goc) < 1e-6) { a = new Diem(d1.X, dd.Y); b = new Diem(d2.X, dd.Y); }
            else { a = new Diem(dd.X, d1.Y); b = new Diem(dd.X, d2.Y); }
            Them(new HinhGdi { Diem = new[] { P(d1), P(a) }, Mau = m });
            Them(new HinhGdi { Diem = new[] { P(d2), P(b) }, Mau = m });
            Them(new HinhGdi { Diem = new[] { P(a), P(b) }, Mau = m });
            double gt = Math.Abs(goc) < 1e-6 ? Math.Abs(d2.X - d1.X) : Math.Abs(d2.Y - d1.Y);
            var tam = viTriChu ?? new Diem((a.X + b.X) / 2, (a.Y + b.Y) / 2);
            int tyLe = int.TryParse(kieu.Substring(kieu.LastIndexOf('_') + 1), out var t) ? t : 100;
            double cao = _coChuKt * tyLe;
            Them(new HinhGdi { Diem = new[] { P(tam) }, Chu = noiDung ?? Math.Round(gt).ToString("0"), CaoChu = (float)cao, Goc = (float)goc, CanLe = CanLe.Giua, Mau = m });
        }

        public void To(string lop, IReadOnlyList<Diem> bien, MauToMau mau, double tyLeMau)
            => Them(new HinhGdi { Diem = bien.Select(P).ToArray(), Kin = true, To = true, Mau = Color.FromArgb(mau == MauToMau.Dac ? 140 : 45, Mau(lop)) });

        public void ToMauRieng(string lop, IReadOnlyList<Diem> bien, (byte R, byte G, byte B) mau)
            => Them(new HinhGdi { Diem = bien.Select(P).ToArray(), Kin = true, To = true, Mau = Color.FromArgb(mau.R, mau.G, mau.B) });

        public void DinhNghiaThuocTinh(Chu dn) { }
        public void ChenThuocTinh(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY, Chu chu)
        {
            Chen(lop, tenKhoi, viTri, goc, tyLeX, tyLeY);
            Chu(chu.Lop, chu.NoiDung, chu.ViTri, chu.ChieuCao, chu.Goc, chu.CanLe, chu.KieuChu);
        }

        public void Chen(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY)
        {
            if (!_khoi.TryGetValue(tenKhoi, out var ds)) return;
            double c = Math.Cos(goc * Math.PI / 180), s = Math.Sin(goc * Math.PI / 180);
            PointF T(PointF p)
            {
                double x = p.X * tyLeX, y = p.Y * tyLeY;
                return new PointF((float)(viTri.X + x * c - y * s), (float)(viTri.Y + x * s + y * c));
            }
            var mauChen = Mau(lop);
            foreach (var h in ds)
                Them(new HinhGdi
                {
                    Diem = h.Diem.Select(T).ToArray(), Kin = h.Kin, To = h.To, Chu = h.Chu, CaoChu = (float)(h.CaoChu * Math.Abs(tyLeY)),
                    Goc = (float)(h.Goc + goc), CanLe = h.CanLe, Mau = h.Mau.ToArgb() == Color.FromArgb(25, 25, 25).ToArgb() ? mauChen : h.Mau, Net = h.Net,
                });
        }

        public void KetThuc() { }

        /// <summary>Lấy hình của một mặt vẽ khác, dời góc dưới trái hộp bao của nó về (x, y).</summary>
        internal void Ghep(BeMatGdi be, double x, double y)
        {
            var hop = be.HopBao();
            float dx = (float)x - hop.X, dy = (float)y - hop.Y;
            foreach (var h in be.Hinh)
            {
                for (int i = 0; i < h.Diem.Length; i++) h.Diem[i] = new PointF(h.Diem[i].X + dx, h.Diem[i].Y + dy);
                Hinh.Add(h);
            }
        }

        public RectangleF HopBao()
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            void Diem(float x, float y) { x0 = Math.Min(x0, x); y0 = Math.Min(y0, y); x1 = Math.Max(x1, x); y1 = Math.Max(y1, y); }
            foreach (var h in Hinh)
            {
                foreach (var p in h.Diem) Diem(p.X, p.Y);
                if (string.IsNullOrEmpty(h.Chu)) continue;
                // Đầu xa của dòng chữ (bề rộng ước theo số ký tự), để chữ ở mép hình không bị cắt.
                float dai = h.Chu!.Split('\n').Max(d => d.Length) * h.CaoChu * 0.8f, c = (float)Math.Cos(h.Goc * Math.PI / 180), s = (float)Math.Sin(h.Goc * Math.PI / 180);
                float dau = h.CanLe is CanLe.GiuaDuoi or CanLe.Giua or CanLe.GiuaTren ? -dai / 2 : h.CanLe is CanLe.PhaiDuoi or CanLe.PhaiGiua or CanLe.PhaiTren ? -dai : 0;
                Diem(h.Diem[0].X + dau * c, h.Diem[0].Y + dau * s);
                Diem(h.Diem[0].X + (dau + dai) * c, h.Diem[0].Y + (dau + dai) * s);
            }
            return x0 > x1 ? new RectangleF(0, 0, 1000, 1000) : RectangleF.FromLTRB(x0, y0, x1, y1);
        }
    }

    /// <summary>Khung xem trước một tờ bản vẽ: lăn chuột để phóng to / thu nhỏ, kéo chuột để dời, nhấp đúp để vừa khung.</summary>
    public sealed partial class KhungXemTruoc : Control
    {
        private BeMatGdi? _be;
        private RectangleF _hop;
        private float _k = 1, _x0, _y0;
        private Point? _keo;
        public string ThongDiep { get; set; } = "Chưa có hình xem trước.";

        public KhungXemTruoc()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }

        /// <summary>Hiện một tờ: phát tờ qua trình phát vẽ chung vào mặt vẽ GDI+.</summary>
        public void Hien(ToBanVe? to, ChuanBanVe chuan)
        {
            _cacBe = null; _cacHop.Clear(); _dichMatBang = PointF.Empty; _cacHinhKhoanh.Clear();
            if (to == null) { _be = null; Invalidate(); return; }
            var be = new BeMatGdi();
            new TrinhPhatVe(be).PhatTo(to, chuan);
            _be = be;
            _hop = be.HopBao();
            _cacHinhKhoanh.Add((to, _hop, PointF.Empty));
            VuaKhung();
        }

        /// <summary>Hiện nhiều hình trên cùng một tờ, cùng tỷ lệ, tự xếp cho vừa khung. <paramref name="giuKhung"/>: đang phóng to thì giữ nguyên chỗ đang xem.</summary>
        public void HienTongHop(IReadOnlyList<ToBanVe> cac, ChuanBanVe chuan, bool giuKhung)
        {
            _cacTo = cac;
            _cacBe = cac.Select(to => { var be = new BeMatGdi(); new TrinhPhatVe(be).PhatTo(to, chuan); return be; }).ToList();
            bool giu = giuKhung && _daPhong && _be != null;
            var (k, x0, y0) = (_k, _x0, _y0);
            XepLai();
            if (giu) { (_k, _x0, _y0) = (k, x0, y0); _daPhong = true; Invalidate(); }
        }

        private List<BeMatGdi>? _cacBe;
        private IReadOnlyList<ToBanVe> _cacTo = Array.Empty<ToBanVe>();
        /// <summary>Phạm vi từng hình trên tờ tổng hợp, để dòng báo tránh hình.</summary>
        private List<RectangleF> _cacHop = new();
        private bool _daPhong;

        private void XepLai()
        {
            if (_cacBe == null) return;
            var hop = _cacBe.Select(b => b.HopBao()).ToList();
            double ho = hop.Max(h => Math.Max(h.Width, h.Height)) * 0.04;
            var cho = UngDung.XemTruoc.XepTongHop(hop.Select(h => ((double)h.Width, (double)h.Height, -(double)h.X)).ToList(), Width / (double)Math.Max(Height, 1), ho);
            _cacHop = hop.Select((h, i) => new RectangleF((float)cho[i].X, (float)cho[i].Y, h.Width, h.Height)).ToList();
            var tong = new BeMatGdi();
            for (int i = 0; i < _cacBe.Count; i++) tong.Ghep(_cacBe[i], cho[i].X, cho[i].Y);
            _be = tong; _hop = tong.HopBao();
            _dichMatBang = new PointF((float)cho[0].X - hop[0].X, (float)cho[0].Y - hop[0].Y);
            _cacHinhKhoanh.Clear();
            for (int i = 0; i < _cacTo.Count; i++) _cacHinhKhoanh.Add((_cacTo[i], _cacHop[i], new PointF((float)cho[i].X - hop[i].X, (float)cho[i].Y - hop[i].Y)));
            VuaKhung();
        }

        public void VuaKhung()
        {
            _daPhong = false;
            if (_be == null || Width < 10 || Height < 10) { Invalidate(); return; }
            _k = Math.Min((Width - 20) / Math.Max(_hop.Width, 1), (Height - 20) / Math.Max(_hop.Height, 1));
            _x0 = _hop.X - (Width / _k - _hop.Width) / 2;
            _y0 = _hop.Y - (Height / _k - _hop.Height) / 2;
            Invalidate();
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); if (_cacBe != null) XepLai(); else VuaKhung(); }
        protected override void OnDoubleClick(EventArgs e) { base.OnDoubleClick(e); if (_xemDatMoi == null && !DangKhoanh) VuaKhung(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Focus(); if (_bangChon != null) { if (!VuaMo) DongBangChon(); return; } if (BamDatMoi(e) || BamKhoanh(e)) return; if (!BatDauKeoCua(e)) { _keo = e.Location; BatDauBamMatDung(e); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _keo = null; if (ThaKhoanh(e)) return; if (ThaMatDung(e)) return; ThaCua(e); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_keo == null && (DiDatMoi(e) || DiKhoanh(e))) return;
            if (DangKeoCua(e)) return;
            if (_keo is Point p)
            {
                _x0 -= (e.X - p.X) / _k; _y0 += (e.Y - p.Y) / _k;
                _daPhong = true;
                _keo = e.Location; Invalidate();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            float wx = _x0 + e.X / _k, wy = _y0 + (Height - e.Y) / _k;
            _daPhong = true;
            _k *= e.Delta > 0 ? 1.25f : 0.8f;
            _x0 = wx - e.X / _k; _y0 = wy - (Height - e.Y) / _k;
            Invalidate();
        }

        private PointF S(PointF w) => new((w.X - _x0) * _k, Height - (w.Y - _y0) * _k);

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            if (_be == null)
            {
                using var f = new Font("Arial", 10f);
                TextRenderer.DrawText(g, ThongDiep, f, ClientRectangle, Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var bang = new Dictionary<(int Mau, NetGdi? Net), Pen>();
            var phong = new Dictionary<float, Font>(); // cả hình chỉ có vài cỡ chữ: tạo mỗi cỡ một lần
            try
            {
                foreach (var h in _be.Hinh)
                {
                    if (h.Chu != null) { VeChu(g, h, phong); continue; }
                    var pts = h.Diem.Select(S).ToArray();
                    if (pts.Length < 2 || NgoaiKhung(pts)) continue;
                    if (h.To)
                    {
                        using var br = new SolidBrush(h.Mau);
                        if (pts.Length >= 3) g.FillPolygon(br, pts);
                        continue;
                    }
                    var key = (h.Mau.ToArgb(), h.Net);
                    if (!bang.TryGetValue(key, out var pen))
                    {
                        bang[key] = pen = new Pen(h.Mau, 1f);
                        if (h.Net != null && UngDung.XemTruoc.NetTrenManHinh(h.Net.Doan, h.Net.TyLe, _k) is { } net) pen.DashPattern = net;
                    }
                    if (h.Kin && pts.Length >= 3) g.DrawPolygon(pen, pts); else g.DrawLines(pen, pts);
                }
            }
            finally { foreach (var p in bang.Values) p.Dispose(); foreach (var f in phong.Values) f.Dispose(); }
            VeKeoCua(g);
            VeDatMoi(g);
            VeKhoanh(g);
        }

        /// <summary>Hình nằm hẳn ngoài khung đang xem (khi phóng to): khỏi vẽ.</summary>
        private bool NgoaiKhung(PointF[] pts)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var p in pts) { x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y); }
            return x1 < -2 || y1 < -2 || x0 > Width + 2 || y0 > Height + 2;
        }

        private void VeChu(Graphics g, HinhGdi h, Dictionary<float, Font> phong)
        {
            float px = h.CaoChu * _k * 1.35f;
            if (px < 3f || string.IsNullOrEmpty(h.Chu)) return;
            var p = S(h.Diem[0]);
            if (p.X < -500 || p.Y < -500 || p.X > Width + 500 || p.Y > Height + 500) return;
            float co = Math.Min(px, 200f);
            if (!phong.TryGetValue(co, out var f)) phong[co] = f = new Font("Arial", co, GraphicsUnit.Pixel);
            using var br = new SolidBrush(h.Mau);
            var sf = new StringFormat
            {
                Alignment = h.CanLe is CanLe.GiuaDuoi or CanLe.Giua or CanLe.GiuaTren ? StringAlignment.Center
                    : h.CanLe is CanLe.PhaiDuoi or CanLe.PhaiGiua or CanLe.PhaiTren ? StringAlignment.Far : StringAlignment.Near,
                LineAlignment = h.CanLe is CanLe.TraiGiua or CanLe.Giua or CanLe.PhaiGiua ? StringAlignment.Center
                    : h.CanLe is CanLe.TraiTren or CanLe.GiuaTren or CanLe.PhaiTren ? StringAlignment.Near : StringAlignment.Far,
            };
            var st = g.Save();
            g.TranslateTransform(p.X, p.Y);
            if (Math.Abs(h.Goc) > 0.01) g.RotateTransform(-h.Goc);
            g.DrawString(h.Chu, f, br, 0, 0, sf);
            g.Restore(st);
            sf.Dispose();
        }
    }
}
