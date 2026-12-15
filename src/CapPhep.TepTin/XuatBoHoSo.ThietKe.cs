using System;
using System.Collections.Generic;
using System.Linq;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using static CapPhep.TepTin.VanBanWord;

namespace CapPhep.TepTin
{
    // Các văn bản thiết kế: Báo cáo NCKT (khung đầy đủ), Báo cáo kết quả thẩm tra (Mẫu 02, Mẫu 11 PL I NĐ 217),
    // Thuyết minh thiết kế bản vẽ thi công (NĐ 217 Điều 23). Bố cục tham khảo mẫu của anh Toản; nội dung theo luật hiện hành.
    public static partial class XuatBoHoSo
    {
        /// <summary>Luật Xây dựng 2025 Điều 26 khoản 5: điểm b – công trình thuộc diện thẩm định thiết kế PCCC;
        /// điểm a – công trình ảnh hưởng lớn đến an toàn, lợi ích cộng đồng (phần mềm lấy dấu hiệu: thẩm định tại cơ quan chuyên môn).</summary>
        public static bool PhaiThamTra(KetQuaPhanLoai kq) => kq.CoCongTrinhThamDinhPccc || kq.ThamDinhTaiCoQuanChuyenMon;

        private static void ThemThietKe(List<VanBanHoSo> ds, KetQuaPhanLoai kq, Func<string, string> ten, bool haiBuoc)
        {
            ds.Add(new VanBanHoSo
            {
                Ma = "ThuyetMinhTKTC", TenTep = ten("Thuyết minh thiết kế bản vẽ thi công"), TenVanBan = "Thuyết minh thiết kế bản vẽ thi công (kiến trúc, kết cấu, điện, điện nhẹ, cấp thoát nước, thông gió, PCCC)",
                CanCu = "NĐ 217/2026/NĐ-CP Điều 23, Điều 24", NopCho = "Nhà thầu thiết kế lập; kèm hồ sơ thẩm tra" + (kq.MienGiayPhepToanDuAn ? "" : ", hồ sơ cấp phép xây dựng"),
            });
            ds.Add(new VanBanHoSo
            {
                Ma = "ThamTraTKTC", TenTep = ten("Báo cáo kết quả thẩm tra thiết kế thi công (Mẫu 11 PL I NĐ 217)"),
                TenVanBan = haiBuoc ? "Báo cáo kết quả thẩm tra thiết kế xây dựng triển khai sau khi dự án được phê duyệt" : "Báo cáo kết quả thẩm tra thiết kế bản vẽ thi công (thiết kế một bước)",
                CanCu = "Mẫu số 11 Phụ lục I NĐ 217/2026/NĐ-CP; Luật Xây dựng 2025 Điều 29 khoản 3" + (PhaiThamTra(kq) ? " (bắt buộc)" : " (khuyến khích)"),
                NopCho = "Nhà thầu thẩm tra lập, gửi chủ đầu tư",
            });
        }

        private sealed partial class BoGhi
        {
            private bool TrongKhu => _hs.KhuVuc == KhuVuc.KhuCongNghiep || _hs.KhuVuc == KhuVuc.CumCongNghiep || _hs.KhuVuc == KhuVuc.KhuCheXuat || _hs.KhuVuc == KhuVuc.KhuCongNgheCao;
            private string TenKhuHoacLoai => _hs.TenKhu != "" ? _hs.TenKhu : PhanLoaiDuAn.TenKhuVuc(_hs.KhuVuc).ToLower(Vi);
            private string TenCongTrinhChung => _kq.CongTrinh.Count == 1 ? "«" + _kq.CongTrinh[0].CongTrinh.Ten + "»" : "«các công trình thuộc dự án»";
            private string NhaThauThamTra => T("TÊN NHÀ THẦU THẨM TRA THIẾT KẾ XÂY DỰNG");
            private static readonly string[] BoMonThietKe = { "Kiến trúc", "Kết cấu", "Cấp điện, điện nhẹ", "Cấp thoát nước", "Thông gió, điều hòa", "Phòng cháy chữa cháy" };

            private string CapNha(KetQuaCongTrinh k) => "«" + k.Cap.Ten().Replace("Cấp", "cấp") + "»";
            private string Hang(KetQuaCongTrinh k) => k.HangChayNo == null ? "–" : "«" + k.HangChayNo + "»" + (k.HangLaGoiY ? " ‹(gợi ý – kỹ sư PCCC xác nhận)›" : "");
            private string KichThuoc(CongTrinh c) => c.ChieuRong > 0 && c.ChieuDai > 0 ? SoCt(c.ChieuRong, " m", "…") + " × " + SoCt(c.ChieuDai, " m", "…") : T("rộng × dài (m)");

            // ------------------------------------------------------------ bảng dùng chung
            private void BangTieuChuan(VanBanWord w, params string[] boMon)
            {
                var dong = new List<string[]> { new[] { "TT", "Số hiệu", "Tên quy chuẩn, tiêu chuẩn" } };
                int i = 1;
                foreach (var ma in boMon)
                {
                    var b = _ch.TieuChuan.Lay(ma);
                    if (b == null) continue;
                    if (boMon.Length > 1) dong.Add(new[] { "", "⟦" + b.Ten + "⟧", "" });
                    foreach (var t in b.Ds) dong.Add(new[] { (i++).ToString(), t.So, t.Ten });
                }
                dong.Add(new[] { (i).ToString(), T("…"), T("Bổ sung quy chuẩn, tiêu chuẩn khác theo công trình") });
                w.Bang(new[] { 600, 3000, 5800 }, dong, 22);
                w.P("⟨Danh mục tham khảo trong tệp cấu hình tieu_chuan_ap_dung.json – người lập hồ sơ kiểm tra hiệu lực tại thời điểm lập; tiêu chuẩn phải được người quyết định đầu tư chấp thuận áp dụng.⟩", co: 22);
            }

            private void BangNhanSu(VanBanWord w, string chucDanhDau, IEnumerable<string> boMon)
            {
                var dong = new List<string[]> { new[] { "TT", "Chức danh", "Họ và tên", "Số chứng chỉ hành nghề", "Ký" } };
                int i = 1;
                dong.Add(new[] { (i++).ToString(), chucDanhDau, T("Họ và tên"), T("Mã số CCHN"), "" });
                foreach (var b in boMon) dong.Add(new[] { (i++).ToString(), "Chủ trì " + b.ToLower(Vi), T("Họ và tên"), T("Mã số CCHN"), "" });
                w.Bang(new[] { 600, 2900, 2500, 2200, 1200 }, dong, 22);
            }

            private IEnumerable<string[]> BangGianPhong()
            {
                yield return new[] { "Công trình", "Gian phòng / khu vực", "Diện tích (m²)", "Tải trọng cháy (MJ/m²)", "Hạng" };
                var pl = new PhanLoaiDuAn(_ch);
                bool co = false;
                foreach (var k in _kq.CongTrinh)
                    foreach (var g in k.CongTrinh.GianPhong)
                    {
                        co = true;
                        string hang;
                        try { hang = pl.HangGianPhong(_hs, k.CongTrinh, g); } catch { hang = g.Hang ?? ""; }
                        yield return new[]
                        {
                            "«" + k.CongTrinh.Ten + "»", "«" + g.Ten + "»", g.DienTich > 0 ? SoCt(g.DienTich, "", "…") : T("…"),
                            g.TaiTrongChay is double q && q > 0 ? "«" + So(q) + "»" : "–", hang != "" ? "«" + hang + "»" : T("…"),
                        };
                    }
                if (!co) yield return new[] { T("Công trình"), T("Nhập gian phòng ở trang Công trình"), T("…"), T("…"), T("…") };
            }

