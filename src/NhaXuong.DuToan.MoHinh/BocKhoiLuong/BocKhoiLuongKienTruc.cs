using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.MoHinh.CauHinh;

namespace NhaXuong.DuToan.MoHinh.BocKhoiLuong
{
    /// <summary>
    /// Bóc khối lượng phần kiến trúc từ mô hình đã dựng (<see cref="MoHinhDaDung"/>): đọc đúng các đối tượng mà bản vẽ đọc
    /// (tường, cửa, phòng, nền, mái, máng xối, ống) nên khối lượng luôn khớp bản vẽ. Không tính lại hình học của Core.
    /// </summary>
    public sealed partial class BocKhoiLuongKienTruc
    {
        private readonly MoHinhDaDung _m;
        private readonly CauHinhDuToanKt _ch;
        private readonly BangKhoiLuong _b = new();
        private MoHinhKienTruc Kt => _m.KienTruc;
        private MoHinhMai Mai => _m.KienTruc.Mai;
        private KhoiVanPhong? Vp => _m.CongTrinh.KhoiVanPhong;

        private BocKhoiLuongKienTruc(MoHinhDaDung m, CauHinhDuToanKt ch) { _m = m; _ch = ch; _b.DoiChu = m.CongTrinh.ChuTheoNha; }

        public static BangKhoiLuong Boc(MoHinhDaDung m, CauHinhDuToanKt? ch = null)
        {
            var x = new BocKhoiLuongKienTruc(m, ch ?? CauHinhDuToanKt.MacDinh());
            x.Tuong();
            x.Seno();
            x.OpWc();
            x.OpTrangTri();
            x.Nen();
            x.LatVanPhong();
            x.MaiTon();
            x.Cua();
            x.CauThang();
            x.TamCap();
            x.VeSinh();
            x.NoiThat();
            x.TranDen();
            x.ThoatNuoc();
            x._b.DoiChuThongBao();
            return x._b;
        }

        // ───────────────────────────── tường ─────────────────────────────

        /// <summary>Cao độ chân tầng t của khối văn phòng (tầng 1 = 0).</summary>
        private double ZTang(int t)
        {
            double z = 0;
            if (Kt.NhieuTang is { } nt) return t <= 1 ? 0 : nt.ZTang(Math.Min(t, nt.SoTang));
            if (Vp == null) return 0;
            for (int k = 1; k < t; k++) z += Vp.CaoTang(k);
            return z;
        }

        /// <summary>Tường thuộc khối văn phòng: tường bao văn phòng, tường bao xưởng cao hết khối văn phòng, vách ngăn nằm trong khối văn phòng.</summary>
        private bool LaTuongVanPhong(TuongDinhVi w)
        {
            if (w.Loai == LoaiTuong.VanPhong || (w.Loai == LoaiTuong.BaoChe && w.TangDen > 1 && Kt.NhieuTang == null)) return true;
            if (w.Loai != LoaiTuong.VachNgan || Kt.VanPhong == null) return false;
            var (x0, y0, x1, y1) = Kt.VanPhong.Value;
            var t = w.DiemTai(w.ChieuDai / 2);
            return t.X >= x0 - 1 && t.X <= x1 + 1 && t.Y >= y0 - 1 && t.Y <= y1 + 1;
        }

        /// <summary>Lỗ cửa trên tường w giao với dải cao độ [z0, z1]: (diện tích m², diễn giải).</summary>
        private (double DienTich, List<string> Ten) LoCua(TuongDinhVi w, double z0, double z1)
        {
            double a = 0;
            var ten = new List<string>();
            foreach (var c in Kt.Cua.Where(c => ReferenceEquals(c.Tuong, w) && c.Loai != LoaiCua.CuaTroi))
            {
                double bau = ZTang(c.Tang) + c.CaoDoBau, dinh = bau + c.Cao;
                double h = Math.Min(z1, dinh) - Math.Max(z0, bau);
                if (h <= 1) continue;
                if (c.Rong * c.Cao / 1e6 <= _ch.HoanThien.TruLoCuaToiThieuM2) continue;
                a += c.Rong * h / 1e6;
                ten.Add(c.Ma);
            }
            return (a, ten);
        }

        /// <summary>Chiều dài cột nằm trên tim tường (để trừ khối xây), chỉ xét tường song song trục.</summary>
        private (double Dai, int SoCot) CotTrongTuong(TuongDinhVi w)
        {
            double dai = 0; int n = 0;
            bool ngang = Math.Abs(w.Huong.Y) < 1e-9, doc = Math.Abs(w.Huong.X) < 1e-9;
            if (!ngang && !doc) return (0, 0);
            foreach (var c in _m.Cot)
            {
                double u0, u1, khoang;
                if (ngang)
                {
                    if (Math.Abs(w.Dau.Y - c.Y) >= c.KichThuocY / 2) continue;
                    u0 = c.X - c.KichThuocX / 2; u1 = c.X + c.KichThuocX / 2;
                    khoang = Math.Min(u1, Math.Max(w.Dau.X, w.Cuoi.X)) - Math.Max(u0, Math.Min(w.Dau.X, w.Cuoi.X));
                }
                else
                {
                    if (Math.Abs(w.Dau.X - c.X) >= c.KichThuocX / 2) continue;
                    u0 = c.Y - c.KichThuocY / 2; u1 = c.Y + c.KichThuocY / 2;
                    khoang = Math.Min(u1, Math.Max(w.Dau.Y, w.Cuoi.Y)) - Math.Max(u0, Math.Min(w.Dau.Y, w.Cuoi.Y));
                }
                if (khoang > 1) { dai += khoang; n++; }
            }
            return (dai, n);
        }

