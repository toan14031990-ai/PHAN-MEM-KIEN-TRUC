using System.Collections.Generic;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Trạng thái khớp một dòng giá với danh mục vật tư định mức.</summary>
    public enum TrangThaiKhop
    {
        /// <summary>Khớp chắc chắn (từ điển người dùng hoặc đủ từ khoá bắt buộc, đơn vị quy đổi được).</summary>
        ChacChan,
        /// <summary>Không chắc: có gợi ý nhưng người dùng cần chọn.</summary>
        CanChon,
        /// <summary>Người dùng đã chọn (lệnh <c>gia chon</c>).</summary>
        NguoiDungChon,
        /// <summary>Không thuộc danh mục vật tư định mức (vẫn lưu để tra cứu).</summary>
        KhongKhop,
    }

    /// <summary>Một gợi ý khớp: mã nội bộ, tên chuẩn và điểm 0..1.</summary>
    public sealed class GoiYKhop
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public double Diem { get; set; }
        public override string ToString() => $"{Ma} – {Ten} ({Diem:0.00})";
    }

    /// <summary>Một dòng giá đã chuẩn hoá: một vật liệu, một khu vực, một kỳ công bố của một tỉnh.</summary>
    public sealed class DongGia
    {
        /// <summary>Số thứ tự dòng trong lần nhập (1, 2, 3…), dùng làm khoá khi người dùng chọn mã.</summary>
        public int Id { get; set; }
        public string Tinh { get; set; } = "";
        /// <summary>Kỳ công bố dạng sắp xếp được: "2026-10" (tháng), "2026-Q3" (quý), "2026" (năm).</summary>
        public string Ky { get; set; } = "";
        /// <summary>Mã vật tư nội bộ (danh mục vật tư định mức); trống nếu chưa khớp.</summary>
        public string MaNoiBo { get; set; } = "";
        /// <summary>Tên chuẩn theo danh mục; nếu chưa khớp là tên gốc đã gộp nhóm.</summary>
        public string TenChuan { get; set; } = "";
        /// <summary>Tên đúng như trong tệp công bố (đã ghép tên nhóm khi dòng chỉ ghi quy cách, ví dụ "- D10").</summary>
        public string TenGoc { get; set; } = "";
        public string QuyCach { get; set; } = "";
        /// <summary>Mã hiệu vật tư ghi trong tệp nguồn (nếu có cột mã hiệu), giữ nguyên để đối chiếu với định mức.</summary>
        public string MaHieuNguon { get; set; } = "";
        /// <summary>Nhóm/mục trong tệp công bố, ví dụ "II. THÉP XÂY DỰNG › Thép Hòa Phát".</summary>
        public string Nhom { get; set; } = "";
        /// <summary>Đơn vị tính đã chuẩn hoá theo tệp công bố (m3, kg, tấn, viên…).</summary>
        public string DonVi { get; set; } = "";
        /// <summary>Giá chưa thuế GTGT (đồng / đơn vị).</summary>
        public double? GiaTruocThue { get; set; }
        /// <summary>Giá đã gồm thuế GTGT (đồng / đơn vị).</summary>
        public double? GiaSauThue { get; set; }
        /// <summary>Khu vực áp dụng (cột giá theo huyện/thành phố); trống nếu tệp chỉ có một cột giá.</summary>
        public string KhuVuc { get; set; } = "";
        /// <summary>Nhà sản xuất / nơi cung cấp / ghi chú.</summary>
        public string GhiChu { get; set; } = "";
        public TrangThaiKhop TrangThai { get; set; } = TrangThaiKhop.KhongKhop;
        public double DiemKhop { get; set; }
        public List<GoiYKhop> GoiY { get; set; } = new List<GoiYKhop>();
        /// <summary>Lý do cần chọn / ghi chú quy đổi khi khớp.</summary>
        public string GhiChuKhop { get; set; } = "";
        /// <summary>Đơn vị của vật tư định mức và giá đã quy đổi sang đơn vị đó (ví dụ giá/tấn → giá/kg).</summary>
        public string DonViDinhMuc { get; set; } = "";
        public double? GiaQuyDoi { get; set; }
        /// <summary>Nguồn: tên tệp, trang tính/trang, số dòng.</summary>
        public string Nguon { get; set; } = "";

        /// <summary>Giá dùng để tính: ưu tiên giá trước thuế.</summary>
        public double? Gia => GiaTruocThue ?? GiaSauThue;
    }

    /// <summary>Một dòng trong tệp không nhận là giá, kèm lý do (để báo cáo).</summary>
    public sealed class DongBoQua
    {
        public string Nguon { get; set; } = "";
        public string NoiDung { get; set; } = "";
        public string LyDo { get; set; } = "";
    }
}
