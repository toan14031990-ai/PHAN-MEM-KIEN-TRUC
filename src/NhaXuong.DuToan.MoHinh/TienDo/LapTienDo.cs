using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.LapDuToan;

namespace NhaXuong.DuToan.MoHinh.TienDo
{
    public enum KieuNoi { KetThucBatDau, BatDauBatDau, KetThucKetThuc }

    /// <summary>Ràng buộc với một việc trước. <see cref="TyLe"/> khác null: độ trễ bắt đầu = tỷ lệ × số ngày của việc trước.</summary>
    public sealed class LienKet
    {
        public CongViecTienDo Truoc { get; set; } = null!;
        public KieuNoi Kieu { get; set; }
        public int Tre { get; set; }
        public double? TyLe { get; set; }
        public int TreTinh => TyLe is double t ? Math.Min(Truoc.SoNgay, Math.Max(1, (int)Math.Round(t * Truoc.SoNgay, MidpointRounding.AwayFromZero))) : Tre;
    }

    public sealed class CongViecTienDo
    {
        public int Stt { get; set; }
        public string Ma { get; set; } = "";
        public int? Tang { get; set; }
        public string Ten { get; set; } = "";
        public CauHinhTienDo.CongViecCh Ch { get; set; } = null!;
        public string DonVi { get; set; } = "";
        public double KhoiLuong { get; set; }
        /// <summary>Tổng công theo định mức (chưa chia hệ số năng suất).</summary>
        public double Cong { get; set; }
        /// <summary>Tổng ca của máy chính theo định mức.</summary>
        public double CaMay { get; set; }
        public int SoTo { get; set; } = 1;
        public int SoMay { get; set; }
        public int SoNgay { get; set; } = 1;
        /// <summary>Thứ tự ngày làm việc, đếm từ 1 = ngày khởi công.</summary>
        public int BatDau { get; set; }
        public int KetThuc => BatDau + SoNgay - 1;
        public int KetThucMuonNhat { get; set; }
        public int DuTru => KetThucMuonNhat - KetThuc;
        public bool Gang => DuTru <= 0;
        public int Nguoi => SoTo * Ch.NguoiMoiTo;
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public List<LienKet> LienKet { get; } = new();

        public IEnumerable<(string Ten, int SoLuong)> May()
        {
            if (Ch.MayChinh != null && SoMay > 0) yield return (Ch.MayChinh.Ten, SoMay);
            foreach (var m in Ch.MayKem) yield return (m.Ten, m.SoLuong);
        }
    }

    /// <summary>Dòng khối lượng của dự toán được xếp vào công việc nào, bao nhiêu công.</summary>
    public sealed class XepKhoiLuong
    {
        public DongDuToan Dong { get; set; } = null!;
        public CongViecTienDo CongViec { get; set; } = null!;
        public double KhoiLuong { get; set; }
        public double Cong { get; set; }
        /// <summary>Định mức không có nhân công: công lấy theo giả thiết của cấu hình.</summary>
        public bool CongGiaThiet { get; set; }
    }

    public sealed class KetQuaTienDo
    {
        public CauHinhTienDo CauHinh { get; set; } = null!;
        public string TenCongTrinh { get; set; } = "";
        public string DiaDiem { get; set; } = "";
        public DateTime KhoiCong { get; set; }
        public DateTime HoanThanh => CongViec.Max(c => c.NgayKetThuc);
        public int SoNgayLamViec => CongViec.Max(c => c.KetThuc);
        public int SoNgayLich => (HoanThanh - KhoiCong).Days + 1;
        public List<CongViecTienDo> CongViec { get; } = new();
        public List<XepKhoiLuong> KhoiLuong { get; } = new();
        public List<(DateTime Ngay, string Ten)> NgayNghi { get; set; } = new();
        public List<string> CanhBao { get; } = new();
        /// <summary>Câu chưa có bản dịch khi xuất song ngữ.</summary>
        public SortedSet<string> ThieuDich { get; } = new(StringComparer.Ordinal);
        public LichLamViec Lich { get; set; } = null!;

