using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;

namespace NhaXuong.SketchUp
{
    /// <summary>Đường máy quay quanh nhà và thứ tự hiện dần từ móng tới mái.</summary>
    public sealed partial class DungCanh
    {
        private const double GocMoQuay = 35, TyLeKhung = 16.0 / 9, LeKhung = 0.88;
        private const int SoMau = 120;

        /// <summary>Cọc dài hàng chục mét, nhìn từ xa trồi sâu dưới nền: tắt sẵn, tắt cả khi quay video và không vào tệp .dae; cần xem thì bật tag trong SketchUp.</summary>
        private const string NhanCoc = "Cọc";

        /// <summary>Đất đào quanh móng, chỉ hiện khi quay dựng dần, tới lúc đổ nền thì nhường chỗ cho sân.</summary>
        private const string NhanHoMong = "Hố móng";

        // Phần chìm (móng, chân cột) tắt khi có nền: nhìn từ ngoài, cọc sẽ thò ra dưới mép sân.
        private static readonly (string Ten, string[] Them, string[] Bot)[] ThuTuDung =
        {
            ("Móng", new[] { NhanHoMong, "Móng", NhanCanhQuan }, new[] { NhanCoc }),
            ("Cột, bu lông neo", new[] { NhanChanCot, "Cột" }, new string[0]),
            ("Kèo, dầm", new[] { "Kèo, dầm mái", "Dầm cầu trục", "Dầm sàn" }, new string[0]),
            ("Xà gồ, giằng", new[] { "Xà gồ", "Giằng", "Kết cấu khác" }, new string[0]),
            ("Nền, sàn", new[] { "Nền", "Sân", "Ram dốc, tam cấp", "Sàn", "Cầu thang", "Dốc xe" }, new[] { "Móng", NhanChanCot, NhanHoMong }),
            ("Tường xây, vách trong", new[] { "Tường bao", "Tường ngăn", "Vách WC" }, new string[0]),
            ("Tôn, panel tường", new[] { "Tôn tường", "Panel tường" }, new string[0]),
            ("Cửa, mặt tiền", new[] { "Cửa", "Ốp mặt ngoài", "Mái hiên" }, new string[0]),
            ("Mái", new[] { "Tôn mái", "Cửa trời", "Nóc gió", "Thoát nước mái", "Thang lên mái" }, new string[0]),
        };

        /// <summary>Đặt sau cùng, khi đã có đủ các tag. Tag chưa xếp vào bước nào hiện ở bước cuối để nhà quay xong không thiếu gì.</summary>
        private void DatQuayVideo()
        {
            var n = _m.KienTruc.Nen;
            if (n.XMax <= n.XMin) return;
            HoMong();
            var co = new HashSet<string>(_c.BanSao.Select(b => b.Nhan).Where(t => t is NhanHoMong or NhanCoc || !_c.NhanTatSan.Contains(t)));
            foreach (var (ten, them, bot) in ThuTuDung)
                if (them.Where(co.Contains).ToArray() is { Length: > 0 } t) _c.BuocDung.Add(new BuocDungSk(ten, t, bot.Where(co.Contains).ToArray()));
            var sot = co.Except(ThuTuDung.SelectMany(b => b.Them.Concat(b.Bot))).OrderBy(t => t, StringComparer.Ordinal).ToArray();
            if (sot.Length > 0) _c.BuocDung.Add(new BuocDungSk("Hoàn thiện", sot, Array.Empty<string>()));

            var (x0, y0, x1, y1) = VungNha();
            double cao = Math.Max(_m.KienTruc.Mai.DinhMai, 5000);
            var tam = new Diem3((x0 + x1) / 2, (y0 + y1) / 2, cao * 0.4);
            var hop = new[] { x0, x1 }.SelectMany(x => new[] { y0, y1 }.SelectMany(y => new[] { n.CotNgoaiNha, cao }.Select(z => new Diem3(x, y, z) - tam))).ToList();
            // Bắt đầu ở góc phải phía trước, vòng ra sau rồi về qua mặt tiền: lúc dựng dần xong hẳn thì máy quay đang đi ngang mặt tiền.
            var (_, ux, uy, _, _) = HeTien();
            var h = ux - uy;
            double dau = Math.Atan2(h.Y, h.X);
            // Bù cho phần khung hình mất đi khi làm mượt: thu lề dần tới khi cả vòng thấy trọn nhà.
            for (double le = LeKhung - 0.03; le > 0.5; le -= 0.02)
            {
                _c.QuayVideo = DuongQuay(tam, hop, dau, le);
                if (Enumerable.Range(0, 2 * SoMau).All(i => ThayTron(_c.QuayVideo, i / (2.0 * SoMau), hop.Select(p => p + tam)))) break;
            }
        }

