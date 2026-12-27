using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.NoiLuc;
using static NhaXuong.Structural.ThietKeThep.KiemTraCauKienI;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Xưởng nhiều tầng: cột kiểm tra theo từng đoạn tầng, dầm sàn chính (theo nội lực khung), dầm sàn phụ (dầm đơn giản).</summary>
    public sealed partial class ThietKeKhungThep
    {
        /// <summary>Cột khung nhiều tầng: mỗi tầng một cấu kiện (đoạn giữa hai cao độ tim dầm sàn). μ theo độ cứng dầm (sàn hoặc kèo) nối vào đỉnh đoạn.</summary>
        private void CotNhieuTang(LuotPhanTich lp, SoDoKhung sk, PhanTichNoiLuc pt, PhanTuTinh p, CotDinhVi cot, List<PhanTuTinh> cotPt, List<double> zSan)
        {
            var kk = sk.KhungKc!; var kc = lp.M.KetCau;
            var loai = cot.Loai == LoaiCot.Giua ? LoaiCauKien.CotGiua : LoaiCauKien.CotBien;
            var moc = new List<double> { p.Z0 };
            moc.AddRange(zSan.Where(z => z > p.Z0 + 0.1 && z < p.Z1 - 0.1));
            moc.Add(p.Z1);
            int j = cotPt.IndexOf(p);
            double cosA = lp.Lap.Mai.CosAlpha;
            var kcCot = kc.Cot.FirstOrDefault(c => c.Cot == cot);
            // Tại chỗ giật cấp có hai điểm cùng cao độ: điểm thuộc đoạn dưới nằm trên tim đoạn dưới và dùng tiết diện đầy đủ.
            double ThamSoVat(DiemTinh d) => kcCot == null || kcCot.ChiVatTangTren && Math.Abs(d.Y * 1000 - kcCot.YTai(d.Z * 1000)) > 1 ? 1 : kcCot.ThamSoVat(d.Z * 1000);
            for (int i = 0; i + 1 < moc.Count; i++)
            {
                double za = moc[i], zb = moc[i + 1];
                bool tren = i + 2 == moc.Count;
                var ck = new CauKienKhung
                {
                    Ma = $"C-{cot.TrucDoc}/T{i + 1}", Khung = kk.Ten, Loai = loai, ChieuDai = zb - za,
                    ChanNgam = i > 0 || kc.ChanCot == LienKetGoi.Ngam,
                    KhongVat = kcCot?.TietDienChan == null || kcCot.ZBatDauVat / 1000 >= zb - 1e-3,
                };
                var ds = pt.Diem.Select((d, ii) => (d, ii)).Where(x => x.d.PhanTu == p.Ma && x.d.Z >= za - 1e-6 && x.d.Z <= zb + 1e-6).OrderBy(x => x.d.Z)
                    .Select(x => (x.ii, new DiemCauKien { S = x.d.Z - za, ThamSoVat = ThamSoVat(x.d), ViTri = $"{ck.Ma}, z = {S(x.d.Z, "0.##")} m" })).ToList();
                if (ds.Count == 0) continue;
                GanNoiLuc(ck, pt, ds);
                foreach (var v in kk.Vai.Where(v => Math.Abs(v.YCot / 1000 - p.Y0) < 0.005 && v.ZVai / 1000 > za && v.ZVai / 1000 < zb)) ck.DiemGiang.Add(v.ZVai / 1000 - za);
                double tong = 0;
                foreach (var q in new[] { j - 1, j + 1 }.Where(q => q >= 0 && q < cotPt.Count))
                {
                    double l = Math.Abs(cotPt[q].Y0 - p.Y0) * 1000;
                    if (tren) tong += kc.Keo.Ix / (l / cosA);
                    else if (kc.DamSanCung) tong += kc.DamChinhSan.Ix / l;
                }
                ck.TongIsTrenLs = tong;
                if (tong <= 0) { ck.Lx = 2 * ck.ChieuDai; ck.CanCuLx = $"dầm sàn gác khớp: cột liên tục, lx = 2·h tầng = {S(ck.Lx, "0.###")} m (thiên an toàn)"; }
                lp.CauKien.Add(ck);
            }
        }

        /// <summary>Dầm sàn chính: mỗi nhịp (giữa hai gối cột / cột hồi) mỗi tầng một cấu kiện. Cánh trên giằng bởi bản sàn,
        /// ổn định tổng thể kiểm tra với ly = bước dầm phụ (thanh chống xiên cánh dưới tại dầm phụ).</summary>
        private void DamSanKhung(LuotPhanTich lp, SoDoKhung sk, PhanTichNoiLuc pt)
        {
            var kk = sk.KhungKc!; var sd = sk.SoDo;
            double buocPhu = (lp.M.CongTrinh.KhoiNha.NhieuTang?.BuocDamPhu ?? QuyTacNhieuTang.BuocDamPhu) / 1000;
            var ysPhu = lp.M.KetCau.DamSanPhu.Select(d => Math.Round(d.Y0)).Distinct().OrderBy(y => y).ToList();
            if (ysPhu.Count > 1) buocPhu = ysPhu.Zip(ysPhu.Skip(1), (a, b) => (b - a) / 1000).Max();
            foreach (var dp in sk.PhanTu.Where(p => p.Loai == "DamSanXuong"))
            {
                var goi = sk.PhanTu.Where(c => c.Loai is "Cot" or "CotHoi" && c.Dung && dp.Z0 >= Math.Min(c.Z0, c.Z1) - 1e-3 && dp.Z0 <= Math.Max(c.Z0, c.Z1) + 1e-3 && c.Y0 >= dp.Y0 - 1e-6 && c.Y0 <= dp.Y1 + 1e-6)
                    .Select(c => (c.Y0, Ten: c.Loai == "Cot" ? c.Ma.Replace("C-", "") : "H")).GroupBy(c => Math.Round(c.Y0, 3)).Select(g => g.First()).OrderBy(c => c.Y0).ToList();
                for (int i = 0; i + 1 < goi.Count; i++)
                {
                    double ya = goi[i].Y0, yb = goi[i + 1].Y0, L = yb - ya;
                    if (L < 0.5) continue;
                    var ck = new CauKienKhung
                    {
                        Ma = $"D{dp.Ma.Replace("SX", "S")}-{goi[i].Ten}{goi[i + 1].Ten}", Khung = kk.Ten, Loai = LoaiCauKien.DamSan, ChieuDai = L, Lx = L,
                        CanCuLx = $"dầm sàn: lx = nhịp giữa hai gối = {S(L, "0.###")} m", LyCanhTren = buocPhu, LyCanhDuoi = buocPhu,
                        // Dầm phụ gác lên dầm chính giằng ngoài mặt phẳng tại mỗi điểm gác (ly = bước dầm phụ).
                        DiemGiang = ysPhu.Select(y => y / 1000 - ya).Where(s0 => s0 > 1e-3 && s0 < L - 1e-3).ToList(),
                    };
                    if (ck.DiemGiang.Count == 0 && buocPhu > 0 && buocPhu < L) for (double s0 = buocPhu; s0 < L - 1e-3; s0 += buocPhu) ck.DiemGiang.Add(s0);
                    var ds = new List<(int, DiemCauKien)>();
                    for (int k = 0; k < pt.Diem.Count; k++)
                    {
                        var d = pt.Diem[k];
                        if (d.PhanTu != dp.Ma || d.Y < ya - 1e-6 || d.Y > yb + 1e-6) continue;
                        ds.Add((k, new DiemCauKien { S = d.Y - ya, ViTri = $"{ck.Ma} khung {kk.Ten}, y = {S(d.Y, "0.##")} m" }));
                    }
                    if (ds.Count == 0) continue;
                    GanNoiLuc(ck, pt, ds);
                    lp.CauKien.Add(ck);
                }
            }
        }

        /// <summary>Độ võng dầm sàn chính (tương đối so với hai gối), giới hạn L/400.</summary>
        private void BienDangDamSan(LuotPhanTich lp, SoDoKhung sk, PhanTichNoiLuc pt)
        {
            var kk = sk.KhungKc!; var sd = sk.SoDo; var kc = lp.M.KetCau;
            foreach (var dp in sk.PhanTu.Where(p => p.Loai == "DamSanXuong"))
            {
                var nut = dp.Thanh.SelectMany(t => new[] { sd.Thanh[t].NutDau, sd.Thanh[t].NutCuoi }).Distinct().Select(n => sd.Nut[n]).OrderBy(n => n.Y).ToList();
                var goiY = sk.PhanTu.Where(c => c.Loai is "Cot" or "CotHoi" && c.Dung && dp.Z0 >= Math.Min(c.Z0, c.Z1) - 1e-3 && dp.Z0 <= Math.Max(c.Z0, c.Z1) + 1e-3).Select(c => c.Y0).OrderBy(y => y).ToList();
                var goi = nut.Where(n => goiY.Any(y => Math.Abs(y - n.Y) < 1e-4)).ToList();
                for (int i = 0; i + 1 < goi.Count; i++)
                {
                    var a = goi[i]; var b = goi[i + 1];
                    if (b.Y - a.Y < 0.5) continue;
                    var kq = new KetQuaBienDang { Khung = kk.Ten, Ten = $"Độ võng dầm sàn {dp.Ma.Replace("SX", "tầng ")} nhịp y = {S(a.Y, "0.##")}–{S(b.Y, "0.##")} m", Nhom = LoaiCauKien.DamSan, ChieuDai = (b.Y - a.Y) * 1000, MauSo = QuyTacNhieuTang.VongDamChinh, IGoc = kc.DamChinhSan.Ix };
                    foreach (var th in pt.ToHopTieuChuan)
                    {
                        var u = ChuyenViToHop(pt, th);
                        double ua = u[3 * a.So + 1], ub = u[3 * b.So + 1];
                        foreach (var n in nut.Where(n => n.Y > a.Y + 1e-6 && n.Y < b.Y - 1e-6))
                        {
                            double rel = Math.Abs(u[3 * n.So + 1] - (ua + (ub - ua) * (n.Y - a.Y) / (b.Y - a.Y))) * 1000;
                            if (rel > kq.GiaTri) { kq.GiaTri = rel; kq.ToHop = th.Ma; kq.ViTri = $"y = {S(n.Y, "0.##")} m"; }
                        }
                    }
                    lp.BienDang.Add(kq);
                }
            }
        }

        /// <summary>Dầm sàn phụ: dầm đơn giản nhịp = bước khung lớn nhất, tải trên dải = khoảng cách dầm phụ lớn nhất.
        /// Nội lực không phụ thuộc tiết diện khung nên tính trực tiếp (q·L²/8, q·L/2), độ võng 5qL⁴/(384EI) ≤ L/250.</summary>
        private void DamPhuSan(LuotPhanTich lp)
        {
            var kc = lp.M.KetCau;
            if (kc.DamSanPhu.Count == 0 || kc.DamPhuSan.A <= 0) return;
            double L = kc.DamSanPhu.Max(d => d.ChieuDai) / 1000;
            var ys = kc.DamSanPhu.Select(d => Math.Round(d.Y0)).Distinct().OrderBy(y => y).ToList();
            double s = ys.Count > 1 ? ys.Zip(ys.Skip(1), (a, b) => (b - a) / 1000).Max() : 3;
            var lop = NhaXuong.Structural.TaiTrong.TinhTinhTai.LopSanXuong(lp.Lap);
            double gTc = lop.Sum(x => x.G), gTt = lop.Sum(x => x.G * lp.Lap.GammaNhom(x.Nhom));
            double p = lp.M.KienTruc.NhieuTang?.HoatTaiSan ?? QuyTacNhieuTang.HoatTaiSan;
            double gfP = p < 2 ? 1.3 : 1.2;
            double qTt = (gTt + gfP * p) * s, qTc = (gTc + p) * s;
            var ck = new CauKienKhung
            {
                Ma = "DP (dầm phụ điển hình)", Khung = "sàn", Loai = LoaiCauKien.DamPhu, ChieuDai = L, Lx = L,
                CanCuLx = $"dầm đơn giản gác lên dầm chính, nhịp L = {S(L, "0.###")} m, dải tải {S(s, "0.##")} m; q = (Σgγf + γf·p)·s = ({S(gTt, "0.##")} + {S(gfP)}·{S(p)})·{S(s, "0.##")} = {S(qTt, "0.##")} kN/m",
                LyCanhTren = s, LyCanhDuoi = L, ToHop = { "TT + HTSX (dầm đơn giản)" },
            };
            for (int i = 0; i <= 8; i++)
            {
                double x = L * i / 8;
                ck.Diem.Add(new DiemCauKien { S = x, ViTri = $"dầm phụ, x = {S(x, "0.##")} m", NoiLuc = new[] { new NoiLucDiem(0, qTt * x * (L - x) / 2, qTt * (L / 2 - x)) } });
            }
            lp.CauKien.Add(ck);
            double i0 = kc.DamPhuSan.Ix, e = kc.DamPhuSan.E > 0 ? kc.DamPhuSan.E : 210000;
            lp.BienDang.Add(new KetQuaBienDang
            {
                Khung = "sàn", Ten = "Độ võng dầm sàn phụ (5qL⁴/384EI, tải tiêu chuẩn)", Nhom = LoaiCauKien.DamPhu, ViTri = "giữa nhịp", ChieuDai = L * 1000,
                MauSo = QuyTacNhieuTang.VongDamPhu, ToHop = "TT + HTSX tiêu chuẩn", IGoc = i0, GiaTri = 5 * qTc * Math.Pow(L * 1000, 4) / (384 * e * i0),
            });
        }
    }
}
