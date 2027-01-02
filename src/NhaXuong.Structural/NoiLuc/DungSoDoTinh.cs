using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.NoiLuc
{
    /// <summary>Một phần tử khung (cột, kèo…) sau khi nắn hình học, kèm các thanh tính toán của nó theo thứ tự từ đầu đến cuối.</summary>
    public sealed class PhanTuTinh
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        public string MoTa { get; set; } = "";
        public double Y0 { get; set; }
        public double Z0 { get; set; }
        public double Y1 { get; set; }
        public double Z1 { get; set; }
        public double ChieuDai => Math.Sqrt((Y1 - Y0) * (Y1 - Y0) + (Z1 - Z0) * (Z1 - Z0));
        public List<int> Thanh { get; } = new();
        /// <summary>Toạ độ gốc của phần tử trong bảng tải (để ánh xạ vị trí tải): s0, s1 theo z (phần tử đứng) hoặc y.</summary>
        internal double S0Goc { get; set; }
        internal double S1Goc { get; set; }
        internal double ChieuDaiGoc { get; set; }
        internal bool Dung => Math.Abs(Y1 - Y0) < 1e-9;
        internal bool DaoChieu { get; set; }
        internal TietDienTinh TietDien { get; set; } = new();
        internal List<double> Diem { get; } = new() { 0, 1 };
        internal (double Y, double Z) Tai(double t) => (Y0 + (Y1 - Y0) * t, Z0 + (Z1 - Z0) * t);
    }

    /// <summary>Sơ đồ tính của một khung ngang kèm thông tin để đọc kết quả theo phần tử.</summary>
    public sealed class SoDoKhung
    {
        public KhungNgang Khung { get; set; } = null!;
        public SoDoTinh SoDo { get; set; } = new();
        public List<PhanTuTinh> PhanTu { get; } = new();
        public DanhSachThongBao ThongBao { get; } = new();
        /// <summary>Khung của mô hình kết cấu (Core) dùng để dựng sơ đồ; null nếu dựng theo hình học bảng tải mốc 4.</summary>
        public NhaXuong.Core.KetCau.KhungNgangKc? KhungKc { get; set; }
        public PhanTuTinh? Tim(string ma) => PhanTu.FirstOrDefault(p => p.Ma == ma);
    }

    /// <summary>Dựng sơ đồ tính khung ngang phẳng từ hình học + tải của module tải trọng (mốc 4) và tiết diện sơ bộ (mốc 3):
    /// nối phần tử tại giao điểm, chia thanh tại điểm đặt / điểm đổi tải, gán gối, khớp, tiết diện, tải các trường hợp và tổ hợp.</summary>
    public sealed partial class DungSoDoTinh
    {
        private readonly LapTaiTrong _l;
        private readonly CauHinhNoiLuc _ch;
        private readonly KhaiBaoNoiLuc _kb;
        private readonly bool _dungKetCau;
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        /// <param name="dungKetCau">true (mặc định): dựng theo mô hình kết cấu của Core (tim cấu kiện, tiết diện, liên kết) khi có;
        /// false: theo hình học bảng tải mốc 4 và tiết diện sơ bộ (như mốc 6 luồng B, dùng cho bài kiểm chứng cũ).</param>
        public DungSoDoTinh(LapTaiTrong l, CauHinhNoiLuc? ch = null, KhaiBaoNoiLuc? kb = null, bool dungKetCau = true)
        {
            _l = l; _ch = ch ?? CauHinhNoiLuc.MacDinh(); _kb = kb ?? new KhaiBaoNoiLuc(); _dungKetCau = dungKetCau;
        }

        private static string So(double v, string f = "0.###") => v.ToString(f, Iv).Replace('.', ',');

        internal string KhoaLienKet => _l.LaThep ? "thep" : _l.M.CongTrinh.KhoiNha.PhuongPhapThiCong.ToString() == "ToanKhoi" ? "btctToanKhoi" : "btctLapGhep";

        internal LienKetMacDinh LienKet => _ch.LienKet.TryGetValue(KhoaLienKet, out var lk) ? lk : new LienKetMacDinh();

        private bool CoCauTruc => _l.M.CongTrinh.CauTruc?.Count > 0;

        private static bool LaKhop(string? s) => string.Equals(s, "Khop", StringComparison.OrdinalIgnoreCase);

        /// <summary>Tên các khung có thể giải.</summary>
        public IEnumerable<string> TenKhung => _l.Khung.Select(k => k.K.Ten);

        /// <summary>Khung điển hình: bề rộng nhận tải lớn nhất, gần giữa nhà nhất (như tóm tắt lệnh taitrong).</summary>
        public string KhungDienHinh()
        {
            double tb = _l.Khung.Average(x => x.X);
            return _l.Khung.OrderByDescending(x => Math.Round(x.K.BeRongTai, 3)).ThenBy(x => Math.Abs(x.X - tb)).First().K.Ten;
        }

        // ───────────────────────────── tiết diện ─────────────────────────────

        private double EThep => _ch.VatLieu.TryGetValue("thep", out var v) ? v.E * 1000 : 2.1e8;
        private double EBtct => Kc != null && Kc.CotVanPhong.E > 0 ? Kc.CotVanPhong.E * 1000 : _ch.VatLieu.TryGetValue("btct", out var v) ? v.E * 1000 : 2.75e7;

        internal TietDienTinh TietDienI(double h, double b, string nguon)
        {
            var t = _l.Ch.TinhTai.TietDienI;
            double tw = Math.Max(t.TwMin, Math.Ceiling(h / t.TyLeBung)), tf = Math.Max(t.TfMin, Math.Ceiling(b / t.TyLeCanh));
            double a = 2 * b * tf + (h - 2 * tf) * tw;
            double i = (b * h * h * h - (b - tw) * Math.Pow(h - 2 * tf, 3)) / 12;
            return new TietDienTinh { Ten = $"I{h:0}×{b:0}×{tw:0}×{tf:0}", E = EThep, A = a / 1e6, I = i / 1e12, Nguon = nguon, HinhDang = NhaXuong.Core.KetCau.TietDienKc.ChuI(h, b, tw, tf) };
        }

        internal TietDienTinh TietDienChuNhat(double b, double h, string nguon) =>
            new() { Ten = $"{b:0}×{h:0}", E = EBtct, A = b * h / 1e6, I = b * h * h * h / 12 / 1e12, Nguon = nguon, HinhDang = NhaXuong.Core.KetCau.TietDienKc.ChuNhat(b, h, EBtct / 1000) };

        // ───────────────────────────── dựng ─────────────────────────────

        public SoDoKhung Dung(string tenKhung)
        {
            var kn = _l.Khung.FirstOrDefault(k => k.K.Ten == tenKhung)
                ?? throw new ArgumentException($"Không có khung '{tenKhung}'. Các khung: {string.Join(", ", TenKhung)}.");
            var kq = new SoDoKhung { Khung = kn.K };
            var sd = kq.SoDo;
            sd.Ten = $"Khung trục {kn.K.Ten}";
            var lk = LienKet;
            var kc = _l.Mai.KetCau;
            double tol = _ch.PhanTich.DungSaiNoi;

            var kk = TimKhungKc(kn.X);
            kq.KhungKc = kk;
            // Liên kết: khai báo "noiLuc" > mô hình kết cấu (ketCau.chanCot, kèo gác khớp BTCT lắp ghép) > mặc định noi_luc.json
            string? chanKc = kk == null ? null : Kc!.ChanCot == NhaXuong.Core.KetCau.LienKetGoi.Khop ? "Khop" : "Ngam";
            string? keoKc = kk == null ? null : Kc!.KeoKhopVoiCot ? "Khop" : "Cung";
            string chanCot = _kb.ChanCot ?? chanKc ?? (CoCauTruc ? lk.ChanCotCoCauTruc : lk.ChanCotKhongCauTruc);
            string keoCot = _kb.KeoCot ?? keoKc ?? lk.KeoCot, dinhGiua = _kb.DinhCotGiua ?? keoKc ?? lk.DinhCotGiua, damSan = _kb.DamSanCotKhung ?? lk.DamSanCotKhung;

            // 1. Phần tử từ hình học mốc 4
            foreach (var p in kn.K.PhanTu)
            {
                bool dung = Math.Abs(p.Y1 - p.Y0) < 1e-9;
                bool dao = dung ? p.Z1 < p.Z0 : p.Y1 < p.Y0;
                var pt = new PhanTuTinh
                {
                    Ma = p.Ma, Loai = p.Loai, MoTa = p.MoTa,
                    Y0 = dao ? p.Y1 : p.Y0, Z0 = dao ? p.Z1 : p.Z0, Y1 = dao ? p.Y0 : p.Y1, Z1 = dao ? p.Z0 : p.Z1,
                    DaoChieu = dao,
                };
                pt.S0Goc = dung ? pt.Z0 : pt.Y0; pt.S1Goc = dung ? pt.Z1 : pt.Y1; pt.ChieuDaiGoc = pt.ChieuDai;
                kq.PhanTu.Add(pt);
            }
            // Cột khối văn phòng (không có trong bảng tải mốc 4): từ chân đến dầm sàn cao nhất đi qua
            var damSanDs = kq.PhanTu.Where(p => p.Loai == "DamSan").ToList();
            if (damSanDs.Count > 0)
            {
                // cột hồi nằm dưới sàn văn phòng (khung đầu hồi BTCT lùi vào trong, cột hồi ở trục biên) cũng là gối của dầm sàn,
                // trừ khi mô hình kết cấu đã đưa cột hồi vào khung (khung thép)
                bool hoiTrongKc = kk != null && kk.Thanh.Any(t => t.Loai == NhaXuong.Core.KetCau.LoaiThanhKhung.CotHoi);
                var vp = _l.M.KienTruc.VanPhong;
                bool TrongVp(NhaXuong.Core.QuyTac.CotDinhVi c) => vp != null && c.X >= Math.Min(vp.Value.X0, vp.Value.X1) - 600 && c.X <= Math.Max(vp.Value.X0, vp.Value.X1) + 600 && c.Y > Math.Min(vp.Value.Y0, vp.Value.Y1) && c.Y < Math.Max(vp.Value.Y0, vp.Value.Y1);
                bool vpNgoai = _l.M.CongTrinh.KhoiVanPhong?.LaNgoaiXuong() == true;
                foreach (var c in _l.M.Cot.Where(c => !vpNgoai && (c.Loai == LoaiCot.VanPhong || c.Loai == LoaiCot.Hoi && !hoiTrongKc && TrongVp(c)) && Math.Abs(c.X / 1000 - kn.X) <= 0.6).OrderBy(c => c.Y))
                {
                    bool hoi = c.Loai == LoaiCot.Hoi;
                    double y = c.Y / 1000;
                    var tren = damSanDs.Where(d => y > d.Y0 + 1e-6 && y < d.Y1 - 1e-6).Select(d => d.Z0).DefaultIfEmpty(-1).Max();
                    if (tren <= 0) continue;
                    // có mô hình kết cấu: chân cột văn phòng tại mặt móng như cột khung, tiết diện BTCT lấy từ mô hình kết cấu (một nguồn với thiết kế mốc 7)
                    double z0 = Kc != null ? Kc.ZMatMong / 1000 : 0;
                    var pt = new PhanTuTinh { Ma = (hoi ? "CH-" : "CVP-") + c.TrucDoc, Loai = hoi ? "CotHoi" : "CotVanPhong", MoTa = $"{(hoi ? "Cột hồi (đỡ sàn văn phòng)" : "Cột văn phòng")} trục {c.TrucDoc} ({c.KichThuocX:0}×{c.KichThuocY:0}), từ {(z0 < 0 ? "mặt móng " + So(z0 * 1000, "0") : "±0.000")} đến dầm sàn +{So(tren)}", Y0 = y, Z0 = z0, Y1 = y, Z1 = tren };
                    pt.S0Goc = z0; pt.S1Goc = tren; pt.ChieuDaiGoc = tren - z0;
                    var tdCot = hoi ? Kc?.CotHoi : Kc?.CotVanPhong;
                    pt.TietDien = tdCot != null && tdCot.A > 0 ? TuKc(tdCot, $"mô hình kết cấu: {(hoi ? "cột hồi" : "cột văn phòng")} ({tdCot.NguonGoc})")
                        : _l.LaThep ? TietDienI(c.KichThuocY, c.KichThuocX, "ký hiệu cột văn phòng sơ bộ") : TietDienChuNhat(c.KichThuocX, c.KichThuocY, "ký hiệu cột văn phòng sơ bộ");
                    kq.PhanTu.Add(pt);
                }
            }

            double nangThem = 0;
            if (kk != null) { NanTheoKetCau(kq, kk); nangThem = Kc!.Keo.H / 2 / _l.Mai.CosAlpha / 1000; }

            // 2. Nắn hình học: chân/đỉnh đố cửa trời hạ xuống mặt kèo / nâng lên mái cửa trời
            var keoDs = kq.PhanTu.Where(p => p.Loai == "Keo").ToList();
            foreach (var d in kq.PhanTu.Where(p => p.Loai == "CuaTroiDung"))
            {
                var keo = keoDs.Where(k => d.Y0 >= k.Y0 - 1e-6 && d.Y0 <= k.Y1 + 1e-6).Select(k => (k, z: ZTai(k, d.Y0))).Where(x => x.z <= d.Z0 + 1e-6).OrderByDescending(x => x.z).FirstOrDefault();
                if (keo.k != null && d.Z0 - keo.z <= _ch.PhanTich.NangDoCuaTroiToiDa + nangThem)
                {
                    if (d.Z0 - keo.z > 1e-4) sd.GiaThiet.Add($"Đố {d.Ma}: chân hạ {So((d.Z0 - keo.z) * 1000, "0")} mm từ mặt tôn xuống mặt trên kèo {keo.k.Ma} để nối vào kèo (tải giữ nguyên tổng).");
                    d.Z0 = keo.z;
                }
                else kq.ThongBao.CanhBao("", $"Khung {kn.K.Ten}: đố {d.Ma} không tìm thấy kèo bên dưới trong phạm vi {So(_ch.PhanTich.NangDoCuaTroiToiDa + nangThem)} m.");
                var mai = kq.PhanTu.Where(p => p.Loai == "MaiCuaTroi" && d.Y0 >= p.Y0 - 1e-6 && d.Y0 <= p.Y1 + 1e-6).Select(p => (p, z: ZTai(p, d.Y0))).OrderBy(x => Math.Abs(x.z - d.Z1)).FirstOrDefault();
                if (mai.p != null && Math.Abs(mai.z - d.Z1) <= 0.1) d.Z1 = mai.z;
            }
            // Nối đầu phần tử nằm sát phần tử khác vào đúng đường tim của phần tử đó
            foreach (var a in kq.PhanTu)
                foreach (var b in kq.PhanTu)
                {
                    if (ReferenceEquals(a, b)) continue;
                    foreach (int dau in new[] { 0, 1 })
                    {
                        var (py, pz) = dau == 0 ? (a.Y0, a.Z0) : (a.Y1, a.Z1);
                        var (d, t, qy, qz) = ChieuLen(b, py, pz);
                        if (d > 1e-7 && d <= tol && t >= -1e-9 && t <= 1 + 1e-9)
                        {
                            if (dau == 0) { a.Y0 = qy; a.Z0 = qz; } else { a.Y1 = qy; a.Z1 = qz; }
                        }
                    }
                }

            // 3. Tiết diện
            var cotKhung = kn.Cot.ToDictionary(c => c.Ma);
            foreach (var p in kq.PhanTu)
            {
                switch (p.Loai)
                {
                    case "Cot":
                        var ck = cotKhung.TryGetValue(p.Ma, out var c0) ? c0 : kn.Cot.OrderBy(c => Math.Abs(c.Y - p.Y0)).First();
                        p.TietDien = _l.LaThep ? TietDienI(ck.H, ck.B, kc.NguonCot) : TietDienChuNhat(ck.B, ck.H, kc.NguonCot);
                        break;
                    case "Keo":
                        p.TietDien = _l.LaThep ? TietDienI(kc.KeoH, kc.KeoB, kc.NguonKeo) : TietDienChuNhat(kc.KeoB, kc.KeoH, kc.NguonKeo);
                        break;
                    case "CuaTroiDung":
                    case "MaiCuaTroi":
                        var ng = _l.M.KetCau.NocGio.FirstOrDefault();
                        if (ng != null) { p.TietDien = TietDienI(ng.Khung.H, ng.Khung.B, ng.Khung.NguonGoc); break; }
                        var dt = _l.Mai.CuaTroi.Any(c => c.Loai == LoaiThongGioMai.NocGio) ? _ch.TietDien.TruNocGio : _ch.TietDien.DoCuaTroi;
                        p.TietDien = TietDienI(dt.H, dt.B, dt.Nguon);
                        break;
                    case "DamSan":
                    case "DamSanThaoTac":
                        break; // gán sau khi biết nhịp
                    case "DamSanXuong":
                    {
                        var tdx = _l.M.KetCau.DamChinhSan;
                        p.TietDien = tdx.A > 0 ? TuKc(tdx, $"mô hình kết cấu: dầm sàn chính ({tdx.NguonGoc})") : TietDienI(1000, 300, "sơ bộ");
                        break;
                    }
                    case "CotVanPhong":
                    case "CotHoi":
                        break;
                    default:
                        p.TietDien = _l.LaThep ? TietDienI(kc.KeoH, kc.KeoB, kc.NguonKeo) : TietDienChuNhat(kc.KeoB, kc.KeoH, kc.NguonKeo);
                        break;
                }
            }

            // 4. Điểm chia trên mỗi phần tử: giao điểm, điểm tải, giới hạn nách
            var dsPt = kq.PhanTu;
            for (int i = 0; i < dsPt.Count; i++)
                for (int j = 0; j < dsPt.Count; j++)
                {
                    if (i == j) continue;
                    var a = dsPt[i]; var b = dsPt[j];
                    // đầu a nằm trên b
                    foreach (var (py, pz) in new[] { (a.Y0, a.Z0), (a.Y1, a.Z1) })
                    {
                        var (d, t, _, _) = ChieuLen(b, py, pz);
                        if (d <= 1e-6 && t > -1e-9 && t < 1 + 1e-9) b.Diem.Add(Math.Max(0, Math.Min(1, t)));
                    }
                    // cắt nhau trong thân
                    if (i < j && GiaoNhau(a, b, out double ta, out double tb)) { a.Diem.Add(ta); b.Diem.Add(tb); }
                }
            var diemTai = new List<(PhanTuTinh P, double T)>();
            foreach (var t in kn.K.Tai)
            {
                var p = kq.Tim(t.PhanTu);
                if (p == null) continue;
                diemTai.Add((p, ThamSo(p, t.A)));
                if (t.Kieu == KieuTai.PhanBo) diemTai.Add((p, ThamSo(p, t.B)));
            }
            var diemKhac = kq.PhanTu.ToDictionary(p => p, p => p.Diem.Count);
            foreach (var (p, t) in diemTai) p.Diem.Add(t);
            var soTai = kq.PhanTu.ToDictionary(p => p, p => p.Diem.Count - diemKhac[p]);
            if (kk != null) DiemChiaKetCau(kq, kk);
            bool coNach = kk == null && _l.LaThep && _ch.TietDien.DungNach && kc.NachH > kc.KeoH && kc.NachDai > 0 && !LaKhop(keoCot);
            var cotY = kq.PhanTu.Where(p => p.Loai == "Cot").Select(p => (p.Y0, p.Z1, Bien: kn.Cot.FirstOrDefault(c => c.Ma == p.Ma)?.BienTrai == true || kn.Cot.FirstOrDefault(c => c.Ma == p.Ma)?.BienPhai == true)).ToList();
            var vungNach = new List<(double Y0, double Y1)>();
            if (coNach)
            {
                foreach (var (y, zt, bien) in cotY)
                {
                    if (!bien && LaKhop(dinhGiua)) continue;
                    foreach (var keo in keoDs)
                    {
                        if (Math.Abs(ZTai(keo, Math.Max(keo.Y0, Math.Min(keo.Y1, y))) - zt) > 0.05 || y < keo.Y0 - 1e-6 || y > keo.Y1 + 1e-6) continue;
                        foreach (double yn in new[] { y - kc.NachDai / 1000, y + kc.NachDai / 1000 })
                        {
                            if (yn <= keo.Y0 + 1e-6 || yn >= keo.Y1 - 1e-6) continue;
                            double tn = (yn - keo.Y0) / (keo.Y1 - keo.Y0);
                            if (keo.Diem.Any(d => Math.Abs(d - tn) * keo.ChieuDai < KhoangGopDiem)) continue;
                            keo.Diem.Add(tn);
                        }
                    }
                    vungNach.Add((y - kc.NachDai / 1000, y + kc.NachDai / 1000));
                }
                sd.GiaThiet.Add($"Nách khung: dài {So(kc.NachDai, "0")} mm (theo phương ngang, tính từ tim cột), h nách {So(kc.NachH, "0")} → đoạn nách dùng h tương đương {So((kc.NachH + kc.KeoH) / 2, "0")} mm. {_ch.TietDien.NguonNach}");
            }

            foreach (var p in kq.PhanTu) GopDiemTai(p, diemKhac[p], soTai[p]);

            // 5. Nút và thanh
            var nutTheoToaDo = new List<(double Y, double Z, int So)>();
            int Nut(double y, double z)
            {
                foreach (var n in nutTheoToaDo) if (Math.Abs(n.Y - y) < 2e-4 && Math.Abs(n.Z - z) < 2e-4) return n.So;
                int so = sd.ThemNut(y, z);
                nutTheoToaDo.Add((y, z, so));
                return so;
            }
            foreach (var p in kq.PhanTu)
            {
                var ts = p.Diem.Where(t => t >= -1e-9 && t <= 1 + 1e-9).Select(t => Math.Max(0, Math.Min(1, t))).OrderBy(t => t).ToList();
                var gon = new List<double>();
                foreach (var t in ts) if (gon.Count == 0 || (t - gon[gon.Count - 1]) * p.ChieuDai > 1e-4) gon.Add(t); else if (t == 1) gon[gon.Count - 1] = 1;
                p.Diem.Clear(); p.Diem.AddRange(gon);
                for (int i = 0; i + 1 < gon.Count; i++)
                {
                    var (ya, za) = p.Tai(gon[i]); var (yb, zb) = p.Tai(gon[i + 1]);
                    int na = Nut(ya, za), nb = Nut(yb, zb);
                    var td = p.TietDien;
                    if (p.Loai == "Keo" && coNach)
                    {
                        double ym = (ya + yb) / 2;
                        if (vungNach.Any(v => ym > v.Y0 && ym < v.Y1))
                        {
                            var tn = TietDienI((kc.NachH + kc.KeoH) / 2, kc.KeoB, $"đoạn nách: h tương đương ({kc.NachH:0} + {kc.KeoH:0})/2");
                            tn.Ten = $"Nách {tn.Ten}";
                            td = tn;
                        }
                    }
                    string maKc = p.Ma;
                    if (kk != null && TietDienKetCau(kk, p, ya, za, yb, zb) is { } tdk) { td = tdk.Td; maKc = tdk.Ma; }
                    int so = sd.ThemThanh(na, nb, td, p.Ma, p.Loai);
                    sd.Thanh[so].MaKc = maKc;
                    sd.Thanh[so].XDau = gon[i] * p.ChieuDai; sd.Thanh[so].XCuoi = gon[i + 1] * p.ChieuDai;
                    p.Thanh.Add(so);
                }
            }

            // Dầm sàn: tiết diện theo nhịp lớn nhất giữa các cột đỡ
            foreach (var p in kq.PhanTu.Where(p => p.Loai is "DamSan" or "DamSanThaoTac"))
            {
                var goi = kq.PhanTu.Where(c => c.Loai is "Cot" or "CotVanPhong").Where(c => c.Dung && c.Y0 >= p.Y0 - 1e-6 && c.Y0 <= p.Y1 + 1e-6 && p.Z0 >= c.Z0 - 1e-6 && p.Z0 <= c.Z1 + 1e-6).Select(c => c.Y0).OrderBy(y => y).ToList();
                double nhip = goi.Count >= 2 ? goi.Zip(goi.Skip(1), (a, b) => b - a).Max() : p.ChieuDai;
                var ds = _ch.TietDien.DamSanBtct;
                double h = Math.Max(ds.HMin, Math.Ceiling(nhip * 1000 / ds.TyLeNhip / ds.BoiSo) * ds.BoiSo);
                var tdKc = p.Loai == "DamSan" && Kc != null ? Kc.DamVanPhong.FirstOrDefault()?.TietDien : null;
                var td = tdKc != null && tdKc.A > 0 ? TuKc(tdKc, $"mô hình kết cấu: dầm văn phòng ({tdKc.NguonGoc})")
                    : _l.LaThep && p.Loai == "DamSanThaoTac" ? TietDienI(h, 150, $"sơ bộ h = L/{So(ds.TyLeNhip)}") : TietDienChuNhat(ds.B, h, ds.Nguon + $" (nhịp {So(nhip, "0.0")} m)");
                p.TietDien = td;
                foreach (var t in p.Thanh) sd.Thanh[t].TietDien = td;
                // khớp dầm – cột khung: phía trong nhịp của các thanh nối vào cột khung
                if (LaKhop(damSan))
                {
                    var cotK = kq.PhanTu.Where(c => c.Loai == "Cot" && c.Y0 >= p.Y0 - 1e-6 && c.Y0 <= p.Y1 + 1e-6 && p.Z0 >= c.Z0 - 1e-6 && p.Z0 <= c.Z1 + 1e-6).Select(c => c.Y0).ToList();
                    if (goi.Count >= 2)
                    {
                        double yMin = goi.First(), yMax = goi.Last();
                        foreach (var t in p.Thanh)
                        {
                            var th = sd.Thanh[t];
                            var a = sd.Nut[th.NutDau]; var b = sd.Nut[th.NutCuoi];
                            bool trong = (a.Y + b.Y) / 2 > yMin && (a.Y + b.Y) / 2 < yMax;
                            if (!trong) continue;
                            if (cotK.Any(y => Math.Abs(y - a.Y) < 1e-4)) th.KhopDau = true;
                            if (cotK.Any(y => Math.Abs(y - b.Y) < 1e-4)) th.KhopCuoi = true;
                        }
                    }
                    sd.GiaThiet.Add($"Dầm sàn {p.Ma} gác khớp lên cột khung (liên kết '{damSan}'), liên tục qua cột văn phòng; đoạn công xôn ngoài cột khung giữ nguyên để không mất tải.");
                }
            }

            // Dầm sàn xưởng nhiều tầng gác khớp (khi mô hình kết cấu chọn liên kết khớp): khớp tại mọi nút trùng cột
            if (!_l.M.KetCau.DamSanCung)
                foreach (var p in kq.PhanTu.Where(p => p.Loai == "DamSanXuong"))
                {
                    var ysCot = kq.PhanTu.Where(c => c.Loai is "Cot" or "CotHoi" && c.Dung).Select(c => c.Y0).ToList();
                    foreach (var t in p.Thanh)
                    {
                        var th = sd.Thanh[t];
                        if (ysCot.Any(y => Math.Abs(y - sd.Nut[th.NutDau].Y) < 1e-4)) th.KhopDau = true;
                        if (ysCot.Any(y => Math.Abs(y - sd.Nut[th.NutCuoi].Y) < 1e-4)) th.KhopCuoi = true;
                    }
                }
            if (kq.PhanTu.Any(p => p.Loai == "DamSanXuong"))
                sd.GiaThiet.Add($"{_l.M.CongTrinh.ChuTheoNha("Xưởng nhiều tầng")}: dầm sàn chính {_l.M.KetCau.DamChinhSan.Ten} tại tim dầm mỗi tầng, {(_l.M.KetCau.DamSanCung ? "liên kết cứng với cột (khung nhiều tầng chịu tải ngang)" : "gác khớp lên cột")}; tải sàn truyền qua dầm phụ quy về phân bố đều trên dầm chính (bề rộng nhận tải = bước khung).");

            // 6. Gối tựa và khớp
            double zNen = kk != null ? Math.Max(0, Kc!.ZMatMong / 1000) : 0;
            foreach (var p in kq.PhanTu.Where(p => p.Loai is "Cot" or "CotVanPhong" or "CotHoi"))
            {
                var nutChan = sd.Thanh[p.Thanh.First()].NutDau;
                if (sd.Nut[nutChan].Z > zNen + 1e-3) continue;
                if (p.Loai == "CotHoi")
                {
                    sd.Nut[nutChan].Goi = LoaiGoi.Khop; sd.Nut[nutChan].GhiChu = $"Chân {p.Ma}";
                    sd.Thanh[p.Thanh.Last()].KhopCuoi = true;
                    continue;
                }
                string lc = p.Loai == "Cot" ? chanCot : lk.ChanCotVanPhong;
                sd.Nut[nutChan].Goi = LaKhop(lc) ? LoaiGoi.Khop : LoaiGoi.Ngam;
                sd.Nut[nutChan].GhiChu = $"Chân {p.Ma}";
                if (p.Loai == "Cot")
                {
                    var ck = kn.Cot.FirstOrDefault(c => c.Ma == p.Ma);
                    bool bien = ck == null || ck.BienTrai || ck.BienPhai;
                    if (bien ? LaKhop(keoCot) : LaKhop(dinhGiua)) sd.Thanh[p.Thanh.Last()].KhopCuoi = true;
                    sd.Nut[sd.Thanh[p.Thanh.Last()].NutCuoi].GhiChu = $"Đỉnh {p.Ma}";
                }
            }
            foreach (var p in kq.PhanTu.Where(p => p.Loai == "CuaTroiDung"))
                if (LaKhop(lk.ChanDoCuaTroi) && p.Thanh.Count > 0) sd.Thanh[p.Thanh.First()].KhopDau = true;
            sd.GiaThiet.Add($"Liên kết ({KhoaLienKet}): chân cột khung {(LaKhop(chanCot) ? "khớp" : "ngàm")}{(CoCauTruc ? " (nhà có cầu trục)" : "")}, kèo – cột biên {(LaKhop(keoCot) ? "khớp" : "cứng")}, đỉnh cột giữa {(LaKhop(dinhGiua) ? "khớp" : "cứng")}, chân đố cửa trời {(LaKhop(lk.ChanDoCuaTroi) ? "khớp" : "cứng")}. {lk.Nguon}");
            if (_kb.ChanCot != null || _kb.KeoCot != null || _kb.DinhCotGiua != null || _kb.DamSanCotKhung != null) sd.GiaThiet.Add("Có liên kết người dùng khai báo trong mục \"noiLuc\" của tệp mô hình.");
            if (kk == null) sd.GiaThiet.Add("Cột tính từ ±0.000 (mặt móng lấy tại cốt nền, như bảng tải trọng); kèo theo đường mặt trên kèo; vai cột và tim ray không tạo nút lệch tâm – độ lệch tâm đã quy thành mô men tập trung trong bảng tải.");

            // 7. Tải các trường hợp
            foreach (var th in _l.Kq.TruongHop) sd.LayTruongHop(th.Ma).Ten = th.Ten;
            foreach (var t in kn.K.Tai) DatTai(kq, t);
            if (kk != null) DoiTimCotVat(kq, kk);

            // 8. Tổ hợp
            foreach (var th in _l.Kq.ToHop)
                sd.ToHop.Add(new ToHopTinh { Ma = th.Ma, MoTa = th.MoTa, TinhToan = th.Loai != LoaiToHop.TieuChuan, HeSo = th.HeSo });
            return kq;
        }

        private static double ZTai(PhanTuTinh p, double y) => Math.Abs(p.Y1 - p.Y0) < 1e-12 ? p.Z0 : p.Z0 + (p.Z1 - p.Z0) * (y - p.Y0) / (p.Y1 - p.Y0);

        /// <summary>Khoảng cách từ điểm đến đường thẳng chứa phần tử, tham số t của hình chiếu và toạ độ hình chiếu.</summary>
        private static (double D, double T, double Y, double Z) ChieuLen(PhanTuTinh p, double y, double z)
        {
            double dy = p.Y1 - p.Y0, dz = p.Z1 - p.Z0, l2 = dy * dy + dz * dz;
            double t = ((y - p.Y0) * dy + (z - p.Z0) * dz) / l2;
            double qy = p.Y0 + t * dy, qz = p.Z0 + t * dz;
            return (Math.Sqrt((y - qy) * (y - qy) + (z - qz) * (z - qz)), t, qy, qz);
        }

        private static bool GiaoNhau(PhanTuTinh a, PhanTuTinh b, out double ta, out double tb)
        {
            ta = tb = 0;
            double rY = a.Y1 - a.Y0, rZ = a.Z1 - a.Z0, sY = b.Y1 - b.Y0, sZ = b.Z1 - b.Z0;
            double den = rY * sZ - rZ * sY;
            if (Math.Abs(den) < 1e-12) return false;
            double qY = b.Y0 - a.Y0, qZ = b.Z0 - a.Z0;
            ta = (qY * sZ - qZ * sY) / den;
            tb = (qY * rZ - qZ * rY) / den;
            const double e = 1e-7;
            return ta > e && ta < 1 - e && tb > e && tb < 1 - e;
        }

        /// <summary>Tham số t trên phần tử (đã nắn) của toạ độ s trong bảng tải (z với phần tử đứng, y với phần tử khác).</summary>
        private static double ThamSo(PhanTuTinh p, double s)
        {
            double t = (s - p.S0Goc) / (p.S1Goc - p.S0Goc);
            return Math.Max(0, Math.Min(1, t));
        }

        /// <summary>Khoảng cách (m) dưới đó điểm đặt tải được dời vào điểm chia sẵn có của thanh.</summary>
        private const double KhoangGopTai = 0.02;

        /// <summary>Bỏ điểm đặt tải nằm sát nút hình học (đỉnh cột, chân đố nóc gió, mối nối kèo) hoặc sát điểm đặt tải khác:
        /// thanh dài vài mm có độ cứng EI/L³ quá lớn, làm ma trận độ cứng suy biến dù khung vẫn bất biến hình.
        /// <paramref name="dau"/>, <paramref name="so"/>: vị trí và số điểm đặt tải trong danh sách điểm chia.</summary>
        private static void GopDiemTai(PhanTuTinh p, int dau, int so)
        {
            var tai = p.Diem.GetRange(dau, so);
            p.Diem.RemoveRange(dau, so);
            foreach (double t in tai)
                if (!p.Diem.Any(d => Math.Abs(d - t) * p.ChieuDai < KhoangGopTai)) p.Diem.Add(t);
        }

        /// <summary>Điểm chia của thanh mà điểm đặt tải đã được dời vào.</summary>
        private static double DiemGan(PhanTuTinh p, double t)
        {
            double d = p.Diem.OrderBy(x => Math.Abs(x - t)).First();
            return Math.Abs(d - t) * p.ChieuDai <= KhoangGopTai + 1e-6 ? d : t;
        }

        private void DatTai(SoDoKhung kq, TaiPhanTu t)
        {
            var p = kq.Tim(t.PhanTu);
            var sd = kq.SoDo;
            if (p == null) { kq.ThongBao.CanhBao("", $"Tải {t.TruongHop} đặt lên phần tử '{t.PhanTu}' không có trong sơ đồ tính – bỏ qua."); return; }
            var th = sd.LayTruongHop(t.TruongHop);
            double dy = p.Y1 - p.Y0, dz = p.Z1 - p.Z0, l = p.ChieuDai;
            double cs = dy / l, sn = dz / l;
            // pháp tuyến hướng vào mặt (ép vào kết cấu): mặt nghiêng → pháp tuyến có thành phần đi xuống; mặt đứng → hướng vào giữa khung
            double nY, nZ;
            if (Math.Abs(dy) > 1e-9) { nY = cs > 0 ? sn : -sn; nZ = cs > 0 ? -cs : cs; if (nZ > 0) { nY = -nY; nZ = -nZ; } }
            else
            {
                double yGiua = (kq.PhanTu.Min(x => Math.Min(x.Y0, x.Y1)) + kq.PhanTu.Max(x => Math.Max(x.Y0, x.Y1))) / 2;
                nY = p.Y0 < yGiua ? 1 : -1; nZ = 0;
            }
            (double Y, double Z) HuongDonVi() => t.Huong switch { HuongTai.Dung => (0, -1), HuongTai.Ngang => (1, 0), _ => (nY, nZ) };

            if (t.Kieu == KieuTai.PhanBo)
            {
                // Phần tải nằm ngoài phần tử đã nắn (tải tường trên đỉnh tim cột) → lực tập trung tại đầu gần nhất, giữ nguyên tổng tải
                if (p.Loai == "Cot" && kq.KhungKc != null)
                {
                    double s0 = Math.Min(t.A, t.B), s1 = Math.Max(t.A, t.B), q0 = t.A <= t.B ? t.Q1 : t.Q2, q1 = t.A <= t.B ? t.Q2 : t.Q1;
                    double Qs(double s) => q0 + (q1 - q0) * (s - s0) / (s1 - s0);
                    foreach (var (u0, u1, dau) in new[] { (s0, Math.Min(s1, p.S0Goc), 0), (Math.Max(s0, p.S1Goc), s1, 1) })
                    {
                        if (u1 - u0 < 1e-6 || s1 - s0 < 1e-9) continue;
                        double r = (Qs(u0) + Qs(u1)) / 2 * (u1 - u0);
                        var (uy0, uz0) = t.Huong switch { HuongTai.Dung => (0.0, -1.0), HuongTai.Ngang => (1.0, 0.0), _ => (p.Y0 < (kq.PhanTu.Min(x => Math.Min(x.Y0, x.Y1)) + kq.PhanTu.Max(x => Math.Max(x.Y0, x.Y1))) / 2 ? 1.0 : -1.0, 0.0) };
                        int nutDau = dau == 0 ? sd.Thanh[p.Thanh.First()].NutDau : sd.Thanh[p.Thanh.Last()].NutCuoi;
                        th.Nut.Add(new TaiNut(nutDau, uy0 * r, uz0 * r, 0, t.DienGiai + " (phần trên đỉnh tim cột, quy về nút)"));
                    }
                }
                double ta = ThamSo(p, t.A), tb = ThamSo(p, t.B);
                if (ta > tb) { (ta, tb) = (tb, ta); }
                if (tb - ta < 1e-9) return;
                double qa = t.A <= t.B ? t.Q1 : t.Q2, qb = t.A <= t.B ? t.Q2 : t.Q1;
                double daiGoc = tb - ta, giua = (ta + tb) / 2;
                ta = DiemGan(p, ta); tb = DiemGan(p, tb);
                // đổi cường độ theo đơn vị s (hoặc chiều dài thật với pháp tuyến) sang kN/m chiều dài thanh tính toán
                double heSo = t.Huong == HuongTai.PhapTuyen ? p.ChieuDaiGoc / l : Math.Abs(p.S1Goc - p.S0Goc) / l;
                if (p.DaoChieu) { /* ThamSo đã đo theo hướng mới vì S0Goc/S1Goc lấy sau khi đảo */ }
                var (uy, uz) = HuongDonVi();
                if (tb - ta < 1e-9)
                {
                    // Dải tải ngắn hơn khoảng gộp: quy về một nút, giữ nguyên tổng tải
                    var (yg, zg) = p.Tai(giua);
                    double tong = (qa + qb) / 2 * heSo * daiGoc * l;
                    int nutGan = sd.Nut.OrderBy(n => (n.Y - yg) * (n.Y - yg) + (n.Z - zg) * (n.Z - zg)).First().So;
                    th.Nut.Add(new TaiNut(nutGan, uy * tong, uz * tong, 0, t.DienGiai));
                    return;
                }
                heSo *= daiGoc / (tb - ta); // dời đầu dải tải vài mm: giữ nguyên tổng tải
                foreach (var so in p.Thanh)
                {
                    var tt = sd.Thanh[so];
                    double t0 = tt.XDau / l, t1 = tt.XCuoi / l;
                    if (t0 < ta - 1e-7 || t1 > tb + 1e-7) continue;
                    double q0 = qa + (qb - qa) * (t0 - ta) / (tb - ta), q1 = qa + (qb - qa) * (t1 - ta) / (tb - ta);
                    th.Thanh.Add(new TaiThanh(so, uy * q0 * heSo, uz * q0 * heSo, uy * q1 * heSo, uz * q1 * heSo, t.DienGiai));
                }
            }
            else
            {
                double ta = ThamSo(p, t.A);
                var (y, z) = p.Tai(ta);
                int nut = sd.Nut.OrderBy(n => (n.Y - y) * (n.Y - y) + (n.Z - z) * (n.Z - z)).First().So;
                if (t.Kieu == KieuTai.MoMen) th.Nut.Add(new TaiNut(nut, 0, 0, t.Q1, t.DienGiai));
                else
                {
                    var (uy, uz) = HuongDonVi();
                    th.Nut.Add(new TaiNut(nut, uy * t.Q1, uz * t.Q1, 0, t.DienGiai));
                }
            }
        }
    }
}
