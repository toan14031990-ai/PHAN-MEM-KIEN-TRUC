using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.TrichChiTiet
{
    /// <summary>Một điểm của nét đã vẽ, dùng để biết hình đã bị dời đi đâu.</summary>
    public sealed class MocVe
    {
        /// <summary>Mã (handle) của đối tượng trong bản vẽ.</summary>
        public string Ma { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
    }

    /// <summary>Một hình của bộ hồ sơ đã đặt vào bản vẽ.</summary>
    public sealed class HinhDaVe
    {
        public string Ten { get; set; } = "";
        public LoaiHinhVe Loai { get; set; }
        public int Tang { get; set; }
        public double NhinX { get; set; }
        public double NhinY { get; set; }
        public int TyLe { get; set; }
        public double HeSoGiay { get; set; } = 1;
        /// <summary>Phạm vi của hình trong bản vẽ lúc vẽ.</summary>
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        /// <summary>Hình trên tờ nhiều hình có tỷ lệ riêng: toạ độ bản vẽ = toạ độ hình × Phong + (DoiX, DoiY).</summary>
        public double Phong { get; set; } = 1;
        /// <summary>Mặt phẳng của hình đứng theo hướng nhìn, nếu biết trước (khung ngang, hàng cột).</summary>
        public double? Sau { get; set; }
        public double DoiX { get; set; }
        public double DoiY { get; set; }
        public List<MocVe> Moc { get; set; } = new();

        public ThongTinHinh Hinh() => new(Loai, Tang, new Diem2(NhinX, NhinY)) { Sau = Sau };
    }

    /// <summary>Phần ghi kèm trong tệp bản vẽ khi vẽ một bộ hồ sơ: phương án đã vẽ và chỗ đặt từng hình. Nhờ vậy mở lại tệp vẫn trích chi tiết được.</summary>
    public sealed class SoTrich
    {
        public string PhuongAn { get; set; } = "";
        public string KhoGiay { get; set; } = "A3";
        public string? Ngay { get; set; }
        public string? TepChuan { get; set; }
        public string? TepThuVienCua { get; set; }
        /// <summary>Thứ tiếng ghi kèm của bộ bản vẽ, tờ chi tiết trích thêm dùng cùng thứ tiếng.</summary>
        public Core.SongNgu.NgonNguDich SongNgu { get; set; }
        /// <summary>Số chi tiết lớn nhất đã dùng.</summary>
        public int SoDaDung { get; set; }
        public List<HinhDaVe> Hinh { get; set; } = new();

        /// <summary>Ghi một hình vừa vẽ. Bỏ qua hình không gắn với toạ độ công trình (chi tiết, bảng, ghi chú).</summary>
        public void Ghi(ToBanVe to, Diem doi, IEnumerable<MocVe> moc)
        {
            var cacHinh = CacHinh(to).ToList();
            if (cacHinh.Count == 0) return;
            var dsMoc = moc.ToList();
            foreach (var h in cacHinh)
            {
                var v = h.Vung ?? new Hop(to.GocGiay.X, to.GocGiay.Y, to.GocGiay.X + to.RongGiay * to.TyLe, to.GocGiay.Y + to.CaoGiay * to.TyLe);
                Hinh.Add(new HinhDaVe
                {
                    Ten = h.Ten, Loai = h.Hinh.Loai, Tang = h.Hinh.Tang, NhinX = h.Hinh.HuongNhin.X, NhinY = h.Hinh.HuongNhin.Y, Sau = h.Hinh.Sau, TyLe = to.TyLe, HeSoGiay = to.HeSoGiay, Phong = h.TyLe,
                    X0 = v.XMin + doi.X, Y0 = v.YMin + doi.Y, X1 = v.XMax + doi.X, Y1 = v.YMax + doi.Y, DoiX = h.Doi.X + doi.X, DoiY = h.Doi.Y + doi.Y, Moc = dsMoc,
                });
            }
        }

        /// <summary>Các hình khoanh trích chi tiết được của một tờ.</summary>
        public static IEnumerable<HinhTrenTo> CacHinh(ToBanVe to) => to.Hinh is { } h ? new[] { new HinhTrenTo(to.Ten, h, 1, new Diem(0, 0), null) } : to.HinhCon;

        /// <summary>Hình chứa điểm đã bấm và đoạn hình đó đã bị dời từ lúc vẽ. Null nếu điểm không nằm trong hình nào, hoặc hình đã bị xoá.</summary>
        /// <param name="viTri">Vị trí hiện nay của đối tượng theo mã; null nếu đã xoá.</param>
        public (HinhDaVe Hinh, Diem Lech)? Tim(Diem p, Func<string, Diem?> viTri)
        {
            (HinhDaVe, Diem)? tot = null; double nho = double.MaxValue;
            foreach (var h in Hinh)
            {
                if (LechCua(h, viTri) is not { } l) continue;
                if (p.X < h.X0 + l.X || p.X > h.X1 + l.X || p.Y < h.Y0 + l.Y || p.Y > h.Y1 + l.Y) continue;
                double dt = (h.X1 - h.X0) * (h.Y1 - h.Y0);
                if (dt < nho) { nho = dt; tot = (h, l); }
            }
            return tot;
        }

        /// <summary>Nén thành chữ (chỉ chữ cái, chữ số, + / =) để cất trong bản vẽ.</summary>
        public string Dong()
        {
            using var ra = new MemoryStream();
            using (var z = new GZipStream(ra, CompressionLevel.Optimal)) { var b = Encoding.UTF8.GetBytes(JsonTuyChon.Ghi(this)); z.Write(b, 0, b.Length); }
            return Convert.ToBase64String(ra.ToArray());
        }

        /// <summary>Đọc lại chuỗi của <see cref="Dong"/>; null nếu hỏng.</summary>
        public static SoTrich? Mo(string s)
        {
            try
            {
                using var z = new GZipStream(new MemoryStream(Convert.FromBase64String(s)), CompressionMode.Decompress);
                using var doc = new StreamReader(z, Encoding.UTF8);
                return JsonTuyChon.Doc<SoTrich>(doc.ReadToEnd());
            }
            catch (Exception ex) when (ex is FormatException or InvalidDataException or System.Text.Json.JsonException) { return null; }
        }

        /// <summary>Độ dời được nhiều mốc cùng cho nhất: người dùng sửa một vài nét thì không ảnh hưởng.</summary>
        private static Diem? LechCua(HinhDaVe h, Func<string, Diem?> viTri)
        {
            var d = h.Moc.Select(m => viTri(m.Ma) is { } v ? new Diem(v.X - m.X, v.Y - m.Y) : (Diem?)null).Where(v => v != null).Select(v => v!.Value).ToList();
            if (d.Count == 0) return null;
            return d.OrderByDescending(a => d.Count(b => (a - b).DoDai < 1)).First();
        }
    }
}
