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
    /// <summary>Tờ "MẶT BẰNG KẾT CẤU SÀN TẦNG" (xưởng nhiều tầng): dầm sàn chính theo khung, dầm phụ dọc nhà, lỗ sàn buồng thang,
    /// cột; dốc xe BTCT độc lập (cột, dầm ngang, dầm dọc); bảng thống kê cấu kiện sàn. Các tầng giống nhau vẽ chung một hình.</summary>
    public sealed class MatBangSanKc : MatBangKcCoSo
    {
        public const string TenBanVe = "MẶT BẰNG KẾT CẤU SÀN TẦNG";
        public MatBangSanKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc) : base(m, c, tc) { }
        public static bool CanLap(MoHinhKetCau kc) => kc.NhieuTang;

        private int TangVe => KC.SanXuong.Min(s => s.Tang);
        protected override int? TangTrich => TangVe;
        protected override string TieuDeTo => KC.SanXuong.Count > 1 ? $"{TenBanVe} {KC.SanXuong.Min(s => s.Tang)}÷{KC.SanXuong.Max(s => s.Tang)}" : $"{TenBanVe} {TangVe}";

        protected override Hop HopNoiDung
        {
            get
            {
                var h = new Hop(-BaoChe, -BaoChe, DaiNha + BaoChe, RongNha + BaoChe);
                foreach (var t in KC.CotDocXe.Concat(KC.DamDocXe))
                    h = new Hop(Math.Min(h.XMin, Math.Min(t.X0, t.X1) - 300), Math.Min(h.YMin, Math.Min(t.Y0, t.Y1) - 300), Math.Max(h.XMax, Math.Max(t.X0, t.X1) + 300), Math.Max(h.YMax, Math.Max(t.Y0, t.Y1) + 300));
                return h;
            }
        }

        protected override void VeNoiDung()
        {
            double bc = BaoChe;
            _to.Them(new DaTuyen("KT-BAOCHE", ChuNhat(DaiNha / 2, RongNha / 2, DaiNha + 2 * bc, RongNha + 2 * bc), true));
            int t = TangVe;
            // Dầm phụ: nét đơn
            foreach (var d in KC.DamSanPhu.Where(d => d.Tang == t)) _to.Them(new DuongThang("KC-XAGO", new Diem(d.X0, d.Y0), new Diem(d.X1, d.Y1)));
            // Dầm chính: nét đôi theo bề rộng cánh
            double b = Math.Max(KC.DamChinhSan.B / 2, 0.4 * _s);
            foreach (var d in KC.DamSanChinh.Where(d => d.Tang == t))
                foreach (var s in new[] { -1, 1 }) _to.Them(new DuongThang("KC-KEO", new Diem(d.X0 + s * b, d.Y0), new Diem(d.X1 + s * b, d.Y1)));
            // Lỗ sàn (ô trống giữa các ô sàn đặc): buồng thang
            var san = _m.KienTruc.NhieuTang?.San.FirstOrDefault(s => s.Tang == t);
            if (san != null)
                foreach (var lo in san.Lo)
                {
                    var p = new[] { new Diem(lo.X0, lo.Y0), new Diem(lo.X1, lo.Y0), new Diem(lo.X1, lo.Y1), new Diem(lo.X0, lo.Y1) };
                    _to.Them(new DaTuyen("KC-BANMA", p, true));
                    _to.Them(new DuongThang("KC-BANMA", p[0], p[2]));
                    _to.Them(new DuongThang("KC-BANMA", p[1], p[3]));
                }
            foreach (var c in KC.Cot) VeTietDienCot(c);
            // Dốc xe: dầm (nét đôi), cột vuông tô đặc
            foreach (var d in KC.DamDocXe)
            {
                double r = Math.Max(d.TietDien.B / 2, 0.3 * _s);
                bool ngang = Math.Abs(d.X1 - d.X0) < 1;
                foreach (var s in new[] { -1, 1 })
                    _to.Them(new DuongThang("KC-DAMCT", ngang ? new Diem(d.X0 + s * r, d.Y0) : new Diem(d.X0, d.Y0 + s * r), ngang ? new Diem(d.X1 + s * r, d.Y1) : new Diem(d.X1, d.Y1 + s * r)));
            }
            foreach (var c in KC.CotDocXe)
                _to.Them(new ToMau("KC-COT", ChuNhat(c.X0, c.Y0, c.TietDien.B, c.TietDien.H), MauToMau.Dac));
            VeLuoiTruc();
            // Nhãn: một dầm chính, một dầm phụ, dốc xe
            var k0 = KC.KhungNgang.OrderBy(k => k.X).ToList();
            var dc = KC.DamSanChinh.Where(d => d.Tang == t).OrderBy(d => Math.Abs(d.X0 - (k0.Count > 2 ? k0[2].X : DaiNha / 2))).ThenBy(d => d.Y0).FirstOrDefault();
            if (dc != null) Nhan($"DC {KC.DamChinhSan.Ten}", dc.X0 - b - 1.0 * _s, (dc.Y0 + dc.Y1) / 2, 1.8, CanLe.PhaiGiua, 90);
            var dp = KC.DamSanPhu.Where(d => d.Tang == t).OrderBy(d => Math.Abs(d.Y0 - RongNha * 0.4)).ThenBy(d => Math.Abs(d.X0 - DaiNha * 0.3)).FirstOrDefault();
            if (dp != null) Nhan($"DP {KC.DamPhuSan.Ten}", (dp.X0 + dp.X1) / 2, dp.Y0 + 1.0 * _s, 1.8, CanLe.GiuaDuoi);
            if (KC.DamDocXe.Count > 0)
            {
                var dd = KC.DamDocXe.First(d => Math.Abs(d.X1 - d.X0) > 1);
                Nhan($"DỐC XE BTCT: bản {KC.DayBanDoc:0}, dầm {KC.TdDamDoc.Ten}, cột {KC.TdCotDoc.Ten}", (dd.X0 + dd.X1) / 2, Math.Min(dd.Y0, dd.Y1) - 1.2 * _s, 1.8, CanLe.GiuaTren);
            }
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var hang = new List<string[]> { new[] { "KÝ HIỆU", "CẤU KIỆN", "TIẾT DIỆN", "SL", "ΣL (m)", "kg" } };
            void Them(string kh, string ten, TietDienKc td, int sl, double tongL) => hang.Add(new[] { kh, ten, td.Ten, sl.ToString(), So(tongL / 1000, "0.0"), td.KgM > 0 ? So(td.KgM * tongL / 1000, "0") : "" });
            Them("DC", "Dầm sàn chính (mọi tầng)", KC.DamChinhSan, KC.DamSanChinh.Count, KC.DamSanChinh.Sum(d => d.ChieuDai));
            Them("DP", "Dầm sàn phụ (mọi tầng)", KC.DamPhuSan, KC.DamSanPhu.Count, KC.DamSanPhu.Sum(d => d.ChieuDai));
            if (KC.CotDocXe.Count > 0) Them("CD", "Cột dốc xe BTCT", KC.TdCotDoc, KC.CotDocXe.Count, KC.CotDocXe.Sum(c => c.ChieuDai));
            if (KC.DamDocXe.Count > 0) Them("DD", "Dầm dốc xe BTCT", KC.TdDamDoc, KC.DamDocXe.Count, KC.DamDocXe.Sum(c => c.ChieuDai));
            var ds = new List<BangChuanBi> { TaoBang("THỐNG KÊ CẤU KIỆN SÀN TẦNG", new double[] { 20, 46, 40, 12, 22, 45 }, new[] { true, false, true, true, true, true }, hang) };
            var nt = _m.KienTruc.NhieuTang; bool btct = KC.VatLieuKhung == VatLieuKc.Btct;
            ds.Add(GhiChu(new[]
            {
                $"Sàn tầng " + string.Join("; ", KC.SanXuong.Select(s => $"{s.Tang} cốt {CaoDo(s.Z)}")) + $": bản BTCT dày {KC.SanXuongDay:0} {(btct ? "đổ toàn khối với dầm" : "đổ trên tôn sàn / ván khuôn, gối lên dầm phụ")}{(KC.ThepSanXuong.DaTinh ? $", thép dưới Φ{KC.ThepSanXuong.PhiDuoi:0}a{KC.ThepSanXuong.BuocDuoi:0}, thép gối Φ{KC.ThepSanXuong.PhiTren:0}a{KC.ThepSanXuong.BuocTren:0}" : "")}; bê tông sàn ≈ {So(KC.BeTongSanXuong, "0.#")} m³.",
                $"Dầm chính {KC.DamChinhSan.Ten} theo khung ngang, {(KC.DamSanCung ? "liên kết cứng với cột (khung chịu tải ngang)" : "liên kết khớp")}; dầm phụ {KC.DamPhuSan.Ten} dọc nhà, {(btct ? "liên tục, đổ liền dầm chính" : "gối đơn giản lên dầm chính")}, cách ≤ {So((nt?.San.Count > 0 ? QuyTacNhieuTang.BuocDamPhu : QuyTacNhieuTang.BuocDamPhu) / 1000, "0.#")} m.",
                $"Hoạt tải sàn {So(nt?.HoatTaiSan ?? 0, "0.#")} kN/m²; lỗ sàn gạch chéo là buồng thang thoát nạn (vách BTCT/block, xem kiến trúc).",
                KC.CotDocXe.Count > 0 ? $"Dốc xe BTCT độc lập, khe với nhà; bản {KC.DayBanDoc:0}, bê tông ≈ {So(KC.BeTongDocXe, "0.#")} m³. Tiết diện dốc xe là sơ bộ – kỹ sư kiểm tra." : "",
                KC.GhiChuNguonTietDien,
            }.Where(x => x != "")));
            return ds;
        }
    }
}
