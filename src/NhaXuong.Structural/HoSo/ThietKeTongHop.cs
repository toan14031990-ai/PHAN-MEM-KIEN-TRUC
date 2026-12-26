using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.Btct;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;

namespace NhaXuong.Structural.HoSo
{
    /// <summary>Bảng tóm tắt (tiêu đề, cột, bề rộng tương đối, dòng) để in trên tờ ghi chú chung của bộ bản vẽ KC.</summary>
    public sealed record BangTomTat(string TieuDe, string[] Cot, double[] Rong, List<string[]> Hang);

    public sealed class KetQuaThietKeTongHop
    {
        /// <summary>Mô hình (JSON) đã ghi tiết diện thép, BTCT, cốt thép, móng và cờ ketCau.daThietKe – nguồn duy nhất cho bản vẽ.</summary>
        public string JsonDaThietKe { get; set; } = "";
        public KetQuaThietKeThep? Thep { get; set; }
        public KetQuaThietKeBtct Btct { get; set; } = null!;
        public CauHinhBtct CauHinhBtct { get; set; } = null!;
        public KetQuaTaiTrong Tai { get; set; } = null!;
        /// <summary>Mô hình tính của công trình đã thiết kế: nguồn của hình, bảng nội lực trong thuyết minh và của tệp ETABS.</summary>
        public MoHinhTinhCuoi MoHinhTinh { get; set; } = null!;
        internal TepEtabsKem Etabs { get; set; } = new();
        public TaiLieu ThuyetMinh { get; set; } = null!;
        public TaiLieu? ThuyetMinhThep { get; set; }
        public TaiLieu ThuyetMinhBtct { get; set; } = null!;
        public List<BangTomTat> BangGhiChu { get; } = new();
        public List<string> NhatKy { get; } = new();
        /// <summary>Điều chỉnh tự động sau thiết kế (vd hạ đỉnh ray để cầu trục không chạm kết cấu mái đã tính lại).</summary>
        public List<string> DieuChinh { get; } = new();
        /// <summary>Cảnh báo khe hở cầu trục còn lại trên mô hình cuối (không tự sửa được).</summary>
        public List<string> CanhBaoKheHo { get; } = new();
        public bool Dat => (Thep == null || ThuyetMinhThepDat) && Btct.Dat;
        internal bool ThuyetMinhThepDat { get; set; } = true;
        /// <summary>Tên từng cấu kiện không đạt kèm điều kiện còn thiếu; rỗng khi mọi cấu kiện đạt.</summary>
        public List<string> KhongDat => (Thep == null ? Enumerable.Empty<string>() : NhaXuong.Structural.ThietKeThep.ThuyetMinhThep.KhongDat(Thep)).Concat(Btct.KhongDat).ToList();
    }

