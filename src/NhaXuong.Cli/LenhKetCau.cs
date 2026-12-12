using System;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Cli
{
    /// <summary>In tóm tắt mô hình kết cấu (khung, móng, kiểm tra) ra màn hình.</summary>
    public static class TomTatKetCau
    {
        public static void In(MoHinhDaDung m)
        {
            var kc = m.KetCau;
            Console.WriteLine($"=> KẾT CẤU ({(kc.VatLieuKhung == VatLieuKc.Thep ? "khung thép" : "khung BTCT")}): {kc.KhungNgang.Count} khung ngang, chân cột {(kc.ChanCot == LienKetGoi.Ngam ? "ngàm" : "khớp")}; cột {kc.CotBien.Ten} / {kc.CotGiua.Ten}, kèo {kc.Keo.Ten}" + (kc.Nach != kc.Keo ? $", nách {kc.Nach.Ten} dài {kc.NachDai:0}" : ""));
            var k = kc.KhungDienHinh;
            Console.WriteLine($"   Khung điển hình {k.Ten}: {k.Nut.Count} nút, {k.Thanh.Count} thanh, {k.Vai.Count} vai cột{(k.MoiNoi.Count > 0 ? "; mối nối kèo tại Y = " + string.Join(", ", k.MoiNoi.Select(y => y.ToString("0"))) : "; dầm mái liền nhịp")}");
            Console.WriteLine($"   Xà gồ mái {kc.XaGoMai.Ten}: {kc.XaGoMaiDs.Count} hàng; xà gồ tường {kc.XaGoTuong.Ten}: {kc.XaGoTuongDs.Count} hàng; khoang giằng: {kc.KhoangGiang.Count}; giằng mái {kc.GiangMaiDs.Count} thanh, giằng cột {kc.GiangCotDs.Count} thanh");
            foreach (var t in kc.LoaiMong)
                Console.WriteLine($"   Móng {t.Ma} ({t.Loai}) {t.Bx:0}x{t.By:0}x{t.H:0}, cổ {t.CoBx:0}x{t.CoBy:0}, {t.SoLuong} cái" + (t.Coc.Count > 0 ? $", {t.Coc.Count} cọc" : "") + $" – {t.CanCu}");
            if (kc.DamVanPhong.Count > 0) Console.WriteLine($"   Văn phòng: {kc.SanVanPhong.Count} sàn dày {kc.SanDay:0}, {kc.DamVanPhong.Count} dầm {kc.TenTietDienVanPhong}");
            Console.WriteLine($"   Thép hình ≈ {kc.ThongKeThepHinh.Sum(d => d.TongKg) / 1000:0.0} t; cốt thép ≈ {kc.ThongKeCotThep.Sum(d => d.TongKg) / 1000:0.0} t{(kc.TietDienDaTinh ? " (tiết diện đã tính)" : " (sơ bộ)")}");
            foreach (var (dat, nd) in kc.KiemTra) Console.WriteLine($"   [{(dat ? "ĐẠT" : "XEM LẠI")}] {nd}");
        }
    }
}