            private IEnumerable<string[]> BangDoiChieu()
            {
                yield return new[] { "TT", "Chỉ tiêu", "Theo hồ sơ thiết kế", "Theo quy chuẩn / quy hoạch", "Đánh giá" };
                int i = 1;
                double dtxd = _kq.CongTrinh.Sum(c => c.CongTrinh.DienTichXayDung);
                yield return new[] { (i++).ToString(), "Mật độ xây dựng", _hs.DienTichDat > 0 && dtxd > 0 ? "«" + So(dtxd / _hs.DienTichDat * 100) + " %»" : T("…"), T("theo quy hoạch chi tiết được duyệt; QCVN 01:2021/BXD"), T("Đạt / Không đạt") };
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    yield return new[] { (i++).ToString(), "Cấp công trình – «" + c.Ten + "»", CapNha(k), "TT 34/2026/TT-BXD", "«Phù hợp»" };
                    yield return new[] { (i++).ToString(), "Số tầng, chiều cao – «" + c.Ten + "»", SoCt(c.SoTang, " tầng", "…") + "; " + SoCt(c.ChieuCao, " m", "…"), T("chiều cao tối đa theo quy hoạch"), T("Đạt / Không đạt") };
                    if (k.HangChayNo != null)
                        yield return new[] { (i++).ToString(), "Hạng nguy hiểm cháy nổ – «" + c.Ten + "»", Hang(k), "QCVN 06:2022/BXD Phụ lục C", T("Đạt / Không đạt") };
                    yield return new[] { (i++).ToString(), "Bậc chịu lửa, cấp nguy hiểm cháy kết cấu – «" + c.Ten + "»", T("bậc …, S…"), "QCVN 06:2022/BXD Bảng 4, H.1–H.5", T("Đạt / Không đạt") };
                    yield return new[] { (i++).ToString(), "Diện tích khoang cháy – «" + c.Ten + "»", SoCt(c.DienTichXayDung, " m²", "…"), T("giới hạn theo QCVN 06 Bảng H.5/H.6"), T("Đạt / Không đạt") };
                }
                yield return new[] { (i++).ToString(), "Khoảng cách phòng cháy giữa các nhà", T("… m"), "QCVN 06:2022/BXD Phụ lục E", T("Đạt / Không đạt") };
                yield return new[] { (i++).ToString(), "Đường giao thông, bãi đỗ xe chữa cháy", T("rộng … m, tải trọng …"), "QCVN 06:2022/BXD mục 6.2", T("Đạt / Không đạt") };
                yield return new[] { (i++).ToString(), "Lối ra thoát nạn, khoảng cách thoát nạn", T("…"), "QCVN 06:2022/BXD mục 3, Phụ lục G", T("Đạt / Không đạt") };
            }

            private void PhanKy(VanBanWord w, string tieuDeKy)
            {
                w.Muc(tieuDeKy);
                w.P("⟨- (Ghi rõ họ và tên, số chứng chỉ hành nghề hoạt động xây dựng của từng cá nhân, các cá nhân ký trực tiếp vào báo cáo)⟩");
                BangNhanSu(w, "Chủ nhiệm thẩm tra", BoMonThietKe);
            }

            private void ThongTinThauKhac(VanBanWord w, int soKhaoSat, string nhanThietKe)
            {
                w.P(soKhaoSat + ". Nhà thầu khảo sát xây dựng: " + T("tên nhà thầu, mã số doanh nghiệp") + ".");
                w.P((soKhaoSat + 1) + ". " + nhanThietKe + ": " + D(_hs.DonViTuVan, "tên nhà thầu, mã số doanh nghiệp") + ".");
            }

