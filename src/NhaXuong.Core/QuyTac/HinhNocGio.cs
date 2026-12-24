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

    /// <summary>
    /// Hình nóc gió theo bản vẽ mẫu "KC NHA XUONG – mặt cắt khung K3": hai trụ I160 vuông góc với kèo, kèo nóc I160 song song
    /// mái chính và cao hơn 1330 (đo đứng, mặt trên kèo đến mặt trên kèo), hai đoạn I160 treo ở đầu kèo nóc dài 600. Tôn diềm treo phía ngoài
    /// và tôn chân ở mép họng gối nhau theo chiều đứng nên gió ra được mà mưa không hắt vào.
    /// Bản vẽ và SketchUp cùng lấy hình ở đây nên luôn khớp nhau.
    /// </summary>
    public static class HinhNocGio
    {
        /// <summary>Chiều cao tiết diện trụ, kèo nóc, đoạn treo.</summary>
        public const double CaoThep = 160;
        /// <summary>Cánh và bụng: bản mẫu chỉ vẽ chiều cao 160 và cánh dày 4 của trụ; bề rộng cánh lấy sơ bộ.</summary>
        public const double RongCanh = 100, DayCanh = 4, DayBung = 4;
        /// <summary>Xà gồ C180 đỡ tôn diềm, tôn chân (nằm ngang, bụng ở trên).</summary>
        public const double CaoXaGoDo = 180, CanhXaGoDo = 50;
        public const double DayBanDe = 12, DaiBanDe = 180;
        /// <summary>Mép họng (tôn chân) đến tim chân trụ; mép tôn mái nóc đến đầu kèo nóc.</summary>
        public const double HongDenTru = 370, MepDenDauKeo = 104;
        /// <summary>Tỷ lệ theo chiều dài thông thuỷ của trụ: xà gồ đỡ tôn chân, đoạn treo.</summary>
        public const double TyLeXaGoChan = 0.58, TyLeTreo = 0.52;
        public const double RongMin = 1200, CaoMin = 900, VuonMin = 500;

        public static double TimTru(CuaTroiDinhVi c) => c.Rong / 2 - HongDenTru;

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

            const double h = CaoThep;
            double thong = c.Cao * cos - h; // thông thuỷ vuông góc mái: mặt trên kèo chính → mặt dưới kèo nóc
            // Kèo nóc
            double dDau = c.Rong / 2 + c.Vuon - MepDenDauKeo;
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
                const double b = 3;
                Them(PhanNocGio.XaGoDo, g, Di(g, CaoXaGoDo, 0), Di(g, CaoXaGoDo, -CanhXaGoDo), Di(g, CaoXaGoDo - b, -CanhXaGoDo), Di(g, CaoXaGoDo - b, -b), Di(g, b, -b), Di(g, b, -CanhXaGoDo), Di(g, 0, -CanhXaGoDo));
                return Di(g, CaoXaGoDo, 0);
            }
            var xgChan = XaGoDo(Di(chan, h / 2, TyLeXaGoChan * thong));
            var xgDiem = XaGoDo(Di(goc, 0, -treo + CanhXaGoDo));
            // Xà gồ mái trên kèo nóc: cạnh nóc và gần mép, cao bằng xà gồ mái chính để hai mặt tôn song song
            double xg = Math.Max(20, day * cos - mai.DaySongTon);
            foreach (double d in new[] { 200, dDau - 340 })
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
            Dung(PhanNocGio.TonDiem, xgDiem.D, xgDiem.Z - CanhXaGoDo - 20, ZNoc(xgDiem.D + mai.DaySongTon) + day - song);
            Dung(PhanNocGio.TonChan, xgChan.D, ZKeo(xgChan.D) + day, xgChan.Z + 20);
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
