using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.UngDung.DongBo
{
    public enum LoaiThayDoi { Truc, CaoDo, Cot, Vach, Cua }

    /// <summary>Một chỗ sửa tay phần mềm hiểu được; người dùng bỏ chọn thì không đưa vào mô hình.</summary>
    public sealed class ThayDoi
    {
        public LoaiThayDoi Loai { get; internal set; }
        public string MoTa { get; internal set; } = "";
        /// <summary>Tên các hình có chỗ sửa này.</summary>
        public string Hinh { get; internal set; } = "";
        public bool Chon { get; set; } = true;

        internal ViecTruc? Truc;
        internal ViecCaoDo? CaoDo;
        internal ViecCot? Cot;
        internal ViecVach? Vach;
        internal ViecCua? Cua;
        internal ViecBuong? Buong;
        public override string ToString() => $"{MoTa} ({Hinh})";
    }

    /// <summary>Nét trong tệp CAD mà phần mềm không đưa vào mô hình được, kèm chỗ nằm để người dùng tìm.</summary>
    public sealed class NetChuaHieu
    {
        public string Hinh { get; internal set; } = "";
        public string Lop { get; internal set; } = "";
        public string MoTa { get; internal set; } = "";
        /// <summary>Toạ độ trong tệp CAD.</summary>
        public double X { get; internal set; }
        public double Y { get; internal set; }
        public override string ToString() => $"{Hinh}: {MoTa}, layer {Lop}, tại ({X:0}, {Y:0})";
    }

    public sealed class KetQuaDongBo
    {
        /// <summary>Mô hình đã nhận các chỗ sửa; null khi có lỗi.</summary>
        public CongTrinh? CongTrinh { get; internal set; }
        public List<NetChuaHieu> ChuaHieu { get; } = new();
        /// <summary>Thông báo lỗi, cảnh báo của mô hình mới mà mô hình cũ không có.</summary>
        public DanhSachThongBao ThongBao { get; } = new();
        public List<string> GhiChu { get; } = new();
        public bool ThanhCong => CongTrinh != null;
    }

    internal sealed class ViecTruc { public Truc T = null!; public double ToaDo; }
    internal sealed class ViecCaoDo { public string Ten = ""; public double ZCu, Z; }
    internal sealed class ViecCot { public CotDinhVi? Goc; public Diem2? Moi; }
    /// <summary>Dời một vách (1, 2: hai đầu; 3: vách trong) của buồng thang thoát nạn tới tim mới, theo gốc 1-A của bản vẽ cũ.</summary>
    internal sealed class ViecBuong { public string Ma = ""; public int Vach; public double Tim; }
    internal sealed class ViecVach
    {
        public int? ChiSo; public VachNganKhaiBao? Moi;
        /// <summary>Tường trong mô hình cũ và đoạn dời của tim, đầu nhỏ, đầu lớn trên bản vẽ.</summary>
        public TuongDinhVi? Goc; public double DoiTim, DoiA, DoiB;
    }

    /// <summary>Chỗ sửa của một cửa: ô nào null là không sửa. Toạ độ theo gốc 1-A của bản vẽ cũ, Z là cao độ đáy cửa so với ±0.000.</summary>
    internal sealed class ViecCua
    {
        public CuaDinhVi? Goc;
        public bool Xoa;
        public LoaiCua? Loai;
        public int Tang = 1;
        public double? X, Y, Rong, Cao, Z;
        public HuongMoCua? HuongMo;
        public BanLeCua? BanLe;
        /// <summary>Cửa làm mẫu khi thêm mới (vật liệu, bậu).</summary>
        public CuaDinhVi? Mau;
        public bool CoSua => X != null || Y != null || Rong != null || Cao != null || Z != null || HuongMo != null || BanLe != null || Loai != null;
    }
}
