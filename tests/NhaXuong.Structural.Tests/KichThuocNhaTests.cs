using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Structural.HoSo;
using Xunit;

namespace NhaXuong.Structural.Tests
{
    /// <summary>Nhà cỡ lạ (rất ngắn, rất dài, rất rộng, mái rất dốc, nhiều tầng): bản vẽ vẫn nằm gọn trong khổ, không đè chữ.</summary>
    public class KichThuocNhaTests
    {
        private static CongTrinh Nha(double rong, double dai, double cao = 7000, double doc = 10, int tangXuong = 0, int tangVp = 0) =>
            DungTuThongSo.Dung(new ThongSoNhanh
            {
                LoaiKhung = LoaiKhung.ThepTienChe, BeRong = rong, ChieuDai = dai, Buoc = 6000, CaoDoDinhCot = cao, DoDocMai = doc,
                CuaTroi = true, TuongChanMai = true,
                SoTangXuong = tangXuong > 1 ? tangXuong : null, ChieuCaoTangXuong = tangXuong > 1 ? cao / tangXuong : null,
                SoTangVanPhong = tangVp > 0 ? tangVp : null,
            }).CongTrinh;

        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var d = DungMoHinh.Dung(ct, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
            Assert.True(d.ThanhCong, string.Join("\n", d.ThongBao));
            return d.MoHinh!;
        }

        private static void BoHoSoSach(MoHinhDaDung m, bool ketCau)
        {
            var c = ChuanBanVe.MacDinh();
            var xep = new XepHoSo(m, c, ketCau ? CauHinhHoSo.MacDinhKetCau() : CauHinhHoSo.MacDinh(), null, "26/12/2026", ketCau: ketCau);
            var loi = KiemTraHoSo.KiemTra(xep.Tao(), c, xep.VungDung, xep.OKhungTen);
            Assert.True(loi.Count == 0, string.Join("\n", loi));
        }

        [Theory]
        [InlineData(24000, 6000, 7000, 10, 0)]
        [InlineData(24000, 9000, 7000, 10, 0)]
        [InlineData(10000, 48000, 7000, 10, 0)]
        [InlineData(24000, 48000, 7000, 10, 1)]
        [InlineData(150000, 72000, 7000, 10, 0)]
        public void KienTruc_CoLa_TrinhBaySach(double rong, double dai, double cao, double doc, int tangVp) =>
            BoHoSoSach(Dung(Nha(rong, dai, cao, doc, 0, tangVp)), false);

        [Theory]
        [InlineData(24000, 300000, 7000, 10, 0)]
        [InlineData(24000, 500000, 7000, 10, 0)]
        [InlineData(150000, 72000, 7000, 10, 0)]
        [InlineData(24000, 48000, 7000, 50, 0)]
        [InlineData(36000, 60000, 25000, 10, 5)]
        public void KetCau_CoLa_TrinhBaySach(double rong, double dai, double cao, double doc, int tang) =>
            BoHoSoSach(Dung(Nha(rong, dai, cao, doc, tang)), true);

