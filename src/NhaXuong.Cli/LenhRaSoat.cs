using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.ThuyetMinh;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong rasoat</c>: rà soát mô hình theo bảng quy tắc tiêu chuẩn (mốc 12), xuất báo cáo.
    /// Mã thoát: 0 không có lỗi; 1 sai lệnh; 2 dữ liệu nhập lỗi; 3 đã xuất nhưng có lỗi rà soát.</summary>
    public static class LenhRaSoat
    {
        private const string HuongDan = @"nhaxuong rasoat <tep.json> --xuat <thu_muc> [tuỳ chọn]

Rà soát tự động mô hình theo bảng quy tắc (ra_soat_tieu_chuan.json): số lối ra, phân tán lối ra, bề rộng / chiều cao /
chiều mở cửa thoát nạn, khoảng cách thoát nạn (đo theo đường đi thực trên mặt bằng), hành lang, số lối ra tầng văn phòng
(QCVN 06:2022/BXD); bậc thang h, b, 2h + b, độ dốc, bề rộng vế, chiếu nghỉ, thông thuỷ, số bậc; lan can (chiều cao, khe hở);
tĩnh không cầu trục (đứng, ngang, văn phòng và cửa dưới cầu trục). Mỗi mục ghi mô tả, vị trí (trục / tầng), điều khoản,
mức độ (lỗi / cảnh báo) và ô dữ liệu cần sửa.

Đầu ra trong <thu_muc>:
  <ten>_RA-SOAT.pdf / .docx     Báo cáo rà soát (kết luận, thông số, lỗi, cảnh báo, mục đạt, bảng quy tắc + căn cứ)
  <ten>_RA-SOAT.md              Cùng nội dung dạng Markdown
  <ten>_RA-SOAT.csv             Mọi mục kiểm tra (kể cả đạt), có toạ độ điểm đánh dấu
  <ten>_RA-SOAT.dxf (+ .png với --png)  Mặt bằng rà soát thoát nạn: lối ra, đường đẳng khoảng cách, điểm xa nhất, vị trí lỗi

Thông số công trình (tuỳ chọn, mục raSoat trong tệp nhập): hangNguyHiemChayNo (A, B, C1–C4, D, E), bacChiuLua (I–V),
capNguyHiemKetCau (S0–S3), soNguoiXuong, soNguoiVanPhongMoiTang, coSprinkler, boQua [{ma, lyDo}].

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ – kỹ sư thiết kế và kỹ sư PCCC đối chiếu tiêu chuẩn hiện hành và ký.

Tuỳ chọn:
  --xuat <thu_muc>              Thư mục đầu ra (bắt buộc)
  --quy-tac-ra-soat <tep.json>  Bảng quy tắc rà soát thay cho mặc định
  --khong-pdf | --khong-docx | --khong-ban-ve
  --png                         Render PNG mặt bằng rà soát (cần python3 + ezdxf + matplotlib)
  --quy-tac <tep>  --quy-tac-kien-truc <tep>  --quy-tac-ket-cau <tep>  --ngay <dd/MM/yyyy>";

        private static readonly string[] CoGiaTri = { "--xuat", "--quy-tac-ra-soat", "--quy-tac", "--quy-tac-kien-truc", "--quy-tac-ket-cau", "--ngay" };

        public static int Chay(string[] a)
        {
            if (a.Length == 0 || a.Contains("--help") || a.Contains("-h")) { Console.WriteLine(HuongDan); return a.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string>();
            var viTri = new List<string>();
            for (int i = 0; i < a.Length; i++)
            {
                if (CoGiaTri.Contains(a[i]))
                {
                    if (i + 1 >= a.Length) { Console.Error.WriteLine($"Tuỳ chọn {a[i]} cần một giá trị."); return 1; }
                    tc[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i] is "--khong-pdf" or "--khong-docx" or "--khong-ban-ve" or "--png") tc[a[i].TrimStart('-')] = "";
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var thuMuc)) { Console.Error.WriteLine("Thiếu --xuat <thu_muc>.\n\n" + HuongDan); return 1; }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }

            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;
            var dung = DungMoHinh.Dung(doc.CongTrinh,
                tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : null,
                tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : null,
                tc.TryGetValue("quy-tac-ket-cau", out var qc) ? QuyTacKetCau.DocTep(qc) : null);
            foreach (var t in dung.ThongBao.Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t);
            if (!dung.ThanhCong) { Console.Error.WriteLine("Dữ liệu nhập có lỗi, không rà soát được."); return 2; }

            var qrs = tc.TryGetValue("quy-tac-ra-soat", out var qr) ? QuyTacRaSoat.DocTep(qr) : QuyTacRaSoat.MacDinh();
            var kq = RaSoatTieuChuan.Chay(dung.MoHinh!, qrs);
            string ngay = tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            Directory.CreateDirectory(thuMuc);
            string ten = Path.GetFileNameWithoutExtension(tep);
            string goc = Path.Combine(thuMuc, ten + "_RA-SOAT");
            File.WriteAllText(goc + ".md", BaoCaoRaSoat.Markdown(kq, ngay), new UTF8Encoding(false));
            File.WriteAllText(goc + ".csv", BaoCaoRaSoat.Csv(kq), new UTF8Encoding(true));
            var tl = BaoCaoRaSoat.TaoTaiLieu(kq, ngay);
            if (!tc.ContainsKey("khong-docx")) GhiDocx.Ghi(tl, goc + ".docx");
            if (!tc.ContainsKey("khong-pdf")) GhiPdfThuyetMinh.Ghi(tl, goc + ".pdf", ChuanBanVe.MacDinh());
            if (!tc.ContainsKey("khong-ban-ve"))
            {
                var chuan = ChuanBanVe.MacDinh();
                foreach (var (duoi, to) in BanVeRaSoat.Ve(dung.MoHinh!, kq, chuan, ngay))
                {
                    string dxf = Path.Combine(thuMuc, $"{ten}_{duoi}.dxf");
                    new BoGhiDxf().Ghi(to, chuan, dxf);
                    var loiTb = KiemTraBanVe.KiemTra(to, chuan);
                    Console.WriteLine($"=> Đã xuất {dxf} ({to.KyHieu}: {to.Ten}, tỷ lệ 1:{to.TyLe}); tự kiểm tra trình bày: {(loiTb.Count == 0 ? "đạt" : loiTb.Count + " vấn đề")}.");
                    foreach (var l in loiTb.Take(20)) Console.WriteLine("  - " + l);
                    if (tc.ContainsKey("png")) Program.VePngCong(dxf, to.KhoGiay);
                }
            }

            Console.WriteLine();
            Console.WriteLine($"RÀ SOÁT {kq.TenCongTrinh}: {BaoCaoRaSoat.KetLuanChung(kq)}");
            foreach (var m in kq.Loi) Console.WriteLine($"  [LỖI] {m.Ma} {m.DoiTuong} – {m.ViTri}, {m.Tang}: {m.GiaTri} (yêu cầu {m.GioiHan}) – {m.CanCu}");
            foreach (var m in kq.CanhBao) Console.WriteLine($"  [CẢNH BÁO] {m.Ma} {m.DoiTuong} – {m.ViTri}, {m.Tang}: {m.GiaTri} (yêu cầu {m.GioiHan}) – {m.CanCu}");
            Console.WriteLine($"Đã ghi {goc}.(pdf, docx, md, csv{(tc.ContainsKey("khong-ban-ve") ? "" : ", dxf")})");
            return kq.SoLoi > 0 ? 3 : 0;
        }
    }
}
