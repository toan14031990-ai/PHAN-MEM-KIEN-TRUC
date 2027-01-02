using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Mốc 5 – luồng A: xếp tờ, đánh số, danh mục, khung tên, xuất PDF/DXF.</summary>
    public class HoSoTests
    {
        private static (BoHoSo Bo, XepHoSo Xep, ChuanBanVe C, CauHinhHoSo Ch) Tao(string tep, string kho = "A1")
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var c = ChuanBanVe.MacDinh();
            var ch = CauHinhHoSo.MacDinh();
            ch.KhoGiay = kho;
            var xep = new XepHoSo(m, c, ch, null, "01/01/2027");
            return (xep.Tao(), xep, c, ch);
        }

        private static IEnumerable<string> ChuKhungTen(ToHoSo t) =>
            t.Giay.ThucThe.Where(e => e.ThuocKhungTen).OfType<Chu>().Select(x => x.NoiDung);

        /// <summary>Kiểm thử toàn quy trình: bộ hồ sơ kiến trúc của mọi mẫu trong thư viện và câu mô tả ví dụ phải qua tự kiểm tra trình bày
        /// (trước đây lộ: chữ "KHỐI VĂN PHÒNG" đè mã cột hồi, kích thước đè số bậc thang, tên + diện tích WC nông chồng nhau / quá nhỏ,
        /// đường dẫn ghi chú mặt cắt cắt qua ký hiệu chi tiết).</summary>
        [Fact]
        public void ThuVienMau_VaMoTaViDu_BoHoSoKienTrucTuKiemTraSach()
        {
            var ds = NhaXuong.Core.NhapNhanh.ThuVienMau.MacDinh().Mau.Select(m => (m.Ma, m.ThongSo)).ToList();
            ds.Add(("mô tả ví dụ", NhaXuong.Core.NhapNhanh.DocMoTa.Doc("xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi").ThongSo));
            var tatCa = new List<string>();
            foreach (var (ma, ts) in ds)
            {
                var ct = NhaXuong.Core.NhapNhanh.DungTuThongSo.Dung(ts).CongTrinh;
                var m = DungMoHinh.Dung(ct).MoHinh!;
                var c = ChuanBanVe.MacDinh();
                var xep = new XepHoSo(m, c, CauHinhHoSo.MacDinh(), null, "01/01/2027");
                var bo = xep.Tao();
                tatCa.AddRange(KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen).Select(l => ma + ": " + l));
            }
            Assert.True(tatCa.Count == 0, string.Join("\n", tatCa));
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        public void MauA1_TuKiemTraSach_SoToLienTuc(string tep)
        {
            var (bo, xep, c, _) = Tao(tep);
            var loi = KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen);
            Assert.True(loi.Count == 0, string.Join("\n", loi));

            Assert.Equal(LoaiToHoSo.Bia, bo.To[0].Loai);
            Assert.Equal(LoaiToHoSo.DanhMuc, bo.To[1].Loai);
            Assert.Contains(bo.To, t => t.Loai == LoaiToHoSo.GhiChuChung);
            var ds = bo.ToDanhSo.ToList();
            Assert.Equal(bo.To.Count - 1, ds.Count);
            for (int i = 0; i < ds.Count; i++)
            {
                Assert.EndsWith($"KT-{i + 1:00}", ds[i].KyHieu);
                Assert.Equal($"{i + 1:00}/{ds.Count:00}", ds[i].SoTo);
            }
            // Đủ các loại bản vẽ, đúng thứ tự bộ.
            var ma = ds.SelectMany(t => t.MaHinh).ToList();
            string[] thuTu = { "MB-DINH-VI", "MB-KIEN-TRUC", "MB-MAI", "MAT-DUNG-1", "MAT-CAT-", "CT-THANG-", "THONG-KE-CUA" };
            var viTri = thuTu.Select(p => ma.FindIndex(x => x.StartsWith(p))).ToList();
            Assert.DoesNotContain(-1, viTri);
            Assert.Equal(viTri.OrderBy(x => x), viTri);
            // Mỗi tờ bản vẽ: tỷ lệ in trong bộ 1:50…1:200 (bảng không có tỷ lệ).
            foreach (var t in ds.Where(t => t.Loai == LoaiToHoSo.BanVe))
                Assert.All(t.CacTyLe, s => Assert.Contains(s, new[] { 5, 10, 20, 25, 50, 100, 150, 200 }));
        }

        /// <summary>Mặc định: logo NT kèm số điện thoại của anh Toản. Tệp chuẩn có tên đơn vị riêng thì chỉ ghi tên đó.</summary>
        [Theory]
        [InlineData("Dung", "", true)]
        [InlineData("Ngang", "", true)]
        [InlineData("Dung", "CÔNG TY ABC", false)]
        public void KhungTen_LogoNtVaSoDienThoai(string kieu, string tenCongTy, bool coLogo)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            var c = ChuanBanVe.MacDinh();
            c.KhungTen.Kieu = kieu;
            c.KhungTen.CongTy.Ten = tenCongTy;
            var bo = new XepHoSo(DungMoHinh.Dung(ct).MoHinh!, c, CauHinhHoSo.MacDinh(), null, "01/01/2027").Tao();
            foreach (var t in bo.ToDanhSo)
            {
                var chu = ChuKhungTen(t).ToList();
                Assert.Equal(coLogo, chu.Contains("SĐT: 0968 914 390"));
                Assert.Equal(coLogo ? 2 : 0, t.Giay.ThucThe.OfType<ToMau>().Count(m => m.ThuocKhungTen && m.Bien.Count > 4));
                if (!coLogo) Assert.Contains(tenCongTy, chu);
            }
        }

        [Fact]
        public void KhungTen_TuDienThongTinDuAn()
        {
            var (bo, _, _, _) = Tao("mau1_thep_1nhip_24x72.json");
            var t = bo.ToDanhSo.First(x => x.MaHinh.Contains("MB-DINH-VI"));
            var chu = string.Join("|", ChuKhungTen(t));
            Assert.Contains(t.KyHieu, chu);
            Assert.Contains(t.SoTo, chu);
            Assert.Contains(t.TyLe, chu);
            Assert.Contains("01/01/2027", chu);
            Assert.Contains("THIẾT KẾ CƠ SỞ", chu); // giai đoạn mặc định từ ho_so.json
            Assert.Equal("1:150", t.TyLe);
        }

        [Fact]
        public void DanhMuc_KhopSoToThucTe()
        {
            var (bo, _, _, _) = Tao("mau2_thep_2nhip_2x30x120.json");
            var chu = bo.To.Where(t => t.Loai == LoaiToHoSo.DanhMuc)
                .SelectMany(t => t.Giay.ThucThe.Where(e => !e.ThuocKhungTen).OfType<Chu>().Select(x => x.NoiDung)).ToList();
            foreach (var t in bo.ToDanhSo) Assert.Contains(t.KyHieu, chu);
            Assert.Contains(chu, s => s.Contains($"{bo.ToDanhSo.Count()} tờ"));
        }

        [Fact]
        public void KhoA3_MoiMatBangMotTo_ChiTietThangNhieuTo()
        {
            var (bo, _, _, _) = Tao("mau2_thep_2nhip_2x30x120.json", "A3");
            Assert.All(bo.To, t => { Assert.Equal(420, t.Giay.RongGiay); Assert.Equal(297, t.Giay.CaoGiay); });
            // Mặt bằng, mặt đứng, mặt cắt gọn một tờ (bảng xếp dưới hình, cạnh khung tên), không tách phần.
            Assert.DoesNotContain(bo.To, t => t.Ten.Contains("(PHẦN "));
            var thang = bo.To.Where(t => t.MaHinh.Contains("CT-THANG-T1")).ToList();
            Assert.True(thang.Count > 1);
            Assert.All(thang, t => Assert.Contains("(TỜ ", t.Ten));
            var so = bo.ToDanhSo.Select(t => t.So).ToList();
            Assert.Equal(Enumerable.Range(1, so.Count), so);
        }

        [Fact]
        public void ChiaDoan_PhuDuBeRong_UuTienDuongTruc()
        {
            var truc = Enumerable.Range(0, 21).Select(i => i * 6000.0).ToList();
            var d = XepHoSo.ChiaDoan(120000, 70000, truc);
            Assert.Equal(2, d.Count);
            Assert.Equal(0, d[0].A);
            Assert.Equal(120000, d[^1].B);
            for (int i = 0; i + 1 < d.Count; i++) Assert.Equal(d[i].B, d[i + 1].A);
            Assert.All(d, x => Assert.True(x.B - x.A <= 70000 + 1e-6));
            Assert.Contains(d[0].B, truc);
            Assert.Single(XepHoSo.ChiaDoan(50000, 70000, truc));
        }

        [Fact]
        public void XuatPdfVaDxf_DungSoTrangVaKhoGiay()
        {
            var (bo, _, c, _) = Tao("mau1_thep_1nhip_24x72.json");
            var thuMuc = Path.Combine(Path.GetTempPath(), "nhaxuong_hoso_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(thuMuc);
            try
            {
                var pdf = Path.Combine(thuMuc, "kt.pdf");
                new BoGhiPdf().Ghi(bo, c, pdf, "Thử");
                using (var doc = PdfSharp.Pdf.IO.PdfReader.Open(pdf, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import))
                {
                    Assert.Equal(bo.To.Count, doc.PageCount);
                    foreach (PdfSharp.Pdf.PdfPage p in doc.Pages)
                    {
                        Assert.Equal(841 / 25.4 * 72, p.Width.Point, 0);
                        Assert.Equal(594 / 25.4 * 72, p.Height.Point, 0);
                    }
                }

                var tep = new BoGhiHoSoDxf().Ghi(bo, c, Path.Combine(thuMuc, "dxf"), false, "kt");
                Assert.Equal(bo.To.Count, tep.Count);
                for (int i = 0; i < tep.Count; i++)
                {
                    var t = bo.To[i];
                    var d = netDxf.DxfDocument.Load(tep[i]);
                    var lay = d.Layouts.Single(l => l.Name != netDxf.Objects.Layout.ModelSpaceName);
                    Assert.Equal(t.KyHieu == "" ? "BIA" : t.KyHieu, lay.Name);
                    Assert.Equal(t.Giay.RongGiay, lay.MaxLimit.X, 3);
                    d.Entities.ActiveLayout = lay.Name;
                    var vp = d.Entities.Viewports.Count(v => v.Layer.Name == BoGhiHoSoDxf.LopKhungNhin);
                    Assert.Equal(t.KhungNhin.Count, vp);
                }

                var gop = Path.Combine(thuMuc, "gop.dxf");
                new BoGhiHoSoDxf().Ghi(bo, c, gop, true);
                Assert.Equal(bo.To.Count, netDxf.DxfDocument.Load(gop).Layouts.Count - 1);
            }
            finally { Directory.Delete(thuMuc, true); }
        }

        /// <summary>Nét đứt của lưới trục mang tỷ lệ của từng hình: đứt đúng số mm trên giấy ở cả tab Model lẫn viewport, viewport không nhân thêm (PSLTSCALE = 0).</summary>
        [Fact]
        public void LuoiTruc_NetDut_TheoTyLeCuaHinh()
        {
            var (bo, _, c, _) = Tao("mau1_thep_1nhip_24x72.json");
            var tep = Path.Combine(Path.GetTempPath(), "nx_net_" + System.Guid.NewGuid().ToString("N") + ".dxf");
            try
            {
                new BoGhiHoSoDxf().Ghi(bo, c, tep, true);
                var nd = File.ReadAllText(tep);
                Assert.Matches(@"\$PSLTSCALE\r?\n\s*70\r?\n\s*0\r?\n", nd);
                int soLayout = System.Text.RegularExpressions.Regex.Matches(nd, @"AcDbLayout\r?\n\s*1\r?\n[^\n]*\n\s*70\r?\n\s*0\r?\n\s*71").Count;
                Assert.Equal(bo.To.Count + 1, soLayout);

                var d = netDxf.DxfDocument.Load(tep);
                Assert.Equal(1, d.DrawingVariables.LtScale);
                var truc = d.Entities.Lines.Where(l => l.Layer.Linetype.Name == "NX_TRUC").ToList();
                Assert.NotEmpty(truc);
                var tyLe = bo.To.SelectMany(t => t.KhungNhin).Select(k => (double)k.Nguon.TyLe).ToHashSet();
                Assert.All(truc, l => Assert.Contains(l.LinetypeScale, tyLe));
                Assert.All(d.Layouts.Where(l => l.Name != netDxf.Objects.Layout.ModelSpaceName),
                    l => Assert.All(l.AssociatedBlock.Entities, e => Assert.Equal(1, e.LinetypeScale)));
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Mặc định PDF có màu và layout dùng bảng nét in màu; bật đen trắng thì PDF không còn màu nào và layout dùng monochrome.ctb.</summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void XuatPdf_MauTheoLayer_HoacDenTrang(bool denTrang)
        {
            var (bo, _, c, _) = Tao("mau1_thep_1nhip_24x72.json");
            var goc = Path.Combine(Path.GetTempPath(), "nx_mau_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                new BoGhiPdf { InDenTrang = denTrang }.Ghi(bo, c, goc + ".pdf");
                var mau = new HashSet<(double, double, double)>();
                using (var doc = PdfSharp.Pdf.IO.PdfReader.Open(goc + ".pdf", PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import))
                    foreach (PdfSharp.Pdf.PdfPage p in doc.Pages)
                    {
                        var nd = System.Text.Encoding.ASCII.GetString(PdfSharp.Pdf.Content.ContentReader.ReadContent(p).ToContent());
                        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(nd, @"([\d.]+) ([\d.]+) ([\d.]+) (?:rg|RG)\b"))
                            mau.Add((So(m.Groups[1].Value), So(m.Groups[2].Value), So(m.Groups[3].Value)));
                    }
                Assert.NotEmpty(mau);
                int coMau = mau.Count(m => m.Item1 != m.Item2 || m.Item2 != m.Item3);
                if (denTrang) Assert.Equal(0, coMau); else Assert.True(coMau >= 5, $"PDF chỉ có {coMau} màu");

                new BoGhiHoSoDxf { InDenTrang = denTrang }.Ghi(bo, c, goc + ".dxf", true);
                Assert.All(netDxf.DxfDocument.Load(goc + ".dxf").Layouts.Where(l => l.Name != netDxf.Objects.Layout.ModelSpaceName),
                    l => Assert.Equal(denTrang ? "monochrome.ctb" : "NX-MAU.ctb", l.PlotSettings.CurrentStyleSheet));
            }
            finally { File.Delete(goc + ".pdf"); File.Delete(goc + ".dxf"); }

            static double So(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        }

        [Fact]
        public void MauNenTrang_MoiMauLayerDeuDocDuoc_BangNetInDungKhuon()
        {
            // Xám của hatch, nét mảnh được nhạt hơn; mọi màu khác phải rõ trên giấy trắng.
            foreach (var l in ChuanBanVe.MacDinh().Layer)
            {
                var (r, g, b) = MauNenTrang.Lay(l.Mau);
                Assert.True(MauNenTrang.TuongPhan(r, g, b) >= (r == g && g == b ? 2.5 : 3.9), $"{l.Ten} màu {l.Mau} mờ trên nền trắng");
            }
            Assert.Equal(((byte)0, (byte)0, (byte)0), MauNenTrang.Lay(7));

            var tep = BangNetIn.TaoTepMau();
            Assert.StartsWith("PIAFILEVERSION_2.0,CTBVER1,compress\r\npmzlibcodec", System.Text.Encoding.ASCII.GetString(tep, 0, 48));
            Assert.Equal(tep.Length - 60, System.BitConverter.ToInt32(tep, 56));
            using var z = new System.IO.Compression.ZLibStream(new MemoryStream(tep, 60, tep.Length - 60), System.IO.Compression.CompressionMode.Decompress);
            using var ra = new MemoryStream();
            z.CopyTo(ra);
            Assert.Equal(ra.Length, System.BitConverter.ToInt32(tep, 52));
            Assert.Equal(255, System.Text.RegularExpressions.Regex.Matches(System.Text.Encoding.ASCII.GetString(ra.ToArray()), "mode_color=").Count);
        }

        [Fact]
        public void TyLeIn_KhoangCachTrucTrenGiayDungTyLe()
        {
            // Khung nhìn MB định vị: hai đầu trục 1 và 2 (bước 6000) trên giấy cách đúng 6000 / tỷ lệ.
            var (bo, _, _, _) = Tao("mau1_thep_1nhip_24x72.json");
            var t = bo.ToDanhSo.First(x => x.MaHinh.Contains("MB-DINH-VI"));
            var kn = t.KhungNhin.Single();
            var dau = kn.Nguon.ThucThe.OfType<Chu>().Where(x => x.VaiTro == VaiTroChu.DauTruc).ToList();
            var a = dau.Where(x => x.NoiDung == "1").OrderBy(x => x.ViTri.Y).First();
            var b = dau.Where(x => x.NoiDung == "2").OrderBy(x => x.ViTri.Y).First();
            double giay = System.Math.Abs(kn.LenGiay(b.ViTri).X - kn.LenGiay(a.ViTri).X);
            Assert.Equal(6000.0 / kn.TyLe, giay, 3);
        }
    }
}
