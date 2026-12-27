using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BanVe;

namespace NhaXuong.SketchUp
{
    /// <summary>Hàng rào, cổng, nhà bảo vệ theo mô hình SketchUp của anh Toản. Trụ, hoa sắt, nhà bảo vệ, đầu máy cổng và biển cổng lấy nguyên hình từ tệp đó;
    /// chân rào, thanh ngang, vòm cổng xếp dựng lại theo số đo để co được theo chiều dài khoang.</summary>
    public sealed partial class DungCanh
    {
        private const string NhanHangRao = "Hàng rào, nhà bảo vệ";
        /// <summary>Bước trụ của mẫu, khoang nhỏ nhất còn đủ chỗ cho tấm hoa sắt dài 3520.</summary>
        private const double BuocTru = SanDuongDinhVi.BuocTru, KhoangMin = 3850;
        /// <summary>Lối xe, từ mép biển cổng tới trụ rào bên phải.</summary>
        private const double RongCong = SanDuongDinhVi.RongCong;
        /// <summary>Từ mép trái nhà bảo vệ tới mép phải trụ cổng phụ; từ đó tới mép phải biển cổng.</summary>
        private const double DaiNhaBaoVe = SanDuongDinhVi.DaiNhaBaoVe, DaiBienCong = SanDuongDinhVi.DaiBienCong;

        private static readonly Lazy<Dictionary<string, List<(string Vai, KhoiSk Khoi)>>> HinhMau = new(() =>
        {
            using var s = typeof(DungCanh).Assembly.GetManifestResourceStream("NhaXuong.SketchUp.hang_rao_nha_bao_ve.json") ?? throw new InvalidOperationException("Thiếu hang_rao_nha_bao_ve.json.");
            using var d = JsonDocument.Parse(s);
            var kq = new Dictionary<string, List<(string, KhoiSk)>>();
            foreach (var o in d.RootElement.GetProperty("khoi").EnumerateObject())
                kq[o.Name] = o.Value.EnumerateArray().Select(k =>
                {
                    var so = k[1].EnumerateArray().Select(x => x.GetInt32() / 10.0).ToArray();
                    List<Diem3> Vong(JsonElement v) => v.EnumerateArray().Select(i => { int j = 3 * i.GetInt32(); return new Diem3(so[j], so[j + 1], so[j + 2]); }).ToList();
                    var h = new KhoiSk();
                    foreach (var m in k[2].EnumerateArray()) { var v = m.EnumerateArray().Select(Vong).ToList(); h.Mat.Add(new MatSk { Vong = v[0], Lo = v.Skip(1).ToList() }); }
                    return (k[0].GetString()!, h);
                }).ToList();
            return kq;
        });

        private string VlTruRao => Vl("Hàng rào – trụ, chân tường sơn trắng", 234, 235, 232);
        private string VlHoaSat => Vl("Hàng rào – hoa sắt thép sơn đen", 52, 56, 60);

        private void ThemMau(KhuonSk k, string hinh)
        {
            foreach (var (vai, h) in HinhMau.Value[hinh])
            {
                var (ten, vl) = vai switch
                {
                    "truRao" => ("Trụ", VlTruRao),
                    "thepRao" => ("Hoa sắt", VlHoaSat),
                    "tuong" => ("Tường, mái", Vl("Nhà bảo vệ – tường sơn trắng", 236, 236, 232)),
                    "nhom" => ("Khung cửa", Vl("Nhà bảo vệ – Khung nhôm", 57, 59, 60)),
                    "kinh" => ("Kính", Vl("Nhà bảo vệ – kính", 112, 138, 148, 0.4)),
                    "thep" => ("Cổng phụ", Vl("Cổng phụ – thép sơn đen", 58, 58, 58)),
                    "den" => ("Đèn", Vl("Đèn tuýp", 250, 244, 224)),
                    "thepCong" => ("Khung đầu máy", VlThepCong),
                    "thanMay" => ("Đầu máy", Vl("Cổng xếp – vỏ đầu máy", 214, 217, 218)),
                    "manHinh" => ("Màn hình", Vl("Màn hình cổng xếp", 20, 22, 26)),
                    "bien" => ("Tường biển", Vl("Biển cổng – tường ốp đá", 183, 177, 166)),
                    _ => ("Bảng", Vl("Biển cổng – mặt bảng trắng", 246, 246, 243)),
                };
                k.Khoi.Add(new KhoiSk { Ten = ten, VatLieu = vl, Mat = h.Mat });
            }
        }

        private string VlThepCong => Vl("Cổng xếp – thép sơn xám", 74, 78, 82);

        /// <summary>Rào dọc theo <paramref name="doc"/> từ tim trụ đầu, dài <paramref name="dai"/>; chia khoang đều gần bước mẫu nhất.</summary>
        private void ChayRao(Diem3 dau, Diem3 doc, double dai, bool truDau = true, bool truCuoi = true)
        {
            if (dai < 600) return;
            int n = Math.Max(1, (int)Math.Round(dai / BuocTru)); while (n > 1 && dai / n < KhoangMin) n--;
            double b = Math.Round(dai / n, 1); var vao = Diem3.TrucZ.Cheo(doc);
            var tru = _c.Lay("RAO|TRU", () => { var k = new KhuonSk { Ten = "Trụ rào 300x300 cao 2500" }; ThemMau(k, "truRao"); return k; });
            var hoa = _c.Lay("RAO|HOA", () => { var k = new KhuonSk { Ten = "Hoa sắt hàng rào 3520x1695" }; ThemMau(k, "hoaSat"); return k; });
            var chan = _c.Lay($"RAO|CHAN|{b:0.#}", () =>
            {
                var k = new KhuonSk { Ten = $"Chân rào, thanh ngang khoang {b:0}" };
                k.Khoi.Add(Hop("Chân rào", VlTruRao, 150, 0, 0, b - 150, 150, 600));
                k.Khoi.Add(Hop("Thanh ngang dưới", VlHoaSat, 130, 50, 800, b - 130, 72, 830)); k.Khoi.Add(Hop("Thanh ngang trên", VlHoaSat, 130, 40, 2000, b - 130, 62, 2030));
                return k;
            });
            for (int i = 0; i <= n; i++)
            {
                var p = dau + doc * (dai * i / n);
                if ((i > 0 || truDau) && (i < n || truCuoi)) _c.Dat(tru, NhanHangRao, "Trụ rào", p, doc, vao);
                if (i == n) break;
                _c.Dat(chan, NhanHangRao, "Chân rào", p, doc, vao);
                if (b >= KhoangMin) _c.Dat(hoa, NhanHangRao, "Hoa sắt hàng rào", p + doc * ((b - BuocTru) / 2), doc, vao);
            }
        }

