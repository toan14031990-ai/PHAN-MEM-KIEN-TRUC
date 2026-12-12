using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.LapDuToan;

namespace NhaXuong.DuToan.MoHinh.Xuat
{
    /// <summary>
    /// Xuất dự toán ra Excel theo bố cục quen thuộc của G8: Tổng hợp kinh phí, Dự toán chi tiết (có diễn giải khối lượng),
    /// Đơn giá chi tiết (phân tích đơn giá từng mã), Phân tích vật tư, Tổng hợp vật tư (giá vật tư nhập một chỗ), Cần bổ sung, Thông số.
    /// Mọi thành tiền là công thức nên sửa giá / tỷ lệ trong Excel thì cả bảng tự tính lại.
    /// </summary>
    public static class XuatExcelG8
    {
        public const string SheetTongHop = "Tong hop";
        public const string SheetChiTiet = "Du toan chi tiet";
        public const string SheetDonGia = "Don gia chi tiet";
        public const string SheetPhanTich = "Phan tich vat tu";
        public const string SheetVatTu = "Tong hop vat tu";
        public const string SheetBoSung = "Can bo sung";
        public const string SheetThongSo = "Thong so";

        private const string Font = "Times New Roman";
        private const string FmTien = "#,##0;-#,##0;\"-\"";
        private const string FmKl = "#,##0.000";
        private const string FmDm = "#,##0.0000";
        private static readonly XLColor MauNhap = XLColor.FromArgb(0, 0, 255);
        private static readonly XLColor NenCanChon = XLColor.FromArgb(255, 242, 204);
        private static readonly XLColor NenThieu = XLColor.FromArgb(255, 199, 206);
        private static readonly XLColor NenTieuDe = XLColor.FromArgb(217, 225, 242);

        private sealed class KhoaVatTu : IEquatable<KhoaVatTu>
        {
            public LoaiHaoPhi Loai; public string Ma = ""; public string DonVi = "";
            public bool Equals(KhoaVatTu? o) => o != null && o.Loai == Loai && string.Equals(o.Ma, Ma, StringComparison.OrdinalIgnoreCase) && o.DonVi == DonVi;
            public override bool Equals(object? o) => Equals(o as KhoaVatTu);
            public override int GetHashCode() => (Loai, Ma.ToUpperInvariant(), DonVi).GetHashCode();
        }

        private static string Q(string sheet) => "'" + sheet + "'";

        public static void Xuat(KetQuaDuToan kq, string duongDan)
        {
            using var wb = new XLWorkbook();
            wb.Style.Font.FontName = Font;
            wb.Style.Font.FontSize = 11;

            var wsTh = wb.AddWorksheet(SheetTongHop);
            var wsCt = wb.AddWorksheet(SheetChiTiet);
            var wsDg = wb.AddWorksheet(SheetDonGia);
            var wsPt = wb.AddWorksheet(SheetPhanTich);
            var wsVt = wb.AddWorksheet(SheetVatTu);
            var wsBs = wb.AddWorksheet(SheetBoSung);
            var wsTs = wb.AddWorksheet(SheetThongSo);

            // 1. Tổng hợp vật tư trước để biết ô giá của từng vật tư.
            var oGia = TongHopVatTu(wsVt, kq);
            // 2. Đơn giá chi tiết → ô cộng VL/NC/M của từng dòng.
            var oDonGia = DonGiaChiTiet(wsDg, kq, oGia);
            // 3. Dự toán chi tiết → ô tổng VL/NC/M, ô khối lượng của từng dòng.
            var (tongVL, tongNC, tongM, oKl) = ChiTiet(wsCt, kq, oDonGia);
            // 4. Phân tích vật tư (khối lượng hao phí = KL × định mức) và công thức tổng khối lượng vật tư.
            PhanTichVatTu(wsPt, kq, oKl, wsVt, oGia);
            // 5. Tổng hợp kinh phí.
            TongHop(wsTh, kq, tongVL, tongNC, tongM);
            CanBoSung(wsBs, kq);
            ThongSo(wsTs, kq);

            foreach (var ws in wb.Worksheets)
            {
                ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
                ws.PageSetup.FitToPages(1, 0);
                ws.PageSetup.Margins.Left = 0.6; ws.PageSetup.Margins.Right = 0.4;
            }
            wsTh.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            wsCt.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            wb.SaveAs(duongDan);
        }

