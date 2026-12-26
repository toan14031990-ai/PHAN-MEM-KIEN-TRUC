using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Sàn tầng của xưởng nhiều tầng khung BTCT: bản sàn làm việc một phương trên dầm phụ, dầm phụ dọc nhà liên tục gối lên dầm chính.
    /// Dầm chính là phần tử của khung ngang nên thiết kế bằng nội lực khung (nhóm DamChinhSan).</summary>
    public sealed partial class ThietKeBtct
    {
        /// <summary>Chiều cao dầm sàn lớn nhất khi tự chọn: L/12 (dầm chính), L/15 (dầm phụ), cộng một bước, để còn chiều cao thông thuỷ tầng.</summary>
        private const double TyLeHDamChinhMax = 12, TyLeHDamPhuMax = 15;
        /// <summary>Bề rộng dầm sàn nhỏ nhất: đủ gác thép hai phương tại nút và không mảnh khi nhịp 6–9 m.</summary>
        private const double BDamChinhMin = 300, BDamPhuMin = 220;

        private readonly List<DuongDam> _duongDamPhuXuong = new();

        private bool CoSanXuong => LaBtct && M.KetCau.NhieuTang && M.KetCau.OSanXuong.Count > 0;

        /// <summary>Giới hạn b, h của nhóm khi dò tiết diện.</summary>
        private (double BMin, double HMax) GioiHanDam(string nhom)
        {
            var kc = M.KetCau;
            double Tran(double l, double tyLe) => (Math.Ceiling(l / tyLe / _ch.Dam.BuocH - 1e-9) + 1) * _ch.Dam.BuocH;
            return nhom switch
            {
                "DamChinhSan" when kc.DamSanChinh.Count > 0 => (BDamChinhMin, Tran(kc.DamSanChinh.Max(d => d.ChieuDai), TyLeHDamChinhMax)),
                "DamPhuSan" when kc.DamSanPhu.Count > 0 => (BDamPhuMin, Tran(kc.DamSanPhu.Max(d => d.ChieuDai), TyLeHDamPhuMax)),
                _ => (0, _ch.Dam.HMax),
            };
        }

        /// <summary>Cột khung nhiều tầng: rộng không nhỏ hơn 300 và không nhỏ hơn dầm sàn chính gác vào, để đủ chỗ neo thép dầm tại nút.</summary>
        private double BCotMin(string nhom) => CoSanXuong && nhom != "CotVanPhong" ? Math.Max(300, M.KetCau.DamChinhSan.B) : 0;

        /// <summary>Tĩnh tải sàn xưởng không kể dầm phụ (kN/m²): tiêu chuẩn, tính toán, với bản dày hs.</summary>
        private (double Tc, double Tt) TinhTaiSanXuong(double hs)
        {
            double tc = 0, tt = 0;
            foreach (var l in TinhTinhTai.LopSanXuong(Lap))
            {
                if (l.Ten.StartsWith("Dầm phụ")) continue;
                double g = l.Ten.StartsWith("Bản sàn") ? hs / 1000 * Lap.Ch.TinhTai.TrongLuongRieng["Btct"].GiaTri : l.G;
                tc += g; tt += g * Lap.GammaNhom(l.Nhom);
            }
            return (tc, tt);
        }

        private (double Tc, double Gamma) HoatTaiSanXuong()
        {
            double p = M.KienTruc.NhieuTang?.HoatTaiSan ?? Core.QuyTac.QuyTacNhieuTang.HoatTaiSan;
            return (p, TinhHoatTai.GammaSanXuong(p));
        }

        // ───────────────────────────── bản sàn ─────────────────────────────

        /// <summary>Các ô bản điển hình: khoảng cách dầm phụ × bước khung; ô biên (một cạnh dài ngàm) và ô giữa (hai cạnh dài ngàm).</summary>
        private List<OBan> OBanXuong(double hs)
        {
            var kc = M.KetCau; var ds = new List<OBan>();
            int tang = kc.SanXuong[0].Tang;
            var ys = kc.DamSanPhu.Where(d => d.Tang == tang).Select(d => Math.Round(d.Y0)).Distinct().OrderBy(y => y).ToList();
            double lx = kc.DamSanPhu.Where(d => d.Tang == tang).Max(d => d.X1 - d.X0);
            var (gtc, gtt) = TinhTaiSanXuong(hs); var (p, gam) = HoatTaiSanXuong();
            var co = new HashSet<(double, bool, bool)>();
            for (int j = 0; j + 1 < ys.Count; j++)
            {
                double ly = ys[j + 1] - ys[j]; bool n0 = j > 0, n1 = j + 2 < ys.Count;
                if (!co.Add((ly, n0, n1))) continue;
                ds.Add(new OBan
                {
                    Tang = tang, Z = kc.SanXuong[0].Z, X0 = 0, X1 = lx, Y0 = ys[j], Y1 = ys[j + 1], Gtc = gtc, Gtt = gtt, Ptc = p, Ptt = p * gam,
                    CongNang = M.CongTrinh.LaNhaVanPhong ? "văn phòng" : "sàn sản xuất", Ngam = new[] { true, true, n0, n1 }, Ten = $"{(n0 && n1 ? "ô giữa" : "ô biên")} {Dd.S(ly / 1000)} m",
                });
            }
            return ds;
        }

        private double ThietKeSanXuong(bool ghi)
        {
            double hs = M.KetCau.SanXuongDay;
            if (!ghi)
            {
                for (double h = hs; h <= Math.Max(hs, _ch.San.HMax) + 1e-9; h += _ch.San.Buoc)
                    if (OBanXuong(h).All(o => TinhOBan(o, h).HeSo <= 1)) return h;
                Kq.CanhBao.Add(M.CongTrinh.ChuTheoNha("Sàn tầng xưởng: không tìm được chiều dày trong khoảng cấu hình thoả mọi điều kiện, giữ chiều dày hiện tại."));
                return hs;
            }
            var ds = OBanXuong(hs).Select(o => TinhOBan(o, hs)).ToList();
            var tm = new ThuyetMinhCk { Ma = "SanXuong", Ten = M.CongTrinh.ChuTheoNha("Sàn các tầng xưởng"), Nhom = "Sàn", TietDien = $"hb = {hs:0}" };
            tm.ViTri = string.Join(", ", M.KetCau.SanXuong.Select(s => "tầng " + s.Tang));
            Kq.CauKien.Add(tm);
            var o0 = ds[0].O;
            tm.TieuDe("Số liệu");
            tm.Viet($"Sàn BTCT toàn khối dày hb = {hs:0} mm, bê tông {Bt.Cap}, thép {Kq.ThSan.Mac} (Rs = {Dd.S(Kq.ThSan.Rs)} MPa), lớp bảo vệ {_ch.LopBaoVe.San:0} mm. Bản liên tục trên các dầm phụ dọc nhà; tỉ số hai cạnh ô lớn hơn 2 thì tính dải 1 m theo phương ngắn.");
            tm.CT($"gtc = {Dd.S(o0.Gtc, "0.##")} kN/m², gtt = {Dd.S(o0.Gtt, "0.##")} kN/m² (bản, hoàn thiện, tải khai báo thêm; dầm phụ tính riêng); ptc = {Dd.S(o0.Ptc, "0.##")}, ptt = {Dd.S(o0.Ptt, "0.##")} kN/m²");
            tm.TieuDe("1. Nội lực và cốt thép ô bản");
            var bang = new List<string[]> { new[] { "Ô", "l1 × l2 (m)", "Sơ đồ", "M nhịp (kNm/m)", "M gối (kNm/m)", "Thép dưới", "Thép gối", "f/fu" } };
            var moi = ds.Select(r =>
            {
                bool y = r.O.Ly <= r.O.Lx;
                var goi = (y ? new[] { (r.MyDuoi, r.TDuoi), (r.MyTren, r.TTren) } : new[] { (r.MxTrai, r.TTrai), (r.MxPhai, r.TPhai) }).OrderBy(t => t.Item1).First();
                return (R: r, M: y ? r.My : r.Mx, T: y ? r.TY : r.TX, MGoi: goi.Item1, TGoi: goi.Item2);
            }).ToList();
            foreach (var x in moi)
                bang.Add(new[] { x.R.O.Ten, $"{Dd.S(Math.Min(x.R.O.Lx, x.R.O.Ly) / 1000)} × {Dd.S(Math.Max(x.R.O.Lx, x.R.O.Ly) / 1000)}", x.R.O.SoDo, Dd.S(x.M, "0.##"), Dd.S(x.MGoi, "0.##"), $"Ø{x.T.Phi:0}a{x.T.S:0}", $"Ø{x.TGoi.Phi:0}a{x.TGoi.S:0}", Dd.S(x.R.F / x.R.Fgh, "0.00") });
            tm.Bang(bang);
            var g = moi.OrderByDescending(x => x.T.As).First(); var gg = moi.OrderByDescending(x => x.TGoi.As).First();
            tm.CT($"Lưới dưới theo {g.R.O.Ten}: As yêu cầu {Dd.S(g.T.AsYc, "0")} mm²/m → Ø{g.T.Phi:0}a{g.T.S:0} = {Dd.S(g.T.As, "0")} mm²/m; thép gối theo {gg.R.O.Ten}: {Dd.S(gg.TGoi.AsYc, "0")} mm²/m → Ø{gg.TGoi.Phi:0}a{gg.TGoi.S:0} = {Dd.S(gg.TGoi.As, "0")} mm²/m");
            tm.TieuDe("2. Kiểm tra");
            var gv = ds.OrderByDescending(r => r.F / r.Fgh).First();
            tm.Kiem("Chịu uốn – thép dưới", "As,yc ≤ As", g.T.AsYc, g.T.As, "mm²/m", "TCVN 5574:2018 8.1.2.2");
            tm.Kiem("Chịu uốn – thép gối", "As,yc ≤ As", gg.TGoi.AsYc, gg.TGoi.As, "mm²/m", "TCVN 5574:2018 8.1.2.2");
            tm.Kiem("Độ võng sàn", "f ≤ fu", gv.F, gv.Fgh, "mm", "TCVN 5574:2018 8.2.3");
            var gl = ds.OrderByDescending(r => Math.Min(r.O.Lx, r.O.Ly) / (r.MotPhuong ? _ch.San.LOverHMax1Phuong : _ch.San.LOverHMax2Phuong)).First();
            tm.Kiem("Chiều dày cấu tạo", "l1/hb ≤ [l/h]", Math.Min(gl.O.Lx, gl.O.Ly) / hs, gl.MotPhuong ? _ch.San.LOverHMax1Phuong : _ch.San.LOverHMax2Phuong, "", _ch.San.Nguon);
            tm.Kiem("Bố trí được thép mọi ô", "ξ ≤ ξR", ds.Max(r => r.HeSo >= 99 ? 2 : 0), 1, "", "TCVN 5574:2018 8.1.2.2");
            tm.Viet("Chưa tính tải tập trung (máy, xe nâng), dầm và thép gia cường quanh lỗ buồng thang: kỹ sư bổ sung theo bố trí thiết bị thực tế.");
            tm.CotThep = $"dưới Ø{g.T.Phi:0}a{g.T.S:0}, gối Ø{gg.TGoi.Phi:0}a{gg.TGoi.S:0}";
            tm.TieuDe("Kết luận");
            tm.Viet($"{tm.Ten} dày {hs:0} mm, {tm.CotThep}. Hệ số sử dụng lớn nhất {Dd.S(tm.HeSoMax, "0.00")} – {tm.KetLuan}.");
            tm.NoiLucChiPhoi = $"{g.R.O.Ten}: M nhịp {Dd.S(g.M, "0.##")}, M gối {Dd.S(gg.MGoi, "0.##")} kNm/m";
            Kq.ThepSanXuongDuoi = new ThepLuoiKhaiBao { Phi = g.T.Phi, Buoc = g.T.S };
            Kq.ThepSanXuongTren = new ThepLuoiKhaiBao { Phi = gg.TGoi.Phi, Buoc = gg.TGoi.S };
            Kq.Bang.Add(new DongTongHop("Sàn", tm.Ten, tm.ViTri, tm.TietDien, tm.CotThep, tm.HeSoMax, tm.NoiLucChiPhoi, tm.KetLuan));
            return hs;
        }

        // ───────────────────────────── dầm phụ ─────────────────────────────

        /// <summary>Dầm phụ dọc nhà: mỗi kiểu chuỗi nhịp liên tục (bị lỗ buồng thang cắt thì thành chuỗi ngắn) giải một dầm liên tục gối lên dầm chính,
        /// tải là dải sàn rộng nhất kề dầm, hoạt tải xếp lệch từng nhịp.</summary>
        private void DungDamPhuXuong(bool ghi)
        {
            _duongDamPhuXuong.Clear();
            var kc = M.KetCau;
            if (kc.DamSanPhu.Count == 0) return;
            CaseTT.Add("TT");
            int tang = kc.SanXuong[0].Tang;
            var phu = kc.DamSanPhu.Where(d => d.Tang == tang && Math.Abs(d.X1 - d.X0) > 1).ToList(); // dầm ngang mép lỗ thang tính riêng ở dưới
            // Tường xây đứng trên dầm dọc và lực dầm mép lỗ thang gác lên (nhà văn phòng); nhà xưởng không có.
            var mang = TuongTrenDam.CacMang(Lap);
            var mep = kc.DamSanPhu.Where(d => d.Tang == tang && Math.Abs(d.X1 - d.X0) <= 1).ToList();
            var ys = phu.Select(d => Math.Round(d.Y0)).Distinct().OrderBy(y => y).ToList();
            var chuoi = new Dictionary<string, (List<double> Nhip, double Rong, double Y, double X0, double QTuong)>();
            for (int j = 0; j < ys.Count; j++)
            {
                double rong = ((j > 0 ? ys[j] - ys[j - 1] : 0) + (j + 1 < ys.Count ? ys[j + 1] - ys[j] : 0)) / 2;
                double qTuong = QTuongDoc(mang, ys[j] / 1000);
                var nhip = new List<double>(); double cuoi = double.NaN, dauChuoi = 0;
                void Chot()
                {
                    if (nhip.Count == 0) return;
                    string k = string.Join("+", nhip.Select(x => Dd.S(x / 1000)));
                    if (qTuong > 0) k += "|" + Dd.S(ys[j]); // trục có tường xây: tính riêng từng trục
                    if (!chuoi.TryGetValue(k, out var c) || rong > c.Rong) chuoi[k] = (nhip.ToList(), rong, ys[j], dauChuoi, qTuong);
                    nhip.Clear();
                }
                foreach (var d in phu.Where(d => Math.Round(d.Y0) == ys[j]).OrderBy(d => d.X0))
                {
                    if (!double.IsNaN(cuoi) && Math.Abs(d.X0 - cuoi) > 1) Chot();
                    if (nhip.Count == 0) dauChuoi = d.X0;
                    nhip.Add(d.X1 - d.X0); cuoi = d.X1;
                }
                Chot();
            }
            double hs = kc.SanXuongDay;
            var (gtc, gtt) = TinhTaiSanXuong(hs); var (p, gamP) = HoatTaiSanXuong();
            var tdKc = kc.DamPhuSan;
            var td = DungSoDoTinh.TuKc(tdKc, "dầm sàn phụ (mô hình kết cấu)");
            double gDam = tdKc.B / 1000 * Math.Max(0, tdKc.H - hs) / 1000 * Lap.Ch.TinhTai.TrongLuongRieng["Btct"].GiaTri;
            int so = 0;
            foreach (var c in chuoi.Values)
            {
                double s = c.Rong / 1000, q = gtc * s + gDam + c.QTuong, qTt = gtt * s + gDam * Lap.GammaNhom("Btct") + c.QTuong * Lap.GammaNhom("Xay");
                string ma = $"DP{++so}";
                var sd = new SoDoTinh { Ten = $"Dầm phụ sàn {c.Nhip.Count} nhịp" };
                var xs = new List<double> { 0 };
                foreach (var n in c.Nhip) xs.Add(xs[xs.Count - 1] + n / 1000);
                for (int i = 0; i < xs.Count; i++) sd.ThemNut(xs[i], 0, i == 0 ? LoaiGoi.Khop : LoaiGoi.Truot);
                var pt = new PhanTuTinh { Ma = ma, Loai = "DamSanDoc", Y0 = 0, Z0 = 0, Y1 = xs[xs.Count - 1], Z1 = 0 };
                var lucMep = mep.Where(m => Math.Min(Math.Abs(m.Y0 - c.Y), Math.Abs(m.Y1 - c.Y)) < 1).Select(m => (X: (m.X0 - c.X0) / 1000, G: LucDamMep(m, mang, gtc, gDam), P: LucDamMepHoatTai(m, p))).ToList();
                for (int i = 0; i + 1 < xs.Count; i++)
                {
                    // Dầm mép lỗ thang gác vào giữa nhịp: thêm nút không gối tại chỗ đặt lực.
                    var moc = new List<(double X, int Nut)> { (xs[i], i) };
                    foreach (var f in lucMep.Where(f => f.X > xs[i] + 0.05 && f.X < xs[i + 1] - 0.05).OrderBy(f => f.X))
                    {
                        int n = sd.ThemNut(f.X, 0);
                        sd.LayTruongHop("TT").Nut.Add(new TaiNut(n, 0, -f.G, 0, "dầm mép lỗ thang"));
                        sd.LayTruongHop($"HT{i + 1}").Nut.Add(new TaiNut(n, 0, -f.P, 0, "dầm mép lỗ thang"));
                        moc.Add((f.X, n));
                    }
                    moc.Add((xs[i + 1], i + 1));
                    for (int m = 0; m + 1 < moc.Count; m++)
                    {
                        int t = sd.ThemThanh(moc[m].Nut, moc[m + 1].Nut, td, ma, "DamSanDoc");
                        sd.Thanh[t].XDau = moc[m].X; sd.Thanh[t].XCuoi = moc[m + 1].X;
                        pt.Thanh.Add(t);
                        sd.LayTruongHop("TT").Thanh.Add(new TaiThanh(t, 0, -q, 0, -q, "sàn + bản thân dầm" + (c.QTuong > 0 ? " + tường" : "")));
                        sd.LayTruongHop($"HT{i + 1}").Thanh.Add(new TaiThanh(t, 0, -p * s, 0, -p * s, "hoạt tải"));
                    }
                }
                ToHopXepNhip(sd, c.Nhip.Count, qTt / q, gamP);
                var kh = new SoDoKhung { Khung = new KhungNgang { Ten = "dọc nhà", X = 0 }, SoDo = sd };
                kh.PhanTu.Add(pt);
                var d0 = TaoDuongDam("dọc nhà", kh, new PhanTichNoiLuc(kh, 0.25), new List<PhanTuTinh> { pt });
                d0.Goi = xs;
                _duongDamPhuXuong.Add(d0);
                if (ghi) Kq.GiaThiet.Add($"Dầm sàn phụ {ma}: dầm liên tục {c.Nhip.Count} nhịp ({string.Join(" + ", c.Nhip.GroupBy(n => n).Select(g => $"{g.Count()} × {Dd.S(g.Key / 1000)} m"))}) gối lên dầm chính, dải tải {Dd.S(s)} m: tĩnh tải {Dd.S(q, "0.##")}, hoạt tải {Dd.S(p * s, "0.##")} kN/m (tiêu chuẩn), hoạt tải xếp lệch từng nhịp; bỏ qua độ võng của dầm chính.{(c.QTuong > 0 ? $" Có tường xây {Dd.S(c.QTuong, "0.##")} kN/m trên dầm." : "")}{(lucMep.Count > 0 ? $" Dầm mép lỗ thang gác lên: {string.Join(", ", lucMep.Select(f => $"{Dd.S(f.G + f.P, "0")} kN"))}." : "")}");
            }
            if (mep.Count > 0) DungDamMepLoThang(mep, mang, td, gtc, gtt, gDam, p, gamP, ghi);
        }

        /// <summary>Tường xây đứng dọc theo dầm trục y (kN/m tiêu chuẩn), lấy tầng nặng nhất. Mọi vách trên trục đó coi như chạy hết dầm.</summary>
        private static double QTuongDoc(List<TuongTrenDam.Mang> mang, double y) =>
            mang.Where(m => m.DocX && Math.Abs(m.Y0 - y) <= TuongTrenDam.LechTruc).Select(m => m.Q).DefaultIfEmpty(0).Max();

        /// <summary>Khoảng cách từ dầm mép lỗ tới khung kề phía ngoài lỗ (m): sàn dải này gác một nửa lên dầm mép.</summary>
        private double DaiMep(Core.KetCau.DamKc m) => M.KetCau.DamSanPhu.Where(d => d.Tang == m.Tang && d.X1 - d.X0 > 1 && d.Y0 > Math.Min(m.Y0, m.Y1) + 1 && d.Y0 < Math.Max(m.Y0, m.Y1) - 1
            && (Math.Abs(d.X0 - m.X0) < 1 || Math.Abs(d.X1 - m.X0) < 1)).Select(d => d.ChieuDai / 1000).DefaultIfEmpty(0).Max();

        private static double QTuongMep(Core.KetCau.DamKc m, List<TuongTrenDam.Mang> mang) =>
            mang.Where(w => !w.DocX && Math.Abs(w.X0 * 1000 - m.X0) < 300).Select(w => w.Q).DefaultIfEmpty(0).Max();

        private double LucDamMep(Core.KetCau.DamKc m, List<TuongTrenDam.Mang> mang, double gtc, double gDam) =>
            (gtc * DaiMep(m) / 2 + gDam + QTuongMep(m, mang)) * m.ChieuDai / 2000;

        private double LucDamMepHoatTai(Core.KetCau.DamKc m, double p) => p * DaiMep(m) / 2 * m.ChieuDai / 2000;

        /// <summary>Dầm ngang đỡ mép lỗ thang và vách buồng thang: dầm đơn giản gác lên hai dầm trục dọc.</summary>
        private void DungDamMepLoThang(List<Core.KetCau.DamKc> mep, List<TuongTrenDam.Mang> mang, TietDienTinh td, double gtc, double gtt, double gDam, double p, double gamP, bool ghi)
        {
            int so = 0;
            foreach (var g in mep.GroupBy(m => (Dai: Math.Round(m.ChieuDai), Mep: Math.Round(DaiMep(m), 2), Tuong: Math.Round(QTuongMep(m, mang), 2))))
            {
                double l = g.Key.Dai / 1000, s = g.Key.Mep / 2, q = gtc * s + gDam + g.Key.Tuong, qTt = gtt * s + gDam * Lap.GammaNhom("Btct") + g.Key.Tuong * Lap.GammaNhom("Xay");
                string ma = $"DMT{++so}";
                var sd = new SoDoTinh { Ten = "Dầm mép lỗ thang" };
                sd.ThemNut(0, 0, LoaiGoi.Khop); sd.ThemNut(l, 0, LoaiGoi.Truot);
                sd.ThemThanh(0, 1, td, ma, "DamSanDoc");
                sd.LayTruongHop("TT").Thanh.Add(new TaiThanh(0, 0, -q, 0, -q, "sàn, vách thang, bản thân dầm"));
                sd.LayTruongHop("HT1").Thanh.Add(new TaiThanh(0, 0, -p * s, 0, -p * s, "hoạt tải"));
                ToHopXepNhip(sd, 1, qTt / q, gamP);
                var pt = new PhanTuTinh { Ma = ma, Loai = "DamSanDoc", Y0 = 0, Z0 = 0, Y1 = l, Z1 = 0 };
                pt.Thanh.Add(0);
                var kh = new SoDoKhung { Khung = new KhungNgang { Ten = "mép lỗ thang", X = 0 }, SoDo = sd };
                kh.PhanTu.Add(pt);
                var d0 = TaoDuongDam("mép lỗ thang", kh, new PhanTichNoiLuc(kh, 0.25), new List<PhanTuTinh> { pt });
                d0.Goi = new List<double> { 0, l };
                _duongDamPhuXuong.Add(d0);
                if (ghi) Kq.GiaThiet.Add($"Dầm mép lỗ thang {ma}: dầm đơn giản nhịp {Dd.S(l)} m gác lên hai dầm trục dọc, đỡ dải sàn {Dd.S(s, "0.##")} m và vách buồng thang {Dd.S(g.Key.Tuong, "0.##")} kN/m: tĩnh tải {Dd.S(q, "0.##")}, hoạt tải {Dd.S(p * s, "0.##")} kN/m (tiêu chuẩn).");
            }
        }

        /// <summary>Tổ hợp tĩnh tải + hoạt tải xếp lệch nhịp cho dầm liên tục: mọi cách xếp khi ≤ 4 nhịp, nhiều hơn thì cả dầm, nhịp chẵn, nhịp lẻ và từng cặp nhịp kề.</summary>
        private static void ToHopXepNhip(SoDoTinh sd, int nNhip, double gamG, double gamP)
        {
            var tap = new List<List<int>> { new() };
            if (nNhip <= 4) for (int m = 1; m < 1 << nNhip; m++) tap.Add(Enumerable.Range(0, nNhip).Where(b => (m >> b & 1) == 1).ToList());
            else
            {
                tap.Add(Enumerable.Range(0, nNhip).ToList());
                tap.Add(Enumerable.Range(0, nNhip).Where(b => b % 2 == 0).ToList());
                tap.Add(Enumerable.Range(0, nNhip).Where(b => b % 2 == 1).ToList());
                // Mô men gối lớn nhất: hai nhịp kề gối có tải, các nhịp còn lại xen kẽ ra hai phía.
                for (int b = 0; b + 1 < nNhip; b++) tap.Add(Enumerable.Range(0, nNhip).Where(i => i <= b ? (b - i) % 2 == 0 : (i - b - 1) % 2 == 0).ToList());
            }
            int k = 0;
            foreach (var tc in tap)
            {
                var tt = new Dictionary<string, double> { ["TT"] = gamG }; var c = new Dictionary<string, double> { ["TT"] = 1 };
                foreach (var b in tc) { tt[$"HT{b + 1}"] = gamP; c[$"HT{b + 1}"] = 1; }
                k++;
                sd.ToHop.Add(new ToHopTinh { Ma = $"THP{k}", MoTa = tc.Count == 0 ? "TT" : "TT + HT nhịp " + string.Join(",", tc.Select(b => b + 1)), TinhToan = true, HeSo = tt });
                sd.ToHop.Add(new ToHopTinh { Ma = $"TCP{k}", MoTa = "tiêu chuẩn", TinhToan = false, HeSo = c });
            }
        }
    }
}