            // ------------------------------------------------------------ Mẫu 02 PL I: thẩm tra thiết kế trong BCNCKT
            public void ThamTraTKCS(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                bool batBuoc = XuatBoHoSo.PhaiThamTra(_kq);
                w.DauVanBan(new[] { "⟦" + NhaThauThamTra + "⟧", "________", "Số: ........" }, NgayThang);
                w.TieuDe("BÁO CÁO KẾT QUẢ THẨM TRA THIẾT KẾ XÂY DỰNG");
                w.TieuDe("⟨" + TenCongTrinhChung + "⟩ TRONG BÁO CÁO NGHIÊN CỨU KHẢ THI", 26);
                w.P("⟦⟨" + TenDA + "⟩⟧", VanBanWord.Can.Giua, thutDau: 0);
                w.P("________", VanBanWord.Can.Giua, thutDau: 0);
                w.P("Kính gửi: " + Cdt + ".", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("⟨Mẫu số 02 Phụ lục I NĐ 217/2026/NĐ-CP. " + (batBuoc
                    ? "Công trình thuộc đối tượng BẮT BUỘC thẩm tra theo khoản 5 Điều 26 Luật Xây dựng 2025" + (_kq.CoCongTrinhThamDinhPccc ? " (điểm b: thuộc diện thẩm định thiết kế PCCC)" : " (điểm a)") + "."
                    : "Công trình không thuộc khoản 5 Điều 26 Luật Xây dựng 2025: khuyến khích thẩm tra.") + " Xóa dòng ghi chú này trước khi in.⟩", co: 22);
                w.P("Căn cứ Luật Xây dựng số 135/2025/QH15;");
                w.P("Căn cứ Nghị định số 217/2026/NĐ-CP ngày 19 tháng 6 năm 2026 của Chính phủ quy định chi tiết một số điều của Luật Xây dựng về quản lý hoạt động xây dựng;");
                if (_kq.CoCongTrinhThamDinhPccc) w.P("Căn cứ Nghị định số 105/2025/NĐ-CP của Chính phủ quy định chi tiết một số điều và biện pháp thi hành Luật Phòng cháy, chữa cháy và cứu nạn, cứu hộ;");
                w.P("Căn cứ " + Gcn + ";");
                w.P("Các căn cứ pháp lý khác có liên quan " + T("…") + ";");
                w.P("Thực hiện theo Hợp đồng tư vấn thẩm tra số " + T("số hiệu hợp đồng") + " giữa " + Cdt + " và " + NhaThauThamTra + " về việc thẩm tra thiết kế cơ sở " + TenCongTrinhChung +
                    " trong Báo cáo nghiên cứu khả thi " + TenDA + ". Sau khi xem xét, " + NhaThauThamTra + " báo cáo kết quả thẩm tra như sau:");

                w.Muc("I. THÔNG TIN CHUNG VỀ DỰ ÁN/CÔNG TRÌNH CỦA DỰ ÁN");
                w.P("1. Tên dự án: " + TenDA + ".");
                w.P("2. Nhóm dự án, loại và cấp công trình chính của dự án; thời hạn sử dụng theo thiết kế của công trình chính: " + NhomCap + ".");
                w.P("3. Mã định danh (nếu có): " + T("……") + ".");
                w.P("4. Quy mô đầu tư xây dựng: " + QuyMo);
                if (_kq.CongTrinh.Count > 0) w.Bang(new[] { 500, 1800, 1300, 800, 650, 650, 1000, 1000, 1000 }, BangNha(), 20);
                w.P("Quy mô các công trình thẩm tra: «toàn bộ các công trình nêu trên»" + T(" (hoặc ghi công trình thẩm tra theo giai đoạn/phân kỳ)") + "; thời hạn sử dụng theo thiết kế: " + T("…… năm") + ".");
                w.P("5. Tên cơ quan chuẩn bị dự án: " + Cdt + "; địa chỉ: " + D(_hs.DiaChiTruSo, "địa chỉ trụ sở") + ".");
                w.P("6. Địa điểm xây dựng dự án: " + DiaDiemDat + ".");
                w.P("7. Quy chuẩn kỹ thuật, tiêu chuẩn áp dụng: theo danh mục tại Phụ lục kèm báo cáo này.");
                ThongTinThauKhac(w, 8, "Nhà thầu tư vấn lập Báo cáo nghiên cứu khả thi, thiết kế cơ sở");
                w.P("10. Các thông tin khác (nếu có): " + T("……") + ".");

                w.Muc("II. DANH MỤC HỒ SƠ ĐỀ NGHỊ THẨM TRA");
                w.P("1. Văn bản pháp lý:");
                foreach (var d in VanBanPhapLy()) w.P(d);
                w.P("2. Danh mục hồ sơ đề nghị thẩm tra:");
                w.P("- Thuyết minh Báo cáo nghiên cứu khả thi " + TenDA + ";");
                w.P("- Thuyết minh và bản vẽ thiết kế cơ sở (kiến trúc, kết cấu, hệ thống kỹ thuật, phòng cháy chữa cháy) theo Điều 20 NĐ 217/2026/NĐ-CP;");
                w.P("- Hồ sơ khảo sát xây dựng phục vụ lập dự án: " + T("báo cáo khảo sát địa chất, địa hình") + ".");
                w.P("3. Các tài liệu sử dụng trong thẩm tra (nếu có): quy chuẩn, tiêu chuẩn tại Phụ lục; " + T("…") + ".");

                w.Muc("III. NỘI DUNG HỒ SƠ TRÌNH THẨM TRA");
                w.P("1. Nội dung thiết kế cơ sở trong Báo cáo nghiên cứu khả thi:");
                w.P("- Tổng mặt bằng: diện tích khu đất " + (_hs.DienTichDat > 0 ? "«" + So(_hs.DienTichDat, " m²") + "»" : T("…… m²")) + "; bố trí các hạng mục: " + T("mô tả") + ".");
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    w.P("- " + MoTaNha(k) + ".");
                    w.P("  Kích thước mặt bằng " + KichThuoc(c) + (c.NhipLonNhat > 0 ? "; nhịp lớn nhất " + SoCt(c.NhipLonNhat, " m", "…") : "") +
                        "; giải pháp kết cấu: " + T("móng …, khung …, mái …") + "; giải pháp kiến trúc, vật liệu bao che: " + T("…") + ".");
                }
                w.P("- Hệ thống kỹ thuật (cấp điện, cấp thoát nước, thông gió), phòng cháy chữa cháy: " + T("tóm tắt giải pháp") + ".");
                w.P("2. Các nội dung khác của Báo cáo nghiên cứu khả thi: mục tiêu, quy mô công suất theo " + Gcn + "; tổng mức đầu tư " + Tien(TongMuc) + "; tiến độ " + D(_hs.TienDoThucHien, "tiến độ") + ".");

                w.Muc("IV. NHẬN XÉT VỀ CHẤT LƯỢNG HỒ SƠ ĐỀ NGHỊ THẨM TRA");
                w.P("1. Quy cách và danh mục hồ sơ thực hiện thẩm tra: " + T("nhận xét về quy cách, tính hợp lệ của hồ sơ") + ".");
                w.P("2. Tính đầy đủ các nội dung của thiết kế cơ sở theo khoản 2, 3 Điều 20 NĐ 217/2026/NĐ-CP: " + T("đầy đủ / còn thiếu nội dung …") + ".");
                w.P("3. Kết luận về việc đủ điều kiện để thực hiện thẩm tra: " + T("Hồ sơ đủ điều kiện / chưa đủ điều kiện để thẩm tra") + ".");

                w.Muc("V. KẾT QUẢ THẨM TRA");
                w.P("1. Sự phù hợp của giải pháp thiết kế cơ sở về bảo đảm an toàn xây dựng; việc thực hiện các yêu cầu về phòng, chống cháy, nổ" + (_kq.CoCongTrinhThamDinhPccc ? "" : " (nếu có)") + ":");
                w.Bang(new[] { 500, 2600, 2100, 2400, 1800 }, BangDoiChieu(), 20);
                w.P("Phân loại gian phòng theo nguy hiểm cháy nổ (QCVN 06:2022/BXD Phụ lục C):");
                w.Bang(new[] { 2000, 3000, 1400, 1600, 1400 }, BangGianPhong(), 20);
                foreach (var k in _kq.CongTrinh.Where(k => k.ThuocDienThamDinhPccc))
                    w.P("- «" + k.CongTrinh.Ten + "» thuộc diện thẩm định thiết kế về PCCC" + (k.DienGiaiPccc != "" ? " («" + Sach(k.DienGiaiPccc).TrimEnd('.', ' ') + "»)" : "") + ": " + T("đánh giá giải pháp PCCC đáp ứng QCVN 06:2022/BXD") + ".");
                w.P("2. Sự tuân thủ quy chuẩn kỹ thuật và tiêu chuẩn áp dụng: " + T("đánh giá theo từng bộ môn") + ".");
                w.P("3. Các nội dung khác theo yêu cầu thẩm tra của chủ đầu tư và cơ quan chuyên môn về xây dựng: " + T("……") + ".");
                w.P("4. Yêu cầu hoàn thiện hồ sơ (nếu có): " + T("ghi cụ thể nội dung nhà thầu thiết kế phải chỉnh sửa, hoàn thiện") + ".");

                w.Muc("VI. KẾT LUẬN VÀ KIẾN NGHỊ");
                w.P("1. Kết luận: Hồ sơ thiết kế cơ sở " + TenCongTrinhChung + " trong Báo cáo nghiên cứu khả thi " + TenDA + " " + T("đủ điều kiện / chưa đủ điều kiện") + " để triển khai các bước tiếp theo.");
                w.P("2. Kiến nghị: " + T("……") + ".");
                PhanKy(w, "CHỦ NHIỆM, CHỦ TRÌ THẨM TRA CỦA TỪNG BỘ MÔN THIẾT KẾ");
                w.KyTen(new[] { "⟦⟨Nơi nhận:⟩⟧", "- Như trên;", "- Lưu: ……" },
                    new[] { "⟦NHÀ THẦU THẨM TRA THIẾT KẾ XÂY DỰNG⟧", "⟨(Ký, ghi rõ họ và tên, chức vụ và đóng dấu)⟩" });
                w.Muc("PHỤ LỤC: QUY CHUẨN KỸ THUẬT, TIÊU CHUẨN ÁP DỤNG");
                BangTieuChuan(w, "Chung", "KienTruc", "KetCau", "Dien", "Nuoc", "HVAC", "PCCC");
                w.Luu();
            }

