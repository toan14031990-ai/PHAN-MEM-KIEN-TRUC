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
    /// <summary>Tờ "MẶT BẰNG MÓNG": đế móng / đài cọc / móng băng (nét khuất), cổ móng, cột, cọc, giằng móng, mã móng; bảng thống kê móng.</summary>
    public sealed class MatBangMongKc : MatBangKcCoSo
    {
        public const string TenBanVe = "MẶT BẰNG MÓNG";
        public MatBangMongKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null) : base(m, c, tc) { }
        protected override string TieuDeTo => TenBanVe;

        protected override Hop HopNoiDung
        {
            get
            {
                var h = base.HopNoiDung;
                foreach (var m in KC.Mong)
                {
                    var t = KC.TimLoaiMong(m.Ma)!;
                    h = h.Gop(new Hop(m.X - t.Bx / 2, m.Y - t.By / 2, m.X + t.Bx / 2, m.Y + t.By / 2));
                }
                return h.No(200);
            }
        }

        protected override void VeNoiDung()
        {
            double bc = BaoChe;
            _to.Them(new DaTuyen("KT-BAOCHE", ChuNhat(DaiNha / 2, RongNha / 2, DaiNha + 2 * bc, RongNha + 2 * bc), true));
            // Giằng móng (vẽ trước, giữa hai cổ móng)
            foreach (var g in KC.GiangMong)
            {
                double dx = g.X1 - g.X0, dy = g.Y1 - g.Y0, l = Math.Sqrt(dx * dx + dy * dy);
                if (l < 1) continue;
                double ux = dx / l, uy = dy / l, nx = -uy, ny = ux, b = g.TietDien.B / 2;
                double cat0 = CoTai(g.X0, g.Y0, ux, uy), cat1 = CoTai(g.X1, g.Y1, ux, uy);
                foreach (var s in new[] { -1, 1 })
                    _to.Them(new DuongThang("KC-GIANGMONG", new Diem(g.X0 + ux * cat0 + nx * b * s, g.Y0 + uy * cat0 + ny * b * s), new Diem(g.X1 - ux * cat1 + nx * b * s, g.Y1 - uy * cat1 + ny * b * s)));
            }
            foreach (var m in KC.Mong)
            {
                var t = KC.TimLoaiMong(m.Ma)!;
                _to.Them(new DaTuyen("KC-MONG-KHUAT", ChuNhat(m.X, m.Y, t.Bx, t.By), true));
                if (t.Loai == LoaiMongDinhVi.Bang)
                    foreach (var s in new[] { -1, 1 })
                        _to.Them(new DuongThang("KC-MONG-KHUAT", new Diem(m.X - t.Bx / 2, m.Y + s * t.SuonB / 2), new Diem(m.X + t.Bx / 2, m.Y + s * t.SuonB / 2)));
                foreach (var (cx, cy) in t.Coc)
                {
                    if (t.CocTron)
                    {
                        double r = t.CanhCoc / 2, x = m.X + cx, y = m.Y + cy;
                        _to.Them(new DuongTron("KC-COC", new Diem(x, y), r)); _to.Them(new DuongTron("KC-COC", new Diem(x, y), r - CocLyTam.Chon(t.CanhCoc).Day));
                        _to.Them(new DuongThang("KC-COC", new Diem(x - r, y), new Diem(x + r, y))); _to.Them(new DuongThang("KC-COC", new Diem(x, y - r), new Diem(x, y + r)));
                        continue;
                    }
                    var q = ChuNhat(m.X + cx, m.Y + cy, t.CanhCoc, t.CanhCoc);
                    _to.Them(new DaTuyen("KC-COC", q, true));
                    _to.Them(new DuongThang("KC-COC", q[0], q[2])); _to.Them(new DuongThang("KC-COC", q[1], q[3]));
                }
            }
            // Cổ móng + cột
            foreach (var c in KC.Cot)
            {
                var m = MongCua(c);
                var t = m == null ? null : KC.TimLoaiMong(m.Ma);
                if (t != null && t.Loai != LoaiMongDinhVi.Bang)
                {
                    bool xoay = c.Cot.Loai == Core.CauHinh.LoaiCot.Hoi;
                    var co = ChuNhat(c.Cot.X, c.Cot.Y, xoay ? Math.Max(t.CoBx, t.CoBy) : t.CoBx, xoay ? Math.Min(t.CoBx, t.CoBy) : t.CoBy);
                    _to.Them(new DaTuyen("KC-MONG", co, true));
                    _to.Them(new ToMau("KC-HATCH", co, MauToMau.GachCheo) { TyLeMau = 0.8 * _s });
                }
                VeTietDienCot(c);
            }
            VeLuoiTruc();
            // Mã móng: ở góc trên phải đế móng
            foreach (var m in KC.Mong)
            {
                var t = KC.TimLoaiMong(m.Ma)!;
                Nhan(m.Ma, m.X + t.Bx / 2 + 0.6 * _s, m.Y + t.By / 2 + 0.6 * _s, 2.5, CanLe.TraiDuoi, kieu: "NX_TIEUDE");
            }
            // Mã giằng móng: một nhãn trên mỗi trục dọc
            foreach (var grp in KC.GiangMong.GroupBy(g => Math.Round(g.Y0)).Where(g => g.All(x => Math.Abs(x.Y1 - x.Y0) < 1)))
            {
                var g = grp.OrderBy(x => Math.Abs((x.X0 + x.X1) / 2 - DaiNha / 2)).First();
                Nhan($"{g.Ma} {g.TietDien.B:0}x{g.TietDien.H:0}", (g.X0 + g.X1) / 2, g.Y0 + g.TietDien.B / 2 + 1.8 * _s, 2.0);
            }
        }

        private MongDinhVi? MongCua(CotKc c) => KC.Mong.FirstOrDefault(m =>
        {
            var t = KC.TimLoaiMong(m.Ma)!;
            return Math.Abs(c.Cot.X - m.X) <= t.Bx / 2 + 1 && Math.Abs(c.Cot.Y - m.Y) <= t.By / 2 + 1;
        });

        /// <summary>Khoảng từ tim cột đến mép cổ móng theo hướng (ux, uy).</summary>
        private double CoTai(double x, double y, double ux, double uy)
        {
            var c = KC.Cot.OrderBy(o => Math.Abs(o.Cot.X - x) + Math.Abs(o.Cot.Y - y)).FirstOrDefault();
            var m = c == null ? null : MongCua(c);
            var t = m == null ? null : KC.TimLoaiMong(m.Ma);
            if (t == null) return 0;
            return Math.Abs(ux) > 0.5 ? t.CoBx / 2 : t.CoBy / 2;
        }

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var ds = new List<BangChuanBi>();
            var hang = new List<string[]> { new[] { "MÃ", "LOẠI", "Bx × By × H (mm)", "CỔ MÓNG", "ĐÁY / MẶT", "SL", "V BT (m³)" } };
            foreach (var t in KC.LoaiMong)
            {
                string loai = t.Loai switch { LoaiMongDinhVi.Coc => $"đài {t.Coc.Count} cọc", LoaiMongDinhVi.Bang => "băng", _ => t.CotTren.Count > 1 ? "đơn ghép" : "đơn" };
                hang.Add(new[] { t.Ma, loai, $"{t.Bx:0}×{t.By:0}×{t.H:0}", t.Loai == LoaiMongDinhVi.Bang ? $"sườn {t.SuonB:0}×{t.SuonH:0}" : $"{t.CoBx:0}×{t.CoBy:0}", $"{CaoDo(t.ZDay)} / {CaoDo(t.ZMat)}", t.SoLuong.ToString(), So(t.TheTichBeTong * t.SoLuong, "0.0") });
            }
            hang.Add(new[] { "", "", "", "", "TỔNG", KC.LoaiMong.Sum(t => t.SoLuong).ToString(), So(KC.LoaiMong.Sum(t => t.TheTichBeTong * t.SoLuong), "0.0") });
            ds.Add(TaoBang("THỐNG KÊ MÓNG", new double[] { 14, 24, 38, 27, 34, 12, 36 }, new[] { true, true, true, true, true, true, true }, hang));

            var q = _m.QuyTacKetCau;
            var coc = KC.LoaiMong.FirstOrDefault(t => t.Loai == LoaiMongDinhVi.Coc);
            var dong = new List<string>
            {
                $"Nền: {KC.GhiChuNen}; đáy móng {CaoDo(KC.ZDayMong)}, mặt cổ móng {CaoDo(KC.ZMatMong)}{(_m.CongTrinh.KetCau?.DiaChat?.MoTa is string mt && mt != "" ? "; " + mt : "")}.",
                $"Bê tông móng, cổ móng, giằng móng {q.Thep.CapBeTong}; lót móng bê tông B7,5 dày {q.Mong.LopLot:0}; thép chủ {q.CotThep.MacThepChu}, thép đai {q.CotThep.MacThepDai}; lớp bảo vệ đáy móng {q.CotThep.LopBaoVeMong:0}.",
                "Nét đứt: đế móng / đài cọc dưới mặt đất; ô gạch chéo: cổ móng; tâm móng trùng tâm cột (cột biên mép ngoài trùng trục, tâm lệch vào trong h/2).",
                $"Giằng móng {KC.GiangMongTd.B:0}×{KC.GiangMongTd.H:0}, mặt trên {CaoDo(q.Mong.CaoDoDinhGiangMong)}, đỡ tường bao và giữ ổn định cổ móng.",
            };
            if (coc != null) dong.Add($"{coc.TenCoc}{(coc.CocTron ? " loại A" : "")}, dài {So(coc.DaiCoc / 1000, "0.#")} m, sức chịu tải cho phép một cọc theo ghi chú 1; khoảng cách tim cọc không nhỏ hơn {q.Mong.HeSoKhoangCachCoc:0}d; ép thử cọc trước khi thi công đại trà.");
            dong.Add(KC.MongDaTinh
                ? $"Kích thước, cốt thép móng theo kết quả tính toán (TCVN 9362:2026 / TCVN 10304:2025) với phản lực chân cột của bộ giải khung – xem thuyết minh tính toán. {KC.CanCuTinh}; kỹ sư có chứng chỉ kiểm tra và ký."
                : "Kích thước móng là SƠ BỘ theo tải ước lượng (ket_cau.json → taiSoBo); chạy thiết kế (nhaxuong hosokc) để thay bằng móng tính toán.");
            dong.Add("Chi tiết từng loại móng, bu lông neo: xem tờ CHI TIẾT MÓNG.");
            ds.Add(GhiChu(dong));
            return ds;
        }
    }
}
