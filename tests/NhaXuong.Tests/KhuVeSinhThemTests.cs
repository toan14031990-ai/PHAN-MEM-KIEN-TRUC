using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Khu vệ sinh người dùng thêm ngoài khu tự chia theo số người.</summary>
    public class KhuVeSinhThemTests
    {
        private static CongTrinh Nha(int nam, int nu, int tang = 2)
        {
            var ct = TroGiup.XuongThep();
            var k = ct.KhoiNha;
            k.BuocCot = null; k.ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = 78000, BuocMongMuon = 8000 };
            k.Nhip = new List<double>(); k.ChieuRong = 33000; k.NhipMongMuon = 11000;
            ct.CauTruc.Clear(); ct.KhoiVanPhong = null;
            if (tang > 1) { k.NhieuTang = new NhieuTangKhaiBao { SoTang = tang, ChieuCaoTang = Enumerable.Repeat(6000.0, tang - 1).ToList() }; k.CaoDoDinhCot = 6000 * tang; }
            ct.KienTruc = new KienTruc { VeSinhTheoNguoi = new VeSinhTheoNguoiKhaiBao { SoNam = nam, SoNu = nu } };
            return ct;
        }

        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("; ", kq.ThongBao.Where(t => t.MucDo == MucDo.Loi).Select(t => t.NoiDung)));
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan.StartsWith("kienTruc.veSinhTheoNguoi"));
            return kq.MoHinh!;
        }

        [Fact]
        public void ThuyetMinh_GhiSoNguoiTungKhuThem()
        {
            var ct = Nha(60, 40);
            ct.KienTruc!.VeSinhTheoNguoi.Them.Add(new KhuVeSinhThemKhaiBao { SoNam = 15, SoNu = 25 });
            var chu = string.Join("\n", NhaXuong.Core.ThuyetMinh.ThuyetMinhKienTruc.Tao(Dung(ct), "27/12/2026").MoiChu());
            Assert.Contains("60 nam, 40 nữ", chu);
            Assert.Matches(@"Khu vệ sinh đặt thêm, số thiết bị tính theo số người mỗi tầng: WC\d+ 15 nam, 25 nữ, căn cứ ", chu);

            ct.KienTruc!.VeSinhTheoNguoi.SoNam = ct.KienTruc!.VeSinhTheoNguoi.SoNu = null;
            chu = string.Join("\n", NhaXuong.Core.ThuyetMinh.ThuyetMinhKienTruc.Tao(Dung(ct), "27/12/2026").MoiChu());
            Assert.Contains("15 nam, 25 nữ", chu);
            Assert.DoesNotContain("0 nam, 0 nữ", chu);
        }

        private static void KhongCham(MoHinhKienTruc kt)
        {
            var ds = kt.KhuVeSinh;
            for (int i = 0; i < ds.Count; i++)
            {
                for (int j = i + 1; j < ds.Count; j++) Assert.False(ds[i].X1 > ds[j].X0 && ds[i].X0 < ds[j].X1 && ds[i].Y1 > ds[j].Y0 && ds[i].Y0 < ds[j].Y1, $"{ds[i]} {ds[j]}");
                foreach (var b in kt.NhieuTang?.Buong ?? new List<BuongThangDinhVi>()) Assert.False(ds[i].X1 > b.X0 + 1 && ds[i].X0 < b.X1 - 1 && ds[i].Y1 > b.Y0 + 1 && ds[i].Y0 < b.Y1 - 1, $"{ds[i]} {b.Ma}");
                // Lối vào nhà duy nhất trên mặt tường khu vệ sinh là không có.
                Assert.DoesNotContain(kt.Cua, c => c.LaCuaDi && c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == ds[i].Truc && c.Tam.X > ds[i].X0 && c.Tam.X < ds[i].X1);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void ThemHaiKhu_KhuCuGiuCho_MoiTangCoDuPhong(int tang)
        {
            var ct = Nha(40, 40, tang);
            var truoc = Dung(ct);
            var cu = Assert.Single(truoc.KienTruc.KhuVeSinh);
            KhuVeSinhThem.Them(ct, truoc);
            KhuVeSinhThem.Them(ct, truoc).Mau = MauVeSinh.VachChe;
            Assert.Equal((40, 40), (ct.KienTruc!.VeSinhTheoNguoi.Them[0].SoNam, ct.KienTruc.VeSinhTheoNguoi.Them[0].SoNu));
            var m = Dung(ct); var kt = m.KienTruc;
            Assert.Equal(cu, kt.KhuVeSinh[0]);
            Assert.Equal(new[] { (1, (int?)null), (2, 0), (3, 1) }, kt.KhuVeSinh.Select(k => (k.Thu, k.Them)));
            KhongCham(kt);
            Assert.Equal(3 * 2 * tang, kt.Phong.Count(p => p.ThietBiWc != null));
            Assert.Equal(2 * tang, kt.Phong.Count(p => p.ThietBiWc?.Mau == MauVeSinh.VachChe));
            int Xi(MoHinhDaDung x) => x.KienTruc.ThietBiVs.Count(t => t.Loai == LoaiThietBiVs.XiBet);
            Assert.Equal(3 * Xi(truoc), Xi(m));
            Assert.Equal(KichThuocCoBan.ThietBiVeSinh(truoc), KichThuocCoBan.ThietBiVeSinh(m)); // dòng của khu chung không tính khu thêm
            Assert.StartsWith("WC2: ", KhuVeSinhThem.MoTa(m, 0).Chu);
            var c = ChuanBanVe.MacDinh();
            for (int t = 1; t <= tang; t++)
                Assert.Empty(KiemTraBanVe.KiemTra(new MatBangKienTruc(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }) { TangXuong = t == 1 ? null : t }.Tao(), c));

            KhuVeSinhThem.Xoa(ct, 0);
            Assert.Equal(new[] { 1, 2 }, Dung(ct).KienTruc.KhuVeSinh.Select(k => k.Thu));
        }

        [Fact]
        public void ChiCoKhuThem_KhongNhapSoNguoiChung()
        {
            var ct = Nha(0, 0);
            KhuVeSinhThem.Them(ct, null);
            var k = Assert.Single(Dung(ct).KienTruc.KhuVeSinh);
            Assert.Equal((1, 0), (k.Thu, k.Them));
        }

        [Fact]
        public void KeoKhuThem_KhuKhacDungYen_LuuMoLaiVanDung()
        {
            var ct = Nha(40, 40);
            KhuVeSinhThem.Them(ct, null);
            var m = Dung(ct);
            var vat = DoiCuaXuong.CacVat(m, 1).Single(v => v.Vat is KhuVeSinhDinhVi { Them: 0 });
            var bam = new Diem2((vat.Khung.X0 + vat.Khung.X1) / 2, (vat.Khung.Y0 + vat.Khung.Y1) / 2);
            var khu = (KhuVeSinhDinhVi)vat.Vat; bool doi = false;
            var truc = m.LuoiTruc.TrucNgangChinh.ToList();
            for (int g = 2; g + 3 < truc.Count && !doi; g++)
            {
                var tha = new Diem2((truc[g].ToaDo + truc[g + 1].ToaDo) / 2, bam.Y);
                if (DoiCuaXuong.XemCho(m, vat, bam, tha) is not { } cho || Math.Abs(cho.S - khu.X0) < 3000) continue;
                var kq = DoiCuaXuong.Doi(ct, m, vat, cho);
                if (!kq.ThanhCong) { Assert.Null(ct.KienTruc!.VeSinhTheoNguoi.Them[0].Cho); continue; }
                doi = true;
                var sau = Dung(DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!);
                Assert.Equal(cho.S, sau.KienTruc.KhuVeSinh.Single(k => k.Them == 0).X0, 0);
                Assert.Equal(m.KienTruc.KhuVeSinh[0], sau.KienTruc.KhuVeSinh[0]);
                KhongCham(sau.KienTruc);
            }
            Assert.True(doi);
        }

        [Fact]
        public void KhuQuaDong_BaoGiamNguoi_KhuKhacVanVe()
        {
            var ct = Nha(40, 40);
            KhuVeSinhThem.Them(ct, null).SoNam = 900;
            var kq = DungMoHinh.Dung(ct);
            Assert.Single(kq.MoHinh!.KienTruc.KhuVeSinh);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.veSinhTheoNguoi.them[0]");
            Assert.True(KhuVeSinhThem.MoTa(kq.MoHinh, 0).Thieu);
        }
    }
}
