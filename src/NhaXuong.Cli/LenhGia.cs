using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.Cli
{
    /// <summary>Nhóm lệnh <c>nhaxuong gia …</c>: nhập công bố giá, tìm giá, chọn mã cho dòng không chắc.</summary>
    public static class LenhGia
    {
        public const string HuongDan = @"Lệnh giá vật liệu (công bố giá của tỉnh):
  nhaxuong gia nhap <tệp> --tinh <tên> [--ky <tháng/năm>]   Đọc công bố giá (.xlsx, .xls, .csv, .pdf có lớp chữ), chuẩn hoá,
                                                            khớp vật tư định mức, lưu vào kho (giữ lịch sử nhiều kỳ)
  nhaxuong gia tim <từ khoá> [--tinh <tên>] [--ky <kỳ>] [--lich-su] [--tat-ca]
                                                            Tìm giá (không phân biệt dấu); mặc định kỳ mới nhất mỗi tỉnh
  nhaxuong gia chon <tệp _can_chon.csv>                     Áp dụng mã vật tư người dùng điền ở cột chon_ma ('-' = không thuộc danh mục)
  nhaxuong gia cap-nhat --tinh <tên> [--url <địa chỉ tệp>] [--nguon <tệp.json>] [--chi-xem]
                                                            Tự dò trang Sở Xây dựng, tải công bố giá kỳ mới, nhập vào kho.
                                                            Mã thoát: 0 không có kỳ mới, 10 đã nhập kỳ mới, 11 kỳ mới có dòng cần chọn mã, 2 lỗi

Tuỳ chọn chung:
  --kho <thư mục>          Thư mục kho giá (mặc định: du_lieu/gia)
  --danh-muc <tệp.csv>     Danh mục vật tư định mức thay cho mặc định
Kỳ viết: 10/2026, T10/2026, Q3/2026, quý III/2026, 2026.";

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string?>();
            var viTri = new List<string>();
            for (int i = 1; i < args.Length; i++)
            {
                var a = args[i];
                if (a is "--lich-su" or "--tat-ca" or "--chi-xem") tc[a.TrimStart('-')] = null;
                else if (a is "--tinh" or "--ky" or "--kho" or "--danh-muc" or "--url" or "--nguon")
                {
                    if (i + 1 >= args.Length) throw new ArgumentException($"Tuỳ chọn {a} cần một giá trị.");
                    tc[a.TrimStart('-')] = args[++i];
                }
                else if (a.StartsWith("--")) throw new ArgumentException($"Không hiểu tuỳ chọn '{a}'.");
                else viTri.Add(a);
            }
            var kho = new KhoGia(tc.TryGetValue("kho", out var k) && k != null ? k : Path.Combine("du_lieu", "gia"));
            var dm = tc.TryGetValue("danh-muc", out var d) && d != null ? DanhMucVatTu.DocTep(d) : DanhMucVatTu.MacDinh();
            switch (args[0])
            {
                case "nhap":
                    if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong gia nhap <tệp> --tinh <tên> [--ky <tháng/năm>]");
                    return Nhap(viTri[0], tc, kho, dm);
                case "tim":
                    if (viTri.Count == 0) throw new ArgumentException("Cách dùng: nhaxuong gia tim <từ khoá> [--tinh <tên>] [--ky <kỳ>] [--lich-su]");
                    return Tim(string.Join(" ", viTri), tc, kho);
                case "chon":
                    if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong gia chon <tệp _can_chon.csv>");
                    return Chon(viTri[0], kho, dm);
                case "cap-nhat":
                    return CapNhat(tc, kho, dm);
                default:
                    Console.Error.WriteLine($"Không có lệnh 'gia {args[0]}'.\n\n" + HuongDan);
                    return 1;
            }
        }

        private static int Nhap(string tep, Dictionary<string, string?> tc, KhoGia kho, DanhMucVatTu dm)
        {
            if (!tc.TryGetValue("tinh", out var tinh) || string.IsNullOrWhiteSpace(tinh)) throw new ArgumentException("Thiếu tên tỉnh: --tinh <tên>, ví dụ --tinh \"Bắc Ninh\".");
            tc.TryGetValue("ky", out var ky);
            KyGia kg;
            try { kg = NhapCongBoGia.Nhap(tep, tinh!, ky, dm, kho.DocTuDien()); }
            catch (Exception ex) when (ex is FileNotFoundException or NotSupportedException or InvalidOperationException or IOException or FormatException)
            {
                Console.Error.WriteLine("[LỖI] " + ex.Message);
                return 2;
            }
            var cu = kho.Doc(kg.Tinh, kg.Ky);
            kho.Luu(kg);
            Console.WriteLine(BaoCao.TaoVanBan(kg).TrimEnd());
            Console.WriteLine();
            if (cu != null) Console.WriteLine($"(Đã thay kỳ {KyCongBo.TenDoc(kg.Ky)} nhập trước đó từ '{cu.TepNguon}'.)");
            Console.WriteLine($"=> Đã lưu {kho.DuongDanKy(kg.Tinh, kg.Ky, ".csv")} và .json; bảng chung {Path.Combine(kho.ThuMuc, KhoGia.TenBangChung)}");
            var s = BaoCao.Dem(kg);
            if (s.CanChon > 0)
                Console.WriteLine($"=> {s.CanChon} dòng cần chọn mã: mở {kho.DuongDanKy(kg.Tinh, kg.Ky, "_can_chon.csv")}, điền cột chon_ma rồi chạy 'nhaxuong gia chon <tệp>'.");
            return 0;
        }

        private static int Tim(string tuKhoa, Dictionary<string, string?> tc, KhoGia kho)
        {
            tc.TryGetValue("tinh", out var tinh);
            string? ky = tc.TryGetValue("ky", out var k) && k != null ? KyCongBo.Doc(k) : null;
            var kq = kho.Tim(tuKhoa, tinh, ky, tc.ContainsKey("lich-su"));
            if (kq.Count == 0) { Console.WriteLine($"Không tìm thấy '{tuKhoa}' trong kho {kho.ThuMuc}."); return 0; }
            int gioiHan = tc.ContainsKey("tat-ca") ? int.MaxValue : 50;
            var bang = new List<string[]> { new[] { "Tỉnh", "Kỳ", "Mã", "Tên", "Quy cách", "ĐVT", "Giá chưa thuế", "Giá có thuế", "Khu vực", "Khớp" } };
            foreach (var d in kq.Take(gioiHan))
                bang.Add(new[]
                {
                    d.Tinh, KyCongBo.TenDoc(d.Ky), d.MaNoiBo, Cat(d.TenGoc, 42), Cat(d.QuyCach, 20), d.DonVi, Tien(d.GiaTruocThue), Tien(d.GiaSauThue), Cat(d.KhuVuc, 16),
                    d.TrangThai switch { TrangThaiKhop.ChacChan => "chắc", TrangThaiKhop.NguoiDungChon => "đã chọn", TrangThaiKhop.CanChon => "CẦN CHỌN", _ => "–" },
                });
            InBang(bang);
            if (kq.Count > gioiHan) Console.WriteLine($"… còn {kq.Count - gioiHan} dòng; thêm --tat-ca để xem hết.");
            Console.WriteLine($"=> {kq.Count} dòng.");
            return 0;
        }

        private static int Chon(string tep, KhoGia kho, DanhMucVatTu dm)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var (n, loi) = kho.ApDungChon(tep, dm);
            foreach (var l in loi) Console.WriteLine("[LỖI] " + l);
            Console.WriteLine($"=> Đã áp dụng {n} lựa chọn; từ điển {Path.Combine(kho.ThuMuc, KhoGia.TenTuDien)} sẽ tự khớp các tên này ở kỳ sau.");
            return loi.Count > 0 ? 2 : 0;
        }

        private static int CapNhat(Dictionary<string, string?> tc, KhoGia kho, DanhMucVatTu dm)
        {
            if (!tc.TryGetValue("tinh", out var tinh) || string.IsNullOrWhiteSpace(tinh)) throw new ArgumentException("Thiếu tên tỉnh: --tinh <tên>, ví dụ --tinh \"Bắc Ninh\".");
            var cauHinh = tc.TryGetValue("nguon", out var n) && n != null ? CauHinhNguon.DocTep(n) : CauHinhNguon.MacDinh();
            tc.TryGetValue("url", out var url);
            var kq = new CapNhatGia(kho, dm).CapNhatAsync(tinh!, cauHinh.TheoTinh(tinh!), url, tc.ContainsKey("chi-xem")).GetAwaiter().GetResult();
            var dong = new List<string> { $"[{DateTime.Now:yyyy-MM-dd HH:mm}] Cập nhật công bố giá {tinh}" };
            if (tc.ContainsKey("chi-xem")) dong.AddRange(kq.UngVien.Select(v => "  - " + v));
            dong.AddRange(kq.NhatKy.Select(x => "  " + x));
            int canChon = kq.KyMoi.Sum(k => BaoCao.Dem(k).CanChon);
            foreach (var k in kq.KyMoi.Where(k => BaoCao.Dem(k).CanChon > 0))
                dong.Add($"  => Cần chọn mã: mở {kho.DuongDanKy(k.Tinh, k.Ky, "_can_chon.csv")}, điền cột chon_ma rồi chạy 'nhaxuong gia chon <tệp>'.");
            foreach (var d in dong) Console.WriteLine(d);
            Directory.CreateDirectory(Path.Combine(kho.ThuMuc, VanBan.Slug(tinh!)));
            File.AppendAllLines(Path.Combine(kho.ThuMuc, VanBan.Slug(tinh!), "cap_nhat.log"), dong);
            if (kq.KyMoi.Count > 0) return canChon > 0 ? 11 : 10;
            return kq.CoLoi ? 2 : 0;
        }

        private static string Tien(double? v) => v == null ? "" : v.Value.ToString("#,0.##", CultureInfo.InvariantCulture).Replace(',', '.');
        private static string Cat(string s, int n) => s.Length <= n ? s : s.Substring(0, n - 1) + "…";

        private static void InBang(List<string[]> bang)
        {
            int soCot = bang[0].Length;
            var rong = Enumerable.Range(0, soCot).Select(c => bang.Max(r => r[c].Length)).ToArray();
            bool laSo(int c) => c is 6 or 7;
            foreach (var r in bang)
                Console.WriteLine(string.Join("  ", Enumerable.Range(0, soCot).Select(c => laSo(c) ? r[c].PadLeft(rong[c]) : r[c].PadRight(rong[c]))).TrimEnd());
        }
    }
}
