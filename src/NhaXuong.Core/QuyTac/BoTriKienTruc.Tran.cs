using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Trần treo và đèn từng phòng (kienTruc.tran). Số đèn theo phương pháp quang thông: N = E·A / (Φ·U·M), E tra theo tên phòng;
    /// đèn đặt đúng tâm ô 600 với trần thả, giữa tấm với trần panel, chia đều với trần chìm.
    /// </summary>
    public sealed partial class BoTriKienTruc
    {
        private const string PathTran = "kienTruc.tran";
        private const double OTran = 600;
        private static readonly Lazy<QuyTacVanPhongKc> DamVanPhong = new(() => QuyTacKetCau.MacDinh().VanPhong);

        private void BoTriTran()
        {
            var kb = _kt.Tran;
            if (_dungThu || (kb.Loai == LoaiTran.Khong && kb.Phong.All(p => p.Loai is null or LoaiTran.Khong))) return;
            for (int i = 0; i < kb.Phong.Count; i++)
                if (!_kq.Phong.Any(r => LaPhong(kb.Phong[i], r)))
                    _tb.CanhBao($"{PathTran}.phong[{i}].ten", $"Không có phòng \"{kb.Phong[i].Ten}\"{(kb.Phong[i].Tang is int t ? $" ở tầng {t}" : "")}: trần ghi riêng cho phòng này không dùng tới.");
            if (_kq.Phong.Count == 0) { _tb.ThongTin(PathTran, "Nhà không có phòng nào (văn phòng, vệ sinh) nên không có trần."); return; }

            var thieuCho = new List<string>(); var thapHonCua = new List<string>(); var thapHonSo = new List<string>(); var duoiChuan = new List<string>();
            foreach (var r in _kq.Phong)
            {
                var rieng = kb.Phong.LastOrDefault(p => LaPhong(p, r));
                var loai = rieng?.Loai ?? (kb.Loai == LoaiTran.Khong ? LoaiTran.Khong : r.LaWc ? kb.Wc : kb.Loai);
                if (loai == LoaiTran.Khong) continue;
                var (x0, y0, x1, y1) = LongThongThuy(r, _kq.Tuong);
                if (x1 - x0 < 300 || y1 - y0 < 300) continue;
                string ten = $"{r.Ten} tầng {r.Tang}";
                double toiDa = Math.Floor((CaoDuoiDam(r) - _q.Tran.KheDuoiDam) / 50 + 1e-6) * 50, caoCua = DinhCuaPhong(r).Where(z => z + _q.Tran.CaoTrenDinhCua <= toiDa).DefaultIfEmpty(0).Max();
                double? nhap = rieng?.Cao ?? (r.LaWc ? kb.CaoWc : kb.Cao);
                double cao = nhap ?? Math.Max(r.LaWc ? _q.Tran.CaoWc : _q.Tran.CaoMacDinh, Math.Ceiling((caoCua + _q.Tran.CaoTrenDinhCua) / 50 - 1e-6) * 50);
                if (nhap is double so && so > toiDa) thapHonSo.Add($"{ten} ({DinhDang.Mm(toiDa)})");
                cao = Math.Min(cao, toiDa);
                if (cao < _q.Tran.CaoDiLaiMin) { _tb.CanhBao(PathTran, $"{ten}: dưới dầm chỉ còn {DinhDang.Mm(toiDa)}, không làm trần được."); continue; }
                if (cao < _q.Tran.CaoToiThieu && !(nhap < _q.Tran.CaoToiThieu)) thieuCho.Add($"{ten} ({DinhDang.Mm(cao)})");
                double dinhCua = DinhCuaPhong(r).DefaultIfEmpty(0).Max();
                if (cao < dinhCua) thapHonCua.Add($"{ten} (trần {DinhDang.Mm(cao)}, đỉnh cửa {DinhDang.Mm(dinhCua)})");

                var tran = new TranDinhVi
                {
                    Phong = r, Loai = loai, Tang = r.Tang, X0 = x0, Y0 = y0, X1 = x1, Y1 = y1, Cao = cao, Z = CotSan(r) + cao,
                    DienTich = r.DienTich > 0 ? r.DienTich : (x1 - x0) * (y1 - y0) / 1e6,
                };
                var (lux, tieuChuan, loaiPhong, matSan) = DoRoiYeuCau(r);
                tran.LuxYeuCau = rieng?.DoRoi is double e && e > 0 ? e : lux;
                tran.LuxTieuChuan = tieuChuan;
                if (tran.LuxYeuCau < tieuChuan) duoiChuan.Add($"{ten} ({tran.LuxYeuCau:0} lux, tiêu chuẩn {tieuChuan:0})");
                tran.LoaiPhong = loaiPhong;
                DatTamVaDen(tran, kb.BoTriDen, matSan);
                _kq.Tran.Add(tran);
            }
            if (thapHonSo.Count > 0) _tb.CanhBao(PathTran + ".cao", $"Cao trần nhập vượt chỗ trống dưới dầm, đã hạ xuống ở: {string.Join(", ", thapHonSo)}.");
            if (duoiChuan.Count > 0 && kb.BoTriDen) _tb.CanhBao(PathTran + ".phong", $"Độ rọi nhập thấp hơn tiêu chuẩn: {string.Join(", ", duoiChuan)}.");
            if (thieuCho.Count > 0) _tb.CanhBao(PathTran, $"Trần thấp hơn {DinhDang.Mm(_q.Tran.CaoToiThieu)} vì chỗ trống dưới dầm ít: {string.Join(", ", thieuCho)}.");
            if (thapHonCua.Count > 0) _tb.ThongTin(PathTran + ".cao", $"Trần thấp hơn đỉnh cửa hoặc cửa sổ, làm giật cấp (hộp rèm) sát cửa: {string.Join(", ", thapHonCua)}.");
            if (_kq.Tran.Count == 0) return;
            _tb.ThongTin(PathTran, $"Trần {_kq.Tran.Count} phòng, {_kq.Tran.Sum(t => t.DienTich).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')} m²"
                + (kb.BoTriDen ? $"; {_kq.Tran.Sum(t => t.Den.Count)} đèn, độ rọi theo {_q.Tran.NguonDoRoi}. {_q.Tran.NguonHeSo}" : "; không bố trí đèn."));
        }

        private static bool LaPhong(TranPhongKhaiBao p, PhongDinhVi r) =>
            (p.Tang is not int t || t == r.Tang) && string.Equals(p.Ten.Trim(), r.Ten.Trim(), StringComparison.OrdinalIgnoreCase);

        /// <summary>Phòng thuộc khối văn phòng có sàn riêng (không phải dải phòng trên sàn xưởng).</summary>
        private bool TrongKhoiVanPhong(PhongDinhVi r) =>
            _ct.KhoiVanPhong != null && _kq.VanPhong is var (x0, y0, x1, y1) && r.Tam.X > x0 && r.Tam.X < x1 && r.Tam.Y > y0 && r.Tam.Y < y1;

        private double CotSan(PhongDinhVi r)
        {
            if (TrongKhoiVanPhong(r)) { var vp = _ct.KhoiVanPhong!; return vp.CotNenTang1 + Enumerable.Range(1, r.Tang - 1).Sum(i => vp.CaoTang(i)); }
            return _kq.NhieuTang?.ZTang(r.Tang) ?? 0;
        }

        /// <summary>Chiều cao từ mặt sàn tới đáy dầm (đáy kèo ở tầng dưới mái), mm.</summary>
        private double CaoDuoiDam(PhongDinhVi r)
        {
            double duoiMai = double.MaxValue;
            bool vp = TrongKhoiVanPhong(r);
            if (_kq.Mai.Mat.Count > 0 && !(vp && _kq.VungVanPhong is { NgoaiXuong: true }))
            {
                double sau = Math.Max(_kq.Mai.KetCau.KeoH, _kq.Mai.KetCau.NachH) / _kq.Mai.CosAlpha;
                duoiMai = new[] { r.Y0, r.Tam.Y, r.Y1 }.Min(y => _kq.Mai.Zt(y)) - sau - CotSan(r);
            }
            if (vp)
            {
                var v = _kq.VungVanPhong!; var kc = _ct.KetCau?.VanPhong; var q = DamVanPhong.Value;
                double nhip = new[] { v.TrucNgang, v.TrucDoc }.SelectMany(ds => ds.Zip(ds.Skip(1), (a, b) => Math.Abs(b.ToaDo - a.ToaDo))).DefaultIfEmpty(6000).Max();
                // Lưới trục xưởng thưa hơn nhịp dầm văn phòng thường làm: coi như văn phòng có cột phụ ở giữa.
                nhip = Math.Min(nhip, _q.Tran.NhipDamVanPhong);
                double dam = kc?.DamH ?? Math.Max(q.DamHMin, Math.Ceiling(nhip / q.DamTyLe / 50 - 1e-9) * 50);
                // Chiều cao dầm kể cả chiều dày sàn.
                return Math.Min(duoiMai, _ct.KhoiVanPhong!.CaoTang(r.Tang) - dam);
            }
            if (_kq.NhieuTang is { } nt && r.Tang < nt.SoTang)
                return NT!.CaoTang(r.Tang) - nt.DaySan - nt.DamChinhH;
            // Phòng dưới mái, vách không tới mái: trần không cao hơn đỉnh vách.
            double vach = _kq.Tuong.Where(w => w.Loai == LoaiTuong.VachNgan && !w.LaHopKyThuat && w.CoTang(r.Tang) && w.CaoXay > 0 && SatPhong(r, w.DiemTai(w.ChieuDai / 2)))
                .Select(w => w.CaoXay).DefaultIfEmpty(double.MaxValue).Min();
            return Math.Min(duoiMai, vach == double.MaxValue ? vach : vach + _q.Tran.KheDuoiDam);
        }

        private static bool SatPhong(PhongDinhVi r, Diem2 p) => p.X > r.X0 - 450 && p.X < r.X1 + 450 && p.Y > r.Y0 - 450 && p.Y < r.Y1 + 450;

        private IEnumerable<double> DinhCuaPhong(PhongDinhVi r) =>
            _kq.Cua.Where(c => c.Tang == r.Tang && c.Loai != LoaiCua.CuaTroi && SatPhong(r, c.Tam)).Select(c => c.CaoDoBau + c.Cao);

        private (double Lux, double TieuChuan, string Ten, bool San) DoRoiYeuCau(PhongDinhVi r)
        {
            var q = _q.Tran;
            string ten = DocMoTa.BoDau(r.Ten);
            if (r.LaWc) return (q.LuxWc, q.LuxWcTieuChuan, "phòng vệ sinh", false);
            var d = q.DoRoi.FirstOrDefault(x => x.TuKhoa.Any(k => Regex.IsMatch(ten, $@"(?<![a-z]){Regex.Escape(k)}(?![a-z])")));
            if (d != null) return (d.Lux, d.LuxTieuChuan ?? d.Lux, d.Ten, d.San);
            return r.LaHanhLang ? (q.LuxHanhLang, q.LuxHanhLangTieuChuan, "hành lang", true) : (q.LuxMacDinh, q.LuxMacDinh, q.TenMacDinh, false);
        }

        // ───────────────────────────── lưới tấm, đèn ─────────────────────────────

        private void DatTamVaDen(TranDinhVi t, bool coDen, bool matSan)
        {
            bool Du() => t.Den.Count > 0 && t.LuxDat >= t.LuxYeuCau - 0.5;
            ThuDatDen(t, coDen, matSan, 0);
            if (!coDen || Du()) return;
            // Cột chiếm mất chỗ đèn làm phòng thiếu sáng: thử thêm đèn; vẫn không đủ thì giữ cách ban đầu và cảnh báo.
            for (int them = 1; them <= 8 && t.Den.Count > 0; them++) { ThuDatDen(t, true, matSan, them); if (Du()) return; }
            ThuDatDen(t, true, matSan, 0);
            _tb.CanhBao(PathTran, t.Den.Count == 0 ? $"{t.Phong.Ten} tầng {t.Tang}: phòng quá nhỏ, chưa đặt được đèn."
                : $"{t.Phong.Ten} tầng {t.Tang}: không đủ chỗ cho số đèn cần thiết, độ rọi {t.LuxDat:0} lux dưới mức {t.LuxYeuCau:0} lux.");
        }

        private void ThuDatDen(TranDinhVi t, bool coDen, bool matSan, int them)
        {
            t.NetX.Clear(); t.NetY.Clear(); t.Den.Clear(); t.MauDen = null; t.LuxDat = 0;
            var q = _q.Tran;
            double w = t.X1 - t.X0, h = t.Y1 - t.Y0;
            bool tamTheoY = h <= w; // tấm panel gác theo phương ngắn
            bool panel = t.Loai == LoaiTran.Panel;
            if (panel)
                for (double s = q.RongTamPanel; s < Math.Max(w, h) - 1; s += q.RongTamPanel) (tamTheoY ? t.NetX : t.NetY).Add((tamTheoY ? t.X0 : t.Y0) + s);

            HangDen? hx = null, hy = null;
            if (coDen)
            {
                double hm = Math.Max(1.0, (t.Cao - (matSan ? 0 : q.MatLamViec)) / 1000), k = t.DienTich / (hm * (w + h) / 1000), u = q.U(k);
                double cach = q.TyLeKhoangCachDen * hm * 1000;
                double Lux(MauDen d, int n) => n * d.QuangThong * u * q.HeSoSuyGiam / t.DienTich;
                (HangDen X, HangDen Y)? Chia(MauDen d)
                {
                    var (dx, dy) = panel && !tamTheoY ? (d.Dai, d.Rong) : (d.Rong, d.Dai);
                    int can = Math.Max(1, (int)Math.Ceiling(t.LuxYeuCau / Lux(d, 1) - 1e-6)) + them;
                    (HangDen X, HangDen Y)? TheoO(double ox, double oy) =>
                        ChiaDen(can, n => Hang(w, n, cach, ox, t.LaTamTha, dx), n => Hang(h, n, cach, oy, t.LaTamTha, dy), w, h);
                    // Trần panel: ưu tiên đèn giữa tấm; tấm cuối bị cắt làm đèn lệch xa tường thì chia đều, đèn ốp nổi vắt qua khe được.
                    return t.LaTamTha ? TheoO(OTran, OTran)
                        : (panel && them <= 3 ? TheoO(tamTheoY ? q.RongTamPanel : 0, tamTheoY ? 0 : q.RongTamPanel) : null) ?? TheoO(0, 0);
                }
                var lon = q.LayDen(panel ? "D3" : "D1");
                var nho = q.LayDen(panel ? "D4" : t.LaChongAm ? "D5" : "D2");
                var den = lon;
                var chia = Chia(lon);
                // Phòng vệ sinh, chỗ ẩm dùng đèn chống ẩm. Phòng hẹp hoặc cần ít ánh sáng: đèn nhỏ rải đều, không để đèn lớn sáng thừa quá nửa.
                if (t.Phong.LaWc || t.LaChongAm && t.LuxYeuCau <= 200 || Math.Min(w, h) < 1500
                    || chia is not { } c || t.LuxYeuCau <= 200 && Lux(lon, c.X.Tam.Count * c.Y.Tam.Count) > 1.5 * t.LuxYeuCau)
                    if (Chia(nho) is { } c2) { chia = c2; den = nho; }
                if (chia is { } kq)
                {
                    (hx, hy) = (kq.X, kq.Y);
                    t.MauDen = den;
                    t.LuxDat = Lux(den, hx.Tam.Count * hy.Tam.Count);
                }
            }
            if (t.LaTamTha)
            {
                foreach (var (d, goc, hang, net) in new[] { (w, t.X0, hx, t.NetX), (h, t.Y0, hy, t.NetY) })
                {
                    var (dau, so) = hang != null ? (hang.Dau, hang.So) : LuoiTha(d)[0];
                    for (int i = 0; i <= so; i++) if (dau + i * OTran is var s && s > 1 && s < d - 1) net.Add(goc + s);
                }
            }
            if (hx == null || hy == null || t.MauDen == null) return;
            double rx = t.MauDen.Rong, ry = t.MauDen.Dai;
            if (panel && !tamTheoY) (rx, ry) = (ry, rx);
            // Cột đứng trong phòng: đèn trùng cột thì dời sang chỗ trống gần nhất, theo đúng ô tấm.
            double bx = t.LaTamTha ? OTran : panel && tamTheoY ? q.RongTamPanel : 300, by = t.LaTamTha ? OTran : panel && !tamTheoY ? q.RongTamPanel : 300;
            foreach (var y in hy.Tam)
                foreach (var x in hx.Tam)
                {
                    var tam = new Diem2(t.X0 + x, t.Y0 + y);
                    var cho = new[] { (0, 0), (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, -1), (1, -1), (-1, 1), (2, 0), (-2, 0), (0, 2), (0, -2) }
                        .Select(d => new Diem2(tam.X + d.Item1 * bx, tam.Y + d.Item2 * by))
                        .Where(p => p.X - rx / 2 >= t.X0 - 1 && p.X + rx / 2 <= t.X1 + 1 && p.Y - ry / 2 >= t.Y0 - 1 && p.Y + ry / 2 <= t.Y1 + 1)
                        .Where(p => !_cot.Any(c => Math.Abs(c.X - p.X) < (c.KichThuocX + rx) / 2 && Math.Abs(c.Y - p.Y) < (c.KichThuocY + ry) / 2))
                        .Where(p => !t.Den.Any(o => Math.Abs(o.X - p.X) < rx && Math.Abs(o.Y - p.Y) < ry))
                        .ToList();
                    if (cho.Count > 0) t.Den.Add(new DenDinhVi(cho[0].X, cho[0].Y, rx, ry));
                }
            t.LuxDat *= (double)t.Den.Count / (hx.Tam.Count * hy.Tam.Count);
        }

        /// <summary>Một hàng đèn dọc một cạnh phòng: tâm đèn kể từ mặt tường, độ lệch so với chia đều (0 = đều tuyệt đối),
        /// và lưới ô 600 đi kèm (chỗ bắt đầu ô nguyên, số ô nguyên) với trần thả.</summary>
        private sealed record HangDen(List<double> Tam, double Lech, double Dau, int So);

        /// <summary>Đặt n đèn cách đều nhau trên cạnh dài d, tâm đèn trúng giữa ô tấm (<paramref name="o"/> = 0: không có ô). Không đặt được thì null.</summary>
        private static HangDen? Hang(double d, int n, double cachToiDa, double o, bool tha, double rongDen)
        {
            if (d < rongDen + 100 || n > 1 && d / n < rongDen + 150) return null;
            if (o <= 0) return d / n > cachToiDa + 1 ? null : new HangDen(Enumerable.Range(0, n).Select(i => (i + 0.5) * d / n).ToList(), 0, 0, 0);
            HangDen? tot = null;
            foreach (var (dau, so) in tha ? LuoiTha(d) : new[] { (0.0, (int)Math.Floor(d / o + 1e-6)) })
            {
                double phatMep = tha && dau > 1 && dau < 200 ? 0.03 : 0;
                for (int p = 1; p == 1 || n > 1 && p * o <= cachToiDa + 1; p++)
                    for (int a = 0; a + (n - 1) * p < so; a++)
                    {
                        double c = dau + (a + 0.5) * o, buoc = p * o, trai = c, phai = d - c - (n - 1) * buoc;
                        double lech = (Math.Abs(trai - phai) + (n == 1 ? 0 : Math.Abs(trai - buoc / 2) + Math.Abs(phai - buoc / 2))) / d + phatMep;
                        if (Math.Max(trai, phai) <= cachToiDa / 2 + o / 4 + 1 && (tot == null || lech < tot.Lech - 1e-9)) tot = new HangDen(Enumerable.Range(0, n).Select(i => c + i * buoc).ToList(), lech, dau, so);
                    }
            }
            // Cạnh hẹp hơn một ô tấm: đèn đặt giữa.
            return tot ?? (n == 1 && d <= Math.Max(2 * o, cachToiDa) ? new HangDen(new List<double> { d / 2 }, 0, d / 2, 0) : null);
        }

        /// <summary>Số cột × số hàng đèn: đủ số đèn, khoảng cách không quá mức cho phép, ít đèn, ô chia gần vuông và đèn cách đều.</summary>
        private static (HangDen X, HangDen Y)? ChiaDen(int can, Func<int, HangDen?> theoX, Func<int, HangDen?> theoY, double w, double h)
        {
            static List<HangDen> Lap(Func<int, HangDen?> f)
            {
                var ds = new List<HangDen>();
                for (int n = 1; n <= 200; n++) { if (f(n) is { } x) ds.Add(x); else if (ds.Count > 0 && n > ds[ds.Count - 1].Tam.Count + 3) break; }
                return ds;
            }
            var dx = Lap(theoX); var dy = Lap(theoY);
            (HangDen, HangDen)? tot = null; double diem = double.MaxValue;
            foreach (var x in dx)
                foreach (var y in dy)
                {
                    int n = x.Tam.Count * y.Tam.Count;
                    if (n < can || n > 2 * can + 40) continue;
                    double d = n * (1 + 0.25 * Math.Abs(Math.Log(w / x.Tam.Count / (h / y.Tam.Count))) + x.Lech + y.Lech);
                    if (d < diem - 1e-9) { diem = d; tot = (x, y); }
                }
            return tot ?? (dx.Count > 0 && dy.Count > 0 ? (dx[dx.Count - 1], dy[dy.Count - 1]) : null);
        }

        /// <summary>Hai cách đặt lưới 600 cân giữa phòng: đủ số ô nguyên, hoặc bớt một ô để tấm mép rộng hơn. Mục đầu là cách nên dùng khi không có đèn.</summary>
        private static (double Dau, int So)[] LuoiTha(double d)
        {
            int n = (int)Math.Floor(d / OTran + 1e-6);
            if (n == 0) return new[] { (d / 2, 0) };
            var a = ((d - n * OTran) / 2, n);
            if (n == 1) return new[] { a };
            var b = ((d - (n - 1) * OTran) / 2, n - 1);
            return a.Item1 > 1 && a.Item1 < 200 ? new[] { b, a } : new[] { a, b };
        }
    }
}
