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
        <tên>.xlsx           Tổng hợp kinh phí (theo phần) + Dự toán chi tiết + Diễn giải khối lượng + Đơn giá chi tiết + Phân tích vật tư
                             + Tổng hợp vật tư + Bù giá
        <tên>_nhap_G8.xlsx   Bảng khối lượng (mã hiệu, đơn vị, khối lượng) để nhập vào G8
        <tên>_can_chon.csv   Dòng CẦN CHỌN / THIẾU MÃ: điền cột chon_ma rồi chạy 'nhaxuong dinhmuc chon'
        <tên>_bao_cao.txt    Tóm tắt, dòng thiếu mã/giá, giả định
  nhaxuong dutoan --xuat-cau-hinh <thư mục>   Xuất du_toan_kien_truc.json, don_gia_nhan_cong_may.csv và gia_vat_lieu_mau.csv để sửa

Tuỳ chọn:
  --bang-gia <tệp.csv>       Bảng giá chung (mặc định du_lieu/gia/bang_gia_chung.csv)
  --tinh <tên>  --khu-vuc <tên>   Lọc giá theo tỉnh / khu vực
  --ky-goc <kỳ>              Lập đơn giá theo giá kỳ gốc (ví dụ 2026-07) và bù chênh lệch vật liệu đến kỳ mới nhất (sheet Bu gia)
  --bang-gia-goc <tệp.csv>   Bảng giá chứa kỳ gốc (mặc định: cùng --bang-gia)
  --gia-bo-sung <tệp.csv>    Báo giá bổ sung (ma, ten, don_vi, gia, nguon) cho vật tư công bố giá không có
  --khong-gia-mau            Không lấp vật tư thiếu giá bằng GIÁ MẪU nhúng sẵn (mặc định có lấp, ghi rõ GIÁ MẪU, ô tô vàng)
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
                if (a is "--khong-gia-mau") { tc["khong-gia-mau"] = "1"; continue; }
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
                File.WriteAllText(Path.Combine(xch, CauHinhDuToanKt.TenTepGiaMau), CauHinhDuToanKt.DocTaiNguyen(CauHinhDuToanKt.TenTepGiaMau), new UTF8Encoding(true));
                Console.WriteLine($"=> Đã xuất {CauHinhDuToanKt.TenTep}, {CauHinhDuToanKt.TenTepNcMay}, {CauHinhDuToanKt.TenTepGiaMau} vào {xch} (giá mẫu sửa xong dùng lại với --gia-bo-sung).");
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

            // 2. Bóc khối lượng, lập dự toán, xuất (dùng chung với nút "Xuất khối lượng" của hộp thoại).
            var bg = tc.TryGetValue("bang-gia", out var g) && g != null ? g : Path.Combine("du_lieu", "gia", KhoGia.TenBangChung);
            if (tc.ContainsKey("bang-gia") && !File.Exists(bg)) throw new ArgumentException($"Không tìm thấy bảng giá '{bg}'.");
            bool giaMau = !tc.ContainsKey("khong-gia-mau");
            if (!File.Exists(bg)) Console.WriteLine($"[CẢNH BÁO] Chưa có bảng giá {bg}: " + (giaMau
                ? "vật liệu lấy GIÁ MẪU nhúng sẵn (không phải công bố giá). Nhập công bố giá bằng 'nhaxuong gia nhap' hoặc dùng --bang-gia."
                : "mọi vật tư sẽ THIẾU GIÁ. Nhập công bố giá bằng 'nhaxuong gia nhap' hoặc dùng --bang-gia."));
            string? Lay(string k) => tc.TryGetValue(k, out var v) ? v : null;
            var tcx = new TuyChonXuatDuToan
            {
                Phan = phan, TepBangGia = File.Exists(bg) ? bg : null, Tinh = Lay("tinh"), KhuVuc = Lay("khu-vuc"),
                KyGoc = Lay("ky-goc"), TepBangGiaGoc = Lay("bang-gia-goc"), TepGiaBoSung = Lay("gia-bo-sung"),
                TepDonGiaNcMay = Lay("don-gia-nc-may"), TepCauHinh = Lay("cau-hinh"), ThuMucDuLieu = Lay("du-lieu"), ThuMucBangTra = Lay("bang-tra"),
                DungGiaMau = giaMau,
            };
            // Trang trí mặt tiền (khung cổng, lam, dải ốp, logo), mái đón, sân đường dựng ở lớp vẽ: lấy cùng hình với bản vẽ.
            tcx.MatTien.AddRange(NhaXuong.Drawing.BanVe.KhoiLuongNgoaiThat.MatTienMaiDon(m, NhaXuong.Drawing.CauHinh.ChuanBanVe.MacDinh()));
            tcx.SanDuong.AddRange(NhaXuong.Drawing.BanVe.KhoiLuongNgoaiThat.SanDuong(m));
            var kqx = XuatDuToanMoHinh.Xuat(m, xuat, tcx);
            foreach (var cb in kqx.CanhBao.Where(c => !c.StartsWith("Chưa chọn bảng giá"))) Console.WriteLine("[CẢNH BÁO] " + cb);
            Console.Write(kqx.BaoCao);
            Console.WriteLine($"=> Đã ghi {string.Join(", ", kqx.Tep.Select(Path.GetFileName))}");
            return 0;
        }

        private static void In(DanhSachThongBao tb, bool chiLoi)
        {
            foreach (var t in tb.Where(t => !chiLoi || t.MucDo == MucDo.Loi))
                Console.WriteLine(t.ToString());
        }
    }
}