        public int NhanLucNgay(DateTime d) => !Lich.LamViec(d) ? 0 : CongViec.Where(c => !c.Ch.TaiXuong && c.NgayBatDau <= d && d <= c.NgayKetThuc).Sum(c => c.Nguoi);
        public int NhanLucCaoNhat => Enumerable.Range(0, SoNgayLich).Max(i => NhanLucNgay(KhoiCong.AddDays(i)));
    }

    /// <summary>Đổi thứ tự ngày làm việc ra ngày lịch, bỏ chủ nhật (nếu nghỉ) và ngày lễ.</summary>
    public sealed class LichLamViec
    {
        private readonly HashSet<DateTime> _nghi;
        private readonly bool _chuNhat;
        private readonly List<DateTime> _ngay = new();
        private DateTime _tiep;

        public LichLamViec(DateTime khoiCong, bool lamChuNhat, IEnumerable<DateTime> nghi)
        {
            _nghi = new HashSet<DateTime>(nghi);
            _chuNhat = lamChuNhat;
            _tiep = khoiCong.Date;
        }

        public bool LamViec(DateTime d) => (_chuNhat || d.DayOfWeek != DayOfWeek.Sunday) && !_nghi.Contains(d.Date);

        public DateTime Ngay(int thuTu)
        {
            while (_ngay.Count < thuTu)
            {
                if (LamViec(_tiep)) _ngay.Add(_tiep);
                _tiep = _tiep.AddDays(1);
            }
            return _ngay[thuTu - 1];
        }
    }

    /// <summary>
    /// Lập tiến độ từ dự toán của cùng mô hình: gom dòng khối lượng vào công việc theo trình tự thi công, số ngày = công (hoặc ca máy) chia cho tổ đội (máy),
    /// rồi tính sớm nhất, muộn nhất theo đường găng.
    /// </summary>
    public static class LapTienDo
    {
        private static readonly Regex RxTang = new(@"-T(\d+)-|[Tt]ầng (\d+)(?:→(\d+))?", RegexOptions.Compiled);

