using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Một bước dựng (cho ẩn hiện theo nhóm và video nhà dựng dần): tên + các tiền tố của tham số NX_Nhom.</summary>
    public sealed class BuocDung
    {
        public int So { get; }
        public string Ten { get; }
        public IReadOnlyList<string> TienTo { get; }
        public BuocDung(int so, string ten, params string[] tienTo) { So = so; Ten = ten; TienTo = tienTo; }

        /// <summary>Các bước theo thứ tự thi công. Tiền tố không chồng nhau: mỗi nhóm thuộc đúng một bước.</summary>
        public static readonly IReadOnlyList<BuocDung> DanhSach = new[]
        {
            new BuocDung(1, "Móng", "KC-MONG", "KC-CO-MONG", "KC-COC", "KC-GIANG-MONG"),
            new BuocDung(2, "Cột", "KC-COT"),
            new BuocDung(3, "Kèo, dầm", "KC-KEO", "KC-DAM", "KC-NOC-GIO", "KC-CHAN-CUOI-RAY", "KC-CHAN-MAI"),
            new BuocDung(4, "Xà gồ, giằng", "KC-XA-GO", "KC-GIANG-MAI", "KC-GIANG-COT", "KC-THANH-CHONG"),
            new BuocDung(5, "Nền, sàn, cầu thang", "KT-NEN", "KC-SAN", "KC-DOC-XE", "KT-CAU-THANG", "KT-LAN-CAN"),
            new BuocDung(6, "Tường", "KT-TUONG", "KT-VACH"),
            new BuocDung(7, "Cửa, mặt tiền", "KT-CUA", "KT-MAT-TIEN"),
            new BuocDung(8, "Mái", "KT-MAI", "KT-NOC-GIO"),
            new BuocDung(9, "Trần, đèn, thiết bị, phòng", "KT-TRAN", "KT-DEN", "KT-VE-SINH", "KT-PHONG"),
        };

        public static IEnumerable<BuocDung> Cua(string nhom) =>
            DanhSach.Where(b => b.TienTo.Any(t => nhom.StartsWith(t, StringComparison.Ordinal)));
    }
}
