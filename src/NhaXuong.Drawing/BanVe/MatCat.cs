using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ "MẶT CẮT B-B" (ngang nhà, qua nhịp: khung, cột, vai cột, dầm cầu trục, ray, cầu trục) và "MẶT CẮT A-A"
    /// (dọc nhà, qua bước cột: kèo bị cắt, cột và giằng cột nhìn thấy, cửa tường đối diện). Vị trí và hướng nhìn lấy đúng ký hiệu
    /// mặt cắt đã đặt trên mặt bằng (mốc 2); cao độ lấy từ mô hình mái nên khớp mặt đứng, mặt bằng mái.</summary>
    public sealed partial class MatCat : HinhDungCoSo
    {
        private readonly MatCatKyHieu _kh;
        private readonly bool _ngang;   // cắt ngang nhà (mặt phẳng X = const)
        private readonly double _cat;   // toạ độ mặt phẳng cắt
        private readonly int _h;        // hướng nhìn (+1/−1) theo trục vuông góc mặt cắt

        public MatCat(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, int chiSo)
            : base(m, c, tc, m.KienTruc.MatCat[chiSo].CatNgang ? new Diem2(m.KienTruc.MatCat[chiSo].HuongNhin, 0) : new Diem2(0, m.KienTruc.MatCat[chiSo].HuongNhin))
        {
            _kh = m.KienTruc.MatCat[chiSo];
            _ngang = _kh.CatNgang;
            _cat = _kh.ToaDo;
            _h = _kh.HuongNhin >= 0 ? 1 : -1;
        }

        protected override string TieuDeTo => $"MẶT CẮT {_kh.Ten}";
        protected override string KyHieuTo() => _tc.KyHieu ?? "";
        protected override IReadOnlyList<int> TyLeUuTien => new[] { 50, 100, 150, 200 };

        private QuyTacMatCat Q => _m.QuyTacKienTruc.MatCat;
        private double Bc => BaoChe;
        private double L => DaiNha;
        private double Bn => RongNha;
        /// <summary>Chiều dài nhà theo phương nằm trong mặt cắt (Y với mặt cắt ngang, X với mặt cắt dọc).</summary>
        private double DaiS => _ngang ? Bn : L;
        /// <summary>Toạ độ hình chiếu của vị trí s nằm trong mặt cắt.</summary>
        private double US(double s) => _ngang ? U(0, s) : U(s, 0);
        /// <summary>Điểm mặt bằng của vị trí s trên mặt phẳng cắt.</summary>
        private Diem2 DiemCat(double s) => _ngang ? new Diem2(_cat, s) : new Diem2(s, _cat);
        /// <summary>Toạ độ theo phương nhìn (vuông góc mặt cắt).</summary>
        private double T(Diem2 p) => _ngang ? p.X : p.Y;
        private bool PhiaSau(double t) => _h * (t - _cat) > 1;
        private double San => Mai.Moc(TenCaoDo.San)?.CaoDo ?? -150;
        private double S0 => -Bc;
        private double S1 => DaiS + Bc;

        private double CotTang(int t)
        {
            if (KT.NhieuTang is { } nt) return t <= 1 ? 0 : nt.ZTang(Math.Min(t, nt.SoTang));
            var vp = _m.CongTrinh.KhoiVanPhong;
            if (t <= 1 || vp == null) return 0;
            double z = vp.CotNenTang1;
            for (int i = 1; i < t; i++) z += vp.CaoTang(i);
            return z;
        }

        // ───────────── chuẩn bị ─────────────

        private sealed record TuongCat(TuongDinhVi W, double SA, double SB, double SNgoai, int HuongTrong, List<Hop> Lo, double ZTren);
        private readonly List<TuongCat> _tuongCat = new();
        private readonly List<(Hop Hop, CuaDinhVi Cua)> _cuaThay = new();
        private readonly List<(double SA, double SB, double Z)> _xayThay = new();
        private readonly List<(double SA, double SB, double Z0, double Z1, string Ma, ChanCotKc? De, TietDienKc? Td, bool TheoB, CotKc? Vat)> _cot = new();
        private readonly List<(CauTruc C, double Y0, double Y1, double R1, double R2, double Hk, double B1, double ZVai)> _cauTruc = new();
        private double _tKhung = double.NaN;

        protected override void ChuanBi()
        {
            var mai = Mai;
            double sR0 = _ngang ? mai.YMin : mai.XMin, sR1 = _ngang ? mai.YMax : mai.XMax;
            U0 = Math.Min(Math.Min(US(S0), US(S1)), Math.Min(US(sR0), US(sR1)));
            U1 = Math.Max(Math.Max(US(S0), US(S1)), Math.Max(US(sR0), US(sR1)));
            if (_ngang && KT.NhieuTang?.DocXe is { } dx && _cat > dx.XDau && _cat < dx.XCuoi) // dốc xe ngoài nhà bị cắt cũng nằm trong phạm vi hình
            {
                U0 = Math.Min(U0, Math.Min(US(dx.Y0), US(dx.Y1)));
                U1 = Math.Max(U1, Math.Max(US(dx.Y0), US(dx.Y1)));
            }
            foreach (var r in RamCat) { U0 = Math.Min(U0, US(S(r.Bien[2]))); U1 = Math.Max(U1, US(S(r.Bien[2]))); }
            Z0 = -SauMong;
            _mepNha = (Math.Min(US(S0), US(S1)), Math.Max(US(S0), US(S1)));
            Z1 = new[] { mai.DinhMai, mai.CuaTroi.Select(c => c.ZDinh).DefaultIfEmpty(0).Max(), mai.Moc(TenCaoDo.DinhSeno)?.CaoDo ?? 0, mai.ChanMai?.ZDinh ?? 0 }.Max();

            // Tường bị cắt (vuông góc mặt cắt) và tường nhìn thấy phía sau (song song mặt cắt).
            foreach (var w in KT.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe))
            {
                bool songSong = _ngang ? !w.Ngang : w.Ngang;
                if (!songSong)
                {
                    double ta = T(w.Dau), tb = T(w.Cuoi);
                    if (_cat < Math.Min(ta, tb) - 1 || _cat > Math.Max(ta, tb) + 1) continue;
                    double sTim = _ngang ? w.Dau.Y : w.Dau.X;
                    double pt = _ngang ? w.PhapTuyenTrong.Y : w.PhapTuyenTrong.X;
                    int ht = pt >= 0 ? 1 : -1;
                    double sNgoai = sTim - ht * w.Day / 2;
                    double tham = w.ThamSo(DiemCat(sTim));
                    var lo = KT.Cua.Where(c => c.Tuong == w && Math.Abs(c.T - tham) < c.Rong / 2)
                        .Select(c => new Hop(Math.Min(US(sNgoai), US(sNgoai + ht * w.Day)) - 1, CotTang(c.Tang) + c.CaoDoBau, Math.Max(US(sNgoai), US(sNgoai + ht * w.Day)) + 1, CotTang(c.Tang) + c.CaoDoBau + c.Cao)).ToList();
                    double zTren = mai.ZDinhTuong(mai.Zt(_ngang ? Math.Max(mai.YMin, Math.Min(mai.YMax, sNgoai)) : _cat) + mai.KetCau.XaGoCao);
                    _tuongCat.Add(new TuongCat(w, Math.Min(sNgoai, sNgoai + ht * w.Day), Math.Max(sNgoai, sNgoai + ht * w.Day), sNgoai, ht, lo, zTren));
                }
                else
                {
                    double t = T(w.Dau);
                    if (!PhiaSau(t)) continue;
                    double sa = _ngang ? w.Dau.Y : w.Dau.X, sb = _ngang ? w.Cuoi.Y : w.Cuoi.X;
                    // Đỉnh phần xây chỉ thấy ở chỗ thấp hơn mái.
                    if (w.CaoXay > 0)
                        foreach (var p in DinhTuong.PhanTren(w, w.CaoXay, mai, mai.Zt))
                        {
                            double a = sa + (sb - sa) * p[0].S / w.ChieuDai, b = sa + (sb - sa) * p[p.Count - 1].S / w.ChieuDai;
                            _xayThay.Add((Math.Min(a, b), Math.Max(a, b), w.CaoXay));
                        }
                    foreach (var c in KT.Cua.Where(c => c.Tuong == w))
                    {
                        double uc = U(c.Tam), z = CotTang(c.Tang) + c.CaoDoBau;
                        _cuaThay.Add((new Hop(uc - c.Rong / 2, z, uc + c.Rong / 2, z + c.Cao), c));
                    }
                }
            }
            ChuanBiBuongThang();
            ChuanBiThangCat();
            if (_m.CongTrinh.LaNhaVanPhong) CheCuaSauVach();
            ChuanBiVachCat();
            ChuanBiPhuKienBen(_mepNha!.Value.A, _mepNha.Value.B, p => PhiaSau(T(p)) || KT.Cua.Any(c => c.LaCuaXe && (c.Tam - p).DoDai < 3000 && Math.Abs(T(c.Tam) - _cat) < c.Rong / 2));
            // Chỉ giữ tường nhìn thấy gần nhất (tường bao phía sau).
            Hop TuongHop(TuongCat tc) => new(Math.Min(US(tc.SA), US(tc.SB)), San, Math.Max(US(tc.SA), US(tc.SB)), tc.ZTren);

            // Khung / hàng cột nhìn thấy: trục gần nhất phía sau mặt cắt.
            var trucSau = (_ngang ? Luoi.TrucNgangChinh : Luoi.TrucDocChinh).Select(t => t.ToaDo).Where(PhiaSau).OrderBy(t => Math.Abs(t - _cat)).ToList();
            if (trucSau.Count > 0) _tKhung = trucSau[0];
            if (!double.IsNaN(_tKhung))
            {
                foreach (var c in _m.Cot.Where(c => Math.Abs((_ngang ? c.X : c.Y) - _tKhung) <= (_ngang ? c.KichThuocX : c.KichThuocY) / 2 + 1))
                {
                    double sc = _ngang ? c.Y : c.X, k = _ngang ? c.KichThuocY : c.KichThuocX;
                    double sa = sc - k / 2, sb = sc + k / 2;
                    if (_tuongCat.Any(w => sb > w.SA + 1 && sa < w.SB - 1)) continue; // cột nằm trong tường bị cắt
                    double ztop = KeoTrenCot ? _ngang ? ZDinhCotDuoiKeo(sa, sb) : Math.Min(ZDuoiKeo(_tKhung), ZDuoiKeo(_cat)) - DayDe - DayVua : _ngang ? Mai.Zt(Math.Max(Mai.YMin, Math.Min(Mai.YMax, sc))) : ZDuoiKeoTai(_tKhung, sc);
                    var kc = _m.KetCau.Cot.FirstOrDefault(q => q.ChanCot != null && Math.Abs(q.Cot.X - c.X) < 1 && Math.Abs(q.Cot.Y - c.Y) < 1);
                    _cot.Add((sa, sb, 0, ztop, BoTriCot.MaCot(c.Loai), kc?.ChanCot, kc?.TdChan, _ngang == (kc?.ChanCot?.Xoay ?? false), _ngang && kc?.TietDienChan != null ? kc : null));
                }
            }

            // Cầu trục
            var doc = Luoi.TrucDocChinh.ToList();
            foreach (var c in _m.CongTrinh.CauTruc)
            {
                if (c.Nhip < 1 || c.Nhip >= doc.Count) continue;
                // Mặt cắt ngang qua phần nhà ngoài đường chạy cầu trục (ray dừng trước văn phòng): không có cầu trục.
                if (_ngang && !DoanChayCauTruc.Tinh(c, Luoi, _m.QuyTacKienTruc.CauTruc).Chua(_cat)) continue;
                var g = _m.QuyTacKienTruc.CauTruc.Tra(c.SucNang);
                double y0 = doc[c.Nhip - 1].ToaDo, y1 = doc[c.Nhip].ToaDo;
                double zVai = c.CaoDoDinhRay - _m.QuyTacKienTruc.CauTruc.ChieuCaoRay - (c.DamCauTruc?.ChieuCao ?? 500);
                _cauTruc.Add((c, y0, y1, y0 + c.TimRayDenTruc, y1 - c.TimRayDenTruc, c.ChieuCaoGabarit ?? g.Hk, c.B1 ?? g.B1, zVai));
            }

            // Cao độ: đủ các mốc của mô hình + đỉnh cầu trục.
            // Đỉnh mái sát đỉnh tường chắn mái thì chỉ ghi một mốc.
            foreach (var m in mai.CaoDo.Where(m => !(mai.ChanMai is { } cm && m.Ten == TenCaoDo.DinhMai && Math.Abs(m.CaoDo - cm.ZDinh) < 300))) _cotCao.Add((m.CaoDo, m.Ten));
            foreach (var ct in _cauTruc.Select(c => c.C.CaoDoDinhRay + c.Hk).Distinct()) _cotCao.Add((ct, "ĐỈNH CẦU TRỤC"));
            if (KT.NhieuTang is { } ntc) foreach (var sn in ntc.San) _cotCao.Add((sn.Z, $"SÀN TẦNG {sn.Tang}"));
            if (VanPhongCat is var vp && vp.HasValue && _m.CongTrinh.KhoiVanPhong is KhoiVanPhong kvp)
            {
                for (int t = 2; t <= kvp.SoTang; t++) _cotCao.Add((CotTang(t), $"SÀN TẦNG {t} VĂN PHÒNG"));
                if (CotTang(kvp.SoTang + 1) < Mai.CaoDoDinhCot - 300) _cotCao.Add((CotTang(kvp.SoTang + 1), "MÁI VĂN PHÒNG"));
            }

            foreach (var t in _ngang ? Luoi.TrucDoc : Luoi.TrucNgang) _truc.Add((US(t.ToaDo), t.Ten));

            ChuanBiVanPhongNgoai();
            ChuanBiGhiChu();
            // Theo mẫu: cấu tạo ghi bằng ký hiệu M1, S1, n1… và diễn giải trong bảng, không kéo đường dẫn ra ngoài hình.
            foreach (var g in _ghiChu)
            {
                var d = g.NoiDung.Split(new[] { '\n' }, 2);
                var ma = d[0].StartsWith("MÁI", StringComparison.Ordinal) ? "M1" : d[0].StartsWith("NỀN", StringComparison.Ordinal) ? "n1" : d[0].StartsWith("TƯỜNG CHẮN", StringComparison.Ordinal) ? "T2" : d[0].StartsWith("TƯỜNG", StringComparison.Ordinal) ? "T1" : "";
                _cauTao.Add((ma, ma is "" or "T2" ? ChuThuong[g] : (ma == "T1" ? ChuThuong[g].Split('\n')[0].Substring(7).Trim() + "\n" : "") + ChuThuong[g].Split(new[] { '\n' }, 2)[1]));
            }
            if (KT.NhieuTang is { DamChinhH: > 0 } nt && nt.San.Count > 0)
            {
                bool thep = K.LoaiKhung == LoaiKhung.ThepTienChe;
                string Td(double h, double b) => thep ? $"I{h:0}×{b:0}" : $"{b:0}×{h:0}";
                _cauTao.Add(("S1", $"Sàn tầng: {(_m.CongTrinh.LaNhaVanPhong ? "lát gạch granite 600x600, vữa lót dày 30" : "mặt bê tông xoa phẳng")}; sàn BTCT dày {nt.DaySan:0}; dầm sàn chính {Td(nt.DamChinhH, nt.DamChinhB)}, dầm phụ {Td(nt.DamPhuH, nt.DamPhuB)} ({nt.NguonDam})"));
            }
            _ghiChu.Clear();
        }

        // ───────────── buồng thang nhìn thấy phía sau mặt cắt ─────────────

        /// <summary>Mặt vách buồng thang quay về người xem; che cửa, chân tường xây của tường ngoài phía sau nó.</summary>
        private readonly List<Hop> _buongThay = new();

        private void ChuanBiBuongThang()
        {
            if (KT.NhieuTang is not { } nt) return;
            // Buồng xa vẽ trước, buồng gần che buồng xa.
            foreach (var b in nt.Buong.OrderByDescending(b => Math.Abs((_ngang ? b.X0 + b.X1 : b.Y0 + b.Y1) / 2 - _cat)))
            {
                double t0 = _ngang ? b.X0 : b.Y0, t1 = _ngang ? b.X1 : b.Y1;
                if (!PhiaSau(t0) || !PhiaSau(t1)) continue;
                double s0 = _ngang ? b.Y0 : b.X0, s1 = _ngang ? b.Y1 : b.X1;
                double ua = Math.Min(US(s0), US(s1)), ub = Math.Max(US(s0), US(s1));
                // Không vượt ra ngoài mặt trong tường bao bị cắt.
                foreach (var w in _tuongCat)
                {
                    double wa = Math.Min(US(w.SA), US(w.SB)), wb = Math.Max(US(w.SA), US(w.SB));
                    if (wb > ua && wa < ub) { if ((wa + wb) / 2 < (ua + ub) / 2) ua = wb; else ub = wa; }
                }
                var hop = new Hop(ua, 0, ub, Mai.CaoDoDinhCot);
                _cuaThay.RemoveAll(c => Math.Min(c.Hop.XMax, ub) - Math.Max(c.Hop.XMin, ua) > 0.5 * c.Hop.Rong);
                _buongThay.RemoveAll(h => h.XMin >= ua - 1 && h.XMax <= ub + 1);
                _buongThay.Add(hop);
                double tGan = Math.Abs(t0 - _cat) < Math.Abs(t1 - _cat) ? t0 : t1;
                foreach (var c in KT.Cua.Where(c => c.Tuong is { Loai: LoaiTuong.VachNgan } w && Math.Abs(T(w.Dau) - tGan) < w.Day && Math.Abs(T(w.Cuoi) - tGan) < w.Day))
                {
                    double uc = U(c.Tam), z = CotTang(c.Tang) + c.CaoDoBau;
                    if (uc > ua && uc < ub) _cuaThay.Add((new Hop(uc - c.Rong / 2, z, uc + c.Rong / 2, z + c.Cao), c));
                }
            }
        }

        private void VeBuongThangThay()
        {
            foreach (var h in _buongThay)
            {
                double Dinh(double u) => _ngang ? Math.Min(h.YMax, ZDuoiKeo(Kep(u / US(1)))) : h.YMax;
                foreach (var u in new[] { h.XMin, h.XMax })
                    if (!_tuongCat.Any(w => Math.Min(Math.Abs(US(w.SA) - u), Math.Abs(US(w.SB) - u)) < 1) && !_cot.Any(c => u > Math.Min(US(c.SA), US(c.SB)) + 1 && u < Math.Max(US(c.SA), US(c.SB)) - 1))
                        DuongDung("KT-MC-THAY", u, 0, Dinh(u));
                if (!_ngang) Duong("KT-MC-THAY", P(h.XMin, h.YMax), P(h.XMax, h.YMax));
            }
        }

        /// <summary>Mặt cắt ngang: ống thoát nước mái chạy ngoài tường, nhìn thấy sau mặt cắt.</summary>
        private void VeOngThay()
        {
            if (!_ngang) return;
            foreach (var o in Mai.Ong.Where(o => !o.TrongNha && PhiaSau(o.X)).GroupBy(o => Math.Round(o.Y)).Select(g => g.First()))
            {
                if (KT.NhieuTang?.DocXe is { } dx && o.Y > Math.Min(dx.Y0, dx.Y1) - 1 && o.Y < Math.Max(dx.Y0, dx.Y1) + 1) continue;
                double u = US(o.Y), r = o.DuongKinh / 2;
                foreach (var d in new[] { -r, r }) Duong("KT-ONGNUOC", P(u + d, San + 150), P(u + d, o.ZDauOng));
                VeHopThu(o);
            }
        }

        // ───────────── khối văn phòng ngoài xưởng bị cắt ─────────────

        private double ChanMaiVp => _m.CongTrinh.KienTruc?.ChieuCaoTuong.ChanMaiVanPhong ?? 900;
        private readonly List<(double Ua, double Ub, double Z0, double Z1, List<Hop> Lo)> _tuongVpCat = new();

        /// <summary>Mặt cắt đi qua văn phòng ngoài xưởng: tường văn phòng bị cắt (tường ngoài cao tới đỉnh tường chắn mái, vách trong theo tầng), mở rộng phạm vi hình.</summary>
        private void ChuanBiVanPhongNgoai()
        {
            if (VpNgoai is null || VanPhongCat is not (double s0, double s1) || _m.CongTrinh.KhoiVanPhong is not KhoiVanPhong kvp) return;
            double zTop = CotTang(kvp.SoTang + 1) + ChanMaiVp;
            foreach (var w in KT.Tuong.Where(w => w.Loai is LoaiTuong.VanPhong or LoaiTuong.VachNgan))
            {
                bool songSong = _ngang ? !w.Ngang : w.Ngang;
                if (songSong) continue;
                double sTim = _ngang ? w.Dau.Y : w.Dau.X;
                if (sTim < s0 - 1 || sTim > s1 + 1) continue;
                double ta = T(w.Dau), tb = T(w.Cuoi);
                if (_cat < Math.Min(ta, tb) - 1 || _cat > Math.Max(ta, tb) + 1) continue;
                double ua = Math.Min(US(sTim - w.Day / 2), US(sTim + w.Day / 2)), ub = Math.Max(US(sTim - w.Day / 2), US(sTim + w.Day / 2));
                double z0 = w.Loai == LoaiTuong.VanPhong ? 0 : CotTang(w.TangTu);
                double z1 = w.Loai == LoaiTuong.VanPhong ? zTop : CotTang(w.TangTu) + w.CaoXay;
                double tham = w.ThamSo(DiemCat(sTim));
                var lo = KT.Cua.Where(c => c.Tuong == w && Math.Abs(c.T - tham) < c.Rong / 2)
                    .Select(c => new Hop(ua - 1, CotTang(c.Tang) + c.CaoDoBau, ub + 1, CotTang(c.Tang) + c.CaoDoBau + c.Cao)).ToList();
                _tuongVpCat.Add((ua, ub, z0, z1, lo));
            }
            double a = Math.Min(US(s0), US(s1)) - 300, b = Math.Max(US(s0), US(s1)) + 300;
            U0 = Math.Min(U0, a); U1 = Math.Max(U1, b); Z1 = Math.Max(Z1, zTop);
            _cotCao.Add((CotTang(kvp.SoTang + 1) + ChanMaiVp, "ĐỈNH TƯỜNG CHẮN MÁI VĂN PHÒNG"));
        }

        // ───────────── vách ngăn, tường thấp, tường thu hồi trong xưởng bị cắt ─────────────

        private readonly List<(double Ua, double Ub, double Z0, double Z1, List<Hop> Lo, TuongDinhVi W)> _vachCat = new();

        private void ChuanBiVachCat()
        {
            var vpNgoai = VpNgoai is null ? null : VanPhongCat;
            foreach (var w in KT.Tuong.Where(w => w.Loai is LoaiTuong.VanPhong or LoaiTuong.VachNgan && (!w.Ma.StartsWith("VT-", StringComparison.Ordinal) || LaVachBuongCat(w))))
            {
                if (_ngang ? !w.Ngang : w.Ngang) continue;
                double sTim = _ngang ? w.Dau.Y : w.Dau.X;
                if (vpNgoai is (double s0, double s1) && sTim >= s0 - 1 && sTim <= s1 + 1) continue; // đã vẽ cùng khối văn phòng ngoài xưởng
                double ta = T(w.Dau), tb = T(w.Cuoi);
                if (_cat < Math.Min(ta, tb) - 1 || _cat > Math.Max(ta, tb) + 1) continue;
                double ua = Math.Min(US(sTim - w.Day / 2), US(sTim + w.Day / 2)), ub = Math.Max(US(sTim - w.Day / 2), US(sTim + w.Day / 2));
                double z0 = CotTang(w.TangTu), z1 = Math.Min(z0 + w.CaoXay, Mai.Zt(_ngang ? sTim : _cat));
                // Vách nằm đúng dưới kèo thì dừng ở đáy kèo (và bản đế, vữa đệm trên đầu cột).
                if (!_ngang && (KeoThep ? XKhung : Luoi.TrucNgangChinh.Select(t => t.ToaDo).ToList()).Any(x => Math.Abs(x - sTim) < (w.Day + Mai.KetCau.KeoB) / 2))
                    z1 = Math.Min(z1, ZDuoiKeo(_cat) - (KeoTrenCot ? DayDe + DayVua : 0));
                if (_m.CongTrinh.LaNhaVanPhong && w.TangDen > w.TangTu && !double.IsInfinity(ZDayDamSanTren(w, sTim)))
                {
                    // Vách thang nhà văn phòng nằm dưới dầm trục hành lang: xây chèn từng tầng giữa các dầm.
                    double dinh = z1;
                    for (int t = w.TangTu; t <= w.TangDen; t++)
                        ThemVachCat(w, sTim, ua, ub, CotTang(t), Math.Min(dinh, t < w.TangDen ? CotTang(t + 1) - KT.NhieuTang!.DaySan - (_ngang ? KT.NhieuTang.DamPhuH : KT.NhieuTang.DamChinhH) : dinh));
                    continue;
                }
                z1 = Math.Min(z1, ZDayDamSanTren(w, sTim));
                ThemVachCat(w, sTim, ua, ub, z0, z1);
            }
        }

        private void ThemVachCat(TuongDinhVi w, double sTim, double ua, double ub, double z0, double z1)
        {
            if (z1 <= z0 + 1) return;
            double tham = w.ThamSo(DiemCat(sTim));
            var lo = KT.Cua.Where(c => c.Tuong == w && Math.Abs(c.T - tham) < c.Rong / 2)
                .Select(c => new Hop(ua - 1, CotTang(c.Tang) + c.CaoDoBau, ub + 1, CotTang(c.Tang) + c.CaoDoBau + c.Cao)).Where(h => h.YMin < z1 && h.YMax > z0).ToList();
            _vachCat.Add((ua, ub, z0, z1, lo, w));
        }

        /// <summary>Nhà văn phòng: chỉ thấy vách song song gần mặt cắt nhất ở từng tầng; cửa trên vách đó hiện ra, cửa ở vách và tường xa hơn bị che.</summary>
        private void CheCuaSauVach()
        {
            var vach = KT.Tuong.Where(w => w.Loai == LoaiTuong.VachNgan && (_ngang ? !w.Ngang : w.Ngang) && PhiaSau(T(w.Dau))).ToList();
            foreach (var c in KT.Cua.Where(c => c.Tuong != null && vach.Contains(c.Tuong) && _cuaThay.All(x => x.Cua != c)))
            {
                double uc = U(c.Tam), z = CotTang(c.Tang) + c.CaoDoBau;
                _cuaThay.Add((new Hop(uc - c.Rong / 2, z, uc + c.Rong / 2, z + c.Cao), c));
            }
            _cuaThay.RemoveAll(x => x.Cua.Tuong != null && vach.Any(w => w.CoTang(x.Cua.Tang) && Math.Abs(T(w.Dau) - _cat) < Math.Abs(T(x.Cua.Tuong.Dau) - _cat) - 1
                && Math.Min(U(w.Dau), U(w.Cuoi)) < (x.Hop.XMin + x.Hop.XMax) / 2 && Math.Max(U(w.Dau), U(w.Cuoi)) > (x.Hop.XMin + x.Hop.XMax) / 2));
        }

        /// <summary>Nhà văn phòng: ghi tên từng phòng bị cắt vào giữa phòng, né cửa, thang và chữ đã đặt.</summary>
        private void TenPhongCat(int tang, double z, double tren)
        {
            var cot = _cot.Select(c => (A: Math.Min(US(c.SA), US(c.SB)), B: Math.Max(US(c.SA), US(c.SB)))).ToList();
            foreach (var p in KT.Phong.Where(p => p.Tang == tang && _cat > (_ngang ? p.X0 : p.Y0) && _cat < (_ngang ? p.X1 : p.Y1)))
            {
                double a = US(_ngang ? p.Y0 : p.X0), b = US(_ngang ? p.Y1 : p.X1), rong = Math.Abs(b - a) - 4 * _s;
                foreach (var (f, k) in new[] { 0.5, 0.42, 0.6, 0.3, 0.72, 0.22 }.SelectMany(k => new[] { 0.5, 0.35, 0.65, 0.25, 0.75 }.Select(f => (f, k))))
                {
                    var c = new Chu { Lop = "KT-CHU", NoiDung = p.Ten, ViTri = P(a + (b - a) * f, z + (tren - z) * k), ChieuCao = Co(2.2) * _s, CanLe = CanLe.Giua, KieuChu = "NX_GHICHU" };
                    var h = DoDacChu.HopBao(c).No(1.2 * _s);
                    if (h.XMax - h.XMin > rong) break;
                    if (cot.Any(o => o.A < h.XMax && o.B > h.XMin)) continue;
                    if (h.XMin < Math.Min(a, b) + _s || h.XMax > Math.Max(a, b) - _s) continue;
                    if (_daDat.Any(o => o.Cat(h)) || _cuaThay.Any(o => o.Hop.Cat(h)) || _buongThay.Concat(LongBuongCat).Any(o => o.Cat(h))) continue;
                    Them(c); break;
                }
            }
        }

        /// <summary>Khung BTCT nhiều tầng: vách nằm dưới dầm sàn đổ liền thì xây tới đáy dầm (không có dầm: vô cùng).</summary>
        private double ZDayDamSanTren(TuongDinhVi w, double sTim)
        {
            var nt = KT.NhieuTang;
            if (nt == null || Mai.KetCau.LaThep || nt.San.All(s => s.Tang != w.TangTu + 1)) return double.PositiveInfinity;
            bool duoiDam = _ngang ? nt.YDamPhu.Any(y => Math.Abs(y - sTim) < (w.Day + nt.DamPhuB) / 2)
                : Luoi.TrucNgangChinh.Any(t => Math.Abs(t.ToaDo - sTim) < (w.Day + nt.DamChinhB) / 2);
            return duoiDam ? CotTang(w.TangTu + 1) - nt.DaySan - (_ngang ? nt.DamPhuH : nt.DamChinhH) : double.PositiveInfinity;
        }

        private void VeVachCat()
        {
            foreach (var (ua, ub, z0, z1, lo, w) in _vachCat)
            {
                var vung = DaGiac.TuHop(new Hop(ua, z0, ub, z1));
                // Sàn văn phòng đi qua tường đã tô bê tông: khoét để không chồng hatch.
                var loSan = new List<Hop>(lo);
                if ((w.TangDen > w.TangTu || w.Loai == LoaiTuong.VanPhong) && !w.Ma.StartsWith("VT-", StringComparison.Ordinal)) // lỗ sàn buồng thang đã trừ hết bề dày vách
                    for (int t = w.TangTu + 1; t <= w.TangDen + 1; t++) loSan.Add(new Hop(ua - 1, CotTang(t) - 120, ub + 1, CotTang(t)));
                int dau = _to.ThucThe.Count;
                if (w.LaXay) ToVung("KT-MC-HATCH", vung, loSan, MauToMau.GachCheo, BuocHatchGach);
                foreach (var h in _to.ThucThe.Skip(dau).OfType<ToMau>()) h.TruocCua = true;
                foreach (var m in DaGiac.TruLo(vung, lo)) DaTuyen("KT-MC-CAT", m, true);
                foreach (var h in lo) Duong("KT-MC-THAY", P(h.XMin, h.YMin), P(h.XMax, h.YMin));
            }
        }

        private void VeTuongVpCat()
        {
            if (VpNgoai is null || VanPhongCat is not (double s0, double s1)) return;
            double a = Math.Min(US(s0), US(s1)), b = Math.Max(US(s0), US(s1));
            foreach (var (ua, ub, z0, z1, lo) in _tuongVpCat)
            {
                var vung = DaGiac.TuHop(new Hop(ua, z0, ub, z1));
                // sàn văn phòng đã tô đặc ở VeVanPhong: khoét dải sàn khỏi tường để không chồng hatch
                var loSan = new List<Hop>(lo);
                if (_m.CongTrinh.KhoiVanPhong is KhoiVanPhong kvp)
                    for (int t = 2; t <= kvp.SoTang + 1; t++)
                    {
                        double z = CotTang(t);
                        if (z - 120 > z0 + 1 && z - 120 < z1 - 1) loSan.Add(new Hop(ua - 1, z - 120, ub + 1, z));
                    }
                ToVung("KT-MC-HATCH", vung, loSan, MauToMau.GachCheo, BuocHatchGach);
                foreach (var m in DaGiac.TruLo(vung, lo)) DaTuyen("KT-MC-CAT", m, true);
                foreach (var h in lo) Duong("KT-MC-THAY", P(h.XMin, h.YMin), P(h.XMax, h.YMin));
            }
        }

        private (double S0, double S1)? VanPhongCat
        {
            get
            {
                if (KT.VanPhong is not (double x0, double y0, double x1, double y1)) return null;
                double t0 = _ngang ? x0 : y0, t1 = _ngang ? x1 : y1;
                if (_cat <= Math.Min(t0, t1) || _cat >= Math.Max(t0, t1)) return null;
                double a = _ngang ? y0 : x0, b = _ngang ? y1 : x1;
                return (Math.Min(a, b), Math.Max(a, b));
            }
        }

        private List<(double YMat, int Huong)> MatCot => BoTriKienTruc.MatCotNhip(Mai, Luoi, 0);

        /// <summary>Cao độ đáy kèo của khung tại trục (mặt cắt dọc: kèo chạy theo Y).</summary>
        private double ZDuoiKeoTai(double y, double _) => ZDuoiKeo(y);

        // ───────────── ghi chú vật liệu, chi tiết ─────────────

        private string NguonKeo => KeoTrenCot ? " (theo mẫu, xem bản vẽ kết cấu)" : $" ({Mai.KetCau.NguonKeo})";

        private void ChuanBiGhiChu()
        {
            var mai = Mai;
            double sGiua = DaiS / 2;
            // Mái
            string lopMai = "MÁI:\n" + string.Join("\n", mai.LopMai.Select(l => "- " + l));
            if (_ngang)
                GhiChu(lopMai, mai.Mat.OrderByDescending(m => US((m.Y0 + m.Y1) / 2)).SelectMany(m => new[] { 0.3, 0.5, 0.7, 0.2, 0.4, 0.6, 0.8, 0.1, 0.9 }.Select(k => m.Y0 + (m.Y1 - m.Y0) * k)).Select(y => P(US(y), mai.Zs(y) - mai.DayMaiDung * 0.3)));
            else
                GhiChu(lopMai, Enumerable.Range(1, 20).Select(k => P(US(L - L * k / 22), mai.Zs(_cat) - mai.DayMaiDung * 0.3)));
            // Nền
            GhiChu("NỀN:\n" + string.Join("\n", mai.LopNen.Select(l => "- " + l)), Enumerable.Range(1, 20).Select(k => P(US(DaiS - DaiS * k / 22), -Q.DayBeTongNen / 2)));
            // Tường
            var tc = _tuongCat.OrderByDescending(w => US((w.SA + w.SB) / 2)).FirstOrDefault();
            if (tc != null)
            {
                var w = tc.W;
                var cauTao = _m.QuyTacKienTruc.CauTao.TuongXay;
                if (w.CaoXay > 0)
                {
                    string vl = w.VatLieu switch { VatLieuCat.GachDac => "gạch đặc", VatLieuCat.GachRong => "gạch rỗng", _ => "block bê tông" };
                    GhiChu($"TƯỜNG: xây {vl} dày {w.Day:0} cao {w.CaoXay:0}\n" + string.Join("\n", cauTao.Select(l => "- " + l)),
                        _tuongCat.OrderByDescending(x => US(x.SNgoai)).SelectMany(x => new[] { 0.5, 0.3, 0.7 }.Select(k => P(US((x.SA + x.SB) / 2), San + (x.W.CaoXay - San) * k))).Where(p => !tc.Lo.Any(h => p.Y > h.YMin - 100 && p.Y < h.YMax + 100)));
                }
                var tam = w.LoaiTam == LoaiTamBaoChe.Khong ? LoaiTamBaoChe.Ton1Lop : w.LoaiTam;
                double day = tam == LoaiTamBaoChe.Ton1Lop ? Math.Max(w.DayTam, 0.45) : w.DayTam;
                var ht = _m.QuyTacKienTruc.MatDung.HoanThien.TryGetValue(tam.ToString(), out var v) ? v.Replace("{day}", So(day)) : tam.ToString();
                GhiChu("Bao che trên: " + ht.ToLowerInvariant(), _tuongCat.OrderByDescending(x => US(x.SNgoai)).Select(x => P(US(x.SNgoai), (Math.Max(x.W.CaoXay, 0) + x.ZTren) / 2)));
            }
            GhiChuChanMai();
            // Máng xối
            foreach (var mx in mai.MangXoi.Where(x => _ngang || !x.Giua).GroupBy(x => x.Giua).Select(g => g.First()))
            {
                string ten = mx.Giua ? "Máng xối giữa" : "Máng xối biên";
                if (_ngang)
                    GhiChu(mx.SauTuong > 0 ? $"{ChuChanMai.Mang(mx)}, DỐC {So(mx.DoDoc)}%" : $"{ten}: {mx.VatLieu} {mx.Rong:0}x{mx.Sau:0}, đáy dốc i={So(mx.DoDoc)}%", mai.MangXoi.Where(x => x.Giua == mx.Giua).OrderByDescending(x => US(x.Y)).Select(x => P(US(x.Y), mx.CaoDoMieng - mx.Sau / 2)));
            }
            // Kết cấu
            var kc = mai.KetCau;
            string keo = KeoTrenCot ? $"Kèo thép tổ hợp tiết diện thay đổi, mỗi mái dốc {(CacDoc.Count > 0 ? CacDoc.Max(d => d.Noi.Count) + 1 : 1)} đoạn nối bu lông, bắt đầu cột bằng bu lông neo M{NeoD:0} L={NeoL:0}" : kc.LaThep ? $"Kèo thép tổ hợp h = {kc.KeoH:0}" + (kc.NachH > kc.KeoH ? $", nách h = {kc.NachH:0} dài {kc.NachDai:0}" : "") : $"Kèo BTCT {kc.KeoB:0}x{kc.KeoH:0}";
            if (_ngang && !double.IsNaN(_tKhung))
            {
                double yMid = _m.LuoiTruc.TrucDocChinh.Take(2).Select(t => t.ToaDo).DefaultIfEmpty(0).Average();
                var nhip = Luoi.TrucDocChinh.ToList();
                var dich = new List<Diem>();
                for (int i = 0; i + 1 < nhip.Count; i++)
                    foreach (var k in new[] { 0.35, 0.65, 0.25, 0.75 })
                    {
                        double y = nhip[i].ToaDo + (nhip[i + 1].ToaDo - nhip[i].ToaDo) * k;
                        dich.Add(P(US(y), (mai.Zt(y) + ZDuoiKeo(y)) / 2));
                    }
                GhiChu(keo + NguonKeo, dich.OrderByDescending(p => p.X));
            }
            else if (!_ngang)
                GhiChu(keo + NguonKeo + " – bị cắt", Luoi.TrucNgangChinh.OrderByDescending(t => US(t.ToaDo)).Skip(1).Select(t => P(US(t.ToaDo), (mai.Zt(_cat) + ZDuoiKeoTai(_cat, 0)) / 2)));
            if (_cot.Count > 0)
            {
                var g = _cot.OrderByDescending(c => US((c.SA + c.SB) / 2)).ToList();
                var cot = kc.Cot.TryGetValue(LoaiCot.Bien, out var cb) ? cb : (300, 400);
                GhiChu($"Cột {(kc.LaThep ? "thép" : "BTCT")} ({kc.NguonCot})", g.SelectMany(c => new[] { 0.6, 0.45, 0.75 }.Select(k => P(US((c.SA + c.SB) / 2), c.Z1 * k))));
            }
            // Cầu trục
            if (_ngang)
                foreach (var c in _cauTruc)
                    GhiChu($"Cầu trục {So(c.C.SucNang)} T, Lk = {c.C.NhipCauTruc:0}, ray {CaoDo(c.C.CaoDoDinhRay)}, Hk = {c.Hk:0}", new[] { 0.6, 0.7, 0.4, 0.8 }.Select(k => P(US(c.R1 + (c.R2 - c.R1) * k), c.C.CaoDoDinhRay + c.Hk * 0.55)));
            else if (CauTrucThay is var ctt && ctt.HasValue)
            {
                var c = ctt.Value;
                var dc = DoanChayCauTruc.Tinh(c.C, Luoi, _m.QuyTacKienTruc.CauTruc);
                GhiChu($"Dầm cầu trục h = {c.C.DamCauTruc?.ChieuCao ?? 500:0} trên vai cột, ray {CaoDo(c.C.CaoDoDinhRay)}" + (dc.SuotNha ? "" : $", chạy {dc.MoTa} (dừng trước văn phòng, có chặn cuối ray)"),
                    Enumerable.Range(1, 8).Select(k => P(US(dc.X1 - (dc.X1 - dc.X0) * k / 18), c.ZVai + (c.C.DamCauTruc?.ChieuCao ?? 500) / 2)));
            }
            // Giằng cột
            if (!_ngang && KhoangGiang().Count > 0)
            {
                var kg = KhoangGiang();
                double zDinh = CauTrucThay?.ZVai ?? (_cot.Count > 0 ? _cot.Min(c => c.Z1) : mai.CaoDoDinhCot);
                GhiChu(Q.MoTaGiang.Replace("{khoang}", Q.KhoangGiangTuDau.ToString()), kg.OrderByDescending(k => US((k.A + k.B) / 2)).SelectMany(k => new[] { 0.8, 0.7, 0.6, 0.4, 0.3, 0.2 }.Select(t => P(US(k.A) + (US(k.B) - US(k.A)) * t, 300 + (zDinh - 500) * t))));
            }
            // Cửa trời
            if (mai.CuaTroi.Count > 0)
            {
                var c = mai.CuaTroi[0];
                GhiChu(c.Loai == LoaiThongGioMai.NocGio ? $"Nóc gió: trụ, kèo nóc {c.Thep.Ten}; mái và diềm tôn so le; họng rộng {c.Rong:0}, cao hơn mái chính {c.Cao:0}" : $"{c.Ten}: {_m.QuyTacKienTruc.VatLieuCua(LoaiCua.CuaTroi).ToLowerInvariant()}, cao {c.Cao:0}, rộng {c.Rong:0}",
                    _ngang ? mai.CuaTroi.OrderByDescending(x => US(x.YTim)).Select(x => P(US(x.YTim) + Math.Abs(x.Rong) / 2, (x.ZChan + x.ZDiem) / 2)).Distinct() : Enumerable.Range(1, 6).Select(k => P(US(Math.Max(c.X0, c.X1) - Math.Abs(c.X1 - c.X0) * k / 12), (c.ZChan + c.ZDinh) / 2)));
            }
            if (VanPhongCat is (double v0, double v1) && _m.CongTrinh.KhoiVanPhong is KhoiVanPhong kvp && kvp.SoTang > 1)
                GhiChu("Sàn BTCT khối văn phòng dày 120 (sơ bộ)", Enumerable.Range(1, 6).Select(k => P(US(v0 + (v1 - v0) * k / 7), CotTang(2) - 60)));
        }

        private (CauTruc C, double Y0, double Y1, double R1, double R2, double Hk, double B1, double ZVai)? CauTrucThay
        {
            get
            {
                if (_ngang || double.IsNaN(_tKhung)) return null;
                // Ray gần nhất phía sau mặt cắt, giữa mặt cắt và hàng cột nhìn thấy.
                foreach (var c in _cauTruc.OrderBy(c => Math.Min(Math.Abs(c.R1 - _cat), Math.Abs(c.R2 - _cat))))
                    foreach (var r in new[] { c.R1, c.R2 })
                        if (PhiaSau(r) && _h * (r - _tKhung) <= 1 + Math.Max(c.C.TimRayDenTruc, 0) + 1e3) return c;
                return null;
            }
        }

        /// <summary>Các khoang có giằng cột (mặt cắt dọc), theo cấu hình.</summary>
        private List<(double A, double B)> KhoangGiang()
        {
            var ng = Luoi.TrucNgangChinh.Select(t => t.ToaDo).OrderBy(x => x).ToList();
            var kq = new List<(double, double)>();
            int n = ng.Count - 1, k = Q.KhoangGiangTuDau;
            // Khung BTCT toàn khối đã cứng: không có giằng cột chữ X.
            if (n < 1 || k < 1 || K.LoaiKhung == LoaiKhung.Btct) return kq;
            var chiSo = new SortedSet<int>();
            if (k <= n) { chiSo.Add(k - 1); chiSo.Add(n - k); }
            if (Q.GiangKeKheNhiet)
                foreach (var kn in _m.KheNhiet)
                {
                    int j = ng.FindIndex(x => Math.Abs(x - kn.X) < 1);
                    if (j > 0) chiSo.Add(j - 1);
                    if (j >= 0 && j < n) chiSo.Add(j);
                }
            var vp = VanPhongCat;
            foreach (var i in chiSo.Where(i => i >= 0 && i < n))
            {
                if (vp is (double v0, double v1) && ng[i] >= v0 - 1 && ng[i + 1] <= v1 + 1) continue; // khoang nằm trong khối văn phòng
                kq.Add((ng[i], ng[i + 1]));
            }
            return kq;
        }

        private const double SauMong = 1300;
        private static string HoaDau(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        private readonly List<(string Ma, string NoiDung)> _cauTao = new();

        /// <summary>Ký hiệu lớp cấu tạo theo mẫu: ô vuông xoay 45° có mã, mũi tên bên phải, chân cắm xuyên qua lớp.</summary>
        private bool KyHieuLop(string ma, IEnumerable<Diem> cho)
        {
            double r = 3.6 * _s, cao = 8.5 * _s;
            foreach (var d in cho)
            {
                var t = P(d.X, d.Y + cao);
                var hop = new Hop(t.X - r, t.Y - r, t.X + r + 1.3 * _s, t.Y + r);
                if (_daDat.Any(h => h.Cat(hop.No(0.5 * _s))) || _cuaThay.Any(c => c.Hop.Cat(hop.No(0.8 * _s))) || _buongThay.Concat(LongBuongCat).Any(b => b.Cat(hop))) continue;
                DaTuyen("KT-KYHIEU-LOP", new[] { P(t.X, t.Y + r), P(t.X + r, t.Y), P(t.X, t.Y - r), P(t.X - r, t.Y) }, true);
                double w = 0.35 * _s, a = 0.55 * r, m = t.X + r + 0.9 * _s;
                _to.Them(new ToMau("KT-MC-DIA", new[] { P(m + w, t.Y), P(m - a + w, t.Y + a), P(m - a - w, t.Y + a), P(m - w, t.Y) }, MauToMau.Dac));
                _to.Them(new ToMau("KT-MC-DIA", new[] { P(m + w, t.Y), P(m - a + w, t.Y - a), P(m - a - w, t.Y - a), P(m - w, t.Y) }, MauToMau.Dac));
                foreach (var dx in new[] { 0, 0.15 * _s }) Duong("KT-KYHIEU-LOP", P(t.X + dx, t.Y - r), P(t.X + dx, d.Y - 3 * _s));
                Them(new Chu { Lop = "KT-KYHIEU-LOP", NoiDung = ma, ViTri = t, ChieuCao = Co(2.5) * _s, CanLe = CanLe.Giua });
                _daDat.Add(hop);
                return true;
            }
            return false;
        }

        private void VeKyHieuLopVaChu(double ua, double ub)
        {
            if (_tc.Gon) return;
            var mai = Mai; double rong = ub - ua;
            var cotU = _truc.Select(t => t.U).ToList();
            // Chỗ đặt: giữa các bước trục, tránh thân cột; mỗi tầng lệch nhau để không thẳng hàng.
            IEnumerable<double> Cho(double f, double xa = 5) => Enumerable.Range(0, 41).Select(k => f + (k % 2 == 0 ? 1 : -1) * ((k + 1) / 2) * 0.02).Where(v => v > 0.04 && v < 0.96)
                .Select(v => ua + rong * v).Where(u => !cotU.Any(c => Math.Abs(c - u) < xa * _s));
            if (_ngang) KyHieuLop("M1", Cho(0.62).Where(u => !mai.CuaTroi.Any(c => Math.Abs(u - US(c.YTim)) < c.Rong / 2 + c.Vuon + 6 * _s)).Select(u => P(u, mai.Zs(Kep(u / US(1)))))); else KyHieuLop("M1", Cho(0.62).Select(u => P(u, Math.Max(mai.Zs(Kep(_cat)), Z1))));
            if (mai.ChanMai is { } cm) KyHieuLop("T2", MepChanMai.OrderByDescending(m => US(m.S)).Select(m => P(US(m.S + m.Vao * cm.LungTam / 2), cm.ZDinh)));
            KyHieuLop("n1", Cho(0.72).Select(u => P(u, 0)));
            if (KT.NhieuTang is { } nt)
            {
                                foreach (var sn in nt.San)
                    foreach (var f in new[] { 0.28, 0.8 }) KyHieuLop("S1", Cho(f).Select(u => P(u, sn.Z)));
            }
            // Tên xưởng ở mỗi tầng.
            var san = new List<double> { 0 }; if (KT.NhieuTang is { } nt2) san.AddRange(nt2.San.Select(x => x.Z));
            for (int i = 0; i < san.Count; i++)
            {
                double tren = i + 1 < san.Count ? san[i + 1] : mai.CaoDoDinhCot;
                if (_m.CongTrinh.LaNhaVanPhong) { TenPhongCat(i + 1, san[i], tren); continue; }
                foreach (var (f, k) in new[] { (0.45, 0.55), (0.55, 0.55), (0.35, 0.55), (0.45, 0.7), (0.55, 0.7), (0.65, 0.55), (0.2, 0.55), (0.85, 0.55), (0.45, 0.3), (0.55, 0.3), (0.35, 0.3), (0.65, 0.3), (0.45, 0.2), (0.55, 0.2), (0.35, 0.2), (0.65, 0.2), (0.5, 0.8), (0.4, 0.8), (0.6, 0.8) })
                {
                    var c = new Chu { Lop = "KT-CHU", NoiDung = "XƯỞNG SẢN XUẤT", ViTri = P(Cho(f, 9).DefaultIfEmpty(ua + rong * f).First(), san[i] + (tren - san[i]) * k), ChieuCao = Co(2.2) * _s, CanLe = CanLe.Giua, KieuChu = "NX_GHICHU" };
                    var h = DoDacChu.HopBao(c).No(1.5 * _s);
                    if (_daDat.Any(o => o.Cat(h)) || _cuaThay.Any(o => o.Hop.Cat(h)) || _buongThay.Concat(LongBuongCat).Any(o => o.Cat(h))) continue;
                    Them(c); break;
                }
            }
            // "SLOPE i=…%" chạy theo mặt mái, mũi tên về phía thấp.
            if (!_ngang) return;
            foreach (var m in mai.Mat)
            {
                double yThap = m.ThapOY0 ? m.Y0 : m.Y1, yCao = m.ThapOY0 ? m.Y1 : m.Y0;
                var a = P(US(yCao + (yThap - yCao) * 0.42), 0); var bb = P(US(yCao + (yThap - yCao) * 0.42) + Math.Sign(US(yThap) - US(yCao)) * 9 * _s, 0);
                if (Math.Abs(US(yThap) - US(yCao)) < 24 * _s) continue;
                double Zm(double u) => mai.Zs(Kep(u / US(1))) + 1.6 * _s;
                var p = P(a.X, Zm(a.X)); var q = P(bb.X, Zm(bb.X));
                double l = (q - p).DoDai; var v = new Diem((q.X - p.X) / l, (q.Y - p.Y) / l);
                Duong("KT-KYHIEU", p, q);
                _to.Them(new ToMau("KT-KYHIEU", new[] { q, P(q.X - v.X * 2.4 * _s - v.Y * 0.4 * _s, q.Y - v.Y * 2.4 * _s + v.X * 0.4 * _s), P(q.X - v.X * 2.4 * _s + v.Y * 0.4 * _s, q.Y - v.Y * 2.4 * _s - v.X * 0.4 * _s) }, MauToMau.Dac));
                double goc = Math.Atan2(q.Y - p.Y, q.X - p.X) * 180 / Math.PI; if (goc > 90) goc -= 180; if (goc < -90) goc += 180;
                var c = new Chu { Lop = "KT-CHU", NoiDung = $"SLOPE i={So(mai.DoDoc)}%", ViTri = P((p.X + q.X) / 2, (p.Y + q.Y) / 2 + 0.8 * _s), ChieuCao = Co(1.8) * _s, Goc = goc, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_GHICHU" };
                if (!_daDat.Any(o => o.Cat(DoDacChu.HopBao(c)))) Them(c);
            }
        }

        // ───────────── vẽ ─────────────

        protected override void VeHinh()
        {
            double ext = 2 * _s;
            var tuong = _tuongCat.OrderBy(w => US(w.SNgoai)).ToList();
            double uNgoaiTrai = tuong.Count > 0 ? tuong.Min(w => Math.Min(US(w.SA), US(w.SB))) : Math.Min(US(S0), US(S1));
            double uNgoaiPhai = tuong.Count > 0 ? tuong.Max(w => Math.Max(US(w.SA), US(w.SB))) : Math.Max(US(S0), US(S1));
            double uTrongTrai = tuong.Count > 1 ? Math.Max(US(tuong[0].SA), US(tuong[0].SB)) : uNgoaiTrai;
            double uTrongPhai = tuong.Count > 1 ? Math.Min(US(tuong[tuong.Count - 1].SA), US(tuong[tuong.Count - 1].SB)) : uNgoaiPhai;

            VeNen(uNgoaiTrai, uNgoaiPhai, ext);

            VeTuongCat();
            VeTuongThay();
            VeBuongThangThay();
            VeOngThay();
            VePhuKienBen();
            VeKhung();
            VeCauTruc();
            VeMai();
            VeChanMai();
            VeTran();
            VeDenTreo();
            VeVanPhong();
            VeTuongVpCat();
            VeVachCat();
            VeRamCat();
            VeThangCat();
            VeSanXuong(uTrongTrai, uTrongPhai);
            VeKyHieuLopVaChu(uTrongTrai, uTrongPhai);
        }

        private void VeTuongCat()
        {
            foreach (var w in _tuongCat)
            {
                double ua = Math.Min(US(w.SA), US(w.SB)), ub = Math.Max(US(w.SA), US(w.SB));
                double zXay = Math.Min(w.W.CaoXay, w.ZTren);
                if (zXay > 0)
                {
                    var vung = DaGiac.TuHop(new Hop(ua, 0, ub, zXay));
                    ToVung("KT-MC-HATCH", vung, w.Lo, MauToMau.GachCheo, BuocHatchGach);
                    foreach (var m in DaGiac.TruLo(vung, w.Lo)) DaTuyen("KT-MC-CAT", m, true);
                }
                // Tấm bao che phía trên phần xây (hoặc cả chiều cao): dải mỏng ở mặt ngoài.
                double dTam = Math.Max(Math.Max(w.W.DayTam, 50), 0.4 * _sIn);
                double uN = US(w.SNgoai), uT = US(w.SNgoai + w.HuongTrong * dTam);
                double zDuoi = Math.Max(zXay, 0);
                if (w.ZTren > zDuoi + 1)
                {
                    var tam = DaGiac.TuHop(new Hop(Math.Min(uN, uT), zDuoi, Math.Max(uN, uT), w.ZTren));
                    foreach (var m in DaGiac.TruLo(tam, w.Lo)) DaTuyen("KT-MC-CAT", m, true);
                }
                // Lanh tô cửa bị cắt
                foreach (var h in w.Lo) Duong("KT-MC-THAY", P(h.XMin, h.YMin), P(h.XMax, h.YMin));
            }
            // Tường sênô bị cắt (mặt cắt ngang)
            if (_ngang && Mai.DiemMai == KieuDiemMai.Seno && Mai.Moc(TenCaoDo.DinhSeno) is CaoDoMoc sn)
                foreach (var y in new[] { -Bc, Bn + Bc - Mai.DaySeno })
                {
                    double ua = Math.Min(US(y), US(y + Mai.DaySeno)), ub = Math.Max(US(y), US(y + Mai.DaySeno));
                    double z0 = _tuongCat.Select(w => w.ZTren).DefaultIfEmpty(Mai.Zt(Math.Max(Mai.YMin, Math.Min(Mai.YMax, y)))).Max();
                    var p = DaGiac.TuHop(new Hop(ua, z0, ub, sn.CaoDo));
                    ToVung("KT-MC-HATCH", p, Array.Empty<Hop>(), MauToMau.GachCheo, BuocHatchGach);
                    DaTuyen("KT-MC-CAT", p, true);
                }
        }

        private void VeTuongThay()
        {
            foreach (var (sa, sb, z) in _xayThay)
            {
                double a = Math.Min(US(sa), US(sb)), b = Math.Max(US(sa), US(sb));
                a = Math.Max(a, _tuongCat.Count > 0 ? _tuongCat.Min(w => Math.Max(US(w.SA), US(w.SB))) : a);
                b = Math.Min(b, _tuongCat.Count > 1 ? _tuongCat.Max(w => Math.Min(US(w.SA), US(w.SB))) : b);
                var lo = _cuaThay.Select(c => c.Hop).Concat(_buongThay).Concat(BuongCheSau).Where(h => h.YMin < z && h.YMax > z).OrderBy(h => h.XMin).ToList();
                double u = a;
                foreach (var h in lo) { if (h.XMin > u) Duong("KT-MC-THAY", P(u, z), P(h.XMin, z)); u = Math.Max(u, h.XMax); }
                if (b > u) Duong("KT-MC-THAY", P(u, z), P(b, z));
            }
            foreach (var (h, c) in _cuaThay) VeCuaDung(h, c);
        }

        private string LopCot => K.LoaiKhung == LoaiKhung.Btct ? "KT-MC-BTCT" : "KT-KETCAU";

        /// <summary>Cột biên vát nhìn trong mặt phẳng khung: mép ngoài đứng, mép trong xiên từ chân (nhà nhiều tầng: từ mặt sàn trên cùng) tới dưới nách kèo.</summary>
        private void VeCotVat(double sa, double sb, CotKc c)
        {
            // Bề rộng cột kiến trúc (sa–sb) có thể khác tiết diện đã tính: giữ mép ngoài và tỷ lệ chân / đầu.
            double rongChan = (sb - sa) * c.TietDienChan!.H / c.TietDien.H;
            bool ngoaiB = c.LechVat > 0;
            double ca = ngoaiB ? sb - rongChan : sa, cb = ngoaiB ? sb : sa + rongChan;
            if (c.ChiVatTangTren)
            {
                // Các tầng dưới: cột không đổi tiết diện tới mặt sàn trên cùng.
                if (c.ChanCot != null) VeChanCotThep(US(sa), US(sb), c.ChanCot, c.TdChan, false);
                VeCotBeTong(US(sa), US(sb), c.ZBatDauVat, null);
            }
            else if (c.ChanCot != null) VeChanCotThep(US(ca), US(cb), c.ChanCot, c.TdChan, false);
            double z0 = c.ChiVatTangTren ? c.ZBatDauVat : 0;
            var ds = new List<Diem> { P(US(ca), z0), P(US(cb), z0), P(US(sb), c.ZHetVat), P(US(sb), Mai.Zt(Kep(sb))), P(US(sa), Mai.Zt(Kep(sa))), P(US(sa), c.ZHetVat) };
            DaTuyen(LopCot, ds.ToArray(), true);
        }

        private void VeKhung()
        {
            var mai = Mai;
            var kc = mai.KetCau;
            // Cột nhìn thấy
            foreach (var c in _cot)
            {
                double a = US(c.SA), b = US(c.SB);
                if (c.Vat != null) { VeCotVat(c.SA, c.SB, c.Vat); continue; }
                // Cột sau vách buồng thang vẫn vẽ: kèo ở đó được vẽ, bỏ cột thì đầu kèo treo lơ lửng.
                if (c.De != null) VeChanCotThep(a, b, c.De, c.Td!, c.TheoB);
                if (KeoTrenCot && _ngang) VeCotBeTong(a, b, c.Z1, CacDoc.FirstOrDefault(d => d.TaiBien && c.SA <= d.YThap + 1 && c.SB >= d.YThap - 1));
                else if (KT.NhieuTang != null) VeCotBeTong(a, b, _ngang ? mai.Zt(Kep((c.SA + c.SB) / 2)) : c.Z1, null);
                else if (_ngang)
                    DaTuyen(LopCot, new[] { P(a, 0), P(b, 0), P(b, mai.Zt(Kep(c.SB))), P(a, mai.Zt(Kep(c.SA))) }, true);
                else
                    DaTuyen(LopCot, new[] { P(a, 0), P(b, 0), P(b, c.Z1), P(a, c.Z1) }, true);
            }
            if (_ngang)
            {
                if (double.IsNaN(_tKhung)) return;
                if (KeoThep) { VeKeoThep(); return; }
                // Kèo giữa các mặt cột: mặt trên = Zt, mặt dưới = đáy kèo kể cả nách.
                var mat = MatCot;
                var bien = _cot.SelectMany(c => new[] { c.SA, c.SB }).OrderBy(x => x).ToList();
                var cotSx = _cot.OrderBy(c => c.SA).ToList();
                for (int i = 0; i + 1 < cotSx.Count; i++)
                {
                    double ya = cotSx[i].SB, yb = cotSx[i + 1].SA;
                    if (yb - ya < 100) continue;
                    var tren = new List<Diem>();
                    var duoi = new List<Diem>();
                    var ys = new List<double>();
                    for (double y = ya; y < yb; y += 200) ys.Add(y);
                    ys.Add(yb);
                    ys.AddRange(mai.Noc.Where(n => n > ya && n < yb));
                    ys.AddRange(mai.Mat.SelectMany(m => new[] { m.Y0, m.Y1 }).Where(n => n > ya && n < yb));
                    ys = ys.Distinct().OrderBy(y => y).ToList();
                    foreach (var y in ys) { tren.Add(P(US(y), mai.Zt(y))); duoi.Add(P(US(y), mai.ZDuoiKeo(y, mat))); }
                    DaTuyen("KT-KETCAU", tren, false);
                    DaTuyen("KT-KETCAU", duoi, false);
                }
            }
            else
            {
                // Kèo bị cắt tại mỗi trục ngang
                double zt = mai.Zt(Kep(_cat)), zd = ZDuoiKeo(_cat);
                foreach (var x in KeoThep ? XKhung : Luoi.TrucNgangChinh.Select(t => t.ToaDo).ToList())
                {
                    // Bỏ kèo chỉ khi cánh kèo lấn vào tường; kèo đầu hồi áp sát tường vẫn vẽ.
                    if (_tuongCat.Any(w => x > w.SA - kc.KeoB / 2 + 1 && x < w.SB + kc.KeoB / 2 - 1)) continue;
                    var p = DaGiac.TuHop(new Hop(US(x) - kc.KeoB / 2, zd, US(x) + kc.KeoB / 2, zt));
                    if (KeoThep) { VeKeoChuI(US(x), zd, zt, KeoTrenCot ? Math.Min(500 * Math.Min(1, CacDoc.Select(d => d.K).DefaultIfEmpty(1).Max()), 2 * Math.Min(x, Luoi.ChieuDai - x)) : kc.KeoB);
                        if (KeoTrenCot && _cot.Any(c => x > c.SA && x < c.SB))
                        {
                            // Bản đế, vữa đệm, bu lông neo trên đầu cột.
                            var c = _cot.First(q => x > q.SA && x < q.SB);
                            double a = Math.Min(US(c.SA), US(c.SB)), bb = Math.Max(US(c.SA), US(c.SB));
                            HinhChuNhat("KT-KETCAU", a, zd - DayDe, bb, zd);
                            var vua = DaGiac.TuHop(new Hop(a, zd - DayDe - DayVua, bb, zd - DayDe));
                            DaTuyen("KT-MC-THAY", vua, true);
                            _to.Them(new ToMau("KT-MC-HATCH", vua, MauToMau.BeTongLot) { TyLeMau = MauVatLieu.Vua(_sIn) });
                            foreach (var h in new[] { -1, 1 }) ChenNeo(P(US(x) + h * Math.Min(130, (bb - a) / 3), zd + DayCanh), -h);
                        }
                        continue;
                    }
                    DaTuyen("KT-MC-CAT", p, true);
                    _to.Them(new ToMau("KT-MC-HATCH", p, MauToMau.BeTong) { TyLeMau = MauVatLieu.TongThe(_sIn) });
                    // Phần kèo phía sau (giữa mặt cắt và hàng cột nhìn thấy) – đường thấy
                    if (!double.IsNaN(_tKhung))
                    {
                        double zd2 = ZDuoiKeoTai(_tKhung, 0);
                        if (zd2 < zd - 1) DaTuyen("KT-KETCAU", new[] { P(US(x) - kc.KeoB / 2, zd), P(US(x) - kc.KeoB / 2, zd2), P(US(x) + kc.KeoB / 2, zd2), P(US(x) + kc.KeoB / 2, zd) }, false);
                    }
                }
                // Giằng cột
                var ct = CauTrucThay;
                double zTren = ct?.ZVai ?? (_cot.Count > 0 ? _cot.Min(c => c.Z1) : mai.CaoDoDinhCot);
                foreach (var (a, b) in KhoangGiang())
                {
                    if (BuongCheSau.Any(h => Math.Min(h.XMax, Math.Max(US(a), US(b))) - Math.Max(h.XMin, Math.Min(US(a), US(b))) > 0.5 * Math.Abs(b - a))) continue; // vách buồng thang che gần hết khoang
                    var ca = _cot.Where(c => Math.Abs((c.SA + c.SB) / 2 - a) < 1).Select(c => c.SB).DefaultIfEmpty(a).First();
                    var cb = _cot.Where(c => Math.Abs((c.SA + c.SB) / 2 - b) < 1).Select(c => c.SA).DefaultIfEmpty(b).First();
                    double z0 = 300, z1 = zTren - 200;
                    Duong("KT-GIANG", P(US(ca), z0), P(US(cb), z1));
                    Duong("KT-GIANG", P(US(ca), z1), P(US(cb), z0));
                    if (ct.HasValue)
                    {
                        double z2 = ct.Value.C.CaoDoDinhRay + 200, z3 = ZDuoiKeoTai(_tKhung, 0) - 100;
                        if (z3 - z2 > 800) { Duong("KT-GIANG", P(US(ca), z2), P(US(cb), z3)); Duong("KT-GIANG", P(US(ca), z3), P(US(cb), z2)); }
                    }
                }
            }
        }

        private double Kep(double y) => Math.Max(Mai.YMin, Math.Min(Mai.YMax, y));

        private void VeCauTruc()
        {
            var qc = _m.QuyTacKienTruc.CauTruc;
            if (_ngang)
            {
                var mat = MatCot;
                foreach (var c in _cauTruc)
                {
                    double hDam = c.C.DamCauTruc?.ChieuCao ?? 500, bDam = c.C.DamCauTruc?.BeRongCanh ?? 250;
                    double hVai = c.C.VaiCot?.ChieuCao ?? 400;
                    double ray = c.C.CaoDoDinhRay;
                    foreach (var (r, huong) in new[] { (c.R1, 1), (c.R2, -1) })
                    {
                        // Mặt cột phía trong nhịp gần ray
                        double mc = mat.Where(m => m.Huong == huong).Select(m => m.YMat).OrderBy(y => Math.Abs(y - r)).FirstOrDefault();
                        double dau = r + huong * (bDam / 2 + 100);
                        // Vai cột (nhìn thấy)
                        DaTuyen("KT-KETCAU", new[] { P(US(mc), c.ZVai), P(US(dau), c.ZVai), P(US(dau), c.ZVai - hVai * 0.5), P(US(mc), c.ZVai - hVai) }, true);
                        // Dầm cầu trục, ray: bị cắt
                        var dam = DaGiac.TuHop(new Hop(Math.Min(US(r - bDam / 2), US(r + bDam / 2)), c.ZVai, Math.Max(US(r - bDam / 2), US(r + bDam / 2)), c.ZVai + hDam));
                        DaTuyen("KT-MC-CAT", dam, true);
                        _to.Them(new ToMau("KT-MC-HATCH", dam, MauToMau.GachCheo) { TyLeMau = 0.4 * _sIn, TruocCua = true });
                        foreach (var t in HinhCauTruc.Ray("KT-MC-CAT", P(US(r), ray), qc.ChieuCaoRay)) _to.Them(t);
                    }
                    // Cầu trục nhìn thẳng theo bản mẫu, kích thước theo Lk, Hk, B1
                    double z3 = ray + c.Hk, um = (US(c.R1) + US(c.R2)) / 2;
                    ChenCauTruc(HinhCauTruc.NhinThang(c.C.SucNang, Math.Abs(US(c.R2) - US(c.R1)), c.Hk, c.B1, ray - SanDuoi(ray)), P(Math.Min(US(c.R1), US(c.R2)), ray));
                    // Khe hở đứng: đỉnh cầu trục đến đáy kèo nhỏ nhất trên bề rộng cầu trục
                    double hoMin = double.MaxValue, yMin = c.R1;
                    for (double y = c.R1 - c.B1; y <= c.R2 + c.B1; y += 100)
                    {
                        double z = ZDuoiKeo(y) - z3;
                        if (z < hoMin) { hoMin = z; yMin = y; }
                    }
                    if (hoMin > 0 && hoMin < 1e6)
                    {
                        double u = US(yMin);
                        _to.Them(new KichThuocThang
                        {
                            Lop = "KT-KICHTHUOC", Goc = 90, KieuKichThuoc = _c.KichThuoc.Ten,
                            Diem1 = P(u, z3), Diem2 = P(u, z3 + hoMin), DiemDuongKichThuoc = P(u + (US(yMin) < um ? 1 : -1) * 4 * _s, z3),
                            NoiDungChu = $"{hoMin:0}",
                        });
                    }
                }
            }
            else if (CauTrucThay is var ctt && ctt.HasValue)
            {
                var c = ctt.Value;
                double hDam = c.C.DamCauTruc?.ChieuCao ?? 500, ray = c.C.CaoDoDinhRay;
                var dc = DoanChayCauTruc.Tinh(c.C, Luoi, _m.QuyTacKienTruc.CauTruc);
                double x0 = dc.X0, x1 = dc.X1;
                double ua = Math.Min(US(x0), US(x1)), ub = Math.Max(US(x0), US(x1));
                string L = "KT-CAUTRUC-MC";
                HinhChuNhat(L, ua, c.ZVai, ub, c.ZVai + hDam);
                Duong(L, P(ua, ray), P(ub, ray));
                foreach (var t in Luoi.TrucNgangChinh.Where(t => dc.Chua(t.ToaDo)))
                {
                    double u = US(t.ToaDo);
                    Duong(L, P(u, c.ZVai), P(u, c.ZVai + hDam));
                }
                // Chặn cuối ray hai đầu
                foreach (var (xc, h) in new[] { (dc.XChanDau, -1), (dc.XChanCuoi, +1) })
                {
                    var cc = _m.QuyTacKienTruc.CauTruc.ChanCuoiRay;
                    double a = US(xc), b = US(xc + h * cc.Dai), zr = c.ZVai + hDam;
                    HinhChuNhat(L, Math.Min(a, b), zr, Math.Max(a, b), zr + cc.H);
                }
                // Cầu trục nhìn đầu (giữa chiều dài nhà)
                ChenCauTruc(HinhCauTruc.NhinDau(c.C.SucNang, Math.Abs(c.R2 - c.R1), c.Hk, ray - SanDuoi(ray)), P(GiuaKhoang((ua + ub) / 2), ray));
            }
        }

        /// <summary>Mỗi cỡ cầu trục là một khối, trong CAD sửa một lần là đổi ở mọi chỗ có nó.</summary>
        private void ChenCauTruc(KhoiVe khoi, Diem viTri)
        {
            if (!_to.Khoi.ContainsKey(khoi.Ten)) _to.Khoi[khoi.Ten] = khoi;
            _to.Them(new ChenKhoi { Lop = HinhCauTruc.Lop, TenKhoi = khoi.Ten, ViTri = viTri });
            // Chữ và ký hiệu tránh dầm cầu trục và cụm xe con, móc, tay bấm.
            foreach (var h in HinhCauTruc.VungTranh(khoi)) _daDat.Add(new Hop(viTri.X + h.XMin, viTri.Y + h.YMin, viTri.X + h.XMax, viTri.Y + h.YMax));
        }

        /// <summary>Giữa khoang cột gần <paramref name="u"/> nhất, để cầu trục không vẽ chồng lên cột.</summary>
        private double GiuaKhoang(double u)
        {
            var t = Luoi.TrucNgangChinh.Select(x => US(x.ToaDo)).OrderBy(x => x).ToList();
            return t.Zip(t.Skip(1), (a, b) => (a + b) / 2).OrderBy(x => Math.Abs(x - u - 1)).DefaultIfEmpty(u).First();
        }

        /// <summary>Mặt sàn ngay dưới cao độ ray: nền xưởng hoặc sàn tầng.</summary>
        private double SanDuoi(double ray) => KT.NhieuTang is { } nt ? nt.San.Select(x => x.Z).Where(z => z < ray).DefaultIfEmpty(0).Max() : 0;

        /// <summary>Theo bản mẫu, xà gồ mái chính chạy liền dưới nóc gió, chỉ tôn mái bị khoét.</summary>
        private bool NocGioGiuXaGo => Mai.CuaTroi.All(c => c.Loai == LoaiThongGioMai.NocGio);

        private void VeMai()
        {
            var mai = Mai;
            double tonDay = mai.DaySongTon / mai.CosAlpha;
            if (_ngang)
            {
                bool CatCuaTroi(CuaTroiDinhVi c) => _cat >= Math.Min(c.X0, c.X1) - 1 && _cat <= Math.Max(c.X0, c.X1) + 1;
                var hong = mai.CuaTroi.Where(CatCuaTroi).Select(c => (A: c.YTim - c.Rong / 2, B: c.YTim + c.Rong / 2)).ToList();
                foreach (var m in mai.Mat)
                {
                    // Đoạn mặt mái trừ họng cửa trời
                    var (tonA, tonB) = mai.DoanTon(m);
                    var doan = new List<(double A, double B)> { (tonA, tonB) };
                    foreach (var (a, b) in hong)
                        doan = doan.SelectMany(d => d.B <= a || d.A >= b ? new[] { d } : new[] { (d.A, Math.Max(d.A, a)), (Math.Min(d.B, b), d.B) }).Where(d => d.Item2 - d.Item1 > 1).ToList();
                    foreach (var (a, b) in doan)
                    {
                        var p = new[] { P(US(a), mai.Zs(a) - tonDay), P(US(b), mai.Zs(b) - tonDay), P(US(b), mai.Zs(b)), P(US(a), mai.Zs(a)) };
                        DaTuyen("KT-MAI-VIEN", p, true);
                    }
                    if (KeoThep) continue; // xà gồ vẽ theo mẫu cùng kèo
                    // Xà gồ bị cắt
                    double rong = tonB - tonA;
                    int n = Math.Max(2, (int)Math.Ceiling(rong / 1500) + 1);
                    for (int k = 0; k < n; k++)
                    {
                        double y = tonA + 150 + (rong - 300) * k / (n - 1);
                        if (!NocGioGiuXaGo && hong.Any(h => y > h.A - 100 && y < h.B + 100)) continue;
                        double zt = m.Zt(Math.Max(m.Y0, Math.Min(m.Y1, y)));
                        HinhChuNhat("KT-MAI-VIEN", US(y) - 35, zt, US(y) + 35, zt + mai.KetCau.XaGoCao);
                    }
                }
                foreach (var mx in mai.MangXoi)
                {
                    double a = US(mx.Y - mx.Rong / 2), b = US(mx.Y + mx.Rong / 2);
                    // Máng sau tường chắn mái: thành phía tường cao hơn thành phía mái.
                    double tuongA = mx.SauTuong > 0 && mx.Y < Bn / 2 ? mx.SauTuong : mx.Sau, tuongB = mx.SauTuong > 0 && mx.Y >= Bn / 2 ? mx.SauTuong : mx.Sau;
                    DaTuyen("KT-MANGXOI", new[] { P(a, mx.CaoDoDay + tuongA), P(a, mx.CaoDoDay), P(b, mx.CaoDoDay), P(b, mx.CaoDoDay + tuongB) }, false);
                }
                foreach (var c in mai.CuaTroi.GroupBy(c => Math.Round(c.YTim)).Select(g => g.First()))
                {
                    if (c.Loai == LoaiThongGioMai.NocGio)
                    {
                        bool bi = mai.CuaTroi.Any(x => Math.Abs(x.YTim - c.YTim) < 1 && CatCuaTroi(x));
                        foreach (var g in HinhNocGio.Dung(c, mai))
                        {
                            if (!bi && g.Phan is (PhanNocGio.XaGoDo or PhanNocGio.XaGoMai)) continue;
                            DaTuyen(!bi ? "KT-MC-THAY" : g.Phan is PhanNocGio.TonMai or PhanNocGio.TonDiem or PhanNocGio.TonChan ? "KT-MAI-VIEN" : "KT-KETCAU", g.Bien.Select(q => P(US(q.Y), q.Z)).ToArray(), true);
                        }
                        continue;
                    }
                    string lop = mai.CuaTroi.Any(x => Math.Abs(x.YTim - c.YTim) < 1 && CatCuaTroi(x)) ? "KT-CUATROI" : "KT-MC-THAY";
                    double r = c.Rong / 2, yr = c.YTim, i = mai.DoDoc / 100;
                    double SheetZ(double y) => c.ZDiem + i * (r - Math.Abs(y - yr));
                    foreach (var s in new[] { -1, 1 })
                    {
                        double y = yr + s * r;
                        Duong(lop, P(US(y), mai.Zs(y)), P(US(y), SheetZ(y)));
                        // lá chớp
                        for (double z = mai.Zs(y) + 150; z < SheetZ(y) - 100; z += 150) Duong(lop, P(US(y) - 60, z), P(US(y) + 60, z - 60));
                    }
                    double ya = yr - r - c.Vuon, yb = yr + r + c.Vuon;
                    DaTuyen(lop, new[] { P(US(ya), SheetZ(ya) - tonDay), P(US(yr), SheetZ(yr) - tonDay), P(US(yb), SheetZ(yb) - tonDay), P(US(yb), SheetZ(yb)), P(US(yr), SheetZ(yr)), P(US(ya), SheetZ(ya)) }, true);
                }
            }
            else
            {
                double y = Kep(_cat);
                double zs = mai.Zs(y);
                double ua = Math.Min(US(mai.XMin), US(mai.XMax)), ub = Math.Max(US(mai.XMin), US(mai.XMax));
                // Đường cắt đi trong họng nóc gió: tôn mái chính hở suốt đoạn có nóc gió.
                var ngCat = mai.CuaTroi.Where(c => c.Loai == LoaiThongGioMai.NocGio && Math.Abs(c.YTim - y) < c.Rong / 2).ToList();
                foreach (var (a, b) in TuongDinhVi.CacDoanDac(ub - ua, ngCat.Select(c => (Math.Min(US(c.X0), US(c.X1)) - ua, Math.Max(US(c.X0), US(c.X1)) - ua))))
                    HinhChuNhat("KT-MAI-VIEN", ua + a, zs - tonDay, ua + b, zs);
                Duong("KT-MC-THAY", P(ua, zs - mai.DayMaiDung), P(ub, zs - mai.DayMaiDung));
                // Mái phía sau cao hơn mặt cắt: đường nóc nhìn thấy
                var ysSau = mai.Mat.SelectMany(m => new[] { m.Y0, m.Y1 }).Concat(mai.Noc).Where(v => _h * (v - _cat) > 0).ToList();
                if (ysSau.Count > 0)
                {
                    double zMax = ysSau.Max(v => mai.Zs(v));
                    if (zMax > zs + 1)
                    {
                        // Như mẫu: phần mái dốc lên phía sau thấy sóng tôn, đến đường nóc.
                        Duong("KT-MC-THAY", P(ua, zMax), P(ub, zMax));
                        ToVung("KT-MD-MAI", DaGiac.TuHop(new Hop(ua, zs, ub, zMax)), mai.CuaTroi.Select(c => new Hop(Math.Min(US(c.X0), US(c.X1)), Math.Min(c.ZChan, zs), Math.Max(US(c.X0), US(c.X1)), c.ZDinh)), MauToMau.NetDung, Math.Max(500, 0.6 * _sIn));
                    }
                }
                foreach (var c in mai.CuaTroi.Where(c => _h * (c.YTim - _cat) > -c.Rong / 2 - c.Vuon))
                {
                    double a = Math.Min(US(c.X0), US(c.X1)), b = Math.Max(US(c.X0), US(c.X1));
                    bool cat = Math.Abs(c.YTim - _cat) <= c.Rong / 2 + c.Vuon;
                    if (cat && c.Loai == LoaiThongGioMai.NocGio)
                    {
                        // Mái nóc bị cắt, nhìn thấy trụ từng khung, đỉnh tôn chân và chân diềm treo phía sau.
                        var g = HinhNocGio.Dung(c, mai);
                        double zt = c.ZDinh - mai.DoDoc / 100 * Math.Abs(_cat - c.YTim), hKeo = c.Thep.H / mai.CosAlpha, zk = zt - mai.DayMaiDung;
                        HinhChuNhat("KT-MAI-VIEN", a, zt - tonDay, b, zt);
                        var kc = _m.KetCau.NocGio.First(n => n.ViTri == c);
                        foreach (var d in kc.DamPhu.GroupBy(d => d.X0).Select(d => d.First()))
                        {
                            double zd = mai.Zt(c.YTim + HinhNocGio.TimTru(c));
                            HinhChuNhat("KT-MC-THAY", Math.Min(US(d.X0), US(d.X1)), zd - d.TietDien.H / mai.CosAlpha, Math.Max(US(d.X0), US(d.X1)), zd);
                        }
                        foreach (var x in kc.X)
                        {
                            double u = US(x), rc = c.Thep.B / 2;
                            HinhChuNhat("KT-KETCAU", u - rc, zk - hKeo, u + rc, zk);
                            if (Math.Abs(_cat - c.YTim) < HinhNocGio.TimTru(c)) HinhChuNhat("KT-MC-THAY", u - rc, mai.Zt(c.YTim + HinhNocGio.TimTru(c)), u + rc, zk - hKeo);
                        }
                        double zChan = g.Where(q => q.Phan == PhanNocGio.TonChan).Max(q => q.Bien.Max(p => p.Z)), zTreo = g.Where(q => q.Phan == PhanNocGio.TonDiem).Min(q => q.Bien.Min(p => p.Z));
                        Duong("KT-MC-THAY", P(a, zChan), P(b, zChan));
                        if (zTreo > zs) Duong("KT-MC-THAY", P(a, zTreo), P(b, zTreo));
                        foreach (var u in new[] { a, b }) Duong("KT-MAI-VIEN", P(u, zs), P(u, zt));
                        continue;
                    }
                    double z0 = Math.Max(c.ZChan, zs);
                    if (c.ZDinh > z0 + 1) HinhChuNhat(cat ? "KT-CUATROI" : "KT-MC-THAY", a, z0, b, c.ZDinh);
                }
            }
        }

        /// <summary>Xưởng nhiều tầng: sàn BTCT các tầng bị cắt (trừ lỗ sàn trên đường cắt), dầm sàn nhìn thấy; dốc xe bị cắt (mặt cắt ngang).</summary>
        private void VeSanXuong(double ua, double ub)
        {
            if (KT.NhieuTang is not { } nt) return;
            double day = nt.DaySan;
            foreach (var sn in nt.San)
            {
                var doanSan = DoanSan(sn, ua, ub);
                // Sàn và dầm bê tông bị cắt là một khối: một đường bao, một hatch.
                var dam = DamCat(nt, sn.Z - day, doanSan);
                bool dinhKhoi = K.LoaiKhung == LoaiKhung.Btct;
                foreach (var (sa, sb) in doanSan)
                {
                    var bien = new List<Diem> { P(sa, sn.Z), P(sa, sn.Z - day) };
                    if (dinhKhoi)
                        foreach (var h in dam.Where(h => h.XMin >= sa - 1 && h.XMax <= sb + 1).OrderBy(h => h.XMin))
                            bien.AddRange(new[] { P(h.XMin, sn.Z - day), P(h.XMin, h.YMin), P(h.XMax, h.YMin), P(h.XMax, sn.Z - day) });
                    bien.Add(P(sb, sn.Z - day)); bien.Add(P(sb, sn.Z));
                    BeTongCat(bien);
                }
                if (!dinhKhoi) foreach (var h in dam) DaTuyen("KT-KETCAU", DaGiac.TuHop(h), true);
                VeDamThay(nt, sn.Z - day, doanSan, dam);
            }
            if (_ngang && nt.DocXe is { } dx && _cat > dx.XDau && _cat < dx.XCuoi)
            {
                double z = dx.ZTai(_cat);
                double a = Math.Min(US(dx.Y0), US(dx.Y1)), b = Math.Max(US(dx.Y0), US(dx.Y1));
                BeTongCat(DaGiac.TuHop(new Hop(a, z - dx.DayBan, b, z)));
                Duong("KT-MC-THAY", P(a, z), P(a, z + 1100));
                Duong("KT-MC-THAY", P(b, z), P(b, z + 1100));
            }
        }

        /// <summary>Các đoạn bản sàn bị cắt trong khoảng ua–ub (trừ lỗ thang, lỗ kỹ thuật).</summary>
        private List<(double A, double B)> DoanSan(SanTangDinhVi sn, double ua, double ub)
        {
            // Các lỗ sàn cắt qua mặt phẳng cắt → ngắt bản sàn
            var lo = sn.Lo.Where(l => _ngang ? _cat > l.X0 && _cat < l.X1 : _cat > l.Y0 && _cat < l.Y1)
                .Select(l => (A: Math.Min(US(_ngang ? l.Y0 : l.X0), US(_ngang ? l.Y1 : l.X1)), B: Math.Max(US(_ngang ? l.Y0 : l.X0), US(_ngang ? l.Y1 : l.X1)))).OrderBy(l => l.A).ToList();
            double a = ua;
            var doanSan = new List<(double A, double B)>();
            foreach (var seg in lo.Append((A: ub, B: ub)))
            {
                double b = Math.Min(seg.A, ub);
                if (b > a + 1)
                {
                    doanSan.Add((a, b));
                }
                a = Math.Max(a, seg.B);
            }
            return doanSan;
        }

        /// <summary>Bê tông bị cắt: đường bao và hatch bê tông của bản vẽ mẫu.</summary>
        private void BeTongCat(IReadOnlyList<Diem> bien)
        {
            DaTuyen("KT-MC-BTCT", bien, true);
            _to.Them(new ToMau("KT-MC-HATCH", bien, MauToMau.BeTong) { TyLeMau = MauVatLieu.TongThe(_sIn) });
        }

        private List<double> XKhung => BoTriCot.NhomKhung(_m.Cot).Select(g => g.Key).ToList();

        /// <summary>
        /// Dầm sàn bị cắt dưới bản sàn (đáy sàn zDay). Dầm chính nằm trong khung ngang (trục ngang), dầm phụ dọc nhà:
        /// dầm nằm trên mặt phẳng cắt cho dải dầm giữa các cột, dầm cắt ngang qua cho tiết diện.
        /// </summary>
        private List<Hop> DamCat(NhieuTangDinhVi nt, double zDay, List<(double A, double B)> doan)
        {
            var kq = new List<Hop>();
            if (nt.DamChinhH <= 0) return kq;
            var (hDoc, bDoc, viTriDoc) = _ngang ? (nt.DamChinhH, nt.DamChinhB, XKhung) : (nt.DamPhuH, nt.DamPhuB, nt.YDamPhu);
            var (hNgang, bNgang, viTriNgang) = _ngang ? (nt.DamPhuH, nt.DamPhuB, nt.YDamPhu) : (nt.DamChinhH, nt.DamChinhB, XKhung);
            bool catDoc = viTriDoc.Any(v => Math.Abs(v - _cat) <= bDoc / 2);
            // Cột bị mặt phẳng cắt đi qua: dầm không chồng lên.
            var cotCat = _m.Cot.Where(c => Math.Abs((_ngang ? c.X : c.Y) - _cat) <= (_ngang ? c.KichThuocX : c.KichThuocY) / 2 + 1)
                .Select(c => { double u = US(_ngang ? c.Y : c.X), r = (_ngang ? c.KichThuocY : c.KichThuocX) / 2; return (A: u - r, B: u + r); })
                .OrderBy(c => c.A).ToList();
            foreach (var (a, b) in doan)
            {
                if (catDoc)
                {
                    double a1 = a;
                    foreach (var c in cotCat.Where(c => c.B > a && c.A < b).Append((A: b, B: b)))
                    {
                        double b1 = Math.Min(c.A, b);
                        if (b1 > a1 + 1) kq.Add(new Hop(a1, zDay - hDoc, b1, zDay));
                        a1 = Math.Max(a1, c.B);
                    }
                    continue; // dầm ngang đã nằm trong dải dầm bị cắt
                }
                foreach (var v in viTriNgang)
                {
                    double u = US(v);
                    if (u - bNgang / 2 < a - 1 || u + bNgang / 2 > b + 1) continue;
                    if (cotCat.Any(c => c.B > u - bNgang / 2 - 1 && c.A < u + bNgang / 2 + 1)) continue;
                    kq.Add(new Hop(u - bNgang / 2, zDay - hNgang, u + bNgang / 2, zDay));
                }
            }
            return kq;
        }

        /// <summary>Mép dưới dầm nhìn thấy phía sau, ngắt ở cột và ở dầm bị cắt nằm trước.</summary>
        private void VeDamThay(NhieuTangDinhVi nt, double zDay, List<(double A, double B)> doan, List<Hop> dam)
        {
            if (nt.DamChinhH <= 0) return;
            var (h, bDoc, viTri) = _ngang ? (nt.DamChinhH, nt.DamChinhB, XKhung) : (nt.DamPhuH, nt.DamPhuB, nt.YDamPhu);
            if (viTri.Any(v => Math.Abs(v - _cat) <= bDoc / 2)) return;
            double z = zDay - h;
            var che = _cot.Select(c => (A: Math.Min(US(c.SA), US(c.SB)), B: Math.Max(US(c.SA), US(c.SB)))).Concat(dam.Where(d => d.YMin <= z + 1).Select(d => (A: d.XMin, B: d.XMax))).OrderBy(c => c.A).ToList();
            foreach (var (a, b) in doan)
            {
                double u = a;
                foreach (var c in che.Where(c => c.B > a && c.A < b).Append((A: b, B: b)))
                {
                    if (Math.Min(c.A, b) > u + 50) Duong("KT-MC-THAY", P(u, z), P(Math.Min(c.A, b), z));
                    u = Math.Max(u, c.B);
                }
            }
        }

        /// <summary>Phần đứng của hình bị sàn, dầm cắt phía trước che khuất.</summary>
        private List<Hop> CheBoiSan
        {
            get
            {
                if (_cheSan != null) return _cheSan;
                _cheSan = new List<Hop>();
                if (KT.NhieuTang is not { } nt) return _cheSan;
                double ua = Math.Min(US(S0), US(S1)), ub = Math.Max(US(S0), US(S1));
                foreach (var sn in nt.San)
                {
                    var doan = DoanSan(sn, ua, ub);
                    foreach (var (a, b) in doan) _cheSan.Add(new Hop(a, sn.Z - nt.DaySan, b, sn.Z));
                    _cheSan.AddRange(DamCat(nt, sn.Z - nt.DaySan, doan));
                }
                return _cheSan;
            }
        }
        private List<Hop>? _cheSan;

        /// <summary>Đường đứng trừ các đoạn nằm sau sàn, dầm bị cắt và sau thang bộ.</summary>
        private void DuongDung(string lop, double u, double z0, double z1)
        {
            double z = z0;
            foreach (var h in CheBoiSan.Where(h => u >= h.XMin - 1 && u <= h.XMax + 1 && h.YMax > z0 && h.YMin < z1).OrderBy(h => h.YMin).ThenByDescending(h => h.YMax))
            {
                if (h.YMin > z + 1) NetThay(new[] { P(u, z), P(u, h.YMin) }, false, CheBoiThang, lop);
                z = Math.Max(z, h.YMax);
            }
            if (z1 > z + 1) NetThay(new[] { P(u, z), P(u, z1) }, false, CheBoiThang, lop);
        }

        /// <summary>Cột bê tông nhìn thấy, ngắt ở sàn; dưới đầu kèo cột biên có vai đỡ bản đế như mẫu (cao 500, vát 45°).</summary>
        private void VeCotBeTong(double a, double b, double zDinh, DocKeo? bien)
        {
            double u0 = Math.Min(a, b), u1 = Math.Max(a, b);
            if (bien != null && DaiDe(bien) + 10 > u1 - u0 + 1)
            {
                double ngoai = US(bien.YThap), trong = US(bien.YThap + bien.Len * (DaiDe(bien) + 10));
                int h = Math.Sign(trong - ngoai);
                double cot = h > 0 ? u1 : u0, vat = Math.Abs(trong - cot), zv = zDinh - 500 - vat;
                DuongDung(LopCot, h > 0 ? u0 : u1, 0, zDinh);
                DuongDung(LopCot, cot, 0, zv);
                DaTuyen(LopCot, new[] { P(h > 0 ? u0 : u1, zDinh), P(trong, zDinh), P(trong, zDinh - 500), P(cot, zv) }, false);
                return;
            }
            DuongDung(LopCot, u0, 0, zDinh); DuongDung(LopCot, u1, 0, zDinh);
            Duong(LopCot, P(u0, zDinh), P(u1, zDinh));
        }

        private void VeVanPhong()
        {
            if (VanPhongCat is not (double s0, double s1) || _m.CongTrinh.KhoiVanPhong is not KhoiVanPhong vp) return;
            double a = Math.Min(US(s0), US(s1)), b = Math.Max(US(s0), US(s1));
            foreach (var w in _tuongCat)
            {
                double wa = Math.Min(US(w.SA), US(w.SB)), wb = Math.Max(US(w.SA), US(w.SB));
                if (wb > a && wa < b) { if (wa <= a + 1) a = wb + 1; else b = Math.Min(b, wa - 1); }
            }
            double zKeo = ZDuoiKeo(_ngang ? (s0 + s1) / 2 : _cat);
            for (int t = 2; t <= vp.SoTang + 1; t++)
            {
                double z = CotTang(t);
                if (t == vp.SoTang + 1 && !vp.LaNgoaiXuong() && z > zKeo - 300) continue; // mái văn phòng nằm dưới mái xưởng: không có sàn mái riêng
                BeTongCat(DaGiac.TuHop(new Hop(a, z - 120, b, z)));
            }
        }

        // ───────────── bảng ─────────────

        protected override List<BangChuanBi> BangRieng()
        {
            var ds = new List<string>(Q.GhiChuChung.Select(_m.CongTrinh.ChuTheoNha))
            {
                $"Vị trí mặt cắt {_kh.Ten} theo ký hiệu trên mặt bằng kiến trúc và mặt bằng mái.",
            };
            var kq = new List<BangChuanBi> { BangGhiChuChung(ds) };
            if (_cauTao.Count > 0)
            {
                double W = _c.KhungTen.Rong;
                var b = new BangChuanBi { TieuDe = "CẤU TẠO", CoHangTieuDe = true, Cot = new() { new(16, true), new(W - 16) } };
                b.Hang.Add(new[] { "KÝ HIỆU", "NỘI DUNG" });
                string Gop(string nd) => string.Join("; ", nd.Split('\n').Select(x => x.TrimStart('-', ' ')).Where(x => x != ""));
                foreach (var (ma, nd) in _cauTao.Where(c => c.Ma != "").OrderBy(c => c.Ma switch { "M1" => 0, "S1" => 1, "n1" => 2, _ => 3 }))
                    b.Hang.Add(new[] { ma, HoaDau(Gop(nd)) + "." });
                // Phần không có ký hiệu trên hình (khung, máng, cầu trục, giằng…) gộp một hàng.
                var khac = _cauTao.Where(c => c.Ma == "").Select(c => HoaDau(Gop(c.NoiDung))).ToList();
                if (khac.Count > 0) b.Hang.Add(new[] { "Khác", string.Join(". ", khac) + "." });
                b.Cao = GiayTam.DoCaoBang(b.Cot, b.Hang);
                kq.Add(b);
            }
            return kq;
        }
    }
}
