using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core;
using Xunit;

namespace NhaXuong.Tests
{
    /// <summary>Nhãn hiệu của hãng khác không nằm trong tên phần mềm; gói cài có đủ chú thích nhãn hiệu và giấy phép thư viện.</summary>
    public class NhanHieuTests
    {
        private static string Goc()
        {
            var d = new DirectoryInfo(System.AppContext.BaseDirectory);
            while (d != null && !File.Exists(Path.Combine(d.FullName, "NhaXuong.sln"))) d = d.Parent;
            return d!.FullName;
        }

        private static string Doc(string tep) => File.ReadAllText(Path.Combine(Goc(), tep));

        [Fact]
        public void TenPhanMem_KhongChuaNhanHieuHangKhac()
        {
            var hang = new Regex("autodesk|autocad|acad|dwg|revit|etabs|sketchup|g8", RegexOptions.IgnoreCase);
            Assert.DoesNotMatch(hang, TenPhanMem.Ten);
            Assert.DoesNotMatch(hang, Regex.Match(Doc("Directory.Build.props"), "<Product>(.*?)</Product>").Groups[1].Value);
            Assert.DoesNotMatch(hang, Regex.Match(Doc("src/NhaXuong.Revit/NhaXuong.addin"), "<Name>(.*?)</Name>").Groups[1].Value);
            Assert.Contains("SetValue(\"DisplayName\", TenPhanMem.Ten)", Doc("src/NhaXuong.CaiDat/ViecCai.cs"));
        }

        [Fact]
        public void ChuThichNhanHieu_HienOBoCaiVaCuaSoTaiKhoan_CoTrongGoi()
        {
            Assert.Contains("không liên kết", TenPhanMem.NhanHieu);
            Assert.Contains("TenPhanMem.NhanHieu", Doc("src/NhaXuong.CaiDat/Program.cs"));
            Assert.Contains("TenPhanMem.NhanHieu", Doc("src/NhaXuong.GiaoDien/HopThoaiTaiKhoan.cs"));
            Assert.Contains("giay-phep/nhan-hieu.txt", Doc("build.ps1"));
            Assert.Contains("giay-phep/thu-vien.txt", Doc("build.ps1"));
        }

        [Fact]
        public void ThuVienDiKem_DeuCoTrongTepGiayPhep()
        {
            var giayPhep = Doc("giay-phep/thu-vien.txt");
            var thieu = Directory.GetFiles(Path.Combine(Goc(), "src"), "*.csproj", SearchOption.AllDirectories)
                .SelectMany(t => Regex.Matches(File.ReadAllText(t), "<PackageReference Include=\"([^\"]+)\"[^>]*>").Cast<Match>())
                .Where(m => !m.Value.Contains("PrivateAssets=\"all\"")).Select(m => m.Groups[1].Value).Distinct()
                .Where(t => !t.StartsWith("System.") && !giayPhep.Contains(t)).ToList();
            Assert.Empty(thieu);
        }
    }
}
