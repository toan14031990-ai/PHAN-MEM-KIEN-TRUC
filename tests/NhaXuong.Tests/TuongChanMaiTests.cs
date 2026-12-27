using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Tường chắn mái theo mặt cắt mẫu: tấm bao che kéo cao hơn mái, máng xối nằm trong tường, ống đứng ngoài nhà, tôn úp đỉnh 28/145/175.</summary>
    public class TuongChanMaiTests
    {
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.MoHinh != null, string.Join("; ", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }

        private static CongTrinh Nha(double rong = 24000, double doc = 15, double h = 8000) =>
            DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { rong }, ChieuDai = 48000, DoDocMai = doc, CaoDoDinhCot = h }).CongTrinh;

        [Fact]
        public void Phuong_an_moi_mac_dinh_co_va_bo_tich_thi_mat()
        {
            var ct = Nha();
            Assert.True(KichThuocCoBan.CoChanMai(ct));
            Assert.All(ThuVienMau.MacDinh().Mau, m => Assert.True(KichThuocCoBan.CoChanMai(DungTuThongSo.Dung(m.ThongSo).CongTrinh), m.Ma));
            var co = Dung(ct);
            Assert.NotNull(co.KienTruc.Mai.ChanMai);
            Assert.NotEmpty(co.KetCau.ChanMai!.TruDs);
            KichThuocCoBan.DatChanMai(ct, false);
            var khong = Dung(ct);
            Assert.Null(khong.KienTruc.Mai.ChanMai);
            Assert.Null(khong.KetCau.ChanMai);
            Assert.DoesNotContain(khong.KetCau.ThongKeThepHinh, d => d.Nhom == "Tường chắn mái");
            Assert.DoesNotContain(DungCanh.Dung(khong).BanSao, b => b.Ten.Contains("chắn mái"));
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void Tep_cu_khong_khai_thi_giu_nguyen_mai(string ten)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ten + ".json")).CongTrinh!;
            Assert.False(KichThuocCoBan.CoChanMai(ct));
            Assert.Null(Dung(ct).KienTruc.Mai.ChanMai);
        }

        [Theory]
        [InlineData("Nhà xưởng 24x48m cao 8m", true)]
        [InlineData("Nhà xưởng 24x48m cao 8m có tường chắn mái", true)]
        [InlineData("Nhà xưởng 24x48m cao 8m không có tường chắn mái", false)]
        [InlineData("Nhà xưởng 24x48m cao 8m không tường chắn mái", false)]
        public void Doc_mo_ta(string cau, bool co) => Assert.Equal(co, KichThuocCoBan.CoChanMai(DungTuThongSo.Dung(DocMoTa.Doc(cau).ThongSo).CongTrinh));

        [Fact]
        public void Kich_thuoc_theo_ban_mau()
        {
            var m0 = Dung(Nha(60000, 10, 20000)); var mai = m0.KienTruc.Mai; double B = m0.LuoiTruc.ChieuRong; var c = mai.ChanMai!;
            Assert.Equal(28, TuongChanMaiDinhVi.UpNho);
            Assert.Equal(new[] { 145.0, 175.0 }, new[] { c.ZDinh - c.UpDinh[0].Z, c.ZDinh - c.UpDinh[3].Z });
            Assert.All(mai.MangXoi, m => { Assert.Equal(640, m.Rong); Assert.InRange(m.Sau, 150, 230); Assert.Equal(m.Sau + 330, m.SauTuong); }); // thành phía mái thấp hơn 230 khi xà gồ mái thấp
            Assert.All(mai.Ong, o => { Assert.Equal(140, o.DuongKinh); Assert.NotNull(o.HopThu); Assert.True(o.Y < 0 || o.Y > B, "ống đứng ở ngoài nhà"); });
            // Tường che kín tôn ở nóc.
            Assert.True(c.ZDinh >= mai.Zt(B / 2) + mai.DayMaiDung - 1);
            Assert.Equal(0, c.Cao % 100, 6);
        }

        [Fact]
        public void Nhap_chieu_cao_thi_theo_so_nhap()
        {
            var ct = Nha(); ct.KienTruc!.Mai!.CaoTuongChanMai = 1500;
            Assert.Equal(1500, Dung(ct).KienTruc.Mai.ChanMai!.Cao);
        }

        [Fact]
        public void Tru_hoi_khong_thua_hon_buoc_khung()
        {
            var m = Dung(Nha(60000, 10, 12000)); var k = m.KetCau.ChanMai!;
            foreach (var dau in k.TruDs.Where(ChanMaiKc.TruHoi).GroupBy(t => Math.Round(t.X0)))
            {
                var y = dau.Select(t => t.Y0).Concat(k.TruDs.Where(t => !ChanMaiKc.TruHoi(t)).Select(t => t.Y0).Distinct()).OrderBy(v => v).ToList();
                // Gần nóc tường chỉ cao hơn kèo dưới 300 mm: không có trụ, xà gồ bắt thẳng vào kèo.
                Assert.All(y.Skip(1).Zip(y, (b, a) => (A: a, B: b)).Where(q => k.ViTri.ZDinh - m.KienTruc.Mai.Zt(Math.Min(30000, q.B)) > 700), q => Assert.InRange(q.B - q.A, 500, k.Buoc + 1));
            }
        }

        [Fact]
        public void Bu_long_hai_bang_cung_so()
        {
            var m = Dung(Nha());
            var hinh = m.KetCau.ThongKeThepHinh.Where(d => d.Nhom == "Tường chắn mái" && d.CauKien.StartsWith("Bu lông")).Sum(d => d.SoLuong);
            Assert.True(hinh > 0);
            Assert.Equal(hinh, new NhaXuong.Drawing.BanVe.KetCau.HinhHocKhungKc(m).ThongKeBuLong().Where(d => d.HangMuc.StartsWith("Tường chắn mái")).Sum(d => d.SoLuong));
        }

        [Fact]
        public void Mo_hinh_3D_IFC_va_SketchUp_co_tuong_chan_mai()
        {
            var m = Dung(Nha()); var m3 = DungMoHinh3D.Dung(m); var c = m.KienTruc.Mai.ChanMai!;
            Assert.Equal(c.ZDinh, m3.Loai<Tuong3D>().Where(w => w.Nhom != NhomPhanTu.TonNocGio).SelectMany(w => w.Dinh).Max(d => d.Z), 0);
            var tru = m3.Loai<Thanh3D>().Where(t => t.Ma.Contains("CHANMAI", StringComparison.OrdinalIgnoreCase) || t.Ma.Contains("TCM")).ToList();
            Assert.True(tru.Count >= m.KetCau.ChanMai!.TruDs.Count, string.Join(",", m3.Loai<Thanh3D>().Select(t => t.Ma.Split('/')[0]).Distinct()));
            var ifc = NhaXuong.Ifc.GhiIfc.Ghi(m3, "a.ifc");
            Assert.All(tru, p => Assert.True(ifc.GlobalId.ContainsKey(p.Ma), p.Ma));
            var sk = DungCanh.Dung(m);
            Assert.Equal(4, sk.BanSao.Count(b => b.Ten == "Úp đỉnh tường chắn mái"));
            Assert.Equal(m.KienTruc.Mai.Ong.Count, sk.BanSao.Count(b => b.Ten.StartsWith("Hộp thu ")));
            Assert.DoesNotContain(sk.BanSao, b => b.Ten == "Nẹp đầu mái");
        }
    }
}
