using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core;

namespace NhaXuong.Ifc
{
    public sealed class TuyChonIfc
    {
        public string TacGia { get; set; } = "";
        public string ToChuc { get; set; } = TenPhanMem.Ten;
        /// <summary>Thời điểm ghi vào tệp (mặc định: bây giờ). Cố định để tệp xuất lại giống hệt.</summary>
        public DateTime? ThoiGian { get; set; }
        public bool GhiKhoiLuong { get; set; } = true;
        public string PhienBan { get; set; } = "0.9";
    }

    /// <summary>Kết quả ghi IFC: nội dung tệp, GlobalId và lớp IFC của từng phần tử (theo Ma).</summary>
    public sealed class KetQuaIfc
    {
        public string NoiDung { get; set; } = "";
        public Dictionary<string, string> GlobalId { get; } = new();
        public Dictionary<string, string> Lop { get; } = new();
        public Dictionary<string, int> DemLop { get; } = new();
        public Dictionary<string, string> GlobalIdCaoDo { get; } = new();
        public int SoThucThe { get; set; }
        public int SoLo { get; set; }
    }

    /// <summary>Ghi mô hình 3D trung lập ra IFC4 (ISO 16739-1:2018), đơn vị mm, khung nhìn tham chiếu.
    /// Lớp: IfcGrid (lưới trục), IfcBuildingStorey (cao độ), IfcColumn, IfcBeam (kèo, dầm, dầm cầu trục, giằng móng),
    /// IfcMember (xà gồ, giằng, thanh chống), IfcWall, IfcSlab (nền, sàn, mặt mái trong IfcRoof), IfcFooting, IfcPile,
    /// IfcOpeningElement + IfcDoor / IfcWindow. Hình học: khối quét theo tiết diện tham số (IfcIShapeProfileDef…),
    /// nách khung bằng khối đa diện IfcFacetedBrep; vật liệu, Pset_*Common, Pset NhaXuong_ThongTin, khối lượng cơ bản.</summary>
    public static class GhiIfc
    {
        public static string LopIfc(NhomPhanTu n) => n switch
        {
            NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong or NhomPhanTu.CotDocXe => "IfcColumn",
            NhomPhanTu.Keo or NhomPhanTu.DamCauTruc or NhomPhanTu.DamVanPhong or NhomPhanTu.GiangMong or NhomPhanTu.DamSanXuong or NhomPhanTu.DamDocXe => "IfcBeam",
            NhomPhanTu.XaGoMai or NhomPhanTu.XaGoTuong or NhomPhanTu.ThanhChongXaGo or NhomPhanTu.GiangMai or NhomPhanTu.GiangCot or NhomPhanTu.ThanhChong or NhomPhanTu.ChanCuoiRay or NhomPhanTu.KhungNocGio or NhomPhanTu.XaGoNocGio => "IfcMember",
            NhomPhanTu.TuongXay or NhomPhanTu.TuongTam or NhomPhanTu.VachNgan or NhomPhanTu.TonNocGio => "IfcWall",
            NhomPhanTu.NenXuong or NhomPhanTu.SanVanPhong or NhomPhanTu.MaiTon or NhomPhanTu.SanXuong or NhomPhanTu.BanDocXe => "IfcSlab",
            NhomPhanTu.Mong => "IfcFooting",
            NhomPhanTu.Coc => "IfcPile",
            NhomPhanTu.CuaDi => "IfcDoor",
            NhomPhanTu.CuaSo => "IfcWindow",
            NhomPhanTu.Tran => "IfcCovering",
            NhomPhanTu.Den => "IfcLightFixture",
            _ => "IfcBuildingElementProxy",
        };

        public static string KieuIfc(PhanTu3D p) => p switch
        {
            Thanh3D t => t.Nhom switch
            {
                NhomPhanTu.XaGoMai or NhomPhanTu.XaGoNocGio => "PURLIN",
                NhomPhanTu.GiangMai or NhomPhanTu.GiangCot => "BRACE",
                NhomPhanTu.ThanhChong => "STRUT",
                NhomPhanTu.XaGoTuong or NhomPhanTu.ThanhChongXaGo or NhomPhanTu.ChanCuoiRay or NhomPhanTu.KhungNocGio => "MEMBER",
                NhomPhanTu.Cot or NhomPhanTu.CotHoi or NhomPhanTu.CotVanPhong or NhomPhanTu.CotDocXe => "COLUMN",
                NhomPhanTu.BanDocXe => "FLOOR",
                _ => "BEAM",
            },
            Tuong3D w => w.Nhom switch { NhomPhanTu.VachNgan => "PARTITIONING", NhomPhanTu.TuongTam or NhomPhanTu.TonNocGio => "ELEMENTEDWALL", _ => "SOLIDWALL" },
            San3D s => s.Nhom switch { NhomPhanTu.NenXuong => "BASESLAB", NhomPhanTu.Tran => "CEILING", _ => "FLOOR" },
            Den3D => "DIRECTIONSOURCE",
            MatMai3D => "ROOF",
            Mong3D m => m.Loai switch { LoaiMongDinhVi.Coc => "PILE_CAP", LoaiMongDinhVi.Bang => "STRIP_FOOTING", _ => "PAD_FOOTING" },
            Coc3D => "DRIVEN",
            Cua3D c => c.LaCuaDi ? (c.LoaiCua is LoaiCua.CuaCuon or LoaiCua.CuaTruot ? "GATE" : "DOOR") : "WINDOW",
            _ => "NOTDEFINED",
        };

        public static KetQuaIfc Ghi(MoHinh3D m, string tenTep, TuyChonIfc? tc = null) => new Phien(m, tc ?? new TuyChonIfc()).Ghi(tenTep);

        private sealed class Phien
        {
            private readonly MoHinh3D _m;
            private readonly TuyChonIfc _tc;
            private readonly BoGhiStep _w = new();
            private readonly KetQuaIfc _kq = new();
            private readonly Dictionary<string, R> _diem = new();
            private readonly Dictionary<string, R> _huong = new();
            private readonly Dictionary<string, R> _profile = new();
            private readonly Dictionary<string, R> _kieuMau = new();
            private readonly Dictionary<string, List<R>> _vatLieu = new();
            private readonly Dictionary<string, List<R>> _chua = new();
            private readonly Dictionary<string, (R Tang, R Dat, double Z)> _tang = new();
            private R _oh, _body, _axis, _foot;
            private int _demRel;

