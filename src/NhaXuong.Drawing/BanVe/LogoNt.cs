namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Logo chữ NT của anh Toản: hai mảnh đặc, gốc góc dưới trái, chiều cao 1.</summary>
    public static class LogoNt
    {
        /// <summary>Bề rộng / chiều cao.</summary>
        public const double TyLe = 1.89;

        public static readonly (double X, double Y)[][] Manh =
        {
            new[] { (0.0, 0.0), (0.22, 0.0), (0.22, 0.62), (0.68, 0.0), (0.9, 0.0), (0.9, 1.0), (0.68, 1.0), (0.68, 0.38), (0.22, 1.0), (0.0, 1.0) },
            new[] { (1.04, 1.0), (1.04, 0.78), (1.355, 0.78), (1.355, 0.0), (1.575, 0.0), (1.575, 0.78), (1.89, 0.78), (1.89, 1.0) },
        };
    }
}
