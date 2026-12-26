using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Structural.HoSo;

namespace NhaXuong.UngDung.DongBo
{
    /// <summary>
    /// Đọc bản vẽ CAD người dùng đã sửa tay, so với bản phần mềm vẽ từ cùng mô hình và rút ra các chỗ sửa: trục, cao độ, cột, vách ngăn, cửa.
    /// Mô hình chỉ có một, nên sửa ở mặt bằng thì mặt đứng, mặt cắt vẽ lại theo, và ngược lại.
    /// </summary>
    public sealed partial class PhanTichSuaTay
    {
        private readonly CongTrinh _ct;
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _chuan;
        private readonly TepCad _tep;
        private readonly List<HinhDaKhop> _hinh;
        private readonly Func<MoHinhDaDung, List<ToBanVe>> _cachVe;
        private readonly HashSet<NetCad> _daHieu = new();
        /// <summary>Dùng sau khi đã rút xong chỗ dời trục.</summary>
        private readonly Lazy<(MoHinhDaDung M, Diem2 Goc)?> _theoTruc;
        private readonly Dictionary<string, CuaDinhVi> _cuaTheoKhoi = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<NetChuaHieu> _chuaHieuSan = new();
        /// <summary>Tường tự bố trí khác với tệp; chỉ báo nếu sau khi áp các chỗ sửa (dời trục, cột) tường vẽ lại vẫn chưa đúng chỗ.</summary>
        private readonly List<(HinhDaKhop H, TuongDinhVi W, NetChuaHieu Net)> _tuongTuDong = new();

        /// <summary>Các hình tìm thấy trong tệp, kèm phần trăm nét còn y nguyên.</summary>
        public IReadOnlyList<(string Ten, double DiemKhop)> HinhTimThay => _hinh.Select(h => (h.Ten, h.DiemKhop)).ToList();
        public List<string> HinhKhongThay { get; } = new();
        public List<ThayDoi> ThayDoi { get; } = new();
        /// <summary>Chỗ hai hình sửa khác nhau hoặc phần mềm phải tự chọn cách hiểu.</summary>
        public List<string> CanhBao { get; } = new();

        /// <summary>Cao độ mặt sàn tầng t, kể cả tầng của khối văn phòng.</summary>
        private static double CotTang(MoHinhDaDung m, int t)
        {
            if (m.KienTruc.NhieuTang is { } nt) return t <= 1 ? 0 : nt.ZTang(Math.Min(t, nt.SoTang));
            var vp = m.CongTrinh.KhoiVanPhong;
            if (vp == null) return 0;
            double z = t <= 1 ? 0 : vp.CotNenTang1;
            for (int i = 1; i < t; i++) z += vp.CaoTang(i);
            return z;
        }

        /// <exception cref="System.IO.InvalidDataException">Không đọc được tệp, hoặc tệp không có hình nào của công trình này.</exception>
        public static PhanTichSuaTay Chay(CongTrinh ct, string tepCad, ChuanBanVe? chuan = null, ThuVienCua? thuVien = null, Action<string>? log = null)
        {
            log?.Invoke("Đang đọc tệp CAD…");
            return Chay(ct, TepCad.Doc(tepCad), chuan ?? ChuanBanVe.MacDinh(), thuVien, log);
        }

        internal static PhanTichSuaTay Chay(CongTrinh ct, TepCad tep, ChuanBanVe chuan, ThuVienCua? thuVien, Action<string>? log)
        {
            var d = DungCt(ct);
            if (!d.ThanhCong) throw new System.IO.InvalidDataException("Phương án đang nhập còn lỗi nên chưa so được với bản vẽ: " + string.Join("; ", d.ThongBao.Where(t => t.MucDo == Core.KiemTra.MucDo.Loi).Take(3).Select(t => t.NoiDung)));
            log?.Invoke("Đang tìm mặt bằng, mặt đứng, mặt cắt trong tệp…");
            var (tot, cach, toTot, diem) = TimCachVe(d.MoHinh!, tep, chuan, thuVien);
            // Bản vẽ xuất kèm bộ kết cấu có thiết kế tiết diện được vẽ theo tiết diện đã tính: phải so với đúng mô hình đó,
            // nếu không mọi cột đổi tiết diện đều bị hiểu nhầm là người dùng dời cột.
            bool daThietKe = false;
            if (GhiDaTinh(tep.Net) && !GhiDaTinh(tot.SelectMany(h => h.NetPm)) && MoHinhDaThietKe(ct, log)?.Ct is { } ct2 && DungCt(ct2) is { ThanhCong: true } d2)
            {
                var k2 = TimCachVe(d2.MoHinh!, tep, chuan, thuVien);
                if (k2.Diem > diem + 0.02) { (tot, cach, toTot, diem) = k2; ct = ct2; d = d2; daThietKe = true; }
            }
            if (tot.Count == 0)
                throw new System.IO.InvalidDataException("Tệp này không có mặt bằng, mặt đứng hay mặt cắt nào của phương án đang mở. Anh kiểm tra lại: đúng phương án đã dùng để xuất bản vẽ chưa, và các thông số trên hộp thoại có bị đổi sau khi xuất không.");
            var p = new PhanTichSuaTay(ct, d.MoHinh!, chuan, tep, tot, cach!);
            var daCo = tot.Select(h => h.ChiSo).ToList();
            for (int i = 0; i < toTot.Count; i++) if (!daCo.Contains(i)) p.HinhKhongThay.Add(toTot[i].Ten);
            if (daThietKe) p.CanhBao.Add("Bản vẽ này xuất kèm thiết kế tiết diện, nên phương án sau khi đồng bộ dùng luôn tiết diện cột, dầm đã tính.");
            p.RutRa();
            return p;
        }

        /// <summary>Dựng mô hình như khi xuất bản vẽ: đọc block cửa người dùng chọn trước (số cánh đo được không lưu trong tệp phương án).</summary>
        private static KetQuaDung DungCt(CongTrinh ct)
        {
            BlockCua.DienKichThuoc(ct, new Core.KiemTra.DanhSachThongBao());
            return DungMoHinh.Dung(ct);
        }

