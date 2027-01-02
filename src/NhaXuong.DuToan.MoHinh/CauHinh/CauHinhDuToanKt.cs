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
        /// <summary>Mốc 10: bóc khối lượng phần kết cấu (đất, móng, cọc, BTCT, kết cấu thép, sơn).</summary>
        public KetCauCh KetCau { get; set; } = new();

        public sealed class KetCauCh
        {
            /// <summary>Cấp đất đào (I–IV) khi hồ sơ địa chất chưa ghi.</summary>
            public int CapDat { get; set; } = 2;
            public double GauMayDao { get; set; } = 0.8;
            /// <summary>Phần đào sửa hố móng bằng thủ công (0,1 = 10 %).</summary>
            public double TyLeDaoThuCong { get; set; } = 0.1;
            /// <summary>Mở rộng hố đào mỗi bên so với mép bê tông lót, mm (thành hố thẳng đứng).</summary>
            public double MoRongHoDaoMm { get; set; } = 300;
            public double DoChatDap { get; set; } = 0.95;
            public bool TinhVanChuyenDatThua { get; set; } = true;
            public double CuLyVanChuyenM { get; set; } = 1000;
            /// <summary>"bom" | "tron" | rỗng (để CẦN CHỌN) cho bê tông móng, cột, dầm, sàn.</summary>
            public string? ThiCongBeTong { get; set; } = "bom";
            /// <summary>Cấp bê tông kết cấu; rỗng = theo quy tắc kết cấu của mô hình (ket_cau.json).</summary>
            public string? CapBeTong { get; set; }
            public int MacBeTongLot { get; set; } = 100;
            public string VanKhuonMong { get; set; } = "kim_loai";
            public string VanKhuonKhung { get; set; } = "cong_nghiep";
            /// <summary>Bản mã, sườn, mặt bích, chi tiết liên kết (chưa tính trong mô hình): % khối lượng cột + kèo + vai.</summary>
            public double TyLeBanMaLienKet { get; set; } = 8;
            public bool SonKetCauThep { get; set; } = true;
            /// <summary>Xà gồ cán nguội mạ kẽm thường không sơn.</summary>
            public bool SonXaGo { get; set; }
            /// <summary>Đoạn đập đầu cọc để ngàm vào đài, mm.</summary>
            public double DoanPhaDauCocMm { get; set; } = 500;
            /// <summary>Liên kết cọc ly tâm với đài (cấu tạo giả định): chiều sâu lấp bê tông lòng cọc, số thanh và đường kính lồng thép.</summary>
            public double SauLapLongCocMm { get; set; } = 1500;
            public int SoThanhLongCoc { get; set; } = 6;
            public double PhiLongCoc { get; set; } = 16;
            /// <summary>Hàm lượng cốt thép ước tính (kg/m³ bê tông) cho cấu kiện chưa có bảng thống kê thép: sàn xưởng tầng, dốc xe, cầu thang.</summary>
            public double HamLuongThepSan { get; set; } = 100;
            public double HamLuongThepDam { get; set; } = 160;
            public double HamLuongThepCot { get; set; } = 180;
            public double HamLuongThepCauThang { get; set; } = 110;
            public string Nguon { get; set; } = "";
        }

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
            /// <summary>Lát mặt bậc, cổ bậc, chiếu nghỉ cầu thang và tam cấp.</summary>
            public string LatBacThang { get; set; } = "Lát đá granite mặt bậc, cổ bậc, chiếu nghỉ, vữa XM mác 75";
            /// <summary>Chiều cao vách ngăn compact buồng vệ sinh (kể cả chân), mm.</summary>
            public double CaoVachVs { get; set; } = 2000;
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
        /// <summary>Giá mẫu vật liệu nhúng sẵn: lấp mã chưa có giá khi chưa chọn bảng giá (ghi rõ GIÁ MẪU, sửa được).</summary>
        public const string TenTepGiaMau = "gia_vat_lieu_mau.csv";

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
