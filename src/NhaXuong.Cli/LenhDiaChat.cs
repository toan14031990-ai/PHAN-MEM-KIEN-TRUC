using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung.DiaChat;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong diachat</c>: đọc báo cáo khảo sát PDF / Word hoặc lấy nền đất mẫu, in kết quả, ghi vào tệp mô hình.</summary>
    public static class LenhDiaChat
    {
        public const string HuongDan = @"Địa chất:
  nhaxuong diachat <báo cáo.pdf|.docx|.doc> [--vao <mô hình.json>] [-o <ra.json>] [--chu <tệp.txt>]
      Đọc các lớp đất, tính sức chịu tải nền và cọc. --vao: ghi vào mục ketCau.diaChat của mô hình. --chu: ghi chữ đọc được để đối chiếu.
  nhaxuong diachat --mau [<mã>] [--vao <mô hình.json>] [-o <ra.json>]
      Địa chất tham khảo Bắc Ninh, Hải Phòng (dùng khi chưa có báo cáo khảo sát).
  --coc D400 | V300: cọc tròn ly tâm hoặc cọc vuông cạnh 300. Không ghi: giữ cỡ cọc của tệp --vao; tệp mới lấy D400.";

        private static string S(double? v, string f = "0.##") => v is double x ? x.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',') : "–";

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            string? tep = null, vao = null, ra = null, chu = null, ma = null; bool mau = false; var loaiCoc = LoaiCoc.LyTam; double? nhapCo = null;
            for (int i = 0; i < args.Length; i++)
            {
                string GiaTri() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"Tuỳ chọn {args[i]} cần một giá trị.");
                switch (args[i])
                {
                    case "--coc":
                        string coc = GiaTri();
                        loaiCoc = coc.StartsWith("V", StringComparison.OrdinalIgnoreCase) ? LoaiCoc.Vuong : LoaiCoc.LyTam;
                        if (!double.TryParse(coc.TrimStart('V', 'v', 'D', 'd'), NumberStyles.Float, CultureInfo.InvariantCulture, out double co) || co < 100) throw new ArgumentException("--coc ghi D400 (cọc tròn) hoặc V300 (cọc vuông).");
                        nhapCo = co;
                        break;
                    case "--vao": vao = GiaTri(); break;
                    case "-o": ra = GiaTri(); break;
                    case "--chu": chu = GiaTri(); break;
                    case "--mau": mau = true; if (i + 1 < args.Length && !args[i + 1].StartsWith("-", StringComparison.Ordinal)) ma = args[++i]; break;
                    default: tep = args[i]; break;
                }
            }
            DiaChatKhaiBao dc;
            if (mau)
            {
                var ds = NenDatMau.DanhSach();
                if (ma == null) { foreach (var m in ds) Console.WriteLine($"{m.Ma,-16} {m.Ten}\n    {m.GhiChu}"); return 0; }
                dc = (ds.FirstOrDefault(m => string.Equals(m.Ma, ma, StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException($"Không có nền đất mẫu '{ma}'.")).DiaChat;
            }
            else
            {
                if (tep == null) { Console.WriteLine(HuongDan); return 1; }
                KetQuaDocBaoCao kq;
                try { kq = DocBaoCaoDiaChat.DocTep(tep); }
                catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException) { Console.Error.WriteLine("LỖI: " + ex.Message); return 2; }
                if (chu != null) File.WriteAllText(chu, kq.VanBan.ToanVan);
                dc = kq.DiaChat;
                foreach (var c in kq.CanhBao) Console.WriteLine("  ! " + c);
                foreach (var l in kq.Lop) foreach (var s in l.So.Where(s => s.Value.CanXem != null)) Console.WriteLine($"  ? Lớp {l.Ma}, {DocBaoCaoDiaChat.Ten(s.Key)} = {S(s.Value.GiaTri)}: {s.Value.CanXem}");
            }
            Console.WriteLine($"Nguồn: {dc.Nguon}; mực nước ngầm {S(dc.MucNuocNgam / 1000)} m");
            Console.WriteLine($"{"Lớp",-7}{"Loại",-10}{"Đáy m",7}{"N",6}{"γ",8}{"e",8}{"IL",7}{"c kPa",8}{"φ°",8}{"E0 MPa",8}{"R0 kPa",8}  Mô tả");
            foreach (var l in dc.Lop ?? new List<LopDatKhaiBao>())
                Console.WriteLine($"{l.Ma,-7}{l.Loai,-10}{S(l.DayLop / 1000),7}{S(l.N),6}{S(l.Gamma),8}{S(l.HeSoRong, "0.###"),8}{S(l.DoSet),7}{S(l.LucDinh),8}{S(l.GocMaSat),8}{S(l.E0),8}{S(l.R0),8}  {l.MoTa}");
            var doc = vao != null ? DocGhiMoHinh.DocTep(vao) : null;
            if (doc != null && doc.CongTrinh == null) { foreach (var t in doc.ThongBao) Console.Error.WriteLine(t); return 2; }
            double canhCoc = nhapCo ?? KetCauKhaiBao.CoCocDienSan(doc?.CongTrinh?.KetCau, QuyTacKetCau.MacDinh().Mong, loaiCoc);
            var nen = NenDat.Tinh(dc, canhCoc: canhCoc, loaiCoc: loaiCoc);
            if (nen == null) foreach (var l in NenDat.KiemTra(dc)) Console.WriteLine("  CHƯA TÍNH ĐƯỢC: " + l);
            else
            {
                Console.WriteLine(nen.NenDungCoc ? $"→ Dùng móng cọc: {nen.LyDo}." : $"→ Móng nông được. R = {S(nen.R)} kPa tại {S(nen.SauDayMong)} m ({nen.CanCuR}).");
                foreach (var d in nen.DienGiai) Console.WriteLine("    " + d);
                if (nen.Coc != null) { Console.WriteLine($"→ {char.ToUpper(nen.Coc.Ten[0])}{nen.Coc.Ten.Substring(1)} dài {S(nen.Coc.ChieuDai / 1000)} m: {S(nen.Coc.SucChiuTai)} kN."); foreach (var d in nen.Coc.DienGiai) Console.WriteLine("    " + d); }
                foreach (var d in nen.DoiChieu.Concat(nen.Coc?.DoiChieu ?? new List<string>())) Console.WriteLine("  * " + d);
                foreach (var c in nen.CanhBao) Console.WriteLine("  ! " + c);
            }
            if (doc != null)
            {
                var kc = doc.CongTrinh!.KetCau ??= new KetCauKhaiBao();
                kc.NhanDiaChat(dc, tuTinh: true); kc.LoaiCoc = loaiCoc; kc.CanhCoc = canhCoc;
                DocGhiMoHinh.GhiTep(doc.CongTrinh, ra ?? vao!);
                Console.WriteLine("Đã ghi vào " + (ra ?? vao));
            }
            else if (ra != null) { File.WriteAllText(ra, JsonTuyChon.Ghi(dc)); Console.WriteLine("Đã ghi " + ra); }
            return dc.Lop is { Count: > 0 } ? 0 : 3;
        }
    }
}
