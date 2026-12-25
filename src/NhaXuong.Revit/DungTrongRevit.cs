using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using NhaXuong.Revit.KeHoach;
using static NhaXuong.Revit.DonVi;

namespace NhaXuong.Revit
{
    /// <summary>Loại đã chuẩn bị cho một <see cref="LoaiRevit"/>: loại family thật, hoặc dựng hình khối DirectShape, hoặc bỏ qua.</summary>
    internal sealed class LoaiDaChuanBi
    {
        public LoaiRevit Loai { get; init; } = null!;
        public FamilySymbol? Symbol { get; init; }
        public FamilyDaChon? Family { get; init; }
        public bool HinhKhoi { get; init; }
    }

    /// <summary>Dựng kế hoạch trong tài liệu Revit đang mở. Mỗi nhóm phần tử một transaction (lỗi một nhóm không làm mất các nhóm khác),
    /// gói trong một TransactionGroup để Undo một lần. Phần tử được ghi Comments = "NX:&lt;mã&gt;" và Mark = mã.</summary>
    public sealed partial class DungTrongRevit
    {
        public const string TienToDanhDau = "NX:";
        public const string UngDungId = "NhaXuong";

        private readonly Document _doc;
        private readonly CauHinhFamily _ch;
        private readonly NhatKy _nk;
        private readonly KhoFamily _kho;
        private readonly Dictionary<string, Level> _level = new();
        private readonly Dictionary<string, LoaiDaChuanBi> _loai = new();
        private readonly Dictionary<string, Wall> _tuong = new();
        private readonly Dictionary<string, TuongRevit> _tuongKh = new();
        private readonly Dictionary<string, ElementId> _vatLieu = new();
        private KeHoachRevit _kh = new();
        private ThamSoChiaSe? _ts;

        public DungTrongRevit(Document doc, CauHinhFamily ch, NhatKy nk, IEnumerable<string>? thuMucThuVien = null)
        {
            _doc = doc; _ch = ch; _nk = nk;
            _kho = new KhoFamily(doc, ch, nk, thuMucThuVien);
        }

        public void Dung(KeHoachRevit k, bool xoaCu)
        {
            _nk.Ghi($"Công trình: {k.TenCongTrinh} – {k.DiaDiem}");
            _nk.Ghi($"Nguồn: {k.NguonMoHinh}");
            _nk.Ghi(k.GhiChuTietDien);
            foreach (var kt in k.KiemTra.Where(x => !x.Dat)) _nk.Ghi("Kế hoạch: " + kt);
            _kh = k;
            using var tg = new TransactionGroup(_doc, "NhaXuong – dựng mô hình");
            tg.Start();
            if (xoaCu) Chay("Xoá phần tử NX cũ", () => _nk.Dem("Đã xoá phần tử NX cũ", XoaPhanTuNx(_doc)));
            Chay("Thông tin dự án", () => ThongTinDuAn(k));
            if (k.ThuocTinh.Count > 0)
                Chay("Tham số NX", () =>
                {
                    var ts = new ThamSoChiaSe(_doc, _nk);
                    ts.ChuanBi(k.ThuocTinh.Values.SelectMany(d => d.Keys));
                    _ts = ts;
                });
            Chay("Level", () => DungLevel(k));
            Chay("Trục", () => DungTruc(k));
            Chay("Loại family, vật liệu", () => ChuanBiLoai(k));
            Chay("Cột", () => { foreach (var c in k.Cot) MotPhanTu("Cột " + c.Nhom, c.Ma, () => DungCot(c)); });
            Chay("Kèo, dầm, xà gồ, giằng", () => { foreach (var t in k.Thanh) MotPhanTu("Thanh " + t.Nhom, t.Ma, () => DungThanh(t)); });
            Chay("Móng", () => { foreach (var m in k.Mong) MotPhanTu("Móng", m.Ma, () => DungMong(m)); });
            Chay("Tường", () => { foreach (var t in k.Tuong) MotPhanTu("Tường " + t.Nhom, t.Ma, () => DungTuong(t)); });
            Chay("Cửa, lỗ mở", () =>
            {
                foreach (var t in k.Tuong) foreach (var lo in t.LoMo) MotPhanTu("Lỗ mở tường", lo.Cua, () => DungLoMo(t, lo));
                foreach (var c in k.Cua) MotPhanTu("Cửa", c.Ma, () => DungCua(c));
            });
            Chay("Sàn", () => { foreach (var s in k.San) MotPhanTu("Sàn " + s.Nhom, s.Ma, () => DungSan(s)); });
            Chay("Mái", () => { foreach (var m in k.Mai) MotPhanTu("Mái", m.Ma, () => DungMai(m)); });
            Chay("Thiết bị vệ sinh", () => { foreach (var t in k.ThietBi) MotPhanTu("Thiết bị " + t.Loai, t.Ma, () => DungThietBi(t)); });
            Chay("Phòng", () => { foreach (var p in k.Phong) MotPhanTu("Phòng", p.Ma, () => DungPhong(p)); });
            tg.Assimilate();
            // Cầu thang dựng bằng StairsEditScope (phiên sửa riêng, không lồng trong transaction) nên đứng ngoài nhóm Undo chung.
            foreach (var t in k.CauThang) MotPhanTu("Cầu thang", t.Ma, () => DungCauThang(t));
            foreach (var g in k.GhiChu) _nk.Ghi("Ghi chú: " + g);
        }

