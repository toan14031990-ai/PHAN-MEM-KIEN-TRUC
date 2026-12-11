using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.DinhMuc
{
    /// <summary>
    /// Đọc danh sách công việc từ tệp (.csv, .xlsx, .xls): bảng khối lượng của phần mềm, hoặc bảng dự toán G8
    /// (cột Mã hiệu, Nội dung công việc, Đơn vị, Khối lượng). Cột có tên trùng thuộc tính (cap_dat, rong, mac, thi_cong…)
    /// được dùng làm thuộc tính công việc.
    /// </summary>
    public static class DanhSachCongViec
    {
        private static readonly string[] TenMoTa = { "mo ta", "noi dung cong viec", "noi dung", "ten cong viec", "ten cong tac", "hang muc cong viec", "cong viec", "dien giai", "ten" };
        private static readonly string[] TenMa = { "ma hieu", "ma hieu don gia", "ma hieu dinh muc", "ma dinh muc", "ma cong tac", "ma hieu dg", "ma dg", "ma" };
        private static readonly string[] TenDonVi = { "don vi", "don vi tinh", "dvt" };
        private static readonly string[] TenKhoiLuong = { "khoi luong", "kl" };
        private static readonly string[] ThuocTinhSo = { "cap_dat", "rong", "sau", "cao", "td", "d", "day", "gau", "tai", "cu_ly", "k", "mac", "mac_vua", "khau_do", "day_ton" };
        private static readonly string[] ThuocTinhChu = { "thi_cong", "vk", "cot_thep", "vi_tri", "da", "ma_ton" };
        public static readonly Regex RxMaHieu = new Regex(@"^(?:[A-Z]{2}\.\d{4,5}\w*|TT(?:\.[\w.]+)?)$", RegexOptions.Compiled);

        public static List<CongViec> Doc(string duongDan)
        {
            var kq = new List<CongViec>();
            foreach (var b in DocBang.DocTep(duongDan))
                kq.AddRange(DocBangO(b, Path.GetFileName(duongDan)));
            if (kq.Count == 0) throw new FormatException($"Không tìm thấy bảng công việc trong '{duongDan}' (cần dòng tiêu đề có cột Mô tả/Nội dung công việc và Đơn vị).");
            return kq;
        }

        public static List<CongViec> DocBangO(BangO b, string tenTep)
        {
            var kq = new List<CongViec>();
            for (int r = 0; r < Math.Min(b.Dong.Count, 40); r++)
            {
                var td = Enumerable.Range(0, b.SoCot).Select(c => VanBan.ChuanHoa(b.Chu(r, c))).ToList();
                var tdGoc = Enumerable.Range(0, b.SoCot).Select(c => b.Chu(r, c).Trim().ToLowerInvariant()).ToList();
                int iMoTa = TimCot(td, TenMoTa), iDv = TimCot(td, TenDonVi);
                if (iMoTa < 0 || iDv < 0) continue;
                int iMa = TimCot(td, TenMa), iKl = TimCot(td, TenKhoiLuong);
                var cotTt = new Dictionary<int, string>();
                for (int c = 0; c < tdGoc.Count; c++)
                    if (ThuocTinhSo.Contains(tdGoc[c]) || ThuocTinhChu.Contains(tdGoc[c])) cotTt[c] = tdGoc[c];

                for (int i = r + 1; i < b.Dong.Count; i++)
                {
                    var moTa = b.Chu(i, iMoTa);
                    if (moTa.Length == 0) continue;
                    var ma = iMa >= 0 ? b.Chu(i, iMa).Trim().ToUpperInvariant() : "";
                    var dv = b.Chu(i, iDv);
                    if (iMa >= 0 && ma.Length > 0 && !RxMaHieu.IsMatch(ma)) continue;   // số thứ tự, tên hạng mục
                    if (iMa >= 0 && ma.Length == 0 && dv.Length == 0) continue;          // dòng nhóm / diễn giải
                    if (iMa < 0 && dv.Length == 0) continue;
                    var cv = new CongViec
                    {
                        Stt = kq.Count + 1, MoTa = moTa, DonVi = dv, MaHieuNguon = ma,
                        KhoiLuong = iKl >= 0 ? VanBan.DocSo(b.O(i, iKl)) : null,
                        Nguon = $"{tenTep} › {b.Ten} › dòng {b.DongGoc(i)}",
                    };
                    foreach (var kv in cotTt)
                    {
                        var v = b.Chu(i, kv.Key);
                        if (v.Length == 0) continue;
                        cv.ThuocTinh ??= new ThuocTinhCongViec();
                        if (ThuocTinhSo.Contains(kv.Value))
                        {
                            var so = DieuKien.DocSo(v);
                            if (so != null) cv.ThuocTinh.DatSo(kv.Value, so.Value);
                        }
                        else cv.ThuocTinh.DatChu(kv.Value, v);
                    }
                    kq.Add(cv);
                }
                break;
            }
            return kq;
        }

        private static int TimCot(List<string> td, string[] ten)
        {
            foreach (var t in ten)
            {
                int i = td.IndexOf(t);
                if (i >= 0) return i;
            }
            foreach (var t in ten.Where(t => t.Length > 3))
            {
                int i = td.FindIndex(x => x.StartsWith(t + " "));
                if (i >= 0) return i;
            }
            return -1;
        }
    }

    /// <summary>Gán mã cho cả danh sách, ghi kết quả và tệp cần chọn; áp dụng lựa chọn của người dùng.</summary>
    public static class XuLyDanhSach
    {
        public sealed class ThongKe
        {
            public int Tong, ChacChan, NguoiDungChon, CanChon, KhongCo, CoDonGiaVL;
            public int DaGan => ChacChan + NguoiDungChon;
            public SortedSet<string> MaDaDung { get; } = new SortedSet<string>(StringComparer.Ordinal);
            public SortedSet<string> VatTuChuaCoGia { get; } = new SortedSet<string>(StringComparer.Ordinal);
        }

        public static ThongKe Dem(IEnumerable<KetQuaGan> kq, BangTraDinhMuc bang, BangGiaVatTu gia)
        {
            var tk = new ThongKe();
            foreach (var k in kq)
            {
                tk.Tong++;
                switch (k.TrangThai)
                {
                    case TrangThaiGan.ChacChan: tk.ChacChan++; break;
                    case TrangThaiGan.NguoiDungChon: tk.NguoiDungChon++; break;
                    case TrangThaiGan.CanChon: tk.CanChon++; break;
                    default: tk.KhongCo++; break;
                }
                if (k.Ma == null) continue;
                tk.MaDaDung.Add(k.Ma.MaHieu);
                var (dg, thieu) = PhanTichVatTu.DonGiaVatLieu(PhanTichVatTu.CuTheHoa(k.Ma, k.ThuocTinh, bang), gia);
                if (thieu.Count == 0) tk.CoDonGiaVL++;
                foreach (var t in thieu) tk.VatTuChuaCoGia.Add(t);
            }
            return tk;
        }

        public static readonly string[] CotKetQua =
        {
            "stt", "mo_ta", "don_vi", "khoi_luong", "ma_hieu", "ten_dinh_muc", "don_vi_dinh_muc", "khoi_luong_dinh_muc", "trang_thai",
            "ly_do", "goi_y_1", "goi_y_2", "goi_y_3", "doi_chieu", "thuoc_tinh", "don_gia_vl", "vat_tu_chua_co_gia", "ma_hieu_nguon", "nguon",
        };

        public static string CsvKetQua(IEnumerable<KetQuaGan> kq, BangTraDinhMuc bang, BangGiaVatTu gia)
        {
            var sb = new StringBuilder(string.Join(",", CotKetQua) + "\n");
            foreach (var k in kq)
            {
                string dg = "", thieu = "";
                if (k.Ma != null)
                {
                    var (d, t) = PhanTichVatTu.DonGiaVatLieu(PhanTichVatTu.CuTheHoa(k.Ma, k.ThuocTinh, bang), gia);
                    dg = KhoGia.So(d);
                    thieu = string.Join("; ", t);
                }
                var g = k.GoiY.Select(x => x.ToString()).Concat(Enumerable.Repeat("", 3)).Take(3).ToList();
                sb.AppendLine(string.Join(",", new[]
                {
                    k.CongViec.Stt.ToString(CultureInfo.InvariantCulture), k.CongViec.MoTa, k.CongViec.DonVi, KhoGia.So(k.CongViec.KhoiLuong),
                    k.MaHieu, k.Ma?.Ten ?? "", k.Ma?.DonVi ?? "", KhoGia.So(k.KhoiLuongDinhMuc == null ? null : Math.Round(k.KhoiLuongDinhMuc.Value, 4)),
                    TenTrangThai(k.TrangThai), k.LyDo, g[0], g[1], g[2], k.Ma == null ? "" : TenDoiChieu(k.Ma.DoiChieu), k.ThuocTinh.ToString(),
                    dg, thieu, k.CongViec.MaHieuNguon, k.CongViec.Nguon,
                }.Select(KhoGia.Csv)));
            }
            return sb.ToString();
        }

        /// <summary>Tệp cho người dùng điền cột chon_ma (mã hiệu, hoặc '-' để bỏ). Mỗi mô tả hỏi một lần.</summary>
        public static string CsvCanChon(IEnumerable<KetQuaGan> kq)
        {
            var sb = new StringBuilder("stt,mo_ta,don_vi,ly_do,goi_y_1,goi_y_2,goi_y_3,chon_ma\n");
            foreach (var k in kq.Where(k => k.TrangThai is TrangThaiGan.CanChon or TrangThaiGan.KhongCo)
                         .GroupBy(k => GanMaDinhMuc.KhoaTuDien(k.CongViec.MoTa)).Select(g => g.First()))
            {
                var g = k.GoiY.Select(x => x.ToString()).Concat(Enumerable.Repeat("", 3)).Take(3).ToList();
                sb.AppendLine(string.Join(",", new[] { k.CongViec.Stt.ToString(CultureInfo.InvariantCulture), k.CongViec.MoTa, k.CongViec.DonVi, k.LyDo, g[0], g[1], g[2], "" }.Select(KhoGia.Csv)));
            }
            return sb.ToString();
        }

        /// <summary>Đọc tệp cần chọn đã điền, ghi vào từ điển. Trả về (số lựa chọn, lỗi).</summary>
        public static (int DaApDung, List<string> Loi) ApDungChon(string tep, BangTraDinhMuc bang, string thuMucDuLieu)
        {
            var loi = new List<string>();
            var dong = DocBang.DocDongCsv(File.ReadAllText(tep, Encoding.UTF8));
            if (dong.Count == 0) return (0, loi);
            var td = dong[0].Select(x => x.Trim()).ToList();
            int iMoTa = td.IndexOf("mo_ta"), iChon = td.IndexOf("chon_ma");
            if (iMoTa < 0 || iChon < 0) { loi.Add("Tệp thiếu cột mo_ta hoặc chon_ma."); return (0, loi); }
            var tuDien = GanMaDinhMuc.DocTuDien(thuMucDuLieu);
            int n = 0;
            for (int i = 1; i < dong.Count; i++)
            {
                var x = dong[i];
                if (x.Length <= Math.Max(iMoTa, iChon)) continue;
                var chon = x[iChon].Trim();
                if (chon.Length == 0) continue;
                // Cho phép dán nguyên gợi ý "AF.31110 – Bê tông móng…".
                chon = chon.Split(new[] { ' ', '–' }, StringSplitOptions.RemoveEmptyEntries)[0].ToUpperInvariant();
                var khoa = GanMaDinhMuc.KhoaTuDien(x[iMoTa]);
                if (chon == "-") { tuDien.Remove(khoa); n++; continue; }
                if (bang.TheoMa(chon) == null) { loi.Add($"Dòng {i + 1}: mã '{chon}' không có trong bảng tra (thêm vào {BangTraDinhMuc.TepMa} trước)."); continue; }
                tuDien[khoa] = bang.TheoMa(chon)!.MaHieu;
                n++;
            }
            GanMaDinhMuc.GhiTuDien(thuMucDuLieu, tuDien);
            return (n, loi);
        }

        public static string TenTrangThai(TrangThaiGan t) => t switch
        {
            TrangThaiGan.ChacChan => "chắc", TrangThaiGan.NguoiDungChon => "đã chọn", TrangThaiGan.CanChon => "CẦN CHỌN", _ => "không có",
        };

        public static string TenDoiChieu(MucDoiChieu d) => d switch
        {
            MucDoiChieu.Trich => "đã trích văn bản", MucDoiChieu.TamTinh => "tạm tính", _ => "CHƯA đối chiếu",
        };
    }

    /// <summary>Đối chiếu với tệp dự toán G8 mẫu: cùng một công việc phải ra cùng mã.</summary>
    public sealed class KetQuaDoiChieu
    {
        public List<(KetQuaGan Kq, string Loai)> Dong { get; } = new List<(KetQuaGan, string)>();
        public int Khop, TrongGoiY, Khac, ChuaCoMa, CanChonKhac;
        /// <summary>Cùng mô tả nhưng tệp G8 dùng các mã khác nhau.</summary>
        public List<string> KhongNhatQuan { get; } = new List<string>();
        public int Tong => Dong.Count;

        public const string LoaiKhop = "khớp", LoaiGoiY = "có trong gợi ý", LoaiKhac = "KHÁC MÃ", LoaiChuaCo = "mã G8 chưa có trong bảng tra", LoaiCanChon = "cần chọn, gợi ý không có mã G8";

        public static KetQuaDoiChieu Chay(List<CongViec> ds, GanMaDinhMuc gan)
        {
            var r = new KetQuaDoiChieu();
            foreach (var cv in ds.Where(c => c.MaHieuNguon.Length > 0))
            {
                var k = gan.Gan(cv);
                var g8 = cv.MaHieuNguon;
                string loai;
                bool tamTinh = g8 == "TT" && (k.MaHieu.StartsWith("TT.") || k.GoiY.Any(x => x.MaHieu.StartsWith("TT.")));
                if (string.Equals(k.MaHieu, g8, StringComparison.OrdinalIgnoreCase) || tamTinh) { loai = LoaiKhop; r.Khop++; }
                else if (k.GoiY.Any(x => string.Equals(x.MaHieu, g8, StringComparison.OrdinalIgnoreCase))) { loai = LoaiGoiY; r.TrongGoiY++; }
                else if (gan.Bang.TheoMa(g8) == null) { loai = LoaiChuaCo; r.ChuaCoMa++; }
                else if (k.Ma != null) { loai = LoaiKhac; r.Khac++; }
                else { loai = LoaiCanChon; r.CanChonKhac++; }
                r.Dong.Add((k, loai));
            }
            foreach (var g in ds.Where(c => c.MaHieuNguon.Length > 0).GroupBy(c => GanMaDinhMuc.KhoaTuDien(c.MoTa)))
            {
                var ma = g.Select(c => c.MaHieuNguon).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (ma.Count > 1) r.KhongNhatQuan.Add($"\"{g.First().MoTa}\": tệp G8 dùng {string.Join(", ", ma)}");
            }
            return r;
        }

        /// <summary>Ghi mã G8 vào từ điển (chỉ mã có trong bảng tra) để lần sau cùng công việc ra cùng mã.</summary>
        public int HocVaoTuDien(BangTraDinhMuc bang, string thuMucDuLieu)
        {
            var td = GanMaDinhMuc.DocTuDien(thuMucDuLieu);
            int n = 0;
            foreach (var (k, loai) in Dong.Where(d => d.Loai != LoaiKhop && d.Loai != LoaiChuaCo))
            {
                var m = bang.TheoMa(k.CongViec.MaHieuNguon);
                if (m == null) continue;
                td[GanMaDinhMuc.KhoaTuDien(k.CongViec.MoTa)] = m.MaHieu;
                n++;
            }
            GanMaDinhMuc.GhiTuDien(thuMucDuLieu, td);
            return n;
        }

        public string TaoVanBan(string tep)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"ĐỐI CHIẾU MÃ HIỆU VỚI DỰ TOÁN G8: {tep}");
            sb.AppendLine($"Dòng có mã hiệu                 : {Tong}");
            sb.AppendLine($"  - cùng mã                     : {Khop}");
            sb.AppendLine($"  - cần chọn, mã G8 trong gợi ý : {TrongGoiY}");
            sb.AppendLine($"  - KHÁC MÃ (cần xem)           : {Khac}");
            sb.AppendLine($"  - cần chọn, gợi ý thiếu mã G8 : {CanChonKhac}");
            sb.AppendLine($"  - mã G8 chưa có trong bảng tra: {ChuaCoMa}");
            if (KhongNhatQuan.Count > 0)
            {
                sb.AppendLine("Tệp G8 tự mâu thuẫn (cùng mô tả, khác mã):");
                foreach (var x in KhongNhatQuan) sb.AppendLine("  - " + x);
            }
            var xem = Dong.Where(d => d.Loai != LoaiKhop).ToList();
            if (xem.Count > 0)
            {
                sb.AppendLine("Dòng cần xem:");
                foreach (var (k, loai) in xem)
                    sb.AppendLine($"  - [{loai}] {k.CongViec.MoTa} | G8: {k.CongViec.MaHieuNguon} | phần mềm: {(k.MaHieu.Length > 0 ? k.MaHieu : "—")}"
                                  + (k.GoiY.Count > 0 ? " | gợi ý: " + string.Join(", ", k.GoiY.Select(g => g.MaHieu)) : "")
                                  + (k.LyDo.Length > 0 ? " | " + k.LyDo : ""));
            }
            return sb.ToString();
        }
    }
}
