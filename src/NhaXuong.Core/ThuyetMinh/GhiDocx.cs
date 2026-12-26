using System.Collections.Generic;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using NhaXuong.Core.SongNgu;

namespace NhaXuong.Core.ThuyetMinh
{
    /// <summary>Ghi <see cref="TaiLieu"/> ra Word .docx (OOXML tối thiểu, không cần thư viện ngoài): khổ A4 dọc, Times New Roman 12,
    /// tiêu đề Heading 1–3 (hiện trong mục lục điều hướng của Word), bảng có viền, chân trang có cảnh báo và số trang.</summary>
    public static class GhiDocx
    {
        private static string X(string s) => SecurityElement.Escape(s ?? "") ?? "";

        /// <summary>Dòng dịch của <paramref name="chu"/> khi đang xuất song ngữ; null khi không có.</summary>
        private static string? Dich(string chu) => TuDienDich.MacDinh.Dich(chu, NgonNgu.DangDung);

        /// <summary>Chữ dịch: màu riêng, nhỏ hơn chữ Việt một chút, phông của thứ tiếng đó.</summary>
        private static string RunDich(string dich, bool dam = false, int coChu = 0)
        {
            var n = NgonNgu.DangDung;
            int co = (int)Math.Round((coChu > 0 ? coChu : 24) * 0.9);
            string phong = n == NgonNguDich.Anh ? "" : $"<w:rFonts w:eastAsia=\"{NgonNgu.PhongChu(n)}\" w:hint=\"eastAsia\"/>";
            string ma = n switch { NgonNguDich.Trung => "zh-CN", NgonNguDich.Han => "ko-KR", _ => "en-US" };
            string rpr = $"<w:rPr>{phong}{(dam ? "<w:b/>" : "")}<w:color w:val=\"{MauDich}\"/><w:sz w:val=\"{co}\"/><w:szCs w:val=\"{co}\"/><w:lang {(n == NgonNguDich.Anh ? "w:val" : "w:eastAsia")}=\"{ma}\"/></w:rPr>";
            return string.Join("<w:r><w:br/></w:r>", dich.Split('\n').Select(d => $"<w:r>{rpr}<w:t xml:space=\"preserve\">{X(d)}</w:t></w:r>"));
        }

        /// <summary>Màu chữ dịch trong Word và PDF.</summary>
        public const string MauDich = "1F4E9E";

        /// <summary>Chữ Việt, kèm dòng dịch xuống dòng ngay dưới khi đang xuất song ngữ.</summary>
        private static string Run(string chu, bool dam = false, bool nghieng = false, int coChu = 0, string? mau = null) =>
            RunViet(chu, dam, nghieng, coChu, mau) + (Dich(chu) is { } d ? "<w:r><w:br/></w:r>" + RunDich(d, dam, coChu) : "");

