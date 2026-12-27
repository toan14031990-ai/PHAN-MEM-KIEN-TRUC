using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.ThuyetMinh;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Lập THUYẾT MINH TÍNH TOÁN kết cấu thép (Word/PDF qua <see cref="TaiLieu"/>) và bảng tiết diện đã chọn (Excel) từ kết quả thiết kế.
    /// Mỗi cấu kiện: đặc trưng tiết diện, chiều dài tính toán, nội lực tổ hợp nguy hiểm, công thức kiểm tra thay số, hệ số sử dụng, kết luận.</summary>
    public static class ThuyetMinhThep
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;
        private static string S(double v, string f = "0.##") => v.ToString(f, Iv).Replace('.', ',');
        private static string Kl(bool dat) => dat ? "Đạt" : "KHÔNG ĐẠT";

        public static string TenNhom(LoaiCauKien l) => l switch
        {
            LoaiCauKien.CotBien => "Cột biên", LoaiCauKien.CotGiua => "Cột giữa", LoaiCauKien.Keo => "Kèo (xà ngang)", LoaiCauKien.DamSan => "Dầm sàn chính", LoaiCauKien.DamPhu => "Dầm sàn phụ", _ => "Cột hồi",
        };

        private static string TenTd(TietDienKc td, TietDienKc? nach) => KiemTraCauKienI.TenTd(td, nach);

        /// <summary>Kết luận chung: mọi nhóm và cấu kiện phụ đạt.</summary>
        /// <summary>Tên cấu kiện thép không đạt kèm điều kiện quyết định.</summary>
        public static IEnumerable<string> KhongDat(KetQuaThietKeThep kq) =>
            kq.Nhom.Where(n => !n.Dat).Select(n => $"{n.Ten} ({n.QuyetDinh}: {S(n.HeSoMax, "0.##")})")
                .Concat((kq.Phu?.TatCa ?? Enumerable.Empty<KetQuaCauKienPhu>()).Where(p => !p.Dat).Select(p => { var m = p.Muc.OrderByDescending(x => x.HeSo).First(); return $"{p.Ten} ({m.Ten}: {S(m.HeSo, "0.##")})"; }));

        public static bool TatCaDat(KetQuaThietKeThep kq) => kq.Nhom.All(n => n.Dat) && (kq.Phu?.TatCa.All(p => p.Dat) ?? true);

        // ───────────────────────────── bảng tổng hợp ─────────────────────────────

        /// <summary>Hàng bảng tiết diện đã chọn: nhóm, sơ bộ, đã chọn, hệ số, điều kiện quyết định, kg/m, khối lượng, kết luận, ghi chú.</summary>
        public static List<string[]> HangTongHop(KetQuaThietKeThep kq)
        {
            var r = new List<string[]>();
            foreach (var n in kq.Nhom)
                r.Add(new[]
                {
                    n.Ten, TenTd(n.SoBo, n.NachSoBo), TenTd(n.TietDien, n.Nach), S(n.HeSoMax, "0.00"), n.QuyetDinh,
                    S(n.TietDien.KgM, "0.0"), S(n.KhoiLuongKg, "0"), Kl(n.Dat), n.GhiChu,
                });
            if (kq.Phu != null)
                foreach (var p in kq.Phu.TatCa)
                {
                    var qd = p.Muc.OrderByDescending(m => m.HeSo).FirstOrDefault();
                    r.Add(new[] { p.Ten, p.SoBo, p.TietDien, S(p.HeSoMax, "0.00"), qd?.Ten ?? "", S(p.KgM, "0.0"), "", Kl(p.Dat), "" });
                }
            return r;
        }

        public static readonly string[] CotTongHop = { "Cấu kiện", "Tiết diện ban đầu", "Tiết diện đã chọn", "Hệ số sử dụng", "Điều kiện quyết định", "kg/m", "Khối lượng (kg)", "Kết luận", "Ghi chú" };

        /// <summary>Bảng Excel: tiết diện đã chọn, kiểm tra chi tiết, biến dạng.</summary>
        public static List<BangTinh> TaoBang(KetQuaThietKeThep kq)
        {
            var ten = kq.CongTrinh.ThongTin.Ten;
            var b1 = new BangTinh { Ten = "TIET-DIEN", TieuDe = $"BẢNG TIẾT DIỆN ĐÃ CHỌN VÀ HỆ SỐ SỬ DỤNG – {ten}" };
            b1.Cot.AddRange(CotTongHop);
            b1.DoRong.AddRange(new double[] { 24, 26, 30, 12, 40, 10, 14, 12, 60 });
            foreach (var h in HangTongHop(kq)) b1.Them(h.Select((x, i) => (object?)(i is 3 or 5 or 6 && double.TryParse(x.Replace(',', '.'), NumberStyles.Float, Iv, out var v) ? v : x)).ToArray());
            b1.GhiChu.Add(TaiLieu.CanhBaoMacDinh);
            b1.GhiChu.Add($"Hệ số sử dụng = max(giá trị/giới hạn) của mọi điều kiện (bền, ổn định tổng thể, ổn định cục bộ, độ mảnh, biến dạng). Chọn tiết diện nhẹ nhất có hệ số ≤ {S(kq.CauHinh.HeSoSuDung.ToiDa)}; hợp lý {S(kq.CauHinh.HeSoSuDung.HopLyTu)}–{S(kq.CauHinh.HeSoSuDung.ToiDa)}.");

            var b2 = new BangTinh { Ten = "KIEM-TRA", TieuDe = "KIỂM TRA CHI TIẾT TỪNG CẤU KIỆN (TCVN 5575)" };
            b2.Cot.AddRange(new[] { "Nhóm", "Khung", "Cấu kiện", "Tiết diện", "Điều kiện", "Loại", "Giá trị", "Giới hạn", "Đơn vị", "Hệ số", "Tổ hợp", "Vị trí", "Kết luận", "Công thức" });
            b2.DoRong.AddRange(new double[] { 14, 8, 10, 26, 36, 18, 10, 10, 7, 8, 10, 22, 10, 120 });
            foreach (var n in kq.Nhom)
                foreach (var c in n.CauKien)
                    foreach (var m in c.Muc)
                        b2.Them(n.Ten, c.CauKien.Khung, c.CauKien.Ma, TenTd(c.TietDien, c.Nach), m.Ten, MucKiemTra.TenNhom(m.Nhom), Math.Round(m.GiaTri, 3), Math.Round(m.GioiHan, 3), m.DonVi, Math.Round(m.HeSo, 3), m.ToHop, m.ViTri, Kl(m.Dat), m.CongThuc);
            if (kq.Phu != null)
                foreach (var p in kq.Phu.TatCa)
                    foreach (var m in p.Muc)
                        b2.Them(p.Ten, "", "", p.TietDien, m.Ten, MucKiemTra.TenNhom(m.Nhom), Math.Round(m.GiaTri, 3), Math.Round(m.GioiHan, 3), m.DonVi, Math.Round(m.HeSo, 3), m.ToHop, m.ViTri, Kl(m.Dat), m.CongThuc);

            var b3 = new BangTinh { Ten = "BIEN-DANG", TieuDe = "BIẾN DẠNG (TTGH II): ĐỘ VÕNG KÈO, CHUYỂN VỊ NGANG ĐỈNH CỘT" };
            b3.Cot.AddRange(new[] { "Khung", "Nội dung", "Vị trí", "Giá trị (mm)", "Chiều dài (mm)", "Giới hạn", "Giới hạn (mm)", "Hệ số", "Tổ hợp", "Kết luận" });
            b3.DoRong.AddRange(new double[] { 8, 30, 16, 12, 14, 10, 12, 8, 10, 10 });
            foreach (var n in kq.Nhom)
                foreach (var d in n.BienDang)
                    b3.Them(d.Khung, d.Ten, d.ViTri, Math.Round(d.GiaTri, 1), Math.Round(d.ChieuDai, 0), $"L/{S(d.MauSo, "0")}", Math.Round(d.GioiHan, 1), Math.Round(d.HeSo, 3), d.ToHop, Kl(d.HeSo <= 1 + 1e-9));
            return new List<BangTinh> { b1, b2, b3 };
        }

        // ───────────────────────────── số liệu kiểm chứng tính tay ─────────────────────────────

        private static object Td(TietDienKc? t) => t == null ? null! : new { h = t.H, b = t.B, tw = t.Tw, tf = t.Tf, A = t.A, Ix = t.Ix, Iy = t.Iy };

        /// <summary>Số liệu để tính tay độc lập (tools/kiem_chung_thep.py): mỗi nhóm lấy cấu kiện quyết định + mọi cấu kiện cùng khung của nó;
        /// dầm cầu trục: số liệu tải bánh xe. Kèm kết quả phần mềm từng điều kiện để so sánh.</summary>
        public static object SoLieuKiemChung(KetQuaThietKeThep kq)
        {
            var c = kq.CauHinh;
            var ds = new List<object>();
            foreach (var n in kq.Nhom)
            {
                // cấu kiện quyết định nhóm + cấu kiện có hệ số bền / ổn định tổng thể lớn nhất (nếu khác)
                var qd = n.CauKien.OrderByDescending(x => x.HeSoMax).First();
                double HsLuc(KetQuaCauKien x) => x.Muc.Where(m => m.Nhom is NhomKiemTra.Ben or NhomKiemTra.OnDinhTongThe).Select(m => m.HeSo).DefaultIfEmpty(0).Max();
                var qd2 = n.CauKien.OrderByDescending(HsLuc).First();
                foreach (var x in qd2 == qd ? new[] { qd } : new[] { qd, qd2 })
                {
                    var ck = x.CauKien;
                    ds.Add(new
                    {
                        nhom = n.Ten, khung = ck.Khung, ma = ck.Ma, loai = ck.Loai.ToString(), tietDien = Td(x.TietDien), nach = Td(x.Nach),
                        chieuDai_m = ck.ChieuDai, lx_m = ck.Lx, canCuLx = ck.CanCuLx, tongIsTrenLs_mm3 = ck.TongIsTrenLs, chanNgam = ck.ChanNgam,
                        diemGiang_m = ck.DiemGiang, lyCanhTren_m = ck.LyCanhTren, lyCanhDuoi_m = ck.LyCanhDuoi, mGioHoi_kNm = ck.MGioHoi,
                        toHop = ck.ToHop,
                        diem = ck.Diem.Select(d => new { s_m = d.S, thamSoVat = d.ThamSoVat, viTri = d.ViTri, noiLuc_N_M_V = d.NoiLuc.Select(v => new[] { Math.Round(v.N, 4), Math.Round(v.M, 4), Math.Round(v.V, 4) }).ToArray() }).ToArray(),
                        ketQua = x.Muc.Select(m => new { ten = m.Ten, giaTri = m.GiaTri, gioiHan = m.GioiHan, heSo = m.HeSo, toHop = m.ToHop, viTri = m.ViTri }).ToArray(),
                        bienDang = n.BienDang.Where(b => b.Khung == ck.Khung).Select(b => new { ten = b.Ten, viTri = b.ViTri, giaTri_mm = b.GiaTri, gioiHan_mm = b.GioiHan, toHop = b.ToHop }).ToArray(),
                    });
                }
            }
            var dct = kq.Phu?.DamCauTruc.Select(d => new
            {
                ten = d.Kq.Ten, tietDien = Td(d.Kq.Td), thamSo = d.Kq.ThamSo,
                ketQua = d.Kq.Muc.Select(m => new { ten = m.Ten, giaTri = m.GiaTri, gioiHan = m.GioiHan, heSo = m.HeSo }).ToArray(),
            }).ToArray();
            return new
            {
                congTrinh = kq.CongTrinh.ThongTin.Ten,
                vatLieu = new { f = c.VatLieu.F.Select(b => new { toiDa = b.ToiDa, day = b.Day }).ToArray(), E = c.VatLieu.E, heSoCat = c.VatLieu.HeSoCat },
                gammaC = new { cot = c.GammaC.Cot, keo = c.GammaC.Keo, damCauTruc = c.GammaC.DamCauTruc },
                doManh = new { cotNhoNhat = c.DoManhGioiHan.CotNhoNhat },
                suonBung = new { khoangCachTheoHw = c.SuonBung.KhoangCachTheoHw, lamDaMax = c.SuonBung.LamDaMax },
                bienDang = new { damCauTrucVong = c.BienDang.DamCauTrucVong },
                cauKien = ds, damCauTruc = dct,
            };
        }

        // ───────────────────────────── thuyết minh ─────────────────────────────

        public static TaiLieu Tao(KetQuaThietKeThep kq, string ngay)
        {
            var c = kq.CauHinh;
            var ct = kq.CongTrinh;
            var t = new TaiLieu
            {
                TieuDe = "THUYẾT MINH TÍNH TOÁN KẾT CẤU THÉP",
                PhuDe = $"{ct.ThongTin.Ten} – khung thép tiền chế – TCVN 5575:2024 – lập ngày {ngay}",
                ChanTrang = $"{ct.ThongTin.Ten} – Thuyết minh tính toán kết cấu thép – công cụ hỗ trợ, kỹ sư có chứng chỉ kiểm tra và ký",
            };

            // 1. Căn cứ, số liệu
            t.Muc(1, "1. Căn cứ tính toán và số liệu");
            t.Doan("Tiêu chuẩn: TCVN 5575:2024 Thiết kế kết cấu thép (hệ công thức theo SP 16.13330 / TCVN 5575:2012); TCVN 2737:2023 Tải trọng và tác động. " +
                   "Nội lực lấy từ bộ giải khung phẳng của phần mềm (ma trận độ cứng, đã đối chiếu PyNite) với tiết diện đang xét; tải trọng và tổ hợp theo bảng tải trọng của phần mềm.");
            t.Doan($"Công trình: {ct.ThongTin.Ten}; nhịp {string.Join(" + ", ct.KhoiNha.Nhip.Select(x => S(x / 1000, "0.##") + " m"))}; dài {S(kq.MoHinh.BuocCot.Sum() / 1000, "0.##")} m; số khung ngang đã giải (khung giống nhau giải một lần): {kq.Khung.Count}.");
            t.Bang(new[] { "Thông số", "Giá trị", "Nguồn / ghi chú" }, new List<string[]>
            {
                new[] { "Thép", $"{c.VatLieu.Mac}: fy = {S(c.VatLieu.Fy)} MPa; f = " + string.Join("; ", c.VatLieu.F.Select(b => $"{S(b.Day)} MPa (t ≤ {S(b.ToiDa)} mm)")) + $"; fv = {S(c.VatLieu.HeSoCat)}f; E = {S(c.VatLieu.E, "0")} MPa", c.VatLieu.Nguon },
                new[] { "Hệ số điều kiện làm việc γc", $"cột {S(c.GammaC.Cot)}; kèo {S(c.GammaC.Keo)}; dầm cầu trục {S(c.GammaC.DamCauTruc)}; xà gồ {S(c.GammaC.XaGo)}; giằng tròn {S(c.GammaC.GiangTron)}; giằng {S(c.GammaC.Giang)}", c.GammaC.Nguon },
                new[] { "Độ mảnh giới hạn", $"cột, kèo [λ] = 180 − 60α (≥ {S(c.DoManhGioiHan.CotNhoNhat)}); giằng nén {S(c.DoManhGioiHan.GiangNen)}; giằng kéo {S(c.DoManhGioiHan.GiangKeo)} ({S(c.DoManhGioiHan.GiangKeoCoCauTruc)} khi có cầu trục)", c.DoManhGioiHan.Nguon },
                new[] { "Biến dạng giới hạn", $"kèo L/{S(c.BienDang.KeoVong)}; dầm cầu trục L/{S(c.BienDang.DamCauTrucVong)}; xà gồ L/{S(c.BienDang.XaGoVong)}; chuyển vị ngang đỉnh cột H/{S(c.BienDang.ChuyenViDinhCotKhongCauTruc)} (không cầu trục), H/{S(c.BienDang.ChuyenViDinhCotCoCauTruc)} (có cầu trục)", c.BienDang.Nguon },
                new[] { "Chiều dài tính toán", "cột khung: μ·H theo độ cứng kèo/cột (khung tự do chuyển vị ngang); ngoài mặt phẳng: khoảng cách điểm giằng dọc; kèo: lx = nhịp, ly cánh trên = bước xà gồ, cánh dưới = bước chống xiên", c.ChieuDaiTinhToan.Nguon },
                new[] { "Sườn bụng, độ mảnh bụng", $"sườn ngang a ≤ {S(c.SuonBung.KhoangCachTheoHw)}hw; λ̄w ≤ {S(c.SuonBung.LamDaMax)}", c.SuonBung.Nguon },
                new[] { "Hệ số sử dụng mục tiêu", $"≤ {S(c.HeSoSuDung.ToiDa)}; hợp lý từ {S(c.HeSoSuDung.HopLyTu)}", c.HeSoSuDung.Nguon },
            }, "Bảng 1 – Số liệu thiết kế (cấu hình thiet_ke_thep.json)", new double[] { 2, 4, 5 });
            t.Doan("Quy ước: N âm là nén (như bộ giải), đơn vị kN, kNm, mm, MPa. Ổn định trong mặt phẳng uốn của cấu kiện nén – uốn dùng hệ số φe tra bảng φe(λ̄, m, Af/Aw) do phần mềm lập " +
                   "bằng phương pháp Ježek (thanh khớp, độ cong nửa sóng sin, thép đàn hồi – dẻo lý tưởng, độ cong ban đầu tương đương hiệu chỉnh để φe(m = 0) = φ đường cong b) – cùng cơ sở lý thuyết với bảng φe của tiêu chuẩn; " +
                   "kỹ sư đối chiếu với bảng φe (mef = η·m) của TCVN 5575 khi duyệt. Tổ hợp nguy hiểm của mỗi tiết diện: Mmax, Mmin, Nmax, Nmin, Vmax, Vmin kèm nội lực tương ứng.");

            // 2. Tổng hợp
            t.Muc(1, "2. Bảng tiết diện đã chọn và hệ số sử dụng");
            var hang = HangTongHop(kq);
            t.Bang(CotTongHop.Take(8).ToArray(), hang.Select(h => h.Take(8).ToArray()).ToList(), "Bảng 2 – Tiết diện đã chọn", new double[] { 3, 3.2, 3.6, 1.6, 4, 1.3, 1.8, 1.6 },
                hang.Select((h, i) => (h, i)).Where(x => x.h[7] != "Đạt").Select(x => x.i));
            foreach (var n in kq.Nhom.Where(n => n.GhiChu != "")) t.Doan($"{n.Ten}: {n.GhiChu}.");
            double tong = kq.Nhom.Sum(n => n.KhoiLuongKg);
            t.Doan($"Khối lượng thép khung chính (cột, kèo, cột hồi – chưa kể bản mã, bulông, sườn): {S(tong / 1000, "0.00")} tấn.");
            t.Doan(TatCaDat(kq) ? "KẾT LUẬN CHUNG: mọi cấu kiện đã kiểm tra ĐẠT các điều kiện bền, ổn định, độ mảnh và biến dạng với tiết diện đã chọn." :
                "KẾT LUẬN CHUNG: CÒN CẤU KIỆN KHÔNG ĐẠT (xem các hàng tô màu) – kỹ sư phải xử lý trước khi phát hành.");

            // 3. Quá trình chọn
            t.Muc(1, "3. Quá trình chọn tiết diện");
            t.Doan($"Thư viện chữ I tổ hợp hàn: h = {string.Join(", ", c.ThuVien.I.H.Select(x => S(x)))} mm; b = {string.Join(", ", c.ThuVien.I.B.Select(x => S(x)))} mm; tw = {string.Join(", ", c.ThuVien.I.Tw.Select(x => S(x)))} mm; tf = {string.Join(", ", c.ThuVien.I.Tf.Select(x => S(x)))} mm " +
                   $"(ràng buộc b/h {S(c.ThuVien.I.BTrenHMin)}–{S(c.ThuVien.I.BTrenHMax)}, b/tf ≤ {S(c.ThuVien.I.BTrenTfMax)}, tf ≥ tw, λ̄w ≤ {S(c.SuonBung.LamDaMax)}); nách kèo h_nách/h_kèo = {string.Join(", ", c.ThuVien.I.NachTrenKeo.Select(x => S(x)))}. " +
                   "Ứng viên xếp theo khối lượng tăng dần, lấy ứng viên đầu tiên có hệ số sử dụng ≤ giới hạn. Đổi tiết diện làm đổi độ cứng nên giải lại khung và chọn lại tới khi không đổi (sau 3 vòng chỉ cho phép tăng để tránh dao động).");
            if (ThepHinhH.Dung(kq.CongTrinh.KhoiNha))
                t.Doan($"Cột dùng thép hình H cán nóng (JIS G 3192, TCVN 7571-16), chọn trong các cỡ: {string.Join(", ", ThepHinhH.Bang.Select(x => x.Ten))}. A, Ix, Iy có kể góc lượn bụng – cánh. " +
                       "Hệ số φy, φb vẫn lấy theo công thức của tiết diện tổ hợp hàn (thiên về an toàn).");
            if (kq.Nhom.FirstOrDefault(n => n.Loai == LoaiCauKien.CotBien)?.Nach is { } chan)
                t.Doan((kq.MoHinh?.KetCau.ChiVatTangTren == true
                        ? $"Cột biên chỉ vát ở tầng trên cùng, chữ I hàn: các tầng dưới giữ nguyên tiết diện đầu cột; từ mặt sàn trên cùng cánh ngoài thẳng đứng, chiều cao tiết diện tăng đều từ h = {S(chan.H)} mm tới dưới nách kèo rồi giữ nguyên. Hai đoạn nối bằng bản giật cấp trên mặt sàn, có sườn đặt dưới cánh trong của đoạn vát; bản và sườn chọn theo cấu tạo, kỹ sư kiểm tra. Chiều cao chân đoạn vát thử"
                        : $"Cột biên vát, chữ I hàn: cánh ngoài thẳng đứng, chiều cao tiết diện tăng đều từ chân (h = {S(chan.H)} mm) tới dưới nách kèo rồi giữ nguyên. Chiều cao chân cột thử") +
                       $" theo tỷ lệ {string.Join(", ", c.ThuVien.I.ChanTrenDauCot.Select(x => S(x)))} của đầu cột. " +
                       "Khung giải với cột chia đoạn theo tiết diện thay đổi, tim cột lệch theo tiết diện. Độ mảnh trong mặt phẳng lấy theo tiết diện giữa chân và đầu cột; bền, ổn định tổng thể và ổn định cục bộ kiểm tra tại từng điểm với tiết diện của điểm đó.");
            foreach (var s in kq.NhatKy) t.CongThuc(s);
            t.Doan(kq.HoiTu ? $"Hội tụ sau {kq.SoVongLap} vòng. Kết quả kiểm tra dưới đây dùng nội lực giải lại với tiết diện cuối." : $"Chưa hội tụ sau {kq.SoVongLap} vòng – kết quả kiểm tra vẫn đúng cho tiết diện cuối với nội lực đã giải lại.");
            foreach (var tb in kq.ThongBao) t.CanhBao(tb.ToString());

            // 4. Từng nhóm cấu kiện
            int so = 4;
            foreach (var n in kq.Nhom)
            {
                t.NgatTrang();
                t.Muc(1, $"{so}. {n.Ten}: {TenTd(n.TietDien, n.Nach)}");
                DacTrung(t, n.TietDien, n.Nach, kq.CauHinh);
                t.Bang(new[] { "Khung", "Cấu kiện", "Hệ số sử dụng", "Điều kiện quyết định", "Tổ hợp", "Kết luận" },
                    n.CauKien.Select(x => new[] { x.CauKien.Khung, x.CauKien.Ma, S(x.HeSoMax, "0.000"), x.QuyetDinh?.Ten ?? "", x.QuyetDinh?.ToHop ?? "", Kl(x.Dat) }).ToList(),
                    $"Bảng {so}.1 – Tóm tắt kiểm tra các cấu kiện nhóm {n.Ten.ToLowerInvariant()}", new double[] { 1.3, 1.6, 1.6, 4.5, 1.6, 1.4 },
                    n.CauKien.Select((x, i) => (x, i)).Where(z => !z.x.Dat).Select(z => z.i));
                int k = 1;
                foreach (var x in n.CauKien)
                {
                    k++;
                    t.Muc(2, $"{so}.{k}. Khung {x.CauKien.Khung} – {x.CauKien.Ma}");
                    CauKien(t, x, $"{so}.{k}");
                }
                if (n.BienDang.Count > 0)
                {
                    k++;
                    t.Muc(2, $"{so}.{k}. Biến dạng (tải tiêu chuẩn, TTGH II)");
                    t.Doan("Biến dạng lấy từ bộ giải với tiết diện đã chọn; độ võng kèo là độ võng tương đối so với đường nối hai đầu kèo, chuyển vị ngang đỉnh cột so với chân cột.");
                    t.Bang(new[] { "Khung", "Nội dung", "Vị trí", "Giá trị (mm)", "Giới hạn", "Hệ số", "Tổ hợp", "Kết luận" },
                        n.BienDang.Select(d => new[] { d.Khung, d.Ten, d.ViTri, S(d.GiaTri, "0.0"), $"{(d.Nhom is LoaiCauKien.Keo or LoaiCauKien.DamSan or LoaiCauKien.DamPhu ? "L" : "H")}/{S(d.MauSo, "0")} = {S(d.GioiHan, "0.0")}", S(d.HeSo, "0.000"), d.ToHop, Kl(d.HeSo <= 1 + 1e-9) }).ToList(),
                        null, new double[] { 1.2, 3.2, 1.8, 1.5, 2.2, 1.2, 1.5, 1.3 });
                }
                so++;
            }

            // Cấu kiện phụ
            if (kq.Phu != null && kq.Phu.TatCa.Any())
            {
                t.NgatTrang();
                t.Muc(1, $"{so}. Xà gồ, dầm cầu trục, hệ giằng, nóc gió");
                int k = 0;
                foreach (var p in kq.Phu.TatCa)
                {
                    k++;
                    t.Muc(2, $"{so}.{k}. {p.Ten}: {p.TietDien}");
                    t.Doan(p.SoBo == "" || p.SoBo == p.TietDien ? $"Tiết diện: {p.TietDien}." : $"Tiết diện ban đầu (mô hình): {p.SoBo}; tiết diện đã chọn: {p.TietDien}.");
                    foreach (var sl in p.SoLieu) t.Doan(sl);
                    KiemTraBang(t, p.Muc);
                    if (p.GhiChu != "") t.CanhBao(p.GhiChu);
                    t.Doan($"Kết luận: hệ số sử dụng lớn nhất {S(p.HeSoMax, "0.000")} – {Kl(p.Dat)}.");
                }
                so++;
            }

            // Kết luận
            t.Muc(1, $"{so}. Kết luận và giới hạn phạm vi");
            t.Doan(TatCaDat(kq) ? "Các cấu kiện thép đã kiểm tra đạt yêu cầu với tiết diện đã chọn (Bảng 2). Tiết diện đã được cập nhật vào mô hình (ketCau.cotBien, cotGiua, cotHoi, keo, nach, xaGoMai, giangMai, giangCot, damCauTruc)."
                : $"KHÔNG ĐẠT: {string.Join("; ", KhongDat(kq))}. Xem Bảng 2 và các mục chi tiết.");
            t.Doan("Chưa tính trong thuyết minh này: liên kết (bulông, mối hàn, bản mã đầu kèo, chân cột – thuộc mốc sau; riêng liên kết của nóc gió đã tính), mỏi dầm cầu trục, tiết diện hữu hiệu của xà gồ thành mỏng, phân tích bậc hai P-Δ, " +
                   "giằng tính theo sơ đồ gần đúng (không giải hệ không gian), động đất. Kỹ sư bổ sung theo yêu cầu dự án.");
            t.CanhBao(TaiLieu.CanhBaoMacDinh);
            return t;
        }

        private static void DacTrung(TaiLieu t, TietDienKc td, TietDienKc? nach, CauHinhThietKeThep c)
        {
            var ds = new List<TietDienKc> { td };
            if (nach != null) ds.Add(nach);
            t.Bang(new[] { "Tiết diện", "h×b×tw×tf (mm)", "A (mm²)", "Ix (mm⁴)", "Wx (mm³)", "Iy (mm⁴)", "ix (mm)", "iy (mm)", "Af/Aw", "f (MPa)", "kg/m" },
                ds.Select((x, i) => new[]
                {
                    i == 0 ? (nach != null && nach.H < td.H ? "Đầu cột" : "Thân") : x.H < td.H ? "Chân cột (vát)" : "Nách (đầu vát)", $"{S(x.H)}×{S(x.B)}×{S(x.Tw)}×{S(x.Tf)}", S(x.A, "0"), x.Ix.ToString("0.###E+0", Iv).Replace('.', ','), x.Wx.ToString("0.###E+0", Iv).Replace('.', ','),
                    x.Iy.ToString("0.###E+0", Iv).Replace('.', ','), S(Math.Sqrt(x.Ix / x.A), "0.0"), S(Math.Sqrt(x.Iy / x.A), "0.0"), S(TieuChuanThep.TySoCanhBung(x), "0.00"),
                    S(c.VatLieu.FTheoDay(Math.Max(x.Tf, x.Tw))), S(x.KgM, "0.0"),
                }).ToList(), "Đặc trưng tiết diện", new double[] { 2, 2.6, 1.3, 1.6, 1.6, 1.6, 1.1, 1.1, 1.1, 1.1, 1.1 });
        }

        private static void CauKien(TaiLieu t, KetQuaCauKien x, string so)
        {
            var ck = x.CauKien;
            t.Doan($"Tiết diện {TenTd(x.TietDien, x.Nach)}; chiều dài hình học {S(ck.ChieuDai, "0.###")} m.");
            if (ck.Loai is LoaiCauKien.DamSan or LoaiCauKien.DamPhu)
                t.Doan($"Chiều dài tính toán: nhịp {S(ck.Lx, "0.###")} m ({ck.CanCuLx}); cánh trên được bản sàn giằng liên tục, ổn định tổng thể kiểm tra với ly = {S(ck.LyCanhTren, "0.###")} m (cánh trên) / {S(ck.LyCanhDuoi, "0.###")} m (cánh dưới, giằng tại dầm phụ).");
            else if (ck.Loai == LoaiCauKien.Keo)
                t.Doan($"Chiều dài tính toán: trong mặt phẳng lx = {S(ck.Lx, "0.###")} m ({ck.CanCuLx}); ngoài mặt phẳng cánh trên ly = {S(ck.LyCanhTren, "0.###")} m (bước xà gồ), cánh dưới ly = {S(ck.LyCanhDuoi, "0.###")} m (bước thanh chống xiên).");
            else
                t.Doan($"Chiều dài tính toán: trong mặt phẳng lx = {S(ck.Lx, "0.###")} m ({ck.CanCuLx}); ngoài mặt phẳng: điểm giằng tại z = {string.Join("; ", ck.DiemGiang.Prepend(0).Append(ck.ChieuDai).Distinct().OrderBy(z => z).Select(z => S(z, "0.##")))} m.");
            if (ck.DienGiaiGioHoi != "") t.Doan(ck.DienGiaiGioHoi);

            // nội lực các tổ hợp quyết định
            var cap = new List<(DiemCauKien D, int K)>();
            foreach (var m in x.Muc.Where(m => m.ToHop != ""))
            {
                int k = ck.ToHop.IndexOf(m.ToHop);
                if (k < 0) continue;
                var d = ck.Diem.FirstOrDefault(p => p.ViTri == m.ViTri) ?? ck.Diem.OrderByDescending(p => Math.Abs(p.NoiLuc[k].M)).First();
                if (!cap.Any(c => c.D == d && c.K == k)) cap.Add((d, k));
            }
            // thêm bao M, N tại hai đầu và giữa
            foreach (var d in new[] { ck.Diem.First(), ck.Diem[ck.Diem.Count / 2], ck.Diem.Last() })
            {
                int kM = Enumerable.Range(0, ck.ToHop.Count).OrderByDescending(k => Math.Abs(d.NoiLuc[k].M)).First();
                if (!cap.Any(c => c.D == d && c.K == kM)) cap.Add((d, kM));
            }
            t.Bang(new[] { "Vị trí", "Tổ hợp", "N (kN)", "M (kNm)", "V (kN)" },
                cap.OrderBy(c => c.D.S).Select(c => new[] { c.D.ViTri, ck.ToHop[c.K], S(c.D.NoiLuc[c.K].N, "0.0"), S(c.D.NoiLuc[c.K].M, "0.0"), S(c.D.NoiLuc[c.K].V, "0.0") }).ToList(),
                $"Nội lực tính toán (tổ hợp quyết định các điều kiện và bao M tại hai đầu, giữa) – {ck.ToHop.Count} tổ hợp nguy hiểm đã xét", new double[] { 3, 2, 1.5, 1.5, 1.5 });
            KiemTraBang(t, x.Muc);
            var qd = x.QuyetDinh;
            t.Doan($"Kết luận: hệ số sử dụng lớn nhất {S(x.HeSoMax, "0.000")} ({qd?.Ten}) – {Kl(x.Dat)}.");
        }

        /// <summary>Mỗi điều kiện: công thức thay số + bảng hệ số.</summary>
        private static void KiemTraBang(TaiLieu t, List<MucKiemTra> muc)
        {
            foreach (var g in muc.GroupBy(m => m.Nhom))
            {
                t.Doan($"{MucKiemTra.TenNhom(g.Key)}:");
                // mỗi tên điều kiện giữ dòng nguy hiểm nhất
                foreach (var m in g.GroupBy(m => m.Ten).Select(x => x.OrderByDescending(y => y.HeSo).First()))
                    t.CongThuc($"• {m.Ten}{(m.ToHop != "" ? $" [{m.ToHop}{(m.ViTri != "" ? ", " + m.ViTri : "")}]" : "")}: {m.CongThuc} → hệ số {S(m.HeSo, "0.000")} – {Kl(m.Dat)}");
            }
        }
    }
}
