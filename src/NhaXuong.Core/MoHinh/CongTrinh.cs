using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Gốc của mô hình công trình trung tâm. Mọi đầu ra (bản vẽ, tính toán, ETABS, Revit, khối lượng) sinh từ đây.</summary>
    public sealed class CongTrinh
    {
        /// <summary>Phiên bản schema của tệp JSON, dạng "chính.phụ".</summary>
        public string SchemaVersion { get; set; } = PhienBanSchema.HienTai;
        public ThongTinCongTrinh ThongTin { get; set; } = new();
        public KhoiNha KhoiNha { get; set; } = new();
        public List<CauTruc> CauTruc { get; set; } = new();
        public KhoiVanPhong? KhoiVanPhong { get; set; }
        /// <summary>Cấu kiện chi tiết. Mốc 1 chỉ khai báo lớp dữ liệu, chưa dùng.</summary>
        public CauKien CauKien { get; set; } = new();
        /// <summary>Kiến trúc: tường bao, vách ngăn, cửa, nền và ngoài nhà (schema 1.1). Bỏ trống thì tự bố trí theo cấu hình.</summary>
        public KienTruc? KienTruc { get; set; }
        /// <summary>Kết cấu: địa chất, loại móng, liên kết chân cột, tiết diện sơ bộ người dùng nhập (schema 1.4). Bỏ trống thì theo cấu hình.</summary>
        public KetCauKhaiBao? KetCau { get; set; }
        /// <summary>Thông số rà soát an toàn cháy / thoát nạn (mốc 12, tuỳ chọn). Bỏ trống thì theo cấu hình ra_soat_tieu_chuan.json.</summary>
        public RaSoatKhaiBao? RaSoat { get; set; }
    }

    public static class PhienBanSchema
    {
        public const string HienTai = "1.6";
        public static readonly string[] HoTro = { "1.0", "1.1", "1.2", "1.3", "1.4", "1.5", "1.6" };
    }

    public sealed class ThongTinCongTrinh
    {
        public string Ten { get; set; } = "";
        public string HangMuc { get; set; } = "NHÀ XƯỞNG";
        public string ChuDauTu { get; set; } = "";
        public DiaDiem DiaDiem { get; set; } = new();
        /// <summary>Cốt nền hoàn thiện so với cốt chuẩn ±0.000, đơn vị mm.</summary>
        public double CotNen { get; set; }
        /// <summary>Ký hiệu hồ sơ dùng trong khung tên, ví dụ "NX01".</summary>
        public string MaHoSo { get; set; } = "";
        /// <summary>Giai đoạn thiết kế ghi trên bìa và khung tên, ví dụ "THIẾT KẾ CƠ SỞ". Bỏ trống thì lấy cấu hình hồ sơ.</summary>
        public string GiaiDoan { get; set; } = "";
        /// <summary>Người ký trong khung tên (chủ nhiệm, chủ trì, thiết kế, vẽ, kiểm tra). Ô nào bỏ trống thì lấy chuẩn trình bày của công ty.</summary>
        public NguoiKyHoSo? NguoiKy { get; set; }
    }

    public sealed class NguoiKyHoSo
    {
        public string ChuNhiem { get; set; } = "";
        public string ChuTri { get; set; } = "";
        public string ThietKe { get; set; } = "";
        public string Ve { get; set; } = "";
        public string KiemTra { get; set; } = "";
    }

    public sealed class DiaDiem
    {
        public string Ten { get; set; } = "";
        /// <summary>Vùng áp lực gió theo TCVN 2737, ví dụ "II-B".</summary>
        public string VungGio { get; set; } = "II-B";
        public DangDiaHinh DangDiaHinh { get; set; } = DangDiaHinh.B;
    }

    public enum DangDiaHinh { A, B, C }
}
