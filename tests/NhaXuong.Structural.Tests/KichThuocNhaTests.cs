using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Structural.HoSo;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Nhà cỡ lạ (rất ngắn, rất dài, rất rộng, mái rất dốc, nhiều tầng): bản vẽ vẫn nằm gọn trong khổ, không đè chữ.</summary>
    public class KichThuocNhaTests
    {
        private static CongTrinh Nha(double rong, double dai, double cao = 7000, double doc = 10, int tangXuong = 0, int tangVp = 0) =>
            DungTuThongSo.Dung(new ThongSoNhanh
            {
                LoaiKhung = LoaiKhung.ThepTienChe, BeRong = rong, ChieuDai = dai, Buoc = 6000, CaoDoDinhCot = cao, DoDocMai = doc,
                CuaTroi = true, TuongChanMai = true,
                SoTangXuong = tangXuong > 1 ? tangXuong : null, ChieuCaoTangXuong = tangXuong > 1 ? cao / tangXuong : null,
                SoTangVanPhong = tangVp > 0 ? tangVp : null,
            }).CongTrinh;

        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var d = DungMoHinh.Dung(ct, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
            Assert.True(d.ThanhCong, string.Join("\n", d.ThongBao));
            return d.MoHinh!;
        }

        private static void BoHoSoSach(MoHinhDaDung m, bool ketCau)
        {
            var c = ChuanBanVe.MacDinh();
            var xep = new XepHoSo(m, c, ketCau ? CauHinhHoSo.MacDinhKetCau() : CauHinhHoSo.MacDinh(), null, "26/12/2026", ketCau: ketCau);
            var loi = KiemTraHoSo.KiemTra(xep.Tao(), c, xep.VungDung, xep.OKhungTen);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
        }

        [Theory]
        [InlineData(24000, 6000, 7000, 10, 0)]
        [InlineData(24000, 9000, 7000, 10, 0)]
        [InlineData(10000, 48000, 7000, 10, 0)]
        [InlineData(24000, 48000, 7000, 10, 1)]
        [InlineData(150000, 72000, 7000, 10, 0)]
        public void KienTruc_CoLa_TrinhBaySach(double rong, double dai, double cao, double doc, int tangVp) =>
            BoHoSoSach(Dung(Nha(rong, dai, cao, doc, 0, tangVp)), false);

        [Theory]
        [InlineData(24000, 300000, 7000, 10, 0)]
        [InlineData(24000, 500000, 7000, 10, 0)]
        [InlineData(150000, 72000, 7000, 10, 0)]
        [InlineData(24000, 48000, 7000, 50, 0)]
        [InlineData(36000, 60000, 25000, 10, 5)]
        public void KetCau_CoLa_TrinhBaySach(double rong, double dai, double cao, double doc, int tang) =>
            BoHoSoSach(Dung(Nha(rong, dai, cao, doc, tang)), true);

        /// <summary>Nhà anh Toản đang nhập: thép 2 tầng 18 × 48 m, đỉnh cột +14, chọn cột vát.</summary>
        [Fact]
        public void NhaHaiTang18x48_CotVat_TinhDat_HaiBoBanVeSach()
        {
            var ct = Nha(18000, 48000, 14000, 10, 2);
            ct.KhoiNha.KieuCotThep = KieuCotThep.Vat;
            string tep = Path.Combine(Path.GetTempPath(), $"n2t_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(ct));
            try
            {
                var kq = ThietKeTongHop.Chay(tep, "26/12/2026", "TM.pdf");
                Assert.True(kq.Dat);
                var m = Dung(DocGhiMoHinh.DocChuoi(kq.JsonDaThietKe).CongTrinh!);
                BoHoSoSach(m, true);
                BoHoSoSach(m, false);
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Văn phòng một tầng không có tầng trên: không chừa ô thang bộ.</summary>
        [Fact]
        public void VanPhongMotTang_KhongCoOThang()
        {
            var kt = Dung(Nha(24000, 48000, tangVp: 1)).KienTruc;
            Assert.Empty(kt.OThang);
        }

        /// <summary>Nhà dài 100 m có đủ cửa: dải một ô lưới sát mép không phải là chỗ người đứng, không được báo quá đường thoát nạn.</summary>
        [Fact]
        public void NhaDai100m_KhongBaoNhamDuongThoatNan() =>
            Assert.DoesNotContain(RaSoatTieuChuan.Chay(Dung(Nha(24000, 100000))).Loi, x => x.Ma == "TN-06");
    }
}
