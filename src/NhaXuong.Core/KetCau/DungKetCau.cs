using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Dựng mô hình kết cấu từ lưới trục, cột định vị và mái của mô hình kiến trúc (cùng nguồn nên cao độ, trục, nhịp luôn khớp).
    /// Tiết diện là SƠ BỘ (người dùng nhập trong <c>ketCau</c> / <c>cauKien</c> hoặc theo kinh nghiệm trong <c>ket_cau.json</c>).</summary>
    public sealed partial class DungKetCau
    {
        private readonly CongTrinh _ct;
        private readonly LuoiTruc _l;
        private readonly List<CotDinhVi> _cot;
        private readonly List<KheNhietDinhVi> _khe;
        private readonly MoHinhKienTruc _kt;
        private readonly QuyTacKienTruc _qkt;
        private readonly QuyTacKetCau _q;
        private readonly DanhSachThongBao _tb;
        private readonly KetCauKhaiBao _kb;
        private readonly MoHinhKetCau _m = new();

        private DungKetCau(CongTrinh ct, LuoiTruc l, List<CotDinhVi> cot, List<KheNhietDinhVi> khe, MoHinhKienTruc kt, QuyTacKienTruc qkt, QuyTacKetCau q, DanhSachThongBao tb)
        {
            _ct = ct; _l = l; _cot = cot; _khe = khe; _kt = kt; _qkt = qkt; _q = q; _tb = tb; _kb = ct.KetCau ?? new KetCauKhaiBao();
        }

        public static MoHinhKetCau Dung(CongTrinh ct, LuoiTruc l, List<CotDinhVi> cot, List<KheNhietDinhVi> khe, MoHinhKienTruc kt, QuyTacKienTruc qkt, QuyTacKetCau q, DanhSachThongBao tb)
        {
            var d = new DungKetCau(ct, l, cot, khe, kt, qkt, q, tb);
            d.TietDien();
            d.Khung();
            d.CotVaDamCauTruc();
            d.XaGo();
            d.Giang();
            d.NocGio();
            d.ChanMai();
            d.VanPhong();
            d.NhieuTang();
            d.Mong();
            d.CotThep();
            d.ThongKe();
            d.KiemTra();
            return d._m;
        }

        private void NocGio()
        {
            foreach (var c in Mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio))
                _m.NocGio.Add(NocGioKc.Dung(c, Mai, _m, _q.ChanCot.MacBuLongLienKet));
        }

        private void ChanMai()
        {
            if (Mai.ChanMai is { } c) _m.ChanMai = ChanMaiKc.Dung(c, _l, _cot, Mai, _m, BaoChe, _q.ChanCot.MacBuLongLienKet);
        }

        private MoHinhMai Mai => _kt.Mai;
        private bool Thep => _ct.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe;
        private List<Truc> TrucDoc => _l.TrucDocChinh.ToList();
        private List<Truc> TrucNgang => _l.TrucNgangChinh.ToList();
        private double BaoChe => _ct.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0;
        internal static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        internal static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
        private static double Tron(double v, double buoc) => Math.Ceiling(v / buoc - 1e-9) * buoc;

        // ───────────────────────────── tiết diện ─────────────────────────────

        private TietDienKc ThepI(double h, double b, TietDienIKhaiBao? kb, string nguon)
        {
            if (kb != null && kb.H > 0) { h = kb.H; if (kb.B > 0) b = kb.B; }
            var t = TietDienKc.ChuI(h, b, kb?.Tw ?? _q.Thep.Tw(h), kb?.Tf ?? _q.Thep.Tf(b));
            t.E = _q.Thep.ETHep;
            t.NguonGoc = kb != null && kb.H > 0 ? "người dùng nhập" : nguon;
            return t;
        }

        /// <summary>Cột thép hình H: cỡ khai báo phải có trong bảng, không thì lấy cỡ gần nhất và báo.</summary>
        private TietDienKc CotH((double B, double H) c, TietDienIKhaiBao? kb, string duongDan, string nguon)
        {
            var t = ThepHinhH.GanNhat(c.H, c.B);
            t.E = _q.Thep.ETHep;
            bool co = kb is { H: > 0 }, khop = co && Math.Abs(kb!.H - t.H) < 0.5 && (kb.B <= 0 || Math.Abs(kb.B - t.B) < 0.5)
                && Math.Abs((kb.Tw ?? t.Tw) - t.Tw) < 0.05 && Math.Abs((kb.Tf ?? t.Tf) - t.Tf) < 0.05;
            if (co && !khop) _tb.CanhBao(duongDan, $"Tiết diện {So(kb!.H)}x{So(kb.B)} không có trong bảng thép hình H, dùng {t.Ten}. Chạy lại thiết kế để chọn đúng cỡ.");
            t.NguonGoc = khop ? "người dùng nhập, thép hình H cán nóng" : nguon + ", thép hình H cán nóng";
            return t;
        }

        private TietDienKc Btct(double b, double h, string nguon)
        {
            var t = TietDienKc.ChuNhat(b, h, _q.Thep.EBetong);
            t.NguonGoc = nguon;
            return t;
        }

        /// <summary>Đọc tên tiết diện thanh giằng: "Φ20", "D20" (thép tròn), "L75x6", "2L75x6", "D114x4" (ống).</summary>
        public static TietDienKc DocTenTietDien(string ten)
        {
            string s = ten.Trim().Replace(",", ".");
            double N(string x) => double.Parse(x, CultureInfo.InvariantCulture);
            try
            {
                if (s.StartsWith("Φ") || s.StartsWith("Ø") || s.StartsWith("phi", StringComparison.OrdinalIgnoreCase))
                    return TietDienKc.Tron(N(new string(s.SkipWhile(c => !char.IsDigit(c)).ToArray())));
                int l = s.IndexOf('L');
                if (l >= 0)
                {
                    int so = l == 0 ? 1 : int.Parse(s.Substring(0, l));
                    var p = s.Substring(l + 1).Split('x', 'X');
                    return TietDienKc.ThepGoc(N(p[0]), N(p[1]), so);
                }
                if (s.StartsWith("D") || s.StartsWith("Ống", StringComparison.OrdinalIgnoreCase))
                {
                    var p = new string(s.SkipWhile(c => !char.IsDigit(c)).ToArray()).Split('x', 'X');
                    return p.Length == 1 ? TietDienKc.Tron(N(p[0])) : TietDienKc.Ong(N(p[0]), N(p[1]));
                }
            }
            catch (FormatException) { }
            catch (IndexOutOfRangeException) { }
            throw new ArgumentException($"Không đọc được tên tiết diện '{ten}'. Dạng hợp lệ: Φ20, L75x6, 2L75x6, D114x4.");
        }

        private TietDienKc TenTd(string? nguoiDung, string macDinh, string duongDan)
        {
            if (!string.IsNullOrWhiteSpace(nguoiDung))
            {
                try { var t = DocTenTietDien(nguoiDung!); t.NguonGoc = "người dùng nhập"; return t; }
                catch (ArgumentException ex) { _tb.CanhBao(duongDan, ex.Message + $" Dùng mặc định {macDinh}."); }
            }
            var m = DocTenTietDien(macDinh); m.NguonGoc = "sơ bộ (cấu hình)"; return m;
        }

        private void TietDien()
        {
            var kc = Mai.KetCau;
            _m.VatLieuKhung = Thep ? VatLieuKc.Thep : VatLieuKc.Btct;
            string nCot = "sơ bộ theo kinh nghiệm";
            (double B, double H) C(LoaiCot l) => kc.Cot.TryGetValue(l, out var v) ? v : (250, 500);
            if (Thep)
            {
                _m.CotBien = ThepI(C(LoaiCot.Bien).H, C(LoaiCot.Bien).B, _kb.CotBien, nCot);
                _m.CotGiua = ThepI(C(LoaiCot.Giua).H, C(LoaiCot.Giua).B, _kb.CotGiua, nCot);
                var hoi = C(LoaiCot.Hoi);
                _m.CotHoi = _kb.CotHoi != null ? ThepI(hoi.H, hoi.B, _kb.CotHoi, nCot) : TietDienKc.ChuI(hoi.H, hoi.B, _q.Thep.CotHoiTw, _q.Thep.CotHoiTf);
                if (_kb.CotHoi == null) { _m.CotHoi.E = _q.Thep.ETHep; _m.CotHoi.NguonGoc = nCot; }
                if (ThepHinhH.Dung(_ct.KhoiNha))
                {
                    _m.CotBien = CotH(C(LoaiCot.Bien), _kb.CotBien, "ketCau.cotBien", nCot);
                    _m.CotGiua = CotH(C(LoaiCot.Giua), _kb.CotGiua, "ketCau.cotGiua", nCot);
                    _m.CotHoi = CotH(C(LoaiCot.Hoi), _kb.CotHoi, "ketCau.cotHoi", nCot);
                }
                if (CotVat.Chon(_ct.KhoiNha))
                {
                    if (CotVat.LyDoKhongDung(_ct) is { } lyDo) _tb.CanhBao("khoiNha.kieuCotThep", $"Không làm cột vát được: {lyDo}. Dùng cột chữ I không đổi tiết diện.");
                    else if (CotVat.HChan(_m.CotBien.H, _kb.CotBienHChan) is var hc && hc < _m.CotBien.H - 0.5)
                        _m.CotBienChan = TietDienKc.ChuI(hc, _m.CotBien.B, _m.CotBien.Tw, _m.CotBien.Tf);
                }
                // kèo: h, b đã thống nhất với kiến trúc qua Mai.KetCau; tw, tf lấy từ ketCau.keo nếu người dùng (hoặc mốc 7) nhập
                _m.Keo = TietDienKc.ChuI(kc.KeoH, kc.KeoB, _kb.Keo?.Tw ?? _q.Thep.Tw(kc.KeoH), _kb.Keo?.Tf ?? _q.Thep.Tf(kc.KeoB));
                _m.Keo.E = _q.Thep.ETHep;
                _m.Keo.NguonGoc = kc.NguonKeo;
                _m.Nach = kc.NachH > kc.KeoH ? TietDienKc.ChuI(kc.NachH, kc.KeoB, _kb.Nach?.Tw ?? _m.Keo.Tw, _kb.Nach?.Tf ?? _m.Keo.Tf) : _m.Keo;
                _m.Nach.E = _q.Thep.ETHep;
                if (_m.Nach != _m.Keo) _m.Nach.NguonGoc = _kb.Nach != null ? "người dùng nhập" : $"sơ bộ h nách = {So(_qkt.TietDienSoBo.NachTyLe)}h kèo";
                _m.NachDai = kc.NachDai;
            }
            else
            {
                _m.CotBien = Btct(C(LoaiCot.Bien).B, C(LoaiCot.Bien).H, nCot);
                _m.CotGiua = Btct(C(LoaiCot.Giua).B, C(LoaiCot.Giua).H, nCot);
                _m.CotHoi = Btct(C(LoaiCot.Hoi).B, C(LoaiCot.Hoi).H, nCot);
                _m.Keo = Btct(kc.KeoB, kc.KeoH, kc.NguonKeo);
                _m.Nach = _m.Keo;
            }
            var vp = C(LoaiCot.VanPhong);
            _m.CotVanPhong = Btct(_kb.VanPhong?.CotB ?? vp.B, _kb.VanPhong?.CotH ?? vp.H, _kb.VanPhong?.CotB != null ? "người dùng nhập" : nCot);
            _m.DaThietKe = _kb.DaThietKe;
            if (_m.TietDienDaTinh)
            {
                string nt = Thep ? "tính toán TCVN 5575 (ketCau, đã chọn)" : "tính toán TCVN 5574 (ketCau, đã chọn)";
                foreach (var td in new[] { _m.CotBien, _m.CotGiua, _m.CotHoi, _m.Keo, _m.Nach }.Distinct()) td.NguonGoc = nt;
            }
            if (_m.CotBienChan != null) { _m.CotBienChan.E = _m.CotBien.E; _m.CotBienChan.NguonGoc = _m.CotBien.NguonGoc; }
            if (_kb.DaThietKe?.Btct == true && _kb.VanPhong?.CotB != null) _m.CotVanPhong.NguonGoc = "tính toán TCVN 5574 (ketCau.vanPhong)";
            _m.NguonTietDien = $"Cột: {_m.CotBien.NguonGoc}; kèo: {_m.Keo.NguonGoc}.";

            // Liên kết chân cột và kèo – cột
            bool coCauTruc = _ct.CauTruc.Count > 0;
            switch (_kb.ChanCot)
            {
                case LienKetChanCot.Ngam: _m.ChanCot = LienKetGoi.Ngam; _m.CanCuChanCot = "người dùng chọn ngàm"; break;
                case LienKetChanCot.Khop: _m.ChanCot = LienKetGoi.Khop; _m.CanCuChanCot = "người dùng chọn khớp"; break;
                default:
                    if (!Thep) { _m.ChanCot = LienKetGoi.Ngam; _m.CanCuChanCot = "khung BTCT: cột ngàm vào móng"; }
                    else if (_ct.KhoiNha.LaNhieuTang) { _m.ChanCot = LienKetGoi.Ngam; _m.CanCuChanCot = "khung thép nhiều tầng: chân cột ngàm, dầm sàn liên kết cứng với cột (khung chịu tải ngang)"; }
                    else if (coCauTruc) { _m.ChanCot = LienKetGoi.Ngam; _m.CanCuChanCot = "khung thép có cầu trục: chân cột ngàm để hạn chế chuyển vị ngang tại ray"; }
                    else { _m.ChanCot = LienKetGoi.Khop; _m.CanCuChanCot = "khung thép không cầu trục: chân cột khớp, kèo liên kết cứng với cột"; }
                    break;
            }
            _m.KeoKhopVoiCot = !Thep && _ct.KhoiNha.PhuongPhapThiCong == PhuongPhapThiCong.LapGhep;
            _m.ZMatMong = _kb.CaoDoMatMong ?? (Thep ? _q.Mong.CaoDoMatMongThep : _q.Mong.CaoDoMatMongBtct);
            var loaiCoc = _kb.LoaiCoc;
            double canhCoc = _kb.Coc?.Canh ?? _kb.CanhCoc ?? _q.Mong.CocCanh;
            if (loaiCoc == LoaiCoc.LyTam && !CocLyTam.CoTrongBang(canhCoc))
            {
                double chon = CocLyTam.Chon(canhCoc).D;
                _tb.CanhBao(_kb.Coc != null ? "ketCau.coc.canh" : "ketCau.canhCoc", $"Không có cọc ly tâm đường kính {canhCoc:0}; dùng D{chon:0} (các cỡ: {string.Join(", ", CocLyTam.CacCo.Select(c => $"D{c.D:0}"))}).");
                canhCoc = chon;
            }
            double sauMacDinh = _kb.TuChon?.ChieuSauMong ?? _q.Mong.ChieuSauChonMongMacDinh;
            var nen = _m.Nen = NenDat.Tinh(_kb.DiaChat, sauMacDinh, canhCoc, _kb.LoaiMong, loaiCoc);
            if (nen == null && _kb.DiaChat?.Lop is { Count: > 0 })
                foreach (var l in NenDat.KiemTra(_kb.DiaChat)) _tb.CanhBao("ketCau.diaChat.lop", $"Số liệu địa chất chưa dùng được: {l}");
            foreach (var c in nen?.CanhBao ?? new List<string>()) _tb.CanhBao("ketCau.diaChat.lop", c);
            if (nen?.NenDungCoc == true) _tb.ThongTin("ketCau.diaChat.lop", $"Nền: {nen.LyDo}{(_kb.LoaiMong == LoaiMong.TuDong ? "; tự chọn móng cọc" : "")}.");
            _m.ZDayMong = -(_kb.DiaChat?.ChieuSauChonMong ?? nen?.SauDayMong * 1000 ?? sauMacDinh);
            _m.CocDung = _kb.Coc is { } tay ? new CocKhaiBao { Loai = loaiCoc, Canh = canhCoc, ChieuDai = tay.ChieuDai, SucChiuTai = tay.SucChiuTai, CanCu = tay.CanCu }
                : nen?.Coc?.KhaiBao(nen.Nguon) ?? new CocKhaiBao { Loai = loaiCoc, Canh = canhCoc, ChieuDai = _q.Mong.CocDai, SucChiuTai = loaiCoc == LoaiCoc.LyTam ? _q.Mong.CocTronSucChiuTai : _q.Mong.CocSucChiuTai, CanCu = "giả định theo cấu hình — CẦN số liệu khảo sát địa chất" };
            if (_kb.DiaChat?.SucChiuTai is double r && r > 0) { _m.SucChiuTai = r; _m.NhapSucChiuTai = true; _m.CanCuSucChiuTai = "người dùng nhập (ketCau.diaChat.sucChiuTai)"; }
            else if (nen?.R is double rn) { _m.SucChiuTai = rn; _m.CanCuSucChiuTai = $"{nen.CanCuR}; {nen.Nguon}"; }
            else
            {
                _m.SucChiuTai = _q.Mong.SucChiuTaiMacDinh;
                _m.CanCuSucChiuTai = "giả định theo cấu hình — CẦN số liệu khảo sát địa chất";
                // Chưa khai báo phần kết cấu: chỉ thông tin (hồ sơ đang ở bước kiến trúc); đã khai báo mà thiếu R: cảnh báo.
                if (nen?.NenDungCoc == true) { }
                else if (_ct.KetCau == null) _tb.ThongTin("ketCau.diaChat.sucChiuTai", $"Chưa khai báo kết cấu; móng tính với R = {So(_m.SucChiuTai)} kPa (cấu hình). Nhập ketCau.diaChat theo báo cáo khảo sát địa chất.");
                else _tb.CanhBao("ketCau.diaChat.sucChiuTai", $"Chưa nhập sức chịu tải nền R; móng tính với R = {So(_m.SucChiuTai)} kPa (cấu hình). Nhập theo báo cáo khảo sát địa chất.");
            }

            // Dầm cầu trục, ray
            if (coCauTruc)
            {
                var c0 = _ct.CauTruc.OrderByDescending(c => c.SucNang).First();
                double h = c0.DamCauTruc?.ChieuCao ?? 500, b = c0.DamCauTruc?.BeRongCanh ?? 250;
                _m.DamCauTruc = ThepI(h, b, _kb.DamCauTruc, "theo thông số cầu trục đã nhập (cauTruc.damCauTruc)");
                _m.DamCauTruc.NguonGoc = _kb.DamCauTruc != null ? "người dùng nhập" : "cauTruc.damCauTruc";
                _m.Ray = _q.TraRay(c0.SucNang);
            }

            // Xà gồ
            var xm = _kb.XaGoMai;
            double hx = xm?.H ?? Mai.KetCau.XaGoCao;
            _m.XaGoMai = TietDienKc.ThepHinhMong((xm?.Loai ?? _q.XaGo.MaiLoai) == LoaiXaGo.Z ? DangTietDien.Z : DangTietDien.C, hx, xm?.B ?? _q.XaGo.MaiB, xm?.C ?? _q.XaGo.MaiC, xm?.T ?? _q.XaGo.MaiT);
            var xt = _kb.XaGoTuong;
            _m.XaGoTuong = TietDienKc.ThepHinhMong(xt?.Loai == LoaiXaGo.Z ? DangTietDien.Z : DangTietDien.C, xt?.H ?? _q.XaGo.TuongH, xt?.B ?? _q.XaGo.TuongB, xt?.C ?? _q.XaGo.TuongC, xt?.T ?? _q.XaGo.TuongT);
            _m.ThanhChongXaGo = TietDienKc.Tron(_q.XaGo.DuongKinhThanhChong);
            _m.GiangMai = TenTd(_kb.GiangMai, _q.Giang.GiangMai, "ketCau.giangMai");
            // Xưởng nhiều tầng: giằng cột nhận cả lực sàn tầng → mặc định thép góc kép (thép tròn không đủ)
            _m.GiangCot = TenTd(_kb.GiangCot, _ct.KhoiNha.LaNhieuTang ? QuyTacNhieuTang.GiangCot : coCauTruc ? _q.Giang.GiangCotTrenCauTruc : _q.Giang.GiangCot, "ketCau.giangCot");
            if (coCauTruc) _m.GiangCotDuoi = TenTd(null, _q.Giang.GiangCotDuoiCauTruc, "");
            _m.ThanhChong = TenTd(_kb.ThanhChong, _q.Giang.ThanhChong, "ketCau.thanhChong");
            _m.ThanhChongCot = TenTd(_kb.ThanhChongCot, _kb.ThanhChong ?? _q.Giang.ThanhChong, "ketCau.thanhChongCot");
            _m.GiangMongTd = Btct(_q.Mong.GiangMongB, _q.Mong.GiangMongH, "cấu hình mong.giangMong");
        }

        // ───────────────────────────── khung ngang ─────────────────────────────

        /// <summary>Cao độ đường tim kèo tại y.</summary>
        private double ZTimKeo(double y) => Mai.Zt(y) - _m.Keo.H / 2 / Mai.CosAlpha;

        private TietDienKc TdCot(LoaiCot l) => l switch { LoaiCot.Bien => _m.CotBien, LoaiCot.Giua => _m.CotGiua, LoaiCot.Hoi => _m.CotHoi, _ => _m.CotVanPhong };

        /// <summary>Cao độ vai cột của cầu trục.</summary>
        public static double ZVai(CauTruc c, QuyTacKienTruc qkt) => c.CaoDoDinhRay - qkt.CauTruc.ChieuCaoRay - (c.DamCauTruc?.ChieuCao ?? 500);

        private void Khung()
        {
            var doc = TrucDoc;
            var ngang = TrucNgang;
            var khungCot = BoTriCot.NhomKhung(_cot);
            var demTruc = khungCot.GroupBy(g => g.First().TrucNgang).ToDictionary(g => g.Key, g => g.Count());
            var thuTu = new Dictionary<string, int>();
            foreach (var g in khungCot)
            {
                var ds = g.OrderBy(c => c.Y).ToList();
                string truc = ds[0].TrucNgang;
                thuTu[truc] = thuTu.TryGetValue(truc, out var n) ? n + 1 : 0;
                var k = new KhungNgangKc
                {
                    Truc = truc, X = g.Key, VatLieu = _m.VatLieuKhung,
                    Ten = demTruc[truc] > 1 ? $"K-{truc}{(char)('a' + thuTu[truc])}" : $"K-{truc}",
                    DauHoi = truc == ngang[0].Ten || truc == ngang[ngang.Count - 1].Ten,
                };
                int so = 0;
                NutKhung Nut(double y, double z, LienKetGoi? goi = null, string moTa = "")
                {
                    var n0 = k.Nut.FirstOrDefault(p => Math.Abs(p.Y - y) < 1 && Math.Abs(p.Z - z) < 1);
                    if (n0 != null) return n0;
                    var nn = new NutKhung { So = ++so, Y = Math.Round(y, 1), Z = Math.Round(z, 1), Goi = goi, MoTa = moTa };
                    k.Nut.Add(nn); return nn;
                }
                // Cột: chân → vai → đỉnh
                var dinhCot = new List<(CotDinhVi C, NutKhung Dinh)>();
                foreach (var c in ds)
                {
                    var td = TdCot(c.Loai);
                    var ck = CotKetCau(c);
                    var chan = Nut(ck.YChan, _m.ZMatMong, _m.ChanCot, $"chân cột {c.TrucDoc}");
                    var moc = new List<NutKhung> { chan };
                    for (int n2 = 0; n2 < _ct.CauTruc.Count; n2++)
                    {
                        var ctr = _ct.CauTruc[n2];
                        if (ctr.Nhip < 1 || ctr.Nhip >= doc.Count) continue;
                        // Khung ngoài đường chạy cầu trục (ray dừng trước văn phòng): không có vai cột.
                        if (!DoanChayCauTruc.Tinh(ctr, _l, _qkt.CauTruc).Chua(g.Key, 600)) continue;
                        int jc = doc.FindIndex(t => t.Ten == c.TrucDoc);
                        double? yRay = jc == ctr.Nhip - 1 ? doc[jc].ToaDo + ctr.TimRayDenTruc : jc == ctr.Nhip ? doc[jc].ToaDo - ctr.TimRayDenTruc : null;
                        if (yRay is not double yr) continue;
                        double zv = ZVai(ctr, _qkt);
                        var nv = Nut(c.Y, zv, null, $"vai cột {c.TrucDoc}");
                        // Công xôn vai đủ dài để dầm cầu trục (tim ray) nằm trọn trên vai: ≥ mép cột → tim ray + 200.
                        moc.Add(nv);
                        k.Vai.Add(new VaiCotKc { Nut = nv.So, TrucDoc = c.TrucDoc, YCot = c.Y, YRay = yr, ZVai = zv, ChieuCao = ctr.VaiCot?.ChieuCao ?? 400, ConSon = Math.Max(ctr.VaiCot?.ChieuDaiConson ?? 500, Math.Ceiling((Math.Abs(yr - c.Y) - td.H / 2 + 200) / 50) * 50), CauTruc = n2 });
                    }
                    var dinh = Nut(c.Y, ZTimKeo(c.Y), null, $"đỉnh cột {c.TrucDoc}");
                    moc.Add(dinh);
                    if (ck.TietDienChan != null) moc.Add(Nut(c.Y, ck.ZHetVat, null, $"hết đoạn vát cột {c.TrucDoc}"));
                    if (ck.ChiVatTangTren) moc.Add(Nut(c.Y, ck.ZBatDauVat, null, $"giật cấp cột {c.TrucDoc}"));
                    moc = moc.GroupBy(p => p.So).Select(x => x.First()).OrderBy(p => p.Z).ToList();
                    for (int i = 0; i + 1 < moc.Count; i++)
                        k.Thanh.Add(new ThanhKhung
                        {
                            Ma = moc.Count > 2 ? $"C-{c.TrucDoc}-{i + 1}" : $"C-{c.TrucDoc}", Loai = LoaiThanhKhung.Cot, NutDau = moc[i].So, NutCuoi = moc[i + 1].So,
                            TietDienDau = ck.TdTai(moc[i].Z), TietDienCuoi = moc[i + 1].Z < ck.ZBatDauVat + 1 ? ck.TietDien : ck.TdTai(moc[i + 1].Z), ViTri = c.TrucDoc,
                        });
                    dinhCot.Add((c, dinh));
                }
                // Cột hồi trong mặt phẳng khung (khung thép đầu hồi): chân khớp, đỉnh khớp với kèo.
                var hoi = k.DauHoi && Thep ? _cot.Where(c => c.Loai == LoaiCot.Hoi && Math.Abs(c.X - g.Key) < 600).OrderBy(c => c.Y).ToList() : new List<CotDinhVi>();
                // Kèo: các điểm chia giữa hai đỉnh cột liền nhau
                for (int i = 0; i + 1 < dinhCot.Count; i++)
                {
                    var (ca, na) = dinhCot[i]; var (cb, nb) = dinhCot[i + 1];
                    double ya = ca.Y, yb = cb.Y;
                    double ha = TdCot(ca.Loai).H / 2, hb = TdCot(cb.Loai).H / 2;
                    var diem = new SortedSet<double>();
                    bool coNach = Thep && _m.NachDai > 0 && _m.Nach.H > _m.Keo.H + 0.5;
                    double yna = ya + ha + _m.NachDai, ynb = yb - hb - _m.NachDai;
                    if (coNach && ynb - yna > 100) { diem.Add(yna); diem.Add(ynb); }
                    foreach (var y in Mai.Noc.Where(y => y > ya + 1 && y < yb - 1)) diem.Add(y);
                    foreach (var h in hoi.Where(h => h.Y > ya + 1 && h.Y < yb - 1)) diem.Add(h.Y);
                    var nuts = new List<NutKhung> { na };
                    foreach (var y in diem) nuts.Add(Nut(y, ZTimKeo(y), null, Mai.Noc.Any(n => Math.Abs(n - y) < 1) ? "đỉnh nóc" : hoi.Any(h => Math.Abs(h.Y - y) < 1) ? "đầu cột hồi" : "cuối nách khung"));
                    nuts.Add(nb);
                    string ma = $"K-{ca.TrucDoc}-{cb.TrucDoc}";
                    for (int j = 0; j + 1 < nuts.Count; j++)
                    {
                        var t = new ThanhKhung { Ma = $"{ma}-{j + 1}", Loai = LoaiThanhKhung.Keo, NutDau = nuts[j].So, NutCuoi = nuts[j + 1].So, TietDienDau = _m.Keo, TietDienCuoi = _m.Keo, ViTri = $"{ca.TrucDoc}-{cb.TrucDoc}" };
                        if (coNach && j == 0) t.TietDienDau = _m.Nach;
                        if (coNach && j == nuts.Count - 2) t.TietDienCuoi = _m.Nach;
                        if (_m.KeoKhopVoiCot) { t.KhopDau = j == 0; t.KhopCuoi = j == nuts.Count - 2; }
                        k.Thanh.Add(t);
                    }
                    // Mối nối kèo: đỉnh nóc + chia đều mỗi nửa nhịp theo chiều dài vận chuyển
                    var moc2 = new List<double> { ya + ha };
                    moc2.AddRange(Mai.Noc.Where(y => y > ya + 1 && y < yb - 1));
                    moc2.Add(yb - hb);
                    for (int j = 0; j + 1 < moc2.Count; j++)
                    {
                        double a = moc2[j], b = moc2[j + 1];
                        int nd = (int)Math.Ceiling((b - a) / Mai.CosAlpha / _q.MoiNoi.DoanKeoToiDa - 1e-9);
                        for (int s = 1; s < nd; s++) k.MoiNoi.Add(Math.Round(a + (b - a) * s / nd));
                        if (j + 1 < moc2.Count - 1) k.MoiNoi.Add(b);
                    }
                    // Kèo lắp ghép BTCT: dầm mái một đoạn, không mối nối
                    if (!Thep) k.MoiNoi.Clear();
                }
                foreach (var h in hoi)
                {
                    var chan = Nut(h.Y, _m.ZMatMong, LienKetGoi.Khop, "chân cột hồi");
                    var dinh = k.Nut.First(n => Math.Abs(n.Y - h.Y) < 1 && n.Z > 0);
                    k.Thanh.Add(new ThanhKhung { Ma = $"CH-{So(h.Y / 1000, "0.#")}", Loai = LoaiThanhKhung.CotHoi, NutDau = chan.So, NutCuoi = dinh.So, TietDienDau = _m.CotHoi, TietDienCuoi = _m.CotHoi, KhopDau = false, KhopCuoi = true, ViTri = $"Y = {h.Y:0}" });
                }
                _m.KhungNgang.Add(k);
            }
        }

        // ───────────────────────────── cột, dầm cầu trục ─────────────────────────────

        private double ZDinhCot(CotDinhVi c)
        {
            if (c.Loai is LoaiCot.Bien or LoaiCot.Giua) return Mai.Zt(c.Y);
            if (c.Loai == LoaiCot.Hoi) return Mai.Zt(c.Y) - _m.Keo.H / Mai.CosAlpha;
            var vp = _ct.KhoiVanPhong!;
            return vp.CotNenTang1 + vp.TongChieuCao;
        }

        private readonly Dictionary<CotDinhVi, CotKc> _cotKc = new();

        /// <summary>Cột kết cấu tại vị trí định vị (một đối tượng cho cả khung ngang, móng, bản vẽ).</summary>
        private CotKc CotKetCau(CotDinhVi c)
        {
            if (_cotKc.TryGetValue(c, out var k)) return k;
            k = _cotKc[c] = new CotKc
            {
                Ma = BoTriCot.MaCot(c.Loai), Cot = c, TietDien = TdCot(c.Loai), ZChan = _m.ZMatMong, ZDinh = ZDinhCot(c),
                Chan = c.Loai == LoaiCot.Hoi ? LienKetGoi.Khop : c.Loai == LoaiCot.VanPhong ? LienKetGoi.Ngam : _m.ChanCot,
            };
            if (c.Loai != LoaiCot.Bien || _m.CotBienChan == null) return k;
            // Mặt trong là phía giữa nhà; đoạn vát dừng dưới bản bích đầu kèo.
            int trong = c.Y < _l.ChieuRong / 2 ? 1 : -1;
            double yMat = c.Y + trong * k.TietDien.H / 2;
            double zHet = Math.Floor((Mai.Zt(yMat) - _m.Nach.H / Mai.CosAlpha - 150) / 10) * 10;
            // Nhà nhiều tầng: các tầng dưới giữ cột không đổi tiết diện, vát từ mặt sàn trên cùng.
            double zBat = _ct.KhoiNha.LaNhieuTang && _kt.NhieuTang?.San.Count > 0 ? _kt.NhieuTang.San.Max(s => s.Z) : k.ZChan;
            if (zHet - zBat < 1000) return k;
            k.TietDienChan = _m.CotBienChan; k.ZHetVat = zHet; k.ZBatDauVat = zBat;
            k.LechVat = -trong * (k.TietDien.H - _m.CotBienChan.H) / 2;
            return k;
        }

        private void CotVaDamCauTruc()
        {
            foreach (var c in _cot) _m.Cot.Add(CotKetCau(c));
            if (_m.CotBienChan != null && _m.Cot.All(c => c.TietDienChan == null))
            {
                _tb.CanhBao("khoiNha.kieuCotThep", "Không làm cột vát được: đoạn cột dưới nách kèo ngắn hơn 1 m. Dùng cột chữ I không đổi tiết diện.");
                _m.CotBienChan = null;
            }
            if (_m.DamCauTruc == null) return;
            var xs = _m.KhungNgang.Select(k => k.X).OrderBy(x => x).ToList();
            var doc = TrucDoc;
            int so = 0;
            var cc = _qkt.CauTruc.ChanCuoiRay;
            _m.ChanCuoiRay = TietDienKc.ChuI(cc.H, cc.B, cc.Tw, cc.Tf);
            int soChan = 0;
            for (int n = 0; n < _ct.CauTruc.Count; n++)
            {
                var ctr = _ct.CauTruc[n];
                if (ctr.Nhip < 1 || ctr.Nhip >= doc.Count) continue;
                var dc = DoanChayCauTruc.Tinh(ctr, _l, _qkt.CauTruc);
                _m.DoanChay.Add((n, dc));
                double zTren = ZVai(ctr, _qkt) + (ctr.DamCauTruc?.ChieuCao ?? 500);
                foreach (var yr in new[] { doc[ctr.Nhip - 1].ToaDo + ctr.TimRayDenTruc, doc[ctr.Nhip].ToaDo - ctr.TimRayDenTruc })
                {
                    // Dầm cầu trục chỉ trong đường chạy (ray dừng trước văn phòng thì bỏ các bước thuộc văn phòng).
                    for (int i = 0; i + 1 < xs.Count; i++)
                    {
                        if (xs[i + 1] - xs[i] < 1500) continue; // khe nhiệt: hai dầm tách nhau tại cột đôi
                        if (!dc.Chua(xs[i], 600) || !dc.Chua(xs[i + 1], 600)) continue;
                        _m.DamCauTrucDs.Add(new DamKc { Ma = $"DCT{++so}", X0 = xs[i], Y0 = yr, X1 = xs[i + 1], Y1 = yr, ZTren = zTren, TietDien = _m.DamCauTruc });
                    }
                    // Chặn cuối ray hai đầu: khối thép hàn trên cánh dầm, mặt tì (giảm chấn) tại XChan, thân chặn nằm phía ngoài đường chạy.
                    foreach (var (x, h) in new[] { (dc.XChanDau, -1), (dc.XChanCuoi, +1) })
                        _m.ChanCuoiRayDs.Add(new ChanCuoiRayKc
                        {
                            Ma = $"CR{++soChan}", CauTruc = n, X = x, Y = yr, ZTren = zTren, Huong = h, Dai = cc.Dai, TietDien = _m.ChanCuoiRay,
                            DungTruocVanPhong = h < 0 ? dc.DungDau : dc.DungCuoi,
                        });
                }
            }
        }

        // ───────────────────────────── xà gồ ─────────────────────────────

        /// <summary>Chia đoạn [a, b] thành các điểm cách đều với khoảng cách lớn nhất amax (gồm hai đầu).</summary>
        public static List<double> ChiaDeu(double a, double b, double amax)
        {
            int n = Math.Max(1, (int)Math.Ceiling(Math.Abs(b - a) / amax - 1e-9));
            return Enumerable.Range(0, n + 1).Select(i => a + (b - a) * i / n).ToList();
        }

        private void XaGo()
        {
            var mai = Mai;
            var ton = mai.LoaiTon.ToString();
            double amax = _kb.XaGoMai?.KhoangCach ?? (_q.XaGo.KhoangCachMaiTheoTon.TryGetValue(ton, out var a) ? a : 1200);
            _m.KhoangCachXaGoMai = amax;
            double cos = mai.CosAlpha;
            double B = _l.ChieuRong, x0 = Math.Max(_l.TrucNgang.Min(t => t.ToaDo) - BaoChe, mai.XMin), x1 = Math.Min(_l.TrucNgang.Max(t => t.ToaDo) + BaoChe, mai.XMax);
            var doc = TrucDoc;
            for (int im = 0; im < mai.Mat.Count; im++)
            {
                var m = mai.Mat[im];
                // Phần mặt mái nằm trên kết cấu (giữa hai trục biên); mép mặt là mép ngoài cột biên, tim máng giữa hoặc nóc.
                double ya = Math.Max(m.Y0, 0), yb = Math.Min(m.Y1, B);
                // Có tường chắn mái: xà gồ đầu tiên nằm ngay sau thành máng xối.
                if (mai.ChanMai != null) { ya = Math.Max(ya, mai.MepTon0 + TuongChanMaiDinhVi.TonThoMang); yb = Math.Min(yb, mai.MepTon1 - TuongChanMaiDinhVi.TonThoMang); }
                if (yb - ya < 500) continue;
                bool dauLaNoc = mai.Noc.Any(n => Math.Abs(n - ya) < 1), cuoiLaNoc = mai.Noc.Any(n => Math.Abs(n - yb) < 1);
                double sa = ya + (dauLaNoc ? _q.XaGo.CachNoc : _q.XaGo.CachMepMai) * cos;
                double sb = yb - (cuoiLaNoc ? _q.XaGo.CachNoc : _q.XaGo.CachMepMai) * cos;
                foreach (var y in ChiaDeu(sa, sb, amax * cos))
                    _m.XaGoMaiDs.Add(new HangXaGoMai { Y = Math.Round(y, 1), Z = Math.Round(mai.Zt(y), 1), X0 = x0, X1 = x1, Mat = im });
            }
            // Thanh chống xà gồ: mỗi bước cột, mỗi mặt mái, từ xà gồ đầu đến xà gồ cuối của mặt.
            var xs = TrucNgang.Select(t => t.ToaDo).ToList();
            for (int i = 0; i + 1 < xs.Count; i++)
            {
                double buoc = xs[i + 1] - xs[i];
                if (buoc < 1500) continue;
                int hang = buoc <= _q.XaGo.BuocMotHang + 1 ? 1 : 2;
                for (int h = 1; h <= hang; h++)
                {
                    double x = xs[i] + buoc * h / (hang + 1);
                    foreach (var g in _m.XaGoMaiDs.GroupBy(p => p.Mat))
                    {
                        var ds = g.OrderBy(p => p.Y).ToList();
                        if (ds.Count < 2) continue;
                        _m.ThanhChongXaGoDs.Add(new ThanhKhongGian { Ma = "TC", Loai = "THANH CHỐNG XÀ GỒ", X0 = x, Y0 = ds[0].Y, Z0 = ds[0].Z, X1 = x, Y1 = ds[ds.Count - 1].Y, Z1 = ds[ds.Count - 1].Z, TietDien = _m.ThanhChongXaGo, Mat = "MAI" });
                    }
                }
            }
            // Xà gồ tường: 4 mặt
            double bc = BaoChe;
            double dinhCot = mai.CaoDoDinhCot;
            var cac = new List<(string Mat, bool Doc, double S0, double S1)>
            {
                (doc[0].Ten, true, x0, x1), (doc[doc.Count - 1].Ten, true, x0, x1),
                (TrucNgang[0].Ten, false, -bc, B + bc), (TrucNgang[TrucNgang.Count - 1].Ten, false, -bc, B + bc),
            };
            foreach (var (mat, docNha, s0, s1) in cac)
            {
                double zMax = docNha ? dinhCot - _m.XaGoTuong.H : mai.Mat.Max(m => Math.Max(m.Zt0, m.Zt1)) - _m.Keo.H / mai.CosAlpha - 200;
                // Mỗi đoạn tường một chiều cao xây: khối văn phòng xây cao thì chỉ bớt xà gồ ở đoạn đó, đoạn còn lại vẫn từ đỉnh tường thấp lên.
                foreach (var (d0, d1, xay) in DoanTuongXay(mat, docNha, s0, s1))
                    foreach (var z in HangXaGoTrenTuong(xay, zMax))
                    {
                        if (docNha)
                        {
                            _m.XaGoTuongDs.Add(new HangXaGoTuong { Mat = mat, DocNha = true, Z = Math.Round(z), S0 = d0, S1 = d1 });
                            continue;
                        }
                        // Đoạn mặt hồi mà đáy kèo còn cao hơn xà gồ
                        double yDau = Math.Max(d0, 0), yCuoi = Math.Min(d1, B);
                        double? a0 = null;
                        for (double y = yDau; y <= yCuoi + 0.5; y += 100)
                        {
                            bool ok = Mai.Zt(Math.Min(y, B)) - _m.Keo.H / mai.CosAlpha - 100 > z;
                            if (ok && a0 == null) a0 = y;
                            if ((!ok || y + 100 > yCuoi + 0.5) && a0 != null)
                            {
                                double e = ok ? yCuoi : y - 100;
                                if (e - a0.Value > 600)
                                    _m.XaGoTuongDs.Add(new HangXaGoTuong { Mat = mat, DocNha = false, Z = Math.Round(z), S0 = a0.Value <= yDau ? d0 : a0.Value, S1 = e >= yCuoi ? d1 : e });
                                a0 = null;
                            }
                        }
                    }
            }
        }

        /// <summary>Các đoạn của một mặt nhà theo chiều cao tường xây, phủ kín từ <paramref name="s0"/> đến <paramref name="s1"/>; đoạn cạnh nhau cùng chiều cao thì gộp.</summary>
        private List<(double S0, double S1, double Xay)> DoanTuongXay(string mat, bool docNha, double s0, double s1)
        {
            double S(Diem2 p) => docNha ? p.X : p.Y;
            var tuong = _kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == mat)
                .Select(w => (A: Math.Min(S(w.Dau), S(w.Cuoi)), B: Math.Max(S(w.Dau), S(w.Cuoi)), w.CaoXay)).ToList();
            var moc = tuong.SelectMany(w => new[] { w.A, w.B }).Where(x => x > s0 + 1 && x < s1 - 1).Concat(new[] { s0, s1 }).Distinct().OrderBy(x => x).ToList();
            var ds = new List<(double S0, double S1, double Xay)>();
            for (int i = 0; i + 1 < moc.Count; i++)
            {
                double giua = (moc[i] + moc[i + 1]) / 2;
                var qua = tuong.Where(w => w.A <= giua && w.B >= giua).ToList();
                // Khoảng hở giữa hai tường (góc nhà, chỗ giáp trục): theo đoạn liền trước.
                double? xay = qua.Count > 0 ? qua.Max(w => w.CaoXay) : ds.Count > 0 ? ds[ds.Count - 1].Xay : (double?)null;
                double cao = xay ?? (tuong.Count == 0 ? 0 : tuong.OrderBy(w => w.A).First().CaoXay);
                if (ds.Count > 0 && Math.Abs(ds[ds.Count - 1].Xay - cao) < 1) ds[ds.Count - 1] = (ds[ds.Count - 1].S0, moc[i + 1], cao);
                else ds.Add((moc[i], moc[i + 1], cao));
            }
            return ds;
        }

        /// <summary>Cao độ các hàng xà gồ từ đỉnh tường xây đến <paramref name="zMax"/>. Phần tôn còn lại quá thấp thì chỉ một hàng trên cùng; tường xây cao tới đó thì không có hàng nào.</summary>
        private List<double> HangXaGoTrenTuong(double xay, double zMax)
        {
            double z0 = xay > 0 ? xay + _q.XaGo.CachDinhTuongXay : 300;
            if (zMax - z0 >= _m.XaGoTuong.H) return ChiaDeu(z0, zMax, _q.XaGo.KhoangCachTuong);
            return zMax >= xay ? new List<double> { zMax } : new List<double>();
        }

        // ───────────────────────────── giằng ─────────────────────────────

        /// <summary>Tim hàng cột của một trục dọc: chỗ có nhiều cột nhất, để một cột sửa tay không kéo lệch cả hàng.</summary>
        private double YHang(string trucDoc) => _cot.Where(c => c.TrucDoc == trucDoc && (c.Loai is LoaiCot.Bien or LoaiCot.Giua))
            .GroupBy(c => Math.Round(c.Y)).OrderByDescending(g => g.Count()).First().First().Y;

        /// <summary>Chỉ số (từ 0) các bước cột có giằng: theo khai báo, không khai thì bước thứ hai từ hai đầu nhà và hai bên khe nhiệt. Kiến trúc dùng chung để không đặt lối vào chữa cháy sau thanh giằng.</summary>
        internal static SortedSet<int> ChiSoKhoangGiang(List<int>? khai, List<double> xs, List<KheNhietDinhVi> khe, QuyTacKienTruc qkt, DanhSachThongBao? tb)
        {
            int n = xs.Count - 1;
            var chiSo = new SortedSet<int>();
            if (khai is { Count: > 0 } kg)
            {
                foreach (var i in kg)
                    if (i >= 1 && i <= n) chiSo.Add(i - 1);
                    else tb?.CanhBao("ketCau.khoangGiang", $"Khoang {i} không có (nhà có {n} bước cột).");
            }
            else
            {
                int k = qkt.MatCat.KhoangGiangTuDau;
                if (k >= 1 && k <= n) { chiSo.Add(k - 1); chiSo.Add(n - k); }
                if (qkt.MatCat.GiangKeKheNhiet)
                    foreach (var kn in khe)
                    {
                        int j = xs.FindIndex(x => Math.Abs(x - kn.X) < 1);
                        if (j > 0) chiSo.Add(j - 1);
                        if (j >= 0 && j < n) chiSo.Add(j);
                    }
            }
            return chiSo;
        }

        private void Giang()
        {
            var xs = TrucNgang.Select(t => t.ToaDo).ToList();
            foreach (var i in ChiSoKhoangGiang(_kb.KhoangGiang, xs, _khe, _qkt, _tb)) _m.KhoangGiang.Add((xs[i], xs[i + 1]));

            // Giằng mái: chữ X trong ô (mỗi mặt mái chia ô theo bề rộng tối đa, mép ô trùng xà gồ)
            var mai = Mai;
            foreach (var (a, b) in _m.KhoangGiang)
                foreach (var g in _m.XaGoMaiDs.GroupBy(p => p.Mat))
                {
                    var ds = g.OrderBy(p => p.Y).ToList();
                    if (ds.Count < 2) continue;
                    double w = ds[ds.Count - 1].Y - ds[0].Y;
                    int so = Math.Max(1, (int)Math.Ceiling(w / _q.Giang.RongOGiangMai - 1e-9));
                    var bien = new List<HangXaGoMai> { ds[0] };
                    for (int i = 1; i < so; i++)
                    {
                        double muon = ds[0].Y + w * i / so;
                        bien.Add(ds.OrderBy(p => Math.Abs(p.Y - muon)).First());
                    }
                    bien.Add(ds[ds.Count - 1]);
                    bien = bien.Distinct().OrderBy(p => p.Y).ToList();
                    for (int i = 0; i + 1 < bien.Count; i++)
                    {
                        var p = bien[i]; var q = bien[i + 1];
                        _m.GiangMaiDs.Add(new ThanhKhongGian { Ma = "GM", Loai = "GIẰNG MÁI", X0 = a, Y0 = p.Y, Z0 = p.Z, X1 = b, Y1 = q.Y, Z1 = q.Z, TietDien = _m.GiangMai, Mat = "MAI" });
                        _m.GiangMaiDs.Add(new ThanhKhongGian { Ma = "GM", Loai = "GIẰNG MÁI", X0 = a, Y0 = q.Y, Z0 = q.Z, X1 = b, Y1 = p.Y, Z1 = p.Z, TietDien = _m.GiangMai, Mat = "MAI" });
                    }
                }

            // Thanh chống dọc nhà: đỉnh mỗi hàng cột khung và nóc, suốt chiều dài (mỗi bước một thanh)
            var doc = TrucDoc;
            var xk = _m.KhungNgang.Select(k => k.X).Distinct().OrderBy(x => x).ToList();
            // Mỗi hàng cột một dãy thanh chống; cột dời, thêm bằng tay lệch khỏi hàng không sinh thêm một dãy suốt nhà.
            var yChong = _cot.Where(c => c.Loai is LoaiCot.Bien or LoaiCot.Giua).Select(c => YHang(c.TrucDoc)).Distinct().ToList();
            foreach (var noc in mai.Noc) yChong.Add(Math.Round(noc));
            foreach (var y in yChong.Distinct().OrderBy(y => y))
            {
                double z = ZTimKeo(y) + _m.Keo.H / 2 / mai.CosAlpha - _m.Keo.H / 2;
                bool laNoc = mai.Noc.Any(nn => Math.Abs(nn - y) < 1);
                for (int i = 0; i + 1 < xk.Count; i++)
                {
                    if (xk[i + 1] - xk[i] < 1500) continue;
                    _m.ThanhChongDs.Add(new ThanhKhongGian { Ma = laNoc ? "CN" : "CD", Loai = laNoc ? "THANH CHỐNG NÓC" : "THANH CHỐNG ĐỈNH CỘT", X0 = xk[i], Y0 = y, Z0 = z, X1 = xk[i + 1], Y1 = y, Z1 = z, TietDien = _m.ThanhChong, Mat = "MAI" });
                }
            }

            // Nhà thép một tầng cao: thanh chống giữa cột, chia đoạn cột dài không có điểm giữ ngoài mặt phẳng khung.
            var chongCot = new Dictionary<string, List<double>>();
            if (Thep && !_ct.KhoiNha.LaNhieuTang && _m.KhoangGiang.Count > 0)
                foreach (var t in doc)
                {
                    var cotHang = _cot.Where(c => c.TrucDoc == t.Ten && c.Loai is LoaiCot.Bien or LoaiCot.Giua).ToList();
                    if (cotHang.Count == 0) continue;
                    double y = YHang(t.Ten);
                    var moc = new List<double> { _m.ZMatMong, Mai.Zt(y) };
                    moc.AddRange(_ct.CauTruc.Where(c => c.Nhip >= 1 && c.Nhip < doc.Count && (doc[c.Nhip - 1].Ten == t.Ten || doc[c.Nhip].Ten == t.Ten)).Select(c => ZVai(c, _qkt)));
                    moc.Sort();
                    var zs = new List<double>();
                    for (int i = 0; i + 1 < moc.Count; i++)
                    {
                        double l = moc[i + 1] - moc[i];
                        if (l <= _q.Giang.DoanCotCanChong) continue;
                        int n = (int)Math.Ceiling(l / _q.Giang.DoanCotToiDa - 1e-9);
                        for (int j = 1; j < n; j++) zs.Add(Math.Round((moc[i] + l * j / n) / 50) * 50);
                    }
                    if (zs.Count == 0) continue;
                    chongCot[t.Ten] = zs;
                    var ck = CotKetCau(cotHang[0]);
                    foreach (var z in zs)
                        for (int i = 0; i + 1 < xk.Count; i++)
                        {
                            if (xk[i + 1] - xk[i] < 1500) continue;
                            double yz = y + ck.YTai(z) - ck.Cot.Y;
                            _m.ThanhChongDs.Add(new ThanhKhongGian { Ma = MoHinhKetCau.MaChongCot, Loai = "THANH CHỐNG GIỮA CỘT", X0 = xk[i], Y0 = yz, Z0 = z, X1 = xk[i + 1], Y1 = yz, Z1 = z, TietDien = _m.ThanhChongCot, Mat = t.Ten });
                        }
                }

            // Giằng cột: mỗi hàng cột dọc, trong khoang giằng (bỏ khoang thuộc khối văn phòng)
            var vp = _kt.VungVanPhong?.NgoaiXuong == true ? null : _kt.VanPhong;
            foreach (var t in doc)
            {
                var cotHang = _cot.Where(c => c.TrucDoc == t.Ten && c.Loai is LoaiCot.Bien or LoaiCot.Giua).ToList();
                if (cotHang.Count == 0) continue;
                double y = YHang(t.Ten);
                double zDinh = Mai.Zt(y) - _m.Keo.H / mai.CosAlpha - 150;
                var vai = _ct.CauTruc.Where(c => c.Nhip >= 1 && c.Nhip < doc.Count && (doc[c.Nhip - 1].Ten == t.Ten || doc[c.Nhip].Ten == t.Ten)).Select(c => ZVai(c, _qkt)).DefaultIfEmpty(double.NaN).Min();
                foreach (var (a, b) in _m.KhoangGiang)
                {
                    if (vp is (double v0, double vy0, double v1, double vy1) && a >= Math.Min(v0, v1) - 1 && b <= Math.Max(v0, v1) + 1 && y >= Math.Min(vy0, vy1) - 1 && y <= Math.Max(vy0, vy1) + 1) continue;
                    double z0 = _m.ZMatMong + 400;
                    var doan = double.IsNaN(vai) ? new[] { (z0, zDinh, _m.GiangCot) } : new[] { (z0, vai - 100, _m.GiangCotDuoi ?? _m.GiangCot), (vai + 300, zDinh, _m.GiangCot) };
                    foreach (var (za, zb, td) in doan)
                    {
                        if (zb - za < 800) continue;
                        // Khoang cao (cao/rộng > 1,6): chia hai chữ X chồng nhau. Có thanh chống giữa cột thì nút chữ X nằm đúng cao độ thanh chống.
                        var nut = new List<double> { za, zb };
                        if (chongCot.TryGetValue(t.Ten, out var zc)) nut.AddRange(zc.Where(z => z > za + 1000 && z < zb - 1000));
                        if (nut.Count == 2 && (zb - za) / (b - a) > 1.6) nut.Add((za + zb) / 2);
                        nut.Sort();
                        for (int k = 0; k + 1 < nut.Count; k++)
                        {
                            double p = nut[k], q = nut[k + 1];
                            // Cột vát: đầu giằng nằm trên tim bụng cột tại cao độ đó.
                            var ckG = CotKetCau(cotHang[0]); double yp = y + ckG.YTai(p) - ckG.Cot.Y, yq = y + ckG.YTai(q) - ckG.Cot.Y;
                            _m.GiangCotDs.Add(new ThanhKhongGian { Ma = "GC", Loai = "GIẰNG CỘT", X0 = a, Y0 = yp, Z0 = p, X1 = b, Y1 = yq, Z1 = q, TietDien = td, Mat = t.Ten });
                            _m.GiangCotDs.Add(new ThanhKhongGian { Ma = "GC", Loai = "GIẰNG CỘT", X0 = a, Y0 = yq, Z0 = q, X1 = b, Y1 = yp, Z1 = p, TietDien = td, Mat = t.Ten });
                        }
                    }
                }
            }
        }
    }
}
