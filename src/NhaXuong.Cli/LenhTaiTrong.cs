using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.Xuat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong taitrong</c>: lập tải trọng và tổ hợp, xuất Excel + CSV. Mã thoát: 0 thành công, 1 sai lệnh, 2 dữ liệu lỗi.</summary>
    public static class LenhTaiTrong
    {
        private const string HuongDan = @"nhaxuong taitrong <tep.json> --xuat <tep.xlsx | thu_muc> [tuỳ chọn]

Lập tải trọng (tĩnh tải, hoạt tải, gió, cầu trục) lên từng khung ngang và tổ hợp tải trọng theo TCVN 2737:2023.
Chưa giải khung (mốc 8). Xuất bảng Excel (mỗi bảng một trang, có công thức để kiểm tra tay) và CSV.

Tuỳ chọn:
  --xuat <tep.xlsx|thu_muc>   Tệp Excel đầu ra, hoặc thư mục (tên tệp tự đặt <ten>_TAI-TRONG.xlsx). CSV ghi vào thư mục <ten>_TAI-TRONG_csv bên cạnh.
  --dinh-dang <xlsx|csv|ca-hai>  Mặc định ca-hai
  --cau-hinh-tai <tep.json>   Bảng hệ số thay cho mặc định (tai_trong.json)
  --tai-trong <tep.json>      Khai báo tải riêng (catalogue cầu trục, sàn thao tác, W0…) thay cho mục ""taiTrong"" trong tệp mô hình
  --quy-tac <tep.json>        Quy tắc thiết kế (như lệnh ve)
  --quy-tac-kien-truc <tep.json>";

        public static int Chay(string[] a)
        {
            if (a.Length == 0 || a.Contains("--help") || a.Contains("-h")) { Console.WriteLine(HuongDan); return a.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string>();
            var viTri = new List<string>();
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] is "--xuat" or "--dinh-dang" or "--cau-hinh-tai" or "--tai-trong" or "--quy-tac" or "--quy-tac-kien-truc")
                {
                    if (i + 1 >= a.Length) { Console.Error.WriteLine($"Tuỳ chọn {a[i]} cần một giá trị."); return 1; }
                    tc[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Thiếu đường dẫn tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var xuat)) { Console.Error.WriteLine("Thiếu --xuat <tep.xlsx|thu_muc>.\n\n" + HuongDan); return 1; }
            string dinhDang = tc.TryGetValue("dinh-dang", out var dd) ? dd : "ca-hai";
            if (dinhDang is not ("xlsx" or "csv" or "ca-hai")) { Console.Error.WriteLine($"--dinh-dang '{dinhDang}' không hợp lệ (xlsx, csv, ca-hai)."); return 1; }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }

            var doc = DocGhiMoHinh.DocTep(tep);
            In(doc.ThongBao);
            if (doc.CongTrinh == null) return 2;
            var qt = tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var qkt = tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : QuyTacKienTruc.MacDinh();
            var dung = DungMoHinh.Dung(doc.CongTrinh, qt, qkt);
            In(new DanhSachThongBao { }.Also(l => l.AddRange(dung.ThongBao.Where(t => t.MucDo != MucDo.ThongTin))));
            if (!dung.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi, không lập tải."); return 2; }

            CauHinhTaiTrong ch;
            KhaiBaoTaiTrong kb;
            try
            {
                ch = tc.TryGetValue("cau-hinh-tai", out var c) ? CauHinhTaiTrong.DocTep(c) : CauHinhTaiTrong.MacDinh();
                kb = tc.TryGetValue("tai-trong", out var t) ? KhaiBaoTaiTrong.DocTep(t) : KhaiBaoTaiTrong.DocTuMoHinh(tep);
            }
            catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException)
            {
                Console.Error.WriteLine("Không đọc được tệp cấu hình / khai báo tải: " + ex.Message);
                return 2;
            }
            KetQuaTaiTrong kq;
            try { kq = LapTaiTrong.Lap(dung.MoHinh!, ch, kb); }
            catch (ArgumentException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            In(kq.ThongBao);
            if (kq.ThongBao.CoLoi) { Console.WriteLine("=> Khai báo tải có lỗi."); return 2; }

            string ten = Path.GetFileNameWithoutExtension(tep);
            string xlsx = xuat.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? xuat : Path.Combine(xuat, ten + "_TAI-TRONG.xlsx");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(xlsx))!);
            if (dinhDang != "csv")
            {
                GhiBang.GhiXlsx(kq.Bang, xlsx);
                Console.WriteLine($"=> Đã xuất {xlsx} ({kq.Bang.Count} trang: {string.Join(", ", kq.Bang.Select(b => b.Ten))}).");
            }
            if (dinhDang != "xlsx")
            {
                string thuMuc = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(xlsx))!, Path.GetFileNameWithoutExtension(xlsx) + "_csv");
                Directory.CreateDirectory(thuMuc);
                foreach (var b in kq.Bang) GhiBang.GhiCsv(b, Path.Combine(thuMuc, b.Ten + ".csv"));
                Console.WriteLine($"=> Đã xuất {kq.Bang.Count} tệp CSV vào {thuMuc}");
            }
            TomTat(kq);
            return 0;
        }

        private static void TomTat(KetQuaTaiTrong kq)
        {
            if (kq.Gio is { } g)
                Console.WriteLine($"[GIÓ] Vùng {g.Vung}, địa hình {g.DiaHinh}: W0 = {g.W0:0.000} → W3s,10 = {g.W3s10:0.000} kN/m²; h = ze = {g.H:0.00} m, k = {g.K:0.000}, Gf = {g.Gf:0.00} → Wk/c = {g.WDonVi:0.000} kN/m² (tính toán ×{g.GammaF:0.0} = {g.WDonVi * g.GammaF:0.000}).");
            foreach (var c in kq.CauTruc)
                Console.WriteLine($"[CẦU TRỤC] Nhịp {c.Nhip}: {c.SoCauTruc} × {c.SucNang:0.#} T, Pmax = {c.PMax:0.0} kN, Pmin = {c.PMin:0.0} kN, Σy = {c.TongY:0.000} → Dmax = {c.DMax:0.0}, Dmin = {c.DMin:0.0}, T = {c.T:0.00} kN (tiêu chuẩn).");
            var k = kq.Khung.OrderByDescending(x => x.BeRongTai).ThenBy(x => Math.Abs(x.X - kq.Khung.Average(y => y.X))).FirstOrDefault();
            if (k != null)
            {
                var tt = kq.TruongHop.Where(t => t.TacDong == "TT").Sum(t => k.TongDung(t.Ma));
                Console.WriteLine($"[KHUNG {k.Ten}] bề rộng nhận tải {k.BeRongTai:0.###} m: tổng tĩnh tải đứng {tt:0.0} kN; {k.Tai.Count} tải phần tử.");
            }
            Console.WriteLine($"=> {kq.Khung.Count} khung, {kq.TruongHop.Count} trường hợp tải, {kq.ToHop.Count} tổ hợp.");
        }

        private static void In(DanhSachThongBao tb) { foreach (var t in tb) Console.WriteLine(t); }

        private static T Also<T>(this T o, Action<T> a) { a(o); return o; }
    }
}
