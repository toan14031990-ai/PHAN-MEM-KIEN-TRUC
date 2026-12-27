using System;
using System.Collections.Generic;

namespace NhaXuong.Drawing.TrungGian
{
    // Lớp vẽ trung gian: độc lập với DXF/AutoCAD. Toạ độ và kích thước đều là đơn vị mô hình (mm thật).
    // Bộ ghi DXF hiện tại và bộ ghi AutoCAD API sau này cùng đọc cấu trúc này.

    public readonly record struct Diem(double X, double Y)
    {
        public static Diem operator +(Diem a, Diem b) => new(a.X + b.X, a.Y + b.Y);
        public static Diem operator -(Diem a, Diem b) => new(a.X - b.X, a.Y - b.Y);
        public static Diem operator *(Diem a, double k) => new(a.X * k, a.Y * k);
        public double DoDai => Math.Sqrt(X * X + Y * Y);
        public override string ToString() => $"({X:0.#}, {Y:0.#})";
    }

    public enum CanLe { TraiDuoi, GiuaDuoi, PhaiDuoi, TraiGiua, Giua, PhaiGiua, TraiTren, GiuaTren, PhaiTren }

    /// <summary>Vai trò của chữ, dùng cho bước tự kiểm tra chồng chữ.</summary>
    public enum VaiTroChu { Thuong, DauTruc, KichThuoc, MaCot, Bang, KhungTen, TieuDe }

    public abstract class ThucThe
    {
        public string Lop { get; set; } = "0";
        /// <summary>Nhóm ký hiệu (vd một mốc cao độ, một ghi chú kèm đường dẫn): bước tự kiểm tra bỏ qua va chạm trong cùng nhóm.</summary>
        public string? Nhom { get; set; }
        /// <summary>Thuộc khung giấy / khung tên: bộ xếp tờ hồ sơ bỏ đi và vẽ lại khung tên theo số tờ của bộ.</summary>
        public bool ThuocKhungTen { get; set; }
        /// <summary>Thuộc bảng xếp cạnh hình (ghi chú, ký hiệu).</summary>
        public bool ThuocBang { get; set; }
        /// <summary>Đối tượng mô hình mà nét này thể hiện (cửa, cột, tường, mốc cao độ), để bước nhập lại bản vẽ sửa tay biết sửa vào đâu.</summary>
        public object? DoiTuong { get; set; }
    }

    public sealed class DuongThang : ThucThe
    {
        public Diem Dau { get; set; }
        public Diem Cuoi { get; set; }
        public DuongThang(string lop, Diem dau, Diem cuoi) { Lop = lop; Dau = dau; Cuoi = cuoi; }
    }

    public sealed class DaTuyen : ThucThe
    {
        public List<Diem> Dinh { get; } = new();
        public bool Kin { get; set; }
        public DaTuyen(string lop, IEnumerable<Diem> dinh, bool kin) { Lop = lop; Dinh.AddRange(dinh); Kin = kin; }
    }

    public sealed class DuongTron : ThucThe
    {
        public Diem Tam { get; set; }
        public double BanKinh { get; set; }
        public DuongTron(string lop, Diem tam, double banKinh) { Lop = lop; Tam = tam; BanKinh = banKinh; }
    }

    public sealed class Chu : ThucThe
    {
        public string NoiDung { get; set; } = "";
        public Diem ViTri { get; set; }
        public double ChieuCao { get; set; }
        public double Goc { get; set; }
        public CanLe CanLe { get; set; } = CanLe.TraiDuoi;
        public string KieuChu { get; set; } = "NX_CHU";
        public VaiTroChu VaiTro { get; set; } = VaiTroChu.Thuong;
        /// <summary>Có giá trị: chữ này là thuộc tính (attribute) của một block đã chèn, xem <see cref="ChenKhoi.ThuocTinh"/>.
        /// Bộ ghi CAD ghi vào block và bỏ qua chữ rời; PDF, tự kiểm tra và xem trước vẫn đọc như chữ thường.</summary>
        public string? TenThuocTinh { get; set; }
        /// <summary>Chữ dịch ghi kèm (song ngữ), nằm trên layer riêng của thứ tiếng đó.</summary>
        public bool LaDich { get; set; }
    }

