using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe.KetCau;
using NhaXuong.SketchUp;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Một nút liên kết của khung thép: tên ghi trên tờ chi tiết và tâm nút.</summary>
    /// <param name="Cao">Nửa chiều cao nút.</param>
    /// <param name="Lui">Từ tâm nút ra mặt phẳng cắt ngang thanh nối vào nút, nằm ngay trước mặt bản bích, để hình cắt thấy đủ bản bích và bu lông; 0 là cắt qua tâm nút.</param>
    internal sealed record NutLienKet(string Ten, Diem3 Tam, double Cao = 0, double Lui = 0)
    {
        /// <summary>Nút của thanh chạy dọc nhà (giằng cột, dầm phụ): không thấy trên hình đứng của khung ngang.</summary>
        public bool DocNha { get; init; }
    }

    /// <summary>Bản mã, bản bích, sườn, bu lông của khung thép thành khối 3D, để tờ chi tiết trích có đủ chi tiết nút. Kích thước, số bu lông lấy từ
    /// <see cref="HinhHocKhungKc"/>, cùng nguồn với bộ bản vẽ kết cấu. Khung bê tông không có các chi tiết này.</summary>
    internal sealed partial class LienKet3D
    {
        public const string Nhan = "Liên kết", NhanCauTruc = "Cầu trục";
        private const string Thep = "Thép bản mã sơn", BuLong = "Bu lông mạ kẽm";

        private sealed record Cum(Hop3 Hop, Func<IEnumerable<(string Khuon, KhoiSk Khoi)>> Dung);

        private readonly MoHinhDaDung _m;
        private readonly HinhHocKhungKc _hh;
        private readonly List<Cum> _cum = new();
        public List<NutLienKet> Nut { get; } = new();
        private MoHinhKetCau KC => _m.KetCau;

        public LienKet3D(MoHinhDaDung m)
        {
            _m = m; _hh = new HinhHocKhungKc(m);
            if (KC.VatLieuKhung == VatLieuKc.Thep && KC.KhungNgang.Count > 0)
            {
                foreach (var k in KC.KhungNgang) { Khung(k); XaGo(k); }
                CotHoi(); DamPhu(); Giang();
            }
            VaiCot();
        }

        /// <summary>Các khối chạm vào hộp, toạ độ công trình.</summary>
        public IEnumerable<KhoiVung> Trong(Hop3 hop)
        {
            foreach (var c in _cum.Where(c => c.Hop.Cat(hop)))
                foreach (var (khuon, k) in c.Dung())
                    if (LayKhoi.Dua(k, p => p, Nhan, khuon, khuon, hop) is { } v) yield return v;
        }

        private void Them(Diem3 tam, double r, Func<IEnumerable<(string, KhoiSk)>> dung) => _cum.Add(new(new(tam - new Diem3(r, r, r), tam + new Diem3(r, r, r)), dung));

        // ───────────── khối cơ bản ─────────────

        /// <summary>Bản thép trong mặt phẳng khung (y, z), dày từ x0 đến x1.</summary>
        private static (string, KhoiSk) Ban(string ten, IEnumerable<(double Y, double Z)> bien, double x0, double x1)
        {
            var d = bien.ToList();
            return ($"{ten}", CanhSketchUp.Keo(ten, Thep, d.Select(p => new Diem3(x0, p.Y, p.Z)), new Diem3(x1 - x0, 0, 0)));
        }

        /// <summary>Bu lông kẹp chặt tập bản dày <paramref name="kep"/>, tâm tập bản tại <paramref name="c"/>, đầu mũ phía trước theo hướng <paramref name="d"/>.</summary>
        private static IEnumerable<(string, KhoiSk)> Bu(Diem3 c, Diem3 d, double kep, double phi)
        {
            string ten = $"Bu lông {CauTaoLienKetKc.TenBuLong(phi, CauTaoLienKetKc.ChieuDaiBuLong(kep, phi))}";
            d = d.DonVi; var u = DungMoHinh3D.LenVuongGoc(d); var n = u.Cheo(d).DonVi; double r = 0.9 * phi / Math.Cos(Math.PI / 6), nua = kep / 2, dem = 0.15 * phi;
            KhoiSk Luc(string t, double a, double day) => CanhSketchUp.Keo(t, BuLong, Enumerable.Range(0, 6).Select(j => c + d * a + n * (r * Math.Cos(j * Math.PI / 3)) + u * (r * Math.Sin(j * Math.PI / 3))), d * day);
            yield return (ten, CanhSketchUp.Ong("Thân bu lông", BuLong, c - d * (nua + dem + 1.15 * phi), c + d * nua, phi));
            yield return (ten, Luc("Đầu bu lông", nua, 0.65 * phi));
            yield return (ten, CanhSketchUp.Ong("Long đen", BuLong, c - d * (nua + dem), c - d * nua, 2 * phi, 16));
            yield return (ten, Luc("Đai ốc", -nua - dem - 0.8 * phi, 0.8 * phi));
        }

        // ───────────── khung ngang ─────────────

        private void Khung(KhungNgangKc k)
        {
            var hh = _hh; double x = k.X, t = hh.TBich, d = hh.D, wB = CauTaoLienKetKc.RongBanBich(KC.Keo.B), g = CauTaoLienKetKc.KhoangCachDay(KC.Keo.B), sb = CauTaoLienKetKc.SuonBanBichDay;
            var cotY = k.Thanh.Where(q => q.Loai == LoaiThanhKhung.Cot).Select(q => k.TimNut(q.NutCuoi).Y).ToList();
            bool Co(HinhHocKhungKc.CotVe c) => cotY.Any(y => Math.Abs(y - c.Y) < 1);
            string Truc(HinhHocKhungKc.CotVe c) => $"{k.Truc}-{c.Truc}";
            // Cặp bu lông hai bên bụng, trục nằm trong mặt phẳng khung theo hướng (cy, cz).
            IEnumerable<(string, KhoiSk)> Cap(double y, double z, double cy, double cz, double kep) => new[] { -1, 1 }.SelectMany(s => Bu(new Diem3(x + s * g / 2, y, z), new Diem3(0, cy, cz), kep, d));

            foreach (var c in hh.Cots.Where(Co))
            {
                // Sườn cột hai phía bụng, bản đầu cột.
                foreach (double z in hh.SuonCotZ(c))
                    Them(new(x, c.Y, z), c.Td.H, () => new[] { -1, 1 }.Select(s => Ban("Sườn cột PL12", ChuNhat(c.Trai + c.Td.Tf, z - 6, c.Phai - c.Td.Tf, z + 6), x + s * c.Td.Tw / 2, x + s * (c.Td.B / 2 - 5))));
                foreach (int phia in new[] { -1, 1 })
                {
                    int j = hh.Cots.IndexOf(c) + phia; if (j < 0 || j >= hh.Cots.Count || !Co(hh.Cots[j])) continue;
                    var lk = hh.LienKetCotKeo(c, phia); double yB = lk.YMat + phia * t, giua = (lk.ZTren + lk.ZDuoi) / 2;
                    var tam = new Diem3(x, lk.YMat + phia * t / 2, giua); Nut.Add(new($"Liên kết kèo với cột {Truc(c)}", tam, (lk.ZTren - lk.ZDuoi) / 2, phia * (t / 2 + 60)));
                    Them(tam, (lk.ZTren - lk.ZDuoi) / 2 + 300, () =>
                        new[] { Ban($"Bản bích PL{t:0}x{wB:0}x{lk.ZTren - lk.ZDuoi:0}", new[] { (lk.YMat, lk.ZTren), (yB, hh.Mai.Zt(yB)), (yB, lk.ZDuoi), (lk.YMat, lk.ZDuoi) }, x - wB / 2, x + wB / 2), Suon(yB, lk.ZDuoi, phia, x, sb) }
                        .Concat(lk.Hang.SelectMany(z => Cap(lk.YMat + phia * (t - c.Td.Tf) / 2, z, phia, 0, t + c.Td.Tf))));
                }
            }
            for (int i = 0; i + 1 < hh.Cots.Count; i++)
            {
                var (a, b) = (hh.Cots[i], hh.Cots[i + 1]);
                if (!Co(a) || !Co(b)) continue;
                foreach (var mn in hh.MoiNoiNhip(a, b))
                {
                    double zt = hh.Mai.Zt(mn.Y), hk = hh.HKeo(mn.Y);
                    if (mn.Noc)
                    {
                        var lk = hh.LienKetNoc(mn.Y); var tam = new Diem3(x, mn.Y, (lk.ZTren + lk.ZDuoi) / 2); Nut.Add(new($"Nối kèo tại nóc trục {k.Truc}", tam, (lk.ZTren - lk.ZDuoi) / 2, t + 60));
                        Them(tam, (lk.ZTren - lk.ZDuoi) / 2 + 300, () => new[] { -1, 1 }.SelectMany(s => new[]
                            {
                                Ban($"Bản bích PL{t:0}x{wB:0}x{lk.ZTren - lk.ZDuoi:0}{(s < 0 ? "" : " ")}", new[] { (mn.Y, lk.ZTren), (mn.Y + s * t, hh.Mai.Zt(mn.Y + s * t)), (mn.Y + s * t, lk.ZDuoi), (mn.Y, lk.ZDuoi) }, x - wB / 2, x + wB / 2),
                                Suon(mn.Y + s * t, lk.ZDuoi, s, x, sb),
                            }).Concat(lk.Hang.SelectMany(z => Cap(mn.Y, z, 1, 0, 2 * t))));
                        continue;
                    }
                    double doc = hh.Doc(mn.Y), cs = HinhHocKhungKc.CosOf(doc), sn = doc * cs;
                    (double Y, double Z) P(double doc1, double xuong) => (mn.Y + cs * doc1 + sn * xuong, zt + sn * doc1 - cs * xuong);
                    var (ty, tz) = P(0, hk / 2); var tam2 = new Diem3(x, ty, tz); Nut.Add(new($"Nối kèo trục {k.Truc}", tam2, hk / 2, t + 60 + hk / 2 * Math.Abs(sn)));
                    Them(tam2, hk / 2 + 350, () => new[] { -1, 1 }.SelectMany(s => new[]
                        {
                            Ban($"Bản bích PL{t:0}x{wB:0}x{hk + 100:0}{(s < 0 ? "" : " ")}", new[] { P(0, 0), P(s * t, 0), P(s * t, hk + 100), P(0, hk + 100) }, x - wB / 2, x + wB / 2),
                            Ban($"Sườn bản bích PL{sb:0}", new[] { P(s * t, hk), P(s * (t + 127), hk), P(s * t, hk + 85) }, x - sb / 2, x + sb / 2),
                        }).Concat(hh.LienKetNoi(mn.Y).SelectMany(r => { var (y, z) = P(0, -r); return Cap(y, z, cs, sn, 2 * t); })));
                }
                foreach (var dam in hh.DamSanNhip(i)) DamSan(k, dam);
            }
            // Sườn bụng kèo ở chỗ hết nách.
            if (KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5)
                foreach (double y in hh.Cots.Where(Co).SelectMany(c => new[] { c.Trai - KC.NachDai, c.Phai + KC.NachDai }).Where(y => y > hh.Cots[0].Y && y < hh.Cots[hh.Cots.Count - 1].Y))
                {
                    double s = hh.Doc(y), c = HinhHocKhungKc.CosOf(s), sn = s * c, h = hh.HKeo(y), tf = KC.Keo.Tf, z = hh.Mai.Zt(y);
                    (double, double) P(double a, double b) => (y + c * a + sn * b, z + sn * a - c * b);
                    Them(new(x, y, z - h / 2), h / 2 + 100, () => new[] { -1, 1 }.Select(q => Ban("Sườn bụng kèo PL10", new[] { P(-5, tf), P(5, tf), P(5, h - tf), P(-5, h - tf) }, x + q * KC.Keo.Tw / 2, x + q * (KC.Keo.B / 2 - 5))));
                }
        }

        private static (double, double)[] ChuNhat(double y0, double z0, double y1, double z1) => new[] { (y0, z0), (y1, z0), (y1, z1), (y0, z1) };

        /// <summary>Sườn tam giác đỡ đoạn bản bích kéo dài dưới cánh dưới kèo.</summary>
        private (string, KhoiSk) Suon(double y, double zDuoi, int phia, double x, double day)
        {
            double zc = _hh.ZDuoi(y), hs = Math.Abs(zc - zDuoi) - 15, w = 1.5 * hs;
            return Ban($"Sườn bản bích PL{day:0}", new[] { (y, zc), (y + phia * w, _hh.ZDuoi(y + phia * w)), (y, zc - hs) }, x - day / 2, x + day / 2);
        }

        private void DamSan(KhungNgangKc k, HinhHocKhungKc.DamSanVe dam)
        {
            var hh = _hh; double x = k.X, t = hh.TBich, d = hh.D, wB = CauTaoLienKetKc.RongBanBich(dam.Td.B), g = CauTaoLienKetKc.KhoangCachDay(dam.Td.B), zt = dam.ZTren, zb = zt - dam.Td.H, keo = CauTaoLienKetKc.KeoDaiDuoi;
            var lk = hh.LienKetDamSan(dam);
            foreach (var (y, s, c) in new[] { (dam.Y0, 1, dam.CotTrai), (dam.Y1, -1, dam.CotPhai) })
            {
                double tc = c?.Td.Tf ?? 12, yb = y + s * t; var tam = new Diem3(x, y + s * t / 2, (lk.ZTren + lk.ZDuoi) / 2);
                Nut.Add(new($"Liên kết dầm sàn tầng {dam.Tang} với cột {k.Truc}{(c == null ? "" : "-" + c.Truc)}", tam, (lk.ZTren - lk.ZDuoi) / 2, s * (t / 2 + 60)));
                Them(tam, (lk.ZTren - lk.ZDuoi) / 2 + 200, () =>
                    new[] { Ban($"Bản bích PL{t:0}x{wB:0}x{lk.ZTren - lk.ZDuoi:0}", ChuNhat(y, lk.ZDuoi, yb, lk.ZTren), x - wB / 2, x + wB / 2) }
                    .Concat(!dam.Cung ? Array.Empty<(string, KhoiSk)>() : new[]
                    {
                        Ban("Sườn bản bích PL10", new[] { (yb, zt), (yb, lk.ZTren), (yb + s * 40, lk.ZTren), (yb + s * 120, zt) }, x - 5, x + 5),
                        Ban("Sườn bản bích PL10", new[] { (yb, zb), (yb, lk.ZDuoi), (yb + s * 40, lk.ZDuoi), (yb + s * 120, zb) }, x - 5, x + 5),
                    })
                    .Concat(lk.Hang.SelectMany(z => new[] { -1, 1 }.SelectMany(q => Bu(new Diem3(x + q * g / 2, y + s * (t - tc) / 2, z), new Diem3(0, s, 0), t + tc, d)))));
            }
            foreach (double y in hh.MoiNoiDam(dam))
            {
                var tam = new Diem3(x, y, (zt + zb) / 2); Nut.Add(new($"Nối dầm sàn tầng {dam.Tang} trục {k.Truc}", tam, dam.Td.H / 2, t + 60));
                Them(tam, dam.Td.H / 2 + 200, () => new[] { -1, 1 }.Select(s => Ban($"Bản bích PL{t:0}x{wB:0}x{zt - zb + keo:0}{(s < 0 ? "" : " ")}", ChuNhat(y, zb - keo, y + s * t, zt), x - wB / 2, x + wB / 2))
                    .Concat(hh.LienKetNoiDam(dam).SelectMany(r => new[] { -1, 1 }.SelectMany(q => Bu(new Diem3(x + q * g / 2, y, zt + r), Diem3.TrucY, 2 * t, d)))));
            }
        }

        /// <summary>Bản mã đỡ xà gồ mái trên cánh kèo, hai bu lông M12 xuyên bụng xà gồ.</summary>
        private void XaGo(KhungNgangKc k)
        {
            double hm = KC.XaGoMai.H - 30, day = Math.Max(KC.XaGoMai.Tw, 2); if (hm < 40) return;
            foreach (var h in KC.XaGoMaiDs.Where(h => k.X > h.X0 - 1 && k.X < h.X1 + 1))
            {
                double s = _hh.Doc(h.Y), c = HinhHocKhungKc.CosOf(s), sn = s * c; int g = s > 0 ? -1 : 1;
                // Trong mô hình 3D bụng xà gồ nằm giữa bề rộng tiết diện.
                (double Y, double Z) P(double a, double b) => (h.Y + c * a - sn * b, h.Z + sn * a + c * b);
                double a0 = -g * day / 2, a1 = a0 - g * 6;
                Them(new(k.X, h.Y, h.Z + hm / 2), hm + 100, () => new[] { Ban($"Bản mã xà gồ PL6x120x{hm:0}", new[] { P(a0, 0), P(a1, 0), P(a1, hm), P(a0, hm) }, k.X - 60, k.X + 60) }
                    .Concat(new[] { 0.3, 0.75 }.SelectMany(q => { var (y, z) = P((a1 + g * day / 2) / 2, hm * q); return Bu(new(k.X, y, z), new(0, c, sn), 6 + day, 12); })));
            }
        }

        /// <summary>Đầu cột hồi: bản đầu cột và hai bu lông M16 bắt lên cánh dưới kèo.</summary>
        private void CotHoi()
        {
            foreach (var c in KC.Cot.Where(c => c.Cot.Loai == LoaiCot.Hoi))
            {
                double x = c.Cot.X, y = c.Cot.Y, z = _hh.ZDuoi(y), b = c.TietDien.B / 2, h = c.TietDien.H / 2;
                Nut.Add(new($"Đầu cột hồi {c.Cot.ViTri}", new(x, y, z)));
                Them(new(x, y, z), h + 200, () => new[] { ("Bản đầu cột PL12", CanhSketchUp.Hop("Bản đầu cột PL12", Thep, x - h - 10, y - b - 30, z - 12, x + h + 10, y + b + 30, z)) }
                    .Concat(new[] { -1, 1 }.SelectMany(s => Bu(new(x + s * Math.Min(45, KC.Keo.B / 2 - 25), y + b + 8, z + (KC.Keo.Tf - 12) / 2), Diem3.TrucZ, 12 + KC.Keo.Tf, 16))));
            }
        }

        /// <summary>Dầm phụ sàn bắt vào bản mã hàn ở bụng dầm chính.</summary>
        private void DamPhu()
        {
            if (KC.DamSanPhu.Count == 0) return;
            var dc = KC.DamChinhSan; int n = _hh.BuLongDamPhu; double hm = _hh.BanMaDamPhuCao, vMa = -_hh.CatVatDamPhu - 10, ud = dc.B / 2 + 15;
            foreach (var p in KC.DamSanPhu)
            {
                var d = new Diem3(p.X1 - p.X0, p.Y1 - p.Y0, 0).DonVi; var ngang = Diem3.TrucZ.Cheo(d); double lech = p.TietDien.Tw / 2;
                foreach (var chinh in KC.DamSanChinh.Where(q => q.Tang == p.Tang))
                {
                    // Dầm chính chạy ngang nhà ở hoành độ cố định; dầm phụ dọc nhà gối vào hai phía.
                    if (Math.Abs(chinh.X0 - chinh.X1) > 1 || Math.Abs(d.X) < 0.99 || p.Y0 < Math.Min(chinh.Y0, chinh.Y1) - 1 || p.Y0 > Math.Max(chinh.Y0, chinh.Y1) + 1) continue;
                    foreach (int s in new[] { -1, 1 })
                    {
                        if (s > 0 ? chinh.X0 < Math.Min(p.X0, p.X1) - 1 || chinh.X0 > Math.Max(p.X0, p.X1) - 100 : chinh.X0 > Math.Max(p.X0, p.X1) + 1 || chinh.X0 < Math.Min(p.X0, p.X1) + 100) continue;
                        double x = chinh.X0, y = p.Y0, z = p.ZTren + vMa;
                        if (s > 0) Nut.Add(new($"Liên kết dầm phụ với dầm chính tầng {p.Tang}", new(x, y, z - hm / 2), hm / 2) { DocNha = true });
                        Them(new(x + s * ud, y, z - hm / 2), hm / 2 + 200, () => new[] { ($"Bản mã PL10x{ud + 90 - dc.Tw / 2:0}x{hm:0}", CanhSketchUp.Hop("Bản mã", Thep, x + s * dc.Tw / 2, y + lech, z - hm, x + s * (ud + 90), y + lech + 10, z)) }
                            .Concat(Enumerable.Range(0, n).SelectMany(i => Bu(new(x + s * (ud + 45), y + 5, z - 40 - i * 70), Diem3.TrucY, 10 + p.TietDien.Tw, 16))));
                    }
                }
            }
        }

        // ───────────── giằng ─────────────

        /// <summary>Bản mã hai đầu thanh giằng cột, giằng mái: hàn vào bụng cột, bụng kèo; thép góc bắt bu lông M16, thanh tròn xiết đai ốc.</summary>
        private void Giang()
        {
            foreach (var (ds, cot) in new[] { (KC.GiangCotDs, true), (KC.GiangMaiDs, false) })
                foreach (var g in ds)
                {
                    var a = new Diem3(g.X0, g.Y0, g.Z0); var b = new Diem3(g.X1, g.Y1, g.Z1); var td = g.TietDien;
                    foreach (var (p, q) in new[] { (a, b), (b, a) })
                    {
                        var d = (q - p).DonVi; if (Math.Abs(d.X) < 0.05) continue;
                        // Bản mã nằm trong mặt phẳng chứa thanh và phương dọc nhà.
                        var phap = d.Cheo(Diem3.TrucX).DonVi; var n = phap.Cheo(d).DonVi; double cat = 1 / Math.Abs(d.X);
                        double bung = (cot ? KC.Cot.Select(c => c.TietDien.Tw).DefaultIfEmpty(8).First() : KC.Keo.Tw) / 2, mep = cot ? KC.Cot.OrderBy(c => Math.Abs(c.Cot.X - p.X) + Math.Abs(c.Cot.Y - p.Y)).First().TietDien.B / 2 : KC.Keo.B / 2;
                        var (md, _) = HinhHocKhungKc.BuLongGiang(td); double t0 = mep * cat + 60, cuoi = t0 + (Math.Max(md, 1) - 1) * 70 + 50, canh = Math.Max(1.5, td.Tw);
                        var p0 = p; int sx = Math.Sign(d.X);
                        Diem3 Q(double t, double w) => p0 + d * t + n * w;
                        // Mép hàn nằm sát bụng cột, bụng kèo.
                        Diem3 Mep(double w) { var v = Q(0, w); return v + d * ((sx * bung - (v.X - p0.X)) / d.X); }
                        if (cot) Nut.Add(new($"Liên kết giằng cột trục {g.Mat}", p + d * mep) { DocNha = true });
                        Them(p + d * mep, cuoi + 200, () => new[] { ("Bản mã giằng PL10", CanhSketchUp.Keo("Bản mã giằng PL10", Thep, new[] { Mep(-120), Q(cuoi, -90), Q(cuoi, 90), Mep(120) }.Select(v => v - phap * 5), phap * 10)) }
                            .Concat(md == 0 ? Bu(Q(t0 + 12, 0), d, 24, Math.Max(td.H, 12)) : Enumerable.Range(0, md).SelectMany(i => Bu(Q(t0 + i * 70, 0), phap, 10 + 2 * canh, HinhHocKhungKc.DBuLongGiang))));
                    }
                }
        }
    }
}
