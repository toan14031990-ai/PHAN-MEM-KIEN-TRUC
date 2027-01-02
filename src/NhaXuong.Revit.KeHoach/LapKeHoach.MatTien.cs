using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.SketchUp;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Mặt tiền và màu như mô hình SketchUp: cùng hình trang trí mặt tiền (<see cref="MatTien"/>), cùng cách chia tường dọc nhà
    /// hai màu xen kẽ theo bước cột (<see cref="TuongXenKe"/>), cùng bộ phối màu (<see cref="PhoiMau"/>) cho tôn tường, tôn mái.
    /// Quay video xoay nhà trong Revit thì trông như SketchUp.</summary>
    public sealed partial class LapKeHoach
    {
        public const string NhomMatTien = "KT-MAT-TIEN";
        /// <summary>Độ nhô của tấm ốp khỏi mặt tường, như SketchUp (nền, dải ốp / vạch màu).</summary>
        private const double NhoNhan = 60, NhoDai = 40;
        /// <summary>Lớp trát của tường xây (SketchUp vẽ tường xây dày thêm lớp trát mỗi bên).</summary>
        private const double DayTrat = 20;

        private PhoiMau? _phoi;
        private MatTien? _mt;
        private bool _mtDaTinh;
        private Dictionary<string, TuongDinhVi>? _tuongKb;

        private PhoiMau Phoi => _phoi ??= PhoiMau.MacDinh();

        /// <summary>Trang trí mặt tiền của nhà (null: tắt, mặt tiền là văn phòng ngoài xưởng, người dùng tự khai ốp, không đủ chỗ).</summary>
        private MatTien? MatTienNha
        {
            get
            {
                if (_mtDaTinh) return _mt;
                _mtDaTinh = true;
                if (!_tc.MatTien) return null;
                try { _mt = MatTien.Dung(_m, ChuanBanVe.MacDinh()); }
                catch (Exception ex) { _k.GhiChu.Add("Không tính được trang trí mặt tiền: " + ex.Message); _mt = null; }
                return _mt;
            }
        }

        /// <summary>Tên vật liệu NX kèm màu (ghi vào <see cref="KeHoachRevit.MauVatLieu"/>).</summary>
        private string VatLieuMau(string ten, (int R, int G, int B) m)
        {
            string vl = "NX " + ten;
            _k.MauVatLieu[vl] = new[] { m.R, m.G, m.B };
            return vl;
        }

        private string VatLieuBo(string ten, string khoa) => VatLieuMau(ten, Phoi[khoa]);

        /// <summary>Màu người dùng khai thì theo tên màu đó, không khai thì theo bộ phối màu (như SketchUp).</summary>
        private (string VatLieu, string HauTo) VatLieuTheoMau(string loai, string? mau, string khoaBo, string hauToBo = "")
        {
            if (string.IsNullOrWhiteSpace(mau) || DungCanh.MauTheoTen(mau) is not { } m) return (VatLieuBo(hauToBo == "" ? loai : $"{loai} – {hauToBo}", khoaBo), hauToBo);
            return (VatLieuMau($"{loai} – {mau!.Trim()}", m), mau.Trim());
        }

        /// <summary>Vật liệu hoàn thiện của tường (tôn, panel, tường xây trát sơn) như SketchUp; HauTo phân biệt loại tường cùng chiều dày khác màu.</summary>
        private (string VatLieu, string HauTo) VatLieuTuong(Tuong3D w, bool? dam = null)
        {
            _tuongKb ??= _m.KienTruc.Tuong.GroupBy(t => t.Ma).ToDictionary(g => g.Key, g => g.First());
            _tuongKb.TryGetValue(w.MaGoc, out var g);
            var kt = _m.CongTrinh.KienTruc;
            if (w.Nhom == NhomPhanTu.TuongTam)
            {
                string tam = g?.LoaiTam switch { LoaiTamBaoChe.PanelEps => "Panel EPS", LoaiTamBaoChe.PanelPu => "Panel PU", LoaiTamBaoChe.PanelBongKhoang => "Panel bông khoáng", _ => "Tôn tường" };
                if (dam == true) return VatLieuTheoMau(tam, kt?.MauTuongDam, "tuongDam", "mảng đậm");
                if (dam == false) return VatLieuTheoMau(tam, kt?.MauTuongSang, "tonTuong");
                if (MatTienNha is { LaKinh: true } mt && w.Truc == mt.Truc && string.IsNullOrWhiteSpace(g?.MaMauTren)) return (VatLieuBo(tam + " – mặt tiền", "tuongMatTien"), "mặt tiền");
                return VatLieuTheoMau(tam, g?.MaMauTren, "tonTuong");
            }
            string xay = w.VatLieu.StartsWith("Vách", StringComparison.Ordinal) || w.VatLieu.StartsWith("Tấm", StringComparison.Ordinal) || w.VatLieu == "Tôn" ? w.VatLieu : $"Tường {w.VatLieu.ToLowerInvariant()} trát sơn";
            bool coTam = CoTam(w);
            return w.BenNgoai ? VatLieuTheoMau(coTam ? xay + " – chân tường" : xay, g?.MaMauXay, coTam ? "chanTuong" : "tuongVanPhong") : VatLieuTheoMau(xay, g?.MaMauXay, "tuongVanPhong");
        }

        private bool CoTam(Tuong3D w) => _m3.Loai<Tuong3D>().Any(q => q.MaGoc == w.MaGoc && q.Nhom == NhomPhanTu.TuongTam);

        /// <summary>Vật liệu tôn mái: màu tôn khai trong phương án, không khai thì màu tôn mái sáng của bộ phối màu.</summary>
        private string VatLieuMai()
        {
            if (!_tc.MatTien) return "NX Tôn";
            var kt = _m.CongTrinh.KienTruc;
            string? mau = kt?.Mai?.Ton is { } t && (!string.IsNullOrWhiteSpace(t.MauSac) || !string.IsNullOrWhiteSpace(t.MaMau)) ? _m.KienTruc.Mai.MauTon : null;
            return VatLieuTheoMau("Tôn mái", mau, "tonMai").VatLieu;
        }

        /// <summary>Các mảng hai màu của một tường tấm dọc nhà (toạ độ S dọc tường, mảng đậm?). Ranh giới đặt ở trục cột như SketchUp;
        /// ranh giới rơi vào cửa dùng family thì dời ra ngoài mép cửa (cửa Revit phải nằm gọn trong một tường).</summary>
        private List<(double A, double B, bool Dam)> MangXenKe(Tuong3D w, HashSet<string> cuaDung)
        {
            var kq = new List<(double, double, bool)>();
            if (!_tc.MatTien || w.Nhom != NhomPhanTu.TuongTam || !w.BenNgoai || Math.Abs(w.Huong.Y) > 1e-6) return kq;
            var mang = TuongXenKe.Mang(_m, w.Truc);
            if (mang.Count < 2) return kq;
            double h = w.Huong.X, l = w.ChieuDai;
            var cua = w.Lo.Where(q => !string.IsNullOrEmpty(q.MaCua) && cuaDung.Contains(q.MaCua)).ToList();
            double Doi(double s)
            {
                foreach (var q in cua)
                    if (s > q.S0 - 100 && s < q.S1 + 100) return s - (q.S0 - 100) < (q.S1 + 100) - s ? q.S0 - 100 : q.S1 + 100;
                return s;
            }
            foreach (var (x0, x1, dam) in mang)
            {
                double a = (x0 - w.Dau.X) * h, b = (x1 - w.Dau.X) * h; if (a > b) (a, b) = (b, a);
                a = Math.Max(0, a); b = Math.Min(l, b);
                if (b - a < 1) continue;
                kq.Add((a, b, dam));
            }
            kq = kq.OrderBy(q => q.Item1).ToList();
            for (int i = 0; i + 1 < kq.Count; i++)
            {
                double s = Doi(kq[i].Item2);
                kq[i] = (kq[i].Item1, s, kq[i].Item3);
                kq[i + 1] = (s, kq[i + 1].Item2, kq[i + 1].Item3);
            }
            // Mảng còn quá ngắn (cửa lớn chiếm gần hết bước cột) thì gộp vào mảng bên cạnh.
            for (int i = kq.Count - 1; i >= 0 && kq.Count > 1; i--)
                if (kq[i].Item2 - kq[i].Item1 < 300)
                {
                    if (i > 0) kq[i - 1] = (kq[i - 1].Item1, kq[i].Item2, kq[i - 1].Item3);
                    else kq[1] = (kq[0].Item1, kq[1].Item2, kq[1].Item3);
                    kq.RemoveAt(i);
                }
            return kq.Count < 2 ? new() : kq;
        }

        /// <summary>Phần tường từ S = a đến b (lỗ, đường đỉnh cắt theo), như SketchUp.</summary>
        private static Tuong3D CatTuong(Tuong3D w, double a, double b)
        {
            var dinh = new List<(double S, double Z)> { (0, w.ZDinh(a)) };
            dinh.AddRange(w.Dinh.Where(d => d.S > a + 1 && d.S < b - 1).Select(d => (d.S - a, d.Z)));
            dinh.Add((b - a, w.ZDinh(b)));
            var p = new Tuong3D
            {
                Ma = w.Ma, Ten = w.Ten, KyHieu = w.KyHieu, Nhom = w.Nhom, Tang = w.Tang, VatLieu = w.VatLieu, BenNgoai = w.BenNgoai, ZChan = w.ZChan, ViTri = w.ViTri,
                ChiuLuc = w.ChiuLuc, PhapTuyenTrong = w.PhapTuyenTrong, LoaiTuong = w.LoaiTuong, Truc = w.Truc, MaGoc = w.MaGoc,
                Dau = w.Dau + w.Huong * a, Cuoi = w.Dau + w.Huong * b, Day = w.Day, Dinh = dinh,
                Lo = w.Lo.Where(q => q.S1 > a + 1 && q.S0 < b - 1).Select(q => new Lo3D { S0 = Math.Max(0, q.S0 - a), S1 = Math.Min(b - a, q.S1 - a), Z0 = q.Z0, Z1 = q.Z1, MaCua = q.MaCua }).ToList(),
            };
            foreach (var kv in w.ThuocTinh) p.ThuocTinh[kv.Key] = kv.Value;
            return p;
        }

        // ───────────────────────── Trang trí mặt tiền ─────────────────────────

        /// <summary>Tường xây ngoài kể cả lớp trát (như SketchUp), tường tấm giữ nguyên.</summary>
        private Tuong3D CoTrat(Tuong3D w)
        {
            if (w.Nhom == NhomPhanTu.TuongTam || w.LoaiTuong == LoaiTuong.VachNgan || CoTam(w)) return w;
            double l = w.ChieuDai; var h = w.Huong;
            return new Tuong3D
            {
                Ma = w.Ma, Nhom = w.Nhom, Tang = w.Tang, VatLieu = w.VatLieu, BenNgoai = w.BenNgoai, ZChan = w.ZChan,
                PhapTuyenTrong = w.PhapTuyenTrong, LoaiTuong = w.LoaiTuong, Truc = w.Truc, MaGoc = w.MaGoc,
                Dau = w.Dau - h * DayTrat, Cuoi = w.Cuoi + h * DayTrat, Day = w.Day + 2 * DayTrat,
                Dinh = w.Dinh.Select(d => (d.S <= 1 ? 0 : d.S >= l - 1 ? l + 2 * DayTrat : d.S + DayTrat, d.Z)).ToList(),
                Lo = w.Lo.Select(q => new Lo3D { S0 = q.S0 + DayTrat, S1 = q.S1 + DayTrat, Z0 = q.Z0, Z1 = q.Z1, MaCua = q.MaCua }).ToList(),
            };
        }

        private static Diem3R P3(Diem3 p) => new(R(p.X), R(p.Y), R(p.Z));

        private static LangTruRevit LangTru(IEnumerable<Diem3> vien, Diem3 keo, IEnumerable<IEnumerable<Diem3>>? lo = null) => new()
        {
            Vien = vien.Select(P3).ToList(),
            Lo = lo?.Select(l => l.Select(P3).ToList()).ToList() ?? new List<List<Diem3R>>(),
            Dx = R(keo.X), Dy = R(keo.Y), Dz = R(keo.Z),
        };

        /// <summary>Tấm ốp trên mặt ngoài tường từ s0 đến s1, chân z0(s), đỉnh z1(s), nhô <paramref name="nho"/>; chừa lỗ cửa – cùng cách cắt với SketchUp.</summary>
        private static void Op(Tuong3D w, double s0, double s1, Func<double, double> z0, Func<double, double> z1, double nho, List<LangTruRevit> dich)
        {
            s0 = Math.Max(0, s0); s1 = Math.Min(w.ChieuDai, s1);
            if (s1 - s0 < 50) return;
            var moc = new List<double> { s0 }; moc.AddRange(w.Dinh.Select(d => d.S).Where(s => s > s0 + 1 && s < s1 - 1)); moc.Add(s1);
            foreach (var q in w.Lo) foreach (var s in new[] { q.S0, q.S1 }) if (s > s0 + 1 && s < s1 - 1) moc.Add(s);
            moc.Sort();
            var ra = new Diem3(-w.PhapTuyenTrong.X, -w.PhapTuyenTrong.Y, 0).DonVi;
            var huong = new Diem3(w.Huong.X, w.Huong.Y, 0);
            var mat = new Diem3(w.Dau.X, w.Dau.Y, 0) + ra * (w.Day / 2);
            Diem3 P(double s, double z) => mat + huong * s + new Diem3(0, 0, z);
            double Day(double s) => Math.Max(z0(s), w.ZChan);
            double Dinh(double s) => Math.Min(z1(s), w.ZDinh(s));
            void Manh(double a, double b, double a0, double b0, double a1, double b1)
            {
                if (a1 - a0 < 5 || b1 - b0 < 5) return;
                dich.Add(LangTru(new[] { P(a, a0), P(b, b0), P(b, b1), P(a, a1) }, ra * nho));
            }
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
        }

        /// <summary>Khung viền / khung cổng, nền tối hoặc kính ốp, dải ốp, vạch màu, nắp đố, trụ đá, lam, logo: cùng hình <see cref="MatTien"/>
        /// mà mặt đứng CAD và SketchUp dùng, mỗi nhóm cùng vật liệu thành một DirectShape.</summary>
        private void ThemMatTien()
        {
            if (!_tc.MatTien || !_tc.Tuong || MatTienNha is not { } mt) return;
            var mat = _m3.Loai<Tuong3D>().Where(t => t.LoaiTuong == LoaiTuong.BaoChe && t.PhapTuyenTrong.Nhan(mt.Ra) < -0.9).Select(CoTrat).ToList();
            if (mat.Count == 0) return;
            var kt = _m.CongTrinh.KienTruc;
            bool theoX = mt.Ra.Y != 0, kinh = mt.LaKinh;
            var ra = new Diem3(mt.Ra.X, mt.Ra.Y, 0); var phai = new Diem3(-ra.Y, ra.X, 0); // phai = Z × ra
            string muc = _k.CaoDo.OrderBy(c => c.Z).FirstOrDefault()?.Ten ?? "";
            var nhom = new Dictionary<string, TrangTriRevit>();
            List<LangTruRevit> Nhom(string ma, string ten, string vatLieu)
            {
                if (!nhom.TryGetValue(ma, out var t)) nhom[ma] = t = new TrangTriRevit { Ma = $"MATTIEN/{ma}", Ten = ten, VatLieu = vatLieu, Muc = muc };
                return t.Khoi;
            }
            void OpO(MatTien.O o, double nho, List<LangTruRevit> dich)
            {
                foreach (var w in mat)
                {
                    double g = theoX ? w.Dau.X : w.Dau.Y, h = theoX ? w.Huong.X : w.Huong.Y, a = (o.S0 - g) * h, b = (o.S1 - g) * h;
                    Op(w, Math.Min(a, b), Math.Max(a, b), _ => o.Z0, _ => o.Z1, nho, dich);
                }
            }
            string vlVien = VatLieuTheoMau("Viền mặt tiền ốp alu", kt?.MauVienMatTien, mt.Mau switch { MauMatTien.VachKinh => "vienKinh", MauMatTien.FullKinh => "khungCua", _ => "khungTien" }).VatLieu;
            var nen = kinh ? Nhom("KINH-OP", "Kính ốp mặt tiền", VatLieuBo("Ốp kính màu tối", mt.Mau == MauMatTien.FullKinh ? "kinhOpFull" : "kinhOp")) : Nhom("NEN", "Nền tối trong khung cổng", VatLieuBo("Tấm ốp mảng nhấn", "mangNhan"));
            foreach (var n in mt.CacNen) OpO(n, NhoNhan, nen);
            if (mt.MepNenCheo is var (duoi, tren))
            {
                var nenCheo = Nhom("NEN", "Nền tối trong khung cổng", VatLieuBo("Tấm ốp mảng nhấn", "mangNhan"));
                foreach (var w in mat)
                {
                    double g = theoX ? w.Dau.X : w.Dau.Y, h = theoX ? w.Huong.X : w.Huong.Y, sa = (tren.S - g) * h, sb = (duoi.S - g) * h;
                    double Z(double s) => duoi.Z + (tren.Z - duoi.Z) * (s - sb) / (sa - sb);
                    double le = 12 * (sb > sa ? 1 : -1);
                    Op(w, Math.Min(sa + le, sb), Math.Max(sa + le, sb), Z, _ => tren.Z, NhoNhan, nenCheo);
                }
            }
            if (mt.DaiOp.Count > 0) { var d = Nhom("DAI-OP", "Dải ốp ô cửa", VatLieuBo("Tấm ốp dải cửa sổ", "daiCuaSo")); foreach (var o in mt.DaiOp) OpO(o, NhoDai, d); }
            if (mt.Vach.Count > 0) { var d = Nhom("VACH", "Vạch màu mặt tiền", VatLieuBo("Vạch màu mặt tiền", "vachNhan")); foreach (var o in mt.Vach) OpO(o, NhoDai, d); }

            // Vị trí mặt ngoài của từng tường theo hướng ra đường.
            double Mat(Tuong3D w) => w.Dau.X * ra.X + w.Dau.Y * ra.Y + w.Day / 2;
            var tam = mat.Where(w => w.Nhom == NhomPhanTu.TuongTam).DefaultIfEmpty(mat[0]).First();
            double mTam = Mat(tam), m0 = mat.Min(Mat), m1 = mat.Max(Mat);
            Diem3 P(double s, double m, double z) => theoX ? new Diem3(s, m * ra.Y, z) : new Diem3(m * ra.X, s, z);
            // Hộp trên mặt tiền: s0..s1 dọc mặt, z0..z1, từ mặt m ra ngoài thêm nho.
            LangTruRevit Hop(double s0, double s1, double z0, double z1, double m, double nho) =>
                LangTru(new[] { P(s0, m, z0), P(s1, m, z0), P(s1, m, z1), P(s0, m, z1) }, ra * nho);

            var k = mt.Khung;
            Nhom("KHUNG", kinh ? "Viền mặt tiền" : "Khung cổng mặt tiền", vlVien)
                .Add(LangTru(mt.VienKhung().Select(p => P(p.S, m0, p.Z)), ra * (m1 - m0 + mt.Nho)));
            if (mt.Do.Count > 0) { var d = Nhom("NAP-DO", "Nắp đố vách kính", VatLieuBo("Nắp đố vách kính", "napDo")); foreach (var o in mt.Do) d.Add(Hop(o.S0, o.S1, o.Z0, o.Z1, mTam + NhoNhan, 40)); }
            foreach (var tr in mt.Tru) Nhom("TRU", "Trụ ốp đá", VatLieuBo("Đá ốp trụ", "daTru")).Add(Hop(tr.S0, tr.S1, tr.Z0, tr.Z1, m0, m1 - m0 + MatTien.TruNho));
            if (mt.Lam.Count > 0 || mt.LamCheo.Count > 0)
            {
                var d = Nhom("LAM", "Lam nhôm mặt tiền", VatLieuBo("Lam nhôm", "lam"));
                foreach (var l in mt.Lam) d.Add(Hop((l.S0 + l.S1) / 2 - MatTien.LamRong / 2, (l.S0 + l.S1) / 2 + MatTien.LamRong / 2, l.Z0, l.Z1, mTam + NhoNhan, MatTien.LamSau));
                double r2 = MatTien.LamCheoRong / 2, m = mTam + NhoNhan;
                foreach (var l in mt.LamCheo)
                    d.Add(LangTru(new[] { P(l.S0 - r2, m, l.Z0), P(l.S0 + r2, m, l.Z0), P(l.S1 + r2, m, l.Z1), P(l.S1 - r2, m, l.Z1) }, ra * MatTien.LamSau));
            }
            if (mt.LamNgang.Count > 0) { var d = Nhom("LAM-NGANG", "Lam nhôm ngang mặt tiền", VatLieuBo("Nắp đố vách kính", "napDo")); foreach (var l in mt.LamNgang) d.Add(Hop(l.S0, l.S1, l.Z0, l.Z1, mTam, MatTien.LamSau)); }
            if (mt is { Logo: { } lg, HinhLogo: { } chu })
            {
                var d = Nhom("LOGO", "Logo và số điện thoại mặt tiền", mt.LogoTrongKhung ? VatLieuBo("Chữ logo", "logo") : vlVien);
                double h = lg.Cao, giua = (lg.S0 + lg.S1) / 2, x0 = -h * chu.TyLe / 2, m = mTam + (mt.LogoTrongKhung ? NhoNhan : 25);
                // x của logo sang phải khi đứng ngoài nhìn vào: hướng phai; s tăng theo trục S của mặt.
                double ps = theoX ? phai.X : phai.Y;
                IEnumerable<Diem3> V(List<(double X, double Y)> q) => q.Select(p => P(giua + (x0 + p.X * h) * ps, m, lg.Z0 + p.Y * h));
                foreach (var (vien, lo) in chu.CacManh)
                    d.Add(LangTru(V(vien), ra * 80, lo.Count == 0 ? null : lo.Select(V).ToArray()));
            }
            foreach (var t in nhom.Values.Where(t => t.Khoi.Count > 0)) _k.TrangTri.Add(t);
            if (_k.TrangTri.Count > 0)
                _k.GhiChu.Add($"Trang trí mặt tiền mẫu {mt.Mau} (trục {mt.Truc}) dựng bằng DirectShape Generic Model cùng hình mặt đứng CAD và SketchUp; đổi hoặc bỏ logo, số điện thoại ở trang gọn của phần mềm.");
        }
    }
}