        /// <summary>Thử các cách trình bày, lấy cách khớp tệp nhất.</summary>
        private static (List<HinhDaKhop> Hinh, Func<MoHinhDaDung, List<ToBanVe>>? Cach, List<ToBanVe> To, double Diem) TimCachVe(MoHinhDaDung m, TepCad tep, ChuanBanVe chuan, ThuVienCua? thuVien)
        {
            (List<HinhDaKhop>, Func<MoHinhDaDung, List<ToBanVe>>?, List<ToBanVe>, double Diem) tot = (new(), null, new(), 0);
            foreach (var c in DoHinh.CacCachVe(chuan, thuVien))
            {
                var to = c(m);
                var h = DoHinh.Tim(to, tep, chuan);
                double s = h.Sum(x => x.DiemKhop);
                if (s > tot.Diem + 1e-6) tot = (h, c, to, s);
                if (h.Count > 0 && h.Average(x => x.DiemKhop) > 0.9995) break; // chắc chắn đúng cách trình bày; thấp hơn thì phải thử hết vì các cách chỉ khác nhau ở ghi chú, bảng
            }
            return tot;
        }

        /// <summary>Ghi chú trên bản vẽ cho biết tiết diện lấy từ bước thiết kế (cụm này có thể bị ngắt sang dòng sau).</summary>
        private static bool GhiDaTinh(IEnumerable<NetCad> net) => string.Join(" ", net.Where(n => n.Loai == LoaiNet.Chu).Select(n => n.Chu)).Contains("đã tính");

        /// <summary>Mô hình mang tiết diện đã tính, như <see cref="LapBoBanVe"/> dùng khi xuất kèm thiết kế; null nếu không thiết kế được.</summary>
        private static (CongTrinh Ct, bool Dat)? MoHinhDaThietKe(CongTrinh ct, Action<string>? log)
        {
            if (LapBoBanVe.ThietKeGanNhat is { } co && co.PhuongAn == JsonTuyChon.Ghi(ct) && DocGhiMoHinh.DocChuoi(co.DaThietKe).CongTrinh is { } san) return (san, co.Dat);
            string tam = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "nhaxuong_dongbo_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                log?.Invoke("Đang tính tiết diện để so với bản vẽ xuất kèm thiết kế kết cấu…");
                DocGhiMoHinh.GhiTep(ct, tam);
                var tk = ThietKeTongHop.Chay(tam, "", "THUYET-MINH.pdf", _ => { });
                return DocGhiMoHinh.DocChuoi(tk.JsonDaThietKe).CongTrinh is { } moi ? (moi, tk.Dat) : null;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.Text.Json.JsonException) { return null; }
            finally { try { System.IO.File.Delete(tam); } catch (System.IO.IOException) { } }
        }

        private PhanTichSuaTay(CongTrinh ct, MoHinhDaDung m, ChuanBanVe chuan, TepCad tep, List<HinhDaKhop> hinh, Func<MoHinhDaDung, List<ToBanVe>> cachVe)
        {
            _theoTruc = new Lazy<(MoHinhDaDung M, Diem2 Goc)?>(DungTheoTruc);
            _ct = ct; _m = m; _chuan = chuan; _tep = tep; _hinh = hinh; _cachVe = cachVe;
        }

        private void RutRa()
        {
            foreach (var c in _m.KienTruc.Cua) _cuaTheoKhoi[ThuVienCua.TenKhoi(c.Ma)] = c;
            foreach (var n in _hinh.SelectMany(h => h.NetPm))
                if (n.Loai == LoaiNet.Khoi && n.Nguon?.DoiTuong is CuaDinhVi c && !_cuaTheoKhoi.ContainsKey(n.Chu)) _cuaTheoKhoi[n.Chu] = c;
            RutTruc();
            RutCaoDo();
            RutCot();
            RutVach();
            RutCua();
        }

        private static string Mm(double v) => v.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.') + " mm";
        private static bool Khac(double a, double b, double du = 2) => Math.Abs(a - b) > du;
        private static double Cach(Diem a, Diem b) => (a - b).DoDai;
        private static Diem2 TayPhai(HinhDaKhop h) => new(h.Hinh.HuongNhin.Y, -h.Hinh.HuongNhin.X);
        private static bool LaMatBang(HinhDaKhop h) => h.Hinh.Loai == LoaiHinhVe.MatBang;

        private void GhiChuaHieu(HinhDaKhop h, NetCad n, string moTa) =>
            _chuaHieuSan.Add(new NetChuaHieu { Hinh = h.Ten, Lop = n.Lop, MoTa = moTa, X = Math.Round(n.Neo.X), Y = Math.Round(n.Neo.Y) });

        /// <summary>Ghép nét phần mềm bị mất với nét mới trong tệp, gần nhau ghép trước.</summary>
        private static List<(NetCad Cu, NetCad Moi)> Ghep(HinhDaKhop h, IEnumerable<NetCad> cu, IEnumerable<NetCad> moi, Func<NetCad, NetCad, bool> hop, Func<NetCad, NetCad, double>? xa = null)
        {
            var a = cu.ToList(); var b = moi.ToList();
            var cap = a.SelectMany(x => b.Where(y => hop(x, y)).Select(y => (x, y, d: xa?.Invoke(x, y) ?? Cach(x.D[0], h.VeHinh(y.D[0]))))).OrderBy(t => t.d);
            var dungA = new HashSet<NetCad>(); var dungB = new HashSet<NetCad>(); var kq = new List<(NetCad, NetCad)>();
            foreach (var (x, y, d) in cap)
                if (!double.IsInfinity(d) && !dungA.Contains(x) && !dungB.Contains(y)) { dungA.Add(x); dungB.Add(y); kq.Add((x, y)); }
            return kq;
        }

        /// <summary>Nhiều hình cùng sửa một giá trị: giống nhau thì gộp, khác nhau thì lấy theo thứ tự ưu tiên và báo.</summary>
        private double? Chon(string cai, IEnumerable<(double V, HinhDaKhop H)> ds, bool uuTienMatBang)
        {
            var l = ds.OrderBy(x => LaMatBang(x.H) == uuTienMatBang ? 0 : 1).ToList();
            if (l.Count == 0) return null;
            var khac = l.Where(x => Khac(x.V, l[0].V, 5)).GroupBy(x => Math.Round(x.V)).Select(g => $"{Mm(g.Key)} trên {g.First().H.Ten}").ToList();
            if (khac.Count > 0) CanhBao.Add($"{cai}: hai hình sửa khác nhau. Lấy {Mm(l[0].V)} theo {l[0].H.Ten}, bỏ {string.Join(", ", khac)}.");
            return l[0].V;
        }