    /// <summary>Chuỗi thiết kế kết cấu đầy đủ từ một tệp mô hình: (1) khung thép – TCVN 5575, tự chọn tiết diện, ghi vào mô hình;
    /// (2) BTCT + móng – TCVN 5574 / 9362 / 10304 trên mô hình đã có tiết diện thép; (3) tải trọng của mô hình cuối; (4) gộp thuyết minh
    /// (tải trọng + thép + BTCT + móng) thành một tập có bìa, mục lục, tổng hợp kết quả. Bản vẽ KC dựng từ <see cref="KetQuaThietKeTongHop.JsonDaThietKe"/>
    /// nên tiết diện trên bản vẽ, thuyết minh và bảng thống kê luôn trùng nhau.</summary>
    public static class ThietKeTongHop
    {
        private static string S(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>
        /// Thiết kế toàn bộ. Tiết diện đã tính (kèo cao hơn, cột trên rộng hơn) có thể làm cầu trục chạm kết cấu mái hoặc mặt cột
        /// dù mô hình sơ bộ đạt khe hở: khi đó hạ đỉnh ray (bước 100 mm) / tăng λ (bước 250 mm) trên mô hình gốc rồi thiết kế lại (≤ 3 lần),
        /// ghi rõ điều chỉnh vào <see cref="KetQuaThietKeTongHop.DieuChinh"/> và thuyết minh.
        /// </summary>
        public static KetQuaThietKeTongHop Chay(string tepMoHinh, string ngay, string tenThuyetMinh, Action<string>? log = null, TepEtabsKem? etabs = null)
        {
            log ??= _ => { };
            string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_kh_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tam);
            try
            {
                string tep = tepMoHinh;
                var doc0 = DocGhiMoHinh.DocTep(tepMoHinh);
                var goc = doc0.CongTrinh == null ? null : DungMoHinh.Dung(doc0.CongTrinh, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
                var kheHoGoc = goc == null ? new HashSet<string>() : new HashSet<string>(goc.ThongBao.Where(LaKheHoCauTruc).Select(t => t.DuongDan));
                var dieuChinh = new List<string>();
                for (int lan = 0; ; lan++)
                {
                    var kq = ChayMotLan(tep, ngay, tenThuyetMinh, lan == 0 ? log : (x => log("   " + x)), etabs ?? new());
                    var doc = DocGhiMoHinh.DocTep(Ghi(tam, "kiem_tra.json", kq.JsonDaThietKe));
                    var dung = DungMoHinh.Dung(doc.CongTrinh!, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
                    var moi = dung.ThongBao.Where(t => LaKheHoCauTruc(t) && !kheHoGoc.Contains(t.DuongDan)).ToList();
                    if (moi.Count == 0 || lan >= 3)
                    {
                        kq.DieuChinh.AddRange(dieuChinh);
                        kq.CanhBaoKheHo.AddRange(moi.Select(t => t.NoiDung));
                        if (dieuChinh.Count > 0) kq.ThuyetMinh = GopThuyetMinh(kq, doc.CongTrinh!, dung.MoHinh!, ngay);
                        return kq;
                    }
                    // Tìm điều chỉnh nhỏ nhất trên mô hình ĐÃ THIẾT KẾ (tiết diện cố định), rồi áp vào mô hình gốc và thiết kế lại.
                    var ct = doc.CongTrinh!;
                    var truoc = ct.CauTruc.Select(c => (c.CaoDoDinhRay, c.TimRayDenTruc, c.NhipCauTruc)).ToList();
                    if (!ChinhKheHoCauTruc(ct)) { kq.DieuChinh.AddRange(dieuChinh); kq.CanhBaoKheHo.AddRange(moi.Select(t => t.NoiDung)); return kq; }
                    var nut = JsonNode.Parse(File.ReadAllText(tep))!;
                    var mang = nut["cauTruc"]!.AsArray();
                    for (int i = 0; i < ct.CauTruc.Count && i < mang.Count; i++)
                    {
                        var c = ct.CauTruc[i]; var t0 = truoc[i];
                        if (c.CaoDoDinhRay == t0.CaoDoDinhRay && c.TimRayDenTruc == t0.TimRayDenTruc) continue;
                        mang[i]!["caoDoDinhRay"] = c.CaoDoDinhRay;
                        mang[i]!["timRayDenTruc"] = c.TimRayDenTruc;
                        mang[i]!["nhipCauTruc"] = c.NhipCauTruc;
                        var dc = $"Cầu trục {i + 1} (nhịp {c.Nhip}, {S(c.SucNang, "0.#")} T): tiết diện đã tính làm thiếu khe hở cầu trục – " +
                                 (c.CaoDoDinhRay != t0.CaoDoDinhRay ? $"hạ đỉnh ray +{S(t0.CaoDoDinhRay / 1000, "0.000")} → +{S(c.CaoDoDinhRay / 1000, "0.000")}" : "") +
                                 (c.CaoDoDinhRay != t0.CaoDoDinhRay && c.TimRayDenTruc != t0.TimRayDenTruc ? "; " : "") +
                                 (c.TimRayDenTruc != t0.TimRayDenTruc ? $"tăng λ {t0.TimRayDenTruc:0} → {c.TimRayDenTruc:0} mm (Lk {S(t0.NhipCauTruc / 1000)} → {S(c.NhipCauTruc / 1000)} m)" : "") +
                                 "; đã thiết kế lại với vị trí ray mới. Kỹ sư xác nhận với catalogue cầu trục.";
                        dieuChinh.Add(dc);
                        log("[ĐIỀU CHỈNH] " + dc);
                    }
                    tep = Ghi(tam, Path.GetFileName(tepMoHinh), nut.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
                }
            }
            finally
            {
                try { Directory.Delete(tam, true); } catch (IOException) { }
            }
        }

        private static string Ghi(string thuMuc, string ten, string noiDung) { var p = Path.Combine(thuMuc, ten); File.WriteAllText(p, noiDung); return p; }

        private static bool LaKheHoCauTruc(ThongBao t) => t.MucDo == MucDo.CanhBao && t.DuongDan.StartsWith("cauTruc[")
            && (t.DuongDan.EndsWith(".caoDoDinhRay") || t.DuongDan.EndsWith(".timRayDenTruc"));

        /// <summary>Hạ đỉnh ray / tăng λ trên mô hình (tiết diện cố định) tới khi hết cảnh báo khe hở. Trả về false nếu không chỉnh được.</summary>
        public static bool ChinhKheHoCauTruc(CongTrinh ct)
        {
            bool daDoi = false;
            for (int lan = 0; lan < 60; lan++)
            {
                var kq = DungMoHinh.Dung(ct, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
                if (kq.MoHinh == null) return false;
                bool doi = false;
                for (int i = 0; i < ct.CauTruc.Count; i++)
                {
                    var c = ct.CauTruc[i];
                    if (kq.ThongBao.Any(t => LaKheHoCauTruc(t) && t.DuongDan == $"cauTruc[{i}].timRayDenTruc") && c.TimRayDenTruc < 1500)
                    { c.TimRayDenTruc += 250; c.NhipCauTruc -= 500; doi = true; }
                    if (kq.ThongBao.Any(t => LaKheHoCauTruc(t) && t.DuongDan == $"cauTruc[{i}].caoDoDinhRay") && c.CaoDoDinhRay > 3000)
                    { c.CaoDoDinhRay -= 100; doi = true; }
                }
                if (!doi) return daDoi && !kq.ThongBao.Any(LaKheHoCauTruc);
                daDoi = true;
            }
            return false;
        }

        private static KetQuaThietKeTongHop ChayMotLan(string tepMoHinh, string ngay, string tenThuyetMinh, Action<string> log, TepEtabsKem etabs)
        {
            var kq = new KetQuaThietKeTongHop { Etabs = etabs };
            string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tam);
            try
            {
                string json = File.ReadAllText(tepMoHinh);
                var doc = DocGhiMoHinh.DocTep(tepMoHinh);
                if (doc.CongTrinh == null) throw new ArgumentException("Tệp mô hình có lỗi: " + string.Join("; ", doc.ThongBao.Select(t => t.ToString())));
                var ct = doc.CongTrinh;

                // 1. Khung thép
                if (ct.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe)
                {
                    log("[1/4] Thiết kế kết cấu thép (TCVN 5575): chọn tiết diện, giải lại khung…");
                    var tk = new ThietKeKhungThep(CauHinhThietKeThep.MacDinh(), CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(tepMoHinh),
                        CauHinhNoiLuc.MacDinh(), KhaiBaoNoiLuc.DocTuMoHinh(tepMoHinh), null, null, null) { TuChon = true };
                    var kt = tk.ThietKe(ct);
                    kq.Thep = kt;
                    kq.ThuyetMinhThepDat = ThuyetMinhThep.TatCaDat(kt);
                    foreach (var s in kt.NhatKy) kq.NhatKy.Add("  thép: " + s);
                    log($"      {kt.SoVongLap} vòng{(kt.HoiTu ? " (hội tụ)" : " (CHƯA hội tụ)")}; {(kq.ThuyetMinhThepDat ? "mọi cấu kiện ĐẠT" : "KHÔNG ĐẠT: " + string.Join("; ", ThuyetMinhThep.KhongDat(kt)))}.");
                    kt.CongTrinh.KetCau ??= new KetCauKhaiBao();
                    json = GhiKetCauThep(json, kt, ngay, tenThuyetMinh);
                }
                else log("[1/4] Khung BTCT: bỏ qua thiết kế thép.");

                // 2. BTCT + móng trên mô hình đã có tiết diện thép
                log("[2/4] Thiết kế BTCT và móng (TCVN 5574, 9362, 10304)…");
                string tep1 = Path.Combine(tam, Path.GetFileName(tepMoHinh));
                File.WriteAllText(tep1, json);
                var doc1 = DocGhiMoHinh.DocTep(tep1);
                if (doc1.CongTrinh == null) throw new InvalidOperationException("Mô hình sau thiết kế thép không đọc lại được.");
                var chB = CauHinhBtct.MacDinh();
                var tb = new ThietKeBtct(doc1.CongTrinh, chB, KhaiBaoBtct.DocTuMoHinh(tep1), null, null, null, null,
                    KhaiBaoTaiTrong.DocTuMoHinh(tep1), null, KhaiBaoNoiLuc.DocTuMoHinh(tep1));
                var kb = tb.Chay();
                kq.Btct = kb; kq.CauHinhBtct = chB;
                foreach (var s in kb.NhatKy) kq.NhatKy.Add("  btct: " + s);
                log($"      {kb.Bang.Count} nhóm cấu kiện / móng; {(kb.Dat ? "mọi cấu kiện ĐẠT" : "KHÔNG ĐẠT: " + string.Join("; ", kb.KhongDat))}.");
                json = XuatThietKeBtct.CapNhatJson(json, kb, doc1.CongTrinh.KetCau, tb.KhaiBaoMong(), ngay, tenThuyetMinh, tb.KhaiBaoChanCot());
                kq.JsonDaThietKe = json;

                // 3. Tải trọng của mô hình cuối
                log("[3/4] Lập tải trọng của mô hình đã thiết kế (thuyết minh phần tải trọng)…");
                string tep2 = Path.Combine(tam, "da_thiet_ke.json");
                File.WriteAllText(tep2, json);
                var doc2 = DocGhiMoHinh.DocTep(tep2);
                var dung = DungMoHinh.Dung(doc2.CongTrinh!, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
                if (!dung.ThanhCong) throw new InvalidOperationException("Mô hình đã thiết kế không dựng lại được.");
                kq.MoHinhTinh = new MoHinhTinhCuoi(dung.MoHinh!, KhaiBaoTaiTrong.DocTuMoHinh(tep2), KhaiBaoNoiLuc.DocTuMoHinh(tep2), kq.Thep);
                kq.Tai = kq.MoHinhTinh.Tai;

                // 4. Thuyết minh tổng hợp
                log("[4/4] Gộp thuyết minh tính toán (tải trọng + thép + BTCT + móng) có mục lục…");
                kq.ThuyetMinhThep = kq.Thep != null ? ThuyetMinhThep.Tao(kq.Thep, ngay) : null;
                kq.ThuyetMinhBtct = XuatThietKeBtct.TaoThuyetMinh(kb, chB.CanhBao, ngay);
                LapBangGhiChu(kq, doc2.CongTrinh!);
                kq.ThuyetMinh = GopThuyetMinh(kq, doc2.CongTrinh!, dung.MoHinh!, ngay);
                return kq;
            }
            finally
            {
                try { Directory.Delete(tam, true); } catch (IOException) { }
            }
        }

        /// <summary>Thay mục ketCau (và cauTruc[i].damCauTruc) của mô hình gốc bằng tiết diện thép đã chọn; đánh dấu daThietKe.thep.</summary>
        public static string GhiKetCauThep(string jsonGoc, KetQuaThietKeThep kq, string ngay, string tenThuyetMinh)
        {
            var kc = kq.CongTrinh.KetCau!;
            kc.DaThietKe ??= new DaThietKeKhaiBao();
            kc.DaThietKe.Thep = true; kc.DaThietKe.Ngay = ngay; kc.DaThietKe.ThuyetMinh = tenThuyetMinh;
            var goc = JsonNode.Parse(jsonGoc, documentOptions: new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })!.AsObject();
            string khoa = goc.Select(p => p.Key).FirstOrDefault(k => string.Equals(k, "ketCau", StringComparison.OrdinalIgnoreCase)) ?? "ketCau";
            goc[khoa] = JsonNode.Parse(JsonTuyChon.Ghi(kc));
            if (goc["cauTruc"] is JsonArray ds)
                for (int i = 0; i < ds.Count && i < kq.CongTrinh.CauTruc.Count; i++)
                    if (ds[i] is JsonObject o && kq.CongTrinh.CauTruc[i].DamCauTruc != null)
                        o["damCauTruc"] = JsonNode.Parse(JsonTuyChon.Ghi(kq.CongTrinh.CauTruc[i].DamCauTruc));
            return goc.ToJsonString(JsonTuyChon.MacDinh);
        }

        private static TaiLieu GopThuyetMinh(KetQuaThietKeTongHop kq, CongTrinh ct, MoHinhDaDung m, string ngay)
        {
            var tt = ct.ThongTin;
            bool thep = kq.Thep != null;
            var t = new TaiLieu
            {
                TieuDe = "THUYẾT MINH KẾT CẤU",
                PhuDe = $"{tt.Ten} – {tt.HangMuc}",
                ChanTrang = $"{tt.Ten} – Thuyết minh kết cấu – kỹ sư có chứng chỉ kiểm tra và ký",
                CanhBaoDau = m.KetCau.CanCuTinh.ToUpper(new System.Globalization.CultureInfo("vi-VN")) + ". " + TaiLieu.CanhBaoMacDinh,
                Bia = new List<(string, string)>
                {
                    ("CÔNG TRÌNH:", tt.Ten), ("HẠNG MỤC:", tt.HangMuc), ("ĐỊA ĐIỂM:", tt.DiaDiem.Ten), ("CHỦ ĐẦU TƯ:", tt.ChuDauTu),
                    ("PHẦN:", "KẾT CẤU – " + (thep ? "khung thép tiền chế, móng BTCT" : "khung BTCT, móng BTCT")), ("MÃ HỒ SƠ:", tt.MaHoSo), ("NGÀY LẬP:", ngay),
                },
                KyDuyet = { "NGƯỜI TÍNH", "KIỂM TRA", "CHỦ TRÌ KẾT CẤU" },
            };
            t.Bia!.RemoveAll(b => string.IsNullOrWhiteSpace(b.Item2));
            t.MucLuc("MỤC LỤC", 2);

            // Mở đầu
            t.Muc(1, "MỞ ĐẦU – PHẠM VI VÀ TỔNG HỢP KẾT QUẢ");
            t.Muc(2, "Phạm vi tính toán");
            var nhip = string.Join(" + ", ct.KhoiNha.Nhip.Select(x => S(x / 1000) + " m"));
            t.Doan($"Công trình {tt.Ten}: {ct.ChuTheoNha("nhà xưởng")} {(thep ? "khung thép tiền chế" : "khung BTCT")} nhịp {nhip}, dài {S(m.BuocCot.Sum() / 1000)} m, {m.KetCau.KhungNgang.Count} khung ngang" +
                   (ct.CauTruc.Count > 0 ? $", {ct.CauTruc.Count} cầu trục ({string.Join(", ", ct.CauTruc.Select(c => S(c.SucNang, "0.#") + " T"))})" : "") +
                   (ct.KhoiVanPhong != null ? $", khối văn phòng {ct.KhoiVanPhong.SoTang} tầng" : "") + ".");
            t.Doan("Tập thuyết minh gồm: căn cứ và giải pháp kết cấu; PHẦN 1 – tải trọng và tác động (TCVN 2737:2023); " + "PHẦN 2 – mô hình tính toán và nội lực; " + (thep ? "PHẦN 3 – kết cấu thép (TCVN 5575:2024); PHẦN 4 – " : "PHẦN 3 – ") +
                   "kết cấu bê tông cốt thép và móng (TCVN 5574:2018, TCVN 9362:2026, TCVN 10304:2025). Nội lực lấy từ bộ giải khung phẳng của phần mềm; mọi phần dùng chung một mô hình công trình, nên tiết diện trong thuyết minh trùng với bản vẽ kết cấu và bảng thống kê.");
            t.Doan("Trình tự: chọn tiết diện thép (giải lại khung tới khi tiết diện ổn định) → ghi vào mô hình → thiết kế cột/dầm/sàn BTCT và móng với phản lực của khung đã chọn → ghi vào mô hình → lập lại tải trọng, xuất bản vẽ từ mô hình cuối.");
            if (kq.DieuChinh.Count > 0 || kq.CanhBaoKheHo.Count > 0)
            {
                t.Muc(2, "Điều chỉnh vị trí ray cầu trục sau thiết kế");
                foreach (var d in kq.DieuChinh) t.Doan(d);
                foreach (var d in kq.CanhBaoKheHo) t.Doan("CẢNH BÁO (chưa tự sửa được): " + d);
            }
            t.Muc(2, "Tổng hợp tiết diện và hệ số sử dụng");
            var hang = new List<string[]>();
            var noi = new List<int>();
            if (kq.Thep != null)
                foreach (var h in ThuyetMinhThep.HangTongHop(kq.Thep))
                {
                    if (h[7].ToUpperInvariant().Contains("KHÔNG")) noi.Add(hang.Count);
                    hang.Add(new[] { "Thép", h[0], h[2], h[3], h[4], h[7] });
                }
            foreach (var b in kq.Btct.Bang)
            {
                if (b.KetLuan.ToUpperInvariant().Contains("KHÔNG")) noi.Add(hang.Count);
                hang.Add(new[] { b.Nhom, b.Ma, b.TietDien + (string.IsNullOrWhiteSpace(b.CotThep) || b.CotThep == "–" ? "" : "; " + b.CotThep), S(b.HeSo, "0.00"), b.ChiPhoi, b.KetLuan });
            }
            t.Bang(new[] { "Nhóm", "Cấu kiện", "Tiết diện / cốt thép", "Hệ số", "Điều kiện / nội lực quyết định", "Kết luận" }, hang, "Bảng tổng hợp kết quả", new double[] { 9, 22, 34, 8, 34, 11 }, noi);
            if (kq.Btct.CanhBao.Count > 0 || kq.Thep?.ThongBao.Any() == true)
            {
                t.Muc(2, "Các điểm kỹ sư cần xem xét");
                foreach (var c in kq.Btct.CanhBao.Distinct()) t.Doan("– " + c);
                if (kq.Thep != null) foreach (var c in kq.Thep.ThongBao) t.Doan("– " + c);
                t.Doan("– Liên kết kèo, cột, giằng (bu lông, đường hàn, bản mã) vẽ theo cấu tạo, CHƯA tính (trừ nóc gió); kỹ sư tính kiểm tra trước khi phát hành.");
            }

            GiaiPhapKetCau.Them(t, kq, m);

            int so = 0;
            t.ThemPhan(++so, "TẢI TRỌNG VÀ TÁC ĐỘNG", ThuyetMinhTaiTrong.Tao(kq.Tai, ngay, kq.MoHinhTinh.DienHinh));
            t.ThemPhan(++so, "MÔ HÌNH TÍNH TOÁN VÀ NỘI LỰC", ThuyetMinhMoHinh.Tao(kq, so, kq.Etabs));
            if (kq.ThuyetMinhThep != null) t.ThemPhan(++so, "KẾT CẤU THÉP", kq.ThuyetMinhThep);
            t.ThemPhan(++so, "KẾT CẤU BÊ TÔNG CỐT THÉP VÀ MÓNG", kq.ThuyetMinhBtct);

            t.NgatTrang();
            t.Muc(1, "KẾT LUẬN CHUNG");
            t.Doan(kq.Dat
                ? "Với tải trọng, sơ đồ tính và giả thiết đã nêu, mọi cấu kiện đã tính (khung, cấu kiện phụ, BTCT, móng) thoả các điều kiện bền, ổn định, biến dạng theo tiêu chuẩn áp dụng; hệ số sử dụng ghi trong bảng tổng hợp."
                : $"KHÔNG ĐẠT: {string.Join("; ", kq.KhongDat)} (tô đỏ trong bảng tổng hợp) – kỹ sư điều chỉnh tiết diện / giải pháp trước khi dùng.");
            t.Doan("Phạm vi CHƯA tính trong tập này: liên kết khung chính gồm kèo, cột, giằng (bu lông, hàn, bản mã), mỏi dầm cầu trục, động đất, P-Δ, móng băng văn phòng, vai cột BTCT, lực dọc nhà lên móng đơn, thép giằng móng nhận mô men dọc nhà của đài một hàng cọc (xem hạn chế từng phần).");
            t.CanhBao(m.KetCau.CanCuTinh.ToUpper(new System.Globalization.CultureInfo("vi-VN")) + ". " + TaiLieu.CanhBaoMacDinh);
            return t;
        }

        private static string MoTaNen(KetQuaThietKeBtct b, KetCauKhaiBao? kc)
        {
            var dc = kc?.DiaChat;
            string moTa = string.IsNullOrWhiteSpace(dc?.MoTa) ? "" : "; " + dc!.MoTa;
            if (dc?.SucChiuTai is double r) return $"R = {S(r, "0")} kPa tại đáy móng (người dùng nhập){moTa}";
            if (b.Nen is not { } n) return "R GIẢ ĐỊNH theo cấu hình – cần báo cáo khảo sát địa chất";
            string nguon = $"theo {n.Nguon}{(n.LaMau ? " (thay bằng khảo sát tại công trình trước khi thi công)" : "")}{moTa}";
            if (n.NenDungCoc) return $"Nền yếu, dùng móng cọc: {n.LyDo}; {nguon}";
            return n.R is double rn ? $"R = {S(rn, "0")} kPa tại đáy móng sâu {S(n.SauDayMong)} m; {nguon}" : "R GIẢ ĐỊNH theo cấu hình: số liệu lớp đất chưa đủ để tính; " + nguon;
        }

        private static void LapBangGhiChu(KetQuaThietKeTongHop kq, CongTrinh ct)
        {
            var b = kq.Btct;
            var vl = new List<string[]>();
            if (kq.Thep != null)
            {
                var v = kq.Thep.CauHinh.VatLieu;
                vl.Add(new[] { "Thép hình tổ hợp, thép tấm", $"{v.Mac}: fy = {S(v.Fy)} MPa, f = {string.Join("; ", v.F.Select(x => $"{S(x.Day)} MPa (t ≤ {S(x.ToiDa)})"))}, E = {S(v.E, "0")} MPa" });
                vl.Add(new[] { "Xà gồ, giằng", "Xà gồ C/Z cán nguội mạ kẽm; giằng tròn / thép góc theo bảng tiết diện" });
                vl.Add(new[] { "Que hàn, bu lông", "Que hàn N42 (E43xx) hoặc tương đương; bu lông liên kết cấp bền 8.8; bu lông neo theo chi tiết chân cột" });
            }
            vl.Add(new[] { "Bê tông khung / cấu kiện BTCT", $"{b.Bt.Cap}: Rb = {S(b.Bt.Rb)} MPa, Rbt = {S(b.Bt.Rbt, "0.###")} MPa, Eb = {S(b.Bt.Eb, "0")} MPa" });
            vl.Add(new[] { "Bê tông móng, giằng móng", $"{b.BtMong.Cap}: Rb = {S(b.BtMong.Rb)} MPa; lót móng B7,5 dày 100" });
            vl.Add(new[] { "Cốt thép dọc / đai", $"{b.ThDoc.Mac} (Rs = {S(b.ThDoc.Rs, "0")} MPa); đai {b.ThDai.Mac} (Rsw = {S(b.ThDai.Rsw, "0")} MPa); móng {b.ThMong.Mac}" });
            vl.Add(new[] { "Nền", MoTaNen(b, ct.KetCau) });
            kq.BangGhiChu.Add(new BangTomTat("VẬT LIỆU KẾT CẤU (THEO THUYẾT MINH TÍNH TOÁN)", new[] { "BỘ PHẬN", "QUY CÁCH" }, new double[] { 55, 175 }, vl));

            var tai = new List<string[]>();
            var tk = kq.Tai;
            foreach (var x in tk.Bang.FirstOrDefault(z => z.Ten == "HoatTai")?.Hang ?? new List<object?[]>())
                if (x.Length >= 5) tai.Add(new[] { "Hoạt tải " + x[0], $"{Fmt(x[2])} kN/m² (γf = {Fmt(x[3])})" });
            if (tk.Gio is { } g) tai.Add(new[] { "Gió", $"vùng {g.Vung}, địa hình {g.DiaHinh}: W3s,10 = {S(g.W3s10, "0.###")} kN/m²; Wk/c = {S(g.WDonVi, "0.###")} kN/m² (γf = {S(g.GammaF)})" });
            foreach (var c in tk.CauTruc) tai.Add(new[] { $"Cầu trục nhịp {c.Nhip}", $"{c.SoCauTruc} × {S(c.SucNang, "0.#")} T: Pmax = {S(c.PMax, "0.#")} kN, Dmax = {S(c.DMax, "0.#")} kN, T = {S(c.T)} kN (tiêu chuẩn)" });
            tai.Add(new[] { "Tổ hợp", $"{tk.ToHop.Count} tổ hợp (cơ bản TTGH I + tiêu chuẩn TTGH II) theo TCVN 2737:2023" });
            kq.BangGhiChu.Add(new BangTomTat("TẢI TRỌNG THIẾT KẾ CHÍNH (TCVN 2737:2023)", new[] { "TẢI TRỌNG", "GIÁ TRỊ" }, new double[] { 55, 175 }, tai));

            var td = new List<string[]>();
            if (kq.Thep != null)
                foreach (var h in ThuyetMinhThep.HangTongHop(kq.Thep)) td.Add(new[] { h[0], h[2], h[3], h[7] });
            foreach (var x in b.Bang) td.Add(new[] { x.Ma, x.TietDien + (string.IsNullOrWhiteSpace(x.CotThep) || x.CotThep == "–" ? "" : "; " + x.CotThep), S(x.HeSo, "0.00"), x.KetLuan });
            kq.BangGhiChu.Add(new BangTomTat("TIẾT DIỆN ĐÃ CHỌN VÀ HỆ SỐ SỬ DỤNG (TÓM TẮT THUYẾT MINH)", new[] { "CẤU KIỆN", "TIẾT DIỆN / CỐT THÉP", "HỆ SỐ", "KẾT LUẬN" }, new double[] { 55, 130, 18, 27 }, td));
        }

        private static string Fmt(object? o) => o is double d ? S(d, "0.###") : o?.ToString() ?? "";
    }
}
