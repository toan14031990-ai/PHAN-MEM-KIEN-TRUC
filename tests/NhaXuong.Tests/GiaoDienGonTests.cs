using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Giao diện gọn: một trang nhập duy nhất, các ô khác chỉ ẩn đi.</summary>
    public class GiaoDienGonTests
    {
        private static CongTrinh Doc(string tep) => DocGhiMoHinh.DocTep(tep).CongTrinh!;
        public static IEnumerable<object[]> CacMau() => Directory.GetFiles(TroGiup.ThuMucMau, "*.json").Select(f => new object[] { Path.GetFileName(f) });

        [Fact]
        public void MoiOTrangGon_CoThatTrongMoHinh_VaVanConTrongTrangDayDu()
        {
            var nhan = NhanTruong.MacDinh();
            var ct = new CongTrinh { KienTruc = new KienTruc { Mai = new MaiKhaiBaoKt() } }; // trang gọn tự tạo hai khối này
            ct.KhoiNha.ChiaBuoc = new ChiaBuocTuDong();
            var goc = NutTruong.Goc(ct, nhan);
            var o = nhan.TrangGon.Nhom.SelectMany(n => n.Dong).SelectMany(d => d.O).ToList();
            Assert.Contains(KichThuocCoBan.Dai, o);
            Assert.Contains(KichThuocCoBan.Rong, o);
            Assert.Equal(o.Count, o.Distinct().Count());
            Assert.Single(nhan.TrangGon.Nhom, n => n.NhapTang);
            var dayDu = nhan.Trang.SelectMany(t => t.Nhom).Select(n => n.DuongDan).ToList();
            foreach (var dd in o)
            {
                if (dd != "cauTruc") Assert.True(goc.Tim(dd)?.LaODon, dd); // cầu trục có ô riêng (CauTrucCoBan)
                Assert.Contains(dd.Split('.')[0], dayDu);
            }
        }

        [Theory]
        [MemberData(nameof(CacMau))]
        public void DocKichThuoc_KhongDoiPhuongAn(string tep)
        {
            var ct = Doc(Path.Combine(TroGiup.ThuMucMau, tep));
            string truoc = JsonTuyChon.Ghi(ct);
            Assert.True(KichThuocCoBan.Doc(ct.KhoiNha, KichThuocCoBan.Dai) > 0);
            Assert.True(KichThuocCoBan.Doc(ct.KhoiNha, KichThuocCoBan.Rong) > 0);
            Assert.True(KichThuocCoBan.Doc(ct.KhoiNha, KichThuocCoBan.BuocCot) > 0);
            KichThuocCoBan.PhanKhongHien(ct);
            Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
        }

        [Fact]
        public void KhaiTheoDanhSach_SuaMotO_GiuKichThuocConLai()
        {
            var k = new KhoiNha { Nhip = new() { 24000, 22000, 24000 }, BuocCot = Enumerable.Repeat(7500.0, 8).ToList(), CaoDoDinhCot = 8000 };
            Assert.Equal(60000, KichThuocCoBan.Doc(k, KichThuocCoBan.Dai));
            Assert.Equal(70000, KichThuocCoBan.Doc(k, KichThuocCoBan.Rong));
            Assert.Null(KichThuocCoBan.Ghi(k, KichThuocCoBan.Dai, "75000"));
            Assert.Null(k.BuocCot);
            Assert.Equal((75000.0, 7500.0), (k.ChiaBuoc!.ChieuDaiTong, k.ChiaBuoc.BuocMongMuon));
            Assert.Equal(3, k.Nhip.Count); // sửa chiều dài không đụng tới nhịp khai riêng
            Assert.Null(KichThuocCoBan.Ghi(k, KichThuocCoBan.Nhip, "35000"));
            Assert.Equal(70000, k.ChieuRong);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("0")]
        [InlineData("-6000")]
        [InlineData("")]
        public void NhapSai_BaoLoi_KhongGhi(string chu)
        {
            var k = new KhoiNha { Nhip = new() { 18000 }, ChiaBuoc = new ChiaBuocTuDong { ChieuDaiTong = 48000 } };
            foreach (var dd in new[] { KichThuocCoBan.Dai, KichThuocCoBan.Rong, KichThuocCoBan.BuocCot }) Assert.NotNull(KichThuocCoBan.Ghi(k, dd, chu));
            Assert.Null(k.ChieuRong);
            Assert.Equal(48000, k.ChiaBuoc.ChieuDaiTong);
        }

        [Fact]
        public void DoiChieuRong_TenMacDinhDoiNgay()
        {
            var pa = new PhuongAnNhap();
            KichThuocCoBan.Ghi(pa.CongTrinh.KhoiNha, KichThuocCoBan.Rong, "33000");
            pa.DanhDauDaSua();
            Assert.Contains("33 × 48", pa.CongTrinh.ThongTin.Ten);
        }

        [Fact]
        public void NhapTrenTrangGon_DungDuocMoHinh_DungKichThuoc()
        {
            var pa = new PhuongAnNhap();
            var k = pa.CongTrinh.KhoiNha;
            Assert.Equal(18000, KichThuocCoBan.Doc(k, KichThuocCoBan.Rong)); // mẫu khai nhịp theo tim trục, ô rộng hiện phủ bì
            KichThuocCoBan.Ghi(k, KichThuocCoBan.Dai, "72000");
            KichThuocCoBan.Ghi(k, KichThuocCoBan.Rong, "30000");
            KichThuocCoBan.Ghi(k, KichThuocCoBan.Nhip, "15000");
            var kq = pa.KiemTra();
            Assert.True(kq.ThanhCong);
            Assert.Equal("2 nhịp × 15 m  ·  12 bước cột × 6 m", KichThuocCoBan.KetQuaChia(kq.MoHinh!));
            Assert.NotNull(KichThuocCoBan.CuaDangDung(kq.MoHinh!, "kienTruc.mauCua.cuaCuon"));
            Assert.Empty(KichThuocCoBan.PhanKhongHien(pa.CongTrinh));
        }

        // ── Tường bao ngoài: dày × cao, phía trên tôn hoặc panel ──

        private static MoHinhDaDung DungDuoc(PhuongAnNhap pa)
        {
            var kq = pa.KiemTra();
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
            return kq.MoHinh!;
        }

        [Fact]
        public void CongTrinhMoi_TuongBao220Cao1100_Panel_CotSatTuong_PhuBiGiuNguyen()
        {
            var m = DungDuoc(new PhuongAnNhap());
            var bao = m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe).ToList();
            Assert.All(bao, w => Assert.Equal((220.0, 1100.0, LoaiTamBaoChe.PanelEps, 50.0), (w.Day, w.CaoXay, w.LoaiTam, w.DayTam)));
            // Mặt trong tường trùng trục biên: tim tường cách trục nửa chiều dày.
            Assert.Equal(-110, bao.Where(w => w.Ngang).Min(w => w.Dau.Y), 3);
            Assert.Equal(18000, m.LuoiTruc.ChieuRong + 440, 3);
            Assert.Equal(48000, m.LuoiTruc.ChieuDai + 440, 3);
        }

        [Fact]
        public void ThemMatTuongBao_BatDauTuMacDinh()
        {
            var pa = new PhuongAnNhap();
            pa.Goc().Tim("kienTruc.tuongBao")!.ThemPhanTu();
            var t = Assert.Single(pa.CongTrinh.KienTruc!.TuongBao);
            Assert.Equal((1100.0, LoaiTamBaoChe.PanelEps, 50.0), (t.PhanXay.Cao, t.PhanTren.Loai, t.PhanTren.Day));
        }

        [Fact]
        public void DoiDayTuong_LuoiTrucLui_PhuBiKhongDoi_GoiLaiKhongDoiThem()
        {
            var pa = new PhuongAnNhap();
            pa.CongTrinh.KienTruc!.ChieuCaoTuong.DayTuongBao = 110;
            DungDuoc(pa);
            var m = DungDuoc(pa);
            Assert.Equal(18000, m.LuoiTruc.ChieuRong + 220, 3);
            Assert.Equal(48000, m.LuoiTruc.ChieuDai + 220, 3);
            Assert.All(m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe), w => Assert.Equal(110, w.Day));
            pa.CongTrinh.KienTruc.ChieuCaoTuong.DayTuongBao = 5;
            Assert.Contains(pa.KiemTra().ThongBao, t => t.MucDo == NhaXuong.Core.KiemTra.MucDo.Loi && t.DuongDan == "kienTruc.chieuCaoTuong.dayTuongBao");
        }

        [Fact]
        public void ChonPanel_DiVaoMoHinhVaBanVe()
        {
            var pa = new PhuongAnNhap();
            pa.CongTrinh.KienTruc!.ChieuCaoTuong.TamTuongBao = LoaiTamBaoChe.PanelEps;
            var m = DungDuoc(pa);
            Assert.All(m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe), w => Assert.Equal((LoaiTamBaoChe.PanelEps, 50.0), (w.LoaiTam, w.DayTam)));
            Assert.Equal("panel EPS dày 50", KichThuocCoBan.TamDangDung(m));
            var ct = new NhaXuong.Drawing.BanVe.ChiTietMai(m, NhaXuong.Drawing.CauHinh.ChuanBanVe.MacDinh()).TaoTatCa().SelectMany(t => t.ThucThe).OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(c => c.NoiDung).ToList();
            Assert.Contains(ct, c => c.Contains("PANEL EPS DÀY 50"));
            Assert.DoesNotContain(ct, c => c.Contains("TÔN TƯỜNG"));
        }

        [Theory]
        [MemberData(nameof(CacMau))]
        public void DienTuongBao_KhongDichLuoiTruc(string tep)
        {
            var a = DungMoHinh.Dung(Doc(Path.Combine(TroGiup.ThuMucMau, tep))).MoHinh!;
            var ct = Doc(Path.Combine(TroGiup.ThuMucMau, tep));
            KichThuocCoBan.DienTuongBao(ct);
            var b = DungMoHinh.Dung(ct).MoHinh!;
            Assert.Equal(a.LuoiTruc.TrucDoc.Select(t => t.ToaDo), b.LuoiTruc.TrucDoc.Select(t => t.ToaDo));
            Assert.Equal(a.LuoiTruc.TrucNgang.Select(t => t.ToaDo), b.LuoiTruc.TrucNgang.Select(t => t.ToaDo));
        }

        [Fact]
        public void PhuongAnKhaiRiengTungMat_TrangGonHienDungVaSuaDuocCaNha()
        {
            var ct = Doc(Path.Combine(TroGiup.ThuMucMau, "mau2_thep_2nhip_2x30x120.json"));
            KichThuocCoBan.DienTuongBao(ct);
            var cu = KichThuocCoBan.SoTuongBao(ct);
            Assert.Equal(1200, cu.Cao);
            Assert.Equal(LoaiTamBaoChe.PanelPu, cu.Tam);

            // Không đổi gì: các mặt giữ số riêng (hồi panel EPS 75).
            KichThuocCoBan.ChepTuongBaoRaCacMat(ct, cu);
            Assert.Contains(ct.KienTruc!.TuongBao, t => t.PhanTren.Loai == LoaiTamBaoChe.PanelEps && t.PhanTren.Day == 75);

            ct.KienTruc.ChieuCaoTuong.TamTuongBao = LoaiTamBaoChe.Ton1Lop;
            ct.KienTruc.ChieuCaoTuong.TuongBao = 1500;
            KichThuocCoBan.ChepTuongBaoRaCacMat(ct, cu);
            Assert.All(ct.KienTruc.TuongBao, t => { Assert.Equal(LoaiTamBaoChe.Ton1Lop, t.PhanTren.Loai); Assert.Equal(0.45, t.PhanTren.Day); });
            Assert.Equal(new double[] { 0, 1500 }, ct.KienTruc.TuongBao.Select(t => t.PhanXay.Cao).Distinct().OrderBy(x => x));
        }

        [Fact]
        public void NhaNhieuTang_OTrenCuaCuonCoCuaSo()
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { ChieuDai = 90000, BeRong = 50000, Nhip = Enumerable.Repeat(10000.0, 5).ToList(), Buoc = 10000, CaoDoDinhCot = 6000 }).CongTrinh;
            ct.KhoiNha.NhieuTang = new NhieuTangKhaiBao { SoTang = 3, ChieuCaoTang = new List<double> { 6000, 6000 } };
            ct.KhoiNha.CaoDoDinhCot = 18000;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var cuon = m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.CuaCuon).ToList();
            Assert.NotEmpty(cuon);
            foreach (var c in cuon)
                foreach (int t in new[] { 2, 3 })
                {
                    // Cửa cuốn sát buồng thang thì ô phía trên để trống.
                    if (m.KienTruc.NhieuTang!.Buong.Any(b => c.Tam.X > b.X0 - 5000 && c.Tam.X < b.X1 + 5000 && c.Tam.Y > b.Y0 - 5000 && c.Tam.Y < b.Y1 + 5000)) continue;
                    Assert.Contains(m.KienTruc.Cua, s => s.Tang == t && s.Loai == LoaiCua.CuaSo && (s.Tam - c.Tam).DoDai < 1000);
                }
        }

        [Theory]
        [InlineData(50000, 5)]
        [InlineData(36000, 2)]
        [InlineData(90000, 3)]
        public void MaiMacDinh_MotNocDocHaiBen_VanChonDuocMoiNhipMotNoc(double rong, int soNhip)
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { ChieuDai = 60000, BeRong = rong, Nhip = Enumerable.Repeat(rong / soNhip, soNhip).ToList(), Buoc = 6000, CaoDoDinhCot = 8000 }).CongTrinh;
            var mai = DungMoHinh.Dung(ct).MoHinh!.KienTruc.Mai;
            Assert.Equal(DangMai.HaiMaiDoc, mai.Dang);
            Assert.Single(mai.Noc);
            Assert.DoesNotContain(mai.MangXoi, x => x.Giua);

            ((ct.KienTruc ??= new KienTruc()).Mai ??= new MaiKhaiBaoKt()).Dang = DangMai.NhieuNhipMangXoiGiua;
            Assert.Equal(soNhip, DungMoHinh.Dung(ct).MoHinh!.KienTruc.Mai.Noc.Count);
        }

        [Theory]
        [InlineData("1.5", 5)] // tệp cũ rộng hơn 36 m: giữ mỗi nhịp một nóc
        [InlineData("1.6", 1)]
        public void TepCu_GiuDangMai(string phienBan, int soNoc)
        {
            string json = $"{{\"schemaVersion\":\"{phienBan}\",\"thongTin\":{{\"ten\":\"Thử\"}},\"khoiNha\":{{\"nhip\":[10000,10000,10000,10000,10000],\"chiaBuoc\":{{\"chieuDaiTong\":60000,\"buocMongMuon\":6000}},\"caoDoDinhCot\":8000,\"doDocMai\":10}}}}";
            var ct = DocGhiMoHinh.DocChuoi(json).CongTrinh!;
            Assert.Equal(PhienBanSchema.HienTai, ct.SchemaVersion);
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            Assert.Equal(soNoc, kq.MoHinh!.KienTruc.Mai.Noc.Count);
        }

        // ── Kéo cửa xưởng trên khung xem trước ──

        /// <summary>50 × 90 m, 3 tầng, 5 nhịp 10 m, 9 bước 10 m, cột áp sát tường 220.</summary>
        private static CongTrinh Nha50x90() => DocGhiMoHinh.DocChuoi("""
            {"schemaVersion":"1.6","thongTin":{"ten":"Thử"},"khoiNha":{"nhip":[9780,10000,10000,10000,9780],"chiaBuoc":{"chieuDaiTong":90000,"buocMongMuon":10000},
             "baoChe":{"mepNgoaiDenTruc":220,"tinhPhuBi":true},"caoDoDinhCot":18000,"doDocMai":10,"nhieuTang":{"chieuCaoTang":[6000,6000,6000]}}}
            """).CongTrinh!;
        private static MoHinhDaDung DungTot(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static OTuongBao O(MoHinhDaDung m, string truc, string tu, int? o = null) => DoiCuaXuong.CacO(m).Single(x => x.Truc == truc && x.TuTruc == tu && x.O == o);
        private static List<CuaDinhVi> CuaTrong(MoHinhDaDung m, OTuongBao o) =>
            m.KienTruc.Cua.Where(c => c.Tang == 1 && c.Tuong?.Truc == o.Truc && (o.TheoX ? c.Tam.X : c.Tam.Y) is var s && s > o.A && s < o.B).ToList();

        [Fact]
        public void CuaCuonMatDoc_CanGiuaHaiTruc()
        {
            var m = DungTot(Nha50x90());
            var ds = m.KienTruc.Cua.Where(c => c.LaCuaXe && c.Tuong!.Ngang).ToList();
            Assert.Equal(2, ds.Count);
            foreach (var c in ds) { var o = DoiCuaXuong.CacO(m).Single(x => x.TheoX && x.Truc == c.Tuong!.Truc && c.Tam.X > x.A && c.Tam.X < x.B); Assert.Equal((o.A + o.B) / 2, c.Tam.X, 0); }
        }

        [Fact]
        public void KeoCua_SangGianKhac_CanGiua_CuaSoTuDoiCho()
        {
            var ct = Nha50x90(); var m = DungTot(ct);
            var (cu, moi) = (O(m, "A", "3"), O(m, "A", "6"));
            var c = CuaTrong(m, cu).Single(x => x.LaCuaXe);
            Assert.Contains(CuaTrong(m, moi), x => x.Loai == LoaiCua.CuaSo);
            var kq = DoiCuaXuong.Doi(ct, m, c, moi);
            Assert.True(kq.ThanhCong, kq.ThongDiep); Assert.False(kq.CanChuY, kq.ThongDiep);

            var m2 = DungTot(DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!); // lưu rồi mở lại vẫn còn
            var c2 = CuaTrong(m2, moi).Single(x => x.LaCuaXe);
            Assert.Equal((moi.A + moi.B) / 2, c2.Tam.X, 0);
            Assert.DoesNotContain(CuaTrong(m2, moi), x => x.Loai == LoaiCua.CuaSo);
            Assert.Contains(CuaTrong(m2, cu), x => x.Loai == LoaiCua.CuaSo);
            Assert.Equal(m.KienTruc.Cua.Count(x => x.LaCuaXe), m2.KienTruc.Cua.Count(x => x.LaCuaXe));
            Assert.Contains(m2.KienTruc.Nen.Ram, r => r.Cua == c2);

            // Kéo tiếp rồi kéo về chỗ đầu: không còn chỗ dời nào được ghi.
            Assert.True(DoiCuaXuong.Doi(ct, m2, c2, O(m2, "A", "5")).ThanhCong);
            Assert.Single(ct.KienTruc!.DoiCuaCuon);
            var m3 = DungTot(ct);
            Assert.True(DoiCuaXuong.Doi(ct, m3, CuaTrong(m3, O(m3, "A", "5")).Single(x => x.LaCuaXe), O(m3, "A", "3")).ThanhCong);
            Assert.Empty(ct.KienTruc.DoiCuaCuon);
        }

        [Fact]
        public void KeoCua_GianVuong_BaoVaGiuCho()
        {
            var ct = Nha50x90(); var m = DungTot(ct);
            var c = CuaTrong(m, O(m, "A", "3")).Single(x => x.LaCuaXe);
            string truoc = JsonTuyChon.Ghi(ct);
            var b = m.KienTruc.NhieuTang!.Buong.First();
            var oThang = DoiCuaXuong.CacO(m).Where(o => o.TheoX && Math.Abs(o.ToaDoTruc - (b.Y0 + b.Y1) / 2) < 8000).First(o => o.A < b.X1 - 1 && o.B > b.X0 + 1);
            var kq = DoiCuaXuong.Doi(ct, m, c, oThang);
            Assert.False(kq.ThanhCong); Assert.Contains("buồng thang", kq.ThongDiep);
            // Gian đang có cửa cuốn khác.
            var khac = m.KienTruc.Cua.First(x => x.LaCuaXe && x != c && x.Tuong!.Ngang);
            kq = DoiCuaXuong.Doi(ct, m, c, DoiCuaXuong.TimO(m, khac.Tam, 1000)!);
            Assert.False(kq.ThanhCong); Assert.Contains("cửa khác", kq.ThongDiep);
            Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
            // Gian giằng cột: vẫn dời nhưng nhắc.
            var g = m.KetCau.GiangCotDs.First(x => x.Mat == "A");
            var oGiang = DoiCuaXuong.CacO(m).First(o => o.Truc == "A" && Math.Abs((o.A + o.B - g.X0 - g.X1) / 2) < 1000);
            kq = DoiCuaXuong.Doi(ct, m, c, oGiang);
            Assert.True(kq.ThanhCong); Assert.True(kq.CanChuY); Assert.Contains("giằng cột", kq.ThongDiep);
        }

        [Fact]
        public void KeoCua_DauHoiCoCotHoi_CanTrongO_CoNhac()
        {
            var ct = Nha50x90(); var m = DungTot(ct);
            var c = CuaTrong(m, O(m, "A", "3")).Single(x => x.LaCuaXe);
            var o = O(m, "1", "C", 2);
            var kq = DoiCuaXuong.Doi(ct, m, c, o);
            Assert.True(kq.ThanhCong, kq.ThongDiep); Assert.Contains("cột hồi", kq.ThongDiep);
            Assert.Single(CuaTrong(DungTot(ct), o), x => x.LaCuaXe);
        }

        [Fact]
        public void KeoCua_CuaKhaiBao_DoiTrucMoc()
        {
            var ct = Doc(Path.Combine(TroGiup.ThuMucMau, "mau1_thep_1nhip_24x72.json"));
            ct.KienTruc = new KienTruc { TuDongBoTriCua = true, Cua = { new CuaKhaiBaoKt { Loai = LoaiCua.CuaCuon, Rong = 4000, Cao = 4500, Truc = "A", TuTruc = "3", KhoangCach = 2500 } } };
            var m = DungTot(ct); var c = m.KienTruc.Cua.Single(x => x.LaCuaXe && x.Tuong!.Ngang);
            var kq = DoiCuaXuong.Doi(ct, m, c, O(m, "B", "5"));
            Assert.True(kq.ThanhCong, kq.ThongDiep);
            Assert.Equal(("B", "5", 3000d), (ct.KienTruc.Cua[0].Truc, ct.KienTruc.Cua[0].TuTruc, ct.KienTruc.Cua[0].KhoangCach!.Value));
        }

        [Fact]
        public void DoiKichThuocNha_ChoDoiKhongConThiBaoVaGiuCuaCu()
        {
            var ct = Nha50x90(); var m = DungTot(ct);
            Assert.True(DoiCuaXuong.Doi(ct, m, CuaTrong(m, O(m, "A", "3")).Single(x => x.LaCuaXe), O(m, "A", "7")).ThanhCong);
            ct.KhoiNha.ChiaBuoc!.ChieuDaiTong = 50000;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.doiCuaCuon[0]");
            Assert.Single(CuaTrong(kq.MoHinh!, O(kq.MoHinh!, "A", "3")), x => x.LaCuaXe);
        }

        // ── Tờ tổng hợp của khung xem trước ──

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json", 1)]
        [InlineData("mau5_btct_2tang_78x33.json", 2)]
        public void ToTongHop_NamHinhCungTyLe_MoiTangMotMuc(string tep, int soTang)
        {
            var m = DungMoHinh.Dung(Doc(Path.Combine(TroGiup.ThuMucMau, tep))).MoHinh!;
            var c = NhaXuong.Drawing.CauHinh.ChuanBanVe.MacDinh();
            var muc = NhaXuong.UngDung.XemTruoc.CacTongHop(m);
            Assert.Equal(soTang, muc.Count);
            Assert.Equal(muc, NhaXuong.UngDung.XemTruoc.CacHinh(m).Take(soTang));
            foreach (var ten in muc)
            {
                var ds = NhaXuong.UngDung.XemTruoc.TaoTongHop(m, c, ten);
                Assert.Equal(5, ds.Count);
                Assert.Single(ds.Select(t => t.TyLe).Distinct());
                string Chu(int i) => string.Join("|", ds[i].ThucThe.OfType<NhaXuong.Drawing.TrungGian.Chu>().Select(x => x.NoiDung));
                Assert.Contains("MẶT BẰNG", Chu(0));
                if (soTang > 1) Assert.Contains("TẦNG " + ten.Last(), Chu(0));
                Assert.Contains("MẶT ĐỨNG TRỤC", Chu(1));
                Assert.Contains("MẶT ĐỨNG TRỤC", Chu(2));
                Assert.Contains("MẶT CẮT B-B", Chu(3));
                Assert.Contains("MẶT CẮT A-A", Chu(4));
            }
        }

        [Theory]
        [InlineData(0.6)]
        [InlineData(1.2)]
        [InlineData(2.5)]
        public void XepTongHop_KhongChongHinh_HinhDocThangTruc(double tyLeKhung)
        {
            var h = new List<(double W, double H, double Neo)> { (90, 50, 6), (88, 22, 9), (42, 24, 9), (40, 21, 9), (92, 23, 11) };
            var p = NhaXuong.UngDung.XemTruoc.XepTongHop(h, tyLeKhung, 4);
            for (int i = 0; i < 5; i++)
                for (int j = i + 1; j < 5; j++)
                    Assert.True(p[i].X + h[i].W <= p[j].X || p[j].X + h[j].W <= p[i].X || p[i].Y + h[i].H <= p[j].Y || p[j].Y + h[j].H <= p[i].Y, $"Hình {i} chồng hình {j}");
            Assert.Equal(p[0].X + 6, p[1].X + 9, 6);
            Assert.Equal(p[1].X + 9, p[4].X + 11, 6);
            Assert.True(p[4].Y + h[4].H <= p[1].Y); // mặt cắt dọc ngay dưới mặt đứng dài
        }
    }
}
