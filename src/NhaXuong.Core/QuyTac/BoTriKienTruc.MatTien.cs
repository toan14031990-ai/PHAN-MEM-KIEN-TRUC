using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Chọn mặt tiền của nhà, dùng chung cho bố trí cửa, bản vẽ và mô hình SketchUp.</summary>
    public static class HuongMatTien
    {
        /// <summary>Hướng từ mặt tiền ra đường: phía có văn phòng ngoài xưởng; không có thì mặt có nhiều cửa cuốn, ưu tiên đầu hồi, tránh mặt có dốc xe.</summary>
        public static Diem2 Ra(MoHinhKienTruc kt, double xMin, double yMin, double xMax, double yMax)
        {
            var vp = kt.VungVanPhong is { NgoaiXuong: true } v ? v : null;
            double Diem(Diem2 h)
            {
                double d = kt.Cua.Count(c => c.Tuong?.Loai == LoaiTuong.BaoChe && c.Loai == LoaiCua.CuaCuon && c.PhapTuyenTrong.Nhan(h) < -0.9) + (h.X != 0 ? 1.5 : 0);
                if (vp != null && Math.Max(Math.Max((vp.X1 - xMax) * h.X, (xMin - vp.X0) * -h.X), Math.Max((vp.Y1 - yMax) * h.Y, (yMin - vp.Y0) * -h.Y)) > 1000) d += 100;
                if (kt.Cua.Any(c => c.LaLoiVao && c.PhapTuyenTrong.Nhan(h) < -0.9)) d += 200;
                if (kt.NhieuTang?.DocXe is { } dx && Math.Sign((dx.YNgoai + dx.YTrong) / 2 - (yMin + yMax) / 2) == Math.Sign(h.Y) && h.Y != 0) d -= 50;
                return d;
            }
            return new Diem2[] { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) }.OrderByDescending(Diem).First();
        }
    }

    /// <summary>Vách kính lớn ở mặt tiền đầu hồi: mỗi ô tường giữa hai cột một ô kính dưới (đỉnh ngang đỉnh cửa cuốn) và một ô kính trên.
    /// Là cửa thật của mô hình nên có trong bản vẽ, thống kê, khối lượng, IFC, Revit và SketchUp.</summary>
    public sealed partial class BoTriKienTruc
    {
        public const string VatLieuKinhMatTien = "Vách kính mặt tiền khung nhôm, kính an toàn 8,38 mm, có ô lật";
        /// <summary>Tường chừa đến mặt cột mỗi bên, đủ cho chân khung cổng đứng giữa hai ô kính.</summary>
        private const double HoKinhTien = 400;

        /// <summary>Các ô ở mặt tiền đã có kính trên hoặc để trống cho mảng chéo: không đặt cửa chớp đầu hồi vào nữa.</summary>
        private readonly HashSet<(Mat M, double A)> _oTienXong = new();

        private void KinhMatTien(BoTriCuaTuDong cfg, string nguon)
        {
            _oTienXong.Clear();
            if (_kt.TrangTriMatTien == false || _kq.VungVanPhong is { NgoaiXuong: true }) return;
            var ra = HuongMatTien.Ra(_kq, 0, 0, L, B);
            var m = _mat.First(x => x.N.Nhan(ra) < -0.9);
            if (m.TheoX || _kt.OpTrangTri.Any(o => o.Truc == m.Truc)) return; // mặt dọc nhà đã có hàng cửa sổ theo bước cột
            var o = Enumerable.Range(0, TrucGian(m).Count - 1).SelectMany(g => OTrongGian(m, g)).ToList();
            nguon += " (vách kính mặt tiền)";

            List<CuaDinhVi> Xe(double a, double b) => _kq.Cua.Where(c => (c.LaCuaXe || c.LaLoiVao) && c.Tang == 1 && c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == m.Truc && DocTuong(w, c.Tam) > a && DocTuong(w, c.Tam) < b).ToList();
            var coXe = o.Select(q => Xe(q.A, q.B).Count > 0).ToList();
            if (_kt.MauMatTien == MauMatTien.MangCheo && coXe.Contains(true))
            {
                // Ô cạnh cửa chính, phía giữa nhà trước, để trống cho mảng chéo.
                double giua = (o[0].A + o[o.Count - 1].B) / 2;
                int chinh = Enumerable.Range(0, o.Count).Where(i => coXe[i]).OrderBy(i => Math.Abs((o[i].A + o[i].B) / 2 - giua)).First();
                int huong = (o[chinh].A + o[chinh].B) / 2 > giua + 1 ? -1 : 1;
                foreach (int k in new[] { chinh + huong, chinh - huong })
                    if (k >= 0 && k < o.Count && !coXe[k] && o[k].B - o[k].A >= 3500 && !Vuong(m, o[k].A, o[k].B)) { _oTienXong.Add((m, o[k].A)); break; }
            }

            bool nhieuTang = NT != null; int soTang = NT?.SoTang ?? 1;
            double dinhXe = _kq.Cua.Where(c => (c.LaCuaXe || c.LaLoiVao) && c.Tang == 1 && c.Tuong?.Truc == m.Truc).Select(c => c.CaoDoBau + c.Cao).DefaultIfEmpty(4000).Max();
            double Xuong50(double v) => Math.Floor(v / 50 + 1e-9) * 50;
            for (int i = 0; i < o.Count; i++)
            {
                var (a, b) = o[i];
                if (_oTienXong.Contains((m, a)) || VuongBuongThang(m, a, b) || KhoangVanPhongTrenMat(m) is { } vp && vp.S1 > a + 1 && vp.S0 < b - 1) continue;
                var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                var (fa, fb) = KhoangTrong(w, a, b);
                double r = Math.Min(Math.Min(_kt.MauCua.CuaSo.Rong ?? 7000, 8000), LamXuong100(fb - fa - 2 * HoKinhTien));
                if (r < 1200) continue;
                double s = TamO(a, b, fa, fb, r), cao0 = _kt.MauCua.CuaSo.Cao ?? 0;
                double bau = cfg.CuaSoDocNha.CaoDoBau > 0 ? cfg.CuaSoDocNha.CaoDoBau : DinhXayChoCuaSo(w, 1500);
                double cao = cao0 > 0 ? cao0 : Math.Min(3000, Math.Max(1500, dinhXe - bau));
                cao = Math.Min(cao, Xuong50(Enumerable.Range(1, soTang).Min(t => DinhCuaToiDa(t, false)) - bau));
                bool Dat(int tang, double z, double h)
                {
                    if (_kq.Cua.Any(c => c.Tang == tang && c.Tuong == w && Math.Abs(DocTuong(w, c.Tam) - s) < (c.Rong + r) / 2 + 200 && c.CaoDoBau < z + h + 200 && c.CaoDoBau + c.Cao > z - 200)) return false;
                    TaoCua(LoaiCua.CuaSo, r, h, z, w, s, tang, nguon, true, vatLieu: VatLieuKinhMatTien);
                    return true;
                }
                if (cao >= 1000 && !coXe[i] && !Vuong(m, a, b, boCuaDoi: true))
                {
                    // Cửa đi người dùng kéo tới thì ô kính dưới nép sang bên.
                    if (!Vuong(m, s - r / 2 - 200, s + r / 2 + 200)) Dat(1, bau, cao);
                    else if (ChoCuaSo(m, fa, fb, s, r, RongCuaSoNepToiThieu) is { } cho)
                        TaoCuaSoTranhCua(cho, TaoCua(LoaiCua.CuaSo, cho.R, cao, bau, w, cho.S, 1, nguon, true, vatLieu: VatLieuKinhMatTien));
                }
                if (nhieuTang)
                {
                    // Đặt đủ từng tầng để ô trên cửa cuốn cũng cùng một kiểu kính.
                    // Cửa sổ thường đã đặt trên cửa cuốn ở mặt này thì thay bằng vách kính cho cả hàng thẳng nhau.
                    if (cao >= 1000) _kq.Cua.RemoveAll(c => c.TuDong && c.Tang > 1 && c.Tuong == w && c.Nguon.EndsWith(NguonTrenCuaCuon, StringComparison.Ordinal) && DocTuong(w, c.Tam) > a && DocTuong(w, c.Tam) < b);
                    for (int t = 2; t <= soTang; t++) if (cao >= 1000 && w.CoTang(t) && Dat(t, bau, cao)) _oTienXong.Add((m, a));
                    continue;
                }
                // Ô kính trên: phía trên mái hiên cửa cuốn, dưới đỉnh cột.
                double H = _ct.KhoiNha.CaoDoDinhCot, zMaiHien = dinhXe + 1150, zDuoi = bau + cao + 600;
                double Tren50(double v) => Math.Ceiling(v / 50 - 1e-9) * 50;
                double CaoTren(double z) => Math.Min(1800, Xuong50((H - z) * 0.55));
                // Cả hàng lên trên mái hiên nếu còn đủ cao; không thì chỉ các ô không có cửa cuốn có kính trên.
                double zTren = Tren50(Math.Max(zMaiHien, zDuoi));
                if (CaoTren(zTren) < 900) { if (coXe[i]) continue; zTren = Tren50(zDuoi); }
                double caoTren = CaoTren(zTren);
                if (caoTren >= 900 && Dat(1, zTren, caoTren)) _oTienXong.Add((m, a));
            }
        }
    }
}
