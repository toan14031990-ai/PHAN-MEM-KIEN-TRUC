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
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.Xuat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong noiluc</c>: dựng sơ đồ tính khung ngang, giải nội lực các trường hợp tải, tổ hợp, bao; xuất Excel + biểu đồ.
    /// Mã thoát: 0 thành công, 1 sai lệnh, 2 dữ liệu lỗi / sơ đồ biến hình, 3 kiểm chứng không đạt hoặc bản vẽ còn chữ chồng.</summary>
    public static class LenhNoiLuc
    {
        private const string HuongDan = @"nhaxuong noiluc <tep.json> --xuat <bang_noi_luc.xlsx | thu_muc> [--bieudo M,N,V] [tuỳ chọn]
nhaxuong noiluc --kiem-chung <thu_muc>

Dựng sơ đồ tính khung ngang phẳng từ mô hình (nút, thanh, gối ngàm/khớp, khớp đầu thanh, tiết diện SƠ BỘ),
gán tải các trường hợp + tổ hợp của module tải trọng (TCVN 2737:2023), giải bằng PTHH thanh (ma trận độ cứng),
xuất nội lực M, N, V tại các tiết diện, chuyển vị nút, phản lực, bao nội lực TTGH I, bao chuyển vị TTGH II.
Chưa chọn tiết diện (mốc 8).

Tuỳ chọn:
  --xuat <tep.xlsx|thu_muc>   Bảng nội lực Excel. Thư mục: tên tự đặt <ten>_NOI-LUC_K<khung>.xlsx
  --bieudo <M,N,V>            Biểu đồ cần vẽ (DXF tờ A1, cạnh tệp Excel): <ten>_BIEU-DO-M_K<khung>.dxf…
  --khung <ten|dien-hinh|tat-ca>  Khung cần giải (mặc định: khung điển hình – rộng nhận tải lớn nhất, gần giữa nhà)
  --png                       Render biểu đồ ra PNG (tools/ve_png.py)
  --so-do                     Ghi thêm <ten>_SO-DO-TINH_K<khung>.json (sơ đồ + kết quả) để đối chiếu tools/doi_chieu_pynite.py
  --kiem-chung <thu_muc>      Chạy bài mẫu có lời giải tay, ghi KIEM_CHUNG.xlsx + KIEM_CHUNG.md
  --cau-hinh-noi-luc <tep>    Thay noi_luc.json (vật liệu, liên kết mặc định, tiết diện phụ)
  --cau-hinh-tai <tep>  --tai-trong <tep>  --quy-tac <tep>  --quy-tac-kien-truc <tep>  --chuan-ban-ve <tep>  --ngay <dd/MM/yyyy>

Liên kết khai báo riêng trong tệp mô hình: ""noiLuc"": { ""chanCot"": ""Ngam|Khop"", ""keoCot"": ""Cung|Khop"", ""dinhCotGiua"": ""Cung|Khop"", ""damSanCotKhung"": ""Cung|Khop"", ""khung"": ""4"" }";

        private static readonly string[] CoGiaTri = { "--xuat", "--bieudo", "--khung", "--kiem-chung", "--cau-hinh-noi-luc", "--cau-hinh-tai", "--tai-trong", "--quy-tac", "--quy-tac-kien-truc", "--chuan-ban-ve", "--ngay" };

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
                else if (a[i] is "--png" or "--so-do") tc[a[i].TrimStart('-')] = "";
                else if (a[i].StartsWith("-")) { Console.Error.WriteLine($"Không hiểu tuỳ chọn '{a[i]}'.\n\n{HuongDan}"); return 1; }
                else viTri.Add(a[i]);
            }
            int ma = 0;
            if (tc.TryGetValue("kiem-chung", out var tmKc)) ma = KiemChungBoGiai(tmKc);
            if (viTri.Count == 0) { if (tc.ContainsKey("kiem-chung")) return ma; Console.Error.WriteLine("Thiếu đường dẫn tệp mô hình .json.\n\n" + HuongDan); return 1; }
            if (viTri.Count > 1) { Console.Error.WriteLine("Chỉ nhận một tệp mô hình."); return 1; }
            if (!tc.TryGetValue("xuat", out var xuat)) { Console.Error.WriteLine("Thiếu --xuat <bang_noi_luc.xlsx|thu_muc>.\n\n" + HuongDan); return 1; }
            var bieuDo = new List<string>();
            if (tc.TryGetValue("bieudo", out var bd))
                foreach (var x in bd.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim().ToUpperInvariant()))
                {
                    if (x is not ("M" or "N" or "V")) { Console.Error.WriteLine($"--bieudo: '{x}' không hợp lệ (M, N, V)."); return 1; }
                    if (!bieuDo.Contains(x)) bieuDo.Add(x);
                }
            string tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }

            var doc = DocGhiMoHinh.DocTep(tep);
            foreach (var t in doc.ThongBao) Console.WriteLine(t);
            if (doc.CongTrinh == null) return 2;
            var qt = tc.TryGetValue("quy-tac", out var q) ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var qkt = tc.TryGetValue("quy-tac-kien-truc", out var qk) ? QuyTacKienTruc.DocTep(qk) : QuyTacKienTruc.MacDinh();
            var dung = DungMoHinh.Dung(doc.CongTrinh, qt, qkt);
            foreach (var t in dung.ThongBao.Where(t => t.MucDo != MucDo.ThongTin)) Console.WriteLine(t);
            if (!dung.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi, không giải."); return 2; }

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
            foreach (var t in kqTai.ThongBao.Where(t => t.MucDo != MucDo.ThongTin)) Console.WriteLine(t);
            if (kqTai.ThongBao.CoLoi) { Console.WriteLine("=> Khai báo tải có lỗi."); return 2; }

            var dsd = new DungSoDoTinh(lap, chNl, kbNl);
            string chonKhung = tc.TryGetValue("khung", out var kh) ? kh : kbNl.Khung ?? "dien-hinh";
            var dsKhung = chonKhung switch
            {
                "dien-hinh" => new List<string> { dsd.KhungDienHinh() },
                "tat-ca" => dsd.TenKhung.ToList(),
                _ => chonKhung.Split(',').Select(s => s.Trim()).ToList(),
            };
            foreach (var k in dsKhung)
                if (!dsd.TenKhung.Contains(k)) { Console.Error.WriteLine($"Không có khung '{k}'. Các khung: {string.Join(", ", dsd.TenKhung)}."); return 1; }

            string ten = Path.GetFileNameWithoutExtension(tep);
            bool laTep = xuat.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && dsKhung.Count == 1;
            string thuMuc = laTep ? Path.GetDirectoryName(Path.GetFullPath(xuat))! : xuat;
            Directory.CreateDirectory(thuMuc);
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            int loiVe = 0;
            foreach (var k in dsKhung)
            {
                string hauTo = "K" + TenTep(k);
                SoDoKhung sd;
                PhanTichNoiLuc pt;
                try
                {
                    sd = dsd.Dung(k);
                    foreach (var t in sd.ThongBao) Console.WriteLine(t);
                    pt = new PhanTichNoiLuc(sd, chNl.PhanTich.BuocDiemBieuDo);
                }
                catch (SoDoBienHinhException ex) { Console.Error.WriteLine($"[LỖI] Khung {k}: {ex.Message}"); return 2; }

                string xlsx = laTep ? xuat : Path.Combine(thuMuc, $"{ten}_NOI-LUC_{hauTo}.xlsx");
                var bang = pt.TaoBang(kqTai.TenCongTrinh);
                GhiBang.GhiXlsx(bang, xlsx);
                Console.WriteLine($"=> Đã xuất {xlsx} ({bang.Count} trang: {string.Join(", ", bang.Select(b => b.Ten))}).");
                if (tc.ContainsKey("so-do"))
                {
                    string js = Path.Combine(thuMuc, $"{ten}_SO-DO-TINH_{hauTo}.json");
                    GhiSoDoTinh.Ghi(pt, js);
                    Console.WriteLine($"=> Đã xuất {js}");
                }
                TomTat(pt);
                foreach (var dl in bieuDo)
                {
                    var du = TaoDuLieu(pt, dl, dung.MoHinh!.CongTrinh, tc.TryGetValue("ngay", out var ng) ? ng : DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), k);
                    var to = new BieuDoNoiLuc(du, chuan).Tao();
                    string dxf = Path.Combine(thuMuc, $"{ten}_BIEU-DO-{dl}_{hauTo}.dxf");
                    new BoGhiDxf().Ghi(to, chuan, dxf);
                    var loi = KiemTraBanVe.KiemTra(to, chuan);
                    loiVe += loi.Count;
                    Console.WriteLine($"=> Đã xuất {dxf}" + (loi.Count == 0 ? " (tự kiểm tra: không có chữ chồng chữ)" : $" – {loi.Count} vấn đề trình bày:"));
                    foreach (var l in loi.Take(20)) Console.WriteLine("  - " + l);
                    if (tc.ContainsKey("png")) VePng(dxf);
                }
            }
            return ma != 0 ? ma : loiVe > 0 ? 3 : 0;
        }

        private static string TenTep(string khung) => new string(khung.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray()).Trim('-');

        private static string So(double v, string f = "0.0") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        private static void TomTat(PhanTichNoiLuc pt)
        {
            var sd = pt.SoDo;
            double du = pt.Giai.KetQua.Max(k => Math.Max(Math.Abs(k.DuCanBang.FY), Math.Max(Math.Abs(k.DuCanBang.FZ), Math.Abs(k.DuCanBang.M))));
            Console.WriteLine($"[{sd.Ten.ToUpperInvariant()}] {sd.Nut.Count} nút, {sd.Thanh.Count} thanh, {sd.TruongHop.Count} trường hợp, {pt.ToHopTinhToan.Count} tổ hợp tính toán + {pt.ToHopTieuChuan.Count} tiêu chuẩn; dư cân bằng lớn nhất {du:0.0E+0}.");
            foreach (var p in pt.Khung.PhanTu)
            {
                var ii = Enumerable.Range(0, pt.Diem.Count).Where(i => pt.Diem[i].PhanTu == p.Ma).ToList();
                if (ii.Count == 0) continue;
                Console.WriteLine($"  {p.Ma,-8} M: {So(ii.Min(i => pt.Bao[i].M.Min)),8} ÷ {So(ii.Max(i => pt.Bao[i].M.Max)),7} kNm   N: {So(ii.Min(i => pt.Bao[i].N.Min)),8} ÷ {So(ii.Max(i => pt.Bao[i].N.Max)),7} kN   V: {So(ii.Min(i => pt.Bao[i].V.Min)),7} ÷ {So(ii.Max(i => pt.Bao[i].V.Max)),7} kN");
            }
            var dinh = sd.Nut.Where(n => n.GhiChu.StartsWith("Đỉnh")).ToList();
            if (dinh.Count > 0 && pt.ToHopTieuChuan.Count > 0)
            {
                var n = dinh.OrderByDescending(x => Math.Max(Math.Abs(pt.BaoChuyenVi[x.So].UY.Max), Math.Abs(pt.BaoChuyenVi[x.So].UY.Min))).First();
                var b = pt.BaoChuyenVi[n.So].UY;
                Console.WriteLine($"  Chuyển vị ngang lớn nhất đỉnh cột (TTGH II): {So(Math.Max(Math.Abs(b.Max), Math.Abs(b.Min)) * 1000, "0.0")} mm tại {n.GhiChu} (H = {So(n.Z, "0.00")} m, H/{So(n.Z / Math.Max(1e-9, Math.Max(Math.Abs(b.Max), Math.Abs(b.Min))), "0")}).");
            }
        }

        /// <summary>Đổi kết quả sang dữ liệu trung lập cho tờ biểu đồ.</summary>
        internal static DuLieuBieuDo TaoDuLieu(PhanTichNoiLuc pt, string dl, Core.MoHinh.CongTrinh ct, string ngay, string khung)
        {
            var sd = pt.SoDo;
            var d = new DuLieuBieuDo
            {
                TenKhung = sd.Ten, DaiLuong = dl,
                TenDaiLuong = dl switch { "M" => "MÔ MEN", "N" => "LỰC DỌC", _ => "LỰC CẮT" },
                DonVi = dl == "M" ? "kNm" : "kN",
            };
            foreach (var t in sd.Thanh)
            {
                var a = sd.Nut[t.NutDau]; var b = sd.Nut[t.NutCuoi];
                d.Thanh.Add((a.Y, a.Z, b.Y, b.Z));
                var (c, s, _) = sd.Huong(t);
                if (t.KhopDau) d.Khop.Add((a.Y, a.Z, c, s));
                if (t.KhopCuoi) d.Khop.Add((b.Y, b.Z, -c, -s));
            }
            foreach (var n in sd.Nut.Where(n => n.Goi is LoaiGoi.Ngam or LoaiGoi.Khop)) d.Goi.Add((n.Y, n.Z, n.Goi == LoaiGoi.Ngam));

            double Lay(NoiLucTietDien v) => dl == "M" ? v.M : dl == "N" ? v.N : v.V;
            List<DuongBieuDo> Duong(Func<int, double> max, Func<int, double>? min)
            {
                var ds = new List<DuongBieuDo>();
                foreach (var nhom in Enumerable.Range(0, pt.Diem.Count).GroupBy(i => pt.Diem[i].Thanh))
                {
                    var t = sd.Thanh[nhom.Key];
                    var (c, s, _) = sd.Huong(t);
                    // M vẽ về phía thớ căng (−y địa phương); N, V dương vẽ về phía +y địa phương
                    var du = new DuongBieuDo { HuongY = dl == "M" ? s : -s, HuongZ = dl == "M" ? -c : c, Min = min == null ? null : new List<double>() };
                    foreach (var i in nhom)
                    {
                        du.Y.Add(pt.Diem[i].Y); du.Z.Add(pt.Diem[i].Z);
                        du.Max.Add(max(i)); du.Min?.Add(min!(i));
                    }
                    ds.Add(du);
                }
                return ds;
            }
            d.Bao.TieuDe = $"BAO {dl} – TỔ HỢP TÍNH TOÁN TTGH I ({pt.ToHopTinhToan.Count} tổ hợp; đỏ: lớn nhất, xanh: nhỏ nhất)";
            d.Bao.Duong.AddRange(Duong(i => dl == "M" ? pt.Bao[i].M.Max : dl == "N" ? pt.Bao[i].N.Max : pt.Bao[i].V.Max,
                                      i => dl == "M" ? pt.Bao[i].M.Min : dl == "N" ? pt.Bao[i].N.Min : pt.Bao[i].V.Min));
            for (int c = 0; c < pt.Giai.KetQua.Count; c++)
            {
                int cc = c;
                var h = new HinhBieuDo { TieuDe = $"{pt.Giai.KetQua[c].Ma} (tiêu chuẩn)" };
                h.Duong.AddRange(Duong(i => Lay(pt.TheoTruongHop[cc][i]), null));
                d.TruongHop.Add(h);
            }
            d.GhiChu.Add(dl == "M" ? "Mô men vẽ về phía thớ căng." : $"{(dl == "N" ? "Lực dọc" : "Lực cắt")} dương vẽ về phía trên thanh ngang/xiên, phía trái cột; N dương là kéo.");
            d.GhiChu.Add($"Hình trên: bao nội lực các tổ hợp tính toán (hệ số γf × ψ đã gồm). Các hình nhỏ: từng trường hợp tải, giá trị tiêu chuẩn (chưa nhân γf). Đơn vị {d.DonVi}.");
            d.GhiChu.Add("Ghi giá trị ở hai đầu thanh và cực trị; giá trị đầy đủ tại mọi tiết diện trong bảng Excel NOI-LUC (trang BaoNoiLuc, NoiLucTH, CucTri).");
            foreach (var g in pt.Khung.PhanTu.GroupBy(p => p.Thanh.Count > 0 ? sd.Thanh[p.Thanh[0]].TietDien.Ten : "").Where(g => g.Key != ""))
                d.GhiChu.Add($"{string.Join(", ", g.Select(p => p.Ma))}: {g.Key} (sơ bộ).");
            var nach = sd.Thanh.Where(t => t.TietDien.Ten.StartsWith("Nách")).Select(t => t.TietDien.Ten).Distinct().ToList();
            foreach (var n in nach) d.GhiChu.Add($"Đoạn nách khung: {n.Substring(5)} (h tương đương, sơ bộ).");
            d.GhiChu.Add("Ký hiệu: gạch chân = ngàm, tam giác = khớp, vòng tròn nhỏ = khớp đầu thanh.");
            d.GhiChu.Add("Tiết diện SƠ BỘ; mốc 8 chọn tiết diện theo TCVN và giải lại. Kỹ sư có chứng chỉ kiểm tra và ký.");
            var tt = ct.ThongTin;
            d.KhungTen = new NoiDungKhungTen
            {
                ChuDauTu = tt.ChuDauTu,
                CongTrinh = (tt.Ten + (string.IsNullOrWhiteSpace(tt.DiaDiem.Ten) ? "" : " – " + tt.DiaDiem.Ten)).ToUpperInvariant(),
                HangMuc = tt.HangMuc.ToUpperInvariant(),
                KyHieu = (string.IsNullOrWhiteSpace(tt.MaHoSo) ? "" : tt.MaHoSo + "-") + $"KC-NL-{dl}",
                Ngay = ngay, SoTo = "", TyLe = "—",
            };
            return d;
        }

        private static int KiemChungBoGiai(string thuMuc)
        {
            Directory.CreateDirectory(thuMuc);
            var ds = KiemChung.Chay();
            var b = KiemChung.Bang(ds);
            GhiBang.GhiXlsx(new[] { b }, Path.Combine(thuMuc, "KIEM_CHUNG.xlsx"));
            File.WriteAllText(Path.Combine(thuMuc, "KIEM_CHUNG.md"), KiemChung.BaoCaoMarkdown(ds));
            double max = ds.Max(x => x.SaiSoTuongDoi);
            Console.WriteLine($"[KIỂM CHỨNG] {KiemChung.DanhSach.Count} bài, {ds.Count} đại lượng; sai số tương đối lớn nhất {max:0.0E+0} → {(max < 1e-6 ? "ĐẠT" : "KHÔNG ĐẠT")}. Đã ghi {thuMuc}/KIEM_CHUNG.xlsx, .md");
            return max < 1e-6 ? 0 : 3;
        }

        private static void VePng(string dxf)
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            string? script = null;
            while (d != null && script == null) { var f = Path.Combine(d.FullName, "tools", "ve_png.py"); if (File.Exists(f)) script = f; d = d.Parent; }
            if (script == null) { Console.WriteLine("[PNG] Không tìm thấy tools/ve_png.py, bỏ qua."); return; }
            var png = Path.ChangeExtension(dxf, ".png");
            try
            {
                var p = Process.Start(new ProcessStartInfo("python3", $"-I \"{script}\" \"{dxf}\" \"{png}\" --kho A1") { UseShellExecute = false })!;
                p.WaitForExit();
                Console.WriteLine(p.ExitCode == 0 ? $"[PNG] Đã render {png}" : "[PNG] Render thất bại (cần python3 + ezdxf + matplotlib).");
            }
            catch (Exception ex) { Console.WriteLine("[PNG] Không chạy được python3: " + ex.Message); }
        }
    }
}
