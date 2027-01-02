using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.SongNgu;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.HoSo
{
    /// <summary>Song ngữ: ghi bản dịch cạnh mọi chữ tiếng Việt còn lại của bộ hồ sơ đã dàn xong (bảng, tên hình, khung tên, ghi chú có đường dẫn đã tự chừa chỗ lúc dàn).
    /// Mỗi câu thử lần lượt các chỗ sát chữ gốc, ưu tiên ngay bên dưới; không bao giờ đè chữ khác, tránh nét vẽ khi còn chỗ khác. Hết chỗ thì không ghi và báo lại.</summary>
    public static class DichBanVe
    {
        /// <summary>Chữ dịch in ra không nhỏ hơn mức này, lần cỡ chữ nhỏ nhất của tiếng Việt.</summary>
        public const double CoNhoNhat = 0.6;
        private const double Cam = 1e6, Ho = 0.25;

        public sealed class KetQua
        {
            public int SoCau { get; set; }
            /// <summary>Có bản dịch nhưng không còn chỗ ghi.</summary>
            public List<string> HetCho { get; } = new();
            /// <summary>Từ điển chưa có.</summary>
            public List<string> ChuaDich { get; } = new();
        }

        public static KetQua Them(BoHoSo bo, ChuanBanVe c, NgonNguDich n)
        {
            var kq = new KetQua();
            if (n == NgonNguDich.Khong) return kq;
            double coMin = CoNhoNhat * (c.KhoGon.TryGetValue(bo.KhoGiay, out var gon) ? Math.Min(gon.Chu, c.KhungTen.CoChuNhoNhat) : c.KhungTen.CoChuNhoNhat);
            double k0 = c.HeSoGiay; // lề của chuẩn khổ gọn tính theo mm trình bày, tờ thì đã về mm giấy thật
            var khung = new Hop(c.Le.Trai * k0, c.Le.Duoi * k0, bo.Rong - c.Le.Phai * k0, bo.Cao - c.Le.Tren * k0);
            foreach (var nhom in bo.To.SelectMany(t => t.KhungNhin.Select(k => (To: t, K: k))).GroupBy(x => x.K.Nguon))
            {
                var vat = new VatCan(); vat.Nap(nhom.Key, c, p => p);
                var vung = new List<Hop>();
                foreach (var (to, k) in nhom)
                {
                    Diem VeNguon(Diem p) => new(p.X - k.ViTri.XMin + k.CuaSo.XMin, p.Y - k.ViTri.YMin + k.CuaSo.YMin);
                    vat.Nap(to.Giay, c, VeNguon, k.ViTri);
                    var v = k.CuaSo;
                    var a = VeNguon(new Diem(khung.XMin, khung.YMin)); var b = VeNguon(new Diem(khung.XMax, khung.YMax));
                    vung.Add(new Hop(Math.Max(v.XMin, a.X), Math.Max(v.YMin, a.Y), Math.Min(v.XMax, b.X), Math.Min(v.YMax, b.Y)));
                }
                Ghi(nhom.Key, vat, vung, n, coMin, kq);
            }
            foreach (var t in bo.To)
            {
                var vat = new VatCan(); vat.Nap(t.Giay, c, p => p);
                foreach (var k in t.KhungNhin)
                    vat.Nap(k.Nguon, c, p => new Diem(p.X - k.CuaSo.XMin + k.ViTri.XMin, p.Y - k.CuaSo.YMin + k.ViTri.YMin), k.CuaSo);
                Ghi(t.Giay, vat, new List<Hop> { t.Loai == LoaiToHoSo.Bia ? new Hop(0, 0, bo.Rong, bo.Cao) : khung }, n, coMin, kq);
            }
            return kq;
        }

        private static void Ghi(ToBanVe to, VatCan vat, List<Hop> vung, NgonNguDich n, double coMin, KetQua kq)
        {
            double s = to.TyLe;
            Diem Giay(Diem p) => new((p.X - to.GocGiay.X) / s, (p.Y - to.GocGiay.Y) / s);
            var moi = new List<Chu>();
            foreach (var t in to.ThucThe)
            {
                Chu g;
                if (t is Chu c0) g = c0;
                else if (t is KichThuocThang { NoiDungChu: { } nd } k && TuDienDich.CanDich(nd))
                    g = new Chu { NoiDung = nd, ViTri = k.ViTriChu ?? (k.Diem1 + k.Diem2) * 0.5, ChieuCao = (to.CoChuKichThuoc ?? 1.8) * s, Goc = k.Goc, CanLe = CanLe.Giua, Nhom = k.Nhom };
                else continue;
                if (g.LaDich || g.TenThuocTinh != null || !TuDienDich.CanDich(g.NoiDung) || DoanNgat.Cua(g.NoiDung) is { CoDich: true }) continue;
                if (DoanNgat.Cua(g.NoiDung) is { SoDong: > 1 } doan) { if (doan.Thu == 0) kq.ChuaDich.Add(doan.Doan); continue; } // cả đoạn chưa dịch được, không dịch lẻ từng dòng
                var dich = TuDienDich.MacDinh.Dich(g.NoiDung, n);
                if (dich == null) { if (TuDienDich.MacDinh.ConThieu(g.NoiDung, n).Any()) kq.ChuaDich.Add(g.NoiDung); continue; }
                kq.SoCau++;
                var goc = Giay(g.ViTri);
                var cho = TimCho(g, goc, g.ChieuCao / s, dich.Replace("\n", " "), vat, vung, n, coMin);
                if (cho == null) { kq.HetCho.Add(g.NoiDung); continue; }
                foreach (var (p, dong, cao) in cho)
                {
                    var m = new Chu
                    {
                        Lop = ChuDich.Lop(n), KieuChu = ChuDich.KieuChu(n), LaDich = true, NoiDung = dong, Goc = g.Goc, CanLe = CanLe.TraiDuoi, ChieuCao = cao * s,
                        ViTri = to.TuGiay(p.X, p.Y), Nhom = g.Nhom, VaiTro = g.VaiTro, ThuocBang = g.ThuocBang, ThuocKhungTen = g.ThuocKhungTen,
                    };
                    moi.Add(m); vat.ThemChu(DoDacChu.HopBao(new Chu { NoiDung = dong, KieuChu = m.KieuChu, ChieuCao = cao, Goc = g.Goc, ViTri = p }));
                }
            }
            foreach (var m in moi) to.Them(m);
        }

        /// <summary>Chỗ ghi tốt nhất: từng dòng với điểm đặt (mm giấy, căn trái, chân chữ) và cỡ chữ; null khi chỗ nào cũng đè chữ.</summary>
        private static List<(Diem P, string Dong, double Cao)>? TimCho(Chu g, Diem goc, double h, string dich, VatCan vat, List<Hop> vung, NgonNguDich n, double coMin)
        {
            double r = g.Goc * Math.PI / 180, cos = Math.Cos(r), sin = Math.Sin(r);
            Diem RaNgoai(double x, double y) => new(goc.X + x * cos - y * sin, goc.Y + x * sin + y * cos);
            var o = DoDacChu.HopBao(new Chu { NoiDung = g.NoiDung, KieuChu = g.KieuChu, ChieuCao = h, CanLe = g.CanLe });
            var tam = RaNgoai(o.Tam.X, o.Tam.Y);
            var tron = vung.Where(v => tam.X > v.XMin && tam.X < v.XMax && tam.Y > v.YMin && tam.Y < v.YMax).ToList();
            if (tron.Count == 0) return null;

            var ung = new List<(double Phi, double X, double Y, List<string> Dong, double Cao, double W, double H)>();
            double t0 = ChuDich.TyLe(n);
            foreach (var (t, phiCo) in new[] { (t0, 0.0), (t0 * 0.85, 1.5), (t0 * 0.7, 3.0) })
            {
                double cao = Math.Max(h * t, Math.Min(h * t0, coMin)), daiNhat = DoDacChu.ChieuRong(dich, cao);
                var cach = new List<(List<string> D, double Phi)> { (new List<string> { dich }, 0) };
                foreach (var w in new[] { Math.Max(o.Rong, 12 * h), Math.Max(o.Rong, 7 * h), Math.Max(0.6 * o.Rong, 5 * h) })
                {
                    if (daiNhat <= w) continue;
                    var d = ChuDich.NgatDong(dich, w, cao);
                    if (d.Count <= 5 && cach.All(x => x.D.Count != d.Count)) cach.Add((d, 0.35 * (d.Count - 1)));
                }
                foreach (var (d, phiNgat) in cach)
                {
                    double buoc = ChuDich.BuocDong * cao, w = d.Max(x => DoDacChu.ChieuRong(x, cao)), tren = 1.3 * cao, duoi = 0.3 * cao, cc = tren + duoi + (d.Count - 1) * buoc;
                    double phi = phiCo + phiNgat + (d.Count == 1 && w > 2 * o.Rong ? 0.5 : 0);
                    void Them(double p, double x, double yDinh) => ung.Add((phi + p, x, yDinh, d, cao, w, cc));
                    int canGoc = g.CanLe is CanLe.TraiDuoi or CanLe.TraiGiua or CanLe.TraiTren ? 0 : g.CanLe is CanLe.PhaiDuoi or CanLe.PhaiGiua or CanLe.PhaiTren ? 2 : 1;
                    for (int can = 0; can < 3; can++)
                    {
                        double x = can == 0 ? o.XMin : can == 2 ? o.XMax - w : o.Tam.X - w / 2, pc = can == canGoc ? 0 : 0.6;
                        for (int k = 0; k <= 8; k++) Them(pc + 0.5 * k, x, o.YMin - 0.1 * h - k * 0.45 * h);
                        for (int k = 0; k <= 5; k++) Them(pc + 3.5 + 0.6 * k, x, o.YMax + 0.1 * h + cc + k * 0.45 * h);
                    }
                    for (int k = 0; k <= 4; k++)
                        for (int l = -2; l <= 2; l++)
                        {
                            double yd = o.Tam.Y + cc / 2 + l * 0.6 * h, pl = 2.2 + 0.5 * k + 0.5 * Math.Abs(l);
                            Them(pl, o.XMax + (0.6 + k * 0.8) * h, yd);
                            Them(pl + 0.6, o.XMin - (0.6 + k * 0.8) * h - w, yd);
                        }
                }
            }
            double tot = Cam; List<(Diem, string, double)>? chon = null;
            foreach (var u in ung.OrderBy(u => u.Phi))
            {
                if (u.Phi >= tot) break;
                double gia = u.Phi; var ds = new List<(Diem, string, double)>();
                for (int i = 0; i < u.Dong.Count && gia < tot; i++)
                {
                    var p = RaNgoai(u.X, u.Y - 1.3 * u.Cao - i * ChuDich.BuocDong * u.Cao);
                    var hop = DoDacChu.HopBao(new Chu { NoiDung = u.Dong[i], KieuChu = ChuDich.KieuChu(n), ChieuCao = u.Cao, Goc = g.Goc, ViTri = p });
                    if (!tron.Any(v => hop.XMin > v.XMin + Ho && hop.YMin > v.YMin + Ho && hop.XMax < v.XMax - Ho && hop.YMax < v.YMax - Ho)) { gia = Cam; break; }
                    gia += vat.Gia(hop, tot - gia);
                    ds.Add((p, u.Dong[i], u.Cao));
                }
                // Chữ dịch không nằm bên kia đường kẻ ô, bên kia tường so với chữ gốc.
                if (gia < tot)
                {
                    double xg = Math.Max(o.XMin + 0.2 * h, Math.Min(o.XMax - 0.2 * h, u.X + u.W / 2)), yg = Math.Max(o.YMin + 0.3 * h, Math.Min(o.YMax - 0.3 * h, u.Y - u.H / 2));
                    double xd = Math.Max(u.X, Math.Min(u.X + u.W, xg)), yd = Math.Max(u.Y - u.H, Math.Min(u.Y, yg));
                    gia += vat.GiaBangQua(RaNgoai(xg, yg), RaNgoai(xd, yd), g.Nhom);
                }
                if (gia < tot) { tot = gia; chon = ds; }
            }
            return chon;
        }

        /// <summary>Các vật trên tờ (mm giấy), chia ô để tra nhanh: hộp chữ là chỗ cấm, nét vẽ là chỗ nên tránh.</summary>
        private sealed class VatCan
        {
            private const double O = 8;
            private sealed class Vat { public Hop Hop; public Diem A, B; public List<Diem>? Vung; public double Gia; public int Lan; public string? Nhom; }
            private readonly Dictionary<(int, int), List<Vat>> _o = new();
            private int _lan;
            private static int I(double v) => (int)Math.Floor(v / O);

            private void Dat(Vat v)
            {
                bool nghieng = v.Vung == null && !v.A.Equals(v.B);
                for (int i = I(v.Hop.XMin); i <= I(v.Hop.XMax); i++)
                    for (int j = I(v.Hop.YMin); j <= I(v.Hop.YMax); j++)
                    {
                        if (nghieng && !new Hop(i * O, j * O, (i + 1) * O, (j + 1) * O).CatDoan(v.A, v.B)) continue;
                        if (!_o.TryGetValue((i, j), out var l)) _o[(i, j)] = l = new List<Vat>();
                        l.Add(v);
                    }
            }

            public void ThemChu(Hop h) => Dat(new Vat { Hop = h, Gia = Cam });
            private void ThemNet(Diem a, Diem b, double gia, string? nhom) => Dat(new Vat { Nhom = nhom, Hop = Hop.BaoQuanh(new[] { a, b }), A = a, B = b, Gia = gia });

            /// <summary>Tổng giá các vật mà hộp chạm; dừng sớm khi vượt <paramref name="tran"/>.</summary>
            public double Gia(Hop h, double tran)
            {
                double g = 0; _lan++; var no = h.No(0.1); List<double>? net = null;
                for (int i = I(no.XMin); i <= I(no.XMax); i++)
                    for (int j = I(no.YMin); j <= I(no.YMax); j++)
                    {
                        if (!_o.TryGetValue((i, j), out var l)) continue;
                        foreach (var v in l)
                        {
                            if (v.Lan == _lan) continue;
                            v.Lan = _lan;
                            if (!v.Hop.Cat(no, -1e-9)) continue;
                            if (v.Vung != null) { if (Phu(v.Vung, h)) g += v.Gia; }
                            else if (v.A.Equals(v.B)) g += v.Gia;
                            else if (no.CatDoan(v.A, v.B))
                            {
                                if (v.Gia >= Cam) return Cam;
                                (net ??= new List<double>()).Add(v.Gia);
                            }
                            if (g >= tran) return Cam;
                        }
                    }
                // Nhiều nét chồng khít nhau (cạnh chung của hai mảng) chỉ khó đọc thêm một chút.
                if (net != null) { net.Sort(); for (int i = net.Count - 1, k = 1; i >= 0; i--, k++) g += net[i] / Math.Sqrt(k); }
                return g;
            }

            /// <summary>Giá của các nét nằm giữa chữ gốc và chữ dịch (đoạn a–b); đường kẻ ô, đường dẫn là cấm.</summary>
            public double GiaBangQua(Diem a, Diem b, string? nhom)
            {
                double g = 0; _lan++; var h = Hop.BaoQuanh(new[] { a, b });
                for (int i = I(h.XMin); i <= I(h.XMax); i++)
                    for (int j = I(h.YMin); j <= I(h.YMax); j++)
                    {
                        if (!_o.TryGetValue((i, j), out var l)) continue;
                        foreach (var v in l)
                        {
                            if (v.Lan == _lan || v.Vung != null || v.A.Equals(v.B)) continue;
                            v.Lan = _lan;
                            if (GiaoNhau(a, b, v.A, v.B)) { if (v.Gia >= Cam && (nhom == null || v.Nhom != nhom)) return Cam; g += 0.8 * Math.Min(v.Gia, 3); }
                        }
                    }
                return g;
            }

            private static bool GiaoNhau(Diem a, Diem b, Diem c, Diem d)
            {
                static double S(Diem p, Diem q, Diem r) => (q.X - p.X) * (r.Y - p.Y) - (q.Y - p.Y) * (r.X - p.X);
                return S(a, b, c) * S(a, b, d) < 0 && S(c, d, a) * S(c, d, b) < 0;
            }

            private static bool Phu(List<Diem> p, Hop h)
            {
                foreach (var fx in new[] { 0.05, 0.5, 0.95 }) foreach (var fy in new[] { 0.1, 0.9 })
                {
                    double x = h.XMin + fx * h.Rong, y = h.YMin + fy * h.Cao; bool trong = false;
                    for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
                        if (p[i].Y > y != p[j].Y > y && x < (p[j].X - p[i].X) * (y - p[i].Y) / (p[j].Y - p[i].Y) + p[i].X) trong = !trong;
                    if (trong) return true;
                }
                return false;
            }

            /// <summary>Nét mà bước tự kiểm tra không cho chạm chữ, và đường kẻ bảng, khung tên.</summary>
            private static bool NetCam(string lop) => lop is "KT-COTCAO" or "KT-COTCAO-DAN" or "KC-COTCAO" or "KT-GHICHU" or "KC-GHICHU" or "KT-RAM" or "KT-CHITIET" or "KT-BANG" or "KT-KHUNGTEN" or "KT-KHUNG" or "KT-DAUTRUC";

            /// <param name="doi">Đổi mm giấy của <paramref name="to"/> sang mm giấy đang xét.</param>
            /// <param name="cat">Chỉ lấy vật nằm trong vùng này (mm giấy của <paramref name="to"/>).</param>
            public void Nap(ToBanVe to, ChuanBanVe c, Func<Diem, Diem> doi, Hop? cat = null)
            {
                double s = to.TyLe;
                Diem G(Diem p) => new((p.X - to.GocGiay.X) / s, (p.Y - to.GocGiay.Y) / s);
                Hop Hg(Hop h) { var a = G(new Diem(h.XMin, h.YMin)); var b = G(new Diem(h.XMax, h.YMax)); return new Hop(a.X, a.Y, b.X, b.Y); }
                void HopCam(Hop h, double gia)
                {
                    var g = Hg(h);
                    if (cat is Hop v && !v.Cat(g)) return;
                    var a = doi(new Diem(g.XMin, g.YMin)); var b = doi(new Diem(g.XMax, g.YMax));
                    Dat(new Vat { Hop = new Hop(a.X, a.Y, b.X, b.Y), Gia = gia });
                }
                string? nhomNet = null;
                void Net(Diem a, Diem b, double gia)
                {
                    a = G(a); b = G(b);
                    if (cat is Hop v && !v.CatDoan(a, b)) return;
                    ThemNet(doi(a), doi(b), gia, nhomNet);
                }
                double hKt = (to.CoChuKichThuoc / to.HeSoGiay ?? c.CoChu.KichThuoc) * s;
                void Mot(ThucThe t, Func<Diem, Diem> bd, double phong, double giam)
                {
                    double gia = NetCam(t.Lop) ? Cam : 2.5 * giam;
                    void Cung(Diem tam, double r, double g0, double g1)
                    {
                        int m = Math.Max(4, (int)Math.Ceiling((g1 - g0) / 22.5));
                        Diem D(int i) { double g = (g0 + (g1 - g0) * i / m) * Math.PI / 180; return bd(new Diem(tam.X + r * Math.Cos(g), tam.Y + r * Math.Sin(g))); }
                        for (int i = 0; i < m; i++) Net(D(i), D(i + 1), gia);
                    }
                    switch (t)
                    {
                        case Chu c1 when !string.IsNullOrWhiteSpace(c1.NoiDung) && phong == 1: HopCam(DoDacChu.HopBao(c1), Cam); break;
                        case KichThuocThang k:
                            HopCam(DoDacChu.HopChuKichThuoc(k, hKt), Cam);
                            var p = k.DiemDuongKichThuoc;
                            Diem q1 = k.Goc == 0 ? new Diem(k.Diem1.X, p.Y) : new Diem(p.X, k.Diem1.Y), q2 = k.Goc == 0 ? new Diem(k.Diem2.X, p.Y) : new Diem(p.X, k.Diem2.Y);
                            Net(q1, q2, 8); Net(k.Diem1, q1, 2); Net(k.Diem2, q2, 2);
                            break;
                        case DuongThang d: Net(bd(d.Dau), bd(d.Cuoi), gia); break;
                        case DaTuyen dt: for (int i = 0; i + 1 < dt.Dinh.Count + (dt.Kin ? 1 : 0); i++) Net(bd(dt.Dinh[i]), bd(dt.Dinh[(i + 1) % dt.Dinh.Count]), gia); break;
                        case DuongTron tr: Cung(tr.Tam, tr.BanKinh, 0, 360); break;
                        case CungTron cu: Cung(cu.Tam, cu.BanKinh, cu.GocDau, cu.GocCuoi <= cu.GocDau ? cu.GocCuoi + 360 : cu.GocCuoi); break;
                        case ToMau m when m.Bien.Count >= 3:
                            if (m.Mau == MauToMau.Dac && (m.MauRieng != null || MauMatNgoai.LaLopNen(m.Lop))) break; // nền nhạt, chữ vẫn rõ
                            var b = m.Bien.Select(x => G(bd(x))).ToList(); var hb = Hop.BaoQuanh(b);
                            if (cat is Hop v && !v.Cat(hb)) break;
                            b = b.Select(doi).ToList();
                            Dat(new Vat { Hop = Hop.BaoQuanh(b), Vung = b, Gia = m.Mau == MauToMau.Dac ? 9 : 3 });
                            break;
                        case ChenKhoi ck:
                            if (ck.ThuocTinh != null) { double r = c.DauTruc.BanKinh * c.HeSoGiay * ck.TyLe; HopCam(new Hop(ck.ViTri.X - r, ck.ViTri.Y - r, ck.ViTri.X + r, ck.ViTri.Y + r), Cam); }
                            if (!to.Khoi.TryGetValue(ck.TenKhoi, out var kv)) break;
                            double g0 = ck.Goc * Math.PI / 180, cs = Math.Cos(g0), sn = Math.Sin(g0), sx = ck.TyLe * (ck.LatX ? -1 : 1), sy = ck.TyLe * (ck.LatY ? -1 : 1);
                            foreach (var e in kv.ThucThe) Mot(e, x => bd(new Diem(ck.ViTri.X + cs * sx * x.X - sn * sy * x.Y, ck.ViTri.Y + sn * sx * x.X + cs * sy * x.Y)), phong * ck.TyLe * 1.0000001, giam * 0.8);
                            break;
                    }
                }
                foreach (var t in to.ThucThe) { nhomNet = t.Nhom; Mot(t, x => x, 1, 1); }
            }
        }
    }
}
