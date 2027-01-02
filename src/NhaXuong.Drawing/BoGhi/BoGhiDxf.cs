using System;
using System.Collections.Generic;
using System.Linq;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using TG = NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>Ghi tờ bản vẽ trung gian ra tệp DXF (AutoCAD 2013) bằng netDxf. Đơn vị mm.</summary>
    public sealed class BoGhiDxf : IBoGhiBanVe
    {
        public DxfVersion PhienBan { get; set; } = DxfVersion.AutoCad2013;

        public void Ghi(ToBanVe to, ChuanBanVe chuan, string duongDan)
        {
            var doc = TaoTaiLieu(to, chuan);
            // Mở tệp thấy trọn tờ (khung giấy trong model space theo tỷ lệ), không mở vào một góc phóng to.
            double w = to.RongGiay * to.TyLe, h = to.CaoGiay * to.TyLe;
            if (w > 0 && h > 0)
            {
                doc.Viewport.ViewCenter = new Vector2(to.GocGiay.X + w / 2, to.GocGiay.Y + h / 2);
                doc.Viewport.ViewHeight = Math.Max(h, w / 1.6) * 1.05;
                doc.Viewport.ViewAspectRatio = 1.6;
            }
            doc.Save(duongDan);
        }

        public DxfDocument TaoTaiLieu(ToBanVe to, ChuanBanVe chuan)
        {
            var tl = TaiLieuDxf.KhoiTao(chuan, PhienBan, to.TyLe);
            tl.ThemKhoi(to);
            var dim = tl.KieuKichThuoc(to.TyLe, to.CoChuKichThuoc);
            foreach (var t in to.ThucThe) tl.ThemThucThe(t, dim, new Diem(0, 0), null, tl.TyLeNet(to));
            return tl.Doc;
        }

        /// <summary>Khoảng hở giữa các tờ khi gộp vào một tệp, mm thật.</summary>
        public const double KheTo = 10000;

        /// <summary>
        /// Vị trí các tờ trong tệp gộp: mỗi phần tử của <paramref name="hang"/> là một hàng, các tờ trong hàng nối nhau theo X, hàng sau nằm dưới hàng trước.
        /// Tờ đầu tiên không dời, nên giao trục 1-A của nó vẫn ở gốc toạ độ.
        /// </summary>
        public static List<(ToBanVe To, Diem Dich)> XepGop(IReadOnlyList<IReadOnlyList<ToBanVe>> hang)
        {
            var kq = new List<(ToBanVe, Diem)>();
            var dau = hang.SelectMany(h => h).First();
            double y = dau.GocGiay.Y + dau.CaoGiay * dau.TyLe;
            foreach (var h in hang.Where(h => h.Count > 0))
            {
                double x = dau.GocGiay.X, cao = h.Max(t => t.CaoGiay * t.TyLe);
                foreach (var t in h)
                {
                    // Canh mép trên các tờ cùng hàng.
                    kq.Add((t, new Diem(x - t.GocGiay.X, y - t.CaoGiay * t.TyLe - t.GocGiay.Y)));
                    x += t.RongGiay * t.TyLe + KheTo;
                }
                y -= cao + KheTo;
            }
            return kq;
        }

        /// <summary>Ghi nhiều tờ vào một tệp DXF, tất cả ở model space đúng kích thước thật.</summary>
        public void GhiGop(IReadOnlyList<IReadOnlyList<ToBanVe>> hang, ChuanBanVe chuan, string duongDan) => TaoTaiLieuGop(hang, chuan).Save(duongDan);

        public DxfDocument TaoTaiLieuGop(IReadOnlyList<IReadOnlyList<ToBanVe>> hang, ChuanBanVe chuan)
        {
            var ds = XepGop(hang);
            double lt = ds[0].To.TyLe;
            var tl = TaiLieuDxf.KhoiTao(chuan, PhienBan, lt);
            foreach (var (to, dich) in ds)
            {
                tl.ThemKhoi(to);
                var dim = tl.KieuKichThuoc(to.TyLe, to.CoChuKichThuoc);
                foreach (var t in to.ThucThe) tl.ThemThucThe(t, dim, dich, null, tl.TyLeNet(to));
            }
            double x0 = ds.Min(d => d.To.GocGiay.X + d.Dich.X), y0 = ds.Min(d => d.To.GocGiay.Y + d.Dich.Y);
            double w = ds.Max(d => d.To.GocGiay.X + d.Dich.X + d.To.RongGiay * d.To.TyLe) - x0, h = ds.Max(d => d.To.GocGiay.Y + d.Dich.Y + d.To.CaoGiay * d.To.TyLe) - y0;
            tl.Doc.Viewport.ViewCenter = new Vector2(x0 + w / 2, y0 + h / 2);
            tl.Doc.Viewport.ViewHeight = Math.Max(h, w / 1.6) * 1.05;
            tl.Doc.Viewport.ViewAspectRatio = 1.6;
            return tl.Doc;
        }

        /// <summary>Tài liệu DXF đang dựng: layer, kiểu nét, kiểu chữ, kiểu kích thước theo tỷ lệ, block. Dùng chung cho tờ đơn và bộ hồ sơ.</summary>
        internal sealed class TaiLieuDxf
        {
            public DxfDocument Doc { get; private set; } = null!;
            private ChuanBanVe _c = null!;
            private readonly Dictionary<string, Layer> _lop = new(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, TextStyle> _kieuChu = new(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<(int, double), DimensionStyle> _dim = new();
            public Dictionary<string, Block> Khoi { get; } = new();
            private readonly Dictionary<string, Block> _ngoai = new(StringComparer.OrdinalIgnoreCase);

            /// <summary>In đen trắng: bỏ nền màu vật liệu.</summary>
            public bool InDenTrang { get; set; }

            public static TaiLieuDxf KhoiTao(ChuanBanVe chuan, DxfVersion phienBan, double ltScale)
            {
                var tl = new TaiLieuDxf { _c = chuan };
                var doc = new DxfDocument(phienBan) { BuildDimensionBlocks = true };
                tl.Doc = doc;
                doc.DrawingVariables.InsUnits = netDxf.Units.DrawingUnits.Millimeters;
                doc.DrawingVariables.LtScale = ltScale;
                doc.DrawingVariables.LwDisplay = false;
                var kieuNet = new Dictionary<string, Linetype>(StringComparer.OrdinalIgnoreCase) { ["Continuous"] = Linetype.Continuous };
                foreach (var kn in chuan.KieuNet)
                {
                    var lt = new Linetype(kn.Ten, kn.Doan.Select(d => (LinetypeSegment)new LinetypeSimpleSegment(d)), kn.MoTa);
                    kieuNet[kn.Ten] = lt;
                    doc.Linetypes.Add(lt);
                }
                // Tên lớp xuất theo chuẩn công ty: nhiều lớp logic có thể chung một lớp DXF (lớp đầu tiên quyết định màu, nét, độ dày).
                var theoTenGhi = new Dictionary<string, Layer>(StringComparer.OrdinalIgnoreCase);
                foreach (var l in chuan.Layer)
                {
                    if (!theoTenGhi.TryGetValue(l.TenGhi, out var layer))
                    {
                        layer = doc.Layers.Add(new Layer(l.TenGhi)
                        {
                            Color = new AciColor(l.Mau),
                            Linetype = kieuNet.TryGetValue(l.KieuNet, out var lt) ? lt : Linetype.Continuous,
                            Lineweight = (Lineweight)l.NetIn,
                            Description = l.MoTa,
                        });
                        theoTenGhi[l.TenGhi] = layer;
                    }
                    tl._lop[l.Ten] = layer;
                }
                var kieuTheoTen = new Dictionary<string, TextStyle>(StringComparer.OrdinalIgnoreCase);
                foreach (var kc in chuan.KieuChu)
                {
                    if (!kieuTheoTen.TryGetValue(kc.TenGhi, out var ts))
                        kieuTheoTen[kc.TenGhi] = ts = doc.TextStyles.Add(kc.HoPhong != "" ? new TextStyle(kc.TenGhi, kc.HoPhong, netDxf.Tables.FontStyle.Regular) { WidthFactor = kc.HeSoRong } : new TextStyle(kc.TenGhi, kc.Font) { WidthFactor = kc.HeSoRong });
                    tl._kieuChu[kc.Ten] = ts;
                }
                return tl;
            }

            public Layer LayLop(string ten)
            {
                if (!_lop.TryGetValue(ten, out var l)) { l = Doc.Layers.Add(new Layer(ten)); _lop[ten] = l; }
                return l;
            }

            public TextStyle LayKieuChu(string ten) => _kieuChu.TryGetValue(ten, out var t) ? t : _kieuChu.Values.First();

            /// <summary>Kiểu kích thước cho tỷ lệ 1:<paramref name="tyLe"/> (DIMSCALE = mẫu số). Bộ hồ sơ có nhiều tỷ lệ nên mỗi tỷ lệ một kiểu: NX_KT, NX_KT_200…</summary>
            public DimensionStyle KieuKichThuoc(int tyLe, double? coChu = null)
            {
                var kt = _c.KichThuoc; double co = coChu ?? _c.CoChu.KichThuoc;
                if (_dim.TryGetValue((tyLe, co), out var d)) return d;
                string ten = !string.IsNullOrWhiteSpace(kt.MauTenTheoTyLe) ? string.Format(System.Globalization.CultureInfo.InvariantCulture, kt.MauTenTheoTyLe, tyLe)
                    : _dim.Count == 0 ? kt.Ten : $"{kt.Ten}_{tyLe}";
                if (Doc.DimensionStyles.Contains(ten)) ten += "-" + co.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture); // cùng tỷ lệ, khác cỡ chữ (khác khổ giấy)
                var ds = new DimensionStyle(ten)
                {
                    TextStyle = LayKieuChu("NX_DIM"),
                    TextHeight = co,
                    ArrowSize = kt.CoMuiTen,
                    DimArrow1 = LayMuiTen(kt.MuiTen),
                    DimArrow2 = LayMuiTen(kt.MuiTen),
                    DimLineExtend = kt.VuotDuongGong,
                    ExtLineExtend = kt.VuotDuongGong,
                    ExtLineOffset = 0,
                    TextOffset = kt.KhoangCachChu,
                    DimScaleOverall = tyLe,
                    LengthPrecision = 0,
                    FitTextMove = DimensionStyleFitTextMove.OverDimLineWithoutLeader,
                    FitDimLineForce = true,
                    DimLineColor = kt.MauDuong > 0 ? new AciColor(kt.MauDuong) : AciColor.ByLayer,
                    ExtLineColor = kt.MauDuong > 0 ? new AciColor(kt.MauDuong) : AciColor.ByLayer,
                    TextColor = kt.MauChu > 0 ? new AciColor(kt.MauChu) : AciColor.ByLayer,
                    TextVerticalPlacement = DimensionStyleTextVerticalPlacement.Above,
                };
                if (kt.DuongGongCoDinh > 0) { ds.ExtLineFixed = true; ds.ExtLineFixedLength = kt.DuongGongCoDinh; }
                d = Doc.DimensionStyles.Add(ds);
                _dim[(tyLe, co)] = d;
                return d;
            }

            /// <summary>Tỷ lệ kiểu nét gán cho từng đối tượng của tờ, để nét đứt dài đúng số mm trên giấy ở tỷ lệ của tờ, cả ở tab Model lẫn trên layout.</summary>
            public double TyLeNet(ToBanVe to) => to.TyLe / Doc.DrawingVariables.LtScale;

            /// <summary>Thêm các block của tờ (block trùng tên đã có thì giữ block đầu tiên).</summary>
            public void ThemKhoi(ToBanVe to)
            {
                var dim = KieuKichThuoc(to.TyLe, to.CoChuKichThuoc);
                foreach (var kv in to.Khoi)
                {
                    if (Khoi.ContainsKey(kv.Key)) continue;
                    var b = new Block(kv.Key);
                    if (kv.Value.NguonNgoai is NguonKhoiNgoai ng)
                    {
                        var bn = NapKhoiNgoai(ng, _ngoai, Doc);
                        b.Entities.Add(new Insert(bn) { Layer = Layer.Default, Scale = new Vector3(ng.TyLeX, ng.TyLeY, 1) });
                    }
                    else
                        foreach (var t in kv.Value.ThucThe)
                            foreach (var e in Doi(t, this, dim, true, new Diem(0, 0))) { e.LinetypeScale = TyLeNet(to); b.Entities.Add(e); }
                    if (kv.Value.DinhNghiaThuocTinh is TG.Chu dn) b.AttributeDefinitions.Add(TaoDinhNghiaThuocTinh(dn, this));
                    Khoi[kv.Key] = Doc.Blocks.Add(b);
                }
            }

            /// <summary>Thêm thực thể vào layout đang chọn, dời một đoạn <paramref name="dich"/> (đặt các hình khác nhau ở các vùng khác nhau của model space);
            /// <paramref name="tyLeNet"/>: tỷ lệ kiểu nét của đối tượng, lấy từ <see cref="TyLeNet"/>.</summary>
            public void ThemThucThe(ThucThe t, DimensionStyle dim, Diem dich, string? layout, double tyLeNet)
            {
                foreach (var e in Doi(t, this, dim, false, dich))
                {
                    e.LinetypeScale = tyLeNet;
                    Doc.Entities.ActiveLayout = layout ?? netDxf.Objects.Layout.ModelSpaceName;
                    Doc.Entities.Add(e);
                    if (e is LinearDimension dl && t is KichThuocThang k && k.ViTriChu is Diem vt)
                        DatChuKichThuoc(dl, vt + dich);
                }
            }
        }

        /// <summary>netDxf luôn dựng chữ kích thước ở giữa đường kích thước; đặt lại chữ trong block theo vị trí bộ bố cục đã tính
        /// và đánh dấu "chữ do người dùng đặt" để AutoCAD giữ vị trí khi cập nhật kích thước.</summary>
        internal static void DatChuKichThuocCong(LinearDimension dl, Diem vt) => DatChuKichThuoc(dl, vt);

        private static void DatChuKichThuoc(LinearDimension dl, Diem vt)
        {
            var chu = dl.Block?.Entities.OfType<MText>().FirstOrDefault();
            if (chu != null)
            {
                chu.AttachmentPoint = MTextAttachmentPoint.MiddleCenter;
                chu.Position = new Vector3(vt.X, vt.Y, 0);
            }
            dl.TextReferencePoint = V(vt);
        }

        /// <summary>Nạp block từ DXF thư viện (một lần cho mỗi tệp/tên), sao chép thực thể vào block mới cùng tên trong bản vẽ.</summary>
        internal static Block NapKhoiNgoai(NguonKhoiNgoai ng, Dictionary<string, Block> daNap, DxfDocument dich)
        {
            string khoa = ng.TepDxf + "|" + ng.TenKhoi;
            if (daNap.TryGetValue(khoa, out var b)) return b;
            var nguon = DxfDocument.Load(ng.TepDxf) ?? throw new InvalidOperationException($"Không đọc được tệp block '{ng.TepDxf}'.");
            IEnumerable<EntityObject> ds;
            string ten;
            if (!string.IsNullOrEmpty(ng.TenKhoi))
            {
                var bk = nguon.Blocks[ng.TenKhoi] ?? throw new InvalidOperationException($"Tệp '{ng.TepDxf}' không có block '{ng.TenKhoi}'.");
                ds = bk.Entities; ten = "TV_" + ng.TenKhoi;
            }
            else { ds = nguon.Entities.All; ten = "TV_" + System.IO.Path.GetFileNameWithoutExtension(ng.TepDxf); }
            var moi = new Block(ten);
            foreach (var e in ds)
                if (e.Clone() is EntityObject c) { c.Layer = Layer.Default; moi.Entities.Add(c); }
            b = dich.Blocks.Add(moi);
            daNap[khoa] = b;
            return b;
        }

        private static Block LayMuiTen(string ten) => ten switch
        {
            "ArchitecturalTick" => DimensionArrowhead.ArchitecturalTick,
            "Oblique" => DimensionArrowhead.Oblique,
            "Dot" => DimensionArrowhead.DotSmall,
            _ => DimensionArrowhead.Closed,
        };

        private static IEnumerable<EntityObject> Doi(ThucThe t, TaiLieuDxf tl, DimensionStyle dim, bool laTrongKhoi, Diem o)
        {
            Func<string, Layer> lop = tl.LayLop;
            Func<string, TextStyle> kieuChu = tl.LayKieuChu;
            var khoi = tl.Khoi;
            Vector2 V(Diem d) => new(d.X + o.X, d.Y + o.Y);
            var layer = laTrongKhoi ? Layer.Default : lop(t.Lop);
            if (laTrongKhoi && t.Lop != "0") layer = lop(t.Lop);
            switch (t)
            {
                case DuongThang d:
                    yield return new Line(V(d.Dau), V(d.Cuoi)) { Layer = layer };
                    break;
                case DaTuyen p:
                    yield return new Polyline2D(p.Dinh.Select(V), p.Kin) { Layer = layer };
                    break;
                case DuongTron c:
                    yield return new Circle(V(c.Tam), c.BanKinh) { Layer = layer };
                    break;
                case CungTron a:
                    yield return new Arc(V(a.Tam), a.BanKinh, a.GocDau, a.GocCuoi) { Layer = layer };
                    break;
                case TG.Chu { TenThuocTinh: not null }: break; // đã ghi cùng block
                case TG.Chu c:
                    yield return new Text(c.NoiDung, V(c.ViTri), c.ChieuCao, kieuChu(c.KieuChu))
                    {
                        Layer = layer,
                        Rotation = c.Goc,
                        Alignment = DoiCanLe(c.CanLe),
                    };
                    break;
                case KichThuocThang k:
                {
                    var dl = new LinearDimension(V(k.Diem1), V(k.Diem2), 0, k.Goc, dim) { Layer = layer };
                    dl.SetDimensionLinePosition(V(k.DiemDuongKichThuoc));
                    if (k.NoiDungChu != null) dl.UserText = k.NoiDungChu.Replace("×", "x");
                    dl.Update();
                    yield return dl;
                    break;
                }
                case ToMau { MauRieng: not null } h when tl.InDenTrang:
                    if (!MauMatNgoai.LaLopNen(h.Lop)) yield return TaoHatch(new ToMau(h.Lop, h.Bien, h.Mau) { TyLeMau = h.TyLeMau }, layer, V);
                    break;
                case ToMau h:
                    yield return TaoHatch(h, layer, V);
                    break;
                case ChenKhoi ck:
                    if (khoi.TryGetValue(ck.TenKhoi, out var b))
                    {
                        var ins = new Insert(b, V(ck.ViTri)) { Layer = layer, Rotation = ck.Goc, Scale = new Vector3(ck.TyLe * (ck.LatX ? -1 : 1), ck.TyLe * (ck.LatY ? -1 : 1), 1) };
                        if (ck.ThuocTinh is TG.Chu tt) GanThuocTinh(ins, tt, tt.ViTri + o);
                        yield return ins;
                    }
                    break;
            }
        }

        private static Vector2 V(Diem d) => new(d.X, d.Y);

        internal static AttributeDefinition TaoDinhNghiaThuocTinh(TG.Chu dn, TaiLieuDxf tl) =>
            new(dn.TenThuocTinh!, dn.ChieuCao, tl.LayKieuChu(dn.KieuChu))
            {
                Prompt = dn.TenThuocTinh, Value = dn.NoiDung, Position = new Vector3(dn.ViTri.X, dn.ViTri.Y, 0), Alignment = DoiCanLe(dn.CanLe), Layer = tl.LayLop(dn.Lop),
            };

        /// <summary>Ghi giá trị thuộc tính của block đã chèn: chữ luôn nằm đúng chỗ, đọc ngang dù block xoay.</summary>
        internal static void GanThuocTinh(Insert ins, TG.Chu c, Diem viTri)
        {
            foreach (var a in ins.Attributes.Where(a => a.Tag == c.TenThuocTinh))
            {
                a.Value = c.NoiDung; a.Position = new Vector3(viTri.X, viTri.Y, 0); a.Height = c.ChieuCao; a.Rotation = c.Goc; a.Alignment = DoiCanLe(c.CanLe);
            }
        }

        /// <summary>Hatch theo mẫu tô của lớp trung gian (dùng chung cho bộ ghi và mặt vẽ DXF).</summary>
        internal static Hatch TaoHatch(ToMau h, Layer layer, Func<Diem, Vector2> V)
        {
            var bien = new Polyline2D(h.Bien.Select(V), true);
            var mau = h.Mau switch
            {
                MauToMau.Dac => HatchPattern.Solid,
                MauToMau.GachCheo or MauToMau.LuoiCheo => MauNet(h.Mau == MauToMau.LuoiCheo),
                _ when MauVatLieu.Co(h.Mau) => MauVatLieuDxf(h.Mau),
                _ => MauMatDung(h.Mau),
            };
            if (h.Mau is MauToMau.GachCheo or MauToMau.LuoiCheo) mau.Angle = 45;
            if (h.Mau != MauToMau.Dac) mau.Scale = h.TyLeMau;
            var kq = new Hatch(mau, new[] { new HatchBoundaryPath(new EntityObject[] { bien }) }, false) { Layer = layer };
            if (h.MauRieng is { } m) kq.Color = new AciColor(m.R, m.G, m.B);
            return kq;
        }

        /// <summary>Mẫu nét song song khoảng cách 1 đơn vị (nhân Scale); lưới thì thêm họ nét vuông góc.</summary>
        private static HatchPattern MauNet(bool luoi)
        {
            var ds = new List<HatchPatternLineDefinition> { new() { Angle = 0, Origin = Vector2.Zero, Delta = new Vector2(0, 1) } };
            if (luoi) ds.Add(new HatchPatternLineDefinition { Angle = 90, Origin = Vector2.Zero, Delta = new Vector2(0, 1) });
            return new HatchPattern(luoi ? "NX_LUOI" : "NX_GACH", ds, luoi ? "Lưới chéo" : "Gạch chéo") { Type = HatchType.Custom };
        }

        private static HatchPattern MauVatLieuDxf(MauToMau m)
        {
            var (ten, net) = MauVatLieu.Mau(m);
            var ds = new List<HatchPatternLineDefinition>();
            foreach (var n in net)
            {
                var l = new HatchPatternLineDefinition { Angle = n[0], Origin = new Vector2(n[1], n[2]), Delta = new Vector2(n[3], n[4]) };
                for (int i = 5; i < n.Length; i++) l.DashPattern.Add(n[i]);
                ds.Add(l);
            }
            return new HatchPattern(ten, ds, ten) { Type = HatchType.Custom };
        }

        /// <summary>Mẫu mặt đứng: nét đứng / nét ngang cách 1 đơn vị; gạch xây hàng cao 1, viên dài 2, so le nửa viên.</summary>
        private static HatchPattern MauMatDung(MauToMau m)
        {
            var ds = new List<HatchPatternLineDefinition>();
            string ten;
            switch (m)
            {
                case MauToMau.NetDung: ds.Add(new() { Angle = 90, Origin = Vector2.Zero, Delta = new Vector2(0, 1) }); ten = "NX_TON"; break;
                case MauToMau.NetNgang: ds.Add(new() { Angle = 0, Origin = Vector2.Zero, Delta = new Vector2(0, 1) }); ten = "NX_PANEL"; break;
                default:
                    ds.Add(new() { Angle = 0, Origin = Vector2.Zero, Delta = new Vector2(0, 1) });
                    var dung = new HatchPatternLineDefinition { Angle = 90, Origin = Vector2.Zero, Delta = new Vector2(1, 1) };
                    dung.DashPattern.Add(1); dung.DashPattern.Add(-1);
                    ds.Add(dung);
                    ten = "NX_GACHXAY"; break;
            }
            return new HatchPattern(ten, ds, ten) { Type = HatchType.Custom };
        }

        internal static TextAlignment DoiCanLeCong(CanLe c) => DoiCanLe(c);

        private static TextAlignment DoiCanLe(CanLe c) => c switch
        {
            CanLe.TraiDuoi => TextAlignment.BottomLeft,
            CanLe.GiuaDuoi => TextAlignment.BottomCenter,
            CanLe.PhaiDuoi => TextAlignment.BottomRight,
            CanLe.TraiGiua => TextAlignment.MiddleLeft,
            CanLe.Giua => TextAlignment.MiddleCenter,
            CanLe.PhaiGiua => TextAlignment.MiddleRight,
            CanLe.TraiTren => TextAlignment.TopLeft,
            CanLe.GiuaTren => TextAlignment.TopCenter,
            CanLe.PhaiTren => TextAlignment.TopRight,
            _ => TextAlignment.BottomLeft,
        };
    }
}
