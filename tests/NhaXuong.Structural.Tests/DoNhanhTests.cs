using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.ThietKeThep;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Dò thư viện dùng đường tính nhanh (không lập công thức): hệ số phải trùng hẳn với bản kiểm tra đầy đủ in ra thuyết minh.</summary>
    public class DoNhanhTests
    {
        private static CauKienKhung CauKien(LoaiCauKien loai, double n, double m, double v, double mGioHoi = 0) => new()
        {
            Ma = "X", Loai = loai, ChieuDai = 9, Lx = 12, LyCanhTren = 1.5, LyCanhDuoi = 3, ToHop = { "TH1", "TH2" }, DiemGiang = { 4.0 }, MGioHoi = mGioHoi,
            Diem = Enumerable.Range(0, 10).Select(i => new DiemCauKien
            {
                S = i, ThamSoVat = Math.Min(1, i / 3.0),
                NoiLuc = new[] { new NoiLucDiem(-n, m * (i - 4) / 5, v), new NoiLucDiem(n / 4, -m * i / 12, -v / 2) },
            }).ToList(),
        };

        public static IEnumerable<object[]> CacTruongHop() =>
            from loai in Enum.GetValues(typeof(LoaiCauKien)).Cast<LoaiCauKien>()
            from vat in new[] { false, true }
            select new object[] { loai, vat };

        [Theory]
        [MemberData(nameof(CacTruongHop))]
        public void HeSoNhanh_TrungKiemTraDayDu(LoaiCauKien loai, bool vat)
        {
            var kt = new KiemTraCauKienI(CauHinhThietKeThep.MacDinh());
            foreach (var (h, b, tw, tf) in new[] { (350.0, 180.0, 6.0, 8.0), (600, 250, 8, 12), (900, 200, 5, 8), (1200, 300, 6, 16) })
                foreach (var (n, m, v) in new[] { (60.0, 90.0, 40.0), (400, 350, 120), (5, 700, 300) })
                {
                    var ck = CauKien(loai, n, m, v, loai == LoaiCauKien.CotHoi ? 25 : 0);
                    var td = TietDienKc.ChuI(h, b, tw, tf);
                    var nach = vat ? TietDienKc.ChuI(loai == LoaiCauKien.CotBien ? 300 : h + 300, b, tw, tf) : null;
                    double du = kt.KiemTra(ck, td, nach).HeSoMax;
                    Assert.Equal(du, kt.HeSoNhanh(ck, td, nach));
                    Assert.Equal(du <= 0.95, kt.HeSoNhanh(ck, td, nach, 0.95) <= 0.95); // dừng sớm không đổi kết luận đạt / không đạt
                }
        }

        [Fact]
        public void CuongDoTheoDay_LayBacMongNhatConChua()
        {
            var vl = new VatLieuThep { F = { new BacDay { ToiDa = 40, Day = 220 }, new BacDay { ToiDa = 20, Day = 230 }, new BacDay { ToiDa = 60, Day = 210 } } };
            Assert.Equal(new[] { 230.0, 230, 220, 210, 210 }, new[] { 8.0, 20, 20.5, 60, 80 }.Select(vl.FTheoDay));
        }
    }
}
