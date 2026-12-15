using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CapPhep.Core.BaoCao;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using static CapPhep.TepTin.VanBanWord;

namespace CapPhep.TepTin
{
    /// <summary>Một văn bản trong bộ hồ sơ.</summary>
    public sealed class VanBanHoSo
    {
        public string Ma { get; set; } = "";
        public string TenTep { get; set; } = "";
        public string TenVanBan { get; set; } = "";
        public string CanCu { get; set; } = "";
        public string NopCho { get; set; } = "";
        public string DuongDan { get; set; } = "";
    }

    public sealed class KetQuaXuatBoHoSo
    {
        public string ThuMuc { get; set; } = "";
        public List<VanBanHoSo> VanBan { get; set; } = new List<VanBanHoSo>();
    }

    /// <summary>
    /// Xuất bộ hồ sơ Word theo kết quả phân loại: tờ trình / văn bản đề nghị thẩm định (Phụ lục I NĐ 217/2026), khung thuyết minh
    /// BCNCKT hoặc BC KTKT, đơn đề nghị cấp GPXD (Mẫu 01 Phụ lục II NĐ 217/2026), thông báo khởi công (Luật XD 2025 Điều 43 k3, Điều 48 k1 đ),
    /// đề nghị thẩm định thiết kế PCCC (Mẫu PC11 NĐ 105/2025), kèm danh mục hồ sơ.
    /// Chữ đỏ = phần mềm tự điền (cần kiểm tra); nền vàng = còn thiếu.
    /// </summary>
    public static class XuatBoHoSo
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>Chọn các văn bản cần lập theo kết quả phân loại (không ghi tệp).</summary>
        public static List<VanBanHoSo> ChonVanBan(KetQuaPhanLoai kq, CauHinhCapPhep? ch = null)
        {
            var ds = new List<VanBanHoSo>
            {
                new VanBanHoSo { Ma = "DanhMuc", TenTep = "00 Danh mục bộ hồ sơ.docx", TenVanBan = "Danh mục bộ hồ sơ và hướng dẫn kiểm tra", CanCu = "Kết quả phân loại" },
                new VanBanHoSo { Ma = "KetQua", TenTep = "01 Kết quả phân loại.docx", TenVanBan = "Kết quả phân loại dự án (hạng cháy nổ, cấp, nhóm, loại hồ sơ) kèm căn cứ", CanCu = "Lưu nội bộ" },
            };
            int so = 2;
            string Ten(string s) => $"{so++:00} {s}.docx";
            if (kq.ChiLapBaoCaoKTKT)
            {
                ds.Add(new VanBanHoSo { Ma = "Mau04", TenTep = Ten("Văn bản đề nghị thẩm định Báo cáo KTKT (Mẫu 04 PL I NĐ 217)"), TenVanBan = "Văn bản đề nghị thẩm định Báo cáo kinh tế - kỹ thuật",
                    CanCu = "Mẫu số 04 Phụ lục I NĐ 217/2026/NĐ-CP", NopCho = "Cơ quan/đơn vị được người quyết định đầu tư giao thẩm định" });
                ds.Add(new VanBanHoSo { Ma = "KhungKTKT", TenTep = Ten("Khung thuyết minh Báo cáo kinh tế - kỹ thuật"), TenVanBan = "Khung thuyết minh Báo cáo kinh tế - kỹ thuật",
                    CanCu = "Luật Xây dựng 2025 Điều 25; NĐ 217/2026 Điều 30 khoản 1", NopCho = "Kèm văn bản đề nghị thẩm định" });
            }
            else
            {
                if (kq.ThamDinhTaiCoQuanChuyenMon)
                    ds.Add(new VanBanHoSo { Ma = "Mau01", TenTep = Ten("Tờ trình thẩm định BCNCKT (Mẫu 01 PL I NĐ 217)"), TenVanBan = "Tờ trình thẩm định Báo cáo nghiên cứu khả thi",
                        CanCu = "Mẫu số 01 Phụ lục I NĐ 217/2026/NĐ-CP; Điều 32, 35", NopCho = CatGon(kq.CoQuanThamDinh) });
                ds.Add(new VanBanHoSo { Ma = "Mau05", TenTep = Ten("Văn bản đề nghị thẩm định BCNCKT (Mẫu 05 PL I NĐ 217)"), TenVanBan = "Văn bản đề nghị thẩm định Báo cáo nghiên cứu khả thi",
                    CanCu = "Mẫu số 05 Phụ lục I NĐ 217/2026/NĐ-CP; Điều 31", NopCho = "Cơ quan/đơn vị được người quyết định đầu tư giao thẩm định" });
                ds.Add(new VanBanHoSo { Ma = "KhungNCKT", TenTep = Ten("Khung thuyết minh Báo cáo nghiên cứu khả thi"), TenVanBan = "Khung thuyết minh Báo cáo nghiên cứu khả thi",
                    CanCu = "Luật Xây dựng 2025 Điều 24; NĐ 217/2026 Điều 29", NopCho = "Kèm tờ trình / văn bản đề nghị thẩm định" });
            }
            if (kq.CoCongTrinhThamDinhPccc)
                ds.Add(new VanBanHoSo { Ma = "PC11", TenTep = Ten("Đề nghị thẩm định thiết kế về PCCC (Mẫu PC11 NĐ 105)"), TenVanBan = "Văn bản đề nghị thẩm định thiết kế về phòng cháy và chữa cháy",
                    CanCu = "Mẫu số PC11 NĐ 105/2025/NĐ-CP; Điều 9 khoản 4", NopCho = "Cơ quan Công an có thẩm quyền" });
            if (!kq.MienGiayPhepToanDuAn)
                ds.Add(new VanBanHoSo { Ma = "DonGPXD", TenTep = Ten("Đơn đề nghị cấp giấy phép xây dựng (Mẫu 01 PL II NĐ 217)"), TenVanBan = "Đơn đề nghị cấp giấy phép xây dựng",
                    CanCu = "Mẫu số 01 Phụ lục II NĐ 217/2026/NĐ-CP; Điều 57", NopCho = CatGon(kq.CoQuanCapPhep) });
            if (!kq.HoSo.TruongHopDacBietMienPhep)
                ds.Add(new VanBanHoSo { Ma = "KhoiCong", TenTep = Ten("Thông báo khởi công xây dựng"), TenVanBan = "Thông báo khởi công xây dựng công trình",
                    CanCu = "Luật Xây dựng 2025 Điều 43 khoản 3, Điều 48 khoản 1 điểm đ", NopCho = "Cơ quan quản lý nhà nước về xây dựng tại địa phương" });
            foreach (var bo in DanhMucHoSoChiTiet.Lap(kq, ch))
                ds.Add(new VanBanHoSo { Ma = "DM_" + bo.Ma, TenTep = Ten("Danh mục " + TenNgan(bo.Ma)), TenVanBan = "Danh mục " + bo.Ten.ToLowerInvariant(),
                    CanCu = bo.CanCu, NopCho = bo.NopTai });
            return ds;
        }

        private static string TenNgan(string ma) => ma switch
        {
            "BCNCKT_CQCM" => "hồ sơ BCNCKT và thiết kế cơ sở",
            "BCNCKT" => "hồ sơ BCNCKT",
            "KTKT" => "hồ sơ BC KTKT",
            "PCCC" => "hồ sơ thẩm định PCCC",
            "GPXD" => "hồ sơ cấp phép xây dựng",
            "KHOICONG" => "hồ sơ thông báo khởi công",
            _ => "hồ sơ " + ma,
        };

        /// <summary>Ghi bộ hồ sơ vào thư mục con mang tên dự án trong <paramref name="thuMucGoc"/>.</summary>
        /// <param name="soLieuMau">true khi số liệu công trình vẫn là số liệu mẫu: các số này được tô vàng và danh mục ghi cảnh báo.</param>
        public static KetQuaXuatBoHoSo Xuat(KetQuaPhanLoai kq, string thuMucGoc, bool soLieuMau = false, CauHinhCapPhep? ch = null)
        {
            ch ??= CauHinhCapPhep.MacDinh();
            var ten = TenThuMuc(kq.HoSo.TenDuAn);
            var thuMuc = Path.Combine(thuMucGoc, "Bộ hồ sơ - " + ten);
            if (Directory.Exists(thuMuc)) thuMuc += " " + DateTime.Now.ToString("yyyy-MM-dd HH'h'mm", Vi);
            Directory.CreateDirectory(thuMuc);
            var ds = ChonVanBan(kq, ch);
            var danhMuc = DanhMucHoSoChiTiet.Lap(kq, ch);
            var g = new BoGhi(kq, ch, soLieuMau);
            foreach (var vb in ds)
            {
                vb.DuongDan = Path.Combine(thuMuc, vb.TenTep);
                switch (vb.Ma)
                {
                    case "DanhMuc": break;   // ghi sau cùng
                    case "KetQua": XuatWord.Ghi(kq, vb.DuongDan); break;
                    case "Mau01": g.ToTrinh(vb.DuongDan, LoaiToTrinh.Mau01); break;
                    case "Mau04": g.ToTrinh(vb.DuongDan, LoaiToTrinh.Mau04); break;
                    case "Mau05": g.ToTrinh(vb.DuongDan, LoaiToTrinh.Mau05); break;
                    case "KhungNCKT": g.KhungNCKT(vb.DuongDan); break;
                    case "KhungKTKT": g.KhungKTKT(vb.DuongDan); break;
                    case "PC11": g.PC11(vb.DuongDan); break;
                    case "DonGPXD": g.DonGPXD(vb.DuongDan); break;
                    case "KhoiCong": g.ThongBaoKhoiCong(vb.DuongDan); break;
                    default:
                        if (vb.Ma.StartsWith("DM_", StringComparison.Ordinal))
                            g.DanhMucMotBo(vb.DuongDan, danhMuc.First(b => "DM_" + b.Ma == vb.Ma));
                        break;
                }
            }
            g.DanhMuc(ds[0].DuongDan, ds, danhMuc);
            return new KetQuaXuatBoHoSo { ThuMuc = thuMuc, VanBan = ds };
        }