        /// <summary>Nhà anh Toản đang nhập: thép 2 tầng 18 × 48 m, đỉnh cột +14, chọn cột vát.</summary>
        [Fact]
        public void NhaHaiTang18x48_CotVat_TinhDat_HaiBoBanVeSach()
        {
            var ct = Nha(18000, 48000, 14000, 10, 2);
            ct.KhoiNha.KieuCotThep = KieuCotThep.Vat;
            string tep = Path.Combine(Path.GetTempPath(), $"n2t_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(ct));
            try
            {
                var kq = ThietKeTongHop.Chay(tep, "26/12/2026", "TM.pdf");
                Assert.True(kq.Dat);
                var m = Dung(DocGhiMoHinh.DocChuoi(kq.JsonDaThietKe).CongTrinh!);
                BoHoSoSach(m, true);
                BoHoSoSach(m, false);
            }
            finally { File.Delete(tep); }
        }

        /// <summary>
        /// Cột cao trên 12 m: thêm thanh chống dọc nhà ở giữa cột, chữ X của giằng cột có nút đúng cao độ đó. Cột 13–20 m tính đạt mà không đổi điều kiện kiểm tra.
        /// </summary>
        [Theory]
        [InlineData(13000)]
        [InlineData(15000)]
        [InlineData(20000)]
        public void NhaCao_CoThanhChongGiuaCot_TinhDat(double cao)
        {
            string tep = Path.Combine(Path.GetTempPath(), $"cao_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(Nha(24000, 48000, cao)));
            try
            {
                var kq = ThietKeTongHop.Chay(tep, "26/12/2026", "TM.pdf");
                Assert.True(kq.Dat, string.Join("; ", kq.KhongDat));
                Assert.Empty(kq.KhongDat);
                var m = Dung(DocGhiMoHinh.DocChuoi(kq.JsonDaThietKe).CongTrinh!);
                var kc = m.KetCau;
                Assert.NotEmpty(kc.ThanhChongCotDs);
                foreach (var hang in kc.ThanhChongCotDs.GroupBy(t => t.Mat))
                {
                    var moc = hang.Select(t => t.Z0).Append(kc.ZMatMong).Append(m.KienTruc.Mai.Zt(hang.First().Y0)).Distinct().OrderBy(z => z).ToList();
                    Assert.True(moc.Zip(moc.Skip(1), (a, b) => b - a).Max() <= 8100);
                    foreach (double z in hang.Select(t => t.Z0).Distinct())
                        Assert.Contains(kc.GiangCotDs, g => g.Mat == hang.Key && (Math.Abs(g.Z0 - z) < 1 || Math.Abs(g.Z1 - z) < 1));
                }
                BoHoSoSach(m, true);
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Nhà cao tới 12 m giữ nguyên hệ giằng cũ.</summary>
        [Fact]
        public void NhaCao11m_KhongThemThanhChongGiuaCot() => Assert.Empty(Dung(Nha(24000, 48000, 11000)).KetCau.ThanhChongCotDs);

        /// <summary>Không đạt thì nêu thẳng tên cấu kiện và cách xử lý.</summary>
        [Fact]
        public void MongNongNguoiDungNhap_NeuTenChanCot_VaChieuSauCan()
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            ct.KhoiNha.CaoDoDinhCot = 13000; ct.KhoiNha.CuaTroi = true;
            ct.KetCau!.DiaChat!.ChieuSauChonMong = 1500;
            string tep = Path.Combine(Path.GetTempPath(), $"mong_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(ct));
            try
            {
                var kq = ThietKeTongHop.Chay(tep, "26/12/2026", "TM.pdf");
                Assert.False(kq.Dat);
                Assert.Contains("Chân cột biên (cần đáy móng sâu ít nhất", Assert.Single(kq.KhongDat));
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Nhà mẫu để trống chiều sâu móng: nâng nhà lên cao vẫn tự hạ đáy móng cho đủ chỗ chôn bu lông neo.</summary>
        [Fact]
        public void NhaMau_DeTrongChieuSauMong_NangCaoVanDat()
        {
            var tepMau = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "mau"), "mau*.json");
            Assert.NotEmpty(tepMau);
            Assert.All(tepMau, t => Assert.Null(DocGhiMoHinh.DocTep(t).CongTrinh!.KetCau?.DiaChat?.ChieuSauChonMong));
            Assert.All(ThuVienMau.MacDinh().Mau, m => Assert.Null(DungTuThongSo.Dung(m.ThongSo).CongTrinh.KetCau?.DiaChat?.ChieuSauChonMong));

            var ct = DocGhiMoHinh.DocTep(Path.Combine(AppContext.BaseDirectory, "mau", "mau1_thep_1nhip_24x72.json")).CongTrinh!;
            ct.KhoiNha.CaoDoDinhCot = 13000; ct.KhoiNha.CuaTroi = true;
            string tep = Path.Combine(Path.GetTempPath(), $"mau_{Guid.NewGuid():N}.json");
            File.WriteAllText(tep, JsonTuyChon.Ghi(ct));
            try
            {
                var kq = ThietKeTongHop.Chay(tep, "26/12/2026", "TM.pdf");
                Assert.True(kq.Dat, string.Join("; ", kq.KhongDat));
            }
            finally { File.Delete(tep); }
        }

        /// <summary>Khung cao, hình triển khai dùng hết chiều cao ô: hai chuỗi kích thước trên mái (xà gồ cao 300) vẫn nằm trong khung tờ.</summary>
        [Fact]
        public void KhungBaTang_CauTruc10T_KichThuocTrenMaiKhongTranKhung()
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 60000, Buoc = 6000, SoTangXuong = 3, SucNangCauTruc = 10, CaoDoDinhCot = 18500 }).CongTrinh;
            ct.KetCau = JsonTuyChon.Doc<KetCauKhaiBao>(@"{ ""xaGoMai"": { ""loai"": ""Z"", ""h"": 300, ""b"": 80, ""c"": 22, ""t"": 2.5 },
                ""sanXuong"": { ""damChinh"": { ""h"": 1700, ""b"": 450, ""tw"": 12, ""tf"": 22 }, ""damPhu"": { ""h"": 450, ""b"": 250, ""tw"": 5, ""tf"": 10 } },
                ""chanCotThep"": [{ ""loaiCot"": ""Bien"", ""banDeB"": 650, ""banDeH"": 1550, ""banDeDay"": 45, ""soBuLong"": 8, ""duongKinh"": 36, ""chieuDaiNeo"": 1100,
                    ""buLongCachTim"": 710, ""buLongCachMep"": 65, ""suonDay"": 22, ""suonCao"": 450, ""soSuonBung"": 2 }] }");
            BoHoSoSach(Dung(ct), true);
        }

        /// <summary>Văn phòng một tầng không có tầng trên: không chừa ô thang bộ.</summary>
        [Fact]
        public void VanPhongMotTang_KhongCoOThang()
        {
            var kt = Dung(Nha(24000, 48000, tangVp: 1)).KienTruc;
            Assert.Empty(kt.OThang);
        }

        /// <summary>Nhà dài 100 m có đủ cửa: dải một ô lưới sát mép không phải là chỗ người đứng, không được báo quá đường thoát nạn.</summary>
        [Fact]
        public void NhaDai100m_KhongBaoNhamDuongThoatNan() =>
            Assert.DoesNotContain(RaSoatTieuChuan.Chay(Dung(Nha(24000, 100000))).Loi, x => x.Ma == "TN-06");
    }
}
