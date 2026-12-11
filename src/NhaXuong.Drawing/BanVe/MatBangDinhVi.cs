using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    public sealed class TuyChonMatBang
    {
        public string KhoGiay { get; set; } = "A1";
        /// <summary>Mẫu số tỷ lệ cố định (100, 200…). Bỏ trống để tự chọn.</summary>
        public int? TyLe { get; set; }
        public string Ngay { get; set; } = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        public string SoTo { get; set; } = "01/01";
    }

    /// <summary>Sinh tờ "MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT" từ mô hình đã dựng.</summary>
    public sealed class MatBangDinhVi
    {
        public const string TenBanVe = "MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT";

        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;
        private ToBanVe _to = new();
        private ToGiay _g = null!;
        private readonly List<Hop> _daDat = new(); // hộp chữ/đầu trục đã đặt quanh mặt bằng
        private double _s; // mẫu số tỷ lệ

        // Kích thước vùng ghi chú quanh mặt bằng (mm giấy)
        private double ChanDuoi => _c.KichThuoc.KhoangCachDenNha + 2 * _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2;
        private double ChanTren => _c.KichThuoc.KhoangCachDenNha + _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2;
        private const double ChoTieuDe = 18;
        private const double KhoangHo = 8;

        public MatBangDinhVi(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null)
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang();
        }

        private KhoiNha K => _m.CongTrinh.KhoiNha;
        private LuoiTruc Luoi => _m.LuoiTruc;
        private double BaoChe => K.BaoChe?.MepNgoaiDenTruc ?? 0;
        private double DaiNha => Luoi.ChieuDai;
        private double RongNha => Luoi.ChieuRong;

        public ToBanVe Tao()
        {
            var (rong, cao) = _c.LayKhoGiay(_tc.KhoGiay);
            var bangs = ChuanBiBang();
            var (tyLe, boCucPhai, ghiChu) = ChonTyLe(rong, cao, bangs);
            _s = tyLe;
            _to = new ToBanVe { Ten = TenBanVe, KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieu() };
            if (ghiChu != null) _to.GhiChuBoCuc.Add(ghiChu);
            _g = new ToGiay(_to, _c);

            // Vùng đặt mặt bằng trên giấy
            var le = _c.Le;
            double x0 = le.Trai + KhoangHo, y0 = le.Duoi + KhoangHo;
            double x1 = rong - le.Phai - KhoangHo, y1 = cao - le.Tren - KhoangHo;
            double tongCaoBang = bangs.Sum(b => b.Cao);
            if (boCucPhai) x1 -= _c.KhungTen.Rong + KhoangHo;
            else y0 += Math.Max(_c.KhungTen.Cao, bangs.Max(b => b.Cao)) + KhoangHo;

            // Căn giữa khối mặt bằng (gồm chú thích) trong vùng
            double wNha = (DaiNha + 2 * BaoChe) / _s, hNha = (RongNha + 2 * BaoChe) / _s;
            double wKhoi = wNha + ChanDuoi + ChanTren, hKhoi = hNha + ChanDuoi + ChanTren + ChoTieuDe;
            double gx = x0 + (x1 - x0 - wKhoi) / 2 + ChanDuoi;       // mép trái bao che trên giấy
            double gy = y0 + (y1 - y0 - hKhoi) / 2 + ChoTieuDe + ChanDuoi; // mép dưới bao che trên giấy
            // Gốc giấy trong mô hình: điểm (-BaoChe, -BaoChe) của nhà nằm tại (gx, gy) trên giấy
            _to.GocGiay = new Diem(-BaoChe - gx * _s, -BaoChe - gy * _s);

            _g.VeKhung();
            TaoKhoiCot();
            VeBaoChe();
            VeVanPhong();
            VeCauTruc();
            VeCot();
            VeKheNhiet();
            VeLuoiTrucVaKichThuoc();
            VeTieuDe(gx + wNha / 2, gy - ChanDuoi - 3);
            VeBangVaKhungTen(bangs, boCucPhai);
            return _to;
        }

        private string KyHieu() =>
            string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.MaHoSo) ? "KT-01" : _m.CongTrinh.ThongTin.MaHoSo + "-KT-01";

        // ───────────────────────────── chọn tỷ lệ ─────────────────────────────

        private (int TyLe, bool BoCucPhai, string? GhiChu) ChonTyLe(double rong, double cao, List<BangChuanBi> bangs)
        {
            if (_tc.TyLe is int co) return (co, VuaBoCucPhai(co, rong, cao, bangs) || !VuaBoCucDuoi(co, rong, cao, bangs), null);
            foreach (var t in _c.TyLeUuTien)
            {
                if (VuaBoCucPhai(t, rong, cao, bangs)) return (t, true, null);
                if (VuaBoCucDuoi(t, rong, cao, bangs)) return (t, false, null);
            }
            foreach (var t in _c.TyLeDuPhong)
            {
                var gc = $"Công trình quá lớn cho khổ {_tc.KhoGiay} ở tỷ lệ {string.Join("/", _c.TyLeUuTien.Select(x => "1:" + x))}; dùng tỷ lệ dự phòng 1:{t}.";
                if (VuaBoCucPhai(t, rong, cao, bangs)) return (t, true, gc);
                if (VuaBoCucDuoi(t, rong, cao, bangs)) return (t, false, gc);
            }
            int cuoi = _c.TyLeDuPhong.LastOrDefault();
            return (cuoi, false, $"Không vừa khổ {_tc.KhoGiay} ở mọi tỷ lệ cấu hình; dùng 1:{cuoi}, cần chọn khổ giấy lớn hơn.");
        }

        private (double W, double H) KichThuocKhoi(double s) =>
            ((DaiNha + 2 * BaoChe) / s + ChanDuoi + ChanTren, (RongNha + 2 * BaoChe) / s + ChanDuoi + ChanTren + ChoTieuDe);

        private bool VuaBoCucPhai(double s, double rong, double cao, List<BangChuanBi> bangs)
        {
            var (w, h) = KichThuocKhoi(s);
            double wVung = rong - _c.Le.Trai - _c.Le.Phai - 3 * KhoangHo - _c.KhungTen.Rong;
            double hVung = cao - _c.Le.Tren - _c.Le.Duoi - 2 * KhoangHo;
            double hCot = bangs.Sum(b => b.Cao) + _c.KhungTen.Cao + KhoangHo * (bangs.Count + 1);
            return w <= wVung && h <= hVung && hCot <= cao - _c.Le.Tren - _c.Le.Duoi;
        }

        private bool VuaBoCucDuoi(double s, double rong, double cao, List<BangChuanBi> bangs)
        {
            var (w, h) = KichThuocKhoi(s);
            double hDai = Math.Max(_c.KhungTen.Cao, bangs.Max(b => b.Cao));
            double wVung = rong - _c.Le.Trai - _c.Le.Phai - 2 * KhoangHo;
            double hVung = cao - _c.Le.Tren - _c.Le.Duoi - 3 * KhoangHo - hDai;
            double wDai = bangs.Sum(b => b.Rong + KhoangHo) + _c.KhungTen.Rong;
            return w <= wVung && h <= hVung && wDai <= rong - _c.Le.Trai - _c.Le.Phai;
        }

        // ───────────────────────────── ký hiệu cột ─────────────────────────────

        private static string TenKhoi(LoaiKhung k, LoaiCot c) => $"NX_COT_{(k == LoaiKhung.ThepTienChe ? "THEP" : "BTCT")}_{c.ToString().ToUpperInvariant()}";

        private static string MaCot(LoaiCot c) => c switch { LoaiCot.Bien => "C1", LoaiCot.Giua => "C2", LoaiCot.Hoi => "C3", _ => "C4" };

        private static string TenLoaiCot(LoaiCot c) => c switch
        {
            LoaiCot.Bien => "Cột biên (cột khung)",
            LoaiCot.Giua => "Cột giữa (cột khung)",
            LoaiCot.Hoi => "Cột hồi (sườn tường đầu hồi)",
            _ => "Cột khối văn phòng",
        };

        private void TaoKhoiCot()
        {
            foreach (LoaiCot lc in Enum.GetValues(typeof(LoaiCot)))
            {
                var kt = _m.QuyTac.LayKichThuocCot(K.LoaiKhung, lc);
                double b = kt.B, h = kt.H;
                var khoi = new KhoiVe { Ten = TenKhoi(K.LoaiKhung, lc), RongX = b, CaoY = h };
                List<Diem> vien;
                if (K.LoaiKhung == LoaiKhung.ThepTienChe)
                {
                    double tf = Math.Max(h * 0.12, 20), tw = Math.Max(b * 0.28, 20);
                    vien = new List<Diem>
                    {
                        new(-b/2,-h/2), new(b/2,-h/2), new(b/2,-h/2+tf), new(tw/2,-h/2+tf), new(tw/2,h/2-tf), new(b/2,h/2-tf),
                        new(b/2,h/2), new(-b/2,h/2), new(-b/2,h/2-tf), new(-tw/2,h/2-tf), new(-tw/2,-h/2+tf), new(-b/2,-h/2+tf),
                    };
                }
                else vien = new List<Diem> { new(-b / 2, -h / 2), new(b / 2, -h / 2), new(b / 2, h / 2), new(-b / 2, h / 2) };
                khoi.ThucThe.Add(new ToMau("KT-COT", vien, MauToMau.Dac));
                khoi.ThucThe.Add(new DaTuyen("KT-COT", vien, true));
                _to.Khoi[khoi.Ten] = khoi;
            }
        }

        private void VeCot()
        {
            double ch = _c.CoChu.MaCot * _s;
            var dsTrucDoc = Luoi.TrucDocChinh.ToList();
            string trucDocCuoi = dsTrucDoc.Last().Ten;
            string trucNgangCuoi = Luoi.TrucNgangChinh.Last().Ten;
            foreach (var c in _m.Cot)
            {
                double goc = c.Loai == LoaiCot.Hoi ? 90 : 0;
                _to.Them(new ChenKhoi { Lop = "KT-COT", TenKhoi = TenKhoi(K.LoaiKhung, c.Loai), ViTri = new Diem(c.X, c.Y), Goc = goc });

                // Mã cột đặt về phía trong nhà để không lấn vùng kích thước.
                int hx = 1, hy = 1;
                if (c.TrucNgang == trucNgangCuoi && c.Loai != LoaiCot.VanPhong) hx = -1;
                var khe = _m.KheNhiet.FirstOrDefault(k => k.TenTruc == c.TrucNgang);
                if (khe != null && c.X < khe.X) hx = -1;
                if (c.TrucDoc == trucDocCuoi) hy = -1;
                var vt = new Diem(c.X + hx * (c.KichThuocX / 2 + 0.6 * _s), c.Y + hy * (c.KichThuocY / 2 + 0.4 * _s));
                _to.Them(new Chu
                {
                    Lop = "KT-COT-TEN", NoiDung = MaCot(c.Loai), ViTri = vt, ChieuCao = ch, VaiTro = VaiTroChu.MaCot,
                    CanLe = (hx, hy) switch { (1, 1) => CanLe.TraiDuoi, (-1, 1) => CanLe.PhaiDuoi, (1, -1) => CanLe.TraiTren, _ => CanLe.PhaiTren },
                });
            }
        }

        // ───────────────────────────── bao che, văn phòng, cầu trục, khe nhiệt ─────────────────────────────

        private void VeBaoChe()
        {
            double b = BaoChe;
            if (b <= 0) return;
            _to.Them(new DaTuyen("KT-BAOCHE", new[] { new Diem(-b, -b), new Diem(DaiNha + b, -b), new Diem(DaiNha + b, RongNha + b), new Diem(-b, RongNha + b) }, true));
        }

        private void VeVanPhong()
        {
            var vp = _m.CongTrinh.KhoiVanPhong;
            if (vp == null) return;
            var a = Luoi.Tim(vp.TuTrucNgang)!; var b = Luoi.Tim(vp.DenTrucNgang)!;
            var c = Luoi.Tim(vp.TuTrucDoc)!; var d = Luoi.Tim(vp.DenTrucDoc)!;
            // Ranh giới văn phòng vẽ thụt vào 1,5 mm (trên giấy) để không trùng nét trục.
            double t = 1.5 * _s;
            _to.Them(new DaTuyen("KT-VANPHONG", new[] { new Diem(a.ToaDo + t, c.ToaDo + t), new Diem(b.ToaDo - t, c.ToaDo + t), new Diem(b.ToaDo - t, d.ToaDo - t), new Diem(a.ToaDo + t, d.ToaDo - t) }, true));
            double ht = vp.ChieuCaoTang.Count == 1 ? vp.ChieuCaoTang[0] : vp.ChieuCaoTang[0];
            string cao = vp.ChieuCaoTang.Count == 1 ? $"tầng cao {DinhDang.Met(ht)}" : "tầng cao " + string.Join("/", vp.ChieuCaoTang.Select(x => (x / 1000).ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ','))) + " m";
            // Đặt chữ ở khoảng trống giữa hai trục (tránh hàng cột trên trục phụ).
            var ys = Luoi.TrucDoc.Where(t => t.ToaDo >= c.ToaDo - 1 && t.ToaDo <= d.ToaDo + 1).Select(t => t.ToaDo).ToList();
            var xs = Luoi.TrucNgang.Where(t => t.ToaDo >= a.ToaDo - 1 && t.ToaDo <= b.ToaDo + 1).Select(t => t.ToaDo).ToList();
            double yTam = KhoangTrongLonNhat(ys), xTam = KhoangTrongLonNhat(xs);
            Them(new Chu { Lop = "KT-CHU", NoiDung = $"KHỐI VĂN PHÒNG {vp.SoTang} TẦNG", ViTri = new Diem(xTam, yTam + 0.8 * _s), ChieuCao = _c.CoChu.GhiChu * _s, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
            Them(new Chu { Lop = "KT-CHU", NoiDung = $"({cao})", ViTri = new Diem(xTam, yTam - 0.8 * _s), ChieuCao = 2.0 * _s, CanLe = CanLe.GiuaTren });
        }

        private static double KhoangTrongLonNhat(List<double> ds)
        {
            ds = ds.OrderBy(x => x).ToList();
            int iMax = 0; double gMax = -1;
            for (int i = 0; i + 1 < ds.Count; i++) if (ds[i + 1] - ds[i] > gMax) { gMax = ds[i + 1] - ds[i]; iMax = i; }
            return ds.Count < 2 ? ds.FirstOrDefault() : (ds[iMax] + ds[iMax + 1]) / 2;
        }

        private void VeCauTruc()
        {
            var doc = Luoi.TrucDocChinh.ToList();
            var vp = _m.CongTrinh.KhoiVanPhong;
            foreach (var nhom in _m.CongTrinh.CauTruc.GroupBy(c => c.Nhip))
            {
                var ct = nhom.First();
                double y0 = doc[ct.Nhip - 1].ToaDo, y1 = doc[ct.Nhip].ToaDo;
                double xa = 0, xb = DaiNha;
                // Cầu trục không chạy vào phạm vi khối văn phòng (nếu văn phòng chiếm trọn nhịp ở đầu hồi).
                if (vp != null)
                {
                    var c0 = Luoi.Tim(vp.TuTrucDoc)!.ToaDo; var c1 = Luoi.Tim(vp.DenTrucDoc)!.ToaDo;
                    var a0 = Luoi.Tim(vp.TuTrucNgang)!.ToaDo; var a1 = Luoi.Tim(vp.DenTrucNgang)!.ToaDo;
                    if (c0 <= y0 + 1 && c1 >= y1 - 1) { if (a0 <= 1) xa = a1; else if (a1 >= DaiNha - 1) xb = a0; }
                }
                foreach (var y in new[] { y0 + ct.TimRayDenTruc, y1 - ct.TimRayDenTruc })
                    _to.Them(new DuongThang("KT-CAUTRUC", new Diem(xa, y), new Diem(xb, y)));
                string sucNang = string.Join(" + ", nhom.Select(c => (c.SoLuong > 1 ? c.SoLuong + "×" : "") + c.SucNang.ToString("0.##", CultureInfo.InvariantCulture) + " T"));
                string cd = ct.CheDoLamViec switch { CheDoLamViec.Nhe => "nhẹ", CheDoLamViec.TrungBinh => "trung bình", CheDoLamViec.Nang => "nặng", _ => "rất nặng" };
                double x = DaiNha / 2;
                var khe = _m.KheNhiet.Select(k => k.X).ToList();
                // Tránh đặt đúng vị trí khe nhiệt hoặc trục: lấy giữa bước gần tâm nhất.
                var xs = Luoi.TrucNgang.Select(t => t.ToaDo).Where(v => v >= xa - 1 && v <= xb + 1).ToList();
                // Chữ đặt giữa một bước cột gần 1/3 chiều dài, không chạm nét khe nhiệt.
                double nuaRong = DoDacChu.ChieuRong($"Lk = {DinhDang.Met(ct.NhipCauTruc)}, ray +0.000, chế độ trung bình", 2.0 * _s) / 2 + 2 * _s;
                double muc = xa + (xb - xa) / 3;
                double tot = x, kc = double.MaxValue;
                for (int i = 0; i + 1 < xs.Count; i++) { double m = (xs[i] + xs[i + 1]) / 2; if (Math.Abs(m - muc) < kc && khe.All(k => Math.Abs(k - m) > nuaRong)) { kc = Math.Abs(m - muc); tot = m; } }
                double ym = (y0 + y1) / 2;
                Them(new Chu { Lop = "KT-CHU", NoiDung = $"CẦU TRỤC Q = {sucNang}", ViTri = new Diem(tot, ym + 0.8 * _s), ChieuCao = _c.CoChu.GhiChu * _s, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
                Them(new Chu { Lop = "KT-CHU", NoiDung = $"Lk = {DinhDang.Met(ct.NhipCauTruc)}, ray +{(ct.CaoDoDinhRay / 1000).ToString("0.000", CultureInfo.InvariantCulture)}, chế độ {cd}", ViTri = new Diem(tot, ym - 0.8 * _s), ChieuCao = 2.0 * _s, CanLe = CanLe.GiuaTren });
            }
        }

        private void VeKheNhiet()
        {
            foreach (var k in _m.KheNhiet)
            {
                // Đường khe nhiệt: nét đôi ở hai mép khe, xuyên qua bao che.
                double b = BaoChe;
                double dx = Math.Min(k.BeRong / 2, 0.8 * _s);
                foreach (var x in new[] { k.X - dx, k.X + dx })
                    _to.Them(new DuongThang("KT-KHENHIET", new Diem(x, -b), new Diem(x, RongNha + b)));
                var doc = Luoi.TrucDocChinh.ToList();
                // Chữ đặt dọc trong nhịp có ít vật cản nhất: nhịp không có cầu trục, nếu không thì nhịp cuối, ở 1/4 nhịp.
                int nhip = Enumerable.Range(1, doc.Count - 1).FirstOrDefault(n => _m.CongTrinh.CauTruc.All(c => c.Nhip != n));
                if (nhip == 0) nhip = doc.Count - 1;
                double y = doc[nhip - 1].ToaDo + (doc[nhip].ToaDo - doc[nhip - 1].ToaDo) * 0.28;
                Them(new Chu { Lop = "KT-KHENHIET", NoiDung = "KHE NHIỆT ĐỘ", ViTri = new Diem(k.X + k.BeRong / 2 + 1.2 * _s, y), ChieuCao = _c.CoChu.GhiChu * _s, Goc = 90, CanLe = CanLe.GiuaTren });
            }
        }

        // ───────────────────────────── lưới trục và kích thước ─────────────────────────────

        private enum Phia { Duoi, Tren, Trai, Phai }

        private void VeLuoiTrucVaKichThuoc()
        {
            var kt = _c.KichThuoc;
            double bc = BaoChe;
            double mepDuoi = -bc, mepTren = RongNha + bc, mepTrai = -bc, mepPhai = DaiNha + bc;
            double d0 = kt.KhoangCachDenNha * _s, dl = kt.KhoangCachLop * _s;

            // Điểm chuỗi chi tiết theo X: mép bao che, mọi trục (kể cả phụ), cột đôi khe nhiệt, tâm cột khung đầu hồi lệch trục.
            var ngangChinh = Luoi.TrucNgangChinh.Select(t => t.ToaDo).ToList();
            var dsX = new List<double> { mepTrai, mepPhai };
            dsX.AddRange(Luoi.TrucNgang.Select(t => t.ToaDo));
            foreach (var k in _m.KheNhiet) { dsX.Add(k.X - k.BeRong / 2); dsX.Add(k.X + k.BeRong / 2); dsX.Remove(k.X); }
            double? lui = _m.QuyTac.LayTamCotDauHoiCachTruc(K.LoaiKhung);
            if (lui is double l && l > 0) { dsX.Add(l); dsX.Add(DaiNha - l); }

            // Điểm chuỗi chi tiết theo Y: mép bao che, mọi trục dọc, cột hồi.
            var dsY = new List<double> { mepDuoi, mepTren };
            dsY.AddRange(Luoi.TrucDoc.Select(t => t.ToaDo));
            dsY.AddRange(_m.Cot.Where(c => c.Loai == LoaiCot.Hoi).Select(c => c.Y));

            var docChinh = Luoi.TrucDocChinh.Select(t => t.ToaDo).ToList();

            // Phía dưới: 3 lớp (chi tiết – trục – tổng)
            ChuoiKichThuoc(Phia.Duoi, dsX, mepDuoi - d0);
            ChuoiKichThuoc(Phia.Duoi, ngangChinh, mepDuoi - d0 - dl);
            ChuoiKichThuoc(Phia.Duoi, new List<double> { ngangChinh.First(), ngangChinh.Last() }, mepDuoi - d0 - 2 * dl);
            // Phía trái: 3 lớp
            ChuoiKichThuoc(Phia.Trai, dsY, mepTrai - d0);
            ChuoiKichThuoc(Phia.Trai, docChinh, mepTrai - d0 - dl);
            ChuoiKichThuoc(Phia.Trai, new List<double> { docChinh.First(), docChinh.Last() }, mepTrai - d0 - 2 * dl);
            // Phía trên, phải: trục và tổng
            ChuoiKichThuoc(Phia.Tren, ngangChinh, mepTren + d0);
            ChuoiKichThuoc(Phia.Tren, new List<double> { ngangChinh.First(), ngangChinh.Last() }, mepTren + d0 + dl);
            ChuoiKichThuoc(Phia.Phai, docChinh, mepPhai + d0);
            ChuoiKichThuoc(Phia.Phai, new List<double> { docChinh.First(), docChinh.Last() }, mepPhai + d0 + dl);

            // Đầu trục
            double r = _c.DauTruc.BanKinh * _s, gap = _c.DauTruc.KhoangCachDenKichThuoc * _s;
            double tamDuoi = mepDuoi - d0 - 2 * dl - gap - r;
            double tamTren = mepTren + d0 + dl + gap + r;
            double tamTrai = mepTrai - d0 - 2 * dl - gap - r;
            double tamPhai = mepPhai + d0 + dl + gap + r;

            var tamNgangDuoi = DatDauTruc(Luoi.TrucNgang, tamDuoi, -1, true);
            var tamNgangTren = DatDauTruc(Luoi.TrucNgang, tamTren, +1, true);
            var tamDocTrai = DatDauTruc(Luoi.TrucDoc, tamTrai, -1, false);
            var tamDocPhai = DatDauTruc(Luoi.TrucDoc, tamPhai, +1, false);

            for (int i = 0; i < Luoi.TrucNgang.Count; i++)
            {
                var t = Luoi.TrucNgang[i];
                double ya = tamNgangDuoi[i] + r, yb = tamNgangTren[i] - r;
                if (t.LaTrucPhu)
                {
                    // Trục phụ: chỉ kéo trong phạm vi khối văn phòng + ra tới đầu trục cho dễ đọc
                    _to.Them(new DuongThang("KT-TRUC", new Diem(t.ToaDo, ya), new Diem(t.ToaDo, yb)));
                }
                else _to.Them(new DuongThang("KT-TRUC", new Diem(t.ToaDo, ya), new Diem(t.ToaDo, yb)));
                VeVongTruc(new Diem(t.ToaDo, tamNgangDuoi[i]), t.Ten, r);
                VeVongTruc(new Diem(t.ToaDo, tamNgangTren[i]), t.Ten, r);
            }
            for (int i = 0; i < Luoi.TrucDoc.Count; i++)
            {
                var t = Luoi.TrucDoc[i];
                _to.Them(new DuongThang("KT-TRUC", new Diem(tamDocTrai[i] + r, t.ToaDo), new Diem(tamDocPhai[i] - r, t.ToaDo)));
                VeVongTruc(new Diem(tamDocTrai[i], t.ToaDo), t.Ten, r);
                VeVongTruc(new Diem(tamDocPhai[i], t.ToaDo), t.Ten, r);
            }
        }

        /// <summary>Tâm các đầu trục trên một hàng; trục quá sát nhau thì đẩy ra hàng ngoài và vẽ đường dẫn gãy.</summary>
        private List<double> DatDauTruc(List<Truc> ds, double tamGoc, int huong, bool theoX)
        {
            double r = _c.DauTruc.BanKinh * _s;
            var kq = new List<double>();
            double? truoc = null; int hangTruoc = 0;
            foreach (var t in ds)
            {
                int hang = 0;
                if (truoc is double p && t.ToaDo - p < 2 * r + 0.8 * _s) hang = hangTruoc == 0 ? 1 : 0;
                kq.Add(tamGoc + huong * hang * (2 * r + 1.5 * _s));
                truoc = t.ToaDo; hangTruoc = hang;
            }
            return kq;
        }

        private void VeVongTruc(Diem tam, string ten, double r)
        {
            _to.Them(new DuongTron("KT-DAUTRUC", tam, r));
            var c = new Chu { Lop = "KT-DAUTRUC", NoiDung = ten, ViTri = tam, ChieuCao = _c.CoChu.DauTruc * _s, CanLe = CanLe.Giua, VaiTro = VaiTroChu.DauTruc, KieuChu = "NX_CHU" };
            // Tên dài (A'', 1a) thu nhỏ để nằm trong vòng tròn.
            double w = DoDacChu.ChieuRong(ten, c.ChieuCao);
            if (w > 1.5 * r) c.ChieuCao *= 1.5 * r / w;
            _to.Them(c);
            _daDat.Add(new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r));
        }

        /// <summary>Tạo một chuỗi kích thước liên tục và tự đặt chữ cho đoạn ngắn để không chồng nhau.</summary>
        private void ChuoiKichThuoc(Phia phia, List<double> diem, double viTriDuong)
        {
            var ds = diem.Select(x => Math.Round(x, 3)).Distinct().OrderBy(x => x).ToList();
            bool theoX = phia is Phia.Duoi or Phia.Tren;
            double ch = _c.CoChu.KichThuoc * _s;
            double gong = _c.KichThuoc.DoDaiDuongGong * _s;
            int huongNha = phia is Phia.Duoi or Phia.Trai ? 1 : -1; // hướng từ đường kích thước về phía nhà
            double goc = theoX ? 0 : 90;
            double lech = _c.KichThuoc.KhoangCachChu * _s + ch / 2; // tâm chữ cách đường kích thước
            // Chữ nằm phía "trên" đường kích thước theo cách đọc: ngang → +Y, dọc (xoay 90°) → −X.
            double huongChu = theoX ? 1 : -1;

            var hopChuoi = new List<Hop>();
            var cho = new List<(KichThuocThang Kt, double A, double B, double W)>();
            for (int i = 0; i + 1 < ds.Count; i++)
            {
                double a = ds[i], b = ds[i + 1];
                Diem P(double t, double n) => theoX ? new Diem(t, n) : new Diem(n, t);
                var k = new KichThuocThang
                {
                    Lop = "KT-KICHTHUOC", Goc = goc, KieuKichThuoc = _c.KichThuoc.Ten,
                    Diem1 = P(a, viTriDuong + huongNha * gong), Diem2 = P(b, viTriDuong + huongNha * gong),
                    DiemDuongKichThuoc = P((a + b) / 2, viTriDuong),
                };
                double w = DoDacChu.ChieuRong(k.ChuHienThi, ch);
                cho.Add((k, a, b, w));
            }

            // Đoạn đủ chỗ: chữ ở giữa. Đoạn hẹp: thử lần lượt các vị trí lệch ra ngoài.
            Hop HopTai(double t, double n, double w) => theoX
                ? Hop.TuTamVaKichThuoc(new Diem(t, n), w, 1.2 * ch)
                : Hop.TuTamVaKichThuoc(new Diem(n, t), 1.2 * ch, w);
            double nTren = viTriDuong + huongChu * lech, nDuoi = viTriDuong - huongChu * lech;
            var hep = new List<int>();
            for (int i = 0; i < cho.Count; i++)
            {
                var (k, a, b, w) = cho[i];
                if (b - a >= w + 1.0 * _s)
                {
                    var h = HopTai((a + b) / 2, nTren, w);
                    k.ViTriChu = h.Tam; hopChuoi.Add(h);
                }
                else hep.Add(i);
            }
            foreach (var i in hep)
            {
                var (k, a, b, w) = cho[i];
                double m = (a + b) / 2, d = 0.8 * _s;
                // Đoạn đầu chuỗi ưu tiên đưa chữ ra phía ngoài (trái/dưới), các đoạn khác ưu tiên phía sau.
                var phai = (b + w / 2 + d, nTren); var trai = (a - w / 2 - d, nTren);
                // Đoạn hẹp ở giữa chuỗi (khe nhiệt…) ưu tiên ghi phía dưới đường kích thước, ngay giữa đoạn.
                bool giua = i > 0 && i < cho.Count - 1;
                var thu = new List<(double T, double N)>();
                if (giua) thu.Add((m, nDuoi));
                thu.AddRange(new[]
                {
                    i == 0 ? trai : phai, i == 0 ? phai : trai,
                    (m, nDuoi), (b + w / 2 + d, nDuoi), (a - w / 2 - d, nDuoi),
                    (b + w * 1.5 + 2 * d, nTren), (a - w * 1.5 - 2 * d, nTren),
                });
                Hop? chon = null;
                foreach (var (t, n) in thu)
                {
                    var h = HopTai(t, n, w);
                    // Kiểm tra với hộp nới thêm 1,5 mm dọc chuỗi để hai số không dính liền nhau khó đọc.
                    var hNoi = theoX ? new Hop(h.XMin - 1.5 * _s, h.YMin, h.XMax + 1.5 * _s, h.YMax) : new Hop(h.XMin, h.YMin - 1.5 * _s, h.XMax, h.YMax + 1.5 * _s);
                    if (!hopChuoi.Any(o => o.Cat(hNoi)) && !_daDat.Any(o => o.Cat(h))) { chon = h; break; }
                }
                var hc = chon ?? HopTai(thu[0].T, thu[0].N, w);
                k.ViTriChu = hc.Tam; hopChuoi.Add(hc);
            }
            foreach (var c in cho) _to.Them(c.Kt);
            _daDat.AddRange(hopChuoi);
        }

        private void Them(Chu c)
        {
            _to.Them(c);
            _daDat.Add(DoDacChu.HopBao(c));
        }

        private void VeTieuDe(double xGiay, double yGiay)
        {
            var c = _g.Chu(TenBanVe, xGiay, yGiay - _c.CoChu.TenBanVe, _c.CoChu.TenBanVe, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);
            double w = DoDacChu.ChieuRong(TenBanVe, _c.CoChu.TenBanVe, dam: true);
            _g.Duong("KT-CHU", xGiay - w / 2, yGiay - _c.CoChu.TenBanVe - 1.2, xGiay + w / 2, yGiay - _c.CoChu.TenBanVe - 1.2);
            _g.Chu("TỶ LỆ 1:" + _to.TyLe, xGiay, yGiay - _c.CoChu.TenBanVe - 2.5, _c.CoChu.TyLe, CanLe.GiuaTren, "NX_CHU", VaiTroChu.TieuDe);
        }

        // ───────────────────────────── bảng ghi chú, ký hiệu, thông số ─────────────────────────────

        private sealed class BangChuanBi
        {
            public string TieuDe = "";
            public List<CotBang> Cot = new();
            public List<string[]> Hang = new();
            public bool CoHangTieuDe;
            public double Rong => Cot.Sum(c => c.Rong);
            public double Cao;
            public Action<int, int, double, double, double, double>? VeO;
        }

        private List<BangChuanBi> ChuanBiBang()
        {
            var ct = _m.CongTrinh;
            var ds = new List<BangChuanBi>();
            double W = _c.KhungTen.Rong;
            var tam = new ToGiay(new ToBanVe(), _c);

            // 1. Bảng ký hiệu cột
            var loaiCo = _m.Cot.GroupBy(c => c.Loai).OrderBy(g => g.Key).ToList();
            var kyHieu = new BangChuanBi
            {
                TieuDe = "BẢNG KÝ HIỆU CỘT",
                CoHangTieuDe = true,
                Cot = new() { new(24, true), new(14, true), new(W - 24 - 14 - 34 - 16), new(34, true), new(16, true) },
            };
            kyHieu.Hang.Add(new[] { "KÝ HIỆU", "MÃ", "LOẠI CỘT", "KT KÝ HIỆU (mm)", "SL" });
            foreach (var g in loaiCo)
            {
                var kt = _m.QuyTac.LayKichThuocCot(K.LoaiKhung, g.Key);
                kyHieu.Hang.Add(new[] { "", MaCot(g.Key), TenLoaiCot(g.Key), $"{kt.B:0}×{kt.H:0}", g.Count().ToString() });
            }
            kyHieu.Hang.Add(new[] { "", "", "Tổng số cột", "", _m.Cot.Count.ToString() });
            kyHieu.VeO = (r, c, x, y, w, h) =>
            {
                if (c != 0 || r == 0 || r > loaiCo.Count) return;
                var loai = loaiCo[r - 1].Key;
                var tamO = _to.TuGiay(x + w / 2, y + h / 2);
                // Ký hiệu trong bảng phóng to tối đa 1,5 lần nhưng không vượt 70% ô.
                var ktc = _m.QuyTac.LayKichThuocCot(K.LoaiKhung, loai);
                double lon = Math.Max(ktc.B, ktc.H);
                double tyLe = Math.Min(1.5, 0.7 * Math.Min(w, h) * _s / lon);
                _to.Them(new ChenKhoi { Lop = "KT-COT", TenKhoi = TenKhoi(K.LoaiKhung, loai), ViTri = tamO, Goc = loai == LoaiCot.Hoi ? 90 : 0, TyLe = tyLe });
            };

            // 2. Bảng thông số chính
            var ts = new BangChuanBi { TieuDe = "THÔNG SỐ CHÍNH", Cot = new() { new(62), new(W - 62) } };
            string Met(double v) => DinhDang.Met(v);
            ts.Hang.Add(new[] { "Loại khung", K.LoaiKhung == LoaiKhung.ThepTienChe ? "Khung thép tiền chế" : $"Khung BTCT {(K.PhuongPhapThiCong == PhuongPhapThiCong.LapGhep ? "lắp ghép" : "toàn khối")}" });
            ts.Hang.Add(new[] { "Nhịp nhà", MoTaDanhSach(K.Nhip) });
            ts.Hang.Add(new[] { "Bước cột", MoTaDanhSach(_m.BuocCot) });
            ts.Hang.Add(new[] { "Kích thước (trục – trục)", $"{Met(RongNha)} × {Met(DaiNha)}" });
            ts.Hang.Add(new[] { "Cao độ đỉnh cột", "+" + (K.CaoDoDinhCot / 1000).ToString("0.000", CultureInfo.InvariantCulture) });
            ts.Hang.Add(new[] { "Độ dốc mái / cửa trời", $"{K.DoDocMai.ToString("0.#", CultureInfo.InvariantCulture)}% / {(K.CuaTroi ? "có" : "không")}" });
            foreach (var c in ct.CauTruc)
                ts.Hang.Add(new[] { $"Cầu trục nhịp {c.Nhip}", $"{c.SoLuong} × {c.SucNang:0.##} T, Lk = {Met(c.NhipCauTruc)}, đỉnh ray +{(c.CaoDoDinhRay / 1000).ToString("0.000", CultureInfo.InvariantCulture)}" });
            if (ct.KhoiVanPhong is KhoiVanPhong vp)
                ts.Hang.Add(new[] { "Khối văn phòng", $"{vp.SoTang} tầng, trục {vp.TuTrucNgang}÷{vp.DenTrucNgang} / {vp.TuTrucDoc}÷{vp.DenTrucDoc}" });
            ts.Hang.Add(new[] { "Vùng gió / địa hình", $"{ct.ThongTin.DiaDiem.VungGio} / {ct.ThongTin.DiaDiem.DangDiaHinh}" });

            // 3. Ghi chú
            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            var dong = new List<string>
            {
                "Kích thước ghi bằng mm, cao độ ghi bằng m.",
                $"Cốt ±0.000 là cốt nền hoàn thiện trong xưởng{(ct.ThongTin.CotNen != 0 ? $" (cốt nền {(ct.ThongTin.CotNen / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture)} so với cốt chuẩn)" : "")}.",
            };
            if (_m.QuyTac.CotBienMepNgoaiTrungTruc) dong.Add("Cột biên: mép ngoài cột trùng trục định vị biên.");
            var luiHoi = _m.QuyTac.LayTamCotDauHoiCachTruc(K.LoaiKhung);
            dong.Add(luiHoi is double lh ? $"Cột khung đầu hồi: tâm cột lùi vào {lh:0} mm so với trục hồi; cột hồi C3 mép ngoài trùng trục hồi." : "Cột khung đầu hồi và cột hồi C3: mép ngoài cột trùng trục hồi.");
            if (_m.KheNhiet.Count > 0)
                dong.Add($"Khe nhiệt độ tại trục {string.Join(", ", _m.KheNhiet.Select(k => k.TenTruc))}: cột đôi, tâm mỗi cột cách trục {_m.KheNhiet[0].BeRong / 2:0} mm.");
            if (_m.GioiHanKheNhiet is GioiHanKheNhiet ghk)
                dong.Add($"Giới hạn khoảng cách khe nhiệt dọc nhà {Met(ghk.Doc)} ({ghk.Nguon}); giá trị lấy từ tệp cấu hình, kỹ sư cần xác nhận.");
            if (ct.CauTruc.Count > 0) dong.Add("Nét đứt trong nhịp là tim ray cầu trục, cách trục định vị λ ghi trong bảng thông số.");
            dong.Add("Kích thước ký hiệu cột là sơ bộ để định vị; tiết diện chính thức theo bản vẽ kết cấu.");
            dong.Add("Bản vẽ sinh tự động từ mô hình công trình. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.");
            for (int i = 0; i < dong.Count; i++) gc.Hang.Add(new[] { (i + 1) + ".", dong[i] });

            ds.Add(gc); ds.Add(kyHieu); ds.Add(ts);
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b == gc ? 5.5 : 7);
            return ds;
        }

        private static string MoTaDanhSach(IReadOnlyList<double> ds)
        {
            var nhom = new List<(double V, int N)>();
            foreach (var v in ds)
            {
                int n = nhom.Count - 1;
                if (n >= 0 && Math.Abs(nhom[n].V - v) < 0.5) nhom[n] = (nhom[n].V, nhom[n].N + 1);
                else nhom.Add((v, 1));
            }
            return string.Join(" + ", nhom.Select(g => (g.N > 1 ? g.N + " × " : "") + DinhDang.Met(g.V)));
        }

        private void VeBangVaKhungTen(List<BangChuanBi> bangs, bool boCucPhai)
        {
            var ct = _m.CongTrinh;
            _g.VeKhungTen(new NoiDungKhungTen
            {
                ChuDauTu = ct.ThongTin.ChuDauTu,
                CongTrinh = (ct.ThongTin.Ten + (string.IsNullOrWhiteSpace(ct.ThongTin.DiaDiem.Ten) ? "" : " – " + ct.ThongTin.DiaDiem.Ten)).ToUpperInvariant(),
                HangMuc = ct.ThongTin.HangMuc.ToUpperInvariant(),
                TenBanVe = TenBanVe,
                KyHieu = _to.KyHieu,
                Ngay = _tc.Ngay,
                SoTo = _tc.SoTo,
            });
            double xPhai = _to.RongGiay - _c.Le.Phai;
            if (boCucPhai)
            {
                double x = xPhai - _c.KhungTen.Rong;
                double y = _to.CaoGiay - _c.Le.Tren - KhoangHo;
                foreach (var b in bangs)
                {
                    _g.VeBang(b.TieuDe, x, y - 4, b.Cot, b.Hang, b.CoHangTieuDe, b.TieuDe == "GHI CHÚ" ? 5.5 : 7, b.VeO);
                    y -= b.Cao + KhoangHo;
                }
            }
            else
            {
                double x = xPhai - _c.KhungTen.Rong - KhoangHo;
                double yTren = _c.Le.Duoi + Math.Max(_c.KhungTen.Cao, bangs.Max(b => b.Cao));
                foreach (var b in bangs)
                {
                    x -= b.Rong;
                    _g.VeBang(b.TieuDe, x, yTren - 4, b.Cot, b.Hang, b.CoHangTieuDe, b.TieuDe == "GHI CHÚ" ? 5.5 : 7, b.VeO);
                    x -= KhoangHo;
                }
            }
        }
    }
}
