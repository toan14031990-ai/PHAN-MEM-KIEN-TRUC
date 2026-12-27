using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.SketchUp;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Khối 3D của thiết bị vệ sinh, để mặt đứng và mặt cắt chi tiết có hình thật. Bề ngang và chiều sâu theo ký hiệu trên mặt bằng,
    /// chiều cao lắp đặt theo loại thông dụng. Hệ cục bộ: x dọc tường, y ra khỏi tường, z lên từ mặt sàn.</summary>
    internal static class ThietBi3D
    {
        public const string Nhan = "Thiết bị vệ sinh";
        public const double CaoBanLavabo = 800, CaoXi = 400, CaoTieu = 600;
        private const string Su = "Sứ vệ sinh", Da = "Đá granite", Inox = "Inox";

        public static string Ten(LoaiThietBiVs l) => l switch
        {
            LoaiThietBiVs.XiBet => "Xí bệt", LoaiThietBiVs.TieuNam => "Tiểu nam", LoaiThietBiVs.Lavabo => "Lavabo", LoaiThietBiVs.ChauGiat => "Chậu giặt (lau sàn)", _ => "",
        };

        public static IEnumerable<KhoiVung> Dung(ThietBiVsDinhVi t, double zSan, Hop3 hop)
        {
            string ten = Ten(t.Loai);
            if (ten == "") yield break;
            var y = new Diem3(t.Huong.X, t.Huong.Y, 0).DonVi; var x = y.Cheo(Diem3.TrucZ); var g = new Diem3(t.Goc.X, t.Goc.Y, zSan);
            foreach (var k in Khoi(t))
                if (LayKhoi.Dua(k, p => g + x * p.X + y * p.Y + Diem3.TrucZ * p.Z, Nhan, ten, ten, hop) is { } v) yield return v;
        }

        private static IEnumerable<KhoiSk> Khoi(ThietBiVsDinhVi t)
        {
            switch (t.Loai)
            {
                case LoaiThietBiVs.Lavabo:
                {
                    double l = t.Dai / 2, sau = BoTriKienTruc.SauBanLavabo, h = CaoBanLavabo;
                    var lo = Elip(0, 331, 330, 165, h - 20);
                    yield return CanhSketchUp.Keo("Mặt bàn đá", Da, new Diem3[] { new(-l, 0, h - 20), new(l, 0, h - 20), new(l, sau, h - 20), new(-l, sau, h - 20) }, new Diem3(0, 0, 20), new[] { (IEnumerable<Diem3>)lo });
                    yield return CanhSketchUp.Hop("Diềm bàn đá", Da, -l, sau - 20, h - 140, l, sau, h - 20);
                    yield return CanhSketchUp.Hop("Gờ chắn nước", Da, -l, 0, h, l, 20, h + 100);
                    yield return Xoay("Chậu rửa", Su, 0, 331, 330, 165, (0.95, h - 20), (0.8, h - 110), (0, h - 150), (0, h - 165), (0.85, h - 125), (1.0, h - 20));
                    yield return CanhSketchUp.Ong("Vòi rửa", Inox, new(0, 111, h), new(0, 111, h + 150), 36);
                    yield return CanhSketchUp.ThanhHop("Vòi rửa", Inox, new(0, 111, h + 140), new(0, 215, h + 125), 30, 20);
                    yield return CanhSketchUp.Ong("Ống thoát", Inox, new(0, 331, h - 330), new(0, 331, h - 165), 40);
                    yield return CanhSketchUp.Ong("Ống thoát", Inox, new(0, 331, h - 310), new(0, 0, h - 310), 40);
                    break;
                }
                case LoaiThietBiVs.XiBet:
                    yield return Xoay("Thân xí", Su, 0, 450, 180, 230, (0.72, CaoXi), (0.5, CaoXi - 180), (0, CaoXi - 220), (0, 0), (0.6, 0), (0.62, 160), (1, CaoXi - 40), (1, CaoXi));
                    yield return CanhSketchUp.Hop("Thân xí", Su, -110, 0, 0, 110, 290, CaoXi - 40);
                    yield return CanhSketchUp.Hop("Két nước", Su, -190, 10, CaoXi - 40, 190, 190, CaoXi + 360);
                    yield return CanhSketchUp.Hop("Nắp két", Su, -198, 5, CaoXi + 360, 198, 198, CaoXi + 385);
                    yield return CanhSketchUp.Keo("Nắp xí", Su, Elip(0, 445, 185, 235, CaoXi), new Diem3(0, 0, 25), null, true);
                    break;
                case LoaiThietBiVs.TieuNam:
                {
                    // Mặt bên của bồn tiểu treo tường, mép dưới cách sàn 600.
                    double z = CaoTieu;
                    var ben = new (double Y, double Z)[] { (0, z - 80), (120, z - 80), (290, z - 10), (310, z + 50), (150, z + 120), (90, z + 420), (60, z + 460), (0, z + 460) };
                    yield return CanhSketchUp.Keo("Bồn tiểu", Su, ben.Select(p => new Diem3(-165, p.Y, p.Z)), new Diem3(330, 0, 0));
                    yield return CanhSketchUp.Ong("Van xả nhấn", Inox, new(0, 45, z + 460), new(0, 45, z + 640), 28);
                    yield return CanhSketchUp.Ong("Ống thoát", Inox, new(0, 60, z - 80), new(0, 60, z - 200), 50);
                    break;
                }
                case LoaiThietBiVs.ChauGiat:
                    yield return CanhSketchUp.Keo("Thành chậu", Su, new Diem3[] { new(-221, 0, 60), new(221, 0, 60), new(221, 530, 60), new(-221, 530, 60) }, new Diem3(0, 0, 440),
                        new[] { (IEnumerable<Diem3>)new Diem3[] { new(-181, 40, 60), new(181, 40, 60), new(181, 490, 60), new(-181, 490, 60) } });
                    yield return CanhSketchUp.Hop("Đáy chậu", Su, -221, 0, 0, 221, 530, 60);
                    break;
            }
        }

        private static List<Diem3> Elip(double x, double y, double a, double b, double z, int canh = 36) =>
            Enumerable.Range(0, canh).Select(i => 2 * Math.PI * i / canh).Select(g => new Diem3(x + a * Math.Cos(g), y + b * Math.Sin(g), z)).ToList();

        /// <summary>Vỏ mỏng tròn xoay quanh trục đứng: biên dạng (tỷ lệ bán kính, cao độ) đi từ mép trong xuống đáy rồi lên mép ngoài.</summary>
        private static KhoiSk Xoay(string ten, string vl, double x, double y, double a, double b, params (double R, double Z)[] bien)
        {
            const int n = 36;
            var k = new KhoiSk { Ten = ten, VatLieu = vl, Tron = true };
            Diem3 P((double R, double Z) q, int i) { double g = 2 * Math.PI * (i % n) / n; return new(x + a * q.R * Math.Cos(g), y + b * q.R * Math.Sin(g), q.Z); }
            for (int j = 0; j < bien.Length; j++)
            {
                var p = bien[j]; var q = bien[(j + 1) % bien.Length];
                if (p.R == 0 && q.R == 0) continue;
                for (int i = 0; i < n; i++)
                    k.Mat.Add(new MatSk { Vong = p.R == 0 ? new() { P(p, 0), P(q, i + 1), P(q, i) } : q.R == 0 ? new() { P(p, i), P(p, i + 1), P(q, 0) } : new() { P(p, i), P(p, i + 1), P(q, i + 1), P(q, i) } });
            }
            return k;
        }
    }
}
