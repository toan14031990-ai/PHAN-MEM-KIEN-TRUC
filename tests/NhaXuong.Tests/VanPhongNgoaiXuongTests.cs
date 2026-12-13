using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    public class VanPhongNgoaiXuongTests
    {
        private static MoHinhDaDung Dung(MatGhepVanPhong mat)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau3_btct_18x54_van_phong.json")).CongTrinh!;
            var vp = ct.KhoiVanPhong!;
            vp.ViTri = ViTriKhoiVanPhong.NgoaiXuong; vp.MatGhep = mat;
            vp.DenTrucNgang = ""; vp.DenTrucDoc = ""; vp.Dai = 12000; vp.Rong = 9000;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi)));
            return kq.MoHinh!;
        }

        [Theory]
        [InlineData(MatGhepVanPhong.MatTruoc)]
        [InlineData(MatGhepVanPhong.MatSau)]
        [InlineData(MatGhepVanPhong.HoiDau)]
        [InlineData(MatGhepVanPhong.HoiCuoi)]
        public void VanPhongNgoai_NamNgoaiXuong_CoLuoiCotRieng_KheLun(MatGhepVanPhong mat)
        {
            var m = Dung(mat);
            var v = m.KienTruc.VungVanPhong!;
            Assert.True(v.NgoaiXuong);
            double L = m.LuoiTruc.ChieuDai, B = m.LuoiTruc.ChieuRong;
            // Hộp văn phòng nằm ngoài lưới xưởng, áp vào đúng một mặt.
            Assert.True(v.X1 <= 1 || v.X0 >= L - 1 || v.Y1 <= 1 || v.Y0 >= B - 1);
            var cotVp = m.Cot.Where(c => c.Loai == LoaiCot.VanPhong).ToList();
            Assert.Equal(v.TrucNgang.Count * v.TrucDoc.Count, cotVp.Count);
            // Cột văn phòng không nằm trong lưới xưởng (tách bằng khe lún).
            Assert.All(cotVp, c => Assert.True(c.X < -1 || c.X > L + 1 || c.Y < -1 || c.Y > B + 1));
            Assert.True(v.LuiHangSatXuong >= m.CongTrinh.KhoiVanPhong!.KheLun);
            // Tường văn phòng không xây ở mặt ghép (dùng tường bao xưởng), có vách kính mặt tiền.
            Assert.Contains(m.KienTruc.Cua, c => c.VatLieu.Contains("Vách kính"));
            // Kết cấu: sàn mái văn phòng riêng.
            Assert.Equal(m.CongTrinh.KhoiVanPhong!.SoTang, m.KetCau.SanVanPhong.Count);
        }
    }
}
