using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.CauHinh;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Kết quả phần mềm của một nhóm cấu kiện để đối chiếu với ETABS: hệ số sử dụng (TCVN), diện tích thép dọc đã bố trí (BTCT, m²).</summary>
    public sealed record KetQuaNhomPhanMem(double TiSo, string GhiChu = "", double AsDoc = 0, double AsTren = 0, double AsDuoi = 0);

    /// <summary>So sánh một nhóm cấu kiện (cột biên, cột giữa, kèo, cột hồi, dầm cầu trục… / cột, dầm BTCT).</summary>
    public sealed class NhomDongBo
    {
        public string Khoa { get; set; } = "";
        public string Ten { get; set; } = "";
        public bool Btct { get; set; }
        public int SoThanh { get; set; }
        public string TietDienPm { get; set; } = "";
        public double DienTichPm { get; set; }
        public double? TiSoPm { get; set; }
        public string GhiChuPm { get; set; } = "";
        /// <summary>Tiết diện ETABS chọn (nặng nhất trong các thanh của nhóm) – rỗng nếu ETABS không tự chọn nhóm này.</summary>
        public string TietDienEt { get; set; } = "";
        public double DienTichEt { get; set; }
        public double TiSoEt { get; set; }
        public string ToHopEt { get; set; } = "";
        public string ThanhQuyetDinh { get; set; } = "";
        public int SoThanhVuot { get; set; }
        public double AsPm { get; set; }
        public double AsEt { get; set; }
        public bool TuChon { get; set; }
        /// <summary>false: tải quyết định của nhóm không nằm hết trong mô hình ETABS (gió vuông góc mặt hồi lên cột hồi, bánh xe lên dầm cầu trục,
        /// tải mái lên xà gồ…) – tỉ số ETABS chỉ để tham khảo, không đánh dấu lệch.</summary>
        public bool TaiDayDu { get; set; } = true;
        public List<string> Co { get; } = new();
        public string Muc => !TaiDayDu ? "THAM KHẢO (mô hình thiếu tải quyết định)" : Co.Count == 0 ? "KHỚP" : string.Join("; ", Co);
        public bool LechNhieu => Co.Count > 0;
    }

    /// <summary>Thanh lệch nhiều: ETABS không đạt, hoặc tiết diện ETABS khác xa tiết diện nhóm của phần mềm.</summary>
    public sealed record ThanhLech(string Thanh, string MaKc, string Khung, string Khoa, string TietDienPm, string TietDienEt, double TiSoEt, string ToHop, string LyDo);

    public sealed class KetQuaDongBo
    {
        public List<NhomDongBo> Nhom { get; } = new();
        public List<ThanhLech> Thanh { get; } = new();
        public string TieuChuanThep { get; set; } = "";
        public string TieuChuanBtct { get; set; } = "";
        public int SoNhomLech => Nhom.Count(n => n.LechNhieu);
    }

    /// <summary>ĐỒNG BỘ TIẾT DIỆN phần mềm ↔ ETABS: gom kết quả thiết kế ETABS theo nhóm cấu kiện của mục ketCau, so tiết diện / tỉ số / thép yêu cầu
    /// với kết quả phần mềm, đánh dấu nhóm và thanh lệch nhiều; tạo danh sách tự chọn (Auto Select) cho ETABS; ghi tiết diện ETABS vào mô hình JSON.</summary>
    public static class DongBoTietDien
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        public static readonly Dictionary<string, string> TenNhom = new()
        {
            ["cotBien"] = "Cột biên", ["cotGiua"] = "Cột giữa", ["cotHoi"] = "Cột hồi", ["keo"] = "Kèo (xà ngang)", ["nach"] = "Đoạn nách kèo (vát)", ["cotVat"] = "Đoạn vát cột biên",
            ["damCauTruc"] = "Dầm cầu trục", ["xaGoMai"] = "Xà gồ mái", ["xaGoTuong"] = "Xà gồ tường", ["giangMai"] = "Giằng mái", ["giangCot"] = "Giằng cột",
            ["thanhChong"] = "Thanh chống", ["cuaTroi"] = "Khung cửa trời", ["cotVanPhong"] = "Cột văn phòng", ["damVanPhong"] = "Dầm văn phòng", ["khac"] = "Khác",
        };

        private static bool Trung(TietDienE t, TietDienIKhaiBao? k) =>
            k != null && Math.Abs(t.D * 1000 - k.H) < 0.6 && Math.Abs(t.B * 1000 - k.B) < 0.6 && (k.Tw == null || Math.Abs(t.Tw * 1000 - k.Tw.Value) < 0.6) && (k.Tf == null || Math.Abs(t.Tf * 1000 - k.Tf.Value) < 0.6);

        /// <summary>Khoá nhóm (tên mục trong ketCau / ketCau.cotThep) của một thanh ETABS.</summary>
        public static string KhoaNhom(ThanhE t, TietDienE td, KetCauKhaiBao? kc)
        {
            bool bt = td.Dang == DangTietDien.ChuNhat;
            if (bt)
                return t.Nhom switch
                {
                    "Cot" => "cotBien", "CotHoi" => "cotHoi", "Keo" => "keo", "CotVanPhong" => "cotVanPhong",
                    "DamSan" or "DamDocVanPhong" => "damVanPhong", _ => "khac",
                };
            return t.Nhom switch
            {
                "Cot" => kc?.CotGiua != null && Trung(td, kc.CotGiua) ? "cotGiua" : kc?.CotBien == null || kc.CotBienHChan == null || Trung(td, kc.CotBien) ? "cotBien" : "cotVat",
                "Keo" => kc?.Keo == null || Trung(td, kc.Keo) ? "keo" : "nach",
                "CotHoi" => "cotHoi", "DamCauTruc" => "damCauTruc", "XaGoMai" => "xaGoMai", "XaGoTuong" => "xaGoTuong",
                "GiangMai" => "giangMai", "GiangCot" => "giangCot", "ThanhChong" => "thanhChong",
                "CuaTroiDung" or "MaiCuaTroi" => "cuaTroi", "CotVanPhong" => "cotVanPhong", "DamSan" or "DamDocVanPhong" => "damVanPhong",
                _ => "khac",
            };
        }

        /// <summary>Tiết diện chính của nhóm (tên trong mô hình ETABS) – tiết diện xuất hiện nhiều nhất.</summary>
        public static Dictionary<string, string> TietDienChinh(MoHinhEtabs m, KetCauKhaiBao? kc) =>
            m.Thanh.GroupBy(t => KhoaNhom(t, m.TimTietDien(t.TietDien)!, kc))
                .ToDictionary(g => g.Key, g => g.GroupBy(t => t.TietDien).OrderByDescending(x => x.Count()).First().Key);

        /// <summary>Ứng viên tự chọn cho ETABS quanh tiết diện I hiện có, lấy từ thư viện tiết diện tổ hợp hàn của phần mềm (thiet_ke_thep.json)
        /// trong khoảng khối lượng và chiều cao cấu hình, gần khối lượng hiện có nhất trước; luôn gồm tiết diện hiện có.</summary>
        public static List<TietDienE> UngVien(TietDienE goc, ThuVienI tv, TuChonE tc)
        {
            var ds = new List<TietDienE>();
            double a0 = goc.A > 0 ? goc.A : 2 * goc.B * goc.Tf + (goc.D - 2 * goc.Tf) * goc.Tw, h0 = goc.D * 1000;
            if (ThepHinhH.Bang.Any(x => x.Ten == goc.Ten)) // cột thép hình H: chỉ thử các cỡ có trong bảng
                ds.AddRange(ThepHinhH.Bang.Where(k => k.A / 1e6 >= tc.TyLeKhoiLuong[0] * a0 && k.A / 1e6 <= tc.TyLeKhoiLuong[1] * a0)
                    .Select(k => new TietDienE { Ten = k.Ten, VatLieu = goc.VatLieu, Dang = DangTietDien.I, D = k.H / 1000, B = k.B / 1000, Tw = k.Tw / 1000, Tf = k.Tf / 1000, A = k.A / 1e6, I33 = k.Ix / 1e12, I22 = k.Iy / 1e12, Nguon = "ứng viên tự chọn ETABS" }));
            else foreach (var h in tv.H)
            {
                if (h < tc.TyLeChieuCao[0] * h0 - 1e-6 || h > tc.TyLeChieuCao[1] * h0 + 1e-6) continue;
                foreach (var b in tv.B)
                {
                    if (b / h < tv.BTrenHMin - 1e-9 || b / h > tv.BTrenHMax + 1e-9) continue;
                    foreach (var tw in tv.Tw)
                        foreach (var tf in tv.Tf)
                        {
                            if (b / tf > tv.BTrenTfMax + 1e-9 || tf < tw) continue;
                            var k = TietDienKc.ChuI(h, b, tw, tf);
                            double a = k.A / 1e6;
                            if (a < tc.TyLeKhoiLuong[0] * a0 || a > tc.TyLeKhoiLuong[1] * a0) continue;
                            ds.Add(new TietDienE { Ten = DungMoHinhEtabs.TenAscii(k.Ten), VatLieu = goc.VatLieu, Dang = DangTietDien.I, D = h / 1000, B = b / 1000, Tw = tw / 1000, Tf = tf / 1000, A = a, I33 = k.Ix / 1e12, I22 = k.Iy / 1e12, Nguon = "ứng viên tự chọn ETABS" });
                        }
                }
            }
            var chon = ds.GroupBy(t => t.Ten).Select(g => g.First()).OrderBy(t => Math.Abs(Math.Log(t.A / a0))).Take(Math.Max(1, tc.SoUngVienToiDa - 1)).ToList();
            if (chon.All(t => t.Ten != goc.Ten)) chon.Add(goc);
            return chon.OrderBy(t => t.A).ToList();
        }

        /// <summary>Nhóm cấu kiện mà mô hình ETABS chứa đủ tải quyết định (cấu kiện khung ngang chịu tải khung).</summary>
        public static readonly HashSet<string> NhomTaiDayDu = new() { "cotBien", "cotGiua", "cotVat", "keo", "nach", "cotVanPhong", "damVanPhong" };

        public static double DienTich(TietDienE? t) => t == null ? 0 : t.A > 0 ? t.A : 0;

        /// <summary>Tổng hợp và so sánh.</summary>
        public static KetQuaDongBo So(MoHinhEtabs m, BangTenEtabs ten, KetCauKhaiBao? kc, IReadOnlyList<KetQuaThepE> thep, IReadOnlyList<KetQuaBtctE> btct,
            IReadOnlyDictionary<string, KetQuaNhomPhanMem> pm, IReadOnlyDictionary<string, TietDienE> tdEtabs, ISet<string> nhomTuChon, NguongE ng)
        {
            var kq = new KetQuaDongBo();
            var thepTheo = thep.GroupBy(x => x.Thanh).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.TiSo).First());
            var btTheo = btct.GroupBy(x => x.Thanh).ToDictionary(g => g.Key, g => g.ToList());
            var chinh = TietDienChinh(m, kc);
            foreach (var g in m.Thanh.GroupBy(t => KhoaNhom(t, m.TimTietDien(t.TietDien)!, kc)).OrderBy(g => g.Min(t => t.Id)))
            {
                var td0 = m.TimTietDien(chinh[g.Key])!;
                var n = new NhomDongBo
                {
                    Khoa = g.Key, Ten = TenNhom.TryGetValue(g.Key, out var tn) ? tn : g.Key, Btct = td0.Dang == DangTietDien.ChuNhat, SoThanh = g.Count(),
                    TietDienPm = td0.Ten, DienTichPm = DienTich(td0), TuChon = nhomTuChon.Contains(g.Key), TaiDayDu = NhomTaiDayDu.Contains(g.Key),
                };
                if (pm.TryGetValue(g.Key, out var p)) { n.TiSoPm = p.TiSo; n.GhiChuPm = p.GhiChu; n.AsPm = n.Btct ? (p.AsDoc > 0 ? p.AsDoc : Math.Max(p.AsTren, p.AsDuoi)) : 0; }
                if (!n.Btct)
                {
                    TietDienE? nangNhat = null;
                    foreach (var t in g)
                    {
                        if (!thepTheo.TryGetValue(ten.Thanh[t.Id], out var r)) continue;
                        if (r.TiSo > n.TiSoEt) { n.TiSoEt = r.TiSo; n.ToHopEt = r.ToHop; n.ThanhQuyetDinh = $"{ten.Thanh[t.Id]} ({t.MaKc}{(t.Khung.Length > 0 ? ", " + t.Khung : "")})"; }
                        if (r.TiSo > 1 + 1e-9) n.SoThanhVuot++;
                        var tdE = tdEtabs.TryGetValue(r.TietDienThietKe, out var x) ? x : m.TimTietDien(r.TietDienThietKe);
                        if (tdE != null && t.TietDien == td0.Ten && (nangNhat == null || DienTich(tdE) > DienTich(nangNhat))) nangNhat = tdE;
                        var tdPm = m.TimTietDien(t.TietDien);
                        string lyDo = "";
                        if (r.TiSo > 1 + 1e-9) lyDo = $"ETABS không đạt (tỉ số {r.TiSo.ToString("0.00", Iv)})";
                        if (tdE != null && tdPm != null && n.TuChon && Math.Abs(DienTich(tdE) - DienTich(tdPm)) / Math.Max(DienTich(tdPm), 1e-12) > ng.TietDienLechNhieu)
                            lyDo += (lyDo.Length > 0 ? "; " : "") + $"ETABS chọn {tdE.Ten} (diện tích {(DienTich(tdE) / DienTich(tdPm) - 1).ToString("+0%;-0%", Iv)})";
                        if (lyDo.Length > 0) kq.Thanh.Add(new ThanhLech(ten.Thanh[t.Id], t.MaKc, t.Khung, g.Key, t.TietDien, r.TietDienThietKe, r.TiSo, r.ToHop, lyDo));
                    }
                    if (n.TuChon && nangNhat != null) { n.TietDienEt = nangNhat.Ten; n.DienTichEt = DienTich(nangNhat); }
                    if (n.TuChon && n.DienTichEt > 0 && Math.Abs(n.DienTichEt - n.DienTichPm) / n.DienTichPm > ng.TietDienLechNhieu)
                        n.Co.Add($"tiết diện lệch {(n.DienTichEt / n.DienTichPm - 1).ToString("+0%;-0%", Iv)}");
                }
                else
                {
                    foreach (var t in g)
                    {
                        if (!btTheo.TryGetValue(ten.Thanh[t.Id], out var rs)) continue;
                        foreach (var r in rs)
                        {
                            double a = r.LaCot ? r.AsDoc : Math.Max(r.AsTren, r.AsDuoi);
                            if (a > n.AsEt) { n.AsEt = a; n.ToHopEt = r.ToHop; n.ThanhQuyetDinh = $"{ten.Thanh[t.Id]} ({t.MaKc}{(t.Khung.Length > 0 ? ", " + t.Khung : "")})"; }
                            if (r.LaCot) n.TiSoEt = Math.Max(n.TiSoEt, r.TiSo);
                            if (r.Loi.Length > 0 || r.LaCot && r.TiSo > 1 + 1e-9)
                                kq.Thanh.Add(new ThanhLech(ten.Thanh[t.Id], t.MaKc, t.Khung, g.Key, t.TietDien, t.TietDien, r.TiSo, r.ToHop, r.Loi.Length > 0 ? "ETABS báo lỗi: " + r.Loi : $"ETABS PMM {r.TiSo.ToString("0.00", Iv)} > 1"));
                        }
                    }
                    if (n.AsPm > 0 && n.AsEt > 0 && n.AsEt > n.AsPm * (1 + ng.AsLechNhieu))
                        n.Co.Add($"ETABS cần thép {(n.AsEt * 1e6).ToString("0", Iv)} mm² > phần mềm bố trí {(n.AsPm * 1e6).ToString("0", Iv)} mm²");
                }
                if (!n.TaiDayDu) { n.Co.Clear(); kq.Thanh.RemoveAll(t => t.Khoa == g.Key); kq.Nhom.Add(n); continue; }
                if (n.SoThanhVuot > 0) n.Co.Add($"{n.SoThanhVuot} thanh ETABS không đạt");
                if (!n.Btct && n.TiSoPm is double tp && n.TiSoEt > 0 && Math.Abs(n.TiSoEt - tp) > ng.TiSoLechNhieu)
                    n.Co.Add($"tỉ số ETABS {n.TiSoEt.ToString("0.00", Iv)} vs phần mềm {tp.ToString("0.00", Iv)}");
                kq.Nhom.Add(n);
            }
            return kq;
        }

        /// <summary>Ghi tiết diện ETABS đã chọn vào mục ketCau của mô hình JSON (chỉ nhóm chữ I được tự chọn: cotBien, cotGiua, cotHoi, keo, damCauTruc).
        /// Nhóm kèo đổi thì nách giữ tỉ lệ chiều cao nách/kèo cũ. Trả danh sách thay đổi.</summary>
        public static List<string> CapNhat(JsonNode moHinh, KetQuaDongBo kq, MoHinhEtabs m, IReadOnlyDictionary<string, TietDienE> tdEtabs, ISet<string>? chiNhom = null)
        {
            var doi = new List<string>();
            var kc = moHinh["ketCau"] as JsonObject;
            if (kc == null) { kc = new JsonObject(); moHinh.AsObject()["ketCau"] = kc; }
            foreach (var n in kq.Nhom.Where(n => !n.Btct && n.TuChon && n.TietDienEt.Length > 0 && n.TietDienEt != n.TietDienPm))
            {
                if (chiNhom != null && !chiNhom.Contains(n.Khoa)) continue;
                if (n.Khoa is not ("cotBien" or "cotGiua" or "cotHoi" or "keo" or "damCauTruc")) continue;
                var t = tdEtabs.TryGetValue(n.TietDienEt, out var x) ? x : m.TimTietDien(n.TietDienEt);
                if (t == null || t.Dang != DangTietDien.I) continue;
                var cu = kc[n.Khoa]?.ToJsonString() ?? "(chưa khai báo)";
                double hCu = kc[n.Khoa]?["h"]?.GetValue<double>() ?? 0;
                kc[n.Khoa] = new JsonObject { ["h"] = R(t.D), ["b"] = R(t.B), ["tw"] = R(t.Tw), ["tf"] = R(t.Tf) };
                doi.Add($"ketCau.{n.Khoa}: {cu} → {kc[n.Khoa]!.ToJsonString()} ({n.TietDienPm} → {n.TietDienEt})");
                if (n.Khoa == "keo" && kc["nach"] is JsonObject nach && hCu > 0)
                {
                    double hn = nach["h"]?.GetValue<double>() ?? 0;
                    double tl = hn / hCu;
                    var moi = new JsonObject { ["h"] = Math.Round(t.D * 1000 * tl / 50) * 50, ["b"] = R(t.B), ["tw"] = R(t.Tw), ["tf"] = R(t.Tf) };
                    doi.Add($"ketCau.nach: {nach.ToJsonString()} → {moi.ToJsonString()} (giữ tỉ lệ nách/kèo {tl.ToString("0.00", Iv)})");
                    kc["nach"] = moi;
                }
            }
            if (doi.Count > 0)
            {
                var dtk = kc["daThietKe"] as JsonObject;
                if (dtk != null) { dtk["thep"] = false; dtk["ghiChu"] = "Tiết diện cập nhật theo ETABS (nhaxuong etabs-run --cap-nhat) – chạy lại nhaxuong thietke để kiểm tra theo TCVN 5575."; }
            }
            return doi;
            static double R(double m) => Math.Round(m * 1000, 1);
        }
    }
}
