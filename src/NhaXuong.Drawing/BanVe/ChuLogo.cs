using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Logo và số điện thoại nổi trên mặt tiền: logo NT (cùng hình với khung tên, <see cref="LogoNt"/>) hoặc tên người dùng ghi, kèm dòng số điện thoại.
    /// Hình là các mảnh đặc, gốc góc dưới trái, cả cụm cao 1, x sang phải khi nhìn từ ngoài. Dùng chung cho mặt đứng CAD, SketchUp, khối lượng.</summary>
    public sealed class ChuLogo
    {
        /// <summary>Ghi dấu này để bỏ tên hoặc số điện thoại.</summary>
        public const string Bo = "-";

        public sealed record Manh(List<(double X, double Y)> Vien, List<List<(double X, double Y)>> Lo);

        public List<Manh> CacManh { get; } = new();
        /// <summary>Bề rộng / chiều cao.</summary>
        public double TyLe { get; private set; }
        /// <summary>Nội dung để ghi diễn giải khối lượng, mô tả component.</summary>
        public string NoiDung { get; private set; } = "";
        /// <summary>Độ rõ của cụm cao 1: chiều cao logo cộng hai lần chiều cao số.</summary>
        private double _ro;

        /// <summary>Các cách xếp: số dưới logo, số bên phải logo. Rỗng = người dùng bỏ cả hai.</summary>
        public static List<ChuLogo> CachXep(KienTruc? kt)
        {
            string ten = kt?.ChuMatTien?.Trim() ?? "", so = kt?.SdtMatTien?.Trim() ?? "";
            bool nt = ten.Length == 0;
            // Tên công ty khác thì không tự ghi số mặc định.
            if (so.Length == 0) so = nt ? TenPhanMem.DienThoai : Bo;
            var logo = ten == Bo ? null : nt ? NtRieng() : Chu(ten);
            var sdt = so == Bo ? null : Chu("SĐT: " + so);
            if (logo?.CacManh.Count == 0) logo = null;
            string noiDung = string.Join(", ", new[] { logo == null ? "" : nt ? "logo NT" : "chữ " + ten, sdt == null ? "" : "SĐT: " + so }.Where(s => s.Length > 0));
            if (logo == null && sdt == null) return new();
            if (logo == null || sdt == null)
            {
                var mot = new ChuLogo { NoiDung = noiDung, _ro = logo == null ? 2 : 1 };
                mot.Them(logo ?? sdt!, 0, 0, 1); return new() { mot };
            }
            const double hs = 0.24, hl = 0.6, hn = 0.45, khe = 0.4;
            double wl = logo.TyLe * hl, ws = sdt.TyLe * hs, w = Math.Max(wl, ws);
            var dung = new ChuLogo { NoiDung = noiDung, _ro = hl + 2 * hs };
            dung.Them(logo, (w - wl) / 2, 1 - hl, hl); dung.Them(sdt, (w - ws) / 2, 0, hs);
            var ngang = new ChuLogo { NoiDung = noiDung, _ro = 1 + 2 * hn };
            ngang.Them(logo, 0, 0, 1); ngang.Them(sdt, logo.TyLe + khe, (1 - hn) / 2, hn);
            return new() { dung, ngang };
        }

        /// <summary>Cách xếp và cỡ cho chữ rõ nhất trong các chỗ đặt được. <paramref name="cho"/> trả về ô đặt của cụm cao h, rộng w, hoặc null.</summary>
        public static (MatTien.O O, ChuLogo Hinh)? Chon(IEnumerable<ChuLogo> cachXep, IEnumerable<double> cao, Func<double, double, MatTien.O?> cho)
        {
            (MatTien.O, ChuLogo)? tot = null; double ro = 0; var dsCao = cao.ToList();
            foreach (var c in cachXep)
                foreach (double h in dsCao)
                {
                    if (h * c._ro <= ro) break; // cỡ xếp từ lớn đến nhỏ
                    if (cho(h, h * c.TyLe) is { } o) { tot = (o, c); ro = h * c._ro; break; }
                }
            return tot;
        }

        private void Them(ChuLogo c, double x, double y, double h)
        {
            List<(double, double)> D(List<(double X, double Y)> p) => p.Select(q => (x + q.X * h, y + q.Y * h)).ToList();
            foreach (var m in c.CacManh) CacManh.Add(new Manh(D(m.Vien), m.Lo.Select(D).ToList()));
            TyLe = Math.Max(TyLe, x + c.TyLe * h);
        }

        private static ChuLogo NtRieng()
        {
            var c = new ChuLogo { TyLe = LogoNt.TyLe };
            foreach (var m in LogoNt.Manh) c.CacManh.Add(new Manh(m.ToList(), new()));
            return c;
        }

        /// <summary>Một dòng chữ bất kỳ, dùng cho chữ sơn trên mặt đường, biển báo.</summary>
        public static ChuLogo Dong(string s) { var c = Chu(s); c.NoiDung = s; return c; }

        /// <summary>Chữ hoa nét đậm; ký tự không có trong bảng nét thì để trống. Dấu thanh nhô lên trên chiều cao chữ nên cả dòng được co lại cho lọt chiều cao 1.</summary>
        private static ChuLogo Chu(string s)
        {
            var tam = new ChuLogo(); double x = 0;
            foreach (char k in s.Normalize(System.Text.NormalizationForm.FormC).ToUpper(new System.Globalization.CultureInfo("vi-VN")))
            {
                if (!Net.Value.TryGetValue(k.ToString(), out var n)) { x += 0.4; continue; }
                foreach (var m in n.Manh)
                {
                    var v = m.Select(r => Enumerable.Range(0, r.Length / 2).Select(i => (x + r[2 * i] / 1000.0, r[2 * i + 1] / 1000.0)).ToList()).ToList();
                    tam.CacManh.Add(new Manh(v[0], v.Skip(1).ToList()));
                }
                x += n.Rong / 1000.0;
            }
            var c = new ChuLogo(); if (tam.CacManh.Count == 0) return c;
            var d = tam.CacManh.SelectMany(m => m.Vien).ToList();
            // Nét cong chìm nhẹ dưới chân chữ và dấu phẩy không tính.
            double x0 = d.Min(p => p.X), y0 = Math.Min(-0.02, d.Min(p => p.Y)), y1 = Math.Max(1.02, d.Max(p => p.Y)), h = 1 / (y1 - y0);
            tam.TyLe = d.Max(p => p.X); c.Them(tam, -x0 * h, -y0 * h, h);
            return c;
        }

        private sealed class NetChu { public int Rong { get; set; } public int[][][] Manh { get; set; } = Array.Empty<int[][]>(); }
        private sealed class BangNet { public Dictionary<string, NetChu> Chu { get; set; } = new(); }

        private static readonly Lazy<Dictionary<string, NetChu>> Net = new(() =>
        {
            using var s = typeof(ChuLogo).Assembly.GetManifestResourceStream("NhaXuong.Drawing.CauHinh.chu_noi.json") ?? throw new InvalidOperationException("Thiếu tài nguyên chu_noi.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<BangNet>(r.ReadToEnd()).Chu;
        });
    }
}
