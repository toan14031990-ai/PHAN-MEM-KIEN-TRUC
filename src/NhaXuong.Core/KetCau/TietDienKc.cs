using System;
using System.Globalization;

namespace NhaXuong.Core.KetCau
{
    public enum VatLieuKc { Thep, Btct }

    /// <summary>Dạng tiết diện. I: chữ I tổ hợp hàn (h, b, tw, tf); ChuNhat: BTCT b × h; C, Z: thép cán nguội (h, b, mép gấp c = Tf, dày t = Tw);
    /// Tron: thép tròn đặc đường kính H; Ong: ống tròn (đường kính H, dày Tw); L: thép góc đều cạnh (B = H, dày Tw); Ray: ray cầu trục (chỉ để vẽ, thống kê).</summary>
    public enum DangTietDien { I, ChuNhat, C, Z, Tron, Ong, L, Ray }

    /// <summary>Tiết diện kết cấu SƠ BỘ (người dùng nhập hoặc theo quy tắc kinh nghiệm); mốc tính toán sẽ thay.
    /// Đơn vị: mm, mm², mm⁴, mm³; E theo MPa (N/mm²); khối lượng kg/m. Trục mạnh x (uốn trong mặt phẳng khung với cột/kèo).</summary>
    public sealed class TietDienKc
    {
        public string Ten { get; set; } = "";
        public DangTietDien Dang { get; set; }
        public VatLieuKc VatLieu { get; set; } = VatLieuKc.Thep;
        public double H { get; set; }
        public double B { get; set; }
        public double Tw { get; set; }
        public double Tf { get; set; }
        /// <summary>Bán kính góc lượn bụng – cánh của thép hình cán nóng, mm; 0 với tiết diện tổ hợp hàn.</summary>
        public double BanKinhLuon { get; set; }
        public bool CanNong => Dang == DangTietDien.I && BanKinhLuon > 0;
        /// <summary>Môđun đàn hồi, MPa: thép 2,1·10⁵ (TCVN 5575); BTCT theo cấp bê tông (TCVN 5574), mặc định B20 = 27 500.</summary>
        public double E { get; set; } = 210000;
        public double A { get; set; }
        public double Ix { get; set; }
        public double Iy { get; set; }
        public double Wx => H > 0 ? Ix / (H / 2) : 0;
        /// <summary>Khối lượng riêng: thép 7850 kg/m³, BTCT 2500 kg/m³.</summary>
        public double KgM => A * 1e-6 * (VatLieu == VatLieuKc.Thep ? 7850 : 2500);
        public string NguonGoc { get; set; } = "";

        private static string S(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);

        public static TietDienKc ChuI(double h, double b, double tw, double tf, string? ten = null)
        {
            double hw = h - 2 * tf;
            var t = new TietDienKc { Dang = DangTietDien.I, H = h, B = b, Tw = tw, Tf = tf, Ten = ten ?? $"I{S(h)}x{S(b)}x{S(tw)}x{S(tf)}" };
            t.A = 2 * b * tf + hw * tw;
            t.Ix = b * h * h * h / 12 - (b - tw) * hw * hw * hw / 12;
            t.Iy = 2 * tf * b * b * b / 12 + hw * tw * tw * tw / 12;
            return t;
        }

        /// <summary>Thép hình H cán nóng: như chữ I, cộng bốn góc lượn bán kính r.</summary>
        public static TietDienKc HCanNong(double h, double b, double tw, double tf, double r)
        {
            var t = ChuI(h, b, tw, tf, $"H{S(h)}x{S(b)}x{S(tw)}x{S(tf)}");
            // Bốn góc lượn: diện tích (4 − π)r², trọng tâm cách mép cánh / mặt bụng 0,2234r.
            double a = (4 - Math.PI) * r * r, z = h / 2 - tf - 0.2234 * r, y = tw / 2 + 0.2234 * r;
            t.BanKinhLuon = r; t.A += a; t.Ix += a * z * z; t.Iy += a * y * y;
            t.NguonGoc = "thép hình cán nóng";
            return t;
        }

        public static TietDienKc ChuNhat(double b, double h, double eMpa = 27500, string? ten = null) => new()
        {
            Dang = DangTietDien.ChuNhat, VatLieu = VatLieuKc.Btct, B = b, H = h, E = eMpa, Ten = ten ?? $"{S(b)}x{S(h)}",
            A = b * h, Ix = b * h * h * h / 12, Iy = h * b * b * b / 12,
        };

        /// <summary>Thép chữ C hoặc Z cán nguội: h × b × c × t (tính gần đúng theo đường trung bình).</summary>
        public static TietDienKc ThepHinhMong(DangTietDien dang, double h, double b, double c, double t)
        {
            var td = new TietDienKc { Dang = dang, H = h, B = b, Tf = c, Tw = t, Ten = $"{(dang == DangTietDien.Z ? "Z" : "C")}{S(h)}x{S(b)}x{S(c)}x{S(t).Replace('.', ',')}" };
            double hm = h - t, bm = b - t, cm = c - t / 2;
            td.A = t * (hm + 2 * bm + 2 * cm);
            td.Ix = t * hm * hm * hm / 12 + 2 * bm * t * (hm / 2) * (hm / 2) + 2 * (t * cm * cm * cm / 12 + cm * t * Math.Pow(hm / 2 - cm / 2, 2));
            td.Iy = 2 * t * bm * bm * bm / 12;
            return td;
        }

        public static TietDienKc Tron(double d) => new()
        {
            Dang = DangTietDien.Tron, H = d, B = d, Ten = $"Φ{S(d)}", A = Math.PI * d * d / 4, Ix = Math.PI * Math.Pow(d, 4) / 64, Iy = Math.PI * Math.Pow(d, 4) / 64,
        };

        public static TietDienKc Ong(double d, double t)
        {
            double di = d - 2 * t;
            double I = Math.PI * (Math.Pow(d, 4) - Math.Pow(di, 4)) / 64;
            return new TietDienKc { Dang = DangTietDien.Ong, H = d, B = d, Tw = t, Ten = $"Ống D{S(d)}x{S(t).Replace('.', ',')}", A = Math.PI * (d * d - di * di) / 4, Ix = I, Iy = I };
        }

        public static TietDienKc ThepGoc(double b, double t, int soThanh = 1)
        {
            double a1 = (2 * b - t) * t;
            var td = new TietDienKc { Dang = DangTietDien.L, H = b, B = b, Tw = t, Ten = (soThanh > 1 ? soThanh.ToString() : "") + $"L{S(b)}x{S(t)}" };
            td.A = a1 * soThanh;
            double yc = (b * t * t / 2 + (b - t) * t * (t + (b - t) / 2)) / a1;
            double ix = t * b * b * b / 3 + (b - t) * t * t * t / 3 - a1 * yc * yc;
            td.Ix = ix * soThanh; td.Iy = ix * soThanh;
            return td;
        }

        public static TietDienKc RayCauTruc(string ten, double h, double b, double kgM) => new()
        {
            Dang = DangTietDien.Ray, H = h, B = b, Ten = ten, A = kgM / 7850 * 1e6,
        };

        /// <summary>Tiết diện vát (nội suy tuyến tính chiều cao bụng) tại vị trí t ∈ [0, 1] giữa hai tiết diện chữ I cùng bản cánh.</summary>
        public static TietDienKc NoiSuyI(TietDienKc a, TietDienKc b, double t) =>
            ChuI(a.H + (b.H - a.H) * t, a.B + (b.B - a.B) * t, a.Tw, a.Tf);

        public override string ToString() => Ten;
    }
}
