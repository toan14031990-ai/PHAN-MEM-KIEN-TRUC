using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KetCau;

namespace NhaXuong.SketchUp
{
    /// <summary>Phạm vi sân, các góc nhìn có sẵn và hướng nắng.</summary>
    public sealed partial class DungCanh
    {
        /// <summary>Hình chữ nhật phủ nhà, văn phòng, ram, dốc xe.</summary>
        private (double X0, double Y0, double X1, double Y1) VungNha()
        {
            var kt = _m.KienTruc; var n = kt.Nen;
            var bien = new List<(double, double, double, double)> { (n.XMin, n.YMin, n.XMax, n.YMax) };
            if (kt.VungVanPhong is { NgoaiXuong: true } v) bien.Add((v.X0 - 110, v.Y0 - 110, v.X1 + 110, v.Y1 + 110));
            bien.AddRange(n.Ram.Select(r => (r.Bien.Min(p => p.X), r.Bien.Min(p => p.Y), r.Bien.Max(p => p.X), r.Bien.Max(p => p.Y))));
            if (kt.NhieuTang?.DocXe is { } dx) foreach (var d in dx.Doan) bien.Add((Math.Min(d.X0, d.X1), Math.Min(dx.YNgoai, dx.YTrong), Math.Max(d.X0, d.X1), Math.Max(dx.YNgoai, dx.YTrong)));
            return (bien.Min(h => h.Item1), bien.Min(h => h.Item2), bien.Max(h => h.Item3), bien.Max(h => h.Item4));
        }

        private (double X0, double Y0, double X1, double Y1) VungSan()
        {
            var (x0, y0, x1, y1) = VungNha();
            return (x0 - 6000, y0 - 6000, x1 + 6000, y1 + 6000);
        }

        /// <summary>Hệ mặt tiền: đứng ngoài đường nhìn vào, x sang phải, y vào phía nhà, gốc ở góc trước bên trái vùng nhà, cao độ sân.
        /// Rong, Sau: kích thước vùng nhà theo hai phương đó.</summary>
        private (Diem3 Goc, Diem3 X, Diem3 Y, double Rong, double Sau) HeTien()
        {
            var (x0, y0, x1, y1) = VungNha();
            var y = new Diem3(-_raTien.X, -_raTien.Y, 0); var x = y.Cheo(Diem3.TrucZ);
            var tam = new Diem3((x0 + x1) / 2, (y0 + y1) / 2, _m.KienTruc.Nen.CotNgoaiNha);
            double rong = Math.Abs(x.X) * (x1 - x0) + Math.Abs(x.Y) * (y1 - y0), sau = Math.Abs(y.X) * (x1 - x0) + Math.Abs(y.Y) * (y1 - y0);
            return (tam - x * (rong / 2) - y * (sau / 2), x, y, rong, sau);
        }

        private const string NhanNenCat = "Nền cắt tại chân cột";

        /// <summary>Phần nền xưởng phía sau cổ móng của một cột, cắt theo mặt sau cổ móng để thấy mặt nền ±0.000 so với bản đế.</summary>
        private bool NenCat(CotKc cot, Diem3 vao)
        {
            var nen = _m3.Loai<San3D>().FirstOrDefault(s => s.Nhom == NhomPhanTu.NenXuong);
            var co = _m3.Loai<Mong3D>().SelectMany(g => g.CoMong).FirstOrDefault(c => Math.Abs(c.X - cot.Cot.X) < 1 && Math.Abs(c.Y - cot.Cot.Y) < 1);
            if (nen == null || co == null) return false;
            double x0 = nen.Bien.Min(p => p.X), x1 = nen.Bien.Max(p => p.X), y0 = nen.Bien.Min(p => p.Y), y1 = nen.Bien.Max(p => p.Y);
            if (vao.X > 0.5) x0 = co.X + co.Bx / 2; else if (vao.X < -0.5) x1 = co.X - co.Bx / 2;
            if (vao.Y > 0.5) y0 = co.Y + co.By / 2; else if (vao.Y < -0.5) y1 = co.Y - co.By / 2;
            if (x1 - x0 < 500 || y1 - y0 < 500) return false;
            var k = new KhuonSk { Ten = "Nền cắt tại chân cột", MoTa = "Hình cắt minh hoạ, chỉ bật ở góc nhìn chân cột." };
            k.Khoi.Add(Hop("Nền", VlNen, 0, 0, 0, x1 - x0, y1 - y0, nen.Day));
            _c.NhanTatSan.Add(NhanNenCat);
            _c.Dat(_c.Gop(k), NhanNenCat, k.Ten, new Diem3(x0, y0, nen.ZMat - nen.Day));
            return true;
        }

        // ───────────────────────── góc nhìn, nắng ─────────────────────────

