using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;

namespace NhaXuong.SketchUp
{
    /// <summary>Sân đường trong tường rào, hình học và vị trí lấy từ <see cref="SanDuongDinhVi"/>; ở đây là khuôn 3D của từng vật.</summary>
    public sealed partial class DungCanh
    {
        private const double RongVia = SanDuongDinhVi.RongVia;

        /// <summary>Dựng 3D các vật của <see cref="SanDuongDinhVi"/>.</summary>
        private void SanDuong(SanDuongDinhVi s)
        {
            string vien = Vl("Bó vỉa bê tông", 206, 206, 200), sonVang = Vl("Vạch sơn đường vàng", 236, 184, 40);
            string VlSan(VatLieuSan v) => v switch
            {
                VatLieuSan.Nhua => VlBo("Đường nhựa", "duongNhua"), VatLieuSan.Co => VlBo("Cỏ", "co"), VatLieuSan.LatGach => Vl("Vỉa hè lát gạch", 188, 178, 164),
                VatLieuSan.LatDa => Vl("Sân đón lát đá", 172, 166, 156), _ => Vl("Vạch sơn đường", 240, 240, 236),
            };
            Diem3 P(double x, double y, double z) => s.Goc + s.Ux * x + s.Uy * y + Diem3.TrucZ * z;
            void Dat(KhuonSk k, string ten, double x, double y, double z, double goc = 0)
            {
                var (a, b) = goc switch { 0 => (s.Ux, s.Uy), 90 => (s.Uy, -s.Ux), 180 => (-s.Ux, -s.Uy), _ => (-s.Uy, s.Ux) };
                _c.Dat(k, NhanCanhQuan, ten, P(x, y, z), a, b);
            }
            string ghi = $"Bãi đỗ xe chữa cháy rộng {SanDuongDinhVi.RongBaiChuaChay / 1000:0} m, tổng dài {s.Bai.Sum(q => q.Dai) / 1000:0} m; {s.BangBai} QCVN 06:2022/BXD cần {s.CanBai / 1000:0} m (nhà nhóm {s.NhomNha}, không sprinkler{(s.NhomNha == "F5" ? ", khối tích tính đến đỉnh mái" : "")}). Bố trí sơ bộ để trình bày, hồ sơ PCCC phải kiểm tra lại.";
            foreach (var vat in s.Vat)
                switch (vat)
                {
                    case TamSan t:
                    {
                        var k = new KhuonSk { Ten = t.Ten }; k.Khoi.Add(Hop(t.Ten, VlSan(t.VatLieu), 0, 0, 0, t.X1 - t.X0, t.Y1 - t.Y0, t.Z1 - t.Z0)); Dat(_c.Gop(k), t.Ten, t.X0, t.Y0, t.Z0);
                        break;
                    }
                    case DaoSan d:
                    {
                        var goc = new Diem3(d.Dinh[0].X, d.Dinh[0].Y, 0); var k = new KhuonSk { Ten = d.Ten };
                        k.Khoi.Add(CanhSketchUp.Keo("Bó vỉa", vien, SanDuongDinhVi.BoGoc(d.Dinh, 0).Select(p => p - goc), Diem3.TrucZ * SanDuongDinhVi.CaoVia));
                        k.Khoi.Add(CanhSketchUp.Keo(d.Ten, VlSan(d.VatLieu), SanDuongDinhVi.BoGoc(d.Dinh, RongVia).Select(p => p - goc), Diem3.TrucZ * d.CaoMat));
                        Dat(_c.Gop(k), d.Ten, goc.X, goc.Y, 0);
                        break;
                    }
                    case BaiChuaChay q:
                    {
                        const double b = SanDuongDinhVi.RongBaiChuaChay, nv = 150; double l = q.Dai;
                        var k = new KhuonSk { Ten = $"Bãi đỗ xe chữa cháy {b:0}x{l:0}", MoTa = ghi };
                        foreach (var (a0, b0, a1, b1) in new[] { (0.0, 0.0, b, nv), (0, l - nv, b, l), (0, nv, nv, l - nv), (b - nv, nv, b, l - nv) }) k.Khoi.Add(Hop("Vạch viền", sonVang, a0, b0, 0, a1, b1, 5));
                        // Mỗi đoạn chừng 20 m một cụm chữ, đọc theo chiều xe chạy vào.
                        int cum = Math.Max(1, (int)Math.Round(l / 22000));
                        for (int i = 0; i < cum; i++) k.Con.Add(new BanSaoSk { Khuon = _c.Lay("CHUCHUACHAY", ChuChuaChay), Goc = new Diem3(b / 2, l * (i + 0.5) / cum, 0), Ten = "Chữ bãi đỗ xe chữa cháy" });
                        // Phía sau nhà xoay một góc vuông: chiều dài bãi chạy theo x.
                        if (q.Ngang) Dat(_c.Gop(k), q.Ten, q.X + l, q.Y, SanDuongDinhVi.CaoNhua, 90); else Dat(_c.Gop(k), q.Ten, q.X, q.Y, SanDuongDinhVi.CaoNhua);
                        break;
                    }
                    case VatDat { Loai: LoaiVatSan.Xe or LoaiVatSan.Cay } m:
                        DatMau(m.Ma, m.Ten, P(m.X, m.Y, m.Z), s.Ux, s.Uy, m.Goc);
                        break;
                    case VatDat v:
                        Dat(v.Loai switch
                        {
                            LoaiVatSan.BienChuaChay => BienChuaChay(), LoaiVatSan.MuiTen => _c.Lay("MUITEN", MuiTen), LoaiVatSan.CotCo => CotCo(false), LoaiVatSan.CotCoToQuoc => CotCo(true),
                            LoaiVatSan.NhaDeXe => _c.Gop(NhaDeXe(s.NhaXe!.Value.Sau, s.NhaXe.Value.Dai)), _ => _c.Lay("DENDUONG", DenDuong),
                        }, v.Ten, v.X, v.Y, v.Z, v.Goc);
                        break;
                }
        }

