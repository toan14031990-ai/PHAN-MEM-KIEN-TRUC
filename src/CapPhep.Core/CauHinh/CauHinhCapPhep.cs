using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CapPhep.Core.CauHinh
{
    /// <summary>Một bậc ngưỡng: giá trị &gt; Tu (hoặc ≥ khi BaoGom) thì lấy Cap. Tu = null là bậc còn lại. Tu = "H*" là chiều cao giới hạn.</summary>
    public sealed class BacNguong
    {
        [JsonPropertyName("cap")] public string Cap { get; set; } = "";
        [JsonPropertyName("tu")] public JsonElement Tu { get; set; }
        [JsonPropertyName("baoGom")] public bool BaoGom { get; set; }
    }

    public sealed class TieuChiKetCau
    {
        [JsonPropertyName("truong")] public string Truong { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("ghiChu")] public string? GhiChu { get; set; }
        [JsonPropertyName("boQuaKhiBang0")] public bool BoQuaKhiBang0 { get; set; }
        [JsonPropertyName("bac")] public List<BacNguong> Bac { get; set; } = new List<BacNguong>();
    }

    public sealed class MucPhuLucII
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("canCu")] public string CanCu { get; set; } = "";
        [JsonPropertyName("tieuChi")] public List<TieuChiKetCau> TieuChi { get; set; } = new List<TieuChiKetCau>();
    }

    public sealed class MucPhuLucI
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("donVi")] public string? DonVi { get; set; }
        [JsonPropertyName("canCu")] public string CanCu { get; set; } = "";
        [JsonPropertyName("capCoDinh")] public string? CapCoDinh { get; set; }
        [JsonPropertyName("bac")] public List<BacNguong> Bac { get; set; } = new List<BacNguong>();
    }

    public sealed class CauHinhCapCongTrinh
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("phuLucII")] public List<MucPhuLucII> PhuLucII { get; set; } = new List<MucPhuLucII>();
        [JsonPropertyName("phuLucI")] public List<MucPhuLucI> PhuLucI { get; set; } = new List<MucPhuLucI>();
    }

    public sealed class LoaiCongTrinhCauHinh
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("ketCau")] public string KetCau { get; set; } = "2.1";
        [JsonPropertyName("phuLucIV")] public string? PhuLucIV { get; set; }
        [JsonPropertyName("pccc")] public string? Pccc { get; set; }
        [JsonPropertyName("nhomF")] public string? NhomF { get; set; }
        [JsonPropertyName("phanHangChayNo")] public bool PhanHangChayNo { get; set; }
    }

    public sealed class DanhSachLoai
    {
        [JsonPropertyName("loai")] public List<LoaiCongTrinhCauHinh> Loai { get; set; } = new List<LoaiCongTrinhCauHinh>();
    }

    public sealed class NganhCauHinh
    {
        [JsonPropertyName("vsic")] public List<string> Vsic { get; set; } = new List<string>();
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("phuLucIII")] public string? PhuLucIII { get; set; }
        [JsonPropertyName("phuLucIV")] public string? PhuLucIV { get; set; }
        [JsonPropertyName("khoanDTC")] public string KhoanDTC { get; set; } = "K4";
        [JsonPropertyName("hangGoiY")] public string? HangGoiY { get; set; }
        [JsonPropertyName("lyDoHang")] public string? LyDoHang { get; set; }
        /// <summary>Các khu vực thường gặp của ngành (gợi ý tạo gian phòng).</summary>
        [JsonPropertyName("gianPhongMau")] public List<GianPhongMau>? GianPhongMau { get; set; }
    }

    public sealed class GianPhongMau
    {
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("hang")] public string Hang { get; set; } = "";
        [JsonPropertyName("ghiChu")] public string GhiChu { get; set; } = "";
    }

    public sealed class VatLieuChay
    {
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        /// <summary>Nhiệt trị thấp (MJ/kg).</summary>
        [JsonPropertyName("nhietTri")] public double NhietTri { get; set; }
        public override string ToString() => $"{Ten} ({NhietTri:0.#} MJ/kg)";
    }

    public sealed class CauHinhTaiTrongChay
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("dienTichToiThieu")] public double DienTichToiThieu { get; set; } = 10;
        [JsonPropertyName("vatLieu")] public List<VatLieuChay> VatLieu { get; set; } = new List<VatLieuChay>();

        /// <summary>q = Σ(G × Q) / max(S, S min) (MJ/m²).</summary>
        public double Tinh(IEnumerable<(double khoiLuong, double nhietTri)> ds, double dienTich)
        {
            double Q = ds.Sum(x => Math.Max(0, x.khoiLuong) * Math.Max(0, x.nhietTri));
            return Q / Math.Max(dienTich, DienTichToiThieu);
        }
    }

    public sealed class MucHoSoCauHinh
    {
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("phienBan")] public string PhienBan { get; set; } = "";
        [JsonPropertyName("canCu")] public string CanCu { get; set; } = "";
        [JsonPropertyName("luat")] public bool Luat { get; set; }
        [JsonPropertyName("dieuKien")] public string? DieuKien { get; set; }
        [JsonPropertyName("khongKhiMien")] public bool KhongKhiMien { get; set; }
        /// <summary>Mã văn bản phần mềm lập được cho mục này (Mau05, KhungNCKT, DonGPXD…), để xem trước.</summary>
        [JsonPropertyName("vanBan")] public string? VanBan { get; set; }
    }

    public sealed class BoHoSoCauHinh
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("canCu")] public string CanCu { get; set; } = "";
        [JsonPropertyName("muc")] public List<MucHoSoCauHinh> Muc { get; set; } = new List<MucHoSoCauHinh>();
        [JsonPropertyName("kemBoKhiMien")] public string? KemBoKhiMien { get; set; }
    }

    public sealed class DanhSachBoHoSo
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("bo")] public List<BoHoSoCauHinh> Bo { get; set; } = new List<BoHoSoCauHinh>();
    }

    public sealed class DanhSachNganh
    {
        [JsonPropertyName("nganh")] public List<NganhCauHinh> Nganh { get; set; } = new List<NganhCauHinh>();
    }

    public sealed class BacHang { [JsonPropertyName("hang")] public string Hang { get; set; } = ""; [JsonPropertyName("tu")] public double Tu { get; set; } }

    public sealed class NguongHangNha
    {
        [JsonPropertyName("tyLe")] public double TyLe { get; set; }
        [JsonPropertyName("tyLeKhongCoAB")] public double? TyLeKhongCoAB { get; set; }
        [JsonPropertyName("dienTich")] public double? DienTich { get; set; }
        [JsonPropertyName("ngoaiLeTyLe")] public double NgoaiLeTyLe { get; set; }
        [JsonPropertyName("ngoaiLeDienTich")] public double NgoaiLeDienTich { get; set; }
    }

    public sealed class CauHinhHangChayNo
    {
        [JsonPropertyName("taiTrongChayC")] public TaiTrongC TaiTrongChayC { get; set; } = new TaiTrongC();
        [JsonPropertyName("nha")] public Dictionary<string, JsonElement> Nha { get; set; } = new Dictionary<string, JsonElement>();

        public sealed class TaiTrongC { [JsonPropertyName("bac")] public List<BacHang> Bac { get; set; } = new List<BacHang>(); }

        public NguongHangNha NguongNha(string hang) => Nha[hang].Deserialize<NguongHangNha>()!;
    }

    public sealed class NguongPcccTheoHang
    {
        [JsonPropertyName("hang")] public List<string> Hang { get; set; } = new List<string>();
        [JsonPropertyName("khoiTich")] public double KhoiTich { get; set; }
        [JsonPropertyName("dienTichSan")] public double DienTichSan { get; set; }
    }

    public sealed class QuyTacPccc
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("muc")] public string Muc { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("theoHang")] public List<NguongPcccTheoHang>? TheoHang { get; set; }
        [JsonPropertyName("soTang")] public int? SoTang { get; set; }
        [JsonPropertyName("dienTichSan")] public double? DienTichSan { get; set; }
        [JsonPropertyName("dienApKV")] public double? DienApKV { get; set; }
        [JsonPropertyName("luonThuoc")] public bool LuonThuoc { get; set; }
    }

    public sealed class CauHinhPccc
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("ghiChuChung")] public string GhiChuChung { get; set; } = "";
        [JsonPropertyName("quyTac")] public List<QuyTacPccc> QuyTac { get; set; } = new List<QuyTacPccc>();
    }

    public sealed class MucPhuLucIV
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("capToiThieu")] public string CapToiThieu { get; set; } = "II";
    }

    public sealed class CauHinhPhuLucIV
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("muc")] public List<MucPhuLucIV> Muc { get; set; } = new List<MucPhuLucIV>();
    }

    public sealed class KhoanDTC
    {
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("A")] public double A { get; set; }
        [JsonPropertyName("B")] public double B { get; set; }
    }

    public sealed class CauHinhNhomDuAn
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("quanTrongQuocGia")] public double QuanTrongQuocGia { get; set; }
        [JsonPropertyName("khoan")] public Dictionary<string, KhoanDTC> Khoan { get; set; } = new Dictionary<string, KhoanDTC>();
        [JsonPropertyName("luonNhomA")] public string LuonNhomA { get; set; } = "";
    }

    public sealed class CauHinhKTKT
    {
        [JsonPropertyName("canCu")] public string CanCu { get; set; } = "";
        [JsonPropertyName("tongMucToiDa")] public double TongMucToiDa { get; set; }
        [JsonPropertyName("ghiChu")] public string GhiChu { get; set; } = "";
    }

    public sealed class ThoiGianNhom
    {
        [JsonPropertyName("coCapI")] public string CoCapI { get; set; } = "";
        [JsonPropertyName("conLai")] public string ConLai { get; set; } = "";
    }

    public sealed class CauHinhMatDo
    {
        [JsonPropertyName("canCu")] public string CanCu { get; set; } = "";
        [JsonPropertyName("toiDa")] public double ToiDa { get; set; }
        [JsonPropertyName("toiDaTren5SanSanXuat")] public double ToiDaTren5San { get; set; }
    }

    public sealed class CauHinhQuyTac
    {
        [JsonPropertyName("hangChayNo")] public CauHinhHangChayNo HangChayNo { get; set; } = new CauHinhHangChayNo();
        [JsonPropertyName("pccc")] public CauHinhPccc Pccc { get; set; } = new CauHinhPccc();
        [JsonPropertyName("phuLucIV")] public CauHinhPhuLucIV PhuLucIV { get; set; } = new CauHinhPhuLucIV();
        [JsonPropertyName("nhomDuAn")] public CauHinhNhomDuAn NhomDuAn { get; set; } = new CauHinhNhomDuAn();
        [JsonPropertyName("baoCaoKTKT")] public CauHinhKTKT BaoCaoKTKT { get; set; } = new CauHinhKTKT();
        [JsonPropertyName("thoiGianThamDinh")] public Dictionary<string, JsonElement> ThoiGianThamDinh { get; set; } = new Dictionary<string, JsonElement>();
        [JsonPropertyName("matDoXayDung")] public CauHinhMatDo MatDoXayDung { get; set; } = new CauHinhMatDo();

        public ThoiGianNhom ThoiGian(string nhom) => ThoiGianThamDinh[nhom].Deserialize<ThoiGianNhom>()!;
        public string CanCuThoiGian => ThoiGianThamDinh["canCu"].GetString() ?? "";
    }

    /// <summary>Một quy chuẩn/tiêu chuẩn áp dụng.</summary>
    public sealed class TieuChuanMuc
    {
        [JsonPropertyName("so")] public string So { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
    }

    /// <summary>Quy chuẩn, tiêu chuẩn theo bộ môn thiết kế.</summary>
    public sealed class BoMonTieuChuan
    {
        [JsonPropertyName("ma")] public string Ma { get; set; } = "";
        [JsonPropertyName("ten")] public string Ten { get; set; } = "";
        [JsonPropertyName("ds")] public List<TieuChuanMuc> Ds { get; set; } = new List<TieuChuanMuc>();
    }

    /// <summary>tieu_chuan_ap_dung.json: danh mục tham khảo, người lập hồ sơ kiểm tra hiệu lực.</summary>
    public sealed class DanhMucTieuChuan
    {
        [JsonPropertyName("nguon")] public string Nguon { get; set; } = "";
        [JsonPropertyName("boMon")] public List<BoMonTieuChuan> BoMon { get; set; } = new List<BoMonTieuChuan>();
        public BoMonTieuChuan? Lay(string ma) => BoMon.FirstOrDefault(b => b.Ma == ma);
    }

    /// <summary>Toàn bộ cấu hình; mặc định đọc từ tài nguyên nhúng, có thể thay bằng thư mục ngoài (cùng tên tệp).</summary>
    public sealed class CauHinhCapPhep
    {
        public CauHinhCapCongTrinh CapCongTrinh { get; private set; } = new CauHinhCapCongTrinh();
        public List<LoaiCongTrinhCauHinh> LoaiCongTrinh { get; private set; } = new List<LoaiCongTrinhCauHinh>();
        public List<NganhCauHinh> Nganh { get; private set; } = new List<NganhCauHinh>();
        public CauHinhQuyTac QuyTac { get; private set; } = new CauHinhQuyTac();
        public CauHinhTaiTrongChay TaiTrongChay { get; private set; } = new CauHinhTaiTrongChay();
        public DanhSachBoHoSo DanhMucHoSo { get; private set; } = new DanhSachBoHoSo();
        public DanhMucTieuChuan TieuChuan { get; private set; } = new DanhMucTieuChuan();

        private static readonly JsonSerializerOptions Tuy = new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

        public static CauHinhCapPhep MacDinh() => Doc(null);

        /// <summary>Đọc cấu hình; tệp nào có trong <paramref name="thuMucNgoai"/> thì dùng tệp đó thay bản nhúng.</summary>
        public static CauHinhCapPhep Doc(string? thuMucNgoai)
        {
            string Lay(string ten)
            {
                if (thuMucNgoai != null)
                {
                    var p = Path.Combine(thuMucNgoai, ten);
                    if (File.Exists(p)) return File.ReadAllText(p);
                }
                var asm = typeof(CauHinhCapPhep).GetTypeInfo().Assembly;
                using var s = asm.GetManifestResourceStream("CapPhep.Core.CauHinh." + ten)
                    ?? throw new InvalidOperationException("Thiếu tệp cấu hình nhúng " + ten);
                using var r = new StreamReader(s);
                return r.ReadToEnd();
            }
            return new CauHinhCapPhep
            {
                CapCongTrinh = JsonSerializer.Deserialize<CauHinhCapCongTrinh>(Lay("cap_cong_trinh.json"), Tuy)!,
                LoaiCongTrinh = JsonSerializer.Deserialize<DanhSachLoai>(Lay("loai_cong_trinh.json"), Tuy)!.Loai,
                Nganh = JsonSerializer.Deserialize<DanhSachNganh>(Lay("nganh_vsic.json"), Tuy)!.Nganh,
                QuyTac = JsonSerializer.Deserialize<CauHinhQuyTac>(Lay("quy_tac.json"), Tuy)!,
                TaiTrongChay = JsonSerializer.Deserialize<CauHinhTaiTrongChay>(Lay("tai_trong_chay.json"), Tuy)!,
                DanhMucHoSo = JsonSerializer.Deserialize<DanhSachBoHoSo>(Lay("danh_muc_ho_so.json"), Tuy)!,
                TieuChuan = JsonSerializer.Deserialize<DanhMucTieuChuan>(Lay("tieu_chuan_ap_dung.json"), Tuy)!,
            };
        }

        public LoaiCongTrinhCauHinh Loai(string ma) =>
            LoaiCongTrinh.FirstOrDefault(l => string.Equals(l.Ma, ma, StringComparison.OrdinalIgnoreCase))
            ?? LoaiCongTrinh.First(l => l.Ma == "Khac");

        public NganhCauHinh? TimNganh(string? vsic)
        {
            if (string.IsNullOrWhiteSpace(vsic)) return null;
            var m = vsic!.Trim();
            return Nganh.FirstOrDefault(n => n.Vsic.Any(v => m.StartsWith(v, StringComparison.Ordinal)));
        }
    }
}
