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
    /// đèn, tên phòng kèm ký hiệu trần, cao trần, số đèn và độ rọi. Tầng có trần giống hệt nhau vẽ một lần.</summary>
    public sealed class MatBangTran
    {
        public const string TenBanVe = "MẶT BẰNG TRẦN, ĐÈN";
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
            public List<int> Tang { get; } = new();
            public Hop Hop { get; set; }
        }

        public List<CumTran> CacCum()
        {
            var kq = new List<CumTran>();
            foreach (var g in KT.Tran.GroupBy(t => t.Tang).OrderBy(g => g.Key))
            {
                var con = g.ToList();
                while (con.Count > 0)
                {
                    var cum = new List<TranDinhVi> { con[0] }; con.RemoveAt(0);
                    for (bool them = true; them;)
                    {
                        them = false;
                        foreach (var p in con.ToList())
                            if (cum.Any(q => p.X0 <= q.X1 + GomCach && p.X1 >= q.X0 - GomCach && p.Y0 <= q.Y1 + GomCach && p.Y1 >= q.Y0 - GomCach)) { cum.Add(p); con.Remove(p); them = true; }
                    }
                    var giong = kq.FirstOrDefault(k => k.Tran.Count == cum.Count && cum.All(p => k.Tran.Any(q => Giong(p, q))) && CungCua(k.Tran[0].Tang, g.Key, k.Hop));
                    if (giong != null) { giong.Tang.Add(g.Key); continue; }
                    var c = new CumTran { Hop = new Hop(cum.Min(p => p.X0) - 350, cum.Min(p => p.Y0) - 350, cum.Max(p => p.X1) + 350, cum.Max(p => p.Y1) + 350) };
                    c.Tran.AddRange(cum); c.Tang.Add(g.Key);
                    kq.Add(c);
                }
            }
            return kq;
        }

        private static bool Giong(TranDinhVi a, TranDinhVi b) =>
            a.Loai == b.Loai && a.Phong.Ten == b.Phong.Ten && a.Cao == b.Cao && Math.Abs(a.LuxDat - b.LuxDat) < 1 && Math.Abs(a.X0 - b.X0) < 1 && Math.Abs(a.X1 - b.X1) < 1 && Math.Abs(a.Y0 - b.Y0) < 1 && Math.Abs(a.Y1 - b.Y1) < 1
            && a.MauDen?.Ma == b.MauDen?.Ma && a.Den.SequenceEqual(b.Den);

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
                bool trung = cum.Count(k => k.Tang[0] == c.Tang[0]) > 1;
                return Tao(c, $"{TenBanVe} {tang}" + (trung ? $" – KHU {cum.Take(i + 1).Count(k => k.Tang[0] == c.Tang[0])}" : ""));
            }).ToList();
        }

        private static string So(double v, string dang = "0") => v.ToString(dang, CultureInfo.InvariantCulture).Replace('.', ',');

        public ToBanVe Tao(CumTran cum, string ten)
        {
            var vua = _tc.VuaKhungNhin ?? ((_, _) => true);
            var h = cum.Hop;
            double duoi = DuoiHinh + DayTen + 5 * _c.CoChu.GhiChu * DoDacChu.BuocDongBang;
            int s = 0;
            foreach (int t in new[] { 50, 75, 100, 125, 150, 200, 250, 300, 400, 500 })
            {
                s = _c.Quy(t);
                if (vua(h.Rong / s + 2 * LeKt, h.Cao / s + 2 * LeKt + duoi)) break;
            }
            var to = new ToBanVe
            {
                Ten = ten, KhoGiay = _tc.KhoGiay, TyLe = s, RongGiay = h.Rong / s + 2 * LeKt, CaoGiay = h.Cao / s + 2 * LeKt + duoi, HeSoGiay = _c.HeSoGiay,
                GocGiay = new Diem(h.XMin - LeKt * s, h.YMin - (LeKt + duoi) * s),
            };
            var g = new ToGiay(to, _c);
            int tang = cum.Tang[0]; to.LaMatBang(tang);
            var nen = new ChiTietWc(_m, _c, _tc, _tv);

            foreach (var t in cum.Tran) VeTranPhong(to, t, s);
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
            yield return "- Trần: " + string.Join("; ", cum.Tran.Select(t => t.Loai).Distinct().OrderBy(l => l).Select(l => $"{TranDinhVi.KyHieu(l)} {MoTa(l)}")) + ".";
            var den = cum.Tran.Where(t => t.MauDen != null).Select(t => t.MauDen!).GroupBy(d => d.Ma).Select(d => d.First()).OrderBy(d => d.Ma).ToList();
            if (den.Count > 0)
            {
                yield return "- Đèn: " + string.Join("; ", den.Select(d => $"{d.Ma} {d.Ten.Substring(4)}, {So(d.CongSuat)} W, {So(d.QuangThong)} lm")) + ".";
                yield return $"- Số lux ghi trong phòng là độ rọi trung bình tính được, yêu cầu theo {_m.QuyTacKienTruc.Tran.NguonDoRoi}. Xem bảng thống kê trần, đèn.";
            }
            yield return "- Cao trần tính từ mặt sàn hoàn thiện từng tầng. Miệng gió, đầu báo cháy, sprinkler theo hồ sơ hệ thống kỹ thuật, đặt vào giữa ô tấm, tránh đèn.";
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
            var vp = KT.VungVanPhong is { NgoaiXuong: true } v ? v : null;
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

        private Hop VeTen(ToBanVe to, TranDinhVi t, double s)
        {
            string ten = t.Phong.Ten.ToUpperInvariant();
            var duoi = new List<string> { $"{TranDinhVi.KyHieu(t.Loai)}, cao {So(t.Cao)}" };
            if (t.Den.Count > 0) duoi.Add($"{t.Den.Count}{t.MauDen!.Ma}, {So(t.LuxDat)} lux");
            double w = t.X1 - t.X0, h = t.Y1 - t.Y0;
            double rMin = t.MauDen is { Tron: true } ? 1.1 * s * 1.35 : 0;
            var den = t.Den.Select(d => new Hop(d.X - Math.Max(rMin, d.RongX / 2), d.Y - Math.Max(rMin, d.RongY / 2), d.X + Math.Max(rMin, d.RongX / 2), d.Y + Math.Max(rMin, d.RongY / 2))).ToList();
            var tam = new Diem((t.X0 + t.X1) / 2, (t.Y0 + t.Y1) / 2);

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
                            var p = new Diem(t.X0 + w * i / n, t.Y0 + h * j / n);
                            var hb = new Hop(p.X - rw / 2, p.Y - rh / 2, p.X + rw / 2, p.Y + rh / 2);
                            if (hb.XMin < t.X0 || hb.XMax > t.X1 || hb.YMin < t.Y0 || hb.YMax > t.Y1) continue;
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
