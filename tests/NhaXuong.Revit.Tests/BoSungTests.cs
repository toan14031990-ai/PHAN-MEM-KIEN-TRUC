using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit.Tests;

/// <summary>Thuộc tính NX_…, cầu thang + lan can, thiết bị vệ sinh + vách compact, phòng.</summary>
public class BoSungTests
{
    public static readonly string[] MauThem =
    {
        "mau1_thep_1nhip_24x72", "mau2_thep_2nhip_2x30x120", "mau3_btct_18x54_van_phong",
        "mau4_thep_3tang_70x180", "mau5_btct_2tang_78x33", "mau5_thep_3tang_90x150", "xuong_55x98_van_phong_ngoai",
    };
    public static IEnumerable<object[]> TatCa() => MauThem.Select(t => new object[] { t });

    [Theory]
    [MemberData(nameof(TatCa))]
    public void ThongKe(string ten)
    {
        var m = Mau.Dung(ten, false);
        var k = Mau.KeHoach(ten, false);
        Console.WriteLine($"{ten}: thang {k.CauThang.Count} (kt {m.KienTruc.CauThang.Count}), vế {k.CauThang.Sum(t => t.Ve.Count)}, lan can {k.CauThang.Sum(t => t.LanCan.Count)}, " +
            $"thiết bị {k.ThietBi.Count}, vách WC {k.Tuong.Count(t => t.Nhom == "KT-VACH-WC")}, phòng {k.Phong.Count}, thuộc tính {k.ThuocTinh.Count} pt / {k.ThuocTinh.Values.SelectMany(d => d.Keys).Distinct().Count()} tham số; " +
            "kiểm tra: " + string.Join(" | ", k.KiemTra.Where(x => !x.Dat).Select(x => x.NoiDung)));
    }
}
public class BoSungKiemTra
{
    public static IEnumerable<object[]> TatCa() => BoSungTests.TatCa();
    private static readonly System.Text.RegularExpressions.Regex TenHopLe = new(@"^NX_[\p{L}\p{N}_]+$");

    [Theory]
    [MemberData(nameof(TatCa))]
    public void TuKiemTra_DatHet_MauNhieuTang(string ten)
    {
        var k = Mau.KeHoach(ten, false);
        Assert.All(k.KiemTra, d => Assert.True(d.Dat, d.NoiDung));
    }

    [Theory]
    [MemberData(nameof(TatCa))]
    public void ThuocTinh_MoiPhanTu_CoMa_TenHopLe(string ten)
    {
        var k = Mau.KeHoach(ten, false);
        var ma = k.Cot.Select(x => x.Ma).Concat(k.Thanh.Select(x => x.Ma)).Concat(k.Mong.Select(x => x.Ma)).Concat(k.Tuong.Select(x => x.Ma))
            .Concat(k.Cua.Select(x => x.Ma)).Concat(k.San.Select(x => x.Ma)).Concat(k.Mai.Select(x => x.Ma)).Concat(k.CauThang.Select(x => x.Ma))
            .Concat(k.ThietBi.Select(x => x.Ma)).Concat(k.Phong.Select(x => x.Ma)).ToList();
        foreach (var x in ma) Assert.Equal(x, k.ThuocTinh[x]["NX_Ma"]);
        Assert.All(k.ThuocTinh.Values.SelectMany(d => d), kv => { Assert.Matches(TenHopLe, kv.Key); Assert.False(string.IsNullOrWhiteSpace(kv.Value), kv.Key); });
    }

