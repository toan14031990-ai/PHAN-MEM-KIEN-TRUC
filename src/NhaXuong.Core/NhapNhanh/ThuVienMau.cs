using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Core.NhapNhanh
{
    public sealed class MauXuong
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string MoTa { get; set; } = "";
        public ThongSoNhanh ThongSo { get; set; } = new();
    }

    /// <summary>Thư viện mẫu nhà xưởng chọn nhanh: chọn mẫu là nạp sẵn các ô nhập nhanh. Mặc định nhúng trong Core (<c>CauHinh/thu_vien_mau.json</c>).</summary>
    public sealed class ThuVienMau
    {
        public string GhiChu { get; set; } = "";
        public List<MauXuong> Mau { get; set; } = new();

        public static ThuVienMau MacDinh()
        {
            using var s = typeof(ThuVienMau).Assembly.GetManifestResourceStream("NhaXuong.Core.CauHinh.thu_vien_mau.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên thu_vien_mau.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<ThuVienMau>(r.ReadToEnd());
        }

        public static ThuVienMau DocTep(string duongDan) => JsonTuyChon.Doc<ThuVienMau>(File.ReadAllText(duongDan));

        /// <summary>Tìm mẫu theo mã (không phân biệt hoa thường); trả null nếu không có.</summary>
        public MauXuong? Tim(string ma) => Mau.FirstOrDefault(m => string.Equals(m.Ma, ma?.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
