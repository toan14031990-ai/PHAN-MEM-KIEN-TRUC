using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using CapPhep.TepTin;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Chuyển bộ hồ sơ Word sang PDF bằng Microsoft Word có sẵn trên máy (giữ đúng trình bày);
    /// máy không có Word thì dùng LibreOffice nếu đã cài. Sau đó gộp tất cả thành một tệp PDF.
    /// </summary>
    internal static class ChuyenPdf
    {
        public sealed class KetQua
        {
            public string ThuMuc = "";
            public List<string> Tep = new List<string>();
            public string? TepGop;
            public string CongCu = "";
            public List<string> Loi = new List<string>();
        }

        public static KetQua Chuyen(IList<VanBanHoSo> ds, string thuMucBo, string tenGop)
        {
            var kq = new KetQua { ThuMuc = Path.Combine(thuMucBo, "PDF") };
            Directory.CreateDirectory(kq.ThuMuc);
            var tep = ds.Where(v => File.Exists(v.DuongDan)).Select(v => v.DuongDan).ToList();
            if (!BangWord(tep, kq) && !BangLibreOffice(tep, kq))
                throw new InvalidOperationException("Máy chưa có Microsoft Word hoặc LibreOffice để chuyển sang PDF. Cài một trong hai rồi bấm lại.");
            if (kq.Tep.Count > 0)
            {
                kq.TepGop = Path.Combine(kq.ThuMuc, "00 TOÀN BỘ - " + tenGop + ".pdf");
                try { GopPdf.Gop(kq.Tep, kq.TepGop); }
                catch (Exception ex) { kq.Loi.Add("Không gộp được: " + ex.Message); kq.TepGop = null; }
            }
            return kq;
        }

        private static string Pdf(KetQua kq, string docx) => Path.Combine(kq.ThuMuc, Path.GetFileNameWithoutExtension(docx) + ".pdf");

        private static bool BangWord(List<string> tep, KetQua kq)
        {
            var kieu = Type.GetTypeFromProgID("Word.Application");
            if (kieu == null) return false;
            dynamic? word = null;
            try
            {
                word = Activator.CreateInstance(kieu);
                if (word == null) return false;
                word.Visible = false;
                word.DisplayAlerts = 0;
                foreach (var f in tep)
                {
                    dynamic? doc = null;
                    try
                    {
                        doc = word.Documents.Open(f, false, true, false);
                        var ra = Pdf(kq, f);
                        doc.ExportAsFixedFormat(ra, 17);   // 17 = wdExportFormatPDF
                        kq.Tep.Add(ra);
                    }
                    catch (Exception ex) { kq.Loi.Add(Path.GetFileName(f) + ": " + ex.Message); }
                    finally
                    {
                        if (doc != null) { try { doc.Close(0); } catch { } Marshal.FinalReleaseComObject(doc); }
                    }
                }
                kq.CongCu = "Microsoft Word";
                return true;
            }
            catch (Exception) { return kq.Tep.Count > 0; }
            finally
            {
                if (word != null) { try { word.Quit(0); } catch { } Marshal.FinalReleaseComObject(word); }
            }
        }

        private static bool BangLibreOffice(List<string> tep, KetQua kq)
        {
            var soffice = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            }.Where(p => p != "").Select(p => Path.Combine(p, "LibreOffice", "program", "soffice.exe")).FirstOrDefault(File.Exists);
            if (soffice == null) return false;
            foreach (var f in tep)
            {
                var psi = new ProcessStartInfo(soffice) { UseShellExecute = false, CreateNoWindow = true };
                foreach (var a in new[] { "--headless", "--convert-to", "pdf", "--outdir", kq.ThuMuc, f }) psi.ArgumentList.Add(a);
                using var p = Process.Start(psi);
                if (p == null || !p.WaitForExit(120000)) { kq.Loi.Add(Path.GetFileName(f) + ": quá thời gian"); continue; }
                var ra = Pdf(kq, f);
                if (File.Exists(ra)) kq.Tep.Add(ra); else kq.Loi.Add(Path.GetFileName(f) + ": không chuyển được");
            }
            kq.CongCu = "LibreOffice";
            return true;
        }
    }
}
