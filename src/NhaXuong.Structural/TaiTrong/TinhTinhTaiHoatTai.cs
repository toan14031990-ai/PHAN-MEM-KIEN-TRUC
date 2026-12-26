using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using static NhaXuong.Structural.TaiTrong.LapTaiTrong;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Một lớp tĩnh tải trên m² (mái, tường, sàn) kèm nhóm γf.</summary>
    internal sealed record LopTai(string Ten, double G, string Nhom, string DienGiai);

    /// <summary>Tĩnh tải: trọng lượng bản thân kết cấu (sơ bộ), lớp mái, xà gồ, tường bao treo trên cột, dầm cầu trục, sàn văn phòng, sàn thao tác.</summary>
    internal sealed class TinhTinhTai
    {
        private readonly LapTaiTrong _l;
        private readonly BangTinh _bang = new()
        {
            Ten = "TinhTai", TieuDe = "TĨNH TẢI TIÊU CHUẨN (kN/m², kN/m)",
            Cot = { "Bộ phận", "Lớp / thành phần", "Diễn giải", "g tiêu chuẩn", "Đơn vị", "Nhóm γf", "γf", "g tính toán" },
            DoRong = { 26, 44, 60, 12, 8, 12, 7, 12 },
        };
        public TinhTinhTai(LapTaiTrong l) { _l = l; }

        private double Gamma(string nhom) => _l.GammaNhom(nhom);

        private void Dong(string boPhan, LopTai lop, string donVi = "kN/m²") =>
            _bang.Them(boPhan, lop.Ten, lop.DienGiai, R(lop.G), donVi, lop.Nhom, Gamma(lop.Nhom), new CongThuc("=D{r}*G{r}", R(lop.G * Gamma(lop.Nhom))));

        /// <summary>Trọng lượng tấm bao che (tôn 1 lớp hoặc panel), kN/m².</summary>
        internal static LopTai? TamBaoChe(LapTaiTrong l, LoaiTamBaoChe loai, double day)
        {
            var c = l.Ch.TinhTai;
            switch (loai)
            {
                case LoaiTamBaoChe.Khong: return null;
                case LoaiTamBaoChe.Ton1Lop:
                    {
                        double d = day <= 0 ? 0.45 : day;
                        double g = c.TrongLuongRieng["Thep"].GiaTri * d / 1000 * c.HeSoSongTon.GiaTri;
                        return new LopTai($"Tôn 1 lớp dày {So(d)} mm", g, "NhaMay", $"78,5 × {So(d / 1000, "0.#####")} × {So(c.HeSoSongTon.GiaTri)}");
                    }
                default:
                    {
                        var p = c.Panel.TryGetValue(loai.ToString(), out var pp) ? pp : new CauHinh.PanelTrongLuong { A = 0.08, B = 0.0005 };
                        double d = day <= 0 ? 50 : day;
                        return new LopTai($"{loai} dày {So(d)} mm", p.A + p.B * d, "NhaMay", $"{So(p.A)} + {So(p.B, "0.#####")} × {So(d)}");
                    }
            }
        }

        /// <summary>Các lớp mái trên 1 m² mặt mái (theo mặt dốc).</summary>
        internal static List<LopTai> LopMai(LapTaiTrong l)
        {
            var c = l.Ch.TinhTai; var mai = l.Mai;
            var ds = new List<LopTai>();
            ds.Add(TamBaoChe(l, LoaiTamBaoChe.Ton1Lop, mai.DayTon)! with { Ten = $"Tôn mái {mai.LoaiTon} dày {So(mai.DayTon)} mm" });
            if (mai.CachNhiet.Loai != LoaiCachNhiet.Khong && c.CachNhiet.TryGetValue(mai.CachNhiet.Loai.ToString(), out var cn))
                ds.Add(new LopTai($"Cách nhiệt {mai.CachNhiet.Loai} dày {So(mai.CachNhiet.Day)} mm", cn.GiaTri * mai.CachNhiet.Day / 1000 * 0.00981, "NhaMay", $"{So(cn.GiaTri)} kg/m³ × {So(mai.CachNhiet.Day / 1000)} m × 0,00981"));
            if (mai.Luoi) ds.Add(new LopTai("Lưới thép đỡ cách nhiệt", c.LuoiThep.GiaTri, "NhaMay", c.LuoiThep.Nguon));
            ds.Add(new LopTai("Xà gồ mái + giằng mái", c.XaGoVaGiangMai.GiaTri, "Thep", c.XaGoVaGiangMai.Nguon));
            if (l.Kb.TinhTaiMaiThem is double them && them > 0)
                ds.Add(new LopTai("Tải treo / thiết bị trên mái (khai báo)", them, "NhaMay", "taiTrong.tinhTaiMaiThem"));
            return ds;
        }

        /// <summary>Diện tích tiết diện I tổ hợp sơ bộ, m².</summary>
        internal static (double A, string Dg) DienTichI(LapTaiTrong l, double h, double b)
        {
            // Tiết diện của mô hình kết cấu (mốc 6/7: ketCau người dùng nhập hoặc tiết diện đã chọn) – cùng một nguồn với sơ đồ tính.
            var kc = l.M.KetCau;
            var tdKc = new[] { kc.Keo, kc.CotBien, kc.CotGiua, kc.CotHoi }.FirstOrDefault(x => x != null && x.Dang == NhaXuong.Core.KetCau.DangTietDien.I && Math.Abs(x.H - h) < 0.5 && Math.Abs(x.B - b) < 0.5 && x.Tw > 0 && x.Tf > 0);
            if (tdKc != null) return (tdKc.A / 1e6, $"{tdKc.Ten}: A = {So(tdKc.A / 100, "0.0")} cm² (mô hình kết cấu)");
            var t = l.Ch.TinhTai.TietDienI;
            double tw = Math.Max(t.TwMin, Math.Ceiling(h / t.TyLeBung)), tf = Math.Max(t.TfMin, Math.Ceiling(b / t.TyLeCanh));
            double a = (2 * b * tf + (h - 2 * tf) * tw) / 1e6;
            return (a, $"I{h:0}×{b:0}×{tw:0}×{tf:0}: A = {So(a * 1e4, "0.0")} cm²");
        }

        public void Lap()
        {
            var l = _l; var c = l.Ch.TinhTai; var mai = l.Mai;
            double cosA = mai.CosAlpha;
            var lopMai = LopMai(l);
            foreach (var lop in lopMai) Dong("Mái (trên 1 m² mặt dốc)", lop);
            double gMaiTong = lopMai.Sum(x => x.G);
            _bang.Them("Mái", "Tổng (theo mặt dốc)", "", R(gMaiTong), "kN/m²", "", null, null);
            _bang.Them("Mái", "Quy về hình chiếu bằng", $"chia cos α = {So(cosA, "0.0000")}", R(gMaiTong / cosA), "kN/m²", "", null, null);

            // Trọng lượng bản thân kèo, cột (sơ bộ)
            var kc = mai.KetCau;
            double gKeo; string dgKeo, nhomKc = l.LaThep ? "Thep" : "Btct";
            if (l.LaThep)
            {
                var (a, dg) = DienTichI(l, kc.KeoH, kc.KeoB);
                gKeo = a * c.TrongLuongRieng["Thep"].GiaTri * c.TietDienI.HeSoCauTao;
                dgKeo = $"{dg} × 78,5 × {So(c.TietDienI.HeSoCauTao)} ({kc.NguonKeo})";
            }
            else
            {
                gKeo = kc.KeoB * kc.KeoH / 1e6 * c.TrongLuongRieng["Btct"].GiaTri;
                dgKeo = $"{kc.KeoB:0}×{kc.KeoH:0} × 25 ({kc.NguonKeo})";
            }
            _bang.Them("Kèo / dầm mái", "Trọng lượng bản thân", dgKeo, R(gKeo), "kN/m", nhomKc, Gamma(nhomKc), new CongThuc("=D{r}*G{r}", R(gKeo * Gamma(nhomKc))));

            var gCot = new Dictionary<(double, double), (double G, string Dg)>();
            (double G, string Dg) TlCot(CotKhung ck)
            {
                if (gCot.TryGetValue((ck.H, ck.B), out var v)) return v;
                if (l.LaThep) { var (a, dg) = DienTichI(l, ck.H, ck.B); v = (a * c.TrongLuongRieng["Thep"].GiaTri * c.TietDienI.HeSoCauTao, dg); }
                else v = (ck.B * ck.H / 1e6 * c.TrongLuongRieng["Btct"].GiaTri, $"{ck.B:0}×{ck.H:0} × 25");
                gCot[(ck.H, ck.B)] = v;
                _bang.Them("Cột khung", $"Trọng lượng bản thân cột {ck.B:0}×{ck.H:0}", v.Dg + " – " + kc.NguonCot, R(v.G), "kN/m", nhomKc, Gamma(nhomKc), new CongThuc("=D{r}*G{r}", R(v.G * Gamma(nhomKc))));
                return v;
            }

            // Lớp cửa trời
            var lopCt = TamBaoChe(l, LoaiTamBaoChe.Ton1Lop, mai.DayTon)!;

            double xDau = l.Khung.Min(k => k.X), xCuoi = l.Khung.Max(k => k.X);
            foreach (var k in l.Khung)
            {
                double w = k.K.BeRongTai;
                // Mái: trừ phần lỗ cửa trời
                foreach (var (ma, mat) in k.Mai)
                {
                    var doan = TruLo(M_(mat.Y0), M_(mat.Y1), k.CuaTroi.Select(x => (M_(x.Ct.YTim - x.Ct.Rong / 2), M_(x.Ct.YTim + x.Ct.Rong / 2))));
                    foreach (var (a, b) in doan)
                        foreach (var g in lopMai.GroupBy(x => x.Nhom))
                        {
                            double gg = g.Sum(x => x.G);
                            k.PhanBo(MaTinhTai(g.Key), ma, HuongTai.Dung, a, b, gg / cosA * w, $"{string.Join(" + ", g.Select(x => x.Ten))}: {So(gg)} / cos α × {So(w)} m");
                        }
                    // bản thân kèo (chỉ trong phạm vi giữa hai cột biên)
                    double y0 = k.Cot.First().Y, y1 = k.Cot.Last().Y;
                    double a2 = Math.Max(M_(mat.Y0), y0), b2 = Math.Min(M_(mat.Y1), y1);
                    if (b2 > a2) k.PhanBo(MaTinhTai(nhomKc), ma, HuongTai.Dung, a2, b2, gKeo / cosA, "Bản thân kèo / cos α; bỏ qua nách khung");
                }
                foreach (var (so, ct) in k.CuaTroi)
                {
                    double cao = M_(ct.ZDiem - ct.ZChan);
                    foreach (var p in new[] { $"CTD{so}-T", $"CTD{so}-P" })
                        k.PhanBo(MaTinhTai("NhaMay"), p, HuongTai.Dung, k.K.Tim(p)!.Z0, k.K.Tim(p)!.Z1, lopCt.G * w, $"{(ct.Loai == LoaiThongGioMai.NocGio ? "Diềm tôn nóc gió" : "Lá chớp tôn cửa trời")} {So(lopCt.G)} × {So(w)} m (cao {So(cao)} m)");
                    var ptT = k.K.Tim($"CTM{so}-T")!;
                    double cosCt = Math.Abs(ptT.Y1 - ptT.Y0) / Math.Sqrt(Math.Pow(ptT.Y1 - ptT.Y0, 2) + Math.Pow(ptT.Z1 - ptT.Z0, 2));
                    foreach (var g in lopMai.GroupBy(x => x.Nhom))
                    {
                        double gg = g.Sum(x => x.G);
                        foreach (var p in new[] { $"CTM{so}-T", $"CTM{so}-P" })
                        {
                            var pt = k.K.Tim(p)!;
                            k.PhanBo(MaTinhTai(g.Key), p, HuongTai.Dung, Math.Min(pt.Y0, pt.Y1), Math.Max(pt.Y0, pt.Y1), gg / cosCt * w, $"Mái cửa trời: {So(gg)} / cos α_ct × {So(w)} m");
                        }
                    }
                }
                foreach (var ck in k.Cot)
                {
                    var pt = k.K.Tim(ck.Ma)!;
                    var (gc, _) = TlCot(ck);
                    if (ck.BienTrai || ck.BienPhai)
                        if (l.M.KetCau.Cot.FirstOrDefault(x => x.TietDienChan != null) is { } vat) gc *= vat.KgM / vat.TietDien.KgM;   // cột vát: khối lượng trung bình
                    k.PhanBo(MaTinhTai(nhomKc), ck.Ma, HuongTai.Dung, 0, pt.Z1, gc, "Bản thân cột");
                }
                TuongTreo(k);
                DamCauTruc(k, Giao(k.K.XTrai, k.K.XPhai, xDau, xCuoi));
            }
            BangTuong();
            San(lopMai);
            _l.Kq.Bang.Add(_bang);
            foreach (var (nhom, ma, ten) in NhomTinhTai)
                if (l.Khung.Any(k => k.K.Tai.Any(t => t.TruongHop == ma)))
                    l.ThemTruongHop(ma, ten, LoaiTacDong.ThuongXuyen, "TT", Gamma(nhom), l.Ch.TinhTai.HeSoTinCay.TryGetValue(nhom, out var hs) ? hs.Nguon : "", l.Ch.ToHop.XetTinhTaiCoLoi ? l.Ch.TinhTai.HeSoCoLoi.GiaTri : 0);
            // Sắp lại TT theo thứ tự mã
            var tts = l.Kq.TruongHop.Where(t => t.TacDong == "TT").OrderBy(t => t.Ma).ToList();
            l.Kq.TruongHop.RemoveAll(t => t.TacDong == "TT");
            l.Kq.TruongHop.InsertRange(0, tts);
            l.Kq.TacDong.Insert(0, new TacDong { Ma = "TT", Ten = "Tĩnh tải", Loai = LoaiTacDong.ThuongXuyen, BienThe = { new BienThe { Ten = "TT", ThanhPhan = tts.Select(t => (t.Ma, 1.0)).ToList() } } });
        }

        /// <summary>Đoạn [a, b] trừ đi các lỗ.</summary>
        internal static List<(double, double)> TruLo(double a, double b, IEnumerable<(double, double)> lo)
        {
            var kq = new List<(double, double)> { (a, b) };
            foreach (var (c, d) in lo)
            {
                var moi = new List<(double, double)>();
                foreach (var (x, y) in kq)
                {
                    if (d <= x || c >= y) { moi.Add((x, y)); continue; }
                    if (c > x) moi.Add((x, c));
                    if (d < y) moi.Add((d, y));
                }
                kq = moi;
            }
            return kq.Where(s => s.Item2 - s.Item1 > 1e-6).ToList();
        }

        /// <summary>Tường bao treo trên cột biên (tôn / panel phía trên phần xây + xà gồ tường).</summary>
        private void TuongTreo(KhungNoiBo k)
        {
            var l = _l;
            foreach (var ck in k.Cot.Where(c => c.BienTrai || c.BienPhai))
            {
                var t = TuongTai(l, ck.TrucDoc, k.X);
                if (t == null) continue;
                var tam = TamBaoChe(l, t.LoaiTam, t.DayTam);
                var pt = k.K.Tim(ck.Ma)!;
                double z0 = M_(t.CaoXay), z1 = pt.Z1;
                if (z1 <= z0) continue;
                double w = Giao(k.K.XTrai, k.K.XPhai, M_(Math.Min(t.Dau.X, t.Cuoi.X)), M_(Math.Max(t.Dau.X, t.Cuoi.X)));
                if (w <= 0) continue;
                if (tam != null) k.PhanBo(MaTinhTai(tam.Nhom), ck.Ma, HuongTai.Dung, z0, z1, tam.G * w, $"Tường {tam.Ten} {So(tam.G)} × {So(w)} m, từ đỉnh tường xây +{So(z0)}");
                k.PhanBo(MaTinhTai("Thep"), ck.Ma, HuongTai.Dung, z0, z1, l.Ch.TinhTai.XaGoTuong.GiaTri * w, $"Xà gồ tường {So(l.Ch.TinhTai.XaGoTuong.GiaTri)} × {So(w)} m");
                if (l.Mai.ChanMai is { } cm)
                {
                    // Phần tường cao hơn đỉnh cột đứng trên đầu kèo sát cột biên: lực tập trung ở đỉnh cột.
                    double h = M_(cm.ZDinh) - z1, thep = (l.M.KetCau.ChanMai?.KgMotMet ?? 0) * 9.81e-3;
                    if (tam != null) k.TapTrung(MaTinhTai(tam.Nhom), ck.Ma, HuongTai.Dung, z1, tam.G * w * h, $"Tường chắn mái {tam.Ten} {So(tam.G)} × {So(w)} × {So(h)} m");
                    k.TapTrung(MaTinhTai("Thep"), ck.Ma, HuongTai.Dung, z1, thep * w, $"Trụ, xà gồ tường chắn mái {So(thep)} kN/m × {So(w)} m");
                }
            }
        }

        internal static TuongDinhVi? TuongTai(LapTaiTrong l, string truc, double xM) =>
            l.M.KienTruc.Tuong.FirstOrDefault(t => t.Loai == LoaiTuong.BaoChe && t.Truc == truc && xM * 1000 >= Math.Min(t.Dau.X, t.Cuoi.X) - 600 && xM * 1000 <= Math.Max(t.Dau.X, t.Cuoi.X) + 600);

        private void BangTuong()
        {
            var l = _l; var c = l.Ch.TinhTai;
            var daCo = new HashSet<string>();
            foreach (var t in l.M.KienTruc.Tuong.Where(t => t.Loai == LoaiTuong.BaoChe))
            {
                string khoa = $"{t.VatLieu}|{t.Day}|{t.CaoXay}|{t.LoaiTam}|{t.DayTam}";
                if (!daCo.Add(khoa)) continue;
                if (t.CaoXay > 0 && t.LaXay && !l.M.CongTrinh.LaNhaVanPhong)
                {
                    double gam = c.TrongLuongRieng.TryGetValue(t.VatLieu.ToString(), out var v) ? v.GiaTri : 18;
                    double g = TuongTrenDam.GTuong(l, t);
                    double q = g * t.CaoXay / 1000;
                    Dong($"Tường xây trục {t.Truc} (lên dầm móng)", new LopTai($"{t.VatLieu} dày {t.Day:0}, cao {So(M_(t.CaoXay))} m",
                        q, "Xay", $"({So(gam)} × {So(t.Day / 1000)} + {So(c.TrongLuongRieng["VuaTrat"].GiaTri)} × {So(c.DayTratTuong.GiaTri)}) × {So(M_(t.CaoXay))} – truyền xuống dầm móng, không vào khung"), "kN/m");
                }
                var tam = TamBaoChe(l, t.LoaiTam, t.DayTam);
                if (tam != null) Dong($"Tường bao trục {t.Truc} (treo lên cột)", tam);
            }
            _bang.Them("Tường bao", "Xà gồ tường", c.XaGoTuong.Nguon, R(c.XaGoTuong.GiaTri), "kN/m²", "Thep", Gamma("Thep"), new CongThuc("=D{r}*G{r}", R(c.XaGoTuong.GiaTri * Gamma("Thep"))));
        }

        private void DamCauTruc(KhungNoiBo k, double w)
        {
            var l = _l;
            int i = -1;
            foreach (var ct in l.M.CongTrinh.CauTruc)
            {
                i++;
                if (k == l.Khung[0])
                    _bang.Them($"Dầm cầu trục nhịp {ct.Nhip}", $"Dầm + ray Q = {So(ct.SucNang)} T", l.Ch.TinhTai.NguonDamCauTruc, R(NoiSuy(l.Ch.TinhTai.DamCauTruc, ct.SucNang)), "kN/m", "Thep", Gamma("Thep"), new CongThuc("=D{r}*G{r}", R(NoiSuy(l.Ch.TinhTai.DamCauTruc, ct.SucNang) * Gamma("Thep"))));
                if (w <= 0) continue;
                // Đường chạy dừng giữa nhà: chỉ phần bề rộng nhận tải nằm trong đường chạy có dầm cầu trục.
                var dc = Core.QuyTac.DoanChayCauTruc.Tinh(ct, l.M.LuoiTruc, l.M.QuyTacKienTruc.CauTruc);
                double rong = k.K.XPhai - k.K.XTrai;
                double wd = dc.SuotNha || rong <= 0 ? w : w * LapTaiTrong.Giao(k.K.XTrai, k.K.XPhai, M_(dc.X0), M_(dc.X1)) / rong;
                if (wd <= 1e-6) continue;
                double g = NoiSuy(l.Ch.TinhTai.DamCauTruc, ct.SucNang);
                double zVai = M_(ct.CaoDoDinhRay - l.M.QuyTacKienTruc.CauTruc.ChieuCaoRay - (ct.DamCauTruc?.ChieuCao ?? 500));
                foreach (var (ck, yRay) in TinhCauTruc.CotDoRay(l, k, ct))
                {
                    double p = g * wd, e = yRay - ck.Y;
                    k.TapTrung(MaTinhTai("Thep"), ck.Ma, HuongTai.Dung, zVai, p, $"Dầm cầu trục + ray Q = {So(ct.SucNang)} T: {So(g)} kN/m × {So(wd)} m, đặt tại tim ray y = {So(yRay)}");
                    k.Them(MaTinhTai("Thep"), ck.Ma, KieuTai.MoMen, HuongTai.Dung, zVai, zVai, -p * e, -p * e, $"M = −P × e, e = {So(e)} m (tim ray − tim cột)");
                }
            }
        }

        internal static double NoiSuy(List<CauHinh.DiemBang> bang, double x)
        {
            var b = bang.OrderBy(p => p.X).ToList();
            if (b.Count == 0) return 0;
            if (x <= b[0].X) return b[0].Y;
            if (x >= b[b.Count - 1].X) return b[b.Count - 1].Y;
            for (int i = 1; i < b.Count; i++)
                if (x <= b[i].X) return b[i - 1].Y + (b[i].Y - b[i - 1].Y) * (x - b[i - 1].X) / (b[i].X - b[i - 1].X);
            return b[b.Count - 1].Y;
        }

        // ───────────────────────────── sàn văn phòng, sàn thao tác ─────────────────────────────

        internal static List<LopTai> LopSan(LapTaiTrong l)
        {
            var s = l.Ch.TinhTai.San;
            // chiều dày bản: theo mô hình kết cấu (ketCau.vanPhong.sanDay – mốc 7 ghi chiều dày đã thiết kế), không có thì cấu hình
            double day = l.M.KetCau.SanDay > 0 ? l.M.KetCau.SanDay : s.DayBan;
            string nguon = l.M.KetCau.SanDay > 0 ? "mô hình kết cấu (ketCau.vanPhong.sanDay)" : s.NguonDayBan;
            var ds = new List<LopTai> { new($"Bản sàn BTCT dày {day:0} mm", day / 1000 * l.Ch.TinhTai.TrongLuongRieng["Btct"].GiaTri, "Btct", $"25 × {So(day / 1000)} ({nguon})") };
            ds.AddRange(s.LopHoanThien.Select(x => new LopTai(x.Ten, x.GiaTri, x.Nhom, x.Nguon)));
            ds.Add(new LopTai(s.TuongNganQuyDoi.Ten, s.TuongNganQuyDoi.GiaTri, s.TuongNganQuyDoi.Nhom, s.TuongNganQuyDoi.Nguon));
            return ds;
        }

        /// <summary>Cao độ các sàn văn phòng (tầng 2 trở lên), m.</summary>
        internal static List<(int Tang, double Z)> TangSan(LapTaiTrong l)
        {
            var vp = l.M.CongTrinh.KhoiVanPhong;
            var kq = new List<(int, double)>();
            if (vp == null || l.M.KienTruc.VanPhong == null) return kq;
            // Văn phòng ngoài xưởng là khối BTCT riêng (tách khe lún): không truyền tải sàn vào khung ngang xưởng.
            if (vp.LaNgoaiXuong()) return kq;
            double z = vp.CotNenTang1;
            for (int t = 1; t < vp.SoTang; t++) { z += vp.CaoTang(t); kq.Add((t + 1, M_(z))); }
            // Sàn mái văn phòng riêng nếu đỉnh văn phòng thấp hơn đáy kèo đủ nhiều
            z += vp.CaoTang(vp.SoTang);
            var hop = l.M.KienTruc.VanPhong.Value;
            double zDuoiKeo = l.Mai.Zt((hop.Y0 + hop.Y1) / 2) - l.Mai.KetCau.KeoH;
            if (z < zDuoiKeo - 500) kq.Add((vp.SoTang + 1, M_(z)));
            return kq;
        }

        /// <summary>Xưởng nhiều tầng: cao độ tim dầm sàn chính (m) theo mô hình kết cấu, cùng một nguồn với khung kết cấu.</summary>
        internal static List<(int Tang, double Z, double ZTim)> TangSanXuong(LapTaiTrong l)
        {
            var kc = l.M.KetCau;
            return kc.SanXuong.Select(s => (s.Tang, M_(s.Z), M_(s.Z - kc.SanXuongDay - kc.DamChinhSan.H / 2))).ToList();
        }

        /// <summary>Các lớp tĩnh tải sàn xưởng (kN/m²): bản, hoàn thiện, dầm thép/BTCT quy đổi, tải thêm khai báo.</summary>
        internal static List<LopTai> LopSanXuong(LapTaiTrong l)
        {
            var kc = l.M.KetCau; var c = l.Ch.TinhTai;
            var nt = l.M.CongTrinh.KhoiNha.NhieuTang!;
            var ds = new List<LopTai> { new($"Bản sàn BTCT dày {kc.SanXuongDay:0} mm", kc.SanXuongDay / 1000 * c.TrongLuongRieng["Btct"].GiaTri, "Btct", $"25 × {So(kc.SanXuongDay / 1000)} (mô hình kết cấu)") };
            ds.Add(l.M.CongTrinh.LaNhaVanPhong
                ? new LopTai("Gạch lát, vữa lót, trần, ống treo", NhaXuong.Core.QuyTac.QuyTacNhieuTang.TinhTaiHoanThien, "CongTruong", "gạch + vữa lót 40–50 mm ≈ 1,0 kN/m², trần và ống treo 0,5 kN/m²")
                : new LopTai("Hoàn thiện sàn công nghiệp + trần, ống treo", NhaXuong.Core.QuyTac.QuyTacNhieuTang.TinhTaiHoanThien, "CongTruong", NhaXuong.Core.QuyTac.QuyTacNhieuTang.NguonHoanThien));
            double dt = kc.OSanXuong.Where(o => o.Tang == kc.SanXuong[0].Tang).Sum(o => (o.X1 - o.X0) * (o.Y1 - o.Y0)) / 1e6;
            if (dt > 0)
            {
                // dầm chính nằm trong khung: bản thân dầm chính tính riêng theo kN/m trên phần tử khung; ở đây chỉ dầm phụ quy đổi
                double phu = kc.DamSanPhu.Where(d => d.Tang == kc.SanXuong[0].Tang).Sum(d => d.ChieuDai / 1000 * (l.LaThep ? kc.DamPhuSan.KgM * 9.81e-3 : kc.DamPhuSan.B * (kc.DamPhuSan.H - kc.SanXuongDay) / 1e6 * 25));
                ds.Add(new LopTai($"Dầm phụ {kc.DamPhuSan.Ten} quy đổi", phu / dt, l.LaThep ? "Thep" : "Btct", $"Σ dầm phụ một tầng {So(phu, "0")} kN / {So(dt, "0")} m²"));
            }
            if (nt.TinhTaiThem is double them && them > 0) ds.Add(new LopTai("Thiết bị / tường ngăn quy đổi (khai báo)", them, "Xay", "khoiNha.nhieuTang.tinhTaiThem"));
            return ds;
        }

        private void SanXuong()
        {
            var l = _l; var kc = l.M.KetCau;
            var tang = TangSanXuong(l);
            if (tang.Count == 0) return;
            var lop = LopSanXuong(l);
            foreach (var x in lop) Dong(l.M.CongTrinh.ChuTheoNha("Sàn xưởng nhiều tầng"), x);
            var c = l.Ch.TinhTai;
            double gDam = l.LaThep ? kc.DamChinhSan.KgM * 9.81e-3 : kc.DamChinhSan.B * (kc.DamChinhSan.H - kc.SanXuongDay) / 1e6 * c.TrongLuongRieng["Btct"].GiaTri;
            string nhomDam = l.LaThep ? "Thep" : "Btct";
            var mang = TuongTrenDam.CacMang(l); var xKhung = l.Khung.Select(k => k.X).ToList();
            foreach (var g in mang.GroupBy(m => (m.Ten, m.Q))) Dong("Tường xây (dầm sàn, dầm móng)", new LopTai(g.Key.Ten, g.Key.Q, "Xay", $"tầng {string.Join(", ", g.Select(m => m.Tang).Distinct())}; không trừ lỗ cửa"), "kN/m");
            _bang.Them("Dầm sàn chính", $"Bản thân {kc.DamChinhSan.Ten}", l.LaThep ? $"{So(kc.DamChinhSan.KgM, "0.0")} kg/m × 0,00981" : "phần dưới bản × 25", R(gDam), "kN/m", nhomDam, Gamma(nhomDam), new CongThuc("=D{r}*G{r}", R(gDam * Gamma(nhomDam))));
            foreach (var k in l.Khung)
            {
                double y0 = k.Cot.First().Y, y1 = k.Cot.Last().Y;
                double w = k.K.BeRongTai;
                TuongTrenDam.TruyenVaoKhung(k, mang, xKhung, MaTinhTai("Xay"), t => (tang.First(x => x.Tang == t).ZTim, $"SX{t}"));
                foreach (var (t, z, zt) in tang)
                {
                    string ma = $"SX{t}";
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = ma, Loai = "DamSanXuong", Y0 = y0, Z0 = zt, Y1 = y1, Z1 = zt, MoTa = $"Dầm sàn chính tầng {t} (mặt sàn +{So(z, "0.000")}), nhận tải sàn trên dải {So(w)} m" });
                    foreach (var g in lop.GroupBy(x => x.Nhom))
                        k.PhanBo(MaTinhTai(g.Key), ma, HuongTai.Dung, y0, y1, g.Sum(x => x.G) * w, $"Sàn tầng {t}: {string.Join(" + ", g.Select(x => x.Ten))} = {So(g.Sum(x => x.G))} × {So(w)} m");
                    k.PhanBo(MaTinhTai(nhomDam), ma, HuongTai.Dung, y0, y1, gDam, $"Bản thân dầm sàn chính {kc.DamChinhSan.Ten}");
                }
            }
        }

        private void San(List<LopTai> lopMai)
        {
            var l = _l;
            SanXuong();
            var tang = TangSan(l);
            var hop = l.M.KienTruc.VanPhong;
            if (tang.Count > 0 && hop != null)
            {
                var lop = LopSan(l);
                foreach (var x in lop) Dong("Sàn văn phòng (BTCT)", x);
                var (x0, y0, x1, y1) = (M_(hop.Value.X0), M_(hop.Value.Y0), M_(hop.Value.X1), M_(hop.Value.Y1));
                foreach (var k in l.Khung)
                {
                    double w = Giao(k.K.XTrai, k.K.XPhai, x0, x1);
                    if (w <= 0) continue;
                    foreach (var (t, z) in tang)
                    {
                        string ma = $"S{t}";
                        if (k.K.Tim(ma) == null)
                            k.K.PhanTu.Add(new PhanTuKhung { Ma = ma, Loai = "DamSan", Y0 = y0, Z0 = z, Y1 = y1, Z1 = z, MoTa = $"Dầm sàn {(t > l.M.CongTrinh.KhoiVanPhong!.SoTang ? "mái" : "tầng " + t)} văn phòng (nhận tải sàn trên dải {So(w)} m)" });
                        foreach (var g in lop.GroupBy(x => x.Nhom))
                            k.PhanBo(MaTinhTai(g.Key), ma, HuongTai.Dung, y0, y1, g.Sum(x => x.G) * w, $"Sàn: {string.Join(" + ", g.Select(x => x.Ten))} = {So(g.Sum(x => x.G))} × {So(w)} m");
                    }
                }
            }
            int i = 0;
            foreach (var s in l.Kb.SanThaoTac)
            {
                i++;
                var (x0, x1, y0, y1) = PhamVi(l, s.TuTrucNgang, s.DenTrucNgang, s.TuTrucDoc, s.DenTrucDoc, $"taiTrong.sanThaoTac[{i - 1}]");
                if (x1 <= x0) continue;
                Dong($"Sàn thao tác {i}: {s.Ten}", new LopTai("Sàn thép/grating + dầm phụ (khai báo)", s.TinhTai, "Thep", "taiTrong.sanThaoTac"));
                foreach (var k in l.Khung)
                {
                    double w = Giao(k.K.XTrai, k.K.XPhai, x0, x1);
                    if (w <= 0) continue;
                    string ma = $"STT{i}";
                    k.K.PhanTu.Add(new PhanTuKhung { Ma = ma, Loai = "DamSanThaoTac", Y0 = y0, Z0 = M_(s.CaoDo), Y1 = y1, Z1 = M_(s.CaoDo), MoTa = $"Dầm sàn thao tác {s.Ten}" });
                    k.PhanBo(MaTinhTai("Thep"), ma, HuongTai.Dung, y0, y1, s.TinhTai * w, $"Sàn thao tác {So(s.TinhTai)} × {So(w)} m");
                }
            }
        }

        internal static (double X0, double X1, double Y0, double Y1) PhamVi(LapTaiTrong l, string tn, string dn, string td, string dd, string duong)
        {
            var a = l.M.LuoiTruc.Tim(tn); var b = l.M.LuoiTruc.Tim(dn); var c = l.M.LuoiTruc.Tim(td); var d = l.M.LuoiTruc.Tim(dd);
            if (a == null || b == null || c == null || d == null) { l.Tb.Loi(duong, "Trục giới hạn sàn thao tác không có trong lưới trục."); return (0, 0, 0, 0); }
            return (M_(Math.Min(a.ToaDo, b.ToaDo)), M_(Math.Max(a.ToaDo, b.ToaDo)), M_(Math.Min(c.ToaDo, d.ToaDo)), M_(Math.Max(c.ToaDo, d.ToaDo)));
        }
    }

    /// <summary>Hoạt tải: mái (theo từng nhịp), sàn văn phòng theo công năng phòng, sàn thao tác.</summary>
    internal sealed class TinhHoatTai
    {
        private readonly LapTaiTrong _l;
        private readonly BangTinh _bang = new()
        {
            Ten = "HoatTai", TieuDe = "HOẠT TẢI TIÊU CHUẨN (kN/m²)",
            Cot = { "Vị trí", "Công năng (mã)", "p tiêu chuẩn", "γf", "p tính toán", "Căn cứ" },
            DoRong = { 36, 36, 12, 7, 12, 100 },
        };
        public TinhHoatTai(LapTaiTrong l) { _l = l; }

        internal static string KhongDau(string s)
        {
            var n = s.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();
            foreach (var ch in n)
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) != System.Globalization.UnicodeCategory.NonSpacingMark) sb.Append(ch == 'đ' ? 'd' : ch);
            return sb.ToString();
        }

        internal CauHinh.HoatTaiCongNang CongNangPhong(PhongDinhVi p)
        {
            var h = _l.Ch.HoatTai;
            if (p.LaHanhLang) return h.Tim(h.HanhLang);
            if (p.LaWc) return h.Tim(h.Wc);
            var t = KhongDau(p.Ten);
            foreach (var c in h.CongNang)
                if (c.TuKhoa.Any(k => t.Contains(k))) return c;
            return h.Tim(h.MacDinh);
        }

        public void Lap()
        {
            var l = _l; var h = l.Ch.HoatTai; var mai = l.Mai;
            double p = l.Kb.HoatTaiMai ?? h.Mai.GiaTri;
            _bang.Them("Mái", $"{h.Mai.Ten} ({h.Mai.Ma})", p, h.Mai.GammaF, new CongThuc("=C{r}*D{r}", R(p * h.Mai.GammaF)), l.Kb.HoatTaiMai != null ? "khai báo taiTrong.hoatTaiMai" : h.Mai.Nguon);

            // Mái: mỗi nhịp một trường hợp, phân bố trên hình chiếu bằng
            var nhip = l.M.LuoiTruc.TrucDocChinh.Select(t => M_(t.ToaDo)).ToList();
            int soNhip = nhip.Count - 1;
            var tacDong = new TacDong { Ma = "HT_MAI", Ten = "Hoạt tải mái", Loai = LoaiTacDong.TamThoiNganHan };
            for (int n = 1; n <= soNhip; n++)
            {
                string ma = soNhip == 1 ? "HTM" : $"HTM{n}";
                double ya = n == 1 ? double.NegativeInfinity : nhip[n - 1], yb = n == soNhip ? double.PositiveInfinity : nhip[n];
                l.ThemTruongHop(ma, soNhip == 1 ? "Hoạt tải mái" : $"Hoạt tải mái nhịp {n} ({l.M.LuoiTruc.TrucDocChinh.ElementAt(n - 1).Ten}–{l.M.LuoiTruc.TrucDocChinh.ElementAt(n).Ten})", LoaiTacDong.TamThoiNganHan, "HT_MAI", h.Mai.GammaF, h.Mai.Nguon);
                foreach (var k in l.Khung)
                {
                    double w = k.K.BeRongTai;
                    var lo = k.CuaTroi.Select(x => (M_(x.Ct.YTim - x.Ct.Rong / 2), M_(x.Ct.YTim + x.Ct.Rong / 2))).ToList();
                    foreach (var (pt, mat) in k.Mai)
                    {
                        double a = Math.Max(M_(mat.Y0), ya), b = Math.Min(M_(mat.Y1), yb);
                        if (b <= a) continue;
                        foreach (var (s, e) in TinhTinhTai.TruLo(a, b, lo))
                            k.PhanBo(ma, pt, HuongTai.Dung, s, e, p * w, $"{So(p)} × {So(w)} m (hình chiếu bằng)");
                    }
                    foreach (var (so, ct) in k.CuaTroi)
                    {
                        if (M_(ct.YTim) < ya || M_(ct.YTim) > yb) continue;
                        foreach (var pm in new[] { $"CTM{so}-T", $"CTM{so}-P" })
                        {
                            var e = k.K.Tim(pm)!;
                            k.PhanBo(ma, pm, HuongTai.Dung, Math.Min(e.Y0, e.Y1), Math.Max(e.Y0, e.Y1), p * w, $"Mái cửa trời {So(p)} × {So(w)} m");
                        }
                    }
                }
                tacDong.BienThe.Add(new BienThe { Ten = ma, ThanhPhan = { (ma, 1.0) } });
            }
            if (soNhip > 1)
                tacDong.BienThe.Add(new BienThe { Ten = "HTM toàn mái", ThanhPhan = Enumerable.Range(1, soNhip).Select(n => ($"HTM{n}", 1.0)).ToList() });
            l.Kq.TacDong.Add(tacDong);

            SanVanPhong();
            SanXuong();
            SanThaoTac();
            l.Kq.Bang.Add(_bang);
        }

        private void SanVanPhong()
        {
            var l = _l;
            var tang = TinhTinhTai.TangSan(l);
            if (tang.Count == 0) return;
            var vp = l.M.CongTrinh.KhoiVanPhong!;
            var hop = l.M.KienTruc.VanPhong!.Value;
            string ma = "HTS";
            var dsDaGhi = new HashSet<string>();
            foreach (var (t, z) in tang)
            {
                bool laMai = t > vp.SoTang;
                // Sàn tầng t mang phòng tầng t; sàn mái mang hoạt tải mái.
                var phong = laMai ? new List<PhongDinhVi>() : l.M.KienTruc.Phong.Where(p => p.Tang == t).ToList();
                foreach (var k in l.Khung)
                {
                    double xa = k.K.XTrai, xb = k.K.XPhai;
                    if (Giao(xa, xb, M_(hop.X0), M_(hop.X1)) <= 0) continue;
                    string pt = $"S{t}";
                    if (laMai || phong.Count == 0)
                    {
                        var cn = laMai ? l.Ch.HoatTai.Mai : l.Ch.HoatTai.Tim(l.Ch.HoatTai.MacDinh);
                        double w = Giao(xa, xb, M_(hop.X0), M_(hop.X1));
                        k.PhanBo(ma, pt, HuongTai.Dung, M_(hop.Y0), M_(hop.Y1), cn.GiaTri * w, $"{cn.Ten} {So(cn.GiaTri)} × {So(w)} m");
                        if (dsDaGhi.Add($"{t}|{cn.Ma}")) _bang.Them($"Sàn {(laMai ? "mái" : "tầng " + t)} văn phòng", $"{cn.Ten} ({cn.Ma})", cn.GiaTri, cn.GammaF, new CongThuc("=C{r}*D{r}", R(cn.GiaTri * cn.GammaF)), cn.Nguon);
                        continue;
                    }
                    foreach (var p in phong)
                    {
                        double w = Giao(xa, xb, M_(p.X0), M_(p.X1));
                        if (w <= 0) continue;
                        var cn = CongNangPhong(p);
                        k.PhanBo(ma, pt, HuongTai.Dung, M_(p.Y0), M_(p.Y1), cn.GiaTri * w, $"{p.Ten}: {cn.Ma} {So(cn.GiaTri)} × {So(w)} m");
                        if (dsDaGhi.Add($"{t}|{p.Ten}")) _bang.Them($"Tầng {t}: {p.Ten}", $"{cn.Ten} ({cn.Ma})", cn.GiaTri, cn.GammaF, new CongThuc("=C{r}*D{r}", R(cn.GiaTri * cn.GammaF)), cn.Nguon);
                    }
                    foreach (var thang in l.M.KienTruc.OThang.Where(th => t >= th.TangTu && t <= th.TangDen))
                    {
                        double w = Giao(xa, xb, M_(thang.X0), M_(thang.X1));
                        var cn = l.Ch.HoatTai.Tim(l.Ch.HoatTai.CauThang);
                        if (w > 0) k.PhanBo(ma, pt, HuongTai.Dung, M_(thang.Y0), M_(thang.Y1), cn.GiaTri * w, $"Ô cầu thang: {cn.Ma} {So(cn.GiaTri)} × {So(w)} m");
                        if (w > 0 && dsDaGhi.Add($"{t}|thang")) _bang.Them($"Tầng {t}: ô cầu thang", $"{cn.Ten} ({cn.Ma})", cn.GiaTri, cn.GammaF, new CongThuc("=C{r}*D{r}", R(cn.GiaTri * cn.GammaF)), cn.Nguon);
                    }
                }
            }
            if (!l.Khung.Any(k => k.K.Tai.Any(x => x.TruongHop == ma))) return;
            var g = l.Ch.HoatTai.Tim(l.Ch.HoatTai.MacDinh).GammaF;
            l.ThemTruongHop(ma, "Hoạt tải sàn văn phòng (theo công năng từng phòng)", LoaiTacDong.TamThoiNganHan, "HT_SAN", g, "TCVN 2737:2023 Bảng 4 (công năng theo tên phòng, xem trang HoatTai)");
            l.Kq.TacDong.Add(new TacDong { Ma = "HT_SAN", Ten = "Hoạt tải sàn văn phòng", Loai = LoaiTacDong.TamThoiNganHan, BienThe = { new BienThe { Ten = ma, ThanhPhan = { (ma, 1.0) } } } });
        }

        private void SanXuong()
        {
            var l = _l;
            var tang = TinhTinhTai.TangSanXuong(l);
            if (tang.Count == 0) return;
            var nt = l.M.KienTruc.NhieuTang!;
            double p = nt.HoatTaiSan;
            var cn = l.Ch.HoatTai.Tim(l.Ch.HoatTai.MacDinh);
            double gf = GammaSanXuong(p);
            _bang.Them(l.M.CongTrinh.ChuTheoNha("Sàn xưởng các tầng"), l.M.CongTrinh.LaNhaVanPhong ? "Văn phòng, hành lang, sảnh, thang" : "Sản xuất (theo dây chuyền)", p, gf, new CongThuc("=C{r}*D{r}", R(p * gf)), nt.NguonHoatTaiSan + "; γf theo TCVN 2737:2023 (p < 2 kN/m²: 1,3; p ≥ 2: 1,2)");
            foreach (var k in l.Khung)
            {
                double y0 = k.Cot.First().Y, y1 = k.Cot.Last().Y, w = k.K.BeRongTai;
                foreach (var (t, _, _) in tang) k.PhanBo("HTSX", $"SX{t}", HuongTai.Dung, y0, y1, p * w, $"Hoạt tải sàn tầng {t}: {So(p)} × {So(w)} m");
            }
            l.ThemTruongHop("HTSX", l.M.CongTrinh.ChuTheoNha("Hoạt tải sàn xưởng (mọi tầng)"), LoaiTacDong.TamThoiNganHan, "HT_SX", gf, nt.NguonHoatTaiSan);
            l.Kq.TacDong.Add(new TacDong { Ma = "HT_SX", Ten = l.M.CongTrinh.ChuTheoNha("Hoạt tải sàn xưởng"), Loai = LoaiTacDong.TamThoiNganHan, BienThe = { new BienThe { Ten = "HTSX", ThanhPhan = { ("HTSX", 1.0) } } } });
        }

        /// <summary>γf hoạt tải sàn xưởng theo TCVN 2737:2023: p &lt; 2 kN/m² lấy 1,3; p ≥ 2 lấy 1,2.</summary>
        internal static double GammaSanXuong(double p) => p < 2 ? 1.3 : 1.2;

        private void SanThaoTac()
        {
            var l = _l; int i = 0;
            var cn = l.Ch.HoatTai.SanThaoTac;
            foreach (var s in l.Kb.SanThaoTac)
            {
                i++;
                double p = s.HoatTai ?? cn.GiaTri;
                var (x0, x1, y0, y1) = TinhTinhTai.PhamVi(l, s.TuTrucNgang, s.DenTrucNgang, s.TuTrucDoc, s.DenTrucDoc, $"taiTrong.sanThaoTac[{i - 1}]");
                foreach (var k in l.Khung)
                {
                    double w = Giao(k.K.XTrai, k.K.XPhai, x0, x1);
                    if (w > 0) k.PhanBo("HTT", $"STT{i}", HuongTai.Dung, y0, y1, p * w, $"{s.Ten} {So(p)} × {So(w)} m");
                }
                _bang.Them($"Sàn thao tác {i}: {s.Ten}", $"{cn.Ten} ({cn.Ma})", p, cn.GammaF, new CongThuc("=C{r}*D{r}", R(p * cn.GammaF)), s.HoatTai != null ? "khai báo" : cn.Nguon);
            }
            if (i == 0) return;
            l.ThemTruongHop("HTT", "Hoạt tải sàn thao tác", LoaiTacDong.TamThoiNganHan, "HT_STT", cn.GammaF, cn.Nguon);
            l.Kq.TacDong.Add(new TacDong { Ma = "HT_STT", Ten = "Hoạt tải sàn thao tác", Loai = LoaiTacDong.TamThoiNganHan, BienThe = { new BienThe { Ten = "HTT", ThanhPhan = { ("HTT", 1.0) } } } });
        }
    }
}
