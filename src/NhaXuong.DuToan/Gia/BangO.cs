using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using ExcelDataReader;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Vùng ô gộp (merge) trong trang tính, chỉ số từ 0.</summary>
    public readonly struct VungGop
    {
        public VungGop(int dongDau, int cotDau, int dongCuoi, int cotCuoi) { DongDau = dongDau; CotDau = cotDau; DongCuoi = dongCuoi; CotCuoi = cotCuoi; }
        public int DongDau { get; }
        public int CotDau { get; }
        public int DongCuoi { get; }
        public int CotCuoi { get; }
    }

    /// <summary>Một bảng ô thô (một trang tính Excel, hoặc một trang PDF đã chuyển thành bảng).</summary>
    public sealed class BangO
    {
        public string Ten { get; set; } = "";
        public List<object?[]> Dong { get; } = new List<object?[]>();
        public List<VungGop> Gop { get; } = new List<VungGop>();
        /// <summary>Số dòng thật trong tệp gốc của mỗi dòng bảng (1-based) để ghi nguồn; null thì dùng chỉ số + 1.</summary>
        public List<int>? SoDongGoc { get; set; }

        public int SoCot => Dong.Count == 0 ? 0 : Dong.Max(d => d.Length);
        public object? O(int r, int c) => r < Dong.Count && c < Dong[r].Length ? Dong[r][c] : null;
        public string Chu(int r, int c) => VanBan.GonO(O(r, c));
        public int DongGoc(int r) => SoDongGoc != null && r < SoDongGoc.Count ? SoDongGoc[r] : r + 1;

        /// <summary>Giá trị ô, nếu ô nằm trong vùng gộp thì lấy giá trị ô đầu vùng.</summary>
        public object? OGop(int r, int c)
        {
            var v = O(r, c);
            if (v != null && VanBan.GonO(v).Length > 0) return v;
            foreach (var g in Gop)
                if (r >= g.DongDau && r <= g.DongCuoi && c >= g.CotDau && c <= g.CotCuoi) return O(g.DongDau, g.CotDau);
            return v;
        }
    }

    /// <summary>Đọc tệp Excel (.xlsx, .xls), CSV hoặc PDF thành các bảng ô thô.</summary>
    public static class DocBang
    {
        static DocBang() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); }

        public static List<BangO> DocTep(string duongDan)
        {
            var duoi = Path.GetExtension(duongDan).ToLowerInvariant();
            return duoi switch
            {
                ".xlsx" or ".xlsm" or ".xls" => DocExcel(duongDan),
                ".csv" => new List<BangO> { DocCsv(duongDan) },
                ".pdf" => DocBangPdf.Doc(duongDan),
                _ => throw new NotSupportedException($"Chưa hỗ trợ định dạng '{duoi}'. Hãy dùng .xlsx, .xls, .csv hoặc .pdf."),
            };
        }

        public static List<BangO> DocExcel(string duongDan)
        {
            var kq = new List<BangO>();
            using var fs = File.Open(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var r = ExcelReaderFactory.CreateReader(fs);
            do
            {
                var b = new BangO { Ten = r.Name ?? $"Sheet{kq.Count + 1}" };
                while (r.Read())
                {
                    var d = new object?[r.FieldCount];
                    for (int i = 0; i < r.FieldCount; i++) d[i] = r.GetValue(i);
                    b.Dong.Add(d);
                }
                if (r.MergeCells != null)
                    foreach (var g in r.MergeCells) b.Gop.Add(new VungGop(g.FromRow, g.FromColumn, g.ToRow, g.ToColumn));
                kq.Add(b);
            } while (r.NextResult());
            return kq;
        }

        public static BangO DocCsv(string duongDan)
        {
            var b = new BangO { Ten = Path.GetFileNameWithoutExtension(duongDan) };
            foreach (var dong in DocDongCsv(File.ReadAllText(duongDan, Encoding.UTF8)))
                b.Dong.Add(dong.Cast<object?>().ToArray());
            return b;
        }

        /// <summary>Tách CSV theo RFC 4180 (dấu phẩy hoặc chấm phẩy, tự nhận theo dòng đầu), hỗ trợ ngoặc kép và xuống dòng trong ô.</summary>
        public static List<string[]> DocDongCsv(string noiDung)
        {
            if (noiDung.Length > 0 && noiDung[0] == '﻿') noiDung = noiDung.Substring(1);
            var dongDau = noiDung.Split('\n')[0];
            char tach = dongDau.Count(c => c == ';') > dongDau.Count(c => c == ',') ? ';' : ',';
            var kq = new List<string[]>();
            var o = new StringBuilder();
            var dong = new List<string>();
            bool trongNgoac = false;
            for (int i = 0; i < noiDung.Length; i++)
            {
                char c = noiDung[i];
                if (trongNgoac)
                {
                    if (c == '"' && i + 1 < noiDung.Length && noiDung[i + 1] == '"') { o.Append('"'); i++; }
                    else if (c == '"') trongNgoac = false;
                    else o.Append(c);
                }
                else if (c == '"') trongNgoac = true;
                else if (c == tach) { dong.Add(o.ToString()); o.Clear(); }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < noiDung.Length && noiDung[i + 1] == '\n') i++;
                    dong.Add(o.ToString()); o.Clear();
                    kq.Add(dong.ToArray()); dong.Clear();
                }
                else o.Append(c);
            }
            if (o.Length > 0 || dong.Count > 0) { dong.Add(o.ToString()); kq.Add(dong.ToArray()); }
            return kq;
        }
    }
}
