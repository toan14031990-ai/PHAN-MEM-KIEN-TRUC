using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Thuyết minh kiến trúc, kết cấu, biện pháp thi công: đủ mục, ra đủ Word và PDF, số liệu khớp mô hình và tiến độ.</summary>
    public class ThuyetMinhTests : IDisposable
    {
        private readonly string _tm = Path.Combine(Path.GetTempPath(), "nx_tm_" + Guid.NewGuid().ToString("N"));
        public void Dispose() { if (Directory.Exists(_tm)) Directory.Delete(_tm, true); }

        private static CongTrinh Mau(string ma) => ThuVienMau.MacDinh().Tim(ma) is { } m
            ? DungTuThongSo.Dung(m.ThongSo).CongTrinh : DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ma + ".json")).CongTrinh!;

        private KetQuaThuyetMinh Xuat(string ma, params PhanThuyetMinh[] phan)
        {
            var tc = new TuyChonThuyetMinh { Ngay = "26/12/2026", KhoiCong = new DateTime(2027, 3, 1) };
            tc.Phan.AddRange(phan);
            return XuatThuyetMinh.Xuat(Mau(ma), Path.Combine(_tm, ma), tc);
        }

        private static string ChuWord(string tep)
        {
            using var z = ZipFile.OpenRead(tep);
            using var r = new StreamReader(z.GetEntry("word/document.xml")!.Open());
            return System.Net.WebUtility.HtmlDecode(Regex.Replace(r.ReadToEnd(), "<[^>]+>", " "));
        }

        [Theory]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        [InlineData("VP3T-16x30")]
        public void BaTap_DuWordPdf_KhongNoiTinhSoBo(string ma)
        {
            var kq = Xuat(ma, PhanThuyetMinh.KienTruc, PhanThuyetMinh.KetCau, PhanThuyetMinh.ThiCong);
            // Ba tập Word và PDF, thêm mô hình tính của tập kết cấu (.e2k và .json).
            Assert.Equal(8, kq.Tep.Count);
            Assert.Equal(3, kq.Tep.Count(t => t.EndsWith(".docx")));
            Assert.Equal(3, kq.Tep.Count(t => t.EndsWith(".pdf")));
            Assert.Single(kq.Tep, t => t.EndsWith("_MO-HINH-ETABS.e2k"));
            Assert.Single(kq.Tep, t => t.EndsWith("_MO-HINH-ETABS.json"));
            Assert.All(kq.Tep, t => Assert.True(new FileInfo(t).Length > 5000, t));
            foreach (var t in kq.Tep.Where(t => t.EndsWith(".docx")))
            {
                string chu = ChuWord(t);
                Assert.DoesNotContain("sơ bộ", chu, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotMatch(@"mốc \d", chu); // tên mốc phát triển nội bộ
                Assert.DoesNotContain("raSoat", chu);
                Assert.DoesNotContain("BieuThuc", chu); // ô công thức của Excel in nguyên đối tượng
                Assert.DoesNotMatch(@"\b(NhaMay|CongTruong|SongVuong|BongThuyTinh|GachRong|PanelEps)\b", chu); // mã trong cấu hình
            }
            Assert.Contains("thông số đã nhập", ChuWord(kq.Tep.Single(t => t.EndsWith("_THUYET-MINH-KET-CAU.docx"))));
        }

        [Fact]
        public void BienPhap_NgayVaCongViec_KhopTienDo()
        {
            var kq = Xuat("mau2_thep_2nhip_2x30x120", PhanThuyetMinh.ThiCong);
            string chu = ChuWord(kq.Tep.Single(t => t.EndsWith(".docx")));
            Assert.Contains("01/03/2027", chu);
            Assert.Contains(kq.TienDo!.HoanThanh.ToString("dd/MM/yyyy"), chu);
            Assert.Contains("Ép cọc", chu);
        }

        [Fact]
        public void NhaBeTong_KhongVietLapCotKeoThep()
        {
            var ds = Xuat("mau3_btct_18x54_van_phong", PhanThuyetMinh.ThiCong);
            if (ds.TienDo!.CongViec.Any(v => v.Ma is "LD_COT" or "LD_KEO")) return; // mẫu đổi sang kèo thép thì mục khung thép là đúng
            Assert.DoesNotContain("Lắp dựng khung thép", ChuWord(ds.Tep.Single(t => t.EndsWith(".docx"))));
        }

        [Fact]
        public void NhaVanPhong_KienTruc_KhongGoiLaXuong()
        {
            string chu = ChuWord(Xuat("VP3T-16x30", PhanThuyetMinh.KienTruc).Tep.Single(t => t.EndsWith(".docx")));
            Assert.DoesNotContain("xưởng", chu, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(540, 860, 810, 860, true)]   // vật liệu quyết định lực lớn nhất
        [InlineData(380, 860, 570, 760, true)]   // 2 lần tải thiết kế quyết định
        [InlineData(690, 860, 1040, 860, false)] // vật liệu không đủ
        public void LucEp_TheoTcvn9394(double tai, double vatLieu, double min, double max, bool hopLe)
        {
            var e = new Core.QuyTac.LucEpCoc(tai, vatLieu);
            Assert.Equal((min, max, hopLe), (e.NhoNhat, e.LonNhat, e.HopLe));
        }

        [Fact]
        public void ChiLayWord_KhongDeLaiPdf()
        {
            var tc = new TuyChonThuyetMinh { Pdf = false };
            tc.Phan.Add(PhanThuyetMinh.KienTruc);
            string goc = Path.Combine(_tm, "a");
            var kq = XuatThuyetMinh.Xuat(Mau("VP3T-16x30"), goc, tc);
            Assert.Equal(XuatThuyetMinh.TenTep(goc, tc), kq.Tep);
            Assert.Single(Directory.GetFiles(_tm));
        }

        [Theory]
        [InlineData("a.docx", "a")]
        [InlineData("a.PDF", "a")]
        [InlineData("Nha 60.90", "Nha 60.90")]
        public void BoDuoi_ChiBoDuoiWordPdf(string ten, string kq) => Assert.Equal(kq, XuatThuyetMinh.BoDuoi(ten));
    }
}