        /// <summary>Chữ sơn trắng trên mặt đường, ba dòng; cao chữ kéo dài theo chiều xe chạy cho dễ đọc. Gốc giữa cụm.</summary>
        private KhuonSk ChuChuaChay()
        {
            var g = new KhuonSk { Ten = "Chữ bãi đỗ xe chữa cháy, cấm đỗ xe" }; string son = Vl("Vạch sơn đường", 240, 240, 236);
            const double rong = 4700, cao = 1500, buoc = 2100; int i = 0;
            foreach (var dong in new[] { "BÃI ĐỖ XE", "CHỮA CHÁY", "CẤM ĐỖ XE" })
            {
                var chu = ChuLogo.Dong(dong); double y = (0.5 - i++) * buoc - cao / 2 + 0.5 * buoc;
                foreach (var (vien, lo) in chu.CacManh)
                {
                    Diem3[] V(List<(double X, double Y)> d) => d.Select(q => new Diem3((q.X / chu.TyLe - 0.5) * rong, y + q.Y * cao, 0)).ToArray();
                    g.Khoi.Add(CanhSketchUp.Keo("Chữ", son, V(vien), Diem3.TrucZ * 5, lo.Select(v => (IEnumerable<Diem3>)V(v))));
                }
            }
            return g;
        }

        /// <summary>Biển nền trắng chữ đỏ, mép dưới cao 1,3 m (QCVN 06:2022/BXD, 6.2.8). Mặt biển quay về phía −y của khuôn.</summary>
        private KhuonSk BienChuaChay() => _c.Lay("BIENCHUACHAY", () =>
        {
            var g = new KhuonSk { Ten = "Biển bãi đỗ xe chữa cháy" }; string cot = Vl("Cột biển thép mạ kẽm", 176, 180, 184), trang = Vl("Biển báo nền trắng phản quang", 248, 248, 246), doChu = Vl("Chữ đỏ biển báo", 200, 28, 32);
            g.Khoi.Add(CanhSketchUp.Ong("Cột", cot, new Diem3(0, 45, 0), new Diem3(0, 45, 1900), 60, 10));
            g.Khoi.Add(Hop("Mặt biển", trang, -450, 0, 1300, 450, 12, 1900));
            int i = 0;
            foreach (var dong in new[] { "BÃI ĐỖ XE", "CHỮA CHÁY", "CẤM ĐỖ XE" })
            {
                var chu = ChuLogo.Dong(dong); const double h = 120; double x0 = -h * chu.TyLe / 2, z = 1715 - i++ * 180;
                foreach (var (vien, lo) in chu.CacManh)
                {
                    Diem3[] V(List<(double X, double Y)> d) => d.Select(q => new Diem3(x0 + q.X * h, 0, z + q.Y * h)).ToArray();
                    g.Khoi.Add(CanhSketchUp.Keo("Chữ", doChu, V(vien), new Diem3(0, -4, 0), lo.Select(v => (IEnumerable<Diem3>)V(v))));
                }
            }
            return g;
        });

        private KhuonSk MuiTen()
        {
            var g = new KhuonSk { Ten = "Mũi tên chỉ chiều 3000" };
            g.Khoi.Add(CanhSketchUp.Keo("Mũi tên", Vl("Vạch sơn đường", 240, 240, 236), new Diem3[] { new(-75, 0, 0), new(75, 0, 0), new(75, 1800, 0), new(300, 1800, 0), new(0, 3000, 0), new(-300, 1800, 0), new(-75, 1800, 0) }, Diem3.TrucZ * 5));
            return g;
        }

