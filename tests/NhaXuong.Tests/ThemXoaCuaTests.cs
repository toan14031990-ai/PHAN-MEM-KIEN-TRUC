using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using Xunit;
using Xunit.Abstractions;

namespace NhaXuong.Tests
{
    /// <summary>Thêm, xóa, lấy lại, đổi loại cửa, số ô kính trên mặt bằng; quay lại từng bước.</summary>
    public class ThemXoaCuaTests
    {
        private readonly ITestOutputHelper _ra;
        public ThemXoaCuaTests(ITestOutputHelper ra) => _ra = ra;

        public static readonly object[][] CacNha = { new object[] { "" }, new object[] { "mau1_thep_1nhip_24x72.json" }, new object[] { "mau2_thep_2nhip_2x30x120.json" }, new object[] { "mau3_btct_18x54_van_phong.json" } };

        private static CongTrinh Nha(string tep) => tep == "" ? KeoCuaThangTests.Nha50x90() : DocGhiMoHinh.DocTep(System.IO.Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
        private static CongTrinh LuuMo(CongTrinh ct) => DocGhiMoHinh.DocChuoi(JsonTuyChon.Ghi(ct)).CongTrinh!;
        private static MoHinhDaDung Dung(CongTrinh ct)
        {
            var kq = DungMoHinh.Dung(ct);
            Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao.Select(t => t.ToString())));
            return kq.MoHinh!;
        }
        private static string Ten(CuaDinhVi c) => $"{c.Loai} {c.Ma} T{c.Tang} {c.ViTri} {c.Rong:0}x{c.Cao:0} [{c.KhoaRieng}|{c.Nguon}]";
        private static bool ChongNhau(CuaDinhVi a, CuaDinhVi b) => a != b && a.Tuong == b.Tuong && a.Tang == b.Tang && a.CaoDoBau < b.CaoDoBau + b.Cao - 1 && b.CaoDoBau < a.CaoDoBau + a.Cao - 1 && Math.Abs(a.T - b.T) < (a.Rong + b.Rong) / 2 - 1;

        [Theory]
        [MemberData(nameof(CacNha))]
        public void MoiCuaTrenTuong_DeuCoKhoa_DeuBamDuoc_KhongTrung(string tep)
        {
            var m = Dung(Nha(tep));
            Assert.All(m.KienTruc.Cua.Where(c => c.Tuong != null), c => Assert.True(DoiCuaXuong.XoaDuoc(c), Ten(c)));
            var khoa = m.KienTruc.Cua.Where(c => c.KhoaRieng != "" && !c.LaLoiVao).Select(c => c.KhoaRieng).ToList();
            Assert.Equal(khoa.Count, khoa.Distinct().Count());
            foreach (int t in m.KienTruc.Cua.Where(c => c.Tuong != null).Select(c => c.Tang).Distinct())
            {
                var bam = DoiCuaXuong.CacCuaChiBam(m, t).Concat(DoiCuaXuong.CacVat(m, t)).Concat(DoiCuaXuong.CacCuaConLai(m, t)).Select(v => v.Vat).OfType<CuaDinhVi>().ToList();
                Assert.Equal(bam.Count, bam.Distinct().Count());
                Assert.All(m.KienTruc.Cua.Where(c => c.Tang == t && c.Tuong != null), c => Assert.Contains(c, bam));
            }
        }

        [Theory]
        [MemberData(nameof(CacNha))]
        public void Xoa_TungCua_MatDung1Cua_LayLaiNhuCu(string tep)
        {
            var goc = Dung(Nha(tep)); var ten = goc.KienTruc.Cua.Select(Ten).ToList();
            foreach (var c in goc.KienTruc.Cua.Where(c => c.Tuong != null && !c.LaLoiVao).GroupBy(c => (c.Loai, c.Nguon, c.Tang)).Select(g => g.First()))
            {
                var ct = Nha(tep);
                var kq = DoiCuaXuong.Xoa(ct, goc, new[] { c }); Assert.True(kq.ThanhCong, Ten(c) + kq.ThongDiep);
                var m = Dung(LuuMo(ct));
                Assert.Equal(goc.KienTruc.Cua.Count - 1, m.KienTruc.Cua.Count);
                Assert.DoesNotContain(m.KienTruc.Cua, x => x.Tang == c.Tang && x.Loai == c.Loai && (x.Tam - c.Tam).DoDai < 1 && Math.Abs(x.CaoDoBau - c.CaoDoBau) < 1);
                Assert.Single(m.KienTruc.CuaDaXoa);
                Assert.Equal(goc.KienTruc.ThongKeCua.Sum(n => n.SoLuong) - 1, m.KienTruc.ThongKeCua.Sum(n => n.SoLuong));
                kq = DoiCuaXuong.LayLai(ct, m.KienTruc.CuaDaXoa); Assert.True(kq.ThanhCong, kq.ThongDiep);
                Assert.Equal(ten, Dung(ct).KienTruc.Cua.Select(Ten));
            }
        }

