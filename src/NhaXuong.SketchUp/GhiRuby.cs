using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core;

namespace NhaXuong.SketchUp
{
    /// <summary>Ghi cảnh thành một tệp Ruby chạy trong SketchUp: dựng component thật, group, tag, vật liệu bằng API của SketchUp rồi lưu .skp.
    /// Kèm tệp .bat mở SketchUp mới nhất trên máy và chạy tệp Ruby đó.</summary>
    public static class GhiRuby
    {
        public static string Ghi(CanhSketchUp c, string tenGoc = "mo_hinh")
        {
            var sb = new StringBuilder("# encoding: UTF-8\n# Mô hình SketchUp do " + TenPhanMem.Ten + " xuất. Kích thước mm.\nmodule NhaXuongDuLieu\n");
            sb.Append("TEN = ").Append(Q(c.Ten)).Append("\nTEN_TEP = ").Append(Q(tenGoc)).Append("\nVAT_LIEU = [\n");
            var vl = c.VatLieu.Values.ToList();
            var macDinh = PhoiMau.MacDinh(); var van = new List<string>();
            // Vật liệu: [tên, đỏ, lục, lam, độ đục, độ nhám, độ kim loại, ảnh vân (-1 không có), cỡ vân, nhuộm lại màu ảnh]
            foreach (var v in vl)
            {
                var t = TinhChatVatLieu.Tra(v.Ten); int i = -1;
                if (t.Van.Length > 0) { i = van.IndexOf(t.Van); if (i < 0) { i = van.Count; van.Add(t.Van); } }
                sb.Append($"[{Q(v.Ten)},{v.R},{v.G},{v.B},{S(v.Duc)},{S(t.Nham)},{S(t.KimLoai)},{i},{S(t.CoVan)},{(i >= 0 && !TinhChatVatLieu.DungMau(t.Van, macDinh, v) ? "true" : "false")}],\n");
            }
            var chiSo = vl.Select((v, i) => (v.Ten, i)).ToDictionary(p => p.Ten, p => p.i);
            var khuon = c.Khuon.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i);
            // Khuôn: [tên, mô tả, [[tên khối, vật liệu, nét (1 làm mềm cạnh tròn, 2 ẩn hết, 3 lưới cong làm mềm và ẩn hết, 4 ẩn hết và mỗi mặt mang trọn ảnh vân), [[vòng ngoài, lỗ…]…]]…], [[khuôn con, tên, 12 số]…]]
            sb.Append("]\nVAN = [\n");
            foreach (var t in van) sb.Append('[').Append(Q(t)).Append(",'").Append(Convert.ToBase64String(TinhChatVatLieu.Anh(t))).Append("'],\n");
            sb.Append("]\nKHUON = [\n");
            foreach (var k in c.Khuon)
            {
                sb.Append('[').Append(Q(k.Ten)).Append(',').Append(Q(k.MoTa)).Append(",[");
                foreach (var h in k.Khoi)
                {
                    sb.Append('[').Append(Q(h.Ten)).Append(',').Append(chiSo[h.VatLieu]).Append(',').Append(h.AnhTungMat ? 4 : h.Muot ? 3 : h.AnNet ? 2 : h.Tron ? 1 : 0).Append(",[");
                    foreach (var m in h.Mat) { sb.Append('['); foreach (var v in new[] { m.Vong }.Concat(m.Lo)) Vong(sb, v); sb.Append("],"); }
                    sb.Append("]],");
                }
                sb.Append("],[");
                foreach (var b in k.Con) BanSao(sb, b, khuon[b.Khuon], null);
                sb.Append("]],\n");
            }
            sb.Append("]\nBAN_SAO = [\n");
            foreach (var b in c.BanSao) { BanSao(sb, b, khuon[b.Khuon], b.Nhan); sb.Append('\n'); }
            // Góc nhìn: [tên, mắt, đích, góc mở, tag tắt, tag bật]; nắng: [tháng, giờ, phút, hướng bắc]
            sb.Append("]\nGOC_NHIN = [\n");
            foreach (var g in c.GocNhin)
            {
                sb.Append('[').Append(Q(g.Ten)).Append(',');
                Vong(sb, new List<Diem3> { g.Mat, g.Dich });
                sb.Append(S(g.GocMo)).Append(",[").Append(string.Join(",", g.AnNhan.Select(Q))).Append("],[").Append(string.Join(",", g.HienNhan.Select(Q))).Append("]],\n");
            }
            sb.Append("]\nTAG_TAT_SAN = [").Append(string.Join(",", c.NhanTatSan.Select(Q)));
            int phut = (int)Math.Round(c.Nang.Gio * 60);
            // Quay video: [góc mở, [mắt x, y, z, điểm nhìn x, y, z] cách đều cả vòng…]; bước dựng: [tên, tag bật, tag tắt]
            sb.Append("]\nQUAY = [");
            if (c.QuayVideo is { } q)
            {
                sb.Append(S(q.GocMo));
                foreach (var (m, d) in q.Mau) sb.Append(",\n[").Append(string.Join(",", new[] { m.X, m.Y, m.Z, d.X, d.Y, d.Z }.Select(v => S(Math.Round(v))))).Append(']');
            }
            sb.Append("]\nBUOC_DUNG = [\n");
            foreach (var b in c.BuocDung) sb.Append('[').Append(Q(b.Ten)).Append(",[").Append(string.Join(",", b.Them.Select(Q))).Append("],[").Append(string.Join(",", b.Bot.Select(Q))).Append("]],\n");
            sb.Append($"]\nNANG = [{c.Nang.Thang},{phut / 60},{phut % 60},{S(c.Nang.Bac)}]\nend\n\n").Append(Ma());
            return sb.ToString();
        }

