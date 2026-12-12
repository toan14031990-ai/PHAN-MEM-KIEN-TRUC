using System;
using System.Collections.Generic;
using System.IO;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>Chuẩn trình bày bản vẽ, đọc từ chuan_ban_ve.json (nhúng sẵn, có thể thay bằng tệp công ty).</summary>
    public sealed class ChuanBanVe
    {
        public string GhiChu { get; set; } = "";
        public List<LayerChuan> Layer { get; set; } = new();
        public List<KieuNetChuan> KieuNet { get; set; } = new();
        public List<KieuChuChuan> KieuChu { get; set; } = new();
        public CoChu CoChu { get; set; } = new();
        public KieuKichThuocChuan KichThuoc { get; set; } = new();
        public DauTrucChuan DauTruc { get; set; } = new();
        public Dictionary<string, double[]> KhoGiay { get; set; } = new();
        public LeGiay Le { get; set; } = new();
        public List<int> TyLeUuTien { get; set; } = new() { 100, 150, 200 };
        public List<int> TyLeDuPhong { get; set; } = new() { 250, 500 };
        public KhungTenChuan KhungTen { get; set; } = new();

        public static ChuanBanVe MacDinh()
        {
            var asm = typeof(ChuanBanVe).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Drawing.CauHinh.chuan_ban_ve.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên chuan_ban_ve.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<ChuanBanVe>(r.ReadToEnd());
        }

        public static ChuanBanVe DocTep(string duongDan) => JsonTuyChon.Doc<ChuanBanVe>(File.ReadAllText(duongDan));

        public (double Rong, double Cao) LayKhoGiay(string kho) =>
            KhoGiay.TryGetValue(kho, out var v) ? (v[0], v[1]) : throw new ArgumentException($"Không có khổ giấy {kho} trong cấu hình.");
    }

    public sealed class LayerChuan { public string Ten { get; set; } = ""; public short Mau { get; set; } = 7; public string KieuNet { get; set; } = "Continuous"; public short NetIn { get; set; } = 25; public string MoTa { get; set; } = ""; }
    public sealed class KieuNetChuan { public string Ten { get; set; } = ""; public string MoTa { get; set; } = ""; public List<double> Doan { get; set; } = new(); }
    public sealed class KieuChuChuan { public string Ten { get; set; } = ""; public string Font { get; set; } = "arial.ttf"; public double HeSoRong { get; set; } = 1; }

    public sealed class CoChu
    {
        public double TenBanVe { get; set; } = 5;
        public double TyLe { get; set; } = 3.5;
        public double DauTruc { get; set; } = 4;
        public double KichThuoc { get; set; } = 2.5;
        public double MaCot { get; set; } = 2;
        public double GhiChu { get; set; } = 2.5;
        public double TieuDeBang { get; set; } = 3;
        public double Bang { get; set; } = 2.5;
        public double KhungTenLon { get; set; } = 4;
        public double KhungTen { get; set; } = 2.2;
        public double MaCua { get; set; } = 2.5;
        public double TenPhong { get; set; } = 2.5;
    }

    public sealed class KieuKichThuocChuan
    {
        public string Ten { get; set; } = "NX_KT";
        public string MuiTen { get; set; } = "ArchitecturalTick";
        public double CoMuiTen { get; set; } = 1.5;
        public double VuotDuongGong { get; set; } = 1.5;
        public double DoDaiDuongGong { get; set; } = 3;
        public double KhoangCachChu { get; set; } = 0.8;
        public double KhoangCachLop { get; set; } = 8;
        public double KhoangCachDenNha { get; set; } = 12;
    }

    public sealed class DauTrucChuan { public double BanKinh { get; set; } = 4.5; public double KhoangCachDenKichThuoc { get; set; } = 4; }
    public sealed class LeGiay { public double Trai { get; set; } = 25; public double Phai { get; set; } = 5; public double Tren { get; set; } = 5; public double Duoi { get; set; } = 5; }

    public sealed class KhungTenChuan
    {
        public double Rong { get; set; } = 185;
        public double Cao { get; set; } = 60;
        public ThongTinCongTy CongTy { get; set; } = new();
        public NguoiKy NguoiKy { get; set; } = new();
        /// <summary>Mẫu khung tên của công ty: danh sách ô (toạ độ mm trong khung tên, gốc góc dưới trái). Bỏ trống thì dùng mẫu TCVN 5571 mặc định.</summary>
        public List<OKhungTen> Mau { get; set; } = new();
        /// <summary>Cỡ chữ nhỏ nhất cho phép trên giấy in (mm), dùng cho bước tự kiểm tra hồ sơ.</summary>
        public double CoChuNhoNhat { get; set; } = 1.8;
    }

    /// <summary>Một ô của mẫu khung tên.
    /// Kiểu: "NhanTrai" (nhãn bên trái, giá trị tiếp sau), "NhanTren" (nhãn nhỏ phía trên, giá trị căn giữa phía dưới),
    /// "Giua" (chỉ giá trị, căn giữa, tự xuống dòng), "CongTy" (tên + địa chỉ công ty), "Ky" (ô ký, chỉ kẻ khung).
    /// Trường: CongTy, ChuDauTu, CongTrinh, HangMuc, GiaiDoan, TenBanVe, TyLe, Ngay, KyHieu, SoTo, ChuNhiem, ChuTri, ThietKe, Ve, KiemTra; bỏ trống = chỉ ghi nhãn.</summary>
    public sealed class OKhungTen
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public string Kieu { get; set; } = "NhanTrai";
        public string Nhan { get; set; } = "";
        public string Truong { get; set; } = "";
        /// <summary>Cỡ chữ giá trị (mm giấy).</summary>
        public double CoChu { get; set; } = 2.5;
        /// <summary>Kiểu NhanTrai: bề rộng phần nhãn (mm).</summary>
        public double RongNhan { get; set; } = 28;
        public bool Dam { get; set; } = true;
        /// <summary>Không kẻ khung ô (ô chỉ để ghi chữ).</summary>
        public bool KhongKe { get; set; }
    }

    public sealed class ThongTinCongTy { public string Ten { get; set; } = ""; public string DiaChi { get; set; } = ""; public string ChungChi { get; set; } = ""; }
    public sealed class NguoiKy { public string ChuNhiem { get; set; } = ""; public string ChuTri { get; set; } = ""; public string ThietKe { get; set; } = ""; public string Ve { get; set; } = ""; public string KiemTra { get; set; } = ""; }
}
