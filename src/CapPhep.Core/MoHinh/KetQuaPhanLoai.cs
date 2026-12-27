using System.Collections.Generic;
using System.Linq;

namespace CapPhep.Core.MoHinh
{
    public enum MucDo { ThongTin, LuuY, CanhBao }

    /// <summary>Một dòng kết quả kèm căn cứ pháp lý.</summary>
    public sealed class DongKetQua
    {
        public string TieuDe { get; set; } = "";
        public string GiaTri { get; set; } = "";
        public string CanCu { get; set; } = "";
        public string GiaiThich { get; set; } = "";
        public MucDo MucDo { get; set; } = MucDo.ThongTin;
    }

    /// <summary>Nhóm kết quả (một mục của báo cáo).</summary>
    public sealed class NhomKetQua
    {
        public string Ten { get; set; } = "";
        public List<DongKetQua> Dong { get; set; } = new List<DongKetQua>();

        public DongKetQua Them(string tieuDe, string giaTri, string canCu, string giaiThich = "", MucDo mucDo = MucDo.ThongTin)
        {
            var d = new DongKetQua { TieuDe = tieuDe, GiaTri = giaTri, CanCu = canCu, GiaiThich = giaiThich, MucDo = mucDo };
            Dong.Add(d);
            return d;
        }
    }

    /// <summary>Kết quả của một công trình.</summary>
    public sealed class KetQuaCongTrinh
    {
        public CongTrinh CongTrinh { get; set; } = new CongTrinh();
        public CapCongTrinh Cap { get; set; } = CapCongTrinh.IV;
        public List<string> DienGiaiCap { get; set; } = new List<string>();
        /// <summary>Hạng nhà A, B, C, D, E; null khi nhà không phân hạng (không phải sản xuất, kho).</summary>
        public string? HangChayNo { get; set; }
        public string DienGiaiHang { get; set; } = "";
        public bool HangLaGoiY { get; set; }
        public bool ThuocPhuLucIV { get; set; }
        public string? MucPhuLucIV { get; set; }
        public bool ThuocDienThamDinhPccc { get; set; }
        public string DienGiaiPccc { get; set; } = "";
        public bool CanGiayPhep { get; set; } = true;
        public string LyDoMienPhep { get; set; } = "";
    }

    /// <summary>Toàn bộ kết quả phân loại một dự án.</summary>
    public sealed class KetQuaPhanLoai
    {
        public HoSoDuAn HoSo { get; set; } = new HoSoDuAn();
        public List<KetQuaCongTrinh> CongTrinh { get; set; } = new List<KetQuaCongTrinh>();
        public string? Nganh { get; set; }
        public string? MaPhuLucIIIDuAn { get; set; }
        /// <summary>Quan trọng quốc gia, A, B, C.</summary>
        public string NhomDuAn { get; set; } = "C";
        public CapCongTrinh? CapCongTrinhChinh { get; set; }
        public CapCongTrinh? CapCaoNhat { get; set; }
        public bool ChiLapBaoCaoKTKT { get; set; }
        public bool ThamDinhTaiCoQuanChuyenMon { get; set; }
        public string CoQuanThamDinh { get; set; } = "";
        public string ThoiGianThamDinh { get; set; } = "";
        public bool MienGiayPhepToanDuAn { get; set; }
        public string LoaiGiayPhep { get; set; } = "";
        public string CoQuanCapPhep { get; set; } = "";
        public bool CoCongTrinhThamDinhPccc => CongTrinh.Any(c => c.ThuocDienThamDinhPccc);
        public List<NhomKetQua> Nhom { get; set; } = new List<NhomKetQua>();
        public List<string> DanhMucHoSo { get; set; } = new List<string>();
        public List<string> CanhBao { get; set; } = new List<string>();

        public NhomKetQua NhomMoi(string ten)
        {
            var n = new NhomKetQua { Ten = ten };
            Nhom.Add(n);
            return n;
        }
    }

    public static class CapCongTrinhExt
    {
        public static string Ten(this CapCongTrinh c) => c == CapCongTrinh.DacBiet ? "Cấp đặc biệt" : "Cấp " + c;
        public static CapCongTrinh CaoHon(this CapCongTrinh a, CapCongTrinh b) => (int)a <= (int)b ? a : b;
        public static bool TuCap(this CapCongTrinh c, CapCongTrinh nguong) => (int)c <= (int)nguong;
    }
}
