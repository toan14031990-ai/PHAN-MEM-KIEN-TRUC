using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        // ───────────────────────────── cửa khai báo ─────────────────────────────

        private void DatCuaKhaiBao()
        {
            for (int i = 0; i < _kt.Cua.Count; i++)
            {
                var c = _kt.Cua[i];
                string p = $"kienTruc.cua[{i}]";
                if (c.Loai == LoaiCua.CuaTroi) { _tb.Loi(p + ".loai", "Cửa trời tự bố trí theo \"khoiNha.cuaTroi\": true, không khai báo trong danh sách cửa."); continue; }
                if (c.Rong <= 0) { _tb.Loi(p + ".rong", "Bề rộng cửa phải lớn hơn 0 (mm)."); continue; }
                if (c.Cao <= 0) { _tb.Loi(p + ".cao", "Chiều cao cửa phải lớn hơn 0 (mm)."); continue; }
                var chu = _kq.Tuong.Where(w => w.Truc == c.Truc && w.CoTang(c.Tang)).ToList();
                if (chu.Count == 0)
                {
                    var co = _kq.Tuong.Where(w => w.CoTang(c.Tang) && w.Truc != "").Select(w => w.Truc).Distinct();
                    _tb.Loi(p + ".truc", $"Không có tường/vách nào trên trục '{c.Truc}' ở tầng {c.Tang}. Các trục có tường: {string.Join(", ", co)}.");
                    continue;
                }
                bool ngang = chu[0].Ngang;
                var ds = ngang ? _l.TrucNgang : _l.TrucDoc;
                var moc = ds.FirstOrDefault(t => t.Ten == c.TuTruc);
                if (moc == null) { _tb.Loi(p + ".tuTruc", $"Không có trục mốc '{c.TuTruc}' vuông góc với trục {c.Truc}. Các trục hợp lệ: {string.Join(", ", ds.Select(t => t.Ten))}."); continue; }
                double s;
                if (c.KhoangCach is double kc) s = moc.ToaDo + kc;
                else
                {
                    var ke = ds.Where(t => t.ToaDo > moc.ToaDo + 0.5).OrderBy(t => t.ToaDo).FirstOrDefault();
                    if (ke == null) { _tb.Loi(p + ".khoangCach", $"Trục {moc.Ten} là trục cuối: cần nhập khoảng cách từ trục mốc đến tim cửa."); continue; }
                    s = (moc.ToaDo + ke.ToaDo) / 2;
                }
                var w = chu.FirstOrDefault(x => { double v = x.ThamSo(ngang ? new Diem2(s, x.Dau.Y) : new Diem2(x.Dau.X, s)); return v >= 0 && v <= x.ChieuDai; });
                if (w == null) { _tb.Loi(p + ".khoangCach", $"Tim cửa tại {DinhDang.Mm(s)} (cách trục {moc.Ten} {DinhDang.Mm(s - moc.ToaDo)}) nằm ngoài các đoạn tường trên trục {c.Truc}."); continue; }
                var cua = TaoCua(c.Loai, c.Rong, c.Cao, c.CaoDoBau, w, s, c.Tang, p, false, c.HuongMo, c.BanLe, c.VatLieu);
                if (!string.IsNullOrWhiteSpace(c.Ma)) { cua.Ma = c.Ma!.Trim(); cua.MaNguoiDung = true; }
            }
        }

        // ───────────────────────────── tự bố trí cửa xưởng ─────────────────────────────

        private List<(double A, double B)> DaDung(Mat m) =>
            _kq.Cua.Where(c => c.Tang == 1 && c.Tuong != null && c.Tuong.Loai == LoaiTuong.BaoChe && c.Tuong.Truc == m.Truc)
                .Select(c => { double s = DocTuong(c.Tuong!, c.Tam); return (s - c.Rong / 2, s + c.Rong / 2); }).ToList();

        private bool Vuong(Mat m, double a, double b)
        {
            if (DaDung(m).Any(d => d.B > a + 1 && d.A < b - 1)) return true;
            // Khu vệ sinh sát mặt này: không đặt cửa xưởng sau khu vệ sinh.
            foreach (var (x0, y0, x1, y1) in _khuWc)
            {
                bool sat = m.TheoX ? Math.Abs(y0 - m.ToaDoTruc) < 1 || Math.Abs(y1 - m.ToaDoTruc) < 1 : Math.Abs(x0 - m.ToaDoTruc) < 1 || Math.Abs(x1 - m.ToaDoTruc) < 1;
                double s0 = m.TheoX ? x0 : y0, s1 = m.TheoX ? x1 : y1;
                if (sat && s1 > a + 1 && s0 < b - 1) return true;
            }
            if (VuongBuongThang(m, a, b)) return true;
            return KhoangVanPhongTrenMat(m) is var vp && vp.HasValue && vp.Value.S1 > a + 1 && vp.Value.S0 < b - 1;
        }

        /// <summary>Buồng thang sát mặt này: không đặt cửa sổ, cửa cuốn sau vế thang.</summary>
        private bool VuongBuongThang(Mat m, double a, double b)
        {
            if (_kq.NhieuTang != null)
                foreach (var t in _kq.NhieuTang.Buong)
                {
                    double kc = m.TheoX ? Math.Min(Math.Abs(t.Y0 - m.ToaDoTruc), Math.Abs(t.Y1 - m.ToaDoTruc)) : Math.Min(Math.Abs(t.X0 - m.ToaDoTruc), Math.Abs(t.X1 - m.ToaDoTruc));
                    if (kc < 2000 && (m.TheoX ? t.X1 : t.Y1) > a + 1 && (m.TheoX ? t.X0 : t.Y0) < b - 1) return true;
                }
            return false;
        }

        private TuongDinhVi? TuongMat(Mat m, double s) =>
            _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == m.Truc && w.CoTang(1))
                .FirstOrDefault(w => { double v = w.ThamSo(m.TheoX ? new Diem2(s, w.Dau.Y) : new Diem2(w.Dau.X, s)); return v >= 0 && v <= w.ChieuDai; });

        /// <summary>Quy tắc cửa tự bố trí sau khi thay bằng kích thước người dùng nhập (kienTruc.mauCua).</summary>
        private BoTriCuaTuDong CfgCua()
        {
            var g = _q.BoTriCuaTuDong; var m = _kt.MauCua;
            KichThuocCua K(KichThuocCua k, MotMauCua u) => new() { Rong = u.Rong ?? k.Rong, Cao = u.Cao ?? k.Cao, CaoDoBau = k.CaoDoBau, KhoangCachToiDa = k.KhoangCachToiDa, CaoDoBauCachDinhCot = k.CaoDoBauCachDinhCot, RongDai = k.RongDai };
            return new BoTriCuaTuDong
            {
                CuaCuonDauHoi = K(g.CuaCuonDauHoi, m.CuaCuon), CuaThoatHiem = K(g.CuaThoatHiem, m.CuaDi), CuaSoDocNha = K(g.CuaSoDocNha, m.CuaSo),
                LouverDocNha = g.LouverDocNha, CuaSoTrenDocNha = g.CuaSoTrenDocNha, CaoMauDinhTuong = g.CaoMauDinhTuong, CaoMauTuongXay = g.CaoMauTuongXay,
                LouverDauHoi = g.LouverDauHoi, CuaTroi = g.CuaTroi, RongToiThieu = g.RongToiThieu,
            };
        }

        /// <summary>Chỗ trống lớn nhất cho đỉnh cửa ở tầng <paramref name="tang"/> trên mặt <paramref name="theoX"/> (dọc nhà) hoặc đầu hồi: đáy dầm sàn tầng trên,
        /// tầng trên cùng thì dưới đỉnh cột 600 (dầm / xà gồ mép mái).</summary>
        private double DinhCuaToiDa(int tang, bool theoX)
        {
            var n = _kq.NhieuTang;
            if (n != null && tang < n.SoTang)
                return Math.Floor((_ct.KhoiNha.NhieuTang!.CaoDoSan(tang + 1) - _ct.KhoiNha.NhieuTang.CaoDoSan(tang) - n.DaySan - (theoX ? n.DamPhuH : n.DamChinhH)) / 50 + 1e-9) * 50;
            return Math.Floor((_ct.KhoiNha.CaoDoDinhCot - (n != null ? _ct.KhoiNha.NhieuTang!.CaoDoSan(tang) : 0) - 600) / 50 + 1e-9) * 50;
        }

        private readonly List<string> _cuonThu = new();
        /// <summary>Đặt cửa cuốn theo kích thước mong muốn, thu lại cho lọt giữa hai cột và dưới dầm; ghi lại để báo gộp một dòng.</summary>
        private void TaoCuaCuon(KichThuocCua mong, double r, Mat m, TuongDinhVi w, double tam, string nguon)
        {
            double cao = Math.Min(mong.Cao, DinhCuaToiDa(1, m.TheoX));
            var c = TaoCua(LoaiCua.CuaCuon, r, cao, 0, w, tam, 1, nguon, true);
            if (r < mong.Rong - 1 || cao < mong.Cao - 1) _cuonThu.Add($"{c.ViTri.Split(',')[0]} {r:0}×{cao:0}");
        }

        /// <summary>Tâm cửa: đúng giữa hai tim cột nếu cửa nằm lọt giữa hai mép cột, không thì giữa khoảng trống.</summary>
        private static double TamO(double a, double b, double fa, double fb, double r)
        {
            double g = (a + b) / 2;
            return Lam50(g - r / 2 >= fa - 1 && g + r / 2 <= fb + 1 ? g : (fa + fb) / 2);
        }

        private void TuDongBoTriCua()
        {
            var cfg = CfgCua();
            _cuonThu.Clear();
            const string nguon = "kienTruc.cua (tự bố trí)";
            var doc = _l.TrucDocChinh.ToList();
            var ngang = _l.TrucNgangChinh.ToList();
            int truoc = _kq.Cua.Count;

            // Ô tường đầu hồi: giữa trục dọc và cột hồi của từng nhịp.
            List<(double A, double B, int Nhip)> OHoi(Mat m)
            {
                var kq = new List<(double, double, int)>();
                for (int j = 0; j + 1 < doc.Count; j++)
                {
                    var ys = new List<double> { doc[j].ToaDo, doc[j + 1].ToaDo };
                    ys.AddRange(_cot.Where(c => c.Loai == LoaiCot.Hoi && c.TrucNgang == m.Truc && c.Y > doc[j].ToaDo + 1 && c.Y < doc[j + 1].ToaDo - 1).Select(c => c.Y));
                    ys = ys.Distinct().OrderBy(y => y).ToList();
                    for (int k = 0; k + 1 < ys.Count; k++) kq.Add((ys[k], ys[k + 1], j));
                }
                return kq;
            }

            // Nhà từ 3 nhịp trở lên bố trí theo bản vẽ mẫu xưởng 78 × 33 m: cửa cuốn ở nhịp biên đầu hồi, nhịp giữa mở cửa sổ lớn,
            // thêm cửa cuốn trên hai mặt dọc (bước thứ ba của mặt đầu, bước cuối của mặt sau).
            bool theoMau = doc.Count >= 4;

            // 1. Cửa cuốn đầu hồi: mỗi nhịp một cửa ở ô gần giữa nhịp.
            foreach (var m in _mat.Where(x => !x.TheoX))
            {
                var o = OHoi(m);
                foreach (var nhom in o.GroupBy(x => x.Nhip))
                {
                    if (theoMau && nhom.Key > 0 && nhom.Key < doc.Count - 2)
                    {
                        foreach (var (a, b, _) in nhom)
                        {
                            var ws = TuongMat(m, (a + b) / 2); if (ws == null || Vuong(m, a, b)) continue;
                            var (ga, gb) = KhoangTrong(ws, a, b);
                            double rs = Math.Min(_kt.MauCua.CuaSo.Rong ?? 8000, LamXuong100(gb - ga - 2 * 300));
                            if (rs < 1500) continue;
                            TaoCua(LoaiCua.CuaSo, rs, cfg.CuaSoDocNha.Cao, cfg.CuaSoDocNha.CaoDoBau > 0 ? cfg.CuaSoDocNha.CaoDoBau : DinhXayChoCuaSo(ws, cfg.CuaSoDocNha.Cao), ws, TamO(a, b, ga, gb, rs), 1, nguon, true);
                        }
                        continue;
                    }
                    double giua = (doc[nhom.Key].ToaDo + doc[nhom.Key + 1].ToaDo) / 2;
                    foreach (var (a, b, _) in nhom.OrderBy(x => Math.Abs((x.A + x.B) / 2 - giua)))
                    {
                        if (Vuong(m, a, b)) continue;
                        var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                        var (fa, fb) = KhoangTrong(w, a, b);
                        double r = Math.Min(cfg.CuaCuonDauHoi.Rong, LamXuong100(fb - fa - 200)); // chừa 100 mỗi bên đến mặt cột cho ray cửa
                        if (r < cfg.RongToiThieu) continue;
                        TaoCuaCuon(cfg.CuaCuonDauHoi, r, m, w, Lam50((fa + fb) / 2), nguon);
                        if (theoMau) CuaSoTrenCuaCuon(m, nhom.Select(x => (x.A, x.B)), _kt.MauCua.CuaSo.Rong, nguon);
                        break;
                    }
                }
            }

            // 2. Cửa thoát hiểm dọc nhà: khoảng cách giữa các cửa không quá giá trị cấu hình.
            var buoc = new List<(double A, double B)>();
            for (int i = 0; i + 1 < ngang.Count; i++) buoc.Add((ngang[i].ToaDo, ngang[i + 1].ToaDo));
            if (theoMau)
                foreach (var (m, i) in _mat.Where(x => x.TheoX).Select((m, i) => (m, i == 0 ? Math.Min(2, buoc.Count - 1) : buoc.Count - 1)))
                {
                    var (a, b) = buoc[i];
                    if (_kq.NhieuTang?.DocXe?.Truc == m.Truc || Vuong(m, a, b)) continue;
                    var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                    var (fa, fb) = KhoangTrong(w, a, b);
                    double r = Math.Min(cfg.CuaCuonDauHoi.Rong, LamXuong100(fb - fa - 200)); // chừa 100 mỗi bên đến mặt cột cho ray cửa
                    if (r < 3000) continue;
                    TaoCuaCuon(cfg.CuaCuonDauHoi, r, m, w, TamO(a, b, fa, fb, r), nguon);
                    CuaSoTrenCuaCuon(m, new[] { (a, b) }, cfg.CuaSoDocNha.Rong, nguon);
                }
            foreach (var m in _mat.Where(x => x.TheoX))
            {
                int n = Math.Max(1, (int)Math.Ceiling(L / cfg.CuaThoatHiem.KhoangCachToiDa - 1e-9));
                for (int k = 0; k < n; k++)
                {
                    double muc = L * (2 * k + 1) / (2 * n);
                    foreach (var (a, b) in buoc.OrderBy(x => Math.Abs((x.A + x.B) / 2 - muc)))
                    {
                        if (Vuong(m, a, b)) continue;
                        var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                        var (fa, fb) = KhoangTrong(w, a, b);
                        double r = Math.Min(cfg.CuaThoatHiem.Rong, LamXuong100(fb - fa));
                        if (r < cfg.RongToiThieu) continue;
                        // Bước đủ rộng: cửa đi đặt cạnh cột như bản vẽ mẫu, chừa giữa bước cho cửa sổ.
                        double tam = Lam50((fa + fb) / 2), canh = Lam50(Math.Max(fa + 500, a + 1050) + r / 2);
                        if (canh + r / 2 + 300 <= (a + b) / 2 - cfg.CuaSoDocNha.Rong / 2) tam = canh;
                        TaoCua(LoaiCua.CuaThoatHiem, r, cfg.CuaThoatHiem.Cao, 0, w, tam, 1, nguon, true, HuongMoCua.RaNgoai);
                        break;
                    }
                }
            }

            // 3. Cửa sổ dọc nhà (mẫu A01.LQ.XUONG 1): mỗi bước cột còn trống một cột cửa giữa bước gồm cửa sổ dưới (bậu = đỉnh tường xây),
            //    louver giữa và cửa sổ trên cánh lật; cao độ louver / cửa trên co giãn theo tỷ lệ chiều cao tường so với mẫu.
            bool motTang = _ct.KhoiNha.NhieuTang == null;
            foreach (var m in _mat.Where(x => x.TheoX))
                foreach (var (a, b) in buoc)
                {
                    var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                    var (fa, fb) = KhoangTrong(w, a, b);
                    double r = Math.Min(cfg.CuaSoDocNha.Rong, LamXuong100(fb - fa - 2 * 300));
                    if (r < cfg.RongToiThieu) continue;
                    double s0 = TamO(a, b, fa, fb, r);
                    if (Vuong(m, s0 - r / 2 - 300, s0 + r / 2 + 300)) continue;
                    double zXay = DinhXayChoCuaSo(w, cfg.CuaSoDocNha.Cao);
                    double bauDuoi = cfg.CuaSoDocNha.CaoDoBau > 0 ? cfg.CuaSoDocNha.CaoDoBau : zXay;
                    TaoCua(LoaiCua.CuaSo, r, cfg.CuaSoDocNha.Cao, bauDuoi, w, s0, 1, nguon, true);
                    if (!motTang) continue;
                    double H = _ct.KhoiNha.CaoDoDinhCot;
                    double Z(double zMau) => Math.Round((zXay + (zMau - cfg.CaoMauTuongXay) * (H - zXay) / Math.Max(1, cfg.CaoMauDinhTuong - cfg.CaoMauTuongXay)) / 50) * 50;
                    double dinhDuoi = bauDuoi + cfg.CuaSoDocNha.Cao;
                    double bauLvd = Z(cfg.LouverDocNha.CaoDoBau), bauTren = Z(cfg.CuaSoTrenDocNha.CaoDoBau);
                    bool coLv = bauLvd >= dinhDuoi + 600 && bauLvd + cfg.LouverDocNha.Cao <= H - 600;
                    bool coTren = bauTren >= (coLv ? bauLvd + cfg.LouverDocNha.Cao : dinhDuoi) + 600 && bauTren + cfg.CuaSoTrenDocNha.Cao <= H - 600;
                    // Không đủ chỗ ở cao độ tỷ lệ: đặt louver giữa khoảng cửa dưới – cửa trên nếu vừa.
                    if (!coLv && coTren && bauTren - dinhDuoi >= cfg.LouverDocNha.Cao + 1000)
                    {
                        bauLvd = Math.Round(((dinhDuoi + bauTren - cfg.LouverDocNha.Cao) / 2) / 50) * 50; coLv = true;
                    }
                    if (coLv) TaoCua(LoaiCua.Louver, Math.Min(r, cfg.LouverDocNha.Rong), cfg.LouverDocNha.Cao, bauLvd, w, s0, 1, nguon + " (louver dọc nhà)", true);
                    if (coTren)
                    {
                        var c = TaoCua(LoaiCua.CuaSo, Math.Min(r, cfg.CuaSoTrenDocNha.Rong), cfg.CuaSoTrenDocNha.Cao, bauTren, w, s0, 1, nguon + " (cửa sổ trên, cánh lật)", true);
                        c.VatLieu = "Cửa sổ nhôm kính, ô giữa cánh lật";
                    }
                }

            // 4. Louver đầu hồi: mỗi ô tường hồi còn trống.
            double bauLv = _ct.KhoiNha.CaoDoDinhCot - cfg.LouverDauHoi.CaoDoBauCachDinhCot;
            foreach (var m in _mat.Where(x => !x.TheoX))
                foreach (var (a, b, _) in OHoi(m))
                {
                    if (Vuong(m, a, b)) continue;
                    var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                    var (fa, fb) = KhoangTrong(w, a, b);
                    double r = Math.Min(cfg.LouverDauHoi.Rong, LamXuong100(fb - fa - 2 * 300));
                    if (r < cfg.RongToiThieu) continue;
                    // Xưởng nhiều tầng: louver nằm trong tầng nào thì thuộc mặt bằng tầng đó, cao độ bậu tính từ sàn tầng.
                    int tLv = 1;
                    if (NT is { } nt) while (tLv < nt.SoTang && w.CoTang(tLv + 1) && nt.CaoDoSan(tLv + 1) <= bauLv) tLv++;
                    TaoCua(LoaiCua.Louver, r, cfg.LouverDauHoi.Cao, tLv > 1 ? bauLv - NT!.CaoDoSan(tLv) : bauLv, w, Lam50((fa + fb) / 2), tLv, nguon, true);
                }
            if (_cuonThu.Count > 0)
                // Kích thước người dùng nhập mà phải thu thì cảnh báo; kích thước mặc định tự thu chỉ là thông tin.
                _tb.Add(new ThongBao(_kt.MauCua.CuaCuon.Rong != null || _kt.MauCua.CuaCuon.Cao != null ? MucDo.CanhBao : MucDo.ThongTin, "kienTruc.mauCua.cuaCuon", $"Cửa cuốn {cfg.CuaCuonDauHoi.Rong:0}×{cfg.CuaCuonDauHoi.Cao:0} không lọt giữa hai cột hoặc dưới dầm sàn, đã thu còn (rộng×cao): {string.Join("; ", _cuonThu.Distinct())}."));
            _tb.ThongTin("kienTruc.cua", $"Tự bố trí {_kq.Cua.Count - truoc} cửa: cửa cuốn đầu hồi theo nhịp, cửa thoát hiểm dọc nhà cách nhau ≤ {DinhDang.Met(cfg.CuaThoatHiem.KhoangCachToiDa)}, cửa sổ dọc nhà và louver đầu hồi theo bước cột.");
        }

        /// <summary>Cửa trời: hai dãy lá chớp dọc theo mỗi cửa trời của mái (mốc 3), mỗi bước cột một cửa; chân cửa ở mặt mái.</summary>
        private void DatCuaTroi()
        {
            var ngang = _l.TrucNgangChinh.ToList();
            foreach (var ct in _kq.Mai.CuaTroi)
            {
                var truc = _l.TrucDocChinh.OrderBy(t => Math.Abs(t.ToaDo - ct.YTim)).ToList();
                var doc = _l.TrucDocChinh.ToList();
                var tr = doc.Where(t => t.ToaDo <= ct.YTim).LastOrDefault(); var sa = doc.Where(t => t.ToaDo > ct.YTim).FirstOrDefault();
                string nhip = tr != null && sa != null ? $"{tr.Ten}–{sa.Ten}" : truc[0].Ten;
                foreach (var (y, n) in new[] { (ct.YTim - ct.Rong / 2, 1), (ct.YTim + ct.Rong / 2, -1) })
                    for (int i = 0; i + 1 < ngang.Count; i++)
                    {
                        double a = ngang[i].ToaDo, b = ngang[i + 1].ToaDo;
                        if (a < ct.X0 - 1 || b > ct.X1 + 1) continue;
                        var c = new CuaDinhVi
                        {
                            Loai = LoaiCua.CuaTroi, Rong = b - a, Cao = ct.Cao, CaoDoBau = Math.Round(ct.ZChan), VatLieu = _q.VatLieuCua(LoaiCua.CuaTroi),
                            Tam = new Diem2((a + b) / 2, y), Huong = new Diem2(1, 0), PhapTuyenTrong = new Diem2(0, n), Day = 100, Tang = 1, TuDong = true,
                            Nguon = _kt.Mai?.CuaTroi != null ? "kienTruc.mai.cuaTroi" : "khoiNha.cuaTroi", ViTri = $"mái nhịp {nhip}, ô {ngang[i].Ten}–{ngang[i + 1].Ten}",
                        };
                        _kq.Cua.Add(c);
                    }
            }
        }

        // ───────────────────────────── mã cửa và thống kê ─────────────────────────────

        private static readonly LoaiCua[] ThuTuLoai = { LoaiCua.CuaDi2Canh, LoaiCua.CuaDi1Canh, LoaiCua.CuaThoatHiem, LoaiCua.CuaCuon, LoaiCua.CuaTruot, LoaiCua.CuaSo, LoaiCua.Louver, LoaiCua.CuaTroi };

        /// <summary>Gom cửa cùng loại, kích thước, cao độ bậu, vật liệu, chiều dày tường vào một mã. Mã người dùng giữ nguyên; mã tự sinh đánh số tiếp theo tiền tố.</summary>
        private void GanMaCua()
        {
            var daDung = new HashSet<string>(_kq.Cua.Where(c => c.MaNguoiDung).Select(c => c.Ma), StringComparer.OrdinalIgnoreCase);
            object Khoa(CuaDinhVi c) => (c.Loai, Math.Round(c.Rong), Math.Round(c.Cao), Math.Round(c.CaoDoBau), c.VatLieu, Math.Round(c.Day));
            foreach (var g in _kq.Cua.Where(c => c.MaNguoiDung).GroupBy(c => c.Ma))
                if (g.Select(Khoa).Distinct().Count() > 1)
                    _tb.CanhBao(g.First().Nguon + ".ma", $"Mã cửa '{g.Key}' dùng cho các cửa khác loại/kích thước ({string.Join("; ", g.Select(c => $"{c.Rong:0}×{c.Cao:0} tại {c.ViTri}").Distinct())}): thống kê sẽ gộp sai, nên đặt mã riêng.");

            var nhom = _kq.Cua.Where(c => !c.MaNguoiDung).GroupBy(Khoa)
                .OrderBy(g => _q.TienTo(g.First().Loai)).ThenBy(g => Array.IndexOf(ThuTuLoai, g.First().Loai))
                .ThenByDescending(g => g.First().Rong).ThenByDescending(g => g.First().Cao).ThenBy(g => g.First().CaoDoBau).ThenBy(g => g.First().Day).ToList();
            var dem = new Dictionary<string, int>();
            foreach (var g in nhom)
            {
                var tt = _q.TienTo(g.First().Loai);
                int so = dem.TryGetValue(tt, out var d) ? d : 0;
                string ma;
                do ma = tt + (++so); while (daDung.Contains(ma));
                dem[tt] = so; daDung.Add(ma);
                foreach (var c in g) c.Ma = ma;
            }

            var tienToThuTu = ThuTuLoai.Select(l => _q.TienTo(l)).Distinct().ToList();
            _kq.ThongKeCua = _kq.Cua.GroupBy(c => c.Ma).Select(g =>
            {
                var f = g.First();
                return new NhomCua { Ma = g.Key, Loai = f.Loai, Rong = f.Rong, Cao = f.Cao, CaoDoBau = f.CaoDoBau, Day = f.Day, VatLieu = f.VatLieu, Cua = g.ToList() };
            })
            .OrderBy(n => { var m = Regex.Match(n.Ma, @"^([^\d]*)(\d*)$"); int i = tienToThuTu.IndexOf(m.Groups[1].Value); return i < 0 ? 99 : i; })
            .ThenBy(n => { var m = Regex.Match(n.Ma, @"(\d+)$"); return m.Success ? int.Parse(m.Value) : 0; })
            .ThenBy(n => n.Ma).ToList();
        }

        // ───────────────────────────── kiểm tra cửa ─────────────────────────────

        private void KiemTraCua()
        {
            var gh = _q.GioiHanCua;
            var ngang = _l.TrucNgang; var docT = _l.TrucDoc;
            foreach (var c in _kq.Cua.Where(x => x.Tuong != null))
            {
                var w = c.Tuong!;
                string dau = $"Cửa {c.Ma} ({c.ViTri})";
                double s = DocTuong(w, c.Tam), a = s - c.Rong / 2, b = s + c.Rong / 2;
                if (c.T - c.Rong / 2 < -1 || c.T + c.Rong / 2 > w.ChieuDai + 1)
                    _tb.CanhBao(c.Nguon, $"{dau}: cửa rộng {DinhDang.Mm(c.Rong)} vượt ra ngoài đoạn tường {w.Ma}.");
                // Vượt bước cột: cửa vắt qua trục chính vuông góc có cột (chỉ với tường trên trục).
                if (w.Loai != LoaiTuong.VachNgan || w.Truc != "")
                {
                    var ds = (w.Ngang ? ngang : docT).Where(t => !t.LaTrucPhu || _cot.Any(q => (w.Ngang ? q.TrucNgang : q.TrucDoc) == t.Ten)).ToList();
                    var vat = ds.Where(t => t.ToaDo > a + 1 && t.ToaDo < b - 1).ToList();
                    if (vat.Count > 0)
                    {
                        var truoc = ds.Where(t => t.ToaDo <= a + 1).OrderBy(t => t.ToaDo).LastOrDefault();
                        var sau = ds.Where(t => t.ToaDo >= b - 1).OrderBy(t => t.ToaDo).FirstOrDefault();
                        string o = truoc != null && sau != null ? $" (ô {truoc.Ten}–{sau.Ten})" : "";
                        _tb.CanhBao(c.Nguon, $"{dau}: cửa rộng {DinhDang.Mm(c.Rong)} vượt bước cột, vắt qua trục {string.Join(", ", vat.Select(t => t.Ten))}{o}.");
                    }
                }
                // Trùng cột.
                var cot = CotChan(w).Where(q => q.B - gh.KhoangHoMepCot > a + 1 && q.A + gh.KhoangHoMepCot < b - 1).Select(q => q.Cot).ToList();
                foreach (var q in cot)
                    _tb.CanhBao(c.Nguon, $"{dau}: lỗ cửa [{a:0} – {b:0}] trùng cột {BoTriCot.MaCot(q.Loai)} tại {q.ViTri}; dời cửa hoặc đổi kích thước.");
                var cotHo = CotChan(w).Where(q => q.B > a + 1 && q.A < b - 1).Select(q => q.Cot).Except(cot).ToList();
                foreach (var q in cotHo)
                    _tb.CanhBao(c.Nguon, $"{dau}: mép cửa cách cột {BoTriCot.MaCot(q.Loai)} tại {q.ViTri} chưa đủ {DinhDang.Mm(gh.KhoangHoMepCot)}.");
                if (c.Loai == LoaiCua.CuaCuon && c.Rong > gh.CuaCuonRongToiDa)
                    _tb.CanhBao(c.Nguon, $"{dau}: cửa cuốn rộng {DinhDang.Mm(c.Rong)} lớn hơn bề rộng cho phép {DinhDang.Mm(gh.CuaCuonRongToiDa)}{(gh.Nguon != "" ? " (" + gh.Nguon + ")" : "")}.");
                if (c.CaoDoBau + c.Cao > _ct.KhoiNha.CaoDoDinhCot)
                    _tb.CanhBao(c.Nguon, $"{dau}: đỉnh cửa {DinhDang.Met(c.CaoDoBau + c.Cao)} cao hơn đỉnh cột {DinhDang.Met(_ct.KhoiNha.CaoDoDinhCot)}.");
            }
            // Cửa chồng nhau trên cùng tường, cùng tầng và cùng dải cao.
            foreach (var g in _kq.Cua.Where(x => x.Tuong != null).GroupBy(x => (x.Tuong, x.Tang)))
            {
                var l = g.OrderBy(x => x.T).ToList();
                for (int i = 0; i < l.Count; i++)
                    for (int j = i + 1; j < l.Count; j++)
                    {
                        var p = l[i]; var q = l[j];
                        bool chongNgang = q.T - q.Rong / 2 < p.T + p.Rong / 2 - 1;
                        bool chongDung = q.CaoDoBau < p.CaoDoBau + p.Cao - 1 && p.CaoDoBau < q.CaoDoBau + q.Cao - 1;
                        if (chongNgang && chongDung) _tb.CanhBao(q.Nguon, $"Cửa {q.Ma} ({q.ViTri}) chồng lên cửa {p.Ma} ({p.ViTri}).");
                    }
            }
        }
    }
}
