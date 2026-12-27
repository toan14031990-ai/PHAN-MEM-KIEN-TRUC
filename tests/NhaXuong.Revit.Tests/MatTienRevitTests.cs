using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Revit.KeHoach;
using NhaXuong.SketchUp;

namespace NhaXuong.Revit.Tests;

/// <summary>Revit khớp SketchUp: trang trí mặt tiền, tường dọc nhà hai màu xen kẽ theo bước cột, màu tôn mái / tường theo bộ phối màu.</summary>
public class MatTienRevitTests
{
    public static IEnumerable<object[]> TatCa() => BoSungTests.TatCa();

    [Theory]
    [MemberData(nameof(TatCa))]
    public void ThongKe(string ten)
    {
        var m = Mau.Dung(ten, false);
        var k = Mau.KeHoach(ten, false);
        var mt = MatTien.Dung(m, ChuanBanVe.MacDinh());
        Console.WriteLine($"{ten}: mặt tiền {mt?.Mau.ToString() ?? "không"} trục {mt?.Truc}; trang trí {string.Join(", ", k.TrangTri.Select(t => $"{t.Ma}×{t.Khoi.Count}"))}; " +
            $"tường mảng {k.Tuong.Count(t => t.Ma.Contains("/M"))}; vật liệu màu {k.MauVatLieu.Count}");
        Assert.All(k.KiemTra, d => Assert.True(d.Dat, d.NoiDung));
    }

    [Theory]
    [MemberData(nameof(TatCa))]
    public void TrangTri_CungHinhSketchUp_LangTruHopLe(string ten)
    {
        var m = Mau.Dung(ten, false);
        var k = Mau.KeHoach(ten, false);
        var mt = MatTien.Dung(m, ChuanBanVe.MacDinh());
        if (mt == null) { Assert.Empty(k.TrangTri); return; }
        Assert.Contains(k.TrangTri, t => t.Ma == "MATTIEN/KHUNG");
        Assert.Equal(mt.Logo != null, k.TrangTri.Any(t => t.Ma == "MATTIEN/LOGO"));
        Assert.Equal(mt.Lam.Count + mt.LamCheo.Count, k.TrangTri.SingleOrDefault(t => t.Ma == "MATTIEN/LAM")?.Khoi.Count ?? 0);
        foreach (var t in k.TrangTri)
        {
            Assert.Equal("KT-MAT-TIEN", t.Nhom);
            Assert.True(k.MauVatLieu.ContainsKey(t.VatLieu), t.VatLieu);
            Assert.Equal("KT-MAT-TIEN", k.ThuocTinh[t.Ma]["NX_Nhom"]);
            Assert.Single(BuocDung.Cua(t.Nhom));
            foreach (var l in t.Khoi)
            {
                Assert.True(l.Vien.Count >= 3);
                double dai = Math.Sqrt(l.Dx * l.Dx + l.Dy * l.Dy + l.Dz * l.Dz);
                Assert.True(dai >= 20, $"{t.Ma}: kéo {dai}");
                // Mặt đa giác nằm trên mặt phẳng vuông góc hướng kéo (mặt tiền), cạnh không suy biến.
                var d0 = l.Vien[0];
                foreach (var p in l.Vien.Concat(l.Lo.SelectMany(x => x)))
                    Assert.True(Math.Abs((p.X - d0.X) * l.Dx + (p.Y - d0.Y) * l.Dy + (p.Z - d0.Z) * l.Dz) / dai < 0.5, t.Ma);
                for (int i = 0; i < l.Vien.Count; i++)
                {
                    var a = l.Vien[i]; var b = l.Vien[(i + 1) % l.Vien.Count];
                    Assert.True(Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z)) > 1, $"{t.Ma}: cạnh suy biến");
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(TatCa))]
    public void TuongXenKe_MoiBuocCotMotTuong_HaiMau(string ten)
    {
        var m = Mau.Dung(ten, false);
        var k = Mau.KeHoach(ten, false);
        var m3 = Mau.M3(ten, false);
        foreach (var w in m3.Loai<Tuong3D>().Where(w => w.Nhom == NhomPhanTu.TuongTam && w.BenNgoai && Math.Abs(w.Huong.Y) < 1e-6))
        {
            var manh = k.Tuong.Where(t => t.Ma == w.Ma || t.Ma.StartsWith(w.Ma + "/M", StringComparison.Ordinal)).ToList();
            if (TuongXenKe.Mang(m, w.Truc).Count < 2) { Assert.Single(manh); continue; }
            Assert.True(manh.Count >= 2, w.Ma);
            Assert.Equal(w.ChieuDai, manh.Sum(t => t.ChieuDai), 0);
            // Liền mạch, xen kẽ hai vật liệu.
            var vl = manh.Select(t => t.VatLieu).Distinct().ToList();
            Assert.Equal(2, vl.Count);
            for (int i = 0; i + 1 < manh.Count; i++) Assert.NotEqual(manh[i].VatLieu, manh[i + 1].VatLieu);
            Assert.All(manh, t => Assert.True(k.MauVatLieu.ContainsKey(t.VatLieu)));
        }
        // Cửa nằm gọn trong tường chủ (Revit không cho cửa vắt qua hai tường).
        foreach (var c in k.Cua)
        {
            var t = k.Tuong.Single(x => x.Ma == c.Tuong);
            Assert.InRange(c.S, c.Rong / 2 - 1, t.ChieuDai - c.Rong / 2 + 1);
        }
    }

    [Fact]
    public void MauMai_SangNhuSketchUp_TatThiNhuCu()
    {
        var k = Mau.KeHoach("mau1_thep_1nhip_24x72", false);
        var phoi = PhoiMau.MacDinh();
        var mai = k.Mai.First(x => x.Nhom == "KT-MAI");
        Assert.StartsWith("NX Tôn mái", mai.VatLieu);
        if (mai.VatLieu == "NX Tôn mái") Assert.Equal(new[] { phoi["tonMai"].R, phoi["tonMai"].G, phoi["tonMai"].B }, k.MauVatLieu[mai.VatLieu]);
        var tat = Mau.KeHoach("mau1_thep_1nhip_24x72", false, new TuyChonKeHoach { MatTien = false });
        Assert.Empty(tat.TrangTri);
        Assert.Empty(tat.MauVatLieu);
        Assert.DoesNotContain(tat.Tuong, t => t.Ma.Contains("/M"));
        Assert.All(tat.Mai, x => Assert.Equal("NX Tôn", x.VatLieu));
        Assert.All(tat.KiemTra, d => Assert.True(d.Dat, d.NoiDung));
    }

    [Fact]
    public void LuuKeHoach_GiuTrangTriVaMau()
    {
        var k = Mau.KeHoach("mau1_thep_1nhip_24x72", false);
        var b = LuuKeHoach.Doc(LuuKeHoach.Ghi(k));
        Assert.Equal(k.TrangTri.Count, b.TrangTri.Count);
        Assert.Equal(k.TrangTri.Sum(t => t.Khoi.Sum(l => l.Vien.Count + l.Lo.Sum(x => x.Count))), b.TrangTri.Sum(t => t.Khoi.Sum(l => l.Vien.Count + l.Lo.Sum(x => x.Count))));
        Assert.Equal(k.MauVatLieu.Count, b.MauVatLieu.Count);
    }
}
