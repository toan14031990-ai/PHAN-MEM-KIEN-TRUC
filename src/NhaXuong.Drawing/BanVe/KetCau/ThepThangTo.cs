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
    /// <summary>Tờ "CHI TIẾT THÉP CẦU THANG BTCT": mặt cắt dọc bản thang và chiếu nghỉ, mặt bằng thép, mặt cắt dầm chiếu nghỉ, bảng tính thép.</summary>
    public sealed class ThepThangTo : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT THÉP CẦU THANG BTCT";
        public ThepThangTo(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        public static bool CanLap(MoHinhKetCau kc) => kc.ThepThang.Count > 0;
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] Muc = { 15, 20, 25, 30, 40, 50 }, MucDam = { 5, 5, 10, 10, 15, 15 };
        protected override int SoMuc => Muc.Length;
        protected override bool OCanDoi => true;
        private const int SoKieuVe = 3;

        protected override List<Hinh> TaoHinh(int muc)
        {
            var ds = KC.ThepThang.Take(SoKieuVe).Select((t, i) => MatCatVe(t, i, Muc[muc])).ToList();
            if (KC.ThepThang.FirstOrDefault(t => t.NhipChieuNghi > 0) is { } co) ds.Add(MatBang(co, KC.ThepThang.IndexOf(co), Muc[muc]));
            foreach (var g in KC.ThepThang.Select((t, i) => (T: t, I: i)).GroupBy(x => (x.T.Thang.DamChieuNghi.B, x.T.Thang.DamChieuNghi.H, x.T.DamDuoi, x.T.DamDai)).Take(2))
                ds.Add(MatCatDam(g.First().T, string.Join(", ", g.Select(x => Kieu(x.I))), MucDam[muc]));
            return ds;
        }
        private string Kieu(int i) => KC.ThepThang[i].Kieu;
        private static string N((double Phi, double Buoc) t) => $"Φ{t.Phi:0}a{t.Buoc:0}";

        /// <summary>Mặt cắt dọc một vế: gốc tại cổ bậc đầu, dầm dưới bên trái, chiếu nghỉ bên phải.</summary>
        private Hinh MatCatVe(ThepThangKc t, int i, int tl)
        {
            var g = t.Thang; double L = t.Ve.ChieuDaiMatBang, d = g.DayBanThang, k = t.HeSoDoc, doc = t.Doc, dz = d * k, bd = g.DamChieuNghi.B, hd = g.DamChieuNghi.H, dc = t.DayChieuNghi;
            double cao = t.Ve.SoBac * g.H, cn = t.NhipChieuNghi > 0 ? t.NhipChieuNghi : 600; int nb = (int)Math.Round(L / g.B);
            // Mặt trên bản thang đi qua chân các cổ bậc; hết vế nâng thêm một cổ bậc lên mặt chiếu nghỉ
            double Mat(double u) => u * doc;
            var h = OHinh($"MẶT CẮT BẢN THANG {Kieu(i)}", tl, -bd, -hd, L + cn, cao, 1, 2);
            h.Ve = hh =>
            {
                double c = ThepThangKc.BaoVeBan;
                var ban = new[] { (0.0, 0.0), (L, Mat(L)), (L, cao), (L + cn, cao), (L + cn, cao - dc), (L + bd, cao - dc), (L + bd, cao - hd), (L, cao - hd), (L, Mat(L) - dz), (0, -dz), (0, -hd), (-bd, -hd), (-bd, 0) };
                BeTongCat(ban); Da("KC-BETONG", ban);
                // Bậc xây
                var bac = new List<(double, double)> { (0, 0) };
                for (int j = 0; j < nb; j++) { bac.Add((j * g.B, (j + 1) * g.H)); bac.Add(((j + 1) * g.B, (j + 1) * g.H)); }
                Da("KC-HATCH", bac, false); NetCatDung(cao - dc, cao, L + cn);
                double ct = c * k, r = Math.Max(5, 0.12 * tl);
                double vD(double u) => Mat(u) - dz + ct + r;
                double vT(double u) => Mat(u) - ct - r;
                double uT = -bd + 25, uP = L + bd - 25;
                // (1) chịu lực lớp dưới, móc vào hai dầm
                Da("KC-THEP", new[] { (uT, vD(0) + 60), (uT, vD(0)), (0, vD(0)), (L, vD(L)), (uP, Math.Min(vD(uP), cao - c - 30)) }, false);
                for (double u = 60; u < L; u += t.PhanBo.Buoc / k) Cham("KC-THEP", u, vD(u) + 9, t.PhanBo.Phi / 2);
                // (3) mũ hai đầu
                double w = t.VuonMu;
                Da("KC-THEP", new[] { (uT, -hd + 60), (uT, vT(0)), (0, vT(0)), (w, vT(w)), (w + 0.3 * (dz - 2 * ct), vT(w) - (dz - 2 * ct)) }, false);
                Da("KC-THEP", new[] { (L - w, vT(L - w) - (dz - 2 * ct)), (L - w, vT(L - w)), (L, vT(L)), (uP, Math.Min(vT(uP), cao - c - 8)) }, false);
                for (double u = 60; u < w; u += t.PhanBo.Buoc / k) { Cham("KC-THEP", u, vT(u) - 9, t.PhanBo.Phi / 2); Cham("KC-THEP", L - u, vT(L - u) - 9, t.PhanBo.Phi / 2); }
                // (5), (6) chiếu nghỉ hai lớp
                double cd = cao - dc + c + r, cr = cao - c - r;
                Da("KC-THEP", new[] { (L + 25, cd + 50), (L + 25, cd), (L + cn, cd) }, false); Da("KC-THEP", new[] { (L + 25, cr - 50), (L + 25, cr), (L + cn, cr) }, false);
                for (double u = L + bd + 60; u < L + cn - 20; u += t.PhanBo.Buoc) { Cham("KC-THEP", u, cd + 9, t.PhanBo.Phi / 2); Cham("KC-THEP", u, cr - 9, t.PhanBo.Phi / 2); }
                foreach (var (x, z) in new[] { (-bd, 0.0), (L, cao) }) DamCat(t, x, z);
                GhiChu($"(5) {N(t.ThepChieuNghi)} chiếu nghỉ, hai lớp", L + cn * 0.7, cr);
                GhiChu($"(6) {N(t.PhanBo)} chiếu nghỉ, hai lớp", L + bd + 60 + t.PhanBo.Buoc * 2, cd + 9);
                GhiChu($"(3) {N(t.ThepMu)} mũ, vươn {w:0}", L - w * 0.6, vT(L - w * 0.6));
                GhiChu($"(4) {N(t.PhanBo)} giữ thép mũ", L - 60 - 2 * t.PhanBo.Buoc / k, vT(L - 60 - 2 * t.PhanBo.Buoc / k) - 9);
                GhiChu($"Dầm thang {bd:0}x{hd:0}", L + bd, cao - hd * 0.8);
                GhiChu($"(1) {N(t.ThepBan)} chịu lực", L * 0.62, vD(L * 0.62));
                GhiChu($"(2) {N(t.PhanBo)} phân bố", L * 0.45, vD(L * 0.45) + 9);
                GhiChu($"Bản thang dày {d:0}, bậc xây gạch {g.B:0}x{g.H:0}", L * 0.3, vD(L * 0.3) - r - ct);
                GhiChuPhai();
                KtDuoi(new[] { 0, w, L - w, L, L + cn }); KtDuoi(new[] { 0, L, L + cn }, 1); KtTrai(new[] { 0, cao });
            };
            return h;
        }

        /// <summary>Thép dầm chiếu nghỉ trong mặt cắt; (x, z): góc trên trái.</summary>
        private void DamCat(ThepThangKc t, double x, double z)
        {
            double b = t.Thang.DamChieuNghi.B, h = t.Thang.DamChieuNghi.H, c = ThepThangKc.BaoVeDam, d = t.DamDai.Phi;
            ChuNhat("KC-THEP-DAI", x + c, z - h + c, x + b - c, z - c);
            void Hang((int So, double Phi) n, double v) { double a = c + d + n.Phi / 2; for (int i = 0; i < n.So; i++) Cham("KC-THEP", x + a + (b - 2 * a) * i / Math.Max(1, n.So - 1), v, n.Phi / 2); }
            Hang(t.DamTren, z - c - d - t.DamTren.Phi / 2); Hang(t.DamDuoi, z - h + c + d + t.DamDuoi.Phi / 2);
        }

        /// <summary>Mặt bằng thép hai vế và chiếu nghỉ (thang hai vế); thang khác vẽ vế và chiếu nghỉ điển hình.</summary>
        private Hinh MatBang(ThepThangKc t, int i, int tl)
        {
            var g = t.Thang; double L = t.Ve.ChieuDaiMatBang, bd = g.DamChieuNghi.B, cn = t.NhipChieuNghi, R = g.RongVe, W = 2 * R + g.Gieng;
            var h = OHinh($"MẶT BẰNG THÉP THANG {Kieu(i)}", tl, -bd, 0, L + cn, W, 1, 1);
            h.Ve = hh =>
            {
                Da("KC-BETONG", new[] { (-bd, 0.0), (L + cn, 0), (L + cn, W), (-bd, W) });
                foreach (double u in new[] { -bd, 0, L, L + bd }) Duong(u is 0 || u == L ? "KC-BETONG" : "KC-MONG-KHUAT", u, 0, u, W);
                Duong("KC-BETONG", 0, R, L, R); Duong("KC-BETONG", 0, R + g.Gieng, L, R + g.Gieng);
                for (double u = g.B; u < L - 1; u += g.B) { Duong("KC-HATCH", u, 0, u, R); Duong("KC-HATCH", u, R + g.Gieng, u, W); }
                double w = t.VuonMu, moc = 1.6 * tl;
                for (int s = 0; s < 2; s++)
                {
                    double y0 = s == 0 ? 0 : R + g.Gieng, y1 = y0 + R * 0.32, y3 = y0 + R * 0.68, xp = L * (s == 0 ? 0.42 : 0.58);
                    Da("KC-THEP", new[] { (-bd + 25, y1 + moc), (-bd + 25, y1), (L + bd - 25, y1), (L + bd - 25, y1 + moc) }, false);
                    foreach (var (a, b) in new[] { (-bd + 25, w), (L - w, L + bd - 25) }) Da("KC-THEP", new[] { (a, y3 - moc), (a, y3), (b, y3), (b, y3 - moc) }, false);
                    Da("KC-THEP", new[] { (xp + moc, y0 + 25), (xp, y0 + 25), (xp, y0 + R - 25), (xp + moc, y0 + R - 25) }, false);
                }
                double xc = L + bd + (cn - bd) * 0.55, yc = W * 0.5;
                Da("KC-THEP", new[] { (L + 25, yc - moc), (L + 25, yc), (L + cn - 25, yc), (L + cn - 25, yc - moc) }, false);
                Da("KC-THEP", new[] { (xc - moc, 25.0), (xc, 25), (xc, W - 25), (xc - moc, W - 25) }, false);
                GhiChu($"(6) {N(t.PhanBo)}, hai lớp", xc, W * 0.85); GhiChu($"(3) {N(t.ThepMu)}", L - w * 0.3, R + g.Gieng + R * 0.68);
                GhiChu($"(5) {N(t.ThepChieuNghi)}, hai lớp", L + cn * 0.8, yc); GhiChu($"(2) {N(t.PhanBo)}", L * 0.42, R * 0.8);
                GhiChu($"(1) {N(t.ThepBan)}", L * 0.8, R * 0.32); GhiChu($"Dầm thang {g.DamChieuNghi.B:0}x{g.DamChieuNghi.H:0}", L + bd, W * 0.08);
                GhiChuPhai();
                KtDuoi(new[] { 0, L, L + cn }); KtTrai(new[] { 0, R, R + g.Gieng, W });
            };
            return h;
        }

        private Hinh MatCatDam(ThepThangKc t, string kieu, int tl)
        {
            double b = t.Thang.DamChieuNghi.B, h0 = t.Thang.DamChieuNghi.H;
            var h = OHinh($"MẶT CẮT DẦM THANG {b:0}x{h0:0} ({kieu})", tl, 0, -h0, b, 0);
            h.Ve = hh =>
            {
                var bt = new[] { (0.0, -h0), (b, -h0), (b, 0), (0, 0) }; BeTongCat(bt); Da("KC-BETONG", bt); DamCat(t, 0, 0);
                double c = ThepThangKc.BaoVeDam + t.DamDai.Phi;
                GhiChu($"(8) {t.DamTren.So}Φ{t.DamTren.Phi:0}", b - c - t.DamTren.Phi / 2, -c - t.DamTren.Phi / 2);
                GhiChu($"(9) đai {N(t.DamDai)}", b - ThepThangKc.BaoVeDam, -h0 / 2);
                GhiChu($"(7) {t.DamDuoi.So}Φ{t.DamDuoi.Phi:0}", b - c - t.DamDuoi.Phi / 2, -h0 + c + t.DamDuoi.Phi / 2);
                GhiChuPhai(); KtDuoi(new[] { 0, b }); KtTrai(new[] { -h0, 0 });
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            double W = _c.KhungTen.Rong; var q = _m.QuyTacKetCau; var ds = new List<BangChuanBi>(); var ts = KC.ThepThang.Select((t, i) => (T: t, K: Kieu(i))).ToList();
            var k = new List<string[]> { new[] { "KIỂU", "THANG" } }; k.AddRange(ts.Select(x => new[] { x.K, x.T.Ten })); ds.Add(Bang("KIỂU THANG", new[] { 16, W - 16 }, new[] { true, false }, k));
            var hang = new List<string[]> { new[] { "KIỂU", "CẤU KIỆN", "NHỊP (mm)", "TẢI q", "M (kNm)", "As YÊU CẦU (mm²)", "THÉP CHỌN" } };
            foreach (var (t, ma) in ts)
            {
                double A((double Phi, double Buoc) x) => VatLieuBtct.DienTich(x.Phi) * 1000 / x.Buoc;
                hang.Add(new[] { ma, "Bản thang", So(t.NhipBan, "0"), So(t.QBan), So(t.MBan), So(t.AsYeuCau.Ban, "0"), $"{N(t.ThepBan)} ({A(t.ThepBan):0})" });
                if (t.NhipChieuNghi > 0) hang.Add(new[] { ma, "Chiếu nghỉ", So(t.NhipChieuNghi, "0"), So(t.QChieuNghi), So(t.MChieuNghi), So(t.AsYeuCau.ChieuNghi, "0"), $"{N(t.ThepChieuNghi)} ({A(t.ThepChieuNghi):0})" });
                hang.Add(new[] { ma, "Dầm thang", So(t.NhipDam, "0"), So(t.QDam), So(t.MDam), So(t.AsYeuCau.Dam, "0"), $"{t.DamDuoi.So}Φ{t.DamDuoi.Phi:0} ({t.DamDuoi.So * VatLieuBtct.DienTich(t.DamDuoi.Phi):0})" });
            }
            ds.Add(Bang("TÍNH THÉP CẦU THANG", new[] { 14, 28, 22, 18, 20, 30, W - 132 }, new[] { true, false, true, true, true, true, true }, hang));
            ds.Add(BangGhiChu(new[]
            {
                $"Bê tông {q.Thep.CapBeTong}; thép Φ < 10 {q.CotThep.MacThepDai}, Φ ≥ 10 {q.CotThep.MacThepChu}; lớp bảo vệ bản {ThepThangKc.BaoVeBan:0}, dầm {ThepThangKc.BaoVeDam:0}.",
                "Tải tính toán: hoạt tải 3 kN/m² (TCVN 2737:2023) hệ số 1,3; hoàn thiện 1,2 kN/m² hệ số 1,2; bậc xây gạch và bản thân. Tải bản tính bằng kN/m², tải dầm bằng kN/m. Bản và dầm tính theo sơ đồ dầm đơn giản.",
                "Dầm thang đặt ở mép mỗi chiếu nghỉ và mép sàn đến, gác lên tường hoặc cột buồng thang mỗi bên 200. Khi đổ bê tông cột, tường phải đặt thép chờ cho dầm thang.",
                "Chưa kiểm tra võng, nứt bản thang; kỹ sư kiểm tra.",
                ts.Any(x => x.T.Thang.Ve.Any(v => v.ChieuDaiMatBang < x.T.Ve.ChieuDaiMatBang - 1)) ? "Mặt cắt vẽ vế dài nhất của mỗi kiểu; các vế ngắn hơn bố trí thép như nhau." : "",
                ts.Any(x => !x.T.Dat) ? $"Kiểu {string.Join(", ", ts.Where(x => !x.T.Dat).Select(x => x.K))}: tiết diện không đủ chịu lực, phải tăng chiều dày bản thang hoặc tiết diện dầm thang." : "",
                ts.Count > SoKieuVe ? $"Tờ vẽ {SoKieuVe} trong {ts.Count} kiểu thang; các kiểu còn lại bố trí tương tự theo bảng." : "",
                "Kích thước bậc, lan can và lớp hoàn thiện xem tờ kiến trúc cầu thang.",
            }.Where(x => x != "")));
            return ds;
        }
    }
}
