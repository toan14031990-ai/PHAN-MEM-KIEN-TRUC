using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Toàn bộ giá của một tỉnh trong một kỳ công bố (một tệp JSON trong kho).</summary>
    public sealed class KyGia
    {
        public string SchemaVersion { get; set; } = "1.0";
        public string Tinh { get; set; } = "";
        public string Ky { get; set; } = "";
        public string TepNguon { get; set; } = "";
        public string NgayNhap { get; set; } = "";
        public List<string> MoTaBang { get; set; } = new List<string>();
        public List<string> CanhBao { get; set; } = new List<string>();
        public int SoDongDoc { get; set; }
        public int SoDongNhom { get; set; }
        public List<DongGia> Dong { get; set; } = new List<DongGia>();
        public List<DongBoQua> BoQua { get; set; } = new List<DongBoQua>();
    }

    /// <summary>
    /// Kho giá trên đĩa, giữ lịch sử nhiều kỳ:
    /// <code>
    /// &lt;kho&gt;/bang_gia_chung.csv           mọi tỉnh, mọi kỳ (dựng lại sau mỗi lần nhập/chọn)
    /// &lt;kho&gt;/tu_dien_khop.csv            tên công bố → mã vật tư người dùng đã chọn (dùng lại cho kỳ sau)
    /// &lt;kho&gt;/&lt;tinh&gt;/&lt;ky&gt;.json / .csv     một kỳ của một tỉnh; nhập lại cùng kỳ thì thay thế
    /// &lt;kho&gt;/&lt;tinh&gt;/&lt;ky&gt;_can_chon.csv     các dòng cần người dùng chọn mã (điền cột chon_ma)
    /// &lt;kho&gt;/&lt;tinh&gt;/&lt;ky&gt;_bao_cao.txt      báo cáo số dòng khớp / không khớp
    /// </code>
    /// </summary>
    public sealed class KhoGia
    {
        public const string TenTuDien = "tu_dien_khop.csv";
        public const string TenBangChung = "bang_gia_chung.csv";

        public static readonly JsonSerializerOptions Json = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() },
        };

        public KhoGia(string thuMuc) { ThuMuc = thuMuc; }
        public string ThuMuc { get; }

        public string DuongDanKy(string tinh, string ky, string duoi) => Path.Combine(ThuMuc, VanBan.Slug(tinh), ky + duoi);

        // ---------- Từ điển khớp ----------

        public Dictionary<string, string> DocTuDien()
        {
            var d = new Dictionary<string, string>();
            var p = Path.Combine(ThuMuc, TenTuDien);
            if (!File.Exists(p)) return d;
            var dong = DocBang.DocDongCsv(File.ReadAllText(p, Encoding.UTF8));
            foreach (var x in dong.Skip(1).Where(x => x.Length >= 2 && x[0].Length > 0)) d[x[0]] = x[1].Trim();
            return d;
        }

        public void GhiTuDien(Dictionary<string, string> d)
        {
            Directory.CreateDirectory(ThuMuc);
            var sb = new StringBuilder();
            sb.AppendLine("khoa,ma_noi_bo");
            foreach (var kv in d.OrderBy(k => k.Key, StringComparer.Ordinal)) sb.AppendLine(Csv(kv.Key) + "," + Csv(kv.Value));
            GhiUtf8Bom(Path.Combine(ThuMuc, TenTuDien), sb.ToString());
        }

        // ---------- Lưu / đọc kỳ ----------

        public void Luu(KyGia k)
        {
            Directory.CreateDirectory(Path.Combine(ThuMuc, VanBan.Slug(k.Tinh)));
            File.WriteAllText(DuongDanKy(k.Tinh, k.Ky, ".json"), JsonSerializer.Serialize(k, Json), new UTF8Encoding(false));
            GhiUtf8Bom(DuongDanKy(k.Tinh, k.Ky, ".csv"), CsvBangGia(k.Dong));
            var canChon = k.Dong.Where(d => d.TrangThai == TrangThaiKhop.CanChon).ToList();
            var pChon = DuongDanKy(k.Tinh, k.Ky, "_can_chon.csv");
            if (canChon.Count > 0) GhiUtf8Bom(pChon, CsvCanChon(k, canChon));
            else if (File.Exists(pChon)) File.Delete(pChon);
            File.WriteAllText(DuongDanKy(k.Tinh, k.Ky, "_bao_cao.txt"), BaoCao.TaoVanBan(k), new UTF8Encoding(false));
            DungBangChung();
        }

        public IEnumerable<KyGia> DocTatCa()
        {
            if (!Directory.Exists(ThuMuc)) yield break;
            foreach (var p in Directory.GetDirectories(ThuMuc).SelectMany(d => Directory.GetFiles(d, "*.json")).OrderBy(x => x, StringComparer.Ordinal))
            {
                var k = JsonSerializer.Deserialize<KyGia>(File.ReadAllText(p, Encoding.UTF8), Json);
                if (k != null) yield return k;
            }
        }

        public KyGia? Doc(string tinh, string ky)
        {
            var p = DuongDanKy(tinh, ky, ".json");
            return File.Exists(p) ? JsonSerializer.Deserialize<KyGia>(File.ReadAllText(p, Encoding.UTF8), Json) : null;
        }

        public void DungBangChung()
        {
            var tat = DocTatCa().OrderBy(k => k.Tinh).ThenByDescending(k => KyCongBo.KhoaSapXep(k.Ky)).SelectMany(k => k.Dong).ToList();
            Directory.CreateDirectory(ThuMuc);
            GhiUtf8Bom(Path.Combine(ThuMuc, TenBangChung), CsvBangGia(tat));
        }

        // ---------- Tìm ----------

        /// <summary>
        /// Tìm theo từ khoá (không phân biệt dấu, mọi từ phải có mặt trong tên/quy cách/mã/nhóm/ghi chú).
        /// Mặc định chỉ lấy kỳ mới nhất của mỗi tỉnh; <paramref name="lichSu"/> = true lấy mọi kỳ (mới trước).
        /// </summary>
        public List<DongGia> Tim(string tuKhoa, string? tinh = null, string? ky = null, bool lichSu = false)
        {
            var tu = VanBan.ChuanHoa(tuKhoa).Split(' ').Where(x => x.Length > 0).ToList();
            var cacKy = DocTatCa().Where(k => tinh == null || VanBan.Slug(k.Tinh) == VanBan.Slug(tinh)).ToList();
            if (ky != null) cacKy = cacKy.Where(k => k.Ky == ky).ToList();
            else if (!lichSu) cacKy = cacKy.GroupBy(k => VanBan.Slug(k.Tinh)).Select(g => g.OrderByDescending(k => KyCongBo.KhoaSapXep(k.Ky)).First()).ToList();
            return cacKy.OrderBy(k => k.Tinh).ThenByDescending(k => KyCongBo.KhoaSapXep(k.Ky))
                .SelectMany(k => k.Dong)
                .Where(d =>
                {
                    var t = VanBan.ChuanHoa($"{d.TenGoc} {d.TenChuan} {d.QuyCach} {d.MaNoiBo} {d.MaHieuNguon} {d.Nhom} {d.GhiChu} {d.KhuVuc}");
                    return tu.All(w => t.Contains(w));
                }).ToList();
        }

        // ---------- Người dùng chọn mã ----------

        /// <summary>
        /// Đọc tệp *_can_chon.csv người dùng đã điền cột <c>chon_ma</c> (mã vật tư, hoặc "-" nếu không thuộc danh mục),
        /// cập nhật kỳ giá, ghi vào từ điển để kỳ sau tự khớp. Trả về (số dòng đã áp dụng, thông báo lỗi).
        /// </summary>
        public (int DaApDung, List<string> Loi) ApDungChon(string tepCanChon, DanhMucVatTu dm)
        {
            var loi = new List<string>();
            var dong = DocBang.DocDongCsv(File.ReadAllText(tepCanChon, Encoding.UTF8));
            if (dong.Count == 0) return (0, loi);
            var td = dong[0].Select(x => x.Trim()).ToList();
            int iTinh = td.IndexOf("tinh"), iKy = td.IndexOf("ky"), iId = td.IndexOf("id"), iChon = td.IndexOf("chon_ma");
            if (iTinh < 0 || iKy < 0 || iId < 0 || iChon < 0) { loi.Add("Tệp thiếu cột tinh, ky, id hoặc chon_ma."); return (0, loi); }
            var tuDien = DocTuDien();
            var sua = new Dictionary<string, KyGia>();
            int n = 0;
            for (int i = 1; i < dong.Count; i++)
            {
                var x = dong[i];
                if (x.Length <= iChon) continue;
                var chon = x[iChon].Trim();
                if (chon.Length == 0) continue;
                var khoaKy = x[iTinh] + "|" + x[iKy];
                if (!sua.TryGetValue(khoaKy, out var k))
                {
                    k = Doc(x[iTinh], x[iKy]);
                    if (k == null) { loi.Add($"Dòng {i + 1}: không có kỳ {x[iKy]} của {x[iTinh]} trong kho."); continue; }
                    sua[khoaKy] = k;
                }
                if (!int.TryParse(x[iId], out var id) || k.Dong.FirstOrDefault(d => d.Id == id) is not DongGia dg) { loi.Add($"Dòng {i + 1}: không tìm thấy id '{x[iId]}'."); continue; }
                var khoa = KhopVatTu.KhoaTuDien(dg.TenGoc, dg.QuyCach, dg.DonVi);
                if (chon == "-")
                {
                    dg.TrangThai = TrangThaiKhop.NguoiDungChon; dg.MaNoiBo = ""; dg.TenChuan = dg.TenGoc; dg.GiaQuyDoi = null; dg.DonViDinhMuc = "";
                    dg.GhiChuKhop = "người dùng đã chọn: không thuộc danh mục";
                }
                else
                {
                    var m = dm.TheoMa(chon);
                    if (m == null) { loi.Add($"Dòng {i + 1}: mã '{chon}' không có trong danh mục vật tư."); continue; }
                    KhopVatTu.Gan(dg, m, TrangThaiKhop.NguoiDungChon, 1, "người dùng chọn");
                }
                dg.GoiY.Clear();
                tuDien[khoa] = chon;
                // Các dòng cùng tên/quy cách/đơn vị ở khu vực khác cùng kỳ cũng nhận lựa chọn này.
                foreach (var cung in k.Dong.Where(d => d != dg && d.TrangThai == TrangThaiKhop.CanChon && KhopVatTu.KhoaTuDien(d.TenGoc, d.QuyCach, d.DonVi) == khoa))
                {
                    if (chon == "-") { cung.TrangThai = TrangThaiKhop.NguoiDungChon; cung.GiaQuyDoi = null; cung.GhiChuKhop = dg.GhiChuKhop; }
                    else KhopVatTu.Gan(cung, dm.TheoMa(chon)!, TrangThaiKhop.NguoiDungChon, 1, "người dùng chọn");
                    cung.GoiY.Clear();
                }
                n++;
            }
            GhiTuDien(tuDien);
            foreach (var k in sua.Values) Luu(k);
            return (n, loi);
        }

        // ---------- CSV ----------

        public static readonly string[] CotBangGia =
        {
            "tinh", "ky", "ma_noi_bo", "ten_chuan", "ten_goc", "quy_cach", "don_vi", "gia_truoc_thue", "gia_sau_thue", "khu_vuc",
            "nhom", "ghi_chu", "trang_thai_khop", "diem_khop", "don_vi_dinh_muc", "gia_quy_doi", "ma_hieu_nguon", "nguon",
        };

        public static string CsvBangGia(IEnumerable<DongGia> dong)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", CotBangGia));
            foreach (var d in dong)
                sb.AppendLine(string.Join(",", new[]
                {
                    d.Tinh, d.Ky, d.MaNoiBo, d.TenChuan, d.TenGoc, d.QuyCach, d.DonVi, So(d.GiaTruocThue), So(d.GiaSauThue), d.KhuVuc,
                    d.Nhom, d.GhiChu, d.TrangThai.ToString(), d.DiemKhop.ToString("0.##", CultureInfo.InvariantCulture), d.DonViDinhMuc, So(d.GiaQuyDoi), d.MaHieuNguon, d.Nguon,
                }.Select(Csv)));
            return sb.ToString();
        }

        private static string CsvCanChon(KyGia k, List<DongGia> dong)
        {
            var sb = new StringBuilder();
            sb.AppendLine("tinh,ky,id,ten_goc,quy_cach,don_vi,gia,khu_vuc,ly_do,goi_y_1,goi_y_2,goi_y_3,chon_ma");
            // Mỗi tên chỉ hỏi một lần (dòng đầu tiên); các khu vực khác cùng tên tự nhận lựa chọn.
            foreach (var d in dong.GroupBy(d => KhopVatTu.KhoaTuDien(d.TenGoc, d.QuyCach, d.DonVi)).Select(g => g.First()))
            {
                var g = d.GoiY.Select(x => x.ToString()).Concat(Enumerable.Repeat("", 3)).Take(3).ToList();
                sb.AppendLine(string.Join(",", new[]
                {
                    k.Tinh, k.Ky, d.Id.ToString(CultureInfo.InvariantCulture), d.TenGoc, d.QuyCach, d.DonVi, So(d.Gia), d.KhuVuc, d.GhiChuKhop, g[0], g[1], g[2], "",
                }.Select(Csv)));
            }
            return sb.ToString();
        }

        public static string So(double? v) => v == null ? "" : v.Value.ToString("0.##", CultureInfo.InvariantCulture);

        public static string Csv(string? s)
        {
            s ??= "";
            return s.IndexOfAny(new[] { ',', '"', '\n', '\r', ';' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        }

        /// <summary>Ghi UTF-8 có BOM để Excel mở đúng tiếng Việt.</summary>
        public static void GhiUtf8Bom(string duongDan, string noiDung) => File.WriteAllText(duongDan, noiDung, new UTF8Encoding(true));
    }
}
