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
    }
}
