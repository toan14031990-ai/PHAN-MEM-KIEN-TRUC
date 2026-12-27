using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.CauHinh
{
    public sealed class BacDay { public double ToiDa { get; set; } public double Day { get; set; } }

    public sealed class VatLieuThep
    {
        public string Mac { get; set; } = "CCT38";
        public List<BacDay> F { get; set; } = new();
        public double Fy { get; set; } = 240;
        public double Fu { get; set; } = 380;
        public double E { get; set; } = 210000;
        public double HeSoCat { get; set; } = 0.58;
        public string Nguon { get; set; } = "";
        /// <summary>Cường độ tính toán f theo chiều dày lớn nhất của tiết diện, MPa.</summary>
        public double FTheoDay(double t)
        {
            // Gọi hàng triệu lần khi dò thư viện: duyệt thẳng, không sắp xếp. Bậc mỏng nhất còn chứa t; dày quá mọi bậc thì lấy bậc dày nhất.
            BacDay? vua = null, day = null;
            foreach (var b in F)
            {
                if (t <= b.ToiDa && (vua == null || b.ToiDa < vua.ToiDa)) vua = b;
                if (day == null || b.ToiDa >= day.ToiDa) day = b;
            }
            return (vua ?? day ?? throw new System.InvalidOperationException("Vật liệu thép chưa khai cường độ theo chiều dày.")).Day;
        }
    }

    public sealed class GammaCThep
    {
        public double Cot { get; set; } = 1; public double Keo { get; set; } = 1; public double DamCauTruc { get; set; } = 1;
        public double XaGo { get; set; } = 0.95; public double GiangTron { get; set; } = 0.9; public double Giang { get; set; } = 0.95;
        public string Nguon { get; set; } = "";
    }

    public sealed class DoManhGioiHanThep
    {
        public string CotVaKeo { get; set; } = "180-60a";
        public double CotNhoNhat { get; set; } = 120;
        public double GiangNen { get; set; } = 200; public double GiangKeo { get; set; } = 400; public double GiangKeoCoCauTruc { get; set; } = 300;
        public string Nguon { get; set; } = "";
    }

    public sealed class BienDangThep
    {
        public double KeoVong { get; set; } = 250; public double DamCauTrucVong { get; set; } = 500; public double XaGoVong { get; set; } = 200;
        public double ChuyenViDinhCotKhongCauTruc { get; set; } = 150; public double ChuyenViDinhCotCoCauTruc { get; set; } = 300;
        public string Nguon { get; set; } = "";
    }

    public sealed class ChieuDaiTinhToanThep
    {
        public string KeoTrongMatPhang { get; set; } = "nhip";
        public int ChongXienMoiNXaGo { get; set; } = 2;
        public string CotNgoaiMatPhangDiem { get; set; } = "chan,vai,dinh";
        public string Nguon { get; set; } = "";
    }

    public sealed class SuonBungThep { public double KhoangCachTheoHw { get; set; } = 2; public double LamDaMax { get; set; } = 5.5; public string Nguon { get; set; } = ""; }
    public sealed class HeSoSuDungThep { public double ToiDa { get; set; } = 0.95; public double HopLyTu { get; set; } = 0.8; public string Nguon { get; set; } = ""; }

    public sealed class ThuVienI
    {
        public List<double> H { get; set; } = new(); public List<double> B { get; set; } = new();
        public List<double> Tw { get; set; } = new(); public List<double> Tf { get; set; } = new();
        public double BTrenHMin { get; set; } = 0.25; public double BTrenHMax { get; set; } = 0.8; public double BTrenTfMax { get; set; } = 30;
        public List<double> NachTrenKeo { get; set; } = new() { 1.0, 1.25, 1.5, 1.75, 2.0 };
        /// <summary>Cột vát: các tỷ lệ chiều cao tiết diện chân / đầu cột được thử.</summary>
        public List<double> ChanTrenDauCot { get; set; } = new() { 0.4, 0.5, 0.6, 0.75 };
        public string Nguon { get; set; } = "";
    }

    public sealed class KichThuocXaGo { public double H { get; set; } public double B { get; set; } public double C { get; set; } }

    public sealed class ThuVienXaGo
    {
        public List<string> Loai { get; set; } = new() { "C", "Z" };
        public List<KichThuocXaGo> KichThuoc { get; set; } = new();
        public List<double> T { get; set; } = new();
        public double F { get; set; } = 290;
        /// <summary>Giới hạn h/t của xà gồ khi tự chọn (bù cho việc chưa tính tiết diện hữu hiệu thành mỏng).</summary>
        public double HTrenTMax { get; set; } = 120;
        public string Nguon { get; set; } = "";
    }

    public sealed class ThuVienThep
    {
        public ThuVienI I { get; set; } = new();
        public ThuVienXaGo XaGo { get; set; } = new();
        public List<double> GiangTron { get; set; } = new();
        public List<string> GiangGoc { get; set; } = new();
    }

    public sealed class DamCauTrucThep
    {
        public double GammaF1 { get; set; } = 1.1; public double PsiHaiCauTruc { get; set; } = 0.85; public double HeSoDong { get; set; } = 1.1; public double LefHeSo { get; set; } = 3.25;
        public string Nguon { get; set; } = "";
    }

    public sealed class GiangThep { public string Nguon { get; set; } = ""; }

    /// <summary>Tính chân cột: bu lông neo, bản đế, sườn, đường hàn, truyền lực cắt.</summary>
    public sealed class ChanCotThep
    {
        public string CapBen { get; set; } = "5.6";
        public double FyBuLong { get; set; } = 300;
        /// <summary>fba = HeSoFba·fy.</summary>
        public double HeSoFba { get; set; } = 0.8;
        /// <summary>Hệ số k0 tính diện tích bu lông neo: tải tĩnh / tải động (cầu trục).</summary>
        public double K0Tinh { get; set; } = 1.05;
        public double K0Dong { get; set; } = 1.35;
        public List<double> DuongKinh { get; set; } = new() { 20, 24, 27, 30, 36, 42, 48 };
        /// <summary>Chiều sâu chôn bu lông móc = HeSoNeo·d với thép có fba = RbaGoc trong bê tông có Rbt = RbtGoc.</summary>
        public double HeSoNeo { get; set; } = 25;
        public double RbaGoc { get; set; } = 145;
        public double RbtGoc { get; set; } = 0.66;
        public double HeSoMaSat { get; set; } = 0.25;
        /// <summary>Hệ số ψ khi ứng suất ép phân bố không đều.</summary>
        public double PsiKhongDeu { get; set; } = 0.75;
        /// <summary>γc của bản đế chịu tải tĩnh, dày đến 40 mm và 40–60 mm; có cầu trục lấy 1.</summary>
        public double GammaBanDe40 { get; set; } = 1.2;
        public double GammaBanDe60 { get; set; } = 1.15;
        public double Fwf { get; set; } = 180;
        public double BetaF { get; set; } = 0.7;
        public double BetaS { get; set; } = 1.0;
        /// <summary>Bản đế và bu lông nhỏ nhất theo cấu tạo: cột khung, cột hồi.</summary>
        public double DayNhoNhat { get; set; } = 20;
        public double DuongKinhNhoNhat { get; set; } = 24;
        public double DuongKinhNhoNhatCotHoi { get; set; } = 20;
        public string Nguon { get; set; } = "";
    }

    /// <summary>Cấu hình thiết kế thép (mốc 7 luồng A), tệp nhúng <c>thiet_ke_thep.json</c>.</summary>
    public sealed class CauHinhThietKeThep
    {
        public List<string> GhiChu { get; set; } = new();
        public VatLieuThep VatLieu { get; set; } = new();
        public GammaCThep GammaC { get; set; } = new();
        public DoManhGioiHanThep DoManhGioiHan { get; set; } = new();
        public BienDangThep BienDang { get; set; } = new();
        public ChieuDaiTinhToanThep ChieuDaiTinhToan { get; set; } = new();
        public SuonBungThep SuonBung { get; set; } = new();
        public HeSoSuDungThep HeSoSuDung { get; set; } = new();
        public ThuVienThep ThuVien { get; set; } = new();
        public DamCauTrucThep DamCauTruc { get; set; } = new();
        public GiangThep Giang { get; set; } = new();
        public ChanCotThep ChanCot { get; set; } = new();

        public static CauHinhThietKeThep MacDinh()
        {
            var asm = typeof(CauHinhThietKeThep).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Structural.CauHinh.thiet_ke_thep.json")!;
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhThietKeThep>(r.ReadToEnd());
        }

        public static CauHinhThietKeThep DocTep(string duong) => JsonTuyChon.Doc<CauHinhThietKeThep>(File.ReadAllText(duong));
    }
}
