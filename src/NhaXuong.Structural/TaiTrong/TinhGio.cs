using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.CauHinh;
using static NhaXuong.Structural.TaiTrong.LapTaiTrong;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Số liệu gió trung gian (để thuyết minh và đối chiếu tay). Đơn vị kN/m², m.</summary>
    public sealed class KetQuaGio
    {
        public string Vung { get; set; } = "";
        public string DiaHinh { get; set; } = "";
        public double W0 { get; set; }
        public double W3s10 { get; set; }
        /// <summary>Chiều cao nhà h (đỉnh mái / cửa trời), chiều dài L (theo X), bề rộng Bn (theo Y), m.</summary>
        public double H { get; set; }
        public double L { get; set; }
        public double Bn { get; set; }
        public double Ze { get; set; }
        public double K { get; set; }
        public double Gf { get; set; }
        public double GammaF { get; set; }
        /// <summary>Áp lực tiêu chuẩn ứng với c = 1: Wk/c = W3s,10 · k(ze) · Gf.</summary>
        public double WDonVi => W3s10 * K * Gf;
        public double BetaDo { get; set; }
        /// <summary>e cho gió vuông góc nóc (θ = 0°) và dọc nóc (θ = 90°).</summary>
        public double E0 { get; set; }
        public double E90 { get; set; }
        public double CeD0 { get; set; }
        public double CeE0 { get; set; }
        public double CeD90 { get; set; }
        public double CeE90 { get; set; }
        /// <summary>Hệ số mái đã nội suy theo góc dốc: vùng → [âm, dương].</summary>
        public Dictionary<string, double[]> Mai0 { get; set; } = new();
        public Dictionary<string, double[]> Mai90 { get; set; } = new();
        public double CiDuong { get; set; }
        public double CiAm { get; set; }
        public bool CoPhuongAnDuong { get; set; }
        /// <summary>Lực gió dọc nhà tổng lên hai tường hồi (tiêu chuẩn), kN – để tính giằng.</summary>
        public double LucDocNha { get; set; }
    }

    /// <summary>Tải gió theo TCVN 2737:2023 mục 10 và Phụ lục F: Wk = W3s,10 · k(ze) · c · Gf, c = ce − ci.</summary>
    internal sealed class TinhGio
    {
        private readonly LapTaiTrong _l;
        private readonly CauHinhGio _c;
        private readonly KetQuaGio _g = new();
        private readonly BangTinh _bang = new()
        {
            Ten = "Gio", TieuDe = "TẢI TRỌNG GIÓ – TCVN 2737:2023 (Wk = W3s,10 · k(ze) · c · Gf)",
            Cot = { "Đại lượng", "Ký hiệu", "Giá trị", "Đơn vị", "Diễn giải / căn cứ" },
            DoRong = { 52, 14, 12, 9, 110 },
        };

        public TinhGio(LapTaiTrong l) { _l = l; _c = l.Ch.Gio; }

        internal static double HeSoK(DiaHinhGio dh, double z)
        {
            double ze = Math.Max(z, dh.ZMin);
            return Math.Min(dh.KMax, 2.01 * Math.Pow(ze / dh.Zg, 2 / dh.Alpha));
        }

        internal static double[] NoiSuyMai(List<HangMai> bang, double beta, string vung)
        {
            var b = bang.Where(h => h.Vung.ContainsKey(vung)).OrderBy(h => h.Beta).ToList();
            if (beta <= b[0].Beta) return b[0].Vung[vung];
            if (beta >= b[b.Count - 1].Beta) return b[b.Count - 1].Vung[vung];
            for (int i = 1; i < b.Count; i++)
                if (beta <= b[i].Beta)
                {
                    double t = (beta - b[i - 1].Beta) / (b[i].Beta - b[i - 1].Beta);
                    var a = b[i - 1].Vung[vung]; var c = b[i].Vung[vung];
                    return new[] { a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t };
                }
            return b[b.Count - 1].Vung[vung];
        }

        internal static (double D, double E) HeSoTuong(List<HangTuong> bang, double hTrenD)
        {
            var b = bang.OrderBy(h => h.HTrenD).ToList();
            if (hTrenD <= b[0].HTrenD) return (b[0].D, b[0].E);
            if (hTrenD >= b[b.Count - 1].HTrenD) return (b[b.Count - 1].D, b[b.Count - 1].E);
            for (int i = 1; i < b.Count; i++)
                if (hTrenD <= b[i].HTrenD)
                {
                    double t = (hTrenD - b[i - 1].HTrenD) / (b[i].HTrenD - b[i - 1].HTrenD);
                    return (b[i - 1].D + (b[i].D - b[i - 1].D) * t, b[i - 1].E + (b[i].E - b[i - 1].E) * t);
                }
            return (b[b.Count - 1].D, b[b.Count - 1].E);
        }

        public void Lap()
        {
            var l = _l; var dd = l.M.CongTrinh.ThongTin.DiaDiem; var mai = l.Mai;
            var kb = l.Kb.Gio;
            _g.Vung = dd.VungGio; _g.DiaHinh = dd.DangDiaHinh.ToString();
            string dgW0;
            if (kb?.W0 is double w0) { _g.W0 = w0; dgW0 = "khai báo taiTrong.gio.w0"; }
            else _g.W0 = _c.LayW0(dd.VungGio, out dgW0);
            _g.W3s10 = _c.HeSoChuKyLap.GiaTri * _g.W0;
            var (x0, y0, x1, y1) = l.HopNha;
            _g.L = x1 - x0; _g.Bn = y1 - y0;
            double dinhCt = mai.CuaTroi.Count > 0 ? mai.CuaTroi.Max(c => c.ZDinh) : 0;
            _g.H = M_(Math.Max(mai.DinhMai, dinhCt));
            var dh = _c.DiaHinh[_g.DiaHinh];
            _g.Ze = _g.H;
            _g.K = HeSoK(dh, _g.Ze);
            _g.Gf = kb?.Gf ?? _c.Gf.GiaTri;
            _g.GammaF = _c.GammaF.GiaTri;
            _g.BetaDo = Math.Atan(mai.DoDoc / 100) * 180 / Math.PI;
            _g.E0 = Math.Min(_g.L, 2 * _g.H);
            _g.E90 = Math.Min(_g.Bn, 2 * _g.H);
            (_g.CeD0, _g.CeE0) = HeSoTuong(_c.TuongDE, _g.H / _g.Bn);
            (_g.CeD90, _g.CeE90) = HeSoTuong(_c.TuongDE, _g.H / _g.L);
            foreach (var v in new[] { "F", "G", "H", "I", "J" }) _g.Mai0[v] = NoiSuyMai(_c.MaiTheta0, _g.BetaDo, v);
            foreach (var v in new[] { "F", "G", "H", "I" }) _g.Mai90[v] = NoiSuyMai(_c.MaiTheta90, _g.BetaDo, v);
            _g.CiDuong = kb?.CiDuong ?? _c.CiDuong; _g.CiAm = kb?.CiAm ?? _c.CiAm;
            _g.CoPhuongAnDuong = new[] { "F", "G", "H" }.Max(v => _g.Mai0[v][1]) >= _c.NguongApLucDuong;
            string cachZe = kb?.CachLayZe ?? _c.CachLayZe;
            if (_g.H > _g.Bn) l.Tb.CanhBao("khoiNha", $"Chiều cao nhà {So(_g.H)} m > bề rộng {So(_g.Bn)} m: ze lấy theo 10.2.4 cần chia vùng, phần mềm đang lấy ze = h (thiên về an toàn với nhà thấp) – kỹ sư kiểm tra.");
            if (mai.Dang is DangMai.MotMaiDoc or DangMai.RangCua)
                l.Tb.CanhBao("kienTruc.mai.dang", $"Mái {mai.Dang}: hệ số khí động đang lấy tạm theo bảng mái dốc hai phía (F.5a/F.5b) cho từng mặt; kỹ sư thay bằng bảng mái một dốc / răng cưa của Phụ lục F.");

            ThuyetMinh(dgW0, dh, cachZe);

            // Trường hợp tải
            var td = new TacDong { Ma = "GIO", Ten = "Tải gió", Loai = LoaiTacDong.TamThoiNganHan };
            var dsCi = new[] { (_g.CiDuong, "ci = " + So(_g.CiDuong, "+0.0;−0.0")), (_g.CiAm, "ci = " + So(_g.CiAm, "+0.0;−0.0")) };
            int so = 0;
            void Them(string ten, Action<KhungNoiBo, string, double> datTai, double ci)
            {
                so++;
                string ma = "GIO" + so;
                l.ThemTruongHop(ma, ten, LoaiTacDong.TamThoiNganHan, "GIO", _g.GammaF, $"{_c.GammaF.Nguon}; {_c.NguonMai}");
                foreach (var k in l.Khung) datTai(k, ma, ci);
                td.BienThe.Add(new BienThe { Ten = ma, ThanhPhan = { (ma, 1.0) } });
            }
            foreach (int huong in new[] { +1, -1 })
                foreach (bool duong in _g.CoPhuongAnDuong ? new[] { false, true } : new[] { false })
                    foreach (var (ci, tci) in dsCi)
                        Them($"Gió ngang {(huong > 0 ? "trái → phải (thổi theo +Y, đón gió trục A)" : "phải → trái (thổi theo −Y)")}, mái {(duong ? "áp lực dương" : "hút")}, {tci}",
                            (k, ma, c) => GioNgang(k, ma, huong, duong, c, cachZe), ci);
            foreach (int huong in new[] { +1, -1 })
                foreach (var (ci, tci) in dsCi)
                    Them($"Gió dọc nhà {(huong > 0 ? "từ đầu hồi trục đầu" : "từ đầu hồi trục cuối")}, {tci}", (k, ma, c) => GioDoc(k, ma, huong, c), ci);
            l.Kq.TacDong.Add(td);
            l.Kq.Gio = _g;
            l.Kq.Bang.Add(_bang);
        }

        private void ThuyetMinh(string dgW0, DiaHinhGio dh, string cachZe)
        {
            var b = _bang; var g = _g;
            b.Them("Vùng áp lực gió / dạng địa hình", "", g.Vung + " / " + g.DiaHinh, "", "khoiNha → thongTin.diaDiem");
            b.Them("Áp lực gió cơ sở (3 s, 20 năm)", "W0", R(g.W0), "kN/m²", dgW0 + " – " + _c.NguonW0);
            b.Them("Áp lực gió 3 s, chu kỳ lặp 10 năm", "W3s,10", new CongThuc($"={So(_c.HeSoChuKyLap.GiaTri).Replace(',', '.')}*C{{r-1}}", R(g.W3s10)), "kN/m²", _c.HeSoChuKyLap.Nguon);
            b.Them("Chiều cao nhà (đỉnh mái / cửa trời)", "h", R(g.H), "m", "");
            b.Them("Kích thước mặt bằng theo mép bao che", "L × B", $"{So(g.L)} × {So(g.Bn)}", "m", "L dọc nhà (X), B ngang nhà (Y)");
            b.Them("Độ cao tương đương", "ze", R(g.Ze), "m", cachZe == "TheoCaoDo" ? "tường đón gió lấy k(z) theo cao độ, các mặt khác ze = h" : _c.NguonZe);
            b.Them("Tham số địa hình", "zg; zmin; α; kmax", $"{So(dh.Zg)}; {So(dh.ZMin)}; {So(dh.Alpha)}; {So(dh.KMax)}", "m", _c.NguonDiaHinh);
            b.Them("Hệ số độ cao", "k(ze)", new CongThuc($"=MIN({So(dh.KMax).Replace(',', '.')},2.01*(MAX(C{{r-2}},{So(dh.ZMin).Replace(',', '.')})/{So(dh.Zg).Replace(',', '.')})^(2/{So(dh.Alpha).Replace(',', '.')}))", R(g.K)), "", "k = 2,01 (ze/zg)^(2/α)");
            b.Them("Hệ số giật", "Gf", g.Gf, "", _c.Gf.Nguon);
            b.Them("Áp lực tiêu chuẩn ứng với c = 1", "W3s,10·k·Gf", new CongThuc("=C{r-7}*C{r-2}*C{r-1}", R(g.WDonVi)), "kN/m²", "nhân với c = ce − ci cho từng vùng");
            b.Them("Hệ số độ tin cậy", "γf", g.GammaF, "", _c.GammaF.Nguon + " (nằm trong hệ số tổ hợp)");
            b.Them("Áp lực tính toán ứng với c = 1", "γf·Wk/c", new CongThuc("=C{r-2}*C{r-1}", R(g.WDonVi * g.GammaF)), "kN/m²", "");
            b.Them("Góc dốc mái", "β", R(g.BetaDo), "độ", $"i = {So(_l.Mai.DoDoc)} %");
            b.Them("Bề rộng vùng, gió vuông góc nóc", "e (θ = 0°)", R(g.E0), "m", "e = min(b; 2h), b = L");
            b.Them("Bề rộng vùng, gió dọc nóc", "e (θ = 90°)", R(g.E90), "m", "e = min(b; 2h), b = B");
            b.Them("Tường đón gió / khuất gió, θ = 0°", "ce D; E", $"{So(g.CeD0, "0.00")}; {So(g.CeE0, "0.00")}", "", $"h/d = {So(g.H / g.Bn, "0.000")} – {_c.NguonTuong}");
            b.Them("Tường hồi đón / khuất gió, θ = 90°", "ce D; E", $"{So(g.CeD90, "0.00")}; {So(g.CeE90, "0.00")}", "", $"h/d = {So(g.H / g.L, "0.000")}");
            b.Them("Tường dọc khi gió dọc nhà", "ce A; B; C", string.Join("; ", "ABC".Select(v => So(_c.TuongABC[v.ToString()], "0.0"))), "", "A: 0…e/5, B: e/5…e, C: > e tính từ đầu hồi đón gió");
            foreach (var v in g.Mai0) b.Them($"Mái θ = 0°, vùng {v.Key}", $"ce,{v.Key}", $"{So(v.Value[0], "0.00")} / {So(v.Value[1], "+0.00;−0.00")}", "", "âm / dương, nội suy theo β – " + VungMai0(v.Key));
            foreach (var v in g.Mai90) b.Them($"Mái θ = 90°, vùng {v.Key}", $"ce,{v.Key}", So(v.Value[0], "0.00"), "", VungMai90(v.Key));
            b.Them("Mái nhịp sau (nhà nhiều nhịp, θ = 0°)", "ce", _c.CeMaiNhipSau.GiaTri, "", _c.CeMaiNhipSau.Nguon);
            b.Them("Cửa trời: mặt đón gió; khuất gió; mái", "ce", $"{So(_c.CuaTroi.MatDonGio, "+0.0;−0.0")}; {So(_c.CuaTroi.MatKhuatGio, "+0.0;−0.0")}; {So(_c.CuaTroi.Mai, "+0.0;−0.0")}", "", _c.CuaTroi.Nguon);
            b.Them("Áp lực trong", "ci", $"{So(g.CiDuong, "+0.0;−0.0")} / {So(g.CiAm, "+0.0;−0.0")}", "", _c.NguonCi);
            b.Them("Phương án áp lực dương trên mái đón gió", "", g.CoPhuongAnDuong ? "có" : "không", "", $"chỉ lập khi ce dương vùng F/G/H ≥ {So(_c.NguongApLucDuong)}");
            // Bảng áp lực theo cao độ
            var dh2 = dh;
            foreach (var z in new[] { dh.ZMin, 5, 10, M_(_l.Mai.CaoDoDinhCot), _g.H }.Distinct().OrderBy(z => z))
                b.Them($"Áp lực Wk/c tại z = {So(z)} m", "k(z); Wk/c", $"{So(HeSoK(dh2, z), "0.000")}; {So(g.W3s10 * HeSoK(dh2, z) * g.Gf, "0.000")}", "kN/m²", "tham khảo theo cao độ");
            // Lực dọc nhà lên tường hồi (giằng)
            double aHoi = _g.Bn * (M_(_l.Mai.CaoDoDinhCot) + (_g.H - M_(_l.Mai.CaoDoDinhCot)) / 2);
            g.LucDocNha = (g.CeD90 - g.CeE90) * g.WDonVi * aHoi;
            b.Them("Lực gió dọc nhà lên hai tường hồi (tiêu chuẩn)", "Fdọc", R(g.LucDocNha), "kN", $"(D − E) × Wk/c × A hồi, A ≈ {So(aHoi, "0.0")} m² – dùng tính hệ giằng dọc, cột hồi (mốc 8)");
            b.GhiChu.Add("Quy ước: ce dương = áp lực ép vào mặt; ci dương = áp lực trong đẩy ra ngoài; tải lên kết cấu dùng c = ce − ci.");
            b.GhiChu.Add("Khung nhận gió trên dải bề rộng của nó; khi dải nằm qua nhiều vùng (A/B/C, F/G/H/I) hệ số được lấy trung bình theo chiều dài dải (tích phân chính xác theo ranh giới vùng).");
            b.GhiChu.Add("Bỏ qua lực ma sát gió (cf) trên mái dài; mốc 8 bổ sung nếu cần cho hệ giằng.");
        }

        private string VungMai0(string v) => v switch
        {
            "F" => $"mép mái đón gió, sâu e/10 = {So(_g.E0 / 10)} m, cách đầu hồi ≤ e/4 = {So(_g.E0 / 4)} m",
            "G" => $"mép mái đón gió, sâu e/10 = {So(_g.E0 / 10)} m, đoạn giữa",
            "H" => "phần còn lại mặt mái đón gió",
            "I" => "phần còn lại mặt mái khuất gió",
            _ => $"mặt khuất gió sát nóc, rộng e/10 = {So(_g.E0 / 10)} m",
        };
        private string VungMai90(string v) => v switch
        {
            "F" => $"đầu hồi đón gió, sâu e/10 = {So(_g.E90 / 10)} m, cách mép dọc ≤ e/4 = {So(_g.E90 / 4)} m",
            "G" => $"đầu hồi đón gió, sâu e/10 = {So(_g.E90 / 10)} m, đoạn giữa",
            "H" => $"từ e/10 đến e/2 = {So(_g.E90 / 2)} m",
            _ => "phần còn lại",
        };

        // ───────────────────────────── đặt tải lên khung ─────────────────────────────

        /// <summary>Tích phân hệ số c(x) trên dải [a, b] (m·hệ số), chia theo các ranh giới cho trước.</summary>
        internal static double TichPhan(double a, double b, IEnumerable<double> ranhGioi, Func<double, double> c)
        {
            if (b <= a) return 0;
            var diem = new List<double> { a, b };
            diem.AddRange(ranhGioi.Where(x => x > a && x < b));
            diem.Sort();
            double s = 0;
            for (int i = 1; i < diem.Count; i++) s += c((diem[i - 1] + diem[i]) / 2) * (diem[i] - diem[i - 1]);
            return s;
        }

        /// <summary>Gió ngang (θ = 0°). huong = +1: gió thổi theo +Y (tường trục đầu đón gió).</summary>
        private void GioNgang(KhungNoiBo k, string ma, int huong, bool duong, double ci, string cachZe)
        {
            var (x0, y0, x1, y1) = _l.HopNha;
            double wx = Giao(k.K.XTrai, k.K.XPhai, x0, x1);
            double w = _g.WDonVi;
            int idx = duong ? 1 : 0;
            // Tường
            foreach (var ck in k.Cot.Where(c => c.BienTrai || c.BienPhai))
            {
                bool donGio = ck.BienTrai == (huong > 0);
                double ce = donGio ? _g.CeD0 : _g.CeE0;
                double huongVao = ck.BienTrai ? +1 : -1;
                var pt = k.K.Tim(ck.Ma)!;
                if (donGio && cachZe == "TheoCaoDo") TuongTheoCaoDo(k, ma, ck, pt, ce, ci, wx, huongVao);
                else k.PhanBo(ma, ck.Ma, HuongTai.Ngang, 0, pt.Z1, huongVao * (ce - ci) * w * wx, $"Tường {(donGio ? "đón gió D" : "khuất gió E")}: ({So(ce, "0.00")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(wx)} m");
                if (_l.Mai.ChanMai is { } cm) ChanMai(k, ma, ck, pt, huong, w * wx, M_(cm.ZDinh) - pt.Z1);
                else DinhTuong(k, ma, ck, pt, (ce - ci) * w * wx * huongVao, $"Phần tường trên đỉnh cột ({(donGio ? "D" : "E")})");
            }
            // Mái
            var mat = k.Mai.OrderBy(m => huong > 0 ? m.Mat.Y0 : -m.Mat.Y1).ToList();
            double yMep = huong > 0 ? M_(_l.Mai.YMin) : M_(_l.Mai.YMax);
            double e = _g.E0;
            var lo = k.CuaTroi.Select(x => (M_(x.Ct.YTim - x.Ct.Rong / 2), M_(x.Ct.YTim + x.Ct.Rong / 2))).ToList();
            // Mặt đón gió: cao độ tăng theo chiều gió.
            bool DonGio(Core.QuyTac.MatMaiDinhVi m) => huong > 0 ? m.Zt1 > m.Zt0 : m.Zt0 > m.Zt1;
            int nhipThu = 0; bool truocDonGio = false;
            double xa = Math.Max(k.K.XTrai, M_(_l.Mai.XMin)), xb = Math.Min(k.K.XPhai, M_(_l.Mai.XMax));
            double rongX = xb - xa;
            double xm0 = M_(_l.Mai.XMin), xm1 = M_(_l.Mai.XMax);
            foreach (var (pm, m) in mat)
            {
                bool dg = DonGio(m);
                if (dg && !truocDonGio) nhipThu++;
                if (!dg && nhipThu == 0) nhipThu = 1;
                truocDonGio = dg;
                double ya = M_(m.Y0), yb = M_(m.Y1);
                // ranh giới theo y: cách mép đón gió e/10 (F/G); J: cách nóc e/10 trên mặt khuất gió
                double yNoc = huong > 0 ? ya : yb; // mép cao của mặt khuất gió (với huong>0 mặt khuất gió đi xuống theo +Y)
                var ranhY = new List<double> { yMep + huong * e / 10 };
                if (!dg) ranhY.Add(yNoc + huong * e / 10);
                foreach (var (s, t) in lo) { ranhY.Add(s); ranhY.Add(t); }
                var diem = new List<double> { ya, yb };
                diem.AddRange(ranhY.Where(y => y > ya + 1e-6 && y < yb - 1e-6));
                diem.Sort();
                for (int i = 1; i < diem.Count; i++)
                {
                    double s = diem[i - 1], t = diem[i], ym = (s + t) / 2;
                    if (lo.Any(x => ym > x.Item1 && ym < x.Item2)) continue;
                    double ceTb; string vung;
                    if (nhipThu > 1) { ceTb = _l.Ch.Gio.CeMaiNhipSau.GiaTri; vung = "nhịp sau"; }
                    else if (dg)
                    {
                        if (Math.Abs(ym - yMep) < e / 10)
                        {
                            // F gần hai đầu hồi (≤ e/4), G ở giữa: trung bình theo dải x
                            double tp = TichPhan(xa, xb, new[] { xm0 + e / 4, xm1 - e / 4 }, x => (x - xm0 < e / 4 || xm1 - x < e / 4) ? _g.Mai0["F"][idx] : _g.Mai0["G"][idx]);
                            ceTb = rongX > 0 ? tp / rongX : 0; vung = "F/G";
                        }
                        else { ceTb = _g.Mai0["H"][idx]; vung = "H"; }
                    }
                    else
                    {
                        bool j = Math.Abs(ym - yNoc) < e / 10;
                        ceTb = _g.Mai0[j ? "J" : "I"][idx]; vung = j ? "J" : "I";
                    }
                    k.PhanBo(ma, pm, HuongTai.PhapTuyen, s, t, (ceTb - ci) * w * rongX, $"Mái vùng {vung}: ({So(ceTb, "0.00")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(rongX)} m");
                }
            }
            // Cửa trời
            foreach (var (so, ct) in k.CuaTroi)
            {
                var cfg = _l.Ch.Gio.CuaTroi;
                string dg = huong > 0 ? $"CTD{so}-T" : $"CTD{so}-P", kg = huong > 0 ? $"CTD{so}-P" : $"CTD{so}-T";
                var ptD = k.K.Tim(dg)!; var ptK = k.K.Tim(kg)!;
                // mặt đón gió: áp lực vào trong cửa trời theo chiều gió; mặt khuất gió: hút ra ngoài theo chiều gió.
                k.PhanBo(ma, dg, HuongTai.Ngang, ptD.Z0, ptD.Z1, huong * (cfg.MatDonGio - ci) * w * rongX, $"Cửa trời mặt đón gió: ({So(cfg.MatDonGio, "0.0")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(rongX)} m");
                k.PhanBo(ma, kg, HuongTai.Ngang, ptK.Z0, ptK.Z1, -huong * (cfg.MatKhuatGio - ci) * w * rongX, $"Cửa trời mặt khuất gió: ({So(cfg.MatKhuatGio, "0.0")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(rongX)} m");
                foreach (var p in new[] { $"CTM{so}-T", $"CTM{so}-P" })
                {
                    var e2 = k.K.Tim(p)!;
                    k.PhanBo(ma, p, HuongTai.PhapTuyen, Math.Min(e2.Y0, e2.Y1), Math.Max(e2.Y0, e2.Y1), (cfg.Mai - ci) * w * rongX, $"Mái cửa trời: ({So(cfg.Mai, "0.0")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(rongX)} m");
                }
            }
        }

        private void TuongTheoCaoDo(KhungNoiBo k, string ma, CotKhung ck, PhanTuKhung pt, double ce, double ci, double wx, double huongVao)
        {
            var dh = _c.DiaHinh[_g.DiaHinh];
            var moc = new List<double> { 0, Math.Min(dh.ZMin, pt.Z1) };
            for (double z = Math.Ceiling(dh.ZMin / 2) * 2; z < pt.Z1; z += 2) if (z > dh.ZMin) moc.Add(z);
            moc.Add(pt.Z1);
            moc = moc.Distinct().OrderBy(z => z).ToList();
            for (int i = 1; i < moc.Count; i++)
            {
                double z0 = moc[i - 1], z1 = moc[i];
                double q0 = huongVao * (ce - ci) * _g.W3s10 * HeSoK(dh, z0) * _g.Gf * wx, q1 = huongVao * (ce - ci) * _g.W3s10 * HeSoK(dh, z1) * _g.Gf * wx;
                k.Them(ma, ck.Ma, KieuTai.PhanBo, HuongTai.Ngang, z0, z1, q0, q1, $"Tường đón gió theo cao độ: k({So(z0)}) = {So(HeSoK(dh, z0), "0.000")} → k({So(z1)}) = {So(HeSoK(dh, z1), "0.000")}");
            }
        }

        /// <summary>Tường chắn mái hứng gió cả hai mặt: hợp lực theo chiều gió, đặt ở đỉnh cột kèm mô men do đặt lệch lên giữa chiều cao tường.</summary>
        private static void ChanMai(KhungNoiBo k, string ma, CotKhung ck, PhanTuKhung pt, int huong, double wb, double h)
        {
            if (h <= 0.05) return;
            const double cx = Core.QuyTac.ThepTruChanMai.Cx;
            double f = huong * cx * wb * h;
            k.TapTrung(ma, ck.Ma, HuongTai.Ngang, pt.Z1, f, $"Tường chắn mái cao {So(h)} m: cx·w·b·h, cx = {So(cx)}");
            k.Them(ma, ck.Ma, KieuTai.MoMen, HuongTai.Dung, pt.Z1, pt.Z1, -f * h / 2, -f * h / 2, $"Tường chắn mái: M = −F × h/2, h = {So(h)} m");
        }

        /// <summary>Phần tường bao cao hơn đỉnh cột (sênô, tường chắn mái) quy về lực tập trung đỉnh cột.</summary>
        private void DinhTuong(KhungNoiBo k, string ma, CotKhung ck, PhanTuKhung pt, double q, string dg)
        {
            var mai = _l.Mai;
            double yNgoai = ck.BienTrai ? mai.YMin : mai.YMax;
            var seno = mai.Moc(Core.QuyTac.TenCaoDo.DinhSeno);
            double dinh = seno != null && mai.DiemMai == KieuDiemMai.Seno ? M_(seno.CaoDo) : M_(mai.Zs(ck.BienTrai ? _l.M.KienTruc.Nen.YMin : _l.M.KienTruc.Nen.YMax));
            double them = dinh - pt.Z1;
            _ = yNgoai;
            if (them > 0.05) k.TapTrung(ma, ck.Ma, HuongTai.Ngang, pt.Z1, q * them, $"{dg}: q × {So(them)} m");
        }

        /// <summary>Gió dọc nhà (θ = 90°). huong = +1: gió từ đầu hồi phía X nhỏ.</summary>
        private void GioDoc(KhungNoiBo k, string ma, int huong, double ci)
        {
            var (x0, y0, x1, y1) = _l.HopNha;
            double w = _g.WDonVi, e = _g.E90;
            double xDau = huong > 0 ? x0 : x1;
            double S(double x) => huong > 0 ? x - xDau : xDau - x;
            // Tường dọc: vùng A/B/C theo khoảng cách từ đầu hồi đón gió
            double xa = Math.Max(k.K.XTrai, x0), xb = Math.Min(k.K.XPhai, x1);
            var abc = _l.Ch.Gio.TuongABC;
            double tp = TichPhan(xa, xb, new[] { xDau + huong * e / 5, xDau + huong * e }, x => S(x) < e / 5 ? abc["A"] : S(x) < e ? abc["B"] : abc["C"]);
            foreach (var ck in k.Cot.Where(c => c.BienTrai || c.BienPhai))
            {
                var pt = k.K.Tim(ck.Ma)!;
                double huongVao = ck.BienTrai ? +1 : -1;
                double ceTb = xb > xa ? tp / (xb - xa) : 0;
                k.PhanBo(ma, ck.Ma, HuongTai.Ngang, 0, pt.Z1, huongVao * (tp - ci * (xb - xa)) * w, $"Tường dọc vùng A/B/C, ce trung bình dải = {So(ceTb, "0.00")}: ({So(ceTb, "0.00")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(xb - xa)} m");
                // Tường chắn mái dọc nhà song song với gió dọc: hai mặt cân nhau, không gây lực ngang khung.
                if (_l.Mai.ChanMai == null) DinhTuong(k, ma, ck, pt, huongVao * (ceTb - ci) * w * (xb - xa), "Phần tường trên đỉnh cột (A/B/C)");
            }
            // Mái: F (mép dọc ≤ e/4), G, H, I theo khoảng cách từ đầu hồi
            double ma0 = M_(_l.Mai.XMin), ma1 = M_(_l.Mai.XMax), mDau = huong > 0 ? ma0 : ma1;
            double Sm(double x) => huong > 0 ? x - mDau : mDau - x;
            double xa2 = Math.Max(k.K.XTrai, ma0), xb2 = Math.Min(k.K.XPhai, ma1), rong = xb2 - xa2;
            double yMin = M_(_l.Mai.YMin), yMax = M_(_l.Mai.YMax);
            var m90 = _g.Mai90;
            var lo = k.CuaTroi.Select(x => (M_(x.Ct.YTim - x.Ct.Rong / 2), M_(x.Ct.YTim + x.Ct.Rong / 2))).ToList();
            foreach (var (pm, m) in k.Mai)
            {
                double ya = M_(m.Y0), yb = M_(m.Y1);
                var diem = new List<double> { ya, yb, yMin + e / 4, yMax - e / 4 };
                foreach (var (s, t) in lo) { diem.Add(s); diem.Add(t); }
                diem = diem.Where(y => y >= ya - 1e-9 && y <= yb + 1e-9).Distinct().OrderBy(y => y).ToList();
                for (int i = 1; i < diem.Count; i++)
                {
                    double s = diem[i - 1], t = diem[i], ym = (s + t) / 2;
                    if (t - s < 1e-6 || lo.Any(x => ym > x.Item1 && ym < x.Item2)) continue;
                    bool mep = ym - yMin < e / 4 || yMax - ym < e / 4;
                    double tpm = TichPhan(xa2, xb2, new[] { mDau + (huong > 0 ? 1 : -1) * e / 10, mDau + (huong > 0 ? 1 : -1) * e / 2 },
                        x => Sm(x) < e / 10 ? (mep ? m90["F"][0] : m90["G"][0]) : Sm(x) < e / 2 ? m90["H"][0] : m90["I"][0]);
                    double ceTb = rong > 0 ? tpm / rong : 0;
                    k.PhanBo(ma, pm, HuongTai.PhapTuyen, s, t, (ceTb - ci) * w * rong, $"Mái θ = 90° ({(mep ? "F/H/I" : "G/H/I")}), ce trung bình dải = {So(ceTb, "0.00")}: ({So(ceTb, "0.00")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(rong)} m");
                }
            }
            foreach (var (so, ct) in k.CuaTroi)
            {
                double ceTb = rong > 0 ? TichPhan(xa2, xb2, new[] { mDau + (huong > 0 ? 1 : -1) * e / 10, mDau + (huong > 0 ? 1 : -1) * e / 2 }, x => Sm(x) < e / 10 ? m90["G"][0] : Sm(x) < e / 2 ? m90["H"][0] : m90["I"][0]) / rong : 0;
                foreach (var p in new[] { $"CTM{so}-T", $"CTM{so}-P" })
                {
                    var e2 = k.K.Tim(p)!;
                    k.PhanBo(ma, p, HuongTai.PhapTuyen, Math.Min(e2.Y0, e2.Y1), Math.Max(e2.Y0, e2.Y1), (ceTb - ci) * w * rong, $"Mái cửa trời θ = 90°: ({So(ceTb, "0.00")} − ({So(ci, "0.0")})) × {So(w, "0.000")} × {So(rong)} m");
                }
                // Hai mặt đứng cửa trời song song gió: hút như mái, ngược chiều nhau
                var tT = k.K.Tim($"CTD{so}-T")!; var tP = k.K.Tim($"CTD{so}-P")!;
                k.PhanBo(ma, tT.Ma, HuongTai.Ngang, tT.Z0, tT.Z1, (ceTb - ci) * w * rong, $"Mặt đứng cửa trời trái, hút ra ngoài: ({So(ceTb, "0.00")} − ({So(ci, "0.0")}))");
                k.PhanBo(ma, tP.Ma, HuongTai.Ngang, tP.Z0, tP.Z1, -(ceTb - ci) * w * rong, $"Mặt đứng cửa trời phải, hút ra ngoài: ({So(ceTb, "0.00")} − ({So(ci, "0.0")}))");
            }
        }
    }
}
