using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Tự kiểm tra kế hoạch dựng trước khi đưa vào Revit: đủ phần tử, đúng vị trí, khớp nhau (cột – kèo – móng, tường – mái, cửa – tường).</summary>
    public static class KiemTraKeHoach
    {
        private static void Them(KeHoachRevit k, bool dat, string nd) => k.KiemTra.Add(new DongKiemTra { Dat = dat, NoiDung = nd });

        public static void KiemTra(KeHoachRevit k, MoHinhDaDung m, MoHinh3D m3, TuyChonKeHoach tc)
        {
            var l = m.LuoiTruc;
            int soTruc = l.TrucNgang.Count + l.TrucDoc.Count;
            Them(k, k.Truc.Count == soTruc && k.Truc.Select(t => t.Ten).Distinct().Count() == soTruc,
                $"Trục: {k.Truc.Count}/{soTruc} trục, tên không trùng.");
            Them(k, k.CaoDo.Count > 0 && k.CaoDo.Select(c => c.Ten).Distinct().Count() == k.CaoDo.Count, $"Level: {k.CaoDo.Count} mức, tên không trùng.");

            var loai = k.Loai.ToDictionary(x => x.Ma);
            var thieu = k.Cot.Select(c => c.Loai).Concat(k.Thanh.Select(t => t.Loai)).Concat(k.Mong.Select(x => x.Loai)).Concat(k.Cua.Select(c => c.Loai))
                .Concat(k.ThietBi.Where(t => t.LoaiFamily.Length > 0).Select(t => t.LoaiFamily))
                .Where(x => !loai.ContainsKey(x)).Distinct().ToList();
            Them(k, thieu.Count == 0, thieu.Count == 0 ? $"Loại: {k.Loai.Count} loại, mọi phần tử đều có loại." : "Phần tử tham chiếu loại không có: " + string.Join(", ", thieu));
            var maTrung = k.Cot.Select(x => x.Ma).Concat(k.Thanh.Select(x => x.Ma)).Concat(k.Mong.Select(x => x.Ma)).Concat(k.Tuong.Select(x => x.Ma))
                .Concat(k.Cua.Select(x => x.Ma)).Concat(k.San.Select(x => x.Ma)).Concat(k.Mai.Select(x => x.Ma)).Concat(k.Tran.Select(x => x.Ma)).Concat(k.Den.Select(x => x.Ma))
                .Concat(k.CauThang.Select(x => x.Ma)).Concat(k.CauThang.SelectMany(x => x.LanCan).Select(x => x.Ma)).Concat(k.ThietBi.Select(x => x.Ma)).Concat(k.Phong.Select(x => x.Ma))
                .GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            Them(k, maTrung.Count == 0, maTrung.Count == 0 ? "Mã phần tử không trùng." : "Mã trùng: " + string.Join(", ", maTrung.Take(10)));
            var muc = new HashSet<string>(k.CaoDo.Select(c => c.Ten));
            var sai = k.Cot.SelectMany(c => new[] { c.MucChan, c.MucDinh }).Concat(k.Thanh.Select(t => t.Muc)).Concat(k.Mong.Select(x => x.Muc))
                .Concat(k.Tuong.Select(t => t.Muc)).Concat(k.Cua.Select(c => c.Muc)).Concat(k.San.Select(s => s.Muc)).Concat(k.Mai.Select(x => x.Muc)).Concat(k.Tran.Select(x => x.Muc)).Concat(k.Den.Select(x => x.Muc))
                .Concat(k.CauThang.SelectMany(x => new[] { x.MucChan, x.MucDinh }.Concat(x.LanCan.Select(l => l.Muc)))).Concat(k.ThietBi.Select(x => x.Muc)).Concat(k.Phong.Select(x => x.Muc))
                .Where(x => !muc.Contains(x)).Distinct().ToList();
            Them(k, sai.Count == 0, sai.Count == 0 ? "Mọi phần tử gắn với level có trong danh sách." : "Level không có: " + string.Join(", ", sai));

            var kc = m.KetCau;
            // Mã phần tử Revit trùng mã phần tử mô hình 3D (IFC): mọi phần tử được dựng theo tuỳ chọn đều có mặt.
            var maRevit = new HashSet<string>(k.Cot.Select(x => x.Ma).Concat(k.Thanh.Select(x => x.Ma)).Concat(k.Mong.Select(x => x.Ma))
                .Concat(k.Tuong.Select(x => x.Ma)).Concat(k.Cua.Select(x => x.Ma)).Concat(k.San.Select(x => x.Ma)).Concat(k.Mai.Select(x => x.Ma)).Concat(k.Tran.Select(x => x.Ma)).Concat(k.Den.Select(x => x.Ma)));
            var thieu3 = m3.PhanTu.Where(p => LapKeHoach.CoDung(tc, p.Nhom) && !(p is Mong3D && !tc.Mong) && !maRevit.Contains(p.Ma)).Select(p => p.Ma).ToList();
            int soDung = m3.PhanTu.Count(p => LapKeHoach.CoDung(tc, p.Nhom) && !(p is Mong3D && !tc.Mong));
            Them(k, thieu3.Count == 0, $"Khớp mô hình 3D (IFC): {soDung - thieu3.Count}/{soDung} phần tử có trong kế hoạch Revit, cùng mã" + (thieu3.Count > 0 ? " — thiếu " + string.Join(", ", thieu3.Take(8)) : "."));
            if (tc.Cot)
            {
                // Cột vát dựng thành nhiều đoạn: chỉ đếm đoạn chân.
                static bool DoanPhu(string ma) => ma.Contains("/DAU") || ma.Contains("/VAT");
                int n = k.Cot.Count(c => c.Nhom is ("KC-COT" or "KC-COT-VP") && !DoanPhu(c.Ma));
                int n3 = m3.PhanTu.Count(p => p.Nhom is (NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong) && !DoanPhu(p.Ma));
                Them(k, n == kc.Cot.Count && n == n3, $"Cột: {n} cột Revit / {n3} cột mô hình 3D (IFC) / {kc.Cot.Count} cột kết cấu.");
                bool caoDung = k.Cot.All(c => c.ZDinh > c.ZChan + 1);
                Them(k, caoDung, "Mọi cột có đỉnh cao hơn chân.");
            }
            if (tc.Keo && tc.Cot)
            {
                // Hai đầu ngoài cùng của dãy kèo mỗi khung tựa lên mặt cột biên (kèo cắt tại mặt cột).
                var loaiCot = k.Loai.ToDictionary(x => x.Ma);
                int tong = 0, dat = 0;
                foreach (var g in k.Thanh.Where(t => t.Nhom == "KC-KEO").GroupBy(t => Math.Round(t.X0)))
                {
                    var dau = g.SelectMany(t => new[] { (t.X0, t.Y0), (t.X1, t.Y1) }).OrderBy(p => p.Item2).ToList();
                    foreach (var (x, y) in new[] { dau.First(), dau.Last() })
                    {
                        tong++;
                        bool tua = k.Cot.Where(c => c.Nhom is "KC-COT" or "KC-COT-VP").Any(c =>
                        {
                            var l = loaiCot[c.Loai];
                            double h = l.KichThuoc.TryGetValue("h", out var hh) ? hh : 0, b = l.KichThuoc.TryGetValue("b", out var bb) ? bb : h;
                            double hy = Math.Abs(c.GocXoay - 90) < 1 ? b : h, hx = Math.Abs(c.GocXoay - 90) < 1 ? h : b;
                            return Math.Abs(c.X - x) <= hx / 2 + 1 && Math.Abs(c.Y - y) <= hy / 2 + 1;
                        });
                        if (tua) dat++;
                    }
                }
                Them(k, tong > 0 && dat == tong, $"Đầu kèo tựa lên cột biên: {dat}/{tong} đầu kèo nằm trên tiết diện cột.");
            }
            if (tc.Mong)
            {
                Them(k, k.Mong.Count == kc.Mong.Count && k.Mong.Count == m3.Loai<Mong3D>().Count(), $"Móng: {k.Mong.Count}/{kc.Mong.Count} móng.");
                if (tc.Cot)
                {
                    var loaiMong = k.Loai.Where(x => x.Nhom == NhomFamily.MongDon).ToDictionary(x => x.Ma);
                    int coMong = 0; var khong = new List<string>();
                    foreach (var c in k.Cot.Where(c => c.Nhom is "KC-COT" or "KC-COT-VP"))
                    {
                        bool co = k.Mong.Any(mg =>
                        {
                            var lm = loaiMong[mg.Loai];
                            double bx = lm.KichThuoc["rong"], by = lm.KichThuoc["dai"];
                            if (Math.Abs(mg.GocXoay - 90) < 1) (bx, by) = (by, bx);
                            return Math.Abs(c.X - mg.X) <= bx / 2 + 1 && Math.Abs(c.Y - mg.Y) <= by / 2 + 1;
                        });
                        if (co) coMong++; else khong.Add(c.ViTri);
                    }
                    int tongCot = k.Cot.Count(c => c.Nhom is "KC-COT" or "KC-COT-VP");
                    Them(k, khong.Count == 0, $"Cột có móng bên dưới: {coMong}/{tongCot}" + (khong.Count > 0 ? " — thiếu ở " + string.Join(", ", khong.Take(8)) : "."));
                }
            }
            if (tc.Tuong)
            {
                int sai3 = k.Tuong.Count(t => t.Bien.Count < 4 || t.ZDinhLonNhat <= t.ZChan || t.Day <= 0 || t.ChieuDai < 1);
                Them(k, sai3 == 0, $"Tường: {k.Tuong.Count} phần tường, {sai3} phần hỏng (biên < 4 điểm, cao ≤ 0, dày ≤ 0).");
                var mai = m.KienTruc.Mai;
                if (mai.Mat.Count > 0)
                {
                    double? seno = mai.Moc(TenCaoDo.DinhSeno)?.CaoDo;
                    var nx = m.KienTruc.Nen;
                    int vuot = 0;
                    foreach (var t in k.Tuong.Where(t => t.Nhom is "KT-TUONG-XAY" or "KT-TUONG-TAM"))
                        foreach (var p in t.Bien.Skip(2))
                        {
                            double x = t.X0 + (t.X1 - t.X0) * p.S / t.ChieuDai, y = t.Y0 + (t.Y1 - t.Y0) * p.S / t.ChieuDai;
                            // Văn phòng ngoài xưởng có mái riêng: chỉ so tường nằm trong phạm vi nền xưởng với mái xưởng.
                            if (y < nx.YMin - 1 || y > nx.YMax + 1 || x < nx.XMin - 1 || x > nx.XMax + 1) continue;
                            double gh = Math.Max(mai.ZDinhTuong(mai.Zs(y)), seno ?? double.MinValue);
                            if (p.Z > gh + 1) vuot++;
                        }
                    Them(k, vuot == 0, $"Đỉnh tường bao không vượt mặt mái (hoặc đỉnh sênô, tường chắn mái): {vuot} điểm vượt.");
                }
            }
            if (tc.Tuong && tc.Cua)
            {
                var tuong = k.Tuong.ToDictionary(t => t.Ma);
                int sai4 = 0;
                foreach (var c in k.Cua)
                {
                    if (!tuong.TryGetValue(c.Tuong, out var t)) { sai4++; continue; }
                    bool trong = c.S - c.Rong / 2 >= -1 && c.S + c.Rong / 2 <= t.ChieuDai + 1 && c.ZBau >= t.ZChan - 1 && c.ZBau < LapKeHoach.DinhTai(t, c.S);
                    if (!trong) sai4++;
                }
                int soCua = m3.Loai<Cua3D>().Count();
                Them(k, sai4 == 0 && k.Cua.Count == soCua, $"Cửa: {k.Cua.Count}/{soCua} cửa trên tường, {sai4} cửa nằm ngoài tường chủ.");
            }
            if (k.CauThang.Count > 0)
            {
                // Vế thang: số bậc cộng đủ, chiều dài mặt bằng = (n − 1) × b, chiều cao = n × h, nối liền từ chân lên đỉnh.
                int saiVe = 0;
                foreach (var t in k.CauThang.Where(t => !t.Xoan && t.Ve.Count > 0))
                {
                    if (t.Ve.Sum(v => v.SoBac) != t.SoBac || Math.Abs(t.Ve[0].Z0 - t.ZChan) > 1 || Math.Abs(t.Ve[t.Ve.Count - 1].Z1 - t.ZDinh) > 1) saiVe++;
                    foreach (var v in t.Ve)
                    {
                        double dai = Math.Sqrt((v.X1 - v.X0) * (v.X1 - v.X0) + (v.Y1 - v.Y0) * (v.Y1 - v.Y0));
                        if (Math.Abs(dai - (v.SoBac - 1) * t.B) > 2 || Math.Abs(v.Z1 - v.Z0 - v.SoBac * t.H) > 2) saiVe++;
                    }
                }
                Them(k, saiVe == 0 && k.CauThang.Count == m.KienTruc.CauThang.Count,
                    $"Cầu thang: {k.CauThang.Count}/{m.KienTruc.CauThang.Count} đợt thang, {k.CauThang.Sum(t => t.Ve.Count)} vế; {saiVe} vế lệch số bậc / chiều dài / cao độ.");
            }
            if (tc.VeSinh && (m.KienTruc.ThietBiVs.Count > 0 || m.KienTruc.VachVs.Count > 0))
            {
                int tb = k.ThietBi.Count, can = m.KienTruc.ThietBiVs.Count + m.KienTruc.CuaBuong.Count;
                int vach = k.Tuong.Count(t => t.Nhom == "KT-VACH-WC"), canVach = m.KienTruc.VachVs.Count(v => (v.Cuoi - v.Dau).DoDai >= 20);
                Them(k, tb == can && vach == canVach, $"Vệ sinh: {tb}/{can} thiết bị + cửa buồng, {vach}/{canVach} vách compact.");
            }
            if (tc.Tran && (m.KienTruc.Tran.Count > 0 || m.KienTruc.KhuDen.Count > 0))
            {
                int den = m.KienTruc.CacDen().Count();
                Them(k, k.Tran.Count == m.KienTruc.Tran.Count && k.Den.Count == den, $"Trần, đèn: {k.Tran.Count}/{m.KienTruc.Tran.Count} trần, {k.Den.Count}/{den} bộ đèn.");
            }
            if (tc.ThuocTinh)
            {
                var ma = k.Cot.Select(x => x.Ma).Concat(k.Thanh.Select(x => x.Ma)).Concat(k.Mong.Select(x => x.Ma)).Concat(k.Tuong.Select(x => x.Ma))
                    .Concat(k.Cua.Select(x => x.Ma)).Concat(k.San.Select(x => x.Ma)).Concat(k.Mai.Select(x => x.Ma)).Concat(k.Tran.Select(x => x.Ma)).Concat(k.Den.Select(x => x.Ma)).Concat(k.CauThang.Select(x => x.Ma))
                    .Concat(k.ThietBi.Select(x => x.Ma)).Concat(k.Phong.Select(x => x.Ma)).ToList();
                int thieuTt = ma.Count(x => !k.ThuocTinh.TryGetValue(x, out var d) || !d.TryGetValue(LapKeHoach.TienToThamSo + "Ma", out var v) || v != x);
                Them(k, thieuTt == 0, $"Thuộc tính NX_…: {ma.Count - thieuTt}/{ma.Count} phần tử có bảng thuộc tính, {k.ThuocTinh.Values.SelectMany(d => d.Keys).Distinct().Count()} tham số.");
            }
            if (tc.Mai && m.KienTruc.Mai.Mat.Count > 0)
            {
                var mai = m.KienTruc.Mai;
                // Mái chính: dải chạy suốt chiều dài của mỗi mặt; phần cạnh họng nóc gió kiểm riêng theo diện tích.
                var goc = m3.Loai<MatMai3D>().Where(x => x.Nhom == NhomPhanTu.MaiTon).ToList();
                var chinh = k.Mai.Where(x => x.Nhom == "KT-MAI").ToList();
                var suot = chinh.Where(x => goc.Any(g => g.Ma == x.Ma)).ToList();
                double y0 = chinh.Min(x => x.Y0), y1 = chinh.Max(x => x.Y1);
                var n = m.KienTruc.Nen;
                bool seno = mai.Moc(TenCaoDo.DinhSeno) != null;
                double mang = mai.ChanMai?.MangDen ?? 0;
                bool phu = mang > 0
                    // Tường chắn mái: tôn dừng ở lòng máng xối phía trong tường, đầu hồi dừng sát mặt trong tấm tường.
                    ? y0 >= n.YMin - 1 && y1 <= n.YMax + 1 && y0 - n.YMin <= mang && n.YMax - y1 <= mang && suot.All(x => x.X0 <= n.XMin + mai.ChanMai!.LungTam + 1 && x.X1 >= n.XMax - mai.ChanMai!.LungTam - 1)
                    : seno
                    // Mái có sênô: mái nằm trong tường chắn mái, khe đến mép ngoài tường không quá bề rộng sênô (≤ 600 mm).
                    ? y0 >= n.YMin - 1 && y1 <= n.YMax + 1 && y0 - n.YMin <= 600 && n.YMax - y1 <= 600
                    : y0 <= n.YMin + 1 && y1 >= n.YMax - 1 && suot.All(x => x.X0 <= n.XMin + 1 && x.X1 >= n.XMax - 1);
                Them(k, phu, $"Mái phủ kín mặt bằng nhà{(mang > 0 ? " trong tường chắn mái" : seno ? " trong tường chắn sênô" : "")} (Y {y0:0}…{y1:0}, nền {n.YMin:0}…{n.YMax:0}).");
                bool doc = k.Mai.All(x => Math.Abs(x.DoDoc * 100 - mai.DoDoc) < 0.05 || Math.Abs(x.DoDoc) < 1e-9);
                Them(k, doc, $"Độ dốc mái {mai.DoDoc:0.##} % khớp mọi mặt mái.");
                double dt = chinh.Sum(x => (x.X1 - x.X0) * (x.Y1 - x.Y0)) / 1e6, dtHong = goc.Sum(g => g.Hong.Sum(h => (h.X1 - h.X0) * (h.Y1 - h.Y0))) / 1e6, dtMai = goc.Sum(g => (g.X1 - g.X0) * (g.Y1 - g.Y0)) / 1e6;
                if (dtHong > 0) Them(k, Math.Abs(dt + dtHong - dtMai) < 0.01 * dtMai + 0.1, $"Mái chính {dt:0.#} m² + họng nóc gió {dtHong:0.#} m² = {dtMai:0.#} m² mặt bằng mái.");
                bool lien = true;
                // Chỗ có họng thì hai dải không giáp nhau ở nóc: đối chiếu mép họng với mặt mái gốc.
                var ds = suot.OrderBy(x => x.Y0).ToList();
                for (int i = 0; i + 1 < ds.Count; i++)
                {
                    double za = ds[i].ThapOY0 ? ds[i].ZMatCao : ds[i].ZMatThap, zb = ds[i + 1].ThapOY0 ? ds[i + 1].ZMatThap : ds[i + 1].ZMatCao;
                    bool hong = goc.Any(g => g.Hong.Any(h => Math.Abs(h.Y0 - ds[i].Y1) < 1 || Math.Abs(h.Y1 - ds[i + 1].Y0) < 1));
                    if (!hong && Math.Abs(ds[i].Y1 - ds[i + 1].Y0) > 1 || Math.Abs(za - zb) > 1) lien = false;
                }
                Them(k, lien, "Các mặt mái liền nhau tại nóc / máng (cùng cao độ ở mép chung).");
            }
        }
    }
}
