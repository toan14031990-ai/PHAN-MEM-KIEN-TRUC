using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mặt bằng theo bản vẽ mẫu xưởng 78 × 33 m và tên layer theo bộ lệnh NT của phần mềm PCCC.</summary>
    public class MatBangTheoMauTests
    {
        private static MoHinhDaDung Dung(LoaiKhung loai)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau5_btct_2tang_78x33.json")).CongTrinh!;
            ct.KhoiNha.LoaiKhung = loai;
            if (loai == LoaiKhung.ThepTienChe) { ct.KhoiNha.NhieuTang = null; ct.KhoiNha.CaoDoDinhCot = 8000; }
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        private static string LopXuat(ChuanBanVe c, string ten) => c.Layer.Single(l => l.Ten == ten).TenXuat!;

        [Fact]
        public void TenLayer_TheoBoLenhNT_PhanMemPccc()
        {
            var c = ChuanBanVe.MacDinh();
            Assert.Equal("NT-TUONG", LopXuat(c, "KT-TUONG"));
            Assert.Equal("NT-TUONG", LopXuat(c, "KT-TUONG-BAO"));
            Assert.Equal("NT-COT", LopXuat(c, "KT-COT"));
            Assert.Equal("NT-VACH PANEL", LopXuat(c, "KT-VACH-PANEL"));
            Assert.Equal("NT-VACH KHAC", LopXuat(c, "KT-VACH-KHAC"));
            Assert.Equal("NT-TRUC", LopXuat(c, "KT-TRUC"));
            Assert.Equal("NT-CUA", LopXuat(c, "KT-CUA"));
            Assert.Equal("NT-CUA CUON", LopXuat(c, "KT-CUA-CUON"));
            Assert.Equal("NT-CUA SO", LopXuat(c, "KT-CUA-SO"));
            // Lớp NT- chỉ chứa đúng loại đối tượng của nó, không lẫn chữ, kích thước.
            Assert.DoesNotContain(c.Layer, l => l.TenXuat!.StartsWith("NT-") && (l.Ten.Contains("DIM") || l.Ten.Contains("CHU") || l.Ten.Contains("KICHTHUOC")));
        }

        [Fact]
        public void BuocCot_ChiaDeuTheoChieuDai()
        {
            var truc = Dung(LoaiKhung.Btct).LuoiTruc.TrucNgangChinh.Select(t => t.ToaDo).ToList();
            Assert.Equal(9, truc.Count);
            // 78 m phủ bì tường: các bước giữa đều nhau, trục biên lùi vào 220 như bản vẽ mẫu.
            var buoc = truc.Zip(truc.Skip(1), (a, b) => b - a).ToList();
            Assert.All(buoc.Skip(1).Take(6), d => Assert.Equal(9750, d, 3));
            Assert.Equal(9530, buoc[0], 3);
            Assert.Equal(9530, buoc[7], 3);
        }

        [Fact]
        public void VungNhanDang_XuongVaThangBo_LaDaTuyenKin()
        {
            var m = Dung(LoaiKhung.Btct); var c = ChuanBanVe.MacDinh();
            var to = new MatBangKienTruc(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Tao();
            var xuong = Assert.Single(to.ThucThe.OfType<DaTuyen>(), d => d.Lop == "KT-VUNG-XUONG");
            Assert.True(xuong.Kin);
            Assert.Equal(78000, xuong.Dinh.Max(p => p.X) - xuong.Dinh.Min(p => p.X), 3);
            Assert.Equal(33000, xuong.Dinh.Max(p => p.Y) - xuong.Dinh.Min(p => p.Y), 3);
            Assert.Equal(m.KienTruc.NhieuTang!.Buong.Count, to.ThucThe.OfType<DaTuyen>().Count(d => d.Lop == "KT-THANG-BAO"));
            // Bảng ký hiệu vật liệu không được nằm trên lớp tường, kẻo phần mềm PCCC nhận nhầm thành tường.
            Assert.All(to.ThucThe.OfType<DaTuyen>().Where(d => d.Lop is "KT-TUONG" or "KT-TUONG-BAO"),
                d => Assert.All(d.Dinh, p => Assert.InRange(p.Y, -1000, 34000)));
        }

        [Theory]
        [InlineData(LoaiKhung.Btct)]
        [InlineData(LoaiKhung.ThepTienChe)]
        public void ChonLoaiCot_DoiKyHieuCot(LoaiKhung loai)
        {
            var m = Dung(loai);
            var to = new MatBangKienTruc(m, ChuanBanVe.MacDinh(), new TuyChonMatBang { Ngay = "01/01/2027" }).Tao();
            bool coHatchBt = to.Khoi.Values.SelectMany(k => k.ThucThe).Concat(to.ThucThe).Any(e => e.Lop == "KT-COT-HATCH");
            Assert.Equal(loai == LoaiKhung.Btct, coHatchBt);
        }

        [Fact]
        public void DauTruc_LaBlockCoThuocTinh()
        {
            var to = new MatBangKienTruc(Dung(LoaiKhung.Btct), ChuanBanVe.MacDinh(), new TuyChonMatBang { Ngay = "01/01/2027" }).Tao();
            var ten = to.ThucThe.OfType<ChenKhoi>().Where(k => k.TenKhoi == "K.H TRUC").Select(k => k.ThuocTinh!.NoiDung).ToList();
            Assert.Equal(new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C", "D" }, ten.OrderBy(x => x, StringComparer.Ordinal));
        }
    }
}
