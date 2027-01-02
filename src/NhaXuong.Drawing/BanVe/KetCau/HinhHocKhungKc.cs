using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Hình học khung thép điển hình trong mặt phẳng khung (Y ngang nhà, Z cao độ), dùng chung cho tờ mặt đứng triển khai,
    /// tờ chi tiết gia công cấu kiện và bộ dò lỗi: vị trí / tiết diện cột, mặt trên / dưới kèo (nách vát), mối nối, đoạn kèo gia công, chân cột.</summary>
    public sealed class HinhHocKhungKc
    {
        private readonly MoHinhDaDung _m;
        public HinhHocKhungKc(MoHinhDaDung m) { _m = m; }
        public MoHinhKetCau KC => _m.KetCau;
        public MoHinhMai Mai => _m.KienTruc.Mai;
        public QuyTacChanCot QC => _m.QuyTacKetCau.ChanCot;
        public double D => QC.DuongKinhBuLongLienKet;
        public double TBich => QC.DayBanBichKeo;
        public KhungNgangKc Khung => KC.KhungDienHinh;
        public int SoKhung => Math.Max(1, KC.KhungNgang.Count(k => !k.DauHoi));

        // ───────────────────────────── hình học khung ─────────────────────────────
        public sealed record CotVe(double Y, TietDienKc Td, string Truc, Core.CauHinh.LoaiCot Loai)
        {
            public double Trai => Y - Td.H / 2;
            public double Phai => Y + Td.H / 2;
            /// <summary>Cột trong mô hình kết cấu (cột vát: chân hẹp hơn, <see cref="Td"/> là đầu cột).</summary>
            public CotKc? Kc { get; init; }
            public TietDienKc TdChan => Kc?.TdChan ?? Td;
            public double YChan => Y + (Kc?.LechChan ?? 0);
            public bool Vat => Kc?.TietDienChan != null;
            public string Ten => Vat ? Kc!.TenTietDien : Td.Ten;
            /// <summary>Chỉ vát tầng trên cùng: có chỗ giật cấp tại mặt sàn trên cùng.</summary>
            public bool GiatCap => Kc?.ChiVatTangTren == true;
        }

        /// <summary>Mép, tim cột theo cao độ, tính từ mặt bản đế.</summary>
        public BienCotKc BienCot(CotVe c) => new(c.Y, c.Td, c.Kc, ZChanCotCua(c.TdChan));

        private List<CotVe>? _cots;
        public List<CotVe> Cots => _cots ??= Khung.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).GroupBy(t => t.ViTri)
            .Select(g =>
            {
                var tren = g.OrderByDescending(t => Khung.TimNut(t.NutCuoi).Z).First();   // cột vát gồm đoạn vát và đoạn đầu
                var n = Khung.TimNut(tren.NutCuoi);
                var c = KC.Cot.FirstOrDefault(x => x.Cot.TrucDoc == g.Key && Math.Abs(x.Cot.Y - n.Y) < 1 && x.Cot.Loai != Core.CauHinh.LoaiCot.Hoi);
                return new CotVe(n.Y, tren.TietDienCuoi, g.Key, c?.Cot.Loai ?? Core.CauHinh.LoaiCot.Bien) { Kc = c };
            })
            .OrderBy(c => c.Y).ToList();

        /// <summary>Độ dốc mặt trên kèo tại y (dz/dy), lấy phía bên phải nếu nhảy dấu ở đỉnh nóc.</summary>
        public double Doc(double y, int phia = 1) => (Mai.Zt(y + phia * 2) - Mai.Zt(y)) / (phia * 2);
        public static double CosOf(double s) => 1 / Math.Sqrt(1 + s * s);

        /// <summary>Chiều cao kèo (vuông góc trục kèo) tại y: nách vát cạnh mặt cột, ngoài nách là tiết diện kèo.</summary>
        public double HKeo(double y)
        {
            double h = KC.Keo.H;
            if (KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5)
                foreach (var c in Cots)
                {
                    double d = y >= c.Y ? y - c.Phai : c.Trai - y;
                    if (d < -1 || d > KC.NachDai) continue;
                    double t = Math.Max(0, d) / KC.NachDai;
                    h = Math.Max(h, KC.Nach.H + (KC.Keo.H - KC.Nach.H) * t);
                }
            return h;
        }
        public TietDienKc TdKeo(double y) => HKeo(y) > KC.Keo.H + 0.5 ? KC.Nach : KC.Keo;
        public double ZDuoi(double y) => Mai.Zt(y) - HKeo(y) / CosOf(Doc(y));

        /// <summary>Một mối nối trên kèo: Y trên mặt trên kèo, loại (đỉnh nóc: bản bích đứng; mối nối thường: vuông góc trục kèo).</summary>
        public sealed record MoiNoiVe(double Y, bool Noc);

        public List<MoiNoiVe> MoiNoiNhip(CotVe a, CotVe b)
        {
            var ds = Khung.MoiNoi.Where(y => y > a.Phai + 1 && y < b.Trai - 1).Select(y => new MoiNoiVe(y, Mai.Noc.Any(n => Math.Abs(n - y) < 1))).ToList();
            foreach (var n in Mai.Noc.Where(n => n > a.Phai + 1 && n < b.Trai - 1 && !ds.Any(x => Math.Abs(x.Y - n) < 1))) ds.Add(new MoiNoiVe(n, true));
            return ds.OrderBy(x => x.Y).ToList();
        }

        /// <summary>Một cấu kiện kèo gia công: từ đầu trái đến đầu phải (mặt bản bích), có mã và tiết diện.</summary>
        public enum LoaiDau { Cot, Noc, Noi }
        public sealed record DoanKeo(string Ma, double Y0, double Y1, (double U, double V)[] Bien, TietDienKc TdDau, TietDienKc TdCuoi, double Dai,
            LoaiDau DauTrai = LoaiDau.Cot, LoaiDau DauPhai = LoaiDau.Cot, double YNoiTrai = 0, double YNoiPhai = 0, int Nhip = 0);

        /// <summary>Đầu kèo: hai điểm (trên, dưới) của mặt cắt cuối thanh. phia = +1 khi thanh nằm bên phải mặt cắt.</summary>
        public ((double U, double V) Tren, (double U, double V) Duoi) DauKeo(double y, bool dung, int phia, double lui)
        {
            if (dung)
            {
                double yy = y + phia * lui;
                return ((yy, Mai.Zt(yy)), (yy, ZDuoi(yy)));
            }
            double s = Doc(y, phia);
            double c = CosOf(s), sn = s * c; // e = (c, sn), n = (-sn, c)
            double u0 = y + phia * lui * c, v0 = Mai.Zt(y) + phia * lui * sn;
            double h = HKeo(y);
            return ((u0, v0), (u0 + sn * h, v0 - c * h));
        }

        public List<DoanKeo> DoanNhip(int j)
        {
            var a = Cots[j]; var b = Cots[j + 1];
            var moc = new List<(double Y, bool Dung, bool LaCot)> { (a.Phai + TBich, true, true) };
            moc.AddRange(MoiNoiNhip(a, b).Select(m => (m.Y, m.Noc, false)));
            moc.Add((b.Trai - TBich, true, true));
            var ds = new List<DoanKeo>();
            string ten = $"K-{a.Truc}-{b.Truc}";
            for (int i = 0; i + 1 < moc.Count; i++)
            {
                var (y0, d0, c0) = moc[i]; var (y1, d1, c1) = moc[i + 1];
                var trai = c0 ? DauKeo(y0, true, 1, 0) : DauKeo(y0, d0, 1, TBich);
                var phai = c1 ? DauKeo(y1, true, -1, 0) : DauKeo(y1, d1, -1, TBich);
                var duoi = new List<(double, double)> { trai.Duoi };
                foreach (var yn in Cots.SelectMany(c => new[] { c.Trai - KC.NachDai, c.Phai + KC.NachDai }).Where(yn => yn > trai.Duoi.U + 1 && yn < phai.Duoi.U - 1).OrderBy(x => x))
                    duoi.Add((yn, ZDuoi(yn)));
                duoi.Add(phai.Duoi);
                var bien = new List<(double U, double V)> { trai.Tren, phai.Tren };
                bien.AddRange(Enumerable.Reverse(duoi));
                double dai = Math.Sqrt(Math.Pow(phai.Tren.U - trai.Tren.U, 2) + Math.Pow(phai.Tren.V - trai.Tren.V, 2));
                double ym = (trai.Tren.U + phai.Tren.U) / 2;
                LoaiDau L(bool laCot, bool dung) => laCot ? LoaiDau.Cot : dung ? LoaiDau.Noc : LoaiDau.Noi;
                ds.Add(new DoanKeo($"{ten}.{i + 1}", trai.Tren.U, phai.Tren.U, bien.ToArray(), TdKeo(trai.Tren.U + 1), TdKeo(phai.Tren.U - 1), dai,
                    L(c0, d0), L(c1, d1), c0 ? a.Phai : y0, c1 ? b.Trai : y1, j));
                _ = ym;
            }
            return ds;
        }

        public ChanCotKc ChanCot => KC.LoaiMong.Where(t => t.ChanCot != null).OrderByDescending(t => t.NTinhToan).Select(t => t.ChanCot!).FirstOrDefault()
            ?? new ChanCotKc { LienKet = KC.ChanCot, BanDeX = KC.CotBien.B + 150, BanDeY = KC.CotBien.H + 200, BanDeDay = 20, SoBuLong = 4, DuongKinh = 24, ChieuDaiNeo = 600, BuLong = new() { (-60, -(KC.CotBien.H / 2 + 50)), (60, -(KC.CotBien.H / 2 + 50)), (-60, KC.CotBien.H / 2 + 50), (60, KC.CotBien.H / 2 + 50) } };

        /// <summary>Chân cột (bản đế, bu lông neo) của đúng tiết diện cột: cột biên và cột giữa có thể khác bản đế.</summary>
        public ChanCotKc ChanCotCua(TietDienKc td) => KC.LoaiMong.Where(t => t.ChanCot != null && Math.Abs(t.CotBy - td.H) < 1 && Math.Abs(t.CotBx - td.B) < 1).OrderByDescending(t => t.NTinhToan).Select(t => t.ChanCot!).FirstOrDefault() ?? ChanCot;
        public double ZChanCotCua(TietDienKc td) => KC.ZMatMong + Vua + ChanCotCua(td).BanDeDay;

        public const double Vua = 50; // vữa không co ngót dưới bản đế
        public double ZChanCot => KC.ZMatMong + Vua + ChanCot.BanDeDay;

        /// <summary>Các mặt dốc phẳng trong nhịp (giữa mặt cột và đỉnh nóc / đáy máng).</summary>
        public List<(double Y0, double Y1)> MatDocNhip(CotVe a, CotVe b)
        {
            var moc = new List<double> { a.Phai };
            moc.AddRange(Mai.Noc.Where(n => n > a.Phai + 1 && n < b.Trai - 1));
            moc.Add(b.Trai);
            var ds = new List<(double, double)>();
            for (int i = 0; i + 1 < moc.Count; i++) ds.Add((moc[i], moc[i + 1]));
            return ds;
        }


        // ───────────────────────────── bu lông theo liên kết (một nguồn cho mọi tờ) ─────────────────────────────
        /// <summary>Liên kết cột – kèo phía phia (+1: kèo bên phải cột): mặt cột, cao độ đỉnh / đáy bản bích, các hàng bu lông (cao độ Z).</summary>
        public (double YMat, double ZTren, double ZDuoi, List<double> Hang) LienKetCotKeo(CotVe c, int phia)
        {
            double yMat = phia > 0 ? c.Phai : c.Trai;
            double cs = CosOf(Doc(yMat, phia));
            double zt = Mai.Zt(yMat), zd = ZDuoi(yMat + phia * 2);
            return (yMat, zt, zd - CauTaoLienKetKc.KeoDaiDuoi, CauTaoLienKetKc.HangBuLong(zt, zd, KC.Nach.Tf / cs, D, false));
        }

        /// <summary>Đỉnh nóc: các hàng bu lông (cao độ Z) trên bản bích đứng, đáy bản bích.</summary>
        public (double ZTren, double ZDuoi, List<double> Hang) LienKetNoc(double y)
        {
            double cs = CosOf(Doc(y, 1)), vt = Mai.Zt(y), h = HKeo(y) / cs;
            double vb = vt - h - CauTaoLienKetKc.KeoDaiDuoi;
            return (vt, vb, CauTaoLienKetKc.HangBuLong(vt, vt - h, KC.Keo.Tf / cs, D, false).Where(v => v > vb + 20).ToList());
        }

        /// <summary>Mối nối kèo vuông góc trục: các hàng bu lông tính từ mặt trên kèo (âm xuống), bản bích dài h + 100.</summary>
        public List<double> LienKetNoi(double y) => CauTaoLienKetKc.HangBuLong(0, -HKeo(y), KC.Keo.Tf, D, false);

        public int SoBuLongNoi(LoaiDau loai, double y) => loai switch
        {
            LoaiDau.Noc => 2 * LienKetNoc(y).Hang.Count,
            LoaiDau.Noi => 2 * LienKetNoi(y).Count,
            _ => 0,
        };

        /// <summary>Cao độ sườn cột (tâm) tại cánh trên / dưới kèo hai phía cột.</summary>
        /// <summary>Chiều dài sườn đứng dưới cánh trong của đoạn vát: từ bản giật cấp xuống sườn ngang tại cánh trên dầm sàn trên cùng.</summary>
        public double DaiSuonGiatCap(CotVe c)
        {
            double tren = c.Kc!.ZBatDauVat - CotVat.DayBanGiatCap(c.Td);
            return Math.Max(100, tren - SuonCotZ(c).Where(z => z < tren - 1).DefaultIfEmpty(tren - 300).Max() - 6);
        }

        public List<double> SuonCotZ(CotVe c)
        {
            var ds = new List<double>();
            foreach (int phia in new[] { -1, 1 })
            {
                double yMat = phia > 0 ? c.Phai : c.Trai;
                bool coKeo = phia > 0 ? c != Cots[Cots.Count - 1] : c != Cots[0];
                if (!coKeo) continue;
                double cs = CosOf(Doc(yMat, phia));
                ds.Add(Mai.Zt(yMat) - KC.Nach.Tf / cs / 2 - 12);
                ds.Add(ZDuoi(yMat + phia * 2) + KC.Nach.Tf / cs / 2);
            }
            foreach (var v in Khung.Vai.Where(v => Math.Abs(v.YCot - c.Y) < 1)) { ds.Add(v.ZVai - 6); ds.Add(v.ZVai - v.ChieuCao + 6); }
            ds.AddRange(SuonDamSanZ(c));
            // Hai phía cột cùng cao độ (cột giữa, kèo đối xứng): một sườn xuyên bụng, không đếm / vẽ hai lần.
            var gon = new List<double>();
            foreach (var z in ds.OrderBy(z => z)) if (gon.Count == 0 || z - gon[gon.Count - 1] > 20) gon.Add(z);
            return gon;
        }

        // ───────────────────────────── dầm sàn tầng (xưởng nhiều tầng) ─────────────────────────────
        /// <summary>Dầm sàn chính trong mặt phẳng khung, giữa hai mặt cột (Y0, Y1), mặt trên ZTren; Cung = liên kết cứng với cột.</summary>
        public sealed record DamSanVe(string Ten, int Tang, double Y0, double Y1, double ZTren, TietDienKc Td, bool Cung, int Nhip, CotVe? CotTrai, CotVe? CotPhai);
        /// <summary>Đoạn dầm sàn gia công (≤ 12 m, nối bản bích); Ma = DS2-AB.1 …</summary>
        public sealed record DoanDamSan(string Ma, DamSanVe Dam, double Y0, double Y1, LoaiDau DauTrai, LoaiDau DauPhai)
        {
            public double Dai => Y1 - Y0;
        }

        private List<DamSanVe>? _ds;
        public List<DamSanVe> DamSans => _ds ??= LapDamSan();
        private List<DamSanVe> LapDamSan()
        {
            var ds = new List<DamSanVe>();
            var cotY = Khung.Thanh.Where(t => t.Loai is LoaiThanhKhung.Cot or LoaiThanhKhung.CotHoi)
                .Select(t => (Y: Khung.TimNut(t.NutDau).Y, R: t.Loai == LoaiThanhKhung.Cot ? t.TietDienDau.H / 2 : t.TietDienDau.B / 2))
                .GroupBy(c => Math.Round(c.Y)).Select(g => g.First()).ToList();
            double R(double y) => cotY.Where(c => Math.Abs(c.Y - y) < 1).Select(c => c.R).DefaultIfEmpty(0).First();
            foreach (var t in Khung.Thanh.Where(t => t.Loai == LoaiThanhKhung.DamSan))
            {
                var a = Khung.TimNut(t.NutDau); var b = Khung.TimNut(t.NutCuoi);
                if (a.Y > b.Y) (a, b) = (b, a);
                var m = System.Text.RegularExpressions.Regex.Match(t.Ma ?? "", @"^DS(\d+)-");
                int tang = m.Success ? int.Parse(m.Groups[1].Value) : 0;
                int nhip = Cots.FindLastIndex(c => c.Y <= a.Y + 1);
                if (nhip < 0 || nhip >= Cots.Count - 1) continue;
                var ct = Cots.FirstOrDefault(c => Math.Abs(c.Y - a.Y) < 1); var cp = Cots.FirstOrDefault(c => Math.Abs(c.Y - b.Y) < 1);
                ds.Add(new DamSanVe(t.Ma ?? $"DS{tang}", tang, a.Y + R(a.Y), b.Y - R(b.Y), Math.Round((a.Z + b.Z) / 2 + t.TietDienDau.H / 2, 1), t.TietDienDau, !t.KhopDau, nhip, ct, cp));
            }
            return ds.OrderBy(d => d.Tang).ThenBy(d => d.Y0).ToList();
        }
        public List<DamSanVe> DamSanNhip(int j) => DamSans.Where(d => d.Nhip == j).ToList();

        /// <summary>Dầm dài hơn 12 m chia đều thành các đoạn gia công nối bằng bản bích.</summary>
        public const double DaiDoanDamToiDa = 12000;
        public List<double> MoiNoiDam(DamSanVe d)
        {
            int n = (int)Math.Ceiling((d.Y1 - d.Y0) / DaiDoanDamToiDa);
            return Enumerable.Range(1, n - 1).Select(i => Math.Round(d.Y0 + (d.Y1 - d.Y0) * i / n)).ToList();
        }
        public List<DoanDamSan> DoanDam(DamSanVe d)
        {
            var moc = new List<double> { d.Y0 };
            moc.AddRange(MoiNoiDam(d).SelectMany(y => new[] { y, y }));
            moc.Add(d.Y1);
            var ds = new List<DoanDamSan>();
            string ten = $"DS{d.Tang}-{d.CotTrai?.Truc}{d.CotPhai?.Truc}";
            for (int i = 0; i + 1 < moc.Count; i += 2)
                ds.Add(new DoanDamSan(moc.Count > 2 ? $"{ten}.{i / 2 + 1}" : ten, d, moc[i], moc[i + 1], i == 0 ? LoaiDau.Cot : LoaiDau.Noi, i + 2 == moc.Count ? LoaiDau.Cot : LoaiDau.Noi));
            return ds;
        }

        /// <summary>Liên kết dầm sàn – cột: bản bích đầu dầm (cứng: thò trên + dưới 80, có hàng bu lông ngoài cánh trên), cao độ tuyệt đối.</summary>
        public (double ZTren, double ZDuoi, List<double> Hang) LienKetDamSan(DamSanVe d)
        {
            double zt = d.ZTren + (d.Cung ? CauTaoLienKetKc.KeoDaiDuoi : 0), zd = d.ZTren - d.Td.H - CauTaoLienKetKc.KeoDaiDuoi;
            return (zt, zd, CauTaoLienKetKc.HangBuLong(d.ZTren, d.ZTren - d.Td.H, d.Td.Tf, D, d.Cung));
        }
        /// <summary>Mối nối dầm sàn: bản bích vuông góc trục, hàng bu lông tính từ mặt trên dầm (âm xuống), bản cao h + 80.</summary>
        public List<double> LienKetNoiDam(DamSanVe d) => CauTaoLienKetKc.HangBuLong(0, -d.Td.H, d.Td.Tf, D, false);

        /// <summary>Sườn cột tại cánh dầm sàn liên kết cứng (tâm sườn).</summary>
        public List<double> SuonDamSanZ(CotVe c) => DamSans.Where(d => d.Cung && (d.CotTrai == c || d.CotPhai == c))
            .SelectMany(d => new[] { d.ZTren - d.Td.Tf / 2, d.ZTren - d.Td.H + d.Td.Tf / 2 }).Distinct().ToList();

        public List<HangXaGoMai> XaGoTrong(double y0, double y1) => KC.XaGoMaiDs.Where(x => x.Y > y0 && x.Y < y1).GroupBy(x => Math.Round(x.Y)).Select(g => g.First()).OrderBy(x => x.Y).ToList();

        // ───────────────────────────── cấu kiện gia công ─────────────────────────────
        public sealed record TamGC(string Ma, string Ten, double Day, double Rong, double Dai, int SL, int SoLo = 0, double PhiLo = 0, string GhiChu = "")
        {
            /// <summary>Thân cột bằng thép hình cán nóng (không phải thép tấm).</summary>
            public TietDienKc? ThepHinh { get; init; }
            public double Kg => ThepHinh != null ? ThepHinh.KgM * Dai / 1000 : Day * (RongTb ?? Rong) * Dai * 7.85e-6;
            /// <summary>Tấm hình thang (bụng cột vát): bề rộng trung bình để tính khối lượng; <see cref="Rong"/> là bề rộng lớn nhất.</summary>
            public double? RongTb { get; init; }
            public string QuyCach => ThepHinh != null ? $"{ThepHinh.Ten} L={Dai:0}" : $"PL{Day:0}x{Rong:0}x{Dai:0}";
            /// <summary>Toạ độ tâm lỗ trên tấm: X theo bề rộng (0..Rong), Y theo chiều dài (0..Dai).</summary>
            public List<(double X, double Y)> Lo { get; init; } = new();
            /// <summary>Vát góc tránh đường hàn cánh – bụng (mm) ở hai góc cạnh X = 0.</summary>
            public double Vat { get; init; }
            /// <summary>Lỗ ô van: chiều dài lỗ theo Y (0 = lỗ tròn).</summary>
            public double OVan { get; init; }
            /// <summary>Có vẽ chi tiết tấm riêng trên tờ cấu kiện (bỏ qua cánh / bụng dài).</summary>
            public bool VeRieng { get; init; } = true;
        }
        public sealed record BuLongGC(string ViTri, string Ten, int SL, string Mac);

        /// <summary>Một cấu kiện gia công (cột hoặc đoạn kèo) với danh sách bản thép và bu lông; Ma gồm các mã giống nhau (đối xứng).</summary>
        public sealed class CauKienGC
        {
            public List<string> Ma { get; } = new();
            public string Loai { get; set; } = "";
            public CotVe? Cot { get; set; }
            public DoanKeo? Doan { get; set; }
            public DoanDamSan? DoanDam { get; set; }
            public string TietDien { get; set; } = "";
            public double Dai { get; set; }
            public List<TamGC> Tam { get; } = new();
            public List<BuLongGC> BuLong { get; } = new();
            public int SoLuongMotKhung => Ma.Count;
            public double Kg => Tam.Sum(t => t.Kg * t.SL);
            public string ChuKy { get; set; } = "";
        }

        private List<CauKienGC>? _ck;
        /// <summary>Danh sách cấu kiện gia công của khung điển hình, gộp các cấu kiện giống hệt nhau (kể cả đối xứng).</summary>
        public List<CauKienGC> DanhSachCauKien() => _ck ??= LapCauKien();

        private List<CauKienGC> LapCauKien()
        {
            var ds = new List<CauKienGC>();
            void Them(CauKienGC ck, string ma)
            {
                var cu = ds.FirstOrDefault(x => x.ChuKy == ck.ChuKy);
                if (cu != null) { cu.Ma.Add(ma); return; }
                ck.Ma.Add(ma); ds.Add(ck);
            }
            string blLK(double kep) => CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(kep, D));
            for (int i = 0; i < Cots.Count; i++)
            {
                var c = Cots[i]; var td = c.Td; var tdC = c.TdChan;
                var cc = ChanCotCua(tdC);
                double z0 = ZChanCotCua(tdC);
                double lMax = Math.Max(Mai.Zt(c.Trai), Math.Max(Mai.Zt(c.Phai), Mai.Zt(c.Y))) - z0 - 12;
                var ck = new CauKienGC { Loai = "CỘT", Cot = c, TietDien = c.Ten, Dai = Mai.Zt(c.Y) - z0 };
                int loTrai = i > 0 ? 2 * LienKetCotKeo(c, -1).Hang.Count : 0, loPhai = i < Cots.Count - 1 ? 2 * LienKetCotKeo(c, 1).Hang.Count : 0;
                var damTrai = DamSans.Where(d => d.CotPhai == c).ToList(); var damPhai = DamSans.Where(d => d.CotTrai == c).ToList();
                loTrai += damTrai.Sum(d => 2 * LienKetDamSan(d).Hang.Count); loPhai += damPhai.Sum(d => 2 * LienKetDamSan(d).Hang.Count);
                if (td.CanNong) ck.Tam.Add(new TamGC("1", "Thân cột thép hình H", td.Tf, td.B, Math.Round(lMax), 1, loTrai + loPhai, D + 2) { VeRieng = false, ThepHinh = td });
                else
                {
                // Cột vát: cánh trong dài hơn vì chạy xiên từ chân tới chỗ hết vát
                double zv = c.GiatCap ? c.Kc!.ZBatDauVat : z0;
                double dH = c.Vat ? td.H - c.Kc!.TietDienChan!.H : 0, dai = c.Vat ? c.Kc!.ZHetVat - zv : 0, xien = c.Vat ? Math.Sqrt(dai * dai + dH * dH) - dai : 0;
                bool ngoaiPhai = (c.Kc?.LechVat ?? 0) > 0;
                double hb = td.H - 2 * td.Tf;
                if (c.GiatCap)
                {
                    // Cánh ngoài liền suốt cột; cánh trong và bụng chia hai đoạn, kê lên bản giật cấp đặt trên mặt sàn trên cùng.
                    double tb = CotVat.DayBanGiatCap(td), lDuoi = Math.Round(zv - tb - z0), hV = c.Kc!.TietDienChan!.H;
                    double zNgoai = Mai.Zt(ngoaiPhai ? c.Phai : c.Trai), zTrong = Mai.Zt(ngoaiPhai ? c.Trai : c.Phai);
                    int loNgoai = ngoaiPhai ? loPhai : loTrai, loSan = 2 * (ngoaiPhai ? damTrai : damPhai).Sum(d => LienKetDamSan(d).Hang.Count), loKeo = (ngoaiPhai ? loTrai : loPhai) - loSan;
                    double lTren = lMax - (zv - z0);
                    ck.Tam.Add(new TamGC("1", "Cánh cột phía ngoài (liền)", td.Tf, td.B, Math.Round(zNgoai - z0 - 12), 1, loNgoai, D + 2) { VeRieng = false });
                    ck.Tam.Add(new TamGC("2", "Cánh trong, đoạn dưới", td.Tf, td.B, lDuoi, 1, loSan, D + 2) { VeRieng = false });
                    ck.Tam.Add(new TamGC("2a", "Cánh trong, đoạn vát", td.Tf, td.B, Math.Round(zTrong - zv - 12 + xien), 1, loKeo, D + 2) { VeRieng = false });
                    ck.Tam.Add(new TamGC("3", "Bụng cột, đoạn dưới", td.Tw, hb, lDuoi, 1) { VeRieng = false });
                    ck.Tam.Add(new TamGC("3a", $"Bụng đoạn vát h {hV - 2 * td.Tf:0} → {hb:0}", td.Tw, hb, Math.Round(lTren), 1) { VeRieng = false, RongTb = hb - dH / 2 * dai / lTren });
                    ck.Tam.Add(new TamGC("3b", "Bản giật cấp", tb, td.B, td.H - td.Tf, 1));
                    ck.Tam.Add(new TamGC("3c", "Sườn dưới cánh trong đoạn vát", 12, Math.Round((td.B - td.Tw) / 2 - 5), Math.Round(DaiSuonGiatCap(c)), 2) { Vat = 20 });
                }
                else
                {
                ck.Tam.Add(new TamGC("1", "Cánh cột phía trái", td.Tf, td.B, Math.Round(Mai.Zt(c.Trai) - z0 - 12 + (ngoaiPhai ? xien : 0)), 1, loTrai, D + 2) { VeRieng = false });
                ck.Tam.Add(new TamGC("2", "Cánh cột phía phải", td.Tf, td.B, Math.Round(Mai.Zt(c.Phai) - z0 - 12 + (ngoaiPhai ? 0 : xien)), 1, loPhai, D + 2) { VeRieng = false });
                ck.Tam.Add(new TamGC("3", c.Vat ? $"Bụng cột vát h {tdC.H - 2 * td.Tf:0} → {hb:0}" : "Bụng cột", td.Tw, hb, Math.Round(lMax), 1) { VeRieng = false, RongTb = c.Vat ? hb - dH / 2 * dai / lMax : null });
                }
                }
                ck.Tam.Add(new TamGC("4", "Bản đế", cc.BanDeDay, cc.BanDeX, cc.BanDeY, 1, cc.SoBuLong, cc.DuongKinh + 6) { VeRieng = false, Lo = cc.BuLong.Select(b => (cc.BanDeX / 2 + b.Item1, cc.BanDeY / 2 + b.Item2)).ToList() });
                ck.Tam.Add(new TamGC("5", "Bản đầu cột", 12, td.B, Math.Round(td.H / CosOf(Doc(c.Y, 1)) + 10), 1));
                int nSuon = SuonCotZ(c).Count;
                if (nSuon > 0) ck.Tam.Add(new TamGC("6", "Sườn cột (2 phía bụng)", 12, Math.Round((td.B - td.Tw) / 2 - 5), td.H - 2 * td.Tf, 2 * nSuon) { Vat = 20 });
                if (cc.CoSuonDe) ck.Tam.Add(new TamGC("7", "Sườn đế", cc.SuonDay, Math.Round((cc.BanDeH - tdC.H) / 2), cc.SuonCao, 2 * cc.SuonNgang.Count) { Vat = 20 });
                if (cc.SoSuonBung > 0) ck.Tam.Add(new TamGC("7a", "Sườn bụng chân cột", cc.SuonDay, Math.Round((cc.BanDeB - td.Tw) / 2), cc.SuonCao, 2 * cc.SoSuonBung) { Vat = 20 });
                if (cc.CoChot) ck.Tam.Add(new TamGC("7b", "Chốt chịu cắt dưới bản đế", cc.ChotDay, cc.ChotRong, cc.ChotCao, 1));
                foreach (var v in Khung.Vai.Where(v => Math.Abs(v.YCot - c.Y) < 1))
                {
                    double bd = KC.DamCauTruc?.B ?? 300, yr = Math.Abs(v.YRay - v.YCot) - td.H / 2;
                    var loVai = new List<(double, double)>();
                    foreach (int s1 in new[] { -1, 1 }) foreach (int s2 in new[] { -1, 1 }) loVai.Add((td.B / 2 + s1 * 50, yr + s2 * (bd / 2 - 35)));
                    ck.Tam.Add(new TamGC("8", "Bụng vai", 12, v.ConSon, v.ChieuCao, 1) { VeRieng = false });
                    ck.Tam.Add(new TamGC("9", "Cánh trên vai", 12, td.B, v.ConSon, 1, 4, 22, "lỗ ô van 22x40") { Lo = loVai, OVan = 40 });
                    ck.Tam.Add(new TamGC("10", "Sườn đầu vai", 12, Math.Round((td.B - 12) / 2 - 5), Math.Round(v.ChieuCao * 0.5 - 24), 2) { Vat = 20 });
                }
                ck.BuLong.Add(new BuLongGC("Chân cột – móng", $"M{cc.DuongKinh:0} L={cc.DaiThanhNeo:0}", cc.SoBuLong, QC.MacBuLong));
                ck.ChuKy = $"C|{c.Ten}|{Math.Round(ck.Dai / 5)}|{Math.Min(loTrai, loPhai)}|{Math.Max(loTrai, loPhai)}|{nSuon}|{Khung.Vai.Count(v => Math.Abs(v.YCot - c.Y) < 1)}|{string.Join(",", damTrai.Concat(damPhai).Select(d => Math.Round(d.ZTren)).Distinct().OrderBy(z => z))}";
                Them(ck, $"C-{c.Truc}");
            }
            for (int j = 0; j + 1 < Cots.Count; j++)
                foreach (var d in DoanNhip(j))
                {
                    var ck = new CauKienGC { Loai = "KÈO", Doan = d, Dai = d.Dai, TietDien = d.TdDau.Ten == d.TdCuoi.Ten ? d.TdDau.Ten : $"{d.TdDau.Ten} → {d.TdCuoi.Ten}" };
                    var k = KC.Keo;
                    var duoi = d.Bien.Skip(2).Reverse().ToList();
                    double lDuoi = 0;
                    for (int i = 1; i < duoi.Count; i++) lDuoi += Math.Sqrt(Math.Pow(duoi[i].U - duoi[i - 1].U, 2) + Math.Pow(duoi[i].V - duoi[i - 1].V, 2));
                    double h0 = HKeo(d.Y0 + 1), h1 = HKeo(d.Y1 - 1);
                    ck.Tam.Add(new TamGC("1", "Cánh trên", k.Tf, k.B, Math.Round(d.Dai), 1) { VeRieng = false });
                    ck.Tam.Add(new TamGC("2", "Cánh dưới", k.Tf, k.B, Math.Round(lDuoi), 1) { VeRieng = false });
                    ck.Tam.Add(new TamGC("3", Math.Abs(h0 - h1) > 1 ? $"Bụng vát h {h0 - 2 * k.Tf:0} → {h1 - 2 * k.Tf:0}" : "Bụng", k.Tw, Math.Round(Math.Max(h0, h1) - 2 * k.Tf), Math.Round(d.Dai), 1) { VeRieng = false });
                    double wB = CauTaoLienKetKc.RongBanBich(k.B), gB = CauTaoLienKetKc.KhoangCachDay(k.B);
                    List<(double, double)> LoBich(IEnumerable<double> yTuTren, double hp) => yTuTren.SelectMany(y => new[] { (wB / 2 - gB / 2, hp - y), (wB / 2 + gB / 2, hp - y) }).ToList();
                    int so = 4;
                    foreach (var (loai, yN, ten) in new[] { (d.DauTrai, d.YNoiTrai, "trái"), (d.DauPhai, d.YNoiPhai, "phải") })
                    {
                        if (loai == LoaiDau.Cot)
                        {
                            var c = ten == "trái" ? Cots[j] : Cots[j + 1];
                            var lk = LienKetCotKeo(c, ten == "trái" ? 1 : -1);
                            double hp = Math.Round(lk.ZTren - lk.ZDuoi);
                            ck.Tam.Add(new TamGC((so++).ToString(), $"Bản bích đầu {ten} (cột {c.Truc})", TBich, wB, hp, 1, 2 * lk.Hang.Count, D + 2) { Lo = LoBich(lk.Hang.Select(z => lk.ZTren - z), hp) });
                            ck.BuLong.Add(new BuLongGC($"Đầu {ten} – cột {c.Truc}", blLK(TBich + c.Td.Tf), 2 * lk.Hang.Count, QC.MacBuLongLienKet));
                        }
                        else
                        {
                            int n = SoBuLongNoi(loai, yN);
                            double hp = loai == LoaiDau.Noc ? LienKetNoc(yN).ZTren - LienKetNoc(yN).ZDuoi : HKeo(yN) + 100;
                            var yLo = loai == LoaiDau.Noc ? LienKetNoc(yN).Hang.Select(z => LienKetNoc(yN).ZTren - z) : LienKetNoi(yN).Select(r => -r);
                            ck.Tam.Add(new TamGC((so++).ToString(), $"Bản bích đầu {ten} ({(loai == LoaiDau.Noc ? "đỉnh nóc" : "nối kèo")})", TBich, wB, Math.Round(hp), 1, n, D + 2) { Lo = LoBich(yLo, Math.Round(hp)) });
                            if (ten == "phải") ck.BuLong.Add(new BuLongGC($"Đầu phải – {(loai == LoaiDau.Noc ? "đỉnh nóc" : "nối kèo")}", blLK(2 * TBich), n, QC.MacBuLongLienKet));
                        }
                    }
                    // Sườn bản bích: tam giác dưới cánh dưới, hai phía bụng, mỗi bản bích kéo dài
                    int nBich = new[] { d.DauTrai, d.DauPhai }.Count(x => x is LoaiDau.Cot or LoaiDau.Noc or LoaiDau.Noi);
                    if (nBich > 0)
                    {
                        double hS = CauTaoLienKetKc.KeoDaiDuoi - 15;
                        ck.Tam.Add(new TamGC((so++).ToString(), "Sườn bản bích (tam giác)", CauTaoLienKetKc.SuonBanBichDay, Math.Round(hS), Math.Round(1.5 * hS), 2 * nBich) { Vat = 15 });
                    }
                    int nSb = Cots.SelectMany(c => new[] { c.Trai - KC.NachDai, c.Phai + KC.NachDai }).Count(y => KC.NachDai > 0 && KC.Nach.H > KC.Keo.H + 0.5 && y > d.Y0 + 1 && y < d.Y1 - 1);
                    if (nSb > 0) ck.Tam.Add(new TamGC((so++).ToString(), "Sườn bụng cuối nách", 10, Math.Round((k.B - k.Tw) / 2 - 5), Math.Round(k.H - 2 * k.Tf), 2 * nSb) { Vat = 20 });
                    int nXg = XaGoTrong(d.Y0, d.Y1).Count;
                    if (nXg > 0)
                    {
                        double hm = Math.Round(KC.XaGoMai.H - 30);
                        ck.Tam.Add(new TamGC((so++).ToString(), "Bản mã xà gồ", 6, 120, hm, nXg, 2, 14) { Lo = new() { (60, hm * 0.3), (60, hm * 0.75) } });
                        ck.BuLong.Add(new BuLongGC("Xà gồ – bản mã", "M12x35", 2 * nXg, "cấp bền 4.6"));
                    }
                    var ten2 = new[] { d.TdDau.Ten, d.TdCuoi.Ten }.OrderBy(x => x);
                    var dau = new[] { d.DauTrai.ToString(), d.DauPhai.ToString() }.OrderBy(x => x);
                    ck.ChuKy = $"K|{string.Join(",", ten2)}|{Math.Round(d.Dai / 5)}|{string.Join(",", dau)}|{nXg}|{ck.Tam.Sum(t => t.SoLo * t.SL)}";
                    Them(ck, d.Ma);
                }
            // Dầm sàn tầng: mỗi đoạn gia công một cấu kiện (cánh, bụng, bản bích hai đầu có lỗ)
            foreach (var dam in DamSans)
                foreach (var dd in DoanDam(dam))
                {
                    var td = dam.Td;
                    var ck = new CauKienGC { Loai = "DẦM SÀN", DoanDam = dd, Dai = dd.Dai, TietDien = td.Ten };
                    double l = Math.Round(dd.Dai - 2 * TBich);
                    ck.Tam.Add(new TamGC("1", "Cánh trên", td.Tf, td.B, l, 1) { VeRieng = false });
                    ck.Tam.Add(new TamGC("2", "Cánh dưới", td.Tf, td.B, l, 1) { VeRieng = false });
                    ck.Tam.Add(new TamGC("3", "Bụng", td.Tw, td.H - 2 * td.Tf, l, 1) { VeRieng = false });
                    double wB = CauTaoLienKetKc.RongBanBich(td.B), gB = CauTaoLienKetKc.KhoangCachDay(td.B);
                    List<(double, double)> LoBich(IEnumerable<double> yTuTren, double hp) => yTuTren.SelectMany(y => new[] { (wB / 2 - gB / 2, hp - y), (wB / 2 + gB / 2, hp - y) }).ToList();
                    int so = 4;
                    foreach (var (loai, ten) in new[] { (dd.DauTrai, "trái"), (dd.DauPhai, "phải") })
                    {
                        if (loai == LoaiDau.Cot)
                        {
                            var lk = LienKetDamSan(dam);
                            double hp = Math.Round(lk.ZTren - lk.ZDuoi);
                            var c = ten == "trái" ? dam.CotTrai : dam.CotPhai;
                            ck.Tam.Add(new TamGC((so++).ToString(), $"Bản bích đầu {ten} (cột {c?.Truc})", TBich, wB, hp, 1, 2 * lk.Hang.Count, D + 2) { Lo = LoBich(lk.Hang.Select(z => lk.ZTren - z), hp) });
                            ck.BuLong.Add(new BuLongGC($"Đầu {ten} – cột {c?.Truc}", CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(TBich + (c?.Td.Tf ?? 12), D)), 2 * lk.Hang.Count, QC.MacBuLongLienKet));
                        }
                        else
                        {
                            var hang = LienKetNoiDam(dam);
                            double hp = Math.Round(td.H + CauTaoLienKetKc.KeoDaiDuoi);
                            ck.Tam.Add(new TamGC((so++).ToString(), $"Bản bích đầu {ten} (nối dầm)", TBich, wB, hp, 1, 2 * hang.Count, D + 2) { Lo = LoBich(hang.Select(r => -r), hp) });
                            if (ten == "phải") ck.BuLong.Add(new BuLongGC("Đầu phải – nối dầm", CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(2 * TBich, D)), 2 * hang.Count, QC.MacBuLongLienKet));
                        }
                    }
                    if (dam.Cung) ck.Tam.Add(new TamGC((so++).ToString(), "Sườn bản bích (cứng)", 10, Math.Round((td.B - td.Tw) / 2 - 5), 120, 2 * (dd.DauTrai == LoaiDau.Cot ? 1 : 0) + 2 * (dd.DauPhai == LoaiDau.Cot ? 1 : 0)) { Vat = 20 });
                    ck.ChuKy = $"D|{td.Ten}|{Math.Round(dd.Dai / 5)}|{string.Join(",", new[] { dd.DauTrai.ToString(), dd.DauPhai.ToString() }.OrderBy(x => x))}|{ck.Tam.Sum(t => t.SoLo * t.SL)}";
                    Them(ck, dd.Ma);
                }
            return ds;
        }
            // ───────────────────────────── bu lông hệ giằng, dầm phụ, toàn công trình ─────────────────────────────
        public const double DBuLongGiang = 16;
        /// <summary>Thanh tròn (Φ): ren hai đầu + đai ốc kép qua bản mã, tăng đơ giữa thanh — không bu lông.</summary>
        public static bool LaThanhTron(TietDienKc td) => td.Ten.StartsWith("Φ") || td.Ten.StartsWith("D") && !td.Ten.Contains("x");
        /// <summary>Số bu lông M16 mỗi đầu thanh giằng thép góc (2L: 3, L: 2) và tại giao điểm chữ X (1).</summary>
        public static (int MoiDau, int GiaoX) BuLongGiang(TietDienKc td) => LaThanhTron(td) ? (0, 0) : (td.Ten.StartsWith("2L") ? 3 : 2, 1);
        /// <summary>Thanh chống ống: bản mã xẻ rãnh hàn đầu ống, 2 bu lông M16 mỗi đầu vào bản mã cột / kèo.</summary>
        public const int BuLongThanhChongMoiDau = 2;
        /// <summary>Dầm phụ sàn gối lên dầm chính: bản mã PL10 hàn bụng dầm chính, n bu lông M16 một hàng đứng mỗi đầu.</summary>
        public double CatVatDamPhu => KC.DamChinhSan.Tf + 25;
        /// <summary>Số bu lông một đầu dầm phụ: bước 70, mép 40, bản mã nằm trong bụng dầm phụ dưới đoạn cắt vát cánh trên.</summary>
        public int BuLongDamPhu => Math.Max(2, (int)Math.Floor((KC.DamPhuSan.H - CatVatDamPhu - 10 - KC.DamPhuSan.Tf - 90) / 70) + 1);
        public double BanMaDamPhuCao => (BuLongDamPhu - 1) * 70 + 80;

        public sealed record DongBuLong(string HangMuc, string BuLong, int SoLuong, string CapBen, string DienGiai);

        /// <summary>Bảng bu lông toàn công trình (bóc khối lượng): khung (mọi khung ngang, gồm khung hồi), xà gồ, giằng, dầm sàn, dầm phụ,
        /// dầm cầu trục, bu lông neo. Cùng quy tắc với bảng bu lông từng tờ.</summary>
        public List<DongBuLong> ThongKeBuLong()
        {
            var ds = new List<DongBuLong>();
            int nk = Math.Max(1, KC.KhungNgang.Count);
            string lk = QC.MacBuLongLienKet, kh = $"× {nk} khung";
            var cv = Cots;
            int nCot = 0, nNoc = 0, nNoi = 0, nXg = 0;
            string blCot = "", blNoi = CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(2 * TBich, D));
            for (int j = 0; j + 1 < cv.Count; j++)
            {
                foreach (var (c, ph) in new[] { (cv[j], 1), (cv[j + 1], -1) }) { nCot += 2 * LienKetCotKeo(c, ph).Hang.Count; blCot = CauTaoLienKetKc.TenBuLong(D, CauTaoLienKetKc.ChieuDaiBuLong(TBich + c.Td.Tf, D)); }
                foreach (var m in MoiNoiNhip(cv[j], cv[j + 1])) { if (m.Noc) nNoc += SoBuLongNoi(LoaiDau.Noc, m.Y); else nNoi += SoBuLongNoi(LoaiDau.Noi, m.Y); }
                nXg += XaGoTrong(cv[j].Y, cv[j + 1].Y).Count;
            }
            if (KC.VatLieuKhung == VatLieuKc.Thep)
            {
                if (nCot > 0) ds.Add(new("Cột – kèo (bản bích)", blCot, nCot * nk, lk, $"{nCot}/khung {kh}"));
                if (nNoc > 0) ds.Add(new("Đỉnh nóc kèo", blNoi, nNoc * nk, lk, $"{nNoc}/khung {kh}"));
                if (nNoi > 0) ds.Add(new("Mối nối kèo", blNoi, nNoi * nk, lk, $"{nNoi}/khung {kh}"));
                var dsT = DamSans;
                if (dsT.Count > 0)
                {
                    int a = dsT.Sum(d => 2 * 2 * LienKetDamSan(d).Hang.Count), b = dsT.Sum(d => MoiNoiDam(d).Count * 2 * LienKetNoiDam(d).Count);
                    ds.Add(new("Dầm sàn chính – cột", blCot, a * nk, lk, $"{a}/khung {kh}"));
                    if (b > 0) ds.Add(new("Nối dầm sàn chính", blNoi, b * nk, lk, $"{b}/khung {kh}"));
                }
                int nHoi = KC.Cot.Count(c => c.Cot.Loai == Core.CauHinh.LoaiCot.Hoi);
                if (nHoi > 0) ds.Add(new("Đầu cột hồi – kèo hồi", "M16x50", 2 * nHoi, lk, $"2 × {nHoi} cột hồi (lỗ ô van)"));
            }
            if (nXg > 0) ds.Add(new("Xà gồ mái – bản mã", "M12x35", 2 * nXg * nk, "cấp bền 4.6", $"2 × {nXg} hàng {kh}"));
            if (KC.ChongXien is { } cx) ds.Add(new("Thanh chống xiên ở kèo", "M12x40", 2 * cx.SoThanh, "cấp bền 4.6", $"{cx.SoThanh} thanh × 2 đầu"));
            foreach (var g in KC.NocGio.Where(n => n.X.Count > 0).SelectMany(n => n.BuLong.Where(b => n.SoKhung(b.Khung) > 0).Select(b => (N: n, B: b))).GroupBy(x => (x.B.Ten, x.B.QuyCach)))
                ds.Add(new($"Nóc gió: {char.ToLowerInvariant(g.Key.Ten[0])}{g.Key.Ten.Substring(1)}", g.Key.QuyCach, g.Sum(x => x.B.SoMotKhung * x.N.SoKhung(x.B.Khung)), g.First().B.CapBen, $"{g.First().B.DienGiai} × {g.Sum(x => x.N.SoKhung(x.B.Khung))} khung"));
            if (KC.ChanMai is { TruDs.Count: > 0 } cm)
                foreach (var b in cm.BuLong.Where(b => b.SoMotKhung > 0))
                    ds.Add(new($"Tường chắn mái: {char.ToLowerInvariant(b.Ten[0])}{b.Ten.Substring(1)}", b.QuyCach, b.SoMotKhung * cm.TruDs.Count, b.CapBen, $"{b.SoMotKhung} × {cm.TruDs.Count} trụ"));
            int nXgt = 0;
            foreach (var x in KC.XaGoTuongDs)
                nXgt += KC.Cot.Select(c => x.DocNha ? (c.Cot.TrucDoc == x.Mat && c.Cot.Loai != Core.CauHinh.LoaiCot.Hoi ? c.Cot.X : double.NaN) : (c.Cot.TrucNgang == x.Mat ? c.Cot.Y : double.NaN))
                    .Count(s => s >= x.S0 - 1 && s <= x.S1 + 1);
            if (nXgt > 0) ds.Add(new("Xà gồ tường – bản mã cột", "M12x35", 2 * nXgt, "cấp bền 4.6", $"2 × {nXgt} điểm gối"));
            void Giang(string ten, IEnumerable<ThanhKhongGian> g)
            {
                foreach (var t in g.GroupBy(x => x.TietDien.Ten))
                {
                    var (md, gx) = BuLongGiang(t.First().TietDien);
                    if (md == 0) continue;
                    int n = t.Count() * 2 * md + t.Count() / 2 * gx;
                    ds.Add(new($"{ten} {t.Key}", "M16x45", n, lk, $"{t.Count()} thanh × 2 đầu × {md} + {t.Count() / 2} giao X"));
                }
            }
            Giang("Giằng cột", KC.GiangCotDs);
            Giang("Giằng mái", KC.GiangMaiDs);
            int nCc = KC.ThanhChongCotDs.Count(), nCd = KC.ThanhChongDs.Count - nCc;
            if (nCd > 0) ds.Add(new("Thanh chống đỉnh cột / nóc", "M16x45", nCd * 2 * BuLongThanhChongMoiDau, lk, $"{nCd} thanh × 2 đầu × {BuLongThanhChongMoiDau}"));
            if (nCc > 0) ds.Add(new("Thanh chống giữa cột", "M16x45", nCc * 2 * BuLongThanhChongMoiDau, lk, $"{nCc} thanh × 2 đầu × {BuLongThanhChongMoiDau}"));
            // Khung BTCT: dầm sàn đổ liền khối, cột nối thép chờ của cổ móng, không có bu lông.
            bool khungThep = KC.VatLieuKhung == VatLieuKc.Thep;
            if (khungThep && KC.DamSanPhu.Count > 0) ds.Add(new("Dầm phụ sàn – dầm chính", "M16x45", KC.DamSanPhu.Count * 2 * BuLongDamPhu, lk, $"{KC.DamSanPhu.Count} dầm × 2 đầu × {BuLongDamPhu}"));
            if (KC.DamCauTrucDs.Count > 0) ds.Add(new("Dầm cầu trục – vai cột", "M20x60", KC.DamCauTrucDs.Count * 4, lk, $"{KC.DamCauTrucDs.Count} dầm × 2 đầu × 2 (lỗ ô van)"));
            // Bu lông neo: theo từng loại móng (khớp bảng thép hình), chiều dài toàn bộ = neo + 150 phần ren trên bản đế
            var lm = KC.LoaiMong.Where(t => t.ChanCot != null).ToList();
            if (lm.Count > 0)
                foreach (var t in lm)
                {
                    var c = t.ChanCot!;
                    int sl = t.SoLuong * t.CotTren.Count;
                    ds.Add(new($"Bu lông neo chân cột ({t.Ma})", $"M{c.DuongKinh:0} L={c.DaiThanhNeo:0}", sl * c.SoBuLong, QC.MacBuLong, $"{sl} chân cột × {c.SoBuLong}"));
                }
            else if (khungThep)
            {
                var cc = ChanCot;
                ds.Add(new("Bu lông neo chân cột", $"M{cc.DuongKinh:0} L={cc.DaiThanhNeo:0}", KC.Cot.Count * cc.SoBuLong, QC.MacBuLong, $"{KC.Cot.Count} cột × {cc.SoBuLong}"));
            }
            return ds;
        }
    }
}
