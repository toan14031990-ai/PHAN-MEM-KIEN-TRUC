using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Nút Xuất ETABS, Xuất Revit: tệp ghi ra dùng được và mang tiết diện đã tính.</summary>
    public class XuatMoHinhTinhTests : IDisposable
    {
        private readonly string _tm = Path.Combine(Path.GetTempPath(), "nx_mh_" + Guid.NewGuid().ToString("N"));
        public void Dispose() { if (Directory.Exists(_tm)) Directory.Delete(_tm, true); }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau3_btct_18x54_van_phong")]
        [InlineData("mau5_btct_2tang_78x33")]
        [InlineData("xuong_55x98_van_phong_ngoai")]
        public void XuatEtabsVaRevit_TepDungDuoc(string ma)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ma + ".json")).CongTrinh!;
            string goc = JsonTuyChon.Ghi(ct);

            var e = XuatMoHinhTinh.Etabs(ct, Path.Combine(_tm, ma + ".e2k"), "27/12/2026");
            Assert.DoesNotContain(e.CanhBao, c => c.StartsWith("Tự kiểm tra"));
            Assert.Equal(e.CanhBao.Count, e.CanhBao.Distinct().Count());
            string e2k = File.ReadAllText(e.Tep.Single());
            foreach (var muc in new[] { "$ STORIES", "$ POINT COORDINATES", "$ LINE CONNECTIVITIES", "$ LOAD COMBINATIONS" }) Assert.Contains(muc, e2k);

            var r = XuatMoHinhTinh.Revit(ct, Path.Combine(_tm, ma + "_REVIT"), "27/12/2026");
            Assert.Equal(XuatMoHinhTinh.TenTepRevit(Path.Combine(_tm, ma + "_REVIT")), r.Tep);
            var doc = DocGhiMoHinh.DocTep(r.Tep[0]).CongTrinh!;
            Assert.NotNull(doc.KetCau!.DaThietKe);
            Assert.True(DungMoHinh.Dung(doc).ThanhCong);
            string ifc = File.ReadAllText(r.Tep[1]);
            Assert.StartsWith("ISO-10303-21;", ifc);
            Assert.Contains("IFCCOLUMN(", ifc);

            Assert.Equal(goc, JsonTuyChon.Ghi(ct)); // xuất không được sửa phương án đang soạn
        }

        [Fact]
        public void TepRevitGanNhat_TepDaXoaThiBo()
        {
            Directory.CreateDirectory(_tm);
            string nho = Path.Combine(_tm, "con", "nho.txt"), tep = Path.Combine(_tm, "Nhà xưởng.json");
            Assert.Null(TepRevitGanNhat.Doc(nho));
            File.WriteAllText(tep, "{}");
            TepRevitGanNhat.Ghi(tep, nho);
            Assert.Equal(tep, TepRevitGanNhat.Doc(nho));
            File.Delete(tep);
            Assert.Null(TepRevitGanNhat.Doc(nho));
        }
    }
}