    [Theory]
    [MemberData(nameof(TatCa))]
    public void ThuocTinh_TrungMoHinh3D(string ten)
    {
        var k = Mau.KeHoach(ten, false);
        var m3 = Mau.M3(ten, false);
        foreach (var t in m3.Loai<NhaXuong.Core.MoHinh3D.Thanh3D>().Where(t => k.ThuocTinh.ContainsKey(t.Ma)))
        {
            var d = k.ThuocTinh[t.Ma];
            Assert.Contains(t.TdDau.Ten, d["NX_TietDien"]);
            Assert.Equal(t.KyHieu.Length > 0 ? t.KyHieu : null, d.TryGetValue("NX_KyHieu", out var kh) ? kh : null);
            foreach (var kv in t.ThuocTinh) Assert.Equal(kv.Value.Trim(), d["NX_" + LapKeHoach.TenKhoa(kv.Key)]);
        }
        foreach (var c in m3.Loai<NhaXuong.Core.MoHinh3D.Cua3D>().Where(c => k.ThuocTinh.ContainsKey(c.Ma)))
            Assert.Equal(c.KyHieu, k.ThuocTinh[c.Ma]["NX_MaCua"]);
        foreach (var w in m3.Loai<NhaXuong.Core.MoHinh3D.Tuong3D>().Where(w => w.ThuocTinh.ContainsKey("ChieuCaoTuong") && k.ThuocTinh.ContainsKey(w.Ma)))
            Assert.Equal(w.ThuocTinh["ChieuCaoTuong"].Trim(), k.ThuocTinh[w.Ma]["NX_ChieuCaoTuong"]);
        // Cột khung mang liên kết chân, tầng; tôn / mái mang độ dốc.
        Assert.All(k.Cot.Where(c => c.Nhom == "KC-COT"), c => { Assert.True(k.ThuocTinh[c.Ma].ContainsKey("NX_LienKetChan")); Assert.True(k.ThuocTinh[c.Ma].ContainsKey("NX_Tang")); });
        Assert.All(k.Mai, mm => Assert.EndsWith("%", k.ThuocTinh[mm.Ma]["NX_DoDoc"]));
    }

    [Fact]
    public void ThuocTinh_CoMong_KeThuaMong()
    {
        var k = Mau.KeHoach("mau1_thep_1nhip_24x72", false);
        var co = k.Cot.First(c => c.Nhom == "KC-CO-MONG");
        var d = k.ThuocTinh[co.Ma];
        Assert.Equal(co.Ma, d["NX_Ma"]);
        Assert.Equal(co.Ma.Substring(0, co.Ma.IndexOf("/CO", StringComparison.Ordinal)), d["NX_MaGoc"]);
        Assert.Equal("KC-CO-MONG", d["NX_Nhom"]);
    }

    [Theory]
    [MemberData(nameof(TatCa))]
    public void CauThang_DuDot_BacKhop(string ten)
    {
        var m = Mau.Dung(ten, false);
        var k = Mau.KeHoach(ten, false);
        Assert.Equal(m.KienTruc.CauThang.Count, k.CauThang.Count);
        var muc = k.CaoDo.Select(c => c.Ten).ToHashSet();
        foreach (var t in k.CauThang)
        {
            Assert.Contains(t.MucChan, muc); Assert.Contains(t.MucDinh, muc);
            Assert.True(t.ZDinh > t.ZChan);
            Assert.True(t.Xoan ? t.BacXoan.Count > 0 : t.Ve.Count > 0, t.Ma);
            Assert.Equal(Math.Round(t.ZDinh - t.ZChan), Math.Round(t.SoBac * t.H), 0);
            Assert.All(t.Ve, v => Assert.True(v.Rong >= 600 && v.SoBac >= 1, $"{t.Ma}: vế rộng {v.Rong}"));
            Assert.All(t.LanCan, l => Assert.True(l.Diem.Count >= 2));
        }
    }

