using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>
    /// Đọc hình từ tệp CAD (DXF; DWG khi chạy trong AutoCAD) thành danh sách thực thể trung gian. Dùng chung cho block cửa và các phần đọc lại bản vẽ.
    /// </summary>
    public static class DocHinhCad
    {
        /// <summary>Đổi DWG sang tệp DXF tạm, trả về đường dẫn DXF. Plugin AutoCAD gán hàm này; chương trình độc lập không đọc được DWG.</summary>
        public static Func<string, string>? DoiDwgSangDxf { get; set; }

        private static readonly Dictionary<string, (DateTime Ngay, DxfDocument Doc)> Nho = new(StringComparer.OrdinalIgnoreCase);

        public static DxfDocument Mo(string tep)
        {
            if (!File.Exists(tep)) throw new InvalidOperationException($"Không thấy tệp '{tep}'.");
            string khoa = Path.GetFullPath(tep); var ngay = File.GetLastWriteTimeUtc(tep);
            lock (Nho)
            {
                if (Nho.TryGetValue(khoa, out var co) && co.Ngay == ngay) return co.Doc;
                string dxf = tep;
                if (tep.EndsWith(".dwg", StringComparison.OrdinalIgnoreCase))
                    dxf = DoiDwgSangDxf?.Invoke(tep) ?? throw new InvalidOperationException($"Tệp DWG '{Path.GetFileName(tep)}' chỉ đọc được khi mở hộp thoại trong AutoCAD (lệnh NHAXUONG). Ở chương trình độc lập, hãy lưu tệp sang DXF (SAVEAS, AutoCAD 2000 trở lên).");
                DxfDocument? d;
                try { d = DxfDocument.Load(dxf); }
                catch (Exception e) when (e is not OutOfMemoryException) { throw new InvalidOperationException($"Không đọc được tệp '{Path.GetFileName(tep)}': {e.Message} Hãy lưu lại sang DXF AutoCAD 2000 trở lên.", e); }
                if (d == null) throw new InvalidOperationException($"Không đọc được tệp '{Path.GetFileName(tep)}'.");
                Nho[khoa] = (ngay, d);
                return d;
            }
        }

        /// <summary>Tên các block người dùng đặt trong tệp (bỏ block vô danh kể cả loại sinh khi dán "Paste as Block" A$C…, block của kích thước).</summary>
        public static List<string> CacKhoi(string tep) =>
            Mo(tep).Blocks.Items.Where(b => !b.Name.StartsWith("*", StringComparison.Ordinal) && !b.Name.StartsWith("_", StringComparison.Ordinal) && !b.Name.StartsWith("A$C", StringComparison.OrdinalIgnoreCase) && b.Entities.Count > 0).Select(b => b.Name).OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase).ToList();

        /// <summary>Hình của một block (hoặc toàn bộ model space), đã nổ mọi block con. Bỏ thực thể ẩn, chữ, kích thước, hatch.</summary>
        public static List<ThucThe> Hinh(string tep, string? tenKhoi)
        {
            var d = Mo(tep);
            IEnumerable<EntityObject> ds;
            if (string.IsNullOrWhiteSpace(tenKhoi)) ds = d.Entities.All;
            else ds = (d.Blocks.Items.FirstOrDefault(b => string.Equals(b.Name, tenKhoi!.Trim(), StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidOperationException($"Tệp '{Path.GetFileName(tep)}' không có block '{tenKhoi}'.")).Entities;
            var kq = new List<ThucThe>();
            foreach (var e in ds) Doi(e, kq, 0);
            return kq;
        }

        private static void Doi(EntityObject e, List<ThucThe> kq, int sau)
        {
            if (!e.IsVisible || sau > 8) return;
            string lop = e.Layer.Name;
            Diem P(Vector3 v) => new(v.X, v.Y);
            void Da(IEnumerable<Vector2> d, bool kin) { var l = d.Select(v => new Diem(v.X, v.Y)).ToList(); if (l.Count >= 2) kq.Add(new DaTuyen(lop, l, kin)); }
            switch (e)
            {
                case Line l: kq.Add(new DuongThang(lop, P(l.StartPoint), P(l.EndPoint))); break;
                case Circle c: kq.Add(new DuongTron(lop, P(c.Center), c.Radius)); break;
                case Arc a:
                    // Cung vẽ đối xứng gương có pháp tuyến −Z: góc đo ngược.
                    if (a.Normal.Z < 0) kq.Add(new CungTron(lop, P(a.Center), a.Radius, 180 - a.EndAngle, 180 - a.StartAngle));
                    else kq.Add(new CungTron(lop, P(a.Center), a.Radius, a.StartAngle, a.EndAngle));
                    break;
                case Polyline2D p:
                    if (p.Vertexes.Any(v => Math.Abs(v.Bulge) > 1e-9) || p.Normal.Z < 0) { foreach (var x in p.Explode()) Doi(x, kq, sau + 1); }
                    else Da(p.Vertexes.Select(v => v.Position), p.IsClosed);
                    break;
                case Polyline3D p3: Da(p3.Vertexes.Select(v => new Vector2(v.X, v.Y)), p3.IsClosed); break;
                case Ellipse el:
                {
                    var tam = P(el.Center);
                    var ds = el.PolygonalVertexes(48).Select(v => new Vector2(v.X + tam.X, v.Y + tam.Y));
                    Da(ds, el.IsFullEllipse);
                    break;
                }
                case Spline sp: Da(sp.PolygonalVertexes(48).Select(v => new Vector2(v.X, v.Y)), sp.IsClosed); break;
                case Insert i: foreach (var x in i.Explode()) Doi(x, kq, sau + 1); break;
            }
        }
    }

    /// <summary>
    /// Block cửa mặt bằng của người dùng, đã đo và đưa về quy ước của phần mềm: x dọc tường, gốc giữa lỗ cửa; cửa có cánh: y = 0 là mặt tường phía cánh mở,
    /// cánh ở y dương, khuôn ở y âm; cửa sổ, cửa cuốn: y = 0 giữa bề dày. Bề rộng là bề rộng LỖ CỬA (không tính cung mở, chữ, ghi chú vẽ quanh cửa).
    /// </summary>
    public sealed class BlockCua
    {
        public double Rong { get; private set; }
        /// <summary>Bề dày phần khuôn / khung nằm trong tường; 0 khi block không vẽ khuôn.</summary>
        public double Day { get; private set; }
        public bool CoCanh { get; private set; }
        /// <summary>Số cánh mở đo được theo cung (0 với cửa sổ, cửa cuốn).</summary>
        public int SoCanh { get; private set; }
        public List<ThucThe> Hinh { get; } = new();

        private static Hop? HopCua(ThucThe t) => t switch
        {
            DuongThang d => Hop.BaoQuanh(new[] { d.Dau, d.Cuoi }), DaTuyen p => Hop.BaoQuanh(p.Dinh),
            DuongTron c => new Hop(c.Tam.X - c.BanKinh, c.Tam.Y - c.BanKinh, c.Tam.X + c.BanKinh, c.Tam.Y + c.BanKinh), _ => null,
        };

        public static BlockCua Doc(string tep, string? tenKhoi, LoaiCua loai) => Tu(DocHinhCad.Hinh(tep, tenKhoi), loai is LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem);

        /// <summary>Đo và chuẩn hoá hình vẽ. Ném <see cref="InvalidOperationException"/> với lời giải thích khi không tìm được bề rộng cửa.</summary>
        public static BlockCua Tu(List<ThucThe> hinh, bool cuaDi)
        {
            var net = hinh.Where(t => HopCua(t) != null).Select(t => (T: t, H: HopCua(t)!.Value)).ToList();
            if (net.Count == 0) throw new InvalidOperationException("Block cửa không có nét vẽ nào (chỉ có chữ, hatch hoặc thực thể ẩn).");
            var cung = hinh.OfType<CungTron>().Where(a => a.BanKinh > 200 && Quet(a) is > 30 and < 170).ToList();
            var b = new BlockCua();
            Diem e, n, goc;   // e: dọc tường, n: phía cánh mở, goc: gốc quy ước (theo toạ độ block)
            if (cuaDi && cung.Count > 0)
            {
                double rMax = cung.Max(a => a.BanKinh);
                cung = cung.Where(a => a.BanKinh > 0.9 * rMax || (a.BanKinh > 0.25 * rMax && !cung.Any(o => o.BanKinh > a.BanKinh + 1 && (o.Tam - a.Tam).DoDai < 0.2 * o.BanKinh))).ToList();
                var chinh = cung.OrderByDescending(a => a.BanKinh).First();
                (e, n) = HuongCanh(chinh, net);
                double Doc(Diem p) => p.X * e.X + p.Y * e.Y; double Ngang(Diem p) => p.X * n.X + p.Y * n.Y;
                double ban = Ngang(chinh.Tam);
                // Các cánh cùng đường bản lề với cánh chính.
                var canh = cung.Where(a => Math.Abs(Ngang(a.Tam) - ban) < 0.15 * chinh.BanKinh).ToList();
                double lo = double.MaxValue, hi = double.MinValue;
                foreach (var a in canh)
                {
                    var (e1, _) = HuongCanh(a, net);
                    double c0 = Doc(a.Tam), c1 = c0 + a.BanKinh * (e1.X * e.X + e1.Y * e.Y);
                    lo = Math.Min(lo, Math.Min(c0, c1)); hi = Math.Max(hi, Math.Max(c0, c1));
                }
                double canhLo = lo, canhHi = hi;
                // Khuôn: nét nằm ở phía không mở cánh, sát hai đầu cánh (tối đa 150 mm ra ngoài); đoạn tường vẽ kèm dài hơn thì không tính.
                double nTren = ban + 0.1 * chinh.BanKinh, nLo = ban, nHi = ban;
                foreach (var (_, h) in net)
                {
                    var (d0, d1) = Khoang(h, e); var (q0, q1) = Khoang(h, n);
                    if (q1 > nTren || q0 < ban - 500 || d0 < canhLo - 150 || d1 > canhHi + 150) continue;
                    lo = Math.Min(lo, d0); hi = Math.Max(hi, d1); nLo = Math.Min(nLo, q0); nHi = Math.Max(nHi, q1);
                }
                b.CoCanh = true; b.SoCanh = canh.Select(a => (Math.Round(a.Tam.X / 20), Math.Round(a.Tam.Y / 20))).Distinct().Count();
                b.Rong = hi - lo; b.Day = nHi - nLo;
                // Một cánh: bản lề về phía x âm.
                if (b.SoCanh == 1 && Doc(chinh.Tam) > (lo + hi) / 2) { e *= -1; (lo, hi) = (-hi, -lo); }
                goc = e * ((lo + hi) / 2) + n * nHi;
            }
            else
            {
                var bao = Hop.BaoQuanh(net.SelectMany(x => new[] { new Diem(x.H.XMin, x.H.YMin), new Diem(x.H.XMax, x.H.YMax) }));
                e = bao.Rong >= bao.Cao ? new Diem(1, 0) : new Diem(0, 1); n = new Diem(-e.Y, e.X);
                double dai = net.Max(x => { var (a, c) = Khoang(x.H, e); return c - a; });
                // Dải tường: các nét dài chạy dọc cửa, mỏng theo phương ngang tường; thêm khung hai đầu chạm dải. Mũi tên, ký hiệu vẽ ngoài dải bỏ qua.
                var chay = net.Where(x => { var (a, c) = Khoang(x.H, e); var (q0, q1) = Khoang(x.H, n); return c - a > 0.6 * dai && q1 - q0 <= 500; }).ToList();
                if (chay.Count == 0) throw new InvalidOperationException("Không nhận ra hình mặt bằng của cửa: không có nét nào chạy dọc theo tường.");
                double nLo = chay.Min(x => Khoang(x.H, n).A), nHi = chay.Max(x => Khoang(x.H, n).B), lo = double.MaxValue, hi = double.MinValue;
                if (nHi - nLo > 600)
                {
                    // Nhiều dải (vd vẽ cả hình chiếu): lấy dải của nét dài nhất.
                    var g = chay.OrderByDescending(x => Khoang(x.H, e).B - Khoang(x.H, e).A).First(); (nLo, nHi) = Khoang(g.H, n);
                }
                foreach (var (_, h) in net)
                {
                    var (q0, q1) = Khoang(h, n);
                    if (q1 - q0 > 500 || q1 < nLo - 1 || q0 > nHi + 1) continue;
                    var (d0, d1) = Khoang(h, e); lo = Math.Min(lo, d0); hi = Math.Max(hi, d1); nLo = Math.Min(nLo, q0); nHi = Math.Max(nHi, q1);
                }
                b.Rong = hi - lo; b.Day = nHi - nLo;
                goc = e * ((lo + hi) / 2) + n * ((nLo + nHi) / 2);
                // Mũi tên, ký hiệu nằm hẳn ngoài dải tường: phần mềm tự vẽ hướng vào và mã cửa nên không chép theo.
                hinh = hinh.Where(t => HopCua(t) is not Hop h || Khoang(h, n) is var (q0, q1) && q1 >= nLo - 300 && q0 <= nHi + 300).ToList();
            }
            if (b.Rong < 300 || b.Rong > 20000)
                throw new InvalidOperationException($"Bề rộng cửa đo từ block là {b.Rong.ToString("0", CultureInfo.InvariantCulture)} mm, ngoài khoảng 300–20000 mm. Block phải vẽ theo mm, tỷ lệ 1:1.");
            // Đưa về quy ước (e → +X, n → +Y).
            Diem V(Diem p) { var d = p - goc; return new Diem(d.X * e.X + d.Y * e.Y, d.X * n.X + d.Y * n.Y); }
            bool guong = e.X * n.Y - e.Y * n.X < 0;
            foreach (var t in hinh)
                switch (t)
                {
                    case DuongThang d: b.Hinh.Add(new DuongThang(d.Lop, V(d.Dau), V(d.Cuoi))); break;
                    case DaTuyen p: b.Hinh.Add(new DaTuyen(p.Lop, p.Dinh.Select(V), p.Kin)); break;
                    case DuongTron c: b.Hinh.Add(new DuongTron(c.Lop, V(c.Tam), c.BanKinh)); break;
                    case CungTron a:
                        double G(double g) { double r = g * Math.PI / 180; var u = new Diem(Math.Cos(r), Math.Sin(r)); return Math.Atan2(u.X * n.X + u.Y * n.Y, u.X * e.X + u.Y * e.Y) * 180 / Math.PI; }
                        double g0 = G(a.GocDau), g1 = G(a.GocCuoi); if (guong) (g0, g1) = (g1, g0);
                        b.Hinh.Add(new CungTron(a.Lop, V(a.Tam), a.BanKinh, (g0 + 360) % 360, (g1 + 360) % 360));
                        break;
                }
            return b;
        }

        private static double Quet(CungTron a) => ((a.GocCuoi - a.GocDau) % 360 + 360) % 360;

        private static (double A, double B) Khoang(Hop h, Diem d)
        {
            double a = h.XMin * d.X + h.YMin * d.Y, b = h.XMax * d.X + h.YMax * d.Y;
            return (Math.Min(a, b), Math.Max(a, b));
        }

        /// <summary>Hướng đóng (dọc tường) và hướng mở của một cánh: đầu cung có vẽ cánh cửa là hướng mở; không phân biệt được thì coi tường nằm ngang.</summary>
        private static (Diem E, Diem N) HuongCanh(CungTron a, List<(ThucThe T, Hop H)> net)
        {
            Diem Tron(double g) { double r = g * Math.PI / 180; double x = Math.Cos(r), y = Math.Sin(r); return Math.Abs(x) >= Math.Abs(y) ? new Diem(Math.Sign(x), 0) : new Diem(0, Math.Sign(y)); }
            double Lech(double g) { double m = ((g % 90) + 90) % 90; return Math.Min(m, 90 - m); }
            double DaiCanh(Diem d)
            {
                // Nét chạy dọc tia bản lề → d, cách tia không quá 120, dài quá nửa bán kính.
                var v = new Diem(-d.Y, d.X); double c0 = a.Tam.X * d.X + a.Tam.Y * d.Y, c1 = a.Tam.X * v.X + a.Tam.Y * v.Y, max = 0;
                foreach (var (_, h) in net)
                {
                    var (p0, p1) = Khoang(h, d); var (q0, q1) = Khoang(h, v);
                    if (q0 < c1 - 120 || q1 > c1 + 120 || p1 < c0 + 0.5 * a.BanKinh || p1 > c0 + 1.15 * a.BanKinh || p0 < c0 - 0.15 * a.BanKinh) continue;
                    max = Math.Max(max, p1 - Math.Max(p0, c0));
                }
                return max > 0.5 * a.BanKinh ? max : 0;
            }
            var d0 = Tron(a.GocDau); var d1 = Tron(a.GocCuoi);
            if (d0.X == d1.X && d0.Y == d1.Y)
            {
                // Cánh mở nghiêng dưới 90°: đầu cung nằm đúng phương trục là vị trí đóng.
                bool dauDong = Lech(a.GocDau) <= Lech(a.GocCuoi);
                double g = (dauDong ? a.GocDau : a.GocCuoi) * Math.PI / 180, k = (dauDong ? a.GocCuoi : a.GocDau) * Math.PI / 180;
                var dong = Tron(dauDong ? a.GocDau : a.GocCuoi); double cheo = Math.Cos(g) * Math.Sin(k) - Math.Sin(g) * Math.Cos(k);
                return (dong, cheo > 0 ? new Diem(-dong.Y, dong.X) : new Diem(dong.Y, -dong.X));
            }
            if (Lech(a.GocDau) > 10 && Lech(a.GocCuoi) <= 10) return (d1, d0);
            if (Lech(a.GocCuoi) > 10 && Lech(a.GocDau) <= 10) return (d0, d1);
            double l0 = DaiCanh(d0), l1 = DaiCanh(d1);
            bool mo0 = l0 > 0 && l1 <= 0 || (l0 > 0 == l1 > 0 && Math.Abs(d0.Y) > 0.5);
            return mo0 ? (d1, d0) : (d0, d1);
        }

        /// <summary>Hình block cho lỗ cửa rộng <paramref name="w"/> trên tường dày <paramref name="t"/>, mọi nét theo lớp <paramref name="lop"/>.</summary>
        public IEnumerable<ThucThe> Dung(double w, double t, string lop, bool satMatNgoai)
        {
            double k = w / Rong, h = t / 2;
            Func<Diem, Diem> V;
            if (CoCanh)
            {
                // Cánh giữ đúng tỷ lệ; phần khuôn trong tường kéo theo bề dày tường.
                double kd = Day > 20 ? t / Day : k;
                V = p => new Diem(p.X * k, h + p.Y * (p.Y < 0 ? kd : k));
            }
            else
            {
                // Khung dày gần bằng tường: kéo cho vừa tường. Mỏng (ray cửa cuốn, cánh cửa sổ): giữ nguyên, đặt sát mặt ngoài.
                bool vua = Day >= 0.7 * t; double ky = vua ? t / Day : 1, y0 = vua || !satMatNgoai ? 0 : -h + Day / 2;
                V = p => new Diem(p.X * k, y0 + p.Y * ky);
            }
            yield return new DuongThang(lop, new Diem(-w / 2, -h), new Diem(-w / 2, h));
            yield return new DuongThang(lop, new Diem(w / 2, -h), new Diem(w / 2, h));
            foreach (var x in Hinh)
                switch (x)
                {
                    case DuongThang d: yield return new DuongThang(lop, V(d.Dau), V(d.Cuoi)); break;
                    case DaTuyen p: yield return new DaTuyen(lop, p.Dinh.Select(V), p.Kin); break;
                    case DuongTron c: yield return new DuongTron(lop, V(c.Tam), c.BanKinh * k); break;
                    case CungTron a: yield return new CungTron(lop, V(a.Tam), a.BanKinh * k, a.GocDau, a.GocCuoi); break;
                }
        }

        private static IEnumerable<(string Ten, string Duong, LoaiCua Loai, MotMauCua Mau)> CacMau(MauCuaKhaiBao m) => new[]
        {
            ("cửa đi", "cuaDi", LoaiCua.CuaDi1Canh, m.CuaDi), ("cửa sổ", "cuaSo", LoaiCua.CuaSo, m.CuaSo), ("cửa cuốn", "cuaCuon", LoaiCua.CuaCuon, m.CuaCuon),
        };

        /// <summary>Đọc block của từng loại cửa đã khai: ô rộng còn trống thì điền bề rộng đo được, để lỗ cửa trên tường mở đúng theo block.
        /// Đã nhập kích thước khác thì ô nhập được dùng, block co giãn theo và có dòng thông tin. Gọi TRƯỚC khi dựng mô hình.</summary>
        public static void DienKichThuoc(CongTrinh ct, DanhSachThongBao tb)
        {
            if (ct.KienTruc?.MauCua is not MauCuaKhaiBao m) return;
            foreach (var (ten, duong, loai, mau) in CacMau(m))
            {
                mau.SoCanhBlock = null;
                if (string.IsNullOrWhiteSpace(mau.TepBlock)) continue;
                string o = $"kienTruc.mauCua.{duong}.tepBlock";
                try
                {
                    var b = Doc(mau.TepBlock!, mau.TenBlock, loai);
                    double r = Math.Round(b.Rong);
                    if (mau.Rong == null) { mau.Rong = r; tb.ThongTin(o, $"Block {ten}: đo được lỗ cửa rộng {r:0} mm, đã dùng làm bề rộng {ten}."); }
                    if (b.CoCanh)
                    {
                        mau.SoCanhBlock = b.SoCanh;
                        if (b.SoCanh >= 2 && mau.Rong < CuaDinhVi.RongHaiCanh) tb.ThongTin(o, $"Block {ten} có 2 cánh nhưng rộng {mau.Rong:0} mm, hẹp hơn {CuaDinhVi.RongHaiCanh:0} mm của cửa 2 cánh. Bản vẽ theo block; muốn 1 cánh thì chọn block 1 cánh.");
                    }
                    if (Math.Abs(mau.Rong.Value - r) > 1) tb.ThongTin(o, $"Block {ten} rộng {r:0} mm nhưng ô nhập là {mau.Rong:0} mm: lấy theo ô nhập, block được co giãn cho vừa.");
                }
                catch (InvalidOperationException e) { tb.CanhBao(o, $"Block {ten}: {e.Message} Tạm dùng block mẫu của phần mềm."); }
            }
        }

        /// <summary>Các block đọc được, theo loại cửa; tệp lỗi thì bỏ qua (đã cảnh báo ở <see cref="DienKichThuoc"/>).</summary>
        internal static Dictionary<LoaiCua, BlockCua> DocMau(MauCuaKhaiBao? m)
        {
            var kq = new Dictionary<LoaiCua, BlockCua>();
            if (m == null) return kq;
            foreach (var (_, _, loai, mau) in CacMau(m))
            {
                if (string.IsNullOrWhiteSpace(mau.TepBlock)) continue;
                try
                {
                    var b = Doc(mau.TepBlock!, mau.TenBlock, loai);
                    kq[loai] = b;
                    if (loai == LoaiCua.CuaDi1Canh) { kq[LoaiCua.CuaDi2Canh] = b; kq[LoaiCua.CuaThoatHiem] = b; }
                }
                catch (InvalidOperationException) { }
            }
            return kq;
        }
    }
}
