using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;

namespace CapPhep.Core.QuyTac
{
    /// <summary>
    /// Bộ phân loại chính: từ hồ sơ (Giấy chứng nhận đăng ký đầu tư + số liệu công trình) ra hạng nguy hiểm cháy nổ, cấp công trình,
    /// nhóm dự án, loại báo cáo (BC KTKT / BCNCKT), thẩm định tại cơ quan chuyên môn hay cấp giấy phép xây dựng, thẩm định PCCC và danh mục hồ sơ.
    /// </summary>
    public sealed class PhanLoaiDuAn
    {
        private readonly CauHinhCapPhep _ch;
        private readonly XacDinhCapCongTrinh _cap;
        private readonly XacDinhHangChayNo _hang;
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public PhanLoaiDuAn(CauHinhCapPhep? ch = null)
        {
            _ch = ch ?? CauHinhCapPhep.MacDinh();
            _cap = new XacDinhCapCongTrinh(_ch);
            _hang = new XacDinhHangChayNo(_ch);
        }

        public KetQuaPhanLoai PhanLoai(HoSoDuAn hs)
        {
            var kq = new KetQuaPhanLoai { HoSo = hs };
            var nganh = TimNganhChinh(hs);
            kq.Nganh = nganh?.Ten;
            kq.MaPhuLucIIIDuAn = nganh?.PhuLucIII;

            if (hs.CongTrinh.Count == 0)
                kq.CanhBao.Add("Chưa nhập công trình nào: chưa xác định được cấp công trình, hạng nguy hiểm cháy nổ, diện thẩm định PCCC. Kết quả bên dưới chỉ dựa trên Giấy chứng nhận.");

            // 1. Từng công trình: cấp, hạng cháy nổ, Phụ lục IV.
            foreach (var ct in hs.CongTrinh)
            {
                var k = new KetQuaCongTrinh { CongTrinh = ct };
                (k.Cap, k.DienGiaiCap) = _cap.Tinh(ct);
                XepHangChayNo(ct, k, nganh);
                XetPhuLucIV(hs, ct, k, nganh);
                kq.CongTrinh.Add(k);
            }
            if (kq.CongTrinh.Count > 0)
            {
                kq.CapCaoNhat = kq.CongTrinh.Select(c => c.Cap).Aggregate((a, b) => a.CaoHon(b));
                var chinh = kq.CongTrinh.Where(c => c.CongTrinh.LaCongTrinhChinh).ToList();
                if (chinh.Count == 0) chinh = kq.CongTrinh.Where(c => c.CongTrinh.Loai == "NhaSanXuat").ToList();
                if (chinh.Count == 0) chinh = kq.CongTrinh;
                kq.CapCongTrinhChinh = chinh.Select(c => c.Cap).Aggregate((a, b) => a.CaoHon(b));
            }

            NhomThongTin(kq, nganh);
            XetNhomDuAn(kq, nganh);
            XetLoaiBaoCao(kq);
            XetThamDinh(kq);
            XetGiayPhep(kq);
            XetPccc(kq);
            XetMatDo(kq);
            LapDanhMucHoSo(kq);
            return kq;
        }

        // ---------------------------------------------------------------- ngành
        private NganhCauHinh? TimNganhChinh(HoSoDuAn hs)
        {
            if (!string.IsNullOrWhiteSpace(hs.MaNganhChinh)) return _ch.TimNganh(hs.MaNganhChinh);
            var ds = hs.MucTieu.Select(m => _ch.TimNganh(m.MaVSIC)).Where(n => n != null).ToList();
            return ds.FirstOrDefault(n => n!.PhuLucIII != null && n.PhuLucIII.StartsWith("II.", StringComparison.Ordinal) && n.PhuLucIII != "II.8")
                ?? ds.FirstOrDefault();
        }

        // ---------------------------------------------------------------- hạng cháy nổ
        /// <summary>Hạng cháy nổ của một nhà tính ngay (không cần phân loại cả dự án): theo hạng nhập tay, gian phòng, hoặc gợi ý theo ngành VSIC.</summary>
        public (string? Hang, bool LaGoiY, string DienGiai) HangChayNoCongTrinh(HoSoDuAn hs, CongTrinh ct)
        {
            var k = new KetQuaCongTrinh { CongTrinh = ct };
            XepHangChayNo(ct, k, TimNganhChinh(hs));
            return (k.HangChayNo, k.HangLaGoiY, k.DienGiaiHang);
        }

        /// <summary>Hạng của một gian phòng (A, B, C1…C4, D, E, KPH) như khi tính hạng nhà.</summary>
        public string HangGianPhong(HoSoDuAn hs, CongTrinh ct, GianPhong g)
        {
            var (goiY, _) = GoiYHang(ct, TimNganhChinh(hs));
            return _hang.HangGianPhong(g, goiY);
        }

        /// <summary>Gian phòng gợi ý cho nhà sản xuất/kho: khu chính lấy toàn bộ diện tích sàn với hạng gợi ý theo ngành; các khu thường gặp của ngành để diện tích 0 cho người dùng nhập.</summary>
        public List<(GianPhong Phong, string GhiChu)> GianPhongGoiY(HoSoDuAn hs, CongTrinh ct)
        {
            var nganh = TimNganhChinh(hs);
            var (goiY, lyDo) = GoiYHang(ct, nganh);
            var ds = new List<(GianPhong, string)>();
            bool kho = ct.Loai == "NhaKho";
            ds.Add((new GianPhong
            {
                Ten = kho ? "Khu chứa hàng" : "Khu sản xuất chính" + (nganh != null ? " – " + nganh.Ten : ""),
                DienTich = ct.TongDienTichSan, Hang = goiY,
            }, (lyDo != "" ? lyDo : "Hạng gợi ý") + ". Diện tích tạm lấy bằng tổng diện tích sàn – trừ đi diện tích các khu khác."));
            if (!kho && nganh?.GianPhongMau != null)
                foreach (var m in nganh.GianPhongMau) ds.Add((new GianPhong { Ten = m.Ten, Hang = m.Hang }, m.GhiChu));
            if (!kho)
                ds.Add((new GianPhong { Ten = "Kho nguyên liệu, bao bì, thành phẩm trong xưởng (nếu có)", Hang = "C" },
                    "QCVN 06 C.3.2.3: kho hàng hỗn hợp, kho chứa vật liệu cháy – nhập tải trọng cháy để ra C1–C4"));
            return ds;
        }