            // ------------------------------------------------------------ Mẫu 11 PL I: thẩm tra thiết kế triển khai sau
            public void ThamTraTKTC(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                w.DauVanBan(new[] { "⟦" + NhaThauThamTra + "⟧", "________", "Số: ........" }, NgayThang);
                w.TieuDe("BÁO CÁO KẾT QUẢ THẨM TRA THIẾT KẾ XÂY DỰNG");
                w.TieuDe("TRIỂN KHAI SAU KHI DỰ ÁN ĐƯỢC PHÊ DUYỆT", 26);
                w.P("⟦⟨" + TenCongTrinhChung + " – " + TenDA + "⟩⟧", VanBanWord.Can.Giua, thutDau: 0);
                w.P("________", VanBanWord.Can.Giua, thutDau: 0);
                w.P("Kính gửi: " + Cdt + ".", VanBanWord.Can.Giua, thutDau: 0, sau: 160);
                w.P("⟨Mẫu số 11 Phụ lục I NĐ 217/2026/NĐ-CP" + (_kq.ChiLapBaoCaoKTKT ? "; dự án lập Báo cáo kinh tế - kỹ thuật (thiết kế một bước): đối chiếu thiết kế bản vẽ thi công với nhiệm vụ thiết kế (mục V.1.b)" : "") +
                    ". " + (XuatBoHoSo.PhaiThamTra(_kq) ? "Bắt buộc thẩm tra theo khoản 3 Điều 29 và khoản 5 Điều 26 Luật Xây dựng 2025." : "Khuyến khích thẩm tra.") + " Xóa dòng ghi chú này trước khi in.⟩", co: 22);
                w.P("Căn cứ Luật Xây dựng số 135/2025/QH15;");
                w.P("Căn cứ Nghị định số 217/2026/NĐ-CP ngày 19 tháng 6 năm 2026 của Chính phủ quy định chi tiết một số điều của Luật Xây dựng về quản lý hoạt động xây dựng;");
                if (_kq.CoCongTrinhThamDinhPccc) w.P("Căn cứ Nghị định số 105/2025/NĐ-CP của Chính phủ quy định chi tiết một số điều và biện pháp thi hành Luật Phòng cháy, chữa cháy và cứu nạn, cứu hộ;");
                w.P("Căn cứ " + Gcn + ";");
                w.P("Các căn cứ pháp lý khác có liên quan " + T("quyết định phê duyệt dự án số …") + ";");
                w.P("Căn cứ Văn bản số " + T("…") + " ngày " + T("…") + " của " + Cdt + " về việc " + T("đề nghị thẩm tra thiết kế xây dựng") + ";");
                w.P("Thực hiện theo Hợp đồng tư vấn thẩm tra số " + T("số hiệu hợp đồng") + " giữa " + Cdt + " và " + NhaThauThamTra + " về việc thẩm tra thiết kế xây dựng và dự toán xây dựng " + TenCongTrinhChung +
                    ". Sau khi xem xét, " + NhaThauThamTra + " báo cáo kết quả thẩm tra như sau:");

                w.Muc("I. THÔNG TIN CHUNG VỀ CÔNG TRÌNH");
                w.P("1. Tên công trình; loại, cấp công trình; thời hạn sử dụng của công trình chính theo thiết kế:");
                foreach (var k in _kq.CongTrinh)
                    w.P("- «" + k.CongTrinh.Ten + "»: «" + TenLoai(k.CongTrinh) + "», " + CapNha(k) + "; thời hạn sử dụng theo thiết kế: " + T("…… năm") + ".");
                if (_kq.CongTrinh.Count == 0) w.P("- " + T("Tên công trình; loại, cấp") + ".");
                w.P("2. Tên dự án: " + TenDA + ".");
                w.P("3. Mã định danh: " + T("……") + ".");
                w.P("4. Chủ đầu tư: " + Cdt + "; mã số doanh nghiệp: " + D(_hs.MaSoDoanhNghiep, "mã số doanh nghiệp") + "; địa chỉ: " + D(_hs.DiaChiTruSo, "địa chỉ trụ sở") + ".");
                w.P("5. Giá trị dự toán xây dựng: " + T("…… đồng") + ".");
                w.P("6. Nguồn vốn: " + NguonVon + ".");
                w.P("7. Địa điểm xây dựng: " + D(_hs.DiaDiem, "địa điểm xây dựng") + ".");
                ThongTinThauKhac(w, 8, "Nhà thầu thiết kế xây dựng");

                w.Muc("II. DANH MỤC HỒ SƠ ĐỀ NGHỊ THẨM TRA");
                w.P("1. Văn bản pháp lý:");
                foreach (var d in VanBanPhapLy()) w.P(d);
                w.P("- " + (_kq.ChiLapBaoCaoKTKT ? "Quyết định phê duyệt Báo cáo kinh tế - kỹ thuật" : "Quyết định phê duyệt dự án (Báo cáo nghiên cứu khả thi)") + ": " + T("số …, ngày …") + ";");
                if (_kq.CoCongTrinhThamDinhPccc) w.P("- Văn bản thẩm định thiết kế về PCCC của cơ quan Công an (nếu đã có ở bước trước): " + T("số …, ngày …") + ";");
                w.P("2. Danh mục hồ sơ đề nghị thẩm tra: thuyết minh thiết kế, thuyết minh tính toán kết cấu, bản vẽ thiết kế (kiến trúc, kết cấu, điện, điện nhẹ, cấp thoát nước, thông gió, PCCC), chỉ dẫn kỹ thuật, quy trình bảo trì, dự toán xây dựng.");
                w.P("3. Các tài liệu sử dụng trong thẩm tra (nếu có): hồ sơ khảo sát xây dựng " + T("…") + ".");

                w.Muc("III. NỘI DUNG CHỦ YẾU THIẾT KẾ XÂY DỰNG");
                w.P("1. Quy chuẩn kỹ thuật, tiêu chuẩn áp dụng:");
                BangTieuChuan(w, "Chung", "KienTruc", "KetCau", "Dien", "DienNhe", "Nuoc", "HVAC", "PCCC");
                w.P("2. Giải pháp thiết kế chủ yếu của công trình:");
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    w.P("- " + MoTaNha(k) + "; kích thước " + KichThuoc(c) + (c.NhipLonNhat > 0 ? ", nhịp lớn nhất " + SoCt(c.NhipLonNhat, " m", "…") : "") + ".");
                    w.P("  Kiến trúc: " + T("…") + "; kết cấu móng: " + T("…") + "; kết cấu thân, mái: " + T("…") + "; hệ thống kỹ thuật: " + T("…") + ".");
                }
                w.P("3. Cơ sở xác định dự toán xây dựng: " + T("định mức, đơn giá, giá vật liệu, văn bản hướng dẫn áp dụng") + ".");

                w.Muc("IV. NHẬN XÉT VỀ CHẤT LƯỢNG HỒ SƠ ĐỀ NGHỊ THẨM TRA");
                w.P("Sau khi nhận được hồ sơ của " + Cdt + ", qua xem xét " + NhaThauThamTra + " báo cáo về chất lượng hồ sơ đề nghị thẩm tra như sau:");
                w.P("1. Quy cách và danh mục hồ sơ thực hiện thẩm tra: " + T("nhận xét") + ".");
                w.P("2. Tính đầy đủ các nội dung thiết kế xây dựng theo Điều 21, 22 và 23 NĐ 217/2026/NĐ-CP: " + T("nhận xét") + ".");
                w.P("3. Kết luận về việc đủ điều kiện để thực hiện thẩm tra: " + T("đủ / chưa đủ điều kiện") + ".");

