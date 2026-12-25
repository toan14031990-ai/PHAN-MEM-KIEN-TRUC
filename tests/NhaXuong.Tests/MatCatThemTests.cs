using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mặt cắt người dùng thêm, dời, đổi hướng nhìn, xoá trên khung xem trước.</summary>
    public class MatCatThemTests
    {
        private static CongTrinh Mau(string tep) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
        private static CongTrinh Nha() => Mau("mau5_btct_2tang_78x33.json");
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static MatCatKyHieu Cat(MoHinhDaDung m, string ten) => m.KienTruc.MatCat.Single(c => c.Ten == ten);
        private static KetQuaDoiCua Them(CongTrinh ct, bool ngang, double s)
        {
            var m = Dung(ct);
            return DoiCuaXuong.ThemMatCat(ct, m, ngang, ngang ? new Diem2(s, m.LuoiTruc.ChieuRong / 2) : new Diem2(m.LuoiTruc.ChieuDai / 2, s));
        }
        private static KetQuaDoiCua Keo(CongTrinh ct, string ten, double s)
        {
            var m = Dung(ct); var c = Cat(m, ten); var v = new VatKeo(c, default); var p = c.CatNgang ? new Diem2(s, -9000) : new Diem2(-9000, s);
            var cho = DoiCuaXuong.XemCho(m, v, p, p);
            Assert.NotNull(cho);
            return DoiCuaXuong.Doi(ct, m, v, cho!);
        }
        /// <summary>Các chỗ cách xa mọi đường cắt đang có cùng phương.</summary>
        private static double ChoTrong(MoHinhDaDung m, bool ngang, double tyLe)
        {
            double dai = ngang ? m.LuoiTruc.ChieuDai : m.LuoiTruc.ChieuRong;
            return Enumerable.Range(0, 60).Select(k => dai * tyLe + (k % 2 == 0 ? 1 : -1) * k * 250.0)
                .First(s => s > 600 && s < dai - 600 && DoiCuaXuong.ChoMatCat(m, ngang, new Diem2(s, s)) is { } c && m.KienTruc.MatCat.All(x => x.CatNgang != ngang || Math.Abs(x.ToaDo - c.S) >= 2000));
        }

        [Fact]
        public void Them_DatTenTiepTheo_LuuMoLaiVanCon_XoaThiMat()
        {
            var ct = Nha(); var m = Dung(ct);
            var (a, b) = (Cat(m, "A-A"), Cat(m, "B-B"));
            Assert.True(Them(ct, true, ChoTrong(m, true, 0.8)).ThanhCong);
            Assert.True(Them(ct, false, ChoTrong(Dung(ct), false, 0.5)).ThanhCong);
            m = Dung(DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!);
            Assert.Equal(new[] { "A-A", "B-B", "C-C", "D-D" }, m.KienTruc.MatCat.Select(c => c.Ten));
            Assert.Equal((a, b), (Cat(m, "A-A"), Cat(m, "B-B")));
            Assert.True(Cat(m, "C-C").CatNgang); Assert.False(Cat(m, "D-D").CatNgang);
            Assert.Equal(-1, Cat(m, "C-C").HuongNhin); // chỗ cắt ở nửa sau nhà thì nhìn về phần nhà dài hơn
            DoiCuaXuong.BoMatCat(ct, "C-C");
            Assert.Equal(new[] { "A-A", "B-B", "D-D" }, Dung(ct).KienTruc.MatCat.Select(c => c.Ten));
            Assert.True(Them(ct, true, ChoTrong(Dung(ct), true, 0.6)).ThanhCong);
            Assert.Contains(Dung(ct).KienTruc.MatCat, c => c.Ten == "C-C"); // chữ đã bỏ được dùng lại
        }

        [Fact]
        public void DuongCat_NeCot_KhongRaNgoaiNha_KhongSatMatCatKhac()
        {
            var ct = Nha(); var m = Dung(ct);
            foreach (bool ngang in new[] { true, false })
                foreach (var t in ngang ? m.LuoiTruc.TrucNgangChinh : m.LuoiTruc.TrucDocChinh)
                {
                    double s = DoiCuaXuong.ChoMatCat(m, ngang, new Diem2(t.ToaDo, t.ToaDo))!.S;
                    Assert.InRange(s, 1, (ngang ? m.LuoiTruc.ChieuDai : m.LuoiTruc.ChieuRong) - 1);
                    Assert.DoesNotContain(m.Cot, q => Math.Abs((ngang ? q.X : q.Y) - s) < (ngang ? q.KichThuocX : q.KichThuocY) / 2);
                }
            Assert.Null(DoiCuaXuong.ChoMatCat(m, true, new Diem2(-20000, 0)));
            // Bấm ở hình khác trên cùng tờ (bên dưới mặt bằng) thì không nhận.
            Assert.Null(DoiCuaXuong.ChoMatCatMoi(m, true, new Diem2(20000, -30000)));
            var sat = Them(ct, true, Cat(m, "B-B").ToaDo + 1000);
            Assert.False(sat.ThanhCong); Assert.Contains("B-B", sat.ThongDiep);
            Assert.Equal(2, Dung(ct).KienTruc.MatCat.Count);
        }

        [Fact]
        public void KeoDoiHuong_CaMatCatTuCo_TraVeChoTuChon()
        {
            var ct = Nha(); var m = Dung(ct); var goc = Cat(m, "B-B");
            double moi = ChoTrong(m, true, 0.85);
            Assert.True(Keo(ct, "B-B", moi).ThanhCong);
            var c = Cat(Dung(ct), "B-B");
            Assert.InRange(c.ToaDo, moi - 1000, moi + 1000); Assert.True(c.CatNgang); Assert.Equal(goc.HuongNhin, c.HuongNhin);
            Assert.True(DoiCuaXuong.DaDatMatCat(ct, "B-B"));
            DoiCuaXuong.DoiHuongNhin(ct, c);
            Assert.Equal(c with { HuongNhin = -c.HuongNhin }, Cat(Dung(ct), "B-B"));
            DoiCuaXuong.BoMatCat(ct, "B-B");
            Assert.Equal(goc, Cat(Dung(ct), "B-B"));
            // Chỉ đổi hướng nhìn thì chỗ cắt vẫn do phần mềm chọn.
            DoiCuaXuong.DoiHuongNhin(ct, goc);
            Assert.False(DoiCuaXuong.DaDatMatCat(ct, "B-B"));
            Assert.Equal(goc with { HuongNhin = -goc.HuongNhin }, Cat(Dung(ct), "B-B"));
        }

        [Fact]
        public void DoiKichThuocNha_DuongCatTheoGian_GianMatThiBao()
        {
            var ct = Nha(); var m = Dung(ct);
            var truc = m.LuoiTruc.TrucNgangChinh.ToList();
            (ct.KienTruc ??= new KienTruc()).MatCat = new List<MatCatKhaiBao>
            {
                new() { Ten = "C-C", CatNgang = true, TuTruc = truc[1].Ten, Cach = 99999 }, // gian hẹp hơn chỗ cắt cũ: cắt giữa gian
                new() { Ten = "D-D", CatNgang = true, TuTruc = "99", Cach = 100 },
                new() { Ten = "B-B", TuTruc = "99", Cach = 100 },
                new() { Ten = "C-C", CatNgang = true, TuTruc = truc[3].Ten, Cach = 100 },
            };
            var kq = DungMoHinh.Dung(ct); Assert.True(kq.ThanhCong);
            Assert.Equal(new[] { "A-A", "B-B", "C-C" }, kq.MoHinh!.KienTruc.MatCat.Select(c => c.Ten));
            Assert.Equal((truc[1].ToaDo + truc[2].ToaDo) / 2, Cat(kq.MoHinh, "C-C").ToaDo, 3);
            Assert.Equal(Cat(m, "B-B"), Cat(kq.MoHinh, "B-B"));
            Assert.Equal(3, kq.ThongBao.Count(t => t.MucDo == MucDo.CanhBao && t.DuongDan.StartsWith("kienTruc.matCat[")));
        }

        [Fact]
        public void MatCatThem_CoTrenToTongHop_CoToRieng_BoHoSoSach()
        {
            var ct = Nha();
            Assert.True(Them(ct, true, ChoTrong(Dung(ct), true, 0.75)).ThanhCong);
            Assert.True(Them(ct, false, ChoTrong(Dung(ct), false, 0.5)).ThanhCong);
            var m = Dung(ct); var c = ChuanBanVe.MacDinh();
            Assert.Contains("Mặt cắt C-C", XemTruoc.CacHinh(m));
            var tong = XemTruoc.TaoTongHop(m, c, XemTruoc.CacTongHop(m)[0]);
            Assert.Equal(7, tong.Count);
            Assert.Equal(new[] { "MẶT CẮT B-B", "MẶT CẮT A-A", "MẶT CẮT C-C", "MẶT CẮT D-D" }, tong.Skip(3).Select(t => t.ThucThe.OfType<Chu>().Select(x => x.NoiDung).First(x => x.StartsWith("MẶT CẮT "))));
            // Mỗi đường cắt có ký hiệu bấm được ở hai đầu, nằm ngoài nhà.
            Assert.Equal(m.KienTruc.MatCat.Select(x => x.Ten).OrderBy(x => x), tong[0].VungKyHieuCat.GroupBy(v => v.Ten).Where(g => g.Count() == 2).Select(g => g.Key).OrderBy(x => x));
            Assert.All(tong[0].VungKyHieuCat, v => Assert.True(v.X1 < 0 || v.Y1 < 0 || v.X0 > m.LuoiTruc.ChieuDai || v.Y0 > m.LuoiTruc.ChieuRong));

            var xep = new XepHoSo(m, c, CauHinhHoSo.MacDinh(), null, "01/01/2027"); var bo = xep.Tao();
            var ma = bo.ToDanhSo.SelectMany(t => t.MaHinh).ToList();
            Assert.Contains(ma, x => x.StartsWith("MAT-CAT-C-C")); Assert.Contains(ma, x => x.StartsWith("MAT-CAT-D-D"));
            var loi = KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
        }

        [Fact]
        public void XepTongHop_MatCatThemXepDuoi_KhongChong()
        {
            var h = new List<(double W, double H, double Neo)> { (90, 50, 6), (88, 22, 9), (42, 24, 9), (40, 21, 9), (92, 23, 11), (42, 24, 9), (92, 23, 11), (41, 24, 9), (40, 20, 9) };
            foreach (double k in new[] { 0.6, 1.2, 2.5 })
            {
                var p = XemTruoc.XepTongHop(h, k, 4);
                Assert.Equal(h.Count, p.Count);
                for (int i = 0; i < h.Count; i++)
                    for (int j = i + 1; j < h.Count; j++)
                        Assert.True(p[i].X + h[i].W <= p[j].X || p[j].X + h[j].W <= p[i].X || p[i].Y + h[i].H <= p[j].Y || p[j].Y + h[j].H <= p[i].Y, $"Hình {i} chồng hình {j}");
            }
        }

        /// <summary>Cắt ở nhiều chỗ, nhìn cả hai phía: hình vẽ được và qua tự kiểm tra trình bày.</summary>
        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        [InlineData("mau5_btct_2tang_78x33.json")]
        public void CatBatKyChoNao_HinhSach(string tep) => SoatMoiChoCat(Mau(tep));

        [Fact]
        public void CatBatKyChoNao_Nha50x90BaTang_HinhSach() => SoatMoiChoCat(KeoCuaThangTests.Nha50x90());

        /// <summary>Nền bị cắt theo bản vẽ mẫu: bản bê tông liền ra mép ngoài tường, dưới là đá dăm, cát, đất đúng chiều dày khai báo; tường xây đứng trên bản.</summary>
        [Fact]
        public void MatCat_NenToDuLop()
        {
            var m = Dung(Mau("mau1_thep_1nhip_24x72.json"));
            var to = new MatCat(m, ChuanBanVe.MacDinh(), new TuyChonMatBang { Ngay = "01/01/2027", KhoGiay = "A3" }, 1).Tao();
            var h = to.ThucThe.OfType<ToMau>().Where(t => t.Lop == "KT-MC-HATCH").Select(t => (t.Mau, H: Hop.BaoQuanh(t.Bien))).ToList();
            bool Co(MauToMau mau, double duoi, double tren, double rong) => h.Any(t => t.Mau == mau && Math.Abs(t.H.YMin - duoi) < 1 && Math.Abs(t.H.YMax - tren) < 1 && t.H.Rong > rong);
            Assert.True(Co(MauToMau.BeTong, -200, 0, 24399));
            Assert.True(Co(MauToMau.BeTongLot, -350, -200, 20000));
            Assert.True(Co(MauToMau.Cat, -650, -350, 20000));
            Assert.True(Co(MauToMau.Dat, -1000, -650, 20000));
            Assert.Contains(h, t => t.Mau == MauToMau.GachCheo && Math.Abs(t.H.YMin) < 1 && Math.Abs(t.H.YMax - 1500) < 1);
        }

        [Theory]
        [InlineData("Bê tông lót đá 4x6 dày 100", VatLieuNen.Lot, 100)]
        [InlineData("Bê tông nền B20 dày 250, thép D10a200", VatLieuNen.BeTong, 250)]
        [InlineData("Cát đắp đầm chặt K95 từng lớp 200", VatLieuNen.Cat, 300)]
        [InlineData("Lớp nilon chống mất nước", VatLieuNen.Khac, 0)]
        [InlineData("Đất tự nhiên dọn sạch, đầm chặt", VatLieuNen.Dat, 0)]
        public void DocLopNen(string moTa, VatLieuNen vl, double day)
        {
            var l = LopNen.Doc(moTa);
            Assert.Equal(vl, l.VatLieu); Assert.Equal(day, l.Day);
        }

        private static void SoatMoiChoCat(CongTrinh ct)
        {
            var m = Dung(ct); var c = ChuanBanVe.MacDinh(); var loi = new List<string>();
            foreach (bool ngang in new[] { true, false })
                foreach (double k in new[] { 0.02, 0.11, 0.24, 0.37, 0.5, 0.63, 0.76, 0.89, 0.98 })
                    foreach (int nhin in new[] { 1, -1 })
                    {
                        double s = DoiCuaXuong.ChoMatCat(m, ngang, new Diem2(m.LuoiTruc.ChieuDai * k, m.LuoiTruc.ChieuRong * k))!.S;
                        m.KienTruc.MatCat[ngang ? 1 : 0] = new MatCatKyHieu(ngang ? "B-B" : "A-A", ngang, s, nhin);
                        var to = new MatCat(m, c, new TuyChonMatBang { Ngay = "01/01/2027", KhoGiay = "A1" }, ngang ? 1 : 0).Tao();
                        loi.AddRange(KiemTraBanVe.KiemTra(to, c).Select(l => $"{(ngang ? "ngang" : "dọc")} {s:0} nhìn {nhin}: {l}"));
                    }
            Assert.True(loi.Count == 0, loi.Count + " lỗi\n" + string.Join("\n", loi));
        }
    }
}