        private static void TieuDe(IXLWorksheet ws, KetQuaDuToan kq, string ten, int soCot)
        {
            ws.Cell(1, 1).Value = ten;
            ws.Range(1, 1, 1, soCot).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(2, 1).Value = $"CÔNG TRÌNH: {kq.TenCongTrinh.ToUpperInvariant()}";
            ws.Cell(3, 1).Value = $"HẠNG MỤC: {kq.HangMuc.ToUpperInvariant()} – PHẦN KIẾN TRÚC";
            ws.Cell(4, 1).Value = $"ĐỊA ĐIỂM: {kq.DiaDiem}";
            ws.Range(2, 1, 4, 1).Style.Font.SetBold();
        }

        private static void DauCot(IXLWorksheet ws, int hang, params string[] ten)
        {
            for (int i = 0; i < ten.Length; i++) ws.Cell(hang, i + 1).Value = ten[i];
            var r = ws.Range(hang, 1, hang, ten.Length);
            r.Style.Font.SetBold().Fill.SetBackgroundColor(NenTieuDe).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetWrapText();
            r.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
        }

        private static void KeBang(IXLWorksheet ws, int h0, int h1, int soCot)
        {
            if (h1 < h0) return;
            var r = ws.Range(h0, 1, h1, soCot);
            r.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Hair);
        }

        // ───────────────────────────── Tổng hợp vật tư ─────────────────────────────

        private static Dictionary<KhoaVatTu, string> TongHopVatTu(IXLWorksheet ws, KetQuaDuToan kq)
        {
            TieuDe(ws, kq, "BẢNG TỔNG HỢP VẬT TƯ, NHÂN CÔNG, MÁY THI CÔNG", 9);
            ws.Cell(5, 1).Value = "Ô đơn giá chữ xanh là số nhập: sửa giá ở đây thì đơn giá chi tiết và dự toán tự tính lại. Ô tô đỏ: THIẾU GIÁ, cần điền.";
            ws.Cell(5, 1).Style.Font.SetItalic();
            DauCot(ws, 6, "STT", "Mã vật tư", "Tên vật tư / nhân công / máy", "Đơn vị", "Đơn giá (đồng)", "Khối lượng", "Thành tiền (đồng)", "Nguồn giá", "Ghi chú");
            var map = new Dictionary<KhoaVatTu, string>();
            var tatCa = kq.Dong.SelectMany(d => d.HaoPhi).Where(h => !h.HaoPhi.LaPhanTram)
                .GroupBy(h => new KhoaVatTu { Loai = h.HaoPhi.Loai, Ma = h.HaoPhi.Ma, DonVi = h.HaoPhi.DonVi }).ToList();
            int r = 7;
            foreach (var loai in new[] { LoaiHaoPhi.VL, LoaiHaoPhi.NC, LoaiHaoPhi.M })
            {
                ws.Cell(r, 1).Value = loai switch { LoaiHaoPhi.VL => "A", LoaiHaoPhi.NC => "B", _ => "C" };
                ws.Cell(r, 3).Value = loai switch { LoaiHaoPhi.VL => "VẬT LIỆU", LoaiHaoPhi.NC => "NHÂN CÔNG", _ => "MÁY THI CÔNG" };
                ws.Range(r, 1, r, 9).Style.Font.SetBold();
                int hDau = ++r, stt = 0;
                foreach (var g in tatCa.Where(g => g.Key.Loai == loai).OrderBy(g => g.Key.Ma, StringComparer.Ordinal))
                {
                    var f = g.First();
                    ws.Cell(r, 1).Value = ++stt;
                    ws.Cell(r, 2).Value = g.Key.Ma;
                    ws.Cell(r, 3).Value = f.HaoPhi.Ten;
                    ws.Cell(r, 4).Value = g.Key.DonVi;
                    if (f.DonGia != null) ws.Cell(r, 5).Value = f.DonGia.Value;
                    else { ws.Cell(r, 5).Style.Fill.SetBackgroundColor(NenThieu); ws.Cell(r, 9).Value = "THIẾU GIÁ: " + f.LyDoThieu; }
                    ws.Cell(r, 5).Style.Font.SetFontColor(MauNhap);
                    ws.Cell(r, 7).FormulaA1 = $"ROUND(E{r}*F{r},0)";
                    ws.Cell(r, 8).Value = f.NguonGia;
                    map[g.Key] = $"{Q(SheetVatTu)}!$E${r}";
                    r++;
                }
                ws.Cell(r, 3).Value = "Cộng";
                ws.Cell(r, 7).FormulaA1 = r > hDau ? $"SUM(G{hDau}:G{r - 1})" : "0";
                ws.Range(r, 1, r, 9).Style.Font.SetBold();
                r += 2;
            }
            ws.Column(5).Style.NumberFormat.Format = FmTien;
            ws.Column(6).Style.NumberFormat.Format = FmKl;
            ws.Column(7).Style.NumberFormat.Format = FmTien;
            KeBang(ws, 7, r - 2, 9);
            Rong(ws, 6, 14, 48, 9, 15, 14, 17, 30, 40);
            return map;
        }

