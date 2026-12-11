using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.CauHinh
{
    /// <summary>Cấu hình quy tắc thiết kế, đọc từ quy_tac_thiet_ke.json (nhúng sẵn, có thể thay bằng tệp riêng).</summary>
    public sealed class QuyTacThietKe
    {
        public string GhiChu { get; set; } = "";
        public List<double> BuocCotQuyChuan { get; set; } = new();
        public double BuocCotBoiSo { get; set; } = 100;
        public List<MoDunNhip> MoDunNhip { get; set; } = new();
        public Dictionary<string, double> BuocCotHoiToiDa { get; set; } = new();
        public CauHinhKheNhiet KheNhiet { get; set; } = new();
        public Dictionary<string, Dictionary<string, KichThuocKyHieu>> TietDienCotKyHieu { get; set; } = new();
        public bool CotBienMepNgoaiTrungTruc { get; set; } = true;
        /// <summary>Theo loại khung: khoảng cách từ trục hồi đến tâm cột khung đầu hồi, mm. Không có khoá = mép ngoài cột trùng trục.</summary>
        public Dictionary<string, System.Text.Json.JsonElement> TamCotKhungDauHoiCachTruc { get; set; } = new();
        public GioiHanNhapLieu GioiHanNhapLieu { get; set; } = new();

        public static QuyTacThietKe MacDinh() => TaiNhung("quy_tac_thiet_ke.json");

        public static QuyTacThietKe DocTep(string duongDan) => JsonTuyChon.Doc<QuyTacThietKe>(File.ReadAllText(duongDan));

        private static QuyTacThietKe TaiNhung(string ten)
        {
            var asm = typeof(QuyTacThietKe).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Core.CauHinh." + ten)
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình " + ten);
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<QuyTacThietKe>(r.ReadToEnd());
        }

        public double LayBuocCotHoiToiDa(LoaiKhung loai) =>
            BuocCotHoiToiDa.TryGetValue(loai.ToString(), out var v) ? v : 6000;

        public double? LayTamCotDauHoiCachTruc(LoaiKhung loai) =>
            TamCotKhungDauHoiCachTruc.TryGetValue(loai.ToString(), out var v) && v.ValueKind == System.Text.Json.JsonValueKind.Number ? v.GetDouble() : null;

        public KichThuocKyHieu LayKichThuocCot(LoaiKhung loai, LoaiCot loaiCot)
        {
            if (TietDienCotKyHieu.TryGetValue(loai.ToString(), out var d) && d.TryGetValue(loaiCot.ToString(), out var k))
                return k;
            return new KichThuocKyHieu { B = 300, H = 300 };
        }

        public GioiHanKheNhiet? TimGioiHanKheNhiet(KhoiNha k) =>
            KheNhiet.GioiHan.FirstOrDefault(g =>
                g.LoaiKhung == k.LoaiKhung &&
                g.MoiTruong == k.MoiTruongNhiet &&
                (k.LoaiKhung != LoaiKhung.Btct || g.PhuongPhap == null || g.PhuongPhap == k.PhuongPhapThiCong));
    }

    public sealed class MoDunNhip { public double NhipToiDa { get; set; } public double BoiSo { get; set; } public string Nguon { get; set; } = ""; }
    public sealed class KichThuocKyHieu { public double B { get; set; } public double H { get; set; } }

    public sealed class CauHinhKheNhiet
    {
        public string NguonChung { get; set; } = "";
        public List<GioiHanKheNhiet> GioiHan { get; set; } = new();
    }

    public sealed class GioiHanKheNhiet
    {
        public LoaiKhung LoaiKhung { get; set; }
        public PhuongPhapThiCong? PhuongPhap { get; set; }
        public MoiTruongNhiet MoiTruong { get; set; }
        public double Doc { get; set; }
        public double Ngang { get; set; }
        public string Nguon { get; set; } = "";
    }

    public sealed class GioiHanNhapLieu
    {
        public double NhipMin { get; set; } = 6000;
        public double NhipMax { get; set; } = 60000;
        public double BuocMin { get; set; } = 3000;
        public double BuocMax { get; set; } = 18000;
        public double CaoDoDinhCotMin { get; set; } = 3000;
        public double CaoDoDinhCotMax { get; set; } = 30000;
        public double DoDocMaiMin { get; set; } = 1;
        public double DoDocMaiMax { get; set; } = 50;
        public double DoDocMaiKhuyenNghiMin { get; set; } = 5;
        public double DoDocMaiKhuyenNghiMax { get; set; } = 30;
        public int SoTangVanPhongMax { get; set; } = 5;
        public double KhoangHoDinhRayDenDinhCotMin { get; set; } = 1500;
    }

    public enum LoaiCot { Bien, Giua, Hoi, VanPhong }
}