        /// <summary>Rào bốn phía, cổng và nhà bảo vệ ở mặt đường. Hệ mặt tiền: x sang phải, y vào trong; lối xe từ <paramref name="cong"/> sang phải.</summary>
        private void HangRao(Func<double, double, double, Diem3> P, Diem3 ux, Diem3 uy, double x0, double x1, double yTruoc, double ySau, double cong)
        {
            double xNha = cong - DaiBienCong - DaiNhaBaoVe;
            var nha = _c.Lay("NHABAOVE", () => { var k = new KhuonSk { Ten = "Nhà bảo vệ 4250x3500 và cổng phụ", MoTa = "Lấy từ mô hình mẫu của anh Toản." }; ThemMau(k, "nhaBaoVe"); return k; });
            _c.Dat(nha, NhanHangRao, "Nhà bảo vệ", P(xNha, yTruoc - 300, 0), ux, uy);
            // Trong tệp mẫu mặt biển quay về phía +y, nên đặt xoay nửa vòng.
            var gCong = P(cong + 5073, yTruoc + 310, 0);
            _c.Dat(_c.Lay("CONGXEP", CongXep), NhanHangRao, "Cổng xếp", gCong, -ux, -uy);
            if (ChuLogo.Chon(ChuLogo.CachXep(_m.CongTrinh.KienTruc), new[] { 900.0, 800, 700, 600, 500, 400, 300, 200 }, (h, w) => w <= 2000 ? new MatTien.O(0, w, 0, h) : null) is { } lg)
            {
                var k = new KhuonSk { Ten = "Logo và số điện thoại biển cổng" };
                VeLogo(k, VlDiem, lg.O.Cao, lg.Hinh, 12);
                _c.Dat(_c.Gop(k), NhanHangRao, "Logo biển cổng", gCong - ux * 6349.5 - uy * 773 + Diem3.TrucZ * (991 - lg.O.Cao / 2), ux, uy);
            }
            ChayRao(P(x0, yTruoc, 0), ux, xNha - 150 - x0); ChayRao(P(cong + RongCong + 150, yTruoc, 0), ux, x1 - cong - RongCong - 150);
            ChayRao(P(x1, yTruoc, 0), uy, ySau - yTruoc, truDau: false); ChayRao(P(x1, ySau, 0), -ux, x1 - x0, truDau: false); ChayRao(P(x0, ySau, 0), -uy, ySau - yTruoc, truDau: false, truCuoi: false);
        }

        /// <summary>Cổng xếp đang mở một phần: vòm thép bước 380, thanh chéo hai bên, bánh xe, đầu máy và tường biển cổng.</summary>
        private KhuonSk CongXep()
        {
            var k = new KhuonSk { Ten = "Cổng xếp và biển cổng" }; ThemMau(k, "cong");
            const double y0 = 60, y1 = 560, z0 = 44, z1 = 1544, r = 250, day = 45;
            IEnumerable<Diem3> Vom(double lui) // từ chân này qua đỉnh sang chân kia
            {
                yield return new Diem3(0, y0 + lui, z0);
                for (int i = 0; i <= 8; i++) { double g = Math.PI * (1 - i / 8.0); yield return new Diem3(0, (y0 + y1) / 2 + (r - lui) * Math.Cos(g), z1 - r + (r - lui) * Math.Sin(g)); }
                yield return new Diem3(0, y1 - lui, z0);
            }
            string den = Vl("Cổng xếp – Bánh xe cao su", 34, 35, 37); int so = 0;
            for (double x = 570; x < 5073; x += 380, so++)
            {
                var g = new Diem3(x - day / 2, 0, 0);
                k.Khoi.Add(CanhSketchUp.Keo("Vòm", VlThepCong, Vom(0).Concat(Vom(day).Reverse()).Select(p => p + g), new Diem3(day, 0, 0)));
                if (so % 3 == 0) foreach (double y in new[] { y0 + 5, y1 - 40 }) k.Khoi.Add(CanhSketchUp.Ong("Bánh xe", den, new Diem3(x, y, 50), new Diem3(x, y + 35, 50), 100, 12));
                foreach (double y in new[] { y0 + 50, y1 - 50 })
                {
                    double dx = Math.Min(1140, 5130 - x); if (dx < 300) continue;
                    k.Khoi.Add(CanhSketchUp.ThanhHop("Thanh chéo", VlThepCong, new Diem3(x, y - 8, 190), new Diem3(x + dx, y - 8, 190 + dx), 12, 25));
                    k.Khoi.Add(CanhSketchUp.ThanhHop("Thanh chéo", VlThepCong, new Diem3(x, y + 8, 1330), new Diem3(x + dx, y + 8, 1330 - dx), 12, 25));
                }
            }
            return k;
        }
    }
}
