using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.ThuyetMinh;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Thuyết minh phần TẢI TRỌNG VÀ TÁC ĐỘNG (TCVN 2737:2023) lập từ kết quả <see cref="LapTaiTrong"/>: thông số, tĩnh tải, hoạt tải,
    /// gió, cầu trục, danh sách trường hợp tải, tải lên khung ngang điển hình, quy tắc và số lượng tổ hợp. Bảng đầy đủ nằm trong tệp Excel tải trọng.</summary>
    public static class ThuyetMinhTaiTrong
    {
        private static string O(object? v) => v switch
        {
            null => "",
            double d => (Math.Abs(d) < 0.0005 ? 0 : d).ToString(Math.Abs(d) >= 100 ? "0.#" : "0.###", CultureInfo.InvariantCulture).Replace('.', ','),
            CongThuc c => O(c.GiaTri), // ô có công thức trong Excel: bản in ghi con số
            float f => ((double)f).ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ','),
            _ => DoiMa(v.ToString() ?? ""),
        };

        /// <summary>Tên mã trong tệp cấu hình đổi sang tiếng Việt khi in; bảng Excel vẫn giữ mã để tra ngược cấu hình.</summary>
        private static readonly Dictionary<string, string> TenMa = new()
        {
            ["SongVuong"] = "sóng vuông", ["BongThuyTinh"] = "bông thuỷ tinh", ["BongKhoang"] = "bông khoáng", ["PanelEps"] = "panel EPS", ["PanelPu"] = "panel PU", ["PanelBongKhoang"] = "panel bông khoáng",
            ["GachDac"] = "gạch đặc", ["GachRong"] = "gạch rỗng", ["ThachCao"] = "thạch cao", ["VuaTrat"] = "vữa trát", ["NhaMay"] = "lớp làm tại nhà máy", ["CongTruong"] = "lớp làm tại công trường",
            ["Thep"] = "thép", ["Btct"] = "BTCT", ["Xay"] = "khối xây",
        };
        private static string DoiMa(string s) => System.Text.RegularExpressions.Regex.Replace(
            s.Replace("khoiNha.nhieuTang.hoatTaiSan", "hoạt tải sàn đã nhập").Replace("khoiNha → thongTin.diaDiem", "theo địa điểm đã nhập"), @"\b[A-Z][A-Za-z]+\b", m => TenMa.TryGetValue(m.Value, out var ten) ? ten : m.Value);

        /// <summary>
        /// Độ rộng cột cho trang A4 (phần chữ rộng 165 mm). Độ rộng trong bảng đặt cho Excel nên cột số bị hẹp, số gãy giữa chừng:
        /// mỗi cột trước hết đủ chỗ cho từ dài nhất, phần còn lại chia theo độ rộng đã đặt.
        /// </summary>
        private static double[] RongA4(IReadOnlyList<string> cot, IReadOnlyList<string[]> hang, IReadOnlyList<double> dr)
        {
            const double trang = 165, moiChu = 1.75, le = 3;
            var min = cot.Select((c, i) => Math.Min(40, le + hang.Select(h => h[i]).Append(c).SelectMany(o => o.Split(' ')).Max(x => x.Sum(ch => char.IsUpper(ch) ? 1.4 * moiChu : moiChu)))).ToArray();
            double du = trang - min.Sum(), thieu = dr.Select((d, i) => Math.Max(0, d / dr.Sum() * trang - min[i])).Sum();
            if (du <= 0 || thieu <= 0) return min;
            return min.Select((x, i) => x + du * Math.Max(0, dr[i] / dr.Sum() * trang - x) / thieu).ToArray();
        }

        private static BangTinh? Tim(KetQuaTaiTrong kq, string ten) => kq.Bang.FirstOrDefault(b => b.Ten == ten);

        private static void BangTu(TaiLieu t, BangTinh b, Func<object?[], bool>? loc = null, int? toiDa = null, string? tieuDe = null)
        {
            var hang = b.Hang.Where(h => loc == null || loc(h)).Select(h => h.Select(O).ToArray()).ToList();
            bool cat = toiDa != null && hang.Count > toiDa;
            int tong = hang.Count;
            if (cat) hang = hang.Take(toiDa!.Value).ToList();
            double[]? dr = b.DoRong.Count == b.Cot.Count ? RongA4(b.Cot, hang, b.DoRong) : null;
            t.Bang(b.Cot.ToArray(), hang, tieuDe ?? b.TieuDe, dr);
            if (cat) t.Doan($"(trích {toiDa} / {tong} dòng – bảng đầy đủ: trang {b.Ten} của tệp Excel tải trọng, xuất riêng.)");
            foreach (var g in b.GhiChu) t.Doan(g);
        }

        /// <summary>Lập thuyết minh tải trọng. <paramref name="khungDienHinh"/>: tên khung lấy làm ví dụ tải lên khung (null: tự chọn khung giữa nhà có bề rộng nhận tải lớn nhất).</summary>
        public static TaiLieu Tao(KetQuaTaiTrong kq, string ngay, string? khungDienHinh = null)
        {
            var t = new TaiLieu
            {
                TieuDe = "THUYẾT MINH TẢI TRỌNG VÀ TÁC ĐỘNG",
                PhuDe = $"{kq.TenCongTrinh} – TCVN 2737:2023 – lập ngày {ngay}",
            };
            int so = 0;
            t.Muc(1, $"{++so}. Thông số và căn cứ");
            t.Doan("Tải trọng lập tự động từ mô hình công trình (hình học, bao che, mái, cầu trục, khối văn phòng) theo TCVN 2737:2023. Giá trị trong các bảng là giá trị TIÊU CHUẨN, kèm hệ số độ tin cậy γf; tổ hợp nhân γf và hệ số tổ hợp ψ.");
            if (Tim(kq, "ThongSo") is { } ts) BangTu(t, ts);
            if (Tim(kq, "CanCu") is { } cc) BangTu(t, cc);

            if (Tim(kq, "TinhTai") is { } tt) { t.Muc(1, $"{++so}. Tĩnh tải"); BangTu(t, tt); }
            if (Tim(kq, "HoatTai") is { } ht) { t.Muc(1, $"{++so}. Hoạt tải"); BangTu(t, ht); }
            if (Tim(kq, "Gio") is { } gio)
            {
                t.Muc(1, $"{++so}. Tải trọng gió");
                if (kq.Gio is { } g)
                    t.CongThuc($"W3s,10 = {O(g.W3s10)} kN/m² (vùng {g.Vung}, địa hình {g.DiaHinh}); h = ze = {O(g.H)} m, k(ze) = {O(g.K)}, Gf = {O(g.Gf)} → Wk/c = {O(g.WDonVi)} kN/m² (tính toán × γf = {O(g.GammaF)})");
                BangTu(t, gio);
            }
            if (Tim(kq, "CauTruc") is { } ct && ct.Hang.Count > 0)
            {
                t.Muc(1, $"{++so}. Tải trọng cầu trục");
                foreach (var c in kq.CauTruc)
                    t.CongThuc($"Nhịp {c.Nhip}: {c.SoCauTruc} × {O(c.SucNang)} T; Pmax = {O(c.PMax)} kN, Pmin = {O(c.PMin)} kN; Σy = {O(c.TongY)} → Dmax = {O(c.DMax)} kN, Dmin = {O(c.DMin)} kN, T = {O(c.T)} kN (tiêu chuẩn)");
                BangTu(t, ct);
            }
            if (Tim(kq, "TruongHopTai") is { } th) { t.Muc(1, $"{++so}. Các trường hợp tải"); BangTu(t, th); }

            var k = khungDienHinh != null ? kq.Khung.FirstOrDefault(x => x.Ten == khungDienHinh) : null;
            k ??= kq.Khung.Where(x => !x.KhungDau).OrderByDescending(x => Math.Round(x.BeRongTai, 2)).ThenBy(x => Math.Abs(x.X - kq.Khung.Average(y => y.X))).FirstOrDefault();
            if (k != null)
            {
                t.Muc(1, $"{++so}. Tải trọng lên khung ngang điển hình {k.Ten}");
                t.Doan($"Khung {k.Ten} tại X = {O(k.X)} m, dải nhận tải {O(k.XTrai)} ÷ {O(k.XPhai)} m (bề rộng {O(k.BeRongTai)} m). Mọi khung khác lập theo cùng quy tắc với bề rộng nhận tải riêng (Excel, trang TaiKhung).");
                var tong = new List<string[]>();
                foreach (var x in kq.TruongHop)
                {
                    double d = k.TongDung(x.Ma);
                    if (Math.Abs(d) > 1e-6) tong.Add(new[] { x.Ma, x.Ten, O(d) });
                }
                if (tong.Count > 0) t.Bang(new[] { "Trường hợp", "Tên", "Tổng lực đứng (kN)" }, tong, $"TỔNG TẢI ĐỨNG TIÊU CHUẨN LÊN KHUNG {k.Ten} (kiểm tra cân bằng với phản lực của bộ giải)", new double[] { 14, 70, 22 });
                if (Tim(kq, "TaiKhung") is { } tk)
                {
                    string ten = k.Ten.StartsWith("K-") ? k.Ten.Substring(2) : k.Ten;
                    BangTu(t, tk, h => h.Length > 0 && (O(h[0]) == k.Ten || O(h[0]) == ten), 120, $"TẢI TIÊU CHUẨN LÊN KHUNG {k.Ten} (kN, kN/m, kNm; vị trí m)");
                }
            }
            if (Tim(kq, "ToHop") is { } to)
            {
                t.Muc(1, $"{++so}. Tổ hợp tải trọng");
                t.Doan("Tổ hợp theo TCVN 2737:2023 mục 6: tổ hợp cơ bản (TTGH I) gồm tĩnh tải với một hoặc nhiều tải tạm thời (hệ số tổ hợp ψ theo số tải tạm thời ngắn hạn), tổ hợp tiêu chuẩn (TTGH II) để kiểm tra biến dạng, nứt. Mỗi hệ số trong bảng đã gồm γf × ψ, nhân với giá trị tiêu chuẩn của trường hợp tải.");
                var dem = to.Hang.GroupBy(h => O(h.Length > 1 ? h[1] : "")).Select(g => new[] { g.Key, g.Count().ToString(CultureInfo.InvariantCulture) }).ToList();
                dem.Add(new[] { "Tổng", to.Hang.Count.ToString(CultureInfo.InvariantCulture) });
                t.Bang(new[] { "Loại tổ hợp", "Số tổ hợp" }, dem, "SỐ LƯỢNG TỔ HỢP", new double[] { 60, 20 });
                // Trong Excel mỗi trường hợp tải là một cột; trên trang A4 ghép các hệ số khác 0 vào một ô cho đọc được.
                var gon = new BangTinh { Ten = to.Ten, TieuDe = to.TieuDe };
                gon.Cot.AddRange(to.Cot.Take(3).Append("Hệ số × trường hợp tải"));
                gon.DoRong.AddRange(new double[] { 10, 16, 32, 42 });
                foreach (var h in to.Hang)
                    gon.Hang.Add(new object?[] { h[0], h[1], h[2], string.Join(" + ", Enumerable.Range(3, h.Length - 3).Where(i => h[i] != null).Select(i => $"{O(h[i])}×{to.Cot[i]}")).Replace("+ -", "− ") });
                gon.GhiChu.AddRange(to.GhiChu.Select(g => g.Replace("trang TruongHopTai", "bảng danh sách trường hợp tải")));
                BangTu(t, gon, null, 40);
            }
            t.CanhBao("Tải trọng lập tự động theo khai báo mô hình và cấu hình tai_trong.json (mọi hệ số ghi căn cứ). Kỹ sư kiểm tra vùng gió, địa hình, công năng sàn, thông số cầu trục theo catalogue nhà sản xuất trước khi dùng.");
            return t;
        }
    }
}
