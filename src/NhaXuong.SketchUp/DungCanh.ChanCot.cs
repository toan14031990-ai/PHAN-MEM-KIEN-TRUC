using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Core.CauHinh;

namespace NhaXuong.SketchUp
{
    /// <summary>Chân cột thép: lớp vữa, bản đế có lỗ, sườn đế, bu lông neo kèm long đen và hai đai ốc. Số liệu lấy từ <see cref="ChanCotKc"/>,
    /// cùng nguồn với tờ chi tiết chân cột của bản vẽ CAD.</summary>
    public sealed partial class DungCanh
    {
        private const string NhanChanCot = "Chân cột, bu lông neo";
        private const double DayLongDen = 5;

        private Dictionary<string, (CotKc Cot, ChanCotKc Chan)>? _chanCot;

        /// <summary>Chân cột thép theo vị trí cột trên mặt bằng.</summary>
        private Dictionary<string, (CotKc Cot, ChanCotKc Chan)> ChanCot
        {
            get
            {
                if (_chanCot != null) return _chanCot;
                _chanCot = new();
                foreach (var c in _m.KetCau.Cot) if (c.ChanCot is { } ch) _chanCot[KhoaCot(c.Cot.X, c.Cot.Y)] = (c, ch);
                return _chanCot;
            }
        }

        private static string KhoaCot(double x, double y) => $"{x:0}|{y:0}";

        /// <summary>Cột thép đứng trên bản đế, không xuyên qua lớp vữa và bản đế.</summary>
        private Thanh3D CatTaiBanDe(Thanh3D t)
        {
            if (t.Nhom is not (NhomPhanTu.Cot or NhomPhanTu.CotHoi) || !ChanCot.TryGetValue(KhoaCot(t.Dau.X, t.Dau.Y), out var c) || Math.Abs(t.Dau.Z - c.Cot.ZChan) > 1) return t;
            return new Thanh3D
            {
                Ma = t.Ma, Ten = t.Ten, KyHieu = t.KyHieu, Nhom = t.Nhom, Tang = t.Tang, VatLieu = t.VatLieu, HuongCao = t.HuongCao,
                TdDau = t.TdDau, TdCuoi = t.TdCuoi, LechDau = t.LechDau, LechCuoi = t.LechCuoi, Dau = t.Dau + Diem3.TrucZ * (HinhChanCot.CaoBanDe(c.Chan)), Cuoi = t.Cuoi,
            };
        }

