using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Tên đất dùng khi tính nền và cọc.</summary>
    public enum LoaiDat { DatLap, BunSet, Set, SetPha, CatPha, CatBui, CatMin, CatTrung, CatTho, CuoiSoi, Da }

    /// <summary>Nền đất tại công trình (ketCau.diaChat). Có danh sách lớp đất thì phần mềm tự tính sức chịu tải nền, chọn móng nông hay cọc và sức chịu tải cọc.</summary>
    public sealed class DiaChatKhaiBao
    {
        /// <summary>Sức chịu tải tính toán của nền R tại đáy móng, kPa (kN/m²). Nhập tay thì dùng số này; trống thì tính từ các lớp đất.</summary>
        public double? SucChiuTai { get; set; }
        /// <summary>Chiều sâu chôn móng (đáy móng so với ±0.000), mm.</summary>
        public double? ChieuSauChonMong { get; set; }
        public string MoTa { get; set; } = "";
        /// <summary>Nguồn số liệu: tên tệp báo cáo khảo sát hoặc nguồn của nền đất mẫu.</summary>
        public string? Nguon { get; set; }
        /// <summary>true: nền đất mẫu của khu vực, chỉ dùng thiết kế sơ bộ, chưa phải khảo sát tại công trình.</summary>
        public bool? LaMau { get; set; }
        /// <summary>Độ sâu mực nước ngầm tính từ miệng hố khoan, mm.</summary>
        public double? MucNuocNgam { get; set; }
        /// <summary>Cao độ miệng hố khoan so với ±0.000 của nhà, mm (thấp hơn nền nhà thì âm). Trống = 0.</summary>
        public double? CaoDoMiengHo { get; set; }
        /// <summary>Các lớp đất từ trên xuống.</summary>
        public List<LopDatKhaiBao>? Lop { get; set; }
    }

    /// <summary>Một lớp đất của báo cáo khảo sát. Ô trống nghĩa là báo cáo không có hoặc phần mềm không đọc chắc được.</summary>
    public sealed class LopDatKhaiBao
    {
        /// <summary>Số hiệu lớp trong báo cáo (1, 2a, TK1…).</summary>
        public string Ma { get; set; } = "";
        public LoaiDat Loai { get; set; } = LoaiDat.SetPha;
        /// <summary>Tên và trạng thái như trong báo cáo.</summary>
        public string MoTa { get; set; } = "";
        /// <summary>Độ sâu đáy lớp tính từ miệng hố khoan, mm.</summary>
        public double? DayLop { get; set; }
        /// <summary>Chỉ số SPT trung bình N30 (búa).</summary>
        public double? N { get; set; }
        /// <summary>Trọng lượng riêng tự nhiên, kN/m³.</summary>
        public double? Gamma { get; set; }
        /// <summary>Hệ số rỗng e.</summary>
        public double? HeSoRong { get; set; }
        /// <summary>Độ sệt IL (B).</summary>
        public double? DoSet { get; set; }
        /// <summary>Lực dính c, kPa.</summary>
        public double? LucDinh { get; set; }
        /// <summary>Góc ma sát trong φ, độ (số thập phân).</summary>
        public double? GocMaSat { get; set; }
        /// <summary>Mô đun tổng biến dạng E0, MPa.</summary>
        public double? E0 { get; set; }
        /// <summary>Sức chịu tải quy ước R0 ghi trong báo cáo, kPa.</summary>
        public double? R0 { get; set; }
    }
}
