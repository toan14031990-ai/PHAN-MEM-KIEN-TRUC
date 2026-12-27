using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Mốc 4: cầu thang. Chia bậc, xếp vế và chiếu nghỉ (trong ô thang văn phòng hoặc theo góc + hướng), lan can,
    /// tiết diện sơ bộ, kiểm tra (h, b, 2h + b, độ dốc, số bậc một vế, bề rộng vế, thông thuỷ, lan can, khớp chiều cao tầng).</summary>
    public sealed partial class BoTriKienTruc
    {
        private const double LechLanCan = 50; // tim tay vịn cách mép vế

        private static string S(double v, string f = "0.#") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        private void DungCauThang()
        {
            var q = _q.CauThang;
            var vp = _ct.KhoiVanPhong;
            var ds = _kt.CauThang.Select((t, i) => (T: t, Path: $"kienTruc.cauThang[{i}]")).ToList();
            if (vp != null && vp.SoTang >= 2 && _kq.OThang.Count > 0 && !ds.Any(x => x.T.TrongOThangVanPhong))
            {
                for (int i = _kq.OThang.Count - 1; i >= 0; i--)
                    ds.Insert(0, (new CauThangKhaiBao { Loai = LoaiCauThang.HaiVe, VatLieu = VatLieuCauThang.Btct, TrongOThangVanPhong = true, SoOThang = i + 1,
                        MoTa = _kq.OThang.Count > 1 ? $"Thang bộ khối văn phòng (ô thang {i + 1})" : "Thang bộ khối văn phòng" }, "khoiVanPhong.thang"));
                _tb.ThongTin("khoiVanPhong.thang", $"Chưa khai báo cầu thang: tự bố trí thang 2 vế BTCT trong {(_kq.OThang.Count > 1 ? $"{_kq.OThang.Count} ô thang" : "ô thang")} văn phòng (sửa trong kienTruc.cauThang).");
            }
            else if (vp != null && vp.SoTang >= 2 && _kq.OThang.Count > 1)
            {
                // Có khai báo thang văn phòng nhưng còn ô thang trống: đặt thang giống thang đã khai báo.
                var mau = ds.First(x => x.T.TrongOThangVanPhong);
                for (int i = 0; i < _kq.OThang.Count; i++)
                {
                    if (ds.Any(x => x.T.TrongOThangVanPhong && (x.T.SoOThang ?? 1) == i + 1)) continue;
                    var ban = LuuTru.JsonTuyChon.Doc<CauThangKhaiBao>(LuuTru.JsonTuyChon.Ghi(mau.T));
                    ban.Ma = null; ban.SoOThang = i + 1;
                    ds.Add((ban, mau.Path));
                    _tb.ThongTin("khoiVanPhong.thang", $"Ô thang {i + 1} chưa có cầu thang khai báo: đặt thang giống {mau.Path}.");
                }
            }
            var maDaCo = new HashSet<string>(ds.Where(x => !string.IsNullOrWhiteSpace(x.T.Ma)).Select(x => x.T.Ma!));
            int dem = 0;
            string MaMoi() { string m; do m = "T" + (++dem); while (maDaCo.Contains(m)); maDaCo.Add(m); return m; }

            foreach (var (t, path) in ds)
            {
                if (!KiemTraNhapThang(t, path)) continue;
                string ma = string.IsNullOrWhiteSpace(t.Ma) ? MaMoi() : t.Ma!;
                if (t.TrongOThangVanPhong)
                {
                    if (vp == null || _kq.OThang.Count == 0) { _tb.Loi(path + ".trongOThangVanPhong", "Công trình không có khối văn phòng nên không có ô thang để đặt cầu thang."); continue; }
                    int so = t.SoOThang ?? 1;
                    if (so < 1 || so > _kq.OThang.Count) { _tb.Loi(path + ".soOThang", $"Văn phòng có {_kq.OThang.Count} ô thang, không có ô thang số {so}."); continue; }
                    int tu = t.TuTang ?? 1, den = t.DenTang ?? vp.SoTang;
                    if (tu < 1 || den > vp.SoTang || den <= tu) { _tb.Loi(path + ".denTang", $"Tầng {tu} → {den} không hợp lệ: khối văn phòng có {vp.SoTang} tầng, tầng đến phải lớn hơn tầng chân."); continue; }
                    for (int k = tu; k < den; k++)
                    {
                        double z0 = vp.CotNenTang1 + Enumerable.Range(1, k - 1).Sum(i => vp.CaoTang(i));
                        var ct = TaoThang(t, path, ma, z0, z0 + vp.CaoTang(k));
                        ct.TrongVanPhong = true; ct.TangChan = k; ct.TangDinh = k + 1; ct.OThang = so - 1;
                        if (!XepTrongOThang(ct, t, path)) continue;
                        HoanTatThang(ct, t, path);
                    }
                }
                else
                {
                    if (t.Goc == null) { _tb.Loi(path + ".goc", "Chưa nhập góc chân thang { \"x\": …, \"y\": … } (mm, gốc giao trục 1-A)."); continue; }
                    if (t.CaoDoDinh == null) { _tb.Loi(path + ".caoDoDinh", "Chưa nhập cao độ đỉnh thang (mặt sàn đến), mm."); continue; }
                    double z0 = t.CaoDoChan ?? 0, z1 = t.CaoDoDinh.Value;
                    if (z1 - z0 < 300) { _tb.Loi(path + ".caoDoDinh", $"Cao độ đỉnh {DinhDang.Mm(z1)} phải cao hơn chân thang {DinhDang.Mm(z0)} ít nhất 300 mm."); continue; }
                    var ct = TaoThang(t, path, ma, z0, z1);
                    var u = t.Huong switch { HuongThang.XDuong => new Diem2(1, 0), HuongThang.XAm => new Diem2(-1, 0), HuongThang.YDuong => new Diem2(0, 1), _ => new Diem2(0, -1) };
                    ct.Goc = new Diem2(t.Goc.X, t.Goc.Y); ct.U = u;
                    ct.V = t.Quay == ChieuQuayThang.Trai ? u.Xoay90 : u.Xoay90 * -1;
                    XepThang(ct, t, path, null, null);
                    HoanTatThang(ct, t, path);
                }
            }
        }

        private bool KiemTraNhapThang(CauThangKhaiBao t, string path)
        {
            bool ok = true;
            void Duong(double? v, string o, string ten) { if (v is double x && x <= 0) { _tb.Loi(path + "." + o, $"{ten} phải lớn hơn 0 (mm)."); ok = false; } }
            Duong(t.RongVe, "rongVe", "Bề rộng vế");
            Duong(t.ChieuCaoBac, "chieuCaoBac", "Chiều cao bậc");
            Duong(t.RongMatBac, "rongMatBac", "Bề rộng mặt bậc");
            Duong(t.SauChieuToi, "sauChieuToi", "Chiều sâu chiếu tới");
            Duong(t.ChieuNghi?.Sau, "chieuNghi.sau", "Chiều sâu chiếu nghỉ");
            Duong(t.LanCan?.Cao, "lanCan.cao", "Chiều cao lan can");
            Duong(t.LanCan?.KhoangCach, "lanCan.khoangCach", "Khoảng cách thanh lan can");
            if (t.SoBac is int n && n < 3) { _tb.Loi(path + ".soBac", "Số bậc phải từ 3 trở lên."); ok = false; }
            if (t.GiengThang is double g && g < 0) { _tb.Loi(path + ".giengThang", "Khe giếng thang không được âm."); ok = false; }
            if (t.Loai == LoaiCauThang.Xoan && t.TrongOThangVanPhong) { _tb.Loi(path + ".loai", "Thang xoắn chưa hỗ trợ đặt trong ô thang văn phòng; hãy nhập góc (tâm thang) để đặt tự do."); ok = false; }
            if (t.Loai == LoaiCauThang.ThepDocDung && t.VatLieu == VatLieuCauThang.Btct) { _tb.Loi(path + ".vatLieu", "Thang dốc đứng là thang thép: chọn vatLieu ThepBan hoặc ThepXuongCa."); ok = false; }
            return ok;
        }

        /// <summary>Chia bậc: số bậc, chiều cao bậc (chia đều), bề rộng mặt bậc, bề rộng vế, thông số lan can.</summary>
        private CauThangDinhVi TaoThang(CauThangKhaiBao t, string path, string ma, double z0, double z1)
        {
            var q = _q.CauThang;
            string nhom = QuyTacCauThang.NhomGioiHan(t);
            var g = q.LayGioiHan(nhom);
            double H = z1 - z0;
            int n = t.SoBac ?? TinhBacThang.ChonSoBac(H, g, t.ChieuCaoBac, t.Loai is LoaiCauThang.HaiVe);
            double h = TinhBacThang.ChieuCaoBac(H, n);
            if (t.ChieuCaoBac is double hm && Math.Abs(hm - h) > 0.5)
                _tb.ThongTin(path + ".chieuCaoBac", $"Thang {ma}: chia đều {DinhDang.Mm(H)} thành {n} bậc nên chiều cao bậc là {S(h, "0.0")} mm (nhập {S(hm)} mm).");
            double b = t.RongMatBac ?? TinhBacThang.ChonRongMatBac(h, g);
            var m = q.MacDinh;
            bool thep = t.VatLieu != VatLieuCauThang.Btct;
            double w = t.RongVe ?? (t.Loai == LoaiCauThang.ThepDocDung ? m.RongVeDocDung : thep ? m.RongVeThep : m.RongVeVanPhong);
            var lc = t.LanCan;
            // Mặc định: thang văn phòng BTCT lan can thanh đứng; thang thép và thang trong xưởng lan can thanh ngang theo mẫu. Khai báo kiểu nào lấy số liệu kiểu đó.
            var kieuLc = lc?.Kieu ?? (thep || !t.TrongOThangVanPhong ? m.LanCanThep.Kieu : m.LanCanVanPhong.Kieu);
            var lcMd = kieuLc == m.LanCanThep.Kieu ? m.LanCanThep : m.LanCanVanPhong;
            return new CauThangDinhVi
            {
                Ma = ma, Loai = t.Loai, VatLieu = t.VatLieu, MoTa = t.MoTa ?? "", NhomGioiHan = nhom, Nguon = path,
                ZChan = z0, ZDinh = z1, SoBac = n, H = h, B = b, RongVe = w,
                Gieng = t.GiengThang ?? (thep ? m.GiengThep : m.GiengBtct),
                SauChieuNghi = Math.Max(t.ChieuNghi?.Sau ?? m.SauChieuNghiMin, t.ChieuNghi?.Sau != null ? 0 : w),
                KieuLanCan = kieuLc, CaoLanCan = lc?.Cao ?? lcMd.Cao, KhoangCachThanh = lc?.KhoangCach ?? lcMd.KhoangCach,
                CoThanh = lc?.CoThanh ?? lcMd.CoThanh, VatLieuLanCan = lc?.VatLieu ?? lcMd.VatLieu, TayVin = lc?.TayVin ?? lcMd.TayVin,
                DaySan = thep ? m.DaySanThep : m.DaySanVanPhong, DayBacThep = q.TietDien.DayBacThep,
            };
        }

        /// <summary>Đặt thang trong ô thang văn phòng: vế đầu bắt đầu phía hành lang, chiếu nghỉ áp tường cuối ô.</summary>
        private bool XepTrongOThang(CauThangDinhVi ct, CauThangKhaiBao t, string path)
        {
            var o = _kq.OThang[ct.OThang];
            int tang = ct.TangChan;
            // Mặt trong các cạnh ô thang: trừ nửa chiều dày tường nằm trên cạnh (cạnh phía hành lang để trống).
            double Lui(bool doc, double c, double a, double b)
            {
                double m = 0;
                foreach (var w in _kq.Tuong.Where(w => w.CoTang(tang) && w.Ngang != doc))
                {
                    double tim = doc ? w.Dau.X : w.Dau.Y;
                    if (Math.Abs(tim - c) > 1) continue;
                    double wa = doc ? Math.Min(w.Dau.Y, w.Cuoi.Y) : Math.Min(w.Dau.X, w.Cuoi.X), wb = doc ? Math.Max(w.Dau.Y, w.Cuoi.Y) : Math.Max(w.Dau.X, w.Cuoi.X);
                    if (Math.Min(b, wb) - Math.Max(a, wa) < 1) continue;
                    m = Math.Max(m, w.Day / 2);
                }
                return m;
            }
            var hl = o.HuongHanhLang;
            double x0 = o.X0 + (hl.X < -0.5 ? 0 : Lui(true, o.X0, o.Y0, o.Y1)), x1 = o.X1 - (hl.X > 0.5 ? 0 : Lui(true, o.X1, o.Y0, o.Y1));
            double y0 = o.Y0 + (hl.Y < -0.5 ? 0 : Lui(false, o.Y0, o.X0, o.X1)), y1 = o.Y1 - (hl.Y > 0.5 ? 0 : Lui(false, o.Y1, o.X0, o.X1));

            // Hướng vế: ưu tiên vuông góc hành lang (đi thẳng từ hành lang vào), không đủ dài thì chạy dọc ô.
            double DaiCan() => ct.Loai switch
            {
                LoaiCauThang.HaiVe => ct.SauChieuNghi + (TinhBacThang.ChiaVe(ct.SoBac, 2)[0] - 1) * ct.B,
                LoaiCauThang.BaVeChuU => ct.RongVe + (int)Math.Ceiling((ct.SoBac - 3) / 2.0) * ct.B,
                _ => (ct.SoBac - 1) * ct.B + ct.SauChieuNghi * (TinhBacThang.SoVeToiThieu(ct.SoBac, ct.H, _q.CauThang.LayGioiHan(ct.NhomGioiHan).SoBacVeMax, _q.CauThang.LayGioiHan(ct.NhomGioiHan).CaoVeMax) - 1) + 1000,
            };
            // Ứng viên: (gốc, U, V, Ls, Wt)
            var ungVien = new List<(Diem2 Goc, Diem2 U, Diem2 V, double Ls, double Wt)>();
            Diem2 u = hl * -1;
            // Cạnh phía hành lang
            double sHl = hl.X > 0.5 ? x1 : hl.X < -0.5 ? x0 : hl.Y > 0.5 ? y1 : y0;
            bool hlTheoX = Math.Abs(hl.X) > 0.5;
            double ls1 = hlTheoX ? x1 - x0 : y1 - y0, wt1 = hlTheoX ? y1 - y0 : x1 - x0;
            foreach (var vv in new[] { u.Xoay90, u.Xoay90 * -1 })
            {
                // gốc: góc trên cạnh hành lang, phía t = 0 ngược hướng V
                double tGoc = hlTheoX ? (vv.Y > 0 ? y0 : y1) : (vv.X > 0 ? x0 : x1);
                var goc = hlTheoX ? new Diem2(sHl, tGoc) : new Diem2(tGoc, sHl);
                ungVien.Add((goc, u, vv, ls1, wt1));
            }
            // Chạy dọc hành lang (khi ô sâu không đủ): U song song cạnh hành lang, V hướng vào trong (ra xa hành lang).
            foreach (var uu in new[] { u.Xoay90, u.Xoay90 * -1 })
            {
                var vv = u;
                double sGoc = hlTheoX ? (uu.Y > 0 ? y0 : y1) : (uu.X > 0 ? x0 : x1);
                var goc = hlTheoX ? new Diem2(sHl, sGoc) : new Diem2(sGoc, sHl);
                ungVien.Add((goc, uu, vv, wt1, ls1));
            }
            // Chọn ứng viên đủ chỗ, ít vướng cột nhất (vế đầu xa cột).
            (Diem2 Goc, Diem2 U, Diem2 V, double Ls, double Wt) chon = ungVien[0];
            double diemTot = double.MaxValue;
            foreach (var c in ungVien)
            {
                double rongCan = ct.Loai == LoaiCauThang.HaiVe || ct.Loai == LoaiCauThang.BaVeChuU ? 2 * Math.Min(ct.RongVe, (c.Wt - ct.Gieng) / 2) + ct.Gieng : Math.Min(ct.RongVe, c.Wt);
                double thieu = Math.Max(0, DaiCan() - c.Ls) * 10 + Math.Max(0, 2 * _q.CauThang.LayGioiHan(ct.NhomGioiHan).RongVeMin + ct.Gieng - c.Wt) * 10;
                // Vướng cột: cột nằm trong dải vế đầu (t ∈ [0, w]) bị phạt.
                double vuong = 0;
                foreach (var cot in _cot)
                {
                    var d = new Diem2(cot.X, cot.Y) - c.Goc;
                    double s = d.Nhan(c.U), tt = d.Nhan(c.V);
                    if (s > -500 && s < c.Ls + 500 && tt > -500 && tt < Math.Min(ct.RongVe, c.Wt / 2) + 300) vuong += 1;
                }
                double diem = thieu + vuong + (ungVien.IndexOf(c) >= 2 ? 0.5 : 0);
                if (diem < diemTot - 1e-9) { diemTot = diem; chon = c; }
            }
            ct.Goc = chon.Goc; ct.U = chon.U; ct.V = chon.V;
            XepThang(ct, t, path, chon.Ls, chon.Wt);
            return true;
        }

        /// <summary>Xếp vế, chiếu nghỉ, chiếu tới theo hệ cục bộ. <paramref name="Ls"/>, <paramref name="Wt"/>: kích thước ô (null: thang tự do).</summary>
        private void XepThang(CauThangDinhVi ct, CauThangKhaiBao t, string path, double? Ls, double? Wt, bool buong = false)
        {
            var g = _q.CauThang.LayGioiHan(ct.NhomGioiHan);
            var m = _q.CauThang.MacDinh;
            double w = ct.RongVe, gi = ct.Gieng, b = ct.B, h = ct.H;
            double Lt = t.SauChieuToi ?? Math.Max(m.SauChieuToi, w);
            bool o = Ls != null;
            int n = ct.SoBac;

            // Chỉnh bề rộng vế theo bề rộng ô.
            if (Wt is double wt)
            {
                double can = ct.Loai is LoaiCauThang.HaiVe or LoaiCauThang.BaVeChuU ? 2 * w + gi : w;
                if (can > wt + 1)
                {
                    double wMoi = ct.Loai is LoaiCauThang.HaiVe or LoaiCauThang.BaVeChuU ? Math.Floor((wt - gi) / 2 / 10) * 10 : Math.Floor(wt / 10) * 10;
                    _tb.ThongTin(path + ".rongVe", $"Thang {ct.Ma}: ô thang rộng {DinhDang.Mm(wt)} nên bề rộng vế giảm từ {DinhDang.Mm(w)} còn {DinhDang.Mm(wMoi)}.");
                    ct.RongVe = w = wMoi;
                }
                else if (t.RongVe == null && ct.Loai is LoaiCauThang.HaiVe or LoaiCauThang.BaVeChuU)
                {
                    // Tận dụng bề rộng ô: chia đều phần thừa cho hai vế (làm tròn 10 mm).
                    ct.RongVe = w = Math.Floor((wt - gi) / 2 / 10) * 10;
                }
                if (ct.Loai == LoaiCauThang.HaiVe && t.ChieuNghi?.Sau == null) ct.SauChieuNghi = Math.Max(m.SauChieuNghiMin, w);
            }

            Diem2 PL(double s, double tt) => ct.P(s, tt);
            List<Diem2> Chu(double s0, double s1, double t0, double t1) => new() { PL(s0, t0), PL(s1, t0), PL(s1, t1), PL(s0, t1) };
            ChieuNghiDinhVi CN(double s0, double s1, double t0, double t1, double z, bool toi = false) => new()
            {
                Bien = Chu(Math.Min(s0, s1), Math.Max(s0, s1), Math.Min(t0, t1), Math.Max(t0, t1)), Z = z, LaChieuToi = toi,
                S0 = Math.Min(s0, s1), S1 = Math.Max(s0, s1), T0 = Math.Min(t0, t1), T1 = Math.Max(t0, t1), Day = toi ? ct.DaySan : ct.DaySan,
            };
            // Vế thẳng: cổ đầu tại a0 trên trục chạy, đi theo dir; vắt ngang c0..c1. theoS: trục chạy là s.
            VeThangDinhVi Ve(double a0, int dir, double c0, double c1, int soBac, double z0, bool theoS = true)
            {
                Diem2 M(double r, double c) => theoS ? PL(r, c) : PL(c, r);
                var v = new VeThangDinhVi { SoBac = soBac, Z0 = z0, TheoS = theoS, ChieuDaiMatBang = (soBac - 1) * b };
                for (int i = 0; i < soBac; i++)
                {
                    double r = a0 + dir * i * b;
                    v.CoBac.Add((M(r, c0), M(r, c1)));
                    v.ZBac.Add(z0 + (i + 1) * h);
                }
                double a1 = a0 + dir * (soBac - 1) * b;
                v.Bien = new List<Diem2> { M(a0, c0), M(a1, c0), M(a1, c1), M(a0, c1) };
                v.HuongLen = ((M(a1, c0) - M(a0, c0)).DoDai < 1e-6 ? (theoS ? ct.U : ct.V) * dir : (M(a1, c0) - M(a0, c0)).DonVi);
                if (theoS) { v.S0 = a0; v.S1 = a1; v.T0 = Math.Min(c0, c1); v.T1 = Math.Max(c0, c1); }
                else { v.T0 = a0; v.T1 = a1; v.S0 = Math.Min(c0, c1); v.S1 = Math.Max(c0, c1); }
                // Cao độ chuẩn hoá: bậc cuối trùng đúng cao độ (tránh sai số cộng dồn).
                return v;
            }
            void LC(bool chiTren, params (double S, double T)[] d) => ct.LanCan.Add(new LanCanDuong { Diem = d.Select(x => PL(x.S, x.T)).ToList(), ChiTangTren = chiTren });
            const double e = LechLanCan;

            switch (ct.Loai)
            {
                case LoaiCauThang.HaiVe when !o && t.ChieuNghi?.CaoDo == null && (int)Math.Ceiling(n / 2.0) > g.SoBacVeMax:
                {
                    // Tầng cao: thang gấp khúc nhiều đợt trong cùng buồng (vế chạy đi – chạy về, chiếu nghỉ hai đầu), số vế chẵn tự tính
                    // để mỗi vế ≤ số bậc tối đa; vế đầu nhận phần dư (ngắn hơn), các vế sau bằng nhau.
                    int k = Math.Max(2, TinhBacThang.SoVeToiThieu(n, h, g.SoBacVeMax, g.CaoVeMax));
                    if (k % 2 == 1) k++;
                    int q = (int)Math.Ceiling(n / (double)k), n1 = n - (k - 1) * q;
                    while (n1 < 2 && q > 1) { q--; n1 = n - (k - 1) * q; if (q > g.SoBacVeMax) { k += 2; q = (int)Math.Ceiling(n / (double)k); n1 = n - (k - 1) * q; } }
                    double R = (q - 1) * b, R1 = (n1 - 1) * b, Ln = ct.SauChieuNghi, W = 2 * w + gi;
                    double z = ct.ZChan;
                    ct.Ve.Add(Ve(R - R1, 1, 0, w, n1, z)); z += n1 * h;
                    for (int i = 1; i < k; i++)
                    {
                        if (i % 2 == 1) { ct.ChieuNghi.Add(CN(R, R + Ln, 0, W, z)); ct.Ve.Add(Ve(R, -1, w + gi, W, q, z)); }
                        else { ct.ChieuNghi.Add(CN(buong ? -Lt : -Ln, 0, 0, W, z)); ct.Ve.Add(Ve(0, 1, 0, w, q, z)); }
                        z += q * h;
                    }
                    ct.SDauVao = R - R1;
                    ct.ChieuNghi.Add(CN(-Lt, 0, buong ? 0 : w + gi, W, ct.ZDinh, true));
                    LC(false, (R - R1, w - e), (R + e, w - e), (R + e, w + gi + e), (0, w + gi + e));
                    if (!buong) LC(false, (R - R1, e), (R + Ln - e, e), (R + Ln - e, W - e), (-Lt, W - e));
                    _tb.ThongTin(path, $"Thang {ct.Ma}: tầng cao {DinhDang.Mm(ct.ZDinh - ct.ZChan)} → tự chia {k} vế gấp khúc ({n1} + {k - 1} × {q} bậc), {k - 1} chiếu nghỉ, mỗi vế ≤ {g.SoBacVeMax} bậc.");
                    break;
                }
                case LoaiCauThang.HaiVe:
                {
                    var chia = t.ChieuNghi?.CaoDo is double zcn ? new List<int> { (int)Math.Round((zcn - ct.ZChan) / h), 0 } : TinhBacThang.ChiaVe(n, 2);
                    if (chia[1] == 0) chia[1] = n - chia[0];
                    if (chia[0] < 1 || chia[1] < 1) { _tb.Loi(path + ".chieuNghi.caoDo", $"Cao độ chiếu nghỉ phải nằm giữa chân và đỉnh thang {ct.Ma}."); return; }
                    int n1 = chia[0], n2 = chia[1];
                    double R1 = (n1 - 1) * b, R2 = (n2 - 1) * b, Ln = ct.SauChieuNghi, W = 2 * w + gi;
                    double sL = o ? Ls!.Value - Ln : R1, s1 = sL - R1, sArr = sL - R2;
                    if (o && s1 < -1)
                        _tb.CanhBao("khoiVanPhong.thang", $"Thang {ct.Ma}: vế đầu {n1} bậc × {S(b)} + chiếu nghỉ {S(Ln)} = {DinhDang.Mm(R1 + Ln)} dài hơn ô thang {DinhDang.Mm(Ls!.Value)}; tăng chiều dài ô thang (khoiVanPhong.thang.dai) hoặc giảm bề rộng mặt bậc.");
                    double zCn = ct.ZChan + n1 * h;
                    ct.Ve.Add(Ve(s1, 1, 0, w, n1, ct.ZChan));
                    ct.ChieuNghi.Add(CN(sL, sL + Ln, 0, W, zCn));
                    ct.Ve.Add(Ve(sL, -1, w + gi, W, n2, zCn));
                    ct.SDauVao = s1;
                    if (o) ct.ChieuNghi.Add(CN(Math.Min(0, sArr), sArr, 0, W, ct.ZDinh, true));
                    else ct.ChieuNghi.Add(CN(sArr - Lt, sArr, buong ? 0 : w + gi, W, ct.ZDinh, true));
                    // Lan can giếng thang (và mép lỗ sàn tầng trên); thang tự do thêm lan can phía ngoài.
                    LC(false, (s1, w - e), (sL + e, w - e), (sL + e, w + gi + e), (sArr, w + gi + e));
                    if (o) LC(true, (sArr, w + gi + e), (sArr - e, w + gi + e), (sArr - e, e));
                    else if (!buong)
                    {
                        LC(false, (s1, e), (sL + Ln - e, e), (sL + Ln - e, W - e), (sArr - Lt, W - e));
                        LC(false, (sArr, w + gi + e), (sArr - Lt, w + gi + e));
                    }
                    break;
                }
                case LoaiCauThang.BaVeChuU:
                {
                    int nB = Math.Max(3, (int)Math.Round(n * 0.2));
                    nB = Math.Max(nB, n - 2 * g.SoBacVeMax);   // vế đầu và vế cuối không vượt số bậc tối đa
                    if (o) nB = Math.Max(2, Math.Min(nB, (int)Math.Floor((Wt!.Value - 2 * w) / b) + 1));
                    var ac = TinhBacThang.ChiaVe(n - nB, 2);
                    int nA = ac[0], nC = ac[1];
                    double RA = (nA - 1) * b, RB = Math.Max(gi, (nB - 1) * b), RC = (nC - 1) * b, W = 2 * w + RB;
                    double sAe = o ? Ls!.Value - w : RA, sA0 = sAe - RA, sCe = sAe - RC;
                    if (o && sA0 < -1) _tb.CanhBao("khoiVanPhong.thang", $"Thang {ct.Ma}: thang 3 vế dài {DinhDang.Mm(RA + w)} vượt ô thang {DinhDang.Mm(Ls!.Value)}.");
                    double z1 = ct.ZChan + nA * h, z2 = z1 + nB * h;
                    ct.Ve.Add(Ve(sA0, 1, 0, w, nA, ct.ZChan));
                    ct.ChieuNghi.Add(CN(sAe, sAe + w, 0, w, z1));
                    ct.Ve.Add(Ve(w, 1, sAe, sAe + w, nB, z1, theoS: false));
                    ct.Ve[1].ChieuDaiMatBang = RB;
                    ct.ChieuNghi.Add(CN(sAe, sAe + w, w + RB, W, z2));
                    ct.Ve.Add(Ve(sAe, -1, w + RB, W, nC, z2));
                    ct.SDauVao = sA0;
                    if (o) ct.ChieuNghi.Add(CN(Math.Min(0, sCe), sCe, 0, W, ct.ZDinh, true));
                    else ct.ChieuNghi.Add(CN(sCe - Lt, sCe, w + RB, W, ct.ZDinh, true));
                    LC(false, (sA0, w - e), (sAe - e, w - e), (sAe - e, w + RB + e), (sCe, w + RB + e));
                    if (!o)
                    {
                        LC(false, (sA0, e), (sAe + w - e, e), (sAe + w - e, W - e), (sCe - Lt, W - e));
                        LC(false, (sCe, w + RB + e), (sCe - Lt, w + RB + e));
                    }
                    break;
                }
                case LoaiCauThang.Xoan:
                    XepXoan(ct, t, path, Lt);
                    break;
                default: // MotVe, ThepDocDung: các vế thẳng hàng, chiếu nghỉ giữa
                {
                    int k = TinhBacThang.SoVeToiThieu(n, h, g.SoBacVeMax, g.CaoVeMax);
                    var chia = TinhBacThang.ChiaVe(n, k);
                    double Ln = Math.Max(t.ChieuNghi?.Sau ?? m.SauChieuNghiMin, w);
                    ct.SauChieuNghi = Ln;
                    double s = 0, z = ct.ZChan;
                    for (int i = 0; i < chia.Count; i++)
                    {
                        ct.Ve.Add(Ve(s, 1, 0, w, chia[i], z));
                        s += (chia[i] - 1) * b;
                        z += chia[i] * h;
                        if (i < chia.Count - 1) { ct.ChieuNghi.Add(CN(s, s + Ln, 0, w, z)); s += Ln; }
                    }
                    ct.ChieuNghi.Add(CN(s, s + Lt, 0, w, ct.ZDinh, true));
                    ct.SDauVao = 0;
                    if (o && s > Ls!.Value - 1) _tb.CanhBao("khoiVanPhong.thang", $"Thang {ct.Ma}: thang thẳng dài {DinhDang.Mm(s)} không vừa ô thang {DinhDang.Mm(Ls.Value)}.");
                    LC(false, (0, e), (s + Lt, e));
                    if (!o) LC(false, (0, w - e), (s + Lt, w - e));
                    break;
                }
            }
        }

        private void XepXoan(CauThangDinhVi ct, CauThangKhaiBao t, string path, double Lt)
        {
            var m = _q.CauThang.MacDinh;
            double r0 = t.BanKinhTrong ?? m.BanKinhTrongXoan, r1 = t.BanKinhNgoai ?? (t.RongVe is double w ? r0 + w : m.BanKinhNgoaiXoan);
            if (r1 <= r0 + 300) { _tb.Loi(path + ".banKinhNgoai", "Bán kính ngoài thang xoắn phải lớn hơn bán kính trong ít nhất 300 mm."); return; }
            ct.RongVe = r1 - r0;
            double rDi = r0 + (r1 - r0) * m.TyLeDuongDiXoan;
            double phi = ct.B / rDi; // rad mỗi bậc theo đường đi
            ct.Tam = ct.Goc; ct.R0 = r0; ct.R1 = r1;
            ct.ChieuXoan = t.Quay == ChieuQuayThang.Trai ? 1 : -1;
            ct.GocDau = Math.Atan2(ct.U.Y, ct.U.X) * 180 / Math.PI - ct.ChieuXoan * 90; // bậc đầu nằm phía sau tâm theo hướng đi
            ct.GocMoiBac = phi * 180 / Math.PI;
            Diem2 Q(double r, double gocDo) { double a = gocDo * Math.PI / 180; return ct.Tam + new Diem2(Math.Cos(a), Math.Sin(a)) * r; }
            var v = new VeThangDinhVi { SoBac = ct.SoBac, Z0 = ct.ZChan, Xoan = true, ChieuDaiMatBang = (ct.SoBac - 1) * ct.B };
            for (int i = 0; i < ct.SoBac; i++)
            {
                double a = ct.GocDau + ct.ChieuXoan * i * ct.GocMoiBac;
                v.CoBac.Add((Q(r0, a), Q(r1, a)));
                v.ZBac.Add(ct.ZChan + (i + 1) * ct.H);
            }
            double aCuoi = ct.GocDau + ct.ChieuXoan * (ct.SoBac - 1) * ct.GocMoiBac;
            // Biên: cung ngoài + cung trong (đa giác xấp xỉ).
            int doan = Math.Max(8, ct.SoBac * 2);
            for (int i = 0; i <= doan; i++) v.Bien.Add(Q(r1, ct.GocDau + (aCuoi - ct.GocDau) * i / doan));
            for (int i = doan; i >= 0; i--) v.Bien.Add(Q(r0, ct.GocDau + (aCuoi - ct.GocDau) * i / doan));
            ct.Ve.Add(v);
            double tongGoc = Math.Abs(aCuoi - ct.GocDau);
            if (tongGoc > 360 - ct.GocMoiBac * 1.5)
                _tb.CanhBao(path + ".banKinhNgoai", $"Thang xoắn {ct.Ma}: {ct.SoBac} bậc quay {S(tongGoc, "0")}° (hơn một vòng), bậc trên chồng lên bậc dưới; kiểm tra thông thuỷ hoặc tăng bán kính.");
            // Chiếu tới: hình quạt 90° sau bậc cuối.
            double gocToi = Math.Max(60, Lt / r1 * 180 / Math.PI);
            var cn = new ChieuNghiDinhVi { Z = ct.ZDinh, LaChieuToi = true, Day = ct.DaySan };
            for (int i = 0; i <= 8; i++) cn.Bien.Add(Q(r1, aCuoi + ct.ChieuXoan * gocToi * i / 8));
            for (int i = 8; i >= 0; i--) cn.Bien.Add(Q(r0, aCuoi + ct.ChieuXoan * gocToi * i / 8));
            ct.ChieuNghi.Add(cn);
            var lc = new LanCanDuong();
            for (int i = 0; i <= doan; i++) lc.Diem.Add(Q(r1 - LechLanCan, ct.GocDau + (aCuoi + ct.ChieuXoan * gocToi - ct.GocDau) * i / doan));
            ct.LanCan.Add(lc);
        }

        /// <summary>Tiết diện sơ bộ, thông thuỷ, các mục kiểm tra; ghi thông báo.</summary>
        private void HoanTatThang(CauThangDinhVi ct, CauThangKhaiBao t, string path)
        {
            if (ct.Ve.Count == 0) return;
            var q = _q.CauThang;
            var g = q.LayGioiHan(ct.NhomGioiHan);
            var td = q.TietDien;

            // 1. Kết cấu sơ bộ.
            double Lng = ct.Ve.Max(v => Math.Sqrt(Math.Pow(v.ChieuDaiMatBang, 2) + Math.Pow(v.SoBac * ct.H, 2)));
            double nhipDam = ct.ChieuNghi.Where(c => !c.LaChieuToi).Select(c => Math.Max(c.S1 - c.S0, c.T1 - c.T0)).DefaultIfEmpty(2 * ct.RongVe + ct.Gieng).Max();
            if (ct.VatLieu == VatLieuCauThang.Btct)
            {
                ct.DayBanThang = t.DayBanThang ?? Math.Max(td.DayBanThangMin, Math.Ceiling(Lng / td.HeSoBanThang / 10) * 10);
                double hd = Math.Max(td.DamCaoMin, Math.Ceiling(nhipDam / td.HeSoDam / 50) * 50);
                ct.DamChieuNghi = t.DamChieuNghi ?? new TietDien { Ten = $"{td.DamRong:0}×{hd:0}", B = td.DamRong, H = hd };
                ct.Limong = t.Limong ?? new TietDien();
            }
            else
            {
                ct.DayBanThang = 0;
                ct.Limong = t.Limong ?? (ct.Loai == LoaiCauThang.ThepDocDung ? td.LimongDocDung : ct.VatLieu == VatLieuCauThang.ThepXuongCa ? td.XuongCa : td.LimongThepBan);
                ct.DamChieuNghi = t.DamChieuNghi ?? td.DamChieuNghiThep;
                ct.CotChong = td.CotChongThep;
            }
            bool nhap = t.DayBanThang != null || t.DamChieuNghi != null || t.Limong != null;
            ct.NguonTietDien = nhap ? "Người dùng nhập (ô còn trống lấy sơ bộ theo cấu hình)." : td.Nguon;

            // 2. Thông thuỷ đầu người: từ mặt bậc lên mặt dưới kết cấu phía trên (vế khác, chiếu nghỉ, sàn trên, kèo).
            ct.ThongThuyNhoNhat = TinhThongThuy(ct);

            // 3. Kiểm tra.
            var kt = ct.KiemTra;
            void Them(string ten, string gt, string gh, bool dat, string o, string loi)
            {
                kt.Add(new KiemTraThang(ten, gt, gh, dat));
                if (!dat) _tb.CanhBao(path + o, $"Thang {ct.Ma}{TenDot(ct)}: {loi}");
            }
            double h = ct.H, b = ct.B;
            Them("Chiều cao bậc h", S(h, "0.0") + " mm", $"{S(g.HMin)} – {S(g.HMax)} mm", h >= g.HMin - 1e-6 && h <= g.HMax + 1e-6, ".chieuCaoBac",
                $"chiều cao bậc {S(h, "0.0")} mm ngoài khoảng cho phép {S(g.HMin)} – {S(g.HMax)} mm.");
            Them("Bề rộng mặt bậc b", S(b) + " mm", $"{S(g.BMin)} – {S(g.BMax)} mm", b >= g.BMin - 1e-6 && b <= g.BMax + 1e-6, ".rongMatBac",
                $"bề rộng mặt bậc {S(b)} mm ngoài khoảng {S(g.BMin)} – {S(g.BMax)} mm.");
            if (g.TongMax > 0)
                Them("2h + b", S(ct.Tong2hb, "0") + " mm", $"{S(g.TongMin)} – {S(g.TongMax)} mm", TinhBacThang.Dat2hb(h, b, g), ".rongMatBac",
                    $"2h + b = {S(ct.Tong2hb, "0")} mm ngoài khoảng dễ đi {S(g.TongMin)} – {S(g.TongMax)} mm.");
            if (ct.Loai != LoaiCauThang.Xoan)
                Them("Góc dốc", S(ct.DoDoc, "0.0") + "°", (g.GocMin > 0 ? S(g.GocMin) + "° – " : "≤ ") + S(g.GocMax) + "°", ct.DoDoc >= g.GocMin - 1e-6 && ct.DoDoc <= g.GocMax + 1e-6, ".rongMatBac",
                    $"góc dốc {S(ct.DoDoc, "0.0")}° ngoài giới hạn {(g.GocMin > 0 ? S(g.GocMin) + "° – " : "≤ ")}{S(g.GocMax)}°.");
            double tong = ct.SoBac * h;
            Them("Số bậc × h = chiều cao tầng", $"{ct.SoBac} × {S(h, "0.0")} = {S(tong, "0")}", $"= {S(ct.ChieuCao, "0")} mm", Math.Abs(tong - ct.ChieuCao) < 0.5, ".soBac",
                $"{ct.SoBac} × {S(h, "0.0")} = {S(tong, "0")} mm không bằng chiều cao {S(ct.ChieuCao, "0")} mm.");
            int vMin = ct.Ve.Min(v => v.SoBac), vMax = ct.Ve.Max(v => v.SoBac);
            bool xoan = ct.Loai == LoaiCauThang.Xoan;
            if (!xoan)
                Them("Số bậc một vế", vMin == vMax ? vMin.ToString() : $"{vMin} – {vMax}", $"{g.SoBacVeMin} – {g.SoBacVeMax}", vMin >= g.SoBacVeMin && vMax <= g.SoBacVeMax, ".soBac",
                    $"vế có {vMin} – {vMax} bậc, ngoài giới hạn {g.SoBacVeMin} – {g.SoBacVeMax} bậc một vế.");
            if (g.CaoVeMax > 0 && !xoan)
                Them("Chiều cao một vế", S(vMax * h, "0") + " mm", "≤ " + S(g.CaoVeMax) + " mm", vMax * h <= g.CaoVeMax + 1e-6, ".chieuNghi",
                    $"vế cao {S(vMax * h, "0")} mm vượt {S(g.CaoVeMax)} mm giữa hai chiếu nghỉ.");
            Them("Bề rộng vế", S(ct.RongVe) + " mm", "≥ " + S(g.RongVeMin) + " mm", ct.RongVe >= g.RongVeMin - 1e-6, ".rongVe",
                $"bề rộng vế {S(ct.RongVe)} mm nhỏ hơn {S(g.RongVeMin)} mm.");
            if (ct.ChieuNghi.Any(c => !c.LaChieuToi) && !xoan)
            {
                double sauMin = ct.ChieuNghi.Where(c => !c.LaChieuToi).Min(c => ct.Loai == LoaiCauThang.HaiVe ? c.S1 - c.S0 : Math.Min(c.S1 - c.S0, c.T1 - c.T0));
                Them("Chiều sâu chiếu nghỉ", S(sauMin) + " mm", "≥ bề rộng vế " + S(ct.RongVe), sauMin >= ct.RongVe - 1, ".chieuNghi.sau",
                    $"chiếu nghỉ sâu {S(sauMin)} mm nhỏ hơn bề rộng vế {S(ct.RongVe)} mm.");
            }
            string tt = double.IsInfinity(ct.ThongThuyNhoNhat) ? "không vướng" : S(ct.ThongThuyNhoNhat, "0") + " mm";
            Them("Thông thuỷ đầu người", tt, "≥ " + S(g.ThongThuyMin) + " mm", ct.ThongThuyNhoNhat >= g.ThongThuyMin - 1e-6, "",
                $"chiều cao thông thuỷ qua thang chỉ còn {tt}, nhỏ hơn {S(g.ThongThuyMin)} mm.");
            Them("Chiều cao lan can", S(ct.CaoLanCan) + " mm", "≥ " + S(g.LanCanCaoMin) + " mm", ct.CaoLanCan >= g.LanCanCaoMin - 1e-6, ".lanCan.cao",
                $"lan can cao {S(ct.CaoLanCan)} mm thấp hơn {S(g.LanCanCaoMin)} mm.");
            double kheMax = _q.CauThang.KheHoMax(ct.NhomGioiHan, ct.KieuLanCan, ct.TrongVanPhong);
            Them(ct.KieuLanCan == KieuLanCan.ThanhDung ? "Khe hở thanh đứng" : "Khe hở thanh ngang", S(ct.KheHoLanCan) + " mm", "≤ " + S(kheMax) + " mm", ct.KheHoLanCan <= kheMax + 1e-6, ".lanCan.khoangCach",
                $"khe hở lan can {S(ct.KheHoLanCan)} mm lớn hơn {S(kheMax)} mm.");
            // Vướng cột (thang trong ô văn phòng hoặc trong xưởng).
            foreach (var cot in _cot)
            {
                var hop = (cot.X - cot.KichThuocX / 2, cot.Y - cot.KichThuocY / 2, cot.X + cot.KichThuocX / 2, cot.Y + cot.KichThuocY / 2);
                if (ct.Ve.Any(v => ChongHop(v.Bien, hop)))
                    _tb.CanhBao(path, $"Thang {ct.Ma}{TenDot(ct)}: cột {cot.ViTri} lấn vào vế thang; dời thang hoặc đổi hướng.");
            }

            ct.KiemTra.Insert(0, new KiemTraThang("Số bậc", ct.SoBac.ToString(), "", true));
            _tb.ThongTin(path, $"Thang {ct.Ma}{TenDot(ct)}: {TenLoai(ct)} {TenVatLieu(ct.VatLieu)}, {ct.SoBac} bậc × h = {S(h, "0.0")} mm, b = {S(b)} mm, " + (g.TongMax > 0 ? $"2h + b = {S(ct.Tong2hb, "0")} mm, " : "") +
                $"dốc {S(ct.DoDoc, "0.0")}°, vế rộng {S(ct.RongVe)} mm, thông thuỷ {tt}" + (ct.DatTatCa ? "; đạt mọi mục kiểm tra." : "; có mục chưa đạt (xem cảnh báo)."));
            _kq.CauThang.Add(ct);
        }

        private string TenDot(CauThangDinhVi ct) => ct.TrongVanPhong || NT != null ? $" (tầng {ct.TangChan} → {ct.TangDinh})" : "";

        /// <summary>Tên loại theo thang đã xếp: thang 2 vế tự chia nhiều đợt ghi "thang n vế gấp khúc".</summary>
        public static string TenLoai(CauThangDinhVi ct) => ct.Loai == LoaiCauThang.HaiVe && ct.Ve.Count > 2 ? $"thang {ct.Ve.Count} vế gấp khúc" : TenLoai(ct.Loai);

        public static string TenLoai(LoaiCauThang l) => l switch
        {
            LoaiCauThang.MotVe => "thang 1 vế",
            LoaiCauThang.HaiVe => "thang 2 vế",
            LoaiCauThang.BaVeChuU => "thang 3 vế chữ U",
            LoaiCauThang.Xoan => "thang xoắn",
            _ => "thang thép 1 vế dốc đứng",
        };

        public static string TenVatLieu(VatLieuCauThang v) => v switch
        {
            VatLieuCauThang.Btct => "BTCT",
            VatLieuCauThang.ThepBan => "thép bản (limông + bậc thép)",
            _ => "thép xương cá",
        };

        private static bool ChongHop(List<Diem2> da, (double X0, double Y0, double X1, double Y1) h)
        {
            if (da.Count == 0) return false;
            double x0 = da.Min(p => p.X), x1 = da.Max(p => p.X), y0 = da.Min(p => p.Y), y1 = da.Max(p => p.Y);
            return Math.Min(x1, h.X1) - Math.Max(x0, h.X0) > 1 && Math.Min(y1, h.Y1) - Math.Max(y0, h.Y0) > 1;
        }

        private static bool TrongDaGiac(List<Diem2> da, Diem2 p)
        {
            bool trong = false;
            for (int i = 0, j = da.Count - 1; i < da.Count; j = i++)
                if ((da[i].Y > p.Y) != (da[j].Y > p.Y) && p.X < (da[j].X - da[i].X) * (p.Y - da[i].Y) / (da[j].Y - da[i].Y) + da[i].X) trong = !trong;
            return trong;
        }

        /// <summary>Thông thuỷ nhỏ nhất: tại các điểm trên mỗi mặt bậc và chiếu nghỉ, khoảng cách đứng đến mặt dưới kết cấu phía trên
        /// (vế, chiếu nghỉ của mọi thang; sàn tầng trên của thang văn phòng; mặt dưới kèo với thang trong xưởng).</summary>
        private double TinhThongThuy(CauThangDinhVi ct)
        {
            // Mặt dưới của các bộ phận có thể nằm trên đầu: (đa giác, hàm cao độ mặt dưới).
            var tren = new List<(List<Diem2> Da, Func<Diem2, double> Z)>();
            var dsThang = _kq.CauThang.Concat(new[] { ct }).ToList();
            foreach (var th in dsThang)
            {
                double dayKc = th.VatLieu == VatLieuCauThang.Btct ? th.DayBanThang : Math.Max(th.Limong.H, 150);
                foreach (var v in th.Ve)
                {
                    if (v.Xoan || v.CoBac.Count < 1) { tren.Add((v.Bien, p => v.Z0 - dayKc)); continue; }
                    var vv = v;
                    double cos = Math.Cos(Math.Atan2(th.H, th.B));
                    // Đường dốc qua mũi bậc: z = Z0 + h + (khoảng cách từ cổ đầu theo hướng lên)·h/b; mặt dưới thấp hơn dayKc/cos.
                    var a = (vv.CoBac[0].A + vv.CoBac[0].B) * 0.5;
                    tren.Add((vv.Bien, p => vv.Z0 + th.H + (p - a).Nhan(vv.HuongLen) * th.H / th.B - dayKc / cos));
                }
                foreach (var c in th.ChieuNghi)
                {
                    double z = c.Z - (c.LaChieuToi ? th.DaySan : th.VatLieu == VatLieuCauThang.Btct ? Math.Max(th.DayBanThang, th.DamChieuNghi.H) : th.DamChieuNghi.H);
                    tren.Add((c.Bien, p => z));
                }
            }
            // Điểm đo: giữa và hai mép mỗi mặt bậc, mỗi chiếu nghỉ.
            var diem = new List<(Diem2 P, double Z)>();
            foreach (var v in ct.Ve)
                for (int i = 0; i < v.SoBac - 1; i++)
                {
                    var (a, b) = v.CoBac[i]; var (c, d) = v.CoBac[i + 1];
                    foreach (var k in new[] { 0.15, 0.5, 0.85 })
                        diem.Add(((a * (1 - k) + b * k) * 0.5 + (c * (1 - k) + d * k) * 0.5, v.ZBac[i]));
                }
            foreach (var c in ct.ChieuNghi.Where(c => !c.LaChieuToi))
            {
                var tam = new Diem2(c.Bien.Average(p => p.X), c.Bien.Average(p => p.Y));
                diem.Add((tam, c.Z));
            }
            double min = double.PositiveInfinity;
            foreach (var (p, z) in diem)
            {
                foreach (var (da, fz) in tren)
                {
                    if (!TrongDaGiac(da, p)) continue;
                    double zt = fz(p);
                    if (zt > z + 300) min = Math.Min(min, zt - z);
                }
                if (ct.TrongVanPhong)
                {
                    // Sàn tầng trên của khối văn phòng (ngoài lỗ thang) không nằm trên vế; mái/sàn trên cùng: kiểm tra với tầng trên lỗ thang.
                    var vp = _ct.KhoiVanPhong!;
                    double zMai = vp.CotNenTang1 + vp.TongChieuCao;
                    bool coThangTiep = _kq.CauThang.Any(x => x.Ma == ct.Ma && x.TangChan == ct.TangDinh) || ct.TangDinh < vp.SoTang;
                    if (!coThangTiep) min = Math.Min(min, zMai - ct.DaySan - z);
                }
                else
                {
                    if (_kq.Mai.Mat.Count > 0)
                    {
                        double zk = _kq.Mai.ZDuoiKeo(p.Y, Array.Empty<(double, int)>());
                        if (!double.IsNaN(zk) && zk > z) min = Math.Min(min, zk - z);
                    }
                    // Cầu trục: mặt dưới dầm cầu trục (dưới ray) và dầm cầu trục chạy (lấy bằng cao độ đỉnh ray) trong nhịp có cầu trục.
                    var doc = _l.TrucDocChinh.ToList();
                    foreach (var c in _ct.CauTruc.Where(c => c.Nhip >= 1 && c.Nhip < doc.Count))
                    {
                        double ya = doc[c.Nhip - 1].ToaDo + c.TimRayDenTruc, yb = doc[c.Nhip].ToaDo - c.TimRayDenTruc;
                        double bf = c.DamCauTruc.BeRongCanh / 2 + 100;
                        double zDam = c.CaoDoDinhRay - c.DamCauTruc.ChieuCao - 150;
                        if ((Math.Abs(p.Y - ya) <= bf || Math.Abs(p.Y - yb) <= bf) && zDam > z) min = Math.Min(min, zDam - z);
                        if (p.Y > ya && p.Y < yb && c.CaoDoDinhRay > z) min = Math.Min(min, c.CaoDoDinhRay - z);
                    }
                }
            }
            return min;
        }
    }
}
