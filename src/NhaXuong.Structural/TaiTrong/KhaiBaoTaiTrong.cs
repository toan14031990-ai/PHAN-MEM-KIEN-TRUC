using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Số liệu tải người dùng khai báo thêm (mục <c>taiTrong</c> trong tệp mô hình hoặc tệp riêng qua <c>--tai-trong</c>).
    /// Mọi ô đều tuỳ chọn: bỏ trống thì tự tính từ mô hình và cấu hình.</summary>
    public sealed class KhaiBaoTaiTrong
    {
        public KhaiBaoGio? Gio { get; set; }
        /// <summary>Hoạt tải mái, kN/m² (thay giá trị cấu hình).</summary>
        public double? HoatTaiMai { get; set; }
        /// <summary>Số liệu cầu trục theo catalogue, cùng thứ tự với <c>cauTruc</c> của mô hình.</summary>
        public List<KhaiBaoCauTruc?> CauTruc { get; set; } = new();
        public List<KhaiBaoSanThaoTac> SanThaoTac { get; set; } = new();
        /// <summary>Tác động đặc biệt (va chạm, cháy nổ…) để lập tổ hợp đặc biệt.</summary>
        public List<KhaiBaoTaiDacBiet> DacBiet { get; set; } = new();
        /// <summary>Tải phụ thêm phân bố đều lên mái (thiết bị treo, pin mặt trời…), kN/m², là tĩnh tải.</summary>
        public double? TinhTaiMaiThem { get; set; }

        /// <summary>Đọc mục "taiTrong" trong tệp mô hình JSON (không có thì trả về khai báo rỗng).</summary>
        public static KhaiBaoTaiTrong DocTuMoHinh(string tepMoHinh)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(tepMoHinh), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            foreach (var p in doc.RootElement.EnumerateObject())
                if (string.Equals(p.Name, "taiTrong", System.StringComparison.OrdinalIgnoreCase))
                    return JsonTuyChon.Doc<KhaiBaoTaiTrong>(p.Value.GetRawText());
            return new KhaiBaoTaiTrong();
        }

        public static KhaiBaoTaiTrong DocTep(string tep) => JsonTuyChon.Doc<KhaiBaoTaiTrong>(File.ReadAllText(tep));
    }

    public sealed class KhaiBaoGio
    {
        /// <summary>W0 nhập trực tiếp, kN/m² (thay tra bảng theo vùng).</summary>
        public double? W0 { get; set; }
        public double? CiDuong { get; set; }
        public double? CiAm { get; set; }
        public double? Gf { get; set; }
        public string? CachLayZe { get; set; }
    }

    public sealed class KhaiBaoCauTruc
    {
        /// <summary>Áp lực bánh xe tiêu chuẩn lớn nhất / nhỏ nhất, kN.</summary>
        public double? PMax { get; set; }
        public double? PMin { get; set; }
        /// <summary>Trọng lượng toàn cầu trục và xe con, kN.</summary>
        public double? TrongLuong { get; set; }
        public double? XeCon { get; set; }
        /// <summary>Bề rộng cầu trục B và khoảng cách bánh K, mm.</summary>
        public double? BeRong { get; set; }
        public double? KhoangCachBanh { get; set; }
        public int? SoBanhMotBen { get; set; }
        public bool MocCung { get; set; }
        public string? Hang { get; set; }
    }

    public sealed class KhaiBaoSanThaoTac
    {
        public string Ten { get; set; } = "Sàn thao tác";
        public string TuTrucNgang { get; set; } = "";
        public string DenTrucNgang { get; set; } = "";
        public string TuTrucDoc { get; set; } = "";
        public string DenTrucDoc { get; set; } = "";
        /// <summary>Cao độ mặt sàn, mm.</summary>
        public double CaoDo { get; set; }
        /// <summary>Hoạt tải, kN/m² (bỏ trống lấy cấu hình).</summary>
        public double? HoatTai { get; set; }
        /// <summary>Tĩnh tải sàn (bản thép/sàn grating + dầm phụ), kN/m².</summary>
        public double TinhTai { get; set; } = 0.8;
    }

    /// <summary>Một tải đặc biệt đặt lên mọi khung (hoặc khung chỉ định): lực tập trung ngang/đứng tại một phần tử.</summary>
    public sealed class KhaiBaoTaiDacBiet
    {
        public string Ten { get; set; } = "";
        /// <summary>Trục ngang của khung chịu tải; bỏ trống là mọi khung.</summary>
        public string? Khung { get; set; }
        /// <summary>Mã phần tử, ví dụ "C-A" (cột trục A).</summary>
        public string PhanTu { get; set; } = "";
        /// <summary>"Dung" (+ hướng xuống) hoặc "Ngang" (+ theo chiều Y).</summary>
        public string Huong { get; set; } = "Ngang";
        /// <summary>Cao độ điểm đặt, mm (với cột) hoặc toạ độ Y, mm (với kèo).</summary>
        public double ViTri { get; set; }
        /// <summary>Lực, kN.</summary>
        public double GiaTri { get; set; }
    }
}
