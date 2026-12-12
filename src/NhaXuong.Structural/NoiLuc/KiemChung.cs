using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using NhaXuong.Structural.TaiTrong;

namespace NhaXuong.Structural.NoiLuc
{
    /// <summary>Một so sánh: đại lượng phần mềm tính với đáp án giải tích.</summary>
    public sealed record DongKiemChung(string Bai, string DaiLuong, string DonVi, double DapAn, double PhanMem, string CongThuc)
    {
        public double SaiSoTuongDoi => Math.Abs(DapAn) < 1e-12 ? Math.Abs(PhanMem - DapAn) : Math.Abs(PhanMem - DapAn) / Math.Abs(DapAn);
    }

    /// <summary>Bài mẫu có lời giải tay (công thức sức bền vật liệu, cơ học kết cấu – phương pháp lực, bảng Kleinlogel)
    /// để kiểm chứng bộ giải. Các bài chỉ xét uốn dùng A rất lớn để bỏ biến dạng dọc trục đúng như giả thiết của lời giải tay.</summary>
    public static class KiemChung
    {
        public const double E = 2.1e8;      // kN/m² (thép)
        public const double I = 2.0e-4;     // m⁴
        public const double ALon = 1.0e4;   // m² – "vô cùng cứng dọc trục"

        public sealed record Bai(string Ma, string Ten, string MoTa);

        public static readonly List<Bai> DanhSach = new()
        {
            new("B1", "Dầm đơn giản, tải phân bố đều", "L = 6 m, q = 10 kN/m, gối khớp + gối di động"),
            new("B2", "Dầm công xôn, lực tập trung ở đầu tự do", "L = 4 m, P = 20 kN"),
            new("B3", "Dầm hai đầu ngàm, tải phân bố đều", "L = 6 m, q = 10 kN/m"),
            new("B4", "Dầm một đầu ngàm một đầu khớp, lực tập trung giữa nhịp", "L = 6 m, P = 40 kN; giải hai cách: gối di động, và ngàm + khớp đầu thanh"),
            new("B5", "Dầm liên tục 2 nhịp bằng nhau, tải phân bố đều", "L = 2 × 5 m, q = 12 kN/m"),
            new("B6", "Dầm đơn giản, tải tam giác 0 → q", "L = 6 m, q = 18 kN/m; mô men lớn nhất trong thân thanh"),
            new("B7", "Thanh chịu nén dọc trục", "L = 5 m, P = 100 kN, A = 0,01 m²"),
            new("B8", "Khung cổng chữ nhật chân ngàm, lực ngang ở đỉnh cột", "h = 6 m, L = 12 m, I_dầm = 2 I_cột, H = 30 kN (Kleinlogel)"),
            new("B9", "Khung cổng chữ nhật chân khớp, tải đều trên dầm", "h = 6 m, L = 12 m, I_dầm = 2 I_cột, q = 10 kN/m (Kleinlogel)"),
            new("B10", "Khung cổng chữ nhật chân ngàm, tải đều trên dầm", "h = 6 m, L = 12 m, I_dầm = 2 I_cột, q = 10 kN/m (Kleinlogel)"),
            new("B11", "Khung cổng mái dốc hai khớp, tải đứng đều theo mặt bằng", "L = 24 m, h = 8 m, f = 1,2 m, I_kèo = 1,5 I_cột, q = 6 kN/m (phương pháp lực)"),
            new("B12", "Khung cổng mái dốc ba khớp, tải đứng đều theo mặt bằng", "L = 24 m, h = 8 m, f = 1,2 m, q = 6 kN/m (tĩnh định)"),
            new("B13", "Dầm đơn giản, mô men tập trung ở gối", "L = 6 m, M = 30 kNm tại gối trái"),
        };

        private static TietDienTinh Td(double i = I, double a = ALon) => new() { Ten = "kiểm chứng", E = E, A = a, I = i };

