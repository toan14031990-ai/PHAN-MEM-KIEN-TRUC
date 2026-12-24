using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ "CHI TIẾT CẦU THANG": mặt bằng thang phóng to (tầng chân, sàn trên), mặt cắt dọc thang A-A, chi tiết bậc điển hình,
    /// chi tiết lan can – tay vịn – liên kết; thang thép thêm chi tiết liên kết cốn thang và bậc thép chống trượt; bảng thông số,
    /// bảng kiểm tra, bảng thống kê bậc. Mỗi hình có tỷ lệ riêng; mọi số liệu đọc từ cùng mô hình cầu thang như mặt bằng các tầng.</summary>
    public sealed partial class ChiTietCauThang : MatBangCoSo
    {
        public const string TenBanVe = "CHI TIẾT CẦU THANG";
        private readonly List<CauThangDinhVi> _ds;
        private readonly Dictionary<string, string> _toLienQuan;
        private CauThangDinhVi T => _ds[0];

        /// <param name="ma">Mã thang (T1…). Thang văn phòng nhiều tầng: gồm mọi đợt cùng mã.</param>
        /// <param name="toLienQuan">Tên → ký hiệu tờ liên quan để ghi dẫn chiếu (vd "MB tầng 1" → "NX03-KT-03").</param>
        public ChiTietCauThang(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, string ma, Dictionary<string, string>? toLienQuan = null) : base(m, c, tc)
        {
            _ds = m.KienTruc.CauThang.Where(x => x.Ma == ma).OrderBy(x => x.ZChan).ToList();
            if (_ds.Count == 0) throw new ArgumentException($"Không có cầu thang mã {ma}.");
            _toLienQuan = toLienQuan ?? new();
        }

        public static string TenTo(string ma) => $"{TenBanVe} {ma}";
        protected override string TieuDeTo => TenTo(T.Ma);
        protected override bool CoKhoGon => true;
        protected override string KyHieuTo() => _tc.KyHieu ?? (string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.MaHoSo) ? "" : _m.CongTrinh.ThongTin.MaHoSo + "-") + "KT-CT-" + T.Ma;
        protected override string? TyLeKhungTen => "NHƯ HÌNH";
        protected override Hop HopNha => new(0, 0, 1, 1);
        protected override double Chan(Phia phia, double s) => 0;
        protected override void VeNoiDung() { }

        private bool Thep => T.VatLieu != VatLieuCauThang.Btct;
        private static string So(double v, string f = "0.#") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        private static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);

        // ───────────────────────────── bố cục nhiều hình ─────────────────────────────

        /// <summary>Một hình trên tờ: phạm vi cục bộ (mm thật), tỷ lệ, lề chú thích (mm giấy), hàm vẽ.</summary>
        private sealed class Hinh
        {
            public string Ten = "";
            public double TyLe;
            public double U0, V0, U1, V1;
            public double LeTrai = 12, LePhai = 12, LeDuoi = 14, LeTren = 6;
            public double CoTen = 3.5;
            public Action<Hinh> Ve = _ => { };
            /// <summary>Gốc giấy (mm) của điểm cục bộ (U0, V0) sau khi xếp.</summary>
            public double X, Y;
            /// <summary>Tim và mép trên tên hình (mm giấy) khi trình bày theo ô; null: ngay dưới hình.</summary>
            public (double X, double Y)? ViTriTen;
            public double RongHinh => (U1 - U0) / TyLe + LeTrai + LePhai;
            /// <summary>Bề rộng chiếm chỗ: không nhỏ hơn tên hình để tên hai hình cạnh nhau không chồng.</summary>
            public double Rong => Math.Max(RongHinh, DoDacChu.ChieuRong(Ten, CoTen, dam: true) + 4);
            public double Cao => (V1 - V0) / TyLe + LeDuoi + LeTren + ChoTen;
            public double ChoTen => 3.5 + ToGiay.CaoTenHinh(CoTen, 2.5);
        }

        private Hinh _h = null!;
        /// <summary>Toạ độ cục bộ (mm thật) của hình đang vẽ → toạ độ mô hình của tờ.</summary>
        private Diem M(double u, double v) => _to.TuGiay(_h.X + (u - _h.U0) / _h.TyLe, _h.Y + (v - _h.V0) / _h.TyLe);
        private Diem M(Diem2 p) => M(p.X, p.Y);
        /// <summary>Đơn vị mô hình trên 1 mm thật của hình đang vẽ.</summary>
        private double K => _s / _h.TyLe;
        /// <summary>Cỡ chữ mm giấy (đã đổi theo khổ) → đơn vị mô hình.</summary>
        private double GChu(double mm) => _c.Co(mm) * _s;
        private double G(double mmGiay) => mmGiay * _s;

        /// <summary>Các bộ tỷ lệ thử dần: mặt bằng, mặt cắt, chi tiết.</summary>
        private (int, int, int)[] BoTyLe => new[] { (25, 25, 10), (50, 25, 10), (50, 50, 10), (50, 50, 20), (100, 50, 20), (100, 100, 25), (200, 150, 25), (200, 200, 25) }
            .Select(t => (_c.Quy(t.Item1), _c.Quy(t.Item2), _c.Quy(t.Item3))).ToArray();

        public override ToBanVe Tao()
        {
            if (TaoTheoO(true) is { } dep) return dep[0];
            _theoO = false;
            var (rong, cao) = _c.LayKhoGiay(_tc.KhoGiay);
            var bangs = ChuanBiBang();
            var le = _c.Le;
            double x0 = le.Trai + KhoangHo, y0 = le.Duoi + KhoangHo, x1 = rong - le.Phai - 2 * KhoangHo - _c.KhungTen.Rong, y1 = cao - le.Tren - KhoangHo;

            // Thử tỷ lệ hình chính 1:50 → 1:100; chi tiết 1:10 → 1:20.
            List<Hinh>? chon = null; int tyLeChinh = _c.Quy(50);
            foreach (var (tm, tc, tct) in BoTyLe)
            {
                var ds = TaoHinh(tm, tc, tct);
                if (Xep(ds, x0, y0, x1, y1)) { chon = ds; tyLeChinh = tc; break; }
            }
            string? ghiChu = null;
            if (chon == null)
            {
                (tyLeChinh, _, var tyLeCt) = (_c.Quy(100), 0, _c.Quy(25));
                chon = TaoHinh(tyLeChinh, tyLeChinh, tyLeCt);
                Xep(chon, x0, y0, x1, y1, epBuoc: true);
                ghiChu = $"Tờ chi tiết thang {T.Ma} không vừa khổ {_tc.KhoGiay}; chọn khổ lớn hơn (--kho A0).";
            }
            _s = tyLeChinh;
            _to = new ToBanVe { Ten = TieuDeTo, KhoGiay = _tc.KhoGiay, TyLe = tyLeChinh, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieuTo(), HeSoGiay = _c.HeSoGiay };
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
            return Xong(_to);
        }

        /// <summary>Như <see cref="Tao"/>, nhưng khi mọi hình không vừa một tờ (vd khổ A3) thì chia hình sang nhiều tờ cùng khổ
        /// (mỗi hình giữ nguyên, không cắt); các bảng thông số đặt ở tờ cuối.</summary>
        public List<ToBanVe> TaoNhieuTo()
        {
            if (TaoTheoO(false) is { } dep) return dep;
            _theoO = false;
            var (rong, cao) = _c.LayKhoGiay(_tc.KhoGiay);
            var le = _c.Le;
            double x0 = le.Trai + KhoangHo, y0 = le.Duoi + KhoangHo, x1 = rong - le.Phai - 2 * KhoangHo - _c.KhungTen.Rong, y1 = cao - le.Tren - KhoangHo;
            var bangs = ChuanBiBang();
            var nhomBang = ChiaCotBang(bangs, cao);
            var bo = BoTyLe;
            if (nhomBang.Count <= 1)
                for (int i0 = 0; i0 < 6; i0++)
                    if (Xep(TaoHinh(bo[i0].Item1, bo[i0].Item2, bo[i0].Item3), x0, y0, x1, y1)) return new List<ToBanVe> { Tao() };

            // Chọn bộ tỷ lệ lớn nhất mà từng hình riêng lẻ vừa một tờ, rồi chia trang tham lam theo thứ tự; bảng chia theo cột.
            List<Hinh>? chon = null; int tyLe = _c.Quy(100);
            foreach (var (tm, tc, tct) in bo)
            {
                var ds = TaoHinh(tm, tc, tct);
                if (ds.All(h => Xep(new List<Hinh> { h }, x0, y0, x1, y1))) { chon = ds; tyLe = tc; break; }
            }
            if (chon == null) return new List<ToBanVe> { Tao() };
            var trang = new List<List<Hinh>>();
            int i = 0;
            while (i < chon.Count)
            {
                var tr = new List<Hinh> { chon[i++] };
                while (i < chon.Count && Xep(tr.Concat(new[] { chon[i] }).ToList(), x0, y0, x1, y1)) tr.Add(chon[i++]);
                trang.Add(tr);
            }
            while (trang.Count < nhomBang.Count) trang.Add(new List<Hinh>());
            var kq = new List<ToBanVe>();
            for (int k = 0; k < trang.Count; k++)
            {
                if (trang[k].Count > 0) Xep(trang[k], x0, y0, x1, y1);
                _daDat.Clear(); _dan.Clear(); _gc.Clear();
                _s = tyLe;
                _to = new ToBanVe { Ten = trang.Count == 1 ? TieuDeTo : $"{TieuDeTo} (TỜ {k + 1}/{trang.Count})", KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieuTo(), GocGiay = new Diem(0, 0), HeSoGiay = _c.HeSoGiay };
                _g = new ToGiay(_to, _c);
                _g.VeKhung();
                foreach (var h in trang[k]) { _h = h; h.Ve(h); VeTenHinh(h); }
                // Bảng: nhóm cuối về tờ cuối, các nhóm trước lùi dần lên các tờ trước.
                int ib = k - (trang.Count - nhomBang.Count);
                VeBangVaKhungTen(ib >= 0 && ib < nhomBang.Count ? nhomBang[ib] : new List<BangChuanBi>(), true);
                kq.Add(Xong(_to));
            }
            return kq;
        }

        /// <summary>Xếp các hình theo hàng (trái → phải, trên → dưới), mỗi hàng căn đáy theo hình cao nhất.</summary>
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
                    h.Y = y - hMax + h.ChoTen + h.LeDuoi + (hMax - h.Cao);
                    x += h.Rong + Math.Max(6, du);
                }
                y -= hMax + 6;
                if (!epBuoc && (w > x1 - x0 + 1e-6 || y < y0 - 6)) return false;
            }
            return true;
        }

        private void VeTenHinh(Hinh h)
        {
            var (xm, yb) = h.ViTriTen ?? (h.X - h.LeTrai + h.RongHinh / 2, h.Y - h.LeDuoi - 2);
            double co = h.CoTen;
            double w = DoDacChu.ChieuRong(h.Ten, co, dam: true);
            _g.TenHinh(h.Ten, "TỶ LỆ 1:" + Math.Round(h.TyLe / _c.HeSoGiay), xm, yb, co, 2.5);
            var hop = new Hop(xm - w / 2, yb - ToGiay.CaoTenHinh(co, 2.5), xm + w / 2, yb + 1);
            _daDat.Add(new Hop(hop.XMin * _s, hop.YMin * _s, hop.XMax * _s, hop.YMax * _s));
        }

        private List<Hinh> TaoHinh(int tm, int tc, int tct)
        {
            var ds = new List<Hinh>();
            // Mặt bằng: tầng chân của mỗi đợt + sàn trên cùng.
            foreach (var ct in _ds) ds.Add(HinhMatBang(ct, true, tm));
            ds.Add(HinhMatBang(_ds[_ds.Count - 1], false, tm));
            ds.Add(HinhMatCat(tc));
            ds.Add(HinhBac(tct));
            ds.Add(HinhLanCan(tct));
            if (Thep) { ds.Add(HinhLienKet(tct)); ds.Add(HinhBacThep(tct)); }
            return ds;
        }

        // ───────────────────────────── tiện ích vẽ trong hình ─────────────────────────────

        private void Duong(string lop, double u1, double v1, double u2, double v2, string? nhom = null) => _to.Them(new DuongThang(lop, M(u1, v1), M(u2, v2)) { Nhom = nhom });
        private void Da(string lop, IEnumerable<(double U, double V)> d, bool kin = true) => _to.Them(new DaTuyen(lop, d.Select(p => M(p.U, p.V)), kin));
        private void ChuNhat(string lop, double u0, double v0, double u1, double v1) => Da(lop, new[] { (u0, v0), (u1, v0), (u1, v1), (u0, v1) });
        private void To(string lop, IEnumerable<(double U, double V)> d, MauToMau mau, double buocGiay = 1.2)
        {
            var bien = d.Select(p => M(p.U, p.V)).ToList();
            var h = Hop.BaoQuanh(bien);
            if (h.Rong < 0.2 * _s || h.Cao < 0.2 * _s) return;
            _to.Them(new ToMau(lop, bien, mau) { TyLeMau = buocGiay * _s });
        }
        private void Tron(string lop, double u, double v, double rMm) => _to.Them(new DuongTron(lop, M(u, v), rMm * K));

        /// <summary>Chữ trong hình (cỡ mm giấy), thử vị trí lệch dần để không đè chữ đã đặt.</summary>
        private bool Chu(string nd, double u, double v, double co = 2.0, CanLe cl = CanLe.TraiGiua, double goc = 0, string kieu = "NX_CHU", string lop = "KT-CHU", bool batBuoc = true)
        {
            var goc0 = M(u, v);
            Chu? dau = null;
            foreach (var (dx, dy) in new[] { (0.0, 0.0), (0, 2.5), (0, -2.5), (0, 5.0), (0, -5.0), (3.0, 0), (-3.0, 0), (0, 7.5), (0, -7.5) })
            {
                var c = new Chu { Lop = lop, NoiDung = nd, ViTri = new Diem(goc0.X + G(dx), goc0.Y + G(dy)), ChieuCao = GChu(co), CanLe = cl, Goc = goc, KieuChu = kieu };
                dau ??= c;
                var h = DoDacChu.HopBao(c);
                if (_daDat.Any(o => o.Cat(h.No(0.3 * _s)))) continue;
                Them(c); return true;
            }
            if (batBuoc) Them(dau!);
            return false;
        }

        /// <summary>Ghi chú có đường dẫn: chữ đặt ở cột phải của hình, xếp theo thứ tự cao độ đích.</summary>
        private readonly List<(string Nd, double U, double V)> _gc = new();
        private readonly List<(Diem A, Diem B)> _dan = new();
        private void GhiChu(string nd, double u, double v) => _gc.Add((nd, u, v));
        private void VeGhiChu(double uCot, double vMin, double vMax, double? rong = null)
        {
            if (_gc.Count == 0) return;
            double co = _c.Co(2.0), dong = co * DoDacChu.BuocDong * _s;
            var ds = _gc.OrderBy(g => g.V).ToList();
            var dongs = ds.Select(g => ToGiay.NgatGon(g.Nd, rong ?? 24 * co, co)).ToList();
            var cao = dongs.Select(d => d.Count * dong + 1.4 * _s).ToList();
            var pCot = M(uCot, 0);
            double xKhuyu = pCot.X - 4 * _s, xChu = pCot.X;
            // Xếp từ dưới lên, giữ thứ tự để đường dẫn không cắt nhau.
            var tam = new List<double>();
            double day = M(0, vMin).Y;
            for (int i = 0; i < ds.Count; i++)
            {
                double muon = M(ds[i].U, ds[i].V).Y;
                double t = i == 0 ? Math.Max(muon, day + cao[0] / 2) : Math.Max(muon, tam[i - 1] + cao[i - 1] / 2 + cao[i] / 2);
                tam.Add(t);
            }
            // Dồn xuống nếu tràn quá đỉnh hình.
            double dinh = M(0, vMax).Y + 6 * _s;
            if (tam.Count > 0 && tam[tam.Count - 1] + cao[cao.Count - 1] / 2 > dinh)
            {
                double d = tam[tam.Count - 1] + cao[cao.Count - 1] / 2 - dinh;
                for (int i = 0; i < tam.Count; i++) tam[i] -= d;
                for (int i = 1; i < tam.Count; i++) if (tam[i] - tam[i - 1] < (cao[i] + cao[i - 1]) / 2) tam[i] = tam[i - 1] + (cao[i] + cao[i - 1]) / 2;
            }
            for (int i = 0; i < ds.Count; i++)
            {
                string nhom = $"GC-{_h.Ten}-{i}";
                double yTren = tam[i] + (dongs[i].Count - 1) * dong / 2;
                for (int k = 0; k < dongs[i].Count; k++)
                    Them(new Chu { Lop = "KT-GHICHU", NoiDung = dongs[i][k], ViTri = new Diem(xChu, yTren - k * dong), ChieuCao = GChu(co), CanLe = CanLe.TraiGiua, Nhom = nhom });
                var dich = M(ds[i].U, ds[i].V);
                _to.Them(new DuongThang("KT-GHICHU", new Diem(xChu - 0.8 * _s, yTren), new Diem(xKhuyu, yTren)) { Nhom = nhom });
                _to.Them(new DuongThang("KT-GHICHU", new Diem(xKhuyu, yTren), dich) { Nhom = nhom });
                _dan.Add((new Diem(xKhuyu, yTren), dich)); _dan.Add((new Diem(xChu, yTren), new Diem(xKhuyu, yTren)));
                _to.Them(new DuongTron("KT-GHICHU", dich, 0.35 * _s) { Nhom = nhom });
            }
            _gc.Clear();
        }

        /// <summary>Mốc cao độ: tam giác tại (u, v), chữ bên trái mốc.</summary>
        private void MocCaoDo(double u, double v, string nhan, double uChu)
        {
            string nhom = $"CD-{_h.Ten}-{v:0}";
            var p = M(u, v); var q = M(uChu, v);
            double h = 1.6 * _s, b = 1.1 * _s;
            _to.Them(new DuongThang("KT-COTCAO-DAN", new Diem(q.X, p.Y), p) { Nhom = nhom });
            _dan.Add((new Diem(q.X, p.Y), p));
            _to.Them(new DaTuyen("KT-COTCAO", new[] { q, new Diem(q.X - b, q.Y + h), new Diem(q.X + b, q.Y + h) }, true) { Nhom = nhom });
            var c = new Chu { Lop = "KT-COTCAO", NoiDung = nhan, ViTri = new Diem(q.X - b - 0.8 * _s, q.Y + h), ChieuCao = GChu(2.0), CanLe = CanLe.PhaiDuoi, Nhom = nhom };
            Them(c);
        }

        /// <summary>Một kích thước đứng đơn (toạ độ cục bộ) tại u, từ z0 đến z1.</summary>
        private void KichThuocDoc(double u, double z0, double z1) =>
            ChuoiKichThuoc(Phia.Trai, new List<double> { M(0, z0).Y, M(0, z1).Y }, M(u, 0).X, 1 / K, null);

        /// <summary>Chuỗi kích thước trong hình (toạ độ cục bộ), ghi giá trị thật hoặc chữ riêng.</summary>
        private void KichThuoc(bool ngang, List<double> diem, double viTri, Func<int, double, double, string?>? nhan = null)
        {
            var dsModel = diem.Select(d => ngang ? M(d, 0).X : M(0, d).Y).ToList();
            double vt = ngang ? M(0, viTri).Y : M(viTri, 0).X;
            var dsGoc = diem.OrderBy(x => x).ToList();
            Func<int, double, double, string?>? n2 = nhan == null ? null : (i, a, b) => nhan(i, dsGoc[Math.Min(i, dsGoc.Count - 1)], dsGoc[Math.Min(i + 1, dsGoc.Count - 1)]);
            var phia = ngang ? (viTri < diem.Min() ? Phia.Duoi : Phia.Tren) : (viTri < diem.Min() ? Phia.Trai : Phia.Phai);
            if (ngang && viTri > _h.V0 + (_h.V1 - _h.V0) / 2) phia = Phia.Tren;
            if (ngang && viTri <= _h.V0 + (_h.V1 - _h.V0) / 2) phia = Phia.Duoi;
            if (!ngang) phia = viTri < _h.U0 + (_h.U1 - _h.U0) / 2 ? Phia.Trai : Phia.Phai;
            ChuoiKichThuoc(phia, dsModel, vt, 1 / K, n2);
        }

        // ───────────────────────────── 1. mặt bằng thang ─────────────────────────────

        /// <summary>Một đoạn tường quanh buồng thang (toạ độ mặt bằng) cùng các cửa của tầng trên đoạn đó.</summary>
        private sealed class VachBuong
        {
            public TuongDinhVi W = null!;
            public double Ta, Tb;
            public List<CuaDinhVi> Cua = new();
            public IEnumerable<Diem2> Bao
            {
                get
                {
                    var n = W.PhapTuyenTrong * (W.Day / 2);
                    foreach (var t in new[] { Ta, Tb }) { yield return W.DiemTai(t) + n; yield return W.DiemTai(t) - n; }
                    foreach (var c in Cua.Where(c => c.LaCuaDi)) yield return c.Tam + PhiaCanh(c) * (c.Day / 2 + c.Rong);
                }
            }
        }

        private static Diem2 PhiaCanh(CuaDinhVi c) => c.PhapTuyenTrong * (c.HuongMo == HuongMoCua.RaNgoai ? -1 : 1);

        /// <summary>Vách xây của buồng thang và phần tường ngoài khép buồng thang, kèm cửa đi, cửa sổ ở tầng <paramref name="tang"/>.</summary>
        private List<VachBuong> CacVachBuong(BuongThangDinhVi b, int tang)
        {
            var kq = new List<VachBuong>();
            foreach (var w in _m.KienTruc.Tuong.Where(w => w.CoTang(tang)))
            {
                bool vt = w.Ma.StartsWith($"VT-{b.Ma}-", StringComparison.Ordinal);
                if (!vt && w.Loai != LoaiTuong.BaoChe) continue;
                double ta = 0, tb = w.ChieuDai;
                if (!vt)
                {
                    // Tường ngoài: phần giáp buồng thang, kéo thêm 150 mỗi đầu để thấy tường chạy tiếp.
                    double a = w.Ngang ? b.X0 : b.Y0, e = w.Ngang ? b.X1 : b.Y1, xa = w.Ngang ? w.Dau.Y : w.Dau.X;
                    if (Math.Min(Math.Abs(xa - (w.Ngang ? b.Y0 : b.X0)), Math.Abs(xa - (w.Ngang ? b.Y1 : b.X1))) > w.Day + 50) continue;
                    double d0 = w.Ngang ? w.Dau.X : w.Dau.Y, d1 = w.Ngang ? w.Cuoi.X : w.Cuoi.Y, sg = d1 >= d0 ? 1 : -1;
                    double u = (a - 150 - d0) * sg, v = (e + 150 - d0) * sg;
                    ta = Math.Max(0, Math.Min(u, v)); tb = Math.Min(w.ChieuDai, Math.Max(u, v));
                    if (tb - ta < 100) continue;
                }
                kq.Add(new VachBuong { W = w, Ta = ta, Tb = tb, Cua = _m.KienTruc.Cua.Where(c => c.Tuong == w && c.Tang == tang && c.T > ta && c.T < tb && c.Loai is not (LoaiCua.Louver or LoaiCua.CuaTroi)).ToList() });
            }
            return kq;
        }

        private void VeVachBuong(List<VachBuong> ds)
        {
            // Cột nằm trong hoặc sát buồng thang.
            if (ds.Count > 0)
            {
                var p = ds.SelectMany(v => v.Bao).ToList();
                double x0 = p.Min(q => q.X), x1 = p.Max(q => q.X), y0 = p.Min(q => q.Y), y1 = p.Max(q => q.Y);
                foreach (var c in _m.Cot.Where(c => c.X > x0 && c.X < x1 && c.Y > y0 && c.Y < y1))
                {
                    double a = c.KichThuocX / 2, b = c.KichThuocY / 2;
                    var d = new List<(double, double)> { (c.X - a, c.Y - b), (c.X + a, c.Y - b), (c.X + a, c.Y + b), (c.X - a, c.Y + b) };
                    Da("KT-COT", d);
                    _to.Them(new ToMau("KT-MC-HATCH", d.Select(q => M(q.Item1, q.Item2)).ToList(), MauToMau.BeTong) { TyLeMau = MauVatLieu.ChiTiet(_s) });
                }
            }
            foreach (var v in ds)
            {
                var w = v.W; var n = w.PhapTuyenTrong * (w.Day / 2);
                foreach (var (a0, b0) in TuongDinhVi.CacDoanDac(w.ChieuDai, v.Cua.Select(c => c.KhoangMo)))
                {
                    double a = Math.Max(a0, v.Ta), b = Math.Min(b0, v.Tb);
                    if (b <= a + 1) continue;
                    var bien = new[] { w.DiemTai(a) - n, w.DiemTai(b) - n, w.DiemTai(b) + n, w.DiemTai(a) + n }.Select(p => (p.X, p.Y)).ToList();
                    To("KT-TUONG-HATCH", bien, MauToMau.GachCheo);
                    Da("KT-TUONG", bien);
                }
                foreach (var c in v.Cua)
                {
                    var u = c.Huong * (c.Rong / 2); var nc = c.PhapTuyenTrong * (c.Day / 2);
                    if (c.LaCuaDi)
                    {
                        // Cánh mở 90°, cung quét về mép kia của lỗ cửa.
                        var p = PhiaCanh(c); double r = c.Rong;
                        var bl = c.Tam + (c.BanLe == BanLeCua.Phai ? u : u * -1) + p * (c.Day / 2); var mo = c.Tam + (c.BanLe == BanLeCua.Phai ? u * -1 : u) + p * (c.Day / 2);
                        var dau = (mo - bl).DonVi;
                        var canh = bl + p * r;
                        Da("KT-CUA", new[] { bl, canh, canh + dau * 50, bl + dau * 50 }.Select(q => (q.X, q.Y)));
                        double g0 = Math.Atan2(dau.Y, dau.X) * 180 / Math.PI, g1 = Math.Atan2(p.Y, p.X) * 180 / Math.PI;
                        double d = (g1 - g0 + 540) % 360 - 180; if (d < 0) (g0, g1) = (g1, g0);
                        _to.Them(new CungTron("KT-CUA", M(bl), r * K, (g0 + 360) % 360, (g1 + 360) % 360));
                    }
                    else
                    {
                        Da("KT-CUA-SO", new[] { c.Tam - u - nc, c.Tam + u - nc, c.Tam + u + nc, c.Tam - u + nc }.Select(q => (q.X, q.Y)));
                        _to.Them(new DuongThang("KT-CUA-SO", M(c.Tam - u), M(c.Tam + u)));
                    }
                    // Mã cửa: phía không có cánh mở, cửa sổ ghi phía ngoài nhà.
                    var ra = c.LaCuaDi ? PhiaCanh(c) * -1 : c.PhapTuyenTrong * -1;
                    var vt = M(c.Tam + ra * (c.Day / 2 + (Math.Abs(ra.X) > 0.5 ? 5 : 2.6) / K * _s));
                    Them(new Chu { Lop = MatBangKienTruc.LopMaCua, NoiDung = c.Ma, ViTri = vt, ChieuCao = GChu(2.0), CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
                }
            }
        }

        private Hinh HinhMatBang(CauThangDinhVi ct, bool tangChan, double tl)
        {
            var hop = ct.HopBao;
            double du = 600;
            int tang = ct.TrongVanPhong ? 1 : tangChan ? ct.TangChan : ct.TangDinh;
            var buong = ct.TrongVanPhong ? null : _m.KienTruc.NhieuTang?.Buong.FirstOrDefault(b => b.Ma == ct.Ma);
            var vach = buong == null ? new List<VachBuong>() : CacVachBuong(buong, tang);
            if (buong != null)
            {
                // Hình bao cả vách buồng thang và cánh cửa mở ra ngoài.
                var xs = vach.SelectMany(v => v.Bao).ToList();
                hop = (Math.Min(hop.X0, xs.Min(p => p.X)), Math.Min(hop.Y0, xs.Min(p => p.Y)), Math.Max(hop.X1, xs.Max(p => p.X)), Math.Max(hop.Y1, xs.Max(p => p.Y)));
            }
            // Thang không có buồng: ký hiệu cắt A nằm giữa thang và chuỗi kích thước, đầu chân thang chừa thêm chỗ cho chữ LÊN.
            double doiA = _theoO && vach.Count == 0 ? 9 : 0, choTrai = ct.U.X > 0.5 ? doiA : ct.U.X < -0.5 ? doiA / 4 : 0, choDuoi = ct.U.Y > 0.5 ? doiA : ct.U.Y < -0.5 ? doiA / 4 : 0;
            var h = new Hinh
            {
                TyLe = tl, U0 = hop.X0 - du, V0 = hop.Y0 - du, U1 = hop.X1 + (buong != null ? 200 : du), V1 = hop.Y1 + (buong != null ? 100 : du), LeTrai = 18 + choTrai, LePhai = _theoO ? 12 : 18, LeDuoi = 18 + choDuoi, LeTren = _theoO ? 5 : 10,
                Ten = (ct.TrongVanPhong ? $"MẶT BẰNG THANG {ct.Ma} – TẦNG {(tangChan ? ct.TangChan : ct.TangDinh)}" : tangChan ? (ct.ZChan > 1 ? $"MẶT BẰNG THANG {ct.Ma} – SÀN {CaoDo(ct.ZChan)}" : $"MẶT BẰNG THANG {ct.Ma} – CHÂN THANG") : $"MẶT BẰNG THANG {ct.Ma} – SÀN ĐẾN {CaoDo(ct.ZDinh)}"),
            };
            h.Ve = hh =>
            {
                VeVachBuong(vach);
                var ht = new HinhThang(_to, p => M(p), _s, _daDat, _c.Co);
                // Ô thang văn phòng: mép tường quanh ô (nét mảnh) để thấy chỗ đặt thang.
                if (ct.TrongVanPhong && ct.OThang < _m.KienTruc.OThang.Count && _m.KienTruc.OThang[ct.OThang] is ThangDinhVi o)
                    Da("KT-TUONG", new[] { (o.X0, o.Y0), (o.X1, o.Y0), (o.X1, o.Y1), (o.X0, o.Y1) });
                // Mép sàn tầng trên (lỗ thang) và sàn đến.
                foreach (var cn in ct.ChieuNghi.Where(c => c.LaChieuToi && ct.TrongVanPhong && !tangChan))
                    Da(HinhThang.Lop, cn.Bien.Select(p => (p.X, p.Y)));
                // Kích thước: theo hướng vế (s) và ngang vế (t), quy về X/Y toàn cục.
                bool sTheoX = Math.Abs(ct.U.X) > 0.5;
                var ngang = new List<double>(); var doc = new List<double>();
                foreach (var v in ct.Ve.Where(v => !v.Xoan)) { foreach (var p in v.Bien) { ngang.Add(Math.Round(p.X)); doc.Add(Math.Round(p.Y)); } }
                foreach (var c in ct.ChieuNghi.Where(c => !(c.LaChieuToi && ct.TrongVanPhong))) foreach (var p in c.Bien) { ngang.Add(Math.Round(p.X)); doc.Add(Math.Round(p.Y)); }
                if (ngang.Count >= 2)
                {
                    var nx = ngang.Distinct().OrderBy(x => x).ToList(); var ny = doc.Distinct().OrderBy(x => x).ToList();
                    Func<int, double, double, string?> NhanVe(bool theoX) => (i, a, b) =>
                    {
                        foreach (var v in ct.Ve.Where(v => !v.Xoan && v.TheoS == (sTheoX == theoX)))
                        {
                            var xs = v.Bien.Select(p => theoX ? p.X : p.Y).ToList();
                            if (Math.Abs(xs.Min() - a) < 1 && Math.Abs(xs.Max() - b) < 1 && v.SoBac > 1) return $"{v.SoBac - 1}×{So(ct.B)}={So((v.SoBac - 1) * ct.B, "0")}";
                        }
                        return null;
                    };
                    // Chừa chỗ cho mã cửa ghi sát mép ngoài vách, ở mọi tỷ lệ.
                    double vK = Math.Min(hh.V0 + 150, hop.Y0 - (10 + choDuoi) * hh.TyLe), uK = Math.Min(hh.U0 + 150, hop.X0 - (10 + choTrai) * hh.TyLe);
                    double vTong = Math.Min(hh.V0 - 6 * hh.TyLe, vK - 9 * hh.TyLe), uTong = Math.Min(hh.U0 - 6 * hh.TyLe, uK - 9 * hh.TyLe);
                    KichThuoc(true, nx, vK, NhanVe(true));
                    if (nx.Count > 2) KichThuoc(true, new List<double> { nx.First(), nx.Last() }, vTong);
                    KichThuoc(false, ny, uK, NhanVe(false));
                    if (ny.Count > 2) KichThuoc(false, new List<double> { ny.First(), ny.Last() }, uTong);
                }
                // Ký hiệu mặt cắt A-A trên mặt bằng tầng chân (vẽ trước để mã thang tránh chữ A).
                if (tangChan && ct == _ds[0] && ct.Ve.Count > 0)
                {
                    double tc = ct.Ve[0].Xoan ? 0 : (ct.Ve[0].T0 + ct.Ve[0].T1) / 2;
                    double sMin = ct.ChieuNghi.SelectMany(c => c.Bien).Concat(ct.Ve.SelectMany(v => v.Bien)).Min(p => (p - ct.Goc).Nhan(ct.U)) - 150;
                    double sMax = ct.ChieuNghi.SelectMany(c => c.Bien).Concat(ct.Ve.SelectMany(v => v.Bien)).Max(p => (p - ct.Goc).Nhan(ct.U)) + 150;
                    if (_theoO && vach.Count == 0 && !ct.Ve[0].Xoan) sMin = Math.Min(sMin, ((ct.Ve[0].CoBac[0].A + ct.Ve[0].CoBac[0].B) * 0.5 - ct.Goc).Nhan(ct.U) - 150 - 7 * hh.TyLe); // chừa chỗ cho chữ LÊN trước bậc đầu
                    if (vach.Count > 0) // ký hiệu cắt đặt ngoài vách buồng thang
                    {
                        var sv = vach.SelectMany(v => v.Bao).Select(p => (p - ct.Goc).Nhan(ct.U)).ToList();
                        sMin = Math.Min(sMin, sv.Min() - 50); sMax = Math.Max(sMax, sv.Max() + 50);
                    }
                    if (ct.Ve[0].Xoan) { sMin = -ct.R1 - 350; sMax = ct.R1 + 350; }
                    var a = ct.Ve[0].Xoan ? ct.Tam + ct.U * sMin : ct.P(sMin, tc);
                    var b = ct.Ve[0].Xoan ? ct.Tam + ct.U * sMax : ct.P(sMax, tc);
                    foreach (var (p, dau) in new[] { (a, true), (b, false) })
                    {
                        var u = ct.U * (dau ? -1 : 1);
                        var q = p + u * (2.5 * hh.TyLe);
                        _to.Them(new DuongThang("KT-KYHIEU", M(p), M(q)));
                        var vn = ct.V * HuongNhin(ct);
                        var mt = q + vn * (3.5 * hh.TyLe);
                        _to.Them(new DuongThang("KT-KYHIEU", M(q), M(mt)));
                        _to.Them(new ToMau("KT-KYHIEU", new[] { M(mt + vn * (1.6 * hh.TyLe)), M(mt + ct.U * (0.7 * hh.TyLe)), M(mt - ct.U * (0.7 * hh.TyLe)) }, MauToMau.Dac));
                        var vt = q - u * (1.2 * hh.TyLe) + vn * (6.0 * hh.TyLe);
                        Them(new Chu { Lop = "KT-KYHIEU", NoiDung = "A", ViTri = M(vt), ChieuCao = _c.CoChu.TyLe * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
                    }
                    if (!_theoO) _to.Them(new DuongThang("KT-MC-THAY", M(a), M(b)));
                }
                ht.MatBang(ct, tangChan, _m.KienTruc.CaoMatPhangCat, soBac: true);
            };
            return h;
        }

        // ───────────────────────────── 2. mặt cắt A-A ─────────────────────────────

        /// <summary>Phần đoạn thẳng nằm ngoài mọi đa giác lồi che (Cyrus–Beck), để nét khuất sau lan can phía trước không vẽ.</summary>
        private static List<(double, double, double, double)> CatKhuat(double u1, double v1, double u2, double v2, List<(double U, double V)[]> che)
        {
            var khoang = new List<(double A, double B)> { (0, 1) };
            double du = u2 - u1, dv = v2 - v1;
            foreach (var pg in che)
            {
                // diện tích có dấu để biết chiều đa giác
                double dt = 0; for (int i = 0; i < pg.Length; i++) { var a = pg[i]; var b = pg[(i + 1) % pg.Length]; dt += a.U * b.V - b.U * a.V; }
                double sg = dt >= 0 ? 1 : -1, t0 = 0, t1 = 1; bool ngoai = false;
                for (int i = 0; i < pg.Length && !ngoai; i++)
                {
                    var a = pg[i]; var b = pg[(i + 1) % pg.Length];
                    double nx = -(b.V - a.V) * sg, ny = (b.U - a.U) * sg; // pháp tuyến hướng vào trong
                    double f = nx * (u1 - a.U) + ny * (v1 - a.V), g = nx * du + ny * dv;
                    if (Math.Abs(g) < 1e-12) { if (f < 0) ngoai = true; continue; }
                    double t = -f / g;
                    if (g > 0) t0 = Math.Max(t0, t); else t1 = Math.Min(t1, t);
                }
                if (ngoai || t1 - t0 < 1e-6) continue;
                var moi = new List<(double A, double B)>();
                foreach (var (a, b) in khoang)
                {
                    if (t0 > a) moi.Add((a, Math.Min(b, t0)));
                    if (t1 < b) moi.Add((Math.Max(a, t1), b));
                }
                khoang = moi.Where(k => k.B - k.A > 1e-6).ToList();
            }
            return khoang.Select(k => (u1 + du * k.A, v1 + dv * k.A, u1 + du * k.B, v1 + dv * k.B)).ToList();
        }

        /// <summary>Hướng nhìn mặt cắt A-A theo V (+1/−1): nhìn về phía có vế thấy (không cắt), để vế thứ hai hiện sau mặt cắt.</summary>
        private static int HuongNhin(CauThangDinhVi ct)
        {
            if (ct.Ve.Count == 0 || ct.Ve[0].Xoan) return 1;
            double tc = (ct.Ve[0].T0 + ct.Ve[0].T1) / 2;
            bool sauDuong = ct.Ve.Any(v => v.TheoS && v.T0 > tc + 1);
            bool sauAm = ct.Ve.Any(v => v.TheoS && v.T1 < tc - 1);
            return !sauDuong && sauAm ? -1 : 1;
        }

        /// <summary>Phần tử mặt cắt: vế/chiếu nghỉ theo hệ (s, z). Thang xoắn vẽ khai triển theo đường đi.</summary>
        private Hinh HinhMatCat(double tl)
        {
            // Hướng nhìn về phía vế còn lại (vế thấy nằm sau mặt cắt); trục ngang hình = s·dấu (để hình không bị lật).
            int hn = HuongNhin(T);
            var vn = T.V * hn;
            var r = new Diem2(vn.Y, -vn.X);
            int dau = T.U.Nhan(r) >= 0 ? 1 : -1;
            bool xoan = T.Loai == LoaiCauThang.Xoan;
            double tc = xoan ? T.RongVe / 2 : (T.Ve[0].T0 + T.Ve[0].T1) / 2;

            // Dữ liệu mọi đợt (văn phòng nhiều tầng xếp chồng).
            var veCat = new List<(CauThangDinhVi Ct, double S0, double S1, int Dir, int N, double Z0, double T0, double T1, bool TheoS)>();
            var cn = new List<(CauThangDinhVi Ct, double S0, double S1, double Z, double T0, double T1, bool Toi)>();
            foreach (var ct in _ds)
            {
                if (xoan)
                {
                    double L = (ct.SoBac - 1) * ct.B;
                    veCat.Add((ct, 0, L, 1, ct.SoBac, ct.ZChan, 0, ct.RongVe, true));
                    cn.Add((ct, L, L + 1200, ct.ZDinh, 0, ct.RongVe, true));
                    continue;
                }
                foreach (var v in ct.Ve)
                {
                    var p0 = (v.CoBac[0].A + v.CoBac[0].B) * 0.5; var p1 = (v.CoBac[v.SoBac - 1].A + v.CoBac[v.SoBac - 1].B) * 0.5;
                    double a = (p0 - ct.Goc).Nhan(ct.U), b = (p1 - ct.Goc).Nhan(ct.U);
                    if (v.TheoS) veCat.Add((ct, a, b, b >= a ? 1 : -1, v.SoBac, v.Z0, v.T0, v.T1, true));
                    else veCat.Add((ct, v.S0, v.S1, 1, v.SoBac, v.Z0, v.T0, v.T1, false));
                }
                foreach (var c in ct.ChieuNghi) cn.Add((ct, c.S0, c.S1, c.Z, c.T0, c.T1, c.LaChieuToi));
            }
            double sMin = Math.Min(veCat.Min(v => Math.Min(v.S0, v.S1)), cn.Min(c => c.S0)) - (_theoO ? 400 : 600);
            double sMax = Math.Max(veCat.Max(v => Math.Max(v.S0, v.S1)), cn.Max(c => c.S1)) + 300;
            double zMin = _ds[0].ZChan - 250, zMax = _ds[_ds.Count - 1].ZDinh + Math.Max(T.CaoLanCan, 300) + 200;
            double U(double s) => s * dau;
            var h = new Hinh
            {
                TyLe = tl, U0 = Math.Min(U(sMin), U(sMax)), U1 = Math.Max(U(sMin), U(sMax)), V0 = zMin, V1 = zMax,
                LeTrai = 52, LePhai = _theoO ? 52 : 62, LeDuoi = 14, LeTren = 4,
                Ten = xoan ? $"MẶT CẮT KHAI TRIỂN THANG {T.Ma}" : $"MẶT CẮT A-A THANG {T.Ma}",
            };
            h.Ve = hh =>
            {
                double cos(CauThangDinhVi c) => Math.Cos(Math.Atan2(c.H, c.B));
                // Sàn dưới (nền / sàn tầng chân).
                double zN = _ds[0].ZChan;
                Duong("KT-DAT", U(sMin), zN, U(sMax), zN);
                BeTong("KT-MC-HATCH", new[] { (U(sMin), zN - 200), (U(sMax), zN - 200), (U(sMax), zN), (U(sMin), zN) });
                Duong(LopManh, U(sMin), zN - 200, U(sMax), zN - 200);
                VatCan(U(sMin), zN - 16 * hh.TyLe, U(sMax), zN); // nền và chuỗi kích thước dưới nền
                VeTuongMatCat(tc, U, zMax - 100);
                GhiChu(_ds[0].TrongVanPhong ? $"Sàn tầng {_ds[0].TangChan} (nền)" : "Nền xưởng BTCT (xem cấu tạo nền)", Math.Max(U(sMin), U(sMax)) - 200, zN - 100);

                foreach (var ct in _ds)
                {
                    double d = ct.VatLieu == VatLieuCauThang.Btct ? ct.DayBanThang : 0;
                    foreach (var v in veCat.Where(x => x.Ct == ct))
                    {
                        bool cat = v.TheoS && tc >= v.T0 - 1 && tc <= v.T1 + 1;
                        bool thay = !cat && (hn > 0 ? v.T0 > tc : v.T1 < tc);
                        if (!cat && !thay) continue;
                        string lop = cat ? "KT-MC-CAT" : "KT-MC-MANH";
                        if (!v.TheoS)
                        {
                            // Vế chạy ngang hướng nhìn: thấy đầu vế, các mặt bậc là đường ngang.
                            ChuNhat(lop, U(v.S0), v.Z0, U(v.S1), v.Z0 + v.N * ct.H);
                            for (int i = 1; i < v.N; i++) Duong("KT-MC-THAY", U(v.S0), v.Z0 + i * ct.H, U(v.S1), v.Z0 + i * ct.H);
                            continue;
                        }
                        // Biên dạng bậc.
                        var pr = new List<(double, double)>();
                        for (int i = 0; i < v.N; i++)
                        {
                            double s = v.S0 + v.Dir * i * ct.B, z0 = v.Z0 + i * ct.H;
                            pr.Add((U(s), z0)); pr.Add((U(s), z0 + ct.H));
                            if (i < v.N - 1) VatCan(U(s), z0 - ct.DayBanThang, U(s + v.Dir * ct.B), z0 + ct.H + ct.CaoLanCan);
                            if (i < v.N - 1) pr.Add((U(s + v.Dir * ct.B), z0 + ct.H));
                        }
                        Da(lop, pr, false);
                        double sDau = v.S0, sCuoi = v.S0 + v.Dir * (v.N - 1) * ct.B;
                        if (ct.VatLieu == VatLieuCauThang.Btct)
                        {
                            // Bản thang dưới đường chân bậc; bậc xây là các tam giác.
                            double dz = d / cos(ct);
                            var a = (U(sDau), v.Z0); var b = (U(sCuoi), v.Z0 + (v.N - 1) * ct.H);
                            // Vế xuất phát từ sàn: mặt dưới bản cắt mặt sàn (không chồng lên sàn).
                            var aDuoi = Math.Abs(v.Z0 - ct.ZChan) < 1 ? (U(sDau + v.Dir * dz * ct.B / ct.H), v.Z0) : (a.Item1, a.Item2 - dz);
                            var ban = Math.Abs(v.Z0 - ct.ZChan) < 1 ? new[] { a, b, (b.Item1, b.Item2 - dz), aDuoi } : new[] { a, b, (b.Item1, b.Item2 - dz), aDuoi };
                            if (cat)
                            {
                                BeTong("KT-MC-HATCH", ban);
                                Da("KT-MC-CAT", ban);
                                for (int i = 0; i < v.N - 1; i++)
                                {
                                    double s = v.S0 + v.Dir * i * ct.B, z0 = v.Z0 + i * ct.H;
                                    To("KT-THANG-HATCH", new[] { (U(s), z0), (U(s), z0 + ct.H), (U(s + v.Dir * ct.B), z0 + ct.H) }, MauToMau.GachCheo, 0.8);
                                }
                            }
                            else Duong("KT-MC-MANH", a.Item1, a.Item2 - dz, b.Item1, b.Item2 - dz);
                        }
                        else
                        {
                            // Limông / dầm xương cá: dải song song đường mũi bậc.
                            double H = Math.Max(ct.Limong.H, 100), lech = ct.VatLieu == VatLieuCauThang.ThepXuongCa ? -(80 + H) : 40 - H;
                            var a = (U(sDau), v.Z0 + ct.H + lech); var b = (U(sCuoi), v.Z0 + v.N * ct.H + lech);
                            var dai = new[] { (a.Item1, a.Item2 + H / cos(ct)), (b.Item1, b.Item2 + H / cos(ct)), b, a };
                            Da("KT-KETCAU", dai);
                            if (cat && ct.VatLieu == VatLieuCauThang.ThepXuongCa) To("KT-THANG-HATCH", dai, MauToMau.GachCheo, 1.2);
                        }
                    }
                    // Chiếu nghỉ, sàn đến, dầm.
                    foreach (var c in cn.Where(x => x.Ct == ct))
                    {
                        bool cat = tc >= c.T0 - 1 && tc <= c.T1 + 1;
                        double day = c.Toi ? ct.DaySan : ct.VatLieu == VatLieuCauThang.Btct ? ct.DayBanThang : 60;
                        double s0 = c.Toi && ct.TrongVanPhong ? sMin : c.S0;
                        VatCan(U(s0), c.Z - day, U(c.S1), c.Z);
                        var bien = new[] { (U(s0), c.Z - day), (U(c.S1), c.Z - day), (U(c.S1), c.Z), (U(s0), c.Z) };
                        if (cat) { BeTong("KT-MC-HATCH", bien); Da("KT-MC-CAT", bien); }
                        else Da("KT-MC-THAY", bien);
                        // Dầm ở mép chiếu nghỉ phía vế (BTCT: dầm chiếu nghỉ / chiếu tới; thép: dầm C).
                        double bd = Math.Max(ct.DamChieuNghi.B, 60), hd = Math.Max(ct.DamChieuNghi.H, 150);
                        double sMep = c.Toi ? c.S1 : c.S0;
                        bool mepTrai = !c.Toi;
                        double sd0 = mepTrai ? sMep : sMep - bd, sd1 = mepTrai ? sMep + bd : sMep;
                        if (ct.Loai == LoaiCauThang.HaiVe || ct.Loai == LoaiCauThang.BaVeChuU || c.Toi || ct.Loai == LoaiCauThang.MotVe || ct.Loai == LoaiCauThang.ThepDocDung)
                        {
                            // Vế đi theo -s: mép chiếu nghỉ phía vế là S0 với vế đầu (đi +s).
                            var dam = new[] { (U(sd0), c.Z - hd), (U(sd1), c.Z - hd), (U(sd1), c.Z - day), (U(sd0), c.Z - day) };
                            if (cat || c.Toi) { if (ct.VatLieu == VatLieuCauThang.Btct) BeTong("KT-MC-HATCH", dam); else To("KT-MC-HATCH", dam, MauToMau.Dac); Da("KT-MC-CAT", dam); }
                            else Da("KT-KETCAU", dam);
                            if (ct == _ds[0] && !c.Toi && (!_theoO || c.Z == ct.ChieuNghi.Where(q => !q.LaChieuToi).Min(q => q.Z))) GhiChu((ct.VatLieu == VatLieuCauThang.Btct ? "Dầm chiếu nghỉ BTCT " : "Dầm chiếu nghỉ ") + ct.DamChieuNghi.Ten, U((sd0 + sd1) / 2), c.Z - hd / 2);
                        }
                        // Cột chống thang thép tự do dưới chiếu nghỉ / sàn đến (góc xa).
                        if (Thep && !ct.TrongVanPhong && !c.Toi)
                        {
                            double bc = ct.CotChong.B;
                            double sc = c.S1 - bc;
                            ChuNhat("KT-KETCAU", U(sc), zN, U(c.S1), c.Z - hd);
                            if (ct == _ds[0]) GhiChu("Cột chống " + ct.CotChong.Ten, U(sc + bc / 2), (zN + c.Z - hd) / 2);
                        }
                        if (c.Toi && Thep && !ct.TrongVanPhong)
                        {
                            ChuNhat("KT-KETCAU", U(c.S0), zN, U(c.S0 + ct.CotChong.B), c.Z - hd);
                            GhiChu(ct.MoTa.Length > 0 ? "Sàn đến: " + ct.MoTa.Replace("Thang thép ", "").Replace("lên ", "") : "Sàn đến (sàn thao tác)", U((c.S0 + c.S1) / 2), c.Z - day / 2);
                        }
                    }
                    // Lan can: tay vịn song song mũi bậc, trụ hai đầu vế; thanh đứng hoặc thanh ngang.
                    // Lan can vế bị cắt nằm trước vế thấy: phần lan can vế thấy khuất sau nó được bỏ (không vẽ chồng chéo).
                    var lcVe = veCat.Where(x => x.Ct == ct && x.TheoS)
                        .Select(v => (v, cat: tc >= v.T0 - 1 && tc <= v.T1 + 1))
                        .Where(x => x.cat || (hn > 0 ? x.v.T0 > tc : x.v.T1 < tc))
                        .OrderByDescending(x => x.cat).ToList();
                    var che = new List<(double, double)[]>();
                    foreach (var (v, catLc) in lcVe)
                    {
                        double sDau = v.S0, sCuoi = v.S0 + v.Dir * (v.N - 1) * ct.B;
                        double zDau = v.Z0 + ct.H, zCuoi = v.Z0 + v.N * ct.H;
                        double H = ct.CaoLanCan;
                        void LC(double u1, double v1, double u2, double v2)
                        {
                            foreach (var (a1, b1, a2, b2) in CatKhuat(u1, v1, u2, v2, catLc ? new List<(double, double)[]>() : che))
                                Duong("KT-THANG-LANCAN", a1, b1, a2, b2);
                        }
                        void LCm(double u1, double v1, double u2, double v2)
                        {
                            foreach (var (a1, b1, a2, b2) in CatKhuat(u1, v1, u2, v2, catLc ? new List<(double, double)[]>() : che))
                                Duong("KT-THANG-LANCAN-MANH", a1, b1, a2, b2);
                        }
                        double doc = v.Dir * ct.H / ct.B;
                        double Mui(double s) => zDau + (s - sDau) * doc; // đường mũi bậc
                        if (ct.KieuLanCan == KieuLanCan.ThanhNgang)
                        {
                            LanCanNgang(ct, v.N - 1, sg => U(sDau + v.Dir * sg), zDau, LC, LCm, null);
                            if (catLc)
                            {
                                double le = LanCanThanhNgang.LechTruDau + LanCanThanhNgang.CoTru / 2, dl = le * ct.H / ct.B;
                                double ban = ct.VatLieu == VatLieuCauThang.Btct ? ct.H + ct.DayBanThang / cos(ct) : 0; // vế BTCT bị cắt che luôn phần sau bậc và bản thang
                                double ua = U(sDau - v.Dir * le), ub = U(sCuoi + v.Dir * le);
                                che.Add(new[] { (ua, zDau - 2 * dl - ban), (ub, zCuoi - ban), (ub, zCuoi + dl + H), (ua, zDau - dl + H) });
                            }
                            continue;
                        }
                        // Tay vịn: hai nét song song (dày ~40), như mẫu.
                        LC(U(sDau), zDau + H, U(sCuoi), zCuoi + H);
                        LC(U(sDau), zDau + H - 40, U(sCuoi), zCuoi + H - 40);
                        // Trụ lan can Ø38 cách 3 bậc + hai đầu vế, đế 105×5 trên mũi bậc.
                        var dsTru = new List<double>();
                        for (int i = 0; i < v.N; i += 3) dsTru.Add(sDau + v.Dir * i * ct.B);
                        if (Math.Abs(dsTru[dsTru.Count - 1] - sCuoi) > ct.B * 1.5) dsTru.Add(sCuoi); else dsTru[dsTru.Count - 1] = sCuoi;
                        foreach (var st in dsTru)
                        {
                            double zb = Mui(st);
                            LC(U(st) - 19, zb + 5, U(st) - 19, zb + H - 40);
                            LC(U(st) + 19, zb + 5, U(st) + 19, zb + H - 40);
                            LC(U(st) - 52, zb, U(st) + 52, zb);
                            LC(U(st) - 52, zb + 5, U(st) + 52, zb + 5);
                        }
                        // Thanh đứng (nét mảnh, nhạt).
                        int n = (int)Math.Floor(Math.Abs(sCuoi - sDau) / ct.KhoangCachThanh);
                        for (int i = 1; i < n; i++)
                        {
                            double s = sDau + v.Dir * i * ct.KhoangCachThanh;
                            if (dsTru.Any(t => Math.Abs(t - s) < 40)) continue;
                            LCm(U(s), Mui(s) + 60, U(s), Mui(s) + H - 40);
                        }
                        LCm(U(sDau), zDau + 100, U(sCuoi), zCuoi + 100);
                        if (catLc) che.Add(new[] { (U(sDau), zDau), (U(sCuoi), zCuoi), (U(sCuoi), zCuoi + H), (U(sDau), zDau + H) });
                    }
                }
                // Ghi chú cấu tạo.
                var vc = veCat.First(x => x.Ct == T && x.TheoS);
                double sm = vc.S0 + vc.Dir * (vc.N / 2) * T.B, zm2 = vc.Z0 + (vc.N / 2) * T.H;
                if (T.VatLieu == VatLieuCauThang.Btct)
                {
                    GhiChu($"Bản thang BTCT dày {So(T.DayBanThang)}", U(sm + vc.Dir * T.B / 2), zm2 - T.DayBanThang / 2 / cos(T) - T.H / 2);
                    GhiChu("Bậc xây gạch đặc, ốp đá granite dày 20", U(sm - vc.Dir * T.B / 3), zm2 + T.H * 0.7);
                }
                else
                {
                    GhiChu((T.VatLieu == VatLieuCauThang.ThepXuongCa ? "Dầm xương cá " : "Limông ") + T.Limong.Ten, U(sm), zm2 + (T.VatLieu == VatLieuCauThang.ThepXuongCa ? -100 - T.Limong.H / 2 : T.H + 40 - T.Limong.H / 2));
                    GhiChu($"Bậc thép tấm chống trượt dày {So(T.DayBacThep)}", U(sm - vc.Dir * T.B / 2), zm2 + T.H);
                }
                GhiChu($"Tay vịn {TayVinThuong}, lan can cao {So(T.CaoLanCan)}", U(sm + vc.Dir * T.B * 2), zm2 + T.H * 3 + T.CaoLanCan);

                // Kích thước ngang: các vế và chiếu nghỉ của đợt đầu (vế bị cắt + vế thấy).
                var ds = new List<double>();
                foreach (var v in veCat.Where(x => x.Ct == T && x.TheoS)) { ds.Add(U(v.S0)); ds.Add(U(v.S0 + v.Dir * (v.N - 1) * T.B)); }
                foreach (var c in cn.Where(x => x.Ct == T && !(x.Toi && T.TrongVanPhong))) { ds.Add(U(c.S0)); ds.Add(U(c.S1)); }
                ds = ds.Select(x => Math.Round(x)).Distinct().OrderBy(x => x).ToList();
                KichThuoc(true, ds, zMin - 7 * hh.TyLe, (i, a, b) =>
                {
                    foreach (var v in veCat.Where(x => x.Ct == T && x.TheoS))
                    {
                        double x0 = Math.Min(U(v.S0), U(v.S0 + v.Dir * (v.N - 1) * T.B)), x1 = Math.Max(U(v.S0), U(v.S0 + v.Dir * (v.N - 1) * T.B));
                        if (Math.Abs(x0 - a) < 1 && Math.Abs(x1 - b) < 1) return $"{v.N - 1}×{So(T.B)}={So((v.N - 1) * T.B, "0")}";
                    }
                    return null;
                });
                // Kích thước đứng: chiều cao từng vế (n × h) và tổng.
                var zs = new List<double> { _ds[0].ZChan };
                foreach (var ct in _ds) { foreach (var c in ct.ChieuNghi.Where(c => !c.LaChieuToi)) zs.Add(c.Z); zs.Add(ct.ZDinh); }
                zs = zs.Distinct().OrderBy(z => z).ToList();
                // Đặt bên trái, giữa mốc cao độ và thang: đường dẫn ghi chú bên phải không cắt qua số.
                double uK = h.U0 - 6 * hh.TyLe, uCao = uK - 13 * hh.TyLe;
                _mucCao.AddRange(zs.Select(z => M(0, z).Y));
                KichThuoc(false, zs, uK, (i, a, b) =>
                {
                    double H = b - a; double hb = T.H;
                    int n = (int)Math.Round(H / hb);
                    return $"{n}×{So(hb, "0.0")}={So(H, "0")}";
                });
                if (zs.Count > 2) KichThuoc(false, new List<double> { zs.First(), zs.Last() }, uK - 6.5 * hh.TyLe);
                // Cao độ.
                foreach (var ct in _ds)
                {
                    if (ct == _ds[0]) MocCaoDo(h.U0 + 100, ct.ZChan, CaoDo(ct.ZChan) + (ct.TrongVanPhong ? $" SÀN TẦNG {ct.TangChan}" : " NỀN"), uCao);
                    foreach (var c in ct.ChieuNghi.Where(c => !c.LaChieuToi)) MocCaoDo(U(c.S0 + (c.S1 - c.S0) / 2), c.Z, CaoDo(c.Z) + " CHIẾU NGHỈ", uCao);
                    MocCaoDo(U(ct.ChieuNghi.Where(c => c.LaChieuToi).Select(c => (c.S0 + c.S1) / 2).DefaultIfEmpty(0).First()), ct.ZDinh,
                        CaoDo(ct.ZDinh) + (ct.TrongVanPhong ? $" SÀN TẦNG {ct.TangDinh}" : " SÀN ĐẾN"), uCao);
                }
                VeGhiChu(h.U1 + 9 * hh.TyLe, zMin, zMax, _theoO ? 41 : null);
                // Ký hiệu chi tiết: 1 bậc, 2 lan can, (thép) 3 liên kết đầu trên, 4 bậc thép.
                if (T.VatLieu == VatLieuCauThang.Btct) KyHieuCT("1", U(vc.S0 + vc.Dir * T.B), vc.Z0 + 1.5 * T.H);
                else KyHieuCT("1", U(vc.S0 + vc.Dir * 2.5 * T.B), vc.Z0 + 3 * T.H);
                double sL = vc.S0 + vc.Dir * (vc.N - 3) * T.B;
                KyHieuCT("2", U(sL), vc.Z0 + (vc.N - 2) * T.H + T.CaoLanCan);
                if (Thep)
                {
                    KyHieuCT("3", U(vc.S0 + vc.Dir * (vc.N - 1) * T.B), vc.Z0 + vc.N * T.H - 100);
                    KyHieuCT("4", U(vc.S0), vc.Z0 + 60);
                }
                // Ký hiệu cấu tạo (lục giác) theo BẢNG CẤU TẠO: N nền, ST1 bậc thang, ST2 chiếu nghỉ, S sàn tầng.
                if (!Thep)
                {
                    var ct0 = _ds[0];
                    KyHieuCauTao(ct0.TrongVanPhong && ct0.TangChan > 1 ? "S1" : "N1", U(veCat[0].S0 - vc.Dir * (_theoO ? Math.Min(1500, 0.7 * (vc.Dir > 0 ? vc.S0 - sMin : sMax - vc.S0)) : 0)), ct0.ZChan);
                    foreach (var v in veCat.Take(_theoO ? 1 : 2)) { int i = _theoO ? v.N - 3 : v.N / 2; KyHieuCauTao("ST1", U(v.S0 + v.Dir * (i + 0.5) * T.B), v.Z0 + i * T.H - T.DayBanThang / 2); }
                    foreach (var c in cn.Where(c => !c.Toi).Take(1)) KyHieuCauTao("ST2", U((c.S0 + c.S1) / 2), c.Z);
                    foreach (var c in cn.Where(c => c.Toi).Take(1)) KyHieuCauTao("S2", U((c.S0 + c.S1) / 2), c.Z);
                }
            };
            return h;
        }

        private int _demCauTao;
        /// <summary>Ký hiệu cấu tạo lớp (lục giác có mã: N1, S2, ST1, ST2…) cạnh điểm đích, thử các hướng để không đè chữ.</summary>
        private void KyHieuCauTao(string ma, double u, double v)
        {
            // Như mẫu: hình thoi có mã, chân thẳng đứng chỉ xuống (hoặc lên) đúng điểm vật liệu.
            var dich = M(u, v);
            double r = (_c.HeSoGiay == 1 ? 3.6 : 4.4) * _s;
            string nhom = "KHCTAO-" + ma + "-" + (++_demCauTao);
            foreach (bool tranh in new[] { true, false })
            foreach (var kc in new[] { 9.0, 10.0, 11.5, 13.0, 16.0, 20.0, 24.0, 30.0 })
                foreach (var dy in new[] { 1.0, -1.0 })
                    foreach (var dx in new[] { 0.0, 4.0, -4.0 })
                    {
                        var dau = new Diem(dich.X + dx * _s, dich.Y);
                        var tam = new Diem(dau.X, dich.Y + dy * kc * _s);
                        var hop = new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r);
                        var mep = new Diem(tam.X, tam.Y - dy * r);
                        if (_daDat.Any(o => o.Cat(hop.No(0.5 * _s)) || o.No(0.3 * _s).CatDoan(dau, mep))) continue;
                        if (_dan.Any(d => hop.No(0.5 * _s).CatDoan(d.A, d.B))) continue;
                        if (tranh && _vatCan.Any(o => o.Cat(hop.No(0.5 * _s)))) continue;
                        var dinh = new List<Diem> { new(tam.X, tam.Y + r), new(tam.X + r, tam.Y), new(tam.X, tam.Y - r), new(tam.X - r, tam.Y) };
                        _to.Them(new DaTuyen("KT-CHITIET", dinh, true) { Nhom = nhom });
                        _to.Them(new DuongThang("KT-CHITIET", new Diem(tam.X + r / 2, tam.Y + r / 2), new Diem(tam.X + r, tam.Y)) { Nhom = nhom });
                        _to.Them(new DuongThang("KT-CHITIET", new Diem(tam.X + r, tam.Y), new Diem(tam.X + r / 2, tam.Y - r / 2)) { Nhom = nhom });
                        _to.Them(new DuongThang("KT-CHITIET", dau, mep) { Nhom = nhom });
                        if (dx != 0) _to.Them(new DuongThang("KT-CHITIET", dich, dau) { Nhom = nhom });
                        _to.Them(new DuongTron("KT-CHITIET", dich, 0.4 * _s) { Nhom = nhom });
                        _to.Them(new Chu { Lop = "KT-CHITIET", NoiDung = ma, ViTri = tam, ChieuCao = GChu(2.0), CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Nhom = nhom });
                        _daDat.Add(hop);
                        return;
                    }
        }

        /// <summary>Vòng tròn số chi tiết cạnh điểm đích, thử các hướng để không đè chữ.</summary>
        private void KyHieuCT(string so, double u, double v)
        {
            var dich = M(u, v);
            double r = (_c.HeSoGiay == 1 ? 3.2 : 4.5) * _s, dc = 0.46 * r;
            string nhom = $"KHCT-{so}";
            foreach (bool tranh in new[] { true, false })
            foreach (var kc in new[] { 8.0, 11.0, 14.0, 18.0, 23.0, 29.0 })
                foreach (var (dx, dy) in new[] { (-1.0, 1.0), (1.0, 1.0), (-1.0, -1.0), (1.0, -1.0), (0.0, 1.0), (0.0, -1.0), (1.0, 0.0), (-1.0, 0.0) })
                {
                    double l = Math.Sqrt(dx * dx + dy * dy);
                    var tam = new Diem(dich.X + dx / l * kc * _s, dich.Y + dy / l * kc * _s);
                    var hop = new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r);
                    var mep = new Diem(tam.X - dx / l * r, tam.Y - dy / l * r);
                    if (_daDat.Any(o => o.Cat(hop.No(0.5 * _s)) || o.No(0.3 * _s).CatDoan(dich, mep))) continue;
                    if (_dan.Any(d => hop.No(0.5 * _s).CatDoan(d.A, d.B))) continue;
                    if (tranh && _vatCan.Any(o => o.Cat(hop.No(0.5 * _s)))) continue;
                    _to.Them(new DuongTron("KT-CHITIET", tam, r) { Nhom = nhom });
                    _to.Them(new DuongThang("KT-CHITIET", new Diem(tam.X - r, tam.Y), new Diem(tam.X + r, tam.Y)) { Nhom = nhom });
                    _to.Them(new DuongThang("KT-CHITIET", dich, mep) { Nhom = nhom });
                    _to.Them(new DuongTron("KT-CHITIET", dich, 0.4 * _s) { Nhom = nhom });
                    _to.Them(new Chu { Lop = "KT-CHITIET", NoiDung = so, ViTri = new Diem(tam.X, tam.Y + dc), ChieuCao = GChu(2.2), CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Nhom = nhom });
                    _to.Them(new Chu { Lop = "KT-CHITIET", NoiDung = "--", ViTri = new Diem(tam.X, tam.Y - dc), ChieuCao = GChu(1.8), CanLe = CanLe.Giua, Nhom = nhom });
                    _daDat.Add(hop);
                    return;
                }
        }

        // ───────────────────────────── 3. chi tiết bậc điển hình ─────────────────────────────

        private Hinh HinhBac(double tl)
        {
            if (!Thep) return HinhBacOpDa(tl);
            double b = T.B, hb = T.H;
            int n = 3;
            // Dải limông / dầm xương cá cắt bằng hai đường đứng: thang dốc thì nhô cao hơn bậc trên cùng.
            double hl = Math.Max(T.Limong.H, 100), lechD = T.VatLieu == VatLieuCauThang.ThepXuongCa ? -(80 + hl) : 40 - hl, hd = hl / Math.Cos(Math.Atan2(hb, b));
            var h = new Hinh { TyLe = tl, U0 = -150, V0 = Math.Min(0, 0.5 * hb + lechD), U1 = (n + 1) * b + 20, V1 = Math.Max((n + 1) * hb + 80, (n + 1.6) * hb + lechD + hd), LeTrai = 16, LePhai = 16 + 52, LeDuoi = 6, LeTren = 10, Ten = "CHI TIẾT 1 – BẬC ĐIỂN HÌNH" };
            h.Ve = hh =>
            {
                double cos = Math.Cos(Math.Atan2(hb, b));
                // Biên dạng bậc: bắt đầu từ cổ bậc 0 tại u = 0, z = 0.
                var pr = new List<(double, double)>();
                for (int i = 0; i <= n; i++) { pr.Add((i * b, i * hb)); pr.Add((i * b, (i + 1) * hb)); }
                pr.Add(((n + 0.6) * b, (n + 1) * hb));
                double H = Math.Max(T.Limong.H, 100);
                bool xc = T.VatLieu == VatLieuCauThang.ThepXuongCa;
                double lech = xc ? -(80 + H) : 40 - H;
                var dai = new[] { (-0.5 * b, -0.5 * hb + hb + lech + H / cos), ((n + 0.6) * b, (n + 0.6) * hb + hb + lech + H / cos), ((n + 0.6) * b, (n + 0.6) * hb + hb + lech), (-0.5 * b, -0.5 * hb + hb + lech) };
                Da("KT-KETCAU", dai);
                Duong("KT-MC-THAY", -0.5 * b, -0.5 * hb + hb + lech + H / cos - 12, (n + 0.6) * b, (n + 0.6) * hb + hb + lech + H / cos - 12);
                double t = Math.Max(T.DayBacThep, 0.35 * hh.TyLe);
                for (int i = 0; i <= n; i++)
                {
                    double z = (i + 1) * hb;
                    // Tấm bậc gấp mép: mặt bậc + mép trước gập xuống 40.
                    Da("KT-MC-CAT", new[] { (i * b - 30, z), ((i + 1) * b, z), ((i + 1) * b, z - t), (i * b - 30 + t, z - t), (i * b - 30 + t, z - 40), (i * b - 30, z - 40) });
                    // Bản mã đỡ bậc (L50 / L63 công-xôn).
                    double uL = i * b + b / 2;
                    Da("KT-KETCAU", new[] { (uL - 25, z - t), (uL + 25, z - t), (uL + 25, z - t - 5), (uL - 20, z - t - 5), (uL - 20, z - t - 50), (uL - 25, z - t - 50) });
                    Tron("KT-KETCAU", uL, z - t - 28, 7);
                }
                GhiChu($"Bậc thép tấm chống trượt dày {So(T.DayBacThep)}, gấp mép 40", 2 * b + b / 2, 3 * hb);
                GhiChu(xc ? "Công-xôn L63×6 hàn vào dầm xương cá, bulông M10" : "Bản mã L50×50×5 hàn limông, bulông M12", 2 * b + b / 2, 3 * hb - t - 28);
                GhiChu((xc ? "Dầm xương cá " : "Limông ") + T.Limong.Ten, 1.2 * b, 1.2 * hb + hb + lech + H / 2);
                // Kích thước h, b.
                KichThuoc(true, new List<double> { 1 * b, 2 * b }, (n + 1) * hb + 40);
                KichThuoc(false, new List<double> { 1 * hb, 2 * hb, 3 * hb }, -120);
                VeGhiChu(h.U1 + 6 * hh.TyLe, h.V0, h.V1);
            };
            return h;
        }

        // ───────────────────────────── 4. lan can – tay vịn ─────────────────────────────

        /// <summary>Vẽ lan can thanh ngang của một vế theo bản vẽ mẫu (<see cref="LanCanThanhNgang"/>): tay vịn hai nét, trụ hai nét, thanh ngang hai nét ngắt
        /// tại trụ, chấm tròn tại chỗ thanh gặp trụ.</summary>
        /// <param name="x">Đổi khoảng cách dọc vế (từ cổ bậc đầu, hướng đi lên) ra hoành độ hình.</param>
        /// <param name="zDau">Cao độ mũi bậc đầu.</param>
        /// <param name="sCat">Vế vẽ tới đây rồi cắt (hình chi tiết); null: vẽ hết vế.</param>
        private void LanCanNgang(CauThangDinhVi ct, int soMat, Func<double, double> x, double zDau, Action<double, double, double, double> net, Action<double, double, double, double> manh, double? sCat)
        {
            double doc = ct.H / ct.B, H = ct.CaoLanCan, r = LanCanThanhNgang.CoTru / 2;
            double tv = LanCanThanhNgang.CaoDung(KichThuocTayVin(ct)?.H ?? LanCanThanhNgang.CoTayVin, ct.H, ct.B), day = LanCanThanhNgang.CaoDung(ct.CoThanh, ct.H, ct.B) / 2;
            double Mui(double s) => zDau + s * doc;
            var tatCa = LanCanThanhNgang.ViTriTru(soMat, ct.B);
            double sMax = tatCa[tatCa.Count - 1] + r;
            var tru = sCat is double c ? tatCa.Where(s => s + r < c).ToList() : tatCa;
            double s0 = tru[0] - r, s1 = sCat ?? sMax;
            net(x(s0), Mui(s0) + H, x(s1), Mui(s1) + H);
            net(x(s0), Mui(s0) + H - tv, x(s1), Mui(s1) + H - tv);
            foreach (var s in new[] { s0, s1 }) if (sCat == null || s == s0) net(x(s), Mui(s) + H - tv, x(s), Mui(s) + H);
            var cao = LanCanThanhNgang.CaoThanh(H, ct.KhoangCachThanh, tv);
            for (int i = 0; i < tru.Count; i++)
            {
                double s = tru[i];
                bool dau = i == 0, cuoi = s > soMat * ct.B;
                // Trụ đầu, trụ cuối đứng trên sàn; trụ giữa đứng trên mặt bậc (BTCT) hoặc kéo xuống bắt vào má cốn thang (thép).
                double chan = dau ? zDau - ct.H : cuoi ? zDau + soMat * ct.H : zDau + Math.Floor(s / ct.B) * ct.H - (ct.VatLieu == VatLieuCauThang.Btct ? 0 : LanCanThanhNgang.TruXuongCon);
                foreach (int d in new[] { -1, 1 }) net(x(s + d * r), chan, x(s + d * r), Mui(s + d * r) + H - tv);
                double sau = i + 1 < tru.Count ? tru[i + 1] - r : s1;
                foreach (var z in cao)
                {
                    if (sau > s + r + 1) foreach (int d in new[] { -1, 1 }) manh(x(s + r), Mui(s + r) + z + d * day, x(sau), Mui(sau) + z + d * day);
                    if (sCat != null) Tron("KT-THANG-LANCAN", x(s), Mui(s) + z, ct.CoThanh / 2 + 1);
                }
            }
        }

        /// <summary>Chi tiết 2 với lan can thanh ngang: chân vế với trụ đầu trên sàn, trụ giữa mặt bậc, bốn thanh ngang, đủ kích thước như bản vẽ mẫu.</summary>
        private Hinh HinhLanCanNgang(double tl)
        {
            double tlLc = _theoO ? tl : Math.Max(tl, 20);
            double b = T.B, hb = T.H, H = T.CaoLanCan;
            int soMat = T.Ve.Where(v => !v.Xoan).Select(v => v.SoBac - 1).DefaultIfEmpty(11).First();
            var tru = LanCanThanhNgang.ViTriTru(soMat, b);
            bool coTruGiua = tru.Count > 2;
            // Đủ thấy trụ đầu và trụ giữa đầu tiên; vế ngắn không có trụ giữa thì vẽ hết vế.
            double sCat = coTruGiua ? tru[1] + 0.95 * b : soMat * b;
            int n = (int)Math.Ceiling(sCat / b - 1e-6);
            double dz = Thep ? 0 : T.DayBanThang / Math.Cos(Math.Atan2(hb, b));
            double Mui(double u) => hb + u * hb / b;
            const double trai = 420;
            var h = new Hinh { TyLe = tlLc, U0 = -trai, V0 = -160, U1 = sCat + 60, V1 = Mui(sCat) + H + 20, LeTrai = 18, LePhai = 16 + 52, LeDuoi = 14, LeTren = 6, Ten = "CHI TIẾT 2 – LAN CAN, TAY VỊN" };
            h.Ve = hh =>
            {
                double tv = LanCanThanhNgang.CaoDung(KichThuocTayVin()?.H ?? LanCanThanhNgang.CoTayVin, hb, b), uTru = tru[0];
                // Bậc thang cắt tại sCat, sàn chân thang.
                var pr = new List<(double, double)>();
                for (int i = 0; i < n; i++) { pr.Add((i * b, i * hb)); pr.Add((i * b, (i + 1) * hb)); }
                pr.Add((sCat, n * hb));
                Da(Thep ? "KT-MC-THAY" : LopVien, pr, false);
                var san = new[] { (-trai, -100.0), (0.0, -100.0), (0.0, 0.0), (-trai, 0.0) };
                BeTong("KT-MC-HATCH", san); Duong(LopVien, -trai, 0, 0, 0); Duong(LopManh, -trai, -100, 0, -100); NetCat(-trai, -100, -trai, 0);
                if (Thep)
                {
                    double hl = Math.Max(T.Limong.H, 100), lech = T.VatLieu == VatLieuCauThang.ThepXuongCa ? -(80 + hl) : 40 - hl, hd = hl / Math.Cos(Math.Atan2(hb, b));
                    double uD = Math.Max(0, -(hb + lech) * b / hb); // mép dưới cốn thang gặp mặt sàn
                    Da("KT-KETCAU", new[] { (0.0, Math.Max(0, Mui(0) + lech)), (0.0, Mui(0) + lech + hd), (sCat, Mui(sCat) + lech + hd), (sCat, Mui(sCat) + lech), (uD, Math.Max(0, Mui(uD) + lech)) });
                }
                else
                {
                    double uD = Math.Min(sCat, dz * b / hb);
                    BeTong("KT-MC-HATCH", new[] { (0.0, 0.0), (sCat, sCat * hb / b), (sCat, sCat * hb / b - dz), (uD, 0.0) });
                    Duong(LopVien, uD, 0, sCat, sCat * hb / b - dz); Duong(LopManh, 0, 0, sCat, sCat * hb / b);
                    NetCat(sCat, sCat * hb / b - dz, sCat, n * hb);
                }
                void Net(double u1, double v1, double u2, double v2) => Duong("KT-THANG-LANCAN", u1, v1, u2, v2);
                LanCanNgang(T, soMat, u => u, hb, Net, Net, sCat);
                NetCat(sCat, Mui(sCat) + 60, sCat, Mui(sCat) + H + 20);
                if (!Thep) foreach (var u in tru.Where(u => u < sCat - 30)) { double z = u < 0 ? 0 : (Math.Floor(u / b) + 1) * hb; ChuNhat("KT-KETCAU", u - 60, z, u + 60, z + 6); }

                // Khoảng cách các thanh tại tim trụ đầu, chiều cao lan can tính từ mũi bậc, khoảng cách trụ.
                var z0 = LanCanThanhNgang.CaoThanh(H, T.KhoangCachThanh, tv).Select(z => Mui(uTru) + z).ToList();
                KichThuoc(false, new List<double> { 0 }.Concat(z0).Concat(new[] { Mui(uTru) + H - tv, Mui(uTru) + H }).ToList(), -trai + 130, (i, p, q) => So(q - p, "0"));
                double uc = sCat + 60 + 5 * hh.TyLe;
                KichThuoc(false, new List<double> { Mui(sCat), Mui(sCat) + H }, uc, (i, p, q) => So(H, "0"));
                Duong("KT-COTCAO-DAN", 0, Mui(0), uc, Mui(uc)); // đường mũi bậc
                if (coTruGiua) KichThuoc(true, new List<double> { tru[0], 0, tru[1] }, -100 - 6 * hh.TyLe, (i, p, q) => So(q - p, "0"));
                double g0 = coTruGiua ? (tru[0] + tru[1]) / 2 : sCat / 2, g1 = coTruGiua ? tru[1] : tru[0];
                int soThanh = z0.Count;
                GhiChu("Tay vịn " + TayVinThuong, sCat - 0.35 * b, Mui(sCat - 0.35 * b) + H - tv / 2);
                if (soThanh > 0) GhiChu($"{soThanh} thanh ngang thép tròn D{So(T.CoThanh)}, song song dốc thang, hàn vào trụ", sCat - 0.2 * b, Mui(sCat - 0.2 * b) + z0[soThanh - 1] - Mui(uTru));
                GhiChu($"Trụ ống thép D{So(LanCanThanhNgang.CoTru)}, cách nhau ≤ {So(LanCanThanhNgang.BuocTruMax)}", g1 + LanCanThanhNgang.CoTru / 2, Mui(g1) + 0.3 * H);
                GhiChu(Thep ? $"Trụ giữa kéo xuống dưới mặt bậc {So(LanCanThanhNgang.TruXuongCon)}, hàn vào má cốn thang" : "Bản mã chân trụ 120×120×6 + 4 bulông nở M8 vào bậc", g1 + (Thep ? 10 : 50), (g1 < 0 ? 0 : (Math.Floor(g1 / b) + 1) * hb) - (Thep ? 90 : -3));
                VeGhiChu(uc + 6 * hh.TyLe, h.V0, h.V1);
                if (!Thep)
                {
                    if (KichThuocTayVin() != null) KyHieuCT("B", g0, Mui(g0) + H);
                    KyHieuCT("C", uTru - 45, 3);
                }
            };
            return h;
        }

        private Hinh HinhLanCan(double tl)
        {
            if (T.KieuLanCan == KieuLanCan.ThanhNgang) return HinhLanCanNgang(tl);
            double tlLc = _theoO ? tl : Math.Max(tl, 20);
            double b = T.B, hb = T.H, H = T.CaoLanCan;
            int n = 4;
            var h = new Hinh { TyLe = tlLc, U0 = -200, V0 = -200, U1 = n * b + 250, V1 = Math.Max(n * hb + H + 40, hb + (n * b - 0.5 * b + 100) * hb / b + H), LeTrai = 16, LePhai = 16 + 52, LeDuoi = 6, LeTren = 10, Ten = "CHI TIẾT 2 – LAN CAN, TAY VỊN" };
            h.Ve = hh =>
            {
                var pr = new List<(double, double)>();
                for (int i = 0; i < n; i++) { pr.Add((i * b, i * hb)); pr.Add((i * b, (i + 1) * hb)); }
                pr.Add((n * b, n * hb));
                Da(Thep ? "KT-MC-THAY" : LopVien, pr, false);
                if (!Thep)
                {
                    // Bản thang bên dưới bậc, chặn bằng nét cắt.
                    double dz = T.DayBanThang / Math.Cos(Math.Atan2(hb, b));
                    BeTong("KT-MC-HATCH", new[] { (0.0, -40.0), (n * b, n * hb - 40.0), (n * b, n * hb - 40 - dz), (0.0, -40 - dz) });
                    Duong(LopVien, 0, -40 - dz, n * b, n * hb - 40 - dz); Duong(LopManh, 0, -40, n * b, n * hb - 40);
                    NetCat(0, -40 - dz, 0, 0); NetCat(n * b, n * hb - 40 - dz, n * b, n * hb);
                }
                double Mui(double u) => hb + u * hb / b; // đường mũi bậc
                double u0 = 0.5 * b, u1 = n * b - 0.5 * b;
                double tvTru = KichThuocTayVin()?.H ?? 40;
                // Trụ hai đầu (40×40) và tay vịn.
                foreach (var u in new[] { u0, u1 })
                {
                    double zb = Math.Floor(u / b) * hb + hb;
                    ChuNhat("KT-THANG-LANCAN", u - 20, zb, u + 20, Mui(u) + H - tvTru);
                    ChuNhat("KT-KETCAU", u - 50, zb, u + 50, zb + 6);
                }
                double tv = KichThuocTayVin()?.H ?? 60;
                Da("KT-THANG-LANCAN", new[] { (u0 - 100, Mui(u0 - 100) + H - tv), (u1 + 100, Mui(u1 + 100) + H - tv), (u1 + 100, Mui(u1 + 100) + H), (u0 - 100, Mui(u0 - 100) + H) });
                // Thanh đứng theo khoảng cách cấu hình, đáy cách mũi bậc 60.
                double c = T.CoThanh;
                var dsU = new List<double>();
                for (double u = u0 + T.KhoangCachThanh; u < u1 - T.KhoangCachThanh / 2; u += T.KhoangCachThanh) dsU.Add(u);
                foreach (var u in dsU) ChuNhat("KT-THANG-LANCAN", u - c / 2, Mui(u) + 80, u + c / 2, Mui(u) + H - tv);
                // Thanh dưới chạy song song mũi bậc, thanh đứng hàn lên trên.
                Da("KT-THANG-LANCAN", new[] { (u0 + 20, Mui(u0 + 20) + 60), (u1 - 20, Mui(u1 - 20) + 60), (u1 - 20, Mui(u1 - 20) + 80), (u0 + 20, Mui(u0 + 20) + 80) });
                double gap = T.KheHoLanCan;
                if (dsU.Count >= 2)
                {
                    double ua = dsU[0] + c / 2, ub = dsU[1] - c / 2;
                    KichThuoc(true, new List<double> { ua, ub }, Mui(ub) + H + 120, (i, a, bb) => $"{So(gap)} (≤ {So(_m.QuyTacKienTruc.CauThang.KheHoMax(T.NhomGioiHan, T.KieuLanCan, T.TrongVanPhong))})");
                }
                GhiChu(T.VatLieuLanCan, dsU.Count > 1 ? dsU[dsU.Count / 2] : (u0 + u1) / 2, Mui((u0 + u1) / 2) + H / 2);
                // Cao lan can tính từ mũi bậc.
                double uc = u1 + 160;
                KichThuoc(false, new List<double> { Mui(u1), Mui(u1) + H }, uc + 60, (i, a, bb) => So(H, "0"));
                Duong("KT-COTCAO-DAN", u1, Mui(u1), uc + 60, Mui(u1));
                GhiChu("Tay vịn " + TayVinThuong, u0 + b, Mui(u0 + b) + H - tv / 2);
                GhiChu(T.VatLieu == VatLieuCauThang.Btct ? "Bản mã chân trụ 100×100×6 + 4 bulông nở M8 vào bậc" : "Chân trụ hàn bản mã 100×100×6 bắt 4 bulông M10 vào limông", u1, Math.Floor(u1 / b) * hb + hb + 3);
                VeGhiChu(h.U1 + 6 * hh.TyLe, h.V0, h.V1);
                if (!Thep)
                {
                    if (KichThuocTayVin() != null) KyHieuCT("B", u0 + 1.6 * b, Mui(u0 + 1.6 * b) + H);
                    KyHieuCT("C", u0 - 45, hb + 3);
                }
            };
            return h;
        }

        // ───────────────────────────── 5. thép: liên kết cốn thang ─────────────────────────────

        private Hinh HinhLienKet(double tl)
        {
            double H = Math.Max(T.Limong.H, 100), Hd = Math.Max(T.DamChieuNghi.H, 150), Bd = Math.Max(T.DamChieuNghi.B, 60);
            double goc = Math.Atan2(T.H, T.B);
            double L = 650;
            var h = new Hinh { TyLe = tl, U0 = -250, V0 = -350, U1 = 2 * L + 450, V1 = L * Math.Tan(goc) + H + 350, LeTrai = 14, LePhai = 14 + 52, LeDuoi = 16, Ten = "CHI TIẾT 3, 4 – LIÊN KẾT CỐN THANG" };
            h.Ve = hh =>
            {
                double cos = Math.Cos(goc), tan = Math.Tan(goc);
                // (4) Chân thang: limông tựa bản đế trên sàn BTCT, bulông nở.
                To("KT-MC-HATCH", new[] { (-200.0, -300.0), (L, -300.0), (L, 0.0), (-200.0, 0.0) }, MauToMau.BeTong, MauVatLieu.ChiTiet(1));
                Da("KT-MC-CAT", new[] { (-200.0, -300.0), (L, -300.0), (L, 0.0), (-200.0, 0.0) });
                ChuNhat("KT-KETCAU", -20, 0, 260, 12);
                var a0 = (0.0, 12.0); var a1 = (L - 100, 12 + (L - 100) * tan);
                Da("KT-KETCAU", new[] { (0.0, 12.0), (0.0, 12 + H / cos), (L - 100, 12 + H / cos + (L - 100) * tan), a1 });
                foreach (var u in new[] { 40.0, 200.0 }) { Duong("KT-KETCAU", u, -180, u, 40); Tron("KT-KETCAU", u, 20, 8); }
                GhiChu("Bản đế 280×200×12 + 4 bulông nở M12 dài 150", 130, 6);
                GhiChu("Sàn / nền BTCT", L - 200, -150);
                // (3) Đầu trên: limông bắt bản mã vào dầm chiếu tới (tiết diện cắt).
                double ox = L + 200, oz = 0;
                double zTop = oz + (L) * tan + H;
                ChuNhat("KT-MC-CAT", ox + L, zTop - Hd, ox + L + Bd, zTop);
                To("KT-MC-HATCH", new[] { (ox + L, zTop - Hd), (ox + L + Bd, zTop - Hd), (ox + L + Bd, zTop), (ox + L, zTop) }, MauToMau.GachCheo, 1.0);
                ChuNhat("KT-KETCAU", ox + L - 12, zTop - Hd + 10, ox + L, zTop - 10);
                Da("KT-KETCAU", new[] { (ox, oz + 0.0), (ox + L - 12, oz + (L - 12) * tan), (ox + L - 12, oz + (L - 12) * tan + H / cos), (ox, oz + H / cos) });
                foreach (var z in new[] { zTop - Hd + 50, zTop - 50 }) { Duong("KT-KETCAU", ox + L - 60, z, ox + L + Bd, z); Tron("KT-KETCAU", ox + L - 40, z, 9); }
                GhiChu("Bản mã đầu limông PL 10, 4 bulông M16 cấp 8.8", ox + L - 6, zTop - Hd / 2);
                GhiChu("Dầm chiếu tới " + T.DamChieuNghi.Ten, ox + L + Bd / 2, zTop - Hd + 20);
                GhiChu("Limông " + T.Limong.Ten, ox + L / 2, oz + L / 2 * tan + H / 2 / cos);
                Chu("CHÂN THANG (4)", L / 2 - 100, -300 - 60, 2.2, CanLe.GiuaTren, kieu: "NX_TIEUDE");
                Chu("ĐẦU TRÊN (3)", ox + L / 2, -300 - 60, 2.2, CanLe.GiuaTren, kieu: "NX_TIEUDE");
                VeGhiChu(h.U1 + 6 * hh.TyLe, h.V0, h.V1);
            };
            return h;
        }

        // ───────────────────────────── 6. thép: bậc thép chống trượt ─────────────────────────────

        private Hinh HinhBacThep(double tl)
        {
            double b = T.B, w = T.RongVe;
            var h = new Hinh { TyLe = tl, U0 = -200, V0 = -b - 330, U1 = w + 120, V1 = b + 250, LeTrai = 14, LePhai = 14 + 52, LeDuoi = 16, Ten = "CHI TIẾT 5 – BẬC THÉP CHỐNG TRƯỢT" };
            h.Ve = hh =>
            {
                // Mặt bằng tấm bậc: w × (b + 30), vân chống trượt, lỗ bulông.
                double d = b + 30;
                var tam = new[] { (0.0, 0.0), (w, 0.0), (w, d), (0.0, d) };
                Da("KT-MC-CAT", tam);
                To("KT-THANG-HATCH", tam, MauToMau.LuoiCheo, 1.5);
                Duong("KT-MC-THAY", 0, 40, w, 40);
                foreach (var u in new[] { 30.0, w - 30 }) foreach (var v in new[] { d * 0.3, d * 0.7 }) Tron("KT-KETCAU", u, v, 7);
                KichThuoc(true, new List<double> { 0, w }, d + 120);
                KichThuoc(false, new List<double> { 0, d }, -110);
                // Mặt cắt tấm (bên phải).
                double ox = 0, oz = -250, t = Math.Max(T.DayBacThep, 0.5 * hh.TyLe);
                Da("KT-MC-CAT", new[] { (ox, oz), (ox + d, oz), (ox + d, oz - t), (ox + t, oz - t), (ox + t, oz - 40), (ox, oz - 40) });
                To("KT-MC-HATCH", new[] { (ox, oz), (ox + d, oz), (ox + d, oz - t), (ox, oz - t) }, MauToMau.Dac);
                Chu("MẶT CẮT TẤM BẬC", ox + d + 60, oz - 20, 2.0, CanLe.TraiGiua, kieu: "NX_TIEUDE");
                GhiChu($"Thép tấm chống trượt (tấm nhám) dày {So(T.DayBacThep)}, vân nổi 2 mm", w / 2, d / 2);
                GhiChu("Mép trước gấp xuống 40, sơn vàng cảnh báo", w * 0.8, 20);
                GhiChu("Lỗ bulông bắt vào bản mã", w - 30, d * 0.7);
                VeGhiChu(h.U1 + 4 * hh.TyLe, h.V0, h.V1);
            };
            return h;
        }

        // ───────────────────────────── bảng ─────────────────────────────

        protected override List<BangChuanBi> ChuanBiBang()
        {
            double W = _c.KhungTen.Rong;
            var g = _m.QuyTacKienTruc.CauThang.LayGioiHan(T.NhomGioiHan);
            var ds = new List<BangChuanBi>();
            var tam = new ToGiay(new ToBanVe(), _c);

            var ts = new BangChuanBi { TieuDe = $"THÔNG SỐ THANG {T.Ma}", Cot = new() { new(62), new(W - 62) }, HHang = 5 };
            string tang = T.TrongVanPhong ? $"Tầng {_ds[0].TangChan} → tầng {_ds[_ds.Count - 1].TangDinh}, {CaoDo(_ds[0].ZChan)} → {CaoDo(_ds[_ds.Count - 1].ZDinh)}" : $"{CaoDo(T.ZChan)} → {CaoDo(T.ZDinh)}";
            ts.Hang.Add(new[] { "Loại, vật liệu", Viet(BoTriKienTruc.TenLoai(T)) + ", " + BoTriKienTruc.TenVatLieu(T.VatLieu) });
            if (T.MoTa.Length > 0) ts.Hang.Add(new[] { "Công năng", T.MoTa });
            ts.Hang.Add(new[] { "Phạm vi", tang });
            ts.Hang.Add(new[] { "Số bậc mỗi đợt", $"{T.SoBac} bậc ({string.Join(" + ", T.Ve.Select(v => v.SoBac))})" });
            ts.Hang.Add(new[] { "Chiều cao bậc h", $"{So(T.ChieuCao, "0")} / {T.SoBac} = {So(T.H, "0.0")} mm (chia đều)" });
            ts.Hang.Add(new[] { "Bề rộng mặt bậc b", So(T.B) + " mm" + (g.TongMax > 0 ? $"; 2h + b = {So(T.Tong2hb, "0")} mm" : "") });
            ts.Hang.Add(new[] { "Góc dốc", So(T.DoDoc, "0.0") + "°" });
            ts.Hang.Add(new[] { "Bề rộng vế", So(T.RongVe) + " mm" + (T.Loai is LoaiCauThang.HaiVe or LoaiCauThang.BaVeChuU ? $"; giếng thang {So(T.Gieng)} mm" : "") });
            if (T.ChieuNghi.Any(c => !c.LaChieuToi)) ts.Hang.Add(new[] { "Chiếu nghỉ", string.Join("; ", T.ChieuNghi.Where(c => !c.LaChieuToi).Select(c => $"{So(c.S1 - c.S0)}×{So(c.T1 - c.T0)} tại {CaoDo(c.Z)}")) });
            ts.Hang.Add(new[] { "Lan can", $"{(T.KieuLanCan == KieuLanCan.ThanhDung ? "Thanh đứng" : "Thanh ngang")} cao {So(T.CaoLanCan)}, @{So(T.KhoangCachThanh)}, khe hở {So(T.KheHoLanCan)} mm" });
            ts.Hang.Add(new[] { "Tay vịn", T.TayVin });
            if (T.VatLieu == VatLieuCauThang.Btct)
            {
                ts.Hang.Add(new[] { "Bản thang BTCT", $"dày {So(T.DayBanThang)} mm" });
                ts.Hang.Add(new[] { "Dầm chiếu nghỉ", T.DamChieuNghi.Ten });
            }
            else
            {
                ts.Hang.Add(new[] { T.VatLieu == VatLieuCauThang.ThepXuongCa ? "Dầm xương cá" : "Limông (cốn thang)", T.Limong.Ten });
                ts.Hang.Add(new[] { "Dầm chiếu nghỉ / chiếu tới", T.DamChieuNghi.Ten });
                ts.Hang.Add(new[] { "Bậc thép", $"tấm chống trượt dày {So(T.DayBacThep)}" });
            }
            ts.Hang.Add(new[] { "Nguồn tiết diện", T.NguonTietDien });
            ds.Add(ts);

            var kt = new BangChuanBi { TieuDe = "KIỂM TRA", CoHangTieuDe = true, Cot = new() { new(62), new(45, true), new(48, true), new(W - 155, true) }, HHang = 5 };
            kt.Hang.Add(new[] { "MỤC", "GIÁ TRỊ", "GIỚI HẠN", "KẾT QUẢ" });
            foreach (var ct in _ds)
                foreach (var k in ct.KiemTra.Where(k => k.GioiHan != ""))
                {
                    if (ct != _ds[0] && k.Dat) continue;
                    kt.Hang.Add(new[] { k.Ten + (ct != _ds[0] ? $" (T{ct.TangChan})" : ""), k.GiaTri, k.GioiHan, k.Dat ? "Đạt" : "KHÔNG ĐẠT" });
                }
            ds.Add(kt);

            // Thống kê bậc: hai cột song song (bậc, vế, cao độ mặt bậc, khoảng cách từ cổ bậc đầu theo đường đi).
            var tk = new BangChuanBi { TieuDe = $"THỐNG KÊ BẬC THANG {T.Ma}", CoHangTieuDe = true, HHang = 4.6 };
            var bac = new List<string[]>();
            foreach (var ct in _ds)
            {
                int vi = 0;
                foreach (var v in ct.Ve)
                {
                    vi++;
                    for (int i = 0; i < v.SoBac; i++)
                    {
                        int so = bac.Count + 1;
                        bool cuoi = i == v.SoBac - 1;
                        string z = CaoDo(v.ZBac[i]) + (cuoi ? (vi < ct.Ve.Count ? " (CN)" : " (SÀN)") : "");
                        bac.Add(new[] { so.ToString(), (_ds.Count > 1 ? $"T{ct.TangChan}." : "") + vi, z });
                    }
                }
            }
            // Thang nhiều tầng (nhiều bậc): ba cặp cột để bảng không tràn xuống khung tên.
            int nc = bac.Count > 50 ? 3 : 2;
            double c1 = nc == 3 ? 10 : 12, c2 = nc == 3 ? 11 : 12, rc = W / nc;
            tk.Cot = new();
            var tieuDe = new List<string>();
            for (int k = 0; k < nc; k++)
            {
                double c3 = (k == nc - 1 ? W - rc * (nc - 1) : rc) - c1 - c2;
                tk.Cot.Add(new(c1, true)); tk.Cot.Add(new(c2, true)); tk.Cot.Add(new(c3, true));
                tieuDe.AddRange(new[] { "BẬC", "VẾ", nc == 3 ? "CAO ĐỘ" : "CAO ĐỘ MẶT BẬC" });
            }
            tk.Hang.Add(tieuDe.ToArray());
            int nh = (bac.Count + nc - 1) / nc;
            for (int i = 0; i < nh; i++)
            {
                var hang = new List<string>();
                for (int k = 0; k < nc; k++) hang.AddRange(i + k * nh < bac.Count ? bac[i + k * nh] : new[] { "", "", "" });
                tk.Hang.Add(hang.ToArray());
            }
            ds.Add(tk);

            if (!Thep)
            {
                var bct = new BangChuanBi { TieuDe = "BẢNG CẤU TẠO", CoHangTieuDe = true, Cot = new() { new(14, true), new(W - 14) }, HHang = 5 };
                bct.Hang.Add(new[] { "KÝ HIỆU", "CẤU TẠO (từ trên xuống)" });
                bct.Hang.Add(new[] { "ST1", $"Bậc thang: đá granite mặt bậc dày 20, cổ bậc dày 20, mũi bậc xẻ 2 rãnh chống trượt; vữa xi măng M75 dày 20; bậc xây gạch đặc VXM M75; bản thang BTCT dày {So(T.DayBanThang)}; trát trần VXM M75 dày 15, sơn nước" });
                bct.Hang.Add(new[] { "ST2", $"Chiếu nghỉ: đá granite dày 20; vữa lót VXM M75 dày 20; bản chiếu nghỉ BTCT dày {So(T.DayBanThang)}; dầm chiếu nghỉ {T.DamChieuNghi.Ten}; trát trần VXM M75 dày 15, sơn nước" });
                bct.Hang.Add(new[] { "S2", "Sàn tầng: gạch ceramic 600×600; vữa lót VXM M75 dày 20; sàn BTCT; trát trần / trần thạch cao khung xương nổi" });
                bct.Hang.Add(new[] { "N1", "Nền tầng 1: gạch ceramic 600×600; vữa lót VXM M75 dày 20; bê tông lót đá 4×6 M150 dày 100; cát tôn nền tưới nước đầm kỹ; đất tự nhiên đầm chặt" });
                bct.Hang.Add(new[] { "Lan can", $"{(T.KieuLanCan == KieuLanCan.ThanhDung ? "Thanh đứng" : "Thanh ngang")} cao {So(T.CaoLanCan)}, @{So(T.KhoangCachThanh)}; tay vịn {TayVinThuong}" });
                ds.Add(bct);
            }

            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            var dong = new List<string> { "Kích thước ghi bằng mm, cao độ ghi bằng m. Chiều cao bậc chia đều theo chiều cao tầng; số bậc × h = chiều cao tầng." };
            var cauTao = _m.QuyTacKienTruc.CauThang.CauTao;
            bool ngang = T.KieuLanCan == KieuLanCan.ThanhNgang;
            if (cauTao.TryGetValue(T.VatLieu.ToString(), out var ctao)) dong.AddRange(ctao.Where(d => !ngang || !d.StartsWith("Lan can thanh đứng", StringComparison.Ordinal)));
            if (ngang && cauTao.TryGetValue("LanCanThanhNgang", out var ctLc)) dong.AddRange(ctLc);
            dong.Add("Giới hạn kiểm tra: " + g.Nguon);
            var lq = _toLienQuan.Select(kv => $"{kv.Key} (tờ {kv.Value})").ToList();
            if (lq.Count > 0) dong.Add("Vị trí thang trên mặt bằng: " + string.Join(", ", lq) + ". Ký hiệu chi tiết (vòng tròn) trên mặt cắt A-A và trên các chi tiết chỉ các hình của tờ chi tiết thang này.");
            dong.Add("Bản vẽ sinh tự động từ mô hình công trình. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.");
            for (int i = 0; i < dong.Count; i++) gc.Hang.Add(new[] { (i + 1) + ".", dong[i] });
            ds.Add(gc);
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b.HHang ?? 5.5);
            return ds;
        }

        private static string Viet(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
