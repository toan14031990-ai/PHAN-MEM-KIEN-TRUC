using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.DinhMuc
{
    /// <summary>
    /// Thuộc tính của một công việc dùng để chọn mã định mức: số (khoảng) như cấp đất, chiều rộng, chiều cao, đường kính, mác;
    /// hoặc chữ như cách thi công bê tông, loại ván khuôn. Đọc từ mô tả kiểu dự toán ("Đào móng bằng máy đào ≤0,8m3, rộng ≤6m, đất cấp II")
    /// hoặc gán trực tiếp từ mô hình.
    /// </summary>
    public sealed class ThuocTinhCongViec
    {
        public Dictionary<string, KhoangSo> So { get; } = new Dictionary<string, KhoangSo>();
        public Dictionary<string, string> Chu { get; } = new Dictionary<string, string>();

        public void DatSo(string ten, double v) => So[ten] = KhoangSo.Diem(v);
        /// <summary>
        /// Ghi thuộc tính dạng "≤6", "&gt;20" như mô tả dự toán: đó là tên lớp định mức, nên quy về một điểm đại diện
        /// (≤X → X, &gt;X → X + ε) để khớp đúng một lớp của bảng tra ("rộng ≤6m" thuộc lớp rong&lt;=6, không thuộc lớp 6&lt;rong&lt;=10).
        /// </summary>
        public void DatSo(string ten, string phep, double v)
        {
            const double Eps = 1e-6;
            So[ten] = KhoangSo.Diem(phep switch { "<" => v - Eps, ">" => v + Eps, _ => v });
        }
        public void DatChu(string ten, string v) => Chu[ten] = v.ToLowerInvariant();

        /// <summary>Giá trị đại diện để thay vào mẫu mã vật tư (BT.M{mac:250}): điểm, hoặc cận trên/dưới.</summary>
        public string? GiaTriMau(string ten)
        {
            if (Chu.TryGetValue(ten, out var c)) return c.ToUpperInvariant();
            if (!So.TryGetValue(ten, out var k)) return null;
            double v = k.Duoi == k.Tren ? k.Duoi : !double.IsPositiveInfinity(k.Tren) ? k.Tren : k.Duoi;
            return double.IsInfinity(v) ? null : v.ToString("0.##", CultureInfo.InvariantCulture);
        }

        /// <summary>Gộp: thuộc tính của <paramref name="uuTien"/> đè lên thuộc tính hiện có.</summary>
        public ThuocTinhCongViec Gop(ThuocTinhCongViec? uuTien)
        {
            var r = new ThuocTinhCongViec();
            foreach (var kv in So) r.So[kv.Key] = kv.Value;
            foreach (var kv in Chu) r.Chu[kv.Key] = kv.Value;
            if (uuTien != null)
            {
                foreach (var kv in uuTien.So) r.So[kv.Key] = kv.Value;
                foreach (var kv in uuTien.Chu) r.Chu[kv.Key] = kv.Value;
            }
            return r;
        }

        public override string ToString() =>
            string.Join("; ", So.Select(kv => $"{kv.Key} {kv.Value}").Concat(Chu.Select(kv => $"{kv.Key}={kv.Value}")));

        // ---------- Đọc từ mô tả ----------

        private const string Op = @"(≤|≥|<=|>=|=<|=>|<|>|=)?\s*";
        private const string Num = @"(\d+(?:\.\d+)?)";
        private static readonly RegexOptions O = RegexOptions.Compiled | RegexOptions.CultureInvariant;
        private static readonly Regex RxCapDat = new Regex(@"\bcap\s*(iv|iii|ii|i|[1-4])\b", O);
        private static readonly Regex RxRong = new Regex(@"\b(?:chieu\s+)?rong(?:\s+[a-z]+)?\s*" + Op + Num + @"\s*(cm|m)\b", O);
        private static readonly Regex RxSau = new Regex(@"\b(?:chieu\s+)?sau\s*" + Op + Num + @"\s*(cm|m)\b", O);
        private static readonly Regex RxCao = new Regex(@"\b(?:chieu\s+cao|cao|h)\s*" + Op + Num + @"\s*m\b", O);
        private static readonly Regex RxD = new Regex(@"(?:\bduong\s+kinh|\bdk|\bd|ø|φ|\bphi)\s*" + Op + Num + @"\s*(?:mm)?\b", O);
        private static readonly Regex RxMac = new Regex(@"\b(?:mac|m)\s*(\d{2,3})\b", O);
        private static readonly Regex RxB = new Regex(@"\b(?:cap\s+do\s+ben\s+)?b\s*(\d{1,2}(?:\.5)?)\b", O);
        private static readonly Regex RxMacVua = new Regex(@"\bvua\b[^,;()]*?\b(?:mac|m)\s*(\d{2,3})\b", O);
        private static readonly Regex RxDa = new Regex(@"\bda\s*(\d)\s*x\s*(\d)\b", O);
        private static readonly Regex RxDay = new Regex(@"\bday(?:\s+(?:trat|tuong|lop|xay|ton))?\s*" + Op + Num + @"\s*(mm|cm|m)?\b", O);
        private static readonly Regex RxDayTon = new Regex(@"\bton\b[^,;]*?\b(0\.\d{1,2})\s*(?:mm|ly|li|zem)?\b", O);
        private static readonly Regex RxGau = new Regex(@"(?:may\s+dao|gau)[^,;]{0,12}?" + Op + Num + @"\s*m3", O);
        private static readonly Regex RxTai = new Regex(@"\bo\s*to\b[^,;]{0,20}?\b(\d+(?:\.\d+)?)\s*(?:t|tan)\b", O);
        private static readonly Regex RxCuLy = new Regex(@"(?:cu\s+ly|pham\s+vi)[^,;]{0,30}?" + Op + Num + @"\s*(km|m)\b", O);
        private static readonly Regex RxCuLyPhu = new Regex(@"van\s+chuyen[^,;]{0,30}?" + Op + Num + @"\s*(km|m)\b(?!\s*tiep)", O);
        private static readonly Regex RxK = new Regex(@"\bk\s*=?\s*(0\.\d+|\d{2})\b", O);
        private static readonly Regex RxTd = new Regex(@"\btiet\s+dien\s*" + Op + Num + @"\s*m2", O);
        private static readonly Regex RxKhauDo = new Regex(@"\b(?:khau\s+do|nhip)\s*" + Op + Num + @"\s*m\b", O);

        /// <summary>Bỏ dấu, chữ thường, dấu phẩy thập phân → chấm, chuẩn các phép so sánh.</summary>
        public static string ChuanBiChuoi(string s)
        {
            var t = VanBan.BoDau(s).Replace('–', '-').Replace('—', '-').Replace('×', 'x').Replace('Ø', 'ø');
            t = Regex.Replace(t, @"(?<=\d),(?=\d)", ".");
            t = t.Replace("<=", "≤").Replace("=<", "≤").Replace(">=", "≥").Replace("=>", "≥");
            return Regex.Replace(t, @"\s+", " ").Trim();
        }

        private static string PhepChuan(string p) => p switch { "≤" => "<=", "≥" => ">=", "" => "=", _ => p };

        private static double SoCua(Match m, int nhom) => double.Parse(m.Groups[nhom].Value, CultureInfo.InvariantCulture);

        private static readonly Dictionary<string, double> BSangMac = new Dictionary<string, double>
        {
            ["7.5"] = 100, ["10"] = 150, ["12.5"] = 150, ["15"] = 200, ["20"] = 250, ["22.5"] = 300, ["25"] = 350, ["30"] = 400, ["35"] = 450, ["40"] = 500,
        };

        public static ThuocTinhCongViec DocMoTa(string moTa)
        {
            var tt = new ThuocTinhCongViec();
            var t = ChuanBiChuoi(moTa);
            bool laBeTong = Regex.IsMatch(t, @"\bbe tong\b");

            var m = RxCapDat.Match(t);
            if (m.Success && t.Contains("dat"))
                tt.DatSo("cap_dat", m.Groups[1].Value switch { "i" => 1, "ii" => 2, "iii" => 3, "iv" => 4, var x => double.Parse(x, CultureInfo.InvariantCulture) });

            foreach (var (rx, ten) in new[] { (RxRong, "rong"), (RxSau, "sau") })
            {
                m = rx.Match(t);
                if (m.Success) tt.DatSo(ten, PhepChuan(m.Groups[1].Value), SoCua(m, 2) / (m.Groups[3].Value == "cm" ? 100 : 1));
            }
            m = RxCao.Match(t);
            if (m.Success) tt.DatSo("cao", PhepChuan(m.Groups[1].Value), SoCua(m, 2));
            m = RxTd.Match(t);
            if (m.Success) tt.DatSo("td", PhepChuan(m.Groups[1].Value), SoCua(m, 2));
            m = RxKhauDo.Match(t);
            if (m.Success) tt.DatSo("khau_do", PhepChuan(m.Groups[1].Value), SoCua(m, 2));

            // Đường kính (cốt thép, ống); bỏ qua "d" của "dày", "đá", "đất" vì sau đó không phải số.
            m = RxD.Match(t);
            if (m.Success) tt.DatSo("d", PhepChuan(m.Groups[1].Value), SoCua(m, 2));

            // Mác vữa (xây, trát, láng) và mác bê tông.
            var mv = RxMacVua.Match(t);
            if (mv.Success) tt.DatSo("mac_vua", SoCua(mv, 1));
            if (laBeTong)
            {
                var conLai = mv.Success ? t.Remove(mv.Index, mv.Length) : t;
                var mb = RxMac.Match(conLai);
                if (mb.Success) tt.DatSo("mac", SoCua(mb, 1));
                else
                {
                    var b = RxB.Match(conLai);
                    if (b.Success && BSangMac.TryGetValue(b.Groups[1].Value, out var mac)) tt.DatSo("mac", mac);
                }
                var da = RxDa.Match(t);
                if (da.Success) tt.DatChu("da", da.Groups[1].Value + "x" + da.Groups[2].Value);
                if (Regex.IsMatch(t, @"\bbom\b|thuong pham|tram tron")) tt.DatChu("thi_cong", "bom");
                else if (Regex.IsMatch(t, @"may tron|tron tai cho|thu cong|tron bang may")) tt.DatChu("thi_cong", "tron");
            }
            else if (!mv.Success && Regex.IsMatch(t, @"\b(xay|trat|lang|lat|op)\b"))
            {
                var mb = RxMac.Match(t);
                if (mb.Success) tt.DatSo("mac_vua", SoCua(mb, 1));
            }

            // Chiều dày tường/trát (cm) và độ dày tôn (mm).
            m = RxDay.Match(t);
            if (m.Success)
            {
                double v = SoCua(m, 2);
                var dv = m.Groups[3].Value;
                bool laTon = Regex.IsMatch(t, @"\bton\b") && (dv == "mm" && v < 2 || dv == "" && v < 1);
                if (laTon) DatTon(tt, v);
                else
                {
                    if (dv == "mm" || dv == "" && v > 60) v /= 10;
                    else if (dv == "m") v *= 100;
                    tt.DatSo("day", PhepChuan(m.Groups[1].Value), v);
                }
            }
            if (!tt.So.ContainsKey("day_ton"))
            {
                var dt = RxDayTon.Match(t);
                if (dt.Success) DatTon(tt, SoCua(dt, 1));
            }

            m = RxGau.Match(t);
            if (m.Success) tt.DatSo("gau", PhepChuan(m.Groups[1].Value), SoCua(m, 2));
            m = RxTai.Match(t);
            if (m.Success) tt.DatSo("tai", SoCua(m, 1));
            m = RxCuLy.Match(t);
            if (!m.Success && !Regex.IsMatch(t, @"\btiep\b")) m = RxCuLyPhu.Match(t);
            if (m.Success) tt.DatSo("cu_ly", PhepChuan(m.Groups[1].Value), SoCua(m, 2) * (m.Groups[3].Value == "km" ? 1000 : 1));
            m = RxK.Match(t);
            if (m.Success && Regex.IsMatch(t, @"\b(dap|dam|lu|do chat)\b"))
            {
                var k = SoCua(m, 1);
                tt.DatSo("k", Math.Round(k > 1 ? k / 100 : k, 2));
            }

            if (Regex.IsMatch(t, @"\bvan khuon\b"))
            {
                if (Regex.IsMatch(t, @"kim loai|\bthep\b|ton")) tt.DatChu("vk", "kim_loai");
                else if (Regex.IsMatch(t, @"cong nghiep|phu phim|van ep|plywood|khung xuong")) tt.DatChu("vk", "cong_nghiep");
                else if (Regex.IsMatch(t, @"\bgo\b")) tt.DatChu("vk", "go");
            }
            if (Regex.IsMatch(t, @"\bcot\b"))
            {
                if (Regex.IsMatch(t, @"to hop|thep tam|tiet dien i|tiet dien h|\bi to hop")) tt.DatChu("cot_thep", "to_hop");
                else if (Regex.IsMatch(t, @"thep hinh|thep ong|thep hop")) tt.DatChu("cot_thep", "thep_hinh");
            }
            if (Regex.IsMatch(t, @"ngoai nha|\bngoai\b")) tt.DatChu("vi_tri", "ngoai");
            else if (Regex.IsMatch(t, @"trong nha|\btrong\b")) tt.DatChu("vi_tri", "trong");
            return tt;
        }

        private static void DatTon(ThuocTinhCongViec tt, double mm)
        {
            tt.DatSo("day_ton", mm);
            tt.DatChu("ma_ton", ((int)Math.Round(mm * 100)).ToString("000", CultureInfo.InvariantCulture));
        }
    }
}
