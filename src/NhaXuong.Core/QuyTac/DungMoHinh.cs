using System;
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
        /// <summary>Tiết diện cột người dùng nhập theo mã (cauKien.cot[i].ma = C1…C4) thay cho ký hiệu sơ bộ, dùng chung cho mặt bằng và mặt cắt.</summary>
        private static QuyTacThietKe ApDungTietDienCot(CongTrinh ct, QuyTacThietKe qt, DanhSachThongBao tb)
        {
            var ds = ct.CauKien?.Cot?.Select((c, i) => (c, i)).Where(x => x.c.TietDien != null).ToList();
            if (ds == null || ds.Count == 0) return qt;
            var moi = LuuTru.JsonTuyChon.Doc<QuyTacThietKe>(LuuTru.JsonTuyChon.Ghi(qt));
            string lk = ct.KhoiNha.LoaiKhung.ToString();
            if (!moi.TietDienCotKyHieu.TryGetValue(lk, out var bang)) moi.TietDienCotKyHieu[lk] = bang = new Dictionary<string, KichThuocKyHieu>();
            foreach (var (c, i) in ds)
            {
                var loai = Enum.GetValues(typeof(LoaiCot)).Cast<LoaiCot>().FirstOrDefault(l => BoTriCot.MaCot(l) == c.Ma);
                if (BoTriCot.MaCot(loai) != c.Ma) { tb.Loi($"cauKien.cot[{i}].ma", $"Mã cột '{c.Ma}' không hợp lệ. Chỉ chấp nhận C1 (biên), C2 (giữa), C3 (hồi), C4 (văn phòng)."); continue; }
                if (c.TietDien!.B <= 0 || c.TietDien.H <= 0) { tb.Loi($"cauKien.cot[{i}].tietDien", "Tiết diện cột cần b > 0 và h > 0 (mm)."); continue; }
                bang[loai.ToString()] = new KichThuocKyHieu { B = c.TietDien.B, H = c.TietDien.H };
            }
            return moi;
        }

        public static KetQuaDung Dung(CongTrinh ct, QuyTacThietKe? qt = null, QuyTacKienTruc? qkt = null)
        {
            qt ??= QuyTacThietKe.MacDinh();
            qkt ??= QuyTacKienTruc.MacDinh();
            var tb = KiemTraNhapLieu.KiemTra(ct, qt);
            if (tb.CoLoi) return new KetQuaDung { ThongBao = tb };
            qt = ApDungTietDienCot(ct, qt, tb);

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
