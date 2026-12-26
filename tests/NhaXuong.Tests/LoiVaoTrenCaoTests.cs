using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Lối vào từ trên cao cho lực lượng chữa cháy, QCVN 06:2022/BXD mục 6.3.</summary>
    public class LoiVaoTrenCaoTests
    {
        private static KetQuaDung Dung(string mau) => DungMoHinh.Dung(DungTuThongSo.Dung(ThuVienMau.MacDinh().Tim(mau)!.ThongSo).CongTrinh);
        private static double Doc(CuaDinhVi c) => Math.Abs(c.PhapTuyenTrong.X) > 0.5 ? c.Tam.Y : c.Tam.X;

        [Theory]
        [InlineData("T3T-30x54"), InlineData("T3T-60x90"), InlineData("B3T-60x90")]
        public void Dung_kich_thuoc_dung_cho_va_du_so_luong(string mau)
        {
            var kq = Dung(mau); var m = kq.MoHinh!; var ds = m.KienTruc.Cua.Where(c => c.LaLoiVaoTrenCao).ToList(); var nt = m.CongTrinh.KhoiNha.NhieuTang!;
            Assert.NotEmpty(ds); Assert.All(ds, c => Assert.InRange(c.Tang, 2, nt.SoTang));
            // 6.3.4: mép dưới cao không quá 1100, mép trên không thấp hơn 1800, ô mở rộng từ 850, cao từ 1000 (khung 50 mỗi phía, ô giữa của cửa rộng từ 2000 không dưới 850).
            Assert.All(ds, c => { Assert.True(c.CaoDoBau + 50 <= 1100); Assert.True(c.CaoDoBau + c.Cao - 650 >= 1800); Assert.True(c.Cao - 700 >= 1000); Assert.True(c.Rong is >= 950 and <= 1200 || c.Rong >= 2000); });
            // 6.3.2: không mở vào buồng thang, khu vệ sinh; 6.3.1: không bị giằng cột chắn.
            foreach (var c in ds.Where(c => Math.Abs(c.PhapTuyenTrong.Y) > 0.5))
            {
                double nua = c.Rong <= 1200 ? c.Rong / 2 : c.Rong / 4, z0 = nt.CaoDoSan(c.Tang) + c.CaoDoBau, z1 = z0 + c.Cao;
                foreach (var g in m.KetCau.GiangCotDs.Where(g => g.Mat == c.Tuong!.Truc))
                    for (int i = 0; i <= 200; i++)
                    {
                        double k = i / 200.0, x = g.X0 + (g.X1 - g.X0) * k, z = g.Z0 + (g.Z1 - g.Z0) * k;
                        Assert.False(Math.Abs(x - c.Tam.X) < nua && z > z0 && z < z1, $"{c.Ma} tầng {c.Tang} trục {c.Tuong!.Truc} tại {c.Tam.X:0} bị giằng chắn");
                    }
                Assert.DoesNotContain(m.KienTruc.KhuVeSinh, k => Math.Min(Math.Abs(k.Y0 - c.Tam.Y), Math.Abs(k.Y1 - c.Tam.Y)) < 1500 && k.X1 > c.Tam.X - c.Rong / 2 && k.X0 < c.Tam.X + c.Rong / 2);
            }
            // 6.3.5: chỗ nào cách nhau quá 20 m thì phải có cảnh báo nêu đúng trục và tầng.
            foreach (var g in ds.GroupBy(c => (c.Tuong!.Truc, c.Tang)))
            {
                var s = g.Select(Doc).OrderBy(v => v).ToList();
                if (s.Zip(s.Skip(1), (a, b) => b - a).Any(d => d > 20001)) Assert.Contains(kq.ThongBao, t => t.MucDo == NhaXuong.Core.KiemTra.MucDo.CanhBao && t.NoiDung.Contains($"{g.Key.Truc} tầng {g.Key.Tang}") && t.NoiDung.Contains("6.3.5"));
            }
        }

        [Fact]
        public void Nha_mot_tang_khong_co() => Assert.DoesNotContain(Dung("T24-6-8-5T").MoHinh!.KienTruc.Cua, c => c.LaLoiVaoTrenCao);

        [Fact]
        public void Mo_hinh_3D_co_tam_giac_do_va_bien_chu()
        {
            var m = Dung("B3T-60x90").MoHinh!; var c = DungCanh.Dung(m);
            var khuon = c.Khuon.Where(k => k.Khoi.Any(x => x.Ten.StartsWith("Tam giác đỏ"))).ToList(); Assert.NotEmpty(khuon);
            foreach (var k in khuon)
            {
                Assert.Contains(k.Con, b => b.Khuon.Ten.Contains("470x170")); Assert.Contains(k.Khoi, x => x.Ten.StartsWith("Cánh mở quay"));
                var p = k.Khoi.First(x => x.Ten.StartsWith("Tam giác đỏ")).Mat.SelectMany(f => f.Vong).ToList(); Assert.Equal(300, p.Max(q => q.X) - p.Min(q => q.X), 1);
            }
            // 6.3.3: chữ cao tối thiểu 25 mm.
            var bien = khuon[0].Con.First(b => b.Khuon.Ten.Contains("470x170")).Khuon;
            Assert.All(bien.Khoi.Where(x => x.Ten == "Chữ").Select(x => x.Mat.SelectMany(f => f.Vong)).Select(v => v.Max(q => q.Z) - v.Min(q => q.Z)).OrderByDescending(h => h).Take(10), h => Assert.True(h >= 25));
        }

        [Fact]
        public void Ban_ve_co_tam_giac_do_va_hinh_bien()
        {
            var m = Dung("B3T-60x90").MoHinh!; var c = ChuanBanVe.MacDinh(); static int Do(System.Collections.Generic.IEnumerable<ThucThe> ds) => ds.OfType<ToMau>().Count(t => t.Lop == "KT-CHIULUA");
            foreach (int t in new[] { 2, 3 })
            {
                var to = new MatBangKienTruc(m, c, new TuyChonMatBang { KhungNhin = true }, ThuVienCua.MacDinh(), null, "") { TangXuong = t }.Tao();
                Assert.Equal(m.KienTruc.Cua.Count(k => k.LaLoiVaoTrenCao && k.Tang == t), Do(to.ThucThe));
            }
            // Mặt đứng: cửa là block theo mã, mỗi block lối vào có tam giác đỏ.
            var ma = m.KienTruc.Cua.Where(k => k.LaLoiVaoTrenCao).Select(k => k.Ma).Distinct().ToList();
            var khoi = Enumerable.Range(0, m.KienTruc.MatDung.Count).SelectMany(i => new MatDung(m, c, new TuyChonMatBang { KhungNhin = true }, i, "").Tao().Khoi).Where(k => k.Key.StartsWith("NX_CUADUNG_")).ToList();
            foreach (var x in ma) Assert.Contains(khoi, k => k.Key.EndsWith("_" + x) && Do(k.Value.ThucThe) > 0);
            Assert.DoesNotContain(khoi, k => Do(k.Value.ThucThe) > 0 && !ma.Any(x => k.Key.EndsWith("_" + x)));
            var bien = new ChiTietCua(m, c).TaoBienLoiVao()!; foreach (var d in new[] { "LỐI VÀO TỪ TRÊN CAO", "KHÔNG ĐƯỢC GÂY CẢN TRỞ" }) Assert.Contains(bien.ThucThe.OfType<Chu>(), k => k.NoiDung == d);
            Assert.Null(new ChiTietCua(Dung("T24-6-8-5T").MoHinh!, c).TaoBienLoiVao());
        }
    }
}
