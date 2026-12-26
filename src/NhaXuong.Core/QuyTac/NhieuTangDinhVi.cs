using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Giá trị mặc định cho xưởng nhiều tầng, kèm nguồn. Là giá trị cấu hình để bắt đầu: kỹ sư đối chiếu tiêu chuẩn hiện hành.</summary>
    public static class QuyTacNhieuTang
    {
        public const double ChieuCaoTang = 6000;
        public const double HoatTaiSan = 5.0;
        public const string NguonHoatTaiSan = "TCVN 2737:2023 Bảng 4 – nhà sản xuất: lấy theo công nghệ, không nhỏ hơn giá trị bảng; 5,0 kN/m² là giá trị cấu hình mặc định cho xưởng nhẹ/trung bình, phải thay bằng tải dây chuyền thực";
        public const double DaySan = 150;
        public const double BuocDamPhu = 3000;
        public const double TinhTaiHoanThien = 1.5;
        public const string NguonHoanThien = "lớp hoàn thiện sàn công nghiệp (vữa/epoxy 50 mm ≈ 1,1 kN/m²) + trần, ống kỹ thuật treo 0,4 kN/m² – cấu hình";
        /// <summary>Tiết diện sơ bộ dầm sàn: thép h = L/18 (dầm chính), L/22 (dầm phụ); BTCT h = L/12, L/16.</summary>
        public const double DamChinhThepTyLe = 18, DamPhuThepTyLe = 22, DamChinhBtctTyLe = 12, DamPhuBtctTyLe = 16;
        public const string NguonTietDienDam = "sơ bộ theo kinh nghiệm: dầm thép h = L/18 (chính), L/22 (phụ); dầm BTCT h = L/12 (chính), L/16 (phụ)";
        /// <summary>
        /// Tiết diện dầm sàn (h, b) dùng chung cho kiến trúc và kết cấu: khai báo/đã tính (kb) nếu có, ngược lại sơ bộ theo nhịp
        /// lớn nhất (dầm chính) và bước cột lớn nhất (dầm phụ).
        /// </summary>
        public static (double H1, double B1, double H2, double B2) TietDienDamSan(bool thep, double lChinh, double lPhu, MoHinh.SanXuongKetCauKhaiBao? kb)
        {
            double h1, b1, h2, b2;
            if (thep)
            {
                // Như DungKetCau.ThepI: h, b khai báo thay cho sơ bộ; b sơ bộ khi chỉ khai báo h.
                h1 = Math.Max(500, Tron(lChinh / DamChinhThepTyLe, 50)); b1 = Math.Max(200, Tron(h1 / 3.5, 50));
                h2 = Math.Max(250, Tron(lPhu / DamPhuThepTyLe, 50)); b2 = Math.Max(150, Tron(h2 / 2.5, 25));
                if (kb?.DamChinh is { H: > 0 } c) { h1 = c.H; if (c.B > 0) b1 = c.B; }
                if (kb?.DamPhu is { H: > 0 } d) { h2 = d.H; if (d.B > 0) b2 = d.B; }
            }
            else
            {
                h1 = kb?.DamChinh?.H > 0 ? kb.DamChinh.H : Math.Max(500, Tron(lChinh / DamChinhBtctTyLe, 50));
                h2 = kb?.DamPhu?.H > 0 ? kb.DamPhu.H : Math.Max(350, Tron(lPhu / DamPhuBtctTyLe, 50));
                b1 = kb?.DamChinh?.B > 0 ? kb.DamChinh.B : Math.Max(300, Tron(h1 / 2.5, 50));
                b2 = kb?.DamPhu?.B > 0 ? kb.DamPhu.B : Math.Max(220, Tron(h2 / 2.5, 10));
            }
            return (h1, b1, h2, b2);
            static double Tron(double v, double buoc) => Math.Ceiling(v / buoc - 1e-9) * buoc;
        }

        public const double VongDamChinh = 400, VongDamPhu = 250;
        public const string NguonVong = "TCVN 5575:2024 – giới hạn độ võng dầm sàn: dầm chính L/400, dầm phụ L/250 (cấu hình)";

        // ── Dốc xe (cầu dẫn) ──
        public const double RongLanXe = 4000;
        public const double DoDoc = 10;
        public const double DoDocToiDa = 15;
        public const double RongLanXeToiThieu = 3500;
        public const double DaiSanTang = 15000;
        public const double KheVoiNha = 1000;
        public const double GoChan = 300;
        public const double HoatTaiDoc = 10.0;
        public const double DayBanDoc = 250;
        public const string NguonDoc = "QCVN 13:2018/BXD (gara ô tô): dốc thẳng ≤ 18 %, làn xe một chiều ≥ 3,5 m; xe tải hàng nặng lấy thiết kế ≤ 10 % và giới hạn cảnh báo 15 % (giá trị cấu hình, kỹ sư đối chiếu loại xe và QCVN 13 hiện hành)";
        public const string NguonHoatTaiDoc = "Hoạt tải dốc xe tải quy đổi phân bố 10 kN/m² (cấu hình, tương đương xe ≤ 10 T; kiểm tra lại với tải trục xe thực theo TCVN 2737:2023 / TCVN 11823)";

        // ── Thang thoát nạn ──
        public const double RongVeThang = 1500;
        /// <summary>Theo thang bộ của bản vẽ mẫu xưởng: giếng thang 300, chiếu tới sâu 2100, vách gạch 220.</summary>
        public const double GiengThang = 300, SauChieuToi = 2100, DayVachThang = 220;
        /// <summary>Phần bước cột chừa cho hai nửa cột khi tính bước đủ chứa buồng thang; nhà chỉ có vài bước thì thang phải nằm ở ô đầu nhà,
        /// cộng thêm phần trục biên và cột góc lùi vào.</summary>
        public const double ChuaCotOThang = 450, ChuaThemODauNha = 250;
        /// <summary>Bước cột lớn nhất được tự chọn khi nới bước cho lọt buồng thang.</summary>
        public const double BuocCotToiDaTuNoi = 12000;
        /// <summary>Cửa sổ buồng thang trên tường bao, cạnh cửa ra ngoài (theo ảnh mẫu buồng thang tầng 1): rộng, cách mép cửa.</summary>
        public const double RongCuaSoThang = 2000, CachCuaSoThang = 900;
        /// <summary>Nhãn giới hạn chịu lửa của cửa từ sàn vào buồng thang (theo ảnh mẫu và yêu cầu của người dùng).</summary>
        public const string ChiuLuaCuaThang = "EI60";
        /// <summary>Diện tích kính lấy sáng tối thiểu trên tường ngoài buồng thang, m² mỗi tầng; phần kính trong lỗ cửa sổ tính 80 %.</summary>
        public const double KinhBuongThangToiThieu = 1.2, TyLeKinhCuaSo = 0.8;
        public const string NguonKinhThang = "QCVN 06:2022/BXD, buồng thang có chiếu sáng tự nhiên";
        public const string NguonThang = "QCVN 06:2022/BXD: mỗi tầng ≥ 2 lối ra thoát nạn; thang bộ thoát nạn trong buồng thang kín, bề rộng vế ≥ 1,2 m (nhà sản xuất > 200 người/tầng lấy 1,35 m – cấu hình); khoảng cách thoát nạn theo Bảng G.3, số thang theo bề rộng Bảng G.8 và 3.2.8 (ra_soat_tieu_chuan.json)";
        /// <summary>Khoảng cách thoát nạn mặc định khi không tra được bảng (hạng C, bậc chịu lửa II, ≥ 3 tầng), m.</summary>
        public const string GiangCot = "2L75x6";
        public const double KhoangCachThoatNanMacDinh = 75;
        /// <summary>Hệ số quy đổi đường đi thực / đường thẳng khi ước lượng (đi vòng thiết bị), dùng khi xếp thang.</summary>
        public const double HeSoDuongDi = 1.0;
        public const double ThangMayRong = 3000, ThangMayDai = 3500;
    }

    /// <summary>Một sàn tầng xưởng (tầng 2…n): cao độ mặt sàn, phạm vi (mép ngoài sàn theo trục biên) và các lỗ sàn (buồng thang, thang máy).</summary>
    public sealed class SanTangDinhVi
    {
        public int Tang { get; set; }
        public double Z { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public List<(double X0, double Y0, double X1, double Y1, string Ten)> Lo { get; set; } = new();
        public double DienTich => ((X1 - X0) * (Y1 - Y0) - Lo.Sum(l => (l.X1 - l.X0) * (l.Y1 - l.Y0))) / 1e6;
    }

    /// <summary>Một đoạn dốc xe: thẳng theo X từ X0 đến X1, cao độ mặt Z0 → Z1. Đoạn bằng (Z0 = Z1) là sân đỗ trước cửa tầng.</summary>
    public sealed class DoanDocDinhVi
    {
        public double X0 { get; set; }
        public double X1 { get; set; }
        public double Z0 { get; set; }
        public double Z1 { get; set; }
        /// <summary>Tầng của sân đỗ (0 nếu là đoạn dốc).</summary>
        public int TangSan { get; set; }
        public bool LaSan => TangSan > 0;
        public double ChieuDai => Math.Abs(X1 - X0);
        public double DoDoc => ChieuDai < 1 ? 0 : Math.Abs(Z1 - Z0) / ChieuDai * 100;
        public double ZTai(double x) => ChieuDai < 1 ? Z0 : Z0 + (Z1 - Z0) * (x - X0) / (X1 - X0);
    }

    /// <summary>Dốc xe (cầu dẫn) chạy dọc mặt nhà ngoài trục biên, lên các tầng; kết cấu BTCT độc lập (khe với nhà).</summary>
    public sealed class DocXeDinhVi
    {
        /// <summary>Trục biên dọc nhà mà dốc chạy song song.</summary>
        public string Truc { get; set; } = "";
        /// <summary>Dải mặt bằng (theo Y) của bản dốc, mép trong (sát nhà) và mép ngoài.</summary>
        public double YTrong { get; set; }
        public double YNgoai { get; set; }
        public double Y0 => Math.Min(YTrong, YNgoai);
        public double Y1 => Math.Max(YTrong, YNgoai);
        /// <summary>Bề rộng phần xe chạy (thông thuỷ), mm; bề rộng bản = làn + 2 gờ chắn.</summary>
        public double RongLanXe { get; set; }
        public double GoChan { get; set; }
        public double DoDoc { get; set; }
        public double DayBan { get; set; }
        public double HoatTai { get; set; }
        public List<DoanDocDinhVi> Doan { get; set; } = new();
        /// <summary>Hoành độ các khung đỡ bản dốc (mỗi khung 2 cột + dầm ngang).</summary>
        public List<double> KhungDo { get; set; } = new();
        public double XDau => Doan.Min(d => Math.Min(d.X0, d.X1));
        public double XCuoi => Doan.Max(d => Math.Max(d.X0, d.X1));
        public double ZTai(double x)
        {
            var d = Doan.FirstOrDefault(d => x >= Math.Min(d.X0, d.X1) - 1e-6 && x <= Math.Max(d.X0, d.X1) + 1e-6);
            return d == null ? 0 : d.ZTai(x);
        }
        public string NguonGioiHan { get; set; } = "";
        public List<(bool Dat, string NoiDung)> KiemTra { get; set; } = new();
    }

    /// <summary>Buồng thang thoát nạn / buồng thang máy hàng: hộp mặt bằng chạy suốt các tầng, có vách bao và cửa mỗi tầng.</summary>
    public sealed class BuongThangDinhVi
    {
        /// <summary>Trục ngang đầu ô có buồng thang.</summary>
        public string TrucDau { get; set; } = "";
        public string Ma { get; set; } = "";
        public bool LaThangMay { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public string ViTri { get; set; } = "";
    }

    /// <summary>Kết quả bố trí xưởng nhiều tầng (phần kiến trúc).</summary>
    public sealed class NhieuTangDinhVi
    {
        public int SoTang { get; set; }
        public List<SanTangDinhVi> San { get; set; } = new();
        public DocXeDinhVi? DocXe { get; set; }
        public List<BuongThangDinhVi> Buong { get; set; } = new();
        public double HoatTaiSan { get; set; }
        public string NguonHoatTaiSan { get; set; } = "";
        public double DaySan { get; set; }
        /// <summary>Dầm sàn (b × h, mm) cho bản vẽ kiến trúc: lấy tiết diện kết cấu khai báo/đã tính (ketCau.sanXuong), không có thì sơ bộ như phần kết cấu.</summary>
        public double DamChinhH { get; set; }
        public double DamChinhB { get; set; }
        public double DamPhuH { get; set; }
        public double DamPhuB { get; set; }
        public string NguonDam { get; set; } = "";
        /// <summary>Toạ độ Y các dầm phụ dọc nhà (mọi trục dọc + chia đều trong nhịp).</summary>
        public List<double> YDamPhu { get; set; } = new();
        /// <summary>Khoảng cách tối thiểu giữa hai lối ra xa nhau nhất của một tầng (QCVN 06:2022, 3.2.8), mm.</summary>
        public double CachHaiLoiRa { get; set; }
        /// <summary>Khoảng cách thoát nạn giới hạn (m) và lớn nhất đo được mỗi tầng.</summary>
        public double KhoangCachGioiHan { get; set; }
        public string CanCuKhoangCach { get; set; } = "";
        public List<(int Tang, double DoDuoc)> KhoangCachThoatNan { get; set; } = new();
        /// <summary>Cao độ mặt sàn tầng t (1 = nền).</summary>
        public double ZTang(int t) => t <= 1 ? 0 : San.First(s => s.Tang == t).Z;
    }
}