            public Phien(MoHinh3D m, TuyChonIfc tc) { _m = m; _tc = tc; }

            private string Gid(string khoa) => BoGhiStep.GlobalId($"NhaXuong|{_m.TenCongTrinh}|{_m.MaHoSo}|{khoa}");
            private string GidRel() => Gid("REL|" + (++_demRel).ToString(CultureInfo.InvariantCulture));

            private static string K(double v) => Math.Round(v, 6).ToString("R", CultureInfo.InvariantCulture);
            private R Diem(double x, double y, double z)
            {
                string k = K(x) + "," + K(y) + "," + K(z);
                if (!_diem.TryGetValue(k, out var r)) _diem[k] = r = _w.Them("IFCCARTESIANPOINT", new[] { x, y, z });
                return r;
            }
            private R Diem(double x, double y)
            {
                string k = K(x) + "," + K(y);
                if (!_diem.TryGetValue(k, out var r)) _diem[k] = r = _w.Them("IFCCARTESIANPOINT", new[] { x, y });
                return r;
            }
            private R Diem(Diem3 p) => Diem(p.X, p.Y, p.Z);
            private R Huong(Diem3 d)
            {
                d = d.DonVi;
                double x = Math.Round(d.X, 12), y = Math.Round(d.Y, 12), z = Math.Round(d.Z, 12);
                string k = K(x) + "," + K(y) + "," + K(z);
                if (!_huong.TryGetValue(k, out var r)) _huong[k] = r = _w.Them("IFCDIRECTION", new[] { x, y, z });
                return r;
            }
            private R Truc3(Diem3 goc, Diem3? z = null, Diem3? x = null)
            {
                bool macDinh = (z == null || (z.Value - Diem3.TrucZ).DoDai < 1e-12) && (x == null || (x.Value - Diem3.TrucX).DoDai < 1e-12);
                return macDinh ? _w.Them("IFCAXIS2PLACEMENT3D", Diem(goc), null, null)
                               : _w.Them("IFCAXIS2PLACEMENT3D", Diem(goc), Huong(z ?? Diem3.TrucZ), Huong(x ?? Diem3.TrucX));
            }
            private R Dat(R? cha, R truc) => _w.Them("IFCLOCALPLACEMENT", cha.HasValue ? cha.Value : (object?)null, truc);

            private Tho Nhan(string s) => BoGhiStep.CoKieu("IFCLABEL", s);
            private Tho Text(string s) => BoGhiStep.CoKieu("IFCTEXT", s);
            private Tho MaDinhDanh(string s) => BoGhiStep.CoKieu("IFCIDENTIFIER", s);
            private Tho Bool(bool b) => BoGhiStep.CoKieu("IFCBOOLEAN", b);

            // ───────────────────────── khung tệp ─────────────────────────

