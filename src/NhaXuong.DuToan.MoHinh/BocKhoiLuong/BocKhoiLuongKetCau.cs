using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.CauHinh;

namespace NhaXuong.DuToan.MoHinh.BocKhoiLuong
{
    /// <summary>
    /// Bóc khối lượng phần kết cấu (mốc 10) từ mô hình kết cấu đã dựng (<see cref="MoHinhKetCau"/>): móng, giằng móng, cọc, cột / dầm / sàn BTCT,
    /// kết cấu thép. Thép hình đọc từ <see cref="MoHinhKetCau.ThongKeThepHinh"/> và cốt thép từ <see cref="MoHinhKetCau.ThongKeCotThep"/> –
    /// đúng các bảng in trên tờ thống kê thép của bộ KC, nên dự toán khớp bản vẽ. Tiết diện là kết quả tính khi mô hình có <c>ketCau.daThietKe</c>.
    /// </summary>
    public sealed partial class BocKhoiLuongKetCau
    {
        private readonly MoHinhDaDung _m;
        private readonly CauHinhDuToanKt.KetCauCh _c;
        private readonly BangKhoiLuong _b = new() { ThuTu = HangMucKc.ThuTu };
        private MoHinhKetCau Kc => _m.KetCau;
        private readonly int _mac;
        private readonly string _capBt;

        private static readonly Dictionary<string, int> BSangMac = new(StringComparer.OrdinalIgnoreCase)
        {
            ["B7.5"] = 100, ["B10"] = 150, ["B12.5"] = 150, ["B15"] = 200, ["B20"] = 250, ["B22.5"] = 300, ["B25"] = 350, ["B30"] = 400, ["B35"] = 450,
        };

        private BocKhoiLuongKetCau(MoHinhDaDung m, CauHinhDuToanKt ch)
        {
            _m = m; _c = ch.KetCau; _b.DoiChu = m.CongTrinh.ChuTheoNha;
            _capBt = string.IsNullOrWhiteSpace(_c.CapBeTong) ? m.QuyTacKetCau.Thep.CapBeTong : _c.CapBeTong!.Trim();
            _mac = BSangMac.TryGetValue(_capBt.Replace(",", "."), out var mc) ? mc : 250;
        }

        public static BangKhoiLuong Boc(MoHinhDaDung m, CauHinhDuToanKt? ch = null)
        {
            var x = new BocKhoiLuongKetCau(m, ch ?? CauHinhDuToanKt.MacDinh());
            if (m.KetCau.KhungNgang.Count == 0 && m.KetCau.LoaiMong.Count == 0)
            {
                x._b.ThongBao.Add("Mô hình chưa có kết cấu (khung, móng): không bóc được phần kết cấu.");
                return x._b;
            }
            x._b.ThongBao.Add(m.KetCau.TietDienDaTinh
                ? "Kết cấu: tiết diện theo kết quả tính toán (ketCau.daThietKe)" + (m.KetCau.MongDaTinh ? ", móng đã tính." : "; móng còn sơ bộ.")
                : "Kết cấu: tiết diện là SƠ BỘ (mô hình chưa chạy thiết kế). Chạy 'nhaxuong hosokc' rồi lập dự toán từ tệp _DA-THIET-KE.json để có khối lượng theo tiết diện tính toán.");
            x.Dat();
            x.Coc();
            x.Mong();
            x.GiangMong();
            x.Btct();
            x.CauThangBtct();
            x.LanhTo();
            x.CotThep();
            x.CotThepHamLuong();
            x.ThepHinh();
            x._b.DoiChuThongBao();
            return x._b;
        }

        // ───────────────────────────── tiện ích ─────────────────────────────

        private string TcBeTong => string.IsNullOrWhiteSpace(_c.ThiCongBeTong) ? "" : _c.ThiCongBeTong!.Trim().ToLowerInvariant();
        private string MoTaTc => TcBeTong switch { "bom" => ", bê tông thương phẩm đổ bằng máy bơm", "tron" => ", vữa trộn bằng máy tại chỗ", _ => "" };
        private string MoTaMac => $"đá 1x2, mác {_mac} ({_capBt})";

        private void BeTong(ThuocTinhCongViec tt)
        {
            tt.DatSo("mac", _mac);
            tt.DatChu("da", "1x2");
            if (TcBeTong.Length > 0) tt.DatChu("thi_cong", TcBeTong);
        }

        private static string M3(double a, double b, double c) => $"{So.M(a)} × {So.M(b)} × {So.M(c)}";
        private static double V(double a, double b, double c) => a * b * c / 1e9;
        private static string Sl(int n) => n > 1 ? $"{n} × " : "";

        private double CotDat => _m.KienTruc.Nen.CotNgoaiNha;

        /// <summary>Số cổ móng của một loại móng (đài ghép nhiều cột).</summary>
        private static int SoCo(LoaiMongKc t) => Math.Max(1, t.CotTren.Count);
        private static double HCo(LoaiMongKc t) => Math.Max(0, t.ZMat - (t.ZDay + t.H));

        // ───────────────────────────── đất ─────────────────────────────

