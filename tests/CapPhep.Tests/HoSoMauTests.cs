using System.IO;
using System.Linq;
using CapPhep.Core.BaoCao;
using CapPhep.Core.QuyTac;
using CapPhep.TepTin;
using DocumentFormat.OpenXml.Packaging;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Chạy toàn bộ hồ sơ mẫu trong mau/cap_phep: phân loại được, xuất Word mở lại được.</summary>
    public class HoSoMauTests
    {
        private static readonly string ThuMuc = Path.Combine(System.AppContext.BaseDirectory, "mau");

        public static TheoryData<string> DanhSach()
        {
            var d = new TheoryData<string>();
            foreach (var f in Directory.GetFiles(ThuMuc, "*.json").OrderBy(f => f))
                d.Add(Path.GetFileName(f));
            return d;
        }

        [Theory]
        [MemberData(nameof(DanhSach))]
        public void HoSoMau_PhanLoai_XuatWord(string ten)
        {
            var hs = BaoCaoVanBan.DocHoSo(Path.Combine(ThuMuc, ten));
            var kq = new PhanLoaiDuAn().PhanLoai(hs);
            Assert.NotEmpty(kq.CongTrinh);
            Assert.NotEmpty(kq.DanhMucHoSo);
            Assert.Contains(kq.Nhom, n => n.Ten.StartsWith("6."));

            var tep = Path.Combine(Path.GetTempPath(), ten + ".docx");
            XuatWord.Ghi(kq, tep);
            using var doc = WordprocessingDocument.Open(tep, false);
            Assert.Contains("KẾT QUẢ PHÂN LOẠI", doc.MainDocumentPart!.Document.Body!.InnerText);
        }

        [Fact]
        public void CaiTaoBenTrong_MienPhep_BaoCaoKTKT()
        {
            var kq = new PhanLoaiDuAn().PhanLoai(BaoCaoVanBan.DocHoSo(Path.Combine(ThuMuc, "cai_tao_ben_trong.json")));
            Assert.True(kq.ChiLapBaoCaoKTKT);
            Assert.True(kq.MienGiayPhepToanDuAn);
        }
    }
}
