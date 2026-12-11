using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Loại tác động theo thời gian (TCVN 2737:2023 mục 5).</summary>
    public enum LoaiTacDong { ThuongXuyen, TamThoiNganHan, DacBiet }

    public enum KieuTai { PhanBo, TapTrung, MoMen }

    /// <summary>Dung: + hướng xuống (phân bố theo hình chiếu bằng với kèo, theo chiều dài với cột).
    /// Ngang: + theo chiều trục Y (từ trục A sang trục cuối). PhapTuyen: + ép vào mặt kết cấu (hướng vào trong nhà), phân bố theo chiều dài thật của mặt.</summary>
    public enum HuongTai { Dung, Ngang, PhapTuyen }

    /// <summary>Một trường hợp tải (load case) với giá trị tiêu chuẩn.</summary>
    public sealed class TruongHopTai
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public LoaiTacDong Loai { get; set; }
        /// <summary>Mã tác động mà trường hợp này thuộc về (TT, HT_MAI, GIO, CAU_TRUC…).</summary>
        public string TacDong { get; set; } = "";
        /// <summary>Hệ số độ tin cậy γf.</summary>
        public double GammaF { get; set; } = 1;
        /// <summary>γf khi tải có lợi (chỉ tĩnh tải), 0 nếu không xét.</summary>
        public double GammaFCoLoi { get; set; }
        public string CanCu { get; set; } = "";
    }

    /// <summary>Một phần tử của khung ngang phẳng (mặt phẳng Y–Z, đơn vị m).</summary>
    public sealed class PhanTuKhung
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        public double Y0 { get; set; }
        public double Z0 { get; set; }
        public double Y1 { get; set; }
        public double Z1 { get; set; }
        public string MoTa { get; set; } = "";
    }

    /// <summary>Tải tiêu chuẩn đặt lên một phần tử khung.
    /// Phân bố: từ A đến B (m) với cường độ Q1 → Q2 (kN/m). A, B là cao độ z với phần tử đứng, toạ độ y với phần tử xiên/ngang.
    /// Tập trung: tại A, Q1 kN. Mô men: tại A, Q1 kNm (dương ngược chiều kim đồng hồ khi nhìn Y sang phải, Z lên trên).</summary>
    public sealed class TaiPhanTu
    {
        public string TruongHop { get; set; } = "";
        public string PhanTu { get; set; } = "";
        public KieuTai Kieu { get; set; }
        public HuongTai Huong { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double Q1 { get; set; }
        public double Q2 { get; set; }
        public string DienGiai { get; set; } = "";
        /// <summary>Hợp lực tiêu chuẩn của tải (kN) – để đối chiếu tổng; mô men trả 0.</summary>
        public double HopLuc(PhanTuKhung? pt = null)
        {
            if (Kieu == KieuTai.TapTrung) return Q1;
            if (Kieu == KieuTai.MoMen) return 0;
            double l = System.Math.Abs(B - A);
            if (Huong == HuongTai.PhapTuyen && pt != null)
            {
                double dy = pt.Y1 - pt.Y0, dz = pt.Z1 - pt.Z0;
                if (System.Math.Abs(dy) > 1e-9) l *= System.Math.Sqrt(dy * dy + dz * dz) / System.Math.Abs(dy);
            }
            return (Q1 + Q2) / 2 * l;
        }
    }

    /// <summary>Khung ngang tại hoành độ X, nhận tải trên dải [XTrai, XPhai].</summary>
    public sealed class KhungNgang
    {
        public string Ten { get; set; } = "";
        public double X { get; set; }
        public double XTrai { get; set; }
        public double XPhai { get; set; }
        public double BeRongTai => XPhai - XTrai;
        public bool KhungDau { get; set; }
        public List<PhanTuKhung> PhanTu { get; set; } = new();
        public List<TaiPhanTu> Tai { get; set; } = new();
        public PhanTuKhung? Tim(string ma) => PhanTu.FirstOrDefault(p => p.Ma == ma);
        public double TongDung(string th) => Tai.Where(t => t.TruongHop == th && t.Huong == HuongTai.Dung).Sum(t => t.HopLuc(Tim(t.PhanTu)));
    }

    /// <summary>Một phương án của một tác động: tập các trường hợp tải xuất hiện cùng nhau với hệ số (ví dụ 2 cầu trục × 0,85, lực hãm ±).</summary>
    public sealed class BienThe
    {
        public string Ten { get; set; } = "";
        public List<(string Ma, double HeSo)> ThanhPhan { get; set; } = new();
    }

    /// <summary>Một tác động: các phương án của nó loại trừ nhau trong một tổ hợp.</summary>
    public sealed class TacDong
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public LoaiTacDong Loai { get; set; }
        public List<BienThe> BienThe { get; set; } = new();
    }

    public enum LoaiToHop { CoBan, CoBanTinhTaiCoLoi, TieuChuan, DacBiet }

    public sealed class ToHop
    {
        public string Ma { get; set; } = "";
        public LoaiToHop Loai { get; set; }
        public string MoTa { get; set; } = "";
        /// <summary>Hệ số nhân với giá trị tiêu chuẩn của từng trường hợp tải (đã gồm γf × ψ).</summary>
        public Dictionary<string, double> HeSo { get; set; } = new();
    }

    /// <summary>Ô công thức Excel: chuỗi công thức dùng {r} cho số hàng hiện tại; kèm giá trị đã tính.</summary>
    public sealed record CongThuc(string BieuThuc, double GiaTri);

    /// <summary>Một bảng thuyết minh (một trang Excel / một tệp CSV).</summary>
    public sealed class BangTinh
    {
        public string Ten { get; set; } = "";
        public string TieuDe { get; set; } = "";
        public List<string> Cot { get; set; } = new();
        public List<object?[]> Hang { get; set; } = new();
        public List<string> GhiChu { get; set; } = new();
        public List<double> DoRong { get; set; } = new();
        public void Them(params object?[] o) => Hang.Add(o);
    }

    public sealed class KetQuaTaiTrong
    {
        public string TenCongTrinh { get; set; } = "";
        public List<TruongHopTai> TruongHop { get; set; } = new();
        public List<TacDong> TacDong { get; set; } = new();
        public List<KhungNgang> Khung { get; set; } = new();
        public List<ToHop> ToHop { get; set; } = new();
        public List<BangTinh> Bang { get; set; } = new();
        public DanhSachThongBao ThongBao { get; set; } = new();
        /// <summary>Kết quả trung gian để kiểm tra, đối chiếu tay.</summary>
        public KetQuaGio? Gio { get; set; }
        public List<KetQuaCauTruc> CauTruc { get; set; } = new();
        public TruongHopTai? TimTruongHop(string ma) => TruongHop.FirstOrDefault(t => t.Ma == ma);
    }
}
