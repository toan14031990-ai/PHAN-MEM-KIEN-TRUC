using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung.DiaChat;

namespace NhaXuong.Tests
{
    /// <summary>Khảo sát địa chất: đọc báo cáo PDF / Word, nền đất mẫu, sức chịu tải nền, chọn móng nông hay cọc.</summary>
    public class DiaChatTests
    {
        private static KetQuaDocBaoCao Doc(string ten) => DocBaoCaoDiaChat.DocTep(Path.Combine(System.AppContext.BaseDirectory, "du_lieu_dia_chat", ten));

        /// <summary>Mỗi lớp một bảng có cột nhỏ nhất, lớn nhất, trung bình; cả bản Word và bản PDF phông .VnTime.</summary>
        [Theory]
        [InlineData("a_moi_lop_mot_bang.docx")]
        [InlineData("a_tcvn3.pdf")]
        public void MoiLopMotBang_LayCotTrungBinh_DoiDonVi(string tep)
        {
            var kq = Doc(tep);
            var l = kq.DiaChat.Lop!;
            Assert.Equal(new[] { "KQ", "1", "2", "3" }, l.Select(x => x.Ma));
            Assert.Equal(new[] { LoaiDat.DatLap, LoaiDat.BunSet, LoaiDat.SetPha, LoaiDat.CatMin }, l.Select(x => x.Loai));
            Assert.Equal(new double?[] { 1100, 4900, 26500, 35500 }, l.Select(x => x.DayLop));
            Assert.Equal(1.40 * 9.81, l[1].Gamma!.Value, 1);
            Assert.Equal(2.497, l[1].HeSoRong);
            Assert.Equal(1.19, l[1].DoSet);
            Assert.Equal(0.065 * 98.07, l[1].LucDinh!.Value, 1);
            Assert.Equal(4 + 38 / 60.0, l[1].GocMaSat!.Value, 2);
            Assert.Equal(20.6 * 0.0981, l[2].E0!.Value, 2);
            Assert.Equal(5, l[2].N);
            // Câu nói thêm ở dưới: "Lớp 3 có … R0 = 1,47 kG/cm2; … E0 = 138 kG/cm2".
            Assert.Equal(144.2, l[3].R0!.Value, 1);
            Assert.Equal(13.53, l[3].E0!.Value, 2);
            Assert.Equal(800, kq.DiaChat.MucNuocNgam);
            // Chỗ phải suy đoán được đánh dấu: N ghi khoảng, lớp cuối chưa khoan hết.
            Assert.NotNull(kq.Lop[1].So[ChiTieu.N].CanXem);
            Assert.Contains("chưa khoan hết", kq.Lop[3].So[ChiTieu.DayLop].CanXem);
        }

        [Fact]
        public void BangCotLaLop_BeDayLayTrungBinhHoKhoan_BoDungTrongKho()
        {
            var kq = Doc("b_cot_la_lop.docx");
            var l = kq.DiaChat.Lop!;
            Assert.Equal(new[] { "1", "2A", "3" }, l.Select(x => x.Ma));
            Assert.Equal(new double?[] { 1200, 9200, 20000 }, l.Select(x => x.DayLop));
            Assert.Equal(18.74, l[1].Gamma!.Value, 2); // 1,91 T/m3, không lấy dung trọng khô 1,50
            Assert.Equal(15.4, l[1].GocMaSat!.Value, 2);
            Assert.Equal(13, l[1].N);
            Assert.Null(l[0].Gamma);
        }

        [Theory]
        [InlineData("c_hang_la_lop.docx")]
        [InlineData("c_hang_la_lop.pdf")] // tên cột và tên đất xuống nhiều dòng trong ô
        public void BangHangLaLop(string tep)
        {
            var l = Doc(tep).DiaChat.Lop!;
            Assert.Equal(new double?[] { 1000, 6500, 12000, 25000 }, l.Select(x => x.DayLop));
            Assert.Equal(new[] { LoaiDat.DatLap, LoaiDat.Set, LoaiDat.CatPha, LoaiDat.CatTho }, l.Select(x => x.Loai));
            Assert.Equal("Sét dẻo cứng", l[1].MoTa);
            Assert.Equal(12.5, l[1].E0);
            Assert.Equal(28.5, l[1].LucDinh);
        }

