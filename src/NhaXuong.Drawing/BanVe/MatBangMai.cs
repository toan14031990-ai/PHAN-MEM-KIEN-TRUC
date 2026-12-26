using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ "MẶT BẰNG KIẾN TRÚC MÁI", trình bày theo bản vẽ mẫu: tôn mái, úp nóc, diềm, mái canopy, thang lên mái, ống thoát nước mái
    /// kèm đường dẫn, cửa trời, tấm lấy sáng, đường cắt có tam giác chỉ hướng nhìn; đầu trục và kích thước chỉ ở phía dưới và bên trái.</summary>
    public sealed class MatBangMai : MatBangCoSo
    {
        public const string TenBanVe = "MẶT BẰNG KIẾN TRÚC MÁI";

        public MatBangMai(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null) : base(m, c, tc) { }

        private MoHinhKienTruc KT => _m.KienTruc;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        protected override ThongTinHinh? HinhCuaTo => new(LoaiHinhVe.MatBang, 1, default);
        protected override string TieuDeTo => TenBanVe;
        protected override string KyHieuTo() => _tc.KyHieu ?? "";
        /// <summary>Kích thước tính từ mép ngoài tường như bản vẽ mẫu; mái canopy, ghi chú nằm trong vùng chú thích.</summary>
        protected override Hop HopNha => new(-BaoChe, -BaoChe, DaiNha + BaoChe, RongNha + BaoChe);

        protected override IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => (theoX ? Luoi.TrucNgang : Luoi.TrucDoc).Select(t => t.ToaDo);
        /// <summary>Chữ số của kích thước tổng nằm giữa đường kích thước và đầu trục bên trái: chừa thêm một dòng chữ.</summary>
        private double ThemDauTrucTrai => _c.CoChu.KichThuoc + _c.KichThuoc.KhoangCachChu;

        // Các dải chú thích quanh nhà, mm giấy.
        private const double DenDuongOng = 5, DaiChuOng = 5, DaiCat = 9, ChuBen = 13;
        private double Nho(double s) => Math.Max(PhuKienMau.Canopy(_m, _c).Select(q => q.Vuon).DefaultIfEmpty(0).Max(), Math.Max(-BaoChe - Mai.XMin, -BaoChe - Mai.YMin)) / s;
        private double D0(Phia p, double s) => Nho(s) + (p is Phia.Duoi or Phia.Tren ? DenDuongOng + DaiChuOng + DaiCat + 4 : ChuBen + DaiCat);
        protected override double Chan(Phia phia, double s) => phia is Phia.Duoi or Phia.Trai
            ? D0(phia, s) + _c.MatBang.KhoangCachLop + _c.MatBang.KhoangCachDenDauTruc + (phia == Phia.Trai ? ThemDauTrucTrai : 0) + 2 * _c.DauTruc.BanKinh + 1
            : D0(phia, s);

        private static Diem D(Diem2 p) => new(p.X, p.Y);
        private static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        protected override void VeNoiDung()
        {
            var mai = Mai;
            double bc = BaoChe, L = DaiNha, B = RongNha;
            if (mai.ChanMai is { } cm) VeChanMai(cm);
            else
            {
                // Mép mái và đường bao tường phía dưới (nét đứt).
                _to.Them(new DaTuyen("KT-MAI-VIEN", new[] { new Diem(mai.XMin, mai.YMin), new Diem(mai.XMax, mai.YMin), new Diem(mai.XMax, mai.YMax), new Diem(mai.XMin, mai.YMax) }, true));
                _to.Them(new DaTuyen("KT-TUONG-TREN", new[] { new Diem(-bc, -bc), new Diem(L + bc, -bc), new Diem(L + bc, B + bc), new Diem(-bc, B + bc) }, true));
            }
            // Nóc, chỗ gãy, bậc răng cưa.
            var gay = mai.Mat.SelectMany(m => new[] { m.Y0, m.Y1 }).Where(y => y > mai.YMin + 1 && y < mai.YMax - 1).Distinct().ToList();
            foreach (var y in gay) foreach (var d in new[] { -200.0, 0, 200 }) _to.Them(new DuongThang("KT-MAI-VIEN", new Diem(mai.XMin, y + d), new Diem(mai.XMax, y + d)));
            if (mai.DiemMai == KieuDiemMai.Seno)
                foreach (var y in new[] { -bc + mai.DaySeno, B + bc - mai.DaySeno })
                    _to.Them(new DuongThang("KT-MAI-VIEN", new Diem(-bc, y), new Diem(L + bc, y)));

            VeSongTon();
            VeLaySang();
            VeCuaTroi();
            VeCanopy();
            VeThangLenMai();
            VeMangVaOng();
            VeDoc();
            VeLuoiTruc();
            VeKyHieuCat();
            VeGhiChuOng();
            VeGhiChuCanopy();
            VeKheNhiet();
        }

        /// <summary>Tường chắn mái bốn mặt: mép tôn úp ngoài và trong, mặt tường; mép tôn mái thò vào lòng máng (nét đứt); chữ ghi đỉnh tường dọc hai bên.</summary>
        private void VeChanMai(TuongChanMaiDinhVi cm)
        {
            double bc = BaoChe, L = DaiNha, B = RongNha;
            void Khung(string lop, double d) => _to.Them(new DaTuyen(lop, new[] { new Diem(-bc + d, -bc + d), new Diem(L + bc - d, -bc + d), new Diem(L + bc - d, B + bc - d), new Diem(-bc + d, B + bc - d) }, true));
            Khung("KT-MAI-VIEN", -TuongChanMaiDinhVi.UpNho);
            Khung("KT-MAI-VIEN", cm.TrongTuong);
            Khung("KT-TUONG-TREN", 0);
            foreach (var y in new[] { Mai.MepTon0, Mai.MepTon1 }) _to.Them(new DuongThang("KT-MAI-VIEN", new Diem(Mai.XMin, y), new Diem(Mai.XMax, y)));
            string nd = ChuChanMai.Dinh(cm);
            double ch = Co(2.0) * _s, w = DoDacChu.ChieuRong(nd, Co(2.0), false) * _s, x = DatTrenDoan(w / 2, L - w / 2);
            foreach (bool duoi in new[] { true, false })
            {
                double y = duoi ? Mai.MepTon0 + 1.2 * _s : Mai.MepTon1 - 1.2 * _s;
                Them(new Chu { Lop = "KT-CHU", NoiDung = nd, ViTri = new Diem(Math.Max(w / 2, Math.Min(L - w / 2, x)), y), ChieuCao = ch, CanLe = duoi ? CanLe.GiuaDuoi : CanLe.GiuaTren, KieuChu = "NX_GHICHU" });
            }
        }

        /// <summary>Sóng tôn: nét mảnh song song theo chiều dốc trên từng mặt mái (trừ tấm lấy sáng, cửa trời).</summary>
        private void VeSongTon()
        {
            var mai = Mai;
            var lo = mai.TamLaySang.Select(t => new Hop(Math.Min(t.X0, t.X1), Math.Min(t.Y0, t.Y1), Math.Max(t.X0, t.X1), Math.Max(t.Y0, t.Y1)))
                .Concat(mai.CuaTroi.Select(c => new Hop(c.X0, c.YTim - c.Rong / 2, c.X1, c.YTim + c.Rong / 2))).ToList();
            double buoc = Math.Max(1000, 4.0 * _s);
            foreach (var m in mai.Mat)
            {
                var (y0, y1) = mai.DoanTon(m);
                var vung = new List<Diem> { new(mai.XMin, y0), new(mai.XMax, y0), new(mai.XMax, y1), new(mai.XMin, y1) };
                foreach (var manh in DaGiac.TruLo(vung, lo))
                {
                    var h = Hop.BaoQuanh(manh);
                    if (h.Rong < 0.3 * _s || h.Cao < 0.3 * _s) continue;
                    _to.Them(new ToMau("KT-MAI-SONG", manh, MauToMau.NetDung) { TyLeMau = buoc });
                }
            }
        }

        private void VeLaySang()
        {
            foreach (var t in Mai.TamLaySang)
            {
                var b = new[] { new Diem(t.X0, t.Y0), new Diem(t.X1, t.Y0), new Diem(t.X1, t.Y1), new Diem(t.X0, t.Y1) };
                _to.Them(new ToMau("KT-LAYSANG", b, MauToMau.GachCheo) { TyLeMau = 0.8 * _sIn });
                _to.Them(new DaTuyen("KT-LAYSANG", b, true));
            }
        }

        private void VeCuaTroi()
        {
            foreach (var c in Mai.CuaTroi)
            {
                double r = c.Rong / 2, v = c.Vuon;
                _to.Them(new DaTuyen("KT-CUATROI", new[] { new Diem(c.X0, c.YTim - r - v), new Diem(c.X1, c.YTim - r - v), new Diem(c.X1, c.YTim + r + v), new Diem(c.X0, c.YTim + r + v) }, true));
                foreach (var y in new[] { c.YTim - r, c.YTim + r }) _to.Them(new DuongThang("KT-CUA-KHUAT", new Diem(c.X0, y), new Diem(c.X1, y)));
                // Nhãn ở ô có ít vật cản (giữa cửa trời, tránh mặt cắt).
                double x = DatTrenDoan(c.X0 + 0.15 * (c.X1 - c.X0), c.X1);
                string ten = c.Ten.ToUpperInvariant();
                Them(new Chu { Lop = "KT-CUATROI", NoiDung = $"{ten} {c.Rong:0}x{c.Cao:0}", ViTri = new Diem(x, c.YTim), ChieuCao = Co(2.0) * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
            }
        }

        /// <summary>Hoành độ gần giữa đoạn, tránh đường mặt cắt, tấm lấy sáng và chữ đã đặt.</summary>
        private double DatTrenDoan(double a, double b)
        {
            var xs = Luoi.TrucNgang.Select(t => t.ToaDo).Where(x => x >= a - 1 && x <= b + 1).ToList();
            var cand = new List<double>();
            for (int i = 0; i + 1 < xs.Count; i++) cand.Add((xs[i] + xs[i + 1]) / 2);
            if (cand.Count == 0) cand.Add((a + b) / 2);
            double muc = (a + b) / 2;
            var tranh = KT.MatCat.Where(m => m.CatNgang).Select(m => m.ToaDo).ToList();
            return cand.OrderBy(x => tranh.Any(t => Math.Abs(t - x) < 1500) ? 1 : 0).ThenBy(x => Math.Abs(x - muc)).First();
        }

        private void MuiTen(string lop, Diem2 tu, Diem2 den, string? nhom = null)
        {
            _to.Them(new DuongThang(lop, D(tu), D(den)) { Nhom = nhom });
            var u = (den - tu).DonVi; var n = u.Xoay90;
            double l = 1.8 * _s, r = 0.55 * _s;
            _to.Them(new ToMau(lop, new[] { den, den - u * l + n * r, den - u * l - n * r }.Select(D), MauToMau.Dac) { Nhom = nhom });
        }

        private void VeMangVaOng()
        {
            foreach (var mx in Mai.MangXoi)
            {
                foreach (var y in new[] { mx.Y - mx.Rong / 2, mx.Y + mx.Rong / 2 })
                    _to.Them(new DuongThang(mx.Giua ? "KT-MANGXOI" : "KT-MAI-VIEN", new Diem(mx.X0, y), new Diem(mx.X1, y)));
                foreach (var o in mx.Ong)
                {
                    if (o.HopThu != null)
                    {
                        double hr = TuongChanMaiDinhVi.HopRong / 2;
                        _to.Them(new DaTuyen("KT-ONGNUOC", new[] { new Diem(o.X - hr, o.Y - hr), new Diem(o.X + hr, o.Y - hr), new Diem(o.X + hr, o.Y + hr), new Diem(o.X - hr, o.Y + hr) }, true));
                    }
                    double r = Math.Max(o.DuongKinh / 2, 0.9 * _s);
                    _to.Them(new DuongTron("KT-ONGNUOC", new Diem(o.X, o.Y), r));
                    _to.Them(new DuongTron("KT-ONGNUOC", new Diem(o.X, o.Y), r * 0.45));
                }
                if (!mx.Giua) continue; // máng biên: ống ghi bằng đường dẫn như mẫu, độ dốc xem bảng
                // Mũi tên hướng chảy từ điểm phân thuỷ về ống gần nhất (trên tim máng).
                var px = mx.Ong.Select(o => o.X).OrderBy(x => x).ToList();
                bool ghi = false;
                foreach (var d in mx.DiemCao)
                    foreach (var p in px.Where(p => Math.Abs(p - d) > 1).OrderBy(p => Math.Abs(p - d)).Take(d > px[0] && d < px[px.Count - 1] ? 2 : 1))
                    {
                        double dai = Math.Abs(p - d), h = Math.Sign(p - d);
                        double l = Math.Min(dai * 0.55, 4000);
                        double x0 = d + h * Math.Min(dai * 0.2, 1000);
                        MuiTen("KT-ONGNUOC", new Diem2(x0, mx.Y), new Diem2(x0 + h * l, mx.Y));
                        if (!ghi && l > 9 * _s)
                        {
                            ghi = true;
                            double yc = mx.Y + mx.Rong / 2 + 1.2 * _s;
                            Them(new Chu { Lop = "KT-ONGNUOC", NoiDung = $"{mx.Ma} i={So(mx.DoDoc)}%", ViTri = new Diem(x0 + h * l / 2, yc), ChieuCao = Co(2.0) * _s, CanLe = CanLe.GiuaDuoi });
                        }
                    }
            }
        }

        private void VeDoc()
        {
            var mai = Mai;
            var tranh = mai.TamLaySang.Select(t => (t.X0 - 1500, t.X1 + 1500)).Concat(KT.MatCat.Where(m => m.CatNgang).Select(m => (m.ToaDo - 2500, m.ToaDo + 2500))).ToList();
            var xs = Luoi.TrucNgangChinh.Select(t => t.ToaDo).ToList();
            var oBuoc = Enumerable.Range(0, xs.Count - 1).Select(i => (xs[i] + xs[i + 1]) / 2).ToList();
            var tot = oBuoc.Where(x => !tranh.Any(t => x > t.Item1 && x < t.Item2)).ToList();
            if (tot.Count == 0) tot = oBuoc;
            var chon = new List<double>();
            foreach (var muc in new[] { 0.2, 0.8 }.Select(f => DaiNha * f))
            {
                var x = tot.OrderBy(v => Math.Abs(v - muc)).First();
                if (!chon.Contains(x)) chon.Add(x);
            }
            string doc = $"i={So(mai.DoDoc)}%";
            foreach (var m in mai.Mat)
            {
                double yThap = m.ThapOY0 ? m.Y0 : m.Y1, yCao = m.ThapOY0 ? m.Y1 : m.Y0;
                double w = m.Rong, h = Math.Sign(yThap - yCao);
                foreach (var x in chon)
                {
                    var tu = new Diem2(x, yCao + h * 0.3 * w); var den = new Diem2(x, yThap - h * 0.25 * w);
                    MuiTen("KT-MAI-DOC", tu, den);
                    Them(new Chu { Lop = "KT-CHU", NoiDung = doc, ViTri = D((tu + den) * 0.5 + new Diem2(-0.9 * _s, 0)), ChieuCao = Co(3.0) * _s, Goc = 90, CanLe = CanLe.GiuaDuoi });
                }
            }
        }

        private void VeKheNhiet()
        {
            foreach (var k in _m.KheNhiet)
                foreach (var x in new[] { k.X - k.BeRong / 2, k.X + k.BeRong / 2 })
                    _to.Them(new DuongThang("KT-KHENHIET", new Diem(x, Mai.YMin), new Diem(x, Mai.YMax)));
        }

        // ───────────────────────────── canopy, thang, ghi chú ─────────────────────────────

        private List<(Hop H, Diem2 N)> _canopy = new();
        private readonly List<(Diem A, Diem B)> _dan = new();

        private void VeCanopy()
        {
            var md = _c.MatDung;
            _canopy = PhuKienMau.Canopy(_m, _c).Select(c =>
            {
                var n = c.PhapTuyen; double x = c.Tam.X, y = c.Tam.Y, d = c.Dai / 2, vuon = c.Vuon;
                var h = Math.Abs(n.Y) > 0.5
                    ? new Hop(Math.Max(-BaoChe, x - d), n.Y < 0 ? -BaoChe - vuon : RongNha + BaoChe, Math.Min(DaiNha + BaoChe, x + d), n.Y < 0 ? -BaoChe : RongNha + BaoChe + vuon)
                    : new Hop(n.X < 0 ? -BaoChe - vuon : DaiNha + BaoChe, Math.Max(-BaoChe, y - d), n.X < 0 ? -BaoChe : DaiNha + BaoChe + vuon, Math.Min(RongNha + BaoChe, y + d));
                return (h, n);
            }).ToList();
            if (MatTien.Dung(_m, _c) is { } mt)
            {
                // Khung cổng nhìn từ trên: xà ngang che hai chân.
                double a = mt.Khung.S0, b = mt.Khung.S1, v = mt.Nho;
                _to.Them(new DaTuyen("KT-MD-KHUNG", DaGiac.TuHop(mt.Ra.Y != 0 ? new Hop(a, mt.Ra.Y < 0 ? -BaoChe - v : RongNha + BaoChe, b, mt.Ra.Y < 0 ? -BaoChe : RongNha + BaoChe + v)
                    : new Hop(mt.Ra.X < 0 ? -BaoChe - v : DaiNha + BaoChe, a, mt.Ra.X < 0 ? -BaoChe : DaiNha + BaoChe + v, b)), true));
            }
            foreach (var (h, n) in _canopy)
            {
                _to.Them(new DaTuyen("KT-CANOPY", DaGiac.TuHop(h), true));
                bool doc = Math.Abs(n.Y) > 0.5; double v = 120, buoc = Math.Max(400, 1.2 * _s);
                if (doc)
                {
                    double y0 = n.Y < 0 ? h.YMin + v : h.YMin, y1 = n.Y < 0 ? h.YMax : h.YMax - v, yv = n.Y < 0 ? y0 : y1;
                    _to.Them(new DuongThang("KT-CANOPY", new Diem(h.XMin, yv), new Diem(h.XMax, yv)));
                    for (double x = h.XMin + buoc; x < h.XMax - 1; x += buoc) _to.Them(new DuongThang("KT-CANOPY", new Diem(x, y0), new Diem(x, y1)));
                }
                else
                {
                    double x0 = n.X < 0 ? h.XMin + v : h.XMin, x1 = n.X < 0 ? h.XMax : h.XMax - v, xv = n.X < 0 ? x0 : x1;
                    _to.Them(new DuongThang("KT-CANOPY", new Diem(xv, h.YMin), new Diem(xv, h.YMax)));
                    for (double y = h.YMin + buoc; y < h.YMax - 1; y += buoc) _to.Them(new DuongThang("KT-CANOPY", new Diem(x0, y), new Diem(x1, y)));
                }
            }
        }

        private void VeThangLenMai()
        {
            if (PhuKienMau.ThangLenMai(_m, _c) is not { } t) return;
            double r = _c.MatDung.ThangRong / 2; const string L = PhuKienMau.LopThangMai;
            // Block: gốc ở mặt ngoài tường trên tim thang, trục Y ra ngoài nhà.
            PhuKienMau.ChenThangMai(_to, "MB", new Diem(t.X, t.PhiaDau ? -BaoChe : RongNha + BaoChe), k =>
            {
                foreach (var d in new[] { -r, r }) k.Add(new DuongThang(L, new Diem(d, -300), new Diem(d, 350)));
                k.Add(new DuongThang(L, new Diem(-r, 350), new Diem(r, 350)));
                foreach (var rr in new[] { r + 130, r + 80 }) k.Add(new CungTron(L, new Diem(0, 600), rr, 0, 180));
                foreach (var d in new[] { -r - 130, r + 130 }) k.Add(new DuongThang(L, new Diem(d, 350), new Diem(d, 600)));
            }, latY: t.PhiaDau);
        }

        /// <summary>Đường dẫn: mũi tên tại đích, gãy khúc ra đường ngang.</summary>
        private void Dan(Diem dich, Diem gay)
        {
            _to.Them(new DuongThang("KT-GHICHU", gay, dich));
            var u = (new Diem2(dich.X, dich.Y) - new Diem2(gay.X, gay.Y)).DonVi; var n = u.Xoay90; var d = new Diem2(dich.X, dich.Y);
            _to.Them(new ToMau("KT-GHICHU", new[] { d, d - u * (1.6 * _s) + n * (0.32 * _s), d - u * (1.6 * _s) - n * (0.32 * _s) }.Select(D), MauToMau.Dac));
            _dan.Add((gay, dich));
        }

        /// <summary>Ống thoát nước máng biên: từng nhóm ống có đường dẫn về một đường ngang chung, chữ ghi giữa đường ngang.</summary>
        private void VeGhiChuOng()
        {
            foreach (var mx in Mai.MangXoi.Where(m => !m.Giua && m.Ong.Count > 0))
            {
                bool duoi = mx.Y < RongNha / 2; double h = duoi ? -1 : 1;
                double mep = duoi ? -BaoChe : RongNha + BaoChe, yL = mep + h * (Nho(_s) + DenDuongOng) * _s;
                var ong = mx.Ong.OrderBy(o => o.X).ToList();
                int soNhom = Math.Max(1, (int)Math.Ceiling(ong.Count / 5.0));
                for (int g = 0; g < soNhom; g++)
                {
                    var nhom = ong.Skip(ong.Count * g / soNhom).Take(ong.Count * (g + 1) / soNhom - ong.Count * g / soNhom).ToList();
                    string nd = $"ỐNG THOÁT NƯỚC MÁI {nhom[0].VatLieu.ToUpperInvariant()}, D{nhom[0].DuongKinh:0}";
                    double w = (DoDacChu.ChieuRong(nd, _c.CoChu.GhiChu, false) + 1) * _s, giua = (nhom[0].X + nhom[nhom.Count - 1].X) / 2, xa = giua, xb = giua;
                    foreach (var o in nhom)
                    {
                        double x = o.X + (nhom.Count > 1 && o.X > giua ? -1 : 1) * Math.Min(4.5 * _s, 2500);
                        Dan(new Diem(o.X, o.Y), new Diem(x, yL));
                        xa = Math.Min(xa, x); xb = Math.Max(xb, x);
                    }
                    if (nhom.Count == 1) xb = Math.Max(xb, xa + w); else if (xb - xa < w) { xa = (xa + xb - w) / 2; xb = xa + w; }
                    _to.Them(new DuongThang("KT-GHICHU", new Diem(xa, yL), new Diem(xb, yL)));
                    _dan.Add((new Diem(xa, yL), new Diem(xb, yL)));
                    var tranh = KT.MatCat.Where(m => m.CatNgang).Select(m => m.ToaDo).Concat(Luoi.TrucNgang.Select(t => t.ToaDo)).ToList();
                    double xc = Enumerable.Range(0, 21).Select(k => xa + w / 2 + (xb - xa - w) * k / 20).OrderBy(x => tranh.Any(t => Math.Abs(t - x) < w / 2 + 0.5 * _s) ? 1 : 0).ThenBy(x => Math.Abs(x - (xa + xb) / 2)).First();
                    Them(new Chu { Lop = "KT-CHU", NoiDung = nd, ViTri = new Diem(xc, yL + h * ((duoi ? 0.6 : 0.35) * _c.CoChu.GhiChu + 0.6) * _s), ChieuCao = _c.CoChu.GhiChu * _s, CanLe = duoi ? CanLe.GiuaTren : CanLe.GiuaDuoi, KieuChu = "NX_GHICHU" });
                }
            }
        }

        private void VeGhiChuCanopy()
        {
            const string nd = "MÁI CANOPY"; double ch = _c.CoChu.GhiChu * _s, w = DoDacChu.ChieuRong(nd, _c.CoChu.GhiChu, false) * _s;
            foreach (var (h, n) in _canopy)
            {
                bool ngang = Math.Abs(n.Y) > 0.5;
                // Ghi ở một đầu canopy: mũi tên chỉ vào mép, vai ngang dưới chữ.
                var thu = new List<(Diem Dich, Diem Gay, Diem Vai)>();
                foreach (var lui in new[] { 0.5, 0.25, 0.75 })
                    foreach (int p in new[] { 1, -1 })
                    {
                        if (ngang)
                        {
                            double y = h.YMin + h.Cao * lui, x = p > 0 ? h.XMax : h.XMin;
                            thu.Add((new Diem(x, y), new Diem(x + p * 4 * _s, y), new Diem(x + p * (4 * _s + w), y)));
                        }
                        else
                        {
                            double x = h.XMin + h.Rong * lui, y = p > 0 ? h.YMin : h.YMax, yv = y - p * 6 * _s; int ra = n.X < 0 ? -1 : 1;
                            thu.Add((new Diem(x, y), new Diem(x, yv), new Diem(x + ra * w, yv)));
                        }
                    }
                if (ngang) // hai đầu đều vướng: ghi phía ngoài canopy, đường dẫn đi từ mép ngoài ra
                    foreach (var lui in new[] { 0.5, 0.3, 0.7, 0.15, 0.85 })
                        foreach (int p in new[] { 1, -1 })
                        {
                            double x = h.XMin + h.Rong * lui, y = n.Y < 0 ? h.YMin : h.YMax, yv = y + Math.Sign(n.Y) * (n.Y < 0 ? 6 : 2.5) * _s;
                            thu.Add((new Diem(x, y), new Diem(x, yv), new Diem(x + p * w, yv)));
                        }
                foreach (var (dich, gay, vai) in thu)
                {
                    var hop = new Hop(Math.Min(gay.X, vai.X), gay.Y - 0.3 * _s, Math.Max(gay.X, vai.X), gay.Y + 0.6 * _s + ch * 2);
                    if (_daDat.Any(o => o.Cat(hop)) || _canopy.Any(o => o.H.Cat(hop)) || _dan.Any(d => hop.CatDoan(d.A, d.B))) continue;
                    if (ngang && (hop.XMin < -BaoChe || hop.XMax > DaiNha + BaoChe)) continue;
                    Dan(dich, gay);
                    _to.Them(new DuongThang("KT-GHICHU", gay, vai));
                    Them(new Chu { Lop = "KT-CHU", NoiDung = nd, ViTri = new Diem((gay.X + vai.X) / 2, gay.Y + 0.6 * _s + 0.35 * ch), ChieuCao = ch, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_GHICHU" });
                    break;
                }
            }
        }

        // ───────────────────────────── lưới trục, đường cắt ─────────────────────────────

        private void VeLuoiTruc()
        {
            var mb = _c.MatBang; var hop = HopNha;
            double dl = mb.KhoangCachLop * _s, r = _c.DauTruc.BanKinh * _s, dD = D0(Phia.Duoi, _s) * _s, dT = D0(Phia.Trai, _s) * _s;
            var ngang = Luoi.TrucNgang; var doc = Luoi.TrucDoc;
            ChuoiKichThuoc(Phia.Duoi, new List<double> { hop.XMin, hop.XMax }.Concat(ngang.Select(t => t.ToaDo)).ToList(), hop.YMin - dD);
            ChuoiKichThuoc(Phia.Duoi, new List<double> { hop.XMin, hop.XMax }, hop.YMin - dD - dl, lop: "KT-DIM-TONG");
            ChuoiKichThuoc(Phia.Trai, new List<double> { hop.YMin, hop.YMax }.Concat(doc.Select(t => t.ToaDo)).ToList(), hop.XMin - dT);
            ChuoiKichThuoc(Phia.Trai, new List<double> { hop.YMin, hop.YMax }, hop.XMin - dT - dl, lop: "KT-DIM-TONG");
            double yD = hop.YMin - dD - dl - mb.KhoangCachDenDauTruc * _s - r, xT = hop.XMin - dT - dl - (mb.KhoangCachDenDauTruc + ThemDauTrucTrai) * _s - r;
            var nd = DatDauTruc(ngang, yD, -1, true); var dt = DatDauTruc(doc, xT, -1, false);
            for (int i = 0; i < ngang.Count; i++)
            {
                _to.Them(new DuongThang("KT-MD-TRUC", new Diem(ngang[i].ToaDo, nd[i] + r), new Diem(ngang[i].ToaDo, hop.YMax + mb.TrucVuotTren * _s)));
                VeVongTruc(new Diem(ngang[i].ToaDo, nd[i]), ngang[i].Ten, r);
            }
            for (int i = 0; i < doc.Count; i++)
            {
                _to.Them(new DuongThang("KT-MD-TRUC", new Diem(dt[i] + r, doc[i].ToaDo), new Diem(hop.XMax + mb.TrucVuotTren * _s, doc[i].ToaDo)));
                VeVongTruc(new Diem(dt[i], doc[i].ToaDo), doc[i].Ten, r, -90);
            }
        }

        /// <summary>Đường cắt A-A, B-B chạy suốt mái, hai đầu có tam giác đặc quay về hướng nhìn và tên mặt cắt; cùng vị trí với mặt bằng kiến trúc.</summary>
        private void VeKyHieuCat()
        {
            var hop = HopNha; double nho = Nho(_s) * _s, chCat = _c.CoChu.TyLe * _s;
            double yD = hop.YMin - nho - (DenDuongOng + DaiChuOng + DaiCat - 1.5) * _s, yT = hop.YMax + nho + (DenDuongOng + DaiChuOng + DaiCat - 1.5) * _s;
            double xT = hop.XMin - nho - (ChuBen + DaiCat - 3.5) * _s, xP = hop.XMax + nho + (ChuBen + DaiCat - 3.5) * _s;
            foreach (var mc in KT.MatCat)
            {
                var a = mc.CatNgang ? new Diem2(mc.ToaDo, yD) : new Diem2(xT, mc.ToaDo);
                var b = mc.CatNgang ? new Diem2(mc.ToaDo, yT) : new Diem2(xP, mc.ToaDo);
                var nhin = mc.CatNgang ? new Diem2(mc.HuongNhin, 0) : new Diem2(0, mc.HuongNhin);
                var u = (b - a).DonVi;
                _to.Them(new DuongThang("KT-CUA-KHUAT", D(a), D(b)));
                foreach (var (p, v) in new[] { (a, u), (b, u * -1) })
                {
                    _to.Them(new ToMau("KT-KYHIEU", new[] { p, p + v * (1.7 * _s), p + nhin * (4.2 * _s) }.Select(D), MauToMau.Dac));
                    Them(new Chu { Lop = "KT-KYHIEU", NoiDung = mc.Ten.Split('-')[0], ViTri = D(p + v * (1.8 * _s) - nhin * (2.4 * _s)), ChieuCao = chCat, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
                }
            }
        }

        // ───────────────────────────── bảng ─────────────────────────────

        protected override List<BangChuanBi> ChuanBiBang()
        {
            var mai = Mai;
            double W = _c.KhungTen.Rong;
            var tam = new ToGiay(new ToBanVe(), _c);
            var ds = new List<BangChuanBi>();

            var mx = new BangChuanBi { TieuDe = "MÁNG XỐI VÀ ỐNG THOÁT NƯỚC MƯA", CoHangTieuDe = true, Cot = new() { new(12, true), new(16, true), new(20, true), new(15, true), new(10, true), new(W - 73) } };
            mx.Hang.Add(new[] { "MÁNG", "TRỤC", "R x S (mm)", "THU (m²)", "ỐNG", "CĂN CỨ SỐ ỐNG" });
            foreach (var m in mai.MangXoi)
                mx.Hang.Add(new[] { m.Ma, (m.Giua ? "giữa " : "biên ") + m.Truc, m.KichThuoc, So(m.DienTichThu, "0"), m.Ong.Count.ToString(), m.CanCu });
            ds.Add(mx);

            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            var dong = new List<string>
            {
                $"Mái {BoTriKienTruc.TenDang(mai.Dang)}, độ dốc i = {So(mai.DoDoc)}%; " + (mai.ChanMai is { } cm ? $"{ChuChanMai.Dinh(cm)} chạy bốn mặt nhà, máng xối nằm phía trong tường" : $"mái vươn {mai.VuonMai:0} mm (dọc nhà), {mai.VuonMaiHoi:0} mm (đầu hồi)") + (mai.DiemMai == KieuDiemMai.Seno ? $"; tường sênô cao {mai.CaoSeno:0} mm." : "."),
                "Cấu tạo mái từ trên xuống: " + string.Join("; ", mai.LopMai) + ".",
                $"Máng xối: {string.Join("; ", mai.MangXoi.Select(m => m.VatLieu).Distinct())}; đáy máng dốc {So(mai.MangXoi.Select(m => m.DoDoc).DefaultIfEmpty(0.5).First())}% về ống.{(mai.MangXoi.Any(m => m.Giua) ? " Mũi tên chỉ hướng nước chảy trong máng." : "")}",
                $"Ống thoát nước mưa: {mai.Ong.Count} ống {mai.Ong.Select(o => $"{o.VatLieu} D{o.DuongKinh:0}").FirstOrDefault()}, bám theo cột tại các trục ghi trên mặt bằng. {_m.QuyTacKienTruc.MangXoi.Nguon}",
            };
            if (mai.CuaTroi.Count > 0) dong.Add($"{(mai.CuaTroi[0].Loai == LoaiThongGioMai.NocGio ? $"Nóc gió họng rộng {mai.CuaTroi[0].Rong:0}, mái nóc rộng {mai.CuaTroi[0].Rong + 2 * mai.CuaTroi[0].Vuon:0}, cao hơn mái chính {mai.CuaTroi[0].Cao:0}{(mai.CuaTroi[0].X0 > 1 && Luoi.TrucNgang.All(t => Math.Abs(t.ToaDo - mai.CuaTroi[0].X0) > 1) ? $", đầu nóc gió cách trục đầu hồi {mai.CuaTroi[0].X0:0}" : "")}" : $"Cửa trời rộng {mai.CuaTroi[0].Rong:0}, cao lá chớp {mai.CuaTroi[0].Cao:0}")}, đỉnh {CaoDo(mai.CuaTroi.Max(c => c.ZDinh))}.");
            if (mai.TamLaySang.Count > 0) dong.Add($"Tấm lấy sáng (ô gạch chéo): {mai.VatLieuTamLaySang}; {mai.TamLaySang.Count} tấm, {So(mai.TyLeLaySangThucTe, "0.0")}% diện tích mái.");
            dong.Add("Cao độ: " + string.Join("; ", mai.CaoDo.Where(c => c.Ten != TenCaoDo.San).Select(c => $"{_m.CongTrinh.ChuTheoNha(c.Ten.ToLowerInvariant())} {CaoDo(c.CaoDo)}")) + ".");
            int i = 0;
            foreach (var d in dong) gc.Hang.Add(new[] { (++i).ToString(), d });
            ds.Add(gc);
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b == gc ? 5.5 : 7);
            return ds;
        }

        private static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
    }
}
