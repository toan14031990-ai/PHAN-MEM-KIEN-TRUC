using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Chi tiết tường chắn mái theo mặt cắt 1-1 của bản mẫu: tường và máng xối phía trong, tiết diện máng, chỗ mái giáp tường đầu hồi.
    /// Toạ độ cục bộ: x từ mặt ngoài tường vào trong nhà, y từ đỉnh cột, mm.</summary>
    public sealed partial class ChiTietMai
    {
        private void KichThuoc(Hinh h, double ax, double ay, double bx, double by, bool ngang, double viTri)
        {
            double lech = (_c.KichThuoc.KhoangCachChu + _c.CoChu.KichThuoc / 2) * h.S;
            var k = new KichThuocThang { Lop = "KT-KICHTHUOC", KieuKichThuoc = _c.KichThuoc.Ten, Goc = ngang ? 0 : 90, Diem1 = new Diem(ax, ay), Diem2 = new Diem(bx, by) };
            if (ngang) { k.DiemDuongKichThuoc = new Diem((ax + bx) / 2, viTri); k.ViTriChu = new Diem((ax + bx) / 2, viTri + lech); }
            else { k.DiemDuongKichThuoc = new Diem(viTri, (ay + by) / 2); k.ViTriChu = new Diem(viTri - lech, (ay + by) / 2); }
            double w = DoDacChu.ChieuRong(k.ChuHienThi, _c.CoChu.KichThuoc) * h.S;
            if (Math.Abs(ngang ? bx - ax : by - ay) < w + h.S)
                k.ViTriChu = ngang ? new Diem(Math.Max(ax, bx) + w, viTri + lech) : new Diem(viTri - lech, Math.Max(ay, by) + w);
            h.Kt.Add(k);
        }

        private void TamTuong(Hinh h, TuongChanMaiDinhVi c, double y0, double y1)
        {
            foreach (var x in new[] { 0, c.LungTam }) Ln(h, LCat, x, y0, x, y1);
            if (c.LoaiTam is not (LoaiTamBaoChe.Ton1Lop or LoaiTamBaoChe.Khong))
                h.Tt.Add(new ToMau("KT-MC-HATCH", new[] { new Diem(0, y0), new Diem(c.LungTam, y0), new Diem(c.LungTam, y1), new Diem(0, y1) }, MauToMau.GachCheo) { TyLeMau = 1.2 * h.S });
        }

        private ToBanVe TuongChanMaiMangXoi(TuongChanMaiDinhVi c, MangXoiDinhVi mx, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT TƯỜNG CHẮN MÁI VÀ MÁNG XỐI", S = tyLe };
            var kc = _m.KetCau.ChanMai!;
            double H = Mai.CaoDoDinhCot, bc = _m.CongTrinh.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0, B = _m.LuoiTruc.ChieuRong;
            bool dau = mx.Y < B / 2;
            double Y(double x) => dau ? -bc + x : B + bc - x;
            double Zt(double x) => Mai.Zt(Math.Max(0, Math.Min(B, Y(x)))) - H;
            double day = mx.CaoDoDay - H, dinh = c.ZDinh - H, xCuoi = c.MangDen + 750, yDuoi = -900, dayTon = Mai.DaySongTon / Mai.CosAlpha;
            double Ton(double x) => Zt(x) + Mai.DayMaiDung;
            // Tấm tường, tôn úp đỉnh, xà gồ.
            TamTuong(h, c, yDuoi, dinh);
            Ngat(h, -30, yDuoi, c.LungTam + 30, yDuoi, h.S);
            Pl(h, LCat, false, c.UpDinh.SelectMany(p => new[] { p.D, p.Z - H }).ToArray());
            var xg = kc.XaGoDs.Where(x => x.Mat == "DOC").Select(x => x.Z0 - H).Distinct().OrderBy(z => z).ToList();
            foreach (var z in xg) ThepC(h, c.LungTam, z - kc.XaGo.B / 2, kc.XaGo.H, kc.XaGo.B, 1);
            // Trụ thép trên đầu kèo: bản đế, sườn, bu lông.
            var t = c.Tru;
            double tim = c.TruTu + t.H / 2, zDe = Zt(tim), zTru = zDe + t.DayBanDe, zDinhTru = dinh - 20, nua = ChanMaiKc.BanDeDai(t) / 2;
            foreach (var x in new[] { c.TruTu, c.TruTu + t.Tf, c.TruDen - t.Tf, c.TruDen }) Ln(h, LThay, x, zTru, x, zDinhTru);
            Ln(h, LThay, c.TruTu, zDinhTru, c.TruDen, zDinhTru);
            foreach (var z in xg) Hcn(h, LThay, c.LungTam + kc.XaGo.H, z - 40, c.TruTu, z + 40);
            Hcn(h, LThay, tim - nua, zDe, tim + nua, zTru);
            foreach (int s in new[] { -1, 1 })
            {
                double x0 = tim + s * t.H / 2, xb = x0 + s * TuongChanMaiDinhVi.BuLongCachCanh, d = t.DBuLong;
                Pl(h, LThay, false, x0, zTru + 150, tim + s * (nua - 5), zTru + 20, tim + s * (nua - 5), zTru);
                Hcn(h, LThay, xb - 0.8 * d, zTru, xb + 0.8 * d, zTru + 0.8 * d); Ln(h, LManh, xb, zTru + 1.6 * d, xb, zDe - 70);
            }
            // Đầu kèo và cột biên.
            double hKeo = Mai.KetCau.KeoH, cotDay = _m.Cot.Where(q => q.Loai == NhaXuong.Core.CauHinh.LoaiCot.Bien).Select(q => q.KichThuocY).DefaultIfEmpty(400).First();
            double yKeo = Math.Max(yDuoi + 150, Zt(bc) - hKeo);
            if (!KeoThep) BeTong(h, bc, yKeo, xCuoi, yKeo + Zt(xCuoi) - Zt(bc), xCuoi, Zt(xCuoi), bc, Zt(bc));
            Pl(h, KeoThep ? LThay : LCat, false, xCuoi, Zt(xCuoi), bc, Zt(bc), bc, yKeo, xCuoi, yKeo + Zt(xCuoi) - Zt(bc));
            if (KeoThep) { Ln(h, LThay, bc, Zt(bc) - 12, xCuoi, Zt(xCuoi) - 12); Ln(h, LThay, bc, yKeo + 12, xCuoi, yKeo + 12 + Zt(xCuoi) - Zt(bc)); }
            Ln(h, LThay, bc, yKeo, bc, yDuoi); Ln(h, LThay, bc + cotDay, yKeo + Zt(bc + cotDay) - Zt(bc), bc + cotDay, yDuoi);
            Ngat(h, bc - 30, yDuoi, bc + cotDay + 30, yDuoi, h.S);
            Ngat(h, xCuoi, yKeo + Zt(xCuoi) - Zt(bc) - 40, xCuoi, Ton(xCuoi) + 40, h.S);
            // Máng xối tôn: thành tường cao, thành mái thấp, mép gập.
            Pl(h, "KT-MANGXOI", false, c.MangTu + 20, day + mx.SauTuong, c.MangTu, day + mx.SauTuong, c.MangTu, day, c.MangDen, day, c.MangDen, day + mx.Sau, c.MangDen - 15, day + mx.Sau);
            // Tôn mái, xà gồ mái.
            Pl(h, LCat, true, c.MepTon, Ton(c.MepTon) - dayTon, xCuoi, Ton(xCuoi) - dayTon, xCuoi, Ton(xCuoi), c.MepTon, Ton(c.MepTon));
            double xXg = _m.KetCau.XaGoMaiDs.Select(q => dau ? q.Y + bc : B + bc - q.Y).Where(x => x > c.MangDen).DefaultIfEmpty(c.MangDen + 150).Min();
            ThepZ(h, xXg, Zt(xXg), 60, Ton(xXg) - dayTon - Zt(xXg));
            // Cổ thoát xuyên tường, hộp thu nước, ống đứng ngoài nhà.
            var o = mx.Ong.FirstOrDefault(q => q.HopThu != null);
            if (o?.HopThu is (double h0, double h1))
            {
                double xh1 = -TuongChanMaiDinhVi.HopCachTuong, xh0 = xh1 - TuongChanMaiDinhVi.HopRong, xo = (xh0 + xh1) / 2, r = o.DuongKinh / 2, z = day + TuongChanMaiDinhVi.CoThoatDay;
                Hcn(h, "KT-ONGNUOC", xh0, h0 - H, xh1, h1 - H);
                foreach (var zz in new[] { z, z + TuongChanMaiDinhVi.CoThoatCao }) Ln(h, LKhuat, xo, zz, c.MangTu, zz);
                foreach (var d in new[] { -r, r }) Ln(h, "KT-ONGNUOC", xo + d, h0 - H, xo + d, yDuoi);
                Ngat(h, xo - r - 20, yDuoi, xo + r + 20, yDuoi, h.S);
                h.GhiChu.Add((ChuChanMai.Ong(o), new(xo + r, yDuoi + 180)));
                h.GhiChu.Add(($"HỘP THU NƯỚC TÔN {TuongChanMaiDinhVi.HopRong:0}x{TuongChanMaiDinhVi.HopRong:0}, CAO {h1 - h0:0}", new(xo, h1 - H - 60)));
                h.GhiChu.Add(($"CỔ THOÁT XUYÊN TƯỜNG CAO {TuongChanMaiDinhVi.CoThoatCao:0}, BƠM KEO KÍN", new(c.LungTam + 60, z + 70)));
            }
            h.GhiChu.Add((ChuChanMai.Up, new(c.TrongTuong / 2, dinh + 5)));
            h.GhiChu.Add((ChuChanMai.Tuong(c), new(c.LungTam / 2, dinh * 0.72)));
            if (xg.Count > 0) h.GhiChu.Add(($"XÀ GỒ TƯỜNG CHẮN {kc.XaGo.Ten}", new(c.LungTam + kc.XaGo.H * 0.6, xg[xg.Count / 2] + kc.XaGo.B / 2)));
            h.GhiChu.Add(($"TRỤ THÉP {t.Ten} TRÊN ĐẦU KÈO", new(c.TruDen, dinh * 0.55)));
            var bl = kc.BuLong.First();
            h.GhiChu.Add(($"BẢN ĐẾ {kc.BanThep[0].QuyCach}, {ChanMaiKc.BuLongMoiTru} BU LÔNG {bl.QuyCach} {bl.CapBen.ToUpperInvariant()}, HÀN CÁNH TRỤ hh = {t.DuongHan:0}", new(tim + nua, zDe + t.DayBanDe / 2)));
            h.GhiChu.Add((ChuChanMai.Mang(mx) + $", DỐC {So(mx.DoDoc)}% VỀ ỐNG", new((c.MangTu + c.MangDen) / 2 + 100, day)));
            h.GhiChu.Add(($"MÁI TÔN, i = {So(Mai.DoDoc)}%", new(xCuoi - 150, Ton(xCuoi - 150))));
            h.GhiChu.Add((KeoThep ? "VÌ KÈO THÉP" : "DẦM MÁI BTCT", new(xCuoi - 250, yKeo + Zt(xCuoi - 250) - Zt(bc) + 60)));
            double trai = -TuongChanMaiDinhVi.HopCachTuong - TuongChanMaiDinhVi.HopRong;
            KichThuoc(h, 0, 0, 0, dinh, false, trai - 9 * h.S);
            KichThuoc(h, c.MangTu, day + mx.SauTuong, c.MangDen, day + mx.SauTuong, true, day + mx.SauTuong + 5 * h.S);
            h.Cd.Add((new Diem2(0, dinh), CaoDo(c.ZDinh) + " (ĐỈNH TƯỜNG)"));
            h.Cd.Add((new Diem2(bc, 0), CaoDo(H) + " (ĐỈNH CỘT)"));
            return Dong(h);
        }

        private ToBanVe TietDienMangTrong(MangXoiDinhVi mx, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT MÁNG XỐI – TIẾT DIỆN", S = tyLe };
            double W = mx.Rong, a = mx.SauTuong, b = mx.Sau;
            Pl(h, LCat, false, 20, a, 0, a, 0, 0, W, 0, W, b, W - 15, b);
            KichThuoc(h, 0, 0, W, 0, true, -8 * h.S);
            KichThuoc(h, 0, 0, 0, a, false, -7 * h.S);
            KichThuoc(h, W, 0, W, b, false, W + 9 * h.S);
            h.GhiChu.Add((mx.VatLieu.ToUpperInvariant() + $", KHAI TRIỂN {W + a + b + 35:0}", new(W * 0.5, 0)));
            h.GhiChu.Add(("THÀNH PHÍA TƯỜNG CHẮN MÁI", new(0, a * 0.85)));
            h.GhiChu.Add(("THÀNH PHÍA MÁI, TÔN MÁI PHỦ QUA " + $"{TuongChanMaiDinhVi.TonThoMang:0}", new(W, b * 0.7)));
            return Dong(h);
        }

        private ToBanVe MaiGiapTuongHoi(TuongChanMaiDinhVi c, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT MÁI GIÁP TƯỜNG ĐẦU HỒI", S = tyLe };
            var kc = _m.KetCau.ChanMai!;
            double bc = _m.CongTrinh.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0, ton = Mai.DayMaiDung, song = Mai.DaySongTon, xCuoi = Math.Max(bc, 200) + 550, yDuoi = -450, yTren = ton + 600; // y = 0: mặt trên kèo
            TamTuong(h, c, yDuoi, yTren);
            Ngat(h, -25, yDuoi, c.LungTam + 25, yDuoi, h.S); Ngat(h, -25, yTren, c.LungTam + 25, yTren, h.S);
            double yXg = ton + 420;
            ThepC(h, c.LungTam, yXg - kc.XaGo.B / 2, kc.XaGo.H, kc.XaGo.B, 1);
            // Kèo hồi.
            double xk = Math.Max(bc, c.LungTam + 60) + 100, r = 100;
            if (KeoThep)
            {
                Pl(h, LCat, false, xk + 5, yDuoi, xk + 5, -12, xk + r, -12, xk + r, 0, xk - r, 0, xk - r, -12, xk - 5, -12, xk - 5, yDuoi);
                Ngat(h, xk - 30, yDuoi, xk + 30, yDuoi, h.S);
            }
            else { BeTong(h, xk - r, yDuoi, xk + r, yDuoi, xk + r, 0, xk - r, 0); Pl(h, LCat, false, xk - r, yDuoi, xk - r, 0, xk + r, 0, xk + r, yDuoi); Ngat(h, xk - r - 20, yDuoi, xk + r + 20, yDuoi, h.S); }
            // Xà gồ mái chạy dọc nhà (nhìn cạnh), tôn mái bị cắt ngang sóng.
            foreach (var y in new[] { 0.0, ton - song }) Ln(h, LThay, c.LungTam + 10, y, xCuoi, y);
            Ln(h, LThay, c.LungTam + 10, 0, c.LungTam + 10, ton - song);
            var ds = new List<double>();
            for (double x = c.LungTam + 5; x + 70 <= xCuoi; x += 102) ds.AddRange(new[] { x, ton - song, x + 20, ton, x + 50, ton, x + 70, ton - song });
            Pl(h, LCat, false, ds.ToArray());
            Ngat(h, xCuoi, -40, xCuoi, ton + 40, h.S);
            // Diềm tôn che khe: ốp lên tấm 200, phủ qua mái 250.
            Pl(h, LCat, false, c.LungTam + 12, ton + 205, c.LungTam + 3, ton + 200, c.LungTam + 3, ton + 6, c.LungTam + 250, ton + 6, c.LungTam + 250, ton - 12);
            h.Tt.Add(new DuongTron(LThay, new Diem(c.LungTam + 3, ton + 170), 5)); h.Tt.Add(new DuongTron(LThay, new Diem(c.LungTam + 200, ton + 6), 5));
            h.GhiChu.Add(($"{ChuChanMai.Tam(c)}, CHẠY TỚI ĐỈNH TƯỜNG {CaoDo(c.ZDinh)}", new(c.LungTam / 2, ton + 540)));
            h.GhiChu.Add(($"XÀ GỒ TƯỜNG CHẮN {kc.XaGo.Ten}", new(c.LungTam + kc.XaGo.H * 0.7, yXg + kc.XaGo.B / 2)));
            h.GhiChu.Add(("BẮN VÍT, BƠM KEO KÍN MÉP TRÊN", new(c.LungTam + 3, ton + 170)));
            h.GhiChu.Add(("DIỀM TÔN DÀY 0,45 MM, ỐP TƯỜNG 200, PHỦ MÁI 250", new(c.LungTam + 250, ton + 6)));
            h.GhiChu.Add(("TÔN MÁI", new(xCuoi - 90, ton)));
            h.GhiChu.Add(("XÀ GỒ MÁI", new(xCuoi - 130, ton * 0.4)));
            h.GhiChu.Add((KeoThep ? "KÈO THÉP ĐẦU HỒI" : "DẦM MÁI BTCT ĐẦU HỒI", new(xk + (KeoThep ? 5 : r), -200)));
            return Dong(h);
        }
    }
}
