using System;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Đọc tên, vật liệu của khối 3D để biết cách tô chỗ bị cắt và chữ ghi chú.</summary>
    internal static class NhanDang
    {
        private static bool Co(string s, string t) => s.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0;

        private static bool LaBeTong(KhoiVung k) => Co(k.VatLieu, "bê tông");

        public static bool LaThep(KhoiVung k) => !LaBeTong(k) && (k.Nhan is "Cột" or "Kèo, dầm mái" or "Dầm cầu trục" or "Dầm sàn" or "Xà gồ" or "Giằng" or "Thang lên mái"
            || Co(k.VatLieu, "thép") || Co(k.VatLieu, "inox") || Co(k.VatLieu, "nhôm") || Co(k.VatLieu, "bu lông") || Regex.IsMatch(k.VatLieu, @"\btôn\b", RegexOptions.IgnoreCase));

        private static bool LaPhuKienMong(KhoiVung k) => k.Nhan is "Vách WC" || Co(k.VatLieu, "kính") || Co(k.VatLieu, "uPVC");

        /// <summary>Hai khối cùng loại này chạm nhau thì không vẽ mạch ngăn ở chỗ bị cắt. Thép tách theo từng chi tiết để thấy rõ bản đế, sườn, cột.</summary>
        public static string LoaiCat(KhoiVung k)
        {
            if (LaThep(k)) return k.VatLieu + "|" + k.Ten;
            if (Co(k.VatLieu, "bê tông") && k.Nhan == "Móng") return "Bê tông móng";
            return k.VatLieu;
        }

        /// <summary>Hai khối lồng vào nhau (cột trong tường, bu lông trong móng) thì khối số lớn hơn được thấy.</summary>
        public static int UuTienCat(KhoiVung k) =>
            k.Nhan is LienKet3D.Nhan && !LaBeTong(k) ? 7 : LaThep(k) ? 6 : LaBeTong(k) && k.Nhan is "Cột" or "Kèo, dầm mái" or "Dầm sàn" or "Dầm cầu trục" or LienKet3D.Nhan ? 4 : LaPhuKienMong(k) || k.Nhan == ThietBi3D.Nhan ? 5 : k.Nhan is "Sàn" or "Cầu thang" ? 4 : k.Nhan is "Móng" or "Chân cột, bu lông neo" ? 3
            : k.Nhan is "Tường bao" or "Tường ngăn" ? 2 : 1;

        /// <summary>Lớp nét của chỗ bị cắt: phần xây dựng nét đậm; cửa, thiết bị, vách mỏng nét vừa để không bết thành mảng đen.</summary>
        public static string LopCat(KhoiVung k) => k.Nhan switch { ThietBi3D.Nhan => "KT-THIETBI-VS", "Cửa" => "KT-CUA", "Vách WC" or "Ốp mặt ngoài" or "Trần" or "Đèn" => "KT-MC-THAY", _ => "KT-MC-CAT" };

        /// <summary>Mảng cắt được tô thế nào ở tỷ lệ 1:<paramref name="s"/>; null là để trắng.</summary>
        public static (string Lop, MauToMau Mau, double TyLe)? ToCat(MangCat m, double s)
        {
            var k = m.Khoi;
            // Bề dày trung bình của mảng: thép mỏng tô đặc, bản bụng bị cắt dọc hay cánh cửa dày thì gạch chéo.
            double dt = 0, cv = 0;
            for (int i = 0; i < m.Bien.Count; i++) { var a = m.Bien[i]; var b = m.Bien[(i + 1) % m.Bien.Count]; dt += a.X * b.Y - a.Y * b.X; cv += (b - a).DoDai; }
            bool mong = Math.Abs(dt) / cv < 1.2 * s;
            if (k.Nhan == ThietBi3D.Nhan && LaThep(k)) return null;
            // Thép ống rỗng ruột, mô hình chỉ có vỏ ngoài.
            if (LaThep(k) && Co(k.TenKhuon + k.Ten, "ống")) return null;
            if (LaThep(k) || k.Nhan == "Vách WC") return mong ? (k.Nhan is "Cửa" or "Vách WC" ? "KT-MC-HATCH" : "KT-MC-CAT", MauToMau.Dac, 1) : ("KT-MC-HATCH", MauToMau.GachCheo, 0.8 * s);
            if (Co(k.VatLieu, "block")) return ("KT-MC-HATCH", MauToMau.LuoiCheo, 1.2 * s);
            if (Co(k.VatLieu, "gạch rỗng")) return ("KT-MC-HATCH", MauToMau.GachCheo, 1.6 * s);
            if (Co(k.VatLieu, "gạch")) return ("KT-MC-HATCH", MauToMau.GachCheo, 0.9 * s);
            if (Co(k.VatLieu, "panel") || Co(k.VatLieu, "thạch cao")) return ("KT-MC-HATCH", MauToMau.GachCheo, 2.4 * s);
            if (Co(k.Ten, "vữa")) return ("KT-MC-HATCH", MauToMau.GachCheo, 0.6 * s);
            if (Co(k.VatLieu, "bê tông")) return ("KT-MC-HATCH", MauToMau.BeTong, MauVatLieu.ChiTiet(s));
            if (Co(k.VatLieu, "sứ") || Co(k.VatLieu, "đá")) return ("KT-MC-HATCH", MauToMau.GachCheo, 0.6 * s);
            return null;
        }

        private static string So(double v) => Math.Round(v).ToString("0");
        private static string Gon(string s) => Regex.Replace(Regex.Replace(s, @"\s*\(\d+\)$", ""), @"\s+(dài|cao) [\d.,]+$", "").Trim();

        /// <summary>Chữ ghi chú cho một khối; null khi không cần ghi (ốc vít, phụ kiện nhỏ).</summary>
        public static string? GhiChu(KhoiVung k)
        {
            string khuon = Gon(k.TenKhuon); var h = k.Hop.Lon - k.Hop.Nho;
            string Day() => So(Math.Min(h.X, h.Y));
            switch (k.Nhan)
            {
                case LienKet3D.Nhan: return k.Ten == "Long đen" ? null : khuon;
                case LienKet3D.NhanCauTruc: return k.Ten is "Dầm chính cầu trục" or "Ray cầu trục" or "Bản đệm ray" ? khuon : k.Ten is "Dầm đầu cầu trục" or "Xe con" or "Cụm móc" ? k.Ten : null;
                case "Cọc": return Regex.Replace(khuon, @"\s+dài.*$", "") + " bê tông";
                case "Cảnh quan" or "Hàng rào, nhà bảo vệ": return k.TenBanSao == "" ? null : Regex.Replace(k.TenBanSao, @"\s*\[.*\]$", "");
                case ThietBi3D.Nhan:
                    return k.Ten switch
                    {
                        "Mặt bàn đá" or "Diềm bàn đá" or "Gờ chắn nước" => "Bàn đá lavabo dày 20", "Chậu rửa" => "Chậu rửa sứ 660 × 330", "Vòi rửa" => "Vòi rửa inox",
                        "Ống thoát" => k.TenBanSao == ThietBi3D.Ten(Core.QuyTac.LoaiThietBiVs.Lavabo) ? "Ống thoát lavabo" : null,
                        "Két nước" or "Nắp két" => "Két nước xí bệt", "Van xả nhấn" => "Van xả nhấn", "Bồn tiểu" => "Tiểu nam treo tường", "Thân xí" or "Nắp xí" => "Xí bệt có két", _ => k.TenBanSao,
                    };
                case "Tường bao" or "Tường ngăn":
                    return $"{Regex.Replace(k.VatLieu, @"\s*–.*$", "")} dày {Day()}";
                case "Panel tường":
                    return khuon.StartsWith("Nẹp", StringComparison.Ordinal) ? "Nẹp góc tôn" : Regex.Replace(k.VatLieu, @"\s*–.*$", "").Replace("Panel", "Tường panel");
                case "Tôn tường": return "Tôn tường";
                case "Nền": return $"Nền bê tông dày {So(h.Z)}";
                case "Sàn": return $"Sàn bê tông cốt thép dày {So(h.Z)}";
                case "Cầu thang":
                    return k.Ten switch { "Bản thang" => "Bản thang bê tông", "Chiếu nghỉ" => "Chiếu nghỉ bê tông", "Tay vịn" => "Tay vịn lan can", "Trụ" => "Trụ lan can", "Thanh ngang" => "Thanh lan can", "Bản đế" => null, _ => k.Ten };
                case "Vách WC":
                    return k.Ten switch { "Tấm compact" => "Vách compact HPL dày 12", "Cánh compact" => "Cửa buồng vệ sinh compact", "Chân inox" => "Chân inox", _ => null };
                case "Cửa":
                    return k.Ten == "Kính" ? "Kính cửa" : k.Ten is "Hộp cuốn" ? "Hộp cửa cuốn" : k.TenKhuon.StartsWith("Nan", StringComparison.Ordinal) ? "Nan cửa cuốn" : k.TenKhuon.StartsWith("Lá", StringComparison.Ordinal) ? "Lá chớp"
                        : k.Ten.StartsWith("Tay nắm", StringComparison.Ordinal) || k.Ten is "Bản lề" or "Cổ tay nắm" or "Ốp khoá" or "Hộp khoá" ? null : k.Ten == "Thanh đẩy thoát hiểm" ? k.Ten : k.Ten == "Khung bao" ? "Khung " + char.ToLower(khuon[0]) + khuon.Substring(1) : khuon;
                case "Chân cột, bu lông neo":
                    if (k.TenKhuon.StartsWith("Bu lông", StringComparison.Ordinal)) return k.Ten == "Thanh neo" ? k.TenKhuon : null;
                    if (k.Ten == "Bản đế") { var m = Regex.Match(k.TenKhuon, @"PL[\d.x]+"); return m.Success ? "Bản đế " + m.Value : "Bản đế"; }
                    return k.Ten == "Vữa không co ngót" ? $"Vữa không co ngót dày {So(h.Z)}" : $"{k.Ten} dày {So(Math.Min(h.X, h.Y))}";
                case "Móng": return khuon.StartsWith("Giằng", StringComparison.Ordinal) ? khuon + " bê tông" : k.Ten.StartsWith("Đế", StringComparison.Ordinal) ? $"Đế móng bê tông {So(h.X)}x{So(h.Y)} dày {So(h.Z)}" : $"{k.Ten} bê tông {So(h.X)}x{So(h.Y)}";
                case "Ram dốc, tam cấp": return khuon.StartsWith("Ram", StringComparison.Ordinal) ? "Ram dốc bê tông" : "Tam cấp ốp đá";
                case "Trần": return k.Ten == "Tấm trần" ? $"{k.VatLieu} dày {So(h.Z)}" : null;
                case "Đèn": return k.Ten is "Vỏ đèn" or "Chao đèn" ? khuon : null;
                case "Sân": return "Sân, đường nội bộ";
                case "Giằng": return Regex.Replace(khuon, "^Giằng Ống", "Ống giằng");
                case "Tôn mái" when khuon == "Mặt mái": return "Tấm mái";
                case "Tôn mái" or "Nóc gió" or "Ốp mặt ngoài": return Gon(Regex.Replace(khuon, @"\s+(khổ|sóng lẻ).*$", ""));
                default: return khuon == "" ? k.Ten : khuon;
            }
        }
    }
}
