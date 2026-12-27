using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.KetCau
{
    public sealed partial class DungKetCau
    {
        // ───────────────────────────── xưởng nhiều tầng ─────────────────────────────

        /// <summary>Cao độ tim dầm sàn chính tầng có mặt sàn z.</summary>
        private double ZTimDamChinh(double zSan) => zSan - _m.SanXuongDay - _m.DamChinhSan.H / 2;

        private void NhieuTang()
        {
            var nt = _ct.KhoiNha.LaNhieuTang ? _ct.KhoiNha.NhieuTang : null;
            var kt = _kt.NhieuTang;
            if (nt == null || kt == null) return;
            var kb = _kb.SanXuong;
            _m.SanXuongDay = kb?.DaySan ?? kt.DaySan;
            _m.DamSanCung = nt.DamLienKetCung ?? true;
            foreach (var s in kt.San) _m.SanXuong.Add((s.Tang, s.Z));

            // Tiết diện sơ bộ: theo nhịp lớn nhất (dầm chính) và bước cột lớn nhất (dầm phụ).
            var doc = TrucDoc; var ngang = TrucNgang;
            double lChinh = doc.Zip(doc.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(6000).Max();
            double lPhu = ngang.Zip(ngang.Skip(1), (a, b) => b.ToaDo - a.ToaDo).DefaultIfEmpty(6000).Max();
            string ng = QuyTacNhieuTang.NguonTietDienDam;
            // Cùng công thức với bản vẽ kiến trúc (QuyTacNhieuTang.TietDienDamSan) để hai bộ khớp nhau.
            var (h1, b1, h2, b2) = QuyTacNhieuTang.TietDienDamSan(Thep, lChinh, lPhu, kb);
            if (Thep)
            {
                _m.DamChinhSan = ThepI(h1, b1, kb?.DamChinh, ng);
                _m.DamPhuSan = ThepI(h2, b2, kb?.DamPhu, ng);
            }
            else
            {
                _m.DamChinhSan = Btct(b1, h1, kb?.DamChinh?.H > 0 ? "người dùng nhập" : ng);
                _m.DamPhuSan = Btct(b2, h2, kb?.DamPhu?.H > 0 ? "người dùng nhập" : ng);
            }

            // 1. Dầm chính trong mỗi khung ngang: tách cột tại cao độ tim dầm, thêm thanh dầm giữa các cột.
            foreach (var k in _m.KhungNgang)
            {
                var cotThanh = k.Thanh.Where(t => t.Loai is LoaiThanhKhung.Cot or LoaiThanhKhung.CotHoi).GroupBy(t => t.ViTri).ToList();
                // Nhãn gối: trục dọc với cột khung, H1, H2… với cột hồi (đỡ dầm sàn đầu hồi).
                var nhan = new Dictionary<string, string>();
                int soHoi = 0;
                foreach (var g in cotThanh.OrderBy(g => k.TimNut(g.First().NutDau).Y)) nhan[g.Key] = g.First().Loai == LoaiThanhKhung.CotHoi ? "H" + (++soHoi) : g.Key;
                int so = k.Nut.Count == 0 ? 0 : k.Nut.Max(n => n.So);
                NutKhung NutMoi(double y, double z, string mt)
                {
                    var n0 = k.Nut.FirstOrDefault(p => Math.Abs(p.Y - y) < 1 && Math.Abs(p.Z - z) < 1);
                    if (n0 != null) return n0;
                    var nn = new NutKhung { So = ++so, Y = Math.Round(y, 1), Z = Math.Round(z, 1), MoTa = mt };
                    k.Nut.Add(nn); return nn;
                }
                var nutSan = new Dictionary<(string Truc, int Tang), NutKhung>();
                foreach (var g in cotThanh)
                {
                    var ds = g.OrderBy(t => k.TimNut(t.NutDau).Z).ToList();
                    foreach (var (tang, zs) in _m.SanXuong)
                    {
                        double z = Math.Round(ZTimDamChinh(zs), 1);
                        var t = ds.FirstOrDefault(x => k.TimNut(x.NutDau).Z < z - 1 && k.TimNut(x.NutCuoi).Z > z + 1);
                        if (t == null) { var co = ds.Select(x => k.TimNut(x.NutCuoi)).FirstOrDefault(n => Math.Abs(n.Z - z) < 1); if (co != null) nutSan[(g.Key, tang)] = co; continue; }
                        var nm = NutMoi(k.TimNut(t.NutDau).Y, z, $"dầm sàn tầng {tang} – cột {g.Key}");
                        var t2 = new ThanhKhung { Loai = t.Loai, KhopCuoi = t.KhopCuoi, NutDau = nm.So, NutCuoi = t.NutCuoi, TietDienDau = t.TietDienDau, TietDienCuoi = t.TietDienCuoi, ViTri = t.ViTri };
                        t.NutCuoi = nm.So; t.KhopCuoi = false;
                        k.Thanh.Insert(k.Thanh.IndexOf(t) + 1, t2);
                        ds.Insert(ds.IndexOf(t) + 1, t2);
                        nutSan[(g.Key, tang)] = nm;
                    }
                    if (ds[0].Loai == LoaiThanhKhung.Cot) for (int i = 0; i < ds.Count; i++) ds[i].Ma = ds.Count > 1 ? $"C-{g.Key}-{i + 1}" : $"C-{g.Key}";
                    else { string goc = ds[0].Ma.Split('/')[0]; for (int i = 0; i < ds.Count; i++) ds[i].Ma = ds.Count > 1 ? $"{goc}/{i + 1}" : goc; }
                }
                var thuTuCot = cotThanh.Select(g => (Truc: g.Key, Ten: nhan[g.Key], Y: k.TimNut(g.First().NutDau).Y)).OrderBy(x => x.Y).ToList();
                foreach (var (tang, zs) in _m.SanXuong)
                    for (int i = 0; i + 1 < thuTuCot.Count; i++)
                    {
                        if (!nutSan.TryGetValue((thuTuCot[i].Truc, tang), out var na) || !nutSan.TryGetValue((thuTuCot[i + 1].Truc, tang), out var nb)) continue;
                        k.Thanh.Add(new ThanhKhung
                        {
                            Ma = $"DS{tang}-{thuTuCot[i].Ten}{thuTuCot[i + 1].Ten}", Loai = LoaiThanhKhung.DamSan, NutDau = na.So, NutCuoi = nb.So,
                            TietDienDau = _m.DamChinhSan, TietDienCuoi = _m.DamChinhSan, KhopDau = !_m.DamSanCung, KhopCuoi = !_m.DamSanCung,
                            ViTri = $"{thuTuCot[i].Ten}-{thuTuCot[i + 1].Ten}",
                        });
                        double zTren = zs - _m.SanXuongDay;
                        _m.DamSanChinh.Add(new DamKc { Ma = $"DC{tang}-{k.Truc}-{thuTuCot[i].Ten}{thuTuCot[i + 1].Ten}", X0 = k.X, Y0 = na.Y, X1 = k.X, Y1 = nb.Y, ZTren = zTren, TietDien = _m.DamChinhSan, Tang = tang });
                    }
            }

            // 2. Dầm phụ dọc nhà: trên mọi trục dọc (dầm dọc nối cột) và chia đều trong nhịp với khoảng cách ≤ bước dầm phụ; bỏ đoạn trong lỗ sàn.
            double buoc = nt.BuocDamPhu ?? QuyTacNhieuTang.BuocDamPhu;
            var ys = new List<double>();
            for (int j = 0; j + 1 < doc.Count; j++)
            {
                double a = doc[j].ToaDo, b = doc[j + 1].ToaDo;
                int n = Math.Max(1, (int)Math.Ceiling((b - a) / buoc - 1e-9));
                for (int i = 0; i <= n; i++) ys.Add(Math.Round(a + (b - a) * i / n));
            }
            ys = ys.Distinct().OrderBy(y => y).ToList();
            double TrucGan(double y) => doc.Select(t => t.ToaDo).OrderBy(t => Math.Abs(t - y)).First();
            var xs = _m.KhungNgang.Select(k => k.X).OrderBy(x => x).ToList();
            foreach (var s in kt.San)
            {
                int so = 0;
                double zTren = s.Z - _m.SanXuongDay;
                foreach (var y in ys)
                    for (int i = 0; i + 1 < xs.Count; i++)
                    {
                        if (xs[i + 1] - xs[i] < 1500) continue; // khe nhiệt
                        double xm = (xs[i] + xs[i + 1]) / 2;
                        if (_ct.LaNhaVanPhong)
                        {
                            // Dầm phụ gặp lỗ thang thì dừng ở dầm ngang mép lỗ.
                            double a = xs[i], b = xs[i + 1];
                            foreach (var l in s.Lo.Where(l => l.X0 < b - 1 && l.X1 > a + 1 && y > l.Y0 + 1 && y < l.Y1 - 1))
                                if (l.X0 <= a + 1) a = Math.Max(a, l.X1 - QuyTacNhieuTang.DayVachThang / 2); else b = Math.Min(b, l.X0 + QuyTacNhieuTang.DayVachThang / 2);
                            if (b - a > 300) _m.DamSanPhu.Add(new DamKc { Ma = $"DP{s.Tang}-{++so}", X0 = a, Y0 = y, X1 = b, Y1 = y, ZTren = zTren, TietDien = _m.DamPhuSan, Tang = s.Tang });
                            continue;
                        }
                        if (s.Lo.Any(l => xm > l.X0 && xm < l.X1 && y > l.Y0 + 1 && y < l.Y1 - 1)) continue;
                        _m.DamSanPhu.Add(new DamKc { Ma = $"DP{s.Tang}-{++so}", X0 = xs[i], Y0 = y, X1 = xs[i + 1], Y1 = y, ZTren = zTren, TietDien = _m.DamPhuSan, Tang = s.Tang });
                    }
                // Dầm ngang đỡ mép lỗ thang, nằm dưới vách buồng thang, gác lên dầm trục hành lang và dầm trục ngoài.
                if (_ct.LaNhaVanPhong)
                    foreach (var l in s.Lo)
                        foreach (double x in new[] { l.X0 + QuyTacNhieuTang.DayVachThang / 2, l.X1 - QuyTacNhieuTang.DayVachThang / 2 })
                            if (xs.All(v => Math.Abs(v - x) > 300) && x > xs[0] && x < xs[xs.Count - 1])
                                _m.DamSanPhu.Add(new DamKc { Ma = $"DP{s.Tang}-{++so}", X0 = x, Y0 = TrucGan(l.Y0), X1 = x, Y1 = TrucGan(l.Y1), ZTren = zTren, TietDien = _m.DamPhuSan, Tang = s.Tang });
                // Ô sàn (trừ lỗ): chia lưới theo mép lỗ.
                var gx = new List<double> { s.X0, s.X1 }; var gy = new List<double> { s.Y0, s.Y1 };
                foreach (var l in s.Lo) { gx.Add(l.X0); gx.Add(l.X1); gy.Add(l.Y0); gy.Add(l.Y1); }
                gx = gx.Where(v => v >= s.X0 && v <= s.X1).Distinct().OrderBy(v => v).ToList();
                gy = gy.Where(v => v >= s.Y0 && v <= s.Y1).Distinct().OrderBy(v => v).ToList();
                for (int i = 0; i + 1 < gx.Count; i++)
                    for (int j = 0; j + 1 < gy.Count; j++)
                    {
                        double cx = (gx[i] + gx[i + 1]) / 2, cy = (gy[j] + gy[j + 1]) / 2;
                        if (s.Lo.Any(l => cx > l.X0 && cx < l.X1 && cy > l.Y0 && cy < l.Y1)) continue;
                        _m.OSanXuong.Add((s.Tang, s.Z, gx[i], gy[j], gx[i + 1], gy[j + 1]));
                    }
            }
            _m.BeTongSanXuong = _m.OSanXuong.Sum(o => (o.X1 - o.X0) * (o.Y1 - o.Y0)) * _m.SanXuongDay / 1e9;
            if (!Thep) _m.BeTongSanXuong += (_m.DamSanChinh.Sum(d => d.ChieuDai) * _m.DamChinhSan.B * (_m.DamChinhSan.H - _m.SanXuongDay) + _m.DamSanPhu.Sum(d => d.ChieuDai) * _m.DamPhuSan.B * (_m.DamPhuSan.H - _m.SanXuongDay)) / 1e9;

            Dat(true, $"{_ct.ChuTheoNha("Sàn tầng xưởng")} ({kt.San.Count} sàn: {string.Join(", ", _m.SanXuong.Select(s => $"tầng {s.Tang} {CaoDo(s.Z)}"))}): bản {(nt.LoaiSan == LoaiSanXuong.SanLienHopDeck ? "liên hợp tôn sàn + BTCT" : "BTCT")} dày {_m.SanXuongDay:0}, " +
                $"dầm chính {_m.DamChinhSan.Ten} (nhịp {So(lChinh / 1000)} m, {(_m.DamSanCung ? "liên kết cứng với cột" : "gác khớp")}), dầm phụ {_m.DamPhuSan.Ten} cách ≤ {So(buoc / 1000)} m; {_m.DamSanChinh.Count} dầm chính, {_m.DamSanPhu.Count} dầm phụ; ô sàn trừ {kt.Buong.Count} lỗ buồng thang.");
            double zDinh = ZDinhCotTang(nt);
            if (zDinh > 0) Dat(true, $"Tầng {nt.SoTang}: sàn {CaoDo(nt.CaoDoSan(nt.SoTang))} → đỉnh cột {CaoDo(_ct.KhoiNha.CaoDoDinhCot)}; thông thuỷ dưới dầm sàn tầng 2 = {So((nt.CaoDoSan(2) - _m.SanXuongDay - _m.DamChinhSan.H) / 1000, "0.00")} m.");

            DocXe(kt);
        }

        private double ZDinhCotTang(NhieuTangKhaiBao nt) => _ct.KhoiNha.CaoDoDinhCot - nt.CaoDoSan(nt.SoTang);

        private void DocXe(NhieuTangDinhVi kt)
        {
            var d = kt.DocXe;
            if (d == null) return;
            var kb = _kb.SanXuong;
            _m.DayBanDoc = kb?.DayBanDoc ?? d.DayBan;
            double zMax = d.Doan.Max(x => Math.Max(x.Z0, x.Z1));
            double c = zMax > 9000 ? 500 : 400;
            _m.TdCotDoc = Btct(kb?.CotDoc?.B > 0 ? kb.CotDoc.B : c, kb?.CotDoc?.H > 0 ? kb.CotDoc.H : c, kb?.CotDoc != null ? "người dùng nhập" : "sơ bộ cột dốc xe (cao ≤ 9 m: 400×400, cao hơn: 500×500)");
            double buocMax = d.KhungDo.Zip(d.KhungDo.Skip(1), (a, b) => b - a).DefaultIfEmpty(6000).Max();
            double h = Math.Max(600, Tron(buocMax / 12, 50));
            _m.TdDamDoc = Btct(kb?.DamDoc?.B > 0 ? kb.DamDoc.B : 300, kb?.DamDoc?.H > 0 ? kb.DamDoc.H : h, kb?.DamDoc != null ? "người dùng nhập" : $"sơ bộ dầm dốc xe h = L/12 (L = {So(buocMax / 1000)} m)");
            double yc0 = d.Y0 + _m.TdCotDoc.B / 2, yc1 = d.Y1 - _m.TdCotDoc.B / 2;
            int so = 0;
            foreach (var x in d.KhungDo)
            {
                double zb = d.ZTai(x) - _m.DayBanDoc;
                foreach (var y in new[] { yc0, yc1 })
                    _m.CotDocXe.Add(new ThanhKhongGian { Ma = $"CD{++so}", Loai = "CỘT DỐC XE", X0 = x, Y0 = y, Z0 = _m.ZMatMong, X1 = x, Y1 = y, Z1 = zb - _m.TdDamDoc.H, TietDien = _m.TdCotDoc, Mat = "DOC" });
                _m.DamDocXe.Add(new ThanhKhongGian { Ma = $"DDN{so / 2}", Loai = "DẦM NGANG DỐC XE", X0 = x, Y0 = d.Y0, Z0 = zb, X1 = x, Y1 = d.Y1, Z1 = zb, TietDien = _m.TdDamDoc, Mat = "DOC" });
            }
            int sd = 0;
            for (int i = 0; i + 1 < d.KhungDo.Count; i++)
            {
                double xa = d.KhungDo[i], xb = d.KhungDo[i + 1];
                if (xb - xa > 12000.0 + 1) continue;
                foreach (var y in new[] { yc0, yc1 })
                    _m.DamDocXe.Add(new ThanhKhongGian { Ma = $"DDD{++sd}", Loai = "DẦM DỌC DỐC XE", X0 = xa, Y0 = y, Z0 = d.ZTai(xa) - _m.DayBanDoc, X1 = xb, Y1 = y, Z1 = d.ZTai(xb) - _m.DayBanDoc, TietDien = _m.TdDamDoc, Mat = "DOC" });
            }
            double rong = d.Y1 - d.Y0;
            double ban = d.Doan.Sum(x => Math.Sqrt(x.ChieuDai * x.ChieuDai + Math.Pow(x.Z1 - x.Z0, 2))) * rong * _m.DayBanDoc / 1e9;
            double dam = _m.DamDocXe.Sum(x => x.ChieuDai) * _m.TdDamDoc.B * (_m.TdDamDoc.H - _m.DayBanDoc) / 1e9;
            double cot = _m.CotDocXe.Sum(x => x.ChieuDai) * _m.TdCotDoc.B * _m.TdCotDoc.H / 1e9;
            _m.BeTongDocXe = ban + dam + cot;
            Dat(true, $"Dốc xe BTCT độc lập (khe {So(QuyTacNhieuTang.KheVoiNha)} mm với nhà): bản dày {_m.DayBanDoc:0}, {d.KhungDo.Count} khung đỡ (cột {_m.TdCotDoc.Ten}, dầm {_m.TdDamDoc.Ten}), hoạt tải {So(d.HoatTai)} kN/m² ({QuyTacNhieuTang.NguonHoatTaiDoc}); bê tông ≈ {So(_m.BeTongDocXe, "0.0")} m³. Tiết diện sơ bộ – kỹ sư kiểm tra.");
        }
    }
}
