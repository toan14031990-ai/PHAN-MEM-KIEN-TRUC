using System.Linq;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    public class DatTenTrucTests
    {
        [Theory]
        [InlineData(0, "1")]
        [InlineData(1, "2")]
        [InlineData(19, "20")]
        public void TrucNgang_DanhSo(int i, string ten) => Assert.Equal(ten, DatTenTruc.TrucNgang(i));

        [Theory]
        [InlineData(0, "A")]
        [InlineData(7, "H")]
        [InlineData(8, "J")]   // bỏ I
        [InlineData(12, "N")]
        [InlineData(13, "P")]  // bỏ O
        [InlineData(23, "Z")]
        [InlineData(24, "AA")]
        [InlineData(25, "AB")]
        public void TrucDoc_BoIvaO(int i, string ten) => Assert.Equal(ten, DatTenTruc.TrucDoc(i));

        [Fact]
        public void TrucDoc_KhongBaoGioCoIHoacO()
        {
            var ten = Enumerable.Range(0, 700).Select(DatTenTruc.TrucDoc).ToList();
            Assert.DoesNotContain(ten, t => t.Contains('I') || t.Contains('O'));
            Assert.Equal(ten.Count, ten.Distinct().Count());
        }

        [Fact]
        public void TrucPhu_DatTen()
        {
            Assert.Equal("1a", DatTenTruc.TrucPhuNgang("1", 1));
            Assert.Equal("12b", DatTenTruc.TrucPhuNgang("12", 2));
            Assert.Equal("A'", DatTenTruc.TrucPhuDoc("A", 1));
            Assert.Equal("B''", DatTenTruc.TrucPhuDoc("B", 2));
        }

        [Fact]
        public void LuoiTruc_CoTrucPhu_SapXepVaDatTen()
        {
            var l = LuoiTruc.Dung(new double[] { 6000, 6000 }, new double[] { 18000 }, new[]
            {
                new Core.MoHinh.TrucPhu { Phuong = Core.MoHinh.PhuongTruc.Doc, SauTruc = "A", KhoangCach = 12000 },
                new Core.MoHinh.TrucPhu { Phuong = Core.MoHinh.PhuongTruc.Doc, SauTruc = "A", KhoangCach = 6000 },
                new Core.MoHinh.TrucPhu { Phuong = Core.MoHinh.PhuongTruc.Ngang, SauTruc = "1", KhoangCach = 3000 },
            });
            Assert.Equal(new[] { "1", "1a", "2", "3" }, l.TrucNgang.Select(t => t.Ten));
            Assert.Equal(new[] { "A", "A'", "A''", "B" }, l.TrucDoc.Select(t => t.Ten));
            Assert.Equal(6000, l.Tim("A'")!.ToaDo);
            Assert.Equal(12000, l.Tim("A''")!.ToaDo);
            Assert.Equal(3000, l.Tim("1a")!.ToaDo);
            Assert.Equal(12000, l.ChieuDai);
        }
    }
}
