using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.ThuyetMinh;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Phần dùng chung mốc 7: tài liệu thuyết minh (DOCX, PDF) và khai báo móng đã thiết kế (ketCau.mong).</summary>
    public class ThuyetMinhVaMongTests
    {
        private static TaiLieu Mau()
        {
            var t = new TaiLieu { TieuDe = "THUYẾT MINH THỬ", PhuDe = "Công trình thử" };
            t.Muc(1, "Số liệu").Doan("Đoạn văn tiếng Việt có dấu: ứng suất, độ võng.")
             .CongThuc("σ = N/A + M/W = 152,3 MPa ≤ f·γc = 230 MPa")
             .CanhBao("Không đạt: tăng tiết diện.");
            var hang = Enumerable.Range(1, 80).Select(i => new[] { i.ToString(), "C-A", "I600x250x8x12", (0.5 + i / 200.0).ToString("0.00") }).ToList();
            t.Bang(new[] { "STT", "Cấu kiện", "Tiết diện", "Hệ số" }, hang, "Bảng 1", new[] { 1, 2, 3, 1.5 }, new[] { 3 });
            t.NgatTrang().Muc(2, "Kết luận").Doan("Đạt.");
            return t;
        }

        [Fact]
        public void Docx_HopLe_ChuaChuVaCanhBao()
        {
            string f = Path.Combine(Path.GetTempPath(), "tm_thu.docx");
            GhiDocx.Ghi(Mau(), f);
            using var z = ZipFile.OpenRead(f);
            Assert.NotNull(z.GetEntry("[Content_Types].xml"));
            var doc = new StreamReader(z.GetEntry("word/document.xml")!.Open()).ReadToEnd();
            System.Xml.Linq.XDocument.Parse(doc); // XML hợp lệ
            Assert.Contains("σ = N/A + M/W", doc);
            Assert.Contains("CÔNG CỤ HỖ TRỢ", doc);
            Assert.Contains("Heading1", doc);
            Assert.Equal(81, System.Text.RegularExpressions.Regex.Matches(doc, "<w:tr>").Count);
            var ftr = new StreamReader(z.GetEntry("word/footer1.xml")!.Open()).ReadToEnd();
            Assert.Contains("kỹ sư có chứng chỉ", ftr);
        }

        [Fact]
        public void Pdf_NhieuTrang_A4()
        {
            string f = Path.Combine(Path.GetTempPath(), "tm_thu.pdf");
            GhiPdfThuyetMinh.Ghi(Mau(), f);
            var doc = PdfSharp.Pdf.IO.PdfReader.Open(f, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);
            Assert.True(doc.PageCount >= 3); // bảng 80 dòng tự ngắt trang + ngắt trang chủ động
            Assert.Equal(595.3, doc.Pages[0].Width.Point, 0);
        }

        [Fact]
        public void MongKhaiBao_ThayMongSoBo()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            var truoc = DungMoHinh.Dung(ct).MoHinh!.KetCau.TimLoaiMong("M1")!;
            Assert.False(truoc.DaThietKe);
            ct.KetCau ??= new KetCauKhaiBao();
            ct.KetCau.Mong = new List<MongKhaiBao>
            {
                new() { Ma = "M1", Bx = 2100, By = 2700, H = 500, ThepX = new ThepLuoiKhaiBao { Phi = 14, Buoc = 150 } },
                new() { LoaiCot = LoaiCot.Hoi, Bx = 1300, By = 1300 },
            };
            var kc = DungMoHinh.Dung(ct).MoHinh!.KetCau;
            var m1 = kc.TimLoaiMong("M1")!;
            Assert.True(m1.DaThietKe);
            Assert.Equal((2100.0, 2700.0, 500.0), (m1.Bx, m1.By, m1.H));
            Assert.Equal((14.0, 150.0), m1.ThepX);
            Assert.Equal((14.0, 150.0), m1.ThepY); // thép Y bỏ trống lấy như X
            var m2 = kc.TimLoaiMong("M2")!;
            Assert.Equal(1300, m2.Bx);
            Assert.Contains("ketCau.mong", m2.CanCu);
        }
    }
}