            public KetQuaIfc Ghi(string tenTep)
            {
                var tg = _tc.ThoiGian ?? DateTime.Now;
                long unix = (long)(tg.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
                var nguoi = _w.Them("IFCPERSON", "NhaXuong", string.IsNullOrWhiteSpace(_tc.TacGia) ? null : _tc.TacGia, null, null, null, null, null, null);
                var tochuc = _w.Them("IFCORGANIZATION", null, _tc.ToChuc, null, null, null);
                var pao = _w.Them("IFCPERSONANDORGANIZATION", nguoi, tochuc, null);
                var dev = _w.Them("IFCORGANIZATION", null, TenPhanMem.Ten, "Phần mềm thiết kế nhà xưởng công nghiệp", null, null);
                var app = _w.Them("IFCAPPLICATION", dev, _tc.PhienBan, TenPhanMem.Ten + " (xuất IFC4)", "NhaXuong");
                _oh = _w.Them("IFCOWNERHISTORY", pao, app, null, new E("ADDED"), unix, pao, app, unix);

                var dv = new List<R>
                {
                    _w.Them("IFCSIUNIT", Tho.Sao, new E("LENGTHUNIT"), new E("MILLI"), new E("METRE")),
                    _w.Them("IFCSIUNIT", Tho.Sao, new E("AREAUNIT"), null, new E("SQUARE_METRE")),
                    _w.Them("IFCSIUNIT", Tho.Sao, new E("VOLUMEUNIT"), null, new E("CUBIC_METRE")),
                    _w.Them("IFCSIUNIT", Tho.Sao, new E("PLANEANGLEUNIT"), null, new E("RADIAN")),
                    _w.Them("IFCSIUNIT", Tho.Sao, new E("MASSUNIT"), new E("KILO"), new E("GRAM")),
                };
                var units = _w.Them("IFCUNITASSIGNMENT", dv);
                var wcs = Truc3(new Diem3(0, 0, 0));
                var ctx = _w.Them("IFCGEOMETRICREPRESENTATIONCONTEXT", null, "Model", 3, 0.01, wcs, null);
                _body = _w.Them("IFCGEOMETRICREPRESENTATIONSUBCONTEXT", "Body", "Model", Tho.Sao, Tho.Sao, Tho.Sao, Tho.Sao, ctx, null, new E("MODEL_VIEW"), null);
                _axis = _w.Them("IFCGEOMETRICREPRESENTATIONSUBCONTEXT", "Axis", "Model", Tho.Sao, Tho.Sao, Tho.Sao, Tho.Sao, ctx, null, new E("GRAPH_VIEW"), null);
                _foot = _w.Them("IFCGEOMETRICREPRESENTATIONSUBCONTEXT", "FootPrint", "Model", Tho.Sao, Tho.Sao, Tho.Sao, Tho.Sao, ctx, null, new E("MODEL_VIEW"), null);

                string moTa = _m.NguonTietDien + " KỸ SƯ CÓ CHỨNG CHỈ HÀNH NGHỀ KIỂM TRA VÀ KÝ.";
                var project = _w.Them("IFCPROJECT", Gid("PROJECT"), _oh, _m.TenCongTrinh, moTa, null, _m.HangMuc, string.IsNullOrWhiteSpace(_m.MaHoSo) ? null : _m.MaHoSo, new[] { ctx }, units);
                var datSite = Dat(null, Truc3(new Diem3(0, 0, 0)));
                var site = _w.Them("IFCSITE", Gid("SITE"), _oh, string.IsNullOrWhiteSpace(_m.DiaDiem) ? "Khu đất" : _m.DiaDiem, null, null, datSite, null, null, new E("ELEMENT"), null, null, _m.CotNen * 1000, null, null);
                var datNha = Dat(datSite, Truc3(new Diem3(0, 0, 0)));
                var nha = _w.Them("IFCBUILDING", Gid("BUILDING"), _oh, string.IsNullOrWhiteSpace(_m.HangMuc) ? (_m.LaNhaVanPhong ? "NHÀ VĂN PHÒNG" : "NHÀ XƯỞNG") : _m.HangMuc, "Gốc toạ độ: giao trục 1-A, ±0.000 = nền " + (_m.LaNhaVanPhong ? "nhà" : "xưởng"), null, datNha, null, _m.TenCongTrinh, new E("ELEMENT"), _m.CotNen * 1000, null, null);
                _w.Them("IFCRELAGGREGATES", Gid("AGG|PROJECT"), _oh, null, null, project, new[] { site });
                _w.Them("IFCRELAGGREGATES", Gid("AGG|SITE"), _oh, null, null, site, new[] { nha });
                var dsTang = new List<R>();
                foreach (var c in _m.CaoDo)
                {
                    var dat = Dat(datNha, Truc3(new Diem3(0, 0, c.Z)));
                    var gid = Gid("STOREY|" + c.Ma);
                    var t = _w.Them("IFCBUILDINGSTOREY", gid, _oh, c.Ten, null, null, dat, null, c.Ma, new E("ELEMENT"), c.Z);
                    _tang[c.Ma] = (t, dat, c.Z);
                    _kq.GlobalIdCaoDo[c.Ma] = gid;
                    dsTang.Add(t);
                }
                _w.Them("IFCRELAGGREGATES", Gid("AGG|BUILDING"), _oh, null, null, nha, dsTang);

                LuoiTruc();
                var mai = new List<R>();
                foreach (var p in _m.PhanTu)
                {
                    switch (p)
                    {
                        case Thanh3D t: ThanhKc(t); break;
                        case Tuong3D w: Tuong(w); break;
                        case San3D s: San(s); break;
                        case MatMai3D mm: mai.Add(MatMai(mm)); break;
                        case Mong3D mg: Mong(mg); break;
                        case Coc3D c: Coc(c); break;
                        case Den3D d: Den(d); break;
                    }
                }
                foreach (var c in _m.Loai<Cua3D>()) Cua(c);
                if (mai.Count > 0)
                {
                    var (tm, dm, _) = TangCua(DungMoHinh3D.Mai);
                    var roof = _w.Them("IFCROOF", Gid("ROOF"), _oh, "Mái", "Mái tôn", null, Dat(dm, Truc3(new Diem3(0, 0, 0))), null, "MAI",
                        new E(_m.TheoNhom(NhomPhanTu.MaiTon).Count() switch { 1 => "SHED_ROOF", 2 => "GABLE_ROOF", _ => "FREEFORM" }));
                    Chua(DungMoHinh3D.Mai, roof);
                    _w.Them("IFCRELAGGREGATES", Gid("AGG|ROOF"), _oh, null, null, roof, mai);
                    Dem("IfcRoof");
                }

                foreach (var kv in _chua)
                    _w.Them("IFCRELCONTAINEDINSPATIALSTRUCTURE", Gid("CONTAIN|" + kv.Key), _oh, null, null, kv.Value, _tang[kv.Key].Tang);
                int iv = 0;
                foreach (var kv in _vatLieu)
                {
                    var vl = _w.Them("IFCMATERIAL", kv.Key, null, NhomVatLieu(kv.Key));
                    _w.Them("IFCRELASSOCIATESMATERIAL", Gid("MAT|" + (++iv)), _oh, null, null, kv.Value, vl);
                }
                _kq.SoThucThe = _w.SoThucThe;
                _kq.NoiDung = _w.TaoTep(tenTep, tg.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), _tc.TacGia, _tc.ToChuc,
                    TenPhanMem.Ten + " " + _tc.PhienBan, "ViewDefinition [ReferenceView_V1.2]");
                return _kq;
            }

            private static string NhomVatLieu(string ten)
            {
                string t = ten.ToLowerInvariant();
                if (t.StartsWith("thép") || t.StartsWith("tôn") || t.Contains("thép")) return "steel";
                if (t.StartsWith("bê tông")) return "concrete";
                if (t.Contains("gạch")) return "brick";
                if (t.Contains("kính")) return "glass";
                if (t.Contains("nhôm")) return "aluminium";
                return "";
            }

            private (R Tang, R Dat, double Z) TangCua(string ma) => _tang.TryGetValue(ma, out var t) ? t : _tang[DungMoHinh3D.Tang1];
            private void Chua(string tang, R e)
            {
                if (!_tang.ContainsKey(tang)) tang = DungMoHinh3D.Tang1;
                if (!_chua.TryGetValue(tang, out var ds)) _chua[tang] = ds = new List<R>();
                ds.Add(e);
            }
            private void Dem(string lop) => _kq.DemLop[lop] = _kq.DemLop.TryGetValue(lop, out var n) ? n + 1 : 1;

            // ───────────────────────── lưới trục ─────────────────────────

