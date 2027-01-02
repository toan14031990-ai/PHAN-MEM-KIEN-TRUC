using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Điểm/véc tơ phẳng trong toạ độ mô hình (mm, gốc tại giao 1-A).</summary>
    public readonly record struct Diem2(double X, double Y)
    {
        public static Diem2 operator +(Diem2 a, Diem2 b) => new(a.X + b.X, a.Y + b.Y);
        public static Diem2 operator -(Diem2 a, Diem2 b) => new(a.X - b.X, a.Y - b.Y);
        public static Diem2 operator *(Diem2 a, double k) => new(a.X * k, a.Y * k);
        public double DoDai => Math.Sqrt(X * X + Y * Y);
        public Diem2 DonVi => DoDai < 1e-12 ? this : this * (1 / DoDai);
        /// <summary>Xoay 90° ngược chiều kim đồng hồ.</summary>
        public Diem2 Xoay90 => new(-Y, X);
        public double Nhan(Diem2 o) => X * o.X + Y * o.Y;
        public override string ToString() => $"({X:0}, {Y:0})";
    }

    public enum LoaiTuong { BaoChe, VanPhong, VachNgan }

    /// <summary>Vật liệu của phần tường bị mặt phẳng cắt mặt bằng cắt qua (quyết định cách tô).</summary>
    public enum VatLieuCat { GachDac, GachRong, Block, Panel, Ton, ThachCao }

    /// <summary>Một đoạn tường thẳng đã định vị. <see cref="Dau"/>–<see cref="Cuoi"/> là tim phần bị cắt; <see cref="PhapTuyenTrong"/> chỉ vào trong nhà/phòng.</summary>
    public sealed class TuongDinhVi
    {
        public string Ma { get; set; } = "";
        public LoaiTuong Loai { get; set; }
        /// <summary>Vách bao hộp kỹ thuật nằm trong lòng một phòng, không phải biên phòng.</summary>
        public bool LaHopKyThuat { get; set; }
        /// <summary>Trục gắn với tường (mặt nhà, trục vách); rỗng nếu tường theo toạ độ.</summary>
        public string Truc { get; set; } = "";
        public Diem2 Dau { get; set; }
        public Diem2 Cuoi { get; set; }
        public Diem2 PhapTuyenTrong { get; set; }
        public double Day { get; set; }
        public VatLieuCat VatLieu { get; set; }
        /// <summary>Loại tường khai báo trong nhà (chỉ dùng khi <see cref="Loai"/> là vách ngăn).</summary>
        public LoaiVach Kieu { get; set; }
        /// <summary>Tên gọi theo loại tường.</summary>
        public string TenLoai => Loai switch
        {
            LoaiTuong.BaoChe => "Tường bao", LoaiTuong.VanPhong => "Tường văn phòng",
            _ => Kieu switch { LoaiVach.TuongThap => "Tường thấp", LoaiVach.LanCan => "Tường lan can", LoaiVach.ThuHoi => "Tường thu hồi", _ => "Vách ngăn" },
        };
        /// <summary>Chiều cao phần xây (tường bao) hoặc cả tường (các loại khác), mm, tính từ mặt sàn tầng <see cref="TangTu"/>.
        /// Tường bao: 0 = không xây, cả mặt là tấm bao che. Chỗ vượt mái thì cắt theo mái (<see cref="DinhTuong"/>).</summary>
        public double CaoXay { get; set; }
        /// <summary>Không nhập số: tường xây tới mái, đỉnh theo dốc mái (<see cref="CaoXay"/> là cao độ mặt mái chỗ cao nhất).</summary>
        public bool ToiMai { get; set; }
        /// <summary>Chiều cao ghi trên bản vẽ: số mm, hoặc "tới mái".</summary>
        public string CaoChu => ToiMai ? "tới mái" : CaoXay.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        public LoaiTamBaoChe PhanTren { get; set; }
        public double DayPhanTren { get; set; }
        /// <summary>Loại tấm bao che của tường (cả khi không xây), dùng cho mặt đứng.</summary>
        public LoaiTamBaoChe LoaiTam { get; set; }
        public double DayTam { get; set; }
        /// <summary>Màu hoàn thiện người dùng ghi cho phần xây / phần tấm (mặt đứng).</summary>
        public string? MaMauXay { get; set; }
        public string? MaMauTren { get; set; }
        public List<double> GiangTuong { get; set; } = new();
        public int TangTu { get; set; } = 1;
        public int TangDen { get; set; } = 1;
        /// <summary>Đường dẫn ô khai báo (vd kienTruc.tuongBao[0]) hoặc "mặc định".</summary>
        public string Nguon { get; set; } = "";

        public double ChieuDai => (Cuoi - Dau).DoDai;
        public Diem2 Huong => (Cuoi - Dau).DonVi;
        public Diem2 DiemTai(double t) => Dau + Huong * t;
        /// <summary>Toạ độ dọc tường của hình chiếu điểm p.</summary>
        public double ThamSo(Diem2 p) => (p - Dau).Nhan(Huong);
        /// <summary>Khoảng cách có dấu từ tim tường đến p theo pháp tuyến trong.</summary>
        public double KhoangCachPhapTuyen(Diem2 p) => (p - Dau).Nhan(PhapTuyenTrong);
        public bool CoTang(int t) => t >= TangTu && t <= TangDen;
        public bool LaXay => VatLieu is VatLieuCat.GachDac or VatLieuCat.GachRong or VatLieuCat.Block or VatLieuCat.ThachCao;
        public bool Ngang => Math.Abs(Huong.Y) < 1e-9;
        /// <summary>Mặt ngoài (phía ngược pháp tuyến trong) tại tham số t.</summary>
        public Diem2 MatNgoaiTai(double t) => DiemTai(t) - PhapTuyenTrong * (Day / 2);

        /// <summary>Các đoạn tường đặc giữa các lỗ mở [a, b] (tham số dọc tường).</summary>
        public static List<(double A, double B)> CacDoanDac(double chieuDai, IEnumerable<(double A, double B)> lo)
        {
            var kq = new List<(double, double)>();
            double t = 0;
            foreach (var (a, b) in lo.Select(x => (Math.Max(0, x.A), Math.Min(chieuDai, x.B))).Where(x => x.Item2 > x.Item1).OrderBy(x => x.Item1))
            {
                if (a > t + 1e-6) kq.Add((t, a));
                t = Math.Max(t, b);
            }
            if (chieuDai > t + 1e-6) kq.Add((t, chieuDai));
            return kq;
        }
    }

    /// <summary>Cửa đã định vị trên tường chủ. Tâm cửa nằm trên tim tường.</summary>
    public sealed class CuaDinhVi
    {
        public string Ma { get; set; } = "";
        public LoaiCua Loai { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public double CaoDoBau { get; set; }
        public string VatLieu { get; set; } = "";
        public TuongDinhVi? Tuong { get; set; }
        /// <summary>Tham số dọc tường chủ của tim cửa.</summary>
        public double T { get; set; }
        public Diem2 Tam { get; set; }
        /// <summary>Hướng dọc tường (đơn vị) và pháp tuyến phía trong (phía cánh mở vào).</summary>
        public Diem2 Huong { get; set; } = new(1, 0);
        public Diem2 PhapTuyenTrong { get; set; } = new(0, 1);
        public double Day { get; set; }
        public HuongMoCua HuongMo { get; set; }
        public BanLeCua BanLe { get; set; }
        public int Tang { get; set; } = 1;
        public bool TuDong { get; set; }
        /// <summary>Ma do người dùng đặt (không tự đánh số lại).</summary>
        public bool MaNguoiDung { get; set; }
        public string Nguon { get; set; } = "";
        /// <summary>Mô tả vị trí đọc được, vd "trục A, ô 3–4".</summary>
        public string ViTri { get; set; } = "";
        /// <summary>Gian (trục mặt tường, trục đầu gian) phần mềm chọn cho cửa cuốn tự bố trí trước khi người dùng dời; null với các cửa khác.</summary>
        public (string Truc, string TuTruc)? GianGoc { get; set; }
        /// <summary>Cửa thoát hiểm dọc nhà tự bố trí: mặt nhà và số thứ tự lúc đầu, để người dùng dời được; null với các cửa khác.</summary>
        public (string Truc, int Thu)? SoThuTu { get; set; }
        /// <summary>Nhãn giới hạn chịu lửa ghi cạnh cửa trên mặt bằng (vd "EI60"), trống thì không ghi.</summary>
        public string ChiuLua { get; set; } = "";
        /// <summary>Số cánh theo block người dùng chọn; trống thì theo bề rộng.</summary>
        public int? SoCanhBlock { get; set; }
        /// <summary>Số cánh người dùng chọn; trống thì theo bề rộng.</summary>
        public SoCanhCua? SoCanh { get; set; }
        public bool HaiCanh => SoCanhBlock is int s ? s >= 2 : SoCanh is { } sc ? sc == SoCanhCua.HaiCanh : LaHaiCanh(Loai, Rong);
        /// <summary>Vật liệu cánh người dùng chọn; trống thì <see cref="VatLieu"/> là câu mặc định hoặc câu tự ghi.</summary>
        public ChatLieuCua? ChatLieu { get; set; }
        /// <summary>Khoá ổn định của cửa đi tự bố trí, để giữ kiểu người dùng chọn khi đổi kích thước nhà; trống với cửa khai báo, cửa sửa tay.</summary>
        public string Khoa { get; set; } = "";
        /// <summary>Khoá ổn định của mọi cửa, cửa sổ tự bố trí trên tường, để xóa hoặc thay từng cửa; các ô của cụm cửa kính lối vào chung một khoá.</summary>
        public string KhoaRieng { get; set; } = "";
        /// <summary>Số ô kính người dùng chọn cho cửa sổ; trống thì chia ô theo kích thước.</summary>
        public SoOKinh? SoO { get; set; }
        /// <summary>Cửa đi cánh mở quay (chọn được số cánh, vật liệu, chiều mở).</summary>
        public bool MoQuay => LaMoQuay(Loai);
        public static bool LaMoQuay(LoaiCua l) => l is LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem;
        /// <summary>Cửa sổ làm lối vào từ trên cao cho chữa cháy (QCVN 06:2022/BXD, 6.3): dán tam giác đỏ mặt ngoài, biển chữ mặt trong.</summary>
        public bool LaLoiVaoTrenCao => LoiVaoTrenCao.LaVatLieu(VatLieu);
        /// <summary>Cửa buồng thang thoát nạn: phải là cửa ngăn cháy.</summary>
        public bool PhaiChongChay => GanBuongThang;

        public static string TenChatLieu(ChatLieuCua v) => v switch
        {
            ChatLieuCua.NhomKinh => "nhôm kính", ChatLieuCua.KinhCuongLuc => "kính cường lực 12 mm khung nhôm", ChatLieuCua.Thep => "thép sơn tĩnh điện",
            ChatLieuCua.ThepChongChay => "thép chống cháy EI 60", ChatLieuCua.Go => "gỗ công nghiệp", _ => "nhựa lõi thép uPVC",
        };

        public void DatSoCanh(SoCanhCua s)
        {
            if (!MoQuay) return;
            SoCanh = s;
            if (Loai != LoaiCua.CuaThoatHiem) Loai = s == SoCanhCua.HaiCanh ? LoaiCua.CuaDi2Canh : LoaiCua.CuaDi1Canh;
        }

        /// <summary>Viết lại câu vật liệu theo vật liệu đã chọn; chưa chọn thì chỉ sửa số cánh, chiều mở trong câu đang có cho khớp cửa.</summary>
        public void GhiLaiVatLieu()
        {
            if (!MoQuay) return;
            string canh = HaiCanh ? "2 cánh" : "1 cánh", mo = HuongMo == HuongMoCua.RaNgoai ? "mở ra ngoài" : "mở vào trong";
            if (ChatLieu is { } v)
            {
                VatLieu = Loai == LoaiCua.CuaThoatHiem ? $"Cửa {TenChatLieu(v)} thoát hiểm, tay đẩy, {mo}" : $"Cửa đi {TenChatLieu(v)}, {canh} mở quay";
                if (v == ChatLieuCua.ThepChongChay && ChiuLua == "") ChiuLua = QuyTacNhieuTang.ChiuLuaCuaThang;
            }
            else VatLieu = VatLieu.Replace(HaiCanh ? "1 cánh" : "2 cánh", canh).Replace("mở ra ngoài", mo).Replace("mở vào trong", mo);
        }

        /// <summary>Cửa có bậu dưới mặt phẳng cắt thì cắt qua tường (tường ngắt, vẽ nét liền); cao hơn thì vẽ nét đứt.</summary>
        public bool CatTuong(double caoMatPhangCat) => Loai != LoaiCua.CuaTroi && CaoDoBau < caoMatPhangCat;
        public bool LaCuaDi => Loai is LoaiCua.CuaCuon or LoaiCua.CuaTruot or LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem;
        /// <summary>Cửa, cửa sổ thuộc buồng thang thoát nạn: dời theo buồng thang, không dời riêng.</summary>
        public bool GanBuongThang => Nguon.EndsWith("buồng thang)", StringComparison.Ordinal);
        public bool LaCuaXe => Loai is LoaiCua.CuaCuon or LoaiCua.CuaTruot;
        /// <summary>Cửa đi hoặc ô kính thuộc cụm cửa kính lối vào ở mặt tiền.</summary>
        public bool LaLoiVao { get; set; }
        /// <summary>Bề rộng nhỏ nhất của cửa đi mở quay hai cánh; hẹp hơn thì một cánh.</summary>
        public const double RongHaiCanh = 1600;
        /// <summary>Cửa đi mở quay có hai cánh hay không – dùng chung cho mặt bằng, mặt đứng, mặt cắt, thống kê.</summary>
        public static bool LaHaiCanh(LoaiCua loai, double rong) => loai switch
        {
            LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem => rong >= RongHaiCanh,
            LoaiCua.CuaDi1Canh => rong >= 2400,
            _ => false,
        };
        public (double A, double B) KhoangMo => (T - Rong / 2, T + Rong / 2);
    }

    public sealed class PhongDinhVi
    {
        /// <summary>Phòng vệ sinh tính theo số người: số thiết bị phải đặt; null thì số thiết bị theo cỡ phòng.</summary>
        public ThietBiPhongWc? ThietBiWc { get; set; }
        public string Ten { get; set; } = "";
        public int Tang { get; set; } = 1;
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        /// <summary>Diện tích mong muốn, m² (0 nếu phòng tự sinh như hành lang, sảnh chung).</summary>
        public double DienTichMongMuon { get; set; }
        /// <summary>Diện tích thông thuỷ (trừ chiều dày tường), m².</summary>
        public double DienTich { get; set; }
        public bool LaWc { get; set; }
        public bool LaHanhLang { get; set; }
        /// <summary>Phòng mở thẳng ra hành lang, không có vách và cửa phía hành lang.</summary>
        public bool MoRaHanhLang { get; set; }
        public Diem2 Tam => new((X0 + X1) / 2, (Y0 + Y1) / 2);
    }

    public sealed class ThangDinhVi
    {
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public int TangTu { get; set; } = 1;
        public int TangDen { get; set; } = 1;
        /// <summary>Hướng từ ô thang ra hành lang (phía lối vào thang), véc tơ đơn vị.</summary>
        public Diem2 HuongHanhLang { get; set; } = new(1, 0);
    }

    public sealed class RamDinhVi
    {
        /// <summary>Bốn đỉnh ram (mm).</summary>
        public List<Diem2> Bien { get; set; } = new();
        /// <summary>Mũi tên dốc: từ mép ngoài lên cửa.</summary>
        public Diem2 Tu { get; set; }
        public Diem2 Den { get; set; }
        public double DoDoc { get; set; }
        public CuaDinhVi Cua { get; set; } = null!;
    }

    /// <summary>Tam cấp trước cửa chính văn phòng: chiếu nghỉ trước cửa + các bậc đi lên (mặt bằng).</summary>
    public sealed class TamCapDinhVi
    {
        /// <summary>Bốn đỉnh (mm): hai đỉnh đầu nằm trên mặt ngoài tường, hai đỉnh sau ở mép bậc dưới cùng.</summary>
        public List<Diem2> Bien { get; set; } = new();
        /// <summary>Hướng đi lên (từ sân vào cửa).</summary>
        public Diem2 HuongLen { get; set; }
        public int SoBac { get; set; } = 3;
        public double CaoBac { get; set; } = 150;
        public double RongBac { get; set; } = 300;
        /// <summary>Chiều sâu chiếu nghỉ trước cửa (cao độ sàn), mm.</summary>
        public double SauChieuNghi { get; set; } = 1200;
        public CuaDinhVi Cua { get; set; } = null!;
    }

    public sealed class NenDinhVi
    {
        /// <summary>Hộp mặt ngoài bao che (mép ngoài tường bao).</summary>
        public double XMin { get; set; }
        public double YMin { get; set; }
        public double XMax { get; set; }
        public double YMax { get; set; }
        public double RongViaHe { get; set; }
        public double RongRanh { get; set; }
        public double CotNgoaiNha { get; set; }
        public double KheCoGianX { get; set; }
        public double KheCoGianY { get; set; }
        public List<RamDinhVi> Ram { get; set; } = new();
        public List<(Diem2 A, Diem2 B)> KheCoGian { get; set; } = new();
    }

    /// <summary>Ký hiệu mặt cắt trên mặt bằng. CatNgang: đường cắt song song trục Y tại X = ToaDo (mặt cắt ngang nhà); ngược lại song song trục X tại Y = ToaDo.</summary>
    public sealed record MatCatKyHieu(string Ten, bool CatNgang, double ToaDo, int HuongNhin);

    /// <summary>Ký hiệu mặt đứng: nhìn vào mặt nhà nằm trên trục <see cref="Truc"/>.</summary>
    public sealed record MatDungKyHieu(string Ten, string Truc, Diem2 HuongNhin);

    public sealed class NhomCua
    {
        public string Ma { get; set; } = "";
        public LoaiCua Loai { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public double CaoDoBau { get; set; }
        public double Day { get; set; }
        public string VatLieu { get; set; } = "";
        public List<CuaDinhVi> Cua { get; set; } = new();
        public SoOKinh? SoO => Cua.Count > 0 ? Cua[0].SoO : null;
        public bool HaiCanh => Cua.Count > 0 ? Cua[0].HaiCanh : CuaDinhVi.LaHaiCanh(Loai, Rong);
        public int SoLuong => Cua.Count;
    }

    /// <summary>Vùng ốp trang trí trên mặt nhà <see cref="Truc"/>: S0–S1 dọc tường (toạ độ X hoặc Y), Z0–Z1 cao độ.</summary>
    public sealed class OpTrangTriDinhVi
    {
        public string Truc { get; set; } = "";
        public double S0 { get; set; }
        public double S1 { get; set; }
        public double Z0 { get; set; }
        public double Z1 { get; set; }
        public string VatLieu { get; set; } = "";
    }

    /// <summary>Kết quả dựng phần kiến trúc. Bản vẽ, thống kê, xuất IFC/khối lượng sau này đều đọc từ đây.</summary>
    public enum LoaiThietBiVs { XiBet, TieuNam, Lavabo, ChauGiat, PheuThu }

    /// <summary>Thiết bị vệ sinh (mẫu A01): <see cref="Goc"/> là giữa mép sau áp tường, <see cref="Huong"/> chỉ ra phía trước (vào phòng).
    /// Lavabo: Goc là giữa mép bàn đá áp tường, <see cref="Dai"/> chiều dài bàn đá dọc tường. Phễu thu: Goc là tâm.</summary>
    public sealed class ThietBiVsDinhVi
    {
        public LoaiThietBiVs Loai { get; set; }
        public int Tang { get; set; } = 1;
        public Diem2 Goc { get; set; }
        public Diem2 Huong { get; set; } = new(0, 1);
        public double Dai { get; set; }
        public string Phong { get; set; } = "";
    }

    /// <summary>Bàn lễ tân ở sảnh: <see cref="Goc"/> giữa mép phía nhân viên, <see cref="Huong"/> về phía khách.</summary>
    public sealed class BanLeTanDinhVi
    {
        public const double Sau = 700, Cao = 1100, CaoMatLamViec = 750, SauQuayCao = 200;
        public int Tang { get; set; } = 1;
        public Diem2 Goc { get; set; }
        public Diem2 Huong { get; set; } = new(-1, 0);
        public double Dai { get; set; }
        public string Phong { get; set; } = "";
    }

    /// <summary>Vách ngăn compact buồng vệ sinh (đoạn thẳng, dày 12 mm).</summary>
    public sealed class VachVsDinhVi
    {
        public int Tang { get; set; } = 1;
        public Diem2 Dau { get; set; }
        public Diem2 Cuoi { get; set; }
        /// <summary>Vách chắn bên tiểu nam (không phải vách buồng xí).</summary>
        public bool ChanTieu { get; set; }
    }

    /// <summary>Cửa buồng vệ sinh trên vách compact: bản lề tại <see cref="BanLe"/>, cánh đóng nằm theo <see cref="Doc"/>, mở vào phía <see cref="MoVao"/>.</summary>
    public sealed class CuaBuongDinhVi
    {
        public int Tang { get; set; } = 1;
        public Diem2 BanLe { get; set; }
        public Diem2 Doc { get; set; } = new(1, 0);
        public Diem2 MoVao { get; set; } = new(0, 1);
        public double Rong { get; set; } = 600;
    }

    /// <summary>Số thiết bị phải có trong một phòng vệ sinh; <see cref="XUot"/>: hoành độ vách chung nam – nữ (cửa phòng ở phía bên kia).</summary>
    public sealed record ThietBiPhongWc(int Xi, int Tieu, int Voi, double XUot)
    {
        public MauVeSinh Mau { get; init; }
        /// <summary>Khoang rửa tay chung: số lavabo ở bên trái lối vào (phần còn lại ở bên phải).</summary>
        public int VoiTrai { get; init; }
        /// <summary>Khoang rửa tay chung trước hai phòng: chỉ có lavabo.</summary>
        public bool LaKhoangRuaTay => Xi == 0;
        /// <summary>Hộp kỹ thuật (cấp thoát nước) xây trong phòng, hoặc nửa khoảng đệm lõm vào phòng, kể cả vách bao, m²; diện tích phòng không tính phần này.</summary>
        public double DienTichHopKt { get; init; }
    }

    /// <summary>Một khu vệ sinh tính theo số người, giống nhau ở mọi tầng. Hộp lấy theo mặt ngoài vách và trục tường bao.</summary>
    public sealed record KhuVeSinhDinhVi(int Thu, string Truc, double X0, double Y0, double X1, double Y1)
    {
        /// <summary>Khu người dùng thêm: chỉ số trong kienTruc.veSinhTheoNguoi.them; null = khu phần mềm tự chia theo số người chung.</summary>
        public int? Them { get; init; }
    }

    public sealed class MoHinhKienTruc
    {
        /// <summary>Các khu vệ sinh tính theo số người (kienTruc.veSinhTheoNguoi).</summary>
        public List<KhuVeSinhDinhVi> KhuVeSinh { get; set; } = new();
        /// <summary>Thiết bị vệ sinh, vách compact và cửa buồng trong các phòng WC.</summary>
        public List<ThietBiVsDinhVi> ThietBiVs { get; set; } = new();
        public List<VachVsDinhVi> VachVs { get; set; } = new();
        public List<BanLeTanDinhVi> BanLeTan { get; set; } = new();
        public List<CuaBuongDinhVi> CuaBuong { get; set; } = new();
        /// <summary>Trần treo và đèn từng phòng (kienTruc.tran); rỗng = không làm trần.</summary>
        public List<TranDinhVi> Tran { get; set; } = new();
        /// <summary>Đèn khu sản xuất, buồng thang.</summary>
        public List<KhuDenDinhVi> KhuDen { get; set; } = new();
        /// <summary>Mọi bộ đèn của nhà, mã đánh theo tầng: DEN/T1/1, DEN/T1/2…</summary>
        public IEnumerable<BoDen> CacDen()
        {
            var dem = new Dictionary<int, int>();
            string Ma(int tang) => $"DEN/T{tang}/{dem[tang] = (dem.TryGetValue(tang, out int n) ? n : 0) + 1}";
            foreach (var t in Tran)
                if (t.MauDen != null)
                    foreach (var d in t.Den) yield return new BoDen(Ma(t.Tang), t.MauDen, t.Phong.Ten, t.Tang, d.X, d.Y, t.Z, d.RongX, d.RongY, false);
            foreach (var k in KhuDen)
                if (k.MauDen != null)
                    foreach (var d in k.Den) yield return new BoDen(Ma(k.Tang), k.MauDen, k.Ten, k.Tang, d.X, d.Y, d.Z, k.MauDen.Rong, k.MauDen.Dai, d.GanTuong);
        }
        public List<TuongDinhVi> Tuong { get; set; } = new();
        public List<CuaDinhVi> Cua { get; set; } = new();
        public List<PhongDinhVi> Phong { get; set; } = new();
        /// <summary>Các ô thang khối văn phòng (ô 1 ở đầu hành lang phía trong, ô 2 – nếu có – ở đầu hành lang phía lối vào).</summary>
        public List<ThangDinhVi> OThang { get; set; } = new();
        /// <summary>Tam cấp trước cửa chính văn phòng.</summary>
        public List<TamCapDinhVi> TamCap { get; set; } = new();
        /// <summary>Cả cụm cửa kính lối vào coi như một ô cửa lớn (cửa đi, ô kính hai bên, ô kính trên); null = không có.</summary>
        public CuaDinhVi? GopLoiVao()
        {
            var ds = Cua.Where(c => c.LaLoiVao).ToList();
            if (ds.FirstOrDefault(c => c.LaCuaDi) is not { } ch) return null;
            // Lối vào có thể gồm hai bộ cửa cạnh nhau: tim cụm ở giữa các cửa đi.
            double lech = ds.Where(c => c.LaCuaDi).Average(c => (c.Tam - ch.Tam).Nhan(ch.Huong)); var tam = ch.Tam + ch.Huong * lech;
            double nua = ds.Max(c => Math.Abs((c.Tam - tam).Nhan(ch.Huong)) + c.Rong / 2);
            return new CuaDinhVi
            {
                Ma = ch.Ma, Loai = ch.Loai, Rong = 2 * nua, Cao = ds.Max(c => c.CaoDoBau + c.Cao), VatLieu = ch.VatLieu, Tuong = ch.Tuong, T = ch.T + lech, Tam = tam, Huong = ch.Huong,
                PhapTuyenTrong = ch.PhapTuyenTrong, Day = ch.Day, Tang = ch.Tang, TuDong = ch.TuDong, Nguon = ch.Nguon, ViTri = ch.ViTri, LaLoiVao = true,
            };
        }
        /// <summary>Ô thang thứ nhất (giữ cho mã cũ).</summary>
        public ThangDinhVi? Thang => OThang.Count > 0 ? OThang[0] : null;
        /// <summary>Cầu thang đã chia bậc và kiểm tra (mốc 4); thang văn phòng nhiều tầng có một mục cho mỗi đợt tầng, cùng mã.</summary>
        public List<CauThangDinhVi> CauThang { get; set; } = new();
        public NenDinhVi Nen { get; set; } = new();
        public List<MatCatKyHieu> MatCat { get; set; } = new();
        public List<MatDungKyHieu> MatDung { get; set; } = new();
        public List<NhomCua> ThongKeCua { get; set; } = new();
        /// <summary>Hộp khối văn phòng theo trục (null nếu không có).</summary>
        public (double X0, double Y0, double X1, double Y1)? VanPhong { get; set; }
        /// <summary>Phạm vi, lưới trục và cạnh chung với xưởng của khối văn phòng (trong hoặc ngoài xưởng).</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public VungVanPhong? VungVanPhong { get; set; }
        public double HuongBac { get; set; }
        public double CaoMatPhangCat { get; set; } = 1000;
        /// <summary>Mái, máng xối, ống thoát nước, cửa trời, cao độ (mốc 3).</summary>
        public MoHinhMai Mai { get; set; } = new();
        /// <summary>Vùng ốp trang trí trên mặt đứng (mốc 3).</summary>
        public List<OpTrangTriDinhVi> OpTrangTri { get; set; } = new();
        /// <summary>Xưởng nhiều tầng: sàn tầng, dốc xe, buồng thang thoát nạn (null nếu xưởng một tầng).</summary>
        public NhieuTangDinhVi? NhieuTang { get; set; }
        public int SoTangXuong => NhieuTang?.SoTang ?? 1;

        public IEnumerable<TuongDinhVi> TuongTang(int t) => Tuong.Where(w => w.CoTang(t));
        /// <summary>Cửa người dùng đã xóa, giữ vị trí để khung xem chỉ chỗ lấy lại; không vẽ, không thống kê.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public List<CuaDinhVi> CuaDaXoa { get; set; } = new();
        public IEnumerable<CuaDinhVi> CuaTang(int t) => Cua.Where(c => c.Tang == t);
    }
}
