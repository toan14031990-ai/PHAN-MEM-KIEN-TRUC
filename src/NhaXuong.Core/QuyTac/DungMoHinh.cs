using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Kết quả dựng mô hình: lưới trục, cột, khe nhiệt đã xác định từ dữ liệu nhập và quy tắc. Mọi bản vẽ đọc từ đây.</summary>
    public sealed class MoHinhDaDung
    {
        public CongTrinh CongTrinh { get; init; } = new();
        public QuyTacThietKe QuyTac { get; init; } = new();
        public LuoiTruc LuoiTruc { get; init; } = new();
        public List<double> BuocCot { get; init; } = new();
        public List<CotDinhVi> Cot { get; init; } = new();
        public List<KheNhietDinhVi> KheNhiet { get; init; } = new();
        public GioiHanKheNhiet? GioiHanKheNhiet { get; init; }
        public QuyTacKienTruc QuyTacKienTruc { get; init; } = new();
        /// <summary>Phần kiến trúc: tường, cửa, phòng, nền, ký hiệu (mốc 2).</summary>
        public MoHinhKienTruc KienTruc { get; init; } = new();
    }

    public sealed class KetQuaDung
    {
        public MoHinhDaDung? MoHinh { get; init; }
        public DanhSachThongBao ThongBao { get; init; } = new();
        public bool ThanhCong => MoHinh != null && !ThongBao.CoLoi;
    }

    public static class DungMoHinh
    {
        public static KetQuaDung Dung(CongTrinh ct, QuyTacThietKe? qt = null, QuyTacKienTruc? qkt = null)
        {
            qt ??= QuyTacThietKe.MacDinh();
            qkt ??= QuyTacKienTruc.MacDinh();
            var tb = KiemTraNhapLieu.KiemTra(ct, qt);
            if (tb.CoLoi) return new KetQuaDung { ThongBao = tb };

            var k = ct.KhoiNha;
            List<double> buoc;
            if (k.BuocCot != null && k.BuocCot.Count > 0)
            {
                buoc = k.BuocCot.ToList();
                ChiaBuoc.KiemTraQuyChuan(buoc, qt, "khoiNha.buocCot", tb);
            }
            else
            {
                buoc = ChiaBuoc.ChiaDeu(k.ChiaBuoc!.ChieuDaiTong, k.ChiaBuoc.BuocMongMuon);
                tb.ThongTin("khoiNha.chiaBuoc", $"Chia {DinhDang.Met(k.ChiaBuoc.ChieuDaiTong)} thành {buoc.Count} bước × {DinhDang.Met(buoc[0])}.");
                if (!ChiaBuoc.LaQuyChuan(buoc[0], qt) || !ChiaBuoc.LaBoiSo(buoc[0], qt.BuocCotBoiSo))
                    ChiaBuoc.KiemTraQuyChuan(new[] { buoc[0] }, qt, "khoiNha.chiaBuoc.buocMongMuon", tb, coChiSo: false);
            }

            var luoi = LuoiTruc.Dung(buoc, k.Nhip, k.TrucPhu);
            var khe = BoTriCot.XacDinhKheNhiet(k, luoi, qt, tb);
            var cot = BoTriCot.BoTri(ct, luoi, khe, qt);
            var kt = BoTriKienTruc.Dung(ct, luoi, cot, khe, qt, qkt, tb);
            return new KetQuaDung
            {
                ThongBao = tb,
                MoHinh = new MoHinhDaDung
                {
                    CongTrinh = ct, QuyTac = qt, LuoiTruc = luoi, BuocCot = buoc, Cot = cot, KheNhiet = khe,
                    GioiHanKheNhiet = qt.TimGioiHanKheNhiet(k),
                    QuyTacKienTruc = qkt, KienTruc = kt,
                },
            };
        }
    }
}
