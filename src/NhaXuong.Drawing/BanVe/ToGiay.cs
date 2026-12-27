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

        /// <summary>Nửa khoảng hở giữa hai dòng tên phòng / diện tích để dấu nặng dòng trên không chạm dòng dưới, mm giấy.</summary>
        public static double HoHaiDong(double coTren, double coDuoi) => Math.Max(0.6, 0.175 * coTren + 0.15 * coDuoi + 0.05);

        /// <summary>Chiều cao khối tên hình tính từ đỉnh thân chữ: tên, gạch chân (dưới dấu nặng), dòng tỷ lệ (dấu hỏi chữ Ỷ không chạm gạch), mm giấy.</summary>
        public static double CaoTenHinh(double co, double coTyLe) => co + HoGach(co) + CaoTenDich(co) + HoTyLe(coTyLe) + 1.35 * coTyLe;
        /// <summary>Chỗ cho dòng tên dịch, giữa gạch chân và dòng tỷ lệ.</summary>
        public static double CaoTenDich(double co) => Core.SongNgu.NgonNgu.DangDung is var n && n == Core.SongNgu.NgonNguDich.Khong ? 0 : 1.65 * co * ChuDich.TyLe(n);
        private static double HoGach(double co) => 0.35 * co + 0.4;
        private static double HoTyLe(double coTyLe) => 0.6 * coTyLe + 0.5;

        /// <summary>Tên hình đậm, gạch chân, dòng tỷ lệ bên dưới; (x, y) là giữa đỉnh thân chữ.</summary>
        public void TenHinh(string ten, string tyLe, double x, double y, double co, double coTyLe, string? nhom = null, string lop = "KT-CHU")
        {
            double w = DoDacChu.ChieuRong(ten, co, dam: true), yg = y - co - HoGach(co);
            var kem = KemMotDong(ten, 1.15 * w, co);
            Chu(kem[0], x, y - co, co, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe).Nhom = nhom;
            _to.Them(new DuongThang(lop, P(x - w / 2, yg), P(x + w / 2, yg)) { Nhom = nhom });
            if (kem.Count > 1)
            {
                double cd = CaoTenDich(co);
                Chu(kem[1], x, yg - 0.4 - 1.3 * co * DoanNgat.HeSo(kem[1]), co, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe).Nhom = nhom;
                yg -= cd;
            }
            else yg -= CaoTenDich(co);
            int n0 = _to.ThucThe.Count;
            ChuCapNgang(tyLe, x, yg - HoTyLe(coTyLe), Math.Max(w, 60), coTyLe, CanLe.GiuaTren, "NX_CHU", VaiTroChu.TieuDe);
            for (int i = n0; i < _to.ThucThe.Count; i++) _to.ThucThe[i].Nhom = nhom;
        }

        /// <summary>Chữ dịch nhỏ nhất, theo mm của tờ đang vẽ.</summary>
        private double CoDichNhoNhat => HoSo.DichBanVe.CoNhoNhat * (_c.KhoGon.TryGetValue(_to.KhoGiay, out var gon) ? Math.Min(gon.Chu, _c.KhungTen.CoChuNhoNhat) : _c.KhungTen.CoChuNhoNhat) / _c.HeSoGiay;

        /// <summary>Chữ một dòng và bản dịch một dòng thu cho vừa <paramref name="rong"/>; chỉ có dòng gốc khi không dịch được hoặc phải thu quá nhỏ.</summary>
        private List<string> KemMotDong(string s, double rong, double co)
        {
            var kq = new List<string> { s }; var n = Core.SongNgu.NgonNgu.DangDung;
            if (n == Core.SongNgu.NgonNguDich.Khong || Core.SongNgu.TuDienDich.MacDinh.Dich(s, n) is not { } d) return kq;
            double t = ChuDich.TyLe(n), w = DoDacChu.ChieuRong(d, co * t);
            if (w > rong) t *= rong / w;
            return t < 0.45 || t * co < CoDichNhoNhat ? kq : DoanNgat.Nho(s, kq, new List<string> { d }, t);
        }

        /// <summary>Song ngữ: chữ Việt và bản dịch nối bên phải trên cùng một dòng, cả cụm căn theo <paramref name="canLe"/>; bề rộng không đủ thì chỉ ghi chữ Việt (bước dịch sau tự tìm chỗ).</summary>
        private Chu ChuCapNgang(string s, double x, double y, double rong, double cao, CanLe canLe, string kieu, VaiTroChu vaiTro, string lop = "KT-CHU")
        {
            double wv = DoDacChu.ChieuRong(s, cao, kieu == "NX_TIEUDE"), ho = 0.8 * cao;
            var kem = rong - wv - ho > 0 ? KemMotDong(s, rong - wv - ho, cao) : new List<string> { s };
            if (kem.Count == 1) return Chu(s, x, y, cao, canLe, kieu, vaiTro, lop);
            bool giua = canLe is CanLe.Giua or CanLe.GiuaDuoi or CanLe.GiuaTren;
            var trai = canLe switch { CanLe.Giua => CanLe.TraiGiua, CanLe.GiuaDuoi => CanLe.TraiDuoi, CanLe.GiuaTren => CanLe.TraiTren, _ => canLe };
            double x0 = giua ? x - (wv + ho + DoDacChu.ChieuRong(kem[1], cao)) / 2 : x;
            Chu(kem[1], x0 + wv + ho, y, cao, trai, kieu, vaiTro, lop);
            return Chu(kem[0], x0, y, cao, trai, kieu, vaiTro, lop);
        }

        /// <summary>Song ngữ: chữ Việt và bản dịch ngay bên dưới, cả cụm căn giữa theo chiều cao ô <paramref name="caoO"/> quanh <paramref name="tamY"/>; ô thấp thì thu chữ, không đủ thì chỉ ghi chữ Việt.</summary>
        private void ChuCapDoc(string s, double x, double tamY, double rong, double caoO, double cao, double nhoNhat, CanLe canLe, string kieu, VaiTroChu vaiTro)
        {
            var kem = KemMotDong(s, rong, cao);
            if (kem.Count > 1)
            {
                double h = cao, t = DoanNgat.HeSo(kem[1]), con = caoO - 0.5;
                double Cao(double hv, double tl) => hv * (DoDacChu.Dinh(s) + DoDacChu.Chan(s) + 0.05 + 1.55 * tl);
                while (Cao(h, t) > con && h > nhoNhat) h = Math.Max(nhoNhat, h - 0.1);
                if (Cao(h, t) > con) t = (con / h - DoDacChu.Dinh(s) - DoDacChu.Chan(s) - 0.05) / 1.55;
                if (t >= 0.45 && t * h >= CoDichNhoNhat)
                {
                    kem = DoanNgat.Nho(s, new List<string> { s }, new List<string> { new string(kem[1].ToCharArray()) }, t);
                    double yv = tamY + Cao(h, t) / 2 - DoDacChu.Dinh(s) * h;
                    var chan = canLe == CanLe.Giua ? CanLe.GiuaDuoi : CanLe.TraiDuoi;
                    Chu(kem[0], x, yv, h, chan, kieu, vaiTro);
                    Chu(kem[1], x, yv - (DoDacChu.Chan(s) + 0.05 + 1.3 * t) * h, h, chan, kieu, vaiTro);
                    return;
                }
            }
            Chu(s, x, tamY, cao, canLe, kieu, vaiTro);
        }

        /// <summary>Chữ đứng một mình trên bìa: bản dịch căn theo và nằm dưới chữ Việt. Trả về chiều cao thêm vào phía dưới (0 khi không song ngữ).</summary>
        /// <param name="ho">Khoảng chừa thêm giữa hai dòng (đường gạch chân).</param>
        public double ChuKem(string s, double x, double y, double cao, CanLe canLe, string kieu, VaiTroChu vaiTro, double rong, double ho = 0)
        {
            var kem = KemMotDong(s, rong, cao);
            Chu(kem[0], x, y, cao, canLe, kieu, vaiTro);
            if (kem.Count == 1) return 0;
            double chan = canLe is CanLe.GiuaTren or CanLe.TraiTren ? y - cao : y, t = DoanNgat.HeSo(kem[1]);
            double yd = chan - ho - (DoDacChu.Chan(s) + 0.1 + 1.3 * t) * cao;
            Chu(kem[1], x, yd, cao, canLe is CanLe.GiuaTren or CanLe.GiuaDuoi ? CanLe.GiuaDuoi : CanLe.TraiDuoi, kieu, vaiTro);
            return chan - yd + 0.2 * cao * t;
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
        /// <param name="them">Phần cao thêm (mm) cho ô tên bản vẽ khi chữ tiêu đề lớn so với khung; các hàng người ký giãn đều theo.</param>
        /// <param name="hang">Chiều cao các hàng chủ đầu tư, công trình, hạng mục.</param>
        public static List<OKhungTen> MauMacDinh(double them = 0, double hang = 7)
        {
            var ds = new List<OKhungTen>
            {
                new() { X = 0, Y = 25 + 3 * hang, Rong = 185, Cao = 14, Kieu = "CongTy", Truong = "CongTy", CoChu = 3.0 },
                new() { X = 0, Y = 25 + 2 * hang, Rong = 185, Cao = hang, Nhan = "CHỦ ĐẦU TƯ:", Truong = "ChuDauTu" },
                new() { X = 0, Y = 25 + hang, Rong = 185, Cao = hang, Nhan = "CÔNG TRÌNH:", Truong = "CongTrinh" },
                new() { X = 0, Y = 25, Rong = 120, Cao = hang, Nhan = "HẠNG MỤC:", Truong = "HangMuc" },
                new() { X = 120, Y = 25, Rong = 65, Cao = hang, Nhan = "GIAI ĐOẠN:", Truong = "GiaiDoan", RongNhan = 21, CoChu = 2.2 },
                new() { X = 95, Y = 10, Rong = 90, Cao = 15 + them, Kieu = "Giua", Nhan = "TÊN BẢN VẼ:", Truong = "TenBanVe", CoChu = 3.2 },
                new() { X = 95, Y = 0, Rong = 22, Cao = 10, Kieu = "NhanTren", Nhan = "TỶ LỆ", Truong = "TyLe" },
                new() { X = 117, Y = 0, Rong = 22, Cao = 10, Kieu = "NhanTren", Nhan = "NGÀY", Truong = "Ngay" },
                new() { X = 139, Y = 0, Rong = 26, Cao = 10, Kieu = "NhanTren", Nhan = "KÝ HIỆU", Truong = "KyHieu" },
                new() { X = 165, Y = 0, Rong = 20, Cao = 10, Kieu = "NhanTren", Nhan = "SỐ TỜ", Truong = "SoTo" },
            };
            string[] vai = { "CHỦ NHIỆM", "CHỦ TRÌ", "THIẾT KẾ", "VẼ", "KIỂM TRA" };
            string[] truong = { "ChuNhiem", "ChuTri", "ThietKe", "Ve", "KiemTra" };
            foreach (var o in ds.Where(o => o.Y >= 25)) o.Y += them;
            double hKy = (25 + them) / vai.Length;
            for (int i = 0; i < vai.Length; i++)
            {
                double y = 25 + them - (i + 1) * hKy;
                ds.Add(new() { X = 0, Y = y, Rong = 24, Cao = hKy, Nhan = vai[i], RongNhan = 2, CoChu = 2.0 });
                ds.Add(new() { X = 24, Y = y, Rong = 42, Cao = hKy, Truong = truong[i], RongNhan = 2, CoChu = 2.0, Dam = false });
                ds.Add(new() { X = 66, Y = y, Rong = 29, Cao = hKy, Kieu = "Ky" });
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
                "TyLe" => nd.TyLe ?? "1:" + _to.TyLeIn,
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
            HinhChuNhat("KT-KHUNG", x0, y0, w, h);
            foreach (var o in kt.Mau.Count > 0 ? kt.Mau : MauMacDinh()) VeO(o, x0, y0, nd);
            DanhDauKhungTen(n0);
        }

        /// <summary>Mẫu khung tên ĐỨNG (cột bên phải suốt chiều cao tờ) theo cách trình bày của các bộ hồ sơ mẫu công ty:
        /// từ dưới lên: bản vẽ số + số tờ, tỷ lệ + ngày, tên bản vẽ, hạng mục, người ký (chủ nhiệm → kiểm tra), đơn vị thiết kế,
        /// chủ đầu tư, dự án, giai đoạn phát hành (ô đánh dấu), bảng hiệu chỉnh, ghi chú (phần còn lại phía trên).
        /// Trả về danh sách ô và vùng ghi chú (toạ độ trong cột, gốc góc dưới trái).</summary>
        public (List<OKhungTen> O, double YGhiChu) MauDung(double w, double h)
        {
            var ds = new List<OKhungTen>();
            double y = 0;
            void Them(OKhungTen o) { ds.Add(o); }
            double wk = Math.Round(w * 0.62);
            Them(new() { X = 0, Y = y, Rong = wk, Cao = 12, Kieu = "NhanTren", Nhan = "BẢN VẼ SỐ", Truong = "KyHieu", CoChu = 3.5 });
            Them(new() { X = wk, Y = y, Rong = w - wk, Cao = 12, Kieu = "NhanTren", Nhan = "SỐ TỜ", Truong = "SoTo", CoChu = 3.0 });
            y += 12;
            Them(new() { X = 0, Y = y, Rong = w / 2, Cao = 10, Kieu = "NhanTren", Nhan = "TỶ LỆ", Truong = "TyLe", CoChu = 2.8 });
            Them(new() { X = w / 2, Y = y, Rong = w / 2, Cao = 10, Kieu = "NhanTren", Nhan = "NGÀY", Truong = "Ngay", CoChu = 2.5, Dam = false });
            y += 10;
            // Khổ nhỏ: chữ tiêu đề giữ đúng cỡ nên ô cao đủ 5 dòng.
            double caoTen = _c.HeSoGiay == 1 ? 26 : Math.Ceiling((4 * DoDacChu.BuocDongBang + 1.95) * _c.CoChu.TenBanVe + _c.CoChu.KhungTen + 3);
            Them(new() { X = 0, Y = y, Rong = w, Cao = caoTen, Kieu = "Giua", Nhan = "TÊN BẢN VẼ:", Truong = "TenBanVe", CoChu = 3.5 });
            y += caoTen;
            Them(new() { X = 0, Y = y, Rong = w, Cao = 16, Kieu = "Giua", Nhan = "HẠNG MỤC:", Truong = "HangMuc", CoChu = 2.8 });
            y += 16;
            string[] vai = { "KIỂM TRA", "VẼ", "THIẾT KẾ", "CHỦ TRÌ", "CHỦ NHIỆM" };
            string[] truong = { "KiemTra", "Ve", "ThietKe", "ChuTri", "ChuNhiem" };
            double wv = Math.Round(w * 0.3), wt = Math.Round(w * 0.42);
            for (int i = 0; i < vai.Length; i++)
            {
                Them(new() { X = 0, Y = y, Rong = wv, Cao = 7, Nhan = vai[i], RongNhan = 1.5, CoChu = 2.0 });
                Them(new() { X = wv, Y = y, Rong = wt, Cao = 7, Truong = truong[i], RongNhan = 1.5, CoChu = 2.0, Dam = false });
                Them(new() { X = wv + wt, Y = y, Rong = w - wv - wt, Cao = 7, Kieu = "Ky" });
                y += 7;
            }
            Them(new() { X = 0, Y = y, Rong = w, Cao = 26, Kieu = "CongTy", Nhan = "ĐƠN VỊ THIẾT KẾ:", Truong = "CongTy", CoChu = 2.8 });
            y += 26;
            Them(new() { X = 0, Y = y, Rong = w, Cao = 16, Kieu = "Giua", Nhan = "CHỦ ĐẦU TƯ:", Truong = "ChuDauTu", CoChu = 2.8 });
            y += 16;
            Them(new() { X = 0, Y = y, Rong = w, Cao = 22, Kieu = "Giua", Nhan = "DỰ ÁN / CÔNG TRÌNH:", Truong = "CongTrinh", CoChu = 3.0 });
            y += 22;
            var gd = _c.KhungTen.GiaiDoanPhatHanh;
            for (int i = gd.Count - 1; i >= 0; i--)
            {
                Them(new() { X = 0, Y = y, Rong = w, Cao = 5.5, Kieu = "PhatHanh", Nhan = gd[i], CoChu = 2.0 });
                y += 5.5;
            }
            Them(new() { X = 0, Y = y, Rong = w, Cao = 6, Kieu = "NhanGiua", Nhan = "PHÁT HÀNH", CoChu = 2.2 });
            y += 6;
            double c1 = 8, c3 = 16;
            for (int i = 0; i < 3; i++)
            {
                Them(new() { X = 0, Y = y, Rong = c1, Cao = 6, Kieu = "Ky" });
                Them(new() { X = c1, Y = y, Rong = w - c1 - c3, Cao = 6, Kieu = "Ky" });
                Them(new() { X = w - c3, Y = y, Rong = c3, Cao = 6, Kieu = "Ky" });
                y += 6;
            }
            Them(new() { X = 0, Y = y, Rong = c1, Cao = 6, Kieu = "NhanGiua", Nhan = "T.T", CoChu = 2.0 });
            Them(new() { X = c1, Y = y, Rong = w - c1 - c3, Cao = 6, Kieu = "NhanGiua", Nhan = "NỘI DUNG HIỆU CHỈNH", CoChu = 2.0 });
            Them(new() { X = w - c3, Y = y, Rong = c3, Cao = 6, Kieu = "NhanGiua", Nhan = "NGÀY", CoChu = 2.0 });
            y += 6;
            if (h - y > 8) Them(new() { X = 0, Y = y, Rong = w, Cao = h - y, Kieu = "GhiChu", Nhan = "GHI CHÚ:" });
            return (ds, y);
        }

        /// <summary>Vẽ khung tên đứng vào hộp <paramref name="o"/> (mm giấy). Trả về vùng trống của ô ghi chú (để đặt dải cảnh báo, ghi chú tờ).</summary>
        public Hop VeKhungTenDung(NoiDungKhungTen nd, Hop o)
        {
            int n0 = _to.ThucThe.Count;
            HinhChuNhat("KT-KHUNG", o.XMin, o.YMin, o.Rong, o.Cao);
            var (ds, yGc) = MauDung(o.Rong, o.Cao);
            _giaiDoan = nd.GiaiDoan;
            foreach (var c in ds) VeO(c, o.XMin, o.YMin, nd);
            DanhDauKhungTen(n0);
            return new Hop(o.XMin + 2, o.YMin + yGc + 2, o.XMax - 2, o.YMax - 7);
        }

        /// <summary>Logo NT tô đặc, cao <paramref name="cao"/> mm giấy, gốc ở góc dưới trái.</summary>
        public void VeLogoNt(string lop, double x, double y, double cao)
        {
            foreach (var m in LogoNt.Manh) _to.Them(new ToMau(lop, m.Select(d => P(x + d.X * cao, y + d.Y * cao)), MauToMau.Dac));
        }

        private string _giaiDoan = "";

        private void VeO(OKhungTen o, double x0, double y0, NoiDungKhungTen nd)
        {
            var kt = _c.KhungTen;
            const string L = "KT-KHUNGTEN";
            double chNhan = _c.CoChu.KhungTen, chMin = Math.Max(1.8, kt.CoChuNhoNhat);
            bool gon = _c.HeSoGiay != 1;
            if (gon)
            {
                // Khổ nhỏ: mọi chữ trong khung tên một cỡ, riêng tên bản vẽ là chữ tiêu đề (tự thu khi ô không đủ chỗ).
                chMin = chNhan;
                o = new OKhungTen { X = o.X, Y = o.Y, Rong = o.Rong, Cao = o.Cao, Kieu = o.Kieu, Nhan = o.Nhan, Truong = o.Truong, RongNhan = o.RongNhan, Dam = o.Dam, KhongKe = o.KhongKe,
                    CoChu = o.Truong == "TenBanVe" ? _c.CoChu.TenBanVe : chNhan };
                if (o.Truong == "TenBanVe") chMin = o.CoChu;   // chữ tiêu đề giữ đúng cỡ, dài thì xuống dòng
            }
            {
                double x = x0 + o.X, y = y0 + o.Y;
                if (!o.KhongKe) HinhChuNhat(L, x, y, o.Rong, o.Cao);
                string gt = string.IsNullOrEmpty(o.Truong) ? "" : GiaTriTruong(o.Truong, nd);
                string kieuGt = o.Dam ? "NX_TIEUDE" : "NX_CHU";
                switch (o.Kieu)
                {
                    case "CongTy" when kt.CongTy.VeLogoNt:
                    {
                        // Ô cao: logo trên, số điện thoại dưới. Ô dẹt (khung tên ngang): logo bên trái số điện thoại.
                        string sdt = kt.CongTy.DongDienThoai;
                        double tren = y + o.Cao - 1.5;
                        if (!string.IsNullOrEmpty(o.Nhan)) { ChuCapNgang(o.Nhan, x + 2, y + o.Cao - 1.2 - chMin, o.Rong - 3, chMin, CanLe.TraiDuoi, "NX_CHU", VaiTroChu.KhungTen); tren -= chMin + 1.2; }
                        double ch = VuaRong(sdt, o.Rong - 4, o.CoChu, chMin, true), giua = x + o.Rong / 2;
                        if (o.Rong > 6 * o.Cao)
                        {
                            double hl = tren - y - 1.5, wl = hl * LogoNt.TyLe, wc = DoDacChu.ChieuRong(sdt, ch, true), trai = giua - (wl + 5 + wc) / 2;
                            VeLogoNt(L, trai, y + 1.5, hl);
                            Chu(sdt, trai + wl + 5, y + 1.5 + hl / 2, ch, CanLe.TraiGiua, "NX_TIEUDE", VaiTroChu.KhungTen);
                        }
                        else
                        {
                            double day = y + 2 + ch * 1.9, hl = Math.Min(tren - day, (o.Rong - 8) / LogoNt.TyLe);
                            VeLogoNt(L, giua - hl * LogoNt.TyLe / 2, day, hl);
                            Chu(sdt, giua, y + 2, ch, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.KhungTen);
                        }
                        break;
                    }
                    case "CongTy":
                        if (!string.IsNullOrEmpty(o.Nhan))
                        {
                            ChuCapNgang(o.Nhan, x + 2, y + o.Cao - 1.2 - chMin, o.Rong - 3, chMin, CanLe.TraiDuoi, "NX_CHU", VaiTroChu.KhungTen);
                            var dongCt = NgatDong(gt, o.Rong - 4, o.CoChu, true);
                            double yc = y + o.Cao - chMin - 3 - o.CoChu;
                            foreach (var d in dongCt.Take(3)) { Chu(CatChu(d, o.Rong - 3, o.CoChu, true), x + o.Rong / 2, yc, o.CoChu, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.KhungTen); yc -= o.CoChu * 1.5; }
                            foreach (var d in NgatDong(Ghep(kt.CongTy.DiaChi, kt.CongTy.ChungChi), o.Rong - 4, chMin).Take(3))
                            {
                                if (yc < y + 1) break;
                                Chu(d, x + o.Rong / 2, yc, chMin, CanLe.GiuaDuoi, vaiTro: VaiTroChu.KhungTen); yc -= chMin * 1.5;
                            }
                            break;
                        }
                        Chu(CatChu(gt, o.Rong - 4, o.CoChu, true), x + o.Rong / 2, y + o.Cao * 0.6, o.CoChu, CanLe.Giua, "NX_TIEUDE", VaiTroChu.KhungTen);
                        Chu(CatChu(Ghep(kt.CongTy.DiaChi, kt.CongTy.ChungChi), o.Rong - 4, gon ? chMin : 2.0), x + o.Rong / 2, y + o.Cao * 0.25, gon ? chMin : 2.0, CanLe.Giua, vaiTro: VaiTroChu.KhungTen);
                        break;
                    case "NhanGiua":
                        ChuCapDoc(CatChu(o.Nhan, o.Rong - 1, Math.Max(chMin, o.CoChu), true), x + o.Rong / 2, y + o.Cao / 2, o.Rong - 1, o.Cao, Math.Max(chMin, o.CoChu), chMin, CanLe.Giua, "NX_TIEUDE", VaiTroChu.KhungTen);
                        break;
                    case "PhatHanh":
                    {
                        // Ô đánh dấu giai đoạn phát hành: ô vuông 3 mm, tô đặc nếu trùng giai đoạn của hồ sơ.
                        double s = 3, xs = x + 2.5, ys = y + (o.Cao - s) / 2;
                        HinhChuNhat(L, xs, ys, s, s);
                        bool chon = _giaiDoan.Length > 0 && (o.Nhan.Contains(_giaiDoan) || _giaiDoan.Contains(o.Nhan.Replace("THIẾT KẾ ", "")));
                        if (chon) _to.Them(new ToMau(L, new[] { P(xs, ys), P(xs + s, ys), P(xs + s, ys + s), P(xs, ys + s) }, MauToMau.Dac));
                        ChuCapNgang(CatChu(o.Nhan, o.Rong - 9, Math.Max(chMin, o.CoChu)), xs + s + 2.5, y + o.Cao / 2, o.Rong - 9, Math.Max(chMin, o.CoChu), CanLe.TraiGiua, "NX_CHU", VaiTroChu.KhungTen);
                        break;
                    }
                    case "GhiChu":
                        ChuCapNgang(o.Nhan, x + 2, y + o.Cao - 1.5 - chNhan, o.Rong - 3, chNhan, CanLe.TraiDuoi, "NX_TIEUDE", VaiTroChu.KhungTen);
                        break;
                    case "NhanTren":
                    {
                        double chN = gon ? chMin : Math.Min(chMin, o.Cao * 0.2);
                        ChuCapNgang(o.Nhan, x + o.Rong / 2, y + o.Cao - (gon ? 1.7 : 1.2) - chN, o.Rong - 0.6, chN, CanLe.GiuaDuoi, "NX_CHU", VaiTroChu.KhungTen);
                        double ch = VuaRong(gt, o.Rong - 2, o.CoChu, chMin, o.Dam);
                        ChuCapDoc(CatChu(gt, o.Rong - 2, ch, o.Dam), x + o.Rong / 2, y + (gon ? (o.Cao - 1.7 - 1.35 * chN) / 2 - 0.15 * ch : (o.Cao - chN - 1.2) / 2), o.Rong - 2, o.Cao - 1.2 - 1.3 * chN, ch, Math.Min(ch, chMin), CanLe.Giua, kieuGt, VaiTroChu.KhungTen);
                        break;
                    }
                    case "Giua":
                    {
                        double tren = y + o.Cao;
                        if (!string.IsNullOrEmpty(o.Nhan)) { double chN = gon ? chNhan : chMin; ChuCapNgang(o.Nhan, x + 2, tren - (gon ? 1.7 : 1.2) - chN, o.Rong - 3, chN, CanLe.TraiDuoi, "NX_CHU", VaiTroChu.KhungTen); tren -= chN + 1.6; }
                        double hCon = tren - y - 1, ch = o.CoChu, chNho = Core.SongNgu.NgonNgu.DangDung == Core.SongNgu.NgonNguDich.Khong ? chMin : Math.Min(chMin, Math.Max(chNhan, 0.5 * o.CoChu));
                        List<string> dong;
                        while (true)
                        {
                            dong = NgatDong(gt, o.Rong - 4, ch, o.Dam);
                            if (((dong.Count - 1) * DoDacChu.BuocDongBang + 1.95) * ch <= hCon || ch <= chNho) break;
                            ch = Math.Max(chNho, ch - 0.2);
                        }
                        // Tên dài nhiều dòng: chụm dòng lại vừa đủ để không chạm mép ô.
                        double heSo = dong.Count < 2 ? DoDacChu.BuocDongBang : Math.Min(DoDacChu.BuocDongBang, Math.Max(1.5, (hCon / ch - 1.95) / (dong.Count - 1)));
                        double buoc = ch * heSo, tam = y + 0.5 + hCon / 2 - 0.12 * ch;
                        for (int i = 0; i < dong.Count; i++)
                            Chu(CatChu(dong[i], o.Rong - 2, ch, o.Dam), x + o.Rong / 2, tam + ((dong.Count - 1) / 2.0 - i) * buoc, ch, CanLe.Giua, kieuGt, VaiTroChu.KhungTen);
                        break;
                    }
                    case "Ky":
                        break;
                    default: // NhanTrai
                    {
                        double tamY = y + o.Cao / 2;
                        if (!string.IsNullOrEmpty(o.Nhan)) ChuCapDoc(o.Nhan, x + 2, tamY, (o.RongNhan > 5 ? o.RongNhan : o.Rong) - 2.5, o.Cao, Math.Min(chNhan, o.CoChu), gon ? chNhan : Math.Min(1.8, o.CoChu), CanLe.TraiGiua, "NX_CHU", VaiTroChu.KhungTen);
                        if (gt.Length > 0)
                        {
                            double rong = o.Rong - o.RongNhan - 1.5;
                            double ch = VuaRong(gt, rong, o.CoChu, chMin, o.Dam);
                            ChuCapDoc(CatChu(gt, rong, ch, o.Dam), x + o.RongNhan, tamY, rong, o.Cao, ch, gon ? ch : Math.Min(ch, 1.8), CanLe.TraiGiua, kieuGt, VaiTroChu.KhungTen);
                        }
                        break;
                    }
                }
            }
        }

        /// <summary>Thu nhỏ cỡ chữ (không dưới <paramref name="nhoNhat"/>) cho vừa bề rộng.</summary>
        private static double VuaRong(string s, double rong, double co, double nhoNhat, bool dam)
        {
            double w = DoDacChu.ChieuRong(s, co, dam);
            return w <= rong ? co : Math.Max(nhoNhat, co * rong / w);
        }

        /// <summary>Chiều cao hàng bảng có <paramref name="n"/> dòng chữ, đủ cho dấu tiếng Việt trên và dưới.</summary>
        private static double CaoHang(int n, double cb) => ((n - 1) * DoDacChu.BuocDongBang + 1.95) * cb + 0.8;

        /// <summary>Vẽ bảng có tiêu đề phía trên. (x, yTren) là góc trên trái phần lưới. Trả về chiều cao đã dùng tính cả tiêu đề.</summary>
        public double VeBang(string tieuDe, double x, double yTren, IReadOnlyList<CotBang> cot, IReadOnlyList<string[]> hang,
            bool coHangTieuDe, double hHang = 7, Action<int, int, double, double, double, double>? veO = null, double? hTieuDe = null)
        {
            const string L = "KT-BANG";
            double cb = _c.CoChu.Bang;
            int n0 = _to.ThucThe.Count;
            double w = cot.Sum(c => c.Rong);
            ChuCapNgang(tieuDe, x + w / 2, yTren + 2.2, w, _c.CoChu.TieuDeBang, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.Bang);

            // Tính số dòng chữ của từng hàng để giãn chiều cao.
            var dongMoiO = hang.Select(h => h.Select((s, i) => NgatDong(s ?? "", cot[i].Rong - 3, cb)).ToList()).ToList();
            var cao = dongMoiO.Select((r, i) => Math.Max(i == 0 && hTieuDe is double h0 ? h0 : hHang, CaoHang(r.Max(d => d.Count), cb))).ToList();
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
                        double yy = tamY + ((dong.Count - 1) / 2.0 - k) * cb * DoDacChu.BuocDongBang;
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
            for (int i = n0; i < _to.ThucThe.Count; i++) _to.ThucThe[i].ThuocBang = true;
            return tong + 6;
        }

        /// <summary>Ước lượng chiều cao bảng (để chọn bố cục trước khi vẽ).</summary>
        public double DoCaoBang(IReadOnlyList<CotBang> cot, IReadOnlyList<string[]> hang, double hHang = 7)
        {
            double cb = _c.CoChu.Bang;
            return hang.Sum(h => Math.Max(hHang, h.Select((s, i) => NgatDong(s ?? "", cot[i].Rong - 3, cb).Count).Max() is var n ? CaoHang(n, cb) : 0)) + 6;
        }

        public static List<string> NgatDong(string s, double rongToiDa, double cao) => NgatDong(s, rongToiDa, cao, false);

        /// <summary>Ngắt dòng vừa bề rộng. Đang xuất song ngữ thì các dòng dịch nối tiếp ngay sau dòng tiếng Việt (<see cref="DoanNgat.BanDich"/>), nên bảng, ghi chú tự chừa đủ chỗ.</summary>
        public static List<string> NgatDong(string s, double rongToiDa, double cao, bool dam) => KemDich(s, NgatViet(s, rongToiDa, cao, dam), rongToiDa, cao);

        internal static List<string> KemDich(string s, List<string> dong, double rong, double cao) =>
            ChuDich.Ngat(s, rong, cao, Core.SongNgu.NgonNgu.DangDung) is var (dich, tyLe) ? DoanNgat.Nho(s, dong, dich, tyLe) : DoanNgat.Nho(s, dong);

        private static List<string> NgatViet(string s, double rongToiDa, double cao, bool dam)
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

        /// <summary>Ngắt ghi chú thành ít dòng nhất, các dòng dài gần bằng nhau và ưu tiên ngắt sau dấu phẩy, chấm phẩy.</summary>
        public static List<string> NgatGon(string s, double rongToiDa, double cao)
        {
            var kq = new List<string>();
            foreach (var doan in s.Split('\n'))
            {
                var tu = doan.Split(' '); int n = tu.Length, soDong = NgatViet(doan, rongToiDa, cao, false).Count;
                if (soDong == 1) { kq.Add(doan); continue; }
                string Ghep(int a, int b) => string.Join(" ", tu.Skip(a).Take(b - a));
                double Phat(int a, int b)
                {
                    double r = DoDacChu.ChieuRong(Ghep(a, b), cao) / rongToiDa;
                    if (r > 1 && b - a > 1) return 1e6;
                    char cuoi = tu[b - 1].Length > 0 ? tu[b - 1][tu[b - 1].Length - 1] : ' ';
                    return r * r + (b == n || cuoi is ',' or ';' or ':' or ')' ? 0 : 0.3);
                }
                // tot[k][j]: phạt nhỏ nhất khi j từ đầu xếp thành k dòng.
                var tot = new double[soDong + 1, n + 1]; var tu0 = new int[soDong + 1, n + 1];
                for (int k = 0; k <= soDong; k++) for (int j = 0; j <= n; j++) tot[k, j] = k == 0 && j == 0 ? 0 : 1e9;
                for (int k = 1; k <= soDong; k++)
                    for (int j = k; j <= n; j++)
                        for (int i = k - 1; i < j; i++)
                        {
                            double v = tot[k - 1, i] + Phat(i, j);
                            if (v < tot[k, j]) { tot[k, j] = v; tu0[k, j] = i; }
                        }
                var dong = new List<string>();
                for (int k = soDong, j = n; k > 0; j = tu0[k, j], k--) dong.Insert(0, Ghep(tu0[k, j], j));
                kq.AddRange(dong);
            }
            return KemDich(s, kq, rongToiDa, cao);
        }

        public static string CatChu(string s, double rong, double cao, bool dam = false)
        {
            if (DoDacChu.ChieuRong(s, cao, dam) <= rong || DoanNgat.Cua(s) is { BanDich: true }) return s; // dòng dịch đã ngắt vừa ô
            while (s.Length > 3 && DoDacChu.ChieuRong(s + "…", cao, dam) > rong) s = s.Substring(0, s.Length - 1);
            return s + "…";
        }

        private static string Ghep(params string[] s) => string.Join(" – ", s.Where(x => !string.IsNullOrWhiteSpace(x)));
    }
}
