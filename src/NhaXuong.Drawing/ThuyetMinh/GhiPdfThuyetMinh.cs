using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace NhaXuong.Drawing.ThuyetMinh
{
    /// <summary>Ghi <see cref="TaiLieu"/> ra PDF khổ A4 dọc (PDFsharp, font Arial / Liberation Sans như bộ hồ sơ mốc 5):
    /// tự xuống dòng, bảng tự ngắt trang và lặp dòng tiêu đề, chân trang có cảnh báo công cụ hỗ trợ và số trang "n/N".</summary>
    public static class GhiPdfThuyetMinh
    {
        private const double Mm = 72.0 / 25.4;
        private const double Trai = 30 * Mm, Phai = 15 * Mm, Tren = 18 * Mm, Duoi = 20 * Mm;
        private static readonly double RongA4 = 210 * Mm, CaoA4 = 297 * Mm;

        private sealed class BoVe
        {
            public PdfDocument Doc = new();
            public XGraphics G = null!;
            public double Y;
            public double Rong => RongA4 - Trai - Phai;
            public readonly List<PdfPage> Trang = new();
            private readonly Dictionary<string, XFont> _f = new();

            public XFont F(double pt, bool dam = false, bool nghieng = false)
            {
                string k = $"{pt}{dam}{nghieng}";
                if (!_f.TryGetValue(k, out var f)) _f[k] = f = new XFont(FontNhaXuong.HoFont, pt, dam ? XFontStyleEx.Bold : XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
                return f;
            }

            public void TrangMoi()
            {
                G?.Dispose();
                var p = Doc.AddPage();
                p.Width = XUnit.FromPoint(RongA4); p.Height = XUnit.FromPoint(CaoA4);
                Trang.Add(p);
                G = XGraphics.FromPdfPage(p);
                Y = Tren;
            }

            public void Can(double h) { if (Y + h > CaoA4 - Duoi) TrangMoi(); }

            /// <summary>Chia chữ thành các dòng vừa bề rộng w.</summary>
            public List<string> Dong(string chu, XFont f, double w)
            {
                var kq = new List<string>();
                foreach (var doan in (chu ?? "").Split('\n'))
                {
                    var tu = doan.Split(' ');
                    string cur = "";
                    foreach (var t in tu)
                    {
                        string thu = cur.Length == 0 ? t : cur + " " + t;
                        if (G.MeasureString(thu, f).Width <= w || cur.Length == 0)
                        {
                            if (cur.Length == 0 && G.MeasureString(thu, f).Width > w)
                            {
                                // từ quá dài: cắt theo ký tự
                                string s = thu; string part = "";
                                foreach (var ch in s) { if (G.MeasureString(part + ch, f).Width > w && part.Length > 0) { kq.Add(part); part = ""; } part += ch; }
                                cur = part;
                            }
                            else cur = thu;
                        }
                        else { kq.Add(cur); cur = t; }
                    }
                    kq.Add(cur);
                }
                return kq;
            }

            public void Chu(string chu, XFont f, double x, double w, XBrush? co = null, double cachDong = 1.25, bool giua = false)
            {
                double h = f.Size * cachDong;
                foreach (var d in Dong(chu, f, w))
                {
                    Can(h);
                    double dx = giua ? (w - G.MeasureString(d, f).Width) / 2 : 0;
                    G.DrawString(d, f, co ?? XBrushes.Black, new XPoint(x + dx, Y + f.Size));
                    Y += h;
                }
            }
        }

        public static void Ghi(TaiLieu t, string duongDan, ChuanBanVe? chuan = null)
        {
            FontNhaXuong.DangKy(chuan ?? ChuanBanVe.MacDinh());
            var b = new BoVe();
            b.Doc.Info.Title = t.TieuDe;
            b.TrangMoi();
            b.Chu(t.TieuDe, b.F(15, true), Trai, b.Rong, giua: true);
            b.Y += 2;
            if (!string.IsNullOrEmpty(t.PhuDe)) b.Chu(t.PhuDe, b.F(10.5, false, true), Trai, b.Rong, giua: true);
            b.Y += 6;
            if (!string.IsNullOrEmpty(t.CanhBaoDau)) KhungCanhBao(b, t.CanhBaoDau);
            foreach (var k in t.Khoi)
            {
                switch (k.Loai)
                {
                    case LoaiKhoi.Muc:
                        double pt = k.CapDo <= 1 ? 12.5 : k.CapDo == 2 ? 11.5 : 10.5;
                        b.Can(pt * 4);
                        b.Y += k.CapDo <= 1 ? 8 : 5;
                        b.Chu(k.CapDo <= 1 ? k.Chu.ToUpperInvariant() : k.Chu, b.F(pt, true, k.CapDo >= 3), Trai, b.Rong);
                        b.Y += 2;
                        break;
                    case LoaiKhoi.Doan:
                        if (k.CapDo == 9) { b.Can(110); b.Y += 3; b.Chu(k.Chu, b.F(10, true), Trai, b.Rong); }
                        else b.Chu(k.Chu, b.F(10), Trai, b.Rong);
                        b.Y += 2;
                        break;
                    case LoaiKhoi.CongThuc:
                        b.Chu(k.Chu, b.F(10), Trai + 10 * Mm, b.Rong - 10 * Mm, cachDong: 1.3);
                        break;
                    case LoaiKhoi.CanhBao:
                        KhungCanhBao(b, k.Chu);
                        break;
                    case LoaiKhoi.NgatTrang:
                        b.TrangMoi();
                        break;
                    case LoaiKhoi.Bang:
                        Bang(b, k);
                        break;
                }
            }
            b.G.Dispose();
            int n = b.Trang.Count;
            for (int i = 0; i < n; i++)
            {
                using var g = XGraphics.FromPdfPage(b.Trang[i], XGraphicsPdfPageOptions.Append);
                double y = CaoA4 - Duoi + 6 * Mm;
                g.DrawLine(new XPen(XColors.Gray, 0.5), Trai, y - 4 * Mm, RongA4 - Phai, y - 4 * Mm);
                var f = b.F(8, false, true);
                g.DrawString(t.ChanTrang, f, XBrushes.Black, new XPoint(Trai, y));
                string so = $"Trang {i + 1}/{n}";
                g.DrawString(so, f, XBrushes.Black, new XPoint(RongA4 - Phai - g.MeasureString(so, f).Width, y));
            }
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            b.Doc.Save(duongDan);
        }

        private static void KhungCanhBao(BoVe b, string chu)
        {
            var f = b.F(10, true);
            double pad = 2.5 * Mm;
            var dong = b.Dong(chu, f, b.Rong - 2 * pad);
            double h = dong.Count * f.Size * 1.25 + 2 * pad;
            b.Can(h + 4);
            b.G.DrawRectangle(new XPen(XColor.FromArgb(192, 0, 0), 1.0), new XSolidBrush(XColor.FromArgb(255, 242, 204)), Trai, b.Y, b.Rong, h);
            double y = b.Y + pad;
            foreach (var d in dong)
            {
                b.G.DrawString(d, f, new XSolidBrush(XColor.FromArgb(192, 0, 0)), new XPoint(Trai + pad, y + f.Size));
                y += f.Size * 1.25;
            }
            b.Y += h + 5;
        }

        private static void Bang(BoVe b, KhoiTaiLieu k)
        {
            int n = Math.Max(1, k.Cot.Length);
            var dr = k.DoRong != null && k.DoRong.Length == n ? k.DoRong : Enumerable.Repeat(1.0, n).ToArray();
            double tong = dr.Sum();
            var w = dr.Select(d => b.Rong * d / tong).ToArray();
            var fDau = b.F(8.5, true); var fTh = b.F(8.5);
            const double pad = 2.0;
            var pen = new XPen(XColors.Black, 0.5);

            List<string>[] Tach(string[] o, XFont f) => Enumerable.Range(0, n).Select(i => b.Dong(i < o.Length ? o[i] ?? "" : "", f, w[i] - 2 * pad)).ToArray();
            double Cao(List<string>[] c, XFont f) => c.Max(x => x.Count) * f.Size * 1.2 + 2 * pad;

            void VeHang(List<string>[] c, XFont f, double h, XBrush? nen)
            {
                double x = Trai;
                for (int i = 0; i < n; i++)
                {
                    if (nen != null) b.G.DrawRectangle(nen, x, b.Y, w[i], h);
                    b.G.DrawRectangle(pen, x, b.Y, w[i], h);
                    double y = b.Y + pad;
                    foreach (var d in c[i]) { b.G.DrawString(d, f, XBrushes.Black, new XPoint(x + pad, y + f.Size * 0.95)); y += f.Size * 1.2; }
                    x += w[i];
                }
                b.Y += h;
            }

            var dau = Tach(k.Cot, fDau);
            double hDau = Cao(dau, fDau);
            var nenDau = new XSolidBrush(XColor.FromArgb(217, 226, 243));
            var nenNoi = new XSolidBrush(XColor.FromArgb(248, 215, 218));
            // tiêu đề bảng không đứng một mình cuối trang: cần chỗ cho hàng đầu + hàng dữ liệu đầu tiên
            double hDau1 = k.Hang.Count > 0 ? Cao(Tach(k.Hang[0], fTh), fTh) : 0;
            b.Can(hDau + hDau1 + 2);
            VeHang(dau, fDau, hDau, nenDau);
            for (int r = 0; r < k.Hang.Count; r++)
            {
                var c = Tach(k.Hang[r], fTh);
                double h = Cao(c, fTh);
                if (b.Y + h > CaoA4 - Duoi) { b.TrangMoi(); VeHang(dau, fDau, hDau, nenDau); }
                VeHang(c, fTh, h, k.HangNoi.Contains(r) ? nenNoi : null);
            }
            b.Y += 5;
        }
    }
}
