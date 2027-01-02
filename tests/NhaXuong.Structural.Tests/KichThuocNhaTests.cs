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

        /// <summary>Cột biên I950, tờ chi tiết liên kết kín ô: chi tiết đỉnh cột có ba chuỗi kích thước bên trái, đều nằm trong khung tờ.</summary>
        [Fact]
        public void KhungHaiTang_Cot950_ChiTietDinhCotKhongTranKhung()
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, Buoc = 6000, SoTangXuong = 2, ChieuCaoTangXuong = 5000, SucNangCauTruc = 5, CaoDoDinhCot = 14000 }).CongTrinh;
            ct.KetCau = JsonTuyChon.Doc<KetCauKhaiBao>(@"{ ""cotBien"": { ""h"": 950, ""b"": 500, ""tw"": 20, ""tf"": 40 } }");
            var ray = ct.CauTruc[0]; (ray.TimRayDenTruc, ray.NhipCauTruc, ray.CaoDoDinhRay) = (1250, 21060, 11800); // ray dời vào vì cột to
            BoHoSoSach(Dung(ct), true);
        }

        /// <summary>Hai cầu trục đặt lệch cao độ ở cột giữa, hai nút khung cách nhau 100 mm: mã thanh, số nút, độ lệch vai trên sơ đồ tính không đè nhau.</summary>
        [Theory]
        [InlineData(3, 10)]
        [InlineData(4, 5)]
        [InlineData(4, 10)]
        [InlineData(4, 20)]
        public void HaiNhip48m_NhieuTang_CoCauTruc_SoDoTinhKhongDeChu(int soTang, double tai) =>
            BoHoSoSach(Dung(DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000, 24000 }, ChieuDai = 60000, Buoc = 6000, SoTangXuong = soTang, SucNangCauTruc = tai }).CongTrinh), true);

        /// <summary>Văn phòng xây cao trong đầu nhà: chỉ đoạn tường đó bớt xà gồ, phần tường thấp còn lại vẫn có xà gồ từ trên đỉnh tường xây; không hàng nào cao hơn đỉnh cột.</summary>
        [Theory]
        [InlineData(24000, 48000, 7000, 3)]  // văn phòng cao hơn đỉnh cột
        [InlineData(24000, 60000, 9000, 2)]
        public void VanPhongXayCao_XaGoTuongTheoTungDoan(double rong, double dai, double cao, int tangVp)
        {
            var m = Dung(Nha(rong, dai, cao, tangVp: tangVp));
            var doc = m.KetCau.XaGoTuongDs.Where(x => x.DocNha && x.Mat == "A").ToList();
            Assert.All(doc, x => Assert.True(x.Z + m.KetCau.XaGoTuong.H <= cao + 1, $"xà gồ ở {x.Z} cao hơn đỉnh cột {cao}"));
            var tuong = m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == "A").ToList();
            Assert.Contains(tuong, w => w.CaoXay > 5000);
            foreach (var w in tuong)
            {
                double giua = (w.Dau.X + w.Cuoi.X) / 2;
                var hang = doc.Where(x => x.S0 <= giua && x.S1 >= giua).Select(x => x.Z).OrderBy(z => z).ToList();
                Assert.All(hang, z => Assert.True(z >= w.CaoXay));
                if (w.CaoXay > cao) { Assert.Empty(hang); continue; }
                Assert.InRange(hang[0] - w.CaoXay, 0, 300);
                for (int i = 1; i < hang.Count; i++) Assert.InRange(hang[i] - hang[i - 1], 1, m.QuyTacKetCau.XaGo.KhoangCachTuong + 1);
            }
            BoHoSoSach(m, true);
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
