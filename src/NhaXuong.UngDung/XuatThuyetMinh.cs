using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.ThuyetMinh;
using NhaXuong.DuToan.MoHinh.ThuyetMinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.Etabs.Api;
using NhaXuong.Structural.HoSo;

namespace NhaXuong.UngDung
{
    public sealed class TuyChonThuyetMinh
    {
        public List<PhanThuyetMinh> Phan { get; } = new();
        public bool Word { get; set; } = true;
        public bool Pdf { get; set; } = true;
        /// <summary>Ngày lập ghi trên bìa, dd/MM/yyyy.</summary>
        public string Ngay { get; set; } = "";
        /// <summary>Ngày khởi công, chỉ dùng cho biện pháp thi công. Trống: thứ Hai tuần sau, như phần tiến độ.</summary>
        public DateTime? KhoiCong { get; set; }
        public bool LamChuNhat { get; set; }
        /// <summary>Trình tự, tổ đội đã sửa. Trống: tien_do.json có sẵn.</summary>
        public CauHinhTienDo? CauHinhTienDo { get; set; }
        public ChuanBanVe? Chuan { get; set; }
        /// <summary>Song ngữ: thứ tiếng ghi kèm dưới chữ Việt.</summary>
        public Core.SongNgu.NgonNguDich SongNgu { get; set; }
    }

    public sealed class KetQuaThuyetMinh
    {
        public List<string> Tep { get; } = new();
        public List<string> CanhBao { get; } = new();
        /// <summary>null khi không xuất tập kết cấu.</summary>
        public bool? KetCauDat { get; set; }
        public KetQuaTienDo? TienDo { get; set; }
        public Dictionary<PhanThuyetMinh, TaiLieu> TaiLieu { get; } = new();
    }

    /// <summary>Xuất thuyết minh kiến trúc, kết cấu, biện pháp thi công ra Word và PDF từ một phương án; dùng chung cho hộp thoại và lệnh.
    /// Word và PDF của một tập ghi từ cùng một <see cref="TaiLieu"/> nên nội dung giống nhau.</summary>
    public static class XuatThuyetMinh
    {
        /// <summary>Các tệp sẽ ghi với tên gốc và tuỳ chọn này, để hỏi trước khi ghi đè.</summary>
        public static IEnumerable<string> TenTep(string goc, TuyChonThuyetMinh tc) => tc.Phan.Distinct().SelectMany(p =>
            new[] { tc.Word ? ".docx" : null, tc.Pdf ? ".pdf" : null }.Where(d => d != null).Select(d => goc + TmChung.DuoiTep(p) + d))
            .Concat(tc.Phan.Contains(PhanThuyetMinh.KetCau) ? new[] { goc + DuoiMoHinh + ".e2k", goc + DuoiMoHinh + ".json" } : Array.Empty<string>());

        /// <summary>Mô hình tính đi kèm tập kết cấu: .e2k mở bằng ETABS, .json là phương án đã thiết kế để chạy lệnh etabs-run.
        /// Chạy xong, lần xuất thuyết minh sau cùng tên gốc tự đọc kết quả trong thư mục etabs_run bên cạnh.</summary>
        public const string DuoiMoHinh = "_MO-HINH-ETABS";

        /// <summary>Bỏ đuôi .docx, .pdf nếu người dùng gõ kèm; giữ nguyên tên có dấu chấm khác, vd "Nha 60.90".</summary>
        public static string BoDuoi(string ten) => Path.GetExtension(ten).ToLowerInvariant() is ".docx" or ".doc" or ".pdf" ? ten.Substring(0, ten.LastIndexOf('.')) : ten;

