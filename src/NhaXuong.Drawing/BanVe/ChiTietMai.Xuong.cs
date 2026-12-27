using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Chi tiết cửa sổ, mái hiên, cửa trượt, ốp góc, úp nóc, đai ống nước, hè rãnh, đường dốc theo tờ chi tiết xưởng của bản mẫu.
    /// Cấu tạo lấy theo mẫu, kích thước (tường, tấm bao che, độ dốc mái, ống, hè, rãnh, đường dốc, mái hiên, cốt sân) theo mô hình.
    /// Toạ độ cục bộ: x từ mặt ngoài tường vào trong nhà, mm thật.</summary>
    public sealed partial class ChiTietMai
    {
        /// <summary>Mức tỷ lệ nhỏ nhất cho các hình dài vài mét (1:20 trở lên).</summary>
        private const int MucHinhLon = 3;

        public List<Func<int, ToBanVe>> CacHinhXuong()
        {
            var ds = new List<Func<int, ToBanVe>>();
            int S(int muc) => _c.Quy(TyLeThu[muc]); int Lon(int muc) => S(Math.Max(muc, MucHinhLon));
            var kt = _m.KienTruc; var bao = kt.Cua.Where(c => c.Tuong?.Loai == LoaiTuong.BaoChe).ToList();
            bool CoTam(CuaDinhVi c) => c.Tuong!.LoaiTam != LoaiTamBaoChe.Khong && c.Tuong.CaoXay < c.CaoDoBau + c.Cao;
            // Cửa sổ gặp nhiều nhất, trên phần tường có tấm bao che.
            var so = bao.Where(c => c.Loai == LoaiCua.CuaSo && c.Tang == 1 && CoTam(c)).GroupBy(c => (c.Rong, c.Cao, c.CaoDoBau, c.Tuong!.CaoXay)).OrderByDescending(g => g.Count()).FirstOrDefault()?.First();
            if (so != null) { ds.Add(m => DauCuaSo(so, S(m))); ds.Add(m => BeCuaSo(so, S(m))); }
            var tam = kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.LoaiTam != LoaiTamBaoChe.Khong).ToList();
            if (tam.Count > 0) ds.Add(m => OpGocTuong(S(m)));
            if (Mai.Noc.Count > 0 && Mai.DoDoc > 0) ds.Add(m => UpNoc(S(m)));
            if (Mai.Ong.FirstOrDefault(o => !o.TrongNha) is { } ong) ds.Add(m => DaiOngNuoc(ong, S(m)));
            var hien = PhuKienMau.Canopy(_m, _c);
            var xe = bao.Where(c => c.LaCuaXe && c.Tang == 1 && CoTam(c)).ToList();
            if (xe.Count > 0 && hien.Count > 0)
            {
                var c0 = xe[0]; var h0 = hien.OrderBy(h => (h.Tam - c0.Tam).DoDai).First();
                ds.Add(m => MaiHien(c0, h0, Lon(m)));
            }
            if (xe.FirstOrDefault(c => c.Loai == LoaiCua.CuaTruot) is { } truot) ds.Add(m => DauCuaTruot(truot, S(Math.Max(m, 1))));
            var tuong = kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe).OrderByDescending(w => w.ChieuDai).FirstOrDefault();
            if (tuong != null && kt.Nen.RongViaHe > 0) ds.Add(m => HeRanh(tuong, Lon(m)));
            if (kt.Nen.Ram.FirstOrDefault() is { } ram && kt.Nen.CotNgoaiNha < -20) ds.Add(m => DuongDoc(ram, Lon(m)));
            return ds;
        }

        private static void To(Hinh h, MauToMau mau, double tl, params double[] xy)
        {
            var ds = new List<Diem>();
            for (int i = 0; i + 1 < xy.Length; i += 2) ds.Add(new Diem(xy[i], xy[i + 1]));
            h.Tt.Add(new ToMau("KT-MC-HATCH", ds, mau) { TyLeMau = tl });
        }

        /// <summary>Tấm tường tại x từ 0 vào trong, cao từ y0 tới y1, đầu trên có đường ngắt nếu <paramref name="ngatTren"/>.</summary>
        private static void TamDung(Hinh h, (string Ten, double Day, bool Panel) t, double y0, double y1)
        {
            Ln(h, LCat, 0, y0, 0, y1); Ln(h, t.Panel ? LCat : LManh, t.Day, y0, t.Day, y1);
            if (t.Panel) { Ln(h, LCat, 0, y0, t.Day, y0); To(h, MauToMau.GachCheo, 1.2 * h.S, 0, y0, t.Day, y0, t.Day, y1, 0, y1); }
        }

        /// <summary>Thép hộp tiết diện rộng × cao.</summary>
        private static void ThepHop(Hinh h, double x, double y, double b, double c) { Hcn(h, LCat, x, y, x + b, y + c); Hcn(h, LManh, x + 3, y + 3, x + b - 3, y + c - 3); }

        /// <summary>Khung nhôm và kính của cửa sổ tại x, từ y0 tới y1 (đầu kia bị cắt); phia +1: khung ở trên, −1: khung ở dưới.</summary>
        private static void KhungKinh(Hinh h, double x, double y0, double y1, int phia)
        {
            double k = phia > 0 ? y1 - 45 : y0;
            Hcn(h, LCat, x, k, x + 60, k + 45);
            double g0 = phia > 0 ? y0 : y0 + 30, g1 = phia > 0 ? y1 - 30 : y1;
            foreach (double d in new[] { 15.0, 40 }) { Hcn(h, LManh, x + d - 8, phia > 0 ? y1 - 95 : y0 + 45, x + d + 8, phia > 0 ? y1 - 45 : y0 + 95); Ln(h, LThay, x + d - 2.5, g0, x + d - 2.5, g1); Ln(h, LThay, x + d + 2.5, g0, x + d + 2.5, g1); }
        }

        private ToBanVe DauCuaSo(CuaDinhVi c, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT ĐẦU CỬA SỔ", S = tyLe }; var t = Tam(c.Tuong);
            const double nho = 200, hop = 40;
            TamDung(h, t, hop + 8, 420); Ngat(h, -30, 420, t.Day + 130, 420, tyLe);
            // Xà gồ tường, thép hộp khung cửa, hộp đỡ ô văng.
            ThepC(h, t.Day, 15, 60, 150, 1);
            ThepHop(h, t.Day - 5, -80, hop, 80); ThepHop(h, -nho, 0, hop, hop); Ln(h, LThay, -nho + hop, 0, 0, 0); Ln(h, LThay, -nho + hop, hop, 0, hop);
            // Tôn bọc: luồn sau tấm tường, phủ mặt trên dốc ra ngoài, gập mép nhỏ giọt.
            Pl(h, LCat, false, -4, 170, -4, hop + 14, -nho - 5, hop + 4, -nho - 5, -14, -nho + 5, -14); Pl(h, LCat, false, -nho + 5, -5, t.Day - 5, -5);
            KhungKinh(h, t.Day - 12, -330, -80, 1);
            Ngat(h, -30, -330, t.Day + 90, -330, tyLe);
            foreach (var (x, y) in new[] { (-4.0, 130.0), (t.Day + 15, 90) }) h.Tt.Add(new DuongTron(LThay, new Diem(x, y), 5));
            KichThuoc(h, -nho, -14, 0, -14, true, -14 - 9 * tyLe);
            h.GhiChu.Add((t.Ten, new(t.Day / 2, 330)));
            h.GhiChu.Add(("XÀ GỒ TƯỜNG", new(t.Day + 3, 120)));
            h.GhiChu.Add(("VÍT TỰ KHOAN, BƠM KEO MÉP TÔN", new(-4, 130)));
            h.GhiChu.Add(("Ô VĂNG THÉP HỘP 40×40 HÀN VÀO XÀ GỒ, BỌC TÔN TRÊN, DƯỚI, HÔNG", new(-60, hop + 10)));
            h.GhiChu.Add(("KHUNG CỬA THÉP HỘP 40×80", new(t.Day + 15, -40)));
            h.GhiChu.Add(("CỬA SỔ KÍNH KHUNG NHÔM", new(t.Day + 28, -230)));
            h.Cd.Add((new Diem2(t.Day, -80), CaoDo(c.CaoDoBau + c.Cao) + " (ĐỈNH CỬA)"));
            return Dong(h);
        }

        private ToBanVe BeCuaSo(CuaDinhVi c, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT BỆ CỬA SỔ", S = tyLe }; var w = c.Tuong!; var t = Tam(w); double D = w.Day;
            // Bậu cửa nằm ngay đỉnh tường xây hoặc trên phần tấm.
            bool trenGach = c.CaoDoBau <= w.CaoXay + 100;
            double xk = trenGach ? Math.Max(10, D / 2 - 40) : t.Day - 5;
            if (trenGach)
            {
                To(h, MauToMau.GachCheo, 2.2 * tyLe, 0, -400, D, -400, D, -25, 0, -25);
                Pl(h, LCat, false, 0, -400, 0, -25, D, -25, D, -400);
                for (double y = -100; y > -400; y -= 75) Ln(h, LManh, 0, y, D, y);
                Ln(h, LManh, -15, -400, -15, -45); Ln(h, LManh, D + 15, -400, D + 15, -25);
                Ngat(h, -35, -400, D + 35, -400, tyLe);
                // Bệ láng vữa dốc ra ngoài, gờ nhỏ giọt nhô 30.
                Pl(h, LCat, true, -45, -45, -45, -15, xk, 0, D + 15, 0, D + 15, -25, -15, -25, -15, -45);
                Pl(h, LCat, false, -20, -8, xk - 3, 5, xk - 3, 45);
                KichThuoc(h, -45, -45, -15, -45, true, -45 - 9 * tyLe);
                KichThuoc(h, 0, -400, D, -400, true, -400 - 8 * tyLe);
                h.GhiChu.Add(($"TƯỜNG XÂY DÀY {D:0}, TRÁT HAI MẶT", new(D * 0.6, -300)));
                h.GhiChu.Add(("BỆ CỬA LÁNG VỮA XI MĂNG DỐC RA NGOÀI, GỜ NHỎ GIỌT NHÔ 30", new(-40, -30)));
                h.GhiChu.Add(("TÔN PHẲNG CHẮN NƯỚC, BƠM KEO", new(-5, -3)));
            }
            else
            {
                TamDung(h, t, -400, -20); Ngat(h, -30, -400, t.Day + 130, -400, tyLe);
                ThepC(h, t.Day, -170, 60, 150, 1);
                Pl(h, LCat, false, -5, -90, -5, -60, -30, -60, -30, -22, xk - 3, 3, xk - 3, 45);
                h.Tt.Add(new DuongTron(LThay, new Diem(-5, -78), 5));
                Ln(h, LCat, 0, -20, t.Day, -20);
                h.GhiChu.Add((t.Ten, new(t.Day / 2, -330)));
                h.GhiChu.Add(("XÀ GỒ TƯỜNG", new(t.Day + 3, -120)));
                h.GhiChu.Add(("TÔN PHẲNG UỐN GỜ CHẮN NƯỚC, BƠM KEO", new(-30, -40)));
            }
            ThepHop(h, xk, 0, 40, 80);
            KhungKinh(h, xk - 7, 80, 330, -1);
            Ngat(h, xk - 30, 330, xk + 90, 330, tyLe);
            h.GhiChu.Add(("KHUNG CỬA THÉP HỘP 40×80", new(xk + 30, 50)));
            h.GhiChu.Add(("CỬA SỔ KÍNH KHUNG NHÔM", new(xk + 33, 250)));
            h.Cd.Add((new Diem2(trenGach ? D : t.Day, 0), CaoDo(c.CaoDoBau) + " (BẬU CỬA)"));
            return Dong(h);
        }

        private ToBanVe OpGocTuong(int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT ỐP GÓC TƯỜNG (MẶT BẰNG)", S = tyLe }; var t = Tam();
            const double canh = 150, dai = 480; double d = t.Day;
            // Hai mặt tường gặp nhau ở góc (0, 0); trong nhà về phía x, y dương.
            Ln(h, LCat, 10, 0, dai, 0); Ln(h, t.Panel ? LCat : LManh, d, d, dai, d); Ln(h, LCat, 0, 10, 0, dai); Ln(h, t.Panel ? LCat : LManh, d, d, d, dai);
            if (t.Panel)
            {
                To(h, MauToMau.GachCheo, 1.2 * tyLe, 10, 0, dai, 0, dai, d, 10, d); To(h, MauToMau.GachCheo, 1.2 * tyLe, 0, d, d, d, d, dai, 0, dai);
                Ln(h, LCat, 10, 0, 10, d); Ln(h, LCat, 0, d, d, d);
            }
            Ngat(h, dai, -25, dai, d + 25, tyLe); Ngat(h, -25, dai, d + 25, dai, tyLe);
            // Ốp ngoài: hai cánh 150, mép gấp 15; ốp trong bằng tôn phẳng.
            Pl(h, LCat, false, canh - 7, 6, canh - 7, -7, -7, -7, -7, canh - 7, 6, canh - 7);
            Pl(h, LCat, false, d + 110, d + 5, d + 5, d + 5, d + 5, d + 110);
            // Xà gồ tường hai mặt, ke góc.
            Pl(h, LThay, true, d + 5, d + 14, dai, d + 14, dai, d + 74, d + 5, d + 74); Pl(h, LThay, false, d + 14, d + 74, d + 14, dai); Pl(h, LThay, false, d + 74, d + 74, d + 74, dai);
            foreach (var (x, y) in new[] { (110.0, -7.0), (-7.0, 110), (d + 90, d + 5), (d + 5, d + 90) }) h.Tt.Add(new DuongTron(LThay, new Diem(x, y), 5));
            KichThuoc(h, -7, -7, canh - 7, -7, true, -7 - 9 * tyLe); KichThuoc(h, -7, -7, -7, canh - 7, false, -7 - 9 * tyLe);
            h.GhiChu.Add(("TÔN ỐP GÓC NGOÀI DÀY 0,45 MM, CÁNH 150×150, MÉP GẤP 15", new(60, -7)));
            h.GhiChu.Add(("VÍT TỰ KHOAN @300, BƠM KEO DƯỚI MÉP ỐP", new(110, -7)));
            h.GhiChu.Add((t.Ten, new(330, d / 2)));
            h.GhiChu.Add(("XÀ GỒ TƯỜNG", new(400, d + 50)));
            h.GhiChu.Add(("TÔN ỐP GÓC TRONG", new(d + 5, d + 60)));
            return Dong(h);
        }

        private ToBanVe UpNoc(int tyLe)
        {
            bool gio = Mai.CuaTroi.Count > 0;
            var h = new Hinh { Ten = gio ? "CHI TIẾT ÚP NÓC (NÓC GIÓ) VÀ KE CHẮN NƯỚC" : "CHI TIẾT ÚP NÓC VÀ KE CHẮN NƯỚC", S = tyLe };
            const double canh = 450, dai = 640; double i = Mai.DoDoc / 100;
            double Y(double x) => -i * Math.Abs(x);
            const double song = 28;
            foreach (int s in new[] { -1, 1 })
            {
                // Tôn mái cách nóc 60, ke chắn nước đứng 60 ở đầu tôn; úp nóc phủ 450 mỗi bên.
                Ln(h, LCat, s * 60, Y(60), s * dai, Y(dai)); Ln(h, LManh, s * 60, Y(60) + song, s * dai, Y(dai) + song); Ln(h, LManh, s * 60, Y(60), s * 60, Y(60) + song);
                Pl(h, LCat, false, s * 230, Y(230) + song + 2, s * 75, Y(75) + song + 2, s * 75, Y(75) + song + 62, s * 90, Y(90) + song + 66);
                Pl(h, LCat, false, 0, song + 100, s * canh, Y(canh) + song + 78, s * canh, Y(canh) + song + 10, s * (canh - 14), Y(canh) + song + 6);
                ThepZ(h, s * 200 + (s > 0 ? 0 : 0), Y(200) - 190, 60, 186);
                Ngat(h, s * dai, Y(dai) - 40, s * dai, Y(dai) + 80, tyLe);
                foreach (double x in new[] { 200.0, 420 }) h.Tt.Add(new DuongTron(LThay, new Diem(s * x, Y(x) + song + (x > 300 ? 80 : 4)), 5));
            }
            // Mặt trên kèo.
            foreach (int s in new[] { -1, 1 }) Ln(h, LThay, 0, -194, s * dai, Y(dai) - 194);
            KichThuoc(h, -canh, song + 100, 0, song + 100, true, song + 100 + 7 * tyLe); KichThuoc(h, 0, song + 100, canh, song + 100, true, song + 100 + 7 * tyLe);
            h.GhiChu.Add(("TÔN ÚP NÓC DÀY 0,45 MM, RỘNG 900, CÙNG MÀU TÔN MÁI", new(300, Y(300) + song + 88)));
            h.GhiChu.Add(("KE TÔN CHẮN NƯỚC CAO 60, CẮT THEO SÓNG TÔN", new(75, Y(75) + song + 45)));
            h.GhiChu.Add(("VÍT TỰ KHOAN CÓ ĐỆM CAO SU, BẮT TRÊN ĐỈNH SÓNG", new(420, Y(420) + song + 80)));
            h.GhiChu.Add(($"MÁI TÔN, i = {So(Mai.DoDoc)}%", new(560, Y(560) + 10)));
            h.GhiChu.Add(("XÀ GỒ MÁI", new(202, Y(200) - 100)));
            h.GhiChu.Add((gio ? "KHUNG NÓC GIÓ" : KeoThep ? "VÌ KÈO THÉP" : "DẦM MÁI BTCT", new(480, Y(480) - 194)));
            return Dong(h);
        }

        private ToBanVe DaiOngNuoc(OngThoatNuocDinhVi ong, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT ĐAI GIỮ ỐNG THOÁT NƯỚC MÁI (MẶT BẰNG)", S = tyLe };
            var w = _m.KienTruc.Tuong.Where(q => q.Loai == LoaiTuong.BaoChe).OrderByDescending(q => q.CaoXay > 0).ThenBy(q => Math.Min((q.Dau - new Diem2(ong.X, ong.Y)).DoDai, (q.Cuoi - new Diem2(ong.X, ong.Y)).DoDai)).First();
            double r = ong.DuongKinh / 2, D = w.CaoXay > 0 ? w.Day : 0, rong = Math.Max(260, r + 160), y = -r - 10; var t = Tam(w);
            // Tường nằm ngang phía trên (y từ 0), ống phía dưới.
            if (D > 0) { To(h, MauToMau.GachCheo, 2.2 * tyLe, -rong, 0, rong, 0, rong, D, -rong, D); Ln(h, LCat, -rong, D, rong, D); }
            else { Ln(h, LCat, -rong, t.Day, rong, t.Day); D = t.Day; }
            Ln(h, LCat, -rong, 0, rong, 0);
            foreach (int s in new[] { -1, 1 }) Ngat(h, s * rong, -25, s * rong, D + 25, tyLe);
            h.Tt.Add(new DuongTron(LCat, new Diem(0, y), r)); h.Tt.Add(new DuongTron(LManh, new Diem(0, y), r - Math.Max(3, r * 0.05)));
            // Đai thép dẹt ôm nửa ngoài ống, hai tai bắt vào tường.
            foreach (double d in new[] { 2.0, 5 })
            {
                var v = new List<double> { -r - 75, -d + 2, -r - d, -d + 2 };
                for (int k = 0; k <= 24; k++) { double g = Math.PI + Math.PI * k / 24; v.Add((r + d) * Math.Cos(g)); v.Add(y + (r + d) * Math.Sin(g)); }
                v.AddRange(new[] { r + d, -d + 2, r + 75, -d + 2 });
                Pl(h, LCat, false, v.ToArray());
            }
            foreach (int s in new[] { -1, 1 }) { Hcn(h, LThay, s * (r + 45) - 4, -9, s * (r + 45) + 4, Math.Min(60, D * 0.6)); Hcn(h, LThay, s * (r + 45) - 9, -10, s * (r + 45) + 9, -3); }
            h.GhiChu.Add((w.CaoXay > 0 ? $"TƯỜNG XÂY DÀY {w.Day:0}" : t.Ten, new(rong * 0.75, D * 0.6)));
            h.GhiChu.Add((w.CaoXay > 0 ? "VÍT NỞ M8, MỖI ĐAI HAI CÁI" : "VÍT TỰ KHOAN VÀO XÀ GỒ TƯỜNG, MỖI ĐAI HAI CÁI", new(r + 45, -6)));
            h.GhiChu.Add(("ĐAI THÉP DẸT 30×3 MẠ KẼM, CÁCH NHAU 1500", new((r + 5) * 0.8, y - (r + 5) * 0.6)));
            h.GhiChu.Add(($"ỐNG THOÁT NƯỚC MÁI {(string.IsNullOrWhiteSpace(ong.VatLieu) ? "PVC" : ong.VatLieu).ToUpperInvariant()} D{ong.DuongKinh:0}", new(r * 0.3, y - r * 0.95)));
            return Dong(h);
        }

        private ToBanVe MaiHien(CuaDinhVi c, CanopyDinhVi mai, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT MÁI HIÊN TRÊN CỬA XE", S = tyLe }; var t = Tam(c.Tuong);
            // y = 0 ở đáy mái hiên; đường bao như trên mặt đứng, mặt cắt.
            double v = mai.Vuon, cao = _c.MatDung.CanopyCao, dinhCua = c.CaoDoBau + c.Cao - mai.ZDay;
            TamDung(h, t, Math.Min(-60, dinhCua), cao + 450); Ngat(h, -40, cao + 450, t.Day + 320, cao + 450, tyLe);
            Pl(h, LCat, false, 0, 0, -v, 0, -v, cao - 250, -v + 200, cao - 80, 0, cao);
            // Khung thép hộp: thanh dưới, thanh trên dốc, thanh đứng chia đều, thanh xiên.
            double Yt(double x) => x < -v + 200 ? cao - 250 + (x + v) * 0.85 : cao - 80 + 80 * (x + v - 200) / (v - 200);
            Ln(h, LThay, -v + 25, 45, 0, 45); Pl(h, LThay, false, -v + 25, cao - 270, -v + 212, cao - 118, 0, cao - 42);
            int n = Math.Max(2, (int)Math.Round((v - 200) / 700));
            for (int k = 0; k <= n; k++)
            {
                double x = -v + 200 + (v - 200) * k / n - (k == n ? 45 : 0); foreach (double d in new[] { 0.0, 40 }) Ln(h, LThay, x + d, 45, x + d, Yt(x) - 40);
                if (k < n) Ln(h, LThay, x + 40, 45, -v + 200 + (v - 200) * (k + 1) / n - (k + 1 == n ? 45 : 0), Yt(x + (v - 200) / n) - 40);
            }
            // Xà gồ tường đỡ mái, cột phía trong; tôn chắn nước chỗ mái giáp tường.
            foreach (double y in new[] { 10.0, cao - 130 }) ThepC(h, t.Day, y, 60, 150, 1);
            foreach (double x in new[] { t.Day + 70, t.Day + 80, t.Day + 290, t.Day + 300 }) Ln(h, LThay, x, Math.Min(-60, dinhCua), x, cao + 450);
            Pl(h, LCat, false, -4, cao + 160, -4, cao + 8, -160, cao + 8 - 80.0 * 160 / (v - 200));
            KichThuoc(h, -v, 0, 0, 0, true, Math.Min(-60, dinhCua) - 6 * tyLe); KichThuoc(h, -v, 0, -v, cao - 250, false, -v - 7 * tyLe);
            h.GhiChu.Add((t.Ten, new(t.Day / 2, cao + 330)));
            h.GhiChu.Add((CotThep ? "CỘT THÉP" : "CỘT BTCT", new(t.Day + 290, cao + 240)));
            h.GhiChu.Add(("TÔN CHẮN NƯỚC BẮT VÍT VÀO TƯỜNG, BƠM KEO", new(-4, cao + 100)));
            h.GhiChu.Add(("TÔN MÁI HIÊN DỐC RA NGOÀI", new(-v * 0.35, Yt(-v * 0.35))));
            h.GhiChu.Add(("XÀ GỒ TƯỜNG ĐỠ MÁI HIÊN", new(t.Day + 3, cao - 60)));
            h.GhiChu.Add(("KHUNG THÉP HỘP 40×40, TIẾT DIỆN THEO BẢN VẼ KẾT CẤU", new(-v * 0.2, 45)));
            h.GhiChu.Add(("TRẦN MÁI HIÊN TÔN PHẲNG", new(-v * 0.3, 0)));
            h.Cd.Add((new Diem2(-v, 0), CaoDo(mai.ZDay) + " (ĐÁY HIÊN)"));
            return Dong(h);
        }

        private ToBanVe DauCuaTruot(CuaDinhVi c, int tyLe)
        {
            var h = new Hinh { Ten = "CHI TIẾT TREO CỬA TRƯỢT", S = tyLe }; var t = Tam(c.Tuong);
            // y = 0 ở đỉnh lỗ cửa. Ray C treo ngoài mặt tường, cánh trượt phủ trên lỗ cửa.
            TamDung(h, t, 0, 520); Ngat(h, -40, 520, t.Day + 230, 520, tyLe);
            ThepC(h, t.Day, 15, 60, 150, 1); ThepC(h, t.Day, 300, 60, 150, 1);
            Pl(h, LThay, true, t.Day, 0, t.Day + 60, 0, t.Day + 60, -420, t.Day, -420);
            foreach (double x in new[] { t.Day + 70, t.Day + 210 }) Ln(h, LThay, x, -420, x, 520);
            const double xr = -170;
            // Ray C200×72×20 miệng quay xuống, bát treo vào xà gồ.
            Pl(h, LCat, false, xr + 25, 60, xr + 10, 60, xr + 10, 160, xr + 140, 160, xr + 140, 60, xr + 125, 60);
            Hcn(h, LCat, xr + 60, 160, 0, 170); Hcn(h, LCat, -10, 100, 0, 240);
            foreach (double x in new[] { xr + 45, xr + 105 }) { h.Tt.Add(new DuongTron(LCat, new Diem(x, 87), 24)); h.Tt.Add(new DuongTron(LThay, new Diem(x, 87), 7)); }
            Hcn(h, LThay, xr + 45, 82, xr + 105, 92); Hcn(h, LCat, xr + 69, -30, xr + 81, 92);
            // Cánh cửa: khung thép hộp bọc tôn hai mặt.
            ThepHop(h, xr + 50, -80, 50, 50); Ln(h, LCat, xr + 46, -30, xr + 46, -420); Ln(h, LCat, xr + 104, -30, xr + 104, -420);
            // Diềm che ray.
            Pl(h, LCat, false, -4, 300, -4, 225, xr - 30, 200, xr - 30, 10, xr - 20, 10);
            Ngat(h, xr - 10, -420, t.Day + 230, -420, tyLe);
            foreach (var (x, y) in new[] { (-5.0, 215.0), (-5.0, 125.0), (-4.0, 275.0) }) h.Tt.Add(new DuongTron(LThay, new Diem(x, y), 6));
            h.GhiChu.Add((t.Ten, new(t.Day / 2, 440)));
            h.GhiChu.Add(("TÔN DIỀM CHE RAY, CHẮN NƯỚC", new(xr - 30, 150)));
            h.GhiChu.Add(("BÁT THÉP DÀY 10 TREO RAY VÀO XÀ GỒ, @600", new(-30, 165)));
            h.GhiChu.Add(("RAY CỬA THÉP C200×72×20", new(xr + 140, 120)));
            h.GhiChu.Add(("CON LĂN, BU LÔNG TREO CÁNH CỬA", new(xr + 81, 20)));
            h.GhiChu.Add(("CÁNH CỬA KHUNG THÉP HỘP 50×50 BỌC TÔN", new(xr + 104, -250)));
            h.GhiChu.Add(("KHUNG CỬA THÉP", new(t.Day + 60, -330)));
            h.GhiChu.Add(("XÀ GỒ TƯỜNG", new(t.Day + 3, 380)));
            h.Cd.Add((new Diem2(0, 0), CaoDo(c.CaoDoBau + c.Cao) + " (ĐỈNH CỬA)"));
            return Dong(h);
        }

        /// <summary>Các lớp nền trong nhà bên phải x0, dưới cốt 0; trả về đáy lớp cuối.</summary>
        private double LopNenTrongNha(Hinh h, double x0, double x1, double k)
        {
            double z = 0;
            foreach (var l in LopNen.Doc(Mai.LopNen).Where(l => l.Day > 0))
            {
                To(h, MatCat.MauNen(l.VatLieu), k, x0, z - l.Day, x1, z - l.Day, x1, z, x0, z);
                Ln(h, l.VatLieu == VatLieuNen.BeTong ? "KT-MC-BTCT" : LManh, x0, z - l.Day, x1, z - l.Day); z -= l.Day;
            }
            Ln(h, "KT-MC-BTCT", x0, 0, x1, 0);
            return z;
        }

        private ToBanVe HeRanh(TuongDinhVi w, int tyLe)
        {
            var n = _m.KienTruc.Nen; double W = n.RongViaHe, R = n.RongRanh, san = n.CotNgoaiNha, D = w.Day, k = MauVatLieu.ChiTiet(tyLe);
            var h = new Hinh { Ten = R > 0 ? "MẶT CẮT HÈ VÀ RÃNH THOÁT NƯỚC QUANH NHÀ" : "MẶT CẮT HÈ QUANH NHÀ", S = tyLe };
            const double lot = 100, thanh = 110, nap = 70, sauRanh = 400;
            double caoHe = Math.Min(-20, san + 0.02 * W), xNgoai = -W - (R > 0 ? R : 110) - 450, tren = 450;
            double Yh(double x) => caoHe + (caoHe - san) * x / W; // mặt hè dốc 2 % ra ngoài
            double day = Math.Min(LopNenTrongNha(h, D, D + 600, k), san - (R > 0 ? sauRanh + 200 : 350)) - 60;
            // Tường và phần dưới nền.
            To(h, MauToMau.GachCheo, 2 * tyLe, 0, day + 60, D, day + 60, D, tren, 0, tren); Ln(h, LCat, 0, day + 60, 0, tren); Ln(h, LCat, D, day + 60, D, tren); Ngat(h, -40, tren, D + 40, tren, tyLe);
            // Hè: láng vữa trên bê tông lót.
            double mep = R > 0 ? -W + thanh : -W;
            To(h, MauToMau.BeTongLot, 0.8 * k, mep, Yh(mep) - 20 - lot, 0, Yh(0) - 20 - lot, 0, Yh(0) - 20, mep, Yh(mep) - 20);
            Ln(h, LCat, mep, Yh(mep), 0, Yh(0)); Ln(h, LManh, mep, Yh(mep) - 20, 0, Yh(0) - 20); Ln(h, LCat, mep, Yh(mep) - 20 - lot, 0, Yh(0) - 20 - lot);
            double mepDuoi = R > 0 ? mep + 50 : mep, zMep = R > 0 ? san - sauRanh : day; // đáy rãnh nhô 50 khỏi thành
            To(h, MauToMau.Dat, k, mepDuoi, day, 0, day, 0, zMep, mepDuoi, zMep);
            if (R > 0) To(h, MauToMau.Dat, k, mep, zMep, 0, zMep, 0, Yh(0) - 20 - lot, mep, Yh(mep) - 20 - lot);
            if (R > 0)
            {
                // Lòng rãnh rộng R nằm sát mép ngoài hè như mặt bằng; thành gạch, đáy bê tông, nắp đan.
                double a = -W - R, dr = san - sauRanh; // đáy lòng rãnh
                foreach (var (x0, x1) in new[] { (a - thanh, a), (-W, -W + thanh) }) { To(h, MauToMau.GachCheo, 2 * tyLe, x0, dr, x1, dr, x1, san - nap, x0, san - nap); Hcn(h, LCat, x0, dr, x1, san - nap); }
                Hcn(h, LCat, a - thanh, san - nap, -W + thanh, san); To(h, MauToMau.BeTong, k, a - thanh, san - nap, -W + thanh, san - nap, -W + thanh, san, a - thanh, san);
                Hcn(h, LCat, a - thanh - 50, dr - lot, -W + thanh + 50, dr); To(h, MauToMau.BeTongLot, 0.8 * k, a - thanh - 50, dr - lot, -W + thanh + 50, dr - lot, -W + thanh + 50, dr, a - thanh - 50, dr);
                Ln(h, "KT-DAT", xNgoai, san, a - thanh, san); To(h, MauToMau.Dat, k, xNgoai, day, a - thanh - 50, day, a - thanh - 50, san, xNgoai, san);
                KichThuoc(h, a, dr - lot, -W, dr - lot, true, day - 6 * tyLe);
                h.GhiChu.Add(("NẮP ĐAN BTCT DÀY 70, CÓ KHE THU NƯỚC", new(-W + 40, san - 30)));
                h.GhiChu.Add(("THÀNH RÃNH XÂY GẠCH ĐẶC DÀY 110, TRÁT VỮA XI MĂNG", new(-W + 70, san - 230)));
                h.GhiChu.Add(("ĐÁY RÃNH BÊ TÔNG LÓT DÀY 100, ĐỘ DỐC DỌC THEO BẢN VẼ THOÁT NƯỚC", new(-W + 100, dr - 60)));
            }
            else
            {
                Hcn(h, LCat, -W - 110, san - 250, -W, Yh(-W)); To(h, MauToMau.GachCheo, 2 * tyLe, -W - 110, san - 250, -W, san - 250, -W, Yh(-W), -W - 110, Yh(-W));
                Ln(h, "KT-DAT", xNgoai, san, -W - 110, san); To(h, MauToMau.Dat, k, xNgoai, day, -W - 110, day, -W - 110, san, xNgoai, san);
                h.GhiChu.Add(("BÓ HÈ XÂY GẠCH DÀY 110", new(-W - 30, san - 150)));
            }
            Ngat(h, D + 600, day, D + 600, 60, tyLe);
            KichThuoc(h, -W, day, 0, day, true, day - 6 * tyLe);
            h.GhiChu.Add(($"HÈ LÁNG VỮA XI MĂNG DÀY 20, BÊ TÔNG LÓT DÀY {lot:0}, DỐC 2% RA NGOÀI", new(-W * 0.45, Yh(-W * 0.45) - 10)));
            h.GhiChu.Add((w.CaoXay > 0 ? $"TƯỜNG XÂY DÀY {D:0}, TRÁT HAI MẶT" : "TƯỜNG BAO", new(D * 0.6, tren * 0.6)));
            h.GhiChu.Add(("NỀN NHÀ, CÁC LỚP XEM CHI TIẾT CẤU TẠO NỀN", new(D + 350, -40)));
            h.GhiChu.Add(("ĐẤT ĐẦM CHẶT", new(-W * 0.3, (Yh(0) - 120 + day) / 2)));
            h.Cd.Add((new Diem2(D, 0), "±0.000 (NỀN)")); if (san < -3.2 * tyLe) h.Cd.Add((new Diem2(xNgoai, san), CaoDo(san) + " (SÂN)"));
            return Dong(h);
        }

        private ToBanVe DuongDoc(RamDinhVi ram, int tyLe)
        {
            var h = new Hinh { Ten = "MẶT CẮT ĐƯỜNG DỐC VÀO CỬA XE", S = tyLe };
            double dai = (ram.Bien[3] - ram.Bien[0]).DoDai, san = _m.KienTruc.Nen.CotNgoaiNha, k = MauVatLieu.ChiTiet(tyLe), D = ram.Cua.Tuong?.Day ?? 200;
            const double bt = 150, cp = 200; double xNgoai = -dai - 500;
            double Y(double x) => x >= 0 ? 0 : san * -x / dai;
            double day = Math.Min(LopNenTrongNha(h, D, D + 700, k), san - bt - cp) - 150;
            // Dầm, giằng dưới cửa rồi tới bản dốc bê tông và lớp cấp phối.
            Hcn(h, "KT-MC-BTCT", 0, -400, D, 0); To(h, MauToMau.BeTong, k, 0, -400, D, -400, D, 0, 0, 0);
            void Lop(double tren, double duoi, MauToMau mau) { To(h, mau, k, -dai, san - duoi, 0, -duoi, 0, -tren, -dai, san - tren); Ln(h, mau == MauToMau.BeTong ? "KT-MC-BTCT" : LManh, -dai, san - duoi, 0, -duoi); }
            Lop(0, bt, MauToMau.BeTong); Lop(bt, bt + cp, MatCat.MauNen(VatLieuNen.Lot));
            Pl(h, "KT-MC-BTCT", false, 0, 0, -dai, san, -dai, san - bt);
            Ln(h, LManh, -dai + 40, san - 45, -30, -45); // lưới thép
            for (double x = -dai + 150; x < -120; x += Math.Max(100, 5.0 * tyLe)) Pl(h, LCat, false, x, Y(x), x + 8, Y(x) - 12, x + 24, Y(x) - 12, x + 32, Y(x + 32)); // xẻ rãnh chống trượt
            // Mặt đường ngoài sân.
            To(h, MauToMau.BeTong, k, xNgoai, san - bt, -dai - 20, san - bt, -dai - 20, san, xNgoai, san); Pl(h, LCat, true, xNgoai, san - bt, -dai - 20, san - bt, -dai - 20, san, xNgoai, san);
            To(h, MatCat.MauNen(VatLieuNen.Lot), k, xNgoai, san - bt - cp, -dai, san - bt - cp, -dai, san - bt, xNgoai, san - bt);
            To(h, MauToMau.Dat, k, xNgoai, day, 0, day, 0, san - bt - cp, xNgoai, san - bt - cp); To(h, MauToMau.Dat, k, -dai, san - bt - cp, 0, san - bt - cp, 0, -bt - cp);
            Hcn(h, LThay, 20, 0, 80, 420); Ngat(h, 0, 420, 100, 420, tyLe); Ngat(h, D + 700, day, D + 700, 60, tyLe);
            KichThuoc(h, -dai, day, 0, day, true, day - 6 * tyLe);
            double doc = -san / dai * 100;
            h.GhiChu.Add(($"BẢN DỐC BÊ TÔNG DÀY {bt:0}, LƯỚI THÉP D8A200, DỐC {So(doc, "0.#")}%", new(-dai * 0.3, Y(-dai * 0.3) - 80)));
            h.GhiChu.Add(("XẺ RÃNH CHỐNG TRƯỢT 30×12", new(-dai * 0.15, Y(-dai * 0.15))));
            h.GhiChu.Add(($"CẤP PHỐI ĐÁ DĂM DÀY {cp:0}, ĐẦM CHẶT K98", new(-dai * 0.4, Y(-dai * 0.4) - bt - cp / 2)));
            h.GhiChu.Add(($"CỬA XE {ram.Cua.Ma}", new(80, 260)));
            h.GhiChu.Add(("GIẰNG BTCT DƯỚI CỬA, XEM BẢN VẼ KẾT CẤU", new(D * 0.7, -300)));
            h.GhiChu.Add(("NỀN NHÀ", new(D + 400, -40)));
            h.GhiChu.Add(("KHE LÚN 20 CHÈN NHỰA ĐƯỜNG", new(-dai - 10, san - 60)));
            h.Cd.Add((new Diem2(0, 0), "±0.000 (NỀN)")); if (san < -3.2 * tyLe) h.Cd.Add((new Diem2(xNgoai, san), CaoDo(san) + " (SÂN)"));
            return Dong(h);
        }
    }
}