        [Fact]
        public void XoaCua_DoiSoKhac_KhongHienLai()
        {
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            var so = m.KienTruc.Cua.First(c => c.TuDong && c.Loai == LoaiCua.CuaSo); var di = m.KienTruc.Cua.First(c => c.Khoa != "" && c.LaCuaDi);
            Assert.True(DoiCuaXuong.Xoa(ct, m, new[] { so, di }).ThanhCong);
            ct.KhoiNha.CaoDoDinhCot += 500;
            m = Dung(LuuMo(ct));
            Assert.DoesNotContain(m.KienTruc.Cua, c => c.KhoaRieng == so.KhoaRieng || c.KhoaRieng == di.KhoaRieng);
            Assert.Equal(2, m.KienTruc.CuaDaXoa.Count);
        }

        [Fact]
        public void XoaHetCuaDi_CanhBaoThoatNan_ConDoToiKhiLayLai()
        {
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            var di = m.KienTruc.Cua.Where(c => c.LaCuaDi && c.Tuong!.Loai == LoaiTuong.BaoChe).ToList();
            var kq = DoiCuaXuong.Xoa(ct, m, di); Assert.True(kq.ThanhCong, kq.ThongDiep);
            _ra.WriteLine(kq.ThongDiep);
            Assert.True(kq.CanChuY); Assert.Contains("hoát nạn", kq.ThongDiep);
            var d = DungMoHinh.Dung(ct);
            foreach (var t in d.ThongBao.Where(t => t.DuongDan.StartsWith("kienTruc.xoaCua"))) _ra.WriteLine(t.ToString());
            Assert.Contains(d.ThongBao, t => t.MucDo == MucDo.CanhBao && t.DuongDan == "kienTruc.xoaCua.thoatNan");
            Assert.True(DoiCuaXuong.LayLai(ct, d.MoHinh!.KienTruc.CuaDaXoa).ThanhCong);
            Assert.DoesNotContain(DungMoHinh.Dung(ct).ThongBao, t => t.DuongDan.StartsWith("kienTruc.xoaCua"));
        }

        [Theory]
        [MemberData(nameof(CacNha))]
        public void Them_MoiLoai_DocCacTuong_KhongChong_KhongCatCot(string tep)
        {
            var goc = Dung(Nha(tep)); var dem = new Dictionary<LoaiCua, int>(); var lyDo = new HashSet<string>();
            var tuong = goc.KienTruc.Tuong.Where(w => !w.LaHopKyThuat).GroupBy(w => (w.Loai, w.Truc, w.TangTu)).Select(g => g.OrderByDescending(w => w.ChieuDai).First()).Take(14).ToList();
            foreach (var loai in DoiCuaXuong.CacLoaiCua)
                foreach (var w in tuong)
                    foreach (double f in new[] { 0.13, 0.5 })
                    {
                        var ct = Nha(tep); string truoc = JsonTuyChon.Ghi(ct); var p = w.Dau + w.Huong * (w.ChieuDai * f);
                        var kq = DoiCuaXuong.ThemCua(ct, goc, w.TangTu, loai, p, 1500);
                        if (!kq.ThanhCong) { Assert.Equal(truoc, JsonTuyChon.Ghi(ct)); lyDo.Add(kq.ThongDiep); continue; }
                        dem[loai] = dem.TryGetValue(loai, out int n) ? n + 1 : 1;
                        var m = Dung(LuuMo(ct)); var c = m.KienTruc.Cua.Single(DoiCuaXuong.LaCuaThem);
                        Assert.Equal(loai, c.Loai); Assert.False(string.IsNullOrEmpty(c.Ma));
                        var chong = m.KienTruc.Cua.FirstOrDefault(x => ChongNhau(x, c)); Assert.True(chong == null, Ten(c) + " chồng " + (chong == null ? "" : Ten(chong)));
                        foreach (var k in m.Cot.Where(k => Math.Abs(c.Tuong!.KhoangCachPhapTuyen(new Diem2(k.X, k.Y))) < c.Tuong.Day / 2 + 50))
                            Assert.True(Math.Abs(c.Tuong!.ThamSo(new Diem2(k.X, k.Y)) - c.T) >= c.Rong / 2, Ten(c) + " vướng cột " + k.ViTri);
                    }
            foreach (var kv in dem) _ra.WriteLine($"{kv.Key}: {kv.Value}");
            foreach (var l in lyDo.Take(25)) _ra.WriteLine(l);
            Assert.Equal(DoiCuaXuong.CacLoaiCua.Length, dem.Count);
        }

