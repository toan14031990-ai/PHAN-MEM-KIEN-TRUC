using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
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
                bool doiCo = k?.Rong != null || k?.Cao != null;
                string o = k != null ? $"kienTruc.kieuCua[{_kt.KieuCua.IndexOf(k)}]" : "kienTruc.mauCua.cuaDi";
                if (doiCo) { if (!xuong) DatKichThuoc(c, k!, o); if (c.Loai == LoaiCua.CuaDi2Canh && !c.HaiCanh) c.Loai = LoaiCua.CuaDi1Canh; }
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
                if (doiCo || canh != null || chat != null || c.HuongMo != huongGoc) c.GhiLaiVatLieu();

                if (canh != null || doiCo) NhacBeRong(c, o);
                if (doiCo && c.Loai == LoaiCua.CuaThoatHiem && (c.Rong < 900 || c.Cao < 1950))
                    NhacKieu(o, $"Cửa thoát nạn {c.Rong:0}×{c.Cao:0} nhỏ. QCVN 06:2022/BXD, điều 3.2.9 yêu cầu lọt lòng rộng ít nhất 800 mm (1200 mm khi trên 50 người), cao ít nhất 1900 mm.", true);
                if (c.Loai == LoaiCua.CuaThoatHiem && c.HuongMo != huongGoc)
                    NhacKieu(o, "Có cửa thoát nạn đang mở ngược chiều thoát nạn. QCVN 06:2022/BXD, điều 3.2.10 yêu cầu mở theo chiều từ trong nhà ra, trừ phòng không quá 15 người.", true);
            }
            foreach (var c in _kq.Cua.Where(c => c.Khoa != ""))
                if (_kt.KieuCua.FirstOrDefault(x => x.Cua == c.Khoa) is { } k && (k.Rong is double r && c.Rong < r - 1 || k.Cao is double h && c.Cao < h - 1))
                    NhacKieu($"kienTruc.kieuCua[{_kt.KieuCua.IndexOf(k)}]", $"Cửa ở {c.ViTri} chọn {k.Rong ?? c.Rong:0}×{k.Cao ?? c.Cao:0} nhưng chỗ này chỉ lọt {c.Rong:0}×{c.Cao:0}.", true);
            foreach (var k in _kt.KieuCua.Where(k => k.SoO == null && !_kq.Cua.Any(c => c.Khoa == k.Cua)))
                NhacKieu("kienTruc.kieuCua", "Có cửa đã chọn kiểu riêng nhưng nhà hiện không còn cửa đó; kiểu vẫn được giữ, cửa có lại thì áp dụng.", false);
        }

        private static string KhoaCuon((string Truc, string TuTruc) goc) => $"cuon/{goc.Truc}/{goc.TuTruc}";

        /// <summary>Kích thước chung thay bằng rộng, cao người dùng chọn riêng cho cửa có khoá này.</summary>
        private KichThuocCua CoRieng(string khoa, KichThuocCua chung) => _kt.KieuCua.FirstOrDefault(x => x.Cua == khoa) is { } k && (k.Rong != null || k.Cao != null)
            ? new KichThuocCua { Rong = k.Rong ?? chung.Rong, Cao = k.Cao ?? chung.Cao, CaoDoBau = chung.CaoDoBau, KhoangCachToiDa = chung.KhoangCachToiDa, CaoDoBauCachDinhCot = chung.CaoDoBauCachDinhCot, RongDai = chung.RongDai }
            : chung;

        private KichThuocCua CoCuaThoat(BoTriCuaTuDong cfg, string truc, int thu)
        {
            var co = CoRieng($"thoat/{truc}/{thu}", cfg.CuaThoatHiem);
            if (co != cfg.CuaThoatHiem) co.Cao = Math.Min(co.Cao, Math.Max(cfg.CuaThoatHiem.Cao, DinhCuaToiDa(1, true)));
            return co;
        }

        /// <summary>Đổi rộng, cao của cửa đã bố trí xong (cửa phòng, WC, buồng thang, văn phòng). Tim cửa giữ nguyên nếu được, vướng vách, cột, cửa bên cạnh thì dịch dọc tường;
        /// không đủ chỗ thì lấy cỡ lớn nhất còn lọt.</summary>
        private void DatKichThuoc(CuaDinhVi c, KieuCuaKhaiBao k, string o)
        {
            if (c.Tuong is not { } w) return;
            if (c.LaLoiVao) { NhacKieu(o, "Cửa kính lối vào nằm trong cụm vách kính mặt tiền nên giữ kích thước của cụm.", true); return; }
            double cao = k.Cao ?? c.Cao, rong = k.Rong ?? c.Rong;
            double dinh = c.Nguon.StartsWith("khoiVanPhong", StringComparison.Ordinal) && _ct.KhoiVanPhong is { } vp ? vp.CaoTang(c.Tang) - 300 : DinhCuaToiDa(c.Tang, w.Ngang);
            cao = Math.Min(cao, Math.Max(c.Cao, dinh - c.CaoDoBau));
            if (c.GanBuongThang) rong = Math.Min(rong, Math.Max(c.Rong, QuyTacNhieuTang.SauChieuToi - 500)); // cửa nằm trong bề sâu chiếu tới

            double s = DocTuong(w, c.Tam), a = s - c.Rong / 2, b = s + c.Rong / 2;
            double d0 = DocTuong(w, w.Dau), d1 = DocTuong(w, w.Cuoi), lo = Math.Min(d0, d1), hi = Math.Max(d0, d1), ngangTuong = w.Ngang ? w.Dau.Y : w.Dau.X;
            void Chan(double x0, double x1) { if ((x0 + x1) / 2 < s) lo = Math.Max(lo, x1); else hi = Math.Min(hi, x0); }
            foreach (var v in _kq.Tuong.Where(v => v != w && v.CoTang(c.Tang) && v.Ngang != w.Ngang))
            {
                double p = v.Ngang ? v.Dau.Y : v.Dau.X, q0 = v.Ngang ? v.Dau.X : v.Dau.Y, q1 = v.Ngang ? v.Cuoi.X : v.Cuoi.Y;
                if (Math.Min(q0, q1) <= ngangTuong + w.Day / 2 + 50 && Math.Max(q0, q1) >= ngangTuong - w.Day / 2 - 50) Chan(p - v.Day / 2 - 50, p + v.Day / 2 + 50);
            }
            foreach (var x in _kq.Cua.Where(x => x != c && x.Tuong == w && x.Tang == c.Tang && x.CaoDoBau < c.CaoDoBau + cao - 1 && c.CaoDoBau < x.CaoDoBau + x.Cao - 1))
            { double sx = DocTuong(w, x.Tam); Chan(sx - x.Rong / 2 - 50, sx + x.Rong / 2 + 50); }
            foreach (var x in CotChan(w)) Chan(x.A, x.B);
            lo = Math.Min(lo, a); hi = Math.Max(hi, b); // chỗ cửa đang chiếm luôn dùng được
            if (rong > hi - lo) rong = Math.Max(c.Rong, LamXuong100(hi - lo));
            double tim = Math.Max(lo + rong / 2, Math.Min(hi - rong / 2, s));
            (c.Rong, c.Cao) = (rong, cao);
            if (Math.Abs(tim - s) > 0.5)
            {
                c.T = w.ThamSo(w.Ngang ? new Diem2(tim, w.Dau.Y) : new Diem2(w.Dau.X, tim)); c.Tam = w.DiemTai(c.T);
                if (!c.GanBuongThang) c.ViTri = MoTaViTri(c);
            }
            foreach (var tc in _kq.TamCap.Where(t => t.Cua == c))
            {
                var ra = w.PhapTuyenTrong * -1; var goc = c.Tam + ra * (w.Day / 2); double nua = c.Rong / 2 + 600, sau = tc.SauChieuNghi + tc.SoBac * tc.RongBac;
                tc.Bien = new List<Diem2> { goc - w.Huong * nua, goc + w.Huong * nua, goc + w.Huong * nua + ra * sau, goc - w.Huong * nua + ra * sau };
            }
        }

        private void NhacBeRong(CuaDinhVi c, string o)
        {
            if (c.HaiCanh && c.Rong < 1200) NhacKieu(o, $"Cửa 2 cánh rộng {c.Rong:0} mm thì mỗi cánh chỉ khoảng {(c.Rong - 100) / 2:0} mm. Nên mở rộng cửa từ 1200 mm hoặc dùng 1 cánh.", false);
            if (!c.HaiCanh && c.Rong > 1300) NhacKieu(o, $"Cửa 1 cánh rộng {c.Rong:0} mm: cánh to và nặng, nên dùng 2 cánh.", true);
        }
    }
}
