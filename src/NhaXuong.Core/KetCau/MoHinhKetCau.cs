using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.KetCau
{
    public enum LienKetGoi { Ngam, Khop }

    public enum LoaiThanhKhung { Cot, Keo, CotHoi, DamSan }

    /// <summary>Nút của sơ đồ khung ngang phẳng: Y ngang nhà từ trục đầu (mm), Z cao độ so với ±0.000 (mm). Nút nằm trên đường tim cấu kiện.</summary>
    public sealed class NutKhung
    {
        public int So { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        /// <summary>Gối tựa (chân cột): ngàm hoặc khớp; null là nút tự do.</summary>
        public LienKetGoi? Goi { get; set; }
        public string MoTa { get; set; } = "";
    }

    /// <summary>Thanh của sơ đồ khung ngang. Thanh vát (nách khung) có tiết diện đầu khác tiết diện cuối.
    /// KhopDau/KhopCuoi: khớp xoay trong mặt phẳng khung tại đầu thanh (mô men = 0).</summary>
    public sealed class ThanhKhung
    {
        public string Ma { get; set; } = "";
        public LoaiThanhKhung Loai { get; set; }
        public int NutDau { get; set; }
        public int NutCuoi { get; set; }
        public TietDienKc TietDienDau { get; set; } = new();
        public TietDienKc TietDienCuoi { get; set; } = new();
        public bool KhopDau { get; set; }
        public bool KhopCuoi { get; set; }
        public bool Vat => System.Math.Abs(TietDienDau.H - TietDienCuoi.H) > 0.5;
        /// <summary>Trục dọc gắn với thanh (cột) hoặc hai trục đầu nhịp (kèo), để ghi bảng.</summary>
        public string ViTri { get; set; } = "";
    }

    /// <summary>Vai cột đỡ dầm cầu trục: nút trên cột, độ lệch tâm từ tim ray đến tim cột (mm, + theo chiều Y).</summary>
    public sealed class VaiCotKc
    {
        public int Nut { get; set; }
        public string TrucDoc { get; set; } = "";
        public double YCot { get; set; }
        public double YRay { get; set; }
        public double ZVai { get; set; }
        public double LechTam => YRay - YCot;
        public double ChieuCao { get; set; }
        public double ConSon { get; set; }
        public int CauTruc { get; set; }
    }

    /// <summary>Khung ngang tại hoành độ X (tim cột khung). Cột đôi ở khe nhiệt: mỗi cột thuộc một khung riêng.</summary>
    public sealed class KhungNgangKc
    {
        public string Truc { get; set; } = "";
        /// <summary>Tên khung: "K-2", cột đôi khe nhiệt "K-11a" / "K-11b".</summary>
        public string Ten { get; set; } = "";
        public double X { get; set; }
        public bool DauHoi { get; set; }
        public VatLieuKc VatLieu { get; set; }
        public List<NutKhung> Nut { get; set; } = new();
        public List<ThanhKhung> Thanh { get; set; } = new();
        public List<VaiCotKc> Vai { get; set; } = new();
        /// <summary>Vị trí mối nối kèo theo Y (gồm đỉnh nóc), để vẽ chi tiết.</summary>
        public List<double> MoiNoi { get; set; } = new();
        public NutKhung TimNut(int so) => Nut.First(n => n.So == so);
    }

    /// <summary>Một đường cấu kiện thẳng trong không gian (dầm cầu trục, xà gồ, giằng, thanh chống…), toạ độ mm.</summary>
    public sealed class ThanhKhongGian
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double Z0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double Z1 { get; set; }
        public TietDienKc TietDien { get; set; } = new();
        /// <summary>Mặt chứa: "MAI", "TUONG-A", "TUONG-1"…; trục dọc với giằng cột.</summary>
        public string Mat { get; set; } = "";
        public double ChieuDai => System.Math.Sqrt((X1 - X0) * (X1 - X0) + (Y1 - Y0) * (Y1 - Y0) + (Z1 - Z0) * (Z1 - Z0));
    }

    /// <summary>Hàng xà gồ mái chạy dọc nhà tại Y (mặt bằng), cao độ mặt trên kèo Z tại đó.</summary>
    public sealed class HangXaGoMai
    {
        public double Y { get; set; }
        public double Z { get; set; }
        public double X0 { get; set; }
        public double X1 { get; set; }
        public int Mat { get; set; }
    }

    /// <summary>Hàng xà gồ tường trên một mặt (trục biên), tại cao độ Z, chạy từ toạ độ S0 đến S1 dọc mặt.</summary>
    public sealed class HangXaGoTuong
    {
        public string Mat { get; set; } = "";
        public bool DocNha { get; set; }
        public double Z { get; set; }
        public double S0 { get; set; }
        public double S1 { get; set; }
    }

    public enum LoaiMongDinhVi { Don, Coc, Bang }

    /// <summary>Một loại móng (mã M1, M2… / ĐC1… / MB1…): kích thước và cấu tạo dùng chung cho các vị trí cùng mã.</summary>
    public sealed class LoaiMongKc
    {
        public string Ma { get; set; } = "";
        public LoaiMongDinhVi Loai { get; set; }
        /// <summary>Kích thước đế (đài) theo phương X (dọc nhà) và Y (ngang nhà), chiều cao, mm.</summary>
        public double Bx { get; set; }
        public double By { get; set; }
        public double H { get; set; }
        public double CoBx { get; set; }
        public double CoBy { get; set; }
        public double ZDay { get; set; }
        public double ZMat { get; set; }
        /// <summary>Toạ độ cọc trong đài (so với tâm đài), mm.</summary>
        public List<(double X, double Y)> Coc { get; set; } = new();
        /// <summary>Vị trí tim các cột trên móng so với tâm móng (móng ghép cột đôi khe nhiệt có 2 cột).</summary>
        public List<(double X, double Y)> CotTren { get; set; } = new() { (0, 0) };
        /// <summary>Cột trên móng: tiết diện theo X, Y (để vẽ cổ móng, cột).</summary>
        public double CotBx { get; set; }
        public double CotBy { get; set; }
        /// <summary>Cọc tròn ly tâm; ngược lại là cọc vuông.</summary>
        public bool CocTron { get; set; }
        /// <summary>Đường kính cọc tròn hoặc cạnh cọc vuông, mm.</summary>
        public double CanhCoc { get; set; }
        /// <summary>"D300" hoặc "300x300".</summary>
        public string CoCoc => CocTron ? $"D{CanhCoc:0}" : $"{CanhCoc:0}x{CanhCoc:0}";
        public string TenCoc => (CocTron ? "Cọc ly tâm " : "Cọc BTCT ") + CoCoc;
        public double DaiCoc { get; set; }
        /// <summary>Lưới thép đáy theo X, Y: đường kính, bước.</summary>
        public (double Phi, double Buoc) ThepX { get; set; }
        public (double Phi, double Buoc) ThepY { get; set; }
        /// <summary>Cốt thép đáy đã thiết kế (ketCau.mong), null thì dùng lưới sơ bộ.</summary>
        public (double Phi, double Buoc)? ThepKhaiBaoX { get; set; }
        public (double Phi, double Buoc)? ThepKhaiBaoY { get; set; }
        /// <summary>true: kích thước / thép lấy từ móng đã thiết kế (ketCau.mong), không còn là sơ bộ.</summary>
        public bool DaThietKe { get; set; }
        /// <summary>Thép dọc cổ móng (số thanh, đường kính).</summary>
        public (int So, double Phi) ThepCo { get; set; }
        public ChanCotKc? ChanCot { get; set; }
        public double NTinhToan { get; set; }
        public double MTinhToan { get; set; }
        public double ApLucTb { get; set; }
        public double ApLucMax { get; set; }
        /// <summary>Lực lớn nhất một cọc (kN) và hệ số sử dụng lớn nhất của móng đã tính (0 nếu sơ bộ).</summary>
        public double PCocMax { get; set; }
        public double HeSoSuDung { get; set; }
        public string CanCu { get; set; } = "";
        public int SoLuong { get; set; }
        /// <summary>Sườn móng băng (b × h), mm.</summary>
        public double SuonB { get; set; }
        public double SuonH { get; set; }
        public double TheTichBeTong => (Bx * By * H + CoBx * CoBy * System.Math.Max(0, ZMat - (ZDay + H))) / 1e9;
    }

    /// <summary>Cấu tạo chân cột thép: bản đế, bu lông neo; BTCT: liên kết vào cổ móng.</summary>
    public sealed class ChanCotKc
    {
        public LienKetGoi LienKet { get; set; }
        public double BanDeX { get; set; }
        public double BanDeY { get; set; }
        public double BanDeDay { get; set; }
        public int SoBuLong { get; set; }
        public double DuongKinh { get; set; }
        public double ChieuDaiNeo { get; set; }
        /// <summary>Chiều dài cả thanh bu lông neo để đặt hàng: đoạn chôn, lớp vữa 50, bản đế, long đen và đoạn ren (làm tròn 10 mm).</summary>
        public double DaiThanhNeo => System.Math.Round((ChieuDaiNeo + 50 + BanDeDay + 60 + 4 * DuongKinh) / 10) * 10;
        /// <summary>Toạ độ bu lông so với tâm cột (X dọc nhà, Y ngang nhà), mm.</summary>
        public List<(double X, double Y)> BuLong { get; set; } = new();
        public bool CoSuonDe { get; set; }
        /// <summary>Sườn đế ngoài cánh cột: dày, cao; đặt giữa các bu lông mỗi phía (<see cref="SuonNgang"/>).</summary>
        public double SuonDay { get; set; } = 12;
        public double SuonCao { get; set; } = 250;
        /// <summary>Số sườn ngang mỗi bên bụng cột (giữa hai cánh), cùng chiều dày, chiều cao với sườn đế.</summary>
        public int SoSuonBung { get; set; }
        /// <summary>Đường hàn cánh cột – bản đế (0: hàn ngấu hoàn toàn) và sườn – bản đế, mm.</summary>
        public double HanCanh { get; set; } = 8;
        public double HanSuon { get; set; } = 6;
        /// <summary>Chốt chịu cắt hàn dưới bản đế (rộng × cao × dày), 0 nếu không cần.</summary>
        public double ChotRong { get; set; }
        public double ChotCao { get; set; }
        public double ChotDay { get; set; }
        public bool CoChot => ChotDay > 0 && ChotCao > 0;
        /// <summary>Đã tính theo phản lực chân cột (TCVN 5575 / 5574); false là lấy theo cấu tạo.</summary>
        public bool DaTinh { get; set; }
        public double HeSoSuDung { get; set; }
        /// <summary>true: h của cột nằm theo phương X (cột hồi đặt xoay); BanDeX và BuLong đã xoay sẵn theo mặt bằng.</summary>
        public bool Xoay { get; set; }
        /// <summary>Kích thước bản đế và bu lông theo trục cột: B theo bề rộng cánh, H theo chiều cao tiết diện.</summary>
        public double BanDeB => Xoay ? BanDeY : BanDeX;
        public double BanDeH => Xoay ? BanDeX : BanDeY;
        public List<(double B, double H)> BuLongCot => BuLong.Select(p => Xoay ? (p.Y, p.X) : (p.X, p.Y)).ToList();
        /// <summary>Vị trí các sườn đế theo phương b (so với tim cột): giữa hai bu lông kề nhau.</summary>
        public List<double> SuonNgang
        {
            get
            {
                if (!CoSuonDe) return new List<double>();
                var u = BuLongCot.Select(p => System.Math.Round(p.B, 1)).Distinct().OrderBy(x => x).ToList();
                return u.Count < 2 ? new List<double> { 0 } : u.Skip(1).Select((x, i) => (x + u[i]) / 2).ToList();
            }
        }
        /// <summary>Vị trí sườn bụng theo phương h (so với tim cột) khi chiều cao lòng cột là <paramref name="hw"/>.</summary>
        public List<double> SuonBungTai(double hw) => Enumerable.Range(1, SoSuonBung).Select(i => -hw / 2 + hw * i / (SoSuonBung + 1)).ToList();
        public string MoTa => LienKet == LienKetGoi.Ngam ? $"ngàm, {SoBuLong}M{DuongKinh:0}" : $"khớp, {SoBuLong}M{DuongKinh:0}";
    }

    public sealed class MongDinhVi
    {
        public string Ma { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public string ViTri { get; set; } = "";
        public LoaiCot LoaiCot { get; set; }
        /// <summary>Đế móng xoay 90° (cột hồi đặt quay).</summary>
        public bool Xoay { get; set; }
    }

    /// <summary>Dầm (giằng móng, dầm văn phòng, dầm cầu trục) theo một đoạn thẳng trên mặt bằng tại cao độ mặt trên Z.</summary>
    public sealed class DamKc
    {
        public string Ma { get; set; } = "";
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double ZTren { get; set; }
        public TietDienKc TietDien { get; set; } = new();
        public int Tang { get; set; }
        public double ChieuDai => System.Math.Sqrt((X1 - X0) * (X1 - X0) + (Y1 - Y0) * (Y1 - Y0));
    }

    /// <summary>Chặn cuối ray: khối thép I đặt dọc ray trên cánh dầm cầu trục. X là mặt tì (giảm chấn); thân chặn kéo dài Dai về phía Huong
    /// (−1: về phía X nhỏ, ở đầu đường chạy; +1: về phía X lớn, ở cuối đường chạy).</summary>
    public sealed class ChanCuoiRayKc
    {
        public string Ma { get; set; } = "";
        public int CauTruc { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        /// <summary>Cao độ mặt trên dầm cầu trục (chân chặn), mm.</summary>
        public double ZTren { get; set; }
        public int Huong { get; set; }
        public double Dai { get; set; }
        public TietDienKc TietDien { get; set; } = new();
        /// <summary>Chặn ở đầu đường chạy dừng giữa nhà (trước khối văn phòng).</summary>
        public bool DungTruocVanPhong { get; set; }
        public double XNgoai => X + Huong * Dai;
    }

    public sealed class CotKc
    {
        public string Ma { get; set; } = "";
        public QuyTac.CotDinhVi Cot { get; set; } = null!;
        public TietDienKc TietDien { get; set; } = new();
        /// <summary>Cột vát: tiết diện chân đoạn vát, null nếu cột không đổi tiết diện (<see cref="TietDien"/> là đầu cột).</summary>
        public TietDienKc? TietDienChan { get; set; }
        /// <summary>Cột vát: cao độ hết đoạn vát (dưới nách kèo), trên đó tiết diện không đổi.</summary>
        public double ZHetVat { get; set; }
        /// <summary>Cột vát: cao độ bắt đầu vát; bằng chân cột với nhà một tầng, bằng mặt sàn trên cùng với nhà nhiều tầng.</summary>
        public double ZBatDauVat { get; set; }
        /// <summary>Cột nhà nhiều tầng chỉ vát tầng trên cùng: dưới <see cref="ZBatDauVat"/> là tiết diện <see cref="TietDien"/> không đổi.</summary>
        public bool ChiVatTangTren => TietDienChan != null && ZBatDauVat > ZChan + 1;
        /// <summary>Tim chân đoạn vát lệch so với tim cột theo phương ngang nhà (mm, về phía mặt ngoài nhà); 0 nếu cột không vát.</summary>
        public double LechVat { get; set; }
        /// <summary>Tim chân cột (tại bản đế) lệch so với tim cột.</summary>
        public double LechChan => ChiVatTangTren ? 0 : LechVat;
        /// <summary>Tiết diện tại bản đế.</summary>
        public TietDienKc TdChan => ChiVatTangTren ? TietDien : TietDienChan ?? TietDien;
        public double YChan => Cot.Y + LechChan;
        /// <summary>0 tại chân đoạn vát, 1 từ cao độ hết vát trở lên; cột không vát và đoạn cột dưới chỗ giật cấp luôn là 1.
        /// Đúng tại chỗ giật cấp trả về phía trên (chân đoạn vát).</summary>
        public double ThamSoVat(double z) => TietDienChan == null || z >= ZHetVat || (ChiVatTangTren && z < ZBatDauVat - 0.5) ? 1 : System.Math.Max(0, (z - ZBatDauVat) / (ZHetVat - ZBatDauVat));
        public TietDienKc TdTai(double z) => TietDienChan == null ? TietDien : CotVat.TheoTyLe(TietDienChan, TietDien, ThamSoVat(z));
        /// <summary>Tim tiết diện theo phương ngang nhà tại cao độ z.</summary>
        public double YTai(double z) => Cot.Y + LechVat * (1 - ThamSoVat(z));
        public string TenTietDien => TietDienChan == null ? TietDien.Ten : CotVat.Ten(TietDienChan, TietDien);
        /// <summary>Khối lượng trung bình trên một mét cột.</summary>
        public double KgM => TietDienChan == null || ChieuDai <= 0 ? TietDien.KgM : ((ZHetVat - ZBatDauVat) * (TietDienChan.KgM + TietDien.KgM) / 2 + (ZDinh - ZHetVat + ZBatDauVat - ZChan) * TietDien.KgM) / ChieuDai;
        public double ZChan { get; set; }
        public double ZDinh { get; set; }
        public LienKetGoi Chan { get; set; }
        /// <summary>Bản đế, bu lông neo của chính cột này, toạ độ theo mặt bằng (X dọc nhà, Y ngang nhà); null với cột BTCT.
        /// Mọi bản vẽ và mô hình 3D lấy từ đây.</summary>
        public ChanCotKc? ChanCot { get; set; }
        public double ChieuDai => ZDinh - ZChan;
    }

    /// <summary>Thanh cốt thép sơ bộ của một cấu kiện BTCT.</summary>
    public sealed class ThanhThep
    {
        public string CauKien { get; set; } = "";
        public string SoHieu { get; set; } = "";
        public double Phi { get; set; }
        public double DaiMotThanh { get; set; }
        public int SoThanhMotCk { get; set; }
        public int SoCauKien { get; set; }
        public string HinhDang { get; set; } = "";
        public double KgM => 0.00617 * Phi * Phi;
        public double TongKg => KgM * DaiMotThanh / 1000 * SoThanhMotCk * SoCauKien;
    }

    /// <summary>Cốt thép sơ bộ của một tiết diện BTCT (cột / dầm).</summary>
    public sealed class BoTriThepTietDien
    {
        public int SoThanhTren { get; set; }
        public double PhiTren { get; set; }
        public int SoThanhDuoi { get; set; }
        public double PhiDuoi { get; set; }
        /// <summary>Cột: số thanh mỗi cạnh b (gồm góc) và cạnh h.</summary>
        public int SoThanhCanhB { get; set; }
        public int SoThanhCanhH { get; set; }
        public double PhiCot { get; set; }
        public double PhiDai { get; set; }
        public double BuocDaiDau { get; set; }
        public double BuocDaiGiua { get; set; }
        public double LopBaoVe { get; set; }
        public double HamLuong { get; set; }
        public int SoNhanhDai { get; set; } = 2;
        public double HeSoSuDung { get; set; }
        /// <summary>true: lấy từ kết quả tính (ketCau.cotThep); false: sơ bộ theo hàm lượng kinh nghiệm.</summary>
        public bool DaTinh { get; set; }
    }

    /// <summary>Dòng thống kê thép hình (khối lượng sơ bộ).</summary>
    public sealed record DongThepHinh(string Nhom, string CauKien, string TietDien, int SoLuong, double DaiMotCk, double KgM)
    {
        public double TongKg => SoLuong * DaiMotCk / 1000 * KgM;
    }

    /// <summary>Kết quả dựng kết cấu: khung ngang, cột, dầm cầu trục, xà gồ, giằng, móng, văn phòng, thống kê.
    /// Bản vẽ kết cấu và bộ giải nội lực cùng đọc từ đây; hình học suy từ cùng lưới trục, cột và mái của kiến trúc.</summary>
    public sealed class MoHinhKetCau
    {
        public VatLieuKc VatLieuKhung { get; set; }
        public LienKetGoi ChanCot { get; set; }
        public string CanCuChanCot { get; set; } = "";
        public bool KeoKhopVoiCot { get; set; }
        public double ZMatMong { get; set; }
        public double ZDayMong { get; set; }
        public double SucChiuTai { get; set; }
        public string CanCuSucChiuTai { get; set; } = "";
        /// <summary>Kết quả tính nền từ các lớp đất khảo sát (ketCau.diaChat.lop); null khi chưa có lớp đất.</summary>
        public QuyTac.KetQuaNenDat? Nen { get; set; }
        /// <summary>Người dùng nhập thẳng sức chịu tải nền R (không qua các lớp đất).</summary>
        public bool NhapSucChiuTai { get; set; }
        /// <summary>Căn cứ của kết quả tính, in trên hồ sơ: địa chất và thông số đã nhập; nền tham khảo của khu vực thì nêu rõ khu vực.</summary>
        public string CanCuTinh => !TietDienDaTinh && !MongDaTinh ? "Kích thước lấy theo thông số đã nhập, chưa chạy tính toán"
            : Nen is { LaMau: true } ? $"Tính theo {Nen.Nguon.Split(':')[0].Trim()} và thông số đã nhập"
            : Nen != null || NhapSucChiuTai ? "Tính theo địa chất và thông số đã nhập"
            : "Tính theo thông số đã nhập, chưa nhập địa chất";
        /// <summary>Cọc dùng cho mọi đài: người dùng nhập, tính từ các lớp đất, hoặc giả định theo cấu hình.</summary>
        public MoHinh.CocKhaiBao CocDung { get; set; } = new();
        /// <summary>Cọc lấy từ kết quả tính nền, không phải người dùng nhập hay giả định.</summary>
        private bool TinhTheoDat => Nen?.Coc is { } c && c.ChieuDai == CocDung.ChieuDai && c.SucChiuTai == CocDung.SucChiuTai;
        /// <summary>Câu ghi chú nền / cọc trên bản vẽ móng.</summary>
        public string GhiChuNen
        {
            get
            {
                string So(double v, string f) => v.ToString(f, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                if (LoaiMong.Count == 0 || LoaiMong.Any(t => t.Loai != LoaiMongDinhVi.Coc)) return $"R = {So(SucChiuTai, "0")} kPa ({CanCuSucChiuTai})";
                return $"móng {CocKhaiBao.TenDu(CocDung.Loai, CocDung.Canh)} dài {So(CocDung.ChieuDai / 1000, "0.#")} m, [P] = {So(CocDung.SucChiuTai, "0")} kN {(TinhTheoDat ? $"tính theo các lớp đất (TCVN 10304:2025){(Nen!.LaMau ? $" của {Nen.Nguon.Split(':')[0].Trim()}, thay bằng khảo sát tại công trình trước khi thi công" : "")}, nén tĩnh kiểm tra, xem thuyết minh" : "(" + (string.IsNullOrWhiteSpace(CocDung.CanCu) ? "người dùng nhập" : CocDung.CanCu) + ")")}";
            }
        }

        /// <summary>Tiết diện đầu cột với cột vát; chân đoạn vát ở <see cref="CotBienChan"/>.</summary>
        public TietDienKc CotBien { get; set; } = new();
        /// <summary>Tiết diện chân cột biên vát, null khi cột không đổi tiết diện.</summary>
        public TietDienKc? CotBienChan { get; set; }
        /// <summary>Tiết diện cột biên tại bản đế: chân hẹp của cột vát một tầng, tiết diện đầy đủ khi chỉ vát tầng trên cùng.</summary>
        public TietDienKc CotBienTaiMong => Cot.FirstOrDefault(c => c.Cot.Loai == CauHinh.LoaiCot.Bien)?.TdChan ?? CotBien;
        /// <summary>Cột biên chỉ vát ở tầng trên cùng (nhà nhiều tầng).</summary>
        public bool ChiVatTangTren => Cot.Any(c => c.ChiVatTangTren);
        public string TenCotBien => CotBienChan == null ? CotBien.Ten : KetCau.CotVat.Ten(CotBienChan, CotBien);
        public TietDienKc CotGiua { get; set; } = new();
        public TietDienKc CotHoi { get; set; } = new();
        public TietDienKc CotVanPhong { get; set; } = new();
        public TietDienKc Keo { get; set; } = new();
        public TietDienKc Nach { get; set; } = new();
        public double NachDai { get; set; }
        public TietDienKc? DamCauTruc { get; set; }
        public RayTheoSucNang? Ray { get; set; }
        public TietDienKc XaGoMai { get; set; } = new();
        public TietDienKc XaGoTuong { get; set; } = new();
        public TietDienKc GiangMai { get; set; } = new();
        public TietDienKc GiangCot { get; set; } = new();
        public TietDienKc? GiangCotDuoi { get; set; }
        public TietDienKc ThanhChong { get; set; } = new();
        /// <summary>Thanh chống dọc nhà ở giữa chiều cao cột, chỉ có ở nhà cao (<see cref="ThanhChongCotDs"/>).</summary>
        public TietDienKc ThanhChongCot { get; set; } = new();
        public TietDienKc ThanhChongXaGo { get; set; } = new();
        public double KhoangCachXaGoMai { get; set; }
        public string NguonTietDien { get; set; } = "";

        public List<KhungNgangKc> KhungNgang { get; set; } = new();
        public List<CotKc> Cot { get; set; } = new();
        public List<DamKc> DamCauTrucDs { get; set; } = new();
        /// <summary>Đường chạy của từng cầu trục (chỉ số trong cauTruc).</summary>
        public List<(int CauTruc, NhaXuong.Core.QuyTac.DoanChay Doan)> DoanChay { get; set; } = new();
        /// <summary>Chặn cuối ray ở hai đầu mỗi ray.</summary>
        public List<ChanCuoiRayKc> ChanCuoiRayDs { get; set; } = new();
        public TietDienKc? ChanCuoiRay { get; set; }
        public List<HangXaGoMai> XaGoMaiDs { get; set; } = new();
        public List<HangXaGoTuong> XaGoTuongDs { get; set; } = new();
        /// <summary>Thanh chống xà gồ mái: đoạn theo phương ngang nhà trong mỗi bước cột.</summary>
        public List<ThanhKhongGian> ThanhChongXaGoDs { get; set; } = new();
        /// <summary>Khoang (bước cột) có giằng: hoành độ hai trục.</summary>
        public List<(double X0, double X1)> KhoangGiang { get; set; } = new();
        public List<ThanhKhongGian> GiangMaiDs { get; set; } = new();
        public List<ThanhKhongGian> GiangCotDs { get; set; } = new();
        public List<ThanhKhongGian> ThanhChongDs { get; set; } = new();
        /// <summary>Ký hiệu thanh chống giữa cột trong <see cref="ThanhChongDs"/>.</summary>
        public const string MaChongCot = "CC";
        /// <summary>Thanh chống giữa cột: giữ cột ngoài mặt phẳng khung, nối về nút giằng cột cùng cao độ.</summary>
        public IEnumerable<ThanhKhongGian> ThanhChongCotDs => ThanhChongDs.Where(t => t.Ma == MaChongCot);

        /// <summary>Thanh chống xiên giữ cánh dưới kèo; null: khung không cần.</summary>
        public ChongXienKc? ChongXien => ChongXienKc.Lap(this);

        public List<LoaiMongKc> LoaiMong { get; set; } = new();
        public List<MongDinhVi> Mong { get; set; } = new();
        public List<DamKc> GiangMong { get; set; } = new();
        public TietDienKc GiangMongTd { get; set; } = new();

        // Khối văn phòng BTCT
        public List<DamKc> DamVanPhong { get; set; } = new();
        public List<(int Tang, double Z)> SanVanPhong { get; set; } = new();
        public double SanDay { get; set; }
        /// <summary>Thép sàn văn phòng: lớp dưới, lớp trên (gối); DaTinh = lấy từ ketCau.vanPhong.thepSanDuoi/Tren.</summary>
        public (double PhiDuoi, double BuocDuoi, double PhiTren, double BuocTren, bool DaTinh) SanThep { get; set; }
        public (double X0, double Y0, double X1, double Y1)? PhamViVanPhong { get; set; }

        // Xưởng nhiều tầng: sàn tầng, dầm sàn chính (theo khung, phương Y), dầm phụ (dọc nhà, phương X), dốc xe BTCT độc lập
        public List<(int Tang, double Z)> SanXuong { get; set; } = new();
        public List<DamKc> DamSanChinh { get; set; } = new();
        public List<DamKc> DamSanPhu { get; set; } = new();
        public TietDienKc DamChinhSan { get; set; } = new();
        public TietDienKc DamPhuSan { get; set; } = new();
        public double SanXuongDay { get; set; }
        public bool DamSanCung { get; set; }
        /// <summary>Khung BTCT: thép dưới (phương ngắn) và thép gối của sàn tầng; DaTinh = lấy từ ketCau.sanXuong.thepSanDuoi/Tren. Khung thép: để trống (chưa bố trí).</summary>
        public (double PhiDuoi, double BuocDuoi, double PhiTren, double BuocTren, bool DaTinh) ThepSanXuong { get; set; }
        /// <summary>Ô sàn (mặt bằng, mm) mỗi tầng sau khi trừ lỗ buồng thang: dùng cho tải, khối lượng, IFC.</summary>
        public List<(int Tang, double Z, double X0, double Y0, double X1, double Y1)> OSanXuong { get; set; } = new();
        public List<ThanhKhongGian> CotDocXe { get; set; } = new();
        public List<ThanhKhongGian> DamDocXe { get; set; } = new();
        public TietDienKc TdCotDoc { get; set; } = new();
        public TietDienKc TdDamDoc { get; set; } = new();
        public double DayBanDoc { get; set; }
        public bool NhieuTang => SanXuong.Count > 0;
        /// <summary>Đoạn cột theo tầng (mm): tầng 1 từ chân cột đến mặt sàn tầng 2, …, tầng trên cùng đến đỉnh cột.</summary>
        public List<(int Tang, double Z0, double Z1, double Dai)> DoanCotTheoTang(CotKc c)
        {
            var z = new List<double> { c.ZChan }; z.AddRange((c.Cot.Loai == CauHinh.LoaiCot.VanPhong ? SanVanPhong : SanXuong).OrderBy(s => s.Tang).Select(s => s.Z).Where(v => v > c.ZChan + 1 && v < c.ZDinh - 1)); z.Add(c.ZDinh);
            return z.Zip(z.Skip(1), (a, b) => (a, b)).Select((d, i) => (i + 1, d.a, d.b, d.b - d.a)).ToList();
        }
        /// <summary>Thể tích bê tông (m³): sàn tầng, bản dốc + dầm + cột dốc.</summary>
        public double BeTongSanXuong { get; set; }
        public double BeTongDocXe { get; set; }

        public Dictionary<string, BoTriThepTietDien> ThepTietDien { get; set; } = new();
        /// <summary>Khoá ThepTietDien (COT-C1, KEO, DVP…) có cốt thép lấy từ kết quả tính (ketCau.cotThep), không phải sơ bộ.</summary>
        public HashSet<string> ThepDaTinh { get; set; } = new();
        /// <summary>Nguồn gốc tính toán (ketCau.daThietKe): null = mọi tiết diện là sơ bộ.</summary>
        public NhaXuong.Core.MoHinh.DaThietKeKhaiBao? DaThietKe { get; set; }
        /// <summary>Tiết diện khung (thép: TCVN 5575; BTCT: TCVN 5574) là kết quả tính toán.</summary>
        public bool TietDienDaTinh => DaThietKe != null && (VatLieuKhung == VatLieuKc.Thep ? DaThietKe.Thep : DaThietKe.Btct);
        public bool MongDaTinh => DaThietKe?.Mong == true || (LoaiMong.Count > 0 && LoaiMong.Where(m => m.Loai != LoaiMongDinhVi.Bang).All(m => m.DaThietKe));
        /// <summary>Câu ghi nguồn tiết diện trên bản vẽ.</summary>
        public string GhiChuNguonTietDien => TietDienDaTinh
            ? $"Tiết diện theo kết quả tính toán ({(VatLieuKhung == VatLieuKc.Thep ? "TCVN 5575:2024" : "TCVN 5574:2018")}){(string.IsNullOrWhiteSpace(DaThietKe!.ThuyetMinh) ? "" : ", xem " + DaThietKe.ThuyetMinh)}. {CanCuTinh}; kỹ sư có chứng chỉ kiểm tra và ký."
            : "Tiết diện là SƠ BỘ (người dùng nhập hoặc kinh nghiệm); chạy thiết kế (nhaxuong hosokc) để thay bằng tiết diện tính toán.";
        public List<ThanhThep> ThongKeCotThep { get; set; } = new();
        /// <summary>Đoạn đai dày ở mỗi đầu một đoạn cột BTCT, đủ trùm chỗ nối chồng thép dọc.</summary>
        public const double DaiDayDauCot = 1000;
        /// <summary>Thép từng kiểu cầu thang BTCT.</summary>
        public List<ThepThangKc> ThepThang { get; set; } = new();
        /// <summary>Lanh tô BTCT theo bề dày tường và bề rộng cửa.</summary>
        public List<LanhToKc> LanhTo { get; set; } = new();
        public List<DongThepHinh> ThongKeThepHinh { get; set; } = new();
        /// <summary>Khung thép, xà gồ, bản thép, bu lông của nóc gió (mỗi nóc mái một nóc gió).</summary>
        public List<NocGioKc> NocGio { get; set; } = new();
        /// <summary>Trụ, xà gồ tường chắn mái; null = không có.</summary>
        public ChanMaiKc? ChanMai { get; set; }
        /// <summary>Kết quả kiểm tra hình học / liên kết / giằng / móng (đạt hoặc vấn đề), để in lên bản vẽ và thuyết minh.</summary>
        public List<(bool Dat, string NoiDung)> KiemTra { get; set; } = new();
        public string TenTietDienVanPhong => DamVanPhong.Count > 0 ? DamVanPhong[0].TietDien.Ten : "";

        /// <summary>Khung điển hình: khung giữa nhà, ưu tiên khung có vai cột (nằm trong đường chạy cầu trục).</summary>
        public KhungNgangKc KhungDienHinh => KhungNgang.Where(k => !k.DauHoi && k.Ten == "K-" + k.Truc).OrderByDescending(k => k.Vai.Count).ThenBy(k => System.Math.Abs(k.X - KhungNgang.Average(x => x.X))).FirstOrDefault() ?? KhungNgang[0];
        public KhungNgangKc? KhungDauHoi => KhungNgang.FirstOrDefault(k => k.DauHoi);
        public LoaiMongKc? TimLoaiMong(string ma) => LoaiMong.FirstOrDefault(l => l.Ma == ma);
    }
}
