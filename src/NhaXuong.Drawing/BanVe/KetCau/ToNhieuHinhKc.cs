using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ kết cấu gồm nhiều hình, mỗi hình một tỷ lệ (sơ đồ khung, hệ giằng, chi tiết móng, chi tiết liên kết, BTCT, bảng thống kê).
    /// Hình xếp theo hàng trái → phải, trên → dưới; bảng xếp cột phải phía trên khung tên. Thử lần lượt các mức tỷ lệ cho đến khi vừa khổ giấy.</summary>
    public abstract partial class ToNhieuHinhKc : MatBangCoSo
    {
        protected override bool CoKhoGon => false;
        protected ToNhieuHinhKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }

        protected MoHinhKetCau KC => _m.KetCau;
        protected override string? TyLeKhungTen => "NHƯ HÌNH";
        protected override Hop HopNha => new(0, 0, 1, 1);
        protected override double Chan(Phia phia, double s) => 0;
        protected override void VeNoiDung() { }
        protected override string KyHieuTo() => _tc.KyHieu ?? "";
        protected static string So(double v, string f = "0.#") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        protected static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);

        /// <summary>Một hình trên tờ: phạm vi cục bộ (mm thật), tỷ lệ, lề chú thích (mm giấy), hàm vẽ.</summary>
        protected sealed class Hinh
        {
            public string Ten = "";
            public int TyLe;
            public double U0, V0, U1, V1;
            public double LeTrai = 12, LePhai = 12, LeDuoi = 14, LeTren = 6;
            public Action<Hinh> Ve = _ => { };
            /// <summary>Hình là bảng (không ghi tỷ lệ, không tính vào tỷ lệ chung của tờ).</summary>
            public bool LaBang;
            public double X, Y;
            /// <summary>Tâm và đỉnh tên hình (mm giấy) khi hình xếp trong ô; bỏ trống thì tên nằm ngay dưới hình.</summary>
            public (double X, double Y)? ViTriTen;
            public double RongHinh => (U1 - U0) / TyLe + LeTrai + LePhai;
            public double Rong => LaBang ? RongHinh : Math.Max(RongHinh, DoDacChu.ChieuRong(Ten, 3.5, dam: true) + 4);
            public double Cao => (V1 - V0) / TyLe + LeDuoi + LeTren + (LaBang ? 0 : ChoTen);
            public const double ChoTen = 13;
        }

        /// <summary>Số mức tỷ lệ thử (0 = lớn nhất).</summary>
        protected virtual int SoMuc => 5;
        protected abstract List<Hinh> TaoHinh(int muc);

        protected Hinh _h = null!;
        protected Diem M(double u, double v) => _to.TuGiay(_h.X + (u - _h.U0) / _h.TyLe, _h.Y + (v - _h.V0) / _h.TyLe);
        protected double K => _s / _h.TyLe;
        protected double G(double mmGiay) => mmGiay * _s;

        public override ToBanVe Tao()
        {
            var (rong, cao) = _c.LayKhoGiay(_tc.KhoGiay);
            var bangs = ChuanBiBang();
            if (TaoTheoO(rong, cao, bangs) is ToBanVe dep) return dep;
            var le = _c.Le;
            double wBang = bangs.Count == 0 ? 0 : Math.Max(_c.KhungTen.Rong, bangs.Max(b => b.Rong));
            double x0 = le.Trai + KhoangHo, y0 = le.Duoi + KhoangHo, x1 = rong - le.Phai - 2 * KhoangHo - Math.Max(_c.KhungTen.Rong, wBang), y1 = cao - le.Tren - KhoangHo;
            // Bảng cao quá cột phải thì dải hình chừa phía dưới
            List<Hinh>? chon = null;
            for (int muc = 0; muc < SoMuc && chon == null; muc++)
            {
                var ds = TaoHinh(muc);
                if (Xep(ds, x0, y0, x1, y1)) chon = ds;
            }
            string? ghiChu = null;
            if (chon == null)
            {
                chon = TaoHinh(SoMuc - 1);
                Xep(chon, x0, y0, x1, y1, epBuoc: true);
                ghiChu = $"{TieuDeTo}: các hình không vừa khổ {_tc.KhoGiay}; chọn khổ lớn hơn (--kho A0).";
            }
            int tyLe = chon.Where(h => !h.LaBang).DefaultIfEmpty(chon[0]).Select(h => h!.TyLe).GroupBy(t => t).OrderByDescending(g => g.Count()).First().Key;
            _s = tyLe;
            _to = new ToBanVe { Ten = TieuDeTo, KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieuTo() };
            if (ghiChu != null) _to.GhiChuBoCuc.Add(ghiChu);
            _to.GocGiay = new Diem(0, 0);
            _g = new ToGiay(_to, _c);
            _g.VeKhung();
            foreach (var h in chon)
            {
                _h = h;
                h.Ve(h);
                VeTenHinh(h);
            }
            VeBangVaKhungTen(bangs, true);
            return _to;
        }

        private static bool Xep(List<Hinh> ds, double x0, double y0, double x1, double y1, bool epBuoc = false)
        {
            double y = y1; int i = 0;
            while (i < ds.Count)
            {
                var hang = new List<Hinh>();
                double w = 0;
                while (i < ds.Count && (hang.Count == 0 || w + ds[i].Rong + 6 <= x1 - x0)) { hang.Add(ds[i]); w += ds[i].Rong + (hang.Count > 1 ? 6 : 0); i++; }
                double hMax = hang.Max(h => h.Cao);
                double du = (x1 - x0 - hang.Sum(h => h.Rong)) / (hang.Count + 1);
                double x = x0 + Math.Max(0, du);
                foreach (var h in hang)
                {
                    h.X = x + h.LeTrai + (h.Rong - h.RongHinh) / 2;
                    h.Y = y - hMax + (h.LaBang ? 0 : Hinh.ChoTen) + h.LeDuoi + (hMax - h.Cao);
                    x += h.Rong + Math.Max(6, du);
                }
                y -= hMax + 6;
                if (!epBuoc && (w > x1 - x0 + 1e-6 || y < y0 - 6)) return false;
            }
            return true;
        }

        private void VeTenHinh(Hinh h)
        {
            if (h.LaBang) return;
            double xm = h.ViTriTen?.X ?? h.X - h.LeTrai + h.RongHinh / 2, yb = h.ViTriTen?.Y ?? h.Y - h.LeDuoi - 2;
            double co = 3.5;
            double w = DoDacChu.ChieuRong(h.Ten, co, dam: true);
            _g.TenHinh(h.Ten, "TỶ LỆ 1:" + h.TyLe, xm, yb, co, 2.5, lop: "KC-CHU");
            var hop = new Hop(xm - w / 2, yb - ToGiay.CaoTenHinh(co, 2.5), xm + w / 2, yb + 1);
            _daDat.Add(new Hop(hop.XMin * _s, hop.YMin * _s, hop.XMax * _s, hop.YMax * _s));
        }

        // ───────────────────────────── tiện ích vẽ trong hình (toạ độ cục bộ, mm thật) ─────────────────────────────

        protected void Duong(string lop, double u1, double v1, double u2, double v2, string? nhom = null) => _to.Them(new DuongThang(lop, M(u1, v1), M(u2, v2)) { Nhom = nhom });
        protected void Da(string lop, IEnumerable<(double U, double V)> d, bool kin = true) => _to.Them(new DaTuyen(lop, d.Select(p => M(p.U, p.V)), kin));
        protected void ChuNhat(string lop, double u0, double v0, double u1, double v1) => Da(lop, new[] { (u0, v0), (u1, v0), (u1, v1), (u0, v1) });
        protected void To(string lop, IEnumerable<(double U, double V)> d, MauToMau mau, double buocGiay = 1.2)
        {
            var bien = d.Select(p => M(p.U, p.V)).ToList();
            var h = Hop.BaoQuanh(bien);
            if (h.Rong < 0.15 * _s || h.Cao < 0.15 * _s) return;
            _to.Them(new ToMau(lop, bien, mau) { TyLeMau = buocGiay * _s });
        }
        protected void ToChuNhat(string lop, double u0, double v0, double u1, double v1, MauToMau mau, double buocGiay = 1.2) =>
            To(lop, new[] { (u0, v0), (u1, v0), (u1, v1), (u0, v1) }, mau, buocGiay);
        protected void Tron(string lop, double u, double v, double rMm) => _to.Them(new DuongTron(lop, M(u, v), rMm * K));
        /// <summary>Chấm tròn đặc (thanh thép cắt ngang) bán kính thật r, tối thiểu 0,35 mm giấy.</summary>
        protected void Cham(string lop, double u, double v, double rMm)
        {
            double r = Math.Max(rMm * K, 0.35 * _s);
            var p = M(u, v);
            var ds = Enumerable.Range(0, 12).Select(i => new Diem(p.X + r * Math.Cos(i * Math.PI / 6), p.Y + r * Math.Sin(i * Math.PI / 6))).ToList();
            _to.Them(new ToMau(lop, ds, MauToMau.Dac));
        }
        /// <summary>Chữ thập đánh dấu (bu lông trên mặt bằng).</summary>
        protected void BuLong(string lop, double u, double v, double d)
        {
            Tron(lop, u, v, d / 2 + 3);
            double l = Math.Max(d, 1.2 * _h.TyLe);
            Duong(lop, u - l, v, u + l, v); Duong(lop, u, v - l, u, v + l);
        }

        protected bool Chu(string nd, double u, double v, double co = 2.0, CanLe cl = CanLe.TraiGiua, double goc = 0, string kieu = "NX_CHU", string lop = "KC-CHU", bool batBuoc = true)
        {
            var goc0 = M(u, v);
            Chu? dau = null;
            foreach (var (dx, dy) in new[] { (0.0, 0.0), (0, 2.5), (0, -2.5), (0, 5.0), (0, -5.0), (3.0, 0), (-3.0, 0), (0, 7.5), (0, -7.5), (6, 0), (-6, 0) })
            {
                var c = new Chu { Lop = lop, NoiDung = nd, ViTri = new Diem(goc0.X + G(dx), goc0.Y + G(dy)), ChieuCao = G(co), CanLe = cl, Goc = goc, KieuChu = kieu };
                dau ??= c;
                var h = DoDacChu.HopBao(c);
                if (_daDat.Any(o => o.Cat(h.No(0.3 * _s)))) continue;
                Them(c); return true;
            }
            if (batBuoc) Them(dau!);
            return false;
        }

        protected readonly List<(string Nd, double U, double V)> _gc = new();
        protected readonly List<(Diem A, Diem B)> _dan = new();
        protected void GhiChu(string nd, double u, double v) => _gc.Add((nd, u, v));
        /// <summary>Ghi chú có đường dẫn: chữ đặt ở cột tại hoành độ cục bộ uCot, xếp theo cao độ đích.</summary>
        protected void VeGhiChu(double uCot, double vMin, double vMax, double rongChu = 48)
        {
            if (_gc.Count == 0) return;
            double co = _theoO ? 2.5 : 2.0, dong = co * DoDacChu.BuocDong * _s;
            var ds = _gc.OrderBy(g => g.V).ToList();
            var dongs = ds.Select(g => ToGiay.NgatGon(g.Nd, rongChu, co)).ToList();
            var cao = dongs.Select(d => d.Count * dong + 1.4 * _s).ToList();
            var pCot = M(uCot, 0);
            double xKhuyu = pCot.X - 4 * _s, xChu = pCot.X;
            var tam = new List<double>();
            double day = M(0, vMin).Y;
            for (int i = 0; i < ds.Count; i++)
            {
                double muon = M(ds[i].U, ds[i].V).Y;
                double t = i == 0 ? Math.Max(muon, day + cao[0] / 2) : Math.Max(muon, tam[i - 1] + cao[i - 1] / 2 + cao[i] / 2);
                tam.Add(t);
            }
            double dinh = M(0, vMax).Y + 6 * _s;
            if (tam.Count > 0 && tam[tam.Count - 1] + cao[cao.Count - 1] / 2 > dinh)
            {
                double d = tam[tam.Count - 1] + cao[cao.Count - 1] / 2 - dinh;
                for (int i = 0; i < tam.Count; i++) tam[i] -= d;
                for (int i = 1; i < tam.Count; i++) if (tam[i] - tam[i - 1] < (cao[i] + cao[i - 1]) / 2) tam[i] = tam[i - 1] + (cao[i] + cao[i - 1]) / 2;
            }
            for (int i = 0; i < ds.Count; i++)
            {
                string nhom = $"GC-{_h.Ten}-{_h.X:0}-{i}";
                double yTren = tam[i] + (dongs[i].Count - 1) * dong / 2;
                for (int k = 0; k < dongs[i].Count; k++)
                    Them(new Chu { Lop = "KC-GHICHU", NoiDung = dongs[i][k], ViTri = new Diem(xChu, yTren - k * dong), ChieuCao = G(co), CanLe = CanLe.TraiGiua, Nhom = nhom });
                var dich = M(ds[i].U, ds[i].V);
                _to.Them(new DuongThang("KC-GHICHU", new Diem(xChu - 0.8 * _s, yTren), new Diem(xKhuyu, yTren)) { Nhom = nhom });
                _to.Them(new DuongThang("KC-GHICHU", new Diem(xKhuyu, yTren), dich) { Nhom = nhom });
                _dan.Add((new Diem(xKhuyu, yTren), dich)); _dan.Add((new Diem(xChu, yTren), new Diem(xKhuyu, yTren)));
                if (_theoO) _to.Them(new ToMau("KC-GHICHU", Enumerable.Range(0, 10).Select(k => new Diem(dich.X + 0.45 * _s * Math.Cos(k * Math.PI / 5), dich.Y + 0.45 * _s * Math.Sin(k * Math.PI / 5))).ToList(), MauToMau.Dac) { Nhom = nhom });
                else _to.Them(new DuongTron("KC-GHICHU", dich, 0.35 * _s) { Nhom = nhom });
            }
            _gc.Clear();
        }

        /// <summary>Mốc cao độ: tam giác tại (u, v), chữ bên trái mốc (đặt tại uChu).</summary>
        protected void MocCaoDo(double u, double v, string nhan, double uChu)
        {
            string nhom = $"CD-{_h.Ten}-{_h.X:0}-{v:0}";
            var p = M(u, v); var q = M(uChu, v);
            double h = 1.6 * _s, b = 1.1 * _s;
            _to.Them(new DuongThang("KC-COTCAO-DAN", new Diem(q.X, p.Y), p) { Nhom = nhom });
            _dan.Add((new Diem(q.X, p.Y), p));
            _to.Them(new DaTuyen("KC-COTCAO", new[] { q, new Diem(q.X - b, q.Y + h), new Diem(q.X + b, q.Y + h) }, true) { Nhom = nhom });
            var c = new Chu { Lop = "KC-COTCAO", NoiDung = nhan, ViTri = new Diem(q.X - b - 0.8 * _s, q.Y + h), ChieuCao = G(2.0), CanLe = CanLe.PhaiDuoi, Nhom = nhom };
            Them(c);
        }

        /// <summary>Chuỗi kích thước trong hình (toạ độ cục bộ), ghi giá trị thật hoặc chữ riêng.</summary>
        protected void KichThuoc(bool ngang, List<double> diem, double viTri, Func<int, double, double, string?>? nhan = null)
        {
            if (diem.Distinct().Count() < 2) return;
            var dsModel = diem.Select(d => ngang ? M(d, 0).X : M(0, d).Y).ToList();
            double vt = ngang ? M(0, viTri).Y : M(viTri, 0).X;
            var dsGoc = diem.Distinct().OrderBy(x => x).ToList();
            Func<int, double, double, string?>? n2 = nhan == null ? null : (i, a, b) => nhan(i, dsGoc[Math.Min(i, dsGoc.Count - 1)], dsGoc[Math.Min(i + 1, dsGoc.Count - 1)]);
            Phia phia;
            if (ngang) phia = viTri > _h.V0 + (_h.V1 - _h.V0) / 2 ? Phia.Tren : Phia.Duoi;
            else phia = viTri < _h.U0 + (_h.U1 - _h.U0) / 2 ? Phia.Trai : Phia.Phai;
            ChuoiKichThuoc(phia, dsModel, vt, 1 / K, n2);
        }

        /// <summary>Đầu trục (vòng tròn + tên) tại (u, v) cục bộ, đường trục nét chấm gạch đến (u, vDen).</summary>
        protected void DauTruc(double u, double v, string ten, double vDen, bool ngang = false)
        {
            double r = _c.DauTruc.BanKinh * _s;
            var tam = M(u, v);
            if (!ngang) { Duong("KT-TRUC", u, vDen, u, v + (vDen > v ? 1 : -1) * r / K); }
            else { Duong("KT-TRUC", vDen, v, u + (vDen > u ? 1 : -1) * r / K, v); }
            VeVongTruc(tam, ten, r, ngang ? (vDen > u ? -90 : 90) : vDen > v ? 0 : 180);
        }

        /// <summary>Vòng tròn số chi tiết cạnh điểm đích (u, v), ghi tờ dẫn chiếu dưới gạch ngang.</summary>
        protected void KyHieuCT(int so, double u, double v, string to = "--")
        {
            var dich = M(u, v);
            double r = 3.2 * _s;
            string nhom = $"KHCT-{_h.X:0}-{so}";
            foreach (var kc in new[] { 8.0, 11.0, 14.0, 18.0, 24.0 })
                foreach (var (dx, dy) in new[] { (-1.0, 1.0), (1.0, 1.0), (-1.0, -1.0), (1.0, -1.0), (0.0, 1.0), (0.0, -1.0) })
                {
                    double l = Math.Sqrt(dx * dx + dy * dy);
                    var tam = new Diem(dich.X + dx / l * kc * _s, dich.Y + dy / l * kc * _s);
                    var hop = new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r);
                    var mep = new Diem(tam.X - dx / l * r, tam.Y - dy / l * r);
                    if (_daDat.Any(o => o.Cat(hop.No(0.5 * _s)) || o.No(0.3 * _s).CatDoan(dich, mep))) continue;
                    if (_dan.Any(d => hop.No(0.5 * _s).CatDoan(d.A, d.B))) continue;
                    _to.Them(new DuongTron("KC-CHITIET", tam, r) { Nhom = nhom });
                    _to.Them(new DuongThang("KC-CHITIET", new Diem(tam.X - r, tam.Y), new Diem(tam.X + r, tam.Y)) { Nhom = nhom });
                    _to.Them(new DuongThang("KC-CHITIET", dich, mep) { Nhom = nhom });
                    _to.Them(new DuongTron("KC-CHITIET", dich, 0.4 * _s) { Nhom = nhom });
                    _to.Them(new Chu { Lop = "KC-CHITIET", NoiDung = so.ToString(), ViTri = new Diem(tam.X, tam.Y + 1.5 * _s), ChieuCao = G(2.2), CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Nhom = nhom });
                    _to.Them(new Chu { Lop = "KC-CHITIET", NoiDung = to.Contains("KC-") ? to.Substring(to.LastIndexOf("KC-", StringComparison.Ordinal)) : to, ViTri = new Diem(tam.X, tam.Y - 1.5 * _s), ChieuCao = G(1.8), CanLe = CanLe.Giua, Nhom = nhom });
                    _daDat.Add(hop);
                    return;
                }
        }

        /// <summary>Hình "mặt bích" nhìn chính diện: bản bích (rộng b + 40), tiết diện chữ I phía sau (nét mảnh), lỗ bu lông theo hàng
        /// (hai dãy cách nhau g), kích thước hàng / dãy, ghi chú bản + bu lông. hang: cao độ hàng tính từ mặt trên tiết diện (âm xuống dưới).</summary>
        protected Hinh HinhMatBich(string ten, int tl, TietDienKc td, double hv, double tren, double duoi, IReadOnlyList<double> hang, double d, double t, string macBuLong)
        {
            double W = CauTaoLienKetKc.RongBanBich(td.B), g = CauTaoLienKetKc.KhoangCachDay(td.B);
            double vT = tren, vB = -hv - duoi;
            var h = new Hinh { Ten = ten, TyLe = tl, U0 = -W / 2 - 160, U1 = W / 2 + 60, V0 = vB - 150, V1 = vT + 60, LeTrai = 10, LePhai = 46, LeDuoi = 12, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-BANMA", -W / 2, vB, W / 2, vT);
                // Tiết diện I phía sau bản bích
                ChuNhat("KC-KEO", -td.B / 2, -td.Tf, td.B / 2, 0);
                ChuNhat("KC-KEO", -td.B / 2, -hv, td.B / 2, -hv + td.Tf);
                ChuNhat("KC-KEO", -td.Tw / 2, -hv + td.Tf, td.Tw / 2, -td.Tf);
                foreach (var v in hang)
                    foreach (var u in new[] { -g / 2, g / 2 })
                    {
                        Tron("KC-BULONG", u, v, d / 2 + 1);
                        Tron("KC-BULONG", u, v, 0.95 * d);
                        Duong("KT-TRUC", u - 1.3 * d, v, u + 1.3 * d, v);
                        Duong("KT-TRUC", u, v - 1.3 * d, u, v + 1.3 * d);
                    }
                Duong("KT-TRUC", 0, vB - 40, 0, vT + 40);
                int n = 2 * hang.Count;
                GhiChu($"Bản bích PL{t:0}x{W:0}x{vT - vB:0}", W / 2, vB + 25);
                GhiChu($"{n}M{d:0} ({macBuLong}), lỗ Φ{d + 2:0}", g / 2, hang[0]);
                GhiChu($"Cánh {td.B:0}x{td.Tf:0}, bụng {td.Tw:0} (tiết diện {td.Ten})", td.B / 2, -td.Tf / 2);
                VeGhiChu(W / 2 + 160, vB, vT, 40);
                KichThuoc(false, hang.Concat(new[] { vT, vB }).Distinct().ToList(), -W / 2 - 100);
                KichThuoc(true, new List<double> { -W / 2, -g / 2, g / 2, W / 2 }, vB - 90);
            };
            return h;
        }

        /// <summary>Bảng dựng sẵn (cột cuối giãn đủ bề rộng khung tên).</summary>
        protected BangChuanBi Bang(string tieuDe, double[] rongCot, bool[] canGiua, IEnumerable<string[]> hang, bool coTieuDe = true, double? hHang = null)
        {
            var b = new BangChuanBi { TieuDe = tieuDe, CoHangTieuDe = coTieuDe, HHang = hHang };
            for (int i = 0; i < rongCot.Length; i++) b.Cot.Add(new CotBang(rongCot[i], canGiua[i]));
            b.Hang.AddRange(hang);
            b.Cao = new ToGiay(new ToBanVe(), _c).DoCaoBang(b.Cot, b.Hang, hHang ?? (tieuDe == "GHI CHÚ" ? 5.5 : 7));
            return b;
        }

        /// <summary>Hình là một bảng đặt trong vùng hình (tờ thống kê): bề rộng, chiều cao theo bảng (mm giấy).</summary>
        protected Hinh HinhBang(BangChuanBi b)
        {
            var h = new Hinh { Ten = b.TieuDe, TyLe = 1, LaBang = true, U0 = 0, U1 = b.Rong, V0 = 0, V1 = b.Cao, LeTrai = 0, LePhai = 0, LeDuoi = 0, LeTren = 4 };
            h.Ve = hh => _g.VeBang(b.TieuDe, hh.X, hh.Y + b.Cao, b.Cot, b.Hang, b.CoHangTieuDe, b.HHang ?? 7, b.VeO);
            return h;
        }

        protected BangChuanBi BangGhiChu(IEnumerable<string> dong)
        {
            double W = _c.KhungTen.Rong;
            int i = 0;
            return Bang("GHI CHÚ", new[] { 8, W - 8 }, new[] { true, false }, dong.Select(d => new[] { (++i).ToString(), d }), coTieuDe: false, hHang: 5.5);
        }
    }
}
