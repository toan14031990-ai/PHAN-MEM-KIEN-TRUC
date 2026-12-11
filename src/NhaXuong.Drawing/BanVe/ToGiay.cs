using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Thông tin điền khung tên.</summary>
    public sealed class NoiDungKhungTen
    {
        public string ChuDauTu { get; set; } = "";
        public string CongTrinh { get; set; } = "";
        public string HangMuc { get; set; } = "";
        public string TenBanVe { get; set; } = "";
        public string KyHieu { get; set; } = "";
        public string Ngay { get; set; } = "";
        public string SoTo { get; set; } = "01/01";
        /// <summary>Ghi đè ô tỷ lệ (vd "—" cho tờ bảng). Bỏ trống = 1:mẫu số tỷ lệ của tờ.</summary>
        public string? TyLe { get; set; }
    }

    /// <summary>Một cột của bảng: bề rộng (mm giấy) và cách căn chữ.</summary>
    public sealed record CotBang(double Rong, bool CanGiua = false);

    /// <summary>Vẽ khung giấy, khung tên (bố cục theo TCVN 5571) và bảng trên tờ, theo toạ độ giấy (mm).</summary>
    public sealed class ToGiay
    {
        private readonly ToBanVe _to;
        private readonly ChuanBanVe _c;
        public ToGiay(ToBanVe to, ChuanBanVe chuan) { _to = to; _c = chuan; }

        private Diem P(double x, double y) => _to.TuGiay(x, y);

        public void Duong(string lop, double x1, double y1, double x2, double y2) => _to.Them(new DuongThang(lop, P(x1, y1), P(x2, y2)));

        public void HinhChuNhat(string lop, double x, double y, double w, double h) =>
            _to.Them(new DaTuyen(lop, new[] { P(x, y), P(x + w, y), P(x + w, y + h), P(x, y + h) }, true));

        public Chu Chu(string noiDung, double x, double y, double cao, CanLe canLe = CanLe.TraiDuoi, string kieu = "NX_CHU",
            VaiTroChu vaiTro = VaiTroChu.Thuong, string lop = "KT-CHU", double goc = 0)
        {
            var c = new Chu { Lop = lop, NoiDung = noiDung, ViTri = P(x, y), ChieuCao = _to.Giay(cao), CanLe = canLe, KieuChu = kieu, VaiTro = vaiTro, Goc = goc };
            _to.Them(c);
            return c;
        }

        /// <summary>Khung bản vẽ: đường mép giấy nét mảnh và khung trong cách mép theo cấu hình lề.</summary>
        public void VeKhung()
        {
            HinhChuNhat("KT-KHUNGTEN", 0, 0, _to.RongGiay, _to.CaoGiay);
            var l = _c.Le;
            HinhChuNhat("KT-KHUNG", l.Trai, l.Duoi, _to.RongGiay - l.Trai - l.Phai, _to.CaoGiay - l.Duoi - l.Tren);
        }

        /// <summary>Khung tên đặt ở góc dưới phải. Bố cục: đơn vị thiết kế – chủ đầu tư – công trình – hạng mục – người ký – tên bản vẽ – tỷ lệ/ngày/ký hiệu/số tờ.</summary>
        public void VeKhungTen(NoiDungKhungTen nd)
        {
            var kt = _c.KhungTen;
            double w = kt.Rong, h = kt.Cao;
            double x0 = _to.RongGiay - _c.Le.Phai - w, y0 = _c.Le.Duoi;
            double ch = _c.CoChu.KhungTen, chL = _c.CoChu.KhungTenLon;
            const string L = "KT-KHUNGTEN";
            HinhChuNhat("KT-KHUNG", x0, y0, w, h);

            // Hàng trên: đơn vị thiết kế
            double yA = y0 + h - 14;
            Duong(L, x0, yA, x0 + w, yA);
            Chu(kt.CongTy.Ten, x0 + w / 2, yA + 8.5, 3.0, CanLe.Giua, "NX_TIEUDE", VaiTroChu.KhungTen);
            Chu(Ghep(kt.CongTy.DiaChi, kt.CongTy.ChungChi), x0 + w / 2, yA + 3.5, 2.0, CanLe.Giua, vaiTro: VaiTroChu.KhungTen);

            // Ba hàng thông tin
            double[] nhanRong = { 28 };
            string[] nhan = { "CHỦ ĐẦU TƯ:", "CÔNG TRÌNH:", "HẠNG MỤC:" };
            string[] giaTri = { nd.ChuDauTu, nd.CongTrinh, nd.HangMuc };
            double y = yA;
            for (int i = 0; i < 3; i++)
            {
                double yb = y - 7;
                Duong(L, x0, yb, x0 + w, yb);
                Chu(nhan[i], x0 + 2, yb + 2.4, ch, vaiTro: VaiTroChu.KhungTen);
                Chu(CatChu(giaTri[i], w - nhanRong[0] - 3, 2.5), x0 + nhanRong[0], yb + 2.2, 2.5, kieu: "NX_TIEUDE", vaiTro: VaiTroChu.KhungTen);
                y = yb;
            }

            // Phần dưới: trái là người ký, phải là tên bản vẽ + tỷ lệ
            double yDuoi = y0, hDuoi = y - y0; // 25 mm
            double wTrai = 95;
            Duong(L, x0 + wTrai, y0, x0 + wTrai, y);
            string[] vaiTro = { "CHỦ NHIỆM", "CHỦ TRÌ", "THIẾT KẾ", "KIỂM TRA" };
            string[] ten = { kt.NguoiKy.ChuNhiem, kt.NguoiKy.ChuTri, kt.NguoiKy.ThietKe, kt.NguoiKy.KiemTra };
            double hHang = hDuoi / 4;
            Duong(L, x0 + 24, y0, x0 + 24, y);
            Duong(L, x0 + 66, y0, x0 + 66, y);
            for (int i = 0; i < 4; i++)
            {
                double yh = y - (i + 1) * hHang;
                if (i < 3) Duong(L, x0, yh, x0 + wTrai, yh);
                Chu(vaiTro[i], x0 + 2, yh + hHang / 2, ch, CanLe.TraiGiua, vaiTro: VaiTroChu.KhungTen);
                Chu(ten[i], x0 + 26, yh + hHang / 2, ch, CanLe.TraiGiua, vaiTro: VaiTroChu.KhungTen);
            }

            double xP = x0 + wTrai, wP = w - wTrai;
            double yTyLe = y0 + 10;
            Duong(L, xP, yTyLe, x0 + w, yTyLe);
            Chu("TÊN BẢN VẼ:", xP + 2, y - 3.5, 2.0, vaiTro: VaiTroChu.KhungTen);
            var dong = NgatDong(nd.TenBanVe, wP - 6, chL * 0.8);
            double hTen = y - 4.5 - yTyLe;
            for (int i = 0; i < dong.Count; i++)
                Chu(dong[i], xP + wP / 2, yTyLe + hTen / 2 + (dong.Count - 1) * 2.6 - i * 5.2 - 0.5, chL * 0.8, CanLe.Giua, "NX_TIEUDE", VaiTroChu.KhungTen);

            double[] o = { 22, 22, 26, 20 };
            string[] tieuDe = { "TỶ LỆ", "NGÀY", "KÝ HIỆU", "SỐ TỜ" };
            string[] gt = { nd.TyLe ?? "1:" + _to.TyLe, nd.Ngay, nd.KyHieu, nd.SoTo };
            double x = xP;
            for (int i = 0; i < o.Length; i++)
            {
                if (i > 0) Duong(L, x, y0, x, yTyLe);
                Chu(tieuDe[i], x + o[i] / 2, y0 + 6.8, 1.8, CanLe.Giua, vaiTro: VaiTroChu.KhungTen);
                Chu(gt[i], x + o[i] / 2, y0 + 2.8, 2.5, CanLe.Giua, "NX_TIEUDE", VaiTroChu.KhungTen);
                x += o[i];
            }
        }

        /// <summary>Vẽ bảng có tiêu đề phía trên. (x, yTren) là góc trên trái phần lưới. Trả về chiều cao đã dùng tính cả tiêu đề.</summary>
        public double VeBang(string tieuDe, double x, double yTren, IReadOnlyList<CotBang> cot, IReadOnlyList<string[]> hang,
            bool coHangTieuDe, double hHang = 7, Action<int, int, double, double, double, double>? veO = null)
        {
            const string L = "KT-BANG";
            double cb = _c.CoChu.Bang;
            double w = cot.Sum(c => c.Rong);
            Chu(tieuDe, x + w / 2, yTren + 2.2, _c.CoChu.TieuDeBang, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.Bang);

            // Tính số dòng chữ của từng hàng để giãn chiều cao.
            var dongMoiO = hang.Select(h => h.Select((s, i) => NgatDong(s ?? "", cot[i].Rong - 3, cb)).ToList()).ToList();
            var cao = dongMoiO.Select(r => Math.Max(hHang, r.Max(d => d.Count) * cb * 1.6 + 2.5)).ToList();
            double tong = cao.Sum();
            HinhChuNhat(L, x, yTren - tong, w, tong);
            double xc = x;
            for (int i = 0; i < cot.Count - 1; i++) { xc += cot[i].Rong; Duong(L, xc, yTren, xc, yTren - tong); }
            double y = yTren;
            for (int r = 0; r < hang.Count; r++)
            {
                double yb = y - cao[r];
                if (r < hang.Count - 1) Duong(L, x, yb, x + w, yb);
                double xo = x;
                for (int c = 0; c < cot.Count; c++)
                {
                    var dong = dongMoiO[r][c];
                    bool tieuDeHang = coHangTieuDe && r == 0;
                    double tamY = yb + cao[r] / 2;
                    for (int k = 0; k < dong.Count; k++)
                    {
                        double yy = tamY + ((dong.Count - 1) / 2.0 - k) * cb * 1.6;
                        if (cot[c].CanGiua || tieuDeHang)
                            Chu(dong[k], xo + cot[c].Rong / 2, yy, cb, CanLe.Giua, tieuDeHang ? "NX_TIEUDE" : "NX_CHU", VaiTroChu.Bang, L);
                        else
                            Chu(dong[k], xo + 1.5, yy, cb, CanLe.TraiGiua, "NX_CHU", VaiTroChu.Bang, L);
                    }
                    veO?.Invoke(r, c, xo, yb, cot[c].Rong, cao[r]);
                    xo += cot[c].Rong;
                }
                y = yb;
            }
            return tong + 6;
        }

        /// <summary>Ước lượng chiều cao bảng (để chọn bố cục trước khi vẽ).</summary>
        public double DoCaoBang(IReadOnlyList<CotBang> cot, IReadOnlyList<string[]> hang, double hHang = 7)
        {
            double cb = _c.CoChu.Bang;
            return hang.Sum(h => Math.Max(hHang, h.Select((s, i) => NgatDong(s ?? "", cot[i].Rong - 3, cb).Count).Max() * cb * 1.6 + 2.5)) + 6;
        }

        public static List<string> NgatDong(string s, double rongToiDa, double cao)
        {
            var kq = new List<string>();
            foreach (var doan in s.Split('\n'))
            {
                var tu = doan.Split(' ');
                string dong = "";
                foreach (var t in tu)
                {
                    var thu = dong.Length == 0 ? t : dong + " " + t;
                    if (DoDacChu.ChieuRong(thu, cao) > rongToiDa && dong.Length > 0) { kq.Add(dong); dong = t; }
                    else dong = thu;
                }
                kq.Add(dong);
            }
            return kq;
        }

        private static string CatChu(string s, double rong, double cao)
        {
            if (DoDacChu.ChieuRong(s, cao) <= rong) return s;
            while (s.Length > 3 && DoDacChu.ChieuRong(s + "…", cao) > rong) s = s.Substring(0, s.Length - 1);
            return s + "…";
        }

        private static string Ghep(params string[] s) => string.Join(" – ", s.Where(x => !string.IsNullOrWhiteSpace(x)));
    }
}
