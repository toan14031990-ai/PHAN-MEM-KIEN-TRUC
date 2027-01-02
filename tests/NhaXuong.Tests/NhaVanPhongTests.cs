using System;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Nhà văn phòng đứng riêng: nhập bằng câu mô tả, tự chia nhịp, phòng, sảnh lễ tân, thang, WC.</summary>
    public class NhaVanPhongTests
    {
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.MoHinh != null, string.Join("; ", kq.ThongBao.Select(t => t.ToString())));
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.Loi);
            return kq.MoHinh!;
        }

        private static CongTrinh Nha(double rong, double dai, int tang) =>
            DungTuThongSo.Dung(new ThongSoNhanh { NhaVanPhong = true, BeRong = rong, ChieuDai = dai, SoTangXuong = tang }).CongTrinh;

        [Theory]
        [InlineData("nhà văn phòng 4 tầng 16x42m", true)]
        [InlineData("văn phòng 3 tầng 12x30m", true)]
        [InlineData("cao ốc văn phòng 8 tầng 20x50m", true)]
        [InlineData("nhà xưởng 30x60 có nhà văn phòng 2 tầng", false)]
        [InlineData("nhà xưởng 24x48", false)]
        public void Cau_mo_ta_phan_biet_nha_van_phong_va_nha_xuong(string cau, bool vanPhong) =>
            Assert.Equal(vanPhong, DungTuThongSo.Dung(DocMoTa.Doc(cau).ThongSo).CongTrinh.LaNhaVanPhong);

        [Theory]
        [InlineData(12000)]
        [InlineData(13000)]
        [InlineData(16000)]
        [InlineData(18000)]
        [InlineData(24000)]
        public void Chia_nhip_du_be_rong_va_co_dung_mot_hanh_lang(double rong)
        {
            var n = QuyTacNhaVanPhong.ChiaNhip(rong);
            Assert.Equal(rong, n.Sum(), 3);
            Assert.Single(n, x => x <= QuyTacNhaVanPhong.HanhLangRong);
            Assert.All(n, x => Assert.InRange(x, QuyTacNhaVanPhong.HanhLangHep, QuyTacNhaVanPhong.SauPhongToiDa + 1));
        }

        [Theory]
        [InlineData(12000, 30000, 3)]
        [InlineData(16000, 42000, 4)]
        [InlineData(18000, 24000, 2)]
        [InlineData(24000, 54000, 6)]
        public void Moi_tang_co_hai_thang_hai_wc_hanh_lang_va_phong_khong_chong_nhau(double rong, double dai, int tang)
        {
            var kt = Dung(Nha(rong, dai, tang)).KienTruc;
            Assert.Equal(2, kt.NhieuTang!.Buong.Count);
            for (int t = 1; t <= tang; t++)
            {
                var ph = kt.Phong.Where(p => p.Tang == t).ToList();
                Assert.Equal(2, ph.Count(p => p.LaWc));
                Assert.Single(ph, p => p.LaHanhLang);
                for (int i = 0; i < ph.Count; i++)
                    for (int j = i + 1; j < ph.Count; j++)
                        Assert.False(Math.Min(ph[i].X1, ph[j].X1) - Math.Max(ph[i].X0, ph[j].X0) > 1 && Math.Min(ph[i].Y1, ph[j].Y1) - Math.Max(ph[i].Y0, ph[j].Y0) > 1, $"tầng {t}: {ph[i].Ten} chồng {ph[j].Ten}");
            }
            Assert.All(kt.ThietBiVs.Where(x => x.Loai == LoaiThietBiVs.TieuNam).GroupBy(x => (x.Tang, x.Phong)), g => Assert.InRange(g.Count(), 1, 4));
        }

        [Fact]
        public void Sanh_le_tan_hai_gian_co_ban_quay_ra_cua_vao()
        {
            var kt = Dung(Nha(16000, 42000, 4)).KienTruc;
            var sanh = Assert.Single(kt.Phong, p => p.Ten.StartsWith("SẢNH", StringComparison.Ordinal));
            Assert.InRange(sanh.DienTich, 70, 80);
            var ban = Assert.Single(kt.BanLeTan);
            Assert.Equal(3600, ban.Dai);
            Assert.InRange(ban.Goc.X, sanh.X0, sanh.X1 - 900);
            Assert.InRange(ban.Goc.Y - ban.Dai / 2, sanh.Y0 + 900, sanh.Y1);
            Assert.InRange(ban.Goc.Y + ban.Dai / 2, sanh.Y0, sanh.Y1 - 900);
            // Cửa vào nằm phía trước mặt bàn.
            var cua = Assert.Single(kt.Cua, c => c.LaLoiVao && c.Loai == LoaiCua.CuaDi2Canh);
            Assert.True((cua.Tam.X - ban.Goc.X) * ban.Huong.X > 0);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(3, 3)]
        [InlineData(null, 2)]
        public void So_gian_sanh_theo_o_nhap(int? khai, int gian)
        {
            var ct = Nha(16000, 42000, 4); ct.NhaVanPhong!.SoGianSanh = khai;
            var sanh = Dung(ct).KienTruc.Phong.Single(p => p.Ten.StartsWith("SẢNH", StringComparison.Ordinal));
            Assert.Equal(gian * 6000.0, sanh.X1 - sanh.X0, 0);
        }

        [Fact]
        public void Nha_xuong_khong_co_ban_le_tan() =>
            Assert.Empty(Dung(DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000 }).CongTrinh).KienTruc.BanLeTan);

        [Fact]
        public void Doi_loai_nha_qua_lai_giu_lai_nha_xuong_dang_nhap()
        {
            var pa = new PhuongAnNhap(); pa.CongTrinh.ThongTin.ChuDauTu = "CĐT";
            string truoc = pa.Json();
            pa.DoiLoaiNha(true); Assert.True(pa.CongTrinh.LaNhaVanPhong); Dung(pa.CongTrinh);
            pa.DoiLoaiNha(false); Assert.False(pa.CongTrinh.LaNhaVanPhong);
            Assert.Equal(truoc, pa.Json());
        }

        [Fact]
        public void To_tong_hop_dau_truc_hanh_lang_khong_de_ten_hinh()
        {
            var cac = XemTruoc.TaoTongHop(Dung(Nha(16000, 42000, 4)), ChuanBanVe.MacDinh(), "Tổng hợp tầng 1").Skip(1).ToList();
            Assert.NotEmpty(cac);
            foreach (var to in cac)
            {
                var dau = to.ThucThe.OfType<ChenKhoi>().Where(k => k.TenKhoi == MatBangCoSo.KhoiDauTruc).ToList();
                var ten = to.ThucThe.OfType<Chu>().Where(c => c.Nhom == MatBangCoSo.NhomTieuDeHinh).Select(c => DoDacChu.HopBao(c)).ToList();
                Assert.NotEmpty(dau); Assert.NotEmpty(ten);
                double r = ChuanBanVe.MacDinh().DauTruc.BanKinh * to.TyLe;
                Assert.True(dau.Min(k => k.ViTri.Y) - r > ten.Max(h => h.YMax), to.Ten);
            }
        }

        [Fact]
        public void Khung_thep_bao_loi()
        {
            var ct = Nha(16000, 42000, 4); ct.KhoiNha.LoaiKhung = LoaiKhung.ThepTienChe;
            Assert.Contains(DungMoHinh.Dung(ct).ThongBao, t => t.MucDo == MucDo.Loi);
        }
    }
}
