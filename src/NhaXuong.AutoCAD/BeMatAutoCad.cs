using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace NhaXuong.AutoCAD
{
    /// <summary>
    /// Mặt vẽ AutoCAD: dịch lệnh của <see cref="TrinhPhatVe"/> (cùng giao diện <see cref="IBeMatVe"/> với bộ ghi DXF) thành đối tượng
    /// AutoCAD thật trong một <see cref="Database"/> – bản vẽ đang mở hoặc bản vẽ mới để lưu DWG. Layer, kiểu nét, kiểu chữ, kiểu kích thước
    /// theo chuẩn trình bày công ty (<see cref="ChuanBanVe"/>); định nghĩa trùng tên đã có trong bản vẽ (mẫu DWT công ty) được giữ nguyên
    /// khi <see cref="GiuDinhNghiaCoSan"/> = true. Mọi thao tác trong một transaction do bên gọi mở.
    /// </summary>
    public sealed class BeMatAutoCad : IBeMatVe
    {
        private readonly Database _db;
        private readonly Transaction _tr;
        private readonly bool _laBanVeDangMo;
        /// <summary>Model space chưa có gì khi bắt đầu vẽ: bản vẽ mới, được dọn layout mặc định.</summary>
        private bool _banVeTrong;
        private ChuanBanVe _c = null!;
        private BlockTableRecord _dich = null!;
        private BlockTableRecord? _khoiDang;
        private readonly Dictionary<string, ObjectId> _lop = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>Tên lớp logic → tên lớp ghi vào bản vẽ (chuẩn công ty).</summary>
        private readonly Dictionary<string, string> _tenGhi = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, ObjectId> _kieuChu = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, ObjectId> _dim = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<(int TyLe, double Co), string> _dimTheoTyLe = new();
        private readonly HashSet<string> _khoiDaDinhNghia = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, ObjectId> _khoiNgoai = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<DBText> _chuCanCanLe = new();

        /// <summary>Giữ layer / kiểu nét / kiểu chữ / kiểu dim / block đã có trong bản vẽ (mẫu công ty), chỉ tạo cái còn thiếu.</summary>
        public bool GiuDinhNghiaCoSan { get; set; } = true;
        /// <summary>Layout trùng tên: true xoá layout cũ; false đặt tên mới "KT-01 (2)".</summary>
        public bool GhiDeLayout { get; set; }
        /// <summary>true: layout in bằng monochrome.ctb; false: in màu bằng <see cref="BangNetIn.TenMau"/>.</summary>
        public bool InDenTrang { get; set; }
        /// <summary>Tên các layout đã tạo, theo thứ tự.</summary>
        public List<string> LayoutDaTao { get; } = new();
        public List<string> NhatKy { get; } = new();
        public int SoDoiTuong { get; private set; }

        /// <param name="laBanVeDangMo">true nếu <paramref name="db"/> là bản vẽ của tài liệu đang mở (được kích hoạt layout để AutoCAD khởi tạo khung nhìn).</param>
        public BeMatAutoCad(Database db, Transaction tr, bool laBanVeDangMo)
        {
            _db = db; _tr = tr; _laBanVeDangMo = laBanVeDangMo;
        }

        private T Mo<T>(ObjectId id, OpenMode m = OpenMode.ForRead) where T : DBObject => (T)_tr.GetObject(id, m);
        private void ThemMoi(DBObject o) => _tr.AddNewlyCreatedDBObject(o, true);

        // ---------------- Khởi tạo chuẩn ----------------

        public void BatDau(ChuanBanVe chuan, double ltScale)
        {
            _c = chuan;
            _dich = Mo<BlockTableRecord>(SymbolUtilityServices.GetBlockModelSpaceId(_db), OpenMode.ForWrite);
            bool trong = _dich.Cast<ObjectId>().FirstOrDefault().IsNull;
            _banVeTrong = trong;
            if (trong)
            {
                // Bản vẽ trống: đặt đơn vị mm, LTSCALE như bộ ghi DXF. Bản vẽ đã có nội dung thì không đổi biến hệ thống của người dùng.
                _db.Insunits = UnitsValue.Millimeters;
                _db.Ltscale = ltScale;
            }
            if (_laBanVeDangMo)
            {
                // Nét đứt mang tỷ lệ của từng hình (TyLeNet); MSLTSCALE = 1 thì tab Model nhân thêm tỷ lệ chú thích, nét trục thành nét liền.
                if (trong) AcApp.SetSystemVariable("MSLTSCALE", 0);
                else if (Convert.ToInt32(AcApp.GetSystemVariable("MSLTSCALE")) == 1) NhatKy.Add("Bản vẽ đang bật MSLTSCALE: nếu tab Model thấy nét trục liền, gõ MSLTSCALE đặt về 0 rồi REGEN.");
            }
            else
            {
                // Bản vẽ không mở cửa sổ: không đổi được PSLTSCALE của từng layout nên giữ 1 (nét theo mm giấy trong viewport),
                // tab Model lấy tỷ lệ nét theo tỷ lệ chú thích 1:100 (MSLTSCALE mặc định là 1).
                _db.Psltscale = true;
                if (ltScale == 1) DatTyLeChuThich(100);
            }
            _db.LineWeightDisplay = false; // như bản vẽ mẫu: màn hình nét mảnh, độ đậm chỉ hiện khi in

            var ltt = Mo<LinetypeTable>(_db.LinetypeTableId);
            foreach (var kn in chuan.KieuNet)
            {
                if (ltt.Has(kn.Ten) && GiuDinhNghiaCoSan) continue;
                LinetypeTableRecord ltr;
                if (ltt.Has(kn.Ten)) ltr = Mo<LinetypeTableRecord>(ltt[kn.Ten], OpenMode.ForWrite);
                else
                {
                    ltr = new LinetypeTableRecord { Name = kn.Ten };
                    ltt.UpgradeOpen();
                    ltt.Add(ltr);
                    ThemMoi(ltr);
                }
                ltr.AsciiDescription = kn.MoTa;
                ltr.NumDashes = kn.Doan.Count;
                ltr.PatternLength = kn.Doan.Sum(Math.Abs);
                for (int i = 0; i < kn.Doan.Count; i++) ltr.SetDashLengthAt(i, kn.Doan[i]);
            }

            var lt = Mo<LayerTable>(_db.LayerTableId);
            foreach (var l in chuan.Layer)
            {
                string tg = l.TenGhi;
                _tenGhi[l.Ten] = tg;
                if (lt.Has(tg))
                {
                    bool daDat = _lop.Values.Contains(lt[tg]);
                    _lop[l.Ten] = lt[tg];
                    if (GiuDinhNghiaCoSan && !daDat && ltt.Has(l.KieuNet)
                        && Mo<LayerTableRecord>(lt[tg]).LinetypeObjectId == _db.ContinuousLinetype)
                        _netRieng[tg] = ltt[l.KieuNet];
                    if (GiuDinhNghiaCoSan || daDat) continue;
                    DatLop(Mo<LayerTableRecord>(lt[tg], OpenMode.ForWrite), l, ltt);
                    continue;
                }
                var ltr = new LayerTableRecord { Name = tg };
                DatLop(ltr, l, ltt);
                lt.UpgradeOpen();
                _lop[l.Ten] = lt.Add(ltr);
                ThemMoi(ltr);
            }

            var tst = Mo<TextStyleTable>(_db.TextStyleTableId);
            foreach (var kc in chuan.KieuChu)
            {
                string tg = kc.TenGhi;
                if (tst.Has(tg))
                {
                    bool daDat = _kieuChu.Values.Contains(tst[tg]);
                    _kieuChu[kc.Ten] = tst[tg];
                    if (GiuDinhNghiaCoSan || daDat) continue;
                    var cu = Mo<TextStyleTableRecord>(tst[tg], OpenMode.ForWrite);
                    DatPhong(cu, kc); cu.XScale = kc.HeSoRong;
                    continue;
                }
                var t = new TextStyleTableRecord { Name = tg, XScale = kc.HeSoRong, TextSize = 0 };
                DatPhong(t, kc);
                tst.UpgradeOpen();
                _kieuChu[kc.Ten] = tst.Add(t);
                ThemMoi(t);
            }
        }

        /// <summary>Phông chữ Trung, Hàn nằm trong tệp .ttc nên gọi theo họ phông, không theo tên tệp.</summary>
        private static void DatPhong(TextStyleTableRecord t, KieuChuChuan kc)
        {
            if (kc.HoPhong == "") t.FileName = kc.Font;
            else t.Font = new Autodesk.AutoCAD.GraphicsInterface.FontDescriptor(kc.HoPhong, false, false, 0, 0);
        }

        /// <summary>Layer có sẵn đang để nét liền mà chuẩn là nét đứt (lưới trục, nét khuất): giữ layer của người dùng, gán kiểu nét thẳng cho đối tượng.</summary>
        private readonly Dictionary<string, ObjectId> _netRieng = new(StringComparer.OrdinalIgnoreCase);
        private double _tyLeNet = 1;

        public void TyLeNet(double tyLe) => _tyLeNet = _laBanVeDangMo ? tyLe / (_db.Ltscale > 0 ? _db.Ltscale : 1) : 1;

        /// <summary>Đặt tỷ lệ chú thích (CANNOSCALE) của tab Model.</summary>
        private void DatTyLeChuThich(int mau)
        {
            try
            {
                var ds = _db.ObjectContextManager.GetContextCollection("ACDB_ANNOTATIONSCALES");
                string ten = "1:" + mau;
                if (!ds.HasContext(ten)) ds.AddContext(new AnnotationScale { Name = ten, PaperUnits = 1, DrawingUnits = mau });
                if (ds.GetContext(ten) is AnnotationScale tl) _db.Cannoscale = tl;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception ex) { NhatKy.Add("Không đặt được tỷ lệ chú thích cho tab Model: " + ex.Message); }
        }

        private void DatLop(LayerTableRecord ltr, LayerChuan l, LinetypeTable ltt)
        {
            ltr.Color = Color.FromColorIndex(ColorMethod.ByAci, l.Mau);
            ltr.LinetypeObjectId = ltt.Has(l.KieuNet) ? ltt[l.KieuNet] : ltt["Continuous"];
            ltr.LineWeight = Enum.IsDefined(typeof(LineWeight), Convert.ChangeType(l.NetIn, Enum.GetUnderlyingType(typeof(LineWeight)))) ? (LineWeight)l.NetIn : LineWeight.ByLineWeightDefault;
            ltr.Description = l.MoTa ?? "";
        }

        private string Lop(string ten)
        {
            if (_khoiDang != null && ten == "0") return "0";
            if (_tenGhi.TryGetValue(ten, out var tg)) return tg;
            if (_lop.ContainsKey(ten)) return ten;
            var lt = Mo<LayerTable>(_db.LayerTableId);
            if (!lt.Has(ten))
            {
                var ltr = new LayerTableRecord { Name = ten };
                lt.UpgradeOpen();
                _lop[ten] = lt.Add(ltr);
                ThemMoi(ltr);
            }
            else _lop[ten] = lt[ten];
            return ten;
        }

        private ObjectId KieuChuId(string ten) =>
            _kieuChu.TryGetValue(ten, out var id) ? id : _kieuChu.Count > 0 ? _kieuChu.Values.First() : _db.Textstyle;

        public string KieuKichThuoc(int tyLe, double? coChu = null)
        {
            var kt = _c.KichThuoc; double co = coChu ?? _c.CoChu.KichThuoc;
            if (_dimTheoTyLe.TryGetValue((tyLe, co), out var ten)) return ten;
            ten = !string.IsNullOrWhiteSpace(kt.MauTenTheoTyLe) ? string.Format(System.Globalization.CultureInfo.InvariantCulture, kt.MauTenTheoTyLe, tyLe)
                : _dimTheoTyLe.Count == 0 ? kt.Ten : $"{kt.Ten}_{tyLe}";
            var dst = Mo<DimStyleTable>(_db.DimStyleTableId);
            // Cùng tỷ lệ nhưng khác cỡ chữ (khác khổ giấy, hoặc bản vẽ đang mở đã có kiểu cũ): dùng kiểu mang thêm cỡ chữ trong tên.
            if (coChu != null && dst.Has(ten) && Math.Abs(Mo<DimStyleTableRecord>(dst[ten]).Dimtxt - co) > 1e-6) ten += "-" + co.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture);
            _dimTheoTyLe[(tyLe, co)] = ten;
            if (dst.Has(ten))
            {
                _dim[ten] = dst[ten];
                if (GiuDinhNghiaCoSan) return ten;
            }
            DimStyleTableRecord d;
            if (dst.Has(ten)) d = Mo<DimStyleTableRecord>(dst[ten], OpenMode.ForWrite);
            else
            {
                d = new DimStyleTableRecord { Name = ten };
                dst.UpgradeOpen();
                _dim[ten] = dst.Add(d);
                ThemMoi(d);
            }
            d.Dimtxsty = KieuChuId("NX_DIM");
            d.Dimtxt = co;
            d.Dimasz = kt.CoMuiTen;
            var muiTen = MuiTen(kt.MuiTen);
            d.Dimblk = muiTen; d.Dimblk1 = muiTen; d.Dimblk2 = muiTen;
            d.Dimdle = kt.VuotDuongGong;
            d.Dimexe = kt.VuotDuongGong;
            d.Dimexo = 0;
            d.Dimgap = kt.KhoangCachChu;
            d.Dimscale = tyLe;
            d.Dimdec = 0;
            d.Dimzin = 8;
            d.Dimtmove = 2;   // dời chữ không cần đường dẫn (như netDxf OverDimLineWithoutLeader)
            d.Dimtofl = true; // luôn vẽ đường kích thước giữa hai đường gióng
            d.Dimtih = false; d.Dimtoh = false; d.Dimtad = 1;
            d.Dimclrd = kt.MauDuong > 0 ? Color.FromColorIndex(ColorMethod.ByAci, kt.MauDuong) : Color.FromColorIndex(ColorMethod.ByLayer, 256);
            d.Dimclre = kt.MauDuong > 0 ? Color.FromColorIndex(ColorMethod.ByAci, kt.MauDuong) : Color.FromColorIndex(ColorMethod.ByLayer, 256);
            d.Dimclrt = kt.MauChu > 0 ? Color.FromColorIndex(ColorMethod.ByAci, kt.MauChu) : Color.FromColorIndex(ColorMethod.ByLayer, 256);
            if (kt.DuongGongCoDinh > 0) { d.DimfxlenOn = true; d.Dimfxlen = kt.DuongGongCoDinh; }
            return ten;
        }

        /// <summary>Block mũi tên kích thước của AutoCAD (_ARCHTICK, _OBLIQUE, _DOTSMALL); đặt DIMBLK tạm để AutoCAD tự tạo block.</summary>
        private ObjectId MuiTen(string ten)
        {
            string ma = ten switch { "ArchitecturalTick" => "_ARCHTICK", "Oblique" => "_OBLIQUE", "Dot" => "_DOTSMALL", _ => "" };
            if (ma == "") return ObjectId.Null;
            var bt = Mo<BlockTable>(_db.BlockTableId);
            if (bt.Has(ma)) return bt[ma];
            var cu = HostApplicationServices.WorkingDatabase;
            try
            {
                HostApplicationServices.WorkingDatabase = _db;
                string truoc = AcApp.GetSystemVariable("DIMBLK") as string ?? "";
                AcApp.SetSystemVariable("DIMBLK", ma);
                AcApp.SetSystemVariable("DIMBLK", truoc.Length == 0 ? "." : truoc);
            }
            finally { HostApplicationServices.WorkingDatabase = cu; }
            bt = Mo<BlockTable>(_db.BlockTableId);
            return bt.Has(ma) ? bt[ma] : ObjectId.Null;
        }

        // ---------------- Block ----------------

        public bool CoKhoi(string ten)
        {
            if (_khoiDaDinhNghia.Contains(ten)) return true;
            if (GiuDinhNghiaCoSan && Mo<BlockTable>(_db.BlockTableId).Has(ten))
            {
                _khoiDaDinhNghia.Add(ten);
                NhatKy.Add($"Giữ block có sẵn '{ten}' trong bản vẽ.");
                return true;
            }
            return false;
        }

        public void BatDauKhoi(string ten)
        {
            var bt = Mo<BlockTable>(_db.BlockTableId);
            if (bt.Has(ten))
            {
                // Định nghĩa lại: xoá nội dung cũ, các block tham chiếu tự cập nhật.
                _khoiDang = Mo<BlockTableRecord>(bt[ten], OpenMode.ForWrite);
                foreach (ObjectId id in _khoiDang) Mo<Entity>(id, OpenMode.ForWrite).Erase();
            }
            else
            {
                _khoiDang = new BlockTableRecord { Name = ten, Origin = Point3d.Origin };
                bt.UpgradeOpen();
                bt.Add(_khoiDang);
                ThemMoi(_khoiDang);
            }
            _khoiDaDinhNghia.Add(ten);
        }

        public void ChenKhoiNgoai(NguonKhoiNgoai ng)
        {
            var id = NapKhoiNgoai(ng);
            if (id.IsNull) return;
            var br = new BlockReference(Point3d.Origin, id) { ScaleFactors = new Scale3d(ng.TyLeX, ng.TyLeY, 1), Layer = "0" };
            Them(br);
        }

        /// <summary>Nạp block từ tệp DWG / DXF thư viện công ty (một lần cho mỗi tệp / tên block).</summary>
        private ObjectId NapKhoiNgoai(NguonKhoiNgoai ng)
        {
            string khoa = ng.TepDxf + "|" + ng.TenKhoi;
            if (_khoiNgoai.TryGetValue(khoa, out var daCo)) return daCo;
            if (!File.Exists(ng.TepDxf)) { NhatKy.Add($"Không thấy tệp block '{ng.TepDxf}', bỏ qua."); return ObjectId.Null; }
            using var nguon = new Database(false, true);
            if (ng.TepDxf.EndsWith(".dxf", StringComparison.OrdinalIgnoreCase)) nguon.DxfIn(ng.TepDxf, null);
            else nguon.ReadDwgFile(ng.TepDxf, FileOpenMode.OpenForReadAndAllShare, true, "");
            ObjectId kq;
            if (!string.IsNullOrEmpty(ng.TenKhoi))
            {
                ObjectId idNguon;
                using (var trN = nguon.TransactionManager.StartTransaction())
                {
                    var btN = (BlockTable)trN.GetObject(nguon.BlockTableId, OpenMode.ForRead);
                    if (!btN.Has(ng.TenKhoi)) { NhatKy.Add($"Tệp '{ng.TepDxf}' không có block '{ng.TenKhoi}'."); return ObjectId.Null; }
                    idNguon = btN[ng.TenKhoi];
                    trN.Commit();
                }
                var map = new IdMapping();
                nguon.WblockCloneObjects(new ObjectIdCollection { idNguon }, _db.BlockTableId, map, DuplicateRecordCloning.Ignore, false);
                kq = map[idNguon].Value;
            }
            else kq = _db.Insert("TV_" + Path.GetFileNameWithoutExtension(ng.TepDxf), nguon, true);
            _khoiNgoai[khoa] = kq;
            return kq;
        }

        public void KetThucKhoi() => _khoiDang = null;

        // ---------------- Layout, viewport ----------------

        public void BatDauLayout(string ten, string khoGiay, double rong, double cao)
        {
            var lm = LayoutManager.Current;
            var dict = Mo<DBDictionary>(_db.LayoutDictionaryId);
            string tenThat = ten;
            if (dict.Contains(ten))
            {
                if (GhiDeLayout) { lm.DeleteLayout(ten); NhatKy.Add($"Đã xoá layout cũ '{ten}'."); }
                else { int i = 2; while (dict.Contains($"{ten} ({i})")) i++; tenThat = $"{ten} ({i})"; }
            }
            if (!InDenTrang) BangNetInAutoCad.ChepBangMau(NhatKy);
            var id = lm.CreateLayout(tenThat);
            var lay = Mo<Layout>(id, OpenMode.ForWrite);
            DatKhoGiay(lay, khoGiay, rong, cao);
            if (_laBanVeDangMo)
            {
                // Kích hoạt một lần để AutoCAD khởi tạo khung nhìn tổng của layout (LAYOUTCREATEVIEWPORT đã tắt nên không sinh viewport thừa).
                // PSLTSCALE lưu theo từng layout, chỉ đổi được khi layout đang là hiện hành: tắt để viewport không nhân tỷ lệ nét thêm lần nữa.
                try { lm.CurrentLayout = tenThat; AcApp.SetSystemVariable("PSLTSCALE", 0); }
                catch (Autodesk.AutoCAD.Runtime.Exception ex) { NhatKy.Add($"Không kích hoạt được layout {tenThat}: {ex.Message} (mở layout bằng tay nếu viewport chưa hiện)."); }
                DatKhungNhinTong(lay, rong, cao);
            }
            _dich = Mo<BlockTableRecord>(lay.BlockTableRecordId, OpenMode.ForWrite);
            LayoutDaTao.Add(tenThat);
        }

        /// <summary>Khung nhìn tổng của layout (viewport số 1, AutoCAD tự sinh theo cỡ cửa sổ) thu về đúng tờ giấy, để phạm vi paper space bằng khổ giấy.</summary>
        private void DatKhungNhinTong(Layout lay, double rong, double cao)
        {
            try
            {
                var ds = lay.GetViewports();
                if (ds == null || ds.Count == 0) return;
                var vp = Mo<Viewport>(ds[0], OpenMode.ForWrite);
                vp.CenterPoint = new Point3d(rong / 2, cao / 2, 0);
                vp.Width = rong; vp.Height = cao;
                vp.ViewCenter = new Point2d(rong / 2, cao / 2);
                vp.ViewHeight = cao;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception ex) { NhatKy.Add($"Không chỉnh được khung nhìn tổng của layout {lay.LayoutName}: {ex.Message}"); }
        }

        /// <summary>Bỏ Layout1, Layout2 AutoCAD tạo sẵn. Chỉ làm khi bản vẽ trống lúc bắt đầu, đã có layout của hồ sơ và layout đó không chứa gì ngoài viewport.</summary>
        private void DonLayoutMacDinh()
        {
            if (!_banVeTrong || LayoutDaTao.Count == 0) return;
            var dict = Mo<DBDictionary>(_db.LayoutDictionaryId);
            foreach (var ten in new[] { "Layout1", "Layout2" })
            {
                if (!dict.Contains(ten) || LayoutDaTao.Contains(ten)) continue;
                try
                {
                    var btr = Mo<BlockTableRecord>(Mo<Layout>(dict.GetAt(ten)).BlockTableRecordId);
                    if (btr.Cast<ObjectId>().Any(id => Mo<DBObject>(id) is not Viewport)) continue;
                    LayoutManager.Current.DeleteLayout(ten);
                }
                catch (Autodesk.AutoCAD.Runtime.Exception ex) { NhatKy.Add($"Không xoá được layout trống {ten}: {ex.Message}"); }
            }
        }

        /// <summary>Khổ giấy của layout: máy in "DWG To PDF.pc3", khổ ISO full bleed theo kích thước, đơn vị mm, bảng nét in màu hoặc đen trắng.</summary>
        private void DatKhoGiay(Layout lay, string khoGiay, double rong, double cao)
        {
            var psv = PlotSettingsValidator.Current;
            using var ps = new PlotSettings(lay.ModelType);
            ps.CopyFrom(lay);
            try
            {
                psv.SetPlotConfigurationName(ps, "DWG To PDF.pc3", null);
                psv.RefreshLists(ps);
                string ma = $"ISO_full_bleed_{khoGiay}_({Math.Max(rong, cao):0.00}_x_{Math.Min(rong, cao):0.00}_MM)";
                var cacKho = psv.GetCanonicalMediaNameList(ps).Cast<string>().ToList();
                var chon = cacKho.FirstOrDefault(m => string.Equals(m, ma, StringComparison.OrdinalIgnoreCase))
                           ?? cacKho.FirstOrDefault(m => m.StartsWith($"ISO_full_bleed_{khoGiay}_", StringComparison.OrdinalIgnoreCase));
                if (chon != null) psv.SetCanonicalMediaName(ps, chon);
                else NhatKy.Add($"Máy in DWG To PDF không có khổ {khoGiay}; giữ khổ mặc định cho layout {lay.LayoutName}.");
                psv.SetPlotPaperUnits(ps, PlotPaperUnit.Millimeters);
                psv.SetPlotRotation(ps, rong >= cao ? PlotRotation.Degrees000 : PlotRotation.Degrees090);
                psv.SetPlotType(ps, Autodesk.AutoCAD.DatabaseServices.PlotType.Layout);
                psv.SetUseStandardScale(ps, true);
                psv.SetStdScaleType(ps, StdScaleType.StdScale1To1);
                psv.SetPlotOrigin(ps, Point2d.Origin);
                // Máy không chép được bảng màu của phần mềm thì dùng acad.ctb (in đúng màu trên màn hình).
                var cacBang = psv.GetPlotStyleSheetList().Cast<string>().ToList();
                var bangMau = new[] { BangNetIn.Ten(InDenTrang), InDenTrang ? "" : "acad.ctb" }
                    .Select(t => cacBang.FirstOrDefault(s => s.Equals(t, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(s => s != null);
                if (bangMau != null) psv.SetCurrentStyleSheet(ps, bangMau);
                lay.CopyFrom(ps);
            }
            catch (Autodesk.AutoCAD.Runtime.Exception ex)
            {
                NhatKy.Add($"Không đặt được khổ giấy cho layout {lay.LayoutName}: {ex.Message}");
            }
        }

        public void KhungNhin(Diem tamGiay, double rongGiay, double caoGiay, Diem tamModel, double caoModel, string lop)
        {
            string l = Lop(lop);
            var lt = Mo<LayerTable>(_db.LayerTableId);
            var ltr = Mo<LayerTableRecord>(lt[l], OpenMode.ForWrite);
            if (!GiuDinhNghiaCoSan || ltr.IsPlottable) { ltr.IsPlottable = false; ltr.Color = Color.FromColorIndex(ColorMethod.ByAci, 8); }
            var vp = new Viewport { CenterPoint = new Point3d(tamGiay.X, tamGiay.Y, 0), Width = rongGiay, Height = caoGiay, Layer = l };
            _dich.AppendEntity(vp);
            ThemMoi(vp);
            vp.ViewDirection = Vector3d.ZAxis;
            vp.ViewTarget = Point3d.Origin;
            vp.ViewCenter = new Point2d(tamModel.X, tamModel.Y);
            vp.ViewHeight = caoModel;
            vp.On = true;
            vp.Locked = true;
            SoDoiTuong++;
        }

        public void VeModel()
        {
            _dich = Mo<BlockTableRecord>(SymbolUtilityServices.GetBlockModelSpaceId(_db), OpenMode.ForWrite);
            _vua.Clear(); // nét khung giấy không dùng làm mốc của hình
        }

        // ---------------- Thực thể ----------------

        private void Them(Entity e)
        {
            e.LinetypeScale = _tyLeNet;
            if (_netRieng.Count > 0 && _netRieng.TryGetValue(e.Layer, out var net)) e.LinetypeId = net;
            (_khoiDang ?? _dich).AppendEntity(e);
            ThemMoi(e);
            if (_khoiDang == null) _vua.Add(e);
            SoDoiTuong++;
        }

        private readonly List<Entity> _vua = new();

        /// <summary>Vài mốc rải đều trong các nét vẽ kể từ lần gọi trước, để sau này biết hình đã bị dời đi đâu.</summary>
        public List<NhaXuong.TrichChiTiet.MocVe> LayMoc()
        {
            var ds = _vua.Where(e => ViTri(e) != null).ToList(); _vua.Clear();
            const int so = 7;
            return Enumerable.Range(0, Math.Min(so, ds.Count)).Select(i => ds[ds.Count <= so ? i : i * (ds.Count - 1) / (so - 1)])
                .Select(e => { var p = ViTri(e)!.Value; return new NhaXuong.TrichChiTiet.MocVe { Ma = e.Handle.ToString(), X = p.X, Y = p.Y }; }).ToList();
        }

        /// <summary>Điểm đặc trưng của nét, dời cùng nét; null với loại không dùng làm mốc.</summary>
        internal static Point3d? ViTri(DBObject e) => e switch
        {
            Line l => l.StartPoint, Circle c => c.Center, Polyline p when p.NumberOfVertices > 0 => p.GetPoint3dAt(0), BlockReference b => b.Position, _ => null,
        };

        private static Point3d P(Diem d) => new(d.X, d.Y, 0);
        private static double Rad(double doDo) => doDo * Math.PI / 180;

        public void Duong(string lop, Diem dau, Diem cuoi) => Them(new Line(P(dau), P(cuoi)) { Layer = Lop(lop) });

        public void DaTuyen(string lop, IReadOnlyList<Diem> dinh, bool kin)
        {
            var pl = new Polyline(dinh.Count);
            for (int i = 0; i < dinh.Count; i++) pl.AddVertexAt(i, new Point2d(dinh[i].X, dinh[i].Y), 0, 0, 0);
            pl.Closed = kin;
            pl.Layer = Lop(lop);
            Them(pl);
        }

        public void Tron(string lop, Diem tam, double banKinh) => Them(new Circle(P(tam), Vector3d.ZAxis, banKinh) { Layer = Lop(lop) });

        public void Cung(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi)
            => Them(new Arc(P(tam), banKinh, Rad(gocDau), Rad(gocCuoi)) { Layer = Lop(lop) });

        public void Chu(string lop, string noiDung, Diem viTri, double chieuCao, double goc, CanLe canLe, string kieuChu)
        {
            var t = new DBText
            {
                TextString = noiDung, Height = chieuCao, Rotation = Rad(goc), TextStyleId = KieuChuId(kieuChu), Layer = Lop(lop),
                WidthFactor = _c.KieuChu.FirstOrDefault(k => k.Ten == kieuChu)?.HeSoRong ?? 1,
            };
            var (ngang, doc) = canLe switch
            {
                CanLe.TraiDuoi => (TextHorizontalMode.TextLeft, TextVerticalMode.TextBottom),
                CanLe.GiuaDuoi => (TextHorizontalMode.TextCenter, TextVerticalMode.TextBottom),
                CanLe.PhaiDuoi => (TextHorizontalMode.TextRight, TextVerticalMode.TextBottom),
                CanLe.TraiGiua => (TextHorizontalMode.TextLeft, TextVerticalMode.TextVerticalMid),
                CanLe.Giua => (TextHorizontalMode.TextCenter, TextVerticalMode.TextVerticalMid),
                CanLe.PhaiGiua => (TextHorizontalMode.TextRight, TextVerticalMode.TextVerticalMid),
                CanLe.TraiTren => (TextHorizontalMode.TextLeft, TextVerticalMode.TextTop),
                CanLe.GiuaTren => (TextHorizontalMode.TextCenter, TextVerticalMode.TextTop),
                _ => (TextHorizontalMode.TextRight, TextVerticalMode.TextTop),
            };
            t.Position = P(viTri);
            t.HorizontalMode = ngang;
            t.VerticalMode = doc;
            t.AlignmentPoint = P(viTri);
            Them(t);
            _chuCanCanLe.Add(t);
        }

        public void KichThuoc(string lop, Diem d1, Diem d2, Diem dd, double goc, string? noiDung, Diem? viTriChu, string kieu)
        {
            var dim = new RotatedDimension(Rad(goc), P(d1), P(d2), P(dd), noiDung ?? "", _dim.TryGetValue(kieu, out var id) ? id : _db.Dimstyle)
            {
                Layer = Lop(lop),
            };
            Them(dim);
            if (viTriChu is Diem vt && _khoiDang == null)
            {
                // Chữ do bộ bố cục đặt: giữ đúng vị trí như DXF (đoạn hẹp đưa chữ ra ngoài).
                dim.UsingDefaultTextPosition = false;
                dim.TextPosition = P(vt);
            }
        }

        public void To(string lop, IReadOnlyList<Diem> bien, MauToMau mau, double tyLeMau)
        {
            // Vật liệu bị cắt: ghép từ mẫu có sẵn của AutoCAD đúng tỷ lệ bản vẽ mẫu, máy không có tệp .pat riêng vẫn vẽ được.
            switch (mau)
            {
                case MauToMau.BeTong:
                    To(lop, bien, MauToMau.GachCheo, MauVatLieu.BuocCheo * tyLeMau);
                    ToMauCoSan(lop, bien, "AR-CONC", MauVatLieu.CoAcBeTong * tyLeMau); return;
                case MauToMau.BeTongLot: ToMauCoSan(lop, bien, "AR-CONC", MauVatLieu.CoAcLot * tyLeMau); return;
                case MauToMau.Cat: ToMauCoSan(lop, bien, "AR-SAND", MauVatLieu.CoAcCat * tyLeMau); return;
                case MauToMau.Dat: ToMauCoSan(lop, bien, "HOUND", MauVatLieu.CoAcDat * tyLeMau, 45); return;
            }
            var h = new Hatch { Layer = Lop(lop) };
            Them(h);
            h.Associative = false;
            switch (mau)
            {
                case MauToMau.Dac: h.SetHatchPattern(HatchPatternType.PreDefined, "SOLID"); break;
                case MauToMau.GachCheo:
                case MauToMau.LuoiCheo:
                    DatUser(h, Rad(45), tyLeMau, mau == MauToMau.LuoiCheo); break;
                case MauToMau.NetDung:
                    DatUser(h, Rad(90), tyLeMau, false); break;
                case MauToMau.NetNgang:
                    DatUser(h, 0, tyLeMau, false); break;
                default:
                    // Gạch xây mặt đứng: mẫu AR-B816 (hàng cao 8" = 203,2 đơn vị) phóng để một hàng cao đúng tyLeMau.
                    // Gán mẫu trước rồi mới gán tỷ lệ, gán lại mẫu để AutoCAD dựng lại nét theo tỷ lệ (thử trên AutoCAD 2023).
                    h.SetHatchPattern(HatchPatternType.PreDefined, "AR-B816");
                    h.PatternScale = HeSoDonVi(h, "AR-B816") * tyLeMau / 203.2;
                    h.SetHatchPattern(HatchPatternType.PreDefined, "AR-B816"); break;
            }
            DongBien(h, bien);
        }

        public void ToMauRieng(string lop, IReadOnlyList<Diem> bien, (byte R, byte G, byte B) mau)
        {
            if (InDenTrang) { if (!MauMatNgoai.LaLopNen(lop)) To(lop, bien, MauToMau.Dac, 1); return; }
            var h = new Hatch { Layer = Lop(lop), Color = Autodesk.AutoCAD.Colors.Color.FromRgb(mau.R, mau.G, mau.B) };
            Them(h);
            h.Associative = false;
            h.SetHatchPattern(HatchPatternType.PreDefined, "SOLID");
            DongBien(h, bien);
        }

        private void ToMauCoSan(string lop, IReadOnlyList<Diem> bien, string ten, double tyLe, double goc = 0)
        {
            var h = new Hatch { Layer = Lop(lop) };
            Them(h);
            h.Associative = false;
            h.SetHatchPattern(HatchPatternType.PreDefined, ten);
            h.PatternScale = HeSoDonVi(h, ten) * tyLe;
            h.PatternAngle = Rad(goc);
            h.SetHatchPattern(HatchPatternType.PreDefined, ten);
            DongBien(h, bien);
        }

        /// <summary>Khoảng cách hai nét liền nhau của họ nét đầu tiên trong acadiso.pat.</summary>
        private static readonly Dictionary<string, double> _buocGoc = new() { ["AR-CONC"] = 182.88, ["AR-SAND"] = 48.968, ["HOUND"] = 6.5454, ["AR-B816"] = 203.2 };

        /// <summary>Bản vẽ có MEASUREMENT = 0 nạp mẫu từ acad.pat, nét nhỏ hơn acadiso.pat 25,4 lần: trả về 25,4 để nét ra đúng cỡ, không đặc thành mảng.
        /// Đọc thẳng mẫu vừa nạp nên đúng cả khi máy có tệp .pat riêng; không đọc được thì dựa vào MEASUREMENT.</summary>
        private double HeSoDonVi(Hatch h, string ten)
        {
            if (h.NumberOfPatternDefinitions > 0)
            {
                var d = h.GetPatternDefinitionAt(0);
                double buoc = Math.Sqrt(d.OffsetX * d.OffsetX + d.OffsetY * d.OffsetY);
                if (buoc > 1e-9) return _buocGoc[ten] / buoc > 5 ? 25.4 : 1;
            }
            return _db.Measurement == MeasurementValue.English ? 25.4 : 1;
        }

        private static void DongBien(Hatch h, IReadOnlyList<Diem> bien)
        {
            var pts = new Point2dCollection();
            var phinh = new DoubleCollection();
            foreach (var d in bien) { pts.Add(new Point2d(d.X, d.Y)); phinh.Add(0); }
            if (bien.Count > 0) { pts.Add(new Point2d(bien[0].X, bien[0].Y)); phinh.Add(0); }
            h.AppendLoop(HatchLoopTypes.Outermost, pts, phinh);
            h.EvaluateHatch(true);
        }

        public void Chen(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY)
        {
            var bt = Mo<BlockTable>(_db.BlockTableId);
            if (!bt.Has(tenKhoi)) { NhatKy.Add($"Thiếu định nghĩa block '{tenKhoi}'."); return; }
            Them(new BlockReference(P(viTri), bt[tenKhoi]) { Rotation = Rad(goc), ScaleFactors = new Scale3d(tyLeX, tyLeY, 1), Layer = Lop(lop) });
        }

        public void DinhNghiaThuocTinh(Chu dn)
        {
            var ad = new AttributeDefinition
            {
                Tag = dn.TenThuocTinh, Prompt = dn.TenThuocTinh, TextString = dn.NoiDung, Height = dn.ChieuCao, TextStyleId = KieuChuId(dn.KieuChu), Layer = Lop(dn.Lop),
                WidthFactor = _c.KieuChu.FirstOrDefault(k => k.Ten == dn.KieuChu)?.HeSoRong ?? 1, Position = P(dn.ViTri),
            };
            ad.HorizontalMode = TextHorizontalMode.TextCenter; ad.VerticalMode = TextVerticalMode.TextVerticalMid; ad.AlignmentPoint = P(dn.ViTri);
            Them(ad);
            _chuCanCanLe.Add(ad);
        }

        public void ChenThuocTinh(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY, Chu chu)
        {
            var bt = Mo<BlockTable>(_db.BlockTableId);
            if (!bt.Has(tenKhoi)) { NhatKy.Add($"Thiếu định nghĩa block '{tenKhoi}'."); return; }
            var br = new BlockReference(P(viTri), bt[tenKhoi]) { Rotation = Rad(goc), ScaleFactors = new Scale3d(tyLeX, tyLeY, 1), Layer = Lop(lop) };
            Them(br);
            bool co = false;
            foreach (ObjectId id in Mo<BlockTableRecord>(bt[tenKhoi]))
            {
                if (Mo<DBObject>(id) is not AttributeDefinition ad || ad.Constant) continue;
                var ar = new AttributeReference();
                ar.SetAttributeFromBlock(ad, br.BlockTransform);
                if (string.Equals(ad.Tag, chu.TenThuocTinh, StringComparison.OrdinalIgnoreCase))
                {
                    // Tên trục luôn đọc ngang, đúng tâm vòng tròn dù block xoay cho trục dọc.
                    ar.TextString = chu.NoiDung; ar.Height = chu.ChieuCao; ar.Rotation = Rad(chu.Goc);
                    ar.HorizontalMode = TextHorizontalMode.TextCenter; ar.VerticalMode = TextVerticalMode.TextVerticalMid; ar.AlignmentPoint = P(chu.ViTri);
                    co = true;
                }
                br.AttributeCollection.AppendAttribute(ar);
                ThemMoi(ar);
                _chuCanCanLe.Add(ar);
            }
            // Block có sẵn trong bản vẽ nhưng không có thuộc tính này: ghi tên bằng chữ thường.
            if (!co) Chu(chu.Lop, chu.NoiDung, chu.ViTri, chu.ChieuCao, chu.Goc, chu.CanLe, chu.KieuChu);
        }

        public void KetThuc()
        {
            // Chữ căn lề khác trái-chân: AutoCAD cần tính lại vị trí theo điểm căn.
            var cu = HostApplicationServices.WorkingDatabase;
            try
            {
                HostApplicationServices.WorkingDatabase = _db;
                foreach (var t in _chuCanCanLe) t.AdjustAlignment(_db);
                DonLayoutMacDinh();
            }
            finally { HostApplicationServices.WorkingDatabase = cu; }
        }

        /// <summary>Mẫu _USER: AutoCAD chỉ nhận góc / khoảng sau khi đã có kiểu mẫu, và chỉ dựng lại nét khi gán mẫu lần nữa
        /// (gán góc, khoảng trước SetHatchPattern bị bỏ qua – lỗi thấy khi chạy thử trên AutoCAD 2023).</summary>
        private static void DatUser(Hatch h, double goc, double khoang, bool kep)
        {
            h.SetHatchPattern(HatchPatternType.UserDefined, "_USER");
            h.PatternAngle = goc; h.PatternSpace = khoang; h.PatternDouble = kep;
            h.SetHatchPattern(HatchPatternType.UserDefined, "_USER");
        }
    }
}
