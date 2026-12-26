using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    public class KiemTraNhapLieuTests
    {
        private readonly QuyTacThietKe _qt = QuyTacThietKe.MacDinh();

        private DanhSachThongBao KT(CongTrinh ct) => KiemTraNhapLieu.KiemTra(ct, _qt);

        private static void CoLoiTai(DanhSachThongBao tb, string duongDan, string? chua = null) =>
            Assert.Contains(tb, t => t.MucDo == MucDo.Loi && t.DuongDan == duongDan && (chua == null || t.NoiDung.Contains(chua)));

        [Fact]
        public void DuLieuHopLe_KhongCoLoi() => Assert.False(KT(TroGiup.XuongThep()).CoLoi);

        [Fact]
        public void ThieuTenCongTrinh()
        {
            var ct = TroGiup.XuongThep(); ct.ThongTin.Ten = " ";
            CoLoiTai(KT(ct), "thongTin.ten", "tên công trình");
        }

        [Fact]
        public void ThieuNhip()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.Nhip.Clear();
            CoLoiTai(KT(ct), "khoiNha.nhip", "Chưa nhập nhịp");
        }

        [Fact]
        public void NhipAm_ChiDungPhanTu()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.Nhip = new List<double> { 24000, -3000 };
            var tb = KT(ct);
            CoLoiTai(tb, "khoiNha.nhip[1]", "lớn hơn 0");
            Assert.DoesNotContain(tb, t => t.DuongDan == "khoiNha.nhip[0]");
        }

        [Fact]
        public void NhipNhapNhamDonViMet()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.Nhip = new List<double> { 24 };
            CoLoiTai(KT(ct), "khoiNha.nhip[0]", "đơn vị");
        }

        [Fact]
        public void NhipKhongTheoModun_CanhBao()
        {
            var ct = TroGiup.XuongThep(nhip: 25000);
            Assert.Contains(KT(ct), t => t.MucDo == MucDo.CanhBao && t.DuongDan == "khoiNha.nhip[0]" && t.NoiDung.Contains("bội số"));
        }

        [Fact]
        public void VuaBuocCotVuaChiaBuoc_Loi()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = 72000 };
            CoLoiTai(KT(ct), "khoiNha.buocCot", "Chỉ nhập một");
        }

        [Fact]
        public void KhongCoBuocCot_Loi()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.BuocCot = null;
            CoLoiTai(KT(ct), "khoiNha.buocCot", "Chưa nhập bước cột");
        }

        [Fact]
        public void BuocCotQuaLon_ChiDungPhanTu()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.BuocCot![3] = 60000;
            CoLoiTai(KT(ct), "khoiNha.buocCot[3]");
        }

        [Theory]
        [InlineData(72)]
        [InlineData(2000)]
        [InlineData(5000000)]
        public void ChieuDaiNhaVoLy_Loi(double dai)
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.BuocCot = null; ct.KhoiNha.ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = dai, BuocMongMuon = 6000 };
            CoLoiTai(KT(ct), "khoiNha.chiaBuoc.chieuDaiTong", "đơn vị");
        }

        [Theory]
        [InlineData(-24000)]
        [InlineData(24)]
        [InlineData(1000000)]
        public void ChieuRongNhaVoLy_Loi(double rong)
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.ChieuRong = rong;
            CoLoiTai(KT(ct), "khoiNha.chieuRong");
        }

        [Theory]
        [InlineData(3, -5.0, "hoatTaiSan")]
        [InlineData(3, 0.0, "hoatTaiSan")]
        [InlineData(3, 500.0, "hoatTaiSan")]
        [InlineData(-2, 5.0, "soTang")]
        public void NhieuTang_SoTangHoatTaiVoLy_Loi(int soTang, double hoatTai, string o)
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = soTang, HoatTaiSan = hoatTai };
            CoLoiTai(KT(ct), "khoiNha.nhieuTang." + o);
        }

        [Fact]
        public void CauTrucQuaLon_QuaNhieu_CanhBao()
        {
            var ct = TroGiup.XuongThep();
            ct.CauTruc.Add(new CauTruc { Nhip = 1, SucNang = 500, SoLuong = 10, NhipCauTruc = 22500, CaoDoDinhRay = 6000 });
            var tb = KT(ct);
            foreach (var o in new[] { "sucNang", "soLuong" }) Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "cauTruc[0]." + o);
        }

        [Fact]
        public void NenDatAm_Loi()
        {
            var ct = TroGiup.XuongThep(); ct.KetCau = new KetCauKhaiBao { DiaChat = new DiaChatKhaiBao { SucChiuTai = -50, ChieuSauChonMong = 0 } };
            var tb = KT(ct);
            CoLoiTai(tb, "ketCau.diaChat.sucChiuTai"); CoLoiTai(tb, "ketCau.diaChat.chieuSauChonMong");
        }

        [Fact]
        public void DoDocMaiNgoaiPhamVi()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.DoDocMai = 0;
            CoLoiTai(KT(ct), "khoiNha.doDocMai");
        }

        [Fact]
        public void CaoDoDinhRayVuotDinhCot()
        {
            var ct = TroGiup.XuongThep();
            ct.CauTruc.Add(new CauTruc { Nhip = 1, SucNang = 5, NhipCauTruc = 22500, CaoDoDinhRay = 9000 });
            CoLoiTai(KT(ct), "cauTruc[0].caoDoDinhRay", "thấp hơn cao độ đỉnh cột");
        }

        [Fact]
        public void CauTrucSaiNhip()
        {
            var ct = TroGiup.XuongThep();
            ct.CauTruc.Add(new CauTruc { Nhip = 2, SucNang = 5, NhipCauTruc = 22500, CaoDoDinhRay = 6000 });
            CoLoiTai(KT(ct), "cauTruc[0].nhip", "từ 1 đến 1");
        }

        [Fact]
        public void NhipCauTrucKhongKhop_CanhBao()
        {
            var ct = TroGiup.XuongThep();
            ct.CauTruc.Add(new CauTruc { Nhip = 1, SucNang = 5, NhipCauTruc = 22000, CaoDoDinhRay = 6000 });
            var tb = KT(ct);
            Assert.False(tb.CoLoi);
            Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "cauTruc[0].nhipCauTruc");
        }

        [Fact]
        public void TrucPhuSauTrucKhongTonTai()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiNha.TrucPhu.Add(new TrucPhu { Phuong = PhuongTruc.Doc, SauTruc = "C", KhoangCach = 3000 });
            CoLoiTai(KT(ct), "khoiNha.trucPhu[0].sauTruc", "Không có trục dọc 'C'");
        }

        [Fact]
        public void TrucPhuVuotKhoangCach()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiNha.TrucPhu.Add(new TrucPhu { Phuong = PhuongTruc.Ngang, SauTruc = "1", KhoangCach = 6000 });
            CoLoiTai(KT(ct), "khoiNha.trucPhu[0].khoangCach");
        }

        [Fact]
        public void VanPhongTrucKhongTonTai()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiVanPhong = new KhoiVanPhong { TuTrucNgang = "1", DenTrucNgang = "99", TuTrucDoc = "A", DenTrucDoc = "B", SoTang = 2 };
            CoLoiTai(KT(ct), "khoiVanPhong.denTrucNgang", "Không có trục ngang '99'");
        }

        [Fact]
        public void VanPhongTrucNguocChieu()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiVanPhong = new KhoiVanPhong { TuTrucNgang = "3", DenTrucNgang = "1", TuTrucDoc = "A", DenTrucDoc = "B", SoTang = 2 };
            CoLoiTai(KT(ct), "khoiVanPhong.denTrucNgang", "phải nằm sau");
        }

        [Fact]
        public void VanPhongSoChieuCaoTangKhongKhop()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiVanPhong = new KhoiVanPhong { TuTrucNgang = "1", DenTrucNgang = "2", TuTrucDoc = "A", DenTrucDoc = "B", SoTang = 3, ChieuCaoTang = new() { 3600, 3600 } };
            CoLoiTai(KT(ct), "khoiVanPhong.chieuCaoTang");
        }

        [Fact]
        public void KheNhietTaiTrucHoi_Loi()
        {
            var ct = TroGiup.XuongThep();
            ct.KhoiNha.KheNhiet = new KheNhietKhaiBao { CheDo = CheDoKheNhiet.TheoKhaiBao, TaiTruc = new() { "1" } };
            CoLoiTai(KT(ct), "khoiNha.kheNhiet.taiTruc[0]", "trục hồi");
        }

        [Fact]
        public void VungGioSaiDang()
        {
            var ct = TroGiup.XuongThep(); ct.ThongTin.DiaDiem.VungGio = "VI-C";
            CoLoiTai(KT(ct), "thongTin.diaDiem.vungGio", "TCVN 2737");
        }

        // ── đọc JSON ──

        [Fact]
        public void Json_SaiKieuSo_ChiRoO()
        {
            var kq = DocGhiMoHinh.DocChuoi("{ \"schemaVersion\": \"1.0\", \"khoiNha\": { \"caoDoDinhCot\": \"tám mét\" } }");
            Assert.Null(kq.CongTrinh);
            CoLoiTai(kq.ThongBao, "khoiNha.caoDoDinhCot", "phải là một số");
        }

        [Fact]
        public void Json_EnumSai_LietKeLuaChon()
        {
            var kq = DocGhiMoHinh.DocChuoi("{ \"schemaVersion\": \"1.0\", \"khoiNha\": { \"loaiKhung\": \"Go\" } }");
            CoLoiTai(kq.ThongBao, "khoiNha.loaiKhung", "ThepTienChe, Btct");
        }

        [Fact]
        public void Json_PhanTuDanhSachSai()
        {
            var kq = DocGhiMoHinh.DocChuoi("{ \"schemaVersion\": \"1.0\", \"khoiNha\": { \"nhip\": [24000, \"x\"] } }");
            CoLoiTai(kq.ThongBao, "khoiNha.nhip[1]", "phải là một số");
        }

        [Fact]
        public void Json_ThieuPhienBanSchema()
        {
            var kq = DocGhiMoHinh.DocChuoi("{ \"khoiNha\": {} }");
            CoLoiTai(kq.ThongBao, "schemaVersion", "Thiếu số phiên bản");
        }

        private DanhSachThongBao KtTran(System.Action<TranKhaiBao> sua, bool haiTang = false)
        {
            var ct = TroGiup.XuongThep();
            if (haiTang) ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = 2, ChieuCaoTang = new List<double> { 7000, 5000 } };
            sua((ct.KienTruc ??= new()).Tran);
            return KT(ct);
        }

        /// <summary>Nhà chưa có phòng nào vẫn phải báo: phần bố trí trần không chạy tới số nhập này.</summary>
        [Fact]
        public void CaoTran_NhapNhamDonVi_BaoCaHaiO()
        {
            var tb = KtTran(t => { t.Cao = 50; t.CaoWc = 50; });
            Assert.False(tb.CoLoi);
            foreach (var o in new[] { "kienTruc.tran.cao", "kienTruc.tran.caoWc" })
                Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == o && t.NoiDung.Contains("thấp hơn mức tối thiểu"));
        }

        [Fact]
        public void CaoTran_DangLamTran_ThapQuaLaLoi()
        {
            var tb = KtTran(t => { t.Loai = LoaiTran.ThachCaoTha; t.Cao = 50; t.CaoWc = 0; });
            CoLoiTai(tb, "kienTruc.tran.cao", "50 mm");
            CoLoiTai(tb, "kienTruc.tran.caoWc");
        }

        [Fact]
        public void CaoTran_CaoHonTang_CanhBaoDungTang()
        {
            var tb = KtTran(t => { t.Loai = LoaiTran.ThachCaoTha; t.Cao = 7000; t.CaoWc = 2600; t.Phong.Add(new TranPhongKhaiBao { Ten = "Phòng họp", Tang = 2, Cao = 5500 }); }, true);
            Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.tran.cao" && t.NoiDung.Contains("cao hơn"));
            Assert.Contains(tb, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.tran.phong[0].cao" && t.NoiDung.Contains("tầng 2"));
            Assert.DoesNotContain(tb, t => t.DuongDan == "kienTruc.tran.caoWc");
        }

        [Fact]
        public void CaoTran_HopLeHoacDeTrong_KhongBao()
        {
            Assert.DoesNotContain(KtTran(t => { t.Loai = LoaiTran.ThachCaoTha; t.Cao = 2800; t.CaoWc = 2400; }), t => t.DuongDan.StartsWith("kienTruc.tran"));
            Assert.DoesNotContain(KtTran(t => t.Loai = LoaiTran.ThachCaoTha), t => t.DuongDan.StartsWith("kienTruc.tran"));
        }

        [Fact]
        public void Json_PhienBanQuaMoi()
        {
            var kq = DocGhiMoHinh.DocChuoi("{ \"schemaVersion\": \"9.0\" }");
            CoLoiTai(kq.ThongBao, "schemaVersion", "chưa được hỗ trợ");
        }

        [Fact]
        public void Json_SaiCuPhap_BaoDong()
        {
            var kq = DocGhiMoHinh.DocChuoi("{ \"schemaVersion\": \"1.0\",\n \"khoiNha\": { ");
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.Loi && t.NoiDung.Contains("dòng"));
        }

        [Fact]
        public void Json_GhiRoiDocLai_GiuNguyen()
        {
            var ct = TroGiup.XuongThep();
            ct.CauTruc.Add(new CauTruc { Nhip = 1, SucNang = 5, NhipCauTruc = 22500, CaoDoDinhRay = 6000, CheDoLamViec = CheDoLamViec.Nang });
            var json = JsonTuyChon.Ghi(ct);
            Assert.Contains($"\"schemaVersion\": \"{PhienBanSchema.HienTai}\"", json);
            Assert.Contains("\"Nang\"", json);
            var kq = DocGhiMoHinh.DocChuoi(json);
            Assert.NotNull(kq.CongTrinh);
            Assert.Equal(CheDoLamViec.Nang, kq.CongTrinh!.CauTruc[0].CheDoLamViec);
            Assert.Equal(ct.KhoiNha.BuocCot, kq.CongTrinh.KhoiNha.BuocCot);
        }

        [Fact]
        public void DuLieuLoi_KhongDungMoHinh()
        {
            var ct = TroGiup.XuongThep(); ct.KhoiNha.CaoDoDinhCot = 0;
            var kq = DungMoHinh.Dung(ct, _qt);
            Assert.False(kq.ThanhCong);
            Assert.Null(kq.MoHinh);
        }
    }
}
