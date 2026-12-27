using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Bố trí cửa cuốn tầng 1 theo gian (khoảng giữa hai trục chính trên một mặt nhà), kể cả cửa người dùng kéo sang gian khác.</summary>
    public sealed partial class BoTriKienTruc
    {
        /// <summary>Bề rộng tối thiểu một cửa cuốn dời tay, mm; gian hẹp hơn thì không nhận.</summary>
        private const double RongCuonToiThieu = 2000;

        /// <summary>Các gian (mặt, số thứ tự từ 0) đang có cửa cuốn.</summary>
        private readonly HashSet<(Mat M, int Gian)> _gianCuon = new();

        private List<Truc> TrucGian(Mat m) => (m.TheoX ? _l.TrucNgangChinh : _l.TrucDocChinh).ToList();

        /// <summary>Các ô tường của một gian: cả gian ở mặt dọc; đầu hồi thì chia theo cột hồi.</summary>
        private List<(double A, double B)> OTrongGian(Mat m, int gian)
        {
            var t = TrucGian(m);
            return DoiCuaXuong.ChiaO(_cot, m.Truc, m.TheoX, t[gian].ToaDo, t[gian + 1].ToaDo);
        }

        /// <summary>Đặt cửa cuốn tự bố trí rồi các cửa người dùng dời. Trả về các gian đáng lẽ có cửa cuốn mà không đặt được (để trống, không thay bằng cửa sổ).</summary>
        private HashSet<(Mat M, int Gian)> DatCuaCuon(BoTriCuaTuDong cfg, bool theoMau, string nguon)
        {
            var macDinh = new List<(Mat M, int Gian)>();
            // Đầu hồi: mỗi nhịp một cửa; theo mẫu 78 × 33 m thì chỉ hai nhịp biên.
            int nhip = _l.TrucDocChinh.Count() - 1, buoc = _l.TrucNgangChinh.Count() - 1;
            foreach (var m in _mat.Where(x => !x.TheoX))
                for (int j = 0; j < nhip; j++)
                    if (!theoMau || j == 0 || j == nhip - 1) macDinh.Add((m, j));
            // Theo mẫu có thêm cửa cuốn trên hai mặt dọc: bước thứ ba của mặt đầu, bước cuối của mặt sau.
            if (theoMau)
                foreach (var (m, i) in _mat.Where(x => x.TheoX).Select((m, i) => (m, i == 0 ? Math.Min(2, buoc - 1) : buoc - 1)))
                    if (_kq.NhieuTang?.DocXe?.Truc != m.Truc) macDinh.Add((m, i));

            var doi = new List<(DoiCuaCuonKhaiBao D, (Mat M, int Gian) Goc, string O)>();
            for (int i = 0; i < _kt.DoiCuaCuon.Count; i++)
            {
                var d = _kt.DoiCuaCuon[i]; string o = $"kienTruc.doiCuaCuon[{i}]";
                int k = macDinh.FindIndex(g => g.M.Truc == d.Truc && TrucGian(g.M)[g.Gian].Ten == d.TuTruc);
                if (k < 0) { _tb.CanhBao(o, $"Cửa cuốn đã dời khỏi trục {d.Truc}, gian bắt đầu từ trục {d.TuTruc} không còn trong cách bố trí mới, bỏ qua chỗ dời này."); continue; }
                doi.Add((d, macDinh[k], o));
                macDinh.RemoveAt(k);
            }

            var hong = new HashSet<(Mat, int)>();
            foreach (var g in macDinh)
                if (DatCuonVaoGian(cfg, g.M, g.Gian, null, g.M.TheoX ? 3000 : cfg.RongToiThieu, theoMau, nguon, (g.M.Truc, TrucGian(g.M)[g.Gian].Ten), out _) != null) hong.Add(g);
            foreach (var (d, goc, o) in doi)
            {
                string? lyDo; bool canGiua = true;
                var m = _mat.FirstOrDefault(x => x.Truc == d.SangTruc);
                int gian = m == null ? -1 : TrucGian(m).FindIndex(t => t.Ten == d.SangTuTruc);
                if (m == null || gian < 0 || gian >= TrucGian(m).Count - 1) lyDo = "không còn gian này";
                else lyDo = DatCuonVaoGian(cfg, m, gian, d.O, RongCuonToiThieu, theoMau, nguon, (d.Truc, d.TuTruc), out canGiua);
                if (lyDo != null)
                {
                    _tb.CanhBao(o, $"Không dời được cửa cuốn sang {TenGian(d.SangTruc, d.SangTuTruc, m, gian)}: {lyDo}. Cửa giữ ở chỗ cũ.");
                    if (DatCuonVaoGian(cfg, goc.M, goc.Gian, null, cfg.RongToiThieu, theoMau, nguon, (d.Truc, d.TuTruc), out _) != null) hong.Add(goc);
                }
                else if (!canGiua) _tb.ThongTin(o, $"Cửa cuốn ở {TenGian(d.SangTruc, d.SangTuTruc, m, gian)} không cân giữa hai trục được vì vướng cột, đã đặt giữa khoảng trống giữa hai cột.");
            }
            return hong;
        }

        private string TenGian(string truc, string tuTruc, Mat? m, int gian) =>
            $"trục {truc}, gian {tuTruc}" + (m != null && gian >= 0 && gian + 1 < TrucGian(m).Count ? "–" + TrucGian(m)[gian + 1].Ten : "");

        /// <summary>Đặt một cửa cuốn vào gian, cân giữa hai trục. Trả về lý do nếu không đặt được, null là đã đặt.</summary>
        private string? DatCuonVaoGian(BoTriCuaTuDong cfg, Mat m, int gian, int? o, double rongMin, bool theoMau, string nguon, (string, string) goc, out bool canGiua)
        {
            canGiua = false;
            string khoa = KhoaCuon(goc); var mong = CoRieng(khoa, cfg.CuaCuonDauHoi); rongMin = Math.Min(rongMin, mong.Rong);
            var oTuong = OTrongGian(m, gian);
            double giua = (oTuong[0].A + oTuong[oTuong.Count - 1].B) / 2;
            string lyDo = "gian quá hẹp";
            foreach (var (a, b) in o is int k && k >= 1 && k <= oTuong.Count ? new List<(double A, double B)> { oTuong[k - 1] } : oTuong.OrderBy(x => Math.Abs((x.A + x.B) / 2 - giua)).ToList())
            {
                if (LyDoVuong(m, a, b) is string v) { lyDo = "vướng " + v; continue; }
                if (_kq.NhieuTang?.DocXe is { } dx && dx.Truc == m.Truc && b > dx.XDau - 1000 && a < dx.XCuoi + 1000) { lyDo = "vướng dốc xe lên tầng"; continue; }
                var w = TuongMat(m, (a + b) / 2); if (w == null) { lyDo = "chỗ này không có tường bao"; continue; }
                var (fa, fb) = KhoangTrong(w, a, b);
                // Chừa 100 mỗi bên đến mặt cột cho ray cửa.
                double rMuon = mong.Rong, r = Math.Min(rMuon, LamXuong100(fb - fa - 200));
                if (r < rongMin) { lyDo = "gian quá hẹp"; continue; }
                double g = (a + b) / 2, tam;
                double rGiua = Math.Min(rMuon, LamXuong100(2 * Math.Min(g - fa, fb - g) - 200));
                // Cột góc ăn lệch vào một bên gian: thu cửa một chút để vẫn cân giữa hai trục. Ô giữa trục và cột hồi thì giữ bề rộng cửa.
                if (rGiua >= r || (oTuong.Count == 1 && rGiua >= Math.Min(rMuon, 3000))) { r = rGiua; tam = Math.Round(g); }
                else tam = Lam50((fa + fb) / 2);
                canGiua = Math.Abs(tam - giua) <= 1;
                var c = TaoCuaCuon(mong, r, m, w, tam, nguon);
                c.GianGoc = goc; c.Khoa = khoa;
                _gianCuon.Add((m, gian));
                if (theoMau || m.TheoX) CuaSoTrenCuaCuon(m, oTuong, m.TheoX ? cfg.CuaSoDocNha.Rong : _kt.MauCua.CuaSo.Rong, nguon);
                return null;
            }
            return lyDo;
        }
    }
}
