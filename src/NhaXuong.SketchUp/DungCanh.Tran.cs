using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.SketchUp
{
    /// <summary>Trần từng phòng, mọi bộ đèn (phòng, khu sản xuất, buồng thang), đúng vị trí trên mặt bằng. Trần, đèn ở hai nhãn riêng để tắt khi nhìn từ trên xuống.</summary>
    public sealed partial class DungCanh
    {
        private const string NhanTran = "Trần", NhanDen = "Đèn";

        private string VlTran(LoaiTran l) => l switch
        {
            LoaiTran.Panel => Vl("Trần panel", 236, 238, 240),
            LoaiTran.ChongAmTha or LoaiTran.ChongAmChim => Vl("Trần chống ẩm", 226, 238, 236),
            _ => Vl("Trần thạch cao", 245, 245, 242),
        };

        private void Tran()
        {
            const double TyTreo = 250; // tới xà gồ, đáy sàn
            foreach (var t in _m.KienTruc.Tran)
            {
                double w = t.X1 - t.X0, d = t.Y1 - t.Y0, day = t.Loai == LoaiTran.Panel ? 50 : 12;
                const double N = 12, H = 3; // nửa bề rộng xương nổi, phần xương lộ dưới tấm
                var k = new KhuonSk { Ten = $"Trần {t.Phong.Ten} tầng {t.Tang}", MoTa = $"{TranDinhVi.TenLoai(t.Loai)}, cao {t.Cao:0}" };
                k.Khoi.Add(Hop("Tấm trần", VlTran(t.Loai), 0, 0, 0, w, d, day));
                string xuong = Vl("Xương, khe ghép trần", 205, 208, 210);
                double n = t.LaTamTha ? N : 4;
                foreach (var x in t.NetX) k.Khoi.Add(Hop("Xương trần", xuong, Math.Max(0, x - t.X0 - n), 0, -H, Math.Min(w, x - t.X0 + n), d, 0));
                foreach (var y in t.NetY) k.Khoi.Add(Hop("Xương trần", xuong, 0, Math.Max(0, y - t.Y0 - n), -H, w, Math.Min(d, y - t.Y0 + n), 0));
                _c.Dat(_c.Gop(k), NhanTran, k.Ten, new Diem3(t.X0, t.Y0, t.Z));
            }
            foreach (var d in _m.KienTruc.CacDen())
            {
                var m = d.Mau;
                bool treo = m.Ten.Contains("highbay");
                var kd = _c.Lay($"DEN|{m.Ma}|{d.RongX:0}x{d.RongY:0}", () =>
                {
                    var x = new KhuonSk { Ten = $"{m.Ma} {m.Ten}" };
                    double cao = m.Cao, a = d.RongX / 2, b = d.RongY / 2, v = m.Tron ? 12 : 15;
                    KhoiSk Than(string ten, string vl, double z0, double z1, double lui = 0, double tyLe = 1) => m.Tron
                        ? CanhSketchUp.Ong(ten, vl, new Diem3(0, 0, z0), new Diem3(0, 0, z1), 2 * (a * tyLe - lui))
                        : Hop(ten, vl, -a * tyLe + lui, -b * tyLe + lui, z0, a * tyLe - lui, b * tyLe - lui, z1);
                    string vo = Vl("Đèn – vỏ trắng", 250, 250, 250);
                    if (treo)
                    {
                        // Đèn nhà xưởng: thân tản nhiệt nhỏ phía trên, chao rộng phía dưới, ty treo.
                        string than = Vl("Đèn – thân nhôm", 90, 94, 98);
                        x.Khoi.Add(Hop("Ty treo", than, -5, -5, 0, 5, 5, TyTreo));
                        x.Khoi.Add(Than("Thân đèn", than, -cao * 0.6, 0, tyLe: 0.5));
                        x.Khoi.Add(Than("Chao đèn", vo, -cao, -cao * 0.6));
                    }
                    else x.Khoi.Add(Than("Vỏ đèn", vo, -cao, 0));
                    x.Khoi.Add(Than("Mặt sáng", Vl("Đèn – mặt sáng", 255, 250, 225), -cao - 2, -cao, v));
                    return x;
                });
                _c.Dat(kd, NhanDen, $"Đèn {m.Ma}", new Diem3(d.X, d.Y, d.Z));
            }
        }
    }
}
