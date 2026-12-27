using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.KetCau;
using NhaXuong.Core;

namespace NhaXuong.Structural.Etabs
{
    /// <summary>Thống kê tệp .e2k vừa ghi.</summary>
    public sealed class ThongKeE2k
    {
        /// <summary>Độ lệch cao độ lớn nhất (m) do gộp cao độ gần nhau thành một tầng.</summary>
        public double LechCaoDoMax;
        public int Tang, Diem, Nut, Cot, Dam, Xien, TietDien, VatLieu, Goi, TruongHop, ToHop, TaiThanh, TaiNut;
        public override string ToString() =>
            $"{Tang} cao độ (story), {Diem} điểm mặt bằng, {Nut} nút, {Cot + Dam + Xien} thanh ({Cot} cột, {Dam} dầm, {Xien} xiên), {TietDien} tiết diện, {VatLieu} vật liệu, {Goi} nút có gối/ràng buộc, " +
            $"{TruongHop} trường hợp tải, {ToHop} tổ hợp, {TaiThanh} tải thanh, {TaiNut} tải nút" + (LechCaoDoMax > 1e-9 ? $"; gộp cao độ gần nhau lệch tối đa {LechCaoDoMax * 1000:0.00} mm" : "");
    }

    /// <summary>Ghi mô hình ra tệp văn bản ETABS (.e2k) để File → Import → ETABS .e2k File.
    /// ETABS đặt nút theo (điểm mặt bằng, tầng): mỗi cao độ nút khác nhau là một "story" (tên Z + cao độ mm), cột / thanh xiên nối nhiều tầng
    /// ghi số tầng vượt qua. Chỉ dùng ký tự ASCII (bỏ dấu tiếng Việt) để mọi phiên bản ETABS đọc được.</summary>
    public static class GhiE2k
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;
        public const string PhienBanEtabs = "21.0.0";

        private static string S(double v) => Math.Abs(v) < 1e-12 ? "0" : v.ToString("0.#########", Iv);
        private static string Q(string s) => "\"" + DungMoHinhEtabs.TenAscii(s) + "\"";

        /// <summary>Hai cao độ nút cách nhau dưới 0,1 mm coi là một tầng (bằng MERGETOL ghi trong tệp).</summary>
        public const double DungSai = 1e-4;

        /// <summary>Tên tầng theo cao độ, 0,1 mm: Z8923_6 = +8,9236 m; Z-250 = −0,250 m.</summary>
        public static string TenTang(double z)
        {
            double mm = Math.Round(z * 10000) / 10;
            return "Z" + mm.ToString("0.#", Iv).Replace('.', '_');
        }

