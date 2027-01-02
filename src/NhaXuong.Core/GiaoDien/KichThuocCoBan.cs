using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.GiaoDien
{
    /// <summary>
    /// Bốn kích thước lưới cột của giao diện gọn (dài, rộng, bước cột, nhịp), đọc / ghi được dù phương án khai theo kiểu nào:
    /// tổng + chia đều (<c>chiaBuoc</c>, <c>chieuRong</c>) hay danh sách từng bước, từng nhịp. Chỉ đọc thì mô hình giữ nguyên;
    /// ghi thì chuyển sang kiểu tổng + chia đều.
    /// </summary>
    public static class KichThuocCoBan
    {
        public const string Dai = "khoiNha.chiaBuoc.chieuDaiTong", Rong = "khoiNha.chieuRong",
            BuocCot = "khoiNha.chiaBuoc.buocMongMuon", Nhip = "khoiNha.nhipMongMuon";

        public static bool LaKichThuoc(string duongDan) => duongDan is Dai or Rong or BuocCot or Nhip;

        /// <summary>Giá trị đang dùng, mm; null = chưa nhập (hoặc nhịp để phần mềm tự chia).</summary>
        public static double? Doc(KhoiNha k, string duongDan)
        {
            double lui = ChiaBuoc.LuiTrucBien(k);
            switch (duongDan)
            {
                case Dai:
                    return k.BuocCot is { Count: > 0 } b ? b.Sum() + 2 * lui : Duong(k.ChiaBuoc?.ChieuDaiTong);
                case Rong:
                    return Duong(k.ChieuRong) ?? (k.Nhip.Count > 0 ? k.Nhip.Sum() + 2 * lui : (double?)null);
                case BuocCot:
                    return k.BuocCot is { Count: > 0 } c ? Math.Round((c.Sum() + 2 * lui) / c.Count) : Duong(k.ChiaBuoc?.BuocMongMuon);
                case Nhip:
                    return Duong(k.NhipMongMuon);
                default: throw new ArgumentException("Không phải ô kích thước: " + duongDan);
            }
        }

        /// <summary>Ghi giá trị người dùng nhập. Trả về câu báo lỗi, hoặc null nếu hợp lệ. Chỉ ô nhịp được để trống.</summary>
        public static string? Ghi(KhoiNha k, string duongDan, string? chu)
        {
            chu = (chu ?? "").Trim();
            double v = 0;
            if (chu == "") { if (duongDan != Nhip) return "Nhập số (mm), lớn hơn 0."; }
            else if (!NutTruong.DocSo(chu, out v) || !(v > 0) || double.IsInfinity(v)) return $"'{chu}' không hợp lệ: nhập số (mm), lớn hơn 0.";
            switch (duongDan)
            {
                case Dai:
                    ChiaDeuBuoc(k).ChieuDaiTong = v; break;
                case BuocCot:
                    ChiaDeuBuoc(k).BuocMongMuon = v; break;
                case Rong:
                    k.ChieuRong = v; break;
                case Nhip:
                    if (chu != "") k.ChieuRong = Doc(k, Rong); // nhịp mong muốn chỉ có nghĩa khi chia từ chiều rộng
                    k.NhipMongMuon = chu == "" ? null : v;
                    break;
                default: throw new ArgumentException("Không phải ô kích thước: " + duongDan);
            }
            return null;
        }

        private static ChiaBuocTuDong ChiaDeuBuoc(KhoiNha k)
        {
            var cb = new ChiaBuocTuDong { ChieuDaiTong = Doc(k, Dai) ?? 0, BuocMongMuon = Doc(k, BuocCot) ?? 6000 };
            k.BuocCot = null;
            return k.ChiaBuoc = cb;
        }

        public const string NocGio = "khoiNha.cuaTroi";

        /// <summary>Nhà đang có nóc gió / cửa trời, dù khai ở khối nhà hay ở mục mái.</summary>
        public static bool CoNocGio(CongTrinh ct) => ct.KhoiNha.CuaTroi || ct.KienTruc?.Mai?.CuaTroi != null;

        /// <summary>Bật thì dùng loại đã khai (chưa khai: nóc gió theo mẫu); tắt thì bỏ cả mục khai chi tiết để mái liền.</summary>
        public static void DatNocGio(CongTrinh ct, bool co)
        {
            ct.KhoiNha.CuaTroi = co;
            if (!co && ct.KienTruc?.Mai != null) ct.KienTruc.Mai.CuaTroi = null;
        }

        public const string ChanMai = "kienTruc.mai.tuongChanMai";
        public static bool CoChanMai(CongTrinh ct) => ct.KienTruc?.Mai?.TuongChanMai == true;
        public static void DatChanMai(CongTrinh ct, bool co) => ((ct.KienTruc ??= new KienTruc()).Mai ??= new MaiKhaiBaoKt()).TuongChanMai = co;

        public const string MatTien = "kienTruc.trangTriMatTien";
        /// <summary>Không khai = có trang trí mặt tiền.</summary>
        public static bool CoMatTien(CongTrinh ct) => ct.KienTruc?.TrangTriMatTien != false;
        public static void DatMatTien(CongTrinh ct, bool co) => (ct.KienTruc ??= new KienTruc()).TrangTriMatTien = co;

        /// <summary>Các lựa chọn ở ô "Mặt tiền"; Mau = null là không trang trí. Nhà văn phòng chỉ có cửa sổ từng phòng hoặc full kính.</summary>
        public static IReadOnlyList<(string Ten, MauMatTien? Mau)> CacMatTien(CongTrinh ct) => ct.LaNhaVanPhong
            ? new (string, MauMatTien?)[] { ("Cửa sổ từng phòng", null), ("Full kính", MauMatTien.FullKinh) }
            : new (string, MauMatTien?)[] { ("Mẫu 1: vách kính viền màu", MauMatTien.VachKinh), ("Mẫu 2: mảng chéo", MauMatTien.MangCheo), ("Mẫu 3: khung cổng", MauMatTien.KhungCong), ("Mẫu 4: full kính", MauMatTien.FullKinh), ("Mẫu 5: tháp góc, kính chữ L", MauMatTien.ThapGoc), ("Không trang trí", null) };
        public static MauMatTien? MatTienDangChon(CongTrinh ct) => CoMatTien(ct) ? ct.KienTruc?.MauMatTien ?? MauMatTien.VachKinh : null;
        public static void ChonMatTien(CongTrinh ct, MauMatTien? mau) { DatMatTien(ct, mau != null); if (mau is { } k) ct.KienTruc!.MauMatTien = k; }
        public static bool LaFullKinh(CongTrinh ct) => MatTienDangChon(ct) == MauMatTien.FullKinh;

        public const string TuongXenKe = "kienTruc.tuongXenKe", MauVach = "kienTruc.mauTuongSang", MauVachDam = "kienTruc.mauTuongDam", MauVien = "kienTruc.mauVienMatTien";
        /// <summary>Không khai = tường dọc nhà phối hai màu xen kẽ theo bước cột.</summary>
        public static bool CoXenKe(CongTrinh ct) => ct.KienTruc?.TuongXenKe != false;
        public static void DatXenKe(CongTrinh ct, bool co) => (ct.KienTruc ??= new KienTruc()).TuongXenKe = co;

        /// <summary>Kết quả chia thật của mô hình đã dựng, ví dụ "2 nhịp × 15 m · 8 bước cột × 6 m" (kích thước danh nghĩa, kể cả phần lùi trục biên).</summary>
        public static string KetQuaChia(MoHinhDaDung m)
        {
            double lui = ChiaBuoc.LuiTrucBien(m.CongTrinh.KhoiNha);
            string Mot(IEnumerable<double> ds, string ten)
            {
                var d = ds.ToList();
                if (d.Count == 0) return "";
                d[0] += lui; d[d.Count - 1] += lui;
                var met = d.Select(x => (x / 1000).ToString("0.##", CultureInfo.InvariantCulture)).ToList();
                return met.Distinct().Count() == 1 ? $"{d.Count} {ten} × {met[0]} m"
                    : met.Count <= 6 ? $"{d.Count} {ten} ({string.Join(" + ", met)} m)" : $"{d.Count} {ten} không đều";
            }
            return Mot(m.CongTrinh.KhoiNha.Nhip, "nhịp") + "  ·  " + Mot(m.BuocCot, "bước cột");
        }

        /// <summary>Những phần phương án đang có mà giao diện gọn không hiện ô, để người dùng biết bản vẽ còn chúng.</summary>
        public static List<string> PhanKhongHien(CongTrinh ct)
        {
            var ds = new List<string>();
            var k = ct.KhoiNha; var kt = ct.KienTruc;
            if (ct.KhoiVanPhong != null) ds.Add($"văn phòng {ct.KhoiVanPhong.SoTang} tầng");
            if (k.TrucPhu.Count > 0) ds.Add($"{k.TrucPhu.Count} trục phụ");
            if (k.LaNhieuTang && k.NhieuTang!.LoiLenCao?.DocXe == true) ds.Add("dốc xe lên tầng");
            if (kt == null) return ds;
            if (kt.TuongBao.Count > 0) ds.Add($"{kt.TuongBao.Count} đoạn tường bao riêng");
            if (kt.VachNgan.Count > 0) ds.Add($"{kt.VachNgan.Count} vách ngăn");
            if (kt.Cua.Count > 0) ds.Add($"{kt.Cua.Count} cửa đặt riêng");
            if (kt.KhuVeSinh.Count > 0) ds.Add($"{kt.KhuVeSinh.Count} khu vệ sinh");
            if (kt.CauThang.Count > 0) ds.Add($"{kt.CauThang.Count} cầu thang");
            if (kt.SuaTay != null) ds.Add("chỗ sửa tay nhập từ CAD");
            return ds;
        }

        /// <summary>Cỡ cửa mô hình đang dùng nhiều nhất cho một nhóm cửa (<c>kienTruc.mauCua.cuaCuon</c>…), ví dụ "4000 × 4500"; null = nhà không có loại này.</summary>
        public static string? CuaDangDung(MoHinhDaDung m, string nhomCua)
        {
            var mau = new MauCuaKhaiBao();
            var can = nhomCua.EndsWith(".cuaCuon", StringComparison.Ordinal) ? mau.CuaCuon : nhomCua.EndsWith(".cuaSo", StringComparison.Ordinal) ? mau.CuaSo : mau.CuaDi;
            var nhom = m.KienTruc.Cua.Where(c => ReferenceEquals(mau.Theo(c.Loai), can) && !m.KienTruc.Phong.Any(p => p.LaWc && c.ViTri.EndsWith(", " + p.Ten, StringComparison.Ordinal))).GroupBy(c => (c.Rong, c.Cao)).OrderByDescending(g => g.Count()).FirstOrDefault();
            return nhom == null ? null : FormattableString.Invariant($"{nhom.Key.Rong:0} × {nhom.Key.Cao:0}");
        }

        /// <summary>Điền vào ô trống của tường bao đúng số phần mềm đang dùng. Chiều dày lấy theo khoảng trục biên – mép ngoài đang có, nên lưới trục không dịch.</summary>
        public static void DienTuongBao(CongTrinh ct)
        {
            var t = (ct.KienTruc ??= new KienTruc()).ChieuCaoTuong;
            var md = QuyTacKienTruc.MacDinh().TuongBaoMacDinh;
            double mep = ct.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0;
            // Cả bốn mặt đã khai riêng: số chung không còn tác dụng, nên hiện số các mặt đang dùng nhiều nhất.
            var rieng = ct.KienTruc.TuongBao;
            if (rieng.Where(x => x.TuTruc == null && x.DenTruc == null).Select(x => x.Truc).Distinct().Count() >= 4)
            {
                var xay = rieng.Where(CoXay).GroupBy(x => x.PhanXay.Cao).OrderByDescending(g => g.Count()).FirstOrDefault();
                var tam = rieng.Where(CoTam).GroupBy(x => x.PhanTren.Loai).OrderByDescending(g => g.Count()).FirstOrDefault();
                if (xay != null) t.TuongBao ??= xay.Key;
                if (tam != null) t.TamTuongBao ??= tam.Key;
            }
            t.TuongBao ??= md.PhanXay.Cao;
            if (mep is >= 100 and <= 330) t.DayTuongBao ??= mep;
            t.TamTuongBao ??= md.PhanTren.Loai;
        }

        private static bool CoXay(TuongBaoKhaiBao t) => t.PhanXay is { Cao: > 0 };
        private static bool CoTam(TuongBaoKhaiBao t) => t.PhanTren != null && t.PhanTren.Loai != LoaiTamBaoChe.Khong;

        /// <summary>
        /// Trang gọn chỉ có một ô tường bao cho cả nhà: số vừa đổi được chép sang các mặt đã khai riêng (mặt không xây, mặt không có tấm giữ nguyên).
        /// <paramref name="cu"/>: số chung trước lần sửa; ô không đổi thì các mặt giữ số riêng.
        /// </summary>
        public static void ChepTuongBaoRaCacMat(CongTrinh ct, (double? Cao, double? Day, LoaiTamBaoChe? Tam) cu)
        {
            if (ct.KienTruc == null) return;
            var moi = SoTuongBao(ct);
            foreach (var t in ct.KienTruc.TuongBao)
            {
                if (moi.Cao is double cao && moi.Cao != cu.Cao && t.PhanXay != null && (CoXay(t) || t.PhanXay.Cao == cu.Cao)) t.PhanXay.Cao = cao;
                if (moi.Day is double day && moi.Day != cu.Day && CoXay(t)) t.PhanXay.Day = day;
                if (moi.Tam is LoaiTamBaoChe tam && moi.Tam != cu.Tam && CoTam(t))
                {
                    t.PhanTren.Loai = tam;
                    t.PhanTren.Day = TamBaoCheKhaiBao.DayMacDinh(tam);
                }
            }
        }

        /// <summary>Ba số chung của tường bao ngoài: cao, dày phần xây, loại tấm phía trên.</summary>
        public static (double? Cao, double? Day, LoaiTamBaoChe? Tam) SoTuongBao(CongTrinh ct)
        {
            var t = ct.KienTruc?.ChieuCaoTuong;
            return (t?.TuongBao, t?.DayTuongBao, t?.TamTuongBao);
        }

        /// <summary>Số thiết bị vệ sinh mỗi tầng phần mềm đã đặt theo số người, ví dụ "→ mỗi tầng: 3 xí nam, …"; trống khi chưa nhập số người.</summary>
        public static string ThietBiVeSinh(MoHinhDaDung m)
        {
            var v = m.CongTrinh.KienTruc?.VeSinhTheoNguoi;
            int nam = v?.SoNam ?? 0, nu = v?.SoNu ?? 0;
            if (nam + nu <= 0) return "";
            int khu = m.KienTruc.KhuVeSinh.Count(k => k.Them == null);
            return khu == 0 ? "→ chưa tìm được chỗ đặt, xem cảnh báo ở bảng dưới"
                : $"→ {(m.KienTruc.SoTangXuong > 1 ? "mỗi tầng" : "cả nhà")}: {SoThietBiVeSinh.Tinh(nam, nu).KhiChia(khu).MoTa}{(khu > 1 ? $" ({khu} khu)" : "")}";
        }

        /// <summary>Tấm bao che phía trên tường xây đang dùng nhiều nhất, ví dụ "panel EPS dày 50"; null = không có.</summary>
        public static string? TamDangDung(MoHinhDaDung m)
        {
            var w = m.KienTruc.Tuong.Where(x => x.Loai == LoaiTuong.BaoChe && x.LoaiTam != LoaiTamBaoChe.Khong).GroupBy(x => (x.LoaiTam, x.DayTam)).OrderByDescending(g => g.Count()).FirstOrDefault();
            if (w == null) return null;
            string ten = w.Key.LoaiTam switch { LoaiTamBaoChe.Ton1Lop => "tôn 1 lớp", LoaiTamBaoChe.PanelPu => "panel PU", LoaiTamBaoChe.PanelBongKhoang => "panel bông khoáng", _ => "panel EPS" };
            return $"{ten} dày {w.Key.DayTam.ToString("0.##", CultureInfo.InvariantCulture)}";
        }

        private static double? Duong(double? v) => v is double x && x > 0 ? x : (double?)null;
    }
}