        [Theory]
        [MemberData(nameof(CacNha))]
        public void DoiLoai_QuaMoiLoai_RoiTraVeCuaGoc(string tep)
        {
            var goc = Dung(Nha(tep)); int duoc = 0, tong = 0;
            foreach (var c0 in goc.KienTruc.Cua.Where(DoiCuaXuong.DoiLoaiDuoc).GroupBy(c => (c.Loai, c.Nguon, c.Tang, c.Tuong!.Loai)).Select(g => g.First()).Take(tep == "" ? 8 : 99))
            {
                var ct = Nha(tep); var m = Dung(ct); var c = m.KienTruc.Cua.Single(x => Ten(x) == Ten(c0) && (x.Tam - c0.Tam).DoDai < 1);
                foreach (var loai in DoiCuaXuong.CacLoaiCua.Concat(new[] { c0.Loai }))
                {
                    if (loai == c.Loai) continue;
                    tong++; string truoc = JsonTuyChon.Ghi(ct); int soDi = m.KienTruc.Cua.Count;
                    var kq = DoiCuaXuong.DoiLoai(ct, m, c, loai);
                    if (!kq.ThanhCong) { Assert.Equal(truoc, JsonTuyChon.Ghi(ct)); if (tong % 5 == 0) _ra.WriteLine(kq.ThongDiep); continue; }
                    duoc++;
                    m = Dung(LuuMo(ct));
                    var moi = m.KienTruc.Cua.Where(x => x.Tang == c.Tang && x.Loai == loai && (x.Tam - c.Tam).DoDai < 3800 && (DoiCuaXuong.LaCuaThem(x) || ct.KienTruc!.ThemCua.Count == 0)).OrderBy(x => (x.Tam - c.Tam).DoDai).FirstOrDefault();
                    Assert.True(moi != null, $"{Ten(c)} -> {loai}: {kq.ThongDiep}");
                    var chong = m.KienTruc.Cua.FirstOrDefault(x => ChongNhau(x, moi!)); Assert.True(chong == null, Ten(moi!) + " chồng " + (chong == null ? "" : Ten(chong)));
                    c = moi!;
                }
                if (DoiCuaXuong.DangThayCua(ct, c))
                {
                    Assert.True(DoiCuaXuong.TraVeCuaGoc(ct, c).ThanhCong);
                    m = Dung(ct); Assert.Contains(m.KienTruc.Cua, x => x.Loai == c0.Loai && (x.Tam - c0.Tam).DoDai < 1);
                }
            }
            _ra.WriteLine($"{duoc}/{tong}"); Assert.True(duoc > tong / 2);
        }