        public static ThongKeE2k Ghi(MoHinhEtabs m, string duong, string? ngay = null)
        {
            var tk = new ThongKeE2k();
            // ── Tầng: mọi cao độ nút; cao độ cách nhau < DungSai gộp làm một (ETABS gộp điểm gần hơn MERGETOL) ──
            var zSort = m.Nut.Select(n => n.Z).Distinct().OrderBy(z => z).ToList();
            var zs = new List<double>();
            foreach (var z in zSort) if (zs.Count == 0 || z - zs[zs.Count - 1] >= DungSai) zs.Add(z);
            int TimTang(double z)
            {
                int lo = 0, hi = zs.Count - 1;
                while (lo < hi) { int mid = (lo + hi + 1) / 2; if (zs[mid] <= z + 1e-12) lo = mid; else hi = mid - 1; }
                return lo;
            }
            var tenTang = zs.Select((z, i) => i == 0 ? "Base" : TenTang(z)).ToList();
            if (tenTang.Distinct().Count() != tenTang.Count) throw new InvalidOperationException("Trùng tên tầng – lỗi bộ ghi.");
            // ── Điểm mặt bằng (khoá 1 µm) ──
            var diem = new Dictionary<(long, long), string>();
            var toaDoDiem = new Dictionary<string, (double X, double Y)>();
            foreach (var n in m.Nut.OrderBy(n => n.X).ThenBy(n => n.Y))
            {
                var k = ((long)Math.Round(n.X * 1e6), (long)Math.Round(n.Y * 1e6));
                if (!diem.ContainsKey(k)) { var ten = (diem.Count + 1).ToString(Iv); diem[k] = ten; toaDoDiem[ten] = (n.X, n.Y); }
            }
            var chiSoTangNut = new int[m.Nut.Count];
            foreach (var n in m.Nut)
            {
                n.Diem = diem[((long)Math.Round(n.X * 1e6), (long)Math.Round(n.Y * 1e6))];
                int it = TimTang(n.Z);
                chiSoTangNut[n.Id] = it;
                n.Tang = tenTang[it];
                tk.LechCaoDoMax = Math.Max(tk.LechCaoDoMax, Math.Abs(n.Z - zs[it]));
            }
            var trungDiem = m.Nut.GroupBy(n => (n.Diem, n.Tang)).Where(g => g.Count() > 1).ToList();
            if (trungDiem.Count > 0) throw new InvalidOperationException($"{trungDiem.Count} cặp nút trùng điểm + tầng sau khi gộp cao độ – lỗi bộ ghi.");
            // ── Loại đường + chiều ──
            int soC = 0, soB = 0, soD = 0;
            var dao = new HashSet<int>();
            var soTangVuot = new Dictionary<int, int>();
            foreach (var t in m.Thanh)
            {
                var a = m.Nut[t.NutI]; var b = m.Nut[t.NutJ];
                int za = chiSoTangNut[a.Id], zb = chiSoTangNut[b.Id];
                if (za > zb || (za == zb && a.Diem == b.Diem)) dao.Add(t.Id);
                if (dao.Contains(t.Id)) (za, zb) = (zb, za);
                if (a.Diem == b.Diem) { t.LoaiE2k = "COLUMN"; t.Nhan = $"C{++soC}"; }
                else if (za == zb) { t.LoaiE2k = "BEAM"; t.Nhan = $"B{++soB}"; }
                else { t.LoaiE2k = "BRACE"; t.Nhan = $"D{++soD}"; }
                soTangVuot[t.Id] = zb - za;
            }
            int I(ThanhE t) => dao.Contains(t.Id) ? t.NutJ : t.NutI;
            int J(ThanhE t) => dao.Contains(t.Id) ? t.NutI : t.NutJ;

            using var w = new StreamWriter(duong, false, new UTF8Encoding(false)) { NewLine = "\r\n" };
            string ngayGhi = ngay ?? DateTime.Now.ToString("dd/MM/yyyy HH:mm", Iv);
            w.WriteLine($"$ File {Path.GetFileName(duong)} saved {ngayGhi} by {TenPhanMem.Ten} (nhaxuong etabs)");
            w.WriteLine("$ Mo hinh ket cau sinh tu MO HINH CONG TRINH trung tam - cung so do tinh voi bo giai noi luc (moc 6) va tiet dien da chon (moc 7).");
            w.WriteLine("$ TINH THEO THONG SO DA NHAP - KY SU CO CHUNG CHI KIEM TRA VA KY. Tai trong la gia tri TIEU CHUAN; he so gamma_f x psi nam trong to hop.");
            w.WriteLine($"$ Pham vi: {(m.PhamVi == PhamViEtabs.KhongGian ? "KHONG GIAN (khung ngang + cau kien doc nha)" : "KHUNG PHANG (chi khung ngang, giu UX RY RZ moi nut) - de doi chieu")}");
            w.WriteLine();
            w.WriteLine("$ PROGRAM INFORMATION");
            w.WriteLine($"  PROGRAM  \"ETABS\"  VERSION \"{PhienBanEtabs}\"");
            w.WriteLine();
            w.WriteLine("$ CONTROLS");
            w.WriteLine("  UNITS  \"KN\"  \"M\"  \"C\"  ");
            w.WriteLine($"  TITLE1  \"{DungMoHinhEtabs.BoDau(m.Ten)}\"  ");
            w.WriteLine($"  TITLE2  \"{TenPhanMem.Ten} - {(m.PhamVi == PhamViEtabs.KhongGian ? "khong gian" : "khung phang")} - tinh theo thong so da nhap, ky su kiem tra va ky\"  ");
            w.WriteLine("  PREFERENCE  MERGETOL 0.0001");
            w.WriteLine();

            w.WriteLine("$ STORIES - IN SEQUENCE FROM TOP");
            for (int i = zs.Count - 1; i >= 1; i--)
                w.WriteLine($"  STORY \"{tenTang[i]}\"  HEIGHT {S(zs[i] - zs[i - 1])}  ");
            w.WriteLine($"  STORY \"Base\"  ELEV {S(zs[0])} ");
            tk.Tang = zs.Count;
            w.WriteLine();

            w.WriteLine("$ GRIDS");
            w.WriteLine("  GRIDSYSTEM \"G1\"  TYPE \"CARTESIAN\"  BUBBLESIZE 1.25");
            foreach (var (ten, x) in m.TrucX) w.WriteLine($"  GRID \"G1\"  LABEL {Q(ten)}  DIR \"X\"  COORD {S(x)}  VISIBLE \"Yes\"  BUBBLELOC \"End\"  ");
            foreach (var (ten, y) in m.TrucY) w.WriteLine($"  GRID \"G1\"  LABEL {Q(ten)}  DIR \"Y\"  COORD {S(y)}  VISIBLE \"Yes\"  BUBBLELOC \"Start\"  ");
            w.WriteLine();

            w.WriteLine("$ MATERIAL PROPERTIES");
            foreach (var v in m.VatLieu)
            {
                w.WriteLine($"$ {DungMoHinhEtabs.BoDau(v.GhiChu)}");
                w.WriteLine($"  MATERIAL  {Q(v.Ten)}    TYPE \"{(v.Thep ? "Steel" : "Concrete")}\"    WEIGHTPERVOLUME {S(v.Gamma)}");
                w.WriteLine($"  MATERIAL  {Q(v.Ten)}    SYMTYPE \"Isotropic\"  E {S(v.E)}  U {S(v.U)}  A {v.HeSoNhiet.ToString("0.0###E+00", Iv)}");
                if (v.Thep) w.WriteLine($"  MATERIAL  {Q(v.Ten)}    FY {S(v.Fy)}  FU {S(v.Fu)}  FYE {S(v.Fy)}  FUE {S(v.Fu)}");
                else w.WriteLine($"  MATERIAL  {Q(v.Ten)}    FC {S(v.Fc)}");
            }
            tk.VatLieu = m.VatLieu.Count;
            w.WriteLine();

            w.WriteLine("$ FRAME SECTIONS");
            foreach (var t in m.TietDien)
            {
                string hd = t.Dang switch
                {
                    DangTietDien.I => $"SHAPE \"I/Wide Flange\"  D {S(t.D)}  B {S(t.B)}  TF {S(t.Tf)}  TW {S(t.Tw)}",
                    DangTietDien.ChuNhat => $"SHAPE \"Concrete Rectangular\"  D {S(t.D)}  B {S(t.B)}",
                    DangTietDien.C or DangTietDien.Z => $"SHAPE \"Channel\"  D {S(t.D)}  B {S(t.B)}  TF {S(t.Tw)}  TW {S(t.Tw)}",
                    DangTietDien.Tron => $"SHAPE \"Circle\"  D {S(t.D)}",
                    DangTietDien.Ong => $"SHAPE \"Pipe\"  D {S(t.D)}  T {S(t.Tw)}",
                    DangTietDien.L when t.SoThanh >= 2 => $"SHAPE \"Double Angle\"  D {S(t.D)}  B {S(2 * t.B + 0.01)}  TF {S(t.Tw)}  TW {S(t.Tw)}  DIS 0.01",
                    DangTietDien.L => $"SHAPE \"Angle\"  D {S(t.D)}  B {S(t.B)}  TF {S(t.Tw)}  TW {S(t.Tw)}",
                    _ => $"SHAPE \"Circle\"  D {S(Math.Sqrt(4 * t.A / Math.PI))}",
                };
                w.WriteLine($"  FRAMESECTION  {Q(t.Ten)}  MATERIAL {Q(t.VatLieu)}  {hd}");
                if (t.HeSoCanNong is { } hs) w.WriteLine($"  FRAMESECTION  {Q(t.Ten)}  AMOD {S(hs.A)}  I2MOD {S(hs.I22)}  I3MOD {S(hs.I33)}");
            }
            tk.TietDien = m.TietDien.Count;
            w.WriteLine();

            w.WriteLine("$ POINT COORDINATES");
            foreach (var kv in toaDoDiem.OrderBy(k => int.Parse(k.Key, Iv)))
                w.WriteLine($"  POINT \"{kv.Key}\"  {S(kv.Value.X)}  {S(kv.Value.Y)}");
            tk.Diem = diem.Count;
            tk.Nut = m.Nut.Count;
            w.WriteLine();

            w.WriteLine("$ LINE CONNECTIVITIES");
            foreach (var t in m.Thanh)
            {
                var a = m.Nut[I(t)]; var b = m.Nut[J(t)];
                w.WriteLine($"  LINE  \"{t.Nhan}\"  {t.LoaiE2k}  \"{a.Diem}\"  \"{b.Diem}\"  {soTangVuot[t.Id]}");
                if (t.LoaiE2k == "COLUMN") tk.Cot++; else if (t.LoaiE2k == "BEAM") tk.Dam++; else tk.Xien++;
            }
            w.WriteLine();

            w.WriteLine("$ POINT ASSIGNS");
            foreach (var n in m.Nut.Where(n => n.CoGiu))
            {
                var r = new List<string>();
                if (n.UX) r.Add("UX"); if (n.UY) r.Add("UY"); if (n.UZ) r.Add("UZ");
                if (n.RX) r.Add("RX"); if (n.RY) r.Add("RY"); if (n.RZ) r.Add("RZ");
                w.WriteLine($"  POINTASSIGN  \"{n.Diem}\"  \"{n.Tang}\"  RESTRAINT \"{string.Join(" ", r)}\"  ");
                tk.Goi++;
            }
            w.WriteLine();

            w.WriteLine("$ LINE ASSIGNS");
            foreach (var t in m.Thanh)
            {
                bool d = dao.Contains(t.Id);
                bool m3i = d ? t.M3J : t.M3I, m3j = d ? t.M3I : t.M3J, m2i = d ? t.M2J : t.M2I, m2j = d ? t.M2I : t.M2J;
                var rel = new List<string>();
                if (t.TI) rel.Add("TI");
                if (m2i) rel.Add("M2I"); if (m3i) rel.Add("M3I");
                if (m2j) rel.Add("M2J"); if (m3j) rel.Add("M3J");
                var sb = new StringBuilder($"  LINEASSIGN  \"{t.Nhan}\"  \"{m.Nut[J(t)].Tang}\"  SECTION {Q(t.TietDien)}");
                if (Math.Abs(t.Goc) > 1e-9) sb.Append($"  ANG {S(t.Goc)}");
                if (rel.Count > 0) sb.Append($"  RELEASE \"{string.Join(" ", rel)}\"");
                sb.Append("  MINNUMSTA 3  AUTOMESH \"YES\"  MESHATINTERSECTIONS \"YES\"  ");
                w.WriteLine(sb.ToString());
            }
            w.WriteLine();

            w.WriteLine("$ LOAD PATTERNS");
            foreach (var t in m.TruongHop)
            {
                w.WriteLine($"$ {t.Ma}: {DungMoHinhEtabs.BoDau(t.Ten)}");
                w.WriteLine($"  LOADPATTERN {Q(t.Ma)}  TYPE  \"{t.Loai}\"  SELFWEIGHT  0");
            }
            tk.TruongHop = m.TruongHop.Count;
            w.WriteLine();

            w.WriteLine("$ POINT OBJECT LOADS");
            foreach (var p in m.TaiNut)
            {
                var n = m.Nut[p.Nut];
                w.WriteLine($"  POINTLOAD  \"{n.Diem}\"  \"{n.Tang}\"  TYPE \"FORCE\"  LC {Q(p.TruongHop)}  FY {S(p.FY)}  FZ {S(p.FZ)}  MX {S(p.MX)}");
                tk.TaiNut++;
            }
            w.WriteLine();

            w.WriteLine("$ FRAME OBJECT LOADS");
            foreach (var q in m.TaiThanh)
            {
                var t = m.Thanh[q.Thanh];
                bool d = dao.Contains(t.Id);
                double f1 = d ? q.Q2 : q.Q1, f2 = d ? q.Q1 : q.Q2;
                string dir = q.Huong == 'Z' ? "GRAV" : "Y";
                if (q.Huong == 'Z') { f1 = -f1; f2 = -f2; } // GRAV dương hướng xuống
                string dau = $"  LINELOAD  \"{t.Nhan}\"  \"{m.Nut[J(t)].Tang}\"";
                if (Math.Abs(f1 - f2) < 1e-9) w.WriteLine($"{dau}  TYPE \"UNIFF\"  DIR \"{dir}\"  LC {Q(q.TruongHop)}  FVAL {S(f1)}");
                else w.WriteLine($"{dau}  TYPE \"TRAPF\"  DIR \"{dir}\"  LC {Q(q.TruongHop)}  FSTART {S(f1)}  FEND {S(f2)}  RDSTART 0  RDEND 1");
                tk.TaiThanh++;
            }
            w.WriteLine();

            w.WriteLine("$ LOAD CASES");
            foreach (var t in m.TruongHop)
            {
                w.WriteLine($"  LOADCASE {Q(t.Ma)}  TYPE  \"Linear Static\"  INITCOND  \"PRESET\"  ");
                w.WriteLine($"  LOADCASE {Q(t.Ma)}  LOADPAT  {Q(t.Ma)}  SF  1 ");
            }
            w.WriteLine();

            w.WriteLine("$ LOAD COMBINATIONS");
            foreach (var c in m.ToHop)
            {
                w.WriteLine($"$ {c.Ma} ({(c.TinhToan ? "TTGH I" : "TTGH II")}): {DungMoHinhEtabs.BoDau(c.MoTa)}");
                w.WriteLine($"  COMBO {Q(c.Ma)}  TYPE \"Linear Add\"  ");
                foreach (var (th, hs) in c.HeSo) w.WriteLine($"  COMBO {Q(c.Ma)}  LOADCASE {Q(th)}  SF {S(hs)} ");
            }
            foreach (var (ten, tinhToan) in new[] { ("BAO-TTGH1", true), ("BAO-TTGH2", false) })
            {
                var ds = m.ToHop.Where(c => c.TinhToan == tinhToan).ToList();
                if (ds.Count == 0) continue;
                w.WriteLine($"$ {ten}: bao cac to hop {(tinhToan ? "tinh toan (TTGH I)" : "tieu chuan (TTGH II)")}");
                w.WriteLine($"  COMBO \"{ten}\"  TYPE \"Envelope\"  ");
                foreach (var c in ds) w.WriteLine($"  COMBO \"{ten}\"  LOADCOMBO {Q(c.Ma)}  SF 1 ");
            }
            tk.ToHop = m.ToHop.Count;
            w.WriteLine();

            if (m.GiaThiet.Count > 0 || m.CanhBao.Count > 0)
            {
                w.WriteLine("$ GIA THIET KHI DUNG MO HINH (ghi chu, ETABS bo qua)");
                foreach (var g in m.GiaThiet) w.WriteLine("$   - " + DungMoHinhEtabs.BoDau(g));
                foreach (var g in m.CanhBao) w.WriteLine("$   ! " + DungMoHinhEtabs.BoDau(g));
                w.WriteLine();
            }
            w.WriteLine("$ END OF MODEL FILE");
            return tk;
        }
    }
}
