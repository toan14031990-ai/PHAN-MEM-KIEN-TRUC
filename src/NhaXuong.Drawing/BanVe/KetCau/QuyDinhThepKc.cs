using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Tờ "QUY ĐỊNH CHUNG KẾT CẤU THÉP": bảng loại liên kết hàn và chiều cao đường hàn, bảng lực siết bu lông 8.8,
    /// quy cách bu lông neo cùng dưỡng định vị, quy định vật liệu, hàn, sơn, lắp dựng.</summary>
    public sealed class QuyDinhThepKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "QUY ĐỊNH CHUNG KẾT CẤU THÉP";
        public QuyDinhThepKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, ChiTietLienKetKc.ChuLon(c, tc), tc) { }
        public static bool CanLap(MoHinhKetCau kc) => kc.VatLieuKhung == VatLieuKc.Thep;
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] TlNeo = { 5, 10, 15, 20, 25 };
        protected override int SoMuc => TlNeo.Length;
        private QuyTacChanCot QC => _m.QuyTacKetCau.ChanCot;

        /// <summary>Bu lông cấp bền 8.8: lực căng trước (kN), mô men siết (Nm, ren mạ kẽm nhúng nóng, tra dầu mỡ), lực căng khi siết bằng máy đập (kN).</summary>
        public static readonly (int D, int LucCang, int MoMen, int MayDap)[] LucSiet88 =
        {
            (12, 35, 70, 40), (16, 70, 170, 80), (20, 110, 300, 120), (22, 130, 450, 145),
            (24, 150, 600, 165), (27, 200, 900, 220), (30, 245, 1200, 270), (36, 355, 2100, 390),
        };

        /// <summary>Các kiểu chân cột khác nhau, kiểu nhiều cột nhất trước.</summary>
        private List<(ChanCotKc C, TietDienKc Td, int SoCot)> KieuChan => KC.Cot.Where(c => c.ChanCot is { SoBuLong: > 0 })
            .GroupBy(c => { var k = c.ChanCot!; return (k.SoBuLong, k.DuongKinh, k.DaiThanhNeo, Math.Round(k.BanDeB), Math.Round(k.BanDeH), string.Join(";", k.BuLongCot.OrderBy(p => p.B).ThenBy(p => p.H).Select(p => $"{p.B:0},{p.H:0}"))); })
            .OrderByDescending(g => g.Count()).Select(g => (g.First().ChanCot!, g.First().TdChan, g.Count())).ToList();
        private const int SoKieuVe = 3;

        protected override List<Hinh> TaoHinh(int muc)
        {
            var ds = new List<Hinh> { BangHan("CÁC LOẠI LIÊN KẾT HÀN VÀ CHIỀU CAO ĐƯỜNG HÀN", 0, 6), BangHan("CÁC LOẠI LIÊN KẾT HÀN VÀ CHIỀU CAO ĐƯỜNG HÀN (tiếp)", 6, 12), HinhBang(BangSiet()) };
            var kieu = KieuChan;
            if (kieu.Count > 0)
            {
                ds.Add(HinhBuLongNeo(kieu[0].C, TlNeo[muc]));
                ds.AddRange(kieu.Take(SoKieuVe).Select(k => HinhDinhVi(k.C, k.Td, k.SoCot, TlNeo[muc])));
            }
            return ds;
        }

        // ─────────── bảng đường hàn ───────────

        /// <summary>Hình minh hoạ vẽ theo mm giấy, gốc ở giữa ô.</summary>
        private readonly struct But
        {
            private readonly ToBanVe _to; private readonly double _x, _y;
            public But(ToBanVe to, double x, double y) { _to = to; _x = x; _y = y; }
            private Diem P(double x, double y) => _to.TuGiay(_x + x, _y + y);
            public void Duong(string lop, params (double X, double Y)[] d) { var p = this; _to.Them(new DaTuyen(lop, d.Select(q => p.P(q.X, q.Y)), false)); }
            /// <summary>Bản thép: đường bao, gạch chéo thưa.</summary>
            public void Ban(params (double X, double Y)[] d) { var p = this; var b = d.Select(q => p.P(q.X, q.Y)).ToList(); _to.Them(new ToMau("KC-HATCH", b, MauToMau.GachCheo) { TyLeMau = 1.0 * _to.TyLe }); _to.Them(new DaTuyen("KC-KEO", b, true)); }
            public void Han(params (double X, double Y)[] d) { var p = this; _to.Them(new ToMau("KC-HAN", d.Select(q => p.P(q.X, q.Y)).ToList(), MauToMau.Dac)); }
            public void Chu(string s, double x, double y) => _to.Them(new Chu { Lop = "KC-CHU", NoiDung = s, ViTri = P(x, y), ChieuCao = 2.0 * _to.TyLe, CanLe = CanLe.Giua, KieuChu = "NX_CHU" });
            /// <summary>Kích thước đứng hoặc ngang đơn giản: đường, hai vạch chéo, chữ.</summary>
            public void Kt(double x0, double y0, double x1, double y1, string s, double cx, double cy)
            {
                Duong("KT-KICHTHUOC", (x0, y0), (x1, y1));
                foreach (var (x, y) in new[] { (x0, y0), (x1, y1) }) Duong("KT-KICHTHUOC", (x - 0.6, y - 0.6), (x + 0.6, y + 0.6));
                Chu(s, cx, cy);
            }
        }

        private sealed record LoaiHan(string Ten, string ChieuCao, string KyHieu, Action<But> Ve);

        // Bản ngang trên (dày t2) và bản đứng dưới (dày t1) của liên kết chữ T
        private const double Tn = 5.5, Lt = 21, Ts = 7;
        private static void ChuT(But b, params (double X, double Y)[] dinhBung)
        {
            b.Ban((-Lt, 4), (Lt, 4), (Lt, 4 + Tn), (-Lt, 4 + Tn));
            b.Ban(new[] { (-Ts / 2, -9.0) }.Concat(dinhBung).Concat(new[] { (Ts / 2, -9.0) }).ToArray());
            b.Kt(Lt + 2.5, 4, Lt + 2.5, 4 + Tn, "t2", Lt + 5.5, 4 + Tn / 2);
            b.Kt(-Ts / 2, -11, Ts / 2, -11, "t1", Ts / 2 + 3, -11);
        }
        private static void HaiBan(But b, (double X, double Y)[] trai, (double X, double Y)[] phai, double ht, double hp)
        {
            b.Ban(trai); b.Ban(phai);
            b.Kt(-Lt - 2.5, -ht / 2, -Lt - 2.5, ht / 2, "t1", -Lt - 5.5, 0);
            if (Math.Abs(hp - ht) > 0.1) b.Kt(Lt + 2.5, -ht / 2, Lt + 2.5, -ht / 2 + hp, "t2", Lt + 5.5, 0);
        }

        private static readonly LoaiHan[] CacLoai =
        {
            new("Hàn đối đầu, hàn hết chiều dày (xuyên thấu)", "a = t1", "V", b =>
            {
                HaiBan(b, new[] { (-Lt, -4.0), (-0.6, -4), (-4, 4), (-Lt, 4) }, new[] { (0.6, -4.0), (Lt, -4), (Lt, 6), (4.6, 6) }, 8, 10);
                b.Han((-0.6, -4), (0.6, -4), (4.6, 6), (0.5, 6.2), (-4.4, 4));
            }),
            new("Hàn đối đầu chữ T, bản bụng vát 2 mép, hàn hết chiều dày", "a = t1", "K", b =>
            {
                ChuT(b, (-Ts / 2, -0.5), (0, 4), (Ts / 2, -0.5));
                foreach (int s in new[] { -1, 1 }) b.Han((0, 4), (s * Ts / 2, -0.5), (s * (Ts / 2 + 1.2), 1.8), (s * (Ts / 2 + 3), 4));
            }),
            new("Hàn đối đầu chữ T, bản bụng vát 1 mép, có đường hàn kín, hàn 2 mặt", "a = t1", "NUA-V", b =>
            {
                ChuT(b, (-Ts / 2, -2), (Ts / 2 - 1, 4), (Ts / 2, 4));
                b.Han((Ts / 2 - 1, 4), (-Ts / 2, -2), (-Ts / 2 - 1.4, 1.4), (-Ts / 2 - 3.5, 4)); b.Han((Ts / 2, 4), (Ts / 2 + 2, 4), (Ts / 2, 2));
            }),
            new("Hàn đối đầu chữ T, bản bụng vát 1 mép, hàn hoàn toàn", "a = t1", "NUA-V", b =>
            {
                ChuT(b, (-Ts / 2, -2.5), (Ts / 2, 4));
                b.Han((Ts / 2, 4), (-Ts / 2, -2.5), (-Ts / 2 - 1.4, 1), (-Ts / 2 - 3.5, 4));
            }),
            new("Hàn một phần chiều dày, chữ T vát 1 mép, dùng đường hàn góc", "a: từ mép vát thiết kế đến bề mặt mối hàn; góc vát ≤ 60°", "a NUA-V", b =>
            {
                ChuT(b, (-Ts / 2, 0), (-0.3, 4), (Ts / 2, 4));
                b.Han((-0.3, 4), (-Ts / 2, 0), (-Ts / 2 - 0.8, 2), (-Ts / 2 - 2.4, 4)); b.Kt(-0.3, 4, -4.4, 1.2, "a", -7.2, 0.6);
            }),
            new("Hàn một phần chiều dày, đối đầu vát 1 mép", "a: từ mép hàn thiết kế đến bề mặt đường hàn; góc vát ≤ 60°", "a NUA-V", b =>
            {
                HaiBan(b, new[] { (-Lt, -4.0), (-0.1, -4), (-0.1, 4), (-Lt, 4) }, new[] { (0.1, -4.0), (Lt, -4), (Lt, 4), (4.5, 4), (0.1, -1) }, 8, 8);
                b.Han((0, -1), (4.5, 4), (2, 4.9), (-0.8, 4)); b.Kt(-6, -1, -6, 4, "a", -8.6, 6.2);
            }),
            new("Hàn một phần chiều dày, chữ T vát 2 mép, dùng 2 đường hàn góc", "a: từ mép vát thiết kế đến bề mặt mối hàn; góc vát ≤ 60°", "a K", b =>
            {
                ChuT(b, (-Ts / 2, 0.6), (-1, 4), (1, 4), (Ts / 2, 0.6));
                foreach (int s in new[] { -1, 1 }) { b.Han((s, 4), (s * Ts / 2, 0.6), (s * (Ts / 2 + 0.8), 2.2), (s * (Ts / 2 + 2.6), 4)); b.Kt(s, 4, s * 4.7, 1.4, "a", s * 7.4, 0.8); }
            }),
            new("Hàn một phần chiều dày, đối đầu vát 2 mép", "a: từ mép hàn thiết kế đến bề mặt đường hàn; góc vát ≤ 60°", "a K", b =>
            {
                HaiBan(b, new[] { (-Lt, -5.0), (-0.1, -5), (-0.1, 5), (-Lt, 5) }, new[] { (0.1, -1.6), (3.4, -5.0), (Lt, -5), (Lt, 5), (3.4, 5), (0.1, 1.6) }, 10, 10);
                foreach (int s in new[] { -1, 1 }) { b.Han((0, s * 1.6), (3.4, s * 5), (1.5, s * 5.8), (-0.8, s * 5)); b.Kt(-6, s * 1.6, -6, s * 5, "a", -8.6, s * 3.3); }
            }),
            new("Hàn đối đầu vát 4 mép (cơ khí hoá hoàn toàn)", "a xác định bằng hàn thử và kiểm tra chất lượng; khe hở b tuỳ biện pháp hàn", "X", b =>
            {
                HaiBan(b, new[] { (-Lt, -5.0), (-3.4, -5), (-0.6, -1.4), (-0.6, 1.4), (-3.4, 5), (-Lt, 5) }, new[] { (3.4, -5.0), (Lt, -5), (Lt, 5), (3.4, 5), (0.6, 1.4), (0.6, -1.4) }, 10, 10);
                foreach (int s in new[] { -1, 1 }) b.Han((-0.6, s * 1.4), (0.6, s * 1.4), (3.4, s * 5), (0, s * 6), (-3.4, s * 5));
                b.Kt(-0.6, -8, 0.6, -8, "b", 3.4, -8);
            }),
            new("Hàn góc một bên", "a: chiều cao tam giác cân có đỉnh là mép hàn thiết kế", "a GOC", b =>
            {
                ChuT(b, (-Ts / 2, 4), (Ts / 2, 4)); b.Han((-Ts / 2, 4), (-Ts / 2 - 4, 4), (-Ts / 2, 0));
                b.Kt(-Ts / 2, 4, -Ts / 2 - 2, 2, "a", -Ts / 2 - 4.4, 0.2);
            }),
            new("Hàn góc hai bên", "a: chiều cao tam giác cân có đỉnh là mép hàn thiết kế", "a GOC-2", b =>
            {
                ChuT(b, (-Ts / 2, 4), (Ts / 2, 4));
                foreach (int s in new[] { -1, 1 }) { double u = s * Ts / 2; b.Han((u, 4), (u + s * 4, 4), (u, 0)); b.Kt(u, 4, u + s * 2, 2, "a", u + s * 4.4, 0.2); }
            }),
            new("Hàn giữa 3 cấu kiện hoặc đường hàn 4 cạnh", "Lực từ A đến B: a = t2 (t2 < t3). Lực từ C đến A, B: a = b, b ≥ 6 mm", "V", b =>
            {
                b.Ban((-Lt, 2), (-1.4, 2), (-4, 8), (-Lt, 8)); b.Ban((1.4, 2), (Lt, 2), (Lt, 10), (4.6, 10)); b.Ban((-Ts / 2, -9), (Ts / 2, -9), (Ts / 2, 1.8), (-Ts / 2, 1.8));
                b.Han((-1.4, 1.2), (1.4, 1.2), (4.6, 10), (0.5, 10.4), (-4.2, 8));
                b.Kt(-Lt - 2.5, 2, -Lt - 2.5, 8, "t2", -Lt - 5.5, 5); b.Kt(Lt + 2.5, 2, Lt + 2.5, 10, "t3", Lt + 5.5, 6); b.Kt(-Ts / 2, -11, Ts / 2, -11, "t1", Ts / 2 + 3, -11);
                b.Chu("A", -16, 10.6); b.Chu("B", 16, 12.3); b.Chu("C", Ts / 2 + 2.6, -5); b.Chu("b", 0, 12.4);
            }),
        };

        private Hinh BangHan(string ten, int tu, int den)
        {
            var hang = new List<string[]> { new[] { "STT", "LOẠI LIÊN KẾT", "MINH HOẠ", "CHIỀU CAO ĐƯỜNG HÀN a", "KÝ HIỆU" } };
            for (int i = tu; i < den; i++) hang.Add(new[] { (i + 1).ToString(), CacLoai[i].Ten, "", CacLoai[i].ChieuCao, "" });
            var b = Bang(ten, new double[] { 11, 66, 66, 64, 24 }, new[] { true, false, true, false, true }, hang, hHang: 9);
            // Hàng minh hoạ cao 29, hàng tiêu đề giữ 9
            b.Cao += (den - tu) * 20; b.HHang = 29; b.HTieuDe = 9;
            b.VeO = (r, c, x, y, w, h) => { if (r < 1) return; var but = new But(_to, x + w / 2, y + h / 2); if (c == 2) CacLoai[tu + r - 1].Ve(but); else if (c == 4) VeKyHieu(but, CacLoai[tu + r - 1].KyHieu); };
            return HinhBang(b);
        }

        // ─────────── ký hiệu mối hàn ───────────

        /// <summary>Ký hiệu nét mối hàn trong ô: V, nửa V, K, X, hàn góc một bên, hai bên; có chữ a khi chiều cao đường hàn phải ghi trên bản vẽ.</summary>
        private static void VeKyHieu(But b, string kh)
        {
            bool a = kh.StartsWith("a ", StringComparison.Ordinal); if (a) b.Chu("a", -5, 0);
            const string L = "KC-CHITIET";
            switch (a ? kh.Substring(2) : kh)
            {
                case "V": b.Duong(L, (-2, 2.5), (0, -2.5), (2, 2.5)); break;
                case "NUA-V": b.Duong(L, (-1, 2.5), (-1, -2.5), (1.8, 2.5)); break;
                case "K": b.Duong(L, (-1.5, 2.5), (-1.5, -2.5)); b.Duong(L, (1.5, 2.5), (-1.5, 0), (1.5, -2.5)); break;
                case "X": b.Duong(L, (-2, 2.5), (2, -2.5)); b.Duong(L, (-2, -2.5), (2, 2.5)); break;
                case "GOC": b.Duong(L, (-5 + 2, 0), (4, 0)); b.Duong(L, (-1, 0), (-1, 3.5), (2.5, 0)); break;
                case "GOC-2": b.Duong(L, (-5 + 2, 0), (4, 0)); b.Duong(L, (-1, 0), (-1, 3), (2.5, 0), (-1, -3), (-1, 0)); break;
            }
        }

        // ─────────── bảng siết bu lông ───────────
        private BangChuanBi BangSiet()
        {
            var hang = new List<string[]> { new[] { "BU LÔNG 8.8", "LỰC CĂNG TRƯỚC (kN)", "MÔ MEN SIẾT (Nm)", "LỰC CĂNG, SIẾT MÁY ĐẬP (kN)" } };
            hang.AddRange(LucSiet88.Select(x => new[] { $"M{x.D}", x.LucCang.ToString(), x.MoMen.ToString(), x.MayDap.ToString() }));
            return Bang("LỰC SIẾT BU LÔNG CẤP BỀN 8.8", new double[] { 28, 34, 34, 42 }, new[] { true, true, true, true }, hang);
        }

        // ─────────── bu lông neo ───────────
        private static double DaiRen(ChanCotKc c) => 60 + 4 * c.DuongKinh;

        private Hinh HinhBuLongNeo(ChanCotKc c, int tl)
        {
            double d = c.DuongKinh, L = c.DaiThanhNeo, ren = DaiRen(c), moc = 4 * d;
            // Vẽ quay ngang cho gọn: ren bên trái, móc bên phải
            var h = OHinh($"BU LÔNG NEO M{d:0}", tl, 0, -moc, L, d / 2 + 4, 1, 2);
            h.Ve = hh =>
            {
                double r = d / 2, e = 0.8 * d, o = 0.87 * d;
                Da("KC-BULONG", new[] { (0, r), (L, r), (L, -moc), (L - d, -moc), (L - d, -r), (0, -r) });
                for (double u = 0; u < ren; u += Math.Max(d / 6, 0.6 * tl)) Duong("KC-BULONG", u, -r, Math.Min(ren, u + d / 8), r);
                Duong("KC-BULONG", ren, -r, ren, r);
                double u0 = ren - 2 * e - 10;
                ThepCat("KC-BANMA", ren - 8, -1.4 * d, ren, 1.4 * d);
                foreach (var u in new[] { u0, u0 + e }) ChuNhat("KC-BULONG", u, -o, u + e, o);
                Duong(LopTim, -3 * tl, 0, L + 2 * tl, 0);
                GhiChu($"Bu lông neo M{d:0}, {QC.MacBuLong}, đầu ren mạ kẽm nhúng nóng, bôi mỡ và bọc kín khi đổ bê tông", L - d / 2, -moc * 0.55);
                GhiChu("2 đai ốc + 1 long đen mỗi bu lông", u0 + e, o);
                GhiChuPhai();
                KtDuoi(new[] { 0, ren, L }); KtDuoi(new[] { 0, L }, 1); KtTrai(new[] { -moc, 0 });
            };
            return h;
        }

        /// <summary>Mặt bằng định vị bu lông neo theo tim cột, dưỡng thép góc L40x40x4 hàn khung giữ bu lông khi đổ bê tông.</summary>
        private Hinh HinhDinhVi(ChanCotKc c, TietDienKc td, int soCot, int tl)
        {
            var bl = c.BuLongCot; double a = c.BanDeB / 2, b = c.BanDeH / 2;
            var us = bl.Select(p => Math.Round(p.B, 1)).Distinct().OrderBy(x => x).ToList(); var vs = bl.Select(p => Math.Round(p.H, 1)).Distinct().OrderBy(x => x).ToList();
            double gu = us.Max() + 30, gv = vs.Max() + 30, mu = Math.Max(a, gu), mv = Math.Max(b, gv);
            var h = OHinh($"ĐỊNH VỊ BU LÔNG NEO {c.SoBuLong}M{c.DuongKinh:0} – BẢN ĐẾ {c.BanDeB:0}x{c.BanDeH:0}", tl, -mu, -mv, mu, mv, 2, 2);
            h.Ve = hh =>
            {
                Da("KC-MONG-KHUAT", new[] { (-a, -b), (a, -b), (a, b), (-a, b) });
                ChuICat("KC-COT", td, 0, td.H / 2, td.H);
                foreach (int s in new[] { -1, 1 })
                {
                    foreach (var v in new[] { gv, gv - 4, gv - 40 }) Duong("KC-BANMA", -gu, s * v, gu, s * v);
                    foreach (var u in new[] { gu, gu - 4, gu - 40 }) Duong("KC-BANMA", s * u, -gv, s * u, gv);
                }
                foreach (var (u, v) in bl) BuLongMatDep(u, v, c.DuongKinh);
                Duong(LopTim, -mu - 3 * tl, 0, mu + 3 * tl, 0); Duong(LopTim, 0, -mv - tl, 0, mv + 3 * tl);
                GhiChu($"{c.SoBuLong} bu lông neo M{c.DuongKinh:0}, L = {c.DaiThanhNeo:0}", bl.Max(p => p.B) + c.DuongKinh * 0.6, vs[vs.Count - 1]);
                GhiChu($"Dưỡng L40x40x4 hàn khung kín, khoan lỗ Φ{c.DuongKinh + 2:0}", gu, vs.Count > 2 ? vs[1] + 40 : 40);
                GhiChu($"Cột {td.Ten}", td.B / 2, -td.H / 2 + td.Tf / 2);
                GhiChu($"Bản đế PL{c.BanDeDay:0}x{c.BanDeB:0}x{c.BanDeH:0}, lỗ Φ{c.DuongKinh + 6:0}", a, -b + 15);
                GhiChu($"Dùng cho {soCot} cột", 0, -mv * 0.75);
                GhiChuPhai();
                KtDuoi(us.Concat(new[] { 0.0 })); KtDuoi(new[] { -a, a }, 1); KtTrai(vs.Concat(new[] { 0.0 })); KtTrai(new[] { -b, b }, 1);
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var q = _m.QuyTacKetCau; var ds = new List<BangChuanBi>(); double W = _c.KhungTen.Rong;
            var kieu = KieuChan;
            if (kieu.Count > 0)
            {
                var hang = new List<string[]> { new[] { "BU LÔNG NEO", "L (mm)", "REN (mm)", "SỐ CỘT", "SỐ CÁI" } };
                hang.AddRange(kieu.GroupBy(k => (k.C.DuongKinh, k.C.DaiThanhNeo)).OrderBy(g => g.Key.DuongKinh)
                    .Select(g => new[] { $"M{g.Key.DuongKinh:0}", $"{g.Key.DaiThanhNeo:0}", $"{DaiRen(g.First().C):0}", g.Sum(k => k.SoCot).ToString(), g.Sum(k => k.SoCot * k.C.SoBuLong).ToString() }));
                ds.Add(Bang("BU LÔNG NEO", new[] { 45, 35, 35, 35, W - 150 }, new[] { true, true, true, true, true }, hang));
            }
            ds.Add(Bang("VẬT LIỆU", new[] { 70, W - 70 }, new[] { false, false }, new List<string[]>
            {
                new[] { "Thép tấm, thép hình", q.Thep.MacThep },
                new[] { "Bu lông liên kết khung", QC.MacBuLongLienKet },
                new[] { "Bu lông xà gồ", "cấp bền 4.6" },
                new[] { "Bu lông neo", QC.MacBuLong },
                new[] { "Que hàn", "N42 (E43xx) hoặc loại cùng cường độ" },
                new[] { "Đường hàn góc không ghi", $"hf = {QC.ChieuCaoDuongHan:0} mm" },
            }, coTieuDe: false));
            var g = new List<string>
            {
                "Kích thước ghi trên bản vẽ là mm, cao độ là m.",
                "Đường hàn kéo dài liên tục dọc theo đường tiếp giáp giữa hai cấu kiện, ngấu đều, không cháy chân, không rỗ khí, không lẫn xỉ.",
                "Không nối bản bụng tại vị trí nối bản cánh; các mối nối so le nhau, tránh vị trí mô men lớn.",
                "Liên kết hàn phải nghiệm thu đạt yêu cầu kỹ thuật trước khi sơn chống gỉ.",
                "Trước khi siết, ren và bề mặt dưới đai ốc phải sạch, bôi mỡ. Siết từ giữa bản bích ra ngoài, siết ít nhất hai vòng, kiểm tra lại bằng cờ lê lực.",
                "Đặt bu lông neo bằng dưỡng thép góc, kiểm tra tim và cao độ trước và sau khi đổ bê tông.",
                "Làm sạch bề mặt Sa 2,5, sơn 1 lớp chống gỉ và 2 lớp phủ. Mặt tiếp xúc bản bích và vùng hàn hiện trường chỉ sơn lót.",
                "Gia công, lắp ráp và nghiệm thu theo TCVN 170:2007; thiết kế theo TCVN 5575.",
                "Nhà thầu lập bản vẽ chế tạo, được duyệt mới gia công; sản xuất thử một cấu kiện mỗi loại trước khi làm hàng loạt.",
                "Bản vẽ có chỗ chưa khớp thì báo thiết kế trước khi thi công; mọi thay đổi phải được thiết kế và chủ đầu tư đồng ý.",
            };
            if (kieu.Count > SoKieuVe) g.Add($"Tờ vẽ {SoKieuVe} kiểu chân cột nhiều nhất trong {kieu.Count} kiểu; các kiểu còn lại định vị theo tờ {ChiTietMongKc.TenBanVe}.");
            ds.Add(BangGhiChu(g));
            return ds;
        }
    }
}