        private static string TenHinh(IEnumerable<HinhDaKhop> ds) => string.Join(", ", ds.Select(h => h.Ten).Distinct());

        // ───────────── trục ─────────────

        private void RutTruc()
        {
            var qs = new Dictionary<Truc, List<(double V, HinhDaKhop H)>>();
            foreach (var h in _hinh)
            {
                bool La(NetCad n) => n.Loai == LoaiNet.Khoi && n.Chu.Equals(MatBangCoSo.KhoiDauTruc, StringComparison.OrdinalIgnoreCase);
                foreach (var (cu, moi) in Ghep(h, h.Mat.Where(La), h.Moi.Where(La), (a, b) => a.ThuocTinh == b.ThuocTinh))
                {
                    _daHieu.Add(moi);
                    var t = _m.LuoiTruc.Tim(cu.ThuocTinh);
                    if (t == null) { GhiChuaHieu(h, moi, $"đầu trục {cu.ThuocTinh} của khối văn phòng bị dời, phần mềm chưa nhận"); continue; }
                    var p = h.VeHinh(moi.D[0]);
                    var r = TayPhai(h);
                    double v = LaMatBang(h) ? (t.Phuong == PhuongTruc.Ngang ? p.X : p.Y) : t.Phuong == PhuongTruc.Ngang ? p.X / r.X : p.X / r.Y;
                    if (!Khac(v, t.ToaDo)) continue; // chỉ kéo dài / thu ngắn đường trục
                    if (!qs.TryGetValue(t, out var l)) qs[t] = l = new();
                    l.Add((v, h));
                }
                foreach (var n in h.Moi.Where(n => La(n) && !_daHieu.Contains(n)))
                {
                    _daHieu.Add(n);
                    GhiChuaHieu(h, n, $"đầu trục \"{n.ThuocTinh}\" thêm mới; muốn thêm trục thì nhập ở ô bước cột / nhịp / trục phụ");
                }
            }
            foreach (var kv in qs)
            {
                double v = Math.Round(Chon($"Trục {kv.Key.Ten}", kv.Value, true)!.Value);
                ThayDoi.Add(new ThayDoi
                {
                    Loai = LoaiThayDoi.Truc, Hinh = TenHinh(kv.Value.Select(x => x.H)), Truc = new ViecTruc { T = kv.Key, ToaDo = v },
                    MoTa = $"Trục {kv.Key.Ten} dời {Mm(Math.Abs(v - kv.Key.ToaDo))} {(v > kv.Key.ToaDo ? "ra xa" : "về phía")} trục {(kv.Key.Phuong == PhuongTruc.Ngang ? _m.LuoiTruc.TrucNgang[0].Ten : _m.LuoiTruc.TrucDoc[0].Ten)}",
                });
            }
        }

        // ───────────── cao độ ─────────────

        private static double? DocCaoDo(string s)
        {
            var m = Regex.Match(s.Replace(" ", ""), @"^([+\-±]?)(\d+)[.,](\d{3})$");
            if (!m.Success) return null;
            double v = double.Parse(m.Groups[2].Value + "." + m.Groups[3].Value, CultureInfo.InvariantCulture) * 1000;
            return m.Groups[1].Value == "-" ? -v : v;
        }

        private void RutCaoDo()
        {
            var qs = new Dictionary<string, List<(double V, double Cu, HinhDaKhop H)>>();
            foreach (var h in _hinh.Where(h => !LaMatBang(h)))
            {
                bool Cu(NetCad n) => n.Loai == LoaiNet.Chu && n.Nguon?.DoiTuong is MocCaoDo;
                foreach (var (cu, moi) in Ghep(h, h.Mat.Where(Cu), h.Moi.Where(n => n.Loai == LoaiNet.Chu && DocCaoDo(n.Chu) != null),
                             (a, b) => a.Lop.Equals(b.Lop, StringComparison.OrdinalIgnoreCase) && Math.Abs(a.D[0].X - h.VeHinh(b.D[0]).X) < 8 * a.R))
                {
                    var moc = (MocCaoDo)cu.Nguon!.DoiTuong!;
                    double doc = DocCaoDo(moi.Chu)!.Value, dz = h.VeHinh(moi.D[0]).Y - cu.D[0].Y, z = moc.Z;
                    if (Khac(doc, moc.Z, 0.6)) z = doc;
                    else if (Khac(dz, 0))
                    {
                        // Chữ dời theo đường cao độ thì là sửa cao độ; chỉ dời chữ cho dễ đọc thì bỏ qua.
                        bool Muc(NetCad n, double y) => n.Loai == LoaiNet.Duong && !Khac(n.Bao.YMin, y) && !Khac(n.Bao.YMax, y);
                        if (h.Mat.Any(n => Muc(n, moc.Z)) && h.Moi.Any(n => Muc(n, moc.Z + dz + h.Doi.Y))) z = moc.Z + dz;
                    }
                    if (!Khac(z, moc.Z, 0.6)) continue;
                    _daHieu.Add(moi);
                    var ten = moc.Ten.FirstOrDefault(t => t == TenCaoDo.DinhCot || t == TenCaoDo.DinhMai || LaSanTang(t) != null);
                    if (ten == null) { GhiChuaHieu(h, moi, $"cao độ {string.Join(", ", moc.Ten)} đổi thành {moi.Chu}, phần mềm chưa đổi được từ bản vẽ; anh sửa ở ô nhập tương ứng"); continue; }
                    if (!qs.TryGetValue(ten, out var l)) qs[ten] = l = new();
                    l.Add((Math.Round(z), moc.Z, h));
                }
            }
            foreach (var kv in qs)
            {
                double v = Chon("Cao độ " + kv.Key, kv.Value.Select(x => (x.V, x.H)), false)!.Value;
                ThayDoi.Add(new ThayDoi
                {
                    Loai = LoaiThayDoi.CaoDo, Hinh = TenHinh(kv.Value.Select(x => x.H)), CaoDo = new ViecCaoDo { Ten = kv.Key, ZCu = kv.Value[0].Cu, Z = v },
                    MoTa = $"Cao độ {kv.Key.ToLowerInvariant()} đổi từ {Mm(kv.Value[0].Cu)} thành {Mm(v)}",
                });
            }
        }

