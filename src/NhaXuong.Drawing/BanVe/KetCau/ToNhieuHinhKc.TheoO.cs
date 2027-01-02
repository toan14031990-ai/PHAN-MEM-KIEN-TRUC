using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Cách trình bày tờ chi tiết theo ô: hình phóng to kín tờ, tên hình thẳng hàng, ghi chú gióng một cột,
    /// thép và bê tông bị cắt có ký hiệu vật liệu, bu lông vẽ đủ đầu, long đen, đai ốc, ren.</summary>
    public abstract partial class ToNhieuHinhKc
    {
        /// <summary>Hàm dựng từng hình theo mức tỷ lệ, dùng cho tờ trình bày theo ô. Mặc định lấy các hình của <see cref="TaoHinh"/>,
        /// mỗi hình tự chọn mức; null (tờ toàn bảng, số hình đổi theo mức) thì tờ xếp hàng.</summary>
        protected virtual List<Func<int, Hinh>>? HinhTheoO()
        {
            var theo = Enumerable.Range(0, SoMuc).Select(TaoHinh).ToList();
            int n = theo[0].Count;
            if (n == 0 || theo.Any(d => d.Count != n || d.Any(h => h.LaBang))) return null;
            return Enumerable.Range(0, n).Select(i => (Func<int, Hinh>)(m => theo[m][i])).ToList();
        }
        /// <summary>Số mức tỷ lệ của <see cref="HinhTheoO"/> (0 = phóng to nhất).</summary>
        protected virtual int SoMucO => SoMuc;
        /// <summary>Tờ ít hình: các hình đều ở tỷ lệ to nhất thì chia ô cho cân, không dồn thành một cột.</summary>
        protected virtual bool OCanDoi => false;
        /// <summary>Tờ đang trình bày theo ô.</summary>
        protected bool _theoO;

        private const double DemO = 4;

        private ToBanVe? TaoTheoO(double rong, double cao, List<BangChuanBi> bangs)
        {
            var tao = HinhTheoO();
            if (tao == null) return null;
            var le = _c.Le;
            bool ca = _c.KhungTen.NgoaiVungVe; // khung tên nằm trong lề phải: bảng cũng thành một ô, hình dùng hết tờ
            double xPhai = rong - le.Phai - (ca ? 0 : Math.Max(_c.KhungTen.Rong, bangs.Count == 0 ? 0 : bangs.Max(b => b.Rong)) + KhoangHo);
            var vung = new Hop(le.Trai, le.Duoi, xPhai, cao - le.Tren);
            var muc = tao.Select(f => Enumerable.Range(0, SoMucO).Select(f).ToArray()).ToList();
            if (ca && bangs.Count > 0) { var o = HinhCacBang(bangs, vung.Cao - 2 * DemO - 4); muc.Add(Enumerable.Repeat(o, SoMucO).ToArray()); }
            foreach (var h in muc.SelectMany(m => m).Distinct()) if (_themDuoi.TryGetValue(h.Ten, out var them)) h.LeDuoi += them;
            var kt = muc.Select(m => m.Select(h => (h.Rong + 2 * DemO, h.Cao + 2 * DemO)).ToArray()).ToList();
            var kq = XepO.Chon(kt, Enumerable.Range(0, muc.Count).ToList(), vung, OCanDoi);
            if (kq == null) return null;

            var chon = muc.Select((m, i) => m[kq.Muc[i]]).ToList();
            for (int i = 0; i < chon.Count; i++)
            {
                var h = chon[i]; var o = kq.O[i];
                double choTen = h.LaBang ? 0 : Hinh.ChoTen, y0 = o.YMin + DemO + choTen, caoHinh = h.Cao - choTen;
                h.X = o.Tam.X - h.RongHinh / 2 + h.LeTrai;
                h.Y = y0 + (o.YMax - DemO - y0 - caoHinh) / 2 + h.LeDuoi;
                h.ViTriTen = (o.Tam.X, y0 - 2);
            }
            int tyLe = chon.Where(h => !h.LaBang).Select(h => h.TyLe).GroupBy(t => t).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First().Key;
            _s = tyLe; _theoO = true;
            _to = new ToBanVe { Ten = TieuDeTo, KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieuTo(), CoChuKichThuoc = _c.CoChu.KichThuoc };
            _to.GocGiay = new Diem(0, 0);
            _g = new ToGiay(_to, _c);
            _g.VeKhung();
            foreach (var (a, b) in kq.Vach) _to.Them(new DuongThang("KT-BANG", _to.TuGiay(a.X, a.Y), _to.TuGiay(b.X, b.Y)));
            foreach (var h in chon) { _h = h; h.Ve(h); VeTenHinh(h); GhiChoThat(h); }
            VeBangVaKhungTen(ca ? new List<BangChuanBi>() : bangs, true);
            return _to;
        }

        /// <summary>Các bảng của tờ xếp chồng trong một ô; cao hơn <paramref name="caoToiDa"/> thì chia thành nhiều cột.</summary>
        private Hinh HinhCacBang(List<BangChuanBi> bangs, double caoToiDa)
        {
            var cot = new List<List<BangChuanBi>> { new() };
            double CaoCua(List<BangChuanBi> c) => c.Sum(b => b.Cao) + KhoangHo * (c.Count - 1);
            foreach (var b in bangs)
            {
                var c = cot[cot.Count - 1];
                if (c.Count > 0 && CaoCua(c) + KhoangHo + b.Cao > caoToiDa) cot.Add(c = new List<BangChuanBi>());
                c.Add(b);
            }
            double cao = cot.Max(CaoCua);
            var h = new Hinh { TyLe = 1, LaBang = true, U1 = cot.Sum(c => c.Max(b => b.Rong)) + KhoangHo * (cot.Count - 1), V1 = cao, LeTrai = 0, LePhai = 0, LeDuoi = 0, LeTren = 4 };
            h.Ve = hh =>
            {
                double x = hh.X;
                foreach (var c in cot)
                {
                    double y = hh.Y + cao;
                    foreach (var b in c) { _g.VeBang(b.TieuDe, x, y, b.Cot, b.Hang, b.CoHangTieuDe, b.HHang ?? 7, b.VeO); y -= b.Cao + KhoangHo; }
                    x += c.Max(b => b.Rong) + KhoangHo;
                }
            };
            return h;
        }

        // ───────────── kích thước, ghi chú đặt theo mm giấy quanh hình ─────────────

        protected const double RongGhiChu = 46;
        /// <summary>Lề phải đủ cho cột ghi chú của <see cref="GhiChuPhai"/>.</summary>
        protected const double LeGhiChu = RongGhiChu + 12;
        /// <summary>Cột ghi chú bên phải hình, mọi dòng bắt đầu cùng một hoành độ.</summary>
        protected void GhiChuPhai() => VeGhiChu(_h.U1 + 11 * _h.TyLe, _h.V0, _h.V1, RongGhiChu);
        /// <summary>Chuỗi kích thước dưới hình; hang = 0 sát hình, 1 là chuỗi tổng.</summary>
        protected void KtDuoi(IEnumerable<double> diem, int hang = 0) => KichThuoc(true, diem.ToList(), _h.V0 - (6 + 6.5 * hang) * _h.TyLe);
        protected void KtTrai(IEnumerable<double> diem, int hang = 0) => KichThuoc(false, diem.ToList(), _h.U0 - (6 + 6.5 * hang) * _h.TyLe);

        /// <summary>Hình có kích thước sát mép hình và cột ghi chú bên phải; ktTrai, ktDuoi: số chuỗi kích thước mỗi phía.</summary>
        protected static Hinh OHinh(string ten, int tl, double u0, double v0, double u1, double v1, int ktTrai = 1, int ktDuoi = 1, double them = 0) => new()
        {
            Ten = ten, TyLe = tl, U0 = u0, V0 = v0, U1 = u1, V1 = v1,
            LeTrai = them + (ktTrai == 0 ? 4 : 5 + 6.5 * ktTrai), LePhai = LeGhiChu, LeDuoi = ktDuoi == 0 ? 3 : 3 + 6.5 * ktDuoi, LeTren = 4,
        };

        /// <summary>Nét cắt ngang (cấu kiện còn kéo dài qua mép hình).</summary>
        protected void NetCat(double u0, double u1, double v)
        {
            double m = (u0 + u1) / 2, a = _theoO ? 2 * _h.TyLe : Math.Max(15, (u1 - u0) * 0.06), q = _theoO ? 2 * _h.TyLe : 20;
            Da("KC-CHITIET", new[] { (u0 - q, v), (m - a, v), (m - a / 2, v + a), (m + a / 2, v - a), (m + a, v), (u1 + q, v) }, false);
        }
        protected void NetCatDung(double v0, double v1, double u)
        {
            double m = (v0 + v1) / 2, a = _theoO ? 2 * _h.TyLe : Math.Max(15, (v1 - v0) * 0.06), q = _theoO ? 2 * _h.TyLe : 20;
            Da("KC-CHITIET", new[] { (u, v0 - q), (u, m - a), (u + a, m - a / 2), (u - a, m + a / 2), (u, m + a), (u, v1 + q) }, false);
        }

        // ───────────── vật liệu ─────────────

        /// <summary>Mặt đất: nét đậm, dải hatch đất phía dưới (sâu nhất <paramref name="sau"/> mm thật).</summary>
        protected void MatDat(double u0, double u1, double v, double sau = double.MaxValue)
        {
            Duong("KT-DAT", u0, v, u1, v);
            ToChuNhat("KC-HATCH", u0, v - Math.Min(sau, 5 * _h.TyLe), u1, v, MauToMau.Dat, MauVatLieu.TongThe(1.4));
        }

        /// <summary>Bê tông lót: đường bao và cốt liệu thưa.</summary>
        protected void LotCat(double u0, double v0, double u1, double v1)
        {
            ToChuNhat("KC-HATCH", u0, v0, u1, v1, MauToMau.BeTongLot, MauVatLieu.ChiTiet(0.8)); ChuNhat("KC-BETONG", u0, v0, u1, v1);
        }

        /// <summary>Vữa chèn dưới bản đế.</summary>
        protected void VuaCat(double u0, double v0, double u1, double v1) =>
            ToChuNhat("KC-HATCH", u0, v0, u1, v1, MauToMau.BeTongLot, MauVatLieu.Vua(_h.TyLe) / _h.TyLe);

        protected void BeTongCat(IEnumerable<(double U, double V)> d)
        {
            var bien = d.Select(p => M(p.U, p.V)).ToList();
            _to.Them(new ToMau("KC-HATCH", bien, MauToMau.BeTong) { TyLeMau = MauVatLieu.ChiTiet(_s) });
        }

        /// <summary>Thép bị cắt hoặc bản thép nhìn cạnh: viền đậm, gạch chéo; quá mỏng trên giấy thì tô đặc.</summary>
        protected void ThepCat(string lop, double u0, double v0, double u1, double v1, bool vien = true)
        {
            double day = Math.Min(Math.Abs(u1 - u0), Math.Abs(v1 - v0)) / _h.TyLe;
            ToChuNhat(day < 0.9 ? lop : "KC-HATCH", u0, v0, u1, v1, day < 0.9 ? MauToMau.Dac : MauToMau.GachCheo, 0.7);
            if (vien) ChuNhat(lop, u0, v0, u1, v1);
        }

        /// <summary>Tiết diện chữ I bị cắt, tim tại u, mặt trên tại v.</summary>
        protected void ChuICat(string lop, TietDienKc t, double u, double v, double h)
        {
            ThepCat(lop, u - t.B / 2, v - t.Tf, u + t.B / 2, v, false);
            ThepCat(lop, u - t.B / 2, v - h, u + t.B / 2, v - h + t.Tf, false);
            ThepCat(lop, u - t.Tw / 2, v - h + t.Tf, u + t.Tw / 2, v - t.Tf, false);
            double a = t.B / 2, w = t.Tw / 2, f = t.Tf;
            Da(lop, new[] { (u - a, v), (u + a, v), (u + a, v - f), (u + w, v - f), (u + w, v - h + f), (u + a, v - h + f), (u + a, v - h), (u - a, v - h), (u - a, v - h + f), (u - w, v - h + f), (u - w, v - f), (u - a, v - f) });
        }

        /// <summary>Đường hàn góc bị cắt: tam giác đặc ở góc (u, v), hai cạnh theo hướng su (ngang), sv (đứng); cạnh vẽ tối thiểu 0,9 mm giấy.</summary>
        protected void Han(double u, double v, int su, int sv, double hf)
        {
            double k = Math.Max(hf, 0.9 * _h.TyLe);
            _to.Them(new ToMau("KC-HAN", new[] { M(u, v), M(u + su * k, v), M(u, v + sv * k) }, MauToMau.Dac));
        }

        // ───────────── bu lông ─────────────

        /// <summary>Bu lông nhìn cạnh: xuyên từ (u, v) theo hướng (cu, cv) qua tập bản dày <paramref name="kep"/>; đầu lục giác ở đầu,
        /// long đen + đai ốc + đoạn ren thừa ở cuối, thân trong bản nét khuất.</summary>
        protected void BuLongDep(double u, double v, double cu, double cv, double kep, double d)
        {
            (double, double) P(double a, double b) => (u + cu * a - cv * b, v + cv * a + cu * b);
            void Cn(double a0, double a1, double b) => Da("KC-BULONG", new[] { P(a0, -b), P(a1, -b), P(a1, b), P(a0, b) });
            void Dg(string lop, double a0, double b0, double a1, double b1) { var p = P(a0, b0); var q = P(a1, b1); Duong(lop, p.Item1, p.Item2, q.Item1, q.Item2); }
            double ld = Math.Max(0.16 * d, 0.3 * _h.TyLe), dau = 0.65 * d, ecu = 0.8 * d, r = 0.87 * d;
            Cn(-dau, 0, r); Dg("KC-BULONG", -dau, -0.45 * d, 0, -0.45 * d); Dg("KC-BULONG", -dau, 0.45 * d, 0, 0.45 * d);
            foreach (int g in new[] { -1, 1 }) Dg("KC-MONG-KHUAT", 0, g * d / 2, kep, g * d / 2);
            Cn(kep, kep + ld, 1.05 * d);
            double e = kep + ld; Cn(e, e + ecu, r); Dg("KC-BULONG", e, -0.45 * d, e + ecu, -0.45 * d); Dg("KC-BULONG", e, 0.45 * d, e + ecu, 0.45 * d);
            Cn(e + ecu, e + ecu + 0.45 * d, d / 2);
            Dg(LopTim, -dau - 1.5 * _h.TyLe, 0, e + 1.25 * d + 1.5 * _h.TyLe, 0);
        }
        /// <summary>Nét chấm gạch cho đường tim.</summary>
        protected const string LopTim = "KT-MD-TRUC";

        /// <summary>Bu lông nhìn chính diện: đai ốc lục giác, thân, hai đường tim.</summary>
        protected void BuLongMatDep(double u, double v, double d)
        {
            double r = 1.0 * d;
            Da("KC-BULONG", Enumerable.Range(0, 6).Select(i => (u + r * Math.Cos(i * Math.PI / 3), v + r * Math.Sin(i * Math.PI / 3))));
            Tron("KC-BULONG", u, v, d / 2);
            double l = 1.35 * d + 0.6 * _h.TyLe;
            Duong("KT-TRUC", u - l, v, u + l, v); Duong("KT-TRUC", u, v - l, u, v + l);
        }

        /// <summary>Bu lông neo đứng: thân từ vDay lên, long đen vuông và hai đai ốc trên mặt bản đế vBan, đầu ren.</summary>
        protected void BuLongNeo(double u, double vDay, double vBan, double d)
        {
            double r = 0.87 * d, ld = 8, e = 0.8 * d, v1 = vBan + ld, dinh = v1 + 2 * e + 0.8 * d;
            Duong("KC-BULONG", u - d / 2, vDay, u - d / 2, vBan); Duong("KC-BULONG", u + d / 2, vDay, u + d / 2, vBan); Duong("KC-BULONG", u - d / 2, vDay, u + d / 2, vDay);
            ThepCat("KC-BANMA", u - 1.4 * d, vBan, u + 1.4 * d, v1);
            foreach (var z in new[] { v1, v1 + e })
            {
                ChuNhat("KC-BULONG", u - r, z, u + r, z + e);
                foreach (int g in new[] { -1, 1 }) Duong("KC-BULONG", u + g * 0.45 * d, z, u + g * 0.45 * d, z + e);
            }
            ChuNhat("KC-BULONG", u - d / 2, v1 + 2 * e, u + d / 2, dinh);
            for (double z = v1 + 2 * e + d / 5; z < dinh - 1; z += Math.Max(d / 5, 0.35 * _h.TyLe)) Duong("KC-BULONG", u - d / 2, z, u + d / 2, z + d / 10);
            Duong(LopTim, u, vDay - 2 * _h.TyLe, u, dinh + 2 * _h.TyLe);
        }
    }
}
