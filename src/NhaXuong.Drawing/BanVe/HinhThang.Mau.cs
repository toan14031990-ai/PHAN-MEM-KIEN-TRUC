using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Thang bộ trong buồng thang vẽ theo thang bộ của bản vẽ mẫu xưởng: hai vế song song, đường cắt đôi gãy khúc, tay vịn tô đặc
    /// quanh giếng thang và dọc tường, đường đi nét khuất vòng qua chiếu nghỉ. Cả thang là một block trên lớp NT-THANG.</summary>
    public sealed partial class HinhThang
    {
        /// <param name="tangChan">true: có thang đi lên từ tầng này (cắt ở <paramref name="caoCat"/>); false: tầng trên cùng, thấy trọn hai vế đi xuống.</param>
        /// <param name="coDuoi">Bên dưới còn một đợt thang (tầng 2 trở lên): vế sau thấy được, vẽ nét liền.</param>
        public void MatBangTheoMau(CauThangDinhVi ct, bool tangChan, double caoCat, bool coDuoi, string tenKhoi)
        {
            if (ct.Ve.Count < 2) { MatBang(ct, tangChan, caoCat); return; }
            // Tầng chân thấy hai vế dưới cùng, tầng trên cùng thấy hai vế trên cùng; các vế khác nằm trùng trên mặt bằng.
            var v1 = tangChan ? ct.Ve[0] : ct.Ve[ct.Ve.Count - 2];
            var v2 = tangChan ? ct.Ve[1] : ct.Ve[ct.Ve.Count - 1];
            double b = ct.B, w = ct.RongVe, g = ct.Gieng, W = 2 * w + g;
            double sA = Math.Min(v1.S0, v1.S1), sB = Math.Max(v1.S0, v1.S1);           // cổ bậc đầu, cổ bậc cuối vế lên
            double sC = Math.Min(v2.S0, v2.S1);                                        // cổ bậc cuối vế về
            var cn = ct.ChieuNghi.Where(c => !c.LaChieuToi).OrderByDescending(c => c.S1).First();
            double sNghi = cn.S1, sGiua = (sB + sNghi) / 2;

            var khoi = new KhoiVe { Ten = tenKhoi };
            // Toạ độ cục bộ của block: gốc thang, trục theo hướng thật trên mặt bằng (block chèn không xoay nên chữ, nét không bị lật).
            Diem K(double s, double t) { var d = ct.U * s + ct.V * t; return new Diem(d.X, d.Y); }
            void Net(string lop, double s0, double t0, double s1, double t1) => khoi.ThucThe.Add(new DuongThang(lop, K(s0, t0), K(s1, t1)));
            void Khoi(string lop, params (double S, double T)[] d)
            {
                var p = d.Select(x => K(x.S, x.T)).ToList();
                khoi.ThucThe.Add(new ToMau(lop, p, MauToMau.Dac));
            }

            // Vế lên: bậc dưới mặt cắt nét liền, trên mặt cắt nét khuất; đường cắt đôi chéo qua khoảng 1,5 bậc.
            int nThay = v1.SoBac;
            if (tangChan)
            {
                nThay = Math.Max(2, (int)Math.Floor(caoCat / ct.H + 1e-6));
                nThay = Math.Min(nThay, v1.SoBac - 1);
            }
            for (int i = 0; i < v1.SoBac; i++)
            {
                double s = v1.S0 + (v1.S1 >= v1.S0 ? i : -i) * b;
                Net(i < nThay || !tangChan ? Lop : LopKhuat, s, 0, s, w);
            }
            string lopVe2 = !tangChan || coDuoi ? Lop : LopKhuat;
            for (int i = 0; i < v2.SoBac; i++)
            {
                double s = v2.S0 + (v2.S1 >= v2.S0 ? i : -i) * b;
                Net(lopVe2, s, w + g, s, W);
            }
            if (tangChan)
            {
                double sc = sA + (nThay - 1) * b;
                foreach (double d in new[] { 0.0, 0.5 * b })
                {
                    // Nét cắt nghiêng từ mép ngoài về mép giếng, gãy khúc giữa vế.
                    double s0 = sc - 0.45 * b + d, s1 = sc + 1.45 * b + d, tm = w * 0.58;
                    double S(double t) => s0 + (s1 - s0) * t / w;
                    double z = 0.03 * w, x = 0.16 * b;
                    khoi.ThucThe.Add(new DaTuyen("KT-THANG-CAT", new[] { K(S(0), 0), K(S(tm - z), tm - z), K(S(tm) - x, tm), K(S(tm) + x * 1.4, tm), K(S(tm + z), tm + z), K(S(w), w) }, false));
                }
            }

            // Giếng thang và tay vịn 60 quanh giếng, tay vịn sát tường từ bậc đầu tới tường cuối.
            double g0 = Math.Min(sA, sC), g1 = sB;
            khoi.ThucThe.Add(new DaTuyen(Lop, new[] { K(g0, w), K(g1, w), K(g1, w + g), K(g0, w + g) }, true));
            double n = 90, m = 30;
            Khoi("KT-THANG-TAYVIN", (g0 - n, w - n), (g1 + n, w - n), (g1 + n, w - m), (g0 - n, w - m));
            Khoi("KT-THANG-TAYVIN", (g0 - n, w + g + m), (g1 + n, w + g + m), (g1 + n, w + g + n), (g0 - n, w + g + n));
            Khoi("KT-THANG-TAYVIN", (g0 - n, w - m), (g0 - m, w - m), (g0 - m, w + g + m), (g0 - n, w + g + m));
            Khoi("KT-THANG-TAYVIN", (g1 + m, w - m), (g1 + n, w - m), (g1 + n, w + g + m), (g1 + m, w + g + m));
            Khoi("KT-THANG-TAYVIN", (sA, 60), (sNghi, 60), (sNghi, 120), (sA, 120));

            // Đường đi: điểm đầu chấm tròn, mũi tên hở trên vế thấy; phần sau nét khuất vòng qua chiếu nghỉ tới cuối vế hai.
            double t1 = w * 0.5, t2 = w + g + w * 0.5, r = 60;
            khoi.ThucThe.Add(new DuongTron(LopMuiTen, K(sA, t1), r));
            khoi.ThucThe.Add(new DuongTron(LopMuiTen, K(sA, t1), r / 2));
            string lopSau = tangChan ? LopKhuat : LopMuiTen;
            if (tangChan)
            {
                double sm = sA + Math.Max(1, nThay - 1.6) * b;
                Net(LopMuiTen, sA + r, t1, sm, t1);
                foreach (double k in new[] { -1.0, 1.0 })
                {
                    double x = 0.25 * b, y = 0.13 * w * k;
                    Khoi("KT-THANG-CAT", (sm, t1), (sm - x, t1 + y), (sm - x - 32, t1 + y), (sm - 34, t1));
                }
                Net(lopSau, sA + (nThay + 1.2) * b, t1, sGiua, t1);
            }
            else Net(lopSau, sA + r, t1, sGiua, t1);
            Net(lopSau, sGiua, t1, sGiua, t2);
            Net(lopSau, sGiua, t2, sC, t2);
            Net(lopSau, sC, t2, sC + b, t2 - 0.42 * w);
            Net(lopSau, sC, t2, sC + b, t2 + 0.42 * w);

            var hop = ct.HopBao;
            khoi.RongX = hop.X1 - hop.X0; khoi.CaoY = hop.Y1 - hop.Y0;
            _to.Khoi[tenKhoi] = khoi;
            _to.Them(new ChenKhoi { Lop = "KT-THANG", TenKhoi = tenKhoi, ViTri = _m(ct.Goc) });
        }
    }
}
