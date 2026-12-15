using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CapPhep.TepTin
{
    /// <summary>
    /// Trình soạn văn bản hành chính khổ A4 (Times New Roman 13) cho bộ hồ sơ.
    /// Chữ đánh dấu trong chuỗi:
    ///   «…» = thông tin phần mềm tự điền → chữ ĐỎ để người dùng kiểm tra;
    ///   ‹…› = ô còn thiếu → nền VÀNG để điền tay;
    ///   ⟦…⟧ = chữ đậm;  ⟨…⟩ = chữ nghiêng.
    /// </summary>
    public sealed class VanBanWord : IDisposable
    {
        public const string MauDo = "C00000";
        private readonly WordprocessingDocument _doc;
        private readonly Body _body;

        public VanBanWord(string duongDan)
        {
            _doc = WordprocessingDocument.Create(duongDan, WordprocessingDocumentType.Document);
            var main = _doc.AddMainDocumentPart();
            main.Document = new Document(new Body());
            _body = main.Document.Body!;
            var sp = main.AddNewPart<StyleDefinitionsPart>();
            sp.Styles = new Styles(new DocDefaults(
                new RunPropertiesDefault(new RunPropertiesBaseStyle(
                    new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman", EastAsia = "Times New Roman" },
                    new FontSize { Val = "26" }, new FontSizeComplexScript { Val = "26" }, new Languages { Val = "vi-VN" })),
                new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(
                    new SpacingBetweenLines { Before = "0", After = "80", Line = "288", LineRule = LineSpacingRuleValues.Auto }))));
        }

        /// <summary>Giá trị đã điền (đỏ) hoặc ô thiếu (vàng) khi trống.</summary>
        public static string D(string? giaTri, string khiThieu)
            => string.IsNullOrWhiteSpace(giaTri) ? "‹" + Sach(khiThieu) + "›" : "«" + Sach(giaTri!.Trim()) + "»";

        /// <summary>Ô thiếu (vàng).</summary>
        public static string T(string goiY) => "‹" + Sach(goiY) + "›";

        public static string Sach(string s) => new string(s.Where(c => "«»‹›⟦⟧⟨⟩".IndexOf(c) < 0).ToArray());

        public enum Can { Deu, Trai, Giua, Phai }

        /// <summary>Đoạn văn có đánh dấu.</summary>
        public Paragraph P(string chu, Can can = Can.Deu, int co = 26, bool dam = false, bool nghieng = false, int thutDau = 567, int sau = 80, bool giuVoiSau = false)
        {
            var p = TaoDoan(chu, can, co, dam, nghieng, thutDau, sau, giuVoiSau);
            _body.Append(p);
            return p;
        }

        public void Trong(int co = 12) => P("", co: co, thutDau: 0, sau: 0);

        public void TieuDe(string chu, int co = 28) => P(chu, Can.Giua, co, dam: true, thutDau: 0, sau: 40, giuVoiSau: true);

        public void Muc(string chu, int co = 26) => P(chu, Can.Trai, co, dam: true, thutDau: 0, sau: 60, giuVoiSau: true);

        /// <summary>Đầu văn bản 2 cột: trái (tên cơ quan, số, trích yếu) – phải (Quốc hiệu, tiêu ngữ, địa danh ngày tháng).</summary>
        public void DauVanBan(IEnumerable<string> trai, string diaDanhNgay, bool coTrai = true)
        {
            var t = BangKhongVien(new[] { 3900, 5500 });
            var c1 = new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "3900" }));
            if (coTrai) foreach (var d in trai) c1.Append(TaoDoan(d, Can.Giua, 26, false, false, 0, 0, false));
            else c1.Append(new Paragraph());
            var c2 = new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "5500" }));
            c2.Append(TaoDoan("⟦CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM⟧", Can.Giua, 24, false, false, 0, 0, false));
            c2.Append(TaoDoan("⟦Độc lập - Tự do - Hạnh phúc⟧", Can.Giua, 26, false, false, 0, 0, false));
            c2.Append(TaoDoan("_______________________", Can.Giua, 20, false, false, 0, 60, false));
            c2.Append(TaoDoan("⟨" + diaDanhNgay + "⟩", Can.Giua, 26, false, false, 0, 0, false));
            t.Append(new TableRow(c1, c2));
            _body.Append(t);
            Trong();
        }

        /// <summary>Quốc hiệu giữa trang (đơn, không có cơ quan ban hành).</summary>
        public void QuocHieuGiua()
        {
            P("⟦CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM⟧", Can.Giua, 26, thutDau: 0, sau: 0);
            P("⟦Độc lập - Tự do - Hạnh phúc⟧", Can.Giua, 28, thutDau: 0, sau: 0);
            P("_______________________", Can.Giua, 20, thutDau: 0, sau: 120);
        }

        /// <summary>Khối nơi nhận (trái) – chữ ký (phải).</summary>
        public void KyTen(IEnumerable<string> noiNhan, IEnumerable<string> ky)
        {
            Trong();
            var t = BangKhongVien(new[] { 4300, 5100 });
            var c1 = new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "4300" }));
            var nn = noiNhan.ToList();
            if (nn.Count == 0) c1.Append(new Paragraph());
            foreach (var d in nn) c1.Append(TaoDoan(d, Can.Trai, 22, false, false, 0, 0, false));
            var c2 = new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "5100" }));
            foreach (var d in ky) c2.Append(TaoDoan(d, Can.Giua, 26, false, false, 0, 0, false));
            t.Append(new TableRow(c1, c2));
            _body.Append(t);
        }

        /// <summary>Bảng có viền; dòng đầu là tiêu đề.</summary>
        public void Bang(int[] rong, IEnumerable<string[]> dong, int co = 22)
        {
            var t = new Table();
            var vien = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 }, new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 }, new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 }, new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 });
            t.Append(new TableProperties(vien, new TableWidth { Type = TableWidthUnitValues.Dxa, Width = rong.Sum().ToString() }, new TableLayout { Type = TableLayoutValues.Fixed }));
            t.Append(new TableGrid(rong.Select(w => new GridColumn { Width = w.ToString() })));
            bool dau = true;
            foreach (var d in dong)
            {
                var r = new TableRow();
                if (dau) r.Append(new TableRowProperties(new TableHeader()));
                for (int i = 0; i < rong.Length; i++)
                {
                    var cp = new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = rong[i].ToString() });
                    if (dau) cp.Append(new Shading { Val = ShadingPatternValues.Clear, Fill = "D9E2F3" });
                    var c = new TableCell(cp);
                    c.Append(TaoDoan(i < d.Length ? d[i] : "", dau ? Can.Giua : Can.Trai, co, dau, false, 0, 0, false));
                    r.Append(c);
                }
                t.Append(r);
                dau = false;
            }
            _body.Append(t);
            Trong(8);
        }

        /// <summary>Bảng danh mục hồ sơ theo mẫu anh Toản: dòng đầu gộp là tên bộ hồ sơ, rồi STT | TÊN HỒ SƠ | PHIÊN BẢN | GHI CHÚ.</summary>
        public void BangDanhMuc(string tieuDe, IEnumerable<string[]> dong)
        {
            int[] rong = { 760, 4900, 1900, 2140 };
            var t = new Table();
            var vien = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 6 }, new BottomBorder { Val = BorderValues.Single, Size = 6 },
                new LeftBorder { Val = BorderValues.Single, Size = 6 }, new RightBorder { Val = BorderValues.Single, Size = 6 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 }, new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 });
            t.Append(new TableProperties(vien, new TableWidth { Type = TableWidthUnitValues.Dxa, Width = rong.Sum().ToString() }, new TableLayout { Type = TableLayoutValues.Fixed }));
            t.Append(new TableGrid(rong.Select(w => new GridColumn { Width = w.ToString() })));
            var r0 = new TableRow(new TableRowProperties(new TableHeader()));
            r0.Append(new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = rong.Sum().ToString() }, new GridSpan { Val = 4 }),
                TaoDoan("⟦" + tieuDe + "⟧", Can.Giua, 32, false, false, 0, 60, false)));
            t.Append(r0);
            var r1 = new TableRow(new TableRowProperties(new TableHeader()));
            foreach (var (chu, w) in new[] { "STT", "TÊN HỒ SƠ", "PHIÊN BẢN", "GHI CHÚ" }.Zip(rong, (a, b) => (a, b)))
                r1.Append(new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = w.ToString() }, new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }),
                    TaoDoan("⟦" + chu + "⟧", Can.Giua, 26, false, false, 0, 0, false)));
            t.Append(r1);
            foreach (var d in dong)
            {
                var r = new TableRow();
                for (int i = 0; i < 4; i++)
                    r.Append(new TableCell(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = rong[i].ToString() }, new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }),
                        TaoDoan(i < d.Length ? d[i] : "", i == 1 ? Can.Trai : i == 3 ? Can.Trai : Can.Giua, i == 3 ? 22 : 26, false, i == 3, 0, 0, false)));
                t.Append(r);
            }
            _body.Append(t);
            Trong(8);
        }

        public void Luu()
        {
            _body.Append(new SectionProperties(
                new PageSize { Width = 11906, Height = 16838 },
                new PageMargin { Top = 1134, Bottom = 1134, Left = 1701, Right = 1134, Header = 567, Footer = 567 }));
            _doc.MainDocumentPart!.Document.Save();
        }

        public void Dispose() => _doc.Dispose();

        private static Table BangKhongVien(int[] rong)
        {
            var t = new Table();
            var khong = new TableBorders(
                new TopBorder { Val = BorderValues.Nil }, new BottomBorder { Val = BorderValues.Nil },
                new LeftBorder { Val = BorderValues.Nil }, new RightBorder { Val = BorderValues.Nil },
                new InsideHorizontalBorder { Val = BorderValues.Nil }, new InsideVerticalBorder { Val = BorderValues.Nil });
            t.Append(new TableProperties(khong, new TableWidth { Type = TableWidthUnitValues.Dxa, Width = rong.Sum().ToString() }, new TableLayout { Type = TableLayoutValues.Fixed }));
            t.Append(new TableGrid(rong.Select(w => new GridColumn { Width = w.ToString() })));
            return t;
        }

        private static Paragraph TaoDoan(string chu, Can can, int co, bool dam, bool nghieng, int thutDau, int sau, bool giuVoiSau)
        {
            var pp = new ParagraphProperties();
            if (giuVoiSau) pp.Append(new KeepNext());
            pp.Append(new SpacingBetweenLines { Before = "0", After = sau.ToString() });
            if (thutDau > 0) pp.Append(new Indentation { FirstLine = thutDau.ToString() });
            pp.Append(new Justification
            {
                Val = can switch { Can.Giua => JustificationValues.Center, Can.Trai => JustificationValues.Left, Can.Phai => JustificationValues.Right, _ => JustificationValues.Both },
            });
            var p = new Paragraph(pp);
            foreach (var (doan, kieu) in TachDanhDau(chu))
            {
                var rp = new RunProperties();
                bool d = dam || (kieu & KieuChu.Dam) != 0, n = nghieng || (kieu & KieuChu.Nghieng) != 0;
                if (d) rp.Append(new Bold());
                if (n) rp.Append(new Italic());
                if ((kieu & KieuChu.DaDien) != 0) rp.Append(new Color { Val = MauDo });
                rp.Append(new FontSize { Val = co.ToString() }, new FontSizeComplexScript { Val = co.ToString() });
                if ((kieu & KieuChu.Thieu) != 0) rp.Append(new Highlight { Val = HighlightColorValues.Yellow });
                var r = new Run(rp);
                var dongs = doan.Split('\n');
                for (int i = 0; i < dongs.Length; i++)
                {
                    if (i > 0) r.Append(new Break());
                    r.Append(new Text(dongs[i]) { Space = SpaceProcessingModeValues.Preserve });
                }
                p.Append(r);
            }
            return p;
        }

        [Flags]
        public enum KieuChu { Thuong = 0, DaDien = 1, Thieu = 2, Dam = 4, Nghieng = 8 }

        [ThreadStatic] private static IDictionary<string, string>? _dienThem;

        /// <summary>Trong khi lập văn bản: ô vàng nào có trong <paramref name="dien"/> (gợi ý → giá trị) thì ghi giá trị bằng chữ đỏ.</summary>
        public static IDisposable DungDienThem(IDictionary<string, string>? dien)
        {
            var cu = _dienThem;
            _dienThem = dien;
            return new KhoiPhuc(() => _dienThem = cu);
        }

        private sealed class KhoiPhuc : IDisposable
        {
            private Action? _a;
            public KhoiPhuc(Action a) { _a = a; }
            public void Dispose() { _a?.Invoke(); _a = null; }
        }

        /// <summary>Tách chuỗi đánh dấu thành các đoạn cùng kiểu.</summary>
        public static List<(string chu, KieuChu kieu)> TachDanhDau(string s)
        {
            var kq = TachDanhDauGoc(s);
            var dien = _dienThem;
            if (dien == null || dien.Count == 0) return kq;
            for (int i = 0; i < kq.Count; i++)
            {
                var (chu, kieu) = kq[i];
                if ((kieu & KieuChu.Thieu) != 0 && dien.TryGetValue(chu.Trim(), out var gt) && !string.IsNullOrWhiteSpace(gt))
                    kq[i] = (gt.Trim(), (kieu & ~KieuChu.Thieu) | KieuChu.DaDien);
            }
            return kq;
        }

        private static List<(string chu, KieuChu kieu)> TachDanhDauGoc(string s)
        {
            var kq = new List<(string, KieuChu)>();
            var sb = new StringBuilder();
            var k = KieuChu.Thuong;
            void Day() { if (sb.Length > 0) { kq.Add((sb.ToString(), k)); sb.Clear(); } }
            foreach (char c in s)
            {
                KieuChu? bat = c switch { '«' => KieuChu.DaDien, '‹' => KieuChu.Thieu, '⟦' => KieuChu.Dam, '⟨' => KieuChu.Nghieng, _ => null };
                KieuChu? tat = c switch { '»' => KieuChu.DaDien, '›' => KieuChu.Thieu, '⟧' => KieuChu.Dam, '⟩' => KieuChu.Nghieng, _ => null };
                if (bat != null) { Day(); k |= bat.Value; continue; }
                if (tat != null) { Day(); k &= ~tat.Value; continue; }
                sb.Append(c);
            }
            Day();
            if (kq.Count == 0) kq.Add(("", KieuChu.Thuong));
            return kq;
        }
    }
}
