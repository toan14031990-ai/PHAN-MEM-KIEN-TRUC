using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tấm tường dọc nhà phối hai màu xen kẽ, mỗi bước cột một mảng; dùng chung cho mặt đứng CAD và SketchUp.</summary>
    public static class TuongXenKe
    {
        /// <summary>Các mảng của một mặt dọc nhà (toạ độ X, mảng đậm hay sáng). Rỗng khi tắt, tường không có tấm, là mặt tiền, hoặc người dùng đã chọn màu riêng cho tường.</summary>
        public static List<(double X0, double X1, bool Dam)> Mang(MoHinhDaDung m, string truc)
        {
            var kq = new List<(double, double, bool)>();
            if (!KichThuocCoBan.CoXenKe(m.CongTrinh)) return kq;
            var w = m.KienTruc.Tuong.Where(t => t.Loai == LoaiTuong.BaoChe && t.Truc == truc && t.Ngang).ToList();
            if (w.Count == 0 || w.Any(t => !string.IsNullOrWhiteSpace(t.MaMauTren) || t.PhapTuyenTrong.Nhan(MatTien.HuongRa(m)) < -0.9)) return kq;
            double a = w.Min(t => Math.Min(t.Dau.X, t.Cuoi.X)), b = w.Max(t => Math.Max(t.Dau.X, t.Cuoi.X));
            var moc = m.LuoiTruc.TrucNgangChinh.Select(t => t.ToaDo).Where(x => x > a + 1500 && x < b - 1500).OrderBy(x => x).ToList();
            moc.Insert(0, a); moc.Add(b);
            for (int i = 0; i + 1 < moc.Count; i++) kq.Add((moc[i], moc[i + 1], i % 2 == 0));
            return kq;
        }
    }
}