        public static KetQuaTienDo Lap(MoHinhDaDung m, KetQuaDuToan duToan, DateTime khoiCong, CauHinhTienDo? cauHinh = null)
        {
            var ch = cauHinh ?? CauHinhTienDo.MacDinh();
            foreach (var g in ch.GiaiDoan) g.Ten = m.CongTrinh.ChuTheoNha(g.Ten);
            var kq = new KetQuaTienDo { CauHinh = ch, TenCongTrinh = duToan.TenCongTrinh, DiaDiem = duToan.DiaDiem };
            int tangXuong = m.CongTrinh.KhoiNha.NhieuTang is { SoTang: >= 2 } nt ? nt.SoTang : 1;
            int soTang = Math.Max(tangXuong, m.CongTrinh.KhoiVanPhong?.SoTang ?? 1);
            bool khungBtct = m.CongTrinh.KhoiNha.LoaiKhung == LoaiKhung.Btct;
            double nen = m.BuocCot.Sum() * m.CongTrinh.KhoiNha.Nhip.Sum() / 1e6;

            bool Du(string? dk) => dk switch
            {
                null => true,
                "khungBtct" => khungBtct,
                "khungBtctHoacXuong1Tang" => khungBtct || tangXuong == 1,
                "btctNhieuTang" => khungBtct && tangXuong > 1,
                _ => !(khungBtct && tangXuong > 1),
            };
            var dsViec = ch.CongViec.Where(c => Du(c.ChiKhi)).Select(c => Du("btctNhieuTang") ? c.ChoBtctNhieuTang() : c).ToList();
            XepDong(kq, duToan, ch, dsViec, soTang);
            var viec = kq.CongViec.ToDictionary(c => (c.Ma, c.Tang ?? 0));
            double vach = duToan.Dong.Where(d => d.KhoiLuong.HangMuc == BocKhoiLuong.HangMucKt.Vach).Sum(d => d.KhoiLuong.KhoiLuong * (d.KhoiLuong.DonVi == "100m2" ? 100 : 1));
            foreach (var c in dsViec.Where(c => c.KhongKhoiLuong))
            {
                // Đã có dòng khối lượng (sân đường bóc từ mặt bằng tổng thể) thì không ước theo diện tích nền nữa.
                if (viec.ContainsKey((c.Ma, 0))) continue;
                if (c.TheoViec != null)
                {
                    foreach (var g in kq.CongViec.Where(v => v.Ma == c.TheoViec && v.Tang != null).ToList())
                        kq.CongViec.Add(viec[(c.Ma, g.Tang!.Value)] = new CongViecTienDo { Ma = c.Ma, Tang = g.Tang, Ch = c, Ten = TenViec(c, g.Tang, soTang) });
                    continue;
                }
                double cong = c.CongTheoM2San * nen * tangXuong + c.CongTheoM2Nen * nen + c.CongTheoM2Vach * vach;
                if (c.Ngay == null && cong <= 0) continue;
                var v = new CongViecTienDo { Ma = c.Ma, Ch = c, Ten = TenViec(c, null, soTang), Cong = Math.Round(cong, 1) };
                kq.CongViec.Add(v);
                viec[(c.Ma, 0)] = v;
            }

            // Thứ tự trên bảng: theo cấu hình trong từng giai đoạn, việc chia tầng xếp liền theo tầng.
            var thuTu = ch.CongViec.Select((c, i) => (c.Ma, i)).ToDictionary(x => x.Ma, x => x.i);
            var gd = ch.GiaiDoan.Select((g, i) => (g.Ma, i)).ToDictionary(x => x.Ma, x => x.i);
            double nhan = ch.SoMayToiDaTheoM2 > 0 ? Math.Min(3, Math.Max(1, Math.Ceiling(nen / ch.SoMayToiDaTheoM2 - 0.2))) : 1;
            foreach (var v in kq.CongViec) DatToDoi(v, (int)nhan);
            foreach (var v in kq.CongViec) NoiViecTruoc(v, viec, ch, soTang, Du);
            TinhSomNhat(kq.CongViec);
            TinhMuonNhat(kq.CongViec);
            var sap = kq.CongViec.OrderBy(v => gd[v.Ch.GiaiDoan]).ThenBy(v => v.BatDau).ThenBy(v => thuTu[v.Ma]).ThenBy(v => v.Tang ?? 0).ToList();
            kq.CongViec.Clear();
            kq.CongViec.AddRange(sap);
            for (int i = 0; i < sap.Count; i++) sap[i].Stt = i + 1;

            // Đổi ra ngày lịch.
            kq.NgayNghi = ch.NgayNghi(khoiCong.Year, 5);
            kq.Lich = new LichLamViec(khoiCong, ch.LamChuNhat, kq.NgayNghi.Select(n => n.Ngay));
            kq.KhoiCong = kq.Lich.Ngay(1);
            if (kq.KhoiCong != khoiCong.Date) kq.CanhBao.Add($"Ngày {khoiCong:dd/MM/yyyy} là ngày nghỉ, khởi công lấy {kq.KhoiCong:dd/MM/yyyy}.");
            foreach (var v in sap) { v.NgayBatDau = kq.Lich.Ngay(v.BatDau); v.NgayKetThuc = kq.Lich.Ngay(v.KetThuc); }
            int namCuoi = ch.MungMotTet.Count == 0 ? 0 : ch.MungMotTet.Max(s => int.Parse(s.Substring(0, 4)));
            if (kq.HoanThanh.Year > namCuoi) kq.CanhBao.Add($"Lịch nghỉ Tết mới khai đến năm {namCuoi}, bổ sung mungMotTet trong {CauHinhTienDo.TenTep}.");
            return kq;
        }

        private static string TenViec(CauHinhTienDo.CongViecCh c, int? tang, int soTang) =>
            tang is int t ? (t > soTang ? c.Ten.Replace("tầng {tang}", "mái") : c.Ten).Replace("{tang}", t.ToString()) : c.Ten.Replace(" tầng {tang}", "").Replace("{tang}", "");

