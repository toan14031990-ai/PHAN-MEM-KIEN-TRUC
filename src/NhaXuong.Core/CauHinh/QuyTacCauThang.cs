using System.Collections.Generic;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.CauHinh
{
    /// <summary>Quy tắc cầu thang (mốc 4): giới hạn bậc, độ dốc, thông thuỷ, lan can theo nhóm thang; tiết diện sơ bộ; ghi chú vật liệu.
    /// Mọi giá trị là cấu hình có ghi nguồn, kỹ sư đối chiếu tiêu chuẩn hiện hành.</summary>
    public sealed class QuyTacCauThang
    {
        public string GhiChu { get; set; } = "";
        /// <summary>Nhóm giới hạn: "VanPhong" (thang BTCT trong nhà), "CongNghiep" (thang thép lên sàn thao tác), "DocDung" (thang thép dốc đứng).</summary>
        public Dictionary<string, GioiHanThang> GioiHan { get; set; } = new()
        {
            ["VanPhong"] = new(),
            ["CongNghiep"] = new() { HMin = 150, HMax = 200, HMucTieu = 180, BMin = 240, BMax = 300, TongMin = 600, TongMax = 660, GocMax = 45, RongVeMin = 800, ThongThuyMin = 2300, CaoVeMax = 3000, LanCanCaoMin = 1100, KheHoMax = 500 },
            ["DocDung"] = new() { HMin = 180, HMax = 250, HMucTieu = 220, BMin = 100, BMax = 220, TongMin = 0, TongMax = 0, GocMin = 45, GocMax = 65, RongVeMin = 600, ThongThuyMin = 2300, CaoVeMax = 3000, LanCanCaoMin = 1000, KheHoMax = 500 },
        };
        public MacDinhThang MacDinh { get; set; } = new();
        public TietDienThangSoBo TietDien { get; set; } = new();
        /// <summary>Ghi chú vật liệu, cấu tạo theo vật liệu thang (Btct, ThepBan, ThepXuongCa) để in trên tờ chi tiết.</summary>
        public Dictionary<string, List<string>> CauTao { get; set; } = new();

        public static string NhomGioiHan(CauThangKhaiBao t) => t.Loai == LoaiCauThang.ThepDocDung ? "DocDung" : t.VatLieu == VatLieuCauThang.Btct ? "VanPhong" : "CongNghiep";
        /// <summary>Khe hở lớn nhất giữa hai thanh lan can. Thang trong xưởng dùng lan can thanh ngang thì theo giới hạn lan can công nghiệp;
        /// thang văn phòng giữ giới hạn của nhóm.</summary>
        public double KheHoMax(string nhom, KieuLanCan kieu, bool trongVanPhong) =>
            kieu == KieuLanCan.ThanhNgang && !trongVanPhong ? System.Math.Max(LayGioiHan(nhom).KheHoMax, LayGioiHan("CongNghiep").KheHoMax) : LayGioiHan(nhom).KheHoMax;
        public GioiHanThang LayGioiHan(string nhom) => GioiHan.TryGetValue(nhom, out var g) ? g : new GioiHanThang();
    }

    /// <summary>Giới hạn hình học của một nhóm thang. Kích thước mm, góc độ.</summary>
    public sealed class GioiHanThang
    {
        public double HMin { get; set; } = 140;
        public double HMax { get; set; } = 175;
        public double HMucTieu { get; set; } = 160;
        public double BMin { get; set; } = 260;
        public double BMax { get; set; } = 320;
        /// <summary>Khoảng dễ đi của 2h + b. TongMax = 0: không kiểm tra (thang dốc đứng kiểm tra theo góc).</summary>
        public double TongMin { get; set; } = 600;
        public double TongMax { get; set; } = 650;
        public double TongMucTieu { get; set; } = 630;
        public double GocMin { get; set; }
        public double GocMax { get; set; } = 38;
        public double RongVeMin { get; set; } = 1050;
        public int SoBacVeMin { get; set; } = 3;
        public int SoBacVeMax { get; set; } = 16;
        /// <summary>Chiều cao lớn nhất một vế (giữa hai chiếu nghỉ), mm; 0 = chỉ giới hạn theo số bậc.</summary>
        public double CaoVeMax { get; set; }
        public double ThongThuyMin { get; set; } = 2000;
        public double LanCanCaoMin { get; set; } = 900;
        /// <summary>Khe hở thông thuỷ lớn nhất giữa hai thanh lan can, mm.</summary>
        public double KheHoMax { get; set; } = 100;
        public string Nguon { get; set; } = "";
    }

    public sealed class MacDinhThang
    {
        public double RongVeVanPhong { get; set; } = 1200;
        public double RongVeThep { get; set; } = 900;
        public double RongVeDocDung { get; set; } = 700;
        public double GiengBtct { get; set; } = 100;
        public double GiengThep { get; set; } = 200;
        /// <summary>Chiều sâu chiếu nghỉ nhỏ nhất (lấy max với bề rộng vế), mm.</summary>
        public double SauChieuNghiMin { get; set; } = 1200;
        public double SauChieuToi { get; set; } = 1200;
        public double DaySanVanPhong { get; set; } = 120;
        public double DaySanThep { get; set; } = 200;
        public double BanKinhTrongXoan { get; set; } = 150;
        public double BanKinhNgoaiXoan { get; set; } = 1100;
        /// <summary>Đường đi trên thang xoắn cách mép trong, tỷ lệ bề rộng vế.</summary>
        public double TyLeDuongDiXoan { get; set; } = 0.5;
        public LanCanMacDinh LanCanVanPhong { get; set; } = new();
        /// <summary>Lan can thanh ngang theo bản vẽ mẫu (xem LanCanThanhNgang): thang thép và thang thoát nạn trong xưởng.</summary>
        public LanCanMacDinh LanCanThep { get; set; } = new() { Kieu = KieuLanCan.ThanhNgang, Cao = 1100, KhoangCach = 206, CoThanh = 16, VatLieu = "Trụ ống thép D50, thanh ngang thép tròn D16, sơn 1 lớp chống gỉ + 2 lớp màu", TayVin = "Ống thép D50" };
    }

    public sealed class LanCanMacDinh
    {
        public KieuLanCan Kieu { get; set; } = KieuLanCan.ThanhDung;
        public double Cao { get; set; } = 900;
        public double KhoangCach { get; set; } = 110;
        public double CoThanh { get; set; } = 14;
        public string VatLieu { get; set; } = "Thanh đứng thép hộp 14×14, sơn tĩnh điện";
        public string TayVin { get; set; } = "Gỗ tự nhiên 60×80";
    }

    /// <summary>Tiết diện sơ bộ theo kinh nghiệm (mốc 8 thay bằng tiết diện tính).</summary>
    public sealed class TietDienThangSoBo
    {
        /// <summary>Bản thang BTCT: h = nhịp nghiêng / HeSoBanThang, làm tròn lên 10 mm, không nhỏ hơn DayBanThangMin.</summary>
        public double HeSoBanThang { get; set; } = 30;
        public double DayBanThangMin { get; set; } = 100;
        /// <summary>Dầm chiếu nghỉ BTCT: h = nhịp / HeSoDam, làm tròn lên 50 mm, không nhỏ hơn DamCaoMin; bề rộng DamRong.</summary>
        public double HeSoDam { get; set; } = 12;
        public double DamCaoMin { get; set; } = 300;
        public double DamRong { get; set; } = 200;
        public TietDien LimongThepBan { get; set; } = new() { Ten = "C200×76×5,2", H = 200, B = 76 };
        public TietDien XuongCa { get; set; } = new() { Ten = "Hộp 200×100×6", H = 200, B = 100 };
        public TietDien LimongDocDung { get; set; } = new() { Ten = "PL 180×10", H = 180, B = 10 };
        public TietDien DamChieuNghiThep { get; set; } = new() { Ten = "C200×76×5,2", H = 200, B = 76 };
        public TietDien CotChongThep { get; set; } = new() { Ten = "Hộp 100×100×4", H = 100, B = 100 };
        public double DayBacThep { get; set; } = 4.5;
        public string Nguon { get; set; } = "Sơ bộ theo kinh nghiệm (cấu hình); mốc 8 thay bằng tiết diện tính.";
    }
}
