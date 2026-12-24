using NhaXuong.Drawing.BanVe;
using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.SketchUp
{
    /// <summary>Phối mặt ngoài: mảng nhấn và chỗ đặt logo ở mặt tiền, dải ốp nối các cửa sổ cùng hàng, diềm quanh đỉnh tường, nẹp đầu mái,
    /// vùng ốp trang trí người dùng khai.</summary>
    public sealed partial class DungCanh
    {
        private const string NhanOp = "Ốp mặt ngoài";
        /// <summary>Độ nhô khỏi mặt tôn: phủ kín sóng cao 25; ba lớp khác nhau để chỗ chồng nhau không trùng mặt.</summary>
        private const double NhoDai = 40, NhoNhan = 60, NhoDiem = 85;

        /// <summary>Phần tường đã có tấm ốp phẳng phủ lên, theo mã tường.</summary>
        private readonly Dictionary<string, List<(double S0, double S1, double Z0, double Z1)>> _daOp = new();

        /// <summary>Hướng từ mặt tiền ra đường, trục X hoặc Y.</summary>
        private Diem2 _raTien;

        /// <summary>Mặt tiền: phía có văn phòng ngoài xưởng; không có thì mặt có nhiều cửa cuốn, ưu tiên đầu hồi, tránh mặt có dốc xe.</summary>
        private void ChonMatTien()
        {
            var huong = new Diem2[] { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) };
            var kt = _m.KienTruc; var n = kt.Nen;
            var vp = kt.VungVanPhong is { NgoaiXuong: true } v ? v : null;
            double Diem(Diem2 h)
            {
                double d = _m3.Loai<Cua3D>().Count(c => c.BenNgoai && c.LoaiCua == LoaiCua.CuaCuon && c.PhapTuyenTrong.Nhan(h) < -0.9) + (h.X != 0 ? 1.5 : 0);
                if (vp != null && Math.Max(Math.Max((vp.X1 - n.XMax) * h.X, (n.XMin - vp.X0) * -h.X), Math.Max((vp.Y1 - n.YMax) * h.Y, (n.YMin - vp.Y0) * -h.Y)) > 1000) d += 100;
                if (kt.NhieuTang?.DocXe is { } dx && Math.Sign((dx.YNgoai + dx.YTrong) / 2 - (n.YMin + n.YMax) / 2) == Math.Sign(h.Y) && h.Y != 0) d -= 50;
                return d;
            }
            _raTien = huong.OrderByDescending(Diem).First();
        }

        private void MatNgoai()
        {
            var tuong = _m3.Loai<Tuong3D>().ToList();
            var cuaNgoai = new HashSet<string>(_m3.Loai<Cua3D>().Where(c => c.BenNgoai && c.LoaiCua == LoaiCua.CuaSo).Select(c => c.Ma));
            foreach (var w0 in tuong)
            {
                bool tam = w0.Nhom == NhomPhanTu.TuongTam && w0.BenNgoai, vp = w0.LoaiTuong == LoaiTuong.VanPhong && w0.Lo.Any(q => cuaNgoai.Contains(q.MaCua));
                bool xay = w0.Nhom == NhomPhanTu.TuongXay && w0.BenNgoai && !CoTam(w0);
                if (!tam && !vp && !xay) continue;
                var w = CoTrat(w0);
                DaiCuaSo(w, cuaNgoai);
                // Diềm chạy theo đỉnh tường, đầu hồi thì theo dốc mái.
                double cao = Math.Min(vp ? 350 : 500, (w.ZDinhMin - w.ZChan) / 6);
                if (cao > 100) Op(w, 0, w.ChieuDai, s => w.ZDinh(s) - cao, w.ZDinh, NhoDiem, VlDiem, "Diềm tường");
            }
            foreach (var w in tuong.Where(w => (w.Nhom == NhomPhanTu.TuongTam || w.Nhom == NhomPhanTu.TuongXay) && w.LoaiTuong != LoaiTuong.VachNgan))
                foreach (var o in _m.KienTruc.OpTrangTri.Where(o => o.Truc == w.Truc && !string.IsNullOrEmpty(w.Truc)))
                {
                    // Vùng ốp người dùng khai theo toạ độ dọc nhà hoặc ngang nhà.
                    bool theoX = Math.Abs(w.Huong.X) > 0.5; double g = theoX ? w.Dau.X : w.Dau.Y, h = theoX ? w.Huong.X : w.Huong.Y;
                    double a = (o.S0 - g) * h, b = (o.S1 - g) * h;
                    var (r, gr, bl) = MauTheoTen(o.VatLieu) ?? _mau["mangNhan"];
                    Op(CoTrat(w), Math.Min(a, b), Math.Max(a, b), _ => o.Z0, _ => o.Z1, NhoNhan, Vl("Ốp " + o.VatLieu, r, gr, bl), "Ốp trang trí");
                }
            MangNhan(tuong);
            // Nẹp đầu mái: che cạnh tôn ở hai đầu hồi (có tường chắn mái thì cạnh tôn nằm khuất sau tường).
            if (_m.KienTruc.Mai.ChanMai != null) return;
            var mai = _m3.Loai<MatMai3D>().ToList();
            if (mai.Count == 0) return;
            double x0 = mai.Min(m => m.X0), x1 = mai.Max(m => m.X1);
            foreach (var m in mai)
                foreach (var (x, h) in new[] { (m.X0, -1), (m.X1, 1) })
                {
                    if (Math.Abs(x - (h < 0 ? x0 : x1)) > 1) continue;
                    var k = new KhuonSk { Ten = "Nẹp đầu mái" }; double dy = m.Y1 - m.Y0, dz = m.Z1 - m.Z0, a = h < 0 ? -30 : 0;
                    k.Khoi.Add(CanhSketchUp.Keo("Nẹp", VlDiem, new Diem3[] { new(a, 0, -160), new(a, dy, dz - 160), new(a, dy, dz + 45), new(a, 0, 45) }, new Diem3(30, 0, 0)));
                    _c.Dat(_c.Gop(k), NhanOp, "Nẹp đầu mái", new Diem3(x, m.Y0, m.Z0));
                }
        }

        /// <summary>Tấm ốp phủ một khoảng tường, khoét đúng các lỗ cửa; z0, z1 là cao độ tuyệt đối theo s dọc tường.</summary>
        private void Op(Tuong3D w, double s0, double s1, Func<double, double> z0, Func<double, double> z1, double nho, string vl, string ten)
        {
            s0 = Math.Max(0, s0); s1 = Math.Min(w.ChieuDai, s1);
            if (s1 - s0 < 50) return;
            // Chân tấm: phẳng hoặc song song đỉnh; tách theo các điểm gãy của đỉnh tường để mỗi mảnh chỉ còn hai cạnh thẳng.
            var moc = new List<double> { s0 }; moc.AddRange(w.Dinh.Select(d => d.S).Where(s => s > s0 + 1 && s < s1 - 1)); moc.Add(s1);
            // Chỗ lỗ cửa chạm mép dưới hoặc mép trên tấm thì cắt đứng tại hai mép lỗ.
            var ra = new Diem3(-w.PhapTuyenTrong.X, -w.PhapTuyenTrong.Y, 0).DonVi; var x = ra.Cheo(Diem3.TrucZ);
            bool xuoi = x.X * w.Huong.X + x.Y * w.Huong.Y > 0;
            foreach (var q in w.Lo) foreach (var s in new[] { q.S0, q.S1 }) if (s > s0 + 1 && s < s1 - 1) moc.Add(s);
            moc.Sort();
            var k = new KhuonSk { Ten = ten };
            var gom = new List<(double A, double B, List<(double, double)> Doan)>();
            double Day(double s) => Math.Max(z0(s), w.ZChan);
            double Dinh(double s) => Math.Min(z1(s), w.ZDinh(s));
            for (int i = 0; i + 1 < moc.Count; i++)
            {
                double a = moc[i], b = moc[i + 1], g = (a + b) / 2;
                if (b - a < 1) continue;
                var lo = w.Lo.Where(q => q.S0 < g && q.S1 > g).Select(q => (q.Z0, q.Z1)).OrderBy(q => q.Z0).ToList();
                double za = Day(a), zb = Day(b); bool het = false;
                foreach (var (l0, l1) in lo)
                {
                    if (l1 <= Math.Min(za, zb) || l0 >= Math.Max(Dinh(a), Dinh(b))) continue;
                    if (l0 > Math.Max(za, zb) + 1) Manh(a, b, za, zb, l0, l0);
                    if (l1 >= Math.Min(Dinh(a), Dinh(b)) - 1) { het = true; break; }
                    za = zb = l1;
                }
                if (!het) Manh(a, b, za, zb, Dinh(a), Dinh(b));
            }
            void Manh(double a, double b, double a0, double b0, double a1, double b1)
            {
                if (a1 - a0 < 5 || b1 - b0 < 5) return;
                double L(double s) => xuoi ? s - s0 : s1 - s;
                k.Khoi.Add(CanhSketchUp.Keo("Tấm ốp", vl, new Diem3[] { new(L(a), 0, a0 - w.ZChan), new(L(b), 0, b0 - w.ZChan), new(L(b), 0, b1 - w.ZChan), new(L(a), 0, a1 - w.ZChan) }, new Diem3(0, nho, 0)));
            }
            if (k.Khoi.Count == 0) return;
            if (ten != "Diềm tường")
            {
                if (!_daOp.TryGetValue(w.Ma, out var da)) _daOp[w.Ma] = da = new();
                da.Add((s0, s1, z0((s0 + s1) / 2), Math.Max(z1((s0 + s1) / 2), z1(s0))));
            }
            var p = w.Dau + w.Huong * (xuoi ? s0 : s1);
            // Hệ cục bộ: x sang phải khi đứng ngoài nhìn ngược lại, y ra ngoài.
            var goc = new Diem3(p.X, p.Y, w.ZChan) + ra * (w.Day / 2);
            _c.Dat(_c.Gop(k), NhanOp, ten, goc, x, ra);
        }

        /// <summary>Dải ốp nối các cửa sổ cùng hàng thành một băng ngang.</summary>
        private void DaiCuaSo(Tuong3D w, HashSet<string> cuaNgoai)
        {
            foreach (var hang in w.Lo.Where(q => cuaNgoai.Contains(q.MaCua)).GroupBy(q => (Math.Round(q.Z0), Math.Round(q.Z1))))
            {
                var ds = hang.OrderBy(q => q.S0).ToList();
                for (int i = 0; i + 1 < ds.Count; i++)
                {
                    double a = ds[i].S1, b = ds[i + 1].S0, z0 = ds[i].Z0, z1 = ds[i].Z1;
                    if (b - a < 100 || b - a > 9000 || w.Lo.Any(q => q.S1 > a + 1 && q.S0 < b - 1 && q.Z1 > z0 - 50 && q.Z0 < z1 + 50)) continue;
                    Op(w, a, b, _ => z0, _ => z1, NhoDai, VlDai, "Dải ốp cửa sổ");
                }
            }
        }

        private void MangNhan(List<Tuong3D> tuong)
        {
            var w = tuong.Where(t => t.PhapTuyenTrong.Nhan(_raTien) < -0.9 && (t.BenNgoai || t.LoaiTuong == LoaiTuong.VanPhong) && t.Nhom != NhomPhanTu.VachNgan)
                .Where(t => _m.KienTruc.VungVanPhong is { NgoaiXuong: true } ? t.LoaiTuong == LoaiTuong.VanPhong : t.LoaiTuong == LoaiTuong.BaoChe)
                .OrderByDescending(t => (int)Math.Round((t.Dau.X * _raTien.X + t.Dau.Y * _raTien.Y) / 500)).ThenByDescending(t => t.Nhom == NhomPhanTu.TuongTam).ThenByDescending(t => t.ChieuDai).FirstOrDefault();
            if (w == null) return;
            w = CoTrat(w);
            double l = w.ChieuDai, giua = l / 2;
            // Chỗ trống giữa hàng cửa (và mái hiên) trên cùng với diềm, quanh giữa mặt tiền.
            var can = w.Lo.Select(q => (q.S0, q.S1, q.Z1)).ToList();
            foreach (var c in PhuKienMau.Canopy(_m, _chuan))
            {
                double dx = c.Tam.X - w.Dau.X, dy = c.Tam.Y - w.Dau.Y, s = dx * w.Huong.X + dy * w.Huong.Y;
                if (Math.Abs(dx * _raTien.X + dy * _raTien.Y) < 1000) can.Add((s - c.Dai / 2, s + c.Dai / 2, c.ZDay + _chuan.MatDung.CanopyCao));
            }
            double Trong(double nua) => w.ZDinh(giua - nua) - 600 - can.Where(q => q.S1 > giua - nua && q.S0 < giua + nua).Select(q => q.Z1).DefaultIfEmpty(w.ZChan).Max();
            double cao = 0;
            foreach (double h in new[] { 1800.0, 1500, 1200, 900, 700, 500 })
                if (h * 1.7 + 200 < l / 2 && Trong(h * 1.7) > h * 1.25) { cao = h; break; }
            bool lon = w.Nhom == NhomPhanTu.TuongTam;
            double s0 = giua - Math.Max(l * 0.17, cao * 1.7 + 700), s1 = l - s0;
            for (int i = 0; i < 4; i++)
                foreach (var q in w.Lo) { if (q.S0 < s0 + 300 && q.S1 > s0 - 300) s0 = q.S0 - 400; if (q.S0 < s1 + 300 && q.S1 > s1 - 300) s1 = q.S1 + 400; }
            if (lon && s0 > 0 && s1 < l) Op(w, s0, s1, _ => w.ZChan, w.ZDinh, NhoNhan, VlNhan, "Mảng nhấn mặt tiền");
            if (cao <= 0) return;
            double day = w.ZDinh(giua - cao * 1.7) - 600 - Trong(cao * 1.7), z = day + (Trong(cao * 1.7) - cao) / 2;
            var ra = new Diem3(-w.PhapTuyenTrong.X, -w.PhapTuyenTrong.Y, 0).DonVi; var p = w.Dau + w.Huong * giua;
            var k = new KhuonSk { Ten = "Logo mặt tiền (thay bằng logo công ty)", MoTa = "Mở component này, xoá chữ và chèn logo thật; gốc ở giữa chân chữ, trên mặt tấm ốp." };
            ChuLogo(k, lon ? VlLogo : VlDiem, cao);
            _c.Dat(_c.Gop(k), NhanOp, "Logo", new Diem3(p.X, p.Y, z) + ra * (w.Day / 2 + (lon ? NhoNhan : 0)), Diem3.TrucZ.Cheo(ra), -ra);
        }

        /// <summary>Chữ nổi "LOGO" cao <paramref name="h"/>, căn giữa; x sang phải khi nhìn từ ngoài, chữ nổi về phía −y.</summary>
        private static void ChuLogo(KhuonSk k, string vl, double h)
        {
            double r = h * 0.68, n = h * 0.18, khe = h * 0.16, x = -(4 * r + 3 * khe) / 2;
            Diem3[] V(params (double X, double Z)[] p) => p.Select(q => new Diem3(x + q.X, 0, q.Z)).ToArray();
            var noi = new Diem3(0, -60, 0);
            void Them(Diem3[] v, Diem3[]? lo = null) { k.Khoi.Add(CanhSketchUp.Keo("Chữ", vl, v, noi, lo == null ? null : new[] { (IEnumerable<Diem3>)lo })); x += r + khe; }
            void O() => Them(V((0, 0), (r, 0), (r, h), (0, h)), V((n, n), (r - n, n), (r - n, h - n), (n, h - n)));
            Them(V((0, 0), (r, 0), (r, n), (n, n), (n, h), (0, h)));
            O();
            Them(V((0, 0), (r, 0), (r, h * 0.55), (r * 0.45, h * 0.55), (r * 0.45, h * 0.55 - n), (r - n, h * 0.55 - n), (r - n, n), (n, n), (n, h - n), (r, h - n), (r, h), (0, h)));
            O();
        }
    }
}