        private void Dat()
        {
            double lot = _m.QuyTacKetCau.Mong.LopLot, a = _c.MoRongHoDaoMm;
            double vDao = 0, vKc = 0, rongMax = 0;
            var dg = new List<(string, double, string)>();
            foreach (var t in Kc.LoaiMong.Where(t => t.SoLuong > 0))
            {
                double sau = CotDat - (t.ZDay - lot);
                if (sau <= 0) continue;
                double bx = t.Bx + 200 + 2 * a, by = t.By + 200 + 2 * a;
                double v = t.SoLuong * V(bx, by, sau);
                vDao += v;
                rongMax = Math.Max(rongMax, Math.Min(bx, by) / 1000);
                dg.Add(($"Hố móng {t.Ma}: {Sl(t.SoLuong)}({So.M(t.Bx)} + 0,20 + 2×{So.M(a)}) × ({So.M(t.By)} + 0,20 + 2×{So.M(a)}) × sâu {So.M(sau)} (cốt đất {So.M(CotDat)} → đáy lót {So.M(t.ZDay - lot)})", v, t.Ma));
                // Thể tích kết cấu nằm dưới mặt đất (chiếm chỗ đất đắp lại).
                double zTren = Math.Min(CotDat, t.ZMat);
                double vk = V(t.Bx + 200, t.By + 200, lot) + V(t.Bx, t.By, t.H) + SoCo(t) * V(t.CoBx, t.CoBy, Math.Max(0, zTren - (t.ZDay + t.H)));
                if (t.Loai == LoaiMongDinhVi.Bang) vk += V(t.Bx, t.SuonB, t.SuonH);
                vKc += t.SoLuong * vk;
            }
            if (vDao <= 0) return;
            int cap = _c.CapDat;
            string capLa = cap switch { 1 => "I", 2 => "II", 3 => "III", _ => "IV" };
            double tyThuCong = Math.Max(0, Math.Min(1, _c.TyLeDaoThuCong));
            string rong = rongMax <= 6 ? "≤6m" : rongMax <= 10 ? "≤10m" : rongMax <= 20 ? "≤20m" : ">20m";
            var moTaMay = $"Đào móng bằng máy đào ≤{So.Gon(_c.GauMayDao)}m3, rộng {rong}, đất cấp {capLa}";
            foreach (var (nd, v, ng) in dg)
                _b.Them(HangMucKc.Dat, moTaMay, "m3", $"{nd} × {So.Gon((1 - tyThuCong) * 100)} %", v * (1 - tyThuCong), ng, tt =>
                { tt.DatSo("rong", rongMax); tt.DatSo("gau", _c.GauMayDao); tt.DatSo("cap_dat", cap); });
            if (tyThuCong > 0)
            {
                double sauMax = Kc.LoaiMong.Select(t => CotDat - (t.ZDay - lot)).DefaultIfEmpty(0).Max() / 1000;
                var moTaTc = $"Đào móng cột, trụ, hố kiểm tra bằng thủ công, rộng >1m, sâu {(sauMax <= 1 ? "≤1m" : ">1m")}, đất cấp {capLa} (đào sửa hố móng)";
                _b.Them(HangMucKc.Dat, moTaTc, "m3", $"Σ thể tích đào hố móng {So.D(vDao, 3)} m³ × {So.Gon(tyThuCong * 100)} % đào sửa thủ công", vDao * tyThuCong, "mong", tt =>
                { tt.DatSo("rong", Math.Max(1.01, rongMax)); tt.DatSo("sau", sauMax); tt.DatSo("cap_dat", cap); });
            }
            // Giằng móng nằm trong rãnh đào riêng giữa các hố: tính thêm rãnh rộng b + 2×200.
            if (Kc.GiangMong.Count > 0)
            {
                var td = Kc.GiangMongTd;
                double l = LGiangThuc().Sum(x => x.L), day = Kc.GiangMong[0].ZTren - td.H;
                double sau = CotDat - (day - lot);
                if (sau > 0 && l > 0)
                {
                    double v = V(td.B + 400, l, sau);
                    vDao += v;
                    vKc += V(td.B + 200, l, lot) + V(td.B, l, Math.Max(0, Math.Min(td.H, CotDat - day)));
                    _b.Them(HangMucKc.Dat, moTaMay, "m3", $"Rãnh giằng móng: ({So.M(td.B)} + 2×0,20) × ΣL {So.M(l)} (trừ cổ móng) × sâu {So.M(sau)}", v, "DGM", tt =>
                    { tt.DatSo("rong", rongMax); tt.DatSo("gau", _c.GauMayDao); tt.DatSo("cap_dat", cap); });
                }
            }
            double vDap = Math.Max(0, vDao - vKc);
            _b.Them(HangMucKc.Dat, $"Đắp đất nền móng công trình bằng máy đầm cóc, độ chặt K={So.D(_c.DoChatDap, 2)}", "m3",
                $"Đất đào {So.D(vDao, 3)} − kết cấu chiếm chỗ dưới cốt đất (lót, đế, cổ, giằng) {So.D(vKc, 3)}", vDap, "mong", tt => tt.DatSo("k", _c.DoChatDap));
            if (_c.TinhVanChuyenDatThua && vKc > 0)
            {
                double cl = _c.CuLyVanChuyenM;
                string ph = cl <= 300 ? "≤300m" : cl <= 500 ? "≤500m" : cl <= 700 ? "≤700m" : "≤1000m";
                _b.Them(HangMucKc.Dat, $"Vận chuyển đất bằng ô tô tự đổ 10T, phạm vi {ph}, đất cấp {capLa} (đất thừa)", "m3",
                    $"Đất thừa = thể tích kết cấu chiếm chỗ {So.D(vKc, 3)} m³ (cự ly giả định {So.Gon(cl)} m)", vKc, "mong", tt =>
                    { tt.DatSo("cu_ly", Math.Min(cl, 1000)); tt.DatSo("tai", 10); tt.DatSo("cap_dat", cap); });
            }
            _b.ThongBao.Add($"Đất: hố móng thành đứng, mở rộng {So.Gon(_c.MoRongHoDaoMm)} mm mỗi bên mép lót, cốt đất tự nhiên = cốt ngoài nhà {So.M(CotDat)}; đất cấp {capLa} (GIẢ ĐỊNH cấu hình). Hố móng gần nhau chưa trừ phần đào trùng.");
        }

        // ───────────────────────────── cọc ─────────────────────────────

        private void Coc()
        {
            var coc = Kc.LoaiMong.Where(t => t.Loai == LoaiMongDinhVi.Coc && t.Coc.Count > 0 && t.SoLuong > 0).ToList();
            if (coc.Count == 0) return;
            foreach (var g in coc.Where(t => t.CocTron).GroupBy(t => (t.CanhCoc, t.DaiCoc)))
            {
                // Cọc ly tâm: không đập đầu cọc; hàn nối các đoạn, đặt lồng thép và đổ bê tông lấp lòng cọc để liên kết với đài.
                double d = g.Key.CanhCoc, dai = g.Key.DaiCoc, trong = d - 2 * CocLyTam.Chon(d).Day;
                int noi = CocLyTam.SoDoan(d, dai) - 1;
                string mt = $"Ép trước cọc ống bê tông ly tâm dự ứng lực D{d:0} bằng máy ép robot thủy lực tự hành, đất cấp {(_c.CapDat <= 1 ? "I" : "II")}";
                foreach (var t in g)
                {
                    int n = t.Coc.Count * t.SoLuong;
                    _b.Them(HangMucKc.Coc, mt, "m", $"Đài {t.Ma}: {t.SoLuong} đài × {t.Coc.Count} cọc × L = {So.M(dai)}", n * dai / 1000, t.Ma, tt =>
                    { tt.DatSo("canh_coc", d); tt.DatSo("dai_coc", dai / 1000); tt.DatSo("cap_dat", Math.Min(2, _c.CapDat)); });
                    if (noi > 0) _b.Them(HangMucKc.Coc, $"Hàn nối cọc ly tâm D{d:0} (mặt bích đầu cọc)", "mối", $"Đài {t.Ma}: {n} cọc × {noi} mối (đoạn dài nhất {So.M(CocLyTam.Chon(d).DoanDaiNhat)})", n * noi, t.Ma);
                    _b.Them(HangMucKc.Coc, $"Đổ bê tông lấp lòng cọc ly tâm D{d:0}, sâu {So.Gon(_c.SauLapLongCocMm)}mm, {MoTaMac}", "m3",
                        $"Đài {t.Ma}: {n} cọc × π/4 × {So.M(trong)}² × {So.M(_c.SauLapLongCocMm)}", n * Math.PI / 4 * V(trong, trong, _c.SauLapLongCocMm), t.Ma, tt => { tt.DatSo("mac", _mac); tt.DatChu("da", "1x2"); });
                    double daiThanh = _c.SauLapLongCocMm + 35 * _c.PhiLongCoc, kgM = _c.PhiLongCoc * _c.PhiLongCoc * 0.00617;
                    _b.Them(HangMucKc.Coc, "Sản xuất, lắp dựng cốt thép móng, đường kính d≤18mm", "tấn",
                        $"Đài {t.Ma}, lồng thép đầu cọc: {n} cọc × {_c.SoThanhLongCoc} Ø{So.Gon(_c.PhiLongCoc)} × {So.M(daiThanh)} × {So.D(kgM, 3)} kg/m", n * _c.SoThanhLongCoc * daiThanh / 1000 * kgM / 1000, t.Ma, tt => tt.DatSo("d", _c.PhiLongCoc));
                }
            }
            foreach (var g in coc.Where(t => !t.CocTron).GroupBy(t => (t.CanhCoc, t.DaiCoc)))
            {
                double canh = g.Key.CanhCoc, dai = g.Key.DaiCoc;
                string ten = $"{So.Gon(canh / 10)}x{So.Gon(canh / 10)}cm";
                string mt = $"Ép trước cọc BTCT bằng máy ép, kích thước cọc {ten}, chiều dài cọc >4m, đất cấp {(_c.CapDat <= 1 ? "I" : "II")}";
                foreach (var t in g)
                {
                    int n = t.Coc.Count * t.SoLuong;
                    _b.Them(HangMucKc.Coc, mt, "m", $"Đài {t.Ma}: {t.SoLuong} đài × {t.Coc.Count} cọc × L = {So.M(dai)}", n * dai / 1000, t.Ma, tt =>
                    { tt.DatSo("canh_coc", canh); tt.DatSo("dai_coc", dai / 1000); tt.DatSo("cap_dat", Math.Min(2, _c.CapDat)); });
                    _b.Them(HangMucKc.Coc, $"Phá dỡ, đập đầu cọc {ten} để ngàm vào đài (đoạn {So.Gon(_c.DoanPhaDauCocMm)}mm)", "m3",
                        $"Đài {t.Ma}: {n} cọc × {So.M(canh)} × {So.M(canh)} × {So.M(_c.DoanPhaDauCocMm)}", n * V(canh, canh, _c.DoanPhaDauCocMm), t.Ma);
                }
            }
            _b.ThongBao.Add(coc.Any(t => t.CocTron)
                ? $"Cọc ly tâm: lồng thép và chiều sâu lấp lòng cọc là cấu tạo giả định ({_c.SoThanhLongCoc}Ø{So.Gon(_c.PhiLongCoc)}, {So.Gon(_c.SauLapLongCocMm)} mm); chưa tính mũi cọc, cọc thử, thí nghiệm nén tĩnh."
                : "Cọc: tính một đoạn liền theo chiều dài thiết kế, chưa tính mối nối, cọc thử, thí nghiệm nén tĩnh.");
        }

