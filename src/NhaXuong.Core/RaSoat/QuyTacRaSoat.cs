using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Core.RaSoat
{
    /// <summary>Trạng thái đối chiếu số liệu của một quy tắc với văn bản tiêu chuẩn.</summary>
    public enum TrangThaiDoiChieu { DaDoiChieu, CanDoiChieu }

    /// <summary>Một dòng của bảng quy tắc rà soát (cấu hình): mã, nhóm, căn cứ, mức độ, tham số.</summary>
    public sealed class QuyTacMuc
    {
        public string Ma { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string Ten { get; set; } = "";
        public string VanBan { get; set; } = "";
        public string DieuKhoan { get; set; } = "";
        public MucDo MucDo { get; set; } = MucDo.Loi;
        public TrangThaiDoiChieu TrangThai { get; set; } = TrangThaiDoiChieu.CanDoiChieu;
        public bool Bat { get; set; } = true;
        public Dictionary<string, double> ThamSo { get; set; } = new();
        public string MoTa { get; set; } = "";

        public string CanCu => string.IsNullOrWhiteSpace(DieuKhoan) ? VanBan : $"{VanBan}, {DieuKhoan}";

        /// <summary>Tham số theo tên; thiếu thì báo rõ quy tắc và tên tham số.</summary>
        public double So(string ten) => ThamSo.TryGetValue(ten, out var v) ? v
            : throw new InvalidOperationException($"Quy tắc {Ma} thiếu tham số '{ten}' trong tệp cấu hình rà soát.");
    }

    public sealed class MacDinhCongTrinhRaSoat
    {
        public string GhiChu { get; set; } = "";
        public string HangNguyHiemChayNo { get; set; } = "C";
        public string BacChiuLuaThep { get; set; } = "IV";
        public string BacChiuLuaBtct { get; set; } = "II";
        public string CapNguyHiemKetCau { get; set; } = "S0";
        public double DienTichMoiNguoiXuong { get; set; } = 20;
        public double DienTichMoiNguoiVanPhong { get; set; } = 6;
        public string NhomVanPhong { get; set; } = "F4.3";
        public bool CoSprinkler { get; set; }
        public string Nguon { get; set; } = "";
    }

    /// <summary>Một dòng bảng khoảng cách thoát nạn nhà F5 (m); null = không hạn chế.</summary>
    public sealed class DongKhoangCachF5
    {
        public List<string> Hang { get; set; } = new();
        public List<string> BacChiuLua { get; set; } = new();
        public List<string> CapKetCau { get; set; } = new();
        public double? MotTang { get; set; }
        public double? HaiTang { get; set; }
        public double? BaTangTroLen { get; set; }
    }

    public sealed class BangKhoangCachF5
    {
        public TrangThaiDoiChieu TrangThai { get; set; } = TrangThaiDoiChieu.CanDoiChieu;
        public string Nguon { get; set; } = "";
        public List<DongKhoangCachF5> Bang { get; set; } = new();

        /// <summary>Tra giới hạn (m). Trả về (tìm thấy, giá trị; null = không hạn chế). Hạng "C1…C4" khớp dòng ghi "C" và ngược lại.</summary>
        public (bool TimThay, double? GiaTri) Tra(string hang, string bac, string cap, int soTang)
        {
            static bool Khop(List<string> ds, string v) => ds.Any(x => string.Equals(x, v, StringComparison.OrdinalIgnoreCase));
            string hangGoc = hang.StartsWith("C", StringComparison.OrdinalIgnoreCase) ? "C" : hang;
            var d = Bang.FirstOrDefault(x => (Khop(x.Hang, hang) || Khop(x.Hang, hangGoc)) && Khop(x.BacChiuLua, bac) && Khop(x.CapKetCau, cap));
            if (d == null) return (false, null);
            return (true, soTang <= 1 ? d.MotTang : soTang == 2 ? d.HaiTang : d.BaTangTroLen);
        }
    }

    /// <summary>Bảng quy tắc rà soát theo tiêu chuẩn (mốc 12), đọc từ ra_soat_tieu_chuan.json nhúng sẵn hoặc tệp riêng (--quy-tac-ra-soat).</summary>
    public sealed class QuyTacRaSoat
    {
        public string GhiChu { get; set; } = "";
        public MacDinhCongTrinhRaSoat MacDinhCongTrinh { get; set; } = new();
        /// <summary>Loại cửa được tính là lối ra thoát nạn.</summary>
        public List<string> LoaiCuaThoatNan { get; set; } = new();
        /// <summary>Loại cửa không được tính là lối ra thoát nạn (cửa cuốn, cửa trượt…).</summary>
        public List<string> LoaiCuaKhongTinhThoatNan { get; set; } = new();
        /// <summary>Khấu trừ khuôn cửa để ra bề rộng / chiều cao thông thuỷ, mm (0 = kích thước khai báo đã là thông thuỷ).</summary>
        public double KhauTruKhuonCua { get; set; }
        /// <summary>Kích thước ô lưới tính đường thoát nạn, mm.</summary>
        public double OLuoi { get; set; } = 250;
        public List<QuyTacMuc> QuyTac { get; set; } = new();
        public BangKhoangCachF5 KhoangCachThoatNanF5 { get; set; } = new();
        /// <summary>Nhóm giới hạn thang mốc 4 (VanPhong / CongNghiep / DocDung) → loại thang thoát nạn (ThoatNan / ChoLamViecDonLe / DocDung).</summary>
        public Dictionary<string, string> NhomThang { get; set; } = new();

        public static QuyTacRaSoat MacDinh()
        {
            var asm = typeof(QuyTacRaSoat).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Core.CauHinh.ra_soat_tieu_chuan.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình ra_soat_tieu_chuan.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<QuyTacRaSoat>(r.ReadToEnd());
        }

        public static QuyTacRaSoat DocTep(string duongDan) => JsonTuyChon.Doc<QuyTacRaSoat>(File.ReadAllText(duongDan));

        public QuyTacMuc? Tim(string ma) => QuyTac.FirstOrDefault(q => q.Ma == ma);
    }
}
