using System.Collections.Generic;

namespace CapPhep.Core.MoHinh
{
    /// <summary>Hình thức đầu tư theo Luật Xây dựng 2025 Điều 17 khoản 1.</summary>
    public enum HinhThucDauTu { DauTuKinhDoanh, DauTuCong, PPP, VonNhaNuocKhac }

    /// <summary>Vị trí dự án, dùng để xác định cơ quan thẩm định, cấp phép (NĐ 217 Điều 32, 53) và miễn phép (Luật XD Điều 43 khoản 2 điểm g).</summary>
    public enum KhuVuc { KhuCongNghiep, KhuCheXuat, KhuCongNgheCao, KhuKinhTe, CumCongNghiep, DoThi, NongThonCoQuyHoach, NgoaiKhuVucQuyHoach }

    /// <summary>Loại công việc xây dựng.</summary>
    public enum LoaiCongViec { XayMoi, SuaChuaCaiTao, SuaChuaBenTrong, DiDoi, CoThoiHan }

    /// <summary>Cấp công trình theo TT 34/2026/TT-BXD; số càng nhỏ càng cao.</summary>
    public enum CapCongTrinh { DacBiet = 0, I = 1, II = 2, III = 3, IV = 4 }

    /// <summary>Một dòng mục tiêu trong Giấy chứng nhận đăng ký đầu tư.</summary>
    public sealed class MucTieu
    {
        public string NoiDung { get; set; } = "";
        public string MaVSIC { get; set; } = "";
    }

    /// <summary>Gian phòng dùng để xếp hạng nguy hiểm cháy nổ (QCVN 06 Phụ lục C).</summary>
    public sealed class GianPhong
    {
        public string Ten { get; set; } = "";
        public double DienTich { get; set; }
        /// <summary>A, B, C, C1…C4, D, E hoặc "KPH" (không phân hạng, ví dụ văn phòng). Bỏ trống = tính từ tải trọng cháy hoặc gợi ý theo ngành.</summary>
        public string? Hang { get; set; }
        /// <summary>Tải trọng cháy riêng (MJ/m²), dùng để chia C1…C4.</summary>
        public double? TaiTrongChay { get; set; }
        public bool CoChuaChayTuDong { get; set; }
        /// <summary>Vật liệu cháy đã kê để tính tải trọng cháy (lưu lại để sửa).</summary>
        public List<VatLieuGianPhong>? VatLieu { get; set; }
    }

    /// <summary>Một dòng vật liệu cháy trong gian phòng: khối lượng × nhiệt trị thấp.</summary>
    public sealed class VatLieuGianPhong
    {
        public string Ten { get; set; } = "";
        public double KhoiLuong { get; set; }
        public double NhietTri { get; set; }
    }

    /// <summary>Một công trình (nhà, hạng mục) trong dự án.</summary>
    public sealed class CongTrinh
    {
        public string Ten { get; set; } = "";
        /// <summary>Mã loại trong CauHinh/loai_cong_trinh.json (NhaSanXuat, NhaKho, VanPhong…).</summary>
        public string Loai { get; set; } = "NhaSanXuat";
        /// <summary>Công trình chính: quyết định mục tiêu, quy mô dự án (NĐ 217 Điều 3 khoản 1). Dùng cho thẩm quyền thẩm định (TT 34 Điều 3 khoản 2).</summary>
        public bool LaCongTrinhChinh { get; set; }
        public int SoTang { get; set; } = 1;
        public double ChieuCao { get; set; }
        public double TongDienTichSan { get; set; }
        public double DienTichXayDung { get; set; }
        public double NhipLonNhat { get; set; }
        /// <summary>Kích thước mặt bằng (m), để tự tính diện tích xây dựng = rộng × dài (không bắt buộc).</summary>
        public double ChieuRong { get; set; }
        public double ChieuDai { get; set; }
        public int SoTangHam { get; set; }
        public double DoSauNgam { get; set; }
        /// <summary>Khối tích (m³). Bỏ trống thì ước tính = diện tích xây dựng × chiều cao.</summary>
        public double? KhoiTich { get; set; }
        /// <summary>Hạng nguy hiểm cháy nổ của nhà nếu đã biết (A…E). Bỏ trống thì tính từ gian phòng hoặc gợi ý theo ngành.</summary>
        public string? HangChayNo { get; set; }
        public List<GianPhong> GianPhong { get; set; } = new List<GianPhong>();
        /// <summary>Mã mục Phụ lục I TT 34 (ví dụ 1.2.7.2e) khi công trình có quy mô công suất.</summary>
        public string? MaPhuLucI { get; set; }
        public double? CongSuat { get; set; }
        /// <summary>Nhà thuộc nhóm F1.2, F1.3, F4.2, F4.3 hoặc nhà hỗn hợp: H* = 150 m (TT 34 Phụ lục II mục 2.1 ghi chú 1).</summary>
        public bool? ChieuCaoPCCC150 { get; set; }
        public double? DienApKV { get; set; }
        public bool CoChuaChayTuDong { get; set; }
    }