        [Fact]
        public void CuaThem_Keo_DoiCo_XoaRoiLayLai()
        {
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            var w = m.KienTruc.Tuong.First(x => x.Loai == LoaiTuong.BaoChe && x.Ngang);
            var kq = Enumerable.Range(1, 18).Select(i => DoiCuaXuong.ThemCua(ct, m, 1, LoaiCua.CuaDi1Canh, w.Dau + w.Huong * (i * 4000 - 1000), 1500)).First(k => k.ThanhCong);
            m = Dung(ct); var c = m.KienTruc.Cua.Single(DoiCuaXuong.LaCuaThem); var tam = c.Tam;
            var v = DoiCuaXuong.CacCuaConLai(m, 1).Concat(DoiCuaXuong.CacVat(m, 1)).Concat(DoiCuaXuong.CacCuaChiBam(m, 1)).Single(x => ReferenceEquals(x.Vat, c));
            bool doi = false;
            for (int i = 1; i < 15 && !doi; i++)
                if (DoiCuaXuong.XemCho(m, v, c.Tam, c.Tam + w.Huong * (i * 1300)) is { } cho) { kq = DoiCuaXuong.Doi(ct, m, v, cho); Assert.True(kq.ThanhCong, kq.ThongDiep); doi = true; }
            Assert.True(doi); m = Dung(ct); c = m.KienTruc.Cua.Single(DoiCuaXuong.LaCuaThem); Assert.True((c.Tam - tam).DoDai > 500);
            kq = DoiCuaXuong.DoiKichThuoc(ct, m, c, 1000, 2100); Assert.True(kq.ThanhCong, kq.ThongDiep);
            m = Dung(ct); c = m.KienTruc.Cua.Single(DoiCuaXuong.LaCuaThem); Assert.Equal((1000.0, 2100.0), (c.Rong, c.Cao));
            Assert.True(DoiCuaXuong.Xoa(ct, m, new[] { c }).ThanhCong);
            m = Dung(LuuMo(ct)); Assert.DoesNotContain(m.KienTruc.Cua, DoiCuaXuong.LaCuaThem);
            Assert.True(DoiCuaXuong.LayLai(ct, m.KienTruc.CuaDaXoa).ThanhCong);
            Assert.Contains(Dung(ct).KienTruc.Cua, x => (x.Tam - c.Tam).DoDai < 1 && DoiCuaXuong.LaCuaThem(x));
        }

        [Fact]
        public void SoO_TungCua_VaCaNha_VaoBanVeVaThongKe()
        {
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            Assert.All(m.KienTruc.Cua, c => Assert.Null(c.SoO));
            var s = m.KienTruc.Cua.First(DoiCuaXuong.ChonSoODuoc);
            var kq = DoiCuaXuong.DoiSoO(ct, s, SoOKinh.BonO); Assert.True(kq.ThanhCong, kq.ThongDiep);
            m = Dung(LuuMo(ct)); Assert.Equal(SoOKinh.BonO, Assert.Single(m.KienTruc.Cua, c => c.SoO != null).SoO);
            Assert.Contains(BangThongKeCua.Dong(m.KienTruc), d => d[1] == "Cửa sổ 4 ô" && d[4] == "1");
            foreach (var so in new[] { SoOKinh.HaiO, SoOKinh.BaO, SoOKinh.BonO })
            {
                kq = DoiCuaXuong.DoiSoOCaNha(ct, so); Assert.True(kq.ThanhCong, kq.ThongDiep);
                m = Dung(LuuMo(ct)); Assert.All(m.KienTruc.Cua.Where(DoiCuaXuong.ChonSoODuoc).Where(c => !c.LaLoiVaoTrenCao), c => Assert.Equal(so, c.SoO));
                var n = m.KienTruc.ThongKeCua.First(x => x.SoO == so);
                var khoi = Enumerable.Range(0, m.KienTruc.MatDung.Count).SelectMany(i => new MatDung(m, ChuanBanVe.MacDinh(), new TuyChonMatBang { KhungNhin = true }, i, "").Tao().Khoi).First(k => k.Key == "NX_CUADUNG_" + ThuVienCua.TenKhoi(n.Ma).Substring(7)).Value;
                Assert.Equal((int)so, khoi.ThucThe.OfType<DaTuyen>().Count(d => d.Lop == "KT-MD-CUA-CT" && d.Kin));
                Assert.Contains(ThuVienCua.MacDinh().TaoKhoi(n, 5000).ThucThe, t => t is DaTuyen);
            }
            Assert.True(DoiCuaXuong.DoiSoOCaNha(ct, null).ThanhCong);
            Assert.All(Dung(ct).KienTruc.Cua, c => Assert.Null(c.SoO));
        }

        [Fact]
        public void DoiCoCuaSo_CaBau_GiuDungSo()
        {
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            var s = m.KienTruc.Cua.First(c => c.TuDong && c.Loai == LoaiCua.CuaSo && c.Tuong!.Loai == LoaiTuong.BaoChe && c.CaoDoBau < 1500);
            var kq = DoiCuaXuong.DoiCoCuaSo(ct, m, s, 1200, 900, 1300); Assert.True(kq.ThanhCong, kq.ThongDiep);
            var c = Dung(LuuMo(ct)).KienTruc.Cua.Single(DoiCuaXuong.LaCuaThem);
            Assert.Equal((1200.0, 900.0, 1300.0), (c.Rong, c.Cao, c.CaoDoBau)); Assert.True((c.Tam - s.Tam).DoDai < 1);
            string truoc = JsonTuyChon.Ghi(ct);
            Assert.False(DoiCuaXuong.DoiCoCuaSo(ct, m, s, 11000, 900, 1300).ThanhCong); Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
        }

