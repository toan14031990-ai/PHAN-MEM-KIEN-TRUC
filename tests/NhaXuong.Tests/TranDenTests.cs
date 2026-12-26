using System;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Ifc;
using NhaXuong.SketchUp;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Trần từng phòng và đèn theo độ rọi: mặt bằng, 3D đọc chung một nguồn.</summary>
    public class TranDenTests
    {
        private static CongTrinh VanPhong(Action<TranKhaiBao>? sua = null)
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { NhaVanPhong = true }).CongTrinh;
            sua?.Invoke(ct.KienTruc!.Tran);
            return ct;
        }

        private static CongTrinh XuongCoVanPhong() =>
            DungTuThongSo.Dung(new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, SoTangVanPhong = 2, SoNam = 30, SoNu = 30 }).CongTrinh;

        private static MoHinhDaDung Dung(CongTrinh ct) => DungMoHinh.Dung(ct).MoHinh!;

        private static bool LaWc(TranDinhVi t) => t.Phong.Ten.StartsWith("WC", StringComparison.Ordinal);

        [Fact]
        public void Tep_cu_khong_khai_tran_thi_khong_doi()
        {
            var ct = VanPhong(t => t.Loai = LoaiTran.Khong);
            Assert.Equal(LoaiTran.Khong, new KienTruc().Tran.Loai);
            Assert.Empty(Dung(ct).KienTruc.Tran);
        }

        [Fact]
        public void Thiet_ke_moi_co_san_tran_tha_va_wc_chong_am()
        {
            foreach (var ct in new[] { VanPhong(), XuongCoVanPhong() })
            {
                var ds = Dung(ct).KienTruc.Tran;
                Assert.Contains(ds, t => LaWc(t));
                Assert.All(ds.Where(LaWc), t => Assert.True(t.LaChongAm, t.Phong.Ten));
                Assert.All(ds.Where(t => !LaWc(t)), t => Assert.Equal(LoaiTran.ThachCaoTha, t.Loai));
            }
        }

        [Theory]
        [InlineData(LoaiTran.ThachCaoTha)]
        [InlineData(LoaiTran.ThachCaoChim)]
        [InlineData(LoaiTran.Panel)]
        public void Du_do_roi_den_nam_trong_phong_khong_chong_nhau(LoaiTran loai)
        {
            foreach (var ct in new[] { VanPhong(t => t.Loai = loai), XuongCoVanPhong() })
            {
                ct.KienTruc!.Tran.Loai = loai;
                foreach (var t in Dung(ct).KienTruc.Tran)
                {
                    Assert.NotEmpty(t.Den);
                    Assert.True(t.LuxDat >= t.LuxYeuCau - 0.5, $"{t.Phong.Ten}: {t.LuxDat:0} < {t.LuxYeuCau:0}");
                    Assert.All(t.Den, d => Assert.True(d.X - d.RongX / 2 >= t.X0 - 1 && d.X + d.RongX / 2 <= t.X1 + 1 && d.Y - d.RongY / 2 >= t.Y0 - 1 && d.Y + d.RongY / 2 <= t.Y1 + 1, t.Phong.Ten));
                    for (int i = 0; i < t.Den.Count; i++)
                        for (int j = i + 1; j < t.Den.Count; j++)
                        {
                            var (a, b) = (t.Den[i], t.Den[j]);
                            Assert.False(Math.Abs(a.X - b.X) < (a.RongX + b.RongX) / 2 - 1 && Math.Abs(a.Y - b.Y) < (a.RongY + b.RongY) / 2 - 1, t.Phong.Ten);
                        }
                }
            }
        }

        [Fact]
        public void Den_tran_tha_nam_gon_trong_o_600()
        {
            foreach (var t in Dung(VanPhong()).KienTruc.Tran.Where(t => t.Loai == LoaiTran.ThachCaoTha && t.MauDen!.Rong == 600))
                foreach (var d in t.Den)
                {
                    Assert.DoesNotContain(t.NetX, x => Math.Abs(x - d.X) < 299);
                    Assert.DoesNotContain(t.NetY, y => Math.Abs(y - d.Y) < 299);
                }
        }

        [Theory]
        [InlineData("PHÒNG HỌP", 500)]
        [InlineData("HÀNH LANG", 300)]
        [InlineData("KHO", 300)]
        [InlineData("WC", 300)]
        [InlineData("PHÒNG TIẾP KHÁCH", 300)]
        public void Do_roi_theo_loai_phong(string ten, double lux)
        {
            var ds = Dung(VanPhong()).KienTruc.Tran.Where(t => t.Phong.Ten.StartsWith(ten, StringComparison.Ordinal)).ToList();
            Assert.NotEmpty(ds);
            Assert.All(ds, t => Assert.Equal(lux, t.LuxYeuCau));
        }

        [Fact]
        public void Phong_chon_rieng_loai_cao_va_do_roi()
        {
            var ten = Dung(VanPhong()).KienTruc.Tran.First(t => t.Phong.Ten.StartsWith("PHÒNG HỌP", StringComparison.Ordinal)).Phong.Ten;
            var ds = Dung(VanPhong(t => t.Phong.Add(new TranPhongKhaiBao { Ten = ten, Loai = LoaiTran.Panel, Cao = 2650, DoRoi = 350 }))).KienTruc.Tran;
            Assert.All(ds.Where(t => t.Phong.Ten == ten), t => { Assert.Equal(LoaiTran.Panel, t.Loai); Assert.Equal(2650, t.Cao); Assert.Equal(350, t.LuxYeuCau); });
            Assert.Contains(ds, t => t.Loai == LoaiTran.ThachCaoTha);
        }

        [Fact]
        public void Tran_nam_duoi_san_tren()
        {
            var kt = Dung(VanPhong(t => t.Cao = 9000)).KienTruc;
            foreach (var t in kt.Tran)
            {
                var tren = kt.NhieuTang!.San.Where(s => s.Tang == t.Tang + 1).Select(s => (double?)s.Z).FirstOrDefault();
                if (tren is double z) Assert.True(t.Z < z, t.Phong.Ten);
            }
        }

        [Fact]
        public void Ho_so_co_mat_bang_tran_va_thong_ke_khong_loi()
        {
            var m = Dung(VanPhong()); var c = ChuanBanVe.MacDinh();
            var xep = new XepHoSo(m, c, CauHinhHoSo.MacDinh(), null, "01/01/2026"); var bo = xep.Tao();
            Assert.Contains(bo.To, t => t.MaHinh.Contains("MB-TRAN"));
            Assert.Contains(bo.To, t => t.MaHinh.Contains("THONG-KE-TRAN"));
            Assert.Empty(KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen));
        }

        [Fact]
        public void Sketchup_du_tran_va_den_dung_cao_do()
        {
            var m = Dung(VanPhong()); var c = DungCanh.Dung(m);
            var tran = c.BanSao.Where(b => b.Nhan == "Trần").ToList();
            Assert.Equal(m.KienTruc.Tran.Select(t => t.Z).OrderBy(z => z), tran.Select(b => b.Goc.Z).OrderBy(z => z));
            Assert.Equal(m.KienTruc.CacDen().Count(), c.BanSao.Count(b => b.Nhan == "Đèn"));
        }

        [Fact]
        public void Khu_sang_hon_tieu_chuan_van_ghi_muc_toi_thieu()
        {
            var kt = Dung(VanPhong()).KienTruc;
            Assert.All(kt.Tran, t => Assert.True(t.LuxTieuChuan > 0 && t.LuxYeuCau >= t.LuxTieuChuan, t.Phong.Ten));
            Assert.All(kt.Tran.Where(LaWc), t => Assert.Equal(200, t.LuxTieuChuan));
            Assert.All(kt.Tran.Where(t => t.Phong.LaHanhLang), t => Assert.Equal(100, t.LuxTieuChuan));
            var thap = DungMoHinh.Dung(VanPhong(t => t.Phong.Add(new TranPhongKhaiBao { Ten = "PHÒNG HỌP", DoRoi = 200 })));
            Assert.Contains(thap.ThongBao, t => t.NoiDung.Contains("thấp hơn tiêu chuẩn"));
        }

        // ───────────── khu sản xuất, buồng thang ─────────────

        public static TheoryData<string> Mau => new()
        {
            "mau1_thep_1nhip_24x72.json", "mau2_thep_2nhip_2x30x120.json", "mau3_btct_18x54_van_phong.json", "mau4_thep_3tang_70x180.json", "mau5_btct_2tang_78x33.json", "xuong_55x98_van_phong_ngoai.json",
        };

        private static CongTrinh DocMau(string tep, CongViecXuong viec = CongViecXuong.LapRapTrungBinh)
        {
            var ct = DocGhiMoHinh.DocTep(System.IO.Path.Combine(TroGiup.ThuMucMau, tep)).CongTrinh!;
            ct.KienTruc ??= new KienTruc();
            ct.KienTruc.Tran.Loai = LoaiTran.ThachCaoTha; ct.KienTruc.Tran.Xuong = viec; ct.KienTruc.Tran.DenThang = true;
            return ct;
        }

        [Fact]
        public void Tep_cu_khong_co_den_xuong_den_thang()
        {
            var tran = new TranKhaiBao();
            Assert.Equal(CongViecXuong.Khong, tran.Xuong); Assert.False(tran.DenThang);
            Assert.Empty(Dung(VanPhong(t => { t.Loai = LoaiTran.Khong; t.DenThang = false; })).KienTruc.KhuDen);
            Assert.Empty(Dung(VanPhong(t => t.BoTriDen = false)).KienTruc.CacDen());
        }

        [Theory]
        [MemberData(nameof(Mau))]
        public void Den_xuong_du_sang_khong_vuong_cot_vach_dam_cau_truc(string tep)
        {
            var m = Dung(DocMau(tep)); var kt = m.KienTruc;
            var khu = kt.KhuDen.Where(k => !k.LaThang).ToList();
            Assert.Equal(kt.NhieuTang?.SoTang ?? 1, khu.Count);
            foreach (var k in khu)
            {
                double r = k.MauDen!.Rong / 2;
                Assert.InRange(k.LuxDat, 299.5, 300 * 1.25);
                foreach (var d in k.Den)
                {
                    string cho = $"{tep} tầng {k.Tang} ({d.X}, {d.Y})";
                    Assert.True(d.X - r > k.X0 && d.X + r < k.X1 && d.Y - r > k.Y0 && d.Y + r < k.Y1, cho);
                    Assert.False(k.Tru.Any(t => d.X + r > t.X0 && d.X - r < t.X1 && d.Y + r > t.Y0 && d.Y - r < t.Y1), cho + " nằm trong phần trừ");
                    Assert.False(m.Cot.Any(c => Math.Abs(c.X - d.X) < c.KichThuocX / 2 + r && Math.Abs(c.Y - d.Y) < c.KichThuocY / 2 + r), cho + " trùng cột");
                    // Không ngay dưới khung kèo; đáy đèn không thấp hơn đáy kèo, đáy dầm phụ.
                    Assert.True(m.LuoiTruc.TrucNgangChinh.All(t => Math.Abs(t.ToaDo - d.X) > kt.Mai.KetCau.KeoB / 2 + r), cho + " dưới kèo");
                    double day = d.Z - k.MauDen.Cao;
                    if (kt.NhieuTang is { } nt && k.Tang < nt.SoTang)
                    {
                        Assert.True(day >= nt.ZTang(k.Tang + 1) - nt.DaySan - nt.DamPhuH - 1 && d.Z <= nt.ZTang(k.Tang + 1) - nt.DaySan, cho);
                        Assert.True(nt.YDamPhu.All(y => Math.Abs(y - d.Y) >= nt.DamPhuB / 2 + r), cho + " trùng dầm phụ");
                    }
                    else Assert.True(Math.Abs(day - (kt.Mai.Zt(d.Y) - kt.Mai.KetCau.KeoH / kt.Mai.CosAlpha)) < 1.5, cho);
                }
                // Mọi chỗ trống trong xưởng đều có đèn ở gần.
                double xa = 0, tam = 1.5 * (k.CaoTreo - 750);
                for (double x = k.X0 + 500; x < k.X1; x += 1500)
                    for (double y = k.Y0 + 500; y < k.Y1; y += 1500)
                        if (!k.Tru.Any(t => x > t.X0 && x < t.X1 && y > t.Y0 && y < t.Y1))
                            xa = Math.Max(xa, k.Den.Min(d => Math.Max(Math.Abs(d.X - x), Math.Abs(d.Y - y))));
                Assert.True(xa <= tam, $"{tep} tầng {k.Tang}: có chỗ cách đèn {xa:0} mm, cho phép {tam:0}");
            }
        }

        [Fact]
        public void Do_roi_xuong_theo_cong_viec_va_so_nhap()
        {
            KhuDenDinhVi Khu(CongViecXuong v, double? lux = null) { var ct = DocMau("mau1_thep_1nhip_24x72.json", v); ct.KienTruc!.Tran.DoRoiXuong = lux; return Dung(ct).KienTruc.KhuDen.Single(k => !k.LaThang); }
            Assert.Equal((300, 100), (Khu(CongViecXuong.Kho).LuxYeuCau, Khu(CongViecXuong.Kho).LuxTieuChuan));
            Assert.Equal(200, Khu(CongViecXuong.LapRapTho).LuxYeuCau);
            Assert.Equal(500, Khu(CongViecXuong.LapRapNho).LuxYeuCau);
            Assert.True(Khu(CongViecXuong.LapRapChinhXac).LuxDat >= 749.5);
            Assert.True(Khu(CongViecXuong.LapRapTho, 450) is { LuxYeuCau: 450, LuxDat: >= 449.5 });
        }

        [Theory]
        [MemberData(nameof(Mau))]
        public void Moi_buong_thang_moi_tang_du_150_lux(string tep)
        {
            var kt = Dung(DocMau(tep)).KienTruc;
            foreach (var c in kt.CauThang.Where(c => c.TrongVanPhong || kt.NhieuTang?.Buong.Any(b => b.Ma == c.Ma) == true))
                foreach (int t in new[] { c.TangChan, c.TangDinh })
                {
                    var k = Assert.Single(kt.KhuDen, k => k.Ma == c.Ma && k.Tang == t);
                    Assert.True(k.LuxDat >= 149.5, $"{tep} {k.Ten} tầng {t}: {k.LuxDat:0}");
                    double r = k.MauDen!.Rong / 2;
                    Assert.All(k.Den, d => Assert.True(d.X - r >= k.X0 - 1 && d.X + r <= k.X1 + 1 && d.Y - r >= k.Y0 - 1 && d.Y + r <= k.Y1 + 1, $"{tep} {k.Ten} ({d.X}, {d.Y})"));
                    // Đi dưới đèn không đụng đầu.
                    Assert.True(k.CaoTreo >= 2000, $"{tep} {k.Ten} tầng {t}: {k.CaoTreo:0}");
                }
        }

        [Fact]
        public void Mo_hinh_3d_va_ifc_du_tran_du_den_dung_cho()
        {
            var m = Dung(DocMau("mau3_btct_18x54_van_phong.json")); var m3 = DungMoHinh3D.Dung(m); var kq = GhiIfc.Ghi(m3, "x.ifc");
            var den = m.KienTruc.CacDen().ToList();
            Assert.Equal(m.KienTruc.Tran.Count, kq.DemLop["IfcCovering"]);
            Assert.Equal(den.Count, kq.DemLop["IfcLightFixture"]);
            Assert.Equal(den.Count, den.Select(d => d.Ma).Distinct().Count());
            foreach (var d in den)
            {
                var p = Assert.IsType<Den3D>(m3.Tim(d.Ma));
                Assert.Equal((d.X, d.Y, d.Z), (p.X, p.Y, p.ZTren));
            }
            foreach (var (t, s) in m.KienTruc.Tran.OrderBy(t => t.Z).ThenBy(t => t.X0).ThenBy(t => t.Y0).Zip(m3.TheoNhom(NhomPhanTu.Tran).Cast<San3D>().OrderBy(s => s.ZMat - s.Day).ThenBy(s => s.Bien.Min(p => p.X)).ThenBy(s => s.Bien.Min(p => p.Y))))
                Assert.Equal(t.Z, s.ZMat - s.Day, 3);
            Assert.DoesNotContain(m3.ChuaXuat, c => c.Contains("đèn"));
            Assert.Contains("IFCCOVERING(", kq.NoiDung); Assert.Contains(".CEILING.", kq.NoiDung); Assert.Contains("lux", kq.NoiDung);
        }

        [Theory]
        [InlineData("mau1_thep_1nhip_24x72.json")]
        [InlineData("mau3_btct_18x54_van_phong.json")]
        [InlineData("mau5_btct_2tang_78x33.json")]
        public void Ho_so_xuong_co_mat_bang_den_khong_loi(string tep)
        {
            var m = Dung(DocMau(tep)); var c = ChuanBanVe.MacDinh();
            var xep = new XepHoSo(m, c, CauHinhHoSo.MacDinh(), null, "01/01/2026"); var bo = xep.Tao();
            Assert.Contains(bo.To, t => t.Ten.Contains("ĐÈN KHU SẢN XUẤT"));
            Assert.Empty(KiemTraHoSo.KiemTra(bo, c, xep.VungDung, xep.OKhungTen));
            Assert.Equal(m.KienTruc.KhuDen.Count + m.KienTruc.Tran.Count, BangThongKeTran.Dong(m.KienTruc).Sum(d => d[0].Split(',').Sum(x => x.Contains('×') ? int.Parse(x.Split('×')[1].TrimEnd(')')) : 1)));
        }
    }
}
