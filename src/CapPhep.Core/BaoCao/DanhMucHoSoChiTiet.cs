using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;

namespace CapPhep.Core.BaoCao
{
    /// <summary>Một dòng trong danh mục hồ sơ (Tên có đánh dấu «đỏ» cho thông tin lấy từ GCN, ‹vàng› cho chỗ thiếu).</summary>
    public sealed class MucHoSoCanNop
    {
        public int Stt { get; set; }
        public string Ten { get; set; } = "";
        public string PhienBan { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public bool TheoLuat { get; set; }
        /// <summary>Mã văn bản phần mềm lập được tương ứng (null nếu anh chuẩn bị ngoài phần mềm).</summary>
        public string? VanBan { get; set; }
        /// <summary>Mã ổn định của mục (bộ|bộ nguồn#thứ tự trong cấu hình) để lưu dấu "đã có".</summary>
        public string Ma { get; set; } = "";
    }

    /// <summary>Một bộ hồ sơ (thẩm định BCNCKT, cấp phép…) cần nộp.</summary>
    public sealed class BoHoSoCanNop
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string CanCu { get; set; } = "";
        public string NopTai { get; set; } = "";
        public List<MucHoSoCanNop> Muc { get; set; } = new List<MucHoSoCanNop>();
    }

    /// <summary>Lập danh mục hồ sơ từng thủ tục theo kết quả phân loại, từ CauHinh/danh_muc_ho_so.json.</summary>
    public static class DanhMucHoSoChiTiet
    {
        public static List<BoHoSoCanNop> Lap(KetQuaPhanLoai kq, CauHinhCapPhep? ch = null)
        {
            ch ??= CauHinhCapPhep.MacDinh();
            var hs = kq.HoSo;
            var ds = new List<BoHoSoCanNop>();
            BoHoSoCauHinh? Bo(string ma) => ch.DanhMucHoSo.Bo.FirstOrDefault(b => b.Ma == ma);

            var maBc = kq.ChiLapBaoCaoKTKT ? "KTKT" : kq.ThamDinhTaiCoQuanChuyenMon ? "BCNCKT_CQCM" : "BCNCKT";
            Them(ds, Bo(maBc), kq, kq.ThamDinhTaiCoQuanChuyenMon && !kq.ChiLapBaoCaoKTKT ? CatGon(kq.CoQuanThamDinh) : "Người quyết định đầu tư (cơ quan/đơn vị được giao thẩm định)", null);
            if (kq.CoCongTrinhThamDinhPccc) Them(ds, Bo("PCCC"), kq, "Cơ quan Công an có thẩm quyền (Cảnh sát PCCC và CNCH)", null);
            if (!kq.MienGiayPhepToanDuAn) Them(ds, Bo("GPXD"), kq, CatGon(kq.CoQuanCapPhep), null);
            if (!hs.TruongHopDacBietMienPhep)
            {
                var kc = Bo("KHOICONG");
                Them(ds, kc, kq, "Cơ quan quản lý nhà nước về xây dựng tại địa phương", kq.MienGiayPhepToanDuAn && kc?.KemBoKhiMien != null ? Bo(kc.KemBoKhiMien) : null);
            }
            return ds;
        }