        /// <summary>Ô chớp trên mặt đứng: chỗ bấm khớp hình vẽ, đổi cỡ và xóa vào mặt đứng, thống kê; ô đã xóa vẫn có chỗ bấm để lấy lại.</summary>
        [Fact]
        public void OChopTrenMatDung_BamDuoc_DoiCo_Xoa_LayLai()
        {
            static List<ToBanVe> MatDungCua(MoHinhDaDung m) => Enumerable.Range(0, m.KienTruc.MatDung.Count).Select(i => new MatDung(m, ChuanBanVe.MacDinh(), new TuyChonMatBang { KhungNhin = true }, i, "").Tao()).ToList();
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct); var tos = MatDungCua(m);
            foreach (var to in tos)
            {
                var chen = to.ThucThe.OfType<ChenKhoi>().Where(k => k.TenKhoi.StartsWith("NX_CUADUNG_")).ToList();
                Assert.Equal(chen.Count, to.CuaMatDung.Count);
                Assert.All(chen, k => Assert.Contains(to.CuaMatDung, c => ReferenceEquals(c.Cua, k.DoiTuong) && Math.Abs(c.X0 - k.ViTri.X) < 1 && Math.Abs(c.Y0 - k.ViTri.Y) < 1));
            }
            Assert.All(m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.Louver && c.Tuong!.Loai == LoaiTuong.BaoChe), c => Assert.Contains(tos, t => t.CuaMatDung.Any(q => q.Cua == c)));
            var lv = tos.SelectMany(t => t.CuaMatDung).First(c => c.Cua.Loai == LoaiCua.Louver).Cua;
            var kq = DoiCuaXuong.DoiCoCuaSo(ct, m, lv, lv.Rong - 400, lv.Cao + 200, lv.CaoDoBau - 200); Assert.True(kq.ThanhCong, kq.ThongDiep);
            m = Dung(LuuMo(ct)); var o = MatDungCua(m).SelectMany(t => t.CuaMatDung).Single(c => DoiCuaXuong.LaCuaThem(c.Cua));
            Assert.Equal((lv.Rong - 400, lv.Cao + 200), (Math.Round(o.X1 - o.X0), Math.Round(o.Y1 - o.Y0)));
            kq = DoiCuaXuong.Xoa(ct, m, new[] { o.Cua }); Assert.True(kq.ThanhCong, kq.ThongDiep);
            m = Dung(LuuMo(ct)); var xoa = MatDungCua(m).SelectMany(t => t.CuaMatDung).Single(c => c.DaXoa);
            Assert.Equal((Math.Round(o.X0), Math.Round(o.Y0)), (Math.Round(xoa.X0), Math.Round(xoa.Y0)));
            Assert.True(DoiCuaXuong.LayLai(ct, new[] { xoa.Cua }).ThanhCong);
            // Cả nhóm cùng mã trong một lần.
            var nhom = DoiCuaXuong.CungMa(m, m.KienTruc.Cua.First(c => c.TuDong && c.Loai == LoaiCua.Louver && DoiCuaXuong.CungMa(m, c).Count > 5));
            kq = DoiCuaXuong.DoiCoCuaSo(ct, m, nhom, 2200, 900, nhom[0].CaoDoBau); Assert.True(kq.ThanhCong, kq.ThongDiep);
            Assert.Equal(nhom.Count, Dung(LuuMo(ct)).KienTruc.Cua.Count(c => c.Loai == LoaiCua.Louver && c.Rong == 2200 && c.Cao == 900));
            string truoc = JsonTuyChon.Ghi(ct); m = Dung(ct); nhom = DoiCuaXuong.CungMa(m, m.KienTruc.Cua.First(c => c.Rong == 2200));
            Assert.False(DoiCuaXuong.DoiCoCuaSo(ct, m, nhom, 11000, 900, nhom[0].CaoDoBau).ThanhCong); Assert.Equal(truoc, JsonTuyChon.Ghi(ct));
        }

        [Fact]
        public void ThemCuaCuon_DungChoCuaSo_NoiRoSoODaBo()
        {
            var ct = Nha("mau1_thep_1nhip_24x72.json"); var m = Dung(ct);
            var lv = m.KienTruc.Cua.First(c => c.Loai == LoaiCua.Louver && c.Tuong!.Ngang && m.KienTruc.Cua.Any(x => x.Loai == LoaiCua.CuaSo && x.Tuong == c.Tuong && Math.Abs(x.T - c.T) < 1));
            int Dem(LoaiCua l) => Dung(ct).KienTruc.Cua.Count(c => c.Loai == l);
            int so = Dem(LoaiCua.CuaSo), chop = Dem(LoaiCua.Louver);
            var kq = DoiCuaXuong.ThemCua(ct, m, 1, LoaiCua.CuaCuon, lv.Tam, 1500); Assert.True(kq.ThanhCong, kq.ThongDiep);
            so -= Dem(LoaiCua.CuaSo); chop -= Dem(LoaiCua.Louver); Assert.True(so > 0 && chop > 0);
            Assert.True(kq.CanChuY); Assert.Contains($"Đã bỏ {so} cửa sổ và {chop} ô chớp nằm đúng chỗ này, Ctrl+Z để quay lại.", kq.ThongDiep);
        }

        /// <summary>Nhà 18 × 48 m, hai tầng cao 7 m, bước 8 m, tường panel.</summary>
        private static CongTrinh Nha18x48HaiTang()
        {
            return DocGhiMoHinh.DocChuoi("""
                {"schemaVersion":"1.6","thongTin":{"ten":"Thử"},"khoiNha":{"nhip":[17560],"chiaBuoc":{"chieuDaiTong":48000,"buocMongMuon":8000},
                 "baoChe":{"mepNgoaiDenTruc":220,"tinhPhuBi":true},"caoDoDinhCot":14000,"doDocMai":10,"nhieuTang":{"soTang":2,"chieuCaoTang":[7000,7000]}}}
                """).CongTrinh!;
        }

        private static bool DeNhau(CuaDinhVi a, CuaDinhVi b) => a != b && a.Tuong == b.Tuong && a.Tang == b.Tang && Math.Abs(a.T - b.T) < (a.Rong + b.Rong) / 2 && a.CaoDoBau < b.CaoDoBau + b.Cao && b.CaoDoBau < a.CaoDoBau + a.Cao;

        [Fact]
        public void NhaHaiTang_TuCoLouverTrenCuaSoDocNha_XoaDuoc_QuayLaiDuoc()
        {
            var ct = Nha18x48HaiTang(); var m = Dung(ct);
            foreach (int t in new[] { 1, 2 })
            {
                var so = m.KienTruc.Cua.Where(c => c.Tang == t && c.Loai == LoaiCua.CuaSo && c.Tuong is { Loai: LoaiTuong.BaoChe, Ngang: true }).ToList();
                var lv = m.KienTruc.Cua.Where(c => c.Tang == t && c.Loai == LoaiCua.Louver && c.Tuong!.Ngang).ToList();
                Assert.True(so.Count >= 4);
                Assert.NotEmpty(lv);
                Assert.All(lv, l => Assert.Contains(so, c => c.Tuong == l.Tuong && Math.Abs(c.T - l.T) < 1 && l.CaoDoBau >= c.CaoDoBau + c.Cao + 550));
                Assert.All(lv, l => Assert.DoesNotContain(m.KienTruc.Cua, c => DeNhau(l, c)));
            }
            var bo = m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.Louver && c.Tuong!.Ngang).ToList();
            Assert.True(DoiCuaXuong.Xoa(ct, m, bo).ThanhCong);
            var xoa = Dung(LuuMo(ct));
            Assert.DoesNotContain(xoa.KienTruc.Cua, c => c.Loai == LoaiCua.Louver && c.Tuong!.Ngang);
            Assert.True(DoiCuaXuong.LayLai(ct, xoa.KienTruc.CuaDaXoa).ThanhCong);
            Assert.Equal(m.KienTruc.Cua.Count, Dung(ct).KienTruc.Cua.Count);
        }

        [Fact]
        public void PhuongAnCu_CuaSoDaKeoCaoLenChoLouver_LouverNhuong()
        {
            var ct = Nha18x48HaiTang(); var m = Dung(ct);
            var lv = m.KienTruc.Cua.First(c => c.Loai == LoaiCua.Louver && c.Tuong!.Ngang && c.Tang == 1);
            var so = m.KienTruc.Cua.Single(c => c.Loai == LoaiCua.CuaSo && c.Tuong == lv.Tuong && c.Tang == 1 && Math.Abs(c.T - lv.T) < 1);
            Assert.True(DoiCuaXuong.DoiCoCuaSo(ct, m, so, so.Rong - 200, so.Cao, so.CaoDoBau).ThanhCong);
            ct.KienTruc!.ThemCua.Single().Cao = 4000; // tệp lưu từ bản trước, khi chưa có louver theo tầng
            var moi = Dung(LuuMo(ct));
            Assert.DoesNotContain(moi.KienTruc.Cua, a => moi.KienTruc.Cua.Any(b => DeNhau(a, b)));
            Assert.DoesNotContain(moi.KienTruc.Cua, c => c.KhoaRieng == lv.KhoaRieng);
        }

        [Fact]
        public void ThemLouver_BamTrungCuaSo_NamPhiaTrenThangTimCua()
        {
            var ct = Nha18x48HaiTang(); var m = Dung(ct);
            Assert.True(DoiCuaXuong.Xoa(ct, m, m.KienTruc.Cua.Where(c => c.Loai == LoaiCua.Louver).ToList()).ThanhCong);
            m = Dung(ct);
            foreach (int t in new[] { 1, 2 })
                foreach (var so in m.KienTruc.Cua.Where(c => c.Tang == t && c.Loai == LoaiCua.CuaSo && c.Tuong is { Loai: LoaiTuong.BaoChe, Ngang: true }).ToList())
                {
                    var thu = LuuMo(ct); int cu = m.KienTruc.Cua.Count;
                    var kq = DoiCuaXuong.ThemCua(thu, m, t, LoaiCua.Louver, so.Tam + so.Huong * 400, 1500);
                    Assert.True(kq.ThanhCong, kq.ThongDiep);
                    var k = Dung(LuuMo(thu)); var l = k.KienTruc.Cua.Single(c => c.Loai == LoaiCua.Louver);
                    Assert.Equal(cu + 1, k.KienTruc.Cua.Count);
                    Assert.Equal(800, l.Cao);
                    Assert.True(l.CaoDoBau >= so.CaoDoBau + so.Cao + 100 && Math.Abs((l.Tam - so.Tam).DoDai) <= 500, $"{so.ViTri}: bậu {l.CaoDoBau}");
                    Assert.DoesNotContain(k.KienTruc.Cua, c => DeNhau(l, c));
                }
        }

        [Fact]
        public void QuayLai_LamLai_TungBuoc()
        {
            var pa = new PhuongAnNhap(); string j0 = pa.Json(); Assert.False(pa.CoQuayLai);
            var m = pa.KiemTra().MoHinh!;
            Assert.True(DoiCuaXuong.Xoa(pa.CongTrinh, m, new[] { m.KienTruc.Cua.First(c => c.LaCuaDi) }).ThanhCong); pa.DanhDauDaSua(); string j1 = pa.Json();
            object o = new(); pa.KhoaGop = () => o; // gõ hai phím trong cùng một ô là một bước
            pa.CongTrinh.KhoiNha.CaoDoDinhCot = 7000; pa.DanhDauDaSua(); pa.CongTrinh.KhoiNha.CaoDoDinhCot = 7600; pa.DanhDauDaSua(); string j2 = pa.Json();
            pa.KhoaGop = null; pa.DanhDauDaSua(); // không đổi gì: không thành bước
            Assert.True(pa.QuayLai()); Assert.Equal(j1, pa.Json()); Assert.True(pa.DaSua);
            Assert.True(pa.QuayLai()); Assert.Equal(j0, pa.Json()); Assert.False(pa.DaSua); Assert.False(pa.QuayLai());
            Assert.True(pa.LamLai()); Assert.True(pa.LamLai()); Assert.Equal(j2, pa.Json()); Assert.False(pa.LamLai());
            Assert.True(pa.QuayLai()); pa.CongTrinh.KhoiNha.CaoDoDinhCot = 8000; pa.DanhDauDaSua(); Assert.False(pa.CoLamLai);
            string j3 = pa.Json(); pa.NapMau(pa.ThuVien.Mau.Last().Ma); Assert.True(pa.QuayLai()); Assert.Equal(j3, pa.Json());
            pa.TaoMoi(); Assert.False(pa.CoQuayLai);
        }
    }
}
