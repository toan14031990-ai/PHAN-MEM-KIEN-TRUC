using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Vật liệu sàn tầng xưởng: bản BTCT đổ tại chỗ trên dầm (thép hoặc BTCT), hoặc sàn liên hợp tôn sàn (deck) + BTCT trên dầm thép.</summary>
    public enum LoaiSanXuong { BtctDoTaiCho, SanLienHopDeck }

    /// <summary>Mặt nhà đặt dốc xe: trục biên dọc nhà đầu (A) hoặc cuối.</summary>
    public enum MatDocXe { TrucDau, TrucCuoi }

    /// <summary>
    /// Xưởng sản xuất nhiều tầng (schema 1.5): toàn bộ mặt bằng xưởng có sàn tầng 2…n, mái khung thép/BTCT trên tầng trên cùng.
    /// Cột khung chạy suốt từ móng lên mái; mỗi khung ngang có dầm sàn chính theo phương ngang nhà tại mỗi cao độ sàn,
    /// giữa các khung có dầm phụ dọc nhà. Ô bỏ trống lấy mặc định ghi trong <see cref="QuyTac.QuyTacNhieuTang"/>.
    /// Cầu trục (nếu có) chạy ở tầng trên cùng.
    /// </summary>
    public sealed class NhieuTangKhaiBao
    {
        /// <summary>Số tầng (≥ 2). Tầng 1 là nền; sàn tầng 2…n.</summary>
        public int SoTang { get; set; } = 3;
        /// <summary>Chiều cao từng tầng (mặt sàn đến mặt sàn), mm. Một phần tử thì dùng chung cho tầng 1…n−1. Tầng trên cùng cao tới đỉnh cột (khoiNha.caoDoDinhCot).</summary>
        public List<double> ChieuCaoTang { get; set; } = new() { 6000 };
        /// <summary>Hoạt tải sàn tiêu chuẩn, kN/m² (theo công năng dây chuyền). Bỏ trống: mặc định cấu hình.</summary>
        public double? HoatTaiSan { get; set; }
        /// <summary>Tải thiết bị / tường ngăn quy đổi thêm trên sàn (tĩnh tải), kN/m².</summary>
        public double? TinhTaiThem { get; set; }
        public LoaiSanXuong LoaiSan { get; set; } = LoaiSanXuong.BtctDoTaiCho;
        /// <summary>Chiều dày bản sàn, mm.</summary>
        public double? DaySan { get; set; }
        /// <summary>Khoảng cách các dầm phụ dọc nhà (nhịp bản sàn), mm.</summary>
        public double? BuocDamPhu { get; set; }
        /// <summary>Dầm sàn chính liên kết cứng với cột khung (khung nhiều tầng chịu tải ngang). false: gác khớp.</summary>
        public bool? DamLienKetCung { get; set; }
        /// <summary>Lối lên tầng: dốc xe (cầu dẫn) ngoài nhà và thang bộ thoát nạn.</summary>
        public LoiLenCaoKhaiBao? LoiLenCao { get; set; }

        public double CaoTang(int tang) => ChieuCaoTang.Count == 0 ? 6000 : ChieuCaoTang.Count == 1 ? ChieuCaoTang[0] : ChieuCaoTang[System.Math.Min(tang - 1, ChieuCaoTang.Count - 1)];
        /// <summary>Cao độ mặt sàn tầng t (t = 1 là nền ±0.000), mm.</summary>
        public double CaoDoSan(int tang) { double z = 0; for (int i = 1; i < tang; i++) z += CaoTang(i); return z; }
    }

    /// <summary>Lối lên cao: dốc xe ô tô / xe nâng lên các tầng và thang bộ thoát nạn. Bỏ trống: tự bố trí theo QCVN 06:2022 và QCVN 13:2018.</summary>
    public sealed class LoiLenCaoKhaiBao
    {
        /// <summary>Có dốc xe (cầu dẫn) lên tầng. Bỏ trống: có.</summary>
        public bool? DocXe { get; set; }
        public MatDocXe MatDocXe { get; set; } = MatDocXe.TrucDau;
        /// <summary>Dốc lên đến tầng nào (mặc định tầng trên cùng có sàn).</summary>
        public int? DenTang { get; set; }
        /// <summary>Bề rộng phần xe chạy (thông thuỷ giữa hai gờ chắn), mm.</summary>
        public double? RongLanXe { get; set; }
        /// <summary>Độ dốc thiết kế, %.</summary>
        public double? DoDoc { get; set; }
        /// <summary>Chiều dài sân đỗ / chiếu nghỉ bằng trước cửa mỗi tầng (dọc nhà), mm.</summary>
        public double? DaiSanTang { get; set; }
        /// <summary>Hoạt tải trên dốc, kN/m² (xe tải; bỏ trống theo cấu hình).</summary>
        public double? HoatTaiDoc { get; set; }
        /// <summary>Hoành độ (dọc nhà) chân dốc, mm. Bỏ trống: tự đặt từ đầu hồi trục 1.</summary>
        public double? XChanDoc { get; set; }
        /// <summary>Số thang bộ thoát nạn. Bỏ trống: tự tính theo khoảng cách thoát nạn QCVN 06:2022 (tối thiểu 2).</summary>
        public int? SoThangThoatNan { get; set; }
        /// <summary>Bề rộng vế thang thoát nạn, mm.</summary>
        public double? RongVeThang { get; set; }
        /// <summary>Hạng nguy hiểm cháy nổ của gian sản xuất (A, B, C, D, E) – để tra khoảng cách thoát nạn. Bỏ trống: raSoat / C.</summary>
        public string? HangNguyHiemChay { get; set; }
        /// <summary>Thang máy chở hàng: số buồng thang (để trống lỗ sàn, đặt ở đầu sân đỗ dốc xe). Bỏ trống: 1.</summary>
        public int? SoThangMayHang { get; set; }
    }
}
