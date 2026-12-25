using System;
using System.Collections.Generic;
using System.IO;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Cấu hình kết nối ETABS (mặc định <c>etabs.json</c> nhúng trong NhaXuong.Structural). Phiên bản ETABS chọn bằng
    /// <see cref="DuongDanDll"/> (+ <see cref="DuongDanExe"/>), không cần biên dịch lại.</summary>
    public sealed class CauHinhEtabs
    {
        public List<string> GhiChu { get; set; } = new();
        public string DuongDanDll { get; set; } = "";
        public string DuongDanExe { get; set; } = "";
        public string ProgId { get; set; } = "CSI.ETABS.API.ETABSObject";
        public bool GanVaoPhienDangMo { get; set; }
        public bool HienCuaSo { get; set; } = true;
        public bool DongKhiXong { get; set; }
        /// <summary>true: tăng diện tích chịu cắt × 1000 để ETABS bỏ biến dạng trượt như bộ giải phần mềm (đối chiếu đúng số liệu).</summary>
        public bool BoBienDangTruot { get; set; } = true;
        /// <summary>false (mặc định): tắt đoạn cứng đầu thanh ETABS tự đặt, để nội lực đầu thanh lấy tại tim nút như phần mềm.</summary>
        public bool DoanCungTuDong { get; set; }
        /// <summary>Giới hạn thời gian một lần chạy phân tích ETABS (phút, ≤ 0: không giới hạn).</summary>
        public double GioiHanPhanTichPhut { get; set; } = 60;
        /// <summary>Giới hạn thời gian một lần thiết kế thép / BTCT trong ETABS (phút, ≤ 0: không giới hạn).</summary>
        public double GioiHanThietKePhut { get; set; } = 30;
        public List<string> TieuChuanThep { get; set; } = new();
        public List<string> TieuChuanBtct { get; set; } = new();
        public VatLieuThepE VatLieuCotThep { get; set; } = new();
        public double LopBaoVeCot { get; set; } = 0.03;
        public double LopBaoVeDam { get; set; } = 0.035;
        public string CoThanhDoc { get; set; } = "16";
        public string CoThanhDai { get; set; } = "8";
        public TuChonE TuChonTietDien { get; set; } = new();
        public NguongE Nguong { get; set; } = new();

        public static CauHinhEtabs MacDinh()
        {
            using var s = typeof(CauHinhEtabs).Assembly.GetManifestResourceStream("NhaXuong.Structural.CauHinh.etabs.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình etabs.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CauHinhEtabs>(r.ReadToEnd());
        }

        public static CauHinhEtabs DocTep(string duong) => JsonTuyChon.Doc<CauHinhEtabs>(File.ReadAllText(duong));
    }

    public sealed class VatLieuThepE
    {
        public string Ten { get; set; } = "CB400-V";
        public double Fy { get; set; } = 400000;
        public double Fu { get; set; } = 570000;
    }

    public sealed class TuChonE
    {
        public bool Bat { get; set; } = true;
        public int SoUngVienToiDa { get; set; } = 40;
        public List<double> TyLeKhoiLuong { get; set; } = new() { 0.6, 1.8 };
        public List<double> TyLeChieuCao { get; set; } = new() { 0.7, 1.5 };
        public int SoVongToiDa { get; set; } = 3;
        public List<string> Nhom { get; set; } = new();
        public string Nguon { get; set; } = "";
    }

    public sealed class NguongE
    {
        public double NoiLucDat { get; set; } = 0.02;
        public double NoiLucLechNhieu { get; set; } = 0.10;
        public double ChuyenViDat { get; set; } = 0.03;
        public double TietDienLechNhieu { get; set; } = 0.15;
        public double TiSoLechNhieu { get; set; } = 0.25;
        public double AsLechNhieu { get; set; } = 0.25;
        public string Nguon { get; set; } = "";
    }
}
