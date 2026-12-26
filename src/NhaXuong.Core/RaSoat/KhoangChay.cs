using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.RaSoat
{
    /// <summary>Bảng H.9 QCVN 06:2022: diện tích một tầng trong phạm vi một khoang cháy của nhà sản xuất.</summary>
    public sealed class BangKhoangChay
    {
        public TrangThaiDoiChieu TrangThai { get; set; } = TrangThaiDoiChieu.CanDoiChieu;
        public string Nguon { get; set; } = "";
        public List<DongKhoangChay> Bang { get; set; } = new();
        /// <summary>Hệ số tăng diện tích khi chữa cháy tự động toàn nhà (H.4.1), không áp dụng cho các bậc trong <see cref="BacKhongTang"/>.</summary>
        public double HeSoChuaChayTuDong { get; set; } = 2;
        public List<string> BacKhongTang { get; set; } = new() { "IV", "V" };
        /// <summary>Hệ số giảm khi gian phòng hạng C1 chiếm quá nửa diện tích tầng (H.4.1).</summary>
        public double HeSoHangC1 { get; set; } = 0.75;

        public KetQuaKhoangChay? Tra(string hang, string bac, string cap, int soTang, bool chuaChayTuDong)
        {
            bool Khop(List<string> ds, string v) => ds.Any(x => string.Equals(x, v, StringComparison.OrdinalIgnoreCase));
            string nhom = hang.StartsWith("C", StringComparison.OrdinalIgnoreCase) ? "C" : hang;
            var d = Bang.FirstOrDefault(x => Khop(x.Hang, nhom) && Khop(x.BacChiuLua, bac) && Khop(x.CapKetCau, cap));
            if (d == null) return null;
            int cot = Math.Min(Math.Max(soTang, 1), 3) - 1;
            var kq = new KetQuaKhoangChay { KhongHanChe = cot < d.KhongHanCheDenTang };
            if (kq.KhongHanChe) kq.CaoToiDa = soTang == 1 ? null : d.CaoToiDa;
            else
            {
                double? goc = cot == 0 ? d.Tang1 : cot == 1 ? d.Tang2 : d.Tang3;
                kq.ChoPhep = goc != null && (d.SoTangToiDa == null || soTang <= d.SoTangToiDa);
                kq.CaoToiDa = soTang == 1 && (cap is "S0" or "S1") ? null : cot == 2 && d.CaoToiDaTang3 != null ? d.CaoToiDaTang3 : d.CaoToiDa;
                kq.CanChuaChayTuDong = cot == 2 && d.Tang3CanChuaChayTuDong;
                double dt = goc ?? 0;
                if (string.Equals(hang, "C1", StringComparison.OrdinalIgnoreCase)) dt *= HeSoHangC1;
                if (chuaChayTuDong && !Khop(BacKhongTang, bac)) { dt *= HeSoChuaChayTuDong; kq.DaTang = true; }
                kq.DienTich = dt;
            }
            return kq;
        }
    }

    public sealed class DongKhoangChay
    {
        public List<string> Hang { get; set; } = new();
        public List<string> BacChiuLua { get; set; } = new();
        public List<string> CapKetCau { get; set; } = new();
        /// <summary>Chiều cao lớn nhất của nhà, m (trống = không quy định).</summary>
        public double? CaoToiDa { get; set; }
        /// <summary>Nhà tới số tầng này thì không hạn chế diện tích (0 = luôn hạn chế).</summary>
        public int KhongHanCheDenTang { get; set; }
        /// <summary>Diện tích một tầng, m²: nhà 1 tầng, 2 tầng, từ 3 tầng (trống = quy chuẩn không cho theo bảng này).</summary>
        public double? Tang1 { get; set; }
        public double? Tang2 { get; set; }
        public double? Tang3 { get; set; }
        /// <summary>Chú thích 5: nhà 3 tầng phải có chữa cháy tự động, tối đa 3 tầng, chiều cao riêng.</summary>
        public bool Tang3CanChuaChayTuDong { get; set; }
        public int? SoTangToiDa { get; set; }
        public double? CaoToiDaTang3 { get; set; }
    }

    public sealed class KetQuaKhoangChay
    {
        public bool KhongHanChe { get; set; }
        public bool ChoPhep { get; set; } = true;
        public double DienTich { get; set; }
        public double? CaoToiDa { get; set; }
        public bool CanChuaChayTuDong { get; set; }
        /// <summary>Diện tích đã tăng do có chữa cháy tự động toàn nhà.</summary>
        public bool DaTang { get; set; }
    }

    /// <summary>Ghi chú giả thiết phòng cháy in trên bản vẽ khi công trình khai báo bậc chịu lửa hoặc chữa cháy tự động (mục raSoat).</summary>
    public static class GhiChuPhongChay
    {
        // Bảng 4 QCVN 06:2022: cột và bộ phận chịu lực; sàn tầng; giàn, dầm, xà gồ mái; tường buồng thang.
        private static readonly Dictionary<string, (string Cot, string San, string Mai, string Thang)> GioiHan = new(StringComparer.OrdinalIgnoreCase)
        {
            ["I"] = ("R 120", "REI 60", "R 30", "REI 120"), ["II"] = ("R 90", "REI 45", "R 15", "REI 90"),
            ["III"] = ("R 45", "REI 45", "R 15", "REI 60"), ["IV"] = ("R 15", "REI 15", "R 15", "REI 45"),
        };

        public static string? Dong(CongTrinh ct)
        {
            var rs = ct.RaSoat;
            if (rs?.BacChiuLua == null && rs?.CoSprinkler != true) return null;
            var s = new List<string>();
            if (rs.BacChiuLua is { } bac)
            {
                string t = $"nhà bậc chịu lửa {bac}";
                if (GioiHan.TryGetValue(bac, out var g))
                    t += $" (QCVN 06:2022 Bảng 4: cột, dầm chính, giằng {g.Cot}; sàn tầng {g.San}; kèo, xà gồ mái {g.Mai}; tường buồng thang {g.Thang})" +
                        (ct.KhoiNha.LoaiKhung != LoaiKhung.Btct ? ", kết cấu thép bọc hoặc sơn chống cháy đạt các giới hạn này" : "");
                s.Add(t);
            }
            if (rs.CoSprinkler == true) s.Add("chữa cháy tự động toàn nhà");
            return "Giả thiết phòng cháy: " + string.Join("; ", s) + ". Kỹ sư PCCC phải kiểm tra trước khi thẩm duyệt.";
        }
    }
}
