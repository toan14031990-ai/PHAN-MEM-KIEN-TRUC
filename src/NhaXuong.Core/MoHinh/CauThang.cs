namespace NhaXuong.Core.MoHinh
{
    /// <summary>Dạng cầu thang. ThepDocDung: thang thép một vế dốc đứng (45°–65°) lên sàn thao tác, mái.</summary>
    public enum LoaiCauThang { MotVe, HaiVe, BaVeChuU, Xoan, ThepDocDung }

    /// <summary>Vật liệu: BTCT (bản thang), thép bản (hai limông + bậc thép tấm), thép xương cá (một dầm giữa + công-xôn đỡ bậc).</summary>
    public enum VatLieuCauThang { Btct, ThepBan, ThepXuongCa }

    /// <summary>Hướng đi lên của vế đầu tiên trên mặt bằng.</summary>
    public enum HuongThang { XDuong, XAm, YDuong, YAm }

    /// <summary>Phía quay của vế sau so với hướng đi lên của vế đầu (nhìn theo hướng đi lên).</summary>
    public enum ChieuQuayThang { Trai, Phai }

    /// <summary>Kiểu lan can: thanh đứng (văn phòng, khe hở giữa hai thanh) hoặc thanh ngang (trong xưởng: trụ, tay vịn D50 và các thanh D16 song song dốc thang).</summary>
    public enum KieuLanCan { ThanhDung, ThanhNgang }

    /// <summary>Một cầu thang (schema 1.3). Ô bỏ trống lấy theo cấu hình <c>cauThang</c> trong kien_truc.json.
    /// Cầu thang khối văn phòng đặt trong ô thang (<see cref="TrongOThangVanPhong"/>); thang khác đặt theo <see cref="Goc"/> + <see cref="Huong"/>.</summary>
    public sealed class CauThangKhaiBao
    {
        /// <summary>Mã thang (T1, T2…). Bỏ trống thì tự đánh số.</summary>
        public string? Ma { get; set; }
        public LoaiCauThang Loai { get; set; } = LoaiCauThang.HaiVe;
        public VatLieuCauThang VatLieu { get; set; } = VatLieuCauThang.Btct;
        /// <summary>Mô tả công năng, vd "Thang lên sàn thao tác".</summary>
        public string? MoTa { get; set; }

        /// <summary>Đặt trong ô thang của khối văn phòng (đi từ tầng <see cref="TuTang"/> đến <see cref="DenTang"/>).</summary>
        public bool TrongOThangVanPhong { get; set; }
        public int? TuTang { get; set; }
        public int? DenTang { get; set; }
        /// <summary>Ô thang văn phòng số mấy (1, 2) khi văn phòng có hai ô thang. Bỏ trống: ô thang 1.</summary>
        public int? SoOThang { get; set; }

        /// <summary>Thang ngoài văn phòng: góc chân thang (mép ngoài vế đầu, tại bậc đầu tiên), mm, gốc giao 1-A.</summary>
        public ToaDoKhaiBao? Goc { get; set; }
        public HuongThang Huong { get; set; } = HuongThang.XDuong;
        public ChieuQuayThang Quay { get; set; } = ChieuQuayThang.Trai;
        /// <summary>Cao độ chân và đỉnh thang (mặt sàn đến), mm. Thang văn phòng lấy theo cao độ tầng.</summary>
        public double? CaoDoChan { get; set; }
        public double? CaoDoDinh { get; set; }

        /// <summary>Bề rộng một vế (thông thuỷ giữa mép limông / tường và mép giếng), mm.</summary>
        public double? RongVe { get; set; }
        /// <summary>Số bậc (số cổ bậc) cho cả chiều cao. Bỏ trống để tự tính.</summary>
        public int? SoBac { get; set; }
        public double? ChieuCaoBac { get; set; }
        public double? RongMatBac { get; set; }
        /// <summary>Khe giếng thang giữa hai vế, mm.</summary>
        public double? GiengThang { get; set; }
        public ChieuNghiKhaiBao? ChieuNghi { get; set; }
        /// <summary>Sàn đến (chiếu tới) ở đầu trên thang ngoài văn phòng: chiều sâu, mm.</summary>
        public double? SauChieuToi { get; set; }
        public LanCanKhaiBao? LanCan { get; set; }

        /// <summary>Thang xoắn: bán kính ngoài và bán kính cột giữa, mm; tổng góc quay (độ) bỏ trống để tự tính.</summary>
        public double? BanKinhNgoai { get; set; }
        public double? BanKinhTrong { get; set; }

        /// <summary>Kết cấu: chiều dày bản thang BTCT, tiết diện dầm chiếu nghỉ, limông (cốn thang). Bỏ trống thì lấy sơ bộ theo cấu hình
        /// (mốc 8 thay bằng tiết diện tính).</summary>
        public double? DayBanThang { get; set; }
        public TietDien? DamChieuNghi { get; set; }
        public TietDien? Limong { get; set; }
    }

    public sealed class ChieuNghiKhaiBao
    {
        /// <summary>Chiều sâu chiếu nghỉ theo hướng đi, mm.</summary>
        public double? Sau { get; set; }
        /// <summary>Cao độ chiếu nghỉ, mm (bỏ trống: chia đều số bậc giữa các vế).</summary>
        public double? CaoDo { get; set; }
    }

    public sealed class LanCanKhaiBao
    {
        public KieuLanCan? Kieu { get; set; }
        /// <summary>Chiều cao lan can tính từ mũi bậc theo phương đứng, mm.</summary>
        public double? Cao { get; set; }
        /// <summary>Khoảng cách tim hai thanh đứng (kiểu thanh đứng) hoặc tim hai thanh ngang (kiểu thanh ngang), mm.</summary>
        public double? KhoangCach { get; set; }
        /// <summary>Cạnh/đường kính thanh, mm (để tính khe hở thông thuỷ).</summary>
        public double? CoThanh { get; set; }
        public string? VatLieu { get; set; }
        public string? TayVin { get; set; }
    }
}