        public static string TenThuMuc(string tenDuAn)
        {
            var s = string.IsNullOrWhiteSpace(tenDuAn) ? "Dự án" : tenDuAn.Trim();
            foreach (var c in Path.GetInvalidFileNameChars().Concat(new[] { '<', '>', ':', '"', '/', '\\', '|', '?', '*' })) s = s.Replace(c, ' ');
            s = Regex.Replace(s, @"\s+", " ").Trim().TrimEnd('.');
            return s.Length > 80 ? s.Substring(0, 80).Trim() : s;
        }

        /// <summary>Bỏ phần căn cứ sau dấu " – " trong tên cơ quan do bộ phân loại ghi.</summary>
        internal static string CatGon(string s) => DanhMucHoSoChiTiet.CatGon(s);

        internal enum LoaiToTrinh { Mau01, Mau04, Mau05 }

        // =====================================================================================
        private sealed class BoGhi
        {
            private readonly KetQuaPhanLoai _kq;
            private readonly HoSoDuAn _hs;
            private readonly CauHinhCapPhep _ch;
            private readonly bool _mau;

            public BoGhi(KetQuaPhanLoai kq, CauHinhCapPhep ch, bool soLieuMau) { _kq = kq; _hs = kq.HoSo; _ch = ch; _mau = soLieuMau; }

            // ---------------------------------------------------------------- dữ liệu chung
            private string Cdt => D(_hs.NhaDauTu, "Tên chủ đầu tư");
            private string CdtHoa => D(_hs.NhaDauTu.ToUpper(Vi), "TÊN CHỦ ĐẦU TƯ");
            private string TenDA => D(_hs.TenDuAn, "Tên dự án");
            private string Tinh
            {
                get
                {
                    var m = Regex.Matches(_hs.DiaDiem ?? "", @"(?:tỉnh|thành phố|TP\.?)\s+([^,\.;\n]+)", RegexOptions.IgnoreCase);
                    return m.Count > 0 ? m[m.Count - 1].Groups[1].Value.Trim() : "";
                }
            }
            private string NgayThang => (Tinh != "" ? "«" + Tinh + "»" : "‹Địa danh›") + ", ngày ..... tháng ..... năm 20.....";
            private string TenLoai(CongTrinh c) => _ch.LoaiCongTrinh.FirstOrDefault(l => l.Ma == c.Loai)?.Ten ?? c.Loai;
            private KetQuaCongTrinh? CtChinh => _kq.CongTrinh.FirstOrDefault(c => c.CongTrinh.LaCongTrinhChinh) ?? _kq.CongTrinh.FirstOrDefault();
            private string So(double v, string donVi = "") => v.ToString("#,##0.##", Vi) + donVi;
            /// <summary>Số liệu công trình: đỏ; nếu còn là số liệu mẫu hoặc bằng 0 thì vàng.</summary>
            private string SoCt(double v, string donVi, string khiThieu)
                => v <= 0 ? T(khiThieu) : _mau ? "‹" + So(v, donVi) + " (số liệu mẫu – nhập số thật)›" : "«" + So(v, donVi) + "»";
            private string Tien(double v) => v > 0 ? "«" + v.ToString("#,##0", Vi) + " đồng»" : T("…… đồng");
            /// <summary>Cơ quan cấp phép; trong KCN/KCX/KCNC/KKT dùng đúng tên Ban Quản lý ghi trên GCN.</summary>
            private string CoQuanCapPhepCuThe
            {
                get
                {
                    var cq = CatGon(_kq.CoQuanCapPhep);
                    if (cq.StartsWith("Ban Quản lý", StringComparison.OrdinalIgnoreCase) && _hs.CoQuanCapGcn.StartsWith("BAN QUẢN LÝ", StringComparison.OrdinalIgnoreCase))
                        return _hs.CoQuanCapGcn;
                    return cq;
                }
            }
            private string Gcn => DanhMucHoSoChiTiet.MoTaGcn(_hs);
            private double TongMuc => _hs.TongMucDauTuXayDung ?? _hs.TongVonDauTu;
            private string NhomCap
            {
                get
                {
                    var c = CtChinh;
                    var loai = c == null ? T("loại công trình chính") : "«" + TenLoai(c.CongTrinh) + (_kq.Nganh != null ? " – " + _kq.Nganh : "") + "»";
                    var cap = c == null ? T("cấp") : "«" + c.Cap.Ten().Replace("Cấp", "cấp") + "»";
                    return $"«Dự án nhóm {_kq.NhomDuAn}»; công trình chính: {loai}, {cap}; thời hạn sử dụng theo thiết kế: {T("…… năm")}";
                }
            }
            private string NguonVon => _hs.HinhThucDauTu switch
            {
                HinhThucDauTu.DauTuCong => "«Vốn đầu tư công»",
                HinhThucDauTu.PPP => "«Thực hiện theo phương thức PPP»",
                HinhThucDauTu.VonNhaNuocKhac => "«Vốn nhà nước khác»",
                _ => "«Vốn khác (vốn của nhà đầu tư – dự án đầu tư kinh doanh)»",
            };
            private string DiaDiemDat => $"{D(_hs.DiaDiem, "Địa điểm xây dựng (xã, tỉnh)")}; diện tích sử dụng đất của dự án: {(_hs.DienTichDat > 0 ? "«" + So(_hs.DienTichDat, " m²") + "»" : T("…… m²"))}";

            private string MoTaNha(KetQuaCongTrinh k)
            {
                var c = k.CongTrinh;
                return $"«{c.Ten}» ({TenLoai(c)}): {SoCt(c.SoTang, " tầng", "số tầng")}, cao {SoCt(c.ChieuCao, " m", "chiều cao")}, " +
                       $"diện tích xây dựng {SoCt(c.DienTichXayDung, " m²", "DTXD")}, tổng diện tích sàn {SoCt(c.TongDienTichSan, " m²", "diện tích sàn")}; «{k.Cap.Ten().Replace("Cấp", "cấp")}»" +
                       (k.HangChayNo != null ? $"; hạng nguy hiểm cháy nổ «{k.HangChayNo}»" + (k.HangLaGoiY ? " ‹(gợi ý – kỹ sư PCCC xác nhận)›" : "") : "");
            }

            private string QuyMo
            {
                get
                {
                    var gcn = string.IsNullOrWhiteSpace(_hs.QuyMo) ? T("Quy mô công suất theo GCN đăng ký đầu tư") : "«" + Sach(_hs.QuyMo).TrimEnd('.', ' ') + "»";
                    var nha = _kq.CongTrinh.Count == 0 ? T("các hạng mục công trình") : $"gồm «{_kq.CongTrinh.Count}» công trình: " + string.Join("; ", _kq.CongTrinh.Select(MoTaNha));
                    return $"Quy mô công suất: {gcn}. Quy mô xây dựng {nha}.";
                }
            }

            private IEnumerable<string[]> BangNha(bool coPccc = false)
            {
                var dau = new List<string> { "TT", "Công trình", "Loại", "Cấp", "Số tầng", "Cao (m)", "DTXD (m²)", "Sàn (m²)", "Hạng cháy nổ" };
                if (coPccc) dau.Add("Thẩm định PCCC");
                yield return dau.ToArray();
                int i = 1;
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    var d = new List<string>
                    {
                        (i++).ToString(), "«" + c.Ten + "»", "«" + TenLoai(c) + "»", "«" + k.Cap.Ten() + "»",
                        SoCt(c.SoTang, "", "…"), SoCt(c.ChieuCao, "", "…"), SoCt(c.DienTichXayDung, "", "…"), SoCt(c.TongDienTichSan, "", "…"),
                        k.HangChayNo == null ? "–" : "«" + k.HangChayNo + (k.HangLaGoiY ? " (gợi ý)" : "") + "»",
                    };
                    if (coPccc) d.Add(k.ThuocDienThamDinhPccc ? "«Có»" : "«Không»");
                    yield return d.ToArray();
                }
            }

