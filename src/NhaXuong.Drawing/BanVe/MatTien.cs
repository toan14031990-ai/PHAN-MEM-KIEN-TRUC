using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Trang trí mặt tiền: khung cổng ốp alu quanh cửa chính, mảng nền tối, lam nhôm đứng, dải ốp nối các ô cửa, vạch màu, logo.
    /// Tính một chỗ để mặt đứng, mặt bằng CAD và mô hình SketchUp khớp nhau. S là toạ độ dọc mặt nhà (X với mặt dọc, Y với mặt hồi), Z là cao độ, mm.
    /// Mọi thứ gắn ngoài mặt tường, không đổi cửa và không đổi kết cấu.</summary>
    public sealed partial class MatTien
    {
        /// <summary>Khung cổng: bề rộng viền, độ nhô khỏi mặt tường.</summary>
        public const double VienRong = 500, VienNho = 700;
        /// <summary>Lam nhôm hộp: rộng, sâu, bước.</summary>
        public const double LamRong = 60, LamSau = 150, LamBuoc = 300;
        public const double VachCao = 150;
        /// <summary>Mẫu vách kính: viền ngang cao, độ nhô; trụ ốp đá cạnh cửa.</summary>
        public const double VienKinhCao = 550, VienKinhNho = 400, TruRong = 700, TruNho = 900;
        /// <summary>Mẫu mảng chéo: bề rộng chân chéo đo ngang, bước và bề rộng lam chéo.</summary>
        public const double ChanCheoRong = 1100, LamCheoBuoc = 650, LamCheoRong = 90;
        private const double Ho = 150;

        public readonly record struct O(double S0, double S1, double Z0, double Z1)
        {
            public double Rong => S1 - S0;
            public double Cao => Z1 - Z0;
            public bool Cat(O b, double ho = 0) => S0 < b.S1 + ho && S1 > b.S0 - ho && Z0 < b.Z1 + ho && Z1 > b.Z0 - ho;
        }

        /// <summary>Trục của mặt tiền và hướng ra ngoài.</summary>
        public string Truc { get; private set; } = "";
        public Diem2 Ra { get; private set; }
        /// <summary>Phạm vi ngoài của khung cổng (từ cốt sân đến đỉnh khung).</summary>
        public O Khung { get; private set; }
        /// <summary>Lòng khung, từ đỉnh tường xây trở lên: nền tấm ốp tối.</summary>
        public O Nen { get; private set; }
        /// <summary>Mẫu đã dựng; mẫu chọn mà không đủ chỗ thì là khung cổng.</summary>
        public MauMatTien Mau { get; private set; } = MauMatTien.KhungCong;
        /// <summary>Độ nhô của viền, khung khỏi mặt tường.</summary>
        public double Nho => Mau == MauMatTien.VachKinh ? VienKinhNho : VienNho;
        /// <summary>Phía có chân chéo (mẫu mảng chéo) hoặc chân viền (mẫu vách kính): −1 là phía S nhỏ, +1 phía S lớn.</summary>
        public int Ben { get; private set; } = -1;
        /// <summary>Độ ngả của chân chéo từ cốt sân đến đỉnh khung, mm theo phương ngang; đỉnh ngả ra ngoài.</summary>
        public double Nga { get; private set; }
        /// <summary>Trụ ốp đá cạnh cửa chính, mẫu vách kính.</summary>
        public O? Tru { get; private set; }
        /// <summary>Nắp đố trên phần kính ốp, mẫu vách kính.</summary>
        public List<O> Do { get; } = new();
        /// <summary>Lam chéo song song chân chéo: điểm dưới, điểm trên, tim lam.</summary>
        public List<(double S0, double Z0, double S1, double Z1)> LamCheo { get; } = new();
        public List<O> Lam { get; } = new();
        public List<O> DaiOp { get; } = new();
        public List<O> Vach { get; } = new();
        /// <summary>Khung chữ logo; null = không đủ chỗ. TrongKhung: chữ sáng trên nền tối, ngược lại chữ đậm trên tường.</summary>
        public O? Logo { get; private set; }
        public bool LogoTrongKhung { get; private set; }

        /// <summary>Khối lượng trang trí mặt tiền cho dự toán (mô tả kiểu dự toán, đơn vị, diễn giải, giá trị). Cùng hình với bản vẽ và SketchUp.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> KhoiLuong()
        {
            static string M(double mm) => (mm / 1000).ToString("0.00", new System.Globalization.CultureInfo("vi-VN"));
            var kq = new List<(string, string, string, double)>();
            const string alu = "Cung cấp, lắp dựng ốp tấm nhôm composite (alu)";
            var k = Khung;
            if (Mau != MauMatTien.KhungCong)
            {
                var v = VienKhung().ToList(); double dt = 0, cv = 0;
                for (int i = 0; i < v.Count; i++)
                {
                    var p = v[i]; var q = v[(i + 1) % v.Count];
                    dt += p.S * q.Z - q.S * p.Z;
                    if (p.Z > k.Z0 + 1 || q.Z > k.Z0 + 1) cv += Math.Sqrt((p.S - q.S) * (p.S - q.S) + (p.Z - q.Z) * (p.Z - q.Z));
                }
                dt = Math.Abs(dt) / 2;
                string ten = Mau == MauMatTien.VachKinh ? "viền màu mặt tiền" : "khung và mảng chéo mặt tiền";
                kq.Add(($"{alu} {ten}, kể cả khung xương", "m2", $"Mặt trục {Truc} – mặt trước, đo theo hình", dt / 1e6));
                kq.Add(($"{alu} {ten}, kể cả khung xương", "m2", $"Mặt trục {Truc} – mặt bên: ΣL {M(cv)} × nhô {M(Nho)}", cv * Nho / 1e6));
                if (Mau == MauMatTien.VachKinh)
                {
                    if (DienTichNen > 0) kq.Add(("Cung cấp, lắp dựng kính ốp màu tối nối các ô vách kính, kể cả nắp đố", "m2", $"Mặt trục {Truc}: {M(Nen.Rong)} × {M(Nen.Cao)} trừ cửa", DienTichNen / 1e6));
                    if (Tru is { } tr) kq.Add(("Trụ mặt tiền ốp đá", "m2", $"Mặt trục {Truc}: ({M(TruRong)} + 2 × {M(TruNho)}) × {M(tr.Cao)}", (TruRong + 2 * TruNho) * tr.Cao / 1e6));
                }
                else
                {
                    kq.Add(($"{alu} màu tối nền lòng khung", "m2", $"Mặt trục {Truc}: lòng khung trừ cửa", DienTichNen / 1e6));
                    double lc = LamCheo.Sum(q => Math.Sqrt((q.S1 - q.S0) * (q.S1 - q.S0) + (q.Z1 - q.Z0) * (q.Z1 - q.Z0)));
                    if (lc > 0) kq.Add(($"Cung cấp, lắp dựng lam nhôm hộp chéo {LamCheoRong:0}x{LamSau:0} mặt tiền", "m", $"Mặt trục {Truc}: {LamCheo.Count} thanh, ΣL {M(lc)}", lc / 1000));
                }
            }
            else if (k.Rong > 0 && k.Cao > 0)
            {
                double ngang = k.Rong - 2 * VienRong, caoTrong = k.Cao - VienRong;
                kq.Add(($"{alu} khung cổng mặt tiền, kể cả khung xương", "m2",
                    $"Mặt trục {Truc} – mặt viền: 2 chân {M(VienRong)} × {M(k.Cao)} + đầu {M(ngang)} × {M(VienRong)}", (2 * VienRong * k.Cao + ngang * VienRong) / 1e6));
                kq.Add(($"{alu} khung cổng mặt tiền, kể cả khung xương", "m2",
                    $"Mặt trục {Truc} – mặt bên nhô {M(VienNho)}: ngoài 2 × {M(k.Cao)} + đỉnh {M(k.Rong)}; trong 2 × {M(caoTrong)} + đáy đầu {M(ngang)}",
                    (2 * k.Cao + k.Rong + 2 * caoTrong + ngang) * VienNho / 1e6));
            }
            if (Mau == MauMatTien.KhungCong && Nen.Rong > 0 && Nen.Cao > 0)
                kq.Add(($"{alu} màu tối nền lòng khung cổng", "m2", $"Mặt trục {Truc}: {M(Nen.Rong)} × {M(Nen.Cao)}", Nen.Rong * Nen.Cao / 1e6));
            foreach (var d in DaiOp)
                kq.Add(($"{alu} dải ốp nối các ô cửa mặt tiền", "m2", $"Mặt trục {Truc}: {M(d.Rong)} × {M(d.Cao)}", d.Rong * d.Cao / 1e6));
            if (Vach.Count > 0)
                kq.Add(($"{alu} vạch màu nhấn mặt tiền", "m2", $"Mặt trục {Truc}: {Vach.Count} đoạn, ΣL {M(Vach.Sum(v => v.Rong))} × {M(VachCao)}", Vach.Sum(v => v.Rong * v.Cao) / 1e6));
            if (Lam.Count > 0)
                kq.Add(($"Cung cấp, lắp dựng lam nhôm hộp đứng {LamRong:0}x{LamSau:0} mặt tiền", "m", $"Mặt trục {Truc}: {Lam.Count} thanh, ΣL {M(Lam.Sum(o => o.Cao))}", Lam.Sum(o => o.Cao) / 1000));
            if (Logo != null)
                kq.Add(("Gia công, lắp đặt chữ logo nổi mặt tiền", "bộ", $"Mặt trục {Truc}: khung chữ {M(Logo.Value.Rong)} × {M(Logo.Value.Cao)}", 1));
            return kq;
        }

        /// <summary>Hướng từ mặt tiền ra đường: phía có văn phòng ngoài xưởng; không có thì mặt có nhiều cửa cuốn, ưu tiên đầu hồi, tránh mặt có dốc xe.</summary>
        public static Diem2 HuongRa(MoHinhDaDung m)
        {
            var n = m.KienTruc.Nen;
            return HuongMatTien.Ra(m.KienTruc, n.XMin, n.YMin, n.XMax, n.YMax);
        }

        /// <summary>null = tắt trang trí, mặt tiền là văn phòng ngoài xưởng, người dùng đã tự khai vùng ốp ở mặt này, hoặc không đủ chỗ dựng khung.</summary>
        public static MatTien? Dung(MoHinhDaDung m, ChuanBanVe c)
        {
            var kt = m.KienTruc;
            if (!KichThuocCoBan.CoMatTien(m.CongTrinh) || kt.VungVanPhong is { NgoaiXuong: true }) return null;
            var ra = HuongRa(m); bool theoX = Math.Abs(ra.Y) > 0.5;
            var tuong = kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.PhapTuyenTrong.Nhan(ra) < -0.9).ToList();
            if (tuong.Count == 0) return null;
            string truc = tuong.OrderByDescending(w => w.ChieuDai).First().Truc;
            tuong = tuong.Where(w => w.Truc == truc).ToList();
            if (kt.OpTrangTri.Any(o => o.Truc == truc)) return null;
            double Sa(Diem2 p) => theoX ? p.X : p.Y;
            double a = tuong.Min(w => Math.Min(Sa(w.Dau), Sa(w.Cuoi))), b = tuong.Max(w => Math.Max(Sa(w.Dau), Sa(w.Cuoi))), l = b - a, giua = (a + b) / 2;
            if (l < 9000) return null;
            var mai = kt.Mai; double zSan = kt.Nen.CotNgoaiNha, zXay = tuong.Max(w => w.CaoXay);
            double yBien = Sa(new Diem2(1, 0)) > 0.5 ? tuong[0].Dau.Y : 0;
            double Dinh(double s) => mai.ZDinhTuong(mai.Zt(Math.Max(mai.YMin, Math.Min(mai.YMax, theoX ? yBien : s))));
            // Mặt mái gãy nhiều nhịp: chỗ thấp nhất trong khoảng, không chỉ ở hai đầu.
            double DinhThap(double s0, double s1) => Enumerable.Range(0, 21).Min(i => Dinh(s0 + (s1 - s0) * i / 20));
            if (zXay >= DinhThap(a, b) - 1500) zXay = Math.Min(zXay, 0); // tường xây tới mái: tấm ốp chạy từ nền

            double Tang(int t) => kt.NhieuTang is { } nt ? (t <= 1 ? 0 : nt.ZTang(Math.Min(t, nt.SoTang))) : m.CongTrinh.KhoiVanPhong is { } vp && t > 1 ? vp.CotNenTang1 + Enumerable.Range(1, t - 1).Sum(vp.CaoTang) : 0;
            var cua = kt.Cua.Where(q => q.Tuong != null && tuong.Contains(q.Tuong)).Select(q => (Cua: q, O: HinhCua(q))).ToList();
            O HinhCua(CuaDinhVi q) { double s = Sa(q.Tam), z = Tang(q.Tang) + q.CaoDoBau; return new O(s - q.Rong / 2, s + q.Rong / 2, z, z + q.Cao); }
            var lo = cua.Select(q => q.O).ToList();
            var md = c.MatDung;
            double DinhCanopy(CuaDinhVi q, O o) => md.Canopy && q.LaCuaXe && q.Tang == 1 ? o.Z1 + md.CanopyCachCua + md.CanopyCao : o.Z1;

            // Cửa chính: cửa xe gần giữa nhất. Nhiều cửa xe mà khoảng giữa rộng thì khung đứng ở giữa nhà.
            var xe = cua.Where(q => q.Cua.LaCuaXe && q.Cua.Tang == 1).OrderBy(q => Math.Abs(q.O.S0 + q.O.S1 - 2 * giua)).ToList();
            O? chinh = xe.Count > 0 ? xe[0].O : null;
            double trai = xe.Where(q => q.O.S1 <= giua).Select(q => q.O.S1).DefaultIfEmpty(a).Max(), phai = xe.Where(q => q.O.S0 >= giua).Select(q => q.O.S0).DefaultIfEmpty(b).Min();
            if (xe.Count > 1 && !xe.Any(q => q.O.S0 < giua && q.O.S1 > giua) && phai - trai >= Math.Max(9000, l * 0.28)) chinh = null;

            // Mẫu người dùng chọn; không đủ chỗ thì dùng khung cổng ở dưới.
            var tuongO = new Mang(a, b, zSan, zXay, theoX, lo, xe.Select(q => q.O).ToList(), chinh ?? (xe.Count > 0 ? xe[0].O : null), md, DinhThap, cua.Where(q => q.Cua.VatLieu == BoTriKienTruc.VatLieuKinhMatTien).Select(q => q.O).ToList());
            var mauChon = m.CongTrinh.KienTruc?.MauMatTien ?? MauMatTien.VachKinh;
            if (mauChon == MauMatTien.VachKinh && VachKinh(tuongO, truc, ra) is { } vk) return vk;
            if (mauChon == MauMatTien.MangCheo && MangCheo(tuongO, truc, ra) is { } mc) { mc.ThemDaiOp(a, b, zXay, cua, lo, md, DinhThap, DinhCanopy); mc.DatLogo(tuongO); return mc; }

            double tamMuon = chinh is { } ch ? (ch.S0 + ch.S1) / 2 : giua;
            double rongMuon = Math.Min(16000, Math.Max(l * 0.42, chinh is { } c2 ? c2.Rong + 2 * VienRong + 3000 : 7000));
            double rongMin = chinh is { } c3 ? c3.Rong + 2 * VienRong + 800 : 5000;
            (double S0, double S1, double Phat)? tot = null;
            var chan = lo.Select(o => (o.S0 - Ho, o.S1 + Ho)).Concat(kt.Mai.Ong.Where(o => !o.TrongNha && Math.Abs((theoX ? o.Y : o.X) - (theoX ? tuong[0].Dau.Y : tuong[0].Dau.X)) < 1500).Select(o => { double s = Sa(new Diem2(o.X, o.Y)); return (s - 200, s + 200); })).ToList();
            bool Vuong(double s) => chan.Any(q => s < q.Item2 && s + VienRong > q.Item1);
            const double buoc = 100;
            for (double s0 = a + 900; s0 < b - rongMin; s0 += buoc)
            {
                if (chinh is { } k0 && s0 + VienRong + 300 > k0.S0) break;
                if (Vuong(s0)) continue;
                for (double s1 = s0 + rongMin; s1 <= b - 900; s1 += buoc)
                {
                    if (chinh is { } k1 && s1 - VienRong - 300 < k1.S1 || Vuong(s1 - VienRong)) continue;
                    // Không ôm nửa vời một cửa xe khác.
                    if (xe.Any(q => (chinh == null || q.O != chinh) && q.O.S1 > s0 && q.O.S0 < s1)) continue;
                    double phat = 3 * Math.Abs((s0 + s1) / 2 - tamMuon) + Math.Abs(s1 - s0 - rongMuon);
                    // Chân khung không đứng sát cửa xe bên cạnh nếu còn chỗ.
                    foreach (var q in xe.Where(q => chinh == null || q.O != chinh))
                        phat += 4 * Math.Max(0, md.CanopyVuotCua + 300 - (q.O.S1 <= s0 ? s0 - q.O.S1 : q.O.S0 - s1));
                    if (tot == null || phat < tot.Value.Phat) tot = (s0, s1, phat);
                }
            }
            if (tot is not { } t0 || t0.S1 - t0.S0 > l * 0.8) return null;
            var mt = new MatTien { Truc = truc, Ra = ra };
            double zDinh = DinhThap(t0.S0, t0.S1) - (mai.ChanMai == null ? 50 : 0);
            double i0 = t0.S0 + VienRong, i1 = t0.S1 - VienRong;
            double zCao = cua.Where(q => q.O.S1 > i0 && q.O.S0 < i1 && q.Cua.Loai != LoaiCua.Louver).Select(q => DinhCanopy(q.Cua, q.O)).DefaultIfEmpty(Math.Max(zXay, 0) + 300).Max();
            if (zDinh - VienRong < zCao + 100) return null; // mái hiên đã chạm đỉnh tường
            mt.Khung = new O(t0.S0, t0.S1, zSan, zDinh);
            mt.Nen = new O(i0, i1, Math.Max(zXay, 0), zDinh - VienRong);

            var caoChe = mt.ThemDaiOp(a, b, zXay, cua, lo, md, DinhThap, DinhCanopy);
            var mep = new[] { (A: a + 350, B: t0.S0), (A: t0.S1, B: b - 350) };

            // Logo: trong khung nếu đủ cao, không thì trên mảng tường trống rộng nhất bên cạnh.
            var trong = new O(i0, i1, zCao + 300, zDinh - VienRong - 250);
            O? Cho(double s, double z0, double z1, double rongToiDa, IReadOnlyCollection<O> tranh, double ho)
            {
                foreach (double h in new[] { 1600.0, 1400, 1200, 1000, 800, 650 })
                {
                    double w = h * ChuLogo.TyLe;
                    if (w > rongToiDa) continue;
                    for (double z = z1 - h; z >= z0; z -= 100)
                    {
                        var o = new O(s - w / 2, s + w / 2, z, z + h);
                        if (!tranh.Any(q => q.Cat(o, ho))) return o;
                    }
                }
                return null;
            }
            if (trong.Cao > 1200 && Cho((i0 + i1) / 2, trong.Z0, trong.Z1, trong.Rong - 1000, lo, 200) is { Cao: >= 800 } lg) { mt.Logo = lg; mt.LogoTrongKhung = true; }
            else
            {
                var tranh = lo.Concat(mt.DaiOp).Concat(mt.Vach).Concat(caoChe).ToList();
                mt.Logo = mep.OrderByDescending(q => q.B - q.A).Where(q => q.B - q.A > 3500)
                    .Select(q => Cho((q.A + q.B) / 2, zXay + 1200, DinhThap(q.A, q.B) - 800, (q.B - q.A) * 0.7, tranh, 500)).FirstOrDefault(o => o != null);
            }

            // Lam đứng phủ phần nền còn lại của lòng khung, chừa logo và cửa sổ (chớp thông gió nằm sau lam vẫn thoáng).
            double zl0 = zCao + 250, zl1 = zDinh - VienRong;
            int so = (int)Math.Floor((i1 - i0 - LamRong) / LamBuoc); double le = ((i1 - i0) - so * LamBuoc) / 2;
            if (zl1 - zl0 >= 400)
                for (int k = 0; k <= so; k++)
                {
                    double s = i0 + le + k * LamBuoc;
                    var lam = new O(s - LamRong / 2, s + LamRong / 2, zl0, zl1);
                    if (mt.LogoTrongKhung && mt.Logo is { } g && lam.S1 > g.S0 - 350 && lam.S0 < g.S1 + 350) lam = lam with { Z1 = g.Z0 - 350 };
                    if (lam.Cao >= 400) mt.Lam.Add(lam);
                }
            return mt;
        }

        /// <summary>Dải ốp nối các ô cửa cùng hàng ở hai bên khung; trả về vùng cửa xe kể cả mái hiên.</summary>
        private List<O> ThemDaiOp(double a, double b, double zXay, List<(CuaDinhVi Cua, O O)> cua, List<O> lo, MatDungChuan md, Func<double, double, double> DinhThap, Func<CuaDinhVi, O, double> DinhCanopy)
        {
            // Dải ốp ngang: mỗi hàng cửa sổ, chớp nối thành một băng từ khung cổng ra tới góc nhà.
            var mep = new[] { (A: a + 200, B: Khung.S0), (A: Khung.S1, B: b - 200) };
            var caoChe = cua.Where(q => q.Cua.LaCuaXe).Select(q => new O(q.O.S0 - md.CanopyVuotCua, q.O.S1 + md.CanopyVuotCua, q.O.Z0, DinhCanopy(q.Cua, q.O))).ToList();
            foreach (var hang in cua.Where(q => q.Cua.Loai is LoaiCua.CuaSo or LoaiCua.Louver && q.O.Z0 > zXay + 1).GroupBy(q => (Math.Round(q.O.Z0), Math.Round(q.O.Z1))).OrderBy(g => g.Key))
                foreach (var (ma, mb) in mep)
                {
                    var d = new O(ma, mb, hang.Key.Item1, hang.Key.Item2);
                    if (d.Rong < 1500 || !hang.Any(q => q.O.S0 > ma && q.O.S1 < mb) || d.Z1 > DinhThap(ma, mb) - 600) continue;
                    // Cắt băng ở chỗ có cửa hay mái hiên khác cao độ.
                    var tranh = lo.Where(q => !hang.Any(h => h.O == q)).Concat(caoChe).Where(q => q.Cat(d, 250)).Select(q => (q.S0 - 250, q.S1 + 250)).ToList();
                    foreach (var (x0, x1) in Bu(ma, mb, tranh)) if (x1 - x0 > 1500 && hang.Any(q => q.O.S0 >= x0 && q.O.S1 <= x1) && !DaiOp.Any(q => q.Cat(new O(x0, x1, d.Z0, d.Z1))))
                    {
                        DaiOp.Add(new O(x0, x1, d.Z0, d.Z1));
                        var v = new O(x0, x1, d.Z0 - VachCao, d.Z0);
                        if (v.Z0 > zXay + 100 && !lo.Any(q => q.Cat(v, -1))) Vach.Add(v);
                    }
                }
            return caoChe;
        }

        private static IEnumerable<(double A, double B)> Bu(double a, double b, List<(double A, double B)> bo)
        {
            foreach (var (p, q) in TuongDinhVi.CacDoanDac(b - a, bo.Select(x => (x.A - a, x.B - a)))) yield return (a + p, a + q);
        }

        /// <summary>Đường bao kín (S, Z) của khung: hai chân và xà ngang; mẫu vách kính chỉ có một chân ở góc nhà.</summary>
        public IEnumerable<(double S, double Z)> VienKhung()
        {
            var k = Khung;
            if (Mau == MauMatTien.VachKinh)
            {
                double z = k.Z1 - VienKinhCao;
                return Ben > 0 ? new[] { (k.S0, z), (k.S1 - RongChan, z), (k.S1 - RongChan, k.Z0), (k.S1, k.Z0), (k.S1, k.Z1), (k.S0, k.Z1) }
                    : new[] { (k.S0, k.Z0), (k.S0 + RongChan, k.Z0), (k.S0 + RongChan, z), (k.S1, z), (k.S1, k.Z1), (k.S0, k.Z1) };
            }
            double t = k.Z1 - VienRong; var (a0, b0) = Chan(-1, k.Z0); var (_, bt) = Chan(-1, t); var (a1, _) = Chan(-1, k.Z1);
            var (c0, d0) = Chan(1, k.Z0); var (ct, _) = Chan(1, t); var (_, d1) = Chan(1, k.Z1);
            return new[] { (a0, k.Z0), (b0, k.Z0), (bt, t), (ct, t), (c0, k.Z0), (d0, k.Z0), (d1, k.Z1), (a1, k.Z1) };
        }

        /// <summary>Khoảng S một chân khung chiếm ở cao độ z; ben −1 là chân phía S nhỏ. Mẫu vách kính: phía không có chân trả về bề rộng 0.</summary>
        public (double S0, double S1) Chan(int ben, double z)
        {
            var k = Khung;
            if (Mau == MauMatTien.VachKinh) return ben < 0 ? (k.S0, ben == Ben ? k.S0 + RongChan : k.S0) : (ben == Ben ? k.S1 - RongChan : k.S1, k.S1);
            if (Mau != MauMatTien.MangCheo || ben != Ben) return ben < 0 ? (k.S0, k.S0 + VienRong) : (k.S1 - VienRong, k.S1);
            double x = Nga * (k.Z1 - z) / k.Cao;
            return ben < 0 ? (k.S0 + x, k.S0 + x + ChanCheoRong) : (k.S1 - x - ChanCheoRong, k.S1 - x);
        }

        /// <summary>Các chân khung chạm đất.</summary>
        public IEnumerable<(double S0, double S1)> ChanDat() => new[] { -1, 1 }.Select(b => Chan(b, Khung.Z0)).Where(q => q.S1 - q.S0 > 1);
    }

    /// <summary>Hình logo giữ chỗ: biểu tượng lục giác và chữ LOGO nét tròn. Gốc ở góc dưới trái, cao 1, x sang phải khi nhìn từ ngoài.</summary>
    public static class ChuLogo
    {
        private const double Net = 0.17, Rong = 0.72, Khe = 0.17, RongHinh = 0.87, KheHinh = 0.3, CaoChu = 0.72;
        /// <summary>Bề rộng / chiều cao.</summary>
        public const double TyLe = RongHinh + KheHinh + CaoChu * (4 * Rong + 3 * Khe) / 1.0;

        /// <summary>Các mảnh đặc; Lo là lỗ trong (nếu có).</summary>
        public static List<(List<(double X, double Y)> Vien, List<(double X, double Y)>? Lo)> Manh()
        {
            var kq = new List<(List<(double, double)>, List<(double, double)>?)>();
            List<(double X, double Y)> LucGiac(double r) => Enumerable.Range(0, 6).Select(i => (RongHinh / 2 + r * Math.Cos(Math.PI * (i / 3.0 + 1 / 6.0)), 0.5 + r * Math.Sin(Math.PI * (i / 3.0 + 1 / 6.0)))).ToList();
            kq.Add((LucGiac(0.5), LucGiac(0.36)));
            kq.Add((LucGiac(0.2), null));
            double x = RongHinh + KheHinh, y0 = (1 - CaoChu) / 2;
            List<(double X, double Y)> Dat(IEnumerable<(double X, double Y)> p) { var x1 = x; return p.Select(q => (x1 + q.X * CaoChu, y0 + q.Y * CaoChu)).ToList(); }
            void Sang() => x += (Rong + Khe) * CaoChu;
            void ChuO() { kq.Add((Dat(BoGoc(0, 0, Rong, 1, 0.34)), Dat(BoGoc(Net, Net, Rong - Net, 1 - Net, 0.18)))); Sang(); }
            kq.Add((Dat(new[] { (0.0, 0.0), (Rong, 0.0), (Rong, Net), (Net, Net), (Net, 1.0), (0.0, 1.0) }), null)); Sang();
            ChuO();
            // G: nửa ngoài như chữ O, hở bên phải, có thanh ngang giữa.
            const double R = 0.34, r2 = 0.18, zm = 0.54;
            var g = new List<(double, double)> { (Rong, 0.76) };
            g.AddRange(Cung(Rong - R, 1 - R, R, Math.Asin((0.76 - (1 - R)) / R) * 180 / Math.PI, 90)); g.AddRange(Cung(R, 1 - R, R, 90, 180)); g.AddRange(Cung(R, R, R, 180, 270)); g.AddRange(Cung(Rong - R, R, R, 270, 360));
            g.AddRange(new[] { (Rong, zm), (Rong * 0.5, zm), (Rong * 0.5, zm - Net * 0.9), (Rong - Net, zm - Net * 0.9) });
            g.AddRange(Cung(Rong - Net - r2, Net + r2, r2, 0, -90)); g.AddRange(Cung(Net + r2, Net + r2, r2, 270, 180)); g.AddRange(Cung(Net + r2, 1 - Net - r2, r2, 180, 90)); g.AddRange(Cung(Rong - Net - r2, 1 - Net - r2, r2, 90, 0).Where(p => p.Y >= 0.76));
            g.Add((Rong - Net, 0.76));
            g.RemoveAt(0);
            kq.Add((Dat(GonDiem(g)), null)); Sang();
            ChuO();
            return kq;
        }

        private static List<(double X, double Y)> GonDiem(List<(double X, double Y)> p) =>
            p.Where((q, i) => { var n = p[(i + 1) % p.Count]; return Math.Abs(q.X - n.X) + Math.Abs(q.Y - n.Y) > 1e-3; }).ToList();
        private static IEnumerable<(double X, double Y)> Cung(double x, double y, double r, double a, double b) => Enumerable.Range(0, 7).Select(i => { double g = (a + (b - a) * i / 6) * Math.PI / 180; return (x + r * Math.Cos(g), y + r * Math.Sin(g)); });
        private static List<(double X, double Y)> BoGoc(double x0, double y0, double x1, double y1, double r) =>
            GonDiem(Cung(x1 - r, y1 - r, r, 0, 90).Concat(Cung(x0 + r, y1 - r, r, 90, 180)).Concat(Cung(x0 + r, y0 + r, r, 180, 270)).Concat(Cung(x1 - r, y0 + r, r, 270, 360)).ToList());
    }
}