        private (string? goiY, string lyDo) GoiYHang(CongTrinh ct, NganhCauHinh? nganh)
        {
            if (ct.Loai == "NhaKho") return ("C", "kho hàng hỗn hợp, kho chứa vật liệu cháy (QCVN 06 mục C.3.2.3)");
            return (nganh?.HangGoiY, nganh?.LyDoHang != null ? $"ngành {nganh.Ten}: {nganh.LyDoHang} (QCVN 06 Phụ lục C)" : "");
        }

        private void XepHangChayNo(CongTrinh ct, KetQuaCongTrinh k, NganhCauHinh? nganh)
        {
            var loai = _ch.Loai(ct.Loai);
            if (!loai.PhanHangChayNo && string.IsNullOrWhiteSpace(ct.HangChayNo))
            {
                k.HangChayNo = null;
                k.DienGiaiHang = $"Nhà {loai.NhomF ?? ""} không phải sản xuất, kho: không phân hạng nguy hiểm cháy nổ (QCVN 06 mục 2.5.6.2.2).";
                return;
            }
            var (goiY, lyDoGoiY) = GoiYHang(ct, nganh);
            if (!string.IsNullOrWhiteSpace(ct.HangChayNo))
            {
                k.HangChayNo = ChuanHang(ct.HangChayNo!);
                k.DienGiaiHang = "Theo số liệu người dùng nhập.";
            }
            else if (ct.GianPhong.Count > 0)
            {
                (k.HangChayNo, k.DienGiaiHang) = _hang.HangNha(ct.GianPhong, goiY);
                k.HangLaGoiY = ct.GianPhong.Any(g => string.IsNullOrWhiteSpace(g.Hang) && g.TaiTrongChay == null);
            }
            else if (goiY != null)
            {
                k.HangChayNo = ChuanHang(goiY);
                k.HangLaGoiY = true;
                k.DienGiaiHang = $"GỢI Ý theo {lyDoGoiY}. Cần nhập gian phòng hoặc xác nhận hạng.";
            }
            else
            {
                k.HangChayNo = "C";
                k.HangLaGoiY = true;
                k.DienGiaiHang = "Chưa có số liệu: tạm lấy hạng C để xét diện thẩm định PCCC. Cần xác nhận.";
            }
        }

        private static string ChuanHang(string h)
        {
            h = h.Trim().ToUpperInvariant();
            return h.StartsWith("C", StringComparison.Ordinal) ? "C" : h;
        }

        // ---------------------------------------------------------------- Phụ lục IV NĐ 217
        private void XetPhuLucIV(HoSoDuAn hs, CongTrinh ct, KetQuaCongTrinh k, NganhCauHinh? nganh)
        {
            var loai = _ch.Loai(ct.Loai);
            string? ma = loai.PhuLucIV == "THEO_NGANH" ? nganh?.PhuLucIV : loai.PhuLucIV;
            if (ma == null) return;
            var muc = _ch.QuyTac.PhuLucIV.Muc.FirstOrDefault(m => m.Ma == ma);
            if (muc == null) return;
            if (hs.LoaiCongViec == LoaiCongViec.SuaChuaBenTrong) return; // không thay đổi quy mô, công năng, kết cấu chịu lực
            k.MucPhuLucIV = $"{muc.Ma} {muc.Ten} – {muc.CapToiThieu.Replace("II", "cấp II")} trở lên";
            k.ThuocPhuLucIV = k.Cap.TuCap(XacDinhCapCongTrinh.DocCap(muc.CapToiThieu));
        }

        // ---------------------------------------------------------------- Thông tin chung
        private void NhomThongTin(KetQuaPhanLoai kq, NganhCauHinh? nganh)
        {
            var hs = kq.HoSo;
            var n = kq.NhomMoi("1. Thông tin dự án");
            if (hs.TenDuAn != "") n.Them("Tên dự án", hs.TenDuAn, "Giấy chứng nhận đăng ký đầu tư");
            if (hs.MaSoDuAn != "") n.Them("Mã số dự án", hs.MaSoDuAn, "Giấy chứng nhận đăng ký đầu tư");
            if (hs.NhaDauTu != "") n.Them("Nhà đầu tư", hs.NhaDauTu, "Giấy chứng nhận đăng ký đầu tư");
            if (hs.DiaDiem != "") n.Them("Địa điểm", hs.DiaDiem + $" ({TenKhuVuc(hs.KhuVuc)})", "Giấy chứng nhận đăng ký đầu tư");
            foreach (var m in hs.MucTieu)
                n.Them("Mục tiêu", $"{m.NoiDung} (VSIC {m.MaVSIC})", "Giấy chứng nhận đăng ký đầu tư");
            n.Them("Hình thức đầu tư", TenHinhThuc(hs.HinhThucDauTu), "Luật Xây dựng 135/2025/QH15 Điều 17 khoản 1");
            if (nganh != null)
                n.Them("Loại dự án theo công năng", $"{nganh.PhuLucIII} – {nganh.Ten}", "NĐ 217/2026/NĐ-CP Điều 5 khoản 2, Phụ lục III");
            else
                n.Them("Loại dự án theo công năng", "Chưa xác định (thiếu mã ngành VSIC)", "NĐ 217/2026/NĐ-CP Phụ lục III", "", MucDo.LuuY);
            if (hs.TongVonDauTu > 0) n.Them("Tổng vốn đầu tư", Tien(hs.TongVonDauTu), "Giấy chứng nhận đăng ký đầu tư");
            if (hs.DienTichDat > 0) n.Them("Diện tích đất", XacDinhCapCongTrinh.DinhDang(hs.DienTichDat) + " m²", "Giấy chứng nhận đăng ký đầu tư");
            if (hs.ThueNhaXuongCoSan)
                n.Them("Ghi chú", "Nhà đầu tư thuê nhà xưởng có sẵn: chỉ xét các hạng mục xây mới, cải tạo do dự án thực hiện.", "", "", MucDo.LuuY);
        }

