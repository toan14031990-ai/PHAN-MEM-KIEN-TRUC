using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Một vật tư trong danh mục định mức, kèm luật từ khoá để nhận ra nó trong tên công bố giá.</summary>
    public sealed class MucVatTu
    {
        public string Ma { get; set; } = "";
        public string TenChuan { get; set; } = "";
        public string DonVi { get; set; } = "";
        public string Nhom { get; set; } = "";
        /// <summary>Mỗi nhóm phải có ít nhất một cách viết xuất hiện.</summary>
        public List<List<string>> BatBuoc { get; } = new List<List<string>>();
        /// <summary>Có bất kỳ cách viết nào trong các nhóm này thì loại.</summary>
        public List<List<string>> LoaiTru { get; } = new List<List<string>>();
        /// <summary>Chuỗi đã chuẩn hoá dùng cho so khớp gần đúng.</summary>
        public string ChuoiGanDung { get; set; } = "";
    }

    /// <summary>Danh mục vật tư định mức (mặc định nhúng sẵn <c>CauHinh/vat_tu_dinh_muc.csv</c>).</summary>
    public sealed class DanhMucVatTu
    {
        public List<MucVatTu> Muc { get; } = new List<MucVatTu>();
        public MucVatTu? TheoMa(string ma) => Muc.FirstOrDefault(m => string.Equals(m.Ma, ma, StringComparison.OrdinalIgnoreCase));

        public static DanhMucVatTu MacDinh()
        {
            using var s = typeof(DanhMucVatTu).Assembly.GetManifestResourceStream("NhaXuong.DuToan.CauHinh.vat_tu_dinh_muc.csv")
                ?? throw new InvalidOperationException("Thiếu tài nguyên vat_tu_dinh_muc.csv.");
            using var r = new StreamReader(s, Encoding.UTF8);
            return Doc(r.ReadToEnd());
        }

        public static DanhMucVatTu DocTep(string duongDan) => Doc(File.ReadAllText(duongDan, Encoding.UTF8));

        public static DanhMucVatTu Doc(string noiDung)
        {
            var dm = new DanhMucVatTu();
            var dong = DocBang.DocDongCsv(string.Join("\n", noiDung.Replace("\r", "").Split('\n').Where(l => !l.TrimStart().StartsWith("#"))));
            if (dong.Count == 0) return dm;
            var tieuDe = dong[0].Select(x => x.Trim().ToLowerInvariant()).ToList();
            int iMa = tieuDe.IndexOf("ma"), iTen = tieuDe.IndexOf("ten_chuan"), iDv = tieuDe.IndexOf("don_vi"), iNhom = tieuDe.IndexOf("nhom"), iTk = tieuDe.IndexOf("tu_khoa");
            if (iMa < 0 || iTen < 0 || iDv < 0 || iTk < 0) throw new FormatException("Danh mục vật tư cần các cột: ma, ten_chuan, don_vi, nhom, tu_khoa.");
            for (int i = 1; i < dong.Count; i++)
            {
                var d = dong[i];
                if (d.Length <= iTk || d[iMa].Trim().Length == 0) continue;
                var m = new MucVatTu { Ma = d[iMa].Trim(), TenChuan = d[iTen].Trim(), DonVi = VanBan.ChuanHoaDonVi(d[iDv]), Nhom = iNhom >= 0 && iNhom < d.Length ? d[iNhom].Trim() : "" };
                foreach (var nhom in d[iTk].Split('&').Select(x => x.Trim()).Where(x => x.Length > 0))
                {
                    bool loaiTru = nhom.StartsWith("!");
                    var cach = nhom.TrimStart('!').Split('|').Select(x => x.Trim()).Where(x => x.Length > 0)
                        .Select(x => x.StartsWith("~") ? x : VanBan.ChuanHoa(x)).Where(x => x.Length > 0).Distinct().ToList();
                    if (cach.Count == 0) continue;
                    (loaiTru ? m.LoaiTru : m.BatBuoc).Add(cach);
                }
                m.ChuoiGanDung = VanBan.ChuanHoa(m.TenChuan);
                dm.Muc.Add(m);
            }
            return dm;
        }
    }

    /// <summary>
    /// Khớp tên vật liệu công bố giá với vật tư định mức: (1) từ điển người dùng đã chọn, (2) luật từ khoá bắt buộc/loại trừ,
    /// lấy luật cụ thể nhất, (3) so khớp gần đúng theo bộ ba ký tự để gợi ý. Dòng không chắc được đánh dấu <see cref="TrangThaiKhop.CanChon"/>.
    /// </summary>
    public sealed class KhopVatTu
    {
        public const double NguongGoiY = 0.5;

        private readonly DanhMucVatTu _dm;
        private readonly Dictionary<string, string> _tuDien;

        public KhopVatTu(DanhMucVatTu dm, Dictionary<string, string>? tuDien = null)
        {
            _dm = dm;
            _tuDien = tuDien ?? new Dictionary<string, string>();
        }

        /// <summary>Khoá từ điển của một dòng: tên + quy cách đã chuẩn hoá và đơn vị.</summary>
        public static string KhoaTuDien(string tenGoc, string quyCach, string donVi) => VanBan.ChuanHoa(tenGoc + " " + quyCach) + "|" + donVi;

        public void Khop(DongGia d)
        {
            d.GoiY.Clear();
            d.GhiChuKhop = "";
            var khoa = KhoaTuDien(d.TenGoc, d.QuyCach, d.DonVi);
            if (_tuDien.TryGetValue(khoa, out var maDaChon))
            {
                if (maDaChon == "-") { DatKhongKhop(d, "người dùng đã chọn: không thuộc danh mục"); d.TrangThai = TrangThaiKhop.NguoiDungChon; return; }
                var m = _dm.TheoMa(maDaChon);
                if (m != null) { Gan(d, m, TrangThaiKhop.NguoiDungChon, 1, "theo từ điển người dùng"); return; }
            }

            var chuoi = new[]
            {
                VanBan.ChuanHoa(d.TenGoc + " " + d.QuyCach),
                VanBan.ChuanHoa(d.Nhom + " " + d.TenGoc + " " + d.QuyCach),
            }.Distinct().ToList();

            foreach (var t in chuoi)
            {
                var trung = _dm.Muc.Select(m => (Muc: m, Diem: DiemLuat(m, t))).Where(x => x.Diem > 0).OrderByDescending(x => x.Diem).ToList();
                if (trung.Count == 0) continue;
                var tot = trung[0];
                var hoa = trung.Where(x => x.Diem == tot.Diem).ToList();
                if (hoa.Count > 1)
                {
                    d.TrangThai = TrangThaiKhop.CanChon;
                    d.GoiY = hoa.Take(3).Select(x => GoiY(x.Muc, 0.9)).ToList();
                    d.DiemKhop = 0.9;
                    d.GhiChuKhop = "khớp nhiều vật tư ngang nhau";
                    return;
                }
                var hs = VanBan.HeSoQuyDoiGia(d.DonVi, tot.Muc.DonVi);
                if (hs == null)
                {
                    d.TrangThai = TrangThaiKhop.CanChon;
                    d.GoiY = trung.Take(3).Select(x => GoiY(x.Muc, 0.8)).ToList();
                    d.DiemKhop = 0.8;
                    d.GhiChuKhop = $"đơn vị '{d.DonVi}' khác đơn vị định mức '{tot.Muc.DonVi}', cần quy đổi";
                    return;
                }
                Gan(d, tot.Muc, TrangThaiKhop.ChacChan, 1, "");
                return;
            }

            // Không luật nào khớp: gợi ý gần đúng.
            var t0 = chuoi[0];
            var xep = _dm.Muc.Select(m => (Muc: m, Diem: DiemGanDung(m, t0))).OrderByDescending(x => x.Diem).Take(3).ToList();
            if (xep.Count > 0 && xep[0].Diem >= NguongGoiY)
            {
                d.TrangThai = TrangThaiKhop.CanChon;
                d.DiemKhop = Math.Round(xep[0].Diem, 2);
                d.GoiY = xep.Where(x => x.Diem >= NguongGoiY * 0.8).Select(x => GoiY(x.Muc, x.Diem)).ToList();
                d.GhiChuKhop = "so khớp gần đúng";
            }
            else DatKhongKhop(d, "");
        }

        /// <summary>Điểm luật: 0 nếu thiếu nhóm bắt buộc hoặc có từ loại trừ; ngược lại là tổng độ dài các cụm khớp (càng cụ thể càng cao).</summary>
        public static double DiemLuat(MucVatTu m, string t)
        {
            if (m.BatBuoc.Count == 0) return 0;
            foreach (var nhom in m.LoaiTru) if (nhom.Any(c => Trung(t, c))) return 0;
            double diem = 0;
            foreach (var nhom in m.BatBuoc)
            {
                int dai = nhom.Where(c => Trung(t, c)).Select(c => c.StartsWith("~") ? 4 : c.Length).DefaultIfEmpty(-1).Max();
                if (dai < 0) return 0;
                diem += dai;
            }
            return diem;
        }

        private static bool Trung(string t, string cach) =>
            cach.StartsWith("~") ? Regex.IsMatch(t, cach.Substring(1)) : VanBan.CoCum(t, cach);

        private static double DiemGanDung(MucVatTu m, string t)
        {
            var dice = VanBan.DoGiong(t, m.ChuoiGanDung);
            var phu = VanBan.TyLeTuChung(m.ChuoiGanDung, t);
            // Khớp một phần luật (ví dụ có "panel" nhưng thiếu "eps"/"pu"): đủ để gợi ý, không đủ để tự gán.
            double motPhan = 0;
            if (m.BatBuoc.Count >= 2 && !m.LoaiTru.Any(n => n.Any(c => Trung(t, c))))
            {
                int trung = m.BatBuoc.Count(n => n.Any(c => Trung(t, c)));
                if (trung * 2 >= m.BatBuoc.Count) motPhan = 0.6;
            }
            return Math.Max(Math.Max(dice, 0.85 * phu), motPhan);
        }

        private static GoiYKhop GoiY(MucVatTu m, double diem) => new GoiYKhop { Ma = m.Ma, Ten = m.TenChuan, Diem = Math.Round(diem, 2) };

        /// <summary>Gán mã vật tư cho dòng và quy đổi giá sang đơn vị định mức.</summary>
        public static void Gan(DongGia d, MucVatTu m, TrangThaiKhop tt, double diem, string ghiChu)
        {
            d.TrangThai = tt;
            d.MaNoiBo = m.Ma;
            d.TenChuan = m.TenChuan;
            d.DiemKhop = diem;
            d.DonViDinhMuc = m.DonVi;
            var hs = VanBan.HeSoQuyDoiGia(d.DonVi, m.DonVi);
            d.GiaQuyDoi = hs != null && d.Gia != null ? Math.Round(d.Gia.Value * hs.Value, 2) : null;
            d.GhiChuKhop = hs == null ? ((ghiChu.Length > 0 ? ghiChu + "; " : "") + $"chưa quy đổi được '{d.DonVi}' → '{m.DonVi}'") : ghiChu;
        }

        private static void DatKhongKhop(DongGia d, string ghiChu)
        {
            d.TrangThai = TrangThaiKhop.KhongKhop;
            d.MaNoiBo = "";
            d.TenChuan = d.TenGoc;
            d.DonViDinhMuc = "";
            d.GiaQuyDoi = null;
            d.DiemKhop = 0;
            d.GhiChuKhop = ghiChu;
        }
    }
}
