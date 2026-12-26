using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.UngDung.DiaChat
{
    /// <summary>Chỉ tiêu đọc được của một lớp đất.</summary>
    public enum ChiTieu { Day, DayLop, N, Gamma, HeSoRong, DoSet, LucDinh, GocMaSat, E0, R0 }

    /// <summary>Một số đọc từ báo cáo, kèm câu gốc để người dùng đối chiếu.</summary>
    public sealed class SoDoc
    {
        public double GiaTri { get; set; }
        public int Trang { get; set; }
        public string CauGoc { get; set; } = "";
        /// <summary>Phần mềm phải suy đoán (đơn vị, trung bình, cộng dồn): cần người dùng xem lại.</summary>
        public string? CanXem { get; set; }
    }

    public sealed class LopDoc
    {
        public string Ma { get; set; } = "";
        public string MoTa { get; set; } = "";
        public int Trang { get; set; }
        public LoaiDat? Loai { get; set; }
        public Dictionary<ChiTieu, SoDoc> So { get; } = new();
        internal int ThuTu { get; set; }
    }

    public sealed class KetQuaDocBaoCao
    {
        public DiaChatKhaiBao DiaChat { get; set; } = new();
        /// <summary>Cùng thứ tự với <see cref="DiaChatKhaiBao.Lop"/>.</summary>
        public List<LopDoc> Lop { get; } = new();
        public List<string> CanhBao { get; } = new();
        public VanBanBaoCao VanBan { get; set; } = new();
        /// <summary>Tệp chỉ có ảnh quét, không có chữ.</summary>
        public bool LaAnhQuet { get; set; }
    }

    /// <summary>
    /// Đọc báo cáo khảo sát địa chất: các lớp đất, bề dày, SPT, chỉ tiêu cơ lý. Mỗi đơn vị trình bày một kiểu nên chỉ nhận số khi nhận ra
    /// tên chỉ tiêu và đơn vị; không chắc thì để trống và ghi vào cảnh báo, không tự điền.
    /// </summary>
    public static class DocBaoCaoDiaChat
    {
        private const string MaLop = @"(?:tk\s?\d{1,2}|kq|\d{1,2}\s?[a-h]?\d?)";
        private static readonly Regex TieuDeLop = new(@"^\s*(?:[-+*•–]\s*|\d+(?:\.\d+)*[.)]\s*|[a-h][.)]\s*)?(?:lop(?:\s+dat)?|thau kinh)\s*(?:so|thu)?\s*:?\s*(?<ma>" + MaLop + @")(?![\d,])\s*(?<sau>[:.,;(\-–]|$|\s)", RegexOptions.Compiled);
        private static readonly Regex OLop = new(@"^(?:lop|layer)\s*(?:so)?\s*:?\s*(?<ma>" + MaLop + @")\b(?![.,]\d)", RegexOptions.Compiled);
        private static readonly Regex OMa = new(@"^" + MaLop + "$", RegexOptions.Compiled);
        private static readonly Regex OHoKhoan = new(@"^(?:ho khoan\s*)?(?:hk|lk|bh|h|k)\s?[-.]?\s?\d{1,3}\b", RegexOptions.Compiled);
        private const string So = @"[-−]?\d+(?:[.,]\d+)?";
        private static readonly Regex SoRieng = new(@"^\s*(?:±\s*)?(?<so>" + So + @")\s*(?:%|m|bua)?\s*$", RegexOptions.Compiled);
        private static readonly Regex Goc = new(@"(?<do>\d{1,2})\s*(?:°|º|˚|⁰|o(?=\s*\d)|do(?=\s*\d))\s*(?:(?<phut>\d{1,2})\s*(?:'|’|′|´|`|phut)?)?", RegexOptions.Compiled);

        public static KetQuaDocBaoCao DocTep(string tep) => PhanTich(DocVanBan.Doc(tep), Path.GetFileName(tep));

        public static KetQuaDocBaoCao PhanTich(VanBanBaoCao vb, string tenTep)
        {
            var kq = new KetQuaDocBaoCao { VanBan = vb };
            kq.DiaChat.Nguon = "báo cáo khảo sát \"" + tenTep + "\"";
            if (vb.SoTrang > 0 && vb.TrangAnh.Count == vb.SoTrang || vb.Dong.Count == 0)
            {
                kq.LaAnhQuet = vb.SoTrang > 0;
                kq.CanhBao.Add(kq.LaAnhQuet ? "Tệp PDF này là ảnh quét, không có chữ để đọc. Hãy xin đơn vị khảo sát tệp Word hoặc PDF xuất từ Word, hoặc nhập tay các lớp đất vào bảng." : "Tệp không có chữ.");
                return kq;
            }
            if (vb.TrangAnh.Count > 0) kq.CanhBao.Add($"{vb.TrangAnh.Count}/{vb.SoTrang} trang là ảnh, phần mềm không đọc được: trang {GonTrang(vb.TrangAnh)}.");

            var lop = new Dictionary<string, LopDoc>();
            LopDoc Lay(string ma)
            {
                ma = Regex.Replace(ma, @"\s", "").ToUpperInvariant();
                if (!lop.TryGetValue(ma, out var l)) lop[ma] = l = new LopDoc { Ma = ma, ThuTu = lop.Count };
                return l;
            }
            var bo = new HashSet<int>(); // dòng đã đọc theo bảng
            DocBang(vb.Dong, Lay, bo, kq);
            DocMoTaLop(vb.Dong, Lay, ma => lop.ContainsKey(Regex.Replace(ma, @"\s", "").ToUpperInvariant()), bo, kq);
            XepLop(lop.Values.ToList(), kq);
            DocNuocNgam(vb.Dong, kq);
            if (kq.Lop.Count == 0) kq.CanhBao.Add("Không tìm thấy phần mô tả các lớp đất. Hãy xem chữ gốc của báo cáo và nhập tay vào bảng.");
            return kq;
        }

        private static string GonTrang(List<int> t) => t.Count <= 12 ? string.Join(", ", t) : string.Join(", ", t.Take(12)) + "…";

        // ---------------- Nhận tên chỉ tiêu ----------------

        /// <summary>Nhận chỉ tiêu theo tên tiếng Việt (đã bỏ dấu) hoặc ký hiệu đứng riêng.</summary>
        internal static ChiTieu? NhanChiTieu(string k)
        {
            k = " " + k.Replace("đ", "d") + " ";
            bool C(string p) => Regex.IsMatch(k, p);
            if (C(@"ba truc|\buu\b|\bcu\b|\bcd\b|khong thoat nuoc|goc nghi|he so nen|ap luc tien co ket|do rong\b|bao hoa|gioi han|do am|ty trong|khoi luong rieng(?! tu nhien)")) return null;
            if (C(@"goc (?:noi )?ma sat|goc ma sat|\bφ|\bϕ|\bphi\b")) return ChiTieu.GocMaSat;
            if (C(@"luc dinh")) return ChiTieu.LucDinh;
            if (C(@"he so rong") && !C(@"lon nhat|nho nhat|max|min")) return ChiTieu.HeSoRong;
            if (C(@"do set|chi so set|chi so chay|do chay")) return ChiTieu.DoSet;
            if (C(@"mo ?dun")) return ChiTieu.E0;
            if (C(@"suc chiu tai|ap luc tinh toan|cuong do (?:chiu tai )?(?:tinh toan )?quy u?oc|\br ?0\b|\br ?o\b")) return ChiTieu.R0;
            if (C(@"(?:dung trong|(?:khoi|trong) lu?ong (?:the tich|don vi|rieng)|dung trong)") && !C(@"\bkho\b|day noi|\bhat\b")) return ChiTieu.Gamma;
            if (C(@"\bspt\b|\bn ?30\b|so bua|xuyen tieu chuan|gia tri n\b|chi so n\b")) return ChiTieu.N;
            if (C(@"(?:do sau|cao do) day(?: lop)?|day lop")) return C("cao do") ? null : ChiTieu.DayLop;
            if (C(@"(?:be|chieu|do) day")) return ChiTieu.Day;
            return null;
        }

        /// <summary>Ký hiệu đứng riêng một ô: γ, e, B, IL, c, φ, E0, R0, N.</summary>
        internal static ChiTieu? NhanKyHieu(string oGoc)
        {
            string s = Regex.Replace(oGoc, @"[\s,().]", "");
            s = Regex.Replace(s, @"(?:kg/cm2|kg/cm²|kpa|mpa|kn/m[23²³]|t/m[23²³]|g/cm[3³]|do|m|%)$", "", RegexOptions.IgnoreCase);
            return s switch
            {
                "γ" or "γw" or "γtn" or "γo" or "γ0" or "gw" or "γII" => ChiTieu.Gamma, "e" or "e0" or "eo" or "ε" or "ε0" or "εo" => ChiTieu.HeSoRong, "B" or "IL" or "Il" or "Is" or "LI" => ChiTieu.DoSet,
                "c" or "C" or "cII" or "CII" => ChiTieu.LucDinh, "φ" or "ϕ" or "φII" or "Φ" or "j" => ChiTieu.GocMaSat, "E0" or "Eo" or "E" => ChiTieu.E0, "R0" or "Ro" or "Rtc" => ChiTieu.R0, "N" or "N30" or "SPT" => ChiTieu.N,
                _ => null,
            };
        }

        private static ChiTieu? NhanO(string chu) => NhanChiTieu(PhongChuCu.BoDau(chu)) ?? NhanKyHieu(chu);

        // ---------------- Đơn vị ----------------

        private enum DonVi { Khong, KgCm2, TM2, KPa, MPa, GCm3, KnM3 }

        private static DonVi NhanDonVi(string k)
        {
            k = Regex.Replace(k.ToLowerInvariant(), @"\s", "").Replace("²", "2").Replace("³", "3");
            if (Regex.IsMatch(k, @"(?:g|t)/cm3|t/m3|tan/m3|g/cm³")) return DonVi.GCm3;
            if (k.Contains("kn/m3")) return DonVi.KnM3;
            if (Regex.IsMatch(k, @"k[g]f?/cm|dan/cm")) return DonVi.KgCm2;
            if (k.Contains("mpa") || k.Contains("mn/m2")) return DonVi.MPa;
            if (k.Contains("kpa") || k.Contains("kn/m2")) return DonVi.KPa;
            if (Regex.IsMatch(k, @"(?<![a-z])(?:t|tan)/m2")) return DonVi.TM2;
            return DonVi.Khong;
        }

        /// <summary>Đổi về đơn vị của mô hình. Không ghi đơn vị thì chỉ đoán khi độ lớn không thể nhầm.</summary>
        private static SoDoc? DoiDonVi(ChiTieu c, double v, DonVi dv, out string? viSaoBo)
        {
            viSaoBo = null; string? xem = null;
            switch (c)
            {
                case ChiTieu.Gamma:
                    if (dv is DonVi.GCm3) v *= 9.81;
                    else if (dv != DonVi.KnM3)
                    {
                        if (v is > 1 and < 2.8) { v *= 9.81; xem = "báo cáo không ghi đơn vị, hiểu là g/cm³"; }
                        else if (v is >= 11 and <= 27) xem = "báo cáo không ghi đơn vị, hiểu là kN/m³";
                        else { viSaoBo = "không rõ đơn vị"; return null; }
                    }
                    v = Math.Round(v, 2);
                    break;
                case ChiTieu.LucDinh: case ChiTieu.R0: case ChiTieu.E0:
                    if (dv == DonVi.KgCm2) v *= 98.0665; else if (dv == DonVi.TM2) v *= 9.80665; else if (dv == DonVi.MPa) v *= 1000;
                    else if (dv != DonVi.KPa)
                    {
                        if (c == ChiTieu.LucDinh && v is > 0 and < 1.5) { v *= 98.0665; xem = "báo cáo không ghi đơn vị, hiểu là kG/cm²"; }
                        else if (c == ChiTieu.R0 && v is > 0.2 and < 8) { v *= 98.0665; xem = "báo cáo không ghi đơn vị, hiểu là kG/cm²"; }
                        else { viSaoBo = "không rõ đơn vị"; return null; }
                    }
                    v = c == ChiTieu.E0 ? Math.Round(v / 1000, 2) : Math.Round(v, 1);
                    break;
            }
            var (a, b) = c switch
            {
                ChiTieu.Gamma => (10.0, 27.0), ChiTieu.HeSoRong => (0.2, 5.0), ChiTieu.DoSet => (-2.0, 4.0), ChiTieu.LucDinh => (0.0, 300.0), ChiTieu.GocMaSat => (0.0, 50.0),
                ChiTieu.E0 => (0.1, 500.0), ChiTieu.R0 => (5.0, 5000.0), ChiTieu.N => (0.0, 200.0), _ => (0.01, 200.0),
            };
            if (v < a || v > b) { viSaoBo = $"giá trị {S(v)} ngoài khoảng hợp lý"; return null; }
            return new SoDoc { GiaTri = v, CanXem = xem };
        }

        private static string S(double v) => v.ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',');
        private static double D(string s) => double.Parse(s.Replace('−', '-').Replace(',', '.'), CultureInfo.InvariantCulture);

        /// <summary>Đọc số trong một ô: số thường, hoặc góc độ phút khi là góc ma sát.</summary>
        private static double? DocSo(string o, ChiTieu c)
        {
            string k = PhongChuCu.BoDau(o).Trim();
            if (c == ChiTieu.GocMaSat && Goc.Match(k) is { Success: true } g && g.Index <= 1)
            {
                double p = g.Groups["phut"].Success ? D(g.Groups["phut"].Value) : 0;
                return p < 60 ? D(g.Groups["do"].Value) + Math.Round(p / 60, 2) : null;
            }
            var m = SoRieng.Match(k);
            return m.Success ? D(m.Groups["so"].Value) : null;
        }

        private static void Ghi(LopDoc l, ChiTieu c, double v, DonVi dv, DongChu d, KetQuaDocBaoCao kq, string? xem = null, bool nhuong = false)
        {
            var s = DoiDonVi(c, v, dv, out var bo);
            if (s == null) { kq.CanhBao.Add($"Lớp {l.Ma}, {Ten(c)} = {S(v)}: {bo}, để trống{Tr(d)}."); return; }
            s.Trang = d.Trang; s.CauGoc = d.Chu.Length > 220 ? d.Chu.Substring(0, 220) + "…" : d.Chu; s.CanXem = xem ?? s.CanXem;
            if (l.So.TryGetValue(c, out var cu))
            {
                if (Math.Abs(cu.GiaTri - s.GiaTri) <= 0.03 * Math.Max(Math.Abs(cu.GiaTri), 0.1)) { if (cu.CanXem != null && s.CanXem == null) l.So[c] = s; return; }
                if (!nhuong && cu.CanXem == null)
                    cu.CanXem = $"báo cáo có hai số khác nhau: {S(cu.GiaTri)} và {S(s.GiaTri)}{Tr(d)}; đang lấy số đầu";
                return;
            }
            l.So[c] = s;
        }

        private static string Tr(DongChu d) => d.Trang > 0 ? $" (trang {d.Trang})" : "";

        public static string Ten(ChiTieu c) => c switch
        {
            ChiTieu.Day => "bề dày", ChiTieu.DayLop => "độ sâu đáy lớp", ChiTieu.N => "N (SPT)", ChiTieu.Gamma => "trọng lượng riêng", ChiTieu.HeSoRong => "hệ số rỗng", ChiTieu.DoSet => "độ sệt",
            ChiTieu.LucDinh => "lực dính c", ChiTieu.GocMaSat => "góc ma sát trong", ChiTieu.E0 => "mô đun E0", _ => "R0",
        };

        // ---------------- Bảng tổng hợp ----------------

        private static void DocBang(List<DongChu> ds, Func<string, LopDoc> lay, HashSet<int> bo, KetQuaDocBaoCao kq)
        {
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].O.Count < 2 || bo.Contains(i)) continue;
                var cot = CotLop(ds, i);
                if (cot.Count >= 2) { DocBangCotLaLop(ds, i, cot, lay, bo, kq); continue; }
                DocBangHangLaLop(ds, i, lay, bo, kq);
            }
        }

        /// <summary>Các cột "Lớp 1 | Lớp 2 | …" của dòng tiêu đề bảng.</summary>
        private static List<(string Ma, double X)> CotLop(List<DongChu> ds, int i)
        {
            var r = new List<(string, double)>();
            foreach (var o in ds[i].O) if (OLop.Match(PhongChuCu.BoDau(o.Chu).Trim()) is { Success: true } m && o.Chu.Length < 30) r.Add((m.Groups["ma"].Value, o.Tam));
            if (r.Count > 0) return r;
            // "Tên lớp | 1 | 2 | 3a": số hiệu đứng riêng, phải có chữ "lớp" ở cùng dòng hoặc ngay trên và số tăng dần.
            bool coLop = Regex.IsMatch(ds[i].Khoa, @"\blop\b") || i > 0 && ds[i - 1].O.Count <= 6 && Regex.IsMatch(ds[i - 1].Khoa, @"\blop\b") && ds[i - 1].Chu.Length < 80;
            if (!coLop) return r;
            var ma = ds[i].O.Select(o => (K: PhongChuCu.BoDau(o.Chu).Trim(), o.Tam)).Where(x => OMa.IsMatch(x.K)).ToList();
            var so = ma.Select(x => Regex.Match(x.K, @"^\d+")).Where(m => m.Success).Select(m => int.Parse(m.Value)).ToList();
            if (ma.Count < 2 || so.Count < 1 || so[0] > 2 || so.Zip(so.Skip(1), (a, b) => b - a).Any(x => x is < 0 or > 1) || ma.Select(x => x.K).Distinct().Count() != ma.Count) return r;
            // Dòng đánh số cột (1) (2) (3) dưới tiêu đề không phải số hiệu lớp.
            if (ds[i].O.Count == ma.Count && !Regex.IsMatch(ds[i].Khoa, @"\blop\b") && ds[i].O[0].X0 <= ds[i - 1].O[0].X1) return r;
            return ma.Select(x => (x.K, x.Tam)).ToList();
        }

        private static void DocBangCotLaLop(List<DongChu> ds, int i, List<(string Ma, double X)> cot, Func<string, LopDoc> lay, HashSet<int> bo, KetQuaDocBaoCao kq)
        {
            double trai = cot[0].X, buoc = cot.Zip(cot.Skip(1), (a, b) => b.X - a.X).DefaultIfEmpty(60).Min();
            int hut = 0;
            var day = new Dictionary<string, List<double>>(); ChiTieu? kieuHo = null;
            for (int b = Math.Max(0, i - 4); b < i; b++) if (NhanChiTieu(ds[b].Khoa) is ChiTieu.Day or ChiTieu.DayLop) kieuHo = NhanChiTieu(ds[b].Khoa);
            DongChu? dongHo = null;
            for (int j = i + 1; j < ds.Count && hut < 8; j++)
            {
                var d = ds[j];
                if (d.O.Count >= 2 && CotLop(ds, j).Count >= 2) break;
                if (TieuDeLop.IsMatch(d.Khoa) && d.O.Count == 1) break;
                var gt = d.O.Where(o => o.Tam > trai - buoc * 0.5).ToList(); var nhan = d.O.Where(o => o.Tam <= trai - buoc * 0.5).ToList();
                if (gt.Count == 0 || nhan.Count == 0) { hut++; continue; }
                bool ho = OHoKhoan.IsMatch(PhongChuCu.BoDau(nhan[0].Chu).Trim());
                var c = ho ? kieuHo : NhanChiTieu(PhongChuCu.BoDau(string.Join(" ", nhan.Select(o => o.Chu)))) ?? nhan.Select(o => NhanKyHieu(o.Chu)).FirstOrDefault(x => x != null);
                if (c == null) { hut++; continue; }
                hut = 0;
                var dv = NhanDonVi(string.Join(" ", nhan.Select(o => o.Chu)));
                foreach (var o in gt)
                {
                    var (ma, x) = cot.OrderBy(t => Math.Abs(t.X - o.Tam)).First();
                    if (Math.Abs(x - o.Tam) > buoc * 0.5 + 1 || DocSo(o.Chu, c.Value) is not double v) continue;
                    bo.Add(j);
                    if (ho) { if (!day.TryGetValue(ma, out var l)) day[ma] = l = new List<double>(); l.Add(v); dongHo = d; }
                    else Ghi(lay(ma), c.Value, v, dv, d, kq);
                }
            }
            if (dongHo != null)
                foreach (var kv in day.Where(k => k.Value.Any(v => v > 0)))
                    Ghi(lay(kv.Key), kieuHo!.Value, Math.Round(kv.Value.Where(v => v > 0).Average(), 1), DonVi.Khong, dongHo, kq, kv.Value.Count > 1 ? $"trung bình {kv.Value.Count(v => v > 0)} hố khoan" : null);
        }

        private static void DocBangHangLaLop(List<DongChu> ds, int i, Func<string, LopDoc> lay, HashSet<int> bo, KetQuaDocBaoCao kq)
        {
            // Gom tiêu đề cột: trong PDF tên cột hay xuống nhiều dòng nên ghép theo chiều đứng trước rồi mới nhận chỉ tiêu.
            int j = i + 1;
            for (; j < Math.Min(ds.Count, i + 8); j++) if (ds[j].O.Count >= 2 && LaHangLop(ds[j], true) != null) break;
            if (j >= ds.Count || LaHangLop(ds[j], true) == null) return;
            var dau = new List<(double X0, double X1, string Chu)>();
            for (int h = j - 1; h >= i; h--)
            {
                if (ds[h].O.Count < 2 && ds[h].Chu.Length > 60) return;
                foreach (var o in ds[h].O)
                {
                    var trung = Enumerable.Range(0, dau.Count).Where(t => Math.Min(dau[t].X1, o.X1) - Math.Max(dau[t].X0, o.X0) > 0).ToList();
                    if (trung.Count > 1) continue; // tiêu đề chung của nhiều cột
                    if (trung.Count == 0) dau.Add((o.X0, o.X1, o.Chu));
                    else { var t = dau[trung[0]]; dau[trung[0]] = (Math.Min(t.X0, o.X0), Math.Max(t.X1, o.X1), o.Chu + " " + t.Chu); }
                }
            }
            bool coLop = false;
            var cot = new List<(ChiTieu C, double X, double X0, double X1, DonVi Dv)>();
            foreach (var t in dau.OrderBy(t => t.X0))
            {
                string k = PhongChuCu.BoDau(t.Chu);
                if (Regex.IsMatch(k, @"\blop\b") && !k.Contains("day")) coLop = true;
                if (t.Chu.Length <= 100 && NhanO(t.Chu) is ChiTieu c && !cot.Any(x => x.C == c)) cot.Add((c, (t.X0 + t.X1) / 2, t.X0, t.X1, NhanDonVi(t.Chu)));
            }
            if (!coLop || cot.Count < 2) return;
            int hut = 0; LopDoc? truoc = null; OChu? oTen = null;
            for (; j < ds.Count && hut < 6; j++)
            {
                var d = ds[j];
                if (d.O.Count < 2 || LaHangLop(d, true) is not string ma)
                {
                    // Tên đất xuống dòng trong ô: nối vào tên của lớp ngay trên.
                    if (hut < 4 && truoc != null && oTen != null && d.O.Count == 1 && Math.Abs(d.O[0].X0 - oTen.X0) < 4 && d.O[0].Chu.Length < 60 && !Regex.IsMatch(d.Khoa, @"^\s*(?:lop|bang|ghi chu|hinh)\b"))
                    { truoc.MoTa += " " + d.O[0].Chu; truoc.Loai = NhanLoai(PhongChuCu.BoDau(truoc.MoTa)) ?? truoc.Loai; }
                    hut++; continue;
                }
                hut = 0; truoc = null; oTen = null;
                bool co = false; var dung = new HashSet<ChiTieu>();
                foreach (var o in d.O.Skip(1))
                {
                    var ung = cot.OrderBy(t => o.Tam >= t.X0 && o.Tam <= t.X1 ? 0 : Math.Min(Math.Abs(t.X0 - o.Tam), Math.Abs(t.X1 - o.Tam))).First();
                    if (Math.Abs(ung.X - o.Tam) > Math.Max(28, (ung.X1 - ung.X0) * 0.75) || DocSo(o.Chu, ung.C) is not double v || !dung.Add(ung.C)) continue;
                    if (!co) { bo.Add(j); co = true; }
                    Ghi(lay(ma), ung.C, v, ung.Dv, d, kq);
                }
                if (co)
                {
                    var l = lay(ma);
                    var ten = d.O.Skip(1).FirstOrDefault(o => NhanLoai(PhongChuCu.BoDau(o.Chu)) != null);
                    if (ten != null && l.MoTa == "") { l.MoTa = ten.Chu; l.Loai = NhanLoai(PhongChuCu.BoDau(ten.Chu)); l.Trang = d.Trang; truoc = l; oTen = ten; }
                }
            }
        }

        private static string? LaHangLop(DongChu d, bool coLop)
        {
            string k = PhongChuCu.BoDau(d.O[0].Chu).Trim();
            if (OLop.Match(k) is { Success: true } m) return m.Groups["ma"].Value;
            if (coLop && OMa.IsMatch(k)) return k;
            return null;
        }

        // ---------------- Phần mô tả từng lớp ----------------

        private static void DocMoTaLop(List<DongChu> ds, Func<string, LopDoc> lay, Func<string, bool> daCo, HashSet<int> bo, KetQuaDocBaoCao kq)
        {
            for (int i = 0; i < ds.Count; i++)
            {
                if (bo.Contains(i) || TieuDeLop.Match(ds[i].Khoa) is not { Success: true } m) continue;
                if (Regex.IsMatch(ds[i].Khoa, @"\.{4,}|…{2,}")) continue; // mục lục
                int cuoi = i + 1;
                while (cuoi < ds.Count && cuoi - i < 90 && !(TieuDeLop.IsMatch(ds[cuoi].Khoa) && !bo.Contains(cuoi)) && !Regex.IsMatch(ds[cuoi].Khoa, @"^\s*(?:[ivx]+|\d+(?:\.\d+)*)[.)]?\s*(?:ket luan|kien nghi|nuoc (?:duoi dat|ngam)|dia chat thuy van|dieu kien dia chat thuy van|danh gia|nhan xet)|^\s*(?:ket luan|kien nghi)")) cuoi++;
                string ma = m.Groups["ma"].Value;
                // Phải là mô tả lớp thật: có tên đất ở phần đầu.
                string dau = string.Join(" ", ds.Skip(i).Take(Math.Min(3, cuoi - i)).Select(d => d.Chu));
                string sau = dau.Substring(Math.Min(m.Groups["ma"].Index + m.Groups["ma"].Length, dau.Length)).TrimStart(' ', ':', '.', ',', ';', '-', '–', ')', '(');
                var loai = NhanLoai(PhongChuCu.BoDau(sau.Length > 90 ? sau.Substring(0, 90) : sau));
                if (loai == null)
                {
                    // Câu nói thêm về một lớp đã biết: "Lớp 3 có R0 = …". Nói gộp nhiều lớp thì bỏ qua.
                    if (daCo(ma) && !Regex.IsMatch(PhongChuCu.BoDau(sau), @"^(?:va\b|den\b|lop\b|\d)")) DocKhoi(ds, i, Math.Min(cuoi, i + 4), lay(ma), bo, kq);
                    continue;
                }
                var l = lay(ma);
                if (l.Loai == null || l.MoTa == "")
                {
                    l.Loai = loai; l.Trang = ds[i].Trang;
                    var cau = Regex.Match(sau, @"^.{4,160}?(?=\.\s|\.$|;|\bLớp này\b|\bBề dày\b|\bChiều dày\b|$)");
                    l.MoTa = (cau.Success ? cau.Value : sau).Trim(' ', ',', '.', '"');
                    if (l.MoTa.Length > 160) l.MoTa = l.MoTa.Substring(0, 160);
                }
                DocKhoi(ds, i, cuoi, l, bo, kq);
            }
        }

        private static void DocKhoi(List<DongChu> ds, int tu, int den, LopDoc l, HashSet<int> bo, KetQuaDocBaoCao kq)
        {
            // Đoạn văn: nối dòng để câu không bị cắt giữa chừng.
            var van = new List<(string Khoa, DongChu D)>();
            var b = new System.Text.StringBuilder(); DongChu? dau = null;
            void Xa() { if (dau != null) van.Add((b.ToString(), dau)); b.Clear(); dau = null; }
            double? xTb = null;
            for (int i = tu; i < den; i++)
            {
                if (bo.Contains(i)) { Xa(); continue; }
                var d = ds[i];
                foreach (var o in d.O) if (Regex.IsMatch(PhongChuCu.BoDau(o.Chu).Trim(), @"^(?:gia tri )?(?:trung(?: binh)?|tb|gttb|tieu chuan|gttc)$")) xTb = o.Tam;
                if (d.O.Count >= 2 && DocDongBang(d, l, xTb, kq)) { Xa(); continue; }
                dau ??= d; b.Append(d.Khoa).Append(' ');
                if (Regex.IsMatch(d.Chu, @"[.;:]\s*$")) Xa();
            }
            Xa();
            foreach (var (k, d) in van) DocCau(k, d, l, kq);
        }

        /// <summary>Dòng bảng "tên chỉ tiêu | ký hiệu | đơn vị | giá trị".</summary>
        private static bool DocDongBang(DongChu d, LopDoc l, double? xTb, KetQuaDocBaoCao kq)
        {
            var c = NhanChiTieu(d.Khoa) ?? (d.O.Count >= 3 ? d.O.Take(3).Select(o => NhanKyHieu(o.Chu)).FirstOrDefault(x => x != null) : null);
            if (c == null) return false;
            int iTen = d.O.FindIndex(o => NhanO(o.Chu) == c);
            if (iTen < 0) return false;
            var gt = d.O.Skip(iTen + 1).Select(o => (o, V: DocSo(o.Chu, c.Value))).Where(x => x.V != null).ToList();
            // Góc in thành hai ô: "17°" và "06'"
            if (c == ChiTieu.GocMaSat && gt.Count == 0 && Goc.Match(PhongChuCu.BoDau(string.Join(" ", d.O.Skip(iTen + 1).Select(o => o.Chu)))) is { Success: true } g)
                gt.Add((d.O[d.O.Count - 1], D(g.Groups["do"].Value) + (g.Groups["phut"].Success ? Math.Round(D(g.Groups["phut"].Value) / 60, 2) : 0)));
            if (gt.Count == 0) return false;
            double v;
            if (gt.Count == 1) v = gt[0].V!.Value;
            else if (xTb is double x && gt.OrderBy(t => Math.Abs(t.o.Tam - x)).First() is var gan && Math.Abs(gan.o.Tam - x) < 45) v = gan.V!.Value;
            else { kq.CanhBao.Add($"Lớp {l.Ma}, {Ten(c.Value)}: dòng có {gt.Count} số ({string.Join("; ", gt.Select(t => t.o.Chu))}), không rõ số nào là trung bình nên để trống{Tr(d)}."); return true; }
            Ghi(l, c.Value, v, NhanDonVi(d.Chu), d, kq);
            return true;
        }

        private const string Dv = @"(?<dv>kgf?\s*/\s*cm\s?[2²]?|dan\s*/\s*cm\s?[2²]?|kn\s*/\s*m\s?[23²³]|kpa|mpa|t\s*/\s*m\s?[23²³]|g\s*/\s*cm\s?[3³])?";
        private static readonly (ChiTieu C, Regex R)[] Cau =
        {
            (ChiTieu.R0, new Regex(@"(?:\br\s?[0o]\b|suc chiu tai(?: quy u?oc| tinh toan)?|ap luc tinh toan(?: quy u?oc)?|cuong do (?:chiu tai )?quy u?oc)[^=:\d]{0,40}(?:\br\s?[0o]\s*)?[=:]?\s*(?<![a-z]|[re]\s)(?<so>" + So + @")\s*" + Dv, RegexOptions.Compiled)),
            (ChiTieu.E0, new Regex(@"(?:\be\s?[0o]\s*[=:]|mo ?dun (?:tong )?(?:bien dang)[^=:\d]{0,30}(?:e\s?[0o]\s*)?[=:]?)\s*(?<![a-z]|[re]\s)(?<so>" + So + @")\s*" + Dv, RegexOptions.Compiled)),
            (ChiTieu.LucDinh, new Regex(@"(?:\bc\s*=|luc dinh(?: ket)?(?: don vi)?[^=:\d]{0,15}[=:]?)\s*(?<![a-z]|[re]\s)(?<so>" + So + @")\s*" + Dv, RegexOptions.Compiled)),
            (ChiTieu.HeSoRong, new Regex(@"(?:he so rong(?: tu nhien)?[^=:\d]{0,10}(?:e\s?[0o]?\s*)?[=:]?|\be\s*=)\s*(?<![a-z]|[re]\s)(?<so>" + So + ")", RegexOptions.Compiled)),
            (ChiTieu.DoSet, new Regex(@"(?:do set[^=:\d]{0,10}[=:]?|\bi\s?l\s*=|\bb\s*=)\s*(?<![a-z]|[re]\s)(?<so>" + So + ")", RegexOptions.Compiled)),
            (ChiTieu.Gamma, new Regex(@"(?:(?:dung trong|(?:khoi|trong) lu?ong (?:the tich|rieng))(?: tu nhien)[^=:\d]{0,12}[=:]?|γ(?:w|tn)?\s*=)\s*(?<![a-z]|[re]\s)(?<so>" + So + @")\s*" + Dv, RegexOptions.Compiled)),
        };

        private static void DocCau(string k, DongChu d, LopDoc l, KetQuaDocBaoCao kq)
        {
            foreach (var (c, r) in Cau)
                foreach (Match m in r.Matches(k))
                {
                    if (c == ChiTieu.LucDinh && Regex.IsMatch(k.Substring(Math.Max(0, m.Index - 30), Math.Min(30, m.Index)), @"\bc?uu?\b|ba truc")) continue;
                    Ghi(l, c, D(m.Groups["so"].Value), NhanDonVi(m.Groups["dv"].Value), d, kq);
                    break;
                }
            if (Regex.Match(k, @"(?:goc (?:noi )?ma sat(?: trong)?|[φϕ])[^=:\d]{0,12}[=:]?\s*(?<g>\d.{0,12})") is { Success: true } gm && DocSoDau(gm.Groups["g"].Value) is double goc)
                Ghi(l, ChiTieu.GocMaSat, goc, DonVi.Khong, d, kq);

            // SPT
            if (Regex.Match(k, @"\bspt\b|\bn\s?30\b|xuyen tieu chuan|so bua|gia tri n\b|\bn\s*=") is { Success: true } sm)
            {
                string s = k.Substring(sm.Index);
                var tb = Regex.Match(s, @"(?:trung binh|\btb\b)[^\d]{0,25}(?<so>\d{1,3}(?:[.,]\d+)?)(?!\s*m\b)");
                var kh = Regex.Match(s, @"(?:tu\s*)?(?<a>\d{1,3})\s*(?:-|–|÷|~|den|:)\s*(?<b>\d{1,3})\s*(?:bua|\(|,|;|\.|$| )");
                var mot = Regex.Match(s, @"\bn(?:\s?30)?\s*=\s*(?<so>\d{1,3}(?:[.,]\d+)?)");
                if (tb.Success) Ghi(l, ChiTieu.N, D(tb.Groups["so"].Value), DonVi.Khong, d, kq);
                else if (kh.Success && D(kh.Groups["a"].Value) <= D(kh.Groups["b"].Value) && !(sm.Value.StartsWith("n") && kh.Index < 3 && D(kh.Groups["a"].Value) == 30))
                {
                    double a = D(kh.Groups["a"].Value), z = D(kh.Groups["b"].Value);
                    Ghi(l, ChiTieu.N, Math.Floor((a + z) / 2), DonVi.Khong, d, kq, $"báo cáo ghi N từ {S(a)} đến {S(z)}, đang lấy số giữa");
                }
                else if (mot.Success) Ghi(l, ChiTieu.N, D(mot.Groups["so"].Value), DonVi.Khong, d, kq);
            }

            // Bề dày, độ sâu
            if (Regex.Match(k, @"(?:be|chieu|do) day(?: cua)?(?: lop)?(?<s>[^.;]*(?:[.,]\d[^.;]*)*)") is { Success: true } dm && !Regex.IsMatch(dm.Value, @"chu?a xac dinh|chu?a khoan|chu?a het"))
            {
                string s = dm.Groups["s"].Value;
                var tb = Regex.Match(s, @"(?:trung binh|\btb\b)[^\d]{0,20}(?<so>\d+(?:[.,]\d+)?)\s*m\b");
                var kh = Regex.Match(s, @"(?<a>\d+(?:[.,]\d+)?)\s*(?:m\b)?[^\d]{0,14}?(?:-|–|÷|den|toi)[^\d]{0,14}?(?<b>\d+(?:[.,]\d+)?)\s*m\b");
                var mot = Regex.Match(s, @"(?<so>\d+(?:[.,]\d+)?)\s*m\b");
                if (tb.Success) Ghi(l, ChiTieu.Day, D(tb.Groups["so"].Value), DonVi.Khong, d, kq);
                else if (kh.Success) Ghi(l, ChiTieu.Day, Math.Round((D(kh.Groups["a"].Value) + D(kh.Groups["b"].Value)) / 2, 1), DonVi.Khong, d, kq, $"báo cáo ghi dày từ {kh.Groups["a"].Value} đến {kh.Groups["b"].Value} m, đang lấy số giữa");
                else if (mot.Success) Ghi(l, ChiTieu.Day, D(mot.Groups["so"].Value), DonVi.Khong, d, kq);
            }
            // Lớp cuối thường chưa khoan hết: lấy phần đã khoan làm bề dày, báo người dùng xem lại.
            if (Regex.Match(k, @"khoan (?:sau )?(?:duoc )?(?:vao|trong) (?:lop|dat)(?: nay)?[^\d.;]{0,20}(?<so>\d+(?:[.,]\d+)?)\s*m\b") is { Success: true } km)
                Ghi(l, ChiTieu.Day, D(km.Groups["so"].Value), DonVi.Khong, d, kq, "lớp chưa khoan hết, lấy theo chiều sâu đã khoan vào lớp", nhuong: true);
            if (Regex.Match(k, @"do sau day lop[^\d.;]{0,40}(?<a>\d+(?:[.,]\d+)?)\s*m?\s*(?:(?:-|–|÷|den)\s*(?<b>\d+(?:[.,]\d+)?)\s*m\b)?") is { Success: true } sd)
            {
                double a = D(sd.Groups["a"].Value); bool hai = sd.Groups["b"].Success; double z = hai ? D(sd.Groups["b"].Value) : a;
                Ghi(l, ChiTieu.DayLop, Math.Round((a + z) / 2, 1), DonVi.Khong, d, kq, hai ? $"đáy lớp thay đổi từ {S(a)} đến {S(z)} m, đang lấy số giữa" : null);
            }
            else if (Regex.Match(k, @"(?:o|tu) do sau (?:tu )?(?<a>\d+(?:[.,]\d+)?)\s*m?\s*(?:-|–|÷|den)\s*(?:do sau )?(?<b>\d+(?:[.,]\d+)?)\s*m\b") is { Success: true } sk && D(sk.Groups["b"].Value) > D(sk.Groups["a"].Value)
                     && !Regex.IsMatch(k.Substring(0, sk.Index), @"mat lop[^.;]*$"))
                Ghi(l, ChiTieu.DayLop, D(sk.Groups["b"].Value), DonVi.Khong, d, kq, null, nhuong: true);
        }

        private static double? DocSoDau(string s)
        {
            if (Goc.Match(s) is { Success: true, Index: 0 } g) { double p = g.Groups["phut"].Success ? D(g.Groups["phut"].Value) : 0; return p < 60 ? D(g.Groups["do"].Value) + Math.Round(p / 60, 2) : null; }
            var m = Regex.Match(s, "^" + So); return m.Success ? D(m.Value) : null;
        }

        /// <summary>Loại đất theo tên (đã bỏ dấu); lấy tên xuất hiện sớm nhất.</summary>
        internal static LoaiDat? NhanLoai(string k)
        {
            (int I, LoaiDat L)? tot = null;
            void Xet(string mau, LoaiDat l) { var m = Regex.Match(k, mau); if (m.Success && (tot == null || m.Index < tot.Value.I)) tot = (m.Index, l); }
            Xet(@"\bdat (?:san )?(?:lap|dap)|san lap|cat lap|\bdat (?:mat|trong trot|tho nhuong|thuc vat)|dat phu", LoaiDat.DatLap);
            Xet(@"\bbun\b", LoaiDat.BunSet);
            Xet(@"\b(?:a )?set pha\b|\ba ?set\b", LoaiDat.SetPha);
            Xet(@"\bcat pha\b|\ba ?cat\b", LoaiDat.CatPha);
            Xet(@"\bset\b(?! pha)", LoaiDat.Set);
            Xet(@"\bcat\b(?! (?:pha|lap))", LoaiDat.CatMin);
            Xet(@"\b(?:cuoi|soi|san soi|dam san)\b", LoaiDat.CuoiSoi);
            Xet(@"\bda (?:cat|bot|set|voi|granit|phien|goc|phong hoa)|\bbot ket|\bcat ket|\bset ket", LoaiDat.Da);
            if (tot is not { } t) return null;
            if (t.L != LoaiDat.CatMin) return t.L;
            string s = k.Substring(t.I, Math.Min(60, k.Length - t.I));
            // Ghi "hạt mịn đến trung" thì lấy cỡ nhỏ hơn (thiên an toàn).
            if (Regex.IsMatch(s, @"\bbui\b")) return LoaiDat.CatBui;
            if (Regex.IsMatch(s, @"\b(?:min|nho)\b")) return LoaiDat.CatMin;
            if (Regex.IsMatch(s, @"\b(?:trung|vua)\b(?<!chat vua)")) return LoaiDat.CatTrung;
            return Regex.IsMatch(s, @"\b(?:tho|to)\b") ? LoaiDat.CatTho : LoaiDat.CatMin;
        }

        // ---------------- Ghép kết quả ----------------

        private static void XepLop(List<LopDoc> ds, KetQuaDocBaoCao kq)
        {
            var kinh = ds.Where(l => l.Ma.StartsWith("TK", StringComparison.Ordinal)).ToList();
            if (kinh.Count > 0) kq.CanhBao.Add($"Báo cáo có thấu kính {string.Join(", ", kinh.Select(l => l.Ma))}: chưa đưa vào bảng lớp đất, kỹ sư tự xét ảnh hưởng.");
            var chinh = ds.Except(kinh).Where(l => l.Loai != null || l.So.Count >= 2).ToList();
            (int, string) Khoa(LopDoc l) => l.Ma == "KQ" ? (-1, "") : (int.Parse(Regex.Match(l.Ma, @"^\d+").Value), l.Ma);
            chinh = chinh.OrderBy(Khoa).ToList();
            double? day = 0;
            foreach (var l in chinh)
            {
                if (l.Loai == null) { l.Loai = LoaiDat.SetPha; kq.CanhBao.Add($"Lớp {l.Ma}: không đọc được tên đất, chọn lại loại đất."); }
                if (l.So.TryGetValue(ChiTieu.DayLop, out var dl) && (day == null || dl.GiaTri > day)) day = dl.GiaTri;
                else if (day != null && l.So.TryGetValue(ChiTieu.Day, out var be))
                {
                    day = Math.Round(day.Value + be.GiaTri, 2);
                    l.So[ChiTieu.DayLop] = new SoDoc { GiaTri = day.Value, Trang = be.Trang, CauGoc = be.CauGoc, CanXem = "cộng dồn bề dày các lớp" + (be.CanXem != null ? "; " + be.CanXem : "") };
                }
                else { day = null; l.So.Remove(ChiTieu.DayLop); kq.CanhBao.Add($"Lớp {l.Ma}: không đọc được độ sâu đáy lớp, cần nhập theo hình trụ hố khoan."); }
                double? G(ChiTieu c) => l.So.TryGetValue(c, out var s) ? s.GiaTri : null;
                (kq.DiaChat.Lop ??= new()).Add(new LopDatKhaiBao
                {
                    Ma = l.Ma, Loai = l.Loai.Value, MoTa = l.MoTa != "" ? l.MoTa : NenDat.TenLoai(l.Loai.Value), DayLop = G(ChiTieu.DayLop) * 1000, N = G(ChiTieu.N), Gamma = G(ChiTieu.Gamma), HeSoRong = G(ChiTieu.HeSoRong),
                    DoSet = NenDat.LaCat(l.Loai.Value) ? null : G(ChiTieu.DoSet), LucDinh = G(ChiTieu.LucDinh), GocMaSat = G(ChiTieu.GocMaSat), E0 = G(ChiTieu.E0), R0 = G(ChiTieu.R0),
                });
                kq.Lop.Add(l);
            }
        }

        private static void DocNuocNgam(List<DongChu> ds, KetQuaDocBaoCao kq)
        {
            for (int i = 0; i < ds.Count; i++)
            {
                if (!Regex.IsMatch(ds[i].Khoa, @"muc nu?oc|nu?oc du?oi dat|nu?oc ngam")) continue;
                string k = string.Join(" ", ds.Skip(i).Take(4).Select(d => d.Khoa));
                var m = Regex.Match(k, @"(?:muc nu?oc|nu?oc du?oi dat|nu?oc ngam)[^\d]{0,140}?(?<a>\d+(?:[.,]\d+)?)\s*m?\s*(?:(?:-|–|÷|den)\s*(?<b>\d+(?:[.,]\d+)?)\s*)?m\b");
                if (!m.Success || Regex.IsMatch(m.Value, @"cao do|ngay|gio\b|thang")) continue;
                double a = D(m.Groups["a"].Value); if (a > 20) continue;
                kq.DiaChat.MucNuocNgam = a * 1000;
                if (m.Groups["b"].Success) kq.CanhBao.Add($"Mực nước ngầm từ {S(a)} đến {m.Groups["b"].Value} m{Tr(ds[i])}: lấy {S(a)} m (nông nhất, thiên an toàn).");
                return;
            }
        }
    }
}
