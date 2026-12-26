using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.KiemTra
{
    public enum MucDo { ThongTin, CanhBao, Loi }

    /// <summary>Một thông báo gắn với một ô dữ liệu, chỉ rõ đường dẫn JSON (ví dụ khoiNha.nhip[1]).</summary>
    public sealed record ThongBao(MucDo MucDo, string DuongDan, string NoiDung)
    {
        public override string ToString()
        {
            var nhan = MucDo switch { MucDo.Loi => "LỖI", MucDo.CanhBao => "CẢNH BÁO", _ => "THÔNG TIN" };
            return string.IsNullOrEmpty(DuongDan) ? $"[{nhan}] {NoiDung}" : $"[{nhan}] Ô '{DuongDan}': {NoiDung}";
        }
    }

    public sealed class DanhSachThongBao : List<ThongBao>
    {
        public bool CoLoi => this.Any(t => t.MucDo == MucDo.Loi);
        public void Loi(string duongDan, string noiDung) => Add(new ThongBao(MucDo.Loi, duongDan, noiDung));
        public void CanhBao(string duongDan, string noiDung) => Add(new ThongBao(MucDo.CanhBao, duongDan, noiDung));
        public void ThongTin(string duongDan, string noiDung) => Add(new ThongBao(MucDo.ThongTin, duongDan, noiDung));
    }

    public static class DinhDang
    {
        /// <summary>Đổi mm sang chuỗi mét kiểu Việt Nam: 7500 → "7,5 m".</summary>
        public static string Met(double mm) => (mm / 1000.0).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " m";
        public static string Mm(double mm) => mm.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " mm";
        public static string So(double v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