        /// <summary>Cột cờ inox cao 9 m; cột giữa treo cờ Tổ quốc, hai cột bên cờ màu công ty.</summary>
        private KhuonSk CotCo(bool toQuoc) => _c.Lay("COTCO|" + toQuoc, () =>
        {
            double cao = toQuoc ? 9500 : 9000; const double w = 1500, h = 1000;
            var g = new KhuonSk { Ten = toQuoc ? "Cột cờ Tổ quốc" : "Cột cờ công ty" }; string inox = Vl("Inox cột cờ", 200, 204, 208);
            g.Khoi.Add(CanhSketchUp.Ong("Thân cột", inox, new Diem3(0, 0, 0), new Diem3(0, 0, cao * 0.55), 110, 14)); g.Khoi.Add(CanhSketchUp.Ong("Thân cột", inox, new Diem3(0, 0, cao * 0.55), new Diem3(0, 0, cao), 76, 14));
            g.Khoi.Add(Hop("Bản đế", inox, -150, -150, 0, 150, 150, 20));
            double z = cao - h - 150;
            g.Khoi.Add(Hop("Lá cờ", toQuoc ? Vl("Vải cờ đỏ", 218, 32, 36) : Vl("Vải cờ công ty", 24, 92, 168), 45, -6, z, 45 + w, 6, z + h));
            if (toQuoc)
                foreach (double y in new[] { -6.0, 6 })
                    g.Khoi.Add(CanhSketchUp.Keo("Sao vàng", Vl("Sao vàng", 255, 214, 0), Enumerable.Range(0, 10).Select(i => { double r = i % 2 == 0 ? h * 0.3 : h * 0.3 * 0.382, t = Math.PI / 2 + i * Math.PI / 5; return new Diem3(45 + w / 2 + r * Math.Cos(t), y, z + h / 2 + r * Math.Sin(t)); }), new Diem3(0, Math.Sign(y) * 3, 0)));
            return g;
        });

        /// <summary>Nhà để xe mái tôn dốc một phía: x từ phía đường vào tường rào, y dọc tường rào, bước cột 3 m.</summary>
        private KhuonSk NhaDeXe(double sau, double dai)
        {
            var g = new KhuonSk { Ten = $"Nhà để xe {sau:0}x{dai:0}" }; string thep = VlThepSon, ton = Vl("Tôn mái nhà để xe xanh", 38, 104, 178);
            const double zThap = 2300, zCao = 2750;
            g.Khoi.Add(Hop("Nền", VlBeTong, 0, 0, 0, sau, dai, 30));
            double Z(double x) => zCao - (zCao - zThap) * x / sau;
            for (double y = 60; y <= dai; y += (dai - 120) / Math.Round(dai / 3000))
            {
                foreach (double x in new[] { 300.0, sau - 100 }) g.Khoi.Add(CanhSketchUp.ThanhHop("Cột", thep, new Diem3(x, y, 30), new Diem3(x, y, Z(x) - 60), 80, 80));
                g.Khoi.Add(CanhSketchUp.ThanhHop("Kèo", thep, new Diem3(-300, y, Z(-300) - 60), new Diem3(sau + 100, y, Z(sau + 100) - 60), 60, 100));
            }
            foreach (double x in new[] { -200.0, sau * 0.35, sau * 0.7, sau }) g.Khoi.Add(CanhSketchUp.ThanhHop("Xà gồ", thep, new Diem3(x, -150, Z(x) + 15), new Diem3(x, dai + 150, Z(x) + 15), 40, 50));
            g.Khoi.Add(CanhSketchUp.Keo("Mái tôn", ton, new Diem3[] { new(-350, -200, Z(-350) + 42), new(sau + 150, -200, Z(sau + 150) + 42), new(sau + 150, -200, Z(sau + 150) + 62), new(-350, -200, Z(-350) + 62) }, new Diem3(0, dai + 400, 0)));
            // Sóng tôn.
            for (double y = 0; y < dai + 100; y += 500) g.Khoi.Add(CanhSketchUp.ThanhHop("Sóng tôn", ton, new Diem3(-350, y, Z(-350) + 72), new Diem3(sau + 150, y, Z(sau + 150) + 72), 40, 22));
            return g;
        }

        /// <summary>Đèn đường cao 7 m, cần vươn về phía +x.</summary>
        private KhuonSk DenDuong()
        {
            var g = new KhuonSk { Ten = "Đèn đường cao 7 m" }; string thep = Vl("Cột đèn thép mạ kẽm", 176, 180, 184);
            g.Khoi.Add(Hop("Đế", VlBeTong, -200, -200, 0, 200, 200, 120));
            g.Khoi.Add(CanhSketchUp.Ong("Thân cột", thep, new Diem3(0, 0, 120), new Diem3(0, 0, 6600), 120, 12));
            g.Khoi.Add(CanhSketchUp.Ong("Cần đèn", thep, new Diem3(0, 0, 6550), new Diem3(1300, 0, 7000), 60, 10));
            g.Khoi.Add(Hop("Vỏ đèn", Vl("Vỏ đèn đường", 92, 98, 104), 1200, -130, 6980, 1850, 130, 7060)); g.Khoi.Add(Hop("Bóng đèn", Vl("Đèn tuýp", 250, 244, 224), 1300, -100, 6970, 1800, 100, 6980));
            return g;
        }
    }
}