        [Fact]
        public void PdfAnhQuet_BaoRo_KhongTuDien()
        {
            var kq = Doc("quet.pdf");
            Assert.True(kq.LaAnhQuet);
            Assert.True(kq.DiaChat.Lop is null or { Count: 0 });
            Assert.Contains(kq.CanhBao, c => c.Contains("ảnh quét"));
        }

        [Fact]
        public void TepKhongPhaiBaoCao_BaoLoi()
        {
            string t = Path.GetTempFileName();
            try { File.WriteAllText(t, "xin chào"); Assert.Throws<InvalidDataException>(() => DocBaoCaoDiaChat.DocTep(t)); }
            finally { File.Delete(t); }
        }

        /// <summary>φ = 0: A = 0, B = 1, D = π; φ = 20°: 0,51; 3,06; 5,66 (TCVN 9362:2012, bảng 14).</summary>
        [Fact]
        public void HeSoABD_KhopBang14()
        {
            var (a0, b0, d0) = NenDat.HeSoABD(0);
            Assert.Equal(0, a0, 2); Assert.Equal(1, b0, 2); Assert.Equal(3.14, d0, 2);
            var (a, b, d) = NenDat.HeSoABD(20);
            Assert.InRange(a, 0.50, 0.52); Assert.InRange(b, 3.04, 3.08); Assert.InRange(d, 5.64, 5.68);
        }

        /// <summary>Điểm gãy trên hình G.2 của TCVN 10304:2014, đoạn giữa là đường thẳng trên thang logarit.</summary>
        [Fact]
        public void AlphaP_HeSoDoManh_TheoDoThi()
        {
            Assert.Equal(1, NenDat.AlphaP(0.35), 6); Assert.Equal(0.5, NenDat.AlphaP(0.8), 6); Assert.Equal(0.5, NenDat.AlphaP(3), 6);
            Assert.Equal(0.7071, NenDat.AlphaP(System.Math.Sqrt(0.35 * 0.8)), 3);
            Assert.Equal(1, NenDat.HeSoDoManh(50), 6); Assert.Equal(0.7, NenDat.HeSoDoManh(120), 6); Assert.Equal(0.7, NenDat.HeSoDoManh(200), 6);
        }

        [Fact]
        public void SoTraBang_GhiMucDoiChieu()
        {
            string[] Cua(int i) => NenDat.Tinh(NenDatMau.DanhSach()[i].DiaChat)!.Coc!.DoiChieu.ToArray();
            Assert.Contains(NenDat.DoiChieuDoThi, Cua(0)); // có SPT
            Assert.Contains(NenDat.DoiChieuBang23, Cua(1)); // không SPT, tra bảng
            Assert.All(new[] { 0, 1, 2 }, i => Assert.Contains(NenDat.DoiChieuCoc, Cua(i)));
        }

        [Fact]
        public void NenDatMau_CoBacNinhHaiPhong_CoNguon_TinhDuoc()
        {
            var ds = NenDatMau.DanhSach();
            Assert.Equal(new[] { "BN-THUAN-THANH", "BN-YEN-PHONG", "HP-DINH-VU" }, ds.Select(m => m.Ma));
            foreach (var m in ds)
            {
                Assert.True(m.DiaChat.LaMau);
                Assert.False(string.IsNullOrWhiteSpace(m.DiaChat.Nguon));
                Assert.Empty(NenDat.KiemTra(m.DiaChat));
                var k = NenDat.Tinh(m.DiaChat)!;
                Assert.True(k.NenDungCoc && k.Coc != null, m.Ma);
                Assert.Contains(k.CanhBao, c => c.Contains("sơ bộ"));
            }
        }

