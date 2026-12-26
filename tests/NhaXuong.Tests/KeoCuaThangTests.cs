using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Kéo cửa đi của xưởng và buồng thang bộ trên khung xem trước; cửa sổ tự bố trí lại theo.</summary>
    public class KeoCuaThangTests
    {
        /// <summary>50 × 90 m, 3 tầng, bước cột 10 m: cửa thoát nằm ở gian 2-3, 5-6 trục A và 1-2, 5-6 trục đối diện.</summary>
        internal static CongTrinh Nha50x90() => DocGhiMoHinh.DocChuoi("""
            {"schemaVersion":"1.6","thongTin":{"ten":"Thử"},"khoiNha":{"nhip":[9780,10000,10000,10000,9780],"chiaBuoc":{"chieuDaiTong":90000,"buocMongMuon":10000},
             "baoChe":{"mepNgoaiDenTruc":220,"tinhPhuBi":true},"caoDoDinhCot":18000,"doDocMai":10,"nhieuTang":{"chieuCaoTang":[6000,6000,6000]}}}
            """).CongTrinh!;
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static CongTrinh LuuMo(CongTrinh ct) => DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
        private static OTuongBao O(MoHinhDaDung m, string truc, string tu) => DoiCuaXuong.CacO(m).Single(x => x.Truc == truc && x.TuTruc == tu && x.TheoX);
        private static Diem2 Giua(OTuongBao o) => o.Diem((o.A + o.B) / 2);
        private static KetQuaDoiCua Keo(CongTrinh ct, MoHinhDaDung m, object vat, Diem2 bam, Diem2 tha, int tang = 1)
        {
            var v = DoiCuaXuong.CacVat(m, tang).Single(x => ReferenceEquals(x.Vat, vat));
            var cho = DoiCuaXuong.XemCho(m, v, bam, tha);
            Assert.NotNull(cho);
            return DoiCuaXuong.Doi(ct, m, v, cho!);
        }
        private static KetQuaDoiCua KeoThang(CongTrinh ct, MoHinhDaDung m, BuongThangDinhVi b, OTuongBao o, int tang = 1) => Keo(ct, m, b, new Diem2((b.X0 + b.X1) / 2, (b.Y0 + b.Y1) / 2), Giua(o), tang);
        private static List<CuaDinhVi> CuaThoat(MoHinhDaDung m) => m.KienTruc.Cua.Where(c => c.SoThuTu != null).ToList();
        private static List<CuaDinhVi> CuaTrongGian(MoHinhDaDung m, OTuongBao o) => m.KienTruc.Cua.Where(c => c.Tuong?.Truc == o.Truc && c.Tam.X > o.A && c.Tam.X < o.B).ToList();
        private static bool CoCuaXe(MoHinhDaDung m, OTuongBao o) => CuaTrongGian(m, o).Any(c => c.LaCuaXe);
        private static bool CoThang(MoHinhDaDung m, OTuongBao o) => m.KienTruc.NhieuTang!.Buong.Any(b => b.X0 < o.B && b.X1 > o.A && Math.Abs((b.Y0 + b.Y1) / 2 - o.ToaDoTruc) < 10000);
        private static OTuongBao GianTrong(MoHinhDaDung m, string truc) =>
            DoiCuaXuong.CacO(m).First(o => o.TheoX && o.Truc == truc && !CoCuaXe(m, o) && !CoThang(m, o) && !CuaTrongGian(m, o).Any(c => c.LaCuaDi));

        [Fact]
        public void ChiCuaDiVaThangKeoDuoc_CuaSoKhong()
        {
            var m = Dung(Nha50x90());
            foreach (int t in new[] { 1, 2, 3 })
            {
                var vat = DoiCuaXuong.CacVat(m, t);
                Assert.All(vat.Select(v => v.Vat).OfType<CuaDinhVi>(), c => Assert.True(c.LaCuaDi && c.Tuong!.Loai == LoaiTuong.BaoChe));
                Assert.Equal(m.KienTruc.NhieuTang!.Buong.Count(b => !b.LaThangMay), vat.Count(v => v.Vat is BuongThangDinhVi));
            }
            Assert.NotEmpty(CuaThoat(m));
            Assert.All(CuaThoat(m), c => Assert.Contains(DoiCuaXuong.CacVat(m, 1), v => v.Vat == c));
        }

        [Fact]
        public void KeoCuaDi_GanGiuaThiVaoGiua_CuaSoTuDoiCho_MoLaiVanCon()
        {
            var ct = Nha50x90(); var m = Dung(ct);
            var c = CuaThoat(m).First(); var o = GianTrong(m, c.Tuong!.Truc);
            var goc = c.Tam; var so = c.SoThuTu;
            var g = Giua(o);
            var kq = Keo(ct, m, c, c.Tam, new Diem2(g.X + 300, g.Y));
            Assert.True(kq.ThanhCong, kq.ThongDiep); Assert.Contains("chính giữa hai trục", kq.ThongDiep);
            var m2 = Dung(LuuMo(ct));
            var c2 = CuaThoat(m2).Single(x => x.SoThuTu == so);
            Assert.Equal(g.X, c2.Tam.X, 0);
            // Cửa đi không đè cửa sổ nào ở tầng 1; tầng trên của gian đó vẫn có cửa sổ như gian khác.
            Assert.DoesNotContain(CuaTrongGian(m2, o), x => x != c2 && x.Tang == 1 && Math.Abs(x.Tam.X - c2.Tam.X) < (x.Rong + c2.Rong) / 2);
            foreach (int t in new[] { 2, 3 }) Assert.Equal(CuaTrongGian(m, o).Count(x => x.Tang == t && x.Loai == LoaiCua.CuaSo), CuaTrongGian(m2, o).Count(x => x.Tang == t && x.Loai == LoaiCua.CuaSo));
            Assert.Equal(CuaThoat(m).Count, CuaThoat(m2).Count);
            Assert.Null(ct.KienTruc!.DoiCuaDi.Single().Cach);

            // Kéo lần nữa vẫn một dòng dời; bỏ dòng đó là về chỗ đầu.
            var m3 = Dung(ct); var c3 = CuaThoat(m3).Single(x => x.SoThuTu == so);
            Assert.True(Keo(ct, m3, c3, c3.Tam, new Diem2(o.A + 2000, g.Y)).ThanhCong);
            Assert.NotNull(ct.KienTruc.DoiCuaDi.Single().Cach);
            ct.KienTruc.DoiCuaDi.Clear();
            Assert.Equal(goc.X, CuaThoat(Dung(ct)).Single(x => x.SoThuTu == so).Tam.X, 0);
        }

        [Fact]
        public void KeoCuaDi_VaoGianCoCuaCuonHoacThang_KhongDe()
        {
            var ct = Nha50x90(); var m = Dung(ct);
            var c = CuaThoat(m).First();
            foreach (var o in DoiCuaXuong.CacO(m).Where(o => o.TheoX && (CoCuaXe(m, o) || CoThang(m, o))))
            {
                var ban = LuuMo(ct); var mb = Dung(ban); var cb = CuaThoat(mb).Single(x => x.SoThuTu == c.SoThuTu);
                var v = DoiCuaXuong.CacVat(mb, 1).Single(x => x.Vat == cb);
                if (DoiCuaXuong.XemCho(mb, v, cb.Tam, Giua(o)) is not { } cho) continue;
                if (!DoiCuaXuong.Doi(ban, mb, v, cho).ThanhCong) continue;
                var m2 = Dung(ban); var c2 = CuaThoat(m2).Single(x => x.SoThuTu == c.SoThuTu);
                Assert.DoesNotContain(m2.KienTruc.Cua, x => x != c2 && x.Tang == 1 && x.Tuong?.Truc == c2.Tuong!.Truc && Math.Abs(x.Tam.X - c2.Tam.X) < (x.Rong + c2.Rong) / 2 - 1);
                Assert.DoesNotContain(m2.KienTruc.NhieuTang!.Buong, b => Math.Abs((b.Y0 + b.Y1) / 2 - c2.Tam.Y) < 8000 && c2.Tam.X > b.X0 && c2.Tam.X < b.X1);
            }
        }

        [Fact]
        public void KeoThang_HaiMatDoc_CuaVaCuaSoTheoOMoiTang()
        {
            var goc = Dung(Nha50x90());
            int soCua = goc.KienTruc.Cua.Count(c => c.GanBuongThang && c.LaCuaDi);
            foreach (string truc in goc.LuoiTruc.TrucDocChinh.Select(t => t.Ten).Where((_, i) => i == 0 || i == goc.LuoiTruc.TrucDocChinh.Count() - 1))
            {
                var ct = Nha50x90(); var m = Dung(ct); var b = m.KienTruc.NhieuTang!.Buong.First(x => !x.LaThangMay);
                var o = GianTrong(m, truc);
                var kq = KeoThang(ct, m, b, o, 2);
                Assert.True(kq.ThanhCong, kq.ThongDiep);
                var m2 = Dung(LuuMo(ct)); var b2 = m2.KienTruc.NhieuTang!.Buong.Single(x => x.Ma == b.Ma);
                Assert.InRange(b2.X0, o.A - 250, o.B); Assert.InRange(b2.X1, o.A, o.B + 250); // lọt giữa hai cột; gian góc nhà được áp tường hồi
                Assert.DoesNotContain(m2.Cot, q => q.X > b2.X0 + 700 && q.X < b2.X1 - 700 && q.Y > b2.Y0 && q.Y < b2.Y1);
                var bong = DoiCuaXuong.XemCho(m, DoiCuaXuong.CacVat(m, 2).Single(x => x.Vat == b), Giua(o), Giua(o))!.Bong; // bóng khi kéo đúng chỗ thang sẽ về
                Assert.InRange(b2.X0 - bong.X0, -250, 250); Assert.InRange(b2.Y0 - bong.Y0, -250, 250);
                Assert.InRange(Math.Min(Math.Abs(b2.Y0 - o.ToaDoTruc), Math.Abs(b2.Y1 - o.ToaDoTruc)), 0, 500); // áp tường ngoài
                Assert.Equal((b.X1 - b.X0, b.Y1 - b.Y0), (b2.X1 - b2.X0, b2.Y1 - b2.Y0));
                Assert.Equal(soCua, m2.KienTruc.Cua.Count(c => c.GanBuongThang && c.LaCuaDi));
                Assert.Equal(goc.KienTruc.Cua.Count(c => c.GanBuongThang), m2.KienTruc.Cua.Count(c => c.GanBuongThang));
                Assert.Equal(m.KienTruc.NhieuTang.Buong.Count, m2.KienTruc.NhieuTang.Buong.Count);
                // Thang còn lại đứng yên.
                foreach (var k in m.KienTruc.NhieuTang.Buong.Where(x => x != b)) Assert.Contains(m2.KienTruc.NhieuTang.Buong, x => x.Ma == k.Ma && Math.Abs(x.X0 - k.X0) < 1 && Math.Abs(x.Y0 - k.Y0) < 1);
                // Cửa cuốn không mất.
                Assert.Equal(m.KienTruc.Cua.Count(c => c.LaCuaXe), m2.KienTruc.Cua.Count(c => c.LaCuaXe));
            }
        }

        [Fact]
        public void KeoThang_VaoGianCuaCuonHoacThangKhac_GiuCho()
        {
            var ct = Nha50x90(); var m = Dung(ct); string truoc = JsonTuyChon.Ghi(LuuMo(ct));
            var buong = m.KienTruc.NhieuTang!.Buong.Where(x => !x.LaThangMay).ToList(); var b = buong[0];
            var xe = DoiCuaXuong.CacO(m).First(o => o.TheoX && CoCuaXe(m, o));
            var kq = KeoThang(ct, m, b, xe);
            Assert.False(kq.ThanhCong); Assert.Contains("cửa cuốn", kq.ThongDiep);
            var khac = DoiCuaXuong.CacO(m).First(o => o.TheoX && Math.Abs(o.ToaDoTruc - (buong[1].Y0 + buong[1].Y1) / 2) < 8000 && buong[1].X0 < o.B - 1 && buong[1].X1 > o.A + 1);
            kq = KeoThang(ct, m, b, khac);
            Assert.False(kq.ThanhCong); Assert.Contains("thang", kq.ThongDiep);
            Assert.Equal(truoc, JsonTuyChon.Ghi(LuuMo(ct)));
        }

        [Fact]
        public void KeoThang_VaoGianCuaCuonDaKeo_KhongDayCuaVeChoCu()
        {
            var ct = Nha50x90(); var m = Dung(ct);
            var xe = m.KienTruc.Cua.First(c => c.LaCuaXe && c.Tuong!.Ngang); var o = GianTrong(m, xe.Tuong!.Truc);
            Assert.True(Keo(ct, m, xe, xe.Tam, Giua(o)).ThanhCong);
            m = Dung(ct); string truoc = JsonTuyChon.Ghi(ct);
            var kq = KeoThang(ct, m, m.KienTruc.NhieuTang!.Buong.First(x => !x.LaThangMay), O(m, o.Truc, o.TuTruc));
            Assert.False(kq.ThanhCong); Assert.Contains("cửa cuốn", kq.ThongDiep);
            Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
        }

        private static void CatQuaThang(MoHinhDaDung m)
        {
            foreach (var c in m.KienTruc.MatCat)
            {
                Assert.Contains(m.KienTruc.CauThang.SelectMany(t => t.Ve), v => v.Bien.Min(p => c.CatNgang ? p.X : p.Y) < c.ToaDo && v.Bien.Max(p => c.CatNgang ? p.X : p.Y) > c.ToaDo);
                Assert.DoesNotContain(m.Cot, q => Math.Abs((c.CatNgang ? q.X : q.Y) - c.ToaDo) < (c.CatNgang ? q.KichThuocX : q.KichThuocY) / 2);
            }
        }

        /// <summary>Lỗi thử trong AutoCAD: kéo cửa đi vào giữa gian 1–2 thì cửa sổ của gian mất, tổng số cửa giảm một.</summary>
        [Theory]
        [InlineData("mau5_btct_2tang_78x33.json")]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        public void KeoCuaDiVaoChoCuaSo_CuaSoNepSangBen_KhongMatCuaNao(string tep)
        {
            var ct = DocGhiMoHinh.DocTep(Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!; var m = Dung(ct); int thu = 0;
            foreach (var c in CuaThoat(m))
                foreach (var o in DoiCuaXuong.CacO(m))
                {
                    var v = DoiCuaXuong.CacVat(m, 1).Single(x => ReferenceEquals(x.Vat, c));
                    if (DoiCuaXuong.XemCho(m, v, c.Tam, Giua(o)) is not { } cho) continue;
                    var moi = LuuMo(ct); var kq = DoiCuaXuong.Doi(moi, m, v, cho); var n = Dung(moi);
                    Assert.True(kq.ThanhCong, kq.ThongDiep); thu++;
                    Assert.True(n.KienTruc.Cua.Count >= m.KienTruc.Cua.Count, $"{o.Ten}: {m.KienTruc.Cua.Count} còn {n.KienTruc.Cua.Count}");
                    // Cửa trên cùng tường, cùng tầng không đè nhau.
                    foreach (var g in n.KienTruc.Cua.Where(x => x.Tuong != null).GroupBy(x => (x.Tuong, x.Tang)))
                        foreach (var a in g) foreach (var b in g)
                            if (a != b && a.CaoDoBau < b.CaoDoBau + b.Cao && b.CaoDoBau < a.CaoDoBau + a.Cao)
                                Assert.True((a.Tam - b.Tam).DoDai >= (a.Rong + b.Rong) / 2, $"{o.Ten}: {a.Loai} đè {b.Loai}");
                }
            Assert.True(thu > 10);
        }

        [Fact]
        public void HaiMatCat_LuonQuaThangBo_KeoThangThiDuongCatTheo()
        {
            var ct = Nha50x90(); var m = Dung(ct);
            Assert.Equal(new[] { "A-A", "B-B" }, m.KienTruc.MatCat.Select(c => c.Ten));
            CatQuaThang(m);
            // Mặt cắt ngang còn đi qua cửa cuốn khi thang và cửa cuốn thẳng nhau.
            var ngang = m.KienTruc.MatCat.Single(c => c.CatNgang);
            Assert.Contains(m.KienTruc.Cua, c => c.LaCuaXe && c.Tuong!.Ngang && Math.Abs(c.Tam.X - ngang.ToaDo) < c.Rong / 2);
            foreach (var b in m.KienTruc.NhieuTang!.Buong.Where(x => !x.LaThangMay).Select(x => x.Ma).ToList())
            {
                m = Dung(ct);
                Assert.True(KeoThang(ct, m, m.KienTruc.NhieuTang!.Buong.Single(x => x.Ma == b), GianTrong(m, "A")).ThanhCong);
            }
            m = Dung(ct); CatQuaThang(m);
            Assert.NotEqual(ngang.ToaDo, m.KienTruc.MatCat.Single(c => c.CatNgang).ToaDo);
        }

        [Fact]
        public void NhaMotTang_MatCatNgangQuaCuaCuon()
        {
            var ct = Nha50x90(); ct.KhoiNha.NhieuTang = null; ct.KhoiNha.CaoDoDinhCot = 8000;
            var m = Dung(ct); double x = m.KienTruc.MatCat.Single(c => c.CatNgang).ToaDo;
            Assert.Contains(m.KienTruc.Cua, c => c.LaCuaXe && c.Tuong!.Ngang && Math.Abs(c.Tam.X - x) < c.Rong / 2);
        }

        [Fact]
        public void KeoHaiThangSatNhau_CanhBao()
        {
            var ct = Nha50x90(); var m = Dung(ct);
            var buong = m.KienTruc.NhieuTang!.Buong.Where(x => !x.LaThangMay).ToList();
            Assert.DoesNotContain(DungMoHinh.Dung(ct).ThongBao, t => t.DuongDan.StartsWith("kienTruc.doiBuongThang"));
            var k = buong[1];
            var gan = DoiCuaXuong.CacO(m).Where(o => o.TheoX && Math.Abs(o.ToaDoTruc - (k.Y0 + k.Y1) / 2) < 8000 && !CoCuaXe(m, o) && !CoThang(m, o)).OrderBy(o => Math.Abs((o.A + o.B) / 2 - (k.X0 + k.X1) / 2)).First();
            var kq = KeoThang(ct, m, buong[0], gan);
            Assert.True(kq.ThanhCong, kq.ThongDiep); Assert.True(kq.CanChuY, kq.ThongDiep); Assert.Contains("Lưu ý", kq.ThongDiep);
        }

        [Fact]
        public void KeoHaiThangVeMotDau_VuotKhoangCachThoatNan_CanhBao()
        {
            var ct = Nha50x90(); ct.KhoiNha.ChiaBuoc!.ChieuDaiTong = 230000;
            ct.KhoiNha.NhieuTang!.LoiLenCao = new LoiLenCaoKhaiBao { DocXe = false, SoThangThoatNan = 2, HangNguyHiemChay = "C" };
            var kq = DungMoHinh.Dung(ct); Assert.True(kq.ThanhCong);
            Assert.DoesNotContain(kq.ThongBao, t => t.NoiDung.Contains("thêm thang thoát nạn"));
            KetQuaDoiCua? cuoi = null;
            foreach (int i in new[] { 0, 1 })
            {
                var m = Dung(ct); var b = m.KienTruc.NhieuTang!.Buong.Where(x => !x.LaThangMay).ElementAt(i);
                cuoi = KeoThang(ct, m, b, GianTrong(m, i == 0 ? m.LuoiTruc.TrucDocChinh.First().Ten : m.LuoiTruc.TrucDocChinh.Last().Ten));
                Assert.True(cuoi.ThanhCong, cuoi.ThongDiep);
            }
            var loi = DungMoHinh.Dung(ct); var nt = loi.MoHinh!.KienTruc.NhieuTang!;
            Assert.True(nt.KhoangCachThoatNan.Max(x => x.DoDuoc) > nt.KhoangCachGioiHan, $"{nt.KhoangCachThoatNan.Max(x => x.DoDuoc)} / {nt.KhoangCachGioiHan}");
            Assert.Contains(loi.ThongBao, t => t.MucDo == MucDo.CanhBao && t.NoiDung.Contains("khoảng cách thoát nạn lớn nhất"));
            Assert.True(cuoi!.CanChuY); Assert.Contains("thoát nạn", cuoi.ThongDiep);
        }

        [Fact]
        public void RutNganNha_GianDaChonKhongCon_BaoVaVeChoTuDong()
        {
            var ct = Nha50x90();
            ct.KienTruc = new KienTruc { DoiCuaDi = { new DoiCuaDiKhaiBao { Truc = "A", Thu = 1, SangTruc = "A", SangTuTruc = "9" } }, DoiBuongThang = { new DoiBuongThangKhaiBao { Ma = "TN1", SangTruc = "A", SangTuTruc = "9" } } };
            ct.KhoiNha.ChiaBuoc!.ChieuDaiTong = 50000;
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong);
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.doiCuaDi[0]");
            Assert.Contains(kq.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.doiBuongThang[0]");
            ct.KienTruc = null; var m = Dung(ct);
            Assert.Equal(m.KienTruc.NhieuTang!.Buong.Select(b => (b.X0, b.Y0)), kq.MoHinh!.KienTruc.NhieuTang!.Buong.Select(b => (b.X0, b.Y0)));
            Assert.Equal(CuaThoat(m).Count, CuaThoat(kq.MoHinh!).Count);
        }

        [Fact]
        public void KeoThangKhaiBao_DiTheoConTro_TrongNha()
        {
            foreach (var tep in Directory.GetFiles(TroGiup.ThuMucMau, "*.json"))
            {
                var ct = DocGhiMoHinh.DocTep(tep).CongTrinh!; var kq = DungMoHinh.Dung(ct); if (!kq.ThanhCong) continue;
                foreach (var v in DoiCuaXuong.CacVat(kq.MoHinh!, 1).Where(v => v.Vat is CauThangDinhVi))
                {
                    var p = new Diem2(v.Khung.X0 + 100, v.Khung.Y0 + 100);
                    var cho = DoiCuaXuong.XemCho(kq.MoHinh!, v, p, new Diem2(p.X + 1000, p.Y)); if (cho == null) continue;
                    var ban = LuuMo(ct); var mb = Dung(ban); var vb = DoiCuaXuong.CacVat(mb, 1).Single(x => x.Khung == v.Khung);
                    if (DoiCuaXuong.Doi(ban, mb, vb, cho).ThanhCong)
                        Assert.Contains(DoiCuaXuong.CacVat(Dung(ban), 1), x => x.Vat is CauThangDinhVi && Math.Abs(x.Khung.X0 - v.Khung.X0 - 1000) < 1);
                }
            }
        }
    }
}