        /// <summary>Mỗi hướng nhìn lùi vừa đủ thấy trọn nhà và đặt nhà giữa khung hình; làm mượt để máy không giật khi góc nhà chạm mép khung đổi từ góc này sang góc khác.</summary>
        private static QuayVideoSk DuongQuay(Diem3 tam, List<Diem3> hop, double dau, double le)
        {
            double ty = Math.Tan(GocMoQuay * Math.PI / 360) * le, tx = ty * TyLeKhung;
            var huong = new (Diem3 Truoc, Diem3 Phai, Diem3 Len)[SoMau]; var mat = new (double P, double L, double T)[SoMau];
            for (int i = 0; i < SoMau; i++)
            {
                // Lúc dựng khung thì nhìn từ trên cao để thấy bên trong, hạ thấp dần khi về mặt tiền.
                double k = (double)i / SoMau, g = dau + 2 * Math.PI * k, ngang = (20 + 8 * Math.Cos(2 * Math.PI * (k - 0.35))) * Math.PI / 180;
                var f = new Diem3(-Math.Cos(g) * Math.Cos(ngang), -Math.Sin(g) * Math.Cos(ngang), -Math.Sin(ngang)); var r = f.Cheo(Diem3.TrucZ).DonVi; var u = r.Cheo(f);
                (double Giua, double Lui) Vua(Diem3 truc, double t)
                {
                    double a = hop.Max(p => p.Nhan(truc) - t * p.Nhan(f)), b = hop.Min(p => p.Nhan(truc) + t * p.Nhan(f));
                    return ((a + b) / 2, (b - a) / (2 * t));
                }
                var x = Vua(r, tx); var y = Vua(u, ty);
                huong[i] = (f, r, u); mat[i] = (x.Giua, y.Giua, Math.Min(x.Lui, y.Lui));
            }
            const int lan = SoMau / 20;
            var m = new List<(Diem3 Mat, Diem3 Dich)>();
            for (int i = 0; i <= SoMau; i++)
            {
                var gan = Enumerable.Range(-lan, 2 * lan + 1).Select(j => mat[(i + j + SoMau) % SoMau]).ToList(); var (f, r, u) = huong[i % SoMau];
                double lui = gan.Average(q => q.T);
                var e = tam + r * gan.Average(q => q.P) + u * gan.Average(q => q.L) + f * lui;
                m.Add((e, e - f * lui));
            }
            return new QuayVideoSk(m, GocMoQuay);
        }

        private static IEnumerable<Diem3> MoiDiem(KhuonSk k) => k.Khoi.SelectMany(h => h.Mat).SelectMany(f => f.Vong).Concat(k.Con.SelectMany(c => MoiDiem(c.Khuon).Select(c.Ra)));

        /// <summary>Khối đất rộng bằng sân, khoét hố quanh toàn bộ móng tới đáy móng: lúc dựng dần không thấy móng lơ lửng.</summary>
        private void HoMong()
        {
            var mong = _c.BanSao.Where(b => b.Nhan == "Móng").SelectMany(b => MoiDiem(b.Khuon).Select(b.Ra)).ToList();
            if (mong.Count == 0) return;
            var (x0, y0, x1, y1) = VungSan(); double z = _m.KienTruc.Nen.CotNgoaiNha, day = mong.Min(p => p.Z);
            if (day > z - 200) return;
            const double ho = 600, bo = 300;
            double a0 = Math.Max(mong.Min(p => p.X) - ho, x0 + bo), b0 = Math.Max(mong.Min(p => p.Y) - ho, y0 + bo), a1 = Math.Min(mong.Max(p => p.X) + ho, x1 - bo), b1 = Math.Min(mong.Max(p => p.Y) + ho, y1 - bo);
            Diem3[] V(double xa, double ya, double xb, double yb, double zz) => new Diem3[] { new(xa, ya, zz), new(xb, ya, zz), new(xb, yb, zz), new(xa, yb, zz) };
            string dat = VlBo("Đất đào móng", "datDao");
            var k = new KhuonSk { Ten = "Hố móng", MoTa = "Đất đào minh hoạ, chỉ bật khi quay dựng dần." };
            k.Khoi.Add(Hop("Đáy hố", dat, x0, y0, day - 200, x1, y1, day));
            k.Khoi.Add(CanhSketchUp.Keo("Bờ đất", dat, V(x0, y0, x1, y1, day), new Diem3(0, 0, z - day), new[] { (IEnumerable<Diem3>)V(a0, b0, a1, b1, day) }));
            _c.NhanTatSan.Add(NhanHoMong);
            _c.Dat(_c.Gop(k), NhanHoMong, k.Ten, new Diem3(0, 0, 0));
        }

        /// <summary>Mọi điểm nằm trọn trong khung hình 16:9 (chừa lề) khi máy ở phần k của vòng.</summary>
        public static bool ThayTron(QuayVideoSk q, double k, IEnumerable<Diem3> diem)
        {
            var (mat, dich) = q.May(k); var truoc = (dich - mat).DonVi; var phai = truoc.Cheo(Diem3.TrucZ).DonVi; var len = phai.Cheo(truoc);
            double t = Math.Tan(q.GocMo * Math.PI / 360) * LeKhung;
            return diem.All(p => { var d = p - mat; double s = d.Nhan(truoc); return s > 0 && Math.Abs(d.Nhan(len)) <= s * t && Math.Abs(d.Nhan(phai)) <= s * t * TyLeKhung; });
        }
    }
}