        private void Chay(string ten, Action viec)
        {
            using var t = BoQuaCanhBao.Tao(_doc, "NhaXuong – " + ten, out var bq);
            t.Start();
            try
            {
                viec();
                var kq = t.Commit();
                _nk.Ghi($"{ten}: {kq}" + (bq.SoCanhBao > 0 ? $" ({bq.SoCanhBao} cảnh báo Revit đã bỏ qua)" : ""));
                if (kq != TransactionStatus.Committed) _nk.Loi(ten, $"transaction kết thúc {kq}");
            }
            catch (Exception ex)
            {
                if (t.HasStarted() && !t.HasEnded()) t.RollBack();
                _nk.Loi(ten, ex.Message);
            }
        }

        private void MotPhanTu(string nhom, string ma, Func<string> viec)
        {
            try { _nk.Dem($"{nhom} – {viec()}"); }
            catch (Exception ex) { _nk.Loi(nhom, $"{ma}: {ex.Message}"); }
        }

        // ───────────────────────── Đánh dấu, xoá ─────────────────────────

        private void DanhDau(Element e, string ma, string? them = null)
        {
            e.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(TienToDanhDau + ma + (them == null ? "" : " | " + them));
            var mark = e.get_Parameter(BuiltInParameter.ALL_MODEL_MARK);
            if (mark != null && !mark.IsReadOnly) mark.Set(ma);
            if (_ts != null && _kh.ThuocTinh.TryGetValue(ma, out var tt)) _nk.Dem("Giá trị tham số NX đã ghi", _ts.Ghi(e, tt));
        }

        public static bool LaPhanTuNx(Element e)
        {
            if (e is DirectShape ds && ds.ApplicationId == UngDungId) return true;
            var c = e.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString();
            return c != null && c.StartsWith(TienToDanhDau, StringComparison.Ordinal);
        }

        /// <summary>Xoá phần tử do add-in tạo (giữ Level, trục, loại). Gọi trong transaction.</summary>
        public static int XoaPhanTuNx(Document doc)
        {
            var ids = new FilteredElementCollector(doc).WhereElementIsNotElementType().Where(LaPhanTuNx).Select(e => e.Id).ToList();
            // Xoá cửa trước tường để không còn tham chiếu treo.
            int n = 0;
            foreach (var id in ids.OrderBy(i => doc.GetElement(i) is FamilyInstance fi && fi.Host != null ? 0 : 1))
            {
                if (doc.GetElement(id) == null) continue;
                try { doc.Delete(id); n++; } catch { /* đã xoá theo chủ */ }
            }
            return n;
        }

        // ───────────────────────── Level, trục ─────────────────────────