        // ───────────────────────────── móng ─────────────────────────────

        private void Mong()
        {
            double lot = _m.QuyTacKetCau.Mong.LopLot;
            foreach (var t in Kc.LoaiMong.Where(t => t.SoLuong > 0))
            {
                double lx = t.Bx + 200, ly = t.By + 200;
                bool rongLot = Math.Min(lx, ly) > 2500;
                _b.Them(HangMucKc.Mong, $"Bê tông lót móng, đá 4x6, mác {_c.MacBeTongLot}, rộng {(rongLot ? ">250cm" : "≤250cm")}", "m3",
                    $"Lót {t.Ma}: {Sl(t.SoLuong)}{M3(lx, ly, lot)}", t.SoLuong * V(lx, ly, lot), t.Ma, tt =>
                    { tt.DatSo("rong", Math.Min(lx, ly) / 1000); tt.DatSo("mac", _c.MacBeTongLot); tt.DatChu("da", "4x6"); });

                bool rong = Math.Min(t.Bx, t.By) > 2500;
                string loai = t.Loai switch { LoaiMongDinhVi.Coc => "đài cọc", LoaiMongDinhVi.Bang => "móng băng", _ => "móng đơn" };
                var mt = $"Bê tông móng, {MoTaMac}{MoTaTc}, rộng {(rong ? ">250cm" : "≤250cm")}";
                void Bt(string nd, double v) => _b.Them(HangMucKc.Mong, mt, "m3", nd, v, t.Ma, tt => { BeTong(tt); tt.DatSo("rong", Math.Min(t.Bx, t.By) / 1000); });
                Bt($"{t.Ma} ({loai}) – đế: {Sl(t.SoLuong)}{M3(t.Bx, t.By, t.H)}", t.SoLuong * V(t.Bx, t.By, t.H));
                if (t.Loai == LoaiMongDinhVi.Bang && t.SuonB > 0)
                    Bt($"{t.Ma} – sườn: {Sl(t.SoLuong)}{M3(t.Bx, t.SuonB, t.SuonH)}", t.SoLuong * V(t.Bx, t.SuonB, t.SuonH));
                double hCo = HCo(t);
                int nCo = SoCo(t);
                if (hCo > 0 && t.CoBx > 0)
                    Bt($"{t.Ma} – cổ móng: {Sl(t.SoLuong * nCo)}{M3(t.CoBx, t.CoBy, hCo)}", t.SoLuong * nCo * V(t.CoBx, t.CoBy, hCo));

                string vk = t.Loai == LoaiMongDinhVi.Bang ? "Ván khuôn móng băng" : "Ván khuôn móng cột";
                var mtVk = $"{vk}, ván khuôn {(_c.VanKhuonMong == "go" ? "gỗ" : _c.VanKhuonMong == "kim_loai" ? "kim loại" : "công nghiệp")}";
                void Vk(string nd, double m2) => _b.Them(HangMucKc.Mong, mtVk, "m2", nd, m2, t.Ma, tt => tt.DatChu("vk", _c.VanKhuonMong));
                Vk($"{t.Ma} – thành đế: {Sl(t.SoLuong)}2 × ({So.M(t.Bx)} + {So.M(t.By)}) × {So.M(t.H)}", t.SoLuong * 2 * (t.Bx + t.By) * t.H / 1e6);
                if (t.Loai == LoaiMongDinhVi.Bang && t.SuonB > 0)
                    Vk($"{t.Ma} – thành sườn: {Sl(t.SoLuong)}2 × {So.M(t.Bx)} × {So.M(t.SuonH)}", t.SoLuong * 2 * t.Bx * t.SuonH / 1e6);
                if (hCo > 0 && t.CoBx > 0)
                    Vk($"{t.Ma} – cổ móng: {Sl(t.SoLuong * nCo)}2 × ({So.M(t.CoBx)} + {So.M(t.CoBy)}) × {So.M(hCo)}", t.SoLuong * nCo * 2 * (t.CoBx + t.CoBy) * hCo / 1e6);
            }
        }

        /// <summary>Chiều dài giằng móng thông thuỷ: tim–tim trừ nửa cổ móng ở mỗi đầu.</summary>
        private List<(DamKc D, double L, double Tru)> LGiangThuc()
        {
            var kq = new List<(DamKc, double, double)>();
            foreach (var d in Kc.GiangMong)
            {
                bool docX = Math.Abs(d.X1 - d.X0) >= Math.Abs(d.Y1 - d.Y0);
                double tru = 0;
                foreach (var (x, y) in new[] { (d.X0, d.Y0), (d.X1, d.Y1) })
                {
                    var mg = Kc.Mong.FirstOrDefault(o => Math.Abs(o.X - x) < 1000 && Math.Abs(o.Y - y) < 1000);
                    var t = mg != null ? Kc.TimLoaiMong(mg.Ma) : null;
                    if (t != null) tru += (docX ^ mg!.Xoay ? t.CoBx : t.CoBy) / 2;
                }
                kq.Add((d, Math.Max(0, d.ChieuDai - tru), tru));
            }
            return kq;
        }

