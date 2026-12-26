using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Loại trần treo. Loại chống ẩm dùng cho khu vệ sinh, chỗ ẩm.</summary>
    public enum LoaiTran
    {
        Khong,
        /// <summary>Thạch cao thả 600 × 600, khung xương nổi.</summary>
        ThachCaoTha,
        /// <summary>Thạch cao khung xương chìm, mặt phẳng liền, sơn bả.</summary>
        ThachCaoChim,
        /// <summary>Trần panel tôn hai mặt, tấm dài gác theo phương ngắn của phòng.</summary>
        Panel,
        /// <summary>Tấm thả 600 × 600 chống ẩm.</summary>
        ChongAmTha,
        /// <summary>Thạch cao chống ẩm khung xương chìm.</summary>
        ChongAmChim,
    }

    /// <summary>Công việc ở khu sản xuất, để tra độ rọi tiêu chuẩn.</summary>
    public enum CongViecXuong
    {
        /// <summary>Không bố trí đèn khu sản xuất.</summary>
        Khong,
        Kho,
        LapRapTho,
        LapRapTrungBinh,
        LapRapNho,
        LapRapChinhXac,
    }

    /// <summary>Trần và đèn của các phòng có tên (văn phòng, sảnh, hành lang, vệ sinh); đèn khu sản xuất và buồng thang. Khu sản xuất không làm trần.</summary>
    public sealed class TranKhaiBao
    {
        /// <summary>Loại trần chung. Không trần: cả phòng vệ sinh cũng không làm, trừ phòng ghi riêng ở <see cref="Phong"/>.</summary>
        public LoaiTran Loai { get; set; } = LoaiTran.Khong;
        /// <summary>Loại trần phòng vệ sinh, khi có trần chung.</summary>
        public LoaiTran Wc { get; set; } = LoaiTran.ChongAmTha;
        /// <summary>Cao trần tính từ mặt sàn hoàn thiện, mm. Trống: phần mềm tự chọn theo chỗ dưới dầm và đỉnh cửa.</summary>
        public double? Cao { get; set; }
        public double? CaoWc { get; set; }
        /// <summary>Tự bố trí đèn theo độ rọi tiêu chuẩn của từng phòng.</summary>
        public bool BoTriDen { get; set; } = true;
        /// <summary>Công việc ở khu sản xuất: chọn thì treo đèn nhà xưởng theo độ rọi của công việc đó.</summary>
        public CongViecXuong Xuong { get; set; } = CongViecXuong.Khong;
        /// <summary>Độ rọi khu sản xuất, lux. Trống: theo công việc đã chọn.</summary>
        public double? DoRoiXuong { get; set; }
        /// <summary>Bố trí đèn ở chiếu nghỉ, chiếu tới các buồng thang bộ.</summary>
        public bool DenThang { get; set; }
        /// <summary>Phòng chọn khác loại chung.</summary>
        public List<TranPhongKhaiBao> Phong { get; set; } = new();
    }

    /// <summary>Trần, độ rọi riêng của một phòng; ô trống thì theo phần chung.</summary>
    public sealed class TranPhongKhaiBao
    {
        /// <summary>Tên phòng như trên mặt bằng, không phân biệt hoa thường.</summary>
        public string Ten { get; set; } = "";
        /// <summary>Tầng; trống = mọi tầng có phòng tên này.</summary>
        public int? Tang { get; set; }
        public LoaiTran? Loai { get; set; }
        public double? Cao { get; set; }
        /// <summary>Độ rọi yêu cầu, lux. Trống: theo tiêu chuẩn.</summary>
        public double? DoRoi { get; set; }
    }
}
