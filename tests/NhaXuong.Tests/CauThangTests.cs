using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    public class CauThangTests
    {
        private static readonly QuyTacCauThang Q = QuyTacKienTruc.MacDinh().CauThang;
        private static GioiHanThang VP => Q.LayGioiHan("VanPhong");
        private static GioiHanThang CN => Q.LayGioiHan("CongNghiep");
        private static GioiHanThang DD => Q.LayGioiHan("DocDung");

        private static MoHinhDaDung DungMau(string tep)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        // ───────────── Tính số bậc, chia bậc đều, 2h + b ─────────────

        [Theory]
        [InlineData(3600, "VanPhong", 23)]   // h = 156,5 (gần 160 hơn 163,6)
        [InlineData(3300, "VanPhong", 21)]   // h = 157,1
        [InlineData(3000, "CongNghiep", 17)] // h = 176,5
        [InlineData(4500, "CongNghiep", 25)] // h = 180
        [InlineData(2400, "DocDung", 11)]    // h = 218,2
        public void ChonSoBac_GanChieuCaoMucTieu_TrongGioiHan(double H, string nhom, int nMongDoi)
        {
            var g = Q.LayGioiHan(nhom);
            int n = TinhBacThang.ChonSoBac(H, g);
            Assert.Equal(nMongDoi, n);
            double h = TinhBacThang.ChieuCaoBac(H, n);
            Assert.InRange(h, g.HMin, g.HMax);
        }

        [Fact]
        public void ChonSoBac_UuTienSoChan_ChoThangHaiVe()
        {
            int n = TinhBacThang.ChonSoBac(3300, VP, uuTienChan: true);
            Assert.Equal(20, n);
            Assert.Equal(22, TinhBacThang.ChonSoBac(3600, VP, uuTienChan: true));
            Assert.InRange(3300.0 / n, VP.HMin, VP.HMax);
        }

        [Fact]
        public void ChonSoBac_TheoChieuCaoBacNguoiDungMuon()
        {
            Assert.Equal(20, TinhBacThang.ChonSoBac(3600, VP, hMuon: 180));
        }

        [Theory]
        [InlineData(3600, 22)]
        [InlineData(3000, 17)]
        [InlineData(4200, 25)]
        public void ChiaBacDeu_TongBangChieuCaoTang_BacCuoiTrungSan(double H, int n)
        {
            double z0 = 1500;
            var z = TinhBacThang.CaoDoBac(z0, H, n);
            Assert.Equal(n, z.Count);
            Assert.Equal(z0 + H, z[n - 1], 9);
            double h = TinhBacThang.ChieuCaoBac(H, n);
            double truoc = z0;
            foreach (var zi in z) { Assert.Equal(h, zi - truoc, 6); truoc = zi; }
            Assert.Equal(H, n * h, 6);
        }

        [Theory]
        [InlineData(163.6, 300)] // 2·163,6 + 300 = 627
        [InlineData(176.5, 280)]
        [InlineData(180, 270)]
        public void ChonRongMatBac_TheoMucTieu2hb_VaDat(double h, double bMongDoi)
        {
            var g = h < 170 ? VP : CN;
            double b = TinhBacThang.ChonRongMatBac(h, g);
            Assert.Equal(bMongDoi, b);
            Assert.True(TinhBacThang.Dat2hb(h, b, g));
            Assert.Equal(2 * h + b, TinhBacThang.Tong2hb(h, b), 9);
        }

        [Fact]
        public void Kiem2hb_NgoaiKhoang_KhongDat()
        {
            Assert.False(TinhBacThang.Dat2hb(200, 300, VP)); // 700 > 650
            Assert.False(TinhBacThang.Dat2hb(150, 260, VP)); // 560 < 600
            Assert.True(TinhBacThang.Dat2hb(160, 300, VP));  // 620
            Assert.True(TinhBacThang.Dat2hb(220, 150, DD));  // thang dốc đứng không xét 2h + b
        }

        [Fact]
        public void ChonRongMatBac_ThangDocDung_TheoGocGiuaKhoang()
        {
            double h = 218.2;
            double b = TinhBacThang.ChonRongMatBac(h, DD);
            double goc = TinhBacThang.GocDoc(h, b);
            Assert.InRange(goc, DD.GocMin, DD.GocMax);
        }

        [Theory]
        [InlineData(22, 2, new[] { 11, 11 })]
        [InlineData(17, 2, new[] { 9, 8 })]
        [InlineData(25, 3, new[] { 9, 8, 8 })]
        public void ChiaVe_GanDeu_VeDauNhanPhanDu(int n, int k, int[] mongDoi)
        {
            var ds = TinhBacThang.ChiaVe(n, k);
            Assert.Equal(mongDoi, ds);
            Assert.Equal(n, ds.Sum());
        }

        [Fact]
        public void SoVeToiThieu_TheoSoBacVaChieuCaoVe()
        {
            Assert.Equal(2, TinhBacThang.SoVeToiThieu(22, 163.6, 16, 0));
            Assert.Equal(2, TinhBacThang.SoVeToiThieu(25, 180, 18, 3000)); // 3000/180 → 16 bậc/vế
            Assert.Equal(1, TinhBacThang.SoVeToiThieu(11, 218, 15, 3000));
        }

        // ───────────── Bố trí trong mô hình ─────────────

        [Fact]
        public void VanPhong_TuDongThangHaiVe_MoiTang_KhopChieuCao()
        {
            var m = DungMau("mau3_btct_18x54_van_phong.json");
            var ds = m.KienTruc.CauThang;
            Assert.NotEmpty(ds);
            int soTang = m.CongTrinh.KhoiVanPhong!.SoTang;
            Assert.Equal((soTang - 1) * m.KienTruc.OThang.Count, ds.Count);
            foreach (var ct in ds)
            {
                Assert.Equal(LoaiCauThang.HaiVe, ct.Loai);
                Assert.True(ct.TrongVanPhong);
                Assert.Equal(ct.SoBac, ct.Ve.Sum(v => v.SoBac));
                Assert.Equal(ct.ChieuCao, ct.SoBac * ct.H, 6);
                Assert.Equal(ct.ZDinh, ct.Ve[ct.Ve.Count - 1].ZBac.Last(), 6);
                // Chiếu nghỉ giữa ở đúng cao độ đỉnh vế 1.
                var cn = ct.ChieuNghi.First(c => !c.LaChieuToi);
                Assert.Equal(ct.Ve[0].ZBac.Last(), cn.Z, 6);
                Assert.True(ct.DatTatCa, string.Join("; ", ct.KiemTra.Where(k => !k.Dat).Select(k => k.Ten)));
                Assert.True(ct.ThongThuyNhoNhat >= VP.ThongThuyMin);
                Assert.True(ct.DayBanThang > 0);
                Assert.True(ct.DamChieuNghi.H > 0);
            }
        }

        [Fact]
        public void MauThep_ThangKhaiBao_DuKiemTra()
        {
            var m = DungMau("mau2_thep_2nhip_2x30x120.json");
            var t1 = m.KienTruc.CauThang.Single(c => c.Ma == "T1");
            var t2 = m.KienTruc.CauThang.Single(c => c.Ma == "T2");
            Assert.Equal("CongNghiep", t1.NhomGioiHan);
            Assert.Equal("DocDung", t2.NhomGioiHan);
            Assert.Equal(25, t1.SoBac);
            Assert.Equal(11, t2.SoBac);
            Assert.True(t1.DatTatCa);
            Assert.True(t2.DatTatCa);
            Assert.InRange(t2.DoDoc, DD.GocMin, DD.GocMax);
            Assert.False(string.IsNullOrEmpty(t1.Limong.Ten));
        }

        private static CauThangKhaiBao ThangTuDo(double x = 6000, double y = 3000) => new()
        {
            Ma = "TX",
            Loai = LoaiCauThang.HaiVe,
            VatLieu = VatLieuCauThang.ThepBan,
            Goc = new ToaDoKhaiBao { X = x, Y = y },
            Huong = HuongThang.XDuong,
            CaoDoChan = 0,
            CaoDoDinh = 3000,
        };

        [Fact]
        public void CanhBao_ChieuCaoBacNgoaiKhoang_VaKheHoLanCan()
        {
            var ct = TroGiup.XuongThep(); ct.KienTruc ??= new KienTruc();
            var t = ThangTuDo();
            t.ChieuCaoBac = 250;
            t.LanCan = new LanCanKhaiBao { Kieu = KieuLanCan.ThanhDung, KhoangCach = 700, Cao = 900 };
            ct.KienTruc.CauThang.Add(t);
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var cb = kq.ThongBao.Where(x => x.MucDo == MucDo.CanhBao).ToList();
            Assert.Contains(cb, x => x.DuongDan == "kienTruc.cauThang[0].chieuCaoBac");
            Assert.Contains(cb, x => x.DuongDan.StartsWith("kienTruc.cauThang[0].lanCan") && x.NoiDung.Contains("khe"));
            Assert.Contains(cb, x => x.DuongDan.StartsWith("kienTruc.cauThang[0].lanCan") && x.NoiDung.Contains("cao"));
            var tt = kq.MoHinh!.KienTruc.CauThang.Single();
            Assert.False(tt.DatTatCa);
        }

        [Fact]
        public void CanhBao_ThongThuy_ThangSatKeoMai()
        {
            var ct = TroGiup.XuongThep(); ct.KienTruc ??= new KienTruc(); // đỉnh cột 8000
            var t = ThangTuDo(12000, 20000);
            t.Loai = LoaiCauThang.MotVe;
            t.CaoDoDinh = 7200;
            ct.KienTruc.CauThang.Add(t);
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var tt = kq.MoHinh!.KienTruc.CauThang.Single();
            Assert.True(tt.ThongThuyNhoNhat < CN.ThongThuyMin, $"thông thuỷ {tt.ThongThuyNhoNhat}");
            Assert.Contains(kq.ThongBao, x => x.MucDo == MucDo.CanhBao && x.NoiDung.Contains("thông thuỷ"));
        }

        [Fact]
        public void LoiNhap_ChiRoDuongDan()
        {
            var ct = TroGiup.XuongThep(); ct.KienTruc ??= new KienTruc();
            ct.KienTruc.CauThang.Add(new CauThangKhaiBao { CaoDoDinh = 3000 });                       // thiếu góc
            ct.KienTruc.CauThang.Add(new CauThangKhaiBao { Goc = new ToaDoKhaiBao { X = 1, Y = 1 } }); // thiếu cao độ đỉnh
            ct.KienTruc.CauThang.Add(new CauThangKhaiBao { Goc = new ToaDoKhaiBao { X = 1, Y = 1 }, CaoDoDinh = 3000, SoBac = 2 });
            ct.KienTruc.CauThang.Add(new CauThangKhaiBao { Loai = LoaiCauThang.ThepDocDung, VatLieu = VatLieuCauThang.Btct, Goc = new ToaDoKhaiBao { X = 1, Y = 1 }, CaoDoDinh = 2000 });
            var kq = DungMoHinh.Dung(ct);
            Assert.Contains(kq.ThongBao, x => x.MucDo == MucDo.Loi && x.DuongDan == "kienTruc.cauThang[0].goc");
            Assert.Contains(kq.ThongBao, x => x.MucDo == MucDo.Loi && x.DuongDan == "kienTruc.cauThang[1].caoDoDinh");
            Assert.Contains(kq.ThongBao, x => x.MucDo == MucDo.Loi && x.DuongDan == "kienTruc.cauThang[2].soBac");
            Assert.Contains(kq.ThongBao, x => x.MucDo == MucDo.Loi && x.DuongDan == "kienTruc.cauThang[3].vatLieu");
        }

        [Fact]
        public void ThangXoan_VaBaVe_DungDuoc()
        {
            var ct = TroGiup.XuongThep(); ct.KienTruc ??= new KienTruc();
            ct.KienTruc.CauThang.Add(new CauThangKhaiBao { Ma = "TX", Loai = LoaiCauThang.Xoan, VatLieu = VatLieuCauThang.ThepBan, Goc = new ToaDoKhaiBao { X = 6000, Y = 6000 }, CaoDoDinh = 3000 });
            ct.KienTruc.CauThang.Add(new CauThangKhaiBao { Ma = "TU", Loai = LoaiCauThang.BaVeChuU, VatLieu = VatLieuCauThang.ThepBan, Goc = new ToaDoKhaiBao { X = 30000, Y = 6000 }, CaoDoDinh = 4500 });
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            var x = kq.MoHinh!.KienTruc.CauThang.Single(c => c.Ma == "TX");
            Assert.True(x.Ve.Single().Xoan);
            Assert.Equal(3000, x.SoBac * x.H, 6);
            var u = kq.MoHinh.KienTruc.CauThang.Single(c => c.Ma == "TU");
            Assert.Equal(3, u.Ve.Count);
            Assert.Equal(2, u.ChieuNghi.Count(c => !c.LaChieuToi));
            Assert.Equal(u.SoBac, u.Ve.Sum(v => v.SoBac));
        }

        // ───────────── Bản vẽ ─────────────

        public static IEnumerable<object[]> CacThang()
        {
            yield return new object[] { "mau1_thep_1nhip_24x72.json", "T1" };
            yield return new object[] { "mau2_thep_2nhip_2x30x120.json", "T1" };
            yield return new object[] { "mau2_thep_2nhip_2x30x120.json", "T2" };
            yield return new object[] { "mau3_btct_18x54_van_phong.json", "T1" };
        }

        [Theory]
        [MemberData(nameof(CacThang))]
        public void ChiTietCauThang_TuKiemTra_KhopMatBang(string tep, string ma)
        {
            var m = DungMau(tep);
            var c = ChuanBanVe.MacDinh();
            var to = new ChiTietCauThang(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }, ma).Tao();
            var loi = KiemTraBanVe.KiemTra(to, c);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
            var chu = to.ThucThe.OfType<Chu>().Select(x => x.NoiDung).ToList();
            Assert.Contains(chu, x => x.Contains("CHI TIẾT CẦU THANG"));
            Assert.Contains(chu, x => x.Contains("THỐNG KÊ BẬC"));
            // Mặt cắt ghi đủ chuỗi "n×h" khớp số bậc mặt bằng.
            var ct = m.KienTruc.CauThang.First(t => t.Ma == ma);
            var kt = to.ThucThe.OfType<KichThuocThang>().Select(k => k.ChuHienThi).ToList();
            foreach (var v in ct.Ve.Where(v => !v.Xoan))
                Assert.Contains(kt, x => x.StartsWith($"{v.SoBac}×"));
            // Đánh số bậc 1…n trên mặt bằng phóng to.
            Assert.Contains(ct.SoBac.ToString(), chu);
        }

        [Fact]
        public void MatBangVanPhong_VeCauThang_ThayOTrong()
        {
            var m = DungMau("mau3_btct_18x54_van_phong.json");
            var c = ChuanBanVe.MacDinh();
            var to = new MatBangKienTruc(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }, null, 1) { ToChiTietThang = new Dictionary<string, string> { ["T1"] = "NX03-KT-09" } }.Tao();
            Assert.True(KiemTraBanVe.KiemTra(to, c).Count == 0);
            Assert.Contains(to.ThucThe, e => e.Lop == HinhThang.Lop);
            Assert.Contains(to.ThucThe, e => e.Lop == HinhThang.LopMuiTen);
            var chu = to.ThucThe.OfType<Chu>().Select(x => x.NoiDung).ToList();
            Assert.Contains(chu, x => x.Contains("LÊN"));
            Assert.Contains(chu, x => x.Contains("NX03-KT-09"));
            Assert.DoesNotContain(chu, x => x.Contains("Xem chi tiết thang", System.StringComparison.OrdinalIgnoreCase) && !x.Contains("NX03"));
        }

        // ───────────── Lan can thanh ngang theo bản vẽ mẫu 241206_TSL.NX2 ─────────────

        [Fact]
        public void LanCanThanhNgang_ThangNhuMau_RaDungSoCuaMau()
        {
            // Mẫu: 11 mặt bậc 270 × 166,7, lan can 1100. Đo trên DXF: trụ giữa cách cổ bậc đầu 945 và 2025, hai trụ đầu cách cổ bậc 40.
            Assert.Equal(new[] { -40.0, 945, 2025, 3010 }, LanCanThanhNgang.ViTriTru(11, 270));
            double tv = LanCanThanhNgang.CaoDung(LanCanThanhNgang.CoTayVin, 500 / 3.0, 270);
            Assert.Equal(58.7, tv, 0.1);
            Assert.Equal(new[] { 206.0, 412, 618, 824 }, LanCanThanhNgang.CaoThanh(1100, 206, tv));
        }

        [Theory]
        [InlineData(900)]
        [InlineData(1000)]
        [InlineData(1200)]
        [InlineData(1400)]
        public void LanCanThanhNgang_DoiChieuCao_KheHoKhongVuotMau(double cao)
        {
            var z = new[] { 0.0 }.Concat(LanCanThanhNgang.CaoThanh(cao, 206)).Concat(new[] { cao - 50 }).ToList();
            Assert.All(z.Zip(z.Skip(1), (a, b) => b - a), d => Assert.InRange(d, 100, 206 * 1.15 + 1e-6));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(7)]
        [InlineData(9)]
        [InlineData(15)]
        public void LanCanThanhNgang_TruGiuaDungGiuaMatBac(int soMat)
        {
            var tru = LanCanThanhNgang.ViTriTru(soMat, 300);
            Assert.All(tru.Skip(1).Take(tru.Count - 2), s => Assert.Equal(150, s % 300, 6));
            Assert.All(tru.Zip(tru.Skip(1), (a, b) => b - a), d => Assert.InRange(d, 300, LanCanThanhNgang.BuocTruMax + 300));
        }

        [Fact]
        public void LanCan_ThangXuongTheoMau_ThangVanPhongGiuThanhDung()
        {
            var xuong = DungMau("mau5_btct_2tang_78x33.json").KienTruc.CauThang;
            Assert.NotEmpty(xuong);
            Assert.All(xuong, t =>
            {
                Assert.Equal((KieuLanCan.ThanhNgang, 1100.0, 206.0, 16.0), (t.KieuLanCan, t.CaoLanCan, t.KhoangCachThanh, t.CoThanh));
                Assert.All(t.KiemTra.Where(k => k.Ten.Contains("Khe hở")), k => Assert.True(k.Dat, k.GiaTri + " " + k.GioiHan));
            });
            var vp = DungMau("mau3_btct_18x54_van_phong.json").KienTruc.CauThang.Where(t => t.TrongVanPhong).ToList();
            Assert.NotEmpty(vp);
            Assert.All(vp, t => Assert.Equal(KieuLanCan.ThanhDung, t.KieuLanCan));
        }
    }
}
