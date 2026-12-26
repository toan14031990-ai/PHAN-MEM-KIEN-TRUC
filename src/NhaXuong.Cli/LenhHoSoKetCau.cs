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
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.ThuyetMinh;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.HoSo;
using NhaXuong.Structural.ThietKeThep;
using NhaXuong.Structural.Xuat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong hosokc</c> (mốc 8): thiết kế (thép → BTCT + móng) rồi xuất BỘ HỒ SƠ KẾT CẤU hoàn chỉnh từ mô hình đã thiết kế:
    /// PDF nhiều trang + DXF theo tờ (bìa, danh mục, ghi chú chung + vật liệu + tiết diện đã chọn, các tờ KC, cảnh báo trên mọi tờ),
    /// thuyết minh tính toán gộp một tập có mục lục (Word + PDF), mô hình đã thiết kế, bảng Excel.
    /// Mã thoát: 0 đạt; 1 sai lệnh; 2 dữ liệu lỗi; 3 đã xuất nhưng còn cấu kiện không đạt hoặc tự kiểm tra bản vẽ còn vấn đề.</summary>
    public static class LenhHoSoKetCau
    {
        public const string HuongDan = @"nhaxuong hosokc <tep.json> --pdf <ten.pdf> [tuỳ chọn]

Thiết kế kết cấu từ mô hình rồi xuất BỘ HỒ SƠ KẾT CẤU theo tiết diện ĐÃ TÍNH:
  1. khung thép: chọn tiết diện TCVN 5575 (giải lại khung tới khi ổn định) → ghi vào mô hình;
  2. BTCT (khung BTCT / văn phòng) + móng: TCVN 5574, 9362, 10304 với khung đã chọn → ghi vào mô hình;
  3. bản vẽ KC dựng từ mô hình cuối, xếp tờ có bìa, danh mục, ghi chú chung (vật liệu, tải trọng, tiết diện đã chọn),
     khung tên đánh số KC-01…, dải cảnh báo ""THIẾT KẾ SƠ BỘ – KỸ SƯ KIỂM TRA VÀ KÝ"" trên mọi tờ;
  4. thuyết minh tính toán một tập (tải trọng + thép + BTCT + móng) có bìa, mục lục, bảng tổng hợp.

Đầu ra (cạnh tệp PDF, <goc> = tên PDF không đuôi):
  <ten.pdf>                     Bộ bản vẽ kết cấu, một PDF nhiều trang đúng khổ
  <goc>_DXF/                    Mỗi tờ một DXF (layout khổ giấy + viewport đúng tỷ lệ); AutoCAD Save As DWG
  <goc>_THUYET-MINH.pdf / .docx Thuyết minh tính toán kết cấu (mục lục; Word cập nhật số trang khi mở)
  <goc>_DA-THIET-KE.json        Mô hình đã ghi tiết diện, cốt thép, móng tính toán (ketCau.daThietKe)
  <goc>_TIET-DIEN-THEP.xlsx, <goc>_TIET-DIEN-BTCT.xlsx, <goc>_TAI-TRONG.xlsx

Tuỳ chọn:
  --kho <A1|A0|…>            Khổ giấy bộ bản vẽ (mặc định A1)
  --dxf <thu_muc|tep.dxf>    Nơi ghi DXF;  --dxf-gop: một tệp DXF nhiều layout
  --den-trang                PDF và layout in đen trắng để nộp hồ sơ (mặc định: in màu theo layer)
  --dxf-tat-ca <tep.dxf>     Thêm MỘT tệp DXF gộp cả bộ kiến trúc + kết cấu (mỗi tờ một layout KT-xx, KC-xx)
  --ho-so <tep.json>         Cấu hình bộ hồ sơ KC (mặc định ho_so_ket_cau.json: bìa, ghi chú chung, cảnh báo)
  --chuan-ban-ve <tep.json>  Chuẩn trình bày (layer, chữ, khung tên)
  --png <thu_muc>            Render PNG từng trang PDF để soát (python3 + pymupdf)
  --ngay <dd/MM/yyyy>        Ngày ghi khung tên, thuyết minh
  --song-ngu <trung|anh|han> Ghi thêm bản dịch dưới chữ Việt trên bản vẽ, layer riêng
  --khong-docx               Không ghi thuyết minh Word

KẾT QUẢ LÀ THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ – kỹ sư có chứng chỉ hành nghề kiểm tra và ký.";

        private static readonly string[] CoGiaTri = { "--pdf", "--kho", "--dxf", "--ho-so", "--chuan-ban-ve", "--png", "--ngay" };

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
                else if (a[i] is "--dxf-gop" or "--khong-docx" or "--den-trang") tc[a[i].TrimStart('-')] = "";
                else if (a[i] == "--dxf-tat-ca" && i + 1 < a.Length) tc["dxf-tat-ca"] = a[++i];
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("pdf", out var pdf)) { Console.Error.WriteLine("Thiếu --pdf <ten.pdf>.\n\n" + HuongDan); return 1; }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            string ngay = tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            string goc = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(pdf)) ?? ".", Path.GetFileNameWithoutExtension(pdf));
            Directory.CreateDirectory(Path.GetDirectoryName(goc)!);
            string tenTm = Path.GetFileName(goc + "_THUYET-MINH.pdf");

            var sw = Stopwatch.StartNew();
            KetQuaThietKeTongHop kq;
            try { kq = ThietKeTongHop.Chay(tep, ngay, tenTm, Console.WriteLine); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.Text.Json.JsonException)
            {
                Console.Error.WriteLine("[LỖI] " + ex.Message);
                return 2;
            }
            Console.WriteLine($"=> Thiết kế xong sau {sw.Elapsed.TotalSeconds:0.0} s – {(kq.Dat ? "mọi cấu kiện ĐẠT" : "CÒN CẤU KIỆN KHÔNG ĐẠT")}.");
            foreach (var d in kq.DieuChinh) Console.WriteLine("[ĐIỀU CHỈNH] " + d);
            foreach (var d in kq.CanhBaoKheHo) Console.WriteLine("[CẢNH BÁO] Khe hở cầu trục với tiết diện đã tính: " + d);

            // Mô hình đã thiết kế + bảng Excel
            string json = goc + "_DA-THIET-KE.json";
            File.WriteAllText(json, kq.JsonDaThietKe);
            Console.WriteLine($"=> Đã xuất {json}");
            if (kq.DieuChinh.Count > 0)
                Console.WriteLine($"=> Mô hình đã điều chỉnh vị trí ray cầu trục: xuất lại hồ sơ kiến trúc từ {Path.GetFileName(json)} (nhaxuong xuat {Path.GetFileName(json)} --pdf …) để KT khớp KC; dự toán, ETABS, IFC, Revit cũng dùng tệp này.");
            if (kq.Thep != null) { GhiBang.GhiXlsx(ThuyetMinhThep.TaoBang(kq.Thep), goc + "_TIET-DIEN-THEP.xlsx"); Console.WriteLine($"=> Đã xuất {goc}_TIET-DIEN-THEP.xlsx"); }
            GhiBang.GhiXlsx(XuatThietKeBtct.TaoBang(kq.Btct), goc + "_TIET-DIEN-BTCT.xlsx");
            GhiBang.GhiXlsx(kq.Tai.Bang, goc + "_TAI-TRONG.xlsx");
            Console.WriteLine($"=> Đã xuất {goc}_TIET-DIEN-BTCT.xlsx, {goc}_TAI-TRONG.xlsx");

            // Thuyết minh
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            using var tiengViet = NhaXuong.Core.SongNgu.NgonNgu.Dung(NhaXuong.Core.SongNgu.NgonNguDich.Khong); // thuyết minh kết cấu chưa có bản dịch
            var trang = GhiPdfThuyetMinh.Ghi(kq.ThuyetMinh, goc + "_THUYET-MINH.pdf", chuan);
            Console.WriteLine($"=> Đã xuất {goc}_THUYET-MINH.pdf (mục lục {trang.Count} mục)");
            if (!tc.ContainsKey("khong-docx")) { GhiDocx.Ghi(kq.ThuyetMinh, goc + "_THUYET-MINH.docx", trang); Console.WriteLine($"=> Đã xuất {goc}_THUYET-MINH.docx"); }
            tiengViet.Dispose();

            // Bộ bản vẽ từ mô hình đã thiết kế
            var doc = DocGhiMoHinh.DocTep(json);
            if (doc.CongTrinh == null) { Console.Error.WriteLine("[LỖI] Không đọc lại được mô hình đã thiết kế."); return 2; }
            var dung = DungMoHinh.Dung(doc.CongTrinh, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
            if (!dung.ThanhCong) { foreach (var t in dung.ThongBao) Console.WriteLine(t); return 2; }
            var m = dung.MoHinh!;
            TomTatKetCau.In(m);
            var ch = tc.TryGetValue("ho-so", out var hs) ? CauHinhHoSo.DocTep(hs) : CauHinhHoSo.MacDinhKetCau();
            if (tc.TryGetValue("kho", out var k)) { chuan.LayKhoGiay(k); ch.KhoGiay = k; }
            if (tc.ContainsKey("dxf-gop")) ch.Dxf.Gop = true;
            var xep = new XepHoSo(m, chuan, ch, null, ngay, ketCau: true);
            foreach (var b in kq.BangGhiChu) xep.BangThem.Add(new BangThemHoSo { TieuDe = b.TieuDe, Cot = b.Cot, Rong = b.Rong, Hang = b.Hang });
            var bo = xep.Tao();
            foreach (var g in bo.CanhBao) Console.WriteLine("[CẢNH BÁO] " + g);
            Console.WriteLine($"=> Bộ hồ sơ kết cấu {bo.To.Count} trang (bìa + {bo.ToDanhSo.Count()} tờ), khổ {bo.KhoGiay}:");
            foreach (var t in bo.To)
                Console.WriteLine($"   {(t.KyHieu == "" ? "(bìa)" : t.KyHieu),-12} {t.SoTo,-6} {t.TyLe,-9} {t.Ten}");
            bool denTrang = tc.ContainsKey("den-trang");
            var boPdf = new BoGhiPdf { InDenTrang = denTrang };
            boPdf.Ghi(bo, chuan, pdf, $"{m.CongTrinh.ThongTin.Ten} – {ch.Phan}");
            foreach (var g in boPdf.CanhBao) Console.WriteLine("[CẢNH BÁO] " + g);
            Console.WriteLine($"=> Đã xuất PDF {pdf} ({bo.To.Count} trang).");
            string dxf = tc.TryGetValue("dxf", out var dx) ? dx : (ch.Dxf.Gop ? goc + ".dxf" : goc + "_DXF");
            var tepDxf = new BoGhiHoSoDxf { InDenTrang = denTrang }.Ghi(bo, chuan, dxf, ch.Dxf.Gop, ch.Dxf.Gop ? "" : Path.GetFileNameWithoutExtension(tep));
            Console.WriteLine(ch.Dxf.Gop ? $"=> Đã xuất DXF {dxf} ({bo.To.Count} layout)." : $"=> Đã xuất {tepDxf.Count} tệp DXF vào {dxf}.");

            if (tc.TryGetValue("dxf-tat-ca", out var tatCa) && !string.IsNullOrWhiteSpace(tatCa))
            {
                var chKt = CauHinhHoSo.MacDinh();
                if (tc.TryGetValue("kho", out var k2)) chKt.KhoGiay = k2;
                else chKt.KhoGiay = ch.KhoGiay; // cùng khổ với bộ kết cấu trong tệp gộp
                var boKt = new XepHoSo(m, chuan, chKt, ThuVienCua.MacDinh(), ngay).Tao();
                new BoGhiHoSoDxf { InDenTrang = denTrang }.GhiTatCa(new List<(BoHoSo, string)> { (boKt, "KT"), (bo, "KC") }, chuan, tatCa);
                Console.WriteLine($"=> Đã xuất DXF gộp kiến trúc + kết cấu {tatCa} ({boKt.To.Count + bo.To.Count} layout).");
            }
            var loi = KiemTraHoSo.KiemTra(bo, chuan, xep.VungDung, xep.OKhungTen);
            if (loi.Count > 0)
            {
                Console.WriteLine($"[TỰ KIỂM TRA] {loi.Count} vấn đề trình bày:");
                foreach (var l in loi.Take(40)) Console.WriteLine("  - " + l);
            }
            else Console.WriteLine("[TỰ KIỂM TRA] Khung nhìn trong khung, không đè khung tên / dải cảnh báo, không chồng nhau; số tờ liên tục; danh mục đủ tờ; không chữ chồng chữ.");
            if (tc.TryGetValue("png", out var png)) Program.PdfRaPngCong(pdf, png);
            Console.WriteLine("Lưu ý: " + XepHoSo.ChenCanCu(ch.CanhBao, m));
            return !kq.Dat || loi.Count > 0 || kq.CanhBaoKheHo.Count > 0 ? 3 : 0;
        }
    }
}
