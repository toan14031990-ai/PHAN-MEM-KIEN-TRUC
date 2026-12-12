using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Structural.CauHinh;
using static NhaXuong.Structural.TaiTrong.LapTaiTrong;

namespace NhaXuong.Structural.TaiTrong
{
    /// <summary>Số liệu và kết quả tải cầu trục của một nhịp (kN, m).</summary>
    public sealed class KetQuaCauTruc
    {
        public int Nhip { get; set; }
        public int SoCauTruc { get; set; }
        public double SucNang { get; set; }
        public double Lk { get; set; }
        public string Nhom { get; set; } = "";
        public double Q { get; set; }
        public double G { get; set; }
        public double Gxe { get; set; }
        public double BeRong { get; set; }
        public double K { get; set; }
        public int SoBanhMotBen { get; set; }
        public double PMax { get; set; }
        public double PMin { get; set; }
        public string NguonP { get; set; } = "";
        /// <summary>Lực hãm ngang tiêu chuẩn trên một bánh xe.</summary>
        public double T1 { get; set; }
        /// <summary>Lực hãm dọc tiêu chuẩn trên một đường ray (tất cả cầu trục trong nhịp).</summary>
        public double TDoc { get; set; }
        /// <summary>Bước khung trái/phải dùng cho đường ảnh hưởng (khung điển hình) và tổng tung độ.</summary>
        public double BuocTrai { get; set; }
        public double BuocPhai { get; set; }
        public double TongY { get; set; }
        public double DMax { get; set; }
        public double DMin { get; set; }
        public double T { get; set; }
        public double ZVai { get; set; }
        public double ZHam { get; set; }
        public double Psi { get; set; } = 1;
        /// <summary>Đường chạy khi ray dừng giữa nhà ("trục 4 – trục 13"); rỗng khi chạy suốt nhà.</summary>
        public string DoanChay { get; set; } = "";
    }

    /// <summary>Tải cầu trục theo TCVN 2737:2023 mục 9: áp lực đứng Dmax/Dmin (đường ảnh hưởng phản lực dầm cầu trục), lực hãm ngang T, lực hãm dọc.</summary>
    internal sealed class TinhCauTruc
    {
        private readonly LapTaiTrong _l;
        private readonly CauHinhCauTruc _c;
        private readonly BangTinh _bang = new()
        {
            Ten = "CauTruc", TieuDe = "TẢI TRỌNG CẦU TRỤC – TCVN 2737:2023 mục 9 (giá trị tiêu chuẩn, kN)",
            Cot = { "Đại lượng", "Ký hiệu", "Giá trị", "Đơn vị", "Diễn giải / căn cứ" },
            DoRong = { 50, 14, 12, 9, 110 },
        };
        public TinhCauTruc(LapTaiTrong l) { _l = l; _c = l.Ch.CauTruc; }

        /// <summary>Cột hai bên nhịp đặt cầu trục và tung độ tim ray (m).</summary>
        internal static List<(CotKhung Cot, double YRay)> CotDoRay(LapTaiTrong l, KhungNoiBo k, CauTruc ct)
        {
            var truc = l.M.LuoiTruc.TrucDocChinh.ToList();
            var kq = new List<(CotKhung, double)>();
            if (ct.Nhip < 1 || ct.Nhip >= truc.Count) return kq;
            var tA = truc[ct.Nhip - 1]; var tB = truc[ct.Nhip];
            var cA = k.Cot.FirstOrDefault(c => c.TrucDoc == tA.Ten); var cB = k.Cot.FirstOrDefault(c => c.TrucDoc == tB.Ten);
            if (cA != null) kq.Add((cA, M_(tA.ToaDo + ct.TimRayDenTruc)));
            if (cB != null) kq.Add((cB, M_(tB.ToaDo - ct.TimRayDenTruc)));
            return kq;
        }

