using System;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Nóc gió theo bản vẽ mẫu "KC NHA XUONG – khung K3": mái dốc 15 %, trụ I160, mái nóc cao hơn mái chính 1330.</summary>
    public class NocGioTests
    {
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.MoHinh != null, string.Join("; ", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }

        private static CongTrinh Mau(double doc = 15) => DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, DoDocMai = doc }).CongTrinh;

        [Fact]
        public void Mau_mac_dinh_co_noc_gio()
        {
            Assert.All(ThuVienMau.MacDinh().Mau, m => Assert.True(DungTuThongSo.Dung(m.ThongSo).CongTrinh.KhoiNha.CuaTroi, m.Ma));
            var m = Dung(new PhuongAnNhap().CongTrinh);
            Assert.Equal(LoaiThongGioMai.NocGio, Assert.Single(m.KienTruc.Mai.CuaTroi).Loai);
            Assert.DoesNotContain(m.KienTruc.Cua, c => c.Loai == LoaiCua.CuaTroi); // không có lá chớp để thống kê
        }

        [Fact]
        public void Tat_noc_gio_thi_mai_lien_ke_ca_khi_da_khai_chi_tiet()
        {
            var ct = Mau();
            ct.KienTruc!.Mai = new MaiKhaiBaoKt { CuaTroi = new CuaTroiKhaiBao { Rong = 3000 } };
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.False(KichThuocCoBan.CoNocGio(ct));
            Assert.Empty(Dung(ct).KienTruc.Mai.CuaTroi);
            KichThuocCoBan.DatNocGio(ct, true);
            Assert.Single(Dung(ct).KienTruc.Mai.CuaTroi);
        }

        [Theory]
        [InlineData("xưởng 24x60m có nóc gió", true)]
        [InlineData("xưởng 24x60m không có nóc gió", false)]
        [InlineData("xưởng 24x60m không nóc gió", false)]
        public void Doc_mo_ta(string cau, bool co) => Assert.Equal(co, DocMoTa.Doc(cau).ThongSo.CuaTroi);

        [Fact]
        public void Kich_thuoc_khop_ban_mau()
        {
            var mai = Dung(Mau()).KienTruc.Mai; var c = Assert.Single(mai.CuaTroi);
            var g = HinhNocGio.Dung(c, mai).Where(x => x.Ben > 0).GroupBy(x => x.Phan).ToDictionary(x => x.Key, x => x.First());
            double Dai((double Y, double Z) a, (double Y, double Z) b) => Math.Sqrt(Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
            // Số đo trên bản mẫu: trụ 1143, đoạn treo 600, đầu kèo nóc cách tim 1846, tim chân trụ cách tim 831.
            var tru = g[PhanNocGio.Tru].Bien;
            Assert.InRange(Dai(tru[0], tru[1]), 1123, 1163);
            Assert.InRange(Dai(g[PhanNocGio.DiemTreo].Bien[0], g[PhanNocGio.DiemTreo].Bien[1]), 590, 610);
            Assert.Equal(1846, g[PhanNocGio.KeoNoc].Bien[1].Y - c.YTim, 0);
            Assert.InRange(HinhNocGio.TimTru(c), 820, 840);
            Assert.Equal(1330, g[PhanNocGio.KeoNoc].Bien[0].Z - mai.Zt(c.YTim), 3);
        }

        [Theory]
        [InlineData(8, null, null)]
        [InlineData(15, null, null)]
        [InlineData(20, 1200.0, 900.0)]
        [InlineData(10, 4000.0, 2000.0)]
        public void Diem_so_le_chan_mua_ma_van_ho(double doc, double? rong, double? cao)
        {
            var ct = Mau(doc);
            ct.KienTruc!.Mai = new MaiKhaiBaoKt { CuaTroi = new CuaTroiKhaiBao { Rong = rong, Cao = cao } };
            var mai = Dung(ct).KienTruc.Mai; var c = Assert.Single(mai.CuaTroi);
            var g = HinhNocGio.Dung(c, mai).Where(x => x.Ben > 0).ToList();
            var diem = g.Single(x => x.Phan == PhanNocGio.TonDiem).Bien; var chan = g.Single(x => x.Phan == PhanNocGio.TonChan).Bien;
            double dDiem = diem.Min(p => p.Y), dChan = chan.Max(p => p.Y);
            Assert.True(diem.Min(p => p.Z) < chan.Max(p => p.Z), "chân diềm treo phải thấp hơn đỉnh tôn chân");
            Assert.True(diem.Min(p => p.Z) - mai.Zs(dDiem) > 100, "phải còn khe dưới diềm treo");
            Assert.True(dDiem - dChan > 200, "phải còn khe giữa hai lớp tôn");
            Assert.True(c.ZDinh - mai.DoDoc / 100 * c.Rong / 2 - chan.Max(p => p.Z) > 200, "phải còn khe trên tôn chân");
        }

        [Fact]
        public void Noc_gio_qua_nho_thi_bao_loi()
        {
            var ct = Mau();
            ct.KienTruc!.Mai = new MaiKhaiBaoKt { CuaTroi = new CuaTroiKhaiBao { Cao = 500 } };
            Assert.Contains(DungMoHinh.Dung(ct).ThongBao, t => t.ToString()!.Contains("Nóc gió cao"));
        }

        [Fact]
        public void SketchUp_co_khung_moi_truc_va_khong_con_cua_troi_la_chop()
        {
            var ct = Mau();
            var m = Dung(ct);
            string Ten(CanhSketchUp c) => string.Join("|", c.BanSao.Select(b => b.Ten));
            var co = DungCanh.Dung(m);
            Assert.Equal(m.KetCau.KhungNgang.Count, co.BanSao.Count(b => b.Ten == "Khung nóc gió"));
            Assert.Contains("Tôn nóc gió", Ten(co));
            KichThuocCoBan.DatNocGio(ct, false);
            Assert.DoesNotContain("nóc gió", Ten(DungCanh.Dung(Dung(ct))));
        }
    }
}
