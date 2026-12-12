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
        public string GiaiDoan { get; set; } = "";
        public string TenBanVe { get; set; } = "";
        public string KyHieu { get; set; } = "";
        public string Ngay { get; set; } = "";
        public string SoTo { get; set; } = "01/01";
        /// <summary>Ghi đè ô tỷ lệ (vd "—" cho tờ bảng). Bỏ trống = 1:mẫu số tỷ lệ của tờ.</summary>
        public string? TyLe { get; set; }
        /// <summary>Người ký lấy từ mô hình; ô nào trống thì dùng chuẩn trình bày.</summary>
        public Core.MoHinh.NguoiKyHoSo? NguoiKy { get; set; }

        /// <summary>Điền phần lấy từ thông tin dự án trong mô hình.</summary>
        public static NoiDungKhungTen TuMoHinh(Core.MoHinh.ThongTinCongTrinh tt, string giaiDoanMacDinh = "") => new()
        {
            ChuDauTu = tt.ChuDauTu,
            CongTrinh = (tt.Ten + (string.IsNullOrWhiteSpace(tt.DiaDiem.Ten) ? "" : " – " + tt.DiaDiem.Ten)).ToUpperInvariant(),
            HangMuc = tt.HangMuc.ToUpperInvariant(),
            GiaiDoan = (string.IsNullOrWhiteSpace(tt.GiaiDoan) ? giaiDoanMacDinh : tt.GiaiDoan).ToUpperInvariant(),
            NguoiKy = tt.NguoiKy,
        };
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
            int n0 = _to.ThucThe.Count;
            HinhChuNhat("KT-KHUNGTEN", 0, 0, _to.RongGiay, _to.CaoGiay);
            var l = _c.Le;
            HinhChuNhat("KT-KHUNG", l.Trai, l.Duoi, _to.RongGiay - l.Trai - l.Phai, _to.CaoGiay - l.Duoi - l.Tren);
            DanhDauKhungTen(n0);
        }

        private void DanhDauKhungTen(int tu)
        {
            for (int i = tu; i < _to.ThucThe.Count; i++) _to.ThucThe[i].ThuocKhungTen = true;
        }

        /// <summary>Mẫu khung tên mặc định 185 × 60 mm, bố cục theo TCVN 5571: đơn vị thiết kế – chủ đầu tư – công trình – hạng mục, giai đoạn –
        /// người ký (chủ nhiệm, chủ trì, thiết kế, vẽ, kiểm tra) – tên bản vẽ – tỷ lệ / ngày / ký hiệu / số tờ.</summary>
        public static List<OKhungTen> MauMacDinh()
        {
            var ds = new List<OKhungTen>
            {
                new() { X = 0, Y = 46, Rong = 185, Cao = 14, Kieu = "CongTy", Truong = "CongTy", CoChu = 3.0 },
                new() { X = 0, Y = 39, Rong = 185, Cao = 7, Nhan = "CHỦ ĐẦU TƯ:", Truong = "ChuDauTu" },
                new() { X = 0, Y = 32, Rong = 185, Cao = 7, Nhan = "CÔNG TRÌNH:", Truong = "CongTrinh" },
                new() { X = 0, Y = 25, Rong = 120, Cao = 7, Nhan = "HẠNG MỤC:", Truong = "HangMuc" },
                new() { X = 120, Y = 25, Rong = 65, Cao = 7, Nhan = "GIAI ĐOẠN:", Truong = "GiaiDoan", RongNhan = 21, CoChu = 2.2 },
                new() { X = 95, Y = 10, Rong = 90, Cao = 15, Kieu = "Giua", Nhan = "TÊN BẢN VẼ:", Truong = "TenBanVe", CoChu = 3.2 },
                new() { X = 95, Y = 0, Rong = 22, Cao = 10, Kieu = "NhanTren", Nhan = "TỶ LỆ", Truong = "TyLe" },
                new() { X = 117, Y = 0, Rong = 22, Cao = 10, Kieu = "NhanTren", Nhan = "NGÀY", Truong = "Ngay" },
                new() { X = 139, Y = 0, Rong = 26, Cao = 10, Kieu = "NhanTren", Nhan = "KÝ HIỆU", Truong = "KyHieu" },
                new() { X = 165, Y = 0, Rong = 20, Cao = 10, Kieu = "NhanTren", Nhan = "SỐ TỜ", Truong = "SoTo" },
            };
            string[] vai = { "CHỦ NHIỆM", "CHỦ TRÌ", "THIẾT KẾ", "VẼ", "KIỂM TRA" };
            string[] truong = { "ChuNhiem", "ChuTri", "ThietKe", "Ve", "KiemTra" };
            for (int i = 0; i < vai.Length; i++)
            {
                double y = 25 - (i + 1) * 5;
                ds.Add(new() { X = 0, Y = y, Rong = 24, Cao = 5, Nhan = vai[i], RongNhan = 2, CoChu = 2.0 });
                ds.Add(new() { X = 24, Y = y, Rong = 42, Cao = 5, Truong = truong[i], RongNhan = 2, CoChu = 2.0, Dam = false });
                ds.Add(new() { X = 66, Y = y, Rong = 29, Cao = 5, Kieu = "Ky" });
            }
            return ds;
        }

        /// <summary>Giá trị một trường của khung tên.</summary>
        public string GiaTriTruong(string truong, NoiDungKhungTen nd)
        {
            var k = _c.KhungTen;
            string Ky(string tuMoHinh, string chuan) => string.IsNullOrWhiteSpace(tuMoHinh) ? chuan : tuMoHinh;
            var nk = nd.NguoiKy;
            return truong switch
            {
                "CongTy" => k.CongTy.Ten,
                "ChuDauTu" => nd.ChuDauTu,
                "CongTrinh" => nd.CongTrinh,
                "HangMuc" => nd.HangMuc,
                "GiaiDoan" => nd.GiaiDoan,
                "TenBanVe" => nd.TenBanVe,
                "TyLe" => nd.TyLe ?? "1:" + _to.TyLe,
                "Ngay" => nd.Ngay,
                "KyHieu" => nd.KyHieu,
                "SoTo" => nd.SoTo,
                "ChuNhiem" => Ky(nk?.ChuNhiem ?? "", k.NguoiKy.ChuNhiem),
                "ChuTri" => Ky(nk?.ChuTri ?? "", k.NguoiKy.ChuTri),
                "ThietKe" => Ky(nk?.ThietKe ?? "", k.NguoiKy.ThietKe),
                "Ve" => Ky(nk?.Ve ?? "", k.NguoiKy.Ve),
                "KiemTra" => Ky(nk?.KiemTra ?? "", k.NguoiKy.KiemTra),
                _ => "",
            };
        }

        /// <summary>Khung tên đặt ở góc dưới phải, vẽ theo mẫu công ty (<see cref="KhungTenChuan.Mau"/>) hoặc mẫu mặc định theo TCVN 5571.</summary>
        public void VeKhungTen(NoiDungKhungTen nd)
        {
            int n0 = _to.ThucThe.Count;
            var kt = _c.KhungTen;
            double w = kt.Rong, h = kt.Cao;
            double x0 = _to.RongGiay - _c.Le.Phai - w, y0 = _c.Le.Duoi;
            const string L = "KT-KHUNGTEN";
            HinhChuNhat("KT-KHUNG", x0, y0, w, h);
            double chNhan = _c.CoChu.KhungTen, chMin = Math.Max(1.8, kt.CoChuNhoNhat);
            foreach (var o in kt.Mau.Count > 0 ? kt.Mau : MauMacDinh())
            {
                double x = x0 + o.X, y = y0 + o.Y;
                if (!o.KhongKe) HinhChuNhat(L, x, y, o.Rong, o.Cao);
                string gt = string.IsNullOrEmpty(o.Truong) ? "" : GiaTriTruong(o.Truong, nd);
                string kieuGt = o.Dam ? "NX_TIEUDE" : "NX_CHU";
                switch (o.Kieu)
                {
                    case "CongTy":
                        Chu(CatChu(gt, o.Rong - 4, o.CoChu, true), x + o.Rong / 2, y + o.Cao * 0.6, o.CoChu, CanLe.Giua, "NX_TIEUDE", VaiTroChu.KhungTen);
                        Chu(CatChu(Ghep(kt.CongTy.DiaChi, kt.CongTy.ChungChi), o.Rong - 4, 2.0), x + o.Rong / 2, y + o.Cao * 0.25, 2.0, CanLe.Giua, vaiTro: VaiTroChu.KhungTen);
                        break;
                    case "NhanTren":
                    {
                        double chN = Math.Min(chMin, o.Cao * 0.2);
                        Chu(o.Nhan, x + o.Rong / 2, y + o.Cao - 1.2 - chN, chN, CanLe.GiuaDuoi, vaiTro: VaiTroChu.KhungTen);
                        double ch = VuaRong(gt, o.Rong - 2, o.CoChu, chMin, o.Dam);
                        Chu(CatChu(gt, o.Rong - 2, ch, o.Dam), x + o.Rong / 2, y + (o.Cao - chN - 1.2) / 2, ch, CanLe.Giua, kieuGt, VaiTroChu.KhungTen);
                        break;
                    }
                    case "Giua":
                    {
                        double tren = y + o.Cao;
                        if (!string.IsNullOrEmpty(o.Nhan)) { Chu(o.Nhan, x + 2, tren - 1.2 - chMin, chMin, vaiTro: VaiTroChu.KhungTen); tren -= chMin + 1.6; }
                        double hCon = tren - y - 1, ch = o.CoChu;
                        List<string> dong;
                        while (true)
                        {
                            dong = NgatDong(gt, o.Rong - 4, ch, o.Dam);
                            if (dong.Count * ch * 1.55 <= hCon || ch <= chMin) break;
                            ch = Math.Max(chMin, ch - 0.2);
                        }
                        double buoc = ch * 1.55, tam = y + 0.5 + hCon / 2;
                        for (int i = 0; i < dong.Count; i++)
                            Chu(CatChu(dong[i], o.Rong - 2, ch, o.Dam), x + o.Rong / 2, tam + ((dong.Count - 1) / 2.0 - i) * buoc, ch, CanLe.Giua, kieuGt, VaiTroChu.KhungTen);
                        break;
                    }
                    case "Ky":
                        break;
                    default: // NhanTrai
                    {
                        double tamY = y + o.Cao / 2;
                        if (!string.IsNullOrEmpty(o.Nhan)) Chu(o.Nhan, x + 2, tamY, Math.Min(chNhan, o.CoChu), CanLe.TraiGiua, vaiTro: VaiTroChu.KhungTen);
                        if (gt.Length > 0)
                        {
                            double rong = o.Rong - o.RongNhan - 1.5;
                            double ch = VuaRong(gt, rong, o.CoChu, chMin, o.Dam);
                            Chu(CatChu(gt, rong, ch, o.Dam), x + o.RongNhan, tamY, ch, CanLe.TraiGiua, kieuGt, VaiTroChu.KhungTen);
                        }
                        break;
                    }
                }
            }
            DanhDauKhungTen(n0);
        }

        /// <summary>Thu nhỏ cỡ chữ (không dưới <paramref name="nhoNhat"/>) cho vừa bề rộng.</summary>
        private static double VuaRong(string s, double rong, double co, double nhoNhat, bool dam)
        {
            double w = DoDacChu.ChieuRong(s, co, dam);
            return w <= rong ? co : Math.Max(nhoNhat, co * rong / w);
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

        public static List<string> NgatDong(string s, double rongToiDa, double cao) => NgatDong(s, rongToiDa, cao, false);

        public static List<string> NgatDong(string s, double rongToiDa, double cao, bool dam)
        {
            var kq = new List<string>();
            foreach (var doan in s.Split('\n'))
            {
                var tu = doan.Split(' ');
                string dong = "";
                foreach (var t in tu)
                {
                    var thu = dong.Length == 0 ? t : dong + " " + t;
                    if (DoDacChu.ChieuRong(thu, cao, dam) > rongToiDa && dong.Length > 0) { kq.Add(dong); dong = t; }
                    else dong = thu;
                }
                kq.Add(dong);
            }
            return kq;
        }

        public static string CatChu(string s, double rong, double cao, bool dam = false)
        {
            if (DoDacChu.ChieuRong(s, cao, dam) <= rong) return s;
            while (s.Length > 3 && DoDacChu.ChieuRong(s + "…", cao, dam) > rong) s = s.Substring(0, s.Length - 1);
            return s + "…";
        }

        private static string Ghep(params string[] s) => string.Join(" – ", s.Where(x => !string.IsNullOrWhiteSpace(x)));
    }
}