        /// <summary>Tổng tung độ đường ảnh hưởng phản lực gối lớn nhất với các bánh xe đặt tại vị trí tương đối <paramref name="banh"/> (m).
        /// bTrai, bPhai: nhịp dầm cầu trục hai bên gối (0 nếu không có).</summary>
        internal static double TongTungDo(double bTrai, double bPhai, IReadOnlyList<double> banh)
        {
            double Y(double s) => s < 0 ? (bTrai > 0 && s >= -bTrai ? 1 + s / bTrai : 0) : (bPhai > 0 && s <= bPhai ? 1 - s / bPhai : 0);
            double best = 0;
            foreach (var goc in banh)
            {
                double tong = banh.Sum(b => Y(b - goc));
                best = Math.Max(best, tong);
            }
            return best;
        }

        /// <summary>Vị trí bánh xe trên một ray: n cầu trục sát nhau, mỗi cầu trục nBanh bánh trải trên K, cách nhau B.</summary>
        internal static List<double> ViTriBanh(int soCauTruc, int nBanh, double B, double K)
        {
            var ds = new List<double>();
            for (int c = 0; c < soCauTruc; c++)
                for (int i = 0; i < nBanh; i++)
                    ds.Add(c * B + (nBanh == 1 ? 0 : K * i / (nBanh - 1)));
            return ds;
        }

        internal static (double PMax, double PMin) ApLucBanh(double Q, double G, double Gxe, double Lk, double lMoc, int n0)
        {
            double pmax = ((G - Gxe) / 2 + (Q + Gxe) * (Lk - lMoc) / Lk) / n0;
            double pmin = (Q + G) / n0 - pmax;
            return (pmax, pmin);
        }

