using System.Linq;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Gợi ý hạng cháy nổ theo ngành, gian phòng gợi ý, tải trọng cháy riêng q = Σ(G×Q)/S.</summary>
    public class TaiTrongChayTests
    {
        private static readonly CauHinhCapPhep Ch = CauHinhCapPhep.MacDinh();

        private static HoSoDuAn HoSoCoKhi() => new HoSoDuAn
        {
            MucTieu = { new MucTieu { NoiDung = "Sản xuất khuôn mẫu bằng kim loại", MaVSIC = "2599" }, new MucTieu { NoiDung = "Cho thuê nhà xưởng", MaVSIC = "6810" } },
        };

        [Fact]
        public void TaiTrong_GoVaNhua_RaC3()
        {
            // 2.000 kg gỗ × 13,8 + 500 kg PE × 47,1 = 51.150 MJ trên 100 m² → 511,5 MJ/m² → C3 (181–1400).
            double q = Ch.TaiTrongChay.Tinh(new[] { (2000.0, 13.8), (500.0, 47.1) }, 100);
            Assert.Equal(511.5, q, 1);
            Assert.Equal("C3", new XacDinhHangChayNo(Ch).HangC(q));
        }

        [Fact]
        public void TaiTrong_DienTichNhoLay10m2()
        {
            Assert.Equal(138, Ch.TaiTrongChay.Tinh(new[] { (100.0, 13.8) }, 4), 1);
        }

        [Fact]
        public void HangGoiY_CoKhi2599_LaE_KhiChuaCoGianPhong()
        {
            var ct = new CongTrinh { Loai = "NhaSanXuat", TongDienTichSan = 31200 };
            var (h, goiY, dg) = new PhanLoaiDuAn(Ch).HangChayNoCongTrinh(HoSoCoKhi(), ct);
            Assert.Equal("E", h);
            Assert.True(goiY);
            Assert.Contains("C.3.2.5", dg);
        }

        [Fact]
        public void GianPhongGoiY_CoKhi_CoKhuHanVaKho_KhuChinhLayToanBoSan()
        {
            var ct = new CongTrinh { Loai = "NhaSanXuat", TongDienTichSan = 31200 };
            var bo = new PhanLoaiDuAn(Ch);
            var ds = bo.GianPhongGoiY(HoSoCoKhi(), ct);
            Assert.Equal(31200, ds[0].Phong.DienTich);
            Assert.Equal("E", ds[0].Phong.Hang);
            Assert.Contains(ds, x => x.Phong.Hang == "D" && x.Phong.Ten.Contains("hàn"));
            Assert.Contains(ds, x => x.Phong.Ten.StartsWith("Kho"));
            // Khu phụ diện tích 0 → nhà vẫn hạng E; nhập 2.000 m² kho q = 600 MJ/m² (C3) = 6,4 %: chưa quá 10 % nên không là C, nhưng > 5 % nên là D (C.2.4.1).
            ct.GianPhong.AddRange(ds.Select(x => x.Phong));
            Assert.Equal("E", bo.HangChayNoCongTrinh(HoSoCoKhi(), ct).Hang);
            var kho = ct.GianPhong.Last();
            kho.DienTich = 2000; kho.TaiTrongChay = 600; kho.Hang = null;
            ct.GianPhong[0].DienTich = 29200;
            Assert.Equal("C3", bo.HangGianPhong(HoSoCoKhi(), ct, kho));
            Assert.Equal("D", bo.HangChayNoCongTrinh(HoSoCoKhi(), ct).Hang);
            kho.DienTich = 4000; ct.GianPhong[0].DienTich = 27200;   // 12,8 % > 10 % → hạng C (C.2.3.1)
            Assert.Equal("C", bo.HangChayNoCongTrinh(HoSoCoKhi(), ct).Hang);
        }
    }
}
