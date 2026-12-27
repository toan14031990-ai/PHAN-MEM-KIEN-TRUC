using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    public class BoTriCotTests
    {
        private readonly QuyTacThietKe _qt = QuyTacThietKe.MacDinh();

        private MoHinhDaDung DungMau(string ten)
        {
            var doc = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, ten));
            Assert.False(doc.ThongBao.CoLoi, string.Join("\n", doc.ThongBao));
            var kq = DungMoHinh.Dung(doc.CongTrinh!, _qt);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        [Fact]
        public void Mau1_Thep1Nhip()
        {
            var m = DungMau("mau1_thep_1nhip_24x72.json");
            Assert.Equal(13, m.LuoiTruc.TrucNgang.Count);
            Assert.Equal(new[] { "A", "B" }, m.LuoiTruc.TrucDoc.Select(t => t.Ten));
            Assert.Equal(26, m.Cot.Count(c => c.Loai == LoaiCot.Bien));
            Assert.Equal(0, m.Cot.Count(c => c.Loai == LoaiCot.Giua));
            // Nhịp 24 m, bước cột hồi tối đa 7,5 m → 4 khoảng 6 m → 3 cột hồi mỗi đầu.
            Assert.Equal(6, m.Cot.Count(c => c.Loai == LoaiCot.Hoi));
            Assert.Empty(m.KheNhiet);
            // Mép ngoài cột biên trùng trục A: tâm cột lệch vào trong nửa chiều cao tiết diện.
            var c1A = m.Cot.First(c => c.TrucNgang == "2" && c.TrucDoc == "A");
            Assert.Equal(300, c1A.Y);
        }

        [Fact]
        public void Mau2_Thep2Nhip_KheNhietTheoKhaiBao()
        {
            var m = DungMau("mau2_thep_2nhip_2x30x120.json");
            Assert.Equal(21, m.LuoiTruc.TrucNgang.Count);
            Assert.Equal(new[] { "A", "B", "C" }, m.LuoiTruc.TrucDoc.Select(t => t.Ten));
            Assert.Single(m.KheNhiet);
            Assert.Equal("11", m.KheNhiet[0].TenTruc);
            var cotKhe = m.Cot.Where(c => c.TaiKheNhiet).ToList();
            Assert.Equal(6, cotKhe.Count); // 3 trục dọc × cột đôi
            Assert.All(cotKhe, c => Assert.Equal(500, System.Math.Abs(c.X - 60000), 6));
            Assert.Equal(22, m.Cot.Count(c => c.Loai == LoaiCot.Giua)); // trục B: 21 trục + 1 cột đôi
            Assert.Equal(12, m.Cot.Count(c => c.Loai == LoaiCot.Hoi));
        }

        [Fact]
        public void Mau3_Btct_VanPhong_KheNhietTuDong()
        {
            var m = DungMau("mau3_btct_18x54_van_phong.json");
            Assert.Equal(new[] { "A", "A'", "A''", "B" }, m.LuoiTruc.TrucDoc.Select(t => t.Ten));
            // BTCT lắp ghép, nhà không sưởi: giới hạn 48 m < 54 m → tự đặt 1 khe ở trục gần giữa nhà.
            Assert.Single(m.KheNhiet);
            Assert.Equal("5", m.KheNhiet[0].TenTruc);
            // Cột văn phòng: trục 2, 3 × A', A'' (trục 1 đã có cột hồi).
            var vp = m.Cot.Where(c => c.Loai == LoaiCot.VanPhong).Select(c => c.ViTri).OrderBy(x => x).ToList();
            Assert.Equal(new[] { "2-A'", "2-A''", "3-A'", "3-A''" }, vp);
            // Cột khung đầu hồi: mép ngoài trùng trục hồi, sát tường.
            Assert.Equal(200, m.Cot.First(c => c.TrucNgang == "1" && c.TrucDoc == "A").X);
            Assert.Equal(54000 - 200, m.Cot.First(c => c.TrucNgang == "10" && c.TrucDoc == "A").X);
        }

        /// <summary>Tường xây ngoài: mọi cột góc, cột biên, cột khung đầu hồi và cột hồi có mép ngoài sát mặt trong tường.</summary>
        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        [InlineData("mau4_thep_3tang_70x180.json")]
        [InlineData("mau5_btct_2tang_78x33.json")]
        [InlineData("mau5_btct_2tang_78x33.json", 800.0)]
        public void CotBien_MepNgoaiSatTuong(string tep, double? rongCotGiua = null)
        {
            var ct = NhaXuong.Core.LuuTru.DocGhiMoHinh.DocTep(System.IO.Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            if (rongCotGiua is double bg) (ct.KetCau ??= new KetCauKhaiBao()).CotGiua = new TietDienIKhaiBao { B = bg, H = 800 };
            var m = DungMoHinh.Dung(ct).MoHinh!;
            double L = m.LuoiTruc.ChieuDai, B = m.LuoiTruc.ChieuRong;
            var ngang = m.LuoiTruc.TrucNgangChinh.ToList(); var doc = m.LuoiTruc.TrucDocChinh.ToList();
            foreach (var c in m.Cot.Where(c => c.Loai != LoaiCot.VanPhong))
            {
                if (c.TrucNgang == ngang.First().Ten) Assert.Equal(0, c.X - c.KichThuocX / 2, 3);
                if (c.TrucNgang == ngang.Last().Ten) Assert.Equal(L, c.X + c.KichThuocX / 2, 3);
                if (c.TrucDoc == doc.First().Ten) Assert.Equal(0, c.Y - c.KichThuocY / 2, 3);
                if (c.TrucDoc == doc.Last().Ten) Assert.Equal(B, c.Y + c.KichThuocY / 2, 3);
            }
            Assert.Equal(ngang.Count + m.KheNhiet.Count, m.KetCau.KhungNgang.Count); // cột rộng khác nhau vẫn cùng một khung
        }

        [Fact]
        public void KheNhietTuDong_ThepDai250m()
        {
            var ct = TroGiup.XuongThep(soBuoc: 42); // 252 m > 200 m
            var kq = DungMoHinh.Dung(ct, _qt);
            Assert.True(kq.ThanhCong);
            var khe = kq.MoHinh!.KheNhiet;
            Assert.Single(khe);
            Assert.Equal(126000, khe[0].X);
            Assert.Contains(kq.ThongBao, t => t.NoiDung.Contains("TCVN 5575"));
        }

        [Fact]
        public void KheNhietTuDong_NhieuKhe()
        {
            var ct = TroGiup.XuongThep(soBuoc: 25);
            ct.KhoiNha.LoaiKhung = LoaiKhung.Btct;
            ct.KhoiNha.PhuongPhapThiCong = PhuongPhapThiCong.ToanKhoi; // giới hạn 30 m
            var kq = DungMoHinh.Dung(ct, _qt);
            var khe = kq.MoHinh!.KheNhiet.Select(k => k.X).ToList();
            Assert.Equal(4, khe.Count); // 150 m / 30 m → 5 khối
            var moc = new[] { 0.0 }.Concat(khe).Concat(new[] { 150000.0 }).ToList();
            for (int i = 1; i < moc.Count; i++) Assert.True(moc[i] - moc[i - 1] <= 30000 + 0.5);
            Assert.DoesNotContain(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "khoiNha.kheNhiet");
        }

        [Fact]
        public void KheNhietTatHan_CanhBaoKhiVuot()
        {
            var ct = TroGiup.XuongThep(soBuoc: 42);
            ct.KhoiNha.KheNhiet = new KheNhietKhaiBao { CheDo = CheDoKheNhiet.Khong };
            var kq = DungMoHinh.Dung(ct, _qt);
            Assert.Empty(kq.MoHinh!.KheNhiet);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains("vượt giới hạn"));
        }

        [Fact]
        public void CotGiuaChoNhieuNhip()
        {
            var ct = TroGiup.XuongThep(soBuoc: 2);
            ct.KhoiNha.Nhip = new() { 24000, 24000, 24000 };
            var m = DungMoHinh.Dung(ct, _qt).MoHinh!;
            Assert.Equal(6, m.Cot.Count(c => c.Loai == LoaiCot.Bien));
            Assert.Equal(6, m.Cot.Count(c => c.Loai == LoaiCot.Giua));
            Assert.All(m.Cot.Where(c => c.Loai == LoaiCot.Giua), c => Assert.Contains(c.Y, new[] { 24000.0, 48000.0 }));
        }
    }
}
