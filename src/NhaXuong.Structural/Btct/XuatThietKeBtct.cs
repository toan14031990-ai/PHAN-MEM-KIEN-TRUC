using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Đổi kết quả thiết kế BTCT/móng sang: tài liệu thuyết minh dùng chung (Core <see cref="TaiLieu"/> → Word/PDF),
    /// bảng Excel (tiết diện + hệ số sử dụng từng cấu kiện, mọi điều kiện kiểm tra), và cập nhật mục <c>ketCau</c> của tệp mô hình.</summary>
    public static class XuatThietKeBtct
    {
        public static readonly string[] CotKiemTra = { "Điều kiện kiểm tra", "Biểu thức", "Tác dụng", "Khả năng / giới hạn", "Đơn vị", "Hệ số", "Kết luận", "Căn cứ" };

        // ───────────────────────────── thuyết minh ─────────────────────────────

        public static TaiLieu TaoThuyetMinh(KetQuaThietKeBtct kq, string canhBao, string ngay)
        {
            var t = new TaiLieu
            {
                TieuDe = "THUYẾT MINH TÍNH TOÁN KẾT CẤU BÊ TÔNG CỐT THÉP VÀ MÓNG",
                PhuDe = $"{(string.IsNullOrEmpty(kq.TenCongTrinh) ? "Công trình" : kq.TenCongTrinh)} – {(kq.KhungBtct ? "khung BTCT" : "khung thép (chỉ móng" + (kq.CauKien.Count > 0 ? " và khối văn phòng BTCT)" : ")"))} – lập ngày {ngay}",
            };
            if (!string.IsNullOrWhiteSpace(canhBao)) t.CanhBaoDau = canhBao;

            t.Muc(1, "1. SỐ LIỆU CHUNG");
            t.Muc(2, "1.1. Tiêu chuẩn áp dụng");
            t.Doan("TCVN 5574:2018 Thiết kế kết cấu bê tông và bê tông cốt thép; TCVN 9362:2026 Thiết kế nền nhà và công trình; TCVN 10304:2025 Móng cọc – tiêu chuẩn thiết kế; TCVN 2737:2023 Tải trọng và tác động (tải trọng, tổ hợp lấy từ module tải trọng); nội lực từ bộ giải khung ngang phẳng.");
            t.Muc(2, "1.2. Vật liệu");
            var vl = new List<string[]>();
            void Bt(string ten, BeTong b) => vl.Add(new[] { ten, b.Cap, $"Rb = {Dd.S(b.Rb)}; Rbt = {Dd.S(b.Rbt)}; Rb,ser = {Dd.S(b.RbSer)}; Rbt,ser = {Dd.S(b.RbtSer)} MPa", $"Eb = {Dd.S(b.Eb, "0")} MPa" });
            void Th(string ten, CotThep c) => vl.Add(new[] { ten, c.Mac, $"Rs = {Dd.S(c.Rs, "0")}; Rsc = {Dd.S(c.Rsc, "0")}; Rsw = {Dd.S(c.Rsw, "0")} MPa", $"Es = {Dd.S(c.Es, "0")} MPa; ξR = {Dd.S(c.XiR, "0.###")}" });
            Bt("Bê tông khung, dầm, sàn", kq.Bt); Bt("Bê tông móng", kq.BtMong);
            Th("Thép dọc", kq.ThDoc); Th("Thép đai", kq.ThDai); Th("Thép sàn", kq.ThSan); Th("Thép móng", kq.ThMong);
            t.Bang(new[] { "Vật liệu", "Cấp / mác", "Cường độ tính toán", "Mô đun" }, vl, doRong: new[] { 0.22, 0.12, 0.44, 0.22 });
            t.Muc(2, "1.3. Giả thiết tính toán");
            foreach (var g in kq.GiaThiet) t.Doan("• " + g);
            t.Muc(2, "1.4. Quá trình chọn tiết diện (giải lại khung với tiết diện mới)");
            foreach (var s in kq.NhatKy) t.Doan("• " + s);
            t.Doan(kq.HoiTu ? $"Hội tụ sau {kq.SoVongLap} vòng: nội lực dùng thiết kế ứng với đúng tiết diện đã chọn." : $"Chưa hội tụ sau {kq.SoVongLap} vòng – xem cảnh báo.");
            if (kq.CanhBao.Count > 0)
            {
                t.Muc(2, "1.5. Cảnh báo cần kỹ sư xem xét");
                foreach (var c in kq.CanhBao) t.CanhBao(c);
            }

            t.NgatTrang();
            t.Muc(1, "2. BẢNG TỔNG HỢP TIẾT DIỆN ĐÃ CHỌN VÀ HỆ SỐ SỬ DỤNG");
            t.Bang(new[] { "Loại", "Cấu kiện", "Vị trí", "Tiết diện (mm)", "Cốt thép", "Hệ số sử dụng", "Nội lực / chỉ số chi phối", "Kết luận" },
                kq.Bang.Select(b => new[] { b.Nhom, b.Ma, b.ViTri, b.TietDien, b.CotThep, Dd.S(b.HeSo, "0.00"), b.ChiPhoi, b.KetLuan }).ToList(),
                doRong: new[] { 0.07, 0.14, 0.15, 0.10, 0.18, 0.08, 0.20, 0.08 },
                hangNoi: kq.Bang.Select((b, i) => (b, i)).Where(x => x.b.KetLuan != "ĐẠT").Select(x => x.i));
            t.Doan("Hệ số sử dụng = nội lực tác dụng / khả năng chịu lực (hoặc chỉ số / giới hạn) lớn nhất trong các điều kiện kiểm tra của cấu kiện; ≤ 1,00 là đạt.");

            int so = 3;
            if (kq.CauKien.Count > 0)
            {
                t.NgatTrang();
                t.Muc(1, $"{so}. TÍNH TOÁN CẤU KIỆN BÊ TÔNG CỐT THÉP");
                int i = 0;
                foreach (var c in kq.CauKien) { if (i > 0) t.NgatTrang(); CauKien(t, c, $"{so}.{++i}"); }
                so++;
            }
            if (kq.ChanCot.Count > 0)
            {
                t.NgatTrang();
                t.Muc(1, $"{so}. TÍNH TOÁN CHÂN CỘT THÉP – BẢN ĐẾ, BU LÔNG NEO");
                int i = 0;
                foreach (var c in kq.ChanCot) { if (i > 0) t.NgatTrang(); CauKien(t, c, $"{so}.{++i}"); }
                so++;
            }
            if (kq.Nen != null)
            {
                t.NgatTrang();
                t.Muc(1, $"{so++}. ĐIỀU KIỆN ĐỊA CHẤT VÀ SỨC CHỊU TẢI CỦA NỀN");
                MucNenDat(t, kq.Nen);
            }
            if (kq.Mong.Count > 0)
            {
                t.NgatTrang();
                t.Muc(1, $"{so}. TÍNH TOÁN MÓNG");
                int i = 0;
                foreach (var m in kq.Mong) { if (i > 0) t.NgatTrang(); CauKien(t, m.Tm, $"{so}.{++i}"); }
                so++;
            }

            t.NgatTrang();
            t.Muc(1, $"{so}. KẾT LUẬN");
            int khong = kq.Bang.Count(b => b.KetLuan != "ĐẠT");
            t.Doan(khong == 0
                ? $"Tất cả {kq.Bang.Count} nhóm cấu kiện và móng ĐẠT các điều kiện kiểm tra theo TCVN 5574:2018 / TCVN 9362:2026 / TCVN 10304:2025 với nội lực từ bộ giải khung; hệ số sử dụng lớn nhất {Dd.S(kq.Bang.Select(b => b.HeSo).DefaultIfEmpty(0).Max(), "0.00")}."
                : $"{khong} / {kq.Bang.Count} nhóm KHÔNG ĐẠT: {string.Join("; ", kq.KhongDat)} (xem bảng tổng hợp và mục tính toán tương ứng): kỹ sư điều chỉnh tiết diện, vật liệu hoặc sơ đồ kết cấu.");
            t.Doan("Tiết diện cột, dầm, sàn và kích thước, lưới thép móng đã được ghi vào mục ketCau của tệp mô hình (tệp *_CAP-NHAT.json) để bản vẽ kết cấu dùng.");
            t.CanhBao(TaiLieu.CanhBaoMacDinh);
            t.Bang(new[] { "Người tính", "Người kiểm tra", "Chủ trì kết cấu (chứng chỉ hành nghề)" }, new List<string[]> { new[] { "\n\n\n", "\n\n\n", "\n\n\n" } });
            return t;
        }

        private static void CauKien(TaiLieu t, ThuyetMinhCk c, string so)
        {
            t.Muc(2, c.Ten.Contains(c.Ma) ? $"{so}. {c.Ten}" : $"{so}. {c.Ten} – {c.Ma}");
            t.Doan($"Vị trí: {c.ViTri}. Tiết diện: {c.TietDien}. Cốt thép: {c.CotThep}.");
            foreach (var d in c.Dong)
                switch (d.Kieu)
                {
                    case KieuDong.TieuDe: t.Muc(3, d.Text); break;
                    case KieuDong.VanBan: t.Doan(d.Text); break;
                    case KieuDong.CongThuc: t.CongThuc(d.Text); break;
                    case KieuDong.CanhBao: t.CanhBao(d.Text); break;
                    case KieuDong.Bang:
                        if (d.Bang.Count > 0) t.Bang(d.Bang[0], d.Bang.Skip(1).ToList());
                        break;
                }
            t.Muc(3, "Tổng hợp kiểm tra");
            t.Bang(CotKiemTra, c.KiemTra.Select(DongKiem).ToList(), doRong: new[] { 0.2, 0.16, 0.1, 0.11, 0.07, 0.07, 0.1, 0.19 },
                hangNoi: c.KiemTra.Select((k, i) => (k, i)).Where(x => !x.k.Dat).Select(x => x.i));
            t.Doan($"KẾT LUẬN: {c.KetLuan} – hệ số sử dụng lớn nhất {Dd.S(c.HeSoMax, "0.00")}.");
        }

        private static string[] DongKiem(MucKiemTra k) => new[]
        {
            k.Ten, k.BieuThuc, Dd.S(k.TacDung, "0.###"), Dd.S(k.KhaNang, "0.###"), k.DonVi,
            k.NguocChieu ? (k.Dat ? "–" : ">1") : Dd.S(k.HeSo, "0.00"), k.Dat ? "Đạt" : "KHÔNG ĐẠT", k.CanCu,
        };

        // ───────────────────────────── Excel ─────────────────────────────

        public static List<BangTinh> TaoBang(KetQuaThietKeBtct kq)
        {
            var ds = new List<BangTinh>();
            var b1 = new BangTinh { Ten = "Tiết diện", TieuDe = "BẢNG TIẾT DIỆN ĐÃ CHỌN VÀ HỆ SỐ SỬ DỤNG – " + kq.TenCongTrinh, Cot = { "Loại", "Cấu kiện", "Vị trí", "Tiết diện (mm)", "Cốt thép", "Hệ số sử dụng", "Chi phối", "Kết luận" }, DoRong = { 8, 28, 40, 18, 40, 10, 50, 12 } };
            foreach (var b in kq.Bang) b1.Them(b.Nhom, b.Ma, b.ViTri, b.TietDien, b.CotThep, Math.Round(b.HeSo, 3), b.ChiPhoi, b.KetLuan);
            b1.GhiChu.Add("Hệ số sử dụng = tác dụng / khả năng lớn nhất trong các điều kiện kiểm tra; ≤ 1 là đạt.");
            b1.GhiChu.Add(TaiLieu.CanhBaoMacDinh);
            ds.Add(b1);

            var b2 = new BangTinh { Ten = "Kiểm tra", TieuDe = "CÁC ĐIỀU KIỆN KIỂM TRA TỪNG CẤU KIỆN", Cot = { "Cấu kiện", "Điều kiện", "Biểu thức", "Tác dụng", "Khả năng / giới hạn", "Đơn vị", "Hệ số", "Kết luận", "Căn cứ" }, DoRong = { 28, 36, 30, 12, 14, 8, 8, 12, 40 } };
            foreach (var c in kq.CauKien.Concat(kq.ChanCot).Concat(kq.Mong.Select(m => m.Tm)))
                foreach (var k in c.KiemTra)
                    b2.Them(c.Ma, k.Ten, k.BieuThuc, Math.Round(k.TacDung, 4), Math.Round(k.KhaNang, 4), k.DonVi, k.NguocChieu ? null : Math.Round(k.HeSo, 3), k.Dat ? "Đạt" : "KHÔNG ĐẠT", k.CanCu);
            ds.Add(b2);

            if (kq.Mong.Count > 0)
            {
                var b3 = new BangTinh { Ten = "Móng", TieuDe = "MÓNG ĐÃ CHỌN", Cot = { "Mã", "Loại", "L (mm, mặt phẳng khung)", "B (mm)", "H (mm)", "Cổ L×B (mm)", "Thép theo L", "Thép theo B", "Số cọc", "ptb / Pmax cọc", "pmax (kPa)", "Lún (mm)", "Hệ số", "Kết luận" }, DoRong = { 8, 10, 14, 10, 10, 14, 14, 14, 8, 14, 10, 10, 8, 12 } };
                foreach (var m in kq.Mong)
                    b3.Them(m.Ma, m.LaCoc ? "Cọc" : "Đơn", m.L * 1000, m.B * 1000, m.H * 1000, $"{m.CoL * 1000:0}×{m.CoB * 1000:0}", $"Ø{m.PhiL:0}a{m.SL:0}", $"Ø{m.PhiB:0}a{m.SB:0}",
                        m.LaCoc ? m.SoCoc : null, m.LaCoc ? Math.Round(m.PCocMax, 1) : Math.Round(m.PTb, 1), m.LaCoc ? null : Math.Round(m.PMax, 1), m.LaCoc ? null : Math.Round(m.Lun * 1000, 1), Math.Round(m.Tm.HeSoMax, 3), m.Tm.KetLuan);
                ds.Add(b3);
            }
            return ds;
        }

        // ───────────────────────────── cập nhật mô hình ─────────────────────────────

        private static void MucNenDat(TaiLieu t, Core.QuyTac.KetQuaNenDat n)
        {
            if (n.LaMau) t.CanhBao("ĐỊA CHẤT THAM KHẢO CỦA KHU VỰC, không phải khảo sát tại công trình. Phải thay bằng báo cáo khảo sát tại công trình trước khi thi công.");
            t.Doan("Nguồn số liệu: " + n.Nguon + ".");
            string O(double? v, string f = "0.##") => v is double x ? Dd.S(x, f) : "–";
            t.Bang(new[] { "Lớp", "Tên, trạng thái", "Đáy lớp (m)", "N", "γ (kN/m³)", "e", "IL", "c (kPa)", "φ (độ)", "E0 (MPa)", "R0 (kPa)" },
                n.CacLop.Select(l => new[] { l.Ma, l.MoTa != "" ? l.MoTa : Core.QuyTac.NenDat.TenLoai(l.Loai), O(l.DayLop / 1000), O(l.N, "0.#"), O(l.Gamma), O(l.HeSoRong, "0.###"), O(l.DoSet), O(l.LucDinh, "0.#"), O(l.GocMaSat, "0.#"), O(l.E0, "0.#"), O(l.R0, "0") }).ToList(),
                "Các lớp đất (độ sâu tính từ miệng hố khoan)", new double[] { 6, 34, 9, 6, 9, 7, 7, 8, 8, 9, 9 });
            t.Doan(n.NenDungCoc ? $"Kết luận: {n.LyDo}. Dùng móng cọc." : $"Kết luận: không có lớp đất yếu trong vùng {Dd.S(Core.QuyTac.NenDat.VungAnhHuong)} m dưới đáy móng. Dùng được móng nông.");
            if (n.R != null && !n.NenDungCoc) { t.Doan($"Sức chịu tải của nền tại đáy móng sâu {Dd.S(n.SauDayMong)} m, theo {n.CanCuR}:"); foreach (var d in n.DienGiai) t.CongThuc(d); }
            if (n.Coc != null && n.NenDungCoc) { t.Doan("Sức chịu tải của cọc theo đất nền (TCVN 10304:2025). Phải nén tĩnh cọc thử để xác nhận."); foreach (var d in n.Coc.DienGiai) t.CongThuc(d); }
            foreach (var c in n.CanhBao) t.Doan("– " + c);
            var dc = (n.NenDungCoc ? n.Coc?.DoiChieu : n.DoiChieu) ?? new List<string>();
            if (dc.Count > 0) { t.Doan("Mức đối chiếu số liệu tra bảng với tiêu chuẩn:"); foreach (var c in dc) t.Doan("– " + c); }
        }

        /// <summary>Ghi tiết diện đã chọn (ketCau.cotBien/cotGiua/cotHoi/keo, ketCau.vanPhong) và móng (ketCau.mong) vào văn bản JSON của mô hình,
        /// giữ nguyên mọi mục khác. Khung thép: không đụng tiết diện cột/kèo (luồng thiết kế thép ghi), chỉ ghi vanPhong (nếu có) và mong.</summary>
        public static string CapNhatJson(string json, KetQuaThietKeBtct kq, KetCauKhaiBao? kc, List<MongKhaiBao> mong, string? ngay = null, string? thuyetMinh = null, List<ChanCotKhaiBao>? chanCot = null)
        {
            var goc = JsonNode.Parse(json, documentOptions: new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true })!.AsObject();
            var k = goc["ketCau"] as JsonObject;
            if (k == null) { k = new JsonObject(); goc["ketCau"] = k; }
            JsonNode? Nut<T>(T o) => JsonSerializer.SerializeToNode(o, JsonTuyChon.MacDinh);
            void TietDien(string ten, TietDienIKhaiBao? td)
            {
                if (td == null) return;
                var o = k[ten] as JsonObject ?? new JsonObject();
                o["b"] = td.B; o["h"] = td.H;
                o.Remove("tw"); o.Remove("tf");
                k[ten] = o;
            }
            if (kc?.TuChon is { } tuChon && (tuChon.ChieuSauMong != null || tuChon.NocGio != null || tuChon.ChanMai != null)) k["tuChon"] = Nut(tuChon); else k.Remove("tuChon");
            // Dầm mái / kèo do người dùng nhập tay trước khi thiết kế: ghi nhớ để bản vẽ kiến trúc vẽ đúng loại kết cấu mái đã chọn.
            var dtkCu = k["daThietKe"] as JsonObject;
            bool keoNguoiDung = dtkCu?["keoNguoiDung"]?.GetValue<bool>() ?? (dtkCu?["btct"]?.GetValue<bool>() != true && k["keo"]?["h"] is JsonNode hk && hk.GetValue<double>() > 0);
            if (kc != null)
            {
                if (kq.KhungBtct)
                {
                    if (kq.TietDien.ContainsKey("CotBien")) TietDien("cotBien", kc.CotBien);
                    if (kq.TietDien.ContainsKey("CotGiua")) TietDien("cotGiua", kc.CotGiua);
                    if (kq.TietDien.ContainsKey("CotHoi")) TietDien("cotHoi", kc.CotHoi);
                    if (kq.TietDien.ContainsKey("Keo")) TietDien("keo", kc.Keo);
                }
                // Xà gồ mái (thép) chọn theo tải gió, hoạt tải cùng lúc với khung.
                if (kq.KhungBtct && kq.CauKien.Any(c => c.Nhom == "Xà gồ mái") && kc.XaGoMai != null) k["xaGoMai"] = Nut(kc.XaGoMai);
                if (kq.SanXuongDay > 0 && kc.SanXuong != null)
                {
                    // Giữ các ô khác (dốc xe…) người dùng đã khai báo.
                    var o = k["sanXuong"] as JsonObject ?? new JsonObject();
                    foreach (var (ten, td) in new[] { ("damChinh", kc.SanXuong.DamChinh), ("damPhu", kc.SanXuong.DamPhu) })
                        if (td != null) o[ten] = new JsonObject { ["b"] = td.B, ["h"] = td.H };
                    o["daySan"] = kq.SanXuongDay;
                    if (kq.ThepSanXuongDuoi != null) o["thepSanDuoi"] = Nut(kq.ThepSanXuongDuoi);
                    if (kq.ThepSanXuongTren != null) o["thepSanTren"] = Nut(kq.ThepSanXuongTren);
                    k["sanXuong"] = o;
                }
                if (kc.VanPhong != null && (kq.TietDien.ContainsKey("CotVanPhong") || kq.TietDien.ContainsKey("DamVanPhong") || kq.SanDay > 0))
                {
                    var o = k["vanPhong"] as JsonObject ?? new JsonObject();
                    if (kq.TietDien.ContainsKey("CotVanPhong")) { o["cotB"] = kc.VanPhong.CotB; o["cotH"] = kc.VanPhong.CotH; }
                    if (kq.TietDien.ContainsKey("DamVanPhong")) { o["damB"] = kc.VanPhong.DamB; o["damH"] = kc.VanPhong.DamH; }
                    if (kq.SanDay > 0) o["sanDay"] = kq.SanDay;
                    k["vanPhong"] = o;
                }
            }
            if (mong.Count > 0)
            {
                // Giữ khai báo móng của người dùng cho loại cột không thiết kế lần này (vd móng băng văn phòng).
                var cu = (k["mong"] as JsonArray)?.Select(n => n?.DeepClone()).Where(n => n != null).ToList() ?? new List<JsonNode?>();
                var lcMoi = new HashSet<string>(mong.Where(m => m.LoaiCot != null).Select(m => m.LoaiCot!.Value.ToString()));
                var arr = new JsonArray();
                foreach (var n in cu)
                    if (n is JsonObject o && o["loaiCot"]?.GetValue<string>() is string lc && lcMoi.Contains(lc) && o["ma"] == null) continue;
                    else arr.Add(n);
                foreach (var m in mong) arr.Add(Nut(m));
                k["mong"] = arr;
            }
            if (chanCot is { Count: > 0 })
            {
                var moi = new HashSet<string>(chanCot.Select(c => c.LoaiCot!.Value.ToString()));
                var arr = new JsonArray();
                foreach (var n in (k["chanCotThep"] as JsonArray)?.Select(n => n?.DeepClone()).ToList() ?? new List<JsonNode?>())
                    if (n?["loaiCot"]?.GetValue<string>() is string lc && !moi.Contains(lc)) arr.Add(n);
                foreach (var c in chanCot) arr.Add(Nut(c));
                k["chanCotThep"] = arr;
            }
            // Cốt thép đã tính (bản vẽ BTCT dùng thay cốt thép sơ bộ) và thép sàn.
            if (kq.CotThep.Count > 0)
            {
                var ct = k["cotThep"] as JsonObject ?? new JsonObject();
                foreach (var kv in kq.CotThep) ct[kv.Key] = Nut(kv.Value);
                k["cotThep"] = ct;
            }
            if (kq.ThepSanDuoi != null && k["vanPhong"] is JsonObject vp)
            {
                vp["thepSanDuoi"] = Nut(kq.ThepSanDuoi);
                if (kq.ThepSanTren != null) vp["thepSanTren"] = Nut(kq.ThepSanTren);
            }
            // Đánh dấu nguồn tính toán: BTCT (khung BTCT hoặc văn phòng) và móng.
            var dtk = k["daThietKe"] as JsonObject ?? new JsonObject();
            if (kq.KhungBtct || kq.CotThep.Count > 0) dtk["btct"] = kq.KhungBtct || kq.CotThep.Count > 0;
            if (keoNguoiDung) dtk["keoNguoiDung"] = true;
            if (mong.Count > 0) dtk["mong"] = true;
            if (!string.IsNullOrEmpty(ngay)) dtk["ngay"] = ngay;
            if (!string.IsNullOrEmpty(thuyetMinh)) dtk["thuyetMinh"] = thuyetMinh;
            k["daThietKe"] = dtk;
            return goc.ToJsonString(JsonTuyChon.MacDinh);
        }
    }
}
