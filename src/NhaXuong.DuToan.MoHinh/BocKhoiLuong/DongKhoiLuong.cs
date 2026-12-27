using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.DuToan.DinhMuc;

namespace NhaXuong.DuToan.MoHinh.BocKhoiLuong
{
    /// <summary>Một dòng diễn giải khối lượng (kiểu G8): "Trục A: 72,40 × 1,50 = 108,60".</summary>
    public sealed class DienGiai
    {
        public string NoiDung { get; set; } = "";
        public double GiaTri { get; set; }
        /// <summary>Đường dẫn đối tượng trong mô hình (TB-A-1, cửa C1, MX1…) để tra ngược.</summary>
        public string Nguon { get; set; } = "";
    }

    /// <summary>Hạng mục (nhóm dòng) của bảng dự toán phần kiến trúc.</summary>
    public static class HangMucKt
    {
        public const string Tuong = "TƯỜNG XÂY VÀ HOÀN THIỆN TƯỜNG";
        public const string Nen = "NỀN VÀ LÁT";
        public const string Mai = "MÁI VÀ PHỤ KIỆN MÁI";
        public const string Vach = "VÁCH BAO CHE";
        public const string Cua = "CỬA";
        public const string ThoatNuoc = "THOÁT NƯỚC MÁI";
        public const string CauThang = "CẦU THANG, TAM CẤP";
        public const string VeSinh = "THIẾT BỊ VỆ SINH, VÁCH NGĂN WC";
        public const string NoiThat = "NỘI THẤT CỐ ĐỊNH";
        public const string Tran = "TRẦN";
        public const string Den = "ĐÈN CHIẾU SÁNG";
        public const string MatTien = "TRANG TRÍ MẶT TIỀN";
        public const string SanDuong = "SÂN ĐƯỜNG, HÀNG RÀO, CÂY XANH";
        public static readonly string[] ThuTu = { Tuong, Nen, Tran, Mai, Vach, Cua, CauThang, VeSinh, NoiThat, MatTien, ThoatNuoc, SanDuong, Den };
        /// <summary>Hạng mục của dòng khối lượng lấy từ lớp vẽ: thang lên mái đi cùng phụ kiện mái, còn lại là mặt tiền.</summary>
        public static string NgoaiThat(string moTa) => moTa.IndexOf("lên mái", StringComparison.Ordinal) >= 0 ? Mai : MatTien;
    }

    /// <summary>Hạng mục của phần kết cấu (mốc 10).</summary>
    public static class HangMucKc
    {
        public const string Dat = "ĐÀO, ĐẮP ĐẤT HỐ MÓNG";
        public const string Coc = "CỌC BÊ TÔNG CỐT THÉP";
        public const string Mong = "BÊ TÔNG CỐT THÉP MÓNG, GIẰNG MÓNG";
        public const string Btct = "BÊ TÔNG CỐT THÉP KHUNG, VĂN PHÒNG";
        public const string ThepKhung = "KẾT CẤU THÉP KHUNG, DẦM CẦU TRỤC";
        public const string ThepMai = "KẾT CẤU THÉP MÁI, TƯỜNG (XÀ GỒ, GIẰNG)";
        public const string Son = "SƠN KẾT CẤU THÉP";
        public static readonly string[] ThuTu = { Dat, Coc, Mong, Btct, ThepKhung, ThepMai, Son };
    }

    /// <summary>Phần của bảng dự toán tổng hợp (kiểu G8: tổng hợp kinh phí theo phần, chi tiết theo hạng mục).</summary>
    public static class PhanDuToan
    {
        public const string KetCau = "PHẦN KẾT CẤU";
        public const string KienTruc = "PHẦN KIẾN TRÚC";
        public const string MaiBaoChe = "PHẦN MÁI VÀ BAO CHE";
        public const string CoDien = "PHẦN CƠ ĐIỆN";
        public const string HaTang = "PHẦN HẠ TẦNG NGOÀI NHÀ";
        public static readonly string[] ThuTu = { KetCau, KienTruc, MaiBaoChe, HaTang, CoDien };

        /// <summary>Thứ tự hạng mục khi lập toàn bộ công trình: kết cấu → kiến trúc (tường, nền, cửa) → mái và bao che.</summary>
        public static readonly string[] ThuTuHangMuc = HangMucKc.ThuTu
            .Concat(new[] { HangMucKt.Tuong, HangMucKt.Nen, HangMucKt.Tran, HangMucKt.Cua, HangMucKt.CauThang, HangMucKt.VeSinh, HangMucKt.NoiThat, HangMucKt.MatTien, HangMucKt.Mai, HangMucKt.Vach, HangMucKt.ThoatNuoc, HangMucKt.SanDuong, HangMucKt.Den }).ToArray();

        public static string Cua(string hangMuc) =>
            Array.IndexOf(HangMucKc.ThuTu, hangMuc) >= 0 ? KetCau
            : hangMuc == HangMucKt.Den ? CoDien
            : hangMuc is HangMucKt.Mai or HangMucKt.Vach or HangMucKt.ThoatNuoc ? MaiBaoChe
            : hangMuc == HangMucKt.SanDuong ? HaTang
            : KienTruc;
    }

