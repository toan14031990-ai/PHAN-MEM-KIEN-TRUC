using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Một mặt mái phẳng chạy suốt chiều dài nhà, giới hạn theo phương ngang nhà Y0 &lt; Y1.
    /// <see cref="Zt0"/>, <see cref="Zt1"/> là cao độ mặt trên kèo tại Y0, Y1 (mm); nước chảy về phía thấp.</summary>
    public sealed class MatMaiDinhVi
    {
        public double Y0 { get; set; }
        public double Y1 { get; set; }
        public double Zt0 { get; set; }
        public double Zt1 { get; set; }
        /// <summary>Mép thấp nằm ở Y0 (true) hay Y1 (false).</summary>
        public bool ThapOY0 => Zt0 <= Zt1;
        public double Rong => Y1 - Y0;
        public double Zt(double y) => Zt0 + (Zt1 - Zt0) * (y - Y0) / (Y1 - Y0);
        public bool Chua(double y, double du = 0.5) => y >= Y0 - du && y <= Y1 + du;
    }

    public sealed class OngThoatNuocDinhVi
    {
        public string Ma { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public double DuongKinh { get; set; }
        public string VatLieu { get; set; } = "";
        /// <summary>Trục ngang của cột mà ống bám theo.</summary>
        public string TrucNgang { get; set; } = "";
        /// <summary>Ống đi trong nhà (máng giữa, sênô) hay ngoài tường.</summary>
        public bool TrongNha { get; set; }
        public MangXoiDinhVi Mang { get; set; } = null!;
        /// <summary>Hộp thu nước ngoài tường ở đầu ống (tường chắn mái): cao độ đáy, đỉnh; null = ống nối thẳng đáy máng.</summary>
        public (double Z0, double Z1)? HopThu { get; set; }
        /// <summary>Cao độ đầu trên của ống đứng.</summary>
        public double ZDauOng => HopThu?.Z0 ?? Mang.CaoDoMieng - Mang.Sau;
    }

    public sealed class MangXoiDinhVi
    {
        public string Ma { get; set; } = "";
        public bool Giua { get; set; }
        /// <summary>Tim máng theo phương ngang nhà, mm.</summary>
        public double Y { get; set; }
        /// <summary>Trục dọc gần nhất (A, B… ) để ghi chú.</summary>
        public string Truc { get; set; } = "";
        public double X0 { get; set; }
        public double X1 { get; set; }
        public double Rong { get; set; }
        public double Sau { get; set; }
        /// <summary>Chiều cao thành phía tường chắn mái, mm; 0 = bằng thành phía mái.</summary>
        public double SauTuong { get; set; }
        /// <summary>Cao độ đáy máng.</summary>
        public double CaoDoDay => CaoDoMieng - Sau;
        /// <summary>Kích thước ghi trên bảng, ghi chú: rộng x sâu, máng sau tường chắn mái thêm thành phía tường.</summary>
        public string KichThuoc => SauTuong > 0 ? $"{Rong:0}x{Sau:0}/{SauTuong:0}" : $"{Rong:0}x{Sau:0}";
        /// <summary>Độ dốc đáy máng, %.</summary>
        public double DoDoc { get; set; }
        public string VatLieu { get; set; } = "";
        /// <summary>Cao độ miệng máng, mm.</summary>
        public double CaoDoMieng { get; set; }
        /// <summary>Diện tích mái (mặt bằng) thu nước về máng, m².</summary>
        public double DienTichThu { get; set; }
        public List<OngThoatNuocDinhVi> Ong { get; set; } = new();
        /// <summary>Hoành độ các điểm phân thuỷ (cao nhất) trên máng; nước chảy từ đây về ống gần nhất.</summary>
        public List<double> DiemCao { get; set; } = new();
        /// <summary>Căn cứ chọn số ống, ghi vào bảng.</summary>
        public string CanCu { get; set; } = "";
    }

    public sealed class CuaTroiDinhVi
    {
        public LoaiThongGioMai Loai { get; set; }
        /// <summary>Tên trên bản vẽ theo loại.</summary>
        public string Ten => TenLoai(Loai);
        public static string TenLoai(LoaiThongGioMai l) => l switch { LoaiThongGioMai.NocGio => "Nóc gió", LoaiThongGioMai.CuaTroi => "Cửa trời", _ => "Mái thông gió" };
        /// <summary>Tim cửa trời (nóc mái) theo Y.</summary>
        public double YTim { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public double X0 { get; set; }
        public double X1 { get; set; }
        /// <summary>Cao độ mặt mái chính tại mép cửa trời (chân lá chớp).</summary>
        public double ZChan { get; set; }
        /// <summary>Cao độ diềm mái cửa trời (đỉnh lá chớp).</summary>
        public double ZDiem { get; set; }
        /// <summary>Cao độ đỉnh mái cửa trời (mặt tôn).</summary>
        public double ZDinh { get; set; }
        /// <summary>Mái cửa trời vươn ra ngoài lá chớp mỗi bên, mm.</summary>
        public double Vuon { get; set; } = 300;
        /// <summary>Thép hình khung nóc gió (chỉ dùng khi là nóc gió).</summary>
        public ThepNocGio Thep { get; set; } = ThepNocGio.Nhe;
        /// <summary>Bề dày, bề rộng cánh, chiều cao xà gồ C đỡ tôn nóc gió, mm.</summary>
        public double DayXaGo { get; set; } = 2;
        public double CanhXaGo { get; set; } = 50;
        public double CaoXaGo { get; set; } = HinhNocGio.CaoXaGoDo;
        /// <summary>Số hàng xà gồ mái nóc mỗi bên.</summary>
        public int HangXaGoMai { get; set; } = 2;
        /// <summary>Tên thép dầm phụ đỡ khung đầu; trống: theo bước khung.</summary>
        public string? DamPhu { get; set; }
        public bool BuLongXuyenDam { get; set; }

        /// <summary>Bản sao mang cỡ thép <paramref name="t"/>; ô trống giữ cỡ đang có.</summary>
        public CuaTroiDinhVi VoiCo(NocGioTuChon? t)
        {
            var c = (CuaTroiDinhVi)MemberwiseClone();
            if (t == null) return c;
            c.Thep = ThepNocGio.TheoTen(t.Khung) ?? c.Thep;
            c.CaoXaGo = t.XaGoCao ?? c.CaoXaGo; c.CanhXaGo = t.XaGoCanh ?? c.CanhXaGo; c.DayXaGo = t.XaGoDay ?? c.DayXaGo;
            c.HangXaGoMai = t.HangXaGoMai ?? c.HangXaGoMai; c.DamPhu = t.DamPhu ?? c.DamPhu; c.BuLongXuyenDam |= t.BuLongXuyenDam == true;
            return c;
        }
        /// <summary>Khung ngang tại hoành độ x đỡ nóc gió (khung đầu hồi có thể lệch trục vài trăm mm).</summary>
        public bool CoKhung(double x) => x > X0 - 400 && x < X1 + 400;
    }

    public sealed class TamLaySangDinhVi
    {
        public double X0 { get; set; }
        public double X1 { get; set; }
        public double Y0 { get; set; }
        public double Y1 { get; set; }
        public double DienTich => (X1 - X0) * (Y1 - Y0) / 1e6;
    }

    /// <summary>Tiết diện khung dùng để vẽ mặt cắt (người dùng nhập hoặc sơ bộ theo quy tắc kinh nghiệm).</summary>
    public sealed class KetCauSoBo
    {
        public bool LaThep { get; set; } = true;
        /// <summary>Bản vẽ kiến trúc thể hiện kèo thép: khung thép, hoặc cột bê tông đỡ kèo thép như bản vẽ mẫu (khi chưa nhập, chưa tính dầm mái BTCT).</summary>
        public bool KeoThep { get; set; } = true;
        public double KeoH { get; set; }
        public double KeoB { get; set; }
        public double NachH { get; set; }
        public double NachDai { get; set; }
        public double XaGoCao { get; set; }
        public Dictionary<Core.CauHinh.LoaiCot, (double B, double H)> Cot { get; set; } = new();
        /// <summary>"người dùng nhập" hoặc mô tả quy tắc sơ bộ.</summary>
        public string NguonKeo { get; set; } = "";
        public string NguonCot { get; set; } = "";
    }

    public sealed record CaoDoMoc(string Ten, double CaoDo);

    /// <summary>Khe hở (tĩnh không) của một cầu trục đã tính khi dựng mái (mốc 3); rà soát tiêu chuẩn (mốc 12) đọc lại, không tính lại.</summary>
    public sealed class KheHoCauTrucDinhVi
    {
        /// <summary>Chỉ số trong danh sách cauTruc của tệp nhập.</summary>
        public int ChiSo { get; set; }
        public int Nhip { get; set; }
        public double SucNang { get; set; }
        public double Hk { get; set; }
        public double B1 { get; set; }
        public double CaoDoDinhRay { get; set; }
        /// <summary>Cao độ điểm cao nhất cầu trục = đỉnh ray + Hk.</summary>
        public double CaoDoDinhCauTruc { get; set; }
        /// <summary>Khe hở đứng nhỏ nhất đến mặt dưới kèo/nách khung, mm, và vị trí (toạ độ Y, mô tả).</summary>
        public double KheHoDung { get; set; }
        public double YKheHoDung { get; set; }
        public string ViTriKheHoDung { get; set; } = "";
        /// <summary>Khe hở ngang từ mút cầu trục đến mặt trong cột hai bên, mm.</summary>
        public double KheHoNgangTrai { get; set; }
        public double KheHoNgangPhai { get; set; }
        public string TrucTrai { get; set; } = "";
        public string TrucPhai { get; set; } = "";
        /// <summary>Tim hai ray (toạ độ Y).</summary>
        public double YRay1 { get; set; }
        public double YRay2 { get; set; }
        /// <summary>Đường chạy dọc nhà (dầm cầu trục, ray, chặn cuối ray, phạm vi với tới).</summary>
        public DoanChay Doan { get; set; } = new();
    }

    /// <summary>Tên các mốc cao độ dùng chung cho mặt đứng, mặt cắt, mặt bằng mái.</summary>
    public static class TenCaoDo
    {
        public const string Nen = "NỀN XƯỞNG";
        public const string San = "SÂN";
        public const string DinhTuongXay = "ĐỈNH TƯỜNG XÂY";
        public const string DinhRay = "ĐỈNH RAY";
        public const string VaiCot = "VAI CỘT";
        public const string DinhCot = "ĐỈNH CỘT";
        public const string DinhCotCao = "ĐỈNH CỘT PHÍA CAO";
        public const string DinhMai = "ĐỈNH MÁI";
        public const string DinhCuaTroi = "ĐỈNH CỬA TRỜI", DinhNocGio = "ĐỈNH NÓC GIÓ";
        /// <summary>Tên mốc đỉnh theo loại cửa trời của mái.</summary>
        public static string DinhThongGio(MoHinhMai m) => m.CuaTroi.Any(c => c.Loai == LoaiThongGioMai.NocGio) ? DinhNocGio : DinhCuaTroi;
        public const string DinhSeno = "ĐỈNH SÊNÔ", DinhChanMai = "ĐỈNH TƯỜNG CHẮN MÁI";
        public const string MiengMang = "MIỆNG MÁNG";
    }

    /// <summary>Kết quả dựng mái: mặt mái, nóc, máng xối, ống thoát nước, cửa trời, tấm lấy sáng, cao độ và kết cấu sơ bộ.
    /// Mặt bằng mái, mặt đứng, mặt cắt đều đọc cao độ từ đây nên luôn khớp nhau.</summary>
    public sealed class MoHinhMai
    {
        public DangMai Dang { get; set; }
        /// <summary>Độ dốc, %.</summary>
        public double DoDoc { get; set; }
        public KieuDiemMai DiemMai { get; set; }
        public double VuonMai { get; set; }
        public double VuonMaiHoi { get; set; }
        public double CaoSeno { get; set; }
        public double DaySeno { get; set; } = 220;
        /// <summary>Tường chắn mái bốn mặt nhà; null = không có.</summary>
        public TuongChanMaiDinhVi? ChanMai { get; set; }
        /// <summary>Hai mép ngoài của tôn mái theo Y. Trùng mép kèo khi không có tường chắn mái; có thì tôn dừng ở lòng máng xối phía trong tường.</summary>
        public double MepTon0 { get; set; } = double.NegativeInfinity;
        public double MepTon1 { get; set; } = double.PositiveInfinity;
        /// <summary>Phần mặt mái có lợp tôn.</summary>
        public (double A, double B) DoanTon(MatMaiDinhVi m) => (Math.Max(m.Y0, MepTon0), Math.Min(m.Y1, MepTon1));
        /// <summary>Tổng bề rộng tôn mái trên mặt bằng, mm.</summary>
        public double RongTon => Mat.Sum(m => { var (a, b) = DoanTon(m); return Math.Max(0, b - a); });
        /// <summary>Cao độ đỉnh tường bao tại y: có tường chắn thì chạy tới đỉnh tường chắn, chỗ mái cao hơn thì theo mái (<paramref name="zMai"/>).</summary>
        public double ZDinhTuong(double zMai) => ChanMai == null || double.IsNaN(zMai) ? zMai : Math.Max(ChanMai.ZDinh, zMai);
        /// <summary>Mọi chỗ gãy của đỉnh tường hồi: mép mặt mái, nóc và chỗ mặt trên kèo cắt đỉnh tường chắn.</summary>
        public IEnumerable<double> ChoGay(Func<double, double> zMai)
        {
            var ds = Mat.SelectMany(m => new[] { m.Y0, m.Y1 }).Concat(Noc);
            if (ChanMai is not { } c) return ds;
            return ds.Concat(Mat.SelectMany(m =>
            {
                double a = zMai(m.Y0 + 1), b = zMai(m.Y1 - 1);
                return (a - c.ZDinh) * (b - c.ZDinh) < 0 ? new[] { m.Y0 + 1 + (m.Rong - 2) * (c.ZDinh - a) / (b - a) } : new double[0];
            }));
        }
        /// <summary>Mép mái theo X và Y (mm).</summary>
        public double XMin { get; set; }
        public double XMax { get; set; }
        public double YMin { get; set; }
        public double YMax { get; set; }
        public List<MatMaiDinhVi> Mat { get; set; } = new();
        /// <summary>Y của các nóc (đỉnh hai mái).</summary>
        public List<double> Noc { get; set; } = new();
        public List<MangXoiDinhVi> MangXoi { get; set; } = new();
        public List<OngThoatNuocDinhVi> Ong => MangXoi.SelectMany(m => m.Ong).ToList();
        public List<CuaTroiDinhVi> CuaTroi { get; set; } = new();
        public List<TamLaySangDinhVi> TamLaySang { get; set; } = new();
        public string VatLieuTamLaySang { get; set; } = "";
        public double TyLeLaySangThucTe { get; set; }
        public LoaiTonMai LoaiTon { get; set; }
        public double DayTon { get; set; }
        public string MauTon { get; set; } = "";
        public CachNhietKhaiBao CachNhiet { get; set; } = new();
        public bool Luoi { get; set; }
        /// <summary>Các lớp mái từ trên xuống, để ghi chú mặt cắt.</summary>
        public List<string> LopMai { get; set; } = new();
        public List<string> LopNen { get; set; } = new();
        public double DayNen { get; set; } = 350;
        public KetCauSoBo KetCau { get; set; } = new();
        /// <summary>Chiều dày từ mặt trên kèo đến mặt tôn, đo theo phương đứng.</summary>
        public double DayMaiDung { get; set; }
        /// <summary>Chiều dày tấm mái kể trên lưng xà gồ, vuông góc mái (mm).</summary>
        public double DaySongTon { get; set; }
        public double CaoDoDinhCot { get; set; }
        public List<CaoDoMoc> CaoDo { get; set; } = new();
        /// <summary>Khe hở cầu trục đã kiểm tra (mốc 3), một mục mỗi cầu trục hợp lệ.</summary>
        public List<KheHoCauTrucDinhVi> KheHoCauTruc { get; set; } = new();

        public double DienTichMai => RongTon * (XMax - XMin) / 1e6;

        /// <summary>Mặt mái chứa y (ưu tiên mặt có mép trên tại y nếu y nằm đúng chỗ gãy).</summary>
        public MatMaiDinhVi? MatTai(double y) => Mat.Where(m => m.Chua(y)).OrderByDescending(m => m.Zt(Math.Max(m.Y0, Math.Min(m.Y1, y)))).FirstOrDefault();
        /// <summary>Cao độ mặt trên kèo tại y (lấy mặt cao hơn nếu y nằm trên chỗ gãy).</summary>
        public double Zt(double y)
        {
            var m = MatTai(y);
            if (m != null) return m.Zt(Math.Max(m.Y0, Math.Min(m.Y1, y)));
            // Ngoài mép mái (vd mặt ngoài tường sênô): kéo dài mặt mái gần nhất.
            var g = Mat.OrderBy(x => Math.Min(Math.Abs(x.Y0 - y), Math.Abs(x.Y1 - y))).FirstOrDefault();
            return g == null ? double.NaN : g.Zt(y);
        }
        /// <summary>Cao độ mặt tôn mái tại y.</summary>
        public double Zs(double y) => Zt(y) + DayMaiDung;
        public double CosAlpha => 1 / Math.Sqrt(1 + DoDoc * DoDoc / 1e4);
        /// <summary>Cao độ mặt dưới kèo tại y, kể cả nách khung tại các cột (thép).</summary>
        public double ZDuoiKeo(double y, IEnumerable<(double YMat, int Huong)> matCot)
        {
            double z = Zt(y) - KetCau.KeoH / CosAlpha;
            if (KetCau.NachDai > 0 && KetCau.NachH > KetCau.KeoH)
                foreach (var (ym, h) in matCot)
                {
                    double d = (y - ym) * h; // khoảng cách từ mặt cột vào trong nhịp
                    if (d < -1 || d > KetCau.NachDai) continue;
                    double t = Math.Max(0, d) / KetCau.NachDai;
                    double sau = KetCau.NachH + (KetCau.KeoH - KetCau.NachH) * t;
                    z = Math.Min(z, Zt(y) - sau / CosAlpha);
                }
            return z;
        }
        public double DinhMai => Mat.Max(m => Math.Max(m.Zt0, m.Zt1)) + DayMaiDung;
        public CaoDoMoc? Moc(string ten) => CaoDo.FirstOrDefault(c => c.Ten == ten);
    }
}