        private void GiangMong()
        {
            if (Kc.GiangMong.Count == 0) return;
            var td = Kc.GiangMongTd;
            var ds = LGiangThuc();
            double l = ds.Sum(x => x.L), tim = ds.Sum(x => x.D.ChieuDai), tru = ds.Sum(x => x.Tru);
            string nd = $"Giằng móng {td.Ten}: {ds.Count} đoạn, ΣL tim–tim {So.M(tim)} − cổ móng {So.M(tru)} = {So.M(l)}";
            double lot = _m.QuyTacKetCau.Mong.LopLot;
            _b.Them(HangMucKc.Mong, $"Bê tông lót móng, đá 4x6, mác {_c.MacBeTongLot}, rộng ≤250cm", "m3",
                $"Lót giằng móng: ({So.M(td.B)} + 0,20) × {So.M(l)} × {So.M(lot)}", V(td.B + 200, l, lot), "DGM", tt =>
                { tt.DatSo("rong", (td.B + 200) / 1000); tt.DatSo("mac", _c.MacBeTongLot); tt.DatChu("da", "4x6"); });
            _b.Them(HangMucKc.Mong, $"Bê tông giằng móng, {MoTaMac}{MoTaTc}", "m3", $"{nd} × {So.M(td.B)} × {So.M(td.H)}", V(td.B, td.H, l), "DGM",
                tt => { BeTong(tt); tt.DatSo("rong", td.B / 1000); });
            _b.Them(HangMucKc.Mong, $"Ván khuôn giằng móng, ván khuôn {(_c.VanKhuonMong == "go" ? "gỗ" : "kim loại")}", "m2", $"{nd} × 2 thành × {So.M(td.H)}", 2 * l * td.H / 1e6, "DGM",
                tt => tt.DatChu("vk", _c.VanKhuonMong == "go" ? "go" : "kim_loai"));
        }

        // ───────────────────────────── BTCT khung, văn phòng ─────────────────────────────

        private static double DoDai(KhungNgangKc k, ThanhKhung t)
        {
            var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
            return Math.Sqrt((b.Y - a.Y) * (b.Y - a.Y) + (b.Z - a.Z) * (b.Z - a.Z));
        }

        /// <summary>Mô tả ván khuôn khung; cao (m) tách dòng riêng khi vượt lớp định mức ≤16 m, để cấu kiện dưới 16 m không bị kéo theo.</summary>
        private string MoTaVkKhung(string cauKien, double cao) => $"Ván khuôn {cauKien}, ván khuôn {(_c.VanKhuonKhung == "go" ? "gỗ" : _c.VanKhuonKhung == "kim_loai" ? "kim loại" : "công nghiệp")}, cao {(cao <= 16 ? "≤16m" : "≤28m")}";

        /// <summary>Bề rộng cột trung bình theo phương ngang nhà, trừ vào chiều dài tim dầm chính.</summary>
        private double CanhCot(bool ngangNha) => Kc.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct).Select(c => (c.Cot.Loai == Core.CauHinh.LoaiCot.Hoi) == ngangNha ? c.TietDien.B : c.TietDien.H).DefaultIfEmpty(0).Average();

