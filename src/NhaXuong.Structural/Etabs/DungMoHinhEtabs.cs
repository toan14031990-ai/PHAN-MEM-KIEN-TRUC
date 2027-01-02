using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.Etabs
{
    /// <summary>Dựng mô hình ETABS từ CÙNG sơ đồ tính khung ngang mà bộ giải (mốc 6) và thiết kế tiết diện (mốc 7) dùng:
    /// mỗi khung ngang đặt tại hoành độ X của nó (nút, thanh, tiết diện đã chọn, khớp, gối, tải tiêu chuẩn từng trường hợp, tổ hợp),
    /// rồi (phạm vi không gian) thêm cấu kiện dọc nhà của mô hình kết cấu Core – xà gồ, thanh chống, dầm cầu trục, giằng mái, giằng cột,
    /// xà gồ tường, dầm dọc văn phòng – liên kết khớp vào khung tại điểm chiếu lên tim cấu kiện khung (thanh khung được chia tại đó, tải chia theo).</summary>
    public sealed class DungMoHinhEtabs
    {
        private readonly LapTaiTrong _l;
        private readonly DungSoDoTinh _dsd;
        private readonly KetQuaTaiTrong _kq;
        private readonly MoHinhEtabs _m = new();
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        /// <summary>Khung đã dựng: tên, X (m), sơ đồ.</summary>
        private readonly List<(string Ten, double X, SoDoKhung Sd)> _khung = new();
        /// <summary>Điểm chia thêm trên thanh 2D: (khung, thanh) → danh sách tham số t ∈ (0, 1).</summary>
        private readonly Dictionary<(string, int), List<double>> _chia = new();
        private readonly Dictionary<(long, long, long), int> _nutTheoToaDo = new();
        /// <summary>Nút 3D tại điểm chia: (khung, thanh, t làm tròn) → id.</summary>
        private readonly Dictionary<(string, int, long), int> _nutChia = new();

        public DungMoHinhEtabs(LapTaiTrong l, DungSoDoTinh dsd, KetQuaTaiTrong kq) { _l = l; _dsd = dsd; _kq = kq; }

        /// <summary>Các sơ đồ khung phẳng đã dựng (dùng lại để tính giá trị kỳ vọng).</summary>
        public IReadOnlyList<(string Ten, double X, SoDoKhung Sd)> Khung => _khung;

        private MoHinhKetCau Kc => _l.M.KetCau;

        // ─────────────────────────────────────────── điểm gắn ───────────────────────────────────────────

        /// <summary>Điểm gắn của đầu cấu kiện dọc nhà vào khung: nút 2D có sẵn, hoặc điểm t trên thanh 2D.</summary>
        private sealed record DiemGan(string Khung, int Nut2D, int Thanh2D, double T);

        private sealed record CauKienPhu(string Nhom, string MaKc, TietDienKc Td, DiemGan A, DiemGan B, bool XoayTrucManh);

        private readonly List<CauKienPhu> _phu = new();
        private int _boQua;
        private readonly Dictionary<string, int> _boQuaTheoNhom = new();
        private readonly List<string> _viDuBoQua = new();

        /// <summary>Tìm điểm gắn trên khung tại (y, z) m: nút gần trong tolNut, nếu không thì hình chiếu lên thanh gần nhất trong tolThanh.</summary>
        private DiemGan? Gan(string khung, double y, double z, double tolNut, double tolThanh, Func<ThanhTinh, bool>? loc = null)
        {
            var sd = _khung.First(k => k.Ten == khung).Sd.SoDo;
            var nut = sd.Nut.Select(n => (n, d: Math.Sqrt((n.Y - y) * (n.Y - y) + (n.Z - z) * (n.Z - z)))).OrderBy(x => x.d).First();
            if (loc == null && nut.d <= tolNut) return new DiemGan(khung, nut.n.So, -1, 0);
            DiemGan? tot = null; double dMin = double.MaxValue;
            foreach (var t in sd.Thanh)
            {
                if (loc != null && !loc(t)) continue;
                var a = sd.Nut[t.NutDau]; var b = sd.Nut[t.NutCuoi];
                double dy = b.Y - a.Y, dz = b.Z - a.Z, l2 = dy * dy + dz * dz, L = Math.Sqrt(l2);
                double tt = ((y - a.Y) * dy + (z - a.Z) * dz) / l2;
                if (tt < -tolThanh / L || tt > 1 + tolThanh / L) continue; // ngoài đầu thanh: gắn vào nút đầu nếu đủ gần
                tt = Math.Max(0, Math.Min(1, tt));
                double qy = a.Y + tt * dy, qz = a.Z + tt * dz, d = Math.Sqrt((y - qy) * (y - qy) + (z - qz) * (z - qz));
                if (d < dMin) { dMin = d; tot = new DiemGan(khung, -1, t.So, tt); }
            }
            if (tot == null || dMin > tolThanh) return null;
            var th = sd.Thanh[tot.Thanh2D];
            double len = sd.ChieuDai(th);
            if (tot.T * len < 0.05) return new DiemGan(khung, th.NutDau, -1, 0);
            if ((1 - tot.T) * len < 0.05) return new DiemGan(khung, th.NutCuoi, -1, 0);
            return tot;
        }

        /// <summary>Khung gần hoành độ x (m) nhất trong 1 m; nếu có hai khung (cột đôi khe nhiệt) chọn khung gần phía đầu kia của cấu kiện.</summary>
        private string? KhungTai(double x, double xDauKia)
        {
            var ds = _khung.Where(k => Math.Abs(k.X - x) <= 1.0).ToList();
            if (ds.Count == 0) return null;
            return ds.OrderBy(k => Math.Abs(k.X - xDauKia)).First().Ten;
        }

        private void ThemPhu(string nhom, string ma, TietDienKc td, double x0, double y0, double z0, double x1, double y1, double z1,
            double tolNut = 0.15, double tolThanh = 1.2, bool xoay = false, Func<ThanhTinh, bool>? loc = null)
        {
            string? ka = KhungTai(x0, x1), kb = KhungTai(x1, x0);
            DiemGan? a = ka == null ? null : Gan(ka, y0, z0, tolNut, tolThanh, loc);
            DiemGan? b = kb == null ? null : Gan(kb, y1, z1, tolNut, tolThanh, loc);
            if (a == null || b == null || (ka == kb && a == b))
            {
                _boQua++; _boQuaTheoNhom[nhom] = _boQuaTheoNhom.TryGetValue(nhom, out var n) ? n + 1 : 1;
                if (_viDuBoQua.Count < 6) _viDuBoQua.Add($"{nhom} {ma} ({x0:0.###}; {y0:0.###}; {z0:0.###}) → ({x1:0.###}; {y1:0.###}; {z1:0.###}): {(a == null ? $"đầu 1 {(ka == null ? "không có khung" : "không gần thanh nào của khung " + ka)}" : b == null ? $"đầu 2 {(kb == null ? "không có khung" : "không gần thanh nào của khung " + kb)}" : "hai đầu trùng nhau")}");
                return;
            }
            _phu.Add(new CauKienPhu(nhom, ma, td, a, b, xoay));
            foreach (var g in new[] { a, b })
                if (g.Thanh2D >= 0)
                {
                    if (!_chia.TryGetValue((g.Khung, g.Thanh2D), out var ls)) _chia[(g.Khung, g.Thanh2D)] = ls = new List<double>();
                    ls.Add(g.T);
                }
        }

        /// <summary>Các khoang giữa hai khung liên tiếp (bỏ khe nhiệt &lt; 1,5 m), hoành độ m.</summary>
        private List<(double X0, double X1)> Khoang()
        {
            var xs = _khung.Select(k => k.X).Distinct().OrderBy(x => x).ToList();
            var ds = new List<(double, double)>();
            for (int i = 0; i + 1 < xs.Count; i++)
                if (xs[i + 1] - xs[i] >= 1.5) ds.Add((xs[i], xs[i + 1]));
            return ds;
        }

        // ─────────────────────────────────────────── dựng ───────────────────────────────────────────

        public MoHinhEtabs Dung(PhamViEtabs phamVi)
        {
            _m.PhamVi = phamVi;
            _m.Ten = _l.M.CongTrinh.ThongTin.Ten;
            foreach (var t in _l.M.LuoiTruc.TrucNgang) _m.TrucX.Add((t.Ten, t.ToaDo / 1000));
            foreach (var t in _l.M.LuoiTruc.TrucDoc) _m.TrucY.Add((t.Ten, t.ToaDo / 1000));

            foreach (var ten in _dsd.TenKhung)
            {
                var sd = _dsd.Dung(ten);
                _khung.Add((ten, sd.Khung.X, sd));
            }
            if (phamVi == PhamViEtabs.KhongGian) ThuThapCauKienPhu();

            VatLieu();
            foreach (var k in _khung) DungKhung(k.Ten, k.X, k.Sd, phamVi);
            foreach (var p in _phu) DungPhu(p);
            GopTai();
            TruongHopVaToHop();
            GhiGiaThiet(phamVi);
            return _m;
        }

        private void ThuThapCauKienPhu()
        {
            var kc = Kc;
            var khoang = Khoang();
            bool trongKhoang(double x0, double x1, out List<(double, double)> ds)
            {
                double a = Math.Min(x0, x1) - 1.0, b = Math.Max(x0, x1) + 1.0;
                ds = khoang.Where(k => k.X0 >= a && k.X1 <= b).ToList();
                return ds.Count > 0;
            }

            // Dầm cầu trục: đặt trên tim cột tại nút vai (bỏ lệch tâm λ – lệch tâm đã có trong mô men tải cầu trục của khung)
            foreach (var d in kc.DamCauTrucDs)
            {
                double z = (d.ZTren - d.TietDien.H / 2) / 1000;
                ThemPhu("DamCauTruc", d.Ma, d.TietDien, d.X0 / 1000, d.Y0 / 1000, z, d.X1 / 1000, d.Y1 / 1000, z, tolNut: 1.6, tolThanh: 1.6);
            }
            // Xà gồ mái: mỗi khoang một thanh, khớp hai đầu
            foreach (var h in kc.XaGoMaiDs)
                if (trongKhoang(h.X0 / 1000, h.X1 / 1000, out var ds))
                    foreach (var (a, b) in ds)
                        ThemPhu("XaGoMai", "XG", kc.XaGoMai, a, h.Y / 1000, h.Z / 1000, b, h.Y / 1000, h.Z / 1000, loc: t => t.Loai is "Keo" or "MaiCuaTroi");
            // Thanh chống đỉnh cột / nóc
            foreach (var t in kc.ThanhChongDs)
                ThemPhu("ThanhChong", t.Ma, t.TietDien, t.X0 / 1000, t.Y0 / 1000, t.Z0 / 1000, t.X1 / 1000, t.Y1 / 1000, t.Z1 / 1000);
            // Giằng mái, giằng cột
            foreach (var t in kc.GiangMaiDs)
                ThemPhu("GiangMai", t.Ma, t.TietDien, t.X0 / 1000, t.Y0 / 1000, t.Z0 / 1000, t.X1 / 1000, t.Y1 / 1000, t.Z1 / 1000, loc: x => x.Loai == "Keo");
            foreach (var t in kc.GiangCotDs)
                ThemPhu("GiangCot", t.Ma, t.TietDien, t.X0 / 1000, t.Y0 / 1000, t.Z0 / 1000, t.X1 / 1000, t.Y1 / 1000, t.Z1 / 1000, loc: x => x.Loai == "Cot");
            // Xà gồ tường dọc nhà: theo khoang; trục mạnh nằm ngang (chịu gió)
            var trucDoc = _l.M.LuoiTruc.TrucDoc;
            foreach (var h in kc.XaGoTuongDs.Where(h => h.DocNha))
            {
                var tr = trucDoc.FirstOrDefault(t => t.Ten == h.Mat);
                if (tr == null) continue;
                if (trongKhoang(h.S0 / 1000, h.S1 / 1000, out var ds))
                    foreach (var (a, b) in ds)
                        ThemPhu("XaGoTuong", "XGT", kc.XaGoTuong, a, tr.ToaDo / 1000, h.Z / 1000, b, tr.ToaDo / 1000, h.Z / 1000, xoay: true, loc: t => t.Loai == "Cot");
            }
            // Xà gồ tường đầu hồi: trong mặt phẳng khung đầu hồi, giữa các cột (cột biên, cột giữa, cột hồi) liên tiếp
            var trucNgang = _l.M.LuoiTruc.TrucNgang;
            foreach (var h in kc.XaGoTuongDs.Where(h => !h.DocNha))
            {
                var tr = trucNgang.FirstOrDefault(t => t.Ten == h.Mat);
                if (tr == null) continue;
                double xt = tr.ToaDo / 1000;
                var kh = _khung.Where(k => Math.Abs(k.X - xt) <= 1.0).OrderBy(k => Math.Abs(k.X - xt)).FirstOrDefault();
                if (kh.Sd == null) continue;
                var sd = kh.Sd.SoDo;
                double z = h.Z / 1000;
                var dung = sd.Thanh.Where(t => t.Loai is "Cot" or "CotHoi" or "CotVanPhong")
                    .Where(t => z >= Math.Min(sd.Nut[t.NutDau].Z, sd.Nut[t.NutCuoi].Z) - 1e-6 && z <= Math.Max(sd.Nut[t.NutDau].Z, sd.Nut[t.NutCuoi].Z) + 1e-6)
                    .Select(t =>
                    {
                        // Cột vát có tim nghiêng: lấy vị trí tim tại cao độ xà gồ
                        var a = sd.Nut[t.NutDau]; var b = sd.Nut[t.NutCuoi];
                        return Math.Abs(b.Y - a.Y) < 1e-6 ? a.Y : Math.Round(a.Y + (b.Y - a.Y) * (z - a.Z) / (b.Z - a.Z), 6);
                    }).Distinct().OrderBy(y => y).ToList();
                dung = dung.Where(y => y >= h.S0 / 1000 - 0.6 && y <= h.S1 / 1000 + 0.6).ToList();
                for (int i = 0; i + 1 < dung.Count; i++)
                    if (dung[i + 1] - dung[i] > 0.5)
                        ThemPhu("XaGoTuong", "XGH", kc.XaGoTuong, kh.X, dung[i], z, kh.X, dung[i + 1], z, xoay: true, loc: t => t.Loai is "Cot" or "CotHoi" or "CotVanPhong");
            }
            // Dầm dọc nhà của khối văn phòng (dầm theo phương ngang nhà đã nằm trong khung ngang)
            foreach (var d in kc.DamVanPhong.Where(d => Math.Abs(d.Y1 - d.Y0) < 1))
            {
                double z = (d.ZTren - d.TietDien.H / 2) / 1000;
                if (trongKhoang(d.X0 / 1000, d.X1 / 1000, out var ds))
                    foreach (var (a, b) in ds)
                        ThemPhu("DamDocVanPhong", d.Ma, d.TietDien, a, d.Y0 / 1000, z, b, d.Y0 / 1000, z, tolNut: 0.6, tolThanh: 0.6, loc: t => t.Loai is "CotVanPhong" or "Cot" or "CotHoi");
            }
        }

        /// <summary>Nút 3D tại toạ độ (m), giữ toạ độ chính xác (không làm tròn) để hình học trùng sơ đồ tính; trùng nhau khi lệch &lt; 1 µm.</summary>
        private int NutTai(double x, double y, double z)
        {
            var k = ((long)Math.Round(x * 1e6), (long)Math.Round(y * 1e6), (long)Math.Round(z * 1e6));
            if (_nutTheoToaDo.TryGetValue(k, out var id)) return id;
            id = _m.Nut.Count;
            _m.Nut.Add(new NutE { Id = id, X = x, Y = y, Z = z });
            _nutTheoToaDo[k] = id;
            return id;
        }

        private static long KhoaT(double t) => (long)Math.Round(t * 1e6);

        // ─────────────────────────────────────────── vật liệu, tiết diện ───────────────────────────────────────────

        private string _vlThep = "CCT38";
        private void VatLieu()
        {
            _m.VatLieu.Add(new VatLieuE
            {
                Ten = _vlThep, Thep = true, E = 2.1e8, U = 0.3, Gamma = 78.5, HeSoNhiet = 1.2e-5, Fy = 240000, Fu = 380000,
                GhiChu = "Thép CCT38 (TCVN 1765), E = 210000 MPa theo TCVN 5575; fy = 240, fu = 380 MPa (t ≤ 20 mm)",
            });
        }

        private string VatLieuBeTong(double eKnM2)
        {
            double eMpa = eKnM2 / 1000;
            // E theo cấp bê tông TCVN 5574:2018 Bảng 10 (nặng, đóng rắn tự nhiên)
            var bang = new (string Cap, double E, double Rbn)[] { ("B15", 24000, 11), ("B20", 27500, 15), ("B25", 30000, 18.5), ("B30", 32500, 22), ("B35", 34500, 25.5), ("B40", 36000, 29) };
            var c = bang.FirstOrDefault(b => Math.Abs(b.E - eMpa) < 1);
            string ten = c.Cap ?? $"BT-E{eMpa:0}";
            if (_m.VatLieu.All(v => v.Ten != ten))
                _m.VatLieu.Add(new VatLieuE
                {
                    Ten = ten, Thep = false, E = eKnM2, U = 0.2, Gamma = 25, HeSoNhiet = 1e-5, Fc = (c.Cap != null ? c.Rbn : eMpa / 1833) * 1000,
                    GhiChu = c.Cap != null ? $"Bê tông {c.Cap} (TCVN 5574:2018): Eb = {eMpa:0} MPa, Rbn = {c.Rbn.ToString("0.#", Iv)} MPa (ghi vào FC)" : $"Bê tông E = {eMpa:0} MPa (không khớp cấp nào trong bảng – FC ước lượng)",
                });
            return ten;
        }

        /// <summary>Tên (tiết diện, trường hợp, tổ hợp) chỉ dùng ký tự ASCII cho ETABS: × → x, Φ → D, dấu phẩy thập phân → chấm, khoảng trắng → '-', bỏ dấu.</summary>
        public static string TenAscii(string s) =>
            BoDau(s.Replace("×", "x").Replace("Φ", "D").Replace("Ống ", "ONG-").Replace("Nách ", "NACH-").Replace(',', '.').Replace(' ', '-'));

        /// <summary>Bỏ dấu tiếng Việt và ký tự ngoài ASCII (giữ khoảng trắng) – cho chú thích trong tệp .e2k.</summary>
        public static string BoDau(string s)
        {
            var n = s.Replace("×", "x").Replace("Φ", "D").Replace("γ", "gamma").Replace("ψ", "psi").Replace("≤", "<=").Replace("≥", ">=").Replace("–", "-").Replace("—", "-")
                .Replace("−", "-").Replace("±", "+/-").Replace("→", "->").Replace("λ", "lambda").Replace("°", " do").Replace("·10⁵", "e5").Replace("·", ".").Replace("²", "2").Replace("³", "3")
                .Replace("⁴", "4").Replace("⁵", "5").Replace("…", "...").Replace("α", "alpha").Replace("θ", "theta").Replace("Σ", "Sum").Replace("Δ", "Delta")
                .Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();
            foreach (var ch in n)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
                char c = ch == 'đ' ? 'd' : ch == 'Đ' ? 'D' : ch;
                if (c < 128 && c != '"') sb.Append(c); else if (c >= 128) sb.Append('?');
            }
            return sb.ToString();
        }

        private string TietDien(TietDienKc t, double eKnM2, string nguon)
        {
            bool thep = t.VatLieu == VatLieuKc.Thep && t.Dang != DangTietDien.ChuNhat;
            string vl = thep ? _vlThep : VatLieuBeTong(eKnM2 > 0 ? eKnM2 : t.E * 1000);
            int so = 1;
            string ten = t.Ten;
            if (t.Dang == DangTietDien.L && ten.Length > 1 && char.IsDigit(ten[0])) so = ten[0] - '0';
            string tenE = TenAscii(ten);
            if (!thep) tenE = "BT" + tenE + (vl == "B20" ? "" : "-" + vl);
            if (_m.TimTietDien(tenE) is { } co) return co.Ten;
            var td = new TietDienE
            {
                Ten = tenE, VatLieu = vl, Dang = t.Dang, D = t.H / 1000, B = t.B / 1000, Tf = t.Tf / 1000, Tw = t.Tw / 1000, SoThanh = so,
                A = t.A / 1e6, I33 = t.Ix / 1e12, I22 = t.Iy / 1e12, Nguon = nguon,
            };
            if (t.Dang == DangTietDien.ChuNhat) { td.D = t.H / 1000; td.B = t.B / 1000; }
            _m.TietDien.Add(td);
            return tenE;
        }

        // ─────────────────────────────────────────── khung ───────────────────────────────────────────

        private void DungKhung(string ten, double x, SoDoKhung sk, PhamViEtabs phamVi)
        {
            var sd = sk.SoDo;
            // Nút 2D → 3D
            foreach (var n in sd.Nut)
            {
                int id = NutTai(x, n.Y, n.Z);
                var ne = _m.Nut[id];
                switch (n.Goi)
                {
                    case LoaiGoi.Ngam: ne.UX = ne.UY = ne.UZ = ne.RX = ne.RY = ne.RZ = true; break;
                    case LoaiGoi.Khop: ne.UX = ne.UY = ne.UZ = true; break;
                    case LoaiGoi.Truot: ne.UZ = true; break;
                }
                if (n.GhiChu.Length > 0 && ne.GhiChu.Length == 0) ne.GhiChu = $"{ten}: {n.GhiChu}";
                _m.AnhXaNut[(ten, n.So)] = id;
            }
            // Khớp: nút mà mọi thanh khung đều khớp (và nút không giữ xoay) – bỏ khớp ở một thanh (tương đương tĩnh học, tránh nút biến hình xoay trong ETABS)
            var khopDau = sd.Thanh.Select(t => t.KhopDau).ToArray();
            var khopCuoi = sd.Thanh.Select(t => t.KhopCuoi).ToArray();
            foreach (var n in sd.Nut)
            {
                if (n.GiuXoay) continue;
                var noi = sd.Thanh.Where(t => t.NutDau == n.So || t.NutCuoi == n.So).ToList();
                if (noi.Count == 0) continue;
                bool tatCa = noi.All(t => t.NutDau == n.So ? khopDau[t.So] : khopCuoi[t.So]);
                if (!tatCa) continue;
                var t0 = noi[0];
                if (t0.NutDau == n.So) khopDau[t0.So] = false; else khopCuoi[t0.So] = false;
                _m.GiaThiet.Add($"{ten}, nút {n.So} ({n.GhiChu}): mọi thanh nối vào đều khớp – bỏ khớp đầu thanh {t0.MaKc} tại nút này (mô men tại đó vẫn bằng 0 vì nút không còn thanh nào chịu mô men).");
            }

            foreach (var t in sd.Thanh)
            {
                var a = sd.Nut[t.NutDau]; var b = sd.Nut[t.NutCuoi];
                var ts = new List<double> { 0 };
                if (_chia.TryGetValue((ten, t.So), out var them))
                {
                    double len = sd.ChieuDai(t);
                    foreach (var v in them.OrderBy(v => v))
                        if (v * len > 0.05 && (1 - v) * len > 0.05 && ts.All(u => Math.Abs(u - v) * len > 0.05)) ts.Add(v);
                }
                ts.Add(1);
                ts.Sort();
                var ids = new List<int>();
                foreach (var v in ts)
                {
                    int id = v == 0 ? _m.AnhXaNut[(ten, t.NutDau)] : v == 1 ? _m.AnhXaNut[(ten, t.NutCuoi)] : NutTai(x, a.Y + (b.Y - a.Y) * v, a.Z + (b.Z - a.Z) * v);
                    if (v > 0 && v < 1) _nutChia[(ten, t.So, KhoaT(v))] = id;
                    ids.Add(id);
                }
                // các điểm gắn bị gộp (cách < 5 cm) dùng nút gần nhất
                if (them != null)
                    foreach (var v in them)
                        if (!_nutChia.ContainsKey((ten, t.So, KhoaT(v))))
                        {
                            int j = Enumerable.Range(0, ts.Count).OrderBy(i => Math.Abs(ts[i] - v)).First();
                            _nutChia[(ten, t.So, KhoaT(v))] = ids[j];
                        }

                var hd = t.TietDien.HinhDang ?? (t.TietDien.Ten.StartsWith("I") ? null : null);
                string tdTen = hd != null ? TietDien(hd, t.TietDien.E, t.TietDien.Nguon) : TietDienChung(t.TietDien);
                bool dung = Math.Abs(a.Y - b.Y) < 1e-9;
                var ax = new AnhXaThanh { Khung = ten, Thanh2D = t.So, MaKc = t.MaKc.Length > 0 ? t.MaKc : t.PhanTu };
                for (int i = 0; i + 1 < ids.Count; i++)
                {
                    var te = new ThanhE
                    {
                        Id = _m.Thanh.Count, NutI = ids[i], NutJ = ids[i + 1], TietDien = tdTen, Nhom = t.Loai, Khung = ten,
                        MaKc = ax.MaKc, Thanh2D = t.So, Goc = dung ? 90 : 0,
                        M3I = i == 0 && khopDau[t.So], M3J = i + 2 == ids.Count && khopCuoi[t.So],
                    };
                    // Cột hồi: khớp cả ngoài mặt phẳng tại đầu khớp (dầm đơn giản chịu gió mặt hồi)
                    if (t.Loai == "CotHoi") { te.M2I = te.M3I; te.M2J = te.M3J; }
                    _m.Thanh.Add(te);
                    ax.Thanh3D.Add(te.Id);
                }
                _m.AnhXa.Add(ax);

                // Tải trên thanh: chia theo đoạn (tải tuyến tính nên chia đúng)
                foreach (var th in sd.TruongHop)
                    foreach (var q in th.Thanh.Where(q => q.Thanh == t.So))
                        for (int i = 0; i + 1 < ts.Count; i++)
                        {
                            double u0 = ts[i], u1 = ts[i + 1];
                            double y0 = q.QY1 + (q.QY2 - q.QY1) * u0, y1 = q.QY1 + (q.QY2 - q.QY1) * u1;
                            double z0 = q.QZ1 + (q.QZ2 - q.QZ1) * u0, z1 = q.QZ1 + (q.QZ2 - q.QZ1) * u1;
                            int tid = ax.Thanh3D[i];
                            if (Math.Abs(y0) > 1e-9 || Math.Abs(y1) > 1e-9) _m.TaiThanh.Add(new TaiThanhE(tid, th.Ma, 'Y', y0, y1));
                            if (Math.Abs(z0) > 1e-9 || Math.Abs(z1) > 1e-9) _m.TaiThanh.Add(new TaiThanhE(tid, th.Ma, 'Z', z0, z1));
                        }
            }
            foreach (var th in sd.TruongHop)
                foreach (var p in th.Nut)
                    if (Math.Abs(p.FY) > 1e-12 || Math.Abs(p.FZ) > 1e-12 || Math.Abs(p.M) > 1e-12)
                        _m.TaiNut.Add(new TaiNutE(_m.AnhXaNut[(ten, p.Nut)], th.Ma, p.FY, p.FZ, p.M));

            if (phamVi == PhamViEtabs.KhungPhang)
            {
                var ids = new HashSet<int>(_m.AnhXaNut.Where(k => k.Key.Khung == ten).Select(k => k.Value));
                foreach (var tt in _m.Thanh.Where(tt => tt.Khung == ten)) { ids.Add(tt.NutI); ids.Add(tt.NutJ); }
                foreach (var id in ids) { var n = _m.Nut[id]; n.UX = n.RY = n.RZ = true; }
            }
        }

        private string TietDienChung(TietDienTinh t)
        {
            // Tiết diện chỉ có E, A, I: quy về chữ nhật tương đương cùng A và I (chỉ xảy ra với bài kiểm chứng)
            double h = Math.Sqrt(12 * t.I / t.A), b = t.A / h;
            var kc = TietDienKc.ChuNhat(b * 1000, h * 1000, t.E / 1000, "TD-" + TenAscii(t.Ten));
            return TietDien(kc, t.E, t.Nguon + " (chữ nhật tương đương cùng A, I)");
        }

        private int NutCua(DiemGan g)
        {
            if (g.Nut2D >= 0) return _m.AnhXaNut[(g.Khung, g.Nut2D)];
            return _nutChia[(g.Khung, g.Thanh2D, KhoaT(g.T))];
        }

        private void DungPhu(CauKienPhu p)
        {
            int a = NutCua(p.A), b = NutCua(p.B);
            if (a == b) return;
            string td = TietDien(p.Td, p.Td.E * 1000, $"mô hình kết cấu: {p.Nhom}");
            // ETABS không cho hai thanh chung cả hai nút (FrameObj.AddByPoint trả lỗi; chạy thử 14/12/2026: xà gồ biên và thanh chống ống
            // cùng gắn vào hai nút đỉnh cột). Cấu kiện dọc nhà khớp hai đầu, không mang tải → giữ một thanh: thanh khung giữ nguyên,
            // hai cấu kiện dọc nhà thì giữ tiết diện diện tích lớn hơn.
            var trung = _m.Thanh.FirstOrDefault(t => (t.NutI == a && t.NutJ == b) || (t.NutI == b && t.NutJ == a));
            if (trung != null)
            {
                string bo = $"{p.Nhom} {p.MaKc} ({td})";
                if (_phuNhom.Contains(trung.Nhom) && DienTich(td) > DienTich(trung.TietDien))
                {
                    bo = $"{trung.Nhom} {trung.MaKc} ({trung.TietDien})";
                    trung.TietDien = td; trung.Nhom = p.Nhom; trung.MaKc = p.MaKc; trung.Goc = p.XoayTrucManh ? 90 : 0;
                }
                _m.CanhBao.Add($"Thanh {bo} trùng hai nút với thanh khác – ETABS không nhận hai thanh chung hai nút, bỏ thanh này (giữ thanh diện tích lớn hơn).");
                return;
            }
            _m.Thanh.Add(new ThanhE
            {
                Id = _m.Thanh.Count, NutI = a, NutJ = b, TietDien = td, Nhom = p.Nhom, MaKc = p.MaKc, Goc = p.XoayTrucManh ? 90 : 0,
                M2I = true, M3I = true, M2J = true, M3J = true, TI = true,
            });
        }

        private static readonly HashSet<string> _phuNhom = new() { "DamCauTruc", "XaGoMai", "XaGoTuong", "ThanhChong", "GiangMai", "GiangCot", "DamDocVanPhong" };
        private double DienTich(string ten) => _m.TietDien.FirstOrDefault(t => t.Ten == ten)?.A ?? 0;

        // ─────────────────────────────────────────── tải, tổ hợp ───────────────────────────────────────────

        /// <summary>Cộng các tải cùng thanh – cùng trường hợp – cùng phương (đều phủ toàn thanh, tuyến tính nên cộng được) và các lực cùng nút – cùng trường hợp,
        /// để mỗi (đối tượng, load pattern) chỉ có một dòng tải trong .e2k (tránh phụ thuộc cách ETABS gộp hay ghi đè tải trùng).</summary>
        private void GopTai()
        {
            var tt = _m.TaiThanh.GroupBy(t => (t.Thanh, t.TruongHop, t.Huong))
                .Select(g => new TaiThanhE(g.Key.Thanh, g.Key.TruongHop, g.Key.Huong, g.Sum(x => x.Q1), g.Sum(x => x.Q2)))
                .Where(t => Math.Abs(t.Q1) > 1e-12 || Math.Abs(t.Q2) > 1e-12).OrderBy(t => t.Thanh).ToList();
            var tn = _m.TaiNut.GroupBy(t => (t.Nut, t.TruongHop))
                .Select(g => new TaiNutE(g.Key.Nut, g.Key.TruongHop, g.Sum(x => x.FY), g.Sum(x => x.FZ), g.Sum(x => x.MX)))
                .Where(t => Math.Abs(t.FY) > 1e-12 || Math.Abs(t.FZ) > 1e-12 || Math.Abs(t.MX) > 1e-12).OrderBy(t => t.Nut).ToList();
            _m.TaiThanh.Clear(); _m.TaiThanh.AddRange(tt);
            _m.TaiNut.Clear(); _m.TaiNut.AddRange(tn);
        }

        private static string LoaiEtabs(TruongHopTai t) => t.TacDong switch
        {
            "TT" => "Dead",
            "HT_MAI" => "Roof Live",
            "HT_SAN" or "HT_STT" => "Live",
            "GIO" => "Wind",
            _ => "Other",
        };

        private void TruongHopVaToHop()
        {
            var co = new HashSet<string>(_m.TaiThanh.Select(t => t.TruongHop).Concat(_m.TaiNut.Select(t => t.TruongHop)));
            foreach (var t in _kq.TruongHop)
                _m.TruongHop.Add(new TruongHopE { Ma = t.Ma, Ten = t.Ten, Loai = LoaiEtabs(t) });
            foreach (var t in _kq.TruongHop.Where(t => !co.Contains(t.Ma)))
                _m.CanhBao.Add($"Trường hợp {t.Ma} không có tải trên khung nào (vẫn khai báo để tổ hợp tham chiếu được).");
            foreach (var th in _kq.ToHop)
                _m.ToHop.Add(new ToHopE
                {
                    Ma = th.Ma, MoTa = th.MoTa, TinhToan = th.Loai != LoaiToHop.TieuChuan,
                    HeSo = th.HeSo.Where(kv => Math.Abs(kv.Value) > 1e-12).Select(kv => (kv.Key, kv.Value)).ToList(),
                });
        }

        private void GhiGiaThiet(PhamViEtabs phamVi)
        {
            var g = _m.GiaThiet;
            g.Insert(0, "Khung ngang lấy đúng sơ đồ tính của bộ giải mốc 6 (dựng từ mô hình kết cấu Core): nút trên tim cấu kiện, nách vát chia đoạn lăng trụ (h tại giữa đoạn), tiết diện đã chọn ở mốc 7, khớp, gối; X của khung = hoành độ tim cột khung.");
            g.Insert(1, "Tải trong mỗi trường hợp là giá trị TIÊU CHUẨN, hệ số γf × ψ nằm trong hệ số tổ hợp (TCVN 2737:2023) – như bảng tải trọng. Tải phân bố tính trên chiều dài thật của thanh, theo phương tổng thể (đứng: GRAV, ngang: Y).");
            g.Insert(2, "Trọng lượng bản thân cấu kiện ĐÃ có trong tĩnh tải TT1… (bảng tải trọng), nên mọi load pattern khai SELFWEIGHT 0 – không bật lại trong ETABS kẻo tính hai lần.");
            g.Insert(3, "Đơn vị: kN, m, °C. Trục tổng thể: X dọc nhà (trục 1 → n), Y ngang nhà (trục A → …), Z hướng lên, gốc tại giao trục 1-A, cao độ ±0.000. Cột khung xoay trục địa phương 90° để M3 là mô men trong mặt phẳng khung.");
            if (phamVi == PhamViEtabs.KhungPhang)
                g.Add("Phạm vi KHUNG PHẲNG: chỉ khung ngang, mọi nút giữ UX, RY, RZ (chuyển vị ngoài mặt phẳng). Kết quả ETABS phải trùng bộ giải khung phẳng của phần mềm (chỉ khác do ETABS kể biến dạng trượt).");
            else
            {
                g.Add("Phạm vi KHÔNG GIAN: thêm cấu kiện dọc nhà, liên kết KHỚP hai đầu (giải phóng M2, M3 hai đầu, xoắn đầu I). Tải vẫn đặt lên khung như sơ đồ phẳng; cấu kiện dọc nhà truyền lực giữa các khung nên nội lực khung có thể lệch chút ít so với bộ giải phẳng (khung đầu hồi, khoang giằng).");
                g.Add("Dầm cầu trục đặt trên tim cột tại nút vai (bỏ lệch tâm λ – mô men lệch tâm đã có trong tải cầu trục của khung). Xà gồ mái, thanh chống, giằng gắn vào tim kèo/cột tại hình chiếu điểm thiết kế; X-giằng không nối nhau tại giao điểm.");
                g.Add("Không xuất: thanh chống xà gồ (sag rod), bản sàn văn phòng (tải sàn đã quy vào dầm khung), móng (gối tại mặt móng).");
                g.Add("Giằng mô hình tuyến tính (cả thanh chịu nén). Thiết kế mốc 7 coi giằng tròn/góc chỉ chịu kéo – nếu cần, gán Tension Limit = 0 cho nhóm giằng trong ETABS rồi chạy phi tuyến.");
                if (_boQua > 0) _m.CanhBao.Add($"Bỏ qua {_boQua} cấu kiện dọc nhà không tìm được điểm gắn vào khung ({string.Join(", ", _boQuaTheoNhom.Select(kv => $"{kv.Key}: {kv.Value}"))}). Ví dụ: {string.Join("; ", _viDuBoQua)}.");
            }
            g.Add("Chân cột ngàm: giữ đủ 6 bậc tự do; chân khớp: giữ UX, UY, UZ. Cột hồi khớp hai đầu cả trong và ngoài mặt phẳng.");
        }
    }
}