        private int? LaSanTang(string ten) => _m.KienTruc.NhieuTang != null && Regex.Match(ten, @"^SÀN TẦNG (\d+)$") is { Success: true } k ? int.Parse(k.Groups[1].Value, CultureInfo.InvariantCulture) : null;

        // ───────────── cột ─────────────

        private void RutCot()
        {
            var sua = new Dictionary<CotDinhVi, List<(Diem2? P, HinhDaKhop H)>>();
            var them = new List<(Diem2 P, HinhDaKhop H)>();
            bool LaKhoiCot(NetCad n) => n.Loai == LoaiNet.Khoi && n.Chu.StartsWith("NX_COT_", StringComparison.OrdinalIgnoreCase);
            foreach (var h in _hinh.Where(LaMatBang))
            {
                var cu = h.Mat.Where(n => LaKhoiCot(n) && n.Nguon!.DoiTuong is CotDinhVi).ToList();
                var moi = h.Moi.Where(LaKhoiCot).ToList();
                var cap = Ghep(h, cu, moi, (a, b) => a.Chu.Equals(b.Chu, StringComparison.OrdinalIgnoreCase));
                void Ghi(CotDinhVi c, Diem2? p) { if (!sua.TryGetValue(c, out var l)) sua[c] = l = new(); l.Add((p, h)); }
                foreach (var (a, b) in cap)
                {
                    _daHieu.Add(b);
                    var p = h.VeHinh(b.D[0]); var c = (CotDinhVi)a.Nguon!.DoiTuong!;
                    if (Khac(p.X, c.X) || Khac(p.Y, c.Y)) Ghi(c, new Diem2(Math.Round(p.X), Math.Round(p.Y)));
                    else GhiChuaHieu(h, b, $"cột {c.ViTri} bị xoay hoặc phóng to; cỡ cột sửa ở ô kích thước cột");
                }
                foreach (var a in cu.Where(a => cap.All(k => k.Cu != a)))
                {
                    var c = (CotDinhVi)a.Nguon!.DoiTuong!;
                    if (BiPha(h, a.D[0], Math.Max(c.KichThuocX, c.KichThuocY), out var net)) { GhiChuaHieu(h, net, $"cột {c.ViTri} đã bị phá block (explode), phần mềm giữ nguyên cột cũ"); continue; }
                    Ghi(c, null);
                }
                foreach (var b in moi.Where(b => cap.All(k => k.Moi != b)))
                {
                    _daHieu.Add(b);
                    var p = h.VeHinh(b.D[0]);
                    them.Add((new Diem2(Math.Round(p.X), Math.Round(p.Y)), h));
                }
            }
            foreach (var kv in sua)
            {
                var c = kv.Key; var hs = TenHinh(kv.Value.Select(x => x.H));
                var doi = kv.Value.Where(x => x.P != null).ToList();
                if (doi.Count == 0) { ThayDoi.Add(new ThayDoi { Loai = LoaiThayDoi.Cot, Hinh = hs, Cot = new ViecCot { Goc = c }, MoTa = $"Bỏ cột {c.ViTri}" }); continue; }
                if (doi.Count < kv.Value.Count) CanhBao.Add($"Cột {c.ViTri} bị xoá ở hình này nhưng dời ở hình khác: lấy theo chỗ dời.");
                var p = new Diem2(Chon($"Cột {c.ViTri} theo phương dọc nhà", doi.Select(x => (x.P!.Value.X, x.H)), true)!.Value, Chon($"Cột {c.ViTri} theo phương ngang nhà", doi.Select(x => (x.P!.Value.Y, x.H)), true)!.Value);
                ThayDoi.Add(new ThayDoi { Loai = LoaiThayDoi.Cot, Hinh = hs, Cot = new ViecCot { Goc = c, Moi = p }, MoTa = $"Cột {c.ViTri} dời {MoTaDoi(p.X - c.X, p.Y - c.Y)}" });
            }
            foreach (var g in GomTrung(them, x => x.P))
                ThayDoi.Add(new ThayDoi { Loai = LoaiThayDoi.Cot, Hinh = TenHinh(g.Select(x => x.H)), Cot = new ViecCot { Moi = g[0].P }, MoTa = $"Thêm cột tại ({Mm(g[0].P.X)}, {Mm(g[0].P.Y)}) tính từ trục 1-A" });
        }

        private static string MoTaDoi(double dx, double dy)
        {
            var ds = new List<string>();
            if (Khac(dx, 0)) ds.Add($"{Mm(Math.Abs(dx))} {(dx > 0 ? "sang phải" : "sang trái")}");
            if (Khac(dy, 0)) ds.Add($"{Mm(Math.Abs(dy))} {(dy > 0 ? "lên trên" : "xuống dưới")}");
            return string.Join(", ", ds) + " (theo mặt bằng)";
        }

        private static List<List<T>> GomTrung<T>(IEnumerable<T> ds, Func<T, Diem2> vt)
        {
            var kq = new List<List<T>>();
            foreach (var x in ds)
            {
                var g = kq.FirstOrDefault(k => (vt(k[0]) - vt(x)).DoDai < 100);
                if (g == null) kq.Add(new List<T> { x }); else g.Add(x);
            }
            return kq;
        }

        /// <summary>Block mất nhưng tại chỗ có nhiều nét rời mới: người dùng đã phá block chứ không xoá.</summary>
        private bool BiPha(HinhDaKhop h, Diem tam, double co, out NetCad net)
        {
            var o = Hop.TuTamVaKichThuoc(tam, 1.3 * co, 1.3 * co);
            var ds = h.Moi.Where(n => n.Loai is LoaiNet.Duong or LoaiNet.DaTuyen or LoaiNet.Cung or LoaiNet.Tron && !LaLopTuong(n.Lop) && TrongHop(o, h.VeHinh(n.Bao.Tam)) && n.Bao.Rong <= 1.3 * co && n.Bao.Cao <= 1.3 * co).ToList();
            net = ds.FirstOrDefault()!;
            if (ds.Count < 2) return false;
            foreach (var n in ds) _daHieu.Add(n);
            return true;
        }

