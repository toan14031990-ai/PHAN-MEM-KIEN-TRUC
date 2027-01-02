using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ "CHI TIẾT CỔ MÓNG, GIẰNG MÓNG": mặt cắt ngang từng loại cổ móng (thép dọc, đai, bu lông neo), mặt cắt dọc giằng móng giữa hai cổ móng
    /// và mặt cắt ngang giằng. Thép lấy từ mô hình nên khớp bảng thống kê cốt thép.</summary>
    public sealed class ChiTietCoMongKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT CỔ MÓNG, GIẰNG MÓNG";
        public ChiTietCoMongKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, ChiTietLienKetKc.ChuLon(c, tc), tc) { }
        public static bool CanLap(MoHinhKetCau kc) => KieuCo(kc).Count > 0 || CoGiang(kc);
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] TlCo = { 10, 15, 20, 25, 30 }, TlGiang = { 20, 25, 30, 40, 50 };
        protected override bool OCanDoi => true;
        protected override int SoMuc => TlCo.Length;
        private const int SoKieuVe = 8;
        /// <summary>Bước đai cổ móng, bước đai giằng móng như trong thống kê cốt thép.</summary>
        private const double DaiCo = 150, DaiGiang = 200, BaoVeGiang = 30;
        private double C => _m.QuyTacKetCau.CotThep.LopBaoVeMong;
        private double PhiDai => _m.QuyTacKetCau.CotThep.DaiPhi;

        private static bool CoGiang(MoHinhKetCau kc) => kc.GiangMong.Count > 0 && kc.ThepTietDien.ContainsKey("DGM");

        /// <summary>Các kiểu cổ móng khác nhau về kích thước, thép, bu lông; mỗi kiểu kèm mã các móng dùng nó.</summary>
        private static List<(LoaiMongKc Mong, BoTriThepTietDien Thep, string Ma)> KieuCo(MoHinhKetCau kc) => kc.LoaiMong
            .Where(t => t.Loai != LoaiMongDinhVi.Bang && kc.ThepTietDien.ContainsKey("CO-" + t.Ma)).Select(t => (Mong: t, Thep: kc.ThepTietDien["CO-" + t.Ma]))
            .GroupBy(x => (Math.Round(x.Mong.CoBx), Math.Round(x.Mong.CoBy), x.Thep.SoThanhCanhB, x.Thep.SoThanhCanhH, x.Thep.PhiCot,
                Bl: x.Mong.ChanCot == null ? "" : x.Mong.ChanCot.DuongKinh + ":" + string.Join(";", x.Mong.ChanCot.BuLong.OrderBy(p => p.X).ThenBy(p => p.Y).Select(p => $"{p.X:0},{p.Y:0}"))))
            .Select(g => (g.First().Mong, g.First().Thep, string.Join(", ", g.Select(x => x.Mong.Ma)))).ToList();

        protected override List<Hinh> TaoHinh(int muc)
        {
            var ds = KieuCo(KC).Take(SoKieuVe).Select(k => HinhCo(k.Mong, k.Thep, k.Ma, TlCo[muc])).ToList();
            if (CoGiang(KC)) { ds.Add(HinhDocGiang(TlGiang[muc])); ds.Add(HinhNgangGiang(TlCo[muc])); }
            return ds;
        }

        private Hinh HinhCo(LoaiMongKc t, BoTriThepTietDien co, string ma, int tl)
        {
            double a = t.CoBx / 2, b = t.CoBy / 2, d = PhiDai, r = co.PhiCot / 2;
            var h = OHinh($"MẶT CẮT CỔ MÓNG {ma}", tl, -a, -b, a, b, 1, 1);
            h.Ve = hh =>
            {
                var bien = new[] { (-a, -b), (a, -b), (a, b), (-a, b) };
                BeTongCat(bien); Da("KC-MONG", bien);
                ChuNhat("KC-THEP-DAI", -a + C, -b + C, a - C, b - C); ChuNhat("KC-THEP-DAI", -a + C + d, -b + C + d, a - C - d, b - C - d);
                double x = a - C - d - r, y = b - C - d - r; int nb = Math.Max(2, co.SoThanhCanhB), nh = Math.Max(2, co.SoThanhCanhH);
                foreach (int s in new[] { -1, 1 })
                {
                    for (int i = 0; i < nb; i++) Cham("KC-THEP", -x + 2 * x * i / (nb - 1), s * y, r);
                    for (int i = 1; i < nh - 1; i++) Cham("KC-THEP", s * x, -y + 2 * y * i / (nh - 1), r);
                }
                Duong(LopTim, -a - 2 * tl, 0, a + 2 * tl, 0); Duong(LopTim, 0, -b - 2 * tl, 0, b + 2 * tl);
                if (t.ChanCot is { } cc)
                {
                    foreach (var (u, v) in cc.BuLong) { Tron("KC-BULONG", u, v, cc.DuongKinh / 2); double l = cc.DuongKinh * 0.9; Duong("KT-TRUC", u - l, v, u + l, v); Duong("KT-TRUC", u, v - l, u, v + l); }
                    var p = cc.BuLong.OrderByDescending(q => q.X).ThenBy(q => Math.Abs(q.Y)).First();
                    GhiChu($"{cc.SoBuLong} bu lông neo M{cc.DuongKinh:0}", p.X + cc.DuongKinh / 2, p.Y);
                }
                GhiChu($"(3) {t.ThepCo.So}Φ{co.PhiCot:0} thép dọc cổ móng", x, y);
                GhiChu($"(4) đai Φ{d:0}a{DaiCo:0}", a - C, -b * 0.55);
                GhiChuPhai();
                KtDuoi(new[] { -a, a }); KtTrai(new[] { -b, b });
            };
            return h;
        }

        // ─────────── giằng móng ───────────
        private double NeoGiang(BoTriThepTietDien t) => 30 * t.PhiDuoi;

        private Hinh HinhDocGiang(int tl)
        {
            var td = KC.GiangMongTd; var t = KC.ThepTietDien["DGM"]; double zTren = _m.QuyTacKetCau.Mong.CaoDoDinhGiangMong;
            // Nhịp điển hình: giằng dọc nhà nhiều nhất, hai cổ móng theo cột ở đầu
            var nhip = KC.GiangMong.GroupBy(g => Math.Round(g.ChieuDai / 10) * 10).OrderByDescending(g => g.Count()).First();
            var g0 = nhip.First(); double L = nhip.Key; bool doc = Math.Abs(g0.X1 - g0.X0) > Math.Abs(g0.Y1 - g0.Y0);
            var m0 = KC.Mong.OrderBy(m => Math.Pow(m.X - g0.X0, 2) + Math.Pow(m.Y - g0.Y0, 2)).Select(m => KC.LoaiMong.FirstOrDefault(q => q.Ma == m.Ma)).FirstOrDefault(q => q != null) ?? KC.LoaiMong[0];
            double co = (m0.Loai == LoaiMongDinhVi.Bang ? 300 : doc ? m0.CoBx : m0.CoBy) / 2, zMat = Math.Max(m0.ZMat, zTren), zd = zTren - td.H, duoi = zd - 250;
            var h = OHinh("MẶT CẮT DỌC GIẰNG MÓNG DGM", tl, -co, duoi, L + co, zMat, 1, 2, 17);
            h.Ve = hh =>
            {
                foreach (double u in new[] { 0, L })
                {
                    BeTongCat(new[] { (u - co, duoi), (u + co, duoi), (u + co, zMat), (u - co, zMat) });
                    Da("KC-MONG", new[] { (u - co, duoi), (u - co, zMat), (u + co, zMat), (u + co, duoi) }, false); NetCat(u - co, u + co, duoi);
                    Duong(LopTim, u, duoi - tl, u, zMat + 3 * tl);
                }
                LotCat(co, zd - 100, L - co, zd);
                Duong("KC-MONG", co, zTren, L - co, zTren); Duong("KC-MONG", co, zd, L - co, zd);
                double c = BaoVeGiang + PhiDai, vT = zTren - c - t.PhiTren / 2, vD = zd + c + t.PhiDuoi / 2, neo = NeoGiang(t);
                // Đoạn neo dài hơn cổ móng thì bẻ đứng phần dư
                double vao = Math.Min(neo, 2 * co - C), be = neo - vao;
                foreach (var (v, s) in new[] { (vT, -1), (vD, 1) })
                {
                    double k = Math.Min(be, vT - vD - 40);
                    Da("KC-THEP", be > 1 ? new[] { (co - vao, v + s * k), (co - vao, v), (L - co + vao, v), (L - co + vao, v + s * k) } : new[] { (co - vao, v), (L - co + vao, v) }, false);
                }
                for (double u = co + 50; u <= L - co - 50 + 1; u += DaiGiang) Duong("KC-THEP-DAI", u, zd + BaoVeGiang, u, zTren - BaoVeGiang);
                GhiChu($"Cổ móng {m0.Ma}", L + co, zMat - 40);
                GhiChu($"(1) {t.SoThanhTren}Φ{t.PhiTren:0} lớp trên", L - co - 0.5 * DaiGiang, vT);
                GhiChu($"(2) đai Φ{PhiDai:0}a{DaiGiang:0} suốt chiều dài", co + 50 + DaiGiang * Math.Floor((L - 2 * co - 100) / DaiGiang), (vT + vD) / 2);
                GhiChu($"(1) {t.SoThanhDuoi}Φ{t.PhiDuoi:0} lớp dưới, neo vào cổ móng {neo:0}", L - co - 0.5 * DaiGiang, vD);
                GhiChu("Bê tông lót B7,5 dày 100", L - co - 60, zd - 50);
                GhiChuPhai();
                KtDuoi(new[] { -co, co, L - co, L + co }); KtDuoi(new[] { 0, L }, 1); KtTrai(new[] { zd, zTren });
                MocCaoDo(-co, zTren, CaoDo(zTren), hh.U0 - 14 * tl);
            };
            return h;
        }

        private Hinh HinhNgangGiang(int tl)
        {
            var td = KC.GiangMongTd; var t = KC.ThepTietDien["DGM"]; double r = td.B / 2, H = td.H, c = BaoVeGiang, d = PhiDai;
            var h = OHinh($"MẶT CẮT NGANG GIẰNG MÓNG DGM {td.B:0}x{H:0}", tl, -r, 0, r, H, 1, 1);
            h.Ve = hh =>
            {
                var bien = new[] { (-r, 0.0), (r, 0), (r, H), (-r, H) }; BeTongCat(bien); Da("KC-MONG", bien);
                ChuNhat("KC-THEP-DAI", -r + c, c, r - c, H - c); ChuNhat("KC-THEP-DAI", -r + c + d, c + d, r - c - d, H - c - d);
                void Hang(int n, double phi, double v) { double x = r - c - d - phi / 2; for (int i = 0; i < n; i++) Cham("KC-THEP", n == 1 ? 0 : -x + 2 * x * i / (n - 1), v, phi / 2); }
                Hang(t.SoThanhTren, t.PhiTren, H - c - d - t.PhiTren / 2); Hang(t.SoThanhDuoi, t.PhiDuoi, c + d + t.PhiDuoi / 2);
                GhiChu($"(1) {t.SoThanhTren}Φ{t.PhiTren:0}", r - c - d - t.PhiTren / 2, H - c - d - t.PhiTren / 2);
                GhiChu($"(2) đai Φ{d:0}a{DaiGiang:0}", r - c, H / 2);
                GhiChu($"(1) {t.SoThanhDuoi}Φ{t.PhiDuoi:0}", r - c - d - t.PhiDuoi / 2, c + d + t.PhiDuoi / 2);
                GhiChuPhai();
                KtDuoi(new[] { -r, r }); KtTrai(new[] { 0, H });
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var ds = new List<BangChuanBi>(); double W = _c.KhungTen.Rong; var kieu = KieuCo(KC);
            if (kieu.Count > 0)
            {
                var hang = new List<string[]> { new[] { "MÓNG", "CỔ MÓNG b x h", "THÉP DỌC", "ĐAI" } };
                hang.AddRange(kieu.Select(k => new[] { k.Ma, $"{k.Mong.CoBx:0}x{k.Mong.CoBy:0}", $"{k.Mong.ThepCo.So}Φ{k.Thep.PhiCot:0}", $"Φ{PhiDai:0}a{DaiCo:0}" }));
                ds.Add(Bang("THÉP CỔ MÓNG", new[] { W - 120, 40.0, 40, 40 }, new[] { true, true, true, true }, hang));
            }
            if (CoGiang(KC))
            {
                var hang = new List<string[]> { new[] { "GIẰNG MÓNG", "NHỊP TIM CỘT (mm)", "SỐ ĐOẠN" } };
                hang.AddRange(KC.GiangMong.GroupBy(g => Math.Round(g.ChieuDai / 10) * 10).OrderByDescending(g => g.Count()).Take(12).Select(g => new[] { $"DGM {KC.GiangMongTd.B:0}x{KC.GiangMongTd.H:0}", So(g.Key, "0"), g.Count().ToString() }));
                ds.Add(Bang("GIẰNG MÓNG", new[] { 60, 60, W - 120 }, new[] { true, true, true }, hang));
            }
            var q = _m.QuyTacKetCau;
            var gc = new List<string>
            {
                $"Bê tông {q.Thep.CapBeTong}; thép Φ < 10 {q.CotThep.MacThepDai}, Φ ≥ 10 {q.CotThep.MacThepChu}; lớp bảo vệ cổ móng {C:0}, giằng móng {BaoVeGiang:0}.",
                $"Đai cổ móng a{DaiCo:0} từ mặt đế đến đỉnh cổ; đầu đai móc 135°, đặt so le góc.",
            };
            if (CoGiang(KC)) { gc.Add($"Thép dọc giằng móng neo vào cổ móng 30Φ, phần dài hơn cổ móng thì bẻ đứng; nối chồng ≥ 40Φ, lớp trên nối giữa nhịp, lớp dưới nối gần gối."); gc.Add("Đổ bê tông giằng móng cùng đợt hoặc sau cổ móng; để thép chờ xuyên qua mặt cổ móng."); }
            if (kieu.Count > SoKieuVe) gc.Add($"Tờ vẽ {SoKieuVe} trong {kieu.Count} kiểu cổ móng; các kiểu còn lại bố trí tương tự theo bảng.");
            ds.Add(BangGhiChu(gc));
            return ds;
        }
    }
}
