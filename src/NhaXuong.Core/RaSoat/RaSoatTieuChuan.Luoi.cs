using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.RaSoat
{
    public sealed partial class RaSoatTieuChuan
    {
        // ───────────────────────────── lưới đường thoát nạn ─────────────────────────────

        /// <summary>Tính khoảng cách đường đi (m) từ mọi ô sàn của tầng tới lối ra gần nhất: lưới ô vuông, tường / vách của tầng là vật cản,
        /// cửa đi khoét qua tường, Dijkstra 8 hướng (không cắt góc tường). Nguồn: các cửa lối ra và (tuỳ chọn) các vùng chữ nhật (ô thang).</summary>
        private LuoiThoatNan TinhLuoi(int tang, double x0, double y0, double x1, double y1, List<(CuaDinhVi Cua, string Ten)> loiRa,
            List<((double X0, double Y0, double X1, double Y1) Hop, string Ten)>? vungRa)
        {
            double o = Math.Max(100, _q.OLuoi);
            int nx = Math.Max(1, (int)Math.Ceiling((x1 - x0) / o)), ny = Math.Max(1, (int)Math.Ceiling((y1 - y0) / o));
            var chan = new bool[nx * ny];
            var luoi = new LuoiThoatNan { Tang = tang, X0 = x0, Y0 = y0, O = o, Nx = nx, Ny = ny };
            Diem2 Tam(int i, int j) => luoi.Tam(i, j);
            void Quet(double ax, double ay, double bx, double by, Action<int, int> f)
            {
                int i0 = Math.Max(0, (int)Math.Floor((Math.Min(ax, bx) - x0) / o) - 1), i1 = Math.Min(nx - 1, (int)Math.Ceiling((Math.Max(ax, bx) - x0) / o) + 1);
                int j0 = Math.Max(0, (int)Math.Floor((Math.Min(ay, by) - y0) / o) - 1), j1 = Math.Min(ny - 1, (int)Math.Ceiling((Math.Max(ay, by) - y0) / o) + 1);
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) f(i, j);
            }

            // 1. Tường của tầng chặn ô có tâm nằm trong nửa bề dày (tối thiểu 0,75 ô để không rò qua khe chéo).
            foreach (var w in _m.KienTruc.TuongTang(tang))
            {
                double r = Math.Max(w.Day / 2, 0.75 * o), len = w.ChieuDai;
                if (len < 1) continue;
                Quet(Math.Min(w.Dau.X, w.Cuoi.X) - r, Math.Min(w.Dau.Y, w.Cuoi.Y) - r, Math.Max(w.Dau.X, w.Cuoi.X) + r, Math.Max(w.Dau.Y, w.Cuoi.Y) + r, (i, j) =>
                {
                    var p = Tam(i, j);
                    double t = Math.Max(0, Math.Min(len, w.ThamSo(p)));
                    if ((p - w.DiemTai(t)).DoDai <= r) chan[j * nx + i] = true;
                });
            }
            // 2. Cửa đi khoét qua tường – trừ loại không được tính trên đường thoát nạn (cửa cuốn, cửa trượt: người không thoát qua được
            //    khi mất điện / cửa đóng); ghi lại ô của cửa lối ra làm nguồn.
            var nguon = new List<int>();
            var laLoiRa = new HashSet<CuaDinhVi>(loiRa.Select(x => x.Cua));
            foreach (var c in _m.KienTruc.CuaTang(tang).Where(c => c.LaCuaDi && !LaCuaKhongTinh(c)))
            {
                double r = Math.Max(c.Day / 2, 0.75 * o) + 0.5 * o, nua = c.Rong / 2;
                var a = c.Tam - c.Huong * nua; var b = c.Tam + c.Huong * nua;
                Quet(Math.Min(a.X, b.X) - r, Math.Min(a.Y, b.Y) - r, Math.Max(a.X, b.X) + r, Math.Max(a.Y, b.Y) + r, (i, j) =>
                {
                    var p = Tam(i, j);
                    double s = (p - c.Tam).Nhan(c.Huong), n = Math.Abs((p - c.Tam).Nhan(c.PhapTuyenTrong));
                    if (Math.Abs(s) <= nua - 0.25 * o && n <= r)
                    {
                        chan[j * nx + i] = false;
                        if (laLoiRa.Contains(c)) nguon.Add(j * nx + i);
                    }
                });
            }
            foreach (var (c, ten) in loiRa) luoi.LoiRa.Add((c.Tam, ten));
            if (vungRa != null)
                foreach (var (h, ten) in vungRa)
                {
                    luoi.LoiRa.Add((new Diem2((h.X0 + h.X1) / 2, (h.Y0 + h.Y1) / 2), ten));
                    Quet(h.X0, h.Y0, h.X1, h.Y1, (i, j) =>
                    {
                        var p = Tam(i, j);
                        if (p.X >= h.X0 && p.X <= h.X1 && p.Y >= h.Y0 && p.Y <= h.Y1 && !chan[j * nx + i]) nguon.Add(j * nx + i);
                    });
                }

            // 3. Dijkstra đa nguồn.
            var d = new double[nx * ny];
            for (int k = 0; k < d.Length; k++) d[k] = chan[k] ? double.NaN : double.PositiveInfinity;
            var hang = new SortedSet<(double D, int K)>();
            foreach (var k in nguon.Distinct()) { d[k] = 0; hang.Add((0, k)); }
            double om = o / 1000.0;
            while (hang.Count > 0)
            {
                var (dk, k) = hang.Min; hang.Remove(hang.Min);
                if (dk > d[k]) continue;
                int i = k % nx, j = k / nx;
                foreach (var (di, dj) in Buoc16)
                    {
                        int ii = i + di, jj = j + dj;
                        if (ii < 0 || jj < 0 || ii >= nx || jj >= ny) continue;
                        int kk = jj * nx + ii;
                        if (chan[kk]) continue;
                        // Bước chéo / bước "mã" chỉ khi các ô bị cắt ngang đều trống (không lách qua góc tường).
                        if (Math.Abs(di) + Math.Abs(dj) >= 2)
                        {
                            int si = Math.Sign(di), sj = Math.Sign(dj);
                            if (chan[j * nx + i + si] || chan[(j + sj) * nx + i] || chan[(j + sj) * nx + i + si]) continue;
                            if (Math.Abs(di) == 2 && chan[(j + sj) * nx + i + di]) continue;
                            if (Math.Abs(dj) == 2 && chan[(j + dj) * nx + i + si]) continue;
                        }
                        double nd = dk + om * Math.Sqrt(di * di + dj * dj);
                        if (nd < d[kk] - 1e-9)
                        {
                            if (!double.IsInfinity(d[kk])) hang.Remove((d[kk], kk));
                            d[kk] = nd; hang.Add((nd, kk));
                        }
                    }
            }
            luoi.KhoangCach = d;
            return luoi;
        }

        /// <summary>16 hướng (thêm bước "mã" ±1/±2) để khoảng cách lưới sát khoảng cách thật (sai số &lt; 3 %, 8 hướng tới 8 %).</summary>
        private static readonly (int, int)[] Buoc16 =
        {
            (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1),
            (2, 1), (2, -1), (-2, 1), (-2, -1), (1, 2), (1, -2), (-1, 2), (-1, -2),
        };

        /// <summary>Ô xa nhất (m, tâm) trong phạm vi lọc, và các vùng kín (không tới được lối ra) diện tích ≥ 4 m².</summary>
        private static (double DMax, Diem2 P, List<(double DienTich, Diem2 Tam, (double X0, double Y0, double X1, double Y1) Hop)> Kin) XaNhat(LuoiThoatNan l, Func<Diem2, bool> loc)
        {
            double dMax = 0; Diem2 pMax = new(l.X0, l.Y0);
            var kinO = new bool[l.Nx * l.Ny];
            for (int j = 0; j < l.Ny; j++)
                for (int i = 0; i < l.Nx; i++)
                {
                    double v = l[i, j];
                    if (double.IsNaN(v)) continue;
                    var p = l.Tam(i, j);
                    if (!loc(p)) continue;
                    if (double.IsPositiveInfinity(v)) { kinO[j * l.Nx + i] = true; continue; }
                    if (v > dMax) { dMax = v; pMax = p; }
                }
            // Gom các ô không tới được thành vùng liên thông.
            var kin = new List<(double, Diem2, (double, double, double, double))>();
            var da = new bool[kinO.Length];
            for (int k = 0; k < kinO.Length; k++)
            {
                if (!kinO[k] || da[k]) continue;
                var st = new Stack<int>(); st.Push(k); da[k] = true;
                int dem = 0; double sx = 0, sy = 0, x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
                while (st.Count > 0)
                {
                    int c = st.Pop(); dem++;
                    var p = l.Tam(c % l.Nx, c / l.Nx); sx += p.X; sy += p.Y;
                    x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
                    int i = c % l.Nx, j = c / l.Nx;
                    foreach (var (ii, jj) in new[] { (i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1) })
                    {
                        if (ii < 0 || jj < 0 || ii >= l.Nx || jj >= l.Ny) continue;
                        int kk = jj * l.Nx + ii;
                        if (kinO[kk] && !da[kk]) { da[kk] = true; st.Push(kk); }
                    }
                }
                // Dải một hàng ô ở mép lưới là phần ngoài tim tường bao (chiều nhà không chia hết cho ô lưới), không phải chỗ có người.
                double mx0 = l.Tam(0, 0).X + 1, my0 = l.Tam(0, 0).Y + 1, mx1 = l.Tam(l.Nx - 1, 0).X - 1, my1 = l.Tam(0, l.Ny - 1).Y - 1;
                if (x1 < mx0 || y1 < my0 || x0 > mx1 || y0 > my1) continue;
                double dt = dem * l.O * l.O / 1e6;
                if (dt >= 4) kin.Add((dt, new Diem2(sx / dem, sy / dem), (x0, y0, x1, y1)));
            }
            return (dMax, pMax, kin);
        }

        // ───────────────────────────── khối văn phòng ─────────────────────────────

        private void KiemTraVanPhong()
        {
            var vpk = _m.CongTrinh.KhoiVanPhong;
            if (vpk == null || _m.KienTruc.VanPhong is not { } v) return;
            var cfgVp = _m.QuyTacKienTruc.VanPhong;
            double daySan = _m.QuyTacKienTruc.CauThang.MacDinh.DaySanVanPhong;

            for (int t = 1; t <= vpk.SoTang; t++)
            {
                // TN-08: hành lang.
                if (Bat("TN-08"))
                {
                    var q = _q.Tim("TN-08")!;
                    double dayVach = _m.KienTruc.TuongTang(t).Where(w => w.Loai is LoaiTuong.VachNgan or LoaiTuong.VanPhong && TrongHop(w, v)).Select(w => w.Day).DefaultIfEmpty((vpk.TuongTrong ?? cfgVp.TuongTrong).Day).Min();
                    bool nhieu = _nguoiVpTang > q.So("soNguoiNhieu");
                    double can = nhieu ? q.So("rongNhieuNguoi") : q.So("rongToiThieu");
                    foreach (var hl in _m.KienTruc.Phong.Where(p => p.Tang == t && p.LaHanhLang))
                    {
                        double rong = Math.Min(hl.X1 - hl.X0, hl.Y1 - hl.Y0) - dayVach;
                        Them("TN-08", rong >= can - 1e-6, $"Hành lang văn phòng", $"Bề rộng thông thuỷ hành lang (tim – tim {S(Math.Min(hl.X1 - hl.X0, hl.Y1 - hl.Y0), "0")} trừ vách {S(dayVach, "0")})" +
                            (nhieu ? $"; tầng có {_nguoiVpTang} người > {S(q.So("soNguoiNhieu"))}" : ""),
                            S(rong, "0") + " mm", "≥ " + S(can, "0") + " mm", ViTri(hl.Tam), TenTang(t), $"Tăng bề rộng hành lang (khoiVanPhong.rongHanhLang ≥ {S(can + dayVach, "0")}).",
                            "khoiVanPhong.rongHanhLang", hl.Tam);
                        double cao = vpk.CaoTang(t) - daySan;
                        Them("TN-08", cao >= q.So("caoToiThieu") - 1e-6, "Hành lang văn phòng", $"Chiều cao thông thuỷ hành lang (cao tầng {S(vpk.CaoTang(t), "0")} trừ sàn {S(daySan, "0")}, chưa kể trần / dầm)",
                            S(cao, "0") + " mm", "≥ " + S(q.So("caoToiThieu"), "0") + " mm", ViTri(hl.Tam), TenTang(t), "Tăng chiều cao tầng.", "khoiVanPhong.chieuCaoTang", hl.Tam);
                    }
                }

                if (t == 1)
                {
                    // TN-10 tầng 1: dùng lưới tầng 1 đã tính (đường ra qua cửa văn phòng và gian xưởng tới lối ra ngoài nhà).
                    if (Bat("TN-10") && _kq.Luoi.FirstOrDefault(l => l.Tang == 1) is { } l1)
                    {
                        var q = _q.Tim("TN-10")!;
                        var (dMax, p, kin) = XaNhat(l1, TrongVanPhong);
                        Them("TN-10", dMax <= q.So("haiLoiRa") + 1e-6, "Khối văn phòng – tầng 1",
                            $"Điểm xa nhất trong văn phòng tầng 1 cách lối ra ngoài nhà gần nhất {S(dMax, "0.#")} m (qua cửa văn phòng và gian xưởng).",
                            S(dMax, "0.#") + " m", "≤ " + S(q.So("haiLoiRa"), "0") + " m", ViTri(p), TenTang(1), "Thêm cửa văn phòng ra thẳng ngoài nhà.", "kienTruc.cua", p);
                        foreach (var (dt, pk, _) in kin)
                            Them("TN-10", false, "Vùng kín", $"Vùng khoảng {S(dt, "0.#")} m² trong văn phòng tầng 1 không có đường ra (phòng không có cửa?).", "không tới được", "phải có đường ra",
                                ViTri(pk), TenTang(1), "Kiểm tra cửa phòng.", "khoiVanPhong.phong", pk, MucDo.CanhBao);
                    }
                    continue;
                }

                // Các tầng trên: lối ra là buồng thang (ô thang) của văn phòng.
                var thangTang = _m.KienTruc.CauThang.Where(c => c.TrongVanPhong && (c.TangDinh == t || c.TangChan == t)).Select(c => c.Ma).Distinct().ToList();
                var oThang = new List<((double, double, double, double), string)>();
                var oTang = _m.KienTruc.OThang.Where(th => th.TangDen >= t).ToList();
                for (int k = 0; k < oTang.Count; k++)
                {
                    var th = oTang[k];
                    string ma = _m.KienTruc.CauThang.FirstOrDefault(c => c.TrongVanPhong && c.OThang == _m.KienTruc.OThang.IndexOf(th) && (c.TangDinh == t || c.TangChan == t))?.Ma ?? $"ô thang {k + 1}";
                    oThang.Add(((th.X0, th.Y0, th.X1, th.Y1), ma));
                }
                if (oTang.Count == 0) foreach (var c in _m.KienTruc.CauThang.Where(c => c.TrongVanPhong && c.TangDinh == t)) { var h = c.HopBao; oThang.Add(((h.X0, h.Y0, h.X1, h.Y1), c.Ma)); }
                int soLoiRa = Math.Max(thangTang.Count, oThang.Count);

                if (Bat("TN-09"))
                {
                    var q = _q.Tim("TN-09")!;
                    bool duoc1 = _dienTichVpTang <= q.So("dienTichMotLoiRa") && _nguoiVpTang <= q.So("soNguoiMotLoiRa");
                    string ds = thangTang.Count == 0 ? "không có thang" : "thang " + string.Join(", ", thangTang);
                    if (soLoiRa == 0)
                        Them("TN-09", false, $"Khối văn phòng – tầng {t}", "Tầng không có lối ra thoát nạn (không có thang).", "0", "≥ 1 (≥ 2 theo 3.2.6.1)", ViTri(new Diem2((v.X0 + v.X1) / 2, (v.Y0 + v.Y1) / 2)), TenTang(t),
                            "Khai báo cầu thang (kienTruc.cauThang) hoặc ô thang văn phòng.", "kienTruc.cauThang", mucDo: MucDo.Loi);
                    else
                        Them("TN-09", soLoiRa >= 2 || duoc1, $"Khối văn phòng – tầng {t}",
                            $"Số lối ra từ tầng: {soLoiRa} ({ds}); tầng {S(_dienTichVpTang, "0")} m², {_nguoiVpTang} người." +
                            (soLoiRa < 2 ? (duoc1 ? $" Chỉ một lối ra: được phép khi đáp ứng điều kiện 3.2.6.2 (tham khảo ≤ {S(q.So("dienTichMotLoiRa"))} m² và ≤ {S(q.So("soNguoiMotLoiRa"))} người) – kỹ sư xác nhận." : "") : ""),
                            soLoiRa.ToString(), "≥ 2 (hoặc 1 theo 3.2.6.2)", ViTri(new Diem2((v.X0 + v.X1) / 2, (v.Y0 + v.Y1) / 2)), TenTang(t),
                            "Bổ sung thang thứ hai hoặc thang thoát hiểm ngoài nhà ở đầu hành lang đối diện.", "kienTruc.cauThang");
                }
                if (Bat("TN-10") && oThang.Count > 0)
                {
                    var q = _q.Tim("TN-10")!;
                    double bien = 600;
                    var lt = TinhLuoi(t, v.X0 - bien, v.Y0 - bien, v.X1 + bien, v.Y1 + bien, new List<(CuaDinhVi, string)>(), oThang);
                    _kq.Luoi.Add(lt);
                    var (dMax, p, kin) = XaNhat(lt, TrongVanPhong);
                    double gh = soLoiRa >= 2 ? q.So("haiLoiRa") : q.So("motLoiRa");
                    Them("TN-10", dMax <= gh + 1e-6, $"Khối văn phòng – tầng {t}",
                        $"Điểm xa nhất của tầng cách lối vào buồng thang {S(dMax, "0.#")} m (đường đi qua cửa phòng, hành lang); {(soLoiRa >= 2 ? "nằm giữa hai lối ra" : "chỉ một lối ra")}.",
                        S(dMax, "0.#") + " m", "≤ " + S(gh, "0") + " m", ViTri(p), TenTang(t), "Bổ sung lối ra thứ hai hoặc dời thang về giữa hành lang.", "khoiVanPhong.thang", p);
                    foreach (var (dt, pk, _) in kin)
                        Them("TN-10", false, "Vùng kín", $"Vùng khoảng {S(dt, "0.#")} m² ở tầng {t} không có đường tới thang (phòng không có cửa?).", "không tới được", "phải có đường ra",
                            ViTri(pk), TenTang(t), "Kiểm tra cửa phòng.", "khoiVanPhong.phong", pk, MucDo.CanhBao);
                }
            }
        }

        private static bool TrongHop(TuongDinhVi w, (double X0, double Y0, double X1, double Y1) v)
        {
            var m = (w.Dau + w.Cuoi) * 0.5;
            return m.X > v.X0 + 1 && m.X < v.X1 - 1 && m.Y > v.Y0 + 1 && m.Y < v.Y1 - 1;
        }

        // ───────────────────────────── cầu thang và lan can ─────────────────────────────

        private string LoaiThang(CauThangDinhVi c) =>
            _q.NhomThang.TryGetValue(c.NhomGioiHan, out var l) ? l : c.Loai == LoaiCauThang.ThepDocDung ? "DocDung" : c.VatLieu == VatLieuCauThang.Btct ? "ThoatNan" : "ChoLamViecDonLe";

        private static string Cot(double z) => (z >= 0 ? "+" : "−") + S(Math.Abs(z) / 1000.0, "0.000");

        private void KiemTraCauThang()
        {
            foreach (var c in _m.KienTruc.CauThang)
            {
                string loai = LoaiThang(c);
                bool thep = c.VatLieu != VatLieuCauThang.Btct;
                string dt = $"Thang {c.Ma}";
                string tang = c.TrongVanPhong ? $"Tầng {c.TangChan}→{c.TangDinh}" : $"{Cot(c.ZChan)} → {Cot(c.ZDinh)}";
                var hb = c.HopBao; var tam = new Diem2((hb.X0 + hb.X1) / 2, (hb.Y0 + hb.Y1) / 2);
                string vt = ViTri(tam), dd = c.Nguon;
                string tenLoai = loai switch { "ThoatNan" => "thang thoát nạn", "DocDung" => "thang hở dốc đứng tới chỗ làm việc đơn lẻ", _ => "thang tới chỗ làm việc đơn lẻ (sàn thao tác)" };

                if (Bat("TH-01"))
                {
                    var q = _q.Tim("TH-01")!;
                    double can = loai == "ThoatNan" ? (_nguoiVpTang > q.So("soNguoiNhieu") ? q.So("rongNhieuNguoi") : q.So("rongThoatNan")) : q.So("rongChoLamViecDonLe");
                    Them("TH-01", c.RongVe >= can - 1e-6, dt, $"Bề rộng vế ({tenLoai})", S(c.RongVe, "0") + " mm", "≥ " + S(can, "0") + " mm", vt, tang,
                        $"Tăng bề rộng vế (rongVe ≥ {S(can, "0")}).", dd + ".rongVe", tam);
                }
                if (Bat("TH-02"))
                {
                    var q = _q.Tim("TH-02")!;
                    Them("TH-02", c.H >= q.So("hMin") - 1e-6 && c.H <= q.So("hMax") + 1e-6, dt, $"Chiều cao bậc ({c.SoBac} bậc chia đều {S(c.ChieuCao, "0")} mm)",
                        S(c.H, "0.0") + " mm", $"{S(q.So("hMin"), "0")}–{S(q.So("hMax"), "0")} mm", vt, tang, "Tăng số bậc (soBac) để giảm chiều cao bậc.", dd + ".soBac", tam);
                }
                if (Bat("TH-03") && loai != "DocDung")
                {
                    var q = _q.Tim("TH-03")!;
                    Them("TH-03", c.B >= q.So("bMin") - 1e-6, dt, "Chiều rộng mặt bậc", S(c.B, "0") + " mm", "≥ " + S(q.So("bMin"), "0") + " mm", vt, tang,
                        $"Tăng bề rộng mặt bậc (rongMatBac ≥ {S(q.So("bMin"), "0")}).", dd + ".rongMatBac", tam);
                }
                if (Bat("TH-04"))
                {
                    var q = _q.Tim("TH-04")!;
                    double gMax = loai == "DocDung" ? q.So("gocMaxChoLamViecDonLe") : q.So("gocMax");
                    Them("TH-04", c.DoDoc <= gMax + 1e-6, dt, $"Độ dốc vế ({tenLoai})", S(c.DoDoc, "0.0") + "°", "≤ " + S(gMax, "0.#") + "°", vt, tang,
                        "Giảm chiều cao bậc / tăng bề rộng mặt bậc.", dd, tam);
                }
                if (Bat("TH-05") && loai != "DocDung")
                {
                    var q = _q.Tim("TH-05")!;
                    double tMax = thep ? q.So("tongMaxThep") : q.So("tongMax");
                    Them("TH-05", c.Tong2hb >= q.So("tongMin") - 1e-6 && c.Tong2hb <= tMax + 1e-6, dt, $"2h + b = 2 × {S(c.H, "0.0")} + {S(c.B, "0")}",
                        S(c.Tong2hb, "0") + " mm", $"{S(q.So("tongMin"), "0")}–{S(tMax, "0")} mm", vt, tang, "Điều chỉnh bề rộng mặt bậc theo 2h + b.", dd + ".rongMatBac", tam);
                }
                if (Bat("TH-06"))
                {
                    var q = _q.Tim("TH-06")!;
                    foreach (var cn in c.ChieuNghi.Where(x => !x.LaChieuToi))
                    {
                        double ds = cn.S1 - cn.S0, dtt = cn.T1 - cn.T0;
                        if (c.Loai == LoaiCauThang.MotVe && ds > 1 && dtt > 1)
                        {
                            double dai = ds, rong = dtt;
                            Them("TH-06", dai >= q.So("daiChieuNghiThangThang") - 1e-6, dt, $"Chiều dài chiếu nghỉ trung gian thang thẳng (cao độ {Cot(cn.Z)})", S(dai, "0") + " mm",
                                "≥ " + S(q.So("daiChieuNghiThangThang"), "0") + " mm", vt, tang, "Tăng chiều sâu chiếu nghỉ (chieuNghi.sau).", dd + ".chieuNghi", tam);
                            Them("TH-06", rong >= c.RongVe - 1e-6, dt, $"Chiều rộng chiếu nghỉ (cao độ {Cot(cn.Z)})", S(rong, "0") + " mm", "≥ bề rộng vế " + S(c.RongVe, "0") + " mm", vt, tang,
                                "Mở rộng chiếu nghỉ.", dd + ".chieuNghi", tam);
                        }
                        else
                            Them("TH-06", c.SauChieuNghi >= c.RongVe - 1e-6, dt, $"Chiều rộng chiếu nghỉ (cao độ {Cot(cn.Z)})", S(c.SauChieuNghi, "0") + " mm", "≥ bề rộng vế " + S(c.RongVe, "0") + " mm",
                                vt, tang, "Tăng chiều sâu chiếu nghỉ (chieuNghi.sau ≥ rongVe).", dd + ".chieuNghi.sau", tam);
                    }
                }
                if (Bat("TH-07"))
                {
                    var q = _q.Tim("TH-07")!;
                    bool vo = double.IsInfinity(c.ThongThuyNhoNhat);
                    Them("TH-07", vo || c.ThongThuyNhoNhat >= q.So("thongThuyMin") - 1e-6, dt, "Thông thuỷ đầu người trên vế thang (tới vế trên, sàn, dầm, kèo, cầu trục)",
                        vo ? "không vướng" : S(c.ThongThuyNhoNhat, "0") + " mm", "≥ " + S(q.So("thongThuyMin"), "0") + " mm", vt, tang, "Dời thang hoặc mở lỗ sàn rộng hơn.", dd, tam);
                }
                if (Bat("TH-08") && c.Loai != LoaiCauThang.Xoan)
                {
                    var q = _q.Tim("TH-08")!;
                    for (int i = 0; i < c.Ve.Count; i++)
                    {
                        int n = c.Ve[i].SoBac;
                        Them("TH-08", n >= q.So("soBacMin") && n <= q.So("soBacMax"), dt, $"Số bậc vế {i + 1}", n.ToString(), $"{S(q.So("soBacMin"))}–{S(q.So("soBacMax"))}", vt, tang,
                            "Chia lại vế / thêm chiếu nghỉ.", dd, tam);
                    }
                }
                if (Bat("LC-01"))
                {
                    var q = _q.Tim("LC-01")!;
                    double can = loai == "DocDung" ? (q.ThamSo.TryGetValue("caoThangDocDung", out var cd) ? cd : q.So("caoThangTrongNha"))
                               : thep ? q.So("caoThangThep") : q.So("caoThangTrongNha");
                    Them("LC-01", c.CaoLanCan >= can - 1e-6, dt, $"Chiều cao lan can ({(thep ? "thang thép" : "thang trong nhà")})", S(c.CaoLanCan, "0") + " mm", "≥ " + S(can, "0") + " mm", vt, tang,
                        $"Tăng chiều cao lan can (lanCan.cao ≥ {S(can, "0")}).", dd + ".lanCan.cao", tam);
                }
                if (Bat("LC-02"))
                {
                    var q = _q.Tim("LC-02")!;
                    bool dung = c.KieuLanCan == KieuLanCan.ThanhDung;
                    double can = dung ? q.So("kheHoThanhDung") : q.So("kheHoThanhNgang");
                    Them("LC-02", c.KheHoLanCan <= can + 1e-6, dt, $"Khe hở thông thuỷ giữa các thanh lan can ({(dung ? "thanh đứng" : "thanh ngang")})", S(c.KheHoLanCan, "0") + " mm",
                        "≤ " + S(can, "0") + " mm", vt, tang, "Giảm khoảng cách thanh (lanCan.khoangCach).", dd + ".lanCan.khoangCach", tam);
                }
                if (Bat("TH-09"))
                {
                    var q = _q.Tim("TH-09")!;
                    foreach (var kh in _m.KienTruc.Mai.KheHoCauTruc)
                    {
                        double ya = kh.YRay1 - kh.B1, yb = kh.YRay2 + kh.B1;
                        if (hb.Y1 <= ya || hb.Y0 >= yb) continue;
                        if (hb.X1 <= kh.Doan.XVoiDau || hb.X0 >= kh.Doan.XVoiCuoi) continue; // ngoài đường chạy cầu trục
                        double kg = kh.CaoDoDinhRay - c.ZDinh;
                        Them("TH-09", kg >= q.So("thongThuyMin") - 1e-6, dt, $"Thang / sàn đến {Cot(c.ZDinh)} nằm trong vùng cầu trục {S(kh.SucNang)} T chạy (nhịp {kh.TrucTrai}–{kh.TrucPhai}): khoảng tới mặt dưới cầu trục (≈ đỉnh ray {Cot(kh.CaoDoDinhRay)})",
                            S(kg, "0") + " mm", "≥ " + S(q.So("thongThuyMin"), "0") + " mm", vt, tang, "Dời thang ra ngoài vùng cầu trục hoặc hạ sàn đến.", dd, tam);
                    }
                }
            }
        }

        // ───────────────────────────── cầu trục ─────────────────────────────

        private void KiemTraCauTruc()
        {
            var ds = _m.KienTruc.Mai.KheHoCauTruc;
            foreach (var kh in ds)
            {
                string dt = $"Cầu trục {S(kh.SucNang)} T (cauTruc[{kh.ChiSo}])";
                string nhip = $"nhịp {kh.TrucTrai}–{kh.TrucPhai}";
                string dd = $"cauTruc[{kh.ChiSo}]";
                if (Bat("CT-01"))
                {
                    var q = _q.Tim("CT-01")!;
                    Them("CT-01", kh.KheHoDung >= q.So("kheHoMin") - 1e-6, dt,
                        $"Đỉnh cầu trục {Cot(kh.CaoDoDinhCauTruc)} (ray {Cot(kh.CaoDoDinhRay)} + Hk {S(kh.Hk, "0")}) đến mặt dưới kèo / nách khung, nhỏ nhất {kh.ViTriKheHoDung}",
                        S(kh.KheHoDung, "0") + " mm", "≥ " + S(q.So("kheHoMin"), "0") + " mm", nhip, "Gian xưởng",
                        "Hạ đỉnh ray, tăng cao độ đỉnh cột hoặc giảm nách khung.", dd + ".caoDoDinhRay", new Diem2(_m.LuoiTruc.ChieuDai / 2, kh.YKheHoDung));
                }
                if (Bat("CT-02"))
                {
                    var q = _q.Tim("CT-02")!;
                    foreach (var (ho, truc, y) in new[] { (kh.KheHoNgangTrai, kh.TrucTrai, kh.YRay1), (kh.KheHoNgangPhai, kh.TrucPhai, kh.YRay2) })
                        Them("CT-02", ho >= q.So("kheHoMin") - 1e-6, dt, $"Mút cầu trục (B1 = {S(kh.B1, "0")}) đến mặt trong cột trục {truc}",
                            S(ho, "0") + " mm", "≥ " + S(q.So("kheHoMin"), "0") + " mm", $"{nhip}, phía trục {truc}", "Gian xưởng",
                            "Tăng λ (timRayDenTruc) hoặc giảm bề rộng cột trên.", dd + ".timRayDenTruc", new Diem2(_m.LuoiTruc.ChieuDai / 2, y));
                }
                // CT-03: khối văn phòng trong vùng cầu trục chạy.
                if (Bat("CT-03") && _m.CongTrinh.KhoiVanPhong is { } vpk && _m.KienTruc.VanPhong is { } v)
                {
                    double ya = kh.YRay1 - kh.B1, yb = kh.YRay2 + kh.B1;
                    var dc = kh.Doan;
                    if (v.Y1 > ya + 1 && v.Y0 < yb - 1 && (v.X1 <= dc.XVoiDau + 1 || v.X0 >= dc.XVoiCuoi - 1))
                    {
                        // Đường chạy dừng trước văn phòng: kiểm tra khoảng từ mút cầu trục (khi tì vào chặn cuối ray) đến mặt văn phòng.
                        var q = _q.Tim("CT-03")!;
                        bool truoc = v.X1 <= dc.XVoiDau + 1;
                        double matVp = truoc ? v.X1 : v.X0, xVoi = truoc ? dc.XVoiDau : dc.XVoiCuoi, xChan = truoc ? dc.XChanDau : dc.XChanCuoi;
                        double kg = Math.Abs(xVoi - matVp);
                        var p = new Diem2((matVp + xVoi) / 2, (Math.Max(v.Y0, ya) + Math.Min(v.Y1, yb)) / 2);
                        Them("CT-03", kg >= q.So("kheHoMin") - 1e-6, dt,
                            $"Đường chạy cầu trục {dc.MoTa} dừng trước khối văn phòng (trục {(truoc ? dc.TrucDau : dc.TrucCuoi)}): chặn cuối ray cách trục {S(Math.Abs(xChan - (truoc ? dc.X0 : dc.X1)), "0")} mm, mút cầu trục khi tì vào chặn cách mặt văn phòng",
                            S(kg, "0") + " mm", "≥ " + S(q.So("kheHoMin"), "0") + " mm", ViTri(p), "Gian xưởng",
                            "Dời chặn cuối ray xa văn phòng hơn (cấu hình kien_truc.json: cauTruc.chanCuoiRay.luiTaiVanPhong) hoặc dừng đường chạy ở trục kế tiếp.", dd + (truoc ? ".tuTrucNgang" : ".denTrucNgang"), p);
                    }
                    else if (v.Y1 > ya + 1 && v.Y0 < yb - 1)
                    {
                        var q = _q.Tim("CT-03")!;
                        double dinhVp = vpk.CotNenTang1 + vpk.TongChieuCao;
                        double kg = kh.CaoDoDinhRay - dinhVp;
                        var p = new Diem2((v.X0 + v.X1) / 2, (Math.Max(v.Y0, ya) + Math.Min(v.Y1, yb)) / 2);
                        Them("CT-03", kg >= q.So("kheHoMin") - 1e-6, dt, $"Đỉnh khối văn phòng {Cot(dinhVp)} nằm trong vùng cầu trục chạy; mặt dưới cầu trục ≈ đỉnh ray {Cot(kh.CaoDoDinhRay)}",
                            S(kg, "0") + " mm", "≥ " + S(q.So("kheHoMin"), "0") + " mm", ViTri(p), "Gian xưởng",
                            "Hạ chiều cao văn phòng, dời văn phòng ra ngoài nhịp có cầu trục hoặc đặt giới hạn hành trình cầu trục.", "khoiVanPhong", p);
                    }
                }
                // CT-04: cửa trên tường dọc dưới dầm cầu trục.
                if (Bat("CT-04") && kh.ChiSo < _m.CongTrinh.CauTruc.Count)
                {
                    var q = _q.Tim("CT-04")!;
                    var ctr = _m.CongTrinh.CauTruc[kh.ChiSo];
                    double dayDam = ctr.CaoDoDinhRay - _m.QuyTacKienTruc.CauTruc.ChieuCaoRay - ctr.DamCauTruc.ChieuCao;
                    var trucY = new[] { _m.LuoiTruc.Tim(kh.TrucTrai)?.ToaDo, _m.LuoiTruc.Tim(kh.TrucPhai)?.ToaDo }.Where(y => y != null).Select(y => y!.Value).ToList();
                    foreach (var c in _m.KienTruc.Cua.Where(c => c.Tang == 1 && c.LaCuaDi && c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Ngang && trucY.Any(y => Math.Abs(w.Dau.Y - y) < 1000)
                        && c.Tam.X > kh.Doan.X0 - 1 && c.Tam.X < kh.Doan.X1 + 1))
                    {
                        double dinh = c.CaoDoBau + c.Cao, kg = dayDam - dinh;
                        Them("CT-04", kg >= q.So("kheHoMin") - 1e-6, $"Cửa {c.Ma}", $"Đỉnh cửa {Cot(dinh)} dưới mặt dưới dầm cầu trục {Cot(dayDam)} (ray {Cot(ctr.CaoDoDinhRay)} − cao ray − dầm {S(ctr.DamCauTruc.ChieuCao, "0")})",
                            S(kg, "0") + " mm", "≥ " + S(q.So("kheHoMin"), "0") + " mm", c.ViTri, TenTang(1), "Giảm chiều cao cửa hoặc nâng đỉnh ray.", c.Nguon, c.Tam);
                    }
                }
            }
        }
    }
}
