using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.CauHinh
{
    // Quy tắc mái, máng xối, cao độ, mặt đứng, mặt cắt (mốc 3). Nằm trong kien_truc.json, mục "mai", "mangXoi", "cauTruc", "tietDienSoBo", "matDung", "cauTao".

    public sealed class QuyTacMai
    {
        public DangMai DangMotNhip { get; set; } = DangMai.HaiMaiDoc;
        /// <summary>Nhà nhiều nhịp mặc định cũng một nóc giữa nhà, dốc về hai bên. Muốn mỗi nhịp một nóc thì chọn ở <c>kienTruc.mai.dang</c>.</summary>
        public DangMai DangNhieuNhip { get; set; } = DangMai.HaiMaiDoc;
        public KieuDiemMai DiemMai { get; set; } = KieuDiemMai.VuonMai;
        public double VuonMai { get; set; } = 300;
        public double VuonMaiHoi { get; set; } = 200;
        public double CaoSeno { get; set; } = 900;
        public QuyTacChanMai ChanMai { get; set; } = new();
        public TonMaiMacDinh Ton { get; set; } = new();
        public CachNhietKhaiBao CachNhiet { get; set; } = new();
        public bool Luoi { get; set; } = true;
        /// <summary>Độ dốc tối thiểu theo loại tôn, %.</summary>
        public Dictionary<string, double> DoDocToiThieu { get; set; } = new() { ["SongVuong"] = 5, ["SongTron"] = 8.7, ["KlipLok"] = 1.7, ["SeamLock"] = 1.7 };
        public string NguonDoDocToiThieu { get; set; } = "";
        public KichThuocCua CuaTroi { get; set; } = new() { Rong = 3000, Cao = 1000 };
        /// <summary>Nóc gió theo bản mẫu: họng 2400, mái nóc cao hơn mái chính 1330.</summary>
        public KichThuocCua NocGio { get; set; } = new() { Rong = 2400, Cao = 1330 };
        public double NocGioVuon { get; set; } = 750;
        /// <summary>Đầu nóc gió cách trục đầu hồi, mm.</summary>
        public double NocGioCachDauHoi { get; set; } = 1500;
        public KichThuocCua ThongGioNoc { get; set; } = new() { Rong = 800, Cao = 300 };
        public QuyTacTamLaySang TamLaySang { get; set; } = new();
        /// <summary>Chiều cao xà gồ mái, mm (cộng vào chiều dày kết cấu mái để tính mặt mái).</summary>
        public double XaGoCao { get; set; } = 200;
        /// <summary>Chiều dày tấm mái (cả sóng tôn) trên lưng xà gồ, mm; bản vẽ mẫu 30.</summary>
        public double DaySongTon { get; set; } = 30;
        public string XaGoMoTa { get; set; } = "Xà gồ Z200x50x20x2,0 mạ kẽm, a = 1200";

        public double DoDocMin(LoaiTonMai l) => DoDocToiThieu.TryGetValue(l.ToString(), out var v) ? v : 0;
    }

    /// <summary>Tường chắn mái và máng xối phía trong, theo bản mẫu "Nhà xưởng 2" (đỉnh tường che mái, máng rộng 640, ống D140).</summary>
    public sealed class QuyTacChanMai
    {
        /// <summary>Giới hạn chiều cao tự tính (từ đỉnh cột), mm.</summary>
        public double CaoToiThieu { get; set; } = 1000;
        public double CaoToiDa { get; set; } = 3500;
        /// <summary>Tấm dùng khi tường bao không có phần tấm (xây tới mái).</summary>
        public LoaiTamBaoChe Tam { get; set; } = LoaiTamBaoChe.PanelBongKhoang;
        public double DayTam { get; set; } = 50;
        public double MangRong { get; set; } = 640;
        /// <summary>Thành máng phía mái (mẫu 230; thấp hơn khi vướng mặt dưới tôn) và phần thành phía tường cao hơn thành phía mái.</summary>
        public double MangThanhMai { get; set; } = 230;
        public double MangThemThanhTuong { get; set; } = 330;
        public string MangVatLieu { get; set; } = "Máng xối tôn dày 1,2 mm";
        public double OngDuongKinh { get; set; } = 140;
    }

    public sealed class TonMaiMacDinh
    {
        public LoaiTonMai Loai { get; set; } = LoaiTonMai.SongVuong;
        public double Day { get; set; } = 0.47;
        public string MauSac { get; set; } = "trắng sữa";
        public string MaMau { get; set; } = "";
    }

    public sealed class QuyTacTamLaySang
    {
        public double TyLe { get; set; }
        public double Rong { get; set; } = 1000;
        /// <summary>Khoảng lùi đầu tấm so với nóc và mép mái, mm.</summary>
        public double LuiNoc { get; set; } = 1500;
        public double LuiDiem { get; set; } = 1500;
        public string VatLieu { get; set; } = "Tấm lấy sáng polycarbonate sóng cùng biên dạng tôn, dày 1,2 mm";
    }

    public sealed class QuyTacMangXoi
    {
        public MangXoiKhaiBao Bien { get; set; } = new() { Rong = 330, Sau = 345, DoDoc = 0.5, VatLieu = "Máng nước tôn dày 0,45 mm" };
        public MangXoiKhaiBao Giua { get; set; } = new() { Rong = 500, Sau = 300, DoDoc = 0.5, VatLieu = "Máng xối inox 304 dày 1,2 mm" };
        public OngThoatNuocKhaiBao Ong { get; set; } = new() { DuongKinh = 114, VatLieu = "uPVC", DienTichToiDa = 200, KhoangCachToiDa = 24000 };
        /// <summary>Căn cứ của diện tích phục vụ và khoảng cách ống (ghi vào thuyết minh).</summary>
        public string Nguon { get; set; } = "";
    }

    public sealed class GabaritCauTruc
    {
        public double SucNangToiDa { get; set; }
        public double Hk { get; set; }
        public double B1 { get; set; }
    }

    public sealed class QuyTacCauTruc
    {
        public List<GabaritCauTruc> Bang { get; set; } = new();
        /// <summary>Khe hở nhỏ nhất từ điểm cao nhất cầu trục đến mặt dưới kết cấu mái, mm.</summary>
        public double KheHoDinhToiThieu { get; set; } = 100;
        /// <summary>Khe hở nhỏ nhất từ mút cầu trục đến mặt trong cột, mm.</summary>
        public double KheHoNgangToiThieu { get; set; } = 60;
        public double ChieuCaoRay { get; set; } = 150;
        public string Nguon { get; set; } = "";
        /// <summary>Chặn cuối ray (gối chặn có giảm chấn) ở hai đầu đường chạy cầu trục.</summary>
        public QuyTacChanCuoiRay ChanCuoiRay { get; set; } = new();

        public GabaritCauTruc Tra(double sucNang) =>
            Bang.OrderBy(b => b.SucNangToiDa).FirstOrDefault(b => sucNang <= b.SucNangToiDa + 1e-9) ?? Bang.OrderBy(b => b.SucNangToiDa).LastOrDefault() ?? new GabaritCauTruc { Hk = 2000, B1 = 260 };
    }

    public sealed class QuyTacChanCuoiRay
    {
        /// <summary>Mặt chặn cách đầu đường chạy ở trục hồi, mm.</summary>
        public double LuiTaiDauHoi { get; set; } = 500;
        /// <summary>Mặt chặn cách trục giới hạn khi đường chạy dừng giữa nhà (trước khối văn phòng), mm.</summary>
        public double LuiTaiVanPhong { get; set; } = 1200;
        /// <summary>Phần cầu trục vượt qua mặt chặn theo phương dọc nhà khi tì vào giảm chấn ((B − K)/2 + giảm chấn), mm.</summary>
        public double DoVuotCauTruc { get; set; } = 600;
        /// <summary>Tiết diện chặn (thép I tổ hợp đặt dọc ray, hàn trên cánh dầm cầu trục) và chiều dài, mm.</summary>
        public double H { get; set; } = 250;
        public double B { get; set; } = 250;
        public double Tw { get; set; } = 9;
        public double Tf { get; set; } = 14;
        public double Dai { get; set; } = 400;
        public string Nguon { get; set; } = "";
    }

    /// <summary>Tiết diện sơ bộ theo quy tắc kinh nghiệm, chỉ để vẽ mặt cắt; mốc tính toán sẽ thay bằng tiết diện chọn.</summary>
    public sealed class QuyTacTietDienSoBo
    {
        /// <summary>Kèo thép: h = nhịp / KeoThepTyLe, không nhỏ hơn KeoThepMin.</summary>
        public double KeoThepTyLe { get; set; } = 40;
        public double KeoThepMin { get; set; } = 400;
        public double KeoThepB { get; set; } = 200;
        /// <summary>Nách khung: chiều cao = NachTyLe × h kèo; chiều dài = NachDaiTyLeNhip × nhịp.</summary>
        public double NachTyLe { get; set; } = 1.8;
        public double NachDaiTyLeNhip { get; set; } = 0.1;
        /// <summary>Dầm mái BTCT: h = nhịp / KeoBtctTyLe.</summary>
        /// <summary>Khung cột BTCT: vẽ kèo thép (mẫu xưởng) thay cho dầm mái BTCT sơ bộ.</summary>
        public bool KeoThepTrenCotBtct { get; set; } = true;
        public double KeoBtctTyLe { get; set; } = 20;
        public double KeoBtctMin { get; set; } = 500;
        public double KeoBtctB { get; set; } = 300;
        public string Nguon { get; set; } = "";
    }

    public sealed class QuyTacMatDung
    {
        /// <summary>Hoàn thiện mặt ngoài mặc định theo vật liệu (GachDac, GachRong, Block, Ton1Lop, PanelEps, PanelPu, PanelBongKhoang).</summary>
        public Dictionary<string, string> HoanThien { get; set; } = new();
        public Dictionary<string, string> MauMacDinh { get; set; } = new();
        public List<string> GhiChuChung { get; set; } = new();
        /// <summary>Khoảng cách nét hatch tôn sóng / mối nối panel trên mặt đứng, mm thật.</summary>
        public double BuocSongTon { get; set; } = 250;
        public double BuocPanel { get; set; } = 1000;
        public double CaoGachHatch { get; set; } = 400;
    }

    public sealed class QuyTacCauTao
    {
        public List<string> Nen { get; set; } = new();
        /// <summary>Nền nhà văn phòng riêng: lát gạch, không phải nền chịu tải xưởng.</summary>
        public List<string> NenVanPhong { get; set; } = new();
        public List<string> TuongXay { get; set; } = new();
        public string MaiTon { get; set; } = "Tôn {loai} mạ màu dày {day} mm, màu {mau}";
        public Dictionary<string, string> CachNhiet { get; set; } = new();
        public string Luoi { get; set; } = "Lưới thép mạ kẽm ô 50x50 đỡ lớp cách nhiệt";
        /// <summary>Chiều dày tổng các lớp nền, mm (vẽ trên mặt cắt).</summary>
        public double DayNen { get; set; } = 350;
    }

    public sealed class QuyTacMatCat
    {
        /// <summary>Chiều dày lớp bê tông nền vẽ tô trên mặt cắt, mm.</summary>
        public double DayBeTongNen { get; set; } = 200;
        /// <summary>Khoang đặt giằng cột tính từ mỗi đầu nhà (1 = khoang đầu tiên).</summary>
        public int KhoangGiangTuDau { get; set; } = 2;
        public bool GiangKeKheNhiet { get; set; } = true;
        public string MoTaGiang { get; set; } = "Giằng cột chữ X";
        public List<string> GhiChuChung { get; set; } = new();
    }
}