        private static bool TrongHop(Hop o, Diem p) => p.X >= o.XMin && p.X <= o.XMax && p.Y >= o.YMin && p.Y <= o.YMax;

        // ───────────── cửa ─────────────

        private sealed class QuanSat { public ViecCua V = null!; public HinhDaKhop H = null!; }

        /// <summary>Bề rộng, cao (theo hộp bao) của định nghĩa block trong tệp so với bản phần mềm: người dùng sửa block bằng BEDIT / REFEDIT.</summary>
        private (double DRong, double DCao) KhoiDaSua(HinhDaKhop h, string ten)
        {
            if (!h.To.Khoi.TryGetValue(ten, out var k) || k.NguonNgoai != null || k.ThucThe.Count == 0) return (0, 0);
            var pm = NetPhanMem.Doi(k.ThucThe, _chuan); var tep = _tep.NetKhoi(ten);
            if (pm.Count == 0 || tep.Count == 0) return (0, 0);
            var a = pm.Select(n => n.Bao).Aggregate((x, y) => x.Gop(y)); var b = tep.Select(n => n.Bao).Aggregate((x, y) => x.Gop(y));
            double dr = b.Rong - a.Rong, dc = b.Cao - a.Cao;
            return (Math.Abs(dr) > 5 ? dr : 0, Math.Abs(dc) > 5 ? dc : 0);
        }

        private LoaiCua? LoaiTheoLop(string lop, double rong)
        {
            string L(string t) => _chuan.Layer.FirstOrDefault(x => x.Ten == t)?.TenGhi ?? t;
            bool La(string t) => lop.Equals(L(t), StringComparison.OrdinalIgnoreCase);
            if (La(ThuVienCua.LopSo)) return LoaiCua.CuaSo;
            if (La(ThuVienCua.LopCuon)) return LoaiCua.CuaCuon;
            if (La(ThuVienCua.LopCua)) return rong >= CuaDinhVi.RongHaiCanh ? LoaiCua.CuaDi2Canh : LoaiCua.CuaDi1Canh;
            return null;
        }

        private void RutCua()
        {
            var sua = new List<QuanSat>(); var them = new List<QuanSat>();
            foreach (var h in _hinh) { if (LaMatBang(h)) CuaMatBang(h, sua, them); else CuaMatDung(h, sua, them); }

            foreach (var g in sua.GroupBy(q => q.V.Goc!))
            {
                var c = g.Key; string ten = $"Cửa {c.Ma} ({c.ViTri})", hs = TenHinh(g.Select(q => q.H));
                var ds = g.Where(q => !q.V.Xoa).ToList();
                if (ds.Count == 0) { ThayDoi.Add(new ThayDoi { Loai = LoaiThayDoi.Cua, Hinh = hs, Cua = new ViecCua { Goc = c, Xoa = true }, MoTa = "Bỏ " + char.ToLowerInvariant(ten[0]) + ten.Substring(1) }); continue; }
                if (ds.Count < g.Count()) CanhBao.Add($"{ten} bị xoá ở hình này nhưng sửa ở hình khác: giữ cửa, lấy theo chỗ sửa.");
                IEnumerable<(double, HinhDaKhop)> Lay(Func<ViecCua, double?> f) => ds.Where(q => f(q.V) != null).Select(q => (f(q.V)!.Value, q.H));
                var v = new ViecCua
                {
                    Goc = c, Tang = c.Tang,
                    X = Chon(ten + ", vị trí", Lay(q => q.X), true), Y = Chon(ten + ", vị trí", Lay(q => q.Y), true),
                    Rong = Chon(ten + ", bề rộng", Lay(q => q.Rong), true), Cao = Chon(ten + ", chiều cao", Lay(q => q.Cao), false), Z = Chon(ten + ", cao độ đáy", Lay(q => q.Z), false),
                    HuongMo = ds.Select(q => q.V.HuongMo).FirstOrDefault(x => x != null), BanLe = ds.Select(q => q.V.BanLe).FirstOrDefault(x => x != null), Loai = ds.Select(q => q.V.Loai).FirstOrDefault(x => x != null),
                };
                ThayDoi.Add(new ThayDoi { Loai = LoaiThayDoi.Cua, Hinh = hs, Cua = v, MoTa = ten + " " + MoTaSua(c, v) });
            }
            foreach (var g in GomThem(them))
            {
                var mb = g.FirstOrDefault(q => LaMatBang(q.H)); var md = g.FirstOrDefault(q => !LaMatBang(q.H)); var a = (mb ?? md!).V;
                var v = new ViecCua { Loai = a.Loai, Tang = a.Tang, X = a.X, Y = a.Y, Rong = a.Rong, Cao = (md?.V ?? a).Cao, Z = (md?.V ?? a).Z, HuongMo = mb?.V.HuongMo, BanLe = mb?.V.BanLe, Mau = a.Mau ?? md?.V.Mau };
                bool doan = md == null && a.Mau == null;
                ThayDoi.Add(new ThayDoi
                {
                    Loai = LoaiThayDoi.Cua, Hinh = TenHinh(g.Select(q => q.H)), Cua = v,
                    MoTa = $"Thêm {TenLoai(v.Loai!.Value)} {v.Rong:0} x {v.Cao:0}, đáy cửa ở cao độ {Mm(v.Z!.Value)}, tầng {v.Tang}, tim cửa tại ({Mm(v.X!.Value)}, {Mm(v.Y!.Value)}) tính từ trục 1-A"
                           + (doan ? "; chiều cao và cao độ đáy là phần mềm tạm lấy, sửa trên mặt đứng nếu khác" : ""),
                });
            }
        }

