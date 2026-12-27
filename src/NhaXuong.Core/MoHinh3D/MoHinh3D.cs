using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.MoHinh3D
{
    /// <summary>Điểm / véc tơ trong không gian, mm. Gốc tại giao trục 1-A, X dọc nhà, Y ngang nhà, Z cao độ so với ±0.000.</summary>
    public readonly record struct Diem3(double X, double Y, double Z)
    {
        public static Diem3 operator +(Diem3 a, Diem3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Diem3 operator -(Diem3 a, Diem3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Diem3 operator *(Diem3 a, double k) => new(a.X * k, a.Y * k, a.Z * k);
        public static Diem3 operator -(Diem3 a) => new(-a.X, -a.Y, -a.Z);
        public double DoDai => Math.Sqrt(X * X + Y * Y + Z * Z);
        public Diem3 DonVi => DoDai < 1e-12 ? this : this * (1 / DoDai);
        public double Nhan(Diem3 o) => X * o.X + Y * o.Y + Z * o.Z;
        /// <summary>Tích có hướng this × o.</summary>
        public Diem3 Cheo(Diem3 o) => new(Y * o.Z - Z * o.Y, Z * o.X - X * o.Z, X * o.Y - Y * o.X);
        public static readonly Diem3 TrucX = new(1, 0, 0), TrucY = new(0, 1, 0), TrucZ = new(0, 0, 1);
        public override string ToString() => $"({X:0}, {Y:0}, {Z:0})";
    }

    /// <summary>Nhóm phần tử: quyết định lớp IFC (IfcColumn, IfcBeam, IfcMember…) và category Revit.</summary>
    public enum NhomPhanTu
    {
        Cot, CotHoi, CotVanPhong,
        Keo, DamCauTruc, DamVanPhong, GiangMong,
        /// <summary>Chặn cuối ray cầu trục (khối thép trên cánh dầm cầu trục ở hai đầu đường chạy).</summary>
        ChanCuoiRay,
        XaGoMai, XaGoTuong, ThanhChongXaGo, GiangMai, GiangCot, ThanhChong,
        TuongXay, TuongTam, VachNgan,
        NenXuong, SanVanPhong, MaiTon,
        Mong, Coc,
        CuaDi, CuaSo,
        /// <summary>Xưởng nhiều tầng: dầm sàn (chính + phụ), bản sàn tầng; dốc xe BTCT: bản dốc, dầm, cột.</summary>
        DamSanXuong, SanXuong, BanDocXe, DamDocXe, CotDocXe,
        /// <summary>Nóc gió: khung I (trụ, kèo nóc, đoạn treo), xà gồ, tôn (mái nóc, diềm, chân, bịt đầu).</summary>
        KhungNocGio, XaGoNocGio, TonNocGio,
        /// <summary>Trần treo từng phòng, bộ đèn.</summary>
        Tran, Den,
    }

    /// <summary>Lưới trục: trục ngang (1, 2…) là đường X = ToaDo chạy theo Y từ Tu đến Den; trục dọc (A, B…) là đường Y = ToaDo chạy theo X.</summary>
    public sealed class Truc3D
    {
        public string Ten { get; set; } = "";
        /// <summary>true: trục ngang 1, 2… (song song trục Y, đặt tại X = ToaDo).</summary>
        public bool Ngang { get; set; }
        public double ToaDo { get; set; }
        public double Tu { get; set; }
        public double Den { get; set; }
        public bool LaTrucPhu { get; set; }
        public Diem3 DiemDau => Ngang ? new Diem3(ToaDo, Tu, 0) : new Diem3(Tu, ToaDo, 0);
        public Diem3 DiemCuoi => Ngang ? new Diem3(ToaDo, Den, 0) : new Diem3(Den, ToaDo, 0);
    }

    /// <summary>Cao độ (Level / IfcBuildingStorey).</summary>
    public sealed class CaoDo3D
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public double Z { get; set; }
    }

    public abstract class PhanTu3D
    {
        /// <summary>Mã duy nhất trong mô hình, ổn định giữa các lần xuất (sinh GlobalId IFC, khoá cập nhật Revit).</summary>
        public string Ma { get; set; } = "";
        /// <summary>Tên đọc được: "Cột C1 2-A", "Kèo K-A-B-1 (K-2)".</summary>
        public string Ten { get; set; } = "";
        /// <summary>Ký hiệu trên bản vẽ (C1, K-A-B-1, M1, D1…).</summary>
        public string KyHieu { get; set; } = "";
        public NhomPhanTu Nhom { get; set; }
        /// <summary>Mã cao độ chứa phần tử (<see cref="CaoDo3D.Ma"/>).</summary>
        public string Tang { get; set; } = "";
        public string VatLieu { get; set; } = "";
        public string ViTri { get; set; } = "";
        /// <summary>Thuộc tính thêm (ghi vào Pset IFC / tham số Revit).</summary>
        public Dictionary<string, string> ThuocTinh { get; set; } = new();
        public bool ChiuLuc { get; set; } = true;
        public bool BenNgoai { get; set; }
    }

    /// <summary>Cấu kiện thanh: cột, dầm, kèo, xà gồ, giằng. Dau/Cuoi nằm trên đường TRỌNG TÂM tiết diện (dầm có mặt trên tại ZTren đã hạ H/2).
    /// <see cref="HuongCao"/>: véc tơ đơn vị theo chiều cao tiết diện H (trục y của profile IFC), vuông góc trục thanh.
    /// Thanh vát (nách khung): tiết diện đầu khác cuối; <see cref="LechDau"/>/<see cref="LechCuoi"/> là khoảng dời trọng tâm tiết diện
    /// ngược chiều HuongCao so với đường Dau–Cuoi (để mặt trên nách phẳng với mặt trên kèo).</summary>
    public sealed class Thanh3D : PhanTu3D
    {
        public Diem3 Dau { get; set; }
        public Diem3 Cuoi { get; set; }
        public TietDienKc TdDau { get; set; } = new();
        public TietDienKc TdCuoi { get; set; } = new();
        public Diem3 HuongCao { get; set; } = Diem3.TrucZ;
        public double LechDau { get; set; }
        public double LechCuoi { get; set; }
        public bool Vat => Math.Abs(TdDau.H - TdCuoi.H) > 0.5 || Math.Abs(TdDau.B - TdCuoi.B) > 0.5;
        public double ChieuDai => (Cuoi - Dau).DoDai;
        public Diem3 Huong => (Cuoi - Dau).DonVi;
        /// <summary>Cột (đứng): chiều cao tiết diện H theo phương X (true, vd cột hồi) hay Y (false).</summary>
        public bool HTheoX => Math.Abs(HuongCao.X) > Math.Abs(HuongCao.Y);
        /// <summary>Thể tích gần đúng (tiết diện trung bình), m³.</summary>
        public double TheTich => (TdDau.A + TdCuoi.A) / 2 * ChieuDai / 1e9;
        public double KhoiLuong => TheTich * (TdDau.VatLieu == VatLieuKc.Thep ? 7850 : 2500);
    }

    /// <summary>Lỗ mở trong tường theo toạ độ dọc tim S (mm từ đầu tường) và cao độ tuyệt đối Z.</summary>
    public sealed class Lo3D
    {
        public double S0 { get; set; }
        public double S1 { get; set; }
        public double Z0 { get; set; }
        public double Z1 { get; set; }
        /// <summary>Mã phần tử cửa lấp lỗ (rỗng nếu lỗ trống).</summary>
        public string MaCua { get; set; } = "";
    }

    /// <summary>Tường thẳng: tim Dau–Cuoi (mặt bằng), chiều dày, chân ZChan, đường đỉnh (S, Z) dọc tim (≥ 2 điểm, S tăng dần từ 0 đến chiều dài).
    /// Phần xây và phần tấm phía trên là hai đối tượng riêng (mép ngoài phẳng nên tim khác nhau).</summary>
    public sealed class Tuong3D : PhanTu3D
    {
        public Diem2 Dau { get; set; }
        public Diem2 Cuoi { get; set; }
        public double Day { get; set; }
        public double ZChan { get; set; }
        public List<(double S, double Z)> Dinh { get; set; } = new();
        /// <summary>Pháp tuyến phía trong nhà / phòng.</summary>
        public Diem2 PhapTuyenTrong { get; set; }
        public LoaiTuong LoaiTuong { get; set; }
        public string Truc { get; set; } = "";
        /// <summary>Mã tường gốc trong mô hình kiến trúc (TB-A-1…), chung cho phần xây và phần tấm.</summary>
        public string MaGoc { get; set; } = "";
        public List<Lo3D> Lo { get; set; } = new();
        public double ChieuDai => (Cuoi - Dau).DoDai;
        public Diem2 Huong => (Cuoi - Dau).DonVi;
        public double ZDinhMax => Dinh.Max(d => d.Z);
        public double ZDinhMin => Dinh.Min(d => d.Z);
        /// <summary>Cao độ đỉnh tại S (nội suy tuyến tính).</summary>
        public double ZDinh(double s)
        {
            if (s <= Dinh[0].S) return Dinh[0].Z;
            for (int i = 0; i + 1 < Dinh.Count; i++)
                if (s <= Dinh[i + 1].S) return Dinh[i].Z + (Dinh[i + 1].Z - Dinh[i].Z) * (s - Dinh[i].S) / Math.Max(1e-9, Dinh[i + 1].S - Dinh[i].S);
            return Dinh[Dinh.Count - 1].Z;
        }
        public bool Phang => Dinh.All(d => Math.Abs(d.Z - Dinh[0].Z) < 0.5);
    }

    /// <summary>Sàn / nền: đa giác mặt bằng (ngược chiều kim đồng hồ), cao độ mặt trên, chiều dày (xuống dưới), lỗ (đa giác).</summary>
    public sealed class San3D : PhanTu3D
    {
        public List<Diem2> Bien { get; set; } = new();
        public double ZMat { get; set; }
        public double Day { get; set; }
        public List<List<Diem2>> Lo { get; set; } = new();
    }

    /// <summary>Một mặt mái phẳng: hình chữ nhật mặt bằng X0–X1 × Y0–Y1; cao độ MẶT TRÊN (mặt tôn) tại Y0 là Z0, tại Y1 là Z1;
    /// chiều dày Day đo theo phương đứng. Các mặt cùng thuộc một mái (IfcRoof / Roof Revit).</summary>
    public sealed class MatMai3D : PhanTu3D
    {
        public double X0 { get; set; }
        public double X1 { get; set; }
        public double Y0 { get; set; }
        public double Y1 { get; set; }
        public double Z0 { get; set; }
        public double Z1 { get; set; }
        public double Day { get; set; }
        /// <summary>Họng nóc gió khoét ở mép nóc của mặt mái (mặt bằng, tuyệt đối).</summary>
        public List<(double X0, double X1, double Y0, double Y1)> Hong { get; set; } = new();
        /// <summary>Phần mái đặc còn lại sau khi khoét họng, chia thành các chữ nhật; phần đầu là dải chạy suốt chiều dài mái.</summary>
        public List<(double X0, double X1, double Y0, double Y1)> PhanDac()
        {
            if (Hong.Count == 0) return new() { (X0, X1, Y0, Y1) };
            double a = Y0, b = Y1;
            foreach (var h in Hong) if (h.Y0 <= Y0 + 1) a = Math.Max(a, h.Y1); else b = Math.Min(b, h.Y0);
            var kq = new List<(double, double, double, double)> { (X0, X1, a, b) };
            foreach (var nhom in Hong.GroupBy(h => h.Y0 <= Y0 + 1))
            {
                double x = X0;
                foreach (var h in nhom.OrderBy(h => h.X0))
                {
                    if (h.X0 - x > 1) kq.Add((x, h.X0, h.Y0, h.Y1));
                    x = Math.Max(x, h.X1);
                }
                if (X1 - x > 1) kq.Add((x, X1, nhom.First().Y0, nhom.First().Y1));
            }
            return kq;
        }
        /// <summary>Độ dốc mặt mái, %.</summary>
        public double DoDoc => Math.Abs(Z1 - Z0) / Math.Max(1e-9, Y1 - Y0) * 100;
        public double ZTai(double y) => Z0 + (Z1 - Z0) * (y - Y0) / (Y1 - Y0);
    }

    /// <summary>Cổ móng (hộp đứng) trên đế móng, tâm tuyệt đối X, Y.</summary>
    public sealed record CoMong3D(double X, double Y, double Bx, double By, double ZDuoi, double ZTren);

    /// <summary>Móng đơn / đài cọc / móng băng: đế hộp tâm (X, Y), kích thước Bx (theo X) × By (theo Y) × H, đáy tại ZDay;
    /// cổ móng (mỗi cột một cổ); sườn móng băng chạy theo X.</summary>
    public sealed class Mong3D : PhanTu3D
    {
        public LoaiMongDinhVi Loai { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Bx { get; set; }
        public double By { get; set; }
        public double H { get; set; }
        public double ZDay { get; set; }
        public bool Xoay { get; set; }
        public List<CoMong3D> CoMong { get; set; } = new();
        public double SuonB { get; set; }
        public double SuonH { get; set; }
        /// <summary>Mã các cọc thuộc đài (phần tử <see cref="Coc3D"/>).</summary>
        public List<string> MaCoc { get; set; } = new();
        public double TheTich => Bx * By * H / 1e9 + CoMong.Sum(c => c.Bx * c.By * (c.ZTren - c.ZDuoi)) / 1e9 + (SuonB > 0 ? SuonB * SuonH * Bx / 1e9 : 0);
    }

    /// <summary>Cọc vuông cạnh Canh hoặc cọc tròn ly tâm đường kính Canh; đầu cọc ZDinh, mũi ZMui.</summary>
    public sealed class Coc3D : PhanTu3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Canh { get; set; }
        public bool Tron { get; set; }
        /// <summary>Chiều dày thành cọc ly tâm, mm.</summary>
        public double DayThanh => Tron ? QuyTac.CocLyTam.Chon(Canh).Day : 0;
        public string CoCoc => Tron ? $"D{Canh:0}" : $"{Canh:0}x{Canh:0}";
        public double DienTich => Tron ? QuyTac.CocLyTam.DienTich(Canh) : Canh * Canh;
        public double ZDinh { get; set; }
        public double ZMui { get; set; }
        public string MaDai { get; set; } = "";
    }

    /// <summary>Bộ đèn: khối RongX × RongY (tròn: đường kính RongX), đỉnh thân đèn tại ZTren, cao <see cref="Cao"/> xuống dưới.</summary>
    public sealed class Den3D : PhanTu3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double ZTren { get; set; }
        public double Cao { get; set; }
        public double RongX { get; set; }
        public double RongY { get; set; }
        public bool Tron { get; set; }
    }

    /// <summary>Cửa đi / cửa sổ trong tường chủ <see cref="MaTuong"/> (phần tường chứa bậu cửa).</summary>
    public sealed class Cua3D : PhanTu3D
    {
        public LoaiCua LoaiCua { get; set; }
        public string MaTuong { get; set; } = "";
        /// <summary>Tâm cửa trên tim tường chủ (mặt bằng).</summary>
        public Diem2 Tam { get; set; }
        public Diem2 HuongTuong { get; set; } = new(1, 0);
        public Diem2 PhapTuyenTrong { get; set; } = new(0, 1);
        public double Rong { get; set; }
        public double Cao { get; set; }
        /// <summary>Cao độ tuyệt đối bậu cửa (mm).</summary>
        public double ZBau { get; set; }
        public double DayTuong { get; set; }
        public int TangSo { get; set; } = 1;
        /// <summary>Số cánh và phía bản lề như trên mặt bằng, mặt đứng (phía bản lề kể theo <see cref="HuongTuong"/>).</summary>
        public bool HaiCanh { get; set; }
        public BanLeCua BanLe { get; set; }
        public HuongMoCua HuongMo { get; set; }
        /// <summary>Số ô kính chia đều theo bề ngang; 0 = chia theo kích thước cửa.</summary>
        public int SoO { get; set; }
        /// <summary>Đứng ngoài nhà nhìn vào, bản lề ở bên trái.</summary>
        public bool BanLeBenTrai
        {
            get
            {
                var y = PhapTuyenTrong; // tay phải của người nhìn vào là (y.Y, −y.X)
                return (BanLe == BanLeCua.Trai) == (y.Y * HuongTuong.X - y.X * HuongTuong.Y > 0);
            }
        }
        public bool LaCuaDi => Nhom == NhomPhanTu.CuaDi;
    }

    /// <summary>Mô hình 3D trung lập dựng từ mô hình đã dựng (<see cref="MoHinhDaDung"/>): đầu vào chung của bộ ghi IFC và add-in Revit,
    /// nên mọi phần tử (cùng <see cref="PhanTu3D.Ma"/>) trùng nhau giữa hai đầu ra và trùng bản vẽ.</summary>
    public sealed class MoHinh3D
    {
        public string TenCongTrinh { get; set; } = "";
        public string HangMuc { get; set; } = "";
        /// <summary>Nhà văn phòng đứng riêng: tên nền, tên nhà không ghi "xưởng".</summary>
        public bool LaNhaVanPhong { get; set; }
        public string DiaDiem { get; set; } = "";
        public string ChuDauTu { get; set; } = "";
        public string MaHoSo { get; set; } = "";
        /// <summary>Cao độ tuyệt đối của ±0.000 (m), từ thongTin.cotNen.</summary>
        public double CotNen { get; set; }
        public VatLieuKc VatLieuKhung { get; set; }
        public bool TietDienDaTinh { get; set; }
        public string NguonTietDien { get; set; } = "";
        public List<Truc3D> Truc { get; set; } = new();
        public List<CaoDo3D> CaoDo { get; set; } = new();
        public List<PhanTu3D> PhanTu { get; set; } = new();
        /// <summary>Phần mô hình chưa xuất sang 3D (ghi vào báo cáo).</summary>
        public List<string> ChuaXuat { get; set; } = new();

        public IEnumerable<T> Loai<T>() where T : PhanTu3D => PhanTu.OfType<T>();
        public IEnumerable<PhanTu3D> TheoNhom(NhomPhanTu n) => PhanTu.Where(p => p.Nhom == n);
        public PhanTu3D? Tim(string ma) => PhanTu.FirstOrDefault(p => p.Ma == ma);
        public CaoDo3D? TimCaoDo(string ma) => CaoDo.FirstOrDefault(c => c.Ma == ma);
    }
}