    /// <summary>Hồ sơ đầu vào: thông tin từ Giấy chứng nhận đăng ký đầu tư + số liệu công trình.</summary>
    public sealed class HoSoDuAn
    {
        public string MaSoDuAn { get; set; } = "";
        public string TenDuAn { get; set; } = "";
        public string NhaDauTu { get; set; } = "";
        /// <summary>Mã số doanh nghiệp (số Giấy chứng nhận đăng ký doanh nghiệp) của nhà đầu tư – dùng cho đơn, tờ trình.</summary>
        public string MaSoDoanhNghiep { get; set; } = "";
        /// <summary>Địa chỉ trụ sở nhà đầu tư.</summary>
        public string DiaChiTruSo { get; set; } = "";
        public string NguoiDaiDien { get; set; } = "";
        public string ChucVuNguoiDaiDien { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        /// <summary>Cơ quan cấp Giấy chứng nhận đăng ký đầu tư (ví dụ Ban Quản lý các KCN tỉnh …).</summary>
        public string CoQuanCapGcn { get; set; } = "";
        /// <summary>Ngày cấp GCN: "lần đầu ngày …; thay đổi lần thứ … ngày …".</summary>
        public string NgayCapGcn { get; set; } = "";
        /// <summary>Tiến độ thực hiện dự án ghi trong Giấy chứng nhận.</summary>
        public string TienDoThucHien { get; set; } = "";
        /// <summary>Thời hạn hoạt động của dự án ghi trong Giấy chứng nhận.</summary>
        public string ThoiHanHoatDong { get; set; } = "";
        /// <summary>Đơn vị tư vấn lập dự án / thiết kế (nếu đã chọn).</summary>
        public string DonViTuVan { get; set; } = "";
        public string DiaDiem { get; set; } = "";
        public KhuVuc KhuVuc { get; set; } = KhuVuc.KhuCongNghiep;
        public string TenKhu { get; set; } = "";
        public List<MucTieu> MucTieu { get; set; } = new List<MucTieu>();
        public string QuyMo { get; set; } = "";
        /// <summary>Diện tích đất (m²).</summary>
        public double DienTichDat { get; set; }
        /// <summary>Tổng vốn đầu tư ghi trong Giấy chứng nhận (đồng).</summary>
        public double TongVonDauTu { get; set; }
        /// <summary>Chi phí bồi thường, hỗ trợ, tái định cư, GPMB và tiền sử dụng đất (đồng) – trừ khi xét ngưỡng 40 tỷ.</summary>
        public double ChiPhiBoiThuongVaTienDat { get; set; }
        /// <summary>Tổng mức đầu tư xây dựng nếu đã có (đồng). Bỏ trống thì lấy tổng vốn đầu tư.</summary>
        public double? TongMucDauTuXayDung { get; set; }
        public HinhThucDauTu HinhThucDauTu { get; set; } = HinhThucDauTu.DauTuKinhDoanh;
        /// <summary>Dự án do Quốc hội, Thủ tướng chấp thuận chủ trương đầu tư (NĐ 217 Điều 32 khoản 1 điểm c).</summary>
        public bool QuocHoiThuTuongChapThuan { get; set; }
        /// <summary>Dự án hạ tầng KCN/KCX/KCNC hoặc sản xuất chất độc hại, chất nổ (Luật ĐTC Điều 9 khoản 1).</summary>
        public bool LaHaTangKhuCongNghiep { get; set; }
        public bool SanXuatChatDocHaiChatNo { get; set; }
        public LoaiCongViec LoaiCongViec { get; set; } = LoaiCongViec.XayMoi;
        /// <summary>Công trình bí mật nhà nước, khẩn cấp, tạm, đầu tư đặc biệt, đất quốc phòng an ninh (Luật XD Điều 43 khoản 2 điểm a).</summary>
        public bool TruongHopDacBietMienPhep { get; set; }
        public bool ThueNhaXuongCoSan { get; set; }
        /// <summary>Số sàn dùng cho sản xuất (kiểm tra mật độ xây dựng 60 %).</summary>
        public int? SoSanSanXuat { get; set; }
        /// <summary>Mã ngành VSIC chính (bỏ trống = lấy mã sản xuất đầu tiên trong mục tiêu).</summary>
        public string? MaNganhChinh { get; set; }
        public List<CongTrinh> CongTrinh { get; set; } = new List<CongTrinh>();
        /// <summary>Nội dung anh điền cho các ô vàng của bộ hồ sơ (gợi ý → giá trị); khi lập lại văn bản ô đó thành chữ đỏ.</summary>
        public Dictionary<string, string> DienThem { get; set; } = new Dictionary<string, string>();
        /// <summary>Mã các mục trong danh mục hồ sơ anh đã đánh dấu là đã có (bộ|nguồn#thứ tự).</summary>
        public List<string> DaCo { get; set; } = new List<string>();
    }
}