        private static IEnumerable<List<QuanSat>> GomThem(List<QuanSat> ds)
        {
            var kq = new List<List<QuanSat>>();
            foreach (var q in ds)
            {
                // Cùng một cửa vẽ thêm trên cả mặt bằng và mặt đứng; hai cửa chồng nhau trên cùng một hình là hai cửa.
                var g = kq.FirstOrDefault(k => k[0].V.Tang == q.V.Tang && Math.Abs(k[0].V.X!.Value - q.V.X!.Value) < 400 && Math.Abs(k[0].V.Y!.Value - q.V.Y!.Value) < 400 && k.All(x => x.H != q.H)
                    && (!k.Any(x => !LaMatBang(x.H)) || LaMatBang(q.H) || !Khac(k.First(x => !LaMatBang(x.H)).V.Z!.Value, q.V.Z!.Value, 50)));
                if (g == null) kq.Add(new List<QuanSat> { q }); else g.Add(q);
            }
            return kq;
        }

        internal static string TenLoai(LoaiCua l) => l switch
        {
            LoaiCua.CuaCuon => "cửa cuốn", LoaiCua.CuaTruot => "cửa trượt", LoaiCua.CuaDi1Canh => "cửa đi 1 cánh", LoaiCua.CuaDi2Canh => "cửa đi 2 cánh",
            LoaiCua.CuaThoatHiem => "cửa thoát hiểm", LoaiCua.CuaSo => "cửa sổ", LoaiCua.Louver => "louver", _ => "cửa trời",
        };

        private string MoTaSua(CuaDinhVi c, ViecCua v)
        {
            var ds = new List<string>();
            if (v.Loai is LoaiCua l) ds.Add("đổi thành " + TenLoai(l));
            if (v.X != null || v.Y != null) ds.Add("dời " + MoTaDoi((v.X ?? c.Tam.X) - c.Tam.X, (v.Y ?? c.Tam.Y) - c.Tam.Y));
            if (v.Rong != null) ds.Add($"rộng {c.Rong:0} thành {v.Rong:0}");
            if (v.Cao != null) ds.Add($"cao {c.Cao:0} thành {v.Cao:0}");
            if (v.Z is double z) { double z0 = CotTang(_m, c.Tang) + c.CaoDoBau; ds.Add($"đáy cửa {(z > z0 ? "nâng" : "hạ")} {Mm(Math.Abs(z - z0))}"); }
            if (v.HuongMo is HuongMoCua hm) ds.Add(hm == HuongMoCua.RaNgoai ? "mở ra ngoài" : "mở vào trong");
            if (v.BanLe != null) ds.Add("đổi bên bản lề");
            return string.Join(", ", ds);
        }

        private static double Tron(double v) => Math.Round(v);

        private void CuaMatBang(HinhDaKhop h, List<QuanSat> sua, List<QuanSat> them)
        {
            bool LaCua(NetCad n) => n.Loai == LoaiNet.Khoi && n.Chu.StartsWith("NX_CUA_", StringComparison.OrdinalIgnoreCase);
            // Nhãn gộp "CS1/LV1": một block trên mặt bằng đứng cho cả chồng cửa cùng chỗ.
            var coVe = new HashSet<CuaDinhVi>(h.NetPm.Where(n => n.Nguon?.DoiTuong is CuaDinhVi).Select(n => (CuaDinhVi)n.Nguon!.DoiTuong!));
            IEnumerable<CuaDinhVi> Chong(CuaDinhVi c) => new[] { c }.Concat(_m.KienTruc.Cua.Where(o => o != c && o.Tang == c.Tang && o.Loai != LoaiCua.CuaTroi && !coVe.Contains(o) && (o.Tam - c.Tam).DoDai < 15));

            // Block được sửa ngay trong định nghĩa: mọi cửa dùng block đó đổi bề rộng theo.
            foreach (var g in h.NetPm.Where(n => LaCua(n) && n.Nguon!.DoiTuong is CuaDinhVi).GroupBy(n => n.Chu))
            {
                double dr = KhoiDaSua(h, g.Key).DRong;
                if (dr == 0 || !h.NetTep.Any(n => n.Loai == LoaiNet.Khoi && n.Chu.Equals(g.Key, StringComparison.OrdinalIgnoreCase))) continue;
                foreach (var n in g) foreach (var c in Chong((CuaDinhVi)n.Nguon!.DoiTuong!)) sua.Add(new QuanSat { H = h, V = new ViecCua { Goc = c, Rong = Tron(c.Rong + dr) } });
            }

            var cu = h.Mat.Where(n => LaCua(n) && n.Nguon!.DoiTuong is CuaDinhVi).ToList();
            var moi = h.Moi.Where(n => LaCua(n) || n.Loai == LoaiNet.Khoi && LoaiTheoLop(n.Lop, 1000) != null).ToList();
            var cap = Ghep(h, cu, moi, (a, b) => a.Chu.Equals(b.Chu, StringComparison.OrdinalIgnoreCase));
            // Thay block khác tại chỗ cũ.
            cap.AddRange(Ghep(h, cu.Where(a => cap.All(k => k.Cu != a)), moi.Where(b => cap.All(k => k.Moi != b)), (a, b) => Cach(a.D[0], TamKhoi(h, b).Tam) < 0.6 * ((CuaDinhVi)a.Nguon!.DoiTuong!).Rong));
            foreach (var (a, b) in cap)
            {
                _daHieu.Add(b);
                var c = (CuaDinhVi)a.Nguon!.DoiTuong!;
                bool cungKhoi = a.Chu.Equals(b.Chu, StringComparison.OrdinalIgnoreCase);
                var (tam, rong) = TamKhoi(h, b);
                double? rongMoi = null; LoaiCua? loai = null;
                if (cungKhoi) { if (Khac(Math.Abs(b.Sx), Math.Abs(a.Sx), 0.0005)) rongMoi = Tron((c.Rong + KhoiDaSua(h, b.Chu).DRong) * Math.Abs(b.Sx / a.Sx)); }
                else
                {
                    if (Khac(rong, c.Rong, 5)) rongMoi = Tron(rong);
                    var l = _cuaTheoKhoi.TryGetValue(b.Chu, out var mau) ? mau.Loai : LoaiTheoLop(b.Lop, rong);
                    if (l != null && l != c.Loai) loai = l;
                }
                var (hm, bl) = Mo(c.Huong, c.PhapTuyenTrong, b);
                bool quay = c.Loai is LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh or LoaiCua.CuaThoatHiem && cungKhoi;
                foreach (var o in Chong(c))
                {
                    var v = new ViecCua { Goc = o, Rong = rongMoi, Loai = o == c ? loai : null };
                    if (Khac(tam.X, c.Tam.X)) v.X = Tron(tam.X);
                    if (Khac(tam.Y, c.Tam.Y)) v.Y = Tron(tam.Y);
                    // Nếu cửa được chuyển sang tường khác phương thì giữ hướng mở cũ.
                    if (quay && o == c && Math.Abs(Math.Sin((b.Goc - a.Goc) * Math.PI / 180)) < 0.1) { if (hm != c.HuongMo) v.HuongMo = hm; if (bl != c.BanLe) v.BanLe = bl; }
                    if (v.CoSua) sua.Add(new QuanSat { H = h, V = v });
                }
            }
            foreach (var a in cu.Where(a => cap.All(k => k.Cu != a)))
            {
                var c = (CuaDinhVi)a.Nguon!.DoiTuong!;
                if (BiPha(h, a.D[0], c.Rong, out var net)) { GhiChuaHieu(h, net, $"cửa {c.Ma} ({c.ViTri}) đã bị phá block (explode), phần mềm giữ nguyên cửa cũ"); continue; }
                foreach (var o in Chong(c)) sua.Add(new QuanSat { H = h, V = new ViecCua { Goc = o, Xoa = true } });
            }
            foreach (var b in moi.Where(b => cap.All(k => k.Moi != b)))
            {
                _daHieu.Add(b);
                var (tam, rong) = TamKhoi(h, b);
                _cuaTheoKhoi.TryGetValue(b.Chu, out var mau);
                var loai = mau?.Loai ?? LoaiTheoLop(b.Lop, rong);
                if (loai == null || rong < 200 || rong > 20000) { GhiChuaHieu(h, b, $"block \"{b.Chu}\" chưa rõ là cửa gì"); continue; }
                mau ??= _m.KienTruc.Cua.Where(c => c.Loai == loai).OrderBy(c => Math.Abs(c.Rong - rong)).FirstOrDefault();
                bool dungMau = mau != null && !Khac(mau.Rong, rong, 1);
                var (cao, bau) = mau != null ? (mau.Cao, mau.CaoDoBau) : loai switch { LoaiCua.CuaSo => (1200.0, 900.0), LoaiCua.CuaCuon => (4000.0, 0.0), _ => (2200.0, 0.0) };
                double g = b.Goc * Math.PI / 180; var huong = new Diem2(Math.Cos(g), Math.Sin(g));
                var tuong = TuongGan(tam, h.Hinh.Tang);
                if (tuong == null) { GhiChuaHieu(h, b, $"block cửa \"{b.Chu}\" không nằm trên tường nào của phần mềm (vách mới vẽ thì phần mềm đặt cửa khi nhận được vách)"); }
                var (hm, bl) = tuong != null ? Mo(tuong.Huong, tuong.PhapTuyenTrong, b) : (HuongMoCua.VaoTrong, BanLeCua.Trai);
                them.Add(new QuanSat { H = h, V = new ViecCua { Loai = loai, Tang = h.Hinh.Tang, X = Tron(tam.X), Y = Tron(tam.Y), Rong = Tron(rong), Cao = cao, Z = CotTang(_m, h.Hinh.Tang) + bau, HuongMo = hm, BanLe = bl, Mau = dungMau || _cuaTheoKhoi.ContainsKey(b.Chu) ? mau : null } });
            }
        }

