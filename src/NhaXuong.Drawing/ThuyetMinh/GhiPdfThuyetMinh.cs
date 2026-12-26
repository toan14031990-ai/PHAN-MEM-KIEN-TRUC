using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.SongNgu;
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

        /// <summary>Một dòng đã ngắt; dòng dịch vẽ bằng phông, màu riêng.</summary>
        private readonly record struct DongChu(string S, bool Dich);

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

            private readonly NgonNguDich _n = NgonNgu.DangDung;
            private static readonly XBrush CoDich = new XSolidBrush(XColor.FromArgb(0x1F, 0x4E, 0x9E));

            /// <summary>Phông chữ dịch ứng với cỡ của phông chữ Việt.</summary>
            private XFont FDich(XFont f)
            {
                double pt = Math.Round(f.Size * 0.92, 2); string k = "D" + pt;
                if (!_f.TryGetValue(k, out var d)) _f[k] = d = new XFont(BoCuc.ChuDich.KieuChu(_n), pt, XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
                return d;
            }

            public double Rong1(DongChu d, XFont f) => G.MeasureString(d.S, d.Dich ? FDich(f) : f).Width;
            public void Ve(DongChu d, XFont f, XBrush co, double x, double y) => G.DrawString(d.S, d.Dich ? FDich(f) : f, d.Dich ? CoDich : co, new XPoint(x, y));

            /// <summary>Chia chữ thành các dòng vừa bề rộng w; đang xuất song ngữ thì các dòng dịch nối tiếp ngay sau.</summary>
            public List<DongChu> Dong(string chu, XFont f, double w)
            {
                var kq = DongViet(chu, f, w).Select(s => new DongChu(s, false)).ToList();
                if (TuDienDich.MacDinh.Dich(chu, _n) is { } d) kq.AddRange(DongDich(d, f, w));
                return kq;
            }

            public IEnumerable<DongChu> DongDich(string dich, XFont f, double w) => BoCuc.ChuDich.NgatDong(dich, w, x => G.MeasureString(x, FDich(f)).Width).Select(s => new DongChu(s, true));

            /// <summary>Chia chữ thành các dòng vừa bề rộng w.</summary>
            private List<string> DongViet(string chu, XFont f, double w)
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

            public void Chu(string chu, XFont f, double x, double w, XBrush? co = null, double cachDong = 1.25, bool giua = false) => Chu(Dong(chu, f, w), f, x, w, co, cachDong, giua);

            public void Chu(IEnumerable<DongChu> dong, XFont f, double x, double w, XBrush? co = null, double cachDong = 1.25, bool giua = false)
            {
                double h = f.Size * cachDong;
                foreach (var d in dong)
                {
                    Can(h);
                    double dx = giua ? (w - Rong1(d, f)) / 2 : 0;
                    Ve(d, f, co ?? XBrushes.Black, x + dx, Y + f.Size);
                    Y += h;
                }
            }
        }

        /// <summary>Ghi PDF; trả về số trang của từng mục trong mục lục (theo thứ tự <see cref="TaiLieu.MucTrongMucLuc"/>).
        /// Có mục lục thì dựng hai lượt: lượt 1 ghi nhận trang của mục, lượt 2 in mục lục với số trang đúng (cùng số dòng nên không xê dịch).</summary>
        public static List<int> Ghi(TaiLieu t, string duongDan, ChuanBanVe? chuan = null)
        {
            chuan ??= ChuanBanVe.MacDinh();
            chuan.ThemDich(NgonNgu.DangDung);
            FontNhaXuong.DangKy(chuan);
            var mucMl = t.MucTrongMucLuc();
            var trang = Enumerable.Repeat(0, mucMl.Count).ToList();
            BoVe b = Dung(t, mucMl, trang, out var ghiNhan);
            if (mucMl.Count > 0) { b.G.Dispose(); trang = ghiNhan; b = Dung(t, mucMl, trang, out _); }
            b.G.Dispose();
            int n = b.Trang.Count;
            for (int i = 0; i < n; i++)
            {
                if (i == 0 && t.Bia != null) continue;
                using var g = XGraphics.FromPdfPage(b.Trang[i], XGraphicsPdfPageOptions.Append);
                double y = CaoA4 - Duoi + 6 * Mm;
                g.DrawLine(new XPen(XColors.Gray, 0.5), Trai, y - 4 * Mm, RongA4 - Phai, y - 4 * Mm);
                var f = b.F(8, false, true);
                string so = $"Trang {i + 1}/{n}";
                // Chân trang dài: thu nhỏ chữ để không đè số trang.
                double cho = RongA4 - Phai - Trai - g.MeasureString(so, f).Width - 4 * Mm;
                var fc = f;
                for (double pt = 8; pt >= 6.5 && g.MeasureString(t.ChanTrang, fc).Width > cho; pt -= 0.5) fc = b.F(pt - 0.5, false, true);
                g.DrawString(t.ChanTrang, fc, XBrushes.Black, new XPoint(Trai, y));
                g.DrawString(so, f, XBrushes.Black, new XPoint(RongA4 - Phai - g.MeasureString(so, f).Width, y));
            }
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            b.Doc.Save(duongDan);
            return trang;
        }

        private static BoVe Dung(TaiLieu t, List<KhoiTaiLieu> mucMl, List<int> trangMl, out List<int> ghiNhan)
        {
            var b = new BoVe();
            b.Doc.Info.Title = t.TieuDe;
            ghiNhan = new List<int>();
            b.TrangMoi();
            if (t.Bia != null) VeBia(b, t);
            else
            {
                b.Chu(t.TieuDe, b.F(15, true), Trai, b.Rong, giua: true);
                b.Y += 2;
                if (!string.IsNullOrEmpty(t.PhuDe)) b.Chu(t.PhuDe, b.F(10.5, false, true), Trai, b.Rong, giua: true);
                b.Y += 6;
                if (!string.IsNullOrEmpty(t.CanhBaoDau)) KhungCanhBao(b, t.CanhBaoDau);
            }
            for (int i = 0; i < t.Khoi.Count; i++)
            {
                var k = t.Khoi[i];
                switch (k.Loai)
                {
                    case LoaiKhoi.Muc:
                        double pt = k.CapDo <= 1 ? 12.5 : k.CapDo == 2 ? 11.5 : 10.5;
                        // Mục đứng ngay trên bảng hoặc mục con: giữ cùng trang với phần đầu của khối đó, không để tiêu đề nằm trơ cuối trang.
                        double can = pt * 4;
                        for (int j = i + 1; j < t.Khoi.Count; j++)
                        {
                            var s = t.Khoi[j];
                            if (s.Loai == LoaiKhoi.Muc) { can += 40; continue; }
                            if (s.Loai == LoaiKhoi.Bang || s.Loai == LoaiKhoi.Doan && s.CapDo == 9) can += 115;
                            if (s.Loai == LoaiKhoi.Hinh) can += s.Hinh!.Cao * Mm + 20;
                            break;
                        }
                        b.Can(can);
                        b.Y += k.CapDo <= 1 ? 8 : 5;
                        if (mucMl.Contains(k)) ghiNhan.Add(b.Trang.Count);
                        b.Chu(k.CapDo <= 1 ? k.Chu.ToUpperInvariant() : k.Chu, b.F(pt, true, k.CapDo >= 3), Trai, b.Rong);
                        b.Y += 2;
                        break;
                    case LoaiKhoi.MucLuc:
                        MucLuc(b, k, mucMl, trangMl);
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
                        if (b.Y > Tren + 1) b.TrangMoi();
                        break;
                    case LoaiKhoi.Bang:
                        Bang(b, k);
                        break;
                    case LoaiKhoi.Hinh:
                        Hinh(b, k);
                        break;
                }
            }
            return b;
        }

        /// <summary>Trang bìa: tiêu đề, phụ đề, bảng thông tin công trình, khung cảnh báo, ô ký duyệt; sau đó sang trang.</summary>
        private static void VeBia(BoVe b, TaiLieu t)
        {
            b.G.DrawRectangle(new XPen(XColors.Black, 1.2), Trai - 8 * Mm, Tren - 6 * Mm, b.Rong + 16 * Mm, CaoA4 - Tren - Duoi + 12 * Mm);
            bool haiThu = Core.SongNgu.NgonNgu.DangDung != Core.SongNgu.NgonNguDich.Khong; // bìa song ngữ gấp đôi số dòng nên dồn lên
            b.Y = Tren + (haiThu ? 34 : 55) * Mm;
            b.Chu(t.TieuDe, b.F(20, true), Trai, b.Rong, giua: true);
            b.Y += 4;
            if (!string.IsNullOrEmpty(t.PhuDe)) b.Chu(t.PhuDe, b.F(12, false, true), Trai, b.Rong, giua: true);
            b.Y += (haiThu ? 11 : 18) * Mm;
            var fN = b.F(11); var fG = b.F(11, true);
            double wN = 45 * Mm;
            foreach (var (nhan, gt) in t.Bia!)
            {
                double y0 = b.Y;
                b.Chu(nhan, fN, Trai + 10 * Mm, wN - 2 * Mm);
                double y1 = b.Y; b.Y = y0;
                b.Chu(gt, fG, Trai + 10 * Mm + wN, b.Rong - 20 * Mm - wN);
                b.Y = Math.Max(b.Y, y1) + 3;
            }
            b.Y += (haiThu ? 5 : 10) * Mm;
            if (!string.IsNullOrEmpty(t.CanhBaoDau)) KhungCanhBao(b, t.CanhBaoDau);
            if (t.KyDuyet.Count > 0)
            {
                double y = CaoA4 - Duoi - 45 * Mm, w = b.Rong / t.KyDuyet.Count;
                for (int i = 0; i < t.KyDuyet.Count; i++)
                {
                    var f = b.F(10, true);
                    double yk = y;
                    void Giua(string s, XFont fk) { foreach (var d in b.Dong(s, fk, w)) { b.Ve(d, fk, XBrushes.Black, Trai + i * w + (w - b.Rong1(d, fk)) / 2, yk); yk += 12; } }
                    Giua(t.KyDuyet[i], f);
                    var f2 = b.F(8.5, false, true); Giua("(Ký, ghi rõ họ tên)", f2);
                }
            }
            b.TrangMoi();
        }

        private static void MucLuc(BoVe b, KhoiTaiLieu k, List<KhoiTaiLieu> mucMl, List<int> trang)
        {
            if (b.Y > Tren + 1) b.TrangMoi();
            b.Chu(k.Chu, b.F(14, true), Trai, b.Rong, giua: true);
            b.Y += 8;
            for (int i = 0; i < mucMl.Count; i++)
            {
                var m = mucMl[i];
                var f = b.F(m.CapDo <= 1 ? 10.5 : 10, m.CapDo <= 1);
                double lui = (m.CapDo - 1) * 7 * Mm, wSo = 12 * Mm;
                string so = trang[i] > 0 ? trang[i].ToString(System.Globalization.CultureInfo.InvariantCulture) : "000";
                var dong = b.Dong(m.CapDo <= 1 ? m.Chu.ToUpperInvariant() : m.Chu, f, b.Rong - lui - wSo - 4 * Mm);
                double h = f.Size * 1.35;
                if (m.CapDo <= 1) b.Y += 3;
                for (int j = 0; j < dong.Count; j++)
                {
                    b.Can(h);
                    b.Ve(dong[j], f, XBrushes.Black, Trai + lui, b.Y + f.Size);
                    if (j == dong.Count - 1)
                    {
                        double x0 = Trai + lui + b.Rong1(dong[j], f) + 2, x1 = RongA4 - Phai - b.G.MeasureString(so, f).Width - 2;
                        var fd = b.F(10);
                        for (double x = x0; x < x1 - 3; x += 3) b.G.DrawString(".", fd, XBrushes.Gray, new XPoint(x, b.Y + f.Size));
                        b.G.DrawString(so, f, XBrushes.Black, new XPoint(RongA4 - Phai - b.G.MeasureString(so, f).Width, b.Y + f.Size));
                    }
                    b.Y += h;
                }
            }
            b.TrangMoi();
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
                b.Ve(d, f, new XSolidBrush(XColor.FromArgb(192, 0, 0)), Trai + pad, y + f.Size);
                y += f.Size * 1.25;
            }
            b.Y += h + 5;
        }

        /// <summary>Hình và tên hình luôn nằm cùng một trang.</summary>
        private static void Hinh(BoVe b, KhoiTaiLieu k)
        {
            var h = k.Hinh!;
            var fTen = b.F(9, false, true);
            var ten = b.Dong(k.Chu, fTen, b.Rong);
            if (TaiLieu.ChuGiaiHinh(h, NgonNgu.DangDung) is { } cg) ten.AddRange(b.DongDich(cg, fTen, b.Rong));
            b.Can(h.Cao * Mm + ten.Count * fTen.Size * 1.25 + 6);
            double x0 = Trai + (b.Rong - h.Rong * Mm) / 2, y0 = b.Y + 2;
            XPoint P((double X, double Y) q) => new(x0 + q.X * Mm, y0 + q.Y * Mm);
            XColor Mau(int m) => XColor.FromArgb((m >> 16) & 255, (m >> 8) & 255, m & 255);
            foreach (var p in h.PhanTu)
            {
                if (p.Chu is { } chu)
                {
                    var f = b.F(p.CoChu, p.Dam);
                    var q = P(p.Diem[0]);
                    double w = p.Canh == CanhChu.Trai ? 0 : b.G.MeasureString(chu, f).Width;
                    b.G.DrawString(chu, f, new XSolidBrush(Mau(p.MauNet ?? 0)), new XPoint(q.X - (p.Canh == CanhChu.Giua ? w / 2 : w), q.Y + 0.36 * p.CoChu));
                    continue;
                }
                var but = p.MauNet is { } mn ? new XPen(Mau(mn), p.DayNet * Mm) { LineJoin = XLineJoin.Round } : null;
                var d = p.Diem.Select(P).ToArray();
                if (!p.Kin) { if (but != null) b.G.DrawLines(but, d); }
                else if (p.MauTo is { } mt) { if (but != null) b.G.DrawPolygon(but, new XSolidBrush(Mau(mt)), d, XFillMode.Winding); else b.G.DrawPolygon(new XSolidBrush(Mau(mt)), d, XFillMode.Winding); }
                else if (but != null) b.G.DrawPolygon(but, d);
            }
            b.Y = y0 + h.Cao * Mm + 2;
            b.Chu(ten, fTen, Trai, b.Rong, giua: true);
            b.Y += 5;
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

            List<DongChu>[] Tach(string[] o, XFont f) => Enumerable.Range(0, n).Select(i => b.Dong(i < o.Length ? o[i] ?? "" : "", f, w[i] - 2 * pad)).ToArray();
            double Cao(List<DongChu>[] c, XFont f) => c.Max(x => x.Count) * f.Size * 1.2 + 2 * pad;

            void VeHang(List<DongChu>[] c, XFont f, double h, XBrush? nen)
            {
                double x = Trai;
                for (int i = 0; i < n; i++)
                {
                    if (nen != null) b.G.DrawRectangle(nen, x, b.Y, w[i], h);
                    b.G.DrawRectangle(pen, x, b.Y, w[i], h);
                    double y = b.Y + pad;
                    foreach (var d in c[i]) { b.Ve(d, f, XBrushes.Black, x + pad, y + f.Size * 0.95); y += f.Size * 1.2; }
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
