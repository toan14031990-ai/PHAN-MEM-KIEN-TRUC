using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>
    /// Các chỗ người dùng sửa tay trên bản vẽ CAD rồi nhập ngược lại (lệnh dongbo). Áp lên kết quả tự bố trí, nên phần không sửa vẫn
    /// tự chạy theo thông số. Toạ độ mm, gốc tại giao trục 1-A.
    /// </summary>
    public sealed class SuaTayKhaiBao
    {
        public List<SuaCuaKhaiBao> Cua { get; set; } = new();
        public List<SuaCotKhaiBao> Cot { get; set; } = new();
        /// <summary>Trục ngang đầu ô đặt thang thoát nạn TN1, TN2…: giữ thang ở ô đang có trên bản vẽ khi kéo trục làm phần mềm muốn chuyển ô. Trống = tự chọn.</summary>
        public List<string> OThang { get; set; } = new();
        public List<SuaBuongThangKhaiBao> BuongThang { get; set; } = new();
    }

    /// <summary>Có <see cref="Goc"/> và <see cref="Moi"/>: sửa; chỉ có Goc: xoá; chỉ có Moi: thêm.</summary>
    public sealed class SuaCuaKhaiBao
    {
        public CuaSuaTay? Goc { get; set; }
        public CuaSuaTay? Moi { get; set; }
    }

    /// <summary>Một cửa theo toạ độ tim cửa trên mặt bằng.</summary>
    public sealed class CuaSuaTay : ICuaGhiRieng
    {
        public LoaiCua Loai { get; set; }
        public int Tang { get; set; } = 1;
        public double X { get; set; }
        public double Y { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        /// <summary>Cao độ bậu so với mặt sàn của tầng.</summary>
        public double Bau { get; set; }
        public HuongMoCua HuongMo { get; set; }
        public BanLeCua BanLe { get; set; }
        public SoCanhCua? SoCanh { get; set; }
        public ChatLieuCua? ChatLieu { get; set; }
        public string? VatLieu { get; set; }
        public SoOKinh? SoO { get; set; }
        /// <summary>Đã xóa trên khung xem, còn giữ để lấy lại được.</summary>
        public bool Xoa { get; set; }
        double? ICuaGhiRieng.BauCua { get => Bau; set => Bau = value ?? 0; }
    }

    /// <summary>Đoạn dời vách buồng thang thoát nạn so với chỗ phần mềm tự đặt, mm theo chiều dương của trục toạ độ; thang bên trong thay đổi theo.</summary>
    public sealed class SuaBuongThangKhaiBao
    {
        /// <summary>TN1, TN2…</summary>
        public string Ma { get; set; } = "";
        /// <summary>Vách đầu phía trục 1 (VT-…-1) và phía trục cuối (VT-…-2), dời theo phương dọc nhà.</summary>
        public double Vach1 { get; set; }
        public double Vach2 { get; set; }
        /// <summary>Vách trong có cửa (VT-…-3), dời theo phương ngang nhà.</summary>
        public double Vach3 { get; set; }
    }

    /// <summary>Có Goc và Moi: dời cột; chỉ có Goc: xoá; chỉ có Moi: thêm cột cùng loại với cột gần nhất.</summary>
    public sealed class SuaCotKhaiBao
    {
        public ToaDoKhaiBao? Goc { get; set; }
        public ToaDoKhaiBao? Moi { get; set; }
    }
}