        private KetQuaCauTruc SoLieu(int nhip, List<(CauTruc Ct, int ChiSo)> ds)
        {
            var (ct, i) = ds.OrderByDescending(x => x.Ct.SucNang).First();
            if (ds.Select(x => x.Ct.SucNang).Distinct().Count() > 1)
                _l.Tb.CanhBao($"cauTruc[{i}]", $"Nhịp {nhip} có cầu trục khác sức nâng; tải lấy theo cầu trục lớn nhất {So(ct.SucNang)} T cho mọi cầu trục trong nhịp.");
            var kb = i < _l.Kb.CauTruc.Count ? _l.Kb.CauTruc[i] : null;
            const double g = 9.81;
            var cat = _c.Catalogue.OrderBy(c => Math.Abs(c.SucNang - ct.SucNang)).First();
            var duoi = _c.Catalogue.Where(c => c.SucNang <= ct.SucNang).OrderByDescending(c => c.SucNang).FirstOrDefault() ?? cat;
            var tren = _c.Catalogue.Where(c => c.SucNang >= ct.SucNang).OrderBy(c => c.SucNang).FirstOrDefault() ?? cat;
            double t = tren.SucNang > duoi.SucNang ? (ct.SucNang - duoi.SucNang) / (tren.SucNang - duoi.SucNang) : 0;
            double Lerp(double a, double b) => a + (b - a) * t;
            double gCat = Lerp(TinhTinhTai.NoiSuy(duoi.TrongLuong, ct.NhipCauTruc), TinhTinhTai.NoiSuy(tren.TrongLuong, ct.NhipCauTruc)) * g;
            double gxeCat = Lerp(duoi.XeCon, tren.XeCon) * g;
            var r = new KetQuaCauTruc
            {
                Nhip = nhip,
                SoCauTruc = Math.Min(ds.Sum(x => Math.Max(1, x.Ct.SoLuong)), _c.SoCauTrucDungMotRay),
                SucNang = ct.SucNang, Lk = M_(ct.NhipCauTruc),
                Q = ct.SucNang * g,
                G = kb?.TrongLuong ?? gCat,
                Gxe = kb?.XeCon ?? gxeCat,
                BeRong = M_(kb?.BeRong ?? (t >= 0.5 ? tren.BeRong : duoi.BeRong)),
                K = M_(kb?.KhoangCachBanh ?? (t >= 0.5 ? tren.KhoangCachBanh : duoi.KhoangCachBanh)),
                SoBanhMotBen = kb?.SoBanhMotBen ?? cat.SoBanhMotBen,
            };
            if (ds.Sum(x => Math.Max(1, x.Ct.SoLuong)) > _c.SoCauTrucDungMotRay)
                _l.Tb.ThongTin($"cauTruc[{i}].soLuong", $"Nhịp {nhip} có {ds.Sum(x => x.Ct.SoLuong)} cầu trục; lực đứng xét {_c.SoCauTrucDungMotRay} cầu trục sát nhau ({_c.NguonSoCauTruc}).");
            r.Nhom = _c.CheDo.TryGetValue(ct.CheDoLamViec.ToString(), out var nh) ? nh.Nhom : "";
            if (kb?.PMax is double pm)
            {
                r.PMax = pm;
                r.PMin = kb.PMin ?? (r.Q + r.G) / r.SoBanhMotBen - pm;
                r.NguonP = $"catalogue khai báo (taiTrong.cauTruc[{i}]{(string.IsNullOrEmpty(kb.Hang) ? "" : ", " + kb.Hang)})";
            }
            else
            {
                (r.PMax, r.PMin) = ApLucBanh(r.Q, r.G, r.Gxe, r.Lk, M_(_c.KhoangCachMoc), r.SoBanhMotBen);
                r.NguonP = $"tính từ trọng lượng (Pmax = [(G − Gxe)/2 + (Q + Gxe)(Lk − l)/Lk] / n0, l = {So(M_(_c.KhoangCachMoc))} m); {(kb?.TrongLuong != null ? "G, Gxe khai báo" : "G, Gxe theo CATALOGUE THAM KHẢO – thay bằng số liệu nhà cung cấp")}";
                if (kb?.TrongLuong == null)
                    _l.Tb.CanhBao($"taiTrong.cauTruc[{i}]", $"Cầu trục nhịp {nhip} ({So(ct.SucNang)} T, Lk = {So(r.Lk)} m) chưa có catalogue: dùng số liệu tham khảo G = {So(r.G, "0.0")} kN, Gxe = {So(r.Gxe, "0.0")} kN → Pmax = {So(r.PMax, "0.0")} kN. Khai báo pMax/pMin theo nhà cung cấp.");
            }
            double kh = kb?.MocCung == true ? _c.HamNgangMocCung.GiaTri : _c.HamNgangMocMem.GiaTri;
            r.T1 = kh * (r.Q + r.Gxe) / r.SoBanhMotBen;
            r.TDoc = _c.HamDoc.GiaTri * r.PMax * Math.Max(1, r.SoBanhMotBen / 2) * r.SoCauTruc;
            r.ZVai = M_(ct.CaoDoDinhRay - _l.M.QuyTacKienTruc.CauTruc.ChieuCaoRay - (ct.DamCauTruc?.ChieuCao ?? 500));
            r.ZHam = M_(ct.CaoDoDinhRay - _l.M.QuyTacKienTruc.CauTruc.ChieuCaoRay);
            return r;
        }

        private double PsiCheDo(IEnumerable<CauTruc> ds, int n)
        {
            if (n <= 1) return 1;
            var nh = ds.Select(c => _c.CheDo.TryGetValue(c.CheDoLamViec.ToString(), out var x) ? x : new NhomCheDo()).ToList();
            return n == 2 ? nh.Max(x => x.Psi2) : nh.Max(x => x.Psi4);
        }

