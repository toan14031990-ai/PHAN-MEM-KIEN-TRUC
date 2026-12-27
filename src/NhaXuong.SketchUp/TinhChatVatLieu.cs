using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NhaXuong.SketchUp
{
    /// <summary>Độ nhám, độ kim loại và ảnh vân theo tên vật liệu, để mô hình sang D5 Render đã có chất liệu. SketchUp nhận độ nhám, kim loại từ bản 2025; bản cũ chỉ có màu và vân.
    /// D5 nhận vật liệu theo tên nên mỗi loại bề mặt có một tên riêng.</summary>
    public sealed record TinhChatVatLieu(double Nham, double KimLoai = 0, string Van = "", double CoVan = 0)
    {
        // Dòng trên được xét trước.
        private static readonly (string Khoa, TinhChatVatLieu T)[] Bang =
        {
            ("Mâm xe", new(0.32, 0.85)), ("Viền crôm", new(0.14, 1)), ("Ốp nhựa đen", new(0.55)), ("Đèn xe", new(0.12)), ("Sơn xe", new(0.2, 0.1)), ("Vỏ cây", new(0.95, 0, MauXeCay.VanVo, 1000)), ("Lá cây", new(0.75, 0, MauXeCay.VanLa, 1000)),
            ("Nắp đố", new(0.35, 0.6)), ("Khung nhôm", new(0.4, 0.3)), ("kính", new(0.05)), ("Màn hình", new(0.1)),
            ("Inox", new(0.18, 1)), ("mạ kẽm", new(0.4, 0.9)), ("Nhôm", new(0.4, 0.3)), ("Lam nhôm", new(0.35, 0.6)),
            ("ốp alu", new(0.28)), ("Vạch màu mặt tiền", new(0.28)), ("Tấm ốp", new(0.32)), ("Chữ", new(0.3)),
            ("Tôn", new(0.42, 0.15)), ("Panel", new(0.45)), ("Diềm", new(0.42, 0.15)), ("Cửa cuốn", new(0.42, 0.15)), ("polycarbonate", new(0.15)),
            ("ốp đá", new(0.75, 0, "da_op", 1200)), ("Đá ốp", new(0.75, 0, "da_op", 1200)), ("granite", new(0.25)),
            ("Đường nhựa", new(0.92, 0, "nhua_duong", 2000)), ("Sân,", new(0.82, 0, "san_be_tong", 3000)), ("Cỏ", new(0.95, 0, "co", 2500)),
            ("Nền bê tông mài", new(0.3)), ("Bê tông móng", new(0.85)), ("bê tông", new(0.85, 0, "be_tong", 2400)),
            ("Vạch sơn", new(0.7)), ("Vỉa hè", new(0.85, 0, "da_op", 1200)), ("Sân đón", new(0.6, 0, "da_op", 1200)), ("Biển báo", new(0.4)), ("Vải", new(0.9)), ("Lốp", new(0.85)), ("Bánh xe", new(0.85)),
            ("tường", new(0.82)), ("Tường", new(0.82)), ("thép", new(0.45, 0.2)), ("Thép", new(0.45, 0.2)),
        };

        private static readonly TinhChatVatLieu Khac = new(0.6);

        public static TinhChatVatLieu Tra(string ten) => Bang.Where(b => ten.IndexOf(b.Khoa, char.IsLower(b.Khoa[0]) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) >= 0).Select(b => b.T).DefaultIfEmpty(Khac).First();

        /// <summary>Màu vật liệu trùng màu trung bình của ảnh vân thì để nguyên ảnh; người dùng đổi màu thì SketchUp nhuộm ảnh theo màu mới.</summary>
        internal static bool DungMau(string van, PhoiMau macDinh, VatLieuSk v)
        {
            if (MauXeCay.LaVanMau(van)) return true;
            var m = van switch { "nhua_duong" => macDinh["duongNhua"], "san_be_tong" => macDinh["sanDuong"], "co" => macDinh["co"], "da_op" => macDinh["daTru"], _ => (176, 175, 170) };
            return m == (v.R, v.G, v.B);
        }

        /// <summary>Ảnh vân .jpg lặp được bốn phía, tự tạo bằng thuật toán nên không vướng bản quyền; vỏ cây, lá cây lấy từ tệp mẫu cây.</summary>
        public static byte[] Anh(string van)
        {
            if (MauXeCay.LaVanMau(van)) return MauXeCay.Anh(van);
            using var s = typeof(TinhChatVatLieu).Assembly.GetManifestResourceStream($"NhaXuong.SketchUp.van.{van}.jpg") ?? throw new InvalidOperationException($"Thiếu ảnh vân {van}.");
            using var m = new MemoryStream(); s.CopyTo(m);
            return m.ToArray();
        }
    }
}
