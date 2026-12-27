using System;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        private readonly System.Collections.Generic.List<(double X0, double Y0, double X1, double Y1)> _khuWc = new();

        /// <summary>
        /// Khu vệ sinh trong xưởng (kienTruc.khuVeSinh): khối dài × rộng đặt từ giao trục khai báo, đi vào trong nhà; chia đôi theo cạnh dài
        /// thành WC NAM và WC NỮ bằng vách block 200, mỗi phòng một cửa đi 900 × 2100 trên cạnh quay vào trong xưởng. Thiết bị bố trí theo cỡ phòng ở BoTriThietBiVeSinh.
        /// </summary>
        private void DungKhuVeSinh()
        {
            for (int i = 0; i < _kt.KhuVeSinh.Count; i++)
            {
                var k = _kt.KhuVeSinh[i];
                string p = $"kienTruc.khuVeSinh[{i}]";
                var tn = _l.Tim(k.TuTrucNgang); var td = _l.Tim(k.TuTrucDoc);
                if (tn == null || tn.Phuong != PhuongTruc.Ngang) { _tb.Loi(p + ".tuTrucNgang", $"Không có trục ngang '{k.TuTrucNgang}'."); continue; }
                if (td == null || td.Phuong != PhuongTruc.Doc) { _tb.Loi(p + ".tuTrucDoc", $"Không có trục dọc '{k.TuTrucDoc}'."); continue; }
                if (k.Dai < 2400 || k.Rong < 2400) { _tb.Loi(p + ".dai", "Khu vệ sinh phải dài và rộng ≥ 2,4 m."); continue; }
                if (k.Dai > L || k.Rong > B) { _tb.Loi(p + ".dai", $"Khu vệ sinh {DinhDang.Met(k.Dai)} × {DinhDang.Met(k.Rong)} lớn hơn nhà."); continue; }
                double x0 = tn.ToaDo, y0 = td.ToaDo;
                double x1 = x0 + k.Dai <= L + 1 ? x0 + k.Dai : x0 - k.Dai;
                double y1 = y0 + k.Rong <= B + 1 ? y0 + k.Rong : y0 - k.Rong;
                (x0, x1) = (Math.Min(x0, x1), Math.Max(x0, x1)); (y0, y1) = (Math.Min(y0, y1), Math.Max(y0, y1));
                string ma = $"WC{i + 1}";
                _khuWc.Add((x0, y0, x1, y1));
                TuongDinhVi Vach(string mv, Diem2 a, Diem2 b, Diem2 n) { var w = new TuongDinhVi { Ma = mv, Loai = LoaiTuong.VachNgan, Dau = a, Cuoi = b, PhapTuyenTrong = n, Day = 200, VatLieu = VatLieuCat.Block, CaoXay = k.Cao, TangTu = k.Tang, TangDen = k.Tang, Nguon = p }; _kq.Tuong.Add(w); return w; }
                bool bL = x0 < 1, bR = x1 > L - 1, bD = y0 < 1, bT = y1 > B - 1;   // cạnh trùng tường bao: không xây vách
                var vD = bD ? null : Vach($"{ma}-1", new(x0, y0), new(x1, y0), new(0, 1));
                var vT = bT ? null : Vach($"{ma}-2", new(x0, y1), new(x1, y1), new(0, -1));
                var vL = bL ? null : Vach($"{ma}-3", new(x0, y0), new(x0, y1), new(1, 0));
                var vR = bR ? null : Vach($"{ma}-4", new(x1, y0), new(x1, y1), new(-1, 0));
                // Chia đôi theo cạnh dài: vách giữa vuông góc cạnh dài.
                bool theoX = x1 - x0 >= y1 - y0;
                double g = theoX ? (x0 + x1) / 2 : (y0 + y1) / 2;
                if (theoX) Vach($"{ma}-5", new(g, y0), new(g, y1), new(1, 0)); else Vach($"{ma}-5", new(x0, g), new(x1, g), new(0, 1));
                var r1 = theoX ? (x0, y0, g, y1) : (x0, y0, x1, g);
                var r2 = theoX ? (g, y0, x1, y1) : (x0, g, x1, y1);
                _kq.Phong.Add(new PhongDinhVi { Ten = "WC NAM", Tang = k.Tang, X0 = r1.Item1, Y0 = r1.Item2, X1 = r1.Item3, Y1 = r1.Item4, LaWc = true });
                _kq.Phong.Add(new PhongDinhVi { Ten = "WC NỮ", Tang = k.Tang, X0 = r2.Item1, Y0 = r2.Item2, X1 = r2.Item3, Y1 = r2.Item4, LaWc = true });
                // Cửa: trên cạnh dài quay vào trong nhà (phía gần tâm nhà hơn), giữa mỗi phòng.
                TuongDinhVi? cuaW = theoX ? ((y0 + y1) / 2 < B / 2 ? vT ?? vD : vD ?? vT) : ((x0 + x1) / 2 < L / 2 ? vR ?? vL : vL ?? vR);
                if (cuaW == null) { _tb.CanhBao(p, "Khu vệ sinh không có cạnh nào để đặt cửa."); continue; }
                foreach (var (s0, s1, ten) in new[] { (theoX ? x0 : y0, g, "WC NAM"), (g, theoX ? x1 : y1, "WC NỮ") })
                {
                    var c = TaoCua(LoaiCua.CuaDi1Canh, 900, 2100, 0, cuaW, Lam50((s0 + s1) / 2), k.Tang, p + " (cửa " + ten + ")", true);
                    c.ViTri = $"khu vệ sinh {ma}, {ten}";
                }
                _tb.ThongTin(p, $"Khu vệ sinh {ma}: {DinhDang.Met(x1 - x0)} × {DinhDang.Met(y1 - y0)} từ giao trục {k.TuTrucNgang}-{k.TuTrucDoc}, chia WC NAM / WC NỮ.");
            }
        }
    }
}