        private string TenVatLieuXay(VatLieuCat v) => v switch
        {
            VatLieuCat.GachDac => "gạch đặc 6,5x10,5x22",
            VatLieuCat.GachRong => "gạch rỗng 2 lỗ 6,5x10,5x22",
            VatLieuCat.Block => "gạch block bê tông không nung",
            VatLieuCat.ThachCao => "vách thạch cao khung xương",
            _ => v.ToString(),
        };

        private string MoTaXay(VatLieuCat v, double day, double cao)
        {
            if (v == VatLieuCat.ThachCao) return $"Làm vách thạch cao khung xương, dày {So.Gon(day)}mm";
            var lop = cao <= 6000 ? "chiều cao ≤6m" : "chiều cao ≤28m";
            return $"Xây tường thẳng {TenVatLieuXay(v)}, dày {So.Gon(day / 10)}cm, {lop}, vữa XM mác {_ch.HoanThien.MacVuaXay}";
        }

        private void ThemXay(VatLieuCat v, double day, double cao, string dienGiai, double m3, string nguon) =>
            _b.Them(HangMucKt.Tuong, MoTaXay(v, day, cao), "m3", dienGiai, m3, nguon, tt =>
            {
                tt.DatSo("day", day / 10);
                tt.DatSo("mac_vua", _ch.HoanThien.MacVuaXay);
                tt.DatSo("cao", cao <= 6000 ? 6 : cao / 1000);
            });

        private string MoTaTrat(bool ngoai) =>
            $"Trát tường {(ngoai ? "ngoài" : "trong")}, dày {So.Gon(_ch.HoanThien.TratDayMm / 10)}cm, vữa XM mác {_ch.HoanThien.MacVuaTrat}";

        private void ThemTrat(bool ngoai, string dg, double m2, string nguon) =>
            _b.Them(HangMucKt.Tuong, MoTaTrat(ngoai), "m2", dg, m2, nguon, tt =>
            {
                tt.DatSo("day", _ch.HoanThien.TratDayMm / 10);
                tt.DatSo("mac_vua", _ch.HoanThien.MacVuaTrat);
            });

        private void ThemSon(bool ngoai, bool daBa, string dg, double m2, string nguon)
        {
            var mt = ngoai ? $"Sơn tường ngoài nhà {(daBa ? "đã bả" : "không bả")}, 1 nước lót 2 nước phủ"
                           : $"Sơn tường trong nhà {(daBa ? "đã bả" : "không bả")}, 1 nước lót 2 nước phủ";
            var d = _b.Lay(HangMucKt.Tuong, mt, "m2");
            if (!daBa && !d.GhiChu.Any()) d.GhiChu.Add("Bảng tra mốc 3 chỉ có mã sơn tường đã bả: kỹ sư kiểm tra mã khi tường không bả.");
            _b.Them(HangMucKt.Tuong, mt, "m2", dg, m2, nguon);
        }

        private void ThemBa(string dg, double m2, string nguon) =>
            _b.Them(HangMucKt.Tuong, "Bả bằng bột bả vào tường", "m2", dg, m2, nguon);

