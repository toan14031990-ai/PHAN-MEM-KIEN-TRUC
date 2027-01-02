using System;

namespace NhaXuong.Core.SongNgu
{
    /// <summary>Thứ tiếng ghi kèm dưới chữ tiếng Việt trong bản vẽ, biện pháp thi công, tiến độ.</summary>
    public enum NgonNguDich { Khong, Trung, Anh, Han }

    /// <summary>Tên, mã ngắn và phông chữ của từng thứ tiếng.</summary>
    public static class NgonNgu
    {
        public static readonly NgonNguDich[] TatCa = { NgonNguDich.Trung, NgonNguDich.Anh, NgonNguDich.Han };

        public static string Ten(NgonNguDich n) => n switch
        {
            NgonNguDich.Trung => "Tiếng Trung", NgonNguDich.Anh => "Tiếng Anh", NgonNguDich.Han => "Tiếng Hàn", _ => "Chỉ tiếng Việt",
        };

        /// <summary>Mã dùng trong lệnh: trung, anh, han (hoặc zh, en, ko).</summary>
        public static NgonNguDich Doc(string ma) => ma.Trim().ToLowerInvariant() switch
        {
            "" or "khong" or "viet" or "vi" => NgonNguDich.Khong,
            "trung" or "zh" or "cn" => NgonNguDich.Trung,
            "anh" or "en" => NgonNguDich.Anh,
            "han" or "ko" or "kr" => NgonNguDich.Han,
            _ => throw new ArgumentException($"Không hiểu ngôn ngữ '{ma}': dùng trung, anh hoặc han."),
        };

        /// <summary>Phông Windows có sẵn đủ chữ của thứ tiếng đó.</summary>
        public static string PhongChu(NgonNguDich n) => n switch { NgonNguDich.Trung => "Microsoft YaHei", NgonNguDich.Han => "Malgun Gothic", _ => "Arial" };

        /// <summary>Tệp phông Windows ứng với <see cref="PhongChu"/>.</summary>
        public static string TepPhong(NgonNguDich n) => n switch { NgonNguDich.Trung => "msyh.ttc", NgonNguDich.Han => "malgun.ttf", _ => "arial.ttf" };

        /// <summary>Chữ Hán, chữ Hàn, dấu câu toàn chiều: rộng bằng một ô vuông, được ngắt dòng ở giữa hai chữ.</summary>
        public static bool LaChuVuong(char c) => c >= '\u1100' && (c <= '\u11FF' || (c >= '\u2E80' && c <= '\uA4CF') || (c >= '\uAC00' && c <= '\uD7A3') || (c >= '\uF900' && c <= '\uFAFF') || (c >= '\uFF00' && c <= '\uFF60'));

        /// <summary>Thứ tiếng đang ghi kèm trong lần vẽ này (theo luồng). Bộ vẽ đọc để chừa chỗ trong bảng, khung tên, tên hình.</summary>
        [ThreadStatic] private static NgonNguDich _dangDung;
        public static NgonNguDich DangDung => _dangDung;

        /// <summary>Bật thứ tiếng ghi kèm cho tới khi Dispose.</summary>
        public static IDisposable Dung(NgonNguDich n) => new Pham(n);

        private sealed class Pham : IDisposable
        {
            private readonly NgonNguDich _cu;
            public Pham(NgonNguDich n) { _cu = _dangDung; _dangDung = n; }
            public void Dispose() => _dangDung = _cu;
        }
    }
}
