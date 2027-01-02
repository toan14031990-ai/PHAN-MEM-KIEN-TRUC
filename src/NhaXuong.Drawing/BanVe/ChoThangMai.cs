using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Thang thép lên mái: tim thang trên mặt ngoài tường, hướng ra ngoài nhà (thang luôn vuông góc với tường mang nó), cao độ đỉnh thang.</summary>
    public sealed record ThangMaiDinhVi(string Truc, Diem2 Tam, Diem2 Ra, double ZDinh)
    {
        /// <summary>Góc xoay block mặt bằng (vẽ với trục Y ra ngoài nhà), độ.</summary>
        public double Goc => Math.Round(Math.Atan2(Ra.Y, Ra.X) * 180 / Math.PI - 90);
        /// <summary>Tường mang thang chạy dọc trục X.</summary>
        public bool TheoX => Math.Abs(Ra.Y) > 0.5;
    }

    /// <summary>Tìm chỗ cho thang lên mái trên bốn mặt tường ngoài: mặc định sát góc nhà; người dùng kéo tới đâu thì theo tường đó.
    /// Dựng một lần cho mỗi mô hình rồi dùng cho mọi điểm của con trỏ.</summary>
    public sealed class ChoThangMai
    {
        /// <summary>Độ nhô của lồng bảo vệ khỏi mặt tường, mm.</summary>
        public const double Nho = 1100;
        /// <summary>Khoảng cách nên có từ thang đến mép cửa sổ, mm.</summary>
        public const double CachCuaSo = 1000;
        /// <summary>Thang cách góc nhà trong khoảng này thì coi là ở góc, mm.</summary>
        private const double GanGoc = 3500;
        /// <summary>Thả vào chỗ vướng thì thang tự nép sang chỗ trống trong khoảng này, mm.</summary>
        private const double NepToiDa = 1500;

        private sealed class Mat
        {
            public string Truc = ""; public bool TheoX, Dau; public Diem2 Ra; public double ToaDo, NgoaiTuong, S0, S1;
            public List<(double A, double B, string LyDo)> Chan = new();
            public List<(double A, double B)> CuaSo = new();
            public List<Truc> Gian = new();
            public bool MatTien, MangNgoai; public (double A, double B)? VanPhong;
            public Diem2 Diem(double s) => TheoX ? new Diem2(s, NgoaiTuong) : new Diem2(NgoaiTuong, s);
            public double S(Diem2 p) => TheoX ? p.X : p.Y;
        }

        private readonly MoHinhDaDung _m; private readonly List<Mat> _mat = new(); private readonly double _r, _nua;

        public ChoThangMai(MoHinhDaDung m, ChuanBanVe c)
        {
            _m = m; _nua = c.MatDung.ThangRong / 2; _r = _nua + 200; // lồng bảo vệ rộng hơn thang 130 mỗi bên
            var kt = m.KienTruc; var nen = kt.Nen; var ngang = m.LuoiTruc.TrucNgangChinh.ToList(); var doc = m.LuoiTruc.TrucDocChinh.ToList();
            var tien = BanVe.MatTien.Dung(m, c); var canopy = PhuKienMau.Canopy(m, c);
            void Them(Truc t, bool theoX, bool dau)
            {
                var w = new Mat
                {
                    Truc = t.Ten, TheoX = theoX, Dau = dau, ToaDo = t.ToaDo, Gian = theoX ? ngang : doc,
                    Ra = theoX ? new Diem2(0, dau ? -1 : 1) : new Diem2(dau ? -1 : 1, 0),
                    NgoaiTuong = theoX ? (dau ? nen.YMin : nen.YMax) : dau ? nen.XMin : nen.XMax,
                    S0 = theoX ? nen.XMin : nen.YMin, S1 = theoX ? nen.XMax : nen.YMax,
                };
                double Ra(Diem2 p) => (p - w.Diem(0)).Nhan(w.Ra); // từ mặt ngoài tường ra
                void ChanVung(IEnumerable<Diem2> bien, string lyDo)
                {
                    var ds = bien.ToList();
                    if (ds.Count > 0 && ds.Max(Ra) > 1 && ds.Min(Ra) < Nho) w.Chan.Add((ds.Min(w.S), ds.Max(w.S), lyDo));
                }
                foreach (var q in kt.Cua.Where(q => q.Tuong?.Loai == LoaiTuong.BaoChe && q.Tuong.Ngang == theoX && Math.Abs((theoX ? q.Tam.Y : q.Tam.X) - t.ToaDo) < 1000))
                {
                    double s = w.S(q.Tam);
                    w.Chan.Add((s - q.Rong / 2, s + q.Rong / 2, q.Loai == LoaiCua.CuaSo ? "cửa sổ" : q.Loai == LoaiCua.Louver ? "ô chớp" : q.LaCuaXe ? "cửa cuốn" : "cửa đi"));
                    if (q.Loai is LoaiCua.CuaSo) w.CuaSo.Add((s - q.Rong / 2, s + q.Rong / 2));
                }
                foreach (var q in canopy.Where(q => q.PhapTuyen.Nhan(w.Ra) > 0.9)) w.Chan.Add((w.S(q.Tam) - q.Dai / 2, w.S(q.Tam) + q.Dai / 2, "mái canopy"));
                foreach (var o in kt.Mai.Ong.Where(o => !o.TrongNha && Math.Abs(Ra(new Diem2(o.X, o.Y))) < Nho))
                {
                    double nua = Math.Max(o.DuongKinh, o.HopThu != null ? TuongChanMaiDinhVi.HopRong / 2 : 0), s = w.S(new Diem2(o.X, o.Y));
                    w.Chan.Add((s - nua, s + nua, "ống thoát nước mái"));
                }
                foreach (var q in nen.Ram) ChanVung(q.Bien, "ram dốc");
                foreach (var q in kt.TamCap) ChanVung(q.Bien, "tam cấp");
                // Dốc xe lên tầng chạy sát nhà: thang không đứng giữa dốc và tường được.
                if (kt.NhieuTang?.DocXe is { } dx && dx.Truc == t.Ten && dx.Doan.Count > 0) w.Chan.Add((dx.Doan.Min(d => Math.Min(d.X0, d.X1)), dx.Doan.Max(d => Math.Max(d.X0, d.X1)), "dốc xe lên tầng"));
                if (kt.VanPhong is var (x0, y0, x1, y1))
                {
                    ChanVung(new[] { new Diem2(x0, y0), new Diem2(x1, y1) }, "khối văn phòng");
                    if (theoX ? t.ToaDo > y0 - 2000 && t.ToaDo < y1 + 2000 : t.ToaDo > x0 - 2000 && t.ToaDo < x1 + 2000) w.VanPhong = theoX ? (x0, x1) : (y0, y1);
                }
                if (tien != null && tien.Ra.Nhan(w.Ra) > 0.9) { w.MatTien = true; w.Chan.Insert(0, (tien.Khung.S0, tien.Khung.S1, "khung trang trí mặt tiền")); }
                w.MangNgoai = kt.Mai.ChanMai == null && kt.Mai.MangXoi.Any(g => !g.Giua && Ra(new Diem2(theoX ? 0 : t.ToaDo, g.Y)) > 0 && theoX);
                _mat.Add(w);
            }
            Them(doc[0], true, true); Them(doc[doc.Count - 1], true, false); Them(ngang[0], false, true); Them(ngang[ngang.Count - 1], false, false);
        }

        private double Dau(Mat w) => Math.Ceiling((w.S0 + _r) / 50) * 50;
        private double Cuoi(Mat w) => Math.Floor((w.S1 - _r) / 50) * 50;
        private string? Vuong(Mat w, double s) => w.Chan.Where(k => k.B > s - _r + 0.5 && k.A < s + _r - 0.5).Select(k => k.LyDo).FirstOrDefault();
        private double CachSo(Mat w, double s) => w.CuaSo.Select(k => Math.Max(k.A - (s + _nua), s - _nua - k.B)).DefaultIfEmpty(double.MaxValue).Min();

        /// <summary>Mọi chỗ trống trên một mặt tường đáng xét: bước 50 mm từ hai góc nhà.</summary>
        private IEnumerable<double> ChoTrong(Mat w) { for (double s = Dau(w); s <= Cuoi(w) + 0.5; s += 50) if (Vuong(w, s) == null) yield return s; }

        private ThangMaiDinhVi Thang(Mat w, double s)
        {
            var tam = w.Diem(s); var mai = _m.KienTruc.Mai;
            // Đỉnh thang cao hơn mép mái (hoặc đỉnh tường chắn mái) 1100 làm tay vịn.
            return new ThangMaiDinhVi(w.Truc, tam, w.Ra, mai.ZDinhTuong(mai.Zs(w.TheoX ? w.ToaDo : s)) + 1100);
        }

        /// <summary>Chỗ của thang: theo người dùng đã kéo, không thì ở góc nhà. null khi cả bốn mặt không còn chỗ.</summary>
        public ThangMaiDinhVi? Tim()
        {
            if (_m.CongTrinh.KienTruc?.DoiThangMai is { } d && _mat.FirstOrDefault(x => x.Truc == d.SangTruc && x.Gian.Any(t => t.Ten == d.SangTuTruc)) is { } w)
            {
                double muon = Math.Max(Dau(w), Math.Min(Cuoi(w), w.Gian.First(t => t.Ten == d.SangTuTruc).ToaDo + d.Cach));
                if (Vuong(w, muon) == null) return Thang(w, muon);
                // Cửa vừa thêm, dời vào chỗ thang: thang nép sang bên, vẫn ở mặt tường đã chọn.
                var gan = ChoTrong(w).OrderBy(s => Math.Abs(s - muon)).Cast<double?>().FirstOrDefault();
                if (gan is { } g) return Thang(w, g);
            }
            return MacDinh();
        }

        /// <summary>Góc nhà: tránh mặt tiền, máng xối ngoài, cửa sổ; cùng điều kiện thì mặt dọc trước (nhà văn phòng: mặt sau trước), góc xa mặt tiền trước.</summary>
        private ThangMaiDinhVi? MacDinh()
        {
            var tien = _mat.FirstOrDefault(w => w.MatTien);
            var thuTu = _m.CongTrinh.LaNhaVanPhong ? new[] { 1, 0, 2, 3 } : new[] { 0, 1, 2, 3 };
            bool SatVanPhong(Mat w, double s) => w.VanPhong is var (a, b) && s > a - _r && s < b + _r;
            // Góc nằm ở đầu tường giáp mặt tiền.
            bool GiapMatTien(Mat w, double s) => tien != null && tien.TheoX != w.TheoX && (tien.Dau ? s - w.S0 < GanGoc : w.S1 - s < GanGoc);
            var chon = thuTu.SelectMany((i, k) => ChoTrong(_mat[i]).Select(s => (W: _mat[i], S: s, Hang: k, Goc: Math.Min(s - _mat[i].S0, _mat[i].S1 - s))))
                .OrderBy(x => SatVanPhong(x.W, x.S)).ThenBy(x => x.Goc > GanGoc).ThenBy(x => x.W.MatTien).ThenBy(x => x.W.MangNgoai).ThenBy(x => CachSo(x.W, x.S) < CachCuaSo)
                .ThenBy(x => GiapMatTien(x.W, x.S)).ThenBy(x => x.Hang).ThenBy(x => x.Goc).ToList();
            return chon.Count == 0 ? null : Thang(chon[0].W, chon[0].S);
        }

        // ───────────── kéo trên mặt bằng ─────────────

        /// <summary>Hình chữ nhật thang chiếm trên mặt bằng, kể cả lồng bảo vệ.</summary>
        public Hinh4 Khung(ThangMaiDinhVi t)
        {
            double n = _nua + 130; var a = t.Tam; var b = t.Tam + t.Ra * Nho;
            return t.TheoX ? new Hinh4(a.X - n, Math.Min(a.Y, b.Y), a.X + n, Math.Max(a.Y, b.Y)) : new Hinh4(Math.Min(a.X, b.X), a.Y - n, Math.Max(a.X, b.X), a.Y + n);
        }

        /// <summary>Chỗ thang sẽ về khi bấm ở <paramref name="bam"/> rồi thả ở <paramref name="tha"/>: bắt vào mặt tường gần con trỏ nhất và xoay theo tường đó.
        /// Không được thì <c>Thang</c> là null và <c>LyDo</c> nêu vướng gì.</summary>
        public (ThangMaiDinhVi? Thang, string LyDo) XemCho(ThangMaiDinhVi t, Diem2 bam, Diem2 tha)
        {
            double xa = Math.Max(3000, _m.LuoiTruc.ChieuRong / 4);
            double Cach(Mat x) { double s = x.S(tha), ds = Math.Max(0, Math.Max(x.S0 - s, s - x.S1)), dt = (tha - x.Diem(0)).Nhan(x.Ra); return Math.Sqrt(ds * ds + dt * dt); }
            var w = _mat.OrderBy(Cach).First();
            if (Cach(w) > xa) return (null, "thang phải bám mặt ngoài tường nhà, hãy thả sát tường muốn đặt");
            double muon = w.S(tha) - (w.Truc == t.Truc && w.TheoX == t.TheoX ? w.S(bam) - w.S(t.Tam) : 0);
            muon = Math.Max(Dau(w), Math.Min(Cuoi(w), Math.Round(muon / 50) * 50));
            if (Vuong(w, muon) is not { } lyDo) return (Thang(w, muon), "");
            var gan = ChoTrong(w).Where(s => Math.Abs(s - muon) <= NepToiDa).OrderBy(s => Math.Abs(s - muon)).Cast<double?>().FirstOrDefault();
            return gan is { } g ? (Thang(w, g), "") : (null, $"chỗ này vướng {lyDo}");
        }

        /// <summary>Ghi chỗ mới của thang vào phương án, gọi theo trục đầu gian.</summary>
        public KetQuaDoiCua Doi(CongTrinh ct, ThangMaiDinhVi t, Diem2 bam, Diem2 tha)
        {
            var (moi, lyDo) = XemCho(t, bam, tha);
            if (moi == null) return new KetQuaDoiCua(false, $"Không dời được thang lên mái: {lyDo}. Thang giữ ở chỗ cũ.");
            if (moi.Truc == t.Truc && (moi.Tam - t.Tam).DoDai < 1) return new KetQuaDoiCua(true, "");
            var w = _mat.First(x => x.Truc == moi.Truc && x.TheoX == moi.TheoX); double s = w.S(moi.Tam);
            int i = Math.Max(0, Math.Min(w.Gian.Count - 2, w.Gian.FindLastIndex(x => x.ToaDo <= s)));
            double cach = Math.Round(s - w.Gian[i].ToaDo);
            (ct.KienTruc ??= new KienTruc()).DoiThangMai = new DoiThangMaiKhaiBao { SangTruc = w.Truc, SangTuTruc = w.Gian[i].Ten, Cach = cach };
            bool sat = CachSo(w, s) < CachCuaSo;
            return new KetQuaDoiCua(true, $"Đã dời thang lên mái sang trục {w.Truc}, gian {w.Gian[i].Ten}–{w.Gian[i + 1].Ten}, tim cách trục {w.Gian[i].Ten} {cach:0} mm; mặt đứng, mặt bằng mái theo cùng."
                + (sat ? $" Lưu ý: thang cách cửa sổ dưới {CachCuaSo / 1000:0} m, nên để xa hơn." : ""), sat);
        }
    }
}