        private void DungLevel(KeHoachRevit k)
        {
            var co = new FilteredElementCollector(_doc).OfClass(typeof(Level)).Cast<Level>().ToList();
            var loaiMb = new FilteredElementCollector(_doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault(v => v.ViewFamily == ViewFamily.FloorPlan);
            foreach (var m in k.CaoDo)
            {
                double z = Ft(m.Z);
                var lv = co.FirstOrDefault(l => l.Name == m.Ten) ?? co.FirstOrDefault(l => Math.Abs(l.ProjectElevation - z) < Ft(1));
                if (lv != null)
                {
                    if (Math.Abs(lv.ProjectElevation - z) >= Ft(1)) _nk.Ghi($"Level '{lv.Name}' có sẵn ở cao độ khác ({Mm(lv.ProjectElevation):0} mm), vẫn dùng làm mốc; phần tử đặt theo độ lệch.");
                    _level[m.Ten] = lv;
                    _nk.Dem("Level dùng lại");
                    continue;
                }
                lv = Level.Create(_doc, z);
                try { lv.Name = m.Ten; } catch (Exception ex) { _nk.Ghi($"Không đặt được tên level '{m.Ten}': {ex.Message}"); }
                co.Add(lv);
                _level[m.Ten] = lv;
                _nk.Dem("Level tạo mới");
                if (loaiMb != null) try { ViewPlan.Create(_doc, loaiMb.Id, lv.Id); } catch { /* mặt bằng đã có */ }
            }
        }

        private Level Muc(string ten) => _level.TryGetValue(ten, out var l) ? l : _level.Values.OrderBy(x => Math.Abs(x.ProjectElevation)).First();

        private void DungTruc(KeHoachRevit k)
        {
            var co = new FilteredElementCollector(_doc).OfClass(typeof(Grid)).Cast<Grid>().ToDictionary(g => g.Name, g => g);
            foreach (var t in k.Truc)
            {
                if (co.ContainsKey(t.Ten)) { _nk.Dem("Trục dùng lại (đã có tên)"); continue; }
                var g = Grid.Create(_doc, Line.CreateBound(P(t.X0, t.Y0, 0), P(t.X1, t.Y1, 0)));
                try { g.Name = t.Ten; } catch (Exception ex) { _nk.Loi("Trục", $"{t.Ten}: {ex.Message}"); }
                _nk.Dem("Trục tạo mới");
            }
        }

        // ───────────────────────── Loại, vật liệu ─────────────────────────

        private ElementId VatLieu(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten)) return ElementId.InvalidElementId;
            if (_vatLieu.TryGetValue(ten, out var id)) return id;
            var m = new FilteredElementCollector(_doc).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault(x => x.Name == ten);
            if (m == null)
            {
                m = (Material)_doc.GetElement(Material.Create(_doc, ten));
                if (_ch.MauVatLieu.TryGetValue(ten, out var rgb) && rgb.Length == 3)
                {
                    m.Color = new Color((byte)rgb[0], (byte)rgb[1], (byte)rgb[2]);
                    m.SurfaceForegroundPatternColor = m.Color;
                }
            }
            return _vatLieu[ten] = m.Id;
        }

