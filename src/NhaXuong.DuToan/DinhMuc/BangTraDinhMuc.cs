using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.DuToan.DinhMuc
{
    /// <summary>Mức đối chiếu của một mã trong bảng tra với văn bản định mức.</summary>
    public enum MucDoiChieu
    {
        /// <summary>Số liệu trích từ văn bản (cần soát toàn văn).</summary>
        Trich,
        /// <summary>Theo hiểu biết chung, chưa đối chiếu văn bản.</summary>
        Chua,
        /// <summary>Không có mã nhà nước: tạm tính, kỹ sư chọn mã vận dụng.</summary>
        TamTinh,
    }

    /// <summary>Một điều kiện thuộc tính: khoảng số (cap_dat=2, rong&lt;=6, cao&gt;6) hoặc tập giá trị chữ (thi_cong=bom|tron).</summary>
    public sealed class DieuKien
    {
        public string ThuocTinh { get; set; } = "";
        public KhoangSo? Khoang { get; set; }
        public HashSet<string>? GiaTri { get; set; }

        public override string ToString() => GiaTri != null ? $"{ThuocTinh}={string.Join("|", GiaTri)}" : $"{ThuocTinh} {Khoang}";

        /// <summary>Đọc chuỗi "cap_dat=2; rong&gt;6; rong&lt;=10; thi_cong=bom". Nhiều điều kiện số cùng thuộc tính thì giao nhau.</summary>
        public static List<DieuKien> DocDanhSach(string s)
        {
            var kq = new List<DieuKien>();
            foreach (var p in (s ?? "").Split(';').Select(x => x.Trim()).Where(x => x.Length > 0))
            {
                int i = p.IndexOfAny(new[] { '<', '>', '=' });
                if (i <= 0) throw new FormatException($"Điều kiện '{p}' không hợp lệ (ví dụ: cap_dat=2, rong<=6, thi_cong=bom).");
                var ten = p.Substring(0, i).Trim().ToLowerInvariant();
                int j = i;
                while (j < p.Length && (p[j] == '<' || p[j] == '>' || p[j] == '=')) j++;
                var phep = p.Substring(i, j - i);
                var gt = p.Substring(j).Trim();
                var so = DocSo(gt);
                if (so == null)
                {
                    if (phep != "=") throw new FormatException($"Điều kiện '{p}': giá trị chữ chỉ dùng phép '='.");
                    kq.Add(new DieuKien { ThuocTinh = ten, GiaTri = new HashSet<string>(gt.Split('|').Select(x => x.Trim().ToLowerInvariant()).Where(x => x.Length > 0)) });
                    continue;
                }
                var k = KhoangSo.TuPhep(phep, so.Value);
                var cu = kq.FirstOrDefault(x => x.ThuocTinh == ten && x.Khoang != null);
                if (cu != null) cu.Khoang = cu.Khoang!.Giao(k);
                else kq.Add(new DieuKien { ThuocTinh = ten, Khoang = k });
            }
            return kq;
        }

        internal static double? DocSo(string s) =>
            double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    /// <summary>Khoảng số [Duoi, Tren] có thể mở hai đầu.</summary>
    public sealed class KhoangSo
    {
        public double Duoi { get; set; } = double.NegativeInfinity;
        public bool DuoiMo { get; set; } = true;
        public double Tren { get; set; } = double.PositiveInfinity;
        public bool TrenMo { get; set; } = true;

        public static KhoangSo Diem(double v) => new KhoangSo { Duoi = v, DuoiMo = false, Tren = v, TrenMo = false };

        public static KhoangSo TuPhep(string phep, double v) => phep switch
        {
            "<=" or "=<" or "≤" => new KhoangSo { Tren = v, TrenMo = false },
            "<" => new KhoangSo { Tren = v, TrenMo = true },
            ">=" or "=>" or "≥" => new KhoangSo { Duoi = v, DuoiMo = false },
            ">" => new KhoangSo { Duoi = v, DuoiMo = true },
            _ => Diem(v),
        };

        public KhoangSo Giao(KhoangSo k)
        {
            var r = new KhoangSo { Duoi = Duoi, DuoiMo = DuoiMo, Tren = Tren, TrenMo = TrenMo };
            if (k.Duoi > r.Duoi || (k.Duoi == r.Duoi && k.DuoiMo)) { r.Duoi = k.Duoi; r.DuoiMo = k.DuoiMo; }
            if (k.Tren < r.Tren || (k.Tren == r.Tren && k.TrenMo)) { r.Tren = k.Tren; r.TrenMo = k.TrenMo; }
            return r;
        }

        public bool Rong => Duoi > Tren || (Duoi == Tren && (DuoiMo || TrenMo));

        /// <summary>Khoảng này nằm trọn trong <paramref name="k"/>.</summary>
        public bool NamTrong(KhoangSo k)
        {
            bool duoi = Duoi > k.Duoi || (Duoi == k.Duoi && (!k.DuoiMo || DuoiMo));
            bool tren = Tren < k.Tren || (Tren == k.Tren && (!k.TrenMo || TrenMo));
            return duoi && tren;
        }

        public bool RoiNhau(KhoangSo k) => Giao(k).Rong;

        public override string ToString()
        {
            string f(double x) => x.ToString("0.###", CultureInfo.InvariantCulture);
            if (Duoi == Tren && !DuoiMo && !TrenMo) return "= " + f(Duoi);
            var a = new List<string>();
            if (!double.IsNegativeInfinity(Duoi)) a.Add((DuoiMo ? "> " : "≥ ") + f(Duoi));
            if (!double.IsPositiveInfinity(Tren)) a.Add((TrenMo ? "< " : "≤ ") + f(Tren));
            return string.Join(", ", a);
        }
    }

    /// <summary>Một mã hiệu định mức trong bảng tra, kèm luật nhận diện công việc.</summary>
    public sealed class MaDinhMuc
    {
        public string MaHieu { get; set; } = "";
        public string Ten { get; set; } = "";
        public string DonVi { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string TuKhoa { get; set; } = "";
        public List<DieuKien> DieuKien { get; set; } = new List<DieuKien>();
        public List<string> GoiY { get; set; } = new List<string>();
        public MucDoiChieu DoiChieu { get; set; } = MucDoiChieu.Chua;
        public string Nguon { get; set; } = "";
        public string GhiChu { get; set; } = "";
        /// <summary>Luật từ khoá (dùng chung cú pháp và cách chấm điểm với danh mục vật tư).</summary>
        internal MucVatTu Luat { get; set; } = new MucVatTu();
        internal string ChuoiGanDung { get; set; } = "";
        public bool LaTamTinh => DoiChieu == MucDoiChieu.TamTinh;
        public List<ThanhPhanHaoPhi> HaoPhi { get; } = new List<ThanhPhanHaoPhi>();
    }

    public enum LoaiHaoPhi { VL, NC, M }

    /// <summary>Một thành phần hao phí cho 1 đơn vị định mức.</summary>
    public sealed class ThanhPhanHaoPhi
    {
        public LoaiHaoPhi Loai { get; set; }
        /// <summary>Mã vật tư (có thể chứa mẫu {thuoc_tinh:mac_dinh}), mã nhân công hoặc mã máy.</summary>
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string DonVi { get; set; } = "";
        public double HaoPhi { get; set; }
        public string Nguon { get; set; } = "";
        public bool LaPhanTram => DonVi == "%";
        /// <summary>Mã vật tư gợi ý khi nhập định mức mà tên vật liệu chưa khớp chắc (dùng để giữ mẫu theo thuộc tính).</summary>
        public List<string> GoiYMa { get; } = new List<string>();
    }

    /// <summary>Cấp phối cho 1 m3 vữa: mã vữa → các vật tư.</summary>
    public sealed class CapPhoiVua
    {
        public string MaVua { get; set; } = "";
        public string Ten { get; set; } = "";
        public List<(string MaVatTu, string DonVi, double Luong)> ThanhPhan { get; } = new List<(string, string, double)>();
    }

    /// <summary>
    /// Bảng tra định mức: <c>ma_dinh_muc.csv</c> (công việc → mã hiệu), <c>hao_phi_dinh_muc.csv</c> (hao phí VL/NC/M),
    /// <c>cap_phoi_vua.csv</c> (vữa → vật tư). Mặc định nhúng sẵn; thay bằng thư mục người dùng đã sửa.
    /// </summary>
    public sealed class BangTraDinhMuc
    {
        public const string TepMa = "ma_dinh_muc.csv";
        public const string TepHaoPhi = "hao_phi_dinh_muc.csv";
        public const string TepCapPhoi = "cap_phoi_vua.csv";
        public static readonly string[] CacTep = { TepMa, TepHaoPhi, TepCapPhoi };

        public List<MaDinhMuc> Ma { get; } = new List<MaDinhMuc>();
        public Dictionary<string, CapPhoiVua> CapPhoi { get; } = new Dictionary<string, CapPhoiVua>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Lỗi/cảnh báo khi đọc (dòng hao phí của mã không có, điều kiện sai…).</summary>
        public List<string> CanhBao { get; } = new List<string>();
        public string NguonDoc { get; set; } = "mặc định nhúng sẵn";

        private readonly Dictionary<string, MaDinhMuc> _theoMa = new Dictionary<string, MaDinhMuc>(StringComparer.OrdinalIgnoreCase);
        public MaDinhMuc? TheoMa(string ma) => _theoMa.TryGetValue(ma.Trim(), out var m) ? m : null;

        public static string DocTaiNguyen(string ten)
        {
            using var s = typeof(BangTraDinhMuc).Assembly.GetManifestResourceStream("NhaXuong.DuToan.CauHinh." + ten)
                ?? throw new InvalidOperationException($"Thiếu tài nguyên {ten}.");
            using var r = new StreamReader(s, Encoding.UTF8);
            return r.ReadToEnd();
        }

        public static BangTraDinhMuc MacDinh() => Doc(DocTaiNguyen(TepMa), DocTaiNguyen(TepHaoPhi), DocTaiNguyen(TepCapPhoi));

        /// <summary>Đọc từ thư mục; tệp nào thiếu thì dùng bản mặc định.</summary>
        public static BangTraDinhMuc DocThuMuc(string thuMuc)
        {
            if (!Directory.Exists(thuMuc)) throw new DirectoryNotFoundException($"Không có thư mục bảng tra '{thuMuc}'.");
            string doc(string ten) { var p = Path.Combine(thuMuc, ten); return File.Exists(p) ? File.ReadAllText(p, Encoding.UTF8) : DocTaiNguyen(ten); }
            var b = Doc(doc(TepMa), doc(TepHaoPhi), doc(TepCapPhoi));
            b.NguonDoc = thuMuc;
            return b;
        }

        /// <summary>Ghi 3 tệp mặc định ra thư mục để người dùng sửa.</summary>
        public static void XuatMacDinh(string thuMuc)
        {
            Directory.CreateDirectory(thuMuc);
            foreach (var t in CacTep) KhoGia.GhiUtf8Bom(Path.Combine(thuMuc, t), DocTaiNguyen(t));
        }

        private static List<string[]> DocCsv(string noiDung) =>
            DocBang.DocDongCsv(string.Join("\n", noiDung.Replace("\r", "").TrimStart('﻿').Split('\n').Where(l => !l.TrimStart().StartsWith("#"))));

        private static Func<string[], string, string> TaoDoc(string[] tieuDe, string tenTep, params string[] batBuoc)
        {
            var td = tieuDe.Select(x => x.Trim().ToLowerInvariant()).ToList();
            foreach (var c in batBuoc) if (!td.Contains(c)) throw new FormatException($"{tenTep} thiếu cột '{c}'.");
            return (d, c) => { int i = td.IndexOf(c); return i >= 0 && i < d.Length ? d[i].Trim() : ""; };
        }

        public static BangTraDinhMuc Doc(string maCsv, string haoPhiCsv, string capPhoiCsv)
        {
            var b = new BangTraDinhMuc();
            var dong = DocCsv(maCsv);
            if (dong.Count > 0)
            {
                var o = TaoDoc(dong[0], TepMa, "ma_hieu", "ten", "don_vi", "tu_khoa");
                for (int i = 1; i < dong.Count; i++)
                {
                    var d = dong[i];
                    var ma = o(d, "ma_hieu");
                    if (ma.Length == 0) continue;
                    if (b._theoMa.ContainsKey(ma)) { b.CanhBao.Add($"{TepMa}: mã '{ma}' lặp lại, bỏ dòng sau."); continue; }
                    var m = new MaDinhMuc
                    {
                        MaHieu = ma, Ten = o(d, "ten"), DonVi = o(d, "don_vi"), Nhom = o(d, "nhom"), TuKhoa = o(d, "tu_khoa"),
                        GoiY = o(d, "goi_y").Split('|').Select(x => x.Trim()).Where(x => x.Length > 0).ToList(),
                        Nguon = o(d, "nguon"), GhiChu = o(d, "ghi_chu"),
                        DoiChieu = o(d, "doi_chieu").ToLowerInvariant() switch { "trich" => MucDoiChieu.Trich, "tam_tinh" => MucDoiChieu.TamTinh, _ => MucDoiChieu.Chua },
                    };
                    try { m.DieuKien = DieuKien.DocDanhSach(o(d, "dieu_kien")); }
                    catch (FormatException ex) { b.CanhBao.Add($"{TepMa}, mã {ma}: {ex.Message}"); }
                    m.Luat = DocLuat(m.TuKhoa);
                    if (m.Luat.BatBuoc.Count == 0) b.CanhBao.Add($"{TepMa}, mã {ma}: thiếu từ khoá nhận diện.");
                    m.ChuoiGanDung = VanBan.ChuanHoa(m.Ten);
                    b.Ma.Add(m);
                    b._theoMa[ma] = m;
                }
            }

            dong = DocCsv(haoPhiCsv);
            if (dong.Count > 0)
            {
                var o = TaoDoc(dong[0], TepHaoPhi, "ma_hieu", "loai", "ma", "don_vi", "hao_phi");
                for (int i = 1; i < dong.Count; i++)
                {
                    var d = dong[i];
                    var ma = o(d, "ma_hieu");
                    if (ma.Length == 0) continue;
                    var m = b.TheoMa(ma);
                    if (m == null) { b.CanhBao.Add($"{TepHaoPhi} dòng {i + 1}: mã '{ma}' không có trong {TepMa}."); continue; }
                    if (!Enum.TryParse<LoaiHaoPhi>(o(d, "loai").ToUpperInvariant(), out var loai)) { b.CanhBao.Add($"{TepHaoPhi} dòng {i + 1}: loại '{o(d, "loai")}' phải là VL, NC hoặc M."); continue; }
                    var hp = DieuKien.DocSo(o(d, "hao_phi"));
                    if (hp == null) { b.CanhBao.Add($"{TepHaoPhi} dòng {i + 1}: hao phí '{o(d, "hao_phi")}' không phải số."); continue; }
                    m.HaoPhi.Add(new ThanhPhanHaoPhi { Loai = loai, Ma = o(d, "ma"), Ten = o(d, "ten"), DonVi = o(d, "don_vi"), HaoPhi = hp.Value, Nguon = o(d, "nguon") });
                }
            }

            dong = DocCsv(capPhoiCsv);
            if (dong.Count > 0)
            {
                var o = TaoDoc(dong[0], TepCapPhoi, "ma_vua", "ma_vat_tu", "don_vi", "luong");
                for (int i = 1; i < dong.Count; i++)
                {
                    var d = dong[i];
                    var ma = o(d, "ma_vua");
                    if (ma.Length == 0) continue;
                    if (!b.CapPhoi.TryGetValue(ma, out var cp)) b.CapPhoi[ma] = cp = new CapPhoiVua { MaVua = ma, Ten = o(d, "ten") };
                    var l = DieuKien.DocSo(o(d, "luong"));
                    if (l == null) { b.CanhBao.Add($"{TepCapPhoi} dòng {i + 1}: lượng không phải số."); continue; }
                    cp.ThanhPhan.Add((o(d, "ma_vat_tu"), o(d, "don_vi"), l.Value));
                }
            }
            return b;
        }

        /// <summary>Đọc luật từ khoá theo cú pháp của danh mục vật tư ("a|b &amp; c &amp; !d").</summary>
        internal static MucVatTu DocLuat(string tuKhoa)
        {
            var csv = "ma,ten_chuan,don_vi,nhom,tu_khoa\nX,X,m,X," + KhoGia.Csv(tuKhoa) + "\n";
            var dm = DanhMucVatTu.Doc(csv);
            return dm.Muc.Count > 0 ? dm.Muc[0] : new MucVatTu();
        }

        /// <summary>Tìm mã theo từ khoá (không dấu, mọi từ phải có trong mã/tên/nhóm/ghi chú).</summary>
        public List<MaDinhMuc> Tim(string tuKhoa)
        {
            var tu = VanBan.ChuanHoa(tuKhoa).Split(' ').Where(x => x.Length > 0).ToList();
            return Ma.Where(m =>
            {
                var t = VanBan.ChuanHoa($"{m.MaHieu} {m.Ten} {m.Nhom} {m.GhiChu}") + " " + m.MaHieu.ToLowerInvariant();
                return tu.All(w => t.Contains(w));
            }).ToList();
        }
    }
}
