using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Bố trí cửa thoát hiểm dọc nhà, kể cả cửa người dùng kéo sang chỗ khác. Cửa sổ bố trí sau nên tự tránh.</summary>
    public sealed partial class BoTriKienTruc
    {
        /// <summary>Cửa thoát hiểm nhường gian cho khu vệ sinh thì khoảng cách giữa hai cửa được quá giới hạn cấu hình chừng này lần.
        /// Giới hạn đó để chia đều cửa; khoảng cách thoát nạn theo quy chuẩn kiểm tra riêng.</summary>
        private const double NoiKhoangCua = 1.1;

        private void DatCuaThoat(BoTriCuaTuDong cfg, List<(double A, double B)> buoc, string nguon)
        {
            int n = Math.Max(1, (int)Math.Ceiling(L / cfg.CuaThoatHiem.KhoangCachToiDa - 1e-9));
            var viec = _mat.Where(x => x.TheoX).SelectMany(m => Enumerable.Range(1, n).Select(thu => (M: m, Thu: thu, Doi: _kt.DoiCuaDi.FindIndex(d => d.Truc == m.Truc && d.Thu == thu)))).ToList();
            foreach (var (m, thu, _) in viec.Where(v => v.Doi < 0)) TuDat(m, thu);
            foreach (var (m, thu, i) in viec.Where(v => v.Doi >= 0))
            {
                if (DatCuaThoatDoi(cfg, _kt.DoiCuaDi[i], nguon) is not string lyDo) continue;
                _tb.CanhBao($"kienTruc.doiCuaDi[{i}]", $"Cửa đi đã dời sang trục {_kt.DoiCuaDi[i].SangTruc}, gian {_kt.DoiCuaDi[i].SangTuTruc}: {lyDo}. Cửa về chỗ phần mềm bố trí.");
                TuDat(m, thu);
            }

            void TuDat(Mat m, int thu)
            {
                // Có khu vệ sinh chiếm gian của cửa thì ưu tiên chỗ mới vẫn cách cửa hai bên (hoặc đầu nhà) không quá giới hạn, không có mới lấy gian gần nhất.
                if (_kq.KhuVeSinh.Any(k => k.Truc == m.Truc) && Thu(m, thu, true)) return;
                Thu(m, thu, false);
            }

            double Muc(int thu) => L * (2 * thu - 1) / (2 * n);

            bool Thu(Mat m, int thu, bool giuKhoang)
            {
                var co = CoCuaThoat(cfg, m.Truc, thu);
                double muc = Muc(thu), gh = cfg.CuaThoatHiem.KhoangCachToiDa * NoiKhoangCua, nuaGian = buoc.Max(x => x.B - x.A) / 2;
                // Cửa kế bên chưa đặt thì coi như lệch được nửa gian so với vị trí chia đều.
                double Xa(double s, int k) => k < 1 ? s : k > n ? L - s : _kq.Cua.FirstOrDefault(c => c.SoThuTu == (m.Truc, k)) is { } c ? Math.Abs(c.Tam.X - s) : Math.Abs(Muc(k) - s) - nuaGian;
                foreach (var (a, b) in buoc.OrderBy(x => Math.Abs((x.A + x.B) / 2 - muc)))
                {
                    if (LyDoVuong(m, a, b, boWcTheoNguoi: true) != null) continue;
                    var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                    var (fa, fb) = KhoangTrong(w, a, b);
                    double r = Math.Min(co.Rong, LamXuong100(fb - fa));
                    if (r < cfg.RongToiThieu) continue;
                    // Bước đủ rộng: cửa đi đặt cạnh cột như bản vẽ mẫu, chừa giữa bước cho cửa sổ.
                    double tam = Lam50((fa + fb) / 2), canh = Lam50(Math.Max(fa + 500, a + 1050) + r / 2);
                    if (canh + r / 2 + 300 <= (a + b) / 2 - cfg.CuaSoDocNha.Rong / 2) tam = canh;
                    // Khu vệ sinh theo số người có thể chung gian với cửa: chỉ xét đúng chỗ cửa, vướng thì nép cửa về cột phía bên kia khu.
                    var ung = new List<double> { tam };
                    if (_kq.KhuVeSinh.Any(k => k.Truc == m.Truc && k.X1 > a && k.X0 < b)) { double ho = _q.GioiHanCua.KhoangHoMepCot + r / 2; ung.Add(Math.Ceiling(fa + ho)); ung.Add(Math.Floor(fb - ho)); }
                    foreach (double s in ung)
                    {
                        if (Vuong(m, s - r / 2, s + r / 2) || _kq.KhuVeSinh.Any(k => k.Truc == m.Truc && k.X1 > s - r / 2 - BenCuaWc + 1 && k.X0 < s + r / 2 + BenCuaWc - 1)) continue;
                        if (giuKhoang && (Xa(s, thu - 1) > gh || Xa(s, thu + 1) > gh)) continue;
                        TaoCua(LoaiCua.CuaThoatHiem, r, co.Cao, 0, w, s, 1, nguon, true, HuongMoCua.RaNgoai).SoThuTu = (m.Truc, thu);
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>Đặt cửa thoát ở chỗ người dùng chọn. Trả về lý do nếu không đặt được, null là đã đặt.</summary>
        private string? DatCuaThoatDoi(BoTriCuaTuDong cfg, DoiCuaDiKhaiBao d, string nguon)
        {
            var m = _mat.FirstOrDefault(x => x.Truc == d.SangTruc);
            var t = m == null ? new List<Truc>() : TrucGian(m);
            int k = t.FindIndex(x => x.Ten == d.SangTuTruc);
            if (m == null || k < 0 || k >= t.Count - 1) return "không còn gian này";
            var co = CoCuaThoat(cfg, d.Truc, d.Thu);
            double s = d.Cach is double c ? t[k].ToaDo + c : Math.Round((t[k].ToaDo + t[k + 1].ToaDo) / 2), r = co.Rong, a = s - r / 2, b = s + r / 2;
            if (a < t[0].ToaDo || b > t[t.Count - 1].ToaDo) return "ra ngoài tường";
            if (LyDoVuong(m, a, b) is string v) return "vướng " + v;
            var w = TuongMat(m, s);
            if (w == null) return "chỗ này không có tường bao";
            if (CotChan(w).Any(q => q.B > a + 1 && q.A < b - 1)) return "vướng cột";
            TaoCua(LoaiCua.CuaThoatHiem, r, co.Cao, 0, w, s, 1, nguon, true, HuongMoCua.RaNgoai).SoThuTu = (d.Truc, d.Thu);
            return null;
        }

        private bool LaCuaDiDoi(CuaDinhVi c) => c.SoThuTu is { } so && _kt.DoiCuaDi.Any(d => (d.Truc, d.Thu) == so);

        /// <summary>Cửa sổ thu lại để nằm cạnh cửa đi kéo tới không hẹp hơn chừng này, mm.</summary>
        private const double RongCuaSoNepToiThieu = 1200;

        /// <summary>Cửa sổ tầng 1 đã nép sang bên vì cửa đi kéo tới: không lặp lên các tầng trên, tầng trên vẫn mở cửa sổ giữa ô.</summary>
        private readonly HashSet<CuaDinhVi> _cuaSoNep = new();
        private void TaoCuaSoTranhCua((double S, double R, bool Nep) cho, CuaDinhVi c) { if (cho.Nep) _cuaSoNep.Add(c); }

        /// <summary>Chỗ cho cửa sổ rộng <paramref name="r"/> tim <paramref name="s0"/> trong khoảng tường trống [fa, fb]. Vướng cửa đi người dùng kéo tới thì nép sang bên
        /// còn rộng nhất, hẹp quá thì thu lại nhưng không dưới <paramref name="rMin"/>; null khi không còn chỗ.</summary>
        private (double S, double R, bool Nep)? ChoCuaSo(Mat m, double fa, double fb, double s0, double r, double rMin)
        {
            const double ho = 300;
            if (!Vuong(m, s0 - r / 2 - ho, s0 + r / 2 + ho)) return (s0, r, false);
            var cua = DaDung(m).Where(d => d.B > fa && d.A < fb).OrderBy(d => d.A).ToList();
            var trong = new List<(double A, double B)>(); double dau = fa;
            foreach (var d in cua) { trong.Add((dau + ho, d.A - ho)); dau = Math.Max(dau, d.B); }
            trong.Add((dau + ho, fb - ho));
            var ung = trong.Select(k => (k.A, k.B, R: Math.Min(r, LamXuong100(k.B - k.A)))).Where(k => k.R >= rMin)
                .Select(k => (S: Math.Round(Math.Max(k.A + k.R / 2, Math.Min(k.B - k.R / 2, s0))), k.R)).Where(k => !Vuong(m, k.S - k.R / 2, k.S + k.R / 2))
                .OrderByDescending(k => k.R).ThenBy(k => Math.Abs(k.S - s0)).ToList();
            return ung.Count == 0 ? null : (ung[0].S, ung[0].R, true);
        }

        /// <summary>Cửa đi người dùng dời chiếm chỗ cửa sổ tầng 1 thì ô tường đó không còn cửa sổ để lặp lên trên: các tầng trên vẫn mở cửa sổ như ô bên cạnh.</summary>
        private void CuaSoTrenCuaDiDoi(BoTriCuaTuDong cfg, string nguon)
        {
            foreach (var d in _kt.DoiCuaDi)
            {
                var c = _kq.Cua.FirstOrDefault(x => x.SoThuTu == (d.Truc, d.Thu));
                var m = c == null ? null : _mat.FirstOrDefault(x => x.Truc == c.Tuong!.Truc);
                if (m == null) continue;
                double s = DocTuong(c!.Tuong!, c.Tam);
                var o = Enumerable.Range(0, TrucGian(m).Count - 1).SelectMany(g => OTrongGian(m, g)).FirstOrDefault(x => s > x.A && s < x.B);
                if (o.B <= o.A || _kq.Cua.Any(x => !_cuaSoNep.Contains(x) && x.Loai is LoaiCua.CuaSo or LoaiCua.Louver && x.Tang <= 2 && x.Tuong == c.Tuong && DocTuong(x.Tuong!, x.Tam) is var q && q > o.A && q < o.B)) continue;
                CuaSoTrenCuaCuon(m, new[] { o }, m.TheoX ? cfg.CuaSoDocNha.Rong : _kt.MauCua.CuaSo.Rong, nguon);
            }
        }
    }
}
