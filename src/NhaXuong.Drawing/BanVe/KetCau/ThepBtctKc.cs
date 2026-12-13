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
    /// <summary>Tờ "CHI TIẾT THÉP BTCT": mặt cắt cột BTCT, dầm mái BTCT, dầm văn phòng (mặt cắt + mặt đứng một nhịp với vùng đai dày),
    /// mặt bằng kết cấu sàn văn phòng (dầm, cột, sàn). Chỉ lập khi công trình có cấu kiện BTCT ngoài móng.</summary>
    public sealed class ThepBtctKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT THÉP BTCT – KẾT CẤU VĂN PHÒNG";
        public ThepBtctKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] Muc = { 10, 15, 20, 25, 30, 40, 50 };
        protected override int SoMuc => Muc.Length;

        public static bool CanLap(MoHinhKetCau kc) => kc.ThepTietDien.Keys.Any(k => k.StartsWith("COT-") || k == "KEO" || k == "DVP");

        protected override List<Hinh> TaoHinh(int muc)
        {
            int tl = Muc[muc];
            var ds = new List<Hinh>();
            foreach (var g in KC.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct).GroupBy(c => c.Ma).OrderBy(g => g.Key))
                if (KC.ThepTietDien.TryGetValue("COT-" + g.Key, out var t)) ds.Add(MatCatCot(g.Key, g.First().TietDien, t, tl));
            if (KC.ThepTietDien.TryGetValue("KEO", out var tk)) ds.Add(MatCatDam($"MẶT CẮT DẦM MÁI {KC.Keo.Ten}", KC.Keo, tk, tl, false));
            if (KC.ThepTietDien.TryGetValue("DVP", out var tv) && KC.DamVanPhong.Count > 0)
            {
                ds.Add(MatCatDam($"MẶT CẮT DẦM VĂN PHÒNG {KC.DamVanPhong[0].TietDien.Ten}", KC.DamVanPhong[0].TietDien, tv, tl, true));
                ds.Add(MatDungDam(tv, tl * 2));
                if (KC.PhamViVanPhong != null) ds.Add(MatBangSan(Math.Max(100, tl * 4)));
            }
            return ds;
        }

        private Hinh MatCatCot(string ma, TietDienKc td, BoTriThepTietDien t, int tl)
        {
            double b = td.B, hh0 = td.H;
            var h = new Hinh { Ten = $"MẶT CẮT CỘT {ma} {td.Ten}", TyLe = tl, U0 = -b / 2 - 150, U1 = b / 2 + 150, V0 = -hh0 / 2 - 200, V1 = hh0 / 2 + 80, LeTrai = 6, LePhai = 28, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-BETONG", -b / 2, -hh0 / 2, b / 2, hh0 / 2);
                double c = t.LopBaoVe, d = t.PhiDai;
                ChuNhat("KC-THEP-DAI", -b / 2 + c, -hh0 / 2 + c, b / 2 - c, hh0 / 2 - c);
                double r = t.PhiCot / 2, x0 = -b / 2 + c + d + r, x1 = b / 2 - c - d - r, y0 = -hh0 / 2 + c + d + r, y1 = hh0 / 2 - c - d - r;
                for (int i = 0; i < t.SoThanhCanhB; i++) { double x = x0 + (x1 - x0) * i / Math.Max(1, t.SoThanhCanhB - 1); Cham("KC-THEP", x, y0, r); Cham("KC-THEP", x, y1, r); }
                for (int i = 1; i < t.SoThanhCanhH - 1; i++) { double y = y0 + (y1 - y0) * i / (t.SoThanhCanhH - 1); Cham("KC-THEP", x0, y, r); Cham("KC-THEP", x1, y, r); }
                if (t.SoThanhCanhH > 3) Duong("KC-THEP-DAI", x0, (y0 + y1) / 2, x1, (y0 + y1) / 2);
                int n = 2 * t.SoThanhCanhB + 2 * t.SoThanhCanhH - 4;
                GhiChu($"{n}Φ{t.PhiCot:0} (μ = {t.HamLuong * 100:0.0}%)", x1, y1);
                GhiChu("Đai " + NhanDai(t), b / 2 - c, 0);
                VeGhiChu(b / 2 + 120, -hh0 / 2, hh0 / 2, 26);
                KichThuoc(true, new List<double> { -b / 2, b / 2 }, -hh0 / 2 - 120);
                KichThuoc(false, new List<double> { -hh0 / 2, hh0 / 2 }, -b / 2 - 80);
            };
            return h;
        }

        private Hinh MatCatDam(string ten, TietDienKc td, BoTriThepTietDien t, int tl, bool coSan)
        {
            double b = td.B, hd = td.H, san = coSan ? KC.SanDay : 0;
            double rongSan = coSan ? b / 2 + 350 : b / 2;
            var h = new Hinh { Ten = ten, TyLe = tl, U0 = -rongSan - 100, U1 = rongSan + 100, V0 = -hd - 200, V1 = 100, LeTrai = 6, LePhai = 28, LeDuoi = 6, LeTren = 4 };
            h.Ve = hh =>
            {
                if (coSan) Da("KC-BETONG", new[] { (-rongSan, -san), (-b / 2, -san), (-b / 2, -hd), (b / 2, -hd), (b / 2, -san), (rongSan, -san), (rongSan, 0.0), (-rongSan, 0.0) });
                else ChuNhat("KC-BETONG", -b / 2, -hd, b / 2, 0);
                if (coSan) { Duong("KC-CHITIET", -rongSan, -san - 30, -rongSan, 30); Duong("KC-CHITIET", rongSan, -san - 30, rongSan, 30); }
                double c = t.LopBaoVe, d = t.PhiDai;
                ChuNhat("KC-THEP-DAI", -b / 2 + c, -hd + c, b / 2 - c, -c);
                void Hang(int n, double phi, double v)
                {
                    double r = phi / 2, x0 = -b / 2 + c + d + r, x1 = b / 2 - c - d - r;
                    for (int i = 0; i < n; i++) Cham("KC-THEP", n == 1 ? 0 : x0 + (x1 - x0) * i / (n - 1), v, r);
                }
                Hang(t.SoThanhTren, t.PhiTren, -c - d - t.PhiTren / 2);
                Hang(t.SoThanhDuoi, t.PhiDuoi, -hd + c + d + t.PhiDuoi / 2);
                GhiChu($"{t.SoThanhTren}Φ{t.PhiTren:0}", b / 2 - c - d, -c - d);
                GhiChu($"{t.SoThanhDuoi}Φ{t.PhiDuoi:0}", b / 2 - c - d, -hd + c + d);
                GhiChu("Đai " + NhanDai(t), b / 2 - c, -hd / 2);
                if (coSan) GhiChu($"Sàn dày {san:0}", rongSan - 50, -san / 2);
                VeGhiChu(rongSan + 80, -hd, 0, 26);
                KichThuoc(true, new List<double> { -b / 2, b / 2 }, -hd - 120);
                KichThuoc(false, coSan ? new List<double> { -hd, -san, 0 } : new List<double> { -hd, 0 }, -rongSan - 60);
            };
            return h;
        }

        private Hinh MatDungDam(BoTriThepTietDien t, int tl)
        {
            var dam = KC.DamVanPhong.OrderByDescending(d => d.ChieuDai).First();
            var td = dam.TietDien;
            double L = dam.ChieuDai, hd = td.H, bc = KC.CotVanPhong.B > 0 ? KC.CotVanPhong.H : 300;
            var h = new Hinh { Ten = $"MẶT ĐỨNG DẦM VĂN PHÒNG {dam.Ma} (NHỊP {L:0})", TyLe = tl, U0 = -bc / 2 - 300, U1 = L + bc / 2 + 300, V0 = -hd - 450, V1 = 200, LeTrai = 6, LePhai = 6, LeDuoi = 8, LeTren = 4 };
            h.Ve = hh =>
            {
                ChuNhat("KC-BETONG", bc / 2, -hd, L - bc / 2, 0);
                foreach (var u in new[] { 0.0, L })
                {
                    Da("KC-BETONG", new[] { (u - bc / 2, -hd - 350), (u - bc / 2, 150.0) }, false);
                    Da("KC-BETONG", new[] { (u + bc / 2, -hd - 350), (u + bc / 2, 150.0) }, false);
                    Duong("KT-TRUC", u, -hd - 420, u, 190);
                }
                double c = t.LopBaoVe;
                Da("KC-THEP", new[] { (-bc / 2 + c, -c - 300), (-bc / 2 + c, -c), (L + bc / 2 - c, -c), (L + bc / 2 - c, -c - 300) }, false);
                Da("KC-THEP", new[] { (-bc / 2 + c, -hd + c + 300), (-bc / 2 + c, -hd + c), (L + bc / 2 - c, -hd + c), (L + bc / 2 - c, -hd + c + 300) }, false);
                double vung = Math.Max(2 * hd, L / 4);
                for (double u = bc / 2 + 50; u < L - bc / 2; )
                {
                    Duong("KC-THEP-DAI", u, -hd + c, u, -c);
                    bool dau = u < bc / 2 + vung || u > L - bc / 2 - vung;
                    u += dau ? t.BuocDaiDau : t.BuocDaiGiua;
                }
                KichThuoc(true, new List<double> { bc / 2, bc / 2 + vung, L - bc / 2 - vung, L - bc / 2 }, -hd - 250,
                    (i, a, b) => i == 1 ? $"đai a{t.BuocDaiGiua:0}" : $"đai a{t.BuocDaiDau:0}");
                KichThuoc(true, new List<double> { 0, L }, -hd - 250 - 7 * hh.TyLe);
                Chu($"{t.SoThanhTren}Φ{t.PhiTren:0} thớ trên, neo vào cột ≥ 30Φ", L / 2, -c + 1.2 * hh.TyLe, 1.8, CanLe.GiuaDuoi);
                Chu($"{t.SoThanhDuoi}Φ{t.PhiDuoi:0} thớ dưới", L / 2, -hd + c - 1.2 * hh.TyLe, 1.8, CanLe.GiuaTren);
            };
            return h;
        }

        private Hinh MatBangSan(int tl)
        {
            var (x0, y0, x1, y1) = KC.PhamViVanPhong!.Value;
            double ax = Math.Min(x0, x1), bx = Math.Max(x0, x1), ay = Math.Min(y0, y1), by = Math.Max(y0, y1);
            var cot = KC.Cot.Where(c => c.Cot.X >= ax - 1 && c.Cot.X <= bx + 1 && c.Cot.Y >= ay - 1 && c.Cot.Y <= by + 1).ToList();
            var h = new Hinh { Ten = $"MẶT BẰNG KẾT CẤU SÀN VĂN PHÒNG (SÀN {string.Join(", ", KC.SanVanPhong.Select(s => CaoDo(s.Z)))})", TyLe = tl, U0 = ax - 1500, U1 = bx + 1500, V0 = ay - 1800, V1 = by + 1500, LeTrai = 6, LePhai = 6, LeDuoi = 8, LeTren = 4 };
            h.Ve = hh =>
            {
                int tang = KC.SanVanPhong.Count > 0 ? KC.SanVanPhong[0].Tang : 1;
                var dams = KC.DamVanPhong.Where(d => d.Tang == tang).ToList();
                foreach (var d in dams)
                {
                    double b = d.TietDien.B / 2;
                    if (Math.Abs(d.Y1 - d.Y0) < 1) { Duong("KC-MONG-KHUAT", d.X0, d.Y0 - b, d.X1, d.Y0 - b); Duong("KC-MONG-KHUAT", d.X0, d.Y0 + b, d.X1, d.Y0 + b); }
                    else { Duong("KC-MONG-KHUAT", d.X0 - b, d.Y0, d.X0 - b, d.Y1); Duong("KC-MONG-KHUAT", d.X0 + b, d.Y0, d.X0 + b, d.Y1); }
                }
                foreach (var c in cot)
                {
                    bool hoi = c.Cot.Loai == Core.CauHinh.LoaiCot.Hoi;
                    double cx = hoi ? c.TietDien.H : c.TietDien.B, cy = hoi ? c.TietDien.B : c.TietDien.H;
                    ToChuNhat("KC-COT", c.Cot.X - cx / 2, c.Cot.Y - cy / 2, c.Cot.X + cx / 2, c.Cot.Y + cy / 2, MauToMau.Dac);
                }
                Da("KC-BETONG", new[] { (ax, ay), (bx, ay), (bx, by), (ax, by) });
                // Ô sàn: đường chéo ký hiệu + chữ
                var gx = dams.Where(d => Math.Abs(d.X1 - d.X0) < 1).Select(d => d.X0).Distinct().OrderBy(x => x).ToList();
                var gy = dams.Where(d => Math.Abs(d.Y1 - d.Y0) < 1).Select(d => d.Y0).Distinct().OrderBy(y => y).ToList();
                for (int i = 0; i + 1 < gx.Count; i++)
                    for (int j = 0; j + 1 < gy.Count; j++)
                        Chu($"S{tang} h={KC.SanDay:0}", (gx[i] + gx[i + 1]) / 2, (gy[j] + gy[j + 1]) / 2, 1.8, CanLe.Giua, batBuoc: false);
                foreach (var d in dams.Where(d => d.ChieuDai > 2500))
                {
                    bool ngang = Math.Abs(d.Y1 - d.Y0) < 1;
                    Chu(d.Ma, (d.X0 + d.X1) / 2, (d.Y0 + d.Y1) / 2 + (ngang ? d.TietDien.B / 2 + 0.6 * hh.TyLe : 0), 1.8, ngang ? CanLe.GiuaDuoi : CanLe.Giua, ngang ? 0 : 90, batBuoc: false);
                }
                var trX = Luoi.TrucNgang.Where(t => t.ToaDo >= ax - 1 && t.ToaDo <= bx + 1).ToList();
                var trY = Luoi.TrucDoc.Where(t => t.ToaDo >= ay - 1 && t.ToaDo <= by + 1).ToList();
                foreach (var t in trX) DauTruc(t.ToaDo, ay - 1300, t.Ten, by + 300);
                foreach (var t in trY) DauTruc(bx + 1000, t.ToaDo, t.Ten, ax - 300, true);
                KichThuoc(true, gx.Count > 1 ? gx : new List<double> { ax, bx }, ay - 600);
                KichThuoc(false, gy.Count > 1 ? gy : new List<double> { ay, by }, ax - 600);
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var q = _m.QuyTacKetCau.CotThep;
            var ds = new List<BangChuanBi>();
            bool daTinh = KC.ThepDaTinh.Count > 0;
            var hang = new List<string[]> { daTinh ? new[] { "CẤU KIỆN", "TIẾT DIỆN", "THÉP DỌC", "ĐAI", "μ (%) / η" } : new[] { "CẤU KIỆN", "TIẾT DIỆN", "THÉP DỌC", "ĐAI", "μ (%)" } };
            foreach (var kv in KC.ThepTietDien.Where(k => k.Key.StartsWith("COT-") || k.Key == "KEO" || k.Key == "DVP"))
            {
                var t = kv.Value;
                string ten = kv.Key.StartsWith("COT-") ? "Cột " + kv.Key.Substring(4) : kv.Key == "KEO" ? "Dầm mái" : "Dầm văn phòng";
                string td = kv.Key.StartsWith("COT-") ? KC.Cot.First(c => c.Ma == kv.Key.Substring(4)).TietDien.Ten : kv.Key == "KEO" ? KC.Keo.Ten : KC.TenTietDienVanPhong;
                string doc = kv.Key.StartsWith("COT-") ? $"{2 * t.SoThanhCanhB + 2 * t.SoThanhCanhH - 4}Φ{t.PhiCot:0}" : $"trên {t.SoThanhTren}Φ{t.PhiTren:0}, dưới {t.SoThanhDuoi}Φ{t.PhiDuoi:0}";
                string dai = NhanDai(t);
                if (t.SoNhanhDai > 2) dai += $" ({t.SoNhanhDai} nhánh)";
                string mu = (t.HamLuong * 100).ToString("0.0") + (t.DaTinh && t.HeSoSuDung > 0 ? " / " + t.HeSoSuDung.ToString("0.00") : t.DaTinh ? "" : " (sơ bộ)");
                hang.Add(new[] { ten, td, doc, dai, daTinh ? mu : (t.HamLuong * 100).ToString("0.0") });
            }
            ds.Add(Bang(daTinh ? "CỐT THÉP CẤU KIỆN BTCT (ĐÃ TÍNH)" : "CỐT THÉP SƠ BỘ CẤU KIỆN BTCT", new double[] { 34, 26, 52, 34, 20 }, new[] { false, true, true, true, true }, hang));
            ds.Add(BangGhiChu(new[]
            {
                $"Bê tông {_m.QuyTacKetCau.Thep.CapBeTong}; thép dọc {q.MacThepChu}, thép đai {q.MacThepDai}; lớp bảo vệ cột {q.LopBaoVeCot:0}, dầm {q.LopBaoVeCot:0}.",
                daTinh
                    ? "Tiết diện và cốt thép theo kết quả tính toán TCVN 5574:2018 (nén lệch tâm, uốn, cắt, nứt, võng) – xem thuyết minh tính toán; η: hệ số sử dụng lớn nhất. Cấu kiện ghi (sơ bộ) chưa được tính."
                    : $"Cốt thép SƠ BỘ theo hàm lượng kinh nghiệm (cột {q.HamLuongCot * 100:0.#}%, dầm dưới {q.HamLuongDamDuoi * 100:0.#}% / trên {q.HamLuongDamTren * 100:0.#}%); chạy thiết kế (nhaxuong hosokc) để thay bằng cốt thép tính toán.",
                "Đai dày (a nhỏ) trong đoạn max(2h, L/4) đầu dầm và 1/6 chiều cao cột hai đầu; nối chồng thép dọc ≥ 30Φ, không nối quá 50% thanh tại một mặt cắt.",
                KC.SanVanPhong.Count == 0 ? "Không có sàn văn phòng."
                    : KC.SanThep.DaTinh ? $"Sàn văn phòng dày {KC.SanDay:0} (đã tính): lớp dưới Φ{KC.SanThep.PhiDuoi:0}a{KC.SanThep.BuocDuoi:0} hai phương, thép gối lớp trên Φ{KC.SanThep.PhiTren:0}a{KC.SanThep.BuocTren:0} (ô bất lợi; từng ô xem thuyết minh); dầm sàn liên kết cứng với cột văn phòng."
                    : $"Sàn văn phòng dày {KC.SanDay:0}, lưới Φ{q.SanPhi:0}a{q.SanBuoc:0} hai lớp; dầm sàn liên kết cứng với cột văn phòng.",
            }));
            return ds;
        }

        private static string NhanDai(BoTriThepTietDien t) =>
            t.BuocDaiGiua > t.BuocDaiDau + 1 ? $"Φ{t.PhiDai:0}a{t.BuocDaiDau:0}/{t.BuocDaiGiua:0}" : $"Φ{t.PhiDai:0}a{t.BuocDaiDau:0}";
    }

    /// <summary>Tờ "BẢNG THỐNG KÊ THÉP HÌNH – CỐT THÉP" (sơ bộ): thép hình theo cấu kiện, cốt thép theo cấu kiện BTCT và móng, tổng hợp theo đường kính.</summary>
    public sealed class ThongKeKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "BẢNG THỐNG KÊ THÉP HÌNH – CỐT THÉP";
        public ThongKeKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        protected override string TieuDeTo => TenBanVe;
        protected override int SoMuc => 2;
        private const int DongToiDa = 34;

        protected override List<Hinh> TaoHinh(int muc)
        {
            int dong = muc == 0 ? DongToiDa : 60;
            var ds = new List<Hinh>();
            // Thép hình
            var th = new List<string[]>();
            foreach (var d in KC.ThongKeThepHinh) th.Add(new[] { d.Nhom, d.CauKien, d.TietDien, d.SoLuong.ToString(), So(d.DaiMotCk, "0"), So(d.KgM, "0.0"), So(d.TongKg, "0") });
            th.Add(new[] { "", "TỔNG", "", "", "", "", So(KC.ThongKeThepHinh.Sum(d => d.TongKg), "0") });
            foreach (var b in Chia(KC.TietDienDaTinh ? "THỐNG KÊ THÉP HÌNH" : "THỐNG KÊ THÉP HÌNH (SƠ BỘ)", new[] { "NHÓM", "CẤU KIỆN", "TIẾT DIỆN", "SL", "L 1 CK (mm)", "kg/m", "TỔNG (kg)" }, new double[] { 18, 52, 44, 12, 22, 16, 22 }, th, dong)) ds.Add(HinhBang(b));
            // Bu lông toàn công trình (bóc khối lượng) — cùng quy tắc với bảng bu lông từng tờ
            var tk = new HinhHocKhungKc(_m).ThongKeBuLong();
            if (tk.Count > 0)
            {
                var bl = new List<string[]> { new[] { "HẠNG MỤC LIÊN KẾT", "BU LÔNG", "SL (bộ)", "CẤP BỀN", "DIỄN GIẢI" } };
                foreach (var d in tk) bl.Add(new[] { d.HangMuc, d.BuLong, d.SoLuong.ToString(), d.CapBen, d.DienGiai });
                foreach (var g in tk.GroupBy(d => (d.BuLong, d.CapBen)).OrderBy(g => g.Key.BuLong))
                    bl.Add(new[] { "TỔNG THEO LOẠI", g.Key.BuLong, g.Sum(d => d.SoLuong).ToString(), g.Key.CapBen, "bộ = bu lông + đai ốc + 2 long đen" });
                ds.Add(HinhBang(Bang("THỐNG KÊ BU LÔNG TOÀN CÔNG TRÌNH", new double[] { 50, 30, 16, 34, 64 }, new[] { false, true, true, true, false }, bl, hHang: 5.5)));
            }
            // Cốt thép
            var ct = new List<string[]>();
            foreach (var t in KC.ThongKeCotThep) ct.Add(new[] { t.CauKien, t.SoHieu, $"Φ{t.Phi:0}", So(t.DaiMotThanh, "0"), t.SoThanhMotCk.ToString(), t.SoCauKien.ToString(), So(t.TongKg, "0"), t.HinhDang });
            ct.Add(new[] { "TỔNG", "", "", "", "", "", So(KC.ThongKeCotThep.Sum(t => t.TongKg), "0"), "" });
            foreach (var b in Chia(KC.ThepDaTinh.Count > 0 || KC.MongDaTinh ? "THỐNG KÊ CỐT THÉP" : "THỐNG KÊ CỐT THÉP (SƠ BỘ)", new[] { "CẤU KIỆN", "SH", "Φ", "L 1 THANH", "SL/CK", "SL CK", "kg", "HÌNH DẠNG" }, new double[] { 56, 10, 12, 20, 14, 14, 18, 52 }, ct, dong)) ds.Add(HinhBang(b));
            // Tổng hợp theo đường kính
            var tp = new List<string[]>();
            foreach (var g in KC.ThongKeCotThep.GroupBy(t => t.Phi).OrderBy(g => g.Key))
                tp.Add(new[] { $"Φ{g.Key:0}", g.Key < 10 ? _m.QuyTacKetCau.CotThep.MacThepDai : _m.QuyTacKetCau.CotThep.MacThepChu, So(g.Sum(t => t.TongKg), "0") });
            tp.Add(new[] { "TỔNG", "", So(KC.ThongKeCotThep.Sum(t => t.TongKg), "0") });
            foreach (var b in Chia("TỔNG HỢP CỐT THÉP THEO ĐƯỜNG KÍNH", new[] { "Φ", "MÁC THÉP", "kg" }, new double[] { 16, 40, 24 }, tp, dong)) ds.Add(HinhBang(b));
            return ds;
        }

        private IEnumerable<BangChuanBi> Chia(string tieuDe, string[] dau, double[] rong, List<string[]> hang, int dong)
        {
            int n = (int)Math.Ceiling(hang.Count / (double)dong);
            for (int i = 0; i < Math.Max(1, n); i++)
            {
                var phan = new List<string[]> { dau };
                phan.AddRange(hang.Skip(i * dong).Take(dong));
                yield return Bang(n > 1 ? $"{tieuDe} ({i + 1}/{n})" : tieuDe, rong, rong.Select((_, k) => k != 1 || dau.Length < 4 ? true : false).ToArray(), phan, hHang: 5.5);
            }
        }

        protected override List<BangChuanBi> ChuanBiBang() => new()
        {
            BangGhiChu(new[]
            {
                KC.TietDienDaTinh
                    ? "Khối lượng theo tiết diện và cốt thép ĐÃ TÍNH (cấu kiện chưa tính – thép cổ móng, giằng móng, bản mã – theo cấu tạo); chưa kể bản mã, hao hụt; bu lông xem bảng thống kê bu lông. Thiết kế sơ bộ: kỹ sư kiểm tra trước khi dùng đặt hàng."
                    : "Khối lượng SƠ BỘ theo tiết diện và cốt thép sơ bộ (chưa kể bản mã, hao hụt; bu lông xem bảng thống kê bu lông); dùng cho khái toán, không dùng đặt hàng.",
                "Thép hình: chiều dài theo hình học mô hình kết cấu (tim cấu kiện); kèo gồm đoạn nách vát tính theo tiết diện trung bình.",
                "Cốt thép: chiều dài thanh gồm đoạn neo / móc; đai tính theo bước đầu và giữa cấu kiện.",
                "Thống kê lập lại tự động từ mô hình mỗi lần xuất, nên luôn khớp tiết diện trên các tờ khác.",
            }),
        };
    }
}
