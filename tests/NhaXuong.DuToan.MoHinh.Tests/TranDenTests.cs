using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.LapDuToan;
using NhaXuong.DuToan.MoHinh.Xuat;
using Xunit;
using NhaXuong.Core.NhapNhanh;

namespace NhaXuong.DuToan.MoHinh.Tests
{
    public class TranDenTests
    {
        [Theory]
        [InlineData(LoaiTran.ThachCaoTha, LoaiTran.ChongAmTha, "TT.TRAN.THA", "TT.TRAN.CATHA")]
        [InlineData(LoaiTran.ThachCaoChim, LoaiTran.ChongAmChim, "TT.TRAN.CHIM", "TT.TRAN.CACHIM")]
        [InlineData(LoaiTran.Panel, LoaiTran.ChongAmTha, "TT.TRAN.PANEL", "TT.TRAN.CATHA")]
        public void Moi_loai_tran_va_den_gan_duoc_ma_va_gia(LoaiTran loai, LoaiTran wc, string ma, string maWc)
        {
            var ct = DungTuThongSo.Dung(new ThongSoNhanh { NhaVanPhong = true }).CongTrinh;
            ct.KienTruc!.Tran.Loai = loai; ct.KienTruc.Tran.Wc = wc;
            var kl = BocKhoiLuongKienTruc.Boc(DungMoHinh.Dung(ct).MoHinh!);
            var kq = LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(BangTraDinhMuc.MacDinh()), DuToanKienTrucTests.GiaMau(), DonGiaNcMay.MacDinh(), CauHinhDuToanKt.MacDinh());
            Assert.Equal(new[] { ma, maWc }.OrderBy(x => x), kq.Dong.Where(d => d.KhoiLuong.HangMuc == HangMucKt.Tran).Select(d => d.Ma?.MaHieu ?? "").OrderBy(x => x));
            var den = kq.Dong.Where(d => d.KhoiLuong.HangMuc == HangMucKt.Den).ToList();
            Assert.NotEmpty(den);
            Assert.All(den, d => Assert.StartsWith("TT.DEN.", d.Ma?.MaHieu ?? "(chưa có mã) " + d.KhoiLuong.MoTa));
            Assert.Equal(den.Count, den.Select(d => d.Ma!.MaHieu).Distinct().Count());
        }

        [Fact]
        public void Khoi_luong_tran_den_khop_mat_bang_va_co_ma_co_gia()
        {
            var m = DungMoHinh.Dung(DungTuThongSo.Dung(new ThongSoNhanh { NhaVanPhong = true }).CongTrinh).MoHinh!;
            var ds = BocKhoiLuongKienTruc.Boc(m).SapXep();
            var tran = ds.Where(d => d.HangMuc == HangMucKt.Tran).ToList(); var den = ds.Where(d => d.HangMuc == HangMucKt.Den).ToList();
            Assert.Equal(m.KienTruc.Tran.Sum(t => t.DienTich), tran.Sum(d => d.KhoiLuong), 1);
            Assert.Equal(m.KienTruc.CacDen().Count(), den.Sum(d => d.KhoiLuong), 3);
            Assert.Equal(PhanDuToan.CoDien, PhanDuToan.Cua(HangMucKt.Den));
        }

        [Fact]
        public void Tung_mau_den_nha_xuong_den_thang_co_ma_va_gia_rieng()
        {
            var m = DungMoHinh.Dung(DungTuThongSo.Dung(new ThongSoNhanh { NhaVanPhong = true }).CongTrinh).MoHinh!;
            var gan = new GanMaDinhMuc(BangTraDinhMuc.MacDinh()); var da = new HashSet<string>();
            // Thay lần lượt mọi mẫu đèn vào một phòng để đi qua đúng đường bóc khối lượng, gán mã.
            foreach (var d in m.QuyTacKienTruc.Tran.Den)
            {
                m.KienTruc.Tran.RemoveRange(1, m.KienTruc.Tran.Count - 1); m.KienTruc.KhuDen.Clear();
                m.KienTruc.Tran[0].MauDen = d;
                var kq = LapDuToanKienTruc.Lap(BocKhoiLuongKienTruc.Boc(m), gan, DuToanKienTrucTests.GiaMau(), DonGiaNcMay.MacDinh(), CauHinhDuToanKt.MacDinh());
                var dong = Assert.Single(kq.Dong, x => x.KhoiLuong.HangMuc == HangMucKt.Den);
                Assert.StartsWith("TT.DEN.", dong.Ma?.MaHieu ?? "(chưa có mã) " + d.Ten);
                Assert.True(da.Add(dong.Ma!.MaHieu), d.Ten + " trùng mã " + dong.Ma.MaHieu);
            }
        }
    }
}
