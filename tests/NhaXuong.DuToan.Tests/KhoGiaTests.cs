using System;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.Tests
{
    public sealed class KhoGiaTests : IDisposable
    {
        private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "kho_gia_test_" + Guid.NewGuid().ToString("N"));
        private readonly DanhMucVatTu _dm = DanhMucVatTu.MacDinh();

        public void Dispose() { if (Directory.Exists(_thuMuc)) Directory.Delete(_thuMuc, true); }

        private KyGia NhapVaLuu(KhoGia kho, string tep, string tinh, string? ky)
        {
            var k = NhapCongBoGia.Nhap(NhanDienTests.Mau(tep), tinh, ky, _dm, kho.DocTuDien());
            kho.Luu(k);
            return k;
        }

        [Fact]
        public void Luu_TaoDuTepVaBomUtf8()
        {
            var kho = new KhoGia(_thuMuc);
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", null);
            foreach (var duoi in new[] { ".json", ".csv", "_can_chon.csv", "_bao_cao.txt" })
                Assert.True(File.Exists(kho.DuongDanKy("Bắc Ninh", "2026-10", duoi)), duoi);
            var csv = File.ReadAllBytes(Path.Combine(_thuMuc, KhoGia.TenBangChung));
            Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, csv.Take(3).ToArray());
            var dong = DocBang.DocDongCsv(Encoding.UTF8.GetString(csv));
            Assert.Equal(KhoGia.CotBangGia, dong[0]);
            Assert.Equal(76, dong.Count);
            Assert.Contains(dong, d => d[2] == "XM.PCB40" && d[7] == "1580000" && d[9] == "TP. Bắc Ninh");
        }

        [Fact]
        public void LichSuNhieuKy_TimMacDinhLayKyMoiNhat()
        {
            var kho = new KhoGia(_thuMuc);
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", "10/2026");
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", "11/2026");
            NhapVaLuu(kho, "cbg_gia_lap_kieu_b.xlsx", "Thanh Hóa", null);

            var moi = kho.Tim("xi mang pcb40");
            Assert.Equal(4, moi.Count);                                   // 3 khu vực Bắc Ninh T11 + Thanh Hóa
            Assert.All(moi.Where(d => d.Tinh == "Bắc Ninh"), d => Assert.Equal("2026-11", d.Ky));

            var ls = kho.Tim("pcb40", tinh: "bac ninh", lichSu: true);
            Assert.Equal(6, ls.Count);
            Assert.Equal("2026-11", ls[0].Ky);

            Assert.Equal(3, kho.Tim("pcb40", tinh: "Bắc Ninh", ky: "2026-10").Count);
            Assert.Single(kho.Tim("thép D14"));
            Assert.Empty(kho.Tim("không có vật liệu này"));
        }

        [Fact]
        public void NhapLaiCungKy_ThayThe()
        {
            var kho = new KhoGia(_thuMuc);
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", null);
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xls", "Bắc Ninh", null);
            Assert.Single(kho.DocTatCa());
            Assert.Equal("cbg_gia_lap_kieu_a.xls", kho.Doc("Bắc Ninh", "2026-10")!.TepNguon);
        }

        [Fact]
        public void NguoiDungChon_CapNhatVaDungLaiKySau()
        {
            var kho = new KhoGia(_thuMuc);
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", null);
            var pChon = kho.DuongDanKy("Bắc Ninh", "2026-10", "_can_chon.csv");
            var dong = DocBang.DocDongCsv(File.ReadAllText(pChon));
            Assert.Equal(2, dong.Count);                                  // 1 tên cần chọn (hỏi một lần cho 3 khu vực)
            dong[1][dong[0].ToList().IndexOf("chon_ma")] = "THEP.D16";
            File.WriteAllText(pChon, string.Join("\n", dong.Select(d => string.Join(",", d.Select(KhoGia.Csv)))) + "\n", new UTF8Encoding(true));

            var (n, loi) = kho.ApDungChon(pChon, _dm);
            Assert.Equal(1, n);
            Assert.Empty(loi);
            var k = kho.Doc("Bắc Ninh", "2026-10")!;
            Assert.Equal(3, k.Dong.Count(d => d.MaNoiBo == "THEP.D16" && d.TrangThai == TrangThaiKhop.NguoiDungChon));
            Assert.Equal(0, BaoCao.Dem(k).CanChon);
            Assert.False(File.Exists(pChon));                             // không còn dòng cần chọn

            // Kỳ sau tự khớp nhờ từ điển.
            var k2 = NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", "12/2026");
            Assert.Equal(3, k2.Dong.Count(d => d.MaNoiBo == "THEP.D16" && d.TrangThai == TrangThaiKhop.NguoiDungChon));
        }

        [Fact]
        public void NguoiDungChon_MaSai_BaoLoi()
        {
            var kho = new KhoGia(_thuMuc);
            NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", null);
            var p = Path.Combine(_thuMuc, "chon.csv");
            File.WriteAllText(p, "tinh,ky,id,chon_ma\nBắc Ninh,2026-10,37,KHONG.CO\nBắc Ninh,2026-10,9999,THEP.D16\n");
            var (n, loi) = kho.ApDungChon(p, _dm);
            Assert.Equal(0, n);
            Assert.Equal(2, loi.Count);
            Assert.Contains("KHONG.CO", loi[0]);
        }

        [Fact]
        public void BaoCaoVanBan()
        {
            var kho = new KhoGia(_thuMuc);
            var k = NhapVaLuu(kho, "cbg_gia_lap_kieu_a.xlsx", "Bắc Ninh", null);
            var bc = BaoCao.TaoVanBan(k);
            Assert.Contains("khớp chắc chắn             : 69", bc);
            Assert.Contains("CẦN CHỌN (không chắc)      : 3", bc);
            Assert.Contains("Liên hệ", bc);
        }

        [Fact]
        public void Csv_BaoNgoacKhiCoDauPhay() => Assert.Equal("\"a, b\"", KhoGia.Csv("a, b"));
    }
}
