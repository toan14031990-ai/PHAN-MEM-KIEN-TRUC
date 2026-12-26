using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;

namespace NhaXuong.Structural.Etabs
{
    /// <summary>Phạm vi mô hình xuất ETABS.
    /// KhongGian: khung ngang + cấu kiện dọc nhà (xà gồ, thanh chống, dầm cầu trục, giằng, xà gồ tường, dầm dọc văn phòng).
    /// KhungPhang: chỉ các khung ngang, mỗi nút giữ UX, RY, RZ – kết quả trùng bộ giải khung phẳng của phần mềm, dùng để đối chiếu.</summary>
    public enum PhamViEtabs { KhongGian, KhungPhang }

    /// <summary>Nút 3D (m). Gối: các bậc tự do bị giữ.</summary>
    public sealed class NutE
    {
        public int Id { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public bool UX, UY, UZ, RX, RY, RZ;
        public bool CoGiu => UX || UY || UZ || RX || RY || RZ;
        public string GhiChu { get; set; } = "";
        /// <summary>Nhãn điểm mặt bằng và tầng (cao độ) trong tệp .e2k – điền khi ghi.</summary>
        public string Diem { get; set; } = "";
        public string Tang { get; set; } = "";
    }

    public sealed class VatLieuE
    {
        public string Ten { get; set; } = "";
        public bool Thep { get; set; }
        /// <summary>kN/m².</summary>
        public double E { get; set; }
        public double U { get; set; }
        /// <summary>Trọng lượng riêng, kN/m³.</summary>
        public double Gamma { get; set; }
        /// <summary>1/°C.</summary>
        public double HeSoNhiet { get; set; }
        /// <summary>Thép: fy, fu; bê tông: fc (kN/m²).</summary>
        public double Fy { get; set; }
        public double Fu { get; set; }
        public double Fc { get; set; }
        public string GhiChu { get; set; } = "";
    }

    /// <summary>Tiết diện xuất ETABS (m). Dạng theo <see cref="DangTietDien"/>; A, I33 (trục mạnh), I22, J tính lại để kiểm tra.</summary>
    public sealed class TietDienE
    {
        public string Ten { get; set; } = "";
        public string VatLieu { get; set; } = "";
        public DangTietDien Dang { get; set; }
        public double D { get; set; }
        public double B { get; set; }
        public double Tf { get; set; }
        public double Tw { get; set; }
        /// <summary>Số thanh ghép (thép góc đôi 2L).</summary>
        public int SoThanh { get; set; } = 1;
        public double A { get; set; }
        public double I33 { get; set; }
        public double I22 { get; set; }
        public string Nguon { get; set; } = "";

        /// <summary>Thép hình cán nóng: ETABS dựng chữ I theo D, B, TF, TW không có góc lượn, nên nhân A, I33, I22 cho đúng đặc trưng thật. null: tiết diện không cần nhân.</summary>
        public (double A, double I33, double I22)? HeSoCanNong
        {
            get
            {
                if (Dang != DangTietDien.I || A <= 0) return null;
                var t = NhaXuong.Core.KetCau.TietDienKc.ChuI(D, B, Tw, Tf);
                return A / t.A - 1 < 1e-3 ? null : (A / t.A, I33 / t.Ix, I22 / t.Iy);
            }
        }
    }

    /// <summary>Thanh 3D. Loại ETABS (cột / dầm / xiên) do bộ ghi suy theo hướng. Khớp: M3 = trong mặt phẳng uốn chính, M2 = ngoài mặt phẳng, T = xoắn.</summary>
    public sealed class ThanhE
    {
        public int Id { get; set; }
        public int NutI { get; set; }
        public int NutJ { get; set; }
        public string TietDien { get; set; } = "";
        /// <summary>Nhóm cấu kiện: Cot, Keo, CotHoi, CotVanPhong, DamSan, CuaTroi, DamCauTruc, XaGoMai, XaGoTuong, ThanhChong, GiangMai, GiangCot, DamDocVanPhong.</summary>
        public string Nhom { get; set; } = "";
        /// <summary>Khung ngang chứa thanh ("" với cấu kiện dọc nhà).</summary>
        public string Khung { get; set; } = "";
        /// <summary>Mã cấu kiện trên bản vẽ (C-A-1, K-A-B-2, DCT3, XG…).</summary>
        public string MaKc { get; set; } = "";
        /// <summary>Thanh của sơ đồ tính khung phẳng gốc (−1 với cấu kiện dọc nhà).</summary>
        public int Thanh2D { get; set; } = -1;
        public bool M3I, M3J, M2I, M2J, TI;
        /// <summary>Góc xoay trục địa phương (độ) – cột 90° để trục mạnh nằm trong mặt phẳng khung.</summary>
        public double Goc { get; set; }
        /// <summary>Nhãn và loại đường trong .e2k – điền khi ghi.</summary>
        public string Nhan { get; set; } = "";
        public string LoaiE2k { get; set; } = "";
    }

