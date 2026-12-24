using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.CauHinh
{
    /// <summary>Cấu hình dựng sơ đồ tính và giải nội lực (vật liệu, liên kết mặc định, tiết diện sơ bộ phần phụ). Mặc định <c>noi_luc.json</c>.</summary>
    public sealed class CauHinhNoiLuc
    {
        public List<string> GhiChu { get; set; } = new();
        public Dictionary<string, VatLieuTinh> VatLieu { get; set; } = new();
        public Dictionary<string, LienKetMacDinh> LienKet { get; set; } = new();
        public TietDienPhu TietDien { get; set; } = new();
        public ThongSoPhanTich PhanTich { get; set; } = new();

        public static CauHinhNoiLuc MacDinh()
        {
            using var s = typeof(CauHinhNoiLuc).Assembly.GetManifestResourceStream("NhaXuong.Structural.CauHinh.noi_luc.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình noi_luc.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhNoiLuc>(r.ReadToEnd());
        }

        public static CauHinhNoiLuc DocTep(string duong) => JsonTuyChon.Doc<CauHinhNoiLuc>(File.ReadAllText(duong));
    }

    public sealed class VatLieuTinh
    {
        /// <summary>Mô đun đàn hồi, MPa.</summary>
        public double E { get; set; }
        public string? CapBeTong { get; set; }
        public string Nguon { get; set; } = "";
    }

    /// <summary>Liên kết: "Ngam"/"Khop" cho chân cột, "Cung"/"Khop" cho nút.</summary>
    public sealed class LienKetMacDinh
    {
        public string ChanCotCoCauTruc { get; set; } = "Ngam";
        public string ChanCotKhongCauTruc { get; set; } = "Khop";
        public string KeoCot { get; set; } = "Cung";
        public string DinhCotGiua { get; set; } = "Cung";
        public string ChanDoCuaTroi { get; set; } = "Khop";
        public string DamSanCotKhung { get; set; } = "Khop";
        public string ChanCotVanPhong { get; set; } = "Ngam";
        public string Nguon { get; set; } = "";
    }

    public sealed class KichThuocSoBo
    {
        public double H { get; set; }
        public double B { get; set; }
        public string Nguon { get; set; } = "";
    }

    public sealed class DamSanSoBo
    {
        public double B { get; set; } = 220;
        public double TyLeNhip { get; set; } = 12;
        public double HMin { get; set; } = 300;
        public double BoiSo { get; set; } = 50;
        public string Nguon { get; set; } = "";
    }

    public sealed class TietDienPhu
    {
        public KichThuocSoBo DoCuaTroi { get; set; } = new() { H = 200, B = 100 };
        /// <summary>Trụ, kèo nóc của nóc gió theo bản mẫu (I160).</summary>
        public KichThuocSoBo TruNocGio { get; set; } = new() { H = 160, B = 100 };
        public DamSanSoBo DamSanBtct { get; set; } = new();
        public bool DungNach { get; set; } = true;
        public string NguonNach { get; set; } = "";
    }

    public sealed class ThongSoPhanTich
    {
        /// <summary>Khoảng cách lớn nhất giữa hai điểm tính trên biểu đồ, m.</summary>
        public double BuocDiemBieuDo { get; set; } = 0.25;
        /// <summary>Dung sai nối đầu phần tử vào phần tử khác, m.</summary>
        public double DungSaiNoi { get; set; } = 0.02;
        /// <summary>Khoảng hạ chân đố cửa trời xuống mặt kèo lớn nhất, m (bỏ chiều dày tôn + xà gồ).</summary>
        public double NangDoCuaTroiToiDa { get; set; } = 0.6;
        /// <summary>Số đoạn chia mỗi thanh vát (nách khung) khi dựng từ mô hình kết cấu; mỗi đoạn lấy h tại giữa đoạn.</summary>
        public int SoDoanNachVat { get; set; } = 4;
    }

    /// <summary>Khai báo riêng của người dùng trong mục <c>noiLuc</c> của tệp mô hình (Core bỏ qua mục này).</summary>
    public sealed class KhaiBaoNoiLuc
    {
        /// <summary>"Ngam" / "Khop": thay liên kết chân cột khung mặc định.</summary>
        public string? ChanCot { get; set; }
        /// <summary>"Cung" / "Khop": liên kết kèo – cột biên.</summary>
        public string? KeoCot { get; set; }
        /// <summary>"Cung" / "Khop": liên kết đỉnh cột giữa với kèo.</summary>
        public string? DinhCotGiua { get; set; }
        public string? DamSanCotKhung { get; set; }
        /// <summary>Khung cần giải mặc định ("4", "tat-ca"); bỏ trống = khung điển hình.</summary>
        public string? Khung { get; set; }

        public static KhaiBaoNoiLuc DocTuMoHinh(string tep)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(tep), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            foreach (var p in doc.RootElement.EnumerateObject())
                if (string.Equals(p.Name, "noiLuc", StringComparison.OrdinalIgnoreCase))
                    return JsonTuyChon.Doc<KhaiBaoNoiLuc>(p.Value.GetRawText());
            return new KhaiBaoNoiLuc();
        }
    }
}
