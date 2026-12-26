using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe.KetCau;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Cột biên vát (khoiNha.kieuCotThep = Vat): nhập, dựng mô hình, chân cột, 3D, khối lượng, bản vẽ.</summary>
    public class CotVatTests
    {
        private static CongTrinh Xuong(double nhip = 24000)
        {
            var ct = TroGiup.XuongThep(nhip);
            ct.KhoiNha.KieuCotThep = KieuCotThep.Vat;
            ct.KetCau = new KetCauKhaiBao { CotBien = new TietDienIKhaiBao { H = 650, B = 300, Tw = 6, Tf = 12 }, CotBienHChan = 300 };
            return ct;
        }

        [Theory]
        [InlineData("Xưởng 24x72m bước 6m cao 8m, cột vát", true)]
        [InlineData("Xưởng 24x72m bước 6m cao 8m, cột thép chéo", true)]
        [InlineData("Xưởng 24x72m bước 6m cao 8m, khung thép", false)]
        public void MoTa_NhanRaCotVat(string moTa, bool vat) => Assert.Equal(vat, DocMoTa.Doc(moTa).ThongSo.KieuCotThep == KieuCotThep.Vat);

        [Fact]
        public void MepNgoaiDung_ChanDoiTheoTimChan_GhiDocLaiGiuNguyen()
        {
            var ct = Xuong();
            var tep = Path.GetTempFileName();
            try { DocGhiMoHinh.GhiTep(ct, tep); ct = DocGhiMoHinh.DocTep(tep).CongTrinh!; } finally { File.Delete(tep); }
            Assert.Equal(300, ct.KetCau!.CotBienHChan);
            var m = DungMoHinh.Dung(ct).MoHinh!; var kc = m.KetCau;
            Assert.Equal("I300~650x300x6x12", kc.TenCotBien);
            var cot = kc.Cot.Where(c => c.Cot.Loai == NhaXuong.Core.CauHinh.LoaiCot.Bien).ToList();
            Assert.NotEmpty(cot);
            foreach (var c in cot)
            {
                int ngoai = c.Cot.Y < 12000 ? -1 : 1;
                double mepDau = c.Cot.Y + ngoai * c.TietDien.H / 2;
                Assert.Equal(mepDau, c.YChan + ngoai * c.TdChan.H / 2, 6);
                double giua = (c.ZChan + c.ZHetVat) / 2;
                Assert.Equal(mepDau, c.YTai(giua) + ngoai * c.TdTai(giua).H / 2, 6);
                Assert.Equal(475, c.TdTai(giua).H, 6);
                Assert.Equal(c.TietDien.H, c.TdTai(c.ZHetVat + 1).H, 6);
                // bản đế đủ rộng cho tiết diện chân, nhỏ hơn đầu cột; cổ móng đúng dưới chân cột
                Assert.InRange(c.ChanCot!.BanDeH, 300, 649);
                Assert.Contains(kc.Mong, q => Math.Abs(q.X - c.Cot.X) < 1 && Math.Abs(q.Y - c.YChan) < kc.TimLoaiMong(q.Ma)!.By / 2);
            }
            Assert.All(kc.Cot.Where(c => c.Cot.Loai != NhaXuong.Core.CauHinh.LoaiCot.Bien), c => Assert.Null(c.TietDienChan));
        }

        [Fact]
        public void MoHinh3D_DoanVatNoiLienDoanDau_KhoiLuongTheoTrungBinh()
        {
            var m = DungMoHinh.Dung(Xuong()).MoHinh!; var kc = m.KetCau;
            var m3 = DungMoHinh3D.Dung(m);
            var duoi = m3.PhanTu.OfType<Thanh3D>().First(t => t.Ma.StartsWith("COT/") && t.Vat);
            var tren = m3.PhanTu.OfType<Thanh3D>().Single(t => t.Ma == duoi.Ma + "/DAU");
            Assert.Equal((300, 650), (duoi.TdDau.H, duoi.TdCuoi.H));
            Assert.Equal(duoi.Cuoi.Z, tren.Dau.Z, 6);
            Assert.False(tren.Vat);
            var dong = Assert.Single(kc.ThongKeThepHinh, d => d.TietDien == kc.TenCotBien);
            double kg = kc.Cot.Where(x => x.TietDienChan != null).Sum(x => (x.TdChan.KgM + x.TietDien.KgM) / 2 * (x.ZHetVat - x.ZChan) / 1000 + x.TietDien.KgM * (x.ZDinh - x.ZHetVat) / 1000);
            Assert.InRange(dong.TongKg / kg, 0.999, 1.001);
            Assert.True(dong.TongKg < 0.95 * kc.Cot.Where(x => x.TietDienChan != null).Sum(x => x.TietDien.KgM * x.ChieuDai / 1000));
        }

        [Fact]
        public void BanVe_CauKienCot_BungHinhThang_KhongDoiLienKetKeo()
        {
            var hh = new HinhHocKhungKc(DungMoHinh.Dung(Xuong()).MoHinh!);
            var ct2 = Xuong(); ct2.KhoiNha.KieuCotThep = KieuCotThep.ToHop;
            var deu = new HinhHocKhungKc(DungMoHinh.Dung(ct2).MoHinh!);
            var cot = Assert.Single(hh.DanhSachCauKien(), k => k.Loai == "CỘT");   // hai cột biên đối xứng gộp một mã
            Assert.Equal(2, cot.Ma.Count);
            var bung = cot.Tam.Single(t => t.Ma == "3");
            Assert.Contains("276 → 626", bung.Ten);
            Assert.InRange(bung.RongTb!.Value, 451, 520);
            Assert.True(cot.Tam.Single(t => t.Ma == "2").Dai > cot.Tam.Single(t => t.Ma == "1").Dai);   // cánh trong xiên dài hơn
            Assert.Equal(deu.LienKetCotKeo(deu.Cots[0], 1).Hang, hh.LienKetCotKeo(hh.Cots[0], 1).Hang);
            Assert.Equal(deu.Cots[0].Phai, hh.Cots[0].Phai, 6);
            var b = hh.BienCot(hh.Cots[0]);
            Assert.Equal(b.Trai(b.Z0), b.Trai(9000), 6);
            Assert.Equal(300, b.Phai(b.Z0) - b.Trai(b.Z0), 6);
        }

        [Fact]
        public void GhiChuCanhOLoaiCot_ChiHienKhiChonVatMaKhongDungDuoc()
        {
            var ct = Xuong();
            Assert.Equal("", CotVat.GhiChuKhongDung(ct));
            ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = 2 };
            Assert.Contains("nhà nhiều tầng", CotVat.GhiChuKhongDung(ct));
            Assert.Contains("THÉP I", CotVat.GhiChuKhongDung(ct));
            ct.KhoiNha.KieuCotThep = KieuCotThep.ToHop;
            Assert.Equal("", CotVat.GhiChuKhongDung(ct));
        }

        [Fact]
        public void CoCauTruc_BaoVaDungCotDeu()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            ct.KhoiNha.KieuCotThep = KieuCotThep.Vat;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            Assert.All(kq.MoHinh!.KetCau.Cot, c => Assert.Null(c.TietDienChan));
            Assert.Contains(kq.ThongBao, t => t.ToString().Contains("cột vát") && t.ToString().Contains("cầu trục"));
        }
    }
}
