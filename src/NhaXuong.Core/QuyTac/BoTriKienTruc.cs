using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Dựng phần kiến trúc từ mô hình: tường bao từng mặt, vách ngăn, khối văn phòng (phòng, tường, thang để trống),
    /// cửa (khai báo + tự bố trí), mã cửa, kiểm tra cửa, nền ngoài nhà, ký hiệu mặt cắt/mặt đứng.</summary>
    public sealed partial class BoTriKienTruc
    {
        private readonly CongTrinh _ct;
        private readonly LuoiTruc _l;
        private readonly List<CotDinhVi> _cot;
        private readonly List<KheNhietDinhVi> _khe;
        private readonly QuyTacThietKe _qt;
        private readonly QuyTacKienTruc _q;
        private DanhSachThongBao _tb;
        private readonly KienTruc _kt;
        private readonly MoHinhKienTruc _kq = new();
        private readonly double L, B, bc;
        private readonly List<Mat> _mat = new();

        /// <summary>Một mặt nhà: tường chạy theo X (mặt dọc) hoặc theo Y (mặt hồi), nằm trên trục <see cref="Truc"/>.</summary>
        private sealed record Mat(string Truc, bool TheoX, double ToaDoTruc, Diem2 N)
        {
            public Diem2 DiemTruc(double s) => TheoX ? new Diem2(s, ToaDoTruc) : new Diem2(ToaDoTruc, s);
        }

        private BoTriKienTruc(CongTrinh ct, LuoiTruc l, List<CotDinhVi> cot, List<KheNhietDinhVi> khe, QuyTacThietKe qt, QuyTacKienTruc q, DanhSachThongBao tb)
        {
            _ct = ct; _l = l; _cot = cot; _khe = khe; _qt = qt; _q = q; _tb = tb;
            _kt = ct.KienTruc ?? new KienTruc();
            L = l.ChieuDai; B = l.ChieuRong; bc = ct.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0;
            var ngang = l.TrucNgangChinh.ToList(); var doc = l.TrucDocChinh.ToList();
            _mat.Add(new Mat(doc[0].Ten, true, doc[0].ToaDo, new Diem2(0, 1)));
            _mat.Add(new Mat(doc[doc.Count - 1].Ten, true, doc[doc.Count - 1].ToaDo, new Diem2(0, -1)));
            _mat.Add(new Mat(ngang[0].Ten, false, ngang[0].ToaDo, new Diem2(1, 0)));
            _mat.Add(new Mat(ngang[ngang.Count - 1].Ten, false, ngang[ngang.Count - 1].ToaDo, new Diem2(-1, 0)));
        }

        public static MoHinhKienTruc Dung(CongTrinh ct, LuoiTruc l, List<CotDinhVi> cot, List<KheNhietDinhVi> khe, QuyTacThietKe qt, QuyTacKienTruc q, DanhSachThongBao tb)
        {
            var b = new BoTriKienTruc(ct, l, cot, khe, qt, q, tb);
            b.Chay();
            return b._kq;
        }

        private void Chay()
        {
            _kq.HuongBac = _kt.HuongBac;
            _kq.CaoMatPhangCat = _q.CaoMatPhangCat;
            var vp = _ct.KhoiVanPhong;
            if (vp != null)
            {
                _kq.VungVanPhong = VungVanPhong.Tinh(_ct, _l, _qt);
                if (_kq.VungVanPhong == null) vp = null;
                else _kq.VanPhong = _kq.VungVanPhong.Hop;
            }
            DungTuongBao();
            DungVachNgan();
            DungKhuVeSinh();
            DungNhieuTangTruocCua();
            DungVanPhongTang();
            DungNhaVanPhong();
            if (!_dungThu) DungVeSinhTheoNguoi();
            else foreach (var k in _khuThu) { _kq.KhuVeSinh.Add(k); _khuWc.Add((k.X0, k.Y0, k.X1, k.Y1)); }
            if (!_dungThu) DungVeSinhThem();
            if (vp != null) DungVanPhong(vp);
            DatCuaKhaiBao();
            bool tuDong = _kt.TuDongBoTriCua ?? _kt.Cua.Count == 0;
            if (_ct.LaNhaVanPhong) { if (tuDong) DatCuaNhaVanPhong(); }
            else { if (tuDong) TuDongBoTriCua(); LapCuaSoNhieuTang(); if (tuDong) LouverDocNhaNhieuTang(); }
            ThongGioWc();
            ChieuSangBuongThang();
            DungMai();
            CaoTuongThuHoi();
            DatCuaTroi();
            if (tuDong) LoiVaoTuTrenCao(); // sau khi có mái: chiều dài bãi đỗ xe chữa cháy theo khối tích
            if (vp != null) DatCuaVanPhong(vp);
            ApKieuCua();
            GanKhoaRieng();
            ApXoaCua();
            DatCuaThem();
            ApSuaTayCua();
            XoaCuaSuaTay();
            ApSoO();
            LouverTangNhuongCho();
            NhacCuaDaXoa();
            GanMaCua();
            KiemTraCua();
            KiemTraCuaVuotTuong();
            DungNen();
            ToMauVach();
            DungOpTrangTri();
            TinhDienTichPhong();
            BoTriThietBiVeSinh();
            DungCauThang();
            DungThangNhieuTang();
            BoTriTran();
            BoTriDenXuongThang();
            DungKyHieu(); // sau cùng: đường cắt chọn theo chỗ thang, cửa cuốn
        }

        // ───────────────────────────── tường bao ─────────────────────────────

        private static VatLieuCat DoiVatLieu(VatLieuXay v) => v switch { VatLieuXay.GachDac => VatLieuCat.GachDac, VatLieuXay.GachRong => VatLieuCat.GachRong, _ => VatLieuCat.Block };

        private (double S0, double S1)? KhoangVanPhongTrenMat(Mat m)
        {
            if (!_kq.VanPhong.HasValue) return null;
            var (x0, y0, x1, y1) = _kq.VanPhong.Value;
            if (_kq.VungVanPhong is { NgoaiXuong: true } v)
            {
                // Ngoài xưởng: chỉ mặt ghép có đoạn văn phòng áp vào.
                if (m.TheoX && ((v.ChungDuoi && Math.Abs(y0 - m.ToaDoTruc) < 1) || (v.ChungTren && Math.Abs(y1 - m.ToaDoTruc) < 1))) return (x0, x1);
                if (!m.TheoX && ((v.ChungTrai && Math.Abs(x0 - m.ToaDoTruc) < 1) || (v.ChungPhai && Math.Abs(x1 - m.ToaDoTruc) < 1))) return (y0, y1);
                return null;
            }
            if (m.TheoX && (Math.Abs(y0 - m.ToaDoTruc) < 1 || Math.Abs(y1 - m.ToaDoTruc) < 1)) return (x0, x1);
            if (!m.TheoX && (Math.Abs(x0 - m.ToaDoTruc) < 1 || Math.Abs(x1 - m.ToaDoTruc) < 1)) return (y0, y1);
            return null;
        }

        private double ToaDoTrucDoc(string ten) => _l.TrucDoc.FirstOrDefault(t => t.Ten == ten)?.ToaDo ?? double.NaN;
        private double ToaDoTrucNgang(string ten) => _l.TrucNgang.FirstOrDefault(t => t.Ten == ten)?.ToaDo ?? double.NaN;

        private void DungTuongBao()
        {
            var macDinh = new TuongBaoKhaiBao { PhanXay = _q.TuongBaoMacDinh.PhanXay, PhanTren = _q.TuongBaoMacDinh.PhanTren };
            var chung = CaoTuong;
            if (chung.DayTuongBao is double dayBao && dayBao > 0)
                macDinh.PhanXay = new TuongXayKhaiBao { Cao = macDinh.PhanXay.Cao, Day = dayBao, VatLieu = macDinh.PhanXay.VatLieu, MaMau = macDinh.PhanXay.MaMau };
            if (chung.TamTuongBao != null || chung.DayTamTuongBao != null)
            {
                var cu = macDinh.PhanTren; var loai = chung.TamTuongBao ?? cu.Loai;
                macDinh.PhanTren = new TamBaoCheKhaiBao { Loai = loai, Day = chung.DayTamTuongBao ?? (loai == cu.Loai ? cu.Day : TamBaoCheKhaiBao.DayMacDinh(loai)), MaMau = cu.MaMau };
            }
            // Chiều dày mặc định không vượt khoảng mép ngoài bao che đến trục, để tường không lấn vào cột.
            if (bc >= 100 && macDinh.PhanXay.Day > bc)
                macDinh.PhanXay = new TuongXayKhaiBao { Cao = macDinh.PhanXay.Cao, Day = bc, VatLieu = macDinh.PhanXay.VatLieu };

            for (int i = 0; i < _kt.TuongBao.Count; i++)
            {
                var t = _kt.TuongBao[i];
                string p = $"kienTruc.tuongBao[{i}]";
                if (_mat.All(m => m.Truc != t.Truc))
                    _tb.Loi(p + ".truc", $"Trục '{t.Truc}' không phải trục biên. Tường bao chỉ đặt trên: {string.Join(", ", _mat.Select(m => m.Truc))}.");
                if (t.PhanXay != null && (t.PhanXay.Cao < 0 || (t.PhanXay.Cao > 0 && t.PhanXay.Day <= 0)))
                    _tb.Loi(p + ".phanXay", "Phần xây phải có chiều cao ≥ 0 và chiều dày > 0.");
                if ((t.PhanXay?.Cao ?? 0) <= 0 && (t.PhanTren == null || t.PhanTren.Loai == LoaiTamBaoChe.Khong))
                    _tb.Loi(p, "Đoạn tường không xây và không có tấm bao che: chọn phanTren.loai hoặc nhập phanXay.cao.");
            }

            if (CaoTuong.TuongBao is double caoBao)
                macDinh.PhanXay = new TuongXayKhaiBao { Cao = caoBao, Day = macDinh.PhanXay.Day, VatLieu = macDinh.PhanXay.VatLieu, MaMau = macDinh.PhanXay.MaMau };

            // Mặt dọc trước (sở hữu góc nhà), sau đó mặt hồi chèn giữa mặt trong của hai mặt dọc.
            foreach (var m in _mat)
            {
                double s0, s1;
                if (m.TheoX) { s0 = -bc; s1 = L + bc; }
                else
                {
                    double DayGoc(Mat md, double x) => _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == md.Truc)
                        .Where(w => Math.Min(w.Dau.X, w.Cuoi.X) <= x + 1 && Math.Max(w.Dau.X, w.Cuoi.X) >= x - 1).Select(w => w.Day).DefaultIfEmpty(0).Max();
                    double xGoc = m.ToaDoTruc + (m.N.X > 0 ? -bc : bc);
                    s0 = -bc + DayGoc(_mat[0], xGoc); s1 = B + bc - DayGoc(_mat[1], xGoc);
                }
                var cacDoan = new List<(double A, double B, TuongBaoKhaiBao K, string Nguon)>();
                for (int i = 0; i < _kt.TuongBao.Count; i++)
                {
                    var t = _kt.TuongBao[i];
                    if (t.Truc != m.Truc) continue;
                    double a = s0, b = s1;
                    var ds = m.TheoX ? _l.TrucNgang : _l.TrucDoc;
                    if (t.TuTruc != null)
                    {
                        var tt = ds.FirstOrDefault(x => x.Ten == t.TuTruc);
                        if (tt == null) { _tb.Loi($"kienTruc.tuongBao[{i}].tuTruc", $"Không có trục '{t.TuTruc}' vuông góc với mặt {m.Truc}. Các trục: {string.Join(", ", ds.Select(x => x.Ten))}."); continue; }
                        if (tt.ToaDo > ds.Min(x => x.ToaDo) + 1) a = tt.ToaDo;
                    }
                    if (t.DenTruc != null)
                    {
                        var tt = ds.FirstOrDefault(x => x.Ten == t.DenTruc);
                        if (tt == null) { _tb.Loi($"kienTruc.tuongBao[{i}].denTruc", $"Không có trục '{t.DenTruc}' vuông góc với mặt {m.Truc}. Các trục: {string.Join(", ", ds.Select(x => x.Ten))}."); continue; }
                        if (tt.ToaDo < ds.Max(x => x.ToaDo) - 1) b = tt.ToaDo;
                    }
                    if (b <= a + 1) { _tb.Loi($"kienTruc.tuongBao[{i}].denTruc", "Trục kết thúc phải nằm sau trục bắt đầu."); continue; }
                    cacDoan.Add((a, b, t, $"kienTruc.tuongBao[{i}]"));
                }
                // Lấp phần chưa khai báo bằng tường mặc định.
                var trong = TuongDinhVi.CacDoanDac(s1 - s0, cacDoan.Select(d => (d.A - s0, d.B - s0)));
                foreach (var (a, b) in trong) cacDoan.Add((a + s0, b + s0, macDinh, "mặc định"));

                // Cắt tại ranh giới khối văn phòng: đoạn kề văn phòng xây cao hết khối văn phòng, có mặt ở mọi tầng.
                var vp = KhoangVanPhongTrenMat(m);
                var moc = new List<double>();
                if (vp.HasValue) { var (v0, v1) = vp.Value; moc.Add(v0 <= 1 ? s0 : v0); moc.Add(v1 >= (m.TheoX ? L : B) - 1 ? s1 : v1); }
                int k = 0;
                foreach (var d in cacDoan.OrderBy(x => x.A))
                {
                    var diem = new List<double> { d.A };
                    diem.AddRange(moc.Where(x => x > d.A + 1 && x < d.B - 1));
                    diem.Add(d.B);
                    for (int i = 0; i + 1 < diem.Count; i++)
                    {
                        double a = diem[i], b = diem[i + 1];
                        bool keVp = moc.Count == 2 && a >= moc[0] - 1 && b <= moc[1] + 1;
                        var xay = d.K.PhanXay ?? new TuongXayKhaiBao { Cao = 0 };
                        double caoXay = xay.Cao;
                        if (keVp && d.Nguon == "mặc định") caoXay = Math.Max(caoXay, _ct.KhoiVanPhong!.TongChieuCao);
                        _kq.Tuong.Add(TaoTuongBao(m, a, b, xay, caoXay, d.K.PhanTren ?? new TamBaoCheKhaiBao { Loai = LoaiTamBaoChe.Khong, Day = 0 }, d.K.GiangTuong,
                            keVp ? _ct.KhoiVanPhong!.SoTang : 1, d.Nguon, $"TB-{m.Truc}-{++k}"));
                    }
                }
            }
        }

        private TuongDinhVi TaoTuongBao(Mat m, double a, double b, TuongXayKhaiBao xay, double caoXay, TamBaoCheKhaiBao tren, List<double>? giang, int tangDen, string nguon, string ma)
        {
            bool coXay = caoXay > 0;
            double day = coXay ? xay.Day : Math.Max(tren.Day, 0.45);
            var vl = coXay ? DoiVatLieu(xay.VatLieu) : tren.Loai == LoaiTamBaoChe.Ton1Lop ? VatLieuCat.Ton : VatLieuCat.Panel;
            double lech = -bc + day / 2; // từ trục vào tim, theo pháp tuyến trong
            var w = new TuongDinhVi
            {
                Ma = ma, Loai = LoaiTuong.BaoChe, Truc = m.Truc, PhapTuyenTrong = m.N, Day = day, VatLieu = vl, CaoXay = caoXay,
                PhanTren = coXay ? tren.Loai : LoaiTamBaoChe.Khong, DayPhanTren = coXay ? tren.Day : 0,
                TangTu = 1, TangDen = tangDen, Nguon = nguon, MaMauXay = xay.MaMau, MaMauTren = tren.MaMau, LoaiTam = tren.Loai, DayTam = tren.Day,
                Dau = m.DiemTruc(a) + m.N * lech, Cuoi = m.DiemTruc(b) + m.N * lech,
            };
            if (giang != null) w.GiangTuong = giang.OrderBy(x => x).ToList();
            else if (coXay)
            {
                for (double h = _q.KhoangCachGiangTuongToiDa; h < caoXay - 300; h += _q.KhoangCachGiangTuongToiDa) w.GiangTuong.Add(h);
                w.GiangTuong.Add(caoXay);
            }
            return w;
        }

        // ───────────────────────────── vách ngăn ─────────────────────────────

        private static VatLieuCat DoiVatLieu(VatLieuVach v) => v switch
        {
            VatLieuVach.GachDac => VatLieuCat.GachDac, VatLieuVach.GachRong => VatLieuCat.GachRong, VatLieuVach.Block => VatLieuCat.Block,
            VatLieuVach.Panel => VatLieuCat.Panel, _ => VatLieuCat.ThachCao,
        };

        private void DungVachNgan()
        {
            for (int i = 0; i < _kt.VachNgan.Count; i++)
            {
                var v = _kt.VachNgan[i];
                string p = $"kienTruc.vachNgan[{i}]";
                if (v.Day <= 0) { _tb.Loi(p + ".day", "Chiều dày vách phải lớn hơn 0."); continue; }
                if (v.Cao is <= 0) { _tb.Loi(p + ".cao", "Chiều cao vách phải lớn hơn 0."); continue; }
                Diem2 a, b; string truc = "";
                if (!string.IsNullOrEmpty(v.Truc))
                {
                    var t = _l.Tim(v.Truc!);
                    if (t == null) { _tb.Loi(p + ".truc", $"Không có trục '{v.Truc}'."); continue; }
                    var vuong = t.Phuong == PhuongTruc.Ngang ? _l.TrucDoc : _l.TrucNgang;
                    double Lay(string? ten, double macDinh, string o)
                    {
                        if (ten == null) return macDinh;
                        var x = vuong.FirstOrDefault(q => q.Ten == ten);
                        if (x == null) { _tb.Loi(p + "." + o, $"Không có trục '{ten}' vuông góc với trục {v.Truc}. Các trục: {string.Join(", ", vuong.Select(q => q.Ten))}."); return double.NaN; }
                        return x.ToaDo;
                    }
                    double s0 = Lay(v.TuTruc, vuong.Min(q => q.ToaDo), "tuTruc"), s1 = Lay(v.DenTruc, vuong.Max(q => q.ToaDo), "denTruc");
                    if (double.IsNaN(s0) || double.IsNaN(s1)) continue;
                    if (s1 <= s0) { _tb.Loi(p + ".denTruc", "Trục kết thúc phải nằm sau trục bắt đầu."); continue; }
                    a = t.Phuong == PhuongTruc.Ngang ? new Diem2(t.ToaDo, s0) : new Diem2(s0, t.ToaDo);
                    b = t.Phuong == PhuongTruc.Ngang ? new Diem2(t.ToaDo, s1) : new Diem2(s1, t.ToaDo);
                    truc = t.Ten;
                }
                else if (v.Dau != null && v.Cuoi != null)
                {
                    a = new Diem2(v.Dau.X, v.Dau.Y); b = new Diem2(v.Cuoi.X, v.Cuoi.Y);
                    if ((b - a).DoDai < 100) { _tb.Loi(p, "Vách quá ngắn (dưới 100 mm)."); continue; }
                }
                else { _tb.Loi(p, "Vách cần \"truc\" (kèm tuTruc/denTruc) hoặc toạ độ \"dau\" và \"cuoi\"."); continue; }
                _kq.Tuong.Add(new TuongDinhVi
                {
                    Ma = $"VN-{i + 1}", Loai = LoaiTuong.VachNgan, Truc = truc, Dau = a, Cuoi = b, PhapTuyenTrong = (b - a).DonVi.Xoay90,
                    Day = v.Day, VatLieu = DoiVatLieu(v.VatLieu), Kieu = v.Loai, CaoXay = CaoVach(v, (a + b) * 0.5), Nguon = p, TangTu = Math.Max(1, v.Tang), TangDen = Math.Max(1, v.Tang),
                });
            }
        }

        // ───────────────────────────── tiện ích cửa ─────────────────────────────

        /// <summary>Toạ độ thế giới dọc tường (X với tường chạy theo X, Y với tường chạy theo Y).</summary>
        private static double DocTuong(TuongDinhVi w, Diem2 p) => w.Ngang ? p.X : p.Y;

        /// <summary>Hình chiếu các cột gần tường lên phương dọc tường (đã cộng khoảng hở mép cột).</summary>
        private List<(double A, double B, CotDinhVi Cot)> CotChan(TuongDinhVi w)
        {
            var kq = new List<(double, double, CotDinhVi)>();
            double ho = _q.GioiHanCua.KhoangHoMepCot;
            foreach (var c in _cot)
            {
                double nua = w.Ngang ? c.KichThuocY / 2 : c.KichThuocX / 2;
                double kc = Math.Abs(w.KhoangCachPhapTuyen(new Diem2(c.X, c.Y)));
                if (kc - nua > w.Day / 2 + 1000) continue;
                double tam = w.Ngang ? c.X : c.Y, r = (w.Ngang ? c.KichThuocX : c.KichThuocY) / 2;
                kq.Add((tam - r - ho, tam + r + ho, c));
            }
            return kq;
        }

        /// <summary>Đoạn trống dài nhất trong [a, b] không vướng cột.</summary>
        private (double A, double B) KhoangTrong(TuongDinhVi w, double a, double b)
        {
            var chan = CotChan(w).Where(c => c.B > a && c.A < b).Select(c => (c.A - a, c.B - a));
            var trong = TuongDinhVi.CacDoanDac(b - a, chan);
            if (trong.Count == 0) return (a, a);
            var lon = trong.OrderByDescending(x => x.B - x.A).First();
            return (lon.A + a, lon.B + a);
        }

        private TuongDinhVi? TimTuong(Func<TuongDinhVi, bool> loc, Diem2 p, int tang) =>
            _kq.Tuong.Where(w => w.CoTang(tang) && loc(w)).Where(w => { double t = w.ThamSo(p); return t >= -1 && t <= w.ChieuDai + 1 && Math.Abs(w.KhoangCachPhapTuyen(p)) <= w.Day / 2 + bc + 300; })
                .OrderBy(w => Math.Abs(w.KhoangCachPhapTuyen(p))).FirstOrDefault();

        private CuaDinhVi TaoCua(LoaiCua loai, double rong, double cao, double? bau, TuongDinhVi w, double sTheGioi, int tang, string nguon, bool tuDong,
            HuongMoCua huongMo = HuongMoCua.VaoTrong, BanLeCua banLe = BanLeCua.Trai, string? vatLieu = null, Diem2? phapTuyen = null, SoCanhCua? canh = null, ChatLieuCua? chatLieu = null)
        {
            var p = w.Ngang ? new Diem2(sTheGioi, w.Dau.Y) : new Diem2(w.Dau.X, sTheGioi);
            double t = w.ThamSo(p);
            int? soCanh = CuaDinhVi.LaMoQuay(loai) ? _kt.MauCua.CuaDi.SoCanhBlock : null;
            if (soCanh != null || !CuaDinhVi.LaMoQuay(loai)) canh = null; // cửa vẽ theo block thì số cánh theo block
            if (canh == null && loai == LoaiCua.CuaDi2Canh && !(soCanh is int sc0 ? sc0 >= 2 : CuaDinhVi.LaHaiCanh(loai, rong))) { loai = LoaiCua.CuaDi1Canh; vatLieu = vatLieu?.Replace("2 cánh", "1 cánh"); }
            var c = new CuaDinhVi
            {
                Loai = loai, Rong = rong, Cao = cao, CaoDoBau = bau ?? _q.CaoDoBau(loai), VatLieu = vatLieu ?? _q.VatLieuCua(loai),
                Tuong = w, T = t, Tam = w.DiemTai(t), Huong = w.Huong, PhapTuyenTrong = phapTuyen ?? w.PhapTuyenTrong, Day = w.Day,
                HuongMo = huongMo, BanLe = banLe, Tang = tang, Nguon = nguon, TuDong = tuDong, SoCanhBlock = soCanh,
            };
            c.ViTri = MoTaViTri(c);
            if (canh is { } n) c.DatSoCanh(n);
            if (chatLieu != null && c.MoQuay) c.ChatLieu = chatLieu;
            if (vatLieu == null || canh != null || c.ChatLieu != null) c.GhiLaiVatLieu();
            if (canh != null) NhacBeRong(c, nguon);
            _kq.Cua.Add(c);
            return c;
        }

        private string MoTaViTri(CuaDinhVi c)
        {
            var w = c.Tuong;
            if (w == null) return $"toạ độ {c.Tam}";
            var ds = w.Ngang ? _l.TrucNgang : _l.TrucDoc;
            double s = DocTuong(w, c.Tam);
            var truoc = ds.Where(t => t.ToaDo <= s + 0.5).OrderBy(t => t.ToaDo).LastOrDefault();
            var sau = ds.Where(t => t.ToaDo > s + 0.5).OrderBy(t => t.ToaDo).FirstOrDefault();
            string tang = c.Tang > 1 ? $"tầng {c.Tang}, " : "";
            string tuong = string.IsNullOrEmpty(w.Truc) ? $"vách {w.Ma}" : $"trục {w.Truc}";
            string o = truoc != null && sau != null ? $"ô {truoc.Ten}–{sau.Ten}" : truoc != null ? $"sau trục {truoc.Ten}" : sau != null ? $"trước trục {sau.Ten}" : "";
            string kc = truoc != null ? $", tim cách trục {truoc.Ten} {Math.Round(s - truoc.ToaDo):0} mm" : "";
            return $"{tang}{tuong}, {o}{kc}";
        }

        private static double Lam50(double v) => Math.Round(v / 50) * 50;
        private static double LamXuong100(double v) => Math.Floor(v / 100 + 1e-9) * 100;
    }
}
