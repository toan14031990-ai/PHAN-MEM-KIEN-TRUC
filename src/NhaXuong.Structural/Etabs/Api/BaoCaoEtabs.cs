using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Ghi báo cáo chạy ETABS: Markdown (đọc), CSV (lọc trong Excel), JSON (máy đọc).</summary>
    public static class BaoCaoEtabs
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;
        private static string F(double v, string f = "0.###") => v.ToString(f, Iv);
        private static string E(double v) => v.ToString("0.0E+0", Iv);

        public static List<string> Ghi(KetQuaChayEtabs kq, string goc, string tenMau, string ngay, IReadOnlyList<string> capNhat, CauHinhEtabs ch)
        {
            var tep = new List<string>();
            var ss = kq.SoSanh; var m = kq.MoHinh;
            var u8 = new UTF8Encoding(true);

            // ── CSV ──
            var sb = new StringBuilder("khung;ma_cau_kien;nhom;thanh_so_do;dau;truong_hop;N_pm;V_pm;M_pm;P_etabs;V2_etabs;M3_etabs;sai_so\n");
            foreach (var d in ss.NoiLuc)
                sb.Append(string.Join(";", d.Khung, d.MaKc, d.Nhom, d.Thanh2D, d.Dau, d.TruongHop, F(d.NPm, "0.####"), F(d.VPm, "0.####"), F(d.MPm, "0.####"), F(d.NEt, "0.####"), F(d.VEt, "0.####"), F(d.MEt, "0.####"), E(d.SaiSo))).Append('\n');
            File.WriteAllText(goc + "_ETABS-NOI-LUC.csv", sb.ToString(), u8); tep.Add(goc + "_ETABS-NOI-LUC.csv");
            if (kq.DongBo != null)
            {
                sb.Clear().Append("khoa;nhom;btct;so_thanh;tiet_dien_pm;ti_so_pm;tiet_dien_etabs;ti_so_etabs;to_hop;thanh_quyet_dinh;as_pm_mm2;as_etabs_mm2;ket_luan\n");
                foreach (var n in kq.DongBo.Nhom)
                    sb.Append(string.Join(";", n.Khoa, n.Ten, n.Btct ? "x" : "", n.SoThanh, n.TietDienPm, n.TiSoPm is double t ? F(t, "0.000") : "", n.TietDienEt, F(n.TiSoEt, "0.000"), n.ToHopEt, n.ThanhQuyetDinh,
                        F(n.AsPm * 1e6, "0"), F(n.AsEt * 1e6, "0"), n.Muc)).Append('\n');
                File.WriteAllText(goc + "_ETABS-DONG-BO.csv", sb.ToString(), u8); tep.Add(goc + "_ETABS-DONG-BO.csv");
                sb.Clear().Append("thanh_etabs;ma_cau_kien;khung;nhom;tiet_dien_pm;tiet_dien_etabs;ti_so_etabs;to_hop;ly_do\n");
                foreach (var t in kq.DongBo.Thanh) sb.Append(string.Join(";", t.Thanh, t.MaKc, t.Khung, t.Khoa, t.TietDienPm, t.TietDienEt, F(t.TiSoEt, "0.000"), t.ToHop, t.LyDo)).Append('\n');
                File.WriteAllText(goc + "_ETABS-THANH-LECH.csv", sb.ToString(), u8); tep.Add(goc + "_ETABS-THANH-LECH.csv");
            }

            // ── JSON ──
            using (var fs = File.Create(goc + "_ETABS-KET-QUA.json"))
            using (var w = new Utf8JsonWriter(fs, new JsonWriterOptions { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            {
                w.WriteStartObject();
                w.WriteString("mau", tenMau); w.WriteString("ngay", ngay); w.WriteString("etabs", kq.PhienBan); w.WriteString("phamVi", m.PhamVi.ToString());
                w.WriteNumber("soThanh", m.Thanh.Count); w.WriteNumber("soNut", m.Nut.Count);
                w.WriteStartObject("soSanh");
                w.WriteNumber("noiLucSaiSoMax", ss.SaiSoNoiLucMax); w.WriteNumber("chuyenViSaiSoMax", ss.SaiSoChuyenViMax); w.WriteNumber("phanLucSaiSoMax", ss.SaiSoPhanLucMax);
                w.WriteNumber("thieuKetQua", ss.SoThieuKetQua);
                w.WriteStartObject("theoKhung");
                foreach (var g in ss.CauKien.GroupBy(c => c.Khung)) w.WriteNumber(g.Key, g.Max(c => c.SaiSoMax));
                w.WriteEndObject();
                w.WriteEndObject();
                w.WriteStartObject("canBang");
                foreach (var kv in kq.CanBang) { w.WriteStartArray(kv.Key); w.WriteNumberValue(kv.Value.FY); w.WriteNumberValue(kv.Value.FZ); w.WriteNumberValue(kv.Value.RY); w.WriteNumberValue(kv.Value.RZ); w.WriteEndArray(); }
                w.WriteEndObject();
                w.WriteStartArray("thietKeThep");
                foreach (var t in kq.Thep)
                {
                    int id = kq.Ten.ThanhTheoTen.TryGetValue(t.Thanh, out var i) ? i : -1;
                    w.WriteStartObject(); w.WriteString("thanh", t.Thanh); if (id >= 0) { w.WriteString("maKc", m.Thanh[id].MaKc); w.WriteString("khung", m.Thanh[id].Khung); w.WriteString("tietDien", m.Thanh[id].TietDien); }
                    w.WriteNumber("tiSo", Math.Round(t.TiSo, 4)); w.WriteString("toHop", t.ToHop); w.WriteString("tietDienThietKe", t.TietDienThietKe);
                    if (t.Loi.Length > 0) w.WriteString("loi", t.Loi); if (t.CanhBao.Length > 0) w.WriteString("canhBao", t.CanhBao);
                    w.WriteEndObject();
                }
                w.WriteEndArray();
                w.WriteStartArray("thietKeBtct");
                foreach (var t in kq.Btct)
                {
                    w.WriteStartObject(); w.WriteString("thanh", t.Thanh); w.WriteBoolean("cot", t.LaCot); w.WriteNumber("asDocMm2", Math.Round(t.AsDoc * 1e6, 1)); w.WriteNumber("tiSo", Math.Round(t.TiSo, 4));
                    w.WriteNumber("asTrenMm2", Math.Round(t.AsTren * 1e6, 1)); w.WriteNumber("asDuoiMm2", Math.Round(t.AsDuoi * 1e6, 1)); w.WriteNumber("asDaiMm2TrenM", Math.Round(t.AsDai * 1e6, 1)); w.WriteString("toHop", t.ToHop);
                    w.WriteEndObject();
                }
                w.WriteEndArray();
                w.WriteStartArray("capNhat"); foreach (var c in capNhat) w.WriteStringValue(c); w.WriteEndArray();
                w.WriteStartArray("canhBaoApi"); foreach (var c in kq.CanhBao) w.WriteStringValue(c); w.WriteEndArray();
                w.WriteEndObject();
            }
            tep.Add(goc + "_ETABS-KET-QUA.json");

            // ── Markdown ──
            var md = new StringBuilder();
            md.AppendLine($"# Báo cáo chạy ETABS qua API – {tenMau}");
            md.AppendLine();
            md.AppendLine($"Ngày {ngay}. Lệnh `nhaxuong etabs-run` (mốc 11). **{kq.PhienBan}**.");
            md.AppendLine();
            md.AppendLine($"Mô hình dựng trực tiếp qua API từ mô hình công trình (không qua .e2k), phạm vi **{(m.PhamVi == PhamViEtabs.KhongGian ? "không gian" : "khung phẳng")}**: " +
                $"{m.Nut.Count} nút, {m.Thanh.Count} thanh, {m.TietDien.Count} tiết diện, {kq.Ten.SoTang} cao độ (story), {m.TruongHop.Count} trường hợp tải, {m.ToHop.Count} tổ hợp + 2 bao, " +
                $"{kq.Ten.SoTaiThanh} tải thanh, {kq.Ten.SoTaiNut} tải nút. ETABS tự đảo chiều {kq.Ten.Dao.Count(d => d)} thanh (đã đổi khớp, tải và đầu thanh khi so).");
            md.AppendLine();
            md.AppendLine("Thời gian (s): " + string.Join(", ", kq.ThoiGian.Select(kv => $"{kv.Key} {F(kv.Value, "0.0")}")) + ".");
            md.AppendLine();

            md.AppendLine("## 1. Cân bằng: tổng tải mô hình và tổng phản lực ETABS");
            md.AppendLine();
            md.AppendLine("| Trường hợp | ΣFY tải (kN) | ΣRY ETABS | ΣFZ tải (kN) | ΣRZ ETABS | Dư |");
            md.AppendLine("|---|---:|---:|---:|---:|---:|");
            foreach (var kv in kq.CanBang)
            {
                var v = kv.Value; double du = Math.Max(Math.Abs(v.FY + v.RY), Math.Abs(v.FZ + v.RZ));
                md.AppendLine($"| {kv.Key} | {F(v.FY, "0.00")} | {F(v.RY, "0.00")} | {F(v.FZ, "0.00")} | {F(v.RZ, "0.00")} | {E(du)} |");
            }
            md.AppendLine();

            md.AppendLine("## 2. Nội lực, chuyển vị, phản lực: phần mềm (bộ giải mốc 6) so với ETABS");
            md.AppendLine();
            md.AppendLine($"So hai đầu mọi thanh khung ngang, mọi trường hợp tải ({ss.NoiLuc.Count} cặp giá trị). N có dấu (kéo +), |V|, |M| (dấu phụ thuộc trục địa phương). " +
                $"Sai số = |lệch| / max(1, |phần mềm|) (kN, kNm). Ngưỡng: ≤ {F(ch.Nguong.NoiLucDat * 100, "0.#")} % TRÙNG, ≤ {F(ch.Nguong.NoiLucLechNhieu * 100, "0.#")} % CHÊNH, lớn hơn LỆCH NHIỀU.");
            md.AppendLine();
            md.AppendLine($"- Nội lực: sai số lớn nhất **{E(ss.SaiSoNoiLucMax)}**; chuyển vị: **{E(ss.SaiSoChuyenViMax)}**; phản lực: **{E(ss.SaiSoPhanLucMax)}**." + (ss.SoThieuKetQua > 0 ? $" Thiếu {ss.SoThieuKetQua} giá trị ETABS." : ""));
            if (m.PhamVi == PhamViEtabs.KhongGian)
                md.AppendLine("- Phạm vi không gian: khung giữa nhà phải gần trùng; khung đầu hồi / cạnh khe nhiệt / khoang giằng lệch nhiều hơn do làm việc không gian – không phải lỗi. Đối chiếu đúng số liệu: chạy thêm `--pham-vi khung-phang`.");
            md.AppendLine();
            md.AppendLine("| Khung | Cấu kiện | TRÙNG | CHÊNH | LỆCH NHIỀU | Sai số lớn nhất | Trường hợp |");
            md.AppendLine("|---|---:|---:|---:|---:|---:|---|");
            foreach (var g in ss.CauKien.GroupBy(c => c.Khung))
            {
                var x = g.OrderByDescending(c => c.SaiSoMax).First();
                md.AppendLine($"| {g.Key}{(g.Key == ss.KhungDienHinh ? " (điển hình)" : "")} | {g.Count()} | {g.Count(c => c.Muc == "TRÙNG")} | {g.Count(c => c.Muc == "CHÊNH")} | {g.Count(c => c.Muc == "LỆCH NHIỀU")} | {E(x.SaiSoMax)} ({x.MaKc}) | {x.TruongHop} |");
            }
            md.AppendLine();
            var dh = ss.NoiLuc.Where(d => d.Khung == ss.KhungDienHinh || ss.KhungDienHinh == "").GroupBy(d => (d.MaKc, d.Dau))
                .Select(g => g.OrderByDescending(d => Math.Abs(d.MPm)).First()).OrderByDescending(d => Math.Abs(d.MPm)).Take(12).ToList();
            if (dh.Count > 0)
            {
                md.AppendLine($"Khung {(ss.KhungDienHinh == "" ? dh[0].Khung : ss.KhungDienHinh)} – các đầu thanh có |M| lớn nhất (trường hợp quyết định):");
                md.AppendLine();
                md.AppendLine("| Cấu kiện | Đầu | TH | N pm | N ETABS | V pm | V ETABS | M pm | M ETABS | Sai số |");
                md.AppendLine("|---|---|---|---:|---:|---:|---:|---:|---:|---:|");
                foreach (var d in dh)
                    md.AppendLine($"| {d.MaKc} | {d.Dau} | {d.TruongHop} | {F(d.NPm, "0.00")} | {F(d.NEt, "0.00")} | {F(d.VPm, "0.00")} | {F(d.VEt, "0.00")} | {F(d.MPm, "0.00")} | {F(d.MEt, "0.00")} | {E(d.SaiSo)} |");
                md.AppendLine();
            }

            if (kq.DongBo != null)
            {
                var db = kq.DongBo;
                md.AppendLine("## 3. Thiết kế ETABS và đồng bộ tiết diện");
                md.AppendLine();
                md.AppendLine($"Tiêu chuẩn ETABS: thép **{(db.TieuChuanThep == "" ? "(đang đặt trong ETABS)" : db.TieuChuanThep)}**, BTCT **{(db.TieuChuanBtct == "" ? "(đang đặt trong ETABS)" : db.TieuChuanBtct)}**; tổ hợp thiết kế = các tổ hợp tính toán TCVN 2737 của phần mềm. " +
                    (kq.NhomTuChon.Count > 0 ? $"ETABS tự chọn tiết diện cho nhóm {string.Join(", ", kq.NhomTuChon)} trong thư viện tổ hợp hàn của phần mềm, {kq.SoVongThietKe} vòng phân tích – thiết kế. " : "Chỉ kiểm tra tiết diện phần mềm (không tự chọn). ") +
                    "ETABS không có TCVN 5575 nên tỉ số thép chỉ để đối chiếu; quyết định theo TCVN vẫn là của phần mềm + kỹ sư. " +
                    "Nhóm ghi THAM KHẢO (cột hồi, dầm cầu trục, xà gồ, giằng…) có tải quyết định không nằm hết trong mô hình ETABS (gió vuông góc mặt hồi, bánh xe, tải mái truyền qua xà gồ – phần mềm tính riêng) nên không đánh dấu lệch. " +
                    "BTCT so diện tích thép dọc yêu cầu của ETABS với thép phần mềm đã bố trí.");
                md.AppendLine();
                md.AppendLine("| Nhóm | Thanh | Tiết diện phần mềm | Hệ số TCVN | Tiết diện ETABS | Tỉ số ETABS | As pm / ETABS (mm²) | Kết luận |");
                md.AppendLine("|---|---:|---|---:|---|---:|---|---|");
                foreach (var n in db.Nhom)
                    md.AppendLine($"| {n.Ten} | {n.SoThanh} | {n.TietDienPm} | {(n.TiSoPm is double t ? F(t, "0.00") : "–")} | {(n.Btct ? "–" : n.TuChon ? n.TietDienEt : "(giữ)")} | {F(n.TiSoEt, "0.00")} | " +
                        $"{(n.Btct ? $"{F(n.AsPm * 1e6, "0")} / {F(n.AsEt * 1e6, "0")}" : "–")} | {(!n.TaiDayDu ? n.Muc : n.LechNhieu ? "**LỆCH NHIỀU**: " + n.Muc : "KHỚP")} |");
                md.AppendLine();
                if (db.Thanh.Count > 0)
                {
                    md.AppendLine($"Thanh đánh dấu ({db.Thanh.Count}; đủ trong `_ETABS-THANH-LECH.csv`):");
                    md.AppendLine();
                    foreach (var t in db.Thanh.OrderByDescending(t => t.TiSoEt).Take(20)) md.AppendLine($"- {t.Thanh} {t.MaKc} {t.Khung}: {t.LyDo}, tổ hợp {t.ToHop}");
                    md.AppendLine();
                }
                md.AppendLine("### Cập nhật tiết diện theo ETABS");
                md.AppendLine();
                if (capNhat.Count == 0) md.AppendLine("Không ghi thay đổi (chạy với `--cap-nhat` để ghi `<ten>_ETABS-CAP-NHAT.json`, hoặc ETABS chọn trùng tiết diện phần mềm).");
                else { foreach (var c in capNhat) md.AppendLine("- " + c); md.AppendLine(); md.AppendLine("Đã ghi `_ETABS-CAP-NHAT.json`; mục `ketCau.daThietKe.thep` đặt lại false – chạy `nhaxuong thietke` để kiểm tra theo TCVN 5575 trước khi dùng."); }
                md.AppendLine();
            }

            if (kq.CanhBao.Count > 0)
            {
                md.AppendLine("## Cảnh báo từ lớp giao tiếp ETABS");
                md.AppendLine();
                foreach (var c in kq.CanhBao) md.AppendLine("- " + c);
                md.AppendLine();
            }
            md.AppendLine("## Nhật ký");
            md.AppendLine();
            md.AppendLine("```");
            foreach (var s in kq.NhatKy) md.AppendLine(s);
            md.AppendLine("```");
            md.AppendLine();
            md.AppendLine("KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ – kỹ sư có chứng chỉ kiểm tra và ký.");
            File.WriteAllText(goc + "_ETABS-BAO-CAO.md", md.ToString(), new UTF8Encoding(false));
            tep.Insert(0, goc + "_ETABS-BAO-CAO.md");
            return tep;
        }
    }
}
