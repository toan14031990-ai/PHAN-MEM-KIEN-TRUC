using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    public class BanVeTests
    {
        private static (ToBanVe To, MoHinhDaDung M, ChuanBanVe C) Ve(string tep)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var c = ChuanBanVe.MacDinh();
            return (new MatBangDinhVi(m, c, new TuyChonMatBang { Ngay = "01/01/2027" }).Tao(), m, c);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json", 150)]
        [InlineData("mau2_thep_2nhip_2x30x120.json", 200)]
        [InlineData("mau3_btct_18x54_van_phong.json", 100)]
        public void MauBanVe_TyLeVaTuKiemTra(string tep, int tyLe)
        {
            var (to, m, c) = Ve(tep);
            Assert.Equal(tyLe, to.TyLe);
            Assert.Empty(to.GhiChuBoCuc);
            var loi = KiemTraBanVe.KiemTra(to, c);
            Assert.True(loi.Count == 0, string.Join("\n", loi));

            // Mỗi trục có đủ đầu trục ở hai đầu.
            var dauTruc = to.ThucThe.OfType<Chu>().Where(x => x.VaiTro == VaiTroChu.DauTruc).GroupBy(x => x.NoiDung).ToDictionary(g => g.Key, g => g.Count());
            foreach (var t in m.LuoiTruc.TrucNgang.Concat(m.LuoiTruc.TrucDoc))
                Assert.Equal(2, dauTruc.GetValueOrDefault(t.Ten));

            // Đủ ký hiệu cột.
            Assert.Equal(m.Cot.Count, to.ThucThe.OfType<ChenKhoi>().Count(k => k.TenKhoi.StartsWith("NX_COT")) - m.Cot.Select(x => x.Loai).Distinct().Count());
        }

        [Fact]
        public void KichThuoc_BaLopPhiaDuoi()
        {
            var (to, m, _) = Ve("mau1_thep_1nhip_24x72.json");
            var duoi = to.ThucThe.OfType<KichThuocThang>().Where(k => k.Goc == 0 && k.DiemDuongKichThuoc.Y < 0)
                .GroupBy(k => System.Math.Round(k.DiemDuongKichThuoc.Y)).OrderByDescending(g => g.Key).ToList();
            Assert.Equal(3, duoi.Count);
            Assert.Equal(new[] { 200.0, 72000, 200 }, new[] { duoi[0].First().GiaTri, duoi[2].Single().GiaTri, duoi[0].Last().GiaTri });
            Assert.Equal(12, duoi[1].Count());
            Assert.All(duoi[1], k => Assert.Equal(6000, k.GiaTri, 3));
        }

        [Fact]
        public void TuChonTyLe_LonHonKhiNhaDai()
        {
            var ct = TroGiup.XuongThep(soBuoc: 40); // 240 m
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var to = new MatBangDinhVi(m, ChuanBanVe.MacDinh()).Tao();
            Assert.True(to.TyLe > 200);
            Assert.NotEmpty(to.GhiChuBoCuc);
        }

        [Fact]
        public void GhiDxf_DocLaiDuoc()
        {
            var (to, _, c) = Ve("mau2_thep_2nhip_2x30x120.json");
            var tep = Path.Combine(Path.GetTempPath(), "nx_test_mau2.dxf");
            new BoGhiDxf().Ghi(to, c, tep);
            var doc = netDxf.DxfDocument.Load(tep);
            Assert.NotNull(doc);
            Assert.Contains(doc.Layers, l => l.Name == "8.DTC-TRUC");
            Assert.True(doc.Entities.Dimensions.Count() > 40);
            Assert.Contains(doc.Entities.Texts, t => t.Value == "KHE NHIỆT ĐỘ");
            Assert.Contains(doc.Entities.Texts, t => t.Value == MatBangDinhVi.TenBanVe);
        }

        [Fact]
        public void DoDacChu_SatVoiArial()
        {
            // "6000" Arial cao chữ hoa 1 → 4 × 0,556 / 0,716 ≈ 3,106 (× hệ số rộng 0,85 × dự phòng 4%).
            Assert.Equal(3.106 * 0.85 * 1.04, DoDacChu.ChieuRong("6000", 1), 2);
            Assert.True(DoDacChu.ChieuRong("Ầ", 1) >= DoDacChu.ChieuRong("A", 1));
        }
    }
}
