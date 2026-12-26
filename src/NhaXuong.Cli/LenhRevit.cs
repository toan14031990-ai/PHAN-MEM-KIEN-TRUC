using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Revit.KeHoach;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong revit</c>: lập KẾ HOẠCH DỰNG REVIT (JSON) từ mô hình, chạy tự kiểm tra, không cần Revit.
    /// Add-in NhaXuong.Revit đọc thẳng tệp này (lệnh Dựng mô hình → chọn tệp *_KE-HOACH-REVIT.json).
    /// Mã thoát: 0 đạt; 1 sai lệnh; 2 dữ liệu lỗi; 3 đã ghi nhưng tự kiểm tra có mục KHÔNG ĐẠT.</summary>
    public static class LenhRevit
    {
        public const string HuongDan = @"nhaxuong revit <tep.json> --xuat <ten_KE-HOACH-REVIT.json> [tuỳ chọn]

Lập kế hoạch dựng mô hình Revit (Level, trục, loại family, cột, dầm/kèo/xà gồ/giằng, móng, cọc, tường, cửa, sàn, mái)
từ cùng mô hình 3D dùng cho IFC, rồi tự kiểm tra (đủ phần tử theo mã IFC, cột có móng, cửa trong tường chủ, mái phủ kín…).
Mở trong Revit 2026: tab Nhà xưởng → Dựng mô hình → chọn tệp kế hoạch này (hoặc chọn thẳng tệp mô hình .json).

Tuỳ chọn:
  --xuat <tep.json>           Tệp kế hoạch (bắt buộc)
  --chi-kien-truc | --chi-ket-cau   Chỉ dựng một phần
  --quy-tac, --quy-tac-kien-truc, --quy-tac-ket-cau <tep.json>   Như các lệnh khác

KẾT QUẢ LÀ THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký.";

        public static int Chay(string[] a)
        {
            if (a.Length == 0 || a.Contains("--help") || a.Contains("-h")) { Console.WriteLine(HuongDan); return a.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string?>();
            var viTri = new List<string>();
            var coGiaTri = new[] { "--xuat", "--quy-tac", "--quy-tac-kien-truc", "--quy-tac-ket-cau" };
            for (int i = 0; i < a.Length; i++)
            {
                if (coGiaTri.Contains(a[i]))
                {
                    if (i + 1 >= a.Length) { Console.Error.WriteLine($"Tuỳ chọn {a[i]} cần một giá trị."); return 1; }
                    tc[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i] == "--chi-kien-truc" || a[i] == "--chi-ket-cau") tc[a[i].TrimStart('-')] = null;
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var xuat) || string.IsNullOrWhiteSpace(xuat)) { Console.Error.WriteLine("Thiếu --xuat <tep.json>.\n\n" + HuongDan); return 1; }
            if (!xuat!.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) xuat += ".json";

            var (kq, _) = Program.DocVaDung(viTri[0], tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không lập kế hoạch Revit vì dữ liệu nhập có lỗi."); return 2; }
            var tuyChon = tc.ContainsKey("chi-kien-truc") ? TuyChonKeHoach.ChiKienTruc() : tc.ContainsKey("chi-ket-cau") ? TuyChonKeHoach.ChiKetCau() : new TuyChonKeHoach();
            var m3 = DungMoHinh3D.Dung(kq.MoHinh!);
            var k = LapKeHoach.Lap(kq.MoHinh!, m3, tuyChon, Path.GetFileName(viTri[0]));
            var duong = Path.GetFullPath(xuat);
            Directory.CreateDirectory(Path.GetDirectoryName(duong)!);
            File.WriteAllText(duong, LuuKeHoach.Ghi(k), new UTF8Encoding(false));

            Console.WriteLine($"=> Đã ghi kế hoạch Revit {xuat}: level {k.CaoDo.Count}, trục {k.Truc.Count}, loại {k.Loai.Count}, cột {k.Cot.Count}, thanh {k.Thanh.Count}, "
                + $"móng {k.Mong.Count}, tường {k.Tuong.Count}, cửa {k.Cua.Count}, sàn {k.San.Count}, mái {k.Mai.Count}, trần {k.Tran.Count}, đèn {k.Den.Count}, cầu thang {k.CauThang.Count}, "
                + $"thiết bị vệ sinh {k.ThietBi.Count}, phòng {k.Phong.Count}, trang trí mặt tiền {k.TrangTri.Count} nhóm; thuộc tính NX_… {k.ThuocTinh.Count} phần tử.");
            Console.WriteLine($"   Tiết diện: {k.GhiChuTietDien}");
            foreach (var g in k.GhiChu) Console.WriteLine("   [GHI CHÚ] " + g);
            int khongDat = 0;
            foreach (var d in k.KiemTra)
            {
                if (!d.Dat) khongDat++;
                Console.WriteLine($"   [{(d.Dat ? "ĐẠT" : "KHÔNG ĐẠT")}] {d.NoiDung}");
            }
            Console.WriteLine(khongDat == 0 ? "=> Tự kiểm tra kế hoạch: ĐẠT." : $"=> Tự kiểm tra kế hoạch: {khongDat} mục KHÔNG ĐẠT.");
            return khongDat == 0 ? 0 : 3;
        }
    }
}
