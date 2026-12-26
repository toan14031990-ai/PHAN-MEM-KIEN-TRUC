using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.ThuyetMinh;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.Xuat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong thietke-btct</c> (mốc 7 – luồng B): thiết kế cột, dầm, sàn BTCT và móng từ nội lực bộ giải khung,
    /// tự chọn tiết diện + cốt thép, lặp giải lại khung, ghi thuyết minh Word/PDF, bảng Excel, cập nhật mô hình.
    /// Mã thoát: 0 mọi cấu kiện đạt; 1 sai lệnh; 2 dữ liệu lỗi; 3 có cấu kiện KHÔNG ĐẠT.</summary>
    public static class LenhThietKeBtct
    {
        private const string HuongDan = @"nhaxuong thietke-btct <tep.json> --xuat <thu_muc> [tuỳ chọn]
nhaxuong thietke-btct --kiem-chung <thu_muc>    Ghi KIEM_CHUNG_BTCT_PHAN_MEM.json (giá trị phần mềm của các cấu kiện mẫu)
                                                để so với lời giải tay: python3 tools/kiem_chung_btct.py <thu_muc>

Thiết kế kết cấu BTCT và móng (TCVN 5574:2018, TCVN 9362:2026, TCVN 10304:2025) từ nội lực bộ giải khung (mốc 6):
  - khung BTCT: cột biên/giữa/hồi (nén lệch tâm, thép dọc + đai), dầm mái (uốn, cắt, nứt, võng);
  - khối văn phòng BTCT (mọi loại khung): cột, dầm sàn, sàn theo ô bản;
  - móng mọi loại khung: móng đơn (sức chịu tải nền R, lún sơ bộ, chọc thủng, thép bản móng) hoặc móng cọc (số cọc, đài).
Tự chọn tiết diện và cốt thép, giải lại khung với tiết diện mới đến khi ổn định.
KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ: kỹ sư có chứng chỉ kiểm tra và ký.

Đầu ra trong <thu_muc>:
  <ten>_THUYET-MINH-BTCT.docx / .pdf   Thuyết minh tính toán (nội lực, công thức thay số, hệ số sử dụng, kết luận)
  <ten>_TIET-DIEN-BTCT.xlsx            Bảng tiết diện đã chọn + hệ số sử dụng, mọi điều kiện kiểm tra, móng
  <ten>_CAP-NHAT-BTCT.json             Mô hình đã ghi ketCau.cotBien/cotGiua/cotHoi/keo, ketCau.vanPhong, ketCau.mong

Tuỳ chọn:
  --ghi-de                    Ghi luôn cập nhật vào tệp mô hình gốc (mặc định: chỉ ghi <ten>_CAP-NHAT-BTCT.json)
  --khong-pdf                 Không ghi PDF
  --cau-hinh-btct <tep>       Thay thiet_ke_btct.json (vật liệu, lớp bảo vệ, dãy tiết diện, giới hạn hàm lượng, độ võng…)
  --cau-hinh-tai <tep>  --tai-trong <tep>  --cau-hinh-noi-luc <tep>  --quy-tac <tep>  --quy-tac-kien-truc <tep>  --quy-tac-ket-cau <tep>  --ngay <dd/MM/yyyy>

Khai báo riêng trong tệp mô hình (tuỳ chọn):
  ""thietKeBtct"": { ""capBeTong"": ""B25"", ""capBeTongMong"": ""B20"", ""thepDoc"": ""CB400-V"", ""thepDai"": ""CB240-T"",
                   ""diaChat"": { ""modunBienDang"": 12000, ""trongLuongRieng"": 18 }, ""soVongLap"": 5 }";

        private static readonly string[] CoGiaTri = { "--xuat", "--kiem-chung", "--cau-hinh-btct", "--cau-hinh-tai", "--tai-trong", "--cau-hinh-noi-luc", "--quy-tac", "--quy-tac-kien-truc", "--quy-tac-ket-cau", "--ngay" };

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
                else if (a[i] is "--ghi-de" or "--khong-pdf") tc[a[i].TrimStart('-')] = "";
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (tc.TryGetValue("kiem-chung", out var tmKc) && viTri.Count == 0)
            {
                Directory.CreateDirectory(tmKc);
                var ds = KiemChungBtct.TinhPhanMem();
                string js = Path.Combine(tmKc, "KIEM_CHUNG_BTCT_PHAN_MEM.json");
                File.WriteAllText(js, JsonTuyChon.Ghi(ds));
                foreach (var g in ds) Console.WriteLine($"  {g.CauKien,-40} {g.Ten,-40} {g.GiaTri,12:0.####} {g.DonVi}");
                Console.WriteLine($"=> Đã xuất {js}");
                return 0;
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var thuMuc)) { Console.Error.WriteLine("Thiếu --xuat <thu_muc>.\n\n" + HuongDan); return 1; }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }

            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;

            ThietKeBtct tk;
            CauHinhBtct ch;
            try
            {
                ch = tc.TryGetValue("cau-hinh-btct", out var c0) ? CauHinhBtct.DocTep(c0) : CauHinhBtct.MacDinh();
                tk = new ThietKeBtct(doc.CongTrinh, ch, KhaiBaoBtct.DocTuMoHinh(tep),
                    tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : null,
                    tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : null,
                    tc.TryGetValue("quy-tac-ket-cau", out var qc) ? QuyTacKetCau.DocTep(qc) : null,
                    tc.TryGetValue("cau-hinh-tai", out var c1) ? CauHinhTaiTrong.DocTep(c1) : null,
                    tc.TryGetValue("tai-trong", out var t1) ? KhaiBaoTaiTrong.DocTep(t1) : KhaiBaoTaiTrong.DocTuMoHinh(tep),
                    tc.TryGetValue("cau-hinh-noi-luc", out var c2) ? CauHinhNoiLuc.DocTep(c2) : null,
                    KhaiBaoNoiLuc.DocTuMoHinh(tep));
            }
            catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException)
            {
                Console.Error.WriteLine("Không đọc được tệp cấu hình / khai báo: " + ex.Message);
                return 2;
            }

            var sw = Stopwatch.StartNew();
            KetQuaThietKeBtct kq;
            try { kq = tk.Chay(); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Console.Error.WriteLine("[LỖI] " + ex.Message);
                return 2;
            }
            foreach (var s in kq.NhatKy) Console.WriteLine(s);
            Console.WriteLine($"Thiết kế xong sau {sw.Elapsed.TotalSeconds:0.0} s.");

            Directory.CreateDirectory(thuMuc);
            string ten = Path.GetFileNameWithoutExtension(tep);
            string ngay = tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            var tl = XuatThietKeBtct.TaoThuyetMinh(kq, ch.CanhBao, ngay);
            string docx = Path.Combine(thuMuc, $"{ten}_THUYET-MINH-BTCT.docx");
            GhiDocx.Ghi(tl, docx);
            Console.WriteLine($"=> Đã xuất {docx}");
            if (!tc.ContainsKey("khong-pdf"))
            {
                string pdf = Path.Combine(thuMuc, $"{ten}_THUYET-MINH-BTCT.pdf");
                GhiPdfThuyetMinh.Ghi(tl, pdf);
                Console.WriteLine($"=> Đã xuất {pdf}");
            }
            string xlsx = Path.Combine(thuMuc, $"{ten}_TIET-DIEN-BTCT.xlsx");
            GhiBang.GhiXlsx(XuatThietKeBtct.TaoBang(kq), xlsx);
            Console.WriteLine($"=> Đã xuất {xlsx}");

            string json = XuatThietKeBtct.CapNhatJson(File.ReadAllText(tep), kq, doc.CongTrinh.KetCau, tk.KhaiBaoMong(), chanCot: tk.KhaiBaoChanCot());
            string capNhat = Path.Combine(thuMuc, $"{ten}_CAP-NHAT-BTCT.json");
            File.WriteAllText(capNhat, json);
            Console.WriteLine($"=> Đã xuất {capNhat} (ketCau đã cập nhật tiết diện + móng)");
            if (tc.ContainsKey("ghi-de")) { File.WriteAllText(tep, json); Console.WriteLine($"=> Đã ghi đè {tep}"); }

            Console.WriteLine();
            Console.WriteLine("BẢNG TIẾT DIỆN ĐÃ CHỌN");
            foreach (var b in kq.Bang)
                Console.WriteLine($"  {b.Nhom,-5} {b.Ma,-34} {b.TietDien,-16} {b.CotThep,-48} η = {b.HeSo:0.00}  {b.KetLuan}");
            foreach (var c in kq.CanhBao) Console.WriteLine("[CẢNH BÁO] " + c);
            Console.WriteLine(TaiLieu.CanhBaoMacDinh);
            return kq.Dat ? 0 : 3;
        }
    }
}
