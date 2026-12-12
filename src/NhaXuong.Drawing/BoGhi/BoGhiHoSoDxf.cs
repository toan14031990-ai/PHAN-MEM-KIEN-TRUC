using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;
using netDxf.Tables;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>Ghi bộ hồ sơ ra DXF theo cách làm của AutoCAD: hình vẽ ở model space đúng kích thước thật (mỗi hình một vùng riêng),
    /// mỗi tờ là một layout khổ giấy thật (khung, khung tên ở paper space) với viewport đúng tỷ lệ nhìn vào hình.
    /// Mặc định mỗi tờ một tệp; <c>gop</c> = true thì một tệp nhiều layout.</summary>
    public sealed class BoGhiHoSoDxf
    {
        public DxfVersion PhienBan { get; set; } = DxfVersion.AutoCad2013;
        public const string LopKhungNhin = "KT-VIEWPORT";
        /// <summary>Khoảng hở giữa các hình đặt trong model space (mm thật).</summary>
        public double KhoangCachModel { get; set; } = 20000;

        /// <summary>Ghi; trả về danh sách tệp đã tạo. <paramref name="duongDan"/>: tên tệp (gộp) hoặc thư mục (mỗi tờ một tệp, tên theo ký hiệu tờ).</summary>
        public List<string> Ghi(BoHoSo bo, ChuanBanVe chuan, string duongDan, bool gop, string tenGoc = "")
        {
            var kq = new List<string>();
            if (gop)
            {
                var tl = BoGhiDxf.TaiLieuDxf.KhoiTao(chuan, PhienBan, 1);
                double x = 0;
                var daDat = new Dictionary<ToBanVe, Diem>();
                foreach (var t in bo.To) ThemTo(tl, t, chuan, daDat, ref x);
                var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
                if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
                tl.Doc.Save(duongDan);
                kq.Add(duongDan);
                return kq;
            }
            Directory.CreateDirectory(duongDan);
            int i = 0;
            foreach (var t in bo.To)
            {
                var tl = BoGhiDxf.TaiLieuDxf.KhoiTao(chuan, PhienBan, 1);
                double x = 0;
                ThemTo(tl, t, chuan, new Dictionary<ToBanVe, Diem>(), ref x);
                string ten = $"{(tenGoc == "" ? "" : tenGoc + "_")}{i:00}_{(t.KyHieu == "" ? "BIA" : t.KyHieu)}.dxf";
                var p = Path.Combine(duongDan, ten);
                tl.Doc.Save(p);
                kq.Add(p);
                i++;
            }
            return kq;
        }

        private static string TenLayout(ToHoSo t) => t.KyHieu == "" ? "BIA" : t.KyHieu;

        private void ThemTo(BoGhiDxf.TaiLieuDxf tl, ToHoSo t, ChuanBanVe chuan, Dictionary<ToBanVe, Diem> daDat, ref double x)
        {
            var doc = tl.Doc;
            // Hình ở model space: mỗi nguồn một lần, đặt nối tiếp theo trục X.
            foreach (var kn in t.KhungNhin)
            {
                if (daDat.ContainsKey(kn.Nguon)) continue;
                var n = kn.Nguon;
                var dich = new Diem(x - n.GocGiay.X, -n.GocGiay.Y);
                daDat[n] = dich;
                tl.ThemKhoi(n);
                var dim = tl.KieuKichThuoc(n.TyLe);
                foreach (var e in n.ThucThe) tl.ThemThucThe(e, dim, dich, null);
                x += n.RongGiay * n.TyLe + KhoangCachModel;
            }

            // Layout khổ giấy thật
            string ten = TenLayout(t);
            var lay = new Layout(ten)
            {
                MinLimit = new Vector2(0, 0), MaxLimit = new Vector2(t.Giay.RongGiay, t.Giay.CaoGiay),
                MinExtents = new Vector3(0, 0, 0), MaxExtents = new Vector3(t.Giay.RongGiay, t.Giay.CaoGiay, 0),
            };
            lay.PlotSettings.PaperUnits = PlotPaperUnits.Milimeters;
            lay.PlotSettings.PaperSize = new Vector2(t.Giay.RongGiay, t.Giay.CaoGiay);
            lay.PlotSettings.PaperSizeName = $"ISO_full_bleed_{t.Giay.KhoGiay}_({t.Giay.RongGiay:0.00}_x_{t.Giay.CaoGiay:0.00}_MM)";
            lay.PlotSettings.PlotterName = "DWG To PDF.pc3";
            lay.PlotSettings.PlotType = PlotType.LayoutInformation;
            lay.PlotSettings.PaperMargin = new PaperMargin(0, 0, 0, 0);
            lay.PlotSettings.CurrentStyleSheet = "monochrome.ctb";
            doc.Layouts.Add(lay);

            tl.ThemKhoi(t.Giay);
            var dimGiay = tl.KieuKichThuoc(1);
            foreach (var e in t.Giay.ThucThe) tl.ThemThucThe(e, dimGiay, new Diem(0, 0), ten);

            var lopVp = tl.LayLop(LopKhungNhin);
            lopVp.Plot = false;
            lopVp.Color = new AciColor(8);
            doc.Entities.ActiveLayout = ten;
            foreach (var kn in t.KhungNhin)
            {
                var dich = daDat[kn.Nguon];
                var vm = kn.VungMoHinh;
                var vp = new Viewport
                {
                    Center = new Vector3(kn.ViTri.Tam.X, kn.ViTri.Tam.Y, 0),
                    Width = kn.ViTri.Rong,
                    Height = kn.ViTri.Cao,
                    ViewCenter = new Vector2(vm.Tam.X + dich.X, vm.Tam.Y + dich.Y),
                    ViewHeight = vm.Cao,
                    Layer = lopVp,
                };
                doc.Entities.Add(vp);
            }
            doc.Entities.ActiveLayout = Layout.ModelSpaceName;
        }
    }
}
