using System;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.UngDung.DongBo;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>dongbo</c>: nhập bản vẽ CAD đã sửa tay, cập nhật mô hình để mọi hình vẽ lại đều theo.</summary>
    public static class LenhDongBo
    {
        public const string HuongDan = @"nhaxuong dongbo <tep.json> --cad <ban_ve.dwg|dxf> [-o <moi.json>] [--ve <thu_muc>]
    <tep.json> là phương án đã dùng để xuất bản vẽ đó. Phần mềm so từng hình với bản nó tự vẽ, liệt kê chỗ sửa hiểu được,
    chỗ hai hình sửa khác nhau và những nét chưa hiểu, rồi ghi mô hình mới. Tệp CAD và <tep.json> không bị đổi.
    -o <moi.json>          tệp mô hình mới (mặc định: <tep>_da_sua.json cạnh tệp cũ)
    --ve <thu_muc>         vẽ lại luôn bộ bản vẽ kiến trúc (một tệp DXF)
    --chi-xem              chỉ liệt kê, không ghi gì
    --bo <1,3,…>           bỏ qua các chỗ sửa theo số thứ tự trong danh sách
    --chuan-ban-ve <tep.json>, --thu-vien-cua <tep.json>   dùng đúng tệp đã dùng khi xuất, nếu có";

        public static int Chay(string[] a)
        {
            if (a.Length == 0 || a.Contains("-h") || a.Contains("--help")) { Console.WriteLine(HuongDan); return a.Length == 0 ? 1 : 0; }
            string? Lay(string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
            string tep = a[0]; string? cad = Lay("--cad");
            if (cad == null) { Console.Error.WriteLine("Thiếu tệp bản vẽ đã sửa: --cad <ban_ve.dwg|dxf>."); return 1; }
            if (!File.Exists(tep) || !File.Exists(cad)) { Console.Error.WriteLine($"Không tìm thấy tệp '{(File.Exists(tep) ? cad : tep)}'."); return 1; }
            string ra = Lay("-o") ?? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tep))!, Path.GetFileNameWithoutExtension(tep) + "_da_sua.json");
            if (Path.GetFullPath(ra) == Path.GetFullPath(cad)) { Console.Error.WriteLine("Tệp ra trùng với tệp CAD đã sửa."); return 1; }
            var doc = DocGhiMoHinh.DocTep(tep);
            if (doc.CongTrinh == null) { foreach (var t in doc.ThongBao) Console.Error.WriteLine(t); return 2; }
            PhanTichSuaTay p;
            try
            {
                p = PhanTichSuaTay.Chay(doc.CongTrinh, cad, Lay("--chuan-ban-ve") is string cb ? ChuanBanVe.DocTep(cb) : null, Lay("--thu-vien-cua") is string tv ? ThuVienCua.DocTep(tv) : null, Console.WriteLine);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException) { Console.Error.WriteLine(ex.Message); return 2; }

            Console.WriteLine($"Tìm thấy {p.HinhTimThay.Count} hình: {string.Join(", ", p.HinhTimThay.Select(h => $"{h.Ten} ({h.DiemKhop * 100:0}% giữ nguyên)"))}.");
            if (p.HinhKhongThay.Count > 0) Console.WriteLine("Không có trong tệp: " + string.Join(", ", p.HinhKhongThay) + ".");
            foreach (var s in (Lay("--bo") ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                if (int.TryParse(s, out var so) && so >= 1 && so <= p.ThayDoi.Count) p.ThayDoi[so - 1].Chon = false;
                else { Console.Error.WriteLine($"--bo: không có chỗ sửa số {s}."); return 1; }
            Console.WriteLine(p.ThayDoi.Count == 0 ? "Không thấy chỗ sửa nào phần mềm nhận được." : $"{p.ThayDoi.Count} chỗ sửa:");
            for (int i = 0; i < p.ThayDoi.Count; i++) Console.WriteLine($"  {i + 1}. {(p.ThayDoi[i].Chon ? "" : "[bỏ qua] ")}{p.ThayDoi[i]}");
            foreach (var c in p.CanhBao) Console.WriteLine("[CẦN XEM] " + c);

            var kq = p.Ap();
            if (!a.Contains("--chi-xem")) p.ThietKeLai(kq, Console.WriteLine);
            foreach (var g in kq.GhiChu) Console.WriteLine("[GHI CHÚ] " + g);
            foreach (var t in kq.ThongBao) Console.WriteLine(t);
            if (kq.ChuaHieu.Count > 0)
            {
                Console.WriteLine($"{kq.ChuaHieu.Count} chỗ trong bản vẽ phần mềm CHƯA đưa được vào mô hình:");
                foreach (var n in kq.ChuaHieu) Console.WriteLine("  - " + n);
            }
            if (!kq.ThanhCong) { Console.WriteLine("=> Chưa cập nhật được mô hình vì lỗi trên."); return 2; }
            if (a.Contains("--chi-xem")) return 0;
            DocGhiMoHinh.GhiTep(kq.CongTrinh!, ra);
            Console.WriteLine($"=> Đã ghi mô hình mới {ra}.");
            return Lay("--ve") is string thuMuc ? Program.VeLai(ra, thuMuc) : 0;
        }
    }
}
