using System;
using System.Collections.Generic;
using System.IO;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>Cấu hình bộ hồ sơ (ho_so.json nhúng sẵn, có thể thay bằng tệp công ty).</summary>
    public sealed class CauHinhHoSo
    {
        public string GhiChu { get; set; } = "";
        public string KhoGiay { get; set; } = "A1";
        /// <summary>Tiền tố số tờ, ví dụ "KT" → KT-01. Mã hồ sơ trong mô hình (nếu có) đứng trước: NX01-KT-01.</summary>
        public string TienToSoTo { get; set; } = "KT";
        public int SoBatDau { get; set; } = 1;
        public int SoChuSo { get; set; } = 2;
        public string Phan { get; set; } = "KIẾN TRÚC";
        public string GiaiDoan { get; set; } = "THIẾT KẾ CƠ SỞ";
        /// <summary>Cho phép xếp nhiều hình cùng nhóm lên một tờ khi còn chỗ.</summary>
        public bool XepNhieuHinhMotTo { get; set; } = true;
        /// <summary>Khoảng hở giữa các hình trên tờ (mm giấy).</summary>
        public double KhoangCachHinh { get; set; } = 12;
        /// <summary>Khoảng hở từ khung trong đến hình (mm giấy).</summary>
        public double LeTrongKhung { get; set; } = 6;
        /// <summary>Các nhóm hình được xếp chung tờ (mỗi dòng một nhóm): MatBang, DinhVi, Mai, MatDung, MatCat, Thang, Cua.
        /// Hình thuộc nhóm không có trong danh sách thì mỗi hình một tờ.</summary>
        public List<List<string>> NhomXepChung { get; set; } = new();
        public CauHinhDxf Dxf { get; set; } = new();
        public CauHinhBia Bia { get; set; } = new();
        public CauHinhDanhMuc DanhMuc { get; set; } = new();
        public CauHinhGhiChuChung GhiChuChung { get; set; } = new();
        /// <summary>Cảnh báo in nổi bật trên mọi tờ (dải khung đỏ ngay trên khung tên) và trên bìa; rỗng = không in.</summary>
        public string CanhBao { get; set; } = "";
        /// <summary>Chiều cao dải cảnh báo trên khung tên, mm.</summary>
        public double CaoCanhBao { get; set; } = 14;

        /// <summary>Cấu hình mặc định bộ hồ sơ KẾT CẤU (ho_so_ket_cau.json): đánh số KC-…, bìa, ghi chú chung kết cấu, cảnh báo thiết kế sơ bộ.</summary>
        public static CauHinhHoSo MacDinhKetCau()
        {
            var asm = typeof(CauHinhHoSo).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Drawing.CauHinh.ho_so_ket_cau.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên ho_so_ket_cau.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhHoSo>(r.ReadToEnd());
        }

        public static CauHinhHoSo MacDinh()
        {
            var asm = typeof(CauHinhHoSo).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Drawing.CauHinh.ho_so.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên ho_so.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhHoSo>(r.ReadToEnd());
        }

        public static CauHinhHoSo DocTep(string duongDan) => JsonTuyChon.Doc<CauHinhHoSo>(File.ReadAllText(duongDan));
    }

    public sealed class CauHinhDxf
    {
        /// <summary>true: một tệp DXF nhiều layout; false: mỗi tờ một tệp.</summary>
        public bool Gop { get; set; }
        public string GhiChu { get; set; } = "";
    }

    public sealed class CauHinhBia
    {
        public string TieuDe { get; set; } = "HỒ SƠ THIẾT KẾ";
        public string DongPhu { get; set; } = "BỘ BẢN VẼ KIẾN TRÚC";
        /// <summary>Đơn vị tư vấn ghi trên bìa; bỏ trống thì lấy tên công ty trong chuẩn trình bày.</summary>
        public string DonViTuVan { get; set; } = "";
        /// <summary>Thời gian ghi cuối bìa, ví dụ "THÁNG 12/2026"; bỏ trống thì lấy tháng/năm của ngày xuất.</summary>
        public string ThoiGian { get; set; } = "";
        /// <summary>Có vẽ khung tên trên bìa hay không (mặc định không, bìa không đánh số).</summary>
        public bool CoKhungTen { get; set; }
    }

    public sealed class CauHinhDanhMuc
    {
        public string TieuDe { get; set; } = "DANH MỤC BẢN VẼ";
    }

    public sealed class CauHinhGhiChuChung
    {
        public string TieuDe { get; set; } = "GHI CHÚ CHUNG – KÝ HIỆU – QUY CÁCH VẬT LIỆU";
        public List<string> NoiDung { get; set; } = new();
        /// <summary>Dòng quy cách vật liệu thêm vào sau phần lấy từ mô hình: [tên, quy cách].</summary>
        public List<string[]> VatLieuThem { get; set; } = new();
    }
}
