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
    /// <summary>Tờ "MẶT BẰNG KẾT CẤU MÁI": kèo (dầm mái) từng khung, xà gồ, thanh chống xà gồ, giằng mái chữ thập, thanh chống đỉnh cột / nóc; bảng thống kê cấu kiện mái.</summary>
    public sealed class MatBangMaiKc : MatBangKcCoSo
    {
        public const string TenBanVe = "MẶT BẰNG KẾT CẤU MÁI";
        private readonly string _toChiTiet;
        public MatBangMaiKc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, string toChiTiet) : base(m, c, tc) { _toChiTiet = toChiTiet; }
        private List<ThanhKhongGian> DamPhuNocGio => KC.NocGio.SelectMany(n => n.DamPhu).ToList();
        private List<ThanhKhongGian> GiangNocGio => KC.NocGio.SelectMany(n => n.Giang).ToList();
        protected override string TieuDeTo => TenBanVe;
        private bool Thep => KC.VatLieuKhung == VatLieuKc.Thep;

        protected override void VeNoiDung()
        {
            double bc = BaoChe;
            _to.Them(new DaTuyen("KT-BAOCHE", ChuNhat(DaiNha / 2, RongNha / 2, DaiNha + 2 * bc, RongNha + 2 * bc), true));
            // Xà gồ
            foreach (var x in KC.XaGoMaiDs) _to.Them(new DuongThang("KC-XAGO", new Diem(x.X0, x.Y), new Diem(x.X1, x.Y)));
            // Thanh chống xà gồ
            foreach (var t in KC.ThanhChongXaGoDs) _to.Them(new DuongThang("KC-THANHCHONG", new Diem(t.X0, t.Y0), new Diem(t.X1, t.Y1)));
            // Giằng mái
            foreach (var g in KC.GiangMaiDs) _to.Them(new DuongThang("KC-GIANG", new Diem(g.X0, g.Y0), new Diem(g.X1, g.Y1)));
            // Dầm phụ đỡ khung đầu nóc gió: nét đôi theo bề rộng cánh
            foreach (var g in DamPhuNocGio)
                foreach (var s in new[] { -1, 1 }) _to.Them(new DuongThang("KC-KEO", new Diem(g.X0, g.Y0 + s * g.TietDien.B / 2), new Diem(g.X1, g.Y1 + s * g.TietDien.B / 2)));
            // Giằng dọc nóc gió (mặt phẳng đứng nên hai thanh chéo gần trùng nhau trên mặt bằng)
            foreach (var g in GiangNocGio) _to.Them(new DuongThang("KC-GIANG", new Diem(g.X0, g.Y0), new Diem(g.X1, g.Y1)));
            // Thanh chống đỉnh cột / nóc: nét đôi theo đường kính ống
            foreach (var t in ThanhChongMai)
            {
                double r = Math.Max(t.TietDien.H / 2, 0.4 * _s);
                foreach (var s in new[] { -1, 1 }) _to.Them(new DuongThang("KC-THANHCHONG", new Diem(t.X0, t.Y0 + s * r), new Diem(t.X1, t.Y1 + s * r)));
            }
            // Kèo từng khung: nét đôi theo bề rộng cánh (dầm BTCT: bề rộng b)
            foreach (var k in KC.KhungNgang)
            {
                var cots = k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).Select(t => k.TimNut(t.NutDau)).ToList();
                double y0 = cots.Min(n => n.Y), y1 = cots.Max(n => n.Y);
                double b = Math.Max(KC.Keo.B / 2, 0.4 * _s);
                foreach (var s in new[] { -1, 1 }) _to.Them(new DuongThang("KC-KEO", new Diem(k.X + s * b, y0), new Diem(k.X + s * b, y1)));
                foreach (var y in k.MoiNoi) _to.Them(new DuongThang("KC-BANMA", new Diem(k.X - b - 0.8 * _s, y), new Diem(k.X + b + 0.8 * _s, y)));
            }
            foreach (var c in KC.Cot) VeTietDienCot(c);
            VeLuoiTruc();
            // Tên khung: trên mỗi kèo, gần trục dọc cuối
            foreach (var k in KC.KhungNgang)
                Nhan(k.Ten, k.X - Math.Max(KC.Keo.B / 2, 0.4 * _s) - 1.0 * _s, RongNha - 0.22 * RongNha / Math.Max(1, Luoi.TrucDocChinh.Count() - 1), 2.0, CanLe.PhaiGiua, 90, kieu: "NX_TIEUDE");
            // Ghi nhãn giằng mái: ở tâm một ô mỗi khoang giằng
            foreach (var g in KC.GiangMaiDs.GroupBy(g => Math.Round(Math.Min(g.X0, g.X1))))
            {
                var o = g.OrderBy(x => Math.Abs((x.Y0 + x.Y1) / 2 - RongNha * 0.25)).First();
                Nhan($"GM {KC.GiangMai.Ten}", (o.X0 + o.X1) / 2, (o.Y0 + o.Y1) / 2 + 1.5 * _s, 1.8);
            }
            foreach (var g in ThanhChongMai.GroupBy(t => Math.Round(t.Y0)))
            {
                var t = g.OrderBy(x => Math.Abs((x.X0 + x.X1) / 2 - DaiNha * 0.6)).First();
                Nhan($"{t.Ma} {t.TietDien.Ten}", (t.X0 + t.X1) / 2, t.Y0 + t.TietDien.H / 2 + 1.6 * _s, 1.8);
            }
            if (KC.XaGoMaiDs.Count > 1)
            {
                var ds = KC.XaGoMaiDs.OrderBy(x => x.Y).ToList();
                int i = Math.Max(1, ds.Count / 4);
                var k0 = KC.KhungNgang.OrderBy(k => k.X).ToList();
                double xm = k0.Count > 2 ? (k0[1].X + k0[2].X) / 2 : DaiNha / 2;
                Nhan($"XG {KC.XaGoMai.Ten} a≤{KC.KhoangCachXaGoMai:0}", xm, (ds[i].Y + ds[i - 1].Y) / 2, 1.8);
                var tc = KC.ThanhChongXaGoDs.OrderBy(t => Math.Abs(t.X0 - xm)).FirstOrDefault();
                if (tc != null) Nhan($"TC {KC.ThanhChongXaGo.Ten}", tc.X0 + 1.0 * _s, (ds[i + 1 < ds.Count ? i + 1 : i].Y + ds[i].Y) / 2, 1.8, CanLe.TraiGiua);
            }
        }

        /// <summary>Thanh chống nằm ở mái; thanh chống giữa cột vẽ ở mặt đứng hệ giằng.</summary>
        private IEnumerable<ThanhKhongGian> ThanhChongMai => KC.ThanhChongDs.Where(t => t.Ma != MoHinhKetCau.MaChongCot);

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var hang = new List<string[]> { new[] { "KÝ HIỆU", "CẤU KIỆN", "TIẾT DIỆN", "SL", "ΣL (m)", "kg" } };
            void Them(string kh, string ten, TietDienKc td, int sl, double tongL) => hang.Add(new[] { kh, ten, td.Ten, sl.ToString(), So(tongL / 1000, "0.0"), td.KgM > 0 ? So(td.KgM * tongL / 1000, "0") : "" });
            var keo = KC.KhungNgang.SelectMany(k => k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo).Select(t => (k, t))).ToList();
            double lKeo = keo.Sum(x => { var a = x.k.TimNut(x.t.NutDau); var b = x.k.TimNut(x.t.NutCuoi); return Math.Sqrt((b.Y - a.Y) * (b.Y - a.Y) + (b.Z - a.Z) * (b.Z - a.Z)); });
            Them(Thep ? "K" : "DM", Thep ? "Kèo (gồm nách)" : "Dầm mái BTCT", KC.Keo, KC.KhungNgang.Count, lKeo);
            Them("XG", "Xà gồ mái", KC.XaGoMai, KC.XaGoMaiDs.Count, KC.XaGoMaiDs.Sum(x => x.X1 - x.X0));
            if (KC.ThanhChongXaGoDs.Count > 0) Them("TC", "Thanh chống xà gồ", KC.ThanhChongXaGo, KC.ThanhChongXaGoDs.Count, KC.ThanhChongXaGoDs.Sum(t => t.ChieuDai));
            if (KC.GiangMaiDs.Count > 0) Them("GM", "Giằng mái chữ thập", KC.GiangMai, KC.GiangMaiDs.Count, KC.GiangMaiDs.Sum(t => t.ChieuDai));
            if (DamPhuNocGio.Count > 0) Them("DPN", "Dầm phụ đỡ khung đầu nóc gió", DamPhuNocGio[0].TietDien, DamPhuNocGio.Count, DamPhuNocGio.Sum(t => t.ChieuDai));
            if (GiangNocGio.Count > 0) Them("GNG", "Giằng dọc nóc gió (đứng, giữa hai trụ)", GiangNocGio[0].TietDien, GiangNocGio.Count, GiangNocGio.Sum(t => t.ChieuDai));
            foreach (var g in ThanhChongMai.GroupBy(t => t.Ma)) Them(g.Key, g.First().Loai.ToLower(), g.First().TietDien, g.Count(), g.Sum(t => t.ChieuDai));
            var ds = new List<BangChuanBi> { TaoBang("THỐNG KÊ CẤU KIỆN MÁI", new double[] { 20, 46, 40, 12, 22, 45 }, new[] { true, false, true, true, true, true }, hang) };
            var kg = KC.KhoangGiang.Select(k => $"{Luoi.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - k.X0)).First().Ten}-{Luoi.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - k.X1)).First().Ten}");
            ds.Add(GhiChu(new[]
            {
                $"Xà gồ {KC.XaGoMai.Ten} khoảng cách a ≤ {KC.KhoangCachXaGoMai:0} theo loại tôn (tôn {_m.KienTruc.Mai.LoaiTon}); xà gồ đầu tiên cách mép mái, xà gồ cạnh nóc cách đỉnh nóc theo ket_cau.json.",
                $"Khoang giằng mái và giằng cột: {string.Join(", ", kg)}; giằng mái chữ thập {KC.GiangMai.Ten}{(KC.GiangMai.Dang == DangTietDien.Tron ? " căng bằng tăng đơ" : "")}; thanh chống {KC.ThanhChong.Ten} truyền lực dọc nhà về khoang giằng.",
                $"Thanh chống xà gồ {KC.ThanhChongXaGo.Ten} giữ ổn định cánh dưới xà gồ khi gió hút; bố trí 1 hàng khi bước cột ≤ 6 m, 2 hàng khi lớn hơn.",
                $"Liên kết xà gồ – kèo: chi tiết 5; mối nối kèo: chi tiết 4; đỉnh nóc: chi tiết 3, tờ {_toChiTiet}.",
                KC.GhiChuNguonTietDien,
            }));
            return ds;
        }
    }
}
