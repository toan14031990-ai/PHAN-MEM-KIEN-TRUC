using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Loại thuế của một cột giá.</summary>
    public enum LoaiThue { KhongRo, TruocThue, SauThue }

    /// <summary>Vai trò các cột đã nhận ra trong một bảng công bố giá (chỉ số cột từ 0, -1 nếu không có).</summary>
    public sealed class CauTrucBang
    {
        public int DongTieuDe { get; set; }
        public int DongDuLieuDau { get; set; }
        public int CotStt { get; set; } = -1;
        public int CotTen { get; set; } = -1;
        public int CotQuyCach { get; set; } = -1;
        public int CotDonVi { get; set; } = -1;
        public int CotGhiChu { get; set; } = -1;
        /// <summary>Cột mã hiệu vật tư của nguồn (ví dụ bảng đơn giá của phần mềm cũ: "V0001", mã G8…).</summary>
        public int CotMaHieu { get; set; } = -1;
        public List<CotGia> CotGia { get; } = new List<CotGia>();
    }

    public sealed class CotGia
    {
        public int Cot { get; set; }
        public string Nhan { get; set; } = "";
        public string KhuVuc { get; set; } = "";
        public LoaiThue Thue { get; set; }
        /// <summary>Hệ số nhân (1000 nếu cột ghi đơn vị nghìn đồng).</summary>
        public double HeSo { get; set; } = 1;
    }

    /// <summary>Kết quả đọc một tệp công bố giá, trước khi khớp vật tư.</summary>
    public sealed class KetQuaNhanDien
    {
        public List<DongGia> Dong { get; } = new List<DongGia>();
        public List<DongBoQua> BoQua { get; } = new List<DongBoQua>();
        public List<string> CanhBao { get; } = new List<string>();
        public string? KyTimThay { get; set; }
        /// <summary>Số dòng có nội dung đã đọc trong vùng dữ liệu (không tính tiêu đề, dòng trống).</summary>
        public int SoDongDoc { get; set; }
        public int SoDongNhom { get; set; }
        public List<string> MoTaBang { get; } = new List<string>();
    }

    /// <summary>
    /// Nhận diện bảng công bố giá vật liệu của Sở Xây dựng: tìm dòng tiêu đề, gán vai trò cột (STT, tên, quy cách, đơn vị,
    /// các cột giá theo khu vực và trước/sau thuế, ghi chú), đi qua các dòng dữ liệu, giữ ngữ cảnh nhóm (I. XI MĂNG › Xi măng Bỉm Sơn)
    /// và sinh một <see cref="DongGia"/> cho mỗi cặp (vật liệu, khu vực).
    /// </summary>
    public static class NhanDienCongBoGia
    {
        private static readonly Regex RxLaMa = new Regex(@"^(?=[ivxlc]+\.?$)[ivxlc]+\.?$|^[a-h]\.?$");
        private static readonly Regex RxTruocThue = new Regex(@"chua\s*(co|bao gom|tinh|gom)?\s*(thue|vat|gtgt)|truoc thue|khong (bao gom|co|gom) (thue|vat)|chua vat");
        private static readonly Regex RxSauThue = new Regex(@"(da|co)\s*(bao gom|gom|co|tinh)?\s*(thue|vat|gtgt)|sau thue|bao gom (thue|vat)");
        private static readonly Regex RxNghinDong = new Regex(@"(1\.?000|nghin|ngan)\s*(d|dong|vnd)\b");
        private static readonly HashSet<string> TuBoKhuVuc = new HashSet<string>
        {
            "gia", "don", "ban", "chua", "co", "da", "bao", "gom", "tinh", "thue", "vat", "gtgt", "tri", "tang", "vnd", "d",
            "truoc", "sau", "tai", "vlxd",
        };

        private static readonly string[][] CumBoKhuVuc =
        {
            new[] { "den", "chan", "cong", "trinh" }, new[] { "noi", "san", "xuat" }, new[] { "binh", "quan" },
            new[] { "dia", "ban" },
        };

        public static KetQuaNhanDien NhanDien(IEnumerable<BangO> cacBang, string tenTep)
        {
            var kq = new KetQuaNhanDien();
            var bangs = cacBang.ToList();
            kq.KyTimThay = KyCongBo.TimTrongVanBan(tenTep)
                ?? bangs.Select(b => KyCongBo.TimTrongVanBan(b.Ten + " " + VanBanDau(b))).FirstOrDefault(k => k != null);
            var thueMacDinh = ThueToanVanBan(bangs);
            bool daCanhBaoThue = false;
            int id = 0;

            foreach (var b in bangs)
            {
                var ct = TimCauTruc(b);
                if (ct == null)
                {
                    if (b.Dong.Any(d => d.Any(o => VanBan.GonO(o).Length > 0)))
                        kq.CanhBao.Add($"Trang tính '{b.Ten}': không thấy dòng tiêu đề có cột Tên và Đơn vị, bỏ qua.");
                    continue;
                }
                if (ct.CotGia.Count == 0) { kq.CanhBao.Add($"Trang tính '{b.Ten}': không thấy cột giá, bỏ qua."); continue; }
                foreach (var c in ct.CotGia.Where(c => c.Thue == LoaiThue.KhongRo))
                {
                    c.Thue = thueMacDinh == LoaiThue.KhongRo ? LoaiThue.TruocThue : thueMacDinh;
                    if (thueMacDinh == LoaiThue.KhongRo && !daCanhBaoThue)
                    {
                        kq.CanhBao.Add("Tệp không ghi rõ giá trước hay sau thuế GTGT; tạm coi là giá CHƯA thuế (thông lệ công bố giá). Hãy kiểm tra lại.");
                        daCanhBaoThue = true;
                    }
                }
                kq.MoTaBang.Add(MoTa(b, ct));
                DocDuLieu(b, ct, tenTep, kq, ref id);
            }
            return kq;
        }

        private static string VanBanDau(BangO b) =>
            string.Join(" ", Enumerable.Range(0, Math.Min(12, b.Dong.Count)).SelectMany(r => Enumerable.Range(0, b.SoCot).Select(c => b.Chu(r, c))));

        private static LoaiThue ThueToanVanBan(List<BangO> bangs)
        {
            foreach (var b in bangs)
                foreach (var d in b.Dong)
                    foreach (var o in d)
                    {
                        var t = VanBan.BoDau(VanBan.GonO(o));
                        if (t.Length < 8 || !(t.Contains("gia") || t.Contains("thue") || t.Contains("vat"))) continue;
                        if (RxTruocThue.IsMatch(t)) return LoaiThue.TruocThue;
                        if (RxSauThue.IsMatch(t) && !t.StartsWith("gia co vat") && t.Length > 20) return LoaiThue.SauThue;
                    }
            return LoaiThue.KhongRo;
        }

        /// <summary>Tìm dòng tiêu đề và vai trò cột của bảng; null nếu không thấy.</summary>
        public static CauTrucBang? TimCauTruc(BangO b)
        {
            int soCot = b.SoCot;
            for (int r = 0; r < Math.Min(b.Dong.Count, 80); r++)
            {
                var nhan = Enumerable.Range(0, soCot).Select(c => VanBan.ChuanHoa(VanBan.GonO(b.OGop(r, c)))).ToArray();
                int cTen = Array.FindIndex(nhan, LaCotTen);
                int cDv = Array.FindIndex(nhan, LaCotDonVi);
                if (cTen < 0 || cDv < 0 || cTen == cDv) continue;

                // Các dòng tiêu đề con: không có số lớn, ô cột Tên trống (do gộp dọc), có từ 2 ô trở lên.
                int cuoi = r;
                for (int r2 = r + 1; r2 < Math.Min(b.Dong.Count, r + 4); r2++)
                {
                    var o = Enumerable.Range(0, soCot).Select(c => b.Chu(r2, c)).ToArray();
                    var khac = o.Where(x => x.Length > 0).ToList();
                    if (khac.Count > 0 && khac.All(x => Regex.IsMatch(x, @"^\(?\d{1,2}\)?$|^\(\d+\)\s*=")) ) { cuoi = r2; break; }
                    if (o.Any(x => VanBan.DocSo(x) is double v && v >= 100)) break;
                    if (o[cTen].Length > 0 || khac.Count < 2) break;
                    cuoi = r2;
                }
                var ct = new CauTrucBang { DongTieuDe = r, DongDuLieuDau = cuoi + 1, CotTen = cTen, CotDonVi = cDv };
                var nhanDay = Enumerable.Range(0, soCot).Select(c =>
                    string.Join(" ", Enumerable.Range(r, cuoi - r + 1)
                        .Select(rr => VanBan.GonO(b.OGop(rr, c)))
                        .Where(x => x.Length > 0 && !Regex.IsMatch(x, @"^\(?\d{1,2}\)?$")).Distinct())).ToArray();

                for (int c = 0; c < soCot; c++)
                {
                    if (c == cTen || c == cDv) continue;
                    var n = VanBan.ChuanHoa(nhanDay[c]);
                    if (n.Length == 0) continue;
                    if (ct.CotStt < 0 && c < cTen && Regex.IsMatch(n, @"^(stt|tt|so tt|so thu tu)\b")) ct.CotStt = c;
                    else if (ct.CotMaHieu < 0 && Regex.IsMatch(n, @"^(ma hieu|ma vat tu|ma vt|ma vl|ma vat lieu|ma so|ma)\b|^ma_hieu|^mahieu"))
                        ct.CotMaHieu = c;
                    else if (Regex.IsMatch(n, @"\bgia\b|\bdon gia\b") && !n.StartsWith("ghi chu") && !n.Contains("gia tri su dung"))
                        ct.CotGia.Add(TaoCotGia(c, nhanDay[c]));
                    else if (ct.CotQuyCach < 0 && Regex.IsMatch(n, @"quy cach|tieu chuan|thong so|ky thuat|kich thuoc|chung loai|dac tinh"))
                        ct.CotQuyCach = c;
                    else if (ct.CotGhiChu < 0 && Regex.IsMatch(n, @"ghi chu|nha san xuat|xuat xu|nguon|noi san xuat|nha cung cap|don vi cung cap|dia diem|cung cap|thuong hieu|hang san xuat"))
                        ct.CotGhiChu = c;
                }
                if (ct.CotStt < 0 && cTen > 0) ct.CotStt = 0;

                // Không có nhãn "giá": lấy các cột sau cột đơn vị có số trong ít nhất 30% dòng dữ liệu.
                if (ct.CotGia.Count == 0)
                {
                    int tong = Math.Max(1, b.Dong.Count - ct.DongDuLieuDau);
                    for (int c = Math.Max(cTen, cDv) + 1; c < soCot; c++)
                    {
                        if (c == ct.CotGhiChu || c == ct.CotQuyCach) continue;
                        int soSo = Enumerable.Range(ct.DongDuLieuDau, b.Dong.Count - ct.DongDuLieuDau).Count(rr => VanBan.DocSo(b.O(rr, c)) is double v && v > 0);
                        if (soSo >= 0.3 * tong) ct.CotGia.Add(TaoCotGia(c, nhanDay[c]));
                    }
                }
                return ct;
            }
            return null;
        }

        private static bool LaCotTen(string n) =>
            Regex.IsMatch(n, @"^(ten|danh muc|loai vat lieu|vat lieu|chung loai vat lieu|noi dung)\b|\bten (vat lieu|hang|loai|vat tu|san pham|vlxd|thiet bi)");

        private static bool LaCotDonVi(string n) => Regex.IsMatch(n, @"^(don vi|dvt|dv tinh|dv)\b|^don vi tinh");

        private static CotGia TaoCotGia(int c, string nhan)
        {
            var t = VanBan.BoDau(nhan);
            var thue = RxTruocThue.IsMatch(t) ? LoaiThue.TruocThue : RxSauThue.IsMatch(t) ? LoaiThue.SauThue : LoaiThue.KhongRo;
            return new CotGia { Cot = c, Nhan = nhan, Thue = thue, KhuVuc = KhuVuc(nhan), HeSo = RxNghinDong.IsMatch(t) ? 1000 : 1 };
        }

        /// <summary>Lấy tên khu vực từ nhãn cột giá: "Giá chưa VAT tại TP. Bắc Ninh (đồng)" → "TP. Bắc Ninh".</summary>
        public static string KhuVuc(string nhan)
        {
            var s = Regex.Replace(nhan, @"\([^)]*\)", m =>
            {
                var t = VanBan.BoDau(m.Value);
                return Regex.IsMatch(t, @"thue|vat|dong|vnd|\bd\b|gtgt|/") ? " " : m.Value;
            });
            s = Regex.Replace(s, @"(?i)(nghìn|ngàn)?\s*đồng\s*/\s*\S+|\bđ/\S+|\bVNĐ\b|\bVND\b", " ");
            s = Regex.Replace(s, @"(?i)\bđồng\b\s*$", " ");
            var tu = Regex.Split(s, @"[\s,;:]+").Where(w => w.Length > 0).ToList();
            // Bỏ các cụm mô tả điều kiện giao hàng: "đến chân công trình", "tại nơi sản xuất", "trung tâm"…
            foreach (var cum in CumBoKhuVuc)
                for (int i = 0; i + cum.Length <= tu.Count; i++)
                    if (Enumerable.Range(0, cum.Length).All(j => VanBan.BoDau(tu[i + j]) == cum[j])) { tu.RemoveRange(i, cum.Length); i--; }
            var giu = tu.Where(w => !TuBoKhuVuc.Contains(VanBan.BoDau(w).Trim('.', '-', '/'))).ToList();
            var kq = string.Join(" ", giu).Trim(' ', '-', '/', '.', ':');
            return kq;
        }

        private static string MoTa(BangO b, CauTrucBang ct)
        {
            string cot(int c) => c < 0 ? "–" : ((char)('A' + Math.Min(c, 25))).ToString();
            var gia = string.Join(", ", ct.CotGia.Select(g => $"{cot(g.Cot)} [{(g.KhuVuc.Length > 0 ? g.KhuVuc : "chung")}, {(g.Thue == LoaiThue.SauThue ? "có thuế" : "chưa thuế")}{(g.HeSo != 1 ? ", ×1000" : "")}]"));
            return $"'{b.Ten}': tiêu đề dòng {b.DongGoc(ct.DongTieuDe)}, dữ liệu từ dòng {b.DongGoc(ct.DongDuLieuDau)}; STT {cot(ct.CotStt)}, tên {cot(ct.CotTen)}, quy cách {cot(ct.CotQuyCach)}, đơn vị {cot(ct.CotDonVi)}, ghi chú {cot(ct.CotGhiChu)}, mã hiệu {cot(ct.CotMaHieu)}; giá {gia}";
        }

        private static readonly Regex RxCanNguCanh = new Regex(@"^(loai|co|kich thuoc|kt|duong kinh|day|mac|d\d|phi|\d|cb\d|sd\d|pcb|pc\d|m\d|b\d)", RegexOptions.Compiled);

        private static void DocDuLieu(BangO b, CauTrucBang ct, string tenTep, KetQuaNhanDien kq, ref int id)
        {
            string nhom1 = "", nhom2 = "";
            int soCotDuLieu = b.SoCot;
            for (int r = ct.DongDuLieuDau; r < b.Dong.Count; r++)
            {
                string stt = ct.CotStt >= 0 ? b.Chu(r, ct.CotStt) : "";
                string ten = b.Chu(r, ct.CotTen);
                string qc = ct.CotQuyCach >= 0 ? b.Chu(r, ct.CotQuyCach) : "";
                string dv = b.Chu(r, ct.CotDonVi);
                string gc = ct.CotGhiChu >= 0 ? b.Chu(r, ct.CotGhiChu) : "";
                string mh = ct.CotMaHieu >= 0 ? b.Chu(r, ct.CotMaHieu) : "";
                var gia = ct.CotGia.Select(c => (Cot: c, Chu: b.Chu(r, c.Cot), So: VanBan.DocSo(b.O(r, c.Cot)))).ToList();
                bool coNoiDung = Enumerable.Range(0, soCotDuLieu).Any(c => b.Chu(r, c).Length > 0);
                if (!coNoiDung) continue;
                kq.SoDongDoc++;
                string nguon = $"{tenTep} › {b.Ten} › dòng {b.DongGoc(r)}";

                if (ten.Length == 0 && Enumerable.Range(0, soCotDuLieu).Count(c => b.Chu(r, c).Length > 0) == 1 && stt.Length > 0 && VanBan.DocSo(stt) == null)
                    ten = stt; // dòng nhóm gộp ô, chữ nằm ở cột STT

                bool coGia = gia.Any(g => g.So is double v && v > 0);
                if (!coGia)
                {
                    var chuGia = gia.Where(g => g.Chu.Length > 0 && g.So == null).Select(g => g.Chu).FirstOrDefault();
                    if (chuGia != null && ten.Length > 0)
                    {
                        kq.BoQua.Add(new DongBoQua { Nguon = nguon, NoiDung = ten, LyDo = $"giá không phải số: \"{chuGia}\"" });
                        continue;
                    }
                    if (ten.Length == 0) { kq.BoQua.Add(new DongBoQua { Nguon = nguon, NoiDung = NoiDungDong(b, r), LyDo = "không có tên, không có giá" }); continue; }
                    // Dòng nhóm.
                    kq.SoDongNhom++;
                    var nhan = ten.TrimEnd(':');
                    var sttc = VanBan.BoDau(stt).Trim();
                    bool cap1 = RxLaMa.IsMatch(sttc) || Regex.IsMatch(VanBan.BoDau(nhan), @"^([ivx]+|[a-h])[\.\)]\s") || LaChuHoa(nhan);
                    if (cap1) { nhom1 = (stt.Length > 0 && nhan != stt ? stt.TrimEnd('.') + ". " : "") + nhan; nhom2 = ""; }
                    else nhom2 = nhan;
                    continue;
                }

                if (ten.Length == 0 && qc.Length == 0)
                {
                    kq.BoQua.Add(new DongBoQua { Nguon = nguon, NoiDung = NoiDungDong(b, r), LyDo = "có giá nhưng không có tên vật liệu" });
                    continue;
                }
                // Dòng vật liệu có STT riêng (cùng cấp với dòng nhóm cấp 2) thì kết thúc nhóm cấp 2.
                if (stt.Length > 0 && !ten.TrimStart().StartsWith("-") && !ten.TrimStart().StartsWith("+")) nhom2 = "";
                var tenGon = ten.Length > 0 ? ten : qc;
                if (ten.Length == 0) qc = "";
                var tenGoc = tenGon.TrimStart('-', '+', '*', '•', '–', ' ');
                var nhomGan = nhom2.Length > 0 ? nhom2 : nhom1;
                if ((tenGon != tenGoc || RxCanNguCanh.IsMatch(VanBan.ChuanHoa(tenGoc))) && nhomGan.Length > 0)
                    tenGoc = BoSoThuTu(nhomGan) + " – " + tenGoc;

                foreach (var nhomKv in gia.Where(g => g.So is double v && v > 0).GroupBy(g => g.Cot.KhuVuc))
                {
                    var dg = new DongGia
                    {
                        Id = ++id,
                        TenGoc = tenGoc,
                        TenChuan = tenGoc,
                        QuyCach = qc,
                        Nhom = string.Join(" › ", new[] { nhom1, nhom2 }.Where(x => x.Length > 0)),
                        DonVi = VanBan.ChuanHoaDonVi(dv),
                        KhuVuc = nhomKv.Key,
                        GhiChu = gc,
                        MaHieuNguon = mh,
                        Nguon = nguon,
                    };
                    foreach (var g in nhomKv)
                    {
                        var v = g.So!.Value * g.Cot.HeSo;
                        if (g.Cot.Thue == LoaiThue.SauThue) dg.GiaSauThue ??= v; else dg.GiaTruocThue ??= v;
                    }
                    if (dg.Gia is double gv && (gv < 1 || gv > 1e10))
                    {
                        kq.BoQua.Add(new DongBoQua { Nguon = nguon, NoiDung = tenGoc, LyDo = $"giá bất thường: {gv}" });
                        id--;
                        continue;
                    }
                    kq.Dong.Add(dg);
                }
            }
        }

        private static string BoSoThuTu(string nhom) => Regex.Replace(nhom, @"^\s*([IVXLC]+|[A-H]|\d+(\.\d+)*)[\.\)]\s*", "").Trim();

        private static bool LaChuHoa(string s)
        {
            var chu = s.Where(char.IsLetter).ToList();
            return chu.Count >= 4 && chu.All(char.IsUpper);
        }

        private static string NoiDungDong(BangO b, int r) =>
            string.Join(" | ", Enumerable.Range(0, b.SoCot).Select(c => b.Chu(r, c)).Where(x => x.Length > 0));
    }
}