    /// <summary>Kích thước thẳng. Góc 0: đo theo X; 90: đo theo Y. <see cref="ViTriChu"/> là tâm chữ do bộ bố cục tính sẵn.</summary>
    public sealed class KichThuocThang : ThucThe
    {
        public Diem Diem1 { get; set; }
        public Diem Diem2 { get; set; }
        /// <summary>Một điểm bất kỳ nằm trên đường kích thước.</summary>
        public Diem DiemDuongKichThuoc { get; set; }
        public double Goc { get; set; }
        public Diem? ViTriChu { get; set; }
        public string? NoiDungChu { get; set; }
        public string KieuKichThuoc { get; set; } = "NX_KT";
        public double GiaTri => Goc == 0 ? Math.Abs(Diem2.X - Diem1.X) : Math.Abs(Diem2.Y - Diem1.Y);
        public string ChuHienThi => NoiDungChu ?? Math.Round(GiaTri).ToString("0");
    }

    /// <summary>Kiểu tô: đặc; gạch chéo 45° (khoảng cách = TyLeMau); lưới chéo 45°/135°; nét đứng (sóng tôn), nét ngang (mối nối panel),
    /// gạch xây mặt đứng (cao một hàng = TyLeMau, viên dài gấp đôi, so le), vật liệu bị cắt theo bản vẽ mẫu (<see cref="MauVatLieu"/>, TyLeMau = 1 là đúng cỡ mẫu):
    /// bê tông, bê tông lót – đá dăm – vữa, cát, đất.</summary>
    public enum MauToMau { Dac, GachCheo, LuoiCheo, NetDung, NetNgang, GachXay, BeTong, BeTongLot, Cat, Dat }

    /// <summary>Cung tròn, góc tính bằng độ, ngược chiều kim đồng hồ từ GocDau đến GocCuoi.</summary>
    public sealed class CungTron : ThucThe
    {
        public Diem Tam { get; set; }
        public double BanKinh { get; set; }
        public double GocDau { get; set; }
        public double GocCuoi { get; set; }
        public CungTron(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi) { Lop = lop; Tam = tam; BanKinh = banKinh; GocDau = gocDau; GocCuoi = gocCuoi; }
    }

    public sealed class ToMau : ThucThe
    {
        public List<Diem> Bien { get; } = new();
        public MauToMau Mau { get; set; } = MauToMau.Dac;
        /// <summary>Với mẫu nét: khoảng cách giữa các nét, đơn vị mô hình.</summary>
        public double TyLeMau { get; set; } = 1;
        /// <summary>Tường bị cắt đứng trước cửa nhìn thấy phía sau: che lên cửa là đúng, bước tự kiểm tra không báo.</summary>
        public bool TruocCua { get; set; }
        /// <summary>Các mảng trong hình đã được tách rời nhau từ lúc dựng (hình lõm, bất kỳ): bước tự kiểm tra không xét chồng nhau.</summary>
        public bool DaTachRoi { get; set; }
        /// <summary>Màu vật liệu riêng của mảng tô đặc; null = theo màu của layer. Bản đen trắng không dùng màu này.</summary>
        public (byte R, byte G, byte B)? MauRieng { get; set; }
        public ToMau(string lop, IEnumerable<Diem> bien, MauToMau mau) { Lop = lop; Bien.AddRange(bien); Mau = mau; }
    }

    public sealed class ChenKhoi : ThucThe
    {
        public string TenKhoi { get; set; } = "";
        public Diem ViTri { get; set; }
        public double Goc { get; set; }
        public double TyLe { get; set; } = 1;
        /// <summary>Lật theo trục X cục bộ của block (đổi bản lề trái/phải).</summary>
        public bool LatX { get; set; }
        /// <summary>Lật theo trục Y cục bộ của block (đổi phía mở trong/ngoài).</summary>
        public bool LatY { get; set; }
        /// <summary>Chữ thuộc tính của block (tên trục trong block K.H TRUC), toạ độ mô hình; cũng nằm trong danh sách thực thể của tờ.</summary>
        public Chu? ThuocTinh { get; set; }
    }

    /// <summary>Block lấy từ tệp DXF ngoài (thư viện công ty): chèn lồng vào block của mã, phóng theo hai phương.</summary>
    public sealed class NguonKhoiNgoai
    {
        public string TepDxf { get; set; } = "";
        /// <summary>Tên block trong tệp; bỏ trống thì lấy toàn bộ model space.</summary>
        public string? TenKhoi { get; set; }
        public double TyLeX { get; set; } = 1;
        public double TyLeY { get; set; } = 1;
    }

    /// <summary>Định nghĩa block: thực thể theo toạ độ cục bộ, gốc tại điểm chèn.</summary>
    public sealed class KhoiVe
    {
        public string Ten { get; set; } = "";
        public List<ThucThe> ThucThe { get; } = new();
        /// <summary>Định nghĩa thuộc tính của block, toạ độ cục bộ (<see cref="Chu.TenThuocTinh"/> là tên thuộc tính).</summary>
        public Chu? DinhNghiaThuocTinh { get; set; }
        /// <summary>Hộp bao cục bộ, dùng cho tự kiểm tra.</summary>
        public double RongX { get; set; }
        public double CaoY { get; set; }
        /// <summary>Nếu có: nội dung block lấy từ DXF ngoài thay cho <see cref="ThucThe"/>.</summary>
        public NguonKhoiNgoai? NguonNgoai { get; set; }
    }

