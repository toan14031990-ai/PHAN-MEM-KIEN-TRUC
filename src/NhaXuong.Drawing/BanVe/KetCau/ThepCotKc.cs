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
    /// <summary>Tờ "CHI TIẾT THÉP CỘT": mặt đứng từng loại cột BTCT qua các tầng (vùng đai dày, chỗ nối chồng thép dọc trên mặt sàn)
    /// và cách neo thép cột vào dầm ở đỉnh. Mặt cắt ngang cột nằm ở tờ chi tiết thép BTCT.</summary>
    public sealed class ThepCotKc : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT THÉP CỘT";
        public ThepCotKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        private static bool DaiDeu(BoTriThepTietDien t) => Math.Abs(t.BuocDaiDau - t.BuocDaiGiua) < 1;
        public static bool CanLap(MoHinhKetCau kc) => LoaiCotVe(kc).Count > 0;
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] Muc = { 20, 25, 30, 40, 50, 60, 75, 100 }, MucNeo = { 10, 10, 15, 15, 20, 20, 25, 25 };
        protected override int SoMuc => Muc.Length;
        private const double NgamCo = 400;

        private static List<(string Ma, CotKc Cot, int So, BoTriThepTietDien T)> LoaiCotVe(MoHinhKetCau kc) => kc.Cot
            .Where(c => c.TietDien.VatLieu == VatLieuKc.Btct && kc.ThepTietDien.ContainsKey("COT-" + c.Ma)).GroupBy(c => c.Ma).OrderBy(g => g.Key)
            .Select(g => (g.Key, g.OrderByDescending(c => c.ChieuDai).First(), g.Count(), kc.ThepTietDien["COT-" + g.Key])).ToList();

        private static int SoThanh(BoTriThepTietDien t) => 2 * t.SoThanhCanhB + 2 * t.SoThanhCanhH - 4;
        private static double NoiChong(BoTriThepTietDien t) => 30 * t.PhiCot;

        /// <summary>Cao dầm gác vào cột tại đỉnh đoạn: dầm văn phòng, dầm sàn chính hoặc dầm mái.</summary>
        private double CaoDam(CotKc c, bool dinh) => c.Cot.Loai == Core.CauHinh.LoaiCot.VanPhong ? (KC.DamVanPhong.Count > 0 ? KC.DamVanPhong[0].TietDien.H : 0) : dinh ? KC.Keo.H : KC.DamChinhSan.H;

        protected override List<Hinh> TaoHinh(int muc)
        {
            var loai = LoaiCotVe(KC);
            var ds = loai.Select(l => HinhCot(l.Ma, l.Cot, l.So, l.T, Muc[muc])).ToList();
            var neo = loai.Where(l => l.Cot.Cot.Loai != Core.CauHinh.LoaiCot.Hoi).OrderByDescending(l => l.T.PhiCot).FirstOrDefault();
            if (neo.Cot != null) { ds.Add(HinhNeo(neo.Cot, neo.T, MucNeo[muc], true)); ds.Add(HinhNeo(neo.Cot, neo.T, MucNeo[muc], false)); }
            return ds;
        }

        private Hinh HinhCot(string ma, CotKc cot, int so, BoTriThepTietDien t, int tl)
        {
            var doan = KC.DoanCotTheoTang(cot); double a = cot.TietDien.H / 2, z0 = cot.ZChan, z1 = cot.ZDinh, noi = NoiChong(t), vuon = a + 350;
            var h = OHinh($"CỘT {ma} {cot.TietDien.Ten} (SỐ LƯỢNG {so})", tl, -vuon, z0 - NgamCo, vuon, z1, 2, 1, 14);
            h.Ve = hh =>
            {
                double c = t.LopBaoVe, x = a - c - t.PhiDai - t.PhiCot / 2;
                // Cổ móng phía dưới, thép chờ
                double co = a + 60;
                foreach (int s in new[] { -1, 1 }) Duong("KC-MONG", s * co, z0 - NgamCo, s * co, z0);
                Duong("KC-MONG", -co, z0, -a, z0); Duong("KC-MONG", a, z0, co, z0); NetCat(-co, co, z0 - NgamCo);
                foreach (var (d, i) in doan.Select((d, i) => (d, i)))
                {
                    bool dinh = i == doan.Count - 1; double hd = CaoDam(cot, dinh), day = d.Z1 - hd;
                    foreach (int s in new[] { -1, 1 })
                    {
                        Duong("KC-BETONG", s * a, d.Z0, s * a, hd > 0 ? day : d.Z1);
                        if (hd <= 0) continue;
                        Duong("KC-BETONG", s * a, day, s * vuon, day); Duong("KC-BETONG", s * a, d.Z1, s * vuon, d.Z1); NetCatDung(day, d.Z1, s * vuon);
                    }
                    if (dinh) Duong("KC-BETONG", -a, d.Z1, a, d.Z1);
                    // Thép dọc: hai mặt và một thanh giữa; thanh tầng dưới chờ lên qua mặt sàn, thanh tầng trên bẻ cổ chai nằm trong
                    double tren = dinh ? d.Z1 - c : d.Z1 + noi, lech = Math.Max(1.5 * t.PhiCot, 0.5 * tl);
                    foreach (double u in t.SoThanhCanhH > 2 ? new[] { -x, 0, x } : new[] { -x, x })
                    {
                        double vao = u > 0 ? -lech : lech;
                        Da("KC-THEP", dinh ? new[] { (u, d.Z0), (u, tren) } : new[] { (u, d.Z0), (u, d.Z1 - Math.Min(hd, 300)), (u + vao, d.Z1), (u + vao, tren) }, false);
                        if (i == 0) Da("KC-THEP", new[] { (u + vao, z0 - NgamCo + 60), (u + vao, z0 + noi) }, false);
                    }
                    double dau = Math.Min(MoHinhKetCau.DaiDayDauCot, d.Dai / 2);
                    for (double z = d.Z0 + 50; z < d.Z1 - 25; z += z < d.Z0 + dau || z > d.Z1 - dau - t.BuocDaiGiua / 2 ? t.BuocDaiDau : t.BuocDaiGiua) Duong("KC-THEP-DAI", -a + c, z, a - c, z);
                    GhiChu($"{SoThanh(t)}Φ{t.PhiCot:0}, nối chồng {noi:0} trên mặt {(i == 0 ? "cổ móng" : "sàn")}", x, d.Z0 + noi * 0.6);
                    GhiChu(DaiDeu(t) ? $"Đai Φ{t.PhiDai:0}a{t.BuocDaiGiua:0} suốt chiều cao" : $"Đai Φ{t.PhiDai:0}a{t.BuocDaiGiua:0} đoạn giữa, a{t.BuocDaiDau:0} hai đầu", a - c, d.Z0 + d.Dai * 0.5);
                    if (!dinh && hd > 0) GhiChu($"Dầm sàn cao {hd:0}, đai cột đặt liên tục qua nút", vuon - 60, day + hd * 0.4);
                    if (dinh && hd > 0) GhiChu(cot.Cot.Loai == Core.CauHinh.LoaiCot.VanPhong ? $"Dầm mái văn phòng cao {hd:0}" : $"Dầm mái cao {hd:0}", vuon - 60, day + hd * 0.4);
                }
                GhiChuPhai();
                var moc = new List<double>(); var chu = new List<string>();
                foreach (var d in doan)
                {
                    double dau = Math.Min(MoHinhKetCau.DaiDayDauCot, d.Dai / 2);
                    void Doan(double z, double dai, double buoc) { if (dai < 1) return; moc.Add(z); chu.Add($"{dai:0} (Φ{t.PhiDai:0}a{buoc:0})"); }
                    Doan(d.Z0, dau, t.BuocDaiDau); Doan(d.Z0 + dau, d.Dai - 2 * dau, t.BuocDaiGiua); Doan(d.Z1 - dau, dau, t.BuocDaiDau);
                }
                moc.Add(z1);
                KichThuoc(false, moc, hh.U0 - 6 * tl, (i, p, q) => i < chu.Count ? chu[i] : null);
                KtTrai(doan.Select(d => d.Z0).Append(z1), 1); KtDuoi(new[] { -a, a });
                foreach (var (d, i) in doan.Select((d, i) => (d, i))) MocCaoDo(-co, d.Z0, CaoDo(d.Z0), hh.U0 - 17 * tl);
                MocCaoDo(-a, z1, CaoDo(z1), hh.U0 - 17 * tl);
            };
            return h;
        }

        /// <summary>Neo thép dọc ở đỉnh cột: đi hết chiều cao dầm rồi bẻ ngang vào dầm hoặc sàn cho đủ chiều dài neo.</summary>
        private Hinh HinhNeo(CotKc cot, BoTriThepTietDien t, int tl, bool bien)
        {
            double a = cot.TietDien.H / 2, hd = Math.Max(CaoDam(cot, true), 200), c = t.LopBaoVe, neo = NoiChong(t), be = Math.Max(12 * t.PhiCot, Math.Ceiling((neo - (hd - c)) / 10) * 10);
            double phai = a + Math.Max(be, 300) + 150, trai = bien ? a : phai;
            var h = OHinh(bien ? "NEO THÉP Ở ĐỈNH CỘT BIÊN" : "NEO THÉP Ở ĐỈNH CỘT GIỮA", tl, -trai, -hd - 350, phai, 0, 1, 1);
            h.Ve = hh =>
            {
                var bt = new List<(double, double)> { (-a, -hd - 350), (a, -hd - 350), (a, -hd), (phai, -hd), (phai, 0) };
                bt.AddRange(bien ? new[] { (-a, 0.0) } : new[] { (-phai, 0.0), (-phai, -hd), (-a, -hd) });
                BeTongCat(bt); Da("KC-BETONG", bt);
                NetCat(-a, a, -hd - 350); NetCatDung(-hd, 0, phai); if (!bien) NetCatDung(-hd, 0, -phai);
                double x = a - c - t.PhiDai - t.PhiCot / 2, v = -c - t.PhiDai - t.PhiCot / 2;
                foreach (int s in new[] { -1, 1 })
                {
                    int huong = bien ? 1 : s; double dv = bien && s > 0 ? -1.6 * t.PhiCot : 0;
                    Da("KC-THEP", new[] { (s * x, -hd - 330), (s * x, v + dv), (s * x + huong * be, v + dv) }, false);
                }
                for (double z = -hd - 300; z < -c - 40; z += t.BuocDaiDau) Duong("KC-THEP-DAI", -a + c, z, a - c, z);
                GhiChu($"Thép dọc Φ{t.PhiCot:0} bẻ ngang {be:0}, neo từ đáy dầm ≥ {neo:0} (30Φ)", x + be * 0.7, v);
                GhiChu($"Đai Φ{t.PhiDai:0}a{t.BuocDaiDau:0} qua nút", a - c, -hd * 0.6);
                GhiChuPhai();
                KtDuoi(new[] { -a, a }); KtTrai(new[] { -hd, 0 });
                KichThuoc(true, new List<double> { x, x + be }, hh.V1 + 4 * tl);
            };
            h.LeTren = 12;
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var q = _m.QuyTacKetCau.CotThep; double W = _c.KhungTen.Rong;
            var hang = new List<string[]> { new[] { "CỘT", "SL", "TIẾT DIỆN", "THÉP DỌC", "NỐI CHỒNG", "ĐAI ĐẦU / GIỮA" } };
            hang.AddRange(LoaiCotVe(KC).Select(l => new[] { l.Ma, l.So.ToString(), l.Cot.TietDien.Ten, $"{SoThanh(l.T)}Φ{l.T.PhiCot:0}", So(NoiChong(l.T), "0"), $"Φ{l.T.PhiDai:0}a{l.T.BuocDaiDau:0} / a{l.T.BuocDaiGiua:0}" }));
            return new List<BangChuanBi>
            {
                Bang("THÉP CỘT", new[] { 18, 14, 30, 30, 30, W - 122 }, new[] { true, true, true, true, true, true }, hang),
                BangGhiChu(new[]
                {
                    $"Bê tông {_m.QuyTacKetCau.Thep.CapBeTong}; thép dọc {q.MacThepChu}, thép đai {q.MacThepDai}; lớp bảo vệ {q.LopBaoVeCot:0}.",
                    LoaiCotVe(KC).All(x => DaiDeu(x.T)) ? "" : $"Đai a dày trong {MoHinhKetCau.DaiDayDauCot:0} ở mỗi đầu đoạn cột, trùm hết chỗ nối chồng; đai đầu tiên cách mặt sàn 50; đầu đai móc 135°, đặt so le góc.",
                    LoaiCotVe(KC).Any(x => DaiDeu(x.T)) ? "Cột ghi đai suốt chiều cao: kết quả tính không cho đai dày hai đầu; kỹ sư kiểm tra bước đai trong chỗ nối chồng." : "",
                    "Thép dọc nối chồng 30Φ trên mặt sàn, không nối quá 50% số thanh tại một mặt cắt.",
                    "Mặt cắt ngang cột xem tờ chi tiết thép BTCT; thép chờ trong cổ móng xem tờ chi tiết cổ móng.",
                    KC.ThepDaTinh.Any(k => k.StartsWith("COT-")) ? "Cốt thép cột theo kết quả tính toán, xem thuyết minh." : "Cốt thép cột là SƠ BỘ theo hàm lượng; chạy thiết kế (nhaxuong hosokc) để thay bằng cốt thép tính toán.",
                }.Where(x => x != "")),
            };
        }
    }
}