            private void LuoiTruc()
            {
                if (_m.Truc.Count == 0) return;
                var u = new List<R>(); var v = new List<R>(); var cong = new List<R>();
                foreach (var t in _m.Truc)
                {
                    var a = t.DiemDau; var b = t.DiemCuoi;
                    var pl = _w.Them("IFCPOLYLINE", new[] { Diem(a.X, a.Y), Diem(b.X, b.Y) });
                    var ax = _w.Them("IFCGRIDAXIS", t.Ten, pl, true);
                    (t.Ngang ? u : v).Add(ax);
                    cong.Add(pl);
                }
                var (_, dat, _) = TangCua(DungMoHinh3D.Tang1);
                var tap = _w.Them("IFCGEOMETRICCURVESET", cong);
                var rep = _w.Them("IFCSHAPEREPRESENTATION", _foot, "FootPrint", "GeometricCurveSet", new[] { tap });
                var hinh = _w.Them("IFCPRODUCTDEFINITIONSHAPE", null, null, new[] { rep });
                var grid = _w.Them("IFCGRID", Gid("GRID"), _oh, "Lưới trục", $"{u.Count} trục ngang (1, 2…), {v.Count} trục dọc (A, B…)", null,
                    Dat(dat, Truc3(new Diem3(0, 0, 0))), hinh, u, v, null, new E("RECTANGULAR"));
                Chua(DungMoHinh3D.Tang1, grid);
                Dem("IfcGrid");
            }

            // ───────────────────────── tiết diện ─────────────────────────

            /// <summary>Profile IFC theo tiết diện; lech: dời trọng tâm ngược chiều y profile (nách khung).</summary>
            private R Profile(TietDienKc t, double lech = 0)
            {
                string k = $"{t.Dang}|{t.Ten}|{K(t.H)}|{K(t.B)}|{K(t.Tw)}|{K(t.Tf)}|{K(lech)}";
                if (_profile.TryGetValue(k, out var r)) return r;
                object? pos = Math.Abs(lech) > 1e-6 ? _w.Them("IFCAXIS2PLACEMENT2D", Diem(0, -lech), null) : null;
                string ten = t.Ten;
                double h = t.H, b = t.B, tw = t.Tw, tf = t.Tf;
                switch (t.Dang)
                {
                    case DangTietDien.I when h > 2 * tf && b > tw && tw > 0 && tf > 0:
                        r = _w.Them("IFCISHAPEPROFILEDEF", new E("AREA"), ten, pos, b, h, tw, tf, t.BanKinhLuon > 0 ? t.BanKinhLuon : (object?)null, null, null); break;
                    case DangTietDien.C when tw > 0 && b > 2 * tw && h > 2 * tw && tf < h / 2:
                        r = _w.Them("IFCCSHAPEPROFILEDEF", new E("AREA"), ten, pos, h, b, tw, tf > 0 ? tf : (object?)null, null); break;
                    case DangTietDien.Z when tw > 0 && b > tw && h > 2 * tw:
                        r = _w.Them("IFCZSHAPEPROFILEDEF", new E("AREA"), ten, pos, h, b, tw, tw, null, null); break;
                    case DangTietDien.L when tw > 0 && tw < Math.Min(h, b):
                        r = _w.Them("IFCLSHAPEPROFILEDEF", new E("AREA"), ten, pos, h, b, tw, null, null, null); break;
                    case DangTietDien.Tron when h > 0:
                        r = _w.Them("IFCCIRCLEPROFILEDEF", new E("AREA"), ten, pos, h / 2); break;
                    case DangTietDien.Ong when h > 0 && tw > 0 && tw < h / 2:
                        r = _w.Them("IFCCIRCLEHOLLOWPROFILEDEF", new E("AREA"), ten, pos, h / 2, tw); break;
                    default:
                        r = _w.Them("IFCRECTANGLEPROFILEDEF", new E("AREA"), ten, pos, Math.Max(b, 1), Math.Max(h, 1)); break;
                }
                _profile[k] = r;
                return r;
            }

            /// <summary>Bề rộng hộp bao profile theo trục x (Z: 2b − t).</summary>
            public static double RongBao(TietDienKc t) => t.Dang switch
            {
                DangTietDien.Z => 2 * t.B - t.Tw,
                DangTietDien.Tron or DangTietDien.Ong => t.H,
                _ => Math.Max(t.B, 1),
            };

            // ───────────────────────── màu ─────────────────────────

            private R KieuMau(string ten, double r, double g, double b, double trongSuot = 0)
            {
                if (_kieuMau.TryGetValue(ten, out var s)) return s;
                var mau = _w.Them("IFCCOLOURRGB", ten, r, g, b);
                var shading = _w.Them("IFCSURFACESTYLESHADING", mau, trongSuot);
                s = _w.Them("IFCSURFACESTYLE", ten, new E("BOTH"), new[] { shading });
                _kieuMau[ten] = s;
                return s;
            }

            private R MauCua(PhanTu3D p) => p.Nhom switch
            {
                NhomPhanTu.TuongXay or NhomPhanTu.VachNgan => KieuMau("Tường xây", 0.80, 0.55, 0.45),
                NhomPhanTu.TuongTam => KieuMau("Tấm bao che", 0.85, 0.88, 0.90),
                NhomPhanTu.MaiTon or NhomPhanTu.TonNocGio => KieuMau("Mái tôn", 0.55, 0.70, 0.85, 0.3),
                NhomPhanTu.NenXuong or NhomPhanTu.SanVanPhong or NhomPhanTu.SanXuong or NhomPhanTu.BanDocXe or NhomPhanTu.DamDocXe or NhomPhanTu.CotDocXe or NhomPhanTu.Mong or NhomPhanTu.Coc or NhomPhanTu.GiangMong => KieuMau("Bê tông", 0.70, 0.70, 0.68),
                NhomPhanTu.Tran => KieuMau("Trần", 0.95, 0.95, 0.93),
                NhomPhanTu.Den => KieuMau("Đèn", 1.0, 0.95, 0.70),
                NhomPhanTu.CuaDi => KieuMau("Cửa đi", 0.55, 0.40, 0.25),
                NhomPhanTu.CuaSo => KieuMau("Cửa sổ", 0.60, 0.80, 0.90, 0.5),
                _ => p.VatLieu.StartsWith("Bê tông") ? KieuMau("Bê tông", 0.70, 0.70, 0.68) :
                     p.Nhom is NhomPhanTu.XaGoMai or NhomPhanTu.XaGoTuong or NhomPhanTu.ThanhChongXaGo or NhomPhanTu.XaGoNocGio ? KieuMau("Thép mạ", 0.75, 0.78, 0.80) :
                     p.Nhom is NhomPhanTu.GiangMai or NhomPhanTu.GiangCot or NhomPhanTu.ThanhChong ? KieuMau("Thép giằng", 0.85, 0.55, 0.20) :
                     KieuMau("Thép kết cấu", 0.25, 0.40, 0.65),
            };

