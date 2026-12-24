#if NETFRAMEWORK
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif

namespace NhaXuong.SketchUp
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using NhaXuong.Core.MoHinh3D;
    using NhaXuong.Core.QuyTac;

    /// <summary>Vật liệu SketchUp: tên, màu 0–255, độ đục (1 = đặc, kính &lt; 1).</summary>
    public sealed record VatLieuSk(string Ten, int R, int G, int B, double Duc = 1);

    /// <summary>Một mặt phẳng: vòng ngoài ngược chiều kim đồng hồ khi nhìn từ phía pháp tuyến ra ngoài, các vòng lỗ ngược lại.</summary>
    public sealed class MatSk
    {
        public List<Diem3> Vong { get; set; } = new();
        public List<List<Diem3>> Lo { get; set; } = new();
        public Diem3 PhapTuyen => CanhSketchUp.PhapTuyen(Vong);
    }

    /// <summary>Một khối kín cùng vật liệu; trong SketchUp mỗi khối là một group nên các khối chạm nhau không dính nét.</summary>
    public sealed class KhoiSk
    {
        public string Ten { get; set; } = "";
        public string VatLieu { get; set; } = "";
        /// <summary>Khối tròn xoay: làm mềm các cạnh dọc.</summary>
        public bool Tron { get; set; }
        public List<MatSk> Mat { get; set; } = new();
    }

    /// <summary>Khuôn component (definition) dùng chung cho mọi bản sao.</summary>
    public sealed class KhuonSk
    {
        public string Ten { get; set; } = "";
        public string MoTa { get; set; } = "";
        /// <summary>Hình phẳng luôn quay mặt về người xem (người minh hoạ).</summary>
        public bool QuayTheoMat { get; set; }
        public List<KhoiSk> Khoi { get; } = new();
        public List<BanSaoSk> Con { get; } = new();
    }

    /// <summary>Bản sao component: gốc và ba trục đơn vị của hệ cục bộ trong hệ chứa nó.</summary>
    public sealed class BanSaoSk
    {
        public KhuonSk Khuon { get; set; } = null!;
        public Diem3 Goc { get; set; }
        public Diem3 X { get; set; } = Diem3.TrucX;
        public Diem3 Y { get; set; } = Diem3.TrucY;
        public Diem3 Z { get; set; } = Diem3.TrucZ;
        public string Ten { get; set; } = "";
        /// <summary>Tag (layer) trong SketchUp; chỉ dùng cho bản sao ngoài cùng.</summary>
        public string Nhan { get; set; } = "";
        public Diem3 Ra(Diem3 p) => Goc + X * p.X + Y * p.Y + Z * p.Z;
    }

    /// <summary>Góc nhìn đặt sẵn (scene): mắt, đích, góc mở đứng (độ), các tag tắt trong góc này.</summary>
    public sealed record GocNhinSk(string Ten, Diem3 Mat, Diem3 Dich, double GocMo, string[] AnNhan);

    /// <summary>Cảnh SketchUp: vật liệu, khuôn component, bản sao. Hai bộ ghi (.dae, .rb) đọc cùng một cảnh nên ra cùng một mô hình.</summary>
    public sealed class CanhSketchUp
    {
        public string Ten { get; set; } = "";
        public Dictionary<string, VatLieuSk> VatLieu { get; } = new();
        public List<KhuonSk> Khuon { get; } = new();
        public List<BanSaoSk> BanSao { get; } = new();
        /// <summary>Phần của công trình chưa có trong mô hình, để báo cho người dùng.</summary>
        public List<string> ChuaXuat { get; } = new();

        public List<GocNhinSk> GocNhin { get; } = new();
        /// <summary>Giờ đặt nắng (giờ địa phương) và tháng, chọn để mặt tiền có nắng; hướng bắc (độ, thuận chiều kim đồng hồ từ trục Y).</summary>
        public (int Thang, double Gio, double Bac) Nang { get; set; } = (12, 9, 0);

        private readonly Dictionary<string, KhuonSk> _theoHinh = new(), _theoKhoa = new();
        private readonly Dictionary<string, int> _soTen = new();

        /// <summary>Khuôn theo khoá: đã có thì dùng lại, không dựng hình.</summary>
        public KhuonSk Lay(string khoa, Func<KhuonSk> dung)
        {
            if (!_theoKhoa.TryGetValue(khoa, out var k)) _theoKhoa[khoa] = k = Gop(dung());
            return k;
        }

        /// <summary>Đưa khuôn vào cảnh; khuôn trùng hình, trùng vật liệu, trùng tên gốc với khuôn đã có thì trả về khuôn cũ.</summary>
        public KhuonSk Gop(KhuonSk k)
        {
            string hinh = ChuKy(k);
            if (_theoHinh.TryGetValue(hinh, out var cu)) return cu;
            _theoHinh[hinh] = k;
            string goc = k.Ten;
            int n = _soTen[goc] = _soTen.TryGetValue(goc, out var c) ? c + 1 : 1;
            if (n > 1) k.Ten = $"{goc} ({n})";
            Khuon.Add(k);
            return k;
        }

        public BanSaoSk Dat(KhuonSk k, string nhan, string ten, Diem3 goc, Diem3? x = null, Diem3? y = null, Diem3? z = null)
        {
            var b = new BanSaoSk { Khuon = k, Nhan = nhan, Ten = ten, Goc = goc, X = x ?? Diem3.TrucX, Y = y ?? Diem3.TrucY, Z = z ?? Diem3.TrucZ };
            BanSao.Add(b);
            return b;
        }

        private string ChuKy(KhuonSk k)
        {
            var sb = new StringBuilder(k.Ten).Append('|');
            void P(Diem3 p) => sb.Append(So(p.X)).Append(',').Append(So(p.Y)).Append(',').Append(So(p.Z)).Append(' ');
            foreach (var h in k.Khoi)
            {
                sb.Append('#').Append(h.VatLieu).Append(':');
                foreach (var m in h.Mat) { foreach (var p in m.Vong) P(p); foreach (var l in m.Lo) { sb.Append('o'); foreach (var p in l) P(p); } sb.Append(';'); }
            }
            foreach (var c in k.Con) { sb.Append('@').Append(Khuon.IndexOf(c.Khuon)).Append(' '); P(c.Goc); P(c.X); P(c.Y); P(c.Z); }
            return sb.ToString();
        }

        internal static string So(double v)
        {
            v = Math.Round(v, 3);
            return v == 0 ? "0" : v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        // ───────────────────────── hình học ─────────────────────────

        public static Diem3 PhapTuyen(IReadOnlyList<Diem3> v)
        {
            double x = 0, y = 0, z = 0;
            for (int i = 0; i < v.Count; i++)
            {
                var a = v[i]; var b = v[(i + 1) % v.Count];
                x += (a.Y - b.Y) * (a.Z + b.Z); y += (a.Z - b.Z) * (a.X + b.X); z += (a.X - b.X) * (a.Y + b.Y);
            }
            return new Diem3(x, y, z).DonVi;
        }

        /// <summary>Kéo một vòng phẳng (có thể có lỗ) theo véc tơ <paramref name="v"/> thành khối kín, mọi pháp tuyến hướng ra ngoài.</summary>
        public static KhoiSk Keo(string ten, string vatLieu, IEnumerable<Diem3> vong, Diem3 v, IEnumerable<IEnumerable<Diem3>>? lo = null, bool tron = false)
        {
            var ngoai = BoTrung(vong);
            if (PhapTuyen(ngoai).Nhan(v) < 0) ngoai.Reverse();
            var trong = new List<List<Diem3>>();
            foreach (var l in lo ?? Enumerable.Empty<IEnumerable<Diem3>>())
            {
                var t = BoTrung(l);
                if (t.Count < 3) continue;
                if (PhapTuyen(t).Nhan(v) > 0) t.Reverse();
                trong.Add(t);
            }
            var k = new KhoiSk { Ten = ten, VatLieu = vatLieu, Tron = tron };
            List<Diem3> Day(List<Diem3> d) => Enumerable.Reverse(d).ToList();
            k.Mat.Add(new MatSk { Vong = Day(ngoai), Lo = trong.Select(Day).ToList() });
            k.Mat.Add(new MatSk { Vong = ngoai.Select(p => p + v).ToList(), Lo = trong.Select(t => t.Select(p => p + v).ToList()).ToList() });
            foreach (var d in new[] { ngoai }.Concat(trong))
                for (int i = 0; i < d.Count; i++)
                {
                    var a = d[i]; var b = d[(i + 1) % d.Count];
                    k.Mat.Add(new MatSk { Vong = new List<Diem3> { a, b, b + v, a + v } });
                }
            return k;
        }

        /// <summary>Khối nối hai vòng cùng số đỉnh (thanh vát): các cạnh tương ứng song song nên mặt bên phẳng.</summary>
        public static KhoiSk Noi(string ten, string vatLieu, List<Diem3> dau, List<Diem3> cuoi)
        {
            if (PhapTuyen(dau).Nhan(cuoi[0] - dau[0]) < 0) { dau = Enumerable.Reverse(dau).ToList(); cuoi = Enumerable.Reverse(cuoi).ToList(); }
            var k = new KhoiSk { Ten = ten, VatLieu = vatLieu };
            k.Mat.Add(new MatSk { Vong = Enumerable.Reverse(dau).ToList() });
            k.Mat.Add(new MatSk { Vong = cuoi.ToList() });
            for (int i = 0; i < dau.Count; i++) { int j = (i + 1) % dau.Count; k.Mat.Add(new MatSk { Vong = new List<Diem3> { dau[i], dau[j], cuoi[j], cuoi[i] } }); }
            return k;
        }

        public static KhoiSk Hop(string ten, string vatLieu, double x0, double y0, double z0, double x1, double y1, double z1)
        {
            double a0 = Math.Min(x0, x1), a1 = Math.Max(x0, x1), b0 = Math.Min(y0, y1), b1 = Math.Max(y0, y1), c0 = Math.Min(z0, z1), c1 = Math.Max(z0, z1);
            return Keo(ten, vatLieu, new Diem3[] { new(a0, b0, c0), new(a1, b0, c0), new(a1, b1, c0), new(a0, b1, c0) }, new Diem3(0, 0, c1 - c0));
        }

        /// <summary>Thanh hình chữ nhật từ a đến b: rộng theo phương ngang, cao vuông góc trục thanh; a, b ở tim tiết diện.</summary>
        public static KhoiSk ThanhHop(string ten, string vatLieu, Diem3 a, Diem3 b, double rong, double cao)
        {
            var d = (b - a).DonVi; var u = DungMoHinh3D.LenVuongGoc(d); var n = u.Cheo(d).DonVi;
            return Keo(ten, vatLieu, new[] { a - n * (rong / 2) - u * (cao / 2), a + n * (rong / 2) - u * (cao / 2), a + n * (rong / 2) + u * (cao / 2), a - n * (rong / 2) + u * (cao / 2) }, b - a);
        }

        /// <summary>Khối tròn kiểu tán cây: khối hai mươi mặt chia nhỏ một lần, đỉnh xê dịch ngẫu nhiên cố định theo <paramref name="hat"/>.</summary>
        public static KhoiSk Cau(string ten, string vatLieu, Diem3 tam, double rx, double ry, double rz, double xoXech = 0, int hat = 1)
        {
            double t = (1 + Math.Sqrt(5)) / 2;
            var d = new List<Diem3> { new(-1, t, 0), new(1, t, 0), new(-1, -t, 0), new(1, -t, 0), new(0, -1, t), new(0, 1, t), new(0, -1, -t), new(0, 1, -t), new(t, 0, -1), new(t, 0, 1), new(-t, 0, -1), new(-t, 0, 1) };
            int[] mat = { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
            var giua = new Dictionary<(int, int), int>();
            int Giua(int a, int b) { var k = a < b ? (a, b) : (b, a); if (!giua.TryGetValue(k, out int i)) { giua[k] = i = d.Count; d.Add((d[a] + d[b]) * 0.5); } return i; }
            var tg = new List<int[]>();
            for (int i = 0; i < mat.Length; i += 3)
            {
                int a = mat[i], b = mat[i + 1], c = mat[i + 2], x = Giua(a, b), y = Giua(b, c), z = Giua(c, a);
                tg.Add(new[] { a, x, z }); tg.Add(new[] { b, y, x }); tg.Add(new[] { c, z, y }); tg.Add(new[] { x, y, z });
            }
            // Bộ sinh số tự viết để mọi phiên bản .NET ra cùng một hình.
            uint so = (uint)hat * 2654435761u;
            double Ngau() { so = so * 1664525u + 1013904223u; return (so >> 8) / 16777216.0 * 2 - 1; }
            var p = d.Select(v => { var n = v.DonVi * (1 + xoXech * Ngau()); return tam + new Diem3(n.X * rx, n.Y * ry, n.Z * rz); }).ToList();
            var k2 = new KhoiSk { Ten = ten, VatLieu = vatLieu, Tron = true };
            foreach (var m in tg) k2.Mat.Add(new MatSk { Vong = m.Select(i => p[i]).ToList() });
            return k2;
        }

        public static KhoiSk Ong(string ten, string vatLieu, Diem3 a, Diem3 b, double d, int canh = 12)
        {
            var t = (b - a).DonVi; var u = DungMoHinh3D.LenVuongGoc(t); var n = u.Cheo(t).DonVi;
            return Keo(ten, vatLieu, Enumerable.Range(0, canh).Select(i => { double g = 2 * Math.PI * i / canh; return a + n * (d / 2 * Math.Cos(g)) + u * (d / 2 * Math.Sin(g)); }), b - a, null, true);
        }

        private static List<Diem3> BoTrung(IEnumerable<Diem3> d)
        {
            var kq = new List<Diem3>();
            foreach (var p in d) if (kq.Count == 0 || (p - kq[kq.Count - 1]).DoDai > 0.05) kq.Add(p);
            while (kq.Count > 1 && (kq[0] - kq[kq.Count - 1]).DoDai <= 0.05) kq.RemoveAt(kq.Count - 1);
            // Bỏ đỉnh thẳng hàng: SketchUp không cần và tách tam giác dễ sinh mảnh suy biến.
            for (int i = 0; i < kq.Count && kq.Count > 3;)
            {
                var a = kq[(i + kq.Count - 1) % kq.Count]; var b = kq[i]; var c = kq[(i + 1) % kq.Count];
                if ((b - a).DonVi.Cheo((c - b).DonVi).DoDai < 1e-7) kq.RemoveAt(i); else i++;
            }
            return kq;
        }

        /// <summary>Chia mặt phẳng có lỗ thành các hình thang lồi (cho định dạng không ghi được lỗ), giữ chiều pháp tuyến.</summary>
        public static List<List<Diem3>> ChiaLoi(MatSk m)
        {
            var n = m.PhapTuyen;
            if (m.Lo.Count == 0 && LaLoi(m.Vong, n)) return new() { m.Vong };
            // Hệ phẳng (u, v) với u × v = n; quét theo u, mỗi dải ghép cặp các cạnh theo quy tắc chẵn lẻ. Mặt đứng thì u nằm ngang để đường chia thẳng đứng.
            var g = m.Vong[0];
            var ngang = Diem3.TrucZ.Cheo(n);
            var u = (ngang.DoDai > 0.1 ? ngang : m.Vong[1] - g).DonVi; var v = n.Cheo(u).DonVi;
            var canh = new List<(double U0, double V0, double U1, double V1)>();
            var moc = new List<double>();
            foreach (var vong in new[] { m.Vong }.Concat(m.Lo))
                for (int i = 0; i < vong.Count; i++)
                {
                    var a = vong[i] - g; var b = vong[(i + 1) % vong.Count] - g;
                    double u0 = a.Nhan(u), v0 = a.Nhan(v), u1 = b.Nhan(u), v1 = b.Nhan(v);
                    moc.Add(u0);
                    if (Math.Abs(u1 - u0) < 1e-6) continue;
                    canh.Add(u0 < u1 ? (u0, v0, u1, v1) : (u1, v1, u0, v0));
                }
            moc.Sort();
            var kq = new List<List<Diem3>>();
            Diem3 P(double a, double b) => g + u * a + v * b;
            // Hai dải kề nhau phải có chung đỉnh trên đường chia (không để đỉnh của dải này nằm giữa cạnh dải kia), nếu không phần mềm đọc tệp
            // không gộp lại được thành một mặt.
            var dai = new List<(double A, double B, double[] P)>();
            var dinh = new Dictionary<double, SortedSet<double>>();
            void Dinh(double t, double y) { if (!dinh.TryGetValue(t, out var d)) dinh[t] = d = new SortedSet<double>(); if (!d.Any(q => Math.Abs(q - y) < 0.01)) d.Add(y); }
            double truoc = moc[0];
            foreach (double b in moc.Skip(1))
            {
                double a = truoc;
                if (b - a < 0.01) continue;
                truoc = b;
                double V((double U0, double V0, double U1, double V1) c, double t) => c.V0 + (c.V1 - c.V0) * (t - c.U0) / (c.U1 - c.U0);
                double giua = (a + b) / 2;
                var cat = canh.Where(c => c.U0 < giua && c.U1 > giua).OrderBy(c => V(c, giua)).ToList();
                for (int k = 0; k + 1 < cat.Count; k += 2)
                {
                    var p = new[] { V(cat[k], a), V(cat[k], b), V(cat[k + 1], b), V(cat[k + 1], a) };
                    dai.Add((a, b, p));
                    Dinh(a, p[0]); Dinh(b, p[1]); Dinh(b, p[2]); Dinh(a, p[3]);
                }
            }
            foreach (var (a, b, p) in dai)
            {
                var h = BoTrung(new[] { P(a, p[0]), P(b, p[1]), P(b, p[2]), P(a, p[3]) });
                if (h.Count < 3) continue;
                var day = new List<Diem3> { P(a, p[0]), P(b, p[1]) };
                day.AddRange(dinh[b].Where(y => y > p[1] + 0.01 && y < p[2] - 0.01).Select(y => P(b, y)));
                if (p[2] - p[1] > 0.01) day.Add(P(b, p[2]));
                if (p[3] - p[0] > 0.01) day.Add(P(a, p[3]));
                day.AddRange(dinh[a].Where(y => y > p[0] + 0.01 && y < p[3] - 0.01).Reverse().Select(y => P(a, y)));
                kq.Add(day);
            }
            return kq;
        }

        private static bool LaLoi(List<Diem3> v, Diem3 n)
        {
            for (int i = 0; i < v.Count; i++)
            {
                var a = v[i]; var b = v[(i + 1) % v.Count]; var c = v[(i + 2) % v.Count];
                if ((b - a).DonVi.Cheo((c - b).DonVi).Nhan(n) < -1e-7) return false;
            }
            return true;
        }
    }
}
