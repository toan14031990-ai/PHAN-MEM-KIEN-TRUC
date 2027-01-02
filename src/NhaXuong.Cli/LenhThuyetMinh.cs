using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.SongNgu;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.UngDung;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong thuyetminh</c>: thuyết minh kiến trúc, kết cấu, biện pháp thi công ra Word và PDF.</summary>
    public static class LenhThuyetMinh
    {
        public const string HuongDan = @"Xuất thuyết minh ra Word và PDF từ mô hình:
  nhaxuong thuyetminh <tệp.json> --xuat <gốc> [tuỳ chọn]
      Ghi mỗi tập một tệp Word và một tệp PDF cùng nội dung:
        <gốc>_THUYET-MINH-KIEN-TRUC   Thuyết minh kiến trúc
        <gốc>_THUYET-MINH-KET-CAU     Thuyết minh kết cấu, tính theo địa chất và thông số đã nhập
        <gốc>_BIEN-PHAP-THI-CONG      Biện pháp thi công, khớp với lệnh tiendo

Tuỳ chọn:
  --phan <kt,kc,tc>          Chọn tập (mặc định cả ba)
  --chi-word | --chi-pdf     Chỉ ghi một định dạng
  --ngay <dd/MM/yyyy>        Ngày lập ghi trên bìa (mặc định hôm nay)
  --khoi-cong <dd/MM/yyyy>   Ngày khởi công của biện pháp thi công (mặc định thứ Hai tuần sau)
  --song-ngu <trung|anh|han> Ghi thêm bản dịch dưới chữ Việt
  --lam-chu-nhat             Làm cả chủ nhật
  --cau-hinh <tien_do.json>  Trình tự, tổ đội đã sửa
  --chuan-ban-ve <tep.json>  Chuẩn trình bày";

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            string? tep = null, xuat = null;
            var phan = new List<PhanThuyetMinh> { PhanThuyetMinh.KienTruc, PhanThuyetMinh.KetCau, PhanThuyetMinh.ThiCong };
            var tc = new TuyChonThuyetMinh { SongNgu = NgonNgu.DangDung, Ngay = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) };
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                string GiaTri() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"Tuỳ chọn {a} cần một giá trị.");
                DateTime Ngay()
                {
                    var s = GiaTri();
                    return DateTime.TryParseExact(s, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : throw new ArgumentException($"Ngày '{s}' phải viết dạng ngày/tháng/năm, ví dụ 01/03/2027.");
                }
                switch (a)
                {
                    case "--xuat": xuat = GiaTri(); break;
                    case "--phan":
                        phan = GiaTri().Split(',').Select(p => p.Trim().ToLowerInvariant() switch
                        {
                            "kt" => PhanThuyetMinh.KienTruc, "kc" => PhanThuyetMinh.KetCau, "tc" => PhanThuyetMinh.ThiCong,
                            var k => throw new ArgumentException($"Không có tập '{k}'. Chọn kt, kc hoặc tc."),
                        }).Distinct().ToList();
                        break;
                    case "--chi-word": tc.Pdf = false; break;
                    case "--chi-pdf": tc.Word = false; break;
                    case "--ngay": tc.Ngay = Ngay().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); break;
                    case "--khoi-cong": tc.KhoiCong = Ngay(); break;
                    case "--lam-chu-nhat": tc.LamChuNhat = true; break;
                    case "--cau-hinh": tc.CauHinhTienDo = CauHinhTienDo.DocTep(GiaTri()); break;
                    case "--chuan-ban-ve": tc.Chuan = ChuanBanVe.DocTep(GiaTri()); break;
                    default:
                        if (a.StartsWith("-") || tep != null) throw new ArgumentException($"Không hiểu '{a}'.\n\n" + HuongDan);
                        tep = a; break;
                }
            }
            if (!tc.Word && !tc.Pdf) throw new ArgumentException("Chỉ dùng một trong hai tuỳ chọn --chi-word, --chi-pdf.");
            if (tep == null || xuat == null) throw new ArgumentException("Cách dùng: nhaxuong thuyetminh <tệp.json> --xuat <gốc>");
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao.Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;
            if (Path.GetExtension(xuat).ToLowerInvariant() is ".docx" or ".pdf") xuat = Path.Combine(Path.GetDirectoryName(xuat) ?? "", Path.GetFileNameWithoutExtension(xuat));
            tc.Phan.AddRange(phan);
            var kq = XuatThuyetMinh.Xuat(doc.CongTrinh, xuat, tc, Console.WriteLine);
            foreach (var c in kq.CanhBao) Console.WriteLine("[CẢNH BÁO] " + c);
            Console.WriteLine($"=> Đã ghi {string.Join(", ", kq.Tep.Select(Path.GetFileName))}");
            return kq.KetCauDat == false ? 3 : 0;
        }
    }
}
