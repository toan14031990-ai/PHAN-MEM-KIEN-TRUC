using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using NhaXuong.Core.CauHinh;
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
        public TaiLieu ThuyetMinh { get; set; } = null!;
        public TaiLieu? ThuyetMinhThep { get; set; }
        public TaiLieu ThuyetMinhBtct { get; set; } = null!;
        public List<BangTomTat> BangGhiChu { get; } = new();
        public List<string> NhatKy { get; } = new();
        public bool Dat => (Thep == null || ThuyetMinhThepDat) && Btct.Dat;
        internal bool ThuyetMinhThepDat { get; set; } = true;
    }

    /// <summary>Chuỗi thiết kế kết cấu đầy đủ từ một tệp mô hình: (1) khung thép – TCVN 5575, tự chọn tiết diện, ghi vào mô hình;
    /// (2) BTCT + móng – TCVN 5574 / 9362 / 10304 trên mô hình đã có tiết diện thép; (3) tải trọng của mô hình cuối; (4) gộp thuyết minh
    /// (tải trọng + thép + BTCT + móng) thành một tập có bìa, mục lục, tổng hợp kết quả. Bản vẽ KC dựng từ <see cref="KetQuaThietKeTongHop.JsonDaThietKe"/>
    /// nên tiết diện trên bản vẽ, thuyết minh và bảng thống kê luôn trùng nhau.</summary>
    public static class ThietKeTongHop
    {
        private static string S(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        public static KetQuaThietKeTongHop Chay(string tepMoHinh, string ngay, string tenThuyetMinh, Action<string>? log = null)
        {
            log ??= _ => { };
            var kq = new KetQuaThietKeTongHop();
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
                    log($"      {kt.SoVongLap} vòng{(kt.HoiTu ? " (hội tụ)" : " (CHƯA hội tụ)")}; {(kq.ThuyetMinhThepDat ? "mọi cấu kiện ĐẠT" : "CÒN cấu kiện KHÔNG ĐẠT")}.");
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
                log($"      {kb.Bang.Count} nhóm cấu kiện / móng; {(kb.Dat ? "mọi cấu kiện ĐẠT" : "CÒN cấu kiện KHÔNG ĐẠT")}.");
                json = XuatThietKeBtct.CapNhatJson(json, kb, doc1.CongTrinh.KetCau, tb.KhaiBaoMong(), ngay, tenThuyetMinh);
                kq.JsonDaThietKe = json;

                // 3. Tải trọng của mô hình cuối
                log("[3/4] Lập tải trọng của mô hình đã thiết kế (thuyết minh phần tải trọng)…");
                string tep2 = Path.Combine(tam, "da_thiet_ke.json");
                File.WriteAllText(tep2, json);
                var doc2 = DocGhiMoHinh.DocTep(tep2);
                var dung = DungMoHinh.Dung(doc2.CongTrinh!, QuyTacThietKe.MacDinh(), QuyTacKienTruc.MacDinh(), QuyTacKetCau.MacDinh());
                if (!dung.ThanhCong) throw new InvalidOperationException("Mô hình đã thiết kế không dựng lại được.");
                kq.Tai = LapTaiTrong.Lap(dung.MoHinh!, CauHinhTaiTrong.MacDinh(), KhaiBaoTaiTrong.DocTuMoHinh(tep2));

                // 4. Thuyết minh tổng hợp
                log("[4/4] Gộp thuyết minh tính toán (tải trọng + thép + BTCT + móng) có mục lục…");
                kq.ThuyetMinhThep = kq.Thep != null ? ThuyetMinhThep.Tao(kq.Thep, ngay) : null;
                kq.ThuyetMinhBtct = XuatThietKeBtct.TaoThuyetMinh(kb, chB.CanhBao, ngay);
                kq.ThuyetMinh = GopThuyetMinh(kq, doc2.CongTrinh!, dung.MoHinh!, ngay);
                LapBangGhiChu(kq, doc2.CongTrinh!);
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
                TieuDe = "THUYẾT MINH TÍNH TOÁN KẾT CẤU",
                PhuDe = $"{tt.Ten} – {tt.HangMuc}",
                ChanTrang = $"{tt.Ten} – Thuyết minh kết cấu – THIẾT KẾ SƠ BỘ, kỹ sư có chứng chỉ kiểm tra và ký",
                CanhBaoDau = "THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ. " + TaiLieu.CanhBaoMacDinh,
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
            t.Doan($"Công trình {tt.Ten}: nhà xưởng {(thep ? "khung thép tiền chế" : "khung BTCT")} nhịp {nhip}, dài {S(m.BuocCot.Sum() / 1000)} m, {m.KetCau.KhungNgang.Count} khung ngang" +
                   (ct.CauTruc.Count > 0 ? $", {ct.CauTruc.Count} cầu trục ({string.Join(", ", ct.CauTruc.Select(c => S(c.SucNang, "0.#") + " T"))})" : "") +
                   (ct.KhoiVanPhong != null ? $", khối văn phòng {ct.KhoiVanPhong.SoTang} tầng" : "") + ".");
            t.Doan("Tập thuyết minh gồm: PHẦN 1 – tải trọng và tác động (TCVN 2737:2023); " + (thep ? "PHẦN 2 – kết cấu thép (TCVN 5575:2024); PHẦN 3 – " : "PHẦN 2 – ") +
                   "kết cấu bê tông cốt thép và móng (TCVN 5574:2018, TCVN 9362:2012, TCVN 10304:2014). Nội lực lấy từ bộ giải khung phẳng của phần mềm; mọi phần dùng chung một mô hình công trình, nên tiết diện trong thuyết minh trùng với bản vẽ kết cấu và bảng thống kê.");
            t.Doan("Trình tự: chọn tiết diện thép (giải lại khung tới khi tiết diện ổn định) → ghi vào mô hình → thiết kế cột/dầm/sàn BTCT và móng với phản lực của khung đã chọn → ghi vào mô hình → lập lại tải trọng, xuất bản vẽ từ mô hình cuối.");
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
                t.Doan("– Liên kết (bu lông, đường hàn, bản mã, chân cột) vẽ theo cấu tạo, CHƯA tính; kỹ sư tính kiểm tra trước khi phát hành.");
            }

            int so = 0;
            t.ThemPhan(++so, "TẢI TRỌNG VÀ TÁC ĐỘNG", ThuyetMinhTaiTrong.Tao(kq.Tai, ngay));
            if (kq.ThuyetMinhThep != null) t.ThemPhan(++so, "KẾT CẤU THÉP", kq.ThuyetMinhThep);
            t.ThemPhan(++so, "KẾT CẤU BÊ TÔNG CỐT THÉP VÀ MÓNG", kq.ThuyetMinhBtct);

            t.NgatTrang();
            t.Muc(1, "KẾT LUẬN CHUNG");
            t.Doan(kq.Dat
                ? "Với tải trọng, sơ đồ tính và giả thiết đã nêu, mọi cấu kiện đã tính (khung, cấu kiện phụ, BTCT, móng) thoả các điều kiện bền, ổn định, biến dạng theo tiêu chuẩn áp dụng; hệ số sử dụng ghi trong bảng tổng hợp."
                : "CÒN cấu kiện KHÔNG ĐẠT (tô đỏ trong bảng tổng hợp) – kỹ sư điều chỉnh tiết diện / giải pháp trước khi dùng.");
            t.Doan("Phạm vi CHƯA tính trong tập này: liên kết (bu lông, hàn, bản mã, chân cột), mỏi dầm cầu trục, động đất, P-Δ, móng băng văn phòng, vai cột BTCT (xem hạn chế từng phần).");
            t.CanhBao("THIẾT KẾ SƠ BỘ DO PHẦN MỀM HỖ TRỢ. " + TaiLieu.CanhBaoMacDinh);
            return t;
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
            var nen = ct.KetCau?.DiaChat;
            vl.Add(new[] { "Nền", nen?.SucChiuTai is double r ? $"R = {S(r, "0")} kPa tại đáy móng (người dùng nhập){(string.IsNullOrWhiteSpace(nen.MoTa) ? "" : "; " + nen.MoTa)}" : "R GIẢ ĐỊNH theo cấu hình – cần báo cáo khảo sát địa chất" });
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
