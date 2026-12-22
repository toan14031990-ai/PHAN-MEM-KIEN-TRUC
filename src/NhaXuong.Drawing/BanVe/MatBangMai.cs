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
    /// <summary>Tờ "MẶT BẰNG MÁI": mép mái, nóc, hướng dốc + độ dốc, máng xối, ống thoát nước mưa và mũi tên hướng chảy,
    /// cửa trời, tấm lấy sáng, ký hiệu mặt cắt (cùng vị trí với mặt bằng kiến trúc), kích thước theo trục.</summary>
    public sealed class MatBangMai : MatBangCoSo
    {
        public const string TenBanVe = "MẶT BẰNG MÁI";

        public MatBangMai(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null) : base(m, c, tc) { }

        private MoHinhKienTruc KT => _m.KienTruc;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        protected override string TieuDeTo => TenBanVe;
        protected override string KyHieuTo() => _tc.KyHieu ?? "";
        protected override Hop HopNha => new(Mai.XMin, Mai.YMin, Mai.XMax, Mai.YMax);
        private const double DaiKyHieu = 14;

        protected override double Chan(Phia phia, double s) =>
            _c.KichThuoc.KhoangCachDenNha + 2 * _c.KichThuoc.KhoangCachLop + _c.DauTruc.KhoangCachDenKichThuoc + 2 * _c.DauTruc.BanKinh + 2 + DaiKyHieu;

        private static Diem D(Diem2 p) => new(p.X, p.Y);
        private static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        protected override void VeNoiDung()
        {
            var mai = Mai;
            double bc = BaoChe, L = DaiNha, B = RongNha;
            // Mép mái và đường bao tường phía dưới (nét đứt).
            _to.Them(new DaTuyen("KT-MAI", new[] { new Diem(mai.XMin, mai.YMin), new Diem(mai.XMax, mai.YMin), new Diem(mai.XMax, mai.YMax), new Diem(mai.XMin, mai.YMax) }, true));
            _to.Them(new DaTuyen("KT-TUONG-TREN", new[] { new Diem(-bc, -bc), new Diem(L + bc, -bc), new Diem(L + bc, B + bc), new Diem(-bc, B + bc) }, true));
            // Nóc, chỗ gãy, bậc răng cưa.
            var gay = mai.Mat.SelectMany(m => new[] { m.Y0, m.Y1 }).Where(y => y > mai.YMin + 1 && y < mai.YMax - 1).Distinct().ToList();
            foreach (var y in gay) _to.Them(new DuongThang("KT-MAI", new Diem(mai.XMin, y), new Diem(mai.XMax, y)));
            if (mai.DiemMai == KieuDiemMai.Seno)
                foreach (var y in new[] { -bc + mai.DaySeno, B + bc - mai.DaySeno })
                    _to.Them(new DuongThang("KT-MAI", new Diem(-bc, y), new Diem(L + bc, y)));

            VeSongTon();
            VeLaySang();
            VeCuaTroi();
            VeMangVaOng();
            VeDoc();
            VeLuoiTruc();
            VeKyHieuCat();
            VeKheNhiet();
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
                var vung = new List<Diem> { new(mai.XMin, m.Y0), new(mai.XMax, m.Y0), new(mai.XMax, m.Y1), new(mai.XMin, m.Y1) };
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
                _to.Them(new ToMau("KT-LAYSANG", b, MauToMau.GachCheo) { TyLeMau = 0.8 * _s });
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
                string ten = c.Loai == LoaiThongGioMai.CuaTroi ? "CỬA TRỜI" : "MÁI THÔNG GIÓ";
                Them(new Chu { Lop = "KT-CUATROI", NoiDung = $"{ten} {c.Rong:0}x{c.Cao:0}", ViTri = new Diem(x, c.YTim), ChieuCao = 2.0 * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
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
                    _to.Them(new DuongThang("KT-MANGXOI", new Diem(mx.X0, y), new Diem(mx.X1, y)));
                foreach (var o in mx.Ong)
                {
                    double r = Math.Max(o.DuongKinh / 2, 0.9 * _s);
                    _to.Them(new DuongTron("KT-ONGNUOC", new Diem(o.X, o.Y), r));
                    _to.Them(new DuongTron("KT-ONGNUOC", new Diem(o.X, o.Y), r * 0.45));
                }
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
                            double yc = mx.Y + (mx.Y < RongNha / 2 ? -1 : 1) * (mx.Rong / 2 + 1.2 * _s);
                            if (mx.Giua) yc = mx.Y + mx.Rong / 2 + 1.2 * _s;
                            Them(new Chu { Lop = "KT-ONGNUOC", NoiDung = $"{mx.Ma} i={So(mx.DoDoc)}%", ViTri = new Diem(x0 + h * l / 2, yc), ChieuCao = 2.0 * _s, CanLe = mx.Y < RongNha / 2 && !mx.Giua ? CanLe.GiuaTren : CanLe.GiuaDuoi });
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
                    Them(new Chu { Lop = "KT-MAI-DOC", NoiDung = doc, ViTri = D((tu + den) * 0.5 + new Diem2(-0.9 * _s, 0)), ChieuCao = 3.0 * _s, Goc = 90, CanLe = CanLe.GiuaDuoi });
                }
            }
        }

        private void VeKheNhiet()
        {
            foreach (var k in _m.KheNhiet)
                foreach (var x in new[] { k.X - k.BeRong / 2, k.X + k.BeRong / 2 })
                    _to.Them(new DuongThang("KT-KHENHIET", new Diem(x, Mai.YMin), new Diem(x, Mai.YMax)));
        }

        private double _tamDuoi, _tamTren, _tamTrai, _tamPhai;

        private void VeLuoiTruc()
        {
            var kt = _c.KichThuoc;
            var hop = HopNha;
            double d0 = kt.KhoangCachDenNha * _s, dl = kt.KhoangCachLop * _s;
            var ngang = Luoi.TrucNgang; var doc = Luoi.TrucDoc;
            var n2 = ngang.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList();
            var d2 = doc.Where(t => !t.LaTrucPhu).Select(t => t.ToaDo).ToList();
            var ctX = new List<double> { hop.XMin, hop.XMax }.Concat(ngang.Select(t => t.ToaDo)).ToList();
            var ctY = new List<double> { hop.YMin, hop.YMax }.Concat(doc.Select(t => t.ToaDo)).Concat(Mai.Noc).ToList();
            ChuoiKichThuoc(Phia.Duoi, ctX, hop.YMin - d0);
            ChuoiKichThuoc(Phia.Duoi, n2, hop.YMin - d0 - dl);
            ChuoiKichThuoc(Phia.Duoi, new List<double> { hop.XMin, hop.XMax }, hop.YMin - d0 - 2 * dl);
            ChuoiKichThuoc(Phia.Tren, ctX, hop.YMax + d0);
            ChuoiKichThuoc(Phia.Tren, n2, hop.YMax + d0 + dl);
            ChuoiKichThuoc(Phia.Tren, new List<double> { n2.First(), n2.Last() }, hop.YMax + d0 + 2 * dl);
            ChuoiKichThuoc(Phia.Trai, ctY, hop.XMin - d0);
            ChuoiKichThuoc(Phia.Trai, d2, hop.XMin - d0 - dl);
            ChuoiKichThuoc(Phia.Trai, new List<double> { hop.YMin, hop.YMax }, hop.XMin - d0 - 2 * dl);
            ChuoiKichThuoc(Phia.Phai, ctY, hop.XMax + d0);
            ChuoiKichThuoc(Phia.Phai, d2, hop.XMax + d0 + dl);
            ChuoiKichThuoc(Phia.Phai, new List<double> { d2.First(), d2.Last() }, hop.XMax + d0 + 2 * dl);
            double r = _c.DauTruc.BanKinh * _s, gap = _c.DauTruc.KhoangCachDenKichThuoc * _s;
            _tamDuoi = hop.YMin - d0 - 2 * dl - gap - r; _tamTren = hop.YMax + d0 + 2 * dl + gap + r;
            _tamTrai = hop.XMin - d0 - 2 * dl - gap - r; _tamPhai = hop.XMax + d0 + 2 * dl + gap + r;
            var nd = DatDauTruc(ngang, _tamDuoi, -1, true); var nt = DatDauTruc(ngang, _tamTren, 1, true);
            var dt = DatDauTruc(doc, _tamTrai, -1, false); var dp = DatDauTruc(doc, _tamPhai, 1, false);
            for (int i = 0; i < ngang.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(ngang[i].ToaDo, nd[i] + r), new Diem(ngang[i].ToaDo, nt[i] - r)));
                VeVongTruc(new Diem(ngang[i].ToaDo, nd[i]), ngang[i].Ten, r);
                VeVongTruc(new Diem(ngang[i].ToaDo, nt[i]), ngang[i].Ten, r, 180);
            }
            for (int i = 0; i < doc.Count; i++)
            {
                _to.Them(new DuongThang("KT-TRUC", new Diem(dt[i] + r, doc[i].ToaDo), new Diem(dp[i] - r, doc[i].ToaDo)));
                VeVongTruc(new Diem(dt[i], doc[i].ToaDo), doc[i].Ten, r, -90);
                VeVongTruc(new Diem(dp[i], doc[i].ToaDo), doc[i].Ten, r, 90);
            }
        }

        /// <summary>Ký hiệu mặt cắt 1-1, 2-2: cùng toạ độ, hướng nhìn và cách vẽ với mặt bằng kiến trúc.</summary>
        private void VeKyHieuCat()
        {
            double r = _c.DauTruc.BanKinh * _s, g = 2 * _s;
            double yD = _tamDuoi - r - g, yT = _tamTren + r + g, xT = _tamTrai - r - g, xP = _tamPhai + r + g;
            double chCat = _c.CoChu.TyLe * _s;
            foreach (var mc in KT.MatCat)
            {
                var dau = mc.CatNgang
                    ? new[] { (P: new Diem2(mc.ToaDo, yD), U: new Diem2(0, -1)), (P: new Diem2(mc.ToaDo, yT), U: new Diem2(0, 1)) }
                    : new[] { (P: new Diem2(xT, mc.ToaDo), U: new Diem2(-1, 0)), (P: new Diem2(xP, mc.ToaDo), U: new Diem2(1, 0)) };
                var nhin = mc.CatNgang ? new Diem2(mc.HuongNhin, 0) : new Diem2(0, mc.HuongNhin);
                string ten = mc.Ten.Split('-')[0];
                foreach (var (p, u) in dau)
                {
                    var q = p + u * (6 * _s);
                    _to.Them(new DuongThang("KT-KYHIEU", D(p), D(q)));
                    var m = q - u * (1.0 * _s);
                    MuiTen("KT-KYHIEU", m, m + nhin * (3.5 * _s));
                    Them(new Chu { Lop = "KT-KYHIEU", NoiDung = ten, ViTri = D(q - u * (2.6 * _s) - nhin * (1.6 * _s)), ChieuCao = chCat, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE" });
                }
                // Đường cắt nét mảnh qua mái.
                if (mc.CatNgang) _to.Them(new DuongThang("KT-CUA-KHUAT", new Diem(mc.ToaDo, Mai.YMin), new Diem(mc.ToaDo, Mai.YMax)));
                else _to.Them(new DuongThang("KT-CUA-KHUAT", new Diem(Mai.XMin, mc.ToaDo), new Diem(Mai.XMax, mc.ToaDo)));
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
                mx.Hang.Add(new[] { m.Ma, (m.Giua ? "giữa " : "biên ") + m.Truc, $"{m.Rong:0}x{m.Sau:0}", So(m.DienTichThu, "0"), m.Ong.Count.ToString(), m.CanCu });
            ds.Add(mx);

            var gc = new BangChuanBi { TieuDe = "GHI CHÚ", Cot = new() { new(8, true), new(W - 8) } };
            var dong = new List<string>
            {
                $"Mái {BoTriKienTruc.TenDang(mai.Dang)}, độ dốc i = {So(mai.DoDoc)}%; mái vươn {mai.VuonMai:0} mm (dọc nhà), {mai.VuonMaiHoi:0} mm (đầu hồi)" + (mai.DiemMai == KieuDiemMai.Seno ? $"; tường sênô cao {mai.CaoSeno:0} mm." : "."),
                "Cấu tạo mái từ trên xuống: " + string.Join("; ", mai.LopMai) + ".",
                $"Máng xối: {string.Join("; ", mai.MangXoi.Select(m => m.VatLieu).Distinct())}; đáy máng dốc {So(mai.MangXoi.Select(m => m.DoDoc).DefaultIfEmpty(0.5).First())}% về ống. Mũi tên chỉ hướng nước chảy trong máng.",
                $"Ống thoát nước mưa: {mai.Ong.Count} ống {mai.Ong.Select(o => $"{o.VatLieu} D{o.DuongKinh:0}").FirstOrDefault()}, bám theo cột tại các trục ghi trên mặt bằng. {_m.QuyTacKienTruc.MangXoi.Nguon}",
            };
            if (mai.CuaTroi.Count > 0) dong.Add($"Cửa trời rộng {mai.CuaTroi[0].Rong:0}, cao lá chớp {mai.CuaTroi[0].Cao:0}, đỉnh {CaoDo(mai.CuaTroi.Max(c => c.ZDinh))}.");
            if (mai.TamLaySang.Count > 0) dong.Add($"Tấm lấy sáng (ô gạch chéo): {mai.VatLieuTamLaySang}; {mai.TamLaySang.Count} tấm, {So(mai.TyLeLaySangThucTe, "0.0")}% diện tích mái.");
            dong.Add("Cao độ: " + string.Join("; ", mai.CaoDo.Where(c => c.Ten != TenCaoDo.San).Select(c => $"{c.Ten.ToLowerInvariant()} {CaoDo(c.CaoDo)}")) + ".");
            int i = 0;
            foreach (var d in dong) gc.Hang.Add(new[] { (++i).ToString(), d });
            ds.Add(gc);
            foreach (var b in ds) b.Cao = tam.DoCaoBang(b.Cot, b.Hang, b == gc ? 5.5 : 7);
            return ds;
        }

        private static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
    }
}
