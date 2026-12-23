using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Thiết bị vệ sinh trên mặt bằng, hình vẽ lấy theo block mẫu A01 (xí bệt có két, tiểu nam treo, lavabo âm bàn đá, chậu giặt, cửa buồng compact).</summary>
    public sealed partial class MatBangKienTruc
    {
        private IEnumerable<Hop> HopThietBiVs() => HinhThietBiVs.CacHop(KT, Tang);
        private void VeThietBiVeSinh() => HinhThietBiVs.Ve(_to, KT, Tang, p => TrongVung(p, 500));
    }

    /// <summary>Vẽ thiết bị vệ sinh (toạ độ mô hình) – dùng chung cho mặt bằng và tờ chi tiết WC.</summary>
    public static class HinhThietBiVs
    {
        public const string LopTb = "KT-THIETBI-VS";
        private static Diem D(Diem2 p) => new(p.X, p.Y);

        // Đường bao (x, y, bulge) trong hệ cục bộ: gốc giữa mép sau áp tường, x dọc tường, y âm về phía trước.
        private static readonly double[] XiBao =
        {
            0,0,0, 175,0,-0.465, 183,-25,-0.136, 186,-32,0, 217,-368,-0.373, 228,-394,0, 226,-402,0, 230,-408,0, 230,-454,-0.036,
            221,-469,-0.049, 121,-586,0.187, 113,-604,0.027, 110,-791,0, -110,-791,0.027, -113,-604,0.187, -121,-586,-0.049,
            -221,-469,-0.036, -230,-454,0, -230,-408,0, -226,-402,0, -228,-394,-0.373, -217,-368,0, -186,-32,-0.136, -183,-25,-0.465, -175,0,0
        };
        private static readonly double[] XiMatBon =
        {
            0,-281,0, 147,-281,-0.554, 192,-342,0, 121,-679,0, 87,-707,0, -87,-707,0, -121,-679,0, -192,-342,-0.554, -147,-281,0
        };
        private static readonly double[] XiLongBon =
        {
            0,-265,0, 135,-265,0.488, 199,-329,0, 125,-680,0.353, 87,-711,0, -87,-711,0.353, -125,-680,0, -199,-329,0.488, -135,-265,0
        };
        private static readonly double[] TieuBao =
        {
            0,0,0, 218,0,0.414, 230,-12,0, 230,-217,0.414, 218,-229,0, 197,-229,0, 179,-162,0, 29,-289,0.178, 0,-300,0.178, -29,-289,0,
            -178,-159,0, -197,-229,0, -218,-229,0.414, -230,-217,0, -230,-12,0.414, -218,0,0
        };
        private static readonly double[] TieuLong =
        {
            161,-117,0, 21,-239,-0.170, 0,-248,-0.170, -21,-239,0, -161,-117,0
        };

        /// <summary>Hộp bao thiết bị vệ sinh, vách compact của tầng (để chữ, đường kích thước tránh).</summary>
        public static IEnumerable<Hop> CacHop(MoHinhKienTruc KT, int Tang) => KT.VachVs.Where(v => v.Tang == Tang)
            .Select(v => new Hop(Math.Min(v.Dau.X, v.Cuoi.X) - 20, Math.Min(v.Dau.Y, v.Cuoi.Y) - 20, Math.Max(v.Dau.X, v.Cuoi.X) + 20, Math.Max(v.Dau.Y, v.Cuoi.Y) + 20))
            .Concat(KT.ThietBiVs.Where(t => t.Tang == Tang && t.Loai != LoaiThietBiVs.PheuThu).Select(t =>
        {
            var h = t.Huong.DonVi; var u = h.Xoay90;
            double nua = t.Loai == LoaiThietBiVs.Lavabo ? Math.Max(t.Dai, 500) / 2 : 230;
            double sau = t.Loai switch { LoaiThietBiVs.XiBet => 791, LoaiThietBiVs.TieuNam => 300, _ => 530 };
            var g = new[] { t.Goc + u * nua, t.Goc - u * nua, t.Goc + u * nua + h * sau, t.Goc - u * nua + h * sau };
            return new Hop(g.Min(p => p.X), g.Min(p => p.Y), g.Max(p => p.X), g.Max(p => p.Y));
        }));

        public static void Ve(ToBanVe _to, MoHinhKienTruc KT, int Tang, Func<Diem2, bool> TrongVung)
        {
            foreach (var v in KT.VachVs.Where(v => v.Tang == Tang && TrongVung(v.Dau)))
            {
                var u = (v.Cuoi - v.Dau).DonVi; var nn = u.Xoay90 * 6;
                _to.Them(new DaTuyen(LopTb, new[] { v.Dau + nn, v.Cuoi + nn, v.Cuoi - nn, v.Dau - nn }.Select(D), true));
            }
            foreach (var c in KT.CuaBuong.Where(c => c.Tang == Tang && TrongVung(c.BanLe)))
            {
                Chen($"CUABUONG_{c.Rong:0}", c.BanLe, c.Doc, c.MoVao.Nhan(c.Doc.Xoay90) < 0, k =>
                {
                    k.Add(new DaTuyen(LopTb, new[] { new Diem(0, 0), new Diem(0, c.Rong), new Diem(20, c.Rong), new Diem(20, 0) }, true));
                    k.Add(new DaTuyen(LopTb, Enumerable.Range(0, 13).Select(i => { double a = i * Math.PI / 24; return new Diem(Math.Cos(a) * c.Rong, Math.Sin(a) * c.Rong); }), false));
                });
            }
            foreach (var tb in KT.ThietBiVs.Where(t => t.Tang == Tang && TrongVung(t.Goc)))
            {
                double daiBan = tb.Dai > 0 ? tb.Dai : 950;
                Chen(tb.Loai switch
                {
                    LoaiThietBiVs.XiBet => "XIBET", LoaiThietBiVs.TieuNam => "TIEUNAM", LoaiThietBiVs.ChauGiat => "CHAUGIAT", LoaiThietBiVs.PheuThu => "PHEUTHU",
                    _ => $"LAVABO_{daiBan:0}",
                }, tb.Goc, tb.Huong.DonVi.Xoay90, false, k => VeMot(k, tb.Loai, daiBan));
            }

            // Mỗi loại thiết bị một block, gốc chèn ở giữa mép sau áp tường, trục X dọc tường: trong CAD đếm được và thay được bằng block khác cùng tên.
            void Chen(string ten, Diem2 p, Diem2 doc, bool lat, Action<List<ThucThe>> ve)
            {
                ten = TienToKhoi + ten;
                if (!_to.Khoi.ContainsKey(ten)) { var k = new KhoiVe { Ten = ten }; ve(k.ThucThe); _to.Khoi[ten] = k; }
                _to.Them(new ChenKhoi { Lop = LopTb, TenKhoi = ten, ViTri = D(p), Goc = Math.Atan2(doc.Y, doc.X) * 180 / Math.PI, LatY = lat });
            }
        }

        /// <summary>Đầu tên các block thiết bị vệ sinh: NX_VS_XIBET, NX_VS_TIEUNAM, NX_VS_LAVABO_750…</summary>
        public const string TienToKhoi = "NX_VS_";

        /// <summary>Nét của một thiết bị theo toạ độ cục bộ của block.</summary>
        private static void VeMot(List<ThucThe> k, LoaiThietBiVs loai, double l)
        {
            void Pl(double[] d, bool kin) => k.Add(new DaTuyen(LopTb, TrienKhai(d, kin).Select(D), kin));
            void Ln(double xa, double ya, double xb, double yb) => k.Add(new DuongThang(LopTb, new Diem(xa, ya), new Diem(xb, yb)));
            void Tr(double x, double y, double r) => k.Add(new DuongTron(LopTb, new Diem(x, y), r));
            switch (loai)
            {
                case LoaiThietBiVs.XiBet:
                    Pl(XiBao, true);
                    Ln(-221, -204, 221, -204);
                    Ln(-183, -25, 183, -25);
                    Pl(XiMatBon, true);
                    Pl(XiLongBon, true);
                    Ln(-180, -383, 180, -383);
                    foreach (var x in new[] { -121.5, 121.5 }) Pl(new[] { x - 13.5, -244, 0, x + 13.5, -244, 0, x + 13.5, -275, 0, x - 13.5, -275, 0 }, true);
                    break;
                case LoaiThietBiVs.TieuNam:
                    Pl(TieuBao, true);
                    Pl(TieuLong, false);
                    Ln(-155, -114, 155, -114);
                    Tr(0, -66, 23); Tr(0, -142, 12);
                    break;
                case LoaiThietBiVs.Lavabo:
                {
                    Pl(new[] { -l / 2, 0, 0, l / 2, 0, 0, l / 2, -500, 0, -l / 2, -500, 0 }, true);
                    Tr(0, -260, 220.6); Tr(0, -260, 201.4); Tr(0, -260, 20.6);
                    Ln(-9.5, -39, -9.5, -60); Ln(9.5, -39, 9.5, -60);
                    Tr(0, -39, 9.5); Tr(-51, -39, 12.7); Tr(51, -39, 12.7);
                    break;
                }
                case LoaiThietBiVs.ChauGiat:
                    Pl(new double[] { -221, 0, 0, 221, 0, 0, 221, -530, 0, -221, -530, 0 }, true);
                    Pl(new double[] { -180, -60, 0, 180, -60, 0, 180, -490, 0, -180, -490, 0 }, true);
                    Tr(0, -300, 25); Tr(0, -30, 10);
                    break;
                case LoaiThietBiVs.PheuThu:
                    Pl(new double[] { -50, -50, 0, 50, -50, 0, 50, 50, 0, -50, 50, 0 }, true);
                    Ln(-50, -50, 50, 50); Ln(-50, 50, 50, -50);
                    break;
            }
        }

        /// <summary>Chuỗi (x, y, bulge) → các điểm, cung tròn chia 8 đoạn.</summary>
        private static List<Diem2> TrienKhai(double[] d, bool kin)
        {
            var kq = new List<Diem2>();
            int n = d.Length / 3;
            for (int i = 0; i < n; i++)
            {
                var p1 = new Diem2(d[3 * i], d[3 * i + 1]); double b = d[3 * i + 2];
                kq.Add(p1);
                if (Math.Abs(b) < 1e-9 || (!kin && i == n - 1)) continue;
                var p2 = new Diem2(d[3 * ((i + 1) % n)], d[3 * ((i + 1) % n) + 1]);
                var c = p2 - p1;
                var tam = (p1 + p2) * 0.5 + c.Xoay90 * ((1 - b * b) / (4 * b));
                double a0 = Math.Atan2(p1.Y - tam.Y, p1.X - tam.X), quet = 4 * Math.Atan(b), r = (p1 - tam).DoDai;
                for (int k = 1; k < 8; k++) { double a = a0 + quet * k / 8; kq.Add(tam + new Diem2(Math.Cos(a), Math.Sin(a)) * r); }
            }
            return kq;
        }
    }
}
