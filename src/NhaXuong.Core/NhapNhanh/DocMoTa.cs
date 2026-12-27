using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.NhapNhanh
{
    /// <summary>Một ô đã điền từ mô tả: khoá ô, giá trị (đã định dạng) và đoạn chữ gốc đã đọc ra giá trị đó.</summary>
    public sealed record MucDaHieu(string Khoa, string GiaTri, string DoanVan);

    public sealed class KetQuaMoTa
    {
        public ThongSoNhanh ThongSo { get; init; } = new();
        public List<MucDaHieu> DaHieu { get; init; } = new();
        /// <summary>Các từ trong mô tả không thuộc mẫu câu nào (người dùng nên kiểm tra lại hoặc nhập tay).</summary>
        public List<string> ChuaHieu { get; init; } = new();
        public DanhSachThongBao ThongBao { get; init; } = new();
    }

    /// <summary>
    /// Đọc mô tả nhà xưởng bằng chữ tiếng Việt (có dấu hoặc không dấu) và điền vào các ô nhập nhanh.
    /// Ví dụ: "xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi".
    /// Bộ đọc dựa trên mẫu câu (biểu thức chính quy) trên chữ đã bỏ dấu, không đoán: phần không khớp mẫu nào được trả về
    /// trong <see cref="KetQuaMoTa.ChuaHieu"/>, ô không nhắc tới để trống (khi dựng mô hình sẽ lấy mặc định và ghi rõ).
    /// Đơn vị: số có "mm" là mm, có "m" là mét; số trần ≤ 200 hiểu là mét, lớn hơn hiểu là mm. "T"/"tấn" cho sức nâng.
    /// </summary>
    public static class DocMoTa
    {
        private const string N = @"(?<![\d.,])(\d+(?:[.,]\d+)?)";
        private const string SO = @"(?<![\d.,])(\d{1,2}(?![\d.,])|mot|hai|ba|bon|nam)";
        private const string DV = @"(?:\s*(mm|m)(?![a-z]))?";

        private static readonly HashSet<string> TuPhu = new(StringComparer.Ordinal)
        {
            "va", "co", "voi", "la", "o", "tai", "cho", "gom", "m", "mm", "kich", "thuoc", "khoang", "can", "thiet", "ke", "lam",
            "nha", "xuong", "khung", "x", "mot", "cai", "mai", "phia", "kieu", "loai", "dang", "khoi", "so", "chieu", "deu", "toi", "muon",
        };

        public static KetQuaMoTa Doc(string moTa)
        {
            var goc = (moTa ?? "").Normalize(NormalizationForm.FormC);
            var s = BoDau(goc);
            var ts = new ThongSoNhanh();
            var kq = new KetQuaMoTa { ThongSo = ts };
            var tb = kq.ThongBao;
            var da = new bool[s.Length];

            string Doan(Match m) => goc.Substring(m.Index, m.Length).Trim();
            void Ghi(string khoa, string gt, Match m) => kq.DaHieu.Add(new MucDaHieu(khoa, gt, Doan(m)));
            // Duyệt mọi chỗ khớp chưa bị mẫu trước "ăn"; hàm trả true thì đánh dấu đã đọc.
            void Khop(string mau, Func<Match, bool> xuLy)
            {
                foreach (Match m in Regex.Matches(s, mau))
                {
                    if (m.Length == 0 || Enumerable.Range(m.Index, m.Length).Any(i => da[i])) continue;
                    if (xuLy(m)) for (int i = m.Index; i < m.Index + m.Length; i++) da[i] = true;
                }
            }

            int? soNhipDem = null; double? nhipDon = null; double? caoDinhMai = null;
            bool nhacVanPhong = false;

            // ── nhà văn phòng đứng riêng: có "nhà / toà văn phòng" (hoặc mở đầu bằng "văn phòng") và không nhắc tới xưởng, kho ──
            if (!Regex.IsMatch(s, @"\b(?:xuong|kho)\b"))
            {
                Khop(@"\b(?:(?:khu|khoi|cao oc)\s+)?(?:toa\s+nha|toa|nha|cao oc)\s+(?:lam viec|van phong|dieu hanh)(?:\s+(?:lam viec|rieng|dieu hanh))?\b|^\s*(?:thiet ke\s+)?van phong\b(?!\s+(?:o\s+|tai\s+)?dau hoi)", m =>
                {
                    if (ts.NhaVanPhong == true) return true;
                    ts.NhaVanPhong = true; Ghi("nhaVanPhong", "nhà văn phòng", m); return true;
                });
            }
            bool laVp = ts.NhaVanPhong == true;
            if (laVp)
                Khop(@"\b(?:cao\s+)?" + SO + @"\s*tang\b", m =>
                {
                    ts.SoTangXuong = SoNguyen(m.Groups[1].Value);
                    Ghi("soTangXuong", ts.SoTangXuong.ToString()!, m); return true;
                });

            // ── phủ định ──
            Khop(@"\bkhong\s+(?:co\s+)?cau truc\b", m => { ts.SucNangCauTruc = 0; Ghi("sucNangCauTruc", "không", m); return true; });
            Khop(@"\bkhong\s+(?:co\s+)?van phong\b", m => { ts.SoTangVanPhong = 0; Ghi("soTangVanPhong", "không", m); return true; });
            Khop(@"\bkhong\s+(?:co\s+)?(?:noc gio|cua troi|mai thong gio)\b", m => { ts.CuaTroi = false; Ghi("cuaTroi", "không", m); return true; });

            Khop(@"\bkhong\s+(?:co\s+)?(?:tuong\s+)?chan mai\b", m => { ts.TuongChanMai = false; Ghi("tuongChanMai", "không", m); return true; });

            // ── cầu trục ──
            Khop(@"\b(?:" + SO + @"\s+)?(?:cau truc|cau chay|cau lan)(?:\s+(?:dam don|dam doi|1 dam|2 dam))?\s*(?:suc nang\s*)?(?:q\s*=?\s*)?" + N + @"(?:\s*/\s*\d+(?:[.,]\d+)?)?\s*(?:t|tan)\b" +
                 @"(?:\s*(moi nhip|ca hai nhip|ca 2 nhip|tat ca cac nhip|cac nhip))?(?:\s*(?:o|tai|cho|trong)?\s*nhip\s*(\d)(?!\d)((?:\s*(?:va|,|\+)\s*\d(?!\d))*))?", m =>
            {
                if (m.Groups[1].Success) { ts.SoCauTrucMoiNhip = SoNguyen(m.Groups[1].Value); Ghi("soCauTrucMoiNhip", ts.SoCauTrucMoiNhip.ToString()!, m); }
                ts.SucNangCauTruc = So(m.Groups[2].Value);
                Ghi("sucNangCauTruc", ThongSoNhanh.So(ts.SucNangCauTruc)!, m);
                if (m.Groups[4].Success)
                {
                    ts.NhipCoCauTruc = new List<int> { int.Parse(m.Groups[4].Value) };
                    ts.NhipCoCauTruc.AddRange(Regex.Matches(m.Groups[5].Value, @"\d").Cast<Match>().Select(x => int.Parse(x.Value)));
                    Ghi("nhipCoCauTruc", string.Join(", ", ts.NhipCoCauTruc), m);
                }
                return true;
            });
            Khop(@"\bche do(?: lam viec)?\s+(rat nang|nang|trung binh|nhe)\b", m =>
            {
                ts.CheDoCauTruc = m.Groups[1].Value switch { "nhe" => CheDoLamViec.Nhe, "nang" => CheDoLamViec.Nang, "rat nang" => CheDoLamViec.RatNang, _ => CheDoLamViec.TrungBinh };
                Ghi("cheDoCauTruc", ts.CheDoCauTruc.ToString()!, m); return true;
            });

            // ── xưởng nhiều tầng, lối lên cao (trước văn phòng: "xưởng 3 tầng văn phòng 2 tầng") ──
            Khop(@"\b(?:nha\s+)?xuong\s+(?:san\s+xuat\s+)?" + SO + @"\s*tang\b|\b" + SO + @"\s*tang\s+san(?:\s+xuong)?\b", m =>
            {
                ts.SoTangXuong = SoNguyen(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value);
                Ghi("soTangXuong", ts.SoTangXuong.ToString()!, m); return true;
            });
            // Số tầng đứng riêng, không ngay sau chữ "xưởng" ("xưởng 18x48m 2 tầng", "cao 2 tầng"): là số tầng của nhà.
            // Đứng sau chữ "văn phòng" thì để phần văn phòng bên dưới đọc.
            bool SauVanPhong(Match m)
            {
                string truoc = s.Substring(0, m.Index);
                int vp = truoc.LastIndexOf("van phong", StringComparison.Ordinal);
                return vp >= 0 && !Regex.IsMatch(truoc.Substring(vp), @"\b(?:xuong|kho)\b") && !Regex.IsMatch(truoc.Substring(0, vp), @"\bkhong\s+(?:co\s+)?$");
            }
            const string SoTangRieng = @"\b(?:cao\s+)?" + SO + @"\s*tang\b(?!\s+(?:van phong\b(?!\s+" + SO + @"\s*tang)|ham|lung))";
            Khop(SoTangRieng, m =>
            {
                if (ts.SoTangXuong != null || SauVanPhong(m)) return false;
                ts.SoTangXuong = SoNguyen(m.Groups[1].Value);
                Ghi("soTangXuong", ts.SoTangXuong.ToString()!, m); return true;
            });
            Khop(@"\bkhong\s+(?:co\s+)?(?:doc xe|cau dan)\b", m => { ts.DocXe = false; Ghi("docXe", "không", m); return true; });
            Khop(@"\b(?:co\s+)?(?:doc xe|cau dan|ram doc)(?:\s+(?:len\s+)?(?:tang|cao))?(?:\s+cho\s+xe(?:\s+tai)?)?\b", m => { ts.DocXe = true; Ghi("docXe", "có", m); return true; });
            Khop(@"\b(?:hoat\s+)?tai\s+(?:trong\s+)?san\s*(?:=\s*)?" + N + @"\s*(?:kn(?:\s*/\s*m2?)?)?", m =>
            {
                ts.HoatTaiSan = So(m.Groups[1].Value);
                Ghi("hoatTaiSan", ThongSoNhanh.So(ts.HoatTaiSan)!, m); return true;
            });

            // ── văn phòng ──
            Khop(@"\b(?:chieu\s+)?cao\s+(?:moi\s+)?tang\s*(?:la\s*|=\s*)?" + N + DV + @"|\btang\s+cao\s*" + N + DV, m =>
            {
                var g = m.Groups[1].Success ? (m.Groups[1], m.Groups[2]) : (m.Groups[3], m.Groups[4]);
                ts.ChieuCaoTangVanPhong = Dai(g.Item1.Value, g.Item2.Value);
                Ghi("chieuCaoTangVanPhong", ThongSoNhanh.M(ts.ChieuCaoTangVanPhong)!, m); return true;
            });
            Khop(@"\b(?:khoi\s+)?van phong\s+(?:dai\s+)?" + N + DV + @"(?:\s*" + SO + @"\s*tang\b)?", m =>
            {
                if (!m.Groups[2].Success && So(m.Groups[1].Value) < 10 && !m.Groups[3].Success) return false; // "văn phòng 2 tầng" để mẫu sau
                nhacVanPhong = true;
                ts.ChieuDaiVanPhong = Dai(m.Groups[1].Value, m.Groups[2].Value);
                Ghi("chieuDaiVanPhong", ThongSoNhanh.M(ts.ChieuDaiVanPhong)!, m);
                if (m.Groups[3].Success) { ts.SoTangVanPhong = SoNguyen(m.Groups[3].Value); Ghi("soTangVanPhong", ts.SoTangVanPhong.ToString()!, m); }
                return true;
            });
            Khop(@"\b(?:khoi\s+)?van phong\s+" + SO + @"\s*tang\b|\b" + SO + @"\s*tang\s+van phong\b", m =>
            {
                nhacVanPhong = true;
                ts.SoTangVanPhong = SoNguyen(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value);
                Ghi("soTangVanPhong", ts.SoTangVanPhong.ToString()!, m); return true;
            });
            // "văn phòng đầu hồi, 2 tầng": số tầng tách khỏi chữ "văn phòng" nhưng vẫn nói về văn phòng.
            Khop(SoTangRieng, m =>
            {
                if (ts.SoTangVanPhong != null || !SauVanPhong(m)) return false;
                nhacVanPhong = true;
                ts.SoTangVanPhong = SoNguyen(m.Groups[1].Value);
                Ghi("soTangVanPhong", ts.SoTangVanPhong.ToString()!, m);
                if (ts.SoTangXuong == null) tb.ThongTin("soTangVanPhong", $"\"{Doan(m)}\" đứng sau chữ văn phòng: hiểu là văn phòng {ts.SoTangVanPhong} tầng. Muốn xưởng nhiều tầng thì ghi \"xưởng {ts.SoTangVanPhong} tầng\".");
                return true;
            });
            Khop(@"\b(?:o\s+|tai\s+|phia\s+)?dau hoi(?:\s+(trai|phai|dau|cuoi|truc\s*1\b|truc\s*\d+))?", m =>
            {
                string q = m.Groups[1].Value;
                bool cuoi = q is "phai" or "cuoi" || (q.StartsWith("truc") && q.Replace("truc", "").Trim() != "1");
                ts.ViTriVanPhong = cuoi ? NhapNhanh.ViTriVanPhong.DauHoiCuoi : NhapNhanh.ViTriVanPhong.DauHoiDau;
                Ghi("viTriVanPhong", cuoi ? "đầu hồi trục cuối" : "đầu hồi trục 1", m); return true;
            });
            Khop(@"\b(?:ben hong|mat ben|doc nha|ngoai xuong|tach rieng|nha rieng)\b", m =>
            {
                tb.CanhBao("viTriVanPhong", $"\"{Doan(m)}\": phần mềm chưa hỗ trợ văn phòng đặt dọc nhà hoặc tách riêng, tạm đặt ở đầu hồi trục 1. Sửa khoiVanPhong trong tệp mô hình nếu cần.");
                return true;
            });
            Khop(@"\b(?:khoi\s+)?van phong\b", m => { nhacVanPhong = true; return true; });

            // ── kích thước, nhịp ──
            Khop(N + @"\s*x\s*" + N + @"\s*x\s*" + N + DV, m =>
            {
                double a = So(m.Groups[1].Value);
                if (a > 9 || a != Math.Floor(a)) return false;
                int n = (int)a; double l = Dai(m.Groups[2].Value, m.Groups[4].Value), d = Dai(m.Groups[3].Value, m.Groups[4].Value);
                ts.Nhip = Enumerable.Repeat(l, n).ToList(); ts.ChieuDai = d;
                Ghi("nhip", string.Join(" + ", ts.Nhip.Select(x => ThongSoNhanh.M(x))), m); Ghi("chieuDai", ThongSoNhanh.M(d)!, m);
                return true;
            });
            Khop(@"\bnhip\s*(\d)\s*x\s*" + N + DV, m =>
            {
                int n = int.Parse(m.Groups[1].Value); double l = Dai(m.Groups[2].Value, m.Groups[3].Value);
                ts.Nhip = Enumerable.Repeat(l, n).ToList(); Ghi("nhip", string.Join(" + ", ts.Nhip.Select(x => ThongSoNhanh.M(x))), m); return true;
            });
            Khop(@"\b" + SO + @"\s+nhip(?:\s*(?:x|moi nhip|,|:)?\s*(?:nhip\s*)?" + N + DV + @")?", m =>
            {
                soNhipDem = SoNguyen(m.Groups[1].Value);
                if (m.Groups[2].Success) nhipDon = Dai(m.Groups[2].Value, m.Groups[3].Value);
                Ghi("nhip", $"{soNhipDem} nhịp" + (nhipDon is double v ? $" × {ThongSoNhanh.M(v)}" : ""), m); return true;
            });
            Khop(@"\bnhip\s*(?:la\s*|=\s*)?(" + N + @"(?:\s*\+\s*\d+(?:[.,]\d+)?)+)" + DV, m =>
            {
                var ds = Regex.Matches(m.Groups[1].Value, @"\d+(?:[.,]\d+)?").Cast<Match>().Select(x => Dai(x.Value, m.Groups[3].Value)).ToList();
                ts.Nhip = ds; Ghi("nhip", string.Join(" + ", ds.Select(x => ThongSoNhanh.M(x))), m); return true;
            });
            Khop(@"\bnhip\s*(?:la\s*|=\s*)?" + N + DV, m =>
            {
                nhipDon = Dai(m.Groups[1].Value, m.Groups[2].Value); Ghi("nhip", ThongSoNhanh.M(nhipDon)!, m); return true;
            });
            Khop(N + DV + @"\s*x\s*" + N + DV, m =>
            {
                double a = Dai(m.Groups[1].Value, m.Groups[2].Success ? m.Groups[2].Value : m.Groups[4].Value);
                double b = Dai(m.Groups[3].Value, m.Groups[4].Success ? m.Groups[4].Value : m.Groups[2].Value);
                if (a > b) { (a, b) = (b, a); tb.ThongTin("beRong", $"\"{Doan(m)}\": hiểu là rộng {ThongSoNhanh.M(a)} m × dài {ThongSoNhanh.M(b)} m (số nhỏ là bề rộng)."); }
                ts.BeRong = a; ts.ChieuDai = b;
                Ghi("beRong", ThongSoNhanh.M(a)!, m); Ghi("chieuDai", ThongSoNhanh.M(b)!, m); return true;
            });
            Khop(@"\b(?:be\s+)?rong\s*(?:la\s*|=\s*)?" + N + DV, m => { ts.BeRong = Dai(m.Groups[1].Value, m.Groups[2].Value); Ghi("beRong", ThongSoNhanh.M(ts.BeRong)!, m); return true; });
            Khop(@"\b(?:chieu\s+)?dai\s*(?:la\s*|=\s*)?" + N + DV, m => { ts.ChieuDai = Dai(m.Groups[1].Value, m.Groups[2].Value); Ghi("chieuDai", ThongSoNhanh.M(ts.ChieuDai)!, m); return true; });

            // ── bước, cao, dốc ──
            Khop(@"\bbuoc(?:\s+(?:cot|khung))?\s*(?:la\s*|=\s*)?" + N + DV, m => { ts.Buoc = Dai(m.Groups[1].Value, m.Groups[2].Value); Ghi("buoc", ThongSoNhanh.M(ts.Buoc)!, m); return true; });
            Khop(@"\b(?:chieu\s+)?cao(?:\s+do)?(?:\s+(dinh cot|dinh mai|dinh nha|dinh|cot|mai|noc|nha|xuong))?\s*(?:la\s*|=\s*|:\s*)?\+?" + N + DV, m =>
            {
                double v = Dai(m.Groups[2].Value, m.Groups[3].Value);
                if (m.Groups[1].Value is "dinh mai" or "mai" or "noc" or "dinh nha") { caoDinhMai = v; Ghi("caoDoDinhCot", $"(đỉnh mái {ThongSoNhanh.M(v)})", m); }
                else { ts.CaoDoDinhCot = v; Ghi("caoDoDinhCot", ThongSoNhanh.M(v)!, m); }
                return true;
            });
            Khop(@"\b(?:(?:do\s+)?doc(?:\s+mai)?|mai\s+doc|i)\s*(?:la\s*|=\s*)?" + N + @"\s*%", m => { ts.DoDocMai = So(m.Groups[1].Value); Ghi("doDocMai", ThongSoNhanh.So(ts.DoDocMai)!, m); return true; });
            Khop(@"\b(?:co\s+)?(?:noc gio|cua troi|mai thong gio)\b", m => { ts.CuaTroi = true; Ghi("cuaTroi", "có", m); return true; });

            Khop(@"\b(?:co\s+)?tuong\s+chan\s+mai\b", m => { ts.TuongChanMai = true; Ghi("tuongChanMai", "có", m); return true; });

            // ── khung ──
            Khop(@"\bcot\s+(?:thep\s+)?(?:bien\s+)?(?:vat|cheo)\b", m => { ts.LoaiKhung ??= LoaiKhung.ThepTienChe; ts.KieuCotThep = KieuCotThep.Vat; Ghi("kieuCotThep", "Cột biên vát", m); return true; });
            Khop(@"\bcot\s+(?:thep\s+)?(?:hinh\s+)?(?:chu\s+)?h\b(?!\s*[=:\d])", m => { ts.LoaiKhung ??= LoaiKhung.ThepTienChe; ts.KieuCotThep = KieuCotThep.HCanNong; Ghi("kieuCotThep", "Thép hình H", m); return true; });
            Khop(@"\b(?:khung\s+)?(?:btct|be tong cot thep|be tong)\b", m => { ts.LoaiKhung = LoaiKhung.Btct; Ghi("loaiKhung", "BTCT", m); return true; });
            Khop(@"\b(?:khung\s+thep(?:\s+tien che)?|thep tien che|nha thep|tien che|peb|thep)\b", m => { ts.LoaiKhung ??= LoaiKhung.ThepTienChe; Ghi("loaiKhung", "Thép tiền chế", m); return true; });

            // ── vị trí xây dựng ──
            Khop(@"\bvung gio\s*(iv|v|i{1,3})\s*-?\s*([abc])?\b", m =>
            {
                ts.VungGio = m.Groups[1].Value.ToUpperInvariant() + (m.Groups[2].Success ? "-" + m.Groups[2].Value.ToUpperInvariant() : "");
                Ghi("vungGio", ts.VungGio, m); return true;
            });
            Khop(@"\bdia hinh\s*([abc])\b", m => { ts.DangDiaHinh = (DangDiaHinh)(m.Groups[1].Value[0] - 'a'); Ghi("dangDiaHinh", ts.DangDiaHinh.ToString()!, m); return true; });
            // Địa điểm: từ "tại" / "địa điểm" tới hết phần chữ chưa đọc (cho phép dấu phẩy: "KCN Quế Võ, Bắc Ninh").
            foreach (Match m in Regex.Matches(s, @"\b(?:tai|dia diem\s*:?)\s+"))
            {
                if (da[m.Index] || ts.DiaDiem != null) continue;
                int dau = m.Index + m.Length, cuoi = dau;
                while (cuoi < s.Length && !da[cuoi] && s[cuoi] is not (';' or '.' or '\n')) cuoi++;
                var cum = goc.Substring(dau, cuoi - dau).Trim().TrimEnd(',', ' ');
                if (cum.Length == 0) continue;
                ts.DiaDiem = cum;
                kq.DaHieu.Add(new MucDaHieu("diaDiem", cum, goc.Substring(m.Index, cuoi - m.Index).Trim().TrimEnd(',')));
                for (int i = m.Index; i < cuoi; i++) da[i] = true;
            }

            // ── tên ──
            Khop(@"^\s*((?:nha xuong|xuong|nha kho|kho)(?:\s+(?!(?:nhip|buoc|cao|rong|dai|khung|thep|btct|be|tien|cau|van|mot|hai|ba|bon|\d|co\s+(?:cau|van|cua|mai)))[a-z]+){0,5})", m =>
            {
                var cum = goc.Substring(m.Groups[1].Index, m.Groups[1].Length).Trim();
                if (!cum.Contains(' ')) return true; // chỉ "xưởng" / "kho": để tên mặc định
                ts.Ten = char.ToUpper(cum[0], CultureInfo.InvariantCulture) + cum.Substring(1);
                Ghi("ten", ts.Ten, m); return true;
            });

            // ── ghép nhịp / bề rộng ──
            if (ts.Nhip == null)
            {
                if (nhipDon is double l)
                {
                    int n = soNhipDem ?? (ts.BeRong is double w && Math.Abs(w / l - Math.Round(w / l)) < 1e-6 ? (int)Math.Round(w / l) : 1);
                    ts.Nhip = Enumerable.Repeat(l, n).ToList();
                    if (ts.BeRong is double w2 && Math.Abs(w2 - l * n) > 1)
                        tb.CanhBao("nhip", $"Bề rộng {ThongSoNhanh.M(w2)} m không chia hết cho nhịp {ThongSoNhanh.M(l)} m: lấy {n} nhịp × {ThongSoNhanh.M(l)} = {ThongSoNhanh.M(l * n)} m.");
                }
                else if (soNhipDem is int n && ts.BeRong is double w)
                {
                    ts.Nhip = Enumerable.Repeat(Math.Round(w / n), n).ToList();
                    tb.ThongTin("nhip", $"Chia bề rộng {ThongSoNhanh.M(w)} m thành {n} nhịp bằng nhau {ThongSoNhanh.M(ts.Nhip[0])} m.");
                }
                else if (soNhipDem is int n2) tb.CanhBao("nhip", $"Có {n2} nhịp nhưng chưa có kích thước nhịp hoặc bề rộng nhà: hãy nhập thêm, ví dụ \"{n2} nhịp 24m\".");
            }
            if (ts.Nhip != null && ts.BeRong is double br && Math.Abs(br - ts.Nhip.Sum()) > 1)
                tb.CanhBao("nhip", $"Tổng các nhịp {ThongSoNhanh.M(ts.Nhip.Sum())} m khác bề rộng {ThongSoNhanh.M(br)} m: lấy theo nhịp.");
            if (ts.Nhip != null) ts.BeRong = ts.Nhip.Sum();

            if (caoDinhMai is double top)
            {
                if (ts.CaoDoDinhCot == null)
                {
                    double i = ts.DoDocMai ?? (ts.LoaiKhung == LoaiKhung.Btct ? 15 : 10);
                    double nua = (ts.Nhip?.Max() ?? 24000) / 2;
                    ts.CaoDoDinhCot = Math.Round((top - nua * i / 100) / 100) * 100;
                    tb.ThongTin("caoDoDinhCot", $"Mô tả cho cao đỉnh mái {ThongSoNhanh.M(top)} m: suy ra cao độ đỉnh cột ≈ {ThongSoNhanh.M(ts.CaoDoDinhCot)} m (nửa nhịp {ThongSoNhanh.M(nua)} m, dốc {ThongSoNhanh.So(i)} %).");
                }
            }

            // "cao tầng 6 m" khi chỉ có xưởng nhiều tầng (không nhắc văn phòng): là chiều cao tầng xưởng.
            if (ts.SoTangXuong is > 1 && !nhacVanPhong && ts.ChieuCaoTangVanPhong is double ctx)
            {
                ts.ChieuCaoTangXuong = ctx; ts.ChieuCaoTangVanPhong = null;
                tb.ThongTin("chieuCaoTangXuong", $"Chiều cao tầng {ThongSoNhanh.M(ctx)} m áp cho {(laVp ? "mọi tầng" : "các tầng xưởng")}.");
            }
            if (nhacVanPhong && !laVp && ts.SoTangVanPhong == null)
            {
                ts.SoTangVanPhong = 2;
                tb.ThongTin("soTangVanPhong", "Có nhắc văn phòng nhưng chưa nói số tầng: tạm lấy 2 tầng.");
            }
            if (ts.ViTriVanPhong != null && !nhacVanPhong && ts.SoTangVanPhong is null or 0)
                tb.CanhBao("viTriVanPhong", "Có \"đầu hồi\" nhưng không nhắc văn phòng: bỏ qua vị trí văn phòng.");
            if (ts.ChieuDaiVanPhong is double dv && ts.SoTangVanPhong is null or 0 && !nhacVanPhong) ts.ChieuDaiVanPhong = null;

            // ── phần chưa hiểu ──
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++) sb.Append(da[i] ? ' ' : s[i]);
            foreach (Match w in Regex.Matches(sb.ToString(), @"[a-z0-9]+(?:[.,][0-9]+)?"))
                if (!TuPhu.Contains(w.Value)) kq.ChuaHieu.Add(goc.Substring(w.Index, w.Length));
            if (kq.ChuaHieu.Count > 0)
                tb.CanhBao("moTa", $"Chưa hiểu: {string.Join(", ", kq.ChuaHieu.Select(x => "\"" + x + "\""))}. Kiểm tra lại các ô hoặc nhập tay.");
            return kq;
        }

        /// <summary>Bỏ dấu tiếng Việt, đưa về chữ thường; giữ nguyên độ dài chuỗi (mỗi ký tự → một ký tự) để ánh xạ vị trí về chữ gốc.</summary>
        public static string BoDau(string goc)
        {
            var sb = new StringBuilder(goc.Length);
            foreach (char c in goc)
            {
                char r = c;
                if (c is 'đ' or 'Đ') r = 'd';
                else if (c is '×' or '*' or 'X') r = 'x';
                else if (c > 127)
                {
                    var d = c.ToString().Normalize(NormalizationForm.FormD);
                    r = d.Length > 0 && CharUnicodeInfo.GetUnicodeCategory(d[0]) != UnicodeCategory.NonSpacingMark ? d[0] : c;
                }
                sb.Append(char.ToLowerInvariant(r));
            }
            return sb.ToString();
        }

        private static double So(string s) => double.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture);

        private static int SoNguyen(string s) => s switch { "mot" => 1, "hai" => 2, "ba" => 3, "bon" => 4, "nam" => 5, _ => int.Parse(s) };

        /// <summary>Chiều dài về mm: "mm" giữ nguyên, "m" × 1000; không có đơn vị thì ≤ 200 là mét, lớn hơn là mm.</summary>
        private static double Dai(string so, string donVi)
        {
            double v = So(so);
            return donVi == "mm" ? v : donVi == "m" ? Math.Round(v * 1000) : v <= 200 ? Math.Round(v * 1000) : v;
        }
    }
}
