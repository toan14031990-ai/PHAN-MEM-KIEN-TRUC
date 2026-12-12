using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Một dòng so sánh nội lực đầu thanh khung: phần mềm (bộ giải mốc 6) và ETABS, cùng trường hợp tải.</summary>
    public sealed record DongNoiLuc(string Khung, string MaKc, string Nhom, int Thanh2D, string Dau, string TruongHop,
        double NPm, double VPm, double MPm, double NEt, double VEt, double MEt, double SaiSo);

    public sealed record DongNut(string Khung, int Nut2D, string NutEtabs, string Loai, string TruongHop, double[] Pm, double[] Et, double SaiSo);

    /// <summary>Kết quả so sánh một cấu kiện khung (gom mọi trường hợp, hai đầu).</summary>
    public sealed class CauKienSoSanh
    {
        public string Khung { get; set; } = "";
        public string MaKc { get; set; } = "";
        public string Nhom { get; set; } = "";
        public int Thanh2D { get; set; }
        public double SaiSoMax { get; set; }
        public string TruongHop { get; set; } = "";
        public string Muc { get; set; } = "";
    }

    /// <summary>So nội lực, chuyển vị, phản lực ETABS với bộ giải khung phẳng của phần mềm trên CÙNG sơ đồ (mỗi khung ngang).
    /// Nội lực: N có dấu (kéo dương – cùng quy ước ETABS), |V| và |M| (dấu phụ thuộc trục địa phương); sai số = |lệch| / max(1, |phần mềm|) (kN, kNm).
    /// Chuyển vị: uY, uZ có dấu; sai số = |lệch| / max(|phần mềm|, 1 mm). Phản lực: RY, RZ có dấu, |M|.</summary>
    public sealed class SoSanhEtabs
    {
        public List<DongNoiLuc> NoiLuc { get; } = new();
        public List<DongNut> Nut { get; } = new();
        public List<CauKienSoSanh> CauKien { get; } = new();
        public string KhungDienHinh { get; set; } = "";
        public int SoThieuKetQua { get; set; }
        public double SaiSoNoiLucMax => NoiLuc.Count == 0 ? 0 : NoiLuc.Max(d => d.SaiSo);
        public double SaiSoChuyenViMax => Nut.Where(n => n.Loai == "U").Select(n => n.SaiSo).DefaultIfEmpty(0).Max();
        public double SaiSoPhanLucMax => Nut.Where(n => n.Loai == "R").Select(n => n.SaiSo).DefaultIfEmpty(0).Max();

        public static string Muc(double e, NguongE ng) => e <= ng.NoiLucDat ? "TRÙNG" : e <= ng.NoiLucLechNhieu ? "CHÊNH" : "LỆCH NHIỀU";

        public static SoSanhEtabs So(MoHinhEtabs m, IReadOnlyList<(string Ten, double X, SoDoKhung Sd)> khung, BangTenEtabs ten,
            IReadOnlyList<NoiLucE> nlEt, IReadOnlyList<ChuyenViE> uEt, IReadOnlyList<ChuyenViE> rEt, NguongE ng, string khungDienHinh = "")
        {
            var ss = new SoSanhEtabs { KhungDienHinh = khungDienHinh };
            var cases = m.TruongHop.Select(t => t.Ma).ToList();
            // ETABS: (thanh, trường hợp) → trạm đầu nhỏ nhất / lớn nhất
            var theoThanh = nlEt.GroupBy(x => (x.Thanh, x.TruongHop)).ToDictionary(g => g.Key, g => (Dau: g.OrderBy(x => x.Tram).First(), Cuoi: g.OrderBy(x => x.Tram).Last()));
            var uTheo = uEt.GroupBy(x => (x.Nut, x.TruongHop)).ToDictionary(g => g.Key, g => g.First());
            var rTheo = rEt.GroupBy(x => (x.Nut, x.TruongHop)).ToDictionary(g => g.Key, g => g.First());

            foreach (var (tenK, _, sk) in khung)
            {
                var sd = sk.SoDo;
                var g = GiaiKhung.Giai(sd);
                foreach (var ax in m.AnhXa.Where(a => a.Khung == tenK))
                {
                    var t = sd.Thanh[ax.Thanh2D];
                    double l = sd.ChieuDai(t);
                    int idDau = ax.Thanh3D[0], idCuoi = ax.Thanh3D[ax.Thanh3D.Count - 1];
                    var ck = new CauKienSoSanh { Khung = tenK, MaKc = ax.MaKc, Nhom = t.Loai, Thanh2D = t.So };
                    foreach (var c in cases)
                    {
                        int ci = sd.TruongHop.FindIndex(x => x.Ma == c);
                        if (ci < 0) continue;
                        string cE = DungMoHinhEtabs.TenAscii(c);
                        var r = g.KetQua[ci];
                        for (int dau = 0; dau < 2; dau++)
                        {
                            var pm = GiaiKhung.NoiLucTai(r, t.So, dau == 0 ? 0 : l, l);
                            int id = dau == 0 ? idDau : idCuoi;
                            if (!theoThanh.TryGetValue((ten.Thanh[id], cE), out var et)) { ss.SoThieuKetQua++; continue; }
                            // đầu "đầu" của thanh 2D là đầu I của thanh 3D đầu tiên; nếu ETABS đảo chiều thì là trạm cuối
                            bool layCuoi = (dau == 1) ^ ten.Dao[id];
                            var e = layCuoi ? et.Cuoi : et.Dau;
                            double sN = Math.Abs(e.P - pm.N) / Math.Max(1, Math.Abs(pm.N));
                            double sV = Math.Abs(Math.Abs(e.V2) - Math.Abs(pm.V)) / Math.Max(1, Math.Abs(pm.V));
                            double sM = Math.Abs(Math.Abs(e.M3) - Math.Abs(pm.M)) / Math.Max(1, Math.Abs(pm.M));
                            double s = Math.Max(sN, Math.Max(sV, sM));
                            ss.NoiLuc.Add(new DongNoiLuc(tenK, ax.MaKc, t.Loai, t.So, dau == 0 ? "đầu" : "cuối", c, pm.N, pm.V, pm.M, e.P, e.V2, e.M3, s));
                            if (s > ck.SaiSoMax) { ck.SaiSoMax = s; ck.TruongHop = c; }
                        }
                    }
                    ck.Muc = Muc(ck.SaiSoMax, ng);
                    ss.CauKien.Add(ck);
                }
                foreach (var n in sd.Nut)
                {
                    int id = m.AnhXaNut[(tenK, n.So)];
                    string nE = ten.Nut[id];
                    foreach (var c in cases)
                    {
                        int ci = sd.TruongHop.FindIndex(x => x.Ma == c);
                        if (ci < 0) continue;
                        string cE = DungMoHinhEtabs.TenAscii(c);
                        var r = g.KetQua[ci];
                        if (uTheo.TryGetValue((nE, cE), out var u))
                        {
                            double uy = r.ChuyenVi[3 * n.So], uz = r.ChuyenVi[3 * n.So + 1];
                            double s = Math.Max(Math.Abs(u.U2 - uy) / Math.Max(Math.Abs(uy), 1e-3), Math.Abs(u.U3 - uz) / Math.Max(Math.Abs(uz), 1e-3));
                            ss.Nut.Add(new DongNut(tenK, n.So, nE, "U", c, new[] { uy, uz }, new[] { u.U2, u.U3 }, s));
                        }
                        if (n.Goi != LoaiGoi.Khong && r.PhanLuc.TryGetValue(n.So, out var pl) && rTheo.TryGetValue((nE, cE), out var re))
                        {
                            double s = Math.Max(Math.Abs(re.U2 - pl[0]) / Math.Max(1, Math.Abs(pl[0])), Math.Abs(re.U3 - pl[1]) / Math.Max(1, Math.Abs(pl[1])));
                            s = Math.Max(s, Math.Abs(Math.Abs(re.R1) - Math.Abs(pl[2])) / Math.Max(1, Math.Abs(pl[2])));
                            ss.Nut.Add(new DongNut(tenK, n.So, nE, "R", c, pl.ToArray(), new[] { re.U2, re.U3, re.R1 }, s));
                        }
                    }
                }
            }
            return ss;
        }
    }
}
