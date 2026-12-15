using System.IO;
using System.Linq;
using CapPhep.Core.BaoCao;
using CapPhep.Core.DocTep;
using CapPhep.Core.QuyTac;
using CapPhep.TepTin;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Xunit;

namespace CapPhep.Tests
{
    /// <summary>Xuất bộ hồ sơ: chọn đúng văn bản theo kết quả phân loại, thông tin tự điền tô đỏ, ô thiếu tô vàng.</summary>
    public class XuatBoHoSoTests
    {
        private static readonly string ThuMuc = Path.Combine(System.AppContext.BaseDirectory, "mau");

        private static Core.MoHinh.KetQuaPhanLoai PhanLoai(string ten) =>
            new PhanLoaiDuAn().PhanLoai(BaoCaoVanBan.DocHoSo(Path.Combine(ThuMuc, ten)));

        [Fact]
        public void CaiTaoBenTrong_KTKT_MienPhep_CoThongBaoKhoiCong_KhongCoDonGPXD()
        {
            var ma = XuatBoHoSo.ChonVanBan(PhanLoai("cai_tao_ben_trong.json")).Select(v => v.Ma).ToList();
            Assert.Contains("Mau04", ma);
            Assert.Contains("KhungKTKT", ma);
            Assert.Contains("KhoiCong", ma);
            Assert.DoesNotContain("DonGPXD", ma);
            Assert.DoesNotContain("Mau05", ma);
        }

        [Theory]
        [InlineData("kcn_co_khi.json")]
        [InlineData("ccn_thue_xuong.json")]
        [InlineData("cai_tao_ben_trong.json")]
        public void XuatDuBo_MoLaiDuoc_ChuDoVaNenVang(string ten)
        {
            var kq = PhanLoai(ten);
            kq.HoSo.NguoiDaiDien = "Nguyễn Văn Mẫu";
            var goc = Path.Combine(Path.GetTempPath(), "bo_ho_so_test_" + Path.GetFileNameWithoutExtension(ten));
            if (Directory.Exists(goc)) Directory.Delete(goc, true);
            var x = XuatBoHoSo.Xuat(kq, goc);
            Assert.True(Directory.Exists(x.ThuMuc));
            foreach (var v in x.VanBan)
            {
                Assert.True(File.Exists(v.DuongDan), v.TenTep);
                using var doc = WordprocessingDocument.Open(v.DuongDan, false);
                var body = doc.MainDocumentPart!.Document.Body!;
                Assert.DoesNotContain("«", body.InnerText);
                Assert.DoesNotContain("‹", body.InnerText);
                if (v.Ma == "KetQua") continue;
                var runs = body.Descendants<Run>().ToList();
                // Có chữ đỏ (tự điền) và chữ nền vàng (thiếu).
                Assert.Contains(runs, r => r.RunProperties?.Color?.Val?.Value == VanBanWord.MauDo && r.InnerText.Trim().Length > 0);
                Assert.Contains(runs, r => r.RunProperties?.Highlight != null);
            }
        }

        [Fact]
        public void MauThietKe_ThamTra_ThuyetMinh_DuocChonTheoBuoc()
        {
            var nckt = XuatBoHoSo.ChonVanBan(PhanLoai("kcn_co_khi.json")).Select(v => v.Ma).ToList();
            Assert.Contains("ThamTraTKCS", nckt);
            Assert.Contains("ThuyetMinhTKTC", nckt);
            Assert.Contains("ThamTraTKTC", nckt);
            var ktkt = XuatBoHoSo.ChonVanBan(PhanLoai("cai_tao_ben_trong.json")).Select(v => v.Ma).ToList();
            Assert.DoesNotContain("ThamTraTKCS", ktkt);
            Assert.Contains("ThuyetMinhTKTC", ktkt);
            Assert.Contains("ThamTraTKTC", ktkt);
        }

        [Fact]
        public void ThuyetMinhTKTC_CoTungCongTrinhChuDo_VaTieuChuanTuCauHinh()
        {
            var kq = PhanLoai("kcn_co_khi.json");
            var goc = Path.Combine(Path.GetTempPath(), "bo_ho_so_test_tktc");
            if (Directory.Exists(goc)) Directory.Delete(goc, true);
            var x = XuatBoHoSo.Xuat(kq, goc);
            var ch = Core.CauHinh.CauHinhCapPhep.MacDinh();
            Assert.Contains(ch.TieuChuan.BoMon, b => b.Ma == "KetCau" && b.Ds.Count > 0);
            foreach (var ma in new[] { "ThuyetMinhTKTC", "ThamTraTKTC", "ThamTraTKCS", "KhungNCKT" })
            {
                using var doc = WordprocessingDocument.Open(x.VanBan.First(v => v.Ma == ma).DuongDan, false);
                var body = doc.MainDocumentPart!.Document.Body!;
                var runs = body.Descendants<Run>().ToList();
                foreach (var k in kq.CongTrinh)
                    Assert.Contains(runs, r => r.InnerText.Contains(k.CongTrinh.Ten) && r.RunProperties?.Color?.Val?.Value == VanBanWord.MauDo);
                Assert.Contains("QCVN 06:2022/BXD", body.InnerText);
            }
        }

