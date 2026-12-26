using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.TaiTrong;
using static NhaXuong.Structural.ThietKeThep.KiemTraCauKienI;

namespace NhaXuong.Structural.ThietKeThep
{
    /// <summary>Kiểm tra trụ, chân trụ và xà gồ của tường chắn mái (TCVN 2737:2023, TCVN 5575:2024). Trụ là thanh công xôn ngàm vào đầu kèo,
    /// gió tính trên cả hai mặt tường với hệ số <see cref="ThepTruChanMai.Cx"/>. Cỡ thép lấy ở <see cref="ChanMaiKc"/> nên bản vẽ và bản tính cùng số.</summary>
    public sealed class ThietKeChanMai
    {
        // Bu lông 8.8: fub = 800 MPa; đường hàn góc que N42 (như ThietKeNocGio).
        private const double Fvb = 0.4 * 800, Ftb = 0.54 * 800, GammaB = 0.9, Fwf = 0.55 * 410 / 1.25;
        private readonly CauHinhThietKeThep _c;
        public ThietKeChanMai(CauHinhThietKeThep c) { _c = c; }

        public List<KetQuaCauKienPhu> ThietKe(MoHinhDaDung m, KetQuaTaiTrong tai)
        {
            var ds = new List<KetQuaCauKienPhu>();
            if (m.KetCau.ChanMai is not { } k || tai.Gio is not { } g) return ds;
            if (k.TruDs.Count > 0) ds.Add(Tru(k, k.ViTri.Tru, g));
            if (k.XaGoDs.Count > 0) ds.Add(XaGo(k, KhoangCachXaGo(k), g));
            return ds;
        }

        /// <summary>Khoảng cách hàng xà gồ thử lần lượt khi hàng thưa không đủ, mm.</summary>
        private static readonly double[] BuocHang = { 800, 650, 500 };

        /// <summary>Kiểm tra với cỡ đang có; chưa đạt thì lấy cỡ trụ kế tiếp, xếp hàng xà gồ dày hơn. Trả về kết quả của cỡ cuối cùng và cỡ đã tăng (null khi cỡ đang có đã đủ).</summary>
        public (List<KetQuaCauKienPhu> KetQua, ChanMaiTuChon? Tang) TuChon(MoHinhDaDung m, KetQuaTaiTrong tai)
        {
            var ds = new List<KetQuaCauKienPhu>(); ChanMaiTuChon? tang = null;
            if (m.KetCau.ChanMai is not { } k || tai.Gio is not { } g) return (ds, null);
            if (k.TruDs.Count > 0)
            {
                var t = k.ViTri.Tru; var kq = Tru(k, t, g);
                foreach (var lon in ThepTruChanMai.Bang.SkipWhile(x => x.Ten != t.Ten).Skip(1))
                {
                    if (kq.Dat) break;
                    kq = Tru(k, lon, g); (tang ??= new()).Tru = lon.Ten;
                }
                ds.Add(kq);
            }
            if (k.XaGoDs.Count > 0)
            {
                double a = KhoangCachXaGo(k); var kq = XaGo(k, a, g);
                // Các hàng chia đều từ hàng xà gồ tường trên cùng đến đỉnh, nên phần tường này cao đúng số hàng × khoảng cách
                double cao = a * HangXaGo(k).Count, truoc = k.ViTri.BuocHangXaGo;
                foreach (double b in BuocHang.Where(x => x < truoc))
                {
                    if (kq.Dat) break;
                    kq = XaGo(k, cao / Math.Ceiling(cao / b - 1e-6), g); (tang ??= new()).BuocXaGo = b;
                }
                ds.Add(kq);
            }
            return (ds, tang);
        }

        private static List<double> HangXaGo(ChanMaiKc k) => k.XaGoDs.Where(x => x.Mat == "DOC").Select(x => x.Z0).Distinct().OrderBy(v => v).ToList();
        private static double KhoangCachXaGo(ChanMaiKc k) { var z = HangXaGo(k); return z.Count > 1 ? z.Skip(1).Zip(z, (p, q) => p - q).Max() : k.ViTri.BuocHangXaGo; }

