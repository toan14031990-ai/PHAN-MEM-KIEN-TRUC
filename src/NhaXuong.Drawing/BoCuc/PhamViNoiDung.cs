using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoCuc
{
    /// <summary>Phạm vi thực của nội dung một tờ (để thu khung nhìn về đúng kích thước, kiểm tra tràn khung khi xếp tờ).</summary>
    public static class PhamViNoiDung
    {
        /// <summary>Hộp bao toạ độ mô hình của mọi thực thể (bỏ qua khung giấy/khung tên nếu <paramref name="boKhungTen"/>). Null nếu tờ trống.</summary>
        public static Hop? HopMoHinh(ToBanVe to, bool boKhungTen = true)
        {
            Hop? kq = null;
            foreach (var t in to.ThucThe)
            {
                if (boKhungTen && t.ThuocKhungTen) continue;
                foreach (var p in CacDiem(t, to, Bien.DonVi, 0))
                    kq = kq is Hop h ? h.Gop(new Hop(p.X, p.Y, p.X, p.Y)) : new Hop(p.X, p.Y, p.X, p.Y);
            }
            return kq;
        }

        /// <summary>Có thực thể nào (không thuộc khung tên) có điểm nằm trong vùng giấy <paramref name="vung"/> (mm) hay không.</summary>
        public static bool CoNoiDungTrong(ToBanVe to, Hop vung)
        {
            var m = new Hop(to.GocGiay.X + vung.XMin * to.TyLe, to.GocGiay.Y + vung.YMin * to.TyLe, to.GocGiay.X + vung.XMax * to.TyLe, to.GocGiay.Y + vung.YMax * to.TyLe);
            foreach (var t in to.ThucThe)
            {
                if (t.ThuocKhungTen) continue;
                var ds = CacDiem(t, to, Bien.DonVi, 0).ToList();
                if (ds.Count == 0) continue;
                var h = Hop.BaoQuanh(ds);
                if (h.XMin < m.XMax && h.XMax > m.XMin && h.YMin < m.YMax && h.YMax > m.YMin) return true;
            }
            return false;
        }

        /// <summary>Hộp bao theo mm giấy (gốc góc dưới trái tờ).</summary>
        public static Hop? HopGiay(ToBanVe to, bool boKhungTen = true)
        {
            if (HopMoHinh(to, boKhungTen) is not Hop h) return null;
            return new Hop((h.XMin - to.GocGiay.X) / to.TyLe, (h.YMin - to.GocGiay.Y) / to.TyLe, (h.XMax - to.GocGiay.X) / to.TyLe, (h.YMax - to.GocGiay.Y) / to.TyLe);
        }

        /// <summary>Thu tờ về đúng phạm vi nội dung cộng lề <paramref name="le"/> mm: gốc giấy dời về góc dưới trái nội dung.</summary>
        public static void ThuGon(ToBanVe to, IEnumerable<double>? duongCatGiay = null, double le = 1.5, IEnumerable<double>? duongCatGiayY = null)
        {
            if (HopGiay(to) is not Hop h) return;
            double x0 = h.XMin - le, y0 = h.YMin - le;
            to.GocGiay = new TrungGian.Diem(to.GocGiay.X + x0 * to.TyLe, to.GocGiay.Y + y0 * to.TyLe);
            to.RongGiay = h.Rong + 2 * le;
            to.CaoGiay = h.Cao + 2 * le;
            if (to.ViTriTieuDe is TrungGian.Diem v) to.ViTriTieuDe = new TrungGian.Diem(v.X - x0, v.Y - y0);
            to.DuongCat.Clear();
            if (duongCatGiay != null)
                to.DuongCat.AddRange(duongCatGiay.Select(x => x - x0).Where(x => x > 0 && x < to.RongGiay).OrderBy(x => x));
            to.DuongCatY.Clear();
            if (duongCatGiayY != null)
                to.DuongCatY.AddRange(duongCatGiayY.Select(y => y - y0).Where(y => y > 0 && y < to.CaoGiay).OrderBy(y => y));
        }

        private readonly struct Bien
        {
            public readonly TrungGian.Diem Goc; public readonly double Xoay, Sx, Sy;
            public Bien(TrungGian.Diem goc, double xoay, double sx, double sy) { Goc = goc; Xoay = xoay; Sx = sx; Sy = sy; }
            public static Bien DonVi => new(new TrungGian.Diem(0, 0), 0, 1, 1);
            public TrungGian.Diem Ap(TrungGian.Diem p)
            {
                double r = Xoay * Math.PI / 180, c = Math.Cos(r), s = Math.Sin(r);
                double x = p.X * Sx, y = p.Y * Sy;
                return new TrungGian.Diem(Goc.X + x * c - y * s, Goc.Y + x * s + y * c);
            }
            public Bien Ghep(ChenKhoi k)
            {
                var g = Ap(k.ViTri);
                return new Bien(g, Xoay + k.Goc, Sx * k.TyLe * (k.LatX ? -1 : 1), Sy * k.TyLe * (k.LatY ? -1 : 1));
            }
        }

        private static IEnumerable<TrungGian.Diem> CacDiem(ThucThe t, ToBanVe to, Bien b, int sau)
        {
            switch (t)
            {
                case DuongThang d: yield return b.Ap(d.Dau); yield return b.Ap(d.Cuoi); break;
                case DaTuyen p: foreach (var q in p.Dinh) yield return b.Ap(q); break;
                case ToMau h: foreach (var q in h.Bien) yield return b.Ap(q); break;
                case DuongTron c:
                    foreach (var q in Vong(c.Tam, c.BanKinh)) yield return b.Ap(q);
                    break;
                case CungTron a:
                {
                    // Chỉ phần cung có vẽ, không lấy cả vòng tròn (cánh cửa quét 90° sát mép tờ).
                    double quet = ((a.GocCuoi - a.GocDau) % 360 + 360) % 360;
                    if (quet < 1e-9) quet = 360;
                    var goc = new List<double> { a.GocDau, a.GocDau + quet };
                    for (double g = Math.Ceiling(a.GocDau / 15) * 15; g < a.GocDau + quet; g += 15) goc.Add(g);
                    foreach (double g in goc)
                        yield return b.Ap(new TrungGian.Diem(a.Tam.X + a.BanKinh * Math.Cos(g * Math.PI / 180), a.Tam.Y + a.BanKinh * Math.Sin(g * Math.PI / 180)));
                    break;
                }
                case Chu c when !string.IsNullOrEmpty(c.NoiDung):
                {
                    var h = DoDacChu.HopBao(c);
                    yield return b.Ap(new TrungGian.Diem(h.XMin, h.YMin)); yield return b.Ap(new TrungGian.Diem(h.XMax, h.YMax));
                    yield return b.Ap(new TrungGian.Diem(h.XMin, h.YMax)); yield return b.Ap(new TrungGian.Diem(h.XMax, h.YMin));
                    break;
                }
                case KichThuocThang k:
                {
                    yield return b.Ap(k.Diem1); yield return b.Ap(k.Diem2);
                    var p = k.DiemDuongKichThuoc;
                    yield return b.Ap(k.Goc == 0 ? new TrungGian.Diem(k.Diem1.X, p.Y) : new TrungGian.Diem(p.X, k.Diem1.Y));
                    yield return b.Ap(k.Goc == 0 ? new TrungGian.Diem(k.Diem2.X, p.Y) : new TrungGian.Diem(p.X, k.Diem2.Y));
                    if (k.ViTriChu is TrungGian.Diem v)
                    {
                        var h = DoDacChu.HopChuKichThuoc(k, 2.5 * to.TyLe);
                        yield return b.Ap(new TrungGian.Diem(h.XMin, h.YMin)); yield return b.Ap(new TrungGian.Diem(h.XMax, h.YMax));
                    }
                    break;
                }
                case ChenKhoi ck:
                    if (sau < 6 && to.Khoi.TryGetValue(ck.TenKhoi, out var kv) && kv.ThucThe.Count > 0)
                    {
                        var bk = b.Ghep(ck);
                        foreach (var e in kv.ThucThe) foreach (var q in CacDiem(e, to, bk, sau + 1)) yield return q;
                    }
                    else yield return b.Ap(ck.ViTri);
                    break;
            }
        }

        private static IEnumerable<TrungGian.Diem> Vong(TrungGian.Diem tam, double r)
        {
            yield return new TrungGian.Diem(tam.X - r, tam.Y - r);
            yield return new TrungGian.Diem(tam.X + r, tam.Y + r);
            yield return new TrungGian.Diem(tam.X - r, tam.Y + r);
            yield return new TrungGian.Diem(tam.X + r, tam.Y - r);
        }
    }
}