        private void Tuong()
        {
            var ht = _ch.HoanThien;
            foreach (var w in Kt.Tuong)
            {
                double L = w.ChieuDai;
                string ten = string.IsNullOrEmpty(w.Truc) ? w.Ma : $"{w.Ma} (trục {w.Truc})";
                double zBase = ZTang(w.TangTu);
                bool vanPhong = LaTuongVanPhong(w);

                // 1. Phần xây.
                if (w.LaXay && w.CaoXay > 0)
                {
                    double z0 = zBase, z1 = zBase + w.CaoXay;
                    // Tường vượt mái (tường hồi, thu hồi): đỉnh cắt theo dốc mái, chiều cao lấy trung bình.
                    var dinh = Kt.VungVanPhong is { NgoaiXuong: true } && vanPhong ? null : DinhTuong.Dinh(w, z1, Mai, Mai.Zt);
                    bool catMai = dinh != null && dinh.Any(p => p.Z < z1 - 1);
                    double cao = catMai ? DinhTuong.DienTich(dinh!, z0) * 1e6 / L : w.CaoXay;
                    string caoChu = catMai ? $"cao TB {So.M(cao)} (đỉnh theo dốc mái)" : So.M(cao);
                    var (lo, tenLo) = LoCua(w, z0, z1);
                    var (dCot, nCot) = CotTrongTuong(w);
                    double aTong = L * cao / 1e6, aCot = dCot * cao / 1e6;
                    double aNet = aTong - lo - aCot;
                    string dg = $"{ten}: {So.M(L)} × {caoChu}"
                                + (lo > 0 ? $" − cửa {So.D(lo)} m² ({string.Join(", ", tenLo.Distinct())})" : "")
                                + (aCot > 0 ? $" − {nCot} cột {So.M(dCot)} × {So.M(cao)}" : "");
                    double vLt = _m.KetCau.LanhTo.Sum(l => l.Cua.Where(c => ReferenceEquals(c.Tuong, w)).Sum(l.ChiemXay));
                    ThemXay(w.VatLieu, w.Day, w.CaoXay, dg + $" = {So.D(aNet)} m² × dày {So.M(w.Day)}" + (vLt > 0 ? $" − lanh tô {So.D(vLt, 3)} m³" : ""), aNet * w.Day / 1000 - vLt, w.Ma);
                    if (w.VatLieu == VatLieuCat.ThachCao) continue;

                    // Trát, bả, sơn hai mặt.
                    bool matNgoaiLaNgoaiNha = w.Loai == LoaiTuong.BaoChe;
                    string dgMat = dg + $" = {So.D(aNet)}";
                    ThemTrat(matNgoaiLaNgoaiNha, $"{dgMat} (mặt {(matNgoaiLaNgoaiNha ? "ngoài" : "1")})", aNet, w.Ma);
                    ThemTrat(false, $"{dgMat} (mặt {(matNgoaiLaNgoaiNha ? "trong" : "2")})", aNet, w.Ma);

                    if (matNgoaiLaNgoaiNha) ThemSon(true, false, dgMat + " (mặt ngoài)", aNet, w.Ma);
                    else
                    {
                        bool ba1 = vanPhong ? ht.BaTuongTrongVanPhong : ht.BaTuongXuong;
                        bool son1 = vanPhong || ht.SonTuongXuong;
                        if (ba1) ThemBa(dgMat + " (mặt 1)", aNet, w.Ma);
                        if (son1) ThemSon(false, ba1, dgMat + " (mặt 1)", aNet, w.Ma);
                    }
                    bool ba2 = vanPhong ? ht.BaTuongTrongVanPhong : ht.BaTuongXuong;
                    bool son2 = vanPhong || ht.SonTuongXuong;
                    if (ba2) ThemBa($"{dgMat} (mặt {(matNgoaiLaNgoaiNha ? "trong" : "2")})", aNet, w.Ma);
                    if (son2) ThemSon(false, ba2, $"{dgMat} (mặt {(matNgoaiLaNgoaiNha ? "trong" : "2")})", aNet, w.Ma);
                }
                else if (!w.LaXay && w.Loai == LoaiTuong.VachNgan)
                {
                    // Vách ngăn tấm (panel/tôn) cao CaoXay.
                    var (lo, _) = LoCua(w, zBase, zBase + w.CaoXay);
                    double a = L * w.CaoXay / 1e6 - lo;
                    ThemTam(w.VatLieu == VatLieuCat.Ton ? LoaiTamBaoChe.Ton1Lop : LoaiTamBaoChe.PanelEps, w.VatLieu == VatLieuCat.Ton ? 0.45 : w.Day,
                        $"{ten}: {So.M(L)} × {So.M(w.CaoXay)}" + (lo > 0 ? $" − cửa {So.D(lo)}" : "") + $" = {So.D(a)}", a, w.Ma, "vách ngăn");
                }

                // 2. Phần tấm bao che phía trên (hoặc cả mặt khi không xây).
                if (w.Loai == LoaiTuong.BaoChe && w.LoaiTam != LoaiTamBaoChe.Khong)
                {
                    double zDuoi = w.LaXay ? w.CaoXay : 0;
                    var (aTam, moTaCao) = DienTichDaiTren(w, zDuoi);
                    if (aTam <= 0) continue;
                    double zTop = Mai.Mat.Count > 0 ? Mai.ZDinhTuong(Mai.DinhMai) : Mai.CaoDoDinhCot;
                    var (lo, tenLo) = LoCua(w, zDuoi, zTop + 1);
                    double a = aTam - lo;
                    ThemTam(w.LoaiTam, w.DayTam, $"{ten}: {moTaCao}" + (lo > 0 ? $" − cửa {So.D(lo)} m² ({string.Join(", ", tenLo.Distinct())})" : "") + $" = {So.D(a)}", a, w.Ma, "bao che");
                }
            }
        }

