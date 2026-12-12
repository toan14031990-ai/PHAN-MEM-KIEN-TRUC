using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.CauHinh
{
    /// <summary>Mọi hệ số, bảng tra dùng để lập tải trọng và tổ hợp. Mặc định đọc từ <c>tai_trong.json</c> (nhúng trong thư viện);
    /// thay bằng tệp công ty qua <c>--cau-hinh-tai</c>. Mỗi mục có trường <c>nguon</c> ghi căn cứ tiêu chuẩn và điều khoản.</summary>
    public sealed class CauHinhTaiTrong
    {
        public string TieuChuan { get; set; } = "";
        public List<string> GhiChu { get; set; } = new();
        public CauHinhTinhTai TinhTai { get; set; } = new();
        public CauHinhHoatTai HoatTai { get; set; } = new();
        public CauHinhGio Gio { get; set; } = new();
        public CauHinhCauTruc CauTruc { get; set; } = new();
        public CauHinhToHop ToHop { get; set; } = new();

        public static CauHinhTaiTrong MacDinh()
        {
            var asm = typeof(CauHinhTaiTrong).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Structural.CauHinh.tai_trong.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình tai_trong.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhTaiTrong>(r.ReadToEnd());
        }

        public static CauHinhTaiTrong DocTep(string duongDan) => JsonTuyChon.Doc<CauHinhTaiTrong>(File.ReadAllText(duongDan));
    }

    /// <summary>Một giá trị có ghi căn cứ.</summary>
    public sealed class HeSo
    {
        public double GiaTri { get; set; }
        public string Nguon { get; set; } = "";
    }

    // ───────────────────────────── tĩnh tải ─────────────────────────────

    public sealed class CauHinhTinhTai
    {
        /// <summary>Hệ số độ tin cậy γf theo nhóm vật liệu: Thep, Btct, Xay, NhaMay (vật liệu bao che, cách nhiệt sản xuất tại nhà máy), CongTruong (lớp hoàn thiện làm tại công trường).</summary>
        public Dictionary<string, HeSo> HeSoTinCay { get; set; } = new();
        /// <summary>γf khi giảm tĩnh tải làm bất lợi hơn (gió hút lật, nhổ).</summary>
        public HeSo HeSoCoLoi { get; set; } = new();
        /// <summary>Trọng lượng riêng, kN/m³.</summary>
        public Dictionary<string, HeSo> TrongLuongRieng { get; set; } = new();
        /// <summary>Tôn: g = 78,5 kN/m³ × dày × hệ số sóng.</summary>
        public HeSo HeSoSongTon { get; set; } = new();
        /// <summary>Tấm panel: g = a + b × dày (mm), kN/m².</summary>
        public Dictionary<string, PanelTrongLuong> Panel { get; set; } = new();
        /// <summary>Khối lượng riêng vật liệu cách nhiệt, kg/m³.</summary>
        public Dictionary<string, HeSo> CachNhiet { get; set; } = new();
        public HeSo LuoiThep { get; set; } = new();
        /// <summary>Xà gồ mái và hệ giằng mái quy về m² mặt mái (sơ bộ), kN/m².</summary>
        public HeSo XaGoVaGiangMai { get; set; } = new();
        /// <summary>Xà gồ tường (xà gồ vách) quy về m² tường, kN/m².</summary>
        public HeSo XaGoTuong { get; set; } = new();
        /// <summary>Lớp trát tường xây (tổng hai mặt), m.</summary>
        public HeSo DayTratTuong { get; set; } = new();
        /// <summary>Tiết diện I tổ hợp sơ bộ từ h, b: tw = max(twMin, h / tyLeBung), tf = max(tfMin, b / tyLeCanh).</summary>
        public TietDienISoBo TietDienI { get; set; } = new();
        /// <summary>Dầm cầu trục + ray + phụ kiện, kN/m, theo sức nâng (tra gần đúng, nội suy).</summary>
        public List<DiemBang> DamCauTruc { get; set; } = new();
        public string NguonDamCauTruc { get; set; } = "";
        public CauHinhSan San { get; set; } = new();
    }

    public sealed class PanelTrongLuong
    {
        public double A { get; set; }
        public double B { get; set; }
        public string Nguon { get; set; } = "";
    }

    public sealed class TietDienISoBo
    {
        public double TwMin { get; set; } = 6;
        public double TyLeBung { get; set; } = 100;
        public double TfMin { get; set; } = 8;
        public double TyLeCanh { get; set; } = 25;
        /// <summary>Hệ số kể sườn, bản mã, bu lông.</summary>
        public double HeSoCauTao { get; set; } = 1.1;
        public string Nguon { get; set; } = "";
    }

    public sealed class DiemBang
    {
        public double X { get; set; }
        public double Y { get; set; }
    }

    public sealed class CauHinhSan
    {
        /// <summary>Chiều dày bản sàn BTCT sơ bộ, mm.</summary>
        public double DayBan { get; set; } = 120;
        public string NguonDayBan { get; set; } = "";
        public List<LopCauTao> LopHoanThien { get; set; } = new();
        /// <summary>Tường ngăn nhẹ quy đổi phân bố đều trên sàn, kN/m².</summary>
        public LopCauTao TuongNganQuyDoi { get; set; } = new();
    }

    public sealed class LopCauTao
    {
        public string Ten { get; set; } = "";
        /// <summary>Tải tiêu chuẩn, kN/m².</summary>
        public double GiaTri { get; set; }
        /// <summary>Nhóm γf (khoá trong HeSoTinCay).</summary>
        public string Nhom { get; set; } = "CongTruong";
        public string Nguon { get; set; } = "";
    }

    // ───────────────────────────── hoạt tải ─────────────────────────────

    public sealed class CauHinhHoatTai
    {
        public HoatTaiCongNang Mai { get; set; } = new();
        /// <summary>Hoạt tải sàn theo công năng; phòng được gán theo từ khoá trong tên (không dấu, chữ thường).</summary>
        public List<HoatTaiCongNang> CongNang { get; set; } = new();
        /// <summary>Mã công năng mặc định cho phòng không khớp từ khoá nào.</summary>
        public string MacDinh { get; set; } = "B1";
        public string HanhLang { get; set; } = "B4";
        public string Wc { get; set; } = "B1";
        public string CauThang { get; set; } = "B4";
        public HoatTaiCongNang SanThaoTac { get; set; } = new();

        public HoatTaiCongNang Tim(string ma) => CongNang.FirstOrDefault(c => c.Ma == ma) ?? CongNang.First();
    }

    public sealed class HoatTaiCongNang
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        /// <summary>Giá trị tiêu chuẩn phân bố đều, kN/m².</summary>
        public double GiaTri { get; set; }
        public double GammaF { get; set; } = 1.3;
        public List<string> TuKhoa { get; set; } = new();
        public string Nguon { get; set; } = "";
    }

    // ───────────────────────────── gió ─────────────────────────────

    public sealed class CauHinhGio
    {
        /// <summary>Áp lực gió cơ sở W0 (3 s, chu kỳ lặp 20 năm) theo vùng I…V, kN/m².</summary>
        public Dictionary<string, double> W0 { get; set; } = new();
        public string NguonW0 { get; set; } = "";
        /// <summary>Lượng giảm W0 cho tiểu vùng A (ảnh hưởng bão yếu), kN/m².</summary>
        public Dictionary<string, double> GiamTieuVungA { get; set; } = new();
        public string NguonGiamTieuVungA { get; set; } = "";
        /// <summary>Hệ số đổi chu kỳ lặp 20 năm → 10 năm: W3s,10 = γT × W0.</summary>
        public HeSo HeSoChuKyLap { get; set; } = new();
        public Dictionary<string, DiaHinhGio> DiaHinh { get; set; } = new();
        public string NguonDiaHinh { get; set; } = "";
        /// <summary>Hệ số giật Gf cho công trình cứng (T1 ≤ 1 s).</summary>
        public HeSo Gf { get; set; } = new();
        public HeSo GammaF { get; set; } = new();
        /// <summary>"ChieuCaoNha": ze = h cho mọi mặt (h ≤ b); "TheoCaoDo": tường đón gió lấy k(z) theo cao độ.</summary>
        public string CachLayZe { get; set; } = "ChieuCaoNha";
        public string NguonZe { get; set; } = "";
        /// <summary>Áp lực trong ci (hai trường hợp dấu).</summary>
        public double CiDuong { get; set; } = 0.2;
        public double CiAm { get; set; } = -0.2;
        public string NguonCi { get; set; } = "";
        /// <summary>Tường nhà chữ nhật, vùng D (đón gió) và E (khuất gió) theo h/d.</summary>
        public List<HangTuong> TuongDE { get; set; } = new();
        /// <summary>Tường song song chiều gió, vùng A, B, C.</summary>
        public Dictionary<string, double> TuongABC { get; set; } = new();
        public string NguonTuong { get; set; } = "";
        /// <summary>Mái dốc hai phía, gió vuông góc nóc (θ = 0°): F, G, H, I, J; mỗi vùng [âm, dương].</summary>
        public List<HangMai> MaiTheta0 { get; set; } = new();
        /// <summary>Mái dốc hai phía, gió dọc nóc (θ = 90°): F, G, H, I.</summary>
        public List<HangMai> MaiTheta90 { get; set; } = new();
        public string NguonMai { get; set; } = "";
        /// <summary>Phương án áp lực dương trên mái đón gió chỉ lập khi ce dương ≥ ngưỡng này.</summary>
        public double NguongApLucDuong { get; set; } = 0.1;
        /// <summary>Nhà nhiều nhịp: các nhịp sau nhịp đón gió (θ = 0°) lấy ce này cho mọi mặt mái.</summary>
        public HeSo CeMaiNhipSau { get; set; } = new();
        public CauHinhGioCuaTroi CuaTroi { get; set; } = new();

        public double LayW0(string vung, out string dienGiai)
        {
            var v = (vung ?? "").Trim().ToUpperInvariant().Replace(" ", "");
            var p = v.Split('-', '.');
            string so = p[0];
            if (!W0.TryGetValue(so, out var w)) throw new ArgumentException($"Vùng gió '{vung}' không có trong bảng W0 cấu hình (I, II, III, IV, V kèm tiểu vùng A/B, ví dụ II-B).");
            dienGiai = $"vùng {so}: W0 = {w:0.00} kN/m²";
            if (p.Length > 1 && p[1] == "A" && GiamTieuVungA.TryGetValue(so, out var g))
            {
                w -= g;
                dienGiai += $", tiểu vùng A giảm {g:0.00} → {w:0.00} kN/m²";
            }
            return w;
        }
    }

    public sealed class DiaHinhGio
    {
        public double Zg { get; set; }
        public double ZMin { get; set; }
        /// <summary>Số mũ: k = 2,01 (z/zg)^(2/α).</summary>
        public double Alpha { get; set; }
        public double KMax { get; set; }
    }

    public sealed class HangTuong
    {
        public double HTrenD { get; set; }
        public double D { get; set; }
        public double E { get; set; }
    }

    public sealed class HangMai
    {
        /// <summary>Góc dốc mái, độ.</summary>
        public double Beta { get; set; }
        public Dictionary<string, double[]> Vung { get; set; } = new();
    }

    public sealed class CauHinhGioCuaTroi
    {
        public double MatDonGio { get; set; } = 0.7;
        public double MatKhuatGio { get; set; } = -0.6;
        public double Mai { get; set; } = -0.8;
        public string Nguon { get; set; } = "";
    }

    // ───────────────────────────── cầu trục ─────────────────────────────

    public sealed class CauHinhCauTruc
    {
        public HeSo GammaF { get; set; } = new();
        public HeSo HeSoDong { get; set; } = new();
        /// <summary>Lực hãm ngang xe con: tỷ lệ (Q + Gxe), móc mềm.</summary>
        public HeSo HamNgangMocMem { get; set; } = new();
        public HeSo HamNgangMocCung { get; set; } = new();
        /// <summary>Lực hãm dọc: tỷ lệ áp lực đứng bánh xe bị hãm.</summary>
        public HeSo HamDoc { get; set; } = new();
        /// <summary>Chế độ làm việc → nhóm A và hệ số tổ hợp 2 / 4 cầu trục.</summary>
        public Dictionary<string, NhomCheDo> CheDo { get; set; } = new();
        public string NguonTohopCauTruc { get; set; } = "";
        /// <summary>Số cầu trục lớn nhất khi tính lực đứng trên một đường ray và trên toàn khung.</summary>
        public int SoCauTrucDungMotRay { get; set; } = 2;
        public int SoCauTrucDungToiDa { get; set; } = 4;
        public int SoCauTrucNgangToiDa { get; set; } = 2;
        public string NguonSoCauTruc { get; set; } = "";
        /// <summary>Catalogue tham khảo cầu trục 2 dầm (thay bằng catalogue nhà cung cấp qua taiTrong.cauTruc[i]).</summary>
        public List<CatalogueCauTruc> Catalogue { get; set; } = new();
        public string NguonCatalogue { get; set; } = "";
        /// <summary>Khoảng cách nhỏ nhất từ móc đến tim ray, mm.</summary>
        public double KhoangCachMoc { get; set; } = 1000;
    }

    public sealed class NhomCheDo
    {
        public string Nhom { get; set; } = "";
        public double Psi2 { get; set; } = 0.85;
        public double Psi4 { get; set; } = 0.7;
    }

    public sealed class CatalogueCauTruc
    {
        /// <summary>Sức nâng, tấn.</summary>
        public double SucNang { get; set; }
        /// <summary>Trọng lượng toàn cầu trục theo nhịp Lk (mm → tấn), nội suy tuyến tính.</summary>
        public List<DiemBang> TrongLuong { get; set; } = new();
        /// <summary>Trọng lượng xe con, tấn.</summary>
        public double XeCon { get; set; }
        /// <summary>Bề rộng cầu trục B và khoảng cách bánh xe K, mm.</summary>
        public double BeRong { get; set; }
        public double KhoangCachBanh { get; set; }
        public int SoBanhMotBen { get; set; } = 2;
    }

    // ───────────────────────────── tổ hợp ─────────────────────────────

    public sealed class CauHinhToHop
    {
        /// <summary>ψ cho tải tạm thời ngắn hạn: chủ đạo, thứ hai, các tải còn lại.</summary>
        public List<double> PsiNganHan { get; set; } = new() { 1.0, 0.9, 0.7 };
        public string NguonPsiNganHan { get; set; } = "";
        /// <summary>ψ trong tổ hợp đặc biệt: tải ngắn hạn chủ đạo, các tải còn lại.</summary>
        public List<double> PsiDacBiet { get; set; } = new() { 0.5, 0.3 };
        public string NguonPsiDacBiet { get; set; } = "";
        /// <summary>Số tải tạm thời ngắn hạn lớn nhất trong một tổ hợp.</summary>
        public int SoTacDongToiDa { get; set; } = 3;
        /// <summary>Lập thêm tổ hợp tĩnh tải × hệ số có lợi + gió (kiểm tra nhổ, lật).</summary>
        public bool XetTinhTaiCoLoi { get; set; } = true;
        /// <summary>Lập thêm tổ hợp tiêu chuẩn (TTGH II, γf = 1).</summary>
        public bool LapToHopTieuChuan { get; set; } = true;
    }
}