        // ---------------------------------------------------------------- Nhóm dự án
        private double TongMuc(HoSoDuAn hs) => hs.TongMucDauTuXayDung ?? hs.TongVonDauTu;

        private void XetNhomDuAn(KetQuaPhanLoai kq, NganhCauHinh? nganh)
        {
            var hs = kq.HoSo;
            var cfg = _ch.QuyTac.NhomDuAn;
            double ty = TongMuc(hs) / 1e9;
            var n = kq.NhomMoi("2. Quy mô dự án và cấp công trình");
            string canCu = "Luật Đầu tư công 58/2024/QH15 Điều 8–11; Luật Xây dựng 2025 Điều 17 khoản 2";
            if (hs.QuocHoiThuTuongChapThuan && hs.HinhThucDauTu != HinhThucDauTu.DauTuKinhDoanh && ty >= cfg.QuanTrongQuocGia)
            {
                kq.NhomDuAn = "Quan trọng quốc gia";
                n.Them("Nhóm dự án", kq.NhomDuAn, canCu + " (Điều 8)");
            }
            else if (hs.LaHaTangKhuCongNghiep || hs.SanXuatChatDocHaiChatNo)
            {
                kq.NhomDuAn = "A";
                n.Them("Nhóm dự án", "Nhóm A (không phân biệt tổng mức đầu tư)", canCu, cfg.LuonNhomA);
            }
            else
            {
                string khoan = nganh?.KhoanDTC ?? "K4";
                var k = cfg.Khoan[khoan];
                kq.NhomDuAn = ty >= k.A ? "A" : ty >= k.B ? "B" : "C";
                n.Them("Nhóm dự án", "Nhóm " + kq.NhomDuAn,
                    $"{canCu} (Điều 9 khoản {khoan.Substring(1)}, Điều 10, 11)",
                    $"Tổng mức đầu tư {ty.ToString("#,##0.##", Vi)} tỷ đồng; lĩnh vực: {k.Ten}. Ngưỡng nhóm A ≥ {k.A:#,##0} tỷ, nhóm B ≥ {k.B:#,##0} tỷ." +
                    (hs.HinhThucDauTu == HinhThucDauTu.DauTuKinhDoanh ? " Với dự án đầu tư kinh doanh, nhóm dự án dùng để xác định thời gian thẩm định (NĐ 217 Điều 37)." : ""));
            }

            foreach (var c in kq.CongTrinh)
                n.Them($"Cấp công trình – {c.CongTrinh.Ten}", c.Cap.Ten(), "TT 34/2026/TT-BXD Điều 2, Phụ lục I, II", string.Join("\n", c.DienGiaiCap));
            if (kq.CapCongTrinhChinh != null)
                n.Them("Cấp dùng xác định thẩm quyền thẩm định", kq.CapCongTrinhChinh.Value.Ten(), "TT 34/2026/TT-BXD Điều 3 khoản 2 điểm a, b; NĐ 217 Điều 33 khoản 3",
                    "Theo công trình chính (công trình chính có cấp cao nhất nếu có nhiều công trình chính).");
            if (kq.CapCaoNhat != null)
                n.Them("Cấp dùng xác định thẩm quyền cấp giấy phép", kq.CapCaoNhat.Value.Ten(), "TT 34/2026/TT-BXD Điều 3 khoản 2 điểm đ; NĐ 217 Điều 53 khoản 4 điểm c",
                    "Theo công trình có cấp cao nhất thuộc dự án.");

            var h = kq.NhomMoi("3. Hạng nguy hiểm cháy và cháy nổ");
            foreach (var c in kq.CongTrinh)
            {
                if (c.HangChayNo == null) { h.Them(c.CongTrinh.Ten, "Không phân hạng", "QCVN 06:2022/BXD mục 2.5.6.2.2", c.DienGiaiHang); continue; }
                h.Them(c.CongTrinh.Ten, "Hạng " + c.HangChayNo + (c.HangLaGoiY ? " (gợi ý, cần kỹ sư PCCC xác nhận)" : ""),
                    "QCVN 06:2022/BXD (SĐ1:2023) mục 2.5.6, Phụ lục C", c.DienGiaiHang, c.HangLaGoiY ? MucDo.LuuY : MucDo.ThongTin);
            }
        }

