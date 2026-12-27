using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.HoSo
{
    /// <summary>Khối nội dung vẽ thẳng trên giấy (mm): bảng, danh sách ghi chú. Bộ xếp tờ đặt khối như đặt khung nhìn.</summary>
    public sealed class KhoiGiay
    {
        public double Rong { get; set; }
        public double Cao { get; set; }
        /// <summary>Vẽ khối với góc trên trái tại (x, yTren).</summary>
        public Action<ToGiay, ToBanVe, double, double> Ve { get; set; } = (_, _, _, _) => { };
    }

    /// <summary>Các tờ không phải hình vẽ: bìa, danh mục bản vẽ, ghi chú chung + ký hiệu + quy cách vật liệu.</summary>
    public sealed class ToDacBiet
    {
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly CauHinhHoSo _ch;
        private readonly string _ngay;
        private readonly XepHoSo _xep;

        public ToDacBiet(MoHinhDaDung m, ChuanBanVe c, CauHinhHoSo ch, string ngay, XepHoSo xep) { _m = m; _c = c; _ch = ch; _ngay = ngay; _xep = xep; }

        private static string So(double v, string f = "0.##") => v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');

        // ───────────────────────────── bìa ─────────────────────────────

        public void VeBia(ToHoSo t, ToGiay g)
        {
            var to = t.Giay; var tt = _m.CongTrinh.ThongTin;
            double W = to.RongGiay, H = to.CaoGiay, k = Math.Max(0.5, W / 841); // chữ bìa theo bề rộng tờ
            var le = _c.Le;
            // Khung đôi trang trí
            g.HinhChuNhat("KT-KHUNG", le.Trai + 6 * k, le.Duoi + 6 * k, W - le.Trai - le.Phai - 12 * k, H - le.Duoi - le.Tren - 12 * k);
            double xm = le.Trai + (W - le.Trai - le.Phai) / 2;
            double C(double mm) => Math.Max(2.5, mm * k);
            string donVi = string.IsNullOrWhiteSpace(_ch.Bia.DonViTuVan) ? _c.KhungTen.CongTy.Ten : _ch.Bia.DonViTuVan;
            double y = H - le.Tren - 30 * k;
            bool logoNt = _c.KhungTen.CongTy.VeLogoNt && string.IsNullOrWhiteSpace(_ch.Bia.DonViTuVan);
            if (logoNt)
            {
                double hl = 24 * k;
                g.VeLogoNt("KT-KHUNGTEN", xm - hl * LogoNt.TyLe / 2, y - hl + C(7), hl);
                y -= hl - C(7) + 5 * k;
                g.Chu(_c.KhungTen.CongTy.DongDienThoai, xm, y, C(5), CanLe.GiuaTren, "NX_TIEUDE", VaiTroChu.TieuDe);
                y -= C(5) + 4 * k;
            }
            else g.Chu(donVi.ToUpperInvariant(), xm, y, C(7), CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);
            y -= C(7) + 4 * k;
            string dc = string.Join(" – ", new[] { _c.KhungTen.CongTy.DiaChi, _c.KhungTen.CongTy.ChungChi }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (dc.Length > 0) g.Chu(dc, xm, y, C(3.5), CanLe.GiuaTren, vaiTro: VaiTroChu.TieuDe);

            y = H * 0.70;
            double rongBia = 0.8 * W;
            y -= g.ChuKem(_ch.Bia.TieuDe, xm, y, C(16), CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe, rongBia);
            y -= C(16) * 0.6 + 8 * k;
            string gd = (string.IsNullOrWhiteSpace(tt.GiaiDoan) ? _ch.GiaiDoan : tt.GiaiDoan).ToUpperInvariant();
            y -= g.ChuKem(gd, xm, y, C(9), CanLe.GiuaTren, "NX_TIEUDE", VaiTroChu.TieuDe, rongBia);
            y -= C(9) + 8 * k;
            g.ChuKem(_ch.Bia.DongPhu.ToUpperInvariant(), xm, y, C(7), CanLe.GiuaTren, "NX_TIEUDE", VaiTroChu.TieuDe, rongBia, 2 * k);
            double wg = DoDacChu.ChieuRong(_ch.Bia.DongPhu.ToUpperInvariant(), C(7), true);
            g.Duong("KT-CHU", xm - wg / 2, y - C(7) - 2 * k, xm + wg / 2, y - C(7) - 2 * k);

            // Thông tin công trình
            var dong = new List<(string, string)>
            {
                ("CÔNG TRÌNH:", tt.Ten.ToUpperInvariant()),
                ("HẠNG MỤC:", tt.HangMuc.ToUpperInvariant()),
                ("ĐỊA ĐIỂM:", tt.DiaDiem.Ten),
                ("CHỦ ĐẦU TƯ:", tt.ChuDauTu),
                ("PHẦN:", _ch.Phan.ToUpperInvariant()),
            };
            if (!string.IsNullOrWhiteSpace(tt.MaHoSo)) dong.Add(("MÃ HỒ SƠ:", tt.MaHoSo));
            double co = C(5), rongNhan = DoDacChu.ChieuRong("CHỦ ĐẦU TƯ:", co) + 8 * k;
            double rongGt = dong.Max(d => DoDacChu.ChieuRong(d.Item2, co, true));
            double x0 = xm - (rongNhan + rongGt) / 2;
            y = H * 0.42;
            foreach (var (nhan, gt) in dong)
            {
                double them = Math.Max(g.ChuKem(nhan, x0, y, co, CanLe.TraiDuoi, "NX_CHU", VaiTroChu.TieuDe, rongNhan - 3 * k),
                    g.ChuKem(gt, x0 + rongNhan, y, co, CanLe.TraiDuoi, "NX_TIEUDE", VaiTroChu.TieuDe, W - le.Phai - 20 * k - x0 - rongNhan));
                y -= co * 2.2 + 0.8 * them;
            }

            // Ký duyệt
            double yk = le.Duoi + 60 * k, dx = (W - le.Trai - le.Phai) / 4;
            foreach (var (x, a, b) in new[] { (xm - dx, "CHỦ ĐẦU TƯ", tt.ChuDauTu), (xm + dx, "ĐƠN VỊ TƯ VẤN THIẾT KẾ", donVi) })
            {
                double them = g.ChuKem(a, x, yk, C(4.5), CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe, 1.8 * dx);
                g.ChuKem("(Ký, ghi rõ họ tên, đóng dấu)", x, yk - 3 * k - them, C(3), CanLe.GiuaTren, "NX_CHU", VaiTroChu.TieuDe, 1.8 * dx);
            }
            string tg = string.IsNullOrWhiteSpace(_ch.Bia.ThoiGian) ? ThangNam(_ngay) : _ch.Bia.ThoiGian;
            g.Chu(tg.ToUpperInvariant(), xm, le.Duoi + 14 * k, C(4.5), CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.TieuDe);
        }

        private static string ThangNam(string ngay)
        {
            var p = ngay.Split('/');
            return p.Length == 3 ? $"THÁNG {p[1]}/{p[2]}" : ngay;
        }

        // ───────────────────────────── danh mục ─────────────────────────────

        private static readonly CotBang[] CotDanhMuc = { new(14, true), new(32, true), new(150), new(26, true), new(16, true), new(32) };

        private static string[] DongDanhMuc(ToHoSo t, string kho, int stt) => new[]
        {
            stt.ToString(CultureInfo.InvariantCulture), t.KyHieu, t.Ten, t.TyLe, kho, t.Loai switch
            {
                LoaiToHoSo.DanhMuc => "", LoaiToHoSo.GhiChuChung => "", _ => t.KhungNhin.Count > 1 ? $"{t.KhungNhin.Count} hình" : "",
            },
        };

        public double RongDanhMuc => CotDanhMuc.Sum(c => c.Rong);

        private static readonly string[] TieuDeDanhMuc = { "STT", "KÝ HIỆU", "TÊN BẢN VẼ", "TỶ LỆ", "KHỔ", "GHI CHÚ" };

        /// <summary>Chia danh sách tờ thành các bảng vừa chiều cao <paramref name="hMax"/> (mm).</summary>
        public List<KhoiGiay> KhoiDanhMuc(IReadOnlyList<ToHoSo> ds, string kho, double hMax, bool coTongKet)
        {
            var tam = new ToGiay(new ToBanVe { TyLe = 1 }, _c);
            var kq = new List<KhoiGiay>();
            int tu = 0;
            while (tu < ds.Count || (tu == 0 && ds.Count == 0))
            {
                int den = tu + 1;
                List<string[]> Hang(int a, int b) { var h = new List<string[]> { TieuDeDanhMuc }; for (int i = a; i < b; i++) h.Add(DongDanhMuc(ds[i], kho, i + 1)); return h; }
                while (den < ds.Count && tam.DoCaoBang(CotDanhMuc, Hang(tu, den + 1), 8) + 10 <= hMax) den++;
                den = Math.Min(den, ds.Count);
                var hang = Hang(tu, den);
                bool cuoi = den >= ds.Count;
                double cao = tam.DoCaoBang(CotDanhMuc, hang, 8) + (cuoi && coTongKet ? 8 : 0);
                string tieuDe = tu == 0 ? _ch.DanhMuc.TieuDe : _ch.DanhMuc.TieuDe + " (TIẾP)";
                int soTo = ds.Count;
                kq.Add(new KhoiGiay
                {
                    Rong = CotDanhMuc.Sum(c => c.Rong), Cao = cao,
                    Ve = (g, to, x, y) =>
                    {
                        double h = g.VeBang(tieuDe, x, y - 6, CotDanhMuc, hang, true, 8);
                        if (cuoi && coTongKet) g.Chu($"Tổng cộng {soTo} tờ (không kể bìa), khổ {kho}.", x, y - h - 2, _c.Co(2.5), CanLe.TraiTren, vaiTro: VaiTroChu.Bang);
                    },
                });
                if (ds.Count == 0) break;
                tu = den;
            }
            return kq;
        }

        // ───────────────────────────── ghi chú chung ─────────────────────────────

        public List<KhoiGiay> KhoiGhiChuChung(double rongToiDa)
        {
            var kq = new List<KhoiGiay>();
            var tam = new ToGiay(new ToBanVe { TyLe = 1 }, _c);

            // 1. Ghi chú chung: các đoạn đánh số.
            double wGc = Math.Min(230, rongToiDa);
            var cotGc = new[] { new CotBang(10, true), new CotBang(wGc - 10) };
            var noiDung = _ch.GhiChuChung.NoiDung.Select(s => XepHoSo.ChenCanCu(_m.CongTrinh.ChuTheoNha(s), _m)).ToList();
            if (noiDung.Count > 0 && Core.RaSoat.GhiChuPhongChay.Dong(_m.CongTrinh) is { } pccc) noiDung.Insert(noiDung.Count - 1, pccc);
            var hangGc = noiDung.Select((s, i) => new[] { (i + 1).ToString(CultureInfo.InvariantCulture), s }).ToList();
            if (hangGc.Count > 0)
                kq.Add(new KhoiGiay { Rong = wGc, Cao = tam.DoCaoBang(cotGc, hangGc, 7), Ve = (g, to, x, y) => g.VeBang("GHI CHÚ CHUNG", x, y - 6, cotGc, hangGc, false, 7) });

            // 2. Ký hiệu
            var cotKh = new[] { new CotBang(44, true), new CotBang(Math.Min(140, rongToiDa - 44)) };
            var kyHieu = KyHieu();
            if (_xep.LaKetCau) kyHieu = kyHieu.Where((k, i) => i <= 3 || k.MoTa.StartsWith("Đường kích thước")).ToList();
            var hangKh = new List<string[]> { new[] { "KÝ HIỆU", "DIỄN GIẢI" } };
            hangKh.AddRange(kyHieu.Select(k => new[] { "", k.MoTa }));
            kq.Add(new KhoiGiay
            {
                Rong = cotKh.Sum(c => c.Rong), Cao = tam.DoCaoBang(cotKh, hangKh, 12),
                Ve = (g, to, x, y) => g.VeBang("KÝ HIỆU", x, y - 6, cotKh, hangKh, true, 12, (r, c, xo, yo, wo, ho) =>
                {
                    if (r == 0 || c != 0) return;
                    kyHieu[r - 1].Ve(g, to, xo + wo / 2, yo + ho / 2, wo, ho);
                }),
            });

            // 3. Bộ KC: bảng thêm (vật liệu, tải trọng, tiết diện đã chọn) thay quy cách vật liệu kiến trúc.
            if (_xep.LaKetCau)
            {
                foreach (var b in _xep.BangThem)
                {
                    double tong = b.Rong.Sum(), k = tong > rongToiDa ? rongToiDa / tong : 1;
                    var cot = b.Rong.Select((w, i) => new CotBang(w * k, i > 0 && w * k < 26)).ToArray();
                    var hang = new List<string[]> { b.Cot };
                    hang.AddRange(b.Hang);
                    string td = b.TieuDe;
                    kq.Add(new KhoiGiay { Rong = cot.Sum(c => c.Rong), Cao = tam.DoCaoBang(cot, hang, 7), Ve = (g, to, x, y) => g.VeBang(td, x, y - 6, cot, hang, true, 7) });
                }
                return kq;
            }

            // 3. Quy cách vật liệu (từ mô hình + cấu hình)
            var cotVl = new[] { new CotBang(50), new CotBang(Math.Min(200, rongToiDa - 50)) };
            var hangVl = new List<string[]> { new[] { "BỘ PHẬN", "QUY CÁCH VẬT LIỆU" } };
            hangVl.AddRange(QuyCachVatLieu());
            kq.Add(new KhoiGiay { Rong = cotVl.Sum(c => c.Rong), Cao = tam.DoCaoBang(cotVl, hangVl, 7), Ve = (g, to, x, y) => g.VeBang("QUY CÁCH VẬT LIỆU", x, y - 6, cotVl, hangVl, true, 7) });
            return kq;
        }

        /// <summary>Quy cách vật liệu lấy từ mô hình (tường bao, vách, mái, máng, ống, nền, cửa, thang) và các dòng thêm trong cấu hình.</summary>
        public List<string[]> QuyCachVatLieu()
        {
            var kt = _m.KienTruc; var mai = kt.Mai;
            var ds = new List<string[]>();
            foreach (var g in kt.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe).GroupBy(w => (w.VatLieu, w.Day, w.CaoXay, w.PhanTren, w.DayPhanTren, w.LoaiTam, w.DayTam)))
            {
                var w = g.First();
                var truc = g.Select(x => x.Truc).Where(x => x != "").Distinct().ToList();
                string mo = w.CaoXay > 0
                    ? $"{MatBangKienTruc.TenVatLieu(w.VatLieu)} dày {w.Day:0}, xây cao {w.CaoXay:0} mm" + (w.PhanTren != LoaiTamBaoChe.Khong ? $"; phía trên {MatBangKienTruc.TenTam(w.PhanTren).ToLowerInvariant()}" + (w.DayPhanTren > 0 ? $" dày {w.DayPhanTren:0}" : "") : "")
                    : $"{MatBangKienTruc.TenTam(w.LoaiTam)}" + (w.DayTam > 0 ? $" dày {w.DayTam:0}" : "") + " toàn chiều cao";
                if (!string.IsNullOrWhiteSpace(w.MaMauXay) || !string.IsNullOrWhiteSpace(w.MaMauTren)) mo += $"; màu {string.Join(" / ", new[] { w.MaMauXay, w.MaMauTren }.Where(s => !string.IsNullOrWhiteSpace(s)))}";
                ds.Add(new[] { "Tường bao " + (truc.Count > 0 && truc.Count <= 4 ? "trục " + string.Join(", ", truc) : ""), mo });
            }
            foreach (var g in kt.Tuong.Where(w => w.Loai != LoaiTuong.BaoChe).GroupBy(w => (w.TenLoai, w.VatLieu, w.Day)))
                ds.Add(new[] { g.Key.TenLoai, $"{MatBangKienTruc.TenVatLieu(g.Key.VatLieu)} dày {g.Key.Day:0} mm, cao {string.Join(" / ", g.OrderBy(w => w.CaoXay).Select(w => w.CaoChu + (w.ToiMai ? "" : " mm")).Distinct())}" });
            if (mai.LopMai.Count > 0) ds.Add(new[] { $"Mái (dốc {So(mai.DoDoc)}%)", string.Join("; ", mai.LopMai) });
            if (mai.TamLaySang.Count > 0 && mai.VatLieuTamLaySang != "") ds.Add(new[] { "Tấm lấy sáng", $"{mai.VatLieuTamLaySang}, tỷ lệ {So(mai.TyLeLaySangThucTe, "0.#")}% diện tích mái" });
            if (mai.MangXoi.Count > 0)
            {
                foreach (var g in mai.MangXoi.GroupBy(x => (x.Rong, x.Sau, x.SauTuong, x.VatLieu)))
                    ds.Add(new[] { "Máng xối " + string.Join(", ", g.Select(x => x.Ma).Distinct()), $"{g.Key.VatLieu} {g.Key.Rong:0} × {g.Key.Sau:0} mm" + (g.Key.SauTuong > 0 ? $", thành phía tường chắn {g.Key.SauTuong:0} mm" : "") });
                if (mai.ChanMai is { } cm) ds.Add(new[] { "Tường chắn mái", $"{MatBangKienTruc.TenTam(cm.LoaiTam)} dày {So(cm.DayTam)} mm, đỉnh cao hơn đỉnh cột {cm.Cao:0} mm, trụ thép {cm.Tru.Ten}, đỉnh úp tôn" });
                var ong = mai.Ong;
                if (ong.Count > 0) ds.Add(new[] { "Ống thoát nước mưa", string.Join("; ", ong.GroupBy(o => o.DuongKinh).Select(gr => $"{gr.Count()} ống D{gr.Key:0}")) });
            }
            if (mai.LopNen.Count > 0) ds.Add(new[] { _m.CongTrinh.ChuTheoNha("Nền nhà xưởng"), string.Join("; ", mai.LopNen) });
            foreach (var g in kt.ThongKeCua.GroupBy(n => n.VatLieu).Where(g => g.Key != ""))
                ds.Add(new[] { "Cửa " + string.Join(", ", g.Select(n => n.Ma)), g.Key });
            foreach (var g in kt.CauThang.GroupBy(c => c.Ma))
                ds.Add(new[] { "Cầu thang " + g.Key, g.First().MoTa });
            ds.AddRange(_ch.GhiChuChung.VatLieuThem.Where(v => v.Length >= 2));
            return ds;
        }

        private sealed record MucKyHieu(string MoTa, Action<ToGiay, ToBanVe, double, double, double, double> Ve);

        /// <summary>Ký hiệu dùng trong bộ bản vẽ, vẽ mẫu đúng cỡ in.</summary>
        private List<MucKyHieu> KyHieu()
        {
            var r = _c.DauTruc.BanKinh;
            var ds = new List<MucKyHieu>
            {
                new("Trục định vị và tên trục", (g, to, x, y, w, h) =>
                {
                    g.Duong("KT-TRUC", x - w / 2 + 3, y, x + w / 2 - 3 - 2 * r, y);
                    to.Them(new DuongTron("KT-DAUTRUC", new Diem(x + w / 2 - 3 - r, y), r));
                    to.Them(new DuongTron("KT-DAUTRUC-TRONG", new Diem(x + w / 2 - 3 - r, y), _c.DauTruc.BanKinhTrong));
                    g.Chu("A", x + w / 2 - 3 - r, y, _c.CoChu.DauTruc, CanLe.Giua, vaiTro: VaiTroChu.DauTruc, lop: "KT-DAUTRUC");
                }),
                new("Cao độ (m), so với cốt ±0.000 nền hoàn thiện", (g, to, x, y, w, h) =>
                {
                    double x0 = x - 12;
                    to.Them(new DaTuyen("KT-COTCAO", new[] { new Diem(x0, y - 2), new Diem(x0 - 1.6, y + 0.8), new Diem(x0 + 1.6, y + 0.8) }, true));
                    g.Duong("KT-COTCAO", x0 - 1.6, y + 0.8, x0 + 20, y + 0.8);
                    g.Chu("+0.000", x0 + 3, y + 1.6, _c.Co(2.5), CanLe.TraiDuoi, lop: "KT-COTCAO");
                }),
                new("Cốt cao độ trên mặt bằng (m)", (g, to, x, y, w, h) =>
                {
                    double x0 = x - 12, r = 1.2;
                    to.Them(new DuongTron("KT-COTCAO", new Diem(x0, y), r));
                    foreach (var g0 in new[] { 0.0, 180.0 })
                    {
                        var bien = new List<Diem> { new(x0, y) };
                        for (int i = 0; i <= 8; i++) { double a = (g0 + 90.0 * i / 8) * Math.PI / 180; bien.Add(new Diem(x0 + r * Math.Cos(a), y + r * Math.Sin(a))); }
                        to.Them(new ToMau("KT-COTCAO", bien, MauToMau.Dac));
                    }
                    g.Duong("KT-COTCAO", x0 - r, y, x0 + 18, y);
                    g.Chu("±0.000", x0 + r + 0.5, y + 0.6, _c.Co(2.5), CanLe.TraiDuoi, lop: "KT-COTCAO");
                }),
                new("Ký hiệu mặt cắt (số mặt cắt, hướng nhìn)", (g, to, x, y, w, h) =>
                {
                    g.Duong("KT-KYHIEU", x - 14, y - 3, x - 14, y + 3); g.Duong("KT-KYHIEU", x - 14, y + 3, x - 8, y + 3);
                    to.Them(new DaTuyen("KT-KYHIEU", new[] { new Diem(x - 8, y + 4.2), new Diem(x - 5.5, y + 3), new Diem(x - 8, y + 1.8) }, true));
                    g.Chu("1", x - 16, y - 2, _c.Co(3.0), CanLe.PhaiGiua, "NX_TIEUDE", lop: "KT-KYHIEU");
                    g.Duong("KT-KYHIEU", x + 14, y - 3, x + 14, y + 3); g.Duong("KT-KYHIEU", x + 14, y + 3, x + 8, y + 3);
                    to.Them(new DaTuyen("KT-KYHIEU", new[] { new Diem(x + 8, y + 4.2), new Diem(x + 5.5, y + 3), new Diem(x + 8, y + 1.8) }, true));
                    g.Chu("1", x + 16, y - 2, _c.Co(3.0), CanLe.TraiGiua, "NX_TIEUDE", lop: "KT-KYHIEU");
                }),
                new("Ký hiệu chi tiết: số chi tiết / tờ thể hiện", (g, to, x, y, w, h) =>
                {
                    double rr = _c.HeSoGiay == 1 ? 3.5 : 4.5, dc = 0.46 * rr;
                    to.Them(new DuongTron("KT-CHITIET", new Diem(x, y), rr));
                    g.Duong("KT-CHITIET", x - rr, y, x + rr, y);
                    g.Chu("1", x, y + dc, _c.Co(2.2), CanLe.Giua, "NX_TIEUDE", lop: "KT-CHITIET");
                    g.Chu("--", x, y - dc, _c.Co(1.8), CanLe.Giua, lop: "KT-CHITIET");
                }),
                new("Mã cửa (xem thống kê và chi tiết cửa)", (g, to, x, y, w, h) => g.Chu("C1", x, y, _c.CoChu.MaCua, CanLe.Giua, "NX_TIEUDE", lop: MatBangKienTruc.LopMaCua)),
                new("Hướng Bắc", (g, to, x, y, w, h) =>
                {
                    double rr = 4;
                    to.Them(new DuongTron("KT-KYHIEU", new Diem(x - 4, y), rr));
                    to.Them(new ToMau("KT-KYHIEU", new[] { new Diem(x - 4, y + rr), new Diem(x - 4 - 1.8, y - 2.4), new Diem(x - 4, y - 1.2) }, MauToMau.Dac));
                    g.Chu("BẮC", x + 2, y, _c.Co(2.2), CanLe.TraiGiua, "NX_TIEUDE", lop: "KT-KYHIEU");
                }),
                new("Đường kích thước (mm)", (g, to, x, y, w, h) =>
                {
                    to.Them(new KichThuocThang { Lop = "KT-KICHTHUOC", Goc = 0, KieuKichThuoc = _c.KichThuoc.Ten, Diem1 = new Diem(x - 15, y - 3), Diem2 = new Diem(x + 15, y - 3), DiemDuongKichThuoc = new Diem(x, y - 1), ViTriChu = new Diem(x, y + 1.2), NoiDungChu = "6000" });
                }),
            };
            // Vật liệu tường có trong mô hình
            foreach (var v in _m.KienTruc.Tuong.Select(w => w.VatLieu).Distinct().OrderBy(v => v))
            {
                var vv = v;
                ds.Add(new(MatBangKienTruc.TenVatLieu(v) + " (mặt bằng)", (g, to, x, y, w, h) =>
                {
                    var bien = new[] { new Diem(x - 15, y - 2), new Diem(x + 15, y - 2), new Diem(x + 15, y + 2), new Diem(x - 15, y + 2) };
                    if (vv == VatLieuCat.Ton) { g.Duong("KT-TUONG-TON", x - 15, y, x + 15, y); return; }
                    var (m, kc, lop) = vv switch
                    {
                        VatLieuCat.GachDac => (MauToMau.GachCheo, 0.7, "KT-TUONG-HATCH"),
                        VatLieuCat.GachRong => (MauToMau.GachCheo, 1.4, "KT-TUONG-HATCH"),
                        VatLieuCat.Block => (MauToMau.LuoiCheo, 1.2, "KT-TUONG-HATCH"),
                        VatLieuCat.ThachCao => (MauToMau.GachCheo, 2.5, "KT-TUONG-HATCH"),
                        _ => (MauToMau.Dac, 1.0, "KT-TUONG-PANEL"),
                    };
                    to.Them(new ToMau(lop, bien, m) { TyLeMau = kc });
                    to.Them(new DaTuyen("KT-TUONG", bien, true));
                }));
            }
            return ds;
        }

        /// <summary>Vẽ các khối đã xếp của tờ danh mục / ghi chú.</summary>
        public static void VeKhoi(ToHoSo t, ToGiay g)
        {
            foreach (var (k, vt) in t.KhoiDat) k.Ve(g, t.Giay, vt.XMin, vt.YMax);
        }
    }
}
