using System;

namespace NhaXuong.Drawing.CauHinh
{
    /// <summary>Màu vật liệu tô trên mặt đứng: cùng tông với mô hình 3D, nhạt hơn để nét, chữ in đè lên vẫn đọc được.
    /// Màu người dùng ghi (mảng tường, viền mặt tiền, tôn mái…) được ưu tiên.</summary>
    public static class MauMatNgoai
    {
        /// <summary>Lớp của mảng màu chỉ để tô nền: tắt lớp này là mặt đứng về lại nét trơn, bản in đen trắng không vẽ.</summary>
        public const string Lop = "KT-MD-MAU";
        /// <summary>Tên của lớp đó trong tệp CAD xuất ra.</summary>
        public const string LopXuat = "9.DTC-MAU-VAT-LIEU";
        /// <summary>Lớp nền màu các phòng trên mặt bằng, tắt riêng được; <see cref="LopPhongXuat"/> là tên trong tệp CAD xuất ra.</summary>
        public const string LopPhong = "KT-MB-MAU", LopPhongXuat = "9.DTC-MAU-PHONG";
        /// <summary>Lớp chỉ để tô nền: in đen trắng thì bỏ, nhập CAD sửa tay thì không so.</summary>
        public static bool LaLopNen(string? lop) => lop is Lop or LopXuat or LopPhong or LopPhongXuat;

        public static readonly (byte R, byte G, byte B) NenThang = (240, 226, 236), NenRam = (228, 230, 232), NenVeSinh = (212, 238, 238), NenHanhLang = (238, 236, 228),
            NenSanh = (255, 242, 207), NenHop = (232, 226, 244), NenLanhDao = (252, 228, 212), NenKho = (238, 227, 208), NenKyThuat = (226, 230, 216), NenSinhHoat = (221, 240, 214), NenLamViec = (218, 233, 247);

        /// <summary>Màu nền phòng theo loại, đoán từ tên phòng; không rõ loại thì như phòng làm việc.</summary>
        public static (byte R, byte G, byte B) Phong(string ten, bool laWc, bool laHanhLang)
        {
            string t = (ten ?? "").ToLowerInvariant();
            bool Co(params string[] ds) { foreach (var d in ds) if (t.Contains(d)) return true; return false; }
            if (laWc || Co("wc", "vệ sinh")) return NenVeSinh;
            if (Co("sảnh", "tiếp khách", "lễ tân", "trưng bày", "showroom")) return NenSanh;
            if (laHanhLang || Co("hành lang")) return NenHanhLang;
            if (Co("họp", "hội thảo", "đào tạo")) return NenHop;
            if (Co("giám đốc", "lãnh đạo")) return NenLanhDao;
            if (Co("kho ", "lưu trữ") || t == "kho") return NenKho;
            if (Co("ăn", "nghỉ", "bếp", "y tế", "thay đồ") && !Co("văn phòng")) return NenSinhHoat;
            if (Co("kỹ thuật", "điện", "máy", "server", "bơm")) return NenKyThuat;
            return NenLamViec;
        }

        public static readonly (byte R, byte G, byte B) TamSang = (238, 240, 237), TamDam = (176, 183, 189), TamMatTien = (201, 206, 210), ChanTuong = (188, 190, 188), TuongSon = (244, 240, 228),
            TonMai = (196, 206, 213), Diem = (120, 131, 142), KinhOp = (126, 152, 168), NenKhung = (140, 151, 162), Vien = (31, 94, 158), VienKinh = (77, 184, 72), Lam = (190, 198, 205),
            DaiOp = (160, 169, 178), DaTru = (205, 194, 174), NapDo = (108, 124, 138), MaiHien = (228, 232, 234), Trang = (250, 250, 247), KhungCua = (122, 131, 140), Kinh = (190, 222, 236), KinhTien = (150, 199, 220),
            CuaCuon = (190, 201, 209), CuaThep = (164, 174, 182), CuaGo = (205, 165, 122), CuaNhua = (240, 242, 241), BeTong = (212, 211, 206), OngNuoc = (248, 249, 249);