        private static string RunViet(string chu, bool dam = false, bool nghieng = false, int coChu = 0, string? mau = null)
        {
            var rpr = new StringBuilder();
            if (dam) rpr.Append("<w:b/>");
            if (nghieng) rpr.Append("<w:i/>");
            if (mau != null) rpr.Append($"<w:color w:val=\"{mau}\"/>");
            if (coChu > 0) rpr.Append($"<w:sz w:val=\"{coChu}\"/><w:szCs w:val=\"{coChu}\"/>");
            var parts = (chu ?? "").Split('\n');
            var sb = new StringBuilder();
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0) sb.Append("<w:r><w:br/></w:r>");
                sb.Append($"<w:r>{(rpr.Length > 0 ? "<w:rPr>" + rpr + "</w:rPr>" : "")}<w:t xml:space=\"preserve\">{X(parts[i])}</w:t></w:r>");
            }
            return sb.ToString();
        }

        private static string Para(string runs, string? style = null, string? canh = null, int truoc = -1, int sau = -1, string? nen = null, bool vien = false, int thutLe = 0, bool giuSau = false)
        {
            var ppr = new StringBuilder();
            if (style != null) ppr.Append($"<w:pStyle w:val=\"{style}\"/>");
            if (giuSau) ppr.Append("<w:keepNext/>"); // tên bảng không nằm trơ cuối trang
            if (vien) ppr.Append("<w:pBdr><w:top w:val=\"single\" w:sz=\"8\" w:space=\"4\" w:color=\"C00000\"/><w:left w:val=\"single\" w:sz=\"8\" w:space=\"4\" w:color=\"C00000\"/><w:bottom w:val=\"single\" w:sz=\"8\" w:space=\"4\" w:color=\"C00000\"/><w:right w:val=\"single\" w:sz=\"8\" w:space=\"4\" w:color=\"C00000\"/></w:pBdr>");
            if (nen != null) ppr.Append($"<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"{nen}\"/>");
            if (truoc >= 0 || sau >= 0) ppr.Append($"<w:spacing{(truoc >= 0 ? $" w:before=\"{truoc}\"" : "")}{(sau >= 0 ? $" w:after=\"{sau}\"" : "")}/>");
            if (thutLe > 0) ppr.Append($"<w:ind w:left=\"{thutLe}\"/>");
            if (canh != null) ppr.Append($"<w:jc w:val=\"{canh}\"/>");
            return $"<w:p>{(ppr.Length > 0 ? "<w:pPr>" + ppr + "</w:pPr>" : "")}{runs}</w:p>";
        }

        private const int HepNhat = 780;
        private const int RongTrang = 9638; // twip: A4 210 mm − lề 30 + 20 mm

        private static string Bang(KhoiTaiLieu k)
        {
            int n = Math.Max(1, k.Cot.Length);
            var dr = k.DoRong != null && k.DoRong.Length == n ? k.DoRong : Enumerable.Repeat(1.0, n).ToArray();
            double tong = dr.Sum();
            var w = dr.Select(d => (int)(RongTrang * d / tong)).ToArray();
            // Cột STT, số lượng hẹp quá thì tiêu đề bị gãy giữa chữ: nới tới mức đọc được, bớt ở cột rộng nhất.
            if (n * HepNhat < RongTrang / 2)
                for (int i = 0; i < n; i++)
                    if (w[i] < HepNhat) { int r = Array.IndexOf(w, w.Max()); w[r] -= HepNhat - w[i]; w[i] = HepNhat; }
            var sb = new StringBuilder();
            sb.Append("<w:tbl><w:tblPr><w:tblW w:w=\"5000\" w:type=\"pct\"/><w:tblBorders>");
            foreach (var b in new[] { "top", "left", "bottom", "right", "insideH", "insideV" }) sb.Append($"<w:{b} w:val=\"single\" w:sz=\"4\" w:color=\"000000\"/>");
            sb.Append("</w:tblBorders><w:tblLayout w:type=\"fixed\"/><w:tblCellMar><w:left w:w=\"60\" w:type=\"dxa\"/><w:right w:w=\"60\" w:type=\"dxa\"/></w:tblCellMar></w:tblPr><w:tblGrid>");
            foreach (var x in w) sb.Append($"<w:gridCol w:w=\"{x}\"/>");
            sb.Append("</w:tblGrid>");
            void Hang(string[] o, bool dau, bool noi)
            {
                sb.Append(dau ? "<w:tr><w:trPr><w:tblHeader/><w:cantSplit/></w:trPr>" : "<w:tr><w:trPr><w:cantSplit/></w:trPr>");
                for (int i = 0; i < n; i++)
                {
                    string chu = i < o.Length ? o[i] ?? "" : "";
                    string nen = dau ? "<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"D9E2F3\"/>" : noi ? "<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"F8D7DA\"/>" : "";
                    sb.Append($"<w:tc><w:tcPr><w:tcW w:w=\"{w[i]}\" w:type=\"dxa\"/>{nen}</w:tcPr>");
                    sb.Append(Para(Run(chu, dau, false, 20), canh: dau ? "center" : null, truoc: 0, sau: 0));
                    sb.Append("</w:tc>");
                }
                sb.Append("</w:tr>");
            }
            Hang(k.Cot, true, false);
            for (int i = 0; i < k.Hang.Count; i++) Hang(k.Hang[i], false, k.HangNoi.Contains(i));
            sb.Append("</w:tbl>");
            sb.Append(Para("", truoc: 0, sau: 60));
            return sb.ToString();
        }

        /// <summary>Hình thứ <paramref name="so"/> của tài liệu, tệp word/media/hinh{so}.emf.</summary>
        private static string Hinh(int so, KhoiTaiLieu k)
        {
            long cx = (long)(k.Hinh!.Rong * 36000), cy = (long)(k.Hinh.Cao * 36000);
            const string a = "http://schemas.openxmlformats.org/drawingml/2006/main", pic = "http://schemas.openxmlformats.org/drawingml/2006/picture";
            return $"<w:r><w:drawing><wp:inline distT=\"0\" distB=\"0\" distL=\"0\" distR=\"0\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\"><wp:extent cx=\"{cx}\" cy=\"{cy}\"/>" +
                   $"<wp:docPr id=\"{so}\" name=\"Hinh {so}\" descr=\"{X(k.Chu)}\"/><a:graphic xmlns:a=\"{a}\"><a:graphicData uri=\"{pic}\"><pic:pic xmlns:pic=\"{pic}\">" +
                   $"<pic:nvPicPr><pic:cNvPr id=\"{so}\" name=\"hinh{so}.emf\"/><pic:cNvPicPr/></pic:nvPicPr><pic:blipFill><a:blip r:embed=\"rIdHinh{so}\"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>" +
                   $"<pic:spPr><a:xfrm><a:off x=\"0\" y=\"0\"/><a:ext cx=\"{cx}\" cy=\"{cy}\"/></a:xfrm><a:prstGeom prst=\"rect\"><a:avLst/></a:prstGeom></pic:spPr></pic:pic></a:graphicData></a:graphic></wp:inline></w:drawing></w:r>";
        }

        private const string NgatTrangXml = "<w:p><w:r><w:br w:type=\"page\"/></w:r></w:p>";

        public static string TaoDocument(TaiLieu t, IReadOnlyList<int>? trangMucLuc = null)
        {
            var b = new StringBuilder();
            if (t.Bia != null)
            {
                b.Append(Para("", truoc: 2400, sau: 0));
                b.Append(Para(Run(t.TieuDe, true, false, 40), "Title", "center", 0, 160));
                if (!string.IsNullOrEmpty(t.PhuDe)) b.Append(Para(Run(t.PhuDe, false, true, 26), canh: "center", truoc: 0, sau: 900));
                foreach (var (nhan, gt) in t.Bia)
                {
                    b.Append($"<w:p><w:pPr><w:tabs><w:tab w:val=\"left\" w:pos=\"3402\"/></w:tabs><w:spacing w:before=\"60\" w:after=\"60\"/><w:ind w:left=\"567\"/></w:pPr>{RunViet(nhan, false, false, 24)}<w:r><w:tab/></w:r>{RunViet(gt, true, false, 24)}" +
                        ((Dich(nhan) ?? Dich(gt)) != null ? $"<w:r><w:br/></w:r>{RunDich(Dich(nhan) ?? "", false, 24)}<w:r><w:tab/></w:r>{RunDich(Dich(gt) ?? "", true, 24)}" : "") + "</w:p>");
                }
                if (!string.IsNullOrEmpty(t.CanhBaoDau)) b.Append(Para(Run(t.CanhBaoDau, true, false, 22, "C00000"), canh: "center", truoc: 900, sau: 600, nen: "FFF2CC", vien: true));
                if (t.KyDuyet.Count > 0)
                {
                    int w = RongTrang / t.KyDuyet.Count;
                    b.Append("<w:tbl><w:tblPr><w:tblW w:w=\"5000\" w:type=\"pct\"/></w:tblPr><w:tblGrid>");
                    foreach (var _ in t.KyDuyet) b.Append($"<w:gridCol w:w=\"{w}\"/>");
                    b.Append("</w:tblGrid><w:tr>");
                    foreach (var kd in t.KyDuyet) b.Append($"<w:tc><w:tcPr><w:tcW w:w=\"{w}\" w:type=\"dxa\"/></w:tcPr>{Para(Run(kd, true), canh: "center", sau: 0)}{Para(Run("(Ký, ghi rõ họ tên)", false, true, 20), canh: "center")}</w:tc>");
                    b.Append("</w:tr></w:tbl>");
                }
                b.Append(NgatTrangXml);
            }
            else
            {
                b.Append(Para(Run(t.TieuDe, true, false, 32), "Title", "center", 0, 120));
                if (!string.IsNullOrEmpty(t.PhuDe)) b.Append(Para(Run(t.PhuDe, false, true, 24), canh: "center", truoc: 0, sau: 200));
                if (!string.IsNullOrEmpty(t.CanhBaoDau)) b.Append(Para(Run(t.CanhBaoDau, true, false, 22, "C00000"), canh: "center", truoc: 120, sau: 240, nen: "FFF2CC", vien: true));
            }
            var mucMl = t.MucTrongMucLuc();
            int soHinh = 0;
            for (int j = 0; j < t.Khoi.Count; j++)
            {
                var k = t.Khoi[j];
                switch (k.Loai)
                {
                    case LoaiKhoi.MucLuc:
                        // Trường TOC của Word (tự cập nhật khi mở – settings.updateFields); nội dung đệm sẵn: các mục với số trang theo bản PDF.
                        b.Append(Para(Run(k.Chu, true, false, 28), canh: "center", truoc: 0, sau: 240));
                        for (int i = 0; i < mucMl.Count; i++)
                        {
                            var m = mucMl[i];
                            string dau = i == 0 ? $"<w:r><w:fldChar w:fldCharType=\"begin\"/></w:r><w:r><w:instrText xml:space=\"preserve\"> TOC \\o \"1-{k.CapDo}\" \\h \\z \\u </w:instrText></w:r><w:r><w:fldChar w:fldCharType=\"separate\"/></w:r>" : "";
                            string so = trangMucLuc != null && i < trangMucLuc.Count && trangMucLuc[i] > 0 ? trangMucLuc[i].ToString(System.Globalization.CultureInfo.InvariantCulture) : "";
                            string cuoi = i == mucMl.Count - 1 ? "<w:r><w:fldChar w:fldCharType=\"end\"/></w:r>" : "";
                            int lui = (m.CapDo - 1) * 400;
                            b.Append($"<w:p><w:pPr><w:tabs><w:tab w:val=\"right\" w:leader=\"dot\" w:pos=\"{RongTrang}\"/></w:tabs><w:spacing w:before=\"{(m.CapDo <= 1 ? 120 : 0)}\" w:after=\"40\"/>{(lui > 0 ? $"<w:ind w:left=\"{lui}\"/>" : "")}</w:pPr>{dau}{RunViet(m.Chu, m.CapDo <= 1)}{(Dich(m.Chu) is { } dm ? RunViet(" / ") + RunDich(dm) : "")}<w:r><w:tab/></w:r>{RunViet(so, m.CapDo <= 1)}{cuoi}</w:p>");
                        }
                        b.Append(NgatTrangXml);
                        break;

                    case LoaiKhoi.Muc:
                        int c = Math.Max(1, Math.Min(3, k.CapDo));
                        b.Append(Para(Run(k.Chu), "Heading" + c));
                        break;
                    case LoaiKhoi.Doan:
                        b.Append(k.CapDo == 9 ? Para(Run(k.Chu, true, false, 22), truoc: 120, sau: 60, giuSau: true) : Para(RunViet(k.Chu), canh: "both", sau: Dich(k.Chu) != null ? 0 : -1) + (Dich(k.Chu) is { } dd ? Para(RunDich(dd), canh: "both") : ""));
                        break;
                    case LoaiKhoi.CongThuc:
                        b.Append(Para(Run(k.Chu, false, false, 22), "CongThuc", thutLe: 567));
                        break;
                    case LoaiKhoi.CanhBao:
                        b.Append(Para(Run(k.Chu, true, false, 22, "C00000"), truoc: 120, sau: 120, nen: "FFF2CC", vien: true));
                        break;
                    case LoaiKhoi.NgatTrang when j > 0 && t.Khoi[j - 1].Loai == LoaiKhoi.MucLuc:
                        break; // mục lục đã tự sang trang
                    case LoaiKhoi.NgatTrang:
                        b.Append(NgatTrangXml);
                        break;
                    case LoaiKhoi.Bang:
                        b.Append(Bang(k));
                        break;
                    case LoaiKhoi.Hinh:
                        b.Append(Para(Hinh(++soHinh, k), canh: "center", truoc: 80, sau: 20, giuSau: true));
                        b.Append(Para(Run(k.Chu, false, true, 20) + (TaiLieu.ChuGiaiHinh(k.Hinh!, NgonNgu.DangDung) is { } cg ? "<w:r><w:br/></w:r>" + RunDich(cg, false, 18) : ""), canh: "center", truoc: 0, sau: 140));
                        break;
                }
            }
            b.Append("<w:sectPr><w:footerReference w:type=\"default\" r:id=\"rIdFooter\"/><w:pgSz w:w=\"11906\" w:h=\"16838\"/>" +
                     "<w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1701\" w:header=\"567\" w:footer=\"567\" w:gutter=\"0\"/></w:sectPr>");
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                   "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><w:body>" +
                   b + "</w:body></w:document>";
        }

        private static string Styles() =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<w:styles xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
            "<w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\" w:eastAsia=\"Times New Roman\"/><w:sz w:val=\"24\"/><w:szCs w:val=\"24\"/><w:lang w:val=\"vi-VN\"/></w:rPr></w:rPrDefault>" +
            "<w:pPrDefault><w:pPr><w:spacing w:after=\"80\" w:line=\"276\" w:lineRule=\"auto\"/></w:pPr></w:pPrDefault></w:docDefaults>" +
            "<w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\"><w:name w:val=\"Normal\"/></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Title\"><w:name w:val=\"Title\"/><w:basedOn w:val=\"Normal\"/><w:rPr><w:b/><w:sz w:val=\"32\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Heading1\"><w:name w:val=\"heading 1\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:pPr><w:keepNext/><w:spacing w:before=\"360\" w:after=\"120\"/><w:outlineLvl w:val=\"0\"/></w:pPr><w:rPr><w:b/><w:caps/><w:sz w:val=\"28\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Heading2\"><w:name w:val=\"heading 2\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:pPr><w:keepNext/><w:spacing w:before=\"240\" w:after=\"80\"/><w:outlineLvl w:val=\"1\"/></w:pPr><w:rPr><w:b/><w:sz w:val=\"26\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Heading3\"><w:name w:val=\"heading 3\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:pPr><w:keepNext/><w:spacing w:before=\"180\" w:after=\"60\"/><w:outlineLvl w:val=\"2\"/></w:pPr><w:rPr><w:b/><w:i/><w:sz w:val=\"24\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"CongThuc\"><w:name w:val=\"Cong thuc\"/><w:basedOn w:val=\"Normal\"/><w:pPr><w:spacing w:after=\"40\"/></w:pPr><w:rPr><w:rFonts w:ascii=\"Cambria Math\" w:hAnsi=\"Cambria Math\"/></w:rPr></w:style>" +
            "</w:styles>";

        private static string Footer(TaiLieu t) =>
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<w:ftr xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:p><w:pPr><w:pBdr><w:top w:val=\"single\" w:sz=\"4\" w:space=\"1\" w:color=\"808080\"/></w:pBdr><w:tabs><w:tab w:val=\"right\" w:pos=\"9638\"/></w:tabs></w:pPr>" +
            Run(t.ChanTrang, false, true, 18) + "<w:r><w:rPr><w:sz w:val=\"18\"/></w:rPr><w:tab/><w:t xml:space=\"preserve\">Trang </w:t></w:r>" +
            "<w:r><w:rPr><w:sz w:val=\"18\"/></w:rPr><w:fldChar w:fldCharType=\"begin\"/></w:r><w:r><w:rPr><w:sz w:val=\"18\"/></w:rPr><w:instrText xml:space=\"preserve\"> PAGE </w:instrText></w:r><w:r><w:rPr><w:sz w:val=\"18\"/></w:rPr><w:fldChar w:fldCharType=\"separate\"/></w:r><w:r><w:rPr><w:sz w:val=\"18\"/></w:rPr><w:t>1</w:t></w:r><w:r><w:rPr><w:sz w:val=\"18\"/></w:rPr><w:fldChar w:fldCharType=\"end\"/></w:r>" +
            "</w:p></w:ftr>";

        public static void Ghi(TaiLieu t, string duongDan, IReadOnlyList<int>? trangMucLuc = null)
        {
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            if (File.Exists(duongDan)) File.Delete(duongDan);
            using var fs = File.Create(duongDan);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Create);
            void Them(string ten, string noiDung)
            {
                var e = zip.CreateEntry(ten, CompressionLevel.Optimal);
                using var s = new StreamWriter(e.Open(), new UTF8Encoding(false));
                s.Write(noiDung);
            }
            var hinh = t.Khoi.Where(k => k.Loai == LoaiKhoi.Hinh).ToList();
            for (int i = 0; i < hinh.Count; i++)
            {
                using var s = zip.CreateEntry($"word/media/hinh{i + 1}.emf", CompressionLevel.Optimal).Open();
                var emf = GhiEmf.Ghi(hinh[i].Hinh!);
                s.Write(emf, 0, emf.Length);
            }
            Them("[Content_Types].xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Default Extension=\"emf\" ContentType=\"image/x-emf\"/>" +
                "<Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/>" +
                "<Override PartName=\"/word/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml\"/>" +
                "<Override PartName=\"/word/settings.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.settings+xml\"/>" +
                "<Override PartName=\"/word/footer1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml\"/>" +
                "<Override PartName=\"/docProps/core.xml\" ContentType=\"application/vnd.openxmlformats-package.core-properties+xml\"/></Types>");
            Them("_rels/.rels",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/>" +
                "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties\" Target=\"docProps/core.xml\"/></Relationships>");
            Them("word/_rels/document.xml.rels",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                "<Relationship Id=\"rIdStyles\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                "<Relationship Id=\"rIdSettings\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings\" Target=\"settings.xml\"/>" +
                "<Relationship Id=\"rIdFooter\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer\" Target=\"footer1.xml\"/>" +
                string.Concat(hinh.Select((_, i) => $"<Relationship Id=\"rIdHinh{i + 1}\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/image\" Target=\"media/hinh{i + 1}.emf\"/>")) + "</Relationships>");
            Them("docProps/core.xml",
                "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><cp:coreProperties xmlns:cp=\"http://schemas.openxmlformats.org/package/2006/metadata/core-properties\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\">" +
                $"<dc:title>{X(t.TieuDe)}</dc:title><dc:creator>{TenPhanMem.Ten}</dc:creator></cp:coreProperties>");
            Them("word/styles.xml", Styles());
            Them("word/footer1.xml", Footer(t));
            Them("word/settings.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:settings xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                (t.MucTrongMucLuc().Count > 0 ? "<w:updateFields w:val=\"true\"/>" : "") + "</w:settings>");
            Them("word/document.xml", TaoDocument(t, trangMucLuc));
        }
    }
}
