using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace NhaXuong.Structural.Etabs
{
    /// <summary>Đọc lại tệp .e2k (bộ đọc độc lập với bộ ghi: chỉ dựa vào văn bản) và kiểm tra cấu trúc:
    /// mục bắt buộc, mọi tham chiếu (điểm, tầng, tiết diện, vật liệu, load pattern, load case, tổ hợp) đều tồn tại,
    /// chiều cao tầng dương, số tầng vượt của cột / thanh xiên khớp cao độ, không trùng nhãn, tổ hợp không rỗng;
    /// nếu có mô hình gốc thì dựng lại toạ độ 3D từng thanh và so với mô hình.</summary>
    public sealed class KiemTraE2k
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;

        public List<string> Loi { get; } = new();
        public List<string> ThongTin { get; } = new();
        public Dictionary<string, double> CaoDoTang { get; } = new();
        public Dictionary<string, (double X, double Y)> Diem { get; } = new();
        public Dictionary<string, (string Loai, string I, string J, int N)> Duong { get; } = new();
        public Dictionary<string, (string Tang, string TietDien)> GanDuong { get; } = new();
        public Dictionary<string, string> TietDien { get; } = new();
        public HashSet<string> VatLieu { get; } = new();
        public HashSet<string> Pattern { get; } = new();
        public HashSet<string> LoadCase { get; } = new();
        public Dictionary<string, List<(string Loai, string Ten, double HeSo)>> ToHop { get; } = new();
        public int SoTaiThanh, SoTaiNut, SoGoi;
        /// <summary>Tổng lực tác dụng mỗi load pattern tính lại từ tệp (tải nút + hợp lực tải thanh × chiều dài thanh dựng từ điểm + tầng): FX, FY, FZ (kN, Z hướng lên).</summary>
        public Dictionary<string, (double FX, double FY, double FZ)> TongTai { get; } = new();
        private readonly List<(string Duong, string Lc, string Dir, double F1, double F2, double R1, double R2)> _taiThanh = new();
        private readonly List<(string Lc, double FX, double FY, double FZ)> _taiNut = new();
        public bool Dat => Loi.Count == 0;

        /// <summary>Tách một dòng thành từ khoá / giá trị (chuỗi trong ngoặc kép giữ nguyên, bỏ ngoặc).</summary>
        public static List<string> Tach(string dong)
        {
            var r = new List<string>();
            int i = 0;
            while (i < dong.Length)
            {
                while (i < dong.Length && char.IsWhiteSpace(dong[i])) i++;
                if (i >= dong.Length) break;
                if (dong[i] == '"')
                {
                    int j = dong.IndexOf('"', i + 1);
                    if (j < 0) j = dong.Length;
                    r.Add(dong.Substring(i + 1, Math.Max(0, j - i - 1)));
                    i = j + 1;
                }
                else
                {
                    int j = i;
                    while (j < dong.Length && !char.IsWhiteSpace(dong[j])) j++;
                    r.Add(dong.Substring(i, j - i));
                    i = j;
                }
            }
            return r;
        }

        private static string? Gt(List<string> t, string khoa, int tu = 0)
        {
            for (int i = tu; i + 1 < t.Count; i++) if (t[i] == khoa) return t[i + 1];
            return null;
        }

        private static double So(string? s) => double.Parse(s ?? "nan", NumberStyles.Float, Iv);

        public static KiemTraE2k Doc(string duong, MoHinhEtabs? goc = null)
        {
            var k = new KiemTraE2k();
            k.Chay(File.ReadAllLines(duong), goc);
            return k;
        }

        private void Chay(string[] dong, MoHinhEtabs? goc)
        {
            string muc = "";
            var mucCo = new HashSet<string>();
            var tangTuTren = new List<(string Ten, double? H, double? Elev)>();
            var gan = new List<(string Diem, string Tang, string Loai, string Ten, int Dong)>();
            for (int so = 0; so < dong.Length; so++)
            {
                var d = dong[so];
                if (d.Any(c => c > 127)) Loi.Add($"Dòng {so + 1}: có ký tự ngoài ASCII.");
                var s = d.Trim();
                if (s.Length == 0) continue;
                if (s.StartsWith("$"))
                {
                    var ten = s.TrimStart('$').Trim();
                    if (ten == ten.ToUpperInvariant() && ten.Length > 0 && !ten.StartsWith("FILE") && !ten.Contains(":")) { muc = ten; mucCo.Add(ten); }
                    continue;
                }
                var t = Tach(s);
                if (t.Count == 0) continue;
                try
                {
                    switch (t[0])
                    {
                        case "STORY":
                            tangTuTren.Add((t[1], Gt(t, "HEIGHT") is { } h ? So(h) : null, Gt(t, "ELEV") is { } e ? So(e) : null));
                            break;
                        case "MATERIAL": VatLieu.Add(t[1]); break;
                        case "FRAMESECTION":
                            if (Gt(t, "MATERIAL") is { } vl)
                            {
                                if (TietDien.ContainsKey(t[1])) Loi.Add($"Dòng {so + 1}: tiết diện {t[1]} khai báo hai lần.");
                                TietDien[t[1]] = vl;
                                if (Gt(t, "SHAPE") == null) Loi.Add($"Dòng {so + 1}: tiết diện {t[1]} thiếu SHAPE.");
                                foreach (var kh in new[] { "D", "B", "TF", "TW", "T" })
                                    if (Gt(t, kh) is { } v && !(So(v) > 0)) Loi.Add($"Dòng {so + 1}: tiết diện {t[1]} có {kh} = {v} không dương.");
                            }
                            break;
                        case "POINT":
                            if (Diem.ContainsKey(t[1])) Loi.Add($"Dòng {so + 1}: điểm {t[1]} khai báo hai lần.");
                            Diem[t[1]] = (So(t[2]), So(t[3]));
                            break;
                        case "LINE":
                            if (Duong.ContainsKey(t[1])) Loi.Add($"Dòng {so + 1}: đường {t[1]} khai báo hai lần.");
                            Duong[t[1]] = (t[2], t[3], t[4], int.Parse(t[5], Iv));
                            break;
                        case "POINTASSIGN":
                            gan.Add((t[1], t[2], "POINT", "", so + 1));
                            if (Gt(t, "RESTRAINT") != null) SoGoi++;
                            break;
                        case "LINEASSIGN":
                            if (GanDuong.ContainsKey(t[1])) Loi.Add($"Dòng {so + 1}: đường {t[1]} được gán hai lần.");
                            GanDuong[t[1]] = (t[2], Gt(t, "SECTION") ?? "");
                            break;
                        case "LOADPATTERN": Pattern.Add(t[1]); break;
                        case "LOADCASE":
                            LoadCase.Add(t[1]);
                            if (Gt(t, "LOADPAT") is { } lp && !Pattern.Contains(lp)) Loi.Add($"Dòng {so + 1}: load case {t[1]} dùng pattern {lp} chưa khai báo.");
                            break;
                        case "POINTLOAD":
                            gan.Add((t[1], t[2], "POINTLOAD", Gt(t, "LC") ?? "", so + 1)); SoTaiNut++;
                            _taiNut.Add((Gt(t, "LC") ?? "", So(Gt(t, "FX") ?? "0"), So(Gt(t, "FY") ?? "0"), So(Gt(t, "FZ") ?? "0")));
                            break;
                        case "LINELOAD":
                            gan.Add((t[1], t[2], "LINELOAD", Gt(t, "LC") ?? "", so + 1)); SoTaiThanh++;
                            if (Gt(t, "TYPE") == "TRAPF" && (Gt(t, "FSTART") == null || Gt(t, "FEND") == null)) Loi.Add($"Dòng {so + 1}: tải hình thang thiếu FSTART/FEND.");
                            else if (Gt(t, "TYPE") == "TRAPF") _taiThanh.Add((t[1], Gt(t, "LC") ?? "", Gt(t, "DIR") ?? "", So(Gt(t, "FSTART")), So(Gt(t, "FEND")), So(Gt(t, "RDSTART")), So(Gt(t, "RDEND"))));
                            else if (Gt(t, "TYPE") == "UNIFF") _taiThanh.Add((t[1], Gt(t, "LC") ?? "", Gt(t, "DIR") ?? "", So(Gt(t, "FVAL")), So(Gt(t, "FVAL")), 0, 1));
                            else Loi.Add($"Dòng {so + 1}: loại tải thanh {Gt(t, "TYPE")} không dùng.");
                            break;
                        case "COMBO":
                            if (!ToHop.TryGetValue(t[1], out var ls)) ToHop[t[1]] = ls = new();
                            if (Gt(t, "LOADCASE") is { } lc) ls.Add(("CASE", lc, So(Gt(t, "SF"))));
                            else if (Gt(t, "LOADCOMBO") is { } lco) ls.Add(("COMBO", lco, So(Gt(t, "SF"))));
                            break;
                    }
                }
                catch (Exception ex) when (ex is FormatException or ArgumentOutOfRangeException)
                {
                    Loi.Add($"Dòng {so + 1}: không đọc được ({ex.GetType().Name}): {s}");
                }
            }

            foreach (var m in new[] { "PROGRAM INFORMATION", "CONTROLS", "STORIES - IN SEQUENCE FROM TOP", "GRIDS", "MATERIAL PROPERTIES", "FRAME SECTIONS", "POINT COORDINATES", "LINE CONNECTIVITIES", "POINT ASSIGNS", "LINE ASSIGNS", "LOAD PATTERNS", "LOAD CASES", "LOAD COMBINATIONS" })
                if (!mucCo.Contains(m)) Loi.Add($"Thiếu mục \"$ {m}\".");

            // Tầng: từ trên xuống, tầng cuối có ELEV
            if (tangTuTren.Count == 0) Loi.Add("Không có tầng nào.");
            else
            {
                var day = tangTuTren[tangTuTren.Count - 1];
                if (day.Elev == null) Loi.Add($"Tầng đáy {day.Ten} thiếu ELEV.");
                double z = day.Elev ?? 0;
                CaoDoTang[day.Ten] = z;
                for (int i = tangTuTren.Count - 2; i >= 0; i--)
                {
                    var tg = tangTuTren[i];
                    if (tg.H is not > 0) Loi.Add($"Tầng {tg.Ten}: HEIGHT phải dương.");
                    z += tg.H ?? 0;
                    if (CaoDoTang.ContainsKey(tg.Ten)) Loi.Add($"Tầng {tg.Ten} khai báo hai lần.");
                    CaoDoTang[tg.Ten] = z;
                }
            }
            var thuTu = CaoDoTang.OrderBy(x => x.Value).Select(x => x.Key).ToList();
            var chiSo = thuTu.Select((t, i) => (t, i)).ToDictionary(x => x.t, x => x.i);

            foreach (var kv in TietDien) if (!VatLieu.Contains(kv.Value)) Loi.Add($"Tiết diện {kv.Key} dùng vật liệu {kv.Value} chưa khai báo.");
            foreach (var kv in Duong)
            {
                var (loai, i, j, n) = kv.Value;
                if (!Diem.ContainsKey(i) || !Diem.ContainsKey(j)) Loi.Add($"Đường {kv.Key} nối điểm chưa khai báo ({i}, {j}).");
                if (loai is not ("COLUMN" or "BEAM" or "BRACE")) Loi.Add($"Đường {kv.Key}: loại {loai} không hợp lệ.");
                if (loai == "COLUMN" && i != j) Loi.Add($"Cột {kv.Key} phải nối cùng một điểm mặt bằng.");
                if (loai == "BEAM" && n != 0) Loi.Add($"Dầm {kv.Key} phải có số tầng vượt 0.");
                if (loai is "COLUMN" or "BRACE" && n < 1) Loi.Add($"{kv.Key}: cột / thanh xiên phải vượt ít nhất 1 tầng.");
                if (!GanDuong.TryGetValue(kv.Key, out var g)) { Loi.Add($"Đường {kv.Key} chưa được gán (LINEASSIGN)."); continue; }
                if (!chiSo.TryGetValue(g.Tang, out var ct)) { Loi.Add($"Đường {kv.Key} gán vào tầng {g.Tang} chưa khai báo."); continue; }
                if (ct - n < 0) Loi.Add($"Đường {kv.Key}: vượt {n} tầng từ {g.Tang} xuống dưới tầng đáy.");
                if (!TietDien.ContainsKey(g.TietDien)) Loi.Add($"Đường {kv.Key} dùng tiết diện {g.TietDien} chưa khai báo.");
            }
            foreach (var kv in GanDuong) if (!Duong.ContainsKey(kv.Key)) Loi.Add($"LINEASSIGN cho đường {kv.Key} chưa khai báo.");
            foreach (var (d, tg, loai, ten, so) in gan)
            {
                if (loai == "LINELOAD") { if (!GanDuong.TryGetValue(d, out var g) || g.Tang != tg) Loi.Add($"Dòng {so}: tải trên đường {d} tại tầng {tg} không khớp phép gán."); }
                else
                {
                    if (!Diem.ContainsKey(d)) Loi.Add($"Dòng {so}: điểm {d} chưa khai báo.");
                    if (!CaoDoTang.ContainsKey(tg)) Loi.Add($"Dòng {so}: tầng {tg} chưa khai báo.");
                }
                if (loai != "POINT" && !Pattern.Contains(ten)) Loi.Add($"Dòng {so}: load pattern {ten} chưa khai báo.");
            }
            foreach (var p in Pattern) if (!LoadCase.Contains(p)) Loi.Add($"Load pattern {p} không có load case cùng tên.");
            foreach (var kv in ToHop)
            {
                if (kv.Value.Count == 0) Loi.Add($"Tổ hợp {kv.Key} rỗng.");
                foreach (var (loai, ten, hs) in kv.Value)
                {
                    if (loai == "CASE" && !LoadCase.Contains(ten)) Loi.Add($"Tổ hợp {kv.Key} dùng load case {ten} chưa khai báo.");
                    if (loai == "COMBO" && !ToHop.ContainsKey(ten)) Loi.Add($"Tổ hợp {kv.Key} dùng tổ hợp {ten} chưa khai báo.");
                    if (double.IsNaN(hs)) Loi.Add($"Tổ hợp {kv.Key}: thiếu hệ số SF.");
                }
            }

            // Tổng lực mỗi pattern
            if (Loi.Count == 0)
            {
                foreach (var p in Pattern) TongTai[p] = (0, 0, 0);
                foreach (var (lc, fx, fy, fz) in _taiNut) { var v = TongTai[lc]; TongTai[lc] = (v.FX + fx, v.FY + fy, v.FZ + fz); }
                foreach (var (d, lc, dir, f1, f2, r1, r2) in _taiThanh)
                {
                    var dg = Duong[d]; var g = GanDuong[d];
                    double zJ = CaoDoTang[g.Tang], zI = CaoDoTang[thuTu[chiSo[g.Tang] - dg.N]];
                    var pi = Diem[dg.I]; var pj = Diem[dg.J];
                    double L = Math.Sqrt((pj.X - pi.X) * (pj.X - pi.X) + (pj.Y - pi.Y) * (pj.Y - pi.Y) + (zJ - zI) * (zJ - zI));
                    double r = (f1 + f2) / 2 * (r2 - r1) * L;
                    var v = TongTai[lc];
                    TongTai[lc] = dir switch
                    {
                        "GRAV" => (v.FX, v.FY, v.FZ - r),
                        "X" => (v.FX + r, v.FY, v.FZ),
                        "Y" => (v.FX, v.FY + r, v.FZ),
                        "Z" => (v.FX, v.FY, v.FZ + r),
                        _ => v,
                    };
                    if (dir is not ("GRAV" or "X" or "Y" or "Z")) Loi.Add($"Tải thanh {d}: phương {dir} chưa kiểm tra được.");
                }
            }

            // Dựng lại toạ độ hai đầu mỗi thanh, so với mô hình gốc
            if (goc != null && Loi.Count == 0)
            {
                double lech = 0; int soSo = 0;
                foreach (var t in goc.Thanh)
                {
                    if (!Duong.TryGetValue(t.Nhan, out var dg) || !GanDuong.TryGetValue(t.Nhan, out var g)) { Loi.Add($"Thanh {t.Id} ({t.MaKc}) không có trong tệp."); continue; }
                    double zJ = CaoDoTang[g.Tang], zI = CaoDoTang[thuTu[chiSo[g.Tang] - dg.N]];
                    var pi = Diem[dg.I]; var pj = Diem[dg.J];
                    var a = goc.Nut[t.NutI]; var b = goc.Nut[t.NutJ];
                    double d1 = Math.Max(Kc(pi.X, pi.Y, zI, a) , Kc(pj.X, pj.Y, zJ, b));
                    double d2 = Math.Max(Kc(pi.X, pi.Y, zI, b), Kc(pj.X, pj.Y, zJ, a));
                    lech = Math.Max(lech, Math.Min(d1, d2)); soSo++;
                    if (g.TietDien != DungMoHinhEtabs.TenAscii(t.TietDien)) Loi.Add($"Thanh {t.Nhan}: tiết diện {g.TietDien} ≠ {t.TietDien}.");
                }
                if (lech > 0.0011) Loi.Add(string.Format(Iv, "Toạ độ dựng lại từ tệp lệch mô hình tới {0:0.0} mm.", lech * 1000));
                ThongTin.Add(string.Format(Iv, "Dựng lại toạ độ {0} thanh từ điểm + tầng của tệp: lệch lớn nhất {1:0.000} mm so với mô hình.", soSo, lech * 1000));
            }
            ThongTin.Insert(0, $"Đọc lại: {CaoDoTang.Count} tầng, {Diem.Count} điểm, {Duong.Count} đường, {TietDien.Count} tiết diện, {VatLieu.Count} vật liệu, {SoGoi} gối, {Pattern.Count} load pattern, {LoadCase.Count} load case, {ToHop.Count} tổ hợp, {SoTaiThanh} tải thanh, {SoTaiNut} tải nút.");
        }

        private static double Kc(double x, double y, double z, NutE n) => Math.Sqrt((x - n.X) * (x - n.X) + (y - n.Y) * (y - n.Y) + (z - n.Z) * (z - n.Z));
    }
}
