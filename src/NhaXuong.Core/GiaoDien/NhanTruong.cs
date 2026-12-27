using System;
using System.Collections.Generic;
using System.IO;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Core.GiaoDien
{
    /// <summary>Nhãn tiếng Việt của một ô: nhãn hiển thị, đơn vị, gợi ý (tooltip).</summary>
    public sealed class MoTaTruong
    {
        public string Nhan { get; set; } = "";
        public string DonVi { get; set; } = "";
        public string GoiY { get; set; } = "";
    }

    /// <summary>Một trang (tab) của hộp thoại: các nhóm ô theo đường dẫn; <see cref="ChiGom"/> / <see cref="BoQua"/> lọc ô con trực tiếp.</summary>
    public sealed class TrangHopThoai
    {
        public string Ten { get; set; } = "";
        public List<NhomTrang> Nhom { get; set; } = new();
        /// <summary>Các ô chính đặt riêng ở đầu trang (chữ, ô to, màu nổi bật), ví dụ chiều dài, chiều rộng, chiều cao nhà.</summary>
        public List<string> NoiBat { get; set; } = new();
        /// <summary>Đối tượng tuỳ chọn có ô đánh dấu "CÓ …" to ở đầu trang (vd "khoiVanPhong").</summary>
        public string? CoKhaiBao { get; set; }
        /// <summary>Thêm vào khung ô chính: ô "Số tầng" và một ô chiều cao cho từng tầng 1…n (ghi vào khoiNha.nhieuTang và khoiNha.caoDoDinhCot).</summary>
        public bool NhapTang { get; set; }
    }

    public sealed class NhomTrang
    {
        public string DuongDan { get; set; } = "";
        public List<string>? ChiGom { get; set; }
        /// <summary>Mở trang là hiện sẵn các ô, không cần đánh dấu "Có khai báo" (đối tượng còn trống được tạo rỗng, kết quả như chưa khai).</summary>
        public bool HienSan { get; set; }
        public List<string>? BoQua { get; set; }
    }

    /// <summary>
    /// Giao diện gọn: một trang duy nhất chỉ có các ô cơ bản, mở lên là thấy. Các ô khác vẫn nằm ở <see cref="NhanTruong.Trang"/>
    /// (nút "Thông số đầy đủ"). Muốn đưa thêm ô ra trang gọn: thêm một dòng đường dẫn vào <c>trangGon</c> của nhan_truong.json, không sửa mã.
    /// </summary>
    public sealed class TrangGon
    {
        public List<NhomGon> Nhom { get; set; } = new();
    }

    public sealed class NhomGon
    {
        public string Ten { get; set; } = "";
        /// <summary>Khung to đầu trang: thêm loại cột, số tầng và chiều cao từng tầng.</summary>
        public bool NhapTang { get; set; }
        /// <summary>Khung chỉ dùng cho nhà xưởng.</summary>
        public bool ChiXuong { get; set; }
        public List<DongGon> Dong { get; set; } = new();
    }

    /// <summary>Một dòng của trang gọn: nhãn và một hoặc nhiều ô đơn đặt cạnh nhau (rộng × cao).</summary>
    public sealed class DongGon
    {
        /// <summary>Bỏ trống: lấy nhãn của ô đầu tiên.</summary>
        public string Nhan { get; set; } = "";
        /// <summary>Dấu giữa hai ô cạnh nhau.</summary>
        public string Ngan { get; set; } = "×";
        /// <summary>Dòng chỉ dùng cho nhà xưởng, ẩn khi thiết kế nhà văn phòng đứng riêng.</summary>
        public bool ChiXuong { get; set; }
        public List<string> O { get; set; } = new();
    }

    /// <summary>
    /// Bảng nhãn tiếng Việt cho mọi ô của mô hình (<c>CauHinh/nhan_truong.json</c>): khoá là đường dẫn bỏ chỉ số
    /// (<c>cauTruc[].sucNang</c>), nhãn của giá trị lựa chọn (<c>LoaiKhung.ThepTienChe</c> → "Thép tiền chế"), ô ẩn, và cách chia trang
    /// của hộp thoại. Công ty có thể chép tệp này để đổi nhãn / thứ tự trang. Có test bảo đảm mọi ô và mọi lựa chọn đều có nhãn.
    /// </summary>
    public sealed class NhanTruong
    {
        public string GhiChu { get; set; } = "";
        public Dictionary<string, MoTaTruong> Truong { get; set; } = new();
        public Dictionary<string, string> LuaChon { get; set; } = new();
        public List<string> An { get; set; } = new();
        public List<TrangHopThoai> Trang { get; set; } = new();
        public TrangGon TrangGon { get; set; } = new();

        private HashSet<string>? _an;

        public static NhanTruong MacDinh()
        {
            using var s = typeof(NhanTruong).Assembly.GetManifestResourceStream("NhaXuong.Core.CauHinh.nhan_truong.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên nhan_truong.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<NhanTruong>(r.ReadToEnd());
        }

        public static NhanTruong DocTep(string duongDan) => JsonTuyChon.Doc<NhanTruong>(File.ReadAllText(duongDan));

        public bool CoNhan(string mau) => Truong.ContainsKey(mau) || mau.EndsWith("[]", StringComparison.Ordinal);

        public string Nhan(string mau, string khoa)
        {
            if (Truong.TryGetValue(mau, out var m) && m.Nhan != "") return m.Nhan;
            if (mau.EndsWith("[]", StringComparison.Ordinal)) return "Mục " + khoa;
            return khoa;
        }

        public string DonVi(string mau) => Truong.TryGetValue(mau, out var m) ? m.DonVi : "";
        public string GoiY(string mau) => Truong.TryGetValue(mau, out var m) ? m.GoiY : "";

        public bool LaAn(string mau)
        {
            _an ??= new HashSet<string>(An, StringComparer.Ordinal);
            return _an.Contains(mau);
        }

        public bool CoNhanLuaChon(Type kieu, string ma) => LuaChon.ContainsKey(kieu.Name + "." + ma);
        public string NhanLuaChon(Type kieu, string ma) => LuaChon.TryGetValue(kieu.Name + "." + ma, out var n) ? n : ma;
    }
}
