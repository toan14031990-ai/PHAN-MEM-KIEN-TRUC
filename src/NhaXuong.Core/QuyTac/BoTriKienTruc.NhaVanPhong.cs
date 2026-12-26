using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Giá trị mặc định cho nhà văn phòng đứng riêng.</summary>
    public static class QuyTacNhaVanPhong
    {
        /// <summary>Nhịp hẹp hơn mức này là nhịp hành lang; hẹp hơn <see cref="HanhLangHep"/> thì không nhận.</summary>
        public const double HanhLangRong = 4000, HanhLangHep = 1800, HanhLang = 2700;
        public const double ChieuCaoTang = 3600, BuocCot = 7200, SauPhongToiThieu = 5700, SauPhongToiDa = 9600, CotCachHanhLang = 5400;
        /// <summary>Phòng làm việc 2,0 kN/m², hành lang, sảnh, thang 3,0 kN/m²; lấy một giá trị lớn hơn cho cả sàn, thiên về an toàn.</summary>
        public const double HoatTaiSan = 3.0, TinhTaiVachNgan = 1.5;
        public const string NguonHoatTaiSan = "TCVN 2737:2023 Bảng 4: phòng làm việc 2,0 kN/m², hành lang, sảnh, thang 3,0 kN/m²; lấy 3,0 cho cả sàn";
        public const double DayVach = 110, RongVeThang = 1400, GiengThang = 200, SauChieuToi = 1500, RongWc = 3600;
        /// <summary>Phòng trên 15 người (6 m²/người): cửa mở theo chiều thoát nạn, QCVN 06:2022, 3.2.10.</summary>
        public const double DienTichCuaMoRa = 90;
        public const double BauCuaSo = 900, CaoCuaSo = 1900, BauCuaSoWc = 1600;
        /// <summary>Chia bề rộng phủ bì thành nhịp danh nghĩa: hành lang giữa, phòng hai bên; nhà hẹp thì một dãy phòng, hành lang phía sau; phòng sâu quá thì thêm hàng cột.</summary>
        public static List<double> ChiaNhip(double rong)
        {
            var kq = new List<double>();
            double hanhLang = HanhLang, sau = (rong - hanhLang) / 2;
            // Các nhịp của một dãy phòng, kể từ hành lang ra: hàng cột giữa phòng cách hành lang đủ xa để không đứng trong vế thang.
            List<double> Phong(double w)
            {
                int n = (int)Math.Ceiling(w / SauPhongToiDa - 1e-9);
                double trong = n == 2 ? Math.Max(Math.Round(w / 2), CotCachHanhLang) : Math.Round(w / n);
                var ds = Enumerable.Repeat(trong, n - 1).ToList(); ds.Add(w - trong * (n - 1));
                return ds;
            }
            bool haiDay = sau >= SauPhongToiThieu;
            var truoc = Phong(haiDay ? sau : rong - hanhLang); truoc.Reverse();
            kq.AddRange(truoc); kq.Add(hanhLang);
            if (haiDay) kq.AddRange(Phong(sau));
            return kq;
        }
        public const string NguonThang = "QCVN 06:2022/BXD: nhà văn phòng (nhóm F4.3) mỗi tầng ≥ 2 lối ra thoát nạn, buồng thang kín có cửa ngăn cháy";
    }

    /// <summary>Bố trí nhà văn phòng đứng riêng trên khung nhiều tầng: thang, phòng, WC, cửa đi, cửa sổ.</summary>
    public sealed partial class BoTriKienTruc
    {
        private const string PathVp = "nhaVanPhong";

        /// <summary>Dải phòng một bên hành lang. Y0–Y1: trục ngoài và trục hành lang theo chiều tăng; Truoc: dải mặt tiền.</summary>
        private sealed record DaiPhong(double Y0, double Y1, double YHanhLang, Mat Mat, bool Truoc)
        {
            /// <summary>Chiều từ hành lang ra tường ngoài.</summary>
            public int Ra => YHanhLang == Y0 ? 1 : -1;
        }
        private double _hl0, _hl1, _longThang;
        private readonly List<DaiPhong> _dai = new();
        private DaiPhong DaiSau => _dai[_dai.Count - 1];

        /// <summary>Tìm nhịp hành lang (nhịp hẹp nhất) và các dải phòng. false: không có nhịp hành lang hợp lệ, đã báo lỗi.</summary>
        private bool ChiaDaiPhong()
        {
            _dai.Clear();
            var doc = _l.TrucDocChinh.Select(t => t.ToaDo).ToList();
            int k = Enumerable.Range(0, doc.Count - 1).OrderBy(i => doc[i + 1] - doc[i]).First();
            double r = doc[k + 1] - doc[k];
            if (doc.Count < 3 || r > QuyTacNhaVanPhong.HanhLangRong)
            {
                _tb.Loi("khoiNha.nhip", $"Nhà văn phòng cần một nhịp hành lang rộng {DinhDang.Met(QuyTacNhaVanPhong.HanhLangHep)} – {DinhDang.Met(QuyTacNhaVanPhong.HanhLangRong)}, ví dụ nhịp 6600 + 2700 + 6600. Nhịp hẹp nhất đang là {DinhDang.Met(r)}.");
                return false;
            }
            _hl0 = doc[k]; _hl1 = doc[k + 1];
            if (k > 0) _dai.Add(new DaiPhong(doc[0], _hl0, _hl0, _mat[0], true));
            if (k < doc.Count - 2) _dai.Add(new DaiPhong(_hl1, doc[doc.Count - 1], _hl1, _mat[1], false));
            return true;
        }

        // ───────────────────────────── buồng thang ─────────────────────────────

        private CauThangKhaiBao Mau(double hoNghi)
        {
            double ve = _ct.NhaVanPhong!.RongVeThang ?? QuyTacNhaVanPhong.RongVeThang;
            return new CauThangKhaiBao
            {
                Loai = LoaiCauThang.HaiVe, VatLieu = VatLieuCauThang.Btct, RongVe = ve,
                GiengThang = QuyTacNhaVanPhong.GiengThang, SauChieuToi = QuyTacNhaVanPhong.SauChieuToi, MoTa = "Thang bộ thoát nạn (buồng thang kín)",
                LanCan = new LanCanKhaiBao { Kieu = KieuLanCan.ThanhDung },
                ChieuNghi = hoNghi > 1 ? new ChieuNghiKhaiBao { Sau = ve + hoNghi } : null,
            };
        }

        /// <summary>Mẫu thang nhà văn phòng cho đợt thang cao <paramref name="h"/>: tầng thấp ít bậc hơn thì chiếu nghỉ sâu hơn, vẫn sát tường ngoài.</summary>
        private CauThangKhaiBao MauThangVanPhong(double h) => Mau(_longThang - KichThuocThang(Mau(0), h).Dai);

        /// <summary>Hai buồng thang vuông góc hành lang, áp hai tường hồi ở dải phía sau: cửa từ hành lang vào chiếu tới, tầng 1 có cửa ra thẳng ngoài nhà ở tường hồi.</summary>
        private void DungThangNhaVanPhong(NhieuTangKhaiBao nt, NhieuTangDinhVi kq)
        {
            if (!ChiaDaiPhong()) return;
            const double V = QuyTacNhieuTang.DayVachThang;
            string p = PathVp;
            var gh = RaSoat.QuyTacRaSoat.MacDinh().Tim("TN-10");
            kq.KhoangCachGioiHan = gh?.So("haiLoiRa") ?? 40;
            kq.CanCuKhoangCach = "QCVN 06:2022, Phụ lục G, nhà nhóm F4";
            kq.CachHaiLoiRa = Math.Sqrt(L * L + B * B) / 2;

            var d = DaiSau;
            double hMax = Enumerable.Range(1, nt.SoTang - 1).Max(t => nt.CaoTang(t));
            var (dai, rong, sDau) = KichThuocThang(Mau(0), hMax);
            double yTrong = d.YHanhLang + d.Ra * V / 2, yNgoai = MatTrongBao(d.Mat);
            double long_ = Math.Abs(yNgoai - yTrong);
            if (dai > long_ + 1)
            {
                _tb.Loi("khoiNha.nhip", $"Dải phòng phía sau sâu {DinhDang.Mm(long_)} không đủ cho buồng thang dài {DinhDang.Mm(dai)} (tầng cao {DinhDang.Mm(hMax)}). Tăng nhịp phòng hoặc giảm chiều cao tầng.");
                return;
            }
            foreach (bool dau in new[] { true, false })
            {
                int hx = dau ? 1 : -1;
                var mh = _mat[dau ? 2 : 3];
                double xHoi = MatTrongBao(mh), xVach = xHoi + hx * (rong + V / 2);
                string ma = dau ? "TN1" : "TN2";
                var u = new Diem2(0, d.Ra); var v = new Diem2(hx, 0);
                // Chiếu nghỉ kéo tới tường ngoài: phần nới thêm tính theo từng tầng ở DungThangNhieuTang.
                _longThang = long_;
                _thangXuong.Add((ma, Mau(0), new Diem2(xHoi, yTrong - d.Ra * sDau), u, v));
                var ngang = _l.TrucNgangChinh.ToList();
                var bt = new BuongThangDinhVi
                {
                    Ma = ma, TrucDau = (dau ? ngang[0] : ngang[ngang.Count - 2]).Ten, X0 = Math.Min(xHoi, xVach + hx * V / 2), X1 = Math.Max(xHoi, xVach + hx * V / 2),
                    Y0 = Math.Min(d.YHanhLang, yNgoai), Y1 = Math.Max(d.YHanhLang, yNgoai), ViTri = $"đầu hồi trục {mh.Truc}",
                };
                kq.Buong.Add(bt);
                // Lỗ sàn: từ mặt trong vách hành lang (vách này đứng trên dầm trục) tới trục ngoài, hết bề dày vách bên.
                foreach (var s in kq.San) s.Lo.Add((dau ? mh.ToaDoTruc : bt.X0, Math.Min(yTrong, d.Mat.ToaDoTruc), dau ? bt.X1 : mh.ToaDoTruc, Math.Max(yTrong, d.Mat.ToaDoTruc), "buồng thang " + ma));

                TuongDinhVi Vach(string mv, Diem2 a, Diem2 b, Diem2 n, string truc)
                {
                    var w = new TuongDinhVi { Ma = mv, Loai = LoaiTuong.VachNgan, Truc = truc, Dau = a, Cuoi = b, PhapTuyenTrong = n, Day = V, VatLieu = VatLieuCat.GachDac, CaoXay = CaoTuong.BuongThang ?? _ct.KhoiNha.CaoDoDinhCot, TangTu = 1, TangDen = nt.SoTang, Nguon = p + " (buồng thang thoát nạn)" };
                    _kq.Tuong.Add(w); return w;
                }
                var vCua = Vach($"VT-{ma}-1", new Diem2(xHoi, d.YHanhLang), new Diem2(xVach + hx * V / 2, d.YHanhLang), u, "");
                Vach($"VT-{ma}-2", new Diem2(xVach, yTrong), new Diem2(xVach, yNgoai), new Diem2(-hx, 0), "");
                double rc = Math.Min(_kt.MauCua.CuaDi.Rong ?? 1200, QuyTacNhaVanPhong.SauChieuToi - 200), hc = _kt.MauCua.CuaDi.Cao ?? 2200;
                double xCua = Lam50((xHoi + xVach) / 2);
                for (int t = 1; t <= nt.SoTang; t++)
                {
                    var c = TaoCua(LoaiCua.CuaThoatHiem, rc, hc, 0, vCua, xCua, t, p + " (cửa buồng thang)", true, HuongMoCua.VaoTrong);
                    c.VatLieu = "Cửa thép chống cháy EI 60, tự đóng"; c.ChiuLua = QuyTacNhieuTang.ChiuLuaCuaThang;
                    c.ViTri = $"{(t > 1 ? $"tầng {t}, " : "")}buồng thang {ma} ({bt.ViTri})";
                }
                // Lối ra ngoài nhà ở chiếu tới tầng 1, trên tường hồi.
                double yRa = yTrong + d.Ra * (QuyTacNhaVanPhong.SauChieuToi / 2);
                if (TuongMat(mh, yRa) is { } wh)
                {
                    var (fa, fb) = KhoangTrong(wh, Math.Min(yTrong, yTrong + d.Ra * 2600), Math.Max(yTrong, yTrong + d.Ra * 2600));
                    double r = Math.Min(rc, LamXuong100(fb - fa));
                    double y = d.Ra > 0 ? fa + r / 2 : fb - r / 2;
                    if (r >= 900 && Math.Abs(y - yTrong) + r / 2 <= QuyTacNhaVanPhong.SauChieuToi + 300)
                    {
                        var c = TaoCua(LoaiCua.CuaThoatHiem, r, hc, 0, wh, y, 1, p + " (lối ra buồng thang)", true, HuongMoCua.RaNgoai);
                        c.VatLieu = "Cửa thép chống cháy EI 60";
                    }
                    else _tb.CanhBao(p, $"Buồng thang {ma}: cột ở đầu hành lang chắn chỗ đặt cửa ra thẳng ngoài nhà ở tầng 1.");
                }
            }
            _tb.ThongTin(p, $"Thang thoát nạn: 2 buồng thang BTCT ở hai đầu hành lang, vế rộng {DinhDang.Mm(Mau(0).RongVe!.Value)}. {QuyTacNhaVanPhong.NguonThang}.");
        }

        // ───────────────────────────── phòng ─────────────────────────────

        /// <summary>Phòng mặc định của một tầng: tên và số bước cột.</summary>
        private static (string Ten, double Buoc)[] PhongMacDinhTang(int tang, int soTang) =>
            tang == 1 ? new[] { ("PHÒNG TIẾP KHÁCH", 1.0), ("PHÒNG KINH DOANH", 1), ("PHÒNG HÀNH CHÍNH", 2), ("KHO HỒ SƠ", 0.5), ("PHÒNG KỸ THUẬT ĐIỆN", 0.5) }
            : tang == soTang ? new[] { ("PHÒNG GIÁM ĐỐC", 1.0), ("PHÒNG PHÓ GIÁM ĐỐC", 1), ("PHÒNG HỌP LỚN", 2), ("PHÒNG KẾ TOÁN", 1), ("PHÒNG TRỢ LÝ", 1) }
            : new[] { ("PHÒNG LÀM VIỆC 1", 3.0), ("PHÒNG LÀM VIỆC 2", 2), ("PHÒNG HỌP", 1), ("PHÒNG LÀM VIỆC 3", 2) };

        private readonly List<PhongDinhVi> _phongVp = new();

        private void DungNhaVanPhong()
        {
            if (!_ct.LaNhaVanPhong) return;
            if (NT is not { } nt || _kq.NhieuTang is not { } kq) { _tb.Loi(PathVp, "Nhà văn phòng riêng cần khai số tầng (khoiNha.nhieuTang.soTang từ 2 trở lên)."); return; }
            if (_ct.KhoiVanPhong != null || _ct.CauTruc.Count > 0) _tb.CanhBao(PathVp, "Nhà văn phòng riêng không dùng khối văn phòng đi kèm xưởng và cầu trục.");
            if (_dai.Count == 0 || kq.Buong.Count < 2) return;
            var kb = _ct.NhaVanPhong!.Phong;
            for (int i = 0; i < kb.Count; i++)
            {
                if (kb[i].Tang < 1 || kb[i].Tang > nt.SoTang) _tb.Loi($"{PathVp}.phong[{i}].tang", $"Tầng {kb[i].Tang} ngoài phạm vi 1 – {nt.SoTang}.");
                if (kb[i].DienTich <= 0) _tb.Loi($"{PathVp}.phong[{i}].dienTich", "Diện tích mong muốn phải lớn hơn 0 (m²).");
                if (string.IsNullOrWhiteSpace(kb[i].Ten)) _tb.Loi($"{PathVp}.phong[{i}].ten", "Chưa nhập tên phòng.");
            }
            var truc = _l.TrucNgangChinh.Select(t => t.ToaDo).ToList();
            double buoc = L / (truc.Count - 1);
            int n = truc.Count - 1;
            for (int t = 1; t <= nt.SoTang; t++)
            {
                // Đoạn còn trống của từng dải, xếp phòng lần lượt: dải mặt tiền rồi dải sau.
                var doan = new List<(DaiPhong D, double A, double B)>();
                // Sảnh giữa nhà; số gian lẻ mà sảnh chẵn gian thì cửa vào vẫn ở gian giữa, sảnh nới sang phải.
                int gian = Math.Min(n, Math.Max(1, _ct.NhaVanPhong!.SoGianSanh ?? (n < 4 ? 1 : 2)));
                int sanh0 = n % 2 == 0 ? (n - gian) / 2 : (n - gian + 1) / 2, sanh1 = sanh0 + gian;
                foreach (var d in _dai)
                {
                    double a = 0, b = L;
                    if (d == DaiSau)
                    {
                        // Sau thang thứ nhất là WC nam, WC nữ.
                        a = kq.Buong[0].X1 - QuyTacNhieuTang.DayVachThang / 2; b = kq.Buong[1].X0 + QuyTacNhieuTang.DayVachThang / 2;
                        double w1 = GanTruc(a + QuyTacNhaVanPhong.RongWc, truc, 700), w2 = GanTruc(w1 + QuyTacNhaVanPhong.RongWc, truc, 700);
                        ThemPhong("WC NAM", t, a, w1, d, true); ThemPhong("WC NỮ", t, w1, w2, d, true);
                        a = w2;
                    }
                    if (t == 1 && d == _dai[0])
                    {
                        double s0 = Math.Max(a, truc[sanh0]), s1 = Math.Min(b, truc[sanh1]);
                        var sanh = ThemPhong("SẢNH - LỄ TÂN", t, s0, s1, d, false); sanh.MoRaHanhLang = true; DatBanLeTan(sanh, d);
                        if (s0 > a + 1500) doan.Add((d, a, s0));
                        if (b > s1 + 1500) doan.Add((d, s1, b));
                    }
                    else doan.Add((d, a, b));
                }
                var rieng = kb.Where(x => x.Tang == t && x.DienTich > 0).Select(x => (x.Ten, Rong: (Func<double, double>)(sau => x.DienTich * 1e6 / sau))).ToList();
                bool macDinh = rieng.Count == 0;
                var ds = new Queue<(string Ten, Func<double, double> Rong)>(macDinh ? PhongMacDinhTang(t, nt.SoTang).Select(x => (x.Ten, (Func<double, double>)(_ => x.Buoc * buoc))) : rieng);
                int soLv = ds.Count(x => x.Ten.StartsWith("PHÒNG LÀM VIỆC", StringComparison.OrdinalIgnoreCase));
                foreach (var (d, a, b) in doan)
                {
                    double x = a;
                    while (b - x > 1500)
                    {
                        string ten; double rong;
                        if (ds.Count > 0) { var (tn, f) = ds.Dequeue(); ten = tn; rong = Math.Max(2400, f(d.Y1 - d.Y0)); }
                        else { ten = $"PHÒNG LÀM VIỆC {++soLv}"; rong = 2 * buoc; }
                        double xe = GanTruc(x + rong, truc, buoc * 0.3);
                        if (xe > b - Math.Min(2400, 0.4 * buoc)) xe = b;
                        // Mẩu còn lại quá hẹp để làm việc thì làm kho.
                        if (xe - x < 3000 && ten.StartsWith("PHÒNG LÀM VIỆC", StringComparison.Ordinal)) { ten = "KHO"; soLv--; }
                        ThemPhong(ten, t, x, xe, d, false);
                        x = xe;
                    }
                }
                if (!macDinh && ds.Count > 0) _tb.CanhBao(PathVp + ".phong", $"Tầng {t} không đủ chỗ cho: {string.Join(", ", ds.Select(x => x.Ten))}. Giảm diện tích phòng hoặc tăng chiều dài nhà.");
                _kq.Phong.Add(new PhongDinhVi { Ten = "HÀNH LANG", Tang = t, X0 = 0, X1 = L, Y0 = _hl0, Y1 = _hl1, LaHanhLang = true });
                VachPhongVp(nt, t);
            }

            PhongDinhVi ThemPhong(string ten, int tang, double a, double b, DaiPhong d, bool wc)
            {
                var r = new PhongDinhVi { Ten = ten, Tang = tang, X0 = a, X1 = b, Y0 = d.Y0, Y1 = d.Y1, LaWc = wc };
                _kq.Phong.Add(r); _phongVp.Add(r); return r;
            }
        }

        /// <summary>Bàn lễ tân quay ra cửa vào, lưng về vách cuối sảnh, sau bàn có lối cho nhân viên.</summary>
        private void DatBanLeTan(PhongDinhVi sanh, DaiPhong d)
        {
            double x1 = Math.Min(sanh.X1, MatTrongBao(_mat[3])), yNgoai = MatTrongBao(d.Mat);
            double sau = Math.Abs(yNgoai - d.YHanhLang), loi = x1 - sanh.X0 < 5000 ? 900 : 1200;
            // Hai đầu bàn chừa lối đi ít nhất 1 m.
            double dai = Math.Min(3600, LamXuong100(sau - 2000));
            if (dai < 1500) return;
            _kq.BanLeTan.Add(new BanLeTanDinhVi { Tang = sanh.Tang, Goc = new Diem2(x1 - QuyTacNhaVanPhong.DayVach / 2 - loi, Lam50((yNgoai + d.YHanhLang) / 2)), Huong = new Diem2(-1, 0), Dai = dai, Phong = sanh.Ten });
        }

        private static double GanTruc(double x, List<double> truc, double bat)
        {
            double g = truc.OrderBy(t => Math.Abs(t - x)).First();
            return Math.Abs(g - x) <= bat ? g : Math.Round(x / 100) * 100;
        }

        private void VachPhongVp(NhieuTangKhaiBao nt, int t)
        {
            const double day = QuyTacNhaVanPhong.DayVach;
            double cao = CaoTuong.VanPhong ?? (t < nt.SoTang ? nt.CaoTang(t) - _kq.NhieuTang!.DaySan : _ct.KhoiNha.CaoDoDinhCot - nt.CaoDoSan(t));
            int so = 0;
            TuongDinhVi Vach(Diem2 a, Diem2 b, string truc)
            {
                var w = new TuongDinhVi { Ma = $"VP-T{t}-{++so}", Loai = LoaiTuong.VachNgan, Truc = truc, Dau = a, Cuoi = b, PhapTuyenTrong = (b - a).DonVi.Xoay90, Day = day, VatLieu = VatLieuCat.GachRong, CaoXay = cao, TangTu = t, TangDen = t, Nguon = PathVp };
                _kq.Tuong.Add(w); return w;
            }
            foreach (var d in _dai)
            {
                var ph = _phongVp.Where(r => r.Tang == t && r.Y0 == d.Y0).OrderBy(r => r.X0).ToList();
                double yNgoai = MatTrongBao(d.Mat);
                string tenHl = _l.TrucDocChinh.First(x => Math.Abs(x.ToaDo - d.YHanhLang) < 1).Ten;
                for (int i = 0; i < ph.Count; i++)
                {
                    var r = ph[i];
                    double x0 = Math.Max(r.X0, MatTrongBao(_mat[2])), x1 = Math.Min(r.X1, MatTrongBao(_mat[3]));
                    if (!r.MoRaHanhLang)
                    {
                        var w = Vach(new Diem2(x0, d.YHanhLang), new Diem2(x1, d.YHanhLang), tenHl);
                        double rong = r.LaWc ? 900 : r.X1 - r.X0 < 4200 ? 1000 : 1600;
                        // Phòng dài có hai cửa ở hai đầu.
                        var tim = r.X1 - r.X0 > 10000 ? new[] { x0 + 1800, x1 - 1800 } : new[] { r.LaWc ? (r.Ten.EndsWith("NAM", StringComparison.Ordinal) ? x1 - 900 : x0 + 900) : (x0 + x1) / 2 };
                        foreach (double s in tim)
                        {
                            var (fa, fb) = KhoangTrong(w, Math.Max(x0 + day, s - 2000), Math.Min(x1 - day, s + 2000));
                            double rc = Math.Min(rong, LamXuong100(fb - fa));
                            if (rc < 700) { _tb.CanhBao(PathVp, $"Tầng {t}: {r.Ten} không có chỗ mở cửa ra hành lang."); continue; }
                            var c = TaoCua(rc >= CuaDinhVi.RongHaiCanh ? LoaiCua.CuaDi2Canh : LoaiCua.CuaDi1Canh, rc, 2200, 0, w, Math.Min(Math.Max(Lam50(s), fa + rc / 2), fb - rc / 2), t, $"{PathVp} (cửa {r.Ten})", true,
                                (r.X1 - r.X0) * (r.Y1 - r.Y0) / 1e6 > QuyTacNhaVanPhong.DienTichCuaMoRa ? HuongMoCua.RaNgoai : HuongMoCua.VaoTrong, phapTuyen: new Diem2(0, d.Ra));
                            c.ViTri = $"{(t > 1 ? $"tầng {t}, " : "")}{r.Ten}";
                        }
                    }
                    if (i + 1 < ph.Count) Vach(new Diem2(r.X1, d.YHanhLang + d.Ra * day / 2), new Diem2(r.X1, yNgoai), _l.TrucNgangChinh.FirstOrDefault(x => Math.Abs(x.ToaDo - r.X1) < 1)?.Ten ?? "");
                }
            }
        }

        // ───────────────────────────── cửa mặt ngoài ─────────────────────────────

        /// <summary>Cửa kính sảnh, cửa sổ từng phòng theo từng gian, cửa sổ chiếu nghỉ thang, cửa sổ hai đầu hành lang.</summary>
        private void DatCuaNhaVanPhong()
        {
            if (NT is not { } nt || _kq.NhieuTang is not { } kq || _phongVp.Count == 0) return;
            const string ng = PathVp + " (cửa sổ)";
            int truoc = _kq.Cua.Count;
            var truc = _l.TrucNgangChinh.Select(t => t.ToaDo).ToList();
            void CuaSo(Mat m, int t, double a, double b, double bau, double cao, double rongMax, double ho, string nguon)
            {
                var w = TuongMat(m, (a + b) / 2); if (w == null) return;
                var (fa, fb) = KhoangTrong(w, a, b);
                double r = Math.Min(_kt.MauCua.CuaSo.Rong ?? rongMax, LamXuong100(fb - fa - 2 * ho));
                cao = Math.Min(cao, DinhCuaToiDa(t, m.TheoX) - bau);
                if (r < 600 || cao < 500) return;
                TaoCua(LoaiCua.CuaSo, r, cao, bau, w, TamO(a, b, fa, fb, r), t, nguon, true);
            }
            var truocKinh = FullKinh ? _phongVp.Where(r => r.MoRaHanhLang).Select(r => _dai.First(x => x.Y0 == r.Y0).Mat).FirstOrDefault() : null;
            foreach (var r in _phongVp)
            {
                var d = _dai.First(x => x.Y0 == r.Y0); bool kin = truocKinh != null && d.Mat == truocKinh;
                for (int i = 0; i + 1 < truc.Count; i++)
                {
                    double a = Math.Max(truc[i], r.X0), b = Math.Min(truc[i + 1], r.X1);
                    if (b - a < 1200) continue;
                    if (r.MoRaHanhLang && Math.Abs((a + b) / 2 - (r.X0 + r.X1) / 2) <= (truc[i + 1] - truc[i]) / 2 + 1 && !_kq.Cua.Any(c => c.LaLoiVao))
                    {
                        var w = TuongMat(d.Mat, (a + b) / 2); if (w == null) continue;
                        var (fa, fb) = KhoangTrong(w, a, b);
                        double dinh = Math.Min(CaoLoiVao, DinhCuaToiDa(1, true)), rk = kin ? OKinhKin(w, a, b).Rong : LamXuong100(fb - fa - 2 * HoKinhTien), rc = Math.Min(RongCuaLoiVao, rk), ben = (rk - rc) / 2 - KheLoiVao;
                        bool coTren = dinh - CaoCuaLoiVao - KheLoiVao >= 500;
                        if (ben < 500) { ben = 0; rk = rc; }
                        CumCuaKinh(w, TamO(a, b, fa, fb, rk), rk, rc, ben, coTren ? CaoCuaLoiVao : Math.Min(dinh, 3000), dinh, coTren, PathVp + " (cửa kính lối vào)");
                        continue;
                    }
                    if (kin && !r.LaWc && TuongMat(d.Mat, (a + b) / 2) is { } wk && OKinhKin(wk, a, b) is { Rong: >= 600 } k)
                        TaoCua(LoaiCua.CuaSo, k.Rong, DinhCuaToiDa(r.Tang, d.Mat.TheoX) - ChanKinhKin, ChanKinhKin, wk, k.Tam, r.Tang, ng + " (vách kính mặt tiền)", true, vatLieu: VatLieuKinhMatTien);
                    else if (r.LaWc) CuaSo(d.Mat, r.Tang, a, b, QuyTacNhaVanPhong.BauCuaSoWc, 600, 1500, 300, ng + " WC");
                    else CuaSo(d.Mat, r.Tang, a, b, QuyTacNhaVanPhong.BauCuaSo, _kt.MauCua.CuaSo.Cao ?? QuyTacNhaVanPhong.CaoCuaSo, 6000, 600, ng);
                }
            }
            for (int t = 1; t <= nt.SoTang; t++)
            {
                foreach (var b in kq.Buong)
                {
                    // Cửa sổ nằm trên chiếu nghỉ, dưới dầm sàn; tầng trên cùng không có chiếu nghỉ.
                    double bau = t < nt.SoTang ? Math.Ceiling((nt.CaoTang(t) / 2 + 500) / 50) * 50 : QuyTacNhaVanPhong.BauCuaSo;
                    // Dầm cao thì hạ bậu cho ô kính vẫn đủ 1,2 m cao, thấp nhất 100 mm trên chiếu nghỉ (có lan can).
                    if (t < nt.SoTang) bau = Math.Max(nt.CaoTang(t) / 2 + 100, Math.Min(bau, DinhCuaToiDa(t, DaiSau.Mat.TheoX) - 1200));
                    CuaSo(DaiSau.Mat, t, b.X0, b.X1, bau, 1200, 2400, 200, PathVp + " (cửa sổ buồng thang)");
                }
                // Hành lang bên giáp tường dọc: cửa sổ từng gian.
                var doc = _hl0 < 1 ? _mat[0] : B - _hl1 < 1 ? _mat[1] : null;
                if (doc != null)
                    for (int i = 0; i + 1 < truc.Count; i++) CuaSo(doc, t, truc[i], truc[i + 1], QuyTacNhaVanPhong.BauCuaSo, _kt.MauCua.CuaSo.Cao ?? QuyTacNhaVanPhong.CaoCuaSo, 6000, 600, ng + " hành lang");
                foreach (var m in new[] { _mat[2], _mat[3] })
                    CuaSo(m, t, _hl0, _hl1, QuyTacNhaVanPhong.BauCuaSo, 1500, 1500, 200, ng + " đầu hành lang");
            }
            _tb.ThongTin("kienTruc.cua", $"Tự bố trí {_kq.Cua.Count - truoc} cửa mặt ngoài: cửa kính ở sảnh, cửa sổ từng phòng, chiếu nghỉ thang và hai đầu hành lang.");
        }
    }
}
