using System.Collections.Generic;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Nhóm family dùng để chọn family Revit (công ty → thư viện Revit → family đã nạp → hình khối dự phòng).</summary>
    public enum NhomFamily
    {
        CotThepI, CotBtct, DamThepI, DamBtct, XaGoC, XaGoZ, ThanhTron, Ong, ThepGoc, MongDon,
        CuaCuon, CuaTruot, CuaDi1Canh, CuaDi2Canh, CuaThoatHiem, CuaSo, Louver,
    }

    /// <summary>Loại kết cấu Revit (StructuralType) của phần tử thanh.</summary>
    public enum LoaiKetCauRevit { Cot, Dam, Giang }

    /// <summary>Đường định vị của thanh so với tiết diện: tim, mặt trên hay mặt dưới (Revit: z-Justification).</summary>
    public enum CanhDung { Giua, Tren, Duoi }

    /// <summary>Dạng hình học của tiết diện (để đặt tham số family và dựng hình khối dự phòng).</summary>
    public enum DangTietDienRevit { I, ChuNhat, C, Z, Tron, Ong, L }

    /// <summary>Kế hoạch dựng mô hình trong Revit: mọi toạ độ mm, gốc giao trục 1-A, X dọc nhà, Y ngang nhà, Z cao độ so với ±0.000.
    /// Sinh từ cùng mô hình với bản vẽ, IFC, ETABS nên phần tử và mã (Ma) trùng nhau.</summary>
    public sealed class KeHoachRevit
    {
        public string PhienBan { get; set; } = "1.0";
        public string TenCongTrinh { get; set; } = "";
        public string DiaDiem { get; set; } = "";
        /// <summary>Tệp mô hình nguồn (để ghi vào nhật ký Revit).</summary>
        public string NguonMoHinh { get; set; } = "";
        public string GhiChuTietDien { get; set; } = "";
        public List<MucCaoDo> CaoDo { get; set; } = new();
        public List<TrucRevit> Truc { get; set; } = new();
        /// <summary>Danh mục loại (type) cần có: mỗi tiết diện / kích thước một loại, phần tử tham chiếu theo <see cref="LoaiRevit.Ma"/>.</summary>
        public List<LoaiRevit> Loai { get; set; } = new();
        public List<CotRevit> Cot { get; set; } = new();
        public List<ThanhRevit> Thanh { get; set; } = new();
        public List<MongRevit> Mong { get; set; } = new();
        public List<TuongRevit> Tuong { get; set; } = new();
        public List<CuaRevit> Cua { get; set; } = new();
        public List<SanRevit> San { get; set; } = new();
        public List<MaiRevit> Mai { get; set; } = new();
        /// <summary>Ghi chú về những gì không dựng hoặc dựng gần đúng (đưa vào nhật ký).</summary>
        public List<string> GhiChu { get; set; } = new();
        /// <summary>Kết quả tự kiểm tra kế hoạch (đạt / vấn đề).</summary>
        public List<DongKiemTra> KiemTra { get; set; } = new();
    }

    public sealed class DongKiemTra
    {
        public bool Dat { get; set; }
        public string NoiDung { get; set; } = "";
        public override string ToString() => (Dat ? "[ĐẠT] " : "[VẤN ĐỀ] ") + NoiDung;
    }

    public sealed class MucCaoDo
    {
        public string Ten { get; set; } = "";
        public double Z { get; set; }
    }

    public sealed class TrucRevit
    {
        public string Ten { get; set; } = "";
        /// <summary>true: trục ngang 1, 2… (đường song song Y tại X); false: trục dọc A, B… (song song X tại Y).</summary>
        public bool Ngang { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public bool LaTrucPhu { get; set; }
    }

    /// <summary>Một loại (type) family: tên loại, nhóm family, kích thước tiết diện (mm).</summary>
    public sealed class LoaiRevit
    {
        public string Ma { get; set; } = "";
        public NhomFamily Nhom { get; set; }
        /// <summary>Tên loại sẽ tạo trong Revit (tiền tố NX), vd "NX I400x250x6x12", "NX 300x400", "NX M1 2400x3600x400".</summary>
        public string TenLoai { get; set; } = "";
        public DangTietDienRevit Dang { get; set; }
        /// <summary>Tham số kích thước theo khoá chuẩn: h, b, tw, tf, d, t (tiết diện); rong, dai, day (móng); rong, cao (cửa).</summary>
        public Dictionary<string, double> KichThuoc { get; set; } = new();
        public string VatLieu { get; set; } = "";
    }

    public sealed class CotRevit
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        /// <summary>Nhóm hiển thị: KC-COT, KC-COT-VP, KC-CO-MONG, KC-COC.</summary>
        public string Nhom { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public double ZChan { get; set; }
        public double ZDinh { get; set; }
        /// <summary>Góc xoay quanh trục đứng (độ) để chiều cao tiết diện h nằm theo phương mô hình: 0 = h theo Y (ngang nhà), 90 = h theo X.</summary>
        public double GocXoay { get; set; }
        public string MucChan { get; set; } = "";
        public string MucDinh { get; set; } = "";
        public string ViTri { get; set; } = "";
    }

    /// <summary>Thanh thẳng (kèo, dầm, xà gồ, giằng, thanh chống) từ P0 đến P1.</summary>
    public sealed class ThanhRevit
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        /// <summary>KC-KEO, KC-DAM-CAU-TRUC, KC-XA-GO-MAI, KC-XA-GO-TUONG, KC-GIANG-MAI, KC-GIANG-COT, KC-THANH-CHONG, KC-GIANG-MONG, KC-DAM-VP.</summary>
        public string Nhom { get; set; } = "";
        public LoaiKetCauRevit KetCau { get; set; } = LoaiKetCauRevit.Dam;
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double Z0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double Z1 { get; set; }
        public CanhDung CanhDung { get; set; } = CanhDung.Giua;
        /// <summary>Véc tơ "lên" của tiết diện (hướng chiều cao h), vuông góc trục thanh; (0,0,1) với dầm thường.</summary>
        public double Ux { get; set; }
        public double Uy { get; set; }
        public double Uz { get; set; } = 1;
        /// <summary>Góc xoay tiết diện quanh trục thanh (độ, quy tắc bàn tay phải theo P0→P1), suy từ véc tơ lên — Revit: Cross-Section Rotation.</summary>
        public double GocMatCat { get; set; }
        /// <summary>Tiết diện cuối khác đầu (nách khung vát): loại hai đầu để ghi chú; Revit dựng bằng <see cref="Loai"/> (đầu lớn hơn).</summary>
        public string? LoaiCuoi { get; set; }
        public string Muc { get; set; } = "";
        public string ViTri { get; set; } = "";
    }

    public sealed class MongRevit
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public double ZDay { get; set; }
        public double ZTren { get; set; }
        /// <summary>Góc xoay đế (độ); 0 = cạnh "dai" theo Y.</summary>
        public double GocXoay { get; set; }
        public string Muc { get; set; } = "";
        public string ViTri { get; set; } = "";
    }

    /// <summary>Lỗ mở chữ nhật trên một tường (cửa có family nằm ở tường khác, hoặc cửa không có family).
    /// S0, S1: toạ độ dọc tim tường từ đầu tường; Z0, Z1 cao độ tuyệt đối.</summary>
    public sealed class LoMoRevit
    {
        public string Cua { get; set; } = "";
        public double S0 { get; set; }
        public double S1 { get; set; }
        public double Z0 { get; set; }
        public double Z1 { get; set; }
    }

    public sealed class DiemSZ
    {
        public double S { get; set; }
        public double Z { get; set; }
        public DiemSZ() { }
        public DiemSZ(double s, double z) { S = s; Z = z; }
    }

    /// <summary>Một tường (hoặc phần tường: phần xây dưới / phần tấm bao che trên) dựng theo tim X0Y0–X1Y1.
    /// <see cref="Bien"/> là đa giác biên trong mặt phẳng tường (s dọc tim từ đầu tường, z cao độ), ngược chiều kim đồng hồ.</summary>
    public sealed class TuongRevit
    {
        public string Ma { get; set; } = "";
        /// <summary>Tên loại tường (Wall Type) sẽ dùng/tạo, vd "NX Gạch rỗng 200", "NX Panel PU 50".</summary>
        public string LoaiTuong { get; set; } = "";
        public string VatLieu { get; set; } = "";
        public double Day { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double ZChan { get; set; }
        public double ZDinhLonNhat { get; set; }
        /// <summary>Pháp tuyến mặt ngoài (hướng ra ngoài nhà / ra khỏi phòng) để đặt mặt ngoài của loại tường đúng phía.</summary>
        public double Nx { get; set; }
        public double Ny { get; set; }
        public List<DiemSZ> Bien { get; set; } = new();
        /// <summary>true khi biên là chữ nhật (dựng bằng Wall.Create đường + chiều cao); false: tường hồi theo mái (dựng theo biên).</summary>
        public bool ChuNhat { get; set; }
        public string Muc { get; set; } = "";
        public string Nhom { get; set; } = "";
        public List<LoMoRevit> LoMo { get; set; } = new();
        public double ChieuDai => System.Math.Sqrt((X1 - X0) * (X1 - X0) + (Y1 - Y0) * (Y1 - Y0));
    }

    public sealed class CuaRevit
    {
        public string Ma { get; set; } = "";
        public string Loai { get; set; } = "";
        /// <summary>Tường chủ (phần chứa bậu cửa).</summary>
        public string Tuong { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        /// <summary>Toạ độ dọc tim tường chủ của tâm cửa.</summary>
        public double S { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public double ZBau { get; set; }
        public int Tang { get; set; } = 1;
        public string Muc { get; set; } = "";
        public string ViTri { get; set; } = "";
    }

    public sealed class Diem2R
    {
        public double X { get; set; }
        public double Y { get; set; }
        public Diem2R() { }
        public Diem2R(double x, double y) { X = x; Y = y; }
    }

    public sealed class SanRevit
    {
        public string Ma { get; set; } = "";
        public string LoaiSan { get; set; } = "";
        public string VatLieu { get; set; } = "";
        public double Day { get; set; }
        /// <summary>Cao độ mặt trên.</summary>
        public double ZMat { get; set; }
        public List<Diem2R> Bien { get; set; } = new();
        public List<List<Diem2R>> Lo { get; set; } = new();
        public string Muc { get; set; } = "";
        public string Nhom { get; set; } = "";
    }

    /// <summary>Một mặt mái phẳng chữ nhật X0..X1 × Y0..Y1, dốc theo phương Y: mép thấp ở Y0 (<see cref="ThapOY0"/>) hoặc Y1.
    /// Revit: mái theo đường bao (FootPrintRoof) chỉ cạnh mép thấp định độ dốc.</summary>
    public sealed class MaiRevit
    {
        public string Ma { get; set; } = "";
        public string LoaiMai { get; set; } = "";
        /// <summary>KT-MAI (mái chính) hoặc KT-NOC-GIO (mái trên nóc gió).</summary>
        public string Nhom { get; set; } = "";
        public string VatLieu { get; set; } = "";
        public double Day { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public bool ThapOY0 { get; set; }
        /// <summary>Độ dốc dạng tan (cao / dài), vd 0.10 cho i = 10 %.</summary>
        public double DoDoc { get; set; }
        /// <summary>Cao độ mặt trên tôn tại mép thấp và mép cao.</summary>
        public double ZMatThap { get; set; }
        public double ZMatCao { get; set; }
        public string Muc { get; set; } = "";
    }
}