        private void Btct()
        {
            // Cột BTCT (khung BTCT, cột hồi BTCT, cột văn phòng).
            foreach (var g in Kc.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct && c.ChieuDai > 0).GroupBy(c => (c.Ma, c.TietDien.Ten)))
            {
                var td = g.First().TietDien;
                double a = td.B * td.H / 1e6, cao = g.Max(c => c.ZDinh) / 1000;
                int n = g.Count();
                double l = g.Average(c => c.ChieuDai);
                if (Kc.NhieuTang && Kc.VatLieuKhung == VatLieuKc.Btct && g.First().Cot.Loai != Core.CauHinh.LoaiCot.VanPhong)
                {
                    // Nhà nhiều tầng đổ từng tầng: bê tông, ván khuôn cột tách theo tầng (định mức theo cao độ đỉnh đoạn cột, tiến độ theo tầng).
                    foreach (var d in Kc.DoanCotTheoTang(g.First()))
                    {
                        double caoT = d.Z1 / 1000;
                        _b.Them(HangMucKc.Btct, $"Bê tông cột, tiết diện {(a <= 0.1 ? "≤0,1m2" : ">0,1m2")}, cao {(caoT <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                            $"Cột {g.Key.Ma} {td.Ten} tầng {d.Tang}: {Sl(n)}{M3(td.B, td.H, d.Dai)} (từ {So.M(d.Z0)} đến {So.M(d.Z1)})", n * V(td.B, td.H, d.Dai), "COT-" + g.Key.Ma, tt => { BeTong(tt); tt.DatSo("td", a); tt.DatSo("cao", caoT); });
                        _b.Them(HangMucKc.Btct, MoTaVkKhung("cột vuông, chữ nhật", caoT), "m2", $"Cột {g.Key.Ma} tầng {d.Tang}: {Sl(n)}2 × ({So.M(td.B)} + {So.M(td.H)}) × {So.M(d.Dai)}",
                            n * 2 * (td.B + td.H) * d.Dai / 1e6, "COT-" + g.Key.Ma, tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", caoT); });
                    }
                    continue;
                }
                string mt = $"Bê tông cột, tiết diện {(a <= 0.1 ? "≤0,1m2" : ">0,1m2")}, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}";
                _b.Them(HangMucKc.Btct, mt, "m3", $"Cột {g.Key.Ma} {td.Ten}: {Sl(n)}{M3(td.B, td.H, l)} (từ mặt móng {So.M(g.First().ZChan)} đến {So.M(g.First().ZDinh)})",
                    n * V(td.B, td.H, l), "COT-" + g.Key.Ma, tt => { BeTong(tt); tt.DatSo("td", a); tt.DatSo("cao", cao); });
                _b.Them(HangMucKc.Btct, MoTaVkKhung("cột vuông, chữ nhật", cao), "m2", $"Cột {g.Key.Ma}: {Sl(n)}2 × ({So.M(td.B)} + {So.M(td.H)}) × {So.M(l)}",
                    n * 2 * (td.B + td.H) * l / 1e6, "COT-" + g.Key.Ma, tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
            }
            // Dầm mái BTCT (khung BTCT).
            if (Kc.VatLieuKhung == VatLieuKc.Btct && Kc.KhungNgang.Count > 0)
            {
                var td = Kc.Keo;
                double tong = 0, zMax = 0;
                foreach (var k in Kc.KhungNgang)
                    foreach (var t in k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo))
                    { tong += DoDai(k, t); zMax = Math.Max(zMax, Math.Max(k.TimNut(t.NutDau).Z, k.TimNut(t.NutCuoi).Z)); }
                double cao = zMax / 1000;
                string mt = $"Bê tông xà dầm, giằng – dầm khung, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}";
                _b.Them(HangMucKc.Btct, mt, "m3", $"Dầm mái {td.Ten}: {Kc.KhungNgang.Count} khung, ΣL theo tim {So.M(tong)} × {So.M(td.B)} × {So.M(td.H)}",
                    V(td.B, td.H, tong), "KEO", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                _b.Them(HangMucKc.Btct, MoTaVkKhung("xà dầm, giằng", cao), "m2", $"Dầm mái: ΣL {So.M(tong)} × (2 × {So.M(td.H)} + {So.M(td.B)})",
                    tong * (2 * td.H + td.B) / 1e6, "KEO", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                _b.ThongBao.Add("Dầm mái BTCT tính như đổ tại chỗ theo tiết diện chữ nhật của mô hình; nếu dùng dầm/kèo đúc sẵn ƯLT thì thay bằng dòng mua + lắp dựng cấu kiện.");
            }
            // Xưởng nhiều tầng: sàn BTCT trên dầm thép (ván khuôn/tôn sàn), dốc xe BTCT (bản, dầm, cột).
            if (Kc.NhieuTang)
            {
                double hs = Kc.SanXuongDay;
                foreach (var g in Kc.OSanXuong.GroupBy(o => (o.Tang, o.Z)).OrderBy(g => g.Key.Tang))
                {
                    double dt = g.Sum(o => (o.X1 - o.X0) * (o.Y1 - o.Y0)) / 1e6, cao = g.Key.Z / 1000;
                    _b.Them(HangMucKc.Btct, $"Bê tông sàn mái, sàn xưởng, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                        $"Sàn tầng {g.Key.Tang} ({So.M(g.Key.Z)}): {So.D(dt, 1)} m² (đã trừ lỗ buồng thang) × {So.M(hs)}", dt * hs / 1000, "SANX", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                    if (Kc.VatLieuKhung != VatLieuKc.Btct) GhiHamLuong(NhomThep.San, $"Sàn tầng {g.Key.Tang}", dt * hs / 1000, cao); // khung BTCT: có bảng thống kê thép sàn
                    _b.Them(HangMucKc.Btct, MoTaVkKhung("sàn mái, sàn", cao), "m2", $"Sàn tầng {g.Key.Tang}: {So.D(dt, 1)} m²",
                        dt, "SANX", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                }
                // Khung BTCT: dầm sàn đổ cùng sàn, tính phần dưới bản, bề dài trừ bề rộng cột (dầm chính) và dầm chính (dầm phụ).
                if (Kc.VatLieuKhung == VatLieuKc.Btct)
                    foreach (var (ds, td, ten) in new[] { (Kc.DamSanChinh, Kc.DamChinhSan, "dầm chính"), (Kc.DamSanPhu, Kc.DamPhuSan, "dầm phụ") })
                        foreach (var g in ds.GroupBy(d => d.Tang).OrderBy(g => g.Key))
                        {
                            bool chinh = ReferenceEquals(ds, Kc.DamSanChinh);
                            double truMoi = chinh ? CanhCot(true) : Kc.DamChinhSan.B, tim = g.Sum(d => d.ChieuDai), l = g.Sum(d => Math.Max(0, d.ChieuDai - truMoi));
                            double cao = g.Max(d => d.ZTren) / 1000, hd = Math.Max(0, td.H - hs);
                            string dg = $"Dầm sàn tầng {g.Key} – {ten} {td.Ten}: {g.Count()} đoạn, ΣL tim {So.M(tim)} − {(chinh ? "cột" : "dầm chính")} {So.M(tim - l)} = {So.M(l)}";
                            _b.Them(HangMucKc.Btct, $"Bê tông xà dầm, giằng – dầm các tầng xưởng, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                                $"{dg} × {So.M(td.B)} × ({So.M(td.H)} − sàn {So.M(hs)})", V(td.B, hd, l), chinh ? "DCS" : "DPS", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                            // Đáy dầm đã nằm trong diện tích ván khuôn sàn (đo theo mặt bằng), chỉ cộng hai thành.
                            _b.Them(HangMucKc.Btct, MoTaVkKhung("xà dầm, giằng", cao), "m2", $"{dg} × 2 thành × {So.M(hd)} (đáy dầm tính trong ván khuôn sàn)",
                                l * 2 * hd / 1e6, chinh ? "DCS" : "DPS", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                        }
                if (Kc.CotDocXe.Count > 0)
                {
                    var tc = Kc.TdCotDoc; double lc = Kc.CotDocXe.Sum(c => c.ChieuDai), caoC = Kc.CotDocXe.Max(c => c.Z1) / 1000;
                    _b.Them(HangMucKc.Btct, $"Bê tông cột, tiết diện {(tc.B * tc.H / 1e6 <= 0.1 ? "≤0,1m2" : ">0,1m2")}, cao {(caoC <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                        $"Cột dốc xe {tc.Ten}: {Kc.CotDocXe.Count} cột, ΣL {So.M(lc)}", V(tc.B, tc.H, lc), "DOCXE", tt => { BeTong(tt); tt.DatSo("td", tc.B * tc.H / 1e6); tt.DatSo("cao", caoC); });
                    GhiHamLuong(NhomThep.Cot, $"Cột dốc xe {tc.Ten}", V(tc.B, tc.H, lc), caoC);
                    _b.Them(HangMucKc.Btct, MoTaVkKhung("cột vuông, chữ nhật", caoC), "m2", $"Cột dốc xe: ΣL {So.M(lc)} × 2 × ({So.M(tc.B)} + {So.M(tc.H)})",
                        lc * 2 * (tc.B + tc.H) / 1e6, "DOCXE", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", caoC); });
                    var td = Kc.TdDamDoc; double ld = Kc.DamDocXe.Sum(d => d.ChieuDai), hd = Math.Max(0, td.H - Kc.DayBanDoc), caoD = Kc.DamDocXe.Max(d => Math.Max(d.Z0, d.Z1)) / 1000;
                    _b.Them(HangMucKc.Btct, $"Bê tông xà dầm, giằng – dầm dốc xe, cao {(caoD <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                        $"Dầm dốc xe {td.Ten}: {Kc.DamDocXe.Count} đoạn, ΣL {So.M(ld)} × {So.M(td.B)} × ({So.M(td.H)} − bản {So.M(Kc.DayBanDoc)})", V(td.B, hd, ld), "DOCXE", tt => { BeTong(tt); tt.DatSo("cao", caoD); });
                    GhiHamLuong(NhomThep.Dam, $"Dầm dốc xe {td.Ten}", V(td.B, hd, ld), caoD);
                    _b.Them(HangMucKc.Btct, MoTaVkKhung("xà dầm, giằng", caoD), "m2", $"Dầm dốc xe: ΣL {So.M(ld)} × (2 × {So.M(hd)} + {So.M(td.B)})",
                        ld * (2 * hd + td.B) / 1e6, "DOCXE", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", caoD); });
                    var dx = _m.KienTruc.NhieuTang?.DocXe;
                    if (dx != null)
                    {
                        double rong = Math.Abs(dx.YNgoai - dx.YTrong), lb = dx.Doan.Sum(d => Math.Sqrt(d.ChieuDai * d.ChieuDai + (d.Z1 - d.Z0) * (d.Z1 - d.Z0)));
                        _b.Them(HangMucKc.Btct, $"Bê tông sàn mái, sàn xưởng, cao {(caoD <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                            $"Bản dốc xe + sân đỗ: ΣL theo mặt dốc {So.M(lb)} × rộng {So.M(rong)} × {So.M(Kc.DayBanDoc)}", lb * rong * Kc.DayBanDoc / 1e9, "DOCXE", tt => { BeTong(tt); tt.DatSo("cao", caoD); });
                        GhiHamLuong(NhomThep.San, "Bản dốc xe + sân đỗ", lb * rong * Kc.DayBanDoc / 1e9, caoD);
                        _b.Them(HangMucKc.Btct, MoTaVkKhung("sàn mái, sàn", caoD), "m2", $"Bản dốc xe: {So.M(lb)} × {So.M(rong)}", lb * rong / 1e6, "DOCXE", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", caoD); });
                    }
                }
                _b.ThongBao.Add(Kc.VatLieuKhung == VatLieuKc.Btct
                    ? "Xưởng nhiều tầng khung BTCT: sàn tính theo ô sàn đã trừ lỗ buồng thang, dầm sàn tính phần dưới bản, cốt thép theo bảng thống kê thép; chưa tính vách, dầm quanh buồng thang và thép dốc xe theo hàm lượng (nếu có)."
                    : "Xưởng nhiều tầng: sàn BTCT tính theo ô sàn đã trừ lỗ buồng thang; cốt thép sàn và dốc xe chưa thiết kế nên tính SƠ BỘ theo hàm lượng (cấu hình ketCau.hamLuongThep…); chưa tính buồng thang BTCT, gờ chắn bánh.");
            }
            // Dầm, sàn văn phòng.
            if (Kc.DamVanPhong.Count > 0)
            {
                double hs = Kc.SanDay;
                foreach (var g in Kc.DamVanPhong.GroupBy(d => d.Tang).OrderBy(g => g.Key))
                {
                    var td = g.First().TietDien;
                    double l = g.Sum(d => d.ChieuDai), cao = g.Max(d => d.ZTren) / 1000, hd = Math.Max(0, td.H - hs);
                    string mt = $"Bê tông xà dầm, giằng – dầm văn phòng, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}";
                    _b.Them(HangMucKc.Btct, mt, "m3", $"Dầm sàn tầng {g.Key} ({So.M(g.First().ZTren)}) {td.Ten}: {g.Count()} đoạn, ΣL {So.M(l)} × {So.M(td.B)} × ({So.M(td.H)} − sàn {So.M(hs)})",
                        V(td.B, hd, l), "DVP", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                    _b.Them(HangMucKc.Btct, MoTaVkKhung("xà dầm, giằng", cao), "m2", $"Dầm sàn tầng {g.Key}: ΣL {So.M(l)} × (2 × {So.M(hd)} + {So.M(td.B)})",
                        l * (2 * hd + td.B) / 1e6, "DVP", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                }
                if (Kc.PhamViVanPhong is (double x0, double y0, double x1, double y1) && hs > 0)
                    foreach (var (tang, z) in Kc.SanVanPhong)
                    {
                        double cao = z / 1000;
                        _b.Them(HangMucKc.Btct, $"Bê tông sàn mái, sàn văn phòng, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                            $"Sàn tầng {tang} ({So.M(z)}): {M3(x1 - x0, y1 - y0, hs)}", V(x1 - x0, y1 - y0, hs), "SAN", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                        _b.Them(HangMucKc.Btct, MoTaVkKhung("sàn mái, sàn", cao), "m2", $"Sàn tầng {tang}: {So.M(x1 - x0)} × {So.M(y1 - y0)}",
                            (x1 - x0) * (y1 - y0) / 1e6, "SAN", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                    }
                _b.ThongBao.Add("Văn phòng: sàn tính kín phạm vi khối văn phòng (chưa trừ lỗ cầu thang); dầm tính theo chiều dài tim lưới, trừ phần sàn; chưa tính giằng tường.");
            }
        }

        /// <summary>Lanh tô cửa tường xây: bê tông, ván khuôn (hai thành và đáy trên lỗ cửa). Cốt thép nằm trong bảng thống kê cốt thép;
        /// phần khối xây lanh tô chiếm chỗ đã trừ ở phần tường.</summary>
        private void LanhTo()
        {
            foreach (var l in Kc.LanhTo)
                foreach (var g in l.Cua.GroupBy(c => (Rong: Math.Round(c.Rong), Thap: l.ZMat[c] <= 6000)).OrderBy(g => g.Key.Rong))
                {
                    int n = g.Count(); double dai = g.Key.Rong + 2 * LanhToKc.Goi, cao = g.Max(c => l.ZMat[c]) / 1000;
                    string ten = $"Lanh tô {l.Ma}, cửa rộng {So.M(g.Key.Rong)}";
                    _b.Them(HangMucKc.Btct, $"Bê tông xà dầm, giằng – lanh tô, cao {(cao <= 6 ? "≤6m" : "≤28m")}, {MoTaMac}{MoTaTc}", "m3",
                        $"{ten}: {Sl(n)}{M3(dai, l.DayTuong, l.Cao)}", n * V(dai, l.DayTuong, l.Cao), "LANHTO", tt => { BeTong(tt); tt.DatSo("cao", cao); });
                    _b.Them(HangMucKc.Btct, MoTaVkKhung("xà dầm, giằng", cao), "m2", $"{ten}: {Sl(n)}(2 × {So.M(dai)} × {So.M(l.Cao)} + {So.M(g.Key.Rong)} × {So.M(l.DayTuong)})",
                        n * (2 * dai * l.Cao + g.Key.Rong * l.DayTuong) / 1e6, "LANHTO", tt => { tt.DatChu("vk", _c.VanKhuonKhung); tt.DatSo("cao", cao); });
                }
        }

        // ───────────────────────────── cốt thép ─────────────────────────────

        private enum NhomThep { Mong, Cot, Dam, San, Thang }

        private void CotThep()
        {
            if (Kc.ThongKeCotThep.Count == 0) return;
            double caoCot = Kc.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct).Select(c => c.ZDinh / 1000).DefaultIfEmpty(0).Max();
            double caoDam = Math.Max(caoCot, Kc.DamVanPhong.Select(d => d.ZTren).Concat(Kc.LanhTo.SelectMany(l => l.ZMat.Values)).Select(z => z / 1000).DefaultIfEmpty(0).Max());
            double caoSan = Kc.SanVanPhong.Select(s => s.Z / 1000).Concat(Kc.SanXuong.Select(s => s.Z / 1000)).DefaultIfEmpty(0).Max();
            NhomThep Nhom(ThanhThep t) =>
                t.CauKien.StartsWith("Móng") || t.CauKien.StartsWith("Giằng móng") ? NhomThep.Mong
                : t.CauKien.StartsWith("Cột") ? NhomThep.Cot
                : t.CauKien.StartsWith("Sàn") ? NhomThep.San
                : t.CauKien.StartsWith("Cầu thang") ? NhomThep.Thang
                : NhomThep.Dam;
            (string Ten, double Cao, string Ck) Thong(NhomThep n) => n switch
            {
                NhomThep.Mong => ("móng", 0, HangMucKc.Mong),
                NhomThep.Cot => ("cột, trụ", caoCot, HangMucKc.Btct),
                NhomThep.San => ("sàn mái, sàn", caoSan, HangMucKc.Btct),
                NhomThep.Thang => ("cầu thang", _m.KienTruc.CauThang.Max(t => t.ZDinh) / 1000, HangMucKc.Btct),
                _ => ("xà dầm, giằng", caoDam, HangMucKc.Btct),
            };
            foreach (var g in Kc.ThongKeCotThep.Where(t => t.TongKg > 0).GroupBy(t => (Nhom(t), Lop(t.Phi, Nhom(t)))).OrderBy(g => g.Key.Item1).ThenBy(g => g.Key.Item2))
            {
                var (ten, cao, hm) = Thong(g.Key.Item1);
                string lop = g.Key.Item2;
                double phiChinh = g.GroupBy(t => t.Phi).OrderByDescending(x => x.Sum(t => t.TongKg)).First().Key;
                string caoMt = g.Key.Item1 == NhomThep.Mong ? "" : $", cao {(cao <= 6 ? "≤6m" : "≤28m")}";
                string mt = $"Sản xuất, lắp dựng cốt thép {ten}, đường kính {lop}{caoMt}";
                foreach (var t in g)
                    _b.Them(hm, mt, "tấn", $"{t.CauKien} – thanh {t.SoHieu} Ø{So.Gon(t.Phi)}: {t.SoCauKien} ck × {t.SoThanhMotCk} thanh × {So.M(t.DaiMotThanh)} × {So.D(t.KgM, 3)} kg/m = {So.D(t.TongKg, 1)} kg",
                        t.TongKg / 1000, t.CauKien, tt => { tt.DatSo("d", phiChinh); if (g.Key.Item1 != NhomThep.Mong) tt.DatSo("cao", cao); });
            }
            _b.ThongKeKiemTra("Cốt thép (tấn) theo bảng thống kê thép bản vẽ KC", Kc.ThongKeCotThep.Sum(t => t.TongKg) / 1000);
        }

        /// <summary>Lớp đường kính của mã cốt thép: móng/cột/dầm ≤10, ≤18, >18; sàn ≤10, >10.</summary>
        private static string Lop(double phi, NhomThep n) =>
            n is NhomThep.San or NhomThep.Thang ? (phi <= 10 ? "d≤10mm" : "d>10mm") : phi <= 10 ? "d≤10mm" : phi <= 18 ? "d≤18mm" : "d>18mm";

        // ───────────────────────────── kết cấu thép ─────────────────────────────

        private Dictionary<string, TietDienKc> TietDienTheoTen()
        {
            var d = new Dictionary<string, TietDienKc>(StringComparer.OrdinalIgnoreCase);
            void T(TietDienKc? t) { if (t != null && t.Ten.Length > 0 && !d.ContainsKey(t.Ten)) d[t.Ten] = t; }
            foreach (var t in new[] { Kc.CotBien, Kc.CotGiua, Kc.CotHoi, Kc.Keo, Kc.Nach, Kc.DamCauTruc, Kc.XaGoMai, Kc.XaGoTuong, Kc.GiangMai, Kc.GiangCot, Kc.GiangCotDuoi, Kc.ThanhChong, Kc.ThanhChongXaGo }) T(t);
            // Cột vát: tiết diện trung bình theo chiều cao cột (chu vi, khối lượng đều thay đổi tuyến tính).
            foreach (var c in Kc.Cot.Where(c => c.TietDienChan != null))
                if (!d.ContainsKey(c.TenTietDien)) d[c.TenTietDien] = CotVat.TheoTyLe(c.TietDienChan!, c.TietDien, 1 - (c.ZHetVat - c.ZBatDauVat) / c.ChieuDai / 2);
            foreach (var c in Kc.Cot) T(c.TietDien);
            foreach (var n in Kc.NocGio) { T(n.Khung); T(n.XaGoDo); foreach (var g in n.Giang.Concat(n.DamPhu)) T(g.TietDien); }
            if (Kc.ChanMai is { } cm) { T(cm.Tru); T(cm.XaGo); }
            T(Kc.ChongXien?.TietDien);
            foreach (var x in Kc.GiangCotDs.Concat(Kc.GiangMaiDs).Concat(Kc.ThanhChongDs).Concat(Kc.ThanhChongXaGoDs)) T(x.TietDien);
            return d;
        }

        /// <summary>Chu vi bề mặt cần sơn của tiết diện (mm/m dài), cả hai mặt bản thép.</summary>
        public static double ChuViSon(TietDienKc t) => t.Dang switch
        {
            DangTietDien.I => 2 * t.H + 4 * t.B - 2 * t.Tw,
            DangTietDien.C or DangTietDien.Z => 2 * t.H + 4 * t.B + 4 * t.Tf,
            DangTietDien.Tron or DangTietDien.Ong => Math.PI * t.H,
            DangTietDien.L => 4 * t.B * Math.Max(1, t.Ten.Length > 0 && char.IsDigit(t.Ten[0]) ? t.Ten[0] - '0' : 1),
            _ => 0,
        };

        private void ThepHinh()
        {
            var ds = Kc.ThongKeThepHinh;
            if (ds.Count == 0) return;
            var tdTen = TietDienTheoTen();
            double tyLe = _c.TyLeBanMaLienKet / 100;
            var k = Kc.KhungDienHinh;
            var yCot = k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).Select(t => k.TimNut(t.NutCuoi).Y).Distinct().OrderBy(y => y).ToList();
            double nhip = yCot.Count > 1 ? yCot.Zip(yCot.Skip(1), (a, b) => b - a).Max() / 1000 : 0;
            string kd = nhip <= 18 ? "≤18m" : nhip <= 24 ? "≤24m" : ">24m";
            string macThep = _m.QuyTacKetCau.Thep.MacThep;
            var son = new List<(string Nd, double M2, string Ng)>();

            void SonDong(DongThepHinh d, TietDienKc? td, double kg)
            {
                if (!_c.SonKetCauThep || td == null || td.KgM <= 0) return;
                double cv = ChuViSon(td);
                if (cv <= 0) return;
                double m2kg = cv / 1000 / td.KgM;
                son.Add(($"{d.CauKien} {d.TietDien}: {So.D(kg, 1)} kg × {So.D(m2kg, 4)} m²/kg (chu vi {So.D(cv / 1000, 3)} m / {So.D(td.KgM, 2)} kg/m)", kg * m2kg, d.CauKien));
            }
            TietDienKc? Tim(string ten) => tdTen.TryGetValue(ten, out var t) ? t : null;
            string ChiTiet(DongThepHinh d) =>
                d.SoLuong > 1 || d.DaiMotCk != 1000 ? $"{d.CauKien} {d.TietDien}: {d.SoLuong} × {So.M(d.DaiMotCk)} × {So.D(d.KgM, 2)} kg/m = {So.D(d.TongKg, 1)} kg"
                : $"{d.CauKien} {d.TietDien}: {So.D(d.TongKg, 1)} kg";

            var cot = ds.Where(d => d.Nhom == "Khung" && d.CauKien.StartsWith("Cột")).ToList();
            var vai = ds.Where(d => d.Nhom == "Khung" && d.CauKien.StartsWith("Vai")).ToList();
            var keo = ds.Where(d => d.Nhom == "Khung" && d.CauKien.StartsWith("Kèo")).ToList();
            var banDe = ds.Where(d => d.Nhom == "Chân cột" && !d.CauKien.StartsWith("Bu lông")).ToList();
            var buLong = ds.Where(d => d.Nhom == "Chân cột" && d.CauKien.StartsWith("Bu lông")).ToList();
            // Dầm cầu trục và chặn cuối ray (khối thép tổ hợp hàn trên dầm) cùng công tác sản xuất, lắp dựng kết cấu đường cầu trục.
            var damCt = ds.Where(d => d.Nhom == "Cầu trục" && (d.CauKien.StartsWith("Dầm") || d.CauKien.StartsWith("Chặn"))).ToList();
            var ray = ds.Where(d => d.Nhom == "Cầu trục" && d.CauKien.StartsWith("Ray")).ToList();
            var xaGo = ds.Where(d => d.CauKien.StartsWith("Xà gồ")).ToList();
            var damSan = ds.Where(d => d.Nhom == "Sàn tầng").ToList();
            var khungNg = ds.Where(d => d.Nhom == "Nóc gió" && !d.CauKien.StartsWith("Xà gồ") && !d.CauKien.StartsWith("Bu lông")).ToList();
            var buLongNg = ds.Where(d => d.Nhom == "Nóc gió" && d.CauKien.StartsWith("Bu lông")).ToList();
            var giang = ds.Except(khungNg).Except(buLongNg).Except(damSan).Except(cot).Except(vai).Except(keo).Except(banDe).Except(buLong).Except(damCt).Except(ray).Except(xaGo).ToList();

            // Cột (gồm vai, bản đế, sườn đế, chốt chịu cắt, bản mã ước tính).
            if (cot.Count + vai.Count > 0)
            {
                var dg = new List<(string, double, string)>();
                bool hinh = Kc.CotBien.CanNong;
                foreach (var d in cot) { dg.Add((ChiTiet(d), d.TongKg / 1000, d.CauKien)); SonDong(d, Tim(d.TietDien), d.TongKg); }
                foreach (var d in vai) { dg.Add((ChiTiet(d), d.TongKg / 1000, d.CauKien)); SonDong(d, Kc.CotBien, d.TongKg); }
                foreach (var d in banDe) dg.Add((ChiTiet(d), d.TongKg / 1000, d.CauKien));
                double goc = cot.Sum(d => d.TongKg) + vai.Sum(d => d.TongKg);
                if (tyLe > 0) dg.Add(($"Bản mã, sườn, mặt bích, chi tiết liên kết cột (ước tính {So.Gon(tyLe * 100)} % × {So.D(goc, 1)} kg)", goc * tyLe / 1000, "lien-ket"));
                foreach (var (nd, t, ng) in dg)
                {
                    _b.Them(HangMucKc.ThepKhung, $"Sản xuất cột thép {(hinh ? "bằng thép hình H cán nóng" : "tổ hợp từ thép tấm (tiết diện I)")}, thép {macThep}", "tấn", nd, t, ng, tt => tt.DatChu("cot_thep", hinh ? "thep_hinh" : "to_hop"));
                    _b.Them(HangMucKc.ThepKhung, "Lắp dựng cột thép các loại", "tấn", nd, t, ng);
                }
            }
            if (keo.Count > 0)
            {
                var dg = new List<(string, double, string)>();
                foreach (var d in keo) { dg.Add((ChiTiet(d), d.TongKg / 1000, d.CauKien)); SonDong(d, Kc.Keo, d.TongKg); }
                double goc = keo.Sum(d => d.TongKg);
                if (tyLe > 0) dg.Add(($"Bản mã đầu kèo, mối nối, sườn, chi tiết liên kết kèo (ước tính {So.Gon(tyLe * 100)} % × {So.D(goc, 1)} kg)", goc * tyLe / 1000, "lien-ket"));
                foreach (var (nd, t, ng) in dg)
                {
                    _b.Them(HangMucKc.ThepKhung, $"Sản xuất vì kèo thép tổ hợp, khẩu độ {kd}, thép {macThep}", "tấn", nd, t, ng, tt => tt.DatSo("khau_do", nhip));
                    _b.Them(HangMucKc.ThepKhung, $"Lắp dựng vì kèo thép, khẩu độ {kd}", "tấn", nd, t, ng, tt => tt.DatSo("khau_do", nhip));
                }
                if (tyLe > 0) _b.ThongBao.Add($"Kết cấu thép: bản mã, sườn, mặt bích, chi tiết liên kết chưa tính trong mô hình (tờ liên kết là cấu tạo) – tạm cộng {So.Gon(tyLe * 100)} % khối lượng cột + kèo + vai (cấu hình ketCau.tyLeBanMaLienKet).");
            }
            foreach (var d in damCt)
            {
                _b.Them(HangMucKc.ThepKhung, "Sản xuất dầm cầu trục thép tổ hợp", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                _b.Them(HangMucKc.ThepKhung, "Lắp dựng dầm cầu trục thép", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                SonDong(d, d.CauKien.StartsWith("Chặn") ? Kc.ChanCuoiRay : Kc.DamCauTruc, d.TongKg);
            }
            foreach (var d in ray)
                _b.Them(HangMucKc.ThepKhung, $"Cung cấp, lắp đặt ray cầu trục {d.TietDien}", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
            foreach (var d in buLong)
            {
                var dk = d.TietDien.Split(' ')[0];
                _b.Them(HangMucKc.ThepKhung, $"Lắp đặt bu lông neo móng {dk} chân cột", "cái", $"{d.CauKien} {d.TietDien}: {d.SoLuong} bộ", d.SoLuong, d.CauKien);
            }
            foreach (var d in giang)
            {
                _b.Them(HangMucKc.ThepMai, "Sản xuất xà, dầm, giằng thép (giằng mái, giằng cột, thanh chống)", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                _b.Them(HangMucKc.ThepMai, "Lắp dựng xà, dầm, giằng thép (giằng mái, giằng cột, thanh chống)", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                SonDong(d, Tim(d.TietDien), d.TongKg);
            }
            // Nóc gió: bản đế, sườn, bản bích, bản mã đã kê từng tấm nên không cộng tỷ lệ bản mã ước tính.
            foreach (var d in khungNg)
            {
                _b.Them(HangMucKc.ThepMai, $"Sản xuất xà, dầm, giằng thép (khung nóc gió), thép {macThep}", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                _b.Them(HangMucKc.ThepMai, "Lắp dựng xà, dầm, giằng thép (khung nóc gió)", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                SonDong(d, Tim(d.TietDien), d.TongKg);
            }
            if (buLongNg.Count > 0) _b.ThongBao.Add($"Nóc gió: {buLongNg.Sum(d => d.SoLuong)} bộ bu lông có trong bảng thống kê bản vẽ KC; dự toán không tách dòng riêng, như bu lông liên kết của khung chính.");
            foreach (var d in damSan)
            {
                _b.Them(HangMucKc.ThepKhung, $"Sản xuất dầm thép tổ hợp (dầm sàn tầng), thép {macThep}", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                _b.Them(HangMucKc.ThepKhung, "Lắp dựng dầm thép sàn tầng", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                SonDong(d, Tim(d.TietDien) ?? (d.CauKien.Contains("chính") ? Kc.DamChinhSan : Kc.DamPhuSan), d.TongKg);
            }
            foreach (var d in xaGo)
            {
                _b.Them(HangMucKc.ThepMai, "Lắp dựng xà gồ thép (thép cán nguội mạ kẽm)", "tấn", ChiTiet(d), d.TongKg / 1000, d.CauKien);
                if (_c.SonXaGo) SonDong(d, Tim(d.TietDien), d.TongKg);
            }
            foreach (var (nd, m2, ng) in son)
                _b.Them(HangMucKc.Son, "Sơn sắt thép kết cấu bằng sơn tổng hợp, 1 nước chống gỉ 2 nước phủ", "m2", nd, m2, ng);
            _b.ThongKeKiemTra("Thép hình (tấn) theo bảng thống kê thép bản vẽ KC", ds.Where(d => !d.CauKien.StartsWith("Bu lông")).Sum(d => d.TongKg) / 1000);
        }
    }
}