                w.Muc("V. KẾT QUẢ THẨM TRA THIẾT KẾ XÂY DỰNG");
                w.P("1. Sự phù hợp của thiết kế xây dựng bước sau so với thiết kế xây dựng bước trước:");
                w.P(_kq.ChiLapBaoCaoKTKT ? "b) Thiết kế bản vẽ thi công so với nhiệm vụ thiết kế (thiết kế một bước):" : "a) Thiết kế xây dựng so với thiết kế xây dựng liền trước (thiết kế cơ sở trong Báo cáo nghiên cứu khả thi đã phê duyệt):");
                var dc = new List<string[]> { new[] { "TT", "Hạng mục / nội dung", "Bước trước", "Bước này", "Đánh giá" } };
                int i = 1;
                foreach (var k in _kq.CongTrinh)
                    dc.Add(new[] { (i++).ToString(), "«" + k.CongTrinh.Ten + "»: số tầng, chiều cao, diện tích sàn",
                        SoCt(k.CongTrinh.SoTang, " tầng", "…") + "; " + SoCt(k.CongTrinh.ChieuCao, " m", "…") + "; " + SoCt(k.CongTrinh.TongDienTichSan, " m²", "…"), T("…"), T("Phù hợp / Điều chỉnh") });
                dc.Add(new[] { (i).ToString(), T("Nội dung điều chỉnh khác"), T("…"), T("…"), T("…") });
                w.Bang(new[] { 500, 3000, 2200, 2000, 1700 }, dc, 20);
                w.P("2. Sự tuân thủ các tiêu chuẩn áp dụng, quy chuẩn kỹ thuật; quy định của pháp luật về sử dụng vật liệu xây dựng cho công trình:");
                w.P("- Về sự tuân thủ các tiêu chuẩn áp dụng, quy chuẩn kỹ thuật:");
                w.Bang(new[] { 500, 2600, 2100, 2400, 1800 }, BangDoiChieu(), 20);
                w.P("- Về sử dụng vật liệu cho công trình theo quy định của pháp luật (QCVN 16:2023/BXD): " + T("nhận xét") + ".");
                w.P("3. Đánh giá về an toàn công trình và bảo đảm an toàn của công trình lân cận: " + T("kết quả kiểm tra thuyết minh tính toán kết cấu và kiểm tính độc lập (tải trọng theo TCVN 2737:2023; bê tông cốt thép TCVN 5574:2018; kết cấu thép TCVN 5575:2024)") + ".");
                w.P("4. Sự hợp lý của việc lựa chọn dây chuyền và thiết bị công nghệ (nếu có): " + T("……") + ".");
                w.P("5. Đánh giá giải pháp thiết kế về phòng cháy và chữa cháy theo quy định:");
                Pccc(w);
                w.Bang(new[] { 2000, 3000, 1400, 1600, 1400 }, BangGianPhong(), 20);
                w.P("6. Yêu cầu hoàn thiện hồ sơ (nếu có): " + T("ghi cụ thể nội dung yêu cầu nhà thầu thiết kế chỉnh sửa, hoàn thiện") + ".");

                w.Muc("VI. KẾT LUẬN VÀ KIẾN NGHỊ");
                w.P("Hồ sơ thiết kế xây dựng triển khai sau khi dự án được phê duyệt của " + TenCongTrinhChung + " đề nghị thẩm tra " + T("bảo đảm / chưa bảo đảm") +
                    " tuân thủ quy chuẩn kỹ thuật, tiêu chuẩn áp dụng, an toàn công trình trong quá trình sử dụng, bảo đảm an toàn công trình lân cận (nếu có) và đủ điều kiện để triển khai các bước tiếp theo.");
                w.P("Một số kiến nghị khác (nếu có): " + T("……") + ".");
                PhanKy(w, "CHỦ NHIỆM, CHỦ TRÌ THẨM TRA CỦA TỪNG BỘ MÔN");
                w.KyTen(new[] { "⟦⟨Nơi nhận:⟩⟧", "- Như trên;", "- Lưu: ……" },
                    new[] { "⟦NHÀ THẦU THẨM TRA THIẾT KẾ XÂY DỰNG⟧", "⟨(Ký, ghi rõ họ và tên, chức vụ và đóng dấu)⟩" });
                w.Luu();
            }

            // ------------------------------------------------------------ Thuyết minh thiết kế bản vẽ thi công (NĐ 217 Điều 23)
            public void ThuyetMinhTKTC(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                KhungDau(w, "Thiết kế bản vẽ thi công");
                w.P("⟨Bố cục theo NĐ 217/2026/NĐ-CP Điều 23 (nội dung thiết kế bản vẽ thi công), Điều 22 khoản 2 (thuyết minh tính toán kết cấu), Điều 24 (chỉ dẫn kỹ thuật) và Luật Xây dựng 2025 Điều 65 (bảo trì).⟩", sau: 160);

                w.Muc("PHẦN I. GIỚI THIỆU CHUNG");
                w.Muc("1. Thông tin dự án");
                ChungThongTin(w);
                DiaDiem(w);
                w.Muc("2. Chủ nhiệm đồ án và chủ trì các bộ môn");
                w.P("Đơn vị thiết kế: " + D(_hs.DonViTuVan, "tên nhà thầu thiết kế, mã số doanh nghiệp, mã số chứng chỉ năng lực") + ".");
                BangNhanSu(w, "Chủ nhiệm đồ án", BoMonThietKe);
                w.Muc("3. Căn cứ pháp lý");
                w.P("- Luật Xây dựng số 135/2025/QH15;");
                w.P("- Luật Phòng cháy, chữa cháy và cứu nạn, cứu hộ năm 2024; Nghị định số 105/2025/NĐ-CP;");
                w.P("- Nghị định số 217/2026/NĐ-CP quy định chi tiết một số điều của Luật Xây dựng về quản lý hoạt động xây dựng;");
                w.P("- Thông tư số 34/2026/TT-BXD về phân cấp công trình xây dựng;");
                foreach (var d in VanBanPhapLy()) w.P(d);
                w.P("- " + (_kq.ChiLapBaoCaoKTKT ? "Nhiệm vụ thiết kế được chủ đầu tư phê duyệt" : "Quyết định phê duyệt dự án và thiết kế cơ sở") + ": " + T("số …, ngày …") + ";");
                w.P("- Hồ sơ khảo sát địa chất, địa hình: " + T("đơn vị lập, ngày") + ".");
                w.Muc("4. Quy chuẩn kỹ thuật, tiêu chuẩn áp dụng");
                BangTieuChuan(w, "Chung", "KienTruc", "KetCau", "Dien", "DienNhe", "Nuoc", "HVAC", "PCCC");

                w.Muc("PHẦN II. THIẾT KẾ KIẾN TRÚC");
                w.Muc("1. Tổng mặt bằng");
                double dtxd = _kq.CongTrinh.Sum(c => c.CongTrinh.DienTichXayDung);
                w.P("- Diện tích khu đất: " + (_hs.DienTichDat > 0 ? "«" + So(_hs.DienTichDat, " m²") + "»" : T("…… m²")) + "; tổng diện tích xây dựng: " + (dtxd > 0 ? SoCt(dtxd, " m²", "…") : T("…… m²")) +
                    (_hs.DienTichDat > 0 && dtxd > 0 ? "; mật độ xây dựng «" + So(dtxd / _hs.DienTichDat * 100) + " %»" : "") + ".");
                w.P("- Bố trí các hạng mục, giao thông nội bộ, cổng, cây xanh, sân bãi: " + T("mô tả; tỷ lệ cây xanh … %") + ".");
                w.P("- Cao độ san nền, đấu nối giao thông " + (TrongKhu ? "với đường nội bộ «" + TenKhuHoacLoai + "»" : "") + ": " + T("…") + ".");
                w.Muc("2. Giải pháp kiến trúc từng công trình");
                if (_kq.CongTrinh.Count > 0) w.Bang(new[] { 500, 1800, 1300, 800, 650, 650, 1000, 1000, 1000 }, BangNha(), 20);
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    w.P("⟦- «" + c.Ten + "»⟧ («" + TenLoai(c) + "», " + CapNha(k) + "):");
                    w.P("+ Kích thước mặt bằng " + KichThuoc(c) + "; " + SoCt(c.SoTang, " tầng", "số tầng") + (c.SoTangHam > 0 ? " và «" + c.SoTangHam + "» tầng hầm" : "") +
                        "; chiều cao " + SoCt(c.ChieuCao, " m", "…") + "; diện tích xây dựng " + SoCt(c.DienTichXayDung, " m²", "…") + "; tổng diện tích sàn " + SoCt(c.TongDienTichSan, " m²", "…") + ".");
                    w.P("+ Công năng, dây chuyền sử dụng: " + T("mô tả các khu chức năng") + ".");
                    w.P("+ Mặt đứng, vật liệu hoàn thiện (tường, nền, mái, cửa): " + T("…") + ".");
                }

