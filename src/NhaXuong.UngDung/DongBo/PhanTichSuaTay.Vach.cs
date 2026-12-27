using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.UngDung.DongBo
{
    public sealed partial class PhanTichSuaTay
    {
        /// <summary>Một mảnh tường chữ nhật trên mặt bằng: chạy theo X (Ngang) hoặc theo Y, tim ở Tim, từ A đến B.</summary>
        private sealed record Manh(bool Ngang, double Tim, double A, double B, double Day, string Lop, NetCad[] Net, TuongDinhVi? W)
        {
            public double Dai => B - A;
            public bool CungDuong(Manh o) => Ngang == o.Ngang && Math.Abs(Tim - o.Tim) <= 3 && Math.Abs(Day - o.Day) <= 3;
        }

        private const string LopKinh = "NT-VACH KINH", LopAlc = "NT-VACH ALC";
        private string TenLop(string logic) => _chuan.Layer.FirstOrDefault(x => x.Ten == logic)?.TenGhi ?? logic;
        private bool LaLopTuong(string l) => new[] { TenLop("KT-TUONG"), TenLop("KT-TUONG-BAO"), TenLop("KT-VACH-PANEL"), TenLop("KT-VACH-KHAC"), LopKinh, LopAlc }.Any(t => t.Equals(l, StringComparison.OrdinalIgnoreCase));

        private VatLieuVach? VatLieuTheoLop(string l)
        {
            if (l.Equals(LopKinh, StringComparison.OrdinalIgnoreCase)) return null;
            if (l.Equals(LopAlc, StringComparison.OrdinalIgnoreCase)) return VatLieuVach.Block;
            if (l.Equals(TenLop("KT-VACH-PANEL"), StringComparison.OrdinalIgnoreCase)) return VatLieuVach.Panel;
            if (l.Equals(TenLop("KT-VACH-KHAC"), StringComparison.OrdinalIgnoreCase)) return VatLieuVach.ThachCao;
            return VatLieuVach.GachRong;
        }

        private static IEnumerable<Manh> CacManh(IEnumerable<NetCad> net, Func<Diem, Diem> doi)
        {
            var ds = net.ToList();
            foreach (var n in ds.Where(n => n.Loai == LoaiNet.DaTuyen))
            {
                // Chữ nhật song song trục: mọi đỉnh nằm ở góc hộp bao.
                var h = n.Bao; var d = n.D.Select(p => (Math.Round(p.X), Math.Round(p.Y))).Distinct().ToList();
                if (d.Count != 4 || n.D.Any(p => Math.Min(Math.Abs(p.X - h.XMin), Math.Abs(p.X - h.XMax)) > 1 || Math.Min(Math.Abs(p.Y - h.YMin), Math.Abs(p.Y - h.YMax)) > 1)) continue;
                var a = doi(new Diem(h.XMin, h.YMin)); var b = doi(new Diem(h.XMax, h.YMax)); var w = n.Nguon?.DoiTuong as TuongDinhVi;
                if (Math.Min(h.Rong, h.Cao) > 600) continue;
                // Mảnh ngắn cạnh cửa có thể ngắn hơn chiều dày tường: nhận cả hai phương, phương nào ghép được thì dùng.
                if (w != null ? w.Ngang : h.Rong >= h.Cao || h.Cao <= 600) yield return new Manh(true, (a.Y + b.Y) / 2, a.X, b.X, h.Cao, n.Lop, new[] { n }, w);
                if (w != null ? !w.Ngang : h.Cao >= h.Rong || h.Rong <= 600) yield return new Manh(false, (a.X + b.X) / 2, a.Y, b.Y, h.Rong, n.Lop, new[] { n }, w);
            }
            // Tường vẽ bằng hai nét song song (LINE hoặc polyline hai đỉnh).
            var net2 = ds.Where(n => n.Loai is LoaiNet.Duong or LoaiNet.DaTuyen && n.D.Count == 2 && Math.Min(n.Bao.Rong, n.Bao.Cao) < 1 && Math.Max(n.Bao.Rong, n.Bao.Cao) >= 300).ToList();
            var dung = new HashSet<NetCad>();
            foreach (var x in net2)
            {
                if (dung.Contains(x)) continue;
                bool ng = x.Bao.Rong > x.Bao.Cao;
                double Tim(NetCad n) => ng ? n.Bao.YMin : n.Bao.XMin; double A(NetCad n) => ng ? n.Bao.XMin : n.Bao.YMin; double B(NetCad n) => ng ? n.Bao.XMax : n.Bao.YMax;
                var y = net2.Where(n => n != x && !dung.Contains(n) && n.Bao.Rong > n.Bao.Cao == ng && n.Lop == x.Lop && Math.Abs(Tim(n) - Tim(x)) is >= 40 and <= 500
                        && Math.Min(B(n), B(x)) - Math.Max(A(n), A(x)) > 0.7 * Math.Max(B(x) - A(x), B(n) - A(n)))
                    .OrderBy(n => Math.Abs(Tim(n) - Tim(x))).FirstOrDefault();
                if (y == null) continue;
                dung.Add(x); dung.Add(y);
                double t = (Tim(x) + Tim(y)) / 2, a = Math.Min(A(x), A(y)), b = Math.Max(B(x), B(y));
                var p = doi(ng ? new Diem(a, t) : new Diem(t, a)); var q = doi(ng ? new Diem(b, t) : new Diem(t, b));
                yield return ng ? new Manh(true, p.Y, p.X, q.X, Math.Abs(Tim(x) - Tim(y)), x.Lop, new[] { x, y }, null) : new Manh(false, p.X, p.Y, q.Y, Math.Abs(Tim(x) - Tim(y)), x.Lop, new[] { x, y }, null);
            }
        }

        /// <summary>Nối các mảnh thẳng hàng cùng chiều dày; chỗ hở chỉ nối khi đúng là lỗ cửa.</summary>
        private static List<Manh> Noi(IEnumerable<Manh> ds, List<(Diem Tam, double Rong)> cua)
        {
            var kq = new List<Manh>();
            foreach (var m in ds.OrderBy(m => m.Ngang).ThenBy(m => m.Tim).ThenBy(m => m.A))
            {
                int k = kq.FindLastIndex(o => o.CungDuong(m) && o.Lop.Equals(m.Lop, StringComparison.OrdinalIgnoreCase) && (m.A <= o.B + 3 || LaLoCua(o.B, m.A)));
                bool LaLoCua(double a, double b) => cua.Any(c =>
                {
                    double t = m.Ngang ? c.Tam.Y : c.Tam.X, s = m.Ngang ? c.Tam.X : c.Tam.Y;
                    return Math.Abs(t - m.Tim) <= m.Day / 2 + 100 && s > a && s < b && b - a <= c.Rong + 120;
                });
                if (k >= 0) kq[k] = kq[k] with { B = Math.Max(kq[k].B, m.B), Net = kq[k].Net.Concat(m.Net).ToArray(), W = kq[k].W ?? m.W };
                else kq.Add(m);
            }
            return kq;
        }

        private static List<(double A, double B)> Tru(double a, double b, IEnumerable<Manh> phu)
        {
            var kq = new List<(double A, double B)> { (a, b) };
            foreach (var p in phu)
                kq = kq.SelectMany(k => p.B <= k.A || p.A >= k.B ? new[] { k } : new[] { (k.A, Math.Min(k.B, p.A)), (Math.Max(k.A, p.B), k.B) }.Where(x => x.Item2 > x.Item1 + 1)).ToList();
            return kq;
        }

        /// <summary>Tường phần mềm tự bố trí (tường bao, buồng thang…) đi theo trục vừa dời: không phải vách vẽ thêm.</summary>
        private bool LaTuongTheoTruc(Manh x, int tang)
        {
            if (_theoTruc.Value is not { } t) return false;
            double gt = x.Ngang ? t.Goc.Y : t.Goc.X, gd = x.Ngang ? t.Goc.X : t.Goc.Y;
            var phu = t.M.KienTruc.Tuong.Where(w => w.CoTang(tang) && w.Ngang == x.Ngang && Math.Abs(w.Day - x.Day) <= 3 && Math.Abs((w.Ngang ? w.Dau.Y : w.Dau.X) + gt - x.Tim) <= 3)
                .Select(w => x with { A = (w.Ngang ? Math.Min(w.Dau.X, w.Cuoi.X) : Math.Min(w.Dau.Y, w.Cuoi.Y)) + gd, B = (w.Ngang ? Math.Max(w.Dau.X, w.Cuoi.X) : Math.Max(w.Dau.Y, w.Cuoi.Y)) + gd });
            return Tru(x.A, x.B, phu).Sum(k => k.B - k.A) <= x.Day + 3;
        }

        private void RutVach()
        {
            var viec = new List<(ViecVach V, string MoTa, HinhDaKhop H)>();
            var buong = new List<(string Ma, int Vach, double Tim, double Cu, HinhDaKhop H)>();
            foreach (var h in _hinh.Where(h => LaMatBang(h) && h.NetPm.Any(n => n.Nguon?.DoiTuong is TuongDinhVi)))
            {
                if (!h.Moi.Any(n => LaLopTuong(n.Lop)) && !h.Mat.Any(n => n.Nguon?.DoiTuong is TuongDinhVi)) continue;
                var cua = h.NetPm.Where(n => n.Loai == LoaiNet.Khoi && n.Nguon?.DoiTuong is CuaDinhVi).Select(n => (n.D[0], ((CuaDinhVi)n.Nguon!.DoiTuong!).Rong))
                    .Concat(h.NetTep.Where(n => n.Loai == LoaiNet.Khoi && (_cuaTheoKhoi.ContainsKey(n.Chu) || LoaiTheoLop(n.Lop, 1000) != null)).Select(n => TamKhoi(h, n))).ToList();
                var pm = h.NetPm.Where(n => n.Nguon?.DoiTuong is TuongDinhVi).GroupBy(n => n.Nguon!.DoiTuong).SelectMany(g => Noi(CacManh(g, p => p), cua)).ToList();
                var tep = Noi(CacManh(h.NetTep.Where(n => LaLopTuong(n.Lop)), h.VeHinh), cua);
                // Mảnh ngắn nhận hai phương: bỏ phương không nằm trên tường nào.
                tep = tep.Where(m => m.Dai >= m.Day || pm.Any(p => p.CungDuong(m) && p.A <= m.B + 3 && p.B >= m.A - 3)).ToList();

                var mat = pm.Select(p => (P: p, Mat: Tru(p.A, p.B, tep.Where(t => t.CungDuong(p))).Where(k => k.B - k.A >= 60).ToList())).ToList();
                var moi = new List<Manh>();
                foreach (var t in tep)
                {
                    var du = Tru(t.A, t.B, pm.Where(p => p.CungDuong(t))).Where(k => k.B - k.A >= 60).ToList();
                    if (du.Count == 0) { foreach (var n in t.Net) _daHieu.Add(n); continue; }
                    moi.AddRange(du.Select(k => t with { A = k.A, B = k.B }));
                }
                var dungMoi = new HashSet<Manh>();
                VachNganKhaiBao Vach(Manh m, VachNganKhaiBao? goc) => new()
                {
                    Dau = m.Ngang ? new ToaDoKhaiBao { X = Tron(m.A), Y = Tron(m.Tim) } : new ToaDoKhaiBao { X = Tron(m.Tim), Y = Tron(m.A) },
                    Cuoi = m.Ngang ? new ToaDoKhaiBao { X = Tron(m.B), Y = Tron(m.Tim) } : new ToaDoKhaiBao { X = Tron(m.Tim), Y = Tron(m.B) },
                    Day = Tron(m.Day), Tang = h.Hinh.Tang, VatLieu = goc?.VatLieu ?? VatLieuTheoLop(m.Lop) ?? VatLieuVach.GachRong, Loai = goc?.Loai ?? LoaiVach.VachNgan, Cao = goc?.Cao,
                };
                // Vách buồng thang thoát nạn: dời vách thì thang bên trong đổi theo.
                var buongDoi = new HashSet<string>();
                foreach (var (p, m) in mat)
                {
                    if (BuongCua(p.W!) is not { } bt || m.Sum(k => k.B - k.A) < 0.5 * p.Dai) continue;
                    var nhom = moi.Where(q => !dungMoi.Contains(q) && q.Ngang == p.Ngang && Math.Abs(q.Day - p.Day) <= 3 && Math.Abs(q.Tim - p.Tim) is > 3 and <= 3000 && Math.Min(q.B, p.B + 3000) > Math.Max(q.A, p.A - 3000)
                            && q.Lop.Equals(p.Lop, StringComparison.OrdinalIgnoreCase))
                        .GroupBy(q => Math.Round(q.Tim)).Where(g => g.Sum(q => q.Dai) >= 0.5 * p.Dai).OrderBy(g => Math.Abs(g.Key - p.Tim)).FirstOrDefault();
                    if (nhom == null) continue;
                    foreach (var x in nhom) { dungMoi.Add(x); foreach (var n in x.Net) _daHieu.Add(n); }
                    buong.Add((bt.Ma, bt.Vach, Tron(nhom.First().Tim), p.Tim, h)); buongDoi.Add(bt.Ma);
                }
                foreach (var (p, m) in mat)
                {
                    if (BuongCua(p.W!) is { } bt && buongDoi.Contains(bt.Ma))
                    {
                        // Vách kề kéo dài, thu ngắn theo vách vừa dời: phần mềm tự nối.
                        foreach (var x in moi.Where(x => !dungMoi.Contains(x) && x.CungDuong(p) && x.A < p.B + 3000 && x.B > p.A - 3000).ToList()) { dungMoi.Add(x); foreach (var n in x.Net) _daHieu.Add(n); }
                        continue;
                    }
                    int? i = Regex.Match(p.W!.Nguon, @"^kienTruc\.vachNgan\[(\d+)\]$") is { Success: true } k ? int.Parse(k.Groups[1].Value) : null;
                    var noiThem = moi.Where(x => !dungMoi.Contains(x) && x.CungDuong(p) && (Math.Abs(x.A - p.B) <= 3 || Math.Abs(x.B - p.A) <= 3)).ToList();
                    if (m.Count == 0 && (noiThem.Count == 0 || i == null)) continue;
                    if (i == null)
                    {
                        _tuongTuDong.Add((h, p.W, new NetChuaHieu { Hinh = h.Ten, Lop = p.Lop, X = Tron(p.Net[0].Neo.X + h.Doi.X), Y = Tron(p.Net[0].Neo.Y + h.Doi.Y), MoTa = $"{(p.W.Loai == LoaiTuong.BaoChe ? "tường bao" : "tường")} {p.W.Ma} do phần mềm tự bố trí bị dời hoặc xoá; đổi bằng cách dời trục hoặc sửa ô nhập" }));
                        foreach (var x in noiThem) { dungMoi.Add(x); foreach (var n in x.Net) _daHieu.Add(n); }
                        continue;
                    }
                    var goc = _ct.KienTruc!.VachNgan[i.Value];
                    double a = p.A, b = p.B; string moTa;
                    if (m.Count == 1 && m[0].B - m[0].A >= p.Dai - 60)
                    {
                        // Cả vách không còn ở chỗ cũ: tìm vách mới song song, dài gần bằng.
                        var x = moi.Where(q => !dungMoi.Contains(q) && q.Ngang == p.Ngang && Math.Abs(q.Day - p.Day) <= 3 && Math.Abs(q.Dai - p.Dai) <= 0.5 * p.Dai && q.Lop.Equals(p.Lop, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(q => Math.Abs(q.Tim - p.Tim) + Math.Abs(q.A - p.A) + Math.Abs(q.B - p.B)).FirstOrDefault();
                        if (x == null) { viec.Add((new ViecVach { ChiSo = i, Goc = p.W }, $"Bỏ vách {p.W.Ma}", h)); continue; }
                        dungMoi.Add(x); foreach (var n in x.Net) _daHieu.Add(n);
                        var d = p.Ngang ? (x.A - p.A, x.Tim - p.Tim) : (x.Tim - p.Tim, x.A - p.A);
                        viec.Add((new ViecVach { ChiSo = i, Moi = Vach(x, goc), Goc = p.W, DoiTim = x.Tim - p.Tim, DoiA = x.A - p.A, DoiB = x.B - p.B }, $"Vách {p.W.Ma} dời {MoTaDoi(d.Item1, d.Item2)}, dài {Mm(x.Dai)}", h));
                        continue;
                    }
                    if (m.Any(k2 => k2.A > p.A + 60 && k2.B < p.B - 60)) { _chuaHieuSan.Add(new NetChuaHieu { Hinh = h.Ten, Lop = p.Lop, X = Tron((p.Ngang ? m[0].A : p.Tim) + h.Doi.X), Y = Tron((p.Ngang ? p.Tim : m[0].A) + h.Doi.Y), MoTa = $"vách {p.W.Ma} bị cắt hở ở giữa mà không có cửa; muốn có lỗ thì chèn block cửa vào" }); continue; }
                    foreach (var k2 in m) { if (k2.A <= p.A + 60) a = k2.B; else b = k2.A; }
                    foreach (var x in noiThem) { dungMoi.Add(x); foreach (var n in x.Net) _daHieu.Add(n); a = Math.Min(a, x.A); b = Math.Max(b, x.B); }
                    moTa = $"Vách {p.W.Ma} dài {Mm(p.Dai)} thành {Mm(b - a)}";
                    viec.Add((new ViecVach { ChiSo = i, Moi = Vach(p with { A = a, B = b }, goc), Goc = p.W, DoiA = a - p.A, DoiB = b - p.B }, moTa, h));
                }
                foreach (var x in moi.Where(x => !dungMoi.Contains(x) && x.Dai >= Math.Max(300, 2 * x.Day)))
                {
                    if (LaTuongTheoTruc(x, h.Hinh.Tang)) continue;
                    foreach (var n in x.Net) _daHieu.Add(n);
                    if (VatLieuTheoLop(x.Lop) == null) { GhiChuaHieu(h, x.Net[0], "vách kính: phần mềm chưa có loại vách này"); continue; }
                    var v = Vach(x, null);
                    viec.Add((new ViecVach { Moi = v }, $"Thêm vách {TenVatLieu(v.VatLieu)} dày {v.Day:0}, dài {Mm(x.Dai)}, cao {CaoVachMoi(v)}, từ ({Mm(v.Dau!.X)}, {Mm(v.Dau.Y)}) đến ({Mm(v.Cuoi!.X)}, {Mm(v.Cuoi.Y)}), tầng {v.Tang}", h));
                }
            }
            foreach (var g in buong.GroupBy(x => (x.Ma, x.Vach)))
            {
                double cu = g.First().Cu, tim = Chon($"Vách VT-{g.Key.Ma}-{g.Key.Vach}", g.Select(x => (x.Tim, x.H)), true)!.Value, d = tim - cu;
                ThayDoi.Add(new ThayDoi
                {
                    Loai = LoaiThayDoi.Vach, Buong = new ViecBuong { Ma = g.Key.Ma, Vach = g.Key.Vach, Tim = tim }, Hinh = TenHinh(g.Select(x => x.H)),
                    MoTa = $"Vách {(g.Key.Vach == 3 ? "trong" : "đầu")} buồng thang {g.Key.Ma} dời {MoTaDoi(g.Key.Vach == 3 ? 0 : d, g.Key.Vach == 3 ? d : 0)}, thang và mọi tầng đổi theo",
                });
            }
            // Mặt bằng xưởng và mặt bằng văn phòng cùng vẽ một vách: gộp.
            foreach (var g in viec.GroupBy(x => (x.V.ChiSo, x.V.Moi == null, x.V.Moi == null ? "" : $"{x.V.Moi.Tang}|{x.V.Moi.Dau!.X:0}|{x.V.Moi.Dau.Y:0}|{x.V.Moi.Cuoi!.X:0}|{x.V.Moi.Cuoi.Y:0}")))
                ThayDoi.Add(new ThayDoi { Loai = LoaiThayDoi.Vach, Vach = g.First().V, MoTa = g.First().MoTa, Hinh = TenHinh(g.Select(x => x.H)) });
        }

        private static (string Ma, int Vach)? BuongCua(TuongDinhVi w) =>
            Regex.Match(w.Ma, @"^VT-(TN\d+)-([123])$") is { Success: true } k ? (k.Groups[1].Value, int.Parse(k.Groups[2].Value)) : null;

        /// <summary>Vách vẽ thêm trên mặt bằng không cho biết chiều cao: để trống, lấy theo ô chiều cao tường ngăn của phương án.</summary>
        private string CaoVachMoi(VachNganKhaiBao v) =>
            _ct.KienTruc?.ChieuCaoTuong.VachNgan is double h ? $"{Mm(h)} (theo ô Tường ngăn)" : "tự tính theo tầng (nhập ô Cao nếu khác)";

        private static string TenVatLieu(VatLieuVach v) => v switch { VatLieuVach.GachDac => "gạch đặc", VatLieuVach.GachRong => "gạch rỗng", VatLieuVach.Block => "ALC / block", VatLieuVach.Panel => "panel", _ => "thạch cao" };
    }
}