            private R HinhDang(PhanTu3D p, IList<R> khoi, string loai, R? truc = null)
            {
                var s = MauCua(p);
                foreach (var k in khoi) _w.Them("IFCSTYLEDITEM", k, new[] { s }, null);
                var reps = new List<R> { _w.Them("IFCSHAPEREPRESENTATION", _body, "Body", loai, khoi) };
                if (truc.HasValue) reps.Add(_w.Them("IFCSHAPEREPRESENTATION", _axis, "Axis", "Curve3D", new[] { truc.Value }));
                return _w.Them("IFCPRODUCTDEFINITIONSHAPE", null, null, reps);
            }

            private R Ep(R profile, R viTri, Diem3 huong, double sau) => _w.Them("IFCEXTRUDEDAREASOLID", profile, viTri, Huong(huong), sau);

            private R ProfileDaGiac(IList<Diem2> diem, IList<IList<Diem2>>? lo = null)
            {
                R Vong(IList<Diem2> d)
                {
                    var ds = d.ToList();
                    double a = 0;
                    for (int i = 0; i < ds.Count; i++) { var p = ds[i]; var q = ds[(i + 1) % ds.Count]; a += p.X * q.Y - q.X * p.Y; }
                    if (a < 0) ds.Reverse();
                    var pts = ds.Select(p => Diem(p.X, p.Y)).ToList();
                    pts.Add(pts[0]);
                    return _w.Them("IFCPOLYLINE", pts);
                }
                if (lo == null || lo.Count == 0) return _w.Them("IFCARBITRARYCLOSEDPROFILEDEF", new E("AREA"), null, Vong(diem));
                return _w.Them("IFCARBITRARYPROFILEDEFWITHVOIDS", new E("AREA"), null, Vong(diem), lo.Select(Vong).ToList());
            }

            private R ProfileOng(double r, double t) =>
                _w.Them("IFCCIRCLEHOLLOWPROFILEDEF", new E("AREA"), null, _w.Them("IFCAXIS2PLACEMENT2D", Diem(0, 0), null), r, t);

            private R ProfileChuNhat(double rong, double cao, double cx, double cy) =>
                _w.Them("IFCRECTANGLEPROFILEDEF", new E("AREA"), null, _w.Them("IFCAXIS2PLACEMENT2D", Diem(cx, cy), null), rong, cao);

            // ───────────────────────── phần tử ─────────────────────────

            private R PhanTu(PhanTu3D p, R dat, R? hinh, params object?[] sauTag)
            {
                string lop = LopIfc(p.Nhom);
                string gid = Gid("EL|" + p.Ma);
                var args = new List<object?> { gid, _oh, p.Ten, string.IsNullOrWhiteSpace(p.ViTri) ? null : p.ViTri, string.IsNullOrWhiteSpace(p.KyHieu) ? null : p.KyHieu, dat, hinh, p.Ma };
                args.AddRange(sauTag);
                var e = _w.Them(lop.ToUpperInvariant(), args.ToArray());
                _kq.GlobalId[p.Ma] = gid;
                _kq.Lop[p.Ma] = lop;
                Dem(lop);
                Chua(p.Tang, e);
                if (!string.IsNullOrWhiteSpace(p.VatLieu))
                {
                    if (!_vatLieu.TryGetValue(p.VatLieu, out var ds)) _vatLieu[p.VatLieu] = ds = new List<R>();
                    ds.Add(e);
                }
                return e;
            }

            private void Pset(R e, string ma, string ten, List<(string Ten, Tho GiaTri)> ts)
            {
                if (ts.Count == 0) return;
                var props = ts.Select(t => _w.Them("IFCPROPERTYSINGLEVALUE", t.Ten, null, t.GiaTri, null)).ToList();
                var ps = _w.Them("IFCPROPERTYSET", Gid($"PSET|{ten}|{ma}"), _oh, ten, null, props);
                _w.Them("IFCRELDEFINESBYPROPERTIES", Gid($"RDP|{ten}|{ma}"), _oh, null, null, new[] { e }, ps);
            }

            private void ThuocTinh(R e, PhanTu3D p, string? tietDien, string? nguon)
            {
                string lop = LopIfc(p.Nhom);
                string? psChung = lop switch
                {
                    "IfcColumn" => "Pset_ColumnCommon", "IfcBeam" => "Pset_BeamCommon", "IfcMember" => "Pset_MemberCommon", "IfcWall" => "Pset_WallCommon",
                    "IfcSlab" => "Pset_SlabCommon", "IfcFooting" => "Pset_FootingCommon", "IfcPile" => "Pset_PileCommon", "IfcDoor" => "Pset_DoorCommon",
                    "IfcWindow" => "Pset_WindowCommon", "IfcCovering" => "Pset_CoveringCommon", _ => null,
                };
                if (psChung != null)
                {
                    var ts = new List<(string, Tho)> { ("Reference", MaDinhDanh(tietDien ?? p.KyHieu)) };
                    if (lop is not ("IfcDoor" or "IfcWindow" or "IfcCovering")) ts.Add(("LoadBearing", Bool(p.ChiuLuc)));
                    if (lop is "IfcColumn" or "IfcBeam" or "IfcMember" or "IfcWall" or "IfcSlab" or "IfcDoor" or "IfcWindow" or "IfcCovering") ts.Add(("IsExternal", Bool(p.BenNgoai)));
                    Pset(e, p.Ma, psChung, ts);
                }
                var nx = new List<(string, Tho)> { ("Ma", MaDinhDanh(p.Ma)), ("KyHieu", Nhan(p.KyHieu)), ("Nhom", Nhan(p.Nhom.ToString())) };
                if (!string.IsNullOrWhiteSpace(p.ViTri)) nx.Add(("ViTri", Nhan(p.ViTri)));
                if (!string.IsNullOrWhiteSpace(p.VatLieu)) nx.Add(("VatLieu", Nhan(p.VatLieu)));
                if (!string.IsNullOrWhiteSpace(tietDien)) nx.Add(("TietDien", Nhan(tietDien!)));
                if (!string.IsNullOrWhiteSpace(nguon)) nx.Add(("NguonTietDien", Text(nguon!)));
                foreach (var kv in p.ThuocTinh) nx.Add((kv.Key, Text(kv.Value)));
                Pset(e, p.Ma, "NhaXuong_ThongTin", nx);
            }

