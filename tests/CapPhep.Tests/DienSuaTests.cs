using System.IO;
using System.Linq;
using CapPhep.Core.BaoCao;
using CapPhep.Core.QuyTac;
using CapPhep.TepTin;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Điền ô vàng trong cửa sổ xem, đánh dấu giấy tờ đã có, gộp PDF.</summary>
    public class DienSuaTests
    {
        private static Core.MoHinh.KetQuaPhanLoai PhanLoai(string ten) =>
            new PhanLoaiDuAn().PhanLoai(BaoCaoVanBan.DocHoSo(Path.Combine(System.AppContext.BaseDirectory, "mau", ten)));

        private static string ThuMuc(string ten)
        {
            var p = Path.Combine(Path.GetTempPath(), ten);
            if (Directory.Exists(p)) Directory.Delete(p, true);
            return p;
        }

        [Fact]
        public void DienOVang_LapLai_ThanhChuDo()
        {
            var kq = PhanLoai("kcn_co_khi.json");
            var x = XuatBoHoSo.Xuat(kq, ThuMuc("dien_sua_1"));
            var o = XemTruocWord.TimOTrong(x.VanBan.Select(v => (v.DuongDan, v.TenTep)));
            Assert.NotEmpty(o);
            Assert.All(o, k => Assert.Contains(k.GoiY, c => char.IsLetter(c)));
            var goiY = o.First(k => k.SoCho >= 1).GoiY;
            kq.HoSo.DienThem[goiY] = "GIÁ TRỊ ĐÃ ĐIỀN";
            var y = XuatBoHoSo.XuatVao(kq, x.ThuMuc);
            Assert.Equal(x.ThuMuc, y.ThuMuc);
            bool coDo = false;
            foreach (var v in y.VanBan.Where(v => v.Ma != "KetQua"))
            {
                using var doc = WordprocessingDocument.Open(v.DuongDan, false);
                var runs = doc.MainDocumentPart!.Document.Body!.Descendants<Run>().ToList();
                Assert.DoesNotContain(runs, r => r.RunProperties?.Highlight != null && r.InnerText.Trim() == goiY);
                coDo |= runs.Any(r => r.InnerText == "GIÁ TRỊ ĐÃ ĐIỀN" && r.RunProperties?.Color?.Val?.Value == VanBanWord.MauDo);
            }
            Assert.True(coDo);
            Assert.DoesNotContain(XemTruocWord.TimOTrong(y.VanBan.Select(v => (v.DuongDan, v.TenTep))), k => k.GoiY == goiY);
        }

        [Fact]
        public void DanhDauDaCo_MaOnDinh_VaGhiVaoDanhMucWord()
        {
            var kq = PhanLoai("kcn_co_khi.json");
            var bo = DanhMucHoSoChiTiet.Lap(kq);
            var ma = bo.SelectMany(b => b.Muc).Select(m => m.Ma).ToList();
            Assert.All(ma, m => Assert.False(string.IsNullOrEmpty(m)));
            Assert.Equal(ma.Count, ma.Distinct().Count());
            Assert.Equal(ma, DanhMucHoSoChiTiet.Lap(kq).SelectMany(b => b.Muc).Select(m => m.Ma).ToList());
            var muc = bo[0].Muc[1];
            kq.HoSo.DaCo.Add(muc.Ma);
            var x = XuatBoHoSo.Xuat(kq, ThuMuc("dien_sua_2"));
            using var doc = WordprocessingDocument.Open(x.VanBan.First(v => v.Ma == "DM_" + bo[0].Ma).DuongDan, false);
            Assert.Contains("✓ Đã có", doc.MainDocumentPart!.Document.Body!.InnerText);
        }

        [Fact]
        public void GopPdf_HaiTep_HaiTrang()
        {
            var tm = ThuMuc("gop_pdf");
            Directory.CreateDirectory(tm);
            string Tao(string ten)
            {
                var b = new PdfDocumentBuilder();
                var f = b.AddStandard14Font(Standard14Font.Helvetica);
                b.AddPage(UglyToad.PdfPig.Content.PageSize.A4).AddText(ten, 12, new UglyToad.PdfPig.Core.PdfPoint(50, 700), f);
                var p = Path.Combine(tm, ten + ".pdf");
                File.WriteAllBytes(p, b.Build());
                return p;
            }
            var ra = Path.Combine(tm, "gop.pdf");
            GopPdf.Gop(new[] { Tao("a"), Tao("b") }, ra);
            using var d = PdfDocument.Open(ra);
            Assert.Equal(2, d.NumberOfPages);
        }
    }
}
