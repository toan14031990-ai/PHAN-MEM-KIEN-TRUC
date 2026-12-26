using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.SketchUp;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Vùng người dùng khoanh trên một hình, toạ độ của chính hình đó (<see cref="ThongTinHinh"/>): mặt bằng là x, y công trình;
    /// mặt đứng, mặt cắt là khoảng cách theo tay phải người nhìn và cao độ.</summary>
    public sealed record VungTrich(ThongTinHinh Hinh, bool Tron, double X0, double Y0, double X1, double Y1)
    {
        /// <summary>Tên bản vẽ được khoanh: nơi đặt ký hiệu trích, và với mặt cắt thì cho biết mặt phẳng cắt nằm ở đâu.</summary>
        public string TenHinh { get; init; } = "";
        /// <summary>Tên hình chi tiết; để trống thì phần mềm đặt theo vật nằm giữa vùng khoanh.</summary>
        public string Ten { get; init; } = "";
        public Hop Hop => new(Math.Min(X0, X1), Math.Min(Y0, Y1), Math.Max(X0, X1), Math.Max(Y0, Y1));

        public static VungTrich HinhTron(ThongTinHinh h, Diem tam, double r) => new(h, true, tam.X - r, tam.Y - r, tam.X + r, tam.Y + r);
        public static VungTrich ChuNhat(ThongTinHinh h, Diem a, Diem b) => new(h, false, a.X, a.Y, b.X, b.Y);

        /// <summary>Vùng khoanh nhỏ nhất và lớn nhất, mm: nhỏ hơn thì không có gì để vẽ, lớn hơn thì không còn là chi tiết.</summary>
        public const double NhoNhat = 200, LonNhat = 15000;

        public static VungTrich Tu(TrichChiTietKhaiBao k) =>
            new(new ThongTinHinh((LoaiHinhVe)(int)k.Hinh, k.Tang, new Diem2(k.NhinX, k.NhinY)), k.Tron, k.X0, k.Y0, k.X1, k.Y1) { TenHinh = k.TenHinh, Ten = k.Ten };

        public TrichChiTietKhaiBao KhaiBao() => new()
        {
            Ten = Ten, TenHinh = TenHinh, Hinh = (HinhKhoanh)(int)Hinh.Loai, Tang = Hinh.Tang, NhinX = Hinh.HuongNhin.X, NhinY = Hinh.HuongNhin.Y, Tron = Tron,
            X0 = Math.Round(Hop.XMin), Y0 = Math.Round(Hop.YMin), X1 = Math.Round(Hop.XMax), Y1 = Math.Round(Hop.YMax),
        };

        /// <summary>Lý do không trích được, hoặc null.</summary>
        public string? Loi() => Hop.Rong < NhoNhat || Hop.Cao < NhoNhat ? $"Vùng khoanh quá nhỏ (cần từ {NhoNhat:0} mm trở lên)."
            : Hop.Rong > LonNhat || Hop.Cao > LonNhat ? $"Vùng khoanh quá lớn ({Hop.Rong / 1000:0.#} × {Hop.Cao / 1000:0.#} m); khoanh trong khoảng {LonNhat / 1000:0} m trở lại." : null;
    }

    internal enum LoaiVat { Trong, ThietBi, Thang, Cua, ChanCot, Tuong }

    /// <summary>Vùng khoanh đã đổi ra không gian: hộp ba chiều, vật chính ở giữa, hướng nhìn mặt đứng.</summary>
    internal sealed class VungKhongGian
    {
        public Hop3 Hop;
        public int Tang = 1;
        public double ZSan;
        public LoaiVat Vat;
        /// <summary>Khoanh trên mặt bằng mái: hình bằng nhìn từ trên xuống, không cắt.</summary>
        public bool LaMai;
        public string Ten = "";
        /// <summary>Tâm vật chính: mặt cắt đi qua đây.</summary>
        public Diem2 Tam;
        /// <summary>Hướng nhìn của mặt đứng (từ người xem vào vật).</summary>
        public Diem2 Nhin = new(0, 1);
        /// <summary>Toạ độ theo hướng nhìn của mặt phẳng nhìn mặt đứng.</summary>
        public double MatNhin;

        private static double T(Diem2 p, Diem2 n) => p.X * n.X + p.Y * n.Y;

        public static VungKhongGian Doi(VungTrich v, NguonTrich g)
        {
            var m = g.MoHinh; var h = v.Hop; var kq = new VungKhongGian();
            if (v.Hinh.Loai == LoaiHinhVe.MatBang)
            {
                if (v.TenHinh.IndexOf("MÁI", StringComparison.OrdinalIgnoreCase) >= 0 && v.TenHinh.IndexOf("MẶT BẰNG", StringComparison.OrdinalIgnoreCase) >= 0) return TrenMai(h, g);
                kq.Tang = Math.Max(1, v.Hinh.Tang); kq.ZSan = g.ZTang(kq.Tang);
                double tren = g.ZTang(kq.Tang + 1); double cao = tren > kq.ZSan + 100 ? tren - kq.ZSan : 5000;
                kq.ChonVat(m, h, null);
                var (z0, z1) = kq.Vat switch
                {
                    LoaiVat.Thang => (-300.0, cao + 1100),
                    LoaiVat.ChanCot => (ChanMong(m, kq.Tam) - kq.ZSan - 150, 1200),
                    LoaiVat.ThietBi => (-450, Math.Min(cao, 2400)),
                    LoaiVat.Cua => (-450, Math.Min(cao + 200, kq._caoCua + 700)),
                    _ => (-450, Math.Min(cao + 200, 3500)),
                };
                kq.Hop = new(new(h.XMin, h.YMin, kq.ZSan + z0), new(h.XMax, h.YMax, kq.ZSan + z1));
                kq.DatMatNhin(m);
                return kq;
            }
            // Khoanh trên mặt đứng, mặt cắt: dò bề mặt nhìn thấy trong vùng để biết chiều sâu.
            var n = v.Hinh.HuongNhin.DonVi; var r = new Diem2(n.Y, -n.X);
            double sau;
            var mc = v.Hinh.Loai == LoaiHinhVe.MatCat ? m.KienTruc.MatCat.FirstOrDefault(c => v.TenHinh.IndexOf("CẮT " + c.Ten, StringComparison.OrdinalIgnoreCase) >= 0) ?? m.KienTruc.MatCat.FirstOrDefault(c => c.CatNgang == Math.Abs(n.X) > 0.5) : null;
            if (mc != null) sau = mc.ToaDo * (Math.Abs(n.X) > 0.5 ? n.X : n.Y);
            else sau = DoMat(g.Canh, n, h);
            if (mc != null)
            {
                // Quanh mặt phẳng cắt chỉ có nền, sàn: người dùng khoanh vật nhìn thấy ở phía sau (cột, tường, cửa đằng xa).
                var gan = NhaXuong.Drawing.BoCuc.Hop.BaoQuanh(new[] { r * h.XMin + n * (sau - 1200), r * h.XMax + n * (sau + 1200) }.Select(p => new Diem(p.X, p.Y)));
                if (LayKhoi.Trong(g.Canh, new(new(gan.XMin, gan.YMin, h.YMin), new(gan.XMax, gan.YMax, h.YMax))).All(k => k.Nhan is "Nền" or "Sàn" or "Sân") && DoMat(g.Canh, n, h, sau) is var xa && xa > sau + 1200) { sau = xa; mc = null; }
            }
            double truoc = mc != null ? 1200 : 400, vao = mc != null ? 1200 : 900;
            var goc = new[] { r * h.XMin + n * (sau - truoc), r * h.XMax + n * (sau + vao) };
            var hb = NhaXuong.Drawing.BoCuc.Hop.BaoQuanh(goc.Select(p => new Diem(p.X, p.Y)));
            kq.Tang = 1; for (int t = 2; t < 40; t++) { double z = g.ZTang(t); if (z <= 0 || z > (h.YMin + h.YMax) / 2) break; kq.Tang = t; }
            kq.ZSan = g.ZTang(kq.Tang);
            kq.ChonVat(m, hb, n);
            if (kq.Vat == LoaiVat.Trong || Math.Abs(T(kq.Tam, r) - (h.XMin + h.XMax) / 2) > h.Rong / 2) kq.Tam = r * ((h.XMin + h.XMax) / 2) + n * sau;
            kq.Nhin = n;
            kq.Hop = new(new(hb.XMin, hb.YMin, h.YMin), new(hb.XMax, hb.YMax, h.YMax));
            kq.MatNhin = mc != null ? sau : sau - truoc;
            return kq;
        }

        /// <summary>Khoanh trên mặt bằng mái: lấy lớp mái cùng xà gồ, kèo ngay dưới; mặt đứng nhìn dọc nhà nên mặt cắt đi theo dốc mái.</summary>
        private static VungKhongGian TrenMai(Hop h, NguonTrich g)
        {
            const double cao = 1e6;
            var c = new ChieuNet(LayKhoi.Trong(g.Canh, new(new(h.XMin, h.YMin, -cao), new(h.XMax, h.YMax, cao))), HuongChieu.TuTren, cao, -cao, DaGiac.TuHop(h), null, chiDo: true);
            var z = Enumerable.Range(0, 81).Select(i => c.Sau(new Diem(h.XMin + h.Rong * (i % 9 + 1) / 10, h.YMin + h.Cao * (i / 9 + 1) / 10))).OfType<double>().ToList();
            if (z.Count == 0) throw new InvalidOperationException("Vùng khoanh không có phần nào của công trình.");
            // Mép mái nhìn lọt xuống sàn bên dưới: lấy cao độ giữa dãy điểm dò làm mặt mái.
            z.Sort(); double thap = z[z.Count / 2] - 1200;
            var l = g.MoHinh.LuoiTruc; bool docX = l.ChieuDai >= l.ChieuRong;
            return new VungKhongGian
            {
                LaMai = true, Ten = "Mái", Tam = new(h.Tam.X, h.Tam.Y), Nhin = docX ? new(0, 1) : new(1, 0), MatNhin = docX ? h.YMin : h.XMin, ZSan = thap,
                Hop = new(new(h.XMin, h.YMin, thap), new(h.XMax, h.YMax, z.Max() + 200)),
            };
        }

        private static double ChanMong(MoHinhDaDung m, Diem2 p)
        {
            var c = m.KetCau.Cot.OrderBy(k => Math.Abs(k.Cot.X - p.X) + Math.Abs(k.Cot.Y - p.Y)).First();
            return c.ZChan - 900;
        }

        private double _caoCua = 2200;
        /// <summary>Cao độ mặt cắt bằng khi vật chính là cửa sổ, ô thoáng có bậu cao hơn mặt cắt thường.</summary>
        public double? ZCat;

        /// <summary>Chọn vật chính: vật gần tâm vùng khoanh nhất trong các vật nằm trong vùng; thiết bị, thang, cửa được ưu tiên hơn cột, tường.</summary>
        private void ChonVat(MoHinhDaDung m, Hop h, Diem2? nhin)
        {
            var kt = m.KienTruc; var tam = new Diem2(h.Tam.X, h.Tam.Y); double nua = Math.Min(h.Rong, h.Cao) / 2;
            double tot = double.MaxValue; Vat = LoaiVat.Trong; Tam = tam; Ten = $"TẦNG {Tang}";
            Nhin = nhin ?? new Diem2(0, 1);
            bool Trong(Diem2 p) => p.X > h.XMin && p.X < h.XMax && p.Y > h.YMin && p.Y < h.YMax;
            void Thu(LoaiVat v, Diem2 p, Diem2 huong, double phat, string ten)
            {
                double d = (p - tam).DoDai / nua + phat;
                if (d >= tot) return;
                tot = d; Vat = v; Tam = p; Nhin = nhin ?? huong.DonVi; Ten = ten;
            }
            foreach (var t in kt.ThietBiVs.Where(t => t.Tang == Tang && t.Loai != LoaiThietBiVs.PheuThu))
            {
                var giua = t.Goc + t.Huong * 300;
                if (Trong(giua)) Thu(LoaiVat.ThietBi, giua, t.Huong * -1, t.Loai == LoaiThietBiVs.Lavabo ? 0 : 0.1, $"{ThietBi3D.Ten(t.Loai)} – {t.Phong}");
            }
            foreach (var t in kt.CauThang.Where(t => Math.Abs(t.ZChan - ZSan) < 300 || (t.ZChan < ZSan && t.ZDinh > ZSan + 300)))
            {
                var hb = t.HopBao; var p = new Diem2((hb.X0 + hb.X1) / 2, (hb.Y0 + hb.Y1) / 2);
                if (!h.Cat(new Hop(hb.X0, hb.Y0, hb.X1, hb.Y1), 300) || t.Ve.Count == 0) continue;
                var ve = t.Ve[0]; var giua = ve.Bien.Count > 0 ? new Diem2(ve.Bien.Average(q => q.X), ve.Bien.Average(q => q.Y)) : p;
                // Khoanh giữa buồng thang: mặt cắt đi dọc vế đầu, mặt đứng nhìn theo chiều đi lên.
                if (Trong(giua)) { double d0 = tot; Thu(LoaiVat.Thang, p, t.U, 0, $"Cầu thang {t.Ma}"); if (tot < d0) Tam = giua; }
            }
            foreach (var c in kt.Cua.Where(c => c.Tang == Tang))
                if (Trong(c.Tam)) { double d0 = tot; Thu(LoaiVat.Cua, c.Tam, c.Tuong is { Loai: LoaiTuong.BaoChe } ? c.PhapTuyenTrong : c.PhapTuyenTrong * (c.HuongMo == HuongMoCua.VaoTrong ? -1 : 1), 0.15, $"Cửa {c.Ma}"); if (tot < d0) { _caoCua = c.CaoDoBau + c.Cao; ZCat = c.CatTuong(kt.CaoMatPhangCat) ? null : ZSan + c.CaoDoBau + c.Cao * 0.4; } }
            if (Tang == 1)
                foreach (var c in m.KetCau.Cot.Where(c => c.ChanCot != null))
                    if (Trong(new Diem2(c.Cot.X, c.Cot.Y))) Thu(LoaiVat.ChanCot, new(c.Cot.X, c.Cot.Y), new(0, 1), 0.2, $"Chân cột {c.Cot.ViTri}");
            foreach (var w in kt.TuongTang(Tang))
            {
                var huong = (w.Cuoi - w.Dau).DonVi; double t = Math.Max(0, Math.Min(w.ChieuDai, T(tam - w.Dau, huong))); var p = w.Dau + huong * t;
                if (Trong(p)) Thu(LoaiVat.Tuong, p, w.PhapTuyenTrong * (w.Loai == LoaiTuong.BaoChe ? 1 : -1), 0.6, w.Truc == "" ? $"{w.TenLoai} tầng {Tang}" : $"{w.TenLoai} trục {w.Truc}");
            }
        }

        /// <summary>Người xem mặt đứng đứng ở mép vùng khoanh, hoặc sát tường đầu tiên chắn trước vật.</summary>
        private void DatMatNhin(MoHinhDaDung m)
        {
            var n = Nhin; var goc = new[] { new Diem2(Hop.Nho.X, Hop.Nho.Y), new Diem2(Hop.Lon.X, Hop.Nho.Y), new Diem2(Hop.Lon.X, Hop.Lon.Y), new Diem2(Hop.Nho.X, Hop.Lon.Y) };
            double mat = goc.Min(p => T(p, n)), vat = T(Tam, n);
            // Cửa buồng vệ sinh đóng thì che mất thiết bị: xem từ trong buồng.
            var chan = m.KienTruc.TuongTang(Tang).Select(w => (w.Dau, w.Cuoi, w.Day))
                .Concat(m.KienTruc.CuaBuong.Where(c => c.Tang == Tang).Select(c => (Dau: c.BanLe, Cuoi: c.BanLe + c.Doc.DonVi * c.Rong, Day: 40.0)))
                .Concat(m.KienTruc.VachVs.Where(v => v.Tang == Tang && !v.ChanTieu).Select(v => (v.Dau, v.Cuoi, Day: 40.0)));
            foreach (var w in chan)
            {
                var d = (w.Cuoi - w.Dau).DonVi;
                if (Math.Abs(T(d, n)) > 0.1) continue;
                double a = T(w.Dau - Tam, d), b = T(w.Cuoi - Tam, d);
                if (Math.Min(a, b) > 50 || Math.Max(a, b) < -50) continue;
                double t = T(w.Dau, n) + w.Day / 2;
                if (t > mat && t < vat - 50) mat = t + 5;
            }
            MatNhin = Vat == LoaiVat.Thang ? goc.Min(p => T(p, n)) : mat;
            if (Vat == LoaiVat.Thang) MatNhin = Math.Max(MatNhin, mat);
        }

        /// <summary>Độ sâu (theo hướng nhìn) của bề mặt nhìn thấy trong khung, tính từ người xem vào.</summary>
        private static double DoMat(CanhSketchUp canh, Diem2 n, Hop h, double tu = -1e6)
        {
            var r = new Diem2(n.Y, -n.X); const double xa = 1e6;
            var p = new[] { r * h.XMin - n * xa, r * h.XMax + n * xa };
            var hop = new Hop3(new(Math.Min(p[0].X, p[1].X), Math.Min(p[0].Y, p[1].Y), h.YMin), new(Math.Max(p[0].X, p[1].X), Math.Max(p[0].Y, p[1].Y), h.YMax));
            var c = new ChieuNet(LayKhoi.Trong(canh, hop).Where(k => k.Nhan is not ("Sân" or "Ram dốc, tam cấp" or "Hàng rào, nhà bảo vệ")), HuongChieu.Ngang(n), -tu, -xa, DaGiac.TuHop(h), null, chiDo: true);
            var ds = new List<double>();
            for (int i = 1; i < 10; i++) for (int j = 1; j < 10; j++) if (c.Sau(new Diem(h.XMin + h.Rong * i / 10, h.YMin + h.Cao * j / 10)) is double s) ds.Add(-s);
            if (ds.Count == 0) throw new InvalidOperationException("Vùng khoanh không có phần nào của công trình.");
            ds.Sort(); return ds[ds.Count / 4];
        }
    }
}
