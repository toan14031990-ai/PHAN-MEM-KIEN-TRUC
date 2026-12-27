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
        // ───────────────────────────── cốt thép sơ bộ ─────────────────────────────

        private static double DienTich(double phi) => Math.PI * phi * phi / 4;

        public static BoTriThepTietDien ThepCot(double b, double h, QuyTacCotThep q)
        {
            double c = q.LopBaoVeCot, As = q.HamLuongCot * b * h;
            int nb = Math.Max(2, (int)Math.Ceiling((b - 2 * c) / 200 - 1e-9) + 1), nh = Math.Max(2, (int)Math.Ceiling((h - 2 * c) / 200 - 1e-9) + 1);
            for (int lan = 0; lan < 6; lan++)
            {
                int tong = 2 * nb + 2 * nh - 4;
                foreach (var phi in q.DuongKinhChu.OrderBy(p => p))
                    if (tong * DienTich(phi) >= As)
                        return new BoTriThepTietDien { SoThanhCanhB = nb, SoThanhCanhH = nh, PhiCot = phi, PhiDai = q.DaiPhi, BuocDaiDau = q.DaiBuocDau, BuocDaiGiua = q.DaiBuocGiua, LopBaoVe = c, HamLuong = tong * DienTich(phi) / (b * h) };
                nb++; nh++;
            }
            double pm = q.DuongKinhChu.Max();
            return new BoTriThepTietDien { SoThanhCanhB = nb, SoThanhCanhH = nh, PhiCot = pm, PhiDai = q.DaiPhi, BuocDaiDau = q.DaiBuocDau, BuocDaiGiua = q.DaiBuocGiua, LopBaoVe = c, HamLuong = (2 * nb + 2 * nh - 4) * DienTich(pm) / (b * h) };
        }

        public static BoTriThepTietDien ThepDam(double b, double h, QuyTacCotThep q)
        {
            double c = q.LopBaoVeCot, h0 = h - c - 10;
            (int N, double Phi) Chon(double As)
            {
                foreach (var phi in q.DuongKinhChu.OrderBy(p => p))
                {
                    int n = Math.Max(2, (int)Math.Ceiling(As / DienTich(phi) - 1e-9));
                    if (n * phi + (n - 1) * Math.Max(25, phi) + 2 * (c + q.DaiPhi) <= b + 1e-6) return (n, phi);
                }
                double pm = q.DuongKinhChu.Max();
                return (Math.Max(2, (int)Math.Ceiling(As / DienTich(pm))), pm);
            }
            var d = Chon(q.HamLuongDamDuoi * b * h0); var t = Chon(q.HamLuongDamTren * b * h0);
            return new BoTriThepTietDien { SoThanhDuoi = d.N, PhiDuoi = d.Phi, SoThanhTren = t.N, PhiTren = t.Phi, PhiDai = q.DaiPhi, BuocDaiDau = q.DaiBuocDau, BuocDaiGiua = q.DaiBuocGiua, LopBaoVe = c, HamLuong = (d.N * DienTich(d.Phi)) / (b * h0) };
        }

        /// <summary>Lưới thép đáy móng: As = μ·h trên 1 m dài, Φ ≥ Φmin, bước ≤ bước tối đa (làm tròn 10 mm).</summary>
        public static (double Phi, double Buoc) LuoiMong(double h, QuyTacCotThep q)
        {
            double As = q.HamLuongMong * h * 1000;
            foreach (var phi in new[] { q.MongPhiToiThieu, 14, 16, 18, 20 }.Where(p => p >= q.MongPhiToiThieu).Distinct())
            {
                double s = Math.Floor(DienTich(phi) * 1000 / As / 10) * 10;
                if (s >= 100) return (phi, Math.Min(s, q.MongBuocToiDa));
            }
            return (20, 100);
        }

        /// <summary>Cốt thép đã tính (ketCau.cotThep[khoa]) thay bố trí sơ bộ; ô bỏ trống giữ giá trị sơ bộ.</summary>
        private BoTriThepTietDien ThepTinh(string khoaMoHinh, string khoaKhaiBao, BoTriThepTietDien soBo)
        {
            if (_kb.CotThep == null || !_kb.CotThep.TryGetValue(khoaKhaiBao, out var k) || k == null) return soBo;
            _m.ThepDaTinh.Add(khoaMoHinh);
            return new BoTriThepTietDien
            {
                SoThanhCanhB = k.SoThanhCanhB ?? soBo.SoThanhCanhB, SoThanhCanhH = k.SoThanhCanhH ?? soBo.SoThanhCanhH, PhiCot = k.PhiCot ?? soBo.PhiCot,
                SoThanhDuoi = k.SoThanhDuoi ?? soBo.SoThanhDuoi, PhiDuoi = k.PhiDuoi ?? soBo.PhiDuoi, SoThanhTren = k.SoThanhTren ?? soBo.SoThanhTren, PhiTren = k.PhiTren ?? soBo.PhiTren,
                PhiDai = k.PhiDai ?? soBo.PhiDai, BuocDaiDau = k.BuocDai ?? soBo.BuocDaiDau, BuocDaiGiua = k.BuocDaiGiua ?? k.BuocDai ?? soBo.BuocDaiGiua,
                LopBaoVe = soBo.LopBaoVe, HamLuong = soBo.HamLuong, SoNhanhDai = k.SoNhanhDai ?? 2, HeSoSuDung = k.HeSoSuDung ?? 0, DaTinh = true,
            };
        }

        private static string KhoaCot(LoaiCot l) => l switch { LoaiCot.Bien => "cotBien", LoaiCot.Giua => "cotGiua", LoaiCot.Hoi => "cotHoi", _ => "cotVanPhong" };

        private void CotThep()
        {
            var q = _q.CotThep;
            void Them(string ck, string so, double phi, double dai, int n, int sl, string hinh)
            {
                if (n <= 0 || sl <= 0) return;
                _m.ThongKeCotThep.Add(new ThanhThep { CauKien = ck, SoHieu = so, Phi = phi, DaiMotThanh = Math.Round(dai / 10) * 10, SoThanhMotCk = n, SoCauKien = sl, HinhDang = hinh });
            }
            double ChieuDaiDai(double b, double h, double c, double phi) => 2 * (b - 2 * c + h - 2 * c) + 2 * Math.Max(75, 10 * phi);
            int SoDai(double l, BoTriThepTietDien t) => (int)Math.Ceiling(Math.Min(l, 2 * MoHinhKetCau.DaiDayDauCot) / t.BuocDaiDau) + (int)Math.Ceiling(Math.Max(0, l - 2 * MoHinhKetCau.DaiDayDauCot) / t.BuocDaiGiua) + 1;

            // Cột BTCT (khung BTCT và văn phòng)
            foreach (var g in _m.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Btct).GroupBy(c => c.Ma))
            {
                var td = g.First().TietDien; var t = ThepTinh("COT-" + g.Key, KhoaCot(g.First().Cot.Loai), ThepCot(td.B, td.H, q));
                if (t.DaTinh) t.HamLuong = (2 * t.SoThanhCanhB + 2 * t.SoThanhCanhH - 4) * DienTich(t.PhiCot) / (td.B * td.H);
                _m.ThepTietDien["COT-" + g.Key] = t;
                if (g.First().Cot.Loai == LoaiCot.VanPhong ? _m.SanVanPhong.Count > 0 : _m.NhieuTang && !Thep)
                {
                    // Khung đổ toàn khối (nhà nhiều tầng, khối văn phòng): thép cột cắt theo từng tầng, nối chồng 30Φ trên mặt sàn.
                    foreach (var d in _m.DoanCotTheoTang(g.First()))
                    {
                        double lt = d.Dai + 30 * t.PhiCot + (d.Tang == 1 ? 500 : 0);
                        Them($"Cột {g.Key} {td.Ten} tầng {d.Tang}", "1", t.PhiCot, lt, 2 * t.SoThanhCanhB + 2 * t.SoThanhCanhH - 4, g.Count(), d.Tang == 1 ? "chờ từ móng, nối chồng 30Φ" : "nối chồng 30Φ");
                        Them($"Cột {g.Key} {td.Ten} tầng {d.Tang}", "2", t.PhiDai, ChieuDaiDai(td.B, td.H, t.LopBaoVe, t.PhiDai), SoDai(d.Dai, t), g.Count(), "đai kín móc 135°");
                    }
                    continue;
                }
                double l = g.Max(c => c.ChieuDai) + 30 * t.PhiCot + 500;
                Them($"Cột {g.Key} {td.Ten}", "1", t.PhiCot, l, 2 * t.SoThanhCanhB + 2 * t.SoThanhCanhH - 4, g.Count(), "thẳng, neo vào móng 30Φ");
                Them($"Cột {g.Key} {td.Ten}", "2", t.PhiDai, ChieuDaiDai(td.B, td.H, t.LopBaoVe, t.PhiDai), SoDai(l, t), g.Count(), "đai kín móc 135°");
            }
            // Dầm mái BTCT
            if (!Thep)
            {
                var t = ThepTinh("KEO", "keo", ThepDam(_m.Keo.B, _m.Keo.H, q));
                _m.ThepTietDien["KEO"] = t;
                var k = _m.KhungDienHinh;
                double l = k.Thanh.Where(x => x.Loai == LoaiThanhKhung.Keo).Sum(x => DoDai(k, x));
                Them($"Dầm mái {_m.Keo.Ten}", "1", t.PhiDuoi, l + 60 * t.PhiDuoi, t.SoThanhDuoi, _m.KhungNgang.Count, "thớ dưới, neo 30Φ");
                Them($"Dầm mái {_m.Keo.Ten}", "2", t.PhiTren, l + 60 * t.PhiTren, t.SoThanhTren, _m.KhungNgang.Count, "thớ trên");
                Them($"Dầm mái {_m.Keo.Ten}", "3", t.PhiDai, ChieuDaiDai(_m.Keo.B, _m.Keo.H, t.LopBaoVe, t.PhiDai), SoDai(l, t), _m.KhungNgang.Count, "đai kín");
            }
            if (_m.NhieuTang && !Thep) CotThepSanXuong(q, Them, ChieuDaiDai);
            // Dầm văn phòng
            if (_m.DamVanPhong.Count > 0)
            {
                var td = _m.DamVanPhong[0].TietDien; var t = ThepTinh("DVP", "damVanPhong", ThepDam(td.B, td.H, q));
                _m.ThepTietDien["DVP"] = t;
                foreach (var g in _m.DamVanPhong.GroupBy(d => Math.Round(d.ChieuDai / 100) * 100))
                {
                    double l = g.Key;
                    Them($"Dầm VP {td.Ten} L={l / 1000:0.#}m", "1", t.PhiDuoi, l + 60 * t.PhiDuoi, t.SoThanhDuoi, g.Count(), "thớ dưới");
                    Them($"Dầm VP {td.Ten} L={l / 1000:0.#}m", "2", t.PhiTren, l + 60 * t.PhiTren, t.SoThanhTren, g.Count(), "thớ trên");
                    Them($"Dầm VP {td.Ten} L={l / 1000:0.#}m", "3", t.PhiDai, ChieuDaiDai(td.B, td.H, t.LopBaoVe, t.PhiDai), SoDai(l, t), g.Count(), "đai kín");
                }
                if (_m.PhamViVanPhong is (double x0, double y0, double x1, double y1))
                {
                    double dx = x1 - x0, dy = y1 - y0;
                    var sd = _kb.VanPhong?.ThepSanDuoi; var st = _kb.VanPhong?.ThepSanTren;
                    if (sd is { Phi: > 0, Buoc: > 0 })
                    {
                        // Thép đã tính (ô bất lợi nhất) – thống kê lưới dưới hai phương, thép gối lớp trên theo lưới tương đương.
                        _m.SanThep = (sd.Phi, sd.Buoc, st is { Phi: > 0, Buoc: > 0 } ? st.Phi : q.SanPhi, st is { Phi: > 0, Buoc: > 0 } ? st.Buoc : q.SanBuoc, true);
                        int nX = (int)Math.Ceiling(dy / sd.Buoc) + 1, nY = (int)Math.Ceiling(dx / sd.Buoc) + 1;
                        int nXt = (int)Math.Ceiling(dy / _m.SanThep.BuocTren) + 1, nYt = (int)Math.Ceiling(dx / _m.SanThep.BuocTren) + 1;
                        Them($"Sàn VP dày {_m.SanDay:0} (đã tính)", "1", sd.Phi, dx + 200, nX, _m.SanVanPhong.Count, $"lớp dưới Φ{sd.Phi:0}a{sd.Buoc:0} theo X");
                        Them($"Sàn VP dày {_m.SanDay:0} (đã tính)", "2", sd.Phi, dy + 200, nY, _m.SanVanPhong.Count, $"lớp dưới Φ{sd.Phi:0}a{sd.Buoc:0} theo Y");
                        Them($"Sàn VP dày {_m.SanDay:0} (đã tính)", "3", _m.SanThep.PhiTren, dx + 200, nXt, _m.SanVanPhong.Count, $"lớp trên Φ{_m.SanThep.PhiTren:0}a{_m.SanThep.BuocTren:0} theo X (thiên an toàn: cả ô)");
                        Them($"Sàn VP dày {_m.SanDay:0} (đã tính)", "4", _m.SanThep.PhiTren, dy + 200, nYt, _m.SanVanPhong.Count, $"lớp trên Φ{_m.SanThep.PhiTren:0}a{_m.SanThep.BuocTren:0} theo Y");
                    }
                    else
                    {
                        _m.SanThep = (q.SanPhi, q.SanBuoc, q.SanPhi, q.SanBuoc, false);
                        int nX = (int)Math.Ceiling(dy / q.SanBuoc) + 1, nY = (int)Math.Ceiling(dx / q.SanBuoc) + 1;
                        Them($"Sàn VP dày {_m.SanDay:0} (2 lớp)", "1", q.SanPhi, dx + 200, 2 * nX, _m.SanVanPhong.Count, $"lưới Φ{q.SanPhi:0}a{q.SanBuoc:0} theo X");
                        Them($"Sàn VP dày {_m.SanDay:0} (2 lớp)", "2", q.SanPhi, dy + 200, 2 * nY, _m.SanVanPhong.Count, $"lưới Φ{q.SanPhi:0}a{q.SanBuoc:0} theo Y");
                    }
                }
            }
            // Cầu thang BTCT: mỗi đợt thang là một cấu kiện
            _m.ThepThang = ThepThangKc.Lap(_kt, _q);
            for (int i = 0; i < _m.ThepThang.Count; i++) _m.ThepThang[i].Kieu = $"BT{i + 1}";
            foreach (var th in _m.ThepThang)
                foreach (var x in th.Thanh()) Them($"Cầu thang kiểu {th.Kieu}", x.So, x.Phi, x.Dai, x.SoThanh, th.Dot.Count, x.Hinh);
            _m.LanhTo = LanhToKc.Lap(_kt, _m, _q);
            foreach (var lt in _m.LanhTo)
                foreach (var x in lt.Thanh()) Them($"Lanh tô {lt.Ma}, cửa rộng {x.Rong:0}", x.So, x.Phi, x.Dai, x.SoThanh, x.SoCk, x.Hinh);
            // Móng: lưới đáy, thép cổ móng
            foreach (var t in _m.LoaiMong)
            {
                double c = q.LopBaoVeMong;
                t.ThepX = t.ThepKhaiBaoX ?? LuoiMong(t.H, q); t.ThepY = t.ThepKhaiBaoY ?? t.ThepKhaiBaoX ?? LuoiMong(t.H, q);
                var co = ThepCot(t.CoBx, t.CoBy, new QuyTacCotThep { HamLuongCot = 0.005, DuongKinhChu = q.DuongKinhChu, LopBaoVeCot = c, DaiPhi = q.DaiPhi, DaiBuocDau = 150, DaiBuocGiua = 200 });
                t.ThepCo = (2 * co.SoThanhCanhB + 2 * co.SoThanhCanhH - 4, co.PhiCot);
                _m.ThepTietDien["CO-" + t.Ma] = co;
                int nX = (int)Math.Floor((t.By - 2 * c) / t.ThepX.Buoc) + 1, nY = (int)Math.Floor((t.Bx - 2 * c) / t.ThepY.Buoc) + 1;
                Them($"Móng {t.Ma} {t.Bx:0}x{t.By:0}x{t.H:0}", "1", t.ThepX.Phi, t.Bx - 2 * c + 2 * 10 * t.ThepX.Phi, nX, t.SoLuong, "lưới đáy theo X, bẻ móc 10Φ");
                Them($"Móng {t.Ma} {t.Bx:0}x{t.By:0}x{t.H:0}", "2", t.ThepY.Phi, t.By - 2 * c + 2 * 10 * t.ThepY.Phi, nY, t.SoLuong, "lưới đáy theo Y, bẻ móc 10Φ");
                double lCo = t.ZMat - t.ZDay - c + 20 * co.PhiCot;
                if (t.Loai != LoaiMongDinhVi.Bang)
                {
                    Them($"Móng {t.Ma} {t.Bx:0}x{t.By:0}x{t.H:0}", "3", co.PhiCot, lCo, t.ThepCo.So * t.CotTren.Count, t.SoLuong, "thép cổ móng, chân bẻ 20Φ");
                    Them($"Móng {t.Ma} {t.Bx:0}x{t.By:0}x{t.H:0}", "4", q.DaiPhi, ChieuDaiDai(t.CoBx, t.CoBy, c, q.DaiPhi), (int)Math.Ceiling((t.ZMat - t.ZDay - t.H) / 150) + 1, t.SoLuong * t.CotTren.Count, "đai cổ móng a150");
                }
                else
                {
                    var s = ThepDam(t.SuonB, t.SuonH, q);
                    Them($"Móng {t.Ma} {t.Bx:0}x{t.By:0}x{t.H:0}", "3", s.PhiDuoi, t.Bx - 2 * c, s.SoThanhDuoi + s.SoThanhTren, t.SoLuong, "thép dọc sườn");
                    Them($"Móng {t.Ma} {t.Bx:0}x{t.By:0}x{t.H:0}", "4", q.DaiPhi, ChieuDaiDai(t.SuonB, t.SuonH, c, q.DaiPhi), (int)Math.Ceiling(t.Bx / 200) + 1, t.SoLuong, "đai sườn a200");
                }
            }
            // Giằng móng
            if (_m.GiangMong.Count > 0)
            {
                var td = _m.GiangMongTd; var t = ThepDam(td.B, td.H, new QuyTacCotThep { HamLuongDamDuoi = 0.005, HamLuongDamTren = 0.005, DuongKinhChu = q.DuongKinhChu, LopBaoVeCot = 30, DaiPhi = q.DaiPhi });
                _m.ThepTietDien["DGM"] = t;
                double tong = _m.GiangMong.Sum(g => g.ChieuDai);
                Them($"Giằng móng {td.Ten} (ΣL = {tong / 1000:0.#} m)", "1", t.PhiDuoi, tong + _m.GiangMong.Count * 60 * t.PhiDuoi, t.SoThanhDuoi + t.SoThanhTren, 1, "thép dọc, neo vào cổ móng");
                Them($"Giằng móng {td.Ten} (ΣL = {tong / 1000:0.#} m)", "2", q.DaiPhi, ChieuDaiDai(td.B, td.H, 30, q.DaiPhi), (int)Math.Ceiling(tong / 200), 1, "đai a200");
            }
        }

        /// <summary>Khung BTCT nhiều tầng: thép dầm sàn chính, dầm sàn phụ và bản sàn từng tầng. Hai thanh góc lớp trên chạy suốt,
        /// các thanh gối còn lại cắt ở 1/3 nhịp mỗi bên; lưới dưới chạy suốt, thép gối của sàn vươn 1/4 nhịp hai bên dầm phụ.</summary>
        private void CotThepSanXuong(QuyTacCotThep q, Action<string, string, double, double, int, int, string> them, Func<double, double, double, double, double> daiDai)
        {
            foreach (var (ds, td, khoa, khoaKb, ten) in new[] { (_m.DamSanChinh, _m.DamChinhSan, "DCS", "damChinhSan", "dầm chính"), (_m.DamSanPhu, _m.DamPhuSan, "DPS", "damPhuSan", "dầm phụ") })
            {
                if (ds.Count == 0 || td.H <= 0) continue;
                var t = ThepTinh(khoa, khoaKb, ThepDam(td.B, td.H, q));
                _m.ThepTietDien[khoa] = t;
                foreach (var g in ds.GroupBy(d => (d.Tang, L: Math.Round(d.ChieuDai / 100) * 100)).OrderBy(g => g.Key.Tang).ThenByDescending(g => g.Key.L))
                {
                    double l = g.Key.L; string ck = $"Dầm sàn tầng {g.Key.Tang} – {ten} {td.Ten} L={l / 1000:0.#}m";
                    them(ck, "1", t.PhiDuoi, l + 30 * t.PhiDuoi, t.SoThanhDuoi, g.Count(), "thớ dưới, nối tại gối 30Φ");
                    them(ck, "2", t.PhiTren, l + 30 * t.PhiTren, Math.Min(2, t.SoThanhTren), g.Count(), "thớ trên chạy suốt, nối giữa nhịp 30Φ");
                    them(ck, "3", t.PhiTren, 2 * l / 3, t.SoThanhTren - 2, g.Count(), "thép gối, cắt 1/3 nhịp mỗi bên");
                    them(ck, "4", t.PhiDai, daiDai(td.B, td.H, t.LopBaoVe, t.PhiDai) * Math.Max(2, t.SoNhanhDai) / 2, 2 * (int)Math.Ceiling(l / 3 / t.BuocDaiDau) + (int)Math.Ceiling(l / 3 / t.BuocDaiGiua) + 1, g.Count(), "đai kín, dày ở 1/3 nhịp mỗi đầu");
                }
            }
            var sd = _kb.SanXuong?.ThepSanDuoi; var st = _kb.SanXuong?.ThepSanTren;
            bool daTinh = sd is { Phi: > 0, Buoc: > 0 } && st is { Phi: > 0, Buoc: > 0 };
            _m.ThepSanXuong = daTinh ? (sd!.Phi, sd.Buoc, st!.Phi, st.Buoc, true) : (q.SanPhi, q.SanBuoc, q.SanPhi, q.SanBuoc, false);
            var s = _m.ThepSanXuong;
            foreach (var g in _m.OSanXuong.GroupBy(o => o.Tang).OrderBy(g => g.Key))
            {
                // Quy về mét dài thanh trên 1 m² sàn: thép chịu lực theo phương ngang nhà (bản gác lên dầm phụ), thép phân bố dọc nhà theo cấu hình.
                double dt = g.Sum(o => (o.X1 - o.X0) * (o.Y1 - o.Y0)) / 1e6;
                string ck = $"Sàn tầng {g.Key} dày {_m.SanXuongDay:0}{(daTinh ? " (đã tính)" : "")}";
                void Luoi(string so, double phi, double buoc, double tyLe, string mt)
                {
                    double tong = dt * 1000 / buoc * tyLe * 1.05; // m, kể nối chồng 5 %
                    them(ck, so, phi, 11700, (int)Math.Ceiling(tong / 11.7), 1, mt + ", thanh 11,7 m cắt theo ô");
                }
                Luoi("1", s.PhiDuoi, s.BuocDuoi, 1, $"lớp dưới Φ{s.PhiDuoi:0}a{s.BuocDuoi:0} ngang nhà");
                Luoi("2", q.SanPhi, q.SanBuoc, 1, $"phân bố lớp dưới Φ{q.SanPhi:0}a{q.SanBuoc:0} dọc nhà");
                Luoi("3", s.PhiTren, s.BuocTren, 0.5, $"thép gối Φ{s.PhiTren:0}a{s.BuocTren:0}, vươn 1/4 nhịp hai bên dầm phụ");
                Luoi("4", q.SanPhi, q.SanBuoc, 0.5, $"phân bố giữ thép gối Φ{q.SanPhi:0}a{q.SanBuoc:0}");
            }
        }

        private static double DoDai(KhungNgangKc k, ThanhKhung t)
        {
            var a = k.TimNut(t.NutDau); var b = k.TimNut(t.NutCuoi);
            return Math.Sqrt((b.Y - a.Y) * (b.Y - a.Y) + (b.Z - a.Z) * (b.Z - a.Z));
        }

        // ───────────────────────────── thống kê thép hình ─────────────────────────────

        private void ThongKe()
        {
            var ds = _m.ThongKeThepHinh;
            if (Thep)
            {
                foreach (var g in _m.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Thep).GroupBy(c => (c.Ma, Ten: c.TenTietDien)))
                    ds.Add(new DongThepHinh("Khung", $"Cột {g.Key.Ma}", g.Key.Ten, g.Count(), Math.Round(g.Average(c => c.ChieuDai)), g.First().KgM));
                double tongL = 0, tongKg = 0;
                foreach (var k in _m.KhungNgang)
                    foreach (var t in k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Keo))
                    {
                        double l = DoDai(k, t);
                        tongL += l; tongKg += l / 1000 * (t.TietDienDau.KgM + t.TietDienCuoi.KgM) / 2;
                    }
                if (_m.KhungNgang.Count > 0)
                    ds.Add(new DongThepHinh("Khung", "Kèo (gồm đoạn nách vát)", _m.Nach != _m.Keo ? $"{_m.Keo.Ten} / nách h{_m.Nach.H:0}" : _m.Keo.Ten, _m.KhungNgang.Count, Math.Round(tongL / _m.KhungNgang.Count), tongKg / (tongL / 1000)));
                var vai = _m.KhungNgang.SelectMany(k => k.Vai).ToList();
                if (vai.Count > 0)
                {
                    var td = TietDienKc.ChuI(vai[0].ChieuCao, _m.CotBien.B, _m.CotBien.Tw, _m.CotBien.Tf);
                    ds.Add(new DongThepHinh("Khung", "Vai cột (tổ hợp hàn)", td.Ten, vai.Count, vai[0].ConSon, td.KgM));
                }
            }
            else if (_m.Cot.Any(c => c.Loai() == LoaiCot.Hoi && c.TietDien.VatLieu == VatLieuKc.Thep))
                foreach (var g in _m.Cot.Where(c => c.TietDien.VatLieu == VatLieuKc.Thep).GroupBy(c => c.Ma))
                    ds.Add(new DongThepHinh("Khung", $"Cột {g.Key}", g.First().TietDien.Ten, g.Count(), g.Average(c => c.ChieuDai), g.First().TietDien.KgM));
            if (_m.DamCauTruc != null && _m.DamCauTrucDs.Count > 0)
            {
                foreach (var g in _m.DamCauTrucDs.GroupBy(d => Math.Round(d.ChieuDai)))
                    ds.Add(new DongThepHinh("Cầu trục", "Dầm cầu trục", _m.DamCauTruc.Ten, g.Count(), g.Key, _m.DamCauTruc.KgM));
                if (_m.Ray != null) ds.Add(new DongThepHinh("Cầu trục", "Ray (đường)", _m.Ray.Ten, 1, _m.DamCauTrucDs.Sum(d => d.ChieuDai), _m.Ray.KgM));
                if (_m.ChanCuoiRay != null && _m.ChanCuoiRayDs.Count > 0)
                    ds.Add(new DongThepHinh("Cầu trục", "Chặn cuối ray (khối I tổ hợp)", _m.ChanCuoiRay.Ten, _m.ChanCuoiRayDs.Count, _m.ChanCuoiRayDs[0].Dai, _m.ChanCuoiRay.KgM));
            }
            if (_m.NhieuTang && Thep)
            {
                foreach (var g in _m.DamSanChinh.GroupBy(d => Math.Round(d.ChieuDai / 100) * 100))
                    ds.Add(new DongThepHinh("Sàn tầng", "Dầm sàn chính", _m.DamChinhSan.Ten, g.Count(), g.Key, _m.DamChinhSan.KgM));
                foreach (var g in _m.DamSanPhu.GroupBy(d => Math.Round(d.ChieuDai / 100) * 100))
                    ds.Add(new DongThepHinh("Sàn tầng", "Dầm sàn phụ", _m.DamPhuSan.Ten, g.Count(), g.Key, _m.DamPhuSan.KgM));
            }
            ds.Add(new DongThepHinh("Mái", "Xà gồ mái (ΣL)", _m.XaGoMai.Ten, 1, _m.XaGoMaiDs.Sum(x => x.X1 - x.X0), _m.XaGoMai.KgM));
            ds.Add(new DongThepHinh("Mái", "Thanh chống xà gồ (ΣL)", _m.ThanhChongXaGo.Ten, 1, _m.ThanhChongXaGoDs.Sum(x => x.ChieuDai), _m.ThanhChongXaGo.KgM));
            if (_m.ChongXien is { } cx) ds.AddRange(cx.ThongKe());
            if (_m.GiangMaiDs.Count > 0) ds.Add(new DongThepHinh("Mái", "Giằng mái", _m.GiangMai.Ten, _m.GiangMaiDs.Count, Math.Round(_m.GiangMaiDs.Average(x => x.ChieuDai)), _m.GiangMai.KgM));
            foreach (var g in _m.ThanhChongDs.GroupBy(x => x.Loai))
                ds.Add(new DongThepHinh(g.First().Ma == MoHinhKetCau.MaChongCot ? "Tường" : "Mái", Viet(g.Key.ToLowerInvariant()), g.First().TietDien.Ten, g.Count(), Math.Round(g.Average(x => x.ChieuDai)), g.First().TietDien.KgM));
            // Các nóc gió giống nhau (nhà nhiều nóc) gộp một dòng.
            foreach (var g in _m.NocGio.SelectMany(n => n.ThongKe()).GroupBy(d => (d.CauKien, d.TietDien, L: d.SoLuong == 1 ? 0 : d.DaiMotCk)))
                ds.Add(g.Key.L == 0 ? g.First() with { DaiMotCk = g.Sum(d => d.DaiMotCk) } : g.First() with { SoLuong = g.Sum(d => d.SoLuong) });
            if (_m.ChanMai != null) ds.AddRange(_m.ChanMai.ThongKe());
            ds.Add(new DongThepHinh("Tường", "Xà gồ tường (ΣL)", _m.XaGoTuong.Ten, 1, _m.XaGoTuongDs.Sum(x => x.S1 - x.S0), _m.XaGoTuong.KgM));
            foreach (var g in _m.GiangCotDs.GroupBy(x => x.TietDien.Ten))
                ds.Add(new DongThepHinh("Tường", "Giằng cột", g.Key, g.Count(), Math.Round(g.Average(x => x.ChieuDai)), g.First().TietDien.KgM));
            foreach (var t in _m.LoaiMong.Where(t => t.ChanCot != null))
            {
                var c = t.ChanCot!;
                int sl = t.SoLuong * t.CotTren.Count;
                ds.Add(new DongThepHinh("Chân cột", $"Bản đế ({t.Ma})", $"PL{c.BanDeDay:0}x{c.BanDeX:0}x{c.BanDeY:0}", sl, 1000, c.BanDeX * c.BanDeY * c.BanDeDay * 7.85e-6));
                double vuon = Math.Max(0, (c.BanDeH - (c.Xoay ? t.CotBx : t.CotBy)) / 2);
                if (c.SuonNgang.Count > 0 && vuon > 0) ds.Add(new DongThepHinh("Chân cột", $"Sườn đế ({t.Ma})", $"PL{c.SuonDay:0}x{vuon:0}x{c.SuonCao:0}", sl * 2 * c.SuonNgang.Count, 1000, vuon * c.SuonCao * c.SuonDay * 7.85e-6));
                if (c.SoSuonBung > 0) ds.Add(new DongThepHinh("Chân cột", $"Sườn bụng chân cột ({t.Ma})", $"PL{c.SuonDay:0}x{c.BanDeB / 2:0}x{c.SuonCao:0}", sl * 2 * c.SoSuonBung, 1000, c.BanDeB / 2 * c.SuonCao * c.SuonDay * 7.85e-6));
                if (c.CoChot) ds.Add(new DongThepHinh("Chân cột", $"Chốt chịu cắt ({t.Ma})", $"PL{c.ChotDay:0}x{c.ChotRong:0}x{c.ChotCao:0}", sl, 1000, c.ChotRong * c.ChotCao * c.ChotDay * 7.85e-6));
                ds.Add(new DongThepHinh("Chân cột", $"Bu lông neo ({t.Ma})", $"M{c.DuongKinh:0} L={c.DaiThanhNeo:0}", sl * c.SoBuLong, c.DaiThanhNeo, 0.00617 * c.DuongKinh * c.DuongKinh));
            }
        }

        private static string Viet(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

        // ───────────────────────────── kiểm tra ─────────────────────────────

        private void Dat(bool dat, string nd, string duongDan = "ketCau")
        {
            _m.KiemTra.Add((dat, nd));
            if (!dat) _tb.CanhBao(duongDan, nd);
        }

        private void KiemTra()
        {
            var mai = Mai;
            var doc = TrucDoc;
            const double ds = 1.0;
            // 1. Cao độ đỉnh cột khớp kiến trúc: mặt trên kèo tại mép ngoài cột biên phía thấp = cao độ đỉnh cột
            double zBien = Math.Min(mai.Zt(0), mai.Zt(_l.ChieuRong));
            Dat(Math.Abs(zBien - mai.CaoDoDinhCot) < ds, $"Cao độ đỉnh cột kết cấu (mặt trên kèo tại trục biên) {CaoDo(zBien)} {(Math.Abs(zBien - mai.CaoDoDinhCot) < ds ? "khớp" : "LỆCH")} kiến trúc {CaoDo(mai.CaoDoDinhCot)}.");
            // 2. Trục, nhịp: cột khung đặt đúng theo trục (mép ngoài cột biên trùng trục, cột giữa tâm trên trục)
            int lech = 0;
            foreach (var k in _m.KhungNgang)
            {
                var cot = k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot).Select(t => k.TimNut(t.NutCuoi).Y).Distinct().OrderBy(y => y).ToList();
                for (int j = 0; j < doc.Count && j < cot.Count; j++)
                {
                    double h = (j == 0 || j == doc.Count - 1 ? _m.CotBien : _m.CotGiua).H;
                    double mong = j == 0 ? doc[j].ToaDo + h / 2 : j == doc.Count - 1 ? doc[j].ToaDo - h / 2 : doc[j].ToaDo;
                    if (Math.Abs(cot[j] - mong) > ds) lech++;
                }
                if (cot.Count != doc.Count) lech++;
            }
            var nhip = _ct.KhoiNha.Nhip;
            bool nhipDung = doc.Count == nhip.Count + 1 && Enumerable.Range(0, nhip.Count).All(i => Math.Abs(doc[i + 1].ToaDo - doc[i].ToaDo - nhip[i]) < ds);
            Dat(lech == 0 && nhipDung, lech == 0 && nhipDung
                ? $"Trục, nhịp: {_m.KhungNgang.Count} khung ngang, nhịp {string.Join(" + ", nhip.Select(n => So(n / 1000, "0.#")))} m; cột khung đặt đúng trục (mép ngoài cột biên trùng trục)."
                : $"Có {lech} vị trí cột khung lệch trục định vị hoặc nhịp không khớp khoiNha.nhip.");
            // 3. Cầu trục: vai, dầm, ray
            for (int i = 0; i < _ct.CauTruc.Count; i++)
            {
                var c = _ct.CauTruc[i];
                if (c.Nhip < 1 || c.Nhip >= doc.Count) continue;
                double zv = ZVai(c, _qkt);
                var mocVai = mai.Moc(TenCaoDo.VaiCot)?.CaoDo;
                var dam = _m.DamCauTrucDs.Where(d => Math.Abs(d.Y0 - (doc[c.Nhip - 1].ToaDo + c.TimRayDenTruc)) < ds || Math.Abs(d.Y0 - (doc[c.Nhip].ToaDo - c.TimRayDenTruc)) < ds).ToList();
                bool ray = dam.All(d => Math.Abs(d.ZTren + _qkt.CauTruc.ChieuCaoRay - c.CaoDoDinhRay) < ds);
                double phu = dam.Count == 0 ? 0 : dam.GroupBy(d => d.Y0).Min(g => g.Sum(d => d.ChieuDai));
                var dc = DoanChayCauTruc.Tinh(c, _l, _qkt.CauTruc);
                double lechHoi = Math.Max(0, _m.KhungNgang.Min(k => k.X) - _l.TrucNgang.Min(t => t.ToaDo));
                bool du = phu >= dc.X1 - dc.X0 - _khe.Where(k => dc.Chua(k.X)).Sum(k => k.BeRong) - (dc.DungDau ? 0 : lechHoi) - (dc.DungCuoi ? 0 : lechHoi) - 1;
                int soChan = _m.ChanCuoiRayDs.Count(r => r.CauTruc == i);
                bool vaiDung = mocVai == null || Math.Abs(mocVai.Value - zv) < ds || _ct.CauTruc.Any(o => Math.Abs(ZVai(o, _qkt) - mocVai.Value) < ds);
                Dat(ray && du && vaiDung && dam.Count > 0,
                    ray && du && vaiDung && dam.Count > 0
                        ? $"Cầu trục {i + 1} (nhịp {c.Nhip}): vai cột {CaoDo(zv)}, mặt dầm {CaoDo(zv + (c.DamCauTruc?.ChieuCao ?? 500))}, đỉnh ray {CaoDo(c.CaoDoDinhRay)}, tim ray cách trục {c.TimRayDenTruc:0} mm (λ) – khớp kiến trúc; dầm cầu trục phủ {(dc.SuotNha ? "suốt chiều dài nhà" : $"đường chạy {dc.MoTa} (dừng trước khối văn phòng)")}, {soChan} chặn cuối ray."
                        : $"Cầu trục {i + 1}: hình học dầm/ray/vai không khớp (ray {(ray ? "đúng" : "sai")} cao độ, phủ {(du ? "đủ" : "thiếu")} chiều dài, vai {(vaiDung ? "đúng" : "lệch")}).", $"cauTruc[{i}]");
            }
            // 4. Liên kết
            if (_ct.CauTruc.Count > 0 && _m.ChanCot == LienKetGoi.Khop)
                Dat(false, "Khung có cầu trục nhưng chân cột khớp: chuyển vị ngang tại ray lớn; nên chọn chân cột ngàm (ketCau.chanCot = \"Ngam\").", "ketCau.chanCot");
            else if (_m.ChanCot == LienKetGoi.Khop && _m.KeoKhopVoiCot)
                Dat(false, "Chân cột khớp và kèo khớp với cột: khung ngang biến hình. Chọn chân cột ngàm hoặc liên kết kèo – cột cứng.", "ketCau.chanCot");
            else
                Dat(true, $"Liên kết: chân cột {(_m.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp")} ({_m.CanCuChanCot}); kèo {(_m.KeoKhopVoiCot ? "gối khớp lên cột (BTCT lắp ghép)" : "liên kết cứng với cột")} → khung ngang bất biến hình.");
            // 5. Giằng: mỗi khối nhiệt độ có khoang giằng; khoảng cách giữa các khoang giằng
            var bienKhoi = new List<double> { _l.TrucNgang.Min(t => t.ToaDo) };
            bienKhoi.AddRange(_khe.Select(k => k.X).OrderBy(x => x));
            bienKhoi.Add(_l.TrucNgang.Max(t => t.ToaDo));
            for (int i = 0; i + 1 < bienKhoi.Count; i++)
            {
                double a = bienKhoi[i], b = bienKhoi[i + 1];
                var kg = _m.KhoangGiang.Where(k => k.X0 >= a - ds && k.X1 <= b + ds).OrderBy(k => k.X0).ToList();
                var hangThieu = doc.Where(t => !_m.GiangCotDs.Any(g => g.Mat == t.Ten && g.X0 >= a - ds && g.X1 <= b + ds)).Select(t => t.Ten).ToList();
                double xaNhat = 0;
                for (int j = 0; j + 1 < kg.Count; j++) xaNhat = Math.Max(xaNhat, kg[j + 1].X0 - kg[j].X1);
                string ten = _khe.Count == 0 ? "Nhà" : $"Khối nhiệt độ {i + 1} (trục {_l.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - a)).First().Ten}–{_l.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - b)).First().Ten})";
                bool dat = kg.Count >= 1 && xaNhat <= _q.Giang.KhoangCachKhoangGiangToiDa && hangThieu.Count == 0;
                bool vpGiu = hangThieu.Count > 0 && kg.Count > 0 && _m.PhamViVanPhong != null;
                Dat(dat || vpGiu,
                    dat ? $"{ten}: {kg.Count} khoang giằng mái + giằng cột (khoang {string.Join(", ", kg.Select(k => $"{TenTruc(k.X0)}–{TenTruc(k.X1)}"))}), khoảng cách giữa các khoang ≤ {So(_q.Giang.KhoangCachKhoangGiangToiDa / 1000, "0")} m; thanh chống đỉnh cột và nóc truyền lực về khoang giằng."
                        : vpGiu ? $"{ten}: hàng cột {string.Join(", ", hangThieu)} không có giằng cột vì khoang giằng nằm trong khối văn phòng BTCT (khung văn phòng giữ ổn định dọc) – kỹ sư xác nhận."
                        : kg.Count == 0 ? $"{ten}: KHÔNG có khoang giằng – thiếu ổn định dọc nhà." : hangThieu.Count > 0 ? $"{ten}: hàng cột {string.Join(", ", hangThieu)} không có giằng cột." : $"{ten}: khoảng cách giữa hai khoang giằng {So(xaNhat / 1000)} m > {So(_q.Giang.KhoangCachKhoangGiangToiDa / 1000)} m.",
                    "ketCau.khoangGiang");
            }
            // 6. Xà gồ mái
            double amax = _m.KhoangCachXaGoMai;
            double aThuc = 0;
            foreach (var g in _m.XaGoMaiDs.GroupBy(p => p.Mat))
            {
                var l = g.OrderBy(p => p.Y).ToList();
                for (int i = 0; i + 1 < l.Count; i++) aThuc = Math.Max(aThuc, (l[i + 1].Y - l[i].Y) / mai.CosAlpha);
            }
            Dat(aThuc <= amax + ds, $"Xà gồ mái {_m.XaGoMai.Ten}: {_m.XaGoMaiDs.Count} hàng, khoảng cách lớn nhất theo mặt dốc {aThuc:0} mm {(aThuc <= amax + ds ? "≤" : ">")} {amax:0} mm (tôn {mai.LoaiTon}).", "ketCau.xaGoMai.khoangCach");
            // 7. Móng
            int chong = 0;
            var mds = _m.Mong.Select(m => (m, t: _m.TimLoaiMong(m.Ma)!)).ToList();
            for (int i = 0; i < mds.Count; i++)
                for (int j = i + 1; j < mds.Count; j++)
                {
                    var (a, ta) = mds[i]; var (b, tb) = mds[j];
                    if (Math.Abs(a.X - b.X) < (ta.Bx + tb.Bx) / 2 - 1 && Math.Abs(a.Y - b.Y) < (ta.By + tb.By) / 2 - 1) chong++;
                }
            bool apLuc = _m.LoaiMong.Where(t => t.Loai != LoaiMongDinhVi.Coc).All(t => t.ApLucTb <= _m.SucChiuTai * 1.001 && t.ApLucMax <= 1.2 * _m.SucChiuTai * 1.001);
            int soCot = _m.Mong.Sum(m => _m.TimLoaiMong(m.Ma)!.CotTren.Count);
            Dat(chong == 0 && apLuc && soCot == _cot.Count,
                $"Móng: {_m.Mong.Count} móng / {_m.LoaiMong.Count} loại cho {_cot.Count} cột ({(soCot == _cot.Count ? "đủ" : $"THIẾU {_cot.Count - soCot}")}); {(chong == 0 ? "không chồng nhau" : $"{chong} cặp chồng nhau")}; {(_m.LoaiMong.Count > 0 && _m.LoaiMong.All(t => t.Loai == LoaiMongDinhVi.Coc) ? _m.GhiChuNen : $"áp lực đáy móng {(apLuc ? "≤ R" : "VƯỢT R")} = {So(_m.SucChiuTai, "0")} kPa ({_m.CanCuSucChiuTai})")}.", "ketCau.diaChat");
        }

        private string TenTruc(double x) => _l.TrucNgang.OrderBy(t => Math.Abs(t.ToaDo - x)).First().Ten;
    }

    internal static class CotKcMoRong
    {
        public static LoaiCot Loai(this CotKc c) => c.Cot.Loai;
    }
}
