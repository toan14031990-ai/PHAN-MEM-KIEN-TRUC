using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.SketchUp
{
    /// <summary>Xuất trọn bộ tệp SketchUp (.rb, .bat, .dae) và mở SketchUp để dựng. Dùng chung cho dòng lệnh và hộp thoại.</summary>
    public static class XuatSketchUp
    {
        /// <summary>Ghi <paramref name="goc"/>.dae, .rb, .bat; tên tệp phải là chữ không dấu (xem <see cref="TenTep"/>).</summary>
        public static CanhSketchUp Ghi(MoHinhDaDung m, ChuanBanVe chuan, string goc, PhoiMau? mau = null, bool canhQuan = true)
        {
            string ten = Path.GetFileName(goc), bat = GhiRuby.GhiBat(ten);
            var canh = DungCanh.Dung(m, chuan, mau, canhQuan);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(goc))!);
            var utf8 = new UTF8Encoding(false);
            File.WriteAllText(goc + ".dae", GhiDae.Ghi(canh), utf8);
            File.WriteAllText(goc + ".rb", GhiRuby.Ghi(canh, ten), utf8);
            File.WriteAllText(goc + ".bat", bat, Encoding.ASCII);
            return canh;
        }

        /// <summary>Đổi tên bất kỳ thành tên tệp dùng được trong .bat: bỏ dấu tiếng Việt, ký tự lạ thành "_".</summary>
        public static string TenTep(string ten)
        {
            var sb = new StringBuilder();
            foreach (char ch in ten.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(ch < 128 && char.IsLetterOrDigit(ch) || ch is '-' or '_' or '.' or ' ' ? ch : '_');
            }
            string kq = sb.ToString().Trim(' ', '.');
            return kq.Trim('_').Length == 0 ? "nha_xuong" : kq;
        }

        /// <summary>SketchUp mới nhất trong thư mục Program Files, null nếu máy chưa cài.</summary>
        public static string? TimSketchUp(string? programFiles = null)
        {
            programFiles ??= Environment.GetEnvironmentVariable("ProgramW6432") ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string goc = Path.Combine(programFiles, "SketchUp");
            if (string.IsNullOrEmpty(programFiles) || !Directory.Exists(goc)) return null;
            return Directory.GetDirectories(goc, "SketchUp 20*").OrderByDescending(d => Path.GetFileName(d), StringComparer.Ordinal)
                .SelectMany(d => new[] { Path.Combine(d, "SketchUp", "SketchUp.exe"), Path.Combine(d, "SketchUp.exe") }).FirstOrDefault(File.Exists);
        }

        /// <summary>Mở SketchUp dựng mô hình từ <paramref name="goc"/>.rb rồi lưu .skp cạnh đó; ghiDe: thay tệp .skp cũ.</summary>
        public static void Mo(string sketchUp, string goc, bool ghiDe)
        {
            var p = new ProcessStartInfo(sketchUp, $"-RubyStartup \"{Path.GetFullPath(goc)}.rb\"") { UseShellExecute = false };
            p.EnvironmentVariables["NHAXUONG_LUU"] = ghiDe ? "GHI_DE" : "1";
            Process.Start(p)?.Dispose();
        }
    }
}
