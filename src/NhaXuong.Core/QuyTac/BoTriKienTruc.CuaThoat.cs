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
                double muc = L * (2 * thu - 1) / (2 * n);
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
                    TaoCua(LoaiCua.CuaThoatHiem, r, cfg.CuaThoatHiem.Cao, 0, w, tam, 1, nguon, true, HuongMoCua.RaNgoai).SoThuTu = (m.Truc, thu);
                    break;
                }
            }
        }

        /// <summary>Đặt cửa thoát ở chỗ người dùng chọn. Trả về lý do nếu không đặt được, null là đã đặt.</summary>
        private string? DatCuaThoatDoi(BoTriCuaTuDong cfg, DoiCuaDiKhaiBao d, string nguon)
        {
            var m = _mat.FirstOrDefault(x => x.Truc == d.SangTruc);
            var t = m == null ? new List<Truc>() : TrucGian(m);
            int k = t.FindIndex(x => x.Ten == d.SangTuTruc);
            if (m == null || k < 0 || k >= t.Count - 1) return "không còn gian này";
            double s = d.Cach is double c ? t[k].ToaDo + c : Math.Round((t[k].ToaDo + t[k + 1].ToaDo) / 2), r = cfg.CuaThoatHiem.Rong, a = s - r / 2, b = s + r / 2;
            if (a < t[0].ToaDo || b > t[t.Count - 1].ToaDo) return "ra ngoài tường";
            if (LyDoVuong(m, a, b) is string v) return "vướng " + v;
            var w = TuongMat(m, s);
            if (w == null) return "chỗ này không có tường bao";
            if (CotChan(w).Any(q => q.B > a + 1 && q.A < b - 1)) return "vướng cột";
            TaoCua(LoaiCua.CuaThoatHiem, r, cfg.CuaThoatHiem.Cao, 0, w, s, 1, nguon, true, HuongMoCua.RaNgoai).SoThuTu = (d.Truc, d.Thu);
            return null;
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
                if (o.B <= o.A || _kq.Cua.Any(x => x.Loai is LoaiCua.CuaSo or LoaiCua.Louver && x.Tang <= 2 && x.Tuong == c.Tuong && DocTuong(x.Tuong!, x.Tam) is var q && q > o.A && q < o.B)) continue;
                CuaSoTrenCuaCuon(m, new[] { o }, m.TheoX ? cfg.CuaSoDocNha.Rong : _kt.MauCua.CuaSo.Rong, nguon);
            }
        }
    }
}
