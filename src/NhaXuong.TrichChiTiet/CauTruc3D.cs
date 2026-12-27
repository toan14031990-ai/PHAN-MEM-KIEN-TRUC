using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.SketchUp;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Vai cột, ray và cầu trục. Cầu trục là thiết bị của nhà cung cấp nên chỉ dựng hình bao theo Lk, Hk, B1 như trên mặt cắt.</summary>
    internal sealed partial class LienKet3D
    {
        private void VaiCot()
        {
            if (KC.DamCauTruc is not { } dam) return;
            foreach (var k in KC.KhungNgang)
                foreach (var v in k.Vai)
                {
                    if (KC.Cot.Where(c => Math.Abs(c.Cot.X - k.X) < 1 && Math.Abs(c.Cot.Y - v.YCot) < 1).Select(c => c.TietDien).FirstOrDefault() is not { } td) continue;
                    int g = Math.Sign(v.YRay - v.YCot); double x = k.X, mat = v.YCot + g * td.H / 2, dau = mat + g * v.ConSon, z = v.ZVai, h = v.ChieuCao, b = td.B / 2, giua = h / 2;
                    Nut.Add(new($"Vai cột đỡ dầm cầu trục {k.Truc}-{v.TrucDoc}", new(x, (mat + dau) / 2, z - giua / 2)));
                    var bien = new[] { (mat, z), (dau, z), (dau, z - giua), (mat, z - h) };
                    if (k.VatLieu != VatLieuKc.Thep)
                    {
                        Them(new(x, mat, z), v.ConSon + h, () => new[] { ($"Vai cột bê tông cao {h:0}", CanhSketchUp.Keo("Vai cột", "Bê tông cốt thép", bien.Select(p => new Diem3(x - b, p.Item1, p.Item2)), new Diem3(2 * b, 0, 0))) });
                        continue;
                    }
                    const double t = 12; double doc = (h - giua) / Math.Abs(dau - mat);
                    Them(new(x, mat, z), v.ConSon + h, () => new[]
                    {
                        Ban("Bụng vai cột PL12", new[] { (mat, z - t), (dau, z - t), (dau, z - giua + t), (mat, z - h + t) }, x - t / 2, x + t / 2),
                        Ban($"Cánh trên vai cột PL12x{td.B:0}", ChuNhat(mat, z - t, dau, z), x - b, x + b),
                        Ban($"Cánh dưới vai cột PL12x{td.B:0}", new[] { (mat, z - h), (dau, z - giua), (dau, z - giua + t), (mat, z - h + t) }, x - b, x + b),
                        Ban("Sườn đầu vai PL12", ChuNhat(dau - g * t, z - giua + t + doc * t, dau, z - t), x - b + 5, x + b - 5),
                    }.Concat(new[] { -1, 1 }.SelectMany(sx => new[] { -1, 1 }.SelectMany(sy => Bu(new(x + sx * 50, v.YRay + sy * (dam.B / 2 - 35), z + (dam.Tf - t) / 2), Diem3.TrucZ, t + dam.Tf, 20)))));
                }
        }

        /// <summary>Ray và cầu trục của các nhịp có cầu trục, chỗ đứng của cầu trục như trên hình đã khoanh.</summary>
        public IEnumerable<KhoiVung> CauTruc(Hop3 hop, VungTrich v, VungKhongGian k)
        {
            var qc = _m.QuyTacKienTruc.CauTruc; var truc = _m.LuoiTruc.TrucDocChinh.OrderBy(t => t.ToaDo).ToList(); var ray = KC.Ray;
            IEnumerable<KhoiVung> Ra(string khuon, IEnumerable<KhoiSk> ds) => ds.Select(s => LayKhoi.Dua(s, p => p, NhanCauTruc, khuon, khuon, hop)).OfType<KhoiVung>();
            foreach (var c in _m.CongTrinh.CauTruc.Where(c => c.Nhip >= 1 && c.Nhip < truc.Count))
            {
                var doan = DoanChayCauTruc.Tinh(c, _m.LuoiTruc, qc); double r1 = truc[c.Nhip - 1].ToaDo + c.TimRayDenTruc, r2 = truc[c.Nhip].ToaDo - c.TimRayDenTruc, z = c.CaoDoDinhRay;
                double hr = ray?.H ?? qc.ChieuCaoRay * 0.8, br = ray?.B ?? 100, dem = qc.ChieuCaoRay - hr;
                foreach (double y in new[] { r1, r2 })
                {
                    double a = br * 0.28, e = br * 0.07, f = z - hr;
                    var bien = new (double Y, double Z)[] { (-br / 2, f), (br / 2, f), (br / 2, f + hr * 0.1), (e, f + hr * 0.2), (e, z - hr * 0.3), (a, z - hr * 0.25), (a, z), (-a, z), (-a, z - hr * 0.25), (-e, z - hr * 0.3), (-e, f + hr * 0.2), (-br / 2, f + hr * 0.1) };
                    foreach (var q in Ra(ray == null ? "Ray cầu trục" : $"Ray cầu trục {ray.Ten}", new[] { CanhSketchUp.Keo("Ray cầu trục", "Thép ray", bien.Select(p => new Diem3(doan.X0, y + p.Y, p.Z)), new Diem3(doan.X1 - doan.X0, 0, 0)) })) yield return q;
                    if (dem > 3) foreach (var q in Ra("Bản đệm ray", new[] { CanhSketchUp.Hop("Bản đệm ray", Thep, doan.X0, y - br / 2 - 40, f - dem, doan.X1, y + br / 2 + 40, f) })) yield return q;
                }
                if (Cho(c, doan, v, k) is not { } x) continue;
                var gb = qc.Tra(c.SucNang); double hk = c.ChieuCaoGabarit ?? gb.Hk, b1 = c.B1 ?? gb.B1;
                foreach (var q in Ra($"Cầu trục {c.SucNang.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')} T (theo nhà cung cấp)", ThanCauTruc(x, r1, r2, z, hk, b1, v))) yield return q;
            }
        }

        /// <summary>Hoành độ cầu trục đang đứng; null khi hình đã khoanh không vẽ cầu trục.</summary>
        private double? Cho(Core.MoHinh.CauTruc c, DoanChay doan, VungTrich v, VungKhongGian k)
        {
            if (v.Hinh.Loai != LoaiHinhVe.MatCat) return null;
            var n = v.Hinh.HuongNhin;
            // Mặt cắt ngang nhà: cầu trục đứng ngay sau mặt phẳng cắt.
            if (Math.Abs(n.X) > 0.5) { double x = n.X > 0 ? k.MatNhin : -k.MatNhin; return doan.Chua(x) ? x + Math.Sign(n.X) * 1500 : null; }
            // Mặt cắt dọc: giữa khoang cột gần giữa đường chạy, như trên hình.
            double u = n.Y > 0 ? 1 : -1, giua = u * (doan.X0 + doan.X1) / 2; var t = _m.LuoiTruc.TrucNgangChinh.Select(q => u * q.ToaDo).OrderBy(q => q).ToList();
            return t.Count < 2 ? null : u * t.Zip(t.Skip(1), (a, b) => (a + b) / 2).OrderBy(q => Math.Abs(q - giua - 1)).First();
        }

        private static IEnumerable<KhoiSk> ThanCauTruc(double x, double r1, double r2, double z, double hk, double b1, VungTrich v)
        {
            const string vl = "Thép cầu trục sơn"; double lk = r2 - r1, rong = 2600, z0 = z + 0.12 * hk;
            foreach (double y in new[] { r1, r2 })
            {
                yield return CanhSketchUp.Hop("Dầm đầu cầu trục", vl, x - rong / 2, y - Math.Min(b1, 150), z0, x + rong / 2, y + Math.Min(b1, 150), z + 0.4 * hk);
                foreach (int s in new[] { -1, 1 }) yield return CanhSketchUp.Ong("Bánh xe cầu trục", vl, new(x + s * (rong / 2 - 350), y - 40, z + 0.1 * hk), new(x + s * (rong / 2 - 350), y + 40, z + 0.1 * hk), 0.2 * hk, 20);
            }
            foreach (int s in new[] { -1, 1 }) yield return CanhSketchUp.Hop("Dầm chính cầu trục", vl, x + s * 900 - 200, r1 + 180, z - 0.08 * hk, x + s * 900 + 200, r2 - 180, z + 0.6 * hk);
            // Xe con đứng ở khoảng 1/3 nhịp bên trái người nhìn.
            double yx = v.Hinh.HuongNhin.X > 0 ? r2 - 0.35 * lk : r1 + 0.35 * lk;
            yield return CanhSketchUp.Hop("Xe con", vl, x - 1100, yx - 450, z + 0.6 * hk, x + 1100, yx + 450, z + 0.72 * hk);
            yield return CanhSketchUp.Ong("Tang cuốn", vl, new(x - 500, yx, z + 0.86 * hk), new(x + 500, yx, z + 0.86 * hk), 0.28 * hk, 20);
            yield return CanhSketchUp.Ong("Cáp", vl, new(x, yx, z - 0.4 * hk), new(x, yx, z + 0.72 * hk), 40, 8);
            yield return CanhSketchUp.Hop("Cụm móc", vl, x - 150, yx - 150, z - 0.9 * hk, x + 150, yx + 150, z - 0.4 * hk);
        }
    }
}