        // ---------------------------------------------------------------- BC KTKT / BCNCKT
        private void XetLoaiBaoCao(KetQuaPhanLoai kq)
        {
            var hs = kq.HoSo;
            var cfg = _ch.QuyTac.BaoCaoKTKT;
            double tmXet = TongMuc(hs) - hs.ChiPhiBoiThuongVaTienDat;
            var n = kq.NhomMoi("4. Loại báo cáo lập dự án");
            bool tonGiao = hs.CongTrinh.Any(c => c.MaPhuLucI == "1.1.6");
            if (tonGiao)
            {
                kq.ChiLapBaoCaoKTKT = true;
                n.Them("Loại báo cáo", "Báo cáo kinh tế - kỹ thuật", cfg.CanCu + " điểm a", "Dự án sử dụng cho mục đích tôn giáo.");
            }
            else if (tmXet > 0 && tmXet <= cfg.TongMucToiDa)
            {
                kq.ChiLapBaoCaoKTKT = true;
                n.Them("Loại báo cáo", "Chỉ cần lập Báo cáo kinh tế - kỹ thuật", cfg.CanCu + " điểm b",
                    $"Tổng mức đầu tư xét = {Tien(tmXet)} ≤ 40 tỷ đồng (đã trừ bồi thường, GPMB, tiền sử dụng đất {Tien(hs.ChiPhiBoiThuongVaTienDat)}). " +
                    "Người quyết định đầu tư vẫn có thể yêu cầu lập Báo cáo nghiên cứu khả thi; khi đó dự án không thẩm định tại cơ quan chuyên môn về xây dựng (khoản 3).");
                n.Them("Nội dung Báo cáo KTKT", "Thuyết minh + thiết kế bản vẽ thi công, thiết kế công nghệ (nếu có)", "Luật Xây dựng 2025 Điều 25; NĐ 217 Điều 30");
            }
            else if (tmXet <= 0)
            {
                n.Them("Loại báo cáo", "Chưa xác định – chưa có tổng mức đầu tư", cfg.CanCu, "", MucDo.CanhBao);
            }
            else
            {
                kq.ChiLapBaoCaoKTKT = false;
                n.Them("Loại báo cáo", "Lập Báo cáo nghiên cứu khả thi đầu tư xây dựng", "Luật Xây dựng 2025 Điều 23, 24; NĐ 217 Điều 27 khoản 1, Điều 29",
                    $"Tổng mức đầu tư xét = {Tien(tmXet)} > 40 tỷ đồng nên không thuộc trường hợp chỉ lập Báo cáo KTKT (NĐ 217 Điều 27 khoản 2 điểm b).");
                n.Them("Thiết kế trong BCNCKT", "Thiết kế cơ sở (hoặc FEED, thiết kế kỹ thuật theo quyết định của người quyết định đầu tư)", "NĐ 217 Điều 20–22, 29");
            }
            if (hs.TongMucDauTuXayDung == null && hs.TongVonDauTu > 0)
                n.Them("Lưu ý", "Đang dùng tổng vốn đầu tư ghi trong Giấy chứng nhận làm tổng mức đầu tư. Nhập tổng mức đầu tư xây dựng (và chi phí đất) để xét chính xác ngưỡng 40 tỷ.", "", "", MucDo.LuuY);
        }

        // ---------------------------------------------------------------- Thẩm định
        private void XetThamDinh(KetQuaPhanLoai kq)
        {
            var hs = kq.HoSo;
            var n = kq.NhomMoi("5. Thẩm định dự án");
            var ctIV = kq.CongTrinh.Where(c => c.ThuocPhuLucIV).ToList();
            foreach (var c in kq.CongTrinh.Where(c => c.MucPhuLucIV != null))
                n.Them($"Phụ lục IV – {c.CongTrinh.Ten}", c.ThuocPhuLucIV ? "Thuộc danh mục công trình ảnh hưởng lớn đến an toàn, lợi ích cộng đồng" : "Không thuộc (cấp thấp hơn ngưỡng)",
                    "NĐ 217/2026 Điều 3 khoản 2, Phụ lục IV", $"{c.MucPhuLucIV}; công trình {c.Cap.Ten()}.");

            string lyDo;
            if (kq.ChiLapBaoCaoKTKT)
            {
                kq.ThamDinhTaiCoQuanChuyenMon = false;
                lyDo = "Dự án chỉ lập Báo cáo KTKT (NĐ 217 Điều 27 khoản 2, 3).";
            }
            else if (hs.HinhThucDauTu == HinhThucDauTu.DauTuCong || hs.HinhThucDauTu == HinhThucDauTu.VonNhaNuocKhac)
            { kq.ThamDinhTaiCoQuanChuyenMon = true; lyDo = "Dự án đầu tư công (NĐ 217 Điều 32 khoản 1 điểm a; NĐ 217 Điều 5 khoản 5)."; }
            else if (hs.HinhThucDauTu == HinhThucDauTu.PPP)
            { kq.ThamDinhTaiCoQuanChuyenMon = true; lyDo = "Dự án PPP (NĐ 217 Điều 32 khoản 1 điểm b)."; }
            else if (hs.QuocHoiThuTuongChapThuan)
            { kq.ThamDinhTaiCoQuanChuyenMon = true; lyDo = "Dự án đầu tư kinh doanh quy mô lớn do Quốc hội, Thủ tướng chấp thuận chủ trương (NĐ 217 Điều 32 khoản 1 điểm c)."; }
            else if (ctIV.Count > 0)
            { kq.ThamDinhTaiCoQuanChuyenMon = true; lyDo = $"Dự án đầu tư kinh doanh có công trình thuộc Phụ lục IV: {string.Join(", ", ctIV.Select(c => c.CongTrinh.Ten))} (NĐ 217 Điều 32 khoản 1 điểm d)."; }
            else
            { kq.ThamDinhTaiCoQuanChuyenMon = false; lyDo = "Dự án đầu tư kinh doanh không có công trình thuộc Phụ lục IV, không do Quốc hội/Thủ tướng chấp thuận chủ trương (NĐ 217 Điều 32 khoản 1)."; }

            if (kq.ThamDinhTaiCoQuanChuyenMon)
            {
                kq.CoQuanThamDinh = CoQuanThamDinh(kq);
                n.Them("Thẩm định Báo cáo nghiên cứu khả thi", "Tại cơ quan chuyên môn về xây dựng", "Luật Xây dựng 2025 Điều 27; NĐ 217 Điều 32", lyDo);
                n.Them("Cơ quan thẩm định", kq.CoQuanThamDinh, "NĐ 217/2026 Điều 32 khoản 2–5, Điều 33");
                bool coCapI = kq.CongTrinh.Any(c => c.Cap.TuCap(CapCongTrinh.I));
                string nhomTg = kq.NhomDuAn == "Quan trọng quốc gia" ? "QuanTrongQuocGia" : kq.NhomDuAn;
                var tg = _ch.QuyTac.ThoiGian(nhomTg);
                kq.ThoiGianThamDinh = coCapI ? tg.CoCapI : tg.ConLai;
                n.Them("Thời gian thẩm định", kq.ThoiGianThamDinh + " kể từ ngày nhận đủ hồ sơ hợp lệ", _ch.QuyTac.CanCuThoiGian,
                    $"Dự án nhóm {kq.NhomDuAn}" + (coCapI ? ", có công trình cấp I trở lên." : ", không có công trình cấp I trở lên."));
                n.Them("Thiết kế triển khai sau khi dự án được phê duyệt", "Chủ đầu tư tự thẩm định, phê duyệt (không trình cơ quan chuyên môn)", "NĐ 217/2026 Điều 41, 42");
            }
            else
            {
                kq.CoQuanThamDinh = "Người quyết định đầu tư (chủ đầu tư tự tổ chức thẩm định)";
                n.Them("Thẩm định " + (kq.ChiLapBaoCaoKTKT ? "Báo cáo KTKT" : "Báo cáo nghiên cứu khả thi"),
                    "Người quyết định đầu tư tự thẩm định – không qua cơ quan chuyên môn về xây dựng", "NĐ 217/2026 Điều 31, Điều 32", lyDo);
            }
        }