    /// <summary>
    /// Một công việc bóc từ mô hình: mô tả viết kiểu dự toán (để gán mã bằng bảng tra mốc 3), đơn vị tự nhiên (m3, m2, m, cái, tấn),
    /// thuộc tính truyền thẳng từ mô hình (chiều dày, mác vữa, đường kính, độ dày tôn…) và diễn giải từng phần để kiểm tra tay.
    /// </summary>
    public sealed class DongKhoiLuong
    {
        public string HangMuc { get; set; } = "";
        /// <summary>Phần (kết cấu / kiến trúc / mái và bao che); rỗng = dự toán một phần (mốc 5).</summary>
        public string Phan { get; set; } = "";
        public string MoTa { get; set; } = "";
        public string DonVi { get; set; } = "";
        public ThuocTinhCongViec ThuocTinh { get; set; } = new();
        public List<DienGiai> DienGiai { get; } = new();
        public List<string> GhiChu { get; } = new();
        public double KhoiLuong => Math.Round(DienGiai.Sum(d => d.GiaTri), 4);

        public CongViec TaoCongViec(int stt) => new()
        {
            Stt = stt, MoTa = MoTa, DonVi = DonVi, KhoiLuong = KhoiLuong, ThuocTinh = ThuocTinh,
            Nguon = "mô hình › " + HangMuc,
        };
    }

    /// <summary>Gom dòng khối lượng theo (hạng mục, mô tả, đơn vị) để cùng công việc chỉ có một dòng nhiều diễn giải.</summary>
    public sealed class BangKhoiLuong
    {
        private readonly List<DongKhoiLuong> _dong = new();
        public IReadOnlyList<DongKhoiLuong> Dong => _dong;
        /// <summary>Thông tin bóc khối lượng: giả định, phần bỏ qua, cảnh báo.</summary>
        public List<string> ThongBao { get; } = new();
        /// <summary>Tổng kiểm tra chéo với bảng thống kê trên bản vẽ (tên, giá trị) để báo cáo đối chiếu.</summary>
        public List<(string Ten, double GiaTri)> KiemTraCheo { get; } = new();
        public void ThongKeKiemTra(string ten, double v) => KiemTraCheo.Add((ten, v));
        /// <summary>Thứ tự hạng mục khi sắp xếp (mặc định: phần kiến trúc mốc 5).</summary>
        public string[] ThuTu { get; set; } = HangMucKt.ThuTu;

        /// <summary>Gộp bảng khác vào (dự toán toàn bộ công trình); dòng cùng hạng mục + mô tả + đơn vị được nối diễn giải.</summary>
        public void Gop(BangKhoiLuong khac)
        {
            foreach (var d in khac._dong)
            {
                var x = _dong.FirstOrDefault(y => y.HangMuc == d.HangMuc && y.MoTa == d.MoTa && y.DonVi == d.DonVi);
                if (x == null) _dong.Add(d); else x.DienGiai.AddRange(d.DienGiai);
            }
            ThongBao.AddRange(khac.ThongBao);
            KiemTraCheo.AddRange(khac.KiemTraCheo);
        }

        /// <summary>Gán phần cho mọi dòng theo hạng mục (toàn bộ công trình).</summary>
        public void GanPhan() { foreach (var d in _dong) d.Phan = PhanDuToan.Cua(d.HangMuc); }

        /// <summary>Đổi lời mô tả theo loại nhà (nhà văn phòng riêng không ghi "xưởng").</summary>
        public Func<string, string>? DoiChu { get; set; }

        /// <summary>Đổi lời các thông báo theo <see cref="DoiChu"/>, gọi khi bóc xong.</summary>
        public void DoiChuThongBao()
        {
            if (DoiChu == null) return;
            for (int i = 0; i < ThongBao.Count; i++) ThongBao[i] = DoiChu(ThongBao[i]);
        }

        public DongKhoiLuong Lay(string hangMuc, string moTa, string donVi, Action<ThuocTinhCongViec>? thuocTinh = null)
        {
            if (DoiChu != null) moTa = DoiChu(moTa);
            var d = _dong.FirstOrDefault(x => x.HangMuc == hangMuc && x.MoTa == moTa && x.DonVi == donVi);
            if (d != null) return d;
            d = new DongKhoiLuong { HangMuc = hangMuc, MoTa = moTa, DonVi = donVi };
            thuocTinh?.Invoke(d.ThuocTinh);
            _dong.Add(d);
            return d;
        }

        public void Them(string hangMuc, string moTa, string donVi, string dienGiai, double giaTri, string nguon = "", Action<ThuocTinhCongViec>? thuocTinh = null)
        {
            if (Math.Abs(giaTri) < 1e-9) return;
            Lay(hangMuc, moTa, donVi, thuocTinh).DienGiai.Add(new DienGiai { NoiDung = dienGiai, GiaTri = Math.Round(giaTri, 4), Nguon = nguon });
        }

        /// <summary>Bỏ dòng có tổng ≤ 0 (toàn bộ bị trừ hết), sắp theo thứ tự hạng mục, giữ thứ tự thêm trong hạng mục.</summary>
        public List<DongKhoiLuong> SapXep() =>
            _dong.Where(d => d.KhoiLuong > 1e-6)
                .Select((d, i) => (d, i)).OrderBy(x => Array.IndexOf(ThuTu, x.d.HangMuc)).ThenBy(x => x.i).Select(x => x.d).ToList();
    }

    /// <summary>Định dạng số kiểu Việt Nam cho diễn giải: 72,40.</summary>
    public static class So
    {
        private static readonly NumberFormatInfo Vn = new() { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };
        public static string M(double mm) => (mm / 1000).ToString("0.00", Vn);
        public static string D(double v, int le = 2) => v.ToString("0." + new string('0', le), Vn);
        public static string Gon(double v) => v.ToString("0.###", Vn);
    }
}
