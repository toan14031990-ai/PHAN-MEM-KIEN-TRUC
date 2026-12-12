using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.Gia;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.LapDuToan;
using NhaXuong.DuToan.MoHinh.Xuat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong dutoan &lt;tệp.json&gt; --toanbo --xuat &lt;tên.xlsx&gt;</c>: dự toán từ mô hình
    /// (mốc 10: toàn bộ công trình – kết cấu, kiến trúc, mái và bao che; mốc 5: <c>--phan kientruc</c>).</summary>
    public static class LenhDuToan
    {
        public const string HuongDan = @"Dự toán từ mô hình (kiểu G8):
  nhaxuong dutoan <tệp.json> --toanbo --xuat <tên.xlsx> [tuỳ chọn]
      TOÀN BỘ CÔNG TRÌNH (mốc 10): kết cấu (đào đắp, cọc, bê tông + cốt thép + ván khuôn móng, giằng móng, cột/dầm/sàn BTCT,
      thép hình cột/kèo/xà gồ/giằng/dầm cầu trục, ray, bu lông neo, sơn), kiến trúc (tường, hoàn thiện, nền, cửa),
      mái và bao che (tôn, vách, phụ kiện, thoát nước). Nên dùng mô hình đã thiết kế (<tên>_DA-THIET-KE.json của lệnh hosokc)
      để khối lượng kết cấu theo tiết diện tính toán; mô hình chưa thiết kế thì dùng tiết diện sơ bộ (có cảnh báo).
  nhaxuong dutoan <tệp.json> --phan kientruc|ketcau --xuat <tên.xlsx> [tuỳ chọn]   Chỉ một phần (mốc 5: kiến trúc)
      Bóc khối lượng từ mô hình, gán mã định mức (bảng tra mốc 3), điền đơn giá (công bố giá mốc 2),
      tính VL/NC/M, chi phí chung, thu nhập chịu thuế tính trước, GTGT, nhà tạm. Ghi:
        <tên>.xlsx           Tổng hợp kinh phí (theo phần) + Dự toán chi tiết (có diễn giải) + Đơn giá chi tiết + Phân tích vật tư
                             + Tổng hợp vật tư + Bù giá
        <tên>_nhap_G8.xlsx   Bảng khối lượng (mã hiệu, đơn vị, khối lượng) để nhập vào G8
        <tên>_can_chon.csv   Dòng CẦN CHỌN / THIẾU MÃ: điền cột chon_ma rồi chạy 'nhaxuong dinhmuc chon'
        <tên>_bao_cao.txt    Tóm tắt, dòng thiếu mã/giá, giả định
  nhaxuong dutoan --xuat-cau-hinh <thư mục>   Xuất du_toan_kien_truc.json và don_gia_nhan_cong_may.csv để sửa

Tuỳ chọn:
  --bang-gia <tệp.csv>       Bảng giá chung (mặc định du_lieu/gia/bang_gia_chung.csv)
  --tinh <tên>  --khu-vuc <tên>   Lọc giá theo tỉnh / khu vực
  --ky-goc <kỳ>              Lập đơn giá theo giá kỳ gốc (ví dụ 2026-07) và bù chênh lệch vật liệu đến kỳ mới nhất (sheet Bu gia)
  --bang-gia-goc <tệp.csv>   Bảng giá chứa kỳ gốc (mặc định: cùng --bang-gia)
  --gia-bo-sung <tệp.csv>    Báo giá bổ sung (ma, ten, don_vi, gia, nguon) cho vật tư công bố giá không có
  --don-gia-nc-may <tệp.csv> Đơn giá nhân công / ca máy (mặc định bảng GIẢ LẬP nhúng sẵn)
  --cau-hinh <tệp.json>      Cấu hình bóc khối lượng và tỷ lệ chi phí (mặc định du_toan_kien_truc.json nhúng sẵn)
  --bang-tra <thư mục>  --du-lieu <thư mục>   Như lệnh dinhmuc (bảng tra đã sửa, từ điển lựa chọn mã)
  --quy-tac <tệp.json>  --quy-tac-kien-truc <tệp.json>   Như lệnh ve";

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string?>();
            var viTri = new List<string>();
            for (int i = 0; i < args.Length; i++)
            {
                var a = args[i];
                if (a is "--toanbo" or "--toan-bo") { tc["phan"] = "toanbo"; continue; }
                if (a is "--phan" or "--ky-goc" or "--bang-gia-goc" or "--xuat" or "--bang-gia" or "--tinh" or "--khu-vuc" or "--gia-bo-sung" or "--don-gia-nc-may" or "--cau-hinh"
                    or "--bang-tra" or "--du-lieu" or "--quy-tac" or "--quy-tac-kien-truc" or "--xuat-cau-hinh" or "--danh-muc")
                {
                    if (i + 1 >= args.Length) throw new ArgumentException($"Tuỳ chọn {a} cần một giá trị.");
                    tc[a.TrimStart('-')] = args[++i];
                }
                else if (a.StartsWith("-")) throw new ArgumentException($"Không hiểu tuỳ chọn '{a}'.\n\n" + HuongDan);
                else viTri.Add(a);
            }
            if (tc.TryGetValue("xuat-cau-hinh", out var xch) && xch != null)
            {
                Directory.CreateDirectory(xch);
                File.WriteAllText(Path.Combine(xch, CauHinhDuToanKt.TenTep), CauHinhDuToanKt.DocTaiNguyen(CauHinhDuToanKt.TenTep), new UTF8Encoding(false));
                File.WriteAllText(Path.Combine(xch, CauHinhDuToanKt.TenTepNcMay), CauHinhDuToanKt.DocTaiNguyen(CauHinhDuToanKt.TenTepNcMay), new UTF8Encoding(true));
                Console.WriteLine($"=> Đã xuất {CauHinhDuToanKt.TenTep}, {CauHinhDuToanKt.TenTepNcMay} vào {xch}.");
                return 0;
            }
            if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong dutoan <tệp.json> --toanbo --xuat <tên.xlsx>  (hoặc --phan kientruc|ketcau)");
            var phan = tc.TryGetValue("phan", out var p) && p != null ? p.ToLowerInvariant() : "kientruc";
            phan = phan switch { "kt" => "kientruc", "kc" => "ketcau", "toan-bo" or "tatca" => "toanbo", _ => phan };
            if (phan is not ("kientruc" or "ketcau" or "toanbo")) throw new ArgumentException($"--phan '{p}' không hợp lệ: kientruc | ketcau | toanbo (hoặc --toanbo).");
            if (!tc.TryGetValue("xuat", out var xuat) || xuat == null) throw new ArgumentException("Thiếu --xuat <tên.xlsx>.");

            // 1. Mô hình.
            var tep = viTri[0];
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var doc = DocGhiMoHinh.DocTep(tep);
            In(doc.ThongBao, chiLoi: true);
            if (doc.CongTrinh == null) return 2;
            var qt = tc.TryGetValue("quy-tac", out var q) && q != null ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var qkt = tc.TryGetValue("quy-tac-kien-truc", out var qk) && qk != null ? QuyTacKienTruc.DocTep(qk) : QuyTacKienTruc.MacDinh();
            var dung = DungMoHinh.Dung(doc.CongTrinh, qt, qkt);
            In(dung.ThongBao, chiLoi: true);
            if (!dung.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi, không lập dự toán."); return 2; }
            var m = dung.MoHinh!;

            // 2. Bảng tra, giá, cấu hình.
            var duLieu = tc.TryGetValue("du-lieu", out var dl) && dl != null ? dl : Path.Combine("du_lieu", "dinh_muc");
            var thuMucBt = tc.TryGetValue("bang-tra", out var bt) && bt != null ? bt : Path.Combine(duLieu, "bang_tra");
            var bang = Directory.Exists(thuMucBt) ? BangTraDinhMuc.DocThuMuc(thuMucBt)
                : tc.ContainsKey("bang-tra") ? throw new ArgumentException($"Không có thư mục bảng tra '{thuMucBt}'.") : BangTraDinhMuc.MacDinh();
            var gan = new GanMaDinhMuc(bang, GanMaDinhMuc.DocTuDien(duLieu));
            var bg = tc.TryGetValue("bang-gia", out var g) && g != null ? g : Path.Combine("du_lieu", "gia", KhoGia.TenBangChung);
            tc.TryGetValue("tinh", out var tinh);
            tc.TryGetValue("khu-vuc", out var kv);
            BangGiaVatTu gia;
            if (File.Exists(bg)) gia = BangGiaVatTu.Doc(bg, tinh, kv);
            else if (tc.ContainsKey("bang-gia")) throw new ArgumentException($"Không tìm thấy bảng giá '{bg}'.");
            else { gia = BangGiaVatTu.Rong(); Console.WriteLine($"[CẢNH BÁO] Chưa có bảng giá {bg}: mọi vật tư sẽ THIẾU GIÁ. Nhập công bố giá bằng 'nhaxuong gia nhap' hoặc dùng --bang-gia."); }
            // Bù giá: đơn giá theo kỳ gốc, bảng giá hiện hành để tính chênh lệch.
            BangGiaVatTu? giaHienHanh = null;
            tc.TryGetValue("ky-goc", out var kyGoc);
            if (kyGoc != null)
            {
                var bgGoc = tc.TryGetValue("bang-gia-goc", out var bgg) && bgg != null ? bgg : bg;
                if (!File.Exists(bgGoc)) throw new ArgumentException($"Không tìm thấy bảng giá kỳ gốc '{bgGoc}'.");
                var giaGoc = BangGiaVatTu.Doc(bgGoc, tinh, kv, kyGoc);
                if (giaGoc.Gia.Count == 0) throw new ArgumentException($"Bảng giá '{bgGoc}' không có dòng nào của kỳ '{kyGoc}'.");
                giaHienHanh = gia;
                gia = giaGoc;
            }
            var boSung = new List<string>();
            if (tc.TryGetValue("gia-bo-sung", out var gbs) && gbs != null)
            {
                if (!File.Exists(gbs)) throw new ArgumentException($"Không tìm thấy báo giá bổ sung '{gbs}'.");
                boSung = BaoGiaBoSung.Gop(gia, gbs);
                if (giaHienHanh != null) BaoGiaBoSung.Gop(giaHienHanh, gbs);
            }
            var ncMay = tc.TryGetValue("don-gia-nc-may", out var nm) && nm != null ? DonGiaNcMay.DocTep(nm) : DonGiaNcMay.MacDinh();
            var ch = tc.TryGetValue("cau-hinh", out var chp) && chp != null ? CauHinhDuToanKt.DocTep(chp) : CauHinhDuToanKt.MacDinh();

            // 3. Bóc khối lượng, lập dự toán, xuất.
            bool toanBo = phan == "toanbo";
            BangKhoiLuong kl;
            if (phan == "kientruc") kl = BocKhoiLuongKienTruc.Boc(m, ch);
            else
            {
                if (m.KetCau.DaThietKe == null)
                    Console.WriteLine("[CẢNH BÁO] Mô hình chưa có ketCau.daThietKe: khối lượng kết cấu theo tiết diện SƠ BỘ. Chạy 'nhaxuong hosokc' rồi lập dự toán từ tệp _DA-THIET-KE.json.");
                kl = BocKhoiLuongKetCau.Boc(m, ch);
                if (toanBo) { kl.Gop(BocKhoiLuongKienTruc.Boc(m, ch)); kl.ThuTu = PhanDuToan.ThuTuHangMuc; }
                kl.GanPhan();
            }
            var kq = LapDuToanKienTruc.Lap(kl, gan, gia, ncMay, ch, giaHienHanh, kyGoc ?? "", toanBo || phan == "ketcau");
            if (phan == "ketcau") { kq.TenPhan = PhanDuToan.KetCau; kq.ThongBao.Add("Chỉ lập phần kết cấu (--phan ketcau)."); }
            var tt = m.CongTrinh.ThongTin;
            kq.TenCongTrinh = tt.Ten; kq.HangMuc = tt.HangMuc; kq.ChuDauTu = tt.ChuDauTu; kq.DiaDiem = tt.DiaDiem.Ten;
            kq.BoSungGia.AddRange(boSung);

            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(xuat))!;
            Directory.CreateDirectory(thuMuc);
            var goc = Path.Combine(thuMuc, Path.GetFileNameWithoutExtension(xuat));
            var tepXlsx = goc + ".xlsx";
            XuatExcelG8.Xuat(kq, tepXlsx);
            XuatNhapG8.Xuat(kq, goc + "_nhap_G8.xlsx");
            KhoGia.GhiUtf8Bom(goc + "_can_chon.csv", XuLyDanhSach.CsvCanChon(kq.Dong.Select(d => d.Gan)));
            var bc = LapDuToanKienTruc.BaoCao(kq);
            KhoGia.GhiUtf8Bom(goc + "_bao_cao.txt", bc);
            Console.Write(bc);
            Console.WriteLine($"=> Đã ghi {tepXlsx}, {Path.GetFileName(goc)}_nhap_G8.xlsx, _can_chon.csv, _bao_cao.txt");
            return 0;
        }

        private static void In(DanhSachThongBao tb, bool chiLoi)
        {
            foreach (var t in tb.Where(t => !chiLoi || t.MucDo == MucDo.Loi))
                Console.WriteLine(t.ToString());
        }
    }
}
