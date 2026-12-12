using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.KiemTra;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Cột phụ khối văn phòng: khi văn phòng chiếm trọn một nhịp khung lớn (vd. 24 m), dầm sàn không thể vượt cả nhịp
    /// và tải sàn nhiều tầng không nên dồn lên cột khung thép. Tự thêm trục phụ dọc trong nhịp đó (chia đều theo bước cột hồi
    /// để thẳng hàng cột hồi), các giao trục trong văn phòng sẽ có cột BTCT văn phòng (<see cref="BoTriCot"/>, bước 3).
    /// </summary>
    public static class CotPhuVanPhong
    {
        /// <summary>Thêm trục phụ vào <c>ct.KhoiNha.TrucPhu</c>; trả về true nếu đã thêm (cần dựng lại lưới trục).</summary>
        public static bool TuDong(CongTrinh ct, LuoiTruc luoi, QuyTacThietKe qt, QuyTacKienTruc qkt, DanhSachThongBao tb)
        {
            var vp = ct.KhoiVanPhong;
            if (vp == null || !qkt.VanPhong.TuDongCotPhu || qkt.VanPhong.NhipDamToiDa <= 0) return false;
            var c = luoi.Tim(vp.TuTrucDoc); var d = luoi.Tim(vp.DenTrucDoc);
            if (c == null || d == null) return false;
            double y0 = Math.Min(c.ToaDo, d.ToaDo), y1 = Math.Max(c.ToaDo, d.ToaDo);
            var k = ct.KhoiNha;
            double buocHoi = k.BuocCotHoiToiDa ?? qt.LayBuocCotHoiToiDa(k.LoaiKhung);
            double max = qkt.VanPhong.NhipDamToiDa;
            var chinh = luoi.TrucDocChinh.ToList();
            bool them = false;
            for (int j = 0; j + 1 < chinh.Count; j++)
            {
                var a = chinh[j]; var b = chinh[j + 1];
                if (a.ToaDo < y0 - 1 || b.ToaDo > y1 + 1) continue;
                double nhip = b.ToaDo - a.ToaDo;
                if (nhip <= max + 1) continue;
                // đã có trục phụ trong nhịp (người dùng khai báo) → tôn trọng khai báo
                if (luoi.TrucDoc.Any(t => t.LaTrucPhu && t.ToaDo > a.ToaDo + 1 && t.ToaDo < b.ToaDo - 1)) continue;
                int n = (int)Math.Ceiling(nhip / buocHoi - 1e-9);
                if (nhip / n > max + 1) n = (int)Math.Ceiling(nhip / max - 1e-9);
                if (n < 2) continue;
                for (int m = 1; m < n; m++)
                    k.TrucPhu.Add(new TrucPhu { Phuong = PhuongTruc.Doc, SauTruc = a.Ten, KhoangCach = Math.Round(nhip * m / n) });
                tb.ThongTin("khoiVanPhong", $"Văn phòng chiếm nhịp {a.Ten}–{b.Ten} = {DinhDang.Met(nhip)} > nhịp dầm sàn tối đa {DinhDang.Met(max)}: " +
                    $"tự thêm {n - 1} trục phụ dọc (cột BTCT văn phòng cách {DinhDang.Met(nhip / n)}, thẳng hàng cột hồi) để sàn văn phòng không treo lên cột khung thép. " +
                    "Tắt bằng kien_truc.json › vanPhong.tuDongCotPhu, hoặc khai báo khoiNha.trucPhu.");
                them = true;
            }
            return them;
        }
    }
}
