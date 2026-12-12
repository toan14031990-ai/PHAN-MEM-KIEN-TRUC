using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Structural.Btct
{
    /// <summary>Một đại lượng phần mềm tính cho bài kiểm chứng (so với tính tay độc lập trong tools/kiem_chung_btct.py).</summary>
    public sealed record GiaTriKiemChung(string CauKien, string Ma, string Ten, string DonVi, double GiaTri);

    /// <summary>Các cấu kiện mẫu kiểm chứng (số liệu lấy từ kết quả thiết kế mẫu 3, làm tròn như in trong thuyết minh, và một bài cột
    /// nén lệch tâm bé, một móng cọc). Hàm này chỉ gọi các hàm tính của phần mềm; lời giải tay viết độc lập bằng Python.</summary>
    public static class KiemChungBtct
    {
        public static List<GiaTriKiemChung> TinhPhanMem(CauHinhBtct? ch = null)
        {
            ch ??= CauHinhBtct.MacDinh();
            var bt = ch.LayBeTong("B20"); var cb400 = ch.LayThep("CB400-V"); var cb240 = ch.LayThep("CB240-T");
            var kq = new List<GiaTriKiemChung>();
            void Th(string ck, string ma, string ten, string dv, double v) => kq.Add(new GiaTriKiemChung(ck, ma, ten, dv, v));
            double A(int n, double d) => n * TinhTietDien.DienTich(d);

            // 1. Cột biên C-A mẫu 3 (khung 7, chân cột, THCL002) – nén lệch tâm lớn, x < 2a'
            {
                const string ck = "C1 – Cột biên C-A (mẫu 3)";
                var r = TinhCot.KiemTra(60.3e3, 107.4e6, 5.3e6, 78.8e3, 300, 400, 47, A(4, 18), 7224, 10836, bt, cb400);
                Th(ck, "eta", "Hệ số uốn dọc η", "", r.Eta);
                Th(ck, "x", "Chiều cao vùng nén x", "mm", r.X);
                Th(ck, "Ne", "N·e' (tác dụng)", "kNm", r.NeVe / 1e6);
                Th(ck, "Mgh", "Rs·As·zs (khả năng)", "kNm", r.MGh / 1e6);
                Th(ck, "heSo", "Hệ số sử dụng", "", r.HeSo);
            }
            // 2. Cột nén lệch tâm bé (bài tự lập: 300×400, 3Ø22 mỗi phía, l = l0 = 3,6 m)
            {
                const string ck = "C2 – Cột nén lệch tâm bé (bài tự lập)";
                var r = TinhCot.KiemTra(1500e3, 60e6, 30e6, 1000e3, 300, 400, 40, A(3, 22), 3600, 3600, bt, cb400);
                Th(ck, "eta", "Hệ số uốn dọc η", "", r.Eta);
                Th(ck, "x", "Chiều cao vùng nén x", "mm", r.X);
                Th(ck, "sigmaS", "Ứng suất cốt thép As σs", "MPa", r.SigmaS);
                Th(ck, "Ne", "N·e (tác dụng)", "kNm", r.NeVe / 1e6);
                Th(ck, "Mgh", "[N·e] (khả năng)", "kNm", r.MGh / 1e6);
                Th(ck, "heSo", "Hệ số sử dụng", "", r.HeSo);
            }
            // 3. Dầm mái (kèo BTCT) mẫu 3: 250×1000, dưới 3Ø28 (a = 49), trên 2Ø14 (a' = 42)
            {
                const string ck = "D1 – Dầm mái 18 m (mẫu 3)";
                double h0 = 1000 - 49;
                var u = TinhTietDien.Uon(393.1e6, 250, h0, 42, bt, cb400);
                Th(ck, "alphaM", "αm", "", u.AlphaM);
                Th(ck, "AsYc", "As yêu cầu", "mm²", u.AsYc);
                var (mgh, _) = TinhTietDien.MGh(250, h0, A(3, 28), A(2, 14), 42, bt, cb400);
                Th(ck, "Mgh", "Mgh với 3Ø28 + 2Ø14", "kNm", mgh / 1e6);
                var c = TinhTietDien.Cat(88.5e3, 250, h0, new CotDai(2, 8, 300), bt, cb240);
                Th(ck, "Qb", "Qb tại c nguy hiểm", "kN", c.Qb / 1e3);
                Th(ck, "Qsw", "Qsw", "kN", c.Qsw / 1e3);
                Th(ck, "Qgh", "Qb + Qsw", "kN", c.QGh / 1e3);
                var nut = TinhTietDien.Nut(274.7e6, 344.1e6, 250, 1000, h0, 49, new NhomThanh(3, 28, 1, A(3, 28)), A(2, 14), 42, bt, cb400, ch);
                Th(ck, "sigmaSL", "σs dài hạn", "MPa", nut.SigmaSL);
                Th(ck, "sigmaS", "σs toàn bộ", "MPa", nut.SigmaS);
                Th(ck, "acrc1", "acrc,1 (dài hạn)", "mm", nut.Acrc1);
                Th(ck, "acrc", "acrc (ngắn hạn)", "mm", nut.Acrc1 + nut.Acrc2 - nut.Acrc3);
            }
            // 4. Móng đơn M1 mẫu 3: L × B × H = 2,3 × 1,5 × 0,4 m, cổ 0,6 × 0,5, D = 1,5 m, R = 120 kPa
            {
                const string ck = "M1 – Móng đơn cột biên (mẫu 3)";
                var v = new DauVaoMong
                {
                    Ma = "M1", CoL = 0.6, CoB = 0.5, D = 1.5, R = 120, E0 = 10000, GammaDat = 18, LunGioiHan = 0.08,
                    TieuChuan = { new TaiMong("tc1", 226.2, 16.1, 6.9), new TaiMong("tc2", 209.8, 48.3, 12.8), new TaiMong("tc3", 72.2, 63.2, 11.3) },
                    TinhToan = { new TaiMong("tt1", 249.6, 66.5, 17), new TaiMong("tt2", 60.3, 136.5, 29.1), new TaiMong("tt3", 263.1, 18.3, 7.9) },
                };
                var m = TinhMong.DanhGia(v, 2.3, 1.5, 0.4, v.TieuChuan, v.TinhToan, ch.LayBeTong("B20"), cb400, ch, true)!;
                Th(ck, "ptb", "ptb lớn nhất", "kPa", m.PTb);
                Th(ck, "pmax", "pmax", "kPa", m.PMax);
                Th(ck, "pmin", "pmin", "kPa", m.PMin);
                Th(ck, "S", "Độ lún tâm móng", "mm", m.Lun * 1000);
                var kChoc = m.Tm.KiemTra.First(k => k.Ten == "Chọc thủng");
                Th(ck, "chocThung", "F/Fb,ult + M/Mb,ult", "", kChoc.TacDung);
                var kL = m.Tm.KiemTra.First(k => k.Ten == "Cốt thép phương L");
                Th(ck, "AsL", "As yêu cầu phương L (cả bề rộng B)", "mm²", kL.TacDung);
            }
            // 5. Móng cọc: 4 cọc 300×300, lưới 2×2 khoảng cách 0,9 m, N = 900 kN, M = 120 kNm
            {
                const string ck = "MC – Móng cọc 4 cọc (bài tự lập)";
                var coc = new CocCh { Canh = 300, ChieuDai = 12000, SucChiuTai = 400, TyLeSucKhangNho = 0.3, HeSoTangN = 1.2, KhoangCachMin = 3, TamCocDenMepDai = 1, HDaiMin = 500 };
                var v = new DauVaoMong { Ma = "MC", CoL = 0.5, CoB = 0.4, D = 1.5, R = 80, DungCoc = true, TinhToan = { new TaiMong("tt", 900, 120, 20) }, TieuChuan = { new TaiMong("tc", 780, 100, 17) } };
                var m = TinhMong.ThietKeMongCoc(v, coc, ch.LayBeTong("B20"), cb400, ch)!;
                Th(ck, "n", "Số cọc chọn", "", m.SoCoc);
                Th(ck, "Pmax", "Pmax", "kN", m.PCocMax);
                Th(ck, "Pmin", "Pmin", "kN", m.PCocMin);
                Th(ck, "L", "Cạnh đài L", "mm", m.L * 1000);
                Th(ck, "B", "Cạnh đài B", "mm", m.B * 1000);
            }
            // 6. Ô bản sàn: hệ số mô men tấm (so với bảng Timoshenko)
            {
                const string ck = "S1 – Hệ số ô bản (tấm Kirchhoff)";
                var t1 = TamKirchhoff.Giai(6, 6, new[] { false, false, false, false }, 0.3);
                Th(ck, "vuongKhop", "Tấm vuông tựa khớp: αM giữa", "", t1.AlphaX);
                Th(ck, "vuongKhopW", "Tấm vuông tựa khớp: αw (w·D/(q·l⁴))", "", t1.AlphaW);
                var t2 = TamKirchhoff.Giai(6, 6, new[] { true, true, true, true }, 0.3);
                Th(ck, "vuongNgam", "Tấm vuông ngàm 4 cạnh: αM giữa", "", t2.AlphaX);
                Th(ck, "vuongNgamMep", "Tấm vuông ngàm 4 cạnh: αM mép", "", t2.AlphaXTrai);
                var t3 = TamKirchhoff.Giai(4, 8, new[] { false, false, false, false }, 0.3);
                Th(ck, "chuNhat2", "Tấm 1:2 tựa khớp: αM phương ngắn", "", t3.AlphaX);
            }
            return kq;
        }
    }
}