    public enum LoaiHinhVe { MatBang, MatDung, MatCat }

    /// <summary>Hình thuộc loại nào và cách đổi toạ độ hình về toạ độ công trình. Mặt bằng: (x, y) là toạ độ công trình.
    /// Mặt đứng, mặt cắt: x là khoảng cách theo tay phải người nhìn, y là cao độ.</summary>
    public sealed record ThongTinHinh(LoaiHinhVe Loai, int Tang, Core.QuyTac.Diem2 HuongNhin)
    {
        /// <summary>Hình đứng của một mặt phẳng biết trước (khung ngang, hàng cột): toạ độ mặt phẳng đó theo hướng nhìn.</summary>
        public double? Sau { get; init; }
    }

    /// <summary>Hình có chỗ thật trong công trình, chỉ dùng để trích chi tiết: toạ độ trên tờ = toạ độ hình × <paramref name="TyLe"/> + <paramref name="Doi"/>.</summary>
    /// <param name="Vung">Phạm vi của hình trên tờ; null là cả tờ.</param>
    public sealed record HinhTrenTo(string Ten, ThongTinHinh Hinh, double TyLe, Diem Doi, BoCuc.Hop? Vung);

    /// <summary>Mốc cao độ có mũi tên bên trái mặt đứng, mặt cắt, kèm tên các mốc cùng cao độ.</summary>
    public sealed record MocCaoDo(double Z, IReadOnlyList<string> Ten);

    /// <summary>Một tờ bản vẽ: các thực thể vẽ trong không gian mô hình, khung giấy đã phóng theo tỷ lệ.</summary>
    public sealed class ToBanVe
    {
        public string Ten { get; set; } = "";
        public string KyHieu { get; set; } = "";
        public string KhoGiay { get; set; } = "A1";
        public int TyLe { get; set; } = 100;
        /// <summary>Gốc của tờ giấy (góc dưới trái) trong toạ độ mô hình.</summary>
        public Diem GocGiay { get; set; }
        public double RongGiay { get; set; }
        public double CaoGiay { get; set; }
        /// <summary>null: tờ không phải mặt bằng, mặt đứng, mặt cắt (chi tiết, thống kê…).</summary>
        public ThongTinHinh? Hinh { get; set; }
        /// <summary>Các hình trích chi tiết được của tờ không có <see cref="Hinh"/> (mặt bằng trần, tổng thể, khu vệ sinh, tờ kết cấu).</summary>
        public List<HinhTrenTo> HinhCon { get; } = new();
        /// <summary>Tờ là một mặt bằng theo toạ độ công trình.</summary>
        public void LaMatBang(int tang) => HinhCon.Add(new HinhTrenTo(Ten, new ThongTinHinh(LoaiHinhVe.MatBang, tang, default), 1, new Diem(0, 0), null));
        public List<ThucThe> ThucThe { get; } = new();
        /// <summary>Vùng của từng ký hiệu mặt cắt trên mặt bằng (toạ độ mô hình), để bấm trúng trên khung xem trước.</summary>
        public List<(string Ten, double X0, double Y0, double X1, double Y1)> VungKyHieuCat { get; } = new();
        /// <summary>Chỗ từng cửa, cửa sổ, ô chớp trên mặt đứng, kể cả cửa người dùng đã xóa, để khung xem trước biết bấm trúng cửa nào.</summary>
        public List<(Core.QuyTac.CuaDinhVi Cua, bool DaXoa, double X0, double Y0, double X1, double Y1)> CuaMatDung { get; } = new();
        public Dictionary<string, KhoiVe> Khoi { get; } = new();
        public List<string> GhiChuBoCuc { get; } = new();
        /// <summary>Hình không vừa khổ ở các tỷ lệ ưu tiên, phải dùng tỷ lệ dự phòng nhỏ hơn.</summary>
        public bool QuaKho { get; set; }
        /// <summary>Khung nhìn quá lớn cho một tờ: bộ xếp tờ cần tách sang nhiều tờ.</summary>
        public bool CanTach { get; set; }
        /// <summary>Khung nhìn: hoành độ giấy (mm, theo gốc tờ) nên chọn làm đường cắt khi tách tờ.</summary>
        public List<double> DuongCat { get; } = new();
        /// <summary>Khung nhìn: tung độ giấy nên chọn làm đường cắt khi tách theo chiều đứng.</summary>
        public List<double> DuongCatY { get; } = new();
        /// <summary>Vị trí (mm giấy, theo gốc tờ khi vẽ) của điểm đặt tên hình: giữa, sát trên tên.</summary>
        public Diem? ViTriTieuDe { get; set; }

