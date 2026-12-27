using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    public sealed partial class BoTriKienTruc
    {
        // Bố cục văn phòng theo hệ (u, v): u dọc hành lang (cạnh dài), v ngang hành lang.
        private bool _vpTheoY;
        private double _u0, _u1, _v0, _v1, _c0, _c1, _uLoiVao;
        private int _dirVao;
        private (double X0, double Y0, double X1, double Y1) _vpRieng;
        private int _daiTrong = -1;

        private Diem2 P(double u, double v) => _vpTheoY ? new Diem2(v, u) : new Diem2(u, v);
        private (double X0, double Y0, double X1, double Y1) R(double ua, double ub, double va, double vb)
        {
            double a = Math.Min(ua, ub), b = Math.Max(ua, ub);
            return _vpTheoY ? (va, a, vb, b) : (a, va, b, vb);
        }

        /// <summary>Bề ngang tối thiểu một phòng WC văn phòng (dọc hành lang), mm.</summary>
        private const double WcRongToiThieu = 2700;

        private void DungVanPhong(KhoiVanPhong vp)
        {
            var (x0, y0, x1, y1) = _kq.VanPhong!.Value;
            var q = _q.VanPhong;
            var tn = vp.TuongNgoai ?? q.TuongNgoai;
            var tt = vp.TuongTrong ?? q.TuongTrong;
            var vung = _kq.VungVanPhong!;
            bool bL = vung.ChungTrai, bR = vung.ChungPhai, bD = vung.ChungDuoi, bT = vung.ChungTren;
            double H = vp.TongChieuCao, h = tn.Day / 2;
            // Ngoài xưởng: văn phòng có tường riêng trên hàng cột sát xưởng (khe lún giữa hai tường), cột không đứng lơ giữa phòng.
            int canhRieng = -1;
            if (vung.NgoaiXuong)
            {
                double lui = vung.LuiHangSatXuong;
                if (bL) { x0 += lui; bL = false; canhRieng = 0; }
                else if (bR) { x1 -= lui; bR = false; canhRieng = 1; }
                else if (bD) { y0 += lui; bD = false; canhRieng = 2; }
                else if (bT) { y1 -= lui; bT = false; canhRieng = 3; }
            }

            // 1. Tường bao khối văn phòng ở các cạnh không trùng tường bao xưởng: tim trên trục, cao hết khối văn phòng.
            void TuongVp(string truc, Diem2 a, Diem2 b, Diem2 n, string ten) => _kq.Tuong.Add(new TuongDinhVi
            {
                Ma = "VP-" + ten, Loai = LoaiTuong.VanPhong, Truc = truc, Dau = a, Cuoi = b, PhapTuyenTrong = n, Day = tn.Day,
                VatLieu = DoiVatLieu(tn.VatLieu), CaoXay = H + (vung.NgoaiXuong ? CaoTuong.ChanMaiVanPhong : 0), TangTu = 1, TangDen = vp.SoTang, Nguon = "khoiVanPhong",
                GiangTuong = Enumerable.Range(1, vp.SoTang).Select(i => Enumerable.Range(1, i).Sum(k => vp.CaoTang(k))).ToList(),
            });
            // Ngoài xưởng: cạnh chung là tường bao xưởng (mép ngoài cách trục bc), tường văn phòng dừng ở mép đó.
            double eD = vung.NgoaiXuong && bD ? bc : 0, eT = vung.NgoaiXuong && bT ? bc : 0, eL = vung.NgoaiXuong && bL ? bc : 0, eR = vung.NgoaiXuong && bR ? bc : 0;
            string TenGan(bool ngang, double c) => (ngang ? vung.TrucNgang : vung.TrucDoc).OrderBy(t => Math.Abs(t.ToaDo - c)).FirstOrDefault()?.Ten ?? "VP";
            string n0 = canhRieng == 0 ? TenGan(true, x0) : vung.TenCanh(0), n1 = canhRieng == 1 ? TenGan(true, x1) : vung.TenCanh(1);
            string n2 = canhRieng == 2 ? TenGan(false, y0) : vung.TenCanh(2), n3 = canhRieng == 3 ? TenGan(false, y1) : vung.TenCanh(3);
            _vpRieng = (x0, y0, x1, y1);
            // Dải phòng phía trong (giáp xưởng): 0 = dải v0, 1 = dải v1, -1 = không có (văn phòng trong xưởng).
            _daiTrong = canhRieng < 0 ? -1 : (canhRieng is 0 or 2) ? 0 : 1;
            if (!bL) TuongVp(n0, new(x0, y0 - (bD ? -eD : h)), new(x0, y1 + (bT ? -eT : h)), new(1, 0), n0);
            if (!bR) TuongVp(n1, new(x1, y0 - (bD ? -eD : h)), new(x1, y1 + (bT ? -eT : h)), new(-1, 0), n1);
            if (!bD) TuongVp(n2, new(x0 - (bL ? -eL : h), y0), new(x1 + (bR ? -eR : h), y0), new(0, 1), n2);
            if (!bT) TuongVp(n3, new(x0 - (bL ? -eL : h), y1), new(x1 + (bR ? -eR : h), y1), new(0, -1), n3);

            // 2. Hành lang giữa chạy theo cạnh dài, mép hành lang đặt trên trục trong (để cột nằm trong vách) nếu có.
            _vpTheoY = (y1 - y0) >= (x1 - x0);
            if (_daiTrong >= 0 && (canhRieng is 0 or 1) != _vpTheoY) _daiTrong = -1; // mặt ghép ở đầu hành lang
            _u0 = _vpTheoY ? y0 : x0; _u1 = _vpTheoY ? y1 : x1; _v0 = _vpTheoY ? x0 : y0; _v1 = _vpTheoY ? x1 : y1;
            double hl = vp.RongHanhLang ?? q.RongHanhLang;
            if (hl < 1200 || hl > _v1 - _v0 - 2000)
            {
                _tb.CanhBao("khoiVanPhong.rongHanhLang", $"Hành lang rộng {DinhDang.Mm(hl)} không hợp với khối văn phòng rộng {DinhDang.Mm(_v1 - _v0)}; dùng 1800 mm.");
                hl = Math.Min(1800, (_v1 - _v0) / 3);
            }
            var trucV = (_vpTheoY ? vung.TrucNgang : vung.TrucDoc).Select(t => t.ToaDo).Where(c => c > _v0 + 2400 && c < _v1 - 2400).ToList();
            var ungVien = trucV.SelectMany(a => new[] { (a, a + hl), (a - hl, a) })
                .Where(c => c.Item1 - _v0 >= 2400 && _v1 - c.Item2 >= 2400)
                .OrderBy(c => Math.Abs((c.Item1 - _v0) - (_v1 - c.Item2))).ToList();
            (_c0, _c1) = ungVien.Count > 0 ? ungVien[0] : (Math.Round(((_v0 + _v1 - hl) / 2) / 100) * 100, Math.Round(((_v0 + _v1 - hl) / 2) / 100) * 100 + hl);

            // 3. Ô thang để trống ở dải sâu hơn, một đầu hành lang; lối vào ở đầu còn lại.
            var thang = vp.Thang ?? q.Thang;
            if (vp.Thang == null)
            {
                // Ô thang theo tiêu chuẩn, vừa đủ: số bậc theo tầng cao nhất (h ≤ 170), b = 300, chiếu nghỉ 1200; chiếu tới tận dụng hành lang (để 600 trong ô).
                double caoMax = Enumerable.Range(1, Math.Max(1, vp.SoTang)).Max(i => vp.CaoTang(i));
                int nBac = (int)Math.Ceiling(caoMax / 170); if (nBac % 2 == 1) nBac++;
                double daiCan = Math.Ceiling(((nBac / 2 - 1) * 300.0 + 1200 + 600) / 100) * 100;
                thang = new ThangKhaiBao { Rong = thang.Rong, Dai = Math.Min(thang.Dai, daiCan), ViTri = thang.ViTri };
            }
            // Văn phòng một tầng không cần thang: chỗ đó để cho phòng.
            bool coThang = vp.SoTang >= 2;
            bool thangCuoi = !string.Equals(thang.ViTri, "Dau", StringComparison.OrdinalIgnoreCase);
            double d1 = _c0 - _v0, d2 = _v1 - _c1;
            int dThang = d1 >= d2 ? 1 : 2;
            double sau = dThang == 1 ? d1 : d2;
            double ls = !coThang ? 0 : sau >= thang.Dai ? thang.Rong : thang.Dai;
            if (coThang && Math.Min(thang.Rong, thang.Dai) > sau)
                _tb.CanhBao("khoiVanPhong.thang", $"Ô thang {DinhDang.Mm(thang.Rong)} × {DinhDang.Mm(thang.Dai)} không vừa dải phòng sâu {DinhDang.Mm(sau)}.");
            double ts0 = thangCuoi ? _u1 - ls : _u0, ts1 = thangCuoi ? _u1 : _u0 + ls;
            var (sv0, sv1) = dThang == 1 ? (_v0, _c0) : (_c1, _v1);
            var rt = R(ts0, ts1, sv0, sv1);
            double huongHl = dThang == 1 ? 1 : -1;
            _kq.OThang.Clear();
            if (coThang) _kq.OThang.Add(new ThangDinhVi { X0 = rt.X0, Y0 = rt.Y0, X1 = rt.X1, Y1 = rt.Y1, TangTu = 1, TangDen = vp.SoTang,
                HuongHanhLang = _vpTheoY ? new Diem2(huongHl, 0) : new Diem2(0, huongHl) });
            _uLoiVao = thangCuoi ? _u0 : _u1;
            _dirVao = thangCuoi ? 1 : -1;

            // 3b. Ô thang thứ hai ở đầu hành lang phía lối vào (dải đối diện nếu đủ sâu) khi tầng trên cần hai lối ra.
            int dThang2 = 0; double ls2 = 0;
            if (CanThangThuHai(vp, ls, Math.Max(d1, d2), _c1 - _c0, out var lyDo))
            {
                // Ưu tiên dải đủ sâu để ô thang quay cạnh ngắn ra hành lang (như ô thang 1); dải đối diện trước, rồi cùng dải.
                int khac = 3 - dThang;
                double Sau(int k) => k == 1 ? d1 : d2;
                dThang2 = new[] { khac, dThang }.Where(k => Sau(k) >= thang.Dai).Concat(new[] { khac, dThang }.Where(k => Sau(k) >= Math.Min(thang.Rong, thang.Dai))).DefaultIfEmpty(dThang).First();
                double sau2 = dThang2 == 1 ? d1 : d2;
                ls2 = sau2 >= thang.Dai ? thang.Rong : thang.Dai;
                double conLai = (_u1 - _u0) - ls2 - (dThang2 == dThang ? ls : 0);
                if (conLai < 3000)
                {
                    _tb.CanhBao("khoiVanPhong.soThang", $"Cần ô thang thứ hai ({lyDo}) nhưng khối văn phòng không đủ dài để đặt ở đầu hành lang đối diện; bố trí thang thoát hiểm ngoài nhà hoặc tăng kích thước văn phòng.");
                    dThang2 = 0; ls2 = 0;
                }
                else
                {
                    double t0 = thangCuoi ? _u0 : _u1 - ls2, t1 = thangCuoi ? _u0 + ls2 : _u1;
                    var (w0, w1) = dThang2 == 1 ? (_v0, _c0) : (_c1, _v1);
                    var r2 = R(t0, t1, w0, w1);
                    double h2 = dThang2 == 1 ? 1 : -1;
                    _kq.OThang.Add(new ThangDinhVi { X0 = r2.X0, Y0 = r2.Y0, X1 = r2.X1, Y1 = r2.Y1, TangTu = 1, TangDen = vp.SoTang,
                        HuongHanhLang = _vpTheoY ? new Diem2(h2, 0) : new Diem2(0, h2) });
                    _tb.ThongTin("khoiVanPhong.soThang", $"Bố trí thêm ô thang thứ hai {DinhDang.Mm(Math.Min(thang.Rong, thang.Dai))} × {DinhDang.Mm(Math.Max(thang.Rong, thang.Dai))} ở đầu hành lang phía lối vào: {lyDo}. Đặt khoiVanPhong.soThang = 1 nếu không muốn.");
                }
            }

            // 4. Phòng từng tầng.
            var ds = vp.Phong.Count > 0 ? vp.Phong : _q.VanPhong.PhongMacDinh.Where(p => p.Tang <= vp.SoTang).ToList();
            if (vp.Phong.Count == 0) _tb.ThongTin("khoiVanPhong.phong", "Chưa khai báo phòng: dùng danh sách phòng mặc định trong cấu hình.");
            for (int i = 0; i < vp.Phong.Count; i++)
            {
                var p = vp.Phong[i];
                if (p.Tang < 1 || p.Tang > vp.SoTang) _tb.Loi($"khoiVanPhong.phong[{i}].tang", $"Tầng {p.Tang} ngoài phạm vi 1 – {vp.SoTang}.");
                if (p.DienTich <= 0) _tb.Loi($"khoiVanPhong.phong[{i}].dienTich", "Diện tích mong muốn phải lớn hơn 0 (m²).");
                if (string.IsNullOrWhiteSpace(p.Ten)) _tb.Loi($"khoiVanPhong.phong[{i}].ten", "Chưa nhập tên phòng.");
            }
            var uTruc = (_vpTheoY ? _kq.VungVanPhong!.TrucDoc : _kq.VungVanPhong!.TrucNgang).Select(t => t.ToaDo).Where(c => c > _u0 + 1 && c < _u1 - 1).ToList();
            double DatU(double u)
            {
                var gan = uTruc.OrderBy(c => Math.Abs(c - u)).ToList();
                return gan.Count > 0 && Math.Abs(gan[0] - u) <= q.BatDinhVaoTrucTrong ? gan[0] : Math.Round(u / 100) * 100;
            }

            for (int t = 1; t <= vp.SoTang; t++)
            {
                var phong = ds.Where(p => p.Tang == t && p.DienTich > 0).ToList();
                double daiDai = _u1 - _u0;
                var dai = new[] { (Va: _v0, Vb: _c0, A: daiDai - (dThang == 1 ? ls : 0) - (dThang2 == 1 ? ls2 : 0), Phong: new List<PhongKhaiBao>()), (Va: _c1, Vb: _v1, A: daiDai - (dThang == 2 ? ls : 0) - (dThang2 == 2 ? ls2 : 0), Phong: new List<PhongKhaiBao>()) };
                double DoDay(int k) => dai[k].Vb - dai[k].Va;
                double TiLe(int k) => dai[k].A <= 0 ? double.MaxValue : dai[k].Phong.Sum(p => p.DienTich) * 1e6 / (dai[k].A * DoDay(k));
                // WC ở góc trong cùng: dải giáp xưởng (nếu có), cuối dải xa lối vào; sảnh ở dải mặt tiền ngoài.
                int kWc = _daiTrong >= 0 ? _daiTrong : dThang - 1;
                foreach (var p in phong.Where(p => p.LaWc)) dai[kWc].Phong.Add(p);
                foreach (var p in phong.Where(p => !p.LaWc))
                {
                    bool sanh = t == 1 && _daiTrong >= 0 && p.Ten.IndexOf("sảnh", StringComparison.OrdinalIgnoreCase) >= 0;
                    dai[sanh ? 1 - _daiTrong : TiLe(0) <= TiLe(1) ? 0 : 1].Phong.Add(p);
                }

                for (int k = 0; k < 2; k++)
                {
                    var (va, vb, A, ph) = dai[k];
                    if (A <= 0) continue;
                    // Dải có ô thang thứ hai: phòng bắt đầu sau ô thang (tính từ đầu lối vào).
                    double off = dThang2 == k + 1 ? ls2 : 0;
                    double sauDai = vb - va;
                    var thuong = ph.Where(p => !p.LaWc).ToList();
                    var wc = ph.Where(p => p.LaWc).ToList();
                    double tong = ph.Sum(p => p.DienTich * 1e6 / sauDai);
                    double heSo = 1;
                    if (tong > A + 1)
                    {
                        heSo = A / tong;
                        _tb.CanhBao("khoiVanPhong.phong", $"Tầng {t}: tổng diện tích các phòng {string.Join(", ", ph.Select(p => p.Ten))} vượt chỗ của dải phòng ({DinhDang.Met(A)} × {DinhDang.Met(sauDai)}); thu nhỏ theo tỷ lệ {heSo:0.00}.");
                    }
                    double U(double w) => _uLoiVao + _dirVao * w;
                    var bienThuong = new List<double> { off };
                    double w0 = off;
                    foreach (var p in thuong) { w0 += p.DienTich * 1e6 / sauDai * heSo; bienThuong.Add(Math.Abs(DatU(U(w0)) - _uLoiVao)); }
                    var bienWc = new List<double> { off + A };
                    double w1 = off + A;
                    // WC: bề ngang dọc hành lang tới 2,7 m (buồng xí 1,2 × 1,5 m + lối đi + chậu rửa) nếu không vượt 25 % diện tích mong muốn; không bóp theo hệ số.
                    foreach (var p in wc) { w1 -= Math.Max(p.DienTich * 1e6 / sauDai * heSo, Math.Min(WcRongToiThieu, 1.25 * p.DienTich * 1e6 / sauDai)); bienWc.Add(Math.Abs(DatU(U(w1)) - _uLoiVao)); }
                    double cuoiThuong = bienThuong[bienThuong.Count - 1], dauWc = bienWc[bienWc.Count - 1];
                    double khe = dauWc - cuoiThuong;
                    if (khe < 1500 - 1e-6)
                    {
                        if (thuong.Count > 0) bienThuong[bienThuong.Count - 1] = dauWc;
                        else if (wc.Count > 0) bienWc[bienWc.Count - 1] = off;
                    }
                    void Them(string ten, double wa, double wb, double dt, bool laWc, bool mo)
                    {
                        var r = R(U(wa), U(wb), va, vb);
                        if (r.X1 - r.X0 < 500 || r.Y1 - r.Y0 < 500) return;
                        _kq.Phong.Add(new PhongDinhVi { Ten = ten, Tang = t, X0 = r.X0, Y0 = r.Y0, X1 = r.X1, Y1 = r.Y1, DienTichMongMuon = dt, LaWc = laWc, MoRaHanhLang = mo });
                    }
                    for (int i = 0; i < thuong.Count; i++) Them(thuong[i].Ten, bienThuong[i], bienThuong[i + 1], thuong[i].DienTich, false, false);
                    for (int i = 0; i < wc.Count; i++) Them(wc[i].Ten, bienWc[i + 1], bienWc[i], wc[i].DienTich, true, false);
                    if (ph.Count == 0) Them(t == 1 ? "Sảnh chung" : "Không gian chung", off, off + A, 0, false, true);
                    else if (khe >= 1500 - 1e-6) Them("Không gian chung", bienThuong[bienThuong.Count - 1], bienWc[bienWc.Count - 1], 0, false, false);
                }
                var hlR = R(_u0, _u1, _c0, _c1);
                _kq.Phong.Add(new PhongDinhVi { Ten = "Hành lang", Tang = t, X0 = hlR.X0, Y0 = hlR.Y0, X1 = hlR.X1, Y1 = hlR.Y1, LaHanhLang = true });

                // 5. Vách: gộp cạnh các phòng (trừ cạnh trên ranh văn phòng, cạnh mở ra hành lang).
                var canh = new List<(bool Doc, double C, double A, double B)>();
                foreach (var r in _kq.Phong.Where(p => p.Tang == t && !p.LaHanhLang))
                {
                    bool keHl(double c, bool docTheoY) => _vpTheoY == docTheoY && (Math.Abs(c - _c0) < 1 || Math.Abs(c - _c1) < 1);
                    void C(bool doc, double c, double a, double b)
                    {
                        if (doc && (Math.Abs(c - x0) < 1 || Math.Abs(c - x1) < 1)) return;
                        if (!doc && (Math.Abs(c - y0) < 1 || Math.Abs(c - y1) < 1)) return;
                        if (r.MoRaHanhLang && keHl(c, doc)) return;
                        canh.Add((doc, c, a, b));
                    }
                    C(true, r.X0, r.Y0, r.Y1); C(true, r.X1, r.Y0, r.Y1); C(false, r.Y0, r.X0, r.X1); C(false, r.Y1, r.X0, r.X1);
                }
                int dem = 0;
                foreach (var g in canh.GroupBy(c => (c.Doc, Math.Round(c.C))))
                {
                    var doan = new List<(double A, double B)>();
                    foreach (var c in g.OrderBy(c => c.A))
                    {
                        if (doan.Count > 0 && c.A <= doan[doan.Count - 1].B + 1) doan[doan.Count - 1] = (doan[doan.Count - 1].A, Math.Max(doan[doan.Count - 1].B, c.B));
                        else doan.Add((c.A, c.B));
                    }
                    string truc = (g.Key.Doc ? _l.TrucNgang : _l.TrucDoc).FirstOrDefault(x => Math.Abs(x.ToaDo - g.Key.Item2) < 1)?.Ten ?? "";
                    foreach (var (a, b) in doan)
                    {
                        var d = g.Key.Doc ? new Diem2(g.Key.Item2, a) : new Diem2(a, g.Key.Item2);
                        var c = g.Key.Doc ? new Diem2(g.Key.Item2, b) : new Diem2(b, g.Key.Item2);
                        _kq.Tuong.Add(new TuongDinhVi
                        {
                            Ma = $"VP-T{t}-{++dem}", Loai = LoaiTuong.VachNgan, Truc = truc, Dau = d, Cuoi = c, PhapTuyenTrong = (c - d).DonVi.Xoay90,
                            Day = tt.Day, VatLieu = DoiVatLieu(tt.VatLieu), CaoXay = CaoTuong.VanPhong ?? CaoToiDaySan(_ct, t, true, _q.CauThang.MacDinh.DaySanVanPhong), TangTu = t, TangDen = t, Nguon = "khoiVanPhong (tự bố trí)",
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Có cần ô thang thứ hai không: tầng trên phải có hai lối ra khi diện tích / số người vượt ngưỡng một lối ra (TN-09, QCVN 06:2022 3.2.6),
        /// hoặc khi khoảng cách thoát nạn ước tính tới một thang vượt giới hạn "một lối ra" (TN-10). Ước tính lấy cận trên:
        /// chiều dài hành lang từ ô thang đến đầu kia + chiều sâu dải phòng + bề rộng hành lang (đường đi qua cửa phòng rồi theo hành lang).
        /// </summary>
        private bool CanThangThuHai(KhoiVanPhong vp, double ls, double sauDai, double hl, out string lyDo)
        {
            lyDo = "";
            if (vp.SoTang < 2) return false;
            if (vp.SoThang is int n)
            {
                if (n < 1 || n > 2) _tb.CanhBao("khoiVanPhong.soThang", $"Số ô thang {n} không hỗ trợ (chỉ 1 hoặc 2); dùng {(n > 2 ? 2 : 1)}.");
                lyDo = "theo khai báo khoiVanPhong.soThang";
                return n >= 2;
            }
            if (!_q.VanPhong.TuDongThangThuHai) return false;
            var qrs = RaSoat.QuyTacRaSoat.MacDinh();
            var (x0, y0, x1, y1) = _kq.VanPhong!.Value;
            double dt = (x1 - x0) * (y1 - y0) / 1e6;
            int nguoi = _ct.RaSoat?.SoNguoiVanPhongMoiTang ?? (int)Math.Ceiling(dt / qrs.MacDinhCongTrinh.DienTichMoiNguoiVanPhong - 1e-9);
            var ly = new List<string>();
            if (qrs.Tim("TN-09") is { Bat: true } q9 && (dt > q9.So("dienTichMotLoiRa") || nguoi > q9.So("soNguoiMotLoiRa")))
                ly.Add($"tầng {S(dt, "0")} m², {nguoi} người vượt ngưỡng một lối ra ({S(q9.So("dienTichMotLoiRa"), "0")} m² / {S(q9.So("soNguoiMotLoiRa"), "0")} người, QCVN 06:2022 3.2.6)");
            double d = ((_u1 - _u0) - ls + sauDai + hl) / 1000;
            if (qrs.Tim("TN-10") is { Bat: true } q10 && d > q10.So("motLoiRa"))
                ly.Add($"quãng thoát nạn tới một thang ước tính {S(d, "0.#")} m > {S(q10.So("motLoiRa"), "0")} m (QCVN 06:2022 3.3.2)");
            lyDo = string.Join("; ", ly);
            return ly.Count > 0;
        }

        /// <summary>Cửa văn phòng: cửa chính tầng 1 ở đầu hành lang, cửa từng phòng ra hành lang, cửa sổ ở cạnh phòng giáp ngoài nhà.</summary>
        private void DatCuaVanPhong(KhoiVanPhong vp)
        {
            var q = _q.VanPhong;
            var (x0, y0, x1, y1) = _kq.VanPhong!.Value;
            double nuaVach = (vp.TuongTrong ?? q.TuongTrong).Day / 2;
            const string nguon = "khoiVanPhong (tự bố trí)";
            var vung = _kq.VungVanPhong!;
            bool LaNgoaiNha(Diem2 p) => vung.LaMatNgoai(p.X, p.Y, L, B);

            // Cửa chính mặt tiền (tầng 1): cửa kính 2 cánh ở giữa sảnh, mặt ngoài dải phòng mặt tiền, có tam cấp.
            var danhRieng = new List<(TuongDinhVi W, double A, double B)>();
            _kq.TamCap.Clear();
            if (_daiTrong >= 0)
            {
                var sanh = _kq.Phong.Where(p => p.Tang == 1 && !p.LaHanhLang && p.Ten.IndexOf("sảnh", StringComparison.OrdinalIgnoreCase) >= 0).FirstOrDefault()
                    ?? _kq.Phong.Where(p => p.Tang == 1 && !p.LaHanhLang && !p.LaWc).OrderBy(p => Math.Abs((_vpTheoY ? p.Y0 : p.X0) - _uLoiVao)).FirstOrDefault();
                if (sanh != null)
                {
                    double ua = _vpTheoY ? sanh.Y0 : sanh.X0, ub = _vpTheoY ? sanh.Y1 : sanh.X1;
                    double vNgoai = _daiTrong == 0 ? _v1 : _v0;
                    var p = P((ua + ub) / 2, vNgoai);
                    var w = TimTuong(x => x.Loai is LoaiTuong.BaoChe or LoaiTuong.VanPhong && x.Ngang == !_vpTheoY, p, 1);
                    if (w != null && LaNgoaiNha(p))
                    {
                        var (fa, fb) = KhoangTrong(w, ua + nuaVach + 150, ub - nuaVach - 150);
                        double r = Math.Min(Math.Max(q.CuaChinh.Rong, 1800), LamXuong100(fb - fa));
                        if (r >= 1200)
                        {
                            double sc = Lam50((fa + fb) / 2);
                            var c = TaoCua(LoaiCua.CuaDi2Canh, r, q.CuaChinh.Cao, 0, w, sc, 1, nguon + NguonCuaChinhVp, true, HuongMoCua.RaNgoai,
                                vatLieu: "Cửa đi kính 2 cánh khung nhôm, kính cường lực 10 mm");
                            danhRieng.Add((w, sc - r / 2 - 250, sc + r / 2 + 250));
                            var nRa = w.PhapTuyenTrong * -1;
                            var tamMat = c.Tam + nRa * (w.Day / 2);
                            var doc = w.Huong;
                            var tc = new TamCapDinhVi { HuongLen = w.PhapTuyenTrong, Cua = c };
                            double nua = r / 2 + 600, sauTc = tc.SauChieuNghi + tc.SoBac * tc.RongBac;
                            tc.Bien.AddRange(new[] { tamMat - doc * nua, tamMat + doc * nua, tamMat + doc * nua + nRa * sauTc, tamMat - doc * nua + nRa * sauTc });
                            _kq.TamCap.Add(tc);
                        }
                    }
                }
            }
            IEnumerable<(double A, double B)> TruDanhRieng(TuongDinhVi w, double a, double b, int tang)
            {
                var ds = new List<(double A, double B)> { (a, b) };
                foreach (var (dw, da, db) in danhRieng.Where(x => x.W == w && tang == 1))
                    ds = ds.SelectMany(k => da >= k.B || db <= k.A ? new[] { k } : new[] { (k.A, Math.Min(k.B, da)), (Math.Max(k.A, db), k.B) }).Where(k => k.Item2 - k.Item1 > 1).ToList();
                return ds;
            }

            for (int t = 1; t <= vp.SoTang; t++)
            {
                // Đầu hành lang: cửa chính (tầng 1) hoặc cửa sổ.
                foreach (var uDau in new[] { _uLoiVao, _uLoiVao == _u0 ? _u1 : _u0 })
                {
                    var p = P(uDau, (_c0 + _c1) / 2);
                    var w = TimTuong(x => x.Loai is LoaiTuong.BaoChe or LoaiTuong.VanPhong && x.Ngang == _vpTheoY, p, t);
                    if (w == null) continue;
                    var (fa, fb) = KhoangTrong(w, _c0 + nuaVach, _c1 - nuaVach);
                    bool cuaChinh = t == 1 && uDau == _uLoiVao;
                    if (!cuaChinh && !LaNgoaiNha(p)) continue;
                    var kt = cuaChinh ? q.CuaChinh : q.CuaSo;
                    double r = Math.Min(kt.Rong, LamXuong100(fb - fa));
                    if (r < _q.BoTriCuaTuDong.RongToiThieu) continue;
                    TaoCua(cuaChinh ? LoaiCua.CuaDi2Canh : LoaiCua.CuaSo, r, kt.Cao, cuaChinh ? 0 : kt.CaoDoBau, w, Lam50((fa + fb) / 2), t, nguon, true,
                        cuaChinh ? HuongMoCua.RaNgoai : HuongMoCua.VaoTrong);
                }

                foreach (var r in _kq.Phong.Where(p => p.Tang == t && !p.LaHanhLang).ToList())
                {
                    double ua = _vpTheoY ? r.Y0 : r.X0, ub = _vpTheoY ? r.Y1 : r.X1;
                    double va = _vpTheoY ? r.X0 : r.Y0, vb = _vpTheoY ? r.X1 : r.Y1;
                    // Cửa đi ra hành lang.
                    if (!r.MoRaHanhLang)
                    {
                        double vHl = Math.Abs(vb - _c0) < 1 ? _c0 : Math.Abs(va - _c1) < 1 ? _c1 : double.NaN;
                        if (!double.IsNaN(vHl))
                        {
                            var p = P((ua + ub) / 2, vHl);
                            var w = TimTuong(x => x.Loai == LoaiTuong.VachNgan && x.Ngang == !_vpTheoY, p, t);
                            if (w != null)
                            {
                                var kt = r.LaWc ? q.CuaWc : q.CuaPhong;
                                var (fa, fb) = KhoangTrong(w, ua + nuaVach + 100, ub - nuaVach - 100);
                                if (fb - fa >= kt.Rong)
                                {
                                    var huongPhong = (r.Tam - p).DonVi;
                                    var n = _vpTheoY ? new Diem2(Math.Sign(huongPhong.X), 0) : new Diem2(0, Math.Sign(huongPhong.Y));
                                    TaoCua(LoaiCua.CuaDi1Canh, kt.Rong, kt.Cao, 0, w, Lam50((fa + fb) / 2), t, nguon, true, phapTuyen: n);
                                }
                                else _tb.CanhBao("khoiVanPhong.phong", $"Tầng {t}, phòng {r.Ten}: không đủ chỗ đặt cửa {DinhDang.Mm(kt.Rong)} ra hành lang (vướng cột).");
                            }
                        }
                    }
                    // Cửa sổ ở các cạnh giáp ngoài nhà.
                    var canh = new List<(Diem2 A, Diem2 B)>
                    {
                        (new(r.X0, r.Y0), new(r.X1, r.Y0)), (new(r.X0, r.Y1), new(r.X1, r.Y1)),
                        (new(r.X0, r.Y0), new(r.X0, r.Y1)), (new(r.X1, r.Y0), new(r.X1, r.Y1)),
                    };
                    foreach (var (a, b) in canh)
                    {
                        var giua = (a + b) * 0.5;
                        if (!LaNgoaiNha(giua)) continue;
                        bool ngang = Math.Abs(a.Y - b.Y) < 1;
                        var w = TimTuong(x => x.Loai is LoaiTuong.BaoChe or LoaiTuong.VanPhong && x.Ngang == ngang, giua, t);
                        if (w == null) continue;
                        double sa = ngang ? a.X : a.Y, sb = ngang ? b.X : b.Y, dai = sb - sa;
                        if (vp.VachKinhMatTien)
                        {
                            // Vách kính mặt tiền: kín mặt phòng giữa các cột, mỗi tấm ≤ 6 m, từ cao 100 tới dưới dầm tầng.
                            double cao = Math.Max(1800, vp.CaoTang(t) - 800);
                            foreach (var (pa, pb) in TruDanhRieng(w, sa, sb, t))
                            {
                            double pd = pb - pa;
                            int m = Math.Max(1, (int)Math.Ceiling(pd / 6000 - 1e-9));
                            for (int k = 0; k < m; k++)
                            {
                                double ka = pa + pd * k / m, kb = pa + pd * (k + 1) / m;
                                var (fa, fb) = KhoangTrong(w, ka + 150, kb - 150);
                                double rr = LamXuong100(fb - fa);
                                if (rr < 1200) continue;
                                var c = TaoCua(LoaiCua.CuaSo, rr, cao, 100, w, Lam50((fa + fb) / 2), t, nguon + " (vách kính mặt tiền)", true);
                                c.VatLieu = "Vách kính mặt dựng khung nhôm, kính an toàn 8,38 mm";
                            }
                            }
                            continue;
                        }
                        foreach (var (pa, pb) in TruDanhRieng(w, sa, sb, t))
                        {
                        double pd = pb - pa;
                        int n = Math.Max(1, (int)Math.Floor(pd / 4500));
                        for (int k = 0; k < n; k++)
                        {
                            double ka = pa + pd * k / n, kb = pa + pd * (k + 1) / n;
                            var (fa, fb) = KhoangTrong(w, ka + 300, kb - 300);
                            double rr = Math.Min(q.CuaSo.Rong, LamXuong100(fb - fa));
                            if (rr < _q.BoTriCuaTuDong.RongToiThieu) continue;
                            TaoCua(LoaiCua.CuaSo, rr, q.CuaSo.Cao, q.CuaSo.CaoDoBau, w, Lam50((fa + fb) / 2), t, nguon, true);
                        }
                        }
                    }
                }
            }
        }

        /// <summary>Diện tích thông thuỷ: trừ phần tường lấn vào phòng ở bốn cạnh.</summary>
        /// <summary>Hình chữ nhật thông thuỷ của phòng (mặt trong các tường bao quanh).</summary>
        public static (double X0, double Y0, double X1, double Y1) LongThongThuy(PhongDinhVi r, IEnumerable<TuongDinhVi> tuong)
        {
            var ds = tuong.Where(w => w.CoTang(r.Tang) && !w.LaHopKyThuat).ToList();
            double Lan(bool doc, double c, double a, double b, int huong)
            {
                double max = 0;
                foreach (var w in ds)
                {
                    if (w.Ngang == doc) continue; // vách dọc (theo Y) không phải Ngang
                    double tim = doc ? w.Dau.X : w.Dau.Y;
                    if (Math.Abs(tim - c) > w.Day / 2 + 400) continue;
                    double wa = doc ? Math.Min(w.Dau.Y, w.Cuoi.Y) : Math.Min(w.Dau.X, w.Cuoi.X);
                    double wb = doc ? Math.Max(w.Dau.Y, w.Cuoi.Y) : Math.Max(w.Dau.X, w.Cuoi.X);
                    if (Math.Min(b, wb) - Math.Max(a, wa) < 1) continue;
                    double mat = tim + huong * w.Day / 2; // mặt tường phía trong phòng
                    max = Math.Max(max, (mat - c) * huong);
                }
                return max;
            }
            double oT = Lan(true, r.X0, r.Y0, r.Y1, 1), oP = Lan(true, r.X1, r.Y0, r.Y1, -1);
            double oD = Lan(false, r.Y0, r.X0, r.X1, 1), oTr = Lan(false, r.Y1, r.X0, r.X1, -1);
            return (r.X0 + oT, r.Y0 + oD, r.X1 - oP, r.Y1 - oTr);
        }

        public static double DienTichThongThuy(PhongDinhVi r, IEnumerable<TuongDinhVi> tuong)
        {
            var (x0, y0, x1, y1) = LongThongThuy(r, tuong);
            return Math.Max(0, (x1 - x0) * (y1 - y0) / 1e6 - (r.ThietBiWc?.DienTichHopKt ?? 0));
        }

        private void TinhDienTichPhong()
        {
            foreach (var r in _kq.Phong)
            {
                r.DienTich = DienTichThongThuy(r, _kq.Tuong);
                if (r.DienTichMongMuon > 0)
                {
                    double lech = (r.DienTich - r.DienTichMongMuon) / r.DienTichMongMuon;
                    string So(double v, string f) => v.ToString(f, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                    string nd = $"Tầng {r.Tang}, phòng {r.Ten}: diện tích thông thuỷ {So(r.DienTich, "0.0")} m², mong muốn {So(r.DienTichMongMuon, "0.#")} m² (lệch {So(lech * 100, "+0;-0;0")}%).";
                    if (Math.Abs(lech) > _q.VanPhong.LechDienTichCanhBao) _tb.CanhBao("khoiVanPhong.phong", nd);
                    else _tb.ThongTin("khoiVanPhong.phong", nd);
                }
            }
        }
    }
}