        private static void Them(List<BoHoSoCanNop> ds, BoHoSoCauHinh? cfg, KetQuaPhanLoai kq, string nopTai, BoHoSoCauHinh? kem)
        {
            if (cfg == null) return;
            var bo = new BoHoSoCanNop { Ma = cfg.Ma, Ten = cfg.Ten, CanCu = cfg.CanCu, NopTai = nopTai };
            int stt = 1;
            string CanCuDu(string c, string maBo) =>
                c.StartsWith("Đ", StringComparison.Ordinal) || c.StartsWith("Mẫu", StringComparison.Ordinal) ? (maBo == "PCCC" ? "NĐ 105/2025 " : "NĐ 217/2026 ") + c : c;
            void ThemMuc(MucHoSoCauHinh m, string? ghiTruoc, string maNguon, int thuTu)
            {
                if (!DatDieuKien(m.DieuKien, kq)) return;
                if (ghiTruoc != null && m.KhongKhiMien) return;
                bo.Muc.Add(new MucHoSoCanNop
                {
                    Stt = stt++, Ten = DienCho(m.Ten, kq.HoSo), PhienBan = m.PhienBan, TheoLuat = m.Luat, VanBan = m.VanBan, Ma = cfg.Ma + "|" + maNguon + "#" + thuTu,
                    GhiChu = (ghiTruoc ?? "") + (m.Luat ? CanCuDu(m.CanCu, ghiTruoc != null ? "GPXD" : cfg.Ma) : "Theo thực tế hồ sơ" + (m.CanCu != "" ? " – " + CanCuDu(m.CanCu, cfg.Ma) : "")),
                });
            }
            for (int i = 0; i < cfg.Muc.Count; i++) ThemMuc(cfg.Muc[i], null, cfg.Ma, i);
            if (kem != null) for (int i = 0; i < kem.Muc.Count; i++) ThemMuc(kem.Muc[i], "Kèm theo Luật XD Đ43 k3 b (hồ sơ tương ứng hồ sơ GPXD, không gồm đơn) – ", kem.Ma, i);
            ds.Add(bo);
        }

        private static bool DatDieuKien(string? dk, KetQuaPhanLoai kq)
        {
            if (string.IsNullOrWhiteSpace(dk)) return true;
            bool phu = dk!.StartsWith("!", StringComparison.Ordinal);
            var ten = dk.TrimStart('!');
            bool v = ten switch
            {
                "PCCC" => kq.CoCongTrinhThamDinhPccc,
                "SuaChua" => kq.HoSo.LoaiCongViec == LoaiCongViec.SuaChuaCaiTao || kq.HoSo.LoaiCongViec == LoaiCongViec.SuaChuaBenTrong,
                "CQCM" => kq.ThamDinhTaiCoQuanChuyenMon,
                "Mien" => kq.MienGiayPhepToanDuAn,
                _ => true,
            };
            return phu ? !v : v;
        }

        /// <summary>Thay {GCN}, {CDT}, {MSDN}, {DuAn} bằng thông tin hồ sơ (đánh dấu đỏ «…», thiếu thì vàng ‹…›).</summary>
        public static string DienCho(string mau, HoSoDuAn hs) => mau
            .Replace("{GCN}", MoTaGcn(hs))
            .Replace("{CDT}", Do(hs.NhaDauTu, "tên chủ đầu tư"))
            .Replace("{MSDN}", hs.MaSoDoanhNghiep != "" ? "mã số «" + Sach(hs.MaSoDoanhNghiep) + "»" : "‹mã số doanh nghiệp›")
            .Replace("{DuAn}", Do(hs.TenDuAn, "tên dự án"));

        /// <summary>"Giấy chứng nhận đăng ký đầu tư mã số «…» do «…» cấp «lần đầu ngày …»" (đánh dấu đỏ).</summary>
        public static string MoTaGcn(HoSoDuAn hs) =>
            "Giấy chứng nhận đăng ký đầu tư mã số " + Do(hs.MaSoDuAn, "mã số dự án") +
            " do " + Do(hs.CoQuanCapGcn, "cơ quan cấp") + " cấp" +
            (hs.NgayCapGcn != "" ? " «" + Sach(hs.NgayCapGcn) + "»" : " ‹ngày cấp›");

        private static string Do(string? v, string thieu) => string.IsNullOrWhiteSpace(v) ? "‹" + thieu + "›" : "«" + Sach(v!.Trim()) + "»";

        public static string Sach(string s) => new string(s.Where(c => "«»‹›⟦⟧⟨⟩".IndexOf(c) < 0).ToArray());

        /// <summary>Bỏ đánh dấu, để hiện chữ trơn.</summary>
        public static string ChuTron(string s) => Sach(s);

        /// <summary>Bỏ phần căn cứ sau " – " và ngoặc chứa NĐ/Điều trong tên cơ quan do bộ phân loại ghi.</summary>
        public static string CatGon(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            int i = s.IndexOf(" – ", StringComparison.Ordinal);
            s = i > 0 ? s.Substring(0, i) : s;
            s = Regex.Replace(s, @"\s*\([^()]*(NĐ|Điều|nếu được giao)[^()]*\)", "");
            return s.Trim();
        }
    }
}
