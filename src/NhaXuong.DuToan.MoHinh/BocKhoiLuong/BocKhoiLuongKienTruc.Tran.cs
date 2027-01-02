using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.DuToan.MoHinh.BocKhoiLuong
{
    /// <summary>Trần (m² lòng phòng) và đèn (bộ), đếm đúng từng phòng, khu sản xuất, buồng thang trên mặt bằng trần, đèn.</summary>
    public sealed partial class BocKhoiLuongKienTruc
    {
        private static string MoTaTran(LoaiTran l) => l switch
        {
            LoaiTran.ThachCaoTha => "Làm trần thạch cao khung xương nổi, tấm thả 600x600",
            LoaiTran.ThachCaoChim => "Làm trần thạch cao phẳng khung xương chìm",
            LoaiTran.Panel => "Làm trần panel cách nhiệt",
            LoaiTran.ChongAmTha => "Làm trần chống ẩm khung xương nổi, tấm thả 600x600",
            _ => "Làm trần chống ẩm phẳng khung xương chìm",
        };

        private void TranDen()
        {
            foreach (var g in Kt.Tran.GroupBy(t => t.Loai).OrderBy(g => g.Key))
                foreach (var t in g.OrderBy(t => t.Tang))
                    _b.Them(HangMucKt.Tran, MoTaTran(g.Key), "m2", $"{t.Phong.Ten} tầng {t.Tang}: {So.M(t.X1 - t.X0)} × {So.M(t.Y1 - t.Y0)}", t.DienTich, "tran");
            foreach (var g in Kt.CacDen().GroupBy(d => d.Mau.Ma).OrderBy(g => g.Key.Length).ThenBy(g => g.Key))
            {
                var d = g.First().Mau;
                foreach (var t in g.GroupBy(x => (x.Tang, x.Cho)).OrderBy(x => x.Key.Tang))
                    _b.Them(HangMucKt.Den, $"Cung cấp, lắp đặt {char.ToLowerInvariant(d.Ten[0])}{d.Ten.Substring(1)}", "bộ", $"{t.Key.Cho} tầng {t.Key.Tang}: {t.Count()}", t.Count(), "den");
            }
        }
    }
}
