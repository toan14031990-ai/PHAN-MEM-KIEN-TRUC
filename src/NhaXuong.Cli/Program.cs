using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.Cli
{
    /// <summary>Mã thoát: 0 thành công; 1 sai cú pháp lệnh; 2 dữ liệu nhập có lỗi; 3 đã xuất nhưng tự kiểm tra bản vẽ còn vấn đề.</summary>
    public static class Program
    {
        private const string HuongDan = @"NHÀ XƯỞNG – công cụ dòng lệnh

Cách dùng:
  nhaxuong ve <tep.json> -o <thu_muc> [tuỳ chọn]   Kiểm tra dữ liệu, dựng mô hình, xuất bản vẽ DXF
  nhaxuong kiemtra <tep.json> [tuỳ chọn]           Chỉ kiểm tra dữ liệu nhập
  nhaxuong gia nhap|tim|chon …                      Công bố giá vật liệu của tỉnh (xem: nhaxuong gia --help)
  nhaxuong dinhmuc tim|kiemtra|gan|chon|doichieu …  Gán mã hiệu định mức (xem: nhaxuong dinhmuc --help)

Tuỳ chọn:
  --ty-le <100|200|…>        Cố định tỷ lệ (mặc định: tự chọn 1:100 hoặc 1:200)
  --kho <A1|A0|…>            Khổ giấy (mặc định A1)
  --chuan-ban-ve <tep.json>  Tệp chuẩn trình bày (layer, chữ, dim, khung tên) thay cho mặc định
  --quy-tac <tep.json>       Tệp quy tắc thiết kế thay cho mặc định
  --png                      Sau khi xuất DXF, gọi tools/ve_png.py để render ảnh PNG kiểm tra
  --ngay <dd/MM/yyyy>        Ngày ghi trong khung tên";

        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length == 0 || args[0] is "-h" or "--help" or "help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            try
            {
                var lenh = args[0];
                if (lenh == "gia") return LenhGia.Chay(args.Skip(1).ToArray());
                if (lenh == "dinhmuc") return LenhDinhMuc.Chay(args.Skip(1).ToArray());
                var tuyChon = DocTuyChon(args.Skip(1).ToArray(), out var viTri);
                if (viTri.Count != 1) { Console.Error.WriteLine("Thiếu đường dẫn tệp mô hình .json.\n\n" + HuongDan); return 1; }
                return lenh switch
                {
                    "ve" => Ve(viTri[0], tuyChon),
                    "kiemtra" => KiemTra(viTri[0], tuyChon),
                    _ => SaiLenh(lenh),
                };
            }
            catch (ArgumentException ex) { Console.Error.WriteLine(ex.Message); return 1; }
        }

        private static int SaiLenh(string l) { Console.Error.WriteLine($"Không có lệnh '{l}'.\n\n" + HuongDan); return 1; }

        private static Dictionary<string, string?> DocTuyChon(string[] a, out List<string> viTri)
        {
            var d = new Dictionary<string, string?>();
            viTri = new List<string>();
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "--png") d["png"] = null;
                else if (a[i] is "-o" or "--ra" or "--ty-le" or "--kho" or "--chuan-ban-ve" or "--quy-tac" or "--ngay")
                {
                    if (i + 1 >= a.Length) throw new ArgumentException($"Tuỳ chọn {a[i]} cần một giá trị.");
                    d[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i].StartsWith("-")) throw new ArgumentException($"Không hiểu tuỳ chọn '{a[i]}'.");
                else viTri.Add(a[i]);
            }
            return d;
        }

        private static (KetQuaDung? Kq, string Ten) DocVaDung(string tep, Dictionary<string, string?> tc)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return (null, ""); }
            var doc = DocGhiMoHinh.DocTep(tep);
            InThongBao(doc.ThongBao);
            if (doc.CongTrinh == null) return (null, "");
            var qt = tc.TryGetValue("quy-tac", out var q) && q != null ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var kq = DungMoHinh.Dung(doc.CongTrinh, qt);
            InThongBao(kq.ThongBao);
            return (kq, Path.GetFileNameWithoutExtension(tep));
        }

        private static int KiemTra(string tep, Dictionary<string, string?> tc)
        {
            var (kq, _) = DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi, hãy sửa các ô được nêu ở trên."); return 2; }
            Console.WriteLine($"=> Dữ liệu hợp lệ: {kq.MoHinh!.LuoiTruc.TrucNgang.Count} trục ngang, {kq.MoHinh.LuoiTruc.TrucDoc.Count} trục dọc, {kq.MoHinh.Cot.Count} cột.");
            return 0;
        }

        private static int Ve(string tep, Dictionary<string, string?> tc)
        {
            if (!tc.TryGetValue("o", out var thuMuc) || thuMuc == null) throw new ArgumentException("Thiếu thư mục đầu ra: -o <thu_muc>.");
            var (kq, ten) = DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không xuất bản vẽ vì dữ liệu nhập có lỗi."); return 2; }
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) && cb != null ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            var tuyChon = new TuyChonMatBang { KhoGiay = tc.TryGetValue("kho", out var k) && k != null ? k : "A1" };
            if (tc.TryGetValue("ty-le", out var tl) && tl != null)
                tuyChon.TyLe = int.TryParse(tl, out var t) && t > 0 ? t : throw new ArgumentException($"Tỷ lệ '{tl}' không hợp lệ, ví dụ: --ty-le 200.");
            if (tc.TryGetValue("ngay", out var ng) && ng != null) tuyChon.Ngay = ng;

            Directory.CreateDirectory(thuMuc);
            var to = new MatBangDinhVi(kq.MoHinh!, chuan, tuyChon).Tao();
            var duong = Path.Combine(thuMuc, $"{ten}_MB-DINH-VI.dxf");
            new BoGhiDxf().Ghi(to, chuan, duong);
            foreach (var g in to.GhiChuBoCuc) Console.WriteLine("[CẢNH BÁO] " + g);
            Console.WriteLine($"=> Đã xuất {duong} (khổ {to.KhoGiay}, tỷ lệ 1:{to.TyLe}, {kq.MoHinh!.Cot.Count} cột).");

            var loi = KiemTraBanVe.KiemTra(to, chuan);
            if (loi.Count > 0)
            {
                Console.WriteLine($"[TỰ KIỂM TRA] {loi.Count} vấn đề trình bày:");
                foreach (var l in loi.Take(30)) Console.WriteLine("  - " + l);
            }
            else Console.WriteLine("[TỰ KIỂM TRA] Không phát hiện chữ chồng chữ, chữ đè đường kích thước hay tràn khung.");

            if (tc.ContainsKey("png")) VePng(duong);
            return loi.Count > 0 ? 3 : 0;
        }

        private static void VePng(string dxf)
        {
            var script = TimScript();
            if (script == null) { Console.WriteLine("[PNG] Không tìm thấy tools/ve_png.py, bỏ qua bước render."); return; }
            var png = Path.ChangeExtension(dxf, ".png");
            try
            {
                var p = Process.Start(new ProcessStartInfo("python3", $"-I \"{script}\" \"{dxf}\" \"{png}\"") { UseShellExecute = false })!;
                p.WaitForExit();
                Console.WriteLine(p.ExitCode == 0 ? $"[PNG] Đã render {png}" : "[PNG] Render thất bại (cần python3 + ezdxf + matplotlib).");
            }
            catch (Exception ex) { Console.WriteLine("[PNG] Không chạy được python3: " + ex.Message); }
        }

        private static string? TimScript()
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null)
            {
                var f = Path.Combine(d.FullName, "tools", "ve_png.py");
                if (File.Exists(f)) return f;
                d = d.Parent;
            }
            return null;
        }

        private static void InThongBao(DanhSachThongBao tb)
        {
            foreach (var t in tb) Console.WriteLine(t);
        }
    }
}
