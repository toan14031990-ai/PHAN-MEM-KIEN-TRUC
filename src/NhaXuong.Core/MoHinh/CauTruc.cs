namespace NhaXuong.Core.MoHinh
{
    /// <summary>Chế độ làm việc của cầu trục.</summary>
    public enum CheDoLamViec { Nhe, TrungBinh, Nang, RatNang }

    public sealed class CauTruc
    {
        /// <summary>Thứ tự nhịp đặt cầu trục, đếm từ 1.</summary>
        public int Nhip { get; set; } = 1;
        public int SoLuong { get; set; } = 1;
        /// <summary>Sức nâng, tấn.</summary>
        public double SucNang { get; set; }
        /// <summary>Nhịp cầu trục Lk (tim ray đến tim ray), mm.</summary>
        public double NhipCauTruc { get; set; }
        public CheDoLamViec CheDoLamViec { get; set; } = CheDoLamViec.TrungBinh;
        /// <summary>Cao độ đỉnh ray, mm.</summary>
        public double CaoDoDinhRay { get; set; }
        /// <summary>Khoảng cách từ trục định vị đến tim ray (λ), mm.</summary>
        public double TimRayDenTruc { get; set; } = 750;
        public VaiCot VaiCot { get; set; } = new();
        public DamCauTruc DamCauTruc { get; set; } = new();
        /// <summary>Chiều cao cầu trục Hk từ đỉnh ray đến điểm cao nhất, mm. Bỏ trống thì tra bảng cấu hình theo sức nâng.</summary>
        public double? ChieuCaoGabarit { get; set; }
        /// <summary>Phần cầu trục vượt ra ngoài tim ray về phía cột (B1), mm. Bỏ trống thì tra bảng cấu hình.</summary>
        public double? B1 { get; set; }
        /// <summary>Đường chạy cầu trục từ trục ngang này (dầm cầu trục, ray bắt đầu tại đây, có chặn cuối ray). Bỏ trống: từ trục hồi đầu,
        /// trừ khi khối văn phòng ở đầu hồi cao hơn đường chạy thì phần mềm tự cho ray dừng trước văn phòng.</summary>
        public string? TuTrucNgang { get; set; }
        /// <summary>Đường chạy cầu trục đến trục ngang này. Bỏ trống: đến trục hồi cuối (hoặc dừng trước văn phòng như trên).</summary>
        public string? DenTrucNgang { get; set; }
    }

    public sealed class VaiCot
    {
        public double ChieuCao { get; set; } = 400;
        public double ChieuDaiConson { get; set; } = 500;
    }

    public sealed class DamCauTruc
    {
        public double ChieuCao { get; set; } = 500;
        public double BeRongCanh { get; set; } = 250;
    }
}
