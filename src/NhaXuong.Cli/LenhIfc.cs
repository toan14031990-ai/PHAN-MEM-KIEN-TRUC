using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Ifc;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong ifc</c> (mốc 9): dựng mô hình → mô hình 3D trung lập → tệp IFC4.
    /// Mã thoát: 0 đạt; 1 sai lệnh; 2 dữ liệu lỗi; 3 đã xuất nhưng kiểm tra IfcOpenShell (--kiem-tra) báo lỗi.</summary>
    public static class LenhIfc
    {
        public const string HuongDan = @"nhaxuong ifc <tep.json> --xuat <ten.ifc> [tuỳ chọn]

Xuất mô hình (kiến trúc + kết cấu) ra IFC4 (ISO 16739-1:2018, đơn vị mm, gốc giao trục 1-A, ±0.000 = nền xưởng):
  IfcGrid (lưới trục), IfcBuildingStorey (móng, tầng 1, tầng văn phòng, vai cột, đỉnh cột), IfcColumn (cột khung,
  cột hồi, cột văn phòng), IfcBeam (kèo / dầm mái, nách vát, dầm cầu trục, dầm sàn, giằng móng), IfcMember (xà gồ mái,
  xà gồ tường, giằng mái, giằng cột, thanh chống), IfcWall (tường xây, tấm bao che, vách ngăn) + IfcOpeningElement +
  IfcDoor / IfcWindow, IfcSlab (nền, sàn văn phòng có lỗ thang), IfcRoof + IfcSlab ROOF, IfcFooting (móng đơn, đài cọc,
  móng băng, có cổ móng), IfcPile. Mỗi phần tử có vật liệu, Pset_*Common, Pset NhaXuong_ThongTin (mã, ký hiệu,
  tiết diện, nguồn tiết diện) và khối lượng cơ bản. GlobalId cố định theo mã phần tử: xuất lại sau khi sửa vẫn giữ id.

Tiết diện lấy từ mô hình đưa vào: dùng <goc>_DA-THIET-KE.json của lệnh hosokc để có tiết diện ĐÃ TÍNH.

Tuỳ chọn:
  --xuat <ten.ifc>            Tệp IFC đầu ra (bắt buộc)
  --kiem-tra                  Ghi thêm <ten>_KIEM-TRA-IFC.json (giá trị kỳ vọng), chạy tools/kiem_tra_ifc.py
                              (python3 + ifcopenshell) mở lại tệp, kiểm tra đủ đối tượng, đúng vị trí,
                              ghi <ten>_BAO-CAO-KIEM-TRA-IFC.md
  --tac-gia <ten>             Tác giả ghi trong tệp
  --ngay <dd/MM/yyyy>         Ngày ghi trong tệp (mặc định hôm nay)
  --quy-tac, --quy-tac-kien-truc, --quy-tac-ket-cau <tep.json>   Như các lệnh khác

KẾT QUẢ LÀ THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký.";

        public static int Chay(string[] a)
        {
            if (a.Length == 0 || a.Contains("--help") || a.Contains("-h")) { Console.WriteLine(HuongDan); return a.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string?>();
            var viTri = new List<string>();
            var coGiaTri = new[] { "--xuat", "--tac-gia", "--ngay", "--quy-tac", "--quy-tac-kien-truc", "--quy-tac-ket-cau" };
            for (int i = 0; i < a.Length; i++)
            {
                if (coGiaTri.Contains(a[i]))
                {
                    if (i + 1 >= a.Length) { Console.Error.WriteLine($"Tuỳ chọn {a[i]} cần một giá trị."); return 1; }
                    tc[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i] == "--kiem-tra") tc["kiem-tra"] = null;
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var xuat) || string.IsNullOrWhiteSpace(xuat)) { Console.Error.WriteLine("Thiếu --xuat <ten.ifc>.\n\n" + HuongDan); return 1; }
            if (!xuat!.EndsWith(".ifc", StringComparison.OrdinalIgnoreCase)) xuat += ".ifc";

            var sw = Stopwatch.StartNew();
            var (kq, _) = Program.DocVaDung(viTri[0], tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không xuất IFC vì dữ liệu nhập có lỗi."); return 2; }
            var m3 = DungMoHinh3D.Dung(kq.MoHinh!);
            DateTime tg = DateTime.Now;
            if (tc.TryGetValue("ngay", out var ng) && ng != null)
            {
                if (!DateTime.TryParseExact(ng, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tg)) { Console.Error.WriteLine($"Ngày '{ng}' không đúng dạng dd/MM/yyyy."); return 1; }
                tg = tg.AddHours(8);
            }
            var tuyChon = new TuyChonIfc { ThoiGian = tg, TacGia = tc.TryGetValue("tac-gia", out var tgia) ? tgia ?? "" : "" };
            var duong = Path.GetFullPath(xuat);
            Directory.CreateDirectory(Path.GetDirectoryName(duong)!);
            var ifc = GhiIfc.Ghi(m3, Path.GetFileName(duong), tuyChon);
            File.WriteAllText(duong, ifc.NoiDung, new UTF8Encoding(false));

            Console.WriteLine($"=> Đã xuất {xuat} ({new FileInfo(duong).Length / 1024.0:0} KB, {ifc.SoThucThe} thực thể, {sw.Elapsed.TotalSeconds:0.0} s).");
            Console.WriteLine($"   Cao độ: {string.Join("; ", m3.CaoDo.Select(c => c.Ten))}");
            Console.WriteLine($"   Lưới trục: {m3.Truc.Count(t => t.Ngang)} trục ngang, {m3.Truc.Count(t => !t.Ngang)} trục dọc.");
            foreach (var kv in ifc.DemLop.OrderBy(k => k.Key)) Console.WriteLine($"   {kv.Key,-20} {kv.Value,6}");
            Console.WriteLine($"   Tiết diện: {(m3.TietDienDaTinh ? "ĐÃ TÍNH" : "SƠ BỘ (chạy nhaxuong hosokc rồi xuất từ <goc>_DA-THIET-KE.json)")}.");
            foreach (var c in m3.ChuaXuat) Console.WriteLine("   [CHƯA XUẤT] " + c);

            if (!tc.ContainsKey("kiem-tra")) return 0;
            var bang = Path.Combine(Path.GetDirectoryName(duong)!, Path.GetFileNameWithoutExtension(duong) + "_KIEM-TRA-IFC.json");
            File.WriteAllText(bang, BangKiemTraIfc.Tao(m3, ifc, Path.GetFileName(duong)), new UTF8Encoding(false));
            var baoCao = Path.Combine(Path.GetDirectoryName(duong)!, Path.GetFileNameWithoutExtension(duong) + "_BAO-CAO-KIEM-TRA-IFC.md");
            Console.WriteLine($"=> Đã ghi giá trị kỳ vọng {Path.GetFileName(bang)}; báo cáo kiểm tra: {Path.GetFileName(baoCao)}");
            var script = Program.TimScript("kiem_tra_ifc.py");
            if (script == null) { Console.WriteLine("[KIỂM TRA] Không tìm thấy tools/kiem_tra_ifc.py, bỏ qua."); return 0; }
            try
            {
                var p = Process.Start(new ProcessStartInfo("python3", $"-I \"{script}\" \"{duong}\" \"{bang}\" --bao-cao \"{baoCao}\"") { UseShellExecute = false })!;
                p.WaitForExit();
                if (p.ExitCode == 0) return 0;
                Console.WriteLine(p.ExitCode == 2 ? "[KIỂM TRA] Cần python3 + ifcopenshell (pip install ifcopenshell)." : "[KIỂM TRA] Có mục KHÔNG ĐẠT (xem báo cáo).");
                return p.ExitCode == 2 ? 0 : 3;
            }
            catch (Exception ex) { Console.WriteLine("[KIỂM TRA] Không chạy được python3: " + ex.Message); return 0; }
        }
    }
}