        /// <param name="goc">Đường dẫn gốc, không đuôi; mỗi tập thêm phần tên riêng, vd "_THUYET-MINH-KIEN-TRUC.docx".</param>
        public static KetQuaThuyetMinh Xuat(CongTrinh ct, string goc, TuyChonThuyetMinh tc, Action<string>? log = null)
        {
            log ??= _ => { };
            var kq = new KetQuaThuyetMinh();
            var dung = DungMoHinh.Dung(ct);
            if (!dung.ThanhCong) throw new ArgumentException("Dữ liệu nhập có lỗi: " + string.Join("; ", dung.ThongBao.Where(t => t.MucDo == Core.KiemTra.MucDo.Loi).Take(3).Select(t => t.NoiDung)));
            var m = dung.MoHinh!;
            var chuan = tc.Chuan ?? ChuanBanVe.MacDinh();
            var matTien = MatTien.Dung(m, chuan)?.KhoiLuong();

            var mCuoi = m;
            KetQuaThietKeTongHop? tkc = null;
            if (tc.Phan.Contains(PhanThuyetMinh.KetCau))
            {
                log("Đang tính kết cấu…");
                string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_tm_" + Guid.NewGuid().ToString("N") + ".json");
                try
                {
                    DocGhiMoHinh.GhiTep(ct, tam);
                    var tk = ThietKeTongHop.Chay(tam, tc.Ngay, Path.GetFileName(goc) + TmChung.DuoiTep(PhanThuyetMinh.KetCau) + ".pdf", log,
                        new TepEtabsKem(Path.GetFileName(goc) + DuoiMoHinh + ".e2k", DocKetQuaEtabs.DuongDanMacDinh(goc + DuoiMoHinh + ".json")));
                    tkc = tk;
                    kq.TaiLieu[PhanThuyetMinh.KetCau] = tk.ThuyetMinh;
                    kq.KetCauDat = tk.Dat;
                    if (!tk.Dat) kq.CanhBao.Add("Còn cấu kiện không đạt, xem bảng tổng hợp trong thuyết minh kết cấu.");
                    kq.CanhBao.AddRange(tk.DieuChinh);
                    kq.CanhBao.AddRange(tk.CanhBaoKheHo);
                    // Kiến trúc lấy cùng mô hình cuối với bản vẽ kiến trúc (vị trí ray có thể đã được chỉnh khi tính).
                    if (DocGhiMoHinh.DocChuoi(tk.JsonDaThietKe).CongTrinh is { } ct2 && DungMoHinh.Dung(ct2) is { ThanhCong: true } d2) mCuoi = d2.MoHinh!;
                }
                finally { try { File.Delete(tam); } catch (IOException) { } }
            }
            if (tc.Phan.Contains(PhanThuyetMinh.KienTruc))
                kq.TaiLieu[PhanThuyetMinh.KienTruc] = ThuyetMinhKienTruc.Tao(mCuoi, tc.Ngay, matTien);
            if (tc.Phan.Contains(PhanThuyetMinh.ThiCong))
            {
                log("Đang lập tiến độ và biện pháp thi công…");
                var tctd = new TuyChonXuatTienDo { KhoiCong = tc.KhoiCong, CauHinh = tc.CauHinhTienDo ?? CauHinhTienDo.MacDinh() };
                if (tc.LamChuNhat) tctd.CauHinh.LamChuNhat = true;
                if (matTien != null) tctd.MatTien.AddRange(matTien);
                // Có tính kết cấu thì theo mô hình đã thiết kế để hai tập khớp nhau; không thì cùng mô hình với nút Tiến độ và video thi công.
                kq.TienDo = XuatTienDo.Lap(mCuoi, tctd);
                int coc = TmChung.SoCoc(m), cocTinh = TmChung.SoCoc(mCuoi);
                if (coc != cocTinh)
                    kq.CanhBao.Add($"Số cọc tính ra là {cocTinh}, phương án đang nhập là {coc}. Thuyết minh kết cấu và biện pháp thi công đều theo {cocTinh}; xuất lại tiến độ, video từ phương án đã thiết kế để khớp.");
                kq.TaiLieu[PhanThuyetMinh.ThiCong] = ThuyetMinhThiCong.Tao(mCuoi, kq.TienDo, tc.Ngay, sucChiuVatLieuCoc: Structural.Btct.TinhMong.SucChiuVatLieu(mCuoi.KetCau.CocDung));
            }

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(goc))!);
            if (tkc != null)
            {
                string mh = goc + DuoiMoHinh;
                GhiE2k.Ghi(tkc.MoHinhTinh.KhongGian, mh + ".e2k", tc.Ngay);
                File.WriteAllText(mh + ".json", tkc.JsonDaThietKe);
                kq.Tep.Add(mh + ".e2k"); kq.Tep.Add(mh + ".json");
            }
            // Từ điển mới soạn đủ câu cho biện pháp thi công; hai tập kia dịch dở thì khó đọc hơn để nguyên.
            if (tc.SongNgu != Core.SongNgu.NgonNguDich.Khong && tc.Phan.Any(p => p != PhanThuyetMinh.ThiCong))
                kq.CanhBao.Add("Song ngữ: thuyết minh kiến trúc, kết cấu chưa có bản dịch nên chỉ ghi tiếng Việt.");
            foreach (var p in tc.Phan.Distinct())
            {
                var ngonNgu = p == PhanThuyetMinh.ThiCong ? tc.SongNgu : Core.SongNgu.NgonNguDich.Khong;
                using var songNgu = Core.SongNgu.NgonNgu.Dung(ngonNgu);
                var t = kq.TaiLieu[p];
                var thieu = t.MoiChu().SelectMany(s => Core.SongNgu.TuDienDich.MacDinh.ConThieu(s, ngonNgu)).Distinct().ToList();
                if (thieu.Count > 0)
                    kq.CanhBao.Add($"Song ngữ: {thieu.Count} câu chưa có trong từ điển, chỉ ghi tiếng Việt, vd \"{string.Join("\", \"", thieu.Take(3))}\". Thêm vào tệp {Core.SongNgu.TuDienDich.TenTepRieng}."); 
                string ten = goc + TmChung.DuoiTep(p), pdf = ten + ".pdf";
                // Số trang của mục lục Word lấy từ lần dựng PDF, kể cả khi người dùng chỉ lấy Word.
                string pdfGhi = tc.Pdf ? pdf : Path.Combine(Path.GetTempPath(), "nhaxuong_tm_" + Guid.NewGuid().ToString("N") + ".pdf");
                try
                {
                    var trang = GhiPdfThuyetMinh.Ghi(t, pdfGhi, chuan);
                    if (tc.Word) { GhiDocx.Ghi(t, ten + ".docx", trang); kq.Tep.Add(ten + ".docx"); }
                    if (tc.Pdf) kq.Tep.Add(pdf);
                }
                finally { if (!tc.Pdf) try { File.Delete(pdfGhi); } catch (IOException) { } }
                log("Đã ghi " + Path.GetFileName(ten) + (tc.Word && tc.Pdf ? ".docx, .pdf" : tc.Word ? ".docx" : ".pdf"));
            }
            return kq;
        }
    }
}
