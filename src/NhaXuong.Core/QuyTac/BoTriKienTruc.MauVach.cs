using System.Linq;
using NhaXuong.Core.GiaoDien;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        /// <summary>
        /// Màu vách chung của nhà (kienTruc.mauTuongSang) ghi vào mọi tấm tường bao chưa có màu riêng. Khi phối hai màu xen kẽ thì để trống các mặt dọc
        /// (màu của từng mảng lấy lúc vẽ), chỉ đầu hồi và mặt tiền mang màu mảng sáng.
        /// </summary>
        private void ToMauVach()
        {
            string? mau = _kt.MauTuongSang?.Trim();
            if (string.IsNullOrEmpty(mau) || _ct.LaNhaVanPhong) return;
            bool xenKe = KichThuocCoBan.CoXenKe(_ct);
            var ra = HuongMatTien.Ra(_kq, _kq.Nen.XMin, _kq.Nen.YMin, _kq.Nen.XMax, _kq.Nen.YMax);
            foreach (var w in _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.LoaiTam != MoHinh.LoaiTamBaoChe.Khong && string.IsNullOrWhiteSpace(w.MaMauTren)))
                if (!xenKe || !w.Ngang || w.PhapTuyenTrong.Nhan(ra) < -0.9) w.MaMauTren = mau;
        }
    }
}
