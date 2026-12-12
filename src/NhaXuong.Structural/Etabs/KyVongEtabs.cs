using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NhaXuong.Structural.NoiLuc;

namespace NhaXuong.Structural.Etabs
{
    /// <summary>Giá trị KỲ VỌNG khi mở tệp .e2k trong ETABS: nội lực hai đầu từng thanh khung, chuyển vị nút, phản lực gối
    /// của từng trường hợp tải – do bộ giải khung phẳng của phần mềm (mốc 6) tính trên chính sơ đồ đã xuất – kèm bao TTGH I tại hai đầu thanh,
    /// ánh xạ sang nhãn đường / điểm / tầng của tệp .e2k. Dùng cho tools/kiem_chung_e2k.py (giải lại tệp .e2k bằng PyNite) và để kỹ sư so trong ETABS.</summary>
    public static class KyVongEtabs
    {
        public sealed class KetQua
        {
            public int SoKhung;
            public double DuCanBangMax;
            /// <summary>Tổng tải tác dụng mỗi trường hợp (mọi khung): FY, FZ (kN).</summary>
            public Dictionary<string, (double FY, double FZ)> TongTai { get; } = new();
            /// <summary>Tổng phản lực mỗi trường hợp (mọi khung): RY, RZ (kN).</summary>
            public Dictionary<string, (double RY, double RZ)> TongPhanLuc { get; } = new();
        }

