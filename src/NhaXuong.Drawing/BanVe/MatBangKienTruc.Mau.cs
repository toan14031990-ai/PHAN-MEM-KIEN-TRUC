using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Core.RaSoat;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Chữ và ký hiệu chép theo bản vẽ mẫu xưởng 78 × 33 m: ram dốc có mũi tên lối xe, tên tầng và diện tích giữa nhà, tên thang bộ.</summary>
    public sealed partial class MatBangKienTruc
    {
        private Chu ChuMau(string nd, Diem p, double co, CanLe le = CanLe.GiuaDuoi) =>
            new() { Lop = "KT-CHU", NoiDung = nd, ViTri = p, ChieuCao = co * _s, CanLe = le, KieuChu = "NX_GHICHU" };

        private bool ConCho(Chu c, double ho = 0.4) { var h = DoDacChu.HopBao(c).No(ho * _s); return !_daDat.Any(o => o.Cat(h)); }

        /// <summary>Đường bao khép kín quanh từng vùng (xưởng, thang bộ, văn phòng, WC, ram dốc) trên lớp NT-… theo quy tắc của phần mềm PCCC,
        /// để mở bản vẽ ra là nhận dạng được. Loại vùng nào chưa có tên lớp trong chuan_ban_ve.json thì không vẽ.</summary>
        private void VeVungNhanDang()
        {
            void Vung(string loai, double x0, double y0, double x1, double y1)
            {
                if (_c.MatBang.VungNhanDang.TryGetValue(loai, out var lop) && lop != "")
                    _to.Them(new DaTuyen(lop, new[] { new Diem(x0, y0), new Diem(x1, y0), new Diem(x1, y1), new Diem(x0, y1) }, true));
            }
            if (!LaVp)
            {
                var h = HopNha;
                bool gach = KT.TuongTang(1).Any(w => w.Loai == LoaiTuong.BaoChe && w.CaoXay > 0);
                Vung(gach ? "xuongGach" : "xuongTon", h.XMin, h.YMin, h.XMax, h.YMax);
                if (NT != null) foreach (var b in NT.Buong) Vung("thang", b.X0, b.Y0, b.X1, b.Y1);
                if (Tang == 1 && _c.MatBang.VungNhanDang.TryGetValue("ramDoc", out var lopRam) && lopRam != "")
                    foreach (var r in KT.Nen.Ram) _to.Them(new DaTuyen(lopRam, r.Bien.Select(D), true));
            }
            if (KT.VanPhong is var (x0, y0, x1, y1)) Vung("vanPhong", x0, y0, x1, y1);
            foreach (var p in KT.Phong.Where(p => p.LaWc && p.Tang == Tang && TrongVung(p.Tam))) Vung("wc", p.X0, p.Y0, p.X1, p.Y1);
        }

        /// <summary>Nền màu nhạt theo loại phòng, vẽ trước mọi nét.</summary>
        private void VeMauPhong()
        {
            void To(double x0, double y0, double x1, double y1, (byte, byte, byte) mau) => ToBien(new[] { new Diem(x0, y0), new Diem(x1, y0), new Diem(x1, y1), new Diem(x0, y1) }, mau);
            void ToBien(IEnumerable<Diem> bien, (byte, byte, byte) mau) => _to.Them(new ToMau(MauMatNgoai.LopPhong, bien, MauToMau.Dac) { MauRieng = mau });
            // Nền xưởng để trống: mảng quá rộng, trên nền đen của AutoCAD sẽ chói và chìm chữ.
            if (!LaVp && Tang == 1) foreach (var r in KT.Nen.Ram) ToBien(r.Bien.Select(D), MauMatNgoai.NenRam);
            foreach (var p in KT.Phong.Where(p => p.Tang == Tang && TrongVung(p.Tam))) To(p.X0, p.Y0, p.X1, p.Y1, MauMatNgoai.Phong(p.Ten, p.LaWc, p.LaHanhLang));
            foreach (var t in KT.CauThang.Where(t => TrongVung(TamThang(t)) && NT?.Buong.Any(b => b.Ma == t.Ma) != true && Tang >= t.TangChan && Tang <= t.TangDinh)) To(t.HopBao.X0, t.HopBao.Y0, t.HopBao.X1, t.HopBao.Y1, MauMatNgoai.NenThang);
            if (!LaVp && NT != null) foreach (var b in NT.Buong) To(b.X0, b.Y0, b.X1, b.Y1, MauMatNgoai.NenThang);
        }

        /// <summary>Ram theo mẫu: khung ram, hai nét khuất từ hai góc ngoài chụm về giữa cửa, mũi tên rỗng lối xe hàng (lớp AA-ELEV-PCN7) chỉ vào nhà.</summary>
        private void VeRam(RamDinhVi r)
        {
            _to.Them(new DaTuyen("KT-RAM", r.Bien.Select(D), true));
            Diem2 a = r.Bien[0], b = r.Bien[1], b1 = r.Bien[2], a1 = r.Bien[3];
            var giua = (a + b) * 0.5; var vao = ((a + b) * 0.5 - (a1 + b1) * 0.5).DonVi; var doc = (b - a).DonVi;
            double sau = (giua - (a1 + b1) * 0.5).DoDai;
            _to.Them(new DuongThang("KT-RAM-KHUAT", D(a1), D(giua)));
            _to.Them(new DuongThang("KT-RAM-KHUAT", D(b1), D(giua)));
            // Mũi tên rỗng rộng 1354 và thanh 960 × 106 phía sau, nằm giữa phần ngoài của ram.
            double k = Math.Min(1, sau / 2000);
            var g = giua - vao * (sau * 0.5);
            Diem Q(double x, double y) => D(g + doc * (x * k) + vao * (y * k));
            _to.Them(new DaTuyen("KT-LOIXE", new[] { Q(0, 0), Q(677, -260), Q(480, -260), Q(480, -330), Q(-480, -330), Q(-480, -260), Q(-677, -260) }, true));
            _to.Them(new DaTuyen("KT-LOIXE", new[] { Q(-480, -400), Q(480, -400), Q(480, -506), Q(-480, -506) }, true));
        }

        /// <summary>"RAM DỐC LỐI XE HÀNG" kèm đường dẫn: ghi một lần, ưu tiên ram phía trên hoặc bên phải (hai phía không có kích thước).</summary>
        private void VeChuRam()
        {
            if (Tang != 1) return;
            var h = HopNha;
            foreach (var r in KT.Nen.Ram.OrderBy(r => { var p = r.Tu; return p.Y > h.YMax ? 0 : p.X > h.XMax ? 1 : p.Y < h.YMin ? 2 : 3; }))
            {
                double x0 = r.Bien.Min(p => p.X), x1 = r.Bien.Max(p => p.X), y0 = r.Bien.Min(p => p.Y), y1 = r.Bien.Max(p => p.Y);
                bool dung = x1 - x0 > y1 - y0;
                double rong = DoDacChu.ChieuRong("RAM DỐC LỐI XE HÀNG", _c.MatBang.CoChuTen) * _s;
                // Ram ngang (mặt dọc nhà): chữ ở bên cạnh ram; ram dọc (đầu hồi): chữ phía trên hoặc dưới ram.
                var thu = dung
                    ? new[] { new Diem(x0 - 2 * _s - rong, (y0 + y1) / 2), new Diem(x1 + 2 * _s, (y0 + y1) / 2) }
                    : new[] { new Diem(p1(x0, x1), y1 + 2.5 * _s), new Diem(p1(x0, x1), y0 - 2.5 * _s) };
                double p1(double a, double b) => (a + b) / 2 < h.XMin ? b - rong - 0.5 * _s : a + 0.5 * _s;
                foreach (var p in thu)
                {
                    // Gạch ngang nằm dưới ram thì đường dẫn đi lên, chữ đặt dưới gạch để không bị cắt.
                    bool duoiGach = !dung && p.Y < y0; double coTen = _c.MatBang.CoChuTen;
                    var c = duoiGach ? ChuMau("RAM DỐC LỐI XE HÀNG", new Diem(p.X, p.Y - (0.6 + 0.6 * coTen) * _s), coTen, CanLe.TraiTren)
                        : ChuMau("RAM DỐC LỐI XE HÀNG", new Diem(p.X, p.Y + (0.6 + 0.25 * coTen) * _s), coTen, CanLe.TraiDuoi);
                    if (!ConCho(c)) continue;
                    Them(c);
                    var g1 = new Diem(p.X, p.Y); var g2 = new Diem(p.X + rong, p.Y);
                    var dich = new Diem((x0 + x1) / 2, (y0 + y1) / 2);
                    var gan = Math.Abs(g1.X - dich.X) < Math.Abs(g2.X - dich.X) ? g1 : g2;
                    _to.Them(new DuongThang("KT-RAM", g1, g2));
                    MuiTenDan(gan, dung ? new Diem(gan.X < x0 ? x0 + 0.08 * (x1 - x0) : x1 - 0.08 * (x1 - x0), y0 + 0.4 * (y1 - y0)) : new Diem(dich.X, p.Y > y1 ? y1 - 0.12 * (y1 - y0) : y0 + 0.12 * (y1 - y0)));
                    return;
                }
            }
        }

        private void MuiTenDan(Diem tu, Diem den)
        {
            var a = D2(tu); var b = D2(den); var u = (b - a).DonVi; var n = u.Xoay90;
            _to.Them(new DuongThang("KT-RAM", tu, den));
            _to.Them(new ToMau("KT-RAM", new[] { den, D(b - u * (1.8 * _s) + n * (0.35 * _s)), D(b - u * (1.8 * _s) - n * (0.35 * _s)) }, MauToMau.Dac));
        }

        /// <summary>Nhóm chữ giữa nhà: cốt nền, tên tầng, tên xưởng, diện tích, hạng nguy hiểm cháy; tự tìm ô lưới trống gần tâm nhà.</summary>
        private void VeTenTang()
        {
            double cao = NT != null && Tang > 1 ? NT.ZTang(Tang) : 0;
            double dt = DaiNha * RongNha;
            if (KT.VanPhong is var (vx0, vy0, vx1, vy1)) dt -= Math.Max(0, Math.Min(vx1, DaiNha) - Math.Max(vx0, 0)) * Math.Max(0, Math.Min(vy1, RongNha) - Math.Max(vy0, 0));
            if (NT != null) dt -= NT.Buong.Sum(b => (b.X1 - b.X0) * (b.Y1 - b.Y0));
            var rs = _m.CongTrinh.RaSoat; var md = QuyTacRaSoat.MacDinh().MacDinhCongTrinh;
            string hang = _m.CongTrinh.KhoiNha.NhieuTang?.LoiLenCao?.HangNguyHiemChay ?? rs?.HangNguyHiemChayNo ?? md.HangNguyHiemChayNo;
            string bac = rs?.BacChiuLua ?? (K.LoaiKhung == Core.MoHinh.LoaiKhung.Btct ? md.BacChiuLuaBtct : md.BacChiuLuaThep);
            var dong = new[] { $"TẦNG {Tang}", _m.CongTrinh.ChuTheoNha("XƯỞNG SẢN XUẤT"), $"S= {(dt / 1e6).ToString("0", CultureInfo.InvariantCulture)}M2", $"DỰ KIẾN HẠNG {hang} ( BẬC CHỊU LỬA BẬC {bac})" };
            double co = _c.MatBang.CoChuPhu, hDong = 1.9 * co * _s;
            double rong = dong.Max(d => DoDacChu.ChieuRong(d, co)) * _s, caoNhom = (dong.Length + 2.1) * hDong;

            var ngang = Luoi.TrucNgangChinh.Select(t => t.ToaDo).ToList(); var doc = Luoi.TrucDocChinh.Select(t => t.ToaDo).ToList();
            var vat = _daDat.ToList();
            vat.AddRange(_m.Cot.Select(c => new Hop(c.X - c.KichThuocX / 2, c.Y - c.KichThuocY / 2, c.X + c.KichThuocX / 2, c.Y + c.KichThuocY / 2)));
            vat.AddRange(KT.Phong.Where(p => p.Tang == Tang).Select(p => new Hop(p.X0, p.Y0, p.X1, p.Y1)));
            vat.AddRange(KT.CauThang.Select(c => c.HopBao).Select(h => new Hop(h.X0, h.Y0, h.X1, h.Y1)));
            if (NT != null) vat.AddRange(NT.Buong.Select(b => new Hop(b.X0, b.Y0, b.X1, b.Y1)));
            if (KT.VanPhong is var (a0, b0, a1, b1)) vat.Add(new Hop(a0, b0, a1, b1));
            Diem? chon = null; double tot = double.MaxValue;
            for (int i = 0; i + 1 < ngang.Count; i++)
                for (int j = 0; j + 1 < doc.Count; j++)
                    foreach (double f in new[] { 0.5, 0.35, 0.65, 0.22, 0.78 })
                    {
                        var p = new Diem((ngang[i] + ngang[i + 1]) / 2, doc[j] + f * (doc[j + 1] - doc[j]));
                        double kc = (p - new Diem(DaiNha / 2, RongNha / 2)).DoDai;
                        // Chữ được phép vắt qua đường trục, không đè cột, thang, phòng và chữ khác.
                        if (kc >= tot || vat.Any(v => v.Cat(Hop.TuTamVaKichThuoc(p, rong + 2 * _s, caoNhom)))) continue;
                        tot = kc; chon = p;
                    }
            if (chon is not Diem q) return;
            double y = q.Y + caoNhom / 2 - hDong;
            VeCotCao(new Diem2(q.X - 3.5 * _s, y), cao);
            y -= 0.7 * hDong;
            foreach (var d in dong) { y -= hDong; Them(ChuMau(d, new Diem(q.X, y), co)); }
        }

        private ThangMaiDinhVi? _thangMai; private bool _daTimThangMai;
        /// <summary>Thang thép lên mái chạy suốt mặt ngoài tường nên có trên mặt bằng mọi tầng; mặt bằng phóng to khối văn phòng không vẽ.</summary>
        private ThangMaiDinhVi? ThangMai
        {
            get
            {
                if (!_daTimThangMai) { _daTimThangMai = true; _thangMai = LaVp ? null : PhuKienMau.ThangLenMai(_m, _c); }
                return _thangMai;
            }
        }

        private void VeThangLenMai()
        {
            if (ThangMai is not { } t) return;
            double r = _c.MatDung.ThangRong / 2; const string L = PhuKienMau.LopThangMai;
            // Block: gốc ở mặt ngoài tường trên tim thang, trục Y ra ngoài nhà; chỉ xoay theo tường.
            PhuKienMau.ChenThangMai(_to, "MB_TANG", D(t.Tam), k =>
            {
                foreach (var d in new[] { -r, r }) k.Add(new DuongThang(L, new Diem(d, 0), new Diem(d, 410)));
                foreach (var y in new[] { 350.0, 410.0 }) k.Add(new DuongThang(L, new Diem(-r, y), new Diem(r, y)));
                foreach (var rr in new[] { r + 130, r + 80 }) k.Add(new CungTron(L, new Diem(0, ChoThangMai.Nho - r - 130), rr, 0, 180));
                foreach (var d in new[] { -r - 130, r + 130 }) k.Add(new DuongThang(L, new Diem(d, 350), new Diem(d, ChoThangMai.Nho - r - 130)));
                foreach (var d in new[] { -1, 1 }) k.Add(new DuongThang(L, new Diem(d * r, 350), new Diem(d * (r + 130), 350)));
            }, goc: t.Goc);
            double n = r + 130; var p = t.Ra.Xoay90 * n;
            _daDat.Add(Hop.BaoQuanh(new[] { D(t.Tam - p), D(t.Tam + p + t.Ra * ChoThangMai.Nho) }));
        }

        /// <summary>"THANG LÊN MÁI": ghi ngoài nhà cạnh thang, phía còn trống; hình thu nhỏ trên khung xem cũng ghi để thấy chỗ mà kéo.</summary>
        private void VeTenThangMai()
        {
            if (ThangMai is not { } t) return;
            const string nd = "THANG LÊN MÁI"; double co = _c.MatBang.CoChuTen, h = co * _s, w = DoDacChu.ChieuRong(nd, co, false) * _s, n = _c.MatDung.ThangRong / 2 + 130;
            foreach (double xa in new[] { 1.0, 3.0, 5.0 })
                foreach (var chu in t.TheoX
                    ? new[] { 1, -1 }.Select(p => ChuMau(nd, new Diem(t.Tam.X + p * (n + xa * _s + w / 2), t.Ra.Y > 0 ? t.Tam.Y + 0.8 * _s : t.Tam.Y - 1.2 * _s - h), co))
                    : new[] { 1, -1 }.Select(p => ChuMau(nd, new Diem(t.Tam.X + t.Ra.X * (0.8 * _s + w / 2), p > 0 ? t.Tam.Y + n + xa * _s : t.Tam.Y - n - (xa + 0.8) * _s - h), co)))
                    if (ConCho(chu) && !_to.VungKyHieuCat.Any(v => DoDacChu.HopBao(chu).Cat(new Hop(v.X0, v.Y0, v.X1, v.Y1)))) { Them(chu); return; }
        }

        /// <summary>"THANG BỘ 01": ghi trong nhà, sát vách buồng thang.</summary>
        private void VeTenThang(BuongThangDinhVi b)
        {
            string so = new string(b.Ma.Where(char.IsDigit).ToArray());
            string nd = "THANG BỘ " + (so.Length == 1 ? "0" + so : so);
            bool duoi = (b.Y0 + b.Y1) / 2 < RongNha / 2;
            double x = (b.X0 + b.X1) / 2, co = _c.MatBang.CoChuTen, h = co * _s;
            double lech = Math.Max(0, (b.X1 - b.X0 - DoDacChu.ChieuRong(nd, co, false) * _s) / 2);
            foreach (double kc in new[] { 0.9, 3.0, 5.0 })
            foreach (double dx in new[] { 0, -0.3, 0.3, -0.6, 0.6, -1, 1 })
            {
                // Dấu tiếng Việt cao hơn chữ hoa nên phía dưới buồng thang chừa thêm chỗ. Vướng mã cửa, nhãn chịu lửa thì dời dọc vách trước.
                var c = ChuMau(nd, new Diem(x + dx * lech, duoi ? b.Y1 + kc * _s : b.Y0 - (kc + 0.8) * _s - h), co);
                if (!ConCho(c)) continue;
                Them(c); return;
            }
        }

        /// <summary>Nhãn giới hạn chịu lửa của cửa (vd "EI60") đóng khung, đặt sát mã cửa <paramref name="ma"/>: phía ngoài mã trước, rồi hai bên.</summary>
        private void VeChiuLua(CuaDinhVi c, Chu ma, Diem2 huong)
        {
            if (c.ChiuLua == "") return;
            double co = _c.MatBang.CoChuTen, cao = 2.2 * co * _s, rong = (DoDacChu.ChieuRong(c.ChiuLua, co, true) + 1.6 * co) * _s;
            var hm = DoDacChu.HopBao(ma); var tam = hm.Tam;
            bool dung = Math.Abs(huong.X) < 0.5; double ho = 0.7 * _s;
            var ngoai = dung ? new Diem(tam.X, huong.Y > 0 ? hm.YMax + ho + cao / 2 : hm.YMin - ho - cao / 2) : new Diem(huong.X > 0 ? hm.XMax + ho + rong / 2 : hm.XMin - ho - rong / 2, tam.Y);
            // Cửa trên vách đứng: khung EI60 thẳng mép chữ phía vách, không lấn vào vách.
            double xDoc = dung ? tam.X : huong.X > 0 ? hm.XMin + rong / 2 : hm.XMax - rong / 2;
            var tren = new Diem(xDoc, hm.YMax + ho + cao / 2); var duoi = new Diem(xDoc, hm.YMin - ho - cao / 2);
            var phai = new Diem(hm.XMax + ho + rong / 2, tam.Y); var trai = new Diem(hm.XMin - ho - rong / 2, tam.Y);
            var thu = dung ? new[] { ngoai, phai, trai } : tam.Y > RongNha / 2 ? new[] { duoi, tren, ngoai } : new[] { tren, duoi, ngoai };   // về phía trong nhà, không đè tường bao
            foreach (var p in thu)
            {
                var h = Hop.TuTamVaKichThuoc(p, rong, cao);
                if (_daDat.Any(o => o.Cat(h.No(0.2 * _s)))) continue;
                string nhom = "CHIULUA-" + c.Ma + "-" + c.ViTri;
                _to.Them(new DaTuyen("KT-CHIULUA", new[] { new Diem(h.XMin, h.YMin), new Diem(h.XMax, h.YMin), new Diem(h.XMax, h.YMax), new Diem(h.XMin, h.YMax) }, true) { Nhom = nhom });
                _to.Them(new Chu { Lop = "KT-CHIULUA", NoiDung = c.ChiuLua, ViTri = p, ChieuCao = co * _s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Nhom = nhom });
                _daDat.Add(h);
                return;
            }
        }
    }
}
