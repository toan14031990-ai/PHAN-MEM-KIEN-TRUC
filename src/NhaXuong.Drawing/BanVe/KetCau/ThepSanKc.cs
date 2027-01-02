using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ "MẶT BẰNG THÉP SÀN": thép lớp dưới, thép lớp trên trên mặt bằng và mặt cắt sàn qua dầm. Số hiệu, đường kính, bước thép
    /// trùng dòng sàn trong bảng thống kê cốt thép. Khối văn phòng: lưới hai phương; sàn tầng khung BTCT: bản kê lên dầm phụ, thép gối vươn 1/4 nhịp.</summary>
    public sealed class ThepSanKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "MẶT BẰNG THÉP SÀN";
        private readonly bool _vanPhong;
        /// <param name="vanPhong">true: sàn khối văn phòng; false: sàn tầng của khung BTCT.</param>
        public ThepSanKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, bool vanPhong) : base(m, c, tc) { _vanPhong = vanPhong; }
        public static bool CoVanPhong(MoHinhKetCau kc) => kc.PhamViVanPhong != null && kc.SanVanPhong.Count > 0 && kc.DamVanPhong.Count > 0 && kc.SanThep.PhiDuoi > 0;
        public static bool CoSanTang(MoHinhKetCau kc) => kc.SanXuong.Count > 0 && kc.ThepSanXuong.PhiDuoi > 0 && kc.VatLieuKhung == VatLieuKc.Btct && kc.OSanXuong.Count > 0;
        public static string Ten(MoHinhKetCau kc, bool vanPhong)
        {
            var t = (vanPhong ? kc.SanVanPhong : kc.SanXuong).Select(s => s.Tang).ToList();
            string tang = t.Count > 1 ? $"{t.Min()}÷{t.Max()}" : $"{t[0]}";
            return vanPhong ? $"{TenBanVe} VĂN PHÒNG TẦNG {tang}" : $"{TenBanVe} TẦNG {tang}";
        }
        protected override string TieuDeTo => Ten(KC, _vanPhong);
        private static readonly int[] Muc = { 50, 75, 100, 125, 150, 200, 250, 300, 400 }, MucCat = { 20, 20, 25, 25, 30, 40, 50, 50, 75 };
        protected override int SoMuc => Muc.Length;

        private int Tang => (_vanPhong ? KC.SanVanPhong : KC.SanXuong).Min(s => s.Tang);
        private double Day => _vanPhong ? KC.SanDay : KC.SanXuongDay;
        private (double PhiDuoi, double BuocDuoi, double PhiTren, double BuocTren, bool DaTinh) Thep => _vanPhong ? KC.SanThep : KC.ThepSanXuong;
        private List<DamKc> Dam => (_vanPhong ? KC.DamVanPhong : KC.DamSanChinh.Concat(KC.DamSanPhu)).Where(d => d.Tang == Tang).ToList();
        private Hop Vung
        {
            get
            {
                if (_vanPhong) { var (x0, y0, x1, y1) = KC.PhamViVanPhong!.Value; return new Hop(Math.Min(x0, x1), Math.Min(y0, y1), Math.Max(x0, x1), Math.Max(y0, y1)); }
                var o = KC.OSanXuong.Where(s => s.Tang == Tang).ToList();
                return new Hop(o.Min(s => s.X0), o.Min(s => s.Y0), o.Max(s => s.X1), o.Max(s => s.Y1));
            }
        }
        private List<Hop> Lo => _vanPhong
            ? _m.KienTruc.OThang.Where(t => Tang > t.TangTu && Tang <= t.TangDen).Select(t => new Hop(Math.Min(t.X0, t.X1), Math.Min(t.Y0, t.Y1), Math.Max(t.X0, t.X1), Math.Max(t.Y0, t.Y1))).ToList()
            : (_m.KienTruc.NhieuTang?.San.FirstOrDefault(s => s.Tang == Tang)?.Lo ?? new()).Select(l => new Hop(l.X0, l.Y0, l.X1, l.Y1)).ToList();

        /// <summary>Số hiệu thanh như bảng thống kê: lưới sơ bộ của văn phòng dùng chung số cho hai lớp.</summary>
        private (string DX, string DY, string TX, string TY) SoHieu => !_vanPhong ? ("2", "1", "4", "3") : Thep.DaTinh ? ("1", "2", "3", "4") : ("1", "2", "1", "2");
        private string NhanThep(string so, bool tren, bool theoX)
        {
            var t = Thep; var q = _m.QuyTacKetCau.CotThep;
            bool phanBo = !_vanPhong && theoX;
            return $"({so}) Φ{(phanBo ? q.SanPhi : tren ? t.PhiTren : t.PhiDuoi):0}a{(phanBo ? q.SanBuoc : tren ? t.BuocTren : t.BuocDuoi):0}";
        }

        /// <summary>Hoành độ (tung độ) các đường dầm và nhịp giữa chúng.</summary>
        private static List<double> DuongDam(IEnumerable<double> v)
        {
            var ds = new List<double>();
            foreach (double x in v.OrderBy(x => x)) if (ds.Count == 0 || x - ds[ds.Count - 1] > 300) ds.Add(x);
            return ds;
        }
        private List<double> DamDung => DuongDam(Dam.Where(d => Math.Abs(d.X1 - d.X0) < 1).Select(d => d.X0));
        private List<double> DamNgang => DuongDam(Dam.Where(d => Math.Abs(d.Y1 - d.Y0) < 1).Select(d => d.Y0));

        protected override List<Hinh> TaoHinh(int muc) => new() { MatBang(false, Muc[muc]), MatBang(true, Muc[muc]), MatCatSan(MucCat[muc]) };

        private Hinh MatBang(bool tren, int tl)
        {
            var v = Vung;
            var h = new Hinh { Ten = $"THÉP SÀN LỚP {(tren ? "TRÊN" : "DƯỚI")}", TyLe = tl, U0 = v.XMin, U1 = v.XMax, V0 = v.YMin, V1 = v.YMax, LeTrai = 30, LePhai = 8, LeDuoi = 30, LeTren = 6 };
            h.Ve = hh =>
            {
                Da("KC-BETONG", new[] { (v.XMin, v.YMin), (v.XMax, v.YMin), (v.XMax, v.YMax), (v.XMin, v.YMax) });
                foreach (var d in Dam)
                {
                    double b = Math.Max(d.TietDien.B / 2, 0.25 * tl);
                    if (Math.Abs(d.Y1 - d.Y0) < 1) foreach (int s in new[] { -1, 1 }) Duong("KC-MONG-KHUAT", d.X0, d.Y0 + s * b, d.X1, d.Y0 + s * b);
                    else foreach (int s in new[] { -1, 1 }) Duong("KC-MONG-KHUAT", d.X0 + s * b, d.Y0, d.X0 + s * b, d.Y1);
                }
                foreach (var c in KC.Cot.Where(c => c.Cot.X >= v.XMin - 400 && c.Cot.X <= v.XMax + 400 && c.Cot.Y >= v.YMin - 400 && c.Cot.Y <= v.YMax + 400 && (!_vanPhong || c.ZDinh > KC.SanVanPhong[0].Z - 1)))
                {
                    bool hoi = c.Cot.Loai == Core.CauHinh.LoaiCot.Hoi; double cx = (hoi ? c.TietDien.H : c.TietDien.B) / 2, cy = (hoi ? c.TietDien.B : c.TietDien.H) / 2;
                    ToChuNhat("KC-COT", c.Cot.X - cx, c.Cot.Y - cy, c.Cot.X + cx, c.Cot.Y + cy, MauToMau.Dac);
                }
                foreach (var l in Lo)
                {
                    ChuNhat("KC-BANMA", l.XMin, l.YMin, l.XMax, l.YMax); Duong("KC-BANMA", l.XMin, l.YMin, l.XMax, l.YMax); Duong("KC-BANMA", l.XMin, l.YMax, l.XMax, l.YMin);
                    var a = M(l.XMin, l.YMin); var b = M(l.XMax, l.YMax); _daDat.Add(new Hop(a.X, a.Y, b.X, b.Y));
                }
                if (tren && !_vanPhong) ThepGoi(tl); else ThepSuot(tren, tl);
                foreach (var t in TrucTrong(true)) DauTruc(t.ToaDo, v.YMin - 24 * tl, t.Ten, v.YMin - 1 * tl);
                foreach (var t in TrucTrong(false)) DauTruc(v.XMin - 24 * tl, t.ToaDo, t.Ten, v.XMin - 1 * tl, true);
                var gx = TrucTrong(true).Select(t => t.ToaDo).ToList(); var gy = TrucTrong(false).Select(t => t.ToaDo).ToList();
                KtDuoi(gx.Count > 1 ? gx : new List<double> { v.XMin, v.XMax }); KtTrai(gy.Count > 1 ? gy : new List<double> { v.YMin, v.YMax });
                if (gx.Count > 2) KtDuoi(new[] { gx[0], gx[gx.Count - 1] }, 1);
                if (gy.Count > 2) KtTrai(new[] { gy[0], gy[gy.Count - 1] }, 1);
            };
            return h;
        }

        private List<(string Ten, double ToaDo)> TrucTrong(bool ngang)
        {
            var v = Vung; var vp = _vanPhong ? _m.KienTruc.VungVanPhong : null;
            var ds = ngang ? vp?.TrucNgang ?? Luoi.TrucNgang : vp?.TrucDoc ?? Luoi.TrucDoc;
            double a = (ngang ? v.XMin : v.YMin) - 400, b = (ngang ? v.XMax : v.YMax) + 400;
            return ds.Where(t => t.ToaDo >= a && t.ToaDo <= b).Select(t => (t.Ten, t.ToaDo)).ToList();
        }

        /// <summary>Ô sàn rộng nhất không có lỗ, dùng để đặt thanh điển hình; thu = thứ tự ô trong các ô đủ rộng.</summary>
        private static double GiuaO(List<double> dam, double a, double b, double tyLeO, Func<double, bool> trong)
        {
            var ds = dam.Where(x => x > a + 300 && x < b - 300).Prepend(a).Append(b).ToList();
            var o = Enumerable.Range(0, ds.Count - 1).Select(i => (T: (ds[i] + ds[i + 1]) / 2, R: ds[i + 1] - ds[i])).ToList();
            double muc = a + (b - a) * tyLeO, rong = o.Max(q => q.R);
            var hop = o.Where(q => q.R > 0.45 * rong).ToList();
            return hop.OrderBy(q => trong(q.T) ? 0 : 1).ThenBy(q => Math.Abs(q.T - muc)).First().T;
        }

        /// <summary>Thanh chạy suốt hai phương: mỗi phương vẽ một thanh hết chiều sàn và mũi tên phạm vi rải.</summary>
        private void ThepSuot(bool tren, int tl)
        {
            var v = Vung; var lo = Lo; double c = 60, moc = 1.6 * tl; int s = tren ? -1 : 1; var sh = SoHieu;
            double y = GiuaO(DamNgang, v.YMin, v.YMax, 0.72, t => !lo.Any(l => t > l.YMin - 200 && t < l.YMax + 200)) + 1.5 * tl;
            double x = GiuaO(DamDung, v.XMin, v.XMax, 0.35, t => !lo.Any(l => t > l.XMin - 200 && t < l.XMax + 200)) - 1.5 * tl;
            double xr = GiuaO(DamDung, v.XMin, v.XMax, 0.8, t => !lo.Any(l => t > l.XMin - 200 && t < l.XMax + 200)), yr = GiuaO(DamNgang, v.YMin, v.YMax, 0.2, t => !lo.Any(l => t > l.YMin - 200 && t < l.YMax + 200));
            if (Math.Abs(x - xr) < 300) x -= 8 * tl; // cùng một ô: tách thanh khỏi mũi tên rải
            Da("KC-THEP", new[] { (v.XMin + c, y + s * moc), (v.XMin + c, y), (v.XMax - c, y), (v.XMax - c, y + s * moc) }, false);
            Da("KC-THEP", new[] { (x - s * moc, v.YMin + c), (x, v.YMin + c), (x, v.YMax - c), (x - s * moc, v.YMax - c) }, false);
            Rai(xr, v.YMin + c, xr, v.YMax - c, xr, y, tl); Rai(v.XMin + c, yr, v.XMax - c, yr, x, yr, tl);
            double yn = GiuaO(DamNgang, v.YMin, v.YMax, 0.5, t => Math.Abs(t - yr) > 300 && Math.Abs(t - y) > 300 + 1.5 * tl); // nhãn ở ô khác để không đè mũi tên rải
            string lop = tren ? "lớp trên" : "lớp dưới";
            Chu($"{NhanThep(tren ? sh.TX : sh.DX, tren, true)} {(tren || _vanPhong ? lop : "phân bố")}", xr + 2 * tl, y + 1.8 * tl, 2.2, CanLe.TraiGiua);
            Chu($"{NhanThep(tren ? sh.TY : sh.DY, tren, false)} {lop}", x - 1.8 * tl, Math.Abs(yn - yr) < 300 ? yr + 3 * tl : yn, 2.2, CanLe.GiuaDuoi, 90);
        }

        /// <summary>Mũi tên phạm vi rải thép, vòng tròn nhỏ tại thanh điển hình.</summary>
        private void Rai(double x0, double y0, double x1, double y1, double xt, double yt, int tl)
        {
            Duong("KC-GHICHU", x0, y0, x1, y1); bool dung = Math.Abs(x1 - x0) < 1; double d = 1.8 * tl, r = 0.45 * tl;
            foreach (int s in new[] { 1, -1 })
            {
                double x = s > 0 ? x0 : x1, y = s > 0 ? y0 : y1;
                To("KC-GHICHU", dung ? new[] { (x, y), (x - r, y + s * d), (x + r, y + s * d) } : new[] { (x, y), (x + s * d, y - r), (x + s * d, y + r) }, MauToMau.Dac);
            }
            Tron("KC-GHICHU", xt, yt, 0.6 * tl);
        }

        /// <summary>Thép gối trên từng dầm phụ, vươn 1/4 nhịp mỗi bên; thép phân bố giữ thép gối.</summary>
        private void ThepGoi(int tl)
        {
            var v = Vung; var lo = Lo; var dy = DuongDam(DamNgang.Append(v.YMin).Append(v.YMax)); var sh = SoHieu; double moc = 1.4 * tl;
            bool Trong(double t) => !lo.Any(l => t > l.XMin - 200 && t < l.XMax + 200);
            var xs = new[] { 0.22, 0.75 }.Select(p => GiuaO(DamDung, v.XMin, v.XMax, p, Trong)).Distinct().ToList();
            // Dầm ghi nhãn: dầm phụ không trùng trục cột, hai bên rộng nhất
            var truc = TrucTrong(false).Select(t => t.ToaDo).ToList();
            int giua = Enumerable.Range(0, dy.Count).OrderBy(i => i == 0 || i == dy.Count - 1 ? 1 : 0).ThenBy(i => truc.Any(t => Math.Abs(t - dy[i]) < 600) ? 1 : 0).ThenBy(i => Math.Abs(i - dy.Count * 0.35)).First();
            for (int k = 0; k < xs.Count; k++)
                for (int i = 0; i < dy.Count; i++)
                {
                    double x = xs[k], y = dy[i], tr = i + 1 < dy.Count ? (dy[i + 1] - y) / 4 : 0, du = i > 0 ? (y - dy[i - 1]) / 4 : 0;
                    double a = du > 0 ? y - du : y + 60, b = tr > 0 ? y + tr : y - 60;
                    Da("KC-THEP", new[] { (x + moc, a), (x, a), (x, b), (x + moc, b) }, false);
                    if (k == 0 && (i == 0 || i == giua)) KichThuoc(false, new List<double> { Math.Min(a, y), y, Math.Max(b, y) }.Distinct().ToList(), x - 3 * tl);
                }
            // Phạm vi rải và nhãn ghi ở một dầm giữa
            double ym = dy[giua], b2 = Dam.Count > 0 ? Dam.Max(d => d.TietDien.B) / 2 : 100, x0 = xs[0], yn = ym + b2 + 1.5 * tl;
            Rai(v.XMin + 60, yn, v.XMax - 60, yn, x0, yn, tl);
            Chu($"{NhanThep(sh.TY, true, false)} trên mọi dầm phụ, vươn 1/4 nhịp mỗi bên", x0 + 4 * tl, yn + 1.8 * tl, 2.2, CanLe.TraiGiua);
            double xp = xs[xs.Count - 1], l2 = Math.Min(3000, (v.XMax - v.XMin) / 6);
            double yp = ym - b2 - 2.5 * tl;
            Duong("KC-THEP", xp - l2 / 2, yp, xp + l2 / 2, yp);
            Chu($"{NhanThep(sh.TX, true, true)} phân bố giữ thép gối", xp + 1.5 * tl, yp - 1.8 * tl, 2.2, CanLe.TraiGiua);
        }

        /// <summary>Mặt cắt sàn qua hai nhịp đầu, vuông góc với dầm đỡ bản.</summary>
        private Hinh MatCatSan(int tl)
        {
            var v = Vung; var goi = DuongDam(DamNgang.Append(v.YMin).Append(v.YMax)); if (_vanPhong && DamDung.Count > goi.Count) goi = DamDung;
            goi = goi.Select(y => y - goi[0]).Take(3).ToList(); if (goi.Count < 2) goi = new List<double> { 0, 3000 };
            var td = _vanPhong ? KC.DamVanPhong[0].TietDien : KC.DamPhuSan; double b = td.B / 2, hd = td.H, s = Day, L = goi[goi.Count - 1], cuoi = L + 600;
            var t = Thep; var q = _m.QuyTacKetCau.CotThep; double c = 15;
            var h = OHinh("MẶT CẮT SÀN QUA DẦM", tl, goi[0] - b, -hd, cuoi, 0, 1, 1);
            h.Ve = hh =>
            {
                var bt = new List<(double, double)> { (goi[0] - b, 0) };
                foreach (double g in goi) bt.AddRange(new[] { (g - b, g == goi[0] ? 0 : -s), (g - b, -hd), (g + b, -hd), (g + b, -s) });
                bt.AddRange(new[] { (cuoi, -s), (cuoi, 0.0) }); bt.RemoveAt(0); BeTongCat(bt); Da("KC-BETONG", bt); NetCatDung(-s, 0, cuoi);
                double r1 = Math.Max(t.PhiDuoi / 2, 0.15 * tl), vd = -s + c + r1, vt = -c - Math.Max(t.PhiTren / 2, 0.15 * tl);
                bool gop = !_vanPhong;
                Da("KC-THEP", new[] { (goi[0] - b + 25, vd), (cuoi, vd) }, false);
                double bx = gop ? q.SanBuoc : t.BuocDuoi, phiN = gop ? q.SanPhi : t.PhiDuoi;
                for (double u = goi[0] + b + 50; u < cuoi - 20; u += bx) if (!goi.Any(g => Math.Abs(u - g) < b)) Cham("KC-THEP", u, vd + t.PhiDuoi / 2 + phiN / 2, phiN / 2);
                var doan = new List<(double A, double B)>();
                if (!gop) doan.Add((goi[0] - b + 25, cuoi));
                else for (int i = 0; i < goi.Count; i++) doan.Add((i == 0 ? goi[0] - b + 25 : goi[i] - (goi[i] - goi[i - 1]) / 4, i + 1 < goi.Count ? goi[i] + (goi[i + 1] - goi[i]) / 4 : Math.Min(cuoi, goi[i] + (goi[i] - goi[i - 1]) / 4)));
                foreach (var (A, B) in doan)
                {
                    double duoi = -s + c + 5;
                    Da("KC-THEP", B < cuoi - 1 ? new[] { (A, duoi), (A, vt), (B, vt), (B, duoi) } : new[] { (A, duoi), (A, vt), (B, vt) }, false);
                    double bt2 = gop ? q.SanBuoc : t.BuocTren, p2 = gop ? q.SanPhi : t.PhiTren;
                    for (double u = A + 60; u < B - 20; u += bt2) Cham("KC-THEP", u, vt - t.PhiTren / 2 - p2 / 2, p2 / 2);
                }
                var sh = SoHieu; bool doc = _vanPhong && DamDung.Count > DamNgang.Count; double um = goi[0] + (goi[1] - goi[0]) / 2;
                GhiChu(NhanThep(doc ? sh.TX : sh.TY, true, doc) + (gop ? " thép gối" : " lớp trên"), goi[goi.Count - 1] + 100, vt);
                GhiChu(NhanThep(doc ? sh.DX : sh.DY, false, doc) + " lớp dưới", goi[goi.Count - 1] + 380, vd);
                GhiChu(NhanThep(doc ? sh.DY : sh.DX, false, !doc) + (gop ? " phân bố" : " lớp dưới, phương kia"), goi[goi.Count - 1] - b - 250, vd + 10);
                GhiChu($"Sàn dày {s:0}", cuoi - 150, -s / 2);
                GhiChu($"Dầm {td.Ten}", goi[goi.Count - 1] + b, -hd * 0.75);
                GhiChuPhai();
                KtDuoi(goi); KtTrai(new[] { -hd, -s, 0 });
                if (gop && goi.Count > 1) { double l = (goi[1] - goi[0]) / 4; KichThuoc(true, new List<double> { goi[1] - l, goi[1], doan[1].B }, hh.V1 + 5 * tl); }
            };
            h.LeTren = 12;
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var t = Thep; var q = _m.QuyTacKetCau; double W = _c.KhungTen.Rong; string dau = _vanPhong ? "Sàn VP" : $"Sàn tầng {Tang} ";
            var hang = new List<string[]> { new[] { "SH", "Φ", "BỐ TRÍ" } };
            hang.AddRange(KC.ThongKeCotThep.Where(x => x.CauKien.StartsWith(dau)).Select(x => new[] { x.SoHieu, $"Φ{x.Phi:0}", x.HinhDang }));
            var z = _vanPhong ? KC.SanVanPhong : KC.SanXuong;
            return new List<BangChuanBi>
            {
                Bang("THÉP SÀN", new[] { 14, 18, W - 32 }, new[] { true, true, false }, hang),
                BangGhiChu(new[]
                {
                    $"Sàn dày {Day:0}, cốt {string.Join("; ", z.Select(s => CaoDo(s.Z)))}; các tầng bố trí thép như nhau. Bê tông {q.Thep.CapBeTong}; thép Φ < 10 {q.CotThep.MacThepDai}, Φ ≥ 10 {q.CotThep.MacThepChu}; lớp bảo vệ 15.",
                    t.DaTinh ? "Thép sàn theo kết quả tính toán ô bất lợi nhất, xem thuyết minh." : "Thép sàn là SƠ BỘ theo cấu hình; chạy thiết kế (nhaxuong hosokc) để thay bằng cốt thép tính toán.",
                    "Nối chồng 30Φ: lớp dưới nối tại gối, lớp trên nối giữa nhịp; thép lớp dưới và lớp trên không nối cùng một chỗ.",
                    "Kê thép lớp trên bằng chân chó, bảo đảm đúng chiều cao; xem bản vẽ nước, điện, điều hoà trước khi đổ bê tông.",
                    Lo.Count > 0 ? "Ô gạch chéo là lỗ thang. Mép lỗ đặt thêm mỗi phía 2Φ12 mỗi lớp, neo quá góc lỗ 30Φ, chưa tính trong bảng thống kê; kỹ sư kiểm tra bản và dầm quanh lỗ." : "",
                }.Where(x => x != "")),
            };
        }
    }
}
