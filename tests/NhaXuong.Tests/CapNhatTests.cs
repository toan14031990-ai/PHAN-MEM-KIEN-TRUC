using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using NhaXuong.UngDung.CapNhat;
using Xunit;

namespace NhaXuong.Tests;

/// <summary>Tự cập nhật: chạy với máy chủ phát hành giả trên máy và gói cài giả.</summary>
public sealed class CapNhatTests : IDisposable
{
    private static readonly Version V1 = new(1, 0, 0), V2 = new(1, 1, 0);
    private readonly string _goc = Path.Combine(Path.GetTempPath(), "nx_cn_" + Guid.NewGuid().ToString("N"));
    private readonly HttpListener _may = new();
    private readonly string _diaChi;
    private readonly Dictionary<string, byte[]> _tep = new();
    private readonly List<string> _daHoi = new();
    private readonly GoiCai _goi;

    public CapNhatTests()
    {
        var t = new TcpListener(IPAddress.Loopback, 0); t.Start();
        _diaChi = $"http://127.0.0.1:{((IPEndPoint)t.LocalEndpoint).Port}/nhaxuong/"; t.Stop();
        _may.Prefixes.Add(_diaChi); _may.Start();
        _ = Task.Run(async () =>
        {
            while (_may.IsListening)
            {
                HttpListenerContext c;
                try { c = await _may.GetContextAsync(); } catch { return; }
                var ten = Path.GetFileName(c.Request.Url!.AbsolutePath);
                lock (_daHoi) _daHoi.Add(ten);
                if (_tep.TryGetValue(ten, out var b)) await c.Response.OutputStream.WriteAsync(b); else c.Response.StatusCode = 404;
                c.Response.Close();
            }
        });
        _goi = new GoiCai(Path.Combine(_goc, "ApplicationPlugins", GoiCai.TenGoi));
        _goi.DatCho(new MemoryStream(Zip(V1)));
        Assert.True(_goi.ApDung());
    }

    public void Dispose()
    {
        _may.Close();
        Directory.Delete(_goc, true);
    }

    private static string Xml(Version v) => $"<ApplicationPackage AppVersion=\"{v}\"><Components><ComponentEntry ModuleName=\"./Contents/{v}/R21/A.dll\"/></Components></ApplicationPackage>";

