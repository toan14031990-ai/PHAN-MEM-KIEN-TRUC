using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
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

        /// <summary>φ = 0: A = 0, B = 1, D = π; φ = 20°: 0,51; 3,06; 5,66 (TCVN 9362:2026, bảng 3).</summary>
        [Fact]
        public void HeSoABD_KhopBang14()
        {
            var (a0, b0, d0) = NenDat.HeSoABD(0);
            Assert.Equal(0, a0, 2); Assert.Equal(1, b0, 2); Assert.Equal(3.14, d0, 2);
            var (a, b, d) = NenDat.HeSoABD(20);
            Assert.InRange(a, 0.50, 0.52); Assert.InRange(b, 3.04, 3.08); Assert.InRange(d, 5.64, 5.68);
        }

        /// <summary>
        /// Tính tay theo TCVN 10304:2025, 7.2.2.1, nền mẫu Thuận Thành, cọc 300×300 mũi sâu 25,9 m, mốc tra bảng là đáy lớp đất lấp 1,3 m (z = 24,6 m):
        /// qb = 3200 + 4,6/5·300 = 3476 kPa; Rmũi = 1,1·3476·0,09 = 344 kN; Rd = Rk/(1,15·1,4).
        /// </summary>
        [Fact]
        public void Coc_TraBang2025_KhopTinhTay()
        {
            var c = NenDat.Tinh(NenDatMau.DanhSach()[0].DiaChat, loaiCoc: LoaiCoc.Vuong)!.Coc!;
            Assert.Equal(24500, c.ChieuDai, 3); Assert.Equal(25.9, c.SauMui, 6);
            Assert.Equal(1.1 * 3476 * 0.09, c.SucKhangMui, 3);
            Assert.InRange(c.SucKhangThan, 770, 795); // 334 + 311 + 136
            Assert.Equal(690, c.SucChiuTai);
            Assert.Contains("10304:2025", c.PhuongPhap);
        }

        /// <summary>Cùng nền, cọc ly tâm D300 mũi bịt kín: A = π·0,3²/4 = 0,0707 m², u = π·0,3 = 0,942 m; vật liệu theo TCVN 7888:2014.</summary>
        [Fact]
        public void Coc_LyTam_TheoDatVaVatLieu_KhopTinhTay()
        {
            var c = NenDat.Tinh(NenDatMau.DanhSach()[0].DiaChat)!.Coc!;
            Assert.Equal(LoaiCoc.LyTam, c.Loai); Assert.Equal(24500, c.ChieuDai, 3);
            Assert.Equal(1.1 * 3476 * Math.PI * 0.09 / 4, c.SucKhangMui, 1);
            Assert.InRange(c.SucKhangThan, 770 * Math.PI / 4, 795 * Math.PI / 4); // chu vi π·d thay cho 4·d
            Assert.Equal(540, c.SucChiuTai);
            Assert.Equal(0.8 * c.SucKhangThan, c.SucChiuNho, 6);
            Assert.Equal(c.SucChiuNho, c.KhaiBao("x").SucChiuNho!.Value, 6);
            Assert.Equal(Math.PI / 4 * (300 * 300 - 180 * 180), CocLyTam.DienTich(300), 3);
            Assert.InRange(CocLyTam.SucChiuNen(300), 859, 861); // (80/4 − 4/4)·45 239 mm²
            Assert.Equal(2, CocLyTam.SoDoan(300, 24500));
        }

        [Theory]
        [InlineData(0, "khu vực KCN Thuận Thành III")]
        [InlineData(1, "khu vực KCN Yên Phong II-A")]
        [InlineData(2, "khu vực KCN DEEP C, Đình Vũ")]
        public void CanCuTinh_NeuRoNguonDiaChat(int mau, string ten)
        {
            var dc = NenDatMau.DanhSach()[mau].DiaChat;
            var kc = new NhaXuong.Core.KetCau.MoHinhKetCau { Nen = NenDat.Tinh(dc), DaThietKe = new DaThietKeKhaiBao { Mong = true } };
            Assert.StartsWith("Tính theo địa chất tham khảo " + ten, kc.CanCuTinh);
            Assert.DoesNotContain("tham khảo", new NhaXuong.Core.KetCau.MoHinhKetCau { NhapSucChiuTai = true, DaThietKe = kc.DaThietKe }.CanCuTinh);
            kc.Nen!.LaMau = false; Assert.Equal("Tính theo địa chất và thông số đã nhập", kc.CanCuTinh);
            kc.Nen = null; Assert.Contains("chưa nhập địa chất", kc.CanCuTinh);
            kc.DaThietKe = null; Assert.Contains("chưa chạy tính toán", kc.CanCuTinh);
        }

        [Fact]
        public void ThieuDoSet_LayCanTrenCuaTrangThai_KhongCoThiKhongTinh()
        {
            double? Il(LoaiDat l, string m) => NenDat.DoSetDung(new LopDatKhaiBao { Loai = l, MoTa = m });
            Assert.Equal(0.5, Il(LoaiDat.Set, "Sét dẻo cứng đến nửa cứng")); Assert.Equal(0.75, Il(LoaiDat.SetPha, "Dẻo mềm đến dẻo cứng"));
            Assert.Equal(0, Il(LoaiDat.Set, "Sét cứng")); Assert.Equal(1, Il(LoaiDat.Set, "dẻo chảy")); Assert.True(Il(LoaiDat.BunSet, "dẻo chảy đến chảy") > 1);
            Assert.Equal(1, Il(LoaiDat.CatPha, "Cát pha dẻo")); Assert.Null(Il(LoaiDat.Set, "Sét xám xanh"));

            var d = NenDatMau.DanhSach()[2].DiaChat; // Đình Vũ: lớp sét chỉ có N và trạng thái
            Assert.NotNull(NenDat.Tinh(d)!.Coc);
            d.Lop![2].MoTa = "Sét xám trắng";
            var k = NenDat.Tinh(d)!;
            Assert.Null(k.Coc); Assert.Contains(k.CanhBao, c => c.Contains("thiếu độ sệt IL"));
        }

        /// <summary>Chú thích bảng 2: đắp tới 3 m thì đo từ mặt đất tự nhiên, đắp dày hơn thì từ mức thấp hơn mặt đắp 3 m.</summary>
        [Theory]
        [InlineData(2000, 0, 2)]
        [InlineData(5000, 0, 3)]
        [InlineData(2000, -2000, 1)]
        [InlineData(2000, 6000, 3)]
        public void MocDoSau_TheoChieuDayDapDao(double lap, double mieng, double moc)
        {
            var d = NenDatMau.DanhSach()[2].DiaChat;
            d.Lop![0].DayLop = lap; d.CaoDoMiengHo = mieng;
            Assert.Equal(moc, NenDat.Tinh(d)!.Coc!.MocTraBang, 6);
        }

        [Fact]
        public void HeSoCocEp_KhopBang4()
        {
            (double, double) H(LoaiDat l, double? il = null) => NenDat.HeSoCocEp(new LopDatKhaiBao { Loai = l, DoSet = il });
            Assert.Equal((1.1, 1), H(LoaiDat.CatMin)); Assert.Equal((1.1, 0.8), H(LoaiDat.CatBui));
            Assert.Equal((1.1, 1), H(LoaiDat.Set, 0.49)); Assert.Equal((1, 1), H(LoaiDat.Set, 0.5));
        }

        [Fact]
        public void SoTraBang_GhiMucDoiChieu()
        {
            string[] Cua(int i) => NenDat.Tinh(NenDatMau.DanhSach()[i].DiaChat)!.Coc!.DoiChieu.ToArray();
            Assert.All(new[] { 0, 1, 2 }, i => Assert.Contains(NenDat.DoiChieuCoc, Cua(i)));
            Assert.Contains(NenDat.DoiChieuSpt, Cua(0)); Assert.DoesNotContain(NenDat.DoiChieuSpt, Cua(1));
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
                Assert.Contains(k.CanhBao, c => c.Contains("địa chất tham khảo"));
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

        [Theory]
        [InlineData(null, 900)]
        [InlineData(1800.0, 1800)]
        public void KhoangCachCoc_BanVeTheoSoDaTinh(double? cach, double cho)
        {
            var ct = Xuong(NenDatMau.DanhSach()[0].DiaChat);
            ct.KetCau!.Mong = new() { new MongKhaiBao { LoaiCot = LoaiCot.Bien, Loai = LoaiMong.Coc, SoCoc = 6, Bx = 1500, By = 2 * cho + 600, H = 500, KhoangCachCoc = cach } };
            var lai = JsonTuyChon.Doc<CongTrinh>(JsonTuyChon.Ghi(ct));
            var kc = DungMoHinh.Dung(lai).MoHinh!.KetCau!;
            var coc = kc.LoaiMong.First(t => kc.Mong.Any(m => m.Ma == t.Ma && m.LoaiCot == LoaiCot.Bien)).Coc;
            Assert.Equal(6, coc.Count);
            Assert.Equal(new[] { -cho, 0, cho }, coc.Select(c => Math.Round(c.Y, 3)).Distinct().OrderBy(y => y));
            Assert.Equal(new[] { -450.0, 450 }, coc.Select(c => Math.Round(c.X, 3)).Distinct().OrderBy(x => x));
        }

        /// <summary>Nhà mới điền sẵn D400; tệp cũ có địa chất mà không ghi cỡ cọc vẫn tính D300.</summary>
        [Fact]
        public void CoCoc_NhaMoiD400_TepCuGiuNguyen()
        {
            var q = QuyTacKetCau.MacDinh().Mong;
            Assert.Equal(400, KetCauKhaiBao.CoCocDienSan(null, q, LoaiCoc.LyTam));
            Assert.Equal(400, KetCauKhaiBao.CoCocDienSan(new KetCauKhaiBao(), q, LoaiCoc.LyTam));
            Assert.Equal(300, KetCauKhaiBao.CoCocDienSan(new KetCauKhaiBao(), q, LoaiCoc.Vuong));
            Assert.Equal(350, KetCauKhaiBao.CoCocDienSan(new KetCauKhaiBao { CanhCoc = 350 }, q, LoaiCoc.LyTam));
            var cu = Xuong(NenDatMau.DanhSach()[0].DiaChat);
            Assert.Null(cu.KetCau!.CanhCoc);
            Assert.Equal(300, KetCauKhaiBao.CoCocDienSan(cu.KetCau, q, LoaiCoc.LyTam));
            Assert.Equal(300, DungMoHinh.Dung(cu).MoHinh!.KetCau!.CocDung.Canh);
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
