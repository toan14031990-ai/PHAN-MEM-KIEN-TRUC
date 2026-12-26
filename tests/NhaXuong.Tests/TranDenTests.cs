using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.BoCuc;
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
        [InlineData("HÀNH LANG", 100)]
        [InlineData("WC", 200)]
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
            Assert.Equal(m.KienTruc.Tran.Sum(t => t.Den.Count), c.BanSao.Count(b => b.Nhan == "Đèn"));
        }
    }
}
