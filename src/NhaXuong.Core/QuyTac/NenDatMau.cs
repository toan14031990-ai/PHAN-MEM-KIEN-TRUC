using System.Collections.Generic;
using System.IO;
using System.Text;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Nền đất mẫu của một khu vực (nen_dat_mau.json), dùng thiết kế sơ bộ khi chưa có báo cáo khảo sát.</summary>
    public sealed class NenDatMau
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public DiaChatKhaiBao DiaChat { get; set; } = new();

        private sealed class Tep { public List<NenDatMau> Mau { get; set; } = new(); }

        /// <summary>Đọc mới mỗi lần gọi, nên người gọi sửa số liệu thoải mái.</summary>
        public static List<NenDatMau> DanhSach()
        {
            using var s = typeof(NenDatMau).Assembly.GetManifestResourceStream("NhaXuong.Core.CauHinh.nen_dat_mau.json")!;
            using var r = new StreamReader(s, Encoding.UTF8);
            return JsonTuyChon.Doc<Tep>(r.ReadToEnd()).Mau;
        }
    }
}
