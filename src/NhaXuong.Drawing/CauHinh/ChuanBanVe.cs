using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>Chuẩn trình bày bản vẽ, đọc từ chuan_ban_ve.json (nhúng sẵn, có thể thay bằng tệp công ty).</summary>
    public sealed class ChuanBanVe
    {
        public string GhiChu { get; set; } = "";
        public List<LayerChuan> Layer { get; set; } = new();
        public List<KieuNetChuan> KieuNet { get; set; } = new();
        public List<KieuChuChuan> KieuChu { get; set; } = new();
        public CoChu CoChu { get; set; } = new();
        public KieuKichThuocChuan KichThuoc { get; set; } = new();
        public DauTrucChuan DauTruc { get; set; } = new();
        /// <summary>Cách ghi trục và kích thước của mặt bằng kiến trúc theo bản vẽ mẫu xưởng (chỉ phía dưới và bên trái).</summary>
        public MatBangChuan MatBang { get; set; } = new();
        public MatDungChuan MatDung { get; set; } = new();
        public Dictionary<string, double[]> KhoGiay { get; set; } = new();
        public LeGiay Le { get; set; } = new();
        public List<int> TyLeUuTien { get; set; } = new() { 100, 150, 200 };
        public List<int> TyLeDuPhong { get; set; } = new() { 250, 500, 750, 1000 };
        public KhungTenChuan KhungTen { get; set; } = new();
        /// <summary>Cách trình bày riêng cho khổ giấy nhỏ (vd "A3"): cỡ chữ thống nhất và mọi khoảng cách thu theo hệ số. Áp dụng cho mặt bằng, mái, mặt đứng, mặt cắt.</summary>
        public Dictionary<string, KhoGonChuan> KhoGon { get; set; } = new();
        /// <summary>1 mm trong cách trình bày = bao nhiêu mm trên giấy in; khác 1 chỉ khi đã đổi bằng <see cref="ChoKho"/>.</summary>
        [System.Text.Json.Serialization.JsonIgnore] public double HeSoGiay { get; private set; } = 1;

        /// <summary>
        /// Chuẩn dùng khi VẼ tờ khổ <paramref name="kho"/>. Khổ có trong <see cref="KhoGon"/>: trả về bản đổi sang "mm trình bày" (mm giấy / hệ số),
        /// để các khoảng cách viết sẵn trong phần vẽ thu nhỏ đều; vẽ xong tờ được đổi lại về mm giấy thật (<see cref="TrungGian.ToBanVe.VeGiayThat"/>).
        /// </summary>
        public ChuanBanVe ChoKho(string kho)
        {
            if (HeSoGiay != 1 || !KhoGon.TryGetValue(kho, out var g)) return this;
            double h = g.HeSo, chu = g.Chu / h, tieuDe = g.TieuDe / h;
            var c = (ChuanBanVe)MemberwiseClone();
            c.HeSoGiay = h;
            c.KhoGiay = new Dictionary<string, double[]>(KhoGiay) { [kho] = new[] { KhoGiay[kho][0] / h, KhoGiay[kho][1] / h } };
            c.CoChu = new CoChu
            {
                TenBanVe = tieuDe, DauTruc = CoChu.DauTruc / h, TyLe = chu, KichThuoc = chu, MaCot = chu, GhiChu = chu, TieuDeBang = chu, Bang = chu,
                KhungTenLon = chu, KhungTen = chu, MaCua = chu, TenPhong = chu,
            };
            var k = KichThuoc;
            c.KichThuoc = new KieuKichThuocChuan
            {
                Ten = k.Ten, MuiTen = k.MuiTen, MauTenTheoTyLe = k.MauTenTheoTyLe, MauDuong = k.MauDuong, MauChu = k.MauChu,
                CoMuiTen = k.CoMuiTen / h, VuotDuongGong = k.VuotDuongGong / h, DoDaiDuongGong = k.DoDaiDuongGong / h, KhoangCachChu = k.KhoangCachChu / h,
                KhoangCachLop = k.KhoangCachLop / h, KhoangCachDenNha = k.KhoangCachDenNha / h, DuongGongCoDinh = k.DuongGongCoDinh / h,
            };
            c.DauTruc = new DauTrucChuan { BanKinh = DauTruc.BanKinh / h, BanKinhTrong = DauTruc.BanKinhTrong / h, DoanNoi = DauTruc.DoanNoi / h, KhoangCachDenKichThuoc = DauTruc.KhoangCachDenKichThuoc / h };
            var m = MatBang;
            c.MatBang = new MatBangChuan
            {
                KhoangCachDenNha = m.KhoangCachDenNha / h, KhoangCachLop = m.KhoangCachLop / h, KhoangCachDenDauTruc = m.KhoangCachDenDauTruc / h,
                TrucVuotTren = m.TrucVuotTren / h, TrucVuotPhai = m.TrucVuotPhai / h, CoChuTen = chu, CoChuPhu = chu,
                VeViaHe = m.VeViaHe, VeKheNen = m.VeKheNen, VungNhanDang = m.VungNhanDang,
            };
            if (KhungTen.Mau.Count == 0)
            {
                // Chữ tiêu đề giữ đúng cỡ in: ô tên bản vẽ cao thêm cho đủ 3 dòng.
                const double them = 20; var kt = KhungTen;
                double hang = Core.SongNgu.NgonNgu.DangDung == Core.SongNgu.NgonNguDich.Khong ? 7 : 8.2; // song ngữ: mỗi hàng hai dòng chữ
                c.KhungTen = new KhungTenChuan
                {
                    Rong = kt.Rong, Cao = kt.Cao + them + 3 * (hang - 7), CongTy = kt.CongTy, NguoiKy = kt.NguoiKy, Mau = BanVe.ToGiay.MauMacDinh(them, hang),
                    CoChuNhoNhat = kt.CoChuNhoNhat, Kieu = kt.Kieu, RongDung = kt.RongDung, GiaiDoanPhatHanh = kt.GiaiDoanPhatHanh,
                };
            }
            c.Le = new LeGiay { Trai = Le.Trai / h, Phai = Le.Phai / h, Tren = Le.Tren / h, Duoi = Le.Duoi / h };
            c.TyLeUuTien = g.TyLe.Select(t => QuyTyLe(t, h)).ToList();
            c.TyLeDuPhong = g.TyLeDuPhong.Select(t => QuyTyLe(t, h)).ToList();
            return c;
        }

        /// <summary>Cỡ chữ viết sẵn (mm giấy khổ lớn) đổi theo khổ: khổ nhỏ chỉ có hai cỡ, chữ kỹ thuật và chữ tiêu đề.</summary>
        public double Co(double mm) => HeSoGiay == 1 ? mm : mm >= 3.4 ? CoChu.TenBanVe : CoChu.GhiChu;
        /// <summary>Tỷ lệ in 1:<paramref name="tyLe"/> → mẫu số dùng khi vẽ.</summary>
        public int Quy(int tyLe) => QuyTyLe(tyLe, HeSoGiay);

        /// <summary>Bản sao riêng để sửa lề, khung tên mà không ảnh hưởng bản gốc.</summary>
        public ChuanBanVe SaoChep()
        {
            var c = JsonTuyChon.Doc<ChuanBanVe>(JsonTuyChon.Ghi(this));
            c.HeSoGiay = HeSoGiay;
            c.KhungTen.NgoaiVungVe = KhungTen.NgoaiVungVe;
            return c;
        }

        /// <summary>Mẫu số tỷ lệ in → mẫu số dùng khi vẽ; phải là số nguyên để tỷ lệ ghi trên tờ đúng tuyệt đối.</summary>
        public static int QuyTyLe(int tyLe, double heSo)
        {
            double t = tyLe * heSo;
            if (Math.Abs(t - Math.Round(t)) > 1e-6) throw new ArgumentException($"Tỷ lệ 1:{tyLe} không dùng được với khổ giấy này; chọn mẫu số là bội của 5 (100, 125, 150, 200, 250…).");
            return (int)Math.Round(t);
        }

        /// <summary>Thêm layer và kiểu chữ của thứ tiếng ghi kèm (tệp chuẩn công ty không phải khai sẵn; đã khai thì giữ nguyên).</summary>
        public void ThemDich(Core.SongNgu.NgonNguDich n)
        {
            if (n == Core.SongNgu.NgonNguDich.Khong) return;
            string lop = BoCuc.ChuDich.Lop(n), kieu = BoCuc.ChuDich.KieuChu(n);
            if (!Layer.Any(l => string.Equals(l.Ten, lop, StringComparison.OrdinalIgnoreCase)))
                Layer.Add(new LayerChuan
                {
                    Ten = lop, Mau = n switch { Core.SongNgu.NgonNguDich.Trung => 30, Core.SongNgu.NgonNguDich.Anh => 200, _ => 94 }, NetIn = 18,
                    MoTa = "Song ngữ: chữ " + Core.SongNgu.NgonNgu.Ten(n).ToLowerInvariant(),
                });
            if (!KieuChu.Any(k => string.Equals(k.Ten, kieu, StringComparison.OrdinalIgnoreCase)))
                KieuChu.Add(new KieuChuChuan { Ten = kieu, Font = Core.SongNgu.NgonNgu.TepPhong(n), HoPhong = Core.SongNgu.NgonNgu.PhongChu(n), HeSoRong = KieuChu.FirstOrDefault(k => k.Ten == "NX_CHU")?.HeSoRong ?? 0.85 });
        }

        public static ChuanBanVe MacDinh()
        {
            var asm = typeof(ChuanBanVe).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Drawing.CauHinh.chuan_ban_ve.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên chuan_ban_ve.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<ChuanBanVe>(r.ReadToEnd());
        }

        public static ChuanBanVe DocTep(string duongDan) => JsonTuyChon.Doc<ChuanBanVe>(File.ReadAllText(duongDan));

        public (double Rong, double Cao) LayKhoGiay(string kho) =>
            KhoGiay.TryGetValue(kho, out var v) ? (v[0], v[1]) : throw new ArgumentException($"Không có khổ giấy {kho} trong cấu hình.");
    }

    /// <summary>Cách trình bày cho một khổ giấy nhỏ.</summary>
    public sealed class KhoGonChuan
    {
        /// <summary>Hệ số thu mọi khoảng cách, bảng, khung tên so với cách trình bày khổ lớn.</summary>
        public double HeSo { get; set; } = 0.6;
        /// <summary>Chữ kỹ thuật, ghi chú, kích thước, mm trên giấy in.</summary>
        public double Chu { get; set; } = 1.5;
        /// <summary>Chữ tiêu đề (tên bản vẽ), mm trên giấy in.</summary>
        public double TieuDe { get; set; } = 3.5;
        public List<int> TyLe { get; set; } = new() { 100, 150, 200, 250, 270, 300 };
        public List<int> TyLeDuPhong { get; set; } = new() { 400, 500, 750, 1000 };
    }

    public sealed class LayerChuan
    {
        /// <summary>Tên lớp dùng trong mã (logic), ví dụ KT-TRUC.</summary>
        public string Ten { get; set; } = "";
        /// <summary>Tên lớp ghi ra DXF/DWG theo chuẩn công ty (vd "8.DTC-TRUC"). Bỏ trống = dùng <see cref="Ten"/>. Nhiều lớp logic có thể chung một tên xuất.</summary>
        public string TenXuat { get; set; } = "";
        public short Mau { get; set; } = 7; public string KieuNet { get; set; } = "Continuous"; public short NetIn { get; set; } = 25; public string MoTa { get; set; } = "";
        public string TenGhi => string.IsNullOrWhiteSpace(TenXuat) ? Ten : TenXuat;
    }
    public sealed class KieuNetChuan { public string Ten { get; set; } = ""; public string MoTa { get; set; } = ""; public List<double> Doan { get; set; } = new(); }
    public sealed class KieuChuChuan
    {
        public string Ten { get; set; } = ""; public string Font { get; set; } = "arial.ttf"; public double HeSoRong { get; set; } = 1;
        /// <summary>Tên kiểu chữ ghi ra DXF (vd "DTC-UNICODE1"). Bỏ trống = <see cref="Ten"/>.</summary>
        public string TenXuat { get; set; } = "";
        /// <summary>Tên họ phông (vd "Microsoft YaHei"): dùng khi phông nằm trong tệp .ttc nhiều phông, tên tệp không đủ để CAD chọn đúng.</summary>
        public string HoPhong { get; set; } = "";
        public string TenGhi => string.IsNullOrWhiteSpace(TenXuat) ? Ten : TenXuat;
    }

    public sealed class CoChu
    {
        public double TenBanVe { get; set; } = 5;
        public double TyLe { get; set; } = 3.5;
        public double DauTruc { get; set; } = 4;
        public double KichThuoc { get; set; } = 2.5;
        public double MaCot { get; set; } = 2;
        public double GhiChu { get; set; } = 2.5;
        public double TieuDeBang { get; set; } = 3;
        public double Bang { get; set; } = 2.5;
        public double KhungTenLon { get; set; } = 4;
        public double KhungTen { get; set; } = 2.2;
        public double MaCua { get; set; } = 2.5;
        public double TenPhong { get; set; } = 2.5;
    }

    public sealed class KieuKichThuocChuan
    {
        public string Ten { get; set; } = "NX_KT";
        public string MuiTen { get; set; } = "ArchitecturalTick";
        public double CoMuiTen { get; set; } = 1.5;
        public double VuotDuongGong { get; set; } = 1.5;
        public double DoDaiDuongGong { get; set; } = 3;
        public double KhoangCachChu { get; set; } = 0.8;
        public double KhoangCachLop { get; set; } = 8;
        public double KhoangCachDenNha { get; set; } = 12;
        /// <summary>Mẫu tên kiểu kích thước theo tỷ lệ, {0} = mẫu số (vd "DTC-1-{0}"). Bỏ trống = Ten, Ten_200…</summary>
        public string MauTenTheoTyLe { get; set; } = "";
        /// <summary>Màu ACI đường kích thước / đường gióng (0 = theo lớp).</summary>
        public short MauDuong { get; set; }
        /// <summary>Màu ACI chữ kích thước (0 = theo lớp).</summary>
        public short MauChu { get; set; }
        /// <summary>Đường gióng dài cố định (mm giấy) tính từ đường kích thước, 0 = không cố định.</summary>
        public double DuongGongCoDinh { get; set; }
    }

    public sealed class DauTrucChuan { public double BanKinh { get; set; } = 4.5; public double KhoangCachDenKichThuoc { get; set; } = 4;
        /// <summary>Vòng tròn thứ hai bên trong (0: chỉ một vòng).</summary>
        public double BanKinhTrong { get; set; } = 3.012;
        /// <summary>Đoạn nối từ mép vòng ngoài về phía nhà.</summary>
        public double DoanNoi { get; set; } = 1.27; }

    /// <summary>Mặt đứng, mặt cắt, mặt bằng mái theo bản vẽ mẫu: mái canopy trên cửa cuốn và thang thép lên mái, kích thước mm thật.</summary>
    public sealed class MatDungChuan
    {
        public bool Canopy { get; set; } = true;
        public double CanopyVuon { get; set; } = 2000;
        public double CanopyCao { get; set; } = 650;
        /// <summary>Từ đỉnh cửa đến đáy canopy.</summary>
        public double CanopyCachCua { get; set; } = 500;
        /// <summary>Canopy dài hơn cửa về mỗi bên.</summary>
        public double CanopyVuotCua { get; set; } = 1400;
        /// <summary>Mái đón ở cửa kính lối vào: vươn ra, dài hơn cụm cửa về mỗi bên.</summary>
        public double CanopyLoiVaoVuon { get; set; } = 3500;
        public double CanopyLoiVaoVuot { get; set; } = 2600;
        public double VuotCua(bool loiVao) => loiVao ? CanopyLoiVaoVuot : CanopyVuotCua;
        public bool ThangLenMai { get; set; } = true;
        public double ThangRong { get; set; } = 750;
        public string GhiChuTrat { get; set; } = "";
    }

    /// <summary>Khoảng cách tính bằng mm giấy, đo từ bản vẽ mẫu xưởng 78 × 33 m (tỷ lệ 1:270).</summary>
    public sealed class MatBangChuan
    {
        /// <summary>Từ mép ngoài tường đến chuỗi kích thước chi tiết.</summary>
        public double KhoangCachDenNha { get; set; } = 19.35;
        public double KhoangCachLop { get; set; } = 5.87;
        /// <summary>Từ đường kích thước tổng đến mép vòng đầu trục.</summary>
        public double KhoangCachDenDauTruc { get; set; } = 2;
        /// <summary>Đường trục kéo quá mép tường ở hai phía không có đầu trục.</summary>
        public double TrucVuotTren { get; set; } = 3.3;
        public double TrucVuotPhai { get; set; } = 11;
        /// <summary>Cỡ chữ "THANG BỘ", "RAM DỐC"… và cỡ chữ tên tầng, diện tích.</summary>
        public double CoChuTen { get; set; } = 2.0;
        public double CoChuPhu { get; set; } = 1.8;
        /// <summary>Mẫu không vẽ vỉa hè, rãnh và lưới khe co giãn nền trên mặt bằng kiến trúc; bật lại tại đây khi cần.</summary>
        public bool VeViaHe { get; set; }
        public bool VeKheNen { get; set; }
        /// <summary>Vùng (đường bao khép kín) để phần mềm PCCC nhận dạng: loại vùng → tên lớp; để trống thì không vẽ vùng đó.</summary>
        public Dictionary<string, string> VungNhanDang { get; set; } = new();
    }
    public sealed class LeGiay { public double Trai { get; set; } = 25; public double Phai { get; set; } = 5; public double Tren { get; set; } = 5; public double Duoi { get; set; } = 5; }

    public sealed class KhungTenChuan
    {
        public double Rong { get; set; } = 185;
        public double Cao { get; set; } = 60;
        public ThongTinCongTy CongTy { get; set; } = new();
        public NguoiKy NguoiKy { get; set; } = new();
        /// <summary>Mẫu khung tên của công ty: danh sách ô (toạ độ mm trong khung tên, gốc góc dưới trái). Bỏ trống thì dùng mẫu TCVN 5571 mặc định.</summary>
        public List<OKhungTen> Mau { get; set; } = new();
        /// <summary>Cỡ chữ nhỏ nhất cho phép trên giấy in (mm), dùng cho bước tự kiểm tra hồ sơ.</summary>
        public double CoChuNhoNhat { get; set; } = 1.8;
        /// <summary>Kiểu khung tên trong bộ hồ sơ: "Ngang" (ô góc dưới phải, Rong × Cao) hoặc "Dung" (cột đứng suốt chiều cao bên phải tờ, rộng RongDung).</summary>
        public string Kieu { get; set; } = "Ngang";
        /// <summary>Bề rộng cột khung tên đứng (mm giấy) theo khổ; khổ không có thì lấy "*".</summary>
        public Dictionary<string, double> RongDung { get; set; } = new() { ["*"] = 70 };
        /// <summary>Danh mục giai đoạn phát hành ghi trong khung tên đứng (ô đánh dấu theo giai đoạn của hồ sơ).</summary>
        public List<string> GiaiDoanPhatHanh { get; set; } = new() { "THIẾT KẾ CƠ SỞ", "THIẾT KẾ KỸ THUẬT", "THIẾT KẾ BẢN VẼ THI CÔNG" };
        /// <summary>Khung tên đứng nằm hẳn trong lề phải của tờ (bộ hồ sơ tự vẽ): vùng vẽ dùng được hết chiều cao, không phải tránh ô góc dưới phải.</summary>
        [System.Text.Json.Serialization.JsonIgnore] public bool NgoaiVungVe { get; set; }
        public bool LaDung => string.Equals(Kieu, "Dung", StringComparison.OrdinalIgnoreCase);
        public double LayRongDung(string kho) => RongDung.TryGetValue(kho, out var r) ? r : RongDung.TryGetValue("*", out var m) ? m : 70;
    }

    /// <summary>Một ô của mẫu khung tên.
    /// Kiểu: "NhanTrai" (nhãn bên trái, giá trị tiếp sau), "NhanTren" (nhãn nhỏ phía trên, giá trị căn giữa phía dưới),
    /// "Giua" (chỉ giá trị, căn giữa, tự xuống dòng), "CongTy" (tên + địa chỉ công ty), "Ky" (ô ký, chỉ kẻ khung).
    /// Trường: CongTy, ChuDauTu, CongTrinh, HangMuc, GiaiDoan, TenBanVe, TyLe, Ngay, KyHieu, SoTo, ChuNhiem, ChuTri, ThietKe, Ve, KiemTra; bỏ trống = chỉ ghi nhãn.</summary>
    public sealed class OKhungTen
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Rong { get; set; }
        public double Cao { get; set; }
        public string Kieu { get; set; } = "NhanTrai";
        public string Nhan { get; set; } = "";
        public string Truong { get; set; } = "";
        /// <summary>Cỡ chữ giá trị (mm giấy).</summary>
        public double CoChu { get; set; } = 2.5;
        /// <summary>Kiểu NhanTrai: bề rộng phần nhãn (mm).</summary>
        public double RongNhan { get; set; } = 28;
        public bool Dam { get; set; } = true;
        /// <summary>Không kẻ khung ô (ô chỉ để ghi chữ).</summary>
        public bool KhongKe { get; set; }
    }

    /// <summary>Đơn vị thiết kế trong khung tên và bìa. Mặc định là logo NT và số điện thoại; tệp chuẩn của công ty có <see cref="Ten"/> thì ghi tên đó, không vẽ logo NT.</summary>
    public sealed class ThongTinCongTy
    {
        public string Ten { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string ChungChi { get; set; } = "";
        /// <summary>"NT" = vẽ logo NT khi không khai tên đơn vị; trống = không vẽ.</summary>
        public string Logo { get; set; } = "";
        public string DienThoai { get; set; } = "";
        [System.Text.Json.Serialization.JsonIgnore] public bool VeLogoNt => Logo == "NT" && string.IsNullOrWhiteSpace(Ten);
        [System.Text.Json.Serialization.JsonIgnore] public string DongDienThoai => string.IsNullOrWhiteSpace(DienThoai) ? "" : "SĐT: " + DienThoai;
    }
    public sealed class NguoiKy { public string ChuNhiem { get; set; } = ""; public string ChuTri { get; set; } = ""; public string ThietKe { get; set; } = ""; public string Ve { get; set; } = ""; public string KiemTra { get; set; } = ""; }
}