            private IEnumerable<string> VanBanPhapLy()
            {
                yield return "- " + Gcn + ";";
                yield return "- Giấy chứng nhận đăng ký doanh nghiệp " + (_hs.MaSoDoanhNghiep != "" ? $"mã số «{_hs.MaSoDoanhNghiep}»;" : T("mã số doanh nghiệp") + ";");
                yield return "- " + T("Giấy tờ về đất đai: quyết định giao/cho thuê đất, hợp đồng thuê lại đất có hạ tầng (số, ngày)") + ";";
                yield return "- " + T("Quy hoạch sử dụng làm căn cứ lập dự án (quy hoạch chi tiết/phân khu, mã số thông tin nếu có)") + ";";
                yield return "- " + T("Kết quả thủ tục về môi trường (ĐTM/giấy phép môi trường, nếu có)") + ";";
                yield return "- " + T("Các văn bản pháp lý khác có liên quan") + ".";
            }

            // ---------------------------------------------------------------- Mẫu 01, 04, 05 Phụ lục I
            public void ToTrinh(string duongDan, LoaiToTrinh loai)
            {
                using var w = new VanBanWord(duongDan);
                bool ktkt = loai == LoaiToTrinh.Mau04;
                string bc = ktkt ? "Báo cáo kinh tế - kỹ thuật" : "Báo cáo nghiên cứu khả thi";
                string coQuan = loai == LoaiToTrinh.Mau01
                    ? D(CatGon(_kq.CoQuanThamDinh), "Cơ quan chuyên môn về xây dựng")
                    : T("Cơ quan/Đơn vị được người quyết định đầu tư giao thẩm định");
                var trai = new List<string> { "⟦" + CdtHoa + "⟧", "________", "Số: ........" };
                if (loai != LoaiToTrinh.Mau01) trai.Add("⟨V/v thẩm định " + bc + " " + TenDA + "⟩");
                w.DauVanBan(trai, NgayThang);
                if (loai == LoaiToTrinh.Mau01)
                {
                    w.TieuDe("TỜ TRÌNH");
                    w.TieuDe("Thẩm định Báo cáo nghiên cứu khả thi", 26);
                    w.P("⟦⟨" + TenDA + "⟩⟧", VanBanWord.Can.Giua, thutDau: 0);
                    w.P("________", VanBanWord.Can.Giua, thutDau: 0);
                }
                w.P("Kính gửi: " + coQuan + ".", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("Căn cứ Luật Xây dựng số 135/2025/QH15;");
                w.P("Căn cứ Nghị định số 217/2026/NĐ-CP ngày 19 tháng 6 năm 2026 của Chính phủ quy định chi tiết một số điều của Luật Xây dựng về quản lý hoạt động xây dựng;");
                w.P("Căn cứ " + Gcn + ";");
                w.P("Các căn cứ pháp lý khác có liên quan " + T("…") + ";");
                w.P($"{Cdt} trình {coQuan} thẩm định {bc} {TenDA} với các nội dung chính sau:");
                w.Muc("I. THÔNG TIN CHUNG DỰ ÁN");
                w.P("1. Tên dự án: " + TenDA + ".");
                w.P("2. Nhóm dự án, loại và cấp công trình chính của dự án; thời hạn sử dụng của công trình chính theo thiết kế: " + NhomCap + ".");
                w.P("3. Mã định danh (nếu có): " + T("……") + ".");
                w.P("4. Quy mô đầu tư xây dựng: " + QuyMo);
                w.P("5. Phạm vi trình thẩm định: «toàn bộ dự án»" + T(" (hoặc dự án thành phần/phân kỳ/một số công trình)") + "; loại và cấp công trình trình thẩm định: như mục 4; thời hạn sử dụng theo thiết kế: " + T("…… năm") + ".");
                w.P("6. Người quyết định đầu tư: " + (_hs.HinhThucDauTu == HinhThucDauTu.DauTuKinhDoanh ? Cdt + " ⟨(dự án đầu tư kinh doanh)⟩" : T("Người quyết định đầu tư")) + ".");
                w.P("7. Tên cơ quan chuẩn bị dự án và thông tin liên hệ: " + Cdt + "; địa chỉ: " + D(_hs.DiaChiTruSo, "địa chỉ trụ sở") + "; điện thoại: " + D(_hs.SoDienThoai, "số điện thoại") + ".");
                w.P("8. Địa điểm xây dựng dự án: " + DiaDiemDat + ".");
                w.P("9. Giá trị tổng mức đầu tư xây dựng của dự án: " + Tien(TongMuc) +
                    (_hs.TongMucDauTuXayDung == null ? " ‹(đang lấy tổng vốn đầu tư theo GCN – thay bằng tổng mức đầu tư xây dựng)›" : "") + ".");
                w.P("10. Nguồn vốn đầu tư: " + NguonVon + ".");
                w.P("11. Thời gian thực hiện dự án; phân kỳ đầu tư (nếu có); thời hạn hoạt động của dự án: " + D(_hs.TienDoThucHien, "tiến độ thực hiện") + "; thời hạn hoạt động: " + D(_hs.ThoiHanHoatDong, "thời hạn hoạt động") + ".");
                w.P("12. Quy chuẩn kỹ thuật, tiêu chuẩn áp dụng: «QCVN 06:2022/BXD và Sửa đổi 1:2023 – An toàn cháy cho nhà và công trình; QCVN 01:2021/BXD – Quy hoạch xây dựng»; " + T("các quy chuẩn, tiêu chuẩn khác") + ".");
                w.P("13. " + (ktkt ? "Nhà thầu tư vấn lập Báo cáo kinh tế - kỹ thuật, thiết kế bản vẽ thi công" : "Nhà thầu tư vấn lập Báo cáo nghiên cứu khả thi; nhà thầu lập thiết kế cơ sở/thiết kế FEED/thiết kế kỹ thuật") +
                    ": " + D(_hs.DonViTuVan, "tên nhà thầu, mã số doanh nghiệp") + ".");
                w.P("14. Nhà thầu khảo sát xây dựng: " + T("tên nhà thầu, mã số doanh nghiệp") + ".");
                w.P("15. Nhà thầu thẩm tra thiết kế" + (loai == LoaiToTrinh.Mau01 ? "" : " (nếu có)") + ": " + T("tên nhà thầu, mã số doanh nghiệp") + ".");
                w.P("16. Các thông tin khác (nếu có): " + T("……") + ".");
                if (_kq.CongTrinh.Count > 0) w.Bang(new[] { 500, 1800, 1300, 800, 650, 650, 1000, 1000, 1000 }, BangNha(), 20);

                w.Muc("II. DANH MỤC HỒ SƠ TRÌNH THẨM ĐỊNH");
                w.P("1. Văn bản pháp lý:");
                foreach (var d in VanBanPhapLy()) w.P(d);
                w.P("2. Tài liệu khảo sát xây dựng, thiết kế xây dựng, tổng mức đầu tư:");
                w.P("- Hồ sơ khảo sát xây dựng phục vụ lập dự án;");
                if (ktkt)
                {
                    w.P("- Thuyết minh Báo cáo kinh tế - kỹ thuật (theo quy định tại khoản 1 Điều 30 Nghị định số 217/2026/NĐ-CP);");
                    w.P("- Danh mục quy chuẩn kỹ thuật, tiêu chuẩn áp dụng;");
                    w.P("- Thiết kế bản vẽ thi công (bao gồm bản vẽ và thuyết minh), thiết kế công nghệ (nếu có);");
                    w.P("- Báo cáo kết quả thẩm tra (nếu có).");
                }
                else
                {
                    w.P("- Thuyết minh Báo cáo nghiên cứu khả thi (theo quy định tại khoản 2 Điều 24 Luật Xây dựng năm 2025)" + (loai == LoaiToTrinh.Mau05 ? "; danh mục quy chuẩn kỹ thuật, tiêu chuẩn áp dụng;" : ";"));
                    if (loai == LoaiToTrinh.Mau01) w.P("- Danh mục quy chuẩn kỹ thuật, tiêu chuẩn áp dụng;");
                    w.P("- Thiết kế cơ sở/thiết kế FEED/thiết kế kỹ thuật (bao gồm bản vẽ và thuyết minh) trong Báo cáo nghiên cứu khả thi;");
                    w.P(loai == LoaiToTrinh.Mau01
                        ? "- Báo cáo kết quả thẩm tra ⟨(bắt buộc khi công trình thuộc đối tượng phải thẩm tra thiết kế xây dựng theo khoản 5 Điều 26 Luật Xây dựng năm 2025)⟩;"
                        : "- Báo cáo kết quả thẩm tra (nếu có);");
                    if (loai == LoaiToTrinh.Mau05 && _kq.ThamDinhTaiCoQuanChuyenMon)
                        w.P("- Văn bản thông báo kết quả thẩm định Báo cáo nghiên cứu khả thi " + TenDA + " của " + D(CatGon(_kq.CoQuanThamDinh), "cơ quan chuyên môn về xây dựng") + ".");
                }
                if (loai == LoaiToTrinh.Mau01)
                    w.P("3. Danh sách mã số chứng chỉ hành nghề hoạt động xây dựng của các chức danh chủ nhiệm khảo sát xây dựng; chủ nhiệm, chủ trì các bộ môn thiết kế; chủ nhiệm, chủ trì thẩm tra (nếu có): " + T("……") + ".");
                else
                {
                    w.P("3. Hồ sơ pháp lý của các nhà thầu tư vấn và hồ sơ năng lực của các cá nhân tham gia thực hiện dự án:");
                    w.P("- Hồ sơ pháp lý: Giấy chứng nhận đăng ký kinh doanh (hoặc tương đương); mã số chứng chỉ năng lực hoạt động xây dựng (nếu có) của các nhà thầu khảo sát, tư vấn thiết kế, thẩm tra: " + T("……") + ";");
                    w.P("- Hồ sơ năng lực: mã số chứng chỉ hành nghề của chủ nhiệm khảo sát; chủ nhiệm, chủ trì các bộ môn thiết kế, thẩm tra: " + T("……") + ";");
                    w.P("- Giấy phép hoạt động xây dựng của nhà thầu tư vấn nước ngoài (nếu có).");
                }
                w.P($"{Cdt} trình {coQuan} thẩm định {bc} {TenDA} với các nội dung nêu trên.");
                w.KyTen(new[] { "⟦⟨Nơi nhận:⟩⟧", "- Như trên;", "- Lưu: ……" },
                    new[] { "⟦" + CdtHoa + "⟧", "⟨(Ký, ghi rõ họ và tên, chức vụ và đóng dấu)⟩", "", "", "", "⟦" + D(_hs.NguoiDaiDien, "Họ và tên người đại diện") + "⟧", D(_hs.ChucVuNguoiDaiDien, "Chức vụ") });
                w.Luu();
            }

            // ---------------------------------------------------------------- Khung thuyết minh
            private void KhungDau(VanBanWord w, string loaiBc)
            {
                w.P("⟦" + CdtHoa + "⟧", VanBanWord.Can.Giua, thutDau: 0);
                w.Trong(400);
                w.TieuDe("THUYẾT MINH", 32);
                w.TieuDe(loaiBc.ToUpper(Vi), 30);
                w.P("⟦" + TenDA + "⟧", VanBanWord.Can.Giua, 28, thutDau: 0);
                w.P("Địa điểm: " + D(_hs.DiaDiem, "Địa điểm xây dựng"), VanBanWord.Can.Giua, thutDau: 0);
                w.Trong(400);
                w.Bang(new[] { 4700, 4700 }, new[]
                {
                    new[] { "CHỦ ĐẦU TƯ", "ĐƠN VỊ TƯ VẤN" },
                    new[] { CdtHoa + "\n\n\n\n" + D(_hs.NguoiDaiDien, "Họ tên"), D(_hs.DonViTuVan, "TÊN ĐƠN VỊ TƯ VẤN") + "\n\n\n\n" + T("Họ tên") },
                });
                w.P(NgayThang.Replace(", ngày ..... tháng ..... năm 20.....", ", năm 20....."), VanBanWord.Can.Giua, thutDau: 0);
                w.P("⟨Ghi chú khi soạn: chữ đỏ là thông tin phần mềm tự điền từ Giấy chứng nhận và trang Công trình – kiểm tra lại; nền vàng là phần còn phải viết. Xóa dòng này trước khi in.⟩", sau: 200);
            }

            private void ChungThongTin(VanBanWord w)
            {
                w.P("- Tên dự án: " + TenDA + ".");
                w.P("- Chủ đầu tư: " + Cdt + "; mã số doanh nghiệp: " + D(_hs.MaSoDoanhNghiep, "mã số doanh nghiệp") + "; địa chỉ: " + D(_hs.DiaChiTruSo, "địa chỉ trụ sở") + ".");
                w.P("- Người đại diện: " + D(_hs.NguoiDaiDien, "họ tên") + "; chức vụ: " + D(_hs.ChucVuNguoiDaiDien, "chức vụ") + ".");
                w.P("- Căn cứ: " + Gcn + ".");
                w.P("- Hình thức đầu tư: «" + PhanLoaiDuAn.TenHinhThuc(_hs.HinhThucDauTu) + "»; nhóm dự án: «" + _kq.NhomDuAn + "».");
            }

            private void MucTieu(VanBanWord w)
            {
                if (_hs.MucTieu.Count == 0) { w.P("- Mục tiêu: " + T("mục tiêu dự án theo GCN đăng ký đầu tư") + "."); return; }
                w.P("- Mục tiêu dự án (theo Giấy chứng nhận đăng ký đầu tư):");
                foreach (var m in _hs.MucTieu) w.P("+ «" + Sach(m.NoiDung) + "» (mã ngành VSIC «" + m.MaVSIC + "»);");
            }

            private void DiaDiem(VanBanWord w)
            {
                w.P("- Địa điểm xây dựng: " + D(_hs.DiaDiem, "địa điểm") + (_hs.TenKhu != "" ? " (thuộc «" + _hs.TenKhu + "»)" : "") + ".");
                w.P("- Diện tích sử dụng đất: " + (_hs.DienTichDat > 0 ? "«" + So(_hs.DienTichDat, " m²") + "»" : T("…… m²")) + (_hs.ThueNhaXuongCoSan ? " ⟨(thuê nhà xưởng có sẵn)⟩" : "") + ".");
                double dtxd = _kq.CongTrinh.Sum(c => c.CongTrinh.DienTichXayDung);
                if (_hs.DienTichDat > 0 && dtxd > 0)
                    w.P("- Mật độ xây dựng tính toán: «" + So(dtxd / _hs.DienTichDat * 100) + " %»" + (_mau ? " ‹(theo số liệu mẫu)›" : "") + " – đối chiếu chỉ tiêu quy hoạch được duyệt và QCVN 01:2021/BXD.");
                w.P("- Hiện trạng khu đất, hạ tầng kỹ thuật, đấu nối: " + T("mô tả hiện trạng, giao thông, cấp điện, cấp thoát nước") + ".");
                w.P("- Sự phù hợp với quy hoạch sử dụng làm căn cứ lập dự án và quy hoạch có liên quan: " + T("nêu quy hoạch được duyệt, chỉ tiêu, đánh giá sự phù hợp") + ".");
            }

            private void QuyMoNha(VanBanWord w)
            {
                w.P("- " + QuyMo);
                if (_kq.CongTrinh.Count > 0) w.Bang(new[] { 500, 1800, 1300, 800, 650, 650, 1000, 1000, 1000 }, BangNha(), 20);
                foreach (var k in _kq.CongTrinh)
                    if (k.DienGiaiCap.Count > 0) w.P("+ Cấp «" + k.CongTrinh.Ten + "»: «" + Sach(string.Join("; ", k.DienGiaiCap)).TrimEnd('.', ' ') + "».");
            }

            private void Pccc(VanBanWord w)
            {
                foreach (var k in _kq.CongTrinh)
                {
                    var s = "- «" + k.CongTrinh.Ten + "»: " + (k.HangChayNo != null ? "hạng nguy hiểm cháy nổ «" + k.HangChayNo + "»" + (k.HangLaGoiY ? " ‹(gợi ý – kỹ sư PCCC xác nhận)›" : "") + "; " : "") +
                            (k.ThuocDienThamDinhPccc ? "«thuộc diện thẩm định thiết kế về PCCC của cơ quan Công an»" : "«không thuộc diện thẩm định thiết kế về PCCC»") +
                            (k.DienGiaiPccc != "" ? " (" + "«" + Sach(k.DienGiaiPccc).TrimEnd('.', ' ') + "»)" : "") + ".";
                    w.P(s);
                }
                w.P("- Giải pháp PCCC: bậc chịu lửa, khoảng cách an toàn, giao thông chữa cháy, ngăn cháy, thoát nạn, hệ thống báo cháy, chữa cháy, hút khói, cấp nước chữa cháy: " + T("mô tả giải pháp theo QCVN 06:2022/BXD") + ".");
            }

            public void KhungNCKT(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                KhungDau(w, "Báo cáo nghiên cứu khả thi đầu tư xây dựng");
                w.P("⟨Khung mục lục theo Luật Xây dựng 2025 Điều 24 khoản 2 và NĐ 217/2026 Điều 29 khoản 2 (dự án đầu tư kinh doanh: các điểm a, b, c, d, đ, e, g, p khoản 1 và yêu cầu của người quyết định đầu tư); thiết kế cơ sở theo NĐ 217 Điều 20.⟩", sau: 160);
                w.Muc("CHƯƠNG 1. THÔNG TIN CHUNG, SỰ CẦN THIẾT VÀ MỤC TIÊU ĐẦU TƯ");
                w.Muc("1.1. Thông tin chung");
                ChungThongTin(w);
                w.Muc("1.2. Sự cần thiết đầu tư ⟨(Đ29 k1 a)⟩");
                w.P(T("Phân tích thị trường, nhu cầu sản phẩm, sự cần thiết đầu tư") + ".");
                w.Muc("1.3. Mục tiêu, quy mô công suất; sự phù hợp với chủ trương đầu tư");
                MucTieu(w);
                w.P("- Quy mô công suất: " + D(_hs.QuyMo.TrimEnd('.', ' '), "quy mô công suất") + ".");
                w.P("- Sự phù hợp với văn bản chấp thuận chủ trương / GCN đăng ký đầu tư: " + T("đánh giá") + ".");
                w.Muc("CHƯƠNG 2. ĐỊA ĐIỂM XÂY DỰNG, DIỆN TÍCH VÀ CHỨC NĂNG SỬ DỤNG ĐẤT ⟨(Đ29 k1 b)⟩");
                DiaDiem(w);
                w.Muc("CHƯƠNG 3. CÁC YẾU TỐ BẢO ĐẢM THỰC HIỆN DỰ ÁN ⟨(Đ29 k1 c)⟩");
                w.P("3.1. Điều kiện tự nhiên (địa hình, địa chất, khí hậu, thủy văn): " + T("……") + ".");
                w.P("3.2. Điều kiện kinh tế - kỹ thuật, sử dụng tài nguyên, sử dụng lao động: " + T("số lao động, nguồn lao động") + ".");
                w.P("3.3. Lựa chọn công nghệ, thiết bị: " + T("dây chuyền công nghệ, danh mục thiết bị chính") + ".");
                w.P("3.4. Giải pháp tổ chức quản lý thực hiện dự án, khai thác, sử dụng: " + T("……") + ".");
                w.Muc("CHƯƠNG 4. QUY MÔ XÂY DỰNG VÀ THIẾT KẾ CƠ SỞ");
                w.Muc("4.1. Quy mô, phân cấp công trình ⟨(TT 34/2026/TT-BXD)⟩");
                QuyMoNha(w);
                w.Muc("4.2. Thuyết minh thiết kế cơ sở ⟨(NĐ 217 Điều 20)⟩");
                w.P("- Giải pháp tổng mặt bằng, kiến trúc: " + T("……") + ".");
                w.P("- Giải pháp kết cấu (móng, khung, mái; nhịp lớn nhất " + (_kq.CongTrinh.Count > 0 ? SoCt(_kq.CongTrinh.Max(c => c.CongTrinh.NhipLonNhat), " m", "…") : T("…")) + "): " + T("……") + ".");
                w.P("- Giải pháp hạ tầng kỹ thuật, cấp điện, cấp thoát nước, thông gió, điều hòa: " + T("……") + ".");
                w.P("- Danh mục quy chuẩn, tiêu chuẩn áp dụng: «QCVN 06:2022/BXD (Sửa đổi 1:2023); QCVN 01:2021/BXD»; " + T("bổ sung") + ".");
                w.Muc("CHƯƠNG 5. PHƯƠNG ÁN PHÂN CHIA DỰ ÁN THÀNH PHẦN, PHÂN KỲ ĐẦU TƯ ⟨(Đ29 k1 d)⟩");
                w.P(T("Không phân chia / nêu phương án phân kỳ") + ".");
                w.Muc("CHƯƠNG 6. ĐÁNH GIÁ TÁC ĐỘNG MÔI TRƯỜNG, AN TOÀN, PHÒNG CHÁY CHỮA CHÁY ⟨(Luật XD Đ24 k2 d; NĐ 217 Đ29 k1 đ)⟩");
                w.P("6.1. Bảo vệ môi trường: " + T("kết quả ĐTM/giấy phép môi trường hoặc biện pháp bảo vệ môi trường") + ".");
                w.P("6.2. An toàn trong xây dựng: " + T("……") + ".");
                w.P("6.3. Phòng cháy và chữa cháy:");
                Pccc(w);
                w.Muc("CHƯƠNG 7. PHƯƠNG ÁN BỒI THƯỜNG, HỖ TRỢ, TÁI ĐỊNH CƯ ⟨(Đ29 k1 e)⟩");
                w.P(_hs.KhuVuc == KhuVuc.KhuCongNghiep || _hs.KhuVuc == KhuVuc.CumCongNghiep || _hs.KhuVuc == KhuVuc.KhuCheXuat || _hs.KhuVuc == KhuVuc.KhuCongNgheCao
                    ? "«Dự án thuê lại đất đã có hạ tầng trong " + (_hs.TenKhu != "" ? _hs.TenKhu : PhanLoaiDuAn.TenKhuVuc(_hs.KhuVuc).ToLower(Vi)) + ", không phát sinh bồi thường, giải phóng mặt bằng, tái định cư.»"
                    : T("Phương án tổng thể bồi thường, hỗ trợ, tái định cư (nếu có)") + ".");
                w.Muc("CHƯƠNG 8. THỜI GIAN THỰC HIỆN, TIẾN ĐỘ ⟨(Đ29 k1 g)⟩");
                w.P("- Tiến độ thực hiện dự án: " + D(_hs.TienDoThucHien, "các mốc tiến độ") + ".");
                w.P("- Thời hạn hoạt động của dự án: " + D(_hs.ThoiHanHoatDong, "thời hạn hoạt động") + ".");
                w.Muc("CHƯƠNG 9. TỔNG MỨC ĐẦU TƯ, NGUỒN VỐN, HÌNH THỨC ĐẦU TƯ ⟨(Luật XD Đ24 k2 c)⟩");
                w.P("- Tổng vốn đầu tư theo GCN: " + Tien(_hs.TongVonDauTu) + ".");
                w.P("- Tổng mức đầu tư xây dựng: " + (_hs.TongMucDauTuXayDung != null ? Tien(_hs.TongMucDauTuXayDung.Value) : T("lập theo quy định về quản lý chi phí đầu tư xây dựng")) + ".");
                w.P("- Nguồn vốn: " + NguonVon + ".");
                w.Muc("CHƯƠNG 10. CHỦ ĐẦU TƯ, HÌNH THỨC QUẢN LÝ DỰ ÁN ⟨(Luật XD Đ24 k2 đ)⟩");
                w.P("- Chủ đầu tư: " + Cdt + ".");
                w.P("- Hình thức quản lý dự án: " + T("chủ đầu tư trực tiếp quản lý / thuê tư vấn quản lý dự án") + ".");
                w.Muc("CHƯƠNG 11. KẾT LUẬN VÀ KIẾN NGHỊ");
                w.P("- Kiến nghị thẩm định: «" + (_kq.ThamDinhTaiCoQuanChuyenMon ? "thẩm định tại " + CatGon(_kq.CoQuanThamDinh) : "người quyết định đầu tư tự tổ chức thẩm định") + "».");
                w.P(T("Các kiến nghị khác") + ".");
                w.Muc("PHẦN THIẾT KẾ CƠ SỞ (BẢN VẼ)");
                w.P(T("Danh mục bản vẽ: tổng mặt bằng; mặt bằng, mặt đứng, mặt cắt chính; sơ đồ kết cấu; sơ đồ hạ tầng kỹ thuật; sơ đồ PCCC") + ".");
                w.Luu();
            }

            public void KhungKTKT(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                KhungDau(w, "Báo cáo kinh tế - kỹ thuật đầu tư xây dựng");
                w.P("⟨Khung mục lục theo Luật Xây dựng 2025 Điều 25 khoản 2 và NĐ 217/2026 Điều 30 khoản 1 (điểm a–q); thiết kế bản vẽ thi công theo NĐ 217 Điều 23.⟩", sau: 160);
                w.Muc("1. THÔNG TIN CHUNG");
                ChungThongTin(w);
                w.Muc("2. SỰ CẦN THIẾT ĐẦU TƯ, MỤC TIÊU, QUY MÔ CÔNG SUẤT ⟨(Đ30 k1 a)⟩");
                w.P("- Sự cần thiết đầu tư: " + T("……") + ".");
                MucTieu(w);
                w.P("- Quy mô công suất: " + D(_hs.QuyMo.TrimEnd('.', ' '), "quy mô công suất") + ".");
                w.Muc("3. ĐỊA ĐIỂM XÂY DỰNG, DIỆN TÍCH SỬ DỤNG ĐẤT ⟨(Đ30 k1 b)⟩");
                DiaDiem(w);
                w.Muc("4. HÌNH THỨC ĐẦU TƯ XÂY DỰNG ⟨(Đ30 k1 c)⟩");
                w.P("- «" + PhanLoaiDuAn.TenHinhThuc(_hs.HinhThucDauTu) + "».");
                w.Muc("5. CÁC YẾU TỐ BẢO ĐẢM THỰC HIỆN DỰ ÁN ⟨(Đ30 k1 d)⟩");
                w.P(T("Điều kiện tự nhiên, kinh tế - kỹ thuật, tài nguyên, lao động, công nghệ, thiết bị, tổ chức quản lý, khai thác") + ".");
                w.Muc("6. PHƯƠNG ÁN GIẢI PHÓNG MẶT BẰNG ⟨(Đ30 k1 đ)⟩");
                w.P(_hs.KhuVuc == KhuVuc.KhuCongNghiep || _hs.KhuVuc == KhuVuc.CumCongNghiep ? "«Thuê lại đất đã có hạ tầng, không phát sinh giải phóng mặt bằng.»" : T("……") + ".");
                w.Muc("7. QUY MÔ VÀ CẤP CÔNG TRÌNH ⟨(Đ30 k1 e)⟩");
                QuyMoNha(w);
                w.Muc("8. PHƯƠNG ÁN PHÒNG CHÁY VÀ CHỮA CHÁY ⟨(Đ30 k1 g)⟩");
                Pccc(w);
                w.Muc("9. ĐÁNH GIÁ TÁC ĐỘNG MÔI TRƯỜNG ⟨(Đ30 k1 h)⟩");
                w.P(T("……") + ".");
                w.Muc("10. THỜI GIAN THỰC HIỆN, HÌNH THỨC QUẢN LÝ DỰ ÁN ⟨(Đ30 k1 i)⟩");
                w.P("- Tiến độ: " + D(_hs.TienDoThucHien, "các mốc tiến độ") + ".");
                w.P("- Hình thức quản lý dự án: " + T("……") + ".");
                w.Muc("11. GIẢI PHÁP THI CÔNG, AN TOÀN XÂY DỰNG ⟨(Đ30 k1 k)⟩");
                w.P(T("……") + ".");
                w.Muc("12. TỔNG MỨC ĐẦU TƯ XÂY DỰNG ⟨(Đ30 k1 l)⟩");
                w.P("- Tổng vốn đầu tư theo GCN: " + Tien(_hs.TongVonDauTu) + "; tổng mức đầu tư xây dựng: " + (_hs.TongMucDauTuXayDung != null ? Tien(_hs.TongMucDauTuXayDung.Value) : T("……")) + ".");
                w.Muc("13. NGUỒN VỐN, PHƯƠNG THỨC HUY ĐỘNG ⟨(Đ30 k1 m)⟩");
                w.P("- " + NguonVon + ".");
                w.Muc("14. HIỆU QUẢ KINH TẾ - XÃ HỘI, QUỐC PHÒNG - AN NINH ⟨(Đ30 k1 n)⟩");
                w.P(T("……") + ".");
                w.Muc("15. ĐÀO TẠO, CHUYỂN GIAO CÔNG NGHỆ, VẬN HÀNH, BẢO TRÌ ⟨(Đ30 k1 o)⟩");
                w.P(T("……") + ".");
                w.Muc("16. KIẾN NGHỊ CƠ CHẾ, CHÍNH SÁCH ⟨(Đ30 k1 p)⟩ VÀ NỘI DUNG KHÁC ⟨(Đ30 k1 q)⟩");
                w.P(T("……") + ".");
                w.Muc("PHẦN THIẾT KẾ BẢN VẼ THI CÔNG");
                w.P(T("Danh mục bản vẽ thi công kiến trúc, kết cấu, M&E, PCCC; thiết kế công nghệ (nếu có)") + ".");
                w.Luu();
            }

            // ---------------------------------------------------------------- Đơn GPXD
            public void DonGPXD(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                var canPhep = _kq.CongTrinh.Where(c => c.CanGiayPhep).ToList();
                w.QuocHieuGiua();
                string tieuDe = _hs.LoaiCongViec switch
                {
                    LoaiCongViec.SuaChuaCaiTao => "Sửa chữa, cải tạo",
                    LoaiCongViec.DiDoi => "Di dời công trình",
                    _ => canPhep.Count > 1 ? "Dự án" : "Không theo tuyến",
                };
                w.TieuDe("ĐƠN ĐỀ NGHỊ CẤP GIẤY PHÉP XÂY DỰNG MỚI");
                w.P("⟨(Sử dụng cho công trình: Không theo tuyến/Theo tuyến/Tín ngưỡng, tôn giáo/Tượng đài, tranh hoành tráng/Nhà ở riêng lẻ/Sửa chữa, cải tạo/Theo giai đoạn cho công trình không theo tuyến/Theo giai đoạn cho công trình theo tuyến/Dự án/Di dời công trình)⟩", VanBanWord.Can.Giua, thutDau: 0);
                w.P("Trường hợp áp dụng: «" + tieuDe + "»", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("Kính gửi: " + D(CoQuanCapPhepCuThe, "Cơ quan cấp giấy phép xây dựng") + ".", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("1. Tên chủ đầu tư (Chủ hộ): " + Cdt + "; số định danh cá nhân/Mã số doanh nghiệp: " + D(_hs.MaSoDoanhNghiep, "mã số doanh nghiệp") + ".");
                w.P("- Người đại diện: " + D(_hs.NguoiDaiDien, "họ tên") + "; Chức vụ: " + D(_hs.ChucVuNguoiDaiDien, "chức vụ") + "; số định danh cá nhân: " + T("……") + ".");
                w.P("- Số điện thoại: " + D(_hs.SoDienThoai, "số điện thoại") + ".");
                w.P("2. Địa điểm xây dựng:");
                w.P("Lô đất số: " + T("……") + ". Diện tích " + (_hs.DienTichDat > 0 ? "«" + So(_hs.DienTichDat) + "»" : T("……")) + " m².");
                w.P("Tại: " + D(_hs.DiaDiem, "địa chỉ lô đất, đường/phố, phường/xã, tỉnh/thành phố") + ".");
                w.P("3. Tổ chức/cá nhân lập, thẩm tra thiết kế xây dựng:");
                w.P("3.1. Tổ chức/cá nhân lập thiết kế xây dựng:");
                w.P("- Tên tổ chức/cá nhân: " + D(_hs.DonViTuVan, "……") + "; Mã số chứng chỉ năng lực/hành nghề: " + T("……") + ".");
                w.P("- Tên và mã số chứng chỉ hành nghề của các chủ nhiệm, chủ trì thiết kế: " + T("……") + ".");
                w.P("3.2. Tổ chức/cá nhân thẩm tra thiết kế xây dựng:");
                w.P("- Tên tổ chức/cá nhân: " + T("……") + "; Mã số chứng chỉ năng lực/hành nghề: " + T("……") + ".");
                w.P("- Tên và mã số chứng chỉ hành nghề của các chủ trì thẩm tra thiết kế: " + T("……") + ".");
                w.P("4. Nội dung đề nghị cấp phép:");
                if (canPhep.Count > 1)
                {
                    w.P("4.7. Đối với trường hợp cấp cho Dự án:");
                    w.P("- Tên dự án: " + TenDA + ".");
                    w.P("Đã được: " + T("người quyết định đầu tư") + " phê duyệt, theo Quyết định số: " + T("……") + " ngày " + T("……") + ".");
                    w.P("- Gồm: «" + canPhep.Count + "» công trình. Trong đó:");
                    int i = 1;
                    foreach (var k in canPhep)
                    {
                        var c = k.CongTrinh;
                        w.P($"Công trình số {i++}: «{c.Ten}»");
                        w.P("* Loại công trình: «" + TenLoai(c) + "». Cấp công trình: «" + k.Cap.Ten() + "».");
                        w.P("* Cốt xây dựng: " + T("…… m") + ". Khoảng lùi (nếu có): " + T("…… m") + ".");
                        w.P("* Các thông tin chủ yếu của công trình: diện tích xây dựng " + SoCt(c.DienTichXayDung, " m²", "…… m²") + "; tổng diện tích sàn " + SoCt(c.TongDienTichSan, " m²", "…… m²") +
                            "; chiều cao " + SoCt(c.ChieuCao, " m", "…… m") + "; số tầng " + SoCt(c.SoTang, "", "……") + (c.SoTangHam > 0 ? " (tầng hầm «" + c.SoTangHam + "»)" : "") + ".");
                    }
                }
                else
                {
                    var k = canPhep.FirstOrDefault() ?? CtChinh;
                    var c = k?.CongTrinh;
                    w.P((_hs.LoaiCongViec == LoaiCongViec.SuaChuaCaiTao ? "4.5. Đối với trường hợp cải tạo, sửa chữa (nội dung theo mục 4.1):" : "4.1. Đối với công trình không theo tuyến, tín ngưỡng, tôn giáo:"));
                    w.P("- Loại công trình: " + (c != null ? "«" + TenLoai(c) + "»" : T("……")) + ". Cấp công trình: " + (k != null ? "«" + k.Cap.Ten() + "»" : T("……")) + ".");
                    w.P("- Diện tích xây dựng: " + (c != null ? SoCt(c.DienTichXayDung, "", "……") : T("……")) + " m².");
                    w.P("- Cốt xây dựng: " + T("……") + " m.");
                    w.P("- Khoảng lùi (nếu có): " + T("……") + " m.");
                    w.P("- Tổng diện tích sàn: " + (c != null ? SoCt(c.TongDienTichSan, "", "……") : T("……")) + " m² " + T("(ghi rõ diện tích sàn các tầng hầm, tầng trên mặt đất, tầng kỹ thuật, tầng lửng, tum)") + ".");
                    w.P("- Chiều cao công trình: " + (c != null ? SoCt(c.ChieuCao, "", "……") : T("……")) + " m " + T("(ghi rõ chiều cao các tầng)") + ".");
                    w.P("- Số tầng: " + (c != null ? SoCt(c.SoTang, "", "……") : T("……")) + (c != null && c.SoTangHam > 0 ? " (tầng hầm «" + c.SoTangHam + "»)" : "") + " " + T("(ghi rõ tầng hầm, tầng kỹ thuật, tầng lửng, tum nếu có)") + ".");
                }
                w.P("5. Dự kiến thời gian hoàn thành công trình: " + T("……") + " tháng.");
                w.P("6. Cam kết: Tôi xin cam đoan làm theo đúng giấy phép được cấp, nếu sai tôi xin hoàn toàn chịu trách nhiệm và bị xử lý theo quy định của pháp luật.");
                w.P("Gửi kèm theo Đơn này các tài liệu ⟨(NĐ 217/2026 Điều 57 khoản 1)⟩:");
                int s = 1;
                foreach (var d in TaiLieuGpxd()) w.P($"{s++} - {d}");
                w.KyTen(Array.Empty<string>(), new[] { "⟨" + NgayThang + "⟩", "⟦NGƯỜI LÀM ĐƠN/ĐẠI DIỆN CHỦ ĐẦU TƯ⟧", "⟨(Ký, ghi rõ họ và tên, đóng dấu (nếu có))⟩", "", "", "", "⟦" + D(_hs.NguoiDaiDien, "Họ và tên") + "⟧" });
                w.Luu();
            }

            private IEnumerable<string> TaiLieuGpxd()
            {
                yield return "Hồ sơ pháp lý của chủ đầu tư: " + Gcn + ";";
                yield return T("Giấy tờ hợp pháp về đất đai (NĐ 217 Điều 55): hợp đồng thuê lại đất / quyết định giao, cho thuê đất") + ";";
                yield return "Quyết định phê duyệt dự án " + T("số, ngày") + "; Báo cáo kết quả thẩm tra thiết kế xây dựng (nếu có);";
                if (_kq.CoCongTrinhThamDinhPccc) yield return "Văn bản thẩm định thiết kế về phòng cháy và chữa cháy " + T("số, ngày, cơ quan Công an") + ";";
                yield return "Kết quả thực hiện thủ tục hành chính về bảo vệ môi trường " + T("(nếu có)") + ";";
                yield return "Bộ bản vẽ thiết kế xây dựng (tổng mặt bằng, mặt bằng định vị công trình trên lô đất, bản vẽ kiến trúc các mặt bằng, mặt đứng, mặt cắt chính; mặt bằng, mặt cắt móng; sơ đồ đấu nối hạ tầng kỹ thuật).";
            }

            // ---------------------------------------------------------------- Thông báo khởi công
            public void ThongBaoKhoiCong(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                w.DauVanBan(new[] { "⟦" + CdtHoa + "⟧", "________", "Số: ........", "⟨V/v thông báo khởi công xây dựng công trình⟩" }, NgayThang);
                w.TieuDe("THÔNG BÁO KHỞI CÔNG XÂY DỰNG CÔNG TRÌNH");
                bool khuKt = _hs.KhuVuc == KhuVuc.KhuCongNghiep || _hs.KhuVuc == KhuVuc.KhuCheXuat || _hs.KhuVuc == KhuVuc.KhuCongNgheCao || _hs.KhuVuc == KhuVuc.KhuKinhTe;
                string kinhGui = !_kq.MienGiayPhepToanDuAn && _kq.CoQuanCapPhep != "" ? D(CoQuanCapPhepCuThe, "")
                               : khuKt && _hs.CoQuanCapGcn != "" ? D(_hs.CoQuanCapGcn, "")
                               : T("Cơ quan quản lý nhà nước về xây dựng tại địa phương theo phân cấp của UBND cấp tỉnh");
                w.P("Kính gửi: " + kinhGui + ".", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("Căn cứ Luật Xây dựng số 135/2025/QH15 (Điều 43 khoản 3; Điều 48 khoản 1 điểm đ);");
                w.P("Căn cứ Nghị định số 217/2026/NĐ-CP ngày 19 tháng 6 năm 2026 của Chính phủ;");
                w.P("Căn cứ " + Gcn + ";");
                w.P(Cdt + " thông báo khởi công xây dựng công trình như sau:");
                w.P("1. Chủ đầu tư: " + Cdt + "; mã số doanh nghiệp: " + D(_hs.MaSoDoanhNghiep, "mã số doanh nghiệp") + "; địa chỉ: " + D(_hs.DiaChiTruSo, "địa chỉ trụ sở") +
                    "; người đại diện: " + D(_hs.NguoiDaiDien, "họ tên") + ", chức vụ: " + D(_hs.ChucVuNguoiDaiDien, "chức vụ") + "; điện thoại: " + D(_hs.SoDienThoai, "số điện thoại") + ".");
                w.P("2. Tên dự án/công trình: " + TenDA + ".");
                w.P("3. Địa điểm xây dựng: " + DiaDiemDat + "; lô đất số: " + T("……") + ".");
                w.P("4. Loại, cấp và quy mô công trình:");
                if (_kq.CongTrinh.Count > 0) w.Bang(new[] { 500, 1800, 1300, 800, 650, 650, 1000, 1000, 1000 }, BangNha(), 20);
                if (_kq.MienGiayPhepToanDuAn)
                {
                    var lyDo = _kq.CongTrinh.Select(c => c.LyDoMienPhep).FirstOrDefault(l => l != "") ?? "";
                    w.P("5. Giấy phép xây dựng: công trình thuộc trường hợp «miễn giấy phép xây dựng theo khoản 2 Điều 43 Luật Xây dựng năm 2025" + (lyDo != "" ? ": " + Sach(lyDo).TrimEnd('.', ' ') : "") + "».");
                }
                else
                    w.P("5. Giấy phép xây dựng số " + T("……") + " ngày " + T("……") + " do " + D(CoQuanCapPhepCuThe, "cơ quan cấp phép") + " cấp.");
                w.P("6. Quyết định phê duyệt dự án số " + T("……") + " ngày " + T("……") + "; thiết kế bản vẽ thi công được phê duyệt theo Quyết định số " + T("……") + " ngày " + T("……") + ".");
                if (_kq.CoCongTrinhThamDinhPccc) w.P("7. Văn bản thẩm định thiết kế về phòng cháy và chữa cháy số " + T("……") + " ngày " + T("……") + " của " + T("cơ quan Công an") + ".");
                w.P("8. Nhà thầu thiết kế: " + D(_hs.DonViTuVan, "tên, mã số doanh nghiệp") + "; nhà thầu thi công: " + T("tên, mã số doanh nghiệp") + "; nhà thầu giám sát: " + T("tên, mã số doanh nghiệp") + ".");
                w.P("9. Thời gian khởi công dự kiến: ngày " + T("…/…/……") + "; thời gian hoàn thành dự kiến: " + T("…/…/……") + ".");
                w.P("10. Chủ đầu tư cam kết đã đáp ứng đủ điều kiện khởi công xây dựng theo khoản 1 Điều 48 Luật Xây dựng năm 2025 (mặt bằng xây dựng; giấy phép xây dựng hoặc thuộc trường hợp miễn; thiết kế bản vẽ thi công đã được phê duyệt; hợp đồng xây dựng với nhà thầu) và chịu trách nhiệm trước pháp luật về thông tin đã thông báo.");
                if (_kq.MienGiayPhepToanDuAn)
                {
                    w.P("Hồ sơ gửi kèm ⟨(Luật Xây dựng 2025 Điều 43 khoản 3 điểm b: hồ sơ tương ứng hồ sơ đề nghị cấp giấy phép xây dựng, không gồm đơn)⟩:");
                    int s = 1;
                    foreach (var d in TaiLieuGpxd()) w.P($"{s++}. {d}");
                }
                w.KyTen(new[] { "⟦⟨Nơi nhận:⟩⟧", "- Như trên;", "- UBND cấp xã nơi xây dựng (để biết);", "- Lưu: ……" },
                    new[] { "⟦" + CdtHoa + "⟧", "⟨(Ký, ghi rõ họ và tên, chức vụ và đóng dấu)⟩", "", "", "", "⟦" + D(_hs.NguoiDaiDien, "Họ và tên") + "⟧" });
                w.Luu();
            }

            // ---------------------------------------------------------------- PC11
            public void PC11(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                var pc = _kq.CongTrinh.Where(c => c.ThuocDienThamDinhPccc).ToList();
                w.P("⟦Mẫu số PC11⟧", VanBanWord.Can.Phai, thutDau: 0);
                w.DauVanBan(new[] { "⟦" + CdtHoa + "⟧", "_________", "Số: ………" }, NgayThang);
                w.TieuDe("ĐỀ NGHỊ");
                w.TieuDe("THẨM ĐỊNH THIẾT KẾ VỀ PHÒNG CHÁY VÀ CHỮA CHÁY", 26);
                w.P("_____________", VanBanWord.Can.Giua, thutDau: 0);
                var cqCa = Tinh != "" ? "«Phòng Cảnh sát phòng cháy, chữa cháy và cứu nạn, cứu hộ – Công an " + (Regex.IsMatch(Tinh, "^(Hà Nội|Hồ Chí Minh|Hải Phòng|Đà Nẵng|Cần Thơ|Huế)", RegexOptions.IgnoreCase) ? "thành phố " : "tỉnh ") + Tinh + "»"
                                      : T("Tên cơ quan Công an có thẩm quyền thẩm định");
                w.P("Kính gửi: " + cqCa + ".", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("Đề nghị Quý cơ quan thẩm định thiết kế về phòng cháy và chữa cháy với các nội dung sau:");
                w.Muc("I. THÔNG TIN CÔNG TRÌNH/PHƯƠNG TIỆN GIAO THÔNG");
                w.P("1. Tên công trình: " + TenDA + (pc.Count > 0 ? " – hạng mục: " + string.Join(", ", pc.Select(c => "«" + c.CongTrinh.Ten + "»")) : "") + ".");
                w.P("2. Cấp công trình: " + (pc.Count > 0 ? string.Join("; ", pc.Select(c => "«" + c.CongTrinh.Ten + ": " + c.Cap.Ten().Replace("Cấp", "cấp") + "»")) : T("……")) + ".");
                w.P("3. Nhóm dự án (xác định theo tiêu chí phân loại của pháp luật về đầu tư công): «Nhóm " + _kq.NhomDuAn + "».");
                w.P("4. Tổng mức đầu tư xây dựng công trình: " + Tien(TongMuc) + " ‹(trừ chi phí bồi thường, GPMB, tái định cư, tiền sử dụng đất; tính trước thuế – kiểm tra lại)›.");
                w.P("5. Địa điểm xây dựng: " + D(_hs.DiaDiem, "địa điểm") + ".");
                w.P("6. Tên chủ đầu tư: " + Cdt + ".");
                w.P("7. Địa chỉ của chủ đầu tư: " + D(_hs.DiaChiTruSo, "địa chỉ trụ sở") + ".");
                w.P("8. Đơn vị tư vấn thiết kế: " + D(_hs.DonViTuVan, "tên đơn vị tư vấn thiết kế") + ".");
                w.P("9. Quy mô công trình (công năng, số tầng, tổng diện tích sàn, khối tích, các tiêu chí tương ứng Phụ lục III):");
                foreach (var k in pc.Count > 0 ? pc : _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    double kt = c.KhoiTich ?? c.DienTichXayDung * c.ChieuCao;
                    w.P("- «" + c.Ten + "»: công năng «" + TenLoai(c) + "»; số tầng " + SoCt(c.SoTang, "", "……") + "; chiều cao " + SoCt(c.ChieuCao, " m", "……") +
                        "; tổng diện tích sàn " + SoCt(c.TongDienTichSan, " m²", "……") + "; khối tích " + SoCt(kt, " m³", "……") +
                        (k.HangChayNo != null ? "; hạng nguy hiểm cháy nổ «" + k.HangChayNo + "»" + (k.HangLaGoiY ? " ‹(gợi ý)›" : "") : "") +
                        (k.DienGiaiPccc != "" ? "; «" + Sach(k.DienGiaiPccc).TrimEnd('.', ' ') + "»" : "") + ".");
                }
                w.P("10. Các thông tin khác (nếu có): " + T("……") + ".");
                w.Muc("II. DANH MỤC HỒ SƠ GỬI KÈM ⟨(khoản 4 Điều 9 Nghị định số 105/2025/NĐ-CP)⟩");
                w.P("1. Giấy tờ hợp pháp về đất đai chứng minh sự phù hợp mục đích sử dụng đất hoặc văn bản về chủ trương đầu tư: " + Gcn + "; " + T("hợp đồng thuê lại đất / giấy tờ đất") + ".");
                w.P("2. Hồ sơ thiết kế kỹ thuật hoặc thiết kế bản vẽ thi công thể hiện nội dung tại điểm e, g khoản 1 Điều 16 Luật Phòng cháy, chữa cháy và cứu nạn, cứu hộ: " + T("danh mục bản vẽ, thuyết minh PCCC") + ".");
                w.P("3. Văn bản thẩm định thiết kế về phòng cháy và chữa cháy của chủ đầu tư (Mẫu PC13): " + T("số, ngày") + ".");
                w.P("Chúng tôi cam kết về tính chính xác của các thông tin, hồ sơ, tài liệu gửi kèm, bảo đảm đúng quy định của pháp luật và chịu trách nhiệm về tính pháp lý của hồ sơ.");
                w.KyTen(Array.Empty<string>(), new[] { "⟦ĐẠI DIỆN CƠ QUAN, TỔ CHỨC/CÁ NHÂN⟧", "⟨(Ký, ghi rõ họ tên, chức vụ và đóng dấu nếu có)⟩", "", "", "", "⟦" + D(_hs.NguoiDaiDien, "Họ và tên") + "⟧", D(_hs.ChucVuNguoiDaiDien, "Chức vụ") });
                w.Luu();
            }

            // ---------------------------------------------------------------- Danh mục
            private static string[] DongMuc(MucHoSoCanNop m) => new[] { m.Stt.ToString(), m.Ten, m.PhienBan, m.GhiChu };

            /// <summary>Danh mục một bộ hồ sơ, trình bày theo mẫu anh Toản (STT – Tên hồ sơ – Phiên bản – Ghi chú).</summary>
            public void DanhMucMotBo(string duongDan, BoHoSoCanNop bo)
            {
                using var w = new VanBanWord(duongDan);
                w.P("Dự án: ⟦" + TenDA + "⟧", VanBanWord.Can.Trai, thutDau: 0, sau: 20);
                w.P("Chủ đầu tư: " + Cdt + (_hs.MaSoDoanhNghiep != "" ? " – MSDN «" + _hs.MaSoDoanhNghiep + "»" : ""), VanBanWord.Can.Trai, thutDau: 0, sau: 20);
                w.P("Căn cứ: " + Gcn, VanBanWord.Can.Trai, thutDau: 0, sau: 20);
                w.P("Địa điểm: " + D(_hs.DiaDiem, "địa điểm"), VanBanWord.Can.Trai, thutDau: 0, sau: 20);
                w.P("Nộp tại: " + D(bo.NopTai, "cơ quan tiếp nhận"), VanBanWord.Can.Trai, thutDau: 0, sau: 120);
                w.BangDanhMuc(bo.Ten, bo.Muc.Select(DongMuc));
                w.P("⟨Căn cứ thành phần hồ sơ: " + bo.CanCu + ". Ghi chú \"Theo thực tế hồ sơ\" là tài liệu thường nộp kèm, không phải thành phần bắt buộc theo văn bản.⟩", sau: 0);
                w.Luu();
            }

            public void DanhMuc(string duongDan, List<VanBanHoSo> ds, List<BoHoSoCanNop> danhMuc)
            {
                using var w = new VanBanWord(duongDan);
                w.TieuDe("DANH MỤC BỘ HỒ SƠ DỰ ÁN", 30);
                w.P("⟦" + TenDA + "⟧", VanBanWord.Can.Giua, 28, thutDau: 0);
                w.P("Chủ đầu tư: " + Cdt, VanBanWord.Can.Giua, thutDau: 0);
                w.P("⟨Phần mềm lập ngày " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", Vi) + "⟩", VanBanWord.Can.Giua, 22, thutDau: 0, sau: 200);
                if (_mau)
                    w.P("‹⚠ SỐ LIỆU CÔNG TRÌNH VẪN LÀ SỐ LIỆU MẪU (nhà xưởng 3 tầng, cao 25 m, 80 × 150 m). Nhập số liệu thật ở trang 2 rồi xuất lại bộ hồ sơ.›", sau: 160);
                w.Muc("CÁCH KIỂM TRA");
                w.P("- Chữ «màu đỏ» là thông tin phần mềm tự điền (từ Giấy chứng nhận đăng ký đầu tư, trang Công trình và kết quả phân loại). Anh kiểm tra từng chỗ.");
                w.P("- Chỗ " + T("nền vàng") + " là thông tin còn thiếu, phải điền tay.");
                w.P("- Kiểm tra xong: chọn toàn bộ (Ctrl+A) → Màu chữ: Automatic (đen), Màu tô sáng: No Color, rồi in/ký.");
                w.Muc("KẾT QUẢ PHÂN LOẠI TÓM TẮT");
                foreach (var s in BaoCaoVanBan.TomTat(_kq)) w.P("- «" + Sach(s) + "»");
                foreach (var c in _kq.CanhBao) w.P("- ‹⚠ " + Sach(c) + "›");
                w.Muc("CÁC VĂN BẢN PHẦN MỀM ĐÃ LẬP");
                var bang = new List<string[]> { new[] { "TT", "Tệp", "Văn bản", "Mẫu / căn cứ", "Nộp cho" } };
                int i = 1;
                foreach (var v in ds.Skip(1)) bang.Add(new[] { (i++).ToString(), v.TenTep, v.TenVanBan, v.CanCu, v.NopCho == "" ? "–" : v.NopCho });
                w.Bang(new[] { 500, 2500, 2400, 2200, 1800 }, bang, 20);
                if (ds.Any(v => v.Ma == "KhoiCong"))
                    w.P("⟨Thông báo khởi công: NĐ 217/2026/NĐ-CP không ban hành mẫu; văn bản soạn theo nội dung Luật Xây dựng 2025 Điều 43 khoản 3 và Điều 48 khoản 1 điểm đ. Nếu địa phương có mẫu riêng hoặc nộp trực tuyến, dùng theo mẫu của địa phương.⟩");
                if (ds.Any(v => v.Ma == "PC11"))
                    w.P("⟨PC11: kiểm tra thẩm quyền thẩm định PCCC (Cục Cảnh sát PCCC và CNCH hay Công an cấp tỉnh) theo NĐ 105/2025/NĐ-CP trước khi ghi Kính gửi.⟩");
                w.Muc("DANH MỤC HỒ SƠ CẦN CHUẨN BỊ");
                foreach (var bo in danhMuc)
                {
                    w.P("Nộp tại: " + D(bo.NopTai, "cơ quan tiếp nhận") + " ⟨(" + bo.CanCu + ")⟩", VanBanWord.Can.Trai, thutDau: 0, sau: 40, giuVoiSau: true);
                    w.BangDanhMuc(bo.Ten, bo.Muc.Select(DongMuc));
                }
                w.P("⟨Kết quả do phần mềm tự xác định để tham khảo; đối chiếu văn bản hiện hành trước khi nộp hồ sơ.⟩", sau: 0);
                w.Luu();
            }
        }
    }
}
