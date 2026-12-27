using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Dạng mái. Nhiều nhịp: <see cref="HaiMaiDoc"/> là một nóc chung cho cả nhà; <see cref="NhieuNhipMangXoiGiua"/> là mỗi nhịp hai mái dốc, máng xối giữa các nhịp.</summary>
    public enum DangMai { HaiMaiDoc, MotMaiDoc, NhieuNhipMangXoiGiua, RangCua }

    /// <summary>Đầu mái dọc nhà: vươn ra ngoài tường với máng xối ngoài, hoặc tường chắn mái (sênô) với máng xối trong.</summary>
    public enum KieuDiemMai { VuonMai, Seno }

    public enum LoaiTonMai { SongVuong, SongTron, KlipLok, SeamLock }

    public enum LoaiCachNhiet { Khong, BongThuyTinh, PU, Eps }

    /// <summary>NocGio: nóc gió diềm tôn so le theo bản mẫu công ty (mặc định); CuaTroi: hai dãy lá chớp đứng; ThongGioNoc: mái thông gió nhỏ.</summary>
    public enum LoaiThongGioMai { NocGio, CuaTroi, ThongGioNoc }

    /// <summary>Mái (schema 1.2). Ô bỏ trống lấy theo <c>khoiNha</c> (độ dốc, cửa trời) và cấu hình kiến trúc.</summary>
    public sealed class MaiKhaiBaoKt
    {
        /// <summary>Bỏ trống: một nóc giữa nhà, dốc về hai bên (mọi số nhịp, mọi bề rộng nhịp).</summary>
        public DangMai? Dang { get; set; }
        /// <summary>Độ dốc mái, %. Bỏ trống thì lấy <c>khoiNha.doDocMai</c>.</summary>
        public double? DoDoc { get; set; }
        /// <summary>Mái một dốc / răng cưa: phía thấp ở trục đầu ("Dau", trục A) hay trục cuối ("Cuoi").</summary>
        public string? PhiaThap { get; set; }
        public KieuDiemMai? DiemMai { get; set; }
        /// <summary>Mái vươn ra khỏi mặt ngoài tường dọc nhà, mm.</summary>
        public double? VuonMai { get; set; }
        /// <summary>Mái vươn ra khỏi mặt ngoài tường đầu hồi, mm.</summary>
        public double? VuonMaiHoi { get; set; }
        /// <summary>Chiều cao tường sênô tính từ mặt mái tại mép, mm (khi diemMai = Seno).</summary>
        public double? CaoSeno { get; set; }
        /// <summary>Tường chắn mái: tấm bao che bốn mặt nhà cao vượt mái, máng xối nằm phía trong. Bỏ trống = không có (tệp cũ giữ nguyên); nhà dựng mới mặc định có.</summary>
        public bool? TuongChanMai { get; set; }
        /// <summary>Chiều cao tường chắn tính từ đỉnh cột, mm. Bỏ trống: vừa che kín tôn ở nóc, trong khoảng cấu hình.</summary>
        public double? CaoTuongChanMai { get; set; }
        public TonMaiKhaiBao? Ton { get; set; }
        public CachNhietKhaiBao? CachNhiet { get; set; }
        /// <summary>Lưới thép đỡ lớp cách nhiệt.</summary>
        public bool? Luoi { get; set; }
        /// <summary>Nóc gió / cửa trời / mái thông gió chạy dọc nóc. Có mục này (hoặc khoiNha.cuaTroi = true) là có cửa trời.</summary>
        public CuaTroiKhaiBao? CuaTroi { get; set; }
        public TamLaySangKhaiBao? TamLaySang { get; set; }
    }

    public sealed class TonMaiKhaiBao
    {
        public LoaiTonMai? Loai { get; set; }
        /// <summary>Chiều dày tôn, mm (0,45; 0,47…).</summary>
        public double? Day { get; set; }
        public string? MauSac { get; set; }
        /// <summary>Mã màu ghi chú trên bản vẽ (theo bảng màu nhà sản xuất).</summary>
        public string? MaMau { get; set; }
    }

    public sealed class CachNhietKhaiBao
    {
        public LoaiCachNhiet Loai { get; set; } = LoaiCachNhiet.BongThuyTinh;
        public double Day { get; set; } = 50;
    }

    public sealed class CuaTroiKhaiBao
    {
        public LoaiThongGioMai Loai { get; set; } = LoaiThongGioMai.NocGio;
        /// <summary>Chiều cao phần thông gió (nóc gió: từ mái chính lên mái nóc), mm.</summary>
        public double? Cao { get; set; }
        /// <summary>Bề rộng họng gió / cửa trời (vuông góc nóc), mm.</summary>
        public double? Rong { get; set; }
        /// <summary>Phạm vi chạy dọc nhà theo trục ngang. Bỏ trống = cả chiều dài (nóc gió lùi vào <see cref="CachDauHoi"/> ở hai đầu).</summary>
        public string? TuTruc { get; set; }
        public string? DenTruc { get; set; }
        /// <summary>Nóc gió: khoảng từ trục đầu hồi đến đầu nóc gió, mm; 0 = chạy sát đầu hồi. Đầu nào đã khai trục thì theo trục.</summary>
        public double? CachDauHoi { get; set; }
    }

    public sealed class DoanTrucKhaiBao
    {
        public string TuTruc { get; set; } = "";
        public string DenTruc { get; set; } = "";
    }

    /// <summary>Tấm lấy sáng: theo tỷ lệ % diện tích mái (tự bố trí) hoặc theo các ô bước cột khai báo.</summary>
    public sealed class TamLaySangKhaiBao
    {
        public double? TyLe { get; set; }
        public List<DoanTrucKhaiBao>? ViTri { get; set; }
        /// <summary>Số tấm trong mỗi ô khai báo ở mỗi mặt mái.</summary>
        public int? SoTamMoiO { get; set; }
        /// <summary>Bề rộng một tấm, mm.</summary>
        public double? Rong { get; set; }
        public string? VatLieu { get; set; }
    }

    /// <summary>Máng xối. Bỏ trống thì lấy cấu hình; ống thoát nước tự bố trí theo diện tích mái và khoảng cách cấu hình.</summary>
    public sealed class MangXoiKhaiBao
    {
        public double? Rong { get; set; }
        public double? Sau { get; set; }
        /// <summary>Độ dốc đáy máng, %.</summary>
        public double? DoDoc { get; set; }
        public string? VatLieu { get; set; }
    }

    public sealed class OngThoatNuocKhaiBao
    {
        /// <summary>Đường kính ống, mm.</summary>
        public double? DuongKinh { get; set; }
        public string? VatLieu { get; set; }
        /// <summary>Diện tích mái lớn nhất một ống phục vụ, m².</summary>
        public double? DienTichToiDa { get; set; }
        /// <summary>Khoảng cách lớn nhất giữa hai ống liền nhau trên một máng, mm.</summary>
        public double? KhoangCachToiDa { get; set; }
    }

    /// <summary>Vùng ốp trang trí trên mặt đứng: mặt (trục biên), phạm vi theo trục và cao độ.</summary>
    public sealed class OpTrangTriKhaiBao
    {
        public string Truc { get; set; } = "";
        public string? TuTruc { get; set; }
        public string? DenTruc { get; set; }
        /// <summary>Cao độ chân và đỉnh vùng ốp, mm so với ±0.000.</summary>
        public double TuCao { get; set; }
        public double DenCao { get; set; }
        public string VatLieu { get; set; } = "Tấm ốp alu";
        public string? MaMau { get; set; }
    }
}
