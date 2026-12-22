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
    public sealed class MatDung : HinhDungCoSo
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
        private double _u0Nha, _u1Nha;

        protected override void ChuanBi()
        {
            var mai = Mai;
            double s0 = -Bc, s1 = (_doc ? L : Bn) + Bc;
            double r0 = _doc ? mai.XMin : mai.YMin, r1 = _doc ? mai.XMax : mai.YMax;
            _u0Nha = Math.Min(UOf(s0), UOf(s1)); _u1Nha = Math.Max(UOf(s0), UOf(s1));
            U0 = Math.Min(_u0Nha, Math.Min(UOf(r0), UOf(r1)));
            U1 = Math.Max(_u1Nha, Math.Max(UOf(r0), UOf(r1)));
            Z0 = San - 400;
            Z1 = new[] { mai.DinhMai, mai.CuaTroi.Select(c => c.ZDinh).DefaultIfEmpty(0).Max(), mai.Moc(TenCaoDo.DinhSeno)?.CaoDo ?? 0, KT.OpTrangTri.Where(o => o.Truc == _kh.Truc).Select(o => o.Z1).DefaultIfEmpty(0).Max() }.Max();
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
                double zTren = o.Mang.CaoDoMieng - o.Mang.Sau;
                _ong.Add((new Hop(uo - o.DuongKinh / 2, San + 150, uo + o.DuongKinh / 2, zTren), o));
            }
            foreach (var o in KT.OpTrangTri.Where(o => o.Truc == _kh.Truc))
            {
                double a = UOf(o.S0), b = UOf(o.S1);
                _op.Add((new Hop(Math.Min(a, b), o.Z0, Math.Max(a, b), o.Z1), o));
            }

            // Cao độ
            _cotCao.Add((San, TenCaoDo.San));
            _cotCao.Add((0, TenCaoDo.Nen));
            foreach (var z in _tuong.Where(w => w.CaoXay > 0 && w.TangDen == 1).Select(w => Math.Round(w.CaoXay)).Distinct()) _cotCao.Add((z, TenCaoDo.DinhTuongXay));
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
            if (ZSilhouette > Mai.Zs(_doc ? MepMai : 0) + 1 || !_doc) _cotCao.Add((Math.Round(mai.DinhMai), TenCaoDo.DinhMai));
            if (mai.CuaTroi.Count > 0) _cotCao.Add((Math.Round(mai.CuaTroi.Max(c => c.ZDinh)), TenCaoDo.DinhCuaTroi));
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
        private bool Seno => Mai.DiemMai == KieuDiemMai.Seno;
        private double ZSeno => Mai.Moc(TenCaoDo.DinhSeno)?.CaoDo ?? 0;

        // ───────────── vùng vật liệu ─────────────

        private sealed record Vung(List<Diem> Bien, string Loai, string GhiChu, List<Hop> Lo);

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
            var loCua = _lo.Select(l => l.Hop).Concat(_ong.Select(o => o.Hop)).ToList();
            var loTuong = loCua.Concat(_op.Select(o => o.Hop)).ToList();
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
                    foreach (var p in VungDinh(ua, ub, San, zXay)) ds.Add(new Vung(p, "XAY", HoanThien(k, w.Day, w.MaMauXay), loTuong));
                }
                var tam = w.LoaiTam == LoaiTamBaoChe.Khong ? LoaiTamBaoChe.Ton1Lop : w.LoaiTam;
                double zDuoi = Math.Max(San, zXay);
                foreach (var p in VungDinh(ua, ub, zDuoi, double.NaN))
                    ds.Add(new Vung(p, tam == LoaiTamBaoChe.Ton1Lop ? "TON" : "PANEL", HoanThien(tam.ToString(), tam == LoaiTamBaoChe.Ton1Lop ? Math.Max(w.DayTam, 0.45) : w.DayTam, w.MaMauTren), loTuong));
            }
            // Tường sênô phía mặt dọc.
            if (_doc && Seno)
            {
                double zT = Mai.Zt(_phiaDau ? 0 : Bn);
                ds.Add(new Vung(DaGiac.TuHop(new Hop(_u0Nha, ZTuong(0), _u1Nha, ZSeno)), "XAY", HoanThien("Seno", 0, null), loTuong));
            }
            foreach (var (h, o) in _op) ds.Add(new Vung(DaGiac.TuHop(h), "OP", o.VatLieu, loCua));
            return ds;
        }

        /// <summary>Cao độ đỉnh tường bao tại vị trí u (dưới mặt kèo/xà gồ).</summary>
        private double ZTuong(double u)
        {
            if (_doc) return Mai.Zt(_phiaDau ? -Bc : Bn + Bc);
            double y = SOf(u);
            return Mai.Zt(Math.Max(Mai.YMin, Math.Min(Mai.YMax, y)));
        }

        /// <summary>Vùng tường từ zDuoi lên đỉnh zTren (NaN = đến mặt dưới mái), chia theo từng mặt mái với mặt hồi để mỗi mảnh là đa giác lồi.</summary>
        private IEnumerable<List<Diem>> VungDinh(double ua, double ub, double zDuoi, double zTren)
        {
            if (!double.IsNaN(zTren) || _doc)
            {
                double zt = double.IsNaN(zTren) ? ZTuong(0) : zTren;
                if (zt > zDuoi + 1) yield return DaGiac.TuHop(new Hop(ua, zDuoi, ub, zt));
                yield break;
            }
            var bien = new List<double> { ua, ub };
            foreach (var m in Mai.Mat) { bien.Add(UOf(m.Y0)); bien.Add(UOf(m.Y1)); }
            bien = bien.Where(u => u >= ua - 0.5 && u <= ub + 0.5).Distinct().OrderBy(u => u).ToList();
            for (int i = 0; i + 1 < bien.Count; i++)
            {
                double a = bien[i], b = bien[i + 1];
                if (b - a < 1) continue;
                double za = ZTuongTrong(a, b, a), zb = ZTuongTrong(a, b, b);
                if (Math.Max(za, zb) <= zDuoi + 1) continue;
                yield return new List<Diem> { P(a, zDuoi), P(b, zDuoi), P(b, Math.Max(zb, zDuoi)), P(a, Math.Max(za, zDuoi)) };
            }
        }

        /// <summary>Cao độ mặt kèo tại u, lấy theo mặt mái chứa đoạn [a, b] (tránh nhảy bậc ở chỗ gãy).</summary>
        private double ZTuongTrong(double a, double b, double u)
        {
            double yGiua = SOf((a + b) / 2);
            var m = Mai.Mat.Where(x => x.Chua(yGiua)).OrderByDescending(x => x.Zt(Math.Max(x.Y0, Math.Min(x.Y1, yGiua)))).FirstOrDefault();
            double y = SOf(u);
            return m == null ? Mai.Zt(y) : m.Zt(Math.Max(m.Y0, Math.Min(m.Y1, y)));
        }

        private void ChuanBiGhiChu()
        {
            var mai = Mai;
            foreach (var g in CacVung().GroupBy(v => v.GhiChu))
            {
                var dich = new List<Diem>();
                foreach (var v in g.OrderByDescending(v => v.Bien.Max(p => p.X)))
                {
                    var h = Hop.BaoQuanh(v.Bien);
                    dich.AddRange(DiemTrongVung(h.XMin, h.YMin, h.XMax, Math.Min(h.YMax, h.YMin + (h.YMax - h.YMin) * 0.9), v.Lo).Where(p => DaGiac.Chong(v.Bien, DaGiac.TuHop(Hop.TuTamVaKichThuoc(p, 2, 2)), 0)));
                }
                GhiChu(g.Key, dich);
            }
            if (_doc)
            {
                double uR = Math.Max(UOf(mai.XMin), UOf(mai.XMax)), uL = Math.Min(UOf(mai.XMin), UOf(mai.XMax));
                if (ZSilhouette > ZDayMaiThay + 200)
                    GhiChu("Mái: " + mai.LopMai[0], Enumerable.Range(1, 8).Select(k => P(uR - (uR - uL) * k / 20, (ZDayMaiThay + ZSilhouette) / 2)));
                if (MangPhiaNay is MangXoiDinhVi mx && !Seno)
                    GhiChu($"{mx.VatLieu}, {mx.Rong:0}x{mx.Sau:0}", Enumerable.Range(1, 8).Select(k => P(uR - 600 * k, mx.CaoDoMieng - mx.Sau / 2)));
            }
            else
                GhiChu("Mái: " + mai.LopMai[0], mai.Mat.Select(m => P(UOf((m.Y0 + m.Y1) / 2), Mai.Zs((m.Y0 + m.Y1) / 2) - Mai.DayMaiDung / 2)));
            if (_ong.Count > 0)
            {
                var o = _ong[0].Ong;
                GhiChu($"Ống thoát nước mưa {o.VatLieu} D{o.DuongKinh:0}", _ong.OrderByDescending(x => x.Hop.XMax).SelectMany(x => new[] { 0.45, 0.35, 0.55, 0.25, 0.65 }.Select(k => P(x.Hop.Tam.X, x.Hop.YMin + (x.Hop.YMax - x.Hop.YMin) * k))));
            }
            if (mai.CuaTroi.Count > 0)
            {
                var c = mai.CuaTroi[0];
                string ten = c.Loai == LoaiThongGioMai.CuaTroi ? "Cửa trời" : "Mái thông gió";
                var dich = _doc
                    ? Enumerable.Range(1, 6).Select(k => P(Math.Max(UOf(c.X0), UOf(c.X1)) - (Math.Abs(c.X1 - c.X0)) * k / 12, (c.ZChan + c.ZDiem) / 2))
                    : mai.CuaTroi.Select(x => P(UOf(x.YTim), (x.ZChan + x.ZDinh) / 2));
                GhiChu($"{ten}: {_m.QuyTacKienTruc.VatLieuCua(LoaiCua.CuaTroi).ToLowerInvariant()}, cao {c.Cao:0}", dich);
            }
        }

        /// <summary>Cao độ chân phần mái nhìn thấy trên mặt dọc (mép mái hoặc đỉnh sênô).</summary>
        private double ZDayMaiThay => Seno ? Math.Max(ZSeno, Mai.Zs(MepMai)) : Mai.Zs(MepMai);

        // ───────────── vẽ ─────────────

        protected override void VeHinh()
        {
            var q = _m.QuyTacKienTruc.MatDung;
            double ext = 2 * _s;
            // Mặt đất
            Duong("KT-DAT", P(U0 - ext, San), P(U1 + ext, San));
            _to.Them(new ToMau("KT-MC-HATCH", new[] { P(U0 - ext, San - 300), P(U1 + ext, San - 300), P(U1 + ext, San), P(U0 - ext, San) }, MauToMau.GachCheo) { TyLeMau = 1.5 * _s });

            // Vùng vật liệu
            foreach (var v in CacVung())
            {
                var (lop, mau, tl) = v.Loai switch
                {
                    "XAY" => ("KT-MD-XAY", MauToMau.GachXay, q.CaoGachHatch),
                    "TON" => ("KT-MD-TON", MauToMau.NetDung, q.BuocSongTon),
                    "PANEL" => ("KT-MD-PANEL", MauToMau.NetNgang, q.BuocPanel),
                    _ => ("KT-MD-OP", MauToMau.GachCheo, 1.5 * _s),
                };
                tl = Math.Max(tl, 0.6 * _s);
                ToVung(lop, v.Bien, _vpTruoc && _vpHop is Hop vh ? v.Lo.Append(vh).ToList() : v.Lo, mau, tl);
                DaTuyen("KT-MD-NET", v.Bien, true);
            }

            VeMai();
            VeCua();
            VeVanPhongNgoai();
            VeDocXe();
            foreach (var (h, _) in _ong)
            {
                Duong("KT-ONGNUOC", P(h.XMin, h.YMin), P(h.XMin, h.YMax));
                Duong("KT-ONGNUOC", P(h.XMax, h.YMin), P(h.XMax, h.YMax));
                Duong("KT-ONGNUOC", P(h.XMin, h.YMin), P(h.XMax, h.YMin));
                Duong("KT-ONGNUOC", P(h.XMin, h.YMax), P(h.XMax, h.YMax));
            }
        }

        // ───────────── khối văn phòng ngoài xưởng (gộp vào mặt đứng xưởng) ─────────────

        private const double ChanMaiVp = 900, DaySanVp = 120;
        private Hop? _vpHop;
        private bool _vpTruoc;
        private List<(Hop Hop, CuaDinhVi Cua)> _loVp = new();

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
            var tuong = KT.Tuong.Where(w => w.Loai == LoaiTuong.VanPhong && w.PhapTuyenTrong.Nhan(_n) > 0.5).ToList();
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
            DaTuyen("KT-MD-NET", new[] { P(h.XMin, h.YMin), P(h.XMax, h.YMin), P(h.XMax, h.YMax), P(h.XMin, h.YMax) }, true);
            Duong("KT-MD-NET", P(h.XMin, h.YMax - 100), P(h.XMax, h.YMax - 100));
            for (int t = 2; t <= kvp.SoTang + 1; t++)
            {
                double z = CotTangVp(t);
                HinhChuNhat("KT-MD-NET", h.XMin, z - DaySanVp, h.XMax, z);
            }
            foreach (var (o, c) in _loVp)
            {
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
                    if (c.Loai == LoaiCua.CuaDi2Canh || c.Rong >= 1400) Duong(Lp, P(o.Tam.X, o.YMin), P(o.Tam.X, o.YMax - e));
                }
            }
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
                DaTuyen("KT-MD-NET", new[] { P(UOf(x) - c / 2, San), P(UOf(x) + c / 2, San), P(UOf(x) + c / 2, zt), P(UOf(x) - c / 2, zt) }, true);
            }
        }

        private void VeMai()
        {
            var mai = Mai;
            double i = mai.DoDoc / 100;
            if (_doc)
            {
                double uR0 = Math.Min(UOf(mai.XMin), UOf(mai.XMax)), uR1 = Math.Max(UOf(mai.XMin), UOf(mai.XMax));
                double zMep = mai.Zs(MepMai);
                if (MangPhiaNay is MangXoiDinhVi mx && !Seno)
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
                    loCt.Add(new Hop(a, c.ZChan, b, c.ZDinh));
                    double zLa = c.ZDiem - i * c.Vuon;
                    var la = DaGiac.TuHop(new Hop(a, c.ZChan, b, zLa));
                    ToVung("KT-MD-OP", la, Array.Empty<Hop>(), MauToMau.NetNgang, Math.Max(150, 0.6 * _s));
                    DaTuyen("KT-CUATROI", la, true);
                    var mt = DaGiac.TuHop(new Hop(a, zLa, b, c.ZDinh));
                    ToVung("KT-MD-MAI", mt, Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(500, 0.6 * _s));
                    DaTuyen("KT-CUATROI", mt, true);
                }
                if (zSil > zDay + 1)
                {
                    var vm = DaGiac.TuHop(new Hop(uR0, zDay, uR1, zSil));
                    ToVung("KT-MD-MAI", vm, loCt, MauToMau.NetDung, Math.Max(500, 0.6 * _s));
                    DaTuyen("KT-MD-NET", vm, true);
                }
            }
            else
            {
                // Mặt hồi: diềm mái theo biên dạng, máng xối nhìn đầu, cửa trời nhìn đầu.
                foreach (var m in mai.Mat)
                {
                    double ua = UOf(m.Y0), ub = UOf(m.Y1);
                    DaTuyen("KT-MD-NET", new[] { P(ua, m.Zt0), P(ub, m.Zt1), P(ub, m.Zt1 + mai.DayMaiDung), P(ua, m.Zt0 + mai.DayMaiDung) }, true);
                }
                foreach (var mx in mai.MangXoi)
                {
                    double uc = UOf(mx.Y);
                    HinhChuNhat("KT-MANGXOI", uc - mx.Rong / 2, mx.CaoDoMieng - mx.Sau, uc + mx.Rong / 2, mx.CaoDoMieng);
                }
                if (Seno)
                    foreach (var y in new[] { -Bc, Bn + Bc - mai.DaySeno })
                    {
                        double ua = UOf(y), ub = UOf(y + mai.DaySeno);
                        var p = DaGiac.TuHop(new Hop(Math.Min(ua, ub), mai.Zt(Math.Max(mai.YMin, Math.Min(mai.YMax, y))), Math.Max(ua, ub), ZSeno));
                        ToVung("KT-MD-XAY", p, Array.Empty<Hop>(), MauToMau.GachXay, Math.Max(_m.QuyTacKienTruc.MatDung.CaoGachHatch, 0.6 * _s));
                        DaTuyen("KT-MD-NET", p, true);
                    }
                foreach (var c in mai.CuaTroi)
                {
                    double r = c.Rong / 2, yr = c.YTim;
                    double SheetZ(double y) => c.ZDiem + i * (r - Math.Abs(y - yr));
                    // Tường đầu cửa trời (tôn) hai nửa, mỗi nửa là đa giác lồi.
                    foreach (var s in new[] { -1, 1 })
                    {
                        double yb = yr + s * r;
                        var p = new List<Diem> { P(UOf(yb), c.ZChan), P(UOf(yr), mai.Zs(yr)), P(UOf(yr), SheetZ(yr) - 100), P(UOf(yb), SheetZ(yb) - 100) };
                        ToVung("KT-MD-TON", p, Array.Empty<Hop>(), MauToMau.NetDung, Math.Max(_m.QuyTacKienTruc.MatDung.BuocSongTon, 0.6 * _s));
                        DaTuyen("KT-CUATROI", p, true);
                    }
                    double ya = yr - r - c.Vuon, yb2 = yr + r + c.Vuon;
                    DaTuyen("KT-CUATROI", new[] { P(UOf(ya), SheetZ(ya) - 100), P(UOf(yr), SheetZ(yr) - 100), P(UOf(yb2), SheetZ(yb2) - 100), P(UOf(yb2), SheetZ(yb2)), P(UOf(yr), SheetZ(yr)), P(UOf(ya), SheetZ(ya)) }, true);
                }
            }
        }

        private void VeCua()
        {
            double ch = _c.CoChu.MaCua * _s;
            foreach (var (h, c) in _lo)
            {
                DaTuyen("KT-MD-CUA", DaGiac.TuHop(h), true);
                const string L = "KT-MD-CUA-CT";
                double e = Math.Min(60, h.Rong / 10);
                bool chuTrong = h.Cao >= 1.7 * ch && h.Rong >= DoDacChu.ChieuRong(c.Ma, _c.CoChu.MaCua, true) * _s + 1 * _s;
                double zChu = chuTrong ? h.YMax - 0.9 * ch : h.YMin - 1.1 * ch;
                double zNan = chuTrong ? h.YMax - 1.8 * ch : h.YMax;
                double xChu = h.Tam.X; var canChu = CanLe.Giua;
                switch (c.Loai)
                {
                    case LoaiCua.CuaCuon:
                        for (double z = h.YMin + 150; z < zNan - 1; z += Math.Max(150, 0.8 * _s)) Duong(L, P(h.XMin, z), P(h.XMax, z));
                        break;
                    case LoaiCua.Louver:
                    {
                        // Mẫu A01: khung trong lùi 50, đố đứng đôi giữa, lá louver.
                        HinhChuNhat(L, h.XMin + 50, h.YMin + 50, h.XMax - 50, h.YMax - 50);
                        double ug = h.Tam.X;
                        if (h.Rong >= 1800) { Duong(L, P(ug - 25, h.YMin + 50), P(ug - 25, h.YMax - 50)); Duong(L, P(ug + 25, h.YMin + 50), P(ug + 25, h.YMax - 50)); }
                        for (double z = h.YMin + 150; z < h.YMax - 99; z += Math.Max(100, 0.6 * _s))
                        {
                            if (h.Rong >= 1800) { Duong(L, P(h.XMin + 50, z), P(ug - 25, z)); Duong(L, P(ug + 25, z), P(h.XMax - 50, z)); }
                            else Duong(L, P(h.XMin + 50, z), P(h.XMax - 50, z));
                        }
                        chuTrong = false; zChu = h.Tam.Y; xChu = h.XMax + 0.6 * _s; canChu = CanLe.TraiGiua;
                        break;
                    }
                    case LoaiCua.CuaSo when h.Rong >= 1800 && h.Cao >= 1600:
                    {
                        // Mẫu A01 cửa dưới: khung trong lùi 50; đố đứng đôi chia 3 (725/775, 2225/2275 trên 3000); đố ngang đôi cách đỉnh 600/650;
                        // ô giữa hai cánh lùa (khung cánh lùi 60), hai ô bên và ba ô trên cố định.
                        double f = h.Rong / 3000, x0 = h.XMin, y0 = h.YMin, y1 = h.YMax;
                        HinhChuNhat(L, x0 + 50, y0 + 50, h.XMax - 50, y1 - 50);
                        foreach (var dx in new[] { 725.0, 775.0, 2225.0, 2275.0 }) Duong(L, P(x0 + dx * f, y0 + 50), P(x0 + dx * f, y1 - 50));
                        double t0 = y1 - 650, t1 = y1 - 600;
                        Duong(L, P(x0 + 50, t0), P(h.XMax - 50, t0)); Duong(L, P(x0 + 50, t1), P(h.XMax - 50, t1));
                        double a = x0 + 775 * f, b = x0 + 2225 * f, m = (a + b) / 2;
                        HinhChuNhat(L, a + 60, y0 + 110, m - 30, t0 - 60);
                        HinhChuNhat(L, m + 30, y0 + 110, b - 60, t0 - 60);
                        Duong(L, P(m, y0 + 50), P(m, t0));
                        chuTrong = false; zChu = h.YMin - 1.1 * ch;
                        break;
                    }
                    case LoaiCua.CuaSo when h.Rong >= 1800:
                    {
                        // Mẫu A01 cửa trên: 3 ô (hai ô bên cố định, ô giữa cánh lật – nét khuất chữ V từ đỉnh giữa xuống hai góc dưới).
                        double f = h.Rong / 3000, x0 = h.XMin, y0 = h.YMin, y1 = h.YMax;
                        foreach (var (pa, pb) in new[] { (50.0, 950.0), (1000.0, 2000.0), (2050.0, 2950.0) })
                            HinhChuNhat(L, x0 + pa * f, y0 + 50, x0 + pb * f, y1 - 50);
                        HinhChuNhat(L, x0 + 1060 * f, y0 + 110, x0 + 1940 * f, y1 - 110);
                        Duong("KT-CUA-KHUAT", P(x0 + 1500 * f, y1 - 60), P(x0 + 1990 * f, y0 + 60));
                        Duong("KT-CUA-KHUAT", P(x0 + 1500 * f, y1 - 60), P(x0 + 1010 * f, y0 + 60));
                        chuTrong = false; zChu = h.Tam.Y; xChu = h.XMax + 0.6 * _s; canChu = CanLe.TraiGiua;
                        break;
                    }
                    case LoaiCua.CuaSo:
                    {
                        HinhChuNhat(L, h.XMin + e, h.YMin + e, h.XMax - e, h.YMax - e);
                        int n = Math.Max(1, (int)Math.Round(h.Rong / 900));
                        for (int k = 1; k < n; k++) { double u = h.XMin + h.Rong * k / n; Duong(L, P(u, h.YMin + e), P(u, chuTrong ? zNan : h.YMax - e)); }
                        break;
                    }
                    default:
                    {
                        HinhChuNhat(L, h.XMin + e, h.YMin, h.XMax - e, h.YMax - e);
                        bool hai = c.Loai is LoaiCua.CuaDi2Canh or LoaiCua.CuaTruot || c.Rong >= 2400;
                        if (hai) Duong(L, P(h.Tam.X, h.YMin), P(h.Tam.X, chuTrong ? zNan : h.YMax - e));
                        break;
                    }
                }
                Them(new Chu { Lop = MatBangKienTruc.LopMaCua, NoiDung = c.Ma, ViTri = P(xChu, zChu), ChieuCao = ch, CanLe = canChu, KieuChu = "NX_TIEUDE" });
            }
        }

        // ───────────── bảng ─────────────

        protected override List<BangChuanBi> BangRieng()
        {
            var ds = new List<string>(_m.QuyTacKienTruc.MatDung.GhiChuChung);
            if (_toThongKe != "") ds.Add($"Thống kê cửa xem tờ {_toThongKe}.");
            ds.Add("Vị trí mặt đứng theo ký hiệu trên mặt bằng kiến trúc; mái, máng xối, ống thoát nước xem mặt bằng mái.");
            return new List<BangChuanBi> { BangGhiChuChung(ds) };
        }
    }
}
