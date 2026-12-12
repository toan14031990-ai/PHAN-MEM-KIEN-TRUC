using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.NhapNhanh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>mau</c> (thư viện mẫu xưởng) và <c>mota</c> (đọc mô tả bằng chữ) – mốc 12 luồng B.</summary>
    public static class LenhNhapNhanh
    {
        public const string HuongDanMau = @"nhaxuong mau                                  Liệt kê thư viện mẫu xưởng
nhaxuong mau <MA> [-o <tep.json>]             Nạp mẫu: in các ô đã điền, ghi tệp mô hình (mặc định <MA>.json)
nhaxuong mau --tat-ca -o <thu_muc>            Ghi tệp mô hình cho mọi mẫu
Tuỳ chọn: --thu-vien <tep.json>  thư viện mẫu của công ty thay cho mặc định";

        public const string HuongDanMoTa = @"nhaxuong mota ""<mô tả>"" [-o <tep.json>] [--mau <MA>]
    Đọc mô tả bằng chữ, điền vào các ô, dựng tệp mô hình và kiểm tra. Ví dụ:
    nhaxuong mota ""xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi"" -o xuong.json
    --mau <MA>       bắt đầu từ một mẫu trong thư viện, mô tả ghi đè các ô được nhắc tới
    --tep <mota.txt> đọc mô tả từ tệp (UTF-8) thay cho đối số
    --thu-vien <tep.json>  thư viện mẫu của công ty";

        public static int ChayMau(string[] a)
        {
            if (a.Contains("-h") || a.Contains("--help")) { Console.WriteLine(HuongDanMau); return 0; }
            var tc = DocTuyChon(a, out var viTri, "--tat-ca");
            var tv = tc.TryGetValue("thu-vien", out var p) && p != null ? ThuVienMau.DocTep(p) : ThuVienMau.MacDinh();
            if (tc.ContainsKey("tat-ca"))
            {
                if (!tc.TryGetValue("o", out var thuMuc) || thuMuc == null) throw new ArgumentException("Thiếu thư mục đầu ra: -o <thu_muc>.");
                Directory.CreateDirectory(thuMuc);
                int loi = 0;
                foreach (var mau in tv.Mau)
                {
                    var kq = DungTuThongSo.Dung(mau.ThongSo);
                    var tep = Path.Combine(thuMuc, mau.Ma + ".json");
                    DocGhiMoHinh.GhiTep(kq.CongTrinh, tep);
                    var kt = DungMoHinh.Dung(kq.CongTrinh);
                    int sl = kt.ThongBao.Count(t => t.MucDo == MucDo.Loi), cb = kt.ThongBao.Count(t => t.MucDo == MucDo.CanhBao);
                    if (sl > 0) loi++;
                    Console.WriteLine($"{mau.Ma,-20} {tep}  ({(kt.ThanhCong ? "dựng được" : "LỖI")}, {cb} cảnh báo)");
                }
                return loi > 0 ? 2 : 0;
            }
            if (viTri.Count == 0)
            {
                Console.WriteLine("THƯ VIỆN MẪU XƯỞNG (chọn: nhaxuong mau <MÃ> -o <tep.json>)");
                foreach (var g in tv.Mau.GroupBy(m => m.Nhom))
                {
                    Console.WriteLine($"\n{g.Key}:");
                    foreach (var m in g) Console.WriteLine($"  {m.Ma,-20} {m.Ten}\n  {"",-20} {m.MoTa}");
                }
                return 0;
            }
            var mx = tv.Tim(viTri[0]);
            if (mx == null) { Console.Error.WriteLine($"Không có mẫu '{viTri[0]}'. Gõ 'nhaxuong mau' để xem danh sách."); return 1; }
            Console.WriteLine($"MẪU {mx.Ma}: {mx.Ten}\n{mx.MoTa}\n");
            return DungVaGhi(mx.ThongSo, new HashSet<string>(), mx, tc.TryGetValue("o", out var o) && o != null ? o : mx.Ma + ".json");
        }

        public static int ChayMoTa(string[] a)
        {
            if (a.Length == 0 || a.Contains("-h") || a.Contains("--help")) { Console.WriteLine(HuongDanMoTa); return a.Length == 0 ? 1 : 0; }
            var tc = DocTuyChon(a, out var viTri);
            string moTa = tc.TryGetValue("tep", out var tep) && tep != null ? File.ReadAllText(tep) : string.Join(" ", viTri);
            if (string.IsNullOrWhiteSpace(moTa)) throw new ArgumentException("Thiếu mô tả. " + HuongDanMoTa);
            var tv = tc.TryGetValue("thu-vien", out var p) && p != null ? ThuVienMau.DocTep(p) : ThuVienMau.MacDinh();
            MauXuong? mau = null;
            if (tc.TryGetValue("mau", out var ma) && ma != null)
            {
                mau = tv.Tim(ma);
                if (mau == null) { Console.Error.WriteLine($"Không có mẫu '{ma}'. Gõ 'nhaxuong mau' để xem danh sách."); return 1; }
            }

            var doc = DocMoTa.Doc(moTa);
            Console.WriteLine($"MÔ TẢ: {moTa.Trim()}\n\nĐÃ HIỂU:");
            if (doc.DaHieu.Count == 0) Console.WriteLine("  (không nhận ra thông số nào)");
            var nhan = new ThongSoNhanh().DanhSachO().ToDictionary(x => x.Khoa, x => x.Nhan);
            foreach (var d in doc.DaHieu) Console.WriteLine($"  {Nhan(nhan, d.Khoa),-30} {d.GiaTri,-22} ← \"{d.DoanVan}\"");
            InThongBao(doc.ThongBao, "");
            Console.WriteLine();

            var ts = mau != null ? mau.ThongSo.GhepVoi(doc.ThongSo) : doc.ThongSo;
            var tuMoTa = new HashSet<string>(doc.DaHieu.Select(d => d.Khoa));
            string ra = tc.TryGetValue("o", out var o) && o != null ? o : "xuong_tu_mo_ta.json";
            return DungVaGhi(ts, tuMoTa, mau, ra);
        }

        private static int DungVaGhi(ThongSoNhanh ts, HashSet<string> tuMoTa, MauXuong? mau, string tep)
        {
            var kq = DungTuThongSo.Dung(ts);
            var nguonMau = mau?.ThongSo.DanhSachO().Where(x => x.GiaTri != null).Select(x => x.Khoa).ToHashSet() ?? new HashSet<string>();
            Console.WriteLine("CÁC Ô:");
            foreach (var (khoa, nhan, gt) in kq.ThongSo.DanhSachO())
            {
                if (gt == null) continue;
                string nguon = tuMoTa.Contains(khoa) ? "mô tả" : nguonMau.Contains(khoa) ? $"mẫu {mau!.Ma}" : kq.OMacDinh.Contains(khoa) ? "mặc định" : "tự tính";
                Console.WriteLine($"  {nhan,-30} {gt,-26} [{nguon}]");
            }
            InThongBao(kq.ThongBao, "");

            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(tep));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            DocGhiMoHinh.GhiTep(kq.CongTrinh, tep);
            Console.WriteLine($"\nĐã ghi tệp mô hình: {tep}");

            // Kiểm tra ngay bằng bộ dựng mô hình trung tâm.
            var kt = DungMoHinh.Dung(kq.CongTrinh);
            var dangKe = kt.ThongBao.Where(t => t.MucDo != MucDo.ThongTin).ToList();
            foreach (var t in dangKe) Console.WriteLine("  " + t);
            if (!kt.ThanhCong || kq.ThongBao.CoLoi) { Console.WriteLine("=> Mô hình có lỗi, sửa các ô được nêu ở trên."); return 2; }
            var m = kt.MoHinh!;
            Console.WriteLine($"=> Dựng được mô hình: {m.LuoiTruc.TrucNgang.Count} trục ngang, {m.LuoiTruc.TrucDoc.Count} trục dọc, {m.Cot.Count} cột, {m.KienTruc.Cua.Count} cửa, {m.KienTruc.Phong.Count} phòng, {m.KienTruc.CauThang.Count} cầu thang; {dangKe.Count} cảnh báo. Xuất bản vẽ: nhaxuong ve {tep} -o <thu_muc>");
            return 0;
        }

        private static string Nhan(Dictionary<string, string> d, string k) => d.TryGetValue(k, out var n) ? n : k;

        private static void InThongBao(DanhSachThongBao tb, string tienTo)
        {
            foreach (var t in tb) Console.WriteLine($"  {tienTo}{t}");
        }

        private static Dictionary<string, string?> DocTuyChon(string[] a, out List<string> viTri, params string[] co)
        {
            var d = new Dictionary<string, string?>();
            viTri = new List<string>();
            for (int i = 0; i < a.Length; i++)
            {
                if (co.Contains(a[i])) d[a[i].TrimStart('-')] = null;
                else if (a[i] is "-o" or "--mau" or "--tep" or "--thu-vien")
                {
                    if (i + 1 >= a.Length) throw new ArgumentException($"Tuỳ chọn {a[i]} cần một giá trị.");
                    d[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i].StartsWith("--")) throw new ArgumentException($"Không hiểu tuỳ chọn '{a[i]}'.");
                else viTri.Add(a[i]);
            }
            return d;
        }
    }
}
