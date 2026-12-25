using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NhaXuong.DuToan.MoHinh.CauHinh;

namespace NhaXuong.DuToan.MoHinh.TienDo
{
    /// <summary>Cấu hình tiến độ thi công (<c>tien_do.json</c>): lịch làm việc, trình tự công việc, tổ đội, máy. Mọi số trong tệp là giả thiết, sửa được.</summary>
    public sealed class CauHinhTienDo
    {
        public const string TenTep = "tien_do.json";

        public string GhiChu { get; set; } = "";
        public int GioMoiNgay { get; set; } = 8;
        public bool LamChuNhat { get; set; }
        /// <summary>Nhà rộng hơn số m² này thì số tổ, số máy tối đa nhân thêm (tối đa gấp 3).</summary>
        public double SoMayToiDaTheoM2 { get; set; } = 5000;
        public List<NgayLe> NghiCoDinh { get; set; } = new();
        public List<string> MungMotTet { get; set; } = new();
        public int NghiTetTruoc { get; set; } = 7;
        public int NghiTetSau { get; set; } = 7;
        public List<string> GioTo { get; set; } = new();
        public List<CongTheoMau> CongThieuDinhMuc { get; set; } = new();
        public List<GiaiDoanCh> GiaiDoan { get; set; } = new();
        public List<CongViecCh> CongViec { get; set; } = new();

        public sealed class NgayLe { public string Ngay { get; set; } = ""; public string Ten { get; set; } = ""; }
        public sealed class CongTheoMau { public string Mau { get; set; } = ""; public double Cong { get; set; } }
        public sealed class GiaiDoanCh { public string Ma { get; set; } = ""; public string Ten { get; set; } = ""; }

        /// <summary>Điều kiện chọn dòng khối lượng: mọi biểu thức có khai đều phải khớp (hạng mục, mô tả, dòng diễn giải).</summary>
        public sealed class ChonDong { public string? HangMuc { get; set; } public string? Mau { get; set; } public string? DienGiai { get; set; }
            /// <summary>Khối lượng ở cao độ mái: xếp sau tầng trên cùng, tên việc ghi "mái".</summary>
            public bool Mai { get; set; }
        }

        /// <summary>Giá trị thay khi là nhà khung bê tông nhiều tầng: cột, dầm, sàn tách riêng cốt thép, ván khuôn, đổ bê tông.</summary>
        public sealed class ThayBtctCh { public string? Ten { get; set; } public int? SoToToiDa { get; set; } public int? MucTieuNgay { get; set; } }

        public sealed class MayChinhCh { public string Ten { get; set; } = ""; public string Ma { get; set; } = ""; public int ToiDa { get; set; } = 1; }
        public sealed class MayKemCh { public string Ten { get; set; } = ""; public int SoLuong { get; set; } = 1; }

        /// <summary>
        /// Quan hệ với việc trước. <c>goiDau</c>: bắt đầu khi việc trước xong phần này và kết thúc sau việc trước một ngày;
        /// <c>ss</c>: bắt đầu sau khi việc trước bắt đầu n ngày; còn lại: việc trước xong, chờ thêm <c>tre</c> ngày làm việc.
        /// </summary>
        public sealed class TruocCh
        {
            public string Ma { get; set; } = "";
            /// <summary>Việc trước chia tầng: cung (mặc định) | truoc (tầng dưới) | sau (tầng trên) | dau | cuoi.</summary>
            public string? Tang { get; set; }
            /// <summary>
            /// Điều kiện áp dụng: trống = luôn; <c>khungBtct</c> = khung chính bê tông (nhà khung thép có khối văn phòng bê tông thì kèo, mái không chờ khối đó);
            /// <c>khungBtctHoacXuong1Tang</c> = thêm nhà xưởng một tầng, khi đó sàn tầng chỉ có ở khối văn phòng;
            /// <c>btctNhieuTang</c> = khung chính bê tông từ 2 tầng, <c>khongBtctNhieuTang</c> = ngược lại.
            /// </summary>
            public string? ChiKhi { get; set; }
            /// <summary>Chỉ áp dụng cho phần việc ở tầng 1.</summary>
            public bool ChiTang1 { get; set; }
            public double? GoiDau { get; set; }
            public int? Ss { get; set; }
            public int Tre { get; set; }
        }