        private TuongDinhVi? TuongGan(Diem p, int tang)
        {
            var q = new Diem2(p.X, p.Y);
            return _m.KienTruc.Tuong.Where(w => w.CoTang(tang) && w.ThamSo(q) >= 0 && w.ThamSo(q) <= w.ChieuDai && Math.Abs(w.KhoangCachPhapTuyen(q)) <= w.Day / 2 + 400).OrderBy(w => Math.Abs(w.KhoangCachPhapTuyen(q))).FirstOrDefault();
        }

        /// <summary>Tim và bề rộng của một block cửa đã chèn. Block của phần mềm có gốc ở tim cửa; block lạ thì lấy theo hộp bao.</summary>
        private (Diem Tam, double Rong) TamKhoi(HinhDaKhop h, NetCad b)
        {
            if (_cuaTheoKhoi.TryGetValue(b.Chu, out var c)) return (h.VeHinh(b.D[0]), (c.Rong + KhoiDaSua(h, b.Chu).DRong) * Math.Abs(b.Sx));
            var net = _tep.NetKhoi(b.Chu);
            if (net.Count == 0) return (h.VeHinh(b.D[0]), 0);
            var o = net.Select(n => n.Loai == LoaiNet.Cung ? new Hop(n.D[0].X, n.D[0].Y, n.D[0].X, n.D[0].Y) : n.Bao).Aggregate((x, y) => x.Gop(y));
            var tam = TepCad.DoiCho(o.Tam, b);
            // Block cửa thường có gốc ở mép hoặc tim tường: theo phương dày tường lấy điểm chèn.
            double g = b.Goc * Math.PI / 180; var d = new Diem(Math.Cos(g), Math.Sin(g)); var v = tam - b.D[0];
            double doc = v.X * d.X + v.Y * d.Y;
            return (h.VeHinh(b.D[0] + d * doc), o.Rong * Math.Abs(b.Sx));
        }

        /// <summary>Hướng mở và bên bản lề từ cách lật, xoay block (ngược lại với cách <see cref="MatBangKienTruc"/> chèn).</summary>
        private static (HuongMoCua, BanLeCua) Mo(Diem2 huong, Diem2 trong, NetCad b)
        {
            double g = b.Goc * Math.PI / 180; var d = new Diem2(Math.Cos(g), Math.Sin(g));
            var phia = d.Xoay90 * (b.Sy < 0 ? -1 : 1); var le = d * (b.Sx < 0 ? 1 : -1);
            return (phia.Nhan(trong) >= 0 ? HuongMoCua.VaoTrong : HuongMoCua.RaNgoai, le.Nhan(huong) > 0 ? BanLeCua.Phai : BanLeCua.Trai);
        }