        private static MucKiemTra Muc(NhomKiemTra n, string ten, double gt, double gh, string dv, string ct) => new() { Nhom = n, Ten = ten, GiaTri = gt, GioiHan = gh, DonVi = dv, CongThuc = ct };

        private KetQuaCauKienPhu Tru(ChanMaiKc k, ThepTruChanMai t, KetQuaGio g)
        {
            var td = t.TietDien();
            var kq = new KetQuaCauKienPhu { Ten = "Trụ tường chắn mái", SoBo = k.Tru.Ten, TietDien = td.Ten, Td = td, GhiChu = "Trụ tính công xôn ngàm trên đầu kèo; lực và mô men chân trụ đã đặt vào đỉnh cột khung chính" };
            double h = (k.CaoTru + k.ViTri.Tru.DayBanDe) / 1000, b = k.Buoc / 1000, qc = g.WDonVi * ThepTruChanMai.Cx * b, q = qc * g.GammaF, M = q * h * h / 2, V = q * h;
            double f = _c.VatLieu.FTheoDay(t.Tf), fv = _c.VatLieu.HeSoCat * f, e = _c.VatLieu.E, wx = td.Ix / (t.H / 2);
            kq.SoLieu.Add($"Chiều cao trụ h = {S(h, "0.###")} m, bước trụ lớn nhất b = {S(b, "0.###")} m, {k.TruDs.Count} trụ");
            kq.SoLieu.Add($"Gió: q = w·cx·b·γf = {S(g.WDonVi, "0.###")}·{S(ThepTruChanMai.Cx)}·{S(b, "0.###")}·{S(g.GammaF, "0.##")} = {S(q, "0.###")} kN/m; cx = {S(ThepTruChanMai.Cx)} là hệ số lấy trước cho tường chắn hở hai mặt, kỹ sư đối chiếu phụ lục F TCVN 2737:2023");
            kq.SoLieu.Add($"Chân trụ: M = q·h²/2 = {S(M, "0.##")} kNm, V = q·h = {S(V, "0.##")} kN");
            double s = M * 1e6 / wx;
            kq.Muc.Add(Muc(NhomKiemTra.Ben, "Uốn chân trụ", s, f, "MPa", $"σ = M/Wx = {S(M, "0.##")}·10⁶/{S(wx, "0")} = {S(s, "0.#")} MPa ≤ f = {S(f, "0.#")} MPa"));
            double tau = V * 1e3 / ((t.H - 2 * t.Tf) * t.Tw);
            kq.Muc.Add(Muc(NhomKiemTra.Ben, "Cắt bụng trụ", tau, fv, "MPa", $"τ = V/(hw·tw) = {S(tau, "0.#")} MPa ≤ fv = {S(fv, "0.#")} MPa"));
            // Ổn định tổng thể: lấy φb gần đúng 1,07 − λ²/44000 với λ = 2h/iy; cánh trong được xà gồ giữ ở phía ngoài nên thiên về an toàn.
            double la = 2 * h * 1000 / Math.Sqrt(td.Iy / td.A), phi = Math.Min(1, 1.07 - la * la / 44000);
            kq.Muc.Add(Muc(NhomKiemTra.OnDinhTongThe, "Ổn định khi uốn", s / Math.Max(0.1, phi), f, "MPa", $"λ = 2h/iy = {S(la, "0.#")}, φb = 1,07 − λ²/44000 = {S(phi, "0.###")}; M/(φb·Wx) = {S(s / Math.Max(0.1, phi), "0.#")} MPa ≤ {S(f, "0.#")} MPa"));
            double dv = qc * Math.Pow(h * 1000, 4) / (8 * e * td.Ix);
            kq.Muc.Add(Muc(NhomKiemTra.BienDang, "Chuyển vị đỉnh trụ", dv, h * 1000 / 150, "mm", $"δ = qtc·h⁴/(8·E·Ix) = {S(dv, "0.#")} mm ≤ h/150 = {S(h * 1000 / 150, "0.#")} mm"));
            // Chân trụ: 2 bu lông mỗi phía, tâm nén ở cánh đối diện.
            double tay = t.TayDonBuLong / 1000, nt = M / tay / 2, ntb = Ftb * t.AbnBuLong * GammaB / 1e3, nv = V / ChanMaiKc.BuLongMoiTru, nvb = Fvb * t.AbnBuLong * GammaB / 1e3;
            double tong = Math.Sqrt(Math.Pow(nt / ntb, 2) + Math.Pow(nv / nvb, 2));
            kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Bu lông chân trụ {ChanMaiKc.BuLongMoiTru} M{S(t.DBuLong)}", tong, 1, "", $"Nt = M/(2·z) = {S(M, "0.##")}/(2·{S(tay, "0.###")}) = {S(nt, "0.#")} kN / {S(ntb, "0.#")} kN; Nv = V/4 = {S(nv, "0.#")} kN / {S(nvb, "0.#")} kN; √(…² + …²) = {S(tong, "0.##")} ≤ 1"));
            // Bản đế quanh bu lông kê trên hai cạnh (cánh trụ và sườn): mô men trải trên bề rộng 4e.
            double fp = _c.VatLieu.FTheoDay(t.DayBanDe), sp = nt * 1e3 * 6 / (4 * t.DayBanDe * t.DayBanDe);
            kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Uốn bản đế dày {S(t.DayBanDe)}", sp, fp, "MPa", $"σ = Nt·e/(4e·t²/6) = 1,5·Nt/t² = {S(sp, "0.#")} MPa ≤ {S(fp, "0.#")} MPa (có sườn đứng {S(ChanMaiKc.DaySuon)} mm hai phía)"));
            double hh = t.DuongHan, lw = t.DaiDuongHan, th = M * 1e6 / (t.H - t.Tf) / (0.7 * hh * lw);
            kq.Muc.Add(Muc(NhomKiemTra.Ben, $"Đường hàn cánh trụ hh = {S(hh)}", th, Fwf, "MPa", $"N cánh = M/(h − tf); τ = N/(0,7·hh·lw), lw = {S(lw, "0")} mm → {S(th, "0.#")} MPa ≤ {S(Fwf, "0.#")} MPa"));
            return kq;
        }

        private KetQuaCauKienPhu XaGo(ChanMaiKc k, double buocHang, KetQuaGio g)
        {
            var td = k.XaGo;
            var kq = new KetQuaCauKienPhu { Ten = "Xà gồ tường chắn mái", SoBo = td.Ten, TietDien = td.Ten, Td = td };
            double a = buocHang / 1000, L = k.Buoc / 1000;
            var (ix, wx, _, wy, _) = ThietKePhu.DacTrungXaGo(DangTietDien.C, td.H, td.B, td.Tf, td.Tw);
            double qc = g.WDonVi * ThepTruChanMai.Cx * a, q = qc * g.GammaF, M = q * L * L / 8, f = _c.ThuVien.XaGo.F * _c.GammaC.XaGo;
            double gd = (td.KgM * 9.81e-3 + 0.15 * a) * 1.2, ly = L / (k.HangTy + 1), my = gd * ly * ly / 8;
            kq.SoLieu.Add($"Nhịp L = {S(L, "0.###")} m (dầm đơn giản), khoảng cách a = {S(a, "0.###")} m, {k.HangTy} hàng ty giằng Φ12; gió q = w·cx·a·γf = {S(q, "0.###")} kN/m; trọng lượng tấm và xà gồ {S(gd, "0.###")} kN/m");
            double s = M * 1e6 / wx + my * 1e6 / wy, dv = 5 * qc * Math.Pow(L * 1000, 4) / (384 * _c.VatLieu.E * ix);
            kq.Muc.Add(Muc(NhomKiemTra.Ben, "Uốn hai phương", s, f, "MPa", $"M = q·L²/8 = {S(M, "0.##")} kNm, My = {S(my, "0.##")} kNm; σ = M/Wx + My/Wy = {S(s, "0.#")} MPa ≤ f·γc = {S(f, "0.#")} MPa"));
            kq.Muc.Add(Muc(NhomKiemTra.BienDang, "Độ võng", dv, L * 1000 / _c.BienDang.XaGoVong, "mm", $"δ = 5·qtc·L⁴/(384·E·Ix) = {S(dv, "0.#")} mm ≤ L/{S(_c.BienDang.XaGoVong)} = {S(L * 1000 / _c.BienDang.XaGoVong, "0.#")} mm"));
            return kq;
        }
    }
}
