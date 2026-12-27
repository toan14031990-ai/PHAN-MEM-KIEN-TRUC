using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Lối vào từ trên cao cho lực lượng chữa cháy, QCVN 06:2022/BXD mục 6.3: mỗi 20 m bãi đỗ xe chữa cháy một vị trí, tim hai lối liên tiếp cách nhau không quá 20 m, ở mọi tầng trên tầng 1.
    /// Lấy cửa sổ sẵn có, chỗ quá thưa thì mở thêm cửa sổ. Ô giữa của các cửa sổ này là cánh mở quay, mở được từ trong và ngoài.</summary>
    public sealed partial class BoTriKienTruc
    {
        public const string VatLieuLoiVaoTrenCao = "Cửa sổ nhôm kính, ô giữa cánh mở quay làm lối vào từ trên cao cho chữa cháy";
        /// <summary>Cùng tiền tố với <see cref="VatLieuKinhMatTien"/> nên vẽ cùng kiểu vách kính.</summary>
        public const string VatLieuKinhLoiVaoTrenCao = "Vách kính mặt tiền khung nhôm, kính an toàn 8,38 mm, có cánh mở quay làm lối vào từ trên cao cho chữa cháy";
        /// <summary>Khoảng cách tối đa giữa tim hai lối liên tiếp (6.3.5), mm.</summary>
        private const double CachLoiVaoTrenCao = 20000;
        /// <summary>Bậu 1000 cộng khung 50: mép dưới lối vào cách sàn 1050, quy chuẩn cho tối đa 1100 (6.3.4). Cửa sổ rộng từ 2000 thì ô giữa thông thuỷ trên 850, cao từ 1700 thì ô giữa cao từ 1000.</summary>
        private const double BauLoiVaoTrenCao = 1000, CaoLoiVaoTrenCao = 2100, CaoLoiVaoToiThieu = 1700, RongLoiVaoTrenCao = 2000, RongLoiVaoHep = 1200;

        /// <summary>Số đoạn tường (theo mặt và tầng) chưa đạt khoảng cách 20 m, để bước xếp khu vệ sinh so các phương án.</summary>
        private int _loiVaoThua;

        private void LoiVaoTuTrenCao()
        {
            var nt = NT; if (nt == null) return;
            var ra = HuongMatTien.Ra(_kq, 0, 0, L, B); var uy = ra * -1; var ux = new Diem2(uy.Y, -uy.X);
            double canhX = L + 2 * bc, canhY = B + 2 * bc, rong = Math.Abs(ux.X) > 0.5 ? canhX : canhY, sau = Math.Abs(ux.X) > 0.5 ? canhY : canhX;
            double can = BaiDoXeChuaChay.ChieuDai(canhX * canhY * Math.Max(3000, _kq.Mai.DinhMai) / 1e9, 2 * (canhX + canhY) / 1000) * 1000;
            if (_ct.LaNhaVanPhong) { LoiVaoTuTrenCaoVanPhong(nt, ux, uy, rong, sau, canhX, canhY); return; }
            var bai = BaiDoXeChuaChay.Chia(can, rong, sau); int so = 0, moi = 0; var thua = new List<string>();
            // Bãi hông tính từ góc trước vào trong, bãi sau từ trái sang phải như trên sân đường.
            foreach (var (n, doc, dai) in new[] { (ux, uy, bai.Phai), (ux * -1, uy, bai.Trai), (uy, ux, bai.Sau) })
            {
                if (dai <= 0) continue;
                var m = _mat.First(x => x.N.Nhan(n) < -0.9); bool thuan = doc.X + doc.Y > 0; double goc = thuan ? -bc : (m.TheoX ? L : B) + bc;
                double S(double t) => goc + (thuan ? t : -t);
                for (int t = 2; t <= nt.SoTang; t++)
                {
                    var ung = UngVienLoiVao(m, S, dai, t); if (ung.Count == 0) { thua.Add($"{m.Truc} tầng {t}"); continue; }
                    var chon = ChonLoiVao(ung, dai); var moc = chon.Select(i => ung[i].T).ToList();
                    double thuaNhat = moc.Zip(moc.Skip(1), (a, b) => b - a).Concat(new[] { moc[0], dai - moc[moc.Count - 1] }).Max();
                    if (thuaNhat > CachLoiVaoTrenCao + 1) thua.Add(string.Format(System.Globalization.CultureInfo.GetCultureInfo("vi-VN"), "{0} tầng {1} (chỗ xa nhất {2:0.0} m)", m.Truc, t, thuaNhat / 1000));
                    foreach (int i in chon)
                    {
                        so++; var c = ung[i].Cua;
                        if (c == null) { c = TaoCua(LoaiCua.CuaSo, ung[i].Rong, CaoLoiVaoTren(t, m), BauLoiVaoTrenCao, TuongMat(m, S(ung[i].T))!, S(ung[i].T), t, "kienTruc.cua (lối vào từ trên cao)", true); moi++; }
                        else if (c.CaoDoBau > BauLoiVaoTrenCao) { c.Cao += c.CaoDoBau - BauLoiVaoTrenCao; c.CaoDoBau = BauLoiVaoTrenCao; }
                        c.VatLieu = VatLieuLoiVaoTrenCao;
                    }
                }
            }
            _loiVaoThua = thua.Count;
            if (so > 0) _tb.ThongTin("kienTruc.cua", $"Lối vào từ trên cao cho chữa cháy (QCVN 06:2022/BXD, 6.3): {so} ô cửa sổ ở tầng 2 đến tầng {nt.SoTang}, trong đó {moi} ô mở thêm; bố trí theo bãi đỗ xe chữa cháy dài {(bai.Phai + bai.Trai + bai.Sau) / 1000:0} m.");
            if (thua.Count > 0) _tb.CanhBao("kienTruc.cua", $"Trục {string.Join(", ", thua)}: buồng thang, khu vệ sinh, giằng cột hoặc dốc xe chiếm chỗ nên chưa đặt được lối vào từ trên cao cách nhau không quá 20 m (QCVN 06:2022/BXD, 6.3.5). Cần dời các khu này hoặc thống nhất phương án khác với cơ quan PCCC.");
        }

        /// <summary>Nhà văn phòng (nhóm F4.3): chỉ bắt buộc khi chiều cao PCCC trên 15 m, nhà thấp hơn vẫn bố trí và ghi rõ. Dùng cửa sổ, ô vách kính sẵn có, mặt tiền trước.</summary>
        private void LoiVaoTuTrenCaoVanPhong(NhieuTangKhaiBao nt, Diem2 ux, Diem2 uy, double rong, double sau, double canhX, double canhY)
        {
            // Chiều cao PCCC (1.4.9): từ mặt đường tới mép dưới lỗ cửa cao nhất trên tường ngoài tầng trên cùng.
            var tren = _kq.Cua.Where(c => c.Tang == nt.SoTang && c.Tuong?.Loai == LoaiTuong.BaoChe).ToList();
            double caoPccc = nt.CaoDoSan(nt.SoTang) + (tren.Count > 0 ? tren.Max(c => c.CaoDoBau) : (_ct.KhoiNha.CaoDoDinhCot - nt.CaoDoSan(nt.SoTang)) / 2) - (_kt.Nen?.CotNgoaiNha ?? _q.NenNgoaiNha.CotNgoaiNha);
            bool batBuoc = caoPccc > BaiDoXeChuaChay.CaoBatBuocF4;
            double can = BaiDoXeChuaChay.ChieuDaiF4(canhX * canhY / 1e6, 2 * (canhX + canhY) / 1000) * 1000;
            double gocNgang = ux.X + ux.Y > 0 ? -bc : (Math.Abs(ux.X) > 0.5 ? L : B) + bc;
            double vao = _kq.GopLoiVao() is { } lv ? Math.Abs((Math.Abs(ux.X) > 0.5 ? lv.Tam.X : lv.Tam.Y) - gocNgang) : rong / 2;
            var bai = BaiDoXeChuaChay.ChiaVanPhong(can, rong, sau, vao); int so = 0; var thua = new List<string>();
            foreach (var (n, doc, tu, dai) in new[] { (uy * -1, ux, bai.TruocTu, bai.Truoc), (ux, uy, 0.0, bai.Phai), (ux * -1, uy, 0.0, bai.Trai), (uy, ux, 0.0, bai.Sau) })
            {
                if (dai <= 0) continue;
                var m = _mat.First(x => x.N.Nhan(n) < -0.9); bool thuan = doc.X + doc.Y > 0; double goc = thuan ? -bc : (m.TheoX ? L : B) + bc;
                double T(double s) => (thuan ? s - goc : goc - s) - tu;
                for (int t = 2; t <= nt.SoTang; t++)
                {
                    var ung = CuaDuLon(m, t).Select(c => (T: T(DocTuong(c.Tuong!, c.Tam)), c.Rong, Cua: (CuaDinhVi?)c)).Where(q => q.T >= 0 && q.T <= dai).OrderBy(q => q.T).ToList();
                    if (ung.Count == 0) { thua.Add($"{m.Truc} tầng {t}"); continue; }
                    var chon = ChonLoiVao(ung, dai);
                    if (chon.Zip(chon.Skip(1), (a, b) => ung[b].T - ung[a].T).Concat(new[] { ung[chon[0]].T, dai - ung[chon[chon.Count - 1]].T }).Max() > CachLoiVaoTrenCao + 1) thua.Add($"{m.Truc} tầng {t}");
                    foreach (int i in chon) { var c = ung[i].Cua!; c.VatLieu = LoiVaoTrenCao.LaVachKinh(c.VatLieu) ? VatLieuKinhLoiVaoTrenCao : VatLieuLoiVaoTrenCao; so++; }
                }
            }
            string cao = string.Format(System.Globalization.CultureInfo.GetCultureInfo("vi-VN"), "{0:0.0} m", caoPccc / 1000);
            if (so > 0) _tb.ThongTin("kienTruc.cua", $"Lối vào từ trên cao cho chữa cháy: {so} ô mở quay ở tầng 2 đến tầng {nt.SoTang}. Nhà văn phòng nhóm F4.3, chiều cao PCCC {cao}: " + (batBuoc
                ? "trên 15 m nên bắt buộc có bãi đỗ xe chữa cháy (QCVN 06:2022/BXD, 6.2.2.3) và lối vào từ trên cao (6.3.5)."
                : "không quá 15 m nên QCVN 06:2022/BXD không bắt buộc bãi đỗ xe chữa cháy (6.2.2.1) và lối vào từ trên cao (6.3.5), bố trí thêm cho an toàn."));
            if (batBuoc && thua.Count > 0) _tb.CanhBao("kienTruc.cua", $"Trục {string.Join(", ", thua)}: buồng thang, khu vệ sinh, giằng cột hoặc cửa sổ nhỏ nên chưa có lối vào từ trên cao cách nhau không quá 20 m (QCVN 06:2022/BXD, 6.3.5). Cần dời các khu này hoặc thống nhất phương án khác với cơ quan PCCC.");

            // Cửa sổ, ô vách kính đủ lớn, mở vào phòng hoặc hành lang: không ở buồng thang, khu vệ sinh (6.3.2), không ở khoảng có giằng cột.
            List<CuaDinhVi> CuaDuLon(Mat m, int tang)
            {
                var truc = _l.TrucNgangChinh.Select(q => q.ToaDo).ToList();
                var giang = m.TheoX ? KetCau.DungKetCau.ChiSoKhoangGiang(_ct.KetCau?.KhoangGiang, truc, _khe, _q, null).Select(i => (A: truc[i], B: truc[i + 1])).ToList() : new List<(double A, double B)>();
                return _kq.Cua.Where(c =>
                {
                    if (c.Tang != tang || !c.TuDong || c.Loai != LoaiCua.CuaSo || c.LaLoiVao || c.Tuong is not { Loai: LoaiTuong.BaoChe } w || w.Truc != m.Truc) return false;
                    if (c.VatLieu != _q.VatLieuCua(LoaiCua.CuaSo) && c.VatLieu != VatLieuKinhMatTien || !LoiVaoTrenCao.DatKichThuoc(c.CaoDoBau, c.Rong, c.Cao, LoiVaoTrenCao.LaVachKinh(c.VatLieu))) return false;
                    double s = DocTuong(w, c.Tam); var trong = c.Tam + c.PhapTuyenTrong * 1000;
                    return !VuongBuongThang(m, s - c.Rong / 2, s + c.Rong / 2) && !giang.Any(g => s > g.A && s < g.B)
                        && !_phongVp.Any(r => r.LaWc && r.Tang == tang && trong.X > r.X0 && trong.X < r.X1 && trong.Y > r.Y0 && trong.Y < r.Y1);
                }).ToList();
            }
        }

        private double CaoLoiVaoTren(int tang, Mat m) => Math.Min(CaoLoiVaoTrenCao, DinhCuaToiDa(tang, m.TheoX) - BauLoiVaoTrenCao);

        /// <summary>Các chỗ làm được lối vào ở một tầng, T là khoảng cách từ đầu bãi: cửa sổ tự bố trí đủ lớn (Cua khác null) và đoạn tường trống giữa hai cột.</summary>
        private List<(double T, double Rong, CuaDinhVi? Cua)> UngVienLoiVao(Mat m, Func<double, double> S, double dai, int tang)
        {
            var nt = NT!; var kq = new List<(double T, double Rong, CuaDinhVi? Cua)>(); var dx = _kq.NhieuTang?.DocXe;
            // Hai mặt dọc nhà có giằng cột chữ X: thanh giằng không được chắn ngang ô mở. Cao độ chân và đỉnh giằng do kết cấu tính sau nên lấy dư 200 mỗi phía.
            var truc = _l.TrucNgangChinh.Select(t => t.ToaDo).ToList();
            var giang = m.TheoX ? KetCau.DungKetCau.ChiSoKhoangGiang(_ct.KetCau?.KhoangGiang, truc, _khe, _q, null).Select(i => (A: truc[i], B: truc[i + 1])).ToList() : new List<(double A, double B)>();
            double zSan = nt.CaoDoSan(tang), zDuoi = zSan + BauLoiVaoTrenCao, zTren = zDuoi + CaoLoiVaoTren(tang, m), chan = (_ct.KetCau?.CaoDoMatMong ?? (_ct.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe ? -250 : -500)) + 400, dinh = _kq.Mai.Zt(m.ToaDoTruc) - (_ct.KetCau?.Keo?.H ?? 600) - 150;
            bool VuongGiang(double s, double nua) => giang.Any(g =>
            {
                double w = g.B - g.A, cao = dinh - chan; int doan = cao / w > 1.6 ? 2 : 1; double h = cao / doan;
                if (s + nua < g.A || s - nua > g.B) return false;
                for (int k = 0; k < doan; k++)
                {
                    double za = Math.Max(0, (zDuoi - 200 - chan - k * h) / h), zb = Math.Min(1, (zTren + 200 - chan - k * h) / h); if (za >= zb) continue;
                    foreach (var (xa, xb) in new[] { (g.A + w * za, g.A + w * zb), (g.B - w * zb, g.B - w * za) }) if (xb > s - nua - 100 && xa < s + nua + 100) return true;
                }
                return false;
            });
            // Phải mở vào không gian sử dụng: không ở buồng thang, khu vệ sinh (6.3.2); không ở sau dốc xe, giằng cột.
            bool Cam(double a, double b) => VuongBuongThang(m, a, b) || KhoangVanPhongTrenMat(m) is { } vp && vp.S1 > a && vp.S0 < b || dx != null && dx.Truc == m.Truc && b > dx.XDau - 1000 && a < dx.XCuoi + 1000
                || _khuWc.Any(k => (m.TheoX ? Math.Min(Math.Abs(k.Y0 - m.ToaDoTruc), Math.Abs(k.Y1 - m.ToaDoTruc)) : Math.Min(Math.Abs(k.X0 - m.ToaDoTruc), Math.Abs(k.X1 - m.ToaDoTruc))) < 1000 && (m.TheoX ? k.X1 : k.Y1) > a && (m.TheoX ? k.X0 : k.Y0) < b);
            var tren = _kq.Cua.Where(c => c.Tang == tang && c.Tuong is { Loai: LoaiTuong.BaoChe } w && w.Truc == m.Truc).ToList();
            foreach (var c in tren.Where(c => c.TuDong && c.Loai == LoaiCua.CuaSo && c.VatLieu == _q.VatLieuCua(LoaiCua.CuaSo) && c.Rong >= RongLoiVaoTrenCao && c.CaoDoBau is >= BauLoiVaoTrenCao and <= 1200 && c.CaoDoBau + c.Cao - BauLoiVaoTrenCao >= CaoLoiVaoToiThieu))
            {
                double tam = DocTuong(c.Tuong!, c.Tam), t = Math.Abs(tam - S(0));
                if (t <= dai && Math.Abs(S(t) - tam) < 1 && !Cam(tam - c.Rong / 2, tam + c.Rong / 2) && !VuongGiang(tam, c.Rong / 4)) kq.Add((t, c.Rong, c));
            }
            if (CaoLoiVaoTren(tang, m) >= CaoLoiVaoToiThieu)
                for (int gian = 0; gian + 1 < TrucGian(m).Count; gian++)
                    foreach (var (a, b) in OTrongGian(m, gian))
                    {
                        var w = TuongMat(m, (a + b) / 2); if (w == null || !w.CoTang(tang)) continue;
                        var (fa, fb) = KhoangTrong(w, a, b);
                        // Cửa hẹp một cánh sát mép cột chỉ dùng khi cửa rộng làm khoảng cách quá 20 m.
                        foreach (var (rong, ho) in new[] { (RongLoiVaoTrenCao, 300.0), (RongLoiVaoHep, 50.0) })
                        {
                            double nua = rong / 2 + ho;
                            for (double s = Math.Ceiling((fa + nua) / 50) * 50; s <= fb - nua; s += rong == RongLoiVaoHep ? 50 : 100)
                                if (!Cam(s - nua, s + nua) && !VuongGiang(s, rong / 2) && Math.Abs(s - S(0)) <= dai && !tren.Any(c => Math.Abs(DocTuong(w, c.Tam) - s) < c.Rong / 2 + rong / 2 + 300)) kq.Add((Math.Abs(s - S(0)), rong, null));
                        }
                    }
            return kq.OrderBy(x => x.T).ToList();
        }

        /// <summary>Chọn đủ số vị trí, ưu tiên cửa sổ sẵn có rồi mới đến chỗ mở thêm, chia đều dọc bãi. Khoảng quá 20 m bị phạt rất nặng nên chỉ xảy ra khi không còn chỗ nào khác.</summary>
        private static List<int> ChonLoiVao(List<(double T, double Rong, CuaDinhVi? Cua)> ung, double dai)
        {
            int can = (int)Math.Ceiling(dai / CachLoiVaoTrenCao - 1e-6), n = ung.Count, sau = Math.Min(n, can + 3); double deu = dai / can;
            double Phat(double d, double mong) => (d > CachLoiVaoTrenCao + 1 ? 1e6 + 1e3 * (d - CachLoiVaoTrenCao) : 0) + Math.Abs(d - mong) / 100;
            double Gia(int i) => ung[i].Cua != null ? 300 : ung[i].Rong > RongLoiVaoHep ? 3000 : 5000;
            var gia = new double[sau, n]; var truoc = new int[sau, n]; (double G, int K, int I) tot = (double.MaxValue, 0, 0);
            for (int k = 0; k < sau; k++)
                for (int i = k; i < n; i++)
                {
                    gia[k, i] = double.MaxValue;
                    if (k == 0) gia[0, i] = Phat(ung[i].T, deu / 2) + Gia(i);
                    else
                        for (int j = k - 1; j < i; j++)
                        {
                            double d = ung[i].T - ung[j].T; if (d < 3000 || gia[k - 1, j] == double.MaxValue) continue;
                            double g = gia[k - 1, j] + Phat(d, deu) + Gia(i); if (g < gia[k, i]) (gia[k, i], truoc[k, i]) = (g, j);
                        }
                    if (gia[k, i] == double.MaxValue) continue;
                    double het = gia[k, i] + Phat(dai - ung[i].T, deu / 2) + Math.Max(0, can - 1 - k) * 1e6;
                    if (het < tot.G) tot = (het, k, i);
                }
            var kq = new List<int>(); for (int k = tot.K, i = tot.I; k >= 0; i = truoc[k, i], k--) kq.Insert(0, i);
            return kq;
        }
    }
}
