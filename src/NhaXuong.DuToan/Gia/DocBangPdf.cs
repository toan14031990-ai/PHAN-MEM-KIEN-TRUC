using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>
    /// Chuyển bảng trong PDF có lớp chữ thành bảng ô: gom chữ thành dòng theo cao độ, tách ô theo khoảng trống,
    /// lấy dòng tiêu đề (có "Tên" và "Đơn vị") làm mốc cột rồi gán từng ô vào cột chồng lấn nhiều nhất.
    /// PDF dạng ảnh scan (không có lớp chữ) báo lỗi để người dùng OCR hoặc xin bản Excel.
    /// </summary>
    public static class DocBangPdf
    {
        private sealed class O
        {
            public string Chu = "";
            public double X0, X1;
            public double Giua => (X0 + X1) / 2;
        }

        private sealed class DongChu
        {
            public List<O> Ocon = new List<O>();
            public double Tren, Duoi;
        }

        private sealed class Cot
        {
            public string Nhan = "";
            public double X0, X1;
            public bool LaStt;
        }

        public static List<BangO> Doc(string duongDan)
        {
            var kq = new List<BangO>();
            int soTrangKhongChu = 0;
            List<Cot>? cot = null;
            using var pdf = PdfDocument.Open(duongDan);
            foreach (var trang in pdf.GetPages())
            {
                var tu = trang.GetWords().Where(w => !string.IsNullOrWhiteSpace(w.Text)).ToList();
                if (tu.Count == 0) { soTrangKhongChu++; continue; }
                var dong = GomDong(tu);
                var bang = new BangO { Ten = $"trang {trang.Number}", SoDongGoc = new List<int>() };

                int batDau = 0;
                int iTieuDe = dong.FindIndex(LaDongTieuDe);
                if (iTieuDe >= 0)
                {
                    cot = DungCot(dong, iTieuDe, out batDau);
                    // Giữ các dòng trên tiêu đề (tên văn bản, kỳ công bố) dưới dạng một ô để nhận diện kỳ và ghi chú thuế.
                    for (int i = 0; i < iTieuDe; i++) { bang.Dong.Add(new object?[] { string.Join(" ", dong[i].Ocon.Select(o => o.Chu)) }); bang.SoDongGoc.Add(i + 1); }
                }
                if (cot == null) continue; // chưa gặp tiêu đề bảng ở trang nào
                bang.Dong.Add(cot.Select(c => (object?)c.Nhan).ToArray());
                bang.SoDongGoc.Add(Math.Max(1, iTieuDe + 1));

                object?[]? truoc = null;
                double duoiTruoc = 0, caoTruoc = 0;
                for (int i = batDau; i < dong.Count; i++)
                {
                    var d = dong[i];
                    var o = new string?[cot.Count];
                    foreach (var c in d.Ocon)
                    {
                        int k = GanCot(cot, c);
                        o[k] = o[k] == null ? c.Chu : o[k] + " " + c.Chu;
                    }
                    double cao = d.Tren - d.Duoi;
                    bool coSo = o.Any(x => x != null && VanBan.DocSo(x) != null);
                    bool coStt = cot.Select((c, k) => c.LaStt && o[k] != null).Any(x => x);
                    // Dòng chữ ngắt dòng của tên/quy cách: không số, không STT, sát ngay dưới một dòng có giá.
                    if (truoc != null && !coSo && !coStt && duoiTruoc - d.Tren < 0.8 * Math.Max(cao, caoTruoc)
                        && truoc.Any(x => x != null && VanBan.DocSo(x) != null))
                    {
                        for (int k = 0; k < o.Length; k++) if (o[k] != null) truoc[k] = truoc[k] == null ? o[k] : truoc[k] + " " + o[k];
                        duoiTruoc = d.Duoi;
                        continue;
                    }
                    truoc = o.Cast<object?>().ToArray();
                    bang.Dong.Add(truoc);
                    bang.SoDongGoc.Add(i + 1);
                    duoiTruoc = d.Duoi; caoTruoc = cao;
                }
                kq.Add(bang);
            }
            if (kq.Count == 0)
                throw new InvalidOperationException(soTrangKhongChu > 0
                    ? "Tệp PDF không có lớp chữ (bản scan/ảnh). Hãy xin bản Excel của Sở Xây dựng hoặc chạy OCR (ví dụ ocrmypdf) rồi nhập lại."
                    : "Không tìm thấy bảng giá trong PDF (không có dòng tiêu đề chứa 'Tên' và 'Đơn vị').");
            return kq;
        }

        private static List<DongChu> GomDong(List<Word> tu)
        {
            double caoTb = Median(tu.Select(w => w.BoundingBox.Height));
            var kq = new List<DongChu>();
            foreach (var w in tu.OrderByDescending(w => w.BoundingBox.Centroid.Y).ThenBy(w => w.BoundingBox.Left))
            {
                double y = w.BoundingBox.Centroid.Y;
                var d = kq.LastOrDefault();
                if (d == null || Math.Abs((d.Tren + d.Duoi) / 2 - y) > 0.5 * caoTb)
                {
                    d = new DongChu { Tren = w.BoundingBox.Top, Duoi = w.BoundingBox.Bottom };
                    kq.Add(d);
                }
                d.Tren = Math.Max(d.Tren, w.BoundingBox.Top); d.Duoi = Math.Min(d.Duoi, w.BoundingBox.Bottom);
                d.Ocon.Add(new O { Chu = w.Text, X0 = w.BoundingBox.Left, X1 = w.BoundingBox.Right });
            }
            // Gộp các từ sát nhau thành ô; khoảng trống lớn hơn ~0,9 chiều cao chữ là ranh giới ô.
            foreach (var d in kq)
            {
                var tuDong = d.Ocon.OrderBy(o => o.X0).ToList();
                var oMoi = new List<O>();
                foreach (var t in tuDong)
                {
                    var cuoi = oMoi.LastOrDefault();
                    if (cuoi != null && t.X0 - cuoi.X1 < 0.9 * caoTb) { cuoi.Chu += " " + t.Chu; cuoi.X1 = Math.Max(cuoi.X1, t.X1); }
                    else oMoi.Add(new O { Chu = t.Chu, X0 = t.X0, X1 = t.X1 });
                }
                d.Ocon = oMoi;
            }
            return kq;
        }

        private static bool LaDongTieuDe(DongChu d)
        {
            var t = VanBan.ChuanHoa(string.Join(" | ", d.Ocon.Select(o => o.Chu)));
            return (t.Contains("ten") || t.Contains("danh muc")) && (t.Contains("don vi") || t.Contains("dvt"));
        }

        private static readonly Regex RxSoCot = new Regex(@"^\(?\d{1,2}\)?$|^\(?\d{1,2}\)?\s*=.*$");

        private static List<Cot> DungCot(List<DongChu> dong, int iTieuDe, out int batDau)
        {
            var cot = dong[iTieuDe].Ocon.Select(o => new Cot { Nhan = o.Chu, X0 = o.X0, X1 = o.X1 }).ToList();
            batDau = iTieuDe + 1;
            // Tối đa 3 dòng tiêu đề con ngay bên dưới (ví dụ "Giá" chia thành từng khu vực, "chưa VAT").
            for (int i = iTieuDe + 1; i < Math.Min(dong.Count, iTieuDe + 4); i++)
            {
                var d = dong[i];
                if (d.Ocon.All(o => RxSoCot.IsMatch(o.Chu.Trim()))) { batDau = i + 1; break; } // dòng đánh số cột (1) (2) (3)
                if (d.Ocon.Any(o => VanBan.DocSo(o.Chu) is double v && v >= 100)) break;          // đã vào dữ liệu
                var tach = new List<(Cot Cha, List<O> Con)>();
                foreach (var c in cot)
                {
                    var con = d.Ocon.Where(o => ChongLan(c.X0, c.X1, o.X0, o.X1) > 0).ToList();
                    if (con.Count >= 2) tach.Add((c, con));
                    else if (con.Count == 1) c.Nhan += " " + con[0].Chu;
                }
                foreach (var (cha, con) in tach)
                {
                    int k = cot.IndexOf(cha);
                    cot.RemoveAt(k);
                    cot.InsertRange(k, con.Select(o => new Cot { Nhan = cha.Nhan + " " + o.Chu, X0 = o.X0, X1 = o.X1 }));
                }
                foreach (var o in d.Ocon.Where(o => cot.All(c => ChongLan(c.X0, c.X1, o.X0, o.X1) <= 0)))
                    cot.Add(new Cot { Nhan = o.Chu, X0 = o.X0, X1 = o.X1 });
                cot = cot.OrderBy(c => c.X0).ToList();
                batDau = i + 1;
            }
            foreach (var c in cot) c.LaStt = Regex.IsMatch(VanBan.ChuanHoa(c.Nhan), @"^(stt|tt|so tt)\b");
            // Nới biên cột đến giữa khoảng trống với cột bên cạnh để chữ dài trong dữ liệu vẫn rơi đúng cột.
            for (int i = 0; i + 1 < cot.Count; i++)
            {
                double giua = (cot[i].X1 + cot[i + 1].X0) / 2;
                if (giua > cot[i].X1) { cot[i].X1 = giua; cot[i + 1].X0 = Math.Min(cot[i + 1].X0, giua); }
            }
            return cot;
        }

        private static int GanCot(List<Cot> cot, O o)
        {
            int tot = 0; double max = double.MinValue;
            for (int k = 0; k < cot.Count; k++)
            {
                double cl = ChongLan(cot[k].X0, cot[k].X1, o.X0, o.X1);
                double diem = cl > 0 ? cl : -Math.Abs((cot[k].X0 + cot[k].X1) / 2 - o.Giua);
                if (diem > max) { max = diem; tot = k; }
            }
            return tot;
        }

        private static double ChongLan(double a0, double a1, double b0, double b1) => Math.Min(a1, b1) - Math.Max(a0, b0);

        private static double Median(IEnumerable<double> v)
        {
            var a = v.OrderBy(x => x).ToList();
            return a.Count == 0 ? 10 : a[a.Count / 2];
        }
    }
}
