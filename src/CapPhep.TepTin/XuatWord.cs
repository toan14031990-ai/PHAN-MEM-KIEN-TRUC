using System;
using System.Linq;
using CapPhep.Core.BaoCao;
using CapPhep.Core.MoHinh;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CapPhep.TepTin
{
    /// <summary>Xuất kết quả phân loại ra Word (.docx): tóm tắt, bảng kết quả từng mục kèm căn cứ, danh mục hồ sơ.</summary>
    public static class XuatWord
    {
        public static void Ghi(KetQuaPhanLoai kq, string duongDan)
        {
            using var doc = WordprocessingDocument.Create(duongDan, WordprocessingDocumentType.Document);
            var main = doc.AddMainDocumentPart();
            main.Document = new Document(new Body());
            var body = main.Document.Body!;
            ThemKieu(main);

            body.Append(DoanVan("KẾT QUẢ PHÂN LOẠI HỒ SƠ DỰ ÁN ĐẦU TƯ XÂY DỰNG", dam: true, co: 32, giua: true));
            if (kq.HoSo.TenDuAn != "") body.Append(DoanVan(kq.HoSo.TenDuAn, dam: true, co: 26, giua: true));
            body.Append(DoanVan($"Ngày lập: {DateTime.Now:dd/MM/yyyy}", co: 22, giua: true, nghieng: true));

            body.Append(DoanVan("TÓM TẮT", dam: true, co: 26));
            foreach (var s in BaoCaoVanBan.TomTat(kq)) body.Append(DoanVan("• " + s, co: 24));
            foreach (var c in kq.CanhBao) body.Append(DoanVan("⚠ " + c, co: 24, mau: "C00000"));

            foreach (var n in kq.Nhom)
            {
                body.Append(DoanVan(n.Ten.ToUpperInvariant(), dam: true, co: 26));
                var bang = TaoBang(new[] { 2400, 3000, 2200, 3400 });
                bang.Append(Dong(true, "Nội dung", "Kết quả", "Căn cứ", "Diễn giải"));
                foreach (var d in n.Dong)
                    bang.Append(Dong(false, d.TieuDe, (d.MucDo == MucDo.CanhBao ? "⚠ " : "") + d.GiaTri, d.CanCu, d.GiaiThich));
                body.Append(bang);
                body.Append(DoanVan("", co: 12));
            }

            body.Append(DoanVan("DANH MỤC HỒ SƠ CẦN CHUẨN BỊ", dam: true, co: 26));
            foreach (var d in kq.DanhMucHoSo)
            {
                bool tieuDe = d.Length > 2 && char.IsUpper(d[0]) && d[1] == '.';
                body.Append(DoanVan(tieuDe ? d : "– " + d, dam: tieuDe, co: 24));
            }
            body.Append(DoanVan("Kết quả do phần mềm tự xác định để tham khảo; hạng nguy hiểm cháy nổ ghi \"gợi ý\" cần kỹ sư PCCC xác nhận. Đối chiếu văn bản hiện hành trước khi nộp hồ sơ.", co: 20, nghieng: true));

            body.Append(new SectionProperties(
                new PageSize { Width = 11906, Height = 16838 },
                new PageMargin { Top = 1134, Bottom = 1134, Left = 1701, Right = 851, Header = 567, Footer = 567 }));
            main.Document.Save();
        }

        private static void ThemKieu(MainDocumentPart main)
        {
            var sp = main.AddNewPart<StyleDefinitionsPart>();
            sp.Styles = new Styles(new DocDefaults(
                new RunPropertiesDefault(new RunPropertiesBaseStyle(
                    new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman", EastAsia = "Times New Roman" },
                    new FontSize { Val = "24" }, new Languages { Val = "vi-VN" })),
                new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(new SpacingBetweenLines { After = "60", Line = "276", LineRule = LineSpacingRuleValues.Auto }))));
        }

        private static Paragraph DoanVan(string chu, bool dam = false, int co = 24, bool giua = false, bool nghieng = false, string? mau = null)
        {
            var rp = new RunProperties(new FontSize { Val = co.ToString() });
            if (dam) rp.Append(new Bold());
            if (nghieng) rp.Append(new Italic());
            if (mau != null) rp.Append(new Color { Val = mau });
            var p = new Paragraph();
            if (giua) p.Append(new ParagraphProperties(new Justification { Val = JustificationValues.Center }));
            var r = new Run(rp);
            var dong = chu.Split('\n');
            for (int i = 0; i < dong.Length; i++)
            {
                if (i > 0) r.Append(new Break());
                r.Append(new Text(dong[i]) { Space = SpaceProcessingModeValues.Preserve });
            }
            p.Append(r);
            return p;
        }

        private static Table TaoBang(int[] rong)
        {
            var t = new Table();
            var vien = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 }, new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 }, new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 }, new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 });
            t.Append(new TableProperties(vien, new TableWidth { Type = TableWidthUnitValues.Dxa, Width = rong.Sum().ToString() }, new TableLayout { Type = TableLayoutValues.Fixed }));
            t.Append(new TableGrid(rong.Select(w => new GridColumn { Width = w.ToString() })));
            return t;
        }

        private static TableRow Dong(bool tieuDe, params string[] o)
        {
            var r = new TableRow();
            if (tieuDe) r.Append(new TableRowProperties(new TableHeader()));
            foreach (var s in o)
            {
                var c = new TableCell();
                var cp = new TableCellProperties();
                if (tieuDe) cp.Append(new Shading { Val = ShadingPatternValues.Clear, Fill = "D9E2F3" });
                c.Append(cp);
                c.Append(DoanVan(s ?? "", dam: tieuDe, co: 20));
                r.Append(c);
            }
            return r;
        }
    }
}