        [Fact]
        public void XemTruoc_Rtf_CoChuDoNenVangVaBang()
        {
            var kq = PhanLoai("kcn_co_khi.json");
            var goc = Path.Combine(Path.GetTempPath(), "bo_ho_so_test_rtf");
            if (Directory.Exists(goc)) Directory.Delete(goc, true);
            var x = XuatBoHoSo.Xuat(kq, goc);
            foreach (var v in x.VanBan)
            {
                var rtf = XemTruocWord.Rtf(v.DuongDan);
                Assert.StartsWith("{\\rtf1", rtf);
                Assert.Equal(rtf.Count(c => c == '{') - rtf.Split("\\{").Length + 1, rtf.Count(c => c == '}') - rtf.Split("\\}").Length + 1);
                if (v.Ma != "KetQua") { Assert.Contains("\\cf2", rtf); Assert.Contains("\\highlight3", rtf); }
            }
            Assert.Contains("\\cellx", XemTruocWord.Rtf(x.VanBan.First(v => v.Ma == "ThamTraTKCS").DuongDan));
        }

        [Theory]
        [InlineData("kcn_co_khi.json")]
        [InlineData("ccn_thue_xuong.json")]
        [InlineData("cai_tao_ben_trong.json")]
        public void DanhMuc_MucCoVanBan_DeuDuocLap(string ten)
        {
            var kq = PhanLoai(ten);
            var ma = XuatBoHoSo.ChonVanBan(kq).Select(v => v.Ma).ToHashSet();
            var bo = DanhMucHoSoChiTiet.Lap(kq);
            Assert.Contains(bo.SelectMany(b => b.Muc), m => m.VanBan != null);
            foreach (var b in bo)
            {
                Assert.Contains("DM_" + b.Ma, ma);
                foreach (var m in b.Muc.Where(m => m.VanBan != null)) Assert.True(ma.Contains(m.VanBan!), b.Ma + ": " + m.VanBan);
            }
        }

        [Fact]
        public void TenChuDauTu_TrongDon_LaChuDo()
        {
            var kq = PhanLoai("kcn_co_khi.json");
            var goc = Path.Combine(Path.GetTempPath(), "bo_ho_so_test_do");
            if (Directory.Exists(goc)) Directory.Delete(goc, true);
            var x = XuatBoHoSo.Xuat(kq, goc);
            foreach (var v in x.VanBan.Where(v => v.Ma != "KetQua" && v.Ma != "DanhMuc"))
            {
                using var doc = WordprocessingDocument.Open(v.DuongDan, false);
                var runs = doc.MainDocumentPart!.Document.Body!.Descendants<Run>();
                var coTen = runs.Where(r => r.InnerText.Contains(kq.HoSo.NhaDauTu) || r.InnerText.Contains(kq.HoSo.NhaDauTu.ToUpperInvariant())).ToList();
                Assert.NotEmpty(coTen);
                Assert.All(coTen, r => Assert.Equal(VanBanWord.MauDo, r.RunProperties?.Color?.Val?.Value));
            }
        }

        [Fact]
        public void DanhDau_TachDungKieu()
        {
            var d = VanBanWord.TachDanhDau("A «đỏ» B ‹vàng› ⟦đậm «đỏ đậm»⟧");
            Assert.Equal(new[] { "A ", "đỏ", " B ", "vàng", " ", "đậm ", "đỏ đậm" }, d.Select(x => x.chu).ToArray());
            Assert.Equal(VanBanWord.KieuChu.DaDien | VanBanWord.KieuChu.Dam, d[6].kieu);
        }

        [Fact]
        public void DocGcn_ThongTinNhaDauTu()
        {
            var t = File.ReadAllText(Path.Combine(System.AppContext.BaseDirectory, "MauGcn", "gcn_kcn_co_khi.txt"));
            var hs = DocGiayChungNhan.Doc(t).HoSo;
            Assert.Equal("0000000001", hs.MaSoDoanhNghiep);
            Assert.StartsWith("Lô CN08, Khu công nghiệp Gia Bình II", hs.DiaChiTruSo);
            Assert.Equal("BAN QUẢN LÝ CÁC KHU CÔNG NGHIỆP BẮC NINH", hs.CoQuanCapGcn);
            Assert.StartsWith("Kể từ ngày được cấp", hs.ThoiHanHoatDong);
        }

        [Fact]
        public void DocGcn_NguoiDaiDien_TienDo()
        {
            const string t = "Nhà đầu tư: CÔNG TY TNHH MẪU B\nMã số doanh nghiệp: 0101 234 567\nĐịa chỉ trụ sở: Lô A1, KCN Mẫu, tỉnh Bắc Ninh.\n" +
                             "Điện thoại: 0222.123.456\nĐại diện theo pháp luật: Ông NGUYỄN VĂN A; Chức danh: Tổng giám đốc\n" +
                             "Điều 1: Nội dung dự án\n1. Tên dự án: NHÀ MÁY B\n8. Tiến độ thực hiện dự án: Quý I/2027 khởi công; Quý IV/2027 đi vào hoạt động.\n9. Ưu đãi";
            var hs = DocGiayChungNhan.Doc(t).HoSo;
            Assert.Equal("0101234567", hs.MaSoDoanhNghiep);
            Assert.Equal("NGUYỄN VĂN A", hs.NguoiDaiDien);
            Assert.Equal("Tổng giám đốc", hs.ChucVuNguoiDaiDien);
            Assert.Equal("0222.123.456", hs.SoDienThoai);
            Assert.Equal("Quý I/2027 khởi công; Quý IV/2027 đi vào hoạt động", hs.TienDoThucHien);
        }
    }
}
