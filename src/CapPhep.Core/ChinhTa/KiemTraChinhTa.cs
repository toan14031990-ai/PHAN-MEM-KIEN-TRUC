using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace CapPhep.Core.ChinhTa
{
    /// <summary>Một chỗ đã tự sửa hoặc nghi ngờ, vị trí tính trên văn bản SAU khi sửa.</summary>
    public sealed class ChoChinhTa
    {
        public int ViTri { get; set; }
        public int DoDai { get; set; }
        public string Goc { get; set; } = "";
        public string Moi { get; set; } = "";
        /// <summary>Mấy chữ xung quanh (để người dùng biết chỗ nào).</summary>
        public string NgCanh { get; set; } = "";
        public override string ToString() => Goc == Moi ? Goc : $"{Goc} → {Moi}";
    }

    public sealed class KetQuaChinhTa
    {
        public string VanBan { get; set; } = "";
        public List<ChoChinhTa> DaSua { get; } = new List<ChoChinhTa>();
        public List<ChoChinhTa> NghiNgo { get; } = new List<ChoChinhTa>();
        public int SoKyTuRac { get; set; }
    }

    /// <summary>
    /// Kiểm soát chính tả tiếng Việt cho chữ nhận dạng (OCR), chạy offline:
    ///  1. Dọn ký tự rác (ñ, ˜, ¡, ¿, ©…).
    ///  2. Mỗi âm tiết: kiểm tra đúng cấu tạo âm tiết tiếng Việt (phụ âm đầu + vần + thanh).
    ///  3. Tự sửa theo ngữ cảnh bằng thống kê âm tiết và cặp âm tiết lấy từ văn bản pháp luật (ví dụ "thành phó" → "thành phố",
    ///     "xe đấy" → "xe đẩy"); chữ dính ("giacông" → "gia công").
    ///  4. Chữ sai cấu tạo hoặc chưa gặp mà không sửa chắc chắn được → đánh dấu nghi ngờ để người dùng tự sửa.
    /// </summary>
    public sealed class KiemTraChinhTa
    {
        private readonly Dictionary<string, int> _don = new Dictionary<string, int>();
        private readonly Dictionary<string, int> _cap = new Dictionary<string, int>();
        private readonly Dictionary<string, List<string>> _theoKhongDau = new Dictionary<string, List<string>>();
        private static KiemTraChinhTa? _macDinh;
        private long _tong;

        public static KiemTraChinhTa MacDinh => _macDinh ??= new KiemTraChinhTa();

        public KiemTraChinhTa()
        {
            var asm = typeof(KiemTraChinhTa).GetTypeInfo().Assembly;
            using var s = asm.GetManifestResourceStream("CapPhep.Core.ChinhTa.du_lieu_chinh_ta.txt.gz")
                          ?? throw new InvalidOperationException("Thiếu dữ liệu chính tả nhúng");
            using var gz = new GZipStream(s, CompressionMode.Decompress);
            using var r = new StreamReader(gz, Encoding.UTF8);
            string? dong;
            while ((dong = r.ReadLine()) != null)
            {
                var p = dong.Split('\t');
                if (p[0] == "1" && p.Length == 3)
                {
                    _don[p[1]] = int.Parse(p[2]);
                    _tong += _don[p[1]];
                    var k = BoDau(p[1]);
                    if (!_theoKhongDau.TryGetValue(k, out var ds)) _theoKhongDau[k] = ds = new List<string>();
                    ds.Add(p[1]);
                }
                else if (p[0] == "2" && p.Length == 4) _cap[p[1] + " " + p[2]] = int.Parse(p[3]);
            }
        }

        public bool CoTrongTuDien(string amTiet) => _don.ContainsKey(amTiet.ToLowerInvariant());

        // ------------------------------------------------------------------ dọn rác
        private static readonly Regex KyTuRac = new Regex(@"[ñÑ˜¡¿´`^©®™¶§•·¤¦¨¯¸ºª«»‹›†‡‰ˆ˜̃̀́]", RegexOptions.Compiled);
        private static readonly Regex DauRoiRac = new Regex(@"(?<=^|\s)[?~*_=<>]{1,3}(?=\s|$)", RegexOptions.Compiled | RegexOptions.Multiline);

        // ------------------------------------------------------------------ chạy
        public KetQuaChinhTa Sua(string vanBan)
        {
            var kq = new KetQuaChinhTa();
            string t = vanBan.Normalize(NormalizationForm.FormC);
            int truoc = t.Length;
            t = KyTuRac.Replace(t, "");
            t = DauRoiRac.Replace(t, "");
            t = Regex.Replace(t, @"[ \t]{2,}", " ");
            // Số La Mã sau tên riêng bị OCR đọc nhầm: "Gia Bình H," → "Gia Bình II,".
            t = Regex.Replace(t, @"(?<=\p{Lu}\p{Ll}+ )(H|Il|lI|ll|1I|I1|11)(?=[,\.;\)]|\s+(?:x[ãa]|ph[ưu]ờng|huy[ệe]n|t[ỉi]nh|th[àa]nh))", "II");
            kq.SoKyTuRac = Math.Max(0, truoc - t.Length);

            var tu = Regex.Matches(t, @"\p{L}+").Cast<Match>().ToList();
            var sb = new StringBuilder(t.Length + 64);
            int viTriCu = 0;
            for (int i = 0; i < tu.Count; i++)
            {
                var m = tu[i];
                sb.Append(t, viTriCu, m.Index - viTriCu);
                viTriCu = m.Index + m.Length;
                string? truocTu = i > 0 && LienKe(t, tu[i - 1], m) ? tu[i - 1].Value.ToLowerInvariant() : null;
                string? sauTu = i + 1 < tu.Count && LienKe(t, m, tu[i + 1]) ? tu[i + 1].Value.ToLowerInvariant() : null;

                var (moi, nghiNgo) = XetTu(m.Value, truocTu, sauTu);
                int viTriMoi = sb.Length;
                sb.Append(moi);
                string ngCanh = $"{(truocTu ?? "")} [{m.Value}] {(sauTu ?? "")}".Trim();
                if (moi != m.Value) kq.DaSua.Add(new ChoChinhTa { ViTri = viTriMoi, DoDai = moi.Length, Goc = m.Value, Moi = moi, NgCanh = ngCanh });
                if (nghiNgo) kq.NghiNgo.Add(new ChoChinhTa { ViTri = viTriMoi, DoDai = moi.Length, Goc = moi, Moi = moi, NgCanh = ngCanh });
            }
            sb.Append(t, viTriCu, t.Length - viTriCu);
            kq.VanBan = sb.ToString();
            return kq;
        }

        /// <summary>Hai từ chỉ cách nhau bằng khoảng trắng trên cùng dòng (không qua dấu câu) thì coi là liền nhau.</summary>
        private static bool LienKe(string t, Match a, Match b)
        {
            for (int i = a.Index + a.Length; i < b.Index; i++)
                if (t[i] != ' ' && t[i] != '\t') return false;
            return true;
        }

        private (string moi, bool nghiNgo) XetTu(string goc, string? truoc, string? sau)
        {
            string w = goc.ToLowerInvariant();
            bool chiAscii = goc.All(c => c < 128);
            bool vietHoaHet = goc.Length > 1 && goc.All(c => !char.IsLower(c));
            // Chữ viết tắt / tên nước ngoài (KCN, VNĐ, TECHNOLOGY, Samsung…): không sửa, không đánh dấu.
            if (vietHoaHet && !HopLe(w)) return (goc, false);
            if (chiAscii && (goc.Length <= 2 || char.IsUpper(goc[0])) && !HopLe(w)) return (goc, false);

            bool coTrong = _don.ContainsKey(w);
            bool hopLe = coTrong || HopLe(w);
            double diemGoc = Diem(w, truoc, sau);

            var ungVien = _theoKhongDau.TryGetValue(BoDau(w), out var ds) ? ds.Where(x => x != w).ToList() : new List<string>();
            string? tot = null; double diemTot = double.NegativeInfinity;
            foreach (var c in ungVien)
            {
                double d = Diem(c, truoc, sau);
                if (d > diemTot) { diemTot = d; tot = c; }
            }
            int ngCanhTot = tot == null ? 0 : Cap(truoc, tot) + Cap(tot, sau);
            int ngCanhGoc = Cap(truoc, w) + Cap(w, sau);

            if (hopLe)
            {
                // Viết hoa giữa cụm từ (xã Thanh Miện, Quý III): tên riêng → giữ nguyên.
                bool tenRieng = truoc != null && char.IsUpper(goc[0]) && !vietHoaHet;
                // Âm tiết đúng cấu tạo: chỉ đổi khi mỗi phía ngữ cảnh đều ủng hộ chữ khác cùng mặt không dấu, còn chữ gốc không có ngữ cảnh nào.
                bool ungHo = tot != null && ngCanhGoc == 0 && UngHoHaiPhia(tot, truoc, sau, w);
                if (!tenRieng && ungHo && diemTot - diemGoc >= 4) return (GiuHoa(goc, tot!), false);
                // Chưa gặp trong văn bản, chữ thường: nghi ngờ (tên riêng viết hoa thì bỏ qua).
                bool nghi = !coTrong && char.IsLower(goc[0]);
                if (nghi && ungHo) return (GiuHoa(goc, tot!), false);
                return (goc, nghi);
            }

            // Sai cấu tạo âm tiết: thay bằng chữ cùng mặt không dấu có xác suất cao nhất.
            if (tot != null && !(chiAscii && tot.Any(ch => ch >= 128) && goc.Length <= 2)) return (GiuHoa(goc, tot), false);
            var tach = TachDinh(w, truoc, sau);
            if (tach != null) return (GiuHoa(goc, tach), false);
            return (goc, true);
        }

        /// <summary>Phía nào có chữ bên cạnh thì cặp (chữ bên cạnh, ứng viên) phải đã gặp trong văn bản; cần ít nhất một phía.</summary>
        private bool UngHoHaiPhia(string c, string? truoc, string? sau, string? goc = null)
        {
            if (truoc == null && sau == null) return false;
            if (truoc != null && Cap(truoc, c) == 0) return false;
            if (sau != null && Cap(c, sau) == 0) return false;
            // Chỉ có một phía (đầu/cuối dòng): đòi bằng chứng mạnh hơn.
            if (truoc == null || sau == null) return Cap(truoc, c) + Cap(c, sau) >= 10 && (goc == null || Dem(goc) <= Dem(c));
            return Cap(truoc, c) + Cap(c, sau) >= 2;
        }

        private int Dem(string w) => _don.TryGetValue(w, out var n) ? n : 0;
        private int Cap(string? a, string? b) => a == null || b == null ? 0 : (_cap.TryGetValue(a + " " + b, out var n) ? n : 0);

        private double P(string w) => (Dem(w) + 0.5) / (_tong + 0.5 * _don.Count + 1);

        /// <summary>Mô hình cặp âm tiết: log P(w | trước) + log P(sau | w), làm trơn theo tần suất đơn.</summary>
        private double Diem(string w, string? truoc, string? sau)
        {
            const double k = 2;
            double d = 0;
            if (truoc == null && sau == null) return Math.Log(P(w));
            d += truoc != null ? Math.Log((Cap(truoc, w) + k * P(w)) / (Dem(truoc) + k)) : Math.Log(P(w));
            if (sau != null) d += Math.Log((Cap(w, sau) + k * P(sau)) / (Dem(w) + k));
            return d;
        }

        /// <summary>Chữ dính nhiều âm tiết ("giacông", "giacôngkhuônđùnnhôm") → tách thành các âm tiết có trong từ điển (quy hoạch động).</summary>
        private string? TachDinh(string w, string? truoc, string? sau)
        {
            int n = w.Length;
            if (n < 4) return null;
            var tot = new double[n + 1];
            var vet = new int[n + 1];
            var cuoi = new string?[n + 1];
            for (int i = 1; i <= n; i++) tot[i] = double.NegativeInfinity;
            tot[0] = 0;
            for (int j = 1; j <= n; j++)
                for (int i = Math.Max(0, j - 7); i <= j - 2; i++)
                {
                    if (double.IsNegativeInfinity(tot[i])) continue;
                    string a = w.Substring(i, j - i);
                    if (!_don.ContainsKey(a)) continue;
                    double d = tot[i] + Math.Log(P(a)) + (cuoi[i] != null ? 2 * Math.Log(Cap(cuoi[i], a) + 0.1) : 0);
                    if (d > tot[j]) { tot[j] = d; vet[j] = i; cuoi[j] = a; }
                }
            if (double.IsNegativeInfinity(tot[n])) return null;
            var phan = new List<string>();
            for (int j = n; j > 0; j = vet[j]) phan.Insert(0, w.Substring(vet[j], j - vet[j]));
            if (phan.Count < 2) return null;
            // Sửa dấu từng phần theo ngữ cảnh (Hôsơdự → Hồ sơ dự).
            for (int i = 0; i < phan.Count; i++)
            {
                string? tr = i > 0 ? phan[i - 1] : truoc, sa = i + 1 < phan.Count ? phan[i + 1] : sau;
                if (_theoKhongDau.TryGetValue(BoDau(phan[i]), out var ds))
                {
                    var c = ds.Where(x => x != phan[i]).OrderByDescending(x => Diem(x, tr, sa)).FirstOrDefault();
                    if (c != null && Diem(c, tr, sa) - Diem(phan[i], tr, sa) >= 4 && UngHoHaiPhia(c, tr, sa)) phan[i] = c;
                }
            }
            return string.Join(" ", phan);
        }

        private static string GiuHoa(string goc, string moi)
        {
            if (goc.Length > 1 && goc.All(c => !char.IsLower(c))) return moi.ToUpperInvariant();
            if (char.IsUpper(goc[0])) return char.ToUpperInvariant(moi[0]) + moi.Substring(1);
            return moi;
        }

        // ------------------------------------------------------------------ cấu tạo âm tiết
        private static readonly string[] PhuAmDau =
            { "ngh", "ng", "gh", "gi", "kh", "nh", "ph", "qu", "th", "tr", "ch", "b", "c", "d", "đ", "g", "h", "k", "l", "m", "n", "p", "r", "s", "t", "v", "x", "" };

        private static readonly HashSet<string> Van = new HashSet<string>((
            "a ai ao au ay am an ang anh ap at ac ach ăm ăn ăng ăp ăt ăc âu ây âm ân âng âp ât âc " +
            "e eo em en eng ep et ec ê êu êm ên ênh êp êt êch i ia iu im in inh ip it ich iêu iêm iên iêng iêp iêt iêc " +
            "y yêu yêm yên yêng yêt o oi om on ong op ot oc oong ooc ô ôi ôm ôn ông ôp ôt ôc ơ ơi ơm ơn ơp ơt " +
            "u ua ui um un ung up ut uc uôi uôm uôn uông uôt uôc uơ uy uya uyu uych uynh uyt uyên uyêt uân uât uâng uê uêch uênh " +
            "oa oai oay oao oan oang oanh oap oat oac oach oăm oăn oăng oăt oăc oe oeo oen oet oem " +
            "ư ưa ưi ưu ưm ưn ưng ưt ưc ươi ươu ươm ươn ương ươp ươt ươc").Split(' '));

        /// <summary>Âm tiết tiếng Việt đúng cấu tạo (phụ âm đầu + vần + tối đa một dấu thanh; vần tắc p/t/c/ch chỉ đi với sắc, nặng).</summary>
        public static bool HopLe(string w)
        {
            if (w.Length == 0 || w.Length > 7) return false;
            var (khongThanh, thanh) = TachThanh(w);
            if (khongThanh == null) return false;
            foreach (var pa in PhuAmDau)
            {
                if (!khongThanh.StartsWith(pa, StringComparison.Ordinal)) continue;
                string van = khongThanh.Substring(pa.Length);
                bool ok = van.Length == 0 ? pa == "gi" : Van.Contains(van) || (pa == "qu" && Van.Contains("u" + van)) || (pa == "gi" && Van.Contains("i" + van));
                if (!ok) continue;
                bool vanTac = van.EndsWith("p") || van.EndsWith("t") || van.EndsWith("c") || van.EndsWith("ch");
                if (vanTac && thanh != 0 && thanh != 2 && thanh != 5) continue; // 2 = sắc, 5 = nặng
                return true;
            }
            return false;
        }

        // Bảng: nguyên âm có thanh → (nguyên âm gốc, thanh). Thanh: 0 ngang, 1 huyền, 2 sắc, 3 hỏi, 4 ngã, 5 nặng.
        private static readonly Dictionary<char, (char goc, int thanh)> BangThanh = TaoBangThanh();

        private static Dictionary<char, (char, int)> TaoBangThanh()
        {
            var d = new Dictionary<char, (char, int)>();
            string[] hang =
            {
                "aàáảãạ", "ăằắẳẵặ", "âầấẩẫậ", "eèéẻẽẹ", "êềếểễệ", "iìíỉĩị",
                "oòóỏõọ", "ôồốổỗộ", "ơờớởỡợ", "uùúủũụ", "ưừứửữự", "yỳýỷỹỵ",
            };
            foreach (var h in hang)
                for (int i = 0; i < h.Length; i++) d[h[i]] = (h[0], i);
            return d;
        }

        private static (string? khongThanh, int thanh) TachThanh(string w)
        {
            var sb = new StringBuilder(w.Length);
            int thanh = 0;
            foreach (var c in w)
            {
                if (BangThanh.TryGetValue(c, out var g))
                {
                    if (g.thanh != 0) { if (thanh != 0) return (null, 0); thanh = g.thanh; }
                    sb.Append(g.goc);
                }
                else if (c == 'đ' || (c >= 'a' && c <= 'z')) sb.Append(c);
                else return (null, 0);
            }
            return (sb.ToString(), thanh);
        }

        /// <summary>Bỏ hết dấu (cả mũ, móc, trăng), chữ thường, đ → d.</summary>
        public static string BoDau(string s)
        {
            var c = new char[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                char x = char.ToLowerInvariant(s[i]);
                if (x == 'đ') { c[i] = 'd'; continue; }
                if (x < 128) { c[i] = x; continue; }
                var d = x.ToString().Normalize(NormalizationForm.FormD);
                c[i] = d.Length > 0 && d[0] < 128 ? d[0] : x;
            }
            return new string(c);
        }
    }
}
