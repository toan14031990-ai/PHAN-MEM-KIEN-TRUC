using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Tờ "MẶT ĐỨNG TRỤC …" của một mặt nhà, nhìn từ ngoài vào theo ký hiệu mặt đứng đặt trên mặt bằng kiến trúc (mốc 2).
    /// Vùng tường xây / tôn / panel / ốp hatch theo vật liệu và trừ lỗ cửa, cửa theo mã, ống thoát nước, mái và cửa trời nhìn thấy,
    /// cao độ lấy từ mô hình mái.</summary>
    public sealed partial class MatDung : HinhDungCoSo
    {
        private readonly MatDungKyHieu _kh;
        private readonly string _toThongKe;
        private readonly bool _doc;          // mặt dọc nhà (tường chạy theo X)
        private readonly bool _phiaDau;      // mặt nằm phía trục đầu (A hoặc 1)
        private readonly List<TuongDinhVi> _tuong;

        public MatDung(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc, int chiSo, string kyHieuToThongKe = "")
            : base(m, c, tc, m.KienTruc.MatDung[chiSo].HuongNhin)
        {
            _kh = m.KienTruc.MatDung[chiSo];
            _toThongKe = kyHieuToThongKe;
            _doc = Math.Abs(_n.Y) > 0.5;
            _phiaDau = _doc ? _n.Y > 0 : _n.X > 0;
            _tuong = m.KienTruc.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == _kh.Truc).ToList();
        }

        protected override string TieuDeTo => _kh.Ten;
        protected override string KyHieuTo() => _tc.KyHieu ?? "";

        private double L => DaiNha;
        private double Bn => RongNha;
        private double Bc => BaoChe;
        /// <summary>Toạ độ hình chiếu của vị trí s dọc mặt (X với mặt dọc, Y với mặt hồi).</summary>
        private double UOf(double s) => _doc ? s * _r.X : s * _r.Y;
        private double SOf(double u) => _doc ? u / _r.X : u / _r.Y;
        private double MatNgoai => _doc ? (_phiaDau ? -Bc : Bn + Bc) : (_phiaDau ? -Bc : L + Bc);

        private double CotTang(int t)
        {
            if (KT.NhieuTang is { } nt) return t <= 1 ? 0 : nt.ZTang(Math.Min(t, nt.SoTang));
            var vp = _m.CongTrinh.KhoiVanPhong;
            if (t <= 1 || vp == null) return 0;
            double z = vp.CotNenTang1;
            for (int i = 1; i < t; i++) z += vp.CaoTang(i);
            return z;
        }

        private double San => Mai.Moc(TenCaoDo.San)?.CaoDo ?? -150;

        // Hình học chuẩn bị
        private readonly List<(Hop Hop, CuaDinhVi Cua)> _lo = new();
        private readonly List<(Hop Hop, OngThoatNuocDinhVi Ong)> _ong = new();
        private readonly List<(Hop Hop, OpTrangTriDinhVi Op)> _op = new();
        private readonly List<Hop> _hopThu = new();
        private double _u0Nha, _u1Nha;
        private readonly List<Hop> _canopy = new();
        private readonly List<(Diem Tren, Diem Duoi)> _treo = new();
        /// <summary>Trang trí mặt tiền, chỉ có ở mặt đứng của mặt tiền.</summary>
        private MatTien? _mt;

        protected override void ChuanBi()
        {
            var mai = Mai;
            double s0 = -Bc, s1 = (_doc ? L : Bn) + Bc;
            double r0 = _doc ? mai.XMin : mai.YMin, r1 = _doc ? mai.XMax : mai.YMax;
            _u0Nha = Math.Min(UOf(s0), UOf(s1)); _u1Nha = Math.Max(UOf(s0), UOf(s1));
            U0 = Math.Min(_u0Nha, Math.Min(UOf(r0), UOf(r1)));
            U1 = Math.Max(_u1Nha, Math.Max(UOf(r0), UOf(r1)));
            Z0 = San;
            Z1 = new[] { mai.DinhMai, mai.CuaTroi.Select(c => c.ZDinh).DefaultIfEmpty(0).Max(), mai.Moc(TenCaoDo.DinhSeno)?.CaoDo ?? 0, mai.ChanMai?.ZDinh ?? 0, KT.OpTrangTri.Where(o => o.Truc == _kh.Truc).Select(o => o.Z1).DefaultIfEmpty(0).Max() }.Max();
            ChuanBiVanPhongNgoai();

            // Lỗ cửa, ống, ốp
            foreach (var c in KT.Cua.Where(c => c.Tuong != null && _tuong.Contains(c.Tuong)))
            {
                double uc = U(c.Tam), z = CotTang(c.Tang) + c.CaoDoBau;
                var hc = new Hop(uc - c.Rong / 2, z, uc + c.Rong / 2, z + c.Cao);
                if (_vpTruoc && _vpHop is Hop vh && hc.XMax > vh.XMin && hc.XMin < vh.XMax && hc.YMin < vh.YMax) continue; // bị khối văn phòng che
                _lo.Add((hc, c));
            }
            foreach (var o in mai.Ong.Where(o => !o.TrongNha && ThayOng(o)))
            {
                double uo = U(new Diem2(o.X, o.Y));
                _ong.Add((new Hop(uo - o.DuongKinh / 2, San + 150, uo + o.DuongKinh / 2, o.ZDauOng), o));
                if (o.HopThu is (double h0, double h1)) _hopThu.Add(new Hop(uo - TuongChanMaiDinhVi.HopRong / 2, h0, uo + TuongChanMaiDinhVi.HopRong / 2, h1));
            }
            foreach (var o in KT.OpTrangTri.Where(o => o.Truc == _kh.Truc))
            {
                double a = UOf(o.S0), b = UOf(o.S1);
                _op.Add((new Hop(Math.Min(a, b), o.Z0, Math.Max(a, b), o.Z1), o));
            }

            if (MatTien.Dung(_m, _c) is { } mt && mt.Truc == _kh.Truc) { _mt = mt; Z1 = Math.Max(Z1, mt.Khung.Z1); }
            foreach (var c in PhuKienMau.Canopy(_m, _c).Where(c => c.PhapTuyen.Nhan(_n) < -0.5))
            {
                double uc = U(c.Tam), z = c.ZDay;
                var hc = new Hop(Math.Max(_u0Nha, uc - c.Dai / 2), z, Math.Min(_u1Nha, uc + c.Dai / 2), z + _c.MatDung.CanopyCao);
                if (_lo.Any(l => l.Hop.Cat(hc))) continue;
                _canopy.Add(hc);
                double dau = UOf(1) > UOf(0) == (c.Huong.X + c.Huong.Y > 0) ? 1 : -1;
                _treo.AddRange(c.Treo.Select(t => (P(uc + dau * t.Tren.Doc, t.Tren.Z), P(uc + dau * t.Duoi.Doc, t.Duoi.Z))));
            }
            _mepNha = (_u0Nha, _u1Nha);
            ChuanBiPhuKienBen(_u0Nha, _u1Nha);
            if (!_tc.Gon) foreach (var (h, _) in _lo.Where(l => l.Cua.Tang == 1 && !(l.Cua.Loai == LoaiCua.Louver && l.Hop.YMin > 3000))) { _mepCua.Add(h.XMin); _mepCua.Add(h.XMax); }

            // Cao độ
            _cotCao.Add((San, TenCaoDo.San));
            _cotCao.Add((0, TenCaoDo.Nen));
            if (KT.NhieuTang is { } ntc)
            {
                foreach (var st in ntc.San) _cotCao.Add((st.Z, $"SÀN TẦNG {st.Tang}"));
            }
            else if (_tuong.Any(w => w.TangDen > 1) && _m.CongTrinh.KhoiVanPhong is KhoiVanPhong vp)
                for (int t = 2; t <= vp.SoTang; t++) _cotCao.Add((CotTang(t), $"SÀN TẦNG {t} VĂN PHÒNG"));
            double yTruc = _phiaDau ? 0 : Bn;
            if (_doc)
            {
                double zCot = Math.Round(mai.Zt(yTruc));
                _cotCao.Add((zCot, Math.Abs(zCot - mai.CaoDoDinhCot) < 1 ? TenCaoDo.DinhCot : TenCaoDo.DinhCotCao));
            }
            else
            {
                _cotCao.Add((mai.CaoDoDinhCot, TenCaoDo.DinhCot));
                if (mai.Moc(TenCaoDo.DinhCotCao) is CaoDoMoc cc) _cotCao.Add((cc.CaoDo, cc.Ten));
            }
            if (mai.ChanMai is { } cm) _cotCao.Add((Math.Round(cm.ZDinh), TenCaoDo.DinhChanMai));
            if (_doc ? ZSilhouette > ZDayMaiThay + 1 : !ChanMaiKin) _cotCao.Add((Math.Round(mai.DinhMai), TenCaoDo.DinhMai));
            if (_mt is { Mau: MauMatTien.ThapGoc }) _cotCao.Add((Math.Round(_mt.Khung.Z1), "ĐỈNH THÁP MẶT TIỀN"));
            if (mai.CuaTroi.Count > 0) _cotCao.Add((Math.Round(mai.CuaTroi.Max(c => c.ZDinh)), TenCaoDo.DinhThongGio(mai)));
            if (_doc && mai.Moc(TenCaoDo.DinhSeno) is CaoDoMoc sn) _cotCao.Add((sn.CaoDo, TenCaoDo.DinhSeno));

            // Trục
            foreach (var t in _doc ? Luoi.TrucNgang : Luoi.TrucDoc) _truc.Add((UOf(t.ToaDo), t.Ten));

            ChuanBiGhiChu();
        }

        private bool ThayOng(OngThoatNuocDinhVi o) => _doc
            ? (_phiaDau ? o.Y < 0 : o.Y > Bn)
            : Math.Abs(o.X - (_phiaDau ? 0 : L)) < 1 && (o.Y < 0 || o.Y > Bn);

        /// <summary>Mép mái phía mặt này (Y) với mặt dọc.</summary>
        private double MepMai => _phiaDau ? Mai.YMin : Mai.YMax;
        /// <summary>Đỉnh đường bóng mái nhìn từ mặt dọc.</summary>
        private double ZSilhouette => Mai.Mat.Max(m => Math.Max(m.Zt0, m.Zt1)) + Mai.DayMaiDung;
        private bool CoMangPhiaNay => Mai.MangXoi.Any(x => !x.Giua && (_phiaDau ? x.Y < Bn / 2 : x.Y > Bn / 2));
        private MangXoiDinhVi? MangPhiaNay => Mai.MangXoi.FirstOrDefault(x => !x.Giua && (_phiaDau ? x.Y < Bn / 2 : x.Y > Bn / 2));
        /// <summary>Tường chắn mái che hết mái chính (đỉnh tường không thấp hơn tôn ở nóc).</summary>
        private bool ChanMaiKin => Mai.ChanMai is { } c && ZSilhouette <= c.ZDinh + 1;
        private bool Seno => Mai.DiemMai == KieuDiemMai.Seno;
        private double ZSeno => Mai.Moc(TenCaoDo.DinhSeno)?.CaoDo ?? 0;

        // ───────────── vùng vật liệu ─────────────

        private sealed record Vung(List<Diem> Bien, string Loai, string GhiChu, List<Hop> Lo, (byte R, byte G, byte B) Mau);

        private string HoanThien(string khoa, double day, string? maMau)
        {
            var q = _m.QuyTacKienTruc.MatDung;
            var t = q.HoanThien.TryGetValue(khoa, out var v) ? v : khoa;
            t = t.Replace("{day}", So(day));
            var mau = string.IsNullOrWhiteSpace(maMau) ? (q.MauMacDinh.TryGetValue(khoa, out var m) ? m : "") : maMau;
            return string.IsNullOrWhiteSpace(mau) ? t : $"{t}, màu {mau}";
        }

        private List<Vung> CacVung()
        {
            var ds = new List<Vung>();
            var loCua = _lo.Select(l => l.Hop).Concat(_ong.Select(o => o.Hop)).Concat(_hopThu).ToList();
            var loTuong = loCua.Concat(_op.Select(o => o.Hop)).Concat(VungMatTien()).ToList();
            var sx = _tuong.OrderBy(w => Math.Min(U(w.Dau), U(w.Cuoi))).ToList();
            for (int i = 0; i < sx.Count; i++)
            {
                var w = sx[i];
                double ua = Math.Min(U(w.Dau), U(w.Cuoi)), ub = Math.Max(U(w.Dau), U(w.Cuoi));
                if (i == 0) ua = _u0Nha;
                if (i == sx.Count - 1) ub = _u1Nha;
                double zXay = w.CaoXay;
                if (zXay > 0)
                {
                    string k = w.VatLieu switch { VatLieuCat.GachDac => "GachDac", VatLieuCat.GachRong => "GachRong", _ => "Block" };
                    foreach (var p in VungDinh(ua, ub, San, zXay)) ds.Add(new Vung(p, "XAY", HoanThien(k, w.Day, w.MaMauXay), loTuong, MauMatNgoai.Mang(w.MaMauXay, zXay <= CaoChanTuong ? MauMatNgoai.ChanTuong : MauMatNgoai.TuongSon)));
                }
                var tam = w.LoaiTam == LoaiTamBaoChe.Khong ? LoaiTamBaoChe.Ton1Lop : w.LoaiTam;
                double zDuoi = Math.Max(San, zXay);
                foreach (var p in VungDinh(ua, ub, zDuoi, double.NaN))
                    ds.Add(new Vung(p, tam == LoaiTamBaoChe.Ton1Lop ? "TON" : "PANEL", HoanThien(tam.ToString(), tam == LoaiTamBaoChe.Ton1Lop ? Math.Max(w.DayTam, 0.45) : w.DayTam, TenMauTam(w)), loTuong, MauTam(w)));
            }
            // Tường sênô phía mặt dọc.
            if (_doc && Seno)
            {
                double zT = Mai.Zt(_phiaDau ? 0 : Bn);
                ds.Add(new Vung(DaGiac.TuHop(new Hop(_u0Nha, ZTuong(0), _u1Nha, ZSeno)), "XAY", HoanThien("Seno", 0, null), loTuong, MauMatNgoai.TuongSon));
            }
            foreach (var (h, o) in _op) ds.Add(new Vung(DaGiac.TuHop(h), "OP", o.VatLieu, loCua, MauMatNgoai.Mang(o.VatLieu, MauMatNgoai.DaiOp)));
            return ds;
        }

        /// <summary>Màu tấm tường: màu người dùng ghi, mặt tiền vách kính một màu ghi, còn lại là mảng sáng.</summary>
        private (byte R, byte G, byte B) MauTam(TuongDinhVi w) => string.IsNullOrWhiteSpace(w.MaMauTren) && _mt is { LaKinh: true } ? MauMatNgoai.TamMatTien
            : MauMatNgoai.Mang(string.IsNullOrWhiteSpace(w.MaMauTren) && _doc && TuongXenKe.Mang(_m, _kh.Truc).Count > 1 ? _m.CongTrinh.KienTruc?.MauTuongSang : w.MaMauTren, MauMatNgoai.TamSang);
        /// <summary>Tên màu ghi chú cho tấm tường; mặt phối hai màu thì ghi màu nền là mảng sáng, mảng đậm có ghi chú riêng.</summary>
        private string? TenMauTam(TuongDinhVi w)
        {
            var kt = _m.CongTrinh.KienTruc;
            if (!string.IsNullOrWhiteSpace(w.MaMauTren) || string.IsNullOrWhiteSpace(kt?.MauTuongSang) || !_doc || TuongXenKe.Mang(_m, _kh.Truc).Count < 2) return w.MaMauTren;
            return kt!.MauTuongSang!.Trim();
        }
        private (byte R, byte G, byte B) MauMai => MauMatNgoai.Mang(Mai.MauTon, MauMatNgoai.TonMai);

        /// <summary>Cao độ đỉnh tường bao tại vị trí u (dưới mặt kèo/xà gồ).</summary>
        private double ZTuong(double u)
        {
            if (_doc) return Mai.ZDinhTuong(Mai.Zt(_phiaDau ? -Bc : Bn + Bc));
            double y = SOf(u);
            return Mai.ZDinhTuong(Mai.Zt(Math.Max(Mai.YMin, Math.Min(Mai.YMax, y))));
        }

        /// <summary>Vùng tường từ zDuoi lên đỉnh zTren (NaN = đến mặt dưới mái), không vượt mái; chia theo từng mặt mái với mặt hồi để mỗi mảnh là đa giác lồi.</summary>
        private IEnumerable<List<Diem>> VungDinh(double ua, double ub, double zDuoi, double zTren)
        {
            if (_doc || (!double.IsNaN(zTren) && Math.Min(ZTuong(ua), ZTuong(ub)) >= zTren && Mai.Mat.All(m => Math.Min(m.Zt0, m.Zt1) >= zTren)))
            {
                double zt = double.IsNaN(zTren) ? ZTuong(0) : Math.Min(zTren, ZTuong(0));
                if (!_doc) zt = zTren;
                if (zt > zDuoi + 1) yield return DaGiac.TuHop(new Hop(ua, zDuoi, ub, zt));
                yield break;
            }
            if (ChanMaiKin)
            {
                // Tường hồi cũng chạy phẳng tới đỉnh tường chắn mái.
                double zt = double.IsNaN(zTren) ? Mai.ChanMai!.ZDinh : Math.Min(zTren, Mai.ChanMai!.ZDinh);
                if (zt > zDuoi + 1) yield return DaGiac.TuHop(new Hop(ua, zDuoi, ub, zt));
                yield break;
            }
            var bien = new List<double> { ua, ub };
            foreach (var y in Mai.ChoGay(Mai.Zt)) bien.Add(UOf(y));
            bien = bien.Where(u => u >= ua - 0.5 && u <= ub + 0.5).Distinct().OrderBy(u => u).ToList();
            for (int i = 0; i + 1 < bien.Count; i++)
            {
                double a = bien[i], b = bien[i + 1];
                if (b - a < 1) continue;
                double za = ZTuongTrong(a, b, a), zb = ZTuongTrong(a, b, b);
                if (Math.Max(za, zb) <= zDuoi + 1) continue;
                double Giao(double z) => a + (b - a) * (z - za) / (zb - za);
                // Mái thấp hơn zDuoi ở một đầu: mảnh bắt đầu từ chỗ mái cắt zDuoi.
                double a1 = za < zDuoi ? Giao(zDuoi) : a, b1 = zb < zDuoi ? Giao(zDuoi) : b;
                if (b1 - a1 < 1) continue;
                double z1 = Math.Max(za, zDuoi), z2 = Math.Max(zb, zDuoi);
                var ds = new List<Diem> { P(a1, zDuoi), P(b1, zDuoi) };
                if (double.IsNaN(zTren)) { ds.Add(P(b1, z2)); ds.Add(P(a1, z1)); }
                else
                {
                    ds.Add(P(b1, Math.Min(z2, zTren)));
                    if ((za - zTren) * (zb - zTren) < 0) ds.Add(P(Giao(zTren), zTren));
                    ds.Add(P(a1, Math.Min(z1, zTren)));
                }
                // Bỏ điểm trùng (mảnh tam giác).
                yield return ds.Where((p, k) => { var q = ds[(k + 1) % ds.Count]; return Math.Abs(p.X - q.X) + Math.Abs(p.Y - q.Y) > 0.5; }).ToList();
            }
        }

        /// <summary>Cao độ mặt kèo tại u, lấy theo mặt mái chứa đoạn [a, b] (tránh nhảy bậc ở chỗ gãy).</summary>
        private double ZTuongTrong(double a, double b, double u)
        {
            double yGiua = SOf((a + b) / 2);
            var m = Mai.Mat.Where(x => x.Chua(yGiua)).OrderByDescending(x => x.Zt(Math.Max(x.Y0, Math.Min(x.Y1, yGiua)))).FirstOrDefault();
            double y = SOf(u);
            return Mai.ZDinhTuong(m == null ? Mai.Zt(y) : m.Zt(Math.Max(m.Y0, Math.Min(m.Y1, y))));
        }

        /// <summary>Điểm nằm ngay trên đầu trục: đường dẫn kéo thẳng xuống sẽ đè lên tên trục.</summary>
        private bool SatTruc(Diem p) => (_doc ? Luoi.TrucNgang : Luoi.TrucDoc).Any(t => Math.Abs(UOf(t.ToaDo) - p.X) < 800);

        private void ChuanBiGhiChu()
        {
            var mai = Mai;
            foreach (var g in CacVung().SelectMany(ChuaChanCheo).GroupBy(v => v.GhiChu))
            {
                var dich = new List<Diem>();
                foreach (var v in g)
                {
                    var h = Hop.BaoQuanh(v.Bien);
                    var lo = v.Lo.Concat(_canopy).ToList();
                    // Hàng 0,8 vướng dải ốp mặt tiền hay hàng cửa thì thử các hàng khác.
                    foreach (double cao0 in v.Loai == "XAY" ? new[] { 0.6 } : new[] { 0.8, 0.9, 0.65, 0.5 })
                    for (int k = 1; k < 40 && (k > 1 || dich.Count == 0); k++)
                    {
                        // Tường xây: chỉ vào giữa dải chân tường từ dưới lên; tôn, panel: chỉ vào phần trên của tường.
                        var p = P(h.XMin + (h.XMax - h.XMin) * k / 40, h.YMin + (h.YMax - h.YMin) * cao0);
                        if (!lo.Any(o => o.No(200).CatDoan(p, p)) && DaGiac.Chong(v.Bien, DaGiac.TuHop(Hop.TuTamVaKichThuoc(p, 2, 2)), 0)) dich.Add(p);
                    }
                }
                // Vách kính mặt tiền che chân tường: chỉ vào phần kính ốp ngay trước tường xây.
                string sau = "";
                if (dich.Count == 0 && _mt is { LaKinh: true } && g.First().Loai == "XAY")
                {
                    var n = H(_mt.Nen); double z = g.First().Bien.Max(p => p.Y) * 0.5;
                    dich.AddRange(Enumerable.Range(1, 199).Select(k => P(n.XMin + n.Rong * k / 200, z)).Where(p => !_lo.Any(l => l.Hop.No(150).CatDoan(p, p)) && !_canopy.Any(c => c.CatDoan(p, p)) && !_mt.Tru.Any(t => H(t).No(100).CatDoan(p, p))));
                    sau = "\n(SAU KÍNH ỐP)";
                }
                double cao = _tuong.Select(w => w.CaoXay).DefaultIfEmpty(0).Max();
                bool xay = g.First().Loai == "XAY" && g.First().Bien.Max(p => p.Y) <= cao + 1;
                if (xay) GhiChu($"TƯỜNG XÂY {(g.Key.Contains("block") ? "BLOCK" : "GẠCH")}, {(_tuong.All(w => w.CaoXay <= 0 || w.CaoXay >= ZTuong((U(w.Dau) + U(w.Cuoi)) / 2)) ? "XÂY TỚI MÁI" : $"CAO {cao:0}MM")}\n{_c.MatDung.GhiChuTrat}{sau}", dich, dich.Count > 0 && dich.All(SatTruc) ? GhiBenPhai : ViTriGhiChu.Duoi);
                else GhiChu(g.First().Loai is "TON" or "PANEL" ? $"TƯỜNG {g.Key}" : g.Key, dich, ViTriGhiChu.Tren);
            }
            if (mai.ChanMai is { } c0)
            {
                // Chỉ vào chỗ tường chắn cao hơn mái, cách đầu nhà một đoạn cho đường dẫn ngắn.
                double Cho(double k) => _u0Nha + (_u1Nha - _u0Nha) * k;
                GhiChu(ChuChanMai.Dinh(c0), new[] { 0.08, 0.92, 0.12, 0.88, 0.2, 0.8 }.Select(k => P(Cho(k), c0.ZDinh - 40)).OrderByDescending(p => GhiBenPhai == ViTriGhiChu.Phai ? p.X : 0), GhiBenPhai);
            }
            GhiChuMatTien();
            if (_doc) GhiChuXenKe();
            if (_canopy.Count > 0) GhiChu("MÁI CANOPY", _canopy.SelectMany(h => _mt == null ? new[] { P(h.XMin + h.Rong * 0.35, h.YMax) } : new[] { P(h.XMin + 150, h.YMax), P(h.XMax - 150, h.YMax) }), GhiBenPhai);
            var loiVao = _lo.Where(l => l.Cua.LaLoiVaoTrenCao).ToList();
            if (loiVao.Count > 0)
                GhiChu("LỐI VÀO TỪ TRÊN CAO,\nDÁN TAM GIÁC ĐỎ CẠNH 300", loiVao.OrderByDescending(l => l.Hop.YMax).ThenByDescending(l => l.Hop.Tam.X).Select(l => { var o = LoiVaoTrenCao.OMo(l.Hop.Rong, l.Hop.Cao, LaVachKinh(l.Cua.VatLieu), (int?)l.Cua.SoO ?? 0); return P(l.Hop.XMin + (o.X0 + o.X1) / 2, l.Hop.YMin + o.Z0 + (o.Z1 - o.Z0) * 0.62); }));
            if (_doc && PhuKienMau.ThangLenMai(_m, _c) is { } t && t.PhiaDau == _phiaDau)
                GhiChu("THANG THÉP LÊN MÁI", new[] { P(UOf(t.X) + _c.MatDung.ThangRong / 2, t.ZDinh * 0.9) }, ViTriGhiChu.Tren);
            if (_ong.Count > 0)
            {
                var o = _ong[0].Ong;
                var x = _ong.OrderByDescending(q => q.Hop.XMax).First().Hop;
                GhiChu($"ỐNG THOÁT NƯỚC {o.VatLieu} D{o.DuongKinh:0}", new[] { P(x.XMax, x.YMin + (x.YMax - x.YMin) * 0.3) });
            }
            if (mai.CuaTroi.Count > 0)
            {
                var c = mai.CuaTroi[0];
                var dich = _doc
                    ? Enumerable.Range(1, 11).Select(k => P(Math.Min(UOf(c.X0), UOf(c.X1)) + Math.Abs(c.X1 - c.X0) * k / 12, (c.ZChan + c.ZDiem) / 2))
                    : mai.CuaTroi.Select(x => P(UOf(x.YTim), (x.ZChan + x.ZDinh) / 2));
                // Mặt hồi hẹp đã có dòng ghi tường chắn mái phía trên thì chỉ gọi tên nóc gió, cấu tạo xem mặt dọc và tờ chi tiết.
                string nocGio = !_doc && mai.ChanMai != null ? "Nóc gió" : "Nóc gió: mái và diềm tôn so le";
                GhiChu(c.Loai == LoaiThongGioMai.NocGio ? nocGio : $"{c.Ten}: {_m.QuyTacKienTruc.VatLieuCua(LoaiCua.CuaTroi).ToLowerInvariant()}, cao {c.Cao:0}", dich, ViTriGhiChu.Tren);
            }
        }

        /// <summary>Cao độ chân phần mái nhìn thấy trên mặt dọc (mép mái hoặc đỉnh sênô).</summary>
        private double ZDayMaiThay => Mai.ChanMai is { } c ? Math.Max(c.ZDinh, Mai.Zs(MepMai)) : Seno ? Math.Max(ZSeno, Mai.Zs(MepMai)) : Mai.Zs(MepMai);

        // ───────────── vẽ ─────────────

        /// <summary>Đường bao của mảnh, bỏ cạnh đứng chung với mảnh cùng loại bên cạnh: tường hồi chia mảnh theo từng mặt mái nhưng ngoài thật là một mặt liền.</summary>
        private void VienChung(string lop, IReadOnlyList<Diem> bien, IEnumerable<IReadOnlyList<Diem>> khac)
        {
            static bool Trung(Diem a, Diem b) => Math.Abs(a.X - b.X) < 1 && Math.Abs(a.Y - b.Y) < 1;
            var ds = khac.ToList(); int n = bien.Count;
            bool Chung(int i)
            {
                Diem a = bien[i], b = bien[(i + 1) % n];
                return Math.Abs(a.X - b.X) < 1 && ds.Any(k => Enumerable.Range(0, k.Count).Any(j => { var c = k[j]; var d = k[(j + 1) % k.Count]; return (Trung(a, d) && Trung(b, c)) || (Trung(a, c) && Trung(b, d)); }));
            }
            var bo = Enumerable.Range(0, n).Where(Chung).ToList();
            if (bo.Count == 0) { DaTuyen(lop, bien, true); return; }
            for (int k = 0; k < bo.Count; k++)
            {
                int dau = bo[k] + 1, so = ((bo[(k + 1) % bo.Count] - bo[k] - 1 + n) % n) + 1;
                if (so > 1) DaTuyen(lop, Enumerable.Range(dau, so).Select(i => bien[i % n]).ToList(), false);
            }
        }

        protected override void VeHinh()
        {
            var q = _m.QuyTacKienTruc.MatDung;
            double ext = 2 * _s;
            // Mặt đất
            Duong("KT-DAT", P(U0 - ext, San), P(U1 + ext, San));

            // Vùng vật liệu
            var cacVung = CacVung().SelectMany(ChuaChanCheo).ToList();
            foreach (var v in cacVung) ToNen(v.Bien, v.Mau);
            if (_doc) ToMauXenKe();
            foreach (var v in cacVung)
            {
                var (lop, mau, tl) = v.Loai switch
                {
                    "XAY" when v.Bien.Min(d => d.Y) < 1 && v.Bien.Max(d => d.Y) <= CaoChanTuong => ("KT-MD-CHAN", MauToMau.Dac, q.CaoGachHatch),
                    "XAY" => ("KT-MD-XAY", MauToMau.GachXay, q.CaoGachHatch),
                    "TON" => ("KT-MD-TON", MauToMau.NetDung, q.BuocSongTon),
                    "PANEL" => ("KT-MD-PANEL", MauToMau.NetNgang, q.BuocPanel),
                    _ => ("KT-MD-OP", MauToMau.GachCheo, 1.5 * _s),
                };
                tl = Math.Max(tl, 0.6 * _sIn);
                var lo = v.Lo.Concat(_canopy).ToList();
                if (_vpTruoc && _vpHop is Hop vh) lo.Add(vh);
                if (mau == MauToMau.Dac) ToVungMau(lop, v.Bien, lo, v.Mau);
                // Nhà văn phòng: tường trát sơn, để mặt phẳng không vân gạch.
                else if (v.Loai != "XAY" || !_m.CongTrinh.LaNhaVanPhong) ToVung(lop, v.Bien, lo, mau, tl);
                VienChung("KT-MD-NET", v.Bien, cacVung.Where(x => x != v && x.Loai == v.Loai).Select(x => x.Bien));
            }

            if (_doc) VeXenKe();
            VeMai();
            VeUpDinh();
            VeMatTien();
            VeCua();
            VeCanopyVaThang();
            VeVanPhongNgoai();
            VeDocXe();
            if (!_tc.Gon) VeKichThuocDungCua();
            foreach (var (h, _) in _ong)
            {
                ToNen(DaGiac.TuHop(h), MauMatNgoai.OngNuoc);
                Duong("KT-ONGNUOC", P(h.XMin, h.YMin), P(h.XMin, h.YMax));
                Duong("KT-ONGNUOC", P(h.XMax, h.YMin), P(h.XMax, h.YMax));
                Duong("KT-ONGNUOC", P(h.XMin, h.YMin), P(h.XMax, h.YMin));
                Duong("KT-ONGNUOC", P(h.XMin, h.YMax), P(h.XMax, h.YMax));
                for (double z = h.YMin + 1500; z < h.YMax; z += 1500) HinhChuNhat("KT-ONGNUOC", h.XMin - 45, z, h.XMax + 45, z + 40);
            }
            foreach (var h in _hopThu) ToNen(DaGiac.TuHop(h), MauMatNgoai.OngNuoc);
            foreach (var h in _hopThu) HinhChuNhat("KT-ONGNUOC", h.XMin, h.YMin, h.XMax, h.YMax);
        }

        // ───────────── khối văn phòng ngoài xưởng (gộp vào mặt đứng xưởng) ─────────────

        private const double DaySanVp = 120;
        /// <summary>Phần xây cao tới đây vẽ là chân tường tô đặc; cao hơn thì vẽ vân gạch như mảng tường xây.</summary>
        private const double CaoChanTuong = 4000;
        private double ChanMaiVp => _m.CongTrinh.KienTruc?.ChieuCaoTuong.ChanMaiVanPhong ?? 900;
        private Hop? _vpHop;
        private bool _vpTruoc;
        private List<(Hop Hop, CuaDinhVi Cua)> _loVp = new();
        private List<TuongDinhVi> _tuongVp = new();

        private double CotTangVp(int t)
        {
            var vp = _m.CongTrinh.KhoiVanPhong!;
            double z = vp.CotNenTang1;
            for (int i = 1; i < t; i++) z += vp.CaoTang(i);
            return z;
        }

        /// <summary>Văn phòng ngoài xưởng nhìn thấy từ hướng này: phạm vi hình chiếu, có đứng trước tường xưởng không, các lỗ cửa mặt quay về người xem.</summary>
        private void ChuanBiVanPhongNgoai()
        {
            if (VpNgoai is not { } v || _m.CongTrinh.KhoiVanPhong is not { } kvp) return;
            var goc = new[] { new Diem2(v.X0, v.Y0), new Diem2(v.X1, v.Y0), new Diem2(v.X1, v.Y1), new Diem2(v.X0, v.Y1) };
            double h = (kvp.TuongNgoai?.Day ?? 220) / 2;
            double a = goc.Min(p => U(p)) - h, b = goc.Max(p => U(p)) + h;
            double sauVp = goc.Min(p => Sau(p));
            double sauMat = _doc ? (_phiaDau ? -Bc : Bn + Bc) * _n.Y : (_phiaDau ? -Bc : L + Bc) * _n.X;
            _vpTruoc = sauVp < sauMat - 1;
            // Văn phòng nằm sau xưởng (bị che hết) thì không vẽ.
            if (!_vpTruoc && a >= _u0Nha - 1 && b <= _u1Nha + 1) return;
            double zTop = CotTangVp(kvp.SoTang + 1) + ChanMaiVp;
            _vpHop = new Hop(a, San, b, zTop);
            U0 = Math.Min(U0, a); U1 = Math.Max(U1, b); Z1 = Math.Max(Z1, zTop);
            var tuong = _tuongVp = KT.Tuong.Where(w => w.Loai == LoaiTuong.VanPhong && w.PhapTuyenTrong.Nhan(_n) > 0.5).ToList();
            foreach (var c in KT.Cua.Where(c => c.Tuong != null && tuong.Contains(c.Tuong)))
            {
                double uc = U(c.Tam), z = CotTangVp(c.Tang) + c.CaoDoBau;
                _loVp.Add((new Hop(uc - c.Rong / 2, z, uc + c.Rong / 2, z + c.Cao), c));
            }
            for (int t = 2; t <= kvp.SoTang; t++) _cotCao.Add((CotTangVp(t), $"SÀN TẦNG {t} VĂN PHÒNG"));
            _cotCao.Add((CotTangVp(kvp.SoTang + 1), "SÀN MÁI VĂN PHÒNG"));
            _cotCao.Add((zTop, "ĐỈNH TƯỜNG CHẮN MÁI VĂN PHÒNG"));
            var kinh = _loVp.Where(l => l.Cua.VatLieu.Contains("Vách kính")).ToList();
            if (kinh.Count > 0) GhiChu(kinh[0].Cua.VatLieu + " (khối văn phòng)", kinh.OrderByDescending(l => l.Hop.Tam.X).Select(l => P(l.Hop.Tam.X, l.Hop.Tam.Y)));
            GhiChu("Khối văn phòng: tường xây trát, sơn nước ngoài nhà; tường chắn mái cao 900", new[] { P(b - 300, zTop - 450) });
        }

        private void VeVanPhongNgoai()
        {
            if (_vpHop is not Hop h || _m.CongTrinh.KhoiVanPhong is not { } kvp) return;
            ToNen(DaGiac.TuHop(h), MauMatNgoai.TuongSon);
            DaTuyen("KT-MD-NET", new[] { P(h.XMin, h.YMin), P(h.XMax, h.YMin), P(h.XMax, h.YMax), P(h.XMin, h.YMax) }, true);
            Duong("KT-MD-NET", P(h.XMin, h.YMax - 100), P(h.XMax, h.YMax - 100));
            for (int t = 2; t <= kvp.SoTang + 1; t++)
            {
                double z = CotTangVp(t);
                HinhChuNhat("KT-MD-NET", h.XMin, z - DaySanVp, h.XMax, z);
            }
            GhiChoCua(_loVp, _tuongVp, CotTangVp);
            foreach (var (o, c) in _loVp) DongKhoiCua(o, c, "_VP", () =>
            {
                ToNenCua(o, c);
                if (c.SoO != null) { VeNetCuaDung(o, c); return; }
                DaTuyen("KT-MD-CUA", DaGiac.TuHop(o), true);
                const string Lp = "KT-MD-CUA-CT";
                double e = Math.Min(50, o.Rong / 10);
                if (c.Loai == LoaiCua.CuaSo)
                {
                    HinhChuNhat(Lp, o.XMin + e, o.YMin + e, o.XMax - e, o.YMax - e);
                    bool kinh = c.VatLieu.Contains("Vách kính");
                    int n = Math.Max(1, (int)Math.Round(o.Rong / (kinh ? 1200 : 900)));
                    for (int k = 1; k < n; k++) { double u = o.XMin + o.Rong * k / n; Duong(Lp, P(u, o.YMin + e), P(u, o.YMax - e)); }
                    if (kinh) { double z = o.YMin + Math.Min(900, o.Cao / 3); Duong(Lp, P(o.XMin + e, z), P(o.XMax - e, z)); }
                }
                else
                {
                    HinhChuNhat(Lp, o.XMin + e, o.YMin, o.XMax - e, o.YMax - e);
                    if (c.HaiCanh) Duong(Lp, P(o.Tam.X, o.YMin), P(o.Tam.X, o.YMax - e));
                }
            });
        }

        /// <summary>Dốc xe lên cao chạy trước mặt dọc này: bản dốc, lan can, khung đỡ BTCT (vẽ đè lên tường phía sau).</summary>
        private void VeDocXe()
        {
            if (!_doc || KT.NhieuTang?.DocXe is not { } dx || dx.Truc != _kh.Truc) return;
            var xs = dx.Doan.SelectMany(d => new[] { d.X0, d.X1 }).Distinct().OrderBy(x => x).ToList();
            double dayBan = dx.DayBan, hDam = 500, lanCan = 1100;
            var tren = xs.Select(x => P(UOf(x), dx.ZTai(x))).ToList();
            var duoi = xs.Select(x => P(UOf(x), Math.Max(San, dx.ZTai(x) - dayBan - hDam))).Reverse().ToList();
            var ban = tren.Concat(duoi).ToList();
            ToNen(ban, MauMatNgoai.BeTong);
            DaTuyen("KT-MD-NET", ban, true);
            // Lan can / tường chắn
            DaTuyen("KT-MD-NET", xs.Select(x => P(UOf(x), dx.ZTai(x) + lanCan)), false);
            Duong("KT-MD-NET", P(UOf(xs[0]), dx.ZTai(xs[0])), P(UOf(xs[0]), dx.ZTai(xs[0]) + lanCan));
            Duong("KT-MD-NET", P(UOf(xs[xs.Count - 1]), dx.ZTai(xs[xs.Count - 1])), P(UOf(xs[xs.Count - 1]), dx.ZTai(xs[xs.Count - 1]) + lanCan));
            // Cột khung đỡ
            double c = 400;
            foreach (var x in dx.KhungDo)
            {
                double zt = dx.ZTai(x) - dayBan - hDam;
                if (zt <= San + 100) continue;
                ToNen(DaGiac.TuHop(new Hop(UOf(x) - c / 2, San, UOf(x) + c / 2, zt)), MauMatNgoai.BeTong);
                DaTuyen("KT-MD-NET", new[] { P(UOf(x) - c / 2, San), P(UOf(x) + c / 2, San), P(UOf(x) + c / 2, zt), P(UOf(x) - c / 2, zt) }, true);
            }
        }

        /// <summary>Tôn úp dọc đỉnh tường chắn mái (cánh ngoài gập xuống), chỗ mái cao hơn tường thì không có.</summary>
        private void VeUpDinh()
        {
            if (Mai.ChanMai is not { } c) return;
            double z0 = c.ZDinh - TuongChanMaiDinhVi.UpCanhNgoai, z1 = c.ZDinh + 5, nho = TuongChanMaiDinhVi.UpNho;
            var moc = _doc || ChanMaiKin ? new List<double> { _u0Nha, _u1Nha } : Mai.ChoGay(Mai.Zt).Select(UOf).Concat(new[] { _u0Nha, _u1Nha }).Where(u => u >= _u0Nha && u <= _u1Nha).Distinct().OrderBy(u => u).ToList();
            for (int k = 0; k + 1 < moc.Count; k++)
            {
                if (moc[k + 1] - moc[k] < 1 || (!_doc && !ChanMaiKin && ZTuong((moc[k] + moc[k + 1]) / 2) > c.ZDinh + 1)) continue;
                ToNen(DaGiac.TuHop(new Hop(moc[k], z0, moc[k + 1], z1)), MauMatNgoai.Diem);
                HinhChuNhat("KT-MAI-VIEN", moc[k] - (k == 0 ? nho : 0), z0, moc[k + 1] + (k + 2 == moc.Count ? nho : 0), z1);
            }
        }

        /// <summary>Phần đa giác nằm trên cao độ z (phần dưới khuất sau tường chắn mái).</summary>
        private static List<Diem> TrenCaoDo(IReadOnlyList<Diem> p, double z)
        {
            var kq = new List<Diem>();
            for (int k = 0; k < p.Count; k++)
            {
                var a = p[k]; var b = p[(k + 1) % p.Count];
                if (a.Y >= z) kq.Add(a);
                if ((a.Y - z) * (b.Y - z) < 0) kq.Add(new Diem(a.X + (b.X - a.X) * (z - a.Y) / (b.Y - a.Y), z));
            }
            return kq.Count > 2 && kq.Max(q => q.Y) > z + 1 ? kq : new List<Diem>();
        }

        private void VeMai()
        {
            var mai = Mai;
            double i = mai.DoDoc / 100;
            if (_doc)
            {
                double uR0 = Math.Min(UOf(mai.XMin), UOf(mai.XMax)), uR1 = Math.Max(UOf(mai.XMin), UOf(mai.XMax));
                double zMep = mai.Zs(MepMai);
                if (mai.ChanMai != null) { } // mép mái và máng xối khuất sau tường chắn mái
                else if (MangPhiaNay is MangXoiDinhVi mx && !Seno)
                    _to.Them(new DaTuyen("KT-MANGXOI", new[] { P(uR0, mx.CaoDoMieng - mx.Sau), P(uR1, mx.CaoDoMieng - mx.Sau), P(uR1, mx.CaoDoMieng), P(uR0, mx.CaoDoMieng) }, true));
                else if (!Seno)
                    HinhChuNhat("KT-MD-NET", uR0, zMep - mai.DayMaiDung, uR1, zMep);
                // Mặt mái nhìn thấy: từ mép (hoặc đỉnh sênô) đến đường bóng, trừ cửa trời.
                double zDay = ZDayMaiThay, zSil = ZSilhouette;
                var loCt = new List<Hop>();
                var daVe = new HashSet<string>();
                foreach (var c in mai.CuaTroi)
                {
                    double a = Math.Min(UOf(c.X0), UOf(c.X1)), b = Math.Max(UOf(c.X0), UOf(c.X1));
                    if (!daVe.Add($"{a:0}|{b:0}|{c.ZChan:0}")) continue; // cửa trời phía sau bị che
                    // Nóc gió: diềm treo che tôn chân, dưới chân diềm là khe gió rồi tới mái chính.
                    bool nocGio = c.Loai == LoaiThongGioMai.NocGio;
                    double zLa = c.ZDiem - i * c.Vuon;
                    double zDuoi = nocGio ? HinhNocGio.Dung(c, mai).Where(x => x.Phan == PhanNocGio.TonDiem).Min(x => x.Bien.Min(q => q.Z)) : c.ZChan;
                    if (mai.ChanMai is { } cm)
                    {
                        if (c.ZDinh <= cm.ZDinh + 1) continue;
                        zDuoi = Math.Max(zDuoi, cm.ZDinh); zLa = Math.Max(zLa, zDuoi);
                    }
                    loCt.Add(new Hop(a, zDuoi, b, c.ZDinh));
                    if (zLa > zDuoi + 1)
                    {
                        var la = DaGiac.TuHop(new Hop(a, zDuoi, b, zLa));
                        ToNen(la, nocGio ? MauMatNgoai.TamSang : MauMatNgoai.Lam);
                        if (nocGio) ToVung("KT-MD-TON", la, Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(_m.QuyTacKienTruc.MatDung.BuocSongTon, 0.6 * _sIn));
                        else ToVung("KT-MD-OP", la, Array.Empty<Hop>(), MauToMau.NetNgang, Math.Max(150, 0.6 * _sIn));
                        DaTuyen("KT-CUATROI", la, true);
                    }
                    var mt = DaGiac.TuHop(new Hop(a, zLa, b, c.ZDinh));
                    ToNen(mt, MauMai);
                    ToVung("KT-MD-MAI", mt, Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(500, 0.6 * _sIn));
                    DaTuyen("KT-CUATROI", mt, true);
                }
                if (zSil > zDay + 1)
                {
                    var vm = DaGiac.TuHop(new Hop(uR0, zDay, uR1, zSil));
                    ToNen(vm, loCt, MauMai);
                    ToVung("KT-MD-MAI", vm, loCt, MauToMau.NetDung, Math.Max(500, 0.6 * _sIn));
                    DaTuyen("KT-MD-NET", vm, true);
                }
            }
            else
            {
                // Mặt hồi: diềm mái theo biên dạng, máng xối nhìn đầu, cửa trời nhìn đầu.
                foreach (var m in mai.Mat)
                {
                    double ua = UOf(m.Y0), ub = UOf(m.Y1);
                    if (mai.ChanMai is { } cm)
                    {
                        // Dốc mái khuất sau tường: nét đứt như bản mẫu; phần nóc cao hơn tường chắn vẽ nét thấy.
                        var (ya, yb) = mai.DoanTon(m);
                        // Khung cổng, logo mặt tiền che đường này: ngắt ở đó cho khỏi gạch qua chữ.
                        double yd = Math.Min(ya, yb), yc = Math.Max(ya, yb);
                        var che = _mt == null ? new List<(double, double)>() : new List<(double, double)> { (_mt.Khung.S0 - yd, _mt.Khung.S1 - yd) };
                        foreach (var (p0, p1) in TuongDinhVi.CacDoanDac(yc - yd, che))
                            _to.Them(new DuongThang("KT-CUA-KHUAT", P(UOf(yd + p0), m.Zt(yd + p0) + mai.DayMaiDung), P(UOf(yd + p1), m.Zt(yd + p1) + mai.DayMaiDung)));
                        var hien = TrenCaoDo(new[] { P(ua, m.Zt0), P(ub, m.Zt1), P(ub, m.Zt1 + mai.DayMaiDung), P(ua, m.Zt0 + mai.DayMaiDung) }, cm.ZDinh);
                        if (hien.Count > 0) { ToNen(hien, MauMatNgoai.Diem); DaTuyen("KT-MD-NET", hien, true); }
                        continue;
                    }
                    ToNen(new[] { P(ua, m.Zt0), P(ub, m.Zt1), P(ub, m.Zt1 + mai.DayMaiDung), P(ua, m.Zt0 + mai.DayMaiDung) }, MauMatNgoai.Diem);
                    DaTuyen("KT-MD-NET", new[] { P(ua, m.Zt0), P(ub, m.Zt1), P(ub, m.Zt1 + mai.DayMaiDung), P(ua, m.Zt0 + mai.DayMaiDung) }, true);
                }
                foreach (var mx in mai.MangXoi.Where(x => mai.ChanMai == null))
                {
                    double uc = UOf(mx.Y);
                    HinhChuNhat("KT-MANGXOI", uc - mx.Rong / 2, mx.CaoDoMieng - mx.Sau, uc + mx.Rong / 2, mx.CaoDoMieng);
                }
                if (Seno)
                    foreach (var y in new[] { -Bc, Bn + Bc - mai.DaySeno })
                    {
                        double ua = UOf(y), ub = UOf(y + mai.DaySeno);
                        var p = DaGiac.TuHop(new Hop(Math.Min(ua, ub), mai.Zt(Math.Max(mai.YMin, Math.Min(mai.YMax, y))), Math.Max(ua, ub), ZSeno));
                        ToNen(p, MauMatNgoai.TuongSon);
                        ToVung("KT-MD-XAY", p, Array.Empty<Hop>(), MauToMau.GachXay, Math.Max(_m.QuyTacKienTruc.MatDung.CaoGachHatch, 0.6 * _sIn));
                        DaTuyen("KT-MD-NET", p, true);
                    }
                foreach (var c in mai.CuaTroi)
                {
                    if (c.Loai == LoaiThongGioMai.NocGio)
                    {
                        // Nhìn đầu nóc gió: tôn bịt đầu trùm hết diềm, mái nóc phía trên.
                        var bit = HinhNocGio.BitDau(c, mai).Select(o => TrenCaoDo(o.Select(q => P(UOf(q.Y), q.Z)).ToList(), mai.ChanMai?.ZDinh ?? double.MinValue)).Where(o => o.Count > 0).ToList();
                        foreach (var p in bit)
                        {
                            ToNen(p, MauMatNgoai.TamSang);
                            ToVung("KT-MD-TON", p, Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(_m.QuyTacKienTruc.MatDung.BuocSongTon, 0.6 * _sIn));
                            VienChung("KT-CUATROI", p, bit.Where(o => o != p));
                        }
                        foreach (var x in HinhNocGio.Dung(c, mai).Where(x => x.Phan == PhanNocGio.TonMai))
                            if (TrenCaoDo(x.Bien.Select(q => P(UOf(q.Y), q.Z)).ToList(), mai.ChanMai?.ZDinh ?? double.MinValue) is { Count: > 0 } tm) DaTuyen("KT-CUATROI", tm, true);
                        continue;
                    }
                    double r = c.Rong / 2, yr = c.YTim;
                    double SheetZ(double y) => c.ZDiem + i * (r - Math.Abs(y - yr));
                    // Tường đầu cửa trời (tôn) hai nửa, mỗi nửa là đa giác lồi.
                    foreach (var s in new[] { -1, 1 })
                    {
                        double yb = yr + s * r;
                        var p = new List<Diem> { P(UOf(yb), c.ZChan), P(UOf(yr), mai.Zs(yr)), P(UOf(yr), SheetZ(yr) - 100), P(UOf(yb), SheetZ(yb) - 100) };
                        p = TrenCaoDo(p, mai.ChanMai?.ZDinh ?? double.MinValue);
                        if (p.Count == 0) continue;
                        ToNen(p, MauMatNgoai.TamSang);
                        ToVung("KT-MD-TON", p, Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(_m.QuyTacKienTruc.MatDung.BuocSongTon, 0.6 * _sIn));
                        DaTuyen("KT-CUATROI", p, true);
                    }
                    double ya = yr - r - c.Vuon, yb2 = yr + r + c.Vuon;
                    DaTuyen("KT-CUATROI", new[] { P(UOf(ya), SheetZ(ya) - 100), P(UOf(yr), SheetZ(yr) - 100), P(UOf(yb2), SheetZ(yb2) - 100), P(UOf(yb2), SheetZ(yb2)), P(UOf(yr), SheetZ(yr)), P(UOf(ya), SheetZ(ya)) }, true);
                }
            }
        }

        private void VeCua() { GhiChoCua(_lo, _tuong, CotTang); foreach (var (h, c) in _lo) VeCuaDung(h, c); }

        // ───────────── canopy, thang lên mái ─────────────

        private void VeCanopyVaThang()
        {
            foreach (var h in _canopy)
            {
                ToNen(DaGiac.TuHop(h), MauMatNgoai.MaiHien);
                HinhChuNhat("KT-CANOPY", h.XMin, h.YMin, h.XMax, h.YMax);
                ToVung("KT-CANOPY", DaGiac.TuHop(new Hop(h.XMin, h.YMin + h.Cao * 0.55, h.XMax, h.YMax)), Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(200, 0.6 * _sIn));
                Duong("KT-CANOPY", P(h.XMin, h.YMin + h.Cao * 0.55), P(h.XMax, h.YMin + h.Cao * 0.55));
            }
            foreach (var (a, b) in _treo) Duong("KT-CANOPY", a, b);
            // Canopy, thang của hai mặt bên nhìn nghiêng: nhô ra ngoài mép nhà.
            VePhuKienBen();
            if (PhuKienMau.ThangLenMai(_m, _c) is not { } t) return;
            double z = t.ZDinh, r = _c.MatDung.ThangRong / 2; const string L = PhuKienMau.LopThangMai;
            if (_doc && t.PhiaDau == _phiaDau)
            {
                // Block: gốc ở chân thang (±0.000), trên tim thang.
                PhuKienMau.ChenThangMai(_to, $"DUNG_{z:0}", P(UOf(t.X), 0), k =>
                {
                    void Ln(double x0, double y0, double x1, double y1) => k.Add(new DuongThang(L, new Diem(x0, y0), new Diem(x1, y1)));
                    foreach (var d in new[] { -r, -r + 50, r - 50, r }) Ln(d, 0, d, z);
                    for (double y = 300; y < z - 1; y += 300) Ln(-r + 50, y, r - 50, y);
                    for (double y = 2500; y < z; y += 750) k.Add(new DaTuyen(L, new[] { new Diem(-r - 130, y), new Diem(r + 130, y), new Diem(r + 130, y + 60), new Diem(-r - 130, y + 60) }, true));
                });
            }
        }

        /// <summary>Kích thước đứng của các hàng cửa sổ, ghi một lần cạnh cột cửa có nhiều cửa nhất.</summary>
        private void VeKichThuocDungCua()
        {
            var nhom = _lo.Where(l => l.Cua.Loai is LoaiCua.CuaSo or LoaiCua.Louver).GroupBy(l => Math.Round(l.Hop.Tam.X / 10)).ToList();
            var chan = _tuong.Select(w => w.CaoXay).DefaultIfEmpty(0).Max();
            foreach (var g in nhom.OrderByDescending(g => g.Count()).ThenBy(g => g.First().Hop.Tam.X))
            {
                double x = g.Min(l => l.Hop.XMin) - 4 * _s, u = g.First().Hop.Tam.X;
                var dai = new Hop(x - 4 * _s, 0, x + 1 * _s, ZTuong(u));
                if (_lo.Any(l => l.Hop.Cat(dai)) || _canopy.Any(h => h.Cat(dai)) || x - 4 * _s < _u0Nha || _daDat.Any(h => h.Cat(dai))) continue;
                // Mép cửa luôn ghi; nền, đỉnh tường, sàn tầng, đỉnh tường xây chỉ ghi khi đủ chỗ cho chữ số.
                var gop = new List<double>();
                foreach (var v in g.SelectMany(l => new[] { l.Hop.YMin, l.Hop.YMax }).OrderBy(v => v)) if (gop.Count == 0 || v - gop[gop.Count - 1] > 30) gop.Add(v);
                var them = new List<double> { 0, ZTuong(u) };
                if (KT.NhieuTang is { } nt) them.AddRange(nt.San.Select(q => q.Z));
                if (chan > 0) them.Add(chan);
                foreach (var v in them) if (gop.All(w => Math.Abs(w - v) > 5 * _s)) gop.Add(v);
                ChuoiKichThuoc(Phia.Trai, gop, x);
                return;
            }
        }

        // ───────────── bảng ─────────────

        protected override List<BangChuanBi> BangRieng()
        {
            var ds = new List<string>(_m.QuyTacKienTruc.MatDung.GhiChuChung.Select(_m.CongTrinh.ChuTheoNha));
            if (_toThongKe != "") ds.Add($"Thống kê cửa xem tờ {_toThongKe}.");
            if (_lo.Any(l => l.Cua.LaLoiVaoTrenCao)) ds.Add("Cửa có tam giác đỏ là lối vào từ trên cao cho chữa cháy (QCVN 06:2022/BXD, 6.3): cánh mở được từ trong và ngoài, mép dưới cách sàn " + MepDuoiLoiVao(_lo.Select(l => l.Cua)) + "; biển mặt trong xem hình BIỂN LỐI VÀO TỪ TRÊN CAO.");
            ds.Add("Vị trí mặt đứng theo ký hiệu trên mặt bằng kiến trúc; mái, máng xối, ống thoát nước xem mặt bằng mái.");
            return new List<BangChuanBi> { BangGhiChuChung(ds) };
        }
    }
}