        /// <summary>Tệp .bat (chỉ ký tự ASCII): tìm SketchUp trong Program Files, chạy tệp .rb cùng tên và lưu .skp cạnh đó.</summary>
        public static string GhiBat(string tenGoc)
        {
            if (tenGoc.Any(ch => ch > 126)) throw new ArgumentException("Tên tệp xuất SketchUp chỉ dùng chữ không dấu.", nameof(tenGoc));
            return string.Join("\r\n", new[]
            {
                "@echo off", "setlocal", "set \"SU=\"",
                "for /d %%D in (\"%ProgramFiles%\\SketchUp\\SketchUp 20*\") do (",
                "  if exist \"%%D\\SketchUp.exe\" set \"SU=%%D\\SketchUp.exe\"",
                "  if exist \"%%D\\SketchUp\\SketchUp.exe\" set \"SU=%%D\\SketchUp\\SketchUp.exe\"", ")",
                "if not defined SU (", "  echo Khong tim thay SketchUp trong \"%ProgramFiles%\\SketchUp\".", $"  echo Mo SketchUp, chon File ^> Import va mo tep {tenGoc}.dae.", "  pause", "  exit /b 1", ")",
                "set \"NHAXUONG_LUU=1\"",
                $"start \"\" \"%SU%\" -RubyStartup \"%~dp0{tenGoc}.rb\"", "",
            });
        }

        /// <summary>Mã Ruby đi kèm. Tệp dựng mô hình đứng sau vì dòng cuối của nó chạy luôn.</summary>
        private static string Ma() => string.Concat(new[] { "quay_video.rb", "dung_mo_hinh.rb" }.Select(ten =>
        {
            using var s = typeof(GhiRuby).Assembly.GetManifestResourceStream("NhaXuong.SketchUp." + ten) ?? throw new InvalidOperationException($"Thiếu {ten}.");
            using var r = new StreamReader(s, Encoding.UTF8);
            return r.ReadToEnd().Replace("\r\n", "\n");
        }));

        private static void Vong(StringBuilder sb, List<Diem3> v)
        {
            sb.Append('[');
            foreach (var p in v) sb.Append(S(p.X)).Append(',').Append(S(p.Y)).Append(',').Append(S(p.Z)).Append(',');
            sb.Append("],");
        }

        private static void BanSao(StringBuilder sb, BanSaoSk b, int k, string? nhan)
        {
            sb.Append('[').Append(k).Append(',').Append(Q(b.Ten)).Append(",[");
            foreach (var d in new[] { b.X, b.Y, b.Z }) sb.Append(T(d.X)).Append(',').Append(T(d.Y)).Append(',').Append(T(d.Z)).Append(',');
            sb.Append(S(b.Goc.X)).Append(',').Append(S(b.Goc.Y)).Append(',').Append(S(b.Goc.Z)).Append(']');
            if (nhan != null) sb.Append(',').Append(Q(nhan));
            sb.Append("],");
        }

        private static string S(double v) => CanhSketchUp.So(v);
        private static string T(double v) { v = Math.Round(v, 9); return v == 0 ? "0" : v.ToString("0.#########", System.Globalization.CultureInfo.InvariantCulture); }
        /// <summary>Chuỗi Ruby nháy đơn: chỉ cần thoát \ và '.</summary>
        private static string Q(string s) => "'" + s.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ") + "'";
    }
}
