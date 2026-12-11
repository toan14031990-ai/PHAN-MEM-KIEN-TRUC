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
    /// <summary>
    /// Nhập hao phí từ tệp định mức thật (Excel/CSV chép từ văn bản hoặc xuất từ phần mềm dự toán, dạng
    /// "Mã hiệu | Thành phần hao phí | Đơn vị | Định mức": dòng có mã hiệu mở một công tác, dòng "Vật liệu"/"Nhân công"/"Máy thi công"
    /// chia nhóm, các dòng sau là thành phần). Hao phí của mã có trong tệp được thay hoàn toàn; tên vật liệu khớp sang mã vật tư.
    /// </summary>
    public static class NhapDinhMuc
    {
        public sealed class KetQua
        {
            public Dictionary<string, List<ThanhPhanHaoPhi>> HaoPhi { get; } = new Dictionary<string, List<ThanhPhanHaoPhi>>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, string> TenCongTac { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public List<string> VatLieuChuaKhop { get; } = new List<string>();
            public List<string> CanhBao { get; } = new List<string>();
        }

        /// <summary>Dòng "Vữa …" trong định mức: giữ mã vữa (theo mác) của bảng tra, phân tích tiếp bằng cấp phối.</summary>
        private const string MaVua = "@VUA";

        private static readonly string[] TenMa = { "ma hieu", "ma hieu dinh muc", "ma dinh muc", "ma" };
        private static readonly string[] TenTp = { "thanh phan hao phi", "thanh phan", "ten cong tac thanh phan hao phi", "noi dung", "ten" };
        private static readonly string[] TenDv = { "don vi", "dvt", "don vi tinh" };
        private static readonly string[] TenHp = { "dinh muc", "hao phi", "luong", "so luong", "gia tri" };

        public static KetQua Doc(string duongDan, DanhMucVatTu dm)
        {
            var kq = new KetQua();
            var khop = new KhopVatTu(dm);
            var nguon = "nhập từ " + Path.GetFileName(duongDan);
            foreach (var b in DocBang.DocTep(duongDan))
            {
                int hdr = -1, iMa = -1, iTp = -1, iDv = -1, iHp = -1;
                for (int r = 0; r < Math.Min(30, b.Dong.Count) && hdr < 0; r++)
                {
                    var td = Enumerable.Range(0, b.SoCot).Select(c => VanBan.ChuanHoa(b.Chu(r, c))).ToList();
                    iMa = Tim(td, TenMa); iTp = Tim(td, TenTp); iDv = Tim(td, TenDv); iHp = Tim(td, TenHp);
                    if (iMa >= 0 && iTp >= 0 && iDv >= 0 && iHp >= 0) hdr = r;
                }
                if (hdr < 0) { kq.CanhBao.Add($"Bảng '{b.Ten}': không thấy tiêu đề Mã hiệu / Thành phần hao phí / Đơn vị / Định mức, bỏ qua."); continue; }
                string? ma = null;
                LoaiHaoPhi loai = LoaiHaoPhi.VL;
                for (int r = hdr + 1; r < b.Dong.Count; r++)
                {
                    var m = b.Chu(r, iMa).Trim().ToUpperInvariant();
                    var ten = b.Chu(r, iTp);
                    if (m.Length > 0 && DanhSachCongViec.RxMaHieu.IsMatch(m))
                    {
                        ma = m; loai = LoaiHaoPhi.VL;
                        kq.HaoPhi[ma] = new List<ThanhPhanHaoPhi>();
                        kq.TenCongTac[ma] = ten;
                        continue;
                    }
                    if (ma == null || ten.Length == 0) continue;
                    var t = VanBan.ChuanHoa(ten);
                    var hp = DocSoDinhMuc(b.O(r, iHp));
                    if (hp == null)
                    {
                        if (Regex.IsMatch(t, @"^(a |a\. )?vat lieu")) loai = LoaiHaoPhi.VL;
                        else if (Regex.IsMatch(t, @"^(b |b\. )?nhan cong")) loai = LoaiHaoPhi.NC;
                        else if (Regex.IsMatch(t, @"^(c |c\. )?may")) loai = LoaiHaoPhi.M;
                        continue;
                    }
                    var dv = b.Chu(r, iDv);
                    var tp = new ThanhPhanHaoPhi { Loai = loai, Ten = ten, DonVi = dv.Trim() == "%" ? "%" : VanBan.ChuanHoaDonVi(dv), HaoPhi = hp.Value, Nguon = nguon };
                    if (loai == LoaiHaoPhi.NC) tp.Ma = "NC." + (Regex.Match(ten.Replace(',', '.'), @"\d(?:\.\d)?/7") is { Success: true } bac ? bac.Value : VanBan.Slug(ten));
                    else if (loai == LoaiHaoPhi.M) tp.Ma = "M." + VanBan.Slug(ten).ToUpperInvariant();
                    else if (tp.LaPhanTram || t.StartsWith("vat lieu khac")) { tp.Ma = "VLKHAC"; tp.DonVi = "%"; }
                    else if (t.StartsWith("vua")) tp.Ma = MaVua;
                    else
                    {
                        var d = new DongGia { TenGoc = ten, TenChuan = ten, DonVi = tp.DonVi, GiaTruocThue = 1 };
                        khop.Khop(d);
                        if (d.TrangThai == TrangThaiKhop.ChacChan) tp.Ma = d.MaNoiBo;
                        else { tp.Ma = "?" + ten; tp.GoiYMa.AddRange(d.GoiY.Select(g => g.Ma)); kq.VatLieuChuaKhop.Add($"{ma}: {ten} ({dv})" + (d.GoiY.Count > 0 ? " – gợi ý " + string.Join(", ", d.GoiY.Select(g => g.Ma)) : "")); }
                    }
                    kq.HaoPhi[ma].Add(tp);
                }
            }
            return kq;
        }

        /// <summary>Ghi hao phí đã nhập vào <c>hao_phi_dinh_muc.csv</c> của thư mục bảng tra (thay các mã có trong tệp nhập).</summary>
        public static (int DaThay, List<string> KhongCoTrongBang) GhiVaoBangTra(KetQua nhap, string thuMuc)
        {
            if (!File.Exists(Path.Combine(thuMuc, BangTraDinhMuc.TepMa))) BangTraDinhMuc.XuatMacDinh(thuMuc);
            var bang = BangTraDinhMuc.DocThuMuc(thuMuc);
            var khongCo = nhap.HaoPhi.Keys.Where(m => bang.TheoMa(m) == null).OrderBy(x => x, StringComparer.Ordinal).ToList();
            int n = 0;
            foreach (var kv in nhap.HaoPhi.Where(kv => kv.Value.Count > 0))
            {
                var m = bang.TheoMa(kv.Key);
                if (m == null) continue;
                // Giữ mẫu vật liệu theo thuộc tính (BT.M{mac}) nếu tệp nhập ghi một mác cụ thể của cùng loại.
                var cu = m.HaoPhi.ToList();
                m.HaoPhi.Clear();
                foreach (var tp in kv.Value)
                {
                    var mau = tp.Ma == MaVua
                        ? cu.FirstOrDefault(c => c.Loai == LoaiHaoPhi.VL && (c.Ma.StartsWith("VXM.") || c.Ma.StartsWith("VBT.")))
                        : cu.FirstOrDefault(c => c.Loai == LoaiHaoPhi.VL && c.Ma.Contains("{")
                                                 && (TienTo(c.Ma) == TienTo(tp.Ma) || tp.GoiYMa.Any(g => TienTo(g) == TienTo(c.Ma))));
                    if (mau != null) tp.Ma = mau.Ma;
                    else if (tp.Ma == MaVua) tp.Ma = "?" + tp.Ten;
                    m.HaoPhi.Add(tp);
                }
                n++;
            }
            var sb = new StringBuilder();
            foreach (var l in BangTraDinhMuc.DocTaiNguyen(BangTraDinhMuc.TepHaoPhi).Replace("\r", "").Split('\n').TakeWhile(l => l.StartsWith("#"))) sb.Append(l).Append('\n');
            sb.Append("ma_hieu,loai,ma,ten,don_vi,hao_phi,nguon\n");
            foreach (var m in bang.Ma)
                foreach (var h in m.HaoPhi)
                    sb.Append(string.Join(",", new[] { m.MaHieu, h.Loai.ToString(), h.Ma, h.Ten, h.DonVi, h.HaoPhi.ToString("0.######", CultureInfo.InvariantCulture), h.Nguon }.Select(KhoGia.Csv))).Append('\n');
            KhoGia.GhiUtf8Bom(Path.Combine(thuMuc, BangTraDinhMuc.TepHaoPhi), sb.ToString());
            return (n, khongCo);
        }

        /// <summary>
        /// Số trong văn bản định mức theo quy ước Việt Nam: dấu phẩy là thập phân ("1,015" = 1,015), dấu chấm là phân nghìn
        /// ("1.005" = 1005) – khác bảng giá, nơi "1,015" thường là nghìn đồng.
        /// </summary>
        public static double? DocSoDinhMuc(object? o)
        {
            if (o is double or float or int or long or decimal) return VanBan.DocSo(o);
            var s = (o?.ToString() ?? "").Trim().Replace(" ", "");
            if (s.Length == 0 || !(char.IsDigit(s[0]) || s.Length > 1 && s[0] == '-' && char.IsDigit(s[1]))) return null;
            if (s.Contains(",")) s = s.Replace(".", "").Replace(',', '.');
            else if (Regex.IsMatch(s, @"^-?\d{1,3}(\.\d{3})+$")) s = s.Replace(".", "");
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
        }

        private static string TienTo(string ma) { int i = ma.IndexOf('.'); return i > 0 ? ma.Substring(0, i) : ma; }

        private static int Tim(List<string> td, string[] ten)
        {
            foreach (var t in ten) { int i = td.IndexOf(t); if (i >= 0) return i; }
            return -1;
        }
    }
}