        /// <summary>Diện tích tường từ cao độ zDuoi lên đến mặt trên kèo tại tường (mặt dọc: một cao độ; mặt hồi: theo dốc mái).</summary>
        private (double M2, string MoTa) DienTichDaiTren(TuongDinhVi w, double zDuoi)
        {
            double L = w.ChieuDai;
            if (Mai.Mat.Count == 0)
            {
                double h = Math.Max(0, Mai.CaoDoDinhCot - zDuoi);
                return (L * h / 1e6, $"{So.M(L)} × ({So.M(Mai.CaoDoDinhCot)} − {So.M(zDuoi)})");
            }
            if (Math.Abs(w.Huong.Y) < 1e-9)
            {
                double z = Mai.ZDinhTuong(Mai.Zt(w.Dau.Y));
                double h = Math.Max(0, z - zDuoi);
                return (L * h / 1e6, $"{So.M(L)} × ({So.M(z)} − {So.M(zDuoi)})");
            }
            // Mặt hồi: tích phân chiều cao theo y.
            double y0 = Math.Min(w.Dau.Y, w.Cuoi.Y), y1 = Math.Max(w.Dau.Y, w.Cuoi.Y);
            int n = Math.Max(20, (int)Math.Ceiling((y1 - y0) / 50));
            double dy = (y1 - y0) / n, s = 0, zMax = 0;
            for (int i = 0; i < n; i++)
            {
                double z = Mai.ZDinhTuong(Mai.Zt(y0 + (i + 0.5) * dy));
                zMax = Math.Max(zMax, z);
                s += Math.Max(0, z - zDuoi) * dy;
            }
            double hTb = s / (y1 - y0);
            return (s / 1e6, $"{So.M(L)} × cao TB {So.M(hTb)} (từ {So.M(zDuoi)} đến {(Mai.ChanMai == null ? "mặt kèo" : "đỉnh tường chắn mái")}, đỉnh {So.M(zMax)})");
        }

        private void ThemTam(LoaiTamBaoChe loai, double day, string dg, double m2, string nguon, string viTri)
        {
            if (m2 <= 0) return;
            if (loai == LoaiTamBaoChe.Ton1Lop)
            {
                string ma = ((int)Math.Round(day * 100)).ToString("000", CultureInfo.InvariantCulture);
                _b.Them(HangMucKt.Vach, $"Lắp dựng vách tôn {viTri}, tôn sóng vuông mạ màu dày {So.Gon(day)}mm", "m2", dg, m2, nguon, tt =>
                {
                    tt.DatSo("day_ton", day);
                    tt.DatChu("ma_ton", ma);
                });
                return;
            }
            var (ten, ma2) = loai switch
            {
                LoaiTamBaoChe.PanelPu => ("PU", "PU"),
                LoaiTamBaoChe.PanelBongKhoang => ("bông khoáng", "BONG"),
                _ => ("EPS", "EPS"),
            };
            _b.Them(HangMucKt.Vach, $"Lắp dựng vách panel {ten} {viTri}, dày {So.Gon(day)}mm, hai mặt tôn mạ màu", "m2", dg, m2, nguon,
                tt => tt.DatChu("loai_panel", ma2));
        }

        // ───────────────────────────── sênô ─────────────────────────────

        private void Seno()
        {
            if (Mai.DiemMai != KieuDiemMai.Seno || Mai.CaoSeno <= 0 || Mai.Mat.Count == 0) return;
            var vl = Kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.LaXay).Select(w => w.VatLieu).DefaultIfEmpty(VatLieuCat.GachDac).First();
            double dai = Mai.XMax - Mai.XMin;
            var bien = new List<(double Y, string Ten)>();
            double zMin = Mai.Mat.Min(m => Math.Min(m.Zt0, m.Zt1)) + 1;
            if (Mai.Zt(Mai.YMin) <= zMin) bien.Add((Mai.YMin, "phía trục đầu"));
            if (Mai.Zt(Mai.YMax) <= zMin) bien.Add((Mai.YMax, "phía trục cuối"));
            foreach (var (_, ten) in bien)
            {
                double a = dai * Mai.CaoSeno / 1e6;
                string dg = $"Tường sênô {ten}: {So.M(dai)} × {So.M(Mai.CaoSeno)} = {So.D(a)}";
                ThemXay(vl, Mai.DaySeno, Mai.CaoSeno, dg + $" m² × dày {So.M(Mai.DaySeno)}", a * Mai.DaySeno / 1000, "sênô");
                ThemTrat(true, dg + " (mặt ngoài)", a, "sênô");
                ThemTrat(true, dg + " (mặt trong, phía mái)", a, "sênô");
                ThemSon(true, false, dg + " (mặt ngoài)", a, "sênô");
            }
        }

        // ───────────────────────────── ốp ─────────────────────────────

        private void OpWc()
        {
            double h = _ch.HoanThien.OpWcCao;
            if (h <= 0) return;
            foreach (var p in Kt.Phong.Where(p => p.LaWc))
            {
                double chuVi = 2 * ((p.X1 - p.X0) + (p.Y1 - p.Y0));
                double lo = 0;
                foreach (var c in Kt.Cua.Where(c => c.Tang == p.Tang && c.LaCuaDi && c.CaoDoBau < h))
                    if (c.Tam.X >= p.X0 - 300 && c.Tam.X <= p.X1 + 300 && c.Tam.Y >= p.Y0 - 300 && c.Tam.Y <= p.Y1 + 300)
                        lo += c.Rong * (Math.Min(h, c.CaoDoBau + c.Cao) - c.CaoDoBau) / 1e6;
                double a = chuVi * h / 1e6 - lo;
                string dg = $"{p.Ten} tầng {p.Tang}: chu vi {So.M(chuVi)} × {So.M(h)}" + (lo > 0 ? $" − cửa {So.D(lo)}" : "") + $" = {So.D(a)}";
                _b.Them(HangMucKt.Tuong, _ch.HoanThien.GachOpWc, "m2", dg, a, p.Ten);
                // Phần ốp không sơn, không bả.
                bool ba = _ch.HoanThien.BaTuongTrongVanPhong;
                ThemSon(false, ba, $"Trừ ốp {p.Ten} tầng {p.Tang}", -a, p.Ten);
                if (ba) ThemBa($"Trừ ốp {p.Ten} tầng {p.Tang}", -a, p.Ten);
            }
        }

