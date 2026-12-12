using System.Collections.Generic;
using System.Linq;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.Tests
{
    public class KhopVatTuTests
    {
        private static readonly DanhMucVatTu Dm = DanhMucVatTu.MacDinh();

        private static DongGia Khop(string ten, string dv, string qc = "", string nhom = "", Dictionary<string, string>? td = null, double gia = 1000)
        {
            var d = new DongGia { TenGoc = ten, TenChuan = ten, QuyCach = qc, DonVi = VanBan.ChuanHoaDonVi(dv), Nhom = nhom, GiaTruocThue = gia };
            new KhopVatTu(Dm, td).Khop(d);
            return d;
        }

        [Fact]
        public void DanhMucMacDinh_DocDuVaMaKhongTrung()
        {
            Assert.True(Dm.Muc.Count >= 70);
            Assert.Equal(Dm.Muc.Count, Dm.Muc.Select(m => m.Ma).Distinct().Count());
            Assert.All(Dm.Muc, m => Assert.NotEmpty(m.BatBuoc));
        }

        [Theory]
        [InlineData("Xi măng PCB40 Nghi Sơn", "kg", "", "XM.PCB40")]
        [InlineData("Xi măng Bút Sơn PC 30", "tấn", "", "XM.PCB30")]
        [InlineData("Xi măng trắng PCB40", "kg", "", "XM.TRANG")]
        [InlineData("Cát vàng", "m3", "", "CAT.VANG")]
        [InlineData("Cát đen san lấp", "m3", "", "CAT.SANLAP")]
        [InlineData("Cát xây trát", "m3", "", "CAT.XAY")]
        [InlineData("Đá 1 x 2", "m3", "", "DA.1X2")]
        [InlineData("Đá dăm 4x6", "m3", "", "DA.4X6")]
        [InlineData("Đá hộc", "m3", "", "DA.HOC")]
        [InlineData("Gạch đặc tuynel A1", "viên", "220x105x60", "GACH.DAC")]
        [InlineData("Gạch rỗng 2 lỗ", "1000 viên", "", "GACH.RONG")]
        [InlineData("Gạch không nung xi măng cốt liệu", "viên", "", "GACH.BLOCK")]
        [InlineData("Gạch đặc không nung", "viên", "", "GACH.BLOCK")]
        [InlineData("Thép cuộn Ø6", "kg", "", "THEP.CUON")]
        [InlineData("Thép vằn", "kg", "D10 CB300-V", "THEP.D10")]
        [InlineData("Thép thanh vằn phi 25", "tấn", "", "THEP.D25")]
        [InlineData("Thép hình I200", "kg", "", "THEP.HINH")]
        [InlineData("Thép hộp mạ kẽm 40x80", "kg", "", "THEP.HOP")]
        [InlineData("Xà gồ Z200 mạ kẽm", "kg", "", "XAGO")]
        [InlineData("Bu lông M16x60", "cái", "", "BULONG")]
        [InlineData("Bu lông neo M24", "cái", "", "BULONG.NEO")]
        [InlineData("Tôn mạ màu sóng vuông dày 0,45mm", "m2", "", "TON.045")]
        [InlineData("Tôn lạnh", "m2", "dày 0,40 mm", "TON.040")]
        [InlineData("Tấm panel PU dày 50", "m2", "", "PANEL.PU")]
        [InlineData("Bê tông thương phẩm M300", "m3", "", "BT.M300")]
        [InlineData("Bê tông thương phẩm B20", "m3", "", "BT.M250")]
        [InlineData("Sơn chống rỉ", "kg", "", "SON.CHONGGI")]
        [InlineData("Cửa cuốn tấm liền", "m2", "", "CUA.CUON")]
        [InlineData("Ống uPVC D90", "m", "", "ONG.PVC")]
        public void KhopChacChan(string ten, string dv, string qc, string ma)
        {
            var d = Khop(ten, dv, qc);
            Assert.Equal(TrangThaiKhop.ChacChan, d.TrangThai);
            Assert.Equal(ma, d.MaNoiBo);
        }

        [Fact]
        public void QuyDoiGiaTheoDonViDinhMuc()
        {
            var d = Khop("Xi măng PCB40", "tấn", gia: 1_580_000);
            Assert.Equal("kg", d.DonViDinhMuc);
            Assert.Equal(1580, d.GiaQuyDoi);
            var g = Khop("Gạch rỗng 2 lỗ", "1.000 viên", gia: 1_150_000);
            Assert.Equal(1150, g.GiaQuyDoi);
        }

        [Fact]
        public void DongChiCoQuyCach_DungNguCanhNhom()
        {
            var d = Khop("D12", "kg", nhom: "III. THÉP XÂY DỰNG › Thép Hòa Phát CB300-V");
            Assert.Equal("THEP.D12", d.MaNoiBo);
        }

        [Fact]
        public void NhieuVatTuNgangNhau_CanChon()
        {
            var d = Khop("Thép vằn D16 - D22", "kg");
            Assert.Equal(TrangThaiKhop.CanChon, d.TrangThai);
            Assert.Equal("", d.MaNoiBo);
            Assert.Contains(d.GoiY, g => g.Ma == "THEP.D16");
            Assert.Contains(d.GoiY, g => g.Ma == "THEP.D22");
        }

        [Fact]
        public void DonViKhongQuyDoiDuoc_CanChon()
        {
            var d = Khop("Xi măng PCB40", "bao");
            Assert.Equal(TrangThaiKhop.CanChon, d.TrangThai);
            Assert.Contains("đơn vị", d.GhiChuKhop);
            Assert.Equal("XM.PCB40", d.GoiY[0].Ma);
        }

        [Fact]
        public void GanDung_GoiYNhungKhongTuGan()
        {
            var d = Khop("Panel cách nhiệt", "m2");
            Assert.Equal(TrangThaiKhop.CanChon, d.TrangThai);
            Assert.NotEmpty(d.GoiY);
            Assert.StartsWith("PANEL", d.GoiY[0].Ma);
        }

        [Fact]
        public void KhongThuocDanhMuc()
        {
            var d = Khop("Bồn cầu một khối", "bộ", "Inax AC-959");
            Assert.Equal(TrangThaiKhop.KhongKhop, d.TrangThai);
            Assert.Equal("Bồn cầu một khối", d.TenChuan);
        }

        [Fact]
        public void TuDienNguoiDung_UuTienTruoc()
        {
            var td = new Dictionary<string, string> { [KhopVatTu.KhoaTuDien("Thép vằn D16 - D22", "", "kg")] = "THEP.D20" };
            var d = Khop("Thép vằn D16 - D22", "kg", td: td);
            Assert.Equal(TrangThaiKhop.NguoiDungChon, d.TrangThai);
            Assert.Equal("THEP.D20", d.MaNoiBo);
        }

        [Fact]
        public void DanhMucTuTep()
        {
            var dm = DanhMucVatTu.Doc("ma,ten_chuan,don_vi,nhom,tu_khoa\nX1,Vật tư X,m2,Nhóm,tam x & !loai bo\n");
            var d = new DongGia { TenGoc = "Tấm X loại 1", DonVi = "m2", GiaTruocThue = 1 };
            new KhopVatTu(dm).Khop(d);
            Assert.Equal("X1", d.MaNoiBo);
            var e = new DongGia { TenGoc = "Tấm X loại bỏ", DonVi = "m2", GiaTruocThue = 1 };
            new KhopVatTu(dm).Khop(e);
            Assert.NotEqual("X1", e.MaNoiBo);
        }
    }
}
