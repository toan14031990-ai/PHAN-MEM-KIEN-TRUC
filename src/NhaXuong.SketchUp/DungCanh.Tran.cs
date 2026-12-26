using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.SketchUp
{
    /// <summary>Trần và đèn từng phòng, đúng vị trí trên mặt bằng trần. Trần, đèn ở hai nhãn riêng để tắt khi nhìn từ trên xuống.</summary>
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
                if (t.MauDen is not { } m) continue;
                foreach (var q in t.Den)
                {
                    var kd = _c.Lay($"DEN|{m.Ma}|{q.RongX:0}x{q.RongY:0}", () =>
                    {
                        var x = new KhuonSk { Ten = $"{m.Ma} {m.Ten}" };
                        double cao = m.OpNoi ? 40 : 8, a = q.RongX / 2, b = q.RongY / 2, v = m.Tron ? 12 : 15;
                        x.Khoi.Add(Hop("Vỏ đèn", Vl("Đèn – vỏ trắng", 250, 250, 250), -a, -b, -cao, a, b, 0));
                        x.Khoi.Add(Hop("Mặt sáng", Vl("Đèn – mặt sáng", 255, 250, 225), -a + v, -b + v, -cao - 2, a - v, b - v, -cao));
                        return x;
                    });
                    _c.Dat(kd, NhanDen, $"Đèn {m.Ma}", new Diem3(q.X, q.Y, t.Z - H));
                }
            }
        }
    }
}
