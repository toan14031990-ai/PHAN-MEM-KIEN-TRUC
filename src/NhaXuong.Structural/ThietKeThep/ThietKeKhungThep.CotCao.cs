using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.NoiLuc;
using static NhaXuong.Structural.ThietKeThep.KiemTraCauKienI;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Cột cao của khung thép một tầng: cỡ cột lớn, thanh chống giữa cột, câu báo giới hạn.</summary>
    public sealed partial class ThietKeKhungThep
    {
        /// <summary>Cột I của xưởng một tầng có thêm bậc cỡ lớn; cột hình H và xưởng nhiều tầng dùng bảng riêng.</summary>
        private static bool CoCoLon(LuotPhanTich lp, LoaiCauKien l) =>
            l is LoaiCauKien.CotBien or LoaiCauKien.CotGiua && !lp.M.KetCau.NhieuTang && !ThepHinhH.Dung(lp.M.CongTrinh.KhoiNha);

        /// <summary>Cột tổ hợp cỡ lớn: h tới 1600, b tới 600, bản tới 20/40 mm.</summary>
        private IEnumerable<TietDienKc> ThuVienCotLon()
        {
            var tv = _c.ThuVien.I;
            return ToHopI(tv.H.Where(h => h >= 600).Concat(new double[] { 1300, 1400, 1500, 1600 }).ToList(),
                tv.B.Where(b => b >= 250).Concat(new double[] { 450, 500, 550, 600 }).ToList(),
                tv.Tw.Where(t => t >= 8).Concat(new double[] { 14, 16, 20 }).ToList(),
                tv.Tf.Where(t => t >= 12).Concat(new double[] { 28, 32, 36, 40 }).ToList());
        }

        /// <summary>Cỡ có hệ số sử dụng nhỏ nhất trong các cỡ nặng (chỗ không đạt đã cần tới cỡ nặng).</summary>
        private (TietDienKc Td, TietDienKc? Nach) GanDatNhat(LuotPhanTich lp, LoaiCauKien l)
        {
            var ds = UngVien(lp, l, true).OrderByDescending(x => x.W).ToList();
            double uTot = double.MaxValue; var tot = ds[0];
            foreach (var x in ds.Take(Math.Max(60, ds.Count / 10)))
            {
                var (u, _, _) = KiemTraNhom(lp, l, x.Td, x.Nach, true, uTot);
                if (u < uTot) { uTot = u; tot = x; }
            }
            return (tot.Td, tot.Nach);
        }

        /// <summary>
        /// Vòng chọn chỉ cho tăng nên cột cỡ lớn có thể dừng ở cỡ thừa. Thử lại cỡ nhẹ hơn, giải lại khung, giữ khi mọi cấu kiện vẫn đạt.
        /// </summary>
        private LuotPhanTich GiamCot(CongTrinh ct, LuotPhanTich lp, List<LoaiCauKien> loaiCo, KetQuaThietKeThep kq)
        {
            double uMax = _c.HeSoSuDung.ToiDa;
            foreach (var l in loaiCo.Where(l => CoCoLon(lp, l)))
            {
                double wCu = Nang(lp, l);
                for (int lan = 0; lan < 6; lan++)
                {
                    if (Chon(lp, l, 0, true) is not { } r || r.W >= wCu - 1) break;
                    var cu = (Td: HienCo(lp.M.KetCau, l), Nach: VatHienCo(lp.M.KetCau, l));
                    GhiVaoMoHinh(ct, l, r.Td, r.Nach);
                    var moi = PhanTich(ct);
                    if (loaiCo.All(k => KiemTraNhom(moi, k, HienCo(moi.M.KetCau, k), VatHienCo(moi.M.KetCau, k), true, k == l ? uMax : 1).U <= (k == l ? uMax : 1)))
                    {
                        kq.NhatKy.Add($"Giảm {TenNhom(l)}: {TenTd(cu.Td, cu.Nach)} → {TenTd(r.Td, r.Nach)}, giải lại khung vẫn đạt");
                        lp = moi; wCu = r.W; continue;
                    }
                    GhiVaoMoHinh(ct, l, cu.Td, cu.Nach);
                    break;
                }
            }
            return lp;

            double Nang(LuotPhanTich x, LoaiCauKien l)
            {
                var td = HienCo(x.M.KetCau, l); var n = VatHienCo(x.M.KetCau, l);
                var cv = l == LoaiCauKien.CotBien ? x.M.KetCau.Cot.FirstOrDefault(c => c.TietDienChan != null) : null;
                return KhoiLuong(td, n, cv == null ? 0 : (cv.ZHetVat - cv.ZBatDauVat) / cv.ChieuDai);
            }
        }

        /// <summary>Câu báo khi cỡ lớn nhất vẫn không đạt: thiếu ở điều kiện nào, đổi gì.</summary>
        private static string GoiYKhongDat(LuotPhanTich lp, KetQuaNhom nh)
        {
            double cao = lp.CauKien.Where(c => c.Loai == nh.Loai).Select(c => c.ChieuDai).DefaultIfEmpty(0).Max();
            bool lac = nh.BienDang.Any(b => b.HeSo > 1);
            string doi = lac && lp.M.KetCau.ChanCot == LienKetGoi.Khop ? "đổi chân cột sang ngàm, giảm bước cột hoặc giảm chiều cao" : "giảm bước cột, giảm nhịp hoặc giảm chiều cao";
            return $"cột cao {S(cao, "0.#")} m, cỡ lớn nhất phần mềm có vẫn không đạt. Gần nhất là {TenTd(nh.TietDien, nh.Nach)}, hệ số sử dụng {S(nh.HeSoMax, "0.##")} ở điều kiện {nh.QuyetDinh}. Nên {doi}.";
        }

        private static readonly string[] OngChong = { "D114x4", "D140x5", "D168x5", "D168x6", "D219x6", "D219x8", "D273x8" };

        /// <summary>
        /// Thanh chống giữa cột: chịu nén dọc nhà bằng lực giữ các cột từ giữa hai khoang giằng dồn về một khoang.
        /// Lực giữ mỗi cột lấy bằng lực cắt quy ước Vf của thanh nén mà nó giữ (TCVN 5575), lực nén lấy cả phần cánh do mô men.
        /// </summary>
        private KetQuaCauKienPhu? ThanhChongCot(LuotPhanTich lp, List<KetQuaNhom> nhom)
        {
            var kc = lp.M.KetCau;
            var ds = kc.ThanhChongCotDs.ToList();
            if (ds.Count == 0) return null;
            double E = _c.VatLieu.E, vf = 0;
            string cot = "";
            foreach (var nh in nhom.Where(n => n.Loai is LoaiCauKien.CotBien or LoaiCauKien.CotGiua))
                foreach (var ck in lp.CauKien.Where(c => c.Loai == nh.Loai && c.DiemGiang.Count > 0))
                {
                    var td = nh.TietDien;
                    double f = _c.VatLieu.FTheoDay(td.Tf), hf = td.H - td.Tf;
                    double nMax = ck.Diem.SelectMany(d => d.NoiLuc).Select(x => Math.Max(0, -x.N) + Math.Abs(x.M) * 1000 / hf).DefaultIfEmpty(0).Max() * 1e3;
                    var moc = ck.DiemGiang.Concat(new[] { 0.0, ck.ChieuDai }).OrderBy(z => z).ToList();
                    double ly = moc.Zip(moc.Skip(1), (a, b) => b - a).Max() * 1000;
                    double phi = TieuChuanThep.Phi(TieuChuanThep.LamDaQuyUoc(ly / Math.Sqrt(td.Iy / td.A), f, E), LoaiDuongCong.C);
                    double v = 7.15e-6 * (2330 - E / f) * nMax / phi;
                    if (v > vf) { vf = v; cot = $"{ck.Ma} khung {ck.Khung}: N + M/h = {S(nMax / 1e3, "0")} kN, φy = {S(phi, "0.###")}"; }
                }
            // Số cột dồn về một khoang giằng: các khung không nằm ở khoang giằng, tính tới khoang gần nhất.
            var xk = kc.KhungNgang.Select(k => k.X).Distinct().ToList();
            var gan = xk.Where(x => !kc.KhoangGiang.Any(g => x >= g.X0 - 1 && x <= g.X1 + 1))
                .GroupBy(x => { var g = kc.KhoangGiang.OrderBy(k => Math.Min(Math.Abs(k.X0 - x), Math.Abs(k.X1 - x))).First(); return (g.X0, x < g.X0); });
            int soCot = Math.Max(1, gan.Select(g => g.Count()).DefaultIfEmpty(0).Max());
            double n = vf * soCot, l = ds.Max(t => t.ChieuDai);

            var kq = new KetQuaCauKienPhu { Ten = "Thanh chống giữa cột", SoBo = kc.ThanhChongCot.Ten };
            List<MucKiemTra> KiemTra(TietDienKc t)
            {
                double f = _c.VatLieu.FTheoDay(t.Tw), i = Math.Sqrt(Math.Min(t.Ix, t.Iy) / t.A), lam = l / i;
                double phi = TieuChuanThep.Phi(TieuChuanThep.LamDaQuyUoc(lam, f, E), LoaiDuongCong.B), gc = _c.GammaC.Giang, s = n / (phi * t.A);
                return new List<MucKiemTra>
                {
                    new() { Nhom = NhomKiemTra.OnDinhTongThe, Ten = "Ổn định chịu nén", GiaTri = s, GioiHan = f * gc, DonVi = "MPa",
                        CongThuc = $"N = {S(n / 1e3, "0.#")} kN; σ = N/(φ·A) = {S(n, "0")}/({S(phi, "0.###")}·{S(t.A, "0")}) = {S(s, "0.#")} MPa ≤ f·γc = {S(f * gc, "0.#")} MPa" },
                    new() { Nhom = NhomKiemTra.DoManh, Ten = "Độ mảnh thanh nén", GiaTri = lam, GioiHan = _c.DoManhGioiHan.GiangNen,
                        CongThuc = $"λ = l/i = {S(l, "0")}/{S(i, "0.#")} = {S(lam, "0.#")} ≤ {S(_c.DoManhGioiHan.GiangNen)}" },
                };
            }
            var chon = kc.ThanhChongCot;
            if (TuChon && KiemTra(chon).Any(m => m.HeSo > _c.HeSoSuDung.ToiDa))
            {
                var tv = OngChong.Select(DungKetCau.DocTenTietDien).Where(t => t.A > 0).ToList();
                chon = tv.FirstOrDefault(t => KiemTra(t).All(m => m.HeSo <= _c.HeSoSuDung.ToiDa)) ?? tv[tv.Count - 1];
            }
            kq.Td = chon; kq.TietDien = chon.Ten;
            kq.Muc.AddRange(KiemTra(chon));
            kq.SoLieu.Add($"Lực giữ một cột Vf = 7,15·10⁻⁶·(2330 − E/f)·N/φ = {S(vf / 1e3, "0.##")} kN ({cot}); {soCot} cột dồn về một khoang giằng: N = {S(n / 1e3, "0.##")} kN; chiều dài thanh = bước cột {S(l / 1000, "0.##")} m.");
            kq.GhiChu = "Lực giữ theo lực cắt quy ước của thanh nén (TCVN 5575). Cộng đủ các cột, không giảm theo số cột." + (kq.Dat ? "" : " KHÔNG có ống trong thư viện đạt: thêm khoang giằng.");
            return kq;
        }
    }
}