        private string CoQuanThamDinh(KetQuaPhanLoai kq)
        {
            var hs = kq.HoSo;
            if (kq.CongTrinh.Any(c => c.Cap == CapCongTrinh.DacBiet) || hs.QuocHoiThuTuongChapThuan)
                return "Cơ quan chuyên môn về xây dựng thuộc Bộ quản lý công trình xây dựng chuyên ngành (dự án có công trình cấp đặc biệt / do Quốc hội, Thủ tướng chấp thuận) – NĐ 217 Điều 32 khoản 2";
            if (LaKhuKinhTe(hs.KhuVuc))
                return $"Ban Quản lý {TenKhuVuc(hs.KhuVuc).ToLowerInvariant()} (nếu được giao theo NĐ 217 Điều 73 khoản 5, 6) – NĐ 217 Điều 32 khoản 3";
            return "Cơ quan chuyên môn về xây dựng thuộc UBND cấp tỉnh (Sở Xây dựng hoặc Sở quản lý công trình xây dựng chuyên ngành, ví dụ Sở Công Thương với công trình công nghiệp) – NĐ 217 Điều 32 khoản 5";
        }

        // ---------------------------------------------------------------- Giấy phép xây dựng
        private void XetGiayPhep(KetQuaPhanLoai kq)
        {
            var hs = kq.HoSo;
            var n = kq.NhomMoi("6. Giấy phép xây dựng");
            const string cc = "Luật Xây dựng 135/2025/QH15 Điều 43 khoản 2";
            string? lyDoChung = null;
            if (hs.TruongHopDacBietMienPhep) lyDoChung = "Công trình bí mật nhà nước, khẩn cấp, cấp bách, xây dựng tạm, thuộc dự án đầu tư đặc biệt hoặc trên đất quốc phòng, an ninh (điểm a).";
            else if (hs.HinhThucDauTu == HinhThucDauTu.DauTuCong) lyDoChung = "Công trình thuộc dự án đầu tư công do Thủ tướng, Bộ, cơ quan trung ương, Chủ tịch UBND các cấp quyết định đầu tư (điểm b).";
            else if (kq.ThamDinhTaiCoQuanChuyenMon) lyDoChung = "Công trình thuộc dự án đã được cơ quan chuyên môn về xây dựng thẩm định Báo cáo nghiên cứu khả thi và được phê duyệt (điểm e).";
            else if (hs.LoaiCongViec == LoaiCongViec.SuaChuaBenTrong) lyDoChung = "Sửa chữa, cải tạo bên trong công trình, không thay đổi công năng, không ảnh hưởng kết cấu chịu lực, bảo đảm PCCC, môi trường (điểm h).";

            foreach (var c in kq.CongTrinh)
            {
                if (lyDoChung != null) { c.CanGiayPhep = false; c.LyDoMienPhep = lyDoChung; continue; }
                if (c.Cap == CapCongTrinh.IV && hs.KhuVuc == KhuVuc.NgoaiKhuVucQuyHoach)
                { c.CanGiayPhep = false; c.LyDoMienPhep = "Công trình cấp IV không thuộc khu chức năng, khu vực phát triển đô thị, khu vực có quy chế quản lý kiến trúc (điểm g)."; continue; }
                c.CanGiayPhep = true;
            }
            if (kq.CongTrinh.Count == 0 && lyDoChung != null) kq.MienGiayPhepToanDuAn = true;
            kq.MienGiayPhepToanDuAn = kq.CongTrinh.Count > 0 ? kq.CongTrinh.All(c => !c.CanGiayPhep) : lyDoChung != null;

            if (kq.MienGiayPhepToanDuAn)
            {
                n.Them("Giấy phép xây dựng", "MIỄN giấy phép xây dựng", cc, lyDoChung ?? "Tất cả công trình thuộc trường hợp miễn (xem từng công trình).");
                if (!hs.TruongHopDacBietMienPhep)
                    n.Them("Thông báo khởi công", "Trước khi khởi công phải gửi thông báo khởi công kèm hồ sơ tương ứng hồ sơ đề nghị cấp giấy phép (không gồm đơn) đến cơ quan quản lý nhà nước về xây dựng tại địa phương",
                        "Luật Xây dựng 2025 Điều 43 khoản 3");
                kq.LoaiGiayPhep = "Miễn giấy phép";
            }
            else
            {
                kq.LoaiGiayPhep = hs.LoaiCongViec switch
                {
                    LoaiCongViec.SuaChuaCaiTao => "Giấy phép sửa chữa, cải tạo công trình",
                    LoaiCongViec.DiDoi => "Giấy phép di dời công trình",
                    LoaiCongViec.CoThoiHan => "Giấy phép xây dựng có thời hạn",
                    _ => "Giấy phép xây dựng mới",
                };
                var capPhep = kq.CongTrinh.Where(c => c.CanGiayPhep).Select(c => c.Cap).DefaultIfEmpty(CapCongTrinh.IV).Aggregate((a, b) => a.CaoHon(b));
                kq.CoQuanCapPhep = CoQuanCapPhep(hs, capPhep);
                n.Them("Giấy phép xây dựng", "PHẢI cấp: " + kq.LoaiGiayPhep, "Luật Xây dựng 2025 Điều 43 khoản 1, 2; Điều 44",
                    "Không thuộc trường hợp miễn tại Điều 43 khoản 2 (dự án không thẩm định BCNCKT tại cơ quan chuyên môn về xây dựng).");
                n.Them("Cơ quan cấp giấy phép", kq.CoQuanCapPhep, "NĐ 217/2026 Điều 53", $"Xác định theo công trình có cấp cao nhất: {capPhep.Ten()} (Điều 53 khoản 4 điểm c).");
                n.Them("Điều kiện cấp phép", "Phù hợp mục đích sử dụng đất, quy hoạch; thiết kế bảo đảm an toàn, môi trường, PCCC, đấu nối hạ tầng", "Luật Xây dựng 2025 Điều 44 khoản 1; NĐ 217 Điều 50, 51, 52");
            }
            foreach (var c in kq.CongTrinh)
                n.Them($"– {c.CongTrinh.Ten}", c.CanGiayPhep ? "Cần giấy phép" : "Miễn giấy phép", cc, c.LyDoMienPhep);
        }

