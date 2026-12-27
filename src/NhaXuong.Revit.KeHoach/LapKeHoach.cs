using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Lập kế hoạch dựng Revit từ MÔ HÌNH 3D TRUNG LẬP (<see cref="MoHinh3D"/>, dùng chung với bộ ghi IFC): mỗi phần tử Revit
    /// mang đúng mã (<see cref="PhanTu3D.Ma"/>) của phần tử IFC tương ứng, cùng hình học, nên Revit, IFC và bản vẽ khớp nhau.
    /// Không gọi Revit API: kết quả là danh sách phần tử + loại, kiểm thử được trên máy không có Revit.</summary>
    public sealed partial class LapKeHoach
    {
        private static readonly CultureInfo VN = CultureInfo.InvariantCulture;
        private readonly MoHinhDaDung _m;
        private readonly MoHinh3D _m3;
        private readonly TuyChonKeHoach _tc;
        private readonly KeHoachRevit _k = new();
        private readonly Dictionary<string, LoaiRevit> _loai = new();
        private readonly Dictionary<string, string> _mucTheoMa = new();

        private LapKeHoach(MoHinhDaDung m, MoHinh3D m3, TuyChonKeHoach? tc)
        {
            _m = m; _m3 = m3;
            _tc = tc ?? new TuyChonKeHoach();
        }

        /// <summary>Dựng mô hình 3D trung lập từ mô hình đã dựng rồi lập kế hoạch.</summary>
        public static KeHoachRevit Lap(MoHinhDaDung m, TuyChonKeHoach? tc = null, string nguon = "") => Lap(m, DungMoHinh3D.Dung(m), tc, nguon);

        public static KeHoachRevit Lap(MoHinhDaDung m, MoHinh3D m3, TuyChonKeHoach? tc = null, string nguon = "") => new LapKeHoach(m, m3, tc).Chay(nguon);

        /// <summary>Nhóm phần tử 3D có được dựng theo tuỳ chọn không.</summary>
        public static bool CoDung(TuyChonKeHoach tc, NhomPhanTu n) => n switch
        {
            NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong => tc.Cot,
            NhomPhanTu.Keo or NhomPhanTu.KhungNocGio => tc.Keo,
            NhomPhanTu.DamCauTruc or NhomPhanTu.ChanCuoiRay => tc.DamCauTruc,
            NhomPhanTu.DamVanPhong => tc.DamVanPhong,
            NhomPhanTu.DamSanXuong => tc.DamVanPhong,
            NhomPhanTu.GiangMong => tc.GiangMong,
            NhomPhanTu.XaGoMai or NhomPhanTu.XaGoNocGio => tc.XaGoMai,
            NhomPhanTu.XaGoTuong => tc.XaGoTuong,
            NhomPhanTu.ThanhChongXaGo => tc.ThanhChongXaGo,
            NhomPhanTu.GiangMai => tc.GiangMai,
            NhomPhanTu.GiangCot => tc.GiangCot,
            NhomPhanTu.ThanhChong => tc.ThanhChong,
            NhomPhanTu.TuongXay or NhomPhanTu.TuongTam or NhomPhanTu.VachNgan => tc.Tuong,
            NhomPhanTu.NenXuong or NhomPhanTu.SanVanPhong or NhomPhanTu.SanXuong => tc.San,
            NhomPhanTu.BanDocXe or NhomPhanTu.DamDocXe => tc.San,
            NhomPhanTu.CotDocXe => tc.Cot,
            NhomPhanTu.MaiTon or NhomPhanTu.TonNocGio => tc.Mai,
            NhomPhanTu.Mong => tc.Mong || tc.CoMong,
            NhomPhanTu.Coc => tc.Coc,
            NhomPhanTu.CuaDi or NhomPhanTu.CuaSo => tc.Cua && tc.Tuong,
            NhomPhanTu.Tran or NhomPhanTu.Den => tc.Tran,
            _ => true,
        };

        /// <summary>Nhóm hiển thị (tiền tố KC-/KT-) ghi trên phần tử Revit.</summary>
        public static string TenNhom(NhomPhanTu n) => n switch
        {
            NhomPhanTu.Cot or NhomPhanTu.CotHoi => "KC-COT",
            NhomPhanTu.CotVanPhong => "KC-COT-VP",
            NhomPhanTu.Keo => "KC-KEO",
            NhomPhanTu.DamCauTruc => "KC-DAM-CAU-TRUC",
            NhomPhanTu.ChanCuoiRay => "KC-CHAN-CUOI-RAY",
            NhomPhanTu.DamVanPhong => "KC-DAM-VP",
            NhomPhanTu.DamSanXuong => "KC-DAM-SAN",
            NhomPhanTu.SanXuong => "KC-SAN-TANG",
            NhomPhanTu.BanDocXe or NhomPhanTu.DamDocXe or NhomPhanTu.CotDocXe => "KC-DOC-XE",
            NhomPhanTu.GiangMong => "KC-GIANG-MONG",
            NhomPhanTu.XaGoMai => "KC-XA-GO-MAI",
            NhomPhanTu.XaGoTuong => "KC-XA-GO-TUONG",
            NhomPhanTu.ThanhChongXaGo => "KC-THANH-CHONG-XA-GO",
            NhomPhanTu.GiangMai => "KC-GIANG-MAI",
            NhomPhanTu.GiangCot => "KC-GIANG-COT",
            NhomPhanTu.ThanhChong => "KC-THANH-CHONG",
            NhomPhanTu.TuongXay => "KT-TUONG-XAY",
            NhomPhanTu.TuongTam => "KT-TUONG-TAM",
            NhomPhanTu.VachNgan => "KT-VACH",
            NhomPhanTu.NenXuong => "KT-NEN",
            NhomPhanTu.SanVanPhong => "KC-SAN-VP",
            NhomPhanTu.MaiTon => "KT-MAI",
            NhomPhanTu.KhungNocGio => "KC-NOC-GIO",
            NhomPhanTu.XaGoNocGio => "KC-XA-GO-NOC-GIO",
            NhomPhanTu.TonNocGio => "KT-NOC-GIO",
            NhomPhanTu.Mong => "KC-MONG",
            NhomPhanTu.Coc => "KC-COC",
            NhomPhanTu.Tran => "KT-TRAN",
            NhomPhanTu.Den => "KT-DEN",
            _ => "KT-CUA",
        };

        private KeHoachRevit Chay(string nguon)
        {
            _k.TenCongTrinh = _m3.TenCongTrinh;
            _k.DiaDiem = _m3.DiaDiem;
            _k.HangMuc = _m3.HangMuc;
            _k.ChuDauTu = _m3.ChuDauTu;
            _k.MaHoSo = _m3.MaHoSo;
            _k.NguonMoHinh = nguon;
            _k.GhiChuTietDien = _m3.NguonTietDien;

            foreach (var c in _m3.CaoDo.OrderBy(c => c.Z))
            {
                if (_k.CaoDo.Any(x => x.Ten == c.Ten)) continue;
                _k.CaoDo.Add(new MucCaoDo { Ten = c.Ten, Z = R(c.Z) });
                _mucTheoMa[c.Ma] = c.Ten;
            }
            foreach (var t in _m3.Truc)
            {
                var a = t.DiemDau; var b = t.DiemCuoi;
                _k.Truc.Add(new TrucRevit { Ten = t.Ten, Ngang = t.Ngang, X0 = R(a.X), Y0 = R(a.Y), X1 = R(b.X), Y1 = R(b.Y), LaTrucPhu = t.LaTrucPhu });
            }

            var tuong = new Dictionary<string, List<TuongRevit>>();
            var cuaDung = new HashSet<string>(_m3.Loai<Cua3D>().Where(c => CoDung(_tc, c.Nhom)).Select(c => c.Ma));
            foreach (var p in _m3.PhanTu)
            {
                if (!CoDung(_tc, p.Nhom)) continue;
                switch (p)
                {
                    case Thanh3D t when t.Nhom is NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong or NhomPhanTu.CotDocXe: ThemCot(t); break;
                    case Thanh3D t: ThemThanh(t); break;
                    case Mong3D mg: ThemMong(mg); break;
                    case Coc3D c: ThemCoc(c); break;
                    case Tuong3D w: tuong[w.Ma] = ThemTuongMang(w, cuaDung); break;
                    case San3D { Nhom: NhomPhanTu.Tran } t: ThemTran(t); break;
                    case Den3D d: ThemDen(d); break;
                    case San3D s: ThemSan(s); break;
                    case MatMai3D mm: ThemMai(mm); break;
                }
            }
            foreach (var c in _m3.Loai<Cua3D>().Where(c => CoDung(_tc, c.Nhom)))
                if (tuong.TryGetValue(c.MaTuong, out var manh)) ThemCua(c, ChonManh(c, manh));
            if (_tc.CauThang) foreach (var t in _m.KienTruc.CauThang) ThemCauThang(t);
            if (_tc.VeSinh) ThemVeSinh();
            if (_tc.Phong) ThemPhong();
            ThemMatTien();
            GhiChuChung();
            if (_tc.ThuocTinh) GhiThuocTinh();
            _k.Loai = _loai.Values.OrderBy(l => l.Nhom).ThenBy(l => l.TenLoai, StringComparer.Ordinal).ToList();
            KiemTraKeHoach.KiemTra(_k, _m, _m3, _tc);
            return _k;
        }

        // ───────────────────────── Cao độ ─────────────────────────

        /// <summary>Level cao nhất không vượt quá z; nếu z thấp hơn mọi level thì lấy level thấp nhất.</summary>
        public static string MucDuoi(IReadOnlyList<MucCaoDo> ds, double z)
        {
            var d = ds.Where(c => c.Z <= z + 1).OrderByDescending(c => c.Z).FirstOrDefault() ?? ds.OrderBy(c => c.Z).First();
            return d.Ten;
        }

        /// <summary>Level thấp nhất không thấp hơn z (đỉnh cột); nếu z cao hơn mọi level thì lấy level cao nhất.</summary>
        public static string MucTren(IReadOnlyList<MucCaoDo> ds, double z)
        {
            var d = ds.Where(c => c.Z >= z - 1).OrderBy(c => c.Z).FirstOrDefault() ?? ds.OrderByDescending(c => c.Z).First();
            return d.Ten;
        }

        /// <summary>Level của phần tử: theo tầng của mô hình 3D (cùng IfcBuildingStorey) nếu có, không thì level ngay dưới z.</summary>
        private string Muc(PhanTu3D p, double z) => _mucTheoMa.TryGetValue(p.Tang, out var t) ? t : MucDuoi(_k.CaoDo, z);

        // ───────────────────────── Loại (type) ─────────────────────────

        private static string S(double v) => v.ToString("0.##", VN);
        private static double R(double v) => Math.Round(v, 2);

        /// <summary>Loại Revit cho một tiết diện kết cấu; null với ray cầu trục (không dựng).</summary>
        private LoaiRevit? LoaiTietDien(TietDienKc td, bool laCot, string vatLieu)
        {
            NhomFamily nhom; DangTietDienRevit dang; var kt = new Dictionary<string, double>();
            switch (td.Dang)
            {
                case DangTietDien.I:
                    nhom = laCot ? NhomFamily.CotThepI : NhomFamily.DamThepI; dang = DangTietDienRevit.I;
                    kt["h"] = td.H; kt["b"] = td.B; kt["tw"] = td.Tw; kt["tf"] = td.Tf; break;
                case DangTietDien.ChuNhat:
                    nhom = laCot ? NhomFamily.CotBtct : NhomFamily.DamBtct; dang = DangTietDienRevit.ChuNhat;
                    kt["b"] = td.B; kt["h"] = td.H; break;
                case DangTietDien.C:
                case DangTietDien.Z:
                    nhom = td.Dang == DangTietDien.C ? NhomFamily.XaGoC : NhomFamily.XaGoZ; dang = td.Dang == DangTietDien.C ? DangTietDienRevit.C : DangTietDienRevit.Z;
                    kt["h"] = td.H; kt["b"] = td.B; kt["c"] = td.Tf; kt["t"] = td.Tw; kt["tf"] = td.Tw; break;
                case DangTietDien.Tron:
                    nhom = NhomFamily.ThanhTron; dang = DangTietDienRevit.Tron; kt["d"] = td.H; break;
                case DangTietDien.Ong:
                    nhom = laCot && td.VatLieu == VatLieuKc.Btct ? NhomFamily.CocTron : NhomFamily.Ong; dang = DangTietDienRevit.Ong; kt["d"] = td.H; kt["t"] = td.Tw; break;
                case DangTietDien.L:
                    nhom = NhomFamily.ThepGoc; dang = DangTietDienRevit.L; kt["h"] = td.H; kt["b"] = td.B; kt["t"] = td.Tw; break;
                default:
                    return null;
            }
            string ma = $"{nhom}:{td.Ten}";
            if (!_loai.TryGetValue(ma, out var l))
                _loai[ma] = l = new LoaiRevit { Ma = ma, Nhom = nhom, Dang = dang, TenLoai = "NX " + td.Ten, KichThuoc = kt, VatLieu = "NX " + vatLieu };
            return l;
        }

        private LoaiRevit LoaiChuNhatBtct(double b, double h, string vatLieu) =>
            LoaiTietDien(TietDienKc.ChuNhat(b, h, ten: $"{S(b)}x{S(h)}"), true, vatLieu)!;

        // ───────────────────────── Thanh ─────────────────────────

        private static (double X, double Y, double Z) V(Diem3 d) => (d.X, d.Y, d.Z);

        private const int SoBacCotVat = 4;

        /// <summary>Cột vát: Revit dựng đoạn vát thành các đoạn thẳng đứng tiết diện tăng dần, mép ngoài thẳng hàng.</summary>
        private void ThemCotVat(Thanh3D t)
        {
            for (int i = 0; i < SoBacCotVat; i++)
            {
                double ta = (double)i / SoBacCotVat, tb = (double)(i + 1) / SoBacCotVat;
                Diem3 P(double k) => t.Dau + (t.Cuoi - t.Dau) * k;
                var giua = P((ta + tb) / 2); var td = CotVat.TheoTyLe(t.TdDau, t.TdCuoi, (ta + tb) / 2);
                var tron = TietDienKc.ChuI(Math.Round(td.H), td.B, td.Tw, td.Tf);
                ThemCot(new Thanh3D
                {
                    Ma = i == 0 ? t.Ma : $"{t.Ma}/VAT{i + 1}", KyHieu = t.KyHieu, Ten = $"{t.Ten} (đoạn vát {i + 1}/{SoBacCotVat})", Nhom = t.Nhom, Tang = t.Tang, ViTri = t.ViTri, VatLieu = t.VatLieu, HuongCao = t.HuongCao, BenNgoai = t.BenNgoai,
                    Dau = new Diem3(giua.X, giua.Y, P(ta).Z), Cuoi = new Diem3(giua.X, giua.Y, P(tb).Z), TdDau = tron, TdCuoi = tron,
                });
            }
            string ghi = $"Cột biên vát: đoạn vát dựng thành {SoBacCotVat} đoạn tiết diện tăng dần từ chân đoạn vát lên; bản vẽ gia công lấy theo tờ chi tiết cột.";
            if (!_k.GhiChu.Contains(ghi)) _k.GhiChu.Add(ghi);
        }

        private void ThemCot(Thanh3D t)
        {
            if (t.Vat) { ThemCotVat(t); return; }
            var l = LoaiTietDien(t.TdDau, true, t.VatLieu);
            if (l == null) return;
            double z0 = Math.Min(t.Dau.Z, t.Cuoi.Z), z1 = Math.Max(t.Dau.Z, t.Cuoi.Z);
            _k.Cot.Add(new CotRevit
            {
                Ma = t.Ma, Loai = l.Ma, Nhom = TenNhom(t.Nhom), X = R(t.Dau.X), Y = R(t.Dau.Y), ZChan = R(z0), ZDinh = R(z1),
                // 0: h theo Y (cột khung); 90: h theo X (cột hồi đặt quay).
                GocXoay = Math.Abs(t.TdDau.H - t.TdDau.B) < 0.5 ? 0 : t.HTheoX ? 90 : 0,
                MucChan = Muc(t, z0), MucDinh = MucTren(_k.CaoDo, z1), ViTri = t.Ten,
            });
        }

        private void ThemThanh(Thanh3D t)
        {
            // Nách vát: Revit dựng một thanh tiết diện đầu lớn, mặt trên phẳng với mặt trên kèo (đặt theo mặt trên).
            bool dauLon = t.TdDau.H >= t.TdCuoi.H;
            var lon = dauLon ? t.TdDau : t.TdCuoi;
            var l = LoaiTietDien(lon, false, t.VatLieu);
            if (l == null) return;
            var u = t.HuongCao.DonVi;
            Diem3 p0 = t.Dau, p1 = t.Cuoi;
            var canh = CanhDung.Giua;
            string? loaiCuoi = null;
            if (t.Vat || t.LechDau > 0.1 || t.LechCuoi > 0.1)
            {
                // Mặt trên tại mỗi đầu = trọng tâm (dời −Lech theo HuongCao) + H/2.
                p0 = t.Dau + u * (t.TdDau.H / 2 - t.LechDau);
                p1 = t.Cuoi + u * (t.TdCuoi.H / 2 - t.LechCuoi);
                canh = CanhDung.Tren;
                if (t.Vat) loaiCuoi = LoaiTietDien(dauLon ? t.TdCuoi : t.TdDau, false, t.VatLieu)?.Ma;
            }
            var truc = V(p1 - p0);
            var uu = VuongGocHoa(truc, V(u));
            _k.Thanh.Add(new ThanhRevit
            {
                Ma = t.Ma, Loai = l.Ma, Nhom = TenNhom(t.Nhom),
                KetCau = t.Nhom is NhomPhanTu.GiangMai or NhomPhanTu.GiangCot ? LoaiKetCauRevit.Giang : LoaiKetCauRevit.Dam,
                X0 = R(p0.X), Y0 = R(p0.Y), Z0 = R(p0.Z), X1 = R(p1.X), Y1 = R(p1.Y), Z1 = R(p1.Z), CanhDung = canh,
                Ux = Math.Round(uu.X, 6), Uy = Math.Round(uu.Y, 6), Uz = Math.Round(uu.Z, 6), GocMatCat = Math.Round(GocMatCat(truc, uu), 4),
                LoaiCuoi = loaiCuoi, Muc = Muc(t, Math.Min(p0.Z, p1.Z)), ViTri = t.Ten,
            });
        }

        private static (double X, double Y, double Z) Chuan((double X, double Y, double Z) v)
        {
            double l = Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
            return l < 1e-12 ? v : (v.X / l, v.Y / l, v.Z / l);
        }

        private static double Nhan((double X, double Y, double Z) a, (double X, double Y, double Z) b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        private static (double X, double Y, double Z) Cheo((double X, double Y, double Z) a, (double X, double Y, double Z) b) =>
            (a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

        /// <summary>Bỏ thành phần dọc trục của véc tơ lên và chuẩn hoá.</summary>
        private static (double X, double Y, double Z) VuongGocHoa((double X, double Y, double Z) truc, (double X, double Y, double Z) u)
        {
            var d = Chuan(truc);
            double k = Nhan(u, d);
            var v = Chuan((u.X - k * d.X, u.Y - k * d.Y, u.Z - k * d.Z));
            if (double.IsNaN(v.X) || Math.Abs(v.X) + Math.Abs(v.Y) + Math.Abs(v.Z) < 1e-9) return HuongLenMacDinh(d);
            return v;
        }

        /// <summary>Hướng lên mặc định của tiết diện thanh (Revit, góc xoay 0): hình chiếu trục Z toàn cục lên mặt phẳng vuông góc trục; thanh đứng lấy trục X.</summary>
        public static (double X, double Y, double Z) HuongLenMacDinh((double X, double Y, double Z) truc)
        {
            var d = Chuan(truc);
            if (Math.Abs(d.Z) > 0.999) return (1, 0, 0);
            return Chuan((-d.Z * d.X, -d.Z * d.Y, 1 - d.Z * d.Z));
        }

        /// <summary>Góc (độ) quay hướng lên mặc định thành véc tơ u quanh trục thanh, theo quy tắc bàn tay phải.</summary>
        public static double GocMatCat((double X, double Y, double Z) truc, (double X, double Y, double Z) u)
        {
            var d = Chuan(truc);
            var z0 = HuongLenMacDinh(d);
            double sin = Nhan(d, Cheo(z0, u)), cos = Nhan(z0, u);
            return Math.Atan2(sin, cos) * 180 / Math.PI;
        }

        // ───────────────────────── Móng ─────────────────────────

        private void ThemMong(Mong3D mg)
        {
            double zTren = mg.ZDay + mg.H;
            if (_tc.Mong)
            {
                string ma = $"Mong:{mg.KyHieu}:{S(mg.Bx)}x{S(mg.By)}x{S(mg.H)}";
                if (!_loai.ContainsKey(ma))
                    _loai[ma] = new LoaiRevit
                    {
                        Ma = ma, Nhom = NhomFamily.MongDon, Dang = DangTietDienRevit.ChuNhat,
                        TenLoai = $"NX {mg.KyHieu} {S(mg.Bx)}x{S(mg.By)}x{S(mg.H)}", VatLieu = "NX " + mg.VatLieu,
                        KichThuoc = new Dictionary<string, double> { ["rong"] = mg.Bx, ["dai"] = mg.By, ["day"] = mg.H },
                    };
                // Bx, By của mô hình 3D đã theo phương X, Y (đã xét đế xoay) nên đặt góc 0.
                _k.Mong.Add(new MongRevit { Ma = mg.Ma, Loai = ma, X = R(mg.X), Y = R(mg.Y), ZDay = R(mg.ZDay), ZTren = R(zTren), GocXoay = 0, Muc = Muc(mg, zTren), ViTri = mg.Ten });
                if (mg.SuonB > 0 && mg.SuonH > 0)
                    _k.GhiChu.Add($"Sườn móng băng {mg.KyHieu} ({S(mg.SuonB)}x{S(mg.SuonH)}) chưa dựng riêng trong Revit; đế dựng như móng chữ nhật.");
            }
            if (_tc.CoMong)
            {
                int j = 0;
                foreach (var c in mg.CoMong)
                {
                    j++;
                    var l = LoaiChuNhatBtct(c.Bx, c.By, mg.VatLieu);
                    _k.Cot.Add(new CotRevit
                    {
                        Ma = $"{mg.Ma}/CO/{j}", Loai = l.Ma, Nhom = "KC-CO-MONG", X = R(c.X), Y = R(c.Y), ZChan = R(c.ZDuoi), ZDinh = R(c.ZTren),
                        GocXoay = 0, MucChan = Muc(mg, c.ZDuoi), MucDinh = MucTren(_k.CaoDo, c.ZTren), ViTri = "cổ móng " + mg.Ten,
                    });
                }
            }
        }

        private void ThemCoc(Coc3D c)
        {
            var l = c.Tron ? LoaiTietDien(new TietDienKc { Dang = DangTietDien.Ong, VatLieu = VatLieuKc.Btct, H = c.Canh, B = c.Canh, Tw = c.DayThanh, Ten = "PHC " + c.CoCoc }, true, c.VatLieu)! : LoaiChuNhatBtct(c.Canh, c.Canh, c.VatLieu);
            _k.Cot.Add(new CotRevit
            {
                Ma = c.Ma, Loai = l.Ma, Nhom = "KC-COC", X = R(c.X), Y = R(c.Y), ZChan = R(c.ZMui), ZDinh = R(c.ZDinh), GocXoay = 0,
                MucChan = Muc(c, c.ZMui), MucDinh = MucTren(_k.CaoDo, c.ZDinh), ViTri = c.Ten,
            });
        }

        // ───────────────────────── Tường, cửa ─────────────────────────

        /// <summary>Tường tấm dọc nhà phối hai màu thì dựng mỗi bước cột một tường (mã phần đầu giữ mã IFC, phần sau "/M2", "/M3"…).</summary>
        private List<TuongRevit> ThemTuongMang(Tuong3D w, HashSet<string> cuaDung)
        {
            var mang = MangXenKe(w, cuaDung);
            if (mang.Count == 0) return new() { ThemTuong(w, cuaDung, w.Ma, null) };
            return mang.Select((q, i) => ThemTuong(CatTuong(w, q.A, q.B), cuaDung, i == 0 ? w.Ma : $"{w.Ma}/M{i + 1}", q.Dam)).ToList();
        }

        /// <summary>Phần tường chứa tâm cửa.</summary>
        private static TuongRevit ChonManh(Cua3D c, List<TuongRevit> manh)
        {
            if (manh.Count == 1) return manh[0];
            double Lech(TuongRevit t)
            {
                double L = t.ChieuDai, s = ((c.Tam.X - t.X0) * (t.X1 - t.X0) + (c.Tam.Y - t.Y0) * (t.Y1 - t.Y0)) / L;
                return s < 0 ? -s : s > L ? s - L : 0;
            }
            return manh.OrderBy(Lech).First();
        }

        private TuongRevit ThemTuong(Tuong3D w, HashSet<string> cuaDung, string ma, bool? dam)
        {
            // Lớp tôn 0,45 mm: Revit cần lớp dày tối thiểu; giữ mặt ngoài, tăng dày vào phía trong.
            double day = Math.Max(w.Day, _tc.DayLopToiThieu);
            var pt = w.PhapTuyenTrong.DonVi;
            var lech = pt * ((day - w.Day) / 2);
            var dau = w.Dau + lech; var cuoi = w.Cuoi + lech;
            double L = w.ChieuDai;
            var bien = new List<DiemSZ> { new(0, R(w.ZChan)), new(R(L), R(w.ZChan)) };
            bien.AddRange(w.Dinh.OrderByDescending(d => d.S).Select(d => new DiemSZ(R(d.S), R(d.Z))));
            string vl = string.IsNullOrWhiteSpace(w.VatLieu) ? "Tường" : w.VatLieu;
            string loai = $"NX {vl} {S(w.Day)}", vatLieu = "NX " + vl;
            if (_tc.MatTien)
            {
                // Cùng màu SketchUp: vật liệu hoàn thiện theo bộ phối màu; khác màu thì khác loại tường.
                var (v, hau) = VatLieuTuong(w, dam);
                vatLieu = v;
                if (hau != "") loai += " – " + hau;
            }
            var t = new TuongRevit
            {
                Ma = ma, LoaiTuong = loai, VatLieu = vatLieu, Day = day,
                X0 = R(dau.X), Y0 = R(dau.Y), X1 = R(cuoi.X), Y1 = R(cuoi.Y), ZChan = R(w.ZChan), ZDinhLonNhat = R(w.ZDinhMax),
                Nx = Math.Round(-pt.X, 6), Ny = Math.Round(-pt.Y, 6),
                Bien = bien, ChuNhat = w.Phang, Muc = Muc(w, w.ZChan), Nhom = TenNhom(w.Nhom),
            };
            foreach (var lo in w.Lo)
            {
                bool laCua = !string.IsNullOrEmpty(lo.MaCua);
                // Lỗ của cửa đặt trong chính tường này: family cửa tự cắt tường (thiếu family thì add-in khoét lỗ thay).
                if (laCua && cuaDung.Contains(lo.MaCua)) continue;
                if (!_tc.Cua) continue;
                t.LoMo.Add(new LoMoRevit { Cua = lo.MaCua, S0 = R(lo.S0), S1 = R(lo.S1), Z0 = R(lo.Z0), Z1 = R(lo.Z1) });
            }
            _k.Tuong.Add(t);
            return t;
        }

        public static NhomFamily NhomCua(LoaiCua l) => l switch
        {
            LoaiCua.CuaCuon => NhomFamily.CuaCuon, LoaiCua.CuaTruot => NhomFamily.CuaTruot, LoaiCua.CuaDi1Canh => NhomFamily.CuaDi1Canh,
            LoaiCua.CuaDi2Canh => NhomFamily.CuaDi2Canh, LoaiCua.CuaThoatHiem => NhomFamily.CuaThoatHiem, LoaiCua.CuaSo => NhomFamily.CuaSo,
            _ => NhomFamily.Louver,
        };

        /// <summary>Đỉnh của phần tường tại toạ độ s (nội suy đường biên trên).</summary>
        public static double DinhTai(TuongRevit t, double s)
        {
            var tren = t.Bien.Skip(2).OrderBy(p => p.S).ToList();
            if (tren.Count == 0) return t.ZChan;
            if (s <= tren[0].S) return tren[0].Z;
            for (int i = 0; i + 1 < tren.Count; i++)
                if (s <= tren[i + 1].S)
                {
                    double k = (s - tren[i].S) / Math.Max(1e-9, tren[i + 1].S - tren[i].S);
                    return tren[i].Z + (tren[i + 1].Z - tren[i].Z) * k;
                }
            return tren[tren.Count - 1].Z;
        }

        private void ThemCua(Cua3D c, TuongRevit chu)
        {
            string maLoai = $"Cua:{c.KyHieu}";
            if (!_loai.ContainsKey(maLoai))
                _loai[maLoai] = new LoaiRevit
                {
                    Ma = maLoai, Nhom = NhomCua(c.LoaiCua), Dang = DangTietDienRevit.ChuNhat, TenLoai = $"NX {c.KyHieu} {S(c.Rong)}x{S(c.Cao)}",
                    VatLieu = c.VatLieu, KichThuoc = new Dictionary<string, double> { ["rong"] = c.Rong, ["cao"] = c.Cao },
                };
            // Chiếu tâm cửa lên tim tường Revit (tim có thể đã dời do lớp tối thiểu).
            double L = chu.ChieuDai;
            double s = ((c.Tam.X - chu.X0) * (chu.X1 - chu.X0) + (c.Tam.Y - chu.Y0) * (chu.Y1 - chu.Y0)) / L;
            _k.Cua.Add(new CuaRevit
            {
                Ma = c.Ma, Loai = maLoai, Tuong = chu.Ma, X = R(chu.X0 + (chu.X1 - chu.X0) * s / L), Y = R(chu.Y0 + (chu.Y1 - chu.Y0) * s / L),
                S = R(s), Rong = c.Rong, Cao = c.Cao, ZBau = R(c.ZBau), Tang = c.TangSo, Muc = Muc(c, c.ZBau), ViTri = c.Ten,
            });
        }

        // ───────────────────────── Sàn, mái ─────────────────────────

        private void ThemSan(San3D s)
        {
            _k.San.Add(new SanRevit
            {
                Ma = s.Ma, LoaiSan = (s.Nhom == NhomPhanTu.NenXuong ? (_m3.LaNhaVanPhong ? "NX Nền nhà " : "NX Nền xưởng ") : "NX Sàn BTCT ") + S(s.Day), VatLieu = "NX " + s.VatLieu, Day = s.Day, ZMat = R(s.ZMat),
                Bien = s.Bien.Select(p => new Diem2R(R(p.X), R(p.Y))).ToList(),
                Lo = s.Lo.Select(l => l.Select(p => new Diem2R(R(p.X), R(p.Y))).ToList()).ToList(),
                Muc = Muc(s, s.ZMat), Nhom = TenNhom(s.Nhom),
            });
        }

        private void ThemTran(San3D t)
        {
            _k.Tran.Add(new SanRevit
            {
                Ma = t.Ma, LoaiSan = $"NX Trần {t.ThuocTinh["LoaiTran"]}", VatLieu = "NX " + t.VatLieu, Day = t.Day, ZMat = R(t.ZMat),
                Bien = t.Bien.Select(p => new Diem2R(R(p.X), R(p.Y))).ToList(), Muc = Muc(t, t.ZMat - t.Day), Nhom = TenNhom(t.Nhom),
            });
        }

        private void ThemDen(Den3D d)
        {
            _k.Den.Add(new DenRevit
            {
                Ma = d.Ma, Ten = $"NX {d.KyHieu} {d.ThuocTinh["LoaiDen"]}", KyHieu = d.KyHieu, X = R(d.X), Y = R(d.Y), ZDay = R(d.ZTren - d.Cao), Cao = d.Cao, RongX = d.RongX, RongY = d.RongY, Tron = d.Tron,
                Muc = Muc(d, d.ZTren), Nhom = TenNhom(d.Nhom), Phong = d.ViTri,
            });
        }

        private void ThemMai(MatMai3D m)
        {
            // Mái có họng nóc gió dựng thành nhiều mái chữ nhật (mỗi mái một cạnh định dốc), phần đầu giữ mã của phần tử IFC.
            int i = 0;
            foreach (var q in m.PhanDac())
            {
                double za = m.ZTai(q.Y0), zb = m.ZTai(q.Y1);
                _k.Mai.Add(new MaiRevit
                {
                    Ma = i++ == 0 ? m.Ma : $"{m.Ma}/P{i}", LoaiMai = $"NX Mái {m.VatLieu} {S(m.Day)}", VatLieu = VatLieuMai(), Day = m.Day, Nhom = TenNhom(m.Nhom),
                    X0 = R(q.X0), X1 = R(q.X1), Y0 = R(q.Y0), Y1 = R(q.Y1), ThapOY0 = m.Z0 <= m.Z1, DoDoc = Math.Round(m.DoDoc / 100, 6),
                    ZMatThap = R(Math.Min(za, zb)), ZMatCao = R(Math.Max(za, zb)), Muc = Muc(m, Math.Min(za, zb) - m.Day),
                });
            }
        }

        private void GhiChuChung()
        {
            foreach (var g in _m3.ChuaXuat)
            {
                // Cầu thang Revit dựng riêng từ mô hình kiến trúc (IFC chỉ có lỗ sàn).
                if (_k.CauThang.Count > 0 && g.StartsWith("Cầu thang", StringComparison.Ordinal)) continue;
                _k.GhiChu.Add("Chưa dựng (như IFC): " + g);
            }
            if (_k.Thanh.Any(t => t.LoaiCuoi != null)) _k.GhiChu.Add("Đoạn nách khung vát dựng bằng tiết diện đầu lớn, mặt trên phẳng với kèo (Revit không có family vát mặc định); tiết diện hai đầu ghi trong Comments.");
            int tcxg = _m3.TheoNhom(NhomPhanTu.ThanhChongXaGo).Count();
            if (!_tc.ThanhChongXaGo && tcxg > 0) _k.GhiChu.Add($"Thanh chống xà gồ ({tcxg} thanh) không dựng theo tuỳ chọn mặc định.");
            if (_k.Tuong.Any(t => t.Day <= _tc.DayLopToiThieu + 1e-9)) _k.GhiChu.Add($"Tôn bao che thể hiện bằng lớp dày {S(_tc.DayLopToiThieu)} mm (Revit cần chiều dày lớp tối thiểu), mặt ngoài giữ đúng vị trí.");
            _k.GhiChu.Add("Chiều mở cửa và mặt ngoài cửa cần soát lại trong Revit (Flip) theo mặt bằng kiến trúc.");
            _k.GhiChu = _k.GhiChu.Distinct().ToList();
        }
    }
}