        public sealed class CongViecCh
        {
            public string Ma { get; set; } = "";
            public string GiaiDoan { get; set; } = "";
            /// <summary>Điều kiện có công việc này, như ở <see cref="TruocCh.ChiKhi"/>.</summary>
            public string? ChiKhi { get; set; }
            public ThayBtctCh? BtctNhieuTang { get; set; }
            /// <summary>Tên hiện trên bảng; " tầng {tang}" được bỏ khi công việc không chia tầng.</summary>
            public string Ten { get; set; } = "";
            public string ToDoi { get; set; } = "";
            public int NguoiMoiTo { get; set; } = 10;
            public int SoToToiDa { get; set; } = 1;
            public int MucTieuNgay { get; set; } = 10;
            /// <summary>Năng suất thực tế so với định mức (1 = đúng định mức).</summary>
            public double HeSoNangSuat { get; set; } = 1;
            public List<ChonDong> Chon { get; set; } = new();
            /// <summary>Dòng dùng làm khối lượng hiện trên bảng (biểu thức trên mô tả).</summary>
            public string? KlChinh { get; set; }
            public MayChinhCh? MayChinh { get; set; }
            public List<MayKemCh> MayKem { get; set; } = new();
            public List<TruocCh> Truoc { get; set; } = new();
            public bool TheoTang { get; set; }
            public int TuTang { get; set; } = 1;
            /// <summary>Việc không có khối lượng: số ngày ấn định, hoặc công tính theo diện tích.</summary>
            public int? Ngay { get; set; }
            /// <summary>Việc ấn định số ngày, lặp lại theo từng tầng của công việc này (bảo dưỡng theo từng đợt đổ bê tông).</summary>
            public string? TheoViec { get; set; }
            public double CongTheoM2San { get; set; }
            public double CongTheoM2Nen { get; set; }
            public double CongTheoM2Vach { get; set; }
            /// <summary>Làm tại nhà máy hoặc văn phòng: không cộng vào nhân lực công trường.</summary>
            public bool TaiXuong { get; set; }

            internal CongViecCh ChoBtctNhieuTang()
            {
                if (BtctNhieuTang is not { } t) return this;
                var c = (CongViecCh)MemberwiseClone();
                c.Ten = t.Ten ?? Ten; c.SoToToiDa = t.SoToToiDa ?? SoToToiDa; c.MucTieuNgay = t.MucTieuNgay ?? MucTieuNgay;
                return c;
            }

            [JsonIgnore] public bool KhongKhoiLuong => Ngay != null || CongTheoM2San > 0 || CongTheoM2Nen > 0 || CongTheoM2Vach > 0;
        }