        private static string CoQuanCapPhep(HoSoDuAn hs, CapCongTrinh cap)
        {
            if (LaKhuKinhTe(hs.KhuVuc)) return $"Ban Quản lý {TenKhuVuc(hs.KhuVuc).ToLowerInvariant()} (NĐ 217 Điều 53 khoản 2)";
            if (cap == CapCongTrinh.III || cap == CapCongTrinh.IV) return $"Ủy ban nhân dân cấp xã nơi xây dựng – công trình {cap.Ten().ToLowerInvariant()} (NĐ 217 Điều 53 khoản 1)";
            return $"Sở Xây dựng – công trình {cap.Ten().ToLowerInvariant()} (NĐ 217 Điều 53 khoản 3)";
        }

        // ---------------------------------------------------------------- PCCC
        private void XetPccc(KetQuaPhanLoai kq)
        {
            var hs = kq.HoSo;
            var cfg = _ch.QuyTac.Pccc;
            var n = kq.NhomMoi("7. Phòng cháy và chữa cháy");
            foreach (var c in kq.CongTrinh)
            {
                var ct = c.CongTrinh;
                var loai = _ch.Loai(ct.Loai);
                var qt = loai.Pccc == null ? null : cfg.QuyTac.FirstOrDefault(q => q.Ma == loai.Pccc);
                if (qt == null) { c.DienGiaiPccc = "Loại công trình không có trong Phụ lục III."; continue; }
                double S = ct.TongDienTichSan;
                bool uoc = ct.KhoiTich == null;
                double V = ct.KhoiTich ?? ct.DienTichXayDung * ct.ChieuCao;
                string vTxt = V > 0 ? $"khối tích {V:#,##0} m³{(uoc ? " (ước tính = diện tích xây dựng × chiều cao)" : "")}" : "chưa có khối tích";
                if (qt.LuonThuoc) { c.ThuocDienThamDinhPccc = true; c.DienGiaiPccc = $"{qt.Ten}: thuộc diện với mọi quy mô ({qt.Muc})."; }
                else if (qt.DienApKV != null)
                {
                    c.ThuocDienThamDinhPccc = (ct.DienApKV ?? 0) >= qt.DienApKV;
                    c.DienGiaiPccc = $"{qt.Ten} điện áp {ct.DienApKV ?? 0:0} kV; ngưỡng ≥ {qt.DienApKV:0} kV ({qt.Muc}).";
                }
                else if (qt.TheoHang != null)
                {
                    var h = c.HangChayNo ?? "C";
                    var ng = qt.TheoHang.FirstOrDefault(t => t.Hang.Contains(h));
                    if (ng == null) { c.DienGiaiPccc = $"{qt.Ten} hạng {h}: không thuộc danh mục ({qt.Muc})."; }
                    else
                    {
                        c.ThuocDienThamDinhPccc = V >= ng.KhoiTich || S >= ng.DienTichSan;
                        c.DienGiaiPccc = $"{qt.Ten} hạng {h}: ngưỡng khối tích ≥ {ng.KhoiTich:#,##0} m³ hoặc tổng diện tích sàn ≥ {ng.DienTichSan:#,##0} m² ({qt.Muc}); " +
                                         $"công trình có {vTxt}, diện tích sàn {S:#,##0} m².";
                    }
                }
                else
                {
                    bool theoTang = qt.SoTang != null && ct.SoTang >= qt.SoTang;
                    bool theoS = qt.DienTichSan != null && S >= qt.DienTichSan;
                    c.ThuocDienThamDinhPccc = theoTang || theoS;
                    c.DienGiaiPccc = $"{qt.Ten}: ngưỡng " + string.Join(" hoặc ", new[]
                    {
                        qt.SoTang != null ? $"cao từ {qt.SoTang} tầng" : null,
                        qt.DienTichSan != null ? $"tổng diện tích sàn ≥ {qt.DienTichSan:#,##0} m²" : null,
                    }.Where(x => x != null)) + $" ({qt.Muc}); công trình {ct.SoTang} tầng, {S:#,##0} m² sàn.";
                }
                n.Them(ct.Ten, c.ThuocDienThamDinhPccc ? "THUỘC diện thẩm định thiết kế PCCC" : "Không thuộc diện thẩm định thiết kế PCCC",
                    cfg.Nguon, c.DienGiaiPccc + (c.HangLaGoiY && qt.TheoHang != null ? " Hạng cháy nổ đang là gợi ý." : ""),
                    c.HangLaGoiY && qt.TheoHang != null ? MucDo.LuuY : MucDo.ThongTin);
            }

            if (kq.CoCongTrinhThamDinhPccc)
            {
                n.Them("Ghi chú", cfg.GhiChuChung, cfg.Nguon);
                if (kq.ThamDinhTaiCoQuanChuyenMon)
                    n.Them("Thẩm định giải pháp PCCC trong BCNCKT", "Cơ quan chuyên môn về xây dựng thẩm định thiết kế PCCC lồng ghép khi thẩm định Báo cáo nghiên cứu khả thi (khoảng cách PCCC, giao thông chữa cháy, thoát nạn, bậc chịu lửa, ngăn cháy, chống khói)",
                        "NĐ 105/2025 Điều 6 (sửa bởi NĐ 217/2026 Điều 74 và NĐ 347/2026)");
                bool nhomA = kq.NhomDuAn == "A" || kq.NhomDuAn == "Quan trọng quốc gia";
                n.Them("Thẩm định thiết kế PCCC của cơ quan Công an", "Nộp Phòng Cảnh sát PCCC và CNCH theo phân cấp – văn bản đề nghị Mẫu PC11 (hệ thống báo cháy, chữa cháy, chiếu sáng sự cố, điện PCCC…)",
                    "NĐ 105/2025 Điều 9 (sửa bởi NĐ 347/2026)",
                    "Thời hạn: " + (nhomA ? "không quá 10 ngày" : "không quá 06 ngày làm việc") + " từ ngày nhận đủ hồ sơ hợp lệ (Điều 9 khoản 6 điểm a). Cơ quan Công an cấp văn bản Mẫu PC12, đóng dấu Mẫu PC14.");
                n.Them("Sau thi công", "Nghiệm thu PCCC, đề nghị cơ quan Công an kiểm tra công tác nghiệm thu (Mẫu PC15) trước khi đưa vào sử dụng", "NĐ 105/2025 (mẫu PC15–PC18)");
            }
            else if (kq.CongTrinh.Count > 0)
                n.Them("Kết luận", "Không có công trình thuộc diện thẩm định thiết kế PCCC; vẫn phải thiết kế bảo đảm QCVN 06:2022/BXD", cfg.Nguon);
        }