    /// <summary>Tải phân bố hình thang trên toàn chiều dài thanh theo phương tổng thể Y hoặc Z (kN/m chiều dài thanh; Z dương hướng lên).</summary>
    public sealed record TaiThanhE(int Thanh, string TruongHop, char Huong, double Q1, double Q2);

    /// <summary>Lực tập trung tại nút theo trục tổng thể (kN, kNm); MX quay quanh +X (từ Y sang Z).</summary>
    public sealed record TaiNutE(int Nut, string TruongHop, double FY, double FZ, double MX);

    public sealed class TruongHopE
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        /// <summary>Loại ETABS: Dead, Live, Roof Live, Wind, Other.</summary>
        public string Loai { get; set; } = "Other";
    }

    public sealed class ToHopE
    {
        public string Ma { get; set; } = "";
        public string MoTa { get; set; } = "";
        public bool TinhToan { get; set; } = true;
        public List<(string TruongHop, double HeSo)> HeSo { get; set; } = new();
    }

    /// <summary>Thanh của sơ đồ khung phẳng → các thanh 3D (theo thứ tự từ đầu đến cuối) để đối chiếu nội lực.</summary>
    public sealed class AnhXaThanh
    {
        public string Khung { get; set; } = "";
        public int Thanh2D { get; set; }
        public string MaKc { get; set; } = "";
        public List<int> Thanh3D { get; set; } = new();
    }

    /// <summary>Mô hình kết cấu trung lập để ghi .e2k (đơn vị kN, m, °C).</summary>
    public sealed class MoHinhEtabs
    {
        public string Ten { get; set; } = "";
        public PhamViEtabs PhamVi { get; set; }
        public List<(string Ten, double ToaDo)> TrucX { get; } = new();
        public List<(string Ten, double ToaDo)> TrucY { get; } = new();
        public List<NutE> Nut { get; } = new();
        public List<ThanhE> Thanh { get; } = new();
        public List<VatLieuE> VatLieu { get; } = new();
        public List<TietDienE> TietDien { get; } = new();
        public List<TruongHopE> TruongHop { get; } = new();
        public List<ToHopE> ToHop { get; } = new();
        public List<TaiThanhE> TaiThanh { get; } = new();
        public List<TaiNutE> TaiNut { get; } = new();
        public List<AnhXaThanh> AnhXa { get; } = new();
        /// <summary>Nút của sơ đồ khung phẳng → nút 3D: (khung, số nút 2D) → id.</summary>
        public Dictionary<(string Khung, int Nut2D), int> AnhXaNut { get; } = new();
        public List<string> GiaThiet { get; } = new();
        public List<string> CanhBao { get; } = new();

        public NutE LayNut(int id) => Nut[id];
        /// <summary>Thống kê thanh theo nhóm cấu kiện (để in tóm tắt).</summary>
        public IEnumerable<(string Nhom, int So, List<string> TietDien)> ThanhNhom() =>
            Thanh.GroupBy(t => t.Nhom).Select(g => (g.Key, g.Count(), g.Select(t => t.TietDien).Distinct().ToList()));
        public TietDienE? TimTietDien(string ten) => TietDien.FirstOrDefault(t => t.Ten == ten);
        public double ChieuDai(ThanhE t)
        {
            var a = Nut[t.NutI]; var b = Nut[t.NutJ];
            return System.Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y) + (b.Z - a.Z) * (b.Z - a.Z));
        }
    }
}