        /// <summary>Màu theo tên tiếng Việt người dùng ghi (xanh ngọc, trắng sữa, ghi sáng…); không nhận ra thì trả về null.</summary>
        public static (int R, int G, int B)? TheoTen(string? ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return null;
            string t = ten!.ToLowerInvariant();
            var ma = System.Text.RegularExpressions.Regex.Match(t, @"rgb\s*(\d{1,3})\s*[-,; ]\s*(\d{1,3})\s*[-,; ]\s*(\d{1,3})");
            if (ma.Success && int.Parse(ma.Groups[1].Value) is var mr and < 256 && int.Parse(ma.Groups[2].Value) is var mg and < 256 && int.Parse(ma.Groups[3].Value) is var mb and < 256) return (mr, mg, mb);
            (string, int, int, int)[] bang =
            {
                ("trắng sữa", 238, 236, 226), ("xanh ngọc", 88, 160, 156), ("xanh da trời", 126, 178, 214), ("xanh dương đậm", 28, 62, 110), ("xanh dương", 52, 104, 160), ("xanh lam", 52, 104, 160), ("xanh rêu", 86, 104, 72), ("xanh lá", 82, 140, 84),
                ("đỏ đậm", 136, 40, 38), ("đỏ", 176, 52, 46), ("ghi sáng", 206, 207, 204), ("ghi đậm", 112, 116, 120), ("ghi", 168, 170, 170), ("xám đậm", 104, 107, 110), ("xám", 160, 162, 163),
                ("vàng kem", 236, 222, 186), ("kem", 236, 226, 200), ("vàng", 224, 186, 82), ("cam", 216, 124, 56), ("nâu", 120, 82, 58), ("bạc", 192, 196, 198), ("trắng", 244, 244, 240), ("đen", 45, 46, 48), ("xanh", 70, 120, 160),
            };
            foreach (var (k, r, g, b) in bang) if (t.Contains(k)) return (r, g, b);
            return null;
        }

        /// <summary>Bảng màu tôn, panel thông dụng để người dùng bấm chọn: tên chung, không phải mã của hãng nào.</summary>
        public static readonly string[] BangChon =
        {
            "trắng", "trắng sữa", "kem", "vàng kem", "bạc",
            "ghi sáng", "ghi", "ghi đậm", "đen", "nâu",
            "xanh da trời", "xanh dương", "xanh dương đậm", "xanh ngọc", "xanh lá",
            "xanh rêu", "vàng", "cam", "đỏ", "đỏ đậm",
        };

        /// <summary>Tên ghi vào phương án cho màu tùy ý: màu có sẵn trong bảng thì tên đó, không thì tên gần nhất kèm trị số, ví dụ "xanh dương (RGB 58-123-200)".</summary>
        public static string TenTuyY(int r, int g, int b)
        {
            string gan = ""; double nho = double.MaxValue;
            foreach (var t in BangChon)
            {
                var (x, y, z) = TheoTen(t)!.Value;
                double tb = (r + x) / 2.0, d = (2 + tb / 256) * (r - x) * (r - x) + 4.0 * (g - y) * (g - y) + (2 + (255 - tb) / 256) * (b - z) * (b - z);
                if (d < nho) { nho = d; gan = t; }
            }
            return nho == 0 ? gan : $"{gan} (RGB {r}-{g}-{b})";
        }

        /// <summary>Mảng rộng (tường, mái, nền ốp): màu người dùng ghi, pha trắng tới khi nét và chữ đen trên đó còn rõ; không ghi thì <paramref name="macDinh"/>.</summary>
        public static (byte R, byte G, byte B) Mang(string? ten, (byte R, byte G, byte B) macDinh)
        {
            if (TheoTen(ten) is not { } m) return macDinh;
            double sang = DoSang(m.R, m.G, m.B), k = sang >= SangToiThieu ? 0 : (SangToiThieu - sang) / (255 - sang);
            byte P(int v) => (byte)Math.Round(v + (255 - v) * k);
            return (P(m.R), P(m.G), P(m.B));
        }

        /// <summary>Chi tiết nhỏ (viền, chữ): giữ đúng màu người dùng ghi.</summary>
        public static (byte R, byte G, byte B) ChiTiet(string? ten, (byte R, byte G, byte B) macDinh) => TheoTen(ten) is { } m ? ((byte)m.R, (byte)m.G, (byte)m.B) : macDinh;

        private const double SangToiThieu = 172;
        public static double DoSang(double r, double g, double b) => 0.299 * r + 0.587 * g + 0.114 * b;
    }
}
