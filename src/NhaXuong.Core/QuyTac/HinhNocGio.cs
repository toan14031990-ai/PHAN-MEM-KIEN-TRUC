using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Bộ phận của nóc gió, để mỗi đầu ra (mặt cắt, tờ khung, SketchUp) chọn lớp / vật liệu riêng.</summary>
    public enum PhanNocGio { Tru, KeoNoc, DiemTreo, BanDe, XaGoDo, XaGoMai, TonMai, TonDiem, TonChan }

    /// <summary>Một chi tiết của nóc gió trên mặt phẳng khung: đa giác (Y, Z) tuyệt đối, mm.
    /// Thanh chữ I (trụ, kèo nóc, đoạn treo) có hai cạnh dài là 0→1 và 2→3, tức hai mặt cánh. <see cref="Ben"/>: −1 phía Y nhỏ, +1 phía Y lớn.</summary>
    public sealed record ManhNocGio(PhanNocGio Phan, int Ben, IReadOnlyList<(double Y, double Z)> Bien)
    {
        /// <summary>Chi tiết nằm trong khung (lặp theo từng khung); còn lại chạy dọc nhà.</summary>
        public bool TheoKhung => Phan is PhanNocGio.Tru or PhanNocGio.KeoNoc or PhanNocGio.DiemTreo or PhanNocGio.BanDe;
    }

    /// <summary>Thép hình cán nóng của trụ, kèo nóc, đoạn treo. Bản mẫu vẽ cao 160 nhưng cỡ 160 ít bán sẵn nên lấy hai cỡ thông dụng gần nhất;
    /// đặc trưng theo bảng nhà sản xuất (kể góc lượn). Bền kiểm tra ở NhaXuong.Structural, ThietKeNocGio.</summary>
    public sealed record ThepNocGio(string Ten, double H, double B, double Tw, double Tf, double A, double Ix, double Iy, bool LaNang)
    {
        public static readonly ThepNocGio Nhe = new("I150x75x5x7", 150, 75, 5, 7, 1785, 6.66e6, 4.95e5, false);
        /// <summary>Gió mạnh hoặc bước khung lớn: thép nặng hơn, góc trụ hàn thấu và có sườn chéo, bu lông xà gồ M16.</summary>
        public static readonly ThepNocGio Nang = new("H148x100x6x9", 148, 100, 6, 9, 2684, 1.02e7, 1.51e6, true);
        public static ThepNocGio? TheoTen(string? ten) => new[] { Nhe, Nang }.FirstOrDefault(t => t.Ten == ten);
        /// <summary>Ngưỡng W0·k·bước khung (daN/m) của cỡ nhẹ, rút từ ThietKeNocGio: góc trụ – kèo nóc dùng khoảng 95%.</summary>
        public const double NguongNhe = 625;

        /// <summary>Chọn cỡ theo áp lực gió (TCVN 2737:2023: W0, k(z) theo dạng địa hình) và bước khung lớn nhất. Chọn sẵn ở đây để hình, khối lượng cùng một cỡ;
        /// bản tính bền vẫn kiểm tra lại và báo KHÔNG ĐẠT nếu không đủ.</summary>
        public static (ThepNocGio Thep, double DayXaGo, double CanhXaGo) Chon(DiaDiem? noi, double buoc, double zDinh, double cao)
        {
            string vung = (noi?.VungGio ?? "II-B").TrimEnd('A', 'B').TrimEnd('-');
            double w0 = vung switch { "I" => 65, "III" => 125, "IV" => 155, "V" => 185, _ => 95 }, z = Math.Max(5, zDinh / 1000);
            var (zg, al) = noi?.DangDiaHinh switch { DangDiaHinh.A => (213.36, 11.5), DangDiaHinh.C => (365.76, 7.0), _ => (274.32, 9.5) };
            double L = buoc / 1000, w = w0 * 2.01 * Math.Pow(z / zg, 2 / al) * Math.Max(1, cao / 1330);
            // Ứng suất xà gồ C180x2 (MPa): phần gió và phần trọng lượng, quy từ trường hợp W0 = 95, nhịp 6 m
            double s = 0.0378 * w * L * L + 1.86 * L * L;
            return (w * L <= NguongNhe ? Nhe : Nang, s <= 255 ? 2 : s <= 305 ? 2.5 : 3, s <= 340 ? 50 : s <= 420 ? 65 : 75);
        }
    }

    /// <summary>Tim một thanh của nóc gió. Thanh theo khung: Dau → Cuoi trên đường trọng tâm. Xà gồ chạy dọc nhà: Dau = Cuoi = tâm hộp bao tiết diện.
    /// HuongCao: véc tơ đơn vị (Y, Z) theo chiều cao tiết diện.</summary>
    public sealed record ThanhNocGio(PhanNocGio Phan, int Ben, (double Y, double Z) Dau, (double Y, double Z) Cuoi, (double Y, double Z) HuongCao)
    {
        public double Dai => Math.Sqrt((Cuoi.Y - Dau.Y) * (Cuoi.Y - Dau.Y) + (Cuoi.Z - Dau.Z) * (Cuoi.Z - Dau.Z));
    }

    /// <summary>
    /// Hình nóc gió theo bản vẽ mẫu "KC NHA XUONG – mặt cắt khung K3": hai trụ chữ I vuông góc với kèo, kèo nóc chữ I song song
    /// mái chính và cao hơn 1330 (đo đứng, mặt trên kèo đến mặt trên kèo), hai đoạn chữ I treo ở đầu kèo nóc dài 600. Tôn diềm treo phía ngoài
    /// và tôn chân ở mép họng gối nhau theo chiều đứng nên gió ra được mà mưa không hắt vào.
    /// Bản vẽ và SketchUp cùng lấy hình ở đây nên luôn khớp nhau.
    /// </summary>
    public static class HinhNocGio
    {
        /// <summary>Xà gồ C đỡ tôn diềm, tôn chân (nằm ngang, bụng ở trên): chiều cao theo bản mẫu; bước khung lớn thì tăng ở <see cref="CuaTroiDinhVi.CaoXaGo"/>.</summary>
        public const double CaoXaGoDo = 180;
        /// <summary>Xà gồ mái nóc: tim cách nóc, cách đầu kèo nóc khi mỗi bên 2 hàng, khi từ 3 hàng.</summary>
        private const double XaGoCachNoc = 200, XaGoCachDauKeo = 340, XaGoCachDauKeoDay = 140;
        /// <summary>Từ chân trụ đến nóc không ngắn hơn mức này để còn chỗ đặt khung khi tăng chiều cao xà gồ đỡ tôn.</summary>
        public const double TimTruMin = 230;
        public const double DayBanDe = 12, DaiBanDe = 180;
        /// <summary>Mép họng (tôn chân) đến tim chân trụ; mép tôn mái nóc đến đầu kèo nóc.</summary>
        public const double HongDenTru = 370, MepDenDauKeo = 104;
        /// <summary>Tỷ lệ theo chiều dài thông thuỷ của trụ: xà gồ đỡ tôn chân, đoạn treo.</summary>
        public const double TyLeXaGoChan = 0.58, TyLeTreo = 0.52;
        public const double RongMin = 1200, CaoMin = 900, VuonMin = 500, DaiMin = 6000;

        public static double TimTru(CuaTroiDinhVi c) => c.Rong / 2 - HongDenTru - (c.CaoXaGo - CaoXaGoDo);

        public static List<ManhNocGio> Dung(CuaTroiDinhVi c, MoHinhMai mai)
        {
            var kq = new List<ManhNocGio>();
            foreach (int ben in new[] { -1, 1 }) MotBen(kq, c, mai, ben);
            return kq;
        }

        private static void MotBen(List<ManhNocGio> kq, CuaTroiDinhVi c, MoHinhMai mai, int ben)
        {
            double i = mai.DoDoc / 100, cos = mai.CosAlpha, sin = i * cos, zNoc = mai.Zt(c.YTim), day = mai.DayMaiDung, song = mai.DaySongTon / cos;
            // Hệ cục bộ: d = khoảng cách ra khỏi nóc, z tuyệt đối; e dọc theo dốc ra ngoài, n vuông góc mái hướng lên.
            double ZKeo(double d) => zNoc - i * d;
            double ZNoc(double d) => ZKeo(d) + c.Cao;
            (double D, double Z) Di((double D, double Z) p, double e, double n) => (p.D + e * cos + n * sin, p.Z - e * sin + n * cos);
            void Them(PhanNocGio phan, params (double D, double Z)[] p) => kq.Add(new ManhNocGio(phan, ben, p.Select(q => (c.YTim + ben * q.D, q.Z)).ToList()));

            double h = c.Thep.H;
            double thong = c.Cao * cos - h; // thông thuỷ vuông góc mái: mặt trên kèo chính → mặt dưới kèo nóc
            // Kèo nóc
            double dDau = c.Rong / 2 + c.Vuon - MepDenDauKeo - (c.CaoXaGo - CaoXaGoDo);
            var dau = (dDau, ZNoc(dDau));
            Them(PhanNocGio.KeoNoc, (0, ZNoc(0)), dau, Di(dau, 0, -h), (0, ZNoc(0) - h / cos));
            // Trụ + bản đế
            double t = TimTru(c);
            var chan = (t, ZKeo(t));
            Them(PhanNocGio.BanDe, Di(chan, -DaiBanDe / 2, 0), Di(chan, DaiBanDe / 2, 0), Di(chan, DaiBanDe / 2, DayBanDe), Di(chan, -DaiBanDe / 2, DayBanDe));
            Them(PhanNocGio.Tru, Di(chan, h / 2, DayBanDe), Di(chan, h / 2, thong), Di(chan, -h / 2, thong), Di(chan, -h / 2, DayBanDe));
            // Đoạn treo ở đầu kèo nóc
            double treo = TyLeTreo * thong;
            var goc = Di(dau, 0, -h);
            Them(PhanNocGio.DiemTreo, goc, Di(goc, 0, -treo), Di(goc, -h, -treo), Di(goc, -h, 0));
            // Xà gồ đỡ tôn: C180 từ mặt ngoài trụ / đoạn treo vươn ra
            (double D, double Z) XaGoDo((double D, double Z) g)
            {
                const double b = 3; double w = c.CaoXaGo;
                Them(PhanNocGio.XaGoDo, g, Di(g, w, 0), Di(g, w, -c.CanhXaGo), Di(g, w - b, -c.CanhXaGo), Di(g, w - b, -b), Di(g, b, -b), Di(g, b, -c.CanhXaGo), Di(g, 0, -c.CanhXaGo));
                return Di(g, w, 0);
            }
            var xgChan = XaGoDo(Di(chan, h / 2, TyLeXaGoChan * thong));
            var xgDiem = XaGoDo(Di(goc, 0, -treo + c.CanhXaGo));
            // Xà gồ mái trên kèo nóc: cạnh nóc và gần mép, cao bằng xà gồ mái chính để hai mặt tôn song song
            double xg = Math.Max(20, day * cos - mai.DaySongTon);
            int hang = Math.Max(2, c.HangXaGoMai); double cuoi = dDau - (hang == 2 ? XaGoCachDauKeo : XaGoCachDauKeoDay);
            foreach (double d in Enumerable.Range(0, hang).Select(q => XaGoCachNoc + (cuoi - XaGoCachNoc) * q / (hang - 1)))
            {
                var g = (d, ZNoc(d));
                const double b = 3, w = 60;
                Them(PhanNocGio.XaGoMai, Di(g, -w, 0), Di(g, b, 0), Di(g, b, xg - b), Di(g, w, xg - b), Di(g, w, xg), Di(g, 0, xg), Di(g, 0, b), Di(g, -w, b));
            }
            // Tôn mái nóc
            double dMep = c.Rong / 2 + c.Vuon;
            Them(PhanNocGio.TonMai, (0, ZNoc(0) + day), (dMep, ZNoc(dMep) + day), (dMep, ZNoc(dMep) + day - song), (0, ZNoc(0) + day - song));
            // Tôn đứng: diềm treo từ dưới tôn mái xuống hết xà gồ; chân từ mặt tôn mái chính lên quá xà gồ
            void Dung(PhanNocGio phan, double d, double z0a, double z1a) { double s = mai.DaySongTon; Them(phan, (d, z0a), (d + s, z0a), (d + s, z1a), (d, z1a)); }
            Dung(PhanNocGio.TonDiem, xgDiem.D, xgDiem.Z - c.CanhXaGo - 20, ZNoc(xgDiem.D + mai.DaySongTon) + day - song);
            Dung(PhanNocGio.TonChan, xgChan.D, ZKeo(xgChan.D) + day, xgChan.Z + 20);
        }

        /// <summary>Tim các thanh thép suy từ chính hình ở <see cref="Dung"/>, cho thống kê, IFC và Revit.</summary>
        public static List<ThanhNocGio> TrucThanh(CuaTroiDinhVi c, MoHinhMai mai)
        {
            (double Y, double Z) Giua((double Y, double Z) a, (double Y, double Z) b) => ((a.Y + b.Y) / 2, (a.Z + b.Z) / 2);
            (double Y, double Z) Huong((double Y, double Z) a, (double Y, double Z) b) { double y = b.Y - a.Y, z = b.Z - a.Z, l = Math.Sqrt(y * y + z * z); return (y / l, z / l); }
            var kq = new List<ThanhNocGio>();
            foreach (var g in Dung(c, mai))
            {
                var b = g.Bien;
                switch (g.Phan)
                {
                    case PhanNocGio.Tru or PhanNocGio.KeoNoc or PhanNocGio.DiemTreo:
                        // Cạnh 0→1 và 2→3 là hai mặt cánh: cạnh 1→2 vuông góc trục thanh ở cả ba loại.
                        kq.Add(new ThanhNocGio(g.Phan, g.Ben, Giua(b[0], b[3]), Giua(b[1], b[2]), Huong(b[2], b[1])));
                        break;
                    case PhanNocGio.XaGoDo:
                        // 0→1 là bụng (nằm trên), 1→2 là cánh quay xuống.
                        var td = Giua(b[0], b[2]);
                        kq.Add(new ThanhNocGio(g.Phan, g.Ben, td, td, Huong(b[0], b[1])));
                        break;
                    case PhanNocGio.XaGoMai:
                        // 6→5 là mặt bụng (chân lên đỉnh), 1 là chân bụng trên mặt kèo.
                        var n = Huong(b[6], b[5]);
                        double cao = (b[5].Y - b[1].Y) * n.Y + (b[5].Z - b[1].Z) * n.Z;
                        var tm = (b[5].Y - n.Y * cao / 2, b[5].Z - n.Z * cao / 2);
                        kq.Add(new ThanhNocGio(g.Phan, g.Ben, tm, tm, n));
                        break;
                }
            }
            return kq;
        }

        /// <summary>Tôn bịt đầu nóc gió, một nửa mỗi bên: ô giữa (nóc → tôn chân) và ô ngoài (tôn chân → diềm treo), đều là đa giác lồi.</summary>
        public static List<(double Y, double Z)[]> BitDau(CuaTroiDinhVi c, MoHinhMai mai)
        {
            var g = Dung(c, mai);
            double i = mai.DoDoc / 100, zt = c.ZDinh - mai.DaySongTon / mai.CosAlpha;
            double rc = g.Where(x => x.Phan == PhanNocGio.TonChan).Max(x => x.Bien.Max(p => p.Y - c.YTim)), rd = g.Where(x => x.Phan == PhanNocGio.TonDiem).Max(x => x.Bien.Max(p => p.Y - c.YTim));
            double zd = g.Where(x => x.Phan == PhanNocGio.TonDiem).Min(x => x.Bien.Min(p => p.Z)), y = c.YTim;
            return new[] { -1, 1 }.SelectMany(s => new[]
            {
                new[] { (y + s * rc, mai.Zs(y + s * rc)), (y, mai.Zs(y)), (y, zt), (y + s * rc, zt - i * rc) },
                new[] { (y + s * rd, zd), (y + s * rc, zd), (y + s * rc, zt - i * rc), (y + s * rd, zt - i * rd) },
            }).ToList();
        }

        /// <summary>Chiều cao một tấm tôn đứng (diềm hoặc chân) mỗi bên, để tính khối lượng.</summary>
        public static double CaoTon(CuaTroiDinhVi c, MoHinhMai mai, PhanNocGio phan)
        {
            var b = Dung(c, mai).First(m => m.Phan == phan).Bien;
            return b.Max(p => p.Z) - b.Min(p => p.Z);
        }
    }
}
