using System;
using System.Collections.Generic;
using System.Linq;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;
using netDxf.Tables;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>
    /// Mặt vẽ netDxf: dịch lệnh của <see cref="TrinhPhatVe"/> sang tài liệu DXF. Dùng chung phần khai báo layer / kiểu nét /
    /// kiểu chữ / kiểu kích thước với <see cref="BoGhiDxf"/> nên tệp DXF ra giống hệt bộ ghi cũ (có test so sánh từng loại thực thể).
    /// </summary>
    public sealed class BeMatDxf : IBeMatVe
    {
        private BoGhiDxf.TaiLieuDxf _tl = null!;
        private readonly DxfVersion _phienBan;
        private Block? _khoiDangVe;
        private string? _khoiDangTen;
        private string _layout = Layout.ModelSpaceName;
        private readonly Dictionary<string, DimensionStyle> _dim = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Block> _ngoai = new(StringComparer.OrdinalIgnoreCase);

        public BeMatDxf(DxfVersion phienBan = DxfVersion.AutoCad2013) { _phienBan = phienBan; }

        public DxfDocument TaiLieu => _tl.Doc;

        public void BatDau(ChuanBanVe chuan, double ltScale) => _tl = BoGhiDxf.TaiLieuDxf.KhoiTao(chuan, _phienBan, ltScale);

        /// <summary>true: layout dùng monochrome.ctb (in đen trắng); false: bảng nét in màu của phần mềm.</summary>
        public bool InDenTrang { get; set; }
        private double _tyLeNet = 1;
        public void TyLeNet(double tyLe) => _tyLeNet = tyLe / _tl.Doc.DrawingVariables.LtScale;

        public string KieuKichThuoc(int tyLe, double? coChu = null)
        {
            var d = _tl.KieuKichThuoc(tyLe, coChu);
            _dim[d.Name] = d;
            return d.Name;
        }

        public bool CoKhoi(string ten) => _tl.Khoi.ContainsKey(ten);

        public void BatDauKhoi(string ten) { _khoiDangTen = ten; _khoiDangVe = new Block(ten); }

        public void ChenKhoiNgoai(NguonKhoiNgoai ng)
        {
            var bn = BoGhiDxf.NapKhoiNgoai(ng, _ngoai, _tl.Doc);
            _khoiDangVe!.Entities.Add(new Insert(bn) { Layer = Layer.Default, Scale = new Vector3(ng.TyLeX, ng.TyLeY, 1) });
        }

        public void KetThucKhoi()
        {
            _tl.Khoi[_khoiDangTen!] = _tl.Doc.Blocks.Add(_khoiDangVe!);
            _khoiDangVe = null; _khoiDangTen = null;
        }

        public void BatDauLayout(string ten, string khoGiay, double rong, double cao)
        {
            var lay = new Layout(ten)
            {
                MinLimit = new Vector2(0, 0), MaxLimit = new Vector2(rong, cao),
                MinExtents = new Vector3(0, 0, 0), MaxExtents = new Vector3(rong, cao, 0),
            };
            lay.PlotSettings.PaperUnits = PlotPaperUnits.Milimeters;
            lay.PlotSettings.PaperSize = new Vector2(rong, cao);
            lay.PlotSettings.PaperSizeName = $"ISO_full_bleed_{khoGiay}_({rong:0.00}_x_{cao:0.00}_MM)";
            lay.PlotSettings.PlotterName = "DWG To PDF.pc3";
            lay.PlotSettings.PlotType = PlotType.LayoutInformation;
            lay.PlotSettings.PaperMargin = new PaperMargin(0, 0, 0, 0);
            lay.PlotSettings.CurrentStyleSheet = BangNetIn.Ten(InDenTrang);
            _tl.Doc.Layouts.Add(lay);
            _layout = ten;
        }

        public void KhungNhin(Diem tamGiay, double rongGiay, double caoGiay, Diem tamModel, double caoModel, string lop)
        {
            var lopVp = _tl.LayLop(lop);
            lopVp.Plot = false;
            lopVp.Color = new AciColor(8);
            Them(new Viewport
            {
                Center = new Vector3(tamGiay.X, tamGiay.Y, 0), Width = rongGiay, Height = caoGiay,
                ViewCenter = new Vector2(tamModel.X, tamModel.Y), ViewHeight = caoModel, Layer = lopVp,
            });
        }

        public void VeModel() => _layout = Layout.ModelSpaceName;

        private Layer Lop(string ten) => _khoiDangVe != null && ten == "0" ? Layer.Default : _tl.LayLop(ten);

        private void Them(EntityObject e)
        {
            e.LinetypeScale = _tyLeNet;
            if (_khoiDangVe != null) { _khoiDangVe.Entities.Add(e); return; }
            _tl.Doc.Entities.ActiveLayout = _layout;
            _tl.Doc.Entities.Add(e);
            _tl.Doc.Entities.ActiveLayout = Layout.ModelSpaceName;
        }

        private static Vector2 V(Diem d) => new(d.X, d.Y);

        public void Duong(string lop, Diem dau, Diem cuoi) => Them(new Line(V(dau), V(cuoi)) { Layer = Lop(lop) });
        public void DaTuyen(string lop, IReadOnlyList<Diem> dinh, bool kin) => Them(new Polyline2D(dinh.Select(V), kin) { Layer = Lop(lop) });
        public void Tron(string lop, Diem tam, double banKinh) => Them(new Circle(V(tam), banKinh) { Layer = Lop(lop) });
        public void Cung(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi) => Them(new Arc(V(tam), banKinh, gocDau, gocCuoi) { Layer = Lop(lop) });

        public void Chu(string lop, string noiDung, Diem viTri, double chieuCao, double goc, CanLe canLe, string kieuChu)
            => Them(new Text(noiDung, V(viTri), chieuCao, _tl.LayKieuChu(kieuChu)) { Layer = Lop(lop), Rotation = goc, Alignment = BoGhiDxf.DoiCanLeCong(canLe) });

        public void KichThuoc(string lop, Diem diem1, Diem diem2, Diem diemDuong, double goc, string? noiDung, Diem? viTriChu, string kieuKichThuoc)
        {
            var dl = new LinearDimension(V(diem1), V(diem2), 0, goc, _dim[kieuKichThuoc]) { Layer = Lop(lop) };
            dl.SetDimensionLinePosition(V(diemDuong));
            if (noiDung != null) dl.UserText = noiDung;
            dl.Update();
            Them(dl);
            if (_khoiDangVe == null && viTriChu is Diem vt) BoGhiDxf.DatChuKichThuocCong(dl, vt);
        }

        public void To(string lop, IReadOnlyList<Diem> bien, MauToMau mau, double tyLeMau)
            => Them(BoGhiDxf.TaoHatch(new ToMau(lop, bien, mau) { TyLeMau = tyLeMau }, Lop(lop), V));

        public void ToMauRieng(string lop, IReadOnlyList<Diem> bien, (byte R, byte G, byte B) mau)
        {
            if (!InDenTrang) Them(BoGhiDxf.TaoHatch(new ToMau(lop, bien, MauToMau.Dac) { MauRieng = mau }, Lop(lop), V));
            else if (!MauMatNgoai.LaLopNen(lop)) To(lop, bien, MauToMau.Dac, 1);
        }

        public void Chen(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY)
        {
            if (_tl.Khoi.TryGetValue(tenKhoi, out var b))
                Them(new Insert(b, V(viTri)) { Layer = Lop(lop), Rotation = goc, Scale = new Vector3(tyLeX, tyLeY, 1) });
        }

        public void DinhNghiaThuocTinh(Chu dn) => _khoiDangVe!.AttributeDefinitions.Add(BoGhiDxf.TaoDinhNghiaThuocTinh(dn, _tl));

        public void ChenThuocTinh(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY, Chu chu)
        {
            if (!_tl.Khoi.TryGetValue(tenKhoi, out var b)) return;
            var ins = new Insert(b, V(viTri)) { Layer = Lop(lop), Rotation = goc, Scale = new Vector3(tyLeX, tyLeY, 1) };
            BoGhiDxf.GanThuocTinh(ins, chu, chu.ViTri);
            Them(ins);
        }

        public void KetThuc() { }
    }
}