        public void Lap()
        {
            var l = _l;
            var ctList = l.M.CongTrinh.CauTruc.Select((c, i) => (Ct: c, ChiSo: i)).Where(x => x.Ct.SucNang > 0).ToList();
            if (ctList.Count == 0) return;
            var xs = l.Khung.Select(k => k.X).ToList();
            var td = new TacDong { Ma = "CAU_TRUC", Ten = "Tải cầu trục (lực đứng + hãm ngang của cùng cầu trục)", Loai = LoaiTacDong.TamThoiNganHan };
            var nhipCo = new List<(KetQuaCauTruc Kq, List<CauTruc> Ds)>();
            foreach (var g in ctList.GroupBy(x => x.Ct.Nhip).OrderBy(g => g.Key))
            {
                var r = SoLieu(g.Key, g.ToList());
                nhipCo.Add((r, g.Select(x => x.Ct).ToList()));
                var ct0 = g.First().Ct;
                string mT = $"CT{g.Key}-DT", mP = $"CT{g.Key}-DP", hT = $"CT{g.Key}-HT", hP = $"CT{g.Key}-HP";
                string cc = $"{_c.GammaF.Nguon}; ({_c.HeSoDong.Nguon})";
                l.ThemTruongHop(mT, $"Cầu trục nhịp {g.Key}: Dmax tại cột trái, Dmin tại cột phải ({r.SoCauTruc} cầu trục)", LoaiTacDong.TamThoiNganHan, "CAU_TRUC", _c.GammaF.GiaTri, cc);
                l.ThemTruongHop(mP, $"Cầu trục nhịp {g.Key}: Dmax tại cột phải, Dmin tại cột trái ({r.SoCauTruc} cầu trục)", LoaiTacDong.TamThoiNganHan, "CAU_TRUC", _c.GammaF.GiaTri, cc);
                l.ThemTruongHop(hT, $"Cầu trục nhịp {g.Key}: hãm ngang T tại cột trái, chiều +Y", LoaiTacDong.TamThoiNganHan, "CAU_TRUC", _c.GammaF.GiaTri, _c.HamNgangMocMem.Nguon);
                l.ThemTruongHop(hP, $"Cầu trục nhịp {g.Key}: hãm ngang T tại cột phải, chiều +Y", LoaiTacDong.TamThoiNganHan, "CAU_TRUC", _c.GammaF.GiaTri, _c.HamNgangMocMem.Nguon);
                var banh = ViTriBanh(r.SoCauTruc, r.SoBanhMotBen, r.BeRong, r.K);
                bool daGhi = false;
                // Đường chạy cầu trục (ray dừng trước văn phòng): chỉ bước cột nằm trong đường chạy mới có dầm cầu trục truyền tải vào khung.
                var dc = Core.QuyTac.DoanChayCauTruc.Tinh(ct0, l.M.LuoiTruc, l.M.QuyTacKienTruc.CauTruc);
                bool TrongDoan(double xa, double xb) => dc.Chua(xa * 1000, 600) && dc.Chua(xb * 1000, 600);
                if (!dc.SuotNha) r.DoanChay = dc.MoTa;
                for (int i = 0; i < l.Khung.Count; i++)
                {
                    var k = l.Khung[i];
                    double bT = i > 0 ? xs[i] - xs[i - 1] : 0, bP = i < xs.Count - 1 ? xs[i + 1] - xs[i] : 0;
                    if (bT < 2) bT = 0; if (bP < 2) bP = 0; // khe nhiệt: dầm cầu trục không liên tục qua khe
                    if (i > 0 && !TrongDoan(xs[i - 1], xs[i])) bT = 0;
                    if (i < xs.Count - 1 && !TrongDoan(xs[i], xs[i + 1])) bP = 0;
                    if (bT <= 0 && bP <= 0) continue; // khung ngoài đường chạy
                    double sy = TongTungDo(bT, bP, banh);
                    if (!daGhi && bT > 0 && bP > 0) { r.BuocTrai = bT; r.BuocPhai = bP; r.TongY = sy; daGhi = true; }
                    var cot = CotDoRay(l, k, ct0);
                    if (cot.Count < 2) continue;
                    var (cA, yA) = cot[0]; var (cB, yB) = cot[1];
                    double dmax = r.PMax * sy, dmin = r.PMin * sy, tt = r.T1 * sy;
                    string dg = $"Σy = {So(sy, "0.000")} (bước {So(bT)} / {So(bP)} m, {r.SoCauTruc} cầu trục)";
                    void DatD(string ma, CotKhung c, double y, double d, string ten)
                    {
                        double e = y - c.Y;
                        k.TapTrung(ma, c.Ma, HuongTai.Dung, r.ZVai, d, $"{ten} = {So(d / sy, "0.0")} × {dg}, đặt tại tim ray y = {So(y)}");
                        k.Them(ma, c.Ma, KieuTai.MoMen, HuongTai.Dung, r.ZVai, r.ZVai, -d * e, -d * e, $"M = −{ten} × e, e = {So(e)} m");
                    }
                    DatD(mT, cA, yA, dmax, "Pmax"); DatD(mT, cB, yB, dmin, "Pmin");
                    DatD(mP, cA, yA, dmin, "Pmin"); DatD(mP, cB, yB, dmax, "Pmax");
                    k.TapTrung(hT, cA.Ma, HuongTai.Ngang, r.ZHam, tt, $"T = T1 {So(r.T1, "0.00")} × {dg}, tại mặt dầm cầu trục");
                    k.TapTrung(hP, cB.Ma, HuongTai.Ngang, r.ZHam, tt, $"T = T1 {So(r.T1, "0.00")} × {dg}, tại mặt dầm cầu trục");
                }
                if (!daGhi && l.Khung.Count > 0) { r.TongY = TongTungDo(xs.Count > 1 ? xs[1] - xs[0] : 6, 0, banh); }
                r.DMax = r.PMax * r.TongY; r.DMin = r.PMin * r.TongY; r.T = r.T1 * r.TongY;
                r.Psi = PsiCheDo(g.Select(x => x.Ct), r.SoCauTruc);
                l.Kq.CauTruc.Add(r);
                ThuyetMinh(r);
                double psi = r.Psi, psiT = PsiCheDo(g.Select(x => x.Ct), Math.Min(r.SoCauTruc, _c.SoCauTrucNgangToiDa));
                foreach (var (d, h, ten) in new[] { (mT, hT, "trái"), (mP, hP, "phải") })
                    foreach (int s in new[] { +1, -1 })
                        td.BienThe.Add(new BienThe { Ten = $"Nhịp {g.Key}, Dmax {ten}, T {(s > 0 ? "+" : "−")}", ThanhPhan = { (d, psi), (h, s * psiT) } });
            }
            // Cầu trục ở hai nhịp kề nhau cùng hoạt động
            for (int a = 0; a + 1 < nhipCo.Count; a++)
            {
                var (r1, d1) = nhipCo[a]; var (r2, d2) = nhipCo[a + 1];
                if (r2.Nhip != r1.Nhip + 1) continue;
                int n = Math.Min(r1.SoCauTruc + r2.SoCauTruc, _c.SoCauTrucDungToiDa);
                double psi = PsiCheDo(d1.Concat(d2), n);
                foreach (var p1 in new[] { "T", "P" })
                    foreach (var p2 in new[] { "T", "P" })
                        foreach (var (rh, ph) in new[] { (r1, p1), (r2, p2) })
                        {
                            int nT = Math.Min(rh.SoCauTruc, _c.SoCauTrucNgangToiDa);
                            double psiT = PsiCheDo(rh == r1 ? d1 : d2, nT);
                            foreach (int s in new[] { +1, -1 })
                                td.BienThe.Add(new BienThe
                                {
                                    Ten = $"Nhịp {r1.Nhip}+{r2.Nhip}, Dmax {p1}/{p2}, T nhịp {rh.Nhip} {(s > 0 ? "+" : "−")}",
                                    ThanhPhan = { ($"CT{r1.Nhip}-D{p1}", psi), ($"CT{r2.Nhip}-D{p2}", psi), ($"CT{rh.Nhip}-H{ph}", s * psiT) },
                                });
                        }
                _bang.Them($"Hai nhịp {r1.Nhip} + {r2.Nhip} cùng hoạt động", "ψ", psi, "", $"{n} cầu trục – {_c.NguonTohopCauTruc}");
            }
            l.Kq.TacDong.Add(td);
            _bang.GhiChu.Add("Dmax, Dmin, T là giá trị tiêu chuẩn chưa nhân γf = 1,2 và hệ số tổ hợp nhiều cầu trục ψ (nằm trong hệ số tổ hợp). Hệ số động 1,2 chỉ dùng khi tính dầm cầu trục, không đưa vào khung.");
            _bang.GhiChu.Add("Lực đứng đặt tại tim ray trên vai cột, kèm mô men lệch tâm quy về tim cột; lực hãm ngang đặt tại mặt dầm cầu trục, xét hai chiều (±) trong tổ hợp.");
            _bang.GhiChu.Add("Lực hãm dọc truyền vào hệ giằng cột dọc nhà (không vào khung ngang) – dùng khi tính giằng ở mốc 8.");
            l.Kq.Bang.Add(_bang);
        }

