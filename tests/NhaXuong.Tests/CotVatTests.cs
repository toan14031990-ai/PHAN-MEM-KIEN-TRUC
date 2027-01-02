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

        private static CongTrinh XuongNhieuTang(int soTang)
        {
            var ct = Xuong(18000);
            ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = soTang, ChieuCaoTang = Enumerable.Repeat(5000.0, soTang - 1).ToList() };
            ct.KhoiNha.CaoDoDinhCot = 5000 * soTang + 1000;
            return ct;
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        public void NhieuTang_ChiVatTangTrenCung_TangDuoiVaMongNhuCotDeu(int soTang)
        {
            var ct = XuongNhieuTang(soTang);
            var kq = DungMoHinh.Dung(ct);
            Assert.DoesNotContain(kq.ThongBao, t => t.ToString().Contains("cột vát"));
            var m = kq.MoHinh!; var kc = m.KetCau;
            double zSan = 5000 * (soTang - 1);
            var cot = kc.Cot.Where(c => c.Cot.Loai == NhaXuong.Core.CauHinh.LoaiCot.Bien).ToList();
            Assert.NotEmpty(cot);
            foreach (var c in cot)
            {
                Assert.True(c.ChiVatTangTren);
                Assert.Equal(zSan, c.ZBatDauVat);
                Assert.Equal((c.Cot.Y, 650.0), (c.YChan, c.TdChan.H));
                Assert.Equal(650, c.TdTai(zSan - 1).H, 6); Assert.Equal(300, c.TdTai(zSan).H, 6); Assert.Equal(650, c.TdTai(c.ZHetVat).H, 6);
                int ngoai = c.Cot.Y < 9000 ? -1 : 1;
                double giua = (zSan + c.ZHetVat) / 2;
                foreach (double z in new[] { zSan - 1, zSan, giua, c.ZHetVat }) Assert.Equal(c.Cot.Y + ngoai * 325, c.YTai(z) + ngoai * c.TdTai(z).H / 2, 6);
            }
            // khung ngang: chỉ một thanh vát mỗi cột biên, bắt đầu từ mặt sàn trên cùng; dầm sàn vẫn nối vào đoạn cột đều
            foreach (var k in kc.KhungNgang)
            {
                var vat = k.Thanh.Where(t => t.Loai == LoaiThanhKhung.Cot && t.Vat).ToList();
                Assert.Equal(2, vat.Count);
                Assert.All(vat, t => Assert.Equal(zSan, k.TimNut(t.NutDau).Z, 1));
            }
            // chân cột, móng y như cột đều
            var ctDeu = XuongNhieuTang(soTang); ctDeu.KhoiNha.KieuCotThep = KieuCotThep.ToHop;
            var deu = DungMoHinh.Dung(ctDeu).MoHinh!.KetCau;
            Assert.Equal(deu.Mong.Select(q => (q.X, q.Y, q.Ma)), kc.Mong.Select(q => (q.X, q.Y, q.Ma)));
            Assert.Equal(deu.CotBien.Ten, kc.CotBienTaiMong.Ten);
            // 3D: đoạn đều – đoạn vát – đoạn đầu nối liền theo cao độ
            var m3 = DungMoHinh3D.Dung(m).PhanTu.OfType<Thanh3D>().ToList();
            foreach (var vat in m3.Where(t => t.Ma.EndsWith("/VAT")).ToList())
            {
                string goc = vat.Ma.Substring(0, vat.Ma.Length - 4);
                var duoi = m3.Single(t => t.Ma == goc); var dau = m3.Single(t => t.Ma == goc + "/DAU");
                Assert.False(duoi.Vat); Assert.True(vat.Vat);
                Assert.Equal((duoi.Cuoi.Z, vat.Cuoi.Z), (vat.Dau.Z, dau.Dau.Z));
            }
            Assert.Equal(cot.Count, m3.Count(t => t.Ma.EndsWith("/VAT")));
            // khối lượng: thống kê bản vẽ = tổng ba đoạn
            double kg = cot.Sum(x => (x.TietDienChan!.KgM + x.TietDien.KgM) / 2 * (x.ZHetVat - zSan) / 1000 + x.TietDien.KgM * (x.ZDinh - x.ZHetVat + zSan - x.ZChan) / 1000);
            Assert.InRange(Assert.Single(kc.ThongKeThepHinh, d => d.TietDien == kc.TenCotBien).TongKg / kg, 0.999, 1.001);
        }

        [Fact]
        public void NhieuTang_BanVeCot_CoBanGiatCap_KhoiLuongKhopMoHinh()
        {
            var hh = new HinhHocKhungKc(DungMoHinh.Dung(XuongNhieuTang(2)).MoHinh!);
            var ck = Assert.Single(hh.DanhSachCauKien(), k => k.Loai == "CỘT");
            var c = hh.Cots[0]; var b = hh.BienCot(c);
            Assert.Equal((650.0, 300.0), (b.H(4000), b.H(5000)));
            Assert.Equal(b.Trai(4000), b.Trai(6000), 6);
            Assert.Equal(2, b.Mep(1, 10000).Count(p => Math.Abs(p.V - 5000) < 1e-6));   // mép trong có hai điểm ở chỗ giật cấp
            foreach (var ma in new[] { "1", "2", "2a", "3", "3a", "3b", "3c" }) Assert.Single(ck.Tam, t => t.Ma == ma);
            Assert.Equal((300.0, 638.0), (ck.Tam.Single(t => t.Ma == "3b").Rong, ck.Tam.Single(t => t.Ma == "3b").Dai));
            // bản cánh, bụng cộng lại khớp khối lượng một cột của mô hình (sai số vì cắt đầu cột theo dốc mái)
            double tam = ck.Tam.Where(t => t.Ma[0] is '1' or '2' or '3' && t.Ma is not ("3b" or "3c")).Sum(t => t.Kg * t.SL);
            Assert.InRange(tam / (c.Kc!.KgM * ck.Dai / 1000), 0.98, 1.02);
        }

        [Fact]
        public void GhiChuCanhOLoaiCot_ChiHienKhiChonVatMaKhongDungDuoc()
        {
            var ct = Xuong();
            Assert.Equal("", CotVat.GhiChuKhongDung(ct));
            ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = 2 };
            Assert.Equal("", CotVat.GhiChuKhongDung(ct));   // nhà nhiều tầng: vát tầng trên cùng
            ct.CauTruc.Add(new CauTruc());
            Assert.Contains("cầu trục", CotVat.GhiChuKhongDung(ct));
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
