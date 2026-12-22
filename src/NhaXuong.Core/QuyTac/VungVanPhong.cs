using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>
    /// Phạm vi và lưới trục khối văn phòng, dùng chung cho kiến trúc, cột, kết cấu và bản vẽ.
    /// Trong xưởng: hộp giữa các trục xưởng. Ngoài xưởng: khối riêng ghép vào một mặt nhà, dọc mặt nhà lấy theo trục xưởng
    /// (cột văn phòng thẳng hàng cột xưởng), chiều sâu có trục riêng V1, V2… Hàng cột văn phòng sát xưởng lùi khỏi mép bao che xưởng
    /// một khe lún để hai kết cấu độc lập.
    /// </summary>
    public sealed class VungVanPhong
    {
        public double X0 { get; private set; }
        public double Y0 { get; private set; }
        public double X1 { get; private set; }
        public double Y1 { get; private set; }
        public bool NgoaiXuong { get; private set; }
        public MatGhepVanPhong MatGhep { get; private set; }
        /// <summary>Trục ngang (theo X) của lưới cột văn phòng, tăng dần.</summary>
        public List<Truc> TrucNgang { get; } = new();
        /// <summary>Trục dọc (theo Y) của lưới cột văn phòng, tăng dần.</summary>
        public List<Truc> TrucDoc { get; } = new();
        /// <summary>Cạnh văn phòng trùng tường bao xưởng (không xây tường văn phòng riêng ở cạnh đó).</summary>
        public bool ChungTrai { get; private set; }
        public bool ChungPhai { get; private set; }
        public bool ChungDuoi { get; private set; }
        public bool ChungTren { get; private set; }
        /// <summary>Ngoài xưởng: khoảng từ trục xưởng đến hàng cột văn phòng sát xưởng, mm.</summary>
        public double LuiHangSatXuong { get; private set; }

        public (double X0, double Y0, double X1, double Y1) Hop => (X0, Y0, X1, Y1);

        /// <summary>Điểm trên chu vi văn phòng có giáp ngoài trời không (để đặt cửa sổ / vách kính).</summary>
        public bool LaMatNgoai(double x, double y, double L, double B)
        {
            if (!NgoaiXuong) return x < 1 || x > L - 1 || y < 1 || y > B - 1;
            bool trenTrai = Math.Abs(x - X0) < 1, trenPhai = Math.Abs(x - X1) < 1, trenDuoi = Math.Abs(y - Y0) < 1, trenTren = Math.Abs(y - Y1) < 1;
            return (trenTrai && !ChungTrai) || (trenPhai && !ChungPhai) || (trenDuoi && !ChungDuoi) || (trenTren && !ChungTren);
        }

        /// <summary>Tên trục ghi cho tường văn phòng ở cạnh: 0 trái, 1 phải, 2 dưới, 3 trên.</summary>
        public string TenCanh(int canh)
        {
            Truc? Gan(List<Truc> ds, double v) => ds.OrderBy(t => Math.Abs(t.ToaDo - v)).FirstOrDefault();
            var t = canh switch { 0 => Gan(TrucNgang, X0), 1 => Gan(TrucNgang, X1), 2 => Gan(TrucDoc, Y0), _ => Gan(TrucDoc, Y1) };
            return t?.Ten ?? "VP";
        }

        /// <summary>Lùi hàng cột văn phòng sát xưởng: mép ngoài bao che (hoặc nửa cột xưởng) + khe lún + nửa cột văn phòng, làm tròn lên 50 mm.</summary>
        public static double TinhLui(CongTrinh ct, QuyTacThietKe? qt)
        {
            var vp = ct.KhoiVanPhong!;
            bool hoi = vp.MatGhep is MatGhepVanPhong.HoiDau or MatGhepVanPhong.HoiCuoi;
            double nuaXuong = 300, nuaVp = 150;
            if (qt != null)
            {
                var kx = qt.LayKichThuocCot(ct, hoi ? LoaiCot.Hoi : LoaiCot.Bien);
                var kv = qt.LayKichThuocCot(ct, LoaiCot.VanPhong);
                nuaXuong = Math.Max(kx.H, kx.B) / 2; nuaVp = Math.Max(kv.H, kv.B) / 2;
            }
            double bc = ct.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0;
            double d = Math.Max(nuaXuong, bc) + Math.Max(0, vp.KheLun) + nuaVp;
            return Math.Ceiling(d / 50) * 50;
        }

        /// <summary>Bước tối đa giữa các trục văn phòng theo chiều sâu (ngoài xưởng), mm.</summary>
        public const double BuocSauToiDa = 7200;
        /// <summary>Chiều sâu mặc định khối văn phòng ngoài xưởng khi chưa nhập, mm.</summary>
        public const double SauMacDinh = 9000;

        public static VungVanPhong? Tinh(CongTrinh ct, LuoiTruc l, QuyTacThietKe? qt)
        {
            var vp = ct.KhoiVanPhong;
            if (vp == null || l.TrucNgang.Count == 0 || l.TrucDoc.Count == 0) return null;
            double L = l.ChieuDai, B = l.ChieuRong;
            var v = new VungVanPhong { NgoaiXuong = vp.LaNgoaiXuong(), MatGhep = vp.MatGhep };
            if (!v.NgoaiXuong)
            {
                var a = l.Tim(vp.TuTrucNgang); var b = l.Tim(vp.DenTrucNgang); var c = l.Tim(vp.TuTrucDoc); var d = l.Tim(vp.DenTrucDoc);
                if (a == null || b == null || c == null || d == null) return null;
                v.X0 = Math.Min(a.ToaDo, b.ToaDo); v.X1 = Math.Max(a.ToaDo, b.ToaDo); v.Y0 = Math.Min(c.ToaDo, d.ToaDo); v.Y1 = Math.Max(c.ToaDo, d.ToaDo);
                v.TrucNgang.AddRange(l.TrucNgang.Where(t => t.ToaDo >= v.X0 - 0.5 && t.ToaDo <= v.X1 + 0.5));
                v.TrucDoc.AddRange(l.TrucDoc.Where(t => t.ToaDo >= v.Y0 - 0.5 && t.ToaDo <= v.Y1 + 0.5));
                v.ChungTrai = v.X0 < 1; v.ChungPhai = v.X1 > L - 1; v.ChungDuoi = v.Y0 < 1; v.ChungTren = v.Y1 > B - 1;
                return v;
            }

            bool hoi = vp.MatGhep is MatGhepVanPhong.HoiDau or MatGhepVanPhong.HoiCuoi;
            // Dọc mặt ghép: theo trục xưởng (TuTruc → DenTruc đã chốt ở bước kiểm tra).
            var dsDoc = hoi ? l.TrucDoc : l.TrucNgang;
            var ta = l.Tim(hoi ? vp.TuTrucDoc : vp.TuTrucNgang); var tb = l.Tim(hoi ? vp.DenTrucDoc : vp.DenTrucNgang);
            if (ta == null || tb == null || dsDoc.All(t => t.Ten != ta.Ten) || dsDoc.All(t => t.Ten != tb.Ten)) return null;
            double s0 = Math.Min(ta.ToaDo, tb.ToaDo), s1 = Math.Max(ta.ToaDo, tb.ToaDo);
            var trucDoc = dsDoc.Where(t => t.ToaDo >= s0 - 0.5 && t.ToaDo <= s1 + 0.5).ToList();

            // Chiều sâu ra ngoài xưởng: mặt trước/sau lấy "rộng", hồi lấy "dài" (đúng phương chiều dài / rộng nhà).
            double lui = TinhLui(ct, qt);
            double sau = (hoi ? vp.Dai : vp.Rong) ?? SauMacDinh;
            sau = Math.Max(sau, lui + 3000);
            v.LuiHangSatXuong = lui;

            // Gốc và chiều ra ngoài theo mặt ghép.
            double goc; int chieu;
            switch (vp.MatGhep)
            {
                case MatGhepVanPhong.MatSau: goc = B; chieu = +1; break;
                case MatGhepVanPhong.HoiDau: goc = 0; chieu = -1; break;
                case MatGhepVanPhong.HoiCuoi: goc = L; chieu = +1; break;
                default: goc = 0; chieu = -1; break;
            }
            // Hàng cột theo chiều sâu: sát xưởng, hai mép hành lang giữa (cột nằm trong vách hành lang, không đứng giữa phòng), mép ngoài.
            // Hành lang đặt giữa khối như bố trí kiến trúc (làm tròn 100 mm theo toạ độ tuyệt đối).
            double hl = vp.RongHanhLang ?? 2000;
            double ra0 = Math.Min(goc, goc + chieu * sau), ra1 = Math.Max(goc, goc + chieu * sau);
            double hc0 = Math.Round(((ra0 + ra1 - hl) / 2) / 100) * 100, hc1 = hc0 + hl;
            var cacMuc = new List<double> { lui, sau };
            foreach (var hc in new[] { hc0, hc1 })
            {
                double m = Math.Abs(hc - goc);
                if (m > lui + 2000 && m < sau - 2000) cacMuc.Add(m);
            }
            cacMuc = cacMuc.Distinct().OrderBy(m => m).ToList();
            // Bước nào còn quá lớn thì chia đều thêm.
            for (int i = 0; i + 1 < cacMuc.Count; i++)
            {
                double d = cacMuc[i + 1] - cacMuc[i];
                if (d <= BuocSauToiDa + 1) continue;
                int k = (int)Math.Ceiling(d / BuocSauToiDa - 1e-9);
                var them = Enumerable.Range(1, k - 1).Select(j => Math.Round((cacMuc[i] + d * j / k) / 50) * 50).ToList();
                cacMuc.InsertRange(i + 1, them); i += them.Count;
            }
            var trucSau = cacMuc.Select((m, i) => new Truc("V" + (i + 1), hoi ? PhuongTruc.Ngang : PhuongTruc.Doc, goc + chieu * m, false, i))
                .OrderBy(t => t.ToaDo).ToList();
            double r0 = Math.Min(goc, goc + chieu * sau), r1 = Math.Max(goc, goc + chieu * sau);
            if (hoi)
            {
                v.X0 = r0; v.X1 = r1; v.Y0 = s0; v.Y1 = s1;
                v.TrucNgang.AddRange(trucSau); v.TrucDoc.AddRange(trucDoc);
                v.ChungTrai = chieu > 0; v.ChungPhai = chieu < 0;
            }
            else
            {
                v.X0 = s0; v.X1 = s1; v.Y0 = r0; v.Y1 = r1;
                v.TrucNgang.AddRange(trucDoc); v.TrucDoc.AddRange(trucSau);
                v.ChungDuoi = chieu > 0; v.ChungTren = chieu < 0;
            }
            return v;
        }
    }
}