            private void KhoiLuong(R e, PhanTu3D p, double? dai = null, double? theTich = null, double? kg = null, double? cao = null, double? rong = null)
            {
                if (!_tc.GhiKhoiLuong) return;
                var q = new List<R>();
                if (dai is double d) q.Add(_w.Them("IFCQUANTITYLENGTH", "Length", null, null, d, null));
                if (rong is double w) q.Add(_w.Them("IFCQUANTITYLENGTH", "Width", null, null, w, null));
                if (cao is double h) q.Add(_w.Them("IFCQUANTITYLENGTH", "Height", null, null, h, null));
                if (theTich is double v) q.Add(_w.Them("IFCQUANTITYVOLUME", "NetVolume", null, null, Math.Round(v, 6), null));
                if (kg is double m) q.Add(_w.Them("IFCQUANTITYWEIGHT", "NetWeight", null, null, Math.Round(m, 3), null));
                if (q.Count == 0) return;
                var eq = _w.Them("IFCELEMENTQUANTITY", Gid("QTO|" + p.Ma), _oh, "BaseQuantities", null, "NhaXuong", q);
                _w.Them("IFCRELDEFINESBYPROPERTIES", Gid("RDQ|" + p.Ma), _oh, null, null, new[] { e }, eq);
            }

            /// <summary>Hệ trục cục bộ của thanh: z theo trục thanh, y theo HuongCao (chiều cao tiết diện), x = y × z.</summary>
            public static (Diem3 Z, Diem3 X, Diem3 Y) HeTrucThanh(Thanh3D t)
            {
                var d = t.Huong;
                var u = t.HuongCao - d * t.HuongCao.Nhan(d);
                if (u.DoDai < 1e-6) u = DungMoHinh3D.LenVuongGoc(d);
                u = u.DonVi;
                return (d, u.Cheo(d).DonVi, u);
            }

            private void ThanhKc(Thanh3D t)
            {
                var (_, dat0, z0) = TangCua(t.Tang);
                var (zt, xt, _) = HeTrucThanh(t);
                double L = t.ChieuDai;
                if (L < 1) return;
                var dat = Dat(dat0, Truc3(t.Dau - new Diem3(0, 0, z0), zt, xt));
                var viTri = Truc3(new Diem3(0, 0, 0));
                var p0 = Profile(t.TdDau, t.LechDau);
                R khoi; string loai = "SweptSolid";
                var vienDau = t.Vat && t.TdDau.Dang == t.TdCuoi.Dang ? Vien(t.TdDau, t.LechDau) : null;
                var vienCuoi = vienDau != null ? Vien(t.TdCuoi, t.LechCuoi) : null;
                if (vienDau != null && vienCuoi != null && vienDau.Count == vienCuoi.Count)
                {
                    // Thanh vát (nách khung): khối đa diện đúng hình (mặt bên là hình thang phẳng vì cạnh tương ứng song song) –
                    // Revit, Tekla, mọi viewer đọc được, không phụ thuộc IfcExtrudedAreaSolidTapered.
                    khoi = KhoiVat(vienDau, vienCuoi, L);
                    loai = "Brep";
                }
                else khoi = Ep(p0, viTri, Diem3.TrucZ, L);
                var truc = _w.Them("IFCPOLYLINE", new[] { Diem(0, 0, 0), Diem(0, 0, L) });
                var hinh = HinhDang(t, new[] { khoi }, loai, truc);
                var e = PhanTu(t, dat, hinh, new E(KieuIfc(t)));
                string td = t.Vat ? $"{t.TdDau.Ten} → {t.TdCuoi.Ten}" : t.TdDau.Ten;
                ThuocTinh(e, t, td, t.TdDau.NguonGoc);
                KhoiLuong(e, t, dai: Math.Round(L, 1), theTich: t.TheTich, kg: t.TdDau.VatLieu == VatLieuKc.Thep ? t.KhoiLuong : null);
            }

            /// <summary>Đường bao tiết diện (ngược chiều kim đồng hồ, toạ độ profile, đã dời lech) cho khối vát; null nếu dạng chưa hỗ trợ.</summary>
            private static List<Diem2>? Vien(TietDienKc t, double lech)
            {
                double b = t.B / 2, h = t.H / 2, w = t.Tw / 2, f = t.Tf;
                List<Diem2> d;
                if (t.Dang == DangTietDien.I && t.Tw > 0 && t.Tf > 0)
                    d = new List<Diem2> { new(-b, -h), new(b, -h), new(b, -h + f), new(w, -h + f), new(w, h - f), new(b, h - f), new(b, h), new(-b, h), new(-b, h - f), new(-w, h - f), new(-w, -h + f), new(-b, -h + f) };
                else if (t.Dang == DangTietDien.ChuNhat) d = new List<Diem2> { new(-b, -h), new(b, -h), new(b, h), new(-b, h) };
                else return null;
                return d.Select(p => new Diem2(p.X, p.Y - lech)).ToList();
            }

            private R KhoiVat(List<Diem2> dau, List<Diem2> cuoi, double L)
            {
                R Mat(IEnumerable<Diem3> pts) => _w.Them("IFCFACE", new[] { _w.Them("IFCFACEOUTERBOUND", _w.Them("IFCPOLYLOOP", pts.Select(Diem).ToList()), true) });
                var p = dau.Select(q => new Diem3(q.X, q.Y, 0)).ToList();
                var q2 = cuoi.Select(q => new Diem3(q.X, q.Y, L)).ToList();
                var mat = new List<R> { Mat(Enumerable.Reverse(p)), Mat(q2) };
                for (int i = 0; i < p.Count; i++)
                {
                    int j = (i + 1) % p.Count;
                    mat.Add(Mat(new[] { p[i], p[j], q2[j], q2[i] }));
                }
                return _w.Them("IFCFACETEDBREP", _w.Them("IFCCLOSEDSHELL", mat));
            }

