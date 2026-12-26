using System.Collections.Generic;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Trần một phòng đã định vị: mặt trần, lưới tấm và đèn. Bản vẽ, 3D, khối lượng đều đọc từ đây.</summary>
    public sealed class TranDinhVi
    {
        public PhongDinhVi Phong { get; set; } = null!;
        public LoaiTran Loai { get; set; }
        public int Tang { get; set; } = 1;
        /// <summary>Lòng phòng giữa các mặt tường.</summary>
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        /// <summary>Cao trần tính từ mặt sàn tầng, mm.</summary>
        public double Cao { get; set; }
        /// <summary>Cao độ mặt trần theo cốt công trình, mm.</summary>
        public double Z { get; set; }
        /// <summary>m².</summary>
        public double DienTich { get; set; }
        /// <summary>Đường ghép tấm vuông góc trục X, Y (thả 600: hai phương; panel: một phương; chìm: không có).</summary>
        public List<double> NetX { get; set; } = new();
        public List<double> NetY { get; set; } = new();

        /// <summary>Độ rọi thiết kế.</summary>
        public double LuxYeuCau { get; set; }
        /// <summary>Mức tối thiểu của tiêu chuẩn cho loại phòng này.</summary>
        public double LuxTieuChuan { get; set; }
        /// <summary>Độ rọi trung bình tính được với số đèn đã đặt; 0 = không bố trí đèn.</summary>
        public double LuxDat { get; set; }
        /// <summary>Tên loại phòng tra trong bảng độ rọi.</summary>
        public string LoaiPhong { get; set; } = "";
        public MauDen? MauDen { get; set; }
        public List<DenDinhVi> Den { get; set; } = new();
        public double CongSuat => MauDen == null ? 0 : Den.Count * MauDen.CongSuat;

        public bool LaTamTha => Loai is LoaiTran.ThachCaoTha or LoaiTran.ChongAmTha;
        public bool LaChongAm => Loai is LoaiTran.ChongAmTha or LoaiTran.ChongAmChim;

        public static string TenLoai(LoaiTran l) => l switch
        {
            LoaiTran.ThachCaoTha => "Thạch cao thả 600×600", LoaiTran.ThachCaoChim => "Thạch cao khung chìm", LoaiTran.Panel => "Panel",
            LoaiTran.ChongAmTha => "Thả 600×600 chống ẩm", LoaiTran.ChongAmChim => "Thạch cao chống ẩm khung chìm", _ => "Không trần",
        };

        /// <summary>Ký hiệu loại trần trên bản vẽ.</summary>
        public static string KyHieu(LoaiTran l) => l switch
        {
            LoaiTran.ThachCaoTha => "T1", LoaiTran.ThachCaoChim => "T2", LoaiTran.Panel => "T3", LoaiTran.ChongAmTha => "T4", LoaiTran.ChongAmChim => "T5", _ => "",
        };
    }

    /// <summary>Tâm đèn; <see cref="RongX"/>, <see cref="RongY"/> là cạnh theo hai trục nhà.</summary>
    public sealed record DenDinhVi(double X, double Y, double RongX, double RongY);
}
