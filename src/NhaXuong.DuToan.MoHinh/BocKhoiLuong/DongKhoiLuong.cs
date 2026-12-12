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
        public static readonly string[] ThuTu = { Tuong, Nen, Mai, Vach, Cua, ThoatNuoc };
    }

    /// <summary>
    /// Một công việc bóc từ mô hình: mô tả viết kiểu dự toán (để gán mã bằng bảng tra mốc 3), đơn vị tự nhiên (m3, m2, m, cái, tấn),
    /// thuộc tính truyền thẳng từ mô hình (chiều dày, mác vữa, đường kính, độ dày tôn…) và diễn giải từng phần để kiểm tra tay.
    /// </summary>
    public sealed class DongKhoiLuong
    {
        public string HangMuc { get; set; } = "";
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

        public DongKhoiLuong Lay(string hangMuc, string moTa, string donVi, Action<ThuocTinhCongViec>? thuocTinh = null)
        {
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
                .Select((d, i) => (d, i)).OrderBy(x => Array.IndexOf(HangMucKt.ThuTu, x.d.HangMuc)).ThenBy(x => x.i).Select(x => x.d).ToList();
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
