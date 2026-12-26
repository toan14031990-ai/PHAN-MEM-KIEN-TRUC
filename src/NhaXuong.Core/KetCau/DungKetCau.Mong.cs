using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    public sealed partial class DungKetCau
    {
        // ───────────────────────────── khối văn phòng ─────────────────────────────

        private void VanPhong()
        {
            var kvp = _ct.KhoiVanPhong;
            if (kvp == null || _kt.VanPhong is not (double ax, double ay, double bx, double by)) return;
            double x0 = Math.Min(ax, bx), x1 = Math.Max(ax, bx), y0 = Math.Min(ay, by), y1 = Math.Max(ay, by);
            var vung = _kt.VungVanPhong;
            bool ngoai = vung?.NgoaiXuong == true;
            // Ngoài xưởng: kết cấu văn phòng là khối riêng, phạm vi theo lưới cột văn phòng (không gồm hàng cột xưởng, tách bằng khe lún).
            if (ngoai && vung!.TrucNgang.Count > 1 && vung.TrucDoc.Count > 1)
            {
                x0 = vung.TrucNgang.Min(t => t.ToaDo); x1 = vung.TrucNgang.Max(t => t.ToaDo);
                y0 = vung.TrucDoc.Min(t => t.ToaDo); y1 = vung.TrucDoc.Max(t => t.ToaDo);
            }
            _m.PhamViVanPhong = (x0, y0, x1, y1);
            _m.SanDay = _kb.VanPhong?.SanDay ?? _q.VanPhong.SanDay;
            double dayKeoMin = double.MaxValue;
            if (!ngoai) for (double y = y0; y <= y1; y += 250) dayKeoMin = Math.Min(dayKeoMin, Mai.Zt(y) - _m.Keo.H / Mai.CosAlpha);
            double z = kvp.CotNenTang1;
            for (int t = 1; t <= kvp.SoTang; t++)
            {
                z += kvp.CaoTang(t);
                if (t == kvp.SoTang && z > dayKeoMin - 300) break; // mái văn phòng là mái xưởng
                _m.SanVanPhong.Add((t + 1, z));
            }
            var gx = (vung?.TrucNgang ?? _l.TrucNgang.Where(tr => tr.ToaDo >= x0 - 1 && tr.ToaDo <= x1 + 1).ToList()).Select(tr => tr.ToaDo).ToList();
            var gy = (vung?.TrucDoc ?? _l.TrucDoc.Where(tr => tr.ToaDo >= y0 - 1 && tr.ToaDo <= y1 + 1).ToList()).Select(tr => tr.ToaDo).ToList();
            double lMax = 0;
            for (int i = 0; i + 1 < gx.Count; i++) lMax = Math.Max(lMax, gx[i + 1] - gx[i]);
            for (int i = 0; i + 1 < gy.Count; i++) lMax = Math.Max(lMax, gy[i + 1] - gy[i]);
            double h = _kb.VanPhong?.DamH ?? Math.Max(_q.VanPhong.DamHMin, Tron(lMax / _q.VanPhong.DamTyLe, 50));
            var td = Btct(_kb.VanPhong?.DamB ?? _q.VanPhong.DamB, h, _kb.VanPhong?.DamH != null ? "người dùng nhập" : $"sơ bộ h = L/{So(_q.VanPhong.DamTyLe)}");
            int so = 0;
            foreach (var (tang, zs) in _m.SanVanPhong)
            {
                foreach (var y in gy)
                    for (int i = 0; i + 1 < gx.Count; i++)
                        _m.DamVanPhong.Add(new DamKc { Ma = $"D{tang}-{++so}", X0 = gx[i], Y0 = y, X1 = gx[i + 1], Y1 = y, ZTren = zs, TietDien = td, Tang = tang });
                foreach (var x in gx)
                    for (int i = 0; i + 1 < gy.Count; i++)
                        _m.DamVanPhong.Add(new DamKc { Ma = $"D{tang}-{++so}", X0 = x, Y0 = gy[i], X1 = x, Y1 = gy[i + 1], ZTren = zs, TietDien = td, Tang = tang });
            }
        }

        // ───────────────────────────── móng ─────────────────────────────

        private sealed class YeuCauMong
        {
            public List<CotDinhVi> Cot = new();
            public double X, Y, N, M, Bx, By, H, CoBx, CoBy;
            public LoaiMongDinhVi Loai;
            public int SoCoc;
            public ChanCotKc? Chan;
            public string CanCu = "";
            public bool Bang;
            public double PTb, PMax;
        }

        private bool TrongVanPhong(double x, double y) =>
            _m.PhamViVanPhong is (double x0, double y0, double x1, double y1) && x >= x0 - 1 && x <= x1 + 1 && y >= y0 - 1 && y <= y1 + 1;

        private (double N, double M) TaiChanCot(CotDinhVi c, out string dienGiai)
        {
            var ts = _q.TaiSoBo;
            const double cuaSo = 1;
            // Diện chịu tải: nửa khoảng cách đến cột kề theo X (cùng hàng Y) và theo Y (cùng hàng X)
            double NuaKe(IEnumerable<double> ds, double v, double bien0, double bien1)
            {
                var l = ds.Where(d => Math.Abs(d - v) > cuaSo).OrderBy(d => d).ToList();
                double truoc = l.Where(d => d < v).DefaultIfEmpty(double.NaN).Max(), sau = l.Where(d => d > v).DefaultIfEmpty(double.NaN).Min();
                double a = double.IsNaN(truoc) ? v - bien0 : (v - truoc) / 2, b = double.IsNaN(sau) ? bien1 - v : (sau - v) / 2;
                return Math.Max(0, a) + Math.Max(0, b);
            }
            double bc = BaoChe, L0 = _l.TrucNgang.Min(t => t.ToaDo) - bc, L1 = _l.TrucNgang.Max(t => t.ToaDo) + bc, B0 = -bc, B1 = _l.ChieuRong + bc;
            var cungY = _cot.Where(o => Math.Abs(o.Y - c.Y) < 600 && o.Loai != LoaiCot.VanPhong).Select(o => o.X);
            var cungX = _cot.Where(o => Math.Abs(o.X - c.X) < 600 && o.Loai != LoaiCot.VanPhong).Select(o => o.Y);
            if (c.Loai is LoaiCot.Bien or LoaiCot.Giua)
            {
                // Cột dời, thêm bằng tay không còn thẳng hàng với cột nào: chịu tải tới nửa khoảng cách đến khung và hàng cột gần nhất, không phải suốt nhà.
                var khung = _cot.Where(o => o.Loai is LoaiCot.Bien or LoaiCot.Giua).ToList();
                if (!khung.Any(o => o != c && Math.Abs(o.Y - c.Y) < 600)) cungY = khung.Select(o => o.X);
                if (!khung.Any(o => o != c && Math.Abs(o.X - c.X) < 600)) cungX = khung.Select(o => o.Y);
            }
            if (c.Loai == LoaiCot.VanPhong) { cungY = _cot.Where(o => Math.Abs(o.Y - c.Y) < 600).Select(o => o.X); cungX = _cot.Where(o => Math.Abs(o.X - c.X) < 600).Select(o => o.Y); }
            if (c.Loai == LoaiCot.VanPhong && _kt.VungVanPhong?.NgoaiXuong == true && _m.PhamViVanPhong is (double vx0, double vy0, double vx1, double vy1))
            {
                // Văn phòng ngoài xưởng: khối riêng, diện chịu tải chỉ trong lưới cột văn phòng.
                cungY = _cot.Where(o => o.Loai == LoaiCot.VanPhong && Math.Abs(o.Y - c.Y) < 600).Select(o => o.X);
                cungX = _cot.Where(o => o.Loai == LoaiCot.VanPhong && Math.Abs(o.X - c.X) < 600).Select(o => o.Y);
                L0 = vx0; L1 = vx1; B0 = vy0; B1 = vy1;
            }
            double tx = NuaKe(cungY, c.X, L0, L1), ty = NuaKe(cungX, c.Y, B0, B1);
            if (c.Loai == LoaiCot.Hoi) tx = Math.Min(tx, 3000);
            double dt = tx * ty / 1e6;
            double h = ZDinhCot(c) - _m.ZMatMong;
            double n = 0, m = 0;
            var phan = new List<string>();
            if (c.Loai != LoaiCot.VanPhong)
            {
                double q = Thep ? ts.MaiThep : ts.MaiBtct;
                double nm = q * dt + (!Thep ? _m.Keo.KgM * 9.81e-3 * 1.1 * ty / 1000 : 0);
                n += nm; phan.Add($"mái {So(nm, "0")}");
            }
            double nc = CotKetCau(c).KgM * 9.81e-3 * 1.1 * h / 1000;
            n += nc; phan.Add($"cột {So(nc, "0")}");
            if (c.Loai is LoaiCot.Bien or LoaiCot.Hoi)
            {
                double nt = ts.TuongBaoChe * 1.1 * (c.Loai == LoaiCot.Hoi ? tx : tx) / 1000 * h / 1000;
                n += nt; phan.Add($"tường {So(nt, "0")}");
            }
            if (TrongVanPhong(c.X, c.Y) && _m.SanVanPhong.Count > 0)
            {
                double ns = ts.SanVanPhong * dt * _m.SanVanPhong.Count;
                n += ns; phan.Add($"sàn VP {So(ns, "0")}");
            }
            if (_m.SanXuong.Count > 0 && c.Loai != LoaiCot.VanPhong)
            {
                // Sàn xưởng nhiều tầng: (bản + hoàn thiện + dầm thép) × 1,1 + hoạt tải × 1,2 trên diện chịu tải, mỗi sàn.
                double g = 25 * _m.SanXuongDay / 1000 + QuyTacNhieuTang.TinhTaiHoanThien + (Thep ? 0.6 : 1.5);
                double p = (_kt.NhieuTang?.HoatTaiSan ?? QuyTacNhieuTang.HoatTaiSan);
                if (_ct.LaNhaVanPhong)
                {
                    g += _ct.KhoiNha.NhieuTang?.TinhTaiThem ?? 0;
                    if (c.Loai is LoaiCot.Bien or LoaiCot.Hoi)
                    {
                        // Tường bao xây gạch đứng trên dầm từng tầng: chừng 4,6 kN/m² kể cả trát.
                        double nt = 4.6 * 1.1 * tx / 1000 * h / 1000;
                        n += nt; phan.Add($"tường xây {So(nt, "0")}");
                    }
                }
                double ns = (1.1 * g + 1.2 * p) * dt * _m.SanXuong.Count;
                n += ns; phan.Add($"{_ct.ChuTheoNha("sàn xưởng")} {So(ns, "0")}");
            }
            // Cầu trục
            var doc = TrucDoc;
            int jc = doc.FindIndex(t => t.Ten == c.TrucDoc);
            if (c.Loai is LoaiCot.Bien or LoaiCot.Giua)
            {
                var d = new List<(double D, double E)>();
                foreach (var ctr in _ct.CauTruc)
                {
                    if (ctr.Nhip < 1 || ctr.Nhip >= doc.Count) continue;
                    double? yr = jc == ctr.Nhip - 1 ? doc[jc].ToaDo + ctr.TimRayDenTruc : jc == ctr.Nhip ? doc[jc].ToaDo - ctr.TimRayDenTruc : null;
                    if (yr is double y) d.Add((ts.HeSoCauTruc * ts.PMax(ctr.SucNang) * ts.TongTungDoDahAnhHuong * ctr.SoLuong, Math.Abs(y - c.Y)));
                }
                if (d.Count > 0)
                {
                    double hs = d.Count > 1 ? 0.85 : 1;
                    double nd = d.Sum(x => x.D) * hs;
                    n += nd; phan.Add($"cầu trục {So(nd, "0")}");
                    m += d.Max(x => x.D * x.E / 1000);
                }
            }
            bool ngam = c.Loai is LoaiCot.Bien or LoaiCot.Giua ? _m.ChanCot == LienKetGoi.Ngam : c.Loai == LoaiCot.VanPhong;
            if (ngam && c.Loai != LoaiCot.VanPhong)
                m += ts.ApLucGioSoBo * ts.HeSoGio * tx / 1000 * Math.Pow(h / 1000, 2) / 2 * 0.5;
            if (!ngam) m = 0;
            dienGiai = $"N ≈ {So(n, "0")} kN ({string.Join(" + ", phan)}), M ≈ {So(m, "0")} kNm, diện chịu tải {So(tx / 1000, "0.#")} × {So(ty / 1000, "0.#")} m";
            return (n, m);
        }

        private ChanCotKc ChanCotThep(CotDinhVi c)
        {
            var q = _q.ChanCot;
            var td = CotKetCau(c).TdChan;
            bool ngam = c.Loai is LoaiCot.Bien or LoaiCot.Giua && _m.ChanCot == LienKetGoi.Ngam;
            bool xoay = c.Loai == LoaiCot.Hoi; // cột hồi: h theo phương X
            double h = td.H, b = td.B;
            double qMax = _ct.CauTruc.Select(x => x.SucNang).DefaultIfEmpty(0).Max();
            var k = new ChanCotKc
            {
                LienKet = ngam ? LienKetGoi.Ngam : LienKetGoi.Khop,
                BanDeDay = ngam ? q.DayBanDeNgam : q.DayBanDeKhop,
                SoBuLong = ngam ? (h > q.CotLonH ? q.SoBuLongNgamCotLon : q.SoBuLongNgam) : q.SoBuLongKhop,
                DuongKinh = ngam ? (qMax >= q.CauTrucLonTu ? q.DuongKinhNgamCauTrucLon : q.DuongKinhNgam) : q.DuongKinhKhop,
                CoSuonDe = ngam,
            };
            if (c.Loai == LoaiCot.Hoi) k.DuongKinh = Math.Min(k.DuongKinh, 20);
            k.ChieuDaiNeo = Tron(q.HeSoNeo * k.DuongKinh, 50);
            double dh = h + 2 * (ngam ? q.VuonH + 50 : q.VuonH * 0.5), db = b + 2 * q.VuonB;
            dh = Tron(dh, 10); db = Tron(db, 10);
            var bl = new List<(double U, double V)>(); // U theo b, V theo h
            if (ngam)
            {
                int moiPhia = k.SoBuLong / 2;
                double v = h / 2 + (dh - h) / 4;
                for (int i = 0; i < moiPhia; i++)
                {
                    double u = moiPhia == 1 ? 0 : -db / 2 + 45 + (db - 90) * i / (moiPhia - 1);
                    bl.Add((u, v)); bl.Add((u, -v));
                }
            }
            else
            {
                double u = Math.Min(60, b / 2 - 30), v = Math.Max(60, h / 2 - td.Tf - 50);
                bl.AddRange(new[] { (u, v), (-u, v), (u, -v), (-u, -v) });
            }
            k.BanDeX = xoay ? dh : db; k.BanDeY = xoay ? db : dh;
            k.BuLong = bl.Select(p => xoay ? (p.V, p.U) : (p.U, p.V)).ToList();
            k.Xoay = xoay;
            var kb = _kb.ChanCotThep?.FirstOrDefault(x => x.LoaiCot == c.Loai);
            if (kb != null) ApDungChanCot(k, kb, td);
            return k;
        }

        /// <summary>Chân cột đã tính (hoặc người dùng nhập) trong <c>ketCau.chanCotThep</c> thay giá trị cấu tạo.</summary>
        private static void ApDungChanCot(ChanCotKc k, ChanCotKhaiBao kb, TietDienKc td)
        {
            double b = kb.BanDeB ?? k.BanDeB, h = kb.BanDeH ?? k.BanDeH;
            k.BanDeX = k.Xoay ? h : b; k.BanDeY = k.Xoay ? b : h;
            k.BanDeDay = kb.BanDeDay ?? k.BanDeDay;
            k.DuongKinh = kb.DuongKinh ?? k.DuongKinh;
            k.ChieuDaiNeo = kb.ChieuDaiNeo ?? k.ChieuDaiNeo;
            int moiPhia = Math.Max(2, (kb.SoBuLong ?? k.SoBuLong) / 2);
            k.SoBuLong = 2 * moiPhia;
            double v = kb.BuLongCachTim ?? (k.CoSuonDe ? td.H / 2 + (h - td.H) / 4 : Math.Max(60, td.H / 2 - td.Tf - 50));
            double u0 = b / 2 - (kb.BuLongCachMep ?? 45);
            var bl = new List<(double U, double V)>();
            for (int i = 0; i < moiPhia; i++)
                foreach (int s in new[] { 1, -1 }) bl.Add((-u0 + 2 * u0 * i / (moiPhia - 1), s * v));
            k.BuLong = bl.Select(p => k.Xoay ? (p.V, p.U) : (p.U, p.V)).ToList();
            k.SuonDay = kb.SuonDay ?? k.SuonDay; k.SuonCao = kb.SuonCao ?? k.SuonCao; k.SoSuonBung = kb.SoSuonBung ?? 0;
            k.HanCanh = kb.HanCanh ?? k.HanCanh; k.HanSuon = kb.HanSuon ?? k.HanSuon;
            k.ChotRong = kb.ChotRong ?? 0; k.ChotCao = kb.ChotCao ?? 0; k.ChotDay = kb.ChotDay ?? 0;
            k.HeSoSuDung = kb.HeSoSuDung ?? 0; k.DaTinh = kb.HeSoSuDung > 0;
        }

        private void Mong()
        {
            var qm = _q.Mong;
            double R = _m.SucChiuTai, D = -_m.ZDayMong / 1000;
            double Rn = R - qm.GammaTrungBinh * D;
            // Nền yếu hoặc chọn cọc thì đài tựa lên cọc, R của nền không quyết định.
            bool toanCoc = _kb.LoaiMong == MoHinh.LoaiMong.Coc || _kb.LoaiMong == MoHinh.LoaiMong.TuDong && _m.Nen?.NenDungCoc == true;
            if (Rn <= 10 && toanCoc && _m.Nen != null) Rn = 10;
            else if (Rn <= 10) { _tb.Loi("ketCau.diaChat.sucChiuTai", $"Sức chịu tải R = {So(R)} kPa quá nhỏ so với trọng lượng đất + móng ở độ sâu {So(D)} m; dùng móng cọc (ketCau.loaiMong = \"Coc\")."); Rn = 10; }
            var coc = _m.CocDung;
            var ds = new List<YeuCauMong>();
            foreach (var c in _cot)
            {
                var (n, m) = TaiChanCot(c, out var dg);
                var y = new YeuCauMong { Cot = { c }, X = c.X, Y = CotKetCau(c).YChan, N = n, M = m, CanCu = dg };
                if (Thep && c.Loai != LoaiCot.VanPhong)
                {
                    y.Chan = ChanCotThep(c);
                    foreach (var ck in _m.Cot.Where(k => k.Cot == c)) ck.ChanCot = y.Chan;
                }
                double cx, cy;
                if (y.Chan != null) { cx = y.Chan.BanDeX + 2 * qm.CoMongThemThep; cy = y.Chan.BanDeY + 2 * qm.CoMongThemThep; }
                else { cx = c.KichThuocX + 2 * qm.CoMongThemBtct; cy = c.KichThuocY + 2 * qm.CoMongThemBtct; }
                y.CoBx = Tron(cx, 50); y.CoBy = Tron(cy, 50);
                var loai = c.Loai == LoaiCot.VanPhong ? (_kb.LoaiMongVanPhong ?? _kb.LoaiMong) : _kb.LoaiMong;
                y.Bang = loai == MoHinh.LoaiMong.Bang;
                KichThuocDon(y, Rn, R);
                bool nenYeu = R < qm.NguongCoc || _m.Nen?.NenDungCoc == true && _kb.DiaChat?.SucChiuTai == null, qua = Math.Max(y.Bx, y.By) > qm.CanhDonToiDa;
                if (loai == MoHinh.LoaiMong.Coc || (loai == MoHinh.LoaiMong.TuDong && (nenYeu || qua)))
                {
                    KichThuocCoc(y, coc);
                    if (loai == MoHinh.LoaiMong.TuDong) y.CanCu += nenYeu && _m.Nen?.NenDungCoc == true ? $"; {_m.Nen.LyDo} → cọc" : nenYeu ? $"; R = {So(R)} kPa < {So(qm.NguongCoc)} kPa → cọc" : $"; móng đơn cần cạnh > {So(qm.CanhDonToiDa)} mm → cọc";
                }
                ds.Add(y);
            }

            // Bản đế hai cột sát nhau (cột đôi khe nhiệt) không được chồng lên nhau
            var de = ds.Where(y => y.Chan != null).ToList();
            var cham = de.SelectMany((a, i) => de.Skip(i + 1).Where(b => Math.Abs(a.X - b.X) < (a.Chan!.BanDeX + b.Chan!.BanDeX) / 2 + 20 && Math.Abs(a.Y - b.Y) < (a.Chan.BanDeY + b.Chan.BanDeY) / 2 + 20).Select(b => (A: a.Cot[0], B: b.Cot[0]))).ToList();
            if (cham.Count > 0) _tb.CanhBao("ketCau.chanCotThep", $"Bản đế của {cham.Count} cặp cột cạnh nhau chạm hoặc chồng lên nhau (ví dụ cột trục {cham[0].A.TrucNgang}/{cham[0].A.TrucDoc}); tăng khoảng cách hai cột ở khe nhiệt hoặc làm chung một bản đế.");

            // Móng băng: các cột chọn băng nằm trên cùng một hàng Y (≥ 2 cột) gộp thành một dải
            var bang = ds.Where(y => y.Bang).GroupBy(y => Math.Round(y.Y)).Where(g => g.Count() >= 2).ToList();
            foreach (var g in bang)
            {
                var l = g.OrderBy(y => y.X).ToList();
                double xa = l[0].X - l[0].CoBx / 2 - 400, xb = l[l.Count - 1].X + l[l.Count - 1].CoBx / 2 + 400;
                double len = xb - xa, nTong = l.Sum(y => y.N);
                double w = Math.Max(qm.BangRongToiThieu, Tron(nTong / (len / 1000) / Rn * 1000, qm.LamTron));
                var y2 = new YeuCauMong
                {
                    Cot = l.SelectMany(y => y.Cot).ToList(), X = (xa + xb) / 2, Y = g.First().Y, N = nTong, Loai = LoaiMongDinhVi.Bang,
                    Bx = len, By = w, H = qm.BangCao, CoBx = l.Max(y => y.CoBx), CoBy = l.Max(y => y.CoBy),
                    CanCu = $"móng băng dưới {l.Count} cột, ΣN ≈ {So(nTong, "0")} kN, q = {So(nTong / (len / 1000), "0")} kN/m",
                };
                y2.PTb = nTong / (len / 1000 * w / 1000) + qm.GammaTrungBinh * D; y2.PMax = y2.PTb;
                foreach (var y in l) ds.Remove(y);
                ds.Add(y2);
            }
            foreach (var y in ds.Where(y => y.Bang && y.Loai != LoaiMongDinhVi.Bang)) { y.Loai = LoaiMongDinhVi.Don; }

            // Đài cọc đã thiết kế có thể rộng hơn sơ bộ (bản đế rộng → cổ móng rộng): hai đài cạnh nhau chạm nhau thì lấy bề rộng thật để ghép ở bước dưới.
            var dai = ds.Where(y => y.Loai == LoaiMongDinhVi.Coc && y.Cot.Count == 1).Select(y => (Y: y, That: KichThuocDaiThat(y))).ToList();
            var chamDai = new HashSet<YeuCauMong>();
            for (int i = 0; i < dai.Count; i++)
                for (int j = i + 1; j < dai.Count; j++)
                    if (Math.Abs(dai[i].Y.X - dai[j].Y.X) < (dai[i].That.Bx + dai[j].That.Bx) / 2 - 1 && Math.Abs(dai[i].Y.Y - dai[j].Y.Y) < (dai[i].That.By + dai[j].That.By) / 2 - 1)
                    { chamDai.Add(dai[i].Y); chamDai.Add(dai[j].Y); }
            foreach (var (y, that) in dai.Where(d => chamDai.Contains(d.Y))) (y.Bx, y.By) = that;

            // Móng chồng nhau (cột đôi khe nhiệt, cột sát nhau) → móng ghép
            bool gop = true;
            while (gop)
            {
                gop = false;
                for (int i = 0; i < ds.Count && !gop; i++)
                    for (int j = i + 1; j < ds.Count && !gop; j++)
                    {
                        var a = ds[i]; var b = ds[j];
                        if (a.Loai == LoaiMongDinhVi.Bang || b.Loai == LoaiMongDinhVi.Bang) continue;
                        bool cat = Math.Abs(a.X - b.X) < (a.Bx + b.Bx) / 2 + 100 && Math.Abs(a.Y - b.Y) < (a.By + b.By) / 2 + 100;
                        if (!cat) continue;
                        double x0 = Math.Min(a.X - a.Bx / 2, b.X - b.Bx / 2), x1 = Math.Max(a.X + a.Bx / 2, b.X + b.Bx / 2);
                        double y0 = Math.Min(a.Y - a.By / 2, b.Y - b.By / 2), y1 = Math.Max(a.Y + a.By / 2, b.Y + b.By / 2);
                        var g = new YeuCauMong
                        {
                            Cot = a.Cot.Concat(b.Cot).ToList(), N = a.N + b.N, M = a.M + b.M, Loai = a.Loai == LoaiMongDinhVi.Coc || b.Loai == LoaiMongDinhVi.Coc ? LoaiMongDinhVi.Coc : LoaiMongDinhVi.Don,
                            X = (x0 + x1) / 2, Y = (y0 + y1) / 2, Bx = Tron(x1 - x0, 100), By = Tron(y1 - y0, 100), H = Math.Max(a.H, b.H),
                            CoBx = Math.Max(a.CoBx, b.CoBx), CoBy = Math.Max(a.CoBy, b.CoBy), Chan = a.Chan ?? b.Chan, SoCoc = a.SoCoc + b.SoCoc,
                            CanCu = $"móng ghép {a.Cot.Count + b.Cot.Count} cột (móng riêng chồng nhau); ΣN ≈ {So(a.N + b.N, "0")} kN",
                        };
                        for (int lan = 0; lan < 100; lan++)
                        {
                            double A = g.Bx * g.By / 1e6;
                            g.PTb = g.N / A + qm.GammaTrungBinh * D; g.PMax = g.PTb + 6 * g.M / (g.Bx / 1000 * Math.Pow(g.By / 1000, 2));
                            if (g.Loai == LoaiMongDinhVi.Coc || (g.PTb <= R + 1e-6 && g.PMax <= 1.2 * R + 1e-6)) break;
                            g.Bx += qm.LamTron; g.By += qm.LamTron;
                        }
                        double vuonG = Math.Max((g.Bx - g.CoBx - (g.Cot.Max(c => c.X) - g.Cot.Min(c => c.X))) / 2, (g.By - g.CoBy - (g.Cot.Max(c => c.Y) - g.Cot.Min(c => c.Y))) / 2);
                        if (g.Loai == LoaiMongDinhVi.Don) g.H = Math.Max(g.H, Math.Max(qm.ChieuCaoToiThieu, Tron(vuonG / qm.TyLeVuonCao, 50)));
                        g.CanCu += $"; p_tb = {So(g.PTb, "0")} kPa";
                        ds.RemoveAt(j); ds.RemoveAt(i); ds.Add(g);
                        gop = true;
                    }
            }

            // Phân loại: cùng loại, cùng loại cột, cùng chân cột, cùng hình dạng ghép → lấy bao (lớn nhất) cho cả nhóm.
            string Khoa(YeuCauMong y) => $"{y.Loai}|{y.Cot.Any(c => TrongVanPhong(c.X, c.Y))}|{string.Join(",", y.Cot.Select(c => c.Loai).OrderBy(l => l))}|{y.Chan?.MoTa}|{y.Cot.Count}|{(y.Loai == LoaiMongDinhVi.Bang ? Math.Round(y.Bx) : 0)}|{Math.Round(y.Cot.Count > 1 ? y.Cot.Max(c => c.X) - y.Cot.Min(c => c.X) : 0)}|{Math.Round(y.Cot.Count > 1 ? y.Cot.Max(c => c.Y) - y.Cot.Min(c => c.Y) : 0)}";
            // Kích thước tiết diện cột kết cấu theo X, Y (cột hồi đặt xoay: h theo X)
            (double X, double Y) KichThuocCot(CotDinhVi c)
            {
                var ck = _m.Cot.FirstOrDefault(k => k.Cot == c);
                if (ck == null) return (c.KichThuocX, c.KichThuocY);
                return c.Loai == LoaiCot.Hoi ? (ck.TietDien.H, ck.TietDien.B) : (ck.TdChan.B, ck.TdChan.H);
            }
            int dDon = 0, dCoc = 0, dBang = 0;
            foreach (var g in ds.GroupBy(Khoa).OrderBy(g => g.First().Loai).ThenByDescending(g => g.Max(y => y.N)))
            {
                var l = g.ToList();
                var mau = l.OrderByDescending(y => y.Bx * y.By).First();
                var t = new LoaiMongKc
                {
                    Loai = mau.Loai, Bx = l.Max(y => y.Bx), By = l.Max(y => y.By), H = l.Max(y => y.H), CoBx = l.Max(y => y.CoBx), CoBy = l.Max(y => y.CoBy),
                    ZDay = _m.ZDayMong, ZMat = _m.ZMatMong, ChanCot = mau.Chan, NTinhToan = l.Max(y => y.N), MTinhToan = l.Max(y => y.M),
                    ApLucTb = l.Max(y => y.PTb), ApLucMax = l.Max(y => y.PMax), CanCu = l.OrderByDescending(y => y.N).First().CanCu, SoLuong = l.Count,
                    CotBx = mau.Cot.Max(c => KichThuocCot(c).X), CotBy = mau.Cot.Max(c => KichThuocCot(c).Y),
                };
                t.Ma = t.Loai switch { LoaiMongDinhVi.Coc => $"ĐC{++dCoc}", LoaiMongDinhVi.Bang => $"MB{++dBang}", _ => $"M{++dDon}" };
                t.CotTren = mau.Cot.Select(c => (Math.Round(c.X - mau.X), Math.Round(CotKetCau(c).YChan - mau.Y))).ToList();
                if (t.Loai == LoaiMongDinhVi.Coc)
                {
                    t.CocTron = coc.Tron; t.CanhCoc = coc.Canh; t.DaiCoc = coc.ChieuDai;
                    int so = l.Max(y => y.SoCoc);
                    var (bx, by, ds2) = BoTriCoc(so, coc.Canh, t.CotTren);
                    t.Bx = Math.Max(Math.Max(t.Bx, bx), Tron(t.CoBx + 200, 50)); t.By = Math.Max(Math.Max(t.By, by), Tron(t.CoBy + 200, 50)); t.Coc = ds2; t.H = Math.Max(t.H, qm.DaiCocCao);
                }
                if (t.Loai == LoaiMongDinhVi.Bang) { t.SuonB = Math.Max(qm.BangSuonB, t.CoBy); t.SuonH = qm.BangSuonH; }
                var loaiSoBo = t.Loai;
                ApDungMongKhaiBao(t, l.SelectMany(y => y.Cot).ToList(), coc);
                if (t.Loai != loaiSoBo)
                {
                    // Thiết kế đổi loại móng (vd sơ bộ đài cọc → móng đơn): đổi mã theo loại mới, bỏ cọc của phương án sơ bộ.
                    t.Ma = t.Loai switch { LoaiMongDinhVi.Coc => $"ĐC{++dCoc}", LoaiMongDinhVi.Bang => $"MB{++dBang}", _ => $"M{++dDon}" };
                    if (t.Loai != LoaiMongDinhVi.Coc) t.Coc = new List<(double X, double Y)>();
                }
                if (t.ZDay + t.H > t.ZMat - 100)
                    _tb.CanhBao("ketCau.diaChat.chieuSauChonMong", $"Móng {t.Ma} cao {t.H:0} mm, đáy {CaoDo(t.ZDay)}: mặt móng chạm cổ móng {CaoDo(t.ZMat)}; tăng chiều sâu chôn móng.");
                // Hai nhóm sơ bộ khác nhau nhưng thiết kế ra cùng một móng: gộp thành một loại.
                var trung = !t.DaThietKe ? null : _m.LoaiMong.FirstOrDefault(k => k.DaThietKe && k.Loai == t.Loai && (k.Bx, k.By, k.H, k.CoBx, k.CoBy, k.CotBx, k.CotBy) == (t.Bx, t.By, t.H, t.CoBx, t.CoBy, t.CotBx, t.CotBy)
                    && k.CanCu == t.CanCu && k.CotTren.SequenceEqual(t.CotTren) && k.Coc.Count == t.Coc.Count);
                if (trung != null)
                {
                    trung.SoLuong += t.SoLuong;
                    if (t.Loai == LoaiMongDinhVi.Coc) dCoc--; else if (t.Loai == LoaiMongDinhVi.Bang) dBang--; else dDon--;
                    t = trung;
                }
                else _m.LoaiMong.Add(t);
                foreach (var y in l)
                    _m.Mong.Add(new MongDinhVi
                    {
                        Ma = t.Ma, X = y.X, Y = y.Y, LoaiCot = y.Cot[0].Loai, Xoay = false,
                        ViTri = string.Join(" + ", y.Cot.Select(c => c.ViTri).Distinct()),
                    });
            }

            // Giằng móng: dọc theo các trục dọc chính và hai trục đầu hồi, nối tim cột liền nhau
            int sg = 0;
            foreach (var t in TrucDoc)
            {
                var hang = _cot.Where(c => c.TrucDoc == t.Ten && c.Loai != LoaiCot.VanPhong).OrderBy(c => c.X).ToList();
                for (int i = 0; i + 1 < hang.Count; i++)
                {
                    if (hang[i + 1].X - hang[i].X < 1500) continue;
                    _m.GiangMong.Add(new DamKc { Ma = "DGM", X0 = hang[i].X, Y0 = CotKetCau(hang[i]).YChan, X1 = hang[i + 1].X, Y1 = CotKetCau(hang[i + 1]).YChan, ZTren = _q.Mong.CaoDoDinhGiangMong, TietDien = _m.GiangMongTd });
                    sg++;
                }
            }
            foreach (var t in new[] { TrucNgang[0], TrucNgang[TrucNgang.Count - 1] })
            {
                var hang = _cot.Where(c => (c.TrucNgang == t.Ten || Math.Abs(c.X - t.ToaDo) < 600) && c.Loai != LoaiCot.VanPhong).Select(c => CotKetCau(c).YChan).Distinct().OrderBy(y => y).ToList();
                for (int i = 0; i + 1 < hang.Count; i++)
                    _m.GiangMong.Add(new DamKc { Ma = "DGM", X0 = t.ToaDo, Y0 = hang[i], X1 = t.ToaDo, Y1 = hang[i + 1], ZTren = _q.Mong.CaoDoDinhGiangMong, TietDien = _m.GiangMongTd });
            }
        }

        /// <summary>Kích thước đài một cột sẽ dùng trên bản vẽ: khai báo / thiết kế trong <c>ketCau.mong</c> theo loại cột, không có thì sơ bộ (không nhỏ hơn cổ móng + 200).</summary>
        private (double Bx, double By) KichThuocDaiThat(YeuCauMong y)
        {
            var c = y.Cot[0];
            var m = _kb.Mong?.FirstOrDefault(k => string.IsNullOrWhiteSpace(k.Ma) && k.LoaiCot == c.Loai && (k.TrucDoc == null || k.TrucDoc == c.TrucDoc));
            return (m?.Bx > 0 ? m.Bx.Value : Math.Max(y.Bx, Tron(y.CoBx + 200, 50)), m?.By > 0 ? m.By.Value : Math.Max(y.By, Tron(y.CoBy + 200, 50)));
        }

        /// <summary>Móng đã thiết kế trong <c>ketCau.mong</c> thay kích thước sơ bộ (khớp theo mã, hoặc loại cột [+ trục dọc]).</summary>
        private void ApDungMongKhaiBao(LoaiMongKc t, List<CotDinhVi> cot, CocKhaiBao coc)
        {
            var ds = _kb.Mong;
            if (ds == null || ds.Count == 0) return;
            int i = ds.FindIndex(m => !string.IsNullOrWhiteSpace(m.Ma) && string.Equals(m.Ma!.Trim(), t.Ma, StringComparison.OrdinalIgnoreCase));
            if (i < 0) i = ds.FindIndex(m => string.IsNullOrWhiteSpace(m.Ma) && m.LoaiCot is LoaiCot lc && cot.Any(c => c.Loai == lc && (m.TrucDoc == null || c.TrucDoc == m.TrucDoc)));
            if (i < 0) return;
            var m = ds[i];
            // Móng / đài ghép nhiều cột (cột đôi khe nhiệt): kết quả thiết kế là cho MỘT cột – không lấy kích thước;
            // đài cọc nhân số cọc theo số cột (thiên an toàn), móng đơn giữ kích thước sơ bộ của móng ghép.
            if (t.CotTren.Count > 1 && string.IsNullOrWhiteSpace(m.Ma))
            {
                if (t.Loai == LoaiMongDinhVi.Coc && m.SoCoc > 0)
                {
                    int nGhep = m.SoCoc.Value * t.CotTren.Count;
                    var (bx2, by2, dsCoc2) = BoTriCoc(nGhep, coc.Canh, t.CotTren, m.KhoangCachCoc);
                    t.CocTron = coc.Tron; t.CanhCoc = coc.Canh; t.DaiCoc = coc.ChieuDai; t.Coc = dsCoc2;
                    t.Bx = Math.Max(t.Bx, bx2); t.By = Math.Max(t.By, by2);
                    if (m.H > 0) t.H = Math.Max(t.H, m.H.Value);
                    t.CanCu = $"đài ghép {t.CotTren.Count} cột: {m.SoCoc} cọc/cột theo thiết kế (ketCau.mong[{i}]) × {t.CotTren.Count} = {nGhep} cọc{(dsCoc2.Count != nGhep ? $", xếp hàng đều thành {dsCoc2.Count} cọc" : "")} – kỹ sư kiểm tra đài ghép";
                    t.DaThietKe = true;
                }
                else if (_ct.LaNhaVanPhong && t.Loai == LoaiMongDinhVi.Don && m.Bx > 0 && m.By > 0)
                {
                    // Hai cột hai bên hành lang luôn chung móng: diện tích đáy không nhỏ hơn tổng các móng đơn đã thiết kế theo phản lực khung.
                    double can = m.Bx.Value * m.By.Value * t.CotTren.Count;
                    t.Bx = Math.Max(t.Bx, Tron(can / t.By, 100));
                    if (t.Bx * t.By < can - 1) t.Bx += 100;
                    if (m.H > 0) t.H = Math.Max(t.H, m.H.Value);
                    t.CanCu += $"; đáy móng ghép ≥ {t.CotTren.Count} × ({m.Bx:0}×{m.By:0}) theo thiết kế một cột (ketCau.mong[{i}])";
                }
                else t.CanCu += $"; móng ghép {t.CotTren.Count} cột giữ kích thước sơ bộ (thiết kế ketCau.mong[{i}] cho một cột)";
                return;
            }
            if (m.Loai is LoaiMong lm && lm != LoaiMong.TuDong)
                t.Loai = lm switch { LoaiMong.Coc => LoaiMongDinhVi.Coc, LoaiMong.Bang => LoaiMongDinhVi.Bang, _ => LoaiMongDinhVi.Don };
            if (m.Bx > 0) t.Bx = m.Bx.Value;
            if (m.By > 0) t.By = m.By.Value;
            if (m.H > 0) t.H = m.H.Value;
            if (m.CoBx > 0) t.CoBx = m.CoBx.Value;
            if (m.CoBy > 0) t.CoBy = m.CoBy.Value;
            if (t.Loai == LoaiMongDinhVi.Coc && m.SoCoc > 0)
            {
                t.CocTron = coc.Tron; t.CanhCoc = coc.Canh; t.DaiCoc = coc.ChieuDai;
                var (bx, by, dsCoc) = BoTriCoc(m.SoCoc.Value, coc.Canh, t.CotTren, m.KhoangCachCoc);
                t.Coc = LuoiCocTheoDai(m.SoCoc.Value, m.Bx ?? 0, m.By ?? 0, coc.Canh, m.KhoangCachCoc) ?? dsCoc;
                if (!(m.Bx > 0)) t.Bx = Math.Max(t.Bx, bx);
                if (!(m.By > 0)) t.By = Math.Max(t.By, by);
            }
            t.ThepKhaiBaoX = m.ThepX is { Phi: > 0, Buoc: > 0 } tx ? (tx.Phi, tx.Buoc) : null;
            t.ThepKhaiBaoY = m.ThepY is { Phi: > 0, Buoc: > 0 } ty ? (ty.Phi, ty.Buoc) : null;
            if (m.NTinhToan is double n) t.NTinhToan = n;
            if (m.MTinhToan is double mm) t.MTinhToan = mm;
            if (m.ApLucTb is double ptb) t.ApLucTb = ptb;
            if (m.ApLucMax is double pmax) t.ApLucMax = pmax;
            if (m.PCocMax is double pc) t.PCocMax = pc;
            if (m.HeSoSuDung is double hs) t.HeSoSuDung = hs;
            t.CanCu = $"thiết kế (ketCau.mong[{i}])";
            t.DaThietKe = true;
        }

        private void KichThuocDon(YeuCauMong y, double Rn, double R)
        {
            var qm = _q.Mong;
            double D = -_m.ZDayMong / 1000;
            double ty = y.M > 0 ? qm.TyLeLBNgam : 1;
            double b = Math.Max(qm.CanhToiThieu, Math.Max(y.CoBx, y.CoBy / ty) + 400);
            b = Tron(b, qm.LamTron);
            for (int i = 0; i < 200; i++, b += qm.LamTron)
            {
                double l = Tron(Math.Max(b * ty, y.CoBy + 400), qm.LamTron);
                double A = b * l / 1e6;
                double ptb = y.N / A + qm.GammaTrungBinh * D;
                double pmax = ptb + 6 * y.M / (b / 1000 * Math.Pow(l / 1000, 2));
                if (ptb <= R + 1e-6 && pmax <= 1.2 * R + 1e-6) { y.Bx = b; y.By = l; y.PTb = ptb; y.PMax = pmax; break; }
                y.Bx = b; y.By = l; y.PTb = ptb; y.PMax = pmax;
            }
            double vuon = Math.Max((y.Bx - y.CoBx) / 2, (y.By - y.CoBy) / 2);
            y.H = Math.Max(qm.ChieuCaoToiThieu, Tron(vuon / qm.TyLeVuonCao, 50));
            y.Loai = LoaiMongDinhVi.Don;
            y.CanCu += $"; p_tb = {So(y.PTb, "0")} ≤ R = {So(R, "0")} kPa" + (y.M > 0 ? $", p_max = {So(y.PMax, "0")} ≤ 1,2R" : "");
        }

        private void KichThuocCoc(YeuCauMong y, CocKhaiBao coc)
        {
            var qm = _q.Mong;
            double s = qm.HeSoKhoangCachCoc * coc.Canh;
            int min = y.M > 0 ? qm.SoCocToiThieuNgam : qm.SoCocToiThieuKhop;
            int n = (int)Math.Ceiling(1.2 * y.N / coc.SucChiuTai + (y.M > 0 ? y.M / (s / 1000) / coc.SucChiuTai : 0));
            y.SoCoc = Math.Max(min, n);
            var (bx, by, _) = BoTriCoc(y.SoCoc, coc.Canh, new List<(double, double)> { (0, 0) });
            y.Loai = LoaiMongDinhVi.Coc; y.Bx = bx; y.By = by; y.H = qm.DaiCocCao;
            y.CanCu += $"; {CocKhaiBao.TenDu(coc.Loai, coc.Canh)} dài {So(coc.ChieuDai / 1000, "0.#")} m, [P] = {So(coc.SucChiuTai, "0")} kN: n = 1,2N/[P]{(y.M > 0 ? " + M/(s·[P])" : "")} = {n} → {y.SoCoc} cọc";
        }

        /// <summary>Lưới cọc đúng như bộ tính móng đã chọn: suy số hàng, số cột từ kích thước đài đã thiết kế; null nếu không khớp số cọc.</summary>
        private List<(double X, double Y)>? LuoiCocTheoDai(int n, double bx, double by, double d, double? cachY)
        {
            double s = _q.Mong.HeSoKhoangCachCoc * d, sy = cachY > 0 ? cachY.Value : s, e = _q.Mong.HeSoMepDai * d;
            int nx = (int)Math.Round((bx - 2 * e) / s) + 1, ny = (int)Math.Round((by - 2 * e) / sy) + 1;
            if (nx < 1 || ny < 1 || nx * ny != n) return null;
            var ds = new List<(double, double)>();
            for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) ds.Add(((i - (nx - 1) / 2.0) * s, (j - (ny - 1) / 2.0) * sy));
            return ds;
        }

        /// <summary>Sơ đồ cọc trong đài: 2 (theo Y), 3–4 (2×2), 5–6 (2×3), 7–9 (3×3), lớn hơn (3×4 …); đài ghép nhiều cột: lặp sơ đồ theo X.</summary>
        public (double Bx, double By, List<(double X, double Y)> Coc) BoTriCoc(int n, double d, List<(double X, double Y)> cot, double? cachY = null)
        {
            var qm = _q.Mong;
            double s = qm.HeSoKhoangCachCoc * d, sy = cachY > 0 ? cachY.Value : s, e = qm.HeSoMepDai * d;
            int nx, ny;
            if (n <= 2) { nx = 1; ny = 2; }
            else if (n <= 4) { nx = 2; ny = 2; }
            else if (n <= 6) { nx = 2; ny = 3; }
            else if (n <= 9) { nx = 3; ny = 3; }
            else { nx = 3; ny = (int)Math.Ceiling(n / 3.0); }
            double cx0 = cot.Min(c => c.X), cx1 = cot.Max(c => c.X);
            if (cot.Count > 1) nx = Math.Max(nx, (int)Math.Ceiling((cx1 - cx0) / s) + 1);
            var ds = new List<(double, double)>();
            double xa = (cx0 + cx1) / 2 - (nx - 1) * s / 2, ya = -(ny - 1) * sy / 2;
            for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) ds.Add((xa + i * s, ya + j * sy));
            return ((nx - 1) * s + 2 * e, (ny - 1) * sy + 2 * e, ds);
        }
    }
}
