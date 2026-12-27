using System.Linq;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Revit.Tests;

public class MauVachNgoaiRevitTests
{
    [Fact]
    public void Mau_vach_da_chon_vao_vat_lieu_Revit()
    {
        var ct = DocGhiMoHinh.DocTep(Mau.Tep(Mau.Ten[0], false)).CongTrinh!;
        foreach (var t in new[] { true, false })
        {
            (ct.KienTruc ??= new KienTruc()).MauTuongSang = "kem"; ct.KienTruc.MauTuongDam = "xanh rêu";
            KichThuocCoBan.DatXenKe(ct, t);
            var mau = LapKeHoach.Lap(DungMoHinh.Dung(ct).MoHinh!, null, "thu").MauVatLieu;
            bool Co(string ten) => mau.Values.Any(v => (v[0], v[1], v[2]) == MauMatNgoai.TheoTen(ten)!.Value);
            Assert.True(Co("kem")); Assert.Equal(t, Co("xanh rêu"));
        }
    }
}
