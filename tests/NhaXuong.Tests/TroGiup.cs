using System.Collections.Generic;
using System.IO;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Tests
{
    internal static class TroGiup
    {
        public static string ThuMucMau => Path.Combine(System.AppContext.BaseDirectory, "mau");

        public static CongTrinh XuongThep(double nhip = 24000, int soBuoc = 12, double buoc = 6000) => new()
        {
            ThongTin = new ThongTinCongTrinh { Ten = "Thử" },
            KhoiNha = new KhoiNha
            {
                LoaiKhung = LoaiKhung.ThepTienChe,
                Nhip = new List<double> { nhip },
                BuocCot = new List<double>(System.Linq.Enumerable.Repeat(buoc, soBuoc)),
                CaoDoDinhCot = 8000,
                DoDocMai = 10,
            },
        };
    }
}
