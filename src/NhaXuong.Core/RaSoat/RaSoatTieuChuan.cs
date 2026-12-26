using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.RaSoat
{
    /// <summary>Rà soát tự động mô hình đã dựng theo bảng quy tắc (mốc 12): thoát nạn, cửa thoát nạn, cầu thang, lan can, PCCC cơ bản,
    /// tĩnh không cầu trục. Chỉ đọc mô hình (MoHinhDaDung), không tính lại hình học: mọi số liệu lấy từ cùng mô hình với bản vẽ.</summary>
    public sealed partial class RaSoatTieuChuan
    {
        private readonly MoHinhDaDung _m;
        private readonly QuyTacRaSoat _q;
        private readonly KetQuaRaSoat _kq = new();
        private readonly HashSet<string> _boQua = new();

        // Thông số công trình
        private string _hang = "C", _bac = "IV", _cap = "S0";
        private bool _sprinkler;
        private int _nguoiXuong, _nguoiVpTang;
        private double _dienTichXuong, _dienTichVpTang;
        private double _xMin, _yMin, _xMax, _yMax;

        private RaSoatTieuChuan(MoHinhDaDung m, QuyTacRaSoat q) { _m = m; _q = q; }

        public static KetQuaRaSoat Chay(MoHinhDaDung m, QuyTacRaSoat? q = null)
        {
            var r = new RaSoatTieuChuan(m, q ?? QuyTacRaSoat.MacDinh());
            r.ChayTatCa();
            return r._kq;
        }

        private void ChayTatCa()
        {
            _kq.TenCongTrinh = _m.CongTrinh.ThongTin.Ten;
            _kq.QuyTac = _q.QuyTac;
            _kq.BangF5 = _q.KhoangCachThoatNanF5;
            foreach (var t in _q.QuyTac.Where(t => !t.Bat)) { _boQua.Add(t.Ma); _kq.BoQua.Add((t.Ma, "Tắt trong tệp cấu hình rà soát")); }
            foreach (var b in _m.CongTrinh.RaSoat?.BoQua ?? new List<BoQuaQuyTac>())
                if (_boQua.Add(b.Ma)) _kq.BoQua.Add((b.Ma, string.IsNullOrWhiteSpace(b.LyDo) ? "Bỏ qua theo khai báo raSoat.boQua" : b.LyDo));

            XacDinhThongSo();
            KiemTraKhoangChay();
            KiemTraLoiRaXuong();
            KiemTraTangTrenXuong();
            KiemTraVanPhong();
            KiemTraCauThang();
            KiemTraCauTruc();
        }

        // ───────────────────────────── tiện ích ─────────────────────────────

        private static readonly CultureInfo Vn = CultureInfo.InvariantCulture;
        internal static string S(double v, string f = "0.##") => v.ToString(f, Vn).Replace('.', ',');
        internal static string M(double mm) => S(mm / 1000.0, "0.0#") + " m";

        private bool Bat(string ma) => !_boQua.Contains(ma) && _q.Tim(ma) != null;

        private MucRaSoat Them(string ma, bool dat, string doiTuong, string moTa, string giaTri, string gioiHan, string viTri = "", string tang = "",
            string deXuat = "", string duongDan = "", Diem2? diem = null, MucDo? mucDo = null, KetLuan? ketLuan = null)
        {
            var q = _q.Tim(ma)!;
            var muc = new MucRaSoat
            {
                Ma = ma, Nhom = q.Nhom, TenQuyTac = q.Ten, KetLuan = ketLuan ?? (dat ? KetLuan.Dat : KetLuan.KhongDat), MucDo = mucDo ?? q.MucDo,
                DoiTuong = doiTuong, MoTa = moTa, GiaTri = giaTri, GioiHan = gioiHan, ViTri = viTri, Tang = tang, CanCu = q.CanCu, TrangThai = q.TrangThai,
                DeXuat = dat ? "" : deXuat, DuongDan = duongDan, Diem = diem,
            };
            _kq.Muc.Add(muc);
            return muc;
        }

        /// <summary>Mô tả vị trí điểm theo lưới trục: "giữa trục 3–4, trục A–B" (hoặc "trục 3" khi nằm trên trục).</summary>
        internal static string ViTriTruc(LuoiTruc l, Diem2 p)
        {
            static string Doan(List<Truc> ds, double v)
            {
                var c = ds.Where(t => !t.LaTrucPhu).OrderBy(t => t.ToaDo).ToList();
                if (c.Count == 0) return "";
                var gan = c.OrderBy(t => Math.Abs(t.ToaDo - v)).First();
                if (Math.Abs(gan.ToaDo - v) < 300) return gan.Ten;
                if (v < c[0].ToaDo) return $"ngoài trục {c[0].Ten}";
                if (v > c[c.Count - 1].ToaDo) return $"ngoài trục {c[c.Count - 1].Ten}";
                for (int i = 0; i + 1 < c.Count; i++)
                    if (v >= c[i].ToaDo && v <= c[i + 1].ToaDo) return $"{c[i].Ten}–{c[i + 1].Ten}";
                return gan.Ten;
            }
            static string Ghi(string d) => d.StartsWith("ngoài") ? d : d.Contains("–") ? "giữa trục " + d : "sát trục " + d;
            return Ghi(Doan(l.TrucNgang, p.X)) + ", " + Ghi(Doan(l.TrucDoc, p.Y));
        }

        private string ViTri(Diem2 p) => ViTriTruc(_m.LuoiTruc, p);

        private static string TenTang(int t) => $"Tầng {t}";

        // ───────────────────────────── thông số công trình ─────────────────────────────

        /// <summary>Giới hạn khoảng cách thoát nạn sàn xưởng tầng t theo Bảng G.3: khối tích = diện tích sàn xưởng × chiều cao tầng, mật độ = số người / diện tích.</summary>
        private (bool Tim, double? Gh, string MoTa) GioiHanG3(int tang)
        {
            var nt = _m.KienTruc.NhieuTang;
            double zDinh = _m.CongTrinh.KhoiNha.CaoDoDinhCot;
            double cao = nt == null || nt.San.Count == 0 ? zDinh
                : tang >= nt.SoTang ? zDinh - nt.ZTang(nt.SoTang) : nt.ZTang(tang + 1) - nt.ZTang(tang);
            double khoiTich = _dienTichXuong * cao / 1000;
            double matDo = _dienTichXuong > 0 ? _nguoiXuong / _dienTichXuong : 1;
            return _q.KhoangCachThoatNanF5.Tra(_hang, _bac, _cap, khoiTich, matDo, cao / 1000);
        }

        private void XacDinhThongSo()
        {
            var md = _q.MacDinhCongTrinh;
            var rs = _m.CongTrinh.RaSoat;
            var ct = _m.CongTrinh;
            bool thep = ct.KhoiNha.LoaiKhung != LoaiKhung.Btct;
            _hang = rs?.HangNguyHiemChayNo ?? md.HangNguyHiemChayNo;
            _bac = rs?.BacChiuLua ?? (thep ? md.BacChiuLuaThep : md.BacChiuLuaBtct);
            _cap = rs?.CapNguyHiemKetCau ?? md.CapNguyHiemKetCau;
            _sprinkler = rs?.CoSprinkler ?? md.CoSprinkler;
            string Ng(bool nhap) => nhap ? "nhập (raSoat)" : "mặc định cấu hình";

            var nen = _m.KienTruc.Nen;
            _xMin = nen.XMin; _yMin = nen.YMin; _xMax = nen.XMax; _yMax = nen.YMax;
            if (_xMax <= _xMin) { _xMin = 0; _yMin = 0; _xMax = _m.LuoiTruc.ChieuDai; _yMax = _m.LuoiTruc.ChieuRong; }
            double L = _m.LuoiTruc.ChieuDai, B = _m.LuoiTruc.ChieuRong;
            var vp = _m.KienTruc.VanPhong;
            _dienTichVpTang = vp is { } v ? (v.X1 - v.X0) * (v.Y1 - v.Y0) / 1e6 : 0;
            _dienTichXuong = L * B / 1e6 - _dienTichVpTang;
            _nguoiXuong = rs?.SoNguoiXuong ?? (int)Math.Ceiling(_dienTichXuong / md.DienTichMoiNguoiXuong - 1e-9);
            _nguoiVpTang = rs?.SoNguoiVanPhongMoiTang ?? (_dienTichVpTang > 0 ? (int)Math.Ceiling(_dienTichVpTang / md.DienTichMoiNguoiVanPhong - 1e-9) : 0);

            _kq.ThongSo.Add(("Nhóm nguy hiểm cháy theo công năng", "F5.1 (gian sản xuất)" + (vp != null ? $"; khối văn phòng {md.NhomVanPhong}" : ""), "QCVN 06:2022 Bảng 6"));
            _kq.ThongSo.Add(("Hạng nguy hiểm cháy và cháy nổ gian xưởng", _hang, Ng(rs?.HangNguyHiemChayNo != null)));
            _kq.ThongSo.Add(("Bậc chịu lửa của nhà", _bac, Ng(rs?.BacChiuLua != null) + (rs?.BacChiuLua == null ? (thep ? " (khung thép không bọc chống cháy)" : " (khung BTCT)") : "")));
            _kq.ThongSo.Add(("Cấp nguy hiểm cháy kết cấu", _cap, Ng(rs?.CapNguyHiemKetCau != null)));
            _kq.ThongSo.Add(("Sprinkler toàn bộ", _sprinkler ? "có" : "không", Ng(rs?.CoSprinkler != null)));
            _kq.ThongSo.Add(("Diện tích gian xưởng (theo trục, trừ văn phòng)", S(_dienTichXuong, "0") + " m²", "mô hình"));
            _kq.ThongSo.Add(("Số người ca đông nhất ở gian xưởng", _nguoiXuong.ToString(Vn),
                rs?.SoNguoiXuong != null ? "nhập (raSoat.soNguoiXuong)" : $"giả định {S(md.DienTichMoiNguoiXuong)} m²/người – NHẬP raSoat.soNguoiXuong ĐỂ CHÍNH XÁC"));
            if (vp != null)
            {
                _kq.ThongSo.Add(("Diện tích mỗi tầng văn phòng (theo trục)", S(_dienTichVpTang, "0") + " m²", "mô hình"));
                _kq.ThongSo.Add(("Số người mỗi tầng văn phòng", _nguoiVpTang.ToString(Vn),
                    rs?.SoNguoiVanPhongMoiTang != null ? "nhập (raSoat.soNguoiVanPhongMoiTang)" : $"giả định {S(md.DienTichMoiNguoiVanPhong)} m²/người"));
            }
        }

        // ───────────────────────────── khoang cháy ─────────────────────────────

        private void KiemTraKhoangChay()
        {
            if (!Bat("PC-01")) return;
            int soTang = _m.KienTruc.NhieuTang?.SoTang ?? 1;
            double dt = _m.LuoiTruc.ChieuDai * _m.LuoiTruc.ChieuRong / 1e6, cao = _m.CongTrinh.KhoiNha.CaoDoDinhCot / 1000;
            string dk = $"hạng {_hang}, bậc chịu lửa {_bac}, {_cap}, nhà {soTang} tầng" + (_sprinkler ? ", chữa cháy tự động toàn nhà" : "");
            var gh = _q.KhoangChayF5.Tra(_hang, _bac, _cap, soTang, _sprinkler);
            if (gh == null)
            {
                Them("PC-01", false, "Toàn nhà", $"Bảng H.9 không có dòng cho {dk}: kỹ sư PCCC xác định diện tích khoang cháy.", S(dt, "0") + " m²", "không tra được", "toàn nhà", "Mọi tầng", mucDo: MucDo.CanhBao);
                return;
            }
            const string deXuat = "Nâng bậc chịu lửa (raSoat.bacChiuLua, kết cấu thép bọc chống cháy), trang bị chữa cháy tự động toàn nhà (raSoat.coSprinkler), hoặc chia khoang bằng tường ngăn cháy.";
            string tran = gh.KhongHanChe ? "không hạn chế" : !gh.ChoPhep ? "không cho phép theo Bảng H.9" : "≤ " + S(gh.DienTich, "0") + " m²";
            Them("PC-01", gh.KhongHanChe || gh.ChoPhep && dt <= gh.DienTich + 0.5, "Diện tích một tầng",
                $"Cả tầng là một khoang cháy, {dk}" + (gh.DaTang ? " (diện tích Bảng H.9 tăng gấp 2)" : "") + ".", S(dt, "0") + " m²", tran, "toàn nhà", "Mọi tầng", deXuat: deXuat, duongDan: "raSoat.bacChiuLua");
            if (gh.CanChuaChayTuDong && !_sprinkler)
                Them("PC-01", false, "Chữa cháy tự động", $"Bảng H.9 chú thích 5: {dk} chỉ được phép khi có chữa cháy tự động.", "không", "có", "toàn nhà", "Mọi tầng", deXuat: "Khai báo raSoat.coSprinkler và thiết kế hệ thống.", duongDan: "raSoat.coSprinkler");
            if (gh.CaoToiDa is double h)
                Them("PC-01", cao <= h + 1e-6, "Chiều cao nhà", $"Chiều cao tới đỉnh cột, {dk}.", S(cao, "0.##") + " m", "≤ " + S(h) + " m", "toàn nhà", "Mọi tầng", deXuat: "Nâng bậc chịu lửa hoặc hạ chiều cao nhà.", duongDan: "khoiNha.caoDoDinhCot");
        }

        // ───────────────────────────── lối ra và đường thoát nạn gian xưởng ─────────────────────────────

        private bool LaCuaThoatNan(CuaDinhVi c) => _q.LoaiCuaThoatNan.Contains(c.Loai.ToString());
        private bool LaCuaKhongTinh(CuaDinhVi c) => _q.LoaiCuaKhongTinhThoatNan.Contains(c.Loai.ToString());

        /// <summary>Cửa ra ngoài nhà ở tầng 1 (trên tường bao xưởng).</summary>
        private List<CuaDinhVi> CuaRaNgoai() => _m.KienTruc.Cua.Where(c => c.Tang == 1 && c.LaCuaDi && c.Tuong?.Loai == LoaiTuong.BaoChe).ToList();

        private bool TrongVanPhong(Diem2 p)
        {
            if (_m.KienTruc.VanPhong is not { } v) return false;
            return p.X > v.X0 + 1 && p.X < v.X1 - 1 && p.Y > v.Y0 + 1 && p.Y < v.Y1 - 1;
        }

        private void KiemTraLoiRaXuong()
        {
            var raNgoai = CuaRaNgoai();
            var loiRa = raNgoai.Where(LaCuaThoatNan).ToList();
            var khongTinh = raNgoai.Where(LaCuaKhongTinh).ToList();
            double kt = _q.KhauTruKhuonCua;

            // TN-01: số lối ra.
            if (Bat("TN-01"))
            {
                var q = _q.Tim("TN-01")!;
                bool ab = _hang is "A" or "B";
                bool laC = _hang.StartsWith("C", StringComparison.OrdinalIgnoreCase);
                bool can2 = ab ? _nguoiXuong > q.So("soNguoiHangAB")
                          : laC ? _nguoiXuong > q.So("soNguoiHangC") || _dienTichXuong > q.So("dienTichHangC")
                          : true; // hạng D, E: vẫn yêu cầu ≥ 2 theo 3.2.6.1 với nhà có từ 50 người / diện tích lớn – kiểm tra bảo thủ
                int canSo = can2 ? (int)q.So("soLoiRaToiThieu") : 1;
                string lyDo = ab ? $"hạng {_hang}, {_nguoiXuong} người (> {S(q.So("soNguoiHangAB"))} thì cần 2)"
                            : laC ? $"hạng {_hang}, {_nguoiXuong} người, {S(_dienTichXuong, "0")} m² (> {S(q.So("soNguoiHangC"))} người hoặc > {S(q.So("dienTichHangC"))} m² thì cần 2)"
                            : $"hạng {_hang} – kiểm tra bảo thủ, yêu cầu ≥ 2";
                string ds = loiRa.Count == 0 ? "không có" : string.Join(", ", loiRa.GroupBy(c => c.Ma).Select(g => g.Count() > 1 ? $"{g.Count()}×{g.Key}" : g.Key));
                Them("TN-01", loiRa.Count >= canSo, "Gian xưởng – tầng 1",
                    $"Số lối ra thoát nạn (cửa đi mở bản lề trên tường bao: {ds}). Yêu cầu: {lyDo}." +
                    (khongTinh.Count > 0 ? $" Không tính {khongTinh.Count} cửa cuốn / cửa trượt." : ""),
                    loiRa.Count.ToString(Vn), "≥ " + canSo, "toàn nhà", TenTang(1),
                    "Thêm cửa thoát hiểm mở ra ngoài trên tường bao (kienTruc.cua, loai = CuaThoatHiem) hoặc bật tự bố trí cửa.", "kienTruc.cua");
            }

            // TN-02: phân tán.
            if (Bat("TN-02") && loiRa.Count >= 2)
            {
                var q = _q.Tim("TN-02")!;
                double cheo = Math.Sqrt(Math.Pow(_xMax - _xMin, 2) + Math.Pow(_yMax - _yMin, 2));
                double tl = _sprinkler ? q.So("tyLeDuongCheoSprinkler") : q.So("tyLeDuongCheo");
                double max = 0; CuaDinhVi? a = null, b = null;
                for (int i = 0; i < loiRa.Count; i++)
                    for (int j = i + 1; j < loiRa.Count; j++)
                    {
                        double d = (loiRa[i].Tam - loiRa[j].Tam).DoDai;
                        if (d > max) { max = d; a = loiRa[i]; b = loiRa[j]; }
                    }
                Them("TN-02", max >= tl * cheo - 1, "Gian xưởng – tầng 1",
                    $"Hai lối ra xa nhau nhất: {a!.Ma} ({a.ViTri}) và {b!.Ma} ({b.ViTri}); đường chéo mặt bằng {M(cheo)}.",
                    M(max), $"≥ {(_sprinkler ? "1/3" : "1/2")} đường chéo = {M(tl * cheo)}", "toàn nhà", TenTang(1),
                    "Đưa các cửa thoát hiểm về hai đầu nhà / hai mặt đối diện.", "kienTruc.cua");
            }

            // TN-03, TN-04, TN-05: từng cửa thoát nạn. Cửa cùng mã + chiều mở có cùng kích thước: nếu đạt thì gộp một dòng, không đạt thì ghi từng cửa.
            foreach (var g in loiRa.GroupBy(c => (c.Ma, c.HuongMo)))
            {
                var ds = g.ToList();
                var c0 = ds[0];
                string dt = ds.Count > 1 ? $"Cửa {c0.Ma} ({ds.Count} cửa)" : $"Cửa {c0.Ma}";
                string vtGop = string.Join("; ", ds.Select(c => ViTriNgan(c.ViTri)));
                void KiemTra(string ma, bool dat, string moTa, string giaTri, string gioiHan, string deXuat)
                {
                    if (dat) { Them(ma, true, dt, moTa, giaTri, gioiHan, vtGop, TenTang(c0.Tang)); return; }
                    foreach (var c in ds)
                        Them(ma, false, $"Cửa {c.Ma}", moTa, giaTri, gioiHan, c.ViTri, TenTang(c.Tang), deXuat, c.TuDong ? "kienTruc.cua (tự bố trí)" : c.Nguon, c.Tam);
                }
                if (Bat("TN-03"))
                {
                    var q = _q.Tim("TN-03")!;
                    bool nhieu = _nguoiXuong > q.So("soNguoiNhieu");
                    double can = nhieu ? q.So("rongNhieuNguoi") : q.So("rongToiThieu");
                    double tt = c0.Rong - kt;
                    KiemTra("TN-03", tt >= can - 1e-6, $"Bề rộng thông thuỷ {LoaiCuaTen(c0.Loai)} {S(c0.Rong, "0")} × {S(c0.Cao, "0")}" + (kt > 0 ? $" (trừ khuôn {S(kt)})" : "") +
                        (nhieu ? $"; gian xưởng {_nguoiXuong} người > {S(q.So("soNguoiNhieu"))}" : ""),
                        S(tt, "0") + " mm", "≥ " + S(can, "0") + " mm", $"Tăng bề rộng cửa lên ≥ {S(can + kt, "0")} mm.");
                }
                if (Bat("TN-04"))
                {
                    var q = _q.Tim("TN-04")!;
                    double tt = c0.Cao - kt;
                    KiemTra("TN-04", tt >= q.So("caoToiThieu") - 1e-6, $"Chiều cao thông thuỷ {LoaiCuaTen(c0.Loai)}", S(tt, "0") + " mm", "≥ " + S(q.So("caoToiThieu"), "0") + " mm",
                        $"Tăng chiều cao cửa lên ≥ {S(q.So("caoToiThieu") + kt, "0")} mm.");
                }
                if (Bat("TN-05"))
                {
                    var q = _q.Tim("TN-05")!;
                    bool vaoDuoc = _nguoiXuong <= q.So("soNguoiDuocMoVaoTrong");
                    bool ra = c0.HuongMo == HuongMoCua.RaNgoai;
                    KiemTra("TN-05", ra || vaoDuoc, $"Chiều mở {LoaiCuaTen(c0.Loai)} trên lối ra: {(ra ? "mở ra ngoài" : "mở vào trong")}" + (ra || vaoDuoc ? "" : $"; gian xưởng {_nguoiXuong} người > {S(q.So("soNguoiDuocMoVaoTrong"))}"),
                        ra ? "ra ngoài" : "vào trong", vaoDuoc ? "mở ra ngoài (được mở vào trong khi ≤ 15 người)" : "mở ra ngoài (theo chiều thoát nạn)",
                        "Đổi chiều mở cửa: huongMo = RaNgoai.");
                }
            }
            if (Bat("TN-05"))
                foreach (var c in khongTinh)
                    Them("TN-05", true, $"Cửa {c.Ma}", $"{LoaiCuaTen(c.Loai)} {S(c.Rong, "0")} × {S(c.Cao, "0")}: không tính là lối ra thoát nạn (chỉ để vận chuyển).",
                        "không tính", "—", c.ViTri, TenTang(c.Tang), mucDo: MucDo.ThongTin);

            // TN-07: tổng bề rộng.
            if (Bat("TN-07") && loiRa.Count > 0)
            {
                var q = _q.Tim("TN-07")!;
                double tong = loiRa.Sum(c => c.Rong - kt), lonNhat = loiRa.Max(c => c.Rong - kt);
                double conLai = loiRa.Count >= 2 ? tong - lonNhat : tong;
                double can = _nguoiXuong / q.So("soNguoiMoiMetRong") * 1000;
                Them("TN-07", conLai >= can - 1e-6, "Gian xưởng – tầng 1",
                    $"Tổng bề rộng {loiRa.Count} lối ra {M(tong)}, bỏ lối ra lớn nhất còn {M(conLai)}; {_nguoiXuong} người / {S(q.So("soNguoiMoiMetRong"))} người mỗi mét.",
                    M(conLai), "≥ " + M(can), "toàn nhà", TenTang(1), "Thêm hoặc mở rộng cửa thoát hiểm.", "kienTruc.cua");
            }

            // TN-06: khoảng cách thoát nạn (đường đi thực trên lưới).
            if (Bat("TN-06"))
            {
                var luoi = TinhLuoi(1, _xMin, _yMin, _xMax, _yMax, loiRa.Select(c => (c, c.Ma)).ToList(), null);
                _kq.Luoi.Add(luoi);
                var (tim, gh, moTaG3) = GioiHanG3(1);
                var (dMax, pMax, kin) = XaNhat(luoi, p => !TrongVanPhong(p));
                string gioiHan = !tim ? "không có dòng phù hợp trong bảng" : gh is double g ? "≤ " + S(g, "0.#") + " m" : "không hạn chế";
                string bang = tim ? moTaG3 : $"hạng {_hang}, bậc {_bac}, {_cap}";
                if (loiRa.Count == 0)
                    Them("TN-06", false, "Gian xưởng – tầng 1", "Không có lối ra thoát nạn nào để đo khoảng cách.", "—", gioiHan, "toàn nhà", TenTang(1),
                        "Bố trí cửa thoát hiểm.", "kienTruc.cua");
                else if (!tim)
                    Them("TN-06", false, "Gian xưởng – tầng 1", $"Không tra được giới hạn khoảng cách cho {bang} trong bảng khoangCachThoatNanF5. Khoảng cách lớn nhất đo được {S(dMax, "0.#")} m.",
                        S(dMax, "0.#") + " m", gioiHan, ViTri(pMax), TenTang(1), "Bổ sung dòng tương ứng vào bảng cấu hình.", "raSoat", pMax, ketLuan: KetLuan.ChuaKiemTra);
                else
                    Them("TN-06", gh is not double gg || dMax <= gg + 1e-6, "Gian xưởng – tầng 1",
                        $"Điểm xa nhất trên sàn xưởng cách lối ra gần nhất {S(dMax, "0.#")} m (đo theo đường đi vòng qua tường, vách, khối văn phòng; lưới {S(_q.OLuoi, "0")} mm). Giới hạn tra theo {bang}.",
                        S(dMax, "0.#") + " m", gioiHan, ViTri(pMax), TenTang(1), "Thêm cửa thoát hiểm gần vùng xa nhất hoặc mở cửa trên vách ngăn.", "kienTruc.cua", pMax);
                foreach (var (dt, p, h) in kin)
                {
                    double du = 1500;
                    var cuaKt = _m.KienTruc.CuaTang(1).Where(c => c.LaCuaDi && LaCuaKhongTinh(c) && c.Tam.X >= h.X0 - du && c.Tam.X <= h.X1 + du && c.Tam.Y >= h.Y0 - du && c.Tam.Y <= h.Y1 + du)
                        .Select(c => $"{c.Ma} ({ViTriNgan(c.ViTri)})").Distinct().ToList();
                    Them("TN-06", false, "Vùng không có lối thoát", $"Vùng sàn khoảng {S(dt, "0")} m² không có đường tới lối ra thoát nạn qua cửa đi mở bản lề" +
                        (cuaKt.Count > 0 ? $" (chỉ ra được qua {string.Join(", ", cuaKt)} – cửa cuốn / cửa trượt không được tính trên đường thoát nạn)." : " (bị tường / vách bao kín, không có cửa đi)."),
                        "không có lối ra", "≥ 1 lối ra (≥ 2 nếu > 25 người hoặc > 1 000 m², hạng C)", ViTri(p), TenTang(1),
                        "Thêm cửa thoát hiểm ra ngoài trên tường bao của vùng này, hoặc cửa đi mở bản lề (cửa ngách) trên vách ngăn / cạnh cửa trượt.", "kienTruc.cua", p, MucDo.Loi);
                }
            }
        }

        /// <summary>Xưởng nhiều tầng: mỗi sàn tầng trên thoát nạn qua cửa buồng thang bộ (cửa thoát hiểm trên vách buồng thang):
        /// TN-01 số lối ra ≥ 2, TN-06 khoảng cách tới cửa buồng thang gần nhất (đường đi thực trên lưới, tra bảng F5 theo số tầng nhà).</summary>
        private void KiemTraTangTrenXuong()
        {
            var nt = _m.KienTruc.NhieuTang;
            if (nt == null) return;
            for (int t = 2; t <= nt.SoTang; t++)
            {
                var (tim, gh, moTaG3) = GioiHanG3(t);
                string gioiHan = !tim ? "không có dòng phù hợp trong bảng" : gh is double g ? "≤ " + S(g, "0.#") + " m" : "không hạn chế";
                var loiRa = _m.KienTruc.CuaTang(t).Where(c => c.Loai == LoaiCua.CuaThoatHiem && c.Tuong?.Loai == LoaiTuong.VachNgan).ToList();
                string dt = $"Sàn xưởng – tầng {t}";
                if (Bat("TN-01"))
                    Them("TN-01", loiRa.Count >= 2, dt, $"Số lối ra thoát nạn vào buồng thang bộ kín ({loiRa.Count} cửa thép chống cháy). Mỗi tầng nhà sản xuất cần ≥ 2 lối ra (QCVN 06:2022 3.2.6).",
                        loiRa.Count.ToString(Vn), "≥ 2", "toàn sàn", TenTang(t), "Thêm buồng thang thoát nạn (khoiNha.nhieuTang.loiLenCao.soThangThoatNan).", "khoiNha.nhieuTang.loiLenCao");
                if (!Bat("TN-06") || loiRa.Count == 0) continue;
                var luoi = TinhLuoi(t, _xMin, _yMin, _xMax, _yMax, loiRa.Select(c => (c, c.Ma)).ToList(), null);
                _kq.Luoi.Add(luoi);
                var (dMax, pMax, _) = XaNhat(luoi, _ => true);
                Them("TN-06", gh is not double gg || dMax <= gg + 1e-6, dt,
                    $"Điểm xa nhất trên sàn tầng {t} cách cửa buồng thang thoát nạn gần nhất {S(dMax, "0.#")} m (đường đi thực, lưới {S(_q.OLuoi, "0")} mm). Giới hạn tra Bảng G.3 QCVN 06:2022: {(tim ? moTaG3 : $"hạng {_hang}, bậc {_bac}, {_cap} – không có dòng phù hợp")}.",
                    S(dMax, "0.#") + " m", gioiHan, ViTri(pMax), TenTang(t), "Thêm buồng thang thoát nạn hoặc dời buồng thang về vùng xa nhất.", "khoiNha.nhieuTang.loiLenCao", pMax);
            }
        }

        /// <summary>"trục A, ô 2–3, tim cách trục 2 3000 mm" → "trục A, ô 2–3".</summary>
        private static string ViTriNgan(string v) { int k = v.IndexOf(", tim"); return k > 0 ? v.Substring(0, k) : v; }

        internal static string LoaiCuaTen(LoaiCua l) => l switch
        {
            LoaiCua.CuaCuon => "cửa cuốn", LoaiCua.CuaTruot => "cửa trượt", LoaiCua.CuaDi1Canh => "cửa đi 1 cánh", LoaiCua.CuaDi2Canh => "cửa đi 2 cánh",
            LoaiCua.CuaThoatHiem => "cửa thoát hiểm", LoaiCua.CuaSo => "cửa sổ", LoaiCua.Louver => "louver", _ => "cửa trời",
        };
    }
}
