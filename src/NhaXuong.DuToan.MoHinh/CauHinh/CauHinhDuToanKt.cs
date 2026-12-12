using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NhaXuong.DuToan.MoHinh.CauHinh
{
    /// <summary>Cấu hình bóc khối lượng và tổng hợp dự toán phần kiến trúc (<c>du_toan_kien_truc.json</c>).</summary>
    public sealed class CauHinhDuToanKt
    {
        public string GhiChu { get; set; } = "";
        public HoanThienCh HoanThien { get; set; } = new();
        public NenCh Nen { get; set; } = new();
        public MaiCh Mai { get; set; } = new();
        public ChiPhiCh ChiPhi { get; set; } = new();

        public sealed class HoanThienCh
        {
            public double TratDayMm { get; set; } = 15;
            public int MacVuaTrat { get; set; } = 75;
            public int MacVuaXay { get; set; } = 75;
            public bool BaTuongTrongVanPhong { get; set; } = true;
            public bool BaTuongXuong { get; set; }
            public bool SonTuongXuong { get; set; } = true;
            public double OpWcCao { get; set; } = 1800;
            public string GachLatVanPhong { get; set; } = "Lát nền gạch ceramic 600x600, vữa XM mác 75";
            public string GachOpWc { get; set; } = "Ốp gạch men tường WC 300x600, vữa XM mác 75";
            /// <summary>Chỉ trừ lỗ cửa có diện tích lớn hơn ngưỡng này (m²) khi tính trát, sơn, xây.</summary>
            public double TruLoCuaToiThieuM2 { get; set; }
            public string Nguon { get; set; } = "";
        }

        public sealed class NenCh
        {
            /// <summary>"bom" | "tron" | rỗng (để CẦN CHỌN).</summary>
            public string? ThiCongBeTong { get; set; } = "bom";
            public string MaBeTongMacDinh { get; set; } = "B20";
            public double HeSoNoiThep { get; set; } = 1.05;
            public string Nguon { get; set; } = "";
        }

        public sealed class MaiCh
        {
            public bool TinhUpNoc { get; set; } = true;
            public bool TinhDiemHoi { get; set; } = true;
            public int PheuThuMoiOng { get; set; } = 1;
            public double DoanThemOngM { get; set; } = 0.5;
            public string Nguon { get; set; } = "";
        }

        public sealed class BacTyLe
        {
            /// <summary>Cận trên của bậc, tỷ đồng; 0 = bậc cuối (lớn hơn).</summary>
            public double DenTyDong { get; set; }
            public double TyLe { get; set; }
        }

        public sealed class ChiPhiCh
        {
            public string LoaiCongTrinh { get; set; } = "CongNghiep";
            public List<BacTyLe> ChiPhiChung { get; set; } = new();
            public double KhongXacDinhKhoiLuong { get; set; } = 2.0;
            public double ThuNhapChiuThue { get; set; } = 6.0;
            public List<BacTyLe> NhaTam { get; set; } = new();
            public double ThueGtgt { get; set; } = 10;
            public double HeSoVung { get; set; } = 1.0;
            public string Nguon { get; set; } = "";

            /// <summary>Tỷ lệ % theo bậc giá trị (đồng).</summary>
            public static double TraBac(List<BacTyLe> bac, double dong)
            {
                if (bac.Count == 0) return 0;
                double ty = dong / 1e9;
                foreach (var b in bac.Where(b => b.DenTyDong > 0).OrderBy(b => b.DenTyDong))
                    if (ty <= b.DenTyDong) return b.TyLe;
                return bac.FirstOrDefault(b => b.DenTyDong <= 0)?.TyLe ?? bac.OrderBy(b => b.DenTyDong).Last().TyLe;
            }
        }

        public static readonly JsonSerializerOptions Json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() },
        };

        public const string TenTep = "du_toan_kien_truc.json";
        public const string TenTepNcMay = "don_gia_nhan_cong_may.csv";

        public static string DocTaiNguyen(string ten)
        {
            var asm = typeof(CauHinhDuToanKt).GetTypeInfo().Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.DuToan.MoHinh.CauHinh." + ten)
                          ?? throw new InvalidOperationException($"Thiếu tài nguyên nhúng {ten}.");
            using var r = new StreamReader(s);
            return r.ReadToEnd();
        }

        public static CauHinhDuToanKt MacDinh() => JsonSerializer.Deserialize<CauHinhDuToanKt>(DocTaiNguyen(TenTep), Json)!;
        public static CauHinhDuToanKt DocTep(string p) => JsonSerializer.Deserialize<CauHinhDuToanKt>(File.ReadAllText(p), Json)!;
    }
}
