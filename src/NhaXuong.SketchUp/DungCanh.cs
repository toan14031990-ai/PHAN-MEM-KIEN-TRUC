using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.SketchUp
{
    /// <summary>Dựng cảnh SketchUp từ mô hình công trình. Vị trí, kích thước lấy từ <see cref="MoHinh3D"/> (chung với IFC, Revit) và mô hình
    /// kiến trúc, nên khớp bản vẽ; phần này chỉ thêm chi tiết hình (khung cửa, kính, sóng tôn, lan can) và vật liệu.</summary>
    public sealed partial class DungCanh
    {
        private readonly MoHinhDaDung _m;
        private readonly MoHinh3D _m3;
        private readonly ChuanBanVe _chuan;
        private readonly CanhSketchUp _c = new();
        private readonly Dictionary<string, TuongDinhVi> _tuong;

        private readonly PhoiMau _mau;

        private DungCanh(MoHinhDaDung m, ChuanBanVe chuan, PhoiMau mau)
        {
            _m = m; _chuan = chuan; _mau = mau;
            _m3 = DungMoHinh3D.Dung(m);
            // Nóc gió dựng riêng ở NocGio(): có cánh, bụng, sóng tôn.
            _m3.PhanTu.RemoveAll(p => p.Nhom is NhomPhanTu.KhungNocGio or NhomPhanTu.XaGoNocGio or NhomPhanTu.TonNocGio);
            _tuong = m.KienTruc.Tuong.GroupBy(w => w.Ma).ToDictionary(g => g.Key, g => g.First());
        }

        /// <param name="canhQuan">null: theo ô "Cảnh quan quanh nhà" của phương án.</param>
        public static CanhSketchUp Dung(MoHinhDaDung m, ChuanBanVe? chuan = null, PhoiMau? mau = null, bool? canhQuan = null) =>
            new DungCanh(m, chuan ?? ChuanBanVe.MacDinh(), mau ?? PhoiMau.MacDinh()).Dung(canhQuan ?? m.CongTrinh.KienTruc?.CanhQuan == true);

        private CanhSketchUp Dung(bool canhQuan)
        {
            _c.Ten = _m3.TenCongTrinh;
            // Tấm ốp dựng trước để sóng tôn chừa chỗ, không lấp ló qua mặt ốp.
            ChonMatTien();
            _c.RaTien = _raTien;
            MatNgoai();
            foreach (var p in _m3.PhanTu)
                switch (p)
                {
                    case Thanh3D t: foreach (var q in CatTaiCua(CatTaiBanDe(t))) Thanh(q); break;
                    case Tuong3D w: Tuong(w); break;
                    case San3D s: San(s); break;
                    case MatMai3D mm: Mai(mm); break;
                    case Mong3D g: Mong(g); break;
                    case Coc3D c: Coc(c); break;
                    case Cua3D c: Cua(c); break;
                }
            ChanCotThep();
            var kt = _m.KienTruc;
            NepGoc();
            foreach (var n in kt.Mai.Noc) UpNoc(n);
            if (kt.Mai.ChanMai is { } cm) UpChanMai(cm);
            foreach (var c in kt.Mai.CuaTroi) if (c.Loai == LoaiThongGioMai.NocGio) NocGio(c); else CuaTroi(c);
            foreach (var mx in kt.Mai.MangXoi) Mang(mx);
            foreach (var c in PhuKienMau.Canopy(_m, _chuan)) Canopy(c);
            if (PhuKienMau.ThangLenMai(_m, _chuan) is { } tm) ThangMai(tm);
            foreach (var g in kt.CauThang.GroupBy(t => t.Ma))
            {
                int dinh = g.Max(t => t.TangDinh);
                foreach (var t in g) CauThang(t, t.TangDinh == dinh);
            }
            VachWc();
            San_NgoaiNha();
            DatGocNhin();
            if (canhQuan) CanhQuan();
            DatQuayVideo();
            if (kt.ThietBiVs.Count > 0) _c.ChuaXuat.Add("Thiết bị vệ sinh (xí, tiểu, lavabo).");
            if (_m.KetCau.DamCauTrucDs.Count > 0) _c.ChuaXuat.Add("Ray, vai cột và cầu trục (đã có dầm cầu trục).");
            _c.ChuaXuat.Add("Bản mã, bu lông liên kết khung (đã có bản đế, bu lông neo chân cột), cốt thép.");
            return _c;
        }

        private double ZTang(int tang) => tang <= 1 ? 0 : _m3.TimCaoDo("T" + tang)?.Z ?? 0;

        // ───────────────────────── vật liệu ─────────────────────────

        private string Vl(string ten, int r, int g, int b, double duc = 1)
        {
            if (!_c.VatLieu.ContainsKey(ten)) _c.VatLieu[ten] = new VatLieuSk(ten, r, g, b, duc);
            return ten;
        }

        /// <summary>Vật liệu lấy màu từ bộ phối màu.</summary>
        private string VlBo(string ten, string khoa, double duc = 1) { var (r, g, b) = _mau[khoa]; return Vl(ten, r, g, b, duc); }

        private string VlDiem => VlBo("Diềm, nẹp viền tôn", "diem");
        /// <summary>Màu viền, khung mặt tiền: theo tên màu người dùng ghi; không ghi thì theo bộ phối màu của từng mẫu.</summary>
        private string VlVien => VlMau("Viền mặt tiền ốp alu", _m.CongTrinh.KienTruc?.MauVienMatTien, _mt?.Mau == MauMatTien.VachKinh ? "vienKinh" : "khungTien");
        private string VlKinhOp => VlBo("Ốp kính màu tối", "kinhOp");
        private string VlKinhTien => VlBo("Kính phản quang mặt tiền", "kinhTien", 0.7);
        private string VlNapDo => VlBo("Nắp đố vách kính", "napDo");
        private string VlMaiHien => VlBo("Mái hiên ốp alu", "maiHien");
        private string VlTreo => Vl("Thanh treo inox", 196, 200, 204);
        private string VlDaTru => VlBo("Đá ốp trụ", "daTru");
        private string VlNhan => VlBo("Tấm ốp mảng nhấn", "mangNhan");
        private string VlKhungTien => VlBo("Khung cổng ốp alu", "khungTien");
        private string VlLam => VlBo("Lam nhôm", "lam");
        private string VlVach => VlBo("Vạch màu mặt tiền", "vachNhan");
        private string VlDai => VlBo("Tấm ốp dải cửa sổ", "daiCuaSo");
        private string VlLogo => VlBo("Chữ logo", "logo");
        private string VlKinh => VlBo("Kính trong", "kinh", 0.38);
        private string VlNhom => VlBo("Nhôm sơn tĩnh điện – khung", "khungCua");
        private string VlCuaGo => VlBo("Gỗ công nghiệp – cửa", "cuaGo");
        private string VlCuaNhua => VlBo("Nhựa uPVC – cửa", "cuaNhua");
        private string VlNhomCanh => VlBo("Nhôm sơn tĩnh điện – cánh", "canhCua");
        private string VlCuaCuon => VlBo("Cửa cuốn thép sơn", "cuaCuon");
        private string VlCuaThep => Vl("Cửa thép sơn", 118, 128, 136);
        private string VlThepSon => Vl("Thép sơn ghi", 105, 110, 116);
        private string VlInox => Vl("Inox", 200, 203, 206);
        private string VlNen => Vl("Nền bê tông mài", 190, 191, 188);
        /// <summary>Bê tông móng để trong cho thấy bu lông neo chôn bên trong.</summary>
        private string VlMong => Vl("Bê tông móng", 176, 175, 170, 0.45);
        private string VlBeTong => Vl("Bê tông", 176, 175, 170);
        private string VlLanCan => Vl("Lan can thép sơn", 60, 64, 68);
        private string VlTayVin => _m.KienTruc.CauThang.Any(t => t.TayVin.IndexOf("gỗ", StringComparison.OrdinalIgnoreCase) >= 0) ? Vl("Gỗ tự nhiên", 140, 90, 52) : VlLanCan;
        private string VlCompact => Vl("Tấm compact HPL ghi", 205, 208, 210);
        private string VlCuaBuong => Vl("Tấm compact HPL xanh", 92, 128, 150);

        /// <summary>Màu theo tên tiếng Việt người dùng ghi (xanh ngọc, trắng sữa, ghi sáng…); không nhận ra thì trả về null.</summary>
        public static (int R, int G, int B)? MauTheoTen(string? ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return null;
            string t = ten!.ToLowerInvariant();
            (string, int, int, int)[] bang =
            {
                ("trắng sữa", 238, 236, 226), ("xanh ngọc", 88, 160, 156), ("xanh dương", 52, 104, 160), ("xanh lam", 52, 104, 160), ("xanh rêu", 86, 104, 72), ("xanh lá", 82, 140, 84),
                ("đỏ đậm", 136, 40, 38), ("đỏ", 176, 52, 46), ("ghi sáng", 206, 207, 204), ("ghi đậm", 112, 116, 120), ("ghi", 168, 170, 170), ("xám đậm", 104, 107, 110), ("xám", 160, 162, 163),
                ("vàng kem", 236, 222, 186), ("kem", 236, 226, 200), ("vàng", 224, 186, 82), ("cam", 216, 124, 56), ("nâu", 120, 82, 58), ("bạc", 192, 196, 198), ("trắng", 244, 244, 240), ("đen", 45, 46, 48), ("xanh", 70, 120, 160),
            };
            foreach (var (k, r, g, b) in bang) if (t.Contains(k)) return (r, g, b);
            return null;
        }

        /// <summary>Màu người dùng khai thì theo tên màu đó, không khai thì theo bộ phối màu.</summary>
        private string VlMau(string loai, string? mau, string khoaBo)
        {
            if (string.IsNullOrWhiteSpace(mau) || MauTheoTen(mau) is not { } m) return VlBo(loai, khoaBo);
            return Vl($"{loai} – {mau!.Trim()}", m.R, m.G, m.B);
        }

        private bool LaPanel(Tuong3D w) => _tuong.TryGetValue(w.MaGoc, out var g) && g.LoaiTam is not (LoaiTamBaoChe.Ton1Lop or LoaiTamBaoChe.Khong);

        /// <summary>Tag của tấm bao che trên tường, đúng loại tấm đang dùng.</summary>
        private string NhanTam(Tuong3D w) => LaPanel(w) ? "Panel tường" : "Tôn tường";

        private string VlTuong(Tuong3D w)
        {
            _tuong.TryGetValue(w.MaGoc, out var g);
            if (w.Nhom == NhomPhanTu.TuongTam)
            {
                string tam = g?.LoaiTam switch { LoaiTamBaoChe.PanelEps => "Panel EPS", LoaiTamBaoChe.PanelPu => "Panel PU", LoaiTamBaoChe.PanelBongKhoang => "Panel bông khoáng", _ => "Tôn tường" };
                // Mẫu vách kính: cả mặt tiền một màu ghi phẳng.
                if (_mt is { Mau: MauMatTien.VachKinh } mt && w.Truc == mt.Truc && string.IsNullOrWhiteSpace(g?.MaMauTren)) return VlBo(tam + " – mặt tiền", "tuongMatTien");
                return VlMau(tam, g?.MaMauTren, "tonTuong");
            }
            string xay = w.VatLieu.StartsWith("Vách", StringComparison.Ordinal) || w.VatLieu.StartsWith("Tấm", StringComparison.Ordinal) || w.VatLieu == "Tôn" ? w.VatLieu : $"Tường {w.VatLieu.ToLowerInvariant()} trát sơn";
            return w.BenNgoai ? VlMau(CoTam(w) ? xay + " – chân tường" : xay, g?.MaMauXay, CoTam(w) ? "chanTuong" : "tuongVanPhong") : VlMau(xay, g?.MaMauXay, "tuongVanPhong");
        }

        // ───────────────────────── kết cấu ─────────────────────────

        private static List<Diem3>? Vien(TietDienKc t, double lech, double z)
        {
            double b = t.B / 2, h = t.H / 2, w = t.Tw / 2, f = t.Tf;
            (double X, double Y)[] d;
            switch (t.Dang)
            {
                case DangTietDien.I when t.Tw > 0 && f > 0 && t.H > 2 * f:
                    d = new[] { (-b, -h), (b, -h), (b, -h + f), (w, -h + f), (w, h - f), (b, h - f), (b, h), (-b, h), (-b, h - f), (-w, h - f), (-w, -h + f), (-b, -h + f) }; break;
                case DangTietDien.C when t.Tw > 0 && t.B > 2 * t.Tw && t.H > 2 * t.Tw:
                    d = f > t.Tw && f < h
                        ? new[] { (-b, -h), (b, -h), (b, -h + f), (b - t.Tw, -h + f), (b - t.Tw, -h + t.Tw), (-b + t.Tw, -h + t.Tw), (-b + t.Tw, h - t.Tw), (b - t.Tw, h - t.Tw), (b - t.Tw, h - f), (b, h - f), (b, h), (-b, h) }
                        : new[] { (-b, -h), (b, -h), (b, -h + t.Tw), (-b + t.Tw, -h + t.Tw), (-b + t.Tw, h - t.Tw), (b, h - t.Tw), (b, h), (-b, h) };
                    break;
                case DangTietDien.Z when t.Tw > 0 && t.B > t.Tw && t.H > 2 * t.Tw:
                    d = new[] { (-w, -h), (t.B - w, -h), (t.B - w, -h + t.Tw), (w, -h + t.Tw), (w, h), (-t.B + w, h), (-t.B + w, h - t.Tw), (-w, h - t.Tw) }; break;
                case DangTietDien.L when t.Tw > 0 && t.Tw < Math.Min(t.H, t.B):
                    d = new[] { (-b, -h), (b, -h), (b, -h + t.Tw), (-b + t.Tw, -h + t.Tw), (-b + t.Tw, h), (-b, h) }; break;
                case DangTietDien.Tron: case DangTietDien.Ong: return null;
                default:
                    b = Math.Max(b, 0.5); h = Math.Max(h, 0.5);
                    d = new[] { (-b, -h), (b, -h), (b, h), (-b, h) }; break;
            }
            return d.Select(p => new Diem3(p.X, p.Y - lech, z)).ToList();
        }

        /// <summary>Xà gồ tường ngắt tại cửa, để không chạy ngang trước cửa cuốn và ô kính.</summary>
        private IEnumerable<Thanh3D> CatTaiCua(Thanh3D t)
        {
            if (t.Nhom != NhomPhanTu.XaGoTuong) { yield return t; yield break; }
            var d = t.Huong; double nua = Math.Max(t.TdDau.B, 60);
            var lo = new List<(double A, double B)>();
            foreach (var c in _m3.Loai<Cua3D>().Where(c => c.BenNgoai && Math.Abs(c.HuongTuong.X * d.X + c.HuongTuong.Y * d.Y) > 0.99 && t.Dau.Z > c.ZBau - nua && t.Dau.Z < c.ZBau + c.Cao + nua))
            {
                var v = new Diem3(c.Tam.X, c.Tam.Y, t.Dau.Z) - t.Dau; double s = v.Nhan(d);
                if ((v - d * s).DoDai < 700) lo.Add((s - c.Rong / 2 - 60, s + c.Rong / 2 + 60));
            }
            if (lo.Count == 0) { yield return t; yield break; }
            foreach (var (a, b) in TuongDinhVi.CacDoanDac(t.ChieuDai, lo).Where(q => q.B - q.A > 50))
                yield return new Thanh3D
                {
                    Ma = t.Ma, Ten = t.Ten, KyHieu = t.KyHieu, Nhom = t.Nhom, Tang = t.Tang, VatLieu = t.VatLieu, HuongCao = t.HuongCao,
                    TdDau = t.TdDau, TdCuoi = t.TdCuoi, LechDau = t.LechDau, LechCuoi = t.LechCuoi, Dau = t.Dau + d * a, Cuoi = t.Dau + d * b,
                };
        }

        private void Thanh(Thanh3D t)
        {
            double l = t.ChieuDai;
            if (l < 1) return;
            bool thep = t.TdDau.VatLieu == VatLieuKc.Thep;
            var (nhan, loai, vl) = t.Nhom switch
            {
                NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong => ("Cột", "Cột", ""),
                NhomPhanTu.Keo => ("Kèo, dầm mái", thep ? "Kèo" : "Dầm mái", ""),
                NhomPhanTu.DamCauTruc or NhomPhanTu.ChanCuoiRay => ("Dầm cầu trục", t.Nhom == NhomPhanTu.DamCauTruc ? "Dầm cầu trục" : "Chặn cuối ray", ""),
                NhomPhanTu.DamVanPhong or NhomPhanTu.DamSanXuong => ("Dầm sàn", "Dầm sàn", ""),
                NhomPhanTu.GiangMong => ("Móng", "Giằng móng", ""),
                NhomPhanTu.XaGoMai or NhomPhanTu.ThanhChongXaGo => ("Xà gồ", t.Nhom == NhomPhanTu.XaGoMai ? "Xà gồ mái" : "Thanh chống xà gồ", Vl("Thép mạ kẽm", 188, 193, 197)),
                NhomPhanTu.XaGoTuong => ("Xà gồ", "Xà gồ tường", Vl("Thép mạ kẽm", 188, 193, 197)),
                NhomPhanTu.GiangMai or NhomPhanTu.GiangCot or NhomPhanTu.ThanhChong => ("Giằng", "Giằng", Vl("Thép giằng sơn", 128, 134, 140)),
                NhomPhanTu.BanDocXe or NhomPhanTu.DamDocXe or NhomPhanTu.CotDocXe => ("Dốc xe", "Dốc xe", ""),
                _ => ("Kết cấu khác", t.KyHieu, ""),
            };
            if (vl == "") vl = thep ? Vl("Thép kết cấu sơn", 74, 98, 128) : VlBeTong;
            string td = t.Vat ? $"{t.TdDau.Ten}–{t.TdCuoi.Ten}" : t.TdDau.Ten;
            string khoa = $"THANH|{loai}|{vl}|{Ma(t.TdDau)}|{Ma(t.TdCuoi)}|{t.LechDau:0.#}|{t.LechCuoi:0.#}|{l:0}";
            var k = _c.Lay(khoa, () =>
            {
                var n = new KhuonSk { Ten = $"{loai} {td} dài {l:0}", MoTa = t.VatLieu };
                var a = Vien(t.TdDau, t.LechDau, 0); var b = Vien(t.TdCuoi, t.LechCuoi, l);
                if (a == null || b == null || a.Count != b.Count) n.Khoi.Add(CanhSketchUp.Ong(loai, vl, new Diem3(0, 0, 0), new Diem3(0, 0, l), Math.Max(t.TdDau.H, 4), t.TdDau.H < 40 ? 6 : 12));
                else if (t.Vat) n.Khoi.Add(CanhSketchUp.Noi(loai, vl, a, b));
                else n.Khoi.Add(CanhSketchUp.Keo(loai, vl, a, new Diem3(0, 0, l)));
                return n;
            });
            var d = t.Huong; var y = t.HuongCao - d * t.HuongCao.Nhan(d);
            if (y.DoDai < 1e-6) y = DungMoHinh3D.LenVuongGoc(d);
            y = y.DonVi;
            _c.Dat(k, nhan, t.Ten, t.Dau, y.Cheo(d).DonVi, y, d);
            static string Ma(TietDienKc s) => $"{s.Dang},{s.H:0.#},{s.B:0.#},{s.Tw:0.#},{s.Tf:0.#}";
        }

        private void Mong(Mong3D g)
        {
            var goc = new Diem3(g.X, g.Y, g.ZDay);
            var k = new KhuonSk { Ten = $"Móng {g.KyHieu} {g.Bx:0}x{g.By:0}x{g.H:0}", MoTa = g.VatLieu };
            k.Khoi.Add(Hop("Đế móng", VlMong, -g.Bx / 2, -g.By / 2, 0, g.Bx / 2, g.By / 2, g.H));
            if (g.SuonB > 0 && g.SuonH > 0) k.Khoi.Add(Hop("Sườn móng", VlMong, -g.Bx / 2, -g.SuonB / 2, g.H, g.Bx / 2, g.SuonB / 2, g.H + g.SuonH));
            foreach (var c in g.CoMong) k.Khoi.Add(Hop("Cổ móng", VlMong, c.X - g.X - c.Bx / 2, c.Y - g.Y - c.By / 2, c.ZDuoi - g.ZDay, c.X - g.X + c.Bx / 2, c.Y - g.Y + c.By / 2, c.ZTren - g.ZDay));
            _c.Dat(_c.Gop(k), "Móng", g.Ten, goc);
        }

        private void Coc(Coc3D c)
        {
            double l = c.ZDinh - c.ZMui;
            var k = _c.Lay($"COC|{c.Canh:0}|{l:0}", () => { var n = new KhuonSk { Ten = $"Cọc {c.Canh:0}x{c.Canh:0} dài {l:0}" }; n.Khoi.Add(Hop("Cọc", VlMong, -c.Canh / 2, -c.Canh / 2, 0, c.Canh / 2, c.Canh / 2, l)); return n; });
            _c.NhanTatSan.Add(NhanCoc);
            _c.Dat(k, NhanCoc, c.Ten, new Diem3(c.X, c.Y, c.ZMui));
        }

        private void San(San3D s)
        {
            var g = new Diem3(s.Bien.Min(p => p.X), s.Bien.Min(p => p.Y), s.ZMat - s.Day);
            bool nen = s.Nhom == NhomPhanTu.NenXuong;
            var k = new KhuonSk { Ten = nen ? $"Nền xưởng dày {s.Day:0}" : $"Sàn {s.KyHieu} dày {s.Day:0}", MoTa = s.VatLieu };
            IEnumerable<Diem3> V(List<Diem2> d) => d.Select(p => new Diem3(p.X, p.Y, g.Z) - g);
            k.Khoi.Add(CanhSketchUp.Keo("Sàn", nen ? VlNen : VlBeTong, V(s.Bien), new Diem3(0, 0, s.Day), s.Lo.Select(V)));
            _c.Dat(_c.Gop(k), nen ? "Nền" : "Sàn", s.Ten, g);
        }

        // ───────────────────────── tường, tôn sóng ─────────────────────────

        private const double BuocSong = 250, RongSong = 60, DinhSong = 28;

        /// <summary>
        /// Lớp trát hai mặt của tường văn phòng và tường bao xây hết chiều cao. Tường và dầm, cột bê tông trong mô hình có mặt ngoài trùng nhau;
        /// để nguyên thì SketchUp nhấp nháy hai màu ở chỗ trùng, nên tường phủ thêm lớp trát ra ngoài kết cấu như thực tế.
        /// </summary>
        private const double DayTrat = 20;

        /// <summary>Tường xây có phần tôn hoặc panel phía trên.</summary>
        private bool CoTam(Tuong3D w) => _m3.Loai<Tuong3D>().Any(q => q.MaGoc == w.MaGoc && q.Nhom == NhomPhanTu.TuongTam);

        private Tuong3D CoTrat(Tuong3D w)
        {
            if (w.Nhom == NhomPhanTu.TuongTam || w.LoaiTuong == LoaiTuong.VachNgan || CoTam(w)) return w;
            double l = w.ChieuDai; var h = w.Huong;
            return new Tuong3D
            {
                Ma = w.Ma, Ten = w.Ten, KyHieu = w.KyHieu, Nhom = w.Nhom, Tang = w.Tang, VatLieu = w.VatLieu, BenNgoai = w.BenNgoai, ZChan = w.ZChan,
                PhapTuyenTrong = w.PhapTuyenTrong, LoaiTuong = w.LoaiTuong, Truc = w.Truc, MaGoc = w.MaGoc,
                Dau = w.Dau - h * DayTrat, Cuoi = w.Cuoi + h * DayTrat, Day = w.Day + 2 * DayTrat,
                Dinh = w.Dinh.Select(d => (d.S <= 1 ? 0 : d.S >= l - 1 ? l + 2 * DayTrat : d.S + DayTrat, d.Z)).ToList(),
                Lo = w.Lo.Select(q => new Lo3D { S0 = q.S0 + DayTrat, S1 = q.S1 + DayTrat, Z0 = q.Z0, Z1 = q.Z1, MaCua = q.MaCua }).ToList(),
            };
        }

        private void Tuong(Tuong3D w)
        {
            var mang = w.Nhom == NhomPhanTu.TuongTam && w.BenNgoai ? TuongXenKe.Mang(_m, w.Truc) : new List<(double X0, double X1, bool Dam)>();
            if (mang.Count < 2) { TuongMot(w, VlTuong(CoTrat(w))); return; }
            // Phối màu xen kẽ: mỗi bước cột một tấm riêng, cửa nằm vắt qua ranh giới thì được chia theo.
            var kt = _m.CongTrinh.KienTruc; string ten = VlTuong(w); double h = w.Huong.X, l = w.ChieuDai;
            foreach (var (x0, x1, dam) in mang)
            {
                double a = (x0 - w.Dau.X) * h, b = (x1 - w.Dau.X) * h; if (a > b) (a, b) = (b, a);
                a = Math.Max(0, a); b = Math.Min(l, b);
                if (b - a < 1) continue;
                var dinh = new List<(double S, double Z)> { (0, w.ZDinh(a)) }; dinh.AddRange(w.Dinh.Where(d => d.S > a + 1 && d.S < b - 1).Select(d => (d.S - a, d.Z))); dinh.Add((b - a, w.ZDinh(b)));
                var p = new Tuong3D
                {
                    Ma = w.Ma, Ten = w.Ten, KyHieu = w.KyHieu, Nhom = w.Nhom, Tang = w.Tang, VatLieu = w.VatLieu, BenNgoai = w.BenNgoai, ZChan = w.ZChan,
                    PhapTuyenTrong = w.PhapTuyenTrong, LoaiTuong = w.LoaiTuong, Truc = w.Truc, MaGoc = w.MaGoc, Dau = w.Dau + w.Huong * a, Cuoi = w.Dau + w.Huong * b, Day = w.Day, Dinh = dinh,
                    Lo = w.Lo.Where(q => q.S1 > a + 1 && q.S0 < b - 1).Select(q => new Lo3D { S0 = Math.Max(0, q.S0 - a), S1 = Math.Min(b - a, q.S1 - a), Z0 = q.Z0, Z1 = q.Z1, MaCua = q.MaCua }).ToList(),
                };
                TuongMot(p, dam ? VlMau(ten + " – mảng đậm", kt?.MauTuongDam, "tuongDam") : VlMau(ten, kt?.MauTuongSang, "tonTuong"), a);
            }
        }

        /// <summary>Dựng một mảng tường một màu; <paramref name="lech"/> là chỗ bắt đầu của mảng tính từ đầu tường gốc.</summary>
        private void TuongMot(Tuong3D w, string vl, double lech = 0)
        {
            w = CoTrat(w);
            bool tam = w.Nhom == NhomPhanTu.TuongTam;
            double day = tam ? Math.Max(w.Day, 5) : w.Day, l = w.ChieuDai;
            var x = new Diem3(w.Huong.X, w.Huong.Y, 0); var y = Diem3.TrucZ.Cheo(x);
            var goc = new Diem3(w.Dau.X, w.Dau.Y, w.ZChan);
            var bien = new List<Diem3> { new(0, -day / 2, 0), new(l, -day / 2, 0) };
            foreach (var (s, z) in w.Dinh.OrderByDescending(d => d.S)) bien.Add(new Diem3(Math.Max(0, Math.Min(l, s)), -day / 2, Math.Max(z - w.ZChan, 0)));
            var lo = w.Lo.Where(q => q.S1 - q.S0 >= 1 && q.Z1 - q.Z0 >= 1).Select(q => (S0: Math.Max(0, q.S0), S1: Math.Min(l, q.S1), Z0: q.Z0 - w.ZChan, Z1: q.Z1 - w.ZChan)).ToList();
            var k = new KhuonSk { Ten = $"{(tam ? "Tấm bao che" : w.Nhom == NhomPhanTu.VachNgan ? "Tường ngăn" : "Tường xây")} {(string.IsNullOrEmpty(w.Truc) ? w.MaGoc : "trục " + w.Truc)}", MoTa = w.VatLieu };
            // Lỗ chạm mép tường (cửa sát nền, cửa cao qua cả phần xây và phần tôn) phải là vết khoét của đường bao, không phải lỗ trong.
            foreach (var khoi in KhoetLo(bien, lo, l, w)) k.Khoi.Add(CanhSketchUp.Keo(tam ? "Tấm" : "Tường", vl, khoi.Vong, new Diem3(0, day, 0), khoi.Lo));
            _c.Dat(_c.Gop(k), tam ? NhanTam(w) : w.BenNgoai ? "Tường bao" : "Tường ngăn", w.Ten, goc, x, y);
            if (!tam) return;
            var ra = new Diem3(-w.PhapTuyenTrong.X, -w.PhapTuyenTrong.Y, 0).DonVi;
            var xs = ra.Cheo(Diem3.TrucZ);
            double cao = LaPanel(w) ? 6 : 25;
            if (_daOp.TryGetValue(w.Ma, out var op)) lo = lo.Concat(op.Select(q => (q.S0 - lech, q.S1 - lech, q.Z0 - w.ZChan, q.Z1 - w.ZChan))).ToList();
            RaiSong(l, s => w.ZDinh(s) - w.ZChan, lo, w.Phang, cao, vl, NhanTam(w), (s, z) => goc + x * s + ra * (day / 2) + Diem3.TrucZ * z, xs, ra, Diem3.TrucZ, NhanTam(w));
        }

        /// <summary>Đường bao tường đã khoét các lỗ chạm chân tường hoặc đỉnh tường; lỗ nằm lọt bên trong trả về riêng.</summary>
        private static List<(List<Diem3> Vong, List<IEnumerable<Diem3>> Lo)> KhoetLo(List<Diem3> bien, List<(double S0, double S1, double Z0, double Z1)> lo, double l, Tuong3D w)
        {
            double y = bien[0].Y;
            double Dinh(double s) => w.ZDinh(s) - w.ZChan;
            bool Suot((double S0, double S1, double Z0, double Z1) q) => q.Z0 <= 1 && q.Z1 >= Math.Min(Dinh(q.S0), Dinh(q.S1)) - 1;
            var kq = new List<(List<Diem3>, List<IEnumerable<Diem3>>)>();
            // Lỗ cao suốt tường chia tường thành các đoạn rời.
            foreach (var (a, b) in TuongDinhVi.CacDoanDac(l, lo.Where(Suot).Select(q => (q.S0, q.S1))))
            {
                var trong = lo.Where(q => !Suot(q) && q.S1 > a + 1 && q.S0 < b - 1).Select(q => (S0: Math.Max(a, q.S0), S1: Math.Min(b, q.S1), q.Z0, q.Z1)).OrderBy(q => q.S0).ToList();
                var vong = new List<Diem3> { new(a, y, 0) };
                foreach (var q in trong.Where(q => q.Z0 <= 1)) { vong.Add(new(q.S0, y, 0)); vong.Add(new(q.S0, y, q.Z1)); vong.Add(new(q.S1, y, q.Z1)); vong.Add(new(q.S1, y, 0)); }
                vong.Add(new(b, y, 0));
                var tren = new List<Diem3> { new(b, y, Dinh(b)) };
                var chamDinh = trong.Where(q => q.Z0 > 1 && q.Z1 >= Math.Min(Dinh(q.S0), Dinh(q.S1)) - 1).ToList();
                var diem = w.Dinh.Where(d => d.S > a + 1 && d.S < b - 1 && !chamDinh.Any(q => d.S >= q.S0 - 1 && d.S <= q.S1 + 1)).Select(d => (d.S, P: new[] { new Diem3(d.S, y, d.Z - w.ZChan) }))
                    .Concat(chamDinh.Select(q => (S: q.S0, P: new Diem3[] { new(q.S1, y, Dinh(q.S1)), new(q.S1, y, q.Z0), new(q.S0, y, q.Z0), new(q.S0, y, Dinh(q.S0)) })));
                foreach (var d in diem.OrderByDescending(d => d.S)) tren.AddRange(d.P);
                tren.Add(new(a, y, Dinh(a)));
                vong.AddRange(tren);
                kq.Add((vong, trong.Except(chamDinh).Where(q => q.Z0 > 1).Select(q => (IEnumerable<Diem3>)new Diem3[] { new(q.S0, y, q.Z0), new(q.S1, y, q.Z0), new(q.S1, y, q.Z1), new(q.S0, y, q.Z1) }).ToList()));
            }
            return kq;
        }

        /// <summary>Rải sóng tôn bước 250 trên một mặt: 4 sóng cùng chiều dài liền nhau dùng chung một component khổ 1 m, chỗ cửa hoặc mép dốc thì rải từng sóng.</summary>
        private void RaiSong(double dai, Func<double, double> dinh, List<(double S0, double S1, double Z0, double Z1)> lo, bool phang, double cao, string vl, string ten,
            Func<double, double, Diem3> diem, Diem3 x, Diem3 y, Diem3 z, string nhan)
        {
            int n = (int)Math.Floor(dai / BuocSong);
            double dau = (dai - (n - 1) * BuocSong) / 2;
            var song = new List<(double S, List<(double A, double B)> Doan)>();
            for (int i = 0; i < n; i++)
            {
                double s = dau + i * BuocSong;
                double h = Math.Min(dinh(Math.Max(0, s - RongSong / 2)), dinh(Math.Min(dai, s + RongSong / 2)));
                // Mép dốc: làm tròn xuống 100 để các sóng gần nhau dùng chung khuôn; phần hở nằm dưới mái.
                if (!phang) h = Math.Floor(h / 100) * 100;
                var d = TuongDinhVi.CacDoanDac(h, lo.Where(q => q.S1 > s - RongSong / 2 && q.S0 < s + RongSong / 2).Select(q => (q.Z0, q.Z1))).Where(q => q.B - q.A > 30).ToList();
                song.Add((s, d));
            }
            for (int i = 0; i < song.Count;)
            {
                int so = i + 4 <= song.Count && Enumerable.Range(1, 3).All(j => Cung(song[i].Doan, song[i + j].Doan)) ? 4 : 1;
                double tam = (song[i].S + song[i + so - 1].S) / 2;
                foreach (var (a, b) in song[i].Doan)
                {
                    double l = b - a;
                    var k = _c.Lay($"SONG|{vl}|{so}|{cao}|{l:0.#}", () =>
                    {
                        var g = new KhuonSk { Ten = so == 4 ? $"{ten} khổ 1000 dài {l:0}" : $"{ten} sóng lẻ dài {l:0}" };
                        for (int j = 0; j < so; j++)
                        {
                            double c = (j - (so - 1) / 2.0) * BuocSong;
                            g.Khoi.Add(CanhSketchUp.Keo("Sóng", vl, new Diem3[] { new(c - RongSong / 2, 0, 0), new(c + RongSong / 2, 0, 0), new(c + DinhSong / 2, cao, 0), new(c - DinhSong / 2, cao, 0) }, new Diem3(0, 0, l)));
                            g.Khoi[g.Khoi.Count - 1].AnNet = true;
                        }
                        return g;
                    });
                    _c.Dat(k, nhan, ten, diem(tam, a), x, y, z);
                }
                i += so;
            }
            static bool Cung(List<(double A, double B)> a, List<(double A, double B)> b) => a.Count == b.Count && a.Zip(b, (p, q) => Math.Abs(p.A - q.A) < 0.5 && Math.Abs(p.B - q.B) < 0.5).All(v => v);
        }

        /// <summary>Nẹp góc tôn: hai mặt tấm bao che gặp nhau ở góc nhà, che khe giữa hai tấm.</summary>
        private void NepGoc()
        {
            var tam = _m3.Loai<Tuong3D>().Where(w => w.Nhom == NhomPhanTu.TuongTam && w.BenNgoai).ToList();
            var dat = new List<Diem3>();
            foreach (var a in tam.Where(w => Math.Abs(w.Huong.X) > 0.99))
                foreach (var b in tam.Where(w => Math.Abs(w.Huong.Y) > 0.99))
                {
                    Diem3 ra = new(-a.PhapTuyenTrong.X, -a.PhapTuyenTrong.Y, 0), rb = new(-b.PhapTuyenTrong.X, -b.PhapTuyenTrong.Y, 0);
                    double gx = b.Dau.X + rb.X * b.Day / 2, gy = a.Dau.Y + ra.Y * a.Day / 2;
                    bool Gan(Tuong3D w) => new[] { w.Dau, w.Cuoi }.Any(p => Math.Abs(p.X - gx) < 600 && Math.Abs(p.Y - gy) < 600);
                    if (!Gan(a) || !Gan(b)) continue;
                    double z0 = Math.Max(a.ZChan, b.ZChan), z1 = Math.Min(a.ZDinhMax, b.ZDinh(Math.Abs(b.Dau.Y - gy) < 600 ? 0 : b.ChieuDai));
                    var goc = new Diem3(gx, gy, z0);
                    if (z1 - z0 < 100 || dat.Any(p => (p - goc).DoDai < 300)) continue;
                    dat.Add(goc);
                    // x theo mặt tường dọc nhà, y theo mặt tường hồi, cả hai chỉ vào trong; mặt ngoài nẹp trùm qua sóng tôn.
                    double canh = 350, n = 28, h = z1 - z0; string vl = VlDiem;
                    double sx = -rb.X, sy = -ra.Y;
                    Diem3 P(double x, double y) => new(sx * x, sy * y, 0);
                    var k = new KhuonSk { Ten = $"Nẹp góc tôn cao {h:0}" };
                    k.Khoi.Add(CanhSketchUp.Keo("Nẹp góc", vl, new[] { P(-n, -n), P(canh, -n), P(canh, -n + 3), P(-n + 3, -n + 3), P(-n + 3, canh), P(-n, canh) }, new Diem3(0, 0, h)));
                    _c.Dat(_c.Gop(k), NhanTam(a), "Nẹp góc", goc);
                }
        }

        // ───────────────────────── mái ─────────────────────────

        /// <summary>Màu tôn mặc định của cấu hình không tính là người dùng khai.</summary>
        private string VlMai => VlMau("Tôn mái", _m.CongTrinh.KienTruc?.Mai?.Ton is { } t && (!string.IsNullOrWhiteSpace(t.MauSac) || !string.IsNullOrWhiteSpace(t.MaMau)) ? _m.KienTruc.Mai.MauTon : null, "tonMai");

        private void Mai(MatMai3D mm)
        {
            string vl = VlMai, vlSang = Vl("Tấm lấy sáng polycarbonate", 225, 238, 240, 0.5);
            double L = mm.X1 - mm.X0, dy = mm.Y1 - mm.Y0, S = Math.Sqrt(dy * dy + (mm.Z1 - mm.Z0) * (mm.Z1 - mm.Z0)), he = S / dy, day = mm.Day / he;
            var x = Diem3.TrucX; var u = new Diem3(0, dy, mm.Z1 - mm.Z0).DonVi; var n = x.Cheo(u);
            var goc = new Diem3(mm.X0, mm.Y0, mm.Z0);
            var sang = _m.KienTruc.Mai.TamLaySang.Where(t => (t.Y0 + t.Y1) / 2 > mm.Y0 && (t.Y0 + t.Y1) / 2 < mm.Y1)
                .Select(t => (S0: Math.Max(0, t.X0 - mm.X0), S1: Math.Min(L, t.X1 - mm.X0), Z0: Math.Max(0, t.Y0 - mm.Y0) * he, Z1: Math.Min(dy, t.Y1 - mm.Y0) * he)).ToList();
            // Hệ cục bộ: x dọc nhà, y pháp tuyến mái, z theo dốc (để dùng chung hàm rải sóng): x × y = z nên trục x đảo chiều.
            Diem3[] V(double a, double b, double c, double d) => new Diem3[] { new(a, c, -day), new(b, c, -day), new(b, d, -day), new(a, d, -day) };
            var k = new KhuonSk { Ten = "Mặt mái", MoTa = mm.VatLieu };
            var trong = sang.Where(q => q.S0 > 1 && q.S1 < L - 1 && q.Z0 > 1 && q.Z1 < S - 1).ToList();
            // Họng nóc gió nằm sát nóc: khoét mép tấm (lỗ chạm biên) thay vì đục lỗ giữa tấm.
            var hong = _m.KienTruc.Mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio && c.YTim > mm.Y0 - 1 && c.YTim < mm.Y1 + 1)
                .Select(c => (S0: Math.Max(1, c.X0 - mm.X0), S1: Math.Min(L - 1, c.X1 - mm.X0), Z0: c.YTim < mm.Y0 + 1 ? 0 : S - c.Rong / 2 * he, Z1: c.YTim < mm.Y0 + 1 ? c.Rong / 2 * he : S)).ToList();
            var vong = new List<Diem3> { new(0, 0, -day) };
            foreach (var q in hong.Where(q => q.Z0 < 1)) vong.AddRange(new Diem3[] { new(q.S0, 0, -day), new(q.S0, q.Z1, -day), new(q.S1, q.Z1, -day), new(q.S1, 0, -day) });
            vong.AddRange(new Diem3[] { new(L, 0, -day), new(L, S, -day) });
            foreach (var q in hong.Where(q => q.Z0 >= 1)) vong.AddRange(new Diem3[] { new(q.S1, S, -day), new(q.S1, q.Z0, -day), new(q.S0, q.Z0, -day), new(q.S0, S, -day) });
            vong.Add(new(0, S, -day));
            k.Khoi.Add(CanhSketchUp.Keo("Tôn mái", vl, vong, new Diem3(0, 0, day), trong.Select(q => (IEnumerable<Diem3>)V(q.S0, q.S1, q.Z0, q.Z1))));
            _c.Dat(_c.Gop(k), "Tôn mái", mm.Ten, goc, x, u, n);
            foreach (var q in trong)
            {
                double a = q.S1 - q.S0, b = q.Z1 - q.Z0;
                var ks = _c.Lay($"SANG|{a:0}|{b:0}", () => { var g = new KhuonSk { Ten = $"Tấm lấy sáng {a:0}x{b:0}" }; g.Khoi.Add(Hop("Tấm", vlSang, 0, 0, -4, a, b, -1)); return g; });
                _c.Dat(ks, "Tôn mái", "Tấm lấy sáng", goc + x * q.S0 + u * q.Z0, x, u, n);
            }
            Diem3 P(double s, double t) => goc + x * s + u * t;
            // Nẹp chia tấm mái theo bước cột, chạy từ diềm lên nóc.
            foreach (var t in _m.LuoiTruc.TrucNgangChinh.Select(t => t.ToaDo - mm.X0).Where(s => s > 200 && s < L - 200 && !hong.Any(q => s > q.S0 && s < q.S1 && q.Z1 - q.Z0 > S - 500)))
            {
                var h0 = hong.Where(q => t > q.S0 && t < q.S1).ToList(); double c0 = h0.Where(q => q.Z0 < 1).Select(q => q.Z1).DefaultIfEmpty(0).Max(), c1 = h0.Where(q => q.Z0 >= 1).Select(q => q.Z0).DefaultIfEmpty(S).Min();
                var kn = _c.Lay($"NEPMAI|{c1 - c0:0}", () => { var g = new KhuonSk { Ten = $"Nẹp chia tấm mái dài {c1 - c0:0}" }; g.Khoi.Add(Hop("Nẹp", Vl("Nẹp mái", 168, 175, 180), -60, 0, 0, 60, c1 - c0, 40)); return g; });
                _c.Dat(kn, "Tôn mái", "Nẹp chia tấm mái", P(t, c0), x, u, n);
            }
            RaiSong(L, _ => S, trong.Concat(hong).ToList(), true, 25, vl, "Tôn mái", P, -x, n, u, "Tôn mái");
        }

        /// <summary>Tôn úp đỉnh tường chắn mái chạy bốn mặt nhà, hình cắt như mặt cắt kiến trúc.</summary>
        private void UpChanMai(TuongChanMaiDinhVi c)
        {
            const double t = 3;
            var n = _m.KienTruc.Nen; double nho = TuongChanMaiDinhVi.UpNho, X = n.XMax - n.XMin + 2 * nho, Y = n.YMax - n.YMin + 2 * nho;
            void Doan(Diem3 goc, Diem3 doc, Diem3 vao, double L)
            {
                var g = c.UpDinh; var p = g.Concat(new[] { (g[3].D - t, g[3].Z), (g[2].D - t, g[2].Z - t), (g[1].D + t, g[1].Z - t), (g[0].D + t, g[0].Z) });
                var k = new KhuonSk { Ten = $"Úp đỉnh tường chắn mái dài {L:0}" };
                k.Khoi.Add(CanhSketchUp.Keo("Úp đỉnh", VlDiem, p.Select(q => vao * (q.Item1 + nho) + Diem3.TrucZ * (q.Item2 - c.ZDinh)), doc * L));
                _c.Dat(_c.Gop(k), "Tôn mái", "Úp đỉnh tường chắn mái", goc);
            }
            double x0 = n.XMin - nho, y0 = n.YMin - nho, z = c.ZDinh;
            Doan(new Diem3(x0, y0, z), Diem3.TrucX, Diem3.TrucY, X); Doan(new Diem3(x0, y0 + Y, z), Diem3.TrucX, -Diem3.TrucY, X);
            Doan(new Diem3(x0, y0, z), Diem3.TrucY, Diem3.TrucX, Y); Doan(new Diem3(x0 + X, y0, z), Diem3.TrucY, -Diem3.TrucX, Y);
        }

        private void UpNoc(double y)
        {
            var mai = _m.KienTruc.Mai; double z = mai.Zs(y) + 27, doc = mai.DoDoc / 100, r = 300;
            // Chỗ có nóc gió thì mái chính hở ở nóc, tấm úp nóc nằm trên mái nóc gió.
            var ng = mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio && Math.Abs(c.YTim - y) < 1).ToList();
            foreach (var c in ng) Tam(c.X0, c.X1, c.ZDinh);
            foreach (var (a, b) in TuongDinhVi.CacDoanDac(mai.XMax - mai.XMin, ng.Select(c => (c.X0 - mai.XMin, c.X1 - mai.XMin)))) if (b - a > 1) Tam(mai.XMin + a, mai.XMin + b, z - 27);
            void Tam(double x0, double x1, double zNoc)
            {
                double L = x1 - x0;
                var k = new KhuonSk { Ten = "Tấm úp nóc" };
                k.Khoi.Add(CanhSketchUp.Keo("Úp nóc", VlMai, new Diem3[] { new(0, -r, -r * doc), new(0, 0, 0), new(0, r, -r * doc), new(0, r, -r * doc + 4), new(0, 0, 4), new(0, -r, -r * doc + 4) }, new Diem3(L, 0, 0)));
                _c.Dat(_c.Gop(k), "Tôn mái", "Úp nóc", new Diem3(x0, y, zNoc + 27));
            }
        }

        /// <summary>Nóc gió theo bản mẫu: khung thép hình ở từng khung ngang, xà gồ và tôn chạy dọc nhà. Hình lấy ở <see cref="HinhNocGio"/> như mặt cắt.</summary>
        private void NocGio(CuaTroiDinhVi c)
        {
            var mai = _m.KienTruc.Mai; double L = c.X1 - c.X0, i = mai.DoDoc / 100;
            if (L < 1) return;
            var hinh = HinhNocGio.Dung(c, mai);
            Diem3 D((double Y, double Z) p, double x) => new(x, p.Y - c.YTim, p.Z - c.ZChan);
            var goc = new Diem3(c.X0, c.YTim, c.ZChan);
            string thep = Vl("Thép kết cấu sơn", 74, 98, 128), kem = Vl("Thép mạ kẽm", 188, 193, 197), ton = VlMai;

            // Khung nóc gió: một khuôn dùng chung cho mọi khung ngang.
            double rong = c.Thep.B, tf = c.Thep.Tf, tw = c.Thep.Tw;
            var kh = new KhuonSk { Ten = $"Khung nóc gió {c.Thep.Ten}" };
            foreach (var g in hinh.Where(g => g.TheoKhung))
            {
                var b = g.Bien;
                if (g.Phan == PhanNocGio.BanDe) { kh.Khoi.Add(CanhSketchUp.Keo("Bản đế", thep, b.Select(p => D(p, -rong / 2 - 20)), new Diem3(rong + 40, 0, 0))); continue; }
                (double Y, double Z) Lui((double Y, double Z) p, (double Y, double Z) q) { double dy = q.Y - p.Y, dz = q.Z - p.Z, l = Math.Sqrt(dy * dy + dz * dz); return (p.Y + dy / l * tf, p.Z + dz / l * tf); }
                var a0 = Lui(b[0], b[3]); var a1 = Lui(b[1], b[2]); var a2 = Lui(b[2], b[1]); var a3 = Lui(b[3], b[0]);
                kh.Khoi.Add(CanhSketchUp.Keo("Cánh", thep, new[] { b[0], b[1], a1, a0 }.Select(p => D(p, -rong / 2)), new Diem3(rong, 0, 0)));
                kh.Khoi.Add(CanhSketchUp.Keo("Cánh", thep, new[] { b[2], b[3], a3, a2 }.Select(p => D(p, -rong / 2)), new Diem3(rong, 0, 0)));
                kh.Khoi.Add(CanhSketchUp.Keo("Bụng", thep, new[] { a0, a1, a2, a3 }.Select(p => D(p, -tw / 2)), new Diem3(tw, 0, 0)));
            }
            var khuon = _c.Gop(kh);
            foreach (var x in NocGioKc.KhungDo(c, _m.KetCau.KhungNgang))
                _c.Dat(khuon, "Kèo, dầm mái", "Khung nóc gió", new Diem3(x, c.YTim, c.ZChan));

            var xg = new KhuonSk { Ten = $"Xà gồ nóc gió dài {L:0}" };
            foreach (var g in hinh.Where(g => g.Phan is PhanNocGio.XaGoDo or PhanNocGio.XaGoMai)) xg.Khoi.Add(CanhSketchUp.Keo("Xà gồ", kem, g.Bien.Select(p => D(p, 0)), new Diem3(L, 0, 0)));
            _c.Dat(_c.Gop(xg), "Xà gồ", "Xà gồ nóc gió", goc);

            // Tôn: tấm phẳng dày bằng lưng tôn, sóng rải ở mặt ngoài.
            var t = new KhuonSk { Ten = $"Tôn nóc gió dài {L:0}" };
            foreach (var g in hinh.Where(g => g.Phan is PhanNocGio.TonMai or PhanNocGio.TonDiem or PhanNocGio.TonChan)) t.Khoi.Add(CanhSketchUp.Keo("Tôn", ton, g.Bien.Select(p => D(p, 0)), new Diem3(L, 0, 0)));
            foreach (var x in new[] { -5, L })
                foreach (var o in HinhNocGio.BitDau(c, mai)) t.Khoi.Add(CanhSketchUp.Keo("Bịt đầu", ton, o.Select(p => D(p, x)), new Diem3(5, 0, 0)));
            _c.Dat(_c.Gop(t), "Nóc gió", "Tôn nóc gió", goc);
            var khong = new List<(double S0, double S1, double Z0, double Z1)>();
            foreach (var g in hinh)
            {
                double y0 = g.Bien.Min(p => p.Y), y1 = g.Bien.Max(p => p.Y), z0 = g.Bien.Min(p => p.Z), z1 = g.Bien.Max(p => p.Z);
                if (g.Phan == PhanNocGio.TonMai)
                {
                    double za = c.ZDinh - i * Math.Abs(y0 - c.YTim), zb = c.ZDinh - i * Math.Abs(y1 - c.YTim);
                    var o = new Diem3(c.X0, y0, za); var d = new Diem3(0, y1 - y0, zb - za); var u = d.DonVi; var n = Diem3.TrucX.Cheo(u);
                    RaiSong(L, _ => d.DoDai, khong, true, 25, ton, "Tôn mái", (s, v) => o + Diem3.TrucX * s + u * v, -Diem3.TrucX, n, u, "Nóc gió");
                }
                else if (g.Phan is PhanNocGio.TonDiem or PhanNocGio.TonChan)
                {
                    var o = new Diem3(c.X0, g.Ben > 0 ? y1 : y0, z0);
                    RaiSong(L, _ => z1 - z0, khong, true, 25, ton, "Tôn nóc gió", (s, v) => o + Diem3.TrucX * s + Diem3.TrucZ * v, Diem3.TrucX * g.Ben, Diem3.TrucY * g.Ben, Diem3.TrucZ, "Nóc gió");
                }
            }
        }

        private void CuaTroi(CuaTroiDinhVi c)
        {
            double L = c.X1 - c.X0, w = c.Rong / 2, h = c.ZDiem - c.ZChan, v = w + c.Vuon;
            if (L < 1 || w < 1) return;
            var goc = new Diem3(c.X0, c.YTim, c.ZChan); string vl = VlMai;
            var k = new KhuonSk { Ten = $"Cửa trời {c.Rong:0} dài {L:0}" };
            double zd = c.ZDinh - c.ZChan, ze = h - c.Vuon * (zd - h) / w;
            k.Khoi.Add(CanhSketchUp.Keo("Mái cửa trời", vl, new Diem3[] { new(0, -v, ze), new(0, 0, zd), new(0, v, ze), new(0, v, ze - 40), new(0, 0, zd - 40), new(0, -v, ze - 40) }, new Diem3(L, 0, 0)));
            foreach (var x in new[] { 0, L - 5 }) k.Khoi.Add(CanhSketchUp.Keo("Bịt đầu", vl, new Diem3[] { new(x, -w, 0), new(x, w, 0), new(x, w, h - 40), new(x, 0, zd - 40), new(x, -w, h - 40) }, new Diem3(5, 0, 0)));
            var la = _c.Lay($"LATROI|{L:0}", () => { var g = new KhuonSk { Ten = $"Lá chớp cửa trời dài {L:0}" }; g.Khoi.Add(CanhSketchUp.Keo("Lá chớp", vl, new Diem3[] { new(0, -50, 0), new(0, -50, 3), new(0, 50, 103), new(0, 50, 100) }, new Diem3(L, 0, 0))); return g; });
            for (double z = 50; z + 100 < h; z += 150)
            {
                k.Con.Add(new BanSaoSk { Khuon = la, Goc = new Diem3(0, -w, z), Ten = "Lá chớp" });
                k.Con.Add(new BanSaoSk { Khuon = la, Goc = new Diem3(L, w, z), X = -Diem3.TrucX, Y = -Diem3.TrucY, Ten = "Lá chớp" });
            }
            _c.Dat(_c.Gop(k), "Cửa trời", "Cửa trời", goc);
        }

        private void Mang(MangXoiDinhVi mx)
        {
            double r = mx.Rong / 2, s = mx.Sau, t = 3, L = mx.X1 - mx.X0;
            // Máng sau tường chắn mái: thành phía tường cao hơn thành phía mái.
            double them = mx.SauTuong > 0 ? mx.SauTuong - mx.Sau : 0, sA = mx.Y < _m.LuoiTruc.ChieuRong / 2 ? them : 0, sB = them - sA;
            bool inox = mx.VatLieu.IndexOf("inox", StringComparison.OrdinalIgnoreCase) >= 0;
            string vl = inox ? VlInox : VlDiem;
            var k = new KhuonSk { Ten = $"Máng xối {mx.KichThuoc} dài {L:0}", MoTa = mx.VatLieu };
            k.Khoi.Add(CanhSketchUp.Keo("Máng", vl, new Diem3[] { new(0, -r, sA), new(0, -r, -s), new(0, r, -s), new(0, r, sB), new(0, r - t, sB), new(0, r - t, -s + t), new(0, -r + t, -s + t), new(0, -r + t, sA) }, new Diem3(L, 0, 0)));
            foreach (var x in new[] { 0, L - t }) k.Khoi.Add(Hop("Bịt đầu máng", vl, x, -r + t, -s + t, x + t, r - t, 0));
            _c.Dat(_c.Gop(k), "Thoát nước mái", $"Máng {mx.Ma}", new Diem3(mx.X0, mx.Y, mx.CaoDoMieng));
            foreach (var o in mx.Ong)
            {
                double d = o.DuongKinh > 0 ? o.DuongKinh : 110, z0 = o.TrongNha ? 0 : _m.KienTruc.Nen.CotNgoaiNha + 100, l = o.ZDauOng - z0;
                // Ống đứng ở (X, Y) khác tim máng thì có đoạn ngang nối từ đáy máng.
                double lech = mx.Y - o.Y;
                bool ngang = Math.Abs(lech) > r && o.HopThu == null;
                if (ngang) l -= 150;
                if (l < 100) continue;
                var kd = _c.Lay($"ONG|{d:0}|{l:0}|{(ngang ? lech : 0):0}", () =>
                {
                    var g = new KhuonSk { Ten = $"Ống thoát nước D{d:0} cao {l:0}", MoTa = o.VatLieu }; string vo = Vl("Ống uPVC", 226, 228, 228);
                    g.Khoi.Add(CanhSketchUp.Ong("Ống đứng", vo, new Diem3(0, 0, 0), new Diem3(0, 0, l), d));
                    if (ngang) { g.Khoi.Add(CanhSketchUp.Ong("Ống ngang", vo, new Diem3(0, 0, l - d / 2), new Diem3(0, lech, l - d / 2), d)); g.Khoi.Add(CanhSketchUp.Ong("Ống nối máng", vo, new Diem3(0, lech, l - d / 2), new Diem3(0, lech, l + 150), d)); }
                    return g;
                });
                _c.Dat(kd, "Thoát nước mái", $"Ống {o.Ma}", new Diem3(o.X, o.Y, z0));
                if (o.HopThu is (double h0, double h1))
                {
                    // Hộp thu nước ngoài tường và cổ thoát xuyên tường nối vào máng.
                    double b = TuongChanMaiDinhVi.HopRong / 2, y1 = lech - Math.Sign(lech) * r, zc = mx.CaoDoDay + TuongChanMaiDinhVi.CoThoatDay - h0;
                    var kh = _c.Lay($"HOPTHU|{h1 - h0:0}|{y1:0}|{zc:0}", () =>
                    {
                        var g = new KhuonSk { Ten = $"Hộp thu nước {2 * b:0}x{2 * b:0}x{h1 - h0:0}" };
                        g.Khoi.Add(Hop("Hộp thu", vl, -b, -b, 0, b, b, h1 - h0));
                        g.Khoi.Add(Hop("Cổ thoát", vl, -75, Math.Min(Math.Sign(y1) * b, y1), zc, 75, Math.Max(Math.Sign(y1) * b, y1), zc + TuongChanMaiDinhVi.CoThoatCao));
                        return g;
                    });
                    _c.Dat(kh, "Thoát nước mái", $"Hộp thu {o.Ma}", new Diem3(o.X, o.Y, h0));
                }
            }
        }

        // ───────────────────────── phụ kiện ngoài nhà ─────────────────────────

        private void Canopy(CanopyDinhVi c)
        {
            var md = _chuan.MatDung; double h = md.CanopyCao, v = c.Vuon, l = c.Dai;
            // Đúng hình cắt trên mặt đứng: đáy phẳng, mép ngoài thấp 250, vát dần vào tường.
            var k = _c.Lay($"CANOPY|{l:0}|{v:0}|{c.Treo.Count}", () =>
            {
                var g = new KhuonSk { Ten = $"Mái hiên {l:0}x{v:0}" };
                g.Khoi.Add(CanhSketchUp.Keo("Mái hiên", VlMaiHien, new Diem3[] { new(-l / 2, 0, 0), new(-l / 2, v, 0), new(-l / 2, v, h - 250), new(-l / 2, v - 200, h - 80), new(-l / 2, 0, h) }, new Diem3(l, 0, 0)));
                // Thanh treo inox, bản mã ở hai đầu.
                foreach (var (tr, d) in c.Treo)
                {
                    Diem3 a = new(tr.Doc, tr.Ra, tr.Z - c.ZDay), b = new(d.Doc, d.Ra, d.Z - c.ZDay);
                    g.Khoi.Add(CanhSketchUp.Ong("Thanh treo", VlTreo, a, b, CanopyDinhVi.DuongKinhTreo, 12));
                    foreach (var q in new[] { a, b }) g.Khoi.Add(Hop("Bản mã thanh treo", VlTreo, q.X - 90, q.Y - 60, q.Z - 90, q.X + 90, q.Y + 60, q.Z + 90));
                }
                // Dải đèn âm dưới mái đón.
                if (c.Treo.Count > 0) foreach (double x in Enumerable.Range(0, 5).Select(i => l * (i - 2) / 5.5)) g.Khoi.Add(Hop("Đèn âm mái đón", Vl("Đèn tuýp", 250, 244, 224), x - 90, v * 0.55 - 90, -12, x + 90, v * 0.55 + 90, 0));
                return g;
            });
            var y = new Diem3(c.PhapTuyen.X, c.PhapTuyen.Y, 0).DonVi;
            var mat = new Diem3(c.Tam.X, c.Tam.Y, c.ZDay) + y * (LechMatNgoai(c.Tam, c.PhapTuyen));
            _c.Dat(k, "Mái hiên", "Mái hiên cửa xe", mat, y.Cheo(Diem3.TrucZ), y);
        }

        /// <summary>Từ điểm trên tim tường đến mặt ngoài tường.</summary>
        private double LechMatNgoai(Diem2 p, Diem2 ra)
        {
            var c = _m.KienTruc.Cua.Where(q => q.Tuong != null).OrderBy(q => (q.Tam - p).DoDai).FirstOrDefault();
            return c != null && (c.Tam - p).DoDai < 1 ? c.Tuong!.Day / 2 + (p - c.Tuong.DiemTai(c.T)).Nhan(ra) * -1 : 0;
        }

        private void ThangMai(ThangMaiDinhVi t)
        {
            // Hình chiếu cạnh như mặt đứng: thanh dọc cách tường 350–410, lồng bảo vệ từ cao 2500 ra tới 1100.
            double cao = t.ZDinh, r = _chuan.MatDung.ThangRong / 2; string vl = VlThepSon;
            var k = new KhuonSk { Ten = $"Thang lên mái cao {cao:0}" };
            foreach (var x in new[] { -r, r })
            {
                k.Khoi.Add(Hop("Thanh dọc", vl, x - 5, 350, 0, x + 5, 410, cao));
                for (double z = 1200; z < cao - 1000; z += 2400) k.Khoi.Add(Hop("Bản đỡ", vl, x - 5, 0, z, x + 5, 350, z + 60));
            }
            var bac = _c.Lay($"BACMAI|{r:0}", () => { var g = new KhuonSk { Ten = "Bậc thang lên mái" }; g.Khoi.Add(CanhSketchUp.Ong("Bậc", vl, new Diem3(-r, 0, 0), new Diem3(r, 0, 0), 20, 8)); return g; });
            for (double z = 300; z < cao - 100; z += 300) k.Con.Add(new BanSaoSk { Khuon = bac, Goc = new Diem3(0, 380, z), Ten = "Bậc" });
            Diem3 Cung(double g) => new(r * Math.Cos(g), 410 + 690 * Math.Sin(g), 0);
            const int doan = 8;
            var dai = _c.Lay($"LONGMAI|{r:0}", () => { var g = new KhuonSk { Ten = "Đai lồng bảo vệ" }; for (int i = 0; i < doan; i++) g.Khoi.Add(CanhSketchUp.ThanhHop("Đai", vl, Cung(Math.PI * i / doan), Cung(Math.PI * (i + 1) / doan), 5, 50)); return g; });
            for (double z = 2500; z <= cao; z += 750) k.Con.Add(new BanSaoSk { Khuon = dai, Goc = new Diem3(0, 0, z), Ten = "Đai" });
            if (cao > 2600) for (int i = 1; i < doan; i++) { var p = Cung(Math.PI * i / doan); k.Khoi.Add(Hop("Thanh lồng", vl, p.X - 15, p.Y - 3, 2500, p.X + 15, p.Y + 3, cao)); }
            var nen = _m.KienTruc.Nen;
            var y = new Diem3(0, t.PhiaDau ? -1 : 1, 0);
            _c.Dat(_c.Gop(k), "Thang lên mái", "Thang lên mái", new Diem3(t.X, t.PhiaDau ? nen.YMin : nen.YMax, 0), y.Cheo(Diem3.TrucZ), y);
        }

        private void San_NgoaiNha()
        {
            var kt = _m.KienTruc; var n = kt.Nen;
            if (n.XMax <= n.XMin) return;
            double z = n.CotNgoaiNha;
            // Sân phủ dưới chân nhà, khoét đúng phần nền nhà nên móng không lộ ra.
            var hop = new List<(double X0, double Y0, double X1, double Y1)> { (n.XMin, n.YMin, n.XMax, n.YMax) };
            if (kt.VungVanPhong is { NgoaiXuong: true } v) hop.Add((v.X0 - 110, v.Y0 - 110, v.X1 + 110, v.Y1 + 110));
            var (x0, y0, x1, y1) = VungSan();
            Diem3[] V((double X0, double Y0, double X1, double Y1) h, double zz) => new Diem3[] { new(h.X0, h.Y0, zz), new(h.X1, h.Y0, zz), new(h.X1, h.Y1, zz), new(h.X0, h.Y1, zz) };
            var ks = new KhuonSk { Ten = "Sân" };
            ks.Khoi.Add(CanhSketchUp.Keo("Sân", VlBo("Sân, đường nội bộ", "sanDuong"), V((x0, y0, x1, y1), z - 100), new Diem3(0, 0, 100), new[] { (IEnumerable<Diem3>)V(hop[0], z - 100) }));
            _c.Dat(_c.Gop(ks), "Sân", "Sân", new Diem3(0, 0, 0));
            if (hop.Count > 1 && !_m3.Loai<San3D>().Any(s => Math.Abs(s.ZMat) < 700 && s.Nhom != NhomPhanTu.NenXuong))
            {
                double zv = _m.CongTrinh.KhoiVanPhong?.CotNenTang1 ?? 0;
                var kv = new KhuonSk { Ten = "Nền văn phòng" }; var h = hop[1];
                kv.Khoi.Add(Hop("Nền", VlBeTong, h.X0, h.Y0, z, h.X1, h.Y1, zv));
                if (zv > z + 1) _c.Dat(_c.Gop(kv), "Nền", "Nền văn phòng", new Diem3(0, 0, 0));
            }
            foreach (var r in n.Ram)
            {
                double zc = r.Cua.CaoDoBau;
                if (zc - z < 5) continue;
                var a = r.Bien[0]; var b = r.Bien[1]; var ra = r.Bien[2] - b;
                var y = new Diem3(ra.X, ra.Y, 0).DonVi; var x = y.Cheo(Diem3.TrucZ);
                double l = (b - a).DoDai; var goc = (a + b) * 0.5;
                var k = _c.Lay($"RAM|{l:0}|{ra.DoDai:0}|{zc - z:0}", () =>
                {
                    var g = new KhuonSk { Ten = $"Ram dốc {l:0}x{ra.DoDai:0}" };
                    g.Khoi.Add(CanhSketchUp.Keo("Ram dốc", VlBeTong, new Diem3[] { new(-l / 2, 0, 0), new(-l / 2, 0, zc - z), new(-l / 2, ra.DoDai, 0) }, new Diem3(l, 0, 0)));
                    return g;
                });
                _c.Dat(k, "Ram dốc, tam cấp", "Ram dốc", new Diem3(goc.X, goc.Y, z), x, y);
            }
            foreach (var t in kt.TamCap)
            {
                var a = t.Bien[0]; var b = t.Bien[1]; double l = (b - a).DoDai; var goc = (a + b) * 0.5;
                var y = new Diem3(-t.HuongLen.X, -t.HuongLen.Y, 0).DonVi;
                double zTren = z + t.SoBac * t.CaoBac;
                var k = new KhuonSk { Ten = $"Tam cấp {t.SoBac} bậc" };
                for (int i = 0; i < t.SoBac; i++) k.Khoi.Add(Hop($"Bậc {i + 1}", Vl("Đá granite tam cấp", 128, 122, 118), -l / 2, 0, i * t.CaoBac, l / 2, t.SauChieuNghi + (t.SoBac - 1 - i) * t.RongBac, (i + 1) * t.CaoBac));
                _c.Dat(_c.Gop(k), "Ram dốc, tam cấp", "Tam cấp", new Diem3(goc.X, goc.Y, Math.Min(z, zTren)), y.Cheo(Diem3.TrucZ), y);
            }
        }
    }
}
