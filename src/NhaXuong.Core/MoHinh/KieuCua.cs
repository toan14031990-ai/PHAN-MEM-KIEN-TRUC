namespace NhaXuong.Core.MoHinh
{
    public enum SoCanhCua { MotCanh, HaiCanh }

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
    }
}
