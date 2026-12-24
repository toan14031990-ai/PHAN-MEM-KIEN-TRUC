using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.SketchUp;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong sketchup</c>: mô hình 3D chi tiết cho SketchUp, cấu kiện lặp lại là component dùng chung.
    /// Mã thoát: 0 đạt; 1 sai lệnh; 2 dữ liệu lỗi.</summary>
    public static class LenhSketchUp
    {
        public const string HuongDan = @"nhaxuong sketchup <tep.json> --xuat <ten> [tuỳ chọn]

Xuất mô hình cho SketchUp, tên tệp chỉ dùng chữ không dấu:
  <ten>.bat + <ten>.rb   Bấm đúp <ten>.bat: mở SketchUp, tự dựng mô hình rồi lưu <ten>.skp. Có component, tag, vật liệu.
  <ten>.dae              Cho máy không chạy được .bat: SketchUp > File > Import > COLLADA (.dae). Không có tag.

Cửa có khung, cánh, kính, nan như tờ chi tiết cửa; kính trong suốt; tôn có sóng; cầu thang, lan can, vách ngăn WC.
Tệp IFC (nhaxuong ifc) vẫn dùng cho Revit, Tekla; SketchUp đọc IFC thì mỗi cấu kiện thành một component riêng.

Tuỳ chọn:
  --phoi-mau <tep.json>   Đổi màu mặt ngoài, vd {""tonMai"": ""#8A2B2B"", ""diem"": ""#8A2B2B""}; mục không ghi giữ màu mặc định
  --khong-canh-quan       Không thêm cây, xe, người, hàng rào, đường quanh nhà
  --chuan-ban-ve, --quy-tac, --quy-tac-kien-truc, --quy-tac-ket-cau <tep.json>   Như các lệnh khác";

        public static int Chay(string[] a)
        {
            if (a.Length == 0 || a.Contains("--help") || a.Contains("-h")) { Console.WriteLine(HuongDan); return a.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string?>(); var viTri = new List<string>();
            bool canhQuan = !a.Contains("--khong-canh-quan"); a = a.Where(x => x != "--khong-canh-quan").ToArray();
            var coGiaTri = new[] { "--phoi-mau", "--xuat", "--chuan-ban-ve", "--quy-tac", "--quy-tac-kien-truc", "--quy-tac-ket-cau" };
            for (int i = 0; i < a.Length; i++)
            {
                if (coGiaTri.Contains(a[i]))
                {
                    if (i + 1 >= a.Length) { Console.Error.WriteLine($"Tuỳ chọn {a[i]} cần một giá trị."); return 1; }
                    tc[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var xuat) || string.IsNullOrWhiteSpace(xuat)) { Console.Error.WriteLine("Thiếu --xuat <ten>.\n\n" + HuongDan); return 1; }
            var goc = Path.GetFullPath(xuat!);
            foreach (var duoi in new[] { ".dae", ".rb", ".bat", ".skp" }) if (goc.EndsWith(duoi, StringComparison.OrdinalIgnoreCase)) goc = goc.Substring(0, goc.Length - duoi.Length);
            string ten = Path.GetFileName(goc);
            try { GhiRuby.GhiBat(ten); } catch (ArgumentException ex) { Console.Error.WriteLine(ex.Message); return 1; }

            var (kq, _) = Program.DocVaDung(viTri[0], tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không xuất SketchUp vì dữ liệu nhập có lỗi."); return 2; }
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) && cb != null ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            PhoiMau? mau = null;
            if (tc.TryGetValue("phoi-mau", out var pm) && pm != null)
                try { mau = PhoiMau.DocTep(pm); } catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException) { Console.Error.WriteLine(ex.Message); return 2; }
            var canh = XuatSketchUp.Ghi(kq.MoHinh!, chuan, goc, mau, canhQuan);
            Console.WriteLine($"=> Đã xuất {ten}.bat, {ten}.rb ({new FileInfo(goc + ".rb").Length / 1024.0 / 1024:0.0} MB), {ten}.dae ({new FileInfo(goc + ".dae").Length / 1024.0 / 1024:0.0} MB).");
            Console.WriteLine($"   {canh.Khuon.Count} component, {canh.BanSao.Count} bản sao, {canh.VatLieu.Count} vật liệu.");
            foreach (var g in canh.BanSao.GroupBy(b => b.Nhan).OrderBy(g => g.Key)) Console.WriteLine($"   {g.Key,-22} {g.Count(),6} bản sao từ {g.Select(b => b.Khuon).Distinct().Count(),4} component");
            foreach (var c in canh.ChuaXuat.Distinct()) Console.WriteLine("   [CHƯA XUẤT] " + c);
            return 0;
        }
    }
}
