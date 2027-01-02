using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
        /// <summary>true: layout dùng monochrome.ctb (in đen trắng); false: bảng nét in màu của phần mềm.</summary>
        public bool InDenTrang { get; set; }
        public const string LopKhungNhin = "KT-VIEWPORT";
        /// <summary>Khoảng hở giữa các hình đặt trong model space (mm thật).</summary>
        public double KhoangCachModel { get; set; } = 20000;

        /// <summary>Ghi; trả về danh sách tệp đã tạo. <paramref name="duongDan"/>: tên tệp (gộp) hoặc thư mục (mỗi tờ một tệp, tên theo ký hiệu tờ).</summary>
        public List<string> Ghi(BoHoSo bo, ChuanBanVe chuan, string duongDan, bool gop, string tenGoc = "")
        {
            var kq = new List<string>();
            if (gop)
            {
                var tl = BoGhiDxf.TaiLieuDxf.KhoiTao(chuan, PhienBan, 1); tl.InDenTrang = InDenTrang;
                double x = 0;
                var daDat = new Dictionary<ToBanVe, Diem>();
                foreach (var t in bo.To) ThemTo(tl, t, chuan, daDat, ref x);
                var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
                if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
                if (bo.To.Count > 0) MoDungTo(tl, bo.To[0], daDat.Keys);
                tl.Doc.Save(duongDan);
                if (bo.To.Count > 0) MoTabLayout(duongDan);
                kq.Add(duongDan);
                return kq;
            }
            Directory.CreateDirectory(duongDan);
            int i = 0;
            foreach (var t in bo.To)
            {
                var tl = BoGhiDxf.TaiLieuDxf.KhoiTao(chuan, PhienBan, 1); tl.InDenTrang = InDenTrang;
                double x = 0;
                var daDat = new Dictionary<ToBanVe, Diem>();
                ThemTo(tl, t, chuan, daDat, ref x);
                MoDungTo(tl, t, daDat.Keys);
                string ten = $"{(tenGoc == "" ? "" : tenGoc + "_")}{i:00}_{(t.KyHieu == "" ? "BIA" : t.KyHieu)}.dxf";
                var p = Path.Combine(duongDan, ten);
                tl.Doc.Save(p);
                if (t.KhungNhin.Count > 0 || t.Giay.ThucThe.Count > 0) MoTabLayout(p);
                kq.Add(p);
                i++;
            }
            return kq;
        }

        /// <summary>Tệp mỗi tờ mở ra đúng tờ: layout của tờ là tab hiện hành, khung nhìn model thu về toàn bộ hình
        /// (không mở ra một góc phóng to của model space).</summary>
        private void MoDungTo(BoGhiDxf.TaiLieuDxf tl, ToHoSo t, IEnumerable<ToBanVe> nguon)
        {
            var ds = nguon.ToList();
            double w = 0, h = 0;
            foreach (var n in ds) { w += n.RongGiay * n.TyLe + KhoangCachModel; h = Math.Max(h, n.CaoGiay * n.TyLe); }
            w = Math.Max(1, w - KhoangCachModel); h = Math.Max(1, h);
            var vp = tl.Doc.Viewport;
            vp.ViewCenter = new Vector2(w / 2, h / 2);
            vp.ViewHeight = Math.Max(h, w / 1.6) * 1.05;
            vp.ViewAspectRatio = 1.6;
            if (t.KhungNhin.Count > 0 || t.Giay.ThucThe.Count > 0) tl.Doc.Entities.ActiveLayout = _tenLayout != null && _tenLayout.TryGetValue(t, out var tn) ? tn : TenLayout(t);
        }

        /// <summary>netDxf không ghi $TILEMODE: chèn $TILEMODE = 0 vào HEADER để AutoCAD mở tệp ở tab layout (tờ giấy) thay vì model.
        /// netDxf ghi PSLTSCALE = 1 ở header và bỏ trống cờ 70 của từng layout: ghi rõ 0 ở cả hai chỗ vì nét đứt đã mang tỷ lệ của hình (<see cref="BoGhiDxf.TaiLieuDxf.TyLeNet"/>),
        /// để nguyên thì viewport nhân thêm một lần tỷ lệ và nét trục thành nét liền.</summary>
        private static void MoTabLayout(string p)
        {
            var nd = File.ReadAllText(p);
            nd = Regex.Replace(nd, @"(\$PSLTSCALE\r?\n\s*70\r?\n\s*)1(?=\r?\n)", "${1}0");
            nd = Regex.Replace(nd, @"(AcDbLayout(\r?\n)\s*1\r?\n[^\n]*\n)(?=\s*71\r?\n)", "${1} 70${2}     0${2}");
            if (nd.Contains("$TILEMODE")) return;
            int h = nd.IndexOf("HEADER", StringComparison.Ordinal);
            if (h < 0) return;
            int e = nd.IndexOf("ENDSEC", h, StringComparison.Ordinal);
            if (e < 0) return;
            int dau = nd.LastIndexOf('\n', e - 1, e - h);   // đầu dòng mã nhóm "  0" trước ENDSEC
            if (dau < 0) return;
            int dau0 = nd.LastIndexOf('\n', dau - 1, dau - h);
            if (dau0 < 0) return;
            string xd = nd.Contains("\r\n") ? "\r\n" : "\n";
            nd = nd.Substring(0, dau0 + 1) + "  9" + xd + "$TILEMODE" + xd + " 70" + xd + "     0" + xd + nd.Substring(dau0 + 1);
            File.WriteAllText(p, nd, new System.Text.UTF8Encoding(false));
        }

        private Dictionary<ToHoSo, string>? _tenLayout;

        /// <summary>Gộp nhiều bộ hồ sơ (vd kiến trúc + kết cấu) vào MỘT tệp DXF: mỗi tờ một layout theo ký hiệu tờ,
        /// bìa của từng bộ đặt tên BIA-&lt;tiền tố&gt; để không trùng. Tệp mở ở layout đầu tiên.</summary>
        public string GhiTatCa(IReadOnlyList<(BoHoSo Bo, string TienTo)> cacBo, ChuanBanVe chuan, string duongDan)
        {
            var tl = BoGhiDxf.TaiLieuDxf.KhoiTao(chuan, PhienBan, 1); tl.InDenTrang = InDenTrang;
            double x = 0;
            var daDat = new Dictionary<ToBanVe, Diem>();
            _tenLayout = new Dictionary<ToHoSo, string>();
            var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (bo, tienTo) in cacBo)
                foreach (var t in bo.To)
                {
                    string ten = t.KyHieu == "" ? "BIA-" + tienTo : t.KyHieu;
                    string goc = ten; int k = 2;
                    while (!daCo.Add(ten)) ten = $"{goc}-{k++}";
                    _tenLayout[t] = ten;
                    ThemTo(tl, t, chuan, daDat, ref x);
                }
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            var dau = cacBo.SelectMany(b => b.Bo.To).FirstOrDefault();
            if (dau != null) MoDungTo(tl, dau, daDat.Keys);
            tl.Doc.Save(duongDan);
            if (dau != null) MoTabLayout(duongDan);
            _tenLayout = null;
            return duongDan;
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
                var dim = tl.KieuKichThuoc(n.TyLe, n.CoChuKichThuoc);
                foreach (var e in n.ThucThe) tl.ThemThucThe(e, dim, dich, null, tl.TyLeNet(n));
                x += n.RongGiay * n.TyLe + KhoangCachModel;
            }

            // Layout khổ giấy thật
            string ten = _tenLayout != null && _tenLayout.TryGetValue(t, out var tl0) ? tl0 : TenLayout(t);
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
            lay.PlotSettings.CurrentStyleSheet = BangNetIn.Ten(InDenTrang);
            doc.Layouts.Add(lay);

            tl.ThemKhoi(t.Giay);
            var dimGiay = tl.KieuKichThuoc(1, t.Giay.CoChuKichThuoc);
            foreach (var e in t.Giay.ThucThe) tl.ThemThucThe(e, dimGiay, new Diem(0, 0), ten, tl.TyLeNet(t.Giay));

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