        private static readonly JsonSerializerOptions Json = new()
        {
            PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true,
            ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        public static CauHinhTienDo MacDinh() => Doc(CauHinhDuToanKt.DocTaiNguyen(TenTep), TenTep);
        public static CauHinhTienDo DocTep(string p) => Doc(File.ReadAllText(p), Path.GetFileName(p));

        internal static CauHinhTienDo Doc(string json, string ten)
        {
            CauHinhTienDo c;
            try { c = JsonSerializer.Deserialize<CauHinhTienDo>(json, Json) ?? throw new FormatException($"'{ten}' trống."); }
            catch (JsonException ex) { throw new FormatException($"'{ten}' sai cú pháp JSON: {ex.Message}", ex); }
            if (c.GioMoiNgay is < 1 or > 24) throw new FormatException($"'{ten}': gioMoiNgay phải từ 1 đến 24.");
            var gd = new HashSet<string>(c.GiaiDoan.Select(g => g.Ma));
            var ma = new HashSet<string>();
            foreach (var v in c.CongViec)
            {
                if (!ma.Add(v.Ma)) throw new FormatException($"'{ten}': công việc '{v.Ma}' khai hai lần.");
                if (!gd.Contains(v.GiaiDoan)) throw new FormatException($"'{ten}': công việc '{v.Ma}' có giai đoạn '{v.GiaiDoan}' chưa khai.");
                if (v.NguoiMoiTo < 1 || v.SoToToiDa < 1 || v.MucTieuNgay < 1 || v.HeSoNangSuat <= 0 || v.Ngay is < 1 || v.MayChinh is { ToiDa: < 1 })
                    throw new FormatException($"'{ten}': công việc '{v.Ma}' cần số người, số tổ, số máy, số ngày và hệ số năng suất lớn hơn 0.");
            }
            const string DieuKien = "khungBtct khungBtctHoacXuong1Tang btctNhieuTang khongBtctNhieuTang";
            foreach (var v in c.CongViec)
            {
                if (v.ChiKhi != null && !DieuKien.Split(' ').Contains(v.ChiKhi)) throw new FormatException($"'{ten}': công việc '{v.Ma}': không hiểu chiKhi '{v.ChiKhi}'.");
                if (v.TheoViec != null && !ma.Contains(v.TheoViec)) throw new FormatException($"'{ten}': công việc '{v.Ma}' lặp theo '{v.TheoViec}' nhưng không có công việc đó.");
                if (v.BtctNhieuTang is { SoToToiDa: < 1 } or { MucTieuNgay: < 1 }) throw new FormatException($"'{ten}': công việc '{v.Ma}': số tổ, số ngày ở btctNhieuTang phải lớn hơn 0.");
                foreach (var t in v.Truoc)
                {
                    if (!ma.Contains(t.Ma)) throw new FormatException($"'{ten}': công việc '{v.Ma}' đứng sau '{t.Ma}' nhưng không có công việc đó.");
                    if (t.ChiKhi != null && !DieuKien.Split(' ').Contains(t.ChiKhi)) throw new FormatException($"'{ten}': '{v.Ma}' sau '{t.Ma}': không hiểu chiKhi '{t.ChiKhi}'.");
                    if (t.GoiDau is <= 0 or > 1) throw new FormatException($"'{ten}': '{v.Ma}' sau '{t.Ma}': goiDau phải lớn hơn 0 và không quá 1.");
                }
            }
            return c;
        }

        /// <summary>Các ngày nghỉ (lễ, Tết) từ năm khởi công, kèm tên, đã sắp theo ngày.</summary>
        public List<(DateTime Ngay, string Ten)> NgayNghi(int tuNam, int soNam)
        {
            var kq = new SortedDictionary<DateTime, string>();
            void Them(DateTime d, string ten) { if (d.Year >= tuNam && d.Year < tuNam + soNam && !kq.ContainsKey(d)) kq[d] = ten; }
            foreach (var s in MungMotTet)
            {
                var m = DocNgay(s);
                for (int i = -NghiTetTruoc; i < NghiTetSau; i++) Them(m.AddDays(i), "Tết Nguyên đán");
            }
            foreach (var s in GioTo) Them(DocNgay(s), "Giỗ Tổ Hùng Vương");
            for (int n = tuNam; n < tuNam + soNam; n++)
                foreach (var l in NghiCoDinh) Them(DocNgay(n.ToString("0000", CultureInfo.InvariantCulture) + "-" + l.Ngay), l.Ten);
            return kq.Select(x => (x.Key, x.Value)).ToList();
        }

        private static DateTime DocNgay(string s) =>
            DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d
                : throw new FormatException($"{TenTep}: ngày '{s}' phải viết dạng năm-tháng-ngày, ví dụ 2027-02-06.");
    }
}
