using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Thiết bị vệ sinh trên mặt bằng, hình xí bệt, tiểu nam, lavabo lấy từ tệp CAD của người dùng; chậu giặt, phễu thu, cửa buồng compact theo mẫu A01.</summary>
    public sealed partial class MatBangKienTruc
    {
        private IEnumerable<Hop> HopThietBiVs() => HinhThietBiVs.CacHop(KT, Tang).Concat(KT.BanLeTan.Where(b => b.Tang == Tang).Select(HopBanLeTan));
        private void VeThietBiVeSinh()
        {
            HinhThietBiVs.Ve(_to, KT, Tang, p => TrongVung(p, 500));
            foreach (var b in KT.BanLeTan.Where(b => b.Tang == Tang && TrongVung(b.Goc))) VeBanLeTan(b);
        }

        private const double SauGhe = 650;

        /// <summary>Hộp bao bàn lễ tân kể cả ghế nhân viên phía sau.</summary>
        private static Hop HopBanLeTan(BanLeTanDinhVi b)
        {
            var h = b.Huong.DonVi; var u = h.Xoay90 * (b.Dai / 2);
            var g = new[] { b.Goc + u - h * SauGhe, b.Goc - u - h * SauGhe, b.Goc + u + h * BanLeTanDinhVi.Sau, b.Goc - u + h * BanLeTanDinhVi.Sau };
            return new Hop(g.Min(p => p.X), g.Min(p => p.Y), g.Max(p => p.X), g.Max(p => p.Y));
        }

        /// <summary>Bàn lễ tân: mặt bàn làm việc, dải quầy cao phía khách, ghế nhân viên; một block để thay được trong CAD.</summary>
        private void VeBanLeTan(BanLeTanDinhVi b)
        {
            string ten = $"NX_NT_BANLETAN_{b.Dai:0}";
            const double S = BanLeTanDinhVi.Sau, Q = BanLeTanDinhVi.SauQuayCao;
            if (!_to.Khoi.ContainsKey(ten))
            {
                var k = new KhoiVe { Ten = ten }; double n = b.Dai / 2;
                void Kin(params (double X, double Y)[] p) => k.ThucThe.Add(new DaTuyen(HinhThietBiVs.LopTb, p.Select(q => new Diem(q.X, q.Y)), true));
                // Trục Y của block hướng về phía khách.
                Kin((-n, 0), (n, 0), (n, S), (-n, S));
                k.ThucThe.Add(new DuongThang(HinhThietBiVs.LopTb, new Diem(-n, S - Q), new Diem(n, S - Q)));
                int soGhe = b.Dai >= 2400 ? 2 : 1;
                for (int i = 0; i < soGhe; i++)
                {
                    double x = soGhe == 1 ? 0 : (i == 0 ? -1 : 1) * b.Dai / 4;
                    Kin((x - 240, -100), (x + 240, -100), (x + 240, -540), (x - 240, -540));
                    Kin((x - 240, -560), (x + 240, -560), (x + 240, -SauGhe + 20), (x - 240, -SauGhe + 20));
                }
                _to.Khoi[ten] = k;
            }
            var h = b.Huong.DonVi;
            _to.Them(new ChenKhoi { Lop = HinhThietBiVs.LopTb, TenKhoi = ten, ViTri = D(b.Goc), Goc = Math.Atan2(h.Y, h.X) * 180 / Math.PI - 90 });
            // Tên nằm lọt trong mặt bàn làm việc.
            double co = Math.Min(Co(1.8), (S - Q) / _s - 0.8);
            var c = new Chu { Lop = "KT-PHONG", NoiDung = "BÀN LỄ TÂN", ViTri = D(b.Goc + h * ((S - Q) / 2)), ChieuCao = co * _s, CanLe = CanLe.Giua, Goc = Math.Abs(h.X) > 0.5 ? 90 : 0 };
            if (DoDacChu.ChieuRong(c.NoiDung, co) * _s < b.Dai - 100) Them(c);
        }
    }

    /// <summary>Vẽ thiết bị vệ sinh (toạ độ mô hình) – dùng chung cho mặt bằng và tờ chi tiết WC.</summary>
    public static class HinhThietBiVs
    {
        public const string LopTb = "KT-THIETBI-VS";
        private static Diem D(Diem2 p) => new(p.X, p.Y);

        // Hình lấy nguyên từ tệp thư viện của người dùng "huan luyen AI v3.dxf": "XI BET A", "Thiet bi_Tieu nam", "Thiet bi_Lavabo_3".
        // Hệ cục bộ: gốc giữa mép sau áp tường, x dọc tường, y âm về phía trước. Chậu giặt, phễu thu không có trong tệp: giữ hình theo mẫu A01.
        // Đoạn thẳng (x1, y1, x2, y2).
        private static readonly double[] XiThang =
        {
            150,0,-150,0, 150,-170,-150,-170, 150,-226,-150,-226,
            -180,-30,-180,-140, -180,-140,-180,-256, -180,-256,-180,-520.9, -160,-276,-160,-516.6, -140,-276,-140,-514.7,
            180,-30,180,-140, 180,-140,180,-256, 180,-256,180,-520.9, 160,-276,160,-520.9, 140,-276,140,-520.9
        };
        // Cung (tâm x, tâm y, bán kính, góc đầu, góc cuối).
        private static readonly double[] XiCung =
        {
            -150,-30,30,90,180, 150,-30,30,0,90, -150,-140,30,180,270, 150,-140,30,270,360, -150,-256,30,90,180, 150,-256,30,0,90,
            -110,-276,50,90,180, 110,-276,50,0,90, -90,-276,50,90,180, 90,-276,50,0,90, -110,-514.7,30,180,191.4, -130,-516.6,30,180,190.6,
            -6.6,-491.2,188.9,272,350.9, -6.6,-491.2,168.9,272,350.9, -6.6,-491.2,148.9,272,350.9,
            6.6,-491.2,188.9,189.1,268, 6.6,-491.2,168.9,190.6,268, 6.6,-491.2,148.9,191.4,268
        };
        // Đa tuyến (x, y, bulge).
        private static readonly double[] TieuBao =
        {
            28.7,-289,0, 178.5,-162.1,0, 196.8,-229,0, 217.9,-229,0.414, 230,-216.9,0, 230,-12.1,0.414, 217.9,0,0, -217.9,0,0.414, -230,-12.1,0,
            -230,-216.9,0.414, -217.9,-229,0, -196.8,-229,0, -177.6,-158.8,0, -28.7,-289,0.178, 0,-300,0.178
        };
        private static readonly double[][] TieuNet =
        {
            new[] { 161.4,-117.3,0, 21.1,-239.2,-0.17, 0,-247.6,-0.17, -21.1,-239.2,0, -161.4,-117.3,0 },
            new[] { 177.6,-158.8,0, 168.1,-127.6,0.248, 155.4,-114,0, -155.4,-114,0.248, -168.1,-127.6,0, -177.6,-158.8,0 },
            new[] { 168.1,-127.6,0, 194.8,-191.6,0, 196.8,-229,0 }, new[] { -168.1,-127.6,0, -194.8,-191.6,0, -196.8,-229,0 },
            new[] { 230,-191.6,0, 194.8,-191.6,0 }, new[] { -230,-191.6,0, -194.8,-191.6,0 },
            new[] { -31.3,-114,0, -31.3,-150.3,0.334, 0,-176,0 }, new[] { 31.3,-114,0, 31.3,-150.3,-0.334, 0,-176,0 }
        };
        // Đường tròn (x, y, bán kính): nút xả, lỗ thoát và lưới.
        private static readonly double[] TieuTron =
        {
            0,-66.4,22.6, -0.1,-142.4,12.4, 22.9,-143,5.3, 0.3,-165.2,5.3, 16.5,-127.1,5.3, -15.2,-126.8,5.3, -21.9,-142.6,5.3, 0.7,-120.4,5.3, 16.2,-158.8,5.3, -15.5,-158.5,5.3
        };

        /// <summary>Hộp bao thiết bị vệ sinh, vách compact của tầng (để chữ, đường kích thước tránh).</summary>
        public static IEnumerable<Hop> CacHop(MoHinhKienTruc KT, int Tang) => KT.VachVs.Where(v => v.Tang == Tang)
            .Select(v => new Hop(Math.Min(v.Dau.X, v.Cuoi.X) - 20, Math.Min(v.Dau.Y, v.Cuoi.Y) - 20, Math.Max(v.Dau.X, v.Cuoi.X) + 20, Math.Max(v.Dau.Y, v.Cuoi.Y) + 20))
            .Concat(KT.ThietBiVs.Where(t => t.Tang == Tang && t.Loai != LoaiThietBiVs.PheuThu).Select(t =>
        {
            var h = t.Huong.DonVi; var u = h.Xoay90;
            double nua = t.Loai == LoaiThietBiVs.Lavabo ? Math.Max(t.Dai, 660) / 2 : t.Loai == LoaiThietBiVs.XiBet ? 180 : 230;
            double sau = t.Loai switch { LoaiThietBiVs.XiBet => 680, LoaiThietBiVs.TieuNam => 300, LoaiThietBiVs.Lavabo => BoTriKienTruc.SauBanLavabo, _ => 530 };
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
                    for (int i = 0; i < XiThang.Length; i += 4) Ln(XiThang[i], XiThang[i + 1], XiThang[i + 2], XiThang[i + 3]);
                    for (int i = 0; i < XiCung.Length; i += 5) k.Add(new CungTron(LopTb, new Diem(XiCung[i], XiCung[i + 1]), XiCung[i + 2], XiCung[i + 3], XiCung[i + 4]));
                    Tr(0, -87.6, 14.7);
                    break;
                case LoaiThietBiVs.TieuNam:
                    Pl(TieuBao, true);
                    foreach (var d in TieuNet) Pl(d, false);
                    for (int i = 0; i < TieuTron.Length; i += 3) Tr(TieuTron[i], TieuTron[i + 1], TieuTron[i + 2]);
                    break;
                case LoaiThietBiVs.Lavabo:
                {
                    // Bàn đá theo bề rộng chỗ rửa; chậu bầu dục 660 × 330, vòi và hai tay vặn theo tệp.
                    Pl(new[] { -l / 2, 0, 0, l / 2, 0, 0, l / 2, -BoTriKienTruc.SauBanLavabo, 0, -l / 2, -BoTriKienTruc.SauBanLavabo, 0 }, true);
                    k.Add(new DaTuyen(LopTb, Enumerable.Range(0, 48).Select(i => { double a = i * Math.PI / 24; return new Diem(330 * Math.Cos(a), -331 + 165 * Math.Sin(a)); }), true));
                    Tr(0, -361.2, 36.7); Tr(0, -361.2, 25.5); Tr(0, -267.5, 19.2);
                    Ln(-50.7, -361.2, 50.7, -361.2); Ln(0, -411.9, 0, -310.5);
                    Ln(-22, -199, -22, -111); Ln(22, -199, 22, -111);
                    k.Add(new CungTron(LopTb, new Diem(0, -199), 22, 180, 360)); k.Add(new CungTron(LopTb, new Diem(0, -111), 22, 0, 180));
                    Ln(-132, -122, 132, -122); Ln(0, -331, 0, 0);
                    foreach (var x in new[] { -77.0, 77 }) { Tr(x, -122, 27.5); Ln(x, -166, x, -78); }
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
