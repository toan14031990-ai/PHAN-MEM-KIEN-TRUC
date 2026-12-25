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

        /// <summary>Cọc dài hàng chục mét, nhìn từ xa trồi sâu dưới nền: tắt ở mọi góc nhìn và khi quay video, cần xem thì bật tag.</summary>
        private const string NhanCoc = "Cọc";

        // Phần chìm (móng, chân cột) tắt khi có nền: nhìn từ ngoài, cọc sẽ thò ra dưới mép sân.
        private static readonly (string Ten, string[] Them, string[] Bot)[] ThuTuDung =
        {
            ("Móng", new[] { "Móng" }, new[] { NhanCoc }),
            ("Cột, bu lông neo", new[] { NhanChanCot, "Cột" }, new string[0]),
            ("Kèo, dầm", new[] { "Kèo, dầm mái", "Dầm cầu trục", "Dầm sàn" }, new string[0]),
            ("Xà gồ, giằng", new[] { "Xà gồ", "Giằng", "Kết cấu khác" }, new string[0]),
            ("Nền, sàn", new[] { "Nền", "Sân", "Ram dốc, tam cấp", "Sàn", "Cầu thang", "Dốc xe" }, new[] { "Móng", NhanChanCot }),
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
            var co = new HashSet<string>(_c.BanSao.Select(b => b.Nhan).Where(t => !_c.NhanTatSan.Contains(t)));
            foreach (var (ten, them, bot) in ThuTuDung)
                if (them.Where(co.Contains).ToArray() is { Length: > 0 } t) _c.BuocDung.Add(new BuocDungSk(ten, t, bot.Where(co.Contains).ToArray()));
            var sot = co.Except(ThuTuDung.SelectMany(b => b.Them.Concat(b.Bot))).OrderBy(t => t, StringComparer.Ordinal).ToArray();
            if (sot.Length > 0) _c.BuocDung.Add(new BuocDungSk("Hoàn thiện", sot, Array.Empty<string>()));

            var (x0, y0, x1, y1) = VungNha();
            double cao = Math.Max(_m.KienTruc.Mai.DinhMai, 5000), day = n.CotNgoaiNha, dai = Math.Max(x1 - x0, y1 - y0);
            var tam = new Diem3((x0 + x1) / 2, (y0 + y1) / 2, cao * 0.4);
            double zMat = cao * 1.1 + dai * 0.2;
            // Lùi đều ra ngoài tường tới khi cả vòng luôn thấy trọn nhà, rồi thu bớt theo từng phương: đi ngang đầu hồi nhà dài không bị xa.
            double luiX = 10000, luiY = 10000;
            QuayVideoSk Vong() => new(tam, (x1 - x0) / 2 + luiX, (y1 - y0) / 2 + luiY, zMat, 0, 1, GocMoQuay);
            var hop = new[] { x0, x1 }.SelectMany(x => new[] { y0, y1 }.SelectMany(y => new[] { day, cao }.Select(z => new Diem3(x, y, z)))).ToList();
            bool Tron() => Enumerable.Range(0, 72).All(i => ThayTron(Vong(), i / 72.0, hop));
            while (luiX < 1e6 && !Tron()) { luiX += 1000; luiY += 1000; }
            do luiX -= 1000; while (luiX > 10000 && Tron());
            luiX += 1000;
            do luiY -= 1000; while (luiY > 10000 && Tron());
            luiY += 1000;
            // Bắt đầu ở góc phải phía trước, vòng ra sau rồi về qua mặt tiền: lúc dựng dần xong hẳn thì máy quay đang đi ngang mặt tiền.
            var (_, ux, uy, _, _) = HeTien();
            var h = ux - uy; var v = Vong();
            _c.QuayVideo = v with { Goc = Math.Atan2(h.Y, h.X) };
        }

        /// <summary>Mọi điểm nằm trọn trong khung hình 16:9 (chừa lề) khi máy ở phần k của vòng.</summary>
        public static bool ThayTron(QuayVideoSk q, double k, IEnumerable<Diem3> diem)
        {
            var mat = q.Mat(k); var truoc = (q.Tam - mat).DonVi; var phai = truoc.Cheo(Diem3.TrucZ).DonVi; var len = phai.Cheo(truoc);
            double t = Math.Tan(q.GocMo * Math.PI / 360) * LeKhung;
            return diem.All(p => { var d = p - mat; double s = d.Nhan(truoc); return s > 0 && Math.Abs(d.Nhan(len)) <= s * t && Math.Abs(d.Nhan(phai)) <= s * t * TyLeKhung; });
        }
    }
}