        /// <summary>Chạy toàn bộ bài mẫu, trả các dòng so sánh.</summary>
        public static List<DongKiemChung> Chay()
        {
            var ds = new List<DongKiemChung>();
            double EI = E * I;

            // B1 ─ dầm đơn giản, tải đều (2 thanh để có nút giữa nhịp)
            {
                double L = 6, q = 10;
                var s = new SoDoTinh { Ten = "B1" };
                int a = s.ThemNut(0, 0, LoaiGoi.Khop), m = s.ThemNut(L / 2, 0), b = s.ThemNut(L, 0, LoaiGoi.Truot);
                int t1 = s.ThemThanh(a, m, Td()), t2 = s.ThemThanh(m, b, Td());
                var th = s.LayTruongHop("q");
                th.Thanh.Add(new TaiThanh(t1, 0, -q, 0, -q)); th.Thanh.Add(new TaiThanh(t2, 0, -q, 0, -q));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B1", "M giữa nhịp", "kNm", q * L * L / 8, g.NoiLucTai("q", t1, L / 2).M, "qL²/8"));
                ds.Add(new("B1", "V tại gối trái", "kN", q * L / 2, g.NoiLucTai("q", t1, 0).V, "qL/2"));
                ds.Add(new("B1", "Phản lực đứng gối phải", "kN", q * L / 2, g.LayKetQua("q").PhanLuc[b][1], "qL/2"));
                ds.Add(new("B1", "Độ võng giữa nhịp", "mm", -5 * q * Math.Pow(L, 4) / (384 * EI) * 1000, g.ChuyenViNut("q", m).UZ * 1000, "5qL⁴/(384EI)"));
                ds.Add(new("B1", "Góc xoay gối trái", "rad", -q * L * L * L / (24 * EI), g.ChuyenViNut("q", a).Xoay, "qL³/(24EI)"));
            }

            // B2 ─ công xôn
            {
                double L = 4, P = 20;
                var s = new SoDoTinh { Ten = "B2" };
                int a = s.ThemNut(0, 0, LoaiGoi.Ngam), b = s.ThemNut(L, 0);
                int t = s.ThemThanh(a, b, Td());
                s.LayTruongHop("P").Nut.Add(new TaiNut(b, 0, -P, 0));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B2", "M tại ngàm", "kNm", -P * L, g.NoiLucTai("P", t, 0).M, "−PL"));
                ds.Add(new("B2", "Mô men phản lực ngàm", "kNm", P * L, g.LayKetQua("P").PhanLuc[a][2], "PL"));
                ds.Add(new("B2", "Độ võng đầu tự do", "mm", -P * L * L * L / (3 * EI) * 1000, g.ChuyenViNut("P", b).UZ * 1000, "PL³/(3EI)"));
                ds.Add(new("B2", "Góc xoay đầu tự do", "rad", -P * L * L / (2 * EI), g.ChuyenViNut("P", b).Xoay, "PL²/(2EI)"));
            }

            // B3 ─ hai đầu ngàm
            {
                double L = 6, q = 10;
                var s = new SoDoTinh { Ten = "B3" };
                int a = s.ThemNut(0, 0, LoaiGoi.Ngam), m = s.ThemNut(L / 2, 0), b = s.ThemNut(L, 0, LoaiGoi.Ngam);
                int t1 = s.ThemThanh(a, m, Td()), t2 = s.ThemThanh(m, b, Td());
                var th = s.LayTruongHop("q");
                th.Thanh.Add(new TaiThanh(t1, 0, -q, 0, -q)); th.Thanh.Add(new TaiThanh(t2, 0, -q, 0, -q));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B3", "M tại ngàm", "kNm", -q * L * L / 12, g.NoiLucTai("q", t1, 0).M, "−qL²/12"));
                ds.Add(new("B3", "M giữa nhịp", "kNm", q * L * L / 24, g.NoiLucTai("q", t2, 0).M, "qL²/24"));
                ds.Add(new("B3", "Độ võng giữa nhịp", "mm", -q * Math.Pow(L, 4) / (384 * EI) * 1000, g.ChuyenViNut("q", m).UZ * 1000, "qL⁴/(384EI)"));
            }

            // B4 ─ ngàm + khớp, lực giữa nhịp; cách 2 dùng khớp đầu thanh
            for (int cach = 1; cach <= 2; cach++)
            {
                double L = 6, P = 40;
                var s = new SoDoTinh { Ten = "B4" };
                int a = s.ThemNut(0, 0, LoaiGoi.Ngam), m = s.ThemNut(L / 2, 0), b = s.ThemNut(L, 0, cach == 1 ? LoaiGoi.Truot : LoaiGoi.Ngam);
                int t1 = s.ThemThanh(a, m, Td()), t2 = s.ThemThanh(m, b, Td(), khopCuoi: cach == 2);
                s.LayTruongHop("P").Nut.Add(new TaiNut(m, 0, -P, 0));
                var g = GiaiKhung.Giai(s);
                string ten = cach == 1 ? "B4" : "B4 (khớp đầu thanh)";
                ds.Add(new(ten, "M tại ngàm", "kNm", -3 * P * L / 16, g.NoiLucTai("P", t1, 0).M, "−3PL/16"));
                ds.Add(new(ten, "M dưới lực", "kNm", 5 * P * L / 32, g.NoiLucTai("P", t2, 0).M, "5PL/32"));
                ds.Add(new(ten, "Phản lực gối khớp", "kN", 5 * P / 16, g.LayKetQua("P").PhanLuc[b][1], "5P/16"));
                if (cach == 2) ds.Add(new(ten, "M tại đầu khớp", "kNm", 0, g.NoiLucTai("P", t2, L / 2).M, "0"));
            }

            // B5 ─ dầm liên tục 2 nhịp
            {
                double L = 5, q = 12;
                var s = new SoDoTinh { Ten = "B5" };
                int a = s.ThemNut(0, 0, LoaiGoi.Khop), b = s.ThemNut(L, 0, LoaiGoi.Truot), c = s.ThemNut(2 * L, 0, LoaiGoi.Truot);
                int t1 = s.ThemThanh(a, b, Td()), t2 = s.ThemThanh(b, c, Td());
                var th = s.LayTruongHop("q");
                th.Thanh.Add(new TaiThanh(t1, 0, -q, 0, -q)); th.Thanh.Add(new TaiThanh(t2, 0, -q, 0, -q));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B5", "M tại gối giữa", "kNm", -q * L * L / 8, g.NoiLucTai("q", t1, L).M, "−qL²/8"));
                ds.Add(new("B5", "Phản lực gối biên", "kN", 3 * q * L / 8, g.LayKetQua("q").PhanLuc[a][1], "3qL/8"));
                ds.Add(new("B5", "Phản lực gối giữa", "kN", 10 * q * L / 8, g.LayKetQua("q").PhanLuc[b][1], "10qL/8"));
                ds.Add(new("B5", "M dương lớn nhất (x = 3L/8)", "kNm", 9 * q * L * L / 128, g.NoiLucTai("q", t1, 3 * L / 8).M, "9qL²/128"));
            }

            // B6 ─ tải tam giác
            {
                double L = 6, q = 18;
                var s = new SoDoTinh { Ten = "B6" };
                int a = s.ThemNut(0, 0, LoaiGoi.Khop), b = s.ThemNut(L, 0, LoaiGoi.Truot);
                int t = s.ThemThanh(a, b, Td());
                s.LayTruongHop("q").Thanh.Add(new TaiThanh(t, 0, 0, 0, -q));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B6", "Phản lực gối trái", "kN", q * L / 6, g.LayKetQua("q").PhanLuc[a][1], "qL/6"));
                ds.Add(new("B6", "Phản lực gối phải", "kN", q * L / 3, g.LayKetQua("q").PhanLuc[b][1], "qL/3"));
                ds.Add(new("B6", "M lớn nhất tại x = L/√3", "kNm", q * L * L / (9 * Math.Sqrt(3)), g.NoiLucTai("q", t, L / Math.Sqrt(3)).M, "qL²/(9√3)"));
                ds.Add(new("B6", "V tại x = L/√3", "kN", 0, g.NoiLucTai("q", t, L / Math.Sqrt(3)).V, "0"));
            }

            // B7 ─ nén dọc trục
            {
                double L = 5, P = 100, A = 0.01;
                var s = new SoDoTinh { Ten = "B7" };
                int a = s.ThemNut(0, 0, LoaiGoi.Ngam), b = s.ThemNut(0, L);
                int t = s.ThemThanh(a, b, Td(I, A));
                s.LayTruongHop("P").Nut.Add(new TaiNut(b, 0, -P, 0));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B7", "Lực dọc", "kN", -P, g.NoiLucTai("P", t, L / 2).N, "−P"));
                ds.Add(new("B7", "Co ngắn đỉnh cột", "mm", -P * L / (E * A) * 1000, g.ChuyenViNut("P", b).UZ * 1000, "PL/(EA)"));
            }

            // B8–B10 ─ khung cổng chữ nhật, I_dầm = 2 I_cột
            double hP = 6, LP = 12, i1 = I, i2 = 2 * I, kP = i2 * hP / (i1 * LP);
            SoDoTinh Cong(LoaiGoi goi, out int[] nut, out int[] thanh)
            {
                var s = new SoDoTinh();
                int a = s.ThemNut(0, 0, goi), b = s.ThemNut(0, hP), c = s.ThemNut(LP, hP), d = s.ThemNut(LP, 0, goi);
                nut = new[] { a, b, c, d };
                thanh = new[] { s.ThemThanh(a, b, Td(i1)), s.ThemThanh(b, c, Td(i2)), s.ThemThanh(d, c, Td(i1)) };
                return s;
            }
            {
                double H = 30;
                var s = Cong(LoaiGoi.Ngam, out var n, out var t);
                s.LayTruongHop("H").Nut.Add(new TaiNut(n[1], H, 0, 0));
                var g = GiaiKhung.Giai(s);
                double mA = H * hP / 2 * (3 * kP + 1) / (6 * kP + 1), mB = H * hP / 2 * 3 * kP / (6 * kP + 1);
                ds.Add(new("B8", "|M| chân cột", "kNm", mA, Math.Abs(g.NoiLucTai("H", t[0], 0).M), "Hh/2·(3k+1)/(6k+1)"));
                ds.Add(new("B8", "|M| đỉnh cột", "kNm", mB, Math.Abs(g.NoiLucTai("H", t[0], hP).M), "Hh/2·3k/(6k+1)"));
                ds.Add(new("B8", "Phản lực ngang mỗi chân", "kN", -H / 2, g.LayKetQua("H").PhanLuc[n[0]][0], "H/2"));
                ds.Add(new("B8", "Phản lực đứng chân phải", "kN", (H * hP - 2 * mA) / LP, g.LayKetQua("H").PhanLuc[n[3]][1], "(H·h − 2M_chân)/L"));
            }
            {
                double q = 10;
                var s = Cong(LoaiGoi.Khop, out var n, out var t);
                s.LayTruongHop("q").Thanh.Add(new TaiThanh(t[1], 0, -q, 0, -q));
                var g = GiaiKhung.Giai(s);
                double mB = q * LP * LP / (4 * (2 * kP + 3));
                ds.Add(new("B9", "M góc khung", "kNm", -mB, g.NoiLucTai("q", t[1], 0).M, "−qL²/(4(2k+3))"));
                ds.Add(new("B9", "M giữa dầm", "kNm", q * LP * LP / 8 - mB, g.NoiLucTai("q", t[1], LP / 2).M, "qL²/8 − M_B"));
                ds.Add(new("B9", "Lực xô ngang chân cột", "kN", mB / hP, g.LayKetQua("q").PhanLuc[n[0]][0], "M_B/h"));
            }
            {
                double q = 10;
                var s = Cong(LoaiGoi.Ngam, out var n, out var t);
                s.LayTruongHop("q").Thanh.Add(new TaiThanh(t[1], 0, -q, 0, -q));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B10", "M góc khung", "kNm", -q * LP * LP / (6 * (kP + 2)), g.NoiLucTai("q", t[1], 0).M, "−qL²/(6(k+2))"));
                ds.Add(new("B10", "M chân cột", "kNm", q * LP * LP / (12 * (kP + 2)), g.NoiLucTai("q", t[0], 0).M, "qL²/(12(k+2))"));
                ds.Add(new("B10", "M giữa dầm", "kNm", q * LP * LP / 8 - q * LP * LP / (6 * (kP + 2)), g.NoiLucTai("q", t[1], LP / 2).M, "qL²/8 − M_B"));
            }

            // B11–B12 ─ khung cổng mái dốc
            double LG = 24, hG = 8, fG = 1.2, qG = 6, iC = I, iK = 1.5 * I, l2 = LG / 2, sK = Math.Sqrt(l2 * l2 + fG * fG), cosA = l2 / sK;
            SoDoTinh MaiDoc(bool baKhop, out int[] nut, out int[] thanh)
            {
                var s = new SoDoTinh();
                int a = s.ThemNut(0, 0, LoaiGoi.Khop), b = s.ThemNut(0, hG), c = s.ThemNut(l2, hG + fG), d = s.ThemNut(LG, hG), e = s.ThemNut(LG, 0, LoaiGoi.Khop);
                nut = new[] { a, b, c, d, e };
                thanh = new[] { s.ThemThanh(a, b, Td(iC)), s.ThemThanh(b, c, Td(iK), khopCuoi: baKhop), s.ThemThanh(c, d, Td(iK), khopDau: baKhop), s.ThemThanh(e, d, Td(iC)) };
                // tải đứng q theo mặt bằng = q·cos α theo chiều dài kèo
                var th = s.LayTruongHop("q");
                th.Thanh.Add(new TaiThanh(thanh[1], 0, -qG * cosA, 0, -qG * cosA));
                th.Thanh.Add(new TaiThanh(thanh[2], 0, -qG * cosA, 0, -qG * cosA));
                return s;
            }
            {
                var s = MaiDoc(false, out var n, out var t);
                var g = GiaiKhung.Giai(s);
                double k = iK / iC * hG / sK, phi = fG / hG;
                double H = qG * LG * LG * (8 + 5 * phi) / (32 * hG * (k + 3 + 3 * phi + phi * phi));
                ds.Add(new("B11", "Lực xô ngang H", "kN", H, g.LayKetQua("q").PhanLuc[n[0]][0], "qL²(8+5φ)/(32h(k+3+3φ+φ²))"));
                ds.Add(new("B11", "M góc khung", "kNm", -H * hG, g.NoiLucTai("q", t[1], 0).M, "−H·h"));
                ds.Add(new("B11", "M đỉnh nóc", "kNm", qG * LG * LG / 8 - H * (hG + fG), g.NoiLucTai("q", t[2], 0).M, "qL²/8 − H(h+f)"));
                ds.Add(new("B11", "Phản lực đứng mỗi chân", "kN", qG * LG / 2, g.LayKetQua("q").PhanLuc[n[0]][1], "qL/2"));
            }
            {
                var s = MaiDoc(true, out var n, out var t);
                var g = GiaiKhung.Giai(s);
                double H = qG * LG * LG / (8 * (hG + fG));
                ds.Add(new("B12", "Lực xô ngang H", "kN", H, g.LayKetQua("q").PhanLuc[n[0]][0], "qL²/(8(h+f))"));
                ds.Add(new("B12", "M góc khung", "kNm", -H * hG, g.NoiLucTai("q", t[1], 0).M, "−H·h"));
                ds.Add(new("B12", "M tại khớp nóc", "kNm", 0, g.NoiLucTai("q", t[1], sK).M, "0"));
                ds.Add(new("B12", "N trong kèo tại nóc", "kN", -H * cosA, g.NoiLucTai("q", t[1], sK).N, "−H·cos α (V = 0 tại nóc)"));
            }

            // B13 ─ mô men tập trung ở gối
            {
                double L = 6, M = 30;
                var s = new SoDoTinh { Ten = "B13" };
                int a = s.ThemNut(0, 0, LoaiGoi.Khop), b = s.ThemNut(L, 0, LoaiGoi.Truot);
                int t = s.ThemThanh(a, b, Td());
                s.LayTruongHop("M").Nut.Add(new TaiNut(a, 0, 0, M));
                var g = GiaiKhung.Giai(s);
                ds.Add(new("B13", "M tại gối trái", "kNm", -M, g.NoiLucTai("M", t, 0).M, "−M (ngược chiều kim đồng hồ làm căng thớ trên)"));
                ds.Add(new("B13", "Phản lực gối phải", "kN", -M / L, g.LayKetQua("M").PhanLuc[b][1], "−M/L"));
                ds.Add(new("B13", "Góc xoay gối trái", "rad", M * L / (3 * EI), g.ChuyenViNut("M", a).Xoay, "ML/(3EI)"));
            }
            return ds;
        }

