using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.GiaoDien
{
    /// <summary>Thêm, xóa khu vệ sinh ở giao diện gọn, và dòng ghi thiết bị của từng khu thêm.</summary>
    public static class KhuVeSinhThem
    {
        /// <summary>Số người của khu thêm khi nhà chưa nhập số người chung.</summary>
        public const int SoNguoiMacDinh = 20;

        /// <summary>Thêm một khu, số người và mẫu ban đầu như một khu đang có: khu thêm gần nhất, không thì phần người của một khu tự chia.</summary>
        public static KhuVeSinhThemKhaiBao Them(CongTrinh ct, MoHinhDaDung? m)
        {
            var vs = (ct.KienTruc ??= new KienTruc()).VeSinhTheoNguoi;
            KhuVeSinhThemKhaiBao k;
            if (vs.Them.LastOrDefault() is { } cuoi) k = new KhuVeSinhThemKhaiBao { SoNam = cuoi.SoNam, SoNu = cuoi.SoNu, Mau = cuoi.Mau };
            else
            {
                int nam = Math.Max(0, vs.SoNam ?? 0), nu = Math.Max(0, vs.SoNu ?? 0);
                int khu = Math.Max(1, m?.KienTruc.KhuVeSinh.Count(x => x.Them == null) ?? 1);
                k = nam + nu == 0 ? new KhuVeSinhThemKhaiBao { SoNam = SoNguoiMacDinh, SoNu = SoNguoiMacDinh, Mau = vs.Mau }
                    : new KhuVeSinhThemKhaiBao { SoNam = (nam + khu - 1) / khu, SoNu = (nu + khu - 1) / khu, Mau = vs.Mau };
            }
            vs.Them.Add(k);
            return k;
        }

        public static void Xoa(CongTrinh ct, int i) => ct.KienTruc?.VeSinhTheoNguoi.Them.RemoveAt(i);

        /// <summary>Dòng ghi của khu thêm thứ <paramref name="i"/> (từ 0): tên khu trên bản vẽ và số thiết bị, hoặc vì sao chưa vẽ.</summary>
        public static (string Chu, bool Thieu) MoTa(MoHinhDaDung m, int i)
        {
            var k = m.CongTrinh.KienTruc?.VeSinhTheoNguoi.Them.ElementAtOrDefault(i);
            if (k == null) return ("", false);
            int nam = Math.Max(0, k.SoNam ?? 0), nu = Math.Max(0, k.SoNu ?? 0);
            if (nam + nu == 0) return ("nhập số người để vẽ khu này", true);
            var o = m.KienTruc.KhuVeSinh.FirstOrDefault(x => x.Them == i);
            return o == null ? ("chưa có chỗ đặt, xem cảnh báo ở bảng dưới", true) : ($"WC{o.Thu}: {SoThietBiVeSinh.Tinh(nam, nu).MoTa}", false);
        }
    }
}
