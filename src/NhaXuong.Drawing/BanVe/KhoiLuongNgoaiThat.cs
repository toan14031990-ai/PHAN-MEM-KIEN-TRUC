using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Khối lượng các phần chỉ có hình ở lớp vẽ, không có trong mô hình kiến trúc: trang trí mặt tiền, mái đón, sân đường. Dự toán và tiến độ lấy ở đây để khớp với bản vẽ và mô hình 3D.</summary>
    public static class KhoiLuongNgoaiThat
    {
        /// <summary>Trang trí mặt tiền, mái đón trên cửa, thang thép lên mái.</summary>
        public static List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> MatTienMaiDon(MoHinhDaDung m, ChuanBanVe c)
        {
            var kq = MatTien.Dung(m, c)?.KhoiLuong() ?? new List<(string, string, string, double)>();
            kq.AddRange(MaiDon(m, c));
            if (PhuKienMau.ThangLenMai(m, c) is { } t) kq.AddRange(new CauTaoThangMai(t.ZDinh, c.MatDung.ThangRong).KhoiLuong());
            return kq;
        }

        /// <summary>Mái đón: ốp alu sáu mặt trừ mặt áp tường, tính cả khung xương; thanh treo ống inox.</summary>
        public static List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> MaiDon(MoHinhDaDung m, ChuanBanVe c)
        {
            static string M(double mm) => (mm / 1000).ToString("0.00", new CultureInfo("vi-VN"));
            var kq = new List<(string, string, string, double)>(); double h = c.MatDung.CanopyCao;
            foreach (var g in PhuKienMau.Canopy(m, c).GroupBy(q => (Dai: Math.Round(q.Dai), Vuon: Math.Round(q.Vuon))))
            {
                double l = g.Key.Dai, v = g.Key.Vuon; int n = g.Count();
                kq.Add(("Cung cấp, lắp dựng mái đón ốp tấm nhôm composite (alu), kể cả khung xương thép", "m2", $"{n} mái {M(l)} × {M(v)}: {n} × (2 × {M(l)} × {M(v)} + ({M(l)} + 2 × {M(v)}) × {M(h)}), theo hộp bao", n * (2 * l * v + (l + 2 * v) * h) / 1e6));
            }
            var treo = PhuKienMau.Canopy(m, c).SelectMany(q => q.Treo).Select(t => Math.Sqrt(Math.Pow(t.Tren.Doc - t.Duoi.Doc, 2) + Math.Pow(t.Tren.Ra - t.Duoi.Ra, 2) + Math.Pow(t.Tren.Z - t.Duoi.Z, 2))).ToList();
            if (treo.Count > 0) kq.Add(($"Gia công, lắp dựng thanh treo mái đón ống inox 304 D{CanopyDinhVi.DuongKinhTreo:0}x3, kể cả bản mã", "m", $"{treo.Count} thanh, ΣL {M(treo.Sum())}", treo.Sum() / 1000));
            return kq;
        }

        /// <summary>Sân đường, hàng rào, cây xanh; rỗng khi công trình không bật phần cảnh quan.</summary>
        public static List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> SanDuong(MoHinhDaDung m) =>
            MatBangTongThe.CanLap(m) ? SanDuongDinhVi.Dung(m)!.KhoiLuong() : new List<(string, string, string, double)>();
    }
}