        private static string So(double v)
        {
            if (Math.Abs(v) < 1e-12) return "0";
            double a = Math.Abs(v);
            string f = a >= 100 ? "0.000" : a >= 1 ? "0.0000" : a >= 0.01 ? "0.000000" : "0.000E+0";
            return v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
        }

        public static BangTinh Bang(List<DongKiemChung> ds)
        {
            var b = new BangTinh { Ten = "KiemChung", TieuDe = "KIỂM CHỨNG BỘ GIẢI KHUNG PHẲNG – SO VỚI LỜI GIẢI TAY", Cot = { "Bài", "Đại lượng", "Đơn vị", "Công thức", "Đáp án", "Phần mềm", "Sai số tương đối" }, DoRong = { 22, 34, 8, 34, 16, 16, 16 } };
            foreach (var d in ds) b.Them(d.Bai, d.DaiLuong, d.DonVi, d.CongThuc, d.DapAn, d.PhanMem, d.SaiSoTuongDoi);
            foreach (var x in DanhSach) b.GhiChu.Add($"{x.Ma}: {x.Ten} – {x.MoTa}.");
            b.GhiChu.Add($"Thép E = {E:0} kN/m², I = {I} m⁴; các bài uốn lấy A = {ALon} m² để bỏ biến dạng dọc trục như giả thiết lời giải tay. Dấu M: dương căng thớ dưới (thanh ngang trái → phải); cột đi từ chân lên đỉnh, M dương căng thớ phải.");
            return b;
        }

        public static string BaoCaoMarkdown(List<DongKiemChung> ds)
        {
            var sb = new StringBuilder();
            double max = ds.Max(d => d.SaiSoTuongDoi);
            sb.AppendLine("| Bài | Đại lượng | Công thức | Đáp án | Phần mềm | Sai số |");
            sb.AppendLine("|---|---|---|---:|---:|---:|");
            foreach (var d in ds)
                sb.AppendLine($"| {d.Bai} | {d.DaiLuong} ({d.DonVi}) | {d.CongThuc} | {So(d.DapAn)} | {So(d.PhanMem)} | {d.SaiSoTuongDoi.ToString("0.0E+0", CultureInfo.InvariantCulture)} |");
            sb.AppendLine();
            sb.AppendLine($"Sai số tương đối lớn nhất: {max.ToString("0.0E+0", CultureInfo.InvariantCulture)} ({ds.Count} đại lượng, {DanhSach.Count} bài).");
            return sb.ToString();
        }
    }
}
