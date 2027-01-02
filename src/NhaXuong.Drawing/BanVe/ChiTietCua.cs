using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Khung nhìn "CHI TIẾT CỬA": mặt đứng từng mã cửa (khung, cánh, nan cuốn, chớp, chiều mở), kích thước R × C, cao độ bậu,
    /// mã, loại, số lượng, vật liệu. Mỗi mã một ô, xếp theo hàng; tỷ lệ 1:50, không vừa thì 1:100. Cửa trời không vẽ (xem mặt bằng mái).</summary>
    public sealed class ChiTietCua
    {
        public const string TenBanVe = "CHI TIẾT CỬA (MẶT ĐỨNG)";
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;
        private readonly string _toThongKe;

        public ChiTietCua(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null, ThuVienCua? tv = null, string toThongKe = "")
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang { KhungNhin = true }; _toThongKe = toThongKe;
        }

        private List<NhomCua> DanhSach => _m.KienTruc.ThongKeCua.Where(n => n.Loai != LoaiCua.CuaTroi).ToList();

        private const double LeTrai = 14, LeDuoi = 27, LeTren = 9, Ho = 8;
        private double CoMa => _c.HeSoGiay == 1 ? 3.5 : _c.CoChu.MaCua;
        private double CoNhan => _c.Co(2.2);

        /// <summary>Bậu cao hơn mức này (louver sát mái) vẽ rút ngắn có dấu ngắt, số kích thước vẫn ghi đúng.</summary>
        private const double BauVeToiDa = 2000, BauRutNgan = 1200;
        private static double BauVe(NhomCua n) => n.CaoDoBau > BauVeToiDa ? BauRutNgan : Math.Max(0, n.CaoDoBau);

        private (double W, double H) KichThuocO(NhomCua n, double s)
        {
            double w = n.Rong / s, h = (n.Cao + BauVe(n)) / s;
            double wNhan = Nhan(n).Max(d => DoDacChu.ChieuRong(d, CoNhan));
            return (Math.Max(LeTrai + w + 4, wNhan + 2), LeTren + h + LeDuoi);
        }

        private static string[] Nhan(NhomCua n) => new[]
        {
            $"{BangThongKeCua.TenLoai(n)} {n.Rong:0} × {n.Cao:0}",
            $"SL: {n.SoLuong}" + (Math.Abs(n.CaoDoBau) > 0.5 ? " – bậu " + (n.CaoDoBau / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture) : ""),
            n.VatLieu,
        }.Where(d => d.Length > 0).ToArray();

        /// <summary>Xếp các ô theo hàng trong bề rộng tối đa; trả về vị trí góc dưới trái từng ô (mm giấy) và kích thước tổng.</summary>
        private (List<(NhomCua N, double X, double Y)> O, double W, double H) XepO(double s, double rongToiDa)
        {
            var ds = DanhSach;
            var hang = new List<List<(NhomCua N, double W, double H)>>();
            var cur = new List<(NhomCua, double, double)>(); double wCur = 0;
            foreach (var n in ds)
            {
                var (w, h) = KichThuocO(n, s);
                if (cur.Count > 0 && wCur + Ho + w > rongToiDa) { hang.Add(cur); cur = new(); wCur = 0; }
                wCur += (cur.Count > 0 ? Ho : 0) + w; cur.Add((n, w, h));
            }
            if (cur.Count > 0) hang.Add(cur);
            var kq = new List<(NhomCua, double, double)>();
            double tongH = hang.Sum(r => r.Max(o => o.H)) + Ho * Math.Max(0, hang.Count - 1);
            double y = tongH, wMax = 0;
            foreach (var r in hang)
            {
                double hMax = r.Max(o => o.H), x = 0;
                foreach (var (n, w, h) in r) { kq.Add((n, x, y - hMax)); x += w + Ho; }
                wMax = Math.Max(wMax, x - Ho);
                y -= hMax + Ho;
            }
            return (kq, wMax, tongH);
        }

        public ToBanVe? Tao()
        {
            if (DanhSach.Count == 0) return null;
            double rongToiDa = _tc.RongKhungNhinToiDa ?? 760;
            var vua = _tc.VuaKhungNhin ?? ((_, _) => true);
            int s = _c.Quy(100);
            foreach (var t in new[] { _c.Quy(50), _c.Quy(100) })
            {
                var (_, w0, h0) = XepO(t, rongToiDa);
                if (vua(w0, h0 + 20)) { s = t; break; }
            }
            var (o, W, H) = XepO(s, rongToiDa);
            double day = 20; // dải tên hình phía dưới
            var to = new ToBanVe { Ten = TenBanVe, KhoGiay = _tc.KhoGiay, TyLe = s, RongGiay = W, CaoGiay = H + day, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(0, 0) };
            var g = new ToGiay(to, _c);
            foreach (var (n, x, y) in o) VeO(to, g, n, x, y + day, s);
            // Tên hình
            double co = _c.CoChu.TenBanVe, xm = W / 2, yt = day - 2;
            g.TenHinh(TenBanVe, "TỶ LỆ 1:" + to.TyLeIn + (_toThongKe != "" ? $" – SỐ LƯỢNG XEM THỐNG KÊ CỬA TỜ {_toThongKe}" : ""), xm, yt, co, _c.CoChu.TyLe, MatBangCoSo.NhomTieuDeHinh);
            to.ViTriTieuDe = new Diem(xm, yt);
            to.DuongCat.AddRange(o.Select(v => v.X - Ho / 2).Where(x => x > 0));
            PhamViNoiDung.ThuGon(to, to.DuongCat.ToList());
            return to;
        }

        /// <summary>Hình riêng 1:10: tam giác đỏ dán mặt ngoài kính và biển chữ dán mặt trong của lối vào từ trên cao (QCVN 06:2022/BXD, 6.3.3). Không có lối vào thì null.</summary>
        public ToBanVe? TaoBienLoiVao()
        {
            if (!_m.KienTruc.Cua.Any(c => c.LaLoiVaoTrenCao)) return null;
            const string ten = "BIỂN LỐI VÀO TỪ TRÊN CAO"; const double rongBien = 470, caoBien = 170, day = 38;
            int s = _c.Quy(10); double canh = HinhDungCoSo.CanhTamGiac / s, w = rongBien / s, h = caoBien / s, wNhan = DoDacChu.ChieuRong(DongTamGiac, CoNhan), khe = 22, W = Math.Max(canh, wNhan) + khe + w + 4;
            var to = new ToBanVe { Ten = ten, KhoGiay = _tc.KhoGiay, TyLe = s, RongGiay = W, CaoGiay = day + canh + 4, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(0, 0) };
            var g = new ToGiay(to, _c); Diem M(double px, double py) => to.TuGiay(px, py);
            double ch = _c.CoChu.KichThuoc, lech = _c.KichThuoc.KhoangCachChu + ch / 2, yKt = day - 6;
            void Ngang(double xa, double xb) => to.Them(new KichThuocThang { Lop = "KT-KICHTHUOC", Goc = 0, KieuKichThuoc = _c.KichThuoc.Ten, Diem1 = M(xa, day), Diem2 = M(xb, day), DiemDuongKichThuoc = M((xa + xb) / 2, yKt), ViTriChu = M((xa + xb) / 2, yKt + lech) });
            void Nhan(double xm, params string[] dong) { for (int i = 0; i < dong.Length; i++) g.Chu(dong[i], xm, yKt - 3 - i * 1.9 * CoNhan, CoNhan, CanLe.GiuaTren, i == 0 ? "NX_TIEUDE" : "NX_CHU", VaiTroChu.Thuong, "KT-CHU"); }
            // Tam giác đều cạnh 300 (quy chuẩn: từ 150).
            double xt = Math.Max(canh, wNhan) / 2; var tg = new[] { M(xt - canh / 2, day), M(xt + canh / 2, day), M(xt, day + canh * 0.8660254) };
            to.Them(new ToMau(HinhDungCoSo.LopLoiVao, tg, MauToMau.Dac)); to.Them(new DaTuyen(HinhDungCoSo.LopLoiVao, tg, true));
            Ngang(xt - canh / 2, xt + canh / 2); Nhan(xt, "MẶT NGOÀI KÍNH", DongTamGiac);
            // Biển 470 × 170, cùng cỡ chữ với mô hình 3D.
            double xb = W - w - 2;
            g.HinhChuNhat("KT-MD-CUA", xb, day, w, h);
            for (int i = 0; i < HinhDungCoSo.ChuLoiVao.Length; i++)
            {
                string d = HinhDungCoSo.ChuLoiVao[i];
                g.Chu(d, xb + w / 2, day + h / 2 + (i == 0 ? 35.0 : -35) / s, Math.Min(42.0 / s, 42.0 / s * (w - 40.0 / s) / DoDacChu.ChieuRong(d, 42.0 / s, true)), CanLe.Giua, "NX_TIEUDE", VaiTroChu.Thuong, HinhDungCoSo.LopLoiVao);
            }
            Ngang(xb, xb + w); Nhan(xb + w / 2, "MẶT TRONG KÍNH", "Nền trắng, chữ đỏ cao tối thiểu 25 mm");
            to.Them(new KichThuocThang { Lop = "KT-KICHTHUOC", Goc = 90, KieuKichThuoc = _c.KichThuoc.Ten, Diem1 = M(xb, day), Diem2 = M(xb, day + h), DiemDuongKichThuoc = M(xb - 6, day + h / 2), ViTriChu = M(xb - 6 - lech, day + h / 2) });
            g.TenHinh(ten, "TỶ LỆ 1:" + to.TyLeIn, W / 2, 8, _c.CoChu.TenBanVe, _c.CoChu.TyLe, MatBangCoSo.NhomTieuDeHinh);
            to.ViTriTieuDe = new Diem(W / 2, 8);
            PhamViNoiDung.ThuGon(to, to.DuongCat.ToList());
            return to;
        }
        private const string DongTamGiac = "Tam giác đều màu đỏ";

        private void VeO(ToBanVe to, ToGiay g, NhomCua n, double x, double y, double s)
        {
            var (wO, hO) = KichThuocO(n, s);
            double w = n.Rong / s, h = n.Cao / s, bau = BauVe(n) / s;
            double x0 = x + LeTrai + Math.Max(0, (wO - LeTrai - 4 - w) / 2), ySan = y + LeDuoi, y0 = ySan + bau;
            // Nền / sàn và tường hai bên (nét mảnh)
            g.Duong("KT-MD-NET", x0 - 4, ySan, x0 + w + 4, ySan);
            g.HinhChuNhat("KT-MD-CUA", x0, y0, w, h);
            const string L = "KT-MD-CUA-CT";
            double e = Math.Min(60 / s, w / 10);
            switch (n.Loai)
            {
                case LoaiCua.CuaCuon:
                {
                    double hop = Math.Min(400 / s, h * 0.15);
                    g.HinhChuNhat(L, x0 - 1, y0 + h - hop, w + 2, hop);
                    for (double z = y0 + Math.Max(150 / s, 0.8); z < y0 + h - hop - 0.3; z += Math.Max(150 / s, 0.8)) g.Duong(L, x0, z, x0 + w, z);
                    break;
                }
                case LoaiCua.Louver:
                case LoaiCua.CuaSo:
                    // Cùng nét với mặt đứng, mặt cắt (theo mẫu).
                    HinhDungCoSo.NetCuaDung(new Hop(0, 0, n.Rong, n.Cao), n.Loai, n.HaiCanh, to.TyLeIn,
                        (lop, a, b) => g.Duong(lop, x0 + a.X / s, y0 + a.Y / s, x0 + b.X / s, y0 + b.Y / s),
                        (lop, d, kin) => to.Them(new DaTuyen(lop, d.Select(p => to.TuGiay(x0 + p.X / s, y0 + p.Y / s)), kin)), HinhDungCoSo.LaVachKinh(n.VatLieu),
                        loiVao: LoiVaoTrenCao.LaVatLieu(n.VatLieu), ToDo: d => to.Them(new ToMau(HinhDungCoSo.LopLoiVao, d.Select(p => to.TuGiay(x0 + p.X / s, y0 + p.Y / s)), MauToMau.Dac)), soO: (int?)n.SoO ?? 0);
                    break;
                case LoaiCua.CuaTruot:
                {
                    g.HinhChuNhat(L, x0 + e, y0, w / 2 + e, h - e);
                    g.HinhChuNhat(L, x0 + w / 2 - e, y0, w / 2, h - e);
                    double ym = y0 + h / 2, d = Math.Min(w / 6, 8);
                    g.Duong(L, x0 + w / 2 - d, ym, x0 + w / 2 + d, ym);
                    g.Duong(L, x0 + w / 2 + d, ym, x0 + w / 2 + d - 1.2, ym + 0.8); g.Duong(L, x0 + w / 2 + d, ym, x0 + w / 2 + d - 1.2, ym - 0.8);
                    break;
                }
                default: // cửa đi 1/2 cánh, thoát hiểm
                {
                    bool hai = n.HaiCanh;
                    g.HinhChuNhat(L, x0 + e, y0, w - 2 * e, h - e);
                    int k = hai ? 2 : 1;
                    for (int i = 0; i < k; i++)
                    {
                        double a = x0 + e + (w - 2 * e) * i / k, b = x0 + e + (w - 2 * e) * (i + 1) / k;
                        if (i > 0) g.Duong(L, a, y0, a, y0 + h - e);
                        // Bản lề phía ngoài: tam giác mở chỉ về phía bản lề.
                        double xb = (hai ? (i == 0 ? a : b) : a);
                        double xk = xb == a ? b : a;
                        g.Duong("KT-CUA-KHUAT", xk, y0, xb, y0 + (h - e) / 2); g.Duong("KT-CUA-KHUAT", xb, y0 + (h - e) / 2, xk, y0 + h - e);
                    }
                    if (n.Loai == LoaiCua.CuaThoatHiem) g.Duong(L, x0 + e + 1, y0 + 1000 / s, x0 + w - e - 1, y0 + 1000 / s);
                    break;
                }
            }

            // Mã cửa phía trên
            g.Chu(n.Ma, x0 + w / 2, y0 + h + 2.5, CoMa, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.Thuong, MatBangKienTruc.LopMaCua);
            // Kích thước: ngang dưới, đứng bên trái (bậu + cửa)
            double ch = _c.CoChu.KichThuoc, lech = _c.KichThuoc.KhoangCachChu + ch / 2;
            Diem M(double px, double py) => to.TuGiay(px, py);
            double yd = ySan - 6;
            to.Them(new KichThuocThang
            {
                Lop = "KT-KICHTHUOC", Goc = 0, KieuKichThuoc = _c.KichThuoc.Ten, Diem1 = M(x0, ySan - 1), Diem2 = M(x0 + w, ySan - 1),
                DiemDuongKichThuoc = M(x0 + w / 2, yd), ViTriChu = M(x0 + w / 2, yd + lech),
            });
            double xd = x0 - 7;
            var moc = new List<double> { ySan };
            if (bau > 0.01) moc.Add(y0);
            moc.Add(y0 + h);
            for (int i = 0; i + 1 < moc.Count; i++)
            {
                double a = moc[i], b = moc[i + 1];
                var k = new KichThuocThang
                {
                    Lop = "KT-KICHTHUOC", Goc = 90, KieuKichThuoc = _c.KichThuoc.Ten, Diem1 = M(x0 - 1, a), Diem2 = M(x0 - 1, b),
                    DiemDuongKichThuoc = M(xd, (a + b) / 2), ViTriChu = M(xd - lech, (a + b) / 2),
                };
                if (i == 0 && bau > 0.01 && n.CaoDoBau > BauVeToiDa)
                {
                    k.NoiDungChu = n.CaoDoBau.ToString("0", CultureInfo.InvariantCulture);
                    double yn = a + (b - a) * 0.2; // dấu ngắt trên đường kích thước
                    foreach (var d in new[] { -0.5, 0.5 }) g.Duong("KT-KICHTHUOC", xd - 1.3, yn + d - 0.6, xd + 1.3, yn + d + 0.6);
                }
                // Đoạn ngắn (bậu thấp): đưa chữ ra ngoài phía dưới.
                if ((b - a) < DoDacChu.ChieuRong(k.ChuHienThi, ch) + 1) k.ViTriChu = M(xd - lech, a - DoDacChu.ChieuRong(k.ChuHienThi, ch) / 2 - 1);
                to.Them(k);
            }
            // Nhãn dưới ô
            var nhan = Nhan(n);
            for (int i = 0; i < nhan.Length; i++)
                g.Chu(nhan[i], x + wO / 2, yd - 6 - 0.3 * (CoNhan - 2.2) - i * (1.9 * CoNhan), CoNhan, CanLe.GiuaTren, i == 0 ? "NX_TIEUDE" : "NX_CHU", VaiTroChu.Thuong, "KT-CHU");
        }
    }
}
