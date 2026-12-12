using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.DinhMuc
{
    /// <summary>Một công việc cần gán mã: mô tả kiểu dự toán, đơn vị, khối lượng, thuộc tính từ mô hình (nếu có).</summary>
    public sealed class CongViec
    {
        public int Stt { get; set; }
        public string MoTa { get; set; } = "";
        public string DonVi { get; set; } = "";
        public double? KhoiLuong { get; set; }
        /// <summary>Thuộc tính truyền thẳng từ mô hình, đè lên thuộc tính đọc từ mô tả.</summary>
        public ThuocTinhCongViec? ThuocTinh { get; set; }
        /// <summary>Mã hiệu ghi sẵn trong tệp nguồn (dự toán G8) để đối chiếu.</summary>
        public string MaHieuNguon { get; set; } = "";
        public string Nguon { get; set; } = "";
    }

    public enum TrangThaiGan
    {
        /// <summary>Đúng một mã phù hợp.</summary>
        ChacChan,
        /// <summary>Không chắc (nhiều mã ngang nhau, thiếu thông tin, mã tạm tính, so khớp gần đúng): kèm 2–3 mã gợi ý.</summary>
        CanChon,
        /// <summary>Theo từ điển người dùng đã chọn.</summary>
        NguoiDungChon,
        /// <summary>Không tìm được mã nào.</summary>
        KhongCo,
    }

    public sealed class GoiYMa
    {
        public string MaHieu { get; set; } = "";
        public string Ten { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public override string ToString() => $"{MaHieu} – {Ten}" + (GhiChu.Length > 0 ? $" ({GhiChu})" : "");
    }

    public sealed class KetQuaGan
    {
        public CongViec CongViec { get; set; } = new CongViec();
        public TrangThaiGan TrangThai { get; set; } = TrangThaiGan.KhongCo;
        public MaDinhMuc? Ma { get; set; }
        public List<GoiYMa> GoiY { get; } = new List<GoiYMa>();
        public string LyDo { get; set; } = "";
        public ThuocTinhCongViec ThuocTinh { get; set; } = new ThuocTinhCongViec();
        /// <summary>Hệ số đổi khối lượng công việc sang đơn vị định mức (m3 → 100m3: 0,01); null nếu không đổi được.</summary>
        public double? HeSoDonVi { get; set; }
        public double? KhoiLuongDinhMuc => CongViec.KhoiLuong != null && HeSoDonVi != null ? CongViec.KhoiLuong * HeSoDonVi : null;
        public string MaHieu => Ma?.MaHieu ?? "";
    }

    /// <summary>
    /// Gán mã hiệu định mức cho công việc: (1) từ điển người dùng; (2) luật từ khoá chọn họ công việc cụ thể nhất;
    /// (3) điều kiện thuộc tính (cấp đất, chiều rộng, chiều cao, đường kính, cách thi công…) lọc đúng lớp;
    /// còn nhiều mã hoặc mã tạm tính → <see cref="TrangThaiGan.CanChon"/> kèm gợi ý; (4) không luật nào khớp → so khớp gần đúng để gợi ý.
    /// </summary>
    public sealed class GanMaDinhMuc
    {
        public const string TenTuDien = "tu_dien_dinh_muc.csv";
        /// <summary>Ngưỡng so khớp gần đúng để đưa ra gợi ý khi không luật nào khớp.</summary>
        public const double NguongGanDung = 0.5;
        private readonly BangTraDinhMuc _bang;
        private readonly Dictionary<string, string> _tuDien;

        public GanMaDinhMuc(BangTraDinhMuc bang, Dictionary<string, string>? tuDien = null)
        {
            _bang = bang;
            _tuDien = tuDien ?? new Dictionary<string, string>();
        }

        public BangTraDinhMuc Bang => _bang;

        /// <summary>Khoá từ điển: mô tả chuẩn hoá, giữ phép so sánh ("≤18" khác "&gt;18").</summary>
        public static string KhoaTuDien(string moTa) =>
            VanBan.ChuanHoa(ThuocTinhCongViec.ChuanBiChuoi(moTa).Replace("≤", " le ").Replace("≥", " ge ").Replace("<", " lt ").Replace(">", " gt "));

        private static readonly Regex RxCotThep = new Regex(@"c[ốố]t\s*th[ée]p", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// Chuẩn hoá mô tả để so luật. "cốt thép" và "cột thép" cùng bỏ dấu thành "cot thep", nên "cốt thép" được đổi trước
        /// thành từ riêng "cotthep" (luật cốt thép dùng "cotthep", luật kết cấu thép dùng "cot").
        /// </summary>
        public static string ChuanHoaMoTa(string moTa) =>
            VanBan.ChuanHoa(RxCotThep.Replace((moTa ?? "").Normalize(NormalizationForm.FormC), "cotthep"));

        private sealed class UngVien
        {
            public MaDinhMuc Ma = null!;
            public double DiemLuat;
            public int Thoa;
            public List<string> Thieu = new List<string>();
            public string ViPham = "";
        }

        public KetQuaGan Gan(CongViec cv)
        {
            var kq = new KetQuaGan { CongViec = cv, ThuocTinh = ThuocTinhCongViec.DocMoTa(cv.MoTa).Gop(cv.ThuocTinh) };

            if (_tuDien.TryGetValue(KhoaTuDien(cv.MoTa), out var maChon) && _bang.TheoMa(maChon) is MaDinhMuc mc)
            {
                Dat(kq, mc, TrangThaiGan.NguoiDungChon, "theo từ điển người dùng");
                return kq;
            }

            var t = ChuanHoaMoTa(cv.MoTa);
            var tatCa = new List<UngVien>();
            foreach (var m in _bang.Ma)
            {
                var diem = KhopVatTu.DiemLuat(m.Luat, t);
                if (diem <= 0) continue;
                tatCa.Add(DanhGia(m, diem, kq.ThuocTinh, cv.DonVi));
            }
            var hop = tatCa.Where(u => u.ViPham.Length == 0)
                .OrderByDescending(u => u.DiemLuat).ThenBy(u => u.Thieu.Count).ThenByDescending(u => u.Thoa).ThenBy(u => u.Ma.MaHieu, StringComparer.Ordinal).ToList();

            if (hop.Count == 0)
            {
                if (tatCa.Count > 0)
                {
                    // Họ công việc đúng nhưng mọi lớp đều trái điều kiện (ví dụ cao 40m mà bảng chỉ có ≤28m).
                    foreach (var u in tatCa.OrderByDescending(u => u.DiemLuat).ThenBy(u => u.Ma.MaHieu, StringComparer.Ordinal).Take(3))
                        kq.GoiY.Add(GoiY(u.Ma, u.ViPham));
                    kq.TrangThai = TrangThaiGan.CanChon;
                    kq.LyDo = "không mã nào thoả điều kiện: " + tatCa.OrderByDescending(u => u.DiemLuat).First().ViPham;
                    return kq;
                }
                GoiYGanDung(kq, t);
                return kq;
            }

            var max = hop[0].DiemLuat;
            var dau = hop.Where(u => u.DiemLuat == max).ToList();
            var du = dau.Where(u => u.Thieu.Count == 0).ToList();
            UngVien? chon = dau.Count == 1 ? dau[0] : du.Count == 1 ? du[0] : null;

            if (chon != null)
            {
                if (chon.Ma.LaTamTinh)
                {
                    kq.TrangThai = TrangThaiGan.CanChon;
                    kq.GoiY.Add(GoiY(chon.Ma, "tạm tính"));
                    foreach (var g in chon.Ma.GoiY.Select(_bang.TheoMa).Where(x => x != null).Take(2)) kq.GoiY.Add(GoiY(g!, "vận dụng"));
                    kq.LyDo = "mã tạm tính, định mức không có mã riêng: kỹ sư chọn mã vận dụng hoặc giữ tạm tính";
                    kq.HeSoDonVi = HeSoDonVi(cv.DonVi, chon.Ma.DonVi);
                    return kq;
                }
                var lyDo = chon.Thieu.Count > 0 ? "mô tả chưa ghi " + string.Join(", ", chon.Thieu) + "; bảng tra chỉ có một mã phù hợp" : "";
                Dat(kq, chon.Ma, TrangThaiGan.ChacChan, lyDo);
                return kq;
            }

            kq.TrangThai = TrangThaiGan.CanChon;
            var thieu = dau.SelectMany(u => u.Thieu).Distinct().ToList();
            kq.LyDo = thieu.Count > 0
                ? "mô tả chưa ghi " + string.Join(", ", thieu.Select(TenThuocTinh)) + $" ({dau.Count} mã phù hợp)"
                : $"{dau.Count} mã khớp ngang nhau";
            foreach (var u in dau.Take(3)) kq.GoiY.Add(GoiY(u.Ma, string.Join(", ", u.Ma.DieuKien.Where(d => u.Thieu.Contains(d.ThuocTinh)).Select(d => d.ToString()))));
            return kq;
        }

        private UngVien DanhGia(MaDinhMuc m, double diem, ThuocTinhCongViec tt, string donVi)
        {
            var u = new UngVien { Ma = m, DiemLuat = diem };
            foreach (var dk in m.DieuKien)
            {
                if (dk.GiaTri != null)
                {
                    if (!tt.Chu.TryGetValue(dk.ThuocTinh, out var v)) { u.Thieu.Add(dk.ThuocTinh); continue; }
                    if (dk.GiaTri.Contains(v)) u.Thoa++;
                    else { u.ViPham = $"{TenThuocTinh(dk.ThuocTinh)} = {v}, mã {m.MaHieu} cần {string.Join("|", dk.GiaTri)}"; return u; }
                }
                else if (dk.Khoang != null)
                {
                    if (!tt.So.TryGetValue(dk.ThuocTinh, out var k)) { u.Thieu.Add(dk.ThuocTinh); continue; }
                    if (k.NamTrong(dk.Khoang)) u.Thoa++;
                    else if (k.RoiNhau(dk.Khoang)) { u.ViPham = $"{TenThuocTinh(dk.ThuocTinh)} {k}, mã {m.MaHieu} cần {dk.Khoang}"; return u; }
                    else u.Thieu.Add(dk.ThuocTinh);
                }
            }
            if (donVi.Trim().Length > 0 && HeSoDonVi(donVi, m.DonVi) == null)
                u.ViPham = $"đơn vị '{donVi}' không đổi được sang '{m.DonVi}' của mã {m.MaHieu}";
            return u;
        }

        private void GoiYGanDung(KetQuaGan kq, string t)
        {
            var xep = _bang.Ma.Select(m => (Ma: m, Diem: Math.Max(VanBan.DoGiong(t, m.ChuoiGanDung), 0.85 * VanBan.TyLeTuChung(t, m.ChuoiGanDung))))
                .OrderByDescending(x => x.Diem).ThenBy(x => x.Ma.MaHieu, StringComparer.Ordinal).Take(3).Where(x => x.Diem >= NguongGanDung).ToList();
            if (xep.Count == 0) { kq.TrangThai = TrangThaiGan.KhongCo; kq.LyDo = "không có mã nào trong bảng tra"; return; }
            kq.TrangThai = TrangThaiGan.CanChon;
            kq.LyDo = "không luật nào khớp, gợi ý theo so khớp gần đúng";
            foreach (var x in xep) kq.GoiY.Add(GoiY(x.Ma, $"giống {x.Diem:0.00}"));
        }

        private void Dat(KetQuaGan kq, MaDinhMuc m, TrangThaiGan tt, string lyDo)
        {
            kq.Ma = m;
            kq.TrangThai = tt;
            kq.LyDo = lyDo;
            kq.HeSoDonVi = HeSoDonVi(kq.CongViec.DonVi, m.DonVi);
        }

        private static GoiYMa GoiY(MaDinhMuc m, string ghiChu) => new GoiYMa { MaHieu = m.MaHieu, Ten = m.Ten, GhiChu = ghiChu };

        public static string TenThuocTinh(string t) => t switch
        {
            "cap_dat" => "cấp đất", "rong" => "chiều rộng", "sau" => "chiều sâu", "cao" => "chiều cao", "td" => "tiết diện",
            "d" => "đường kính", "day" => "chiều dày", "gau" => "dung tích gầu", "tai" => "tải trọng xe", "cu_ly" => "cự ly",
            "k" => "độ chặt K", "mac" => "mác bê tông", "mac_vua" => "mác vữa", "thi_cong" => "cách thi công bê tông (bơm/trộn tại chỗ)",
            "vk" => "loại ván khuôn", "cot_thep" => "loại cột thép (tổ hợp/thép hình)", "khau_do" => "khẩu độ", "vi_tri" => "trong/ngoài nhà",
            _ => t,
        };

        private static readonly Regex RxDonVi = new Regex(@"^\s*(\d+(?:[.,]\d+)?)?\s*(.*?)\s*$", RegexOptions.Compiled);

        /// <summary>Hệ số nhân khối lượng theo đơn vị <paramref name="tu"/> để ra khối lượng theo đơn vị định mức <paramref name="den"/>; null nếu không đổi được.</summary>
        public static double? HeSoDonVi(string tu, string den)
        {
            if (string.IsNullOrWhiteSpace(tu)) return null;
            var (a, ua) = TachDonVi(tu);
            var (b, ub) = TachDonVi(den);
            double? hs = ua == ub ? 1 : (ua, ub) switch { ("tấn", "kg") => 1000, ("kg", "tấn") => 0.001, ("bộ", "cái") or ("cái", "bộ") => 1, _ => null };
            return hs == null ? null : hs * a / b;
        }

        private static (double HeSo, string DonVi) TachDonVi(string s)
        {
            var t = s.Trim().ToLowerInvariant().Replace("³", "3").Replace("²", "2").Replace(" ", "");
            t = Regex.Replace(t, @"/1km$", "");
            var m = Regex.Match(t, @"^(\d+(?:[.,]\d+)?)(.*)$");
            double hs = 1;
            if (m.Success && m.Groups[2].Value.Length > 0)
            {
                hs = double.Parse(m.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
                t = m.Groups[2].Value;
            }
            return (hs, VanBan.ChuanHoaDonVi(t));
        }

        // ---------- Từ điển người dùng ----------

        public static Dictionary<string, string> DocTuDien(string thuMuc)
        {
            var d = new Dictionary<string, string>();
            var p = Path.Combine(thuMuc, TenTuDien);
            if (!File.Exists(p)) return d;
            foreach (var x in DocBang.DocDongCsv(File.ReadAllText(p, Encoding.UTF8)).Skip(1).Where(x => x.Length >= 2 && x[0].Trim().Length > 0))
                d[x[0].Trim()] = x[1].Trim();
            return d;
        }

        public static void GhiTuDien(string thuMuc, Dictionary<string, string> d)
        {
            Directory.CreateDirectory(thuMuc);
            var sb = new StringBuilder("khoa,ma_hieu\n");
            foreach (var kv in d.OrderBy(k => k.Key, StringComparer.Ordinal)) sb.Append(KhoGia.Csv(kv.Key)).Append(',').Append(KhoGia.Csv(kv.Value)).Append('\n');
            KhoGia.GhiUtf8Bom(Path.Combine(thuMuc, TenTuDien), sb.ToString());
        }
    }
}