        private void ThuyetMinh(KetQuaCauTruc r)
        {
            var b = _bang; string n = $"Nhịp {r.Nhip}: ";
            b.Them(n + "sức nâng / nhịp cầu trục / nhóm chế độ", "Q; Lk", $"{So(r.SucNang)} T; {So(r.Lk)} m; {r.Nhom}", "", "mô hình cauTruc[]");
            if (r.DoanChay != "")
                b.Them(n + "đường chạy cầu trục (ray dừng trước khối văn phòng)", "", r.DoanChay, "", "khung ngoài đường chạy không nhận tải cầu trục; khung ở đầu đường chạy chỉ nhận tải từ một bước dầm; chặn cuối ray hai đầu");
            b.Them(n + "số cầu trục xét lực đứng trên một ray", "n", r.SoCauTruc, "", _c.NguonSoCauTruc);
            b.Them(n + "trọng lượng vật nâng", "Q", R(r.Q), "kN", "Q × 9,81");
            b.Them(n + "trọng lượng toàn cầu trục", "G", R(r.G), "kN", "");
            b.Them(n + "trọng lượng xe con", "Gxe", R(r.Gxe), "kN", "");
            b.Them(n + "bề rộng cầu trục / khoảng cách bánh", "B; K", $"{So(r.BeRong)}; {So(r.K)}", "m", _c.NguonCatalogue);
            b.Them(n + "số bánh một bên", "n0", r.SoBanhMotBen, "", "");
            b.Them(n + "áp lực bánh xe lớn nhất", "Pmax", R(r.PMax), "kN", r.NguonP);
            b.Them(n + "áp lực bánh xe nhỏ nhất", "Pmin", R(r.PMin), "kN", "Pmin = (Q + G)/n0 − Pmax");
            b.Them(n + "bước khung hai bên (khung giữa điển hình)", "b1; b2", $"{So(r.BuocTrai)}; {So(r.BuocPhai)}", "m", "dầm cầu trục đơn giản kê lên khung");
            b.Them(n + "tổng tung độ đường ảnh hưởng", "Σy", R(r.TongY), "", "đặt một bánh tại gối, tìm vị trí cho tổng lớn nhất");
            b.Them(n + "áp lực đứng lớn nhất lên vai cột", "Dmax", new CongThuc("=C{r-4}*C{r-1}", R(r.DMax)), "kN", "Dmax = Pmax × Σy");
            b.Them(n + "áp lực đứng nhỏ nhất lên vai cột", "Dmin", new CongThuc("=C{r-4}*C{r-2}", R(r.DMin)), "kN", "Dmin = Pmin × Σy");
            b.Them(n + "lực hãm ngang một bánh", "T1", R(r.T1), "kN", "T1 = k (Q + Gxe) / n0 – " + _c.HamNgangMocMem.Nguon);
            b.Them(n + "lực hãm ngang lên cột", "T", new CongThuc("=C{r-1}*C{r-4}", R(r.T)), "kN", "T = T1 × Σy");
            b.Them(n + "lực hãm dọc một đường ray", "Tdọc", R(r.TDoc), "kN", _c.HamDoc.Nguon);
            b.Them(n + "cao độ vai cột / điểm đặt lực hãm", "z", $"{So(r.ZVai)}; {So(r.ZHam)}", "m", "đỉnh ray − chiều cao ray − chiều cao dầm; đỉnh ray − chiều cao ray");
            b.Them(n + "hệ số tổ hợp nhiều cầu trục", "ψ", r.Psi, "", _c.NguonTohopCauTruc);
            b.Them(n + "Dmax tính toán (γf · ψ · Dmax)", "", R(_c.GammaF.GiaTri * r.Psi * r.DMax), "kN", $"γf = {So(_c.GammaF.GiaTri)}");
        }
    }
}
