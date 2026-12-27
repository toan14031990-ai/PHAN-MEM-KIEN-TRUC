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
            bool full = _kt.MauMatTien == MauMatTien.FullKinh;
            if (m.TheoX && !full || _kt.OpTrangTri.Any(o => o.Truc == m.Truc)) return; // mặt dọc nhà đã có hàng cửa sổ theo bước cột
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
            if (full) { KinhKinMat(m, o, coXe, soTang, nguon); return; }
            if (_kt.MauMatTien == MauMatTien.ThapGoc && KinhThapGoc(m, o, ra, soTang, nguon)) return;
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

        /// <summary>Mẫu full kính: chân ô kính cách sàn, đố giữa hai hàng kính của nhà một tầng, chiều cao tối đa một hàng, chỗ chừa trên cùng cho logo khi không có tường chắn mái.</summary>
        private const double ChanKinhKin = 100, DoHangKinh = 100, CaoHangKinh = 3300, ChuaLogoKinhKin = 2000;
        private bool FullKinh => _kt.TrangTriMatTien != false && _kt.MauMatTien == MauMatTien.FullKinh;

        /// <summary>Bề ngang ô kính kín giữa hai cột hoặc hai vách ngăn trong [a, b], chừa đầu vách ngăn.</summary>
        private (double Tam, double Rong) OKinhKin(TuongDinhVi w, double a, double b)
        {
            var (fa, fb) = KhoangTrong(w, a, b);
            if (fa < a + 1) fa = a + 100;
            if (fb > b - 1) fb = b - 100;
            return ((fa + fb) / 2, Math.Floor((fb - fa) / 10) * 10);
        }

        /// <summary>Full kính cho xưởng: mỗi ô giữa hai cột kính từ sát nền tới dưới dầm từng tầng; nhà một tầng thì các hàng kính chồng nhau tới gần đỉnh cột. Trên cửa xe thì bắt đầu từ trên mái đón.</summary>
        private void KinhKinMat(Mat m, List<(double A, double B)> o, List<bool> coXe, int soTang, string nguon)
        {
            double Tren50(double v) => Math.Ceiling(v / 50 - 1e-9) * 50;
            for (int i = 0; i < o.Count; i++)
            {
                var (a, b) = o[i];
                if (VuongBuongThang(m, a, b) || KhoangVanPhongTrenMat(m) is { } vp && vp.S1 > a + 1 && vp.S0 < b - 1) continue;
                var w = TuongMat(m, (a + b) / 2); if (w == null) continue;
                var (s, r) = OKinhKin(w, a, b); if (r < 1000) continue;
                bool Dat(int tang, double z, double h)
                {
                    if (h < 600 || _kq.Cua.Any(c => c.Tang == tang && c.Tuong == w && Math.Abs(DocTuong(w, c.Tam) - s) < (c.Rong + r) / 2 + 50 && c.CaoDoBau < z + h && c.CaoDoBau + c.Cao > z)) return false;
                    TaoCua(LoaiCua.CuaSo, r, h, z, w, s, tang, nguon, true, vatLieu: VatLieuKinhMatTien); return true;
                }
                var tang1 = _kq.Cua.Where(c => c.Tang == 1 && c.Tuong?.Truc == m.Truc && DocTuong(c.Tuong, c.Tam) > a && DocTuong(c.Tuong, c.Tam) < b).ToList();
                double tren1 = tang1.Count == 0 ? ChanKinhKin : Tren50(tang1.Max(c => c.CaoDoBau + c.Cao) + (coXe[i] ? 1250 : DoHangKinh));
                if (NT != null)
                {
                    _kq.Cua.RemoveAll(c => c.TuDong && c.Tang > 1 && c.Tuong == w && c.Loai is LoaiCua.CuaSo or LoaiCua.Louver && DocTuong(w, c.Tam) > a && DocTuong(w, c.Tam) < b);
                    for (int t = 1; t <= soTang; t++) if (w.CoTang(t)) { double z = t == 1 ? tren1 : ChanKinhKin; Dat(t, z, DinhCuaToiDa(t, m.TheoX) - z); }
                }
                else
                {
                    double dinh = _ct.KhoiNha.CaoDoDinhCot - (_kt.Mai?.TuongChanMai == true ? 600 : ChuaLogoKinhKin), cao = dinh - tren1;
                    int n = Math.Max(1, (int)Math.Ceiling((cao + DoHangKinh) / (CaoHangKinh + DoHangKinh))); double h = Math.Floor(((cao + DoHangKinh) / n - DoHangKinh) / 50) * 50;
                    for (int k = 0; k < n; k++) Dat(1, tren1 + k * (h + DoHangKinh), h);
                }
                _oTienXong.Add((m, a));
            }
        }

        /// <summary>Mẫu tháp góc: dải kính đứng cạnh tháp, tháp rộng ít nhất chừng này, băng kính ngang trên cao, kính sát nền tầng 1.</summary>
        private const double RongDaiKinhDung = 1600, RongThapGoc = 1500, CaoBangKinh = 1600, CaoBangKinhToiThieu = 900, BauKinhNen = 300, DinhKinhNen = 3000, DaiVoiBangKinh = 600;
        /// <summary>Từ đỉnh băng kính trên cùng đến đỉnh cột: chỗ cho dải mái ngang.</summary>
        private const double ChuaDaiMai = 900;

        /// <summary>Mặt tiền tháp góc: cạnh tháp ở góc nhà là dải kính đứng chạy suốt chiều cao, nối với băng kính ngang trên cao thành chữ L ngược; tầng 1 có kính sát nền ở các ô không có cửa.
        /// false = nhà thấp quá hoặc hai góc đều vướng thang, văn phòng, vách.</summary>
        private bool KinhThapGoc(Mat m, List<(double A, double B)> o, Diem2 ra, int soTang, string nguon)
        {
            double Xuong50(double v) => Math.Floor(v / 50 + 1e-9) * 50;
            double Tren50(double v) => Math.Ceiling(v / 50 - 1e-9) * 50;
            bool nhieu = NT != null; double H = _ct.KhoiNha.CaoDoDinhCot;
            // Hàng băng kính của một tầng: bậu, đỉnh. Nhà một tầng chỉ có một hàng sát đỉnh cột.
            (double Z0, double Z1)? Bang(int t)
            {
                if (nhieu && t == 1) return null;
                double z1 = nhieu ? Xuong50(DinhCuaToiDa(t, m.TheoX)) : Xuong50(H - ChuaDaiMai), z0 = Math.Max(nhieu ? 800 : DinhKinhNen + DaiVoiBangKinh, z1 - CaoBangKinh);
                return z1 - z0 >= CaoBangKinhToiThieu ? (z0, z1) : null;
            }
            if (Bang(soTang) == null) return false;
            var tuong = _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == m.Truc).ToList();
            double S(Diem2 p) => m.TheoX ? p.X : p.Y;
            double dau = tuong.Min(w => Math.Min(S(w.Dau), S(w.Cuoi))), cuoi = tuong.Max(w => Math.Max(S(w.Dau), S(w.Cuoi)));
            bool BoO(double a, double b) => VuongBuongThang(m, a, b) || KhoangVanPhongTrenMat(m) is { } vp && vp.S1 > a + 1 && vp.S0 < b - 1;
            CuaDinhVi? Vuong1(int tang, TuongDinhVi w, double s0, double s1, double z0, double z1) => _kq.Cua.FirstOrDefault(c => c.Tang == tang && c.Tuong == w && DocTuong(w, c.Tam) - c.Rong / 2 < s1 + 50 && DocTuong(w, c.Tam) + c.Rong / 2 > s0 - 50 && c.CaoDoBau < z1 + 50 && c.CaoDoBau + c.Cao > z0 - 50);
            void Kinh(int tang, TuongDinhVi w, double s0, double s1, double z0, double z1) => TaoCua(LoaiCua.CuaSo, s1 - s0, z1 - z0, z0, w, (s0 + s1) / 2, tang, nguon, true, vatLieu: VatLieuKinhMatTien);

            // Góc bên phải khi đứng ngoài nhìn vào trước, vướng thì sang góc kia.
            int phai = m.TheoX ? (ra.Y < 0 ? 1 : -1) : (ra.X < 0 ? -1 : 1); int ben = 0; double d0 = 0, d1 = 0;
            foreach (int b in new[] { phai, -phai })
            {
                var g = b > 0 ? o[o.Count - 1] : o[0];
                if (BoO(g.A, g.B) || TuongMat(m, (g.A + g.B) / 2) is not { } w) continue;
                var (fa, fb) = KhoangTrong(w, g.A, g.B);
                double ngoai = b > 0 ? Math.Floor(Math.Min(fb - 50, cuoi - RongThapGoc) / 10) * 10 : Math.Ceiling(Math.Max(fa + 50, dau + RongThapGoc) / 10) * 10;
                (d0, d1) = b > 0 ? (ngoai - RongDaiKinhDung, ngoai) : (ngoai, ngoai + RongDaiKinhDung);
                if (d0 < fa + 50 || d1 > fb - 50) continue;
                ben = b; break;
            }
            if (ben == 0) return false;

            if (nhieu) _kq.Cua.RemoveAll(c => c.TuDong && c.Tang > 1 && c.Tuong != null && tuong.Contains(c.Tuong) && c.Loai is LoaiCua.CuaSo or LoaiCua.Louver && !BoO(DocTuong(c.Tuong, c.Tam) - 1, DocTuong(c.Tuong, c.Tam) + 1));
            for (int i = 0; i < o.Count; i++)
            {
                var (a, b) = o[i];
                if (BoO(a, b) || TuongMat(m, (a + b) / 2) is not { } w) continue;
                var (fa, fb) = KhoangTrong(w, a, b); fa = Math.Max(fa, a) + 50; fb = Math.Min(fb, b) - 50;
                bool goc = i == (ben > 0 ? o.Count - 1 : 0);
                if (goc) { if (ben > 0) fb = d0 - DoHangKinh; else fa = d1 + DoHangKinh; }
                fa = Math.Ceiling(fa / 10) * 10; fb = Math.Floor(fb / 10) * 10;
                for (int t = 1; t <= soTang; t++)
                {
                    if (!w.CoTang(t)) continue;
                    var bang = Bang(t);
                    if (t == 1)
                    {
                        double k0 = fa + (goc && ben < 0 ? HoKinhTien - DoHangKinh : HoKinhTien - 50), k1 = fb - (goc && ben > 0 ? HoKinhTien - DoHangKinh : HoKinhTien - 50), dinh = Math.Min(DinhKinhNen, Xuong50(DinhCuaToiDa(1, m.TheoX)));
                        if (k1 - k0 >= 1500 && !Vuong(m, k0 - 700, k1 + 700)) Kinh(1, w, k0, k1, BauKinhNen, dinh);
                    }
                    if (bang is var (z0, z1))
                    {
                        if (fb - fa >= 600 && Vuong1(t, w, fa, fb, z0, z1) == null) Kinh(t, w, fa, fb, z0, z1);
                        if (goc && Vuong1(t, w, d0, d1, z0, z1) == null) Kinh(t, w, d0, d1, z0, z1);
                    }
                    if (goc)
                    {
                        // Dải đứng dưới băng kính (tầng 1 nhà nhiều tầng: hết chiều cao tầng), chia hàng cho vừa khổ kính; cửa xe vướng dải thì bắt đầu trên mái đón.
                        double tren = bang?.Z0 - DoHangKinh ?? Xuong50(DinhCuaToiDa(t, m.TheoX)), duoi = ChanKinhKin;
                        if (_kq.Cua.Where(c => c.Tang == t && c.Tuong == w && c.CaoDoBau < tren && Math.Abs(DocTuong(w, c.Tam) - (d0 + d1) / 2) < (c.Rong + RongDaiKinhDung) / 2 + (c.LaCuaXe || c.LaLoiVao ? 700 : 100)).ToList() is { Count: > 0 } vuong)
                            duoi = Tren50(vuong.Max(c => c.CaoDoBau + c.Cao + (c.LaCuaXe || c.LaLoiVao ? 1250 : DoHangKinh)));
                        double cao = tren - duoi;
                        if (cao >= 600)
                        {
                            int n = Math.Max(1, (int)Math.Ceiling((cao + DoHangKinh) / (CaoHangKinh + DoHangKinh))); double h = (cao + DoHangKinh) / n - DoHangKinh;
                            for (int k = 0; k < n; k++) Kinh(t, w, d0, d1, Math.Round(duoi + k * (h + DoHangKinh)), Math.Round(duoi + k * (h + DoHangKinh) + h));
                        }
                    }
                }
                _oTienXong.Add((m, a));
            }
            return true;
        }
    }
}
