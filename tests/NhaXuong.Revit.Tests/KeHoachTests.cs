using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit.Tests
{
    public static class Mau
    {
        public static string ThuMuc => Path.Combine(AppContext.BaseDirectory, "mau");

        public static readonly string[] Ten =
        {
            "mau1_thep_1nhip_24x72", "mau2_thep_2nhip_2x30x120", "mau3_btct_18x54_van_phong",
        };

        /// <summary>Mô hình đã thiết kế (mốc 8, tiết diện tính toán) nếu có, kèm mô hình gốc.</summary>
        public static string Tep(string ten, bool daThietKe) => daThietKe
            ? Path.Combine(ThuMuc, "da_thiet_ke", ten + "_KC_A1_DA-THIET-KE.json")
            : Path.Combine(ThuMuc, ten + ".json");

        private static readonly Dictionary<string, MoHinhDaDung> _cache = new();

        public static MoHinhDaDung Dung(string ten, bool daThietKe = true)
        {
            string tep = Tep(ten, daThietKe);
            lock (_cache)
            {
                if (_cache.TryGetValue(tep, out var m)) return m;
                var ct = DocGhiMoHinh.DocTep(tep).CongTrinh!;
                var kq = DungMoHinh.Dung(ct);
                Assert.True(kq.ThanhCong, string.Join("\n", kq.ThongBao));
                return _cache[tep] = kq.MoHinh!;
            }
        }

        public static MoHinh3D M3(string ten, bool daThietKe = true) => DungMoHinh3D.Dung(Dung(ten, daThietKe));

        public static KeHoachRevit KeHoach(string ten, bool daThietKe = true, TuyChonKeHoach? tc = null) =>
            LapKeHoach.Lap(Dung(ten, daThietKe), tc, Path.GetFileName(Tep(ten, daThietKe)));

        public static IEnumerable<object[]> TatCa() =>
            Ten.SelectMany(t => new[] { new object[] { t, true }, new object[] { t, false } });
    }

    public class KeHoachTests
    {
        public static IEnumerable<object[]> TatCa() => Mau.TatCa();

        /// <summary>Có nóc gió: tự kiểm tra vẫn đạt, mái chính chừa họng, mọi thanh nóc gió có trong kế hoạch.</summary>
        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void NocGio_CoTrongKeHoach(string ten)
        {
            var ct = DocGhiMoHinh.DocTep(Mau.Tep(ten, false)).CongTrinh!;
            ct.KhoiNha.CuaTroi = true;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var k = LapKeHoach.Lap(m);
            Assert.True(k.KiemTra.All(x => x.Dat), string.Join("\n", k.KiemTra.Where(x => !x.Dat)));
            Assert.Contains(k.KiemTra, x => x.NoiDung.Contains("họng nóc gió"));
            Assert.Equal(6 * m.KetCau.NocGio.Sum(n => n.X.Count), k.Thanh.Count(t => t.Nhom == "KC-NOC-GIO"));
            Assert.Equal(2, k.Mai.Count(x => x.Nhom == "KT-NOC-GIO"));
        }

        /// <summary>Cột vát: đoạn vát thành 4 đoạn tiết diện tăng dần nối liền nhau, tự kiểm tra vẫn đạt.</summary>
        [Fact]
        public void CotVat_ChiaDoanTangDan_TuKiemTraDat()
        {
            var ct = DocGhiMoHinh.DocTep(Mau.Tep("mau1_thep_1nhip_24x72", false)).CongTrinh!;
            ct.CauTruc.Clear();
            ct.KhoiNha.KieuCotThep = NhaXuong.Core.MoHinh.KieuCotThep.Vat;
            ct.KetCau!.CotBien = new NhaXuong.Core.MoHinh.TietDienIKhaiBao { H = 650, B = 300, Tw = 6, Tf = 12 };
            ct.KetCau.CotBienHChan = 300;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var k = LapKeHoach.Lap(m);
            Assert.True(k.KiemTra.All(x => x.Dat), string.Join("\n", k.KiemTra.Where(x => !x.Dat)));
            int soCot = m.KetCau.Cot.Count(c => c.TietDienChan != null);
            Assert.True(soCot > 0);
            foreach (var hau in new[] { "/VAT2", "/VAT3", "/VAT4", "/DAU" })
                Assert.Equal(soCot, k.Cot.Count(c => c.Ma.EndsWith(hau)));
        }

        /// <summary>Nhà nhiều tầng: đoạn dưới một cột đều, tầng trên cùng 4 đoạn vát và đoạn đầu.</summary>
        [Fact]
        public void CotVat_NhieuTang_ChiVatTangTrenCung_TuKiemTraDat()
        {
            var ct = DocGhiMoHinh.DocTep(Mau.Tep("mau4_thep_3tang_70x180", false)).CongTrinh!;
            ct.KhoiNha.KieuCotThep = NhaXuong.Core.MoHinh.KieuCotThep.Vat;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var k = LapKeHoach.Lap(m);
            Assert.True(k.KiemTra.All(x => x.Dat), string.Join("\n", k.KiemTra.Where(x => !x.Dat)));
            int soCot = m.KetCau.Cot.Count(c => c.ChiVatTangTren);
            Assert.True(soCot > 0);
            foreach (var hau in new[] { "/VAT", "/VAT/VAT2", "/VAT/VAT4", "/DAU" }) Assert.Equal(soCot, k.Cot.Count(c => c.Ma.EndsWith(hau) && !(hau == "/VAT" && c.Ma.EndsWith("/VAT/VAT"))));
        }

        [Theory]
        [MemberData(nameof(TatCa))]
        public void TuKiemTra_DatHet(string ten, bool daThietKe)
        {
            var k = Mau.KeHoach(ten, daThietKe);
            var sai = k.KiemTra.Where(x => !x.Dat).ToList();
            Assert.True(sai.Count == 0, string.Join("\n", sai));
            Assert.True(k.KiemTra.Count >= 14);
        }

        [Theory]
        [MemberData(nameof(TatCa))]
        public void Truc_TrungLuoiTruc(string ten, bool daThietKe)
        {
            var m = Mau.Dung(ten, daThietKe);
            var k = Mau.KeHoach(ten, daThietKe);
            foreach (var t in m.LuoiTruc.TrucNgang)
            {
                var r = k.Truc.Single(x => x.Ten == t.Ten);
                Assert.True(r.Ngang);
                Assert.Equal(t.ToaDo, r.X0, 3); Assert.Equal(t.ToaDo, r.X1, 3);
                Assert.True(r.Y0 < m.LuoiTruc.TrucDoc.Min(x => x.ToaDo) && r.Y1 > m.LuoiTruc.TrucDoc.Max(x => x.ToaDo));
            }
            foreach (var t in m.LuoiTruc.TrucDoc)
            {
                var r = k.Truc.Single(x => x.Ten == t.Ten);
                Assert.False(r.Ngang);
                Assert.Equal(t.ToaDo, r.Y0, 3); Assert.Equal(t.ToaDo, r.Y1, 3);
            }
        }

        [Fact]
        public void CaoDo_TrungTangIfc()
        {
            var k = Mau.KeHoach("mau1_thep_1nhip_24x72");
            var m3 = Mau.M3("mau1_thep_1nhip_24x72");
            Assert.Equal(m3.CaoDo.OrderBy(c => c.Z).Select(c => c.Ten), k.CaoDo.Select(c => c.Ten));
            Assert.Contains(k.CaoDo, c => c.Ten == "TẦNG 1 – NỀN ±0.000" && c.Z == 0);
            Assert.Contains(k.CaoDo, c => c.Ten == "ĐỈNH CỘT +8.000");
            var k3 = Mau.KeHoach("mau3_btct_18x54_van_phong");
            Assert.Contains(k3.CaoDo, c => c.Ten == "TẦNG 2 VĂN PHÒNG +3.600" && c.Z == 3600);
        }

        [Fact]
        public void MucDuoi_MucTren()
        {
            var ds = new List<MucCaoDo> { new() { Ten = "A", Z = -1500 }, new() { Ten = "B", Z = 0 }, new() { Ten = "C", Z = 8000 } };
            Assert.Equal("B", LapKeHoach.MucDuoi(ds, 5000));
            Assert.Equal("B", LapKeHoach.MucDuoi(ds, 0));
            Assert.Equal("A", LapKeHoach.MucDuoi(ds, -3000));
            Assert.Equal("C", LapKeHoach.MucTren(ds, 7744));
            Assert.Equal("C", LapKeHoach.MucTren(ds, 9000));
            Assert.Equal("B", LapKeHoach.MucTren(ds, -250));
        }

        [Fact]
        public void Cot_DungViTri_GocXoay_CaoDo()
        {
            var m = Mau.Dung("mau1_thep_1nhip_24x72");
            var m3 = Mau.M3("mau1_thep_1nhip_24x72");
            var k = Mau.KeHoach("mau1_thep_1nhip_24x72");
            var cot3 = m3.Loai<Thanh3D>().Where(t => t.Nhom is NhomPhanTu.Cot or NhomPhanTu.CotHoi).ToList();
            Assert.Equal(m.KetCau.Cot.Count, cot3.Count);
            foreach (var c in cot3)
            {
                var r = k.Cot.Single(x => x.Ma == c.Ma);
                Assert.Equal(c.Dau.X, r.X, 2); Assert.Equal(c.Dau.Y, r.Y, 2);
                Assert.Equal(c.Dau.Z, r.ZChan, 2); Assert.Equal(c.Cuoi.Z, r.ZDinh, 2);
                // Cột biên chữ I: h theo phương ngang nhà (góc 0); cột hồi đặt quay h theo dọc nhà (90°).
                Assert.Equal(c.Nhom == NhomPhanTu.CotHoi ? 90 : 0, r.GocXoay);
                Assert.Equal("NX " + c.TdDau.Ten, k.Loai.Single(l => l.Ma == r.Loai).TenLoai);
            }
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void Keo_TrungMoHinh3D_NachDatTheoMatTren(string ten)
        {
            var m3 = Mau.M3(ten);
            var k = Mau.KeHoach(ten);
            var keo = m3.Loai<Thanh3D>().Where(t => t.Nhom == NhomPhanTu.Keo).ToList();
            Assert.Equal(keo.Count, k.Thanh.Count(t => t.Nhom == "KC-KEO"));
            foreach (var t in keo)
            {
                var r = k.Thanh.Single(x => x.Ma == t.Ma);
                if (!t.Vat && t.LechDau < 0.1 && t.LechCuoi < 0.1)
                {
                    Assert.Equal(CanhDung.Giua, r.CanhDung);
                    Assert.Equal(t.Dau.Y, r.Y0, 1); Assert.Equal(t.Dau.Z, r.Z0, 1); Assert.Equal(t.Cuoi.Z, r.Z1, 1);
                    Assert.Null(r.LoaiCuoi);
                }
                else
                {
                    // Mặt trên nách phẳng với mặt trên kèo: hai đầu đặt theo mặt trên.
                    Assert.Equal(CanhDung.Tren, r.CanhDung);
                    var u = t.HuongCao.DonVi;
                    var top0 = t.Dau + u * (t.TdDau.H / 2 - t.LechDau);
                    Assert.Equal(top0.Z, r.Z0, 1);
                    if (t.Vat)
                    {
                        Assert.NotNull(r.LoaiCuoi);
                        Assert.Equal(Math.Max(t.TdDau.H, t.TdCuoi.H), k.Loai.Single(l => l.Ma == r.Loai).KichThuoc["h"]);
                    }
                }
            }
        }

        [Fact]
        public void DamCauTruc_TimTietDien()
        {
            var m = Mau.Dung("mau1_thep_1nhip_24x72");
            var k = Mau.KeHoach("mau1_thep_1nhip_24x72");
            var dct = k.Thanh.Where(t => t.Nhom == "KC-DAM-CAU-TRUC").ToList();
            Assert.Equal(m.KetCau.DamCauTrucDs.Count, dct.Count);
            var d0 = m.KetCau.DamCauTrucDs[0];
            Assert.All(dct, t => { Assert.Equal(CanhDung.Giua, t.CanhDung); Assert.Equal(d0.ZTren - d0.TietDien.H / 2, t.Z0, 2); });
            Assert.Equal(m.KetCau.GiangMong.Count, k.Thanh.Count(t => t.Nhom == "KC-GIANG-MONG"));
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void XaGoMai_VuongGocMatMai(string ten)
        {
            var m = Mau.Dung(ten);
            var k = Mau.KeHoach(ten);
            var mai = m.KienTruc.Mai;
            var xg = k.Thanh.Where(t => t.Nhom == "KC-XA-GO-MAI").ToList();
            Assert.Equal(m.KetCau.XaGoMaiDs.Count, xg.Count);
            double h = m.KetCau.XaGoMai.H;
            foreach (var t in xg)
            {
                // Véc tơ lên = pháp tuyến mặt mái (0, -s, 1) chuẩn hoá; góc mặt cắt = atan(s) với thanh chạy +X.
                double s = -t.Uy / t.Uz;
                Assert.Equal(0, t.Ux, 6);
                Assert.Equal(mai.DoDoc / 100, Math.Abs(s), 4);
                Assert.Equal(Math.Atan(s) * 180 / Math.PI, t.GocMatCat, 2);
                Assert.True(t.X1 > t.X0);
                Assert.Equal(CanhDung.Giua, t.CanhDung);
                // Trọng tâm cách mặt trên kèo h/2 theo pháp tuyến.
                double yKeo = t.Y0 - t.Uy * h / 2;
                Assert.Equal(mai.Zt(yKeo) + t.Uz * h / 2, t.Z0, 1.0);
            }
        }

        [Fact]
        public void XaGoTuong_NamNgoaiMatCot_QuayRaNgoai()
        {
            var k = Mau.KeHoach("mau1_thep_1nhip_24x72");
            var m = Mau.Dung("mau1_thep_1nhip_24x72");
            double h = m.KetCau.XaGoTuong.H;
            var xgt = k.Thanh.Where(t => t.Nhom == "KC-XA-GO-TUONG").ToList();
            var a = xgt.Where(t => Math.Abs(t.Uy + 1) < 1e-6).ToList();
            Assert.NotEmpty(a);
            Assert.All(a, t => { Assert.Equal(-h / 2, t.Y0, 2); Assert.Equal(0, t.Uz, 6); });
            var b = xgt.Where(t => Math.Abs(t.Ux - 1) < 1e-6).ToList();
            Assert.NotEmpty(b);
            Assert.All(b, t => Assert.Equal(72000 + h / 2, t.X0, 2));
        }

        [Fact]
        public void GocMatCat_QuyTacBanTayPhai()
        {
            double s = 0.1, a = Math.Atan(s) * 180 / Math.PI;
            var u = (0.0, -s / Math.Sqrt(1 + s * s), 1 / Math.Sqrt(1 + s * s));
            Assert.Equal(a, LapKeHoach.GocMatCat((1, 0, 0), u), 6);
            Assert.Equal(-a, LapKeHoach.GocMatCat((-1, 0, 0), u), 6);
            Assert.Equal(0, LapKeHoach.GocMatCat((0, 1, 0), (0, 0, 1)), 6);
            Assert.Equal(90, Math.Abs(LapKeHoach.GocMatCat((1, 0, 0), (0, 1, 0))), 6);
            var len = LapKeHoach.HuongLenMacDinh((1, 0, 1));
            Assert.Equal(-1 / Math.Sqrt(2), len.X, 6); Assert.Equal(1 / Math.Sqrt(2), len.Z, 6);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void Mong_CoCoc_DuSoLuong(string ten)
        {
            var m = Mau.Dung(ten);
            var m3 = Mau.M3(ten);
            var k = Mau.KeHoach(ten);
            Assert.Equal(m.KetCau.Mong.Count, k.Mong.Count);
            Assert.Equal(m3.Loai<Coc3D>().Count(), k.Cot.Count(c => c.Nhom == "KC-COC"));
            Assert.Equal(m3.Loai<Mong3D>().Sum(x => x.CoMong.Count), k.Cot.Count(c => c.Nhom == "KC-CO-MONG"));
            foreach (var mg in m3.Loai<Mong3D>())
            {
                var r = k.Mong.Single(x => x.Ma == mg.Ma);
                var l = k.Loai.Single(x => x.Ma == r.Loai);
                Assert.Equal(mg.Bx, l.KichThuoc["rong"]); Assert.Equal(mg.By, l.KichThuoc["dai"]); Assert.Equal(mg.H, l.KichThuoc["day"]);
                Assert.Equal(mg.ZDay, r.ZDay, 2); Assert.Equal(mg.ZDay + mg.H, r.ZTren, 2);
            }
            // Cổ móng nối lên mặt móng (chân cột).
            Assert.All(k.Cot.Where(c => c.Nhom == "KC-CO-MONG"), c => Assert.Equal(m.KetCau.ZMatMong, c.ZDinh, 2));
        }

        [Fact]
        public void Tuong_TachPhanXayVaTam_MatNgoaiPhang()
        {
            var k = Mau.KeHoach("mau2_thep_2nhip_2x30x120");
            var xay = k.Tuong.Single(t => t.Ma == "TUONG/TB-A-1/XAY");
            var tam = k.Tuong.Single(t => t.Ma == "TUONG/TB-A-1/TAM");
            Assert.Equal(0, xay.ZChan); Assert.Equal(1200, xay.ZDinhLonNhat, 2);
            Assert.Equal(1200, tam.ZChan, 2);
            Assert.Contains("block", xay.LoaiTuong, StringComparison.OrdinalIgnoreCase);
            // Hậu tố màu (" – mảng đậm", " – mặt tiền"…) khi phối màu như SketchUp.
            Assert.Matches(@" 200( – .+)?$", xay.LoaiTuong);
            Assert.Matches(@" 50( – .+)?$", tam.LoaiTuong);
            // Mặt ngoài (về phía -Y) trùng nhau: tim − dày/2.
            Assert.Equal(xay.Y0 - xay.Day / 2, tam.Y0 - tam.Day / 2, 2);
            Assert.Equal(0, xay.Nx, 6); Assert.Equal(-1, xay.Ny, 6);
            Assert.True(xay.ChuNhat && tam.ChuNhat);
        }

        [Fact]
        public void Tuong_TonMong_DayToiThieu_GiuMatNgoai()
        {
            var ct = DocGhiMoHinh.DocTep(Mau.Tep("mau1_thep_1nhip_24x72", true)).CongTrinh!;
            (ct.KienTruc ??= new KienTruc()).ChieuCaoTuong.TamTuongBao = LoaiTamBaoChe.Ton1Lop;
            var m = DungMoHinh.Dung(ct).MoHinh!;
            var k = LapKeHoach.Lap(m, null, "mau1.json");
            var m3 = DungMoHinh3D.Dung(m);
            var w3 = m3.Loai<Tuong3D>().Single(t => t.Ma == "TUONG/TB-A-1/TAM");
            var r = k.Tuong.Single(t => t.Ma == w3.Ma);
            Assert.True(w3.Day < 1);
            Assert.Equal(1, r.Day, 6);
            // Mặt ngoài giữ nguyên: Y tim − dày/2 (pháp tuyến trong +Y).
            Assert.Equal(w3.Dau.Y - w3.Day / 2, r.Y0 - r.Day / 2, 2);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72")]
        [InlineData("mau2_thep_2nhip_2x30x120")]
        [InlineData("mau3_btct_18x54_van_phong")]
        public void TuongHoi_DinhTheoMatMai(string ten)
        {
            var m = Mau.Dung(ten);
            var k = Mau.KeHoach(ten);
            var t = k.Tuong.Single(x => x.Ma == "TUONG/TB-1-1/TAM");
            Assert.False(t.ChuNhat);
            var mai = m.KienTruc.Mai;
            double dayMai = DungMoHinh3D.DayMai(mai);
            foreach (var p in t.Bien.Skip(2))
            {
                double y = t.Y0 + (t.Y1 - t.Y0) * p.S / t.ChieuDai;
                Assert.Equal(mai.Zs(y) - dayMai, p.Z, 1.0);
            }
            Assert.Equal(mai.DinhMai - dayMai, t.ZDinhLonNhat, 1.0);
            // Biên ngược chiều kim đồng hồ trong mặt phẳng (s, z).
            Assert.True(HinhDangTietDien.DienTich(t.Bien.Select(b => (b.S, b.Z)).ToList()) > 0);
        }

        [Fact]
        public void TuongDoc_CoSeno_LenDinhSeno()
        {
            var k = Mau.KeHoach("mau3_btct_18x54_van_phong");
            var t = k.Tuong.Single(x => x.Ma == "TUONG/TB-A-1/TAM");
            Assert.Equal(8357, t.ZDinhLonNhat, 0); // kể cả tấm mái dày 30 trên lưng xà gồ
        }

        [Fact]
        public void Cua_TuongChuChuaBau_LoMoPhanCon()
        {
            var k = Mau.KeHoach("mau1_thep_1nhip_24x72");
            // Cửa cuốn 5600 × 6000 (6 × 6 m thu cho lọt cột hồi): chủ là phần xây (bậu 0), phần tấm phía trên khoét lỗ từ đỉnh tường xây đến đỉnh cửa.
            var cc = k.Cua.Where(c => c.Loai == "Cua:CC1").ToList();
            Assert.NotEmpty(cc);
            foreach (var c in cc)
            {
                Assert.EndsWith("/XAY", c.Tuong);
                var tren = k.Tuong.Single(t => t.Ma == c.Tuong.Replace("/XAY", "/TAM"));
                var lo = tren.LoMo.Single(l => Math.Abs((l.S0 + l.S1) / 2 - c.S) < 1 && l.Z1 > 4000);
                Assert.Equal(1100, lo.Z0, 2); Assert.Equal(6000, lo.Z1, 2);
                Assert.Equal(c.Rong, lo.S1 - lo.S0, 2);
                // Phần xây (tường chủ) không khoét lỗ riêng: family cửa tự cắt.
                Assert.DoesNotContain(k.Tuong.Single(t => t.Ma == c.Tuong).LoMo, l => Math.Abs((l.S0 + l.S1) / 2 - c.S) < 1);
            }
            // Cửa sổ bậu từ đỉnh tường xây trở lên: chủ là phần tấm phía trên.
            Assert.All(k.Cua.Where(c => c.Loai == "Cua:CS1"), c => Assert.EndsWith("/TAM", c.Tuong));
            // Louver đầu hồi: bậu cách đỉnh cột 1800.
            var lvHoi = k.Cua.Where(c => c.Loai.StartsWith("Cua:LV") && (c.Tuong.StartsWith("TUONG/TB-1-") || c.Tuong.StartsWith("TUONG/TB-13-"))).ToList();
            Assert.NotEmpty(lvHoi);
            Assert.All(lvHoi, c => Assert.Equal(6200, c.ZBau, 2));
        }

        [Fact]
        public void Cua_Tang2_TheoCaoDoSan()
        {
            var k = Mau.KeHoach("mau3_btct_18x54_van_phong");
            var t2 = k.Cua.Where(c => c.Tang == 2).ToList();
            Assert.NotEmpty(t2);
            Assert.All(t2, c => Assert.True(c.ZBau >= 3600 - 1));
            Assert.All(t2, c => Assert.StartsWith("TẦNG 2", c.Muc));
        }

        [Fact]
        public void San_VanPhong_CoLoThang()
        {
            var m = Mau.Dung("mau3_btct_18x54_van_phong");
            var k = Mau.KeHoach("mau3_btct_18x54_van_phong");
            var san = k.San.Single(s => s.Ma == "SAN/T2");
            Assert.Equal(3600, san.ZMat); Assert.Equal(m.KetCau.SanDay, san.Day);
            // Mỗi ô thang văn phòng một lỗ sàn (mẫu 3: 36 người/tầng nên có ô thang thứ hai).
            Assert.Equal(m.KienTruc.OThang.Count, san.Lo.Count);
            var nen = k.San.Single(s => s.Ma == "NEN");
            Assert.Equal(0, nen.ZMat);
            Assert.StartsWith("NX Nền xưởng", nen.LoaiSan);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72", 2, 0.10)]
        [InlineData("mau2_thep_2nhip_2x30x120", 4, 0.10)]
        [InlineData("mau3_btct_18x54_van_phong", 2, 0.15)]
        public void Mai_MoiMatMotMai_DungDoDoc(string ten, int soMat, double doc)
        {
            var m = Mau.Dung(ten);
            var k = Mau.KeHoach(ten);
            Assert.Equal(soMat, k.Mai.Count);
            Assert.All(k.Mai, x => Assert.Equal(doc, x.DoDoc, 4));
            Assert.All(k.Mai, x => Assert.Equal(x.DoDoc * (x.Y1 - x.Y0), x.ZMatCao - x.ZMatThap, 0));
            Assert.Equal(m.KienTruc.Mai.DinhMai, k.Mai.Max(x => x.ZMatCao), 0);
        }

        [Fact]
        public void TuyChon_ChiKienTruc_ChiKetCau()
        {
            var a = Mau.KeHoach("mau1_thep_1nhip_24x72", true, TuyChonKeHoach.ChiKienTruc());
            Assert.Empty(a.Cot); Assert.Empty(a.Thanh); Assert.Empty(a.Mong);
            Assert.NotEmpty(a.Tuong); Assert.NotEmpty(a.Mai); Assert.NotEmpty(a.Cua);
            Assert.True(a.KiemTra.All(x => x.Dat), string.Join("\n", a.KiemTra));
            var b = Mau.KeHoach("mau1_thep_1nhip_24x72", true, TuyChonKeHoach.ChiKetCau());
            Assert.Empty(b.Tuong); Assert.Empty(b.Cua); Assert.Empty(b.Mai);
            Assert.NotEmpty(b.Cot);
            Assert.True(b.KiemTra.All(x => x.Dat), string.Join("\n", b.KiemTra));
        }

        [Fact]
        public void ThanhChongXaGo_MacDinhTat()
        {
            var a = Mau.KeHoach("mau1_thep_1nhip_24x72");
            Assert.DoesNotContain(a.Thanh, t => t.Nhom == "KC-THANH-CHONG-XA-GO");
            var b = Mau.KeHoach("mau1_thep_1nhip_24x72", true, new TuyChonKeHoach { ThanhChongXaGo = true });
            Assert.Equal(Mau.Dung("mau1_thep_1nhip_24x72").KetCau.ThanhChongXaGoDs.Count, b.Thanh.Count(t => t.Nhom == "KC-THANH-CHONG-XA-GO"));
            Assert.True(b.KiemTra.All(x => x.Dat), string.Join("\n", b.KiemTra));
        }

        [Theory]
        [MemberData(nameof(TatCa))]
        public void MaPhanTu_TrungMoHinh3D_Ifc(string ten, bool daThietKe)
        {
            var k = Mau.KeHoach(ten, daThietKe, new TuyChonKeHoach { ThanhChongXaGo = true });
            var m3 = Mau.M3(ten, daThietKe);
            var maRevit = k.Cot.Where(c => c.Nhom != "KC-CO-MONG").Select(x => x.Ma).Concat(k.Thanh.Select(x => x.Ma)).Concat(k.Mong.Select(x => x.Ma))
                .Concat(k.Tuong.Where(x => x.Nhom != "KT-VACH-WC" && !x.Ma.Contains("/M")).Select(x => x.Ma)).Concat(k.Cua.Select(x => x.Ma)).Concat(k.San.Select(x => x.Ma))
                .Concat(k.Mai.Where(x => !x.Ma.Contains("/P")).Select(x => x.Ma)).OrderBy(x => x, StringComparer.Ordinal);
            Assert.Equal(m3.PhanTu.Select(p => p.Ma).OrderBy(x => x, StringComparer.Ordinal), maRevit);
        }

        [Fact]
        public void LuuKeHoach_GhiDocLai_NhanDang()
        {
            var k = Mau.KeHoach("mau3_btct_18x54_van_phong");
            string json = LuuKeHoach.Ghi(k);
            Assert.True(LuuKeHoach.LaTepKeHoach(json));
            Assert.False(LuuKeHoach.LaTepKeHoach(File.ReadAllText(Mau.Tep("mau3_btct_18x54_van_phong", false))));
            Assert.Contains("ĐỈNH CỘT", json); // chữ Việt không bị mã hoá \u
            var k2 = LuuKeHoach.Doc(json);
            Assert.Equal(k.Cot.Count, k2.Cot.Count);
            Assert.Equal(k.Tuong.Sum(t => t.LoMo.Count), k2.Tuong.Sum(t => t.LoMo.Count));
            Assert.Equal(k.Loai.Select(l => l.TenLoai), k2.Loai.Select(l => l.TenLoai));
            Assert.Equal(k.Thanh[5].GocMatCat, k2.Thanh[5].GocMatCat);
            Assert.Equal(LuuKeHoach.Ghi(k), LuuKeHoach.Ghi(k2));
        }

        [Fact]
        public void TietDienDaThietKe_KhacSoBo()
        {
            // Mô hình mốc 8 mang tiết diện đã tính: kế hoạch Revit dùng đúng tiết diện đó.
            var a = Mau.KeHoach("mau1_thep_1nhip_24x72", true);
            var m = Mau.Dung("mau1_thep_1nhip_24x72", true);
            Assert.True(m.KetCau.TietDienDaTinh);
            Assert.Contains(a.Loai, l => l.TenLoai == "NX " + m.KetCau.CotBien.Ten);
            Assert.Contains("kết quả tính toán", a.GhiChuTietDien);
        }

        /// <summary>Xuất kế hoạch 3 mẫu ra mau/ket_qua_moc9/revit (chạy khi đặt biến NHAXUONG_XUAT_MAU=thư mục gốc repo).</summary>
        [Fact]
        public void XuatKeHoachMau()
        {
            var goc = Environment.GetEnvironmentVariable("NHAXUONG_XUAT_MAU");
            if (string.IsNullOrEmpty(goc)) return;
            var thuMuc = Path.Combine(goc, "mau", "ket_qua_moc9", "revit");
            Directory.CreateDirectory(thuMuc);
            var bc = new System.Text.StringBuilder();
            bc.AppendLine("# Kế hoạch dựng Revit – 3 mẫu (mô hình đã thiết kế mốc 8)");
            bc.AppendLine();
            foreach (var ten in Mau.Ten)
            {
                var k = Mau.KeHoach(ten);
                LuuKeHoach.GhiTep(k, Path.Combine(thuMuc, ten + "_KE-HOACH-REVIT.json"));
                bc.AppendLine($"## {ten}");
                bc.AppendLine();
                bc.AppendLine($"Level {k.CaoDo.Count}, trục {k.Truc.Count}, loại {k.Loai.Count}, cột {k.Cot.Count}, thanh {k.Thanh.Count}, móng {k.Mong.Count}, tường {k.Tuong.Count}, cửa {k.Cua.Count}, lỗ mở {k.Tuong.Sum(t => t.LoMo.Count)}, sàn {k.San.Count}, mái {k.Mai.Count}, " +
                    $"cầu thang {k.CauThang.Count} ({k.CauThang.Sum(t => t.Ve.Count)} vế, {k.CauThang.Sum(t => t.LanCan.Count)} lan can), thiết bị vệ sinh {k.ThietBi.Count}, " +
                    $"vách WC {k.Tuong.Count(t => t.Nhom == "KT-VACH-WC")}, phòng {k.Phong.Count}; thuộc tính NX_…: {k.ThuocTinh.Count} phần tử, {k.ThuocTinh.Values.SelectMany(d => d.Keys).Distinct().Count()} tham số.");
                bc.AppendLine();
                foreach (var ma in new[] { k.Cot.FirstOrDefault(c => c.Nhom == "KC-COT")?.Ma, k.Cua.FirstOrDefault()?.Ma, k.Tuong.FirstOrDefault(t => t.Nhom.StartsWith("KT-TUONG"))?.Ma }.Where(x => x != null))
                {
                    bc.AppendLine($"Thuộc tính ghi lên phần tử `{ma}`:");
                    bc.AppendLine();
                    bc.AppendLine("| Tham số | Giá trị |");
                    bc.AppendLine("|---|---|");
                    foreach (var kv in k.ThuocTinh[ma!]) bc.AppendLine($"| {kv.Key} | {kv.Value.Replace("|", "/")} |");
                    bc.AppendLine();
                }
                bc.AppendLine("| Nhóm | Số phần tử |");
                bc.AppendLine("|---|---|");
                foreach (var g in k.Cot.GroupBy(c => c.Nhom).Concat(k.Thanh.GroupBy(t => t.Nhom).Select(g => (IGrouping<string, object>)new Nhom(g.Key, g.Count()))))
                    bc.AppendLine($"| {g.Key} | {g.Count()} |");
                bc.AppendLine($"| KT-TUONG (phần) | {k.Tuong.Count} |");
                bc.AppendLine();
                bc.AppendLine("Level: " + string.Join(", ", k.CaoDo.Select(c => c.Ten)));
                bc.AppendLine();
                bc.AppendLine("Loại: " + string.Join(", ", k.Loai.Select(l => $"{l.TenLoai} ({l.Nhom})")));
                bc.AppendLine();
                bc.AppendLine("Tự kiểm tra:");
                foreach (var x in k.KiemTra) bc.AppendLine("- " + x);
                bc.AppendLine();
                if (k.GhiChu.Count > 0) { bc.AppendLine("Ghi chú:"); foreach (var g in k.GhiChu) bc.AppendLine("- " + g); bc.AppendLine(); }
            }
            File.WriteAllText(Path.Combine(thuMuc, "BAO_CAO_KE_HOACH_REVIT.md"), bc.ToString());
        }

        private sealed class Nhom : IGrouping<string, object>
        {
            private readonly int _n;
            public Nhom(string k, int n) { Key = k; _n = n; }
            public string Key { get; }
            public IEnumerator<object> GetEnumerator() => Enumerable.Repeat(new object(), _n).GetEnumerator();
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}
