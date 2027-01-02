using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.SongNgu;
using NhaXuong.DuToan.MoHinh.TienDo;
using Xunit;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    public class TienDoSongNguTests
    {
        [Theory]
        [InlineData(NgonNguDich.Trung, "施工进度计划")]
        [InlineData(NgonNguDich.Anh, "Construction programme")]
        [InlineData(NgonNguDich.Han, "공정표")]
        public void ExcelVaProject_ChuVietTren_BanDichDuoi_CongThucGiuNguyen(NgonNguDich n, string tieuDe)
        {
            var tm = Path.Combine(Path.GetTempPath(), "nx_tdsn_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tm);
            try
            {
                var m = DuToanKienTrucTests.Dung("mau2_thep_2nhip_2x30x120");
                var kc = new DateTime(2027, 3, 1);
                var viet = XuatTienDo.Xuat(m, Path.Combine(tm, "v.xlsx"), new TuyChonXuatTienDo { KhoiCong = kc });
                var r = XuatTienDo.Xuat(m, Path.Combine(tm, "s.xlsx"), new TuyChonXuatTienDo { KhoiCong = kc, SongNgu = n });
                Assert.Empty(r.TienDo.ThieuDich);
                using var a = new XLWorkbook(viet.TepExcel); using var b = new XLWorkbook(r.TepExcel);
                foreach (var ws in a.Worksheets)
                {
                    var wb = b.Worksheet(ws.Name);
                    foreach (var o in ws.CellsUsed().Where(o => o.DataType == XLDataType.Text && !o.HasFormula))
                        Assert.Equal(o.GetString(), wb.Cell(o.Address).GetString().Split('\n')[0]);
                    foreach (var o in ws.CellsUsed().Where(o => o.HasFormula && !(ws.Name == XuatTienDoExcel.SheetTienDo && o.Address.RowNumber == 6)))
                        Assert.Equal(o.FormulaA1, wb.Cell(o.Address).FormulaA1);
                }
                var td = b.Worksheet(XuatTienDoExcel.SheetTienDo).Cell(1, 1).GetString().Split('\n');
                Assert.Equal("TIẾN ĐỘ THI CÔNG", td[0]);
                Assert.Contains(tieuDe, td[1], StringComparison.OrdinalIgnoreCase);

                string[] Ten(string tep) => XDocument.Load(tep).Descendants().Where(e => e.Name.LocalName == "Task").Select(e => e.Elements().First(x => x.Name.LocalName == "Name").Value).ToArray();
                var tv = Ten(viet.TepProject); var ts = Ten(r.TepProject);
                Assert.Equal(tv.Length, ts.Length);
                for (int i = 0; i < tv.Length; i++) Assert.StartsWith(tv[i] + " / ", ts[i]);
            }
            finally { Directory.Delete(tm, true); }
        }
    }
}
