using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Chọn chỗ đặt hai đường cắt tự động: đi qua thang bộ trước, rồi cửa cuốn (kèm ram dốc), tránh cột.</summary>
    public sealed partial class BoTriKienTruc
    {
        // Mức ưu tiên: thang bộ hơn khối văn phòng ngoài nhà, văn phòng hơn mọi cửa cuốn cộng lại.
        private const double DiemThang = 1000, DiemVeTrong = 700, DiemVanPhong = 300, DiemCuaCuon = 10;

        /// <summary>Toạ độ đường cắt tốt nhất. <paramref name="ngang"/>: cắt ngang nhà (toạ độ X), ngược lại cắt dọc nhà (toạ độ Y).
        /// <paramref name="macDinh"/> dùng khi không có gì đáng cắt qua, hoặc khi hai chỗ ngang điểm.</summary>
        private double ChonDuongCat(bool ngang, double macDinh, bool quaVanPhong, out bool quaThang)
        {
            double T(Diem2 p) => ngang ? p.X : p.Y;
            double dai = ngang ? L : B;
            var vat = new List<(double A, double B, double Diem)>();
            // Thang thép lên sàn thao tác (vế hẹp) không phải thang đi lại chính, không kéo đường cắt về đó.
            foreach (var ct in _kq.CauThang.Where(c => !c.TrongVanPhong && c.RongVe >= 1000 && c.Ve.Count > 0 && !c.Ve[0].Xoan))
            {
                var ve = ct.Ve.Select(v => (A: v.Bien.Min(T), B: v.Bien.Max(T), DocCat: Math.Abs(T(v.HuongLen)) < 0.5)).Where(v => v.B - v.A > 600).ToList();
                foreach (var v in ve)
                {
                    // Cắt dọc theo vế: chọn vế sát tường ngoài, nhìn vào nhà thấy vế còn lại. Cắt ngang vế: chỗ nào trong vế cũng được.
                    bool satTuong = !v.DocCat || ve.All(k => !k.DocCat || Math.Min(v.A, dai - v.B) <= Math.Min(k.A, dai - k.B) + 1);
                    double le = v.DocCat ? 150 : 400;
                    vat.Add((v.A + le, v.B - le, satTuong ? DiemThang : DiemVeTrong));
                }
            }
            foreach (var c in _kq.Cua.Where(c => c.Loai == Core.MoHinh.LoaiCua.CuaCuon && c.Tang == 1 && c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Ngang == ngang))
                vat.Add((T(c.Tam) - c.Rong / 2 + 300, T(c.Tam) + c.Rong / 2 - 300, DiemCuaCuon));
            vat = vat.Where(v => v.B > v.A).Distinct().ToList();

            bool VuongCot(double t) => _cot.Any(q => Math.Abs(T(new Diem2(q.X, q.Y)) - t) < (ngang ? q.KichThuocX : q.KichThuocY) / 2 + 200);
            // Mỗi vật tính một lần: hai đợt thang chồng nhau ở hai tầng cho cùng một khoảng.
            double Diem(double t) => vat.Where(v => t >= v.A - 0.5 && t <= v.B + 0.5).GroupBy(v => v.Diem).Sum(g => g.Key >= DiemVeTrong ? g.Key : g.Key * g.Count())
                + (quaVanPhong && Math.Abs(t - macDinh) < 1 ? DiemVanPhong : 0);
            var ung = new List<double>();
            foreach (var a in vat)
                foreach (var b in vat)
                    if (Math.Min(a.B, b.B) > Math.Max(a.A, b.A)) ung.Add(Math.Round((Math.Min(a.B, b.B) + Math.Max(a.A, b.A)) / 2 / 50) * 50);
            double tot = ung.Distinct().Where(t => !VuongCot(t)).OrderByDescending(Diem).ThenBy(t => Math.Abs(t - macDinh)).DefaultIfEmpty(macDinh).First();
            if (Diem(tot) <= Diem(macDinh)) tot = macDinh;
            quaThang = Diem(tot) >= DiemVeTrong;
            return tot;
        }
    }
}
