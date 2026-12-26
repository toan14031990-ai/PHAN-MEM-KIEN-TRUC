using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using NhaXuong.Core;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>Ghi bộ hồ sơ ra một tệp PDF vector nhiều trang (đúng khổ giấy, tỷ lệ 1:1 so với giấy in), đọc thẳng từ lớp vẽ trung gian.
    /// Nét in theo bề dày layer (chuan_ban_ve.json), nét đứt theo kiểu nét, chữ nhúng font TrueType (Arial; trên Linux dùng Liberation Sans cùng số đo).</summary>
    public sealed class BoGhiPdf
    {
        private const double MM = 72.0 / 25.4;
        /// <summary>Chiều cao chữ hoa so với cỡ em của Arial: chiều cao chữ trong DXF là chiều cao chữ hoa.</summary>
        private const double ChuHoaTheoEm = 0.716;

        public List<string> CanhBao { get; } = new();

        /// <summary>true: in đen trắng để nộp hồ sơ. Mặc định in màu theo layer, đậm lại cho rõ trên giấy trắng (<see cref="MauNenTrang"/>).</summary>
        public bool InDenTrang { get; set; }

        public void Ghi(BoHoSo bo, ChuanBanVe chuan, string duongDan, string tieuDe = "")
        {
            FontNhaXuong.DangKy(chuan);
            using var doc = new PdfDocument();
            doc.Info.Title = tieuDe;
            doc.Info.Creator = TenPhanMem.Ten;
            doc.Info.Author = chuan.KhungTen.CongTy is { VeLogoNt: true } ? "NT" : chuan.KhungTen.CongTy.Ten;
            foreach (var to in bo.To)
            {
                var trang = doc.AddPage();
                trang.Width = XUnit.FromMillimeter(to.Giay.RongGiay);
                trang.Height = XUnit.FromMillimeter(to.Giay.CaoGiay);
                using var gfx = XGraphics.FromPdfPage(trang);
                var nc = new NguCanh(gfx, chuan, to.Giay.CaoGiay, this);
                // Khung nhìn trước, phần giấy (khung, khung tên, tên hình) sau cùng.
                foreach (var kn in to.KhungNhin)
                {
                    var st = gfx.Save();
                    gfx.IntersectClip(new XRect(kn.ViTri.XMin * MM, (to.Giay.CaoGiay - kn.ViTri.YMax) * MM, kn.ViTri.Rong * MM, kn.ViTri.Cao * MM));
                    double k = 1.0 / kn.TyLe;
                    var bd = new BienDoi(k, 0, 0, k, kn.ViTri.XMin - kn.Nguon.GocGiay.X * k - kn.CuaSo.XMin, kn.ViTri.YMin - kn.Nguon.GocGiay.Y * k - kn.CuaSo.YMin);
                    nc.VeTo(kn.Nguon, bd);
                    gfx.Restore(st);
                }
                nc.VeTo(to.Giay, new BienDoi(1, 0, 0, 1, 0, 0));
            }
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            doc.Save(duongDan);
        }

        /// <summary>Biến đổi affine toạ độ (mô hình hoặc cục bộ block) → mm giấy: x' = A x + C y + E, y' = B x + D y + F.</summary>
        private readonly struct BienDoi
        {
            public readonly double A, B, C, D, E, F;
            public BienDoi(double a, double b, double c, double d, double e, double f) { A = a; B = b; C = c; D = d; E = e; F = f; }
            public Diem Ap(Diem p) => new(A * p.X + C * p.Y + E, B * p.X + D * p.Y + F);
            public double TyLe => Math.Sqrt(Math.Abs(A * D - B * C));
            public double Goc => Math.Atan2(B, A) * 180 / Math.PI;
            public bool Lat => A * D - B * C < 0;
            /// <summary>Ghép: áp <paramref name="trong"/> trước, rồi this.</summary>
            public BienDoi Ghep(BienDoi trong) => new(
                A * trong.A + C * trong.B, B * trong.A + D * trong.B,
                A * trong.C + C * trong.D, B * trong.C + D * trong.D,
                A * trong.E + C * trong.F + E, B * trong.E + D * trong.F + F);
            public static BienDoi Chen(ChenKhoi k)
            {
                double r = k.Goc * Math.PI / 180, c = Math.Cos(r), s = Math.Sin(r);
                double sx = k.TyLe * (k.LatX ? -1 : 1), sy = k.TyLe * (k.LatY ? -1 : 1);
                return new BienDoi(c * sx, s * sx, -s * sy, c * sy, k.ViTri.X, k.ViTri.Y);
            }
        }

        private sealed class NguCanh
        {
            private readonly XGraphics _g;
            private readonly ChuanBanVe _c;
            private readonly double _cao;
            private readonly BoGhiPdf _cha;
            private readonly Dictionary<string, LayerChuan> _lop;
            private readonly Dictionary<string, KieuNetChuan> _net;
            private readonly Dictionary<string, XFont> _font = new();
            private ToBanVe _to = null!;

            public NguCanh(XGraphics g, ChuanBanVe c, double caoGiay, BoGhiPdf cha)
            {
                _g = g; _c = c; _cao = caoGiay; _cha = cha;
                _lop = c.Layer.GroupBy(l => l.Ten, StringComparer.OrdinalIgnoreCase).ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
                _net = c.KieuNet.GroupBy(l => l.Ten, StringComparer.OrdinalIgnoreCase).ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
            }

            private XPoint P(Diem giay) => new(giay.X * MM, (_cao - giay.Y) * MM);

            private static XColor MauAci(int aci)
            {
                var (r, g, b) = MauNenTrang.Lay(aci);
                return XColor.FromArgb(r, g, b);
            }

            /// <summary>Layer của block đang vẽ: thực thể lớp "0" trong block lấy theo layer của block chèn (quy ước AutoCAD).</summary>
            private string _lopChen = "0";
            private LayerChuan? Lop(string lop) => _lop.TryGetValue(lop == "0" ? _lopChen : lop, out var l) ? l : null;

            /// <summary>Màu của layer, hoặc <paramref name="aci"/> nếu &gt; 0 (kiểu kích thước có màu riêng).</summary>
            private XColor MauNet(string lop, int aci = 0) => _cha.InDenTrang ? XColors.Black : MauAci(aci > 0 ? aci : Lop(lop)?.Mau ?? 7);

            private XPen But(string lop, double? doDayMm = null, int aci = 0)
            {
                var l = Lop(lop);
                double w = doDayMm ?? Math.Max(0.05, (l?.NetIn ?? 25) / 100.0);
                var pen = new XPen(MauNet(lop, aci), w * MM) { LineCap = XLineCap.Round, LineJoin = XLineJoin.Round };
                if (l != null && _net.TryGetValue(l.KieuNet, out var kn) && kn.Doan.Count > 0)
                {
                    pen.LineCap = XLineCap.Flat;
                    pen.DashStyle = XDashStyle.Custom;
                    pen.DashPattern = kn.Doan.Select(d => Math.Max(0.15, Math.Abs(d)) / w).ToArray();
                }
                return pen;
            }

            /// <summary>Mảng tô đặc. Đen trắng: layer màu xám tô xám, còn lại tô đen.</summary>
            private XBrush Co(string lop) => new XSolidBrush(!_cha.InDenTrang ? MauNet(lop) : Lop(lop)?.Mau is 8 or 9 or (>= 250 and <= 254) ? XColor.FromArgb(150, 150, 150) : XColors.Black);

            private XFont Font(string kieu, double emPt)
            {
                var kc = _c.KieuChu.FirstOrDefault(k => k.Ten == kieu) ?? _c.KieuChu.FirstOrDefault();
                bool dam = kc != null && (kc.Font.IndexOf("bd", StringComparison.OrdinalIgnoreCase) >= 0 || kc.Font.IndexOf("bold", StringComparison.OrdinalIgnoreCase) >= 0);
                bool dich = BoCuc.ChuDich.LaKieuDich(kieu);
                string khoa = (dich ? kieu : dam ? "B" : "R") + emPt.ToString("0.###");
                if (!_font.TryGetValue(khoa, out var f))
                {
                    f = new XFont(dich ? kieu : FontNhaXuong.HoFont, emPt, dam ? XFontStyleEx.Bold : XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
                    _font[khoa] = f;
                }
                return f;
            }

            public void VeTo(ToBanVe to, BienDoi bd)
            {
                _to = to;
                foreach (var t in to.ThucThe) Ve(t, bd, 0);
            }

            private void Ve(ThucThe t, BienDoi bd, int sau)
            {
                switch (t)
                {
                    case DuongThang d:
                        _g.DrawLine(But(d.Lop), P(bd.Ap(d.Dau)), P(bd.Ap(d.Cuoi)));
                        break;
                    case DaTuyen p when p.Dinh.Count >= 2:
                    {
                        var pts = p.Dinh.Select(x => P(bd.Ap(x))).ToArray();
                        if (p.Kin) _g.DrawPolygon(But(p.Lop), pts); else _g.DrawLines(But(p.Lop), pts);
                        break;
                    }
                    case DuongTron c:
                    {
                        var tam = P(bd.Ap(c.Tam)); double r = c.BanKinh * bd.TyLe * MM;
                        _g.DrawEllipse(But(c.Lop), tam.X - r, tam.Y - r, 2 * r, 2 * r);
                        break;
                    }
                    case CungTron a:
                    {
                        double g0 = a.GocDau, g1 = a.GocCuoi;
                        while (g1 <= g0) g1 += 360;
                        int n = Math.Max(4, (int)Math.Ceiling((g1 - g0) / 4));
                        var pts = Enumerable.Range(0, n + 1).Select(i => { double g = (g0 + (g1 - g0) * i / n) * Math.PI / 180; return P(bd.Ap(new Diem(a.Tam.X + a.BanKinh * Math.Cos(g), a.Tam.Y + a.BanKinh * Math.Sin(g)))); }).ToArray();
                        _g.DrawLines(But(a.Lop), pts);
                        break;
                    }
                    case Chu c when !string.IsNullOrEmpty(c.NoiDung):
                        VeChu(c.NoiDung, bd.Ap(c.ViTri), c.ChieuCao * bd.TyLe, c.Goc + bd.Goc, c.CanLe, c.KieuChu, c.Lop);
                        break;
                    case KichThuocThang k:
                        VeKichThuoc(k, bd);
                        break;
                    case ToMau h when h.Bien.Count >= 3:
                        VeToMau(h, bd);
                        break;
                    case ChenKhoi ck:
                        if (sau > 8 || !_to.Khoi.TryGetValue(ck.TenKhoi, out var kv)) break;
                        if (kv.NguonNgoai != null)
                        {
                            string g = $"Block ngoài '{ck.TenKhoi}' ({kv.NguonNgoai.TepDxf}) chưa vẽ được trong PDF; có trong DXF.";
                            if (!_cha.CanhBao.Contains(g)) _cha.CanhBao.Add(g);
                            break;
                        }
                        var bk = bd.Ghep(BienDoi.Chen(ck));
                        string lopTruoc = _lopChen;
                        if (ck.Lop != "0") _lopChen = ck.Lop;
                        foreach (var e in kv.ThucThe) Ve(e, bk, sau + 1);
                        _lopChen = lopTruoc;
                        break;
                }
            }

            /// <summary>Chữ: <paramref name="h"/> là chiều cao chữ hoa (mm giấy), căn lề theo quy ước DXF.</summary>
            private void VeChu(string s, Diem goc, double h, double doXoay, CanLe canLe, string kieu, string lop, int aci = 0)
            {
                if (h <= 0) return;
                var kc = _c.KieuChu.FirstOrDefault(k => k.Ten == kieu);
                double heSoRong = kc?.HeSoRong ?? 1;
                double em = h / ChuHoaTheoEm * MM;
                var f = Font(kieu, em);
                double w = _g.MeasureString(s, f).Width;
                double hPt = h * MM;
                double dx = canLe switch { CanLe.TraiDuoi or CanLe.TraiGiua or CanLe.TraiTren => 0, CanLe.PhaiDuoi or CanLe.PhaiGiua or CanLe.PhaiTren => -w, _ => -w / 2 };
                double dy = canLe switch { CanLe.TraiGiua or CanLe.Giua or CanLe.PhaiGiua => hPt / 2, CanLe.TraiTren or CanLe.GiuaTren or CanLe.PhaiTren => hPt, _ => 0 };
                var st = _g.Save();
                var p = P(goc);
                _g.TranslateTransform(p.X, p.Y);
                if (Math.Abs(doXoay) > 1e-9) _g.RotateTransform(-doXoay);
                _g.ScaleTransform(heSoRong, 1);
                _g.DrawString(s, f, new XSolidBrush(MauNet(lop, aci)), dx, dy, XStringFormats.BaseLineLeft);
                _g.Restore(st);
            }

            private void VeKichThuoc(KichThuocThang k, BienDoi bd)
            {
                var kt = _c.KichThuoc;
                double s = _to.TyLe; // đơn vị mô hình trên 1 mm giấy
                bool ngang = Math.Abs(k.Goc) < 45;
                var d = k.DiemDuongKichThuoc;
                Diem Q1 = ngang ? new Diem(k.Diem1.X, d.Y) : new Diem(d.X, k.Diem1.Y);
                Diem Q2 = ngang ? new Diem(k.Diem2.X, d.Y) : new Diem(d.X, k.Diem2.Y);
                var but = But(k.Lop, null, kt.MauDuong);
                double vuot = kt.VuotDuongGong * s;
                foreach (var (goc, q) in new[] { (k.Diem1, Q1), (k.Diem2, Q2) })
                {
                    var v = q - goc; double l = v.DoDai;
                    if (l < 1e-9) continue;
                    var u = v * (1 / l);
                    _g.DrawLine(but, P(bd.Ap(goc + u * (kt.KhoangCachChu > 0 ? 0 : 0))), P(bd.Ap(q + u * vuot)));
                }
                var huong = Q2 - Q1; double dai = huong.DoDai;
                if (dai > 1e-9)
                {
                    var u = huong * (1 / dai);
                    bool gach = kt.MuiTen is "ArchitecturalTick" or "Oblique";
                    _g.DrawLine(but, P(bd.Ap(Q1 - u * (gach ? vuot : 0))), P(bd.Ap(Q2 + u * (gach ? vuot : 0))));
                    double m = kt.CoMuiTen * s;
                    var n = new Diem(-u.Y, u.X);
                    var x45 = (u + n) * (0.5 * m / Math.Sqrt(2));
                    foreach (var q in new[] { Q1, Q2 })
                    {
                        if (gach) _g.DrawLine(But(k.Lop, 0.35, kt.MauDuong), P(bd.Ap(q - x45)), P(bd.Ap(q + x45)));
                        else
                        {
                            var dir = q.Equals(Q1) ? u : u * -1;
                            var nn = new Diem(-dir.Y, dir.X);
                            _g.DrawPolygon(new XSolidBrush(MauNet(k.Lop, kt.MauDuong)), new[] { P(bd.Ap(q)), P(bd.Ap(q + dir * m + nn * (m / 6))), P(bd.Ap(q + dir * m - nn * (m / 6))) }, XFillMode.Winding);
                        }
                    }
                }
                double h = (_to.CoChuKichThuoc ?? _c.CoChu.KichThuoc) * s;
                var tam = k.ViTriChu ?? new Diem((Q1.X + Q2.X) / 2 + (ngang ? 0 : -(kt.KhoangCachChu * s + h / 2)), (Q1.Y + Q2.Y) / 2 + (ngang ? kt.KhoangCachChu * s + h / 2 : 0));
                VeChu(k.ChuHienThi, bd.Ap(tam), h * bd.TyLe, (ngang ? 0 : 90) + bd.Goc, CanLe.Giua, "NX_CHU", k.Lop, kt.MauChu);
            }

            private void VeToMau(ToMau h, BienDoi bd)
            {
                var pts = h.Bien.Select(x => P(bd.Ap(x))).ToArray();
                if (h.Mau == MauToMau.Dac)
                {
                    if (h.MauRieng is { } m && !_cha.InDenTrang) _g.DrawPolygon(new XSolidBrush(XColor.FromArgb(m.R, m.G, m.B)), pts, XFillMode.Alternate);
                    else if (!MauMatNgoai.LaLopNen(h.Lop)) _g.DrawPolygon(Co(h.Lop), pts, XFillMode.Alternate);
                    return;
                }
                var duong = new XGraphicsPath { FillMode = XFillMode.Alternate };
                duong.AddPolygon(pts);
                var st = _g.Save();
                _g.IntersectClip(duong);
                var but = But(h.Lop);
                var hop = BoCuc.Hop.BaoQuanh(h.Bien);
                double T = Math.Max(h.TyLeMau, 1e-6);
                // Giới hạn số nét để tránh tệp quá nặng khi mẫu quá dày (bước tự kiểm tra đã cảnh báo trường hợp này).
                if ((hop.Rong + hop.Cao) / T > 4000) T = (hop.Rong + hop.Cao) / 4000;
                void Nghieng(double gocDo)
                {
                    double r = gocDo * Math.PI / 180;
                    var u = new Diem(Math.Cos(r), Math.Sin(r)); var n = new Diem(-u.Y, u.X);
                    var dinh = new[] { new Diem(hop.XMin, hop.YMin), new Diem(hop.XMax, hop.YMin), new Diem(hop.XMax, hop.YMax), new Diem(hop.XMin, hop.YMax) };
                    double n0 = dinh.Min(p => p.X * n.X + p.Y * n.Y), n1 = dinh.Max(p => p.X * n.X + p.Y * n.Y);
                    double t0 = dinh.Min(p => p.X * u.X + p.Y * u.Y), t1 = dinh.Max(p => p.X * u.X + p.Y * u.Y);
                    for (double v = Math.Floor(n0 / T) * T; v <= n1; v += T)
                        _g.DrawLine(but, P(bd.Ap(u * t0 + n * v)), P(bd.Ap(u * t1 + n * v)));
                }
                switch (h.Mau)
                {
                    case MauToMau.GachCheo: Nghieng(45); break;
                    case MauToMau.LuoiCheo: Nghieng(45); Nghieng(135); break;
                    case MauToMau.NetDung: Nghieng(90); break;
                    case MauToMau.NetNgang: Nghieng(0); break;
                    case MauToMau.BeTong or MauToMau.BeTongLot or MauToMau.Cat or MauToMau.Dat:
                        foreach (var (a, b) in MauVatLieu.Doan(h.Mau, hop, h.TyLeMau)) _g.DrawLine(but, P(bd.Ap(a)), P(bd.Ap(b)));
                        break;
                    case MauToMau.GachXay:
                        Nghieng(0);
                        for (double y = Math.Floor(hop.YMin / T) * T; y < hop.YMax; y += T)
                        {
                            int hang = (int)Math.Round(y / T);
                            for (double x = Math.Floor(hop.XMin / T) * T; x <= hop.XMax; x += T)
                                if (((int)Math.Round(x / T) + hang) % 2 == 0) _g.DrawLine(but, P(bd.Ap(new Diem(x, y))), P(bd.Ap(new Diem(x, y + T))));
                        }
                        break;
                }
                _g.Restore(st);
            }
        }
    }

    /// <summary>Tìm và nạp font TrueType cho PDF: Arial (Windows), Liberation Sans (cùng số đo Arial, Linux), DejaVu Sans dự phòng.
    /// Thư mục thêm: biến môi trường NHAXUONG_FONT_DIR.</summary>
    public sealed class FontNhaXuong : IFontResolver
    {
        public const string HoFont = "NX Arial";
        private static readonly object Khoa = new();
        private static FontNhaXuong? _dangDung;
        private readonly Dictionary<string, byte[]> _du = new();

        public static string? TepThuong { get; private set; }
        public static string? TepDam { get; private set; }

        public static void DangKy(ChuanBanVe chuan)
        {
            lock (Khoa)
            {
                if (_dangDung == null) DangKyChinh(chuan);
                foreach (var n in Core.SongNgu.NgonNgu.TatCa)
                    if (chuan.KieuChu.FirstOrDefault(k => k.Ten == BoCuc.ChuDich.KieuChu(n)) is { } kc) DangKyDich(n, kc.Font);
            }
        }

        /// <summary>Phông của chữ dịch: phông Windows của thứ tiếng đó, trên Linux dùng phông thay thế có đủ chữ.</summary>
        private static void DangKyDich(Core.SongNgu.NgonNguDich n, string tepChuan)
        {
            string kieu = BoCuc.ChuDich.KieuChu(n);
            if (_dangDung!._du.ContainsKey(kieu)) return;
            var ten = n switch
            {
                Core.SongNgu.NgonNguDich.Trung => new[] { tepChuan, "msyh.ttc", "msyh.ttf", "simhei.ttf", "simsun.ttc", "wqy-microhei.ttc", "wqy-zenhei.ttc" },
                Core.SongNgu.NgonNguDich.Han => new[] { tepChuan, "malgun.ttf", "gulim.ttc", "NanumGothic.ttf" },
                _ => new[] { tepChuan, "arial.ttf", "LiberationSans-Regular.ttf", "DejaVuSans.ttf" },
            };
            var tep = Tim(ten) ?? throw new InvalidOperationException($"Máy chưa có phông {Core.SongNgu.NgonNgu.Ten(n).ToLowerInvariant()} ({Core.SongNgu.NgonNgu.PhongChu(n)}) để xuất PDF song ngữ; cài gói phông đó trong Windows rồi xuất lại.");
            _dangDung._du[kieu] = PhongDau(File.ReadAllBytes(tep));
        }

        /// <summary>Tệp .ttc chứa nhiều phông, PDFsharp chỉ đọc được phông đơn: tách phông đầu tiên ra.</summary>
        internal static byte[] PhongDau(byte[] d)
        {
            int U16(int i) => d[i] << 8 | d[i + 1];
            int U32(int i) => d[i] << 24 | d[i + 1] << 16 | d[i + 2] << 8 | d[i + 3];
            if (d.Length < 16 || d[0] != 't' || d[1] != 't' || d[2] != 'c' || d[3] != 'f') return d;
            int dau = U32(12), so = U16(dau + 4), viTri = 12 + 16 * so;
            var bang = Enumerable.Range(0, so).Select(i => dau + 12 + 16 * i).ToList();
            var kq = new byte[viTri + bang.Sum(b => (U32(b + 12) + 3) & ~3)];
            Array.Copy(d, dau, kq, 0, viTri);
            for (int i = 0; i < so; i++)
            {
                int dai = U32(bang[i] + 12), o = 12 + 16 * i + 8;
                Array.Copy(d, U32(bang[i] + 8), kq, viTri, dai);
                kq[o] = (byte)(viTri >> 24); kq[o + 1] = (byte)(viTri >> 16); kq[o + 2] = (byte)(viTri >> 8); kq[o + 3] = (byte)viTri;
                viTri += (dai + 3) & ~3;
            }
            return kq;
        }

        private static void DangKyChinh(ChuanBanVe chuan)
        {
            var ten = chuan.KieuChu.Where(k => !BoCuc.ChuDich.LaKieuDich(k.Ten)).Select(k => k.Font).ToList();
            string? thuong = Tim(ten.Where(t => !LaDam(t)).Concat(new[] { "arial.ttf", "LiberationSans-Regular.ttf", "DejaVuSans.ttf" }));
            string? dam = Tim(ten.Where(LaDam).Concat(new[] { "arialbd.ttf", "LiberationSans-Bold.ttf", "DejaVuSans-Bold.ttf" })) ?? thuong;
            if (thuong == null) throw new InvalidOperationException("Không tìm thấy font Arial / Liberation Sans / DejaVu Sans để xuất PDF; cài font hoặc đặt NHAXUONG_FONT_DIR.");
            var r = new FontNhaXuong();
            r._du["NX-R"] = File.ReadAllBytes(thuong);
            r._du["NX-B"] = File.ReadAllBytes(dam!);
            TepThuong = thuong; TepDam = dam;
            if (GlobalFontSettings.FontResolver == null) GlobalFontSettings.FontResolver = r;
            _dangDung = r;
        }

        private static bool LaDam(string t) => t.IndexOf("bd", StringComparison.OrdinalIgnoreCase) >= 0 || t.IndexOf("bold", StringComparison.OrdinalIgnoreCase) >= 0;

        private static string? Tim(IEnumerable<string> ten)
        {
            var thuMuc = new List<string>();
            var env = Environment.GetEnvironmentVariable("NHAXUONG_FONT_DIR");
            if (!string.IsNullOrEmpty(env)) thuMuc.Add(env!);
            var win = Environment.GetEnvironmentVariable("WINDIR");
            if (!string.IsNullOrEmpty(win)) thuMuc.Add(Path.Combine(win!, "Fonts"));
            thuMuc.AddRange(new[] { "/usr/share/fonts", "/usr/local/share/fonts", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".fonts"), "/Library/Fonts", "/System/Library/Fonts" });
            foreach (var t in ten)
                foreach (var d in thuMuc.Where(Directory.Exists))
                {
                    try
                    {
                        var f = Directory.EnumerateFiles(d, "*", SearchOption.AllDirectories).FirstOrDefault(x => string.Equals(Path.GetFileName(x), t, StringComparison.OrdinalIgnoreCase));
                        if (f != null) return f;
                    }
                    catch (UnauthorizedAccessException) { }
                    catch (IOException) { }
                }
            return null;
        }

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic) => _du.ContainsKey(familyName) ? new(familyName) : new(isBold ? "NX-B" : "NX-R");

        public byte[]? GetFont(string faceName) => _du.TryGetValue(faceName, out var b) ? b : null;
    }
}