        private void OpTrangTri()
        {
            foreach (var o in Kt.OpTrangTri)
            {
                double a = (o.S1 - o.S0) * (o.Z1 - o.Z0) / 1e6;
                _b.Them(HangMucKt.Tuong, $"Cung cấp, lắp dựng {BoTienTo(LowerDau(o.VatLieu), "tấm ốp", "ốp")} mặt ngoài", "m2",
                    $"Mặt trục {o.Truc}: {So.M(o.S1 - o.S0)} × {So.M(o.Z1 - o.Z0)} = {So.D(a)}", a, "opTrangTri");
            }
        }

        // ───────────────────────────── nền ─────────────────────────────

        private static readonly Dictionary<string, int> BSangMac = new(StringComparer.OrdinalIgnoreCase)
        {
            ["B7.5"] = 100, ["B10"] = 150, ["B12.5"] = 150, ["B15"] = 200, ["B20"] = 250, ["B22.5"] = 300, ["B25"] = 350, ["B30"] = 400, ["B35"] = 450,
        };

        private void Nen()
        {
            var n = Kt.Nen;
            double d = Kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe).Select(w => w.Day).DefaultIfEmpty(0).Max();
            double rx = n.XMax - n.XMin - 2 * d, ry = n.YMax - n.YMin - 2 * d;
            if (rx <= 0 || ry <= 0) return;
            double A = rx * ry / 1e6;
            string dgA = $"({So.M(n.XMax - n.XMin)} − 2 × {So.M(d)}) × ({So.M(n.YMax - n.YMin)} − 2 × {So.M(d)}) = {So.D(A)} m²";
            var lop = Mai.LopNen.Count > 0 ? Mai.LopNen : _m.CongTrinh.KienTruc?.CauTaoNen ?? new List<string>();
            if (lop.Count == 0) { _b.ThongBao.Add("Mô hình không có cấu tạo nền: bỏ qua phần nền."); return; }
            var rxDay = new Regex(@"d[àa]y\s*(\d+(?:[.,]\d+)?)", RegexOptions.IgnoreCase);
            foreach (var l in lop)
            {
                var s = l.ToLowerInvariant();
                if (_m.CongTrinh.LaNhaVanPhong && s.Contains("gạch lát")) continue; // gạch lát tính theo từng phòng ở LatVanPhong
                var mDay = rxDay.Match(l);
                double? day = mDay.Success ? double.Parse(mDay.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture) : null;
                if (s.Contains("bê tông") || s.Contains("be tong"))
                {
                    var mb = Regex.Match(l, @"\bB(\d+(?:[.,]\d)?)\b");
                    string b = mb.Success ? "B" + mb.Groups[1].Value.Replace(',', '.') : _ch.Nen.MaBeTongMacDinh;
                    int mac = BSangMac.TryGetValue(b, out var mm) ? mm : 250;
                    double dd = day ?? 200;
                    string tc = _ch.Nen.ThiCongBeTong ?? "";
                    string moTaTc = tc == "bom" ? ", bê tông thương phẩm đổ bằng máy bơm" : tc == "tron" ? ", vữa bê tông trộn tại chỗ" : "";
                    _b.Them(HangMucKt.Nen, $"Bê tông nền nhà xưởng, đá 1x2, mác {b} (M{mac}){moTaTc}", "m3",
                        $"{dgA} × dày {So.M(dd)}", A * dd / 1000, "nen", tt =>
                        {
                            tt.DatSo("mac", mac);
                            tt.DatChu("da", "1x2");
                            if (tc.Length > 0) tt.DatChu("thi_cong", tc);
                        });
                    if (tc.Length == 0) _b.ThongBao.Add("Bê tông nền: cấu hình chưa chọn cách thi công (bơm/trộn tại chỗ) nên dòng này CẦN CHỌN.");
                    else _b.ThongBao.Add($"Bê tông nền: GIẢ ĐỊNH cách thi công \"{tc}\" theo cấu hình nen.thiCongBeTong.");

                    var mt = Regex.Match(l, @"D(\d+)\s*a\s*(\d+)", RegexOptions.IgnoreCase);
                    if (mt.Success)
                    {
                        double dk = double.Parse(mt.Groups[1].Value, CultureInfo.InvariantCulture), a = double.Parse(mt.Groups[2].Value, CultureInfo.InvariantCulture);
                        int soLop = s.Contains("hai lớp") || s.Contains("2 lớp") ? 2 : 1;
                        double kgM = 0.00617 * dk * dk; // kg/m thép tròn
                        double kgM2 = soLop * 2 * (1000 / a) * kgM * _ch.Nen.HeSoNoiThep;
                        _b.Them(HangMucKt.Nen, $"Sản xuất, lắp dựng cốt thép nền, đường kính d≤{(dk <= 10 ? 10 : 18)}mm", "tấn",
                            $"Lưới D{So.Gon(dk)}a{So.Gon(a)} {soLop} lớp: {soLop} × 2 phương × {So.Gon(1000 / a)} thanh/m × {So.D(kgM, 3)} kg/m × {So.D(_ch.Nen.HeSoNoiThep)} (nối chồng) = {So.D(kgM2, 3)} kg/m² × {So.D(A)} m² / 1000",
                            kgM2 * A / 1000, "nen", tt => tt.DatSo("d", dk));
                    }
                    if (s.Contains("tăng cứng") || s.Contains("hardener"))
                        _b.Them(HangMucKt.Nen, "Xoa phẳng, rải phụ gia tăng cứng mặt nền bê tông", "m2", dgA, A, "nen");
                    if (s.Contains("epoxy"))
                        _b.Them(HangMucKt.Nen, "Sơn epoxy sàn nhà xưởng", "m2", dgA, A, "nen");
                }
                else if (s.Contains("nilon") || s.Contains("ni lon"))
                    _b.Them(HangMucKt.Nen, "Trải lớp nilon chống mất nước lót nền", "m2", dgA + " × 1,0 (chưa tính chồng mí – có trong hao phí)", A, "nen");
                else if (s.Contains("đá dăm") || s.Contains("cấp phối"))
                {
                    double dd = day ?? 150;
                    _b.Them(HangMucKt.Nen, $"Làm lớp cấp phối đá dăm nền nhà xưởng, lu lèn chặt, dày {So.Gon(dd)}mm", "m3",
                        $"{dgA} × dày {So.M(dd)}", A * dd / 1000, "nen");
                }
                else if (s.Contains("cát"))
                {
                    double dd = day ?? 300;
                    var mk = Regex.Match(l, @"K\s*(\d{2})", RegexOptions.IgnoreCase);
                    string k = mk.Success ? "0," + mk.Groups[1].Value : "0,95";
                    _b.Them(HangMucKt.Nen, $"Đắp cát nền móng công trình, độ chặt K={k}", "m3",
                        $"{dgA} × dày {So.M(dd)}" + (day == null ? " (cấu tạo chưa ghi chiều dày – lấy 300)" : ""), A * dd / 1000, "nen");
                    if (day == null || s.Contains("từng lớp")) _b.ThongBao.Add($"Lớp \"{l}\": cấu tạo không ghi tổng chiều dày lớp cát, phần mềm lấy {So.Gon(dd)} mm – kỹ sư sửa theo cao độ san nền thực tế.");
                }
                else if (s.Contains("đất tự nhiên") || s.Contains("dọn sạch"))
                    _b.ThongBao.Add($"Lớp \"{l}\": thuộc san nền/chuẩn bị mặt bằng, không tính trong phần kiến trúc.");
                else
                    _b.Them(HangMucKt.Nen, l, "m2", dgA, A, "nen");
            }
        }

        private void LatVanPhong()
        {
            if (Kt.Phong.Count == 0) return;
            foreach (var p in Kt.Phong.OrderBy(p => p.Tang))
                _b.Them(HangMucKt.Nen, _ch.HoanThien.GachLatVanPhong, "m2", $"{p.Ten} tầng {p.Tang}: {So.D(p.DienTich)} (diện tích thông thuỷ)", p.DienTich, p.Ten);
        }

        // ───────────────────────────── mái ─────────────────────────────

        private void MaiTon()
        {
            if (Mai.Mat.Count == 0) { _b.ThongBao.Add("Mô hình chưa dựng mái: bỏ qua phần mái."); return; }
            double cos = Mai.CosAlpha, dai = Mai.XMax - Mai.XMin;
            double aMat = Mai.RongTon * dai / 1e6;
            double aLs = Mai.TamLaySang.Sum(t => t.DienTich);
            double aCtMo = Mai.CuaTroi.Sum(c => c.Rong * (c.X1 - c.X0)) / 1e6;
            double aCtMai = Mai.CuaTroi.Sum(c => (c.Rong + 2 * c.Vuon) * (c.X1 - c.X0)) / 1e6;
            double aTon = (aMat - aLs - aCtMo + aCtMai) / cos;
            bool pu = Mai.CachNhiet.Loai == LoaiCachNhiet.PU;
            string loai = Mai.LoaiTon switch { LoaiTonMai.SongTron => "sóng tròn", LoaiTonMai.KlipLok => "cliplock (kẹp)", LoaiTonMai.SeamLock => "seamlock (khoá)", _ => "sóng vuông" };
            string mt = pu ? $"Lợp mái tôn PU 3 lớp ({loai}, tôn dày {So.Gon(Mai.DayTon)}mm, lớp PU {So.Gon(Mai.CachNhiet.Day)}mm)"
                           : $"Lợp mái tôn {loai} mạ màu, tôn dày {So.Gon(Mai.DayTon)}mm";
            string ma = pu ? "CACHNHIET" : ((int)Math.Round(Mai.DayTon * 100)).ToString("000", CultureInfo.InvariantCulture);
            Action<NhaXuong.DuToan.DinhMuc.ThuocTinhCongViec> ttTon = tt => { tt.DatSo("day_ton", Mai.DayTon); tt.DatChu("ma_ton", ma); };
            var nguonMai = $"mái {Mai.Dang}, dốc {So.Gon(Mai.DoDoc)}%";
            _b.Them(HangMucKt.Mai, mt, "m2", $"Mặt bằng mái: {So.M(Mai.RongTon)} × {So.M(dai)} = {So.D(aMat)} m² ({Mai.Mat.Count} mặt dốc {So.Gon(Mai.DoDoc)}%)", aMat / cos, nguonMai, ttTon);
            _b.Lay(HangMucKt.Mai, mt, "m2").DienGiai[0].NoiDung += $" / cosα {So.D(cos, 4)} = {So.D(aMat / cos)}";
            if (aLs > 0) _b.Them(HangMucKt.Mai, mt, "m2", $"Trừ tấm lấy sáng: {So.D(aLs)} / {So.D(cos, 4)}", -aLs / cos, "tấm lấy sáng");
            if (Mai.CuaTroi.Count > 0)
                _b.Them(HangMucKt.Mai, mt, "m2", $"{Mai.CuaTroi[0].Ten}: mái {Mai.CuaTroi[0].Ten.ToLowerInvariant()} {So.D(aCtMai)} − lỗ mở trên mái chính {So.D(aCtMo)}, chia cosα", (aCtMai - aCtMo) / cos, "cửa trời");

            if (!pu && Mai.CachNhiet.Loai != LoaiCachNhiet.Khong)
            {
                string cn = Mai.CachNhiet.Loai == LoaiCachNhiet.Eps ? "tấm EPS" : "bông thủy tinh";
                _b.Them(HangMucKt.Mai, $"Lắp {cn} cách nhiệt mái dày {So.Gon(Mai.CachNhiet.Day)}mm" + (Mai.Luoi ? " kèm lưới thép đỡ" : ""), "m2",
                    $"Bằng diện tích tôn mái (trừ tấm lấy sáng) = {So.D(aTon)}", aTon, "cách nhiệt");
            }
            if (aLs > 0)
                _b.Them(HangMucKt.Mai, $"Lợp {BoTienTo(LowerDau(Mai.VatLieuTamLaySang), "tấm lấy sáng", "tấm lấy sáng")}".TrimEnd(), "m2",
                    $"{Mai.TamLaySang.Count} tấm, tổng {So.D(aLs)} m² mặt bằng / cosα {So.D(cos, 4)}", aLs / cos, "tấm lấy sáng");

            if (_ch.Mai.TinhUpNoc)
            {
                foreach (var y in Mai.Noc)
                {
                    // Dưới nóc gió mái chính để hở, tấm úp nóc chỉ còn ở hai đoạn đầu
                    double ho = Mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio && Math.Abs(c.YTim - y) < 1).Sum(c => c.X1 - c.X0), con = dai - ho;
                    if (con > 1) _b.Them(HangMucKt.Mai, "Sản xuất, lắp dựng tôn úp nóc mái", "m", $"Nóc tại y = {So.M(y)}: dài {So.M(dai)}{(ho > 0 ? $" − họng nóc gió {So.M(ho)}" : "")}", con / 1000, "nóc");
                }
                foreach (var c in Mai.CuaTroi)
                    _b.Them(HangMucKt.Mai, "Sản xuất, lắp dựng tôn úp nóc mái", "m", $"Đỉnh {c.Ten.ToLowerInvariant()}: dài {So.M(c.X1 - c.X0)}", (c.X1 - c.X0) / 1000, "cửa trời");
            }
            if (Mai.ChanMai != null)
            {
                double x = Kt.Nen.XMax - Kt.Nen.XMin, y = Kt.Nen.YMax - Kt.Nen.YMin;
                _b.Them(HangMucKt.Mai, "Sản xuất, lắp dựng tôn úp đỉnh tường chắn mái", "m", $"Chu vi tường: 2 × ({So.M(x)} + {So.M(y)})", 2 * (x + y) / 1000, "tường chắn mái");
            }
            if (_ch.Mai.TinhDiemHoi)
            {
                double doc = Mai.RongTon / cos;
                _b.Them(HangMucKt.Mai, "Sản xuất, lắp dựng tôn diềm mái, diềm hồi", "m", $"2 đầu hồi × {So.M(doc)} (mép mái dốc)", 2 * doc / 1000, "diềm hồi");
            }
            foreach (var c in Mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio))
            {
                double hd = HinhNocGio.CaoTon(c, Mai, PhanNocGio.TonDiem), hc = HinhNocGio.CaoTon(c, Mai, PhanNocGio.TonChan), l = c.X1 - c.X0;
                double a = 2 * (hd + hc) * l / 1e6;
                _b.Them(HangMucKt.Mai, mt, "m2", $"Nóc gió trục y = {So.M(c.YTim)}: diềm treo cao {So.M(hd)} + tôn chân cao {So.M(hc)}, 2 bên × {So.M(l)} = {So.D(a)}", a, "nóc gió", ttTon);
            }
            foreach (var c in Mai.CuaTroi.Where(c => c.Loai != LoaiThongGioMai.NocGio))
            {
                double a = 2 * c.Cao * (c.X1 - c.X0) / 1e6;
                _b.Them(HangMucKt.Mai, "Cung cấp, lắp dựng lá chớp thông gió mái (louver tôn)", "m2",
                    $"Cửa trời trục y = {So.M(c.YTim)}: 2 bên × {So.M(c.Cao)} × {So.M(c.X1 - c.X0)} = {So.D(a)}", a, "cửa trời");
            }
        }

        // ───────────────────────────── cửa ─────────────────────────────

        private void Cua()
        {
            foreach (var g in Kt.ThongKeCua.Where(g => g.Loai != LoaiCua.CuaTroi).OrderBy(g => g.Ma, StringComparer.Ordinal))
            {
                double a1 = g.Rong * g.Cao / 1e6;
                _b.Them(HangMucKt.Cua, $"Cung cấp, lắp dựng {LowerDau(g.VatLieu)} – {g.Ma} ({So.Gon(g.Rong)}x{So.Gon(g.Cao)})", "m2",
                    $"{g.Ma}: {g.SoLuong} bộ × {So.M(g.Rong)} × {So.M(g.Cao)} = {So.D(a1 * g.SoLuong)}", a1 * g.SoLuong, g.Ma);
            }
        }

        /// <summary>Thêm tiền tố nếu tên vật liệu chưa bắt đầu bằng nó: ("tấm ốp alu", "tấm ốp", "ốp") → "tấm ốp alu"; ("alu", …) → "ốp alu".</summary>
        private static string BoTienTo(string vatLieu, string batDau, string tienTo) =>
            vatLieu.StartsWith(batDau, StringComparison.OrdinalIgnoreCase) || vatLieu.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase) ? vatLieu : (tienTo + " " + vatLieu).Trim();

        private static string LowerDau(string s) => s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);

        // ───────────────────────────── thoát nước ─────────────────────────────

        private void ThoatNuoc()
        {
            if (Mai.MangXoi.Count == 0) return;
            foreach (var m in Mai.MangXoi)
            {
                double dai = m.X1 - m.X0;
                _b.Them(HangMucKt.ThoatNuoc, $"Sản xuất, lắp dựng {BoTienTo(LowerDau(m.VatLieu), "máng xối", "máng xối")}, khổ {So.Gon(m.Rong)}x{So.Gon(m.Sau)}" + (m.SauTuong > 0 ? $", thành phía tường chắn cao {So.Gon(m.SauTuong)}" : ""), "m",
                    $"{m.Ma} ({(m.Giua ? "máng giữa" : "máng biên")} trục {m.Truc}): {So.M(dai)}", dai / 1000, m.Ma);
            }
            double cotNgoai = Kt.Nen.CotNgoaiNha;
            foreach (var g in Mai.Ong.GroupBy(o => (o.DuongKinh, o.VatLieu)))
            {
                var (dk, vl) = g.Key;
                foreach (var gm in g.GroupBy(o => o.Mang.Ma))
                {
                    var mang = gm.First().Mang;
                    double zDau = gm.First().HopThu != null ? gm.First().ZDauOng : mang.CaoDoMieng, dai1 = (zDau - cotNgoai) / 1000 + _ch.Mai.DoanThemOngM;
                    _b.Them(HangMucKt.ThoatNuoc, $"Lắp đặt ống nhựa thoát nước mưa {vl} D{So.Gon(dk)}, nối bằng dán keo".Replace("  ", " "), "m",
                        $"{gm.Key}: {gm.Count()} ống × ({So.M(zDau)} − ({So.M(cotNgoai)}) + {So.Gon(_ch.Mai.DoanThemOngM)})", gm.Count() * dai1, gm.Key,
                        tt => tt.DatSo("d", dk));
                }
            }
            int nHop = Mai.Ong.Count(o => o.HopThu != null);
            if (nHop > 0)
                _b.Them(HangMucKt.ThoatNuoc, $"Sản xuất, lắp đặt hộp thu nước mái bằng tôn {TuongChanMaiDinhVi.HopRong:0}x{TuongChanMaiDinhVi.HopRong:0}x{TuongChanMaiDinhVi.HopCao:0} kèm cổ thoát xuyên tường", "cái", $"{nHop} ống × 1", nHop, "tường chắn mái");
            int nPheu = Mai.Ong.Count * _ch.Mai.PheuThuMoiOng;
            if (nPheu > 0)
                _b.Them(HangMucKt.ThoatNuoc, "Lắp đặt phễu thu nước mưa kèm cầu chắn rác", "cái", $"{Mai.Ong.Count} ống × {_ch.Mai.PheuThuMoiOng}", nPheu, "ống");
        }
    }
}
