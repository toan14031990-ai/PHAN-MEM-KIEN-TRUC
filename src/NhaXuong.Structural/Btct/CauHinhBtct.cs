using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Cấu hình thiết kế BTCT và móng (mặc định <c>thiet_ke_btct.json</c>, thay bằng <c>--cau-hinh-btct</c>).</summary>
    public sealed class CauHinhBtct
    {
        public List<string> GhiChu { get; set; } = new();
        public string CanhBao { get; set; } = "";
        public Dictionary<string, BeTongTc> BeTong { get; set; } = new();
        public string NguonBeTong { get; set; } = "";
        public Dictionary<string, ThepTc> Thep { get; set; } = new();
        public double Es { get; set; } = 200000;
        public string NguonThep { get; set; } = "";
        public double GammaB1 { get; set; } = 1.0;
        public string NguonGammaB1 { get; set; } = "";
        public VatLieuChon VatLieu { get; set; } = new();
        public LopBaoVeCh LopBaoVe { get; set; } = new();
        public DuongKinhCh DuongKinh { get; set; } = new();
        public double KhoangHoThanhMin { get; set; } = 25;
        public string NguonKhoangHo { get; set; } = "";
        public DamCh Dam { get; set; } = new();
        public CotCh Cot { get; set; } = new();
        public ChieuDaiTinhToanCh ChieuDaiTinhToan { get; set; } = new();
        public NutCh Nut { get; set; } = new();
        public List<DiemDoVong> DoVong { get; set; } = new();
        public string NguonDoVong { get; set; } = "";
        public SanCh San { get; set; } = new();
        public GiaThanhCh GiaThanh { get; set; } = new();
        public MongCh Mong { get; set; } = new();
        public CocCh Coc { get; set; } = new();

        public static CauHinhBtct MacDinh()
        {
            using var s = typeof(CauHinhBtct).Assembly.GetManifestResourceStream("NhaXuong.Structural.CauHinh.thiet_ke_btct.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình thiet_ke_btct.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhBtct>(r.ReadToEnd());
        }

        public static CauHinhBtct DocTep(string duong) => JsonTuyChon.Doc<CauHinhBtct>(File.ReadAllText(duong));

        public BeTong LayBeTong(string cap)
        {
            if (!BeTong.TryGetValue(cap, out var b)) throw new ArgumentException($"Cấp bê tông '{cap}' không có trong cấu hình (có: {string.Join(", ", BeTong.Keys)}).");
            return new BeTong(cap, b.Rb * GammaB1, b.Rbt * GammaB1, b.RbSer, b.RbtSer, b.Eb, b.PhiCr);
        }

        public CotThep LayThep(string mac)
        {
            if (!Thep.TryGetValue(mac, out var t)) throw new ArgumentException($"Mác thép '{mac}' không có trong cấu hình (có: {string.Join(", ", Thep.Keys)}).");
            return new CotThep(mac, t.Rs, t.Rsc, t.Rsw, t.RsSer, Es);
        }

        /// <summary>Độ võng giới hạn fu = L / tỷ lệ, nội suy theo L (m).</summary>
        public double TyLeDoVong(double l)
        {
            var d = DoVong.OrderBy(x => x.L).ToList();
            if (d.Count == 0) return 250;
            if (l <= d[0].L) return d[0].TyLe;
            for (int i = 0; i + 1 < d.Count; i++)
                if (l <= d[i + 1].L) return d[i].TyLe + (d[i + 1].TyLe - d[i].TyLe) * (l - d[i].L) / (d[i + 1].L - d[i].L);
            return d[d.Count - 1].TyLe;
        }
    }

    public sealed class BeTongTc { public double Rb { get; set; } public double Rbt { get; set; } public double RbSer { get; set; } public double RbtSer { get; set; } public double Eb { get; set; } public double PhiCr { get; set; } }
    public sealed class ThepTc { public double Rs { get; set; } public double Rsc { get; set; } public double Rsw { get; set; } public double RsSer { get; set; } }
    public sealed class VatLieuChon
    {
        public string CapBeTongKhung { get; set; } = "B25";
        public string CapBeTongMong { get; set; } = "B20";
        public string ThepDoc { get; set; } = "CB400-V";
        public string ThepDai { get; set; } = "CB240-T";
        public string ThepSan { get; set; } = "CB240-T";
        public string ThepMong { get; set; } = "CB400-V";
        public string Nguon { get; set; } = "";
    }
    public sealed class LopBaoVeCh { public double Cot { get; set; } = 30; public double Dam { get; set; } = 25; public double San { get; set; } = 15; public double Mong { get; set; } = 50; public string Nguon { get; set; } = ""; }
    public sealed class DuongKinhCh
    {
        public List<double> Doc { get; set; } = new();
        public List<double> Dai { get; set; } = new();
        public List<double> San { get; set; } = new();
        public List<double> Mong { get; set; } = new();
        public List<double> BuocSan { get; set; } = new();
        public List<double> BuocMong { get; set; } = new();
        public List<double> BuocDai { get; set; } = new();
    }
    public sealed class DamCh
    {
        public List<double> B { get; set; } = new();
        public double HMin { get; set; } = 300; public double HMax { get; set; } = 1500; public double BuocH { get; set; } = 50;
        public double TyLeHbMin { get; set; } = 1.5; public double TyLeHbMax { get; set; } = 4;
        public double MuMin { get; set; } = 0.001; public double MuHopLyMin { get; set; } = 0.006; public double MuHopLyMax { get; set; } = 0.02; public double MuMax { get; set; } = 0.03;
        public string Nguon { get; set; } = "";
    }
    public sealed class CotCh
    {
        public List<double> B { get; set; } = new();
        public double HMax { get; set; } = 1000; public double BuocH { get; set; } = 50;
        public double MuHopLyMin { get; set; } = 0.008; public double MuHopLyMax { get; set; } = 0.03; public double MuMaxTong { get; set; } = 0.04;
        public double LamdaMax { get; set; } = 120;
        public string Nguon { get; set; } = "";
    }
    public sealed class ChieuDaiTinhToanCh
    {
        public double LapGhep1Nhip { get; set; } = 1.5; public double LapGhepNhieuNhip { get; set; } = 1.2; public double NgoaiMatPhangLapGhep { get; set; } = 1.2;
        public double ToanKhoi { get; set; } = 1.0; public double VanPhong { get; set; } = 1.0; public double NgoaiMatPhangVanPhong { get; set; } = 1.0;
        public string Nguon { get; set; } = "";
    }
    public sealed class NutCh
    {
        public double AcrcDaiHan { get; set; } = 0.3; public double AcrcNganHan { get; set; } = 0.4;
        public double EpsB1RedNganHan { get; set; } = 0.0015; public double EpsB1RedDaiHan { get; set; } = 0.0028;
        public string Nguon { get; set; } = "";
    }
    public sealed class DiemDoVong { public double L { get; set; } public double TyLe { get; set; } }
    public sealed class SanCh
    {
        public double HMin { get; set; } = 80; public double HMax { get; set; } = 200; public double Buoc { get; set; } = 10;
        public double LOverHMax2Phuong { get; set; } = 45; public double LOverHMax1Phuong { get; set; } = 35;
        public double HeSoPoisson { get; set; } = 0.2; public int ChiaLuoi { get; set; } = 24;
        public string Nguon { get; set; } = "";
    }
    public sealed class GiaThanhCh { public double HeSoThepBeTong { get; set; } = 60; public string Nguon { get; set; } = ""; }
    public sealed class MongCh
    {
        public double GammaTb { get; set; } = 20; public double HeSoPMax { get; set; } = 1.2; public bool ChoPhepPMinAm { get; set; }
        public double HMin { get; set; } = 400; public double HMax { get; set; } = 1500; public double BuocH { get; set; } = 50;
        public double BuocCanh { get; set; } = 100; public double CanhMin { get; set; } = 800; public double CanhDonToiDa { get; set; } = 4500;
        public double TyLeCanhMax { get; set; } = 1.6;
        public double CoMongThemThep { get; set; } = 200; public double CoMongThemBtct { get; set; } = 400;
        public double MuMin { get; set; } = 0.0005;
        public double SucChiuTaiMacDinh { get; set; } = 150; public double ChieuSauChonMongMacDinh { get; set; } = 1500;
        public double ModunBienDangMacDinh { get; set; } = 10000; public double TrongLuongRiengDatMacDinh { get; set; } = 18;
        public double BetaLun { get; set; } = 0.8; public double LunGioiHanBtct { get; set; } = 80; public double LunGioiHanThep { get; set; } = 120;
        public string Nguon { get; set; } = "";
    }
    public sealed class CocCh
    {
        /// <summary>Cọc tròn ly tâm PHC đường kính Canh; ngược lại cọc vuông BTCT cạnh Canh.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public bool Tron { get; set; }
        /// <summary>Cho giãn khoảng cách cọc theo phương mô men (ketCau.gianCoc).</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public bool GianCoc { get; set; }
        public double Canh { get; set; } = 300; public double ChieuDai { get; set; } = 12000; public double SucChiuTai { get; set; } = 400;
        public string CapBeTong { get; set; } = "B25"; public string Thep { get; set; } = "CB400-V"; public int SoThanh { get; set; } = 4; public double Phi { get; set; } = 16;
        public double KhoangCachMin { get; set; } = 3; public double TamCocDenMepDai { get; set; } = 1.0; public double HeSoTangN { get; set; } = 1.2; public double HDaiMin { get; set; } = 500;
        /// <summary>Sức kháng nhổ thiết kế của một cọc Rt,d = tỷ lệ × Rc,d, dùng khi chưa có địa chất để tính theo ma sát thân cọc; 0 = không cho cọc chịu nhổ.</summary>
        public double TyLeSucKhangNho { get; set; } = 0.3;
        /// <summary>Chuyển vị ngang cho phép của đầu cọc, mm (thông lệ thiết kế, tiêu chuẩn để theo yêu cầu công trình).</summary>
        public double ChuyenViNgang { get; set; } = 10;
        /// <summary>Sức chịu nhổ tiêu chuẩn tính theo ma sát thân cọc, kN; null: dùng <see cref="TyLeSucKhangNho"/>.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public double? SucChiuNho { get; set; }
        public string Nguon { get; set; } = "";
    }

    /// <summary>Bê tông dùng tính toán (MPa), Rb, Rbt đã nhân γb1.</summary>
    public sealed record BeTong(string Cap, double Rb, double Rbt, double RbSer, double RbtSer, double Eb, double PhiCr);
    /// <summary>Cốt thép (MPa).</summary>
    public sealed record CotThep(string Mac, double Rs, double Rsc, double Rsw, double RsSer, double Es)
    {
        /// <summary>ξR = 0,8 / (1 + εs,el / εb2), εb2 = 0,0035 (TCVN 5574:2018 8.1.2.2.3).</summary>
        public double XiR => 0.8 / (1 + Rs / Es / 0.0035);
    }
}