        public static KetQua Ghi(MoHinhEtabs m, IReadOnlyList<(string Ten, double X, SoDoKhung Sd)> khung, string duong, string khungDienHinh)
        {
            var kq = new KetQua { SoKhung = khung.Count };
            var cases = m.TruongHop.Select(t => t.Ma).ToList();
            using var fs = File.Create(duong);
            using var w = new Utf8JsonWriter(fs, new JsonWriterOptions { Indented = false, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
            w.WriteStartObject();
            w.WriteString("ten", m.Ten);
            w.WriteString("phamVi", m.PhamVi.ToString());
            w.WriteString("donVi", "kN, m, rad. N > 0 kéo; M trong mặt phẳng khung (quanh trục X tổng thể), dấu theo bộ giải phần mềm; uY, uZ, RY, RZ theo trục tổng thể.");
            w.WriteString("khungDienHinh", khungDienHinh);
            w.WriteStartArray("truongHop"); foreach (var c in cases) w.WriteStringValue(DungMoHinhEtabs.TenAscii(c)); w.WriteEndArray();
            w.WriteStartObject("toHop");
            foreach (var c in m.ToHop)
            {
                w.WriteStartObject(DungMoHinhEtabs.TenAscii(c.Ma));
                w.WriteBoolean("tinhToan", c.TinhToan);
                w.WriteStartObject("heSo"); foreach (var (th, hs) in c.HeSo) w.WriteNumber(DungMoHinhEtabs.TenAscii(th), hs); w.WriteEndObject();
                w.WriteEndObject();
            }
            w.WriteEndObject();

            var tongTai = cases.ToDictionary(c => c, c => (FY: 0.0, FZ: 0.0));
            var tongPl = cases.ToDictionary(c => c, c => (RY: 0.0, RZ: 0.0));
            w.WriteStartArray("khung");
            foreach (var (ten, x, sk) in khung)
            {
                var sd = sk.SoDo;
                var g = GiaiKhung.Giai(sd);
                var ci = cases.Select(c => sd.TruongHop.FindIndex(t => t.Ma == c)).ToArray();
                w.WriteStartObject();
                w.WriteString("ten", ten);
                w.WriteNumber("x", x);
                w.WriteStartArray("thanh");
                foreach (var ax in m.AnhXa.Where(a => a.Khung == ten))
                {
                    var t = sd.Thanh[ax.Thanh2D];
                    double l = sd.ChieuDai(t);
                    w.WriteStartObject();
                    w.WriteNumber("so", t.So);
                    w.WriteString("maKc", ax.MaKc);
                    w.WriteString("nhom", t.Loai);
                    w.WriteString("phanTu", t.PhanTu);
                    w.WriteNumber("xDau", Math.Round(t.XDau, 6));
                    w.WriteNumber("xCuoi", Math.Round(t.XCuoi, 6));
                    w.WriteStartArray("duong"); foreach (var id in ax.Thanh3D) w.WriteStringValue(m.Thanh[id].Nhan); w.WriteEndArray();
                    var nutDau = m.Nut[m.AnhXaNut[(ten, t.NutDau)]]; var nutCuoi = m.Nut[m.AnhXaNut[(ten, t.NutCuoi)]];
                    w.WriteString("dau", $"{nutDau.Diem}@{nutDau.Tang}");
                    w.WriteString("cuoi", $"{nutCuoi.Diem}@{nutCuoi.Tang}");
                    w.WriteNumber("dai", l);
                    // nội lực hai đầu: [case][đầu/cuối][N, V, M]
                    var nl = new List<double[][]>();
                    w.WriteStartArray("noiLuc");
                    for (int c = 0; c < cases.Count; c++)
                    {
                        double[] a = new double[3], b = new double[3];
                        if (ci[c] >= 0)
                        {
                            var r = g.KetQua[ci[c]];
                            var na = GiaiKhung.NoiLucTai(r, t.So, 0, l); var nb = GiaiKhung.NoiLucTai(r, t.So, l, l);
                            a = new[] { na.N, na.V, na.M }; b = new[] { nb.N, nb.V, nb.M };
                        }
                        nl.Add(new[] { a, b });
                        w.WriteStartArray(); foreach (var v in a.Concat(b)) w.WriteNumberValue(Math.Round(v, 9)); w.WriteEndArray();
                    }
                    w.WriteEndArray();
                    // Bao TTGH I của M, N tại hai đầu (cực trị theo mọi tổ hợp tính toán)
                    w.WriteStartObject("baoTTGH1");
                    for (int dau = 0; dau < 2; dau++)
                        for (int dl = 0; dl < 3; dl += 2)
                        {
                            double mx = double.NegativeInfinity, mn = double.PositiveInfinity; string thMx = "", thMn = "";
                            foreach (var th in m.ToHop.Where(h => h.TinhToan))
                            {
                                double v = 0;
                                foreach (var (ma, hs) in th.HeSo) { int c = cases.IndexOf(ma); if (c >= 0) v += hs * nl[c][dau][dl]; }
                                if (v > mx) { mx = v; thMx = th.Ma; }
                                if (v < mn) { mn = v; thMn = th.Ma; }
                            }
                            if (double.IsInfinity(mx)) continue;
                            string khoa = (dl == 0 ? "N" : "M") + (dau == 0 ? "dau" : "cuoi");
                            w.WriteStartArray(khoa);
                            w.WriteNumberValue(Math.Round(mx, 4)); w.WriteStringValue(DungMoHinhEtabs.TenAscii(thMx)); w.WriteNumberValue(Math.Round(mn, 4)); w.WriteStringValue(DungMoHinhEtabs.TenAscii(thMn));
                            w.WriteEndArray();
                        }
                    w.WriteEndObject();
                    w.WriteEndObject();
                }
                w.WriteEndArray();

                w.WriteStartArray("nut");
                foreach (var n in sd.Nut)
                {
                    var ne = m.Nut[m.AnhXaNut[(ten, n.So)]];
                    w.WriteStartObject();
                    w.WriteNumber("so", n.So);
                    w.WriteString("vt", $"{ne.Diem}@{ne.Tang}");
                    w.WriteString("ghiChu", n.GhiChu);
                    w.WriteStartArray("u");
                    for (int c = 0; c < cases.Count; c++)
                    {
                        w.WriteStartArray();
                        if (ci[c] >= 0) { var d = g.KetQua[ci[c]].ChuyenVi; w.WriteNumberValue(d[3 * n.So]); w.WriteNumberValue(d[3 * n.So + 1]); w.WriteNumberValue(d[3 * n.So + 2]); }
                        else { w.WriteNumberValue(0); w.WriteNumberValue(0); w.WriteNumberValue(0); }
                        w.WriteEndArray();
                    }
                    w.WriteEndArray();
                    if (n.Goi != LoaiGoi.Khong)
                    {
                        w.WriteStartArray("phanLuc");
                        for (int c = 0; c < cases.Count; c++)
                        {
                            w.WriteStartArray();
                            if (ci[c] >= 0 && g.KetQua[ci[c]].PhanLuc.TryGetValue(n.So, out var r)) foreach (var v in r) w.WriteNumberValue(v);
                            else { w.WriteNumberValue(0); w.WriteNumberValue(0); w.WriteNumberValue(0); }
                            w.WriteEndArray();
                        }
                        w.WriteEndArray();
                    }
                    w.WriteEndObject();
                }
                w.WriteEndArray();
                w.WriteEndObject();

                for (int c = 0; c < cases.Count; c++)
                {
                    if (ci[c] < 0) continue;
                    var r = g.KetQua[ci[c]];
                    var tt = tongTai[cases[c]]; tongTai[cases[c]] = (tt.FY + r.TongTai.FY, tt.FZ + r.TongTai.FZ);
                    var tp = tongPl[cases[c]];
                    tongPl[cases[c]] = (tp.RY + r.PhanLuc.Values.Sum(v => v[0]), tp.RZ + r.PhanLuc.Values.Sum(v => v[1]));
                    kq.DuCanBangMax = Math.Max(kq.DuCanBangMax, Math.Max(Math.Abs(r.DuCanBang.FY), Math.Abs(r.DuCanBang.FZ)));
                }
            }
            w.WriteEndArray();
            w.WriteStartObject("tongTai");
            foreach (var c in cases) { w.WriteStartArray(DungMoHinhEtabs.TenAscii(c)); w.WriteNumberValue(tongTai[c].FY); w.WriteNumberValue(tongTai[c].FZ); w.WriteEndArray(); }
            w.WriteEndObject();
            w.WriteEndObject();
            foreach (var c in cases) { kq.TongTai[c] = tongTai[c]; kq.TongPhanLuc[c] = tongPl[c]; }
            return kq;
        }

        /// <summary>Bảng tra nhãn: đường .e2k ↔ cấu kiện của phần mềm (CSV, UTF-8 có BOM để Excel đọc đúng dấu).</summary>
        public static void GhiBangTen(MoHinhEtabs m, string duong)
        {
            var sb = new StringBuilder();
            sb.AppendLine("duong_e2k;loai_e2k;tang_dau_J;tiet_dien;nhom;khung;ma_cau_kien;thanh_so_do;xI;yI;zI;xJ;yJ;zJ;khop");
            foreach (var t in m.Thanh)
            {
                var a = m.Nut[t.NutI]; var b = m.Nut[t.NutJ];
                var kh = new List<string>();
                if (t.M3I) kh.Add("M3I"); if (t.M3J) kh.Add("M3J"); if (t.M2I) kh.Add("M2I"); if (t.M2J) kh.Add("M2J"); if (t.TI) kh.Add("TI");
                string tg = a.Z > b.Z ? a.Tang : b.Tang;
                sb.AppendLine(string.Join(";", t.Nhan, t.LoaiE2k, tg, t.TietDien, t.Nhom, t.Khung, t.MaKc, t.Thanh2D,
                    F(a.X), F(a.Y), F(a.Z), F(b.X), F(b.Y), F(b.Z), string.Join(" ", kh)));
            }
            File.WriteAllText(duong, sb.ToString(), new UTF8Encoding(true));
            static string F(double v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
