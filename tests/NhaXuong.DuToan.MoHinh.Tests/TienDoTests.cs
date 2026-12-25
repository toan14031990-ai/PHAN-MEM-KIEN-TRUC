using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.MoHinh.TienDo;
using Xunit;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    public class TienDoTests
    {
        private static readonly DateTime KhoiCong = new(2027, 3, 1);
        private static readonly XNamespace P = "http://schemas.microsoft.com/project";

        private static KetQuaTienDo Lap(string ten, DateTime? kc = null, CauHinhTienDo? ch = null) =>
            XuatTienDo.Lap(DuToanKienTrucTests.Dung(ten), new TuyChonXuatTienDo { KhoiCong = kc ?? KhoiCong, CauHinh = ch });

        public static TheoryData<string> MauThuVien()
        {
            var d = new TheoryData<string>();
            foreach (var m in ThuVienMau.MacDinh().Mau) d.Add(m.Ma);
            return d;
        }

        /// <summary>Mọi mẫu của thư viện: không dòng dự toán nào rơi ra ngoài trình tự, tổng công giữ nguyên, mọi ràng buộc trước sau được giữ.</summary>
        [Theory]
        [MemberData(nameof(MauThuVien))]
        public void MoiMau_DuKhoiLuong_DungRangBuoc(string ma)
        {
            var ts = ThuVienMau.MacDinh().Tim(ma)!.ThongSo;
            var dung = DungMoHinh.Dung(DungTuThongSo.Dung(ts).CongTrinh);
            Assert.True(dung.ThanhCong, string.Join("\n", dung.ThongBao));
            var kq = XuatTienDo.Lap(dung.MoHinh!, new TuyChonXuatTienDo { KhoiCong = KhoiCong });
            KiemTra(kq);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        [InlineData("mau4_thep_3tang_70x180")]
        [InlineData("mau5_btct_2tang_78x33")]
        [InlineData("xuong_55x98_van_phong_ngoai")]
        public void TepMau_DuKhoiLuong_DungRangBuoc(string ten) => KiemTra(Lap(ten));

        private static void KiemTra(KetQuaTienDo kq)
        {
            Assert.DoesNotContain(kq.CongViec, v => v.Ma == "KHAC");
            foreach (var g in kq.KhoiLuong.GroupBy(k => k.Dong))
                Assert.True(Math.Abs(g.Key.KhoiLuong.KhoiLuong - g.Sum(k => k.KhoiLuong)) < 0.01, g.Key.KhoiLuong.MoTa);
            foreach (var v in kq.CongViec)
            {
                Assert.True(v.DuTru >= 0, v.Ten);
                foreach (var l in v.LienKet)
                    Assert.True(l.Kieu switch
                    {
                        KieuNoi.KetThucBatDau => v.BatDau > l.Truoc.KetThuc + l.TreTinh,
                        KieuNoi.BatDauBatDau => v.BatDau >= l.Truoc.BatDau + l.TreTinh,
                        _ => v.KetThuc >= l.Truoc.KetThuc + l.TreTinh,
                    }, $"{v.Ten} sau {l.Truoc.Ten}");
                Assert.True(kq.Lich.LamViec(v.NgayBatDau) && kq.Lich.LamViec(v.NgayKetThuc), v.Ten);
            }
            Assert.Equal("BANGIAO", kq.CongViec.OrderBy(v => v.KetThuc).Last().Ma);
            Assert.True(kq.CongViec.Last().Gang);
        }

        [Fact]
        public void NhaBaTang_KhungTruocSan_MaiTruocNen()
        {
            var kq = Lap("mau4_thep_3tang_70x180");
            CongViecTienDo V(string ma, int? tang = null) => kq.CongViec.Single(v => v.Ma == ma && v.Tang == tang);
            Assert.True(V("LD_COT").BatDau < V("LD_DAM", 2).BatDau);
            Assert.True(V("LD_DAM", 2).BatDau < V("LD_DAM", 3).BatDau);
            Assert.True(V("SAN", 2).BatDau > V("LD_DAM", 2).BatDau);
            Assert.True(V("LD_KEO").BatDau < V("SAN", 3).KetThuc); // khung thép không chờ sàn
            Assert.True(V("NEN_BT").BatDau > V("MAI").KetThuc);
            Assert.True(V("GIAO_THAO").BatDau > V("VACH").KetThuc);
        }

        /// <summary>Khung bê tông nhiều tầng: từng tầng cốt thép cột → đổ cột → ván khuôn → cốt thép → đổ bê tông dầm sàn → tháo ván khuôn, hết tầng dưới mới lên tầng trên.</summary>
        [Fact]
        public void KhungBeTongNhieuTang_TungTang_ThaoVanKhuonSauBaoDuong()
        {
            var kq = Lap("mau5_btct_2tang_78x33");
            CongViecTienDo V(string ma, int? tang = null) => kq.CongViec.Single(v => v.Ma == ma && v.Tang == tang);
            Assert.DoesNotContain(kq.CongViec, v => v.Ma == "DAM_BT");
            for (int t = 1; t <= 2; t++) // tầng 3 = mái
            {
                Assert.True(V("COT_CT", t).BatDau < V("COT_BT", t).BatDau);
                Assert.True(V("COT_BT", t).BatDau < V("DS_VK", t + 1).BatDau);
                Assert.True(V("DS_VK", t + 1).BatDau < V("DS_CT", t + 1).BatDau);
                Assert.True(V("DS_CT", t + 1).KetThuc < V("SAN", t + 1).BatDau);
                Assert.True(V("DS_THAO", t + 1).BatDau > V("SAN", t + 1).KetThuc + 20);
            }
            Assert.True(V("COT_CT", 2).BatDau > V("SAN", 2).KetThuc);
            Assert.True(V("DS_THAO", 2).BatDau > V("SAN", 3).KetThuc); // sàn kề dưới còn cây chống khi đổ tầng trên
            Assert.True(V("XAY", 1).BatDau > V("DS_THAO", 2).KetThuc);
            Assert.True(V("LD_XG").BatDau > V("SAN", 3).KetThuc);
            Assert.EndsWith("dầm sàn mái", V("DS_CT", 3).Ten);
        }

        [Fact]
        public void NghiTet_KhongLamViec()
        {
            var kq = Lap("mau1_thep_1nhip_24x72", new DateTime(2027, 1, 18));
            Assert.False(kq.Lich.LamViec(new DateTime(2027, 2, 6)));   // mùng 1 Tết Đinh Mùi
            Assert.False(kq.Lich.LamViec(new DateTime(2027, 4, 16)));  // Giỗ Tổ
            Assert.False(kq.Lich.LamViec(new DateTime(2027, 11, 24))); // Ngày Văn hóa Việt Nam
            Assert.False(kq.Lich.LamViec(new DateTime(2027, 1, 24)));  // chủ nhật
            Assert.Equal(0, kq.NhanLucNgay(new DateTime(2027, 2, 6)));
        }

        [Fact]
        public void KhoiCongTrungNgayNghi_LayNgayLamViecKe()
        {
            var kq = Lap("mau1_thep_1nhip_24x72", new DateTime(2027, 5, 1));
            Assert.Equal(new DateTime(2027, 5, 3), kq.KhoiCong);
            Assert.Contains(kq.CanhBao, c => c.Contains("03/05/2027"));
        }

        [Theory]
        [InlineData(100, 10, 0, 0, 1, 10)]
        [InlineData(101, 10, 0, 0, 1, 11)]
        [InlineData(100, 10, 30, 2, 1, 15)] // máy quyết định
        [InlineData(100, 10, 0, 0, 2, 5)]
        [InlineData(0, 10, 0, 0, 1, 1)]
        public void SoNgay(double cong, int nguoi, double ca, int may, double hs, int ngay) => Assert.Equal(ngay, LapTienDo.TinhSoNgay(cong, nguoi, ca, may, hs));

        [Fact]
        public void CauHinhVongTron_BaoLoiRo()
        {
            var ch = CauHinhTienDo.MacDinh();
            ch.CongViec.Single(c => c.Ma == "LOT").Truoc.Add(new CauHinhTienDo.TruocCh { Ma = "MONG" });
            var ex = Assert.Throws<FormatException>(() => Lap("mau1_thep_1nhip_24x72", null, ch));
            Assert.Contains("vòng tròn", ex.Message);
        }

        [Fact]
        public void CauHinhSai_BaoLoiRo() =>
            Assert.Contains("ABC", Assert.Throws<FormatException>(() => CauHinhTienDo.Doc(
                "{\"giaiDoan\":[{\"ma\":\"A\",\"ten\":\"A\"}],\"congViec\":[{\"ma\":\"X\",\"giaiDoan\":\"A\",\"truoc\":[{\"ma\":\"ABC\"}]}]}", "thử")).Message);

        [Theory]
        [InlineData(4)]
        [InlineData(8)]
        [InlineData(12)]
        [InlineData(20)]
        public void CaLamViec_DuSoGio(int gio) => Assert.Equal(gio, XuatTienDoProject.CaLamViec(gio).Sum(c => (c.Den - c.Tu).TotalHours));

        [Theory]
        [InlineData("2026-12-25", "2026-12-28")]
        [InlineData("2026-12-28", "2027-01-04")]
        [InlineData("2026-12-27", "2026-12-28")]
        public void KhoiCongMacDinh_ThuHaiTuanSau(string nay, string thuHai) => Assert.Equal(DateTime.Parse(thuHai), XuatTienDo.KhoiCongMacDinh(DateTime.Parse(nay)));

        [Fact]
        public void HaiTep_CungNgay_ExcelCoCongThucVaGiaTri()
        {
            var thuMuc = Path.Combine(Path.GetTempPath(), "td_" + Guid.NewGuid().ToString("N"));
            try
            {
                var r = XuatTienDo.Xuat(DuToanKienTrucTests.Dung("mau2_thep_2nhip_2x30x120"), Path.Combine(thuMuc, "x.xlsx"), new TuyChonXuatTienDo { KhoiCong = KhoiCong });
                var kq = r.TienDo;

                var viec = XDocument.Load(r.TepProject).Descendants(P + "Task").Where(t => (string)t.Element(P + "Summary")! == "0").ToList();
                Assert.Equal(kq.CongViec.Count, viec.Count);
                Assert.All(kq.CongViec.Zip(viec), x =>
                {
                    Assert.Equal(x.First.Ten, (string)x.Second.Element(P + "Name")!);
                    Assert.Equal(x.First.NgayBatDau, ((DateTime)x.Second.Element(P + "Start")!).Date);
                    Assert.Equal(x.First.NgayKetThuc, ((DateTime)x.Second.Element(P + "Finish")!).Date);
                    Assert.Equal(x.First.LienKet.Count, x.Second.Elements(P + "PredecessorLink").Count());
                });

                using var wb = new XLWorkbook(r.TepExcel);
                var ws = wb.Worksheet(XuatTienDoExcel.SheetTienDo);
                var dong = ws.RowsUsed().Where(d => d.RowNumber() > 8 && d.Cell(1).DataType == XLDataType.Number).ToList();
                Assert.Equal(kq.CongViec.Count, dong.Count);
                Assert.All(kq.CongViec.Zip(dong), x =>
                {
                    Assert.True(x.Second.Cell(6).HasFormula);
                    Assert.Equal(x.First.NgayBatDau, x.Second.Cell(6).CachedValue.GetDateTime());
                    Assert.Equal(x.First.NgayKetThuc, x.Second.Cell(7).CachedValue.GetDateTime());
                });
                // Ô công thức nào cũng có giá trị ghi sẵn.
                Assert.All(wb.Worksheets.SelectMany(s => s.CellsUsed(c => c.HasFormula)), c => Assert.False(c.CachedValue.IsBlank, c.Address.ToString(XLReferenceStyle.A1, true)));
            }
            finally { if (Directory.Exists(thuMuc)) Directory.Delete(thuMuc, true); }
        }
    }
}