        private void DatGocNhin()
        {
            var n = _m.KienTruc.Nen;
            if (n.XMax <= n.XMin) return;
            var (goc, ux, uy, W, D) = HeTien();
            double H = Math.Max(_m.KienTruc.Mai.DinhMai, 5000), L = Math.Max(W, D);
            Diem3 P(double x, double y, double z) => goc + ux * x + uy * y + Diem3.TrucZ * z;
            var nhan = new HashSet<string>(_c.BanSao.Select(b => b.Nhan));
            // Móng và chân cột luôn bật tắt cùng nhau, để không có cảnh bu lông neo lơ lửng. Góc nhìn ngoài nhà và trong nhà tắt cả hai cho cọc không lộ dưới sân.
            string[] ngam = { "Móng", NhanChanCot };
            void Them(string ten, Diem3 mat, Diem3 dich, double fov, params string[] an) => _c.GocNhin.Add(new GocNhinSk(ten, mat, dich, fov, an.Append(NhanCoc).Where(nhan.Contains).ToArray(), Array.Empty<string>()));
            // Khoảng lùi để thấy trọn mặt tiền rộng W với góc mở ngang chừng 1,6 lần góc mở đứng.
            double lui = Math.Max(26000, W * 0.95);
            Them("1 Mặt tiền", P(W * 0.5, -lui, H * 0.75), P(W * 0.5, 0, H * 0.4), 40, ngam);
            Them("2 Phối cảnh góc", P(W + Math.Min(L * 0.35, 32000) + 4000, -Math.Max(26000, L * 0.42), H * 1.1 + 1500), P(W * 0.62, D * 0.18, H * 0.35), 42, ngam);
            Them("3 Toàn cảnh từ trên", P(W + L * 0.55, -L * 0.75 - 12000, L * 0.62 + 10000), P(W * 0.5, D * 0.38, 0), 40, ngam);
            Them("4 Ngang tầm mắt", P(W * 0.5 + 2500, -Math.Max(25500, W * 0.6), 1650), P(W * 0.44, 0, H * 0.36), 52, ngam);
            Them("5 Góc sau", P(-Math.Min(L * 0.3, 26000), D + Math.Min(L * 0.38, 30000), H * 1.5), P(W * 0.4, D * 0.7, H * 0.3), 42, ngam);
            double xT = (n.XMin + n.XMax) / 2, yT = (n.YMin + n.YMax) / 2;
            var tamNha = new Diem3(xT, yT, 0); var gocTrong = tamNha - uy * (Math.Abs(uy.X) * (n.XMax - n.XMin) + Math.Abs(uy.Y) * (n.YMax - n.YMin)) * 0.44 + ux * (Math.Abs(ux.X) * (n.XMax - n.XMin) + Math.Abs(ux.Y) * (n.YMax - n.YMin)) * 0.08;
            // Khung: bỏ hết lớp bao che để thấy cột, dầm, kèo, xà gồ, giằng.
            string[] bao = { "Tôn mái", "Tôn tường", "Panel tường", "Tường bao", "Ốp mặt ngoài", "Cửa", "Cửa trời", "Nóc gió", "Thoát nước mái", "Mái hiên", "Thang lên mái", NhanTran, NhanDen };
            Them("6 Khung kết cấu", P(W + Math.Min(L * 0.35, 32000), -Math.Max(22000, L * 0.36), H * 1.9), P(W * 0.55, D * 0.25, H * 0.35), 42, bao);
            // Bên trong: tầng trên cùng nhìn chếch lên thấy kèo, xà gồ; nhà nhiều tầng thêm tầng 1.
            int tangCao = 1; while (_m3.TimCaoDo("T" + (tangCao + 1)) != null) tangCao++;
            double zCao = ZTang(tangCao); int so = 7;
            if (tangCao > 1) Them($"{so++} Bên trong tầng 1", gocTrong + Diem3.TrucZ * 1700, tamNha + uy * D * 0.3 + Diem3.TrucZ * 2300, 60, ngam);
            Them(tangCao > 1 ? $"{so++} Bên trong tầng {tangCao}" : $"{so++} Bên trong", gocTrong + Diem3.TrucZ * (zCao + 1700), tamNha + Diem3.TrucZ * (zCao + (H - zCao) * 0.55), 65, ngam);
            Them($"{so} Bỏ tôn mái nhìn xuống", P(W + L * 0.35, -L * 0.45, L * 0.75 + H), P(W * 0.5, D * 0.42, 0), 40, "Tôn mái", "Cửa trời", "Nóc gió", NhanTran, NhanDen);

            // Chân cột nằm dưới mặt nền: thay nền bằng nền cắt sau lưng cột, móng trong để thấy bản đế ngồi trên cổ móng và bu lông neo chôn trong bê tông.
            var gan = ChanCot.Values.Where(c => c.Cot.Cot.Loai == LoaiCot.Bien).OrderBy(c => (new Diem3(c.Cot.Cot.X, c.Cot.Cot.Y, goc.Z) - P(W, D * 0.3, 0)).DoDai).Select(c => c.Cot).FirstOrDefault();
            if (gan != null)
            {
                var chan = new Diem3(gan.Cot.X, gan.Cot.Y, gan.ZChan);
                Them($"{so + 1} Chân cột, bu lông neo", chan + ux * 1900 - uy * 1580 + Diem3.TrucZ * 900, chan - Diem3.TrucZ * 230, 45, bao.Concat(new[] { "Nền", "Sân", "Ram dốc, tam cấp" }).ToArray());
                if (NenCat(gan, uy)) _c.GocNhin[_c.GocNhin.Count - 1] = _c.GocNhin[_c.GocNhin.Count - 1] with { HienNhan = new[] { NhanNenCat } };
            }

            // Nắng chiếu vào mặt tiền theo hướng thật: phương vị mặt tiền so với hướng bắc của phương án.
            double lech = _m.KienTruc.HuongBac, bac = (360 - lech % 360) % 360;
            double phuongVi = (Math.Atan2(_raTien.X, _raTien.Y) * 180 / Math.PI + lech + 720) % 360;
            _c.Nang = phuongVi < 45 || phuongVi >= 315 ? (6, 9.5, bac) : phuongVi < 135 ? (12, 9, bac) : phuongVi < 225 ? (12, 10, bac) : (12, 15, bac);
        }
    }
}
