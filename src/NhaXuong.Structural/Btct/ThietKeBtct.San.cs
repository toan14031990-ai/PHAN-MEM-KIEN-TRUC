using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Một ô bản sàn: kích thước (mm), cạnh liên tục (ngàm), tải (kN/m²).</summary>
    internal sealed class OBan
    {
        public int Tang; public double Z;
        public double X0, X1, Y0, Y1;
        public double Lx => X1 - X0; public double Ly => Y1 - Y0;
        public bool[] Ngam = new bool[4];
        public double Gtc, Gtt, Ptc, Ptt; public string CongNang = "";
        public bool CoThang;
        public string Ten = "";
        public string SoDo => (Math.Max(Lx, Ly) / Math.Min(Lx, Ly) > 2 ? "bản dầm" : "bản kê 4 cạnh") + $" ({Ngam.Count(x => x)} cạnh ngàm)";
    }

    internal sealed class KetQuaOBan
    {
        public OBan O = null!;
        public double Hs, Mx, My, MxTrai, MxPhai, MyDuoi, MyTren, F, Fgh, AlphaW;
        public (double Phi, double S, double As, double AsYc) TX, TY, TTrai, TPhai, TDuoi, TTren;
        public double HeSo; public string LyDo = "";
        public bool MotPhuong;
    }

    public sealed partial class ThietKeBtct
    {
        private List<OBan> DanhSachOBan(double hs)
        {
            var kc = M.KetCau; var ds = new List<OBan>();
            var lopSan = Lap.Ch.TinhTai.San;
            double gBan = hs / 1000 * Lap.Ch.TinhTai.TrongLuongRieng["Btct"].GiaTri;
            double gtc = gBan + lopSan.LopHoanThien.Sum(x => x.GiaTri) + lopSan.TuongNganQuyDoi.GiaTri;
            double gtt = gBan * Lap.GammaNhom("Btct") + lopSan.LopHoanThien.Sum(x => x.GiaTri * Lap.GammaNhom(x.Nhom)) + lopSan.TuongNganQuyDoi.GiaTri * Lap.GammaNhom(lopSan.TuongNganQuyDoi.Nhom);
            var ht = new TinhHoatTai(Lap);
            foreach (var (tang, z) in kc.SanVanPhong)
            {
                var dam = kc.DamVanPhong.Where(d => d.Tang == tang).ToList();
                var gx = dam.Where(d => Math.Abs(d.X0 - d.X1) < 1).Select(d => Math.Round(d.X0)).Distinct().OrderBy(x => x).ToList();
                var gy = dam.Where(d => Math.Abs(d.Y0 - d.Y1) < 1).Select(d => Math.Round(d.Y0)).Distinct().OrderBy(x => x).ToList();
                int nx = gx.Count - 1, ny = gy.Count - 1;
                for (int i = 0; i < nx; i++)
                    for (int j = 0; j < ny; j++)
                    {
                        var o = new OBan { Tang = tang, Z = z, X0 = gx[i], X1 = gx[i + 1], Y0 = gy[j], Y1 = gy[j + 1], Gtc = gtc, Gtt = gtt, Ten = $"S{tang}-{i + 1}.{j + 1}" };
                        o.Ngam = new[] { i > 0, i < nx - 1, j > 0, j < ny - 1 };
                        var phong = M.KienTruc.Phong.Where(p => p.Tang == tang && LapTaiTrong.Giao(p.X0, p.X1, o.X0, o.X1) > 1 && LapTaiTrong.Giao(p.Y0, p.Y1, o.Y0, o.Y1) > 1).ToList();
                        var cn = phong.Count == 0 ? new List<CauHinh.HoatTaiCongNang> { Lap.Ch.HoatTai.Tim(Lap.Ch.HoatTai.MacDinh) } : phong.Select(p => ht.CongNangPhong(p)).ToList();
                        var th = M.KienTruc.Thang;
                        if (th != null && tang >= th.TangTu && tang <= th.TangDen && LapTaiTrong.Giao(th.X0, th.X1, o.X0, o.X1) > 1 && LapTaiTrong.Giao(th.Y0, th.Y1, o.Y0, o.Y1) > 1)
                        { o.CoThang = true; cn.Add(Lap.Ch.HoatTai.Tim(Lap.Ch.HoatTai.CauThang)); }
                        var max = cn.OrderByDescending(c => c.GiaTri * c.GammaF).First();
                        o.Ptc = max.GiaTri; o.Ptt = max.GiaTri * max.GammaF; o.CongNang = $"{max.Ten} ({max.Ma})";
                        ds.Add(o);
                    }
            }
            return ds;
        }

        private (double Phi, double S, double As, double AsYc)? ChonThepSan(double m, double h0, double hs, out bool vuotXi)
        {
            var u = TinhTietDien.Uon(m, 1000, h0, 0, Bt, Kq.ThSan);
            vuotXi = u.CanThepNen;
            double asYc = Math.Max(u.AsYc, _ch.Dam.MuMin * 1000 * h0);
            double sMax = hs <= 150 ? 200 : Math.Min(1.5 * hs, 400);
            (double, double, double, double)? tot = null;
            foreach (var p in _ch.DuongKinh.San)
                foreach (var s in _ch.DuongKinh.BuocSan.Where(x => x <= sMax + 1e-9))
                {
                    double a = TinhTietDien.DienTich(p) * 1000 / s;
                    if (a < asYc) continue;
                    if (tot == null || a < tot.Value.Item3 - 1e-6) tot = (p, s, a, asYc);
                }
            return tot;
        }

        private KetQuaOBan TinhOBan(OBan o, double hs)
        {
            var r = new KetQuaOBan { O = o, Hs = hs };
            double l1 = Math.Min(o.Lx, o.Ly), q = o.Gtt + o.Ptt; // kN/m²
            bool xNgan = o.Lx <= o.Ly;
            r.MotPhuong = Math.Max(o.Lx, o.Ly) / l1 > 2;
            HeSoOBan h;
            if (!r.MotPhuong) h = TamKirchhoff.Giai(o.Lx / 1000, o.Ly / 1000, o.Ngam, _ch.San.HeSoPoisson, _ch.San.ChiaLuoi);
            else
            {
                // bản dầm: dải 1 m theo phương ngắn, gối là hai cạnh dài
                bool n0 = xNgan ? o.Ngam[0] : o.Ngam[2], n1 = xNgan ? o.Ngam[1] : o.Ngam[3];
                double aD = n0 && n1 ? 1.0 / 24 : n0 || n1 ? 9.0 / 128 : 1.0 / 8;
                double aA = n0 && n1 ? -1.0 / 12 : -1.0 / 8;
                double aW = n0 && n1 ? 1.0 / 384 : n0 || n1 ? 1.0 / 185 : 5.0 / 384;
                h = xNgan ? new HeSoOBan(o.Lx / 1000, o.Ly / 1000, aD, 0, n0 ? aA : 0, n1 ? aA : 0, 0, 0, aW)
                          : new HeSoOBan(o.Lx / 1000, o.Ly / 1000, 0, aD, 0, 0, n0 ? aA : 0, n1 ? aA : 0, aW);
            }
            double l1m = l1 / 1000, qL = q * l1m * l1m; // kNm/m
            r.Mx = h.AlphaX * qL; r.My = h.AlphaY * qL; r.MxTrai = h.AlphaXTrai * qL; r.MxPhai = h.AlphaXPhai * qL; r.MyDuoi = h.AlphaYDuoi * qL; r.MyTren = h.AlphaYTren * qL;
            r.AlphaW = h.AlphaW;
            double c = _ch.LopBaoVe.San, d = 8;
            double h0Ngan = hs - c - d / 2, h0Dai = h0Ngan - d;
            double h0x = xNgan ? h0Ngan : h0Dai, h0y = xNgan ? h0Dai : h0Ngan;
            bool vx;
            var tx = ChonThepSan(r.Mx * 1e6, h0x, hs, out vx); var ty = ChonThepSan(r.My * 1e6, h0y, hs, out bool vy);
            var tt = ChonThepSan(Math.Abs(r.MxTrai) * 1e6, h0Ngan, hs, out bool v1); var tp = ChonThepSan(Math.Abs(r.MxPhai) * 1e6, h0Ngan, hs, out bool v2);
            var td = ChonThepSan(Math.Abs(r.MyDuoi) * 1e6, h0Ngan, hs, out bool v3); var ttr = ChonThepSan(Math.Abs(r.MyTren) * 1e6, h0Ngan, hs, out bool v4);
            if (tx == null || ty == null || tt == null || tp == null || td == null || ttr == null || vx || vy || v1 || v2 || v3 || v4) { r.HeSo = 99; r.LyDo = "không bố trí được thép / cần cốt nén"; return r; }
            r.TX = tx.Value; r.TY = ty.Value; r.TTrai = tt.Value; r.TPhai = tp.Value; r.TDuoi = td.Value; r.TTren = ttr.Value;
            // độ võng: f = αw·l1⁴·(gL/BL + (q − gL)/BS), B trên 1 mm bề rộng, mô men giữa ô phương ngắn
            double mNgan = (xNgan ? r.Mx : r.My) / (q) ; // kNm/m trên 1 kN/m²
            var thNgan = xNgan ? r.TX : r.TY;
            double qTc = o.Gtc + o.Ptc;
            double mL = mNgan * o.Gtc * 1e6, mT = mNgan * qTc * 1e6; // N·mm / m
            double bL = TinhTietDien.DoCung(mL, 1000, hs, h0Ngan, thNgan.As, 0, 0, true, Bt, Kq.ThSan, _ch) / 1000;
            double bS = TinhTietDien.DoCung(mT, 1000, hs, h0Ngan, thNgan.As, 0, 0, false, Bt, Kq.ThSan, _ch) / 1000;
            double l4 = Math.Pow(l1, 4);
            r.F = h.AlphaW * l4 * (o.Gtc * 1e-3 / bL + o.Ptc * 1e-3 / bS);
            r.Fgh = l1 / _ch.TyLeDoVong(l1m);
            double lh = l1 / hs, lhMax = r.MotPhuong ? _ch.San.LOverHMax1Phuong : _ch.San.LOverHMax2Phuong;
            r.HeSo = Math.Max(r.F / r.Fgh, lh / lhMax);
            r.LyDo = r.F / r.Fgh >= lh / lhMax ? "độ võng" : "l1/hb cấu tạo";
            return r;
        }

        /// <summary>Thiết kế sàn văn phòng (chọn chiều dày chung, thép từng ô) và dựng các dầm dọc nhà của văn phòng (giải dầm liên tục).</summary>
        private double ThietKeSan(bool ghi)
        {
            var kc = M.KetCau;
            double hs;
            if (!ghi)
            {
                hs = 0;
                for (double h = _ch.San.HMin; h <= _ch.San.HMax + 1e-9; h += _ch.San.Buoc)
                    if (DanhSachOBan(h).All(o => TinhOBan(o, h).HeSo <= 1)) { hs = h; break; }
                if (hs == 0) { hs = kc.SanDay > 0 ? kc.SanDay : _ch.San.HMax; Kq.CanhBao.Add("Sàn: không tìm được chiều dày trong khoảng cấu hình thoả mọi điều kiện."); }
            }
            else hs = kc.SanDay;
            DungDamDoc(ghi);
            if (!ghi) return hs;
            var ds = DanhSachOBan(hs).Select(o => TinhOBan(o, hs)).ToList();
            var tm = new ThuyetMinhCk { Ma = "San", Ten = "Sàn khối văn phòng", Nhom = "Sàn", TietDien = $"hb = {hs:0}" };
            tm.ViTri = string.Join(", ", ds.Select(x => "tầng " + x.O.Tang).Distinct()) + $" – {ds.Count} ô";
            Kq.CauKien.Add(tm);
            var o0 = ds[0].O;
            tm.TieuDe("Số liệu");
            tm.Viet($"Sàn BTCT toàn khối dày hb = {hs:0} mm, bê tông {Bt.Cap}, thép {Kq.ThSan.Mac} (Rs = {Dd.S(Kq.ThSan.Rs)} MPa), lớp bảo vệ {_ch.LopBaoVe.San:0} mm. Ô bản chia theo lưới dầm văn phòng (mô hình kết cấu); cạnh có ô kề là ngàm, cạnh biên là tựa khớp lên dầm.");
            tm.CT($"Tĩnh tải: bản {Dd.S(hs / 1000 * 25, "0.##")} + hoàn thiện {Dd.S(Lap.Ch.TinhTai.San.LopHoanThien.Sum(x => x.GiaTri), "0.##")} + tường ngăn quy đổi {Dd.S(Lap.Ch.TinhTai.San.TuongNganQuyDoi.GiaTri, "0.##")} = gtc {Dd.S(o0.Gtc, "0.##")} kN/m², gtt = {Dd.S(o0.Gtt, "0.##")} kN/m² (γf theo nhóm vật liệu, mốc 4)");
            tm.Viet("Hoạt tải từng ô lấy theo công năng phòng nằm trong ô (giá trị lớn nhất nếu ô có nhiều phòng), như module tải trọng (TCVN 2737:2023 Bảng 4).");
            tm.TieuDe("1. Nội lực ô bản");
            tm.Viet($"Bản kê bốn cạnh (l2/l1 ≤ 2): mô men lấy theo lời giải tấm Kirchhoff (ν = {Dd.S(_ch.San.HeSoPoisson)}) bằng sai phân hữu hạn lưới {_ch.San.ChiaLuoi} ô trên cạnh ngắn, với điều kiện biên ngàm/khớp từng cạnh: M = α·q·l1². Kiểm chứng với bảng Timoshenko (tấm vuông tựa khớp α = 0,0479; ngàm bốn cạnh α = 0,0231, mép ngàm −0,0513; ν = 0,3): sai lệch < 1 %. Bản dầm (l2/l1 > 2): dải 1 m theo phương ngắn (ql²/8, 9ql²/128 & −ql²/8, ql²/24 & −ql²/12).");
            var bang = new List<string[]> { new[] { "Ô", "lx × ly (m)", "Sơ đồ", "q (kN/m²)", "Mx", "My", "Mx gối (trái/phải)", "My gối (dưới/trên)", "Thép dưới X", "Thép dưới Y", "Thép trên", "f/fu" } };
            foreach (var r in ds)
            {
                string tren = string.Join(", ", new[] { (r.MxTrai, r.TTrai), (r.MxPhai, r.TPhai), (r.MyDuoi, r.TDuoi), (r.MyTren, r.TTren) }.Where(x => x.Item1 < 0).Select(x => $"Ø{x.Item2.Phi:0}a{x.Item2.S:0}").Distinct());
                bang.Add(new[] { r.O.Ten + (r.O.CoThang ? "*" : ""), $"{Dd.S(r.O.Lx / 1000)} × {Dd.S(r.O.Ly / 1000)}", r.O.SoDo, Dd.S(r.O.Gtt + r.O.Ptt, "0.##"), Dd.S(r.Mx, "0.##"), Dd.S(r.My, "0.##"),
                    $"{Dd.S(r.MxTrai, "0.##")} / {Dd.S(r.MxPhai, "0.##")}", $"{Dd.S(r.MyDuoi, "0.##")} / {Dd.S(r.MyTren, "0.##")}", $"Ø{r.TX.Phi:0}a{r.TX.S:0}", $"Ø{r.TY.Phi:0}a{r.TY.S:0}", tren == "" ? "cấu tạo" : tren, Dd.S(r.F / r.Fgh, "0.00") });
            }
            tm.Bang(bang);
            tm.Viet("Mô men kNm/m. (*) ô có lỗ cầu thang: kỹ sư bố trí dầm/thép gia cường quanh lỗ (chưa tự động).");
            var g = ds.OrderByDescending(r => Math.Max(r.Mx, r.My)).First();
            double hx = g.O.Lx <= g.O.Ly ? hs - _ch.LopBaoVe.San - 4 : hs - _ch.LopBaoVe.San - 12;
            tm.TieuDe($"2. Tính thép ô bất lợi {g.O.Ten} ({Dd.S(g.O.Lx / 1000)} × {Dd.S(g.O.Ly / 1000)} m, {g.O.SoDo}, {g.O.CongNang})");
            var u = TinhTietDien.Uon(g.Mx * 1e6, 1000, hx, 0, Bt, Kq.ThSan);
            tm.CT($"q = gtt + ptt = {Dd.S(g.O.Gtt, "0.##")} + {Dd.S(g.O.Ptt, "0.##")} = {Dd.S(g.O.Gtt + g.O.Ptt, "0.##")} kN/m²; Mx = {Dd.S(g.Mx, "0.###")} kNm/m");
            tm.CT($"b = 1000 mm, h0 = {Dd.S(hx, "0")} mm: αm = {Dd.S(u.AlphaM, "0.####")}, ξ = {Dd.S(u.Xi, "0.####")} ≤ ξR = {Dd.S(Kq.ThSan.XiR, "0.###")}; As = {Dd.S(u.AsYc, "0")} mm²/m (μmin 0,1 % → {Dd.S(0.001 * 1000 * hx, "0")}) → Ø{g.TX.Phi:0}a{g.TX.S:0} = {Dd.S(g.TX.As, "0")} mm²/m");
            tm.TieuDe("3. Kiểm tra độ võng và chiều dày");
            var gv = ds.OrderByDescending(r => r.F / r.Fgh).First();
            tm.CT($"Ô {gv.O.Ten}: f = αw·l1⁴·(gtc/BL + ptc/BS) với αw = {Dd.S(gv.AlphaW, "0.000000")} (tấm, D thay bằng độ cứng tiết diện 1 m có xét nứt, từ biến): f = {Dd.S(gv.F, "0.##")} mm ≤ fu = {Dd.S(gv.Fgh, "0.#")} mm");
            tm.Kiem("Độ võng sàn", "f ≤ fu", gv.F, gv.Fgh, "mm", "TCVN 5574:2018 8.2.3");
            var gl = ds.OrderByDescending(r => Math.Min(r.O.Lx, r.O.Ly) / hs / (r.MotPhuong ? _ch.San.LOverHMax1Phuong : _ch.San.LOverHMax2Phuong)).First();
            double lhMax = gl.MotPhuong ? _ch.San.LOverHMax1Phuong : _ch.San.LOverHMax2Phuong;
            tm.Kiem("Chiều dày cấu tạo", "l1/hb ≤ [l/h]", Math.Min(gl.O.Lx, gl.O.Ly) / hs, lhMax, "", _ch.San.Nguon);
            tm.Kiem("Chiều dày tối thiểu", "hb ≥ hmin", hs, _ch.San.HMin, "mm", _ch.San.Nguon, true);
            tm.Kiem("Bố trí được thép mọi ô", "ξ ≤ ξR", ds.Max(r => r.HeSo >= 99 ? 2 : 0), 1, "", "TCVN 5574:2018 8.1.2.2");
            tm.TieuDe("Kết luận");
            tm.Viet($"Sàn văn phòng dày {hs:0} mm; thép dưới lớn nhất Ø{ds.Max(r => r.TX.Phi):0}…, chi tiết từng ô theo bảng. Hệ số sử dụng lớn nhất {Dd.S(tm.HeSoMax, "0.00")} – {tm.KetLuan}.");
            tm.CotThep = $"dưới Ø{g.TX.Phi:0}a{g.TX.S:0} / Ø{g.TY.Phi:0}a{g.TY.S:0} (ô {g.O.Ten})";
            {
                // Lưới dưới: thép dày nhất (As/m lớn nhất) trong mọi ô, hai phương; thép gối: lớn nhất trong mọi cạnh ngàm.
                var duoi = ds.SelectMany(r => new[] { r.TX, r.TY }).OrderByDescending(t => t.Phi * t.Phi / t.S).First();
                var goi = ds.SelectMany(r => new[] { (r.MxTrai, r.TTrai), (r.MxPhai, r.TPhai), (r.MyDuoi, r.TDuoi), (r.MyTren, r.TTren) }).Where(x => x.Item1 < 0).Select(x => x.Item2).OrderByDescending(t => t.Phi * t.Phi / t.S).ToList();
                Kq.ThepSanDuoi = new NhaXuong.Core.MoHinh.ThepLuoiKhaiBao { Phi = duoi.Phi, Buoc = duoi.S };
                Kq.ThepSanTren = goi.Count == 0 ? null : new NhaXuong.Core.MoHinh.ThepLuoiKhaiBao { Phi = goi[0].Phi, Buoc = goi[0].S };
            }
            tm.NoiLucChiPhoi = $"ô {g.O.Ten}: Mx = {Dd.S(g.Mx, "0.##")}, My = {Dd.S(g.My, "0.##")} kNm/m";
            Kq.Bang.Add(new DongTongHop("Sàn", "Sàn văn phòng", tm.ViTri, tm.TietDien, tm.CotThep, tm.HeSoMax, tm.NoiLucChiPhoi, tm.KetLuan));
            return hs;
        }

        /// <summary>Dầm văn phòng phương dọc nhà (không nằm trong khung ngang): dầm liên tục gối lên cột, tải từ ô bản (hình thang / tam giác) + bản thân,
        /// hoạt tải xếp lệch từng nhịp; giải bằng chính bộ giải khung, đưa vào nhóm "dầm văn phòng".</summary>
        private void DungDamDoc(bool ghi)
        {
            DuongDamPhu.Clear();
            CaseTT.Add("TT");
            var kc = M.KetCau;
            if (kc.SanVanPhong.Count == 0) return;
            double hs = kc.SanDay > 0 ? kc.SanDay : 120;
            var oBan = DanhSachOBan(hs);
            var tdKc = kc.DamVanPhong.FirstOrDefault()?.TietDien;
            if (tdKc == null) return;
            var td = DungSoDoTinh.TuKc(tdKc, "dầm văn phòng (mô hình kết cấu)");
            double gDam = tdKc.B / 1000 * Math.Max(0, tdKc.H - hs) / 1000 * 25, gDamTt = gDam * Lap.GammaNhom("Btct");
            foreach (var (tang, z) in kc.SanVanPhong)
            {
                var dsY = kc.DamVanPhong.Where(d => d.Tang == tang && Math.Abs(d.Y0 - d.Y1) < 1).GroupBy(d => Math.Round(d.Y0));
                foreach (var g in dsY)
                {
                    double y = g.Key;
                    var goi = g.SelectMany(d => new[] { Math.Round(d.X0), Math.Round(d.X1) }).Distinct().OrderBy(x => x).ToList();
                    if (goi.Count < 2) continue;
                    // ô hai bên
                    var ben = oBan.Where(o => o.Tang == tang && (Math.Abs(o.Y0 - y) < 1 || Math.Abs(o.Y1 - y) < 1)).ToList();
                    var diem = new SortedSet<double>(goi);
                    foreach (var o in ben) { double a = Math.Min(o.Lx, o.Ly) / 2; diem.Add(Math.Round(o.X0 + Math.Min(a, o.Lx / 2))); diem.Add(Math.Round(o.X1 - Math.Min(a, o.Lx / 2))); }
                    var sd = new SoDoTinh { Ten = $"Dầm dọc tầng {tang} y = {Dd.S(y / 1000)} m" };
                    var xs = diem.ToList();
                    foreach (var x in xs) sd.ThemNut(x / 1000, z / 1000, goi.Contains(x) ? (x == goi[0] ? LoaiGoi.Khop : LoaiGoi.Truot) : LoaiGoi.Khong);
                    string ma = $"DD{tang}-{Dd.S(y / 1000)}";
                    var pt = new PhanTuTinh { Ma = ma, Loai = "DamSanDoc", Y0 = xs[0] / 1000, Z0 = z / 1000, Y1 = xs[xs.Count - 1] / 1000, Z1 = z / 1000 };
                    for (int i = 0; i + 1 < xs.Count; i++)
                    {
                        int t = sd.ThemThanh(i, i + 1, td, ma, "DamSanDoc");
                        sd.Thanh[t].XDau = (xs[i] - xs[0]) / 1000; sd.Thanh[t].XCuoi = (xs[i + 1] - xs[0]) / 1000;
                        pt.Thanh.Add(t);
                    }
                    // tải: hàm q(x) kN/m từ ô bản (hình thang chiều cao q·a, a = min(lx, ly)/2)
                    double Q(double x, Func<OBan, double> qO, int? nhip)
                    {
                        double s = 0;
                        foreach (var o in ben)
                        {
                            if (x < o.X0 - 1e-6 || x > o.X1 + 1e-6) continue;
                            if (nhip != null && !(o.X0 >= goi[nhip.Value] - 1 && o.X1 <= goi[nhip.Value + 1] + 1)) continue;
                            double a = Math.Min(o.Lx, o.Ly) / 2, d = Math.Min(x - o.X0, o.X1 - x);
                            s += qO(o) * Math.Min(a, d) / 1000;
                        }
                        return s;
                    }
                    var ttc = sd.LayTruongHop("TT");
                    for (int i = 0; i + 1 < xs.Count; i++)
                        ttc.Thanh.Add(new TaiThanh(i, 0, -(Q(xs[i], o => o.Gtc, null) + gDam), 0, -(Q(xs[i + 1], o => o.Gtc, null) + gDam), "sàn + bản thân dầm"));
                    int nNhip = goi.Count - 1;
                    for (int n = 0; n < nNhip; n++)
                    {
                        var c = sd.LayTruongHop($"HT{n + 1}");
                        for (int i = 0; i + 1 < xs.Count; i++)
                        {
                            double q0 = Q(xs[i], o => o.Ptc, n), q1 = Q(xs[i + 1], o => o.Ptc, n);
                            if (xs[i] >= goi[n] - 1 && xs[i + 1] <= goi[n + 1] + 1 && (q0 > 0 || q1 > 0)) c.Thanh.Add(new TaiThanh(i, 0, -q0, 0, -q1, "hoạt tải"));
                        }
                    }
                    // hệ số γ tĩnh tải tương đương, γ hoạt tải lớn nhất các ô
                    double gTc = ben.Count > 0 ? ben.Average(o => o.Gtc) : 1, gTt = ben.Count > 0 ? ben.Average(o => o.Gtt) : 1.1;
                    double gamG = gTt / gTc;
                    double gamP = ben.Count > 0 ? ben.Max(o => o.Ptt / Math.Max(o.Ptc, 1e-9)) : 1.3;
                    var tapCon = new List<List<int>>();
                    if (nNhip <= 4) for (int m = 1; m < (1 << nNhip); m++) tapCon.Add(Enumerable.Range(0, nNhip).Where(b => (m >> b & 1) == 1).ToList());
                    else { tapCon.Add(Enumerable.Range(0, nNhip).ToList()); tapCon.Add(Enumerable.Range(0, nNhip).Where(b => b % 2 == 0).ToList()); tapCon.Add(Enumerable.Range(0, nNhip).Where(b => b % 2 == 1).ToList()); for (int b = 0; b + 1 < nNhip; b++) tapCon.Add(new List<int> { b, b + 1 }); }
                    tapCon.Insert(0, new List<int>());
                    int k = 0;
                    foreach (var tc in tapCon)
                    {
                        var hsT = new Dictionary<string, double> { ["TT"] = gamG }; var hsC = new Dictionary<string, double> { ["TT"] = 1 };
                        foreach (var b in tc) { hsT[$"HT{b + 1}"] = gamP; hsC[$"HT{b + 1}"] = 1; }
                        k++;
                        sd.ToHop.Add(new ToHopTinh { Ma = $"THD{k}", MoTa = tc.Count == 0 ? "TT" : "TT + HT nhịp " + string.Join(",", tc.Select(b => b + 1)), TinhToan = true, HeSo = hsT });
                        sd.ToHop.Add(new ToHopTinh { Ma = $"TCD{k}", MoTa = "tiêu chuẩn", TinhToan = false, HeSo = hsC });
                    }
                    var kh = new SoDoKhung { Khung = new KhungNgang { Ten = $"tầng {tang} y={Dd.S(y / 1000)}", X = y / 1000 }, SoDo = sd };
                    kh.PhanTu.Add(pt);
                    var p = new PhanTichNoiLuc(kh, 0.25);
                    var d0 = TaoDuongDam($"dọc nhà tầng {tang}", kh, p, new List<PhanTuTinh> { pt });
                    d0.Goi = goi.Select(x => x / 1000).ToList();
                    DuongDamPhu.Add(d0);
                    if (ghi) Kq.GiaThiet.Add($"Dầm văn phòng phương dọc nhà {ma} (y = {Dd.S(y / 1000)} m, tầng {tang}): dầm liên tục {nNhip} nhịp gối lên cột, tải ô bản hình thang/tam giác + bản thân {Dd.S(gDam, "0.##")} kN/m; γ tĩnh tải tương đương {Dd.S(gamG, "0.##")}, hoạt tải {Dd.S(gamP, "0.##")}, xếp lệch {tapCon.Count - 1} phương án.");
                }
            }
        }
    }
}
