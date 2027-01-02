using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Chọn số cánh, vật liệu, chiều mở, bản lề của cửa đi cho cả nhà và cho từng cửa.</summary>
    public class KieuCuaTests
    {
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static CongTrinh LuuMo(CongTrinh ct) => DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
        private static CuaDinhVi Tim(MoHinhDaDung m, string khoa) => m.KienTruc.Cua.Single(c => c.Khoa == khoa);
        private static KhoiVe Khoi(MoHinhDaDung m, CuaDinhVi c) => ThuVienCua.MacDinh().TaoKhoi(m.KienTruc.ThongKeCua.Single(n => n.Cua.Contains(c)), 1000);

        private static CongTrinh NhaThu(string tep) => tep == "" ? KeoCuaThangTests.Nha50x90() : DocGhiMoHinh.DocTep(System.IO.Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;

        /// <summary>Mọi cửa bấm được: đổi cỡ thì mô hình ra đúng cỡ đó, không vướng gì, cửa khác giữ nguyên; không đổi được thì phương án y như cũ và có lý do.</summary>
        [Theory]
        [InlineData("")]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau2_thep_2nhip_2x30x120.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        public void DoiKichThuoc_MoiCua_DungCoHoacGiuNguyen(string tep)
        {
            var goc = Dung(NhaThu(tep)); int duoc = 0;
            foreach (var c in goc.KienTruc.Cua.Where(DoiCuaXuong.DoiCoDuoc).GroupBy(x => (x.Nguon, x.Rong, x.GianGoc != null)).SelectMany(g => g.Take(2)))
                foreach (var (r, h) in c.LaCuaXe ? new[] { (3000.0, 3500.0), (4500.0, 4200.0), (9000.0, 4000.0) } : new[] { (800.0, 2000.0), (1000.0, 2200.0), (1600.0, 2400.0), (3000.0, 2600.0), (1000.0, 9000.0) })
                {
                    var ct = NhaThu(tep); string truoc = JsonTuyChon.Ghi(ct);
                    var kq = DoiCuaXuong.DoiKichThuoc(ct, goc, c, r, h);
                    string ten = $"{c.Khoa}{c.Nguon} {c.Rong}x{c.Cao} -> {r}x{h}: {kq.ThongDiep}";
                    if (!kq.ThanhCong) { Assert.Equal(truoc, JsonTuyChon.Ghi(ct)); Assert.Contains("giữ như cũ", kq.ThongDiep); continue; }
                    duoc++;
                    var m = Dung(LuuMo(ct));
                    var n = m.KienTruc.Cua.SingleOrDefault(DoiCuaXuong.LaCuaThem) ?? m.KienTruc.Cua.Single(x => c.Khoa != "" ? x.Khoa == c.Khoa : x.Nguon == c.Nguon);
                    Assert.True(n.Rong == r && n.Cao == h, ten);
                    Assert.True(m.KienTruc.ThongKeCua.Single(g => g.Cua.Contains(n)) is { } nh && nh.Rong == r && nh.Cao == h, ten);
                    // Không vách ngang nào cắt qua lỗ cửa, không chồng cửa khác.
                    double S(Diem2 p) => n.Tuong!.Ngang ? p.X : p.Y; double tuong = n.Tuong!.Ngang ? n.Tuong.Dau.Y : n.Tuong.Dau.X;
                    foreach (var v in m.KienTruc.Tuong.Where(v => v.CoTang(n.Tang) && v.Ngang != n.Tuong.Ngang))
                    {
                        double p = v.Ngang ? v.Dau.Y : v.Dau.X, q0 = v.Ngang ? v.Dau.X : v.Dau.Y, q1 = v.Ngang ? v.Cuoi.X : v.Cuoi.Y;
                        if (System.Math.Min(q0, q1) < tuong + 60 && System.Math.Max(q0, q1) > tuong - 60) Assert.True(System.Math.Abs(p - S(n.Tam)) >= n.Rong / 2 - 1, ten + " cắt vách " + v.Ma);
                    }
                    foreach (var x in m.KienTruc.Cua.Where(x => x != n && x.Tuong == n.Tuong && x.Tang == n.Tang && x.CaoDoBau < n.CaoDoBau + n.Cao - 1 && n.CaoDoBau < x.CaoDoBau + x.Cao - 1))
                        Assert.True(System.Math.Abs(S(x.Tam) - S(n.Tam)) >= (x.Rong + n.Rong) / 2 - 1, ten + " chồng cửa " + x.Ma);
                    foreach (var x in goc.KienTruc.Cua.Where(x => x.Khoa != "" && x.Khoa != c.Khoa))
                        Assert.True(m.KienTruc.Cua.SingleOrDefault(y => y.Khoa == x.Khoa) is { } y && y.Rong == x.Rong && y.Cao == x.Cao, ten + " làm đổi cửa " + x.Khoa);
                }
            Assert.True(duoc > 0);
        }

        [Fact]
        public void DoiKichThuoc_CuaCuon_ApCaNhom_RoiTraVe()
        {
            var ct = NhaThu("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            var c = m.KienTruc.Cua.First(x => x.GianGoc != null); int n = DoiCuaXuong.CungNhom(m, c).Count;
            Assert.True(n > 1);
            var kq = DoiCuaXuong.DoiKichThuoc(ct, m, c, 4000, 4500); Assert.True(kq.ThanhCong, kq.ThongDiep);
            m = Dung(ct); var c2 = Tim(m, c.Khoa);
            Assert.Single(m.KienTruc.Cua, x => x.GianGoc != null && x.Rong == 4000 && x.Cao == 4500);
            kq = DoiCuaXuong.ChepKieuCaNhom(ct, m, c2); Assert.True(kq.ThanhCong, kq.ThongDiep);
            m = Dung(ct); Assert.Equal(n, m.KienTruc.Cua.Count(x => x.GianGoc != null && x.Rong == 4000 && x.Cao == 4500));
            Assert.True(DoiCuaXuong.BoKieu(ct, c2).ThanhCong);
            Assert.Equal(c.Rong, Tim(Dung(ct), c.Khoa).Rong);
        }

        [Fact]
        public void DoiKichThuoc_SoNgoaiGioiHan_KhongNhan()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct); var c = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            foreach (var (r, h) in new[] { (100.0, 2200.0), (9000.0, 2200.0), (1000.0, 500.0), (double.NaN, 2200.0) })
                Assert.False(DoiCuaXuong.DoiKichThuoc(ct, m, c, r, h).ThanhCong);
            Assert.True(ct.KienTruc == null || ct.KienTruc.KieuCua.Count == 0);
        }

        [Fact]
        public void MatBangVanPhong_BamDuocMoiCuaDi_VaDoiDuoc()
        {
            var ct = DocGhiMoHinh.DocTep(System.IO.Path.Combine(TroGiup.ThuMucMau, "mau3_btct_18x54_van_phong.json")).CongTrinh!; var m = Dung(ct);
            foreach (int tang in new[] { 1, 2 })
            {
                var ds = DoiCuaXuong.CacCuaVanPhong(m, tang).Select(v => (CuaDinhVi)v.Vat).ToList();
                Assert.NotEmpty(ds);
                Assert.All(ds, c => Assert.True(c.MoQuay && c.Tang == tang));
                var c0 = ds.First(c => !c.PhaiChongChay && c.SoCanhBlock == null && !c.LaLoiVao);
                Assert.True(DoiCuaXuong.DoiKieu(ct, m, c0, new DoiKieuCua(ChatLieu: ChatLieuCua.Go)).ThanhCong);
                Assert.Equal(ChatLieuCua.Go, Tim(Dung(ct), c0.Khoa).ChatLieu);
            }
        }

        /// <summary>Đổi kiểu từng cửa thoát hiểm: mã cửa và khung EI trên mặt bằng tầng 1 không đè nhau.</summary>
        [Theory]
        [InlineData("[9780,10000,10000,10000,9780]", 10000, "A1")]
        [InlineData("[30000,30000]", 10000, "A3")]
        [InlineData("[20000,20000,20000]", 8000, "A3")]
        [InlineData("[15000,15000,15000,15000]", 9000, "A3")]
        public void DoiKieuCua_MaCuaVaKhungEI_KhongDeNhau(string nhip, int buoc, string kho)
        {
            CongTrinh Nha() => DocGhiMoHinh.DocChuoi("""
                {"schemaVersion":"1.6","thongTin":{"ten":"Thử"},"khoiNha":{"nhip":NHIP,"chiaBuoc":{"chieuDaiTong":90000,"buocMongMuon":BUOC},
                 "baoChe":{"mepNgoaiDenTruc":220,"tinhPhuBi":true},"caoDoDinhCot":18000,"doDocMai":10,"nhieuTang":{"chieuCaoTang":[6000,6000,6000]}}}
                """.Replace("NHIP", nhip).Replace("BUOC", buoc.ToString())).CongTrinh!;
            var cb = ChuanBanVe.MacDinh();
            var loi = new List<string>();
            foreach (string khoa in Dung(Nha()).KienTruc.Cua.Where(x => x.SoThuTu != null).Select(x => x.Khoa).ToList())
                foreach (var canh in new[] { SoCanhCua.MotCanh, SoCanhCua.HaiCanh })
                    foreach (var mo in new[] { HuongMoCua.RaNgoai, HuongMoCua.VaoTrong })
                    {
                        var ct = Nha(); var m0 = Dung(ct);
                        Assert.True(DoiCuaXuong.DoiKieu(ct, m0, Tim(m0, khoa), new DoiKieuCua(canh, ChatLieuCua.ThepChongChay, mo)).ThanhCong);
                        var m = Dung(ct);
                        var to = new MatBangKienTruc(m, cb, new TuyChonMatBang { Ngay = "01/01/2027", KhoGiay = kho }).Tao();
                        var nhan = to.ThucThe.OfType<Chu>().Where(x => x.Lop == MatBangKienTruc.LopMaCua).Select(x => (x.NoiDung, Hop: DoDacChu.HopBao(x)))
                            .Concat(to.ThucThe.OfType<DaTuyen>().Where(x => x.Lop == "KT-CHIULUA").Select(x => (NoiDung: "EI", Hop: new Hop(x.Dinh.Min(d => d.X), x.Dinh.Min(d => d.Y), x.Dinh.Max(d => d.X), x.Dinh.Max(d => d.Y))))).ToList();
                        for (int i = 0; i < nhan.Count; i++)
                            for (int j = i + 1; j < nhan.Count; j++)
                                if (nhan[i].Hop.Cat(nhan[j].Hop)) loi.Add($"{khoa} {canh} {mo}: {nhan[i].NoiDung} đè {nhan[j].NoiDung}");
                    }
            Assert.True(loi.Count == 0, string.Join("\n", loi));
        }

        [Fact]
        public void MacDinh_MoiCuaDiCoKhoaRieng_KhongDoiKieu()
        {
            var m = Dung(KeoCuaThangTests.Nha50x90());
            var ds = m.KienTruc.Cua.Where(c => c.MoQuay).ToList();
            Assert.NotEmpty(ds);
            Assert.Equal(ds.Count, ds.Select(c => c.Khoa).Distinct().Count());
            Assert.All(ds, c => Assert.True(c.Khoa != "" && c.SoCanh == null && c.ChatLieu == null && DoiCuaXuong.DoiKieuDuoc(c)));
        }

        [Fact]
        public void DoiMotCua_BanVe3DThongKeCungDoi_MoLaiVanCon()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct);
            var c = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            Assert.False(c.HaiCanh);
            Assert.Single(Khoi(m, c).ThucThe.OfType<CungTron>());
            var kq = DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(SoCanhCua.HaiCanh, ChatLieuCua.Go));
            Assert.True(kq.ThanhCong, kq.ThongDiep); Assert.Contains("2 cánh", kq.ThongDiep); Assert.Contains("gỗ", kq.ThongDiep);

            var m2 = Dung(LuuMo(ct)); var c2 = Tim(m2, c.Khoa);
            Assert.True(c2.HaiCanh);
            Assert.Equal("Cửa gỗ công nghiệp thoát hiểm, tay đẩy, mở ra ngoài", c2.VatLieu);
            Assert.Equal(2, Khoi(m2, c2).ThucThe.OfType<CungTron>().Count());
            // Cửa khác giữ nguyên và mang mã khác; bảng thống kê ghi đúng số cánh.
            var khac = m2.KienTruc.Cua.First(x => x.SoThuTu != null && x.Khoa != c.Khoa);
            Assert.False(khac.HaiCanh); Assert.NotEqual(khac.Ma, c2.Ma);
            Assert.Contains(BangThongKeCua.Dong(m2.KienTruc), d => d[0] == c2.Ma && d[1] == "Cửa thoát hiểm 2 cánh" && d[6] == c2.VatLieu);
            var c3 = DungMoHinh3D.Dung(m2).Loai<Cua3D>().Single(x => x.KyHieu == c2.Ma);
            Assert.True(c3.HaiCanh); Assert.Equal(c2.VatLieu, c3.VatLieu);

            Assert.True(DoiCuaXuong.BoKieu(ct, c2).ThanhCong);
            Assert.False(Tim(Dung(ct), c.Khoa).HaiCanh);
        }

        [Fact]
        public void DoiKieuRoiDoiKichThuocNha_KieuVanDungCua()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct);
            var c = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            Assert.True(DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(ChatLieu: ChatLieuCua.NhomKinh)).ThanhCong);
            ct.KhoiNha.ChiaBuoc!.ChieuDaiTong = 100000;
            var m2 = Dung(ct);
            Assert.Equal(ChatLieuCua.NhomKinh, Tim(m2, c.Khoa).ChatLieu);
            Assert.Single(m2.KienTruc.Cua, x => x.ChatLieu != null);
        }

        [Fact]
        public void ChieuMoVaBanLe_MatBangLatTheo_NguocThoatNanThiNhac()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct);
            var c = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            ChenKhoi Chen(MoHinhDaDung md) => new MatBangKienTruc(md, ChuanBanVe.MacDinh(), new TuyChonMatBang()).Tao().ThucThe.OfType<ChenKhoi>().Single(k => (k.DoiTuong as CuaDinhVi)?.Khoa == c.Khoa);
            var a = Chen(m);
            var kq = DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(HuongMo: HuongMoCua.VaoTrong, BanLe: BanLeCua.Phai));
            Assert.True(kq.ThanhCong && kq.CanChuY); Assert.Contains("QCVN 06:2022", kq.ThongDiep); Assert.Contains("mở vào trong", kq.ThongDiep);
            var b = Chen(Dung(ct));
            Assert.NotEqual(a.LatX, b.LatX); Assert.NotEqual(a.LatY, b.LatY);
        }

        [Fact]
        public void MauChungCaNha_CuaThangGiuChongChay_CuaChonRiengDuocUuTien()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct);
            var c = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            Assert.True(DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(SoCanhCua.MotCanh, ChatLieuCua.Thep)).ThanhCong);
            var mau = ct.KienTruc!.MauCua.CuaDi;
            (mau.SoCanh, mau.ChatLieu, mau.Rong) = (SoCanhCua.HaiCanh, ChatLieuCua.NhomKinh, 1400);
            var m2 = Dung(LuuMo(ct));
            Assert.Equal((false, ChatLieuCua.Thep), (Tim(m2, c.Khoa).HaiCanh, Tim(m2, c.Khoa).ChatLieu!.Value));
            Assert.All(m2.KienTruc.Cua.Where(x => x.SoThuTu != null && x.Khoa != c.Khoa), x => Assert.True(x.HaiCanh && x.VatLieu.Contains("nhôm kính")));
            var thang = m2.KienTruc.Cua.Where(x => x.MoQuay && x.GanBuongThang).ToList();
            Assert.NotEmpty(thang);
            Assert.All(thang, x => Assert.True(x.HaiCanh && x.VatLieu.Contains("chống cháy")));
            // Chọn riêng vật liệu khác cho cửa thang: giữ chống cháy và nói rõ.
            var kq = DoiCuaXuong.DoiKieu(ct, m2, thang[0], new DoiKieuCua(ChatLieu: ChatLieuCua.Go));
            Assert.True(kq.CanChuY); Assert.Contains("ngăn cháy", kq.ThongDiep);
            Assert.Contains("chống cháy", Tim(Dung(ct), thang[0].Khoa).VatLieu);
        }

        [Fact]
        public void ApCaNhom_MoiCuaThoatCungKieu()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct);
            var c = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            Assert.True(DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(SoCanhCua.HaiCanh, ChatLieuCua.Thep)).ThanhCong);
            m = Dung(ct); c = Tim(m, c.Khoa);
            Assert.True(DoiCuaXuong.ChepKieuCaNhom(ct, m, c).ThanhCong);
            var m2 = Dung(ct);
            Assert.All(m2.KienTruc.Cua.Where(x => x.SoThuTu != null), x => Assert.True(x.HaiCanh && x.Ma == Tim(m2, c.Khoa).Ma));
            Assert.All(m2.KienTruc.Cua.Where(x => x.MoQuay && x.SoThuTu == null), x => Assert.Null(x.ChatLieu));
        }

        [Fact]
        public void CuaKhaiBao_ChonSoCanhKhongPhuThuocBeRong()
        {
            var ct = KeoCuaThangTests.Nha50x90();
            ct.KienTruc = new KienTruc { Cua = { new CuaKhaiBaoKt { Loai = LoaiCua.CuaDi1Canh, Rong = 1200, Cao = 2200, Truc = "A", TuTruc = "2" } } };
            var m = Dung(ct); var c = m.KienTruc.Cua.Single(x => x.Nguon == "kienTruc.cua[0]");
            Assert.True(DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(SoCanhCua.HaiCanh, ChatLieuCua.NhuaLoiThep, HuongMoCua.RaNgoai)).ThanhCong);
            var c2 = Dung(LuuMo(ct)).KienTruc.Cua.Single(x => x.Nguon == "kienTruc.cua[0]");
            Assert.Equal(LoaiCua.CuaDi2Canh, c2.Loai); Assert.True(c2.HaiCanh);
            Assert.Equal("Cửa đi nhựa lõi thép uPVC, 2 cánh mở quay", c2.VatLieu); Assert.Equal(HuongMoCua.RaNgoai, c2.HuongMo);
            Assert.Empty(ct.KienTruc.KieuCua);
        }

        [Fact]
        public void CuaDaSuaTay_DoiKieuDuoc_ChoSuaVanKhop()
        {
            var ct = KeoCuaThangTests.Nha50x90(); var m = Dung(ct);
            var g = m.KienTruc.Cua.First(x => x.SoThuTu != null);
            CuaSuaTay S(double dx) => new() { Loai = g.Loai, Tang = 1, X = g.Tam.X + dx, Y = g.Tam.Y, Rong = g.Rong, Cao = g.Cao, Bau = 0, HuongMo = g.HuongMo, BanLe = g.BanLe, VatLieu = g.VatLieu };
            ct.KienTruc = new KienTruc { SuaTay = new SuaTayKhaiBao { Cua = { new SuaCuaKhaiBao { Goc = S(0), Moi = S(200) } } } };
            m = Dung(ct); var c = m.KienTruc.Cua.Single(x => x.Nguon == "kienTruc.suaTay.cua[0]");
            Assert.True(DoiCuaXuong.DoiKieu(ct, m, c, new DoiKieuCua(SoCanhCua.HaiCanh, HuongMo: HuongMoCua.VaoTrong)).ThanhCong);
            c = Dung(LuuMo(ct)).KienTruc.Cua.Single(x => x.Nguon == "kienTruc.suaTay.cua[0]");
            Assert.True(c.HaiCanh); Assert.EndsWith("mở vào trong", c.VatLieu);
        }

        [Fact]
        public void BamDuocMoiCuaDiOMoiTang_KhongTrungVatKeo()
        {
            var m = Dung(KeoCuaThangTests.Nha50x90());
            foreach (int t in new[] { 1, 2, 3 })
            {
                var keo = DoiCuaXuong.CacVat(m, t).Select(v => v.Vat).ToList(); var bam = DoiCuaXuong.CacCuaChiBam(m, t).Select(v => v.Vat).ToList();
                Assert.Empty(keo.Intersect(bam));
                Assert.All(m.KienTruc.Cua.Where(c => c.Tang == t && c.MoQuay), c => Assert.True(keo.Contains(c) || bam.Contains(c)));
            }
        }
    }
}