        private void ChuanBiLoai(KeHoachRevit k)
        {
            foreach (var l in k.Loai)
            {
                var fc = _kho.Chon(l.Nhom);
                if (fc != null)
                {
                    try
                    {
                        var sym = _kho.LayLoai(fc, l);
                        var vl = VatLieu(l.VatLieu);
                        if (vl != ElementId.InvalidElementId) { var p = sym.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM); if (p != null && !p.IsReadOnly) p.Set(vl); }
                        _loai[l.Ma] = new LoaiDaChuanBi { Loai = l, Symbol = sym, Family = fc };
                        _nk.Dem("Loại family");
                        continue;
                    }
                    catch (Exception ex) { _nk.Loi("Loại", $"{l.TenLoai}: {ex.Message} → dùng dự phòng"); }
                }
                _loai[l.Ma] = new LoaiDaChuanBi { Loai = l, HinhKhoi = _ch.HinhKhoiDuPhong };
                _nk.Dem(_ch.HinhKhoiDuPhong ? "Loại dự phòng (DirectShape / lỗ mở)" : "Loại bỏ qua");
            }
        }

        private T LoaiHeThong<T>(string tenNx, double day, string vatLieu, Func<T, bool> mau) where T : HostObjAttributes
        {
            string ten = _ch.LoaiHeThongCongTy.TryGetValue(tenNx, out var ct) ? ct : tenNx;
            var ds = new FilteredElementCollector(_doc).OfClass(typeof(T)).Cast<T>().ToList();
            var co = ds.FirstOrDefault(x => x.Name == ten);
            if (co != null) return co;
            if (ten != tenNx) _nk.Ghi($"Không có loại công ty '{ten}' trong dự án, tạo loại '{tenNx}'.");
            co = ds.FirstOrDefault(x => x.Name == tenNx);
            if (co != null) return co;
            var goc = ds.First(mau);
            var moi = (T)goc.Duplicate(tenNx);
            var cs = CompoundStructure.CreateSingleLayerCompoundStructure(MaterialFunctionAssignment.Structure, Ft(day), VatLieu(vatLieu));
            moi.SetCompoundStructure(cs);
            _nk.Dem("Loại hệ thống tạo mới");
            return moi;
        }

        private WallType LoaiTuong(TuongRevit t) => LoaiHeThong<WallType>(t.LoaiTuong, t.Day, t.VatLieu, w => w.Kind == WallKind.Basic);
        private FloorType LoaiSan(SanRevit s) => LoaiHeThong<FloorType>(s.LoaiSan, s.Day, s.VatLieu, f => !f.IsFoundationSlab && f.GetCompoundStructure() != null);
        private RoofType LoaiMai(MaiRevit m) => LoaiHeThong<RoofType>(m.LoaiMai, m.Day, m.VatLieu, r => r.GetCompoundStructure() != null);

        // ───────────────────────── Hình khối dự phòng ─────────────────────────

        private static XYZ Cheo(XYZ a, XYZ b) => a.CrossProduct(b);

        /// <summary>Hình khối lăng trụ tiết diện <paramref name="l"/> từ p0 đến p1, chiều cao tiết diện theo <paramref name="len"/>.</summary>
        private string HinhKhoi(BuiltInCategory dm, LoaiRevit l, XYZ p0, XYZ p1, XYZ len, CanhDung canh, string ma, string? them = null)
        {
            var d = (p1 - p0).Normalize();
            var v = (len - d.Multiply(len.DotProduct(d))).Normalize();
            var u = Cheo(v, d);
            var vong = new List<CurveLoop>();
            foreach (var bao in HinhDangTietDien.DuongBao(l, canh))
            {
                var pts = bao.Select(q => p0 + u.Multiply(Ft(q.U)) + v.Multiply(Ft(q.V))).ToList();
                var cl = new CurveLoop();
                for (int i = 0; i < pts.Count; i++) cl.Append(Line.CreateBound(pts[i], pts[(i + 1) % pts.Count]));
                vong.Add(cl);
            }
            var khoi = GeometryCreationUtilities.CreateExtrusionGeometry(vong, d, p0.DistanceTo(p1));
            var ds = DirectShape.CreateElement(_doc, new ElementId(dm));
            ds.ApplicationId = UngDungId;
            ds.ApplicationDataId = ma;
            ds.SetShape(new GeometryObject[] { khoi });
            ds.SetName(l.TenLoai);
            DanhDau(ds, ma, them);
            return "hình khối DirectShape";
        }

        private string HopKhoi(BuiltInCategory dm, double x, double y, double z0, double z1, double bx, double by, double goc, string ten, string ma)
        {
            double c = Math.Cos(Rad(goc)), s = Math.Sin(Rad(goc));
            XYZ Q(double a, double b) => P(x + a * c - b * s, y + a * s + b * c, z0);
            var pts = new[] { Q(-bx / 2, -by / 2), Q(bx / 2, -by / 2), Q(bx / 2, by / 2), Q(-bx / 2, by / 2) };
            var cl = new CurveLoop();
            for (int i = 0; i < 4; i++) cl.Append(Line.CreateBound(pts[i], pts[(i + 1) % 4]));
            var khoi = GeometryCreationUtilities.CreateExtrusionGeometry(new[] { cl }, XYZ.BasisZ, Ft(z1 - z0));
            var ds = DirectShape.CreateElement(_doc, DanhMucDs(dm));
            ds.ApplicationId = UngDungId;
            ds.ApplicationDataId = ma;
            ds.SetShape(new GeometryObject[] { khoi });
            ds.SetName(ten);
            DanhDau(ds, ma);
            return "hình khối DirectShape";
        }

        // ───────────────────────── Cột ─────────────────────────

        private string DungCot(CotRevit c)
        {
            var lp = _loai[c.Loai];
            var l0 = Muc(c.MucChan); var l1 = Muc(c.MucDinh);
            if (lp.Symbol == null)
            {
                if (!lp.HinhKhoi) return "bỏ qua";
                double g = Rad(c.GocXoay);
                var len = new XYZ(-Math.Sin(g), Math.Cos(g), 0); // góc 0: h theo Y
                return HinhKhoi(BuiltInCategory.OST_StructuralColumns, lp.Loai, P(c.X, c.Y, c.ZChan), P(c.X, c.Y, c.ZDinh), len, CanhDung.Giua, c.Ma);
            }
            var fi = _doc.Create.NewFamilyInstance(new XYZ(Ft(c.X), Ft(c.Y), l0.ProjectElevation), lp.Symbol, l0, StructuralType.Column);
            fi.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(l1.Id);
            fi.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(Ft(c.ZChan) - l0.ProjectElevation);
            fi.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.Set(Ft(c.ZDinh) - l1.ProjectElevation);
            double goc = c.GocXoay + (lp.Family?.XoayThem ?? 0);
            if (Math.Abs(goc) > 1e-6)
            {
                var p = new XYZ(Ft(c.X), Ft(c.Y), 0);
                ElementTransformUtils.RotateElement(_doc, fi.Id, Line.CreateBound(p, p + XYZ.BasisZ), Rad(goc));
            }
            DanhDau(fi, c.Ma, c.ViTri);
            return "family";
        }

        // ───────────────────────── Thanh ─────────────────────────

        private string DungThanh(ThanhRevit t)
        {
            var lp = _loai[t.Loai];
            var p0 = P(t.X0, t.Y0, t.Z0); var p1 = P(t.X1, t.Y1, t.Z1);
            string? them = t.LoaiCuoi != null && _loai.TryGetValue(t.LoaiCuoi, out var lc) ? $"vát {lp.Loai.TenLoai} → {lc.Loai.TenLoai}" : null;
            if (!string.IsNullOrEmpty(t.ViTri)) them = them == null ? t.ViTri : them + "; " + t.ViTri;
            if (lp.Symbol == null)
            {
                if (!lp.HinhKhoi) return "bỏ qua";
                return HinhKhoi(BuiltInCategory.OST_StructuralFraming, lp.Loai, p0, p1, new XYZ(t.Ux, t.Uy, t.Uz), t.CanhDung, t.Ma, them);
            }
            var lv = Muc(t.Muc);
            var kieu = t.KetCau == LoaiKetCauRevit.Giang ? StructuralType.Brace : StructuralType.Beam;
            var fi = _doc.Create.NewFamilyInstance(Line.CreateBound(p0, p1), lp.Symbol, lv, kieu);
            // Giữ đúng hình học kế hoạch: không để Revit tự nối / cắt đầu thanh.
            StructuralFramingUtils.DisallowJoinAtEnd(fi, 0);
            StructuralFramingUtils.DisallowJoinAtEnd(fi, 1);
            int zj = t.CanhDung switch { CanhDung.Tren => (int)ZJustification.Top, CanhDung.Duoi => (int)ZJustification.Bottom, _ => (int)ZJustification.Center };
            fi.get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.Set(zj);
            fi.get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.Set((int)YJustification.Center);
            double goc = t.GocMatCat + (lp.Family?.XoayThem ?? 0);
            if (Math.Abs(goc) > 1e-6) fi.get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE)?.Set(Rad(goc));
            DanhDau(fi, t.Ma, them);
            return "family";
        }

        // ───────────────────────── Móng ─────────────────────────

        private string DungMong(MongRevit m)
        {
            var lp = _loai[m.Loai];
            if (lp.Symbol == null)
            {
                if (!lp.HinhKhoi) return "bỏ qua";
                return HopKhoi(BuiltInCategory.OST_StructuralFoundation, m.X, m.Y, m.ZDay, m.ZTren,
                    HinhDangTietDien.Kt(lp.Loai, "rong"), HinhDangTietDien.Kt(lp.Loai, "dai"), m.GocXoay, lp.Loai.TenLoai, m.Ma);
            }
            var lv = Muc(m.Muc);
            var diem = P(m.X, m.Y, m.ZTren);
            var fi = _doc.Create.NewFamilyInstance(diem, lp.Symbol, lv, StructuralType.Footing);
            // Family móng có gốc tại mặt trên; nếu Revit đặt lại theo level thì dời đúng cao độ.
            _doc.Regenerate();
            if (fi.Location is LocationPoint lpnt && Math.Abs(lpnt.Point.Z - diem.Z) > Ft(1))
                ElementTransformUtils.MoveElement(_doc, fi.Id, new XYZ(0, 0, diem.Z - lpnt.Point.Z));
            double goc = m.GocXoay + (lp.Family?.XoayThem ?? 0);
            if (Math.Abs(goc) > 1e-6)
                ElementTransformUtils.RotateElement(_doc, fi.Id, Line.CreateBound(diem, diem + XYZ.BasisZ), Rad(goc));
            DanhDau(fi, m.Ma, m.ViTri);
            return "family";
        }

        // ───────────────────────── Tường, cửa ─────────────────────────

        private static XYZ DiemTuong(TuongRevit t, double s, double z)
        {
            double L = t.ChieuDai;
            return P(t.X0 + (t.X1 - t.X0) * s / L, t.Y0 + (t.Y1 - t.Y0) * s / L, z);
        }

        private string DungTuong(TuongRevit t)
        {
            var wt = LoaiTuong(t);
            var lv = Muc(t.Muc);
            var ngoai = new XYZ(t.Nx, t.Ny, 0);
            Wall w;
            if (t.ChuNhat)
            {
                var duong = Line.CreateBound(P(t.X0, t.Y0, Mm(lv.ProjectElevation)), P(t.X1, t.Y1, Mm(lv.ProjectElevation)));
                w = Wall.Create(_doc, duong, wt.Id, lv.Id, Ft(t.ZDinhLonNhat - t.ZChan), Ft(t.ZChan) - lv.ProjectElevation, false, false);
            }
            else
            {
                var pts = t.Bien.Select(b => DiemTuong(t, b.S, b.Z)).ToList();
                var bien = new List<Curve>();
                for (int i = 0; i < pts.Count; i++) bien.Add(Line.CreateBound(pts[i], pts[(i + 1) % pts.Count]));
                w = Wall.Create(_doc, bien, wt.Id, lv.Id, false, ngoai.IsZeroLength() ? XYZ.BasisY : ngoai);
            }
            w.get_Parameter(BuiltInParameter.WALL_KEY_REF_PARAM)?.Set((int)WallLocationLine.WallCenterline);
            WallUtils.DisallowWallJoinAtEnd(w, 0);
            WallUtils.DisallowWallJoinAtEnd(w, 1);
            _doc.Regenerate();
            if (!ngoai.IsZeroLength() && w.Orientation.DotProduct(ngoai) < 0) w.Flip();
            DanhDau(w, t.Ma);
            _tuong[t.Ma] = w;
            _tuongKh[t.Ma] = t;
            return "tường hệ thống";
        }

        private string DungLoMo(TuongRevit t, LoMoRevit lo)
        {
            if (!_tuong.TryGetValue(t.Ma, out var w)) return "bỏ qua (không có tường)";
            var op = _doc.Create.NewOpening(w, DiemTuong(t, lo.S0, lo.Z0), DiemTuong(t, lo.S1, lo.Z1));
            DanhDau(op, "LO-" + lo.Cua);
            return "lỗ mở";
        }

        private string DungCua(CuaRevit c)
        {
            if (!_tuong.TryGetValue(c.Tuong, out var w)) return "bỏ qua (không có tường chủ)";
            var t = _tuongKh[c.Tuong];
            var lp = _loai[c.Loai];
            if (lp.Symbol == null)
            {
                var op = _doc.Create.NewOpening(w, DiemTuong(t, c.S - c.Rong / 2, c.ZBau), DiemTuong(t, c.S + c.Rong / 2, c.ZBau + c.Cao));
                DanhDau(op, c.Ma, "lỗ thay cửa (thiếu family)");
                return "lỗ mở (thiếu family)";
            }
            var lv = Muc(c.Muc);
            var fi = _doc.Create.NewFamilyInstance(P(c.X, c.Y, c.ZBau), lp.Symbol, w, lv, StructuralType.NonStructural);
            var bau = fi.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM);
            if (bau != null && !bau.IsReadOnly) bau.Set(Ft(c.ZBau) - lv.ProjectElevation);
            // Kích thước là tham số instance ở một số family cửa: đặt nếu có.
            foreach (var (khoa, ten) in lp.Family?.ThamSo ?? new Dictionary<string, string>())
            {
                var p = fi.LookupParameter(ten);
                if (p != null && !p.IsReadOnly && p.StorageType == StorageType.Double && lp.Loai.KichThuoc.TryGetValue(khoa, out var mm)) p.Set(Ft(mm));
            }
            DanhDau(fi, c.Ma, c.ViTri);
            return "family";
        }

        // ───────────────────────── Sàn, mái ─────────────────────────

        private static CurveLoop Vong(IEnumerable<Diem2R> ds, double z)
        {
            var pts = ds.Select(p => P(p.X, p.Y, z)).ToList();
            var cl = new CurveLoop();
            for (int i = 0; i < pts.Count; i++) cl.Append(Line.CreateBound(pts[i], pts[(i + 1) % pts.Count]));
            return cl;
        }

        private string DungSan(SanRevit s)
        {
            var ft = LoaiSan(s);
            var lv = Muc(s.Muc);
            double z = Mm(lv.ProjectElevation);
            var vong = new List<CurveLoop> { Vong(s.Bien, z) };
            vong.AddRange(s.Lo.Select(l => Vong(l, z)));
            var f = Floor.Create(_doc, vong, ft.Id, lv.Id);
            f.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(Ft(s.ZMat) - lv.ProjectElevation);
            if (s.Nhom.StartsWith("KC")) f.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL)?.Set(1);
            DanhDau(f, s.Ma);
            return "sàn hệ thống";
        }

        private string DungMai(MaiRevit m)
        {
            var rt = LoaiMai(m);
            var lv = Muc(m.Muc);
            double z = Mm(lv.ProjectElevation);
            var a = P(m.X0, m.Y0, z); var b = P(m.X1, m.Y0, z); var c = P(m.X1, m.Y1, z); var d = P(m.X0, m.Y1, z);
            var bao = new CurveArray();
            foreach (var (p, q) in new[] { (a, b), (b, c), (c, d), (d, a) }) bao.Append(Line.CreateBound(p, q));
            var mai = _doc.Create.NewFootPrintRoof(bao, lv, rt, out ModelCurveArray anhXa);
            double yThap = Ft(m.ThapOY0 ? m.Y0 : m.Y1);
            foreach (ModelCurve mc in anhXa)
            {
                var g = mc.GeometryCurve;
                bool canhThap = Math.Abs(g.GetEndPoint(0).Y - yThap) < 1e-6 && Math.Abs(g.GetEndPoint(1).Y - yThap) < 1e-6;
                mai.set_DefinesSlope(mc, canhThap);
                if (canhThap) mai.set_SlopeAngle(mc, m.DoDoc);
            }
            // Mặt dưới mái tại mép thấp = mặt tôn − chiều dày (đo theo phương đứng).
            double cos = 1 / Math.Sqrt(1 + m.DoDoc * m.DoDoc);
            double zDay = m.ZMatThap - m.Day / cos;
            mai.get_Parameter(BuiltInParameter.ROOF_LEVEL_OFFSET_PARAM)?.Set(Ft(zDay) - lv.ProjectElevation);
            DanhDau(mai, m.Ma);
            return "mái hệ thống";
        }
    }
}