        private static bool Khop(string? mau, string s) => mau == null || Regex.IsMatch(s, mau, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>Chia từng dòng diễn giải của dự toán vào công việc đầu tiên khớp trong cấu hình, theo tầng nếu công việc chia tầng.</summary>
        private static void XepDong(KetQuaTienDo kq, KetQuaDuToan duToan, CauHinhTienDo ch, List<CauHinhTienDo.CongViecCh> dsViec, int soTang)
        {
            var gom = new Dictionary<(string Ma, int Tang), CongViecTienDo>();
            var klc = new Dictionary<CongViecTienDo, List<(string DonVi, double Kl)>>();
            foreach (var d in duToan.Dong)
            {
                double tong = d.KhoiLuong.KhoiLuong;
                var nc = d.HaoPhi.Where(h => h.HaoPhi.Loai == LoaiHaoPhi.NC && !h.HaoPhi.LaPhanTram).ToList();
                bool giaThiet = nc.Count == 0;
                double congDong = giaThiet
                    ? tong * (ch.CongThieuDinhMuc.FirstOrDefault(c => Khop(c.Mau, d.KhoiLuong.MoTa))?.Cong ?? 0)
                    : d.KhoiLuongDm * nc.Sum(h => h.HaoPhi.HaoPhi);
                var phan = new Dictionary<(CauHinhTienDo.CongViecCh C, int Tang), double>();
                // Dòng sân đường có tên giống việc trong nhà (cấp phối đá dăm, lát gạch…): chỉ xếp vào việc khai đúng hạng mục đó, không có thì mới xếp theo mô tả.
                var ung = dsViec.Where(v => d.KhoiLuong.HangMuc == BocKhoiLuong.HangMucKt.SanDuong && v.Chon.Any(x => x.HangMuc != null && Khop(x.HangMuc, d.KhoiLuong.HangMuc))).ToList();
                if (ung.Count == 0) ung = dsViec;
                foreach (var g in d.KhoiLuong.DienGiai)
                {
                    CauHinhTienDo.ChonDong? chon = null;
                    var c = ung.FirstOrDefault(v => (chon = v.Chon.FirstOrDefault(x => Khop(x.HangMuc, d.KhoiLuong.HangMuc) && Khop(x.Mau, d.KhoiLuong.MoTa) && Khop(x.DienGiai, g.NoiDung))) != null);
                    if (c == null || chon == null) { kq.CanhBao.Add($"Chưa có công việc cho dòng '{d.KhoiLuong.MoTa}'."); break; }
                    void Cong(int t, double v) { phan.TryGetValue((c, t), out var cu); phan[(c, t)] = cu + v; }
                    if (!c.TheoTang || soTang < 2) { Cong(0, g.GiaTri); continue; }
                    if (chon.Mai) { Cong(soTang + 1, g.GiaTri); continue; }
                    int tu = Math.Min(c.TuTang, soTang);
                    var mt = RxTang.Match(g.NoiDung);
                    if (mt.Success)
                    {
                        var s = mt.Groups[3].Success ? mt.Groups[3].Value : mt.Groups[1].Success ? mt.Groups[1].Value : mt.Groups[2].Value;
                        Cong(Math.Max(tu, Math.Min(soTang, int.Parse(s))), g.GiaTri);
                    }
                    else for (int t = tu; t <= soTang; t++) Cong(t, g.GiaTri / (soTang - tu + 1));
                }
                foreach (var p in phan.Where(p => p.Value > 1e-9))
                {
                    var khoa = (p.Key.C.Ma, p.Key.Tang);
                    if (!gom.TryGetValue(khoa, out var v))
                    {
                        int? tang = p.Key.Tang > 0 ? p.Key.Tang : null;
                        gom[khoa] = v = new CongViecTienDo { Ma = p.Key.C.Ma, Tang = tang, Ch = p.Key.C, Ten = TenViec(p.Key.C, tang, soTang) };
                        kq.CongViec.Add(v);
                        klc[v] = new();
                    }
                    double tl = p.Value / tong;
                    v.Cong += congDong * tl;
                    if (p.Key.C.MayChinh is { } may) v.CaMay += tl * d.KhoiLuongDm * d.HaoPhi.Where(h => h.HaoPhi.Loai == LoaiHaoPhi.M && h.HaoPhi.Ma == may.Ma).Sum(h => h.HaoPhi.HaoPhi);
                    if (Khop(p.Key.C.KlChinh, d.KhoiLuong.MoTa)) klc[v].Add((d.KhoiLuong.DonVi, p.Value));
                    kq.KhoiLuong.Add(new XepKhoiLuong { Dong = d, CongViec = v, KhoiLuong = p.Value, Cong = congDong * tl, CongGiaThiet = giaThiet });
                }
            }
            foreach (var v in kq.CongViec)
            {
                v.Cong = Math.Round(v.Cong, 1); v.CaMay = Math.Round(v.CaMay, 2);
                // Chỉ hiện khối lượng khi các dòng cùng đơn vị; không thì bảng ghi số công.
                var dv = klc[v].Select(x => x.DonVi).Distinct().ToList();
                if (dv.Count == 1) { v.DonVi = dv[0]; v.KhoiLuong = Math.Round(klc[v].Sum(x => x.Kl), 2); }
            }
            foreach (var v in kq.CongViec.Where(v => v.Ma == "KHAC"))
                kq.CanhBao.Add("Dòng chưa xếp vào trình tự, tạm để ở \"Công việc khác\": " + string.Join("; ", kq.KhoiLuong.Where(k => k.CongViec == v).Select(k => k.Dong.KhoiLuong.MoTa)) + ".");
        }

        /// <summary>Số ngày theo công và ca máy với số tổ, số máy đã chọn.</summary>
        public static int TinhSoNgay(double cong, int nguoi, double ca, int may, double heSo)
        {
            double a = nguoi > 0 ? cong / (nguoi * heSo) : 0, b = may > 0 ? ca / (may * heSo) : 0;
            return Math.Max(1, (int)Math.Ceiling(Math.Round(Math.Max(a, b), 6)));
        }

        /// <summary>Chọn số máy, số tổ ít nhất để đạt số ngày mục tiêu, không vượt mức tối đa.</summary>
        private static void DatToDoi(CongViecTienDo v, int nhan)
        {
            var c = v.Ch;
            if (c.Ngay is int n) { v.SoNgay = n; return; }
            if (c.MayChinh != null)
            {
                v.SoMay = 1;
                while (v.SoMay < c.MayChinh.ToiDa * nhan && TinhSoNgay(0, 0, v.CaMay, v.SoMay, c.HeSoNangSuat) > c.MucTieuNgay) v.SoMay++;
            }
            int dich = Math.Max(c.MucTieuNgay, TinhSoNgay(0, 0, v.CaMay, v.SoMay, c.HeSoNangSuat));
            while (v.SoTo < c.SoToToiDa * nhan && TinhSoNgay(v.Cong, v.Nguoi, 0, 0, c.HeSoNangSuat) > dich) v.SoTo++;
            v.SoNgay = TinhSoNgay(v.Cong, v.Nguoi, v.CaMay, v.SoMay, c.HeSoNangSuat);
        }

        private static void NoiViecTruoc(CongViecTienDo v, Dictionary<(string, int), CongViecTienDo> viec, CauHinhTienDo ch, int soTang, Func<string?, bool> du)
        {
            void Them(CongViecTienDo p, KieuNoi k, int tre, double? tyLe = null)
            {
                if (p == v) return;
                var cu = v.LienKet.FirstOrDefault(x => x.Truoc == p && x.Kieu == k && x.TyLe == null && tyLe == null);
                if (cu != null) { cu.Tre = Math.Max(cu.Tre, tre); return; }
                if (v.LienKet.Any(x => x.Truoc == p && x.Kieu == k && x.TyLe == tyLe && x.Tre == tre)) return;
                v.LienKet.Add(new LienKet { Truoc = p, Kieu = k, Tre = tre, TyLe = tyLe });
            }
            var daQua = new HashSet<string>();
            // Việc trước không có trong nhà này (không cọc, không sàn tầng…) thì nối tiếp vào các việc đứng trước nó.
            void Noi(CauHinhTienDo.CongViecCh c, int? tang, bool thay = false)
            {
                foreach (var t in c.Truoc)
                {
                    if (thay && t.Tang != null) continue; // ràng buộc riêng của từng tầng, không mang sang việc khác
                    if (t.ChiTang1 && tang > 1) continue;
                    if (!du(t.ChiKhi)) continue;
                    var tc = ch.CongViec.First(x => x.Ma == t.Ma);
                    var p = Tim(tc, tang, t.Tang);
                    if (p == null) { if (t.Tang == null && daQua.Add(tc.Ma)) Noi(tc, tang, true); continue; }
                    // Việc chung cả nhà đứng sau việc chia tầng: bắt đầu theo tầng trên cùng, nhưng chỉ xong khi mọi tầng đã xong.
                    if (tang == null && t.Tang == null && p.Tang != null && t.Ss == null)
                        foreach (var q in viec.Values.Where(q => q.Ma == tc.Ma && q != p).OrderBy(q => q.Tang))
                            if (t.GoiDau != null) Them(q, KieuNoi.KetThucKetThuc, 1); else Them(q, KieuNoi.KetThucBatDau, t.Tre);
                    if (t.GoiDau is double g) { Them(p, KieuNoi.BatDauBatDau, 0, g); Them(p, KieuNoi.KetThucKetThuc, 1); }
                    else if (t.Ss is int ss) Them(p, KieuNoi.BatDauBatDau, ss);
                    else Them(p, KieuNoi.KetThucBatDau, t.Tre);
                }
            }
            CongViecTienDo? Tim(CauHinhTienDo.CongViecCh tc, int? tang, string? kieu)
            {
                if (viec.TryGetValue((tc.Ma, 0), out var chung)) return chung;
                var ds = Enumerable.Range(1, soTang + 1).Select(i => viec.TryGetValue((tc.Ma, i), out var x) ? x : null).Where(x => x != null).ToList();
                if (ds.Count == 0) return null;
                return kieu switch
                {
                    "dau" => ds[0],
                    "truoc" => tang is int t ? ds.LastOrDefault(x => x!.Tang < t) : ds[ds.Count - 1],
                    "sau" => tang is int t1 ? ds.FirstOrDefault(x => x!.Tang == t1 + 1) : null,
                    "cuoi" => ds[ds.Count - 1],
                    _ => tang is int t2 ? ds.FirstOrDefault(x => x!.Tang == t2) : ds[ds.Count - 1],
                };
            }
            Noi(v.Ch, v.Tang);
        }

        private static void TinhSomNhat(List<CongViecTienDo> ds)
        {
            var xong = new HashSet<CongViecTienDo>();
            var dang = new HashSet<CongViecTienDo>();
            void Tinh(CongViecTienDo v)
            {
                if (xong.Contains(v)) return;
                if (!dang.Add(v)) throw new FormatException($"{CauHinhTienDo.TenTep}: các việc đứng trước nhau thành vòng tròn, tại '{v.Ten}'.");
                int s = 1;
                foreach (var l in v.LienKet)
                {
                    Tinh(l.Truoc);
                    s = Math.Max(s, l.Kieu switch
                    {
                        KieuNoi.KetThucBatDau => l.Truoc.KetThuc + 1 + l.TreTinh,
                        KieuNoi.BatDauBatDau => l.Truoc.BatDau + l.TreTinh,
                        _ => l.Truoc.KetThuc + l.TreTinh - v.SoNgay + 1,
                    });
                }
                v.BatDau = s;
                xong.Add(v);
            }
            foreach (var v in ds) Tinh(v);
        }

        private static void TinhMuonNhat(List<CongViecTienDo> ds)
        {
            int cuoi = ds.Max(v => v.KetThuc);
            var sau = ds.SelectMany(v => v.LienKet.Select(l => (V: v, L: l))).ToLookup(x => x.L.Truoc);
            var xong = new HashSet<CongViecTienDo>();
            void Tinh(CongViecTienDo p)
            {
                if (!xong.Add(p)) return;
                int lf = cuoi;
                foreach (var (v, l) in sau[p])
                {
                    Tinh(v);
                    int ls = v.KetThucMuonNhat - v.SoNgay + 1;
                    lf = Math.Min(lf, l.Kieu switch
                    {
                        KieuNoi.KetThucBatDau => ls - 1 - l.TreTinh,
                        KieuNoi.BatDauBatDau => ls - l.TreTinh + p.SoNgay - 1,
                        _ => v.KetThucMuonNhat - l.TreTinh,
                    });
                }
                p.KetThucMuonNhat = lf;
            }
            foreach (var v in ds) Tinh(v);
        }
    }
}
