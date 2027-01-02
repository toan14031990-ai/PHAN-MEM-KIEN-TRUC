using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;

namespace NhaXuong.Structural.NoiLuc
{
    /// <summary>Bộ chuyển mô hình kết cấu (Core, <see cref="KhungNgangKc"/> – luồng A mốc 6) → sơ đồ tính.
    /// Hình học tim cấu kiện, tiết diện (E, A, Ix, nách vát), liên kết, cột hồi và tên thanh lấy từ mô hình kết cấu,
    /// để sơ đồ tính, bản vẽ khung ngang và thiết kế tiết diện dùng chung một nguồn. Tải vẫn đặt theo phần tử của bảng tải mốc 4
    /// (kèo theo toạ độ Y, cột theo cao độ Z); đố cửa trời và dầm sàn văn phòng (không có trong khung kết cấu) giữ hình học mốc 4.</summary>
    public sealed partial class DungSoDoTinh
    {
        private MoHinhKetCau? Kc => _dungKetCau && _l.M.KetCau.KhungNgang.Count > 0 ? _l.M.KetCau : null;

        /// <summary>Khung kết cấu cùng hoành độ với khung của bảng tải (cột đôi khe nhiệt: theo X riêng từng cột).</summary>
        internal KhungNgangKc? TimKhungKc(double xM) => Kc?.KhungNgang.FirstOrDefault(k => Math.Abs(k.X / 1000 - xM) < 0.005);

        private static double ZTaiKc(KhungNgangKc k, ThanhKhung t, double y)
        {
            var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
            return Math.Abs(b.Y - a.Y) < 1e-9 ? a.Z : a.Z + (b.Z - a.Z) * (y - a.Y) / (b.Y - a.Y);
        }

        /// <summary>Tiết diện tính toán (kN, m) từ tiết diện kết cấu (mm, MPa).</summary>
        internal static TietDienTinh TuKc(TietDienKc t, string nguon) =>
            new() { Ten = t.Ten, E = t.E * 1000, A = t.A / 1e6, I = t.Ix / 1e12, Nguon = nguon, HinhDang = t };

        /// <summary>Bước 1b: nắn phần tử theo đường tim của khung kết cấu; thêm cột hồi.</summary>
        private void NanTheoKetCau(SoDoKhung kq, KhungNgangKc kk)
        {
            var kc = Kc!;
            double zMong = kc.ZMatMong / 1000;
            var mai = _l.Mai;
            double dK = kc.Keo.H / 2 / mai.CosAlpha / 1000;
            foreach (var p in kq.PhanTu.Where(p => p.Loai == "Keo"))
            {
                p.Z0 -= dK; p.Z1 -= dK;
            }
            foreach (var p in kq.PhanTu.Where(p => p.Loai == "Cot"))
            {
                var ds = kk.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot && Math.Abs(kk.TimNut(t.NutCuoi).Y / 1000 - p.Y0) < 0.005).ToList();
                if (ds.Count == 0) continue;
                double zTren = ds.Max(t => Math.Max(kk.TimNut(t.NutDau).Z, kk.TimNut(t.NutCuoi).Z)) / 1000;
                double zDuoi = ds.Min(t => Math.Min(kk.TimNut(t.NutDau).Z, kk.TimNut(t.NutCuoi).Z)) / 1000;
                zTren = TrenTimKeo(kq, p.Y0, zTren);
                p.Z0 = zDuoi; p.Z1 = zTren; p.S0Goc = zDuoi; p.S1Goc = zTren; p.ChieuDaiGoc = zTren - zDuoi;
            }
            foreach (var t in kk.Thanh.Where(t => t.Loai == LoaiThanhKhung.CotHoi))
            {
                var a = kk.TimNut(t.NutDau); var b = kk.TimNut(t.NutCuoi);
                var pt = new PhanTuTinh
                {
                    Ma = t.Ma, Loai = "CotHoi", MoTa = $"Cột hồi {t.ViTri} trong mặt phẳng khung đầu hồi (mô hình kết cấu)",
                    Y0 = a.Y / 1000, Z0 = a.Z / 1000, Y1 = b.Y / 1000,
                    // đoạn dưới của cột hồi bị dầm sàn chia (xưởng nhiều tầng) không nắn lên kèo
                    Z1 = kk.Thanh.Any(x => x.Loai == LoaiThanhKhung.CotHoi && x.NutDau == t.NutCuoi) ? b.Z / 1000 : TrenTimKeo(kq, b.Y / 1000, b.Z / 1000),
                };
                pt.S0Goc = pt.Z0; pt.S1Goc = pt.Z1; pt.ChieuDaiGoc = pt.ChieuDai;
                pt.TietDien = TuKc(t.TietDienDau, "mô hình kết cấu: cột hồi");
                kq.PhanTu.Add(pt);
            }
            kq.SoDo.GiaThiet.Add($"Sơ đồ dựng theo đường tim của mô hình kết cấu {kk.Ten}: chân cột tại mặt móng {So(zMong * 1000, "0")} mm, " +
                $"kèo theo tim (mặt trên kèo hạ {So(dK * 1000, "0")} mm), tiết diện, E, nách vát và liên kết lấy từ mô hình kết cấu (một nguồn với bản vẽ KC). " +
                "Tải đặt theo bảng tải trọng (kèo theo Y mặt bằng, cột theo cao độ; phần tải phân bố trên cột nằm trên đỉnh tim cột quy về lực tập trung tại đỉnh).");
        }