        /// <summary>Ghi công thức tổng khối lượng vật tư sau khi có bảng phân tích.</summary>
        private static void CongThucKhoiLuongVatTu(IXLWorksheet wsVt, Dictionary<KhoaVatTu, string> oGia, int hPt0, int hPt1)
        {
            foreach (var kv in oGia)
            {
                int r = int.Parse(kv.Value.Substring(kv.Value.LastIndexOf('$') + 1), CultureInfo.InvariantCulture);
                string rg(string c) => $"{Q(SheetPhanTich)}!${c}${hPt0}:${c}${hPt1}";
                wsVt.Cell(r, 6).FormulaA1 = $"SUMIFS({rg("H")},{rg("B")},B{r},{rg("E")},D{r},{rg("J")},\"{kv.Key.Loai}\")";
            }
        }

        // ───────────────────────────── Đơn giá chi tiết ─────────────────────────────

        private static Dictionary<int, (string VL, string NC, string M)> DonGiaChiTiet(IXLWorksheet ws, KetQuaDuToan kq, Dictionary<KhoaVatTu, string> oGia)
        {
            TieuDe(ws, kq, "BẢNG ĐƠN GIÁ CHI TIẾT (PHÂN TÍCH ĐƠN GIÁ TỪNG MÃ HIỆU)", 7);
            ws.Cell(5, 1).Value = "Hao phí theo bảng tra định mức của phần mềm (mốc 3); đơn giá lấy từ sheet Tong hop vat tu.";
            ws.Cell(5, 1).Style.Font.SetItalic();
            DauCot(ws, 6, "STT", "Mã hiệu / mã VT", "Thành phần hao phí", "Đơn vị", "Định mức", "Đơn giá", "Thành tiền");
            var kqO = new Dictionary<int, (string, string, string)>();
            int r = 7;
            foreach (var d in kq.Dong.Where(d => d.Ma != null))
            {
                ws.Cell(r, 1).Value = d.Stt;
                ws.Cell(r, 2).Value = d.Ma!.MaHieu;
                ws.Cell(r, 3).Value = d.Ma.Ten;
                ws.Cell(r, 4).Value = d.Ma.DonVi;
                ws.Range(r, 1, r, 7).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromArgb(242, 242, 242));
                if (d.TrangThai != TrangThaiDong.DaGan) ws.Range(r, 1, r, 7).Style.Fill.SetBackgroundColor(NenCanChon);
                r++;
                string Khoi(LoaiHaoPhi loai, string tenNhom)
                {
                    ws.Cell(r, 3).Value = tenNhom;
                    ws.Cell(r, 3).Style.Font.SetItalic();
                    r++;
                    int h0 = r;
                    foreach (var h in d.HaoPhi.Where(h => h.HaoPhi.Loai == loai && !h.HaoPhi.LaPhanTram))
                    {
                        ws.Cell(r, 2).Value = h.HaoPhi.Ma;
                        ws.Cell(r, 3).Value = "  " + h.HaoPhi.Ten + (h.HaoPhi.TuVua.Length > 0 ? $" (từ {h.HaoPhi.TuVua})" : "");
                        ws.Cell(r, 4).Value = h.HaoPhi.DonVi;
                        ws.Cell(r, 5).Value = h.HaoPhi.HaoPhi;
                        var k = new KhoaVatTu { Loai = loai, Ma = h.HaoPhi.Ma, DonVi = h.HaoPhi.DonVi };
                        ws.Cell(r, 6).FormulaA1 = oGia[k];
                        ws.Cell(r, 6).Style.Font.SetFontColor(XLColor.FromArgb(0, 128, 0));
                        if (h.DonGia == null) ws.Cell(r, 6).Style.Fill.SetBackgroundColor(NenThieu);
                        ws.Cell(r, 7).FormulaA1 = $"E{r}*F{r}";
                        r++;
                    }
                    int h1 = r - 1;
                    string tong = h1 >= h0 ? $"SUM(G{h0}:G{h1})" : "0";
                    if (loai == LoaiHaoPhi.VL && d.PhanTramVLKhac > 0)
                    {
                        ws.Cell(r, 2).Value = "VLKHAC";
                        ws.Cell(r, 3).Value = "  Vật liệu khác";
                        ws.Cell(r, 4).Value = "%";
                        ws.Cell(r, 5).Value = d.PhanTramVLKhac;
                        ws.Cell(r, 7).FormulaA1 = $"({tong})*E{r}/100";
                        tong = $"{tong}+G{r}";
                        r++;
                    }
                    ws.Cell(r, 3).Value = loai switch { LoaiHaoPhi.VL => "Cộng vật liệu", LoaiHaoPhi.NC => "Cộng nhân công", _ => "Cộng máy" };
                    ws.Cell(r, 7).FormulaA1 = $"ROUND({tong},0)";
                    ws.Range(r, 3, r, 7).Style.Font.SetBold();
                    return $"{Q(SheetDonGia)}!$G${r++}";
                }
                var vl = Khoi(LoaiHaoPhi.VL, "a) Vật liệu");
                var nc = Khoi(LoaiHaoPhi.NC, "b) Nhân công");
                var m = Khoi(LoaiHaoPhi.M, "c) Máy thi công");
                kqO[d.Stt] = (vl, nc, m);
                r++;
            }
            ws.Column(5).Style.NumberFormat.Format = FmDm;
            ws.Column(6).Style.NumberFormat.Format = FmTien;
            ws.Column(7).Style.NumberFormat.Format = FmTien;
            KeBang(ws, 7, r - 1, 7);
            Rong(ws, 6, 16, 62, 9, 12, 14, 16);
            return kqO;
        }

        // ───────────────────────────── Dự toán chi tiết ─────────────────────────────

        private static (string VL, string NC, string M, Dictionary<int, string> OKl) ChiTiet(IXLWorksheet ws, KetQuaDuToan kq, Dictionary<int, (string VL, string NC, string M)> oDg)
        {
            TieuDe(ws, kq, "BẢNG DỰ TOÁN CHI TIẾT – PHẦN KIẾN TRÚC", 12);
            ws.Cell(5, 1).Value = "Khối lượng bóc tự động từ mô hình, dòng nghiêng là diễn giải. Ô tô vàng: CẦN CHỌN MÃ (đang tạm tính); ô tô đỏ: THIẾU MÃ hoặc THIẾU GIÁ.";
            ws.Cell(5, 1).Style.Font.SetItalic();
            DauCot(ws, 6, "STT", "Mã hiệu", "Nội dung công việc", "Đơn vị", "Khối lượng", "Đơn giá VL", "Đơn giá NC", "Đơn giá M", "Thành tiền VL", "Thành tiền NC", "Thành tiền M", "Ghi chú / cần bổ sung");
            ws.Range(6, 1, 6, 12).Style.Alignment.SetWrapText();
            var oKl = new Dictionary<int, string>();
            var tongHm = new List<int>();
            int r = 7;
            int hm = 0;
            foreach (var g in kq.Dong.GroupBy(d => d.KhoiLuong.HangMuc))
            {
                ws.Cell(r, 1).Value = ((char)('A' + hm++)).ToString();
                ws.Cell(r, 3).Value = g.Key;
                ws.Range(r, 1, r, 12).Style.Font.SetBold();
                int hDau = ++r;
                foreach (var d in g)
                {
                    ws.Cell(r, 1).Value = d.Stt;
                    ws.Cell(r, 2).Value = d.Ma?.MaHieu ?? "";
                    ws.Cell(r, 3).Value = d.KhoiLuong.MoTa;
                    ws.Cell(r, 4).Value = d.DonVi;
                    ws.Cell(r, 5).Value = Math.Round(d.KhoiLuongDm, 4);
                    if (Math.Abs(d.HeSoDonVi - 1) > 1e-9)
                        ws.Cell(r, 5).GetComment().AddText($"= {So.D(d.KhoiLuong.KhoiLuong, 3)} {d.KhoiLuong.DonVi} × {So.Gon(d.HeSoDonVi)} (đổi sang đơn vị định mức {d.DonVi})");
                    if (oDg.TryGetValue(d.Stt, out var o))
                    {
                        ws.Cell(r, 6).FormulaA1 = o.VL; ws.Cell(r, 7).FormulaA1 = o.NC; ws.Cell(r, 8).FormulaA1 = o.M;
                    }
                    else { ws.Cell(r, 6).Value = 0; ws.Cell(r, 7).Value = 0; ws.Cell(r, 8).Value = 0; }
                    ws.Cell(r, 9).FormulaA1 = $"ROUND(E{r}*F{r},0)";
                    ws.Cell(r, 10).FormulaA1 = $"ROUND(E{r}*G{r},0)";
                    ws.Cell(r, 11).FormulaA1 = $"ROUND(E{r}*H{r},0)";
                    var ghiChu = new List<string>();
                    if (d.DanhDau.Length > 0) ghiChu.Add(d.DanhDau);
                    if (d.TrangThai != TrangThaiDong.DaGan && d.Gan.LyDo.Length > 0) ghiChu.Add(d.Gan.LyDo);
                    if (d.Ma != null && d.Ma.DoiChieu == MucDoiChieu.Chua) ghiChu.Add("mã chưa đối chiếu TT 38/2026");
                    ghiChu.AddRange(d.KhoiLuong.GhiChu);
                    ws.Cell(r, 12).Value = string.Join("; ", ghiChu);
                    ws.Range(r, 1, r, 12).Style.Font.SetBold();
                    if (d.TrangThai == TrangThaiDong.ThieuMa || d.ThieuGia.Count > 0) ws.Cell(r, 12).Style.Fill.SetBackgroundColor(NenThieu);
                    else if (d.TrangThai == TrangThaiDong.CanChonTamDung) ws.Cell(r, 12).Style.Fill.SetBackgroundColor(NenCanChon);
                    if (d.TrangThai == TrangThaiDong.ThieuMa) ws.Cell(r, 2).Style.Fill.SetBackgroundColor(NenThieu);
                    else if (d.TrangThai == TrangThaiDong.CanChonTamDung) ws.Cell(r, 2).Style.Fill.SetBackgroundColor(NenCanChon);
                    oKl[d.Stt] = $"{Q(SheetChiTiet)}!$E${r}";
                    r++;
                    foreach (var dg in d.KhoiLuong.DienGiai)
                    {
                        ws.Cell(r, 3).Value = "  " + dg.NoiDung;
                        ws.Cell(r, 4).Value = d.KhoiLuong.DonVi;
                        ws.Cell(r, 5).Value = dg.GiaTri;
                        ws.Range(r, 3, r, 5).Style.Font.SetItalic().Font.SetFontColor(XLColor.FromArgb(89, 89, 89));
                        r++;
                    }
                }
                ws.Cell(r, 3).Value = $"Cộng {g.Key.ToLowerInvariant()}";
                // Cộng chỉ các dòng công việc (cột A là số), bỏ dòng diễn giải.
                for (int c = 9; c <= 11; c++)
                {
                    string col = XLHelper.GetColumnLetterFromNumber(c);
                    ws.Cell(r, c).FormulaA1 = $"SUMIF(A{hDau}:A{r - 1},\">0\",{col}{hDau}:{col}{r - 1})";
                }
                ws.Range(r, 1, r, 12).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromArgb(242, 242, 242));
                tongHm.Add(r);
                r++;
            }
            ws.Cell(r, 3).Value = "TỔNG CỘNG";
            for (int c = 9; c <= 11; c++)
            {
                string col = XLHelper.GetColumnLetterFromNumber(c);
                ws.Cell(r, c).FormulaA1 = tongHm.Count == 0 ? "0" : string.Join("+", tongHm.Select(h => $"{col}{h}"));
            }
            ws.Range(r, 1, r, 12).Style.Font.SetBold().Fill.SetBackgroundColor(NenTieuDe);
            KeBang(ws, 7, r, 12);
            ws.Column(5).Style.NumberFormat.Format = FmKl;
            for (int c = 6; c <= 11; c++) ws.Column(c).Style.NumberFormat.Format = FmTien;
            Rong(ws, 6, 12, 70, 8, 12, 12, 11, 11, 15, 14, 13, 45);
            ws.Column(3).Style.Alignment.SetWrapText();
            ws.Column(12).Style.Alignment.SetWrapText();
            ws.SheetView.FreezeRows(6);
            return ($"{Q(SheetChiTiet)}!$I${r}", $"{Q(SheetChiTiet)}!$J${r}", $"{Q(SheetChiTiet)}!$K${r}", oKl);
        }

        // ───────────────────────────── Phân tích vật tư ─────────────────────────────

        private static void PhanTichVatTu(IXLWorksheet ws, KetQuaDuToan kq, Dictionary<int, string> oKl, IXLWorksheet wsVt, Dictionary<KhoaVatTu, string> oGia)
        {
            TieuDe(ws, kq, "BẢNG PHÂN TÍCH VẬT TƯ, NHÂN CÔNG, MÁY", 10);
            DauCot(ws, 6, "STT", "Mã hiệu / mã VT", "Nội dung", "Khối lượng công việc", "Đơn vị", "", "Định mức", "Khối lượng hao phí", "Ghi chú", "Loại");
            int r = 7, h0 = 7;
            foreach (var d in kq.Dong.Where(d => d.Ma != null))
            {
                ws.Cell(r, 1).Value = d.Stt;
                ws.Cell(r, 2).Value = d.Ma!.MaHieu;
                ws.Cell(r, 3).Value = d.KhoiLuong.MoTa;
                ws.Cell(r, 4).FormulaA1 = oKl[d.Stt];
                ws.Cell(r, 5).Value = d.DonVi;
                ws.Range(r, 1, r, 10).Style.Font.SetBold();
                int hCv = r++;
                foreach (var h in d.HaoPhi.Where(h => !h.HaoPhi.LaPhanTram))
                {
                    ws.Cell(r, 2).Value = h.HaoPhi.Ma;
                    ws.Cell(r, 3).Value = "  " + h.HaoPhi.Ten;
                    ws.Cell(r, 5).Value = h.HaoPhi.DonVi;
                    ws.Cell(r, 7).Value = h.HaoPhi.HaoPhi;
                    ws.Cell(r, 8).FormulaA1 = $"G{r}*$D${hCv}";
                    if (h.DonGia == null) ws.Cell(r, 9).Value = "THIẾU GIÁ";
                    ws.Cell(r, 10).Value = h.HaoPhi.Loai.ToString();
                    r++;
                }
            }
            CongThucKhoiLuongVatTu(wsVt, oGia, h0, Math.Max(h0, r - 1));
            ws.Column(4).Style.NumberFormat.Format = FmKl;
            ws.Column(7).Style.NumberFormat.Format = FmDm;
            ws.Column(8).Style.NumberFormat.Format = FmKl;
            KeBang(ws, 7, r - 1, 10);
            Rong(ws, 6, 16, 62, 14, 9, 2, 12, 16, 12, 6);
        }

        // ───────────────────────────── Tổng hợp kinh phí ─────────────────────────────

        private static void TongHop(IXLWorksheet ws, KetQuaDuToan kq, string vl, string nc, string m)
        {
            TieuDe(ws, kq, "BẢNG TỔNG HỢP KINH PHÍ – DỰ TOÁN SƠ BỘ PHẦN KIẾN TRÚC", 6);
            ws.Cell(5, 1).Value = $"Chủ đầu tư: {kq.ChuDauTu}";
            DauCot(ws, 7, "STT", "Khoản mục chi phí", "Cách tính", "Tỷ lệ (%)", "Giá trị (đồng)", "Ký hiệu");
            var th = kq.TongHop;
            var dong = new (string Stt, string Ten, string CachTinh, double? TyLe, string CongThuc, string Kh)[]
            {
                ("I", "CHI PHÍ TRỰC TIẾP", "", null, "", ""),
                ("1", "Chi phí vật liệu", "Bảng dự toán chi tiết", null, vl, "VL"),
                ("2", "Chi phí nhân công", "Bảng dự toán chi tiết", null, nc, "NC"),
                ("3", "Chi phí máy thi công", "Bảng dự toán chi tiết", null, m, "M"),
                ("", "Cộng chi phí trực tiếp", "VL + NC + M", null, "E9+E10+E11", "T"),
                ("II", "CHI PHÍ GIÁN TIẾP", "", null, "", ""),
                ("1", "Chi phí chung", "T × tỷ lệ", th.TyLeC, "ROUND(E12*D14/100,0)", "C"),
                ("2", "Chi phí một số công việc không xác định được khối lượng từ thiết kế", "T × tỷ lệ", th.TyLeTT, "ROUND(E12*D15/100,0)", "TT"),
                ("", "Cộng chi phí gián tiếp", "C + TT", null, "E14+E15", "GT"),
                ("III", "THU NHẬP CHỊU THUẾ TÍNH TRƯỚC", "(T + GT) × tỷ lệ", th.TyLeTL, "ROUND((E12+E16)*D17/100,0)", "TL"),
                ("", "Chi phí xây dựng trước thuế", "T + GT + TL", null, "E12+E16+E17", "G"),
                ("IV", "THUẾ GIÁ TRỊ GIA TĂNG", "G × TGTGT", th.TyLeGtgt, "ROUND(E18*D19/100,0)", "GTGT"),
                ("", "Chi phí xây dựng sau thuế", "G + GTGT", null, "E18+E19", "Gxd"),
                ("V", "CHI PHÍ NHÀ TẠM ĐỂ Ở VÀ ĐIỀU HÀNH THI CÔNG", "G × tỷ lệ × (1 + TGTGT)", th.TyLeLT, "ROUND(E18*D21/100*(1+D19/100),0)", "LT"),
                ("", "TỔNG CỘNG", "Gxd + LT", null, "E20+E21", "Gtc"),
            };
            int r = 8;
            foreach (var x in dong)
            {
                ws.Cell(r, 1).Value = x.Stt;
                ws.Cell(r, 2).Value = x.Ten;
                ws.Cell(r, 3).Value = x.CachTinh;
                if (x.TyLe != null) { ws.Cell(r, 4).Value = x.TyLe.Value; ws.Cell(r, 4).Style.Font.SetFontColor(MauNhap); }
                if (x.CongThuc.Length > 0) ws.Cell(r, 5).FormulaA1 = x.CongThuc;
                ws.Cell(r, 6).Value = x.Kh;
                if ((x.Stt.Length > 0 && !char.IsDigit(x.Stt[0])) || x.Kh is "T" or "GT" or "G" or "Gxd" or "Gtc") ws.Range(r, 1, r, 6).Style.Font.SetBold();
                r++;
            }
            ws.Range(r - 1, 1, r - 1, 6).Style.Fill.SetBackgroundColor(NenTieuDe);
            KeBang(ws, 8, r - 1, 6);
            ws.Column(4).Style.NumberFormat.Format = "0.00";
            ws.Column(5).Style.NumberFormat.Format = FmTien;
            ws.Cell(r + 1, 1).Value = "Bằng chữ (theo số liệu lúc xuất): " + DocSo.ThanhChu(th.Tong) + " đồng.";
            ws.Cell(r + 1, 1).Style.Font.SetItalic().Font.SetBold();
            ws.Cell(r + 3, 1).Value = $"Đã gán mã: {kq.SoDaGan}/{kq.Dong.Count} dòng; CẦN CHỌN (đang tạm tính): {kq.SoCanChon}; THIẾU MÃ: {kq.SoThieuMa}; dòng THIẾU GIÁ: {kq.SoThieuGia}. Xem sheet '{SheetBoSung}'.";
            ws.Cell(r + 4, 1).Value = "Căn cứ tỷ lệ: " + kq.CauHinh.ChiPhi.Nguon;
            ws.Cell(r + 5, 1).Value = "Bảng giá: " + kq.NguonGia + (kq.BoSungGia.Count > 0 ? $"; báo giá bổ sung cho {kq.BoSungGia.Count} vật tư" : "") + ". Đơn giá nhân công, ca máy: " + kq.NguonNcMay + ".";
            ws.Cell(r + 6, 1).Value = "Dự toán SƠ BỘ, công cụ hỗ trợ: định mức trong bảng tra phần lớn CHƯA đối chiếu TT 38/2026; kỹ sư định giá kiểm tra trước khi sử dụng.";
            for (int i = r + 3; i <= r + 6; i++) { ws.Range(i, 1, i, 6).Merge().Style.Alignment.SetWrapText().Font.SetItalic(); ws.Row(i).Height = 30; }
            ws.Row(r + 4).Height = 75;
            Rong(ws, 6, 32, 34, 9, 18, 7);
            ws.Column(2).Style.Alignment.SetWrapText();
        }

        private static void CanBoSung(IXLWorksheet ws, KetQuaDuToan kq)
        {
            TieuDe(ws, kq, "DANH SÁCH DÒNG CẦN BỔ SUNG MÃ HOẶC GIÁ", 9);
            ws.Cell(5, 1).Value = "Chọn mã: điền vào tệp <tên>_can_chon.csv rồi chạy 'nhaxuong dinhmuc chon <tệp>', sau đó chạy lại 'nhaxuong dutoan'. Thiếu giá: điền ô đơn giá ở sheet Tong hop vat tu, hoặc thêm vào báo giá bổ sung.";
            ws.Range(5, 1, 5, 9).Merge().Style.Alignment.SetWrapText().Font.SetItalic();
            ws.Row(5).Height = 30;
            DauCot(ws, 6, "STT", "Nội dung công việc", "Đơn vị", "Khối lượng", "Mã đang dùng", "Đánh dấu", "Lý do", "Gợi ý mã", "Vật tư thiếu giá");
            int r = 7;
            foreach (var d in kq.Dong.Where(d => d.CanXem))
            {
                ws.Cell(r, 1).Value = d.Stt;
                ws.Cell(r, 2).Value = d.KhoiLuong.MoTa;
                ws.Cell(r, 3).Value = d.KhoiLuong.DonVi;
                ws.Cell(r, 4).Value = d.KhoiLuong.KhoiLuong;
                ws.Cell(r, 5).Value = d.Ma?.MaHieu ?? "";
                ws.Cell(r, 6).Value = d.DanhDau;
                ws.Cell(r, 7).Value = d.Gan.LyDo;
                ws.Cell(r, 8).Value = string.Join("\n", d.Gan.GoiY.Select(g => g.ToString()));
                ws.Cell(r, 9).Value = string.Join(", ", d.ThieuGia);
                ws.Cell(r, 6).Style.Fill.SetBackgroundColor(d.TrangThai == TrangThaiDong.ThieuMa || d.ThieuGia.Count > 0 ? NenThieu : NenCanChon);
                r++;
            }
            if (r == 7) ws.Cell(7, 2).Value = "(không có)";
            KeBang(ws, 7, Math.Max(7, r - 1), 9);
            ws.Column(4).Style.NumberFormat.Format = FmKl;
            Rong(ws, 6, 50, 7, 12, 16, 30, 40, 55, 25);
            foreach (var c in new[] { 2, 6, 7, 8, 9 }) ws.Column(c).Style.Alignment.SetWrapText();
        }

        private static void ThongSo(IXLWorksheet ws, KetQuaDuToan kq)
        {
            TieuDe(ws, kq, "THÔNG SỐ, GIẢ ĐỊNH VÀ GHI CHÚ", 2);
            var ch = kq.CauHinh;
            var dong = new List<(string, string)>
            {
                ("Bảng giá vật liệu", kq.NguonGia),
                ("Báo giá bổ sung", kq.BoSungGia.Count > 0 ? string.Join(", ", kq.BoSungGia) : "(không dùng)"),
                ("Đơn giá nhân công, ca máy", kq.NguonNcMay),
                ("Trát", $"dày {ch.HoanThien.TratDayMm} mm, vữa XM mác {ch.HoanThien.MacVuaTrat}"),
                ("Xây", $"vữa XM mác {ch.HoanThien.MacVuaXay}"),
                ("Bả/sơn", $"bả tường trong văn phòng: {(ch.HoanThien.BaTuongTrongVanPhong ? "có" : "không")}; bả tường xưởng: {(ch.HoanThien.BaTuongXuong ? "có" : "không")}; sơn mặt trong tường xưởng: {(ch.HoanThien.SonTuongXuong ? "có" : "không")}"),
                ("Ốp WC", $"cao {ch.HoanThien.OpWcCao} mm"),
                ("Trừ lỗ cửa", ch.HoanThien.Nguon),
                ("Nền", ch.Nen.Nguon),
                ("Mái", ch.Mai.Nguon),
                ("Tỷ lệ chi phí", ch.ChiPhi.Nguon),
                ("Phạm vi", "Chỉ phần kiến trúc. Chưa gồm: kết cấu (móng, khung, giằng tường, sàn – tính sau mốc 8), cầu thang, trần, điện nước, san nền, vỉa hè, rãnh, ram dốc."),
            };
            dong.AddRange(kq.ThongBao.Distinct().Select(t => ("Ghi chú bóc khối lượng", t)));
            int r = 6;
            foreach (var (a, b) in dong) { ws.Cell(r, 1).Value = a; ws.Cell(r, 2).Value = b; r++; }
            ws.Column(1).Width = 28; ws.Column(2).Width = 120;
            ws.Column(2).Style.Alignment.SetWrapText();
            ws.Column(1).Style.Font.SetBold();
            KeBang(ws, 6, r - 1, 2);
        }

        private static void Rong(IXLWorksheet ws, params double[] w) { for (int i = 0; i < w.Length; i++) ws.Column(i + 1).Width = w[i]; }
    }

    /// <summary>Đọc số tiền thành chữ tiếng Việt.</summary>
    public static class DocSo
    {
        private static readonly string[] Chu = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private static readonly string[] Hang = { "", " nghìn", " triệu", " tỷ", " nghìn tỷ", " triệu tỷ" };

        public static string ThanhChu(double so)
        {
            long n = (long)Math.Round(Math.Abs(so));
            if (n == 0) return "Không";
            var nhom = new List<int>();
            while (n > 0) { nhom.Add((int)(n % 1000)); n /= 1000; }
            var phan = new List<string>();
            for (int i = nhom.Count - 1; i >= 0; i--)
            {
                if (nhom[i] == 0) continue;
                phan.Add(Ba(nhom[i], i < nhom.Count - 1) + Hang[i]);
            }
            var s = string.Join(" ", phan).Trim();
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        private static string Ba(int n, bool day)
        {
            int tr = n / 100, ch = n / 10 % 10, dv = n % 10;
            var a = new List<string>();
            if (tr > 0 || day) a.Add(Chu[tr] + " trăm");
            if (ch > 1) a.Add(Chu[ch] + " mươi");
            else if (ch == 1) a.Add("mười");
            else if (dv > 0 && (tr > 0 || day)) a.Add("lẻ");
            if (dv > 0)
            {
                if (dv == 1 && ch > 1) a.Add("mốt");
                else if (dv == 5 && ch > 0) a.Add("lăm");
                else if (dv == 4 && ch > 1) a.Add("tư");
                else a.Add(Chu[dv]);
            }
            return string.Join(" ", a);
        }
    }
}
