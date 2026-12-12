using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.ThuyetMinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;
using NhaXuong.Structural.Xuat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong thietke</c>: thiết kế kết cấu thép (TCVN 5575) – kiểm tra, tự chọn tiết diện, cập nhật mô hình, thuyết minh Word/PDF.
    /// Mã thoát: 0 mọi cấu kiện đạt; 1 sai lệnh; 2 dữ liệu lỗi / không áp dụng; 3 đã xuất nhưng còn cấu kiện không đạt.</summary>
    public static class LenhThietKe
    {
        private const string HuongDan = @"nhaxuong thietke <tep.json> --xuat <thu_muc> [tuỳ chọn]

Thiết kế kết cấu thép khung tiền chế theo TCVN 5575:2024: lấy nội lực từ bộ giải khung (mốc 6), kiểm tra
bền, ổn định tổng thể (trong / ngoài mặt phẳng, φb), ổn định cục bộ (bụng, cánh), độ mảnh, biến dạng (võng kèo,
chuyển vị ngang đỉnh cột) cho cột, kèo, cột hồi; xà gồ, dầm cầu trục, giằng mái, giằng cột.
Tự chọn tiết diện nhẹ nhất đạt (hệ số sử dụng ≤ 0,95, cấu hình), giải lại khung tới khi hội tụ.

Đầu ra trong <thu_muc>:
  <ten>_THUYET-MINH-THEP.docx / .pdf   Thuyết minh tính toán từng cấu kiện (nội lực, công thức, hệ số, kết luận)
  <ten>_TIET-DIEN-THEP.xlsx            Bảng tiết diện đã chọn + hệ số sử dụng, kiểm tra chi tiết, biến dạng
  <ten>_DA-CHON.json                   Mô hình đã cập nhật tiết diện (mục ketCau), giữ nguyên các mục khác
  <ten>_KIEM-CHUNG-THEP.json           Số liệu + kết quả cấu kiện quyết định để tính tay độc lập (tools/kiem_chung_thep.py)

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký.

Tuỳ chọn:
  --xuat <thu_muc>              Thư mục đầu ra (bắt buộc)
  --chi-kiem-tra                Chỉ kiểm tra tiết diện hiện có, không chọn lại
  --cau-hinh-thiet-ke <tep>     Thay thiet_ke_thep.json (vật liệu, γc, giới hạn, thư viện tiết diện, hệ số mục tiêu)
  --khong-pdf | --khong-docx    Bỏ một định dạng thuyết minh
  --cau-hinh-tai <tep>  --tai-trong <tep>  --cau-hinh-noi-luc <tep>  --quy-tac <tep>  --quy-tac-kien-truc <tep>
  --quy-tac-ket-cau <tep>  --ngay <dd/MM/yyyy>";

        private static readonly string[] CoGiaTri = { "--xuat", "--cau-hinh-thiet-ke", "--cau-hinh-tai", "--tai-trong", "--cau-hinh-noi-luc", "--quy-tac", "--quy-tac-kien-truc", "--quy-tac-ket-cau", "--ngay", "--tao-bang-phi-e" };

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
                else if (a[i] is "--chi-kiem-tra" or "--khong-pdf" or "--khong-docx") tc[a[i].TrimStart('-')] = "";
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (tc.TryGetValue("tao-bang-phi-e", out var tepBang)) return TaoBangPhiE(tepBang);
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var thuMuc)) { Console.Error.WriteLine("Thiếu --xuat <thu_muc>.\n\n" + HuongDan); return 1; }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }

            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;
            if (doc.CongTrinh.KhoiNha.LoaiKhung != LoaiKhung.ThepTienChe)
            {
                Console.Error.WriteLine($"Khung {doc.CongTrinh.KhoiNha.LoaiKhung}: lệnh thietke (luồng thép) chỉ áp dụng cho khung thép tiền chế. Khung BTCT dùng phần thiết kế BTCT.");
                return 2;
            }
            ThietKeKhungThep tk;
            try
            {
                tk = new ThietKeKhungThep(
                    tc.TryGetValue("cau-hinh-thiet-ke", out var ck) ? CauHinhThietKeThep.DocTep(ck) : CauHinhThietKeThep.MacDinh(),
                    tc.TryGetValue("cau-hinh-tai", out var c) ? CauHinhTaiTrong.DocTep(c) : CauHinhTaiTrong.MacDinh(),
                    tc.TryGetValue("tai-trong", out var t) ? KhaiBaoTaiTrong.DocTep(t) : KhaiBaoTaiTrong.DocTuMoHinh(tep),
                    tc.TryGetValue("cau-hinh-noi-luc", out var cn) ? CauHinhNoiLuc.DocTep(cn) : CauHinhNoiLuc.MacDinh(),
                    KhaiBaoNoiLuc.DocTuMoHinh(tep),
                    tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : null,
                    tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : null,
                    tc.TryGetValue("quy-tac-ket-cau", out var qc) ? QuyTacKetCau.DocTep(qc) : null)
                { TuChon = !tc.ContainsKey("chi-kiem-tra") };
            }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                Console.Error.WriteLine("Không đọc được tệp cấu hình / khai báo: " + ex.Message);
                return 2;
            }

            var sw = Stopwatch.StartNew();
            KetQuaThietKeThep kq;
            try { kq = tk.ThietKe(doc.CongTrinh); }
            catch (ArgumentException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            catch (SoDoBienHinhException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            Console.WriteLine($"Thiết kế xong sau {S(sw.Elapsed.TotalSeconds, "0.0")} s, {kq.SoVongLap} vòng{(kq.HoiTu ? " (hội tụ)" : " (CHƯA hội tụ)")}.");
            foreach (var s in kq.NhatKy) Console.WriteLine("  " + s);
            foreach (var tb in kq.ThongBao) Console.WriteLine(tb);

            Directory.CreateDirectory(thuMuc);
            string ten = Path.GetFileNameWithoutExtension(tep);
            string ngay = tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            Console.WriteLine();
            Console.WriteLine("BẢNG TIẾT DIỆN ĐÃ CHỌN");
            foreach (var h in ThuyetMinhThep.HangTongHop(kq))
                Console.WriteLine($"  {h[0],-24} {h[1],-30} → {h[2],-34} hệ số {h[3],5}  {h[7],-9} ({h[4]})");

            string xlsx = Path.Combine(thuMuc, $"{ten}_TIET-DIEN-THEP.xlsx");
            GhiBang.GhiXlsx(ThuyetMinhThep.TaoBang(kq), xlsx);
            Console.WriteLine($"=> Đã xuất {xlsx}");
            var tl = ThuyetMinhThep.Tao(kq, ngay);
            if (!tc.ContainsKey("khong-docx"))
            {
                string docx = Path.Combine(thuMuc, $"{ten}_THUYET-MINH-THEP.docx");
                GhiDocx.Ghi(tl, docx);
                Console.WriteLine($"=> Đã xuất {docx}");
            }
            if (!tc.ContainsKey("khong-pdf"))
            {
                string pdf = Path.Combine(thuMuc, $"{ten}_THUYET-MINH-THEP.pdf");
                GhiPdfThuyetMinh.Ghi(tl, pdf, ChuanBanVe.MacDinh());
                Console.WriteLine($"=> Đã xuất {pdf}");
            }
            if (tk.TuChon)
            {
                string js = Path.Combine(thuMuc, $"{ten}_DA-CHON.json");
                GhiMoHinhDaChon(tep, kq, js);
                Console.WriteLine($"=> Đã xuất {js} (mô hình đã cập nhật tiết diện – dùng cho ketcau / noiluc / mốc sau)");
            }
            {
                string kc = Path.Combine(thuMuc, $"{ten}_KIEM-CHUNG-THEP.json");
                File.WriteAllText(kc, JsonSerializer.Serialize(ThuyetMinhThep.SoLieuKiemChung(kq), new JsonSerializerOptions { WriteIndented = false, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
                Console.WriteLine($"=> Đã xuất {kc} (số liệu tính tay độc lập: python3 tools/kiem_chung_thep.py {kc})");
            }
            bool dat = ThuyetMinhThep.TatCaDat(kq);
            Console.WriteLine(dat ? "=> Mọi cấu kiện ĐẠT." : "=> CÒN CẤU KIỆN KHÔNG ĐẠT – xem thuyết minh.");
            Console.WriteLine("Lưu ý: " + TaiLieu.CanhBaoMacDinh);
            return dat ? 0 : 3;
        }

        /// <summary>Ghi tệp mô hình: giữ nguyên các mục khác, chỉ thay mục "ketCau" và cauTruc[i].damCauTruc bằng tiết diện đã chọn.</summary>
        public static void GhiMoHinhDaChon(string tepGoc, KetQuaThietKeThep kq, string tepMoi)
        {
            var goc = JsonNode.Parse(File.ReadAllText(tepGoc), documentOptions: new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })!.AsObject();
            var kc = JsonNode.Parse(JsonTuyChon.Ghi(kq.CongTrinh.KetCau));
            string khoa = goc.Select(p => p.Key).FirstOrDefault(k => string.Equals(k, "ketCau", StringComparison.OrdinalIgnoreCase)) ?? "ketCau";
            goc[khoa] = kc;
            // dầm cầu trục đã chọn nằm trong cauTruc[i].damCauTruc
            if (goc["cauTruc"] is JsonArray ds)
                for (int i = 0; i < ds.Count && i < kq.CongTrinh.CauTruc.Count; i++)
                    if (ds[i] is JsonObject o && kq.CongTrinh.CauTruc[i].DamCauTruc != null)
                        o["damCauTruc"] = JsonNode.Parse(JsonTuyChon.Ghi(kq.CongTrinh.CauTruc[i].DamCauTruc));
            File.WriteAllText(tepMoi, goc.ToJsonString(JsonTuyChon.MacDinh));
        }

        private static int TaoBangPhiE(string tep)
        {
            var sw0 = Stopwatch.StartNew();
            var b = TieuChuanThep.TaoBangPhiE();
            var obj = new Dictionary<string, object>
            {
                ["moTa"] = "Bảng φe (ổn định trong mặt phẳng uốn, cấu kiện nén lệch tâm chữ I) lập bằng phương pháp Ježek trên tiết diện chuẩn h600×b300×tf12 (tw theo ρ = Af/Aw), độ cong ban đầu tương đương hiệu chỉnh theo đường cong b; không thứ nguyên theo λ̄ và m = e·A/Wx; chỉ số [ρ][λ̄][m]. Tái lập: nhaxuong thietke --tao-bang-phi-e <tep>",
                ["rho"] = TieuChuanThep.LuoiRho, ["lamDa"] = TieuChuanThep.LuoiLamDa, ["m"] = TieuChuanThep.LuoiM, ["phiE"] = b,
            };
            File.WriteAllText(tep, JsonSerializer.Serialize(obj, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            Console.WriteLine($"=> {tep} ({S(sw0.Elapsed.TotalSeconds, "0.0")} s)");
            return 0;
        }

        private static string S(double v, string f) => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
