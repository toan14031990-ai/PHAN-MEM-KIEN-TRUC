using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Structural.NoiLuc
{
    /// <summary>Điều kiện gối tựa tại nút: ràng buộc chuyển vị ngang Y, đứng Z, xoay.</summary>
    public enum LoaiGoi { Khong, Khop, Ngam, Truot }

    /// <summary>Nút của sơ đồ tính khung phẳng (mặt phẳng Y–Z, đơn vị m).</summary>
    public sealed class NutTinh
    {
        public int So { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public LoaiGoi Goi { get; set; }
        public string GhiChu { get; set; } = "";
        public bool GiuY => Goi is LoaiGoi.Khop or LoaiGoi.Ngam;
        public bool GiuZ => Goi is LoaiGoi.Khop or LoaiGoi.Ngam or LoaiGoi.Truot;
        public bool GiuXoay => Goi == LoaiGoi.Ngam;
    }

    /// <summary>Tiết diện dùng trong tính toán (đơn vị kN, m).</summary>
    public sealed class TietDienTinh
    {
        public string Ten { get; set; } = "";
        /// <summary>Mô đun đàn hồi, kN/m².</summary>
        public double E { get; set; }
        /// <summary>Diện tích, m².</summary>
        public double A { get; set; }
        /// <summary>Mô men quán tính trong mặt phẳng khung, m⁴.</summary>
        public double I { get; set; }
        public string Nguon { get; set; } = "";
        /// <summary>Hình dạng tiết diện (mm, MPa) khi biết – để xuất ETABS đúng dạng (chữ I, chữ nhật…); null với tiết diện chỉ có E, A, I.</summary>
        public NhaXuong.Core.KetCau.TietDienKc? HinhDang { get; set; }
    }

    /// <summary>Thanh của sơ đồ tính: đoạn thẳng giữa hai nút, trục địa phương x từ nút đầu đến nút cuối,
    /// y quay +90° (ngược chiều kim đồng hồ) từ x. Một phần tử khung (cột C-A, kèo K1…) được chia thành nhiều thanh
    /// tại nút liên kết và điểm đặt / điểm đổi tải.</summary>
    public sealed class ThanhTinh
    {
        public int So { get; set; }
        /// <summary>Mã phần tử khung gốc (C-A, K1, CTD1-T, S2…).</summary>
        public string PhanTu { get; set; } = "";
        /// <summary>Mã cấu kiện trong mô hình kết cấu (luồng A: C-A, C-A-1, K-A-B-1, CH-6…); trùng tên trên bản vẽ khung ngang.
        /// Phần tử không có trong mô hình kết cấu (đố cửa trời, dầm sàn) giữ mã phần tử của bảng tải.</summary>
        public string MaKc { get; set; } = "";
        public string Loai { get; set; } = "";
        public int NutDau { get; set; }
        public int NutCuoi { get; set; }
        public TietDienTinh TietDien { get; set; } = new();
        /// <summary>Khớp xoay ở đầu / cuối thanh (mô men bằng 0).</summary>
        public bool KhopDau { get; set; }
        public bool KhopCuoi { get; set; }
        /// <summary>Toạ độ dọc phần tử gốc (m, đo từ đầu phần tử) của đầu và cuối thanh.</summary>
        public double XDau { get; set; }
        public double XCuoi { get; set; }
    }

    /// <summary>Lực tập trung tại nút, theo trục tổng thể: FY (+ theo +Y), FZ (+ hướng lên), M (+ ngược chiều kim đồng hồ). kN, kNm.</summary>
    public sealed record TaiNut(int Nut, double FY, double FZ, double M, string DienGiai = "");

    /// <summary>Tải phân bố tuyến tính trên toàn chiều dài một thanh, theo trục tổng thể (kN/m chiều dài thanh):
    /// (qY1, qZ1) tại đầu thanh đến (qY2, qZ2) tại cuối thanh. qZ dương hướng lên.</summary>
    public sealed record TaiThanh(int Thanh, double QY1, double QZ1, double QY2, double QZ2, string DienGiai = "");

    /// <summary>Tải của một trường hợp tải (giá trị tiêu chuẩn).</summary>
    public sealed class TaiTruongHop
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public List<TaiNut> Nut { get; } = new();
        public List<TaiThanh> Thanh { get; } = new();
    }

    /// <summary>Tổ hợp: hệ số nhân với kết quả từng trường hợp tải.</summary>
    public sealed class ToHopTinh
    {
        public string Ma { get; set; } = "";
        public string MoTa { get; set; } = "";
        /// <summary>true: tổ hợp tính toán (TTGH I); false: tổ hợp tiêu chuẩn (TTGH II).</summary>
        public bool TinhToan { get; set; } = true;
        public Dictionary<string, double> HeSo { get; set; } = new();
    }

    /// <summary>Sơ đồ tính khung phẳng hoàn chỉnh: hình học, tiết diện, liên kết, tải các trường hợp, tổ hợp.</summary>
    public sealed class SoDoTinh
    {
        public string Ten { get; set; } = "";
        public List<NutTinh> Nut { get; } = new();
        public List<ThanhTinh> Thanh { get; } = new();
        public List<TaiTruongHop> TruongHop { get; } = new();
        public List<ToHopTinh> ToHop { get; } = new();
        /// <summary>Diễn giải các giả thiết khi dựng sơ đồ (liên kết, tiết diện, chỗ nắn hình học).</summary>
        public List<string> GiaThiet { get; } = new();

        public NutTinh LayNut(int so) => Nut[so];
        public ThanhTinh LayThanh(int so) => Thanh[so];

        public int ThemNut(double y, double z, LoaiGoi goi = LoaiGoi.Khong, string ghiChu = "")
        {
            Nut.Add(new NutTinh { So = Nut.Count, Y = y, Z = z, Goi = goi, GhiChu = ghiChu });
            return Nut.Count - 1;
        }

        public int ThemThanh(int dau, int cuoi, TietDienTinh td, string phanTu = "", string loai = "", bool khopDau = false, bool khopCuoi = false)
        {
            var t = new ThanhTinh { So = Thanh.Count, NutDau = dau, NutCuoi = cuoi, TietDien = td, PhanTu = phanTu, Loai = loai, KhopDau = khopDau, KhopCuoi = khopCuoi };
            t.XCuoi = ChieuDai(t);
            Thanh.Add(t);
            return Thanh.Count - 1;
        }

        public TaiTruongHop LayTruongHop(string ma)
        {
            var th = TruongHop.FirstOrDefault(t => t.Ma == ma);
            if (th == null) { th = new TaiTruongHop { Ma = ma, Ten = ma }; TruongHop.Add(th); }
            return th;
        }

        public double ChieuDai(ThanhTinh t)
        {
            var a = Nut[t.NutDau]; var b = Nut[t.NutCuoi];
            return Math.Sqrt((b.Y - a.Y) * (b.Y - a.Y) + (b.Z - a.Z) * (b.Z - a.Z));
        }

        /// <summary>cos, sin của góc trục thanh so với +Y.</summary>
        public (double C, double S, double L) Huong(ThanhTinh t)
        {
            var a = Nut[t.NutDau]; var b = Nut[t.NutCuoi];
            double dy = b.Y - a.Y, dz = b.Z - a.Z, l = Math.Sqrt(dy * dy + dz * dz);
            return (dy / l, dz / l, l);
        }
    }
}
