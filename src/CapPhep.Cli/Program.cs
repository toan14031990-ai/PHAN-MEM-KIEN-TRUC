using System;
using System.IO;
using System.Linq;
using System.Text;
using CapPhep.Core.BaoCao;
using CapPhep.Core.CauHinh;
using CapPhep.Core.DocTep;
using CapPhep.Core.QuyTac;
using CapPhep.TepTin;

namespace CapPhep.Cli
{
    /// <summary>
    /// capphep phanloai &lt;ho_so.json&gt; [--docx ket_qua.docx] [--md ket_qua.md] [--cauhinh thu_muc]
    /// capphep docgcn &lt;gcn.pdf|.docx|.txt&gt; [-o ho_so.json]
    /// </summary>
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            try
            {
                if (args.Length < 2) return HuongDan();
                return args[0].ToLowerInvariant() switch
                {
                    "phanloai" => PhanLoai(args),
                    "docgcn" => DocGcn(args),
                    "chinhta" => ChinhTa(args),
                    _ => HuongDan(),
                };
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Lỗi: " + ex.Message);
                return 1;
            }
        }

        private static string? TuyChon(string[] args, params string[] ten)
        {
            for (int i = 0; i < args.Length - 1; i++)
                if (ten.Contains(args[i])) return args[i + 1];
            return null;
        }

        private static int PhanLoai(string[] args)
        {
            var hs = BaoCaoVanBan.DocHoSo(args[1]);
            var thuMuc = TuyChon(args, "--cauhinh");
            var bo = new PhanLoaiDuAn(thuMuc == null ? CauHinhCapPhep.MacDinh() : CauHinhCapPhep.Doc(thuMuc));
            var kq = bo.PhanLoai(hs);
            foreach (var d in BaoCaoVanBan.TomTat(kq)) Console.WriteLine(d);
            foreach (var c in kq.CanhBao) Console.WriteLine("! " + c);

            var md = TuyChon(args, "--md");
            if (md != null) { File.WriteAllText(md, BaoCaoVanBan.Markdown(kq), Encoding.UTF8); Console.WriteLine("Đã ghi " + md); }
            var docx = TuyChon(args, "--docx");
            if (docx != null) { XuatWord.Ghi(kq, docx); Console.WriteLine("Đã ghi " + docx); }
            var boHoSo = TuyChon(args, "--hoso");
            if (boHoSo != null)
            {
                var x = XuatBoHoSo.Xuat(kq, boHoSo, false, thuMuc == null ? CauHinhCapPhep.MacDinh() : CauHinhCapPhep.Doc(thuMuc));
                Console.WriteLine("Đã lập bộ hồ sơ: " + x.ThuMuc);
                foreach (var v in x.VanBan) Console.WriteLine("  " + v.TenTep);
            }
            return 0;
        }

        private static int DocGcn(string[] args)
        {
            var chu = DocChuTuTep.Doc(args[1]);
            if (!DocChuTuTep.CoLopChu(chu))
            {
                Console.Error.WriteLine("Tệp là bản scan, không có lớp chữ. Mở bằng chương trình Windows (CapPhep.UngDung) để nhận dạng chữ (OCR), hoặc nhập tay vào tệp JSON.");
                return 2;
            }
            var ct = CapPhep.Core.ChinhTa.KiemTraChinhTa.MacDinh.Sua(chu);
            if (ct.DaSua.Count > 0) Console.WriteLine($"Đã sửa chính tả {ct.DaSua.Count} chỗ; nghi ngờ {ct.NghiNgo.Count} chỗ.");
            var r = DocGiayChungNhan.Doc(ct.VanBan);
            Console.WriteLine("Đã đọc: " + string.Join(", ", r.DaDoc));
            if (r.ChuaDoc.Count > 0) Console.WriteLine("Chưa đọc được (nhập tay): " + string.Join(", ", r.ChuaDoc));
            var ra = TuyChon(args, "-o", "--ra") ?? Path.ChangeExtension(args[1], ".json");
            BaoCaoVanBan.GhiHoSo(r.HoSo, ra);
            Console.WriteLine("Đã ghi hồ sơ " + ra + ". Bổ sung danh sách công trình rồi chạy: capphep phanloai " + ra);
            return 0;
        }

        private static int ChinhTa(string[] args)
        {
            var kq = CapPhep.Core.ChinhTa.KiemTraChinhTa.MacDinh.Sua(File.ReadAllText(args[1], Encoding.UTF8));
            Console.WriteLine($"Ký tự rác đã bỏ: {kq.SoKyTuRac}");
            Console.WriteLine($"Đã sửa ({kq.DaSua.Count}): " + string.Join("\n  ", kq.DaSua.Select(x => x + "   (" + x.NgCanh + ")")));
            Console.WriteLine($"Nghi ngờ ({kq.NghiNgo.Count}): " + string.Join("; ", kq.NghiNgo.Select(n => n.Goc)));
            var ra = TuyChon(args, "-o");
            if (ra != null) File.WriteAllText(ra, kq.VanBan, Encoding.UTF8);
            return 0;
        }

        private static int HuongDan()
        {
            Console.WriteLine("Phân loại hồ sơ cấp phép xây dựng (NĐ 217/2026, Luật XD 135/2025, TT 34/2026, NĐ 105/2025)");
            Console.WriteLine("  capphep docgcn <gcn.pdf|.docx|.txt> [-o ho_so.json]");
            Console.WriteLine("  capphep chinhta <van_ban.txt> [-o da_sua.txt]");
            Console.WriteLine("  capphep phanloai <ho_so.json> [--docx ket_qua.docx] [--md ket_qua.md] [--hoso thu_muc_luu_bo_ho_so] [--cauhinh thu_muc_json]");
            return 1;
        }
    }
}
