using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Đèn ở chỗ không có trần: khu sản xuất của một tầng, hoặc buồng thang bộ trong phạm vi một tầng.</summary>
    public sealed class KhuDenDinhVi
    {
        public bool LaThang { get; set; }
        /// <summary>Tên ghi trên bản vẽ: "KHU SẢN XUẤT", "BUỒNG THANG TN1".</summary>
        public string Ten { get; set; } = "";
        public string Ma { get; set; } = "";
        public int Tang { get; set; } = 1;
        /// <summary>Thang trong khối văn phòng: vẽ chung hình với trần các phòng.</summary>
        public bool TrongVanPhong { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        /// <summary>Cao độ mặt sàn tầng, mm.</summary>
        public double ZSan { get; set; }
        /// <summary>Chỗ không thuộc khu này (khối văn phòng, phòng, buồng thang).</summary>
        public List<(double X0, double Y0, double X1, double Y1)> Tru { get; set; } = new();
        /// <summary>Diện tích chiếu sáng, m²: khu sản xuất đã trừ các chỗ ở <see cref="Tru"/>; buồng thang tính cả các lượt chiếu nghỉ.</summary>
        public double DienTich { get; set; }
        /// <summary>Độ rọi thiết kế.</summary>
        public double LuxYeuCau { get; set; }
        /// <summary>Mức tối thiểu của tiêu chuẩn.</summary>
        public double LuxTieuChuan { get; set; }
        public double LuxDat { get; set; }
        public string LoaiPhong { get; set; } = "";
        public MauDen? MauDen { get; set; }
        public List<DenTreoDinhVi> Den { get; set; } = new();
        /// <summary>Khoảng cách đèn theo hai phương nhà ở bước cột điển hình (khu sản xuất), mm.</summary>
        public double CachX { get; set; }
        public double CachY { get; set; }
        public double CongSuat => MauDen == null ? 0 : Den.Count * MauDen.CongSuat;
        /// <summary>Cao đáy đèn thấp nhất trên mặt sàn tầng, mm.</summary>
        public double CaoTreo => MauDen == null || Den.Count == 0 ? 0 : Den.Min(d => d.Z) - MauDen.Cao - ZSan;
    }

    /// <summary>Đèn treo hoặc gắn: <paramref name="Z"/> là cao độ đỉnh thân đèn.</summary>
    public sealed record DenTreoDinhVi(double X, double Y, double Z, bool GanTuong = false);

    /// <summary>Một bộ đèn ở vị trí thật, gộp chung đèn trần, đèn khu sản xuất, đèn buồng thang. 3D, IFC, Revit, khối lượng dùng chung.</summary>
    public sealed record BoDen(string Ma, MauDen Mau, string Cho, int Tang, double X, double Y, double Z, double RongX, double RongY, bool GanTuong);
}
