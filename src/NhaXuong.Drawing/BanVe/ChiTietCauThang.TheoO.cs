using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ chi tiết cầu thang trình bày theo ô: mặt cắt và mặt bằng phóng to kín tờ đầu, các chi tiết cấu tạo ở tờ sau
    /// (hoặc cùng một tờ nếu khổ giấy đủ lớn); thang BTCT có thêm chi tiết mũi bậc, tay vịn, chân trụ.</summary>
    public sealed partial class ChiTietCauThang
    {
        private const double DemO = 4;
        /// <summary>Mẫu số tỷ lệ in của hình chính, hình chi tiết và hình nhỏ ở từng mức (0 = phóng to nhất).</summary>
        private static readonly double[] TlChinh = { 25, 50, 75, 100, 150, 200 }, TlCt = { 5, 10, 15, 20, 25, 50 }, TlNho = { 2, 2, 5, 5, 10, 10 };
        private double Tl(double tyLeIn) => tyLeIn * _c.HeSoGiay;

        /// <summary>Mặt cắt đứng đầu, rồi các mặt bằng (luôn cùng một tỷ lệ).</summary>
        private List<(Func<int, Hinh> Tao, int Nhom)> CacHinhChinh()
        {
            var ds = new List<(Func<int, Hinh>, int)> { (i => HinhMatCat(Tl(TlChinh[i])), 0) };
            foreach (var ct in _ds) ds.Add((i => HinhMatBang(ct, true, Tl(TlChinh[i])), 1));
            ds.Add((i => HinhMatBang(_ds[_ds.Count - 1], false, Tl(TlChinh[i])), 1));
            return ds;
        }

        private List<(Func<int, Hinh> Tao, int Nhom)> CacHinhChiTiet()
        {
            var ds = new List<(Func<int, Hinh>, int)> { (i => HinhBac(Tl(TlCt[i])), 2), (i => HinhLanCan(Tl(TlCt[i])), 3) };
            if (Thep) { ds.Add((i => HinhLienKet(Tl(TlCt[i])), 4)); ds.Add((i => HinhBacThep(Tl(TlCt[i])), 5)); }
            else
            {
                ds.Add((i => HinhMuiBac(Tl(TlNho[i])), 6));
                if (KichThuocTayVin() != null) ds.Add((i => HinhTayVin(Tl(TlNho[i])), 7));
                ds.Add((i => HinhChanTru(Tl(TlNho[i])), 8));
            }
            return ds;
        }

        /// <summary>Các hình của một tờ đã chọn tỷ lệ và đặt vào ô; null nếu không vừa.</summary>
        private (List<Hinh> Hinh, XepO.KetQua Kq)? XepTo(List<(Func<int, Hinh> Tao, int Nhom)> ds, Hop vung)
        {
            var muc = ds.Select(d => Enumerable.Range(0, TlChinh.Length).Select(d.Tao).ToArray()).ToList();
            var kq = XepO.Chon(muc.Select(m => m.Select(h => (h.Rong + 2 * DemO, h.Cao + 2 * DemO)).ToArray()).ToList(), ds.Select(d => d.Nhom).ToList(), vung);
            if (kq == null) return null;
            var chon = muc.Select((m, i) => m[kq.Muc[i]]).ToList();
            for (int i = 0; i < chon.Count; i++)
            {
                var h = chon[i]; var o = kq.O[i];
                double y0 = o.YMin + DemO + h.ChoTen, caoHinh = h.Cao - h.ChoTen;
                h.X = o.Tam.X - h.RongHinh / 2 + h.LeTrai;
                h.Y = y0 + (o.YMax - DemO - y0 - caoHinh) / 2 + h.LeDuoi;
                h.ViTriTen = (o.Tam.X, y0 - 2);
            }
            return (chon, kq);
        }

        /// <param name="motTo">Bắt buộc một tờ (khổ lớn); ngược lại chia hai tờ khi gộp một tờ làm hình quá nhỏ.</param>
        private List<ToBanVe>? TaoTheoO(bool motTo)
        {
            var (rong, cao) = _c.LayKhoGiay(_tc.KhoGiay);
            var le = _c.Le;
            var vung = new Hop(le.Trai, le.Duoi, rong - le.Phai - _c.KhungTen.Rong - KhoangHo, cao - le.Tren);
            _theoO = true;
            var nhomBang = ChiaCotBang(ChuanBiBang(), cao);
            var trang = new List<(List<Hinh> Hinh, XepO.KetQua? Kq)>();
            var gop = XepTo(CacHinhChinh().Concat(CacHinhChiTiet()).ToList(), vung);
            if (gop is var (hs, k0) && (motTo || (nhomBang.Count <= 1 && hs[0].TyLe <= Tl(75) + 1e-9 && hs[1].TyLe <= Tl(75) + 1e-9 && k0.Muc.Max() <= 2))) trang.Add((hs, k0));
            else if (motTo) return null;
            else
            {
                var a = XepTo(CacHinhChinh(), vung); var b = XepTo(CacHinhChiTiet(), vung);
                if (b is not var (hb, kb)) return null;
                if (a is var (ha, ka) && ha.All(h => h.TyLe <= Tl(100) + 1e-9)) trang.Add((ha, ka));
                else
                {
                    // Thang nhiều tầng: mặt cắt một tờ, các mặt bằng một tờ để hình không nhỏ quá 1:100.
                    var cat = XepTo(CacHinhChinh().Take(1).ToList(), vung); var bang = XepTo(CacHinhChinh().Skip(1).ToList(), vung);
                    if (cat is not var (hc, kc) || bang is not var (hm, km)) return null;
                    trang.Add((hc, kc)); trang.Add((hm, km));
                }
                trang.Add((hb, kb));
            }
            if (motTo) nhomBang = new List<List<BangChuanBi>> { nhomBang.SelectMany(x => x).ToList() };
            // Hai tờ mà bảng chỉ một cột: thông số, kiểm tra ở tờ đầu; cấu tạo, ghi chú ở tờ chi tiết.
            if (trang.Count == 2 && nhomBang.Count == 1 && nhomBang[0].Count > 2)
            {
                int nua = nhomBang[0].FindIndex(b => b.TieuDe.StartsWith("THỐNG KÊ", StringComparison.Ordinal)) + 1;
                nhomBang = new List<List<BangChuanBi>> { nhomBang[0].Take(nua).ToList(), nhomBang[0].Skip(nua).ToList() };
            }
            while (trang.Count < nhomBang.Count) trang.Add((new List<Hinh>(), null));

            var kq = new List<ToBanVe>();
            int tyLe = _c.Quy((int)Math.Round(trang[0].Hinh[0].TyLe / _c.HeSoGiay));
            for (int k = 0; k < trang.Count; k++)
            {
                _daDat.Clear(); _dan.Clear(); _gc.Clear();
                _s = tyLe;
                _to = new ToBanVe { Ten = trang.Count == 1 ? TieuDeTo : $"{TieuDeTo} (TỜ {k + 1}/{trang.Count})", KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieuTo(), GocGiay = new Diem(0, 0), HeSoGiay = _c.HeSoGiay };
                _g = new ToGiay(_to, _c);
                _g.VeKhung();
                if (trang[k].Kq is { } xo)
                    foreach (var (a, b) in xo.Vach.Append((new Diem(vung.XMax, vung.YMin), new Diem(vung.XMax, vung.YMax)))) _to.Them(new DuongThang("KT-BANG", _to.TuGiay(a.X, a.Y), _to.TuGiay(b.X, b.Y)));
                // Tên hình đặt trước để ký hiệu chi tiết, ghi chú né nó.
                foreach (var h in trang[k].Hinh) { _h = h; _vatCan.Clear(); _mucCao.Clear(); VeTenHinh(h); h.Ve(h); }
                int ib = k - (trang.Count - nhomBang.Count);
                VeBangVaKhungTen(ib >= 0 && ib < nhomBang.Count ? nhomBang[ib] : new List<BangChuanBi>(), true);
                kq.Add(Xong(_to));
            }
            return kq;
        }

        /// <summary>Chia các bảng thành từng cột bên phải, phía trên khung tên.</summary>
        private List<List<BangChuanBi>> ChiaCotBang(List<BangChuanBi> bangs, double cao)
        {
            double hCot = cao - _c.Le.Tren - KhoangHo - (_c.Le.Duoi + _c.KhungTen.Cao + KhoangHo);
            var nhom = new List<List<BangChuanBi>>();
            foreach (var bg in bangs)
            {
                double dung = nhom.Count == 0 ? double.MaxValue : nhom[nhom.Count - 1].Sum(x => x.Cao + KhoangHo);
                if (nhom.Count == 0 || dung + bg.Cao > hCot + 1e-6) nhom.Add(new List<BangChuanBi>());
                nhom[nhom.Count - 1].Add(bg);
            }
            return nhom;
        }

        // ───────────────────────────── nét, vật liệu ─────────────────────────────

        private bool _theoO;
        /// <summary>Vùng có vế thang, lan can, tường: ký hiệu tròn và hình thoi không đặt lên.</summary>
        private readonly List<Hop> _vatCan = new();
        /// <summary>Cao độ (mô hình) các đường mốc cắt ngang chuỗi kích thước đứng.</summary>
        private readonly List<double> _mucCao = new();
        protected override IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => theoX ? Array.Empty<double>() : _mucCao;
        private void VatCan(double u0, double v0, double u1, double v1) { var a = M(u0, v0); var b = M(u1, v1); _vatCan.Add(new Hop(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y))); }

        private const string LopVien = "KT-MC-CAT", LopManh = "KT-MC-MANH";
        /// <summary>Bê tông bị cắt: chấm đá, cùng cỡ mẫu trên giấy ở mọi hình.</summary>
        private void BeTong(string lop, IEnumerable<(double U, double V)> d, double? co = null) => To(lop, d, MauToMau.BeTong, co ?? MauVatLieu.ChiTiet(1));

        /// <summary>Nét cắt lượn giữa hai điểm, thò ra mỗi đầu 1,5 mm giấy.</summary>
        private void NetCat(double u0, double v0, double u1, double v1)
        {
            double l = Math.Sqrt((u1 - u0) * (u1 - u0) + (v1 - v0) * (v1 - v0)), cu = (u1 - u0) / l, cv = (v1 - v0) / l, k = _h.TyLe, z = Math.Min(2 * k, l / 6);
            (double, double) P(double a, double b) => (u0 + cu * a - cv * b, v0 + cv * a + cu * b);
            Da(LopManh, new[] { P(-1.5 * k, 0), P(l / 2 - z / 2, 0), P(l / 2 - z / 6, z), P(l / 2 + z / 6, -z), P(l / 2 + z / 2, 0), P(l + 1.5 * k, 0) }, false);
        }

        /// <summary>Tường buồng thang bị mặt cắt A-A cắt qua ở từng tầng, chừa lỗ cửa.</summary>
        private void VeTuongMatCat(double tc, Func<double, double> U, double zMax)
        {
            var buong = T.TrongVanPhong ? null : _m.KienTruc.NhieuTang?.Buong.FirstOrDefault(b => b.Ma == T.Ma);
            if (buong == null || T.Loai == LoaiCauThang.Xoan) return;
            for (int k = 0; k <= _ds.Count; k++)
            {
                var ct = _ds[Math.Min(k, _ds.Count - 1)];
                int tang = k < _ds.Count ? ct.TangChan : ct.TangDinh;
                double z0 = k < _ds.Count ? ct.ZChan : ct.ZDinh, z1 = k < _ds.Count ? ct.ZDinh : zMax;
                foreach (var v in CacVachBuong(buong, tang).Where(v => Math.Abs(v.W.Huong.Nhan(ct.V)) > 0.9))
                {
                    var a = v.W.DiemTai(v.Ta) - ct.Goc; var b = v.W.DiemTai(v.Tb) - ct.Goc;
                    if (tc < Math.Min(a.Nhan(ct.V), b.Nhan(ct.V)) || tc > Math.Max(a.Nhan(ct.V), b.Nhan(ct.V))) continue;
                    double s = a.Nhan(ct.U), u0 = Math.Min(U(s - v.W.Day / 2), U(s + v.W.Day / 2)), u1 = u0 + v.W.Day;
                    var lo = v.Cua.Where(c => Math.Abs((c.Tam - ct.Goc).Nhan(ct.V) - tc) < c.Rong / 2)
                        .Select(c => (A: Math.Max(z0, z0 + c.CaoDoBau), B: Math.Min(z1, z0 + c.CaoDoBau + c.Cao))).OrderBy(x => x.A).ToList();
                    double z = z0;
                    foreach (var (la, lb) in lo.Append((A: z1, B: z1)))
                    {
                        if (la > z + 1)
                        {
                            var o = new[] { (u0, z), (u1, z), (u1, la), (u0, la) };
                            To("KT-TUONG-HATCH", o, MauToMau.GachCheo, 1.0);
                            Duong(LopVien, u0, z, u0, la); Duong(LopVien, u1, z, u1, la);
                        }
                        if (lb > la) { Duong(LopVien, u0, la, u1, la); Duong(LopVien, u0, lb, u1, lb); Duong("KT-MC-THAY", (u0 + u1) / 2, la, (u0 + u1) / 2, lb); }
                        z = Math.Max(z, lb);
                    }
                    VatCan(u0, z0, u1, z1);
                    if (k == _ds.Count) NetCat(u0, z1, u1, z1);
                }
            }
        }

        // ───────────────────────────── bậc xây ốp đá: lớp cấu tạo ─────────────────────────────

        private const double DayDa = 20, NhoMui = 20, VuaMat = 20, VuaCo = 15, DayTrat = 15;

        /// <summary>Đá ốp, vữa và gạch của bậc thứ i; mặt ngoài đá cổ bậc tại u = i·b, mặt bậc tại v = (i+1)·h.</summary>
        private void VeBacOpDa(int i, double b, double hb, double uPhai, bool gach = true)
        {
            double u = i * b, un = Math.Min((i + 1) * b, uPhai), z = (i + 1) * hb, z0 = i * hb;
            bool cuoi = un >= uPhai - 1;
            double ud = cuoi ? un : un + DayDa, uv = cuoi ? un : un + DayDa + VuaCo;
            var vua = new[] { (u + DayDa, z0 - DayDa), (u + DayDa, z - DayDa), (ud, z - DayDa), (uv, z - DayDa - VuaMat), (u + DayDa + VuaCo, z - DayDa - VuaMat), (u + DayDa + VuaCo, z0 - DayDa - VuaMat) };
            BeTong("KT-THANG-HATCH", vua, 0.013);
            Da(LopManh, vua);
            // Đá cổ bậc, đá mặt bậc nhô mũi.
            foreach (var d in new[] { new[] { (u, z0), (u + DayDa, z0), (u + DayDa, z - DayDa), (u, z - DayDa) }, new[] { (u - NhoMui, z - DayDa), (ud, z - DayDa), (ud, z), (u - NhoMui, z) } })
            {
                To("KT-MC-HATCH", d, MauToMau.GachCheo, 0.6); Da(LopVien, d);
            }
            foreach (double r in new[] { 20.0, 40.0 }) To(LopVien, new[] { (u - NhoMui + r, z - 3), (u - NhoMui + r + 5, z - 3), (u - NhoMui + r + 5, z), (u - NhoMui + r, z) }, MauToMau.Dac);
            if (gach && !cuoi)
            {
                var g = new[] { (u + DayDa + VuaCo, z0 - DayDa - VuaMat), (u + DayDa + VuaCo, z - DayDa - VuaMat), (un + DayDa + VuaCo, z - DayDa - VuaMat) };
                To("KT-THANG-HATCH", g, MauToMau.GachCheo, 1.4); Da(LopVien, g);
            }
        }

        private Hinh HinhBacOpDa(double tl)
        {
            double b = T.B, hb = T.H, d = T.DayBanThang, dz = d / Math.Cos(Math.Atan2(hb, b)), doc = hb / b;
            const int n = 2; // số bậc trọn
            double uT = -0.35 * b, uP = (n + 0.45) * b;
            double Mat(double u) => (u - DayDa - VuaCo) * doc - DayDa - VuaMat; // mặt trên bản thang
            double trat = DayTrat * dz / d;
            var h = new Hinh { TyLe = tl, U0 = uT, U1 = uP, V0 = Mat(uT) - dz - trat, V1 = (n + 1) * hb, LeTrai = 20, LePhai = 66, LeDuoi = 6, LeTren = 13, Ten = "CHI TIẾT 1 – BẬC ĐIỂN HÌNH" };
            h.Ve = hh =>
            {
                var ban = new[] { (uT, Mat(uT)), (uP, Mat(uP)), (uP, Mat(uP) - dz), (uT, Mat(uT) - dz) };
                BeTong("KT-MC-HATCH", ban);
                Duong(LopVien, uT, Mat(uT), uP, Mat(uP)); Duong(LopVien, uT, Mat(uT) - dz, uP, Mat(uP) - dz);
                BeTong("KT-THANG-HATCH", new[] { (uT, Mat(uT) - dz - trat), (uP, Mat(uP) - dz - trat), (uP, Mat(uP) - dz), (uT, Mat(uT) - dz) }, 0.013);
                Duong(LopManh, uT, Mat(uT) - dz - trat, uP, Mat(uP) - dz - trat);
                for (int i = 0; i <= n; i++) VeBacOpDa(i, b, hb, uP);
                // Bậc dưới cùng và gạch bậc trên cùng bị nét cắt chặn.
                foreach (var g in new[] { new[] { (uT, Mat(uT)), (uT, -DayDa - VuaMat), (DayDa + VuaCo, -DayDa - VuaMat) }, new[] { (n * b + DayDa + VuaCo, Mat(n * b + DayDa + VuaCo)), (n * b + DayDa + VuaCo, (n + 1) * hb - DayDa - VuaMat), (uP, (n + 1) * hb - DayDa - VuaMat), (uP, Mat(uP)) } })
                {
                    To("KT-THANG-HATCH", g, MauToMau.GachCheo, 1.4); Da(LopVien, g.Take(3).Skip(g.Length == 3 ? 1 : 0), false);
                }
                BeTong("KT-THANG-HATCH", new[] { (uT, -DayDa - VuaMat), (DayDa + VuaCo, -DayDa - VuaMat), (DayDa, -DayDa), (uT, -DayDa) }, 0.013);
                var da0 = new[] { (uT, -DayDa), (DayDa, -DayDa), (DayDa, 0.0), (uT, 0.0) };
                To("KT-MC-HATCH", da0, MauToMau.GachCheo, 0.6); Da(LopVien, da0);
                NetCat(uT, Mat(uT) - dz - trat, uT, 0); NetCat(uP, Mat(uP) - dz - trat, uP, (n + 1) * hb);
                KichThuoc(true, new List<double> { b, 2 * b }, (n + 1) * hb + 6 * tl);
                KichThuoc(false, new List<double> { 0, hb, 2 * hb, 3 * hb }, uT - 8 * tl);
                GhiChu("Đá granite mặt bậc dày 20, mũi xẻ 2 rãnh chống trượt", 2 * b - 0.35 * b, 2 * hb - 10);
                GhiChu("Vữa lót xi măng M75 dày 20", 2 * b - 0.2 * b, 2 * hb - 30);
                GhiChu("Đá granite cổ bậc dày 20", 2 * b + 10, 2.45 * hb);
                GhiChu("Bậc xây gạch đặc, vữa xi măng M75", b + 0.35 * b, 2 * hb - 70);
                double ub = 1.45 * b; GhiChu($"Bản thang BTCT dày {So(d)}", ub, Mat(ub) - dz / 2);
                double ut = 1.2 * b; GhiChu("Trát vữa xi măng M75 dày 15, sơn nước", ut, Mat(ut) - dz - trat / 2);
                VeGhiChu(hh.U1 + 10 * tl, hh.V0, hh.V1);
                KyHieuCT("A", b - NhoMui, 2 * hb - 5);
            };
            return h;
        }

        // ───────────────────────────── A. mũi bậc ─────────────────────────────

        private Hinh HinhMuiBac(double tl)
        {
            const double uP = 125, vD = -115;
            var h = new Hinh { TyLe = tl, U0 = -NhoMui, V0 = vD, U1 = uP, V1 = 0, LeTrai = 18, LePhai = 60, LeDuoi = 8, LeTren = 13, Ten = "CHI TIẾT A – MŨI BẬC" };
            h.Ve = hh =>
            {
                double a = DayDa, v = DayDa + VuaCo, m = -DayDa, mv = -DayDa - VuaMat;
                // Đá mặt bậc: mũi bo R5, hai rãnh 5×3.
                double x0 = -NhoMui; const double r = 5;
                var da = new List<(double, double)> { (x0, m), (uP, m), (uP, 0) };
                foreach (double g in new[] { 45.0, 20.0 }) da.AddRange(new[] { (x0 + g + 5, 0.0), (x0 + g + 5, -3.0), (x0 + g, -3.0), (x0 + g, 0.0) });
                for (int i = 0; i <= 6; i++) { double t = Math.PI / 2 + i * Math.PI / 12; da.Add((x0 + r + r * Math.Cos(t), -r + r * Math.Sin(t))); }
                To("KT-MC-HATCH", da, MauToMau.GachCheo, 1.0); Da(LopVien, da);
                var co = new[] { (0.0, vD), (a, vD), (a, m), (0.0, m) };
                To("KT-MC-HATCH", co, MauToMau.GachCheo, 1.0); Da(LopVien, co);
                BeTong("KT-THANG-HATCH", new[] { (a, vD), (v, vD), (v, mv), (uP, mv), (uP, m), (a, m) }, 0.016);
                To("KT-THANG-HATCH", new[] { (v, vD), (uP, vD), (uP, mv), (v, mv) }, MauToMau.GachCheo, 2.2);
                Da(LopVien, new[] { (v, vD), (v, mv), (uP, mv) }, false);
                NetCat(0, vD, uP, vD); NetCat(uP, vD, uP, 0);
                KichThuoc(true, new List<double> { x0, 0, a, v }, 6 * tl);
                KichThuoc(false, new List<double> { 0, m, mv }, x0 - 7 * tl);
                GhiChu("Rãnh chống trượt rộng 5, sâu 3", x0 + 47.5, -1.5);
                GhiChu("Đá granite dày 20, mũi bo R5", 75, -10);
                GhiChu("Vữa xi măng M75 dày 20", 82, -30);
                GhiChu("Gạch đặc xây vữa xi măng M75", 90, -70);
                VeGhiChu(hh.U1 + 9 * tl, hh.V0, hh.V1);
            };
            return h;
        }

        // ───────────────────────────── B. tay vịn ─────────────────────────────

        /// <summary>Tên tay vịn viết thường chữ đầu, để ghép sau "Tay vịn ".</summary>
        private string TayVinThuong => T.TayVin.Length > 0 ? char.ToLowerInvariant(T.TayVin[0]) + T.TayVin.Substring(1) : "";

        /// <summary>Bề rộng × cao tay vịn gỗ, hoặc (D, D) với tay vịn ống; null khi mô tả không có kích thước.</summary>
        private (double B, double H, bool Ong)? KichThuocTayVin() => KichThuocTayVin(T);
        private static (double B, double H, bool Ong)? KichThuocTayVin(CauThangDinhVi ct)
        {
            var g = Regex.Match(ct.TayVin, @"(\d+)\s*[×x]\s*(\d+)");
            var d = Regex.Match(ct.TayVin, @"D(\d+)");
            if (d.Success) return (double.Parse(d.Groups[1].Value), double.Parse(d.Groups[1].Value), true);
            return g.Success ? (double.Parse(g.Groups[1].Value), double.Parse(g.Groups[2].Value), false) : null;
        }

        private Hinh HinhTayVin(double tl)
        {
            var (B, H, ong) = KichThuocTayVin()!.Value;
            double thanh = T.CoThanh, dung = 55;
            var h = new Hinh { TyLe = tl, U0 = -B / 2, V0 = -dung, U1 = B / 2, V1 = H, LeTrai = 20, LePhai = 62, LeDuoi = 8, LeTren = 13, Ten = "CHI TIẾT B – TAY VỊN" };
            h.Ve = hh =>
            {
                if (ong)
                {
                    foreach (var r in new[] { B / 2, B / 2 - 2.5 }) Tron(LopVien, 0, B / 2, r);
                    GhiChu("Tay vịn " + TayVinThuong, B / 2 - 1.2, B / 2);
                }
                else
                {
                    // Gỗ bo cạnh trên R12, cạnh dưới R4; soi rãnh ôm thép dẹt 40×4.
                    var bien = new List<(double, double)>();
                    foreach (var (cx, cy, r, g0) in new[] { (B / 2 - 12, H - 12, 12.0, 0), (-B / 2 + 12, H - 12, 12.0, 90), (-B / 2 + 4, 4.0, 4.0, 180) })
                        for (int i = 0; i <= 6; i++) { double t = (g0 + i * 15) * Math.PI / 180; bien.Add((cx + r * Math.Cos(t), cy + r * Math.Sin(t))); }
                    bien.AddRange(new[] { (-20.0, 0.0), (-20.0, 4.0), (20.0, 4.0), (20.0, 0.0) });
                    for (int i = 0; i <= 6; i++) { double t = (270 + i * 15) * Math.PI / 180; bien.Add((B / 2 - 4 + 4 * Math.Cos(t), 4 + 4 * Math.Sin(t))); }
                    Da(LopVien, bien);
                    // Vân gỗ đầu thớ: các cung đồng tâm lệch về một góc.
                    for (int k = 1; k <= 4; k++)
                    {
                        double q = k * 0.21;
                        Da("KT-MC-THAY", Enumerable.Range(0, 33).Select(i => (B / 2 * q * Math.Cos(i * Math.PI / 16), 8 + (H - 8) / 2 + (H - 16) / 2 * q * Math.Sin(i * Math.PI / 16))));
                    }
                    GhiChu("Tay vịn " + TayVinThuong + ", bo cạnh R12", B * 0.3, H * 0.75);
                    var det = new[] { (-20.0, 0.0), (20.0, 0.0), (20.0, 4.0), (-20.0, 4.0) };
                    To("KT-MC-HATCH", det, MauToMau.GachCheo, 0.6); Da("KT-KETCAU", det);
                    // Vít bắt từ dưới lên.
                    double xv = -13;
                    Da("KT-KETCAU", new[] { (xv - 3.5, 0.0), (xv + 3.5, 0.0), (xv + 2, -2.5), (xv - 2, -2.5) });
                    foreach (int s in new[] { -1, 1 }) Duong("KT-KETCAU", xv + s * 2, 4, xv + s * 2, 26);
                    Da("KT-KETCAU", new[] { (xv - 2, 26.0), (xv, 30.0), (xv + 2, 26.0) }, false);
                    for (double z = 7; z < 26; z += 3) Duong("KT-KETCAU", xv - 2, z, xv + 2, z + 1.5);
                    GhiChu("Thép dẹt 40×4 chạy suốt, vít gỗ D4×30 bắt từ dưới", 18, 2);
                }
                if (T.KieuLanCan == KieuLanCan.ThanhNgang)
                {
                    // Trụ ống cắt miệng ôm tay vịn, hàn quanh.
                    double r = LanCanThanhNgang.CoTru / 2, zGap = B / 2 - Math.Sqrt(Math.Max(0, B * B / 4 - Math.Min(r, B / 2) * Math.Min(r, B / 2)));
                    foreach (int s in new[] { -1, 1 }) { Duong("KT-KETCAU", s * r, -dung, s * r, zGap); Duong(LopManh, s * (r - 2.5), -dung, s * (r - 2.5), zGap - 8); }
                    NetCat(-r, -dung, r, -dung);
                    GhiChu($"Trụ ống thép D{So(LanCanThanhNgang.CoTru)}, đầu trụ cắt ôm tay vịn", r, -dung * 0.55);
                    GhiChu("Hàn góc 3 mm quanh trụ, mài nhẵn", r, Math.Min(zGap, B * 0.3));
                    KichThuoc(true, new List<double> { -B / 2, B / 2 }, H + 6 * tl);
                    VeGhiChu(hh.U1 + 10 * tl, hh.V0, hh.V1);
                    return;
                }
                // Thanh đứng lan can, hàn vào thép dẹt.
                double c = thanh / 2;
                Duong("KT-KETCAU", -c, -dung, -c, 0); Duong("KT-KETCAU", c, -dung, c, 0);
                foreach (int s in new[] { -1, 1 }) To(LopVien, new[] { (s * c, 0.0), (s * (c + 4), 0.0), (s * c, -4.0) }, MauToMau.Dac);
                NetCat(-c, -dung, c, -dung);
                GhiChu(T.VatLieuLanCan, c, -dung * 0.55);
                GhiChu("Hàn góc 3 mm, mài nhẵn", c + 2, -1.5);
                KichThuoc(true, new List<double> { -B / 2, B / 2 }, H + 6 * tl);
                KichThuoc(false, new List<double> { 0, H }, -B / 2 - 7 * tl);
                VeGhiChu(hh.U1 + 10 * tl, hh.V0, hh.V1);
            };
            return h;
        }

        // ───────────────────────────── C. chân trụ lan can ─────────────────────────────

        private Hinh HinhChanTru(double tl)
        {
            const double nua = 120, sau = 110, truCao = 95, dayBm = 6;
            bool ngang = T.KieuLanCan == KieuLanCan.ThanhNgang;
            double r = ngang ? LanCanThanhNgang.CoTru / 2 : 20, bm = ngang ? 60 : 50, xBu = ngang ? 45 : 35;
            var h = new Hinh { TyLe = tl, U0 = -nua, V0 = -sau, U1 = nua, V1 = truCao, LeTrai = 18, LePhai = 62, LeDuoi = 16, LeTren = 4, Ten = "CHI TIẾT C – CHÂN TRỤ LAN CAN" };
            h.Ve = hh =>
            {
                // Lớp bậc: đá, vữa, gạch.
                var da = new[] { (-nua, -DayDa), (nua, -DayDa), (nua, 0.0), (-nua, 0.0) };
                To("KT-MC-HATCH", da, MauToMau.GachCheo, 1.0); Duong(LopVien, -nua, 0, nua, 0); Duong(LopVien, -nua, -DayDa, nua, -DayDa);
                double mv = -DayDa - VuaMat;
                BeTong("KT-THANG-HATCH", new[] { (-nua, mv), (nua, mv), (nua, -DayDa), (-nua, -DayDa) }, 0.016);
                Duong(LopVien, -nua, mv, nua, mv);
                To("KT-THANG-HATCH", new[] { (-nua, -sau), (nua, -sau), (nua, mv), (-nua, mv) }, MauToMau.GachCheo, 2.2);
                NetCat(-nua, -sau, -nua, 0); NetCat(nua, -sau, nua, 0); NetCat(-nua, -sau, nua, -sau);
                // Bản mã, trụ (hộp 40×40 hoặc ống D50) cắt ngang tim, đường hàn.
                var ban = new[] { (-bm, 0.0), (bm, 0.0), (bm, dayBm), (-bm, dayBm) };
                To("KT-MC-HATCH", ban, MauToMau.GachCheo, 0.6); Da(LopVien, ban);
                foreach (int s in new[] { -1, 1 })
                {
                    Duong(LopVien, s * r, dayBm, s * r, truCao); Duong(LopManh, s * (r - 2), dayBm, s * (r - 2), truCao);
                    To(LopVien, new[] { (s * r, dayBm), (s * (r + 6), dayBm), (s * r, dayBm + 6) }, MauToMau.Dac);
                    // Bu lông nở M8×80: áo nở, thân, long đen, đai ốc.
                    double x = s * xBu;
                    ChuNhat("KT-KETCAU", x - 9, dayBm, x + 9, dayBm + 1.6);
                    ChuNhat("KT-KETCAU", x - 7, dayBm + 1.6, x + 7, dayBm + 8.1);
                    foreach (int g in new[] { -1, 1 }) Duong("KT-KETCAU", x + g * 3.5, dayBm + 1.6, x + g * 3.5, dayBm + 8.1);
                    ChuNhat("KT-KETCAU", x - 4, dayBm + 8.1, x + 4, dayBm + 13);
                    Da("KT-KETCAU", new[] { (x - 4, dayBm), (x - 4, -62.0), (x - 6, -68.0), (x + 6, -68.0), (x + 4, -62.0), (x + 4, dayBm) }, false);
                    ChuNhat("KT-KETCAU", x - 5.5, -62, x + 5.5, -30);
                    Duong("KT-MD-TRUC", x, -74, x, dayBm + 18);
                }
                NetCat(-r, truCao, r, truCao);
                Duong("KT-MD-TRUC", 0, -sau * 0.35, 0, truCao - 3 * tl);
                KichThuoc(true, new List<double> { -bm, -xBu, xBu, bm }, -sau - 7 * tl);
                GhiChu(ngang ? $"Trụ ống thép D{So(LanCanThanhNgang.CoTru)}" : "Trụ thép hộp 40×40×2, sơn tĩnh điện", r, truCao * 0.72);
                GhiChu("Hàn góc 3 mm quanh chân trụ", r + 3, dayBm + 2.5);
                GhiChu(ngang ? "Bản mã 120×120×6" : "Bản mã 100×100×6", bm - 3, dayBm / 2);
                GhiChu("4 bu lông nở M8×80", xBu + 5, -45);
                GhiChu("Đá granite 20 trên vữa lót 20", nua - 18, -DayDa / 2);
                VeGhiChu(hh.U1 + 10 * tl, hh.V0, hh.V1);
            };
            return h;
        }
    }
}