    private static byte[] Zip(Version v, bool thieuDll = false)
    {
        var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Them(string ten, string nd) { using var w = new StreamWriter(z.CreateEntry(ten).Open()); w.Write(nd); }
            Them("PackageContents.xml", Xml(v));
            Them($"Contents/{v}/Revit2026/NhaXuong.Revit.dll", "revit " + v);
            Them($"Contents/{v}/Revit2026/NhaXuong.addin", "<RevitAddIns><AddIn Type=\"Application\"><Assembly>NhaXuong\\NhaXuong.Revit.dll</Assembly><AddInId>X</AddInId></AddIn></RevitAddIns>");
            Them($"Contents/{v}/R21/{(thieuDll ? "B.dll" : "A.dll")}", "dll " + v);
        }
        return ms.ToArray();
    }

    private void PhatHanh(Version v, byte[]? zip = null, string? bam = null, string? url = null)
    {
        zip ??= Zip(v);
        _tep["goi.zip"] = zip;
        _tep["latest.json"] = Encoding.UTF8.GetBytes($"{{\"version\":\"{v}\",\"url\":\"{url ?? _diaChi + "goi.zip"}\",\"sha256\":\"{bam ?? Convert.ToHexString(SHA256.HashData(zip)).ToLowerInvariant()}\",\"notes\":\"Thêm mặt cắt\"}}");
    }

    private TuCapNhat Moi(Version? dangChay = null) => new(_goi, dangChay ?? V1, _diaChi);
    private string Dll(Version v) => Path.Combine(_goi.ThuMuc, "Contents", v.ToString(), "R21", "A.dll");

    private void BanCuConNguyen()
    {
        Assert.Equal(V1, _goi.DangDung);
        Assert.Null(_goi.DangCho);
        Assert.False(_goi.ApDung());
        Assert.Equal(new[] { "1.0.0" }, Directory.GetDirectories(Path.Combine(_goi.ThuMuc, "Contents")).Select(Path.GetFileName));
        Assert.Equal("dll 1.0.0", File.ReadAllText(Dll(V1)));
    }

    [Fact]
    public async Task Co_ban_moi_thi_tai_san_va_chi_thay_khi_AutoCAD_dong()
    {
        PhatHanh(V2);
        var k = await Moi().KiemTraAsync();
        Assert.Equal((V2, "Thêm mặt cắt", null), (k.BanMoi, k.GhiChu, k.Loi));
        Assert.Equal(V1, _goi.DangDung); // AutoCAD còn mở: vẫn trỏ bản cũ
        Assert.True(File.Exists(Dll(V1)));

        Assert.True(_goi.ApDung());
        Assert.Equal(V2, _goi.DangDung);
        Assert.Equal("dll 1.1.0", File.ReadAllText(Dll(V2)));

        _goi.DonDep();
        Assert.False(File.Exists(Dll(V1)));
        Assert.True(File.Exists(Dll(V2)));
    }

    [Fact]
    public async Task Da_tai_roi_thi_khong_tai_lai()
    {
        PhatHanh(V2);
        await Moi().KiemTraAsync();
        Assert.Equal(V2, (await Moi().KiemTraAsync()).BanMoi);
        Assert.Single(_daHoi, "goi.zip");
    }

    [Theory]
    [InlineData("1.0.0")]
    [InlineData("0.9.0")]
    public async Task Khong_co_ban_moi_hon_thi_khong_tai(string ban)
    {
        PhatHanh(Version.Parse(ban));
        Assert.Equal(new KetQuaCapNhat(null, "", null), await Moi().KiemTraAsync());
        Assert.DoesNotContain("goi.zip", _daHoi);
        BanCuConNguyen();
    }

    [Fact]
    public async Task Chua_phat_hanh_hoac_mat_mang_thi_giu_ban_cu()
    {
        Assert.NotNull((await Moi().KiemTraAsync()).Loi);
        _may.Stop();
        Assert.Contains("Không kết nối", (await Moi().KiemTraAsync()).Loi);
        BanCuConNguyen();
    }

    [Fact]
    public async Task Tep_tai_ve_hong_thi_giu_ban_cu()
    {
        PhatHanh(V2, bam: new string('0', 64));
        Assert.Contains("không khớp", (await Moi().KiemTraAsync()).Loi);
        BanCuConNguyen();
    }

    [Fact]
    public async Task Goi_thieu_tep_sai_ban_hoac_khong_phai_zip_thi_giu_ban_cu()
    {
        foreach (var zip in new[] { Zip(V2, thieuDll: true), Zip(new Version(9, 9, 9)), Encoding.UTF8.GetBytes("không phải zip") })
        {
            PhatHanh(V2, zip);
            Assert.NotNull((await Moi().KiemTraAsync()).Loi);
            BanCuConNguyen();
        }
    }

    [Theory]
    [InlineData("https://example.com/goi.zip")]
    [InlineData("")]
    public async Task Dia_chi_ngoai_kho_phat_hanh_thi_khong_tai(string url)
    {
        PhatHanh(V2, url: url);
        Assert.Contains("ngoài kho phát hành", (await Moi().KiemTraAsync()).Loi);
        BanCuConNguyen();
    }

    [Fact]
    public async Task Rut_lai_ban_dang_cho_thi_khong_thay_nua()
    {
        PhatHanh(V2);
        await Moi().KiemTraAsync();
        PhatHanh(V1);
        Assert.Null((await Moi().KiemTraAsync()).BanMoi);
        Assert.False(_goi.ApDung());
        Assert.Equal(V1, _goi.DangDung);
    }

    [Fact]
    public async Task Cua_so_khac_dang_tai_thi_nhuong()
    {
        PhatHanh(V2);
        using (new FileStream(Path.Combine(_goi.ThuMuc, "cap_nhat.khoa"), FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            Assert.Null((await Moi().KiemTraAsync()).BanMoi);
        Assert.DoesNotContain("goi.zip", _daHoi);
        Assert.Equal(V2, (await Moi().KiemTraAsync()).BanMoi);
    }

    private string Addins => Path.Combine(_goc, "Addins", "2026");
    private string TepAddin => Path.Combine(Addins, AddinRevit.TenTep);
    private string DllRevit(Version v) => Path.Combine(_goi.ThuMuc, "Contents", v.ToString(), "Revit2026", "NhaXuong.Revit.dll");
    private string DangTro => System.Xml.Linq.XDocument.Load(TepAddin).Root!.Element("AddIn")!.Element("Assembly")!.Value;

    [Fact]
    public void Revit_tro_theo_ban_dang_dung_va_go_sach()
    {
        Assert.True(AddinRevit.DongBo(_goi, Addins));
        Assert.Equal(DllRevit(V1), DangTro);

        _goi.DatCho(new MemoryStream(Zip(V2)));
        AddinRevit.DongBo(_goi, Addins);
        Assert.Equal(DllRevit(V1), DangTro); // bản mới còn đang chờ
        _goi.ApDung();
        AddinRevit.DongBo(_goi, Addins);
        _goi.DonDep();
        Assert.Equal(DllRevit(V2), DangTro);
        Assert.True(File.Exists(DangTro));
        Assert.Equal(new[] { TepAddin }, Directory.GetFiles(Addins)); // không để lại tệp tạm

        AddinRevit.GoBo(_goi, Addins);
        Assert.False(File.Exists(TepAddin));
    }

    [Fact]
    public void Bo_cai_thay_ban_revit_tu_build_nhung_go_thi_de_yen_tep_cua_nguoi_dung()
    {
        Directory.CreateDirectory(Addins);
        const string rieng = "<RevitAddIns><AddIn><Assembly>NhaXuong\\NhaXuong.Revit.dll</Assembly></AddIn></RevitAddIns>";
        File.WriteAllText(TepAddin, rieng);
        AddinRevit.GoBo(_goi, Addins);
        Assert.Equal(rieng, File.ReadAllText(TepAddin));
        AddinRevit.DongBo(_goi, Addins);
        Assert.Equal(DllRevit(V1), DangTro);
    }

    [Fact]
    public void Tep_addin_hong_thi_viet_lai()
    {
        Directory.CreateDirectory(Addins);
        File.WriteAllText(TepAddin, "<RevitAddIns><Add");
        Assert.True(AddinRevit.DongBo(_goi, Addins));
        Assert.Equal(DllRevit(V1), DangTro);
    }

    [Fact]
    public void Goi_cu_khong_kem_revit_thi_khong_dung_tep_addin()
    {
        Directory.Delete(Path.GetDirectoryName(DllRevit(V1))!, true);
        Assert.False(AddinRevit.DongBo(_goi, Addins));
        Assert.False(Directory.Exists(Addins));
    }

    [Fact]
    public void Ban_cho_bi_xoa_mat_tep_thi_khong_chuyen_sang()
    {
        _goi.DatCho(new MemoryStream(Zip(V2)));
        File.Delete(Dll(V2));
        Assert.False(_goi.ApDung());
        Assert.Equal(V1, _goi.DangDung);
    }

    [Fact]
    public void Don_dep_bo_kieu_thu_muc_cu_va_khong_dung_ban_dang_nap()
    {
        var cu = Path.Combine(_goi.ThuMuc, "Contents", "R21");
        Directory.CreateDirectory(cu);
        File.WriteAllText(Path.Combine(cu, "A.dll"), "bản cài bằng caidat.ps1 trước đây");
        File.WriteAllText(Path.Combine(cu, "B.dll"), "");
        using (new FileStream(Path.Combine(cu, "B.dll"), FileMode.Open, FileAccess.Read, FileShare.Read)) _goi.DonDep();
        Assert.Equal(2, Directory.GetFiles(cu).Length); // một tệp còn bị giữ thì không xoá tệp nào
        _goi.DonDep();
        Assert.False(Directory.Exists(cu));
        Assert.True(File.Exists(Dll(V1)));
    }
}
