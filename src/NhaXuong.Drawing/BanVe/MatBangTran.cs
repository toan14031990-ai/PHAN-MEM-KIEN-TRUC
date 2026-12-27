using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Khung nhìn "MẶT BẰNG TRẦN, ĐÈN": mỗi cụm phòng gần nhau trên một tầng một hình, có trục, lưới tấm trần đúng chỗ,
    /// đèn, tên phòng kèm ký hiệu trần, cao trần, số đèn và độ rọi. Khu sản xuất vẽ riêng cả tầng, kèm kích thước hàng đèn.
    /// Tầng giống hệt nhau vẽ một lần.</summary>
    public sealed class MatBangTran
    {
        public const string TenBanVe = "MẶT BẰNG TRẦN, ĐÈN";
        public const string TenDenXuong = "MẶT BẰNG ĐÈN KHU SẢN XUẤT";
        public const string LopLuoi = "KT-TRAN", LopDen = "KT-DEN";
        /// <summary>Hai phòng cách nhau không quá chừng này thì chung một hình (phòng hai bên buồng thang vẫn chung).</summary>
        private const double GomCach = 3500;
        private const double LeKt = 34, DayTen = 30, DuoiHinh = 14;

        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;
        private readonly ThuVienCua _tv;

        public MatBangTran(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null, ThuVienCua? tv = null)
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang { KhungNhin = true }; _tv = tv ?? ThuVienCua.MacDinh();
        }

        private MoHinhKienTruc KT => _m.KienTruc;

        public sealed class CumTran
        {
            public List<TranDinhVi> Tran { get; } = new();
            public List<KhuDenDinhVi> Khu { get; } = new();
            public KhuDenDinhVi? Xuong => Khu.FirstOrDefault(k => !k.LaThang);
            public List<int> Tang { get; } = new();
            public Hop Hop { get; set; }
        }

        public List<CumTran> CacCum()
        {
            var kq = new List<CumTran>();
            void Nhan(List<TranDinhVi> tran, List<KhuDenDinhVi> khu, int tang)
            {
                var hop = tran.Select(p => new Hop(p.X0, p.Y0, p.X1, p.Y1)).Concat(khu.Select(p => new Hop(p.X0, p.Y0, p.X1, p.Y1))).ToList();
                var c = new CumTran { Hop = new Hop(hop.Min(p => p.XMin) - 350, hop.Min(p => p.YMin) - 350, hop.Max(p => p.XMax) + 350, hop.Max(p => p.YMax) + 350) };
                var giong = kq.FirstOrDefault(k => k.Tran.Count == tran.Count && k.Khu.Count == khu.Count && tran.All(p => k.Tran.Any(q => Giong(p, q))) && khu.All(p => k.Khu.Any(q => Giong(p, q)))
                    && CungCua(k.Tang[0], tang, k.Hop));
                if (giong != null) { giong.Tang.Add(tang); return; }
                c.Tran.AddRange(tran); c.Khu.AddRange(khu); c.Tang.Add(tang);
                kq.Add(c);
            }
            foreach (int tang in KT.Tran.Select(t => t.Tang).Concat(KT.KhuDen.Select(k => k.Tang)).Distinct().OrderBy(t => t))
            {
                // Có khu sản xuất: khu đó và các buồng thang của xưởng một hình riêng; thang văn phòng đi với trần văn phòng.
                var khu = KT.KhuDen.Where(k => k.Tang == tang).ToList();
                bool coXuong = khu.Any(k => !k.LaThang);
                var rieng = coXuong ? khu.Where(k => !k.TrongVanPhong).ToList() : new List<KhuDenDinhVi>();
                var con = KT.Tran.Where(t => t.Tang == tang).Select(t => (T: (TranDinhVi?)t, K: (KhuDenDinhVi?)null, H: new Hop(t.X0, t.Y0, t.X1, t.Y1)))
                    .Concat(khu.Except(rieng).Select(k => (T: (TranDinhVi?)null, K: (KhuDenDinhVi?)k, H: new Hop(k.X0, k.Y0, k.X1, k.Y1)))).ToList();
                while (con.Count > 0)
                {
                    var cum = con.Take(1).ToList(); con.RemoveAt(0);
                    for (bool them = true; them;)
                    {
                        them = false;
                        foreach (var p in con.ToList())
                            if (cum.Any(q => p.H.XMin <= q.H.XMax + GomCach && p.H.XMax >= q.H.XMin - GomCach && p.H.YMin <= q.H.YMax + GomCach && p.H.YMax >= q.H.YMin - GomCach)) { cum.Add(p); con.Remove(p); them = true; }
                    }
                    Nhan(cum.Where(x => x.T != null).Select(x => x.T!).ToList(), cum.Where(x => x.K != null).Select(x => x.K!).ToList(), tang);
                }
                if (rieng.Count > 0) Nhan(new List<TranDinhVi>(), rieng, tang);
            }
            return kq;
        }

        private static bool Giong(TranDinhVi a, TranDinhVi b) =>
            a.Loai == b.Loai && a.Phong.Ten == b.Phong.Ten && a.Cao == b.Cao && Math.Abs(a.LuxDat - b.LuxDat) < 1 && Math.Abs(a.X0 - b.X0) < 1 && Math.Abs(a.X1 - b.X1) < 1 && Math.Abs(a.Y0 - b.Y0) < 1 && Math.Abs(a.Y1 - b.Y1) < 1
            && a.MauDen?.Ma == b.MauDen?.Ma && a.Den.SequenceEqual(b.Den);

        private static bool Giong(KhuDenDinhVi a, KhuDenDinhVi b) =>
            a.Ma == b.Ma && a.MauDen?.Ma == b.MauDen?.Ma && Math.Abs(a.CaoTreo - b.CaoTreo) < 1 && Math.Abs(a.LuxDat - b.LuxDat) < 1 && Math.Abs(a.DienTich - b.DienTich) < 0.1
            && a.X0 == b.X0 && a.Y0 == b.Y0 && a.X1 == b.X1 && a.Y1 == b.Y1 && a.Den.Select(d => (d.X, d.Y)).SequenceEqual(b.Den.Select(d => (d.X, d.Y)));

        /// <summary>Hai tầng có cửa cùng chỗ trong hộp h (mặt bằng nền giống nhau).</summary>
        private bool CungCua(int t1, int t2, Hop h)
        {
            List<(double, double, double)> Ds(int t) => KT.Cua.Where(c => c.Tang == t && c.CatTuong(KT.CaoMatPhangCat) && c.Tam.X > h.XMin && c.Tam.X < h.XMax && c.Tam.Y > h.YMin && c.Tam.Y < h.YMax)
                .Select(c => (Math.Round(c.Tam.X), Math.Round(c.Tam.Y), Math.Round(c.Rong))).OrderBy(x => x).ToList();
            return Ds(t1).SequenceEqual(Ds(t2));
        }

        public List<ToBanVe> TaoTatCa()
        {
            var cum = CacCum();
            return cum.Select((c, i) =>
            {
                string tang = "TẦNG " + string.Join(", ", c.Tang);
                if (c.Xuong != null) return Tao(c, _m.KienTruc.NhieuTang == null ? TenDenXuong : $"{TenDenXuong} {tang}");
                bool Cung(CumTran k) => k.Xuong == null && k.Tang[0] == c.Tang[0];
                return Tao(c, $"{TenBanVe} {tang}" + (cum.Count(Cung) > 1 ? $" – KHU {cum.Take(i + 1).Count(Cung)}" : ""));
            }).ToList();
        }

        private static string So(double v, string dang = "0") => v.ToString(dang, CultureInfo.InvariantCulture).Replace('.', ',');

        public ToBanVe Tao(CumTran cum, string ten)
        {
            var vua = _tc.VuaKhungNhin ?? ((_, _) => true);
            var h = cum.Hop;
            double duoi = DuoiHinh + DayTen + 5 * _c.CoChu.GhiChu * DoDacChu.BuocDongBang;
            int s = 0;
            ToBanVe? to = null;
            foreach (int t in new[] { 50, 75, 100, 125, 150, 200, 250, 300, 400, 500 })
            {
                s = _c.Quy(t);
                if (!vua(h.Rong / s + 2 * LeKt, h.Cao / s + 2 * LeKt + duoi)) continue;
                // Ghi chú, đầu trục thật có thể cao hơn dự tính: đo lại hình đã vẽ, còn tràn thì sang tỷ lệ kế tiếp.
                to = Dung(cum, ten, s, duoi);
                if (vua(to.RongGiay, to.CaoGiay)) return to;
            }
            return to ?? Dung(cum, ten, s, duoi);
        }

        private ToBanVe Dung(CumTran cum, string ten, int s, double duoi)
        {
            var h = cum.Hop;
            var to = new ToBanVe
            {
                Ten = ten, KhoGiay = _tc.KhoGiay, TyLe = s, RongGiay = h.Rong / s + 2 * LeKt, CaoGiay = h.Cao / s + 2 * LeKt + duoi, HeSoGiay = _c.HeSoGiay,
                GocGiay = new Diem(h.XMin - LeKt * s, h.YMin - (LeKt + duoi) * s),
            };
            var g = new ToGiay(to, _c);
            int tang = cum.Tang[0]; to.LaMatBang(tang);
            var nen = new ChiTietWc(_m, _c, _tc, _tv);

            foreach (var t in cum.Tran) VeTranPhong(to, t, s);
            foreach (var k in cum.Khu) VeKhu(to, k, gonThang: cum.Xuong != null, s);
            nen.VeTuongCua(to, h, tang, coMa: false);
            foreach (var c in _m.Cot.Where(c => c.X > h.XMin && c.X < h.XMax && c.Y > h.YMin && c.Y < h.YMax))
                to.Them(new ToMau("KT-COT", Chu4(c.X, c.Y, c.KichThuocX, c.KichThuocY), MauToMau.Dac));

            VeTrucKichThuoc(to, cum, s);

            double xm = to.RongGiay / 2, yt = duoi - DuoiHinh + 4;
            g.TenHinh(ten, "TỶ LỆ 1:" + to.TyLeIn, xm, yt, _c.CoChu.TenBanVe, _c.CoChu.TyLe, MatBangCoSo.NhomTieuDeHinh);
            to.ViTriTieuDe = new Diem(xm, yt);
            double yg = duoi - DuoiHinh - 14;
            foreach (var d in GhiChu(cum).SelectMany(d => ToGiay.NgatDong(d, Math.Max(150, to.RongGiay - 6), _c.CoChu.GhiChu)))
            {
                g.Chu(d, 2, yg, _c.CoChu.GhiChu, CanLe.TraiTren, d.StartsWith("GHI CHÚ", StringComparison.Ordinal) ? "NX_TIEUDE" : "NX_CHU", VaiTroChu.Thuong, "KT-CHU");
                yg -= _c.CoChu.GhiChu * DoDacChu.BuocDongBang;
            }
            PhamViNoiDung.ThuGon(to);
            return to;
        }

        private IEnumerable<string> GhiChu(CumTran cum)
        {
            yield return "GHI CHÚ:";
            if (cum.Tran.Count > 0) yield return "- Trần: " + string.Join("; ", cum.Tran.Select(t => t.Loai).Distinct().OrderBy(l => l).Select(l => $"{TranDinhVi.KyHieu(l)} {MoTa(l)}")) + ".";
            var den = cum.Tran.Select(t => t.MauDen).Concat(cum.Khu.Select(k => k.MauDen)).Where(d => d != null).GroupBy(d => d!.Ma).Select(d => d.First()!).OrderBy(d => d.Ma.Length).ThenBy(d => d.Ma).ToList();
            if (den.Count > 0)
            {
                yield return "- Đèn: " + string.Join("; ", den.Select(d => $"{d.Ma} {d.MoTa().Substring(4)}")) + ".";
                yield return $"- Số lux ghi trên hình là độ rọi trung bình tính được, không thấp hơn mức của {_m.QuyTacKienTruc.Tran.NguonDoRoi}. Xem bảng thống kê trần, đèn.";
            }
            if (cum.Xuong is { } x)
                yield return $"- Đèn khu sản xuất treo giữa hai khung, cao {So(x.CaoTreo)} mm tính từ mặt sàn tới đáy đèn{(x.Den.Max(d => d.Z) > x.Den.Min(d => d.Z) + 1 ? " ở chỗ thấp nhất, theo dốc mái" : "")}, không thấp hơn đáy {(_m.KienTruc.NhieuTang is { } nt && x.Tang < nt.SoTang ? "dầm phụ" : "kèo")}. Tránh máy, đường ống, đầu sprinkler khi lắp.";
            if (cum.Khu.Any(k => k.LaThang))
                yield return "- Đèn buồng thang gắn dưới bản chiếu nghỉ, chiếu tới phía trên" + (cum.Khu.Any(k => k.Den.Any(d => d.GanTuong)) ? $"; chỗ không có bản phía trên gắn tường cao {So(_m.QuyTacKienTruc.Tran.CaoDenTuongThang)} mm" : "") + ". Nhiều đèn cùng vị trí ở các chiếu khác nhau vẽ một ký hiệu.";
            if (cum.Tran.Count > 0) yield return "- Cao trần tính từ mặt sàn hoàn thiện từng tầng. Miệng gió, đầu báo cháy, sprinkler theo hồ sơ hệ thống kỹ thuật, đặt vào giữa ô tấm, tránh đèn.";
        }

        public static string MoTa(LoaiTran l) => l switch
        {
            LoaiTran.ThachCaoTha => "tấm thạch cao thả 600×600 dày 9 mm, khung xương nổi",
            LoaiTran.ThachCaoChim => "tấm thạch cao dày 9 mm khung xương chìm, bả matít, sơn nước 1 lót 2 phủ",
            LoaiTran.Panel => "tấm panel hai mặt tôn dày 50 mm, rộng 1150 mm, treo ty và thanh T nhôm",
            LoaiTran.ChongAmTha => "tấm thạch cao chống ẩm thả 600×600 dày 9 mm, khung xương nổi mạ kẽm",
            LoaiTran.ChongAmChim => "tấm thạch cao chống ẩm dày 9 mm khung xương chìm, bả matít chịu ẩm, sơn nước 1 lót 2 phủ",
            _ => "",
        };

        private static Diem[] Chu4(double x, double y, double w, double h) =>
            new[] { new Diem(x - w / 2, y - h / 2), new Diem(x + w / 2, y - h / 2), new Diem(x + w / 2, y + h / 2), new Diem(x - w / 2, y + h / 2) };

        /// <summary>Trục nhà đi qua cụm, kích thước giữa các trục ở phía dưới và bên trái.</summary>
        private void VeTrucKichThuoc(ToBanVe to, CumTran cum, double s)
        {
            var h = cum.Hop;
            var vp = KT.VungVanPhong is { NgoaiXuong: true } v && cum.Xuong == null ? v : null;
            List<Truc> Loc(IEnumerable<Truc> xuong, IEnumerable<Truc>? them, double a, double b) =>
                xuong.Concat(them ?? Enumerable.Empty<Truc>()).Where(t => t.ToaDo > a - 250 && t.ToaDo < b + 250).GroupBy(t => t.Ten).Select(g => g.First()).OrderBy(t => t.ToaDo).ToList();
            var ngang = Loc(_m.LuoiTruc.TrucNgang, vp?.TrucNgang, h.XMin, h.XMax);
            var doc = Loc(_m.LuoiTruc.TrucDoc, vp?.TrucDoc, h.YMin, h.YMax);
            double r = _c.DauTruc.BanKinh * s, d1 = 8 * s, d2 = d1 + 7 * s, noi = _c.DauTruc.DoanNoi * s;
            var nen = new ChiTietWc(_m, _c, _tc, _tv);
            double yT = h.YMin - d2 - 4 * s - r, xT = h.XMin - d2 - 4 * s - r;
            var mx = ngang.Select(t => t.ToaDo).ToList(); var my = doc.Select(t => t.ToaDo).ToList();
            if (mx.Count > 1) { nen.Chuoi(to, mx, true, h.YMin - d1, h.YMin - 2 * s, s); if (mx.Count > 2) nen.Chuoi(to, new List<double> { mx[0], mx[mx.Count - 1] }, true, h.YMin - d2, h.YMin - 2 * s, s); }
            if (my.Count > 1) { nen.Chuoi(to, my, false, h.XMin - d1, h.XMin - 2 * s, s); if (my.Count > 2) nen.Chuoi(to, new List<double> { my[0], my[my.Count - 1] }, false, h.XMin - d2, h.XMin - 2 * s, s); }
            // Đường trục ngắt ở chỗ có chữ.
            double caoKt = _c.CoChu.KichThuoc * s;
            var chu = to.ThucThe.OfType<Chu>().Select(DoDacChu.HopBao).Concat(to.ThucThe.OfType<KichThuocThang>().Select(k => DoDacChu.HopChuKichThuoc(k, caoKt))).Select(o => o.No(0.3 * s)).ToList();
            void DuongTruc(Diem a, Diem b, bool dung)
            {
                var lo = chu.Where(o => dung ? a.X > o.XMin && a.X < o.XMax : a.Y > o.YMin && a.Y < o.YMax).Select(o => dung ? (o.YMin - a.Y, o.YMax - a.Y) : (o.XMin - a.X, o.XMax - a.X));
                foreach (var (p, q) in TuongDinhVi.CacDoanDac(dung ? b.Y - a.Y : b.X - a.X, lo))
                    to.Them(new DuongThang("KT-TRUC", dung ? new Diem(a.X, a.Y + p) : new Diem(a.X + p, a.Y), dung ? new Diem(a.X, a.Y + q) : new Diem(a.X + q, a.Y)));
            }
            double cuoi = double.MinValue;
            foreach (var t in ngang)
            {
                bool sat = t.ToaDo - cuoi < 2 * r + 0.8 * s; // trục sát nhau: đầu trục lùi xuống một hàng
                double y = sat ? yT - 2 * r - 1.5 * s : yT;
                DuongTruc(new Diem(t.ToaDo, y + r + noi), new Diem(t.ToaDo, h.YMax + 3 * s), true);
                MatBangCoSo.VeVongTruc(to, _c, s, new Diem(t.ToaDo, y), t.Ten, r);
                cuoi = sat ? double.MinValue : t.ToaDo;
            }
            cuoi = double.MinValue;
            foreach (var t in doc)
            {
                bool sat = t.ToaDo - cuoi < 2 * r + 0.8 * s;
                double x = sat ? xT - 2 * r - 1.5 * s : xT;
                DuongTruc(new Diem(x + r + noi, t.ToaDo), new Diem(h.XMax + 3 * s, t.ToaDo), false);
                MatBangCoSo.VeVongTruc(to, _c, s, new Diem(x, t.ToaDo), t.Ten, r, -90);
                cuoi = sat ? double.MinValue : t.ToaDo;
            }
        }

        private void VeTranPhong(ToBanVe to, TranDinhVi t, double s)
        {
            var chu = VeTen(to, t, s);
            var den = t.Den.Select(d => new Hop(d.X - d.RongX / 2, d.Y - d.RongY / 2, d.X + d.RongX / 2, d.Y + d.RongY / 2)).ToList();
            // Lưới tấm: ngắt chỗ có chữ và đèn.
            void Net(double c, double a, double b, bool dung)
            {
                var lo = den.Append(chu).Where(o => dung ? c > o.XMin + 1 && c < o.XMax - 1 : c > o.YMin + 1 && c < o.YMax - 1).Select(o => dung ? (o.YMin - a, o.YMax - a) : (o.XMin - a, o.XMax - a));
                foreach (var (p, q) in TuongDinhVi.CacDoanDac(b - a, lo))
                    to.Them(new DuongThang(LopLuoi, dung ? new Diem(c, a + p) : new Diem(a + p, c), dung ? new Diem(c, a + q) : new Diem(a + q, c)));
            }
            foreach (var x in t.NetX) Net(x, t.Y0, t.Y1, true);
            foreach (var y in t.NetY) Net(y, t.X0, t.X1, false);
            foreach (var d in t.Den) VeDen(to, t.MauDen!, d.X, d.Y, d.RongX, d.RongY, s);
        }

        /// <summary>Ký hiệu đèn: vuông/chữ nhật có hai đường chéo, tròn có chữ thập. Đèn nhỏ phóng lên cho nhìn ra trên giấy.</summary>
        internal static void VeDen(ToBanVe to, Core.CauHinh.MauDen m, double x, double y, double w, double h, double s)
        {
            if (m.Tron)
            {
                double r = Math.Max(w / 2, 1.1 * s), e = r * 1.35;
                to.Them(new DuongTron(LopDen, new Diem(x, y), r));
                to.Them(new DuongThang(LopDen, new Diem(x - e, y), new Diem(x + e, y)));
                to.Them(new DuongThang(LopDen, new Diem(x, y - e), new Diem(x, y + e)));
                return;
            }
            var b = Chu4(x, y, w, h);
            to.Them(new DaTuyen(LopDen, b, true));
            to.Them(new DuongThang(LopDen, b[0], b[2]));
            to.Them(new DuongThang(LopDen, b[1], b[3]));
        }

        /// <summary>Đèn khu sản xuất kèm kích thước hàng đèn tới trục biên; đèn buồng thang.</summary>
        private void VeKhu(ToBanVe to, KhuDenDinhVi k, bool gonThang, double s)
        {
            var m = k.MauDen!;
            var viTri = k.Den.Select(d => (d.X, d.Y)).Distinct().ToList();
            double r = Math.Max(m.Rong / 2, 1.1 * s) * 1.35;
            var tranh = viTri.Select(d => new Hop(d.X - r, d.Y - r, d.X + r, d.Y + r)).Concat(k.Tru.Select(t => new Hop(t.X0, t.Y0, t.X1, t.Y1)))
                .Concat(_m.Cot.Select(c => new Hop(c.X - c.KichThuocX / 2, c.Y - c.KichThuocY / 2, c.X + c.KichThuocX / 2, c.Y + c.KichThuocY / 2))).ToList();
            var duoi = new List<string> { $"{k.Den.Count}{m.Ma}, {So(k.LuxDat)} lux" };
            if (k.LaThang && gonThang) duoi.Clear(); // tỷ lệ nhỏ: số đèn xem bảng thống kê
            if (!k.LaThang) duoi.Insert(0, $"treo cao {So(k.CaoTreo)}");
            VeTen(to, k.LaThang ? k.Ma : k.Ten, duoi, k.X0, k.Y0, k.X1, k.Y1, tranh, s);
            foreach (var (x, y) in viTri) VeDen(to, m, x, y, m.Rong, m.Dai, s);
            if (k.LaThang) return;
            // Hàng, cột đèn đều; đèn dời riêng để tránh cột, vách không ghi.
            List<double> Hang(Func<(double X, double Y), double> f)
            {
                var g = viTri.GroupBy(f).ToList(); int max = g.Max(x => x.Count());
                return g.Where(x => x.Count() * 2 > max).Select(x => x.Key).ToList();
            }
            var nen = new ChiTietWc(_m, _c, _tc, _tv);
            void Chuoi(List<double> den, IEnumerable<Truc> truc, bool ngang, double vt, double goc)
            {
                var t = truc.Select(x => x.ToaDo).ToList();
                nen.Chuoi(to, den.Append(t.Min()).Append(t.Max()).OrderBy(v => v).ToList(), ngang, vt, goc, s);
            }
            Chuoi(Hang(d => d.X), _m.LuoiTruc.TrucNgang, true, k.Y1 + 9 * s, k.Y1 + 3 * s);
            Chuoi(Hang(d => d.Y), _m.LuoiTruc.TrucDoc, false, k.X1 + 9 * s, k.X1 + 3 * s);
        }

        private Hop VeTen(ToBanVe to, TranDinhVi t, double s)
        {
            var duoi = new List<string> { $"{TranDinhVi.KyHieu(t.Loai)}, cao {So(t.Cao)}" };
            if (t.Den.Count > 0) duoi.Add($"{t.Den.Count}{t.MauDen!.Ma}, {So(t.LuxDat)} lux");
            double rMin = t.MauDen is { Tron: true } ? 1.1 * s * 1.35 : 0;
            var den = t.Den.Select(d => new Hop(d.X - Math.Max(rMin, d.RongX / 2), d.Y - Math.Max(rMin, d.RongY / 2), d.X + Math.Max(rMin, d.RongX / 2), d.Y + Math.Max(rMin, d.RongY / 2))).ToList();
            return VeTen(to, t.Phong.Ten.ToUpperInvariant(), duoi, t.X0, t.Y0, t.X1, t.Y1, den, s);
        }

        /// <summary>Tên và các dòng dưới tên, đặt trong khung đã cho sao cho không đè đèn.</summary>
        private Hop VeTen(ToBanVe to, string ten, List<string> duoi, double x0, double y0, double x1, double y1, List<Hop> den, double s)
        {
            double w = x1 - x0, h = y1 - y0;
            var tam = new Diem((x0 + x1) / 2, (y0 + y1) / 2);

            // Thử lần lượt: chữ ngang, tên tách hai dòng, chữ dọc, gộp dòng dưới; lấy cách đầu tiên không đè đèn. Cỡ chữ thu lại nhưng in ra không nhỏ hơn 1,5 mm.
            var tenHai = TachDoi(ten); var gop = new List<string> { string.Join(", ", duoi) };
            double nhoNhat = Math.Min(1, 1.5 / (_c.CoChu.TenPhong * _c.HeSoGiay));
            var tot = tam; var dong = new List<string>(); double co = 0, buoc = 0, bw = 0, bh = 0, diem = double.MaxValue; bool doc = false; int soTen = 1;
            foreach (double k in new[] { 1, 0.85, 0.7 }.Select(v => Math.Max(v, nhoNhat)).Distinct())
                foreach (var (tenDong, xoay, hang) in new[] { (new[] { ten }, false, duoi), (tenHai, false, duoi), (new[] { ten }, true, duoi), (tenHai, true, duoi), (new[] { ten }, false, gop), (new[] { ten }, true, gop) })
                {
                    if (diem < 1e6) break;
                    var ds = tenDong.Concat(hang).ToList();
                    double c = _c.CoChu.TenPhong * k * s, b = c * DoDacChu.BuocDongBang;
                    double rw = ds.Select((d, i) => DoDacChu.ChieuRong(d, c / s, i < tenDong.Length)).Max() * s + 0.8 * s, rh = b * ds.Count + 0.6 * s;
                    if (xoay) (rw, rh) = (rh, rw);
                    const int n = 40;
                    for (int i = 1; i < n; i++)
                        for (int j = 1; j < n; j++)
                        {
                            var p = new Diem(x0 + w * i / n, y0 + h * j / n);
                            var hb = new Hop(p.X - rw / 2, p.Y - rh / 2, p.X + rw / 2, p.Y + rh / 2);
                            if (hb.XMin < x0 || hb.XMax > x1 || hb.YMin < y0 || hb.YMax > y1) continue;
                            double d = 1e6 * den.Count(o => o.Cat(hb)) + (p - tam).DoDai;
                            if (d < diem) { diem = d; tot = p; dong = ds; soTen = tenDong.Length; (co, buoc, bw, bh, doc) = (c, b, rw, rh, xoay); }
                        }
                }
            if (dong.Count == 0)
            {
                // Phòng nhỏ hơn cả khối chữ: chỉ ghi tên, thu cho vừa.
                dong.Add(ten); doc = h > w; co = _c.CoChu.TenPhong * s;
                co *= Math.Max(nhoNhat, Math.Min(1, (Math.Max(w, h) - 100) / (DoDacChu.ChieuRong(ten, co / s, true) * s))); buoc = co * DoDacChu.BuocDongBang;
                (bw, bh) = doc ? (buoc, Math.Max(w, h) - 100) : (Math.Max(w, h) - 100, buoc);
            }
            for (int i = 0; i < dong.Count; i++)
            {
                double lech = ((dong.Count - 1) / 2.0 - i) * buoc;
                to.Them(new Chu { Lop = "KT-PHONG", NoiDung = dong[i], ViTri = doc ? new Diem(tot.X - lech, tot.Y) : new Diem(tot.X, tot.Y + lech), ChieuCao = co, CanLe = CanLe.Giua, KieuChu = i < soTen ? "NX_TIEUDE" : "NX_CHU", Goc = doc ? 90 : 0 });
            }
            return new Hop(tot.X - bw / 2, tot.Y - bh / 2, tot.X + bw / 2, tot.Y + bh / 2);
        }

        /// <summary>Tách tên phòng thành hai dòng gần bằng nhau.</summary>
        private static string[] TachDoi(string ten)
        {
            var tu = ten.Split(' ');
            if (tu.Length < 2) return new[] { ten };
            int cat = Enumerable.Range(1, tu.Length - 1).OrderBy(i => Math.Max(string.Join(" ", tu.Take(i)).Length, string.Join(" ", tu.Skip(i)).Length)).First();
            return new[] { string.Join(" ", tu.Take(cat)), string.Join(" ", tu.Skip(cat)) };
        }
    }
}
