using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.HoSo
{
    public enum LoaiToHoSo { Bia, DanhMuc, GhiChuChung, BanVe }

    /// <summary>Một khung nhìn đặt trên tờ: hiện vùng <see cref="CuaSo"/> (mm giấy theo gốc của <see cref="Nguon"/>) tại <see cref="ViTri"/> trên tờ.
    /// Trong DXF đây là một viewport của layout nhìn vào model space; trong PDF là vùng cắt + phép biến đổi tỷ lệ.</summary>
    public sealed class KhungNhinDat
    {
        public ToBanVe Nguon { get; }
        public Hop CuaSo { get; internal set; }
        public Hop ViTri { get; set; }
        public string Ten { get; }
        public int TyLe => Nguon.TyLe;
        /// <summary>Hình dựng sẵn cả tờ (chi tiết thang): giữ nguyên vị trí trên giấy, vẫn có lề khung.</summary>
        public bool ToRieng { get; set; }

        public KhungNhinDat(ToBanVe nguon, Hop cuaSo, Hop viTri, string ten) { Nguon = nguon; CuaSo = cuaSo; ViTri = viTri; Ten = ten; }

        /// <summary>Toạ độ mô hình (của nguồn) → toạ độ giấy trên tờ (mm).</summary>
        public Diem LenGiay(Diem p) => new(ViTri.XMin + (p.X - Nguon.GocGiay.X) / Nguon.TyLe - CuaSo.XMin, ViTri.YMin + (p.Y - Nguon.GocGiay.Y) / Nguon.TyLe - CuaSo.YMin);

        /// <summary>Vùng mô hình (của nguồn) mà khung nhìn hiện.</summary>
        public Hop VungMoHinh => new(Nguon.GocGiay.X + CuaSo.XMin * TyLe, Nguon.GocGiay.Y + CuaSo.YMin * TyLe, Nguon.GocGiay.X + CuaSo.XMax * TyLe, Nguon.GocGiay.Y + CuaSo.YMax * TyLe);
    }

    /// <summary>Một tờ của bộ hồ sơ: phần giấy (khung, khung tên, chữ — đơn vị mm, tỷ lệ 1:1) và các khung nhìn.</summary>
    public sealed class ToHoSo
    {
        public LoaiToHoSo Loai { get; set; } = LoaiToHoSo.BanVe;
        /// <summary>Tên tờ ghi trong khung tên và danh mục.</summary>
        public string Ten { get; set; } = "";
        public string KyHieu { get; set; } = "";
        /// <summary>Số thứ tự trong bộ (0 = không đánh số, ví dụ bìa).</summary>
        public int So { get; set; }
        public string SoTo { get; set; } = "";
        /// <summary>Tỷ lệ ghi trong khung tên/danh mục: "1:100", "NHƯ HÌNH", "—".</summary>
        public string TyLe { get; set; } = "—";
        /// <summary>Nhóm xếp tờ (MatBang, MatDung…).</summary>
        public string Nhom { get; set; } = "";
        public ToBanVe Giay { get; set; } = new();
        public List<KhungNhinDat> KhungNhin { get; } = new();
        /// <summary>Mã các hình trên tờ (MB-KIEN-TRUC, MAT-DUNG-1…), dùng cho tham chiếu chéo giữa các tờ.</summary>
        public List<string> MaHinh { get; } = new();
        /// <summary>Đường nối khi một hình tách nhiều tờ. Đứng (Doc): X là hoành độ, Y0..Y1 tung độ, phía −1 trái / +1 phải;
        /// ngang: X là tung độ, Y0..Y1 hoành độ, phía −1 dưới / +1 trên. ToBen: tờ chứa phần bên kia.</summary>
        internal List<(double X, double Y0, double Y1, int Phia, ToHoSo ToBen, bool Doc)> DuongNoi { get; } = new();

        /// <summary>Khối vẽ thẳng trên giấy (bảng danh mục, ghi chú…) và vị trí đã xếp (mm).</summary>
        public List<(KhoiGiay Khoi, Hop ViTri)> KhoiDat { get; } = new();

        /// <summary>Các tỷ lệ của hình trên tờ (bỏ bảng – tỷ lệ 1, không có tỷ lệ).</summary>
        public IEnumerable<int> CacTyLe => KhungNhin.Where(k => k.TyLe > 1).Select(k => k.Nguon.TyLeIn).Distinct();
    }

    public sealed class BoHoSo
    {
        public string KhoGiay { get; set; } = "A1";
        public double Rong { get; set; }
        public double Cao { get; set; }
        public List<ToHoSo> To { get; } = new();
        public List<string> CanhBao { get; } = new();
        /// <summary>Các tờ có đánh số (bỏ bìa), đúng thứ tự.</summary>
        public IEnumerable<ToHoSo> ToDanhSo => To.Where(t => t.So > 0);
    }
}