                w.Muc("PHẦN III. THIẾT KẾ KẾT CẤU");
                w.P("1. Tải trọng, tác động (TCVN 2737:2023): tĩnh tải, hoạt tải sàn " + T("… kN/m²") + ", tải trọng gió vùng " + T("… (QCVN 02:2022/BXD)") + ", động đất " + T("gia tốc nền … (TCVN 9386:2012)") + ", tải cầu trục (nếu có) " + T("…") + ".");
                w.P("2. Vật liệu: bê tông " + T("cấp độ bền B…") + "; cốt thép " + T("CB300-V, CB400-V…") + "; thép hình, thép tấm " + T("…") + "; bu lông " + T("cấp bền …") + ".");
                w.P("3. Giải pháp kết cấu:");
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    w.P("- «" + c.Ten + "»" + (c.NhipLonNhat > 0 ? " (nhịp lớn nhất " + SoCt(c.NhipLonNhat, " m", "…") + ")" : "") + ": móng " + T("…") + "; khung " + T("…") + "; sàn " + T("…") + "; mái " + T("…") + ".");
                }
                w.P("4. Thuyết minh tính toán kết cấu và nền (NĐ 217 Điều 22 khoản 2): sơ đồ tính, phần mềm tính toán, tổ hợp tải trọng, kết quả kiểm tra bền, ổn định, biến dạng: " + T("đính kèm phụ lục tính toán") + ".");

                w.Muc("PHẦN IV. HỆ THỐNG CẤP ĐIỆN, CHIẾU SÁNG, CHỐNG SÉT");
                w.P("1. Phạm vi thiết kế: hệ thống cấp điện từ " + T("trạm biến áp / điểm đấu nối") + " đến các tủ điện, chiếu sáng trong và ngoài nhà, ổ cắm, chống sét, nối đất.");
                w.P("2. Nguồn điện: " + (TrongKhu ? "lưới điện trung thế của «" + TenKhuHoacLoai + "»" : T("lưới điện khu vực")) + ", cấp điện áp " + T("22 kV / 35 kV") + "; trạm biến áp " + T("… kVA") + "; máy phát dự phòng " + T("… kVA (nếu có)") + ".");
                w.P("3. Tính toán phụ tải: công suất tính toán Ptt = Kđt × ΣPđ (kW); công suất biểu kiến Stt = Ptt / cosφ (kVA); dòng điện tính toán Itt = Stt / (√3 × U). Bảng tính phụ tải: " + T("đính kèm") + ".");
                w.P("4. Chọn dây dẫn, thiết bị bảo vệ: theo dòng cho phép và sụt áp; aptomat, RCCB theo TCVN 9206:2012, TCVN 9207:2012, TCVN 9208:2012: " + T("…") + ".");
                w.P("5. Chiếu sáng: độ rọi theo TCVN 7114-1:2008 (khu sản xuất " + T("… lx") + ", văn phòng " + T("… lx") + "); chiếu sáng sự cố, chỉ dẫn thoát nạn theo QCVN 06:2022/BXD.");
                w.P("6. Chống sét, nối đất: chống sét theo TCVN 9385:2012, nối đất an toàn thiết bị theo TCVN 9358:2012; điện trở nối đất yêu cầu " + T("… Ω") + ".");

                w.Muc("PHẦN V. HỆ THỐNG ĐIỆN NHẸ");
                w.P("- Mạng LAN, điện thoại: " + T("điểm đấu nối, tủ rack, số cổng") + ".");
                w.P("- Camera giám sát: " + T("số lượng, vị trí, đầu ghi") + ".");
                w.P("- Âm thanh thông báo, kiểm soát ra vào: " + T("…") + ".");

                w.Muc("PHẦN VI. HỆ THỐNG CẤP THOÁT NƯỚC");
                w.P("1. Cấp nước: nguồn " + (TrongKhu ? "mạng cấp nước của «" + TenKhuHoacLoai + "»" : T("nguồn cấp nước")) + "; nhu cầu dùng nước sinh hoạt Q = q × N (q theo TCVN 4513:1988, N = số lao động " + T("… người") + "); nước sản xuất " + T("… m³/ngđ") + "; bể chứa " + T("… m³") + ".");
                w.P("2. Thoát nước mưa: mái thu về sênô, ống đứng, ra hệ thống thoát nước mưa ngoài nhà rồi đấu nối " + (TrongKhu ? "mạng thoát nước mưa của khu" : T("điểm xả")) + "; tính toán theo TCVN 7957:2023.");
                w.P("3. Thoát nước thải: nước thải sinh hoạt qua bể tự hoại, nước thải sản xuất " + T("xử lý sơ bộ (nếu có)") + " rồi đấu nối " + (TrongKhu ? "trạm xử lý nước thải tập trung của khu" : T("hệ thống xử lý")) + ", đạt " + T("tiêu chuẩn đấu nối của khu / QCVN 40:2011/BTNMT") + ".");

                w.Muc("PHẦN VII. THÔNG GIÓ, ĐIỀU HÒA KHÔNG KHÍ");
                w.P("- Khu sản xuất: " + T("thông gió tự nhiên kết hợp quạt hút mái / làm mát bay hơi; bội số trao đổi khí … lần/h") + " (TCVN 5687:2024).");
                w.P("- Khu văn phòng: " + T("điều hòa không khí, công suất lạnh … kW, cấp gió tươi …") + ".");
                w.P("- Hút khói, tăng áp (nếu có) theo QCVN 06:2022/BXD Phụ lục D: " + T("…") + ".");

                w.Muc("PHẦN VIII. PHÒNG CHÁY VÀ CHỮA CHÁY");
                w.P("1. Phân loại công trình, hạng nguy hiểm cháy nổ:");
                Pccc(w);
                w.P("2. Phân hạng gian phòng (QCVN 06:2022/BXD Phụ lục C; tải trọng cháy tính ở trang Công trình của phần mềm):");
                w.Bang(new[] { 2000, 3000, 1400, 1600, 1400 }, BangGianPhong(), 20);
                w.P("3. Giải pháp thiết kế: bậc chịu lửa " + T("…") + "; cấp nguy hiểm cháy kết cấu " + T("S0/S1…") + "; ngăn cháy, khoang cháy " + T("…") + "; lối ra thoát nạn " + T("số lượng, chiều rộng, khoảng cách") + "; đường cho xe chữa cháy " + T("…") + ".");
                w.P("4. Hệ thống kỹ thuật PCCC: báo cháy tự động (TCVN 5738:2021) " + T("…") + "; chữa cháy vách tường " + T("…") + "; chữa cháy tự động sprinkler (TCVN 7336:2021) " + T("nếu có") + "; bình chữa cháy (TCVN 3890:2023); nước chữa cháy ngoài nhà, bể " + T("… m³") + ", trạm bơm " + T("…") + ".");

                w.Muc("PHẦN IX. CHỈ DẪN KỸ THUẬT VÀ QUY TRÌNH BẢO TRÌ");
                w.P("- Chỉ dẫn kỹ thuật (NĐ 217 Điều 24): " + (_kq.CongTrinh.Any(k => k.Cap <= CapCongTrinh.I) ? "«lập thành tập riêng (công trình cấp I trở lên)»" : T("lập riêng hoặc quy định trong thuyết minh này")) + ".");
                w.P("- Quy trình bảo trì công trình (Luật Xây dựng 2025 Điều 65): " + T("lập thành tập riêng") + ".");

                w.Muc("PHẦN X. DANH MỤC BẢN VẼ");
                var bv = new List<string[]> { new[] { "TT", "Ký hiệu", "Tên bản vẽ", "Tỷ lệ" } };
                int i = 1;
                foreach (var (kh, ten) in new[] { ("KT", "Kiến trúc: tổng mặt bằng, mặt bằng, mặt đứng, mặt cắt, chi tiết"), ("KC", "Kết cấu: móng, khung, sàn, mái, chi tiết liên kết"),
                    ("Đ", "Cấp điện, chiếu sáng, chống sét, nối đất"), ("ĐN", "Điện nhẹ"), ("N", "Cấp thoát nước"), ("TG", "Thông gió, điều hòa"), ("PCCC", "Phòng cháy chữa cháy") })
                    bv.Add(new[] { (i++).ToString(), kh + "-01 … " + kh + "-" + T("nn"), ten, T("1/…") });
                w.Bang(new[] { 600, 2200, 5200, 1400 }, bv, 22);
                w.Luu();
            }

            // ------------------------------------------------------------ Báo cáo nghiên cứu khả thi (khung đầy đủ)
            public void KhungNCKT(string duongDan)
            {
                using var w = new VanBanWord(duongDan);
                KhungDau(w, "Báo cáo nghiên cứu khả thi đầu tư xây dựng");
                w.P("⟨Bố cục theo Luật Xây dựng 2025 Điều 24 khoản 2 và NĐ 217/2026 Điều 29 (dự án đầu tư kinh doanh: các điểm a, b, c, d, đ, e, g, p khoản 1 và yêu cầu của người quyết định đầu tư); thiết kế cơ sở theo NĐ 217 Điều 20.⟩", sau: 160);

                w.Muc("CHƯƠNG 1. THÔNG TIN CHUNG, CĂN CỨ LẬP DỰ ÁN");
                w.Muc("1.1. Thông tin chủ đầu tư và dự án");
                ChungThongTin(w);
                w.P("- Điện thoại: " + D(_hs.SoDienThoai, "số điện thoại") + ".");
                w.P("- Đơn vị tư vấn lập dự án: " + D(_hs.DonViTuVan, "tên đơn vị tư vấn") + ".");
                w.Muc("1.2. Căn cứ lập dự án");
                w.P("- Luật Xây dựng số 135/2025/QH15; Luật Đầu tư; Luật Bảo vệ môi trường; Luật Phòng cháy, chữa cháy và cứu nạn, cứu hộ;");
                w.P("- Nghị định số 217/2026/NĐ-CP; Nghị định số 105/2025/NĐ-CP; Thông tư số 34/2026/TT-BXD;");
                foreach (var d in VanBanPhapLy()) w.P(d);

                w.Muc("CHƯƠNG 2. SỰ CẦN THIẾT, MỤC TIÊU VÀ HÌNH THỨC ĐẦU TƯ ⟨(Đ29 k1 a)⟩");
                w.Muc("2.1. Sự cần thiết đầu tư");
                w.P(T("Phân tích thị trường, nhu cầu sản phẩm, lợi thế địa điểm, sự cần thiết đầu tư") + ".");
                w.Muc("2.2. Mục tiêu, quy mô công suất");
                MucTieu(w);
                w.P("- Quy mô công suất: " + D(_hs.QuyMo.TrimEnd('.', ' '), "quy mô công suất") + ".");
                w.P("- Sự phù hợp với " + Gcn + ": " + T("đánh giá") + ".");
                w.Muc("2.3. Hình thức đầu tư");
                w.P("- «" + PhanLoaiDuAn.TenHinhThuc(_hs.HinhThucDauTu) + "»; «" + (_hs.LoaiCongViec switch { LoaiCongViec.XayMoi => "xây dựng mới", LoaiCongViec.SuaChuaCaiTao => "sửa chữa, cải tạo", LoaiCongViec.SuaChuaBenTrong => "sửa chữa, cải tạo bên trong", LoaiCongViec.DiDoi => "di dời công trình", _ => "xây dựng có thời hạn" }) + "».");

                w.Muc("CHƯƠNG 3. ĐỊA ĐIỂM, ĐIỀU KIỆN TỰ NHIÊN VÀ HẠ TẦNG KỸ THUẬT ⟨(Đ29 k1 b, c)⟩");
                w.Muc("3.1. Vị trí, diện tích sử dụng đất");
                DiaDiem(w);
                w.Muc("3.2. Điều kiện tự nhiên");
                w.P("Địa hình, địa chất, khí hậu, thủy văn: " + T("theo hồ sơ khảo sát và QCVN 02:2022/BXD") + ".");
                w.Muc("3.3. Hạ tầng kỹ thuật khu vực");
                w.P("- Giao thông: " + (TrongKhu ? "đường nội bộ «" + TenKhuHoacLoai + "», " : "") + T("mô tả tuyến đường tiếp giáp, bề rộng") + ".");
                w.P("- Cấp điện: " + (TrongKhu ? "lưới điện của «" + TenKhuHoacLoai + "»" : T("nguồn điện khu vực")) + "; " + T("điểm đấu nối") + ".");
                w.P("- Cấp nước, thoát nước: " + (TrongKhu ? "hệ thống cấp nước, thoát nước mưa, nước thải tập trung của khu" : T("nguồn cấp, điểm xả")) + ".");
                w.P("- Thông tin liên lạc: " + T("…") + ".");

                w.Muc("CHƯƠNG 4. CÔNG NGHỆ SẢN XUẤT VÀ CÁC YẾU TỐ BẢO ĐẢM THỰC HIỆN ⟨(Đ29 k1 c)⟩");
                w.P("4.1. Công nghệ, quy trình sản xuất: " + T("sơ đồ dây chuyền, mô tả các công đoạn") + ".");
                w.P("4.2. Danh mục máy móc, thiết bị chính: " + T("bảng thiết bị, công suất, xuất xứ") + ".");
                w.P("4.3. Nguyên vật liệu, nhiên liệu, năng lượng: " + T("…") + ".");
                w.P("4.4. Tổ chức sản xuất, nhân lực, lao động và đào tạo: số lao động " + T("… người") + "; cơ cấu, chế độ làm việc " + T("… ca/ngày") + "; kế hoạch tuyển dụng, đào tạo " + T("…") + ".");

                w.Muc("CHƯƠNG 5. QUY MÔ XÂY DỰNG VÀ THIẾT KẾ CƠ SỞ ⟨(NĐ 217 Điều 20)⟩");
                w.Muc("5.1. Quy mô, phân cấp công trình ⟨(TT 34/2026/TT-BXD)⟩");
                QuyMoNha(w);
                w.Muc("5.2. Tổng mặt bằng, cây xanh");
                double dtxd = _kq.CongTrinh.Sum(c => c.CongTrinh.DienTichXayDung);
                w.P("- Tổng diện tích xây dựng: " + (dtxd > 0 ? SoCt(dtxd, " m²", "…") : T("…… m²")) + "; giao thông, sân bãi " + T("… m²") + "; cây xanh " + T("… m² (… %)") + ".");
                w.Muc("5.3. Nội dung xây dựng từng hạng mục");
                foreach (var k in _kq.CongTrinh)
                {
                    var c = k.CongTrinh;
                    w.P("⟦- «" + c.Ten + "»⟧: «" + TenLoai(c) + "», " + CapNha(k) + "; kích thước " + KichThuoc(c) + "; " + SoCt(c.SoTang, " tầng", "số tầng") + ", cao " + SoCt(c.ChieuCao, " m", "…") +
                        "; diện tích xây dựng " + SoCt(c.DienTichXayDung, " m²", "…") + ", sàn " + SoCt(c.TongDienTichSan, " m²", "…") + (k.HangChayNo != null ? "; hạng nguy hiểm cháy nổ " + Hang(k) : "") + ".");
                }
                w.P("- Các hạng mục phụ trợ (nhà bảo vệ, nhà để xe, nhà bơm và bể nước PCCC, nhà rác, trạm điện, khu xử lý nước thải…): " + T("liệt kê, nếu chưa nhập ở trang Công trình") + ".");
                w.Muc("5.4. Quy chuẩn kỹ thuật, tiêu chuẩn áp dụng");
                BangTieuChuan(w, "Chung", "KienTruc", "KetCau", "Dien", "Nuoc", "HVAC", "PCCC");
                w.Muc("5.5. Giải pháp kiến trúc");
                w.P(T("Bố cục mặt bằng, hình khối, mặt đứng, vật liệu hoàn thiện; đáp ứng QCVN 01:2021/BXD, QCVN 10:2024/BXD") + ".");
                w.Muc("5.6. Giải pháp kết cấu");
                w.P("- Nhịp lớn nhất " + (_kq.CongTrinh.Count > 0 ? SoCt(_kq.CongTrinh.Max(c => c.CongTrinh.NhipLonNhat), " m", "…") : T("…")) + "; móng " + T("…") + "; khung " + T("…") + "; mái " + T("…") + ".");
                w.Muc("5.7. Giải pháp cấp điện, chiếu sáng, chống sét");
                w.P("- Nguồn điện, trạm biến áp " + T("… kVA") + "; phụ tải tính toán " + T("… kW") + "; chiếu sáng, chống sét, nối đất theo tiêu chuẩn tại mục 5.4.");
                w.Muc("5.8. Giải pháp cấp thoát nước và hạ tầng kỹ thuật");
                w.P("- Cấp nước " + T("… m³/ngđ") + "; thoát nước mưa, nước thải; san nền, đường nội bộ, hàng rào, cổng: " + T("…") + ".");
                w.Muc("5.9. Thông gió, điều hòa không khí");
                w.P(T("Giải pháp thông gió khu sản xuất, điều hòa khu văn phòng (TCVN 5687:2024)") + ".");

                w.Muc("CHƯƠNG 6. PHƯƠNG ÁN PHÂN CHIA DỰ ÁN THÀNH PHẦN, PHÂN KỲ ĐẦU TƯ ⟨(Đ29 k1 d)⟩");
                w.P(T("Không phân chia / nêu phương án phân kỳ") + ".");

                w.Muc("CHƯƠNG 7. MÔI TRƯỜNG, AN TOÀN, PHÒNG CHÁY CHỮA CHÁY ⟨(Luật XD Đ24 k2 d; NĐ 217 Đ29 k1 đ)⟩");
                w.P("7.1. Cơ sở pháp lý: Luật Bảo vệ môi trường 2020 và văn bản hướng dẫn; thủ tục môi trường của dự án: " + T("ĐTM / giấy phép môi trường / đăng ký môi trường") + ".");
                w.P("7.2. Nguồn tác động: giai đoạn thi công (bụi, ồn, nước thải, chất thải xây dựng); giai đoạn vận hành (khí thải, nước thải, chất thải rắn, chất thải nguy hại): " + T("…") + ".");
                w.P("7.3. Biện pháp giảm thiểu: " + T("…") + ".");
                w.P("7.4. An toàn lao động, an toàn trong thi công (QCVN 18:2021/BXD): " + T("…") + ".");
                w.P("7.5. Phòng cháy và chữa cháy:");
                Pccc(w);

                w.Muc("CHƯƠNG 8. PHƯƠNG ÁN BỒI THƯỜNG, HỖ TRỢ, TÁI ĐỊNH CƯ ⟨(Đ29 k1 e)⟩");
                w.P(TrongKhu
                    ? "«Dự án thuê lại đất đã có hạ tầng trong " + TenKhuHoacLoai + ", không phát sinh bồi thường, giải phóng mặt bằng, tái định cư.»"
                    : T("Phương án tổng thể bồi thường, hỗ trợ, tái định cư (nếu có)") + ".");

                w.Muc("CHƯƠNG 9. TIẾN ĐỘ, TỔ CHỨC QUẢN LÝ THỰC HIỆN DỰ ÁN ⟨(Đ29 k1 g; Luật XD Đ24 k2 đ)⟩");
                w.P("- Tiến độ thực hiện dự án: " + D(_hs.TienDoThucHien, "các mốc tiến độ") + ".");
                w.P("- Thời hạn hoạt động của dự án: " + D(_hs.ThoiHanHoatDong, "thời hạn hoạt động") + ".");
                w.P("- Chủ đầu tư: " + Cdt + "; hình thức quản lý dự án: " + T("chủ đầu tư trực tiếp quản lý / thuê tư vấn quản lý dự án") + ".");

                w.Muc("CHƯƠNG 10. TỔNG MỨC ĐẦU TƯ, NGUỒN VỐN ⟨(Luật XD Đ24 k2 c)⟩");
                w.P("10.1. Căn cứ lập tổng mức đầu tư: " + T("quy định về quản lý chi phí đầu tư xây dựng, suất vốn đầu tư, báo giá thiết bị") + ".");
                w.P("10.2. Cơ cấu tổng mức đầu tư:");
                w.Bang(new[] { 600, 5600, 3200 }, new[]
                {
                    new[] { "TT", "Khoản mục chi phí", "Giá trị (đồng)" },
                    new[] { "1", "Chi phí bồi thường, hỗ trợ, tái định cư / tiền thuê đất", _hs.ChiPhiBoiThuongVaTienDat > 0 ? Tien(_hs.ChiPhiBoiThuongVaTienDat) : T("…") },
                    new[] { "2", "Chi phí xây dựng", T("…") },
                    new[] { "3", "Chi phí thiết bị", T("…") },
                    new[] { "4", "Chi phí quản lý dự án", T("…") },
                    new[] { "5", "Chi phí tư vấn đầu tư xây dựng", T("…") },
                    new[] { "6", "Chi phí khác", T("…") },
                    new[] { "7", "Chi phí dự phòng", T("…") },
                    new[] { "", "⟦Tổng mức đầu tư xây dựng⟧", _hs.TongMucDauTuXayDung != null ? Tien(_hs.TongMucDauTuXayDung.Value) : T("…") },
                    new[] { "", "Tổng vốn đầu tư theo GCN (đối chiếu)", Tien(_hs.TongVonDauTu) },
                }, 22);
                w.P("10.3. Nguồn vốn: " + NguonVon + "; " + T("vốn góp, vốn vay, tiến độ huy động") + ".");

                w.Muc("CHƯƠNG 11. HIỆU QUẢ KINH TẾ - XÃ HỘI");
                w.P(T("Doanh thu, lợi nhuận, thời gian hoàn vốn, NPV, IRR; nộp ngân sách; giải quyết việc làm") + ".");

                w.Muc("CHƯƠNG 12. KẾT LUẬN VÀ KIẾN NGHỊ ⟨(Đ29 k1 p)⟩");
                w.P("- Kết luận: dự án " + TenDA + " phù hợp " + Gcn + "; " + T("đánh giá tính khả thi") + ".");
                w.P("- Kiến nghị thẩm định: «" + (_kq.ThamDinhTaiCoQuanChuyenMon ? "thẩm định tại " + CatGon(_kq.CoQuanThamDinh) : "người quyết định đầu tư tự tổ chức thẩm định") + "»" +
                    (XuatBoHoSo.PhaiThamTra(_kq) ? "; «thiết kế cơ sở phải được thẩm tra (Luật Xây dựng 2025 Điều 26 khoản 5)»" : "") + ".");
                w.P(T("Các kiến nghị khác") + ".");
                w.Muc("PHẦN THIẾT KẾ CƠ SỞ (BẢN VẼ)");
                w.P(T("Danh mục bản vẽ: tổng mặt bằng; mặt bằng, mặt đứng, mặt cắt chính; sơ đồ kết cấu; sơ đồ hạ tầng kỹ thuật; sơ đồ PCCC") + ".");
                w.Luu();
            }
        }
    }
}
