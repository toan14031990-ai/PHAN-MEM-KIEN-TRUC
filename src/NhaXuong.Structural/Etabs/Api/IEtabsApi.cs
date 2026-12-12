using System;
using System.Collections.Generic;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>LỚP GIAO TIẾP ETABS trung lập (mốc 11). Phần mềm chỉ nói chuyện với ETABS qua giao diện này;
    /// mọi chi tiết của CSI OAPI (tên hàm, thứ tự tham số, kiểu enum, khác biệt giữa các phiên bản ETABS) nằm trong bộ điều khiển
    /// cài đặt nó – hiện có <see cref="OApiPhanChieu"/> (nạp ETABSv1.dll của bản ETABS đã cài bằng phản chiếu, gọi theo TÊN tham số).
    /// Đổi phiên bản ETABS = đổi đường dẫn trong etabs.json; ETABS đổi tên hàm thì thêm tên thay thế trong bảng của bộ điều khiển,
    /// không phải sửa phần dựng mô hình, đọc kết quả hay đồng bộ.
    /// Đơn vị luôn là kN, m, °C (bộ điều khiển đặt đơn vị ETABS = kN_m_C trước mọi lệnh).</summary>
    public interface IEtabsApi : IDisposable
    {
        /// <summary>Mô tả phiên bản (ví dụ "ETABS 22.1.0, API 1.0").</summary>
        string PhienBan { get; }
        /// <summary>Cảnh báo không chặn (hàm tuỳ chọn không có ở phiên bản này, giá trị trả về khác 0…).</summary>
        List<string> CanhBao { get; }

        void MoHinhMoi();
        /// <summary>Khai báo tầng: cao độ chân và danh sách (tên, chiều cao) từ dưới lên.</summary>
        void DatTang(double caoDoChan, IReadOnlyList<(string Ten, double Cao)> tang);
        void ThemVatLieu(VatLieuE v);
        /// <summary>Vật liệu cốt thép cho tiết diện BTCT (fy, fu kN/m²).</summary>
        void ThemVatLieuCotThep(string ten, double fy, double fu);
        void ThemTietDien(TietDienE t);
        /// <summary>Khai báo thép dọc + đai của tiết diện BTCT để ETABS thiết kế (cột: ToBeDesigned; dầm: lớp bảo vệ).</summary>
        void KhaiBaoCotThep(string tietDien, bool laCot, string vatLieuThep, double lopBaoVe, string coThanhDoc, string coThanhDai);
        /// <summary>Danh sách tự chọn tiết diện thép (Auto Select): ETABS dò trong danh sách khi thiết kế.</summary>
        void ThemDanhSachTuChon(string ten, IReadOnlyList<string> tietDien, string tietDienBatDau);

        /// <summary>Thêm nút, trả tên ETABS thực tế.</summary>
        string ThemNut(double x, double y, double z, string tenMuon);
        /// <summary>Thêm thanh nối hai nút, trả tên ETABS thực tế.</summary>
        string ThemThanh(string nutI, string nutJ, string tietDien, string tenMuon);
        /// <summary>Hai nút đầu của thanh theo ETABS (để biết ETABS có đảo chiều I–J không).</summary>
        (string I, string J) NutCuaThanh(string thanh);
        void GanTietDien(string thanh, string tietDien);
        /// <summary>Gối: [UX, UY, UZ, RX, RY, RZ].</summary>
        void GanGoi(string nut, bool[] giu);
        /// <summary>Giải phóng liên kết đầu I, J theo [P, V2, V3, T, M2, M3].</summary>
        void GanKhop(string thanh, bool[] dauI, bool[] dauJ);
        void GanGocXoay(string thanh, double gocDo);

        /// <summary>Load pattern + load case tĩnh tuyến tính cùng tên. loai: Dead, Live, Roof Live, Wind, Other.</summary>
        void ThemTruongHop(string ten, string loai);
        /// <summary>Tải phân bố hình thang toàn thanh theo phương tổng thể ('X', 'Y', 'Z' – Z dương hướng lên), q1 tại đầu I, kN/m.</summary>
        void GanTaiPhanBo(string thanh, string truongHop, char huong, double q1, double q2);
        /// <summary>Lực nút theo trục tổng thể [FX, FY, FZ, MX, MY, MZ].</summary>
        void GanTaiNut(string nut, string truongHop, double[] luc);
        /// <summary>Tổ hợp: cộng tuyến tính hoặc bao; thành phần (tên, là tổ hợp?, hệ số).</summary>
        void ThemToHop(string ten, bool bao, IReadOnlyList<(string Ten, bool LaToHop, double HeSo)> thanhPhan);

        void Luu(string duongDan);
        void ChayPhanTich();

        IReadOnlyList<NoiLucE> LayNoiLuc(IReadOnlyList<string> truongHop);
        IReadOnlyList<ChuyenViE> LayChuyenVi(IReadOnlyList<string> truongHop);
        IReadOnlyList<ChuyenViE> LayPhanLuc(IReadOnlyList<string> truongHop);

        /// <summary>Đặt tiêu chuẩn thiết kế; thử lần lượt danh sách, trả tên đã nhận (null nếu không nhận tên nào).</summary>
        string? DatTieuChuanThep(IReadOnlyList<string> ten);
        string? DatTieuChuanBtct(IReadOnlyList<string> ten);
        void ChonToHopThietKe(bool thep, IReadOnlyList<string> toHop);
        /// <summary>Chạy thiết kế thép, trả kết quả từng thanh (tỉ số, tổ hợp quyết định, tiết diện thiết kế).</summary>
        IReadOnlyList<KetQuaThepE> ThietKeThep();
        /// <summary>Các thanh có tiết diện phân tích khác tiết diện thiết kế (sau tự chọn) – cần phân tích lại.</summary>
        IReadOnlyList<string> ThanhKhacTietDien();
        IReadOnlyList<KetQuaBtctE> ThietKeBtct();

        /// <summary>Đóng ETABS (khi phần mềm đã tự mở) hoặc chỉ nhả kết nối (khi gắn vào phiên đang mở).</summary>
        void Dong(bool luu);
    }

    /// <summary>Nội lực tại một trạm của thanh (hệ địa phương ETABS: P kéo dương, V2, V3, T, M2, M3).</summary>
    public sealed record NoiLucE(string Thanh, double Tram, string TruongHop, double P, double V2, double V3, double T, double M2, double M3);

    /// <summary>Chuyển vị (U1..R3, m, rad) hoặc phản lực (F1..M3, kN, kNm) nút theo trục tổng thể.</summary>
    public sealed record ChuyenViE(string Nut, string TruongHop, double U1, double U2, double U3, double R1, double R2, double R3);

    /// <summary>Kết quả thiết kế thép một thanh.</summary>
    public sealed record KetQuaThepE(string Thanh, double TiSo, string ToHop, double ViTri, string TietDienThietKe, string Loi, string CanhBao);

    /// <summary>Kết quả thiết kế BTCT một thanh: cột – diện tích thép dọc yêu cầu (m²) và tỉ số PMM; dầm – thép trên, dưới (m²); cốt đai (m²/m).</summary>
    public sealed record KetQuaBtctE(string Thanh, bool LaCot, double ViTri, double AsDoc, double TiSo, double AsTren, double AsDuoi, double AsDai, string ToHop, string Loi, string CanhBao);

    /// <summary>Lỗi khi gọi ETABS (không kết nối được, hàm bắt buộc trả mã khác 0, thiếu hàm…).</summary>
    public sealed class EtabsException : Exception
    {
        public EtabsException(string m, Exception? inner = null) : base(m, inner) { }
    }
}
