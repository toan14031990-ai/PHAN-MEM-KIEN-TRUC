using System;
using System.Collections.Generic;
using System.Linq;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;

namespace CapPhep.Core.QuyTac
{
    /// <summary>Hạng nguy hiểm cháy và cháy nổ theo QCVN 06:2022/BXD (SĐ1:2023) Phụ lục C.</summary>
    public sealed class XacDinhHangChayNo
    {
        private readonly CauHinhHangChayNo _ch;
        public XacDinhHangChayNo(CauHinhCapPhep ch) { _ch = ch.QuyTac.HangChayNo; }

        /// <summary>Hạng C1…C4 theo tải trọng cháy riêng (Bảng C.1).</summary>
        public string HangC(double taiTrongChay)
        {
            foreach (var b in _ch.TaiTrongChayC.Bac)
                if (taiTrongChay > b.Tu) return b.Hang;
            return "E";
        }

        /// <summary>Hạng gian phòng đã chuẩn hóa: A, B, C1…C4, D, E hoặc KPH.</summary>
        public string HangGianPhong(GianPhong g, string? hangGoiY)
        {
            var h = (g.Hang ?? "").Trim().ToUpperInvariant();
            if (h == "C" || (h == "" && g.TaiTrongChay != null))
                return g.TaiTrongChay is double q ? HangC(q) : "C1";
            if (h == "") h = (hangGoiY ?? "KPH").ToUpperInvariant();
            if (h == "C") return "C1";
            return h;
        }

        /// <summary>Hạng của nhà theo mục C.2 từ danh sách gian phòng. Trả hạng và lời diễn giải.</summary>
        public (string hang, string dienGiai) HangNha(IList<GianPhong> phong, string? hangGoiY)
        {
            var dsHang = phong.Select(p => (p, h: HangGianPhong(p, hangGoiY))).ToList();
            double S = dsHang.Sum(x => x.p.DienTich);
            if (S <= 0) return ("E", "Không có diện tích gian phòng.");
            double Tong(params string[] hs) => dsHang.Where(x => hs.Contains(x.h)).Sum(x => x.p.DienTich);
            bool DeuCoCCTD(params string[] hs) => dsHang.Where(x => hs.Contains(x.h)).All(x => x.p.CoChuaChayTuDong);
            string Pt(double s) => $"{s:0.#} m² = {s / S * 100:0.#} % của {S:0.#} m²";

            var nA = _ch.NguongNha("A");
            double sA = Tong("A");
            if (sA > 0 && (sA > nA.TyLe * S || sA > nA.DienTich))
            {
                if (sA <= nA.NgoaiLeTyLe * S && sA <= nA.NgoaiLeDienTich && DeuCoCCTD("A"))
                { /* C.2.1.2: không xếp hạng A */ }
                else return ("A", $"Gian phòng hạng A: {Pt(sA)} > 5 % hoặc > 200 m² (QCVN 06 mục C.2.1.1).");
            }

            var nB = _ch.NguongNha("B");
            double sAB = Tong("A", "B");
            if (sAB > 0 && (sAB > nB.TyLe * S || sAB > nB.DienTich))
            {
                if (sAB <= nB.NgoaiLeTyLe * S && sAB <= nB.NgoaiLeDienTich && DeuCoCCTD("A", "B"))
                { }
                else return ("B", $"Gian phòng hạng A, B: {Pt(sAB)} > 5 % hoặc > 200 m² (QCVN 06 mục C.2.2.1).");
            }

            var nC = _ch.NguongNha("C");
            double sC = Tong("A", "B", "C1", "C2", "C3");
            double tyLeC = sAB > 0 ? nC.TyLe : (nC.TyLeKhongCoAB ?? nC.TyLe);
            if (sC > 0 && sC > tyLeC * S)
            {
                if (sC <= nC.NgoaiLeTyLe * S && sC <= nC.NgoaiLeDienTich && DeuCoCCTD("A", "B", "C1", "C2", "C3"))
                { }
                else return ("C", $"Gian phòng hạng A, B, C1–C3: {Pt(sC)} > {tyLeC * 100:0} % (QCVN 06 mục C.2.3.1).");
            }

            var nD = _ch.NguongNha("D");
            double sD = Tong("A", "B", "C1", "C2", "C3", "D");
            if (sD > 0 && sD > nD.TyLe * S)
            {
                if (sD <= nD.NgoaiLeTyLe * S && sD <= nD.NgoaiLeDienTich && DeuCoCCTD("A", "B", "C1", "C2", "C3"))
                { }
                else return ("D", $"Gian phòng hạng A, B, C1–C3, D: {Pt(sD)} > 5 % (QCVN 06 mục C.2.4.1).");
            }
            return ("E", "Không thuộc hạng A, B, C, D (QCVN 06 mục C.2.5).");
        }
    }
}