        /// <summary>Đổi toạ độ trên giấy (mm, gốc góc dưới trái tờ) sang toạ độ mô hình.</summary>
        public Diem TuGiay(double x, double y) => new(GocGiay.X + x * TyLe, GocGiay.Y + y * TyLe);
        public double Giay(double mm) => mm * TyLe;

        /// <summary>Đang vẽ theo "mm trình bày" của khổ nhỏ: 1 mm trình bày = HeSoGiay mm giấy in. Tờ đã xong luôn là 1.</summary>
        public double HeSoGiay { get; set; } = 1;
        /// <summary>Mẫu số tỷ lệ trên giấy in (khác <see cref="TyLe"/> chỉ trong lúc đang vẽ tờ khổ nhỏ).</summary>
        public int TyLeIn => (int)Math.Round(TyLe / HeSoGiay);
        /// <summary>Cỡ chữ kích thước trên giấy in của riêng tờ này (null: theo chuẩn trình bày).</summary>
        public double? CoChuKichThuoc { get; set; }

        /// <summary>Vẽ xong tờ khổ nhỏ: ghi khổ giấy và tỷ lệ theo giấy in thật. Hình trong không gian mô hình không đổi.</summary>
        public void VeGiayThat()
        {
            if (HeSoGiay == 1) return;
            int in_ = TyLeIn; double h = HeSoGiay;
            if (TyLe == 1)
            {
                // Bảng, chữ vẽ thẳng bằng mm giấy: thu chính các thực thể.
                Phong(h); HeSoGiay = 1;
                RongGiay *= h; CaoGiay *= h;
                if (ViTriTieuDe is Diem t) ViTriTieuDe = t * h;
                return;
            }
            RongGiay *= h; CaoGiay *= h; TyLe = in_; HeSoGiay = 1;
            if (ViTriTieuDe is Diem v) ViTriTieuDe = new Diem(v.X * h, v.Y * h);
        }

        /// <summary>Phóng mọi thực thể quanh gốc toạ độ (block giữ nguyên định nghĩa, đổi tỷ lệ chèn; kích thước giữ số đã ghi).</summary>
        private void Phong(double k)
        {
            GocGiay *= k;
            var daPhong = new HashSet<ThucThe>();
            void Doi(ThucThe t)
            {
                if (!daPhong.Add(t)) return;
                switch (t)
                {
                    case DuongThang d: d.Dau *= k; d.Cuoi *= k; break;
                    case DaTuyen p: for (int i = 0; i < p.Dinh.Count; i++) p.Dinh[i] *= k; break;
                    case DuongTron c: c.Tam *= k; c.BanKinh *= k; break;
                    case CungTron a: a.Tam *= k; a.BanKinh *= k; break;
                    case Chu c: c.ViTri *= k; c.ChieuCao *= k; break;
                    case ToMau m: for (int i = 0; i < m.Bien.Count; i++) m.Bien[i] *= k; m.TyLeMau *= k; break;
                    case KichThuocThang kt:
                        kt.NoiDungChu = kt.ChuHienThi;
                        kt.Diem1 *= k; kt.Diem2 *= k; kt.DiemDuongKichThuoc *= k;
                        if (kt.ViTriChu is Diem v) kt.ViTriChu = v * k;
                        break;
                    case ChenKhoi ck: ck.ViTri *= k; ck.TyLe *= k; if (ck.ThuocTinh != null) Doi(ck.ThuocTinh); break;
                    default: throw new NotSupportedException(t.GetType().Name);
                }
            }
            foreach (var t in ThucThe) Doi(t);
        }

        /// <summary>Thêm một thực thể. Dòng chữ dịch do bước ngắt dòng ghi kèm được chuyển sang layer, kiểu chữ, cỡ chữ của thứ tiếng đang dùng.</summary>
        public void Them(ThucThe t)
        {
            if (t is Chu { LaDich: false } c && BoCuc.DoanNgat.Cua(c.NoiDung) is { BanDich: true } d)
            {
                var n = Core.SongNgu.NgonNgu.DangDung;
                c.LaDich = true; c.Lop = BoCuc.ChuDich.Lop(n); c.KieuChu = BoCuc.ChuDich.KieuChu(n); c.ChieuCao *= d.TyLe;
                c.NoiDung = new string(c.NoiDung.ToCharArray()); // cỡ chữ đã thu: chuỗi mới để không bị thu lần nữa khi đo
            }
            ThucThe.Add(t);
        }
    }
}