    [Fact]
    public void VeSinh_Mau3_ThietBi_Vach_Phong()
    {
        var m = Mau.Dung("mau3_btct_18x54_van_phong", false);
        var k = Mau.KeHoach("mau3_btct_18x54_van_phong", false);
        Assert.Equal(m.KienTruc.ThietBiVs.Count + m.KienTruc.CuaBuong.Count, k.ThietBi.Count);
        Assert.Equal(m.KienTruc.ThietBiVs.Count(t => t.Loai == LoaiThietBiVs.XiBet), k.ThietBi.Count(t => t.Loai == LoaiThietBiRevit.XiBet));
        Assert.All(k.ThietBi.Where(t => t.Loai is LoaiThietBiRevit.XiBet or LoaiThietBiRevit.TieuNam or LoaiThietBiRevit.Lavabo), t => Assert.Contains(k.Loai, l => l.Ma == t.LoaiFamily));
        Assert.All(k.ThietBi.Where(t => t.Loai is LoaiThietBiRevit.PheuThu or LoaiThietBiRevit.CuaBuongWc), t => Assert.Equal("", t.LoaiFamily));
        var vach = k.Tuong.Where(t => t.Nhom == "KT-VACH-WC").ToList();
        Assert.NotEmpty(vach);
        Assert.All(vach, v => { Assert.Equal(12, v.Day); Assert.True(v.ChuNhat); Assert.True(v.ZDinhLonNhat - v.ZChan is 900 or 1900); });
        // Xí bệt áp tường: tâm hình khối nằm trước điểm đặt nửa chiều sâu theo hướng mặt trước.
        var xi = k.ThietBi.First(t => t.Loai == LoaiThietBiRevit.XiBet);
        double g = xi.Goc * Math.PI / 180;
        Assert.Equal(xi.X + Math.Cos(g) * xi.Sau / 2, xi.Tx, 0);
        Assert.Equal(xi.Y + Math.Sin(g) * xi.Sau / 2, xi.Ty, 0);
        Assert.Equal(m.KienTruc.Phong.Count(p => p.X1 - p.X0 > 100 && p.Y1 - p.Y0 > 100), k.Phong.Count);
        Assert.Contains(k.Phong, p => p.Ten.Contains("WC", StringComparison.OrdinalIgnoreCase) || p.Ten.Contains("vệ sinh", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(k.Phong.Count, k.Phong.Select(p => p.Muc + p.So).Distinct().Count());
    }

    [Fact]
    public void TuyChon_TatVeSinh_TatThuocTinh()
    {
        var k = Mau.KeHoach("mau3_btct_18x54_van_phong", false, new TuyChonKeHoach { VeSinh = false, ThuocTinh = false, CauThang = false, Phong = false });
        Assert.Empty(k.ThietBi);
        Assert.DoesNotContain(k.Tuong, t => t.Nhom == "KT-VACH-WC");
        Assert.Empty(k.ThuocTinh);
        Assert.Empty(k.CauThang);
        Assert.Empty(k.Phong);
        Assert.All(k.KiemTra, d => Assert.True(d.Dat, d.NoiDung));
    }

    [Fact]
    public void LuuKeHoach_GiuPhanBoSung()
    {
        var k = Mau.KeHoach("mau3_btct_18x54_van_phong", false);
        var k2 = LuuKeHoach.Doc(LuuKeHoach.Ghi(k));
        Assert.Equal(k.CauThang.Count, k2.CauThang.Count);
        Assert.Equal(k.CauThang.Sum(t => t.Ve.Count), k2.CauThang.Sum(t => t.Ve.Count));
        Assert.Equal(k.ThietBi.Count, k2.ThietBi.Count);
        Assert.Equal(k.Phong.Count, k2.Phong.Count);
        Assert.Equal(k.ThuocTinh.Count, k2.ThuocTinh.Count);
        Assert.Equal(k.ThuocTinh[k.Cot[0].Ma], k2.ThuocTinh[k.Cot[0].Ma]);
        Assert.Equal(LuuKeHoach.Ghi(k), LuuKeHoach.Ghi(k2));
    }
}

public class SuaSauThuRevit
{
    [Theory]
    [MemberData(nameof(BoSungTests.TatCa), MemberType = typeof(BoSungTests))]
    public void BuocDung_MoiNhomThuocDungMotBuoc(string ten)
    {
        var k = Mau.KeHoach(ten, false, new TuyChonKeHoach { ThanhChongXaGo = true });
        foreach (var nhom in k.ThuocTinh.Values.Select(d => d["NX_Nhom"]).Distinct())
            Assert.True(BuocDung.Cua(nhom).Count() == 1, $"{nhom}: {string.Join(", ", BuocDung.Cua(nhom).Select(b => b.Ten))}");
    }

    [Fact]
    public void TimTep_TheoCum_DuongDanWindows()
    {
        var tep = new[]
        {
            @"C:\ProgramData\Autodesk\RVT 2026\Libraries\English\US\Doors\M_Door-Double-Sliding.rfa",
            @"C:\ProgramData\Autodesk\RVT 2026\Libraries\English\US\Doors\M_Door-Double-Flush Panel.rfa",
            @"C:\ProgramData\Autodesk\RVT 2026\Libraries\English\US\Doors\M_Door-Double-Glass Panel With Sidelights.rfa",
            @"C:\ProgramData\Autodesk\RVT 2026\Libraries\English\US\Plumbing\Architectural\Fixtures\Urinals\M_Urinal-Wall-3D.rfa",
        };
        Assert.Equal(tep[1], ChonFamily.TimTep(new UngVienFamily { TimTheo = { @"\Doors\", "Double", "Panel" } }, tep));
        Assert.Equal(tep[3], ChonFamily.TimTep(new UngVienFamily { TimTheo = { @"\Plumbing\", "Urinal" } }, tep));
        Assert.Null(ChonFamily.TimTep(new UngVienFamily { TimTheo = { "Louver" } }, tep));
        // Tên tệp không có thì vẫn thử tìm theo cụm.
        Assert.Equal(tep[3], ChonFamily.TimTep(new UngVienFamily { Tep = "M_Urinal-3D.rfa", TimTheo = { "Urinal" } }, tep));
    }

    [Fact]
    public void CauHinh_XaGoC_KhopThepChuCThuVien_ThanhTronKhongLayFamilyBatKy()
    {
        var ch = CauHinhFamily.MacDinh();
        var uv = ChonFamily.UngVien(ch, NhomFamily.XaGoC).First(u => u.Tep == "M_C-Channel.rfa");
        var ts = ChonFamily.AnhXaThamSo(ch, uv, NhomFamily.XaGoC, new[] { "d", "bf", "tw", "tf", "k" });
        Assert.NotNull(ts);
        Assert.Equal("d", ts!["h"]); Assert.Equal("bf", ts["b"]); Assert.Equal("tw", ts["t"]); Assert.Equal("tf", ts["tf"]);
        Assert.False(ChonFamily.ChoPhepFamilyDaNap(NhomFamily.ThanhTron));
        Assert.False(ChonFamily.ChoPhepFamilyDaNap(NhomFamily.XiBet));
        Assert.True(ChonFamily.ChoPhepFamilyDaNap(NhomFamily.CotBtct));
        Assert.Contains(ChonFamily.UngVien(ch, NhomFamily.CuaDi2Canh), u => u.TimTheo.Count > 0);
    }

    [Fact]
    public void ThamSoGanDung_CuaCuon()
    {
        var ts = new[] { "Frame Width", "Sill Height", "Door Width", "Door Height", "Head Height", "Trim Width" };
        Assert.Equal("Door Width", ChonFamily.ThamSoGanDung(ts, "rong"));
        Assert.Equal("Door Height", ChonFamily.ThamSoGanDung(ts, "cao"));
        Assert.Null(ChonFamily.ThamSoGanDung(new[] { "Frame Width", "Sill Height" }, "rong"));
    }

    [Fact]
    public void TimTep_UuTienMetric()
    {
        var tep = new[]
        {
            @"C:\Lib\English-Imperial\US\Doors\Door-Double-Flush_Panel.rfa",
            @"C:\Lib\English\US\Doors\M_Door-Double-Flush_Panel.rfa",
        };
        Assert.Equal(tep[1], ChonFamily.TimTep(new UngVienFamily { TimTheo = { "Double", "Panel" } }, tep));
    }
}
