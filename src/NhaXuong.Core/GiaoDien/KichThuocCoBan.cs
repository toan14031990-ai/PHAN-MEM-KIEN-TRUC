using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
            if (ct.CauTruc.Count > 0) ds.Add("cầu trục " + string.Join(", ", ct.CauTruc.Select(c => c.SucNang.ToString("0.##", CultureInfo.InvariantCulture) + " T").Distinct()));
            if (ct.KhoiVanPhong != null) ds.Add($"văn phòng {ct.KhoiVanPhong.SoTang} tầng");
            if (k.CuaTroi) ds.Add("cửa trời");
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
            var nhom = m.KienTruc.Cua.Where(c => ReferenceEquals(mau.Theo(c.Loai), can)).GroupBy(c => (c.Rong, c.Cao)).OrderByDescending(g => g.Count()).FirstOrDefault();
            return nhom == null ? null : FormattableString.Invariant($"{nhom.Key.Rong:0} × {nhom.Key.Cao:0}");
        }

        private static double? Duong(double? v) => v is double x && x > 0 ? x : (double?)null;
    }
}