            private readonly Dictionary<string, (R Dat, Tuong3D W)> _tuongDat = new();
            private readonly Dictionary<string, (R Lo, Lo3D L)> _loCua = new();

            private void Tuong(Tuong3D w)
            {
                var (_, dat0, z0) = TangCua(w.Tang);
                double L = w.ChieuDai;
                var h = w.Huong;
                var dat = Dat(dat0, Truc3(new Diem3(w.Dau.X, w.Dau.Y, w.ZChan - z0), Diem3.TrucZ, new Diem3(h.X, h.Y, 0)));
                var bien = new List<Diem2> { new(0, 0), new(L, 0) };
                foreach (var (s, z) in w.Dinh.OrderByDescending(d => d.S)) bien.Add(new Diem2(Math.Max(0, Math.Min(L, s)), z - w.ZChan));
                var prof = ProfileDaGiac(bien);
                var viTri = Truc3(new Diem3(0, w.Day / 2, 0), new Diem3(0, -1, 0), Diem3.TrucX);
                var khoi = Ep(prof, viTri, Diem3.TrucZ, w.Day);
                var hinh = HinhDang(w, new[] { khoi }, "SweptSolid");
                var e = PhanTu(w, dat, hinh, new E(KieuIfc(w)));
                ThuocTinh(e, w, w.VatLieu, null);
                double dienTich = 0;
                for (int i = 0; i + 1 < w.Dinh.Count; i++) dienTich += (w.Dinh[i + 1].S - w.Dinh[i].S) * ((w.Dinh[i].Z + w.Dinh[i + 1].Z) / 2 - w.ZChan);
                double dtLo = w.Lo.Sum(l => (l.S1 - l.S0) * (l.Z1 - l.Z0));
                KhoiLuong(e, w, dai: Math.Round(L, 1), rong: Math.Round(w.Day, 2), cao: Math.Round(w.ZDinhMax - w.ZChan, 1), theTich: Math.Max(0, dienTich - dtLo) * w.Day / 1e9);
                _tuongDat[w.Ma] = (dat, w);
                int i2 = 0;
                foreach (var l in w.Lo)
                {
                    double rw = l.S1 - l.S0, rh = l.Z1 - l.Z0;
                    if (rw < 1 || rh < 1) continue;
                    var datLo = Dat(dat, Truc3(new Diem3(l.S0, 0, l.Z0 - w.ZChan)));
                    var pl = ProfileChuNhat(rw, rh, rw / 2, rh / 2);
                    var kl = Ep(pl, Truc3(new Diem3(0, w.Day / 2 + 50, 0), new Diem3(0, -1, 0), Diem3.TrucX), Diem3.TrucZ, w.Day + 100);
                    var rep = _w.Them("IFCSHAPEREPRESENTATION", _body, "Body", "SweptSolid", new[] { kl });
                    var hl = _w.Them("IFCPRODUCTDEFINITIONSHAPE", null, null, new[] { rep });
                    string ma = $"{w.Ma}/LO{++i2}";
                    var lo = _w.Them("IFCOPENINGELEMENT", Gid("EL|" + ma), _oh, $"Lỗ mở {(string.IsNullOrEmpty(l.MaCua) ? "" : l.MaCua)}", null, null, datLo, hl, ma, new E("OPENING"));
                    _w.Them("IFCRELVOIDSELEMENT", Gid("VOID|" + ma), _oh, null, null, e, lo);
                    _kq.SoLo++;
                    Dem("IfcOpeningElement");
                    if (!string.IsNullOrEmpty(l.MaCua)) _loCua[l.MaCua] = (lo, l);
                }
            }

            private void Cua(Cua3D c)
            {
                if (!_tuongDat.TryGetValue(c.MaTuong, out var tw) || !_loCua.TryGetValue(c.Ma, out var lo)) return;
                var (dat, w) = tw;
                var l = lo.L;
                double rw = l.S1 - l.S0, rh = c.Cao, tk = Math.Max(20, Math.Min(w.Day, 60));
                var datCua = Dat(dat, Truc3(new Diem3(l.S0, 0, c.ZBau - w.ZChan)));
                var pl = ProfileChuNhat(rw, rh, rw / 2, rh / 2);
                var kl = Ep(pl, Truc3(new Diem3(0, tk / 2, 0), new Diem3(0, -1, 0), Diem3.TrucX), Diem3.TrucZ, tk);
                var hinh = HinhDang(c, new[] { kl }, "SweptSolid");
                R e;
                if (c.LaCuaDi)
                {
                    string op = c.LoaiCua switch
                    {
                        LoaiCua.CuaCuon => "ROLLINGUP", LoaiCua.CuaTruot => "SLIDING_TO_LEFT", _ when c.HaiCanh => "DOUBLE_DOOR_SINGLE_SWING",
                        _ => c.BanLeBenTrai == (c.HuongMo == HuongMoCua.VaoTrong) ? "SINGLE_SWING_LEFT" : "SINGLE_SWING_RIGHT",
                    };
                    e = PhanTu(c, datCua, hinh, c.Cao, c.Rong, new E(KieuIfc(c)), new E(op), null);
                }
                else e = PhanTu(c, datCua, hinh, c.Cao, c.Rong, new E("WINDOW"), new E(c.SoO switch { 0 => "SINGLE_PANEL", 2 => "DOUBLE_PANEL_VERTICAL", 3 => "TRIPLE_PANEL_VERTICAL", _ => "USERDEFINED" }), c.SoO > 3 ? $"{c.SoO} ô kính" : null);
                _w.Them("IFCRELFILLSELEMENT", Gid("FILL|" + c.Ma), _oh, null, null, lo.Lo, e);
                ThuocTinh(e, c, $"{c.KyHieu} {c.Rong:0}x{c.Cao:0}", null);
                KhoiLuong(e, c, rong: c.Rong, cao: c.Cao);
            }

