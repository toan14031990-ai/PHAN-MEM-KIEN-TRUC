using System.Collections.Generic;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Nhóm family dùng để chọn family Revit (công ty → thư viện Revit → family đã nạp → hình khối dự phòng).</summary>
    public enum NhomFamily
    {
        CotThepI, CotBtct, DamThepI, DamBtct, XaGoC, XaGoZ, ThanhTron, Ong, ThepGoc, MongDon, CocTron,
        CuaCuon, CuaTruot, CuaDi1Canh, CuaDi2Canh, CuaThoatHiem, CuaSo, Louver,
        XiBet, TieuNam, Lavabo,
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
        public string PhienBan { get; set; } = "1.1";
        public string TenCongTrinh { get; set; } = "";
        public string DiaDiem { get; set; } = "";
        public string HangMuc { get; set; } = "";
        public string ChuDauTu { get; set; } = "";
        public string MaHoSo { get; set; } = "";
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
        /// <summary>Trần treo từng phòng – Revit: Ceiling một lớp (thiếu loại trần nhiều lớp thì DirectShape).</summary>
        public List<SanRevit> Tran { get; set; } = new();
        /// <summary>Bộ đèn – Revit: DirectShape Lighting Fixtures đúng cỡ, đúng cao độ.</summary>
        public List<DenRevit> Den { get; set; } = new();
        /// <summary>Cầu thang (vế, chiếu nghỉ, lan can) – Revit: Stairs + Railing, thiếu thì DirectShape.</summary>
        public List<CauThangRevit> CauThang { get; set; } = new();
        /// <summary>Thiết bị vệ sinh, cửa buồng WC – Revit: family Plumbing Fixtures (thiếu thì DirectShape).</summary>
        public List<ThietBiRevit> ThietBi { get; set; } = new();
        /// <summary>Phòng (tên, tầng, diện tích) – Revit: Room đặt tại tâm phòng.</summary>
        public List<PhongRevit> Phong { get; set; } = new();
        /// <summary>Trang trí mặt tiền (khung viền, kính ốp, dải ốp, vạch màu, lam nhôm, trụ đá, logo) – Revit: DirectShape Generic Model
        /// mang vật liệu màu, cùng hình với mặt đứng CAD và SketchUp.</summary>
        public List<TrangTriRevit> TrangTri { get; set; } = new();
        /// <summary>Màu (R, G, B) của vật liệu NX theo bộ phối màu SketchUp: add-in gán cho vật liệu mỗi lần dựng để Revit cùng màu SketchUp.</summary>
        public Dictionary<string, int[]> MauVatLieu { get; set; } = new();
        /// <summary>Thuộc tính của từng phần tử theo mã: tên tham số Revit (NX_…) → giá trị. Add-in ghi thành tham số chia sẻ
        /// (Shared Parameter, nhóm "NhaXuong") trên đúng phần tử, lọc và lập bảng thống kê được trong Revit.</summary>
        public Dictionary<string, Dictionary<string, string>> ThuocTinh { get; set; } = new();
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

    public sealed class Diem3R
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public Diem3R() { }
        public Diem3R(double x, double y, double z) { X = x; Y = y; Z = z; }
    }

    /// <summary>Lăng trụ: đa giác phẳng (toạ độ thật, mm), các lỗ bên trong, kéo theo véc tơ (Dx, Dy, Dz) mm.</summary>
    public sealed class LangTruRevit
    {
        public List<Diem3R> Vien { get; set; } = new();
        public List<List<Diem3R>> Lo { get; set; } = new();
        public double Dx { get; set; }
        public double Dy { get; set; }
        public double Dz { get; set; }
    }

    /// <summary>Một nhóm trang trí mặt tiền cùng vật liệu (một DirectShape).</summary>
    public sealed class TrangTriRevit
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string Nhom { get; set; } = "KT-MAT-TIEN";
        public string VatLieu { get; set; } = "";
        public string Muc { get; set; } = "";
        public List<LangTruRevit> Khoi { get; set; } = new();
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

    public sealed class DenRevit
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string KyHieu { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        /// <summary>Cao độ đáy đèn; thân đèn cao <see cref="Cao"/> lên trên.</summary>
        public double ZDay { get; set; }
        public double Cao { get; set; }
        /// <summary>Hai cạnh theo trục nhà; đèn tròn: đường kính.</summary>
        public double RongX { get; set; }
        public double RongY { get; set; }
        public bool Tron { get; set; }
        public string Muc { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string Phong { get; set; } = "";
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

    /// <summary>Một vế thang thẳng: đường đi lên ở tim vế từ cổ bậc đầu (X0, Y0) đến cổ bậc cuối (X1, Y1); Z0 = cao độ chân vế,
    /// Z1 = cao độ mặt bậc cuối (mặt chiếu nghỉ / sàn đến).</summary>
    public sealed class VeThangRevit
    {
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double Z0 { get; set; }
        public double Z1 { get; set; }
        public int SoBac { get; set; }
        public double Rong { get; set; }
        /// <summary>Đường bao mặt bằng của vế (cho hình khối dự phòng).</summary>
        public List<Diem2R> Bien { get; set; } = new();
    }

    public sealed class ChieuNghiRevit
    {
        public List<Diem2R> Bien { get; set; } = new();
        public double Z { get; set; }
        public double Day { get; set; }
        public bool LaChieuToi { get; set; }
    }

    /// <summary>Một đường lan can (polyline mặt bằng). TheoThang: lan can dọc vế (Revit gắn vào cầu thang); không thì lan can phẳng tại cao độ Z.</summary>
    public sealed class LanCanRevit
    {
        public string Ma { get; set; } = "";
        public List<Diem2R> Diem { get; set; } = new();
        public double Z { get; set; }
        public bool TheoThang { get; set; }
        public string Muc { get; set; } = "";
    }

    /// <summary>Một cầu thang (một đợt từ sàn dưới lên sàn trên).</summary>
    public sealed class CauThangRevit
    {
        public string Ma { get; set; } = "";
        public string TenLoai { get; set; } = "";
        public string VatLieu { get; set; } = "";
        public bool Btct { get; set; }
        /// <summary>Thang xoắn: Revit dựng hình khối dự phòng (bậc hình quạt).</summary>
        public bool Xoan { get; set; }
        public string MucChan { get; set; } = "";
        public string MucDinh { get; set; } = "";
        public double ZChan { get; set; }
        public double ZDinh { get; set; }
        public int SoBac { get; set; }
        /// <summary>Chiều cao cổ bậc, bề rộng mặt bậc, bề rộng vế (mm).</summary>
        public double H { get; set; }
        public double B { get; set; }
        public double RongVe { get; set; }
        public double DayBanThang { get; set; }
        public double CaoLanCan { get; set; }
        public List<VeThangRevit> Ve { get; set; } = new();
        public List<ChieuNghiRevit> ChieuNghi { get; set; } = new();
        public List<LanCanRevit> LanCan { get; set; } = new();
        /// <summary>Bậc thang xoắn: mỗi bậc một tứ giác mặt bằng + cao độ mặt bậc.</summary>
        public List<BacXoanRevit> BacXoan { get; set; } = new();
    }

    public sealed class BacXoanRevit
    {
        public List<Diem2R> Bien { get; set; } = new();
        public double Z { get; set; }
    }

    public enum LoaiThietBiRevit { XiBet, TieuNam, Lavabo, ChauGiat, PheuThu, CuaBuongWc }

    /// <summary>Thiết bị đặt điểm: gốc (X, Y, Z), góc quay (độ, hướng mặt trước của thiết bị), kích thước hình khối dự phòng.</summary>
    public sealed class ThietBiRevit
    {
        public string Ma { get; set; } = "";
        public LoaiThietBiRevit Loai { get; set; }
        /// <summary>Mã loại family (<see cref="LoaiRevit.Ma"/>); rỗng: luôn dựng hình khối (phễu thu, chậu giặt, cửa buồng compact).</summary>
        public string LoaiFamily { get; set; } = "";
        public string Ten { get; set; } = "";
        /// <summary>Điểm đặt family: giữa mép sau áp tường (phễu thu: tâm), cao độ sàn.</summary>
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        /// <summary>Hướng mặt trước (độ, từ trục X ngược chiều kim đồng hồ).</summary>
        public double Goc { get; set; }
        /// <summary>Tâm mặt bằng của hình khối dự phòng.</summary>
        public double Tx { get; set; }
        public double Ty { get; set; }
        /// <summary>Hình khối dự phòng: rộng (vuông góc hướng trước), sâu (theo hướng trước), cao, cao độ đáy so với sàn.</summary>
        public double Rong { get; set; }
        public double Sau { get; set; }
        public double Cao { get; set; }
        public double ZDay { get; set; }
        public string Muc { get; set; } = "";
        public string Phong { get; set; } = "";
    }

    public sealed class PhongRevit
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string So { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public double DienTich { get; set; }
        public string Muc { get; set; } = "";
    }
}
