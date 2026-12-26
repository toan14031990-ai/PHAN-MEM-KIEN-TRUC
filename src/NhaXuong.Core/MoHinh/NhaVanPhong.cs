using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>
    /// Nhà văn phòng đứng riêng: hành lang chạy dọc nhà ở nhịp hẹp, phòng ở các nhịp hai bên, sảnh giữa mặt tiền (trục dọc đầu),
    /// hai buồng thang ở hai đầu hành lang phía sau, WC nam nữ cạnh thang thứ nhất ở mọi tầng. Ô trống lấy theo <see cref="QuyTac.QuyTacNhaVanPhong"/>.
    /// </summary>
    public sealed class NhaVanPhongKhaiBao
    {
        /// <summary>Danh sách phòng theo tầng (tên, diện tích mong muốn m²), xếp từ mặt tiền bên trái. Tầng nào không có phòng thì dùng danh sách mặc định của tầng đó.
        /// Sảnh, hành lang, thang, WC phần mềm tự đặt, không cần khai.</summary>
        public List<PhongKhaiBao> Phong { get; set; } = new();
        /// <summary>Số gian của sảnh lễ tân tầng 1. Trống: 2 gian, nhà dưới 4 gian thì 1.</summary>
        public int? SoGianSanh { get; set; }
        /// <summary>Bề rộng vế thang, mm.</summary>
        public double? RongVeThang { get; set; }
    }
}
