using NhaXuong.Drawing.BanVe;
using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.SketchUp
{
    /// <summary>Phối mặt ngoài: mảng nhấn và chỗ đặt logo ở mặt tiền, dải ốp nối các cửa sổ cùng hàng, diềm quanh đỉnh tường, nẹp đầu mái,
    /// vùng ốp trang trí người dùng khai.</summary>
    public sealed partial class DungCanh
    {
        /// <summary>Nửa bề rộng logo so với chiều cao.</summary>
        private const string NhanOp = "Ốp mặt ngoài";
        /// <summary>Độ nhô khỏi mặt tôn: phủ kín sóng cao 25; ba lớp khác nhau để chỗ chồng nhau không trùng mặt.</summary>
        private const double NhoDai = 40, NhoNhan = 60, NhoDiem = 85;

        /// <summary>Phần tường đã có tấm ốp phẳng phủ lên, theo mã tường.</summary>
        private readonly Dictionary<string, List<(double S0, double S1, double Z0, double Z1)>> _daOp = new();

        /// <summary>Hướng từ mặt tiền ra đường, trục X hoặc Y.</summary>
        private Diem2 _raTien;

        /// <summary>Trang trí mặt tiền, chung hình với mặt đứng CAD; null = tắt hoặc không đủ chỗ.</summary>
        private MatTien? _mt;

        private void ChonMatTien() { _raTien = MatTien.HuongRa(_m); _mt = MatTien.Dung(_m, _chuan); }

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
                if (TuongXenKe.Mang(_m, w.Truc).Count < 2 && (_mt == null || w.LoaiTuong != LoaiTuong.BaoChe || w.PhapTuyenTrong.Nhan(_raTien) > -0.9)) DaiCuaSo(w, cuaNgoai);
                // Diềm chạy theo đỉnh tường, đầu hồi thì theo dốc mái.
                double cao = Math.Min(vp ? 300 : 280, (w.ZDinhMin - w.ZChan) / 6);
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
            if (_mt != null) VeMatTien(_mt, tuong);
            else if (KichThuocCoBan.CoMatTien(_m.CongTrinh)) MangNhan(tuong);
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
            var chon = ChuLogo.Chon(ChuLogo.CachXep(_m.CongTrinh.KienTruc), new[] { 1800.0, 1500, 1200, 900, 700, 500 }, (h, b) => b / 2 + 0.05 * h + 200 < l / 2 && Trong(b / 2 + 0.05 * h) > h * 1.25 ? new MatTien.O(0, b, 0, h) : null);
            double cao = chon?.O.Cao ?? 0, nua = chon is { } cn ? cn.O.Rong / 2 + 0.05 * cao : 0;
            bool lon = w.Nhom == NhomPhanTu.TuongTam;
            double s0 = giua - Math.Max(l * 0.17, nua + 700), s1 = l - s0;
            for (int i = 0; i < 4; i++)
                foreach (var q in w.Lo) { if (q.S0 < s0 + 300 && q.S1 > s0 - 300) s0 = q.S0 - 400; if (q.S0 < s1 + 300 && q.S1 > s1 - 300) s1 = q.S1 + 400; }
            if (lon && s0 > 0 && s1 < l) Op(w, s0, s1, _ => w.ZChan, w.ZDinh, NhoNhan, VlNhan, "Mảng nhấn mặt tiền");
            if (chon is not { } lg) return;
            double day = w.ZDinh(giua - nua) - 600 - Trong(nua), z = day + (Trong(nua) - cao) / 2;
            var ra = new Diem3(-w.PhapTuyenTrong.X, -w.PhapTuyenTrong.Y, 0).DonVi; var p = w.Dau + w.Huong * giua;
            var k = new KhuonSk { Ten = TenLogo, MoTa = MoTaLogo };
            VeLogo(k, lon ? VlLogo : VlDiem, cao, lg.Hinh);
            _c.Dat(_c.Gop(k), NhanOp, "Logo", new Diem3(p.X, p.Y, z) + ra * (w.Day / 2 + (lon ? NhoNhan : 0)), Diem3.TrucZ.Cheo(ra), -ra);
        }

        /// <summary>Logo và số điện thoại, cả cụm cao <paramref name="h"/>, căn giữa; x sang phải khi nhìn từ ngoài, chữ nổi về phía −y.</summary>
        private static void VeLogo(KhuonSk k, string vl, double h, ChuLogo chu, double nho = 80)
        {
            double x0 = -h * chu.TyLe / 2;
            foreach (var (vien, lo) in chu.CacManh)
            {
                Diem3[] V(List<(double X, double Y)> d) => d.Select(q => new Diem3(x0 + q.X * h, 0, q.Y * h)).ToArray();
                k.Khoi.Add(CanhSketchUp.Keo("Logo", vl, V(vien), new Diem3(0, -nho, 0), lo.Select(v => (IEnumerable<Diem3>)V(v))));
            }
        }

        private const string TenLogo = "Logo và số điện thoại mặt tiền", MoTaLogo = "Đổi hoặc bỏ ở trang gọn của phần mềm, hoặc sửa thẳng trong component này; gốc ở giữa chân chữ, trên mặt tường.";

        /// <summary>Khung cổng, lam nhôm, dải ốp, vạch màu, logo theo <see cref="MatTien"/>.</summary>
        private void VeMatTien(MatTien mt, List<Tuong3D> tuong)
        {
            var mat = tuong.Where(t => t.LoaiTuong == LoaiTuong.BaoChe && t.PhapTuyenTrong.Nhan(mt.Ra) < -0.9).Select(CoTrat).ToList();
            if (mat.Count == 0) return;
            bool theoX = mt.Ra.Y != 0; var ra = new Diem3(mt.Ra.X, mt.Ra.Y, 0); var phai = Diem3.TrucZ.Cheo(ra);
            void OpO(MatTien.O o, double nho, string vl, string ten)
            {
                foreach (var w in mat)
                {
                    double g = theoX ? w.Dau.X : w.Dau.Y, h = theoX ? w.Huong.X : w.Huong.Y, a = (o.S0 - g) * h, b = (o.S1 - g) * h;
                    Op(w, Math.Min(a, b), Math.Max(a, b), _ => o.Z0, _ => o.Z1, nho, vl, ten);
                }
            }
            bool kinh = mt.LaKinh;
            foreach (var n in mt.CacNen) OpO(n, NhoNhan, kinh ? VlKinhOp : VlNhan, kinh ? "Kính ốp mặt tiền" : "Nền tối trong khung cổng");
            if (mt.MepNenCheo is var (duoi, tren))
                foreach (var w in mat)
                {
                    // Tam giác nền giữa mép nghiêng của chân chéo và phần nền chữ nhật.
                    double g = theoX ? w.Dau.X : w.Dau.Y, h = theoX ? w.Huong.X : w.Huong.Y, sa = (tren.S - g) * h, sb = (duoi.S - g) * h;
                    double Z(double s) => duoi.Z + (tren.Z - duoi.Z) * (s - sb) / (sa - sb);
                    double le = 12 * (sb > sa ? 1 : -1); // chừa vài mm ở đỉnh nhọn để mảnh còn đủ bốn cạnh
                    Op(w, Math.Min(sa + le, sb), Math.Max(sa + le, sb), Z, _ => tren.Z, NhoNhan, VlNhan, "Nền tối trong khung cổng");
                }
            foreach (var d in mt.DaiOp) OpO(d, NhoDai, VlDai, "Dải ốp ô cửa");
            // Vạch sàn tầng của mẫu vách kính phủ ngoài kính ốp và nắp đố.
            foreach (var v in mt.Vach) OpO(v, kinh ? NhoNhan + 60 : NhoDai, kinh ? VlBo("Vạch sàn tầng ốp alu trắng", "maiHien") : VlVach, kinh ? "Vạch sàn tầng" : "Vạch màu");
            // Khoảng ra ngoài của mặt tường (tôn, phần xây) theo hướng ra đường.
            double Mat(Tuong3D w) => w.Dau.X * ra.X + w.Dau.Y * ra.Y + w.Day / 2;
            var tam = mat.Where(w => w.Nhom == NhomPhanTu.TuongTam).DefaultIfEmpty(mat[0]).First();
            double mTam = Mat(tam), m0 = mat.Min(Mat), m1 = mat.Max(Mat);
            Diem3 P(double s, double m, double z) => theoX ? new Diem3(s, m * ra.Y, z) : new Diem3(m * ra.X, s, z);
            double Doc(double s, double goc) => (s - goc) * (theoX ? phai.X : phai.Y);
            var k = mt.Khung; double giua = (k.S0 + k.S1) / 2;
            var kk = new KhuonSk { Ten = $"{(kinh ? "Viền" : "Khung")} mặt tiền {k.Rong:0}x{k.Cao:0}", MoTa = "Khung thép hộp ốp alu, gắn ngoài mặt tường." };
            kk.Khoi.Add(CanhSketchUp.Keo("Khung cổng", VlVien, mt.VienKhung().Select(p => new Diem3(Doc(p.S, giua), 0, p.Z - k.Z0)).ToArray(), new Diem3(0, -(m1 - m0 + mt.Nho), 0)));
            _c.Dat(_c.Gop(kk), NhanOp, "Khung cổng", P(giua, m0, k.Z0), phai, -ra);
            foreach (var d in mt.Do)
            {
                var kd = _c.Lay($"NAPDO|{d.Rong:0.#}|{d.Cao:0.#}", () => { var g = new KhuonSk { Ten = $"Nắp đố {Math.Max(d.Rong, d.Cao):0}" }; g.Khoi.Add(Hop("Nắp đố", VlNapDo, -d.Rong / 2, -40, 0, d.Rong / 2, 0, d.Cao)); return g; });
                _c.Dat(kd, NhanOp, "Nắp đố", P((d.S0 + d.S1) / 2, mTam + NhoNhan, d.Z0), phai, -ra);
            }
            foreach (var tr in mt.Tru)
            {
                var kt = new KhuonSk { Ten = $"Trụ ốp đá cao {tr.Cao:0}" };
                kt.Khoi.Add(Hop("Trụ", VlDaTru, -tr.Rong / 2, -(m1 - m0 + MatTien.TruNho), 0, tr.Rong / 2, 0, tr.Cao));
                for (double z = 400; z < tr.Cao - 100; z += 400) kt.Khoi.Add(Hop("Mạch đá", Vl("Mạch đá", 120, 116, 108), -tr.Rong / 2 - 4, -(m1 - m0 + MatTien.TruNho) - 4, z, tr.Rong / 2 + 4, 0, z + 12));
                _c.Dat(_c.Gop(kt), NhanOp, "Trụ ốp đá", P((tr.S0 + tr.S1) / 2, m0, tr.Z0), phai, -ra);
            }
            foreach (var l in mt.LamCheo)
            {
                double r2 = MatTien.LamCheoRong / 2, d = Doc(l.S1, l.S0), c = l.Z1 - l.Z0;
                var kl = new KhuonSk { Ten = $"Lam chéo cao {c:0}" };
                kl.Khoi.Add(CanhSketchUp.Keo("Lam", VlLam, new Diem3[] { new(-r2, 0, 0), new(r2, 0, 0), new(d + r2, 0, c), new(d - r2, 0, c) }, new Diem3(0, -MatTien.LamSau, 0)));
                _c.Dat(_c.Gop(kl), NhanOp, "Lam chéo", P(l.S0, mTam + NhoNhan, l.Z0), phai, -ra);
            }
            foreach (var l in mt.Lam)
            {
                var kl = _c.Lay($"LAMTIEN|{l.Cao:0.#}", () => { var g = new KhuonSk { Ten = $"Lam nhôm {MatTien.LamRong:0}x{MatTien.LamSau:0} dài {l.Cao:0}" }; g.Khoi.Add(Hop("Lam", VlLam, -MatTien.LamRong / 2, -MatTien.LamSau, 0, MatTien.LamRong / 2, 0, l.Cao)); return g; });
                _c.Dat(kl, NhanOp, "Lam nhôm", P((l.S0 + l.S1) / 2, mTam + NhoNhan, l.Z0), phai, -ra);
            }
            foreach (var l in mt.LamNgang)
            {
                var kl = _c.Lay($"LAMNGANG|{l.Rong:0.#}", () => { var g = new KhuonSk { Ten = $"Lam nhôm ngang {MatTien.LamRong:0}x{MatTien.LamSau:0} dài {l.Rong:0}" }; g.Khoi.Add(Hop("Lam", VlNapDo, -l.Rong / 2, -MatTien.LamSau, 0, l.Rong / 2, 0, MatTien.LamRong)); return g; });
                _c.Dat(kl, NhanOp, "Lam ngang", P((l.S0 + l.S1) / 2, mTam, l.Z0), phai, -ra);
            }
            if (mt is not { Logo: { } lg, HinhLogo: { } chu }) return;
            var klg = new KhuonSk { Ten = TenLogo, MoTa = MoTaLogo };
            VeLogo(klg, mt.LogoTrongKhung ? VlLogo : VlVien, lg.Cao, chu);
            _c.Dat(_c.Gop(klg), NhanOp, "Logo", P((lg.S0 + lg.S1) / 2, mTam + (mt.LogoTrongKhung ? NhoNhan : 25), lg.Z0), phai, -ra);
        }
    }
}
