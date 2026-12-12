using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Thông số rà soát an toàn cháy / thoát nạn (mốc 12, mục tuỳ chọn <c>raSoat</c>). Ô bỏ trống lấy theo cấu hình ra_soat_tieu_chuan.json.</summary>
    public sealed class RaSoatKhaiBao
    {
        /// <summary>Hạng nguy hiểm cháy và cháy nổ của gian xưởng: A, B, C1…C4 (hoặc C), D, E.</summary>
        public string? HangNguyHiemChayNo { get; set; }
        /// <summary>Bậc chịu lửa của nhà: I…V.</summary>
        public string? BacChiuLua { get; set; }
        /// <summary>Cấp nguy hiểm cháy kết cấu: S0…S3.</summary>
        public string? CapNguyHiemKetCau { get; set; }
        /// <summary>Số người làm việc trong ca đông nhất ở gian xưởng (không kể văn phòng).</summary>
        public int? SoNguoiXuong { get; set; }
        /// <summary>Số người mỗi tầng khối văn phòng.</summary>
        public int? SoNguoiVanPhongMoiTang { get; set; }
        /// <summary>Nhà có hệ thống chữa cháy tự động sprinkler toàn bộ.</summary>
        public bool? CoSprinkler { get; set; }
        /// <summary>Mã quy tắc bỏ qua cho công trình này (vd "TN-07"), kèm lý do ghi trong báo cáo.</summary>
        public List<BoQuaQuyTac> BoQua { get; set; } = new();
    }

    public sealed class BoQuaQuyTac
    {
        public string Ma { get; set; } = "";
        public string LyDo { get; set; } = "";
    }
}
