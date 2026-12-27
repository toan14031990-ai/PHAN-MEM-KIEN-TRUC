using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Phần bổ sung: cầu thang + lan can, thiết bị vệ sinh + vách compact, phòng (đọc thẳng mô hình kiến trúc, IFC chưa có)
    /// và bảng thuộc tính NX_… của từng phần tử.</summary>
    public sealed partial class LapKeHoach
    {
        // ───────────────────────── Tầng ─────────────────────────

        private double ZTang(int tang) => tang <= 1 ? 0 : _m3.TimCaoDo("T" + tang)?.Z ?? 0;

        private string MucTang(int tang, double z) =>
            _mucTheoMa.TryGetValue("T" + Math.Max(1, tang), out var t) ? t : MucDuoi(_k.CaoDo, z);

        private static Diem2R D(Diem2 p) => new(R(p.X), R(p.Y));

        // ───────────────────────── Cầu thang, lan can ─────────────────────────

        private void ThemCauThang(CauThangDinhVi t)
        {
            bool bt = t.VatLieu == VatLieuCauThang.Btct;
            string vl = bt ? "Bê tông" : "Thép";
            var ct = new CauThangRevit
            {
                Ma = $"THANG/{t.Ma}/T{t.TangChan}", TenLoai = $"NX Thang {(bt ? "BTCT" : t.VatLieu == VatLieuCauThang.ThepXuongCa ? "thép xương cá" : "thép bản")}",
                VatLieu = "NX " + vl, Btct = bt, Xoan = t.Loai == LoaiCauThang.Xoan || t.Ve.Any(v => v.Xoan),
                ZChan = R(t.ZChan), ZDinh = R(t.ZDinh), MucChan = MucDuoi(_k.CaoDo, t.ZChan), MucDinh = MucTren(_k.CaoDo, t.ZDinh),
                SoBac = t.SoBac, H = R(t.H), B = R(t.B), RongVe = R(t.RongVe), DayBanThang = R(bt ? Math.Max(t.DayBanThang, 80) : Math.Max(t.DayBacThep, 5)),
                CaoLanCan = R(t.CaoLanCan > 0 ? t.CaoLanCan : 900),
            };
            foreach (var v in t.Ve.Where(v => v.SoBac >= 1 && v.CoBac.Count >= v.SoBac))
            {
                if (v.Xoan)
                {
                    for (int i = 0; i + 1 < v.CoBac.Count && i < v.ZBac.Count; i++)
                        ct.BacXoan.Add(new BacXoanRevit { Bien = new[] { v.CoBac[i].A, v.CoBac[i].B, v.CoBac[i + 1].B, v.CoBac[i + 1].A }.Select(D).ToList(), Z = R(v.ZBac[i]) });
                    continue;
                }
                var (a0, b0) = v.CoBac[0]; var (an, bn) = v.CoBac[v.SoBac - 1];
                var p0 = (a0 + b0) * 0.5; var p1 = (an + bn) * 0.5;
                ct.Ve.Add(new VeThangRevit
                {
                    X0 = R(p0.X), Y0 = R(p0.Y), X1 = R(p1.X), Y1 = R(p1.Y), Z0 = R(v.Z0), Z1 = R(v.Z1), SoBac = v.SoBac,
                    Rong = R((b0 - a0).DoDai), Bien = v.Bien.Select(D).ToList(),
                });
            }
            foreach (var c in t.ChieuNghi.Where(c => c.Bien.Count >= 3))
                ct.ChieuNghi.Add(new ChieuNghiRevit { Bien = c.Bien.Select(D).ToList(), Z = R(c.Z), Day = R(Math.Max(c.Day, bt ? 100 : 6)), LaChieuToi = c.LaChieuToi });
            if (_tc.LanCan && t.Loai != LoaiCauThang.Xoan)
            {
                int i = 0;
                foreach (var l in t.LanCan.Where(l => l.Diem.Count >= 2))
                    ct.LanCan.Add(new LanCanRevit
                    {
                        Ma = $"{ct.Ma}/LC{++i}", Diem = l.Diem.Select(D).ToList(), TheoThang = !l.ChiTangTren,
                        Z = R(l.ChiTangTren ? t.ZDinh : t.ZChan), Muc = l.ChiTangTren ? ct.MucDinh : ct.MucChan,
                    });
            }
            // Cùng mã thang ở cùng tầng (khai báo trùng) thì đánh số thêm để mã không trùng.
            if (_k.CauThang.Any(x => x.Ma == ct.Ma)) ct.Ma += "/" + _k.CauThang.Count(x => x.Ma.StartsWith(ct.Ma, StringComparison.Ordinal));
            _k.CauThang.Add(ct);
        }

        // ───────────────────────── Vệ sinh ─────────────────────────

        private const double CaoCompact = 1900, ChanCompact = 150, DayCompact = 12;

        private LoaiRevit LoaiThietBi(NhomFamily nhom, string ten)
        {
            string ma = $"{nhom}:{ten}";
            if (!_loai.TryGetValue(ma, out var l))
                _loai[ma] = l = new LoaiRevit { Ma = ma, Nhom = nhom, Dang = DangTietDienRevit.ChuNhat, TenLoai = "NX " + ten, VatLieu = "NX Sứ vệ sinh" };
            return l;
        }

        private void ThemVeSinh()
        {
            var kt = _m.KienTruc;
            var dem = new Dictionary<string, int>();
            string Ma(string tien, int tang) { string k = $"WC/{tien}/T{tang}"; dem[k] = dem.TryGetValue(k, out var n) ? n + 1 : 1; return $"{k}/{dem[k]}"; }

            foreach (var tb in kt.ThietBiVs)
            {
                double z = ZTang(tb.Tang);
                var h = tb.Huong.DoDai > 1e-9 ? tb.Huong.DonVi : new Diem2(0, 1);
                // Kích thước hình khối dự phòng (mm): rộng dọc tường, sâu ra trước, cao, cao độ đáy.
                var (nhom, ten, rong, sau, cao, day) = tb.Loai switch
                {
                    LoaiThietBiVs.XiBet => ((NhomFamily?)NhomFamily.XiBet, "Xí bệt", 380.0, 680.0, 780.0, 0.0),
                    LoaiThietBiVs.TieuNam => (NhomFamily.TieuNam, "Tiểu nam", 360.0, 330.0, 600.0, 450.0),
                    LoaiThietBiVs.Lavabo => (NhomFamily.Lavabo, "Lavabo", tb.Dai > 0 ? tb.Dai : 600.0, 550.0, 120.0, 730.0),
                    LoaiThietBiVs.ChauGiat => ((NhomFamily?)null, "Chậu giặt", 600.0, 500.0, 300.0, 600.0),
                    _ => ((NhomFamily?)null, "Phễu thu sàn", 150.0, 150.0, 10.0, 0.0),
                };
                bool tam = tb.Loai == LoaiThietBiVs.PheuThu;
                var c = tam ? tb.Goc : tb.Goc + h * (sau / 2);
                _k.ThietBi.Add(new ThietBiRevit
                {
                    Ma = Ma(tb.Loai.ToString().ToUpperInvariant(), tb.Tang), Loai = (LoaiThietBiRevit)(int)tb.Loai,
                    LoaiFamily = nhom is { } nf ? LoaiThietBi(nf, ten).Ma : "", Ten = ten,
                    X = R(tb.Goc.X), Y = R(tb.Goc.Y), Z = R(z), Goc = R(Math.Atan2(h.Y, h.X) * 180 / Math.PI),
                    Tx = R(c.X), Ty = R(c.Y), Rong = R(rong), Sau = R(sau), Cao = R(cao), ZDay = R(day),
                    Muc = MucTang(tb.Tang, z), Phong = tb.Phong,
                });
            }
            foreach (var cb in kt.CuaBuong)
            {
                double z = ZTang(cb.Tang);
                var d = cb.Doc.DoDai > 1e-9 ? cb.Doc.DonVi : new Diem2(1, 0);
                var mv = cb.MoVao.DoDai > 1e-9 ? cb.MoVao.DonVi : new Diem2(-d.Y, d.X);
                var c = cb.BanLe + d * (cb.Rong / 2);
                _k.ThietBi.Add(new ThietBiRevit
                {
                    Ma = Ma("CUABUONG", cb.Tang), Loai = LoaiThietBiRevit.CuaBuongWc, Ten = $"Cửa buồng WC compact {S(cb.Rong)}x{S(CaoCompact - 50)}",
                    X = R(cb.BanLe.X), Y = R(cb.BanLe.Y), Z = R(z), Goc = R(Math.Atan2(mv.Y, mv.X) * 180 / Math.PI),
                    Tx = R(c.X), Ty = R(c.Y), Rong = R(cb.Rong - 8), Sau = DayCompact, Cao = CaoCompact - 50, ZDay = ChanCompact,
                    Muc = MucTang(cb.Tang, z),
                });
            }
            // Vách compact: tường hệ thống mỏng (dày 12 mm), chân hở 150 mm (vách chắn tiểu: 400 → 1300).
            foreach (var v in kt.VachVs)
            {
                double dai = (v.Cuoi - v.Dau).DoDai;
                if (dai < 20) continue;
                double z = ZTang(v.Tang), z0 = z + (v.ChanTieu ? 400 : ChanCompact), z1 = z0 + (v.ChanTieu ? 900 : CaoCompact);
                var n = new Diem2(-(v.Cuoi - v.Dau).DonVi.Y, (v.Cuoi - v.Dau).DonVi.X);
                _k.Tuong.Add(new TuongRevit
                {
                    Ma = Ma(v.ChanTieu ? "VACHTIEU" : "VACH", v.Tang), LoaiTuong = $"NX Compact {S(DayCompact)}", VatLieu = "NX Tấm compact", Day = DayCompact,
                    X0 = R(v.Dau.X), Y0 = R(v.Dau.Y), X1 = R(v.Cuoi.X), Y1 = R(v.Cuoi.Y), ZChan = R(z0), ZDinhLonNhat = R(z1),
                    Nx = R(n.X), Ny = R(n.Y), ChuNhat = true, Muc = MucTang(v.Tang, z), Nhom = "KT-VACH-WC",
                    Bien = new List<DiemSZ> { new() { S = 0, Z = R(z0) }, new() { S = R(dai), Z = R(z0) }, new() { S = R(dai), Z = R(z1) }, new() { S = 0, Z = R(z1) } },
                });
            }
        }

        // ───────────────────────── Phòng ─────────────────────────

        private void ThemPhong()
        {
            foreach (var g in _m.KienTruc.Phong.Where(p => p.X1 - p.X0 > 100 && p.Y1 - p.Y0 > 100).GroupBy(p => p.Tang).OrderBy(g => g.Key))
            {
                int i = 0;
                foreach (var p in g.OrderBy(p => p.Y0).ThenBy(p => p.X0))
                {
                    string so = $"{g.Key}.{++i:00}";
                    _k.Phong.Add(new PhongRevit
                    {
                        Ma = $"PHONG/T{g.Key}/{i:00}", Ten = p.Ten, So = so, X = R(p.Tam.X), Y = R(p.Tam.Y),
                        DienTich = Math.Round(p.DienTich, 2), Muc = MucTang(g.Key, ZTang(g.Key)),
                    });
                }
            }
        }

        // ───────────────────────── Thuộc tính ─────────────────────────

        /// <summary>Tiền tố tham số chia sẻ của add-in.</summary>
        public const string TienToThamSo = "NX_";

        private static string CoKhong(bool b) => b ? "có" : "không";

        private void GhiThuocTinh()
        {
            var theoMa = new Dictionary<string, PhanTu3D>();
            foreach (var p in _m3.PhanTu) if (!theoMa.ContainsKey(p.Ma)) theoMa[p.Ma] = p;
            PhanTu3D? Goc(string ma)
            {
                for (string m = ma; m.Length > 0; )
                {
                    if (theoMa.TryGetValue(m, out var p)) return p;
                    int i = m.LastIndexOf('/');
                    if (i <= 0) break;
                    m = m.Substring(0, i);
                }
                return null;
            }
            Dictionary<string, string> Bang(string ma, string nhom, string tenLoai)
            {
                var d = new Dictionary<string, string>();
                void Dat(string k, string? v) { if (!string.IsNullOrWhiteSpace(v)) d[TienToThamSo + k] = v!.Trim(); }
                Dat("Ma", ma);
                Dat("Nhom", nhom);
                Dat("Loai", tenLoai.StartsWith("NX ", StringComparison.Ordinal) ? tenLoai.Substring(3) : tenLoai);
                var p = Goc(ma);
                if (p != null)
                {
                    if (p.Ma != ma) Dat("MaGoc", p.Ma);
                    Dat("Ten", p.Ten);
                    Dat("KyHieu", p.KyHieu);
                    Dat("Tang", _m3.TimCaoDo(p.Tang)?.Ten ?? p.Tang);
                    Dat("ViTri", p.ViTri);
                    Dat("VatLieu", p.VatLieu);
                    Dat("ChiuLuc", CoKhong(p.ChiuLuc));
                    Dat("BenNgoai", CoKhong(p.BenNgoai));
                    switch (p)
                    {
                        case Thanh3D t:
                            Dat("TietDien", t.TdDau.Ten == t.TdCuoi.Ten ? t.TdDau.Ten : $"{t.TdDau.Ten} → {t.TdCuoi.Ten}");
                            Dat("ChieuDai", S(Math.Round(t.ChieuDai)) + " mm");
                            if (_m3.TietDienDaTinh && t.ChiuLuc) Dat("NguonTietDien", _m3.NguonTietDien);
                            break;
                        case Tuong3D w:
                            Dat("ChieuDay", S(w.Day) + " mm");
                            Dat("LoaiTuong", w.LoaiTuong.ToString());
                            Dat("Truc", w.Truc);
                            break;
                        case Cua3D c:
                            Dat("MaCua", c.KyHieu);
                            Dat("KichThuoc", $"{S(c.Rong)}x{S(c.Cao)}");
                            Dat("CaoDoBau", S(c.ZBau) + " mm");
                            Dat("SoCanh", c.HaiCanh ? "2" : "1");
                            Dat("BanLe", c.BanLe.ToString());
                            if (c.SoO > 0) Dat("SoOKinh", S(c.SoO));
                            if (CuaDinhVi.LaMoQuay(c.LoaiCua)) Dat("ChieuMo", c.HuongMo.ToString());
                            Dat("TuongChu", c.MaTuong);
                            break;
                        case San3D s:
                            Dat("ChieuDay", S(s.Day) + " mm");
                            Dat("CaoDoMat", S(s.ZMat) + " mm");
                            break;
                        case Den3D dn:
                            Dat("KichThuoc", dn.Tron ? $"Ø{S(dn.RongX)}" : $"{S(dn.RongX)}x{S(dn.RongY)}");
                            Dat("CaoDoDay", S(dn.ZTren - dn.Cao) + " mm");
                            break;
                        case MatMai3D m:
                            Dat("ChieuDay", S(m.Day) + " mm");
                            Dat("DoDoc", S(Math.Round(m.DoDoc, 2)) + " %");
                            break;
                        case Mong3D mg:
                            Dat("ChieuCao", S(mg.H) + " mm");
                            Dat("CaoDoDay", S(mg.ZDay) + " mm");
                            break;
                        case Coc3D c:
                            Dat("Canh", S(c.Canh) + " mm");
                            Dat("ChieuDai", S(Math.Round(c.ZDinh - c.ZMui)) + " mm");
                            Dat("DaiCoc", c.MaDai);
                            break;
                    }
                    foreach (var kv in p.ThuocTinh) Dat(TenKhoa(kv.Key), kv.Value);
                }
                return d;
            }
            string TenLoai(string ma) => _loai.TryGetValue(ma, out var l) ? l.TenLoai : "";

            foreach (var c in _k.Cot) _k.ThuocTinh[c.Ma] = Bang(c.Ma, c.Nhom, TenLoai(c.Loai));
            foreach (var t in _k.Thanh) _k.ThuocTinh[t.Ma] = Bang(t.Ma, t.Nhom, TenLoai(t.Loai));
            foreach (var m in _k.Mong) _k.ThuocTinh[m.Ma] = Bang(m.Ma, "KC-MONG", TenLoai(m.Loai));
            foreach (var w in _k.Tuong)
            {
                var d = _k.ThuocTinh[w.Ma] = Bang(w.Ma, w.Nhom, w.LoaiTuong);
                if (w.Nhom == "KT-VACH-WC") { d[TienToThamSo + "Ten"] = "Vách compact WC"; d[TienToThamSo + "VatLieu"] = "Tấm compact HPL"; d[TienToThamSo + "ChieuDay"] = S(w.Day) + " mm"; }
            }
            foreach (var c in _k.Cua) _k.ThuocTinh[c.Ma] = Bang(c.Ma, "KT-CUA", TenLoai(c.Loai));
            foreach (var s in _k.San) _k.ThuocTinh[s.Ma] = Bang(s.Ma, s.Nhom, s.LoaiSan);
            foreach (var t in _k.Tran) _k.ThuocTinh[t.Ma] = Bang(t.Ma, t.Nhom, t.LoaiSan);
            foreach (var d in _k.Den) _k.ThuocTinh[d.Ma] = Bang(d.Ma, d.Nhom, d.Ten);
            foreach (var m in _k.Mai) _k.ThuocTinh[m.Ma] = Bang(m.Ma, m.Nhom, m.LoaiMai);
            foreach (var t in _k.CauThang)
            {
                var d = Bang(t.Ma, "KT-CAU-THANG", t.TenLoai);
                d[TienToThamSo + "SoBac"] = t.SoBac.ToString(CultureInfo.InvariantCulture);
                d[TienToThamSo + "CaoBac"] = S(Math.Round(t.H, 1)) + " mm";
                d[TienToThamSo + "RongBac"] = S(t.B) + " mm";
                d[TienToThamSo + "RongVe"] = S(t.RongVe) + " mm";
                d[TienToThamSo + "VatLieu"] = t.VatLieu.Replace("NX ", "");
                d[TienToThamSo + "CaoDo"] = $"{S(t.ZChan)} → {S(t.ZDinh)} mm";
                _k.ThuocTinh[t.Ma] = d;
                foreach (var l in t.LanCan)
                    _k.ThuocTinh[l.Ma] = new Dictionary<string, string>
                    {
                        [TienToThamSo + "Ma"] = l.Ma, [TienToThamSo + "Nhom"] = "KT-LAN-CAN", [TienToThamSo + "MaGoc"] = t.Ma,
                        [TienToThamSo + "ChieuCao"] = S(t.CaoLanCan) + " mm",
                    };
            }
            foreach (var t in _k.TrangTri)
                _k.ThuocTinh[t.Ma] = new Dictionary<string, string>
                {
                    [TienToThamSo + "Ma"] = t.Ma, [TienToThamSo + "Nhom"] = t.Nhom, [TienToThamSo + "Ten"] = t.Ten,
                    [TienToThamSo + "VatLieu"] = t.VatLieu.Replace("NX ", ""), [TienToThamSo + "ViTri"] = "Mặt tiền",
                };
            foreach (var w in _k.Tuong.Where(w => _k.MauVatLieu.ContainsKey(w.VatLieu))) _k.ThuocTinh[w.Ma][TienToThamSo + "HoanThien"] = w.VatLieu.Replace("NX ", "");
            foreach (var m in _k.Mai.Where(m => _k.MauVatLieu.ContainsKey(m.VatLieu))) _k.ThuocTinh[m.Ma][TienToThamSo + "HoanThien"] = m.VatLieu.Replace("NX ", "");
            foreach (var tb in _k.ThietBi)
            {
                var d = Bang(tb.Ma, "KT-VE-SINH", tb.Ten);
                d[TienToThamSo + "Ten"] = tb.Ten;
                if (tb.Phong.Length > 0) d[TienToThamSo + "Phong"] = tb.Phong;
                _k.ThuocTinh[tb.Ma] = d;
            }
            foreach (var p in _k.Phong)
                _k.ThuocTinh[p.Ma] = new Dictionary<string, string>
                {
                    [TienToThamSo + "Ma"] = p.Ma, [TienToThamSo + "Nhom"] = "KT-PHONG", [TienToThamSo + "Ten"] = p.Ten,
                    [TienToThamSo + "DienTichThietKe"] = S(p.DienTich) + " m²",
                };
        }

        /// <summary>Tên tham số từ khoá thuộc tính của mô hình 3D: bỏ ký tự không hợp lệ trong tên tham số Revit.</summary>
        public static string TenKhoa(string k)
        {
            var c = k.Where(ch => char.IsLetterOrDigit(ch) || ch == '_').ToArray();
            return c.Length == 0 ? "ThuocTinh" : new string(c);
        }
    }
}
