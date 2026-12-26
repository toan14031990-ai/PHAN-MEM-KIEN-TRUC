using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Loại móng. TuDong: móng đơn nếu sức chịu tải nền đủ, cọc nếu nền yếu (R nhỏ hơn ngưỡng cấu hình) hoặc móng đơn quá lớn.</summary>
    public enum LoaiMong { TuDong, Don, Bang, Coc }

    /// <summary>Loại cọc ép: cọc tròn bê tông ly tâm ứng suất trước (PHC) hoặc cọc vuông BTCT.</summary>
    public enum LoaiCoc { LyTam, Vuong }

    /// <summary>Liên kết chân cột khung. TuDong: thép có cầu trục → ngàm, không cầu trục → khớp; BTCT → ngàm.</summary>
    public enum LienKetChanCot { TuDong, Ngam, Khop }

    public enum LoaiXaGo { C, Z }

    /// <summary>Kết cấu (schema 1.4). Mọi ô tuỳ chọn: bỏ trống thì lấy tiết diện sơ bộ theo kinh nghiệm trong cấu hình <c>ket_cau.json</c>.
    /// Tiết diện ở đây là SƠ BỘ; tiết diện tính toán sẽ thay ở mốc thiết kế tiết diện.</summary>
    public sealed class KetCauKhaiBao
    {
        public DiaChatKhaiBao? DiaChat { get; set; }
        public LienKetChanCot ChanCot { get; set; } = LienKetChanCot.TuDong;
        public LoaiMong LoaiMong { get; set; } = LoaiMong.TuDong;
        /// <summary>Móng cột khối văn phòng; bỏ trống thì như móng khung.</summary>
        public LoaiMong? LoaiMongVanPhong { get; set; }
        public LoaiCoc LoaiCoc { get; set; } = LoaiCoc.LyTam;
        /// <summary>Đường kính cọc tròn hoặc cạnh cọc vuông, mm; bỏ trống lấy cấu hình. Chiều dài và sức chịu tải do phần mềm tính.</summary>
        public double? CanhCoc { get; set; }
        /// <summary>Cỡ cọc để điền sẵn khi nhập địa chất: cỡ đã ghi trong tệp; tệp cũ đã có địa chất mà không ghi cỡ thì giữ cỡ cũ; còn lại lấy cỡ cho nhà mới.</summary>
        public static double CoCocDienSan(KetCauKhaiBao? kc, CauHinh.QuyTacMong q, LoaiCoc loai) =>
            kc?.LoaiCoc == loai && (kc.Coc?.Canh ?? kc.CanhCoc) is double c ? c : kc?.DiaChat?.Lop is { Count: > 0 } && kc.LoaiCoc == loai ? q.CocCanh : q.CoCocMoi(loai);
        /// <summary>true: cho giãn khoảng cách cọc theo phương mô men (3d đến 6d) để bớt số cọc, đổi lại đài lớn hơn. Bỏ trống, false: giữ 3d.</summary>
        public bool? GianCoc { get; set; }
        /// <summary>Chiều dài, sức chịu tải cọc nhập tay; có mục này thì phần mềm không tự tính cọc.</summary>
        public CocKhaiBao? Coc { get; set; }
        /// <summary>Cao độ mặt cổ móng (đáy bản đế cột thép / chân cột BTCT), mm. Bỏ trống lấy cấu hình.</summary>
        public double? CaoDoMatMong { get; set; }
        /// <summary>Kích thước phần mềm tự tăng khi cỡ lấy sẵn không đủ. Mỗi lần thiết kế tính lại từ đầu; người dùng không nhập.</summary>
        public TuChonKhaiBao? TuChon { get; set; }

        /// <summary>Tiết diện chữ I tổ hợp người dùng nhập (thép); BTCT chỉ dùng b, h.</summary>
        public TietDienIKhaiBao? CotBien { get; set; }
        /// <summary>Cột biên vát (khoiNha.kieuCotThep = Vat): chiều cao tiết diện chân cột, mm; cotBien là tiết diện đầu cột. Bỏ trống thì lấy nửa đầu cột.</summary>
        public double? CotBienHChan { get; set; }
        public TietDienIKhaiBao? CotGiua { get; set; }
        public TietDienIKhaiBao? CotHoi { get; set; }
        public TietDienIKhaiBao? Keo { get; set; }
        /// <summary>Tiết diện kèo tại mặt cột (đầu nách khung vát).</summary>
        public TietDienIKhaiBao? Nach { get; set; }
        public TietDienIKhaiBao? DamCauTruc { get; set; }

        public XaGoKhaiBao? XaGoMai { get; set; }
        public XaGoKhaiBao? XaGoTuong { get; set; }
        /// <summary>Tên tiết diện thanh giằng: "Φ20", "L75x6", "2L75x6", "D90x3" (ống).</summary>
        public string? GiangMai { get; set; }
        public string? GiangCot { get; set; }
        /// <summary>Thanh chống dọc nhà (đỉnh cột, trong khoang giằng), vd "D114x4".</summary>
        public string? ThanhChong { get; set; }
        /// <summary>Thanh chống dọc nhà ở giữa chiều cao cột (nhà cao); trống = như thanh chống đỉnh cột.</summary>
        public string? ThanhChongCot { get; set; }
        /// <summary>Thứ tự các khoang (bước cột, đếm từ 1) đặt giằng; bỏ trống thì theo cấu hình (khoang thứ 2 từ hai đầu và cạnh khe nhiệt).</summary>
        public List<int>? KhoangGiang { get; set; }

        public VanPhongKetCauKhaiBao? VanPhong { get; set; }
        /// <summary>Xưởng nhiều tầng: tiết diện dầm sàn chính / phụ, kết cấu dốc xe (người dùng nhập hoặc thiết kế ghi lại).</summary>
        public SanXuongKetCauKhaiBao? SanXuong { get; set; }

        /// <summary>Móng đã thiết kế (mốc 7 luồng B ghi vào, hoặc người dùng nhập): thay kích thước / cốt thép sơ bộ của loại móng cùng mã
        /// (M1, ĐC2, MB1…) hoặc của mọi loại móng đỡ loại cột <see cref="MongKhaiBao.LoaiCot"/>.</summary>
        public List<MongKhaiBao>? Mong { get; set; }

        /// <summary>Chân cột thép (bản đế, bu lông neo, sườn, chốt chịu cắt) đã tính theo phản lực chân cột, hoặc người dùng nhập; mỗi loại cột một dòng.</summary>
        public List<ChanCotKhaiBao>? ChanCotThep { get; set; }

        /// <summary>Cốt thép đã tính của cấu kiện BTCT (mốc 7 luồng B ghi vào): khoá cotBien, cotGiua, cotHoi, cotVanPhong (cột),
        /// keo (dầm mái), damVanPhong (dầm sàn). Bỏ trống thì bản vẽ dùng cốt thép sơ bộ theo hàm lượng kinh nghiệm.</summary>
        public Dictionary<string, BoTriThepKhaiBao>? CotThep { get; set; }

        /// <summary>Đánh dấu tiết diện / móng / cốt thép trong mục này là kết quả TÍNH TOÁN (lệnh thietke, thietke-btct, hosokc),
        /// không còn là sơ bộ. Bản vẽ kết cấu đổi ghi chú tương ứng.</summary>
        public DaThietKeKhaiBao? DaThietKe { get; set; }

        /// <summary>Thay số liệu địa chất. Móng đã thiết kế theo nền cũ bị bỏ để tính lại; <paramref name="tuTinh"/>: bỏ cả sức chịu tải và cọc nhập tay,
        /// để phần mềm tính theo các lớp đất.</summary>
        public void NhanDiaChat(DiaChatKhaiBao? moi, bool tuTinh)
        {
            double? nhapTay = DiaChat?.SucChiuTai;
            DiaChat = moi;
            if (moi != null) { moi.SucChiuTai = tuTinh ? null : nhapTay; if (tuTinh) Coc = null; }
            if (DaThietKe?.Mong == true) { DaThietKe.Mong = false; Mong = null; }
        }
    }

    /// <summary>Cốt thép một nhóm cấu kiện BTCT. Cột: số thanh mỗi cạnh b / h (gồm thanh góc), đường kính; dầm: thép dưới / trên; đai.</summary>
    public sealed class BoTriThepKhaiBao
    {
        public int? SoThanhCanhB { get; set; }
        public int? SoThanhCanhH { get; set; }
        public double? PhiCot { get; set; }
        public int? SoThanhDuoi { get; set; }
        public double? PhiDuoi { get; set; }
        public int? SoThanhTren { get; set; }
        public double? PhiTren { get; set; }
        public double? PhiDai { get; set; }
        /// <summary>Bước đai đoạn gần gối / đầu cột và đoạn giữa, mm.</summary>
        public double? BuocDai { get; set; }
        public double? BuocDaiGiua { get; set; }
        /// <summary>Số nhánh đai (dầm rộng: 4 nhánh).</summary>
        public int? SoNhanhDai { get; set; }
        /// <summary>Hệ số sử dụng lớn nhất (ghi bảng trên bản vẽ).</summary>
        public double? HeSoSuDung { get; set; }
    }

    /// <summary>Nguồn gốc tính toán của mục ketCau (ghi chú bản vẽ, thuyết minh).</summary>
    public sealed class DaThietKeKhaiBao
    {
        /// <summary>Tiết diện thép (cột, kèo, nách, cột hồi, xà gồ, giằng, dầm cầu trục) đã chọn theo TCVN 5575.</summary>
        public bool Thep { get; set; }
        /// <summary>Tiết diện + cốt thép BTCT (cột, dầm, sàn) đã chọn theo TCVN 5574.</summary>
        public bool Btct { get; set; }
        /// <summary>Tiết diện <c>ketCau.keo</c> do người dùng nhập tay trước khi thiết kế (khung BTCT: vẽ dầm mái bê tông thay cho kèo thép theo mẫu).</summary>
        public bool KeoNguoiDung { get; set; }
        /// <summary>Móng đã thiết kế theo TCVN 9362 / 10304.</summary>
        public bool Mong { get; set; }
        public string Ngay { get; set; } = "";
        /// <summary>Tên tài liệu thuyết minh tính toán đi kèm (ghi trên bản vẽ).</summary>
        public string ThuyetMinh { get; set; } = "";
    }

    public sealed class ThepLuoiKhaiBao
    {
        public double Phi { get; set; }
        public double Buoc { get; set; }
    }

    /// <summary>Một loại móng khai báo. Ô bỏ trống giữ giá trị sơ bộ. Khớp theo <c>Ma</c> trước, không có thì theo <c>LoaiCot</c>
    /// (Bien/Giua/Hoi/VanPhong), có thể thêm <c>TrucDoc</c> để chỉ áp cho móng dưới cột của trục dọc đó.</summary>
    public sealed class MongKhaiBao
    {
        public string? Ma { get; set; }
        public string? TrucDoc { get; set; }
        public NhaXuong.Core.CauHinh.LoaiCot? LoaiCot { get; set; }
        public LoaiMong? Loai { get; set; }
        public double? Bx { get; set; }
        public double? By { get; set; }
        public double? H { get; set; }
        public double? CoBx { get; set; }
        public double? CoBy { get; set; }
        public ThepLuoiKhaiBao? ThepX { get; set; }
        public ThepLuoiKhaiBao? ThepY { get; set; }
        public int? SoCoc { get; set; }
        /// <summary>Khoảng cách tim cọc theo phương By (phương mô men), mm; bỏ trống lấy 3d.</summary>
        public double? KhoangCachCoc { get; set; }
        /// <summary>Nội lực tính toán chi phối tại chân cột (bao tổ hợp, mốc 7): N (kN), |M| (kNm); áp lực đáy móng (kPa), lực cọc lớn nhất (kN).</summary>
        public double? NTinhToan { get; set; }
        public double? MTinhToan { get; set; }
        public double? ApLucTb { get; set; }
        public double? ApLucMax { get; set; }
        public double? PCocMax { get; set; }
        public double? HeSoSuDung { get; set; }
    }

    /// <summary>Chân cột thép của một loại cột. Kích thước theo tiết diện cột: B theo bề rộng cánh b, H theo chiều cao h. Ô bỏ trống giữ giá trị cấu tạo sơ bộ.</summary>
    public sealed class ChanCotKhaiBao
    {
        public NhaXuong.Core.CauHinh.LoaiCot? LoaiCot { get; set; }
        public double? BanDeB { get; set; }
        public double? BanDeH { get; set; }
        public double? BanDeDay { get; set; }
        /// <summary>Tổng số bu lông neo, chia đều hai phía theo phương h.</summary>
        public int? SoBuLong { get; set; }
        public double? DuongKinh { get; set; }
        /// <summary>Đoạn bu lông chôn trong bê tông, mm.</summary>
        public double? ChieuDaiNeo { get; set; }
        /// <summary>Khoảng cách từ tim cột tới hàng bu lông theo phương h, mm.</summary>
        public double? BuLongCachTim { get; set; }
        /// <summary>Khoảng cách từ tim bu lông ngoài cùng tới mép bản đế theo phương b, mm.</summary>
        public double? BuLongCachMep { get; set; }
        public double? SuonDay { get; set; }
        public double? SuonCao { get; set; }
        /// <summary>Số sườn ngang ở mỗi bên bụng cột, giữa hai cánh.</summary>
        public int? SoSuonBung { get; set; }
        /// <summary>Đường hàn cánh cột vào bản đế; 0 là hàn ngấu hoàn toàn (vát mép).</summary>
        public double? HanCanh { get; set; }
        public double? HanSuon { get; set; }
        /// <summary>Chốt chịu cắt dưới bản đế: rộng × cao × dày; bỏ trống khi ma sát đủ.</summary>
        public double? ChotRong { get; set; }
        public double? ChotCao { get; set; }
        public double? ChotDay { get; set; }
        /// <summary>Nội lực tính toán lớn nhất tại chân cột: nén, nhổ (kN), |M| (kNm), |Q| (kN).</summary>
        public double? NTinhToan { get; set; }
        public double? NhoTinhToan { get; set; }
        public double? MTinhToan { get; set; }
        public double? QTinhToan { get; set; }
        public double? HeSoSuDung { get; set; }
    }

    public sealed class CocKhaiBao
    {
        /// <summary>Loại cọc, lấy từ ketCau.loaiCoc.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public LoaiCoc Loai { get; set; } = LoaiCoc.LyTam;
        [System.Text.Json.Serialization.JsonIgnore]
        public bool Tron => Loai == LoaiCoc.LyTam;
        /// <summary>"D300" hoặc "300×300".</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string TenTietDien => TenCo(Loai, Canh);
        public static string TenCo(LoaiCoc loai, double canh) => loai == LoaiCoc.LyTam ? $"D{canh:0}" : $"{canh:0}×{canh:0}";
        /// <summary>"cọc ly tâm D300" hoặc "cọc vuông 300×300".</summary>
        public static string TenDu(LoaiCoc loai, double canh) => (loai == LoaiCoc.LyTam ? "cọc ly tâm " : "cọc vuông ") + TenCo(loai, canh);
        /// <summary>Đường kính cọc tròn hoặc cạnh cọc vuông, mm.</summary>
        public double Canh { get; set; } = 300;
        public double ChieuDai { get; set; } = 18000;
        /// <summary>Sức chịu tải cho phép của một cọc, kN.</summary>
        public double SucChiuTai { get; set; } = 450;
        /// <summary>Sức chịu nhổ tiêu chuẩn tính từ các lớp đất, kN; null khi cọc nhập tay hoặc chưa có địa chất.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public double? SucChiuNho { get; set; }
        /// <summary>Nguồn của sức chịu tải (thí nghiệm nén tĩnh, tính theo khảo sát…); trống = người dùng nhập.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string? CanCu { get; set; }
    }

    public sealed class TietDienIKhaiBao
    {
        public double H { get; set; }
        public double B { get; set; }
        public double? Tw { get; set; }
        public double? Tf { get; set; }
    }

    /// <summary>Kết quả tự tăng cỡ của lần thiết kế gần nhất (ketCau.tuChon). Ô trống: dùng cỡ lấy sẵn theo quy tắc.</summary>
    public sealed class TuChonKhaiBao
    {
        /// <summary>Chiều sâu đáy móng để đủ chỗ chôn bu lông neo chân cột thép, mm; chỉ dùng khi không nhập <see cref="DiaChatKhaiBao.ChieuSauChonMong"/>.</summary>
        public double? ChieuSauMong { get; set; }
        public NocGioTuChon? NocGio { get; set; }
        public ChanMaiTuChon? ChanMai { get; set; }
    }

    /// <summary>Cỡ thép nóc gió đã tăng theo bản tính.</summary>
    public sealed class NocGioTuChon
    {
        /// <summary>Tên thép khung nóc gió, một cỡ của ThepNocGio.</summary>
        public string? Khung { get; set; }
        /// <summary>Xà gồ C đỡ tôn: cao, cánh, dày, mm.</summary>
        public double? XaGoCao { get; set; }
        public double? XaGoCanh { get; set; }
        public double? XaGoDay { get; set; }
        /// <summary>Số hàng xà gồ mái nóc mỗi bên.</summary>
        public int? HangXaGoMai { get; set; }
        /// <summary>Tên thép dầm phụ đỡ khung đầu.</summary>
        public string? DamPhu { get; set; }
        /// <summary>Khung BTCT: bu lông chân trụ xuyên suốt dầm mái thay bu lông hoá chất.</summary>
        public bool? BuLongXuyenDam { get; set; }
    }

    /// <summary>Cỡ thép tường chắn mái đã tăng theo bản tính.</summary>
    public sealed class ChanMaiTuChon
    {
        public string? Tru { get; set; }
        /// <summary>Khoảng cách lớn nhất giữa hai hàng xà gồ, mm.</summary>
        public double? BuocXaGo { get; set; }
    }

    public sealed class XaGoKhaiBao
    {
        /// <summary>Bỏ trống: xà gồ mái theo quy tắc kết cấu (Z), xà gồ tường C.</summary>
        public LoaiXaGo? Loai { get; set; }
        public double? H { get; set; }
        public double? B { get; set; }
        public double? C { get; set; }
        public double? T { get; set; }
        /// <summary>Khoảng cách lớn nhất giữa hai xà gồ, mm (bỏ trống: theo loại tôn).</summary>
        public double? KhoangCach { get; set; }
    }

    public sealed class VanPhongKetCauKhaiBao
    {
        public double? SanDay { get; set; }
        public double? DamB { get; set; }
        public double? DamH { get; set; }
        public double? CotB { get; set; }
        public double? CotH { get; set; }
        /// <summary>Lưới thép dưới / thép gối của sàn đã tính (ô bất lợi nhất), null thì theo cấu hình sơ bộ.</summary>
        public ThepLuoiKhaiBao? ThepSanDuoi { get; set; }
        public ThepLuoiKhaiBao? ThepSanTren { get; set; }
    }

    /// <summary>Kết cấu sàn xưởng nhiều tầng. Khung thép: dầm I tổ hợp (H, B, Tw, Tf); khung BTCT: dầm chữ nhật (B × H, Tw/Tf bỏ trống).</summary>
    public sealed class SanXuongKetCauKhaiBao
    {
        public TietDienIKhaiBao? DamChinh { get; set; }
        public TietDienIKhaiBao? DamPhu { get; set; }
        public double? DaySan { get; set; }
        /// <summary>Khung BTCT: thép dưới (phương ngắn), thép gối trên dầm phụ của sàn đã tính; null thì theo cấu hình sơ bộ.</summary>
        public ThepLuoiKhaiBao? ThepSanDuoi { get; set; }
        public ThepLuoiKhaiBao? ThepSanTren { get; set; }
        /// <summary>Cột và dầm khung đỡ dốc xe (BTCT b × h), chiều dày bản dốc.</summary>
        public TietDienIKhaiBao? CotDoc { get; set; }
        public TietDienIKhaiBao? DamDoc { get; set; }
        public double? DayBanDoc { get; set; }
    }
}
