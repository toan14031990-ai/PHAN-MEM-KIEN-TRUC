using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong etabs</c>: xuất mô hình kết cấu ra tệp ETABS .e2k + giá trị kỳ vọng để đối chiếu.
    /// Mã thoát: 0 thành công, 1 sai lệnh, 2 dữ liệu lỗi / sơ đồ biến hình, 3 tệp .e2k không qua kiểm tra cấu trúc.</summary>
    public static class LenhEtabs
    {
        private const string HuongDan = @"nhaxuong etabs <tep.json> --xuat <ten.e2k> [tuỳ chọn]

Xuất mô hình kết cấu ra tệp văn bản ETABS (.e2k) để mở bằng ETABS: File → Import → ETABS .e2k File.
Gồm lưới trục, cao độ (story), nút, thanh (cột, kèo, cột hồi, dầm cầu trục, xà gồ mái/tường, thanh chống, giằng mái, giằng cột,
dầm văn phòng), tiết diện (đã chọn ở mốc 7 nếu tệp là <ten>_DA-CHON.json / <ten>_CAP-NHAT-BTCT.json), vật liệu, gối tựa, khớp,
tải trọng tiêu chuẩn từng trường hợp (TCVN 2737:2023) và mọi tổ hợp (hệ số đã gồm γf × ψ) + 2 tổ hợp bao.
Khung ngang lấy đúng sơ đồ tính của bộ giải nội lực (mốc 6) nên nội lực ETABS đối chiếu trực tiếp được.

Ghi kèm:
  <ten>_KY-VONG.json    nội lực hai đầu thanh khung, chuyển vị nút, phản lực từng trường hợp do phần mềm tính (giá trị kỳ vọng)
  <ten>_BANG-TEN.csv    bảng tra: nhãn đường ETABS ↔ mã cấu kiện trên bản vẽ (C-A-1, K-A-B-2…), khung, tiết diện, toạ độ

Tuỳ chọn:
  --xuat <ten.e2k>            Tệp .e2k cần ghi (thư mục: <ten>.e2k)
  --pham-vi <khong-gian|khung-phang>  Không gian (mặc định): khung + cấu kiện dọc nhà. Khung phẳng: chỉ khung ngang, giữ UX RY RZ mọi nút
                              (ETABS phải cho kết quả trùng bộ giải phần mềm – dùng để kiểm chứng)
  --khung-phang               Ghi thêm bản khung phẳng <ten>_KHUNG-PHANG.e2k (+ kỳ vọng, bảng tên) cạnh tệp chính
  --cau-hinh-noi-luc <tep>  --cau-hinh-tai <tep>  --tai-trong <tep>  --quy-tac <tep>  --quy-tac-kien-truc <tep>  --ngay <dd/MM/yyyy>

Kiểm chứng chéo: python3 tools/kiem_chung_e2k.py <ten.e2k> (đọc lại tệp, giải bằng PyNite, so với <ten>_KY-VONG.json).
KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.";

        private static readonly string[] CoGiaTri = { "--xuat", "--pham-vi", "--cau-hinh-noi-luc", "--cau-hinh-tai", "--tai-trong", "--quy-tac", "--quy-tac-kien-truc", "--ngay" };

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
                else if (a[i] == "--khung-phang") tc["khung-phang"] = "";
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (!tc.TryGetValue("xuat", out var xuat)) { Console.Error.WriteLine("Thiếu --xuat <ten.e2k>.\n\n" + HuongDan); return 1; }
            var phamVi = PhamViEtabs.KhongGian;
            if (tc.TryGetValue("pham-vi", out var pv))
            {
                if (pv == "khong-gian") phamVi = PhamViEtabs.KhongGian;
                else if (pv == "khung-phang") phamVi = PhamViEtabs.KhungPhang;
                else { Console.Error.WriteLine($"--pham-vi: '{pv}' không hợp lệ (khong-gian, khung-phang)."); return 1; }
            }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            string ten = Path.GetFileNameWithoutExtension(tep);
            string e2k = xuat.EndsWith(".e2k", StringComparison.OrdinalIgnoreCase) ? xuat : Path.Combine(xuat, ten + ".e2k");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(e2k))!);

            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;
            var qt = tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var qkt = tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : QuyTacKienTruc.MacDinh();
            var dung = DungMoHinh.Dung(doc.CongTrinh, qt, qkt);
            foreach (var t in dung.ThongBao.Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t);
            if (!dung.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi, không xuất."); return 2; }

            CauHinhTaiTrong chTai; KhaiBaoTaiTrong kbTai; CauHinhNoiLuc chNl; KhaiBaoNoiLuc kbNl;
            try
            {
                chTai = tc.TryGetValue("cau-hinh-tai", out var c) ? CauHinhTaiTrong.DocTep(c) : CauHinhTaiTrong.MacDinh();
                kbTai = tc.TryGetValue("tai-trong", out var t) ? KhaiBaoTaiTrong.DocTep(t) : KhaiBaoTaiTrong.DocTuMoHinh(tep);
                chNl = tc.TryGetValue("cau-hinh-noi-luc", out var cn) ? CauHinhNoiLuc.DocTep(cn) : CauHinhNoiLuc.MacDinh();
                kbNl = KhaiBaoNoiLuc.DocTuMoHinh(tep);
            }
            catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException)
            {
                Console.Error.WriteLine("Không đọc được tệp cấu hình / khai báo: " + ex.Message);
                return 2;
            }
            var lap = new LapTaiTrong(dung.MoHinh!, chTai, kbTai);
            KetQuaTaiTrong kqTai;
            try { kqTai = lap.Lap(); }
            catch (ArgumentException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            if (kqTai.ThongBao.CoLoi) { foreach (var t in kqTai.ThongBao.Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t); return 2; }

            string ngay = tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            var dsPhamVi = new List<(PhamViEtabs Pv, string Tep)> { (phamVi, e2k) };
            if (tc.ContainsKey("khung-phang") && phamVi != PhamViEtabs.KhungPhang)
                dsPhamVi.Add((PhamViEtabs.KhungPhang, Path.Combine(Path.GetDirectoryName(Path.GetFullPath(e2k))!, Path.GetFileNameWithoutExtension(e2k) + "_KHUNG-PHANG.e2k")));
            int ma = 0;
            foreach (var (p, duong) in dsPhamVi)
            {
                var sw = Stopwatch.StartNew();
                var dsd = new DungSoDoTinh(lap, chNl, kbNl);
                var bd = new DungMoHinhEtabs(lap, dsd, kqTai);
                MoHinhEtabs m;
                try { m = bd.Dung(p); }
                catch (SoDoBienHinhException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
                var tk = GhiE2k.Ghi(m, duong, ngay);
                string goc = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(duong))!, Path.GetFileNameWithoutExtension(duong));
                var kv = KyVongEtabs.Ghi(m, bd.Khung, goc + "_KY-VONG.json", dsd.KhungDienHinh());
                KyVongEtabs.GhiBangTen(m, goc + "_BANG-TEN.csv");
                Console.WriteLine($"=> Đã xuất {duong} ({(p == PhamViEtabs.KhongGian ? "không gian" : "khung phẳng")}): {tk}.");
                Console.WriteLine($"   Kèm {goc}_KY-VONG.json ({kv.SoKhung} khung, dư cân bằng lớn nhất {kv.DuCanBangMax:0.0E+0} kN) và {goc}_BANG-TEN.csv. ({sw.Elapsed.TotalSeconds:0.0} s)");
                foreach (var c in m.CanhBao) Console.WriteLine("   [CẢNH BÁO] " + c);
                foreach (var g in m.ThanhNhom()) Console.WriteLine($"   {g.Nhom,-15} {g.So,5} thanh   {string.Join(", ", g.TietDien)}");
                var kt = KiemTraE2k.Doc(duong, m);
                foreach (var t in kt.ThongTin) Console.WriteLine("   " + t);
                if (kt.Dat) Console.WriteLine("   Kiểm tra cấu trúc tệp .e2k: ĐẠT (mục bắt buộc, mọi tham chiếu, tầng, số tầng vượt, toạ độ dựng lại).");
                else
                {
                    Console.WriteLine($"   Kiểm tra cấu trúc tệp .e2k: {kt.Loi.Count} LỖI");
                    foreach (var l in kt.Loi.Take(30)) Console.WriteLine("     - " + l);
                    ma = 3;
                }
            }
            Console.WriteLine("   Kiểm chứng chéo: python3 tools/kiem_chung_e2k.py " + e2k);
            Console.WriteLine("   KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.");
            return ma;
        }
    }
}
