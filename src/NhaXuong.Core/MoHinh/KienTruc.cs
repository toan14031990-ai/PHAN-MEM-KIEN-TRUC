using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Phần kiến trúc của mô hình: tường bao từng mặt, vách ngăn, cửa, nền và ngoài nhà.</summary>
    public sealed class KienTruc
    {
        /// <summary>Tự bố trí cửa mặc định. Bỏ trống: chỉ tự bố trí khi danh sách cửa rỗng. true: luôn bổ sung cửa tự động vào ô còn trống.</summary>
        public bool? TuDongBoTriCua { get; set; }
        /// <summary>Chiều cao chung cho từng loại tường; tường nào nhập số riêng thì lấy số riêng.</summary>
        public ChieuCaoTuongKhaiBao ChieuCaoTuong { get; set; } = new();
        /// <summary>Tường bao theo từng mặt. Mặt (hoặc đoạn) không khai báo lấy theo cấu hình mặc định.</summary>
        public List<TuongBaoKhaiBao> TuongBao { get; set; } = new();
        public List<VachNganKhaiBao> VachNgan { get; set; } = new();
        public List<CuaKhaiBaoKt> Cua { get; set; } = new();
        /// <summary>Cửa cuốn tự bố trí mà người dùng kéo sang gian khác trên khung xem trước.</summary>
        public List<DoiCuaCuonKhaiBao> DoiCuaCuon { get; set; } = new();
        /// <summary>Cửa thoát hiểm dọc nhà tự bố trí mà người dùng kéo sang chỗ khác trên khung xem trước; cửa sổ tự bố trí lại theo.</summary>
        public List<DoiCuaDiKhaiBao> DoiCuaDi { get; set; } = new();
        /// <summary>Số cánh, vật liệu, chiều mở, bản lề người dùng chọn riêng cho từng cửa đi tự bố trí trên khung xem trước.</summary>
        public List<KieuCuaKhaiBao> KieuCua { get; set; } = new();
        /// <summary>Cửa tự bố trí người dùng đã xóa trên khung xem trước, ghi theo khoá <c>CuaDinhVi.KhoaRieng</c> nên đổi kích thước nhà cửa không hiện lại.</summary>
        public List<string> XoaCua { get; set; } = new();
        /// <summary>Cửa người dùng thêm trên mặt bằng, và cửa tự bố trí đã đổi loại, dời, đổi cỡ riêng.</summary>
        public List<CuaThemKhaiBao> ThemCua { get; set; } = new();
        /// <summary>Buồng thang thoát nạn của xưởng nhiều tầng mà người dùng kéo sang gian khác; cửa và cửa sổ của thang đi theo ở mọi tầng.</summary>
        public List<DoiBuongThangKhaiBao> DoiBuongThang { get; set; } = new();
        /// <summary>Chỗ người dùng kéo thang thép lên mái tới trên mặt bằng; null = phần mềm đặt ở góc nhà.</summary>
        public DoiThangMaiKhaiBao? DoiThangMai { get; set; }
        /// <summary>Mặt cắt người dùng thêm (C-C, D-D…) và chỗ dời riêng của hai mặt cắt tự có A-A, B-B.</summary>
        public List<MatCatKhaiBao> MatCat { get; set; } = new();
        /// <summary>Chỗ người dùng khoanh để trích chi tiết; mỗi chỗ thành một tờ mặt bằng, mặt đứng, mặt cắt trong bộ hồ sơ.</summary>
        public List<TrichChiTietKhaiBao> TrichChiTiet { get; set; } = new();
        /// <summary>Kích thước và block CAD riêng cho từng loại cửa (cửa đi, cửa sổ, cửa cuốn) mà phần mềm tự bố trí.</summary>
        public MauCuaKhaiBao MauCua { get; set; } = new();
        public NenNgoaiNhaKhaiBao Nen { get; set; } = new();
        /// <summary>Góc hướng Bắc so với chiều đứng của bản vẽ (trục Y), độ, ngược chiều kim đồng hồ.</summary>
        public double HuongBac { get; set; }

        // ── schema 1.2 (mốc 3): mái, máng xối, ống thoát nước, mặt đứng, cấu tạo ──
        public MaiKhaiBaoKt? Mai { get; set; }
        /// <summary>Máng xối biên (mép mái dọc nhà).</summary>
        public MangXoiKhaiBao? MangXoi { get; set; }
        /// <summary>Máng xối giữa (giữa các nhịp, mái nhiều nhịp / răng cưa).</summary>
        public MangXoiKhaiBao? MangXoiGiua { get; set; }
        public OngThoatNuocKhaiBao? OngThoatNuoc { get; set; }
        public List<OpTrangTriKhaiBao> OpTrangTri { get; set; } = new();
        /// <summary>Khung cổng, lam nhôm, dải ốp, logo ở mặt tiền. Bỏ trống = có.</summary>
        public bool? TrangTriMatTien { get; set; }
        /// <summary>Kiểu trang trí mặt tiền.</summary>
        public MauMatTien MauMatTien { get; set; }
        /// <summary>Cửa ở mặt tiền: cửa cuốn, hoặc cửa kính lối vào (cửa cuốn dời sang hông, phía sau).</summary>
        public CuaMatTien CuaMatTien { get; set; }
        /// <summary>Dải phòng văn phòng sau mặt tiền ở các tầng của xưởng nhiều tầng; null = không có.</summary>
        public VanPhongTangKhaiBao? VanPhongTang { get; set; }
        /// <summary>Tên màu viền, khung mặt tiền (xanh lá, xanh dương, đỏ, cam…). Bỏ trống thì theo bộ phối màu.</summary>
        public string? MauVienMatTien { get; set; }
        /// <summary>Tên trên mặt tiền. Bỏ trống = logo NT; "-" = không có.</summary>
        public string? ChuMatTien { get; set; }
        /// <summary>Số điện thoại trên mặt tiền. Bỏ trống = số của NT khi dùng logo NT; "-" = không có.</summary>
        public string? SdtMatTien { get; set; }
        /// <summary>Mô hình SketchUp có thêm đường, tường rào, xe, người quanh nhà để quay hình. Mặc định không, chỉ có xưởng.</summary>
        public bool CanhQuan { get; set; }
        /// <summary>Tấm tường dọc nhà phối hai màu xen kẽ theo bước cột. Bỏ trống = có.</summary>
        public bool? TuongXenKe { get; set; }
        /// <summary>Tên hai màu của tường xen kẽ (ghi sáng, ghi đậm, xanh dương…). Bỏ trống thì theo bộ phối màu.</summary>
        public string? MauTuongSang { get; set; }
        public string? MauTuongDam { get; set; }
        /// <summary>Cấu tạo nền từ trên xuống, mỗi dòng một lớp. Bỏ trống thì lấy cấu hình.</summary>
        public List<string>? CauTaoNen { get; set; }

        // ── schema 1.3 (mốc 4): cầu thang ──
        /// <summary>Cầu thang. Bỏ trống: khối văn phòng nhiều tầng tự có thang 2 vế BTCT trong ô thang.</summary>
        public List<CauThangKhaiBao> CauThang { get; set; } = new();

        /// <summary>Khu vệ sinh tính theo số người: phần mềm tự ra số thiết bị, cỡ phòng, chỗ đặt gần cầu thang, tầng nào cũng có.</summary>
        public VeSinhTheoNguoiKhaiBao VeSinhTheoNguoi { get; set; } = new();

        /// <summary>Khu vệ sinh khai tay (đặt theo trục, tự nhập cỡ): mỗi khu tự chia hai phòng WC NAM / WC NỮ, có vách, cửa và thiết bị theo cỡ phòng.</summary>
        public List<KhuVeSinhKhaiBao> KhuVeSinh { get; set; } = new();

        /// <summary>Trần treo và đèn chiếu sáng của các phòng. Tệp cũ không có mục này thì không vẽ trần.</summary>
        public TranKhaiBao Tran { get; set; } = new();

        /// <summary>Các chỗ sửa tay trên bản vẽ CAD đã nhập ngược lại (cửa, cột). null = chưa có.</summary>
        public SuaTayKhaiBao? SuaTay { get; set; }
    }

    /// <summary>Dời một cửa cuốn tự bố trí. Gian gọi theo trục của mặt tường và trục đầu gian, nên đổi kích thước nhà thì cửa vẫn theo gian.
    /// Vị trí trong gian do phần mềm cân giữa hai trục.</summary>
    public sealed class DoiCuaCuonKhaiBao
    {
        /// <summary>Gian phần mềm đặt cửa lúc đầu.</summary>
        public string Truc { get; set; } = "";
        public string TuTruc { get; set; } = "";
        /// <summary>Gian người dùng muốn đặt.</summary>
        public string SangTruc { get; set; } = "";
        public string SangTuTruc { get; set; } = "";
        /// <summary>Gian đầu hồi có cột hồi chia thành nhiều ô: ô thứ mấy (từ 1). Trống: ô gần giữa gian nhất.</summary>
        public int? O { get; set; }
    }

    /// <summary>Dời một cửa thoát hiểm tự bố trí trên tường bao. Chỗ mới gọi theo gian nên đổi kích thước nhà thì cửa vẫn theo gian.</summary>
    public sealed class DoiCuaDiKhaiBao
    {
        /// <summary>Mặt dọc nhà và số thứ tự cửa trên mặt đó, theo cách phần mềm bố trí lúc đầu.</summary>
        public string Truc { get; set; } = "";
        public int Thu { get; set; } = 1;
        public string SangTruc { get; set; } = "";
        public string SangTuTruc { get; set; } = "";
        /// <summary>Tim cửa cách trục đầu gian mới, mm. Trống: chính giữa hai trục.</summary>
        public double? Cach { get; set; }
    }

    /// <summary>Dời một buồng thang thoát nạn (TN1, TN2…) sang gian khác trên mặt dọc nhà.</summary>
    public sealed class DoiBuongThangKhaiBao
    {
        public string Ma { get; set; } = "";
        public string SangTruc { get; set; } = "";
        public string SangTuTruc { get; set; } = "";
    }

    /// <summary>Chỗ đặt thang thép lên mái trên một mặt tường ngoài. Gọi theo gian nên đổi kích thước nhà thì thang vẫn theo gian.</summary>
    public sealed class DoiThangMaiKhaiBao
    {
        /// <summary>Trục của mặt tường mang thang.</summary>
        public string SangTruc { get; set; } = "";
        public string SangTuTruc { get; set; } = "";
        /// <summary>Tim thang cách trục đầu gian, mm.</summary>
        public double Cach { get; set; }
    }

    /// <summary>Một đường cắt thẳng, song song trục nhà. Chỗ cắt gọi theo trục đầu gian nên đổi kích thước nhà thì đường cắt vẫn theo gian.</summary>
    public sealed class MatCatKhaiBao
    {
        /// <summary>A-A, B-B: sửa mặt cắt tự có; tên khác: mặt cắt thêm.</summary>
        public string Ten { get; set; } = "";
        /// <summary>true: cắt ngang nhà; false: cắt dọc nhà. A-A luôn dọc, B-B luôn ngang.</summary>
        public bool CatNgang { get; set; }
        /// <summary>Trục đầu gian. Trống (chỉ với A-A, B-B): phần mềm tự chọn chỗ.</summary>
        public string TuTruc { get; set; } = "";
        /// <summary>Cách trục đầu gian, mm.</summary>
        public double Cach { get; set; }
        /// <summary>1: nhìn theo chiều tăng của trục; -1: ngược lại. Trống: theo phần mềm.</summary>
        public int? HuongNhin { get; set; }
    }

    /// <summary>Loại hình được khoanh để trích chi tiết.</summary>
    public enum HinhKhoanh { MatBang, MatDung, MatCat }

    /// <summary>Một vùng khoanh trích chi tiết, toạ độ theo hình được khoanh: mặt bằng là x, y công trình (gốc giao trục 1-A); mặt đứng, mặt cắt là
    /// khoảng cách theo tay phải người nhìn và cao độ, mm.</summary>
    public sealed class TrichChiTietKhaiBao
    {
        /// <summary>Tên hình chi tiết trong khung tên. Trống: đặt theo vật nằm giữa vùng khoanh.</summary>
        public string Ten { get; set; } = "";
        public HinhKhoanh Hinh { get; set; }
        /// <summary>Tên bản vẽ được khoanh, để đặt ký hiệu trích đúng hình.</summary>
        public string TenHinh { get; set; } = "";
        public int Tang { get; set; } = 1;
        /// <summary>Hướng nhìn của mặt đứng, mặt cắt được khoanh; mặt bằng để 0.</summary>
        public double NhinX { get; set; }
        public double NhinY { get; set; }
        /// <summary>true: khoanh hình tròn (X0…Y1 là hộp bao); false: khoanh hình vuông, chữ nhật.</summary>
        public bool Tron { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
    }

    /// <summary>Khu vệ sinh theo số người làm việc mỗi ca trên một tầng. Cả hai số để trống (hoặc 0) thì không có khu vệ sinh loại này.</summary>
    public sealed class VeSinhTheoNguoiKhaiBao
    {
        public int? SoNam { get; set; }
        public int? SoNu { get; set; }
        public MauVeSinh Mau { get; set; } = MauVeSinh.TieuVachGiua;
        /// <summary>Các khu người dùng đã kéo sang chỗ khác; khu không có ở đây do phần mềm chọn chỗ.</summary>
        public List<DoiVeSinhKhaiBao> Doi { get; set; } = new();
        /// <summary>Các khu người dùng thêm ngoài khu tự chia theo số người ở trên.</summary>
        public List<KhuVeSinhThemKhaiBao> Them { get; set; } = new();
    }

    /// <summary>Một khu vệ sinh thêm: số người dùng riêng khu này trên một tầng và mẫu bố trí riêng; tầng nào cũng có.</summary>
    public sealed class KhuVeSinhThemKhaiBao
    {
        public int? SoNam { get; set; }
        public int? SoNu { get; set; }
        public MauVeSinh Mau { get; set; } = MauVeSinh.TieuVachGiua;
        /// <summary>Chỗ người dùng đã kéo tới; null = phần mềm chọn chỗ.</summary>
        public DoiVeSinhKhaiBao? Cho { get; set; }
    }

    /// <summary>Cách bố trí khu vệ sinh theo số người; mẫu nào cũng đủ số thiết bị như nhau.</summary>
    public enum MauVeSinh
    {
        /// <summary>Lavabo cạnh cửa vào, tiểu nam áp vách chung với WC nữ (bên kia cửa).</summary>
        TieuVachGiua,
        /// <summary>Khoang rửa tay chung ở ngoài, lối vào không cửa; phòng nam, nữ ở trong. Chỉ dùng khi có cả nam và nữ.</summary>
        RuaTayChung,
        /// <summary>Lavabo cạnh cửa vào, tiểu nam cùng bên với cửa, sau một vách che dài.</summary>
        VachChe,
        /// <summary>Theo bản vẽ WC nhà máy của người dùng (A-X2-20): hai cửa sát vách chung, lavabo cạnh cửa, xí và tiểu nam cùng một dãy áp tường ngoài,
        /// hộp kỹ thuật cạnh vách chung. Khu nông (lòng 3,41 m) nhưng dài hơn các mẫu khác.</summary>
        MotDay,
        /// <summary>Theo bản vẽ nhà máy khung thép 42 m của người dùng: khoảng đệm lõm vào giữa khu, hai cửa hai cánh ở hai bên quay mặt vào nhau nên đứng ngoài không nhìn vào được;
        /// lavabo và tiểu nam dọc tường đầu hồi, xí áp tường ngoài. Khu nông (lòng 3,81 m). Chỉ dùng khi có cả nam và nữ.</summary>
        KhoangDem,
    }

    /// <summary>Dời một khu vệ sinh tính theo số người dọc hai mặt dài của nhà. Gọi theo gian nên đổi kích thước nhà thì khu vẫn theo gian.</summary>
    public sealed class DoiVeSinhKhaiBao
    {
        /// <summary>Số thứ tự khu, từ 1.</summary>
        public int Thu { get; set; } = 1;
        public string SangTruc { get; set; } = "";
        public string SangTuTruc { get; set; } = "";
        /// <summary>Mép ngoài phía đầu gian cách trục đầu gian, mm.</summary>
        public double Cach { get; set; }
    }

    /// <summary>Một khu vệ sinh: góc đặt tại giao trục (TuTrucNgang, TuTrucDoc), dài theo chiều dài nhà, rộng theo chiều rộng nhà.</summary>
    public sealed class KhuVeSinhKhaiBao
    {
        public string TuTrucNgang { get; set; } = "1";
        public string TuTrucDoc { get; set; } = "A";
        public double Dai { get; set; } = 6000;
        public double Rong { get; set; } = 4000;
        public double Cao { get; set; } = 3000;
        public int Tang { get; set; } = 1;
    }

    public enum VatLieuXay { GachDac, GachRong, Block }

    /// <summary>Tấm bao che phần trên tường xây (hoặc cả mặt khi không xây).</summary>
    public enum LoaiTamBaoChe { Khong, Ton1Lop, PanelEps, PanelPu, PanelBongKhoang }

    public sealed class TuongXayKhaiBao
    {
        /// <summary>Chiều cao phần xây tính từ nền, mm. 0 = không xây.</summary>
        public double Cao { get; set; } = 1500;
        public double Day { get; set; } = 200;
        public VatLieuXay VatLieu { get; set; } = VatLieuXay.GachRong;
        /// <summary>Hoàn thiện/màu mặt ngoài, ghi chú trên mặt đứng (vd "Sơn nước màu ghi sáng, mã ...").</summary>
        public string? MaMau { get; set; }
    }

    public sealed class TamBaoCheKhaiBao
    {
        public LoaiTamBaoChe Loai { get; set; } = LoaiTamBaoChe.Ton1Lop;
        /// <summary>Chiều dày tấm, mm (tôn 0,45; panel 50/75/100…).</summary>
        public double Day { get; set; } = 0.45;
        /// <summary>Chiều dày hay dùng khi chỉ chọn loại tấm: tôn 0,45 mm, panel 50 mm.</summary>
        public static double DayMacDinh(LoaiTamBaoChe loai) => loai switch { LoaiTamBaoChe.Khong => 0, LoaiTamBaoChe.Ton1Lop => 0.45, _ => 50 };
        /// <summary>Màu tấm, ghi chú trên mặt đứng.</summary>
        public string? MaMau { get; set; }
    }

    /// <summary>Tường bao một mặt nhà: phần xây phía dưới + tấm bao che phía trên, có giằng tường.</summary>
    public sealed class TuongBaoKhaiBao
    {
        /// <summary>Trục biên của mặt: trục dọc đầu/cuối (A, B…) hoặc trục hồi (1, n).</summary>
        public string Truc { get; set; } = "";
        /// <summary>Giới hạn đoạn tường theo trục vuông góc. Bỏ trống = cả mặt.</summary>
        public string? TuTruc { get; set; }
        public string? DenTruc { get; set; }
        public TuongXayKhaiBao PhanXay { get; set; } = new();
        public TamBaoCheKhaiBao PhanTren { get; set; } = new();
        /// <summary>Cao độ các giằng tường, mm. Bỏ trống thì tự đặt theo khoảng cách cấu hình.</summary>
        public List<double>? GiangTuong { get; set; }
    }

    /// <summary>Chiều cao mặc định theo loại tường, mm. Ô trống: phần mềm tự tính (tới đáy sàn, tới mái).</summary>
    public sealed class ChieuCaoTuongKhaiBao
    {
        /// <summary>Phần xây gạch của tường bao ở các mặt không khai báo riêng, tính từ nền; phía trên là tôn hoặc panel lên tới mái. 0 = không xây. Trống: theo cấu hình.</summary>
        public double? TuongBao { get; set; }
        /// <summary>Chiều dày phần xây của tường bao, mm. Có nhập thì trục biên nằm đúng ở mặt trong tường (cột áp sát tường). Trống: theo cấu hình.</summary>
        public double? DayTuongBao { get; set; }
        /// <summary>Tấm bao che phía trên phần xây ở các mặt không khai báo riêng: tôn hoặc panel. Trống: theo cấu hình.</summary>
        public LoaiTamBaoChe? TamTuongBao { get; set; }
        /// <summary>Chiều dày tấm bao che phía trên, mm. Trống: tôn 0,45, panel 50.</summary>
        public double? DayTamTuongBao { get; set; }
        /// <summary>Tường ngăn trong xưởng. Trống: tới đáy sàn tầng trên; phía trên là mái thì 3000.</summary>
        public double? VachNgan { get; set; }
        /// <summary>Tường ngăn các phòng trong khối văn phòng. Trống: tới đáy sàn tầng trên.</summary>
        public double? VanPhong { get; set; }
        /// <summary>Tường chắn mái của khối văn phòng ngoài xưởng, tính từ mặt sàn mái.</summary>
        public double ChanMaiVanPhong { get; set; } = 900;
        /// <summary>Vách buồng thang thoát nạn, tính từ nền tầng 1. Trống: suốt các tầng tới đỉnh cột.</summary>
        public double? BuongThang { get; set; }
        /// <summary>Tường thấp (vách khai báo loại TuongThap).</summary>
        public double TuongThap { get; set; } = 1000;
        /// <summary>Tường lan can (vách khai báo loại LanCan).</summary>
        public double LanCan { get; set; } = 1100;
        /// <summary>Tường thu hồi (vách khai báo loại ThuHoi). Trống: xây tới mái, đỉnh theo dốc mái.</summary>
        public double? ThuHoi { get; set; }
    }

    /// <summary>Loại tường khai báo trong nhà, quyết định chiều cao mặc định.</summary>
    public enum LoaiVach { VachNgan, TuongThap, LanCan, ThuHoi }

    public enum VatLieuVach { GachDac, GachRong, Block, Panel, ThachCao }

    /// <summary>Vách ngăn trong xưởng: theo trục (Truc + TuTruc/DenTruc) hoặc theo toạ độ (Dau/Cuoi, mm, gốc tại giao 1-A).</summary>
    public sealed class VachNganKhaiBao
    {
        public LoaiVach Loai { get; set; } = LoaiVach.VachNgan;
        public string? Truc { get; set; }
        public string? TuTruc { get; set; }
        public string? DenTruc { get; set; }
        public ToaDoKhaiBao? Dau { get; set; }
        public ToaDoKhaiBao? Cuoi { get; set; }
        public VatLieuVach VatLieu { get; set; } = VatLieuVach.GachRong;
        public double Day { get; set; } = 110;
        /// <summary>Chiều cao riêng của tường này, tính từ mặt sàn tầng đặt tường, mm. Trống: lấy theo loại ở <see cref="KienTruc.ChieuCaoTuong"/>.</summary>
        public double? Cao { get; set; }
        /// <summary>Tầng đặt vách (1 = tầng trệt).</summary>
        public int Tang { get; set; } = 1;
    }

    public sealed class ToaDoKhaiBao { public double X { get; set; } public double Y { get; set; } }

    /// <summary>Kiểu mặt tiền: vách kính lớn viền màu chữ L ngược; khung có một chân là mảng chéo; khung cổng hai chân thẳng quanh cửa chính;
    /// full kính: vách kính khung nhôm phủ cả mặt tiền từ nền lên mái, dùng được cho cả nhà văn phòng;
    /// tháp góc: tháp ốp alu ở góc nhà, dải kính đứng cạnh tháp nối băng kính ngang trên cao thành chữ L, lam ngang.</summary>
    public enum MauMatTien { VachKinh, MangCheo, KhungCong, FullKinh, ThapGoc }

    public enum CuaMatTien { CuaCuon, CuaKinh }

    /// <summary>Văn phòng trên sàn xưởng nhiều tầng: dải phòng ở các bước cột đầu tiên (sau mặt tiền trục 1), mỗi nhịp một phòng.</summary>
    public sealed class VanPhongTangKhaiBao
    {
        /// <summary>Số tầng có văn phòng, tính từ tầng 1.</summary>
        public int SoTang { get; set; } = 1;
        /// <summary>Chiều sâu dải phòng, số bước cột.</summary>
        public int SoBuoc { get; set; } = 1;
        /// <summary>Tên phòng lần lượt theo tầng rồi theo nhịp; thiếu thì lấy tên mặc định.</summary>
        public List<string> TenPhong { get; set; } = new();
    }

    public enum LoaiCua { CuaCuon, CuaTruot, CuaDi1Canh, CuaDi2Canh, CuaThoatHiem, CuaSo, Louver, CuaTroi }
    public enum HuongMoCua { VaoTrong, RaNgoai }
    public enum BanLeCua { Trai, Phai }

    /// <summary>Kích thước, block của ba loại cửa. Kích thước dùng cho cửa tự bố trí ở xưởng và buồng thang; block dùng cho mọi cửa cùng loại.</summary>
    public sealed class MauCuaKhaiBao
    {
        public MauCuaDi CuaDi { get; set; } = new();
        public MauCuaSo CuaSo { get; set; } = new();
        public MotMauCua CuaCuon { get; set; } = new();
        /// <summary>Mẫu áp cho một loại cửa; louver, cửa trượt, cửa trời không có mẫu riêng.</summary>
        public MotMauCua? Theo(LoaiCua l) => l switch
        {
            LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem => CuaDi, LoaiCua.CuaSo => CuaSo, LoaiCua.CuaCuon => CuaCuon, _ => null,
        };
    }

    public class MotMauCua
    {
        /// <summary>Bề rộng lỗ cửa, mm. Trống: đo từ block (nếu có block), không thì theo cấu hình.</summary>
        public double? Rong { get; set; }
        /// <summary>Chiều cao cửa, mm. Block mặt bằng không cho biết chiều cao nên luôn lấy ở ô này hoặc cấu hình.</summary>
        public double? Cao { get; set; }
        /// <summary>Tệp CAD (DWG, DXF) chứa block mặt bằng của cửa. Trống: block mẫu của phần mềm.</summary>
        public string? TepBlock { get; set; }
        /// <summary>Tên block trong tệp. Trống: lấy toàn bộ hình vẽ trong tệp.</summary>
        public string? TenBlock { get; set; }
        /// <summary>Số cánh đếm được trong block cửa đi; trống khi không có block (số cánh theo bề rộng cửa). Không lưu vào tệp phương án.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public int? SoCanhBlock { get; set; }
    }

    /// <summary>Cửa đặt trên tường/vách theo trục: tim cửa cách trục mốc <see cref="TuTruc"/> một khoảng <see cref="KhoangCach"/>;
    /// bỏ trống khoảng cách thì đặt giữa ô từ trục mốc đến trục kế tiếp.</summary>
    public sealed class CuaKhaiBaoKt : ICuaGhiRieng
    {
        /// <summary>Mã cửa. Bỏ trống để tự sinh (C1, CC1, CS1…).</summary>
        public string? Ma { get; set; }
        public LoaiCua Loai { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        /// <summary>Cao độ bậu cửa so với nền, mm. Bỏ trống: cửa đi 0, cửa sổ/louver theo cấu hình.</summary>
        public double? CaoDoBau { get; set; }
        /// <summary>Trục của tường/vách đặt cửa.</summary>
        public string Truc { get; set; } = "";
        public string TuTruc { get; set; } = "";
        public double? KhoangCach { get; set; }
        public int Tang { get; set; } = 1;
        public HuongMoCua HuongMo { get; set; } = HuongMoCua.VaoTrong;
        public BanLeCua BanLe { get; set; } = BanLeCua.Trai;
        /// <summary>Số cánh cửa đi. Trống: theo loại cửa và bề rộng.</summary>
        public SoCanhCua? SoCanh { get; set; }
        /// <summary>Vật liệu cửa đi chọn sẵn; có chọn thì thay cho câu ghi ở <see cref="VatLieu"/>.</summary>
        public ChatLieuCua? ChatLieu { get; set; }
        public string? VatLieu { get; set; }
        /// <summary>Số ô kính của cửa sổ. Trống: phần mềm tự chia theo kích thước.</summary>
        public SoOKinh? SoO { get; set; }
        /// <summary>Đã xóa trên khung xem, còn giữ để lấy lại được.</summary>
        public bool Xoa { get; set; }
        double? ICuaGhiRieng.BauCua { get => CaoDoBau; set => CaoDoBau = value; }
    }

    /// <summary>Nền và ngoài nhà. Ô bỏ trống lấy theo cấu hình.</summary>
    public sealed class NenNgoaiNhaKhaiBao
    {
        public double? RongViaHe { get; set; }
        public double? RongRanh { get; set; }
        /// <summary>Chiều sâu ram dốc tại cửa xe (cửa cuốn, cửa trượt), mm.</summary>
        public double? SauRam { get; set; }
        /// <summary>Độ dốc ram, %.</summary>
        public double? DoDocRam { get; set; }
        /// <summary>Cốt sân/vỉa hè ngoài nhà so với ±0.000, mm (âm).</summary>
        public double? CotNgoaiNha { get; set; }
        /// <summary>Lưới khe co giãn nền theo hai phương, mm. 0 = không vẽ.</summary>
        public double? KheCoGianX { get; set; }
        public double? KheCoGianY { get; set; }
    }
}