            private void San(San3D s)
            {
                var (_, dat0, z0) = TangCua(s.Tang);
                var dat = Dat(dat0, Truc3(new Diem3(0, 0, s.ZMat - s.Day - z0)));
                var prof = ProfileDaGiac(s.Bien, s.Lo.Cast<IList<Diem2>>().ToList());
                var khoi = Ep(prof, Truc3(new Diem3(0, 0, 0)), Diem3.TrucZ, s.Day);
                var e = PhanTu(s, dat, HinhDang(s, new[] { khoi }, "SweptSolid"), new E(KieuIfc(s)));
                ThuocTinh(e, s, $"dày {s.Day:0}", null);
                KhoiLuong(e, s, rong: s.Day, theTich: (DienTich(s.Bien) - s.Lo.Sum(DienTich)) * s.Day / 1e9);
            }

            private static double DienTich(List<Diem2> d)
            {
                double a = 0;
                for (int i = 0; i < d.Count; i++) { var p = d[i]; var q = d[(i + 1) % d.Count]; a += p.X * q.Y - q.X * p.Y; }
                return Math.Abs(a) / 2;
            }

            private R MatMai(MatMai3D mm)
            {
                var (_, dat0, z0) = TangCua(mm.Tang);
                var dat = Dat(dat0, Truc3(new Diem3(mm.X0, 0, 0)));
                // Mái có họng nóc gió: mỗi phần chữ nhật còn lại một khối, cùng thuộc một phần tử.
                var phan = mm.PhanDac();
                var khoi = phan.Select(q =>
                {
                    double za = mm.ZTai(q.Y0) - z0, zb = mm.ZTai(q.Y1) - z0;
                    var bien = new List<Diem2> { new(q.Y0, za), new(q.Y1, zb), new(q.Y1, zb - mm.Day), new(q.Y0, za - mm.Day) };
                    return Ep(ProfileDaGiac(bien), Truc3(new Diem3(q.X0 - mm.X0, 0, 0), Diem3.TrucX, Diem3.TrucY), Diem3.TrucZ, q.X1 - q.X0);
                }).ToList();
                string gid = Gid("EL|" + mm.Ma);
                var e = _w.Them("IFCSLAB", gid, _oh, mm.Ten, null, mm.KyHieu, dat, HinhDang(mm, khoi, "SweptSolid"), mm.Ma, new E("ROOF"));
                _kq.GlobalId[mm.Ma] = gid; _kq.Lop[mm.Ma] = "IfcSlab"; Dem("IfcSlab");
                if (!_vatLieu.TryGetValue(mm.VatLieu, out var ds)) _vatLieu[mm.VatLieu] = ds = new List<R>();
                ds.Add(e);
                ThuocTinh(e, mm, mm.VatLieu, null);
                double dai = Math.Sqrt(Math.Pow(mm.Y1 - mm.Y0, 2) + Math.Pow(mm.Z1 - mm.Z0, 2));
                KhoiLuong(e, mm, dai: Math.Round(mm.X1 - mm.X0, 1), rong: Math.Round(dai, 1), theTich: phan.Sum(q => (q.X1 - q.X0) * (q.Y1 - q.Y0)) * mm.Day / 1e9);
                return e;
            }

            private void Mong(Mong3D mg)
            {
                var (_, dat0, z0) = TangCua(mg.Tang);
                var dat = Dat(dat0, Truc3(new Diem3(mg.X, mg.Y, mg.ZDay - z0)));
                var khoi = new List<R> { Ep(ProfileChuNhat(mg.Bx, mg.By, 0, 0), Truc3(new Diem3(0, 0, 0)), Diem3.TrucZ, mg.H) };
                if (mg.SuonB > 0 && mg.SuonH > 0)
                    khoi.Add(Ep(ProfileChuNhat(mg.Bx, mg.SuonB, 0, 0), Truc3(new Diem3(0, 0, mg.H)), Diem3.TrucZ, mg.SuonH));
                foreach (var c in mg.CoMong)
                    khoi.Add(Ep(ProfileChuNhat(c.Bx, c.By, 0, 0), Truc3(new Diem3(c.X - mg.X, c.Y - mg.Y, c.ZDuoi - mg.ZDay)), Diem3.TrucZ, c.ZTren - c.ZDuoi));
                var e = PhanTu(mg, dat, HinhDang(mg, khoi, "SweptSolid"), new E(KieuIfc(mg)));
                ThuocTinh(e, mg, $"{mg.KyHieu} {mg.Bx:0}x{mg.By:0}x{mg.H:0}", null);
                KhoiLuong(e, mg, dai: mg.Bx, rong: mg.By, cao: mg.H, theTich: mg.TheTich);
            }

            private void Den(Den3D d)
            {
                var (_, dat0, z0) = TangCua(d.Tang);
                var dat = Dat(dat0, Truc3(new Diem3(d.X, d.Y, d.ZTren - d.Cao - z0)));
                var prof = d.Tron ? Profile(new TietDienKc { Dang = DangTietDien.Tron, Ten = d.KyHieu, H = d.RongX }) : ProfileChuNhat(d.RongX, d.RongY, 0, 0);
                var khoi = Ep(prof, Truc3(new Diem3(0, 0, 0)), Diem3.TrucZ, d.Cao);
                ThuocTinh(PhanTu(d, dat, HinhDang(d, new[] { khoi }, "SweptSolid"), new E(KieuIfc(d))), d, d.Tron ? $"Ø{d.RongX:0}" : $"{d.RongX:0}x{d.RongY:0}", null);
            }

            private void Coc(Coc3D c)
            {
                var (_, dat0, z0) = TangCua(c.Tang);
                var dat = Dat(dat0, Truc3(new Diem3(c.X, c.Y, c.ZMui - z0)));
                double L = c.ZDinh - c.ZMui;
                var khoi = Ep(c.Tron ? ProfileOng(c.Canh / 2, c.DayThanh) : ProfileChuNhat(c.Canh, c.Canh, 0, 0), Truc3(new Diem3(0, 0, 0)), Diem3.TrucZ, L);
                var e = PhanTu(c, dat, HinhDang(c, new[] { khoi }, "SweptSolid"), new E(KieuIfc(c)), null);
                ThuocTinh(e, c, c.CoCoc, null);
                KhoiLuong(e, c, dai: L, theTich: c.DienTich * L / 1e9);
            }
        }
    }
}
