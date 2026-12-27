using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Một vật kéo được trên mặt bằng (cửa đi của xưởng, buồng thang, cầu thang khai báo) và hình chữ nhật để bấm trúng, mm.</summary>
    public sealed record VatKeo(object Vat, Hinh4 Khung);

    /// <summary>Hình chữ nhật trên mặt bằng, mm.</summary>
    public readonly record struct Hinh4(double X0, double Y0, double X1, double Y1)
    {
        public bool Chua(Diem2 p, double them = 0) => p.X >= X0 - them && p.X <= X1 + them && p.Y >= Y0 - them && p.Y <= Y1 + them;
        public double DienTich => (X1 - X0) * (Y1 - Y0);
        internal static Hinh4 QuanhTuong(bool ngang, Diem2 tam, double dai, double sau) =>
            ngang ? new Hinh4(tam.X - dai / 2, tam.Y - sau, tam.X + dai / 2, tam.Y + sau) : new Hinh4(tam.X - sau, tam.Y - dai / 2, tam.X + sau, tam.Y + dai / 2);
    }

    /// <summary>Chỗ vật sẽ về nếu thả lúc này. <see cref="Vung"/>: gian đang nhắm; <see cref="Bong"/>: hình của vật ở chỗ mới.</summary>
    public sealed record ChoTha(Hinh4? Vung, Hinh4 Bong, OTuongBao? O, double S)
    {
        /// <summary>Tường sẽ mang cửa, với cửa kéo tới tường nào cũng được.</summary>
        public TuongDinhVi? Tuong { get; init; }
    }

    public static partial class DoiCuaXuong
    {
        /// <summary>Cửa đi thả cách giữa gian không quá chừng này thì bắt vào chính giữa hai trục, mm.</summary>
        private const double BatGiua = 500;
        /// <summary>Khe tối thiểu giữa hai cửa cạnh nhau khi kéo, mm.</summary>
        private const double HoCua = 100;

        private static double Doc(TuongDinhVi w, Diem2 p) => w.Ngang ? p.X : p.Y;
        private static List<Truc> TrucGian(MoHinhDaDung m, bool theoX) => (theoX ? m.LuoiTruc.TrucNgangChinh : m.LuoiTruc.TrucDocChinh).ToList();

        /// <summary>Các vật kéo được trên mặt bằng một tầng, vật nhỏ đứng trước để bấm trúng cửa nằm cạnh thang.</summary>
        public static List<VatKeo> CacVat(MoHinhDaDung m, int tang)
        {
            const double sauCuaXe = 1500, sauCua = 500; // cửa xe bấm trúng cả phần mái hiên, ram dốc
            var kq = new List<VatKeo>();
            var matNha = new HashSet<string>(CacO(m).Select(o => o.Truc));
            foreach (var c in m.KienTruc.Cua.Where(c => c.Tang == tang && tang == 1 && c.LaCuaDi && c.Tuong is { Loai: LoaiTuong.BaoChe } w && matNha.Contains(w.Truc)))
                if (LaCuaXuong(c) || !c.LaCuaXe && (c.SoThuTu != null || ChiSoKhaiBao(c) != null || ChiSoSuaTay(c) != null))
                    kq.Add(new VatKeo(c, Hinh4.QuanhTuong(c.Tuong!.Ngang, c.Tam, c.Rong, c.LaCuaXe ? sauCuaXe : sauCua)));
            foreach (var b in m.KienTruc.NhieuTang?.Buong.Where(b => !b.LaThangMay) ?? Enumerable.Empty<BuongThangDinhVi>()) kq.Add(new VatKeo(b, new Hinh4(b.X0, b.Y0, b.X1, b.Y1)));
            foreach (var k in m.KienTruc.KhuVeSinh) kq.Add(new VatKeo(k, new Hinh4(k.X0, k.Y0, k.X1, k.Y1)));
            if (tang == 1)
                foreach (var t in m.KienTruc.CauThang.Where(t => ChiSoThang(t) != null)) { var h = t.HopBao; kq.Add(new VatKeo(t, new Hinh4(h.X0, h.Y0, h.X1, h.Y1))); }
            return kq.OrderBy(v => v.Khung.DienTich).ToList();
        }

        private static int? ChiSoThang(CauThangDinhVi t) =>
            !t.TrongVanPhong && System.Text.RegularExpressions.Regex.Match(t.Nguon, @"^kienTruc\.cauThang\[(\d+)\]$") is { Success: true } k ? int.Parse(k.Groups[1].Value) : null;

        /// <summary>Chỗ vật sẽ về khi bấm ở <paramref name="bam"/> rồi thả ở <paramref name="tha"/>; null khi không thả được ở đó.</summary>
        public static ChoTha? XemCho(MoHinhDaDung m, VatKeo v, Diem2 bam, Diem2 tha)
        {
            double xa = Math.Max(3000, m.LuoiTruc.ChieuRong / 4); // con trỏ cách tường trong khoảng này thì bắt vào gian gần nhất
            switch (v.Vat)
            {
                case MatCatKyHieu c: return ChoMatCat(m, c.CatNgang, tha);
                case CauThangDinhVi:
                {
                    double L50(double d) => Math.Round(d / 50) * 50;
                    double dx = L50(tha.X - bam.X), dy = L50(tha.Y - bam.Y); var k = v.Khung;
                    var b = new Hinh4(k.X0 + dx, k.Y0 + dy, k.X1 + dx, k.Y1 + dy);
                    var t = m.LuoiTruc;
                    return b.X0 < 0 || b.Y0 < 0 || b.X1 > t.ChieuDai || b.Y1 > t.ChieuRong ? null : new ChoTha(null, b, null, 0);
                }
                case KhuVeSinhDinhVi k:
                {
                    // Áp mặt dọc nhà, trượt tự do giữa hai cột của gian.
                    if (GianDoc(m, tha, xa) is not { } o) return null;
                    double dai = k.X1 - k.X0, sau = k.Y1 - k.Y0; var (fa, fb) = BoTriKienTruc.LongGian(m.Cot, o.ToaDoTruc, o.A, o.B);
                    if (fb - fa < dai) return null;
                    double muon = Math.Max(fa, Math.Min(fb - dai, Math.Round((k.X0 + tha.X - bam.X) / 50) * 50));
                    // Trong gian có cửa đi thì nép sang bên cửa; không còn chỗ thì để nguyên cho lúc thả báo vướng gì.
                    var chan = m.KienTruc.Cua.Where(c => c.LaCuaDi && c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == o.Truc).Select(c => (A: c.Tam.X - c.Rong / 2 - BoTriKienTruc.BenCuaWc, B: c.Tam.X + c.Rong / 2 + BoTriKienTruc.BenCuaWc)).ToList();
                    double x0 = new[] { muon, fa, fb - dai }.Concat(chan.SelectMany(c => new[] { Math.Floor(c.A - dai), Math.Ceiling(c.B) }))
                        .Where(x => x >= fa && x <= fb - dai && !chan.Any(c => c.B > x + 1 && c.A < x + dai - 1)).OrderBy(x => Math.Abs(x - muon)).DefaultIfEmpty(muon).First();
                    bool dau = o.Truc == m.LuoiTruc.TrucDocChinh.First().Ten;
                    return new ChoTha(Hinh4.QuanhTuong(true, o.Diem((o.A + o.B) / 2), o.B - o.A, 750), new Hinh4(x0, dau ? o.ToaDoTruc : o.ToaDoTruc - sau, x0 + dai, dau ? o.ToaDoTruc + sau : o.ToaDoTruc), o, x0);
                }
                case BuongThangDinhVi b:
                {
                    // Buồng thang nằm dọc tường ngoài: chỉ nhận hai mặt dọc nhà.
                    if (GianDoc(m, tha, xa) is not { } o) return null;
                    double dai = b.X1 - b.X0, sau = b.Y1 - b.Y0, giua = (o.A + o.B) / 2, fa = o.A, fb = o.B; bool dau = o.Truc == m.LuoiTruc.TrucDocChinh.First().Ten;
                    foreach (var q in m.Cot.Where(q => Math.Abs(q.Y - o.ToaDoTruc) < 1500))
                    {
                        if (q.X < giua) fa = Math.Max(fa, q.X + q.KichThuocX / 2); else fb = Math.Min(fb, q.X - q.KichThuocX / 2);
                    }
                    // Bóng theo đúng cách phần mềm đặt thang: gian góc nhà áp tường hồi, gian khác áp sát một cột.
                    double x0 = o.A <= 1 ? o.A : o.B >= m.LuoiTruc.ChieuDai - 1 ? o.B - dai : fb - fa < dai ? giua - dai / 2 : dau ? fb - dai : fa;
                    return new ChoTha(Hinh4.QuanhTuong(true, o.Diem(giua), o.B - o.A, 750), new Hinh4(x0, dau ? o.ToaDoTruc : o.ToaDoTruc - sau, x0 + dai, dau ? o.ToaDoTruc + sau : o.ToaDoTruc), o, giua);
                }
                case CuaDinhVi c when KeoTuDo(c): return ChoKeoTuDo(m, c, bam, tha, xa);
                case CuaDinhVi c when LaCuaXuong(c):
                {
                    if (TimO(m, tha, xa) is not { } o) return null;
                    double g = (o.A + o.B) / 2;
                    return new ChoTha(Hinh4.QuanhTuong(o.TheoX, o.Diem(g), o.B - o.A, 750), Hinh4.QuanhTuong(o.TheoX, o.Diem(g), Math.Min(c.Rong, o.B - o.A), 750), o, g);
                }
                case CuaDinhVi c: return ChoCua(m, c, bam, tha, xa);
                default: return null;
            }
        }

        private static OTuongBao? GianDoc(MoHinhDaDung m, Diem2 p, double xa) =>
            CacO(m).Where(o => o.TheoX && Math.Abs(p.Y - o.ToaDoTruc) <= xa && p.X >= o.A - xa && p.X <= o.B + xa)
                .OrderBy(o => Math.Abs(p.Y - o.ToaDoTruc) + 2 * Math.Max(0, Math.Max(o.A - p.X, p.X - o.B))).FirstOrDefault();

        /// <summary>Chỗ trống gần con trỏ nhất trong gian cho một cửa đi: tránh cột, cửa đi khác, buồng thang; gần giữa gian thì vào đúng giữa.
        /// Cửa sổ tự bố trí không tính là vật cản vì sẽ tự nhường chỗ.</summary>
        private static ChoTha? ChoCua(MoHinhDaDung m, CuaDinhVi c, Diem2 bam, Diem2 tha, double xa)
        {
            if (TimO(m, tha, xa) is not { } o) return null;
            // Cửa đi được đặt lệch trong gian nên xét cả gian giữa hai trục, cột hồi coi như vật cản.
            var truc = TrucGian(m, o.TheoX); bool ngang = o.TheoX;
            double a = truc.First(x => x.Ten == o.TuTruc).ToaDo, b = truc.First(x => x.Ten == o.DenTruc).ToaDo, r = c.Rong;
            var gian = o with { O = null, A = a, B = b };
            double s = (ngang ? tha.X : tha.Y) - (o.Truc == c.Tuong!.Truc ? (ngang ? bam.X - c.Tam.X : bam.Y - c.Tam.Y) : 0);
            s = Math.Max(a, Math.Min(b, s));
            var chan = new List<(double A, double B)>();
            double ho = m.QuyTacKienTruc.GioiHanCua.KhoangHoMepCot;
            foreach (var q in m.Cot)
            {
                double nuaS = (ngang ? q.KichThuocX : q.KichThuocY) / 2, nuaN = (ngang ? q.KichThuocY : q.KichThuocX) / 2, qs = ngang ? q.X : q.Y;
                if (Math.Abs((ngang ? q.Y : q.X) - o.ToaDoTruc) - nuaN <= 1200) chan.Add((qs - nuaS - ho, qs + nuaS + ho));
            }
            foreach (var x in m.KienTruc.Cua.Where(x => x != c && x.Tang == 1 && x.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == o.Truc && (x.LaCuaDi || !x.TuDong)))
                chan.Add((Doc(x.Tuong!, x.Tam) - x.Rong / 2 - HoCua, Doc(x.Tuong!, x.Tam) + x.Rong / 2 + HoCua));
            foreach (var t in m.KienTruc.NhieuTang?.Buong ?? new List<BuongThangDinhVi>())
                if (o.ToaDoTruc > (ngang ? t.Y0 : t.X0) - 2000 && o.ToaDoTruc < (ngang ? t.Y1 : t.X1) + 2000) chan.Add(ngang ? (t.X0, t.X1) : (t.Y0, t.Y1));
            foreach (var k in m.KienTruc.KhuVeSinh)
                if (o.ToaDoTruc > (ngang ? k.Y0 : k.X0) - 1000 && o.ToaDoTruc < (ngang ? k.Y1 : k.X1) + 1000) chan.Add(ngang ? (k.X0, k.X1) : (k.Y0, k.Y1));
            bool Trong(double x) => x - r / 2 >= a - 1 && x + r / 2 <= b + 1 && !chan.Any(k => k.B > x - r / 2 + 1 && k.A < x + r / 2 - 1);
            double giua = Math.Round((a + b) / 2);
            var ung = new List<double> { Math.Round(s / 50) * 50, giua };
            ung.AddRange(chan.SelectMany(k => new[] { Math.Ceiling(k.B + r / 2), Math.Floor(k.A - r / 2) }));
            var duoc = ung.Where(Trong).OrderBy(x => Math.Abs(x - s)).ToList();
            if (duoc.Count == 0) return null;
            double kq = Math.Abs(s - giua) <= BatGiua && Trong(giua) ? giua : duoc[0];
            return new ChoTha(Hinh4.QuanhTuong(ngang, gian.Diem((a + b) / 2), b - a, 750), Hinh4.QuanhTuong(ngang, gian.Diem(kq), r, 500), gian, kq);
        }

        /// <summary>Dời vật tới chỗ đã xem bằng <see cref="XemCho"/>. Dựng thử để chắc là đặt được; hỏng thì phương án giữ nguyên và kết quả nêu lý do.</summary>
        public static KetQuaDoiCua Doi(CongTrinh ct, MoHinhDaDung m, VatKeo v, ChoTha cho)
        {
            if (v.Vat is MatCatKyHieu mc) return DoiMatCat(ct, m, mc, cho.S);
            if (v.Vat is CuaDinhVi td && KeoTuDo(td)) return DoiTuDo(ct, m, td, cho);
            if (v.Vat is CuaDinhVi xe && LaCuaXuong(xe)) return Doi(ct, m, xe, cho.O!);
            var baoCu = new HashSet<string>(DungMoHinh.Dung(ct).ThongBao.Where(t => t.MucDo != MucDo.ThongTin).Select(LoaiBao));
            var ktCu = ct.KienTruc; var kt = ct.KienTruc ??= new KienTruc();
            Action traLai; string ten, choMoi;
            switch (v.Vat)
            {
                case BuongThangDinhVi b:
                {
                    var o = cho.O!; ten = $"buồng thang {b.Ma}"; choMoi = o.Ten;
                    if (b.TrucDau == o.TuTruc && Math.Abs((b.Y0 + b.Y1) / 2 - o.ToaDoTruc) < (b.Y1 - b.Y0)) return new KetQuaDoiCua(true, "");
                    var cu = kt.DoiBuongThang;
                    kt.DoiBuongThang = cu.Where(d => d.Ma != b.Ma).Append(new DoiBuongThangKhaiBao { Ma = b.Ma, SangTruc = o.Truc, SangTuTruc = o.TuTruc }).ToList();
                    // Vách trong đã dời trên CAD tính theo chiều dương trục Y: sang mặt nhà đối diện thì đổi dấu để bề sâu buồng thang giữ nguyên.
                    var vach = kt.SuaTay?.BuongThang.FirstOrDefault(x => x.Ma == b.Ma);
                    bool doiMat = vach != null && Math.Abs((b.Y0 + b.Y1) / 2 - o.ToaDoTruc) > m.LuoiTruc.ChieuRong / 2;
                    if (doiMat) vach!.Vach3 = -vach.Vach3;
                    traLai = () => { kt.DoiBuongThang = cu; if (doiMat) vach!.Vach3 = -vach.Vach3; };
                    break;
                }
                case KhuVeSinhDinhVi k:
                {
                    var o = cho.O!; ten = $"khu vệ sinh WC{k.Thu}"; choMoi = o.Ten;
                    if (o.Truc == k.Truc && Math.Abs(cho.S - k.X0) < 1) return new KetQuaDoiCua(true, "");
                    if (k.Them is int them)
                    {
                        var khai = kt.VeSinhTheoNguoi.Them[them]; var choCu = khai.Cho;
                        khai.Cho = new DoiVeSinhKhaiBao { Thu = k.Thu, SangTruc = o.Truc, SangTuTruc = o.TuTruc, Cach = Math.Round(cho.S - o.A) };
                        traLai = () => khai.Cho = choCu;
                        break;
                    }
                    var vs = kt.VeSinhTheoNguoi; var cu = vs.Doi;
                    vs.Doi = cu.Where(d => d.Thu != k.Thu).Append(new DoiVeSinhKhaiBao { Thu = k.Thu, SangTruc = o.Truc, SangTuTruc = o.TuTruc, Cach = Math.Round(cho.S - o.A) }).ToList();
                    traLai = () => vs.Doi = cu;
                    break;
                }
                case CauThangDinhVi t:
                {
                    var khai = kt.CauThang[ChiSoThang(t)!.Value]; var goc = khai.Goc!;
                    ten = $"thang {t.Ma}"; choMoi = "chỗ mới";
                    khai.Goc = new ToaDoKhaiBao { X = goc.X + cho.Bong.X0 - v.Khung.X0, Y = goc.Y + cho.Bong.Y0 - v.Khung.Y0 };
                    traLai = () => khai.Goc = goc;
                    break;
                }
                case CuaDinhVi c:
                {
                    var o = cho.O!; ten = "cửa đi"; choMoi = o.Ten;
                    if (o.Truc == c.Tuong!.Truc && Math.Abs(Doc(c.Tuong, c.Tam) - cho.S) < 1) return new KetQuaDoiCua(true, "");
                    double? cach = Math.Abs(cho.S - Math.Round((o.A + o.B) / 2)) < 1 ? null : Math.Round(cho.S - o.A);
                    if (c.SoThuTu is { } so)
                    {
                        var cu = kt.DoiCuaDi;
                        kt.DoiCuaDi = cu.Where(d => (d.Truc, d.Thu) != so).Append(new DoiCuaDiKhaiBao { Truc = so.Truc, Thu = so.Thu, SangTruc = o.Truc, SangTuTruc = o.TuTruc, Cach = cach }).ToList();
                        traLai = () => kt.DoiCuaDi = cu;
                    }
                    else if (ChiSoSuaTay(c) is int st && kt.SuaTay?.Cua.ElementAtOrDefault(st)?.Moi is { } moi)
                    {
                        var (x, y) = (moi.X, moi.Y);
                        var p = o.Diem(cho.S);
                        (moi.X, moi.Y) = (p.X, p.Y);
                        traLai = () => (moi.X, moi.Y) = (x, y);
                    }
                    else if (ChiSoKhaiBao(c) is int kb && kt.Cua.ElementAtOrDefault(kb) is { } khai)
                    {
                        var (truc, tu, kc) = (khai.Truc, khai.TuTruc, khai.KhoangCach);
                        (khai.Truc, khai.TuTruc, khai.KhoangCach) = (o.Truc, o.TuTruc, cach);
                        traLai = () => (khai.Truc, khai.TuTruc, khai.KhoangCach) = (truc, tu, kc);
                    }
                    else { ct.KienTruc = ktCu; return new KetQuaDoiCua(false, "Cửa này không kéo được."); }
                    break;
                }
                default: ct.KienTruc = ktCu; return new KetQuaDoiCua(false, "Vật này không kéo được.");
            }

            KetQuaDoiCua Hong(string lyDo) { traLai(); ct.KienTruc = ktCu; return new KetQuaDoiCua(false, $"Không dời được {ten} sang {choMoi}: {lyDo}. Mọi thứ giữ như cũ."); }
            var kq = DungMoHinh.Dung(ct);
            if (!kq.ThanhCong) return Hong(kq.ThongBao.First(t => t.MucDo == MucDo.Loi).NoiDung.TrimEnd('.'));
            var moiBao = kq.ThongBao.Where(t => t.MucDo == MucDo.CanhBao && !baoCu.Contains(LoaiBao(t))).ToList();
            var m2 = kq.MoHinh!;
            if (v.Vat is BuongThangDinhVi bt)
            {
                if (moiBao.Any(t => t.DuongDan.StartsWith("kienTruc.doiBuongThang[", StringComparison.Ordinal))) return Hong("gian không đủ chỗ giữa hai cột, hoặc đang có thang, dốc xe khác");
                var khac = m.KienTruc.NhieuTang!.Buong.FirstOrDefault(b => b != bt && !m2.KienTruc.NhieuTang!.Buong.Any(n => n.Ma == b.Ma && n.TrucDau == b.TrucDau && Math.Abs(n.Y0 - b.Y0) < 2000));
                if (khac != null) return Hong($"chỗ này đang có buồng thang {khac.Ma}");
                if (m2.KienTruc.Cua.Count(c => c.LaCuaXe) < m.KienTruc.Cua.Count(c => c.LaCuaXe)
                    || moiBao.Any(t => t.DuongDan.StartsWith("kienTruc.doiCuaCuon[", StringComparison.Ordinal))) return Hong("chỗ này đang có cửa cuốn, hãy kéo cửa cuốn sang gian khác trước");
            }
            if (v.Vat is KhuVeSinhDinhVi kv)
            {
                if (moiBao.FirstOrDefault(t => t.DuongDan.StartsWith("kienTruc.veSinhTheoNguoi", StringComparison.Ordinal)) is { } vuong)
                    return Hong(vuong.NoiDung.Substring(vuong.NoiDung.IndexOf(": ", StringComparison.Ordinal) + 2).Split(new[] { ". Khu về" }, StringSplitOptions.None)[0]);
                // Đổi chỗ một khu có thể làm phần mềm phải chia lại số khu.
                if (!m2.KienTruc.KhuVeSinh.Any(x => x.Thu == kv.Thu && x.Truc == cho.O!.Truc && Math.Abs(x.X0 - cho.S) < 2)) return Hong("chỗ này không đặt được");
            }
            if (moiBao.FirstOrDefault(t => t.DuongDan.StartsWith("kienTruc.doiCuaDi[", StringComparison.Ordinal)) is { } hong && v.Vat is CuaDinhVi)
                return Hong(hong.NoiDung.Substring(hong.NoiDung.IndexOf(": ", StringComparison.Ordinal) + 2).Split('.')[0]);
            var chuY = moiBao.Select(t => t.NoiDung.TrimEnd('.')).Distinct().ToList();
            int CuaSo(MoHinhDaDung x) => x.KienTruc.Cua.Count(c => c.Loai is LoaiCua.CuaSo or LoaiCua.Louver);
            if (v.Vat is CuaDinhVi && CuaSo(m) - CuaSo(m2) is var bot and > 0) chuY.Insert(0, $"chỗ này không còn đủ rộng cho cửa sổ nên bớt {bot} cửa sổ");
            string viTri = v.Vat is CuaDinhVi && cho.O is { } g
                ? Math.Abs(cho.S - Math.Round((g.A + g.B) / 2)) < 1 ? ", chính giữa hai trục" : $", tim cách trục {g.TuTruc} {cho.S - g.A:0} mm" : "";
            string theo = v.Vat switch { BuongThangDinhVi => ", cửa và cửa sổ của thang theo ở mọi tầng", KhuVeSinhDinhVi when m2.KienTruc.SoTangXuong > 1 => ", mọi tầng cùng dời", _ => "" };
            return new KetQuaDoiCua(true, $"Đã dời {ten} sang {choMoi}{viTri}{theo}." + (chuY.Count > 0 ? " Lưu ý: " + string.Join("; ", chuY.Take(3)) + (chuY.Count > 3 ? $"; và {chuY.Count - 3} cảnh báo khác ở bảng dưới" : "") + "." : ""), chuY.Count > 0);
        }

        /// <summary>Cảnh báo bỏ số, để số đo thay đổi chút ít không bị coi là cảnh báo mới.</summary>
        private static string LoaiBao(ThongBao t) => t.DuongDan + "|" + System.Text.RegularExpressions.Regex.Replace(t.NoiDung, @"\d+([.,]\d+)*", "#");
    }
}
