using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace NhaXuong.DuToan.MoHinh.TienDo
{
    /// <summary>
    /// Ghi tiến độ ra Excel. Ngày bắt đầu, kết thúc, đường găng, biểu đồ ngang và nhân lực đều là công thức: sửa ngày khởi công, số tổ, số máy,
    /// hệ số năng suất hay ngày nghỉ (ô chữ xanh) thì cả bảng tự tính lại.
    /// </summary>
    public static class XuatTienDoExcel
    {
        public const string SheetTienDo = "Tien do";
        public const string SheetNangSuat = "To doi, nang suat";
        public const string SheetMay = "May moc";
        public const string SheetKhoiLuong = "Khoi luong";
        public const string SheetNghi = "Ngay nghi";
        public const string SheetLich = "Lich";
        public const string SheetGhiChu = "Ghi chu";

        private const string Font = "Times New Roman";
        private const int DongDau = 9, CotDau = 10;
        private const int DongNsDau = 6;
        private static readonly XLColor Xanh = XLColor.FromArgb(0, 0, 255);
        private static readonly XLColor NenTieuDe = XLColor.FromArgb(31, 56, 84);
        private static readonly XLColor NenNhom = XLColor.FromArgb(221, 230, 240);
        private static readonly XLColor NenNhap = XLColor.FromArgb(255, 250, 225);
        private static readonly XLColor MauViec = XLColor.FromArgb(58, 124, 190);
        private static readonly XLColor MauGang = XLColor.FromArgb(208, 52, 44);
        private static readonly XLColor MauNhom = XLColor.FromArgb(48, 60, 74);
        private static readonly XLColor MauNghi = XLColor.FromArgb(226, 229, 233);
        private static readonly XLColor MauNguoi = XLColor.FromArgb(120, 170, 120);
        private static readonly XLColor Vien = XLColor.FromArgb(196, 204, 212);

        private static string Q(string s) => "'" + s + "'!";
        private static string Cot(int c) => XLHelper.GetColumnLetterFromNumber(c);

        public static void Xuat(KetQuaTienDo kq, string duongDan)
        {
            _giaTri = new();
            using var wb = new XLWorkbook();
            wb.Style.Font.FontName = Font;
            wb.Style.Font.FontSize = 11;
            var td = wb.AddWorksheet(SheetTienDo);
            var ns = wb.AddWorksheet(SheetNangSuat);
            var may = wb.AddWorksheet(SheetMay);
            var kl = wb.AddWorksheet(SheetKhoiLuong);
            var nghi = wb.AddWorksheet(SheetNghi);
            var lich = wb.AddWorksheet(SheetLich);
            var gc = wb.AddWorksheet(SheetGhiChu);

            int soNgayLich = Math.Max(kq.SoNgayLich * 2, 730);
            GhiNghi(nghi, kq, out string vungNghi);
            GhiLich(lich, kq, soNgayLich, vungNghi);
            GhiNangSuat(ns, kq, soNgayLich);
            var dong = GhiTienDo(td, kq, soNgayLich);
            GhiMay(may, kq, dong);
            GhiKhoiLuong(kl, kq);
            GhiGhiChu(gc, kq);
            if (SongNguTienDo.Co) foreach (var ws in new[] { td, ns, may, kl, nghi, lich, gc }) SongNguTienDo.ThemVao(ws, kq.ThieuDich);
            td.SetTabActive();
            wb.CalculateMode = XLCalculateMode.Auto;
            wb.FullCalculationOnLoad = true;
            wb.SaveAs(duongDan);
            GhiGiaTriSan(duongDan);
        }

        // Giá trị đã tính của từng ô công thức, để xem được cả ở phần mềm không tự tính (xem trước, điện thoại). Không dùng bộ tính của ClosedXML vì
        // nó tràn ngăn xếp với chuỗi công thức dài.
        [ThreadStatic] private static Dictionary<(string Sheet, string O), object>? _giaTri;

        private static void Ct(IXLWorksheet ws, int d, int c, string congThuc, object giaTri)
        {
            ws.Cell(d, c).FormulaA1 = congThuc;
            _giaTri![(ws.Name, Cot(c) + d.ToString(CultureInfo.InvariantCulture))] = giaTri is DateTime n ? n.ToOADate() : giaTri;
        }

        private static void GhiGiaTriSan(string duongDan)
        {
            using var doc = SpreadsheetDocument.Open(duongDan, true);
            var wbp = doc.WorkbookPart!;
            foreach (var sheet in wbp.Workbook.Descendants<Sheet>())
            {
                var part = (WorksheetPart)wbp.GetPartById(sheet.Id!.Value!);
                foreach (var cell in part.Worksheet.Descendants<Cell>().Where(c => c.CellFormula != null))
                {
                    if (!_giaTri!.TryGetValue((sheet.Name!.Value!, cell.CellReference!.Value!), out var v)) continue;
                    cell.DataType = v is string ? CellValues.String : CellValues.Number;
                    cell.CellValue = new CellValue(Convert.ToString(v, CultureInfo.InvariantCulture)!);
                }
                part.Worksheet.Save();
            }
        }

        private static string OKhoiCong => Q(SheetTienDo) + "$C$4";
        private static string NgayLich(int n) => $"{Q(SheetLich)}$A$2:$A${n + 1}";
        private static string ThuTuLich(int n) => $"{Q(SheetLich)}$C$2:$C${n + 1}";

        private static void TieuDe(IXLWorksheet ws, string ten, string phu, int cot)
        {
            ws.Cell(1, 1).Value = ten;
            ws.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(15).Font.SetFontColor(NenTieuDe);
            ws.Cell(2, 1).Value = phu;
            ws.Cell(2, 1).Style.Font.SetItalic().Font.SetFontColor(XLColor.FromArgb(90, 100, 112));
            ws.Row(1).Height = 24;
            GopDich(ws, 1, 1, cot); GopDich(ws, 2, 1, cot);
        }

        /// <summary>Song ngữ: chữ dài nằm trong cột hẹp thì gộp các ô bên phải để hai thứ tiếng đủ chỗ xuống dòng.</summary>
        private static void GopDich(IXLWorksheet ws, int dong, int c1, int c2, int? dongCuoi = null)
        {
            if (!SongNguTienDo.Co || (c2 <= c1 && dongCuoi == null)) return;
            ws.Range(dong, c1, dongCuoi ?? dong, c2).Merge();
            ws.Cell(dong, c1).Style.Alignment.SetWrapText().Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        }

        private static void DauBang(IXLWorksheet ws, int dong, params string[] cot)
        {
            for (int i = 0; i < cot.Length; i++) ws.Cell(dong, i + 1).Value = cot[i];
            KieuDau(ws.Range(dong, 1, dong, cot.Length));
            ws.Row(dong).Height = 34;
        }

        private static void KieuDau(IXLRange r)
        {
            r.Style.Font.SetBold().Font.SetFontColor(XLColor.White).Fill.SetBackgroundColor(NenTieuDe)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetWrapText();
        }

        private static void Ke(IXLRange r)
        {
            r.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin).Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorderColor(Vien).Border.SetOutsideBorderColor(Vien);
        }

        private static void NhapTay(IXLStyle s) => s.Font.SetFontColor(Xanh).Fill.SetBackgroundColor(NenNhap);

        private static void GhiNghi(IXLWorksheet ws, KetQuaTienDo kq, out string vung)
        {
            TieuDe(ws, "NGÀY NGHỈ", "Thêm, bớt, sửa ngày ở cột A thì tiến độ tự tính lại. Nghỉ Tết của công trường là giả thiết.", 2);
            ws.Cell(3, 1).Value = "Làm chủ nhật (1 = có, 0 = nghỉ)";
            ws.Cell(3, 2).Value = kq.CauHinh.LamChuNhat ? 1 : 0;
            NhapTay(ws.Cell(3, 2).Style);
            ws.Cell(3, 2).CreateDataValidation().List("\"0,1\"");
            DauBang(ws, 5, "Ngày", "Dịp");
            int d = 6;
            foreach (var (n, ten) in kq.NgayNghi) { ws.Cell(d, 1).Value = n; ws.Cell(d, 2).Value = ten; d++; }
            int cuoi = d + 30;
            ws.Range(6, 1, cuoi, 1).Style.DateFormat.SetFormat("dd/MM/yyyy").Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            NhapTay(ws.Range(6, 1, cuoi, 2).Style);
            Ke(ws.Range(5, 1, cuoi, 2));
            ws.Column(1).Width = 30; ws.Column(2).Width = 30;
            ws.SheetView.FreezeRows(5);
            vung = $"{Q(SheetNghi)}$A$6:$A${cuoi}";
        }

        /// <summary>Mỗi ngày lịch một dòng: có làm việc không, là ngày làm việc thứ mấy kể từ khởi công.</summary>
        private static void GhiLich(IXLWorksheet ws, KetQuaTienDo kq, int n, string vungNghi)
        {
            ws.Cell(1, 1).Value = "Ngày"; ws.Cell(1, 2).Value = "Làm việc"; ws.Cell(1, 3).Value = "Ngày làm việc thứ";
            KieuDau(ws.Range(1, 1, 1, 3));
            int dem = 0;
            for (int i = 0; i < n; i++)
            {
                int r = i + 2;
                var ng = kq.KhoiCong.AddDays(i);
                int lam = kq.Lich.LamViec(ng) ? 1 : 0;
                dem += lam;
                Ct(ws, r, 1, i == 0 ? OKhoiCong : $"A{r - 1}+1", ng);
                Ct(ws, r, 2, $"IF(AND(OR(WEEKDAY(A{r},2)<7,{Q(SheetNghi)}$B$3=1),COUNTIF({vungNghi},A{r})=0),1,0)", lam);
                Ct(ws, r, 3, i == 0 ? "B2" : $"C{r - 1}+B{r}", dem);
            }
            ws.Range(2, 1, n + 1, 1).Style.DateFormat.SetFormat("dd/MM/yyyy");
            ws.Columns(1, 3).Width = 18;
            ws.SheetView.FreezeRows(1);
        }

        // Cột của sheet tổ đội.
        private const int NsCong = 5, NsNguoi = 7, NsTo = 8, NsCa = 9, NsMay = 11, NsHeSo = 12, NsAnDinh = 13, NsNgay = 14, NsTruoc = 15, NsBd = 16, NsKt = 17, NsMuon = 18, NsDuTru = 19;

        private static void GhiNangSuat(IXLWorksheet ws, KetQuaTienDo kq, int soNgayLich)
        {
            TieuDe(ws, "TỔ ĐỘI, MÁY VÀ NĂNG SUẤT", "Ô chữ xanh sửa được. Số ngày = lớn hơn trong hai số: công / (người × tổ × hệ số) và ca máy / (số máy × hệ số), làm tròn lên. Điền \"Ấn định ngày\" thì lấy đúng số đó.", 19);
            ws.Cell(3, 1).Value = "Số tổ, số người, số máy và hệ số năng suất là giả thiết ban đầu của phần mềm. Công và ca máy lấy theo định mức của phần dự toán.";
            ws.Cell(3, 1).Style.Font.SetFontColor(MauGang);
            GopDich(ws, 3, 1, 14);
            DauBang(ws, 5, "STT", "Công việc", "ĐVT", "Khối lượng", "Công", "Tổ đội", "Người mỗi tổ", "Số tổ", "Ca máy chính", "Máy chính", "Số máy", "Hệ số năng suất", "Ấn định ngày", "Số ngày",
                "Việc trước (KB: xong rồi làm; BB: bắt đầu sau; KK: xong sau)", "Ngày làm việc bắt đầu", "Ngày làm việc kết thúc", "Kết thúc muộn nhất", "Dự trữ (ngày)");
            var dong = kq.CongViec.ToDictionary(v => v, v => DongNsDau + v.Stt - 1);
            int dau = DongNsDau, cuoi = DongNsDau + kq.CongViec.Count - 1;
            string O(CongViecTienDo v, int c) => $"{Cot(c)}{dong[v]}";
            string Tre(LienKet l) => l.TyLe is double t
                ? $"MIN({O(l.Truoc, NsNgay)},MAX(1,ROUND({t.ToString(CultureInfo.InvariantCulture)}*{O(l.Truoc, NsNgay)},0)))" : l.Tre.ToString(CultureInfo.InvariantCulture);
            var sau = kq.CongViec.SelectMany(v => v.LienKet.Select(l => (V: v, L: l))).ToLookup(x => x.L.Truoc);
            foreach (var v in kq.CongViec)
            {
                int r = dong[v];
                ws.Cell(r, 1).Value = v.Stt;
                ws.Cell(r, 2).Value = v.Ten;
                if (v.KhoiLuong > 0) { ws.Cell(r, 3).Value = v.DonVi; ws.Cell(r, 4).Value = v.KhoiLuong; }
                if (v.Cong > 0) ws.Cell(r, NsCong).Value = v.Cong;
                ws.Cell(r, 6).Value = v.Ch.ToDoi;
                ws.Cell(r, NsNguoi).Value = v.Ch.NguoiMoiTo;
                ws.Cell(r, NsTo).Value = v.SoTo;
                if (v.Ch.MayChinh != null) { ws.Cell(r, NsCa).Value = v.CaMay; ws.Cell(r, 10).Value = v.Ch.MayChinh.Ten; ws.Cell(r, NsMay).Value = v.SoMay; NhapTay(ws.Cell(r, NsMay).Style); }
                ws.Cell(r, NsHeSo).Value = v.Ch.HeSoNangSuat;
                if (v.Ch.Ngay is int n) ws.Cell(r, NsAnDinh).Value = n;
                foreach (int c in new[] { NsNguoi, NsTo, NsHeSo, NsAnDinh }) NhapTay(ws.Cell(r, c).Style);
                string cong = $"{O(v, NsCong)}/({O(v, NsNguoi)}*{O(v, NsTo)}*{O(v, NsHeSo)})";
                string ca = v.Ch.MayChinh != null ? $",{O(v, NsCa)}/({O(v, NsMay)}*{O(v, NsHeSo)})" : "";
                Ct(ws, r, NsNgay, $"IF({O(v, NsAnDinh)}>0,{O(v, NsAnDinh)},MAX(1,ROUNDUP(ROUND(MAX({cong}{ca}),6),0)))", v.SoNgay);
                ws.Cell(r, NsTruoc).Value = string.Join("; ", v.LienKet.OrderBy(l => l.Truoc.Stt).Select(l => MaNoi(l)));
                var bd = v.LienKet.Select(l => l.Kieu switch
                {
                    KieuNoi.KetThucBatDau => $"{O(l.Truoc, NsKt)}+1+{Tre(l)}",
                    KieuNoi.BatDauBatDau => $"{O(l.Truoc, NsBd)}+{Tre(l)}",
                    _ => $"{O(l.Truoc, NsKt)}+{Tre(l)}-{O(v, NsNgay)}+1",
                }).ToList();
                Ct(ws, r, NsBd, $"MAX({string.Join(",", bd.Prepend("1"))})", v.BatDau);
                Ct(ws, r, NsKt, $"{O(v, NsBd)}+{O(v, NsNgay)}-1", v.KetThuc);
                var muon = sau[v].Select(x => x.L.Kieu switch
                {
                    KieuNoi.KetThucBatDau => $"{O(x.V, NsMuon)}-{O(x.V, NsNgay)}-{Tre(x.L)}",
                    KieuNoi.BatDauBatDau => $"{O(x.V, NsMuon)}-{O(x.V, NsNgay)}-{Tre(x.L)}+{O(v, NsNgay)}",
                    _ => $"{O(x.V, NsMuon)}-{Tre(x.L)}",
                });
                Ct(ws, r, NsMuon, $"MIN({string.Join(",", muon.Prepend($"MAX(${Cot(NsKt)}${dau}:${Cot(NsKt)}${cuoi})"))})", v.KetThucMuonNhat);
                Ct(ws, r, NsDuTru, $"{O(v, NsMuon)}-{O(v, NsKt)}", v.DuTru);
            }
            Ke(ws.Range(5, 1, cuoi, 19));
            ws.Range(dau, 4, cuoi, 5).Style.NumberFormat.Format = "#,##0.0";
            ws.Range(dau, NsCa, cuoi, NsCa).Style.NumberFormat.Format = "#,##0.0";
            foreach (int c in new[] { 1, 3, NsNguoi, NsTo, NsMay, NsHeSo, NsAnDinh, NsNgay, NsBd, NsKt, NsMuon, NsDuTru }) ws.Range(dau, c, cuoi, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range(dau, NsNgay, cuoi, NsNgay).Style.Font.SetBold();
            ws.Range(dau, 1, cuoi, 19).AddConditionalFormat().WhenIsTrue($"AND(${Cot(NsDuTru)}{dau}=0,COLUMN()={NsDuTru})").Font.SetFontColor(MauGang).Font.SetBold();
            double[] w = { 6, 52, 8, 12, 10, 22, 9, 7, 9, 22, 8, 9, 9, 8, 40, 11, 11, 11, 9 };
            for (int i = 0; i < w.Length; i++) ws.Column(i + 1).Width = w[i];
            ws.Row(5).Height = 50;
            ws.SheetView.Freeze(5, 2);
            Trang(ws, 5);
        }

        internal static string MaNoi(LienKet l)
        {
            string ma = l.Kieu switch { KieuNoi.KetThucBatDau => "KB", KieuNoi.BatDauBatDau => "BB", _ => "KK" };
            string tre = l.TyLe is double t ? $"+{t * 100:0}%" : l.Tre != 0 ? $"+{l.Tre}" : "";
            return l.Truoc.Stt.ToString(CultureInfo.InvariantCulture) + ma + tre;
        }

        private static Dictionary<CongViecTienDo, int> GhiTienDo(IXLWorksheet ws, KetQuaTienDo kq, int soNgayLich)
        {
            var dong = new Dictionary<CongViecTienDo, int>();
            string ngayL = NgayLich(soNgayLich), thuTuL = ThuTuLich(soNgayLich);
            TieuDe(ws, "TIẾN ĐỘ THI CÔNG", kq.TenCongTrinh + (kq.DiaDiem.Length > 0 ? " – " + kq.DiaDiem : ""), 9);
            ws.Cell(4, 1).Value = "Ngày khởi công"; ws.Cell(4, 3).Value = kq.KhoiCong;
            NhapTay(ws.Cell(4, 3).Style);
            ws.Cell(5, 1).Value = "Ngày hoàn thành";
            ws.Cell(6, 1).Value = "Tổng thời gian";
            ws.Cell(4, 5).Value = "Nhân lực cao nhất";
            for (int i = 4; i <= 6; i++) GopDich(ws, i, 1, 2);
            GopDich(ws, 4, 5, 6); GopDich(ws, 4, 7, 8);
            ws.Range("A4:A6").Style.Font.SetBold();
            ws.Cell(4, 5).Style.Font.SetBold();
            ws.Range("C4:C5").Style.DateFormat.SetFormat("dd/MM/yyyy").Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            string[] dau = { "STT", "Công việc", "ĐVT", "Khối lượng", "Số ngày", "Bắt đầu", "Kết thúc", "Người mỗi ngày", "Máy, giàn giáo" };
            for (int i = 0; i < dau.Length; i++) { ws.Cell(7, i + 1).Value = dau[i]; ws.Range(7, i + 1, 8, i + 1).Merge(); }

            // Biểu đồ: mỗi cột một ngày, bắt đầu từ thứ Hai của tuần khởi công, dư 3 tuần để khi kéo dài vẫn thấy.
            int soTuan = ((kq.HoanThanh - kq.KhoiCong).Days + 7) / 7 + 3, soCot = soTuan * 7, cotCuoi = CotDau + soCot - 1;
            int r = DongDau;
            var gd = new List<(string Ten, int Dong, int Tu, int Den)>();
            foreach (var g in kq.CauHinh.GiaiDoan)
            {
                var ds = kq.CongViec.Where(v => v.Ch.GiaiDoan == g.Ma).ToList();
                if (ds.Count == 0) continue;
                int dg = r++;
                foreach (var v in ds) dong[v] = r++;
                gd.Add((g.Ten, dg, dg + 1, r - 1));
            }
            int cuoi = r - 1;
            string P(int c) => $"${Cot(c)}${DongDau}:${Cot(c)}${cuoi}";
            foreach (var (ten, dg, tu, den) in gd)
            {
                var con = kq.CongViec.Where(v => dong[v] >= tu && dong[v] <= den).ToList();
                ws.Cell(dg, 2).Value = ten;
                Ct(ws, dg, 6, $"MIN(F{tu}:F{den})", con.Min(v => v.NgayBatDau));
                Ct(ws, dg, 7, $"MAX(G{tu}:G{den})", con.Max(v => v.NgayKetThuc));
                Ct(ws, dg, 5, $"INDEX({thuTuL},G{dg}-$C$4+1)-INDEX({thuTuL},F{dg}-$C$4+1)+1", con.Max(v => v.KetThuc) - con.Min(v => v.BatDau) + 1);
                ws.Range(dg, 1, dg, 9).Style.Font.SetBold().Fill.SetBackgroundColor(NenNhom);
            }
            foreach (var kv in dong)
            {
                var v = kv.Key; int d = kv.Value; string n = $"{Q(SheetNangSuat)}";
                int e = DongNsDau + v.Stt - 1;
                ws.Cell(d, 1).Value = v.Stt;
                ws.Cell(d, 2).Value = v.Ten;
                if (v.KhoiLuong > 0) { ws.Cell(d, 3).Value = v.DonVi; ws.Cell(d, 4).Value = v.KhoiLuong; }
                Ct(ws, d, 5, $"{n}{Cot(NsNgay)}{e}", v.SoNgay);
                Ct(ws, d, 6, $"INDEX({ngayL},MATCH({n}{Cot(NsBd)}{e},{thuTuL},0))", v.NgayBatDau);
                Ct(ws, d, 7, $"INDEX({ngayL},MATCH({n}{Cot(NsKt)}{e},{thuTuL},0))", v.NgayKetThuc);
                Ct(ws, d, 8, $"{n}{Cot(NsNguoi)}{e}*{n}{Cot(NsTo)}{e}", v.Nguoi);
                ws.Cell(d, 9).Value = string.Join(", ", v.May().Select(m => m.SoLuong > 1 ? $"{m.SoLuong} {ChuThuong(m.Ten)}" : ChuThuong(m.Ten)));
                ws.Cell(d, 2).Style.Alignment.SetIndent(1);
            }
            // Nhân lực công trường không tính việc làm tại nhà máy. Hai cột phụ ẩn sau biểu đồ.
            int cotNguoi = cotCuoi + 2, cotGang = cotCuoi + 3;
            ws.Cell(8, cotNguoi).Value = "Người tại công trường"; ws.Cell(8, cotGang).Value = "Dự trữ";
            foreach (var kv in dong)
            {
                if (kv.Key.Ch.TaiXuong) ws.Cell(kv.Value, cotNguoi).Value = 0; else Ct(ws, kv.Value, cotNguoi, $"H{kv.Value}", kv.Key.Nguoi);
                Ct(ws, kv.Value, cotGang, $"{Q(SheetNangSuat)}{Cot(NsDuTru)}{DongNsDau + kv.Key.Stt - 1}", kv.Key.DuTru);
            }
            ws.Columns(cotNguoi, cotGang).Hide();
            Ct(ws, 5, 3, $"MAX({P(7)})", kq.HoanThanh);
            Ct(ws, 6, 3, "C5-C4+1", kq.SoNgayLich);
            ws.Cell(6, 3).Style.NumberFormat.SetFormat($"0\" {SongNguTienDo.DonVi("ngày", "天", "days", "일")}\"").Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            var dauTuan = kq.KhoiCong.AddDays(-(((int)kq.KhoiCong.DayOfWeek + 6) % 7));
            DateTime Dau(int t) => dauTuan.AddDays(t * 7);
            var nguoi = Enumerable.Range(0, soCot).Select(i => kq.NhanLucNgay(dauTuan.AddDays(i))).ToList();

            // Đầu cột ngày: dòng 6 tháng, dòng 7 tuần, dòng 8 ngày đầu tuần.
            for (int i = 0; i < soCot; i++)
            {
                int c = CotDau + i;
                Ct(ws, DongDau - 1, c, i == 0 ? "$C$4-WEEKDAY($C$4,2)+1" : $"{Cot(c - 1)}8+1", dauTuan.AddDays(i));
            }
            ws.Range(8, CotDau, 8, cotCuoi).Style.NumberFormat.SetFormat(";;;");
            int dongThang = SongNguTienDo.Co ? 5 : 6; // song ngữ: tháng tiếng Việt ở dòng 5, bản dịch ở dòng 6
            for (int t = 0; t < soTuan; t++)
            {
                int c = CotDau + t * 7;
                string o = Cot(c) + "8";
                Ct(ws, dongThang, c, t == 0 ? $"\"Tháng \"&MONTH({o})&\"/\"&YEAR({o})" : $"IF(MONTH({o})<>MONTH({Cot(c - 7)}8),\"Tháng \"&MONTH({o})&\"/\"&YEAR({o}),\"\")", t == 0 || Dau(t).Month != Dau(t - 1).Month ? $"Tháng {Dau(t).Month}/{Dau(t).Year}" : "");
                if (SongNguTienDo.Co) Ct(ws, 6, c, t == 0 ? SongNguTienDo.CongThucThang(o) : $"IF(MONTH({o})<>MONTH({Cot(c - 7)}8),{SongNguTienDo.CongThucThang(o)},\"\")", t == 0 || Dau(t).Month != Dau(t - 1).Month ? SongNguTienDo.Thang(Dau(t)) : "");
                Ct(ws, 7, c, $"TEXT(DAY({o}),\"00\")&\"/\"&TEXT(MONTH({o}),\"00\")", Dau(t).ToString("dd/MM", CultureInfo.InvariantCulture));
                ws.Range(7, c, 7, c + 6).Merge();
                ws.Range(7, c, cuoi + 14, c).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetLeftBorderColor(Vien);
            }
            ws.Range(dongThang, CotDau, 6, cotCuoi).Style.Font.SetBold().Font.SetFontColor(NenTieuDe).Font.SetFontSize(10);
            if (SongNguTienDo.Co) ws.Range(6, CotDau, 6, cotCuoi).Style.Font.SetFontName(Core.SongNgu.NgonNgu.PhongChu(Core.SongNgu.NgonNgu.DangDung)).Font.SetFontSize(9);
            KieuDau(ws.Range(7, 1, 8, 9));
            KieuDau(ws.Range(7, CotDau, 7, cotCuoi));
            ws.Range(7, CotDau, 7, cotCuoi).Style.Font.SetFontSize(8).Alignment.SetWrapText(false);
            ws.Row(8).Height = 6; ws.Row(7).Height = 28;

            // Thanh công việc bằng định dạng có điều kiện.
            string cd = Cot(CotDau) + "$8";
            string trong(int d) => $"{cd}>=$F{d},{cd}<=$G{d}";
            foreach (var (_, dg, _, _) in gd) ws.Range(dg, CotDau, dg, cotCuoi).AddConditionalFormat().WhenIsTrue($"AND({trong(dg)})").Fill.SetBackgroundColor(MauNhom);
            foreach (var (_, dg, tu, den) in gd)
            {
                var vung = ws.Range(tu, CotDau, den, cotCuoi);
                vung.AddConditionalFormat().WhenIsTrue($"AND({trong(tu)},${Cot(cotGang)}{tu}<=0)").Fill.SetBackgroundColor(MauGang);
                vung.AddConditionalFormat().WhenIsTrue($"AND({trong(tu)})").Fill.SetBackgroundColor(MauViec);
            }

            // Nhân lực từng ngày + biểu đồ cột dưới bảng.
            int dn = cuoi + 1, muc = 10;
            ws.Cell(dn, 2).Value = "Nhân lực công trường mỗi ngày (người)";
            for (int i = 0; i < soCot; i++)
            {
                string c = Cot(CotDau + i);
                Ct(ws, dn, CotDau + i, $"IF({c}$8<$C$4,0,IF(INDEX({Q(SheetLich)}$B$2:$B${soNgayLich + 1},{c}$8-$C$4+1)=0,0,SUMIFS({P(cotNguoi)},{P(6)},\"<=\"&{c}$8,{P(7)},\">=\"&{c}$8)))", nguoi[i]);
            }
            ws.Range(dn, CotDau, dn, cotCuoi).Style.NumberFormat.SetFormat(";;;");
            Ct(ws, 4, 7, $"MAX({Cot(CotDau)}{dn}:{Cot(cotCuoi)}{dn})", nguoi.Max());
            ws.Cell(4, 7).Style.NumberFormat.SetFormat($"0\" {SongNguTienDo.DonVi("người", "人", "persons", "명")}\"").Font.SetBold();
            ws.Cell(5, 5).Value = "Thanh đỏ: việc găng, chậm một ngày là cả công trình chậm. Thanh xanh: việc còn ngày dự trữ. Nền xám: ngày nghỉ.";
            ws.Cell(5, 5).Style.Font.SetItalic();
            GopDich(ws, 5, 5, 9, 6);
            for (int k = 0; k < muc; k++)
            {
                int d = dn + 1 + k;
                Ct(ws, d, 8, $"ROUNDUP($G$4/{muc},0)*{muc - k}", (int)Math.Ceiling(nguoi.Max() / (double)muc) * (muc - k));
                ws.Cell(d, 8).Style.Font.SetFontSize(8).Font.SetFontColor(XLColor.FromArgb(90, 100, 112)).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                ws.Row(d).Height = 9;
            }
            var cn = ws.Range(dn + 1, CotDau, dn + muc, cotCuoi);
            cn.AddConditionalFormat().WhenIsTrue($"{Cot(CotDau)}${dn}>$H{dn + 1}-$H${dn + muc}").Fill.SetBackgroundColor(MauNguoi);
            for (int t = 0; t < soTuan; t++)
            {
                int c = CotDau + t * 7, d = dn + muc + 1;
                Ct(ws, d, c, $"MAX({Cot(c)}{dn}:{Cot(c + 6)}{dn})", nguoi.Skip(t * 7).Take(7).Max());
                ws.Range(d, c, d, c + 6).Merge();
                ws.Cell(d, c).Style.NumberFormat.SetFormat("0;;").Font.SetFontSize(8).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            }
            ws.Cell(dn + muc + 1, 2).Value = "Cao nhất trong tuần (người)";
            ws.Range(dn, 2, dn + muc + 1, 2).Style.Font.SetBold();

            // Ngày nghỉ tô xám sau cùng nên thanh công việc nằm trên.
            ws.Range(DongDau, CotDau, cuoi, cotCuoi).AddConditionalFormat()
                .WhenIsTrue($"IF({cd}<$C$4,TRUE,INDEX({Q(SheetLich)}$B$2:$B${soNgayLich + 1},{cd}-$C$4+1)=0)").Fill.SetBackgroundColor(MauNghi);

            var bang = ws.Range(7, 1, cuoi, 9);
            Ke(bang);
            ws.Range(DongDau, 1, cuoi, cotCuoi).Style.Border.SetBottomBorder(XLBorderStyleValues.Hair).Border.SetBottomBorderColor(Vien);
            ws.Range(DongDau, 1, cuoi, 9).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            ws.Range(DongDau, 4, cuoi, 4).Style.NumberFormat.Format = "#,##0.0";
            ws.Range(DongDau, 6, cuoi, 7).Style.DateFormat.SetFormat("dd/MM/yyyy");
            foreach (int c in new[] { 1, 3, 5, 6, 7, 8 }) ws.Range(DongDau, c, cuoi, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range(DongDau, 9, cuoi, 9).Style.Alignment.SetWrapText().Font.SetFontSize(9);
            double[] w = { 5, 50, SongNguTienDo.Co ? 17 : 12, 11, 8, 12, 12, 9, 40 };
            for (int i = 0; i < w.Length; i++) ws.Column(i + 1).Width = w[i];
            ws.Columns(CotDau, cotCuoi).Width = 0.9;
            foreach (int d in dong.Values) ws.Row(d).Height = ws.Cell(d, 9).GetString().Length > 48 ? 26 : 18;
            foreach (var g in gd) ws.Row(g.Dong).Height = 18;
            ws.SheetView.Freeze(8, 2);
            ws.ShowGridLines = false;

            ws.PageSetup.PaperSize = XLPaperSize.A3Paper;
            ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            ws.PageSetup.FitToPages(1, 0);
            ws.PageSetup.SetRowsToRepeatAtTop(dongThang, 8);
            ws.PageSetup.PrintAreas.Add(1, 1, dn + muc + 1, cotCuoi);
            ws.PageSetup.Margins.SetLeft(0.4).SetRight(0.4).SetTop(0.4).SetBottom(0.4);
            return dong;
        }

        private static string ChuThuong(string s) => s.Length > 1 && char.IsUpper(s[0]) && !char.IsUpper(s[1]) ? char.ToLower(s[0], CultureInfo.InvariantCulture) + s.Substring(1) : s;

        private static void GhiMay(IXLWorksheet ws, KetQuaTienDo kq, Dictionary<CongViecTienDo, int> dong)
        {
            TieuDe(ws, "MÁY MÓC, CẨU, GIÀN GIÁO", "Ngày lấy từ sheet tiến độ. Số máy chính sửa ở sheet tổ đội; máy đi kèm là giả thiết, sửa thẳng ở đây.", 6);
            DauBang(ws, 4, "Máy, thiết bị", "Dùng cho công việc", "Số lượng", "Từ ngày", "Đến ngày", "Số ngày làm việc");
            int r = 5;
            foreach (var g in kq.CongViec.SelectMany(v => v.May().Select(m => (V: v, m.Ten, m.SoLuong))).GroupBy(x => x.Ten).OrderBy(g => g.Min(x => x.V.BatDau)))
            {
                int d = r++, tu = r;
                foreach (var x in g.OrderBy(x => x.V.BatDau))
                {
                    int t = dong[x.V];
                    ws.Cell(r, 2).Value = x.V.Ten;
                    if (x.V.Ch.MayChinh?.Ten == x.Ten) Ct(ws, r, 3, $"{Q(SheetNangSuat)}{Cot(NsMay)}{DongNsDau + x.V.Stt - 1}", x.SoLuong);
                    else { ws.Cell(r, 3).Value = x.SoLuong; NhapTay(ws.Cell(r, 3).Style); }
                    Ct(ws, r, 4, $"{Q(SheetTienDo)}F{t}", x.V.NgayBatDau); Ct(ws, r, 5, $"{Q(SheetTienDo)}G{t}", x.V.NgayKetThuc); Ct(ws, r, 6, $"{Q(SheetTienDo)}E{t}", x.V.SoNgay);
                    r++;
                }
                ws.Cell(d, 1).Value = g.Key;
                ws.Cell(d, 2).Value = "Cả công trình (số lượng lớn nhất của một việc)";
                Ct(ws, d, 3, $"MAX(C{tu}:C{r - 1})", g.Max(x => x.SoLuong)); Ct(ws, d, 4, $"MIN(D{tu}:D{r - 1})", g.Min(x => x.V.NgayBatDau)); Ct(ws, d, 5, $"MAX(E{tu}:E{r - 1})", g.Max(x => x.V.NgayKetThuc));
                ws.Range(d, 1, d, 6).Style.Font.SetBold().Fill.SetBackgroundColor(NenNhom);
            }
            Ke(ws.Range(4, 1, r - 1, 6));
            ws.Range(5, 4, r - 1, 5).Style.DateFormat.SetFormat("dd/MM/yyyy");
            ws.Range(5, 3, r - 1, 6).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            double[] w = { 32, 56, 10, 13, 13, 12 };
            for (int i = 0; i < w.Length; i++) ws.Column(i + 1).Width = w[i];
            ws.SheetView.FreezeRows(4);
            Trang(ws, 4);
        }

        private static void GhiKhoiLuong(IXLWorksheet ws, KetQuaTienDo kq)
        {
            TieuDe(ws, "KHỐI LƯỢNG CỦA TỪNG CÔNG VIỆC", "Lấy từ phần dự toán của cùng mô hình. Mỗi dòng dự toán nằm ở đúng một chỗ, hoặc được chia theo tầng.", 7);
            DauBang(ws, 4, "Công việc", "Mã định mức", "Dòng dự toán", "ĐVT", "Khối lượng", "Công", "Ghi chú");
            int r = 5;
            foreach (var g in kq.KhoiLuong.GroupBy(k => k.CongViec).OrderBy(g => g.Key.Stt))
                foreach (var k in g)
                {
                    ws.Cell(r, 1).Value = $"{g.Key.Stt}. {g.Key.Ten}";
                    ws.Cell(r, 2).Value = k.Dong.Ma?.MaHieu ?? "";
                    ws.Cell(r, 3).Value = k.Dong.KhoiLuong.MoTa;
                    ws.Cell(r, 4).Value = k.Dong.KhoiLuong.DonVi;
                    ws.Cell(r, 5).Value = Math.Round(k.KhoiLuong, 3);
                    ws.Cell(r, 6).Value = Math.Round(k.Cong, 2);
                    if (k.CongGiaThiet) { ws.Cell(r, 7).Value = "Công giả thiết, định mức không có nhân công"; ws.Cell(r, 7).Style.Font.SetFontColor(MauGang); }
                    r++;
                }
            Ke(ws.Range(4, 1, r - 1, 7));
            ws.Range(5, 5, r - 1, 6).Style.NumberFormat.Format = "#,##0.00";
            ws.Range(5, 1, r - 1, 7).Style.Alignment.SetWrapText().Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            ws.Range(4, 1, r - 1, 7).SetAutoFilter();
            double[] w = { 44, 18, 70, 9, 13, 11, 28 };
            for (int i = 0; i < w.Length; i++) ws.Column(i + 1).Width = w[i];
            ws.SheetView.FreezeRows(4);
            Trang(ws, 4);
        }

        private static void GhiGhiChu(IXLWorksheet ws, KetQuaTienDo kq)
        {
            TieuDe(ws, "GHI CHÚ", "", 1);
            var ds = new List<string>
            {
                kq.CauHinh.GhiChu,
                "Trình tự và khoảng gối đầu giữa các việc là giả thiết. Các khoảng chờ bê tông đủ cường độ tính bằng ngày làm việc, kỹ thuật thi công kiểm tra lại theo kết quả nén mẫu.",
                "Cơ điện, PCCC, chuẩn bị, giàn giáo, sân đường, vệ sinh, nghiệm thu chưa có khối lượng trong mô hình: công tính theo diện tích hoặc ấn định số ngày.",
                "Phần việc nhiều tầng: dòng khối lượng có ghi tầng thì xếp theo tầng, dòng không ghi thì chia đều các tầng.",
                "Chưa xét giới hạn nhân lực: các việc làm cùng lúc cộng dồn số người. Muốn giảm đỉnh nhân lực thì giảm số tổ của việc còn ngày dự trữ.",
                "Ngày nghỉ bù khi lễ trùng chủ nhật chưa tính.",
            };
            ds.AddRange(kq.CanhBao);
            for (int i = 0; i < ds.Count; i++) { ws.Cell(i + 3, 1).Value = $"{i + 1}. {ds[i]}"; ws.Cell(i + 3, 1).Style.Alignment.SetWrapText(); }
            ws.Column(1).Width = 120;
        }

        private static void Trang(IXLWorksheet ws, int dongDau)
        {
            ws.PageSetup.PaperSize = XLPaperSize.A3Paper;
            ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            ws.PageSetup.FitToPages(1, 0);
            ws.PageSetup.SetRowsToRepeatAtTop(dongDau, dongDau);
        }
    }
}
