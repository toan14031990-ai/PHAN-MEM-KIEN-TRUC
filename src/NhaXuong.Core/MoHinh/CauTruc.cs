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
