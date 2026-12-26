using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Đưa các vùng khoanh vào bộ hồ sơ: mỗi vùng một tờ chi tiết, trên hình được khoanh có đường khoanh và số chi tiết, số tờ.</summary>
    public static class BoTrich
    {
        private static string Ma(int so) => "TRICH-" + so;

        /// <param name="soDau">Số của chi tiết đầu tiên.</param>
        public static void Them(XepHoSo xep, NguonTrich g, IReadOnlyList<VungTrich> vung, Action<string> canhBao, int soDau = 1)
        {
            for (int i = 0; i < vung.Count; i++)
            {
                // Bộ hồ sơ được xếp lại vài lần cho đến khi số tờ ổn định: nét của chi tiết chỉ dựng một lần.
                int so = soDau + i; ToChiTiet t;
                try { t = new ToChiTiet(g, vung[i], so); } catch (InvalidOperationException ex) { canhBao($"Chi tiết {so}: {ex.Message}"); continue; }
                xep.HinhThem.Add(new HinhThemHoSo(Ma(so), t.Tao));
            }
            var truoc = xep.KhiDaDanhSo;
            xep.KhiDaDanhSo = bo =>
            {
                truoc?.Invoke(bo);
                for (int i = 0; i < vung.Count; i++)
                    if (bo.To.FirstOrDefault(t => t.MaHinh.Contains(Ma(soDau + i))) is { } to && TimHinh(bo, vung[i]) is { } h) KyHieu(h.To, TrenTo(vung[i], h.Hinh.TyLe, h.Hinh.Doi), soDau + i, to.KyHieu, g.Chuan);
            };
        }

        /// <summary>Hình được khoanh trong bộ: đúng tên bản vẽ, không có thì hình cùng loại, cùng tầng, cùng hướng nhìn.</summary>
        private static (ToBanVe To, HinhTrenTo Hinh)? TimHinh(BoHoSo bo, VungTrich v)
        {
            var ds = bo.To.SelectMany(t => t.KhungNhin).Select(k => k.Nguon).Distinct().SelectMany(t => SoTrich.CacHinh(t).Select(h => (To: t, Hinh: h))).ToList();
            foreach (var d in ds) if (d.Hinh.Ten == v.TenHinh) return d;
            foreach (var d in ds) if (LaHinh(d.To, d.Hinh, v)) return d;
            return null;
        }

        /// <summary>Hình này có phải hình đã được khoanh: cùng tên, hoặc cùng loại, cùng tầng, cùng hướng nhìn và chứa chỗ khoanh. Mặt cắt thì phải cùng tên, vì hai mặt cắt cùng hướng là hai chỗ khác nhau.</summary>
        private static bool LaHinh(ToBanVe to, HinhTrenTo t, VungTrich v)
        {
            if (t.Ten == v.TenHinh) return true;
            var h = t.Hinh;
            if (h.Loai != v.Hinh.Loai || h.Loai == LoaiHinhVe.MatCat || h.Tang != v.Hinh.Tang || (h.HuongNhin - v.Hinh.HuongNhin).DoDai > 0.01) return false;
            var kieu = VungKhongGian.KieuCua(v.TenHinh); if (h.Loai == LoaiHinhVe.MatBang && (kieu == KieuBang.DinhVi ? KieuBang.Tuong : kieu) != VungKhongGian.KieuCua(t.Ten)) return false;
            // Tầng có nhiều khu trần, nhiều khu vệ sinh, mỗi khu một hình.
            var g = t.Vung ?? new Hop(to.GocGiay.X, to.GocGiay.Y, to.GocGiay.X + to.RongGiay * to.TyLe, to.GocGiay.Y + to.CaoGiay * to.TyLe); var tam = v.Hop.Tam;
            double x = tam.X * t.TyLe + t.Doi.X, y = tam.Y * t.TyLe + t.Doi.Y;
            return x > g.XMin && x < g.XMax && y > g.YMin && y < g.YMax;
        }

        /// <summary>Đánh dấu trên một hình xem trước các chỗ đã khoanh; chưa xếp bộ nên chỉ ghi số chi tiết.</summary>
        public static void DanhDau(ToBanVe t, IReadOnlyList<VungTrich> vung, ChuanBanVe chuan)
        {
            foreach (var h in SoTrich.CacHinh(t).ToList())
                for (int i = 0; i < vung.Count; i++) if (LaHinh(t, h, vung[i])) KyHieu(t, TrenTo(vung[i], h.TyLe, h.Doi), i + 1, "", chuan);
        }

        /// <summary>Vùng khoanh đổi từ toạ độ hình ra toạ độ tờ, để vẽ ký hiệu.</summary>
        public static VungTrich TrenTo(VungTrich v, double phong, Diem doi) => v with { X0 = v.X0 * phong + doi.X, Y0 = v.Y0 * phong + doi.Y, X1 = v.X1 * phong + doi.X, Y1 = v.Y1 * phong + doi.Y };

        /// <summary>Ký hiệu trích trên hình: đường khoanh nét đậm và vòng tròn ghi số chi tiết ở trên, số tờ ở dưới; vòng tròn đặt ở phía ít đè chữ nhất.</summary>
        public static List<ThucThe> KyHieu(ToBanVe to, VungTrich v, int so, string soTo, ChuanBanVe chuan)
        {
            // Tờ đang ở "mm trình bày" hay mm giấy thật thì cỡ chữ in ra vẫn như nhau.
            double s = to.TyLe / to.HeSoGiay, co = 2.5 * s, coTo = 1.8 * s, r = Math.Max(4.5 * s, DoDacChu.ChieuRong(soTo, coTo) / 1.7); // vòng tròn vừa số tờ dài như NX03-KT-24
             var h = v.Hop; var kq = new List<ThucThe>();
            const string lop = "KT-KYHIEU"; string nhom = "trich" + so;
            void Them(ThucThe e) { e.Nhom = nhom; kq.Add(e); }
            double rv = Math.Max(h.Rong, h.Cao) / 2;
            if (v.Tron) Them(new DuongTron(lop, h.Tam, rv)); else Them(new DaTuyen(lop, DaGiac.TuHop(h), true));
            var chu = to.ThucThe.OfType<Chu>().Select(DoDacChu.HopBao).Concat(to.ThucThe.OfType<ToMau>().Where(m => m.Mau == MauToMau.Dac && m.Bien.Count > 0).Select(m => Hop.BaoQuanh(m.Bien)))
                .Concat(to.ThucThe.OfType<KichThuocThang>().Select(k => DoDacChu.HopChuKichThuoc(k, (to.CoChuKichThuoc / to.HeSoGiay ?? chuan.CoChu.KichThuoc) * to.TyLe))).ToList();
            Diem tot = default, mep = default; double diem = double.MaxValue;
            foreach (double xa in new[] { 6.0, 11, 17, 24, 32 })
                for (int i = 0; i < 16; i++)
                {
                    double g = (i * 22.5 + 45) * Math.PI / 180, cx = Math.Cos(g), cy = Math.Sin(g);
                    double tia = v.Tron ? rv : Math.Min(h.Rong / 2 / Math.Max(1e-9, Math.Abs(cx)), h.Cao / 2 / Math.Max(1e-9, Math.Abs(cy)));
                    var m = new Diem(h.Tam.X + cx * tia, h.Tam.Y + cy * tia); var t = new Diem(m.X + cx * (xa * s + r), m.Y + cy * (xa * s + r));
                    var o = new Hop(t.X - r, t.Y - r, t.X + r, t.Y + r).No(0.5 * s);
                    double d = chu.Count(c => c.Cat(o)) * 10 + chu.Count(c => c.CatDoan(m, t)) * 3 + xa * 0.1 + i * 0.01;
                    if (o.XMin < to.GocGiay.X || o.YMin < to.GocGiay.Y || o.XMax > to.GocGiay.X + to.RongGiay * to.TyLe || o.YMax > to.GocGiay.Y + to.CaoGiay * to.TyLe) d += 1000;
                    if (d < diem) { diem = d; tot = t; mep = m; }
                }
            var ra = (mep - tot) * (1 / (mep - tot).DoDai);
            Them(new DuongThang(lop, mep, tot + ra * r));
            Them(new DuongTron(lop, tot, r));
            Them(new DuongThang(lop, new Diem(tot.X - r, tot.Y), new Diem(tot.X + r, tot.Y)));
            Them(new Chu { Lop = lop, NoiDung = so.ToString(), ViTri = new Diem(tot.X, tot.Y + 0.7 * s), ChieuCao = co, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
            if (soTo != "") Them(new Chu { Lop = lop, NoiDung = soTo, ViTri = new Diem(tot.X, tot.Y - 0.7 * s), ChieuCao = coTo, CanLe = CanLe.GiuaTren });
            foreach (var e in kq) to.Them(e);
            return kq;
        }

        /// <summary>Chỉ lập các tờ chi tiết (không kèm bộ hồ sơ của nhà): dùng cho lệnh trích ngay trên bản vẽ đang mở.</summary>
        public static (BoHoSo Bo, XepHoSo Xep, List<string> CanhBao) Rieng(NguonTrich g, IReadOnlyList<VungTrich> vung, string khoGiay, string? ngay, int soDau = 1)
        {
            var ch = CauHinhHoSo.MacDinh(); ch.KhoGiay = khoGiay; ch.TienToSoTo = "CT"; ch.SoBatDau = soDau;
            var xep = new XepHoSo(g.MoHinh, g.Chuan, ch, g.ThuVien, ngay) { ChiHinhThem = true }; var cb = new List<string>();
            Them(xep, g, vung, cb.Add, soDau);
            var bo = xep.Tao(); cb.AddRange(bo.CanhBao);
            return (bo, xep, cb);
        }
    }
}
