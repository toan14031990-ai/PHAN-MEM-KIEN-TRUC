using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using NhaXuong.UngDung;
using Xunit;

namespace NhaXuong.Tests;

public class TrinhDuyetTests
{
    [Fact]
    public void Lay_noi_dau_tien_co_chrome_bo_qua_muc_trong_va_dau_nhay() =>
        Assert.Equal(@"C:\B\chrome.exe", TrinhDuyet.ChonTep(new[] { null, "", @"C:\A\chrome.exe", "\"C:\\B\\chrome.exe\"", @"C:\C\chrome.exe" }, t => !t.Contains(@"\A\")));

    [Fact]
    public void Khong_noi_nao_co_chrome_thi_tra_ve_null() => Assert.Null(TrinhDuyet.ChonTep(new[] { null, @"C:\A\chrome.exe" }, _ => false));

    [Fact]
    public void Dia_chi_dang_nhap_giu_nguyen_trong_tham_so() =>
        Assert.Equal("\"https://may.chu/auth/start?port=5000&state=ab\"", TrinhDuyet.ThamSo("https://may.chu/auth/start?port=5000&state=ab"));

    [Theory]
    [InlineData("https://a.b/\" --load-extension=x")]
    [InlineData("file:///C:/x.exe")]
    [InlineData("calc.exe")]
    public void Khong_nhan_thu_khong_phai_trang_web(string u) => Assert.Throws<ArgumentException>(() => TrinhDuyet.ThamSo(u));

    [Theory]
    [InlineData("https://a.b/x.xlsx")]
    [InlineData("khong_co_tep.xlsx")]
    [InlineData("calc.exe")]
    public void Mo_tep_excel_khong_nhan_trang_web_hay_tep_khac(string t) => Assert.Throws<ArgumentException>(() => TrinhDuyet.MoTepExcel(t));

    [Theory]
    [InlineData("https://a.b/x.xml")]
    [InlineData("khong_co_tep.xml")]
    [InlineData("calc.exe")]
    public void Mo_tep_project_khong_nhan_trang_web_hay_tep_khac(string t) => Assert.Throws<ArgumentException>(() => TrinhDuyet.MoBangProject(t));

    /// <summary>Quy tắc của anh Toản: trang web nào cũng mở bằng Chrome, nên chỉ TrinhDuyet.cs được mở web.</summary>
    [Fact]
    public void Chi_mot_noi_trong_ma_duoc_mo_trang_web()
    {
        var src = Path.Combine(Path.GetDirectoryName(TepNay())!, "..", "..", "src");
        var sai = Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(t => Path.GetFileName(t) != "TrinhDuyet.cs" && !t.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
            .Where(t => File.ReadAllText(t).Replace(" ", "").Contains("UseShellExecute=true")).Select(Path.GetFileName).ToList();
        Assert.Empty(sai);
    }

    private static string TepNay([CallerFilePath] string t = "") => t;
}
