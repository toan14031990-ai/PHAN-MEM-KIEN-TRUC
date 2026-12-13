using System;
using System.Collections.Generic;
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
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.Etabs.Api;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong etabs-run</c> (mốc 11): mở ETABS qua CSI OAPI, dựng mô hình từ dữ liệu nội bộ, gán tải + tổ hợp, phân tích,
    /// thiết kế, đọc kết quả về, so với phần mềm, đồng bộ tiết diện. Mã thoát: 0 khớp; 1 sai lệnh; 2 dữ liệu lỗi; 3 có nhóm / khung lệch nhiều;
    /// 4 không kết nối được ETABS hoặc ETABS báo lỗi.</summary>
    public static class LenhEtabsRun
    {
        private const string HuongDan = @"nhaxuong etabs-run <tep.json> [tuỳ chọn]

Mở ETABS qua ETABS API (CSI OAPI), dựng mô hình kết cấu TRỰC TIẾP từ mô hình công trình (không qua .e2k): vật liệu, tiết diện,
nút, thanh, gối, khớp, tải tiêu chuẩn từng trường hợp (TCVN 2737:2023), mọi tổ hợp + bao; lưu .edb, chạy phân tích; đọc nội lực,
chuyển vị, phản lực; chạy thiết kế thép (ETABS tự chọn tiết diện trong thư viện của phần mềm) và BTCT; so với phần mềm và đánh dấu
cấu kiện lệch nhiều. Cần máy Windows có ETABS (bản 22 trở lên nạp thẳng được) – xem HUONG_DAN_ETABS_API.md.

Đầu ra trong <thu_muc> (mặc định: thư mục etabs_run cạnh tệp .json):
  <ten>.edb                     Mô hình ETABS (mở lại bằng ETABS)
  <ten>_ETABS-BAO-CAO.md        Báo cáo: cân bằng, so nội lực / chuyển vị / phản lực, thiết kế + đồng bộ tiết diện, cảnh báo
  <ten>_ETABS-NOI-LUC.csv       Từng đầu thanh × trường hợp: N, V, M phần mềm và ETABS, sai số
  <ten>_ETABS-DONG-BO.csv       Từng nhóm cấu kiện: tiết diện, hệ số phần mềm ↔ ETABS, kết luận
  <ten>_ETABS-THANH-LECH.csv    Thanh ETABS không đạt / chọn tiết diện khác xa
  <ten>_ETABS-KET-QUA.json      Kết quả thiết kế từng thanh, tóm tắt so sánh (máy đọc)
  <ten>_ETABS-CAP-NHAT.json     (với --cap-nhat) mô hình đã thay tiết diện theo ETABS

Tuỳ chọn:
  --xuat <thu_muc>              Thư mục đầu ra
  --cau-hinh-etabs <tep.json>   Thay etabs.json (đường dẫn ETABSv1.dll / ETABS.exe, gắn vào phiên đang mở, tiêu chuẩn, ngưỡng)
  --dll <ETABSv1.dll>           Dùng thư viện này thay đường dẫn trong cấu hình
  --gia-lap                     Dùng BỘ GIẢ LẬP ETABS (src/NhaXuong.EtabsGiaLap, đã build) để chạy thử luồng khi không có ETABS
  --gan-vao                     Gắn vào ETABS đang mở (mô hình đang mở bị thay – lưu trước!)
  --an                          Không hiện cửa sổ ETABS (chạy nhanh hơn)
  --pham-vi <khong-gian|khung-phang>  Như lệnh etabs; khung-phang để đối chiếu đúng số liệu phần mềm (mặc định khong-gian)
  --chi-phan-tich               Không chạy thiết kế (chỉ phân tích + so nội lực)
  --khong-tu-chon               ETABS chỉ kiểm tra tiết diện phần mềm, không tự chọn
  --cap-nhat [nhom,...]         Ghi <ten>_ETABS-CAP-NHAT.json với tiết diện ETABS chọn (mọi nhóm tự chọn, hoặc chỉ các nhóm nêu:
                                cotBien,cotGiua,cotHoi,keo,damCauTruc)
  --khong-kiem-tra-pm           Không chạy lại kiểm tra TCVN 5575 của phần mềm để lấy hệ số (nhanh hơn, bảng thiếu cột hệ số TCVN)
  --cau-hinh-noi-luc <tep>  --cau-hinh-tai <tep>  --tai-trong <tep>  --quy-tac <tep>  --quy-tac-kien-truc <tep>  --cau-hinh-thiet-ke <tep>  --ngay <dd/MM/yyyy>

KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.";

        private static readonly string[] CoGiaTri = { "--xuat", "--cau-hinh-etabs", "--dll", "--pham-vi", "--cau-hinh-noi-luc", "--cau-hinh-tai", "--tai-trong", "--quy-tac", "--quy-tac-kien-truc", "--cau-hinh-thiet-ke", "--ngay" };
        private static readonly string[] Co = { "--gia-lap", "--gan-vao", "--an", "--chi-phan-tich", "--khong-tu-chon", "--khong-kiem-tra-pm" };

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
                else if (a[i] == "--cap-nhat") tc["cap-nhat"] = i + 1 < a.Length && !a[i + 1].StartsWith("-") && !a[i + 1].EndsWith(".json") ? a[++i] : "";
                else if (Co.Contains(a[i])) tc[a[i].TrimStart('-')] = "";
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            if (viTri.Count != 1) { Console.Error.WriteLine("Cần đúng một tệp mô hình .json.\n\n" + HuongDan); return 1; }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var phamVi = PhamViEtabs.KhongGian;
            if (tc.TryGetValue("pham-vi", out var pv))
            {
                if (pv == "khung-phang") phamVi = PhamViEtabs.KhungPhang;
                else if (pv != "khong-gian") { Console.Error.WriteLine($"--pham-vi: '{pv}' không hợp lệ (khong-gian, khung-phang)."); return 1; }
            }
            string ten = Path.GetFileNameWithoutExtension(tep);
            string thuMuc = tc.TryGetValue("xuat", out var x) ? x : Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tep))!, "etabs_run");
            Directory.CreateDirectory(thuMuc);
            string goc = Path.Combine(thuMuc, ten + (phamVi == PhamViEtabs.KhungPhang ? "_KHUNG-PHANG" : ""));
            string ngay = tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            // ── mô hình + sơ đồ (như lệnh etabs) ──
            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;
            CauHinhEtabs ch; CauHinhTaiTrong chTai; KhaiBaoTaiTrong kbTai; CauHinhNoiLuc chNl; KhaiBaoNoiLuc kbNl; CauHinhThietKeThep chTk;
            try
            {
                ch = tc.TryGetValue("cau-hinh-etabs", out var ce) ? CauHinhEtabs.DocTep(ce) : CauHinhEtabs.MacDinh();
                chTai = tc.TryGetValue("cau-hinh-tai", out var c) ? CauHinhTaiTrong.DocTep(c) : CauHinhTaiTrong.MacDinh();
                kbTai = tc.TryGetValue("tai-trong", out var t) ? KhaiBaoTaiTrong.DocTep(t) : KhaiBaoTaiTrong.DocTuMoHinh(tep);
                chNl = tc.TryGetValue("cau-hinh-noi-luc", out var cn) ? CauHinhNoiLuc.DocTep(cn) : CauHinhNoiLuc.MacDinh();
                kbNl = KhaiBaoNoiLuc.DocTuMoHinh(tep);
                chTk = tc.TryGetValue("cau-hinh-thiet-ke", out var ck) ? CauHinhThietKeThep.DocTep(ck) : CauHinhThietKeThep.MacDinh();
            }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                Console.Error.WriteLine("Không đọc được tệp cấu hình / khai báo: " + ex.Message);
                return 2;
            }
            if (tc.ContainsKey("gan-vao")) ch.GanVaoPhienDangMo = true;
            if (tc.ContainsKey("an")) ch.HienCuaSo = false;
            var qt = tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var qkt = tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : QuyTacKienTruc.MacDinh();
            var dung = DungMoHinh.Dung(doc.CongTrinh, qt, qkt);
            foreach (var t in dung.ThongBao.Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t);
            if (!dung.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi."); return 2; }
            var lap = new LapTaiTrong(dung.MoHinh!, chTai, kbTai);
            KetQuaTaiTrong kqTai;
            try { kqTai = lap.Lap(); }
            catch (ArgumentException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            if (kqTai.ThongBao.CoLoi) { foreach (var t in kqTai.ThongBao.Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t); return 2; }
            var dsd = new DungSoDoTinh(lap, chNl, kbNl);
            var bd = new DungMoHinhEtabs(lap, dsd, kqTai);
            MoHinhEtabs m;
            try { m = bd.Dung(phamVi); }
            catch (SoDoBienHinhException ex) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            Console.WriteLine($"Mô hình ETABS ({(phamVi == PhamViEtabs.KhongGian ? "không gian" : "khung phẳng")}): {m.Nut.Count} nút, {m.Thanh.Count} thanh, {m.TruongHop.Count} trường hợp, {m.ToHop.Count} tổ hợp.");

            // ── kết quả phần mềm theo nhóm (để đối chiếu) ──
            var pm = new Dictionary<string, KetQuaNhomPhanMem>();
            var ct = doc.CongTrinh;
            if (ct.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe && !tc.ContainsKey("khong-kiem-tra-pm") && !tc.ContainsKey("chi-phan-tich"))
            {
                try
                {
                    Console.WriteLine("Kiểm tra tiết diện hiện có theo TCVN 5575 (phần mềm) để lấy hệ số sử dụng…");
                    var tk = new ThietKeKhungThep(chTk, chTai, kbTai, chNl, kbNl, qt, qkt) { TuChon = false };
                    var kqTk = tk.ThietKe(DocGhiMoHinh.DocTep(tep).CongTrinh!);
                    foreach (var n in kqTk.Nhom)
                        pm[n.Loai switch { LoaiCauKien.CotBien => "cotBien", LoaiCauKien.CotGiua => "cotGiua", LoaiCauKien.Keo => "keo", LoaiCauKien.DamSan => "damSan", LoaiCauKien.DamPhu => "damPhu", _ => "cotHoi" }] = new KetQuaNhomPhanMem(n.HeSoMax, n.QuyetDinh);
                    if (kqTk.Phu != null)
                    {
                        if (kqTk.Phu.XaGo != null) pm["xaGoMai"] = new KetQuaNhomPhanMem(kqTk.Phu.XaGo.HeSoMax);
                        if (kqTk.Phu.GiangMai != null) pm["giangMai"] = new KetQuaNhomPhanMem(kqTk.Phu.GiangMai.HeSoMax);
                        if (kqTk.Phu.GiangCot != null) pm["giangCot"] = new KetQuaNhomPhanMem(kqTk.Phu.GiangCot.HeSoMax);
                        if (kqTk.Phu.DamCauTruc.Count > 0) pm["damCauTruc"] = new KetQuaNhomPhanMem(kqTk.Phu.DamCauTruc.Max(d => d.Kq.HeSoMax));
                    }
                }
                catch (Exception ex) when (ex is ArgumentException or SoDoBienHinhException or InvalidOperationException) { Console.WriteLine("  (bỏ qua kiểm tra phần mềm: " + ex.Message + ")"); }
            }
            if (ct.KetCau?.CotThep != null)
                foreach (var (k, v) in ct.KetCau.CotThep)
                {
                    double A(int? n, double? d) => (n ?? 0) * Math.PI * (d ?? 0) * (d ?? 0) / 4 / 1e6;
                    if (v.SoThanhCanhB != null)
                        pm[k] = new KetQuaNhomPhanMem(v.HeSoSuDung ?? 0, "", AsDoc: A(2 * v.SoThanhCanhB + 2 * (v.SoThanhCanhH ?? 2) - 4, v.PhiCot));
                    else
                        pm[k] = new KetQuaNhomPhanMem(v.HeSoSuDung ?? 0, "", AsTren: A(v.SoThanhTren, v.PhiTren), AsDuoi: A(v.SoThanhDuoi, v.PhiDuoi));
                }

            // ── ETABS ──
            string? dll = tc.TryGetValue("dll", out var dl) ? dl : null;
            if (tc.ContainsKey("gia-lap"))
            {
                dll = TimGiaLap();
                if (dll == null) { Console.Error.WriteLine("Không thấy bộ giả lập: build trước bằng 'dotnet build src/NhaXuong.EtabsGiaLap -c Release' hoặc dùng --dll."); return 4; }
                Console.WriteLine($"[GIẢ LẬP] Dùng bộ giả lập ETABS {dll} – KHÔNG phải ETABS, chỉ để thử luồng dữ liệu.");
            }
            OApiPhanChieu api;
            try { api = OApiPhanChieu.KetNoi(ch, dll, Console.WriteLine); }
            catch (EtabsException ex) { Console.Error.WriteLine("[ETABS] " + ex.Message); return 4; }

            KetQuaChayEtabs kq;
            var tcc = new TuyChonChayEtabs { ThietKe = !tc.ContainsKey("chi-phan-tich"), TuChon = !tc.ContainsKey("khong-tu-chon"), TepLuu = goc + ".edb" };
            try
            {
                kq = ChayEtabs.Chay(api, m, bd.Khung, ct.KetCau, ch, chTk.ThuVien.I, pm, tcc, dsd.KhungDienHinh(), Console.WriteLine);
            }
            catch (EtabsException ex)
            {
                Console.Error.WriteLine("[ETABS] " + ex.Message);
                foreach (var c in api.CanhBao) Console.Error.WriteLine("  [cảnh báo] " + c);
                return 4;
            }
            finally { try { api.Dong(true); } catch (EtabsException) { } }

            var capNhat = new List<string>();
            if (tc.TryGetValue("cap-nhat", out var cn2) && kq.DongBo != null)
            {
                var node = JsonNode.Parse(File.ReadAllText(tep), documentOptions: new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })!;
                ISet<string>? chi = cn2.Length > 0 ? new HashSet<string>(cn2.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) : null;
                capNhat = DongBoTietDien.CapNhat(node, kq.DongBo, m, kq.TietDienEtabs, chi);
                if (capNhat.Count > 0)
                    File.WriteAllText(goc + "_ETABS-CAP-NHAT.json", node.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            }
            var tepRa = BaoCaoEtabs.Ghi(kq, goc, ten, ngay, capNhat, ch);
            if (capNhat.Count > 0) tepRa.Add(goc + "_ETABS-CAP-NHAT.json");

            Console.WriteLine();
            if (kq.DongBo != null)
            {
                Console.WriteLine("ĐỒNG BỘ TIẾT DIỆN");
                foreach (var n in kq.DongBo.Nhom)
                    Console.WriteLine($"  {n.Ten,-22} {n.TietDienPm,-22} {(n.TiSoPm is double t ? t.ToString("0.00", CultureInfo.InvariantCulture) : "  – "),5} → ETABS {(n.Btct ? $"As {n.AsEt * 1e6:0} mm²" : n.TuChon ? n.TietDienEt : "(giữ)"),-22} tỉ số {n.TiSoEt:0.00}  {n.Muc}");
            }
            foreach (var c in capNhat) Console.WriteLine("  [CẬP NHẬT] " + c);
            foreach (var c in kq.CanhBao) Console.WriteLine("  [CẢNH BÁO ETABS] " + c);
            foreach (var f in tepRa) Console.WriteLine("=> " + f);
            Console.WriteLine("KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.");
            bool lech = (kq.DongBo?.SoNhomLech ?? 0) > 0 || (phamVi == PhamViEtabs.KhungPhang && kq.SoSanh.SaiSoNoiLucMax > ch.Nguong.NoiLucLechNhieu);
            return lech ? 3 : 0;
        }

        /// <summary>Tìm ETABSv1.dll của bộ giả lập: cạnh nhaxuong, hoặc src/NhaXuong.EtabsGiaLap/bin/(Release|Debug)/netstandard2.0 ở các thư mục cha.</summary>
        public static string? TimGiaLap()
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 10 && d != null; i++, d = d.Parent)
                foreach (var cfg in new[] { "Release", "Debug" })
                {
                    var p = Path.Combine(d.FullName, "src", "NhaXuong.EtabsGiaLap", "bin", cfg, "netstandard2.0", "ETABSv1.dll");
                    if (File.Exists(p)) return p;
                }
            return null;
        }
    }
}