        // ---------------------------------------------------------------- Mật độ xây dựng
        private void XetMatDo(KetQuaPhanLoai kq)
        {
            var hs = kq.HoSo;
            double sXd = hs.CongTrinh.Sum(c => c.DienTichXayDung);
            if (hs.DienTichDat <= 0 || sXd <= 0 || hs.ThueNhaXuongCoSan) return;
            var cfg = _ch.QuyTac.MatDoXayDung;
            double toiDa = (hs.SoSanSanXuat ?? 1) > 5 ? cfg.ToiDaTren5San : cfg.ToiDa;
            double md = sXd / hs.DienTichDat;
            var n = kq.NhomMoi("8. Kiểm tra quy hoạch");
            n.Them("Mật độ xây dựng thuần", $"{md * 100:0.#} % (tối đa {toiDa * 100:0} %)", cfg.CanCu,
                $"Tổng diện tích xây dựng {sXd:#,##0} m² / diện tích lô đất {hs.DienTichDat:#,##0} m². Áp dụng cho lô đất nhà máy, kho tàng; đối chiếu thêm quy hoạch chi tiết của khu.",
                md > toiDa ? MucDo.CanhBao : MucDo.ThongTin);
            if (md > toiDa) kq.CanhBao.Add($"Mật độ xây dựng {md * 100:0.#} % vượt mức tối đa {toiDa * 100:0} % (QCVN 01:2021 mục 2.5.3).");
        }

