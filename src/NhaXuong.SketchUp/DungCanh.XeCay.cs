using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;

namespace NhaXuong.SketchUp
{
    /// <summary>Xe trong ô đỗ và cây trong sân. Tên bản sao có mã mẫu trong ngoặc vuông để trang quay video thay bằng tệp mẫu.</summary>
    public sealed partial class DungCanh
    {
        private KhuonSk Mau(string ma, string ten) => _c.Lay("MAU|" + ma, () =>
        {
            bool xe = ma.StartsWith("xe_", StringComparison.Ordinal); var g = new KhuonSk { Ten = ten, MoTa = xe ? "Mẫu xe: asam-openx-assets, Persival GmbH, giấy phép MPL-2.0 và CC-BY-4.0, đã bỏ logo và làm nhẹ." : "Mẫu cây dựng bằng EZ-Tree, giấy phép MIT." };
            foreach (var (vai, (r, gr, b), mat) in MauXeCay.Doc(ma))
            {
                var (k, vl) = vai switch
                {
                    "son" => ("Thân xe", $"Sơn {ten.ToLowerInvariant()}"), "kinh" => ("Kính", "Kính xe tối"), "lop" => ("Lốp", "Lốp xe"), "mam" => ("Mâm", "Mâm xe hợp kim"), "crom" => ("Viền", "Viền crôm xe"),
                    "den" => ("Ốp nhựa", "Ốp nhựa đen của xe"), "denDo" => ("Đèn sau", "Đèn xe đỏ"), "denCam" => ("Đèn báo rẽ", "Đèn xe cam"), "denTrang" => ("Đèn trước", "Đèn xe trắng"),
                    "vo" => ("Thân, cành", "Vỏ cây"), _ => ("Lá", "Lá cây"),
                };
                var h = new KhoiSk { Ten = k, VatLieu = Vl(vl, r, gr, b), Muot = vai != "la", AnhTungMat = vai == "la" };
                h.Mat.AddRange(mat); g.Khoi.Add(h);
            }
            return g;
        });

        /// <summary>Đặt một mẫu, trục x của mẫu quay <paramref name="goc"/> độ so với trục x của hệ mặt tiền.</summary>
        private void DatMau(string ma, string ten, Diem3 p, Diem3 ux, Diem3 uy, double goc)
        {
            double t = goc * Math.PI / 180, c = Math.Round(Math.Cos(t), 9), s = Math.Round(Math.Sin(t), 9);
            _c.Dat(Mau(ma, ten), NhanCanhQuan, $"{ten} [{ma}]", p, ux * c + uy * s, uy * c - ux * s);
        }

        /// <summary>Xe trong các ô đỗ, đầu xe quay ra đường, chừa vài ô trống. tim: tim ô đầu tiên; mep: mép ô phía đường trước nhà.</summary>
        private void XeTrongO(Func<double, double, double, Diem3> P, Diem3 ux, Diem3 uy, double tim, double mep, double rongO, double daiO, int soO)
        {
            var ds = new[] { (0, "xe_sedan_trang", "Xe con trắng"), (1, "xe_suv_do", "Xe gầm cao đỏ"), (3, "xe_gam_cao_xanh", "Xe gầm cao xanh"), (4, "xe_sedan_bac", "Xe con bạc"), (6, "xe_suv_den", "Xe gầm cao đen"), (7, "xe_sedan_trang", "Xe con trắng"), (9, "xe_gam_cao_xanh", "Xe gầm cao xanh"), (10, "xe_van_trang", "Xe van trắng") };
            foreach (var (i, ma, ten) in ds) if (i < soO) DatMau(ma, ten, P(tim + i * rongO, mep - daiO / 2, CaoNhua), ux, uy, -90);
        }

        /// <summary>Cây bóng mát ở hai đầu bãi cỏ trước, cây tán hẹp sát rào hai bên và phía sau, bụi thấp sau ô đỗ và trước nhà.
        /// Không cây nào đứng giữa bãi đỗ xe chữa cháy và nhà (QCVN 06:2022/BXD, 6.2.7), không che cửa chính và logo.</summary>
        private void Cay(Func<double, double, double, Diem3> P, Diem3 ux, Diem3 uy, double W, double x0, double x1, double y0, double y1, double nT, double nP, double nTr, double nS, double xNhaBaoVe, IReadOnlyList<double> den, (double A, double B) nhaDeXe, (double A, double B) oDo, double dayODo, IEnumerable<(double A, double B)> daiTruoc)
        {
            int n = 0;
            void Dat(string ma, string ten, double x, double y) => DatMau(ma, ten, P(x, y, CaoCo), ux, uy, (n++ * 137) % 360);
            const double tan = 3900, tanHep = 2000;
            // Bãi cỏ trước, đầu trái: từ rào tới sân nhà bảo vệ. Đầu phải: chỉ ngoài phạm vi nhà để không che logo.
            for (double x = x0 + tan + 700; x + tan < Math.Min(xNhaBaoVe - 1200, W * 0.3); x += 8800) Dat(n % 2 == 0 ? "cay_bong_1" : "cay_bong_2", "Cây bóng mát", x, y0 + 8000);
            if (x1 - tan - 700 > Math.Max(W + 1500, oDo.B + 1000)) Dat("cay_bong_2", "Cây bóng mát", x1 - tan - 700, y0 + 7000);
            // Hai bên và phía sau: dải cỏ giữa đường và rào, xen giữa các đèn.
            foreach (int ben in new[] { -1, 1 })
            {
                double rong = ben < 0 ? nT - x0 : x1 - nP; if (rong < 2 * tanHep - 100) continue;
                double x = ben < 0 ? x0 + 300 + tanHep - 200 : x1 - 300 - tanHep + 200;
                for (int i = 0; i + 1 < den.Count; i++)
                    foreach (double k in new[] { 1 / 3.0, 2 / 3.0 })
                    {
                        double y = den[i] + (den[i + 1] - den[i]) * k;
                        if (ben > 0 && y > nhaDeXe.A - tanHep - 300 && y < nhaDeXe.B + tanHep + 300) continue;
                        Dat("cay_hep", "Cây tán hẹp", x, y);
                    }
            }
            if (y1 - nS >= 2 * tanHep - 100) for (double x = nT + 4000; x <= nP - 4000; x += 9000) Dat("cay_hep", "Cây tán hẹp", x, y1 - 300 - tanHep + 200);
            // Bụi thấp.
            if (oDo.B > oDo.A) for (double x = oDo.A + 900; x <= oDo.B - 800; x += 2300) Dat(n % 2 == 0 ? "bui_1" : "bui_2", "Bụi", x, dayODo - 1100);
            foreach (var (a, b) in daiTruoc) for (double x = a + 1600; x <= b - 1500; x += 2600) Dat(n % 2 == 0 ? "bui_1" : "bui_2", "Bụi", x, -DaiTruoc + 1300);
        }
    }
}
