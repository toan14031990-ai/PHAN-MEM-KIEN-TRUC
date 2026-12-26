using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    public enum LoaiKhung { ThepTienChe, Btct }

    /// <summary>Cột của khung thép: chữ I tổ hợp hàn từ thép tấm, thép hình H cán nóng có sẵn, hoặc cột biên vát (chân hẹp, đầu cao).</summary>
    public enum KieuCotThep { ToHop, HCanNong, Vat }

    /// <summary>Cách thi công khung BTCT, ảnh hưởng giới hạn khe nhiệt độ.</summary>
    public enum PhuongPhapThiCong { LapGhep, ToanKhoi }

    /// <summary>Điều kiện nhiệt của nhà, ảnh hưởng giới hạn khe nhiệt độ.</summary>
    public enum MoiTruongNhiet { KhongSuoi, CoSuoi, HoNgoaiTroi }

    public enum PhuongTruc { Ngang, Doc }

    /// <summary>Khối nhà xưởng chính.</summary>
    public sealed class KhoiNha
    {
        public LoaiKhung LoaiKhung { get; set; } = LoaiKhung.ThepTienChe;
        /// <summary>Kiểu cột (biên, giữa, hồi) của khung thép; khung BTCT không dùng.</summary>
        public KieuCotThep KieuCotThep { get; set; } = KieuCotThep.ToHop;
        public PhuongPhapThiCong PhuongPhapThiCong { get; set; } = PhuongPhapThiCong.LapGhep;
        public MoiTruongNhiet MoiTruongNhiet { get; set; } = MoiTruongNhiet.KhongSuoi;

        /// <summary>Danh sách nhịp theo phương ngang nhà (giữa các trục dọc A, B, C…), mm.</summary>
        public List<double> Nhip { get; set; } = new();

        /// <summary>Chiều rộng nhà (trục A → trục cuối), mm. Có nhập thì phần mềm tự chia nhịp đều gần <see cref="NhipMongMuon"/>, thay cho danh sách nhịp.</summary>
        public double? ChieuRong { get; set; }
        /// <summary>Nhịp mong muốn khi tự chia chiều rộng, mm. Bỏ trống: khung thép 24 m (nhiều tầng 15 m), khung BTCT 18 m.</summary>
        public double? NhipMongMuon { get; set; }

        /// <summary>Danh sách bước cột theo phương dọc nhà (giữa các trục ngang 1, 2, 3…), mm. Bỏ trống nếu dùng <see cref="ChiaBuoc"/>.</summary>
        public List<double>? BuocCot { get; set; }

        /// <summary>Tự chia bước đều từ tổng chiều dài. Dùng thay cho <see cref="BuocCot"/>.</summary>
        public ChiaBuocTuDong? ChiaBuoc { get; set; }

        /// <summary>Cao độ đỉnh cột so với ±0.000, mm.</summary>
        public double CaoDoDinhCot { get; set; }
        /// <summary>Độ dốc mái, %.</summary>
        public double DoDocMai { get; set; } = 10;
        public bool CuaTroi { get; set; }

        /// <summary>Bước cột hồi lớn nhất mong muốn, mm. Bỏ trống thì lấy theo cấu hình quy tắc.</summary>
        public double? BuocCotHoiToiDa { get; set; }

        public List<TrucPhu> TrucPhu { get; set; } = new();
        public KheNhietKhaiBao KheNhiet { get; set; } = new();
        public BaoChe BaoChe { get; set; } = new();
        /// <summary>Xưởng nhiều tầng (schema 1.5): sàn tầng 2…n trên toàn mặt bằng, dốc xe và thang thoát nạn. null = xưởng một tầng.</summary>
        public NhieuTangKhaiBao? NhieuTang { get; set; }
        public bool LaNhieuTang => NhieuTang != null && NhieuTang.SoTang >= 2;
    }

    public sealed class ChiaBuocTuDong
    {
        public double ChieuDaiTong { get; set; }
        public double BuocMongMuon { get; set; } = 6000;
    }

    /// <summary>Trục phụ đặt sau một trục chính, cách trục đó một khoảng.</summary>
    public sealed class TrucPhu
    {
        public PhuongTruc Phuong { get; set; }
        /// <summary>Tên trục chính đứng trước, ví dụ "1" hoặc "A".</summary>
        public string SauTruc { get; set; } = "";
        public double KhoangCach { get; set; }
    }

    public enum CheDoKheNhiet { TuDong, TheoKhaiBao, Khong }

    public sealed class KheNhietKhaiBao
    {
        public CheDoKheNhiet CheDo { get; set; } = CheDoKheNhiet.TuDong;
        /// <summary>Tên các trục ngang đặt khe nhiệt khi <see cref="CheDo"/> = TheoKhaiBao.</summary>
        public List<string> TaiTruc { get; set; } = new();
        /// <summary>Bề rộng khe (khoảng cách giữa hai cột đôi), mm.</summary>
        public double BeRong { get; set; } = 1000;
    }

    public sealed class BaoChe
    {
        /// <summary>Khoảng cách từ trục biên đến mặt ngoài bao che, mm.</summary>
        public double MepNgoaiDenTruc { get; set; } = 200;
        /// <summary>Chiều dài, chiều rộng nhà nhập theo phủ bì tường: các bước chia đều theo kích thước phủ bì,
        /// trục biên lùi vào trong đúng khoảng mép ngoài bao che đến trục. false = nhập theo tim trục biên.</summary>
        public bool TinhPhuBi { get; set; }
        public string VatLieuTuong { get; set; } = "";
        public string VatLieuMai { get; set; } = "";
    }
}
