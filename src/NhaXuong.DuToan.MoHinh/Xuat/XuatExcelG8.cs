using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ClosedXML.Excel;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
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
        public const string SheetTheoPhan = "Tong hop theo phan";
        public const string SheetBuGia = "Bu gia";
        public const string SheetDienGiai = "Dien giai khoi luong";

        private const string Font = "Times New Roman";
        private const string FmTien = "#,##0;-#,##0;\"-\"";
        private const string FmKl = "#,##0.000";
        private const string FmDm = "#,##0.0000";
        private static readonly XLColor MauNhap = XLColor.FromArgb(0, 0, 255);
        private static readonly XLColor NenCanChon = XLColor.FromArgb(255, 242, 204);
        private static readonly XLColor NenThieu = XLColor.FromArgb(255, 199, 206);
        private static readonly XLColor NenGiaMau = XLColor.FromArgb(255, 242, 204);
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
            var wsTp = kq.ToanBo ? wb.AddWorksheet(SheetTheoPhan) : null;
            var wsCt = wb.AddWorksheet(SheetChiTiet);
            var wsKl = wb.AddWorksheet(SheetDienGiai);
            var wsDg = wb.AddWorksheet(SheetDonGia);
            var wsPt = wb.AddWorksheet(SheetPhanTich);
            var wsVt = wb.AddWorksheet(SheetVatTu);
            var wsBg = wb.AddWorksheet(SheetBuGia);
            var wsBs = wb.AddWorksheet(SheetBoSung);
            var wsTs = wb.AddWorksheet(SheetThongSo);

            // 1. Tổng hợp vật tư trước để biết ô giá của từng vật tư.
            var oGia = TongHopVatTu(wsVt, kq);
            // 2. Đơn giá chi tiết → ô cộng VL/NC/M của từng dòng.
            var oDonGia = DonGiaChiTiet(wsDg, kq, oGia);
            // 3. Dự toán chi tiết → ô tổng VL/NC/M, ô khối lượng của từng dòng.
            var oKlDg = DienGiaiKhoiLuong(wsKl, kq);
            var (tongVL, tongNC, tongM, oKl, oPhan) = ChiTiet(wsCt, kq, oDonGia, oKlDg);
            // 4. Phân tích vật tư (khối lượng hao phí = KL × định mức) và công thức tổng khối lượng vật tư.
            PhanTichVatTu(wsPt, kq, oKl, wsVt, oGia);
            // 5. Bù giá vật liệu, tổng hợp kinh phí (chung và theo phần).
            var oClvl = BuGia(wsBg, kq, oGia);
            var oTyLe = TongHop(wsTh, kq, tongVL, tongNC, tongM, oClvl);
            if (wsTp != null) TongHopTheoPhan(wsTp, kq, oPhan, oClvl, oTyLe);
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
            wsKl.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            if (wsTp != null) wsTp.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            wb.SaveAs(duongDan);
        }

        private static void TieuDe(IXLWorksheet ws, KetQuaDuToan kq, string ten, int soCot)
        {
            ws.Cell(1, 1).Value = ten;
            ws.Range(1, 1, 1, soCot).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(2, 1).Value = $"CÔNG TRÌNH: {kq.TenCongTrinh.ToUpperInvariant()}";
            ws.Cell(3, 1).Value = $"HẠNG MỤC: {kq.HangMuc.ToUpperInvariant()} – {kq.TenPhan}";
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
            ws.Cell(5, 1).Value = "Ô đơn giá chữ xanh là số nhập: sửa giá ở đây thì đơn giá chi tiết và dự toán tự tính lại. Ô tô đỏ: THIẾU GIÁ, cần điền. Ô tô vàng: GIÁ MẪU nhúng sẵn (không phải công bố giá), thay bằng giá thật.";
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
                    if (f.NguonGia.StartsWith(BaoGiaBoSung.NhanGiaMau, StringComparison.Ordinal))
                    {
                        ws.Cell(r, 5).Style.Fill.SetBackgroundColor(NenGiaMau);
                        ws.Cell(r, 9).Value = "GIÁ MẪU: thay bằng công bố giá của tỉnh hoặc báo giá thật (sửa ô đơn giá)";
                    }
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

        // ───────────────────────────── Diễn giải khối lượng ─────────────────────────────

        /// <summary>Sheet bảng tính khối lượng kiểu G8: mỗi công việc một dòng, bên dưới là các dòng diễn giải (cấu kiện × kích thước).
        /// Khối lượng công việc = tổng diễn giải (công thức), đổi sang đơn vị định mức bằng hệ số; sheet dự toán chi tiết lấy khối lượng ở đây.</summary>
        private static Dictionary<int, string> DienGiaiKhoiLuong(IXLWorksheet ws, KetQuaDuToan kq)
        {
            TieuDe(ws, kq, $"BẢNG DIỄN GIẢI KHỐI LƯỢNG – {kq.TenPhan}", 8);
            ws.Cell(5, 1).Value = "Khối lượng bóc tự động từ mô hình. Dòng đậm: công việc (khối lượng = tổng các dòng diễn giải bên dưới); dòng nghiêng: diễn giải, sửa số ở cột E thì dự toán tự tính lại.";
            ws.Cell(5, 1).Style.Font.SetItalic();
            DauCot(ws, 6, "STT", "Mã hiệu", "Nội dung công việc / diễn giải", "Đơn vị", "Khối lượng", "Hệ số đổi đơn vị", "Khối lượng theo đơn vị định mức", "Đơn vị định mức");
            var o = new Dictionary<int, string>();
            bool coPhan = kq.Dong.Any(d => d.KhoiLuong.Phan.Length > 0);
            string[] La = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII" };
            int r = 7, sttPhan = 0;
            foreach (var gp in kq.Dong.GroupBy(d => d.KhoiLuong.Phan))
            {
                int hm = 0;
                if (coPhan)
                {
                    ws.Cell(r, 1).Value = La[Math.Min(sttPhan++, La.Length - 1)];
                    ws.Cell(r, 3).Value = gp.Key;
                    ws.Range(r, 1, r, 8).Style.Font.SetBold().Font.SetFontSize(12).Fill.SetBackgroundColor(NenTieuDe);
                    r++;
                }
                foreach (var g in gp.GroupBy(d => d.KhoiLuong.HangMuc))
                {
                    ws.Cell(r, 1).Value = ((char)('A' + hm++)).ToString();
                    ws.Cell(r, 3).Value = g.Key;
                    ws.Range(r, 1, r, 8).Style.Font.SetBold();
                    r++;
                    foreach (var d in g)
                    {
                        int h = r++;
                        ws.Cell(h, 1).Value = d.Stt;
                        ws.Cell(h, 2).Value = d.Ma?.MaHieu ?? "";
                        ws.Cell(h, 3).Value = d.KhoiLuong.MoTa;
                        ws.Cell(h, 4).Value = d.KhoiLuong.DonVi;
                        ws.Cell(h, 6).Value = d.HeSoDonVi;
                        ws.Cell(h, 8).Value = d.DonVi;
                        ws.Range(h, 1, h, 8).Style.Font.SetBold();
                        if (d.TrangThai == TrangThaiDong.ThieuMa) ws.Cell(h, 2).Style.Fill.SetBackgroundColor(NenThieu);
                        else if (d.TrangThai == TrangThaiDong.CanChonTamDung) ws.Cell(h, 2).Style.Fill.SetBackgroundColor(NenCanChon);
                        foreach (var dg in d.KhoiLuong.DienGiai)
                        {
                            ws.Cell(r, 3).Value = "  " + dg.NoiDung;
                            ws.Cell(r, 4).Value = d.KhoiLuong.DonVi;
                            ws.Cell(r, 5).Value = dg.GiaTri;
                            ws.Range(r, 3, r, 5).Style.Font.SetItalic().Font.SetFontColor(XLColor.FromArgb(89, 89, 89));
                            r++;
                        }
                        ws.Cell(h, 5).FormulaA1 = r - 1 > h ? $"ROUND(SUM(E{h + 1}:E{r - 1}),4)" : "0";
                        ws.Cell(h, 7).FormulaA1 = $"ROUND(E{h}*F{h},4)";
                        o[d.Stt] = $"{Q(SheetDienGiai)}!$G${h}";
                    }
                }
            }
            KeBang(ws, 7, r - 1, 8);
            ws.Column(5).Style.NumberFormat.Format = FmKl;
            ws.Column(6).Style.NumberFormat.Format = "0.####";
            ws.Column(7).Style.NumberFormat.Format = "#,##0.0000";
            Rong(ws, 6, 12, 90, 8, 13, 9, 14, 10);
            ws.Column(3).Style.Alignment.SetWrapText();
            ws.Range(6, 1, 6, 8).Style.Alignment.SetWrapText();
            ws.SheetView.FreezeRows(6);
            return o;
        }

        private static (string VL, string NC, string M, Dictionary<int, string> OKl, List<(string Phan, string VL, string NC, string M)> OPhan) ChiTiet(
            IXLWorksheet ws, KetQuaDuToan kq, Dictionary<int, (string VL, string NC, string M)> oDg, Dictionary<int, string> oKlDg)
        {
            TieuDe(ws, kq, $"BẢNG DỰ TOÁN CHI TIẾT – {kq.TenPhan}", 12);
            ws.Cell(5, 1).Value = $"Khối lượng bóc tự động từ mô hình, lấy từ sheet '{SheetDienGiai}' (diễn giải từng phần). Ô tô vàng: CẦN CHỌN MÃ (đang tạm tính); ô tô đỏ: THIẾU MÃ hoặc THIẾU GIÁ.";
            ws.Cell(5, 1).Style.Font.SetItalic();
            DauCot(ws, 6, "STT", "Mã hiệu", "Nội dung công việc", "Đơn vị", "Khối lượng", "Đơn giá VL", "Đơn giá NC", "Đơn giá M", "Thành tiền VL", "Thành tiền NC", "Thành tiền M", "Ghi chú / cần bổ sung");
            ws.Range(6, 1, 6, 12).Style.Alignment.SetWrapText();
            var oKl = new Dictionary<int, string>();
            var oPhan = new List<(string, string, string, string)>();
            var tongPhan = new List<int>();
            bool coPhan = kq.Dong.Any(d => d.KhoiLuong.Phan.Length > 0);
            int r = 7;
            int hm = 0, sttPhan = 0;
            string[] La = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII" };
            foreach (var gp in kq.Dong.GroupBy(d => d.KhoiLuong.Phan))
            {
                if (coPhan)
                {
                    ws.Cell(r, 1).Value = La[Math.Min(sttPhan++, La.Length - 1)];
                    ws.Cell(r, 3).Value = gp.Key;
                    ws.Range(r, 1, r, 12).Style.Font.SetBold().Font.SetFontSize(12).Fill.SetBackgroundColor(NenTieuDe);
                    r++;
                    hm = 0;   // hạng mục đánh lại A, B… trong mỗi phần
                }
                var tongHm = new List<int>();
                foreach (var g in gp.GroupBy(d => d.KhoiLuong.HangMuc))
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
                        if (oKlDg.TryGetValue(d.Stt, out var oK)) ws.Cell(r, 5).FormulaA1 = oK;
                        else ws.Cell(r, 5).Value = Math.Round(d.KhoiLuongDm, 4);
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
                if (coPhan)
                {
                    ws.Cell(r, 3).Value = $"CỘNG {gp.Key}";
                    for (int c = 9; c <= 11; c++)
                    {
                        string col = XLHelper.GetColumnLetterFromNumber(c);
                        ws.Cell(r, c).FormulaA1 = string.Join("+", tongHm.Select(h => $"{col}{h}"));
                    }
                    ws.Range(r, 1, r, 12).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromArgb(226, 239, 218));
                    oPhan.Add((gp.Key, $"{Q(SheetChiTiet)}!$I${r}", $"{Q(SheetChiTiet)}!$J${r}", $"{Q(SheetChiTiet)}!$K${r}"));
                    tongPhan.Add(r);
                    r++;
                }
                else tongPhan.AddRange(tongHm);
            }
            ws.Cell(r, 3).Value = "TỔNG CỘNG";
            for (int c = 9; c <= 11; c++)
            {
                string col = XLHelper.GetColumnLetterFromNumber(c);
                ws.Cell(r, c).FormulaA1 = tongPhan.Count == 0 ? "0" : string.Join("+", tongPhan.Select(h => $"{col}{h}"));
            }
            ws.Range(r, 1, r, 12).Style.Font.SetBold().Fill.SetBackgroundColor(NenTieuDe);
            KeBang(ws, 7, r, 12);
            ws.Column(5).Style.NumberFormat.Format = FmKl;
            for (int c = 6; c <= 11; c++) ws.Column(c).Style.NumberFormat.Format = FmTien;
            Rong(ws, 6, 12, 70, 8, 12, 12, 11, 11, 15, 14, 13, 45);
            ws.Column(3).Style.Alignment.SetWrapText();
            ws.Column(12).Style.Alignment.SetWrapText();
            ws.SheetView.FreezeRows(6);
            return ($"{Q(SheetChiTiet)}!$I${r}", $"{Q(SheetChiTiet)}!$J${r}", $"{Q(SheetChiTiet)}!$K${r}", oKl, oPhan);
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

        /// <summary>Ô tỷ lệ của bảng tổng hợp kinh phí (để bảng theo phần dùng chung).</summary>
        private sealed class OTyLe { public string C = "", TT = "", TL = "", Gtgt = "", LT = ""; }

        private static OTyLe TongHop(IXLWorksheet ws, KetQuaDuToan kq, string vl, string nc, string m, string? clvl)
        {
            TieuDe(ws, kq, $"BẢNG TỔNG HỢP KINH PHÍ – DỰ TOÁN SƠ BỘ {kq.TenPhan}", 6);
            ws.Cell(5, 1).Value = $"Chủ đầu tư: {kq.ChuDauTu}";
            DauCot(ws, 7, "STT", "Khoản mục chi phí", "Cách tính", "Tỷ lệ (%)", "Giá trị (đồng)", "Ký hiệu");
            var th = kq.TongHop;
            bool coBu = clvl != null && kq.KyGoc.Length > 0;
            // Dòng: (STT, tên, cách tính, tỷ lệ, công thức với {KH} là ô của ký hiệu, ký hiệu)
            var dong = new List<(string Stt, string Ten, string CachTinh, double? TyLe, string CongThuc, string Kh)>
            {
                ("I", "CHI PHÍ TRỰC TIẾP", "", null, "", ""),
                ("1", coBu ? $"Chi phí vật liệu theo đơn giá (giá kỳ gốc {kq.KyGoc})" : "Chi phí vật liệu", "Bảng dự toán chi tiết", null, vl, "VL"),
            };
            if (coBu) dong.Add(("", "Bù chênh lệch giá vật liệu", $"Sheet {SheetBuGia}", null, clvl!, "CLVL"));
            dong.AddRange(new[]
            {
                ("2", "Chi phí nhân công", "Bảng dự toán chi tiết", (double?)null, nc, "NC"),
                ("3", "Chi phí máy thi công", "Bảng dự toán chi tiết", null, m, "M"),
                ("", "Cộng chi phí trực tiếp", coBu ? "VL + CLVL + NC + M" : "VL + NC + M", null, coBu ? "{VL}+{CLVL}+{NC}+{M}" : "{VL}+{NC}+{M}", "T"),
                ("II", "CHI PHÍ GIÁN TIẾP", "", null, "", ""),
                ("1", "Chi phí chung", "T × tỷ lệ", th.TyLeC, "ROUND({T}*{%}/100,0)", "C"),
                ("2", "Chi phí một số công việc không xác định được khối lượng từ thiết kế", "T × tỷ lệ", th.TyLeTT, "ROUND({T}*{%}/100,0)", "TT"),
                ("", "Cộng chi phí gián tiếp", "C + TT", null, "{C}+{TT}", "GT"),
                ("III", "THU NHẬP CHỊU THUẾ TÍNH TRƯỚC", "(T + GT) × tỷ lệ", th.TyLeTL, "ROUND(({T}+{GT})*{%}/100,0)", "TL"),
                ("", "Chi phí xây dựng trước thuế", "T + GT + TL", null, "{T}+{GT}+{TL}", "G"),
                ("IV", "THUẾ GIÁ TRỊ GIA TĂNG", "G × TGTGT", th.TyLeGtgt, "ROUND({G}*{%}/100,0)", "GTGT"),
                ("", "Chi phí xây dựng sau thuế", "G + GTGT", null, "{G}+{GTGT}", "Gxd"),
                ("V", "CHI PHÍ NHÀ TẠM ĐỂ Ở VÀ ĐIỀU HÀNH THI CÔNG", "G × tỷ lệ × (1 + TGTGT)", th.TyLeLT, "ROUND({G}*{%}/100*(1+{%GTGT}/100),0)", "LT"),
                ("", "TỔNG CỘNG", "Gxd + LT", null, "{Gxd}+{LT}", "Gtc"),
            });
            var o = new Dictionary<string, int>();
            int r = 8;
            foreach (var x in dong) { if (x.Kh.Length > 0) o[x.Kh] = r; r++; }
            r = 8;
            foreach (var x in dong)
            {
                ws.Cell(r, 1).Value = x.Stt;
                ws.Cell(r, 2).Value = x.Ten;
                ws.Cell(r, 3).Value = x.CachTinh;
                if (x.TyLe != null) { ws.Cell(r, 4).Value = x.TyLe.Value; ws.Cell(r, 4).Style.Font.SetFontColor(MauNhap); }
                if (x.CongThuc.Length > 0)
                {
                    var ct = x.CongThuc.Replace("{%GTGT}", $"D{o["GTGT"]}").Replace("{%}", $"D{r}");
                    foreach (var kv in o.OrderByDescending(k => k.Key.Length)) ct = ct.Replace("{" + kv.Key + "}", $"E{kv.Value}");
                    ws.Cell(r, 5).FormulaA1 = ct;
                }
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
            var ghi = new List<string>
            {
                $"Đã gán mã: {kq.SoDaGan}/{kq.Dong.Count} dòng; CẦN CHỌN (đang tạm tính): {kq.SoCanChon}; THIẾU MÃ: {kq.SoThieuMa}; dòng THIẾU GIÁ: {kq.SoThieuGia}. Xem sheet '{SheetBoSung}'.",
                "Căn cứ tỷ lệ: " + kq.CauHinh.ChiPhi.Nguon,
                "Bảng giá: " + kq.NguonGia + (kq.BoSungGia.Count > 0 ? $"; báo giá bổ sung cho {kq.BoSungGia.Count} vật tư" : "")
                    + (kq.GiaMau.Count > 0 && !kq.NguonGia.StartsWith(BaoGiaBoSung.NhanGiaMau, StringComparison.Ordinal) ? $"; GIÁ MẪU nhúng sẵn cho {kq.GiaMau.Count} vật tư (ước định, không phải công bố giá; ô tô vàng ở sheet '{SheetVatTu}', sửa được)" : "") + ". Đơn giá nhân công, ca máy: " + kq.NguonNcMay + "."
                    + (coBu ? $" Bù giá vật liệu theo {kq.NguonGiaHienHanh}." : ""),
            };
            if (kq.ToanBo) ghi.Add($"Chi phí theo từng phần (kết cấu, kiến trúc, mái và bao che): sheet '{SheetTheoPhan}'. Phần cơ điện mới có đèn các phòng có trần, còn lại chưa lập (mô hình chưa có dữ liệu).");
            ghi.Add("Dự toán SƠ BỘ, công cụ hỗ trợ: định mức trong bảng tra phần lớn CHƯA đối chiếu TT 38/2026; giá trong bộ mẫu là GIẢ LẬP; kỹ sư định giá kiểm tra trước khi sử dụng.");
            int h = r + 3;
            foreach (var g in ghi)
            {
                ws.Cell(h, 1).Value = g;
                ws.Range(h, 1, h, 6).Merge().Style.Alignment.SetWrapText().Font.SetItalic();
                ws.Row(h).Height = g.StartsWith("Căn cứ") ? 75 : 30;
                h++;
            }
            Rong(ws, 6, 32, 34, 9, 18, 7);
            ws.Column(2).Style.Alignment.SetWrapText();
            return new OTyLe { C = $"{Q(SheetTongHop)}!$D${o["C"]}", TT = $"{Q(SheetTongHop)}!$D${o["TT"]}", TL = $"{Q(SheetTongHop)}!$D${o["TL"]}", Gtgt = $"{Q(SheetTongHop)}!$D${o["GTGT"]}", LT = $"{Q(SheetTongHop)}!$D${o["LT"]}" };
        }

        /// <summary>Tổng hợp kinh phí theo phần (kiểu G8 "tổng hợp kinh phí các hạng mục"): mỗi phần chịu cùng tỷ lệ chi phí chung, TT, TL, GTGT của công trình.</summary>
        private static void TongHopTheoPhan(IXLWorksheet ws, KetQuaDuToan kq, List<(string Phan, string VL, string NC, string M)> oPhan, string? clvl, OTyLe ty)
        {
            TieuDe(ws, kq, "BẢNG TỔNG HỢP KINH PHÍ THEO PHẦN", 13);
            ws.Cell(5, 1).Value = $"Tỷ lệ C, TT, TL, GTGT lấy từ sheet '{SheetTongHop}' (tra theo chi phí trực tiếp của cả công trình). Cộng các phần có thể lệch vài đồng với bảng tổng hợp do làm tròn từng dòng.";
            ws.Range(5, 1, 5, 13).Merge().Style.Font.SetItalic();
            DauCot(ws, 6, "STT", "Phần", "Vật liệu (VL)", "Nhân công (NC)", "Máy (M)", "Trực tiếp (T)", "Chi phí chung (C)", "Không xác định KL (TT)", "Thu nhập CTTT (TL)", "Trước thuế (G)", "GTGT", "Sau thuế (Gxd)", "Tỷ trọng Gxd");
            ws.Row(6).Height = 32;
            string[] La = { "I", "II", "III", "IV", "V", "VI" };
            int r = 7, h0 = 7, i = 0;
            void Dong(string stt, string ten, string vl, string nc, string m)
            {
                ws.Cell(r, 1).Value = stt; ws.Cell(r, 2).Value = ten;
                ws.Cell(r, 3).FormulaA1 = vl; ws.Cell(r, 4).FormulaA1 = nc; ws.Cell(r, 5).FormulaA1 = m;
                ws.Cell(r, 6).FormulaA1 = $"C{r}+D{r}+E{r}";
                ws.Cell(r, 7).FormulaA1 = $"ROUND(F{r}*{ty.C}/100,0)";
                ws.Cell(r, 8).FormulaA1 = $"ROUND(F{r}*{ty.TT}/100,0)";
                ws.Cell(r, 9).FormulaA1 = $"ROUND((F{r}+G{r}+H{r})*{ty.TL}/100,0)";
                ws.Cell(r, 10).FormulaA1 = $"F{r}+G{r}+H{r}+I{r}";
                ws.Cell(r, 11).FormulaA1 = $"ROUND(J{r}*{ty.Gtgt}/100,0)";
                ws.Cell(r, 12).FormulaA1 = $"J{r}+K{r}";
                r++;
            }
            foreach (var p in oPhan) Dong(La[Math.Min(i++, La.Length - 1)], p.Phan, p.VL, p.NC, p.M);
            if (clvl != null && kq.KyGoc.Length > 0) Dong("", "Bù chênh lệch giá vật liệu (toàn công trình)", clvl, "0", "0");
            int h1 = r - 1;
            ws.Cell(r, 1).Value = La[Math.Min(i, La.Length - 1)];
            ws.Cell(r, 2).Value = PhanDuToan.CoDien + (oPhan.Any(p => p.Phan == PhanDuToan.CoDien)
                ? " – mới có đèn chiếu sáng. Chưa lập: dây, tủ điện, công tắc, ổ cắm, cấp thoát nước trong nhà, PCCC, chống sét"
                : " – chưa lập: mô hình chưa có dữ liệu cơ điện (điện, cấp thoát nước trong nhà, PCCC, chống sét)");
            ws.Range(r, 2, r, 13).Merge().Style.Font.SetItalic().Alignment.SetWrapText();
            ws.Row(r).Height = 30;
            r++;
            ws.Cell(r, 2).Value = "TỔNG CỘNG";
            for (int c = 3; c <= 12; c++)
            {
                string col = XLHelper.GetColumnLetterFromNumber(c);
                ws.Cell(r, c).FormulaA1 = $"SUM({col}{h0}:{col}{h1})";
            }
            for (int k = h0; k <= h1; k++) ws.Cell(k, 13).FormulaA1 = $"IF($L${r}=0,0,L{k}/$L${r})";
            ws.Cell(r, 13).FormulaA1 = $"SUM(M{h0}:M{h1})";
            ws.Range(r, 1, r, 13).Style.Font.SetBold().Fill.SetBackgroundColor(NenTieuDe);
            r++;
            ws.Cell(r, 2).Value = "Nhà tạm (theo bảng tổng hợp)";
            ws.Cell(r, 12).FormulaA1 = $"ROUND(J{r - 1}*{ty.LT}/100*(1+{ty.Gtgt}/100),0)";
            r++;
            ws.Cell(r, 2).Value = "TỔNG CỘNG GỒM NHÀ TẠM";
            ws.Cell(r, 12).FormulaA1 = $"L{r - 2}+L{r - 1}";
            ws.Range(r, 1, r, 13).Style.Font.SetBold();
            KeBang(ws, 7, r, 13);
            for (int c = 3; c <= 12; c++) ws.Column(c).Style.NumberFormat.Format = FmTien;
            ws.Column(13).Style.NumberFormat.Format = "0.0%";
            Rong(ws, 5, 44, 16, 15, 14, 16, 14, 14, 14, 16, 14, 16, 9);
            ws.Column(2).Style.Alignment.SetWrapText();
        }

        // ───────────────────────────── Bù giá ─────────────────────────────

        /// <summary>Bảng bù giá vật liệu kiểu G8: khối lượng vật tư (từ Tong hop vat tu) × (giá hiện hành − giá gốc). Trả ô tổng CLVL (null khi không bù).</summary>
        private static string? BuGia(IXLWorksheet ws, KetQuaDuToan kq, Dictionary<KhoaVatTu, string> oGia)
        {
            TieuDe(ws, kq, "BẢNG BÙ GIÁ VẬT LIỆU (CHÊNH LỆCH GIÁ HIỆN HÀNH – GIÁ KỲ GỐC)", 10);
            if (kq.KyGoc.Length == 0)
            {
                ws.Cell(6, 1).Value = $"Dự toán lập thẳng theo giá hiện hành ({kq.NguonGia}): không phát sinh bù giá. "
                    + "Muốn lập theo đơn giá kỳ gốc và bù chênh lệch như G8: chạy lại với --ky-goc <kỳ> (và --bang-gia-goc <tệp> nếu kỳ gốc nằm ở tệp khác).";
                ws.Range(6, 1, 6, 10).Merge().Style.Alignment.SetWrapText().Font.SetItalic();
                ws.Row(6).Height = 45;
                Rong(ws, 6, 16, 44, 8, 14, 14, 14, 14, 16, 30);
                return null;
            }
            ws.Cell(5, 1).Value = $"Giá gốc = giá kỳ {kq.KyGoc} dùng trong đơn giá (sheet {SheetVatTu}); giá hiện hành = {kq.NguonGiaHienHanh} (ô chữ xanh, sửa được). Vật liệu kỳ hiện hành không có giá: giữ giá gốc, không bù.";
            ws.Range(5, 1, 5, 10).Merge().Style.Alignment.SetWrapText().Font.SetItalic();
            ws.Row(5).Height = 30;
            DauCot(ws, 6, "STT", "Mã vật tư", "Tên vật liệu", "Đơn vị", "Khối lượng", "Giá gốc", "Giá hiện hành", "Chênh lệch", "Thành tiền bù giá", "Nguồn giá hiện hành");
            int r = 7, stt = 0;
            foreach (var b in kq.BuGia)
            {
                var k = new KhoaVatTu { Loai = LoaiHaoPhi.VL, Ma = b.Ma, DonVi = b.DonVi };
                if (!oGia.TryGetValue(k, out var oE)) continue;
                int hVt = int.Parse(oE.Substring(oE.LastIndexOf('$') + 1), CultureInfo.InvariantCulture);
                ws.Cell(r, 1).Value = ++stt;
                ws.Cell(r, 2).Value = b.Ma;
                ws.Cell(r, 3).Value = b.Ten;
                ws.Cell(r, 4).Value = b.DonVi;
                ws.Cell(r, 5).FormulaA1 = $"{Q(SheetVatTu)}!$F${hVt}";
                ws.Cell(r, 6).FormulaA1 = oE;
                ws.Cell(r, 7).FormulaA1 = b.GiaHienHanh is double g ? g.ToString("0.##", CultureInfo.InvariantCulture) : $"F{r}";
                ws.Cell(r, 7).Style.Font.SetFontColor(MauNhap);
                ws.Cell(r, 8).FormulaA1 = $"G{r}-F{r}";
                ws.Cell(r, 9).FormulaA1 = $"ROUND(E{r}*H{r},0)";
                ws.Cell(r, 10).Value = b.GiaHienHanh != null ? b.NguonHienHanh : "không có giá kỳ hiện hành – giữ giá gốc";
                r++;
            }
            ws.Cell(r, 3).Value = "TỔNG CỘNG BÙ GIÁ VẬT LIỆU (CLVL)";
            ws.Cell(r, 9).FormulaA1 = r > 7 ? $"SUM(I7:I{r - 1})" : "0";
            ws.Range(r, 1, r, 10).Style.Font.SetBold().Fill.SetBackgroundColor(NenTieuDe);
            KeBang(ws, 7, r, 10);
            ws.Column(5).Style.NumberFormat.Format = FmKl;
            foreach (var c in new[] { 6, 7, 8, 9 }) ws.Column(c).Style.NumberFormat.Format = FmTien;
            Rong(ws, 6, 16, 44, 8, 14, 14, 14, 14, 16, 30);
            return $"{Q(SheetBuGia)}!$I${r}";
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
                ("Giá mẫu", kq.GiaMau.Count > 0
                    ? $"{CauHinhDuToanKt.TenTepGiaMau} nhúng sẵn, cho {kq.GiaMau.Count} vật tư: {string.Join(", ", kq.GiaMau)}. GIÁ MẪU ước định theo mặt bằng thị trường miền Bắc cuối 2026, trước thuế, đến chân công trình; KHÔNG phải công bố giá. Thay bằng công bố giá của Liên Sở Xây dựng – Tài chính tỉnh nơi xây dựng (chọn ở ô Bảng giá / --bang-gia) hoặc sửa ô tô vàng ở sheet '{SheetVatTu}'."
                    : "(không dùng)"),
                ("Đơn giá nhân công, ca máy", kq.NguonNcMay),
                ("Trát", $"dày {ch.HoanThien.TratDayMm} mm, vữa XM mác {ch.HoanThien.MacVuaTrat}"),
                ("Xây", $"vữa XM mác {ch.HoanThien.MacVuaXay}"),
                ("Bả/sơn", $"bả tường trong văn phòng: {(ch.HoanThien.BaTuongTrongVanPhong ? "có" : "không")}; bả tường xưởng: {(ch.HoanThien.BaTuongXuong ? "có" : "không")}; sơn mặt trong tường xưởng: {(ch.HoanThien.SonTuongXuong ? "có" : "không")}"),
                ("Ốp WC", $"cao {ch.HoanThien.OpWcCao} mm"),
                ("Trừ lỗ cửa", ch.HoanThien.Nguon),
                ("Nền", ch.Nen.Nguon),
                ("Mái", ch.Mai.Nguon),
                ("Tỷ lệ chi phí", ch.ChiPhi.Nguon),
                kq.ToanBo
                    ? ("Phạm vi", "Toàn bộ công trình: kết cấu (đào đắp hố móng, cọc, móng, giằng móng, cột/dầm/sàn BTCT, kết cấu thép khung, dầm cầu trục, ray, bu lông neo, xà gồ, giằng, sơn), kiến trúc (tường, hoàn thiện, nền, cửa), mái và bao che (tôn, cách nhiệt, lấy sáng, phụ kiện, vách, máng, ống). Trần và đèn các phòng khi mô hình có chọn trần. Chưa gồm: cơ điện ngoài đèn chiếu sáng, thiết bị cầu trục, cầu thang (kết cấu + hoàn thiện), giằng tường, lanh tô, san nền, vỉa hè, rãnh, ram dốc.")
                    : ("Phạm vi", "Chỉ phần kiến trúc. Chưa gồm: kết cấu (dùng --toanbo hoặc --phan ketcau), cầu thang, điện nước (trừ đèn chiếu sáng các phòng có trần), san nền, vỉa hè, rãnh, ram dốc."),
            };
            if (kq.ToanBo || kq.TenPhan == PhanDuToan.KetCau) dong.Insert(dong.Count - 1, ("Kết cấu", ch.KetCau.Nguon));
            if (kq.KyGoc.Length > 0) dong.Insert(3, ("Bù giá", $"Đơn giá theo giá kỳ gốc {kq.KyGoc}; bù chênh lệch vật liệu đến {kq.NguonGiaHienHanh} (sheet {SheetBuGia})."));
            foreach (var (ten, v) in kq.KiemTraCheo) dong.Add(("Đối chiếu bản vẽ", $"{ten}: {v.ToString("0.000", CultureInfo.InvariantCulture)}"));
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
