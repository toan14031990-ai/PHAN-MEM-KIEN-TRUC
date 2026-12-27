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
    /// <summary>Sinh tờ "MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT" từ mô hình đã dựng.</summary>
    public sealed class MatBangDinhVi : MatBangCoSo
    {
        public const string TenBanVe = "MẶT BẰNG ĐỊNH VỊ LƯỚI TRỤC, CỘT";

        public MatBangDinhVi(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null) : base(m, c, tc) { }

        protected override ThongTinHinh? HinhCuaTo => new(LoaiHinhVe.MatBang, 1, default);
        protected override string TieuDeTo => TenBanVe;
        private double ChanNgoai => _c.KichThuoc.KhoangCachDenNha + 2 * _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2;
        private double ChanTrong => _c.KichThuoc.KhoangCachDenNha + _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2;
        protected override double Chan(Phia phia, double s) => phia is Phia.Trai or Phia.Duoi ? ChanNgoai : ChanTrong;
        protected override Hop HopNha => HopNhaCoVp;

        protected override IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => (theoX ? Luoi.TrucNgang : Luoi.TrucDoc).Select(t => t.ToaDo);
        protected override void VeNoiDung()
        {
            TaoKhoiCot();
            VeBaoChe();
            VeVanPhong();
            VeCauTruc();
            VeCot();
            VeKheNhiet();
            VeLuoiTrucVaKichThuoc();
        }

        protected override string KyHieuTo() => _tc.KyHieu ??
            (string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.MaHoSo) ? "KT-01" : _m.CongTrinh.ThongTin.MaHoSo + "-KT-01");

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
            var vung = _m.KienTruc.VungVanPhong;
            if (vung == null) return;
            double ax = vung.X0, bx = vung.X1, cy = vung.Y0, dy = vung.Y1;
            // Ranh giới văn phòng vẽ thụt vào 1,5 mm (trên giấy) để không trùng nét trục.
            double t = 1.5 * _s;
            _to.Them(new DaTuyen("KT-VANPHONG", new[] { new Diem(ax + t, cy + t), new Diem(bx - t, cy + t), new Diem(bx - t, dy - t), new Diem(ax + t, dy - t) }, true));
            double ht = vp.ChieuCaoTang.Count == 1 ? vp.ChieuCaoTang[0] : vp.ChieuCaoTang[0];
            string cao = vp.ChieuCaoTang.Count == 1 ? $"tầng cao {DinhDang.Met(ht)}" : "tầng cao " + string.Join("/", vp.ChieuCaoTang.Select(x => (x / 1000).ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ','))) + " m";
            // Đặt chữ ở khoảng trống giữa hai trục (tránh hàng cột trên trục phụ).
            var ys = vung.TrucDoc.Select(t => t.ToaDo).Append(cy).Append(dy).Distinct().OrderBy(v => v).ToList();
            var xs = vung.TrucNgang.Select(t => t.ToaDo).Append(ax).Append(bx).Distinct().OrderBy(v => v).ToList();
            double yTam = KhoangTrongLonNhat(ys), xTam = KhoangTrongLonNhat(xs);
            // Trục đầu hồi có hàng cột hồi + mã cột (C3…) sát mép trong: ưu tiên khoảng giữa hai trục KHÔNG chạm đầu hồi.
            double xDau = Luoi.TrucNgang.Min(x => x.ToaDo), xCuoi = Luoi.TrucNgang.Max(x => x.ToaDo);
            var xsTrong = xs.OrderBy(x => x).ToList();
            var khoang = Enumerable.Range(0, Math.Max(0, xsTrong.Count - 1)).Select(i => (A: xsTrong[i], B: xsTrong[i + 1]))
                .Where(k => Math.Abs(k.A - xDau) > 1 && Math.Abs(k.B - xCuoi) > 1).ToList();
            if (khoang.Count > 0)
            {
                double rong = khoang.Max(k => k.B - k.A);
                if (rong >= 0.99 * (xsTrong.Count < 2 ? 0 : Enumerable.Range(0, xsTrong.Count - 1).Max(i => xsTrong[i + 1] - xsTrong[i])))
                {
                    var k = khoang.First(k => k.B - k.A >= rong - 1);
                    xTam = (k.A + k.B) / 2;
                }
            }
            Them(new Chu { Lop = "KT-CHU", NoiDung = $"KHỐI VĂN PHÒNG {vp.SoTang} TẦNG", ViTri = new Diem(xTam, yTam + 0.8 * _s), ChieuCao = _c.CoChu.GhiChu * _s, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
            Them(new Chu { Lop = "KT-CHU", NoiDung = $"({cao})", ViTri = new Diem(xTam, yTam - 0.8 * _s), ChieuCao = Co(2.0) * _s, CanLe = CanLe.GiuaTren });
        }

        private void VeCauTruc()
        {
            var doc = Luoi.TrucDocChinh.ToList();
            var vp = _m.CongTrinh.KhoiVanPhong;
            foreach (var nhom in _m.CongTrinh.CauTruc.GroupBy(c => c.Nhip))
            {
                var ct = nhom.First();
                double y0 = doc[ct.Nhip - 1].ToaDo, y1 = doc[ct.Nhip].ToaDo;
                // Đường chạy cầu trục cùng mô hình kết cấu (ray dừng trước văn phòng khi văn phòng cao hơn đường chạy).
                var dc = DoanChayCauTruc.Tinh(ct, Luoi, _m.QuyTacKienTruc.CauTruc);
                double xa = dc.X0, xb = dc.X1;
                foreach (var y in new[] { y0 + ct.TimRayDenTruc, y1 - ct.TimRayDenTruc })
                    _to.Them(new DuongThang("KT-CAUTRUC", new Diem(xa, y), new Diem(xb, y)));
                VeChanCuoiRay(_to, _m, nhom.Select(c => _m.CongTrinh.CauTruc.IndexOf(c)));
                string sucNang = string.Join(" + ", nhom.Select(c => (c.SoLuong > 1 ? c.SoLuong + "×" : "") + c.SucNang.ToString("0.##", CultureInfo.InvariantCulture) + " T"));
                string cd = ct.CheDoLamViec switch { CheDoLamViec.Nhe => "nhẹ", CheDoLamViec.TrungBinh => "trung bình", CheDoLamViec.Nang => "nặng", _ => "rất nặng" };
                double x = DaiNha / 2;
                var khe = _m.KheNhiet.Select(k => k.X).ToList();
                // Tránh đặt đúng vị trí khe nhiệt hoặc trục: lấy giữa bước gần tâm nhất.
                var xs = Luoi.TrucNgang.Select(t => t.ToaDo).Where(v => v >= xa - 1 && v <= xb + 1).ToList();
                // Chữ đặt giữa một bước cột gần 1/3 chiều dài, không chạm nét khe nhiệt.
                double nuaRong = DoDacChu.ChieuRong($"Lk = {DinhDang.Met(ct.NhipCauTruc)}, ray +0.000, chế độ trung bình", Co(2.0) * _s) / 2 + 2 * _s;
                double muc = xa + (xb - xa) / 3;
                double tot = x, kc = double.MaxValue;
                for (int i = 0; i + 1 < xs.Count; i++) { double m = (xs[i] + xs[i + 1]) / 2; if (Math.Abs(m - muc) < kc && khe.All(k => Math.Abs(k - m) > nuaRong)) { kc = Math.Abs(m - muc); tot = m; } }
                double ym = (y0 + y1) / 2;
                Them(new Chu { Lop = "KT-CHU", NoiDung = $"CẦU TRỤC Q = {sucNang}", ViTri = new Diem(tot, ym + 0.8 * _s), ChieuCao = _c.CoChu.GhiChu * _s, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
                Them(new Chu { Lop = "KT-CHU", NoiDung = $"Lk = {DinhDang.Met(ct.NhipCauTruc)}, ray +{(ct.CaoDoDinhRay / 1000).ToString("0.000", CultureInfo.InvariantCulture)}, chế độ {cd}", ViTri = new Diem(tot, ym - 0.8 * _s), ChieuCao = Co(2.0) * _s, CanLe = CanLe.GiuaTren });
            }
        }

        /// <summary>Chặn cuối ray trên mặt bằng: khối chữ nhật (dài × rộng cánh chặn) ở hai đầu mỗi ray, theo mô hình kết cấu.</summary>
        internal static void VeChanCuoiRay(ToBanVe to, MoHinhDaDung m, IEnumerable<int> cauTruc, string lop = "KT-CAUTRUC")
        {
            var ds = new HashSet<int>(cauTruc);
            foreach (var r in m.KetCau.ChanCuoiRayDs.Where(r => ds.Contains(r.CauTruc)))
            {
                double xa = Math.Min(r.X, r.XNgoai), xb = Math.Max(r.X, r.XNgoai), b = r.TietDien.B / 2;
                to.Them(new DaTuyen(lop, new[] { new Diem(xa, r.Y - b), new Diem(xb, r.Y - b), new Diem(xb, r.Y + b), new Diem(xa, r.Y + b) }, true));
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

        private void VeLuoiTrucVaKichThuoc()
        {
            var kt = _c.KichThuoc;
            double bc = BaoChe;
            var hn = HopNhaCoVp;
            double mepDuoi = hn.YMin, mepTren = hn.YMax, mepTrai = hn.XMin, mepPhai = hn.XMax;
            var trucNgang = TrucNgangCoVp; var trucDoc = TrucDocCoVp;
            double d0 = kt.KhoangCachDenNha * _s, dl = kt.KhoangCachLop * _s;

            // Điểm chuỗi chi tiết theo X: mép bao che, mọi trục (kể cả phụ), cột đôi khe nhiệt, tâm cột khung đầu hồi lệch trục.
            var ngangChinh = trucNgang.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList();
            var dsX = new List<double> { mepTrai, mepPhai };
            dsX.AddRange(trucNgang.Select(t => t.ToaDo));
            foreach (var k in _m.KheNhiet) { dsX.Add(k.X - k.BeRong / 2); dsX.Add(k.X + k.BeRong / 2); dsX.Remove(k.X); }
            double? lui = _m.QuyTac.LayTamCotDauHoiCachTruc(K.LoaiKhung);
            if (lui is double l && l > 0) { dsX.Add(l); dsX.Add(DaiNha - l); }

            // Điểm chuỗi chi tiết theo Y: mép bao che, mọi trục dọc, cột hồi.
            var dsY = new List<double> { mepDuoi, mepTren };
            dsY.AddRange(trucDoc.Select(t => t.ToaDo));
            dsY.AddRange(_m.Cot.Where(c => c.Loai == LoaiCot.Hoi).Select(c => c.Y));

            var docChinh = trucDoc.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList();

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

            var tamNgangDuoi = DatDauTruc(trucNgang, tamDuoi, -1, true);
            var tamNgangTren = DatDauTruc(trucNgang, tamTren, +1, true);
            var tamDocTrai = DatDauTruc(trucDoc, tamTrai, -1, false);
            var tamDocPhai = DatDauTruc(trucDoc, tamPhai, +1, false);

            for (int i = 0; i < trucNgang.Count; i++)
            {
                var t = trucNgang[i];
                double ya = tamNgangDuoi[i] + r, yb = tamNgangTren[i] - r;
                if (t.LaTrucPhu)
                {
                    // Trục phụ: chỉ kéo trong phạm vi khối văn phòng + ra tới đầu trục cho dễ đọc
                    _to.Them(new DuongThang("KT-TRUC", new Diem(t.ToaDo, ya), new Diem(t.ToaDo, yb)));
                }
                else _to.Them(new DuongThang("KT-TRUC", new Diem(t.ToaDo, ya), new Diem(t.ToaDo, yb)));
                VeVongTruc(new Diem(t.ToaDo, tamNgangDuoi[i]), t.Ten, r);
                VeVongTruc(new Diem(t.ToaDo, tamNgangTren[i]), t.Ten, r, 180);
            }
            for (int i = 0; i < trucDoc.Count; i++)
            {
                var t = trucDoc[i];
                _to.Them(new DuongThang("KT-TRUC", new Diem(tamDocTrai[i] + r, t.ToaDo), new Diem(tamDocPhai[i] - r, t.ToaDo)));
                VeVongTruc(new Diem(tamDocTrai[i], t.ToaDo), t.Ten, r, -90);
                VeVongTruc(new Diem(tamDocPhai[i], t.ToaDo), t.Ten, r, 90);
            }
        }

        /// <summary>Tâm các đầu trục trên một hàng; trục quá sát nhau thì đẩy ra hàng ngoài và vẽ đường dẫn gãy.</summary>
        // ───────────────────────────── bảng ghi chú, ký hiệu, thông số ─────────────────────────────

        protected override List<BangChuanBi> ChuanBiBang()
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
            kyHieu.Hang.Add(new[] { "KÝ HIỆU", "MÃ", "LOẠI CỘT", "TIẾT DIỆN (mm)", "SL" });
            foreach (var g in loaiCo)
            {
                var kt = _m.QuyTac.LayKichThuocCot(_m.CongTrinh, g.Key);
                bool theoKc = NhaXuong.Core.CauHinh.QuyTacThietKe.CotTheoKetCau(_m.CongTrinh, g.Key);
                string td = theoKc && K.LoaiKhung == LoaiKhung.ThepTienChe ? $"I{kt.H:0}×{kt.B:0}" : $"{kt.B:0}×{kt.H:0}";
                kyHieu.Hang.Add(new[] { "", MaCot(g.Key), TenLoaiCot(g.Key), td, g.Count().ToString() });
            }
            kyHieu.Hang.Add(new[] { "", "", "Tổng số cột", "", _m.Cot.Count.ToString() });
            kyHieu.VeO = (r, c, x, y, w, h) =>
            {
                if (c != 0 || r == 0 || r > loaiCo.Count) return;
                var loai = loaiCo[r - 1].Key;
                var tamO = _to.TuGiay(x + w / 2, y + h / 2);
                // Ký hiệu trong bảng phóng to tối đa 1,5 lần nhưng không vượt 70% ô.
                var ktc = _m.QuyTac.LayKichThuocCot(_m.CongTrinh, loai);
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
            ts.Hang.Add(new[] { "Độ dốc mái / cửa trời", $"{_m.KienTruc.Mai.DoDoc.ToString("0.#", CultureInfo.InvariantCulture)}% / {(_m.KienTruc.Mai.CuaTroi.Count > 0 ? "có" : "không")}" });
            foreach (var c in ct.CauTruc)
                ts.Hang.Add(new[] { $"Cầu trục nhịp {c.Nhip}", $"{c.SoLuong} × {c.SucNang:0.##} T, Lk = {Met(c.NhipCauTruc)}, đỉnh ray +{(c.CaoDoDinhRay / 1000).ToString("0.000", CultureInfo.InvariantCulture)}" });
            if (ct.KhoiVanPhong is KhoiVanPhong vp)
                ts.Hang.Add(new[] { "Khối văn phòng", vp.LaNgoaiXuong() && _m.KienTruc.VungVanPhong is { } vv
                    ? $"{vp.SoTang} tầng, ngoài xưởng, trục {vv.TrucNgang.First().Ten}÷{vv.TrucNgang.Last().Ten} / {vv.TrucDoc.First().Ten}÷{vv.TrucDoc.Last().Ten}, khe lún {vp.KheLun:0} mm"
                    : $"{vp.SoTang} tầng, trục {vp.TuTrucNgang}÷{vp.DenTrucNgang} / {vp.TuTrucDoc}÷{vp.DenTrucDoc}" });
            ts.Hang.Add(new[] { "Vùng gió / địa hình", $"{ct.ThongTin.DiaDiem.VungGio} / {ct.ThongTin.DiaDiem.DangDiaHinh}" });

            // 3. Ghi chú
            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            var dong = new List<string>
            {
                "Kích thước ghi bằng mm, cao độ ghi bằng m.",
                $"Cốt ±0.000 là cốt nền hoàn thiện trong {(ct.LaNhaVanPhong ? "nhà" : "xưởng")}{(ct.ThongTin.CotNen != 0 ? $" (cốt nền {(ct.ThongTin.CotNen / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture)} so với cốt chuẩn)" : "")}.",
            };
            if (_m.QuyTac.CotBienMepNgoaiTrungTruc) dong.Add("Cột biên: mép ngoài cột trùng trục định vị biên.");
            var luiHoi = _m.QuyTac.LayTamCotDauHoiCachTruc(K.LoaiKhung);
            dong.Add(luiHoi is double lh ? $"Cột khung đầu hồi: tâm cột lùi vào {lh:0} mm so với trục hồi; cột hồi C3 mép ngoài trùng trục hồi." : "Cột khung đầu hồi và cột hồi C3: mép ngoài cột trùng trục hồi.");
            if (_m.KheNhiet.Count > 0)
                dong.Add($"Khe nhiệt độ tại trục {string.Join(", ", _m.KheNhiet.Select(k => k.TenTruc))}: cột đôi, tâm mỗi cột cách trục {_m.KheNhiet[0].BeRong / 2:0} mm.");
            if (_m.GioiHanKheNhiet is GioiHanKheNhiet ghk)
                dong.Add($"Giới hạn khoảng cách khe nhiệt dọc nhà {Met(ghk.Doc)} ({ghk.Nguon}); giá trị lấy từ tệp cấu hình, kỹ sư cần xác nhận.");
            if (ct.CauTruc.Count > 0) dong.Add("Nét đứt trong nhịp là tim ray cầu trục, cách trục định vị λ ghi trong bảng thông số; khối chữ nhật ở hai đầu ray là chặn cuối ray.");
            foreach (var (i, d) in _m.KetCau.DoanChay.Where(x => !x.Doan.SuotNha))
                dong.Add($"Cầu trục nhịp {ct.CauTruc[i].Nhip}: đường chạy {d.MoTa}, dừng trước khối văn phòng; chặn cuối ray cách trục {(d.DungDau ? d.TrucDau : d.TrucCuoi)} {DinhDang.Mm(Math.Abs(d.DungDau ? d.XChanDau - d.X0 : d.X1 - d.XChanCuoi))}.");
            dong.Add("Kích thước ký hiệu cột là sơ bộ để định vị; tiết diện chính thức theo bản vẽ kết cấu.");
            dong.Add("Bản vẽ sinh tự động từ mô hình công trình. Kỹ sư có chứng chỉ phải kiểm tra và ký trước khi phát hành.");
            for (int i = 0; i < dong.Count; i++) gc.Hang.Add(new[] { (i + 1) + ".", dong[i] });

            ds.Add(gc); ds.Add(kyHieu); ds.Add(ts);
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b == gc ? 5.5 : 7);
            return ds;
        }

    }
}
