namespace NhaXuong.Core.MoHinh
{
    public enum SoCanhCua { MotCanh, HaiCanh }

    /// <summary>Số ô kính chia đều theo bề ngang cửa sổ.</summary>
    public enum SoOKinh { HaiO = 2, BaO = 3, BonO = 4 }

    /// <summary>Vật liệu cánh cửa đi chọn sẵn; câu ghi trên bản vẽ, thống kê, dự toán sinh từ đây.</summary>
    public enum ChatLieuCua { NhomKinh, KinhCuongLuc, Thep, ThepChongChay, Go, NhuaLoiThep }

    /// <summary>Mẫu của cửa đi: ngoài kích thước, block còn có số cánh, vật liệu, chiều mở, bên bản lề. Ô trống = phần mềm tự chọn.
    /// Vật liệu dùng cho mọi cửa đi thường; số cánh dùng cho cửa thoát của xưởng và cửa buồng thang; chiều mở, bản lề chỉ dùng cho cửa thoát của xưởng.</summary>
    public sealed class MauCuaDi : MotMauCua
    {
        public SoCanhCua? SoCanh { get; set; }
        public ChatLieuCua? ChatLieu { get; set; }
        public HuongMoCua? HuongMo { get; set; }
        public BanLeCua? BanLe { get; set; }
    }

    /// <summary>Mẫu của cửa sổ: thêm số ô kính. Trống = phần mềm tự chia ô theo kích thước cửa.</summary>
    public sealed class MauCuaSo : MotMauCua
    {
        public SoOKinh? SoO { get; set; }
    }

    /// <summary>Phần chung của các chỗ ghi một cửa riêng (khai báo, sửa tay, cửa thêm trên khung xem), để sửa cùng một cách.</summary>
    internal interface ICuaGhiRieng
    {
        LoaiCua Loai { get; set; }
        double Rong { get; set; }
        double Cao { get; set; }
        double? BauCua { get; set; }
        HuongMoCua HuongMo { get; set; }
        BanLeCua BanLe { get; set; }
        SoCanhCua? SoCanh { get; set; }
        ChatLieuCua? ChatLieu { get; set; }
        SoOKinh? SoO { get; set; }
        string? VatLieu { get; set; }
        bool Xoa { get; set; }
    }

    /// <summary>Mặt nhà theo thứ tự trục, không theo tên trục, để cửa vẫn đúng mặt khi thêm bớt nhịp, bước.</summary>
    public enum MatNha { DocDau, DocCuoi, HoiDau, HoiCuoi }

    /// <summary>Một cửa người dùng thêm trên mặt bằng, hoặc cửa tự bố trí đã tách ra để đổi loại, dời, đổi cỡ. Vị trí ghi theo trục gần nhất nên đi theo nhà khi đổi kích thước.</summary>
    public sealed class CuaThemKhaiBao : ICuaGhiRieng
    {
        public LoaiCua Loai { get; set; }
        public int Tang { get; set; } = 1;
        /// <summary>Tường bao ở mặt nhà nào; trống là tường, vách trong nhà.</summary>
        public MatNha? Mat { get; set; }
        /// <summary>Tường chạy dọc nhà (theo phương X).</summary>
        public bool Ngang { get; set; }
        /// <summary>Trục ngang mốc và khoảng cách theo phương dọc nhà, mm.</summary>
        public string TrucX { get; set; } = "";
        public double CachX { get; set; }
        /// <summary>Trục dọc mốc và khoảng cách theo phương ngang nhà, mm.</summary>
        public string TrucY { get; set; } = "";
        public double CachY { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public double Bau { get; set; }
        public HuongMoCua HuongMo { get; set; }
        public BanLeCua BanLe { get; set; }
        public SoCanhCua? SoCanh { get; set; }
        public ChatLieuCua? ChatLieu { get; set; }
        public SoOKinh? SoO { get; set; }
        public string? VatLieu { get; set; }
        /// <summary>Khoá của cửa tự bố trí mà cửa này thay chỗ; trống là cửa thêm mới.</summary>
        public string? ThayCho { get; set; }
        /// <summary>Đã xóa trên khung xem, còn giữ để lấy lại được.</summary>
        public bool Xoa { get; set; }
        double? ICuaGhiRieng.BauCua { get => Bau; set => Bau = value ?? 0; }
        internal CuaThemKhaiBao Chep() => (CuaThemKhaiBao)MemberwiseClone();
    }

    /// <summary>Kiểu, kích thước riêng của một cửa đi hoặc cửa cuốn tự bố trí mà người dùng chọn trên khung xem trước. Ô trống = theo mẫu cửa đi chung hoặc phần mềm tự chọn.</summary>
    public sealed class KieuCuaKhaiBao
    {
        /// <summary>Khoá của cửa (<c>CuaDinhVi.Khoa</c>), không đổi khi sửa kích thước nhà hay kéo cửa sang chỗ khác.</summary>
        public string Cua { get; set; } = "";
        /// <summary>Rộng, cao riêng của cửa này, mm.</summary>
        public double? Rong { get; set; }
        public double? Cao { get; set; }
        public SoCanhCua? SoCanh { get; set; }
        public ChatLieuCua? ChatLieu { get; set; }
        public HuongMoCua? HuongMo { get; set; }
        public BanLeCua? BanLe { get; set; }
        /// <summary>Số ô kính riêng của một cửa sổ tự bố trí (khoá là <c>CuaDinhVi.KhoaRieng</c>).</summary>
        public SoOKinh? SoO { get; set; }
    }
}
