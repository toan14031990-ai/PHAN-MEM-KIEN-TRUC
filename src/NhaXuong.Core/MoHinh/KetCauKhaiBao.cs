using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Loại móng. TuDong: móng đơn nếu sức chịu tải nền đủ, cọc nếu nền yếu (R nhỏ hơn ngưỡng cấu hình) hoặc móng đơn quá lớn.</summary>
    public enum LoaiMong { TuDong, Don, Bang, Coc }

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
        public CocKhaiBao? Coc { get; set; }
        /// <summary>Cao độ mặt cổ móng (đáy bản đế cột thép / chân cột BTCT), mm. Bỏ trống lấy cấu hình.</summary>
        public double? CaoDoMatMong { get; set; }

        /// <summary>Tiết diện chữ I tổ hợp người dùng nhập (thép); BTCT chỉ dùng b, h.</summary>
        public TietDienIKhaiBao? CotBien { get; set; }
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
        /// <summary>Thứ tự các khoang (bước cột, đếm từ 1) đặt giằng; bỏ trống thì theo cấu hình (khoang thứ 2 từ hai đầu và cạnh khe nhiệt).</summary>
        public List<int>? KhoangGiang { get; set; }

        public VanPhongKetCauKhaiBao? VanPhong { get; set; }

        /// <summary>Móng đã thiết kế (mốc 7 luồng B ghi vào, hoặc người dùng nhập): thay kích thước / cốt thép sơ bộ của loại móng cùng mã
        /// (M1, ĐC2, MB1…) hoặc của mọi loại móng đỡ loại cột <see cref="MongKhaiBao.LoaiCot"/>.</summary>
        public List<MongKhaiBao>? Mong { get; set; }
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
    }

    public sealed class DiaChatKhaiBao
    {
        /// <summary>Sức chịu tải tính toán của nền R tại đáy móng, kPa (kN/m²).</summary>
        public double? SucChiuTai { get; set; }
        /// <summary>Chiều sâu chôn móng (đáy móng so với ±0.000), mm.</summary>
        public double? ChieuSauChonMong { get; set; }
        public string MoTa { get; set; } = "";
    }

    public sealed class CocKhaiBao
    {
        /// <summary>Cạnh cọc vuông BTCT, mm.</summary>
        public double Canh { get; set; } = 300;
        public double ChieuDai { get; set; } = 18000;
        /// <summary>Sức chịu tải cho phép của một cọc, kN.</summary>
        public double SucChiuTai { get; set; } = 450;
    }

    public sealed class TietDienIKhaiBao
    {
        public double H { get; set; }
        public double B { get; set; }
        public double? Tw { get; set; }
        public double? Tf { get; set; }
    }

    public sealed class XaGoKhaiBao
    {
        public LoaiXaGo Loai { get; set; } = LoaiXaGo.C;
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
    }
}
