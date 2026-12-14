using System.Linq;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Các kịch bản đầy đủ: từ hồ sơ ra nhóm dự án, loại báo cáo, thẩm định, giấy phép, PCCC.</summary>
    public class PhanLoaiDuAnTests
    {
        private static readonly PhanLoaiDuAn Bo = new PhanLoaiDuAn();

        private static HoSoDuAn DuAnCoKhiKcn(double von) => new HoSoDuAn
        {
            TenDuAn = "Nhà máy mẫu A",
            KhuVuc = KhuVuc.KhuCongNghiep,
            DiaDiem = "Lô CN08, KCN mẫu",
            TongVonDauTu = von,
            DienTichDat = 12204,
            MucTieu = { new MucTieu { NoiDung = "Sản xuất sản phẩm cơ khí", MaVSIC = "2599" }, new MucTieu { NoiDung = "Sửa chữa", MaVSIC = "3311" } },
            CongTrinh =
            {
                new CongTrinh { Ten = "Nhà xưởng", Loai = "NhaSanXuat", LaCongTrinhChinh = true, SoTang = 1, ChieuCao = 12, TongDienTichSan = 7000, DienTichXayDung = 7000, NhipLonNhat = 36 },
                new CongTrinh { Ten = "Nhà văn phòng", Loai = "VanPhong", SoTang = 3, ChieuCao = 12, TongDienTichSan = 1200, DienTichXayDung = 400, NhipLonNhat = 8 },
                new CongTrinh { Ten = "Nhà bảo vệ", Loai = "NhaBaoVe", SoTang = 1, ChieuCao = 3.5, TongDienTichSan = 20, DienTichXayDung = 20, NhipLonNhat = 4 },
            },
        };

        [Fact]
        public void KcnCoKhi_90Ty_NhomC_BCNCKT_KhongThamDinhCQCM_CapPhepBanQuanLy()
        {
            var kq = Bo.PhanLoai(DuAnCoKhiKcn(90e9));
            Assert.Equal("C", kq.NhomDuAn);                       // K3: B ≥ 160 tỷ
            Assert.False(kq.ChiLapBaoCaoKTKT);                    // > 40 tỷ
            Assert.Equal(CapCongTrinh.III, kq.CapCongTrinhChinh); // 7.000 m² sàn, 1 tầng, nhịp 36 m
            Assert.False(kq.ThamDinhTaiCoQuanChuyenMon);          // xưởng cấp III < II, không Phụ lục IV
            Assert.False(kq.MienGiayPhepToanDuAn);
            Assert.Contains("Ban Quản lý", kq.CoQuanCapPhep);
            Assert.Equal("Giấy phép xây dựng mới", kq.LoaiGiayPhep);
            // Xưởng cơ khí hạng E gợi ý: 7.000 m² < 10.000 nhưng khối tích ước 7.000 × 12 = 84.000 m³ ≥ 30.000 → thuộc diện PCCC.
            Assert.True(kq.CongTrinh[0].ThuocDienThamDinhPccc);
            Assert.False(kq.CongTrinh[1].ThuocDienThamDinhPccc); // văn phòng 3 tầng, 1.200 m²
            Assert.Equal("E", kq.CongTrinh[0].HangChayNo);
            Assert.True(kq.CongTrinh[0].HangLaGoiY);
        }

        [Fact]
        public void XuongCapII_ThuocPhuLucIV_ThamDinhTaiCQCM_MienPhep()
        {
            var hs = DuAnCoKhiKcn(90e9);
            hs.CongTrinh[0].TongDienTichSan = 12000;  // > 10.000 m² → cấp II
            hs.CongTrinh[0].DienTichXayDung = 12000;
            var kq = Bo.PhanLoai(hs);
            Assert.Equal(CapCongTrinh.II, kq.CapCongTrinhChinh);
            Assert.True(kq.CongTrinh[0].ThuocPhuLucIV);
            Assert.True(kq.ThamDinhTaiCoQuanChuyenMon);
            Assert.Contains("Ban Quản lý", kq.CoQuanThamDinh);
            Assert.Equal("không quá 12 ngày làm việc", kq.ThoiGianThamDinh); // nhóm C, không có công trình cấp I
            Assert.True(kq.MienGiayPhepToanDuAn);   // Luật XD Điều 43 k2 điểm e
            Assert.True(kq.CongTrinh[0].ThuocDienThamDinhPccc); // hạng E ≥ 10.000 m²
        }

        [Fact]
        public void DuAnDuoi40Ty_ChiLapBaoCaoKTKT()
        {
            var kq = Bo.PhanLoai(DuAnCoKhiKcn(35e9));
            Assert.True(kq.ChiLapBaoCaoKTKT);
            Assert.False(kq.ThamDinhTaiCoQuanChuyenMon);
        }

        [Fact]
        public void Tren40Ty_TruTienDat_Con40Ty_ChiLapBaoCaoKTKT()
        {
            var hs = DuAnCoKhiKcn(55e9);
            hs.ChiPhiBoiThuongVaTienDat = 15e9;
            Assert.True(Bo.PhanLoai(hs).ChiLapBaoCaoKTKT);
        }

        [Fact]
        public void CumCongNghiep_CapIII_UbndXaCapPhep()
        {
            var hs = DuAnCoKhiKcn(119.25e9);
            hs.KhuVuc = KhuVuc.CumCongNghiep;
            var kq = Bo.PhanLoai(hs);
            Assert.Contains("cấp xã", kq.CoQuanCapPhep);
        }

        [Fact]
        public void DoThi_CapII_SoXayDungCapPhep_KhiKhongThamDinhCQCM()
        {
            var hs = DuAnCoKhiKcn(90e9);
            hs.KhuVuc = KhuVuc.DoThi;
            hs.CongTrinh[1].SoTang = 9; hs.CongTrinh[1].ChieuCao = 33; // văn phòng cấp II (8–24 tầng, > 28 m), không thuộc Phụ lục IV công nghiệp
            var kq = Bo.PhanLoai(hs);
            Assert.Equal(CapCongTrinh.II, kq.CapCaoNhat);
            if (!kq.ThamDinhTaiCoQuanChuyenMon)
                Assert.Contains("Sở Xây dựng", kq.CoQuanCapPhep);
        }

        [Fact]
        public void SuaChuaBenTrong_MienPhep_DiemH()
        {
            var hs = DuAnCoKhiKcn(6.5e9);
            hs.LoaiCongViec = LoaiCongViec.SuaChuaBenTrong;
            var kq = Bo.PhanLoai(hs);
            Assert.True(kq.ChiLapBaoCaoKTKT);
            Assert.True(kq.MienGiayPhepToanDuAn);
            Assert.Contains("điểm h", kq.CongTrinh[0].LyDoMienPhep);
        }

        [Fact]
        public void HaTangKcn_LuonNhomA()
        {
            var hs = DuAnCoKhiKcn(10e9);
            hs.LaHaTangKhuCongNghiep = true;
            Assert.Equal("A", Bo.PhanLoai(hs).NhomDuAn);
        }

        [Fact]
        public void KhoHangC_2500m2_ThuocDienPccc()
        {
            var hs = DuAnCoKhiKcn(90e9);
            hs.CongTrinh.Add(new CongTrinh { Ten = "Kho", Loai = "NhaKho", SoTang = 1, ChieuCao = 9, TongDienTichSan = 2500, DienTichXayDung = 2500, NhipLonNhat = 30 });
            var kq = Bo.PhanLoai(hs);
            var kho = kq.CongTrinh.Last();
            Assert.Equal("C", kho.HangChayNo);
            Assert.True(kho.ThuocDienThamDinhPccc);
            Assert.True(kq.CoCongTrinhThamDinhPccc);
        }

        [Fact]
        public void KhongCoCongTrinh_VanRaKetQua_CoCanhBao()
        {
            var hs = DuAnCoKhiKcn(90e9);
            hs.CongTrinh.Clear();
            var kq = Bo.PhanLoai(hs);
            Assert.NotEmpty(kq.CanhBao);
            Assert.Null(kq.CapCaoNhat);
            Assert.NotEmpty(kq.DanhMucHoSo);
        }
    }
}