        private void CuaMatDung(HinhDaKhop h, List<QuanSat> sua, List<QuanSat> them)
        {
            bool LaCua(NetCad n) => n.Loai == LoaiNet.Khoi && n.Chu.StartsWith(HinhDungCoSo.KhoiCuaDung, StringComparison.OrdinalIgnoreCase);
            var r = TayPhai(h); bool theoX = Math.Abs(r.X) > 0.5;
            void DatNgang(ViecCua v, double u) { if (theoX) v.X = Tron(u / r.X); else v.Y = Tron(u / r.Y); }

            foreach (var g in h.NetPm.Where(n => LaCua(n) && n.Nguon!.DoiTuong is CuaDinhVi).GroupBy(n => n.Chu))
            {
                var (dr, dc) = KhoiDaSua(h, g.Key);
                if (dr == 0 && dc == 0 || !h.NetTep.Any(n => n.Loai == LoaiNet.Khoi && n.Chu.Equals(g.Key, StringComparison.OrdinalIgnoreCase))) continue;
                foreach (var n in g) { var c = (CuaDinhVi)n.Nguon!.DoiTuong!; sua.Add(new QuanSat { H = h, V = new ViecCua { Goc = c, Rong = dr != 0 ? Tron(c.Rong + dr) : null, Cao = dc != 0 ? Tron(c.Cao + dc) : null } }); }
            }
            var cu = h.Mat.Where(n => LaCua(n) && n.Nguon!.DoiTuong is CuaDinhVi).ToList();
            var moi = h.Moi.Where(LaCua).ToList();
            var cap = Ghep(h, cu, moi, (a, b) => a.Chu.Equals(b.Chu, StringComparison.OrdinalIgnoreCase));
            cap.AddRange(Ghep(h, cu.Where(a => cap.All(k => k.Cu != a)), moi.Where(b => cap.All(k => k.Moi != b)), (a, b) => _cuaTheoKhoi.ContainsKey(b.Chu) && Cach(a.D[0], h.VeHinh(b.D[0])) < 0.6 * ((CuaDinhVi)a.Nguon!.DoiTuong!).Rong));
            foreach (var (a, b) in cap)
            {
                _daHieu.Add(b);
                var c = (CuaDinhVi)a.Nguon!.DoiTuong!; var mau = a.Chu.Equals(b.Chu, StringComparison.OrdinalIgnoreCase) ? c : _cuaTheoKhoi[b.Chu];
                var (dr, dc) = KhoiDaSua(h, b.Chu);
                double w = (mau.Rong + dr) * Math.Abs(b.Sx), cao = (mau.Cao + dc) * Math.Abs(b.Sy);
                var p = h.VeHinh(b.D[0]);
                double uc = p.X + (b.Sx < 0 ? -w : w) / 2, z = b.Sy < 0 ? p.Y - cao : p.Y;
                double uc0 = a.D[0].X + c.Rong / 2;
                var v = new ViecCua { Goc = c };
                if (Khac(uc, uc0)) DatNgang(v, uc);
                if (Khac(z, a.D[0].Y)) v.Z = Tron(z);
                if (Khac(w, c.Rong)) v.Rong = Tron(w);
                if (Khac(cao, c.Cao)) v.Cao = Tron(cao);
                if (mau.Loai != c.Loai) v.Loai = mau.Loai;
                if (v.CoSua) sua.Add(new QuanSat { H = h, V = v });
            }
            foreach (var a in cu.Where(a => cap.All(k => k.Cu != a)))
            {
                var c = (CuaDinhVi)a.Nguon!.DoiTuong!;
                if (BiPha(h, new Diem(a.D[0].X + c.Rong / 2, a.D[0].Y + c.Cao / 2), Math.Max(c.Rong, c.Cao), out var net)) { GhiChuaHieu(h, net, $"cửa {c.Ma} ({c.ViTri}) đã bị phá block (explode), phần mềm giữ nguyên cửa cũ"); continue; }
                sua.Add(new QuanSat { H = h, V = new ViecCua { Goc = c, Xoa = true } });
            }
            foreach (var b in moi.Where(b => cap.All(k => k.Moi != b)))
            {
                _daHieu.Add(b);
                if (!_cuaTheoKhoi.TryGetValue(b.Chu, out var mau)) { GhiChuaHieu(h, b, $"block cửa \"{b.Chu}\" không có trong phương án"); continue; }
                var (dr, dc) = KhoiDaSua(h, b.Chu);
                double w = (mau.Rong + dr) * Math.Abs(b.Sx), cao = (mau.Cao + dc) * Math.Abs(b.Sy); var p = h.VeHinh(b.D[0]);
                double uc = p.X + (b.Sx < 0 ? -w : w) / 2, z = b.Sy < 0 ? p.Y - cao : p.Y;
                int tang = 1; int soTang = Math.Max(_m.KienTruc.SoTangXuong, mau.Tang);
                for (int t = 2; t <= soTang; t++) if (z >= CotTang(_m, t) - 50) tang = t;
                // Tường của cửa: tường các cửa khác cùng hình đang nằm trên, gần tầng này nhất.
                var tuong = h.NetPm.Where(LaCua).Select(n => (n.Nguon!.DoiTuong as CuaDinhVi)?.Tuong).Where(t => t != null && t.CoTang(tang)).Distinct()
                    .FirstOrDefault(t => { double s0 = t!.Dau.Nhan(r), s1 = t.Cuoi.Nhan(r); return uc >= Math.Min(s0, s1) - 1 && uc <= Math.Max(s0, s1) + 1; });
                if (tuong == null) { GhiChuaHieu(h, b, $"cửa thêm {mau.Ma} chưa rõ nằm trên tường nào; anh thêm trên mặt bằng"); continue; }
                var v = new ViecCua { Loai = mau.Loai, Tang = tang, Rong = Tron(w), Cao = Tron(cao), Z = Tron(z), Mau = mau, X = Tron(tuong.Dau.X), Y = Tron(tuong.Dau.Y) };
                DatNgang(v, uc);
                them.Add(new QuanSat { H = h, V = v });
            }
        }
    }
}
