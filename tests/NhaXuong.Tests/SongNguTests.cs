using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.SongNgu;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Song ngữ: chữ Việt giữ nguyên ở trên, bản dịch ở layer riêng, không đè chữ, số và mã hiệu không đổi.</summary>
    public class SongNguTests
    {
        private static Core.MoHinh.CongTrinh Mau(string ma) => DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ma + ".json")).CongTrinh!;

        private static string[] DongTuDien()
        {
            using var s = typeof(TuDienDich).Assembly.GetManifestResourceStream(typeof(TuDienDich).Assembly.GetManifestResourceNames().Single(n => n.EndsWith(TuDienDich.TenTep, StringComparison.Ordinal)))!;
            using var r = new StreamReader(s);
            return r.ReadToEnd().Split('\n').Select(d => d.TrimEnd('\r')).Where(d => d != "" && !d.StartsWith("//", StringComparison.Ordinal)).ToArray();
        }

        [Fact]
        public void TuDien_DuBaThuTieng_GiuDuSoHieu()
        {
            var ds = DongTuDien();
            Assert.True(ds.Length > 2000);
            foreach (var d in ds)
            {
                var cot = d.Split('\t');
                Assert.True(cot.Length == 4 && cot.All(c => c.Trim() != ""), "Thiếu cột: " + d);
                int n = cot[0].Count(c => c == '#');
                foreach (var dich in cot.Skip(1))
                {
                    var so = Regex.Matches(dich, @"#(\d)?");
                    if (so.Any(m => m.Groups[1].Success)) Assert.True(Enumerable.Range(1, n).All(i => dich.Contains("#" + i)), "Mất số: " + d);
                    else Assert.True(so.Count == n, "Lệch số lượng #: " + d);
                }
                foreach (var dich in cot.Skip(1)) Assert.False(Regex.IsMatch(dich, "[ăằắẳẵặâầấẩẫậđêềếểễệơờớởỡợưừứửữự]"), "Còn chữ Việt: " + d);
            }
        }

        [Fact]
        public void Dich_GiuSoVaMaHieu()
        {
            var t = TuDienDich.MacDinh;
            foreach (var n in NgonNgu.TatCa)
            {
                var d = t.Dich("Bu lông neo M24", n);
                Assert.NotNull(d);
                Assert.Contains("M24", d);
                Assert.Null(t.Dich("I500x250x8x12", n));
                Assert.Null(t.Dich("+8.500", n));
                Assert.Null(t.Dich("TT.LAT.BAC", n));
            }
            Assert.Null(t.Dich("Bu lông neo M24", NgonNguDich.Khong));
        }

        [Theory]
        [InlineData(NgonNguDich.Trung, "DICH-TRUNG", @"[\u4E00-\u9FFF]")]
        [InlineData(NgonNguDich.Anh, "DICH-ANH", "[A-Za-z]")]
        [InlineData(NgonNguDich.Han, "DICH-HAN", @"[\uAC00-\uD7A3]")]
        public void BanVe_LayerRieng_KhongDeChu(NgonNguDich n, string lop, string mau)
        {
            var viet = LapBoBanVe.Lap(Mau("mau3_btct_18x54_van_phong"), new TuyChonVe { Ngay = "01/01/2027" });
            var kq = LapBoBanVe.Lap(Mau("mau3_btct_18x54_van_phong"), new TuyChonVe { Ngay = "01/01/2027", SongNgu = n });
            Assert.True(kq.ThanhCong);
            Assert.Equal(NgonNguDich.Khong, NgonNgu.DangDung); // xuất xong trả lại
            foreach (var (bo, goc) in kq.Bo.Zip(viet.Bo, (a, b) => (a, b)))
            {
                Assert.True(bo.LoiTuKiemTra.Count <= goc.LoiTuKiemTra.Count, string.Join("\n", bo.LoiTuKiemTra));
                Chu[] Cac(BoBanVeDaLap b) => b.Bo.To.SelectMany(t => t.KhungNhin.Select(k => k.Nguon).Append(t.Giay)).Distinct().SelectMany(t => t.ThucThe.OfType<Chu>()).ToArray();
                var chu = Cac(bo);
                var dich = chu.Where(c => c.LaDich).ToArray();
                Assert.True(dich.Length > 300);
                Assert.All(dich, c => Assert.Equal(lop, c.Lop));
                Assert.DoesNotContain(chu, c => !c.LaDich && ChuDich.LaLopDich(c.Lop));
                Assert.True(dich.Count(c => Regex.IsMatch(c.NoiDung, mau)) > 0.8 * dich.Length);
                Assert.DoesNotContain(Cac(goc), c => c.LaDich);
                Assert.Contains(chu, c => !c.LaDich && c.NoiDung.StartsWith("MẶT BẰNG", StringComparison.Ordinal));
                Assert.Contains(kq.Chuan.Layer, l => l.Ten == lop);
            }
            Assert.DoesNotContain(viet.Chuan.Layer, l => ChuDich.LaLopDich(l.Ten));
        }

        [Fact]
        public void Dxf_CoLayerVaKieuChuCuaThuTiengDaChon()
        {
            var tm = Path.Combine(Path.GetTempPath(), "nx_sn_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tm);
            try
            {
                var kq = LapBoBanVe.Lap(Mau("mau3_btct_18x54_van_phong"), new TuyChonVe { Ngay = "01/01/2027", SongNgu = NgonNguDich.Trung });
                var tep = Path.Combine(tm, "a.dxf");
                new BoGhiHoSoDxf().Ghi(kq.Bo[0].Bo, kq.Chuan, tep, true);
                var doc = netDxf.DxfDocument.Load(tep);
                Assert.Contains(doc.Layers, l => l.Name == "DICH-TRUNG");
                Assert.DoesNotContain(doc.Layers, l => l.Name is "DICH-ANH" or "DICH-HAN");
                var kieu = doc.TextStyles.Single(s => s.Name == "NX_DICH_TRUNG");
                Assert.Equal("Microsoft YaHei", kieu.FontFamilyName);
            }
            finally { Directory.Delete(tm, true); }
        }

        [Theory]
        [InlineData(NgonNguDich.Trung, "施工方案说明书")]
        [InlineData(NgonNguDich.Han, "시공")]
        public void BienPhapThiCong_CoCaHaiThuTieng(NgonNguDich n, string co)
        {
            var tm = Path.Combine(Path.GetTempPath(), "nx_sn_" + Guid.NewGuid().ToString("N"));
            try
            {
                var tc = new TuyChonThuyetMinh { Ngay = "26/12/2026", KhoiCong = new DateTime(2027, 3, 1), SongNgu = n };
                tc.Phan.Add(PhanThuyetMinh.ThiCong);
                var kq = XuatThuyetMinh.Xuat(Mau("mau3_btct_18x54_van_phong"), Path.Combine(tm, "a"), tc);
                Assert.DoesNotContain(kq.CanhBao, c => c.StartsWith("Song ngữ", StringComparison.Ordinal));
                Assert.All(kq.Tep, t => Assert.True(new FileInfo(t).Length > 10_000));
                using var z = ZipFile.OpenRead(kq.Tep.First(t => t.EndsWith(".docx", StringComparison.Ordinal)));
                using var r = new StreamReader(z.GetEntry("word/document.xml")!.Open());
                var chu = Regex.Replace(r.ReadToEnd(), "<[^>]+>", " ");
                Assert.Contains("THUYẾT MINH BIỆN PHÁP THI CÔNG", chu);
                Assert.Contains(co, chu);
                Assert.DoesNotContain("。。", chu);
            }
            finally { if (Directory.Exists(tm)) Directory.Delete(tm, true); }
        }
    }
}