        private void ChanCotThep()
        {
            foreach (var (cot, ch) in ChanCot.Values)
            {
                var td = cot.TietDien;
                double x = ch.BanDeX / 2, y = ch.BanDeY / 2, z1 = HinhChanCot.Vua, z2 = HinhChanCot.CaoBanDe(ch);
                string bl = string.Join(";", ch.BuLong.Select(p => $"{p.X:0.#},{p.Y:0.#}"));
                var k = _c.Lay($"CHANCOT|{td.H:0.#}|{td.B:0.#}|{td.Tw:0.#}|{td.Tf:0.#}|{ch.Xoay}|{ch.BanDeX:0}|{ch.BanDeY:0}|{ch.BanDeDay:0}|{ch.DuongKinh:0}|{ch.ChieuDaiNeo:0}|{ch.CoSuonDe}|{ch.SuonDay:0}|{ch.SuonCao:0}|{ch.SoSuonBung}|{ch.ChotRong:0}|{ch.ChotCao:0}|{ch.ChotDay:0}|{bl}", () =>
                {
                    string thep = Vl("Thép kết cấu sơn", 74, 98, 128);
                    var g = new KhuonSk
                    {
                        Ten = $"Chân cột {td.Ten} bản đế PL{ch.BanDeDay:0}x{ch.BanDeX:0}x{ch.BanDeY:0} {ch.SoBuLong}M{ch.DuongKinh:0}",
                        MoTa = $"Liên kết {ch.MoTa}, neo sâu {ch.ChieuDaiNeo:0}. Gốc ở mặt cổ móng, tim cột.",
                    };
                    g.Khoi.Add(Hop("Vữa không co ngót", VlBeTong, -x, -y, 0, x, y, z1));
                    Diem3[] Lo((double X, double Y) p) => Enumerable.Range(0, 16).Select(i => 2 * Math.PI * i / 16).Select(a => new Diem3(p.X + (ch.DuongKinh / 2 + 3) * Math.Cos(a), p.Y + (ch.DuongKinh / 2 + 3) * Math.Sin(a), z1)).ToArray();
                    g.Khoi.Add(CanhSketchUp.Keo("Bản đế", thep, new Diem3[] { new(-x, -y, z1), new(x, -y, z1), new(x, y, z1), new(-x, y, z1) }, new Diem3(0, 0, ch.BanDeDay), ch.BuLong.Select(p => (IEnumerable<Diem3>)Lo(p))));
                    // Trục cột: b theo bề rộng cánh, h theo chiều cao tiết diện.
                    Diem3 D(double b, double h, double z) => ch.Xoay ? new(h, b, z) : new(b, h, z);
                    double hs = ch.SuonCao, ds = ch.SuonDay, mep = ch.BanDeH / 2;
                    foreach (double tim in ch.SuonNgang)
                        foreach (int s in new[] { -1, 1 })
                        {
                            double a = td.H / 2; // vát góc trong tránh đường hàn chân cột
                            var hinh = new (double H, double Z)[] { (a, 25), (a + 25, 0), (mep, 0), (mep, Math.Min(60, hs - 1)), (a + 20, hs), (a, hs) };
                            g.Khoi.Add(CanhSketchUp.Keo("Sườn đế", thep, hinh.Select(p => D(tim - ds / 2, s * p.H, z2 + p.Z)), D(ds, 0, 0)));
                        }
                    if (ch.CoSuonDe)
                        foreach (double h in ch.SuonBungTai(td.H - 2 * td.Tf))
                            foreach (int s in new[] { -1, 1 })
                                g.Khoi.Add(CanhSketchUp.Keo("Sườn bụng", thep, new[] { D(s * td.Tw / 2, h - ds / 2, z2), D(s * td.B / 2, h - ds / 2, z2), D(s * td.B / 2, h - ds / 2, z2 + hs), D(s * td.Tw / 2, h - ds / 2, z2 + hs) }, D(0, ds, 0)));
                    if (ch.CoChot)
                        g.Khoi.Add(CanhSketchUp.Keo("Chốt chịu cắt", thep, new[] { D(-ch.ChotRong / 2, -ch.ChotDay / 2, z1), D(ch.ChotRong / 2, -ch.ChotDay / 2, z1), D(ch.ChotRong / 2, ch.ChotDay / 2, z1), D(-ch.ChotRong / 2, ch.ChotDay / 2, z1) }, new Diem3(0, 0, -ch.ChotCao)));
                    int i = 0;
                    foreach (var p in ch.BuLongCot)
                    {
                        // Móc neo quay ra phía mép bản đế, như hình đứng trên bản vẽ.
                        var ra = D(0, p.H < 0 ? -1 : 1, 0);
                        g.Con.Add(new BanSaoSk { Khuon = BuLongNeo(ch), Goc = D(p.B, p.H, 0), X = ra, Y = Diem3.TrucZ.Cheo(ra), Ten = $"Bu lông neo {++i}" });
                    }
                    return g;
                });
                _c.Dat(k, NhanChanCot, $"Chân cột {cot.Ma} {cot.Cot.ViTri}", new Diem3(cot.Cot.X, cot.Cot.Y, cot.ZChan));
            }
        }

        /// <summary>Bu lông neo bẻ móc, gốc ở mặt cổ móng, móc theo +x; long đen và hai đai ốc nằm trên bản đế.</summary>
        private KhuonSk BuLongNeo(ChanCotKc ch) => _c.Lay($"NEO|{ch.DuongKinh:0}|{ch.ChieuDaiNeo:0}|{ch.BanDeDay:0}", () =>
        {
            double d = ch.DuongKinh, z = HinhChanCot.CaoBanDe(ch), oc = 0.8 * d; string vl = Vl("Bu lông mạ kẽm", 198, 200, 196);
            var g = new KhuonSk { Ten = $"Bu lông neo M{d:0} L={ch.DaiThanhNeo:0}", MoTa = "Thanh neo bẻ móc, 1 long đen, 2 đai ốc." };
            g.Khoi.Add(CanhSketchUp.Ong("Thanh neo", vl, new Diem3(0, 0, -ch.ChieuDaiNeo - d / 2), new Diem3(0, 0, z + DayLongDen + 2.2 * d), d, 12));
            g.Khoi.Add(CanhSketchUp.Ong("Móc neo", vl, new Diem3(d / 2, 0, -ch.ChieuDaiNeo), new Diem3(4 * d, 0, -ch.ChieuDaiNeo), d, 12));
            g.Khoi.Add(CanhSketchUp.Ong("Long đen", vl, new Diem3(0, 0, z), new Diem3(0, 0, z + DayLongDen), 2.8 * d, 20));
            // Lục giác: khoảng cách hai cạnh song song 1,8d.
            double r = 0.9 * d / Math.Cos(Math.PI / 6);
            for (int i = 0; i < 2; i++)
            {
                double z0 = z + DayLongDen + i * oc;
                g.Khoi.Add(CanhSketchUp.Keo($"Đai ốc {i + 1}", vl, Enumerable.Range(0, 6).Select(j => new Diem3(r * Math.Cos(j * Math.PI / 3), r * Math.Sin(j * Math.PI / 3), z0)), new Diem3(0, 0, oc)));
            }
            return g;
        });
    }
}
