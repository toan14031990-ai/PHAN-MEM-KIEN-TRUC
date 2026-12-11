using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    // Mốc 1 chỉ khai báo lớp dữ liệu cấu kiện để giữ ổn định schema; các mốc sau mới sinh và dùng.

    public sealed class CauKien
    {
        public List<CotKhaiBao> Cot { get; set; } = new();
        public List<DamKhaiBao> Dam { get; set; } = new();
        public List<KeoKhaiBao> Keo { get; set; } = new();
        public List<SanKhaiBao> San { get; set; } = new();
        public List<TuongKhaiBao> Tuong { get; set; } = new();
        public List<CuaKhaiBao> Cua { get; set; } = new();
        public List<MaiKhaiBao> Mai { get; set; } = new();
    }

    public sealed class TietDien
    {
        /// <summary>Tên tiết diện, ví dụ "I400x200x8x12" hoặc "400x600".</summary>
        public string Ten { get; set; } = "";
        public double B { get; set; }
        public double H { get; set; }
    }

    public sealed class CotKhaiBao { public string Ma { get; set; } = ""; public string TrucNgang { get; set; } = ""; public string TrucDoc { get; set; } = ""; public TietDien? TietDien { get; set; } }
    public sealed class DamKhaiBao { public string Ma { get; set; } = ""; public string TuTruc { get; set; } = ""; public string DenTruc { get; set; } = ""; public double CaoDo { get; set; } public TietDien? TietDien { get; set; } }
    public sealed class KeoKhaiBao { public string Ma { get; set; } = ""; public string TaiTruc { get; set; } = ""; public TietDien? TietDien { get; set; } }
    public sealed class SanKhaiBao { public string Ma { get; set; } = ""; public int Tang { get; set; } public double ChieuDay { get; set; } }
    public sealed class TuongKhaiBao { public string Ma { get; set; } = ""; public string VatLieu { get; set; } = ""; public double ChieuDay { get; set; } public double ChieuCao { get; set; } }
    public sealed class CuaKhaiBao { public string Ma { get; set; } = ""; public string Loai { get; set; } = ""; public string TrenTruc { get; set; } = ""; public double Rong { get; set; } public double Cao { get; set; } public double CaoDoBauCua { get; set; } }
    public sealed class MaiKhaiBao { public string VatLieu { get; set; } = ""; public double DoDoc { get; set; } }
}