        // ---------------------------------------------------------------- Danh mục hồ sơ
        private void LapDanhMucHoSo(KetQuaPhanLoai kq)
        {
            var d = kq.DanhMucHoSo;
            if (kq.ThamDinhTaiCoQuanChuyenMon)
            {
                d.Add("A. HỒ SƠ TRÌNH THẨM ĐỊNH BÁO CÁO NGHIÊN CỨU KHẢ THI (NĐ 217/2026 Điều 35 khoản 2)");
                d.Add("Tờ trình thẩm định – Mẫu số 01 Phụ lục I NĐ 217/2026");
                d.Add("Văn bản chấp thuận chủ trương đầu tư / Giấy chứng nhận đăng ký đầu tư (điểm a, b)");
                d.Add("Văn bản phê duyệt phương án kiến trúc qua thi tuyển (nếu có yêu cầu) (điểm c)");
                d.Add("Văn bản chấp thuận và bản vẽ quy hoạch làm căn cứ lập dự án (Điều 26) (điểm d)");
                d.Add("Văn bản thỏa thuận đấu nối hạ tầng kỹ thuật; chấp thuận độ cao tĩnh không (nếu có) (điểm đ)");
                d.Add("Hồ sơ khảo sát xây dựng được phê duyệt (điểm g)");
                d.Add("Báo cáo nghiên cứu khả thi (thuyết minh + thiết kế cơ sở/FEED/thiết kế kỹ thuật); Báo cáo kết quả thẩm tra thiết kế – Mẫu số 02 (nếu có) (điểm h)");
                if (kq.CoCongTrinhThamDinhPccc) d.Add("Nội dung PCCC trong BCNCKT: danh mục quy chuẩn, tiêu chuẩn; loại, cấp công trình; bảng tổng hợp tính toán khoảng cách, giao thông chữa cháy, thoát nạn, bậc chịu lửa… (NĐ 105/2025 Điều 6 khoản 3)");
                if (kq.HoSo.LoaiCongViec != LoaiCongViec.XayMoi) d.Add("Hồ sơ khảo sát hiện trạng; báo cáo kiểm định khả năng chịu lực (dự án sửa chữa, cải tạo) (điểm m)");
            }
            else
            {
                d.Add("A. HỒ SƠ " + (kq.ChiLapBaoCaoKTKT ? "BÁO CÁO KINH TẾ - KỸ THUẬT" : "BÁO CÁO NGHIÊN CỨU KHẢ THI") + " – NGƯỜI QUYẾT ĐỊNH ĐẦU TƯ TỰ THẨM ĐỊNH (NĐ 217/2026 Điều 31)");
                d.Add(kq.ChiLapBaoCaoKTKT ? "Báo cáo KTKT: thuyết minh + thiết kế bản vẽ thi công, thiết kế công nghệ (Luật XD Điều 25; NĐ 217 Điều 30)" : "Báo cáo nghiên cứu khả thi (NĐ 217 Điều 29)");
                d.Add("Kết quả thẩm định theo Mẫu số 03/04 Phụ lục I NĐ 217/2026; quyết định phê duyệt dự án Mẫu số 09/10");
            }

            if (!kq.MienGiayPhepToanDuAn && kq.CongTrinh.Count > 0)
            {
                d.Add("B. HỒ SƠ ĐỀ NGHỊ CẤP " + kq.LoaiGiayPhep.ToUpperInvariant() + (kq.HoSo.LoaiCongViec == LoaiCongViec.SuaChuaCaiTao ? " (NĐ 217/2026 Điều 61)" : " (NĐ 217/2026 Điều 57 khoản 1)"));
                d.Add("Đơn đề nghị cấp giấy phép xây dựng – Mẫu số 01 Phụ lục II NĐ 217/2026");
                d.Add("Giấy tờ hợp pháp về đất đai (NĐ 217 Điều 55)");
                d.Add("Quyết định phê duyệt dự án; báo cáo kết quả thẩm tra thiết kế (nếu có); kết quả thủ tục PCCC (nếu có yêu cầu); kết quả thủ tục bảo vệ môi trường (nếu có yêu cầu)");
                d.Add("Bản vẽ: tổng mặt bằng, định vị công trình, mặt bằng – mặt đứng – mặt cắt chủ yếu, mặt bằng và mặt cắt móng, giải pháp kết cấu chính, đấu nối hạ tầng kỹ thuật");
                d.Add($"Nộp tại: {kq.CoQuanCapPhep}");
            }
            else if (kq.CongTrinh.Count > 0)
            {
                d.Add("B. THÔNG BÁO KHỞI CÔNG (miễn giấy phép – Luật XD 2025 Điều 43 khoản 3)");
                d.Add("Thông báo khởi công kèm hồ sơ tương ứng hồ sơ đề nghị cấp giấy phép xây dựng (không gồm đơn) gửi cơ quan quản lý nhà nước về xây dựng tại địa phương");
            }

            if (kq.CoCongTrinhThamDinhPccc)
            {
                d.Add("C. HỒ SƠ ĐỀ NGHỊ THẨM ĐỊNH THIẾT KẾ PCCC – CƠ QUAN CÔNG AN (NĐ 105/2025 Điều 9 khoản 4, sửa bởi NĐ 347/2026)");
                d.Add("Văn bản đề nghị thẩm định thiết kế về PCCC – Mẫu số PC11");
                d.Add("Giấy tờ hợp pháp về đất đai hoặc văn bản chủ trương đầu tư");
                d.Add("Hồ sơ thiết kế kỹ thuật / bản vẽ thi công thể hiện nội dung PCCC (thuyết minh, bản vẽ hệ thống báo cháy, chữa cháy, chiếu sáng sự cố, thoát nạn, điện PCCC, hút khói)");
                if (kq.ThamDinhTaiCoQuanChuyenMon) d.Add("Văn bản thông báo kết quả thẩm định BCNCKT của cơ quan chuyên môn về xây dựng (phần PCCC đã thẩm định lồng ghép)");
            }
        }

        // ---------------------------------------------------------------- tiện ích
        private static bool LaKhuKinhTe(KhuVuc k) => k == KhuVuc.KhuCongNghiep || k == KhuVuc.KhuCheXuat || k == KhuVuc.KhuCongNgheCao || k == KhuVuc.KhuKinhTe;

        public static string TenKhuVuc(KhuVuc k) => k switch
        {
            KhuVuc.KhuCongNghiep => "Khu công nghiệp",
            KhuVuc.KhuCheXuat => "Khu chế xuất",
            KhuVuc.KhuCongNgheCao => "Khu công nghệ cao",
            KhuVuc.KhuKinhTe => "Khu kinh tế",
            KhuVuc.CumCongNghiep => "Cụm công nghiệp",
            KhuVuc.DoThi => "Khu vực đô thị",
            KhuVuc.NongThonCoQuyHoach => "Khu vực có quy hoạch xã / khu dân cư nông thôn",
            _ => "Ngoài khu vực quy hoạch đô thị, khu chức năng",
        };

        public static string TenHinhThuc(HinhThucDauTu h) => h switch
        {
            HinhThucDauTu.DauTuCong => "Dự án đầu tư công",
            HinhThucDauTu.PPP => "Dự án PPP",
            HinhThucDauTu.VonNhaNuocKhac => "Dự án dùng vốn nhà nước khác (quản lý như đầu tư công)",
            _ => "Dự án đầu tư kinh doanh",
        };

        public static string Tien(double dong) => dong.ToString("#,##0", Vi) + " đồng";
    }
}
