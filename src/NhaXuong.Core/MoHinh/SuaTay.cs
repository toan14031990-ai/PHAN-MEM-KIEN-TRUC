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
    }

    /// <summary>Có <see cref="Goc"/> và <see cref="Moi"/>: sửa; chỉ có Goc: xoá; chỉ có Moi: thêm.</summary>
    public sealed class SuaCuaKhaiBao
    {
        public CuaSuaTay? Goc { get; set; }
        public CuaSuaTay? Moi { get; set; }
    }

    /// <summary>Một cửa theo toạ độ tim cửa trên mặt bằng.</summary>
    public sealed class CuaSuaTay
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
        public string? VatLieu { get; set; }
    }

    /// <summary>Có Goc và Moi: dời cột; chỉ có Goc: xoá; chỉ có Moi: thêm cột cùng loại với cột gần nhất.</summary>
    public sealed class SuaCotKhaiBao
    {
        public ToaDoKhaiBao? Goc { get; set; }
        public ToaDoKhaiBao? Moi { get; set; }
    }
}
