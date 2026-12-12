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
    /// <summary>Một dòng hao phí đã cụ thể hoá cho 1 đơn vị định mức: mẫu mã đã thay theo thuộc tính, vữa đã phân tích ra vật tư.</summary>
    public sealed class HaoPhiCuThe
    {
        public LoaiHaoPhi Loai { get; set; }
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string DonVi { get; set; } = "";
        public double HaoPhi { get; set; }
        /// <summary>Vữa nguồn nếu dòng này tách từ cấp phối vữa.</summary>
        public string TuVua { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public bool LaPhanTram => DonVi == "%";
    }

    /// <summary>Giá một vật tư lấy từ bảng giá chung (mốc 2).</summary>
    public sealed class GiaVatTu
    {
        public string Ma { get; set; } = "";
        public string DonVi { get; set; } = "";
        public double Gia { get; set; }
        public double GiaThap { get; set; }
        public double GiaCao { get; set; }
        public int SoDong { get; set; }
        public string Tinh { get; set; } = "";
        public string Ky { get; set; } = "";
    }

    /// <summary>
    /// Bảng giá vật tư đọc từ <c>bang_gia_chung.csv</c> của kho giá: chỉ dòng đã khớp mã (chắc chắn hoặc người dùng chọn),
    /// kỳ mới nhất của mỗi tỉnh; nhiều khu vực/nhãn hàng thì lấy trung vị.
    /// </summary>
    public sealed class BangGiaVatTu
    {
        public Dictionary<string, GiaVatTu> Gia { get; } = new Dictionary<string, GiaVatTu>(StringComparer.OrdinalIgnoreCase);
        public string Nguon { get; set; } = "";
        public static BangGiaVatTu Rong() => new BangGiaVatTu { Nguon = "(chưa có bảng giá)" };

        /// <param name="ky">Chỉ lấy kỳ công bố này (ví dụ "2026-07", "2026-Q3"); null = kỳ mới nhất của mỗi tỉnh.</param>
        public static BangGiaVatTu Doc(string duongDan, string? tinh = null, string? khuVuc = null, string? ky = null)
        {
            var b = new BangGiaVatTu { Nguon = duongDan + (ky != null ? $" (kỳ {ky})" : "") };
            var dong = DocBang.DocDongCsv(File.ReadAllText(duongDan, Encoding.UTF8));
            if (dong.Count == 0) return b;
            var td = dong[0].Select(x => x.Trim()).ToList();
            int c(string ten) => td.IndexOf(ten);
            int iTinh = c("tinh"), iKy = c("ky"), iMa = c("ma_noi_bo"), iTt = c("trang_thai_khop"), iGqd = c("gia_quy_doi"), iDv = c("don_vi_dinh_muc"), iKv = c("khu_vuc");
            if (iMa < 0 || iGqd < 0) throw new FormatException($"'{duongDan}' không phải bảng giá chung (cần cột ma_noi_bo, gia_quy_doi).");
            string o(string[] d, int i) => i >= 0 && i < d.Length ? d[i].Trim() : "";
            var hop = dong.Skip(1)
                .Where(d => o(d, iMa).Length > 0 && (iTt < 0 || o(d, iTt) is "ChacChan" or "NguoiDungChon"))
                .Where(d => tinh == null || VanBan.Slug(o(d, iTinh)).StartsWith(VanBan.Slug(tinh)))
                .Where(d => khuVuc == null || VanBan.ChuanHoa(o(d, iKv)).Contains(VanBan.ChuanHoa(khuVuc)))
                .Where(d => ky == null || string.Equals(o(d, iKy), ky, StringComparison.OrdinalIgnoreCase))
                .Select(d => (Tinh: o(d, iTinh), Ky: o(d, iKy), Ma: o(d, iMa), Dv: o(d, iDv), Gia: VanBan.DocSo(o(d, iGqd))))
                .Where(x => x.Gia != null && x.Gia > 0).ToList();
            // Kỳ mới nhất của mỗi tỉnh.
            var kyMoi = hop.GroupBy(x => x.Tinh).ToDictionary(g => g.Key, g => g.Select(x => x.Ky).OrderByDescending(KyCongBo.KhoaSapXep).First());
            foreach (var g in hop.Where(x => kyMoi[x.Tinh] == x.Ky).GroupBy(x => x.Ma, StringComparer.OrdinalIgnoreCase))
            {
                var gia = g.Select(x => x.Gia!.Value).OrderBy(x => x).ToList();
                double tv = gia.Count % 2 == 1 ? gia[gia.Count / 2] : (gia[gia.Count / 2 - 1] + gia[gia.Count / 2]) / 2;
                var dau = g.First();
                b.Gia[g.Key] = new GiaVatTu
                {
                    Ma = g.Key, DonVi = dau.Dv, Gia = Math.Round(tv, 2), GiaThap = gia[0], GiaCao = gia[gia.Count - 1], SoDong = gia.Count,
                    Tinh = string.Join(", ", g.Select(x => x.Tinh).Distinct()), Ky = string.Join(", ", g.Select(x => x.Ky).Distinct()),
                };
            }
            return b;
        }

        public GiaVatTu? TimGia(string ma) => Gia.TryGetValue(ma, out var g) ? g : null;
    }

    /// <summary>Phân tích hao phí của một mã (cụ thể hoá theo thuộc tính công việc) và tính đơn giá vật liệu từ bảng giá.</summary>
    public static class PhanTichVatTu
    {
        private static readonly Regex RxMau = new Regex(@"\{(\w+)(?::([^}]*))?\}", RegexOptions.Compiled);

        /// <summary>Thay mẫu {thuoc_tinh:mac_dinh}; trả null trong <paramref name="thieu"/> nếu không có giá trị và không có mặc định.</summary>
        public static string ThayMau(string ma, ThuocTinhCongViec? tt, out string? thieu)
        {
            string? t = null;
            var kq = RxMau.Replace(ma, m =>
            {
                var v = tt?.GiaTriMau(m.Groups[1].Value);
                if (v == null && m.Groups[2].Success) v = m.Groups[2].Value;
                if (v == null) { t = m.Groups[1].Value; return m.Value; }
                return v.Replace("x", "X");
            });
            thieu = t;
            return ChuanMaVatTu(kq);
        }

        /// <summary>Thép tròn D6, D8 dùng chung mã thép cuộn.</summary>
        public static string ChuanMaVatTu(string ma) => ma is "THEP.D6" or "THEP.D8" ? "THEP.CUON" : ma;

        public static List<HaoPhiCuThe> CuTheHoa(MaDinhMuc m, ThuocTinhCongViec? tt, BangTraDinhMuc bang)
        {
            var kq = new List<HaoPhiCuThe>();
            foreach (var h in m.HaoPhi)
            {
                var ma = ThayMau(h.Ma, tt, out var thieu);
                var ghiChu = thieu != null ? $"chưa có giá trị '{thieu}' để chọn vật tư" : "";
                if (h.Loai == LoaiHaoPhi.VL && bang.CapPhoi.TryGetValue(ma, out var cp))
                {
                    foreach (var (vt, dv, luong) in cp.ThanhPhan)
                        kq.Add(new HaoPhiCuThe { Loai = LoaiHaoPhi.VL, Ma = ChuanMaVatTu(vt), Ten = vt, DonVi = dv, HaoPhi = Math.Round(h.HaoPhi * luong, 6), TuVua = ma });
                    continue;
                }
                if (h.Loai == LoaiHaoPhi.VL && (ma.StartsWith("VXM.") || ma.StartsWith("VBT.")) && thieu == null)
                    ghiChu = $"chưa có cấp phối '{ma}' trong {BangTraDinhMuc.TepCapPhoi}";
                kq.Add(new HaoPhiCuThe { Loai = h.Loai, Ma = ma, Ten = h.Ten, DonVi = h.DonVi, HaoPhi = h.HaoPhi, GhiChu = ghiChu });
            }
            return kq;
        }

        /// <summary>
        /// Cụ thể hoá với mọi biến thể của mẫu: BT.M{mac:250} → mọi mã BT.M… có trong danh mục vật tư, VBT.M{mac}.DA{da} → mọi cấp phối khớp.
        /// Dùng cho kiểm tra vật tư chưa có giá, để không sót mác/đường kính/độ dày khác mặc định.
        /// </summary>
        public static List<HaoPhiCuThe> CuTheHoaMoiBien(MaDinhMuc m, BangTraDinhMuc bang, DanhMucVatTu dm)
        {
            var kq = CuTheHoa(m, null, bang);
            foreach (var h in m.HaoPhi.Where(h => h.Loai == LoaiHaoPhi.VL && h.Ma.Contains("{")))
            {
                var rx = new Regex("^" + string.Join("[A-Z0-9]+", RxMau.Split(h.Ma).Where((_, i) => i % 3 == 0).Select(Regex.Escape)) + "$", RegexOptions.IgnoreCase);
                foreach (var ma in dm.Muc.Select(x => x.Ma).Where(x => rx.IsMatch(x)))
                    kq.Add(new HaoPhiCuThe { Loai = LoaiHaoPhi.VL, Ma = ChuanMaVatTu(ma), Ten = h.Ten, DonVi = h.DonVi, HaoPhi = h.HaoPhi });
                foreach (var cp in bang.CapPhoi.Values.Where(c => rx.IsMatch(c.MaVua)))
                    foreach (var (vt, dv, luong) in cp.ThanhPhan)
                        kq.Add(new HaoPhiCuThe { Loai = LoaiHaoPhi.VL, Ma = ChuanMaVatTu(vt), Ten = vt, DonVi = dv, HaoPhi = h.HaoPhi * luong, TuVua = cp.MaVua });
            }
            return kq;
        }

        /// <summary>Đơn giá vật liệu cho 1 đơn vị định mức (đồng) và danh sách vật tư thiếu giá.</summary>
        public static (double DonGiaVL, List<string> ThieuGia) DonGiaVatLieu(List<HaoPhiCuThe> hp, BangGiaVatTu gia)
        {
            double tong = 0;
            var thieu = new List<string>();
            foreach (var h in hp.Where(h => h.Loai == LoaiHaoPhi.VL && !h.LaPhanTram))
            {
                var g = gia.TimGia(h.Ma);
                if (g == null) { thieu.Add(h.Ma); continue; }
                var hs = VanBan.HeSoQuyDoiGia(VanBan.ChuanHoaDonVi(g.DonVi), VanBan.ChuanHoaDonVi(h.DonVi));
                if (hs == null) { thieu.Add($"{h.Ma} (giá theo '{g.DonVi}', hao phí theo '{h.DonVi}')"); continue; }
                tong += h.HaoPhi * g.Gia * hs.Value;
            }
            var pt = hp.Where(h => h.Loai == LoaiHaoPhi.VL && h.LaPhanTram).Sum(h => h.HaoPhi);
            return (Math.Round(tong * (1 + pt / 100), 0), thieu.Distinct().ToList());
        }
    }

    /// <summary>Kết quả lệnh <c>dinhmuc kiemtra</c>.</summary>
    public sealed class KetQuaKiemTra
    {
        /// <summary>Vật tư có trong hao phí nhưng chưa có giá: mã → các mã định mức dùng nó.</summary>
        public SortedDictionary<string, List<string>> ChuaCoGia { get; } = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
        public SortedDictionary<string, List<string>> KhongCoTrongDanhMuc { get; } = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
        public List<string> CoGia { get; } = new List<string>();
        public List<string> MaThieuHaoPhi { get; } = new List<string>();
        public List<string> LoiKhac { get; } = new List<string>();
        public int SoMa, SoTrich, SoChua, SoTamTinh, SoDongHaoPhi, SoDongHaoPhiUoc;
        public int SoVatTu => ChuaCoGia.Count + CoGia.Count;

        public static KetQuaKiemTra Chay(BangTraDinhMuc bang, DanhMucVatTu dm, BangGiaVatTu gia)
        {
            var kq = new KetQuaKiemTra { SoMa = bang.Ma.Count };
            kq.LoiKhac.AddRange(bang.CanhBao);
            var dungBoi = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            foreach (var m in bang.Ma)
            {
                switch (m.DoiChieu) { case MucDoiChieu.Trich: kq.SoTrich++; break; case MucDoiChieu.TamTinh: kq.SoTamTinh++; break; default: kq.SoChua++; break; }
                kq.SoDongHaoPhi += m.HaoPhi.Count;
                kq.SoDongHaoPhiUoc += m.HaoPhi.Count(h => h.Nguon.StartsWith("ước", StringComparison.OrdinalIgnoreCase));
                if (m.HaoPhi.Count == 0) { kq.MaThieuHaoPhi.Add(m.MaHieu); continue; }
                foreach (var g in m.GoiY.Where(g => bang.TheoMa(g) == null)) kq.LoiKhac.Add($"Mã {m.MaHieu}: mã gợi ý '{g}' không có trong bảng tra.");
                foreach (var h in PhanTichVatTu.CuTheHoaMoiBien(m, bang, dm).Where(h => h.Loai == LoaiHaoPhi.VL && !h.LaPhanTram))
                {
                    if (h.GhiChu.Length > 0) kq.LoiKhac.Add($"Mã {m.MaHieu}: {h.GhiChu}.");
                    if (!dungBoi.TryGetValue(h.Ma, out var s)) dungBoi[h.Ma] = s = new SortedSet<string>(StringComparer.Ordinal);
                    s.Add(m.MaHieu);
                    var muc = dm.TheoMa(h.Ma);
                    if (muc != null && VanBan.HeSoQuyDoiGia(muc.DonVi, VanBan.ChuanHoaDonVi(h.DonVi)) == null)
                        kq.LoiKhac.Add($"Mã {m.MaHieu}: vật tư {h.Ma} hao phí theo '{h.DonVi}' nhưng danh mục vật tư tính theo '{muc.DonVi}'.");
                }
            }
            foreach (var kv in dungBoi)
            {
                if (dm.TheoMa(kv.Key) == null) kq.KhongCoTrongDanhMuc[kv.Key] = kv.Value.ToList();
                if (gia.TimGia(kv.Key) == null) kq.ChuaCoGia[kv.Key] = kv.Value.ToList();
                else kq.CoGia.Add(kv.Key);
            }
            kq.LoiKhac.Sort(StringComparer.Ordinal);
            return kq;
        }
    }
}