        private static CongTrinh Xuong(DiaChatKhaiBao? d)
        {
            var ct = TroGiup.XuongThep();
            ct.KetCau = new KetCauKhaiBao { DiaChat = d };
            return ct;
        }

        [Fact]
        public void NenYeu_TuChonCoc_SoNhapTayThang()
        {
            var mau = NenDatMau.DanhSach()[0].DiaChat;
            var kc = DungMoHinh.Dung(Xuong(mau)).MoHinh!.KetCau!;
            Assert.All(kc.LoaiMong, t => Assert.Equal(NhaXuong.Core.KetCau.LoaiMongDinhVi.Coc, t.Loai));
            Assert.Equal(NenDat.Tinh(mau)!.Coc!.ChieuDai, kc.CocDung.ChieuDai);

            // Kỹ sư nhập sức chịu tải nền: dùng số đó, không tự chuyển sang cọc.
            var ct = Xuong(NenDatMau.DanhSach()[0].DiaChat);
            ct.KetCau!.DiaChat!.SucChiuTai = 200;
            var kc2 = DungMoHinh.Dung(ct).MoHinh!.KetCau!;
            Assert.Equal(200, kc2.SucChiuTai);
            Assert.Contains(kc2.LoaiMong, t => t.Loai != NhaXuong.Core.KetCau.LoaiMongDinhVi.Coc);
        }

        [Fact]
        public void NenTot_MongNong_LuuMoGiuNguyen()
        {
            var ct = Xuong(Doc("b_cot_la_lop.docx").DiaChat);
            var kc = DungMoHinh.Dung(ct).MoHinh!.KetCau!;
            Assert.InRange(kc.SucChiuTai, 165, 175);
            Assert.Contains("b_cot_la_lop.docx", kc.CanCuSucChiuTai);
            Assert.Contains(kc.LoaiMong, t => t.Loai != NhaXuong.Core.KetCau.LoaiMongDinhVi.Coc);
            var lai = JsonTuyChon.Doc<CongTrinh>(JsonTuyChon.Ghi(ct));
            Assert.Equal(JsonTuyChon.Ghi(ct.KetCau!.DiaChat!), JsonTuyChon.Ghi(lai.KetCau!.DiaChat!));
            Assert.Equal(3, lai.KetCau.DiaChat!.Lop!.Count);
        }

        [Fact]
        public void DoiDiaChat_BoMongDaThietKeTheoNenCu()
        {
            var kc = new KetCauKhaiBao { Coc = new CocKhaiBao(), DiaChat = new DiaChatKhaiBao { SucChiuTai = 200 }, Mong = new() { new MongKhaiBao { Ma = "M1" } }, DaThietKe = new DaThietKeKhaiBao { Thep = true, Mong = true } };
            var moi = NenDatMau.DanhSach()[0].DiaChat;
            kc.NhanDiaChat(moi, tuTinh: false);
            Assert.True(moi.SucChiuTai == 200 && kc.Coc != null);
            Assert.True(kc.Mong == null && !kc.DaThietKe.Mong && kc.DaThietKe.Thep);
            kc.NhanDiaChat(moi, tuTinh: true);
            Assert.True(moi.SucChiuTai == null && kc.Coc == null);
        }

        [Fact]
        public void ThieuDaySau_KhongTinh_CoCanhBao()
        {
            var d = new DiaChatKhaiBao { Lop = new List<LopDatKhaiBao> { new() { Ma = "1", Loai = LoaiDat.Set } } };
            Assert.Null(NenDat.Tinh(d));
            var kq = DungMoHinh.Dung(Xuong(d));
            Assert.Contains(kq.ThongBao, t => t.NoiDung.Contains("chưa dùng được"));
        }
    }
}
