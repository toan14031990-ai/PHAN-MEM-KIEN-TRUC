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
    /// <summary>Tờ "CHI TIẾT LANH TÔ": cấu tạo lanh tô trên cửa, mặt cắt từng kiểu, bảng cửa dùng kiểu nào.</summary>
    public sealed class LanhToTo : ToNhieuHinhKc
    {
        public const string TenBanVe = "CHI TIẾT LANH TÔ CỬA TƯỜNG XÂY";
        public LanhToTo(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        public static bool CanLap(MoHinhKetCau kc) => kc.LanhTo.Count > 0;
        protected override string TieuDeTo => TenBanVe;
        private static readonly int[] Muc = { 5, 10, 10, 15, 20 }, MucDoc = { 15, 20, 25, 30, 40 };
        protected override int SoMuc => Muc.Length;
        protected override bool OCanDoi => true;
        private const int SoKieuVe = 8;

        protected override List<Hinh> TaoHinh(int muc) => KC.LanhTo.Take(SoKieuVe).Select(l => MatCat(l, Muc[muc])).Prepend(CauTao(MucDoc[muc])).ToList();

        private Hinh CauTao(int tl)
        {
            var l = KC.LanhTo.OrderByDescending(x => x.Cua.Count).First(); double L = l.RongMax, g = LanhToKc.Goi, h0 = l.Cao, tren = 350, duoi = -500;
            var h = OHinh($"CẤU TẠO LANH TÔ {l.Ma}", tl, -g - 250, duoi, L + g + 250, h0 + tren, 1, 1);
            h.Ve = hh =>
            {
                double a = hh.U0, b = hh.U1;
                To("KC-HATCH", new[] { (a, duoi), (0.0, duoi), (0, 0), (-g, 0), (-g, h0), (L + g, h0), (L + g, 0), (L, 0), (L, duoi), (b, duoi), (b, hh.V1), (a, hh.V1) }, MauToMau.GachCheo, 2.2);
                foreach (var (u0, u1) in new[] { (a, 0.0), (L, b) }) NetCat(u0, u1, duoi); NetCat(a, b, hh.V1);
                foreach (double u in new[] { 0, L }) Duong("KC-BETONG", u, duoi, u, 0);
                ChuNhat("KC-BETONG", -g, 0, L + g, h0); double c = LanhToKc.BaoVe;
                foreach (double v in new[] { c + 6, h0 - c - 6 }) Duong("KC-THEP", -g + c, v, L + g - c, v);
                for (double u = -g + 50; u <= L + g - 40; u += l.Dai.Buoc) Duong("KC-THEP-DAI", u, c, u, h0 - c);
                GhiChu("Tường xây", b - 60, h0 + tren * 0.5); GhiChu($"Lanh tô {l.DayTuong:0}x{h0:0}, gối lên tường mỗi bên {g:0}", L + g * 0.5, h0 * 0.5); GhiChu("Mép cửa", L, duoi * 0.6);
                GhiChuPhai(); KtDuoi(new[] { -g, 0, L, L + g }); KtTrai(new[] { 0, h0 });
            };
            return h;
        }

        private Hinh MatCat(LanhToKc l, int tl)
        {
            double b = l.DayTuong / 2, h0 = l.Cao;
            var h = OHinh($"{l.Ma} (SỐ LƯỢNG {l.Cua.Count})", tl, -b, 0, b, h0);
            h.Ve = hh =>
            {
                var bt = new[] { (-b, 0.0), (b, 0), (b, h0), (-b, h0) }; BeTongCat(bt); Da("KC-BETONG", bt); double c = LanhToKc.BaoVe, d = l.Dai.Phi;
                if (l.HaiThanhMotHang) Da("KC-THEP-DAI", new[] { (-20.0, c + 8), (0, c), (d + 6, c + 10), (d + 6, h0 - c - 10), (0, h0 - c), (-20, h0 - c - 8) }, false);
                else { ChuNhat("KC-THEP-DAI", -b + c, c, b - c, h0 - c); ChuNhat("KC-THEP-DAI", -b + c + d, c + d, b - c - d, h0 - c - d); }
                void Hang((int So, double Phi) n, double v) { double x = b - c - d - n.Phi / 2; for (int i = 0; i < n.So; i++) Cham("KC-THEP", n.So == 1 ? 0 : -x + 2 * x * i / (n.So - 1), v, n.Phi / 2); }
                Hang(l.Duoi, c + d + l.Duoi.Phi / 2); Hang(l.Tren, h0 - c - d - l.Tren.Phi / 2);
                double xg = l.HaiThanhMotHang ? 0 : b - c - d - l.Duoi.Phi / 2;
                GhiChu($"(2) {l.Tren.So}Φ{l.Tren.Phi:0}", xg, h0 - c - d - l.Tren.Phi / 2); GhiChu($"(3) Φ{d:0}a{l.Dai.Buoc:0}", l.HaiThanhMotHang ? d + 6 : b - c, h0 / 2); GhiChu($"(1) {l.Duoi.So}Φ{l.Duoi.Phi:0}", xg, c + d + l.Duoi.Phi / 2);
                GhiChuPhai(); KtDuoi(new[] { -b, b }); KtTrai(new[] { 0, h0 });
            };
            return h;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            double W = _c.KhungTen.Rong; var q = _m.QuyTacKetCau;
            var hang = new List<string[]> { new[] { "KIỂU", "b x h", "CỬA RỘNG ĐẾN", "SL", "THÉP DƯỚI / TRÊN", "CỬA" } };
            foreach (var l in KC.LanhTo)
            {
                var ma = l.Cua.Select(c => c.Ma).Distinct().ToList();
                hang.Add(new[] { l.Ma, $"{l.DayTuong:0}x{l.Cao:0}", So(l.RongMax, "0"), l.Cua.Count.ToString(), $"{l.Duoi.So}Φ{l.Duoi.Phi:0} / {l.Tren.So}Φ{l.Tren.Phi:0}", string.Join(", ", ma.Take(8)) + (ma.Count > 8 ? ", …" : "") });
            }
            return new List<BangChuanBi>
            {
                Bang("THỐNG KÊ LANH TÔ", new[] { 20, 24, 26, 12, 36, W - 118 }, new[] { true, true, true, true, true, false }, hang),
                BangGhiChu(new[]
                {
                    $"Bê tông {q.Thep.CapBeTong}; thép Φ < 10 {q.CotThep.MacThepDai}, Φ ≥ 10 {q.CotThep.MacThepChu}; lớp bảo vệ {LanhToKc.BaoVe:0}. Đổ tại chỗ hoặc lắp ghép.",
                    $"Chiều dài lanh tô bằng bề rộng cửa cộng {2 * LanhToKc.Goi:0}. Cửa sát cột thì đặt thép chờ trong cột thay cho đoạn gối.",
                    "Thép tính với khối xây phía trên cao bằng nửa nhịp và bản thân lanh tô, sơ đồ dầm đơn giản.",
                    "Cửa cao tới đáy dầm sàn, cửa ở phần vách tôn, panel không cần lanh tô nên không có trong bảng. Cao độ lanh tô theo đỉnh cửa ở bản vẽ kiến trúc.",
                    $"Khối lượng lanh tô khoảng {So(KC.LanhTo.Sum(l => l.BeTong), "0.0")} m³ bê tông, {So(KC.LanhTo.Sum(l => l.KgThep), "0")} kg thép, đã có trong tờ thống kê cốt thép.",
                    KC.LanhTo.Any(l => l.XayTren.Values.Min() < l.Cao - 1) ? $"Kiểu {string.Join(", ", KC.LanhTo.Where(l => l.XayTren.Values.Min() < l.Cao - 1).Select(l => l.Ma))}: lanh tô cao hơn khối xây còn lại trên cửa, tường phải xây cao thêm hoặc hạ cửa." : "",
                    KC.LanhTo.Any(l => !l.Dat) ? $"Kiểu {string.Join(", ", KC.LanhTo.Where(l => !l.Dat).Select(l => l.Ma))}: cửa quá rộng, cần dầm riêng do kỹ sư thiết kế." : "",
                    KC.LanhTo.Count > SoKieuVe ? $"Tờ vẽ {SoKieuVe} trong {KC.LanhTo.Count} kiểu; các kiểu còn lại bố trí tương tự theo bảng." : "",
                }.Where(x => x != "")),
            };
        }
    }
}
