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
        public QuyTacKetCau QuyTacKetCau { get; init; } = new();
        /// <summary>Phần kết cấu: khung ngang, cột, dầm cầu trục, xà gồ, giằng, móng, văn phòng BTCT, thống kê (mốc 6).</summary>
        public KetCau.MoHinhKetCau KetCau { get; init; } = new();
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
            var ds = ct.CauKien?.Cot?.Select((c, i) => (c, i)).Where(x => x.c.TietDien != null).ToList() ?? new();
            var kcb = ct.KetCau;
            var kcCot = new List<(LoaiCot L, TietDienIKhaiBao? T)> { (LoaiCot.Bien, kcb?.CotBien), (LoaiCot.Giua, kcb?.CotGiua), (LoaiCot.Hoi, kcb?.CotHoi) }.Where(x => x.T != null && x.T.H > 0 && x.T.B > 0).ToList();
            bool coVp = kcb?.VanPhong?.CotB is double && kcb.VanPhong.CotH is double;
            bool cotH = KetCau.ThepHinhH.Dung(ct.KhoiNha);
            if (ds.Count == 0 && kcCot.Count == 0 && !coVp && !cotH) return qt;
            var moi = LuuTru.JsonTuyChon.Doc<QuyTacThietKe>(LuuTru.JsonTuyChon.Ghi(qt));
            string lk = ct.KhoiNha.LoaiKhung.ToString();
            if (!moi.TietDienCotKyHieu.TryGetValue(lk, out var bang)) moi.TietDienCotKyHieu[lk] = bang = new Dictionary<string, KichThuocKyHieu>();
            // Tiết diện cột trong mục ketCau (mốc 6) dùng chung cho ký hiệu cột mặt bằng, mặt cắt và mô hình kết cấu.
            foreach (var (l, t) in kcCot) bang[l.ToString()] = new KichThuocKyHieu { B = t!.B, H = t.H };
            if (coVp) bang[LoaiCot.VanPhong.ToString()] = new KichThuocKyHieu { B = kcb!.VanPhong!.CotB!.Value, H = kcb.VanPhong.CotH!.Value };
            foreach (var (c, i) in ds)
            {
                var loai = Enum.GetValues(typeof(LoaiCot)).Cast<LoaiCot>().FirstOrDefault(l => BoTriCot.MaCot(l) == c.Ma);
                if (BoTriCot.MaCot(loai) != c.Ma) { tb.Loi($"cauKien.cot[{i}].ma", $"Mã cột '{c.Ma}' không hợp lệ. Chỉ chấp nhận C1 (biên), C2 (giữa), C3 (hồi), C4 (văn phòng)."); continue; }
                if (c.TietDien!.B <= 0 || c.TietDien.H <= 0) { tb.Loi($"cauKien.cot[{i}].tietDien", "Tiết diện cột cần b > 0 và h > 0 (mm)."); continue; }
                bang[loai.ToString()] = new KichThuocKyHieu { B = c.TietDien.B, H = c.TietDien.H };
            }
            // Cột thép hình H: mọi cỡ (sơ bộ, khai báo) đưa về cỡ có trong bảng, để kiến trúc và kết cấu cùng một tiết diện.
            if (cotH)
                foreach (var l in new[] { LoaiCot.Bien, LoaiCot.Giua, LoaiCot.Hoi })
                {
                    var k = moi.LayKichThuocCot(ct.KhoiNha.LoaiKhung, l);
                    var h = KetCau.ThepHinhH.GanNhat(k.H, k.B);
                    bang[l.ToString()] = new KichThuocKyHieu { B = h.B, H = h.H };
                }
            return moi;
        }

        public static KetQuaDung Dung(CongTrinh ct, QuyTacThietKe? qt = null, QuyTacKienTruc? qkt = null, QuyTacKetCau? qkc = null)
        {
            qt ??= QuyTacThietKe.MacDinh();
            qkt ??= QuyTacKienTruc.MacDinh();
            qkc ??= QuyTacKetCau.MacDinh();
            var tb = KiemTraNhapLieu.KiemTra(ct, qt, qkt);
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
                double lui = ChiaBuoc.LuiTrucBien(k);
                buoc = ChiaBuoc.TuDong(ct, qt, qkt, tb);
                double deu = k.ChiaBuoc.ChieuDaiTong / buoc.Count;
                tb.ThongTin("khoiNha.chiaBuoc", $"Chia {DinhDang.Met(k.ChiaBuoc!.ChieuDaiTong)} thành {buoc.Count} bước × {DinhDang.Met(deu)}{(lui > 0 ? $" (phủ bì tường, trục biên lùi vào {DinhDang.Mm(lui)})" : "")}.");
                if (!ChiaBuoc.LaQuyChuan(deu, qt) || !ChiaBuoc.LaBoiSo(deu, qt.BuocCotBoiSo))
                    ChiaBuoc.KiemTraQuyChuan(new[] { deu }, qt, "khoiNha.chiaBuoc.buocMongMuon", tb, coChiSo: false);
            }

            var luoi = LuoiTruc.Dung(buoc, k.Nhip, k.TrucPhu);
            DoanChayCauTruc.KiemTra(ct, luoi, tb);
            if (tb.CoLoi) return new KetQuaDung { ThongBao = tb };
            DoanChayCauTruc.TuDong(ct, luoi, qkt, tb);
            var khe = BoTriCot.XacDinhKheNhiet(k, luoi, qt, tb);
            var cot = ApSuaTay.Cot(ct, BoTriCot.BoTri(ct, luoi, khe, qt), tb);
            var kt = BoTriKienTruc.Dung(ct, luoi, cot, khe, qt, qkt, tb);
            var kc = tb.CoLoi ? new KetCau.MoHinhKetCau() : KetCau.DungKetCau.Dung(ct, luoi, cot, khe, kt, qkt, qkc, tb);
            var kq = new KetQuaDung
            {
                ThongBao = tb,
                MoHinh = new MoHinhDaDung
                {
                    CongTrinh = ct, QuyTac = qt, LuoiTruc = luoi, BuocCot = buoc, Cot = cot, KheNhiet = khe,
                    GioiHanKheNhiet = qt.TimGioiHanKheNhiet(k),
                    QuyTacKienTruc = qkt, KienTruc = kt, QuyTacKetCau = qkc, KetCau = kc,
                },
            };
            // Người dùng đã xóa hoặc thay cửa: rà lại lối thoát nạn với các cửa còn lại, để cảnh báo còn đó cho tới khi sửa.
            if (!tb.CoLoi && ct.KienTruc is { } khai && (kt.CuaDaXoa.Any(c => c.LaCuaDi) || khai.ThemCua.Any(t => t.ThayCho != null && !t.Xoa)))
                foreach (var (_, loi) in DoiCuaXuong.LoiThoatNan(kq.MoHinh!)) tb.CanhBao("kienTruc.xoaCua.thoatNan", $"Thoát nạn với các cửa còn lại: {loi}.");
            return kq;
        }
    }
}
