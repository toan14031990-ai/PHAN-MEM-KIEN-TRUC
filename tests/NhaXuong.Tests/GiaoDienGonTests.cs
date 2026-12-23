using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Giao diện gọn: một trang nhập duy nhất, các ô khác chỉ ẩn đi.</summary>
    public class GiaoDienGonTests
    {
        private static CongTrinh Doc(string tep) => DocGhiMoHinh.DocTep(tep).CongTrinh!;
        public static IEnumerable<object[]> CacMau() => Directory.GetFiles(TroGiup.ThuMucMau, "*.json").Select(f => new object[] { Path.GetFileName(f) });

        [Fact]
        public void MoiOTrangGon_CoThatTrongMoHinh_VaVanConTrongTrangDayDu()
        {
            var nhan = NhanTruong.MacDinh();
            var ct = new CongTrinh { KienTruc = new KienTruc() };
            ct.KhoiNha.ChiaBuoc = new ChiaBuocTuDong();
            var goc = NutTruong.Goc(ct, nhan);
            var o = nhan.TrangGon.Nhom.SelectMany(n => n.Dong).SelectMany(d => d.O).ToList();
            Assert.Contains(KichThuocCoBan.Dai, o);
            Assert.Contains(KichThuocCoBan.Rong, o);
            Assert.Equal(o.Count, o.Distinct().Count());
            Assert.Single(nhan.TrangGon.Nhom, n => n.NhapTang);
            var dayDu = nhan.Trang.SelectMany(t => t.Nhom).Select(n => n.DuongDan).ToList();
            foreach (var dd in o)
            {
                Assert.True(goc.Tim(dd)?.LaODon, dd);
                Assert.Contains(dd.Split('.')[0], dayDu);
            }
        }

        [Theory]
        [MemberData(nameof(CacMau))]
        public void DocKichThuoc_KhongDoiPhuongAn(string tep)
        {
            var ct = Doc(Path.Combine(TroGiup.ThuMucMau, tep));
            string truoc = JsonTuyChon.Ghi(ct);
            Assert.True(KichThuocCoBan.Doc(ct.KhoiNha, KichThuocCoBan.Dai) > 0);
            Assert.True(KichThuocCoBan.Doc(ct.KhoiNha, KichThuocCoBan.Rong) > 0);
            Assert.True(KichThuocCoBan.Doc(ct.KhoiNha, KichThuocCoBan.BuocCot) > 0);
            KichThuocCoBan.PhanKhongHien(ct);
            Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
        }

        [Fact]
        public void KhaiTheoDanhSach_SuaMotO_GiuKichThuocConLai()
        {
            var k = new KhoiNha { Nhip = new() { 24000, 22000, 24000 }, BuocCot = Enumerable.Repeat(7500.0, 8).ToList(), CaoDoDinhCot = 8000 };
            Assert.Equal(60000, KichThuocCoBan.Doc(k, KichThuocCoBan.Dai));
            Assert.Equal(70000, KichThuocCoBan.Doc(k, KichThuocCoBan.Rong));
            Assert.Null(KichThuocCoBan.Ghi(k, KichThuocCoBan.Dai, "75000"));
            Assert.Null(k.BuocCot);
            Assert.Equal((75000.0, 7500.0), (k.ChiaBuoc!.ChieuDaiTong, k.ChiaBuoc.BuocMongMuon));
            Assert.Equal(3, k.Nhip.Count); // sửa chiều dài không đụng tới nhịp khai riêng
            Assert.Null(KichThuocCoBan.Ghi(k, KichThuocCoBan.Nhip, "35000"));
            Assert.Equal(70000, k.ChieuRong);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("0")]
        [InlineData("-6000")]
        [InlineData("")]
        public void NhapSai_BaoLoi_KhongGhi(string chu)
        {
            var k = new KhoiNha { Nhip = new() { 18000 }, ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = 48000 } };
            foreach (var dd in new[] { KichThuocCoBan.Dai, KichThuocCoBan.Rong, KichThuocCoBan.BuocCot }) Assert.NotNull(KichThuocCoBan.Ghi(k, dd, chu));
            Assert.Null(k.ChieuRong);
            Assert.Equal(48000, k.ChiaBuoc.ChieuDaiTong);
        }

        [Fact]
        public void DoiChieuRong_TenMacDinhDoiNgay()
        {
            var pa = new PhuongAnNhap();
            KichThuocCoBan.Ghi(pa.CongTrinh.KhoiNha, KichThuocCoBan.Rong, "33000");
            pa.DanhDauDaSua();
            Assert.Contains("33 × 48", pa.CongTrinh.ThongTin.Ten);
        }

        [Fact]
        public void NhapTrenTrangGon_DungDuocMoHinh_DungKichThuoc()
        {
            var pa = new PhuongAnNhap();
            var k = pa.CongTrinh.KhoiNha;
            Assert.Equal(18000, KichThuocCoBan.Doc(k, KichThuocCoBan.Rong)); // mẫu khai nhịp theo tim trục, ô rộng hiện phủ bì
            KichThuocCoBan.Ghi(k, KichThuocCoBan.Dai, "72000");
            KichThuocCoBan.Ghi(k, KichThuocCoBan.Rong, "30000");
            KichThuocCoBan.Ghi(k, KichThuocCoBan.Nhip, "15000");
            var kq = pa.KiemTra();
            Assert.True(kq.ThanhCong);
            Assert.Equal("2 nhịp × 15 m  ·  12 bước cột × 6 m", KichThuocCoBan.KetQuaChia(kq.MoHinh!));
            Assert.NotNull(KichThuocCoBan.CuaDangDung(kq.MoHinh!, "kienTruc.mauCua.cuaCuon"));
            Assert.Empty(KichThuocCoBan.PhanKhongHien(pa.CongTrinh));
        }
    }
}