        /// <summary>Cao độ đúng trên đường tim kèo (đã hạ) tại y – để đỉnh cột nằm chính xác trên kèo (tránh lệch do làm tròn 0,1 mm).</summary>
        private static double TrenTimKeo(SoDoKhung kq, double y, double zGan)
        {
            var ds = kq.PhanTu.Where(k => k.Loai == "Keo" && y >= Math.Min(k.Y0, k.Y1) - 1e-9 && y <= Math.Max(k.Y0, k.Y1) + 1e-9)
                .Select(k => k.Z0 + (k.Z1 - k.Z0) * (y - k.Y0) / (k.Y1 - k.Y0)).ToList();
            return ds.Count == 0 ? zGan : ds.OrderBy(z => Math.Abs(z - zGan)).First();
        }

        /// <summary>Khoảng cách (m) dưới đó điểm chia phụ được gộp vào điểm sẵn có.</summary>
        private const double KhoangGopDiem = 0.05;

        /// <summary>Bước 4b: điểm chia kèo tại nút của khung kết cấu và chia nhỏ đoạn vát.</summary>
        private void DiemChiaKetCau(SoDoKhung kq, KhungNgangKc kk)
        {
            int soDoan = Math.Max(1, _ch.PhanTich.SoDoanNachVat);
            foreach (var keo in kq.PhanTu.Where(p => p.Loai == "Keo"))
            {
                foreach (var t in kk.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo))
                {
                    var a = kk.TimNut(t.NutDau); var b = kk.TimNut(t.NutCuoi);
                    int n = t.Vat ? soDoan : 1;
                    for (int i = 0; i <= n; i++)
                    {
                        double y = (a.Y + (b.Y - a.Y) * i / n) / 1000;
                        if (y <= keo.Y0 + 1e-6 || y >= keo.Y1 - 1e-6) continue;
                        double tc = (y - keo.Y0) / (keo.Y1 - keo.Y0);
                        // Điểm chia phụ trong đoạn vát chỉ để làm mịn: bỏ nếu sát một điểm đã có (tránh thanh vài mm làm ma trận suy biến)
                        if (i > 0 && i < n && keo.Diem.Any(d => Math.Abs(d - tc) * keo.ChieuDai < KhoangGopDiem)) continue;
                        keo.Diem.Add(tc);
                    }
                }
            }
            foreach (var c in kq.PhanTu.Where(p => p.Loai == "Cot"))
                foreach (var t in kk.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot))
                {
                    var a = kk.TimNut(t.NutDau); var b = kk.TimNut(t.NutCuoi);
                    if (Math.Abs(b.Y / 1000 - c.Y0) > 0.005) continue;
                    int n = t.Vat ? soDoan : 1;
                    for (int i = 0; i < n; i++)
                    {
                        double z = (a.Z + (b.Z - a.Z) * i / n) / 1000;
                        if (z <= c.Z0 + 1e-6 || z >= c.Z1 - 1e-6) continue;
                        double tc = (z - c.Z0) / (c.Z1 - c.Z0);
                        if (i > 0 && c.Diem.Any(d => Math.Abs(d - tc) * c.ChieuDai < KhoangGopDiem)) continue;
                        c.Diem.Add(tc);
                    }
                }
        }

        /// <summary>Bước 5b: tiết diện + mã cấu kiện cho một thanh tính toán (đoạn [ya, yb] × [za, zb]).</summary>
        private (TietDienTinh Td, string Ma)? TietDienKetCau(KhungNgangKc kk, PhanTuTinh p, double ya, double za, double yb, double zb)
        {
            double ym = (ya + yb) / 2 * 1000, zm = (za + zb) / 2 * 1000;
            switch (p.Loai)
            {
                case "Cot":
                {
                    var t = kk.Thanh.Where(x => x.Loai == LoaiThanhKhung.Cot).FirstOrDefault(x =>
                    {
                        var a = kk.TimNut(x.NutDau); var b = kk.TimNut(x.NutCuoi);
                        return Math.Abs(b.Y - ym) < 5 && zm >= Math.Min(a.Z, b.Z) - 1 && zm <= Math.Max(a.Z, b.Z) + 1;
                    });
                    if (t is { Vat: true })
                    {
                        var c0 = kk.TimNut(t.NutDau); var c1 = kk.TimNut(t.NutCuoi);
                        return (TuKc(CotVat.TheoTyLe(t.TietDienDau, t.TietDienCuoi, (zm - c0.Z) / (c1.Z - c0.Z)), $"mô hình kết cấu {t.Ma}: cột vát {t.TietDienDau.H:0}→{t.TietDienCuoi.H:0}, h tại giữa đoạn"), t.Ma);
                    }
                    return t == null ? null : (TuKc(t.TietDienDau, $"mô hình kết cấu {t.Ma}: {t.TietDienDau.NguonGoc}"), t.Ma);
                }
                case "Keo":
                {
                    var t = kk.Thanh.Where(x => x.Loai == LoaiThanhKhung.Keo).FirstOrDefault(x =>
                    {
                        var a = kk.TimNut(x.NutDau); var b = kk.TimNut(x.NutCuoi);
                        return ym >= Math.Min(a.Y, b.Y) - 1 && ym <= Math.Max(a.Y, b.Y) + 1;
                    });
                    if (t == null)
                    {
                        // phần vươn mái ngoài cột biên: tiết diện kèo
                        var kc = Kc!;
                        return (TuKc(kc.Keo, "mô hình kết cấu: kèo (đoạn vươn mái)"), p.Ma + "-VM");
                    }
                    var na = kk.TimNut(t.NutDau); var nb = kk.TimNut(t.NutCuoi);
                    if (!t.Vat) return (TuKc(t.TietDienDau, $"mô hình kết cấu {t.Ma}"), t.Ma);
                    double s = (ym - na.Y) / (nb.Y - na.Y);
                    var td = TietDienKc.NoiSuyI(t.TietDienDau, t.TietDienCuoi, Math.Max(0, Math.Min(1, s)));
                    td.E = t.TietDienDau.E;
                    var tt = TuKc(td, $"mô hình kết cấu {t.Ma}: nách vát {t.TietDienDau.H:0}→{t.TietDienCuoi.H:0}, h tại giữa đoạn");
                    tt.Ten = "Nách " + td.Ten;
                    return (tt, t.Ma);
                }
                case "CotHoi":
                    return (p.TietDien, p.Ma);
                case "DamSanXuong":
                {
                    var t = kk.Thanh.Where(x => x.Loai == LoaiThanhKhung.DamSan).FirstOrDefault(x =>
                    {
                        var a = kk.TimNut(x.NutDau); var b = kk.TimNut(x.NutCuoi);
                        return Math.Abs(a.Z - zm) < 5 && ym >= Math.Min(a.Y, b.Y) - 1 && ym <= Math.Max(a.Y, b.Y) + 1;
                    });
                    return t == null ? null : (TuKc(t.TietDienDau, $"mô hình kết cấu {t.Ma}: {t.TietDienDau.NguonGoc}"), t.Ma);
                }
            }
            return null;
        }

        /// <summary>Bước cuối: cột vát có tim nghiêng (cánh ngoài đứng, chân hẹp hơn đầu). Dời nút cột ra tim tiết diện thật sau khi đã đặt tải,
        /// để lực dọc lệch tim được tính vào nội lực. Chiều dài thanh đổi dưới 0,1 % nên tải phân bố giữ nguyên.
        /// Nhà nhiều tầng chỉ vát tầng trên cùng: tại chỗ giật cấp hai đoạn cột lệch tim nhau, nối bằng một thanh ngang ngắn, cứng.</summary>
        private void DoiTimCotVat(SoDoKhung kq, KhungNgangKc kk)
        {
            var sd = kq.SoDo; bool co = false, tren = false;
            foreach (var p in kq.PhanTu.Where(p => p.Loai == "Cot"))
            {
                var c = Kc!.Cot.FirstOrDefault(c => c.TietDienChan != null && Math.Abs(c.Cot.X - kk.X) < 1 && Math.Abs(c.Cot.Y / 1000 - p.Y0) < 0.005);
                if (c == null) continue;
                foreach (int n in p.Thanh.SelectMany(t => new[] { sd.Thanh[t].NutDau, sd.Thanh[t].NutCuoi }).Distinct().ToList())
                {
                    bool giatCap = c.ChiVatTangTren && Math.Abs(sd.Nut[n].Z * 1000 - c.ZBatDauVat) < 1;
                    if (!giatCap) { sd.Nut[n].Y = c.YTai(sd.Nut[n].Z * 1000) / 1000; continue; }
                    // Nút cũ giữ tim đoạn cột dưới; đoạn vát đi lên từ nút mới trên tim của nó.
                    int nTren = sd.ThemNut(c.YTai(c.ZBatDauVat) / 1000, sd.Nut[n].Z, ghiChu: $"Giật cấp {p.Ma}");
                    foreach (int t in p.Thanh)
                    {
                        if (sd.Thanh[t].NutDau == n && sd.Nut[sd.Thanh[t].NutCuoi].Z > sd.Nut[n].Z + 1e-6) sd.Thanh[t].NutDau = nTren;
                        else if (sd.Thanh[t].NutCuoi == n && sd.Nut[sd.Thanh[t].NutDau].Z > sd.Nut[n].Z + 1e-6) sd.Thanh[t].NutCuoi = nTren;
                    }
                    int noi = sd.ThemThanh(n, nTren, TuKc(c.TietDien, "bản nối giật cấp cột vát, coi như cứng (tiết diện đoạn cột dưới)"), p.Ma, LoaiNoiGiatCap);
                    sd.Thanh[noi].MaKc = p.Ma + "-GC";
                }
                co = true; tren |= c.ChiVatTangTren;
            }
            if (co) sd.GiaThiet.Add($"Cột biên vát {Kc!.TenCotBien}: chia đoạn theo chiều cao tiết diện, tim chân {(tren ? "đoạn vát" : "cột")} lệch ra ngoài {So(Kc.Cot.Max(c => Math.Abs(c.LechVat)), "0")} mm so với tim đầu cột (cánh ngoài thẳng đứng)." +
                (tren ? " Chỉ tầng trên cùng vát, từ mặt sàn trên cùng; các tầng dưới giữ tiết diện đầu cột. Độ lệch tim tại chỗ giật cấp đưa vào sơ đồ bằng một thanh ngang ngắn, cứng." : ""));
        }

        /// <summary>Loại của thanh ngang ngắn nối hai đoạn cột lệch tim tại chỗ giật cấp.</summary>
        public const string LoaiNoiGiatCap = "NoiGiatCap";

        /// <summary>Độ lệch lớn nhất (mm) giữa nút của khung kết cấu và nút gần nhất của sơ đồ tính.</summary>
        public static double DoLechHinhHoc(SoDoKhung kq)
        {
            if (kq.KhungKc == null) return double.NaN;
            return kq.KhungKc.Nut.Max(n => kq.SoDo.Nut.Min(s => Math.Sqrt(Math.Pow(s.Y * 1000 - n.Y, 2) + Math.Pow(s.Z * 1000 - n.Z, 2))));
        }
    }
}
