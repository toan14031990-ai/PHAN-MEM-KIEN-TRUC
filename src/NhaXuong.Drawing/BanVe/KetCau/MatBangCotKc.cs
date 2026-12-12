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
    /// <summary>Tờ "MẶT BẰNG ĐỊNH VỊ CỘT": tiết diện cột thật đặt đúng định vị, bản đế + bu lông neo (cột thép), mã cột, khoảng lệch tim cột so với trục; bảng thống kê cột.</summary>
    public sealed class MatBangCotKc : MatBangKcCoSo
    {
        public const string TenBanVe = "MẶT BẰNG ĐỊNH VỊ CỘT";
        private readonly string _toChiTiet;
        public MatBangCotKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, string toChiTiet) : base(m, c, tc) { _toChiTiet = toChiTiet; }
        protected override string TieuDeTo => TenBanVe;

        protected override void VeNoiDung()
        {
            double bc = BaoChe;
            _to.Them(new DaTuyen("KT-BAOCHE", ChuNhat(DaiNha / 2, RongNha / 2, DaiNha + 2 * bc, RongNha + 2 * bc), true));
            foreach (var c in KC.Cot)
            {
                var cc = ChanCotCua(c);
                if (cc != null)
                {
                    bool xoay = c.Cot.Loai == LoaiCot.Hoi;
                    double bx = xoay ? cc.BanDeY : cc.BanDeX, by = xoay ? cc.BanDeX : cc.BanDeY;
                    _to.Them(new DaTuyen("KC-BANMA", ChuNhat(c.Cot.X, c.Cot.Y, bx, by), true));
                    foreach (var (x, y) in cc.BuLong)
                    {
                        double u = xoay ? y : x, v = xoay ? x : y;
                        double r = Math.Max(cc.DuongKinh / 2 + 3, 0.35 * _s);
                        _to.Them(new DuongTron("KC-BULONG", new Diem(c.Cot.X + u, c.Cot.Y + v), r));
                    }
                }
                VeTietDienCot(c);
            }
            VeLuoiTruc();
            // Mã cột: đặt phía trong nhà, cạnh cột
            foreach (var c in KC.Cot)
            {
                var cc = ChanCotCua(c);
                double ex = (cc?.BanDeX ?? c.TietDien.B) / 2, ey = (cc?.BanDeY ?? c.TietDien.H) / 2;
                double huongY = c.Cot.Y < RongNha / 2 ? 1 : -1;
                Nhan(c.Ma, c.Cot.X + ex + 1.2 * _s, c.Cot.Y + huongY * (ey + 1.6 * _s), 2.2, CanLe.TraiGiua, kieu: "NX_TIEUDE");
            }
            // Lệch tim cột so với trục: một kích thước tại mỗi trục dọc biên (cột biên) và trục ngang đầu hồi
            var cotBien = KC.Cot.Where(c => c.Cot.Loai == LoaiCot.Bien).ToList();
            foreach (var g in cotBien.GroupBy(c => c.Cot.TrucDoc))
            {
                var c = g.OrderBy(x => Math.Abs(x.Cot.X - DaiNha / 2)).First();
                var truc = Luoi.TrucDoc.First(t => t.Ten == g.Key);
                if (Math.Abs(truc.ToaDo - c.Cot.Y) < 1) continue;
                double x = c.Cot.X + c.TietDien.B / 2 + 3 * _s;
                ChuoiKichThuoc(Phia.Phai, new List<double> { truc.ToaDo, c.Cot.Y }, x, 1);
            }
            var cotHoi = KC.Cot.Where(c => c.Cot.Loai == LoaiCot.Hoi).OrderBy(c => c.Cot.X).ThenBy(c => c.Cot.Y).FirstOrDefault();
            if (cotHoi != null)
            {
                var truc = Luoi.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - cotHoi.Cot.X)).First();
                if (Math.Abs(truc.ToaDo - cotHoi.Cot.X) > 1)
                    ChuoiKichThuoc(Phia.Tren, new List<double> { truc.ToaDo, cotHoi.Cot.X }, cotHoi.Cot.Y + cotHoi.TietDien.B / 2 + 3 * _s, 1);
            }
        }

        private ChanCotKc? ChanCotCua(CotKc c)
        {
            if (c.TietDien.VatLieu != VatLieuKc.Thep) return null;
            var m = KC.Mong.FirstOrDefault(x => { var t = KC.TimLoaiMong(x.Ma)!; return Math.Abs(c.Cot.X - x.X) <= t.Bx / 2 + 1 && Math.Abs(c.Cot.Y - x.Y) <= t.By / 2 + 1; });
            var lm = m == null ? null : KC.TimLoaiMong(m.Ma);
            if (lm?.ChanCot == null) return null;
            if (c.Cot.Loai == LoaiCot.Hoi || lm.CotTren.Count > 1) return KC.LoaiMong.Where(t => t.ChanCot != null).Select(t => t.ChanCot!).FirstOrDefault(cc => cc.LienKet == (c.Chan)) ?? lm.ChanCot;
            return lm.ChanCot;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var hang = new List<string[]> { new[] { "MÃ", "LOẠI", "TIẾT DIỆN", "SL", "CHÂN → ĐỈNH", "CHÂN CỘT" } };
            foreach (var g in KC.Cot.GroupBy(c => c.Ma).OrderBy(g => g.Key))
            {
                var c = g.First();
                string loai = c.Cot.Loai switch { LoaiCot.Bien => "cột biên", LoaiCot.Giua => "cột giữa", LoaiCot.Hoi => "cột hồi", _ => "cột văn phòng" };
                var cc = ChanCotCua(c);
                string chan = (c.Chan == LienKetGoi.Ngam ? "ngàm" : "khớp") + (cc != null ? $"; PL{cc.BanDeDay:0} {cc.BanDeX:0}×{cc.BanDeY:0}; {cc.SoBuLong}M{cc.DuongKinh:0}" : "; liền cổ móng");
                string cao = $"{CaoDo(g.Min(x => x.ZChan))} → {(g.Select(x => Math.Round(x.ZDinh)).Distinct().Count() == 1 ? CaoDo(c.ZDinh) : "theo mái")}";
                hang.Add(new[] { c.Ma, loai, c.TietDien.Ten, g.Count().ToString(), cao, chan });
            }
            var ds = new List<BangChuanBi> { TaoBang("THỐNG KÊ CỘT", new double[] { 14, 28, 40, 12, 40, 51 }, new[] { true, true, true, true, true, false }, hang) };
            var q = _m.QuyTacKetCau;
            ds.Add(GhiChu(new[]
            {
                "Cột biên: mép ngoài trùng trục dọc biên (tim cột lệch vào trong h/2); cột giữa: tim trùng trục; cột đầu hồi khung thép lệch b/2 vào trong trục đầu hồi.",
                $"Chân cột {(KC.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp")} ({KC.CanCuChanCot}).",
                KC.VatLieuKhung == VatLieuKc.Thep
                    ? $"Bản đế, bu lông neo {q.ChanCot.MacBuLong}: chi tiết 1, tờ {_toChiTiet}. Đổ vữa không co ngót dày 50 dưới bản đế sau khi căn chỉnh cột."
                    : $"Cột BTCT đổ liền cổ móng, thép chờ cột neo vào móng: xem tờ CHI TIẾT MÓNG và CHI TIẾT THÉP BTCT.",
                "Tiết diện cột là SƠ BỘ; thay bằng tiết diện tính toán ở mốc thiết kế tiết diện.",
            }));
            return ds;
        }
    }
}
