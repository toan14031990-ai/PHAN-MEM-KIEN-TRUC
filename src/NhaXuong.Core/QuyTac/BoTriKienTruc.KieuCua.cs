using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Số cánh, vật liệu, chiều mở, bên bản lề của cửa đi theo lựa chọn của người dùng (kienTruc.mauCua.cuaDi cho cả nhà, kienTruc.kieuCua cho từng cửa).</summary>
    public sealed partial class BoTriKienTruc
    {
        private const string NguonCuaChinhVp = " (cửa chính mặt tiền)";
        private readonly HashSet<string> _daNhacKieu = new();
        private void NhacKieu(string o, string chu, bool canhBao)
        {
            if (!_daNhacKieu.Add(chu)) return;
            if (canhBao) _tb.CanhBao(o, chu); else _tb.ThongTin(o, chu);
        }

        /// <summary>Áp kiểu lên cửa đi tự bố trí. Chạy trước chỗ sửa tay: cửa đã sửa tay hoặc khai báo mang kiểu của riêng nó.</summary>
        private void ApKieuCua()
        {
            var dem = new Dictionary<(string, int), int>();
            var chung = _kt.MauCua.CuaDi;
            foreach (var c in _kq.Cua.Where(c => c.TuDong && c.MoQuay))
            {
                int thu = dem.TryGetValue((c.Nguon, c.Tang), out var d) ? d + 1 : 1;
                dem[(c.Nguon, c.Tang)] = thu;
                c.Khoa = c.SoThuTu is { } so ? $"thoat/{so.Truc}/{so.Thu}" : $"{c.Nguon}/T{c.Tang}/{thu}";
                var k = _kt.KieuCua.FirstOrDefault(x => x.Cua == c.Khoa);
                bool xuong = c.SoThuTu != null, thang = c.GanBuongThang, rieng = c.LaLoiVao || c.Nguon.EndsWith(NguonCuaChinhVp, StringComparison.Ordinal);
                var huongGoc = c.HuongMo;
                string o = k != null ? $"kienTruc.kieuCua[{_kt.KieuCua.IndexOf(k)}]" : "kienTruc.mauCua.cuaDi";
                var canh = k?.SoCanh ?? (xuong || thang ? chung.SoCanh : null);
                if (canh is { } sc)
                {
                    if (c.SoCanhBlock is int block) { if (block >= 2 != (sc == SoCanhCua.HaiCanh)) NhacKieu(o, $"Cửa đi đang dùng block CAD riêng có {block} cánh nên số cánh theo block. Muốn chọn số cánh thì bỏ block ở ô \"Tệp CAD chứa block cửa\".", false); }
                    else c.DatSoCanh(sc);
                }
                if ((k?.HuongMo ?? (xuong ? chung.HuongMo : null)) is { } hm) c.HuongMo = hm;
                if ((k?.BanLe ?? (xuong ? chung.BanLe : null)) is { } bl) c.BanLe = bl;
                var chat = k?.ChatLieu ?? (rieng ? null : chung.ChatLieu);
                if (chat != null && c.PhaiChongChay && chat != ChatLieuCua.ThepChongChay)
                {
                    if (k?.ChatLieu != null) NhacKieu(o, $"Cửa buồng thang ({c.ViTri}) là cửa ngăn cháy nên giữ thép chống cháy, không đổi sang {CuaDinhVi.TenChatLieu(chat.Value)}.", true);
                }
                else if (chat != null && !c.PhaiChongChay) c.ChatLieu = chat;
                if (canh != null || chat != null || c.HuongMo != huongGoc) c.GhiLaiVatLieu();

                if (canh != null) NhacBeRong(c, o);
                if (c.Loai == LoaiCua.CuaThoatHiem && c.HuongMo != huongGoc)
                    NhacKieu(o, "Có cửa thoát nạn đang mở ngược chiều thoát nạn. QCVN 06:2022/BXD, điều 3.2.10 yêu cầu mở theo chiều từ trong nhà ra, trừ phòng không quá 15 người.", true);
            }
            foreach (var k in _kt.KieuCua.Where(k => !_kq.Cua.Any(c => c.Khoa == k.Cua)))
                NhacKieu("kienTruc.kieuCua", "Có cửa đã chọn kiểu riêng nhưng nhà hiện không còn cửa đó; kiểu vẫn được giữ, cửa có lại thì áp dụng.", false);
        }

        private void NhacBeRong(CuaDinhVi c, string o)
        {
            if (c.HaiCanh && c.Rong < 1200) NhacKieu(o, $"Cửa 2 cánh rộng {c.Rong:0} mm thì mỗi cánh chỉ khoảng {(c.Rong - 100) / 2:0} mm. Nên mở rộng cửa từ 1200 mm hoặc dùng 1 cánh.", false);
            if (!c.HaiCanh && c.Rong > 1300) NhacKieu(o, $"Cửa 1 cánh rộng {c.Rong:0} mm: cánh to và nặng, nên dùng 2 cánh.", true);
        }
    }
}
