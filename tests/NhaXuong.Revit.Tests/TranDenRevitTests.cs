using System;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit.Tests;

/// <summary>Trần và bộ đèn trong kế hoạch dựng Revit: cùng mã, cùng chỗ với mô hình chung và IFC.</summary>
public class TranDenRevitTests
{
    private static MoHinhDaDung Nha(bool vanPhong) => DungMoHinh.Dung(DungTuThongSo.Dung(vanPhong ? new ThongSoNhanh { NhaVanPhong = true }
        : new ThongSoNhanh { Nhip = new() { 24000 }, ChieuDai = 48000, SoTangVanPhong = 2, SoNam = 30, SoNu = 30 }).CongTrinh).MoHinh!;

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Du_tran_du_den_dung_cho(bool vanPhong)
    {
        var m = Nha(vanPhong); var k = LapKeHoach.Lap(m);
        Assert.All(k.KiemTra, d => Assert.True(d.Dat, d.NoiDung));
        Assert.Equal(m.KienTruc.Tran.Select(t => t.Z).OrderBy(z => z), k.Tran.Select(t => t.ZMat - t.Day).OrderBy(z => z));
        var den = m.KienTruc.CacDen().ToDictionary(d => d.Ma);
        Assert.Equal(den.Count, k.Den.Count);
        Assert.Equal(!vanPhong, m.KienTruc.KhuDen.Any(x => !x.LaThang));
        foreach (var d in k.Den)
        {
            var g = den[d.Ma];
            Assert.Equal((g.X, g.Y), (d.X, d.Y));
            Assert.Equal(g.Z, d.ZDay + d.Cao, 1);
            Assert.True(d.RongX > 0 && d.RongY > 0 && d.Cao > 0);
            Assert.Equal($"{g.Mau.CongSuat:0} W", k.ThuocTinh[d.Ma]["NX_CongSuat"]);
        }
        Assert.All(k.Tran.Concat(k.San), t => Assert.Single(BuocDung.Cua(t.Nhom)));
        Assert.All(k.Den, d => Assert.Equal("Trần, đèn, thiết bị, phòng", Assert.Single(BuocDung.Cua(d.Nhom)).Ten));
        Assert.DoesNotContain(k.GhiChu, g => g.Contains("Trần, đèn"));
    }

    [Fact]
    public void Tat_tran_den_hoac_chi_ket_cau_thi_khong_dung()
    {
        foreach (var tc in new[] { new TuyChonKeHoach { Tran = false }, TuyChonKeHoach.ChiKetCau() })
        {
            var k = LapKeHoach.Lap(Nha(true), tc);
            Assert.Empty(k.Tran); Assert.Empty(k.Den);
            Assert.All(k.KiemTra, d => Assert.True(d.Dat, d.NoiDung));
        }
    }
}
