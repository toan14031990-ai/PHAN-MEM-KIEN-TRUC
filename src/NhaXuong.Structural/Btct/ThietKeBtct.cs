using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Một dòng bảng tổng hợp tiết diện đã chọn.</summary>
    public sealed record DongTongHop(string Nhom, string Ma, string ViTri, string TietDien, string CotThep, double HeSo, string ChiPhoi, string KetLuan);

    public sealed class KetQuaThietKeBtct
    {
        public string TenCongTrinh { get; set; } = "";
        public bool KhungBtct { get; set; }
        public BeTong Bt { get; set; } = null!;
        public BeTong BtMong { get; set; } = null!;
        public CotThep ThDoc { get; set; } = null!;
        public CotThep ThDai { get; set; } = null!;
        public CotThep ThSan { get; set; } = null!;
        public CotThep ThMong { get; set; } = null!;
        public List<ThuyetMinhCk> CauKien { get; } = new();
        public List<KetQuaMong> Mong { get; } = new();
        /// <summary>Nền tính từ các lớp đất khảo sát; null khi chưa có.</summary>
        public Core.QuyTac.KetQuaNenDat? Nen { get; set; }
        /// <summary>Thuyết minh chân cột thép (bản đế, bu lông neo).</summary>
        public List<ThuyetMinhCk> ChanCot { get; } = new();
        internal bool ChanCotKhongDat { get; set; }
        /// <summary>Chiều sâu đáy móng tự hạ để đủ chỗ chôn bu lông neo, mm; null khi không phải hạ.</summary>
        public double? ChieuSauMongTuDong { get; set; }
        public List<DongTongHop> Bang { get; } = new();
        public List<string> NhatKy { get; } = new();
        public List<string> CanhBao { get; } = new();
        public List<string> GiaThiet { get; } = new();
        /// <summary>Tiết diện đã chọn theo nhóm (b × h, mm) – ghi vào ketCau của mô hình.</summary>
        public Dictionary<string, (double B, double H)> TietDien { get; } = new();
        public double SanDay { get; set; }
        /// <summary>Cốt thép đã chọn theo nhóm (khoá cotBien, cotGiua, cotHoi, cotVanPhong, keo, damVanPhong) – ghi vào ketCau.cotThep.</summary>
        public Dictionary<string, BoTriThepKhaiBao> CotThep { get; } = new();
        /// <summary>Thép sàn văn phòng: lớp dưới (ô bất lợi), thép gối lớp trên (lớn nhất).</summary>
        public ThepLuoiKhaiBao? ThepSanDuoi { get; set; }
        public ThepLuoiKhaiBao? ThepSanTren { get; set; }
        /// <summary>Xưởng nhiều tầng: chiều dày, thép dưới, thép gối của sàn các tầng.</summary>
        public double SanXuongDay { get; set; }
        public ThepLuoiKhaiBao? ThepSanXuongDuoi { get; set; }
        public ThepLuoiKhaiBao? ThepSanXuongTren { get; set; }
        public static string KhoaNhom(string nhom) => char.ToLowerInvariant(nhom[0]) + nhom.Substring(1);
        public int SoVongLap { get; set; }
        public bool HoiTu { get; set; }
        /// <summary>Tên nhóm không đạt kèm lý do.</summary>
        public IEnumerable<string> KhongDat => Bang.Where(b => b.KetLuan != "ĐẠT").Select(b => (b.Nhom == "" || b.Ma.StartsWith(b.Nhom, StringComparison.OrdinalIgnoreCase) ? b.Ma : $"{b.Nhom} {b.Ma}") + (b.ChiPhoi == "" ? "" : $" ({b.ChiPhoi})"));
        public bool Dat => CauKien.All(c => c.Dat) && Mong.All(m => m.Tm.Dat) && !ChanCotKhongDat && ChanCot.All(c => c.Dat);
    }

    /// <summary>Cặp nội lực tính toán tại một tiết diện cột: N (kN, nén dương), M (kNm), phần dài hạn NL, ML; nguồn (khung, phần tử, vị trí, tổ hợp).</summary>
    internal sealed record CapNoiLuc(string Khung, string PhanTu, double X, double N, double M, double V, double NL, double ML, string ToHop, string Loai);

    /// <summary>Thiết kế kết cấu BTCT (cột, dầm, sàn) và móng từ nội lực của bộ giải khung (mốc 6), tự chọn tiết diện,
    /// lặp giải lại khung đến khi tiết diện ổn định, ghi tiết diện vào mô hình (mục ketCau).</summary>
    public sealed partial class ThietKeBtct
    {
        private readonly CongTrinh _ct;
        private readonly QuyTacThietKe _qt;
        private readonly QuyTacKienTruc _qkt;
        private readonly QuyTacKetCau _qkc;
        private readonly CauHinhTaiTrong _chTai;
        private readonly KhaiBaoTaiTrong _kbTai;
        private readonly CauHinhNoiLuc _chNl;
        private readonly KhaiBaoNoiLuc _kbNl;
        private readonly CauHinhBtct _ch;
        private readonly KhaiBaoBtct _kb;

        internal MoHinhDaDung M = null!;
        internal LapTaiTrong Lap = null!;
        internal KetQuaTaiTrong KqTai = null!;
        internal readonly List<(string Ten, SoDoKhung K, GiaiKhung G, PhanTichNoiLuc? P)> Khung = new();
        internal HashSet<string> CaseTT = new();
        internal KetQuaThietKeBtct Kq = new();
        private BeTong Bt => Kq.Bt;
        private CotThep ThDoc => Kq.ThDoc;
        private CotThep ThDai => Kq.ThDai;

        public ThietKeBtct(CongTrinh ct, CauHinhBtct? ch = null, KhaiBaoBtct? kb = null, QuyTacThietKe? qt = null, QuyTacKienTruc? qkt = null, QuyTacKetCau? qkc = null,
            CauHinhTaiTrong? chTai = null, KhaiBaoTaiTrong? kbTai = null, CauHinhNoiLuc? chNl = null, KhaiBaoNoiLuc? kbNl = null)
        {
            _ct = ct; _ch = ch ?? CauHinhBtct.MacDinh(); _kb = kb ?? new KhaiBaoBtct();
            _qt = qt ?? QuyTacThietKe.MacDinh(); _qkt = qkt ?? QuyTacKienTruc.MacDinh(); _qkc = qkc ?? QuyTacKetCau.MacDinh();
            _chTai = chTai ?? CauHinhTaiTrong.MacDinh(); _kbTai = kbTai ?? new KhaiBaoTaiTrong(); _chNl = chNl ?? CauHinhNoiLuc.MacDinh(); _kbNl = kbNl ?? new KhaiBaoNoiLuc();
        }

        private bool LaBtct => _ct.KhoiNha.LoaiKhung != LoaiKhung.ThepTienChe;

        // ───────────────────────────── chạy ─────────────────────────────

        /// <summary>Thiết kế. Khi móng quá nông để chôn bu lông neo chân cột thép mà người dùng không ấn định chiều sâu, tự hạ đáy móng rồi thiết kế lại.</summary>
        public KetQuaThietKeBtct Chay()
        {
            if (_ct.KetCau?.TuChon is { } cuTuChon) { cuTuChon.ChieuSauMong = null; if (LaBtct) cuTuChon.NocGio = null; if (LaBtct) cuTuChon.ChanMai = null; }
            var kq = ChayMotLan();
            if (_sauMongCan is not double sau || _ct.KetCau?.DiaChat?.ChieuSauChonMong != null) return kq;
            double cu = -M.KetCau.ZDayMong;
            ((_ct.KetCau ??= new KetCauKhaiBao()).TuChon ??= new TuChonKhaiBao()).ChieuSauMong = sau;
            kq = ChayMotLan();
            kq.ChieuSauMongTuDong = sau;
            kq.NhatKy.Add($"Đáy móng sâu {Dd.S(cu / 1000)} m không đủ chỗ chôn bu lông neo chân cột: tự hạ xuống {Dd.S(sau / 1000)} m và thiết kế lại chân cột, móng.");
            kq.CanhBao.Add($"Đáy móng tự hạ từ {Dd.S(cu / 1000)} m xuống {Dd.S(sau / 1000)} m để đủ chiều sâu chôn bu lông neo chân cột. Kỹ sư đối chiếu với địa chất, mực nước ngầm; muốn giữ chiều sâu khác thì nhập ở mục địa chất.");
            return kq;
        }

        private KetQuaThietKeBtct ChayMotLan()
        {
            _sauMongCan = null;
            Kq = new KetQuaThietKeBtct { KhungBtct = LaBtct, TenCongTrinh = _ct.ThongTin?.Ten ?? "" };
            string capKhung = _kb.CapBeTong ?? (string.IsNullOrEmpty(_ch.VatLieu.CapBeTongKhung) ? _qkc.Thep.CapBeTong : _ch.VatLieu.CapBeTongKhung);
            Kq.Bt = _ch.LayBeTong(capKhung);
            Kq.BtMong = _ch.LayBeTong(_kb.CapBeTongMong ?? _ch.VatLieu.CapBeTongMong);
            Kq.ThDoc = _ch.LayThep(_kb.ThepDoc ?? _ch.VatLieu.ThepDoc);
            Kq.ThDai = _ch.LayThep(_kb.ThepDai ?? _ch.VatLieu.ThepDai);
            Kq.ThSan = _ch.LayThep(_ch.VatLieu.ThepSan);
            Kq.ThMong = _ch.LayThep(_ch.VatLieu.ThepMong);
            if (Math.Abs(Kq.Bt.Eb - _qkc.Thep.EBetong) > 1)
                Kq.CanhBao.Add($"Cấp bê tông thiết kế {Kq.Bt.Cap} (Eb = {Dd.S(Kq.Bt.Eb, "0")} MPa) khác E bê tông dùng trong bộ giải ({Dd.S(_qkc.Thep.EBetong, "0")} MPa, ket_cau.json): đổi đồng thời hai nơi để độ cứng khung khớp vật liệu.");
            Kq.GiaThiet.Add($"Vật liệu: khung, dầm, sàn bê tông {Kq.Bt.Cap}; móng {Kq.BtMong.Cap}; thép dọc {Kq.ThDoc.Mac}, đai {Kq.ThDai.Mac}, sàn {Kq.ThSan.Mac}, móng {Kq.ThMong.Mac}. γb1 = {Dd.S(_ch.GammaB1)} ({_ch.NguonGammaB1}).");

            int nMax = _kb.SoVongLap ?? 5;
            var truoc = new Dictionary<string, (double, double)>(); double sanTruoc = 0, sanXuongTruoc = 0;
            for (int vong = 1; vong <= nMax; vong++)
            {
                PhanTich();
                if (vong == 1 && LaBtct && TangCoThepTrenMai()) PhanTich();
                Kq.SoVongLap = vong;
                if (!LaBtct && M.KetCau.SanVanPhong.Count == 0) { Kq.HoiTu = true; break; }
                var moi = ChonTietDien(false);
                string mt = string.Join("; ", moi.TD.Select(kv => $"{kv.Key} {kv.Value.B:0}×{kv.Value.H:0}")) + (moi.San > 0 ? $"; sàn {moi.San:0}" : "") + (moi.SanXuong > 0 ? $"; sàn tầng {moi.SanXuong:0}" : "");
                // Khung nhiều tầng siêu tĩnh bậc cao: độ cứng đổi thì mô men dồn qua lại giữa cột và dầm, tiết diện có thể đảo qua lại; từ vòng 3 chỉ cho tăng.
                if (CoSanXuong && vong >= 3)
                    foreach (var nhom in moi.TD.Keys.ToList())
                        if (truoc.TryGetValue(nhom, out var cu) && cu.Item1 * cu.Item2 > moi.TD[nhom].B * moi.TD[nhom].H) moi.TD[nhom] = cu;
                bool giong = moi.TD.Count == truoc.Count && moi.TD.All(kv => truoc.TryGetValue(kv.Key, out var t) && t == kv.Value) && Math.Abs(moi.San - sanTruoc) < 1e-6 && Math.Abs(moi.SanXuong - sanXuongTruoc) < 1e-6;
                Kq.NhatKy.Add($"Vòng {vong}: giải {Khung.Count} khung với tiết diện hiện tại → chọn: {mt}{(giong ? " (không đổi – hội tụ)" : "")}");
                if (giong) { Kq.HoiTu = true; break; }
                ApDung(moi.TD, moi.San, moi.SanXuong);
                truoc = moi.TD; sanTruoc = moi.San; sanXuongTruoc = moi.SanXuong;
                if (vong == nMax) { PhanTich(); Kq.CanhBao.Add($"Chưa hội tụ sau {nMax} vòng: thiết kế cuối dùng nội lực giải lại với tiết diện vòng {nMax}, kỹ sư kiểm tra."); }
            }
            ChonTietDien(true);
            ApDung(Kq.TietDien, Kq.SanDay, Kq.SanXuongDay);
            ThietKeMong();
            KiemTraNocGio();
            KiemTraChanMai();
            return Kq;
        }

        /// <summary>Nóc gió bằng thép đặt trên khung BTCT: ghép kết quả của <see cref="ThietKeThep.ThietKeNocGio"/> (nhà khung thép đã có trong thuyết minh thép).</summary>
        private void KiemTraNocGio()
        {
            if (!LaBtct || M.KetCau.NocGio.Count == 0) return;
            var c = CauHinh.CauHinhThietKeThep.MacDinh();
            var phu = ChonXaGoMai(c);
            phu.GhiVaoMoHinh(_ct);
            if (phu.XaGo!.KhoangCach is double kcXg) M.KetCau.KhoangCachXaGoMai = kcXg;
            // Dầm mái vừa chọn có thể hẹp hơn lúc tăng cỡ ở vòng đầu (bê tông quanh bu lông): xét lại lần cuối
            var (ds, tang) = new ThietKeThep.ThietKeNocGio(c).TuChon(M, KqTai, Lap);
            phu.NocGioTang = tang; phu.GhiTuChon(_ct);
            foreach (var p in new[] { phu.XaGo }.Concat(ds))
                ThemCauKienThep(p, p == phu.XaGo ? "Xà gồ mái" : "Nóc gió", p == phu.XaGo ? "mái" : "nóc mái");
        }

        /// <summary>Mái nóc dùng cùng loại xà gồ với mái chính: chọn xà gồ mái theo tải trước, như nhà khung thép.</summary>
        private ThietKeThep.KetQuaPhu ChonXaGoMai(CauHinhThietKeThep c)
        {
            var phu = new ThietKeThep.KetQuaPhu { XaGo = new ThietKeThep.ThietKePhu(c).XaGo(M, KqTai, Lap, true) };
            M.KetCau.XaGoMai = phu.XaGo.Td!;
            foreach (var n in M.KetCau.NocGio) n.XaGoMai = phu.XaGo.Td!;
            return phu;
        }

        /// <summary>Khung BTCT: tăng cỡ nóc gió, trụ tường chắn mái theo tải trước khi thiết kế khung; trả về true khi mô hình đổi.</summary>
        private bool TangCoThepTrenMai()
        {
            if (M.KetCau.NocGio.Count == 0 && M.KetCau.ChanMai == null) return false;
            var c = CauHinhThietKeThep.MacDinh(); var hien = M.KetCau.XaGoMai;
            var phu = M.KetCau.NocGio.Count > 0 ? ChonXaGoMai(c) : new ThietKeThep.KetQuaPhu();
            new ThietKeThep.ThietKePhu(c).NocGioVaChanMai(phu, M, KqTai, Lap, true);
            M.KetCau.XaGoMai = hien; foreach (var n in M.KetCau.NocGio) n.XaGoMai = hien;
            return phu.GhiTuChon(_ct);
        }

        /// <summary>Trụ, chân trụ và xà gồ thép của tường chắn mái đặt trên khung BTCT.</summary>
        private void KiemTraChanMai()
        {
            if (!LaBtct || M.KetCau.ChanMai == null) return;
            foreach (var p in new ThietKeThep.ThietKeChanMai(CauHinh.CauHinhThietKeThep.MacDinh()).ThietKe(M, KqTai)) ThemCauKienThep(p, "Tường chắn mái", "đỉnh tường bao");
        }

        /// <summary>Đưa kết quả kiểm tra một cấu kiện thép phụ vào thuyết minh BTCT.</summary>
        private void ThemCauKienThep(ThietKeThep.KetQuaCauKienPhu p, string nhom, string viTri)
        {
            var tm = new ThuyetMinhCk { Ma = p.Ten, Ten = p.Ten, Nhom = nhom, CotThep = "–", TietDien = p.TietDien, ViTri = viTri };
            foreach (var s in p.SoLieu) tm.Viet(s);
            foreach (var k in p.Muc) tm.Kiem(k.Ten, k.CongThuc + (k.ToHop == "" ? "" : $" ({k.ToHop})"), k.GiaTri, k.GioiHan, k.DonVi, "TCVN 5575:2024");
            if (p.GhiChu != "") tm.CB(p.GhiChu);
            var lon = p.Muc.OrderByDescending(k => k.HeSo).First(); tm.NoiLucChiPhoi = lon.Ten;
            Kq.CauKien.Add(tm);
        }

        /// <summary>Dựng mô hình, tải, sơ đồ tính và giải mọi khung ngang với tiết diện đang có trong mô hình.</summary>
        internal void PhanTich()
        {
            var dung = DungMoHinh.Dung(_ct, _qt, _qkt, _qkc);
            if (!dung.ThanhCong) throw new ArgumentException("Dữ liệu mô hình có lỗi: " + string.Join("; ", dung.ThongBao.Where(t => t.MucDo == Core.KiemTra.MucDo.Loi)));
            M = dung.MoHinh!;
            Lap = new LapTaiTrong(M, _chTai, _kbTai);
            KqTai = Lap.Lap();
            if (KqTai.ThongBao.CoLoi) throw new ArgumentException("Khai báo tải có lỗi: " + string.Join("; ", KqTai.ThongBao.Where(t => t.MucDo == Core.KiemTra.MucDo.Loi)));
            CaseTT = new HashSet<string>(KqTai.TruongHop.Where(t => t.Loai == LoaiTacDong.ThuongXuyen).Select(t => t.Ma));
            var dsd = new DungSoDoTinh(Lap, _chNl, _kbNl);
            Khung.Clear();
            foreach (var ten in dsd.TenKhung)
            {
                var k = dsd.Dung(ten);
                if (LaBtct)
                {
                    var p = new PhanTichNoiLuc(k, _chNl.PhanTich.BuocDiemBieuDo);
                    Khung.Add((ten, k, p.Giai, p));
                }
                else
                {
                    bool coVp = k.PhanTu.Any(x => x.Loai is "DamSan" or "CotVanPhong");
                    if (coVp) { var p = new PhanTichNoiLuc(k, _chNl.PhanTich.BuocDiemBieuDo); Khung.Add((ten, k, p.Giai, p)); }
                    else Khung.Add((ten, k, GiaiKhung.Giai(k.SoDo), null));
                }
            }
        }

        private (double B, double H) TdHienTai(string nhom)
        {
            var kc = M.KetCau;
            TietDienKc t = nhom switch
            {
                "CotBien" => kc.CotBien, "CotGiua" => kc.CotGiua, "CotHoi" => kc.CotHoi, "Keo" => kc.Keo, "CotVanPhong" => kc.CotVanPhong,
                "DamChinhSan" => kc.DamChinhSan, "DamPhuSan" => kc.DamPhuSan,
                "DamVanPhong" => kc.DamVanPhong.FirstOrDefault()?.TietDien ?? new TietDienKc { B = 220, H = 400 },
                _ => throw new ArgumentException(nhom),
            };
            return (t.B, t.H);
        }

        /// <summary>Ghi tiết diện đã chọn vào mô hình (ketCau.cotBien/cotGiua/cotHoi/keo, ketCau.vanPhong) – Core dựng lại kết cấu từ đó.</summary>
        internal void ApDung(Dictionary<string, (double B, double H)> td, double sanDay, double sanXuongDay)
        {
            var kb = _ct.KetCau ??= new KetCauKhaiBao();
            foreach (var kv in td)
            {
                var t = new TietDienIKhaiBao { B = kv.Value.B, H = kv.Value.H };
                switch (kv.Key)
                {
                    case "CotBien": kb.CotBien = t; break;
                    case "CotGiua": kb.CotGiua = t; break;
                    case "CotHoi": kb.CotHoi = t; break;
                    case "Keo": kb.Keo = t; break;
                    case "DamChinhSan": (kb.SanXuong ??= new SanXuongKetCauKhaiBao()).DamChinh = t; break;
                    case "DamPhuSan": (kb.SanXuong ??= new SanXuongKetCauKhaiBao()).DamPhu = t; break;
                    case "CotVanPhong": kb.VanPhong ??= new VanPhongKetCauKhaiBao(); kb.VanPhong.CotB = kv.Value.B; kb.VanPhong.CotH = kv.Value.H; break;
                    case "DamVanPhong": kb.VanPhong ??= new VanPhongKetCauKhaiBao(); kb.VanPhong.DamB = kv.Value.B; kb.VanPhong.DamH = kv.Value.H; break;
                }
            }
            if (sanXuongDay > 0) (kb.SanXuong ??= new SanXuongKetCauKhaiBao()).DaySan = sanXuongDay;
            if (sanDay > 0) { kb.VanPhong ??= new VanPhongKetCauKhaiBao(); kb.VanPhong.SanDay = sanDay; }
        }

        internal static string TenNhom(string nhom) => nhom switch
        {
            "CotBien" => "Cột biên khung", "CotGiua" => "Cột giữa khung", "CotHoi" => "Cột hồi", "Keo" => "Dầm mái (kèo BTCT)",
            "CotVanPhong" => "Cột khối văn phòng", "DamVanPhong" => "Dầm sàn khối văn phòng",
            "DamChinhSan" => "Dầm sàn chính (khung ngang)", "DamPhuSan" => "Dầm sàn phụ (dọc nhà)", _ => nhom,
        };

        /// <summary>Chọn tiết diện mọi nhóm cấu kiện BTCT (và ghi thuyết minh khi ghi = true).</summary>
        private (Dictionary<string, (double B, double H)> TD, double San, double SanXuong) ChonTietDien(bool ghi)
        {
            var td = new Dictionary<string, (double, double)>();
            if (LaBtct)
            {
                foreach (var nhom in new[] { "CotBien", "CotGiua", "CotHoi" })
                {
                    var r = ThietKeNhomCot(nhom, ghi);
                    if (r != null) td[nhom] = r.Value;
                }
                var k = ThietKeNhomDam("Keo", ghi);
                if (k != null) td["Keo"] = k.Value;
            }
            double sanXuong = 0;
            if (CoSanXuong)
            {
                sanXuong = ThietKeSanXuong(ghi);
                DungDamPhuXuong(ghi);
                foreach (var nhom in new[] { "DamChinhSan", "DamPhuSan" })
                {
                    var r = ThietKeNhomDam(nhom, ghi);
                    if (r != null) td[nhom] = r.Value;
                }
            }
            double san = 0;
            if (M.KetCau.SanVanPhong.Count > 0 && Khung.Any(x => x.P != null && x.K.PhanTu.Any(p => p.Loai == "CotVanPhong")))
            {
                var c = ThietKeNhomCot("CotVanPhong", ghi);
                if (c != null) td["CotVanPhong"] = c.Value;
                san = ThietKeSan(ghi);
                var d = ThietKeNhomDam("DamVanPhong", ghi);
                if (d != null) td["DamVanPhong"] = d.Value;
            }
            if (ghi) { foreach (var kv in td) Kq.TietDien[kv.Key] = kv.Value; Kq.SanDay = san; Kq.SanXuongDay = sanXuong; }
            return (td, san, sanXuong);
        }

        // ───────────────────────────── dữ liệu nội lực ─────────────────────────────

        private bool ThuocNhom(string nhom, SoDoKhung k, PhanTuTinh p)
        {
            switch (nhom)
            {
                case "CotBien":
                case "CotGiua":
                    if (p.Loai != "Cot") return false;
                    var ys = k.PhanTu.Where(x => x.Loai == "Cot").Select(x => x.Y0).ToList();
                    bool bien = Math.Abs(p.Y0 - ys.Min()) < 1e-6 || Math.Abs(p.Y0 - ys.Max()) < 1e-6;
                    return nhom == "CotBien" ? bien : !bien;
                case "CotHoi": return p.Loai == "CotHoi";
                case "CotVanPhong": return p.Loai == "CotVanPhong";
                case "Keo": return p.Loai == "Keo";
                case "DamChinhSan": return p.Loai == "DamSanXuong";
                case "DamVanPhong": return p.Loai == "DamSan";
            }
            return false;
        }

        /// <summary>Phần dài hạn (tĩnh tải) của nội lực theo tổ hợp tại điểm i.</summary>
        private static NoiLucTietDien PhanDaiHan(PhanTichNoiLuc p, ToHopTinh th, int i, HashSet<string> tt)
        {
            var r = new NoiLucTietDien();
            var ma = p.Giai.KetQua.Select(k => k.Ma).ToList();
            foreach (var kv in th.HeSo)
            {
                if (!tt.Contains(kv.Key)) continue;
                int c = ma.IndexOf(kv.Key);
                if (c >= 0) r += p.TheoTruongHop[c][i] * kv.Value;
            }
            return r;
        }

        /// <summary>Cặp nội lực bất lợi tại mọi điểm tính của các cột thuộc nhóm (Mmax, Mmin, Nmax, Nmin kèm nội lực tương ứng).</summary>
        private List<CapNoiLuc> CapCot(string nhom, out double lMax, out double vMax, out List<(string Khung, PhanTuTinh P)> ds)
        {
            var kq = new List<CapNoiLuc>(); lMax = 0; vMax = 0; ds = new();
            foreach (var (ten, k, _, p) in Khung)
            {
                if (p == null) continue;
                foreach (var pt in k.PhanTu.Where(x => ThuocNhom(nhom, k, x)))
                {
                    ds.Add((ten, pt));
                    lMax = Math.Max(lMax, ChieuDaiCot(k, pt));
                    for (int i = 0; i < p.Diem.Count; i++)
                    {
                        if (p.Diem[i].PhanTu != pt.Ma) continue;
                        var b = p.Bao[i];
                        vMax = Math.Max(vMax, Math.Max(Math.Abs(b.V.Max), Math.Abs(b.V.Min)));
                        void Them(GiaTriBao g, bool max, string loai)
                        {
                            int h = max ? g.ToHopMax : g.ToHopMin;
                            if (h < 0) return;
                            var nl = max ? g.TuongUngMax : g.TuongUngMin;
                            var dh = PhanDaiHan(p, p.ToHopTinhToan[h], i, CaseTT);
                            kq.Add(new CapNoiLuc(ten, pt.Ma, p.Diem[i].X, -nl.N, nl.M, nl.V, -dh.N, dh.M, p.TenToHopTinhToan(h), loai));
                        }
                        Them(b.M, true, "Mmax"); Them(b.M, false, "Mmin"); Them(b.N, false, "Nmax"); Them(b.N, true, "Nmin");
                    }
                }
            }
            return kq;
        }

        /// <summary>Chiều dài tự do của cột: xưởng nhiều tầng có dầm sàn cứng giữ cột tại mỗi tầng nên lấy đoạn dài nhất giữa hai sàn, còn lại là cả cột.</summary>
        private double ChieuDaiCot(SoDoKhung k, PhanTuTinh cot)
        {
            if (!CoSanXuong || !M.KetCau.DamSanCung || cot.Loai is not ("Cot" or "CotHoi")) return cot.ChieuDai;
            double z0 = Math.Min(cot.Z0, cot.Z1), z1 = Math.Max(cot.Z0, cot.Z1);
            var z = k.PhanTu.Where(p => p.Loai == "DamSanXuong" && cot.Y0 >= Math.Min(p.Y0, p.Y1) - 0.01 && cot.Y0 <= Math.Max(p.Y0, p.Y1) + 0.01).Select(p => p.Z0).Where(v => v > z0 + 0.01 && v < z1 - 0.01).Concat(new[] { z0, z1 }).Distinct().OrderBy(v => v).ToList();
            return z.Zip(z.Skip(1), (a, b) => b - a).Max();
        }

        private double HeSoL0(string nhom, bool trongMatPhang)
        {
            var c = _ch.ChieuDaiTinhToan;
            if (nhom == "CotVanPhong") return trongMatPhang ? c.VanPhong : c.NgoaiMatPhangVanPhong;
            if (nhom == "CotHoi") return 1.0;
            bool toanKhoi = _ct.KhoiNha.PhuongPhapThiCong.ToString() == "ToanKhoi";
            if (!trongMatPhang) return toanKhoi ? c.ToanKhoi : c.NgoaiMatPhangLapGhep;
            if (toanKhoi) return c.ToanKhoi;
            return _ct.KhoiNha.Nhip.Count > 1 ? c.LapGhepNhieuNhip : c.LapGhep1Nhip;
        }
    }
}
